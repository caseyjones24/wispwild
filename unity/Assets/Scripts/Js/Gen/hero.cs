// Written by unity/tools/translate from src/hero.js. Do not edit: change the browser game and run the tool again.
#pragma warning disable
using System;
using Unity.IL2CPP.CompilerServices;

namespace Wisp.Js {
[Il2CppSetOption(Option.NullChecks, false), Il2CppSetOption(Option.ArrayBoundsChecks, false)]
public static class M_hero {
static readonly Site[] S = new Site[379];
static readonly Lit L0 = new Lit(N.value);
static readonly Lit L1 = new Lit(N.c, N.t, N.l);
static readonly Lit L2 = new Lit(N.transparent, N.depthWrite, N.uniforms, N.vertexShader, N.fragmentShader);
static readonly Lit L3 = new Lit(N.lit, N.rig);
static readonly Lit L4 = new Lit(N.n, N.color, N.speed, N.life, N.size);
static readonly Lit L5 = new Lit(N.color, N.roughness);
static readonly Lit L6 = new Lit(N.color, N.metalness, N.roughness, N.envMap, N.envMapIntensity);
static readonly Lit L7 = new Lit(N.depth, N.bevelEnabled, N.bevelSize, N.bevelThickness, N.bevelSegments);
public static double HERO_SCALE_9;
public static Val q1_10;
public static Val q2_11;
public static Val q3_12;
public static Val e1_13;
public static Val v1_14;
public static Val v2_15;
public static Val UNIT_16;
public static Val WHITE_17;
public static readonly Cls Flame_20 = new Cls("Flame");
public static readonly Cls HeroLook_21 = new Cls("HeroLook");
static Arr kept150;
internal static bool begun;
// As before the first start: nothing of the last one is held on to.
public static void Again() { begun = false; HERO_SCALE_9 = default(double); q1_10 = default(Val); q2_11 = default(Val); q3_12 = default(Val); e1_13 = default(Val); v1_14 = default(Val); v2_15 = default(Val); UNIT_16 = default(Val); WHITE_17 = default(Val); }
public static void Init() { if (begun) return; begun = true;
M_shaders.Init();
M_fx.Init();
M_audio.Init();
M_cast.Init();
Main();
}
static Val Main() { Val self = default(Val);
HERO_SCALE_9 = 0.74d;
q1_10 = (Val)new Three.Quaternion();
q2_11 = (Val)new Three.Quaternion();
q3_12 = (Val)new Three.Quaternion();
e1_13 = (Val)new Three.Euler();
v1_14 = (Val)new Three.Vector3();
v2_15 = (Val)new Three.Vector3();
UNIT_16 = (Val)new Three.Quaternion();
WHITE_17 = (Val)new Three.Color(1d, 1d, 1d);
Flame_20.Setup(default(Val));
Flame_20.ctor = (Fn)J.F1(Flame_20_ctor).o;
Flame_20.Method(N.update, J.F3(Flame_20_update));
HeroLook_21.Setup(default(Val));
HeroLook_21.ctor = (Fn)J.F1(HeroLook_21_ctor).o;
HeroLook_21.Method(N.dress, J.F1(HeroLook_21_dress));
HeroLook_21.Method(N.grow, J.F2(HeroLook_21_grow));
HeroLook_21.Method(N.point, J.F5(HeroLook_21_point));
HeroLook_21.Method(N.swim, J.F2(HeroLook_21_swim));
HeroLook_21.Method(N.hold, J.F1(HeroLook_21_hold));
HeroLook_21.Method(N.update, J.F2(HeroLook_21_update));
return default(Val);
}
public static Val Flame_20_ctor(Val self, Val p1_0) { Val color_71 = J.Def(p1_0) ? p1_0 : (Val)(16756832d);
Val geo_73 = default(Val);
_ = J.Set(self, N.g, ref S[0], (Val)new Three.Group());
_ = J.Set(J.Get(J.Get(self, N.g, ref S[3]), N.userData, ref S[4]), N.global, ref S[5], true);
_ = J.Set(self, N.col, ref S[6], (Val)new Three.Color(color_71));
_ = J.Set(self, N.time, ref S[7], J.O(L0, 0d));
_ = J.Set(self, N.lean, ref S[8], J.O(L0, (Val)new Three.Vector2()));
Val prof_72 = J.A();
{ double i_75 = 0d;
for (; (i_75 <= 18d); i_75++) { { double t_76 = (i_75 / 18d);
_ = J.M(prof_72, N.push, ref S[9], (Val)new Three.Vector2(Lib.Max(0.0005d, (Lib.Pow(Lib.Sin((Lib.Min(1d, Lib.Pow(t_76, 0.55d)) * Math.PI)), 1.1d) * 0.036d)), ((t_76 * 0.15d) - 0.045d)));
} } }
geo_73 = (Val)new Three.LatheGeometry(prof_72, 14d);
Val part_74(double k_77, double a_78, double order_79) { Val u_80 = J.O(L1, J.O(L0, (Val)new Three.Color()), J.Get(self, N.time, ref S[10]), J.Get(self, N.lean, ref S[11]));
Val m_81 = (Val)new Three.Mesh(geo_73, (Val)new Three.ShaderMaterial(J.O(L2, true, false, u_80, string.Concat("uniform float t; uniform vec2 l; varying vec3 vN, vV; varying float vH; void main(){ vec3 p = position * ", J.S(J.M((Val)(k_77), N.toFixed, ref S[12], 2d)), "; float h = clamp((position.y + 0.045) / 0.15, 0.0, 1.0); vH = h; p.x += h * h * (0.020 * sin(h * 5.0 + t * 7.0) + l.x); p.z += h * h * (0.014 * cos(h * 6.0 + t * 5.3) + l.y); p.y *= 1.0 + 0.08 * sin(t * 11.0); vec4 q = modelViewMatrix * vec4(p, 1.0); vN = normalize(normalMatrix * normal); vV = normalize(-q.xyz); gl_Position = projectionMatrix * q; }"), string.Concat("uniform vec3 c; varying vec3 vN, vV; varying float vH; void main(){ float f = clamp(dot(normalize(vN), vV), 0.0, 1.0); gl_FragColor = vec4(c, ", J.S(J.M((Val)(a_78), N.toFixed, ref S[13], 2d)), " * smoothstep(0.05, 0.55, f) * smoothstep(1.0, 0.7, vH)); }"))));
_ = J.Set(m_81, N.renderOrder, ref S[14], order_79);
_ = J.Set(m_81, N.frustumCulled, ref S[15], false);
_ = J.M(J.Get(self, N.g, ref S[16]), N.add, ref S[17], m_81);
return J.Get(J.Get(u_80, N.c, ref S[18]), N.value, ref S[19]);
}
_ = J.Set(self, N.outer, ref S[20], part_74(1d, 0.9d, 6d));
_ = J.Set(self, N.inner, ref S[21], part_74(0.62d, 0.95d, 7d));
_ = J.Set(self, N.glow, ref S[22], M_fx.glowSprite_24((Val)(16777215d), 0.5d, 0.25d));
_ = J.Set(J.Get(self, N.glow, ref S[24]), N.frustumCulled, ref S[25], false);
_ = J.M(J.Get(self, N.g, ref S[26]), N.add, ref S[27], J.Get(self, N.glow, ref S[28]));
return default(Val);
}
public static Val Flame_20_update(Val self, Val t_82, Val s_83, Val p3_2) { Val pulse_84 = J.Def(p3_2) ? p3_2 : (Val)(0d);
_ = J.Set(J.Get(self, N.time, ref S[30]), N.value, ref S[31], t_82);
_ = J.M(J.M(J.Get(self, N.outer, ref S[32]), N.copy, ref S[33], J.Get(self, N.col, ref S[34])), N.multiplyScalar, ref S[35], 1.5d);
_ = J.M(J.M(J.M(J.Get(self, N.inner, ref S[36]), N.copy, ref S[37], J.Get(self, N.col, ref S[38])), N.lerp, ref S[39], WHITE_17, 0.65d), N.multiplyScalar, ref S[40], 1.6d);
_ = J.M(J.Get(J.Get(self, N.g, ref S[41]), N.scale, ref S[42]), N.setScalar, ref S[43], (J.N(s_83) * (1d + (J.N(pulse_84) * 0.6d))));
_ = J.M(J.Get(J.Get(J.Get(self, N.glow, ref S[44]), N.material, ref S[45]), N.color, ref S[46]), N.copy, ref S[47], J.Get(self, N.col, ref S[48]));
_ = J.Set(J.Get(J.Get(self, N.glow, ref S[51]), N.material, ref S[52]), N.opacity, ref S[53], Lib.Min(1d, (0.22d + (J.N(pulse_84) * 0.5d))));
return default(Val);
}
public static Val HeroLook_21_ctor(Val self, Val player_85) { _ = J.Set(self, N.pl, ref S[54], player_85);
_ = J.Set(self, N.stage, ref S[55], 0d);
_ = J.Set(self, N.man, ref S[57], J.New((Val)M_cast.Person_23, J.At(M_cast.HERO_STAGES_43, 0d), J.O(L3, false, J.Get(player_85, N.model, ref S[56]))));
_ = J.Set(self, N.staff, ref S[58], makeStaff_19(default(Val)));
_ = J.Set(self, N.slot, ref S[61], J.GetK(J.Get(J.Get(self, N.man, ref S[59]), N.b, ref S[60]), Three.PropertyBinding.sanitizeNodeName("handslot.r")));
_ = J.M(J.Get(self, N.slot, ref S[62]), N.add, ref S[63], J.Get(self, N.staff, ref S[64]));
_ = J.Set(self, N.flame, ref S[65], J.New((Val)Flame_20));
_ = J.Set(self, N.col, ref S[68], J.Get(J.Get(self, N.flame, ref S[66]), N.col, ref S[67]));
_ = J.Set(self, N.want, ref S[69], (Val)new Three.Color());
_ = J.Set(self, N.lit, ref S[70], (Val)new Three.Color());
_ = J.Set(self, N.added, ref S[71], false);
_ = J.Set(self, N.w, ref S[72], 1d);
_ = J.Set(self, N.run, ref S[73], 0d);
_ = J.Set(self, N.growT, ref S[74], 0d);
_ = J.Set(self, N.size, ref S[75], 0.75d);
_ = J.M(self, N.dress, ref S[76], 0d);
return default(Val);
}
public static Val HeroLook_21_dress(Val self, Val n_86) { Val L_87 = J.GetK(M_cast.HERO_STAGES_43, J.Set(self, N.stage, ref S[77], n_86));
_ = J.M(J.Get(self, N.man, ref S[78]), N.wear, ref S[79], L_87);
Val T_88 = (J.NN(out Val t5, J.Get(L_87, N.tier, ref S[80])) ? t5 : (Val)(0d));
{ Arr t6 = J.It(J.Get(J.Get(J.Get(self, N.staff, ref S[81]), N.userData, ref S[82]), N.bands, ref S[83])); for (int it6 = 0; it6 < t6.n; it6++) { Val b_89 = t6.a[it6];
{ _ = J.Set(b_89, N.visible, ref S[92], (J.Ge(T_88, J.At(J.Get(J.Get(b_89, N.userData, ref S[86]), N.tier, ref S[87]), 0d)) && J.Le(T_88, J.At(J.Get(J.Get(b_89, N.userData, ref S[90]), N.tier, ref S[91]), 1d))));
} } }
return default(Val);
}
public static Val HeroLook_21_grow(Val self, Val dt_90, Val G_91) { Val s_92 = J.Get(G_91, N.state, ref S[93]);
double want_93 = heroStage_18(s_92);
if ((J.Eq(J.Get(s_92, N.stage, ref S[94]), default(Val)) || !J.T(J.Get(self, N.@checked, ref S[95])))) { _ = J.Set(self, N.@checked, ref S[96], true);
if ((J.Eq(J.Get(s_92, N.stage, ref S[97]), default(Val)) || (J.N(J.Get(s_92, N.stage, ref S[99])) > want_93))) { _ = J.Set(s_92, N.stage, ref S[100], want_93);
}
if (!J.Eq(J.Get(self, N.stage, ref S[101]), J.Get(s_92, N.stage, ref S[102]))) { _ = J.M(self, N.dress, ref S[103], J.Get(s_92, N.stage, ref S[104]));
}
}
if ((want_93 <= J.N(J.Get(s_92, N.stage, ref S[106])))) { if (!J.Eq(J.Get(self, N.stage, ref S[107]), J.Get(s_92, N.stage, ref S[108]))) { _ = J.M(self, N.dress, ref S[109], J.Get(s_92, N.stage, ref S[110]));
}
_ = J.Set(self, N.growT, ref S[111], 0d);
return default(Val);
}
Val quiet_94 = (J.T(out Val t8, (J.T(out Val t9, (Val)(((((!J.T(J.Get(G_91, N.cut, ref S[112])) && !J.T((J.NN(out Val t11, J.Get(G_91, N.waking, ref S[113])) ? J.CS(t11, G_91) : default(Val)))) && !J.T(J.Get(G_91, N.celeb, ref S[114]))) && !J.T(J.Get(G_91, N.mapView, ref S[115]))) && !J.T(J.M(J.Get(G_91, N.ui, ref S[116]), N.dialogueActive, ref S[117]))))) ? J.Get(J.Get(self, N.pl, ref S[118]), N.grounded, ref S[119]) : t9)) ? (Val)(!J.T(J.Get(J.Get(self, N.pl, ref S[120]), N.frozen, ref S[121]))) : t8);
_ = J.Set(self, N.growT, ref S[123], (J.T(quiet_94) ? J.Add(J.Get(self, N.growT, ref S[122]), dt_90) : (Val)(0d)));
if ((J.N(J.Get(self, N.growT, ref S[125])) < 2.5d)) { return default(Val);
}
_ = J.Set(self, N.growT, ref S[126], 0d);
_ = J.Set(s_92, N.stage, ref S[127], want_93);
_ = J.M(self, N.dress, ref S[128], want_93);
Val L_95 = J.At(M_cast.HERO_STAGES_43, want_93);
_ = M_audio.sfx_20((Val)("wisp"), default(Val));
_ = M_audio.sfx_20((Val)("spark"), default(Val));
_ = M_fx.burst_22(J.M(J.M(v1_14, N.copy, ref S[129], J.Get(J.Get(self, N.pl, ref S[130]), N.pos, ref S[131])), N.setY, ref S[132], (J.Yn(J.Get(J.Get(self, N.pl, ref S[133]), N.pos, ref S[134]), ref S[135]) + 1d)), J.O(L4, 60d, J.M(J.Get(self, N.col, ref S[136]), N.getHex, ref S[137]), 5d, 0.9d, 0.4d));
if (((Lib.Hypot(J.Xn(J.Get(J.Get(self, N.pl, ref S[144]), N.vel, ref S[145]), ref S[146]), J.Zn(J.Get(J.Get(self, N.pl, ref S[147]), N.vel, ref S[148]), ref S[149])) < 1d) && (J.Gn(J.Get(self, N.pl, ref S[152]), N.lockT, ref S[153]) <= 0d))) { _ = J.M(J.Get(self, N.pl, ref S[154]), N.oneShot, ref S[155], "Cheer", 1.4d);
}
_ = J.M(J.Get(G_91, N.ui, ref S[156]), N.banner, ref S[157], "your magic has grown", J.Get(L_95, N.name, ref S[158]), J.Get(L_95, N.text, ref S[159]));
if (J.NN(out Val t12, J.Get(G_91, N.save, ref S[160]))) { _ = J.CS(t12, G_91); }
return default(Val);
}
public static Val HeroLook_21_point(Val self, Val name_96, Val x_97, Val y_98, Val z_99, Val k_100) { Val b_101 = J.GetK(J.Get(J.Get(self, N.man, ref S[161]), N.b, ref S[162]), Three.PropertyBinding.sanitizeNodeName(name_96));
if (!J.T(b_101)) { return default(Val);
}
_ = J.M(J.Get(J.Get(self, N.pl, ref S[163]), N.model, ref S[164]), N.getWorldQuaternion, ref S[165], q2_11);
_ = J.M(J.M(J.M(v2_15, N.set, ref S[166], x_97, y_98, z_99), N.normalize, ref S[167]), N.applyQuaternion, ref S[168], q2_11);
_ = J.M(J.Get(b_101, N.parent, ref S[169]), N.getWorldQuaternion, ref S[170], q1_10);
_ = J.M(J.M(q2_11, N.copy, ref S[171], q1_10), N.multiply, ref S[172], J.Get(b_101, N.quaternion, ref S[173]));
_ = J.M(J.M(v1_14, N.set, ref S[174], 0d, 1d, 0d), N.applyQuaternion, ref S[175], q2_11);
_ = J.M(J.M(q3_12, N.setFromUnitVectors, ref S[176], v1_14, v2_15), N.multiply, ref S[177], q2_11);
_ = J.M(J.Get(b_101, N.quaternion, ref S[178]), N.slerp, ref S[179], J.M(J.M(q1_10, N.invert, ref S[180]), N.multiply, ref S[181], q3_12), k_100);
_ = J.M(b_101, N.updateMatrixWorld, ref S[182], true);
return default(Val);
}
public static Val HeroLook_21_swim(Val self, Val dt_102, Val G_103) { Val pl_104 = J.Get(self, N.pl, ref S[183]);
double k_105 = (J.T(out double t13, J.Gn(pl_104, N.swimK, ref S[184])) ? t13 : 0d);
double t_106 = (J.T(out double t14, J.Gn(pl_104, N.treadK, ref S[185])) ? t14 : 0d);
if ((t_106 < 0.01d)) { return default(Val);
}
_ = J.Set(self, N.stroke, ref S[187], ((J.T(out double t15, J.Gn(self, N.stroke, ref S[186])) ? t15 : 0d) + (J.N(dt_102) * (1.6d + (5.2d * k_105)))));
double a_107 = J.Gn(self, N.stroke, ref S[188]);
_ = J.M(J.Get(pl_104, N.model, ref S[189]), N.updateWorldMatrix, ref S[190], true, true);
{ Arr t16 = (kept150 ??= J.It(J.A(1d, (-1d)))); for (int it16 = 0; it16 < t16.n; it16++) { Val s_108 = t16.a[it16];
{ string side_109 = ((J.N(s_108) > 0d) ? ".l" : ".r");
double p_110 = (a_107 + ((J.N(s_108) > 0d) ? 0d : Math.PI));
double c_111 = (Lib.Sin((a_107 * 1.3d)) * 0.25d);
_ = J.M(self, N.point, ref S[191], ("upperarm" + side_109), (J.N(s_108) * (0.9d - (0.55d * k_105))), ((Lib.Cos(p_110) * k_105) - (0.35d * (1d - k_105))), (((-Lib.Sin(p_110)) * k_105) + ((0.35d + c_111) * (1d - k_105))), t_106);
_ = J.M(self, N.point, ref S[192], ("lowerarm" + side_109), (J.N(s_108) * (0.8d - (0.65d * k_105))), ((Lib.Cos((p_110 + 0.35d)) * k_105) - (0.15d * (1d - k_105))), (((-Lib.Sin((p_110 + 0.35d))) * k_105) + ((0.6d - c_111) * (1d - k_105))), t_106);
double f_112 = (Lib.Sin(((a_107 * 2.2d) + ((J.N(s_108) > 0d) ? 0d : Math.PI))) * (0.25d + (0.1d * k_105)));
_ = J.M(self, N.point, ref S[193], ("upperleg" + side_109), (J.N(s_108) * 0.12d), (-1d), f_112, t_106);
_ = J.M(self, N.point, ref S[194], ("lowerleg" + side_109), (J.N(s_108) * 0.08d), (-1d), ((f_112 * 0.6d) - 0.2d), t_106);
} } }
_ = J.M(self, N.point, ref S[195], "head", ((Lib.Sin(a_107) * 0.12d) * k_105), 1d, ((-1.9d) * k_105), k_105);
return default(Val);
}
public static Val HeroLook_21_hold(Val self, Val dt_113) { Val pl_114 = J.Get(self, N.pl, ref S[196]);
Val n_115 = (J.T(out Val t17, J.Get(pl_114, N.curName, ref S[197])) ? t17 : (Val)(""));
double run_116 = (J.T(J.M(Lib.Regex("^(Running|Walking)", ""), N.test, ref S[198], n_115)) ? 1d : 0d);
double calm_117 = (((J.T(run_116) || J.Eq(n_115, (Val)("Idle"))) && J.T(J.Get(pl_114, N.grounded, ref S[199]))) ? 1d : 0d);
_ = J.Set(self, N.w, ref S[202], J.Add(J.Get(self, N.w, ref S[200]), (Val)(((calm_117 - J.N(J.Get(self, N.w, ref S[201]))) * Lib.Min(1d, (J.N(dt_113) * 11d))))));
_ = J.Set(self, N.run, ref S[205], J.Add(J.Get(self, N.run, ref S[203]), (Val)(((run_116 - J.N(J.Get(self, N.run, ref S[204]))) * Lib.Min(1d, (J.N(dt_113) * 9d))))));
Val S_118 = J.Get(self, N.staff, ref S[206]);
Val k_119 = J.Get(self, N.w, ref S[207]);
Val r_120 = J.Get(self, N.run, ref S[208]);
_ = J.M(J.Get(pl_114, N.model, ref S[209]), N.updateWorldMatrix, ref S[210], true, true);
if ((J.N(k_119) < 0.01d)) { _ = J.M(J.Get(S_118, N.quaternion, ref S[211]), N.copy, ref S[212], UNIT_16);
_ = J.M(J.Get(S_118, N.position, ref S[213]), N.set, ref S[214], 0d, 0d, 0d);
return default(Val);
}
_ = J.M(J.M(J.Get(self, N.slot, ref S[215]), N.getWorldQuaternion, ref S[216], q1_10), N.invert, ref S[217]);
_ = J.M(J.Get(pl_114, N.model, ref S[218]), N.getWorldQuaternion, ref S[219], q2_11);
_ = J.M(J.M(q1_10, N.multiply, ref S[220], q2_11), N.multiply, ref S[221], J.M(q2_11, N.setFromEuler, ref S[222], J.M(e1_13, N.set, ref S[223], (0.05d + (0.3d * J.N(r_120))), 0.2d, 0.1d, "YXZ")));
_ = J.M(J.Get(S_118, N.quaternion, ref S[224]), N.slerpQuaternions, ref S[225], UNIT_16, q1_10, k_119);
double h_121 = J.Yn(J.M(J.Get(pl_114, N.model, ref S[226]), N.worldToLocal, ref S[227], J.M(J.Get(self, N.slot, ref S[228]), N.getWorldPosition, ref S[229], v1_14)), ref S[230]);
_ = J.M(J.M(J.Get(S_118, N.position, ref S[231]), N.set, ref S[232], 0d, (J.N(k_119) * (((0.87d - h_121) * (1d - J.N(r_120))) + (0.12d * J.N(r_120)))), 0d), N.applyQuaternion, ref S[233], J.Get(S_118, N.quaternion, ref S[234]));
_ = J.M(S_118, N.updateMatrixWorld, ref S[235], true);
return default(Val);
}
public static Val HeroLook_21_update(Val self, Val dt_122, Val G_123) { Val pl_124 = J.Get(self, N.pl, ref S[236]);
Val F_125 = J.Get(self, N.flame, ref S[237]);
if ((J.T((J.NN(out Val t18, G_123) ? J.Get(t18, N.scene, ref S[238]) : default(Val))) && !J.T(J.Get(self, N.added, ref S[239])))) { _ = J.M(J.Get(G_123, N.scene, ref S[240]), N.add, ref S[241], J.Get(F_125, N.g, ref S[242]));
_ = J.Set(self, N.added, ref S[243], true);
}
if ((J.T(J.Get(G_123, N.state, ref S[244])) && J.T(J.Get(G_123, N.ui, ref S[245])))) { _ = J.M(self, N.grow, ref S[246], dt_122, G_123);
}
_ = J.Set(J.Tmp(out Val t19, J.Get(self, N.man, ref S[247])), N.joy, ref S[252], (J.Gn(t19, N.joy, ref S[248]) + (((J.Eq(J.Get(pl_124, N.curName, ref S[249]), (Val)("Cheer")) ? 1d : 0d) - J.Gn(J.Get(self, N.man, ref S[250]), N.joy, ref S[251])) * Lib.Min(1d, (J.N(dt_122) * 8d)))));
_ = J.M(self, N.swim, ref S[253], dt_122, G_123);
_ = J.M(J.Get(self, N.man, ref S[254]), N.update, ref S[255], dt_122, (J.T((J.NN(out Val t20, J.Get(G_123, N.ray, ref S[256])) ? J.Get(t20, N.riding, ref S[257]) : default(Val))) ? 8d : Lib.Hypot(J.Xn(J.Get(pl_124, N.vel, ref S[258]), ref S[259]), J.Zn(J.Get(pl_124, N.vel, ref S[260]), ref S[261]))), (J.T(J.Get(pl_124, N.grounded, ref S[262])) ? 0d : J.Yn(J.Get(pl_124, N.vel, ref S[263]), ref S[264])));
_ = J.M(self, N.hold, ref S[265], dt_122);
Val k_126 = (J.NN(out Val t21, J.Get(G_123, N.state, ref S[266])) ? J.Get(t21, N.slot1, ref S[267]) : default(Val));
Val w_127 = (J.T(out Val t22, k_126) ? (J.NN(out Val t23, J.Get(G_123, N.wisps, ref S[268])) ? J.GetK(t23, k_126) : default(Val)) : t22);
double pulse_128 = (J.T(w_127) ? J.Gn(w_127, N.pulse, ref S[269]) : 0d);
Val L_129 = J.GetK(M_cast.HERO_STAGES_43, J.Get(self, N.stage, ref S[270]));
_ = J.M(J.Get(self, N.want, ref S[271]), N.set, ref S[272], (J.T(w_127) ? J.Get(w_127, N.color, ref S[273]) : (Val)(16756832d)));
_ = J.M(J.Get(self, N.col, ref S[274]), N.lerp, ref S[275], J.Get(self, N.want, ref S[276]), Lib.Min(1d, (J.N(dt_122) * 6d)));
_ = J.Set(self, N.size, ref S[280], J.Add(J.Get(self, N.size, ref S[277]), (Val)(((J.N(J.Get(L_129, N.flame, ref S[278])) - J.N(J.Get(self, N.size, ref S[279]))) * Lib.Min(1d, (J.N(dt_122) * 2d))))));
_ = J.Set(J.Get(F_125, N.g, ref S[286]), N.visible, ref S[287], (J.T(out Val t25, J.Get(J.Get(pl_124, N.root, ref S[282]), N.visible, ref S[283])) ? J.Get(J.Get(pl_124, N.model, ref S[284]), N.visible, ref S[285]) : t25));
_ = J.M(J.Get(self, N.staff, ref S[288]), N.localToWorld, ref S[289], J.M(J.Get(J.Get(F_125, N.g, ref S[290]), N.position, ref S[291]), N.copy, ref S[292], J.Get(J.Get(J.Get(self, N.staff, ref S[293]), N.userData, ref S[294]), N.top, ref S[295])));
_ = J.M(J.Get(J.Get(F_125, N.lean, ref S[296]), N.value, ref S[297]), N.lerp, ref S[298], J.M(v2_15, N.set, ref S[299], ((-J.Xn(J.Get(pl_124, N.vel, ref S[300]), ref S[301])) * 0.006d), ((-J.Zn(J.Get(pl_124, N.vel, ref S[302]), ref S[303])) * 0.006d), 0d), Lib.Min(1d, (J.N(dt_122) * 6d)));
_ = J.M(F_125, N.update, ref S[304], J.Get(G_123, N.time, ref S[305]), J.Get(self, N.size, ref S[306]), pulse_128);
_ = J.M(J.Get(self, N.man, ref S[307]), N.setGlow, ref S[308], J.M(J.M(J.Get(self, N.lit, ref S[309]), N.copy, ref S[310], J.Get(self, N.col, ref S[311])), N.addScalar, ref S[312], 0.15d));
return default(Val);
}
public static double heroStage_18(Val s_22) { if ((J.T(J.Get(s_22, N.sunEnd, ref S[313])) || J.T((J.NN(out Val t26, J.Get(s_22, N.sun, ref S[314])) ? J.Get(t26, N.given, ref S[315]) : default(Val))))) { return 5d;
}
if (J.T(J.Get(s_22, N.solar, ref S[316]))) { return 4d;
}
if (J.T(J.Get(s_22, N.heart3, ref S[317]))) { return 3d;
}
double n_23 = ((((J.T(J.Get(s_22, N.heart, ref S[318])) ? 1d : 0d) + (J.T(J.Get(s_22, N.heart2, ref S[319])) ? 1d : 0d)) + (J.T(J.Get(s_22, N.heart4, ref S[320])) ? 1d : 0d)) + (J.T(J.Get(s_22, N.heart5, ref S[321])) ? 1d : 0d));
return ((n_23 > 1d) ? 2d : n_23);
}
public static Val makeStaff_19(Val p12_0) { Val color_24 = J.Def(p12_0) ? p12_0 : (Val)(10512956d);
Val g_25 = default(Val);
Val wood_26 = default(Val);
Val gold_27 = default(Val);
g_25 = (Val)new Three.Group();
wood_26 = M_shaders.shiny_9(J.O(L5, color_24, 0.85d));
gold_27 = M_shaders.shiny_9(J.O(L6, 14263361d, 0.55d, 0.4d, M_cast.goldEnv_25(), 0.9d));
Val tube_28(Val pts_30, Val r_31, double n_32) { Val c_33 = (Val)new Three.CatmullRomCurve3(J.M(pts_30, N.map, ref S[322], J.F1((_14, p_39) => (Val)new Three.Vector3(J.A0().AddAll(p_39)))));
Val G_34 = (Val)new Three.TubeGeometry(c_33, n_32, 1d, 9d);
Val p_35 = J.Get(J.Get(G_34, N.attributes, ref S[323]), N.position, ref S[324]);
Val q_36 = (Val)new Three.Vector3();
Val o_37 = (Val)new Three.Vector3();
{ double i_40 = 0d;
for (; (i_40 <= n_32); i_40++) { { _ = J.M(c_33, N.getPointAt, ref S[325], (i_40 / n_32), o_37);
Val k_41 = J.C(r_31, (i_40 / n_32));
{ double j_42 = 0d;
for (; (j_42 <= 9d); j_42++) { { double m_43 = ((i_40 * 10d) + j_42);
_ = J.M(J.M(J.M(J.M(q_36, N.fromBufferAttribute, ref S[326], p_35, m_43), N.sub, ref S[327], o_37), N.multiplyScalar, ref S[328], (J.N(k_41) * (1d + (0.07d * Lib.Sin((((j_42 % 9d) * 1.4d) + (i_40 * 0.9d))))))), N.add, ref S[329], o_37);
_ = J.M(p_35, N.setXYZ, ref S[330], m_43, J.X(q_36, ref S[331]), J.Y(q_36, ref S[332]), J.Z(q_36, ref S[333]));
} } }
} } }
_ = J.M(G_34, N.computeVertexNormals, ref S[334]);
Val x_38 = (Val)new Three.Mesh(G_34, wood_26);
_ = J.Set(x_38, N.castShadow, ref S[335], true);
_ = J.Set(x_38, N.frustumCulled, ref S[336], false);
_ = J.M(g_25, N.add, ref S[337], x_38);
return default(Val);
}
_ = tube_28(J.A(J.A(0d, (-0.86d), 0d), J.A(0.012d, (-0.4d), 0.01d), J.A(0d, 0d, 0d), J.A((-0.014d), 0.4d, 0d), J.A(0d, 0.72d, 0d)), J.F1((_15, t_44) => (Val)(((0.036d + (0.014d * J.N(t_44))) + (0.006d * Lib.Sin((J.N(t_44) * 24d)))))), 26d);
_ = tube_28(J.A(J.A(0d, 0.66d, 0d), J.A(0.05d, 0.82d, 0d), J.A(0.19d, 0.93d, 0d), J.A(0.24d, 1.11d, 0d), J.A(0.13d, 1.29d, 0d), J.A((-0.06d), 1.31d, 0d), J.A((-0.17d), 1.19d, 0d), J.A((-0.13d), 1.08d, 0d)), J.F1((_16, t_45) => (Val)((0.052d - (0.03d * J.N(t_45))))), 26d);
_ = tube_28(J.A(J.A(0d, 0.68d, 0d), J.A((-0.06d), 0.78d, 0.02d), J.A((-0.14d), 0.85d, 0.03d), J.A((-0.17d), 0.95d, 0.03d)), J.F1((_17, t_46) => (Val)((0.036d * (1d - (J.N(t_46) * 0.85d))))), 10d);
_ = J.Set(J.Get(g_25, N.userData, ref S[349]), N.bands, ref S[350], J.M(J.A(J.A(0.6d, 0.056d), J.A(0.66d, 0.062d), J.A((-0.8d), 0.045d)), N.map, ref S[339], J.F1((_18, p18_0) => { Val y_47 = J.At(p18_0, 0d);
Val r_48 = J.At(p18_0, 1d);
Val t_49 = (Val)new Three.Mesh((Val)new Three.TorusGeometry(r_48, 0.016d, 8d, 20d), gold_27);
_ = J.Set(J.Get(t_49, N.rotation, ref S[341]), N.x, ref S[342], (Math.PI / 2d));
_ = J.Set(J.Get(t_49, N.position, ref S[344]), N.y, ref S[345], y_47);
_ = J.Set(t_49, N.castShadow, ref S[346], true);
_ = J.Set(t_49, N.frustumCulled, ref S[347], false);
_ = J.M(g_25, N.add, ref S[348], t_49);
return t_49;
})));
Val add_29(Val geo_50, double tier_51, Val only_52, Val fix_53) { Val m_54 = (Val)new Three.Mesh(geo_50, gold_27);
if (J.NN(out Val t30, fix_53)) { _ = J.C(t30, m_54); }
_ = J.Set(m_54, N.castShadow, ref S[351], true);
_ = J.Set(m_54, N.frustumCulled, ref S[352], false);
_ = J.Set(J.Get(m_54, N.userData, ref S[354]), N.tier, ref S[355], J.A(tier_51, (J.T(only_52) ? tier_51 : 9d)));
_ = J.M(g_25, N.add, ref S[356], m_54);
_ = J.M(J.Get(J.Get(g_25, N.userData, ref S[357]), N.bands, ref S[358]), N.push, ref S[359], m_54);
return default(Val);
}
_ = J.M(J.Get(J.Get(g_25, N.userData, ref S[360]), N.bands, ref S[361]), N.forEach, ref S[362], J.F1((_20, b_55) => { _ = J.Set(J.Get(b_55, N.userData, ref S[364]), N.tier, ref S[365], J.A(2d, 9d));
return default(Val);
}));
{ Val pts_56 = J.A();
{ double i_57 = 0d;
for (; (i_57 <= 60d); i_57++) { { double t_58 = (i_57 / 60d);
double a_59 = (t_58 * 22d);
_ = J.M(pts_56, N.push, ref S[366], (Val)new Three.Vector3((Lib.Cos(a_59) * (0.052d + (t_58 * 0.012d))), (0.12d + (t_58 * 0.44d)), (Lib.Sin(a_59) * (0.052d + (t_58 * 0.012d)))));
} } }
_ = add_29((Val)new Three.TubeGeometry((Val)new Three.CatmullRomCurve3(pts_56), 110d, 0.011d, 6d), 3d, default(Val), default(Val));
}
{ Val sh_60 = (Val)new Three.Shape();
{ double i_62 = 0d;
for (; (i_62 <= 10d); i_62++) { { double a_63 = ((i_62 / 10d) * 6.2832d);
double r_64 = (J.T((i_62 % 2d)) ? 0.048d : 0.115d);
_ = J.CS(J.GetK(J.Tmp(out Val t33, sh_60), (J.T(i_62) ? "lineTo" : "moveTo")), t33, (Lib.Sin(a_63) * r_64), (Lib.Cos(a_63) * r_64));
} } }
Val st_61 = (Val)new Three.ExtrudeGeometry(sh_60, J.O(L7, 0.025d, true, 0.012d, 0.014d, 2d));
_ = add_29(st_61, 4d, (Val)(true), J.F1((_21, m_65) => J.M(J.Get(m_65, N.position, ref S[367]), N.set, ref S[368], 0.05d, 1.43d, (-0.012d))));
}
_ = add_29((Val)new Three.TorusGeometry(0.3d, 0.018d, 8d, 48d), 5d, (Val)(true), J.F1((_22, m_66) => J.M(J.Get(m_66, N.position, ref S[369]), N.set, ref S[370], 0.02d, 1.08d, 0d)));
{ double i_67_o = 0d;
for (; (i_67_o < 12d); i_67_o++) { double i_67 = i_67_o;
{ double a_68 = default(double);
a_68 = ((i_67 / 12d) * 6.2832d);
if ((Math.Abs((a_68 - 4.712d)) < 0.3d)) { continue;
}
_ = add_29((Val)new Three.ConeGeometry((J.T((i_67 % 2d)) ? 0.026d : 0.036d), (J.T((i_67 % 2d)) ? 0.1d : 0.17d), 6d), 5d, (Val)(true), J.F1((_23, m_69) => { double r_70 = (J.T((i_67 % 2d)) ? 0.36d : 0.395d);
_ = J.M(J.Get(m_69, N.position, ref S[371]), N.set, ref S[372], (0.02d + (Lib.Cos(a_68) * r_70)), (1.08d + (Lib.Sin(a_68) * r_70)), 0d);
_ = J.Set(J.Get(m_69, N.rotation, ref S[374]), N.z, ref S[375], (a_68 - (Math.PI / 2d)));
return default(Val);
}));
} } }
_ = J.Set(J.Get(g_25, N.userData, ref S[377]), N.top, ref S[378], (Val)new Three.Vector3(0.02d, 1.06d, 0d));
return g_25;
}
}
}
