// Written by unity/tools/translate from src/glim.js. Do not edit: change the browser game and run the tool again.
#pragma warning disable
using System;
using Unity.IL2CPP.CompilerServices;

namespace Wisp.Js {
[Il2CppSetOption(Option.NullChecks, false), Il2CppSetOption(Option.ArrayBoundsChecks, false)]
public static class M_glim {
static readonly Site[] S = new Site[907];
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
static Arr kept109;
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
_ = M_audio.sfx_20((Val)("pop"), 1d);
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
_ = M_audio.sfx_20((Val)("burn"), 1d);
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
} else { _ = J.M(q_107, N.copy, ref S[458], J.Get(g_105, N.to, ref S[459]));
_ = (s_108 = (1.7d + (Lib.Sin(((J.N(t_97) * 1.3d) + (J.N(J.Get(g_105, N.ph, ref S[460])) * 5d))) * 0.5d)));
}






if ((((((J.Eq(J.Get(g_105, N.st, ref S[461]), (Val)("wait")) || (J.Eq(J.Get(g_105, N.st, ref S[462]), (Val)("loose")) && (J.N(J.Get(g_105, N.hold, ref S[464])) <= 0d))) && (J.N(J.Get(self, N.stage, ref S[466])) < 2d)) && !J.T((J.NN(out Val t49, J.Get(G_94, N.ray, ref S[467])) ? J.Get(t49, N.riding, ref S[468]) : default(Val)))) && (Lib.Hypot((J.Xn(q_107, ref S[473]) - J.Xn(p_96, ref S[474])), (J.Zn(q_107, ref S[475]) - J.Zn(p_96, ref S[476]))) < (2.4d + Lib.Min(4d, (r_99 * 0.35d))))) && (Math.Abs(((J.Yn(q_107, ref S[479]) - J.Yn(p_96, ref S[480])) - 1d)) < 3d))) { _ = J.M(self, N.join, ref S[481], g_105);
}
_ = J.SetK(J.Get(self, N.arr, ref S[484]), (J.N(i_106) * 3d), J.X(q_107, ref S[483]));
_ = J.SetK(J.Get(self, N.arr, ref S[487]), ((J.N(i_106) * 3d) + 1d), J.Y(q_107, ref S[486]));
_ = J.SetK(J.Get(self, N.arr, ref S[490]), ((J.N(i_106) * 3d) + 2d), J.Z(q_107, ref S[489]));
_ = J.SetK(J.Get(self, N.size, ref S[492]), i_106, s_108);
return default(Val);
}));
_ = J.Set(J.Get(J.Get(J.Get(J.Get(self, N.points, ref S[497]), N.geometry, ref S[498]), N.attributes, ref S[499]), N.position, ref S[500]), N.needsUpdate, ref S[501], true);
_ = J.Set(J.Get(J.Get(J.Get(J.Get(self, N.points, ref S[506]), N.geometry, ref S[507]), N.attributes, ref S[508]), N.aS, ref S[509]), N.needsUpdate, ref S[510], true);
_ = J.Set(self, N.count, ref S[514], J.M(J.Get(self, N.all, ref S[511]), N.reduce, ref S[512], J.F2((_36, a_117, g_118) => J.Add(a_117, (Val)(J.Eq(J.Get(g_118, N.st, ref S[513]), (Val)("with"))))), 0d));
if (J.Eq(J.Get(self, N.stage, ref S[515]), (Val)(3d))) { _ = J.Set(J.Get(self, N.aura, ref S[517]), N.visible, ref S[518], false);
_ = J.M(self, N.boost, ref S[519], 0d);
return default(Val);
}
_ = J.Set(J.Get(self, N.aura, ref S[523]), N.visible, ref S[524], (J.N(J.Get(self, N.count, ref S[522])) > 0d));
_ = J.M(J.Get(J.Get(self, N.aura, ref S[525]), N.position, ref S[526]), N.set, ref S[527], J.X(p_96, ref S[528]), (J.Yn(p_96, ref S[529]) + 1.2d), J.Z(p_96, ref S[530]));
_ = J.M(J.Get(J.Get(self, N.aura, ref S[531]), N.scale, ref S[532]), N.setScalar, ref S[533], (J.Gn(self, N.r, ref S[534]) * 1.7d));
_ = J.Set(J.Get(J.Get(self, N.aura, ref S[539]), N.material, ref S[540]), N.opacity, ref S[541], (Lib.Min(0.2d, (0.09d + (J.N(J.Get(self, N.count, ref S[537])) * 0.0012d))) * (J.T(J.Get(self, N.comet, ref S[538])) ? 1.3d : 1d)));
if (J.Eq(J.Get(self, N.stage, ref S[542]), (Val)(0d))) { _ = J.M(self, N.boost, ref S[543], (J.T(J.Get(self, N.comet, ref S[544])) ? 1d : ((J.N(J.Get(self, N.count, ref S[545])) / J.N(J.Get(self, N.need, ref S[546]))) * 0.35d)));
}
Val safe_102 = (J.T(out Val t59, (J.T(out Val t60, (Val)((J.Gn(pl_95, N.iframes, ref S[548]) > 0d))) ? t60 : J.Get(G_94, N.cut, ref S[549]))) ? t59 : (J.NN(out Val t61, J.Get(G_94, N.ray, ref S[550])) ? J.Get(t61, N.riding, ref S[551]) : default(Val)));
{ Arr t62 = J.It(J.Get(self, N.clots, ref S[552])); for (int it62 = 0; it62 < t62.n; it62++) { Val c_119 = t62.a[it62];
{ if (J.T(J.Get(c_119, N.dead, ref S[553]))) { continue;
}
double d_120 = Lib.Hypot((J.Xn(p_96, ref S[554]) - J.Xn(J.Get(c_119, N.pos, ref S[555]), ref S[556])), (J.Zn(p_96, ref S[557]) - J.Zn(J.Get(c_119, N.pos, ref S[558]), ref S[559])));
bool can_121 = J.Ge(J.Get(self, N.count, ref S[562]), J.Get(c_119, N.need, ref S[563]));
double near_122 = Lib.Max(0d, (1d - ((d_120 - J.Gn(c_119, N.r, ref S[564])) / 9d)));
_ = J.Set(c_119, N.hitT, ref S[566], Lib.Max(0d, (J.Gn(c_119, N.hitT, ref S[565]) - (J.N(dt_93) * 3d))));
double sc_123 = (J.Gn(c_119, N.r, ref S[567]) * (((1d + ((can_121 ? (-0.22d) : 0.12d) * near_122)) + (Lib.Sin(J.N(J.Add((Val)((J.N(t_97) * (can_121 ? 26d : 2d))), J.Get(c_119, N.need, ref S[568])))) * (can_121 ? (0.04d * near_122) : 0.03d))) + (J.Gn(c_119, N.hitT, ref S[569]) * 0.2d)));
_ = J.M(J.Get(J.Get(c_119, N.m, ref S[570]), N.scale, ref S[571]), N.set, ref S[572], sc_123, (sc_123 * (1d - (J.Gn(c_119, N.hitT, ref S[573]) * 0.2d))), sc_123);
_ = J.Set(J.Get(J.Get(c_119, N.m, ref S[582]), N.rotation, ref S[583]), N.y, ref S[584], Lib.Atan2((J.Xn(p_96, ref S[576]) - J.Xn(J.Get(c_119, N.pos, ref S[577]), ref S[578])), (J.Zn(p_96, ref S[579]) - J.Zn(J.Get(c_119, N.pos, ref S[580]), ref S[581]))));
_ = (J.T(out Val t65, J.Get(J.Tmp(out Val t64, J.Get(J.Get(c_119, N.m, ref S[585]), N.userData, ref S[586])), N.eyes, ref S[587])) ? t65 : (Val)J.Set(t64, N.eyes, ref S[588], eyes_22(c_119)));
{ Arr t66 = J.It(J.Get(J.Get(J.Get(c_119, N.m, ref S[589]), N.userData, ref S[590]), N.eyes, ref S[591])); for (int it66 = 0; it66 < t66.n; it66++) { Val e_124 = t66.a[it66];
{ _ = J.M(J.Get(e_124, N.scale, ref S[592]), N.setScalar, ref S[593], ((can_121 && (near_122 > 0d)) ? 1.25d : 1d));
} } }
if (((d_120 < (J.Gn(c_119, N.r, ref S[595]) + 0.7d)) && (J.Yn(p_96, ref S[600]) < (J.Yn(J.Get(c_119, N.pos, ref S[601]), ref S[602]) + (J.Gn(c_119, N.r, ref S[603]) * 1.5d))))) { if (can_121) { _ = J.M(self, N.pop, ref S[604], c_119);
} else { double l_125 = (J.T(out double t67, d_120) ? t67 : 1d);
_ = J.Set(p_96, N.x, ref S[611], (J.Xn(J.Get(c_119, N.pos, ref S[605]), ref S[606]) + (((J.Xn(p_96, ref S[607]) - J.Xn(J.Get(c_119, N.pos, ref S[608]), ref S[609])) / l_125) * (J.Gn(c_119, N.r, ref S[610]) + 0.75d))));
_ = J.Set(p_96, N.z, ref S[618], (J.Zn(J.Get(c_119, N.pos, ref S[612]), ref S[613]) + (((J.Zn(p_96, ref S[614]) - J.Zn(J.Get(c_119, N.pos, ref S[615]), ref S[616])) / l_125) * (J.Gn(c_119, N.r, ref S[617]) + 0.75d))));
if ((!J.T(safe_102) && !J.T(J.Get(G_94, N.peace, ref S[619])))) { _ = J.Set(c_119, N.hitT, ref S[620], 1d);
_ = J.M(pl_95, N.hurt, ref S[621], J.Get(c_119, N.pos, ref S[622]), G_94);
}
}
}
} } }
{ Arr t68 = J.It(J.Get(self, N.foes, ref S[623])); for (int it68 = 0; it68 < t68.n; it68++) { Val f_126 = t68.a[it68];
{ if ((((!J.T(J.Get(f_126, N.dead, ref S[624])) && J.Ge(J.Get(self, N.count, ref S[627]), J.Get(f_126, N.need, ref S[628]))) && (Lib.Hypot((J.Xn(J.Get(f_126, N.pos, ref S[636]), ref S[637]) - J.Xn(p_96, ref S[638])), (J.Zn(J.Get(f_126, N.pos, ref S[639]), ref S[640]) - J.Zn(p_96, ref S[641]))) < (1.9d + (J.T(J.Get(self, N.comet, ref S[642])) ? 2.5d : 0d)))) && (Math.Abs((J.Yn(J.Get(f_126, N.pos, ref S[646]), ref S[647]) - J.Yn(p_96, ref S[648]))) < 3.4d))) { _ = J.M(f_126, N.die, ref S[649], G_94, true);
_ = J.M(G_94, N.hitStop, ref S[650], 0.04d);
_ = M_input.rumble_8(0.4d, 0.4d, 90d);
}
} } }
if (!J.T(J.Get(self, N.dome, ref S[651]))) { return default(Val);
}
_ = J.Set(J.Get(J.Get(J.Get(self, N.domeMat, ref S[655]), N.uniforms, ref S[656]), N.uTime, ref S[657]), N.value, ref S[658], t_97);
Val u_103 = J.Get(J.Get(J.Get(J.Get(self, N.domeMat, ref S[659]), N.uniforms, ref S[660]), N.uHit, ref S[661]), N.value, ref S[662]);
_ = J.Set(u_103, N.w, ref S[664], Lib.Max(0d, (J.N(J.Get(u_103, N.w, ref S[663])) - (J.N(dt_93) * 0.8d))));
_ = J.M(J.Get(J.Get(self, N.dome, ref S[665]), N.scale, ref S[666]), N.setScalar, ref S[667], (DOME_16 * (1d - (J.T(J.Get(self, N.comet, ref S[668])) ? (0.06d + (0.02d * Lib.Sin((J.N(t_97) * 30d)))) : 0d))));
if (J.Eq(J.Get(self, N.stage, ref S[669]), (Val)(0d))) { Val D_127 = J.Get(J.Get(self, N.dome, ref S[670]), N.position, ref S[671]);
double d_128 = J.N(J.M(p_96, N.distanceTo, ref S[672], D_127));
if ((d_128 < (DOME_16 + 0.6d))) { if (J.T(J.Get(self, N.comet, ref S[673]))) { _ = J.M(self, N.breakIt, ref S[674]);
} else { _ = J.M(J.M(v_13, N.copy, ref S[675], p_96), N.sub, ref S[676], D_127);
if ((J.N(J.M(v_13, N.lengthSq, ref S[678])) < 0.1d)) { _ = J.M(v_13, N.set, ref S[679], 0d, 0d, (-1d));
}
_ = J.M(J.M(v_13, N.setY, ref S[680], Lib.Max(0d, J.Yn(v_13, ref S[681]))), N.normalize, ref S[682]);
_ = J.Set(p_96, N.x, ref S[685], (J.Xn(D_127, ref S[683]) + (J.Xn(v_13, ref S[684]) * (DOME_16 + 0.7d))));
_ = J.Set(p_96, N.z, ref S[688], (J.Zn(D_127, ref S[686]) + (J.Zn(v_13, ref S[687]) * (DOME_16 + 0.7d))));
if ((J.Yn(v_13, ref S[690]) > 0.3d)) { _ = J.Set(p_96, N.y, ref S[694], Lib.Max(J.Yn(p_96, ref S[691]), (J.Yn(D_127, ref S[692]) + (J.Yn(v_13, ref S[693]) * (DOME_16 + 0.7d)))));
}
_ = J.Set(J.Get(pl_95, N.vel, ref S[697]), N.x, ref S[698], (J.Xn(v_13, ref S[696]) * 13d));
_ = J.Set(J.Get(pl_95, N.vel, ref S[701]), N.z, ref S[702], (J.Zn(v_13, ref S[700]) * 13d));
_ = J.Set(J.Get(pl_95, N.vel, ref S[706]), N.y, ref S[707], Lib.Max(J.Yn(J.Get(pl_95, N.vel, ref S[704]), ref S[705]), 7d));
_ = J.Set(pl_95, N.grounded, ref S[708], false);
_ = J.M(u_103, N.set, ref S[709], J.X(p_96, ref S[710]), (J.Yn(p_96, ref S[711]) + 1d), J.Z(p_96, ref S[712]), 1d);
if (!J.Gt(J.Get(self, N.thudT, ref S[714]), t_97)) { _ = J.Set(self, N.thudT, ref S[715], J.Add(t_97, (Val)(0.6d)));
_ = M_audio.sfx_20((Val)("thud"), 1d);
_ = M_input.rumble_8(0.5d, 0.3d, 160d);
_ = J.M(G_94, N.shake, ref S[716], 0.2d);
}
}
}
} else if (J.Eq(J.Get(self, N.stage, ref S[717]), (Val)(2d))) { Val h_129 = J.Get(G_94, N.heart5, ref S[718]);
_ = J.Set(self, N.w, ref S[720], J.Add(J.Get(self, N.w, ref S[719]), dt_93));
double e_130 = Lib.Min(1d, (J.N(J.Get(self, N.w, ref S[721])) / 7d));
_ = J.Set(J.Get(J.Get(J.Get(self, N.domeMat, ref S[726]), N.uniforms, ref S[727]), N.uK, ref S[728]), N.value, ref S[729], Lib.Min(1d, (J.N(J.Get(self, N.w, ref S[725])) * 1.6d)));
_ = J.M(J.Get(J.Get(self, N.dome, ref S[730]), N.scale, ref S[731]), N.setScalar, ref S[732], (DOME_16 * (1d + (J.N(J.Get(self, N.w, ref S[733])) * 1.5d))));
if ((J.N(J.Get(self, N.w, ref S[735])) > 0.65d)) { _ = J.Set(J.Get(self, N.dome, ref S[737]), N.visible, ref S[738], false);
}
_ = J.Set(h_129, N.wave, ref S[739], (WAVE_15 * (1d - Math.Pow((1d - e_130), 2d))));
{ Arr t75 = J.It(J.Get(G_94, N.gloomlings, ref S[740])); for (int it75 = 0; it75 < t75.n; it75++) { Val g_131 = t75.a[it75];
{ if ((((!J.T(J.Get(g_131, N.dead, ref S[741])) && J.Eq(J.Get(g_131, N.isle, ref S[742]), (Val)("dusk"))) && !J.T(J.Get(g_131, N.chief, ref S[743]))) && ((e_130 == 1d) || (J.N(J.M(J.Get(g_131, N.pos, ref S[748]), N.distanceTo, ref S[749], J.Get(h_129, N.pos, ref S[750]))) < J.N(J.Get(h_129, N.wave, ref S[751])))))) { _ = J.M(g_131, N.die, ref S[752], G_94, true);
}
} } }
if ((!J.T(J.Get(pl_95, N.grounded, ref S[753])) && (J.Yn(J.Get(pl_95, N.vel, ref S[756]), ref S[757]) < 0d))) { _ = J.Set(J.Get(pl_95, N.vel, ref S[761]), N.y, ref S[762], Lib.Max(J.Yn(J.Get(pl_95, N.vel, ref S[759]), ref S[760]), (-3.4d)));
}
if (((e_130 == 1d) && (J.T(J.Get(pl_95, N.grounded, ref S[763])) || (J.N(J.Get(self, N.w, ref S[765])) > 14d)))) { _ = J.Set(self, N.stage, ref S[766], 3d);
_ = J.Set(self, N.landT, ref S[767], t_97);
_ = J.Set(h_129, N.wave, ref S[768], WAVE_15);
_ = J.M(J.Get(self, N.all, ref S[769]), N.forEach, ref S[770], J.F1((_37, g_132) => { if (!J.Eq(J.Get(g_132, N.st, ref S[771]), (Val)("sky"))) { _ = J.Set(g_132, N.st, ref S[772], "give");
_ = J.Set(g_132, N.wait, ref S[773], 0d);
}
return default(Val);
}));
_ = J.M(pl_95, N.oneShot, ref S[774], "Cheer", 1.6d);
_ = M_audio.sfx_20((Val)("fanfare"), 1d);
_ = J.M(G_94, N.onDuskmoorAwake, ref S[775]);
}
}

