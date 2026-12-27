// Written by unity/tools/translate from src/fx.js. Do not edit: change the browser game and run the tool again.
#pragma warning disable
using System;
using Unity.IL2CPP.CompilerServices;

namespace Wisp.Js {
[Il2CppSetOption(Option.NullChecks, false), Il2CppSetOption(Option.ArrayBoundsChecks, false)]
public static class M_fx {
static readonly Site[] S = new Site[89];
static readonly Lit L0 = new Lit(N.tex);
static readonly Lit L1 = new Lit(N.value);
static readonly Lit L2 = new Lit(N.transparent, N.depthWrite, N.fog, N.blending, N.blendSrc, N.blendDst, N.blendSrcAlpha, N.blendDstAlpha, N.uniforms, N.vertexShader, N.fragmentShader);
static readonly Lit L3 = new Lit(N.uTex, N.uScale);
static readonly Lit L4 = new Lit(N.map, N.color, N.transparent, N.opacity, N.blending, N.depthWrite, N.fog);
static readonly Lit L5 = new Lit(N.color, N.fog, N.toneMapped);
static readonly Lit L6 = new Lit(N.color, N.side, N.fog);
static readonly Lit L7 = new Lit(N.transparent, N.depthWrite, N.side, N.blending, N.fog, N.uniforms, N.vertexShader, N.fragmentShader);
static readonly Lit L8 = new Lit(N.uCol, N.uT, N.uA);
public static double MAX_2;
public static Val pos_3;
public static Val col_4;
public static Val dat_5;
public static Val vel_6;
public static Val life_7;
public static Val maxLife_8;
public static Val grav_9;
public static Val size0_10;
public static Val drag_11;
public static double cursor_12;
public static Val points_13;
public static Val GLOW_15;
public static Val tc_18;
public static Val tp_20;
public static Val tv_21;
public static Val orbGeo_25;
public static Val beaconT_27;
internal static bool begun;
// As before the first start: nothing of the last one is held on to.
public static void Again() { begun = false; MAX_2 = default(double); pos_3 = default(Val); col_4 = default(Val); dat_5 = default(Val); vel_6 = default(Val); life_7 = default(Val); maxLife_8 = default(Val); grav_9 = default(Val); size0_10 = default(Val); drag_11 = default(Val); cursor_12 = default(double); points_13 = default(Val); GLOW_15 = default(Val); tc_18 = default(Val); tp_20 = default(Val); tv_21 = default(Val); orbGeo_25 = default(Val); beaconT_27 = default(Val); }
public static void Init() { if (begun) return; begun = true;
Main();
}
static Val Main() { Val self = default(Val);
MAX_2 = 2600d;
pos_3 = Lib.New_Float32Array((MAX_2 * 3d));
col_4 = Lib.New_Float32Array((MAX_2 * 3d));
dat_5 = Lib.New_Float32Array((MAX_2 * 2d));
vel_6 = Lib.New_Float32Array((MAX_2 * 3d));
life_7 = Lib.New_Float32Array(MAX_2);
maxLife_8 = Lib.New_Float32Array(MAX_2);
grav_9 = Lib.New_Float32Array(MAX_2);
size0_10 = Lib.New_Float32Array(MAX_2);
drag_11 = Lib.New_Float32Array(MAX_2);
cursor_12 = 0d;
points_13 = default(Val);
GLOW_15 = J.O(L0, Val.Null);
tc_18 = (Val)new Three.Color();
tp_20 = (Val)new Three.Vector3();
tv_21 = (Val)new Three.Vector3();
orbGeo_25 = Val.Null;
beaconT_27 = J.O(L1, 0d);
return default(Val);
}
public static Val glowTexture_14(string inner_30, string mid_31) { Val c_32 = J.M(Lib.g_document, N.createElement, ref S[0], "canvas");
_ = J.Set(c_32, N.width, ref S[2], J.Set(c_32, N.height, ref S[1], 64d));
Val x_33 = J.M(c_32, N.getContext, ref S[3], "2d");
Val gr_34 = J.M(x_33, N.createRadialGradient, ref S[4], 32d, 32d, 0d, 32d, 32d, 32d);
_ = J.M(gr_34, N.addColorStop, ref S[5], 0d, inner_30);
_ = J.M(gr_34, N.addColorStop, ref S[6], 0.35d, mid_31);
_ = J.M(gr_34, N.addColorStop, ref S[7], 1d, "rgba(255,255,255,0)");
_ = J.Set(x_33, N.fillStyle, ref S[8], gr_34);
_ = J.M(x_33, N.fillRect, ref S[9], 0d, 0d, 64d, 64d);
Val t_35 = (Val)new Three.CanvasTexture(c_32);
_ = J.Set(t_35, N.colorSpace, ref S[10], Three.SRGBColorSpace);
return t_35;
}
public static Val initFx_16(Val scene_36) { _ = J.Set(GLOW_15, N.tex, ref S[11], glowTexture_14("rgba(255,255,255,1)", "rgba(255,255,255,.35)"));
Val geo_37 = (Val)new Three.BufferGeometry();
_ = J.M(geo_37, N.setAttribute, ref S[12], "position", (Val)new Three.BufferAttribute(pos_3, 3d));
_ = J.M(geo_37, N.setAttribute, ref S[13], "color", (Val)new Three.BufferAttribute(col_4, 3d));
_ = J.M(geo_37, N.setAttribute, ref S[14], "aDat", (Val)new Three.BufferAttribute(dat_5, 2d));
Val mat_38 = (Val)new Three.ShaderMaterial(J.O(L2, true, false, false, Three.CustomBlending, Three.OneFactor, Three.OneMinusSrcAlphaFactor, Three.OneFactor, Three.OneMinusSrcAlphaFactor, J.O(L3, J.O(L1, J.Get(GLOW_15, N.tex, ref S[15])), J.O(L1, 600d)), "attribute vec2 aDat; attribute vec3 color; varying vec3 vC; varying float vA; uniform float uScale;\n      void main(){ vC = color; vA = aDat.y; vec4 mv = modelViewMatrix * vec4(position,1.0); gl_Position = projectionMatrix * mv; gl_PointSize = aDat.x * uScale / max(-mv.z, 0.1); }", "uniform sampler2D uTex; varying vec3 vC; varying float vA; void main(){ vec4 t = texture2D(uTex, gl_PointCoord); float k = t.a * vA; gl_FragColor = vec4(vC * k * 1.15, k * 0.6); }"));
_ = (points_13 = (Val)new Three.Points(geo_37, mat_38));
_ = J.Set(J.Get(points_13, N.userData, ref S[17]), N.global, ref S[18], true);
_ = J.Set(points_13, N.frustumCulled, ref S[19], false);
_ = J.Set(points_13, N.renderOrder, ref S[20], 20d);
_ = J.M(scene_36, N.add, ref S[21], points_13);
return points_13;
}
public static Val setFxScale_17(double pxHeight_39) { if (J.T(points_13)) { _ = J.Set(J.Get(J.Get(J.Get(points_13, N.material, ref S[25]), N.uniforms, ref S[26]), N.uScale, ref S[27]), N.value, ref S[28], (pxHeight_39 * 0.9d));
}
return default(Val);
}
public static Val spawn_19(Val p_40, Val v_41, Val p4_2) { Val o_42 = J.Def(p4_2) ? p4_2 : (Val)J.O0();
double i_43 = cursor_12;
_ = (cursor_12 = ((cursor_12 + 1d) % MAX_2));
_ = J.SetK(pos_3, (i_43 * 3d), J.X(p_40, ref S[29]));
_ = J.SetK(pos_3, ((i_43 * 3d) + 1d), J.Y(p_40, ref S[30]));
_ = J.SetK(pos_3, ((i_43 * 3d) + 2d), J.Z(p_40, ref S[31]));
_ = J.SetK(vel_6, (i_43 * 3d), J.X(v_41, ref S[32]));
_ = J.SetK(vel_6, ((i_43 * 3d) + 1d), J.Y(v_41, ref S[33]));
_ = J.SetK(vel_6, ((i_43 * 3d) + 2d), J.Z(v_41, ref S[34]));
_ = J.M(tc_18, N.set, ref S[35], (J.NN(out Val t5, J.Get(o_42, N.color, ref S[36])) ? t5 : (Val)(16777215d)));
_ = J.SetK(col_4, (i_43 * 3d), J.Get(tc_18, N.r, ref S[37]));
_ = J.SetK(col_4, ((i_43 * 3d) + 1d), J.Get(tc_18, N.g, ref S[38]));
_ = J.SetK(col_4, ((i_43 * 3d) + 2d), J.Get(tc_18, N.b, ref S[39]));
_ = J.SetK(life_7, i_43, J.SetK(maxLife_8, i_43, (J.NN(out Val t6, J.Get(o_42, N.life, ref S[40])) ? J.N(t6) : 0.8d)));
_ = J.SetK(grav_9, i_43, (J.NN(out Val t7, J.Get(o_42, N.gravity, ref S[41])) ? J.N(t7) : 0d));
_ = J.SetK(size0_10, i_43, (J.NN(out Val t8, J.Get(o_42, N.size, ref S[42])) ? t8 : (Val)(0.4d)));
_ = J.SetK(drag_11, i_43, (J.NN(out Val t9, J.Get(o_42, N.drag, ref S[43])) ? J.N(t9) : 1.5d));
return default(Val);
}
public static Val burst_22(Val p_44, Val p5_1) { Val o_45 = J.Def(p5_1) ? p5_1 : (Val)J.O0();
Val n_46 = (J.NN(out Val t10, J.Get(o_45, N.n, ref S[44])) ? t10 : (Val)(16d));
double sp_47 = (J.NN(out Val t11, J.Get(o_45, N.speed, ref S[45])) ? J.N(t11) : 4d);
Val spread_48 = (J.NN(out Val t12, J.Get(o_45, N.spread, ref S[46])) ? t12 : (Val)(0.2d));
{ double k_49 = 0d;
for (; (k_49 < J.N(n_46)); k_49++) { { double a_50 = (Lib.Random() * 6.283d);
double u_51 = ((Lib.Random() * 2d) - 1d);
double s_52 = Math.Sqrt((1d - (u_51 * u_51)));
double m_53 = (sp_47 * (0.35d + (Lib.Random() * 0.65d)));
_ = J.M(tv_21, N.set, ref S[47], ((Lib.Cos(a_50) * s_52) * m_53), J.Add((Val)(((J.T(J.Get(o_45, N.flat, ref S[48])) ? (Math.Abs(u_51) * 0.25d) : u_51) * m_53)), (J.NN(out Val t13, J.Get(o_45, N.up, ref S[49])) ? t13 : (Val)(0d))), ((Lib.Sin(a_50) * s_52) * m_53));
_ = J.M(tp_20, N.set, ref S[50], (J.Xn(p_44, ref S[51]) + ((Lib.Random() - 0.5d) * J.N(spread_48))), (J.Yn(p_44, ref S[52]) + ((Lib.Random() - 0.5d) * J.N(spread_48))), (J.Zn(p_44, ref S[53]) + ((Lib.Random() - 0.5d) * J.N(spread_48))));
_ = spawn_19(tp_20, tv_21, (Val)J.O0().Spread(o_45).Put(N.life, ((J.NN(out Val t14, J.Get(o_45, N.life, ref S[54])) ? J.N(t14) : 0.8d) * (0.6d + (Lib.Random() * 0.6d)))).Put(N.size, (J.N((J.NN(out Val t15, J.Get(o_45, N.size, ref S[55])) ? t15 : (Val)(0.4d))) * (0.6d + (Lib.Random() * 0.8d)))));
} } }
return default(Val);
}
public static Val updateFx_23(double dt_54) { if (J.T(Lib.Quick_sparks(life_7, dat_5, drag_11, vel_6, grav_9, pos_3, size0_10, maxLife_8, dt_54))) { return default(Val);
}
{ double i_56 = 0d;
for (; (i_56 < 0d); i_56++) { { if ((J.N(J.At(life_7, i_56)) <= 0d)) { if (!J.Eq(J.At(dat_5, ((i_56 * 2d) + 1d)), (Val)(0d))) { _ = J.SetK(dat_5, ((i_56 * 2d) + 1d), 0d);
_ = J.SetK(dat_5, (i_56 * 2d), 0d);
}
continue;
}
_ = J.SetK(life_7, i_56, (J.N(J.GetK(life_7, i_56)) - dt_54));
double d_57 = Lib.Max(0d, (1d - (J.N(J.At(drag_11, i_56)) * dt_54)));
_ = J.SetK(vel_6, J.Tmp(out double t16, (i_56 * 3d)), (J.N(J.GetK(vel_6, t16)) * d_57));
_ = J.SetK(vel_6, J.Tmp(out double t17, ((i_56 * 3d) + 2d)), (J.N(J.GetK(vel_6, t17)) * d_57));
_ = J.SetK(vel_6, ((i_56 * 3d) + 1d), ((J.N(J.At(vel_6, ((i_56 * 3d) + 1d))) * d_57) - (J.N(J.At(grav_9, i_56)) * dt_54)));
_ = J.SetK(pos_3, J.Tmp(out double t18, (i_56 * 3d)), J.Add(J.GetK(pos_3, t18), (Val)((J.N(J.At(vel_6, (i_56 * 3d))) * dt_54))));
_ = J.SetK(pos_3, J.Tmp(out double t19, ((i_56 * 3d) + 1d)), J.Add(J.GetK(pos_3, t19), (Val)((J.N(J.At(vel_6, ((i_56 * 3d) + 1d))) * dt_54))));
_ = J.SetK(pos_3, J.Tmp(out double t20, ((i_56 * 3d) + 2d)), J.Add(J.GetK(pos_3, t20), (Val)((J.N(J.At(vel_6, ((i_56 * 3d) + 2d))) * dt_54))));
double t_58 = Lib.Max(0d, (J.N(J.At(life_7, i_56)) / J.N(J.At(maxLife_8, i_56))));
_ = J.SetK(dat_5, (i_56 * 2d), (J.N(J.At(size0_10, i_56)) * (0.4d + (0.6d * t_58))));
_ = J.SetK(dat_5, ((i_56 * 2d) + 1d), Lib.Min(1d, (t_58 * 2.2d)));
} } }
Val g_55 = J.Get(points_13, N.geometry, ref S[56]);
_ = J.Set(J.Get(J.Get(g_55, N.attributes, ref S[59]), N.position, ref S[60]), N.needsUpdate, ref S[61], true);
_ = J.Set(J.Get(J.Get(g_55, N.attributes, ref S[64]), N.color, ref S[65]), N.needsUpdate, ref S[66], true);
_ = J.Set(J.Get(J.Get(g_55, N.attributes, ref S[69]), N.aDat, ref S[70]), N.needsUpdate, ref S[71], true);
return default(Val);
}
public static Val glowSprite_24(Val color_59, double size_60, double opacity_61) { Val s_62 = (Val)new Three.Sprite((Val)new Three.SpriteMaterial(J.O(L4, J.Get(GLOW_15, N.tex, ref S[72]), color_59, true, opacity_61, Three.AdditiveBlending, false, false)));
_ = J.M(J.Get(s_62, N.scale, ref S[73]), N.setScalar, ref S[74], size_60);
return s_62;
}
public static Val spellOrb_26(double color_63, double size_64) { Val s_65 = glowSprite_24((Val)(color_63), size_64, 1d);
_ = (orbGeo_25 = (J.T(out Val t24, orbGeo_25) ? t24 : (Val)new Three.IcosahedronGeometry(1d, 2d)));
Val c_66 = (Val)new Three.Color(color_63);
Val core_67 = (Val)new Three.Mesh(orbGeo_25, (Val)new Three.MeshBasicMaterial(J.O(L5, J.M(J.M(c_66, N.clone, ref S[75]), N.lerp, ref S[76], (Val)new Three.Color(16777215d), 0.35d), false, false)));
Val rim_68 = (Val)new Three.Mesh(orbGeo_25, (Val)new Three.MeshBasicMaterial(J.O(L6, J.M(J.M(c_66, N.clone, ref S[77]), N.multiplyScalar, ref S[78], 0.25d), Three.BackSide, false)));
_ = J.M(J.Get(core_67, N.scale, ref S[79]), N.setScalar, ref S[80], 0.15d);
_ = J.M(J.Get(rim_68, N.scale, ref S[81]), N.setScalar, ref S[82], 0.19d);
_ = J.M(s_65, N.add, ref S[83], core_67, rim_68);
return s_65;
}
public static Val tickBeacons_28(double dt_69) { _ = J.Set(beaconT_27, N.value, ref S[85], J.Add(J.Get(beaconT_27, N.value, ref S[84]), (Val)(dt_69)));
return default(Val);
}
public static Val lightBeam_29(Val color_70, Val p10_1, double r_72) { Val h_71 = J.Def(p10_1) ? p10_1 : (Val)(16d);
Val geo_73 = (Val)new Three.CylinderGeometry((r_72 * 0.55d), r_72, h_71, 16d, 1d, true);
_ = J.M(geo_73, N.translate, ref S[86], 0d, (J.N(h_71) / 2d), 0d);
Val mat_74 = (Val)new Three.ShaderMaterial(J.O(L7, true, false, Three.DoubleSide, Three.AdditiveBlending, false, J.O(L8, J.O(L1, (Val)new Three.Color(color_70)), beaconT_27, J.O(L1, 1d)), "varying vec2 vUv; varying vec3 vN; varying vec3 vV; void main(){ vUv = uv; vec4 w = modelViewMatrix * vec4(position, 1.0); vN = normalize(normalMatrix * normal); vV = normalize(-w.xyz); gl_Position = projectionMatrix * w; }", "uniform vec3 uCol; uniform float uT, uA; varying vec2 vUv; varying vec3 vN; varying vec3 vV;\n      void main(){ float edge = pow(abs(dot(vN, vV)), 1.5); float up = pow(1.0 - vUv.y, 1.4); float wave = 0.75 + 0.25 * sin(uT * 2.0 - vUv.y * 9.0);\n        gl_FragColor = vec4(uCol * edge * up * wave * 0.55 * uA, 1.0); }"));
Val m_75 = (Val)new Three.Mesh(geo_73, mat_74);
_ = J.Set(m_75, N.renderOrder, ref S[87], 18d);
_ = J.Set(m_75, N.frustumCulled, ref S[88], true);
return m_75;
}
}
}
