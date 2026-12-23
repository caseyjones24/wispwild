// The finishing pass: contact shadows (ambient occlusion) worked out from the depth buffer, then a light grade.
// It reads depth only, so grass and anything else with its own vertex shader is shaded correctly without a second scene pass.
import * as THREE from 'three';
import { Pass, FullScreenQuad } from 'three/addons/postprocessing/Pass.js';

const VERT = 'varying vec2 vUv; void main(){ vUv = uv; gl_Position = vec4(position.xy, 0.0, 1.0); }';
const DEPTH = /* glsl */`
  uniform sampler2D tDepth; uniform vec2 uNF; uniform mat4 uProjInv;
  float viewZ(float d) { return (uNF.x * uNF.y) / ((uNF.y - uNF.x) * d - uNF.y); }
  vec3 viewPos(vec2 uv) { float z = viewZ(texture2D(tDepth, uv).x); vec4 p = uProjInv * vec4(uv * 2.0 - 1.0, 0.5, 1.0); p.xyz /= p.w; return p.xyz * (z / p.z); }`;

// A composer target with a depth texture that passes can read, and real antialiasing.
export function makeTarget(renderer, samples) {
  const s = renderer.getDrawingBufferSize(new THREE.Vector2()), t = new THREE.WebGLRenderTarget(s.x, s.y, { type: THREE.HalfFloatType, samples });
  t.depthTexture = new THREE.DepthTexture(s.x, s.y, THREE.UnsignedIntType); return t;
}

export class FinishPass extends Pass {
  constructor(camera, samples) {
    super(); this.camera = camera; this.aoT = new THREE.WebGLRenderTarget(2, 2, { depthBuffer: false });
    const shared = { tDepth: { value: null }, uNF: { value: new THREE.Vector2() }, uProjInv: { value: new THREE.Matrix4() }, uPx: { value: new THREE.Vector2() } };
    this.ao = new THREE.ShaderMaterial({ vertexShader: VERT, depthTest: false, depthWrite: false, defines: { N: samples }, uniforms: { ...shared, uScale: { value: 1 } }, fragmentShader: /* glsl */`
      varying vec2 vUv; uniform vec2 uPx; uniform float uScale; ${DEPTH}
      void main() {
        if (texture2D(tDepth, vUv).x >= 0.99999) { gl_FragColor = vec4(1.0); return; }
        vec3 p = viewPos(vUv);
        // the surface's facing, from whichever neighbour is on the same surface
        vec3 r = viewPos(vUv + vec2(uPx.x, 0.0)) - p, l = p - viewPos(vUv - vec2(uPx.x, 0.0)), u = viewPos(vUv + vec2(0.0, uPx.y)) - p, d = p - viewPos(vUv - vec2(0.0, uPx.y));
        vec3 n = normalize(cross(abs(r.z) < abs(l.z) ? r : l, abs(u.z) < abs(d.z) ? u : d));
        float R = 1.3, spread = clamp(R * uScale / -p.z, 0.004, 0.16);
        float a = fract(52.9829189 * fract(dot(gl_FragCoord.xy, vec2(0.06711056, 0.00583715)))) * 6.2832, occ = 0.0;
        for (int i = 0; i < N; i++) {
          float f = (float(i) + 0.5) / float(N), an = a + float(i) * 2.39996; vec2 o = vec2(cos(an), sin(an)) * spread * sqrt(f); o.x *= uPx.x / uPx.y;
          vec3 v = viewPos(vUv + o) - p; float dd = dot(v, v), k = max(0.0, R * R - dd) / (R * R);
          occ += max(0.0, dot(v, n) - 0.04 + p.z * 0.0012) / (sqrt(dd) + 0.02) * k;
        }
        gl_FragColor = vec4(vec3(clamp(1.0 - occ / float(N) * 2.6, 0.0, 1.0)), 1.0);
      }` });
    this.out = new THREE.ShaderMaterial({ vertexShader: VERT, depthTest: false, depthWrite: false, uniforms: { ...shared, tCol: { value: null }, tAo: { value: this.aoT.texture } }, fragmentShader: /* glsl */`
      varying vec2 vUv; uniform sampler2D tCol, tAo; uniform vec2 uPx; ${DEPTH}
      void main() {
        vec4 c = texture2D(tCol, vUv); float z = viewZ(texture2D(tDepth, vUv).x), s = 0.0, w = 0.0;
        for (int y = -1; y <= 2; y++) for (int x = -1; x <= 2; x++) { // smooth the noise without smearing it over edges
          vec2 q = vUv + (vec2(float(x), float(y)) - 0.5) * uPx * 1.6; float k = 1.0 / (0.02 + abs(viewZ(texture2D(tDepth, q).x) - z)); s += texture2D(tAo, q).x * k; w += k; }
        float ao = mix(1.0, s / w, 1.0 - smoothstep(45.0, 110.0, -z));
        c.rgb *= mix(vec3(0.2, 0.2, 0.3), vec3(1.0), ao); // shade keeps a little of the sky's blue
        float g = dot(c.rgb, vec3(0.2126, 0.7152, 0.0722)); c.rgb = max(vec3(0.0), mix(vec3(g), c.rgb, 1.05));
        vec2 e = vUv - 0.5; c.rgb *= 1.0 - dot(e, e) * 0.28;
        gl_FragColor = vec4(c.rgb, 1.0);
      }` });
    this.shared = shared; this.quad = new FullScreenQuad(this.ao);
  }
  setSize(w, h) { this.aoT.setSize(Math.max(1, w >> 1), Math.max(1, h >> 1)); this.shared.uPx.value.set(2 / w, 2 / h); }
  render(renderer, writeBuffer, readBuffer) {
    const c = this.camera, s = this.shared; s.tDepth.value = readBuffer.depthTexture; s.uNF.value.set(c.near, c.far); s.uProjInv.value.copy(c.projectionMatrixInverse); this.ao.uniforms.uScale.value = c.projectionMatrix.elements[5] * 0.5; this.out.uniforms.tCol.value = readBuffer.texture;
    this.quad.material = this.ao; renderer.setRenderTarget(this.aoT); this.quad.render(renderer);
    this.quad.material = this.out; renderer.setRenderTarget(this.renderToScreen ? null : writeBuffer); this.quad.render(renderer);
  }
  dispose() { this.aoT.dispose(); this.ao.dispose(); this.out.dispose(); this.quad.dispose(); }
}