return default(Val);
}
public static Val Glim_20_join(Val self, Val g_133) { Val G_134 = J.Get(self, N.G, ref S[776]);
_ = J.Set(g_133, N.st, ref S[777], "with");
_ = J.Set(g_133, N.@out, ref S[778], 0d);
Val n_135 = J.Set(self, N.count, ref S[780], J.Add((J.T(out Val t77, J.Get(self, N.count, ref S[779])) ? t77 : (Val)(0d)), (Val)(1d)));
if (!J.Gt(J.Get(self, N.dingT, ref S[783]), J.Get(self, N.t, ref S[784]))) { _ = J.Set(self, N.dingT, ref S[786], J.Add(J.Get(self, N.t, ref S[785]), (Val)(0.045d)));
_ = M_audio.bell_26(J.Add(J.At(SC_17, (J.N(n_135) % 5d)), (Val)((12d * Lib.Min(2d, Math.Floor((J.N(n_135) / 40d)))))), 0.35d);
}
_ = M_fx.spawn_19(J.M(v_13, N.copy, ref S[787], J.Get(g_133, N.pos, ref S[788])), J.O(L9, 0d, 2d, 0d), J.O(L10, 16769184d, 0.4d, 0.6d));
if (J.Eq(n_135, J.Get(self, N.need, ref S[789]))) { _ = M_audio.sfx_20((Val)("evolve"), 1d);
_ = M_audio.sfx_20((Val)("heart"), 1d);
_ = J.M(J.Get(G_134, N.ui, ref S[790]), N.flash, ref S[791], 0.3d, "#ffe6b0");
_ = M_input.rumble_8(0.8d, 0.8d, 400d);
_ = J.M(G_134, N.shake, ref S[792], 0.3d);
_ = M_fx.burst_22(J.M(J.M(v_13, N.copy, ref S[793], J.Get(J.Get(G_134, N.player, ref S[794]), N.pos, ref S[795])), N.setY, ref S[796], (J.Yn(J.Get(J.Get(G_134, N.player, ref S[797]), N.pos, ref S[798]), ref S[799]) + 1d)), J.O(L7, 80d, 16767120d, 12d, 1d, 0.6d));
_ = J.M(J.Get(G_134, N.ui, ref S[800]), N.banner, ref S[801], "", "They have you", "Go");
}
return default(Val);
}
public static Val Glim_20_boost(Val self, Val k_136, Val now_137) { if (!J.Eq(J.Get(J.Get(self, N.G, ref S[802]), N.glim, ref S[803]), self)) { return default(Val);
}
if (J.T(now_137)) { _ = J.Set(self, N.k, ref S[804], 0d);
}
_ = J.Set(self, N.k, ref S[807], J.Add((J.T(out Val t78, J.Get(self, N.k, ref S[805])) ? t78 : (Val)(0d)), (Val)(((J.N(k_136) - J.N((J.T(out Val t79, J.Get(self, N.k, ref S[806])) ? t79 : (Val)(0d)))) * 0.08d))));
Val G_138 = J.Get(self, N.G, ref S[808]);
if ((J.N(J.Get(self, N.k, ref S[810])) < 0.004d)) { _ = J.Set(self, N.k, ref S[811], 0d);
}
_ = J.Set(G_138, N.glimRun, ref S[813], (1d + (J.N(J.Get(self, N.k, ref S[812])) * 0.6d)));
_ = J.Set(G_138, N.glimJump, ref S[815], (1d + (J.N(J.Get(self, N.k, ref S[814])) * 0.35d)));
_ = J.Set(G_138, N.camOut, ref S[817], (J.N(J.Get(self, N.k, ref S[816])) * 5d));
return default(Val);
}
public static Val Glim_20_breakIt(Val self) { double i_143 = default(double);
Val G_139 = J.Get(self, N.G, ref S[818]);
Val pl_140 = J.Get(G_139, N.player, ref S[819]);
Val h_141 = J.Get(G_139, N.heart5, ref S[820]);
Val S_142 = J.Get(G_139, N.state, ref S[821]);
_ = J.Set(self, N.stage, ref S[822], 2d);
_ = J.Set(self, N.w, ref S[823], 0d);
_ = J.Set(h_141, N.awake, ref S[824], true);
_ = J.Set(S_142, N.pyres, ref S[825], J.A(1d, 1d, 1d));
_ = J.M(h_141, N.setProgress, ref S[826], 3d);
_ = J.Set(S_142, N.heart5, ref S[827], true);
_ = J.M(self, N.boost, ref S[828], 0d);
_ = J.Set(self, N.k, ref S[829], 0d);
_ = J.M(self, N.boost, ref S[830], 0d);
{ Arr t80 = J.It(J.Get(G_139, N.brambles, ref S[831])); for (int it80 = 0; it80 < t80.n; it80++) { Val b_146 = t80.a[it80];
{ if ((J.Eq(J.Get(b_146, N.group, ref S[832]), (Val)(2d)) && J.Eq(J.Get(b_146, N.state, ref S[833]), (Val)(0d)))) { _ = J.Set(b_146, N.state, ref S[834], 1d);
_ = J.Set(b_146, N.t, ref S[835], 0d);
}
} } }
i_143 = 0d;
{ Arr t81 = J.It(J.Get(self, N.clots, ref S[836])); for (int it81 = 0; it81 < t81.n; it81++) { Val c_147 = t81.a[it81];
{ if (!J.T(J.Get(c_147, N.dead, ref S[837]))) { _ = J.Set(c_147, N.dead, ref S[838], true);
_ = J.Set(J.Get(c_147, N.m, ref S[840]), N.visible, ref S[841], false);
_ = M_fx.burst_22(J.M(J.M(v_13, N.copy, ref S[842], J.Get(c_147, N.pos, ref S[843])), N.setY, ref S[844], (J.Yn(J.Get(c_147, N.pos, ref S[845]), ref S[846]) + 1d)), J.O(L7, 20d, 9067728d, 8d, 0.8d, 0.6d));
}
} } }
_ = J.M(J.Get(self, N.all, ref S[847]), N.forEach, ref S[848], J.F2((_41, g_148, j_149) => { _ = J.M(self, N.star, ref S[849], g_148, j_149);
if (J.Eq(J.Get(g_148, N.st, ref S[850]), (Val)("held"))) { _ = J.Set(J.Tmp(out Val t83, J.M(J.Get(g_148, N.pos, ref S[851]), N.copy, ref S[852], J.Get(J.Get(g_148, N.holder, ref S[853]), N.pos, ref S[854]))), N.y, ref S[856], (J.Yn(t83, ref S[855]) + 1d));
}
_ = J.Set(g_148, N.wait, ref S[858], (J.Eq(J.Get(g_148, N.st, ref S[857]), (Val)("with")) ? (1.6d + (i_143++ * 0.035d)) : (2d + (J.N(j_149) * 0.03d))));
_ = J.Set(g_148, N.st, ref S[859], "give");
return default(Val);
}));
_ = M_audio.sfx_20((Val)("heart"), 1d);
_ = M_audio.sfx_20((Val)("thunder"), 1d);
{ Arr t84 = (kept109 ??= J.It(J.A((-12d), 0d, 7d, 12d, 16d))); for (int it84 = 0; it84 < t84.n; it84++) { Val k_150 = t84.a[it84];
{ _ = M_audio.bell_26(k_150, 1.2d);
} } }
_ = J.M(J.Get(G_139, N.ui, ref S[860]), N.flash, ref S[861], 0.8d, "#ffe8c0");
_ = J.M(G_139, N.shake, ref S[862], 0.8d);
_ = M_input.rumble_8(1d, 1d, 800d);
_ = M_fx.burst_22(J.M(J.M(v_13, N.copy, ref S[863], J.Get(pl_140, N.pos, ref S[864])), N.setY, ref S[865], (J.Yn(J.Get(pl_140, N.pos, ref S[866]), ref S[867]) + 1d)), J.O(L7, 160d, 16767120d, 20d, 1.6d, 0.8d));
_ = M_fx.burst_22(J.Get(J.Get(self, N.dome, ref S[868]), N.position, ref S[869]), J.O(L7, 120d, 8014544d, 26d, 1.4d, 1d));
double dx_144 = (J.Xn(J.Get(self, N.c, ref S[870]), ref S[871]) - J.Xn(J.Get(pl_140, N.pos, ref S[872]), ref S[873]));
double dz_145 = (J.Zn(J.Get(self, N.c, ref S[874]), ref S[875]) - J.Zn(J.Get(pl_140, N.pos, ref S[876]), ref S[877]));
_ = Lib.Object_assign(pl_140, J.O(L11, false, Val.Null, true, 0d, false, false, 0d, 0.1d, 0d, false));
_ = J.M(J.Get(pl_140, N.vel, ref S[878]), N.set, ref S[879], (dx_144 * 0.45d), 30d, (dz_145 * 0.45d));
_ = J.Set(pl_140, N.flingV, ref S[880], 6d);
_ = J.M(G_139, N.save, ref S[881]);
return default(Val);
}
public static Val clotGeo_21(Val seed_151) { Val g_152 = (Val)new Three.IcosahedronGeometry(1d, 5d);
Val p_153 = J.Get(J.Get(g_152, N.attributes, ref S[882]), N.position, ref S[883]);
{ double i_154 = 0d;
for (; (i_154 < J.N(J.Get(p_153, N.count, ref S[885]))); i_154++) { { _ = J.M(v_13, N.fromBufferAttribute, ref S[886], p_153, i_154);
double a_155 = ((Lib.Sin(J.N(J.Add((Val)((J.Xn(v_13, ref S[887]) * 4d)), seed_151))) * Lib.Sin(((J.Yn(v_13, ref S[888]) * 4.4d) + (J.N(seed_151) * 1.7d)))) * Lib.Sin(((J.Zn(v_13, ref S[889]) * 4.2d) - J.N(seed_151))));
double k_156 = ((1d + (Lib.Max(0d, a_155) * 0.55d)) + (Lib.Max(0d, J.Yn(v_13, ref S[890])) * 0.12d));
_ = J.M(p_153, N.setXYZ, ref S[891], i_154, (J.Xn(v_13, ref S[892]) * k_156), Lib.Max((-0.62d), ((J.Yn(v_13, ref S[893]) * k_156) * 0.95d)), (J.Zn(v_13, ref S[894]) * k_156));
} } }
_ = J.M(g_152, N.computeVertexNormals, ref S[895]);
return g_152;
}
public static Val eyes_22(Val c_157) { Val m_158 = default(Val);
m_158 = (Val)new Three.MeshBasicMaterial(J.O(L12, 15788287d));
return J.M(J.A((-1d), 1d), N.map, ref S[896], J.F1((_44, s_159) => { Val e_160 = (Val)new Three.Mesh((Val)new Three.SphereGeometry(0.13d, 14d, 8d, 0d, 6.29d, 0.9d, 1.6d), m_158);
_ = J.M(J.Get(e_160, N.position, ref S[897]), N.set, ref S[898], (J.N(s_159) * 0.3d), 0.22d, 1.02d);
_ = J.Set(J.Get(e_160, N.scale, ref S[900]), N.z, ref S[901], 0.4d);
_ = J.Set(J.Get(e_160, N.rotation, ref S[903]), N.z, ref S[904], (J.N(s_159) * (-0.25d)));
_ = J.M(J.Get(c_157, N.m, ref S[905]), N.add, ref S[906], e_160);
return e_160;
}));
}
}
}
