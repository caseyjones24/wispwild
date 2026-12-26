// Written by unity/tools/translate from src/hero.js. Do not edit: change the browser game and run the tool again.
#pragma warning disable
using System;
using Unity.IL2CPP.CompilerServices;

namespace Wisp.Js {
[Il2CppSetOption(Option.NullChecks, false), Il2CppSetOption(Option.ArrayBoundsChecks, false)]
public static class M_hero {
static readonly Site[] S = new Site[343];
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
public static Val e1_12;
public static Val v1_13;
public static Val v2_14;
public static Val UNIT_15;
public static Val WHITE_16;
public static readonly Cls Flame_19 = new Cls("Flame");
public static readonly Cls HeroLook_20 = new Cls("HeroLook");
internal static bool begun;
// As before the first start: nothing of the last one is held on to.
public static void Again() { begun = false; HERO_SCALE_9 = default(double); q1_10 = default(Val); q2_11 = default(Val); e1_12 = default(Val); v1_13 = default(Val); v2_14 = default(Val); UNIT_15 = default(Val); WHITE_16 = default(Val); }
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
e1_12 = (Val)new Three.Euler();
v1_13 = (Val)new Three.Vector3();
v2_14 = (Val)new Three.Vector3();
UNIT_15 = (Val)new Three.Quaternion();
WHITE_16 = (Val)new Three.Color(1d, 1d, 1d);
Flame_19.Setup(default(Val));
Flame_19.ctor = (Fn)J.F1(Flame_19_ctor).o;
Flame_19.Method(N.update, J.F3(Flame_19_update));
HeroLook_20.Setup(default(Val));
HeroLook_20.ctor = (Fn)J.F1(HeroLook_20_ctor).o;
HeroLook_20.Method(N.dress, J.F1(HeroLook_20_dress));
HeroLook_20.Method(N.grow, J.F2(HeroLook_20_grow));
HeroLook_20.Method(N.hold, J.F1(HeroLook_20_hold));
HeroLook_20.Method(N.update, J.F2(HeroLook_20_update));
return default(Val);
}
public static Val Flame_19_ctor(Val self, Val p1_0) { Val color_70 = J.Def(p1_0) ? p1_0 : (Val)(16756832d);
Val geo_72 = default(Val);
_ = J.Set(self, N.g, ref S[0], (Val)new Three.Group());
_ = J.Set(J.Get(J.Get(self, N.g, ref S[3]), N.userData, ref S[4]), N.global, ref S[5], true);
_ = J.Set(self, N.col, ref S[6], (Val)new Three.Color(color_70));
_ = J.Set(self, N.time, ref S[7], J.O(L0, 0d));
_ = J.Set(self, N.lean, ref S[8], J.O(L0, (Val)new Three.Vector2()));
Val prof_71 = J.A();
{ double i_74 = 0d;
for (; (i_74 <= 18d); i_74++) { { double t_75 = (i_74 / 18d);
_ = J.M(prof_71, N.push, ref S[9], (Val)new Three.Vector2(Lib.Max(0.0005d, (Lib.Pow(Lib.Sin((Lib.Min(1d, Lib.Pow(t_75, 0.55d)) * Math.PI)), 1.1d) * 0.036d)), ((t_75 * 0.15d) - 0.045d)));
} } }
geo_72 = (Val)new Three.LatheGeometry(prof_71, 14d);
Val part_73(double k_76, double a_77, double order_78) { Val u_79 = J.O(L1, J.O(L0, (Val)new Three.Color()), J.Get(self, N.time, ref S[10]), J.Get(self, N.lean, ref S[11]));
Val m_80 = (Val)new Three.Mesh(geo_72, (Val)new Three.ShaderMaterial(J.O(L2, true, false, u_79, string.Concat("uniform float t; uniform vec2 l; varying vec3 vN, vV; varying float vH; void main(){ vec3 p = position * ", J.S(J.M((Val)(k_76), N.toFixed, ref S[12], 2d)), "; float h = clamp((position.y + 0.045) / 0.15, 0.0, 1.0); vH = h; p.x += h * h * (0.020 * sin(h * 5.0 + t * 7.0) + l.x); p.z += h * h * (0.014 * cos(h * 6.0 + t * 5.3) + l.y); p.y *= 1.0 + 0.08 * sin(t * 11.0); vec4 q = modelViewMatrix * vec4(p, 1.0); vN = normalize(normalMatrix * normal); vV = normalize(-q.xyz); gl_Position = projectionMatrix * q; }"), string.Concat("uniform vec3 c; varying vec3 vN, vV; varying float vH; void main(){ float f = clamp(dot(normalize(vN), vV), 0.0, 1.0); gl_FragColor = vec4(c, ", J.S(J.M((Val)(a_77), N.toFixed, ref S[13], 2d)), " * smoothstep(0.05, 0.55, f) * smoothstep(1.0, 0.7, vH)); }"))));
_ = J.Set(m_80, N.renderOrder, ref S[14], order_78);
_ = J.Set(m_80, N.frustumCulled, ref S[15], false);
_ = J.M(J.Get(self, N.g, ref S[16]), N.add, ref S[17], m_80);
return J.Get(J.Get(u_79, N.c, ref S[18]), N.value, ref S[19]);
}
_ = J.Set(self, N.outer, ref S[20], part_73(1d, 0.9d, 6d));
_ = J.Set(self, N.inner, ref S[21], part_73(0.62d, 0.95d, 7d));
_ = J.Set(self, N.glow, ref S[22], M_fx.glowSprite_24((Val)(16777215d), 0.5d, 0.25d));
_ = J.Set(J.Get(self, N.glow, ref S[24]), N.frustumCulled, ref S[25], false);
_ = J.M(J.Get(self, N.g, ref S[26]), N.add, ref S[27], J.Get(self, N.glow, ref S[28]));
return default(Val);
}
public static Val Flame_19_update(Val self, Val t_81, Val s_82, Val p3_2) { Val pulse_83 = J.Def(p3_2) ? p3_2 : (Val)(0d);
_ = J.Set(J.Get(self, N.time, ref S[30]), N.value, ref S[31], t_81);
_ = J.M(J.M(J.Get(self, N.outer, ref S[32]), N.copy, ref S[33], J.Get(self, N.col, ref S[34])), N.multiplyScalar, ref S[35], 1.5d);
_ = J.M(J.M(J.M(J.Get(self, N.inner, ref S[36]), N.copy, ref S[37], J.Get(self, N.col, ref S[38])), N.lerp, ref S[39], WHITE_16, 0.65d), N.multiplyScalar, ref S[40], 1.6d);
_ = J.M(J.Get(J.Get(self, N.g, ref S[41]), N.scale, ref S[42]), N.setScalar, ref S[43], (J.N(s_82) * (1d + (J.N(pulse_83) * 0.6d))));
_ = J.M(J.Get(J.Get(J.Get(self, N.glow, ref S[44]), N.material, ref S[45]), N.color, ref S[46]), N.copy, ref S[47], J.Get(self, N.col, ref S[48]));
_ = J.Set(J.Get(J.Get(self, N.glow, ref S[51]), N.material, ref S[52]), N.opacity, ref S[53], Lib.Min(1d, (0.22d + (J.N(pulse_83) * 0.5d))));
return default(Val);
}
public static Val HeroLook_20_ctor(Val self, Val player_84) { _ = J.Set(self, N.pl, ref S[54], player_84);
_ = J.Set(self, N.stage, ref S[55], 0d);
_ = J.Set(self, N.man, ref S[57], J.New((Val)M_cast.Person_23, J.At(M_cast.HERO_STAGES_43, 0d), J.O(L3, false, J.Get(player_84, N.model, ref S[56]))));
_ = J.Set(self, N.staff, ref S[58], makeStaff_18(default(Val)));
_ = J.Set(self, N.slot, ref S[61], J.GetK(J.Get(J.Get(self, N.man, ref S[59]), N.b, ref S[60]), Three.PropertyBinding.sanitizeNodeName("handslot.r")));
_ = J.M(J.Get(self, N.slot, ref S[62]), N.add, ref S[63], J.Get(self, N.staff, ref S[64]));
_ = J.Set(self, N.flame, ref S[65], J.New((Val)Flame_19));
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
public static Val HeroLook_20_dress(Val self, Val n_85) { Val L_86 = J.GetK(M_cast.HERO_STAGES_43, J.Set(self, N.stage, ref S[77], n_85));
_ = J.M(J.Get(self, N.man, ref S[78]), N.wear, ref S[79], L_86);
Val T_87 = (J.NN(out Val t5, J.Get(L_86, N.tier, ref S[80])) ? t5 : (Val)(0d));
{ Arr t6 = J.It(J.Get(J.Get(J.Get(self, N.staff, ref S[81]), N.userData, ref S[82]), N.bands, ref S[83])); for (int it6 = 0; it6 < t6.n; it6++) { Val b_88 = t6.a[it6];
{ _ = J.Set(b_88, N.visible, ref S[92], (J.Ge(T_87, J.At(J.Get(J.Get(b_88, N.userData, ref S[86]), N.tier, ref S[87]), 0d)) && J.Le(T_87, J.At(J.Get(J.Get(b_88, N.userData, ref S[90]), N.tier, ref S[91]), 1d))));
} } }
return default(Val);
}
public static Val HeroLook_20_grow(Val self, Val dt_89, Val G_90) { Val s_91 = J.Get(G_90, N.state, ref S[93]);
double want_92 = heroStage_17(s_91);
if ((J.Eq(J.Get(s_91, N.stage, ref S[94]), default(Val)) || !J.T(J.Get(self, N.@checked, ref S[95])))) { _ = J.Set(self, N.@checked, ref S[96], true);
if ((J.Eq(J.Get(s_91, N.stage, ref S[97]), default(Val)) || (J.N(J.Get(s_91, N.stage, ref S[99])) > want_92))) { _ = J.Set(s_91, N.stage, ref S[100], want_92);
}
if (!J.Eq(J.Get(self, N.stage, ref S[101]), J.Get(s_91, N.stage, ref S[102]))) { _ = J.M(self, N.dress, ref S[103], J.Get(s_91, N.stage, ref S[104]));
}
}
if ((want_92 <= J.N(J.Get(s_91, N.stage, ref S[106])))) { if (!J.Eq(J.Get(self, N.stage, ref S[107]), J.Get(s_91, N.stage, ref S[108]))) { _ = J.M(self, N.dress, ref S[109], J.Get(s_91, N.stage, ref S[110]));
}
_ = J.Set(self, N.growT, ref S[111], 0d);
return default(Val);
}
Val quiet_93 = (J.T(out Val t8, (J.T(out Val t9, (Val)(((((!J.T(J.Get(G_90, N.cut, ref S[112])) && !J.T((J.NN(out Val t11, J.Get(G_90, N.waking, ref S[113])) ? J.CS(t11, G_90) : default(Val)))) && !J.T(J.Get(G_90, N.celeb, ref S[114]))) && !J.T(J.Get(G_90, N.mapView, ref S[115]))) && !J.T(J.M(J.Get(G_90, N.ui, ref S[116]), N.dialogueActive, ref S[117]))))) ? J.Get(J.Get(self, N.pl, ref S[118]), N.grounded, ref S[119]) : t9)) ? (Val)(!J.T(J.Get(J.Get(self, N.pl, ref S[120]), N.frozen, ref S[121]))) : t8);
_ = J.Set(self, N.growT, ref S[123], (J.T(quiet_93) ? J.Add(J.Get(self, N.growT, ref S[122]), dt_89) : (Val)(0d)));
if ((J.N(J.Get(self, N.growT, ref S[125])) < 2.5d)) { return default(Val);
}
_ = J.Set(self, N.growT, ref S[126], 0d);
_ = J.Set(s_91, N.stage, ref S[127], want_92);
_ = J.M(self, N.dress, ref S[128], want_92);
Val L_94 = J.At(M_cast.HERO_STAGES_43, want_92);
_ = M_audio.sfx_20((Val)("wisp"), 1d);
_ = M_audio.sfx_20((Val)("spark"), 1d);
_ = M_fx.burst_22(J.M(J.M(v1_13, N.copy, ref S[129], J.Get(J.Get(self, N.pl, ref S[130]), N.pos, ref S[131])), N.setY, ref S[132], (J.Yn(J.Get(J.Get(self, N.pl, ref S[133]), N.pos, ref S[134]), ref S[135]) + 1d)), J.O(L4, 60d, J.M(J.Get(self, N.col, ref S[136]), N.getHex, ref S[137]), 5d, 0.9d, 0.4d));
if (((Lib.Hypot(J.Xn(J.Get(J.Get(self, N.pl, ref S[144]), N.vel, ref S[145]), ref S[146]), J.Zn(J.Get(J.Get(self, N.pl, ref S[147]), N.vel, ref S[148]), ref S[149])) < 1d) && (J.Gn(J.Get(self, N.pl, ref S[152]), N.lockT, ref S[153]) <= 0d))) { _ = J.M(J.Get(self, N.pl, ref S[154]), N.oneShot, ref S[155], "Cheer", 1.4d);
}
_ = J.M(J.Get(G_90, N.ui, ref S[156]), N.banner, ref S[157], "your magic has grown", J.Get(L_94, N.name, ref S[158]), J.Get(L_94, N.text, ref S[159]));
if (J.NN(out Val t12, J.Get(G_90, N.save, ref S[160]))) { _ = J.CS(t12, G_90); }
return default(Val);
}
public static Val HeroLook_20_hold(Val self, Val dt_95) { Val pl_96 = J.Get(self, N.pl, ref S[161]);
Val n_97 = (J.T(out Val t13, J.Get(pl_96, N.curName, ref S[162])) ? t13 : (Val)(""));
double run_98 = (J.T(J.M(Lib.Regex("^(Running|Walking)", ""), N.test, ref S[163], n_97)) ? 1d : 0d);
double calm_99 = (((J.T(run_98) || J.Eq(n_97, (Val)("Idle"))) && J.T(J.Get(pl_96, N.grounded, ref S[164]))) ? 1d : 0d);
_ = J.Set(self, N.w, ref S[167], J.Add(J.Get(self, N.w, ref S[165]), (Val)(((calm_99 - J.N(J.Get(self, N.w, ref S[166]))) * Lib.Min(1d, (J.N(dt_95) * 11d))))));
_ = J.Set(self, N.run, ref S[170], J.Add(J.Get(self, N.run, ref S[168]), (Val)(((run_98 - J.N(J.Get(self, N.run, ref S[169]))) * Lib.Min(1d, (J.N(dt_95) * 9d))))));
Val S_100 = J.Get(self, N.staff, ref S[171]);
Val k_101 = J.Get(self, N.w, ref S[172]);
Val r_102 = J.Get(self, N.run, ref S[173]);
_ = J.M(J.Get(pl_96, N.model, ref S[174]), N.updateWorldMatrix, ref S[175], true, true);
if ((J.N(k_101) < 0.01d)) { _ = J.M(J.Get(S_100, N.quaternion, ref S[176]), N.copy, ref S[177], UNIT_15);
_ = J.M(J.Get(S_100, N.position, ref S[178]), N.set, ref S[179], 0d, 0d, 0d);
return default(Val);
}
_ = J.M(J.M(J.Get(self, N.slot, ref S[180]), N.getWorldQuaternion, ref S[181], q1_10), N.invert, ref S[182]);
_ = J.M(J.Get(pl_96, N.model, ref S[183]), N.getWorldQuaternion, ref S[184], q2_11);
_ = J.M(J.M(q1_10, N.multiply, ref S[185], q2_11), N.multiply, ref S[186], J.M(q2_11, N.setFromEuler, ref S[187], J.M(e1_12, N.set, ref S[188], (0.05d + (0.3d * J.N(r_102))), 0.2d, 0.1d, "YXZ")));
_ = J.M(J.Get(S_100, N.quaternion, ref S[189]), N.slerpQuaternions, ref S[190], UNIT_15, q1_10, k_101);
double h_103 = J.Yn(J.M(J.Get(pl_96, N.model, ref S[191]), N.worldToLocal, ref S[192], J.M(J.Get(self, N.slot, ref S[193]), N.getWorldPosition, ref S[194], v1_13)), ref S[195]);
_ = J.M(J.M(J.Get(S_100, N.position, ref S[196]), N.set, ref S[197], 0d, (J.N(k_101) * (((0.87d - h_103) * (1d - J.N(r_102))) + (0.12d * J.N(r_102)))), 0d), N.applyQuaternion, ref S[198], J.Get(S_100, N.quaternion, ref S[199]));
_ = J.M(S_100, N.updateMatrixWorld, ref S[200], true);
return default(Val);
}
public static Val HeroLook_20_update(Val self, Val dt_104, Val G_105) { Val pl_106 = J.Get(self, N.pl, ref S[201]);
Val F_107 = J.Get(self, N.flame, ref S[202]);
if ((J.T((J.NN(out Val t14, G_105) ? J.Get(t14, N.scene, ref S[203]) : default(Val))) && !J.T(J.Get(self, N.added, ref S[204])))) { _ = J.M(J.Get(G_105, N.scene, ref S[205]), N.add, ref S[206], J.Get(F_107, N.g, ref S[207]));
_ = J.Set(self, N.added, ref S[208], true);
}
if ((J.T(J.Get(G_105, N.state, ref S[209])) && J.T(J.Get(G_105, N.ui, ref S[210])))) { _ = J.M(self, N.grow, ref S[211], dt_104, G_105);
}
_ = J.Set(J.Tmp(out Val t15, J.Get(self, N.man, ref S[212])), N.joy, ref S[217], (J.Gn(t15, N.joy, ref S[213]) + (((J.Eq(J.Get(pl_106, N.curName, ref S[214]), (Val)("Cheer")) ? 1d : 0d) - J.Gn(J.Get(self, N.man, ref S[215]), N.joy, ref S[216])) * Lib.Min(1d, (J.N(dt_104) * 8d)))));
_ = J.M(J.Get(self, N.man, ref S[218]), N.update, ref S[219], dt_104, (J.T((J.NN(out Val t16, J.Get(G_105, N.ray, ref S[220])) ? J.Get(t16, N.riding, ref S[221]) : default(Val))) ? 8d : Lib.Hypot(J.Xn(J.Get(pl_106, N.vel, ref S[222]), ref S[223]), J.Zn(J.Get(pl_106, N.vel, ref S[224]), ref S[225]))), (J.T(J.Get(pl_106, N.grounded, ref S[226])) ? 0d : J.Yn(J.Get(pl_106, N.vel, ref S[227]), ref S[228])));
_ = J.M(self, N.hold, ref S[229], dt_104);
Val k_108 = (J.NN(out Val t17, J.Get(G_105, N.state, ref S[230])) ? J.Get(t17, N.slot1, ref S[231]) : default(Val));
Val w_109 = (J.T(out Val t18, k_108) ? (J.NN(out Val t19, J.Get(G_105, N.wisps, ref S[232])) ? J.GetK(t19, k_108) : default(Val)) : t18);
double pulse_110 = (J.T(w_109) ? J.Gn(w_109, N.pulse, ref S[233]) : 0d);
Val L_111 = J.GetK(M_cast.HERO_STAGES_43, J.Get(self, N.stage, ref S[234]));
_ = J.M(J.Get(self, N.want, ref S[235]), N.set, ref S[236], (J.T(w_109) ? J.Get(w_109, N.color, ref S[237]) : (Val)(16756832d)));
_ = J.M(J.Get(self, N.col, ref S[238]), N.lerp, ref S[239], J.Get(self, N.want, ref S[240]), Lib.Min(1d, (J.N(dt_104) * 6d)));
_ = J.Set(self, N.size, ref S[244], J.Add(J.Get(self, N.size, ref S[241]), (Val)(((J.N(J.Get(L_111, N.flame, ref S[242])) - J.N(J.Get(self, N.size, ref S[243]))) * Lib.Min(1d, (J.N(dt_104) * 2d))))));
_ = J.Set(J.Get(F_107, N.g, ref S[250]), N.visible, ref S[251], (J.T(out Val t21, J.Get(J.Get(pl_106, N.root, ref S[246]), N.visible, ref S[247])) ? J.Get(J.Get(pl_106, N.model, ref S[248]), N.visible, ref S[249]) : t21));
_ = J.M(J.Get(self, N.staff, ref S[252]), N.localToWorld, ref S[253], J.M(J.Get(J.Get(F_107, N.g, ref S[254]), N.position, ref S[255]), N.copy, ref S[256], J.Get(J.Get(J.Get(self, N.staff, ref S[257]), N.userData, ref S[258]), N.top, ref S[259])));
_ = J.M(J.Get(J.Get(F_107, N.lean, ref S[260]), N.value, ref S[261]), N.lerp, ref S[262], J.M(v2_14, N.set, ref S[263], ((-J.Xn(J.Get(pl_106, N.vel, ref S[264]), ref S[265])) * 0.006d), ((-J.Zn(J.Get(pl_106, N.vel, ref S[266]), ref S[267])) * 0.006d), 0d), Lib.Min(1d, (J.N(dt_104) * 6d)));
_ = J.M(F_107, N.update, ref S[268], J.Get(G_105, N.time, ref S[269]), J.Get(self, N.size, ref S[270]), pulse_110);
_ = J.M(J.Get(self, N.man, ref S[271]), N.setGlow, ref S[272], J.M(J.M(J.Get(self, N.lit, ref S[273]), N.copy, ref S[274], J.Get(self, N.col, ref S[275])), N.addScalar, ref S[276], 0.15d));
return default(Val);
}
public static double heroStage_17(Val s_21) { if ((J.T(J.Get(s_21, N.sunEnd, ref S[277])) || J.T((J.NN(out Val t22, J.Get(s_21, N.sun, ref S[278])) ? J.Get(t22, N.given, ref S[279]) : default(Val))))) { return 5d;
}
if (J.T(J.Get(s_21, N.solar, ref S[280]))) { return 4d;
}
if (J.T(J.Get(s_21, N.heart3, ref S[281]))) { return 3d;
}
double n_22 = ((((J.T(J.Get(s_21, N.heart, ref S[282])) ? 1d : 0d) + (J.T(J.Get(s_21, N.heart2, ref S[283])) ? 1d : 0d)) + (J.T(J.Get(s_21, N.heart4, ref S[284])) ? 1d : 0d)) + (J.T(J.Get(s_21, N.heart5, ref S[285])) ? 1d : 0d));
return ((n_22 > 1d) ? 2d : n_22);
}
public static Val makeStaff_18(Val p10_0) { Val color_23 = J.Def(p10_0) ? p10_0 : (Val)(10512956d);
Val g_24 = default(Val);
Val wood_25 = default(Val);
Val gold_26 = default(Val);
g_24 = (Val)new Three.Group();
wood_25 = M_shaders.shiny_9(J.O(L5, color_23, 0.85d));
gold_26 = M_shaders.shiny_9(J.O(L6, 14263361d, 0.55d, 0.4d, M_cast.goldEnv_25(), 0.9d));
Val tube_27(Val pts_29, Val r_30, double n_31) { Val c_32 = (Val)new Three.CatmullRomCurve3(J.M(pts_29, N.map, ref S[286], J.F1((_12, p_38) => (Val)new Three.Vector3(J.A0().AddAll(p_38)))));
Val G_33 = (Val)new Three.TubeGeometry(c_32, n_31, 1d, 9d);
Val p_34 = J.Get(J.Get(G_33, N.attributes, ref S[287]), N.position, ref S[288]);
Val q_35 = (Val)new Three.Vector3();
Val o_36 = (Val)new Three.Vector3();
{ double i_39 = 0d;
for (; (i_39 <= n_31); i_39++) { { _ = J.M(c_32, N.getPointAt, ref S[289], (i_39 / n_31), o_36);
Val k_40 = J.C(r_30, (i_39 / n_31));
{ double j_41 = 0d;
for (; (j_41 <= 9d); j_41++) { { double m_42 = ((i_39 * 10d) + j_41);
_ = J.M(J.M(J.M(J.M(q_35, N.fromBufferAttribute, ref S[290], p_34, m_42), N.sub, ref S[291], o_36), N.multiplyScalar, ref S[292], (J.N(k_40) * (1d + (0.07d * Lib.Sin((((j_41 % 9d) * 1.4d) + (i_39 * 0.9d))))))), N.add, ref S[293], o_36);
_ = J.M(p_34, N.setXYZ, ref S[294], m_42, J.X(q_35, ref S[295]), J.Y(q_35, ref S[296]), J.Z(q_35, ref S[297]));
} } }
} } }
_ = J.M(G_33, N.computeVertexNormals, ref S[298]);
Val x_37 = (Val)new Three.Mesh(G_33, wood_25);
_ = J.Set(x_37, N.castShadow, ref S[299], true);
_ = J.Set(x_37, N.frustumCulled, ref S[300], false);
_ = J.M(g_24, N.add, ref S[301], x_37);
return default(Val);
}
_ = tube_27(J.A(J.A(0d, (-0.86d), 0d), J.A(0.012d, (-0.4d), 0.01d), J.A(0d, 0d, 0d), J.A((-0.014d), 0.4d, 0d), J.A(0d, 0.72d, 0d)), J.F1((_13, t_43) => (Val)(((0.036d + (0.014d * J.N(t_43))) + (0.006d * Lib.Sin((J.N(t_43) * 24d)))))), 26d);
_ = tube_27(J.A(J.A(0d, 0.66d, 0d), J.A(0.05d, 0.82d, 0d), J.A(0.19d, 0.93d, 0d), J.A(0.24d, 1.11d, 0d), J.A(0.13d, 1.29d, 0d), J.A((-0.06d), 1.31d, 0d), J.A((-0.17d), 1.19d, 0d), J.A((-0.13d), 1.08d, 0d)), J.F1((_14, t_44) => (Val)((0.052d - (0.03d * J.N(t_44))))), 26d);
_ = tube_27(J.A(J.A(0d, 0.68d, 0d), J.A((-0.06d), 0.78d, 0.02d), J.A((-0.14d), 0.85d, 0.03d), J.A((-0.17d), 0.95d, 0.03d)), J.F1((_15, t_45) => (Val)((0.036d * (1d - (J.N(t_45) * 0.85d))))), 10d);
_ = J.Set(J.Get(g_24, N.userData, ref S[313]), N.bands, ref S[314], J.M(J.A(J.A(0.6d, 0.056d), J.A(0.66d, 0.062d), J.A((-0.8d), 0.045d)), N.map, ref S[303], J.F1((_16, p16_0) => { Val y_46 = J.At(p16_0, 0d);
Val r_47 = J.At(p16_0, 1d);
Val t_48 = (Val)new Three.Mesh((Val)new Three.TorusGeometry(r_47, 0.016d, 8d, 20d), gold_26);
_ = J.Set(J.Get(t_48, N.rotation, ref S[305]), N.x, ref S[306], (Math.PI / 2d));
_ = J.Set(J.Get(t_48, N.position, ref S[308]), N.y, ref S[309], y_46);
_ = J.Set(t_48, N.castShadow, ref S[310], true);
_ = J.Set(t_48, N.frustumCulled, ref S[311], false);
_ = J.M(g_24, N.add, ref S[312], t_48);
return t_48;
})));
Val add_28(Val geo_49, double tier_50, Val only_51, Val fix_52) { Val m_53 = (Val)new Three.Mesh(geo_49, gold_26);
if (J.NN(out Val t26, fix_52)) { _ = J.C(t26, m_53); }
_ = J.Set(m_53, N.castShadow, ref S[315], true);
_ = J.Set(m_53, N.frustumCulled, ref S[316], false);
_ = J.Set(J.Get(m_53, N.userData, ref S[318]), N.tier, ref S[319], J.A(tier_50, (J.T(only_51) ? tier_50 : 9d)));
_ = J.M(g_24, N.add, ref S[320], m_53);
_ = J.M(J.Get(J.Get(g_24, N.userData, ref S[321]), N.bands, ref S[322]), N.push, ref S[323], m_53);
return default(Val);
}
_ = J.M(J.Get(J.Get(g_24, N.userData, ref S[324]), N.bands, ref S[325]), N.forEach, ref S[326], J.F1((_18, b_54) => { _ = J.Set(J.Get(b_54, N.userData, ref S[328]), N.tier, ref S[329], J.A(2d, 9d));
return default(Val);
}));
{ Val pts_55 = J.A();
{ double i_56 = 0d;
for (; (i_56 <= 60d); i_56++) { { double t_57 = (i_56 / 60d);
double a_58 = (t_57 * 22d);
_ = J.M(pts_55, N.push, ref S[330], (Val)new Three.Vector3((Lib.Cos(a_58) * (0.052d + (t_57 * 0.012d))), (0.12d + (t_57 * 0.44d)), (Lib.Sin(a_58) * (0.052d + (t_57 * 0.012d)))));
} } }
_ = add_28((Val)new Three.TubeGeometry((Val)new Three.CatmullRomCurve3(pts_55), 110d, 0.011d, 6d), 3d, default(Val), default(Val));
}
{ Val sh_59 = (Val)new Three.Shape();
{ double i_61 = 0d;
for (; (i_61 <= 10d); i_61++) { { double a_62 = ((i_61 / 10d) * 6.2832d);
double r_63 = (J.T((i_61 % 2d)) ? 0.048d : 0.115d);
_ = J.CS(J.GetK(J.Tmp(out Val t29, sh_59), (J.T(i_61) ? "lineTo" : "moveTo")), t29, (Lib.Sin(a_62) * r_63), (Lib.Cos(a_62) * r_63));
} } }
Val st_60 = (Val)new Three.ExtrudeGeometry(sh_59, J.O(L7, 0.025d, true, 0.012d, 0.014d, 2d));
_ = add_28(st_60, 4d, (Val)(true), J.F1((_19, m_64) => J.M(J.Get(m_64, N.position, ref S[331]), N.set, ref S[332], 0.05d, 1.43d, (-0.012d))));
}
_ = add_28((Val)new Three.TorusGeometry(0.3d, 0.018d, 8d, 48d), 5d, (Val)(true), J.F1((_20, m_65) => J.M(J.Get(m_65, N.position, ref S[333]), N.set, ref S[334], 0.02d, 1.08d, 0d)));
{ double i_66_o = 0d;
for (; (i_66_o < 12d); i_66_o++) { double i_66 = i_66_o;
{ double a_67 = default(double);
a_67 = ((i_66 / 12d) * 6.2832d);
if ((Math.Abs((a_67 - 4.712d)) < 0.3d)) { continue;
}
_ = add_28((Val)new Three.ConeGeometry((J.T((i_66 % 2d)) ? 0.026d : 0.036d), (J.T((i_66 % 2d)) ? 0.1d : 0.17d), 6d), 5d, (Val)(true), J.F1((_21, m_68) => { double r_69 = (J.T((i_66 % 2d)) ? 0.36d : 0.395d);
_ = J.M(J.Get(m_68, N.position, ref S[335]), N.set, ref S[336], (0.02d + (Lib.Cos(a_67) * r_69)), (1.08d + (Lib.Sin(a_67) * r_69)), 0d);
_ = J.Set(J.Get(m_68, N.rotation, ref S[338]), N.z, ref S[339], (a_67 - (Math.PI / 2d)));
return default(Val);
}));
} } }
_ = J.Set(J.Get(g_24, N.userData, ref S[341]), N.top, ref S[342], (Val)new Three.Vector3(0.02d, 1.06d, 0d));
return g_24;
}
}
}
