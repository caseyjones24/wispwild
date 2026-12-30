// Written by unity/tools/translate from src/glim.js. Do not edit: change the browser game and run the tool again.
#pragma warning disable
using System;
using Unity.IL2CPP.CompilerServices;

namespace Wisp.Js {
[Il2CppSetOption(Option.NullChecks, false), Il2CppSetOption(Option.ArrayBoundsChecks, false)]
public static class M_glim {
static readonly Site[] S = new Site[933];
static readonly Lit L0 = new Lit(N.home, N.pos, N.vel, N.st, N.holder, N.ph, N.lay, N.@out);
static readonly Lit L1 = new Lit(N.pos, N.r, N.need, N.m, N.dead, N.lights, N.hitT);
static readonly Lit L2 = new Lit(N.transparent, N.depthWrite, N.blending, N.uniforms, N.vertexShader, N.fragmentShader);
static readonly Lit L3 = new Lit(N.uT, N.uH);
static readonly Lit L4 = new Lit(N.value);
static readonly Lit L5 = new Lit(N.transparent, N.side, N.uniforms, N.vertexShader, N.fragmentShader);
static readonly Lit L6 = new Lit(N.uTime, N.uK, N.uHit);
static readonly Lit L7 = new Lit(N.n, N.color, N.speed, N.life, N.size);
static readonly Lit L8 = new Lit(N.n, N.color, N.speed, N.life, N.size, N.up);
static readonly Lit L9 = new Lit(N.x, N.y, N.z);
static readonly Lit L10 = new Lit(N.color, N.life, N.size);
static readonly Lit L11 = new Lit(N.grounded, N.standingOn, N.launched, N.jumpsUsed, N.doubled, N.airDodged, N.airDodges, N.airT, N.coyote, N.longJ);
static readonly Lit L12 = new Lit(N.color);
public static Val v_13;
public static double COMET_14;
public static double WAVE_15;
public static double DOME_16;
public static Val SC_17;
public static Val TRAILS_18;
public static Val CLOTS_19;
public static readonly Cls Glim_20 = new Cls("Glim");
static Arr kept123;
internal static bool begun;
// As before the first start: nothing of the last one is held on to.
public static void Again() { begun = false; v_13 = default(Val); COMET_14 = default(double); WAVE_15 = default(double); DOME_16 = default(double); SC_17 = default(Val); TRAILS_18 = default(Val); CLOTS_19 = default(Val); }
public static void Init() { if (begun) return; begun = true;
M_world.Init();
M_fx.Init();
M_audio.Init();
M_input.Init();
M_entities.Init();
Main();
}
static Val Main() { Val self = default(Val);
v_13 = (Val)new Three.Vector3();
COMET_14 = 100d;
WAVE_15 = 68d;
DOME_16 = 13d;
SC_17 = J.A(0d, 2d, 4d, 7d, 9d);
TRAILS_18 = J.A(J.A(0d, (-27d), 3d, 2d, 1d), J.A(0d, (-22d), 3d, 2d, 1d), J.A((-5d), (-17d), 3d, 3d, 1d), J.A(6d, (-14d), 3d, 3d, 1d), J.A((-15d), (-20d), 4d, 3d, 2.6d), J.A(15d, (-22d), 4d, 3d, 2.6d), J.A((-33d), 4d, 4d, 4d, 1d), J.A(34d, 8d, 4d, 4d, 1d), J.A((-22d), 10d, 4d, 4d, 2.6d), J.A(22d, 24d, 4d, 4d, 1d), J.A((-8d), 26d, 4d, 4d, 2.6d), J.A(8d, 34d, 4d, 4d, 1d), J.A((-24d), 38d, 4d, 3d, 1d));
CLOTS_19 = J.A(J.A((-15d), (-4d), 8d, 5d), J.A(12d, (-4d), 14d, 5d), J.A((-26d), (-6d), 22d, 7d), J.A(26d, 2d, 30d, 8d), J.A(28d, (-10d), 38d, 8d), J.A((-32d), 12d, 46d, 8d), J.A(0d, 33d, 55d, 10d), J.A((-14d), 17d, 66d, 10d), J.A(14d, 22d, 78d, 11d));
Glim_20.Setup(default(Val));
Glim_20.ctor = (Fn)J.F2(Glim_20_ctor).o;
Glim_20.Method(N.start, J.F1(Glim_20_start));
Glim_20.Method(N.stop, J.F0(Glim_20_stop));
Glim_20.Method(N.giveAll, J.F0(Glim_20_giveAll));
Glim_20.Getter(N.n, J.F0(Glim_20_get_n));
Glim_20.Getter(N.taken, J.F0(Glim_20_get_taken));
Glim_20.Getter(N.busy, J.F0(Glim_20_get_busy));
Glim_20.Getter(N.T, J.F0(Glim_20_get_T));
Glim_20.Getter(N.after, J.F0(Glim_20_get_after));
Glim_20.Getter(N.comet, J.F0(Glim_20_get_comet));
Glim_20.Getter(N.on, J.F0(Glim_20_get_on));
Glim_20.Method(N.settle, J.F0(Glim_20_settle));
Glim_20.Method(N.star, J.F2(Glim_20_star));
Glim_20.Getter(N.r, J.F0(Glim_20_get_r));
Glim_20.Method(N.fireAt, J.F0(Glim_20_fireAt));
Glim_20.Method(N.waterAt, J.F0(Glim_20_waterAt));
Glim_20.Method(N.solidHit, J.F1(Glim_20_solidHit));
Glim_20.Method(N.interact, J.F0(Glim_20_interact));
Glim_20.Method(N.targets, J.F0(Glim_20_targets));
Glim_20.Method(N.gust, J.F1(Glim_20_gust));
Glim_20.Method(N.fears, J.F1(Glim_20_fears));
Glim_20.Method(N.shield, J.F0(Glim_20_shield));
Glim_20.Method(N.free, J.F2(Glim_20_free));
Glim_20.Method(N.pop, J.F1(Glim_20_pop));
Glim_20.Method(N.update, J.F1(Glim_20_update));
Glim_20.Method(N.join, J.F1(Glim_20_join));
Glim_20.Method(N.boost, J.F2(Glim_20_boost));
Glim_20.Method(N.breakIt, J.F0(Glim_20_breakIt));
return default(Val);
}
public static Val Glim_20_ctor(Val self, Val G_23, Val field_24) { double seed_26 = default(double);
_ = J.Set(self, N.G, ref S[0], G_23);
_ = J.Set(self, N.t, ref S[1], 0d);
_ = J.Set(self, N.stage, ref S[2], 0d);
_ = J.Set(self, N.all, ref S[3], J.A());
_ = J.Set(self, N.clots, ref S[4], J.A());
Val c_25 = J.Set(self, N.c, ref S[6], (J.T(out Val t1, (J.NN(out Val t2, field_24) ? J.Get(t2, N.c, ref S[5]) : default(Val))) ? t1 : M_world.P_147((Val)("dusk"), 0d, 4d, 0d)));
_ = J.Set(self, N.lv, ref S[8], (J.T(out Val t3, (J.NN(out Val t4, field_24) ? J.Get(t4, N.lv, ref S[7]) : default(Val))) ? t3 : (Val)("dusk")));
_ = J.Set(self, N.need, ref S[10], (J.T(out Val t5, (J.NN(out Val t6, field_24) ? J.Get(t6, N.need, ref S[9]) : default(Val))) ? t5 : (Val)(COMET_14)));
seed_26 = 11d;
double rand_27() => ((seed_26 = ((seed_26 * 16807d) % 2147483647d)) / 2147483647d);
Val add_28(Val home_30, Val holder_31) { Val g_32 = J.O(L0, home_30, J.M(home_30, N.clone, ref S[11]), (Val)new Three.Vector3(), (J.T(holder_31) ? "held" : "wait"), holder_31, (rand_27() * 6.28d), rand_27(), 0d);
_ = J.M(J.Get(self, N.all, ref S[12]), N.push, ref S[13], g_32);
return g_32;
}
if (J.T(field_24)) { { Arr t7 = J.It(J.Get(field_24, N.lights, ref S[14])); for (int it7 = 0; it7 < t7.n; it7++) { Val l_33 = t7.a[it7];
{ Val g_34 = add_28(J.Get(l_33, N.home, ref S[15]), default(Val));
_ = J.Set(g_34, N.col, ref S[17], J.Get(l_33, N.col, ref S[16]));
_ = J.Set(g_34, N.st, ref S[18], "off");
} } }
} else { { Arr t8 = J.It(TRAILS_18); for (int it8 = 0; it8 < t8.n; it8++) { Val x_35 = J.At(t8.a[it8], 0d);
Val z_36 = J.At(t8.a[it8], 1d);
Val n_37 = J.At(t8.a[it8], 2d);
Val sp_38 = J.At(t8.a[it8], 3d);
Val h_39 = J.At(t8.a[it8], 4d);
{ { double i_40 = 0d;
for (; (i_40 < J.N(n_37)); i_40++) { { Val q_41 = M_world.P_147((Val)("dusk"), J.N(J.Add(x_35, (Val)(((rand_27() - 0.5d) * J.N(sp_38))))), J.N(J.Add(z_36, (Val)(((rand_27() - 0.5d) * J.N(sp_38))))), 0d);
_ = J.Set(q_41, N.y, ref S[20], J.Add(J.Y(q_41, ref S[19]), J.Add(h_39, (Val)((rand_27() * 0.6d)))));
_ = add_28(q_41, default(Val));
} } }
} } }
}
if (!J.T(field_24)) { { Arr t9 = J.It(J.Get(G_23, N.lanterns, ref S[21])); for (int it9 = 0; it9 < t9.n; it9++) { Val l_42 = t9.a[it9];
{ if ((!J.T(J.Get(l_42, N.eternal, ref S[22])) && !J.Eq(J.Get(l_42, N.isle, ref S[23]), (Val)("home")))) { _ = J.Set(l_42, N.shy, ref S[27], J.M(J.A(0d, 1d), N.map, ref S[24], J.F0((_4) => add_28(J.M(J.Get(l_42, N.top, ref S[25]), N.clone, ref S[26]), l_42))));
}
} } }
}
if (!J.T(field_24)) { { double i_43 = 0d;
Val j_44 = J.Get(J.Get(G_23, N.home, ref S[28]), N.jar, ref S[29]);
for (; (i_43 < J.N(J.Get(j_44, N.n, ref S[31]))); i_43++) { { _ = add_28(J.M(J.M(J.Get(j_44, N.pos, ref S[32]), N.clone, ref S[33]), N.setY, ref S[34], (J.Yn(J.Get(j_44, N.pos, ref S[35]), ref S[36]) + 1.2d)), j_44);
} } }
}
if (!J.T(field_24)) { { Arr t10 = J.It(CLOTS_19); for (int it10 = 0; it10 < t10.n; it10++) { Val x_45 = J.At(t10.a[it10], 0d);
Val z_46 = J.At(t10.a[it10], 1d);
Val need_47 = J.At(t10.a[it10], 2d);
Val n_48 = J.At(t10.a[it10], 3d);
{ Val pos_49 = M_world.P_147((Val)("dusk"), J.N(x_45), J.N(z_46), 0d);
double r_50 = (1.6d + (J.N(need_47) * 0.036d));
Val m_51 = (Val)new Three.Mesh(clotGeo_21(need_47), M_entities.gloomMat_58(default(Val)));
_ = J.Set(J.Tmp(out Val t11, J.M(J.Get(m_51, N.position, ref S[37]), N.copy, ref S[38], pos_49)), N.y, ref S[40], (J.Yn(t11, ref S[39]) + (r_50 * 0.55d)));
_ = J.M(J.Get(m_51, N.scale, ref S[41]), N.setScalar, ref S[42], r_50);
_ = J.Set(m_51, N.castShadow, ref S[43], true);
_ = J.M(J.Get(G_23, N.scene, ref S[44]), N.add, ref S[45], m_51);
Val cl_52 = J.O(L1, pos_49, r_50, need_47, m_51, false, J.A(), 0d);
{ double i_53 = 0d;
for (; (i_53 < J.N(n_48)); i_53++) { { _ = J.M(J.Get(cl_52, N.lights, ref S[46]), N.push, ref S[47], add_28(J.M(J.M(pos_49, N.clone, ref S[48]), N.setY, ref S[49], (J.Yn(pos_49, ref S[50]) + 1.2d)), cl_52));
} } }
_ = J.M(J.Get(self, N.clots, ref S[51]), N.push, ref S[52], cl_52);
} } }
}
_ = J.Set(self, N.foes, ref S[57], (J.T(field_24) ? J.A() : J.M(J.Get(G_23, N.gloomlings, ref S[53]), N.filter, ref S[54], J.F1((_5, g_54) => (Val)((J.Eq(J.Get(g_54, N.isle, ref S[55]), (Val)("dusk")) && !J.T(J.Get(g_54, N.chief, ref S[56]))))))));
{ Arr t13 = J.It(J.Get(self, N.foes, ref S[58])); for (int it13 = 0; it13 < t13.n; it13++) { Val f_55 = t13.a[it13];
{ _ = J.Set(f_55, N.need, ref S[60], (J.T(J.Get(f_55, N.hover, ref S[59])) ? 20d : (J.Is(f_55, (Val)M_entities.Gloomshell_78) ? 32d : 8d)));
_ = J.Set(f_55, N.lights, ref S[62], J.A(add_28(J.Get(f_55, N.pos, ref S[61]), f_55)));
if ((J.N(J.Get(f_55, N.need, ref S[64])) > 10d)) { _ = J.M(J.Get(f_55, N.lights, ref S[65]), N.push, ref S[66], add_28(J.Get(f_55, N.pos, ref S[67]), f_55));
}
} } }
_ = J.Set(self, N.cap, ref S[69], J.Len(J.Get(self, N.all, ref S[68])));
Val geo_29 = (Val)new Three.BufferGeometry();
_ = J.Set(self, N.arr, ref S[71], Lib.New_Float32Array((J.N(J.Get(self, N.cap, ref S[70])) * 3d)));
_ = J.M(geo_29, N.setAttribute, ref S[72], "position", (Val)new Three.BufferAttribute(J.Get(self, N.arr, ref S[73]), 3d));
_ = J.Set(self, N.size, ref S[75], Lib.New_Float32Array(J.Get(self, N.cap, ref S[74])));
_ = J.M(geo_29, N.setAttribute, ref S[76], "aS", (Val)new Three.BufferAttribute(J.Get(self, N.size, ref S[77]), 1d));
{ Val k_56 = default(Val);
Val a_57 = default(Val);
k_56 = (Val)new Three.Color();
a_57 = Lib.New_Float32Array((J.N(J.Get(self, N.cap, ref S[78])) * 3d));
_ = J.M(J.Get(self, N.all, ref S[79]), N.forEach, ref S[80], J.F2((_6, g_58, i_59) => { _ = J.M(k_56, N.set, ref S[81], (J.T(out Val t14, J.Get(g_58, N.col, ref S[82])) ? t14 : (Val)(16754768d)));
_ = J.M(a_57, N.set, ref S[83], J.A(J.Get(k_56, N.r, ref S[84]), J.Get(k_56, N.g, ref S[85]), J.Get(k_56, N.b, ref S[86])), (J.N(i_59) * 3d));
return default(Val);
}));
_ = J.M(geo_29, N.setAttribute, ref S[87], "aC", (Val)new Three.BufferAttribute(a_57, 3d));
}
_ = J.Set(self, N.points, ref S[89], (Val)new Three.Points(geo_29, (Val)new Three.ShaderMaterial(J.O(L2, true, false, Three.AdditiveBlending, J.O(L3, J.O(L4, J.Get(M_fx.GLOW_15, N.tex, ref S[88])), J.O(L4, 700d)), "attribute float aS; attribute vec3 aC; varying vec3 vC; uniform float uH; void main(){ vC = aC; vec4 p = modelViewMatrix * vec4(position, 1.0); gl_Position = projectionMatrix * p; gl_PointSize = aS * uH / max(1.0, -p.z); }", "uniform sampler2D uT; varying vec3 vC; void main(){ float a = texture2D(uT, gl_PointCoord).a, k = smoothstep(0.35, 0.05, length(gl_PointCoord - 0.5)); gl_FragColor = vec4(mix(vC, vec3(1.0, 0.96, 0.8), k * 0.8) * (a * 0.7 + k * 0.9), 1.0); }"))));
_ = J.Set(J.Get(self, N.points, ref S[91]), N.frustumCulled, ref S[92], false);
_ = J.Set(J.Get(J.Get(self, N.points, ref S[96]), N.userData, ref S[97]), N.level, ref S[98], J.Get(self, N.lv, ref S[95]));
_ = J.Set(J.Get(self, N.points, ref S[100]), N.renderOrder, ref S[101], 18d);
_ = J.M(J.Get(G_23, N.scene, ref S[102]), N.add, ref S[103], J.Get(self, N.points, ref S[104]));
_ = J.Set(self, N.aura, ref S[105], M_fx.glowSprite_24((Val)(16760944d), 1d, 0d));
_ = J.Set(J.Get(J.Get(self, N.aura, ref S[108]), N.userData, ref S[109]), N.global, ref S[110], true);
_ = J.M(J.Get(G_23, N.scene, ref S[111]), N.add, ref S[112], J.Get(self, N.aura, ref S[113]));
if (!J.T(field_24)) { Val g_60 = (Val)new Three.IcosahedronGeometry(1d, 12d);
Val m_61 = J.Set(self, N.domeMat, ref S[114], (Val)new Three.ShaderMaterial(J.O(L5, true, Three.DoubleSide, J.O(L6, J.O(L4, 0d), J.O(L4, 0d), J.O(L4, (Val)new Three.Vector4(0d, 0d, 0d, 0d))), "varying vec3 vN, vP, vE; uniform float uTime; void main(){ float w = sin(position.x * 7.0 + uTime) * sin(position.y * 6.0 - uTime * 0.7) * sin(position.z * 8.0 + uTime * 0.4); vec4 p = modelMatrix * vec4(position * (1.0 + w * 0.045), 1.0); vP = p.xyz; vN = normalize(position); vE = normalize(cameraPosition - p.xyz); gl_Position = projectionMatrix * viewMatrix * p; }", "varying vec3 vN, vP, vE; uniform float uTime, uK; uniform vec4 uHit; void main(){ float f = pow(1.0 - abs(dot(vN, vE)), 2.2), s = sin(vP.y * 1.3 + sin(vP.x * 0.6 + uTime * 0.5) * 2.0 + sin(vP.z * 0.5) * 2.0 - uTime * 0.6) * 0.5 + 0.5; vec3 c = mix(vec3(0.012, 0.008, 0.03), vec3(0.04, 0.02, 0.1), s * 0.7) + vec3(0.3, 0.17, 0.66) * f * 0.6; float h = uHit.w * smoothstep(7.0, 0.0, distance(vP, uHit.xyz)); c += vec3(1.0, 0.62, 0.25) * h; gl_FragColor = vec4(c, (0.97 - 0.5 * h) * (1.0 - uK)); }")));
_ = J.Set(self, N.dome, ref S[115], (Val)new Three.Mesh(g_60, m_61));
_ = J.Set(J.Tmp(out Val t19, J.M(J.Get(J.Get(self, N.dome, ref S[116]), N.position, ref S[117]), N.copy, ref S[118], c_25)), N.y, ref S[120], (J.Yn(t19, ref S[119]) - 1d));
_ = J.M(J.Get(J.Get(self, N.dome, ref S[121]), N.scale, ref S[122]), N.setScalar, ref S[123], DOME_16);
_ = J.Set(J.Get(J.Get(self, N.dome, ref S[126]), N.userData, ref S[127]), N.crisp, ref S[128], true);
_ = J.M(J.Get(G_23, N.scene, ref S[129]), N.add, ref S[130], J.Get(self, N.dome, ref S[131]));
}
if ((!J.T(field_24) && J.T(J.Get(J.Get(G_23, N.state, ref S[132]), N.heart5, ref S[133])))) { _ = J.M(self, N.settle, ref S[134]);
}
return default(Val);
}
public static Val Glim_20_start(Val self, Val wait_62) { _ = J.Set(self, N.stage, ref S[135], 0d);
_ = J.M(J.Get(self, N.all, ref S[136]), N.forEach, ref S[137], J.F2((_8, g_63, i_64) => { _ = J.Set(g_63, N.st, ref S[138], "come");
_ = J.Set(g_63, N.wait, ref S[139], J.Add(wait_62, (Val)((J.N(i_64) * 0.05d))));
_ = J.Set(J.Tmp(out Val t21, J.M(J.Get(g_63, N.pos, ref S[140]), N.copy, ref S[141], J.Get(g_63, N.home, ref S[142]))), N.y, ref S[144], (J.Yn(t21, ref S[143]) + (60d + ((J.N(i_64) % 7d) * 4d))));
return default(Val);
}));
return default(Val);
}
public static Val Glim_20_stop(Val self) { _ = J.Set(self, N.count, ref S[145], 0d);
_ = J.Set(self, N.foes, ref S[146], J.A());
{ Arr t22 = J.It(J.Get(self, N.all, ref S[147])); for (int it22 = 0; it22 < t22.n; it22++) { Val g_65 = t22.a[it22];
{ _ = J.Set(g_65, N.st, ref S[148], "off");
} } }
return default(Val);
}
public static Val Glim_20_giveAll(Val self) { double k_66 = default(double);
_ = J.Set(self, N.stage, ref S[149], 2d);
_ = J.Set(self, N.foes, ref S[150], J.A());
k_66 = 0d;
_ = J.M(J.Get(self, N.all, ref S[151]), N.forEach, ref S[152], J.F2((_11, g_67, i_68) => { _ = J.M(self, N.star, ref S[153], g_67, i_68);
_ = J.Set(g_67, N.wait, ref S[155], (1.2d + (J.N((J.Eq(J.Get(g_67, N.st, ref S[154]), (Val)("with")) ? (Val)(k_66++) : i_68)) * 0.03d)));
_ = J.Set(g_67, N.st, ref S[156], "give");
return default(Val);
}));
return default(Val);
}
public static Val Glim_20_get_n(Val self) { return (J.T(out Val t23, J.Get(self, N.count, ref S[157])) ? t23 : (Val)(0d));
}
public static Val Glim_20_get_taken(Val self) { return (Val)(((J.N(J.Get(self, N.stage, ref S[159])) > 0d) || !!J.T(J.Get(J.Get(J.Get(self, N.G, ref S[160]), N.state, ref S[161]), N.heart5, ref S[162]))));
}
public static Val Glim_20_get_busy(Val self) { return (Val)((J.Eq(J.Get(self, N.stage, ref S[163]), (Val)(2d)) || ((J.N(J.Get(self, N.t, ref S[166])) - J.N((J.NN(out Val t27, J.Get(self, N.landT, ref S[167])) ? t27 : (Val)((-99d))))) < 6d)));
}
public static Val Glim_20_get_T(Val self) { return J.Get(self, N.c, ref S[168]);
}
public static Val Glim_20_get_after(Val self) { return (Val)("Look up");
}
public static Val Glim_20_get_comet(Val self) { return (Val)((J.Eq(J.Get(self, N.stage, ref S[169]), (Val)(0d)) && J.Ge(J.Get(self, N.count, ref S[172]), J.Get(self, N.need, ref S[173]))));
}
public static Val Glim_20_get_on(Val self) { return (Val)((J.Eq(J.Get(J.Get(self, N.G, ref S[174]), N.level, ref S[175]), J.Get(self, N.lv, ref S[176])) && (J.N(J.Get(self, N.stage, ref S[178])) < 2d)));
}
public static Val Glim_20_settle(Val self) { _ = J.Set(self, N.stage, ref S[179], 3d);
_ = J.Set(self, N.count, ref S[180], 0d);
_ = J.Set(J.Get(self, N.dome, ref S[182]), N.visible, ref S[183], false);
{ Arr t31 = J.It(J.Get(self, N.clots, ref S[184])); for (int it31 = 0; it31 < t31.n; it31++) { Val c_69 = t31.a[it31];
{ _ = J.Set(c_69, N.dead, ref S[185], true);
_ = J.Set(J.Get(c_69, N.m, ref S[187]), N.visible, ref S[188], false);
} } }
_ = J.M(J.Get(self, N.all, ref S[189]), N.forEach, ref S[190], J.F2((_20, g_70, i_71) => { _ = J.Set(g_70, N.st, ref S[191], "sky");
_ = J.M(self, N.star, ref S[192], g_70, i_71);
_ = J.M(J.Get(g_70, N.pos, ref S[193]), N.copy, ref S[194], J.Get(g_70, N.to, ref S[195]));
return default(Val);
}));
return default(Val);
}
public static Val Glim_20_star(Val self, Val g_72, Val i_73) { double a_74 = (J.N(i_73) * 2.39996d);
double r_75 = (16d + (Math.Sqrt((J.N(i_73) / J.N(J.Get(self, N.cap, ref S[196])))) * 95d));
_ = J.Set(g_72, N.to, ref S[205], J.M((J.T(out Val t33, J.Get(g_72, N.to, ref S[197])) ? t33 : (Val)new Three.Vector3()), N.set, ref S[198], (J.Xn(J.Get(self, N.c, ref S[199]), ref S[200]) + (Lib.Cos(a_74) * r_75)), (((J.Yn(J.Get(self, N.c, ref S[201]), ref S[202]) + 46d) + (Lib.Sin((J.N(i_73) * 1.7d)) * 9d)) + ((110d - r_75) * 0.12d)), (J.Zn(J.Get(self, N.c, ref S[203]), ref S[204]) + (Lib.Sin(a_74) * r_75))));
return default(Val);
}
public static Val Glim_20_get_r(Val self) { return (Val)((J.T(J.Get(self, N.count, ref S[206])) ? (3.2d + Math.Sqrt(J.N(J.Get(self, N.count, ref S[207])))) : 0d));
}
public static Val Glim_20_fireAt(Val self) { return (Val)(false);
}
public static Val Glim_20_waterAt(Val self) { return (Val)(false);
}
public static Val Glim_20_solidHit(Val self, Val pos_76) { return (Val)(((J.Eq(J.Get(self, N.stage, ref S[208]), (Val)(0d)) && J.Eq(J.Get(J.Get(self, N.G, ref S[209]), N.level, ref S[210]), (Val)("dusk"))) && (J.N(J.M(pos_76, N.distanceTo, ref S[214], J.Get(J.Get(self, N.dome, ref S[215]), N.position, ref S[216]))) < DOME_16)));
}
public static Val Glim_20_interact(Val self) { return Val.Null;
}
public static Val Glim_20_targets(Val self) { return default(Val);
}
public static Val Glim_20_gust(Val self, Val pl_77) { if (!J.T(J.Get(self, N.on, ref S[217]))) { return default(Val);
}
{ Arr t35 = J.It(J.Get(self, N.all, ref S[218])); for (int it35 = 0; it35 < t35.n; it35++) { Val g_78 = t35.a[it35];
{ if (((J.Eq(J.Get(g_78, N.st, ref S[219]), (Val)("wait")) || J.Eq(J.Get(g_78, N.st, ref S[220]), (Val)("loose"))) && (J.N(J.M(J.Get(g_78, N.pos, ref S[224]), N.distanceTo, ref S[225], J.Get(pl_77, N.pos, ref S[226]))) < 15d))) { _ = J.Set(g_78, N.st, ref S[227], "loose");
_ = J.Set(g_78, N.call, ref S[228], 1.2d);
_ = J.Set(g_78, N.@out, ref S[229], 0d);
}
} } }
return default(Val);
}
public static Val Glim_20_fears(Val self, Val f_79) { return (J.T(out Val t36, (J.T(out Val t37, J.Get(self, N.on, ref S[230])) ? (Val)(!J.Eq(J.Get(f_79, N.need, ref S[231]), default(Val))) : t37)) ? (Val)(J.Ge(J.Get(self, N.count, ref S[234]), J.Get(f_79, N.need, ref S[235]))) : t36);
}
public static Val Glim_20_shield(Val self) { Val G_80 = J.Get(self, N.G, ref S[236]);
if ((!J.T(J.Get(self, N.on, ref S[237])) || !J.T(J.Get(self, N.count, ref S[238])))) { return (Val)(false);
}
Val p_81 = J.Get(J.Get(G_80, N.player, ref S[239]), N.pos, ref S[240]);
double k_82 = Lib.Max(3d, Math.Ceiling((J.N(J.Get(self, N.count, ref S[241])) * (J.T(J.Get(self, N.dome, ref S[242])) ? 0.3d : 0.2d))));
double n_83 = 0d;
{ Arr t38 = J.It(J.Get(self, N.all, ref S[243])); for (int it38 = 0; it38 < t38.n; it38++) { Val g_84 = t38.a[it38];
{ if ((J.Eq(J.Get(g_84, N.st, ref S[244]), (Val)("with")) && (n_83 < k_82))) { n_83++;
_ = J.Set(g_84, N.st, ref S[245], "loose");
_ = J.Set(g_84, N.@out, ref S[246], 0d);
_ = J.Set(g_84, N.call, ref S[247], 0d);
_ = J.Set(g_84, N.hold, ref S[248], 0.7d);
double a_85 = (Lib.Random() * 6.28d);
_ = J.M(J.Get(g_84, N.vel, ref S[249]), N.set, ref S[250], (Lib.Cos(a_85) * 9d), (7d + (Lib.Random() * 4d)), (Lib.Sin(a_85) * 9d));
}
} } }
_ = M_audio.sfx_20((Val)("hurt"), 0.6d);
_ = M_audio.sfx_20((Val)("pop"), default(Val));
_ = M_input.rumble_8(0.6d, 0.4d, 200d);
_ = M_fx.burst_22(J.M(J.M(v_13, N.copy, ref S[251], p_81), N.setY, ref S[252], (J.Yn(p_81, ref S[253]) + 1d)), J.O(L7, 24d, 16760944d, 9d, 0.6d, 0.4d));
return (Val)(true);
}
public static Val Glim_20_free(Val self, Val list_86, Val at_87) { _ = J.M(list_86, N.forEach, ref S[254], J.F2((_32, g_88, i_89) => { if (!J.Eq(J.Get(g_88, N.st, ref S[255]), (Val)("held"))) { return default(Val);
}
_ = J.Set(g_88, N.st, ref S[256], "loose");
_ = J.Set(g_88, N.hold, ref S[257], 0.35d);
_ = J.Set(g_88, N.call, ref S[258], 2.5d);
_ = J.Set(g_88, N.@out, ref S[259], 0d);
_ = J.Set(J.Tmp(out Val t39, J.M(J.Get(g_88, N.pos, ref S[260]), N.copy, ref S[261], at_87)), N.y, ref S[263], (J.Yn(t39, ref S[262]) + 1d));
double a_90 = (J.N(i_89) * 2.4d);
_ = J.M(J.Get(g_88, N.vel, ref S[264]), N.set, ref S[265], (Lib.Cos(a_90) * 6d), 7d, (Lib.Sin(a_90) * 6d));
_ = J.Set(g_88, N.home, ref S[269], J.M(J.M(at_87, N.clone, ref S[266]), N.setY, ref S[267], (J.Yn(at_87, ref S[268]) + 1.2d)));
return default(Val);
}));
return default(Val);
}
public static Val Glim_20_pop(Val self, Val c_91) { Val G_92 = J.Get(self, N.G, ref S[270]);
_ = J.Set(c_91, N.dead, ref S[271], true);
_ = J.Set(J.Get(c_91, N.m, ref S[273]), N.visible, ref S[274], false);
_ = J.M(self, N.free, ref S[275], J.Get(c_91, N.lights, ref S[276]), J.Get(c_91, N.pos, ref S[277]));
_ = M_audio.sfx_20((Val)("burn"), default(Val));
_ = M_audio.bell_26((Val)((J.N(J.At(SC_17, (J.N(J.M(J.Get(self, N.clots, ref S[278]), N.indexOf, ref S[279], c_91)) % 5d))) - 12d)), 1d);
_ = J.M(G_92, N.shake, ref S[280], (0.15d + (J.Gn(c_91, N.r, ref S[281]) * 0.05d)));
_ = J.M(G_92, N.hitStop, ref S[282], 0.06d);
_ = M_input.rumble_8(0.7d, 0.6d, 180d);
_ = M_fx.burst_22(J.M(J.M(v_13, N.copy, ref S[283], J.Get(c_91, N.pos, ref S[284])), N.setY, ref S[285], (J.Yn(J.Get(c_91, N.pos, ref S[286]), ref S[287]) + (J.Gn(c_91, N.r, ref S[288]) * 0.6d))), J.O(L7, J.Add((Val)(40d), J.Get(c_91, N.need, ref S[289])), 9067728d, (7d + (J.Gn(c_91, N.r, ref S[290]) * 2d)), 0.8d, 0.7d));
_ = M_fx.burst_22(v_13, J.O(L8, 30d, 16767120d, 6d, 0.9d, 0.4d, 3d));
return default(Val);
}
public static Val Glim_20_update(Val self, Val dt_93) { Val G_94 = default(Val);
Val pl_95 = default(Val);
Val p_96 = default(Val);
Val t_97 = default(Val);
double r_99 = default(double);
double k_100 = default(double);
double spin_101 = default(double);
G_94 = J.Get(self, N.G, ref S[291]);
pl_95 = J.Get(G_94, N.player, ref S[292]);
p_96 = J.Get(pl_95, N.pos, ref S[293]);
_ = J.Set(self, N.t, ref S[295], J.Add(J.Get(self, N.t, ref S[294]), dt_93));
t_97 = J.Get(self, N.t, ref S[296]);
if (!J.Eq(J.Get(G_94, N.level, ref S[297]), J.Get(self, N.lv, ref S[298]))) { _ = J.Set(J.Get(self, N.aura, ref S[300]), N.visible, ref S[301], false);
_ = J.M(self, N.boost, ref S[302], 0d);
return default(Val);
}
if ((((J.T(J.Get(self, N.dome, ref S[303])) && J.Eq(J.Get(self, N.stage, ref S[304]), (Val)(0d))) && J.T(J.Get(J.Get(G_94, N.state, ref S[305]), N.heart5, ref S[306]))) && !J.T(J.Get(G_94, N.cut, ref S[307])))) { _ = J.M(self, N.settle, ref S[308]);
}
_ = J.Set(J.Get(J.Get(J.Get(J.Get(self, N.points, ref S[313]), N.material, ref S[314]), N.uniforms, ref S[315]), N.uH, ref S[316]), N.value, ref S[317], (J.N(Lib.g_innerHeight) * 0.9d));
double n_98 = 0d;
r_99 = J.Gn(self, N.r, ref S[318]);
{ Arr t43 = J.It(J.Get(self, N.all, ref S[319])); for (int it43 = 0; it43 < t43.n; it43++) { Val g_104 = t43.a[it43];
{ if (J.Eq(J.Get(g_104, N.st, ref S[320]), (Val)("with"))) { n_98++;
}
} } }
k_100 = 0d;
spin_101 = (0.6d + Lib.Min(1.2d, (n_98 * 0.012d)));
_ = J.M(J.Get(self, N.all, ref S[321]), N.forEach, ref S[322], J.F2((_35, g_105, i_106) => { Val q_107 = J.Get(g_105, N.pos, ref S[323]);
double s_108 = 0.75d;
if (J.Eq(J.Get(g_105, N.st, ref S[324]), (Val)("held"))) { Val h_109 = J.Get(g_105, N.holder, ref S[325]);
if (J.T((J.T(J.Get(h_109, N.shy, ref S[326])) ? J.Get(h_109, N.lit, ref S[327]) : J.Get(h_109, N.dead, ref S[328])))) { _ = J.M(self, N.free, ref S[329], J.A(g_105), J.Get(h_109, N.pos, ref S[330]));
}
_ = (s_108 = 0d);
} else if (J.Eq(J.Get(g_105, N.st, ref S[331]), (Val)("off"))) { _ = (s_108 = 0d);
} else if (J.Eq(J.Get(g_105, N.st, ref S[332]), (Val)("come"))) { _ = J.Set(g_105, N.wait, ref S[334], (J.N(J.Get(g_105, N.wait, ref S[333])) - J.N(dt_93)));
if ((J.N(J.Get(g_105, N.wait, ref S[336])) > 0d)) { _ = (s_108 = 0d);
} else { _ = (s_108 = 1.4d);
_ = J.Set(q_107, N.y, ref S[341], (J.Yn(q_107, ref S[337]) + ((J.Yn(J.Get(g_105, N.home, ref S[338]), ref S[339]) - J.Yn(q_107, ref S[340])) * Lib.Min(1d, (J.N(dt_93) * 1.6d)))));
if ((J.Yn(q_107, ref S[345]) < (J.Yn(J.Get(g_105, N.home, ref S[346]), ref S[347]) + 0.5d))) { _ = J.Set(g_105, N.st, ref S[348], "wait");
_ = J.Set(g_105, N.@out, ref S[349], 0d);
}
}
} else if (J.Eq(J.Get(g_105, N.st, ref S[350]), (Val)("wait"))) { _ = J.Set(g_105, N.@out, ref S[352], J.Add(J.Get(g_105, N.@out, ref S[351]), dt_93));
_ = J.M(q_107, N.set, ref S[353], (J.Xn(J.Get(g_105, N.home, ref S[354]), ref S[355]) + (Lib.Sin(J.N(J.Add((Val)((J.N(t_97) * 0.7d)), J.Get(g_105, N.ph, ref S[356])))) * 0.5d)), (J.Yn(J.Get(g_105, N.home, ref S[357]), ref S[358]) + (Lib.Sin(J.N(J.Add((Val)((J.N(t_97) * 1.6d)), J.Get(g_105, N.ph, ref S[359])))) * 0.25d)), (J.Zn(J.Get(g_105, N.home, ref S[360]), ref S[361]) + (Lib.Cos(J.N(J.Add((Val)((J.N(t_97) * 0.6d)), J.Get(g_105, N.ph, ref S[362])))) * 0.5d)));
_ = (s_108 = (0.8d + (Lib.Sin(J.N(J.Add((Val)((J.N(t_97) * 3d)), J.Get(g_105, N.ph, ref S[363])))) * 0.15d)));
} else if (J.Eq(J.Get(g_105, N.st, ref S[364]), (Val)("loose"))) { _ = J.Set(g_105, N.hold, ref S[366], (J.N((J.T(out Val t44, J.Get(g_105, N.hold, ref S[365])) ? t44 : (Val)(0d))) - J.N(dt_93)));
_ = J.Set(g_105, N.call, ref S[368], Lib.Max(0d, (J.N((J.T(out Val t45, J.Get(g_105, N.call, ref S[367])) ? t45 : (Val)(0d))) - J.N(dt_93))));
_ = J.Set(g_105, N.@out, ref S[370], J.Add(J.Get(g_105, N.@out, ref S[369]), dt_93));
if (((J.N(J.Get(g_105, N.call, ref S[372])) > 0d) && (J.N(J.Get(g_105, N.hold, ref S[374])) <= 0d))) { _ = J.M(J.M(J.M(v_13, N.copy, ref S[375], p_96), N.setY, ref S[376], (J.Yn(p_96, ref S[377]) + 1.2d)), N.sub, ref S[378], q_107);
double d_111 = (J.T(out double t46, J.N(J.M(v_13, N.length, ref S[379]))) ? t46 : 1d);
_ = J.M(J.Get(g_105, N.vel, ref S[380]), N.lerp, ref S[381], J.M(v_13, N.multiplyScalar, ref S[382], (17d / d_111)), Lib.Min(1d, (J.N(dt_93) * 5d)));
} else { _ = J.Set(J.Tmp(out Val t47, J.Get(g_105, N.vel, ref S[383])), N.y, ref S[385], (J.Yn(t47, ref S[384]) - (14d * J.N(dt_93))));
_ = J.M(J.Get(g_105, N.vel, ref S[386]), N.multiplyScalar, ref S[387], (1d - Lib.Min(1d, (J.N(dt_93) * 1.2d))));
}
_ = J.M(q_107, N.addScaledVector, ref S[388], J.Get(g_105, N.vel, ref S[389]), dt_93);
double gy_110 = M_world.groundAt_144(J.Xn(q_107, ref S[390]), J.Zn(q_107, ref S[391]), (J.Yn(q_107, ref S[392]) + 3d));
if (((gy_110 > (-100000000d)) && (J.Yn(q_107, ref S[394]) < (gy_110 + 0.6d)))) { _ = J.Set(q_107, N.y, ref S[395], (gy_110 + 0.6d));
_ = J.Set(J.Get(g_105, N.vel, ref S[399]), N.y, ref S[400], (Math.Abs(J.Yn(J.Get(g_105, N.vel, ref S[397]), ref S[398])) * 0.45d));
}
_ = (s_108 = ((J.N(J.Get(g_105, N.@out, ref S[402])) > 7d) ? (0.45d + (0.35d * Lib.Sin((J.N(t_97) * 16d)))) : 0.85d));
if (((J.N(J.Get(g_105, N.@out, ref S[404])) > 10d) || (J.Yn(q_107, ref S[408]) < (J.Yn(J.Get(self, N.c, ref S[409]), ref S[410]) - 25d)))) { _ = J.Set(g_105, N.st, ref S[411], "wait");
_ = J.Set(g_105, N.@out, ref S[412], 0d);
_ = J.M(q_107, N.copy, ref S[413], J.Get(g_105, N.home, ref S[414]));
}
} else if (J.Eq(J.Get(g_105, N.st, ref S[415]), (Val)("with"))) { double lay_112 = J.Gn(g_105, N.lay, ref S[416]);
Val a_113 = J.Add(J.Add((Val)(((J.N(t_97) * spin_101) * (1.6d - (lay_112 * 0.7d)))), J.Get(g_105, N.ph, ref S[417])), (Val)((k_100 * 2.4d)));
double rr_114 = (1d + (lay_112 * (1d + (r_99 * 0.32d))));
double y_115 = ((0.5d + ((J.N(J.Add((Val)((k_100 * 0.37d)), J.Get(g_105, N.ph, ref S[418]))) % 1d) * (1.4d + (r_99 * 0.16d)))) + (Lib.Sin(J.N(J.Add((Val)((J.N(t_97) * 2d)), J.Get(g_105, N.ph, ref S[419])))) * 0.2d));
k_100++;
_ = J.M(v_13, N.set, ref S[420], ((J.Xn(p_96, ref S[421]) + (Lib.Cos(J.N(a_113)) * rr_114)) - ((J.Xn(J.Get(pl_95, N.vel, ref S[422]), ref S[423]) * 0.07d) * lay_112)), (J.Yn(p_96, ref S[424]) + y_115), ((J.Zn(p_96, ref S[425]) + (Lib.Sin(J.N(a_113)) * rr_114)) - ((J.Zn(J.Get(pl_95, N.vel, ref S[426]), ref S[427]) * 0.07d) * lay_112)));
_ = J.M(q_107, N.lerp, ref S[428], v_13, Lib.Min(1d, (J.N(dt_93) * (9d - (lay_112 * 4d)))));
if ((J.N(J.M(q_107, N.distanceTo, ref S[430], p_96)) > 40d)) { _ = J.M(q_107, N.copy, ref S[431], v_13);
}
_ = (s_108 = 0.62d);
} else if (J.Eq(J.Get(g_105, N.st, ref S[432]), (Val)("give"))) { _ = J.Set(g_105, N.wait, ref S[434], (J.N(J.Get(g_105, N.wait, ref S[433])) - J.N(dt_93)));
if ((J.N(J.Get(g_105, N.wait, ref S[436])) > 0d)) { Val a_116 = J.Add((Val)((J.N(t_97) * 4d)), J.Get(g_105, N.ph, ref S[437]));
_ = J.M(v_13, N.set, ref S[438], (J.Xn(J.Get(self, N.c, ref S[439]), ref S[440]) + (Lib.Cos(J.N(a_116)) * (3d + (J.Gn(g_105, N.lay, ref S[441]) * 7d)))), ((J.Yn(J.Get(self, N.c, ref S[442]), ref S[443]) + 3d) + (J.Gn(g_105, N.lay, ref S[444]) * 10d)), (J.Zn(J.Get(self, N.c, ref S[445]), ref S[446]) + (Lib.Sin(J.N(a_116)) * (3d + (J.Gn(g_105, N.lay, ref S[447]) * 7d)))));
_ = J.M(q_107, N.lerp, ref S[448], v_13, Lib.Min(1d, (J.N(dt_93) * 5d)));
_ = (s_108 = 1d);
} else { _ = J.M(q_107, N.lerp, ref S[449], J.Get(g_105, N.to, ref S[450]), Lib.Min(1d, (J.N(dt_93) * 0.75d)));
_ = (s_108 = (1d + (J.N(J.M(q_107, N.distanceTo, ref S[451], J.Get(self, N.c, ref S[452]))) * 0.02d)));
if ((J.N(J.M(q_107, N.distanceTo, ref S[455], J.Get(g_105, N.to, ref S[456]))) < 0.6d)) { _ = J.Set(g_105, N.st, ref S[457], "sky");
}
}
} else if (J.Eq(J.Get(g_105, N.st, ref S[458]), (Val)("bag"))) { Val m_117 = J.Get(g_105, N.bag, ref S[459]);
double j_118 = J.N(J.M(J.Get(m_117, N.bag, ref S[460]), N.indexOf, ref S[461], g_105));
double a_119 = ((J.N(t_97) * 2.2d) + (j_118 * 0.8d));
_ = J.M(v_13, N.set, ref S[462], ((J.Xn(J.Get(m_117, N.pos, ref S[463]), ref S[464]) - (Lib.Sin(J.Gn(m_117, N.yaw, ref S[465])) * (1d + (j_118 * 0.35d)))) + (Lib.Cos(a_119) * 0.4d)), ((J.Yn(J.Get(m_117, N.pos, ref S[466]), ref S[467]) + 1.1d) + (Lib.Sin((a_119 * 1.7d)) * 0.3d)), ((J.Zn(J.Get(m_117, N.pos, ref S[468]), ref S[469]) - (Lib.Cos(J.Gn(m_117, N.yaw, ref S[470])) * (1d + (j_118 * 0.35d)))) + (Lib.Sin(a_119) * 0.4d)));
_ = J.M(q_107, N.lerp, ref S[471], v_13, Lib.Min(1d, (J.N(dt_93) * 8d)));
_ = (s_108 = 0.7d);
} else { _ = J.M(q_107, N.copy, ref S[472], J.Get(g_105, N.to, ref S[473]));
_ = (s_108 = (1.7d + (Lib.Sin(((J.N(t_97) * 1.3d) + (J.N(J.Get(g_105, N.ph, ref S[474])) * 5d))) * 0.5d)));
}







if ((((((J.Eq(J.Get(g_105, N.st, ref S[475]), (Val)("wait")) || (J.Eq(J.Get(g_105, N.st, ref S[476]), (Val)("loose")) && (J.N(J.Get(g_105, N.hold, ref S[478])) <= 0d))) && (J.N(J.Get(self, N.stage, ref S[480])) < 2d)) && !J.T((J.NN(out Val t49, J.Get(G_94, N.ray, ref S[481])) ? J.Get(t49, N.riding, ref S[482]) : default(Val)))) && (Lib.Hypot((J.Xn(q_107, ref S[487]) - J.Xn(p_96, ref S[488])), (J.Zn(q_107, ref S[489]) - J.Zn(p_96, ref S[490]))) < (2.4d + Lib.Min(4d, (r_99 * 0.35d))))) && (Math.Abs(((J.Yn(q_107, ref S[493]) - J.Yn(p_96, ref S[494])) - 1d)) < 3d))) { _ = J.M(self, N.join, ref S[495], g_105);
}
_ = J.SetK(J.Get(self, N.arr, ref S[498]), (J.N(i_106) * 3d), J.X(q_107, ref S[497]));
_ = J.SetK(J.Get(self, N.arr, ref S[501]), ((J.N(i_106) * 3d) + 1d), J.Y(q_107, ref S[500]));
_ = J.SetK(J.Get(self, N.arr, ref S[504]), ((J.N(i_106) * 3d) + 2d), J.Z(q_107, ref S[503]));
_ = J.SetK(J.Get(self, N.size, ref S[506]), i_106, s_108);
return default(Val);
}));
_ = J.Set(J.Get(J.Get(J.Get(J.Get(self, N.points, ref S[511]), N.geometry, ref S[512]), N.attributes, ref S[513]), N.position, ref S[514]), N.needsUpdate, ref S[515], true);
_ = J.Set(J.Get(J.Get(J.Get(J.Get(self, N.points, ref S[520]), N.geometry, ref S[521]), N.attributes, ref S[522]), N.aS, ref S[523]), N.needsUpdate, ref S[524], true);
_ = J.Set(self, N.count, ref S[528], J.M(J.Get(self, N.all, ref S[525]), N.reduce, ref S[526], J.F2((_36, a_120, g_121) => J.Add(a_120, (Val)(J.Eq(J.Get(g_121, N.st, ref S[527]), (Val)("with"))))), 0d));
if (J.Eq(J.Get(self, N.stage, ref S[529]), (Val)(3d))) { _ = J.Set(J.Get(self, N.aura, ref S[531]), N.visible, ref S[532], false);
_ = J.M(self, N.boost, ref S[533], 0d);
return default(Val);
}
_ = J.Set(J.Get(self, N.aura, ref S[537]), N.visible, ref S[538], (J.N(J.Get(self, N.count, ref S[536])) > 0d));
_ = J.M(J.Get(J.Get(self, N.aura, ref S[539]), N.position, ref S[540]), N.set, ref S[541], J.X(p_96, ref S[542]), (J.Yn(p_96, ref S[543]) + 1.2d), J.Z(p_96, ref S[544]));
_ = J.M(J.Get(J.Get(self, N.aura, ref S[545]), N.scale, ref S[546]), N.setScalar, ref S[547], (J.Gn(self, N.r, ref S[548]) * 1.7d));
_ = J.Set(J.Get(J.Get(self, N.aura, ref S[553]), N.material, ref S[554]), N.opacity, ref S[555], (Lib.Min(0.2d, (0.09d + (J.N(J.Get(self, N.count, ref S[551])) * 0.0012d))) * (J.T(J.Get(self, N.comet, ref S[552])) ? 1.3d : 1d)));
if (J.Eq(J.Get(self, N.stage, ref S[556]), (Val)(0d))) { _ = J.M(self, N.boost, ref S[557], (J.T(J.Get(self, N.comet, ref S[558])) ? 1d : ((J.N(J.Get(self, N.count, ref S[559])) / J.N(J.Get(self, N.need, ref S[560]))) * 0.35d)));
}
Val safe_102 = (J.T(out Val t59, (J.T(out Val t60, (Val)((J.Gn(pl_95, N.iframes, ref S[562]) > 0d))) ? t60 : J.Get(G_94, N.cut, ref S[563]))) ? t59 : (J.NN(out Val t61, J.Get(G_94, N.ray, ref S[564])) ? J.Get(t61, N.riding, ref S[565]) : default(Val)));
{ Arr t62 = J.It(J.Get(self, N.clots, ref S[566])); for (int it62 = 0; it62 < t62.n; it62++) { Val c_122 = t62.a[it62];
{ if (J.T(J.Get(c_122, N.dead, ref S[567]))) { continue;
}
double d_123 = Lib.Hypot((J.Xn(p_96, ref S[568]) - J.Xn(J.Get(c_122, N.pos, ref S[569]), ref S[570])), (J.Zn(p_96, ref S[571]) - J.Zn(J.Get(c_122, N.pos, ref S[572]), ref S[573])));
bool can_124 = J.Ge(J.Get(self, N.count, ref S[576]), J.Get(c_122, N.need, ref S[577]));
double near_125 = Lib.Max(0d, (1d - ((d_123 - J.Gn(c_122, N.r, ref S[578])) / 9d)));
_ = J.Set(c_122, N.hitT, ref S[580], Lib.Max(0d, (J.Gn(c_122, N.hitT, ref S[579]) - (J.N(dt_93) * 3d))));
double sc_126 = (J.Gn(c_122, N.r, ref S[581]) * (((1d + ((can_124 ? (-0.22d) : 0.12d) * near_125)) + (Lib.Sin(J.N(J.Add((Val)((J.N(t_97) * (can_124 ? 26d : 2d))), J.Get(c_122, N.need, ref S[582])))) * (can_124 ? (0.04d * near_125) : 0.03d))) + (J.Gn(c_122, N.hitT, ref S[583]) * 0.2d)));
_ = J.M(J.Get(J.Get(c_122, N.m, ref S[584]), N.scale, ref S[585]), N.set, ref S[586], sc_126, (sc_126 * (1d - (J.Gn(c_122, N.hitT, ref S[587]) * 0.2d))), sc_126);
_ = J.Set(J.Get(J.Get(c_122, N.m, ref S[596]), N.rotation, ref S[597]), N.y, ref S[598], Lib.Atan2((J.Xn(p_96, ref S[590]) - J.Xn(J.Get(c_122, N.pos, ref S[591]), ref S[592])), (J.Zn(p_96, ref S[593]) - J.Zn(J.Get(c_122, N.pos, ref S[594]), ref S[595]))));
_ = (J.T(out Val t65, J.Get(J.Tmp(out Val t64, J.Get(J.Get(c_122, N.m, ref S[599]), N.userData, ref S[600])), N.eyes, ref S[601])) ? t65 : (Val)J.Set(t64, N.eyes, ref S[602], eyes_22(c_122)));
{ Arr t66 = J.It(J.Get(J.Get(J.Get(c_122, N.m, ref S[603]), N.userData, ref S[604]), N.eyes, ref S[605])); for (int it66 = 0; it66 < t66.n; it66++) { Val e_127 = t66.a[it66];
{ _ = J.M(J.Get(e_127, N.scale, ref S[606]), N.setScalar, ref S[607], ((can_124 && (near_125 > 0d)) ? 1.25d : 1d));
} } }
if (((d_123 < (J.Gn(c_122, N.r, ref S[609]) + 0.7d)) && (J.Yn(p_96, ref S[614]) < (J.Yn(J.Get(c_122, N.pos, ref S[615]), ref S[616]) + (J.Gn(c_122, N.r, ref S[617]) * 1.5d))))) { if (can_124) { _ = J.M(self, N.pop, ref S[618], c_122);
} else { double l_128 = (J.T(out double t67, d_123) ? t67 : 1d);
_ = J.Set(p_96, N.x, ref S[625], (J.Xn(J.Get(c_122, N.pos, ref S[619]), ref S[620]) + (((J.Xn(p_96, ref S[621]) - J.Xn(J.Get(c_122, N.pos, ref S[622]), ref S[623])) / l_128) * (J.Gn(c_122, N.r, ref S[624]) + 0.75d))));
_ = J.Set(p_96, N.z, ref S[632], (J.Zn(J.Get(c_122, N.pos, ref S[626]), ref S[627]) + (((J.Zn(p_96, ref S[628]) - J.Zn(J.Get(c_122, N.pos, ref S[629]), ref S[630])) / l_128) * (J.Gn(c_122, N.r, ref S[631]) + 0.75d))));
if ((!J.T(safe_102) && !J.T(J.Get(G_94, N.peace, ref S[633])))) { _ = J.Set(c_122, N.hitT, ref S[634], 1d);
_ = J.M(pl_95, N.hurt, ref S[635], J.Get(c_122, N.pos, ref S[636]), G_94);
}
}
}
} } }
{ Arr t68 = J.It(J.Get(self, N.foes, ref S[637])); for (int it68 = 0; it68 < t68.n; it68++) { Val f_129 = t68.a[it68];
{ if ((((!J.T(J.Get(f_129, N.dead, ref S[638])) && J.Ge(J.Get(self, N.count, ref S[641]), J.Get(f_129, N.need, ref S[642]))) && (Lib.Hypot((J.Xn(J.Get(f_129, N.pos, ref S[650]), ref S[651]) - J.Xn(p_96, ref S[652])), (J.Zn(J.Get(f_129, N.pos, ref S[653]), ref S[654]) - J.Zn(p_96, ref S[655]))) < (1.9d + (J.T(J.Get(self, N.comet, ref S[656])) ? 2.5d : 0d)))) && (Math.Abs((J.Yn(J.Get(f_129, N.pos, ref S[660]), ref S[661]) - J.Yn(p_96, ref S[662]))) < 3.4d))) { _ = J.M(f_129, N.die, ref S[663], G_94, true);
_ = J.M(G_94, N.hitStop, ref S[664], 0.04d);
_ = M_input.rumble_8(0.4d, 0.4d, 90d);
}
} } }
if (!J.T(J.Get(self, N.dome, ref S[665]))) { return default(Val);
}
_ = J.Set(J.Get(J.Get(J.Get(self, N.domeMat, ref S[669]), N.uniforms, ref S[670]), N.uTime, ref S[671]), N.value, ref S[672], t_97);
Val u_103 = J.Get(J.Get(J.Get(J.Get(self, N.domeMat, ref S[673]), N.uniforms, ref S[674]), N.uHit, ref S[675]), N.value, ref S[676]);
_ = J.Set(u_103, N.w, ref S[678], Lib.Max(0d, (J.N(J.Get(u_103, N.w, ref S[677])) - (J.N(dt_93) * 0.8d))));
_ = J.M(J.Get(J.Get(self, N.dome, ref S[679]), N.scale, ref S[680]), N.setScalar, ref S[681], (DOME_16 * (1d - (J.T(J.Get(self, N.comet, ref S[682])) ? (0.06d + (0.02d * Lib.Sin((J.N(t_97) * 30d)))) : 0d))));
if (J.Eq(J.Get(self, N.stage, ref S[683]), (Val)(0d))) { Val D_130 = J.Get(J.Get(self, N.dome, ref S[684]), N.position, ref S[685]);
double d_131 = J.N(J.M(p_96, N.distanceTo, ref S[686], D_130));
if ((d_131 < (DOME_16 + 0.6d))) { if (J.T(J.Get(self, N.comet, ref S[687]))) { _ = J.M(self, N.breakIt, ref S[688]);
} else { _ = J.M(J.M(v_13, N.copy, ref S[689], p_96), N.sub, ref S[690], D_130);
if ((J.N(J.M(v_13, N.lengthSq, ref S[692])) < 0.1d)) { _ = J.M(v_13, N.set, ref S[693], 0d, 0d, (-1d));
}
_ = J.M(J.M(v_13, N.setY, ref S[694], Lib.Max(0d, J.Yn(v_13, ref S[695]))), N.normalize, ref S[696]);
_ = J.Set(p_96, N.x, ref S[699], (J.Xn(D_130, ref S[697]) + (J.Xn(v_13, ref S[698]) * (DOME_16 + 0.7d))));
_ = J.Set(p_96, N.z, ref S[702], (J.Zn(D_130, ref S[700]) + (J.Zn(v_13, ref S[701]) * (DOME_16 + 0.7d))));
if ((J.Yn(v_13, ref S[704]) > 0.3d)) { _ = J.Set(p_96, N.y, ref S[708], Lib.Max(J.Yn(p_96, ref S[705]), (J.Yn(D_130, ref S[706]) + (J.Yn(v_13, ref S[707]) * (DOME_16 + 0.7d)))));
}
_ = J.Set(J.Get(pl_95, N.vel, ref S[711]), N.x, ref S[712], (J.Xn(v_13, ref S[710]) * 13d));
_ = J.Set(J.Get(pl_95, N.vel, ref S[715]), N.z, ref S[716], (J.Zn(v_13, ref S[714]) * 13d));
_ = J.Set(J.Get(pl_95, N.vel, ref S[720]), N.y, ref S[721], Lib.Max(J.Yn(J.Get(pl_95, N.vel, ref S[718]), ref S[719]), 7d));
_ = J.Set(pl_95, N.grounded, ref S[722], false);
_ = J.M(u_103, N.set, ref S[723], J.X(p_96, ref S[724]), (J.Yn(p_96, ref S[725]) + 1d), J.Z(p_96, ref S[726]), 1d);
if (!J.Gt(J.Get(self, N.thudT, ref S[728]), t_97)) { _ = J.Set(self, N.thudT, ref S[729], J.Add(t_97, (Val)(0.6d)));
_ = M_audio.sfx_20((Val)("thud"), default(Val));
_ = M_input.rumble_8(0.5d, 0.3d, 160d);
_ = J.M(G_94, N.shake, ref S[730], 0.2d);
}
}
}
} else if (J.Eq(J.Get(self, N.stage, ref S[731]), (Val)(2d))) { Val h_132 = J.Get(G_94, N.heart5, ref S[732]);
_ = J.Set(self, N.w, ref S[734], J.Add(J.Get(self, N.w, ref S[733]), dt_93));
if (((J.N(J.Get(self, N.w, ref S[736])) > 2.4d) && !J.T(J.Get(self, N.one, ref S[737])))) { _ = J.Set(self, N.one, ref S[738], 1d);
_ = J.Set(J.Get(G_94, N.road, ref S[740]), N.holding, ref S[741], true);
_ = M_audio.sfx_20((Val)("wisp"), default(Val));
_ = M_audio.sfx_20((Val)("evolve"), default(Val));
_ = J.M(J.Get(G_94, N.ui, ref S[742]), N.flash, ref S[743], 0.35d, "#ffe6b0");
_ = M_fx.burst_22(J.M(J.M(v_13, N.copy, ref S[744], p_96), N.setY, ref S[745], (J.Yn(p_96, ref S[746]) + 2.6d)), J.O(L7, 70d, 16767120d, 7d, 1d, 0.5d));
}
double e_133 = Lib.Min(1d, (J.N(J.Get(self, N.w, ref S[747])) / 7d));
_ = J.Set(J.Get(J.Get(J.Get(self, N.domeMat, ref S[752]), N.uniforms, ref S[753]), N.uK, ref S[754]), N.value, ref S[755], Lib.Min(1d, (J.N(J.Get(self, N.w, ref S[751])) * 1.6d)));
_ = J.M(J.Get(J.Get(self, N.dome, ref S[756]), N.scale, ref S[757]), N.setScalar, ref S[758], (DOME_16 * (1d + (J.N(J.Get(self, N.w, ref S[759])) * 1.5d))));
if ((J.N(J.Get(self, N.w, ref S[761])) > 0.65d)) { _ = J.Set(J.Get(self, N.dome, ref S[763]), N.visible, ref S[764], false);
}
_ = J.Set(h_132, N.wave, ref S[765], (WAVE_15 * (1d - Math.Pow((1d - e_133), 2d))));
{ Arr t76 = J.It(J.Get(G_94, N.gloomlings, ref S[766])); for (int it76 = 0; it76 < t76.n; it76++) { Val g_134 = t76.a[it76];
{ if ((((!J.T(J.Get(g_134, N.dead, ref S[767])) && J.Eq(J.Get(g_134, N.isle, ref S[768]), (Val)("dusk"))) && !J.T(J.Get(g_134, N.chief, ref S[769]))) && ((e_133 == 1d) || (J.N(J.M(J.Get(g_134, N.pos, ref S[774]), N.distanceTo, ref S[775], J.Get(h_132, N.pos, ref S[776]))) < J.N(J.Get(h_132, N.wave, ref S[777])))))) { _ = J.M(g_134, N.die, ref S[778], G_94, true);
}
} } }
if ((!J.T(J.Get(pl_95, N.grounded, ref S[779])) && (J.Yn(J.Get(pl_95, N.vel, ref S[782]), ref S[783]) < 0d))) { _ = J.Set(J.Get(pl_95, N.vel, ref S[787]), N.y, ref S[788], Lib.Max(J.Yn(J.Get(pl_95, N.vel, ref S[785]), ref S[786]), (-3.4d)));
}
if (((e_133 == 1d) && (J.T(J.Get(pl_95, N.grounded, ref S[789])) || (J.N(J.Get(self, N.w, ref S[791])) > 14d)))) { _ = J.Set(self, N.stage, ref S[792], 3d);
_ = J.Set(self, N.landT, ref S[793], t_97);
_ = J.Set(h_132, N.wave, ref S[794], WAVE_15);
_ = J.M(J.Get(self, N.all, ref S[795]), N.forEach, ref S[796], J.F1((_37, g_135) => { if (!J.Eq(J.Get(g_135, N.st, ref S[797]), (Val)("sky"))) { _ = J.Set(g_135, N.st, ref S[798], "give");
_ = J.Set(g_135, N.wait, ref S[799], 0d);
}
return default(Val);
}));
_ = J.M(pl_95, N.oneShot, ref S[800], "Cheer", 1.6d);
_ = M_audio.sfx_20((Val)("fanfare"), default(Val));
_ = J.M(G_94, N.onDuskmoorAwake, ref S[801]);
}
}

return default(Val);
}
public static Val Glim_20_join(Val self, Val g_136) { Val G_137 = J.Get(self, N.G, ref S[802]);
_ = J.Set(g_136, N.st, ref S[803], "with");
_ = J.Set(g_136, N.@out, ref S[804], 0d);
Val n_138 = J.Set(self, N.count, ref S[806], J.Add((J.T(out Val t78, J.Get(self, N.count, ref S[805])) ? t78 : (Val)(0d)), (Val)(1d)));
if (!J.Gt(J.Get(self, N.dingT, ref S[809]), J.Get(self, N.t, ref S[810]))) { _ = J.Set(self, N.dingT, ref S[812], J.Add(J.Get(self, N.t, ref S[811]), (Val)(0.045d)));
_ = M_audio.bell_26(J.Add(J.At(SC_17, (J.N(n_138) % 5d)), (Val)((12d * Lib.Min(2d, Math.Floor((J.N(n_138) / 40d)))))), 0.35d);
}
_ = M_fx.spawn_19(J.M(v_13, N.copy, ref S[813], J.Get(g_136, N.pos, ref S[814])), J.O(L9, 0d, 2d, 0d), J.O(L10, 16769184d, 0.4d, 0.6d));
if (J.Eq(n_138, J.Get(self, N.need, ref S[815]))) { _ = M_audio.sfx_20((Val)("evolve"), default(Val));
_ = M_audio.sfx_20((Val)("heart"), default(Val));
_ = J.M(J.Get(G_137, N.ui, ref S[816]), N.flash, ref S[817], 0.3d, "#ffe6b0");
_ = M_input.rumble_8(0.8d, 0.8d, 400d);
_ = J.M(G_137, N.shake, ref S[818], 0.3d);
_ = M_fx.burst_22(J.M(J.M(v_13, N.copy, ref S[819], J.Get(J.Get(G_137, N.player, ref S[820]), N.pos, ref S[821])), N.setY, ref S[822], (J.Yn(J.Get(J.Get(G_137, N.player, ref S[823]), N.pos, ref S[824]), ref S[825]) + 1d)), J.O(L7, 80d, 16767120d, 12d, 1d, 0.6d));
_ = J.M(J.Get(G_137, N.ui, ref S[826]), N.banner, ref S[827], "", "They have you", "Go");
}
return default(Val);
}
public static Val Glim_20_boost(Val self, Val k_139, Val now_140) { if (!J.Eq(J.Get(J.Get(self, N.G, ref S[828]), N.glim, ref S[829]), self)) { return default(Val);
}
if (J.T(now_140)) { _ = J.Set(self, N.k, ref S[830], 0d);
}
_ = J.Set(self, N.k, ref S[833], J.Add((J.T(out Val t79, J.Get(self, N.k, ref S[831])) ? t79 : (Val)(0d)), (Val)(((J.N(k_139) - J.N((J.T(out Val t80, J.Get(self, N.k, ref S[832])) ? t80 : (Val)(0d)))) * 0.08d))));
Val G_141 = J.Get(self, N.G, ref S[834]);
if ((J.N(J.Get(self, N.k, ref S[836])) < 0.004d)) { _ = J.Set(self, N.k, ref S[837], 0d);
}
_ = J.Set(G_141, N.glimRun, ref S[839], (1d + (J.N(J.Get(self, N.k, ref S[838])) * 0.6d)));
_ = J.Set(G_141, N.glimJump, ref S[841], (1d + (J.N(J.Get(self, N.k, ref S[840])) * 0.35d)));
_ = J.Set(G_141, N.camOut, ref S[843], (J.N(J.Get(self, N.k, ref S[842])) * 5d));
return default(Val);
}
public static Val Glim_20_breakIt(Val self) { double i_146 = default(double);
Val G_142 = J.Get(self, N.G, ref S[844]);
Val pl_143 = J.Get(G_142, N.player, ref S[845]);
Val h_144 = J.Get(G_142, N.heart5, ref S[846]);
Val S_145 = J.Get(G_142, N.state, ref S[847]);
_ = J.Set(self, N.stage, ref S[848], 2d);
_ = J.Set(self, N.w, ref S[849], 0d);
_ = J.Set(h_144, N.awake, ref S[850], true);
_ = J.Set(S_145, N.pyres, ref S[851], J.A(1d, 1d, 1d));
_ = J.M(h_144, N.setProgress, ref S[852], 3d);
_ = J.Set(S_145, N.heart5, ref S[853], true);
_ = J.M(self, N.boost, ref S[854], 0d);
_ = J.Set(self, N.k, ref S[855], 0d);
_ = J.M(self, N.boost, ref S[856], 0d);
{ Arr t81 = J.It(J.Get(G_142, N.brambles, ref S[857])); for (int it81 = 0; it81 < t81.n; it81++) { Val b_149 = t81.a[it81];
{ if ((J.Eq(J.Get(b_149, N.group, ref S[858]), (Val)(2d)) && J.Eq(J.Get(b_149, N.state, ref S[859]), (Val)(0d)))) { _ = J.Set(b_149, N.state, ref S[860], 1d);
_ = J.Set(b_149, N.t, ref S[861], 0d);
}
} } }
i_146 = 0d;
{ Arr t82 = J.It(J.Get(self, N.clots, ref S[862])); for (int it82 = 0; it82 < t82.n; it82++) { Val c_150 = t82.a[it82];
{ if (!J.T(J.Get(c_150, N.dead, ref S[863]))) { _ = J.Set(c_150, N.dead, ref S[864], true);
_ = J.Set(J.Get(c_150, N.m, ref S[866]), N.visible, ref S[867], false);
_ = M_fx.burst_22(J.M(J.M(v_13, N.copy, ref S[868], J.Get(c_150, N.pos, ref S[869])), N.setY, ref S[870], (J.Yn(J.Get(c_150, N.pos, ref S[871]), ref S[872]) + 1d)), J.O(L7, 20d, 9067728d, 8d, 0.8d, 0.6d));
}
} } }
_ = J.M(J.Get(self, N.all, ref S[873]), N.forEach, ref S[874], J.F2((_41, g_151, j_152) => { _ = J.M(self, N.star, ref S[875], g_151, j_152);
if (J.Eq(J.Get(g_151, N.st, ref S[876]), (Val)("held"))) { _ = J.Set(J.Tmp(out Val t84, J.M(J.Get(g_151, N.pos, ref S[877]), N.copy, ref S[878], J.Get(J.Get(g_151, N.holder, ref S[879]), N.pos, ref S[880]))), N.y, ref S[882], (J.Yn(t84, ref S[881]) + 1d));
}
_ = J.Set(g_151, N.wait, ref S[884], (J.Eq(J.Get(g_151, N.st, ref S[883]), (Val)("with")) ? (1.6d + (i_146++ * 0.035d)) : (2d + (J.N(j_152) * 0.03d))));
_ = J.Set(g_151, N.st, ref S[885], "give");
return default(Val);
}));
_ = M_audio.sfx_20((Val)("heart"), default(Val));
_ = M_audio.sfx_20((Val)("thunder"), default(Val));
{ Arr t85 = (kept123 ??= J.It(J.A((-12d), 0d, 7d, 12d, 16d))); for (int it85 = 0; it85 < t85.n; it85++) { Val k_153 = t85.a[it85];
{ _ = M_audio.bell_26(k_153, 1.2d);
} } }
_ = J.M(J.Get(G_142, N.ui, ref S[886]), N.flash, ref S[887], 0.8d, "#ffe8c0");
_ = J.M(G_142, N.shake, ref S[888], 0.8d);
_ = M_input.rumble_8(1d, 1d, 800d);
_ = M_fx.burst_22(J.M(J.M(v_13, N.copy, ref S[889], J.Get(pl_143, N.pos, ref S[890])), N.setY, ref S[891], (J.Yn(J.Get(pl_143, N.pos, ref S[892]), ref S[893]) + 1d)), J.O(L7, 160d, 16767120d, 20d, 1.6d, 0.8d));
_ = M_fx.burst_22(J.Get(J.Get(self, N.dome, ref S[894]), N.position, ref S[895]), J.O(L7, 120d, 8014544d, 26d, 1.4d, 1d));
double dx_147 = (J.Xn(J.Get(self, N.c, ref S[896]), ref S[897]) - J.Xn(J.Get(pl_143, N.pos, ref S[898]), ref S[899]));
double dz_148 = (J.Zn(J.Get(self, N.c, ref S[900]), ref S[901]) - J.Zn(J.Get(pl_143, N.pos, ref S[902]), ref S[903]));
_ = Lib.Object_assign(pl_143, J.O(L11, false, Val.Null, true, 0d, false, false, 0d, 0.1d, 0d, false));
_ = J.M(J.Get(pl_143, N.vel, ref S[904]), N.set, ref S[905], (dx_147 * 0.45d), 30d, (dz_148 * 0.45d));
_ = J.Set(pl_143, N.flingV, ref S[906], 6d);
_ = J.M(G_142, N.save, ref S[907]);
return default(Val);
}
public static Val clotGeo_21(Val seed_154) { Val g_155 = (Val)new Three.IcosahedronGeometry(1d, 5d);
Val p_156 = J.Get(J.Get(g_155, N.attributes, ref S[908]), N.position, ref S[909]);
{ double i_157 = 0d;
for (; (i_157 < J.N(J.Get(p_156, N.count, ref S[911]))); i_157++) { { _ = J.M(v_13, N.fromBufferAttribute, ref S[912], p_156, i_157);
double a_158 = ((Lib.Sin(J.N(J.Add((Val)((J.Xn(v_13, ref S[913]) * 4d)), seed_154))) * Lib.Sin(((J.Yn(v_13, ref S[914]) * 4.4d) + (J.N(seed_154) * 1.7d)))) * Lib.Sin(((J.Zn(v_13, ref S[915]) * 4.2d) - J.N(seed_154))));
double k_159 = ((1d + (Lib.Max(0d, a_158) * 0.55d)) + (Lib.Max(0d, J.Yn(v_13, ref S[916])) * 0.12d));
_ = J.M(p_156, N.setXYZ, ref S[917], i_157, (J.Xn(v_13, ref S[918]) * k_159), Lib.Max((-0.62d), ((J.Yn(v_13, ref S[919]) * k_159) * 0.95d)), (J.Zn(v_13, ref S[920]) * k_159));
} } }
_ = J.M(g_155, N.computeVertexNormals, ref S[921]);
return g_155;
}
public static Val eyes_22(Val c_160) { Val m_161 = default(Val);
m_161 = (Val)new Three.MeshBasicMaterial(J.O(L12, 15788287d));
return J.M(J.A((-1d), 1d), N.map, ref S[922], J.F1((_44, s_162) => { Val e_163 = (Val)new Three.Mesh((Val)new Three.SphereGeometry(0.13d, 14d, 8d, 0d, 6.29d, 0.9d, 1.6d), m_161);
_ = J.M(J.Get(e_163, N.position, ref S[923]), N.set, ref S[924], (J.N(s_162) * 0.3d), 0.22d, 1.02d);
_ = J.Set(J.Get(e_163, N.scale, ref S[926]), N.z, ref S[927], 0.4d);
_ = J.Set(J.Get(e_163, N.rotation, ref S[929]), N.z, ref S[930], (J.N(s_162) * (-0.25d)));
_ = J.M(J.Get(c_160, N.m, ref S[931]), N.add, ref S[932], e_163);
return e_163;
}));
}
}
}
