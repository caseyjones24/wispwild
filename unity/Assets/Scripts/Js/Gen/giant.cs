// Written by unity/tools/translate from src/giant.js. Do not edit: change the browser game and run the tool again.
#pragma warning disable
using System;
using Unity.IL2CPP.CompilerServices;

namespace Wisp.Js {
[Il2CppSetOption(Option.NullChecks, false), Il2CppSetOption(Option.ArrayBoundsChecks, false)]
public static class M_giant {
static readonly Site[] S = new Site[2214];
static readonly Lit L0 = new Lit(N.x, N.y, N.z);
static readonly Lit L1 = new Lit(N.slam, N.stuck, N.sweep, N.ice, N.grab, N.fist, N.learned, N.got);
static readonly Lit L2 = new Lit(N.a, N.b, N.w, N.full);
static readonly Lit L3 = new Lit(N.x, N.z, N.r, N.top, N.bottom, N.solid);
static readonly Lit L4 = new Lit(N.color, N.emissive, N.rim);
static readonly Lit L5 = new Lit(N.color, N.emissive, N.emissiveIntensity, N.roughness, N.transparent, N.opacity, N.flatShading);
static readonly Lit L6 = new Lit(N.m, N.vel, N.t);
static readonly Lit L7 = new Lit(N.color, N.transparent, N.opacity, N.depthWrite, N.polygonOffset, N.polygonOffsetFactor, N.polygonOffsetUnits);
static readonly Lit L8 = new Lit(N.color);
static readonly Lit L9 = new Lit(N.color, N.fog);
static readonly Lit L10 = new Lit(N.o, N.q, N.on);
static readonly Lit L11 = new Lit(N.color, N.side, N.polygonOffset, N.polygonOffsetFactor, N.polygonOffsetUnits);
static readonly Lit L12 = new Lit(N.p, N.pit, N.mat, N.seat, N.beam, N.heat, N.on);
static readonly Lit L13 = new Lit(N.n, N.color, N.speed, N.life, N.size);
static readonly Lit L14 = new Lit(N.n, N.color, N.speed, N.life, N.size, N.up);
static readonly Lit L15 = new Lit(N.n, N.color, N.speed, N.life, N.size, N.flat);
static readonly Lit L16 = new Lit(N.m, N.r, N.hit);
static readonly Lit L17 = new Lit(N.m, N.s, N.hit);
static readonly Lit L18 = new Lit(N.color, N.life, N.size, N.gravity);
static readonly Lit L19 = new Lit(N.i, N.p, N.v, N.t, N.n);
static readonly Lit L20 = new Lit(N.color, N.life, N.size);
static readonly Lit L21 = new Lit(N.i);
static readonly Lit L22 = new Lit(N.html, N.act);
static readonly Lit L23 = new Lit(N.visible);
static readonly Lit L24 = new Lit(N.t, N.at, N.lv);
static readonly Lit L25 = new Lit(N.a, N.b, N.c);
static readonly Lit L26 = new Lit(N.h, N.f, N.th, N.s);
static readonly Lit L27 = new Lit(N.a, N.b);
public static Val v_19;
public static Val w_20;
public static Val up_21;
public static double TAU_22;
public static Val SHOULDER_26;
public static Val HOLES_27;
public static double PIECES_28;
public static double NEED_29;
public static double STUCK_T_30;
public static double ICE_T_31;
public static double FIST_T_32;
public static double HOT_R_33;
public static double HOT_TOP_34;
public static double PALM_35;
public static Val SAY_36;
public static readonly Cls Arm_39 = new Cls("Arm");
public static readonly Cls Giant_40 = new Cls("Giant");
internal static bool begun;
// As before the first start: nothing of the last one is held on to.
public static void Again() { begun = false; v_19 = default(Val); w_20 = default(Val); up_21 = default(Val); TAU_22 = default(double); SHOULDER_26 = default(Val); HOLES_27 = default(Val); PIECES_28 = default(double); NEED_29 = default(double); STUCK_T_30 = default(double); ICE_T_31 = default(double); FIST_T_32 = default(double); HOT_R_33 = default(double); HOT_TOP_34 = default(double); PALM_35 = default(double); SAY_36 = default(Val); }
public static void Init() { if (begun) return; begun = true;
M_world.Init();
M_fx.Init();
M_audio.Init();
M_input.Init();
M_entities.Init();
M_shaders.Init();
M_beasts.Init();
M_road.Init();
M_land.Init();
Main();
}
static Val Main() { Val self = default(Val);
v_19 = (Val)new Three.Vector3();
w_20 = (Val)new Three.Vector3();
up_21 = (Val)new Three.Vector3(0d, 1d, 0d);
TAU_22 = (Math.PI * 2d);
SHOULDER_26 = J.O(L0, 24d, 35d, (-62d));
HOLES_27 = J.A(J.A((-17d), 10d), J.A(17d, 10d), J.A(0d, (-14d)));
PIECES_28 = 13d;
NEED_29 = 3d;
STUCK_T_30 = 15d;
ICE_T_31 = 11d;
FIST_T_32 = 11d;
HOT_R_33 = 9.5d;
HOT_TOP_34 = 58d;
PALM_35 = 1.9d;
SAY_36 = J.O(L1, "Her hand's coming down! Put a rock under it!", "It's stuck! Quick, run up her arm!", "She's going to wipe us off like crumbs! Water, then wind!", "She's frozen solid! Smash it!", "She wants to grab something. Throw her some fire!", "She's got hold of it! Look at the hot air coming out!", "She's not falling for that again!", "We've got one! Slam it into a hole!");
Arm_39.Setup(default(Val));
Arm_39.ctor = (Fn)J.F2(Arm_39_ctor).o;
Arm_39.Getter(N.held, J.F0(Arm_39_get_held));
Arm_39.Getter(N.free, J.F0(Arm_39_get_free));
Arm_39.Method(N.set, J.F1(Arm_39_set));
Arm_39.Method(N.to, J.F4(Arm_39_to));
Arm_39.Method(N.dress, J.F2(Arm_39_dress));
Arm_39.Method(N.on, J.F1(Arm_39_on));
Arm_39.Method(N.release, J.F1(Arm_39_release));
Arm_39.Method(N.pose, J.F1(Arm_39_pose));
Giant_40.Setup(default(Val));
Giant_40.ctor = (Fn)J.F1(Giant_40_ctor).o;
Giant_40.Method(N.floor, J.F2(Giant_40_floor));
Giant_40.Method(N.shadow, J.F0(Giant_40_shadow));
Giant_40.Method(N.body, J.F0(Giant_40_body));
Giant_40.Method(N.shell, J.F0(Giant_40_shell));
Giant_40.Getter(N.n, J.F0(Giant_40_get_n));
Giant_40.Getter(N.all, J.F0(Giant_40_get_all));
Giant_40.Getter(N.here, J.F0(Giant_40_get_here));
Giant_40.Getter(N.calm, J.F0(Giant_40_get_calm));
Giant_40.Method(N.say, J.F3(Giant_40_say));
Giant_40.Method(N.start, J.F0(Giant_40_start));
Giant_40.Method(N.lost, J.F1(Giant_40_lost));
Giant_40.Method(N.pick, J.F0(Giant_40_pick));
Giant_40.Method(N.strike, J.F0(Giant_40_strike));
Giant_40.Method(N.arm, J.F2(Giant_40_arm));
Giant_40.Method(N.hit, J.F2(Giant_40_hit));
Giant_40.Method(N.jam, J.F2(Giant_40_jam));
Giant_40.Method(N.crash, J.F2(Giant_40_crash));
Giant_40.Method(N.lumps, J.F2(Giant_40_lumps));
Giant_40.Method(N.skim, J.F2(Giant_40_skim));
Giant_40.Method(N.freeze, J.F1(Giant_40_freeze));
Giant_40.Method(N.shatter, J.F1(Giant_40_shatter));
Giant_40.Method(N.shed, J.F0(Giant_40_shed));
Giant_40.Method(N.near, J.F1(Giant_40_near));
Giant_40.Method(N.hot, J.F3(Giant_40_hot));
Giant_40.Method(N.fill, J.F1(Giant_40_fill));
Giant_40.Method(N.tear, J.F1(Giant_40_tear));
Giant_40.Method(N.take, J.F1(Giant_40_take));
Giant_40.Method(N.slot, J.F1(Giant_40_slot));
Giant_40.Method(N.home, J.F1(Giant_40_home));
Giant_40.Method(N.fireAt, J.F1(Giant_40_fireAt));
Giant_40.Method(N.waterAt, J.F2(Giant_40_waterAt));
Giant_40.Method(N.gust, J.F2(Giant_40_gust));
Giant_40.Method(N.pound, J.F2(Giant_40_pound));
Giant_40.Method(N.solidHit, J.F1(Giant_40_solidHit));
Giant_40.Method(N.targets, J.F3(Giant_40_targets));
Giant_40.Method(N.terraHere, J.F1(Giant_40_terraHere));
Giant_40.Method(N.interact, J.F1(Giant_40_interact));
Giant_40.Method(N.lights, J.F0(Giant_40_lights));
Giant_40.Method(N.next, J.F0(Giant_40_next));
Giant_40.Method(N.restore, J.F0(Giant_40_restore));
Giant_40.Method(N.update, J.F1(Giant_40_update));
return default(Val);
}
public static Val Arm_39_ctor(Val self, Val B_73, Val s_74) { _ = J.Set(self, N.B, ref S[0], B_73);
_ = J.Set(self, N.s, ref S[1], s_74);
_ = J.Set(self, N.mode, ref S[2], "idle");
_ = J.Set(self, N.t, ref S[3], 0d);
_ = J.Set(self, N.pos, ref S[4], (Val)new Three.Vector3());
_ = J.Set(self, N.yaw, ref S[5], 0d);
_ = J.Set(self, N.curl, ref S[6], 0.25d);
_ = J.Set(self, N.k, ref S[7], 0d);
_ = J.Set(self, N.roll, ref S[8], 0d);
_ = J.Set(self, N.wet, ref S[9], 0d);
_ = J.Set(self, N.cracks, ref S[10], 0d);
_ = J.Set(self, N.shake, ref S[11], 0d);
_ = J.Set(self, N.spot, ref S[12], (Val)new Three.Vector3());
Val C_75 = J.Get(B_73, N.c, ref S[13]);
Val g_76 = J.Set(self, N.g, ref S[14], (Val)new Three.Group());
_ = J.Set(self, N.S, ref S[21], (Val)new Three.Vector3((J.Xn(C_75, ref S[15]) + (J.N(s_74) * J.Xn(SHOULDER_26, ref S[16]))), (J.Yn(C_75, ref S[17]) + J.Yn(SHOULDER_26, ref S[18])), (J.Zn(C_75, ref S[19]) + J.Zn(SHOULDER_26, ref S[20]))));
_ = J.Set(self, N.E, ref S[22], (Val)new Three.Vector3());
_ = J.Set(self, N.W, ref S[23], (Val)new Three.Vector3());
_ = J.Set(self, N.meshes, ref S[24], J.A());
Val add_77 = J.F3((_2, geo_80, par_81, p2_2) => { Val mat_82 = J.Def(p2_2) ? p2_2 : J.Get(B_73, N.skin, ref S[25]);
Val m_83 = (Val)new Three.Mesh(geo_80, mat_82);
_ = J.Set(m_83, N.castShadow, ref S[26], true);
_ = J.Set(J.Get(m_83, N.userData, ref S[28]), N.crisp, ref S[29], true);
_ = J.Set(m_83, N.frustumCulled, ref S[30], false);
_ = J.M(par_81, N.add, ref S[31], m_83);
_ = J.M(J.Get(self, N.meshes, ref S[32]), N.push, ref S[33], m_83);
return m_83;
});
{ Val H_84 = J.Set(self, N.H, ref S[35], handShape_37(add_77, g_76, J.Get(B_73, N.skin, ref S[34]), s_74));
_ = J.Set(self, N.h, ref S[37], J.Get(H_84, N.h, ref S[36]));
_ = J.Set(self, N.f, ref S[39], J.Get(H_84, N.f, ref S[38]));
_ = J.Set(self, N.th, ref S[41], J.Get(H_84, N.th, ref S[40]));
}
Val sleeve_78(double r0_85, double r1_86, Val seed_87) { Val o_88 = M_beasts.lathe_11(J.A(J.A(r0_85, 0d), J.A((r0_85 * 1.04d), 0.12d), J.A((((r0_85 * 2d) + r1_86) / 3d), 0.3d), J.A((((r0_85 + r1_86) / 2d) * 1.05d), 0.5d), J.A(((r0_85 + (r1_86 * 2d)) / 3d), 0.72d), J.A(r1_86, 1d)), J.F3((_4, q_89, a_90, k_91) => { double n_92 = ((1d + (Lib.Sin(J.N(J.Add((Val)(((J.N(a_90) * 5d) + (J.N(k_91) * 5d))), seed_87))) * 0.05d)) + (Lib.Sin((((J.N(a_90) * 9d) - (J.N(k_91) * 9d)) + (J.N(seed_87) * 2d))) * 0.03d));
_ = J.Set(q_89, N.x, ref S[43], (J.Xn(q_89, ref S[42]) * (n_92 * 1.16d)));
_ = J.Set(q_89, N.z, ref S[45], (J.Zn(q_89, ref S[44]) * (n_92 * 0.94d)));
return default(Val);
}), 32d);
return o_88;
}
_ = J.Set(self, N.fore, ref S[47], J.C(add_77, sleeve_78(4.4d, 4.3d, s_74), g_76, J.Get(B_73, N.coat, ref S[46])));
_ = J.Set(self, N.upper, ref S[49], J.C(add_77, sleeve_78(4.3d, 6.4d, (Val)(((J.N(s_74) * 2d) + 1d))), g_76, J.Get(B_73, N.coat, ref S[48])));
_ = J.Set(self, N.wrist, ref S[50], J.C(add_77, M_beasts.tube_10(J.A(J.A(0d, (-1d), 0d), J.A(0d, 2.5d, 0d), J.A(0d, 5d, 0d)), J.A(2.9d, 2.3d, 2.6d), 16d, 20d, default(Val)), g_76));
_ = J.Set(self, N.knob, ref S[52], J.C(add_77, M_beasts.egg_8(4.7d, 4.5d, 4.7d, Val.Null, 24d, default(Val)), g_76, J.Get(B_73, N.coat, ref S[51])));
Val pad_79 = J.C(add_77, M_beasts.egg_8(8d, 6.2d, 8d, Val.Null, 28d, default(Val)), g_76, J.Get(B_73, N.coat, ref S[53]));
_ = J.Set(J.Tmp(out Val t2, J.M(J.Get(pad_79, N.position, ref S[54]), N.copy, ref S[55], J.Get(self, N.S, ref S[56]))), N.y, ref S[58], (J.Yn(t2, ref S[57]) - 1d));
_ = J.Set(self, N.keepOn, ref S[59], pad_79);
_ = J.Set(self, N.fire, ref S[60], M_fx.glowSprite_24((Val)(16751162d), 0.01d, 1d));
_ = J.M(g_76, N.add, ref S[61], J.Get(self, N.fire, ref S[62]));
_ = J.Set(self, N.col, ref S[63], M_fx.lightBeam_29((Val)(16751168d), HOT_TOP_34, HOT_R_33));
_ = J.Set(J.Get(self, N.col, ref S[65]), N.visible, ref S[66], false);
_ = J.M(g_76, N.add, ref S[67], J.Get(self, N.col, ref S[68]));
_ = J.Set(self, N.shade, ref S[70], J.M(B_73, N.shadow, ref S[69]));
_ = J.M(g_76, N.add, ref S[71], J.Get(self, N.shade, ref S[72]));
_ = J.Set(J.Get(g_76, N.userData, ref S[74]), N.level, ref S[75], "shell");
_ = J.M(J.Get(J.Get(B_73, N.G, ref S[76]), N.scene, ref S[77]), N.add, ref S[78], g_76);
_ = J.Set(self, N.ramps, ref S[81], J.M(J.A(5d, 4.8d, 3.8d, 4.8d), N.map, ref S[79], J.F1((_5, r_93) => { Val q_94 = J.O(L2, (Val)new Three.Vector3(), (Val)new Three.Vector3(1d, 0d, 0d), (-1d), r_93);
_ = J.M(M_world.ramps_156, N.push, ref S[80], q_94);
return q_94;
})));
_ = J.Set(self, N.pf, ref S[90], J.O(L3, J.X(J.Get(self, N.S, ref S[82]), ref S[83]), J.Z(J.Get(self, N.S, ref S[84]), ref S[85]), 6d, (J.Yn(J.Get(self, N.S, ref S[86]), ref S[87]) + 5.1d), (J.Yn(J.Get(self, N.S, ref S[88]), ref S[89]) + 4.7d), true));
_ = J.M(J.Get(J.Get(B_73, N.G, ref S[91]), N.platforms, ref S[92]), N.push, ref S[93], J.Get(self, N.pf, ref S[94]));
_ = J.Set(self, N.home, ref S[98], (Val)new Three.Vector3((J.Xn(C_75, ref S[95]) + (J.N(s_74) * 25d)), (J.Yn(C_75, ref S[96]) + 17d), (J.Zn(C_75, ref S[97]) - 34d)));
_ = J.M(J.Get(self, N.pos, ref S[99]), N.copy, ref S[100], J.Get(self, N.home, ref S[101]));
_ = J.Set(self, N.lump, ref S[102], J.A());
return default(Val);
}
public static Val Arm_39_get_held(Val self) { return (Val)((((J.Eq(J.Get(self, N.mode, ref S[103]), (Val)("stuck")) || J.Eq(J.Get(self, N.mode, ref S[104]), (Val)("ice"))) || J.Eq(J.Get(self, N.mode, ref S[105]), (Val)("fist"))) || J.Eq(J.Get(self, N.mode, ref S[106]), (Val)("grip"))));
}
public static Val Arm_39_get_free(Val self) { return (Val)((J.Eq(J.Get(self, N.mode, ref S[107]), (Val)("idle")) && (J.N(J.Get(self, N.t, ref S[109])) > 0.6d)));
}
public static Val Arm_39_set(Val self, Val m_95) { _ = J.Set(self, N.mode, ref S[110], m_95);
_ = J.Set(self, N.t, ref S[111], 0d);
return default(Val);
}
public static Val Arm_39_to(Val self, Val x_96, Val y_97, Val z_98, Val k_99) { _ = J.Set(J.Tmp(out Val t7, J.Get(self, N.pos, ref S[112])), N.x, ref S[116], (J.Xn(t7, ref S[113]) + ((J.N(x_96) - J.Xn(J.Get(self, N.pos, ref S[114]), ref S[115])) * J.N(k_99))));
_ = J.Set(J.Tmp(out Val t8, J.Get(self, N.pos, ref S[117])), N.y, ref S[121], (J.Yn(t8, ref S[118]) + ((J.N(y_97) - J.Yn(J.Get(self, N.pos, ref S[119]), ref S[120])) * J.N(k_99))));
_ = J.Set(J.Tmp(out Val t9, J.Get(self, N.pos, ref S[122])), N.z, ref S[126], (J.Zn(t9, ref S[123]) + ((J.N(z_98) - J.Zn(J.Get(self, N.pos, ref S[124]), ref S[125])) * J.N(k_99))));
return default(Val);
}
public static Val Arm_39_dress(Val self, Val mat_100, Val coat_101) { { Arr t10 = J.It(J.Get(self, N.meshes, ref S[127])); for (int it10 = 0; it10 < t10.n; it10++) { Val m_102 = t10.a[it10];
{ _ = J.Set(m_102, N.material, ref S[132], ((((J.Eq(m_102, J.Get(self, N.fore, ref S[128])) || J.Eq(m_102, J.Get(self, N.upper, ref S[129]))) || J.Eq(m_102, J.Get(self, N.knob, ref S[130]))) || J.Eq(m_102, J.Get(self, N.keepOn, ref S[131]))) ? coat_101 : mat_100));
} } }
return default(Val);
}
public static Val Arm_39_on(Val self, Val p_103) { return J.M(J.Get(self, N.ramps, ref S[133]), N.some, ref S[134], J.F1((_12, r_104) => { double dx_105 = (J.Xn(J.Get(r_104, N.b, ref S[135]), ref S[136]) - J.Xn(J.Get(r_104, N.a, ref S[137]), ref S[138]));
double dz_106 = (J.Zn(J.Get(r_104, N.b, ref S[139]), ref S[140]) - J.Zn(J.Get(r_104, N.a, ref S[141]), ref S[142]));
double t_107 = ((((J.Xn(p_103, ref S[143]) - J.Xn(J.Get(r_104, N.a, ref S[144]), ref S[145])) * dx_105) + ((J.Zn(p_103, ref S[146]) - J.Zn(J.Get(r_104, N.a, ref S[147]), ref S[148])) * dz_106)) / ((dx_105 * dx_105) + (dz_106 * dz_106)));
if (((t_107 < (-0.02d)) || (t_107 > 1.02d))) { return (Val)(false);
}
return (Val)((((Lib.Hypot(((J.Xn(p_103, ref S[156]) - J.Xn(J.Get(r_104, N.a, ref S[157]), ref S[158])) - (dx_105 * t_107)), ((J.Zn(p_103, ref S[159]) - J.Zn(J.Get(r_104, N.a, ref S[160]), ref S[161])) - (dz_106 * t_107))) < J.N(J.Get(r_104, N.full, ref S[162]))) && (Math.Abs(((J.Yn(p_103, ref S[170]) - J.Yn(J.Get(r_104, N.a, ref S[171]), ref S[172])) - ((J.Yn(J.Get(r_104, N.b, ref S[173]), ref S[174]) - J.Yn(J.Get(r_104, N.a, ref S[175]), ref S[176])) * t_107))) < 2.5d)) && (J.Yn(p_103, ref S[181]) > (J.Yn(J.Get(J.Get(self, N.B, ref S[182]), N.c, ref S[183]), ref S[184]) + 1.5d))));
}));
}
public static Val Arm_39_release(Val self, Val now_108) { Val B_109 = J.Get(self, N.B, ref S[185]);
Val pl_110 = J.Get(J.Get(B_109, N.G, ref S[186]), N.player, ref S[187]);
if (J.Eq(J.Get(self, N.mode, ref S[188]), (Val)("ice"))) { _ = J.M(self, N.dress, ref S[189], J.Get(B_109, N.skin, ref S[190]), J.Get(B_109, N.coat, ref S[191]));
}
if ((!J.T(now_108) && J.T(J.M(self, N.on, ref S[192], J.Get(pl_110, N.pos, ref S[193]))))) { double x_111 = (J.Xn(J.Get(B_109, N.c, ref S[194]), ref S[195]) - J.Xn(J.Get(pl_110, N.pos, ref S[196]), ref S[197]));
double z_112 = (J.Zn(J.Get(B_109, N.c, ref S[198]), ref S[199]) - J.Zn(J.Get(pl_110, N.pos, ref S[200]), ref S[201]));
double d_113 = (J.T(out double t12, Lib.Hypot(x_111, z_112)) ? t12 : 1d);
_ = J.M((Val)M_land.Land_6, N.fling, ref S[202], pl_110, ((x_111 / d_113) * 12d), 17d, ((z_112 / d_113) * 12d));
_ = M_audio.sfx_20((Val)("gust"), default(Val));
_ = M_input.rumble_8(0.6d, 0.6d, 250d);
}
_ = J.M(J.Get(J.Get(self, N.fire, ref S[203]), N.scale, ref S[204]), N.setScalar, ref S[205], 0.01d);
_ = J.Set(J.Get(self, N.col, ref S[207]), N.visible, ref S[208], false);
_ = J.Set(self, N.shake, ref S[209], 0d);
_ = J.Set(self, N.wet, ref S[210], 0d);
{ Arr t14 = J.It(J.Get(self, N.ramps, ref S[211])); for (int it14 = 0; it14 < t14.n; it14++) { Val r_114 = t14.a[it14];
{ _ = J.Set(r_114, N.w, ref S[212], (-1d));
} } }
{ Arr t15 = J.It(J.Get(self, N.lump, ref S[213])); for (int it15 = 0; it15 < t15.n; it15++) { Val l_115 = t15.a[it15];
{ _ = J.Set(J.Get(l_115, N.m, ref S[215]), N.visible, ref S[216], false);
} } }
_ = J.Set(J.Get(self, N.lump, ref S[218]), N.length, ref S[219], 0d);
_ = J.M(self, N.set, ref S[220], "idle");
return default(Val);
}
public static Val Arm_39_pose(Val self, Val dt_116) { Val sh_119 = default(Val);
Val B_117 = J.Get(self, N.B, ref S[221]);
Val s_118 = J.Get(self, N.s, ref S[222]);
sh_119 = J.Get(self, N.shake, ref S[223]);
double j_120(double n_128) => ((J.N(sh_119) * (Lib.Sin(((J.N(J.Get(J.Get(self, N.B, ref S[224]), N.t, ref S[225])) * 43d) + n_128)) + Lib.Sin(((J.N(J.Get(J.Get(self, N.B, ref S[226]), N.t, ref S[227])) * 29d) + (n_128 * 2d))))) * 0.12d);
_ = J.M(J.Get(J.Get(self, N.h, ref S[228]), N.position, ref S[229]), N.set, ref S[230], (J.Xn(J.Get(self, N.pos, ref S[231]), ref S[232]) + j_120(0d)), (J.Yn(J.Get(self, N.pos, ref S[233]), ref S[234]) + j_120(1d)), (J.Zn(J.Get(self, N.pos, ref S[235]), ref S[236]) + j_120(2d)));
_ = J.M(J.Get(J.Get(self, N.h, ref S[237]), N.rotation, ref S[238]), N.set, ref S[239], J.Get(self, N.k, ref S[240]), J.Get(self, N.yaw, ref S[241]), J.Get(self, N.roll, ref S[242]), "YXZ");
double c_121 = J.Gn(self, N.curl, ref S[243]);
_ = curlHand_38(J.Get(self, N.H, ref S[244]), c_121, J.Get(B_117, N.t, ref S[245]), J.Get(self, N.open, ref S[246]));
_ = J.M(J.Get(self, N.h, ref S[247]), N.updateMatrixWorld, ref S[248]);
_ = J.M(J.M(J.Get(self, N.W, ref S[249]), N.set, ref S[250], 0d, 0.1d, (-9.5d)), N.applyMatrix4, ref S[251], J.Get(J.Get(self, N.h, ref S[252]), N.matrixWorld, ref S[253]));
Val W_122 = J.Get(self, N.W, ref S[254]);
Val S_123 = J.Get(self, N.S, ref S[255]);
Val E_124 = J.M(J.Get(self, N.E, ref S[256]), N.lerpVectors, ref S[257], W_122, S_123, 0.5d);
_ = J.Set(E_124, N.x, ref S[259], (J.Xn(E_124, ref S[258]) + (J.N(s_118) * 7d)));
_ = J.Set(E_124, N.y, ref S[262], (J.Yn(E_124, ref S[260]) + (5d + Lib.Max(0d, (20d - (J.N(J.M(W_122, N.distanceTo, ref S[261], S_123)) * 0.2d))))));
Val lay_125(Val m_129, Val a_130, Val b_131) { _ = J.M(v_19, N.subVectors, ref S[263], b_131, a_130);
double L_132 = J.N(J.M(v_19, N.length, ref S[264]));
_ = J.M(J.Get(m_129, N.position, ref S[265]), N.copy, ref S[266], a_130);
_ = J.M(J.Get(m_129, N.quaternion, ref S[267]), N.setFromUnitVectors, ref S[268], up_21, J.M(v_19, N.divideScalar, ref S[269], L_132));
_ = J.M(J.Get(m_129, N.scale, ref S[270]), N.set, ref S[271], 1d, L_132, 1d);
return default(Val);
}
_ = lay_125(J.Get(self, N.fore, ref S[272]), W_122, E_124);
_ = lay_125(J.Get(self, N.upper, ref S[273]), E_124, S_123);
_ = J.M(J.Get(J.Get(self, N.knob, ref S[274]), N.position, ref S[275]), N.copy, ref S[276], E_124);
_ = J.M(J.M(w_20, N.set, ref S[277], 0d, 0.1d, (-5d)), N.applyMatrix4, ref S[278], J.Get(J.Get(self, N.h, ref S[279]), N.matrixWorld, ref S[280]));
_ = J.M(J.Get(J.Get(self, N.wrist, ref S[281]), N.position, ref S[282]), N.copy, ref S[283], w_20);
_ = J.M(J.Get(J.Get(self, N.wrist, ref S[284]), N.quaternion, ref S[285]), N.setFromUnitVectors, ref S[286], up_21, J.M(J.M(v_19, N.subVectors, ref S[287], W_122, w_20), N.normalize, ref S[288]));
if ((!J.T(J.Get(self, N.held, ref S[289])) || J.Eq(J.Get(self, N.mode, ref S[290]), (Val)("fist")))) { return default(Val);
}
Val at_126(Val q_133, double x_134, double y_135, double z_136) => J.M(q_133, N.set, ref S[291], ((J.Xn(J.Get(self, N.pos, ref S[292]), ref S[293]) + (Lib.Sin(J.Gn(self, N.yaw, ref S[294])) * z_136)) + (Lib.Cos(J.Gn(self, N.yaw, ref S[295])) * x_134)), (J.Yn(J.Get(self, N.pos, ref S[296]), ref S[297]) + y_135), ((J.Zn(J.Get(self, N.pos, ref S[298]), ref S[299]) + (Lib.Cos(J.Gn(self, N.yaw, ref S[300])) * z_136)) - (Lib.Sin(J.Gn(self, N.yaw, ref S[301])) * x_134)));
Val R_127 = J.Get(self, N.ramps, ref S[302]);
_ = at_126(J.Get(J.At(R_127, 0d), N.a, ref S[303]), 0d, 0d, 19d);
_ = J.Set(J.Get(J.At(R_127, 0d), N.a, ref S[312]), N.y, ref S[313], Lib.Min(J.Yn(J.Get(self, N.pos, ref S[305]), ref S[306]), J.N(J.Add(J.M(B_117, N.floor, ref S[307], J.X(J.Get(J.At(R_127, 0d), N.a, ref S[308]), ref S[309]), J.Z(J.Get(J.At(R_127, 0d), N.a, ref S[310]), ref S[311])), (Val)(0.2d)))));
_ = at_126(J.Get(J.At(R_127, 0d), N.b, ref S[314]), 0d, (PALM_35 + 0.1d), 5d);
_ = J.M(J.Get(J.At(R_127, 1d), N.a, ref S[315]), N.copy, ref S[316], J.Get(J.At(R_127, 0d), N.b, ref S[317]));
_ = at_126(J.Get(J.At(R_127, 1d), N.b, ref S[318]), 0d, (PALM_35 + 1.4d), (-8d));
_ = J.M(J.Get(J.At(R_127, 2d), N.a, ref S[319]), N.copy, ref S[320], J.Get(J.At(R_127, 1d), N.b, ref S[321]));
_ = J.Set(J.Tmp(out Val t19, J.M(J.Get(J.At(R_127, 2d), N.b, ref S[322]), N.copy, ref S[323], E_124)), N.y, ref S[325], (J.Yn(t19, ref S[324]) + 4.5d));
_ = J.M(J.Get(J.At(R_127, 3d), N.a, ref S[326]), N.copy, ref S[327], J.Get(J.At(R_127, 2d), N.b, ref S[328]));
_ = J.Set(J.Tmp(out Val t20, J.M(J.Get(J.At(R_127, 3d), N.b, ref S[329]), N.copy, ref S[330], S_123)), N.y, ref S[332], (J.Yn(t20, ref S[331]) + 5d));
if (J.Eq(J.Get(self, N.mode, ref S[333]), (Val)("grip"))) { _ = at_126(J.Get(J.At(R_127, 0d), N.a, ref S[334]), 0d, 0d, 21.5d);
_ = J.Set(J.Get(J.At(R_127, 0d), N.a, ref S[341]), N.y, ref S[342], (J.N(J.M(B_117, N.floor, ref S[336], J.X(J.Get(J.At(R_127, 0d), N.a, ref S[337]), ref S[338]), J.Z(J.Get(J.At(R_127, 0d), N.a, ref S[339]), ref S[340]))) - 0.2d));
_ = at_126(J.Get(J.At(R_127, 0d), N.b, ref S[343]), 0d, (PALM_35 - 0.1d), 5.5d);
}
{ Arr t22 = J.It(R_127); for (int it22 = 0; it22 < t22.n; it22++) { Val r_137 = t22.a[it22];
{ _ = J.Set(r_137, N.w, ref S[345], J.Get(r_137, N.full, ref S[344]));
} } }
return default(Val);
}
public static Val Giant_40_ctor(Val self, Val G_138) { _ = J.Set(self, N.G, ref S[346], G_138);
_ = J.Set(self, N.lv, ref S[347], "shell");
_ = J.Set(self, N.t, ref S[348], 0d);
_ = J.Set(self, N.S, ref S[354], J.Set(J.Get(G_138, N.state, ref S[352]), N.shell, ref S[353], (Val)J.O0().Put(N.n, 0d).Spread((J.T(out Val t24, J.Get(J.Get(G_138, N.state, ref S[350]), N.shell, ref S[351])) ? t24 : (Val)J.O0()))));
_ = J.Set(self, N.c, ref S[355], M_world.P_148((Val)("shell"), 0d, 0d, 0d));
_ = J.Set(self, N.said, ref S[356], (Val)J.O0());
_ = J.Set(self, N.gap, ref S[357], 4d);
_ = J.Set(self, N.turn, ref S[358], 0d);
_ = J.Set(self, N.carry, ref S[359], Val.Null);
_ = J.Set(self, N.drop, ref S[360], Val.Null);
_ = J.Set(self, N.rings, ref S[361], J.A());
_ = J.Set(self, N.bits, ref S[362], J.A());
_ = J.Set(self, N.head, ref S[363], J.O(L0, 0d, 47d, (-66d)));
_ = J.Set(self, N.skin, ref S[364], M_entities.gloomMat_58(J.O(L4, 6051442d, 1314847d, 6116496d)));
_ = J.Set(self, N.coat, ref S[365], M_entities.gloomMat_58(J.O(L4, 1775142d, 657170d, 4864632d)));
_ = J.Set(self, N.icy, ref S[366], M_shaders.shiny_9(J.O(L5, 13955583d, 4159664d, 0.7d, 0.2d, true, 0.93d, true)));
_ = J.M(self, N.body, ref S[367]);
_ = J.Set(self, N.arms, ref S[368], J.A(J.New((Val)Arm_39, self, 1d), J.New((Val)Arm_39, self, (-1d))));
_ = J.M(self, N.shell, ref S[369]);
_ = J.Set(self, N.piece, ref S[370], M_road.chunk_26(0.75d, 5d));
_ = J.Set(J.Get(self, N.piece, ref S[372]), N.visible, ref S[373], false);
_ = J.M(J.Get(G_138, N.scene, ref S[374]), N.add, ref S[375], J.Get(self, N.piece, ref S[376]));
_ = J.Set(self, N.mark, ref S[377], M_fx.lightBeam_29((Val)(16767370d), 30d, 1.4d));
_ = J.Set(J.Get(self, N.mark, ref S[379]), N.visible, ref S[380], false);
_ = J.Set(J.Get(J.Get(self, N.mark, ref S[383]), N.userData, ref S[384]), N.level, ref S[385], "shell");
_ = J.M(J.Get(G_138, N.scene, ref S[386]), N.add, ref S[387], J.Get(self, N.mark, ref S[388]));
Val ig_139 = (Val)new Three.IcosahedronGeometry(1.5d, 0d);
{ double i_140 = 0d;
for (; (i_140 < 34d); i_140++) { { Val m_141 = (Val)new Three.Mesh(ig_139, J.Get(self, N.icy, ref S[389]));
_ = J.Set(m_141, N.visible, ref S[390], false);
_ = J.Set(J.Get(m_141, N.userData, ref S[392]), N.crisp, ref S[393], true);
_ = J.Set(J.Get(m_141, N.userData, ref S[395]), N.level, ref S[396], "shell");
_ = J.M(J.Get(G_138, N.scene, ref S[397]), N.add, ref S[398], m_141);
_ = J.M(J.Get(self, N.bits, ref S[399]), N.push, ref S[400], J.O(L6, m_141, (Val)new Three.Vector3(), 9d));
} } }
_ = J.Set(self, N.lumpGeo, ref S[404], M_beasts.egg_8(1.3d, 1.2d, 1.3d, J.F1((_19, q_142) => { _ = J.M(q_142, N.multiplyScalar, ref S[401], (1d + ((Lib.Sin((J.Xn(q_142, ref S[402]) * 4d)) * Lib.Sin((J.Yn(q_142, ref S[403]) * 5d))) * 0.1d)));
return default(Val);
}), 16d, default(Val)));
return default(Val);
}
public static Val Giant_40_floor(Val self, Val x_143, Val z_144) { double y_145 = M_world.groundAt_145(J.N(x_143), J.N(z_144), (J.Yn(J.Get(self, N.c, ref S[405]), ref S[406]) + 8d));
return (Val)(((y_145 > (-100000000d)) ? y_145 : J.Yn(J.Get(self, N.c, ref S[407]), ref S[408])));
}
public static Val Giant_40_shadow(Val self) { Val m_146 = (Val)new Three.Mesh(J.M((Val)new Three.CircleGeometry(1d, 40d), N.rotateX, ref S[409], ((-Math.PI) / 2d)), (Val)new Three.MeshBasicMaterial(J.O(L7, 0d, true, 0d, false, true, (-3d), (-3d))));
_ = J.Set(J.Get(m_146, N.userData, ref S[411]), N.crisp, ref S[412], true);
_ = J.Set(m_146, N.renderOrder, ref S[413], 4d);
return m_146;
}
public static Val Giant_40_body(Val self) { Val h_151 = default(Val);
Val C_147 = J.Get(self, N.c, ref S[414]);
Val g_148 = J.Set(self, N.b, ref S[415], (Val)new Three.Group());
Val add_149(Val geo_152, Val mat_153, Val par_154) { Val m_155 = (Val)new Three.Mesh(geo_152, mat_153);
_ = J.Set(J.Get(m_155, N.userData, ref S[417]), N.crisp, ref S[418], true);
_ = J.Set(m_155, N.frustumCulled, ref S[419], false);
_ = J.M(par_154, N.add, ref S[420], m_155);
return m_155;
}
Val m_150 = add_149(M_beasts.lathe_11(J.A(J.A(64d, (-95d)), J.A(58d, (-60d)), J.A(47d, (-25d)), J.A(38d, 5d), J.A(31d, 22d), J.A(22d, 34d), J.A(12d, 41d), J.A(5d, 45d)), J.F3((_24, q_156, a_157, k_158) => { double f_159 = (1d + ((((Lib.Sin((J.N(a_157) * 9d)) * 0.05d) + (Lib.Sin(((J.N(a_157) * 17d) + 1d)) * 0.03d)) + (Lib.Sin(((J.N(a_157) * 5d) + (J.N(k_158) * 6d))) * 0.05d)) * (1d - (J.N(k_158) * 0.7d))));
_ = J.Set(q_156, N.x, ref S[422], (J.Xn(q_156, ref S[421]) * (f_159 * 1.05d)));
_ = J.Set(q_156, N.z, ref S[424], (J.Zn(q_156, ref S[423]) * (f_159 * 0.62d)));
return default(Val);
}), 72d), J.Get(self, N.coat, ref S[425]), g_148);
_ = J.M(J.Get(m_150, N.position, ref S[426]), N.set, ref S[427], J.X(C_147, ref S[428]), J.Y(C_147, ref S[429]), (J.Zn(C_147, ref S[430]) - 86d));
h_151 = J.Set(self, N.hd, ref S[431], (Val)new Three.Group());
_ = J.M(g_148, N.add, ref S[432], h_151);
_ = add_149(M_beasts.lathe_11(J.A(J.A(11d, (-13d)), J.A(12d, (-7d)), J.A(11.6d, 0d), J.A(9.4d, 7d), J.A(5.4d, 11.6d), J.A(0.4d, 13.6d)), J.F3((_25, q_160, a_161, k_162) => { double f_163 = Lib.Cos(J.N(a_161));
double open_164 = ((f_163 > 0d) ? (1d - ((Lib.Max(0d, (f_163 - 0.45d)) * 0.75d) * ((J.N(k_162) < 0.75d) ? 1d : 0.4d))) : 1d);
_ = J.Set(q_160, N.z, ref S[434], (J.Zn(q_160, ref S[433]) * (open_164 * 1.08d)));
_ = J.Set(q_160, N.x, ref S[436], (J.Xn(q_160, ref S[435]) * (1d + (Lib.Sin(((J.N(a_161) * 7d) + (J.N(k_162) * 4d))) * 0.025d))));
_ = J.Set(q_160, N.z, ref S[438], (J.Zn(q_160, ref S[437]) - ((J.N(k_162) * J.N(k_162)) * 3.2d)));
return default(Val);
}), 48d), J.Get(self, N.coat, ref S[439]), h_151);
_ = J.M(J.Get(add_149(M_beasts.egg_8(7.4d, 9d, 5.6d, Val.Null, 30d, default(Val)), (Val)new Three.MeshBasicMaterial(J.O(L8, 460045d)), h_151), N.position, ref S[440]), N.set, ref S[441], 0d, (-1.5d), 5.4d);
_ = J.Set(self, N.eyeMat, ref S[442], (Val)new Three.MeshBasicMaterial(J.O(L9, 16770744d, false)));
_ = J.Set(self, N.eyes, ref S[447], J.M(J.A((-1d), 1d), N.map, ref S[443], J.F1((_26, s_165) => { Val e_166 = add_149(M_entities.sulkEye_60(1.5d, s_165, 0.12d, (-0.28d)), J.Get(self, N.eyeMat, ref S[444]), h_151);
_ = J.M(J.Get(e_166, N.position, ref S[445]), N.set, ref S[446], (J.N(s_165) * 2.9d), 0d, 10.5d);
return e_166;
})));
_ = J.Set(self, N.look, ref S[448], M_fx.glowSprite_24((Val)(16763000d), 15d, 0.22d));
_ = J.M(J.Get(J.Get(self, N.look, ref S[449]), N.position, ref S[450]), N.set, ref S[451], 0d, 0d, 11d);
_ = J.M(h_151, N.add, ref S[452], J.Get(self, N.look, ref S[453]));
_ = J.Set(self, N.crown, ref S[454], (Val)new Three.Group());
_ = J.Set(J.Get(J.Get(self, N.crown, ref S[457]), N.position, ref S[458]), N.y, ref S[459], 8.5d);
_ = J.M(h_151, N.add, ref S[460], J.Get(self, N.crown, ref S[461]));
_ = J.Set(self, N.gems, ref S[462], J.A());
{ double i_167 = 0d;
for (; (i_167 < PIECES_28); i_167++) { { double a_168 = ((i_167 / PIECES_28) * TAU_22);
Val o_169 = M_road.chunk_26(1.25d, (i_167 + 2d));
_ = J.Set(J.Get(o_169, N.userData, ref S[464]), N.global, ref S[465], false);
_ = J.M(J.Get(o_169, N.position, ref S[466]), N.set, ref S[467], (Lib.Sin(a_168) * 9.6d), ((Lib.Cos((i_167 * 2.4d)) * 0.5d) + 1d), ((Lib.Cos(a_168) * 9.6d) - 1.4d));
_ = J.M(J.Get(self, N.crown, ref S[468]), N.add, ref S[469], o_169);
Val q_170 = add_149(M_beasts.tube_10(J.A(J.A((Lib.Sin(a_168) * 8.6d), (-3.4d), ((Lib.Cos(a_168) * 8.6d) - 1.4d)), J.A((Lib.Sin(a_168) * 9.9d), (-1.4d), ((Lib.Cos(a_168) * 9.9d) - 1.4d)), J.A((Lib.Sin(a_168) * 9.5d), 0.6d, ((Lib.Cos(a_168) * 9.5d) - 1.4d))), J.A(0.9d, 0.7d, 0.3d), 7d, 8d, default(Val)), J.Get(self, N.coat, ref S[470]), J.Get(self, N.crown, ref S[471]));
_ = J.M(J.Get(self, N.gems, ref S[472]), N.push, ref S[473], J.O(L10, o_169, q_170, true));
} } }
_ = J.Set(J.Get(g_148, N.userData, ref S[475]), N.level, ref S[476], "shell");
_ = J.M(J.Get(J.Get(self, N.G, ref S[477]), N.scene, ref S[478]), N.add, ref S[479], g_148);
return default(Val);
}
public static Val Giant_40_shell(Val self) { Val C_171 = default(Val);
Val dark_172 = default(Val);
double seed_173 = default(double);
C_171 = J.Get(self, N.c, ref S[480]);
dark_172 = M_entities.gloomMat_58(J.O(L4, 2761256d, 1051148d, 6961690d));
seed_173 = 5d;
double rnd_174() => ((seed_173 = ((seed_173 * 16807d) % 2147483647d)) / 2147483647d);
_ = J.Set(self, N.holes, ref S[541], J.M(HOLES_27, N.map, ref S[481], J.F2((_29, p29_0, i_177) => { Val x_175 = J.At(p29_0, 0d);
Val z_176 = J.At(p29_0, 1d);
Val p_178 = (Val)new Three.Vector3(J.Add(J.X(C_171, ref S[482]), x_175), J.M(self, N.floor, ref S[483], J.Add(J.X(C_171, ref S[484]), x_175), J.Add(J.Z(C_171, ref S[485]), z_176)), J.Add(J.Z(C_171, ref S[486]), z_176));
Val g_179 = (Val)new Three.Group();
Val pit_180 = (Val)new Three.Mesh(J.M((Val)new Three.CircleGeometry(2.9d, 30d), N.rotateX, ref S[487], ((-Math.PI) / 2d)), (Val)new Three.MeshBasicMaterial(J.O(L8, 1707014d)));
_ = J.Set(J.Tmp(out Val t35, J.M(J.Get(pit_180, N.position, ref S[488]), N.copy, ref S[489], p_178)), N.y, ref S[491], (J.Yn(t35, ref S[490]) + 0.08d));
_ = J.M(g_179, N.add, ref S[492], pit_180);
{ double k_189 = 0d;
for (; (k_189 < 11d); k_189++) { { double a_190 = (((k_189 / 11d) * TAU_22) + (rnd_174() * 0.3d));
Val r_191 = (Val)new Three.Mesh(M_beasts.egg_8((0.9d + (rnd_174() * 0.7d)), (0.5d + (rnd_174() * 0.5d)), 0.8d, Val.Null, 9d, 4d), dark_172);
_ = J.M(J.Get(r_191, N.position, ref S[493]), N.set, ref S[494], (J.Xn(p_178, ref S[495]) + (Lib.Cos(a_190) * 3.4d)), (J.Yn(p_178, ref S[496]) + 0.12d), (J.Zn(p_178, ref S[497]) + (Lib.Sin(a_190) * 3.4d)));
_ = J.M(J.Get(r_191, N.rotation, ref S[498]), N.set, ref S[499], (rnd_174() * 0.5d), (rnd_174() * 6d), (rnd_174() * 0.5d));
_ = J.Set(J.Get(r_191, N.userData, ref S[501]), N.crisp, ref S[502], true);
_ = J.M(g_179, N.add, ref S[503], r_191);
} } }
Val pos_181 = J.A();
Val idx_182 = J.A();
double n_183 = 15d;
{ double k_192 = 0d;
for (; (k_192 < n_183); k_192++) { { double a_193 = (((k_192 / n_183) * TAU_22) + (rnd_174() * 0.3d));
double px_194 = (J.Xn(p_178, ref S[504]) + (Lib.Cos(a_193) * 3.2d));
double pz_195 = (J.Zn(p_178, ref S[505]) + (Lib.Sin(a_193) * 3.2d));
double steps_196 = (5d + Math.Floor((rnd_174() * 5d)));
{ double j_197 = 0d;
for (; (j_197 < steps_196); j_197++) { { _ = (a_193 += ((rnd_174() - 0.5d) * 1.1d));
double L_198 = (2d + (rnd_174() * 1.6d));
double nx_199 = (px_194 + (Lib.Cos(a_193) * L_198));
double nz_200 = (pz_195 + (Lib.Sin(a_193) * L_198));
if ((Lib.Hypot((nx_199 - J.Xn(C_171, ref S[508])), (nz_200 - J.Zn(C_171, ref S[509]))) > 41d)) { break;
}
double wd_201 = ((0.26d * (1d - (j_197 / steps_196))) + 0.05d);
double sx_202 = ((-Lib.Sin(a_193)) * wd_201);
double sz_203 = (Lib.Cos(a_193) * wd_201);
double o_204 = (J.Len(pos_181) / 3d);
_ = J.MN(pos_181, N.push, ref S[510], J.L((px_194 - sx_202), J.Add(J.M(self, N.floor, ref S[511], px_194, pz_195), (Val)(0.07d)), (pz_195 - sz_203), (px_194 + sx_202), J.Add(J.M(self, N.floor, ref S[512], px_194, pz_195), (Val)(0.07d)), (pz_195 + sz_203), (nx_199 - (sx_202 * 0.7d)), J.Add(J.M(self, N.floor, ref S[513], nx_199, nz_200), (Val)(0.07d)), (nz_200 - (sz_203 * 0.7d)), (nx_199 + (sx_202 * 0.7d)), J.Add(J.M(self, N.floor, ref S[514], nx_199, nz_200), (Val)(0.07d)), (nz_200 + (sz_203 * 0.7d))));
_ = J.M(idx_182, N.push, ref S[515], o_204, (o_204 + 1d), (o_204 + 2d), (o_204 + 1d), (o_204 + 3d), (o_204 + 2d));
_ = (px_194 = nx_199);
_ = (pz_195 = nz_200);
} } }
} } }
Val ge_184 = (Val)new Three.BufferGeometry();
_ = J.M(ge_184, N.setAttribute, ref S[516], "position", (Val)new Three.Float32BufferAttribute(pos_181, 3d));
_ = J.M(ge_184, N.setIndex, ref S[517], idx_182);
Val mat_185 = (Val)new Three.MeshBasicMaterial(J.O(L11, 5905932d, Three.DoubleSide, true, (-2d), (-2d)));
Val cr_186 = (Val)new Three.Mesh(ge_184, mat_185);
_ = J.Set(J.Get(cr_186, N.userData, ref S[519]), N.crisp, ref S[520], true);
_ = J.M(g_179, N.add, ref S[521], cr_186);
Val seat_187 = M_road.chunk_26(1.05d, J.Add(i_177, (Val)(21d)));
_ = J.Set(J.Get(seat_187, N.userData, ref S[523]), N.global, ref S[524], false);
_ = J.Set(J.Tmp(out Val t39, J.M(J.Get(seat_187, N.position, ref S[525]), N.copy, ref S[526], p_178)), N.y, ref S[528], (J.Yn(t39, ref S[527]) + 0.6d));
_ = J.Set(seat_187, N.visible, ref S[529], false);
_ = J.M(g_179, N.add, ref S[530], seat_187);
Val beam_188 = M_fx.lightBeam_29((Val)(16756816d), 26d, 2.6d);
_ = J.M(J.Get(beam_188, N.position, ref S[531]), N.copy, ref S[532], p_178);
_ = J.Set(beam_188, N.visible, ref S[533], false);
_ = J.M(g_179, N.add, ref S[534], beam_188);
_ = J.Set(J.Get(g_179, N.userData, ref S[536]), N.level, ref S[537], "shell");
_ = J.M(J.Get(J.Get(self, N.G, ref S[538]), N.scene, ref S[539]), N.add, ref S[540], g_179);
return J.O(L12, p_178, pit_180, mat_185, seat_187, beam_188, 0d, false);
})));
return default(Val);
}
public static Val Giant_40_get_n(Val self) { return J.Get(J.Get(self, N.S, ref S[542]), N.n, ref S[543]);
}
public static Val Giant_40_get_all(Val self) { Val D_205 = J.Get(J.Get(self, N.G, ref S[544]), N.dawn, ref S[545]);
return (J.Eq((J.NN(out Val t41, D_205) ? J.Get(t41, N.phase, ref S[546]) : default(Val)), (Val)("all")) ? J.Get(D_205, N.all, ref S[547]) : Val.Null);
}
public static Val Giant_40_get_here(Val self) { return (Val)(J.Eq(J.Get(J.Get(self, N.G, ref S[548]), N.level, ref S[549]), (Val)("shell")));
}
public static Val Giant_40_get_calm(Val self) { Val G_206 = J.Get(self, N.G, ref S[550]);
return (J.T(out Val t42, (J.T(out Val t43, (J.T(out Val t44, (Val)(!!J.T(J.Get(G_206, N.cut, ref S[551])))) ? t44 : J.M(J.Get(G_206, N.ui, ref S[552]), N.dialogueActive, ref S[553]))) ? t43 : (Val)(!!J.T(J.Get(G_206, N.celeb, ref S[554]))))) ? t42 : J.Get(G_206, N.peace, ref S[555]));
}
public static Val Giant_40_say(Val self, Val k_207, Val p34_1, Val p34_2) { Val who_208 = J.Def(p34_1) ? p34_1 : (Val)("Ember");
Val secs_209 = J.Def(p34_2) ? p34_2 : (Val)(4.5d);
if (J.T(J.GetK(J.Get(self, N.said, ref S[556]), k_207))) { return default(Val);
}
_ = J.SetK(J.Get(self, N.said, ref S[558]), k_207, 1d);
_ = J.M(J.Get(J.Get(self, N.G, ref S[559]), N.ui, ref S[560]), N.call, ref S[561], who_208, J.GetK(SAY_36, k_207), secs_209);
_ = M_audio.sfx_20((Val)("talk"), default(Val));
return default(Val);
}
public static Val Giant_40_start(Val self) { _ = J.Set(self, N.live, ref S[562], true);
_ = J.Set(self, N.gap, ref S[563], 3d);
_ = J.Set(self, N.turn, ref S[564], 0d);
_ = J.Set(self, N.carry, ref S[565], Val.Null);
_ = J.Set(self, N.drop, ref S[566], Val.Null);
_ = J.Set(J.Get(self, N.piece, ref S[568]), N.visible, ref S[569], false);
{ Arr t47 = J.It(J.Get(self, N.arms, ref S[570])); for (int it47 = 0; it47 < t47.n; it47++) { Val a_210 = t47.a[it47];
{ _ = J.M(a_210, N.release, ref S[571], true);
_ = J.M(J.Get(a_210, N.pos, ref S[572]), N.copy, ref S[573], J.Get(a_210, N.home, ref S[574]));
_ = J.Set(J.Get(a_210, N.g, ref S[576]), N.visible, ref S[577], true);
} } }
_ = J.M(J.Get(self, N.gems, ref S[578]), N.forEach, ref S[579], J.F2((_36, q_211, i_212) => { _ = J.Set(q_211, N.on, ref S[581], !J.T(J.M(self, N.lost, ref S[580], i_212)));
_ = J.Set(J.Get(q_211, N.o, ref S[584]), N.visible, ref S[585], J.Get(q_211, N.on, ref S[583]));
return default(Val);
}));
_ = J.M(J.Get(self, N.holes, ref S[586]), N.forEach, ref S[587], J.F2((_37, h_213, i_214) => { _ = J.Set(h_213, N.on, ref S[590], J.Lt(i_214, J.Get(self, N.n, ref S[589])));
_ = J.Set(h_213, N.heat, ref S[592], (J.T(J.Get(h_213, N.on, ref S[591])) ? 1d : 0d));
_ = J.Set(J.Get(h_213, N.seat, ref S[595]), N.visible, ref S[596], J.Get(h_213, N.on, ref S[594]));
return default(Val);
}));
if (!J.T(J.Get(self, N.all, ref S[597]))) { _ = J.M(J.Get(J.Get(self, N.G, ref S[598]), N.ui, ref S[599]), N.banner, ref S[600], "she won't let go", "The giant", "Three pieces, three holes in the shell");
}
if (!J.T(J.Get(self, N.all, ref S[601]))) { _ = J.M(J.Get(J.Get(self, N.G, ref S[602]), N.ui, ref S[603]), N.objective, ref S[604], "Tear a piece of the sun out of her crown", 10d);
}
_ = M_audio.sfx_20((Val)("thunder"), default(Val));
return default(Val);
}
public static Val Giant_40_lost(Val self, Val i_215) { return (J.T(J.Get(J.Get(self, N.S, ref S[605]), N.gone, ref S[606])) ? J.M(J.Get(J.Get(self, N.S, ref S[607]), N.gone, ref S[608]), N.includes, ref S[609], i_215) : (Val)(false));
}
public static Val Giant_40_pick(Val self) { if (J.T(J.Get(self, N.all, ref S[610]))) { return J.M(J.Get(self, N.all, ref S[611]), N.pick, ref S[612]);
}
Val l_216 = (J.Eq(J.Get(self, N.n, ref S[613]), (Val)(0d)) ? J.A("slam") : (J.Eq(J.Get(self, N.n, ref S[614]), (Val)(1d)) ? J.A("sweep", "slam", "sweep") : J.A("grab", "sweep", "grab", "slam")));
return J.At(l_216, (J.N(J.Get(self, N.turn, ref S[615])) % J.Len(l_216)));
}
public static Val Giant_40_strike(Val self) { Val pl_218 = default(Val);
Val k_217 = J.M(self, N.pick, ref S[616]);
if (!J.T(k_217)) { _ = J.Set(self, N.gap, ref S[617], 0.5d);
return default(Val);
}
pl_218 = J.Get(J.Get(self, N.G, ref S[618]), N.player, ref S[619]);
Val ready_219 = J.M(J.Get(self, N.arms, ref S[620]), N.filter, ref S[621], J.F1((_41, a_221) => J.Get(a_221, N.free, ref S[622])));
if (!J.T(J.Len(ready_219))) { return default(Val);
}
Val a_220 = J.At(ready_219, (J.N(J.Get(self, N.turn, ref S[623])) % J.Len(ready_219)));
if (!J.Eq(k_217, (Val)("sweep"))) { Val near_222 = J.M(ready_219, N.find, ref S[624], J.F1((_42, q_223) => (Val)(((J.N(J.Get(q_223, N.s, ref S[630])) * (J.Xn(J.Get(pl_218, N.pos, ref S[631]), ref S[632]) - J.Xn(J.Get(self, N.c, ref S[633]), ref S[634]))) > 0d))));
if ((J.T(near_222) && (Lib.Random() < 0.7d))) { _ = (a_220 = near_222);
}
}
_ = (J.N(J.Set(self, N.turn, ref S[636], J.N(J.Get(self, N.turn, ref S[635])) + 1d)) - 1d);
if (J.Eq(k_217, (Val)("slam"))) { _ = J.M(a_220, N.set, ref S[637], "rise");
if (!J.T(J.Get(self, N.all, ref S[638]))) { _ = J.M(self, N.say, ref S[639], "slam");
}
} else if (J.Eq(k_217, (Val)("sweep"))) { _ = J.M(a_220, N.set, ref S[640], "wind");
_ = J.Set(a_220, N.zc, ref S[645], clamp_23(((J.Zn(J.Get(pl_218, N.pos, ref S[641]), ref S[642]) - J.Zn(J.Get(self, N.c, ref S[643]), ref S[644])) - 5d), (-24d), 20d));
if (J.T(J.Get(self, N.all, ref S[646]))) { _ = J.M(J.Get(self, N.all, ref S[647]), N.wind, ref S[648], a_220);
} else { _ = J.M(self, N.say, ref S[649], "sweep");
}
} else { _ = J.M(a_220, N.set, ref S[650], "reach");
_ = J.M(self, N.say, ref S[651], "grab");
}

_ = M_audio.sfx_20((Val)("growl"), default(Val));
_ = J.Set(self, N.gap, ref S[655], ((J.Eq(J.Get(self, N.n, ref S[652]), (Val)(2d)) ? 1.5d : 2.2d) * J.N((J.T(out Val t52, (J.NN(out Val t53, J.Get(self, N.all, ref S[653])) ? J.Get(t53, N.slow, ref S[654]) : default(Val))) ? t52 : (Val)(1d)))));
return default(Val);
}
public static Val Giant_40_arm(Val self, Val a_224, Val dt_225) { Val G_226 = J.Get(self, N.G, ref S[656]);
Val pl_227 = J.Get(G_226, N.player, ref S[657]);
Val p_228 = J.Get(pl_227, N.pos, ref S[658]);
Val C_229 = J.Get(self, N.c, ref S[659]);
Val t_230 = J.Set(a_224, N.t, ref S[661], J.Add(J.Get(a_224, N.t, ref S[660]), dt_225));
double hx_231 = (J.Xn(p_228, ref S[662]) - J.Xn(J.Get(a_224, N.pos, ref S[663]), ref S[664]));
double hz_232 = (J.Zn(p_228, ref S[665]) - J.Zn(J.Get(a_224, N.pos, ref S[666]), ref S[667]));
double d_233 = Lib.Hypot(hx_231, hz_232);
Val curl_234 = (Val)(0.3d);
double k_235 = 0d;
double roll_236 = 0d;
double yaw_237 = (Lib.Atan2((J.Xn(J.Get(a_224, N.pos, ref S[668]), ref S[669]) - J.Xn(J.Get(a_224, N.S, ref S[670]), ref S[671])), (J.Zn(J.Get(a_224, N.pos, ref S[672]), ref S[673]) - J.Zn(J.Get(a_224, N.S, ref S[674]), ref S[675]))) * 0.8d);
double sh_238 = 0d;
double shr_239 = 0d;
_ = J.Set(a_224, N.wet, ref S[677], Lib.Max(0d, (J.N(J.Get(a_224, N.wet, ref S[676])) - J.N(dt_225))));
double L_240 = Lib.Min(1d, (J.N(dt_225) * 3d));
if (J.Eq(J.Get(a_224, N.mode, ref S[678]), (Val)("idle"))) { _ = J.M(a_224, N.to, ref S[679], J.X(J.Get(a_224, N.home, ref S[680]), ref S[681]), (J.Yn(J.Get(a_224, N.home, ref S[682]), ref S[683]) + (Lib.Sin(J.N(J.Add((Val)((J.N(J.Get(self, N.t, ref S[684])) * 0.9d)), J.Get(a_224, N.s, ref S[685])))) * 1.6d)), (J.Zn(J.Get(a_224, N.home, ref S[686]), ref S[687]) + (Lib.Sin(((J.N(J.Get(self, N.t, ref S[688])) * 0.6d) + (J.N(J.Get(a_224, N.s, ref S[689])) * 2d))) * 1.5d)), Lib.Min(1d, (J.N(dt_225) * 2d)));
_ = (k_235 = 0.35d);
} else if (J.Eq(J.Get(a_224, N.mode, ref S[690]), (Val)("gone"))) { if ((J.N(t_230) > 7d)) { _ = J.Set(J.Get(a_224, N.g, ref S[692]), N.visible, ref S[693], true);
_ = J.M(a_224, N.release, ref S[694], true);
_ = J.Set(J.Tmp(out Val t55, J.M(J.Get(a_224, N.pos, ref S[695]), N.copy, ref S[696], J.Get(a_224, N.home, ref S[697]))), N.y, ref S[699], (J.Yn(t55, ref S[698]) - 40d));
}
} else if (J.Eq(J.Get(a_224, N.mode, ref S[700]), (Val)("rise"))) { double lag_243 = Lib.Min(1d, (J.N(dt_225) * ((J.N(t_230) < 1.7d) ? 5d : 0d)));
double tx_244 = clamp_23((J.Xn(p_228, ref S[701]) + (J.Xn(J.Get(pl_227, N.vel, ref S[702]), ref S[703]) * 0.12d)), (J.Xn(C_229, ref S[704]) - 30d), (J.Xn(C_229, ref S[705]) + 30d));
double tz_245 = clamp_23((J.Zn(p_228, ref S[706]) + (J.Zn(J.Get(pl_227, N.vel, ref S[707]), ref S[708]) * 0.12d)), (J.Zn(C_229, ref S[709]) - 26d), (J.Zn(C_229, ref S[710]) + 22d));
_ = J.Set(J.Tmp(out Val t56, J.Get(a_224, N.spot, ref S[711])), N.x, ref S[715], (J.Xn(t56, ref S[712]) + ((tx_244 - J.Xn(J.Get(a_224, N.spot, ref S[713]), ref S[714])) * ((J.N(t_230) < 0.1d) ? 1d : lag_243))));
_ = J.Set(J.Tmp(out Val t57, J.Get(a_224, N.spot, ref S[716])), N.z, ref S[720], (J.Zn(t57, ref S[717]) + ((tz_245 - J.Zn(J.Get(a_224, N.spot, ref S[718]), ref S[719])) * ((J.N(t_230) < 0.1d) ? 1d : lag_243))));
_ = J.Set(J.Get(a_224, N.spot, ref S[727]), N.y, ref S[728], J.M(self, N.floor, ref S[722], J.X(J.Get(a_224, N.spot, ref S[723]), ref S[724]), J.Z(J.Get(a_224, N.spot, ref S[725]), ref S[726])));
_ = J.M(a_224, N.to, ref S[729], J.X(J.Get(a_224, N.spot, ref S[730]), ref S[731]), ((J.Yn(J.Get(a_224, N.spot, ref S[732]), ref S[733]) + 24d) + ((J.N(t_230) > 1.7d) ? ((J.N(t_230) - 1.7d) * 8d) : 0d)), J.Z(J.Get(a_224, N.spot, ref S[734]), ref S[735]), Lib.Min(1d, (J.N(dt_225) * 6d)));
_ = (curl_234 = (Val)((-0.06d)));
_ = (sh_238 = Lib.Min(1d, (J.N(t_230) / 1.4d)));
_ = (shr_239 = 9d);
if ((J.N(t_230) > 2.15d)) { _ = J.M(a_224, N.set, ref S[736], "fall");
_ = M_audio.sfx_20((Val)("gust"), default(Val));
}
} else if (J.Eq(J.Get(a_224, N.mode, ref S[737]), (Val)("fall"))) { _ = (curl_234 = (Val)(0d));
_ = (sh_238 = 1d);
_ = (shr_239 = 8d);
_ = J.Set(J.Tmp(out Val t59, J.Get(a_224, N.pos, ref S[738])), N.y, ref S[740], (J.Yn(t59, ref S[739]) - (120d * J.N(dt_225))));
Val stone_246 = (J.T(out Val t60, J.M(J.Get(J.Get(G_226, N.spells, ref S[741]), N.pillars, ref S[742]), N.find, ref S[743], J.F1((_44, q_248) => (Val)(((J.Gn(q_248, N.life, ref S[745]) > 0.05d) && (Lib.Hypot((J.Xn(q_248, ref S[752]) - J.Xn(J.Get(a_224, N.pos, ref S[753]), ref S[754])), (J.Zn(q_248, ref S[755]) - J.Zn(J.Get(a_224, N.pos, ref S[756]), ref S[757]))) < 7.5d)))))) ? t60 : ((J.Yn(J.Get(a_224, N.pos, ref S[762]), ref S[763]) < (J.Yn(J.Get(a_224, N.spot, ref S[764]), ref S[765]) + 9d)) ? (J.NN(out Val t62, J.Get(self, N.all, ref S[766])) ? J.M(t62, N.stomp, ref S[767], a_224) : default(Val)) : Val.Null));
Val rest_247 = J.Add((J.T(stone_246) ? J.Get(stone_246, N.top, ref S[768]) : J.Y(J.Get(a_224, N.spot, ref S[769]), ref S[770])), (Val)(PALM_35));
if ((J.Yn(J.Get(a_224, N.pos, ref S[773]), ref S[774]) <= J.N(rest_247))) { _ = J.Set(J.Get(a_224, N.pos, ref S[776]), N.y, ref S[777], rest_247);
if (J.T(stone_246)) { _ = J.M(self, N.jam, ref S[778], a_224, stone_246);
} else { _ = J.M(self, N.crash, ref S[779], a_224, d_233);
}
}
} else if (J.Eq(J.Get(a_224, N.mode, ref S[780]), (Val)("down"))) { _ = (curl_234 = (Val)(0.02d));
if ((J.N(t_230) > 0.9d)) { _ = J.M(a_224, N.set, ref S[781], "idle");
}
} else if (J.Eq(J.Get(a_224, N.mode, ref S[782]), (Val)("stuck"))) { _ = (curl_234 = (Val)(0.2d));
double left_249 = (STUCK_T_30 - J.N(t_230));
_ = J.Set(a_224, N.shake, ref S[784], ((left_249 < 3d) ? 1.6d : (0.5d + (0.4d * Lib.Sin((J.N(J.Get(self, N.t, ref S[783])) * 3d))))));
if ((J.Gn(J.Get(a_224, N.stone, ref S[787]), N.life, ref S[788]) > 0d)) { _ = J.Set(J.Get(a_224, N.stone, ref S[792]), N.life, ref S[793], Lib.Max(J.Gn(J.Get(a_224, N.stone, ref S[790]), N.life, ref S[791]), 0.5d));
}
if (((left_249 < 3d) && (J.N(J.Add((Val)(left_249), dt_225)) >= 3d))) { _ = M_audio.sfx_20((Val)("growl"), default(Val));
_ = J.M(J.Get(G_226, N.ui, ref S[794]), N.hint, ref S[795], "She's pulling loose!", 2.5d);
}
_ = J.M(self, N.lumps, ref S[796], a_224, dt_225);
if ((left_249 <= 0d)) { _ = J.Set(J.Get(a_224, N.stone, ref S[798]), N.life, ref S[799], 0.01d);
_ = J.M(a_224, N.release, ref S[800]);
_ = J.M(G_226, N.shake, ref S[801], 0.5d);
}
} else if (J.Eq(J.Get(a_224, N.mode, ref S[802]), (Val)("wind"))) { double x_250 = (J.Xn(C_229, ref S[803]) + (J.N(J.Get(a_224, N.s, ref S[804])) * 41d));
_ = J.Set(a_224, N.zc, ref S[809], (J.Gn(a_224, N.zc, ref S[805]) + ((clamp_23(((J.Zn(p_228, ref S[806]) - J.Zn(C_229, ref S[807])) - 5d), (-24d), 20d) - J.Gn(a_224, N.zc, ref S[808])) * Lib.Min(1d, (J.N(dt_225) * 1.5d)))));
_ = J.M(a_224, N.to, ref S[810], x_250, J.Add(J.Add(J.M(self, N.floor, ref S[811], (J.Xn(C_229, ref S[812]) + (J.N(J.Get(a_224, N.s, ref S[813])) * 36d)), (J.Zn(C_229, ref S[814]) + J.Gn(a_224, N.zc, ref S[815]))), (Val)(PALM_35)), (Val)(0.4d)), (J.Zn(C_229, ref S[816]) + J.Gn(a_224, N.zc, ref S[817])), Lib.Min(1d, (J.N(dt_225) * 4d)));
_ = (curl_234 = (Val)(0.04d));
_ = J.Set(a_224, N.shake, ref S[818], ((J.N(t_230) > 1d) ? 0.7d : 0d));
_ = (yaw_237 = (J.N(J.Get(a_224, N.s, ref S[819])) * (-0.25d)));
if ((J.N(t_230) > 1.7d)) { _ = J.M(a_224, N.set, ref S[820], "sweep");
_ = J.Set(a_224, N.shake, ref S[821], 0d);
_ = J.Set(a_224, N.v, ref S[822], 0d);
_ = M_audio.sfx_20((Val)("gust"), default(Val));
}
} else if (J.Eq(J.Get(a_224, N.mode, ref S[823]), (Val)("sweep"))) { _ = J.Set(a_224, N.v, ref S[825], Lib.Min(36d, J.N(J.Add(J.Get(a_224, N.v, ref S[824]), (Val)((J.N(dt_225) * 40d))))));
_ = J.Set(J.Tmp(out Val t66, J.Get(a_224, N.pos, ref S[826])), N.x, ref S[830], (J.Xn(t66, ref S[827]) - ((J.N(J.Get(a_224, N.s, ref S[828])) * J.N(J.Get(a_224, N.v, ref S[829]))) * J.N(dt_225))));
_ = J.Set(J.Tmp(out Val t67, J.Get(a_224, N.pos, ref S[831])), N.y, ref S[840], (J.Yn(t67, ref S[832]) + (((J.N(J.Add(J.Add(J.M(self, N.floor, ref S[833], J.X(J.Get(a_224, N.pos, ref S[834]), ref S[835]), J.Z(J.Get(a_224, N.pos, ref S[836]), ref S[837])), (Val)(PALM_35)), (Val)(0.4d))) - J.Yn(J.Get(a_224, N.pos, ref S[838]), ref S[839])) * L_240) * 3d)));
_ = (curl_234 = (Val)(0.02d));
_ = (yaw_237 = (J.N(J.Get(a_224, N.s, ref S[841])) * (-0.12d)));
_ = (roll_236 = (J.N(J.Get(a_224, N.s, ref S[842])) * (-0.07d)));
_ = J.M(self, N.skim, ref S[843], a_224, dt_225);
if (((((Math.Abs(hx_231) < 6.6d) && (hz_232 > (-7.5d))) && (hz_232 < 17d)) && (J.Yn(p_228, ref S[847]) < (J.Yn(J.Get(a_224, N.pos, ref S[848]), ref S[849]) + 1.9d)))) { _ = J.M(self, N.hit, ref S[850], (J.Xn(J.Get(a_224, N.pos, ref S[851]), ref S[852]) - (J.N(J.Get(a_224, N.s, ref S[853])) * (-4d))), J.Z(p_228, ref S[854]));
}
if (((J.N(J.Get(a_224, N.s, ref S[859])) * (J.Xn(J.Get(a_224, N.pos, ref S[860]), ref S[861]) - J.Xn(C_229, ref S[862]))) < (-42d))) { _ = J.M(a_224, N.set, ref S[863], "idle");
}
} else if (J.Eq(J.Get(a_224, N.mode, ref S[864]), (Val)("ice"))) { _ = J.Set(a_224, N.v, ref S[866], Lib.Max(0d, (J.N((J.T(out Val t68, J.Get(a_224, N.v, ref S[865])) ? t68 : (Val)(0d))) - (J.N(dt_225) * 60d))));
_ = J.Set(J.Tmp(out Val t69, J.Get(a_224, N.pos, ref S[867])), N.x, ref S[871], (J.Xn(t69, ref S[868]) - ((J.N(J.Get(a_224, N.s, ref S[869])) * J.N(J.Get(a_224, N.v, ref S[870]))) * J.N(dt_225))));
_ = (curl_234 = (Val)(0.02d));
_ = (yaw_237 = J.Gn(a_224, N.yaw, ref S[872]));
if (((ICE_T_31 - J.N(t_230)) < 2.5d)) { _ = J.Set(a_224, N.shake, ref S[873], 0.7d);
}
if ((J.N(t_230) > ICE_T_31)) { _ = M_audio.sfx_20((Val)("ice"), default(Val));
_ = M_fx.burst_22(J.Get(a_224, N.pos, ref S[874]), J.O(L13, 50d, 14677759d, 9d, 0.8d, 0.6d));
_ = J.M(a_224, N.release, ref S[875]);
}
} else if (J.Eq(J.Get(a_224, N.mode, ref S[876]), (Val)("lured"))) { Val s_251 = (J.NN(out Val t70, J.Get(self, N.all, ref S[877])) ? J.Get(J.Get(t70, N.pool, ref S[878]), N.position, ref S[879]) : default(Val));
if (!J.T(s_251)) { _ = J.M(a_224, N.set, ref S[880], "idle");
} else { _ = J.M(a_224, N.to, ref S[881], J.X(s_251, ref S[882]), J.Add(J.M(self, N.floor, ref S[883], J.X(s_251, ref S[884]), J.Z(s_251, ref S[885])), (Val)(7.5d)), (J.Zn(s_251, ref S[886]) - 3d), Lib.Min(1d, (J.N(dt_225) * 1.7d)));
_ = (curl_234 = (Val)(((-0.1d) + (Lib.Max(0d, Lib.Sin((J.N(t_230) * 2.4d))) * 0.35d))));
_ = (k_235 = ((-0.7d) + (Lib.Sin((J.N(J.Get(self, N.t, ref S[887])) * 4d)) * 0.08d)));
}
} else if (J.Eq(J.Get(a_224, N.mode, ref S[888]), (Val)("grip"))) { _ = (curl_234 = (J.NN(out Val t71, J.Get(a_224, N.want, ref S[889])) ? t71 : (Val)(1d)));
_ = J.Set(a_224, N.shake, ref S[891], Lib.Max(0.15d, (J.N(J.Get(a_224, N.shake, ref S[890])) - (J.N(dt_225) * 1.4d))));
_ = (k_235 = 0d);
_ = (yaw_237 = 0d);
} else if (J.Eq(J.Get(a_224, N.mode, ref S[892]), (Val)("reach"))) { double l_252 = (J.T(out double t72, d_233) ? t72 : 1d);
if ((J.N(t_230) < 2.4d)) { _ = J.M(a_224, N.to, ref S[893], ((J.Xn(p_228, ref S[894]) - ((hx_231 / l_252) * 9d)) + ((l_252 < 1d) ? 6d : 0d)), J.Add(J.M(self, N.floor, ref S[895], J.X(p_228, ref S[896]), J.Z(p_228, ref S[897])), (Val)(7.5d)), (J.Zn(p_228, ref S[898]) - Lib.Max(5d, ((Math.Abs(hz_232) / l_252) * 9d))), Lib.Min(1d, (J.N(dt_225) * 2.6d)));
}
_ = (curl_234 = (Val)((-0.1d)));
_ = (k_235 = ((-0.75d) + (Lib.Sin((J.N(J.Get(self, N.t, ref S[899])) * 5d)) * 0.05d)));
_ = (yaw_237 = (Lib.Atan2(hx_231, hz_232) * 0.6d));
_ = (sh_238 = 0.6d);
_ = (shr_239 = 6d);
if ((J.N(t_230) > 2.4d)) { _ = J.M(J.Get(a_224, N.spot, ref S[900]), N.copy, ref S[901], p_228);
}
if ((J.N(t_230) > 2.75d)) { _ = J.M(a_224, N.set, ref S[902], "snap");
_ = M_audio.sfx_20((Val)("gust"), default(Val));
}
} else if (J.Eq(J.Get(a_224, N.mode, ref S[903]), (Val)("snap"))) { _ = J.M(a_224, N.to, ref S[904], J.X(J.Get(a_224, N.spot, ref S[905]), ref S[906]), (J.Yn(J.Get(a_224, N.spot, ref S[907]), ref S[908]) + 2.6d), J.Z(J.Get(a_224, N.spot, ref S[909]), ref S[910]), Lib.Min(1d, (J.N(dt_225) * 14d)));
_ = (curl_234 = (Val)(Lib.Min(1d, (J.N(t_230) * 4.5d))));
_ = (k_235 = (-0.3d));
if (((J.N(t_230) > 0.24d) && !J.T(J.Get(a_224, N.did, ref S[911])))) { _ = J.Set(a_224, N.did, ref S[912], 1d);
if (((((d_233 < 6d) && (J.Yn(p_228, ref S[916]) < (J.Yn(J.Get(a_224, N.pos, ref S[917]), ref S[918]) + 4d))) && !(J.Gn(pl_227, N.iframes, ref S[920]) > 0d)) && !J.T(J.Get(pl_227, N.frozen, ref S[921])))) { _ = J.M(a_224, N.set, ref S[922], "hold");
_ = J.Set(a_224, N.did, ref S[923], 0d);
_ = J.M(pl_227, N.hurt, ref S[924], J.Get(a_224, N.pos, ref S[925]), G_226);
}
}
if ((J.N(t_230) > 0.9d)) { _ = J.Set(a_224, N.did, ref S[926], 0d);
_ = J.M(a_224, N.set, ref S[927], "idle");
}
} else if (J.Eq(J.Get(a_224, N.mode, ref S[928]), (Val)("hold"))) { _ = J.M(a_224, N.to, ref S[929], J.X(J.Get(a_224, N.spot, ref S[930]), ref S[931]), J.Add(J.M(self, N.floor, ref S[932], J.X(J.Get(a_224, N.spot, ref S[933]), ref S[934]), J.Z(J.Get(a_224, N.spot, ref S[935]), ref S[936])), (Val)(15d)), J.Z(J.Get(a_224, N.spot, ref S[937]), ref S[938]), Lib.Min(1d, (J.N(dt_225) * 5d)));
_ = (curl_234 = (Val)(0.85d));
_ = J.Set(a_224, N.shake, ref S[939], 0.8d);
_ = J.Set(J.Tmp(out Val t73, J.M(p_228, N.copy, ref S[940], J.Get(a_224, N.pos, ref S[941]))), N.y, ref S[943], (J.Yn(t73, ref S[942]) - 0.4d));
_ = J.M(J.Get(pl_227, N.vel, ref S[944]), N.set, ref S[945], 0d, 0d, 0d);
_ = J.Set(pl_227, N.grounded, ref S[946], false);
_ = J.Set(pl_227, N.iframes, ref S[948], Lib.Max(J.Gn(pl_227, N.iframes, ref S[947]), 0.3d));
if ((J.N(t_230) > 0.75d)) { double x_253 = (J.Xn(C_229, ref S[949]) - J.Xn(p_228, ref S[950]));
double z_254 = ((J.Zn(C_229, ref S[951]) + 10d) - J.Zn(p_228, ref S[952]));
double q_255 = (J.T(out double t74, Lib.Hypot(x_253, z_254)) ? t74 : 1d);
_ = J.M((Val)M_land.Land_6, N.fling, ref S[953], pl_227, ((x_253 / q_255) * 11d), 13d, ((z_254 / q_255) * 11d));
_ = J.Set(a_224, N.shake, ref S[954], 0d);
_ = M_audio.sfx_20((Val)("gust"), default(Val));
_ = J.M(a_224, N.set, ref S[955], "idle");
}
} else if (J.Eq(J.Get(a_224, N.mode, ref S[956]), (Val)("fist"))) { _ = (curl_234 = (Val)(1d));
Val y_256 = J.Add(J.M(self, N.floor, ref S[957], J.X(J.Get(a_224, N.spot, ref S[958]), ref S[959]), J.Z(J.Get(a_224, N.spot, ref S[960]), ref S[961])), (Val)(3.4d));
_ = J.M(a_224, N.to, ref S[962], J.X(J.Get(a_224, N.spot, ref S[963]), ref S[964]), y_256, J.Z(J.Get(a_224, N.spot, ref S[965]), ref S[966]), Lib.Min(1d, (J.N(dt_225) * 6d)));
_ = (yaw_237 = 0d);
double left_257 = (FIST_T_32 - J.N(t_230));
double f_258 = (Lib.Min(1d, (J.N(t_230) * 2d)) * ((left_257 < 2.5d) ? (0.7d + (0.3d * Lib.Sin((J.N(J.Get(self, N.t, ref S[967])) * 24d)))) : 1d));
_ = J.Set(a_224, N.shake, ref S[968], ((left_257 < 2.5d) ? 1.3d : 0.35d));
_ = J.Set(J.Tmp(out Val t75, J.M(J.Get(J.Get(a_224, N.fire, ref S[969]), N.position, ref S[970]), N.copy, ref S[971], J.Get(a_224, N.pos, ref S[972]))), N.y, ref S[974], (J.Yn(t75, ref S[973]) + 0.6d));
_ = J.M(J.Get(J.Get(a_224, N.fire, ref S[975]), N.scale, ref S[976]), N.setScalar, ref S[977], ((17d * f_258) + Lib.Sin((J.N(J.Get(self, N.t, ref S[978])) * 13d))));
_ = J.Set(J.Get(a_224, N.col, ref S[980]), N.visible, ref S[981], true);
_ = J.M(J.Get(J.Get(a_224, N.col, ref S[982]), N.position, ref S[983]), N.set, ref S[984], J.X(J.Get(a_224, N.pos, ref S[985]), ref S[986]), (J.N(y_256) - 3d), J.Z(J.Get(a_224, N.pos, ref S[987]), ref S[988]));
_ = J.M(self, N.hot, ref S[989], a_224, y_256, dt_225);
if ((left_257 <= 0d)) { _ = M_audio.sfx_20((Val)("pop"), default(Val));
_ = M_fx.burst_22(J.Get(a_224, N.pos, ref S[990]), J.O(L14, 40d, 9076880d, 6d, 1.2d, 0.9d, 4d));
_ = J.M(a_224, N.release, ref S[991]);
}
}














double e_241 = Lib.Min(1d, (J.N(dt_225) * 9d));
if (!J.Eq(J.Get(a_224, N.mode, ref S[992]), (Val)("ice"))) { _ = J.Set(a_224, N.curl, ref S[995], (J.Gn(a_224, N.curl, ref S[993]) + ((J.N(curl_234) - J.Gn(a_224, N.curl, ref S[994])) * e_241)));
_ = J.Set(a_224, N.k, ref S[998], J.Add(J.Get(a_224, N.k, ref S[996]), (Val)(((k_235 - J.N(J.Get(a_224, N.k, ref S[997]))) * e_241))));
_ = J.Set(a_224, N.roll, ref S[1001], J.Add(J.Get(a_224, N.roll, ref S[999]), (Val)(((roll_236 - J.N(J.Get(a_224, N.roll, ref S[1000]))) * e_241))));
_ = J.Set(a_224, N.yaw, ref S[1004], (J.Gn(a_224, N.yaw, ref S[1002]) + (wrap_24((yaw_237 - J.Gn(a_224, N.yaw, ref S[1003]))) * e_241)));
}
Val M_242 = J.Get(J.Get(a_224, N.shade, ref S[1005]), N.material, ref S[1006]);
_ = J.Set(M_242, N.opacity, ref S[1009], J.Add(J.Get(M_242, N.opacity, ref S[1007]), (Val)((((sh_238 * 0.62d) - J.N(J.Get(M_242, N.opacity, ref S[1008]))) * Lib.Min(1d, (J.N(dt_225) * 8d))))));
_ = J.Set(J.Get(a_224, N.shade, ref S[1013]), N.visible, ref S[1014], (J.N(J.Get(M_242, N.opacity, ref S[1012])) > 0.02d));
if (J.T(J.Get(J.Get(a_224, N.shade, ref S[1015]), N.visible, ref S[1016]))) { Val q_259 = (J.Eq(J.Get(a_224, N.mode, ref S[1017]), (Val)("reach")) ? J.Get(a_224, N.pos, ref S[1018]) : J.Get(a_224, N.spot, ref S[1019]));
_ = J.M(J.Get(J.Get(a_224, N.shade, ref S[1020]), N.position, ref S[1021]), N.set, ref S[1022], J.X(q_259, ref S[1023]), J.Add(J.M(self, N.floor, ref S[1024], J.X(q_259, ref S[1025]), J.Z(q_259, ref S[1026])), (Val)(0.12d)), J.Z(q_259, ref S[1027]));
_ = J.M(J.Get(J.Get(a_224, N.shade, ref S[1028]), N.scale, ref S[1029]), N.set, ref S[1030], ((J.T(out double t78, shr_239) ? t78 : 8d) * (1.5d - (sh_238 * 0.5d))), 1d, ((J.T(out double t79, shr_239) ? t79 : 8d) * (1.7d - (sh_238 * 0.5d))));
}
_ = J.M(a_224, N.pose, ref S[1031], dt_225);
return default(Val);
}
public static Val Giant_40_hit(Val self, Val x_260, Val z_261) { Val G_262 = J.Get(self, N.G, ref S[1032]);
Val pl_263 = J.Get(G_262, N.player, ref S[1033]);
if (J.T(J.Get(J.Get(self, N.G, ref S[1034]), N.peace, ref S[1035]))) { return default(Val);
}
_ = J.M(v_19, N.set, ref S[1036], x_260, J.Y(J.Get(pl_263, N.pos, ref S[1037]), ref S[1038]), z_261);
if (J.T(J.M(pl_263, N.hurt, ref S[1039], v_19, G_262))) { _ = J.M(G_262, N.shake, ref S[1040], 0.5d);
}
return default(Val);
}
public static Val Giant_40_jam(Val self, Val a_264, Val stone_265) { Val G_266 = J.Get(self, N.G, ref S[1041]);
_ = M_audio.sfx_20((Val)("thud"), default(Val));
_ = M_audio.sfx_20((Val)("terra"), default(Val));
_ = J.M(G_266, N.hitStop, ref S[1042], 0.14d);
_ = J.M(G_266, N.shake, ref S[1043], 0.9d);
_ = M_input.rumble_8(1d, 1d, 400d);
_ = M_fx.burst_22(J.M(v_19, N.set, ref S[1044], J.X(J.Get(a_264, N.pos, ref S[1045]), ref S[1046]), (J.Yn(J.Get(a_264, N.pos, ref S[1047]), ref S[1048]) - 2d), J.Z(J.Get(a_264, N.pos, ref S[1049]), ref S[1050])), J.O(L15, 60d, 14272936d, 12d, 0.8d, 0.7d, true));
if ((J.N(J.Get(self, N.n, ref S[1052])) > 0d)) { _ = J.Set(stone_265, N.life, ref S[1053], 0.01d);
_ = J.M(self, N.say, ref S[1054], "learned");
_ = J.M(a_264, N.set, ref S[1055], "down");
return default(Val);
}
_ = J.Set(a_264, N.stone, ref S[1056], stone_265);
_ = J.Set(a_264, N.lumpT, ref S[1057], 2.2d);
_ = J.M(a_264, N.set, ref S[1058], "stuck");
_ = M_audio.sfx_20((Val)("growl"), default(Val));
_ = J.M(self, N.say, ref S[1059], "stuck");
_ = J.M(J.Get(G_266, N.ui, ref S[1060]), N.objective, ref S[1061], "Run up her arm, and tear a piece out of the crown", 9d);
return default(Val);
}
public static Val Giant_40_crash(Val self, Val a_267, Val d_268) { Val G_269 = J.Get(self, N.G, ref S[1062]);
Val p_270 = J.Get(J.Get(G_269, N.player, ref S[1063]), N.pos, ref S[1064]);
_ = J.M(a_267, N.set, ref S[1065], "down");
_ = M_audio.sfx_20((Val)("thud"), default(Val));
_ = M_audio.sfx_20((Val)("thunder"), default(Val));
_ = J.M(G_269, N.shake, ref S[1066], 1d);
_ = M_input.rumble_8(1d, 0.9d, 350d);
_ = M_fx.burst_22(J.M(J.M(v_19, N.copy, ref S[1067], J.Get(a_267, N.pos, ref S[1068])), N.setY, ref S[1069], (J.Yn(J.Get(a_267, N.spot, ref S[1070]), ref S[1071]) + 0.4d)), J.O(L15, 70d, 12099728d, 16d, 0.7d, 0.7d, true));
if (((((Math.Abs((J.Xn(p_270, ref S[1075]) - J.Xn(J.Get(a_267, N.pos, ref S[1076]), ref S[1077]))) < 6.6d) && ((J.Zn(p_270, ref S[1081]) - J.Zn(J.Get(a_267, N.pos, ref S[1082]), ref S[1083])) > (-7d))) && ((J.Zn(p_270, ref S[1087]) - J.Zn(J.Get(a_267, N.pos, ref S[1088]), ref S[1089])) < 17d)) && (J.Yn(p_270, ref S[1093]) < (J.Yn(J.Get(a_267, N.spot, ref S[1094]), ref S[1095]) + 6d)))) { _ = J.M(self, N.hit, ref S[1096], J.X(J.Get(a_267, N.pos, ref S[1097]), ref S[1098]), (J.Zn(J.Get(a_267, N.pos, ref S[1099]), ref S[1100]) - 4d));
}
Val m_271 = (Val)new Three.Mesh((J.T(out Val t80, J.Get(self, N.ringGeo, ref S[1101])) ? t80 : (Val)J.Set(self, N.ringGeo, ref S[1102], (Val)new Three.TorusGeometry(1d, 0.03d, 5d, 60d))), (Val)new Three.MeshBasicMaterial(J.O(L8, 16752720d)));
_ = J.Set(J.Get(m_271, N.rotation, ref S[1104]), N.x, ref S[1105], (Math.PI / 2d));
_ = J.Set(J.Get(m_271, N.userData, ref S[1107]), N.level, ref S[1108], "shell");
_ = J.Set(J.Get(m_271, N.userData, ref S[1110]), N.crisp, ref S[1111], true);
_ = J.M(J.Get(m_271, N.position, ref S[1112]), N.set, ref S[1113], J.X(J.Get(a_267, N.pos, ref S[1114]), ref S[1115]), (J.Yn(J.Get(a_267, N.spot, ref S[1116]), ref S[1117]) + 0.5d), J.Z(J.Get(a_267, N.pos, ref S[1118]), ref S[1119]));
_ = J.M(J.Get(G_269, N.scene, ref S[1120]), N.add, ref S[1121], m_271);
_ = J.M(J.Get(self, N.rings, ref S[1122]), N.push, ref S[1123], J.O(L16, m_271, 7d, false));
return default(Val);
}
public static Val Giant_40_lumps(Val self, Val a_272, Val dt_273) { Val G_274 = J.Get(self, N.G, ref S[1124]);
Val p_275 = J.Get(J.Get(G_274, N.player, ref S[1125]), N.pos, ref S[1126]);
Val R_276 = J.Get(a_272, N.ramps, ref S[1127]);
Val on_277 = (J.T(out Val t84, J.M(a_272, N.on, ref S[1128], p_275)) ? (Val)((J.Yn(p_275, ref S[1132]) > (J.Yn(J.Get(a_272, N.pos, ref S[1133]), ref S[1134]) + 1d))) : t84);
if ((((J.T(on_277) && (J.N(J.M(p_275, N.distanceTo, ref S[1137], J.Get(a_272, N.S, ref S[1138]))) > 24d)) && (J.Set(a_272, N.lumpT, ref S[1142], (J.Gn(a_272, N.lumpT, ref S[1141]) - J.N(dt_273))) <= 0d)) && (J.N(J.Get(a_272, N.t, ref S[1144])) < (STUCK_T_30 - 3d)))) { _ = J.Set(a_272, N.lumpT, ref S[1145], 2.8d);
Val m_278 = (Val)new Three.Mesh(J.Get(self, N.lumpGeo, ref S[1146]), J.Get(self, N.skin, ref S[1147]));
_ = J.Set(J.Get(m_278, N.userData, ref S[1149]), N.level, ref S[1150], "shell");
_ = J.Set(J.Get(m_278, N.userData, ref S[1152]), N.crisp, ref S[1153], true);
_ = J.M(J.Get(G_274, N.scene, ref S[1154]), N.add, ref S[1155], m_278);
_ = J.M(J.Get(a_272, N.lump, ref S[1156]), N.push, ref S[1157], J.O(L17, m_278, 0.97d, false));
_ = M_audio.sfx_20((Val)("pop"), default(Val));
}
{ double i_279 = (J.Len(J.Get(a_272, N.lump, ref S[1158])) - 1d);
for (; (i_279 >= 0d); i_279--) { { Val l_280 = J.At(J.Get(a_272, N.lump, ref S[1159]), i_279);
double len_281 = (J.N(J.M(J.Get(J.At(R_276, 2d), N.a, ref S[1160]), N.distanceTo, ref S[1161], J.Get(J.At(R_276, 2d), N.b, ref S[1162]))) + J.N(J.M(J.Get(J.At(R_276, 3d), N.a, ref S[1163]), N.distanceTo, ref S[1164], J.Get(J.At(R_276, 3d), N.b, ref S[1165]))));
_ = J.Set(l_280, N.s, ref S[1167], (J.N(J.Get(l_280, N.s, ref S[1166])) - ((J.N(dt_273) * 15d) / len_281)));
Val j_282 = ((J.N(J.Get(l_280, N.s, ref S[1169])) > 0.5d) ? J.At(R_276, 3d) : J.At(R_276, 2d));
double q_283 = ((J.N(J.Get(l_280, N.s, ref S[1171])) > 0.5d) ? ((J.N(J.Get(l_280, N.s, ref S[1172])) - 0.5d) * 2d) : (J.N(J.Get(l_280, N.s, ref S[1173])) * 2d));
_ = J.Set(J.Tmp(out Val t87, J.M(J.Get(J.Get(l_280, N.m, ref S[1174]), N.position, ref S[1175]), N.lerpVectors, ref S[1176], J.Get(j_282, N.a, ref S[1177]), J.Get(j_282, N.b, ref S[1178]), q_283)), N.y, ref S[1180], (J.Yn(t87, ref S[1179]) + 1.1d));
_ = J.Set(J.Tmp(out Val t88, J.Get(J.Get(l_280, N.m, ref S[1181]), N.rotation, ref S[1182])), N.x, ref S[1184], (J.Xn(t88, ref S[1183]) + (J.N(dt_273) * 9d)));
if ((!J.T(J.Get(l_280, N.hit, ref S[1185])) && (J.N(J.M(J.Get(J.Get(l_280, N.m, ref S[1192]), N.position, ref S[1193]), N.distanceTo, ref S[1194], J.M(J.M(v_19, N.copy, ref S[1195], p_275), N.setY, ref S[1196], (J.Yn(p_275, ref S[1197]) + 0.8d)))) < 1.7d))) { _ = J.Set(l_280, N.hit, ref S[1198], true);
if ((!J.T(J.Get(G_274, N.peace, ref S[1199])) && J.T(J.M(J.Get(G_274, N.player, ref S[1200]), N.hurt, ref S[1201], J.Get(J.Get(l_280, N.m, ref S[1202]), N.position, ref S[1203]), G_274)))) { _ = J.Set(J.Tmp(out Val t89, J.Get(J.Get(G_274, N.player, ref S[1204]), N.vel, ref S[1205])), N.x, ref S[1207], (J.Xn(t89, ref S[1206]) * 0.5d));
_ = J.Set(J.Tmp(out Val t90, J.Get(J.Get(G_274, N.player, ref S[1208]), N.vel, ref S[1209])), N.z, ref S[1211], (J.Zn(t90, ref S[1210]) * 0.6d));
}
_ = J.Set(l_280, N.s, ref S[1212], 0d);
_ = M_fx.burst_22(J.Get(J.Get(l_280, N.m, ref S[1213]), N.position, ref S[1214]), J.O(L13, 20d, 6970000d, 6d, 0.6d, 0.6d));
}
if (((J.N(J.Get(l_280, N.s, ref S[1216])) < 0.02d) || !m2_41(l_280))) { _ = J.M(J.Get(G_274, N.scene, ref S[1217]), N.remove, ref S[1218], J.Get(l_280, N.m, ref S[1219]));
_ = J.M(J.Get(a_272, N.lump, ref S[1220]), N.splice, ref S[1221], i_279, 1d);
}
} } }
return default(Val);
}
public static Val Giant_40_skim(Val self, Val a_284, Val dt_285) { { double i_286 = 0d;
for (; (i_286 < 3d); i_286++) { { if ((Lib.Random() < (J.N(dt_285) * 60d))) { _ = M_fx.spawn_19(J.M(v_19, N.set, ref S[1222], (J.Xn(J.Get(a_284, N.pos, ref S[1223]), ref S[1224]) - (J.N(J.Get(a_284, N.s, ref S[1225])) * 5d)), (J.Yn(J.Get(a_284, N.pos, ref S[1226]), ref S[1227]) - 1d), ((J.Zn(J.Get(a_284, N.pos, ref S[1228]), ref S[1229]) + (Lib.Random() * 20d)) - 6d)), J.O(L0, ((-J.N(J.Get(a_284, N.s, ref S[1230]))) * (6d + (Lib.Random() * 8d))), (3d + (Lib.Random() * 5d)), ((Lib.Random() - 0.5d) * 5d)), J.O(L18, ((J.N(J.Get(a_284, N.wet, ref S[1232])) > 0d) ? 10476799d : 13150352d), 0.6d, 0.6d, 14d));
}
} } }
return default(Val);
}
public static Val Giant_40_freeze(Val self, Val a_287) { Val G_288 = J.Get(self, N.G, ref S[1233]);
if ((!J.Eq(J.Get(a_287, N.mode, ref S[1234]), (Val)("sweep")) && !J.Eq(J.Get(a_287, N.mode, ref S[1235]), (Val)("wind")))) { return default(Val);
}
if (J.Eq(J.Get(a_287, N.mode, ref S[1236]), (Val)("wind"))) { _ = J.Set(a_287, N.v, ref S[1237], 0d);
}
_ = J.M(a_287, N.set, ref S[1238], "ice");
_ = J.Set(a_287, N.wet, ref S[1239], 0d);
_ = J.Set(a_287, N.cracks, ref S[1240], 0d);
_ = J.Set(a_287, N.shake, ref S[1241], 0d);
_ = J.M(a_287, N.dress, ref S[1242], J.Get(self, N.icy, ref S[1243]), J.Get(self, N.icy, ref S[1244]));
_ = M_audio.sfx_20((Val)("ice"), default(Val));
_ = J.M(G_288, N.hitStop, ref S[1245], 0.12d);
_ = J.M(G_288, N.shake, ref S[1246], 0.6d);
_ = M_input.rumble_8(0.9d, 0.6d, 350d);
_ = M_fx.burst_22(J.Get(a_287, N.pos, ref S[1247]), J.O(L13, 110d, 14677759d, 15d, 1d, 0.8d));
_ = J.M(self, N.say, ref S[1248], "ice");
_ = J.M(J.Get(G_288, N.ui, ref S[1249]), N.objective, ref S[1250], "Smash the ice! Jump, let go of the stick, and dodge to slam down", 9d);
return default(Val);
}
public static Val Giant_40_shatter(Val self, Val a_289) { Val R_292 = default(Val);
Val G_290 = J.Get(self, N.G, ref S[1251]);
Val pl_291 = J.Get(G_290, N.player, ref S[1252]);
_ = M_audio.sfx_20((Val)("ice"), default(Val));
_ = M_audio.sfx_20((Val)("thunder"), default(Val));
_ = M_audio.sfx_20((Val)("growl"), default(Val));
_ = J.M(G_290, N.hitStop, ref S[1253], 0.16d);
_ = J.M(G_290, N.slowMo, ref S[1254], 0.5d);
_ = J.M(G_290, N.shake, ref S[1255], 1d);
_ = M_input.rumble_8(1d, 1d, 700d);
_ = J.M(J.Get(G_290, N.ui, ref S[1256]), N.flash, ref S[1257], 0.25d, "#e8f8ff");
R_292 = J.Get(a_289, N.ramps, ref S[1258]);
_ = J.M(J.Get(self, N.bits, ref S[1259]), N.forEach, ref S[1260], J.F2((_52, q_293, i_294) => { double k_295 = ((J.N(i_294) / J.Len(J.Get(self, N.bits, ref S[1261]))) * 4d);
Val r_296 = J.At(R_292, Lib.Min(3d, Math.Floor(k_295)));
_ = J.M(J.M(J.Get(J.Get(q_293, N.m, ref S[1262]), N.position, ref S[1263]), N.lerpVectors, ref S[1264], J.Get(r_296, N.a, ref S[1265]), J.Get(r_296, N.b, ref S[1266]), (k_295 % 1d)), N.add, ref S[1267], J.M(v_19, N.set, ref S[1268], ((Lib.Random() - 0.5d) * 6d), (Lib.Random() * 3d), ((Lib.Random() - 0.5d) * 6d)));
_ = J.M(J.Get(J.Get(q_293, N.m, ref S[1269]), N.scale, ref S[1270]), N.setScalar, ref S[1271], (0.25d + (Lib.Random() * 0.8d)));
_ = J.M(J.Get(q_293, N.vel, ref S[1272]), N.set, ref S[1273], ((Lib.Random() - 0.5d) * 22d), (8d + (Lib.Random() * 16d)), ((Lib.Random() - 0.3d) * 22d));
_ = J.Set(q_293, N.t, ref S[1274], 0d);
_ = J.Set(J.Get(q_293, N.m, ref S[1276]), N.visible, ref S[1277], true);
return default(Val);
}));
{ double i_297 = 0d;
for (; (i_297 < 4d); i_297++) { { _ = M_fx.burst_22(J.Get(J.At(R_292, i_297), N.b, ref S[1278]), J.O(L13, 40d, 14677759d, 14d, 1.1d, 0.8d));
} } }
_ = J.M(a_289, N.release, ref S[1279], true);
_ = J.M(a_289, N.set, ref S[1280], "gone");
_ = J.Set(J.Get(a_289, N.g, ref S[1282]), N.visible, ref S[1283], false);
{ Arr t93 = J.It(R_292); for (int it93 = 0; it93 < t93.n; it93++) { Val r_298 = t93.a[it93];
{ _ = J.Set(r_298, N.w, ref S[1284], (-1d));
} } }
if ((J.T(J.Get(pl_291, N.grounded, ref S[1285])) || (J.N(J.M(J.Get(pl_291, N.pos, ref S[1289]), N.distanceTo, ref S[1290], J.Get(a_289, N.pos, ref S[1291]))) < 12d))) { _ = J.M((Val)M_land.Land_6, N.fling, ref S[1292], pl_291, 0d, 16d, 5d);
}
_ = J.Set(self, N.reel, ref S[1293], 2.2d);
if (J.T(J.Get(self, N.all, ref S[1294]))) { _ = J.M(J.Get(self, N.all, ref S[1295]), N.won, ref S[1296], J.Get(a_289, N.pos, ref S[1297]));
} else { _ = J.M(self, N.shed, ref S[1298]);
}
return default(Val);
}
public static Val Giant_40_shed(Val self) { Val i_299 = J.M(self, N.near, ref S[1299], J.Get(J.Get(J.Get(self, N.G, ref S[1300]), N.player, ref S[1301]), N.pos, ref S[1302]));
Val q_300 = J.GetK(J.Get(self, N.gems, ref S[1303]), i_299);
if ((J.T(J.Get(self, N.carry, ref S[1304])) || J.T(J.Get(self, N.drop, ref S[1305])))) { return default(Val);
}
_ = J.M(J.Get(q_300, N.o, ref S[1306]), N.getWorldPosition, ref S[1307], v_19);
_ = J.Set(q_300, N.on, ref S[1308], false);
_ = J.Set(J.Get(q_300, N.o, ref S[1310]), N.visible, ref S[1311], false);
Val C_301 = J.Get(self, N.c, ref S[1312]);
Val p_302 = J.Get(J.Get(J.Get(self, N.G, ref S[1313]), N.player, ref S[1314]), N.pos, ref S[1315]);
double a_303 = (Lib.Random() * TAU_22);
double x_304 = clamp_23((J.Xn(p_302, ref S[1316]) + (Lib.Cos(a_303) * 14d)), (J.Xn(C_301, ref S[1317]) - 26d), (J.Xn(C_301, ref S[1318]) + 26d));
double z_305 = clamp_23((J.Zn(p_302, ref S[1319]) + (Lib.Sin(a_303) * 14d)), (J.Zn(C_301, ref S[1320]) - 20d), (J.Zn(C_301, ref S[1321]) + 24d));
double T_306 = 2d;
_ = J.Set(self, N.drop, ref S[1327], J.O(L19, i_299, J.M(v_19, N.clone, ref S[1322]), (Val)new Three.Vector3(((x_304 - J.Xn(v_19, ref S[1323])) / T_306), (((J.N(J.M(self, N.floor, ref S[1324], x_304, z_305)) - J.Yn(v_19, ref S[1325])) + (((0.5d * 20d) * T_306) * T_306)) / T_306), ((z_305 - J.Zn(v_19, ref S[1326])) / T_306)), 0d, 0d));
_ = J.M(J.Get(J.Get(self, N.G, ref S[1328]), N.ui, ref S[1329]), N.objective, ref S[1330], "Catch the piece before she picks it up!", 8d);
return default(Val);
}
public static Val Giant_40_near(Val self, Val p_307) { Val b_308 = default(Val);
double bd_309 = default(double);
b_308 = (Val)((-1d));
bd_309 = 1000000000d;
_ = J.M(J.Get(self, N.gems, ref S[1331]), N.forEach, ref S[1332], J.F2((_55, q_310, i_311) => { if (!J.T(J.Get(q_310, N.on, ref S[1333]))) { return default(Val);
}
double d_312 = J.N(J.M(J.M(J.Get(q_310, N.o, ref S[1334]), N.getWorldPosition, ref S[1335], w_20), N.distanceTo, ref S[1336], p_307));
if ((d_312 < bd_309)) { _ = (bd_309 = d_312);
_ = (b_308 = i_311);
}
return default(Val);
}));
_ = J.Set(self, N.nd, ref S[1337], bd_309);
return b_308;
}
public static Val Giant_40_hot(Val self, Val a_313, Val y_314, Val dt_315) { Val G_316 = J.Get(self, N.G, ref S[1338]);
Val pl_317 = J.Get(G_316, N.player, ref S[1339]);
Val p_318 = J.Get(pl_317, N.pos, ref S[1340]);
{ double i_319 = 0d;
for (; (i_319 < 3d); i_319++) { { if ((Lib.Random() < (J.N(dt_315) * 60d))) { double q_320 = (Lib.Random() * TAU_22);
double r_321 = (Lib.Random() * HOT_R_33);
_ = M_fx.spawn_19(J.M(v_19, N.set, ref S[1341], (J.Xn(J.Get(a_313, N.pos, ref S[1342]), ref S[1343]) + (Lib.Cos(q_320) * r_321)), J.Add(y_314, (Val)((Lib.Random() * 30d))), (J.Zn(J.Get(a_313, N.pos, ref S[1344]), ref S[1345]) + (Lib.Sin(q_320) * r_321))), J.O(L0, ((-Lib.Sin(q_320)) * 2d), 14d, (Lib.Cos(q_320) * 2d)), J.O(L20, ((Lib.Random() < 0.5d) ? 16751162d : 16767120d), 1.1d, 0.5d));
}
} } }
if ((((((Lib.Hypot((J.Xn(p_318, ref S[1352]) - J.Xn(J.Get(a_313, N.pos, ref S[1353]), ref S[1354])), (J.Zn(p_318, ref S[1355]) - J.Zn(J.Get(a_313, N.pos, ref S[1356]), ref S[1357]))) < HOT_R_33) && (J.Yn(p_318, ref S[1361]) < ((J.Yn(J.Get(self, N.c, ref S[1362]), ref S[1363]) + HOT_TOP_34) - 4d))) && !J.T(J.Get(pl_317, N.pound, ref S[1364]))) && !J.T(J.Get(self, N.carry, ref S[1365]))) && (J.N(J.Get(a_313, N.t, ref S[1367])) > 0.5d))) { _ = J.Set(pl_317, N.lift, ref S[1369], Lib.Max(J.N(J.Get(pl_317, N.lift, ref S[1368])), 21d));
_ = J.Set(pl_317, N.airDodged, ref S[1370], false);
_ = J.Set(pl_317, N.airDodges, ref S[1371], 0d);
_ = J.Set(pl_317, N.gustJumped, ref S[1372], false);
_ = J.Set(pl_317, N.longJ, ref S[1373], false);
if (J.T(J.Get(pl_317, N.grounded, ref S[1374]))) { _ = J.Set(J.Get(pl_317, N.vel, ref S[1376]), N.y, ref S[1377], 10d);
_ = J.Set(pl_317, N.grounded, ref S[1378], false);
_ = J.Set(pl_317, N.standingOn, ref S[1379], Val.Null);
_ = J.Set(pl_317, N.airT, ref S[1380], 0.13d);
_ = M_audio.sfx_20((Val)("glide"), default(Val));
}
_ = J.Set(pl_317, N.launched, ref S[1381], true);
}
return default(Val);
}
public static Val Giant_40_fill(Val self, Val a_322) { Val G_323 = J.Get(self, N.G, ref S[1382]);
_ = J.M(a_322, N.set, ref S[1383], "fist");
_ = J.Set(a_322, N.did, ref S[1384], 0d);
Val C_324 = J.Get(self, N.c, ref S[1385]);
_ = J.M(J.Get(a_322, N.spot, ref S[1386]), N.set, ref S[1387], clamp_23(J.Xn(J.Get(a_322, N.pos, ref S[1388]), ref S[1389]), (J.Xn(C_324, ref S[1390]) - 20d), (J.Xn(C_324, ref S[1391]) + 20d)), 0d, clamp_23(J.Zn(J.Get(a_322, N.pos, ref S[1392]), ref S[1393]), (J.Zn(C_324, ref S[1394]) - 18d), (J.Zn(C_324, ref S[1395]) - 6d)));
_ = M_audio.sfx_20((Val)("ember"), default(Val));
_ = M_audio.sfx_20((Val)("growl"), default(Val));
_ = J.M(G_323, N.shake, ref S[1396], 0.5d);
_ = M_input.rumble_8(0.7d, 0.7d, 300d);
_ = M_fx.burst_22(J.Get(a_322, N.pos, ref S[1397]), J.O(L13, 60d, 16752704d, 9d, 0.8d, 0.7d));
_ = J.M(self, N.say, ref S[1398], "fist");
_ = J.M(J.Get(G_323, N.ui, ref S[1399]), N.objective, ref S[1400], "Ride the hot air up to her crown", 9d);
return default(Val);
}
public static Val Giant_40_tear(Val self, Val i_325) { Val G_326 = J.Get(self, N.G, ref S[1401]);
Val pl_327 = J.Get(G_326, N.player, ref S[1402]);
Val q_328 = J.GetK(J.Get(self, N.gems, ref S[1403]), i_325);
_ = J.M(J.Get(q_328, N.o, ref S[1404]), N.getWorldPosition, ref S[1405], v_19);
_ = J.Set(q_328, N.on, ref S[1406], false);
_ = J.Set(J.Get(q_328, N.o, ref S[1408]), N.visible, ref S[1409], false);
_ = J.M(self, N.take, ref S[1410], i_325);
_ = J.M(G_326, N.hitStop, ref S[1411], 0.18d);
_ = J.M(G_326, N.slowMo, ref S[1412], 0.7d);
_ = J.M(G_326, N.shake, ref S[1413], 0.8d);
_ = M_input.rumble_8(1d, 1d, 600d);
_ = J.M(J.Get(G_326, N.ui, ref S[1414]), N.flash, ref S[1415], 0.3d, "#fff0c0");
_ = M_fx.burst_22(v_19, J.O(L13, 120d, 16767370d, 16d, 1.2d, 0.8d));
_ = M_audio.sfx_20((Val)("growl"), default(Val));
_ = J.Set(self, N.reel, ref S[1416], 2.6d);
{ Arr t97 = J.It(J.Get(self, N.arms, ref S[1417])); for (int it97 = 0; it97 < t97.n; it97++) { Val a_332 = t97.a[it97];
{ if (J.T(J.Get(a_332, N.held, ref S[1418]))) { if (J.T(J.Get(a_332, N.stone, ref S[1419]))) { _ = J.Set(J.Get(a_332, N.stone, ref S[1423]), N.life, ref S[1424], Lib.Min(J.Gn(J.Get(a_332, N.stone, ref S[1421]), N.life, ref S[1422]), 0.01d));
}
_ = J.M(a_332, N.release, ref S[1425], true);
}
} } }
double x_329 = (J.Xn(J.Get(self, N.c, ref S[1426]), ref S[1427]) - J.Xn(J.Get(pl_327, N.pos, ref S[1428]), ref S[1429]));
double z_330 = ((J.Zn(J.Get(self, N.c, ref S[1430]), ref S[1431]) + 6d) - J.Zn(J.Get(pl_327, N.pos, ref S[1432]), ref S[1433]));
double d_331 = (J.T(out double t99, Lib.Hypot(x_329, z_330)) ? t99 : 1d);
_ = J.M((Val)M_land.Land_6, N.fling, ref S[1434], pl_327, ((x_329 / d_331) * 17d), 15d, ((z_330 / d_331) * 17d));
_ = J.Set(pl_327, N.flingV, ref S[1435], 17d);
_ = J.Set(pl_327, N.yaw, ref S[1436], Lib.Atan2(x_329, z_330));
_ = J.Set(pl_327, N.iframes, ref S[1437], 1.5d);
return default(Val);
}
public static Val Giant_40_take(Val self, Val i_333) { Val G_334 = J.Get(self, N.G, ref S[1438]);
if (J.T(J.Get(self, N.all, ref S[1439]))) { _ = J.M(J.Get(self, N.all, ref S[1440]), N.won, ref S[1441], J.Get(J.Get(self, N.hd, ref S[1442]), N.position, ref S[1443]));
return default(Val);
}
_ = J.Set(self, N.carry, ref S[1444], J.O(L21, i_333));
_ = J.Set(self, N.drop, ref S[1445], Val.Null);
_ = J.Set(J.Get(self, N.piece, ref S[1447]), N.visible, ref S[1448], true);
_ = M_audio.sfx_20((Val)("wisp"), default(Val));
_ = M_audio.sfx_20((Val)("chime"), default(Val));
_ = J.Set(self, N.gap, ref S[1449], 3d);
_ = J.M(self, N.say, ref S[1450], "got");
_ = J.M(J.Get(G_334, N.ui, ref S[1451]), N.objective, ref S[1452], "Slam it into a hole in the shell", 9d);
return default(Val);
}
public static Val Giant_40_slot(Val self, Val p_335) { Val b_336 = Val.Null;
double bd_337 = 6.2d;
{ Arr t101 = J.It(J.Get(self, N.holes, ref S[1453])); for (int it101 = 0; it101 < t101.n; it101++) { Val h_338 = t101.a[it101];
{ if (!J.T(J.Get(h_338, N.on, ref S[1454]))) { double d_339 = Lib.Hypot((J.Xn(p_335, ref S[1455]) - J.Xn(J.Get(h_338, N.p, ref S[1456]), ref S[1457])), (J.Zn(p_335, ref S[1458]) - J.Zn(J.Get(h_338, N.p, ref S[1459]), ref S[1460])));
if (((d_339 < bd_337) && (Math.Abs((J.Yn(p_335, ref S[1464]) - J.Yn(J.Get(h_338, N.p, ref S[1465]), ref S[1466]))) < 4d))) { _ = (bd_337 = d_339);
_ = (b_336 = h_338);
}
}
} } }
return b_336;
}
public static Val Giant_40_home(Val self, Val h_340) { Val G_341 = J.Get(self, N.G, ref S[1467]);
Val pl_342 = J.Get(G_341, N.player, ref S[1468]);
Val S_343 = J.Get(self, N.S, ref S[1469]);
_ = J.M((J.T(out Val t102, J.Get(S_343, N.gone, ref S[1470])) ? t102 : (Val)J.Set(S_343, N.gone, ref S[1471], J.A())), N.push, ref S[1472], J.Get(J.Get(self, N.carry, ref S[1473]), N.i, ref S[1474]));
_ = J.Set(self, N.carry, ref S[1475], Val.Null);
_ = J.Set(J.Get(self, N.piece, ref S[1477]), N.visible, ref S[1478], false);
_ = J.Set(h_340, N.on, ref S[1479], true);
_ = J.Set(J.Get(h_340, N.seat, ref S[1481]), N.visible, ref S[1482], true);
_ = (J.N(J.Set(S_343, N.n, ref S[1484], J.N(J.Get(S_343, N.n, ref S[1483])) + 1d)) - 1d);
_ = M_audio.sfx_20((Val)("heart"), default(Val));
_ = M_audio.sfx_20((Val)("thunder"), default(Val));
_ = M_audio.sfx_20((Val)("brazier"), default(Val));
_ = J.M(G_341, N.hitStop, ref S[1485], 0.2d);
_ = J.M(G_341, N.slowMo, ref S[1486], 0.6d);
_ = J.M(G_341, N.shake, ref S[1487], 1d);
_ = M_input.rumble_8(1d, 1d, 900d);
_ = J.M(J.Get(G_341, N.ui, ref S[1488]), N.flash, ref S[1489], 0.4d, "#ffe0a0");
{ double i_344 = 0d;
for (; (i_344 < 26d); i_344++) { { double a_345 = ((i_344 / 26d) * TAU_22);
_ = M_fx.burst_22(J.M(v_19, N.set, ref S[1490], (J.Xn(J.Get(h_340, N.p, ref S[1491]), ref S[1492]) + (Lib.Cos(a_345) * 4d)), (J.Yn(J.Get(h_340, N.p, ref S[1493]), ref S[1494]) + 0.5d), (J.Zn(J.Get(h_340, N.p, ref S[1495]), ref S[1496]) + (Lib.Sin(a_345) * 4d))), J.O(L14, 7d, (J.T((i_344 % 2d)) ? 16756800d : 16770720d), 9d, 1.2d, 0.7d, 8d));
} } }
_ = J.Set(pl_342, N.hp, ref S[1499], Lib.Min(J.Gn(pl_342, N.maxHp, ref S[1497]), (J.Gn(pl_342, N.hp, ref S[1498]) + 2d)));
if ((J.N(J.M(J.Get(pl_342, N.pos, ref S[1503]), N.distanceTo, ref S[1504], J.Get(h_340, N.p, ref S[1505]))) < 6d)) { _ = J.M((Val)M_land.Land_6, N.fling, ref S[1506], pl_342, 0d, 14d, 0d);
}
{ Arr t105 = J.It(J.Get(self, N.arms, ref S[1507])); for (int it105 = 0; it105 < t105.n; it105++) { Val a_346 = t105.a[it105];
{ if ((!J.T(J.Get(a_346, N.held, ref S[1508])) && !J.Eq(J.Get(a_346, N.mode, ref S[1509]), (Val)("gone")))) { _ = J.M(a_346, N.set, ref S[1510], "idle");
}
} } }
_ = J.Set(self, N.reel, ref S[1511], 3d);
_ = J.Set(self, N.gap, ref S[1512], 4.5d);
_ = J.Set(self, N.turn, ref S[1513], 0d);
_ = J.M(G_341, N.save, ref S[1514]);
_ = J.M(J.Get(G_341, N.ui, ref S[1515]), N.objective, ref S[1516], string.Concat("Pieces home &nbsp; ", J.S(J.Get(S_343, N.n, ref S[1517])), " / ", J.S(NEED_29)), 6d);
if ((J.N(J.Get(S_343, N.n, ref S[1519])) >= NEED_29)) { _ = J.Set(self, N.wonT, ref S[1520], 0d);
}
return default(Val);
}
public static Val Giant_40_fireAt(Val self, Val pos_347) { if (!J.T(J.Get(self, N.here, ref S[1521]))) { return (Val)(false);
}
{ Arr t106 = J.It(J.Get(self, N.arms, ref S[1522])); for (int it106 = 0; it106 < t106.n; it106++) { Val a_348 = t106.a[it106];
{ double d_349 = J.N(J.M(pos_347, N.distanceTo, ref S[1523], J.Get(a_348, N.pos, ref S[1524])));
if ((J.Eq(J.Get(a_348, N.mode, ref S[1525]), (Val)("reach")) && (d_349 < 7.5d))) { _ = J.M(self, N.fill, ref S[1526], a_348);
return (Val)(true);
}
if ((J.Eq(J.Get(a_348, N.mode, ref S[1527]), (Val)("ice")) && (d_349 < 9d))) { _ = (J.N(J.Set(a_348, N.cracks, ref S[1529], J.N(J.Get(a_348, N.cracks, ref S[1528])) + 1d)) - 1d);
_ = M_audio.sfx_20((Val)("ice"), default(Val));
_ = M_fx.burst_22(pos_347, J.O(L13, 24d, 14677759d, 7d, 0.6d, 0.5d));
_ = J.Set(a_348, N.shake, ref S[1530], 0.6d);
if ((J.N(J.Get(a_348, N.cracks, ref S[1532])) >= 4d)) { _ = J.M(self, N.shatter, ref S[1533], a_348);
}
return (Val)(true);
}
} } }
return (Val)(false);
}
public static Val Giant_40_waterAt(Val self, Val pos_350, Val r_351) { if (!J.T(J.Get(self, N.here, ref S[1534]))) { return (Val)(false);
}
bool hit_352 = false;
{ Arr t107 = J.It(J.Get(self, N.arms, ref S[1535])); for (int it107 = 0; it107 < t107.n; it107++) { Val a_353 = t107.a[it107];
{ if ((((((J.Eq(J.Get(a_353, N.mode, ref S[1536]), (Val)("wind")) || J.Eq(J.Get(a_353, N.mode, ref S[1537]), (Val)("sweep"))) && (Math.Abs((J.Xn(pos_350, ref S[1541]) - J.Xn(J.Get(a_353, N.pos, ref S[1542]), ref S[1543]))) < J.N(J.Add((Val)(8d), r_351)))) && ((J.Zn(pos_350, ref S[1547]) - J.Zn(J.Get(a_353, N.pos, ref S[1548]), ref S[1549])) > ((-9d) - J.N(r_351)))) && ((J.Zn(pos_350, ref S[1553]) - J.Zn(J.Get(a_353, N.pos, ref S[1554]), ref S[1555])) < J.N(J.Add((Val)(18d), r_351)))) && (Math.Abs((J.Yn(pos_350, ref S[1559]) - J.Yn(J.Get(a_353, N.pos, ref S[1560]), ref S[1561]))) < 8d))) { _ = J.Set(a_353, N.wet, ref S[1562], 7d);
_ = (hit_352 = true);
_ = M_fx.burst_22(J.Get(a_353, N.pos, ref S[1563]), J.O(L14, 60d, 10476799d, 9d, 0.7d, 0.6d, 2d));
_ = M_audio.sfx_20((Val)("splash"), default(Val));
}
} } }
return (Val)(hit_352);
}
public static Val Giant_40_gust(Val self, Val pl_354, Val f_355) { if (!J.T(J.Get(self, N.here, ref S[1564]))) { return default(Val);
}
{ Arr t108 = J.It(J.Get(self, N.arms, ref S[1565])); for (int it108 = 0; it108 < t108.n; it108++) { Val a_356 = t108.a[it108];
{ if ((J.N(J.Get(a_356, N.wet, ref S[1567])) > 0d)) { double x_357 = (J.Xn(J.Get(a_356, N.pos, ref S[1568]), ref S[1569]) - J.Xn(J.Get(pl_354, N.pos, ref S[1570]), ref S[1571]));
double z_358 = ((J.Zn(J.Get(a_356, N.pos, ref S[1572]), ref S[1573]) + 4d) - J.Zn(J.Get(pl_354, N.pos, ref S[1574]), ref S[1575]));
double d_359 = (J.T(out double t109, Lib.Hypot(x_357, z_358)) ? t109 : 1d);
if (((d_359 < 26d) && ((d_359 < 9d) || ((((x_357 * J.Xn(f_355, ref S[1578])) + (z_358 * J.Zn(f_355, ref S[1579]))) / d_359) > 0.35d)))) { _ = J.M(self, N.freeze, ref S[1580], a_356);
}
}
} } }
return default(Val);
}
public static Val Giant_40_pound(Val self, Val p_360, Val r_361) { if (!J.T(J.Get(self, N.here, ref S[1581]))) { return default(Val);
}
{ Arr t110 = J.It(J.Get(self, N.arms, ref S[1582])); for (int it110 = 0; it110 < t110.n; it110++) { Val a_362 = t110.a[it110];
{ if ((J.Eq(J.Get(a_362, N.mode, ref S[1583]), (Val)("ice")) && (J.T(J.M(a_362, N.on, ref S[1584], p_360)) || (Lib.Hypot((J.Xn(p_360, ref S[1591]) - J.Xn(J.Get(a_362, N.pos, ref S[1592]), ref S[1593])), (J.Zn(p_360, ref S[1594]) - J.Zn(J.Get(a_362, N.pos, ref S[1595]), ref S[1596]))) < J.N(J.Add((Val)(9d), r_361)))))) { _ = J.M(self, N.shatter, ref S[1597], a_362);
return default(Val);
}
} } }
if (J.T(J.Get(self, N.carry, ref S[1598]))) { Val h_363 = J.M(self, N.slot, ref S[1599], p_360);
if (J.T(h_363)) { _ = J.M(self, N.home, ref S[1600], h_363);
}
}
return default(Val);
}
public static Val Giant_40_solidHit(Val self, Val pos_364) { return (J.T(out Val t111, J.Get(self, N.here, ref S[1601])) ? J.M(J.Get(self, N.arms, ref S[1602]), N.some, ref S[1603], J.F1((_67, a_365) => (J.T(out Val t112, (J.T(out Val t113, (J.T(out Val t114, (J.T(out Val t115, J.M(J.A("wind", "sweep", "ice", "reach"), N.includes, ref S[1604], J.Get(a_365, N.mode, ref S[1605]))) ? (Val)((Math.Abs((J.Xn(pos_364, ref S[1609]) - J.Xn(J.Get(a_365, N.pos, ref S[1610]), ref S[1611]))) < 7d)) : t115)) ? (Val)(((J.Zn(pos_364, ref S[1615]) - J.Zn(J.Get(a_365, N.pos, ref S[1616]), ref S[1617])) > (-8d))) : t114)) ? (Val)(((J.Zn(pos_364, ref S[1621]) - J.Zn(J.Get(a_365, N.pos, ref S[1622]), ref S[1623])) < 15d)) : t113)) ? (Val)((Math.Abs((J.Yn(pos_364, ref S[1627]) - J.Yn(J.Get(a_365, N.pos, ref S[1628]), ref S[1629]))) < 3.4d)) : t112))) : t111);
}
public static Val Giant_40_targets(Val self, Val consider_366, Val fire_367, Val water_368) { if (!J.T(J.Get(self, N.here, ref S[1630]))) { return default(Val);
}
{ Arr t116 = J.It(J.Get(self, N.arms, ref S[1631])); for (int it116 = 0; it116 < t116.n; it116++) { Val a_369 = t116.a[it116];
{ if ((J.T(fire_367) && J.Eq(J.Get(a_369, N.mode, ref S[1632]), (Val)("reach")))) { _ = J.C(consider_366, J.M(J.Get(a_369, N.pos, ref S[1633]), N.clone, ref S[1634]), 0.9d);
}
if ((J.T(fire_367) && J.Eq(J.Get(a_369, N.mode, ref S[1635]), (Val)("ice")))) { _ = J.C(consider_366, J.M(J.Get(a_369, N.pos, ref S[1636]), N.clone, ref S[1637]), 0.3d);
}
if ((J.T(water_368) && (J.Eq(J.Get(a_369, N.mode, ref S[1638]), (Val)("wind")) || J.Eq(J.Get(a_369, N.mode, ref S[1639]), (Val)("sweep"))))) { _ = J.C(consider_366, J.M(J.M(v_19, N.set, ref S[1640], (J.Xn(J.Get(a_369, N.pos, ref S[1641]), ref S[1642]) - (J.N(J.Get(a_369, N.s, ref S[1643])) * (J.Eq(J.Get(a_369, N.mode, ref S[1644]), (Val)("sweep")) ? 9d : 0d))), (J.Yn(J.Get(a_369, N.pos, ref S[1645]), ref S[1646]) + 1d), (J.Zn(J.Get(a_369, N.pos, ref S[1647]), ref S[1648]) + 5d)), N.clone, ref S[1649]), 1d);
}
} } }
return default(Val);
}
public static Val Giant_40_terraHere(Val self, Val p_370) { if (!J.T(J.Get(self, N.here, ref S[1650]))) { return (Val)(false);
}
Val a_371 = J.M(J.Get(self, N.arms, ref S[1651]), N.find, ref S[1652], J.F1((_70, q_375) => (Val)((J.Eq(J.Get(q_375, N.mode, ref S[1653]), (Val)("rise")) && (Lib.Hypot((J.Xn(J.Get(q_375, N.spot, ref S[1660]), ref S[1661]) - J.Xn(p_370, ref S[1662])), (J.Zn(J.Get(q_375, N.spot, ref S[1663]), ref S[1664]) - J.Zn(p_370, ref S[1665]))) < 9d)))));
if (!J.T(a_371)) { return (Val)(false);
}
Val f_372 = J.M(J.Get(J.Get(self, N.G, ref S[1666]), N.player, ref S[1667]), N.facing, ref S[1668]);
double x_373 = (J.Xn(p_370, ref S[1669]) + (J.Xn(f_372, ref S[1670]) * 3.4d));
double z_374 = (J.Zn(p_370, ref S[1671]) + (J.Zn(f_372, ref S[1672]) * 3.4d));
_ = J.M(J.Get(J.Get(self, N.G, ref S[1673]), N.spells, ref S[1674]), N.stone, ref S[1675], x_373, J.M(self, N.floor, ref S[1676], x_373, z_374), z_374);
return (Val)(true);
}
public static Val Giant_40_interact(Val self, Val p_376) { Val h_377 = default(Val);
if ((!J.T(J.Get(self, N.here, ref S[1677])) || !J.T(J.Get(self, N.carry, ref S[1678])))) { return Val.Null;
}
h_377 = J.M(self, N.slot, ref S[1679], p_376);
return (J.T(h_377) ? J.O(L22, "<span class=\"btn x\">X</span> Slam it home", J.F0((_72) => J.M(self, N.home, ref S[1680], h_377))) : Val.Null);
}
public static Val Giant_40_lights(Val self) { Val B_378 = default(Val);
B_378 = self;
return J.A((Val)J.O0().Put(N.pos, J.Get(self, N.c, ref S[1681])).Put(N.top, J.Get(self, N.c, ref S[1682])).Put(N.lit, true).Put(N.grow, 1d).Getter(N.radius, J.F0((self74) => { return (Val)((24d + (J.N(J.Get(J.Get(B_378, N.S, ref S[1683]), N.n, ref S[1684])) * 12d)));
})).Put(N.kindle, J.F0((self75) => { return default(Val);
})).Put(N.update, J.F0((self76) => { return default(Val);
})).Put(N.beacon, J.O(L23, false)));
}
public static Val Giant_40_next(Val self) { return (J.T(J.Get(self, N.carry, ref S[1685])) ? J.O(L24, "Slam the piece into a hole in the shell", (J.NN(out Val t118, J.M(J.Get(self, N.holes, ref S[1686]), N.find, ref S[1687], J.F1((_78, h_379) => (Val)(!J.T(J.Get(h_379, N.on, ref S[1688])))))) ? J.Get(t118, N.p, ref S[1689]) : default(Val)), "shell") : J.O(L24, "Fill her hands, then take a piece from her crown", J.Get(self, N.c, ref S[1690]), "shell"));
}
public static Val Giant_40_restore(Val self) { return default(Val);
}
public static Val Giant_40_update(Val self, Val dt_380) { Val G_381 = J.Get(self, N.G, ref S[1691]);
Val pl_382 = J.Get(G_381, N.player, ref S[1692]);
Val p_383 = J.Get(pl_382, N.pos, ref S[1693]);
if ((!J.T(J.Get(self, N.here, ref S[1694])) || J.T(J.Get(J.Get(G_381, N.dawn, ref S[1695]), N.hush, ref S[1696])))) { if (J.T(J.Get(self, N.live, ref S[1697]))) { _ = J.Set(self, N.live, ref S[1698], false);
_ = J.Set(G_381, N.camOut, ref S[1699], 0d);
{ Arr t119 = J.It(J.Get(self, N.arms, ref S[1700])); for (int it119 = 0; it119 < t119.n; it119++) { Val a_394 = t119.a[it119];
{ _ = J.M(a_394, N.release, ref S[1701], true);
} } }
_ = J.Set(J.Get(self, N.piece, ref S[1703]), N.visible, ref S[1704], false);
_ = J.Set(J.Get(self, N.mark, ref S[1706]), N.visible, ref S[1707], false);
{ Arr t122 = J.It(J.Get(self, N.rings, ref S[1708])); for (int it122 = 0; it122 < t122.n; it122++) { Val r_395 = t122.a[it122];
{ _ = J.M(J.Get(G_381, N.scene, ref S[1709]), N.remove, ref S[1710], J.Get(r_395, N.m, ref S[1711]));
} } }
_ = J.Set(J.Get(self, N.rings, ref S[1713]), N.length, ref S[1714], 0d);
}
return default(Val);
}
if (!J.T(J.Get(self, N.live, ref S[1715]))) { _ = J.M(self, N.start, ref S[1716]);
}
_ = J.Set(self, N.t, ref S[1718], J.Add(J.Get(self, N.t, ref S[1717]), dt_380));
_ = J.Set(G_381, N.camOut, ref S[1719], 8d);
Val held_384 = J.M(J.Get(self, N.arms, ref S[1720]), N.find, ref S[1721], J.F1((_81, a_396) => J.Get(a_396, N.held, ref S[1722])));
if ((!J.T(held_384) && (J.Yn(p_383, ref S[1726]) < (J.Yn(J.Get(self, N.c, ref S[1727]), ref S[1728]) + 6d)))) { _ = J.Set(G_381, N.camUp, ref S[1729], 4.6d);
}
if ((!J.Eq(J.Get(self, N.wonT, ref S[1730]), default(Val)) && J.T(J.Get(J.Get(G_381, N.dawn, ref S[1731]), N.on, ref S[1732])))) { _ = J.Set(self, N.wonT, ref S[1734], J.Add(J.Get(self, N.wonT, ref S[1733]), dt_380));
if ((J.N(J.Get(self, N.wonT, ref S[1736])) > 2.6d)) { _ = J.Set(self, N.wonT, ref S[1737], default(Val));
_ = J.M(J.Get(G_381, N.dawn, ref S[1738]), N.begin, ref S[1739], 4d);
return default(Val);
}
} else if (!J.Eq(J.Get(self, N.wonT, ref S[1740]), default(Val))) { _ = J.Set(self, N.wonT, ref S[1742], J.Add(J.Get(self, N.wonT, ref S[1741]), dt_380));
if ((J.N(J.Get(self, N.wonT, ref S[1744])) > 5d)) { _ = J.Set(self, N.wonT, ref S[1745], default(Val));
_ = J.Set(J.Get(self, N.S, ref S[1747]), N.n, ref S[1748], 0d);
_ = J.Set(J.Get(self, N.S, ref S[1750]), N.gone, ref S[1751], J.A());
_ = J.M(G_381, N.save, ref S[1752]);
_ = J.M(self, N.start, ref S[1753]);
return default(Val);
}
} else if (((((!J.T(J.Get(self, N.calm, ref S[1754])) && !J.T(held_384)) && !J.T(J.M(J.Get(self, N.arms, ref S[1755]), N.some, ref S[1756], J.F1((_82, a_397) => J.M(J.A("rise", "fall", "wind", "sweep", "reach", "snap", "hold"), N.includes, ref S[1757], J.Get(a_397, N.mode, ref S[1758])))))) && (J.Set(self, N.gap, ref S[1766], (J.N(J.Get(self, N.gap, ref S[1763])) - (J.N(dt_380) * ((J.T(J.Get(self, N.carry, ref S[1764])) || J.T(J.Get(self, N.drop, ref S[1765]))) ? 0.55d : 1d)))) <= 0d)) && !(J.Gn(self, N.reel, ref S[1768]) > 0.6d))) { _ = J.M(self, N.strike, ref S[1769]);
}


{ Arr t126 = J.It(J.Get(self, N.arms, ref S[1770])); for (int it126 = 0; it126 < t126.n; it126++) { Val a_398 = t126.a[it126];
{ _ = J.M(self, N.arm, ref S[1771], a_398, dt_380);
} } }
_ = J.Set(self, N.reel, ref S[1773], Lib.Max(0d, ((J.T(out double t127, J.Gn(self, N.reel, ref S[1772])) ? t127 : 0d) - J.N(dt_380))));
Val H_385 = J.Get(self, N.head, ref S[1774]);
Val C_386 = J.Get(self, N.c, ref S[1775]);
double hx_387 = ((Lib.Sin((J.N(J.Get(self, N.t, ref S[1776])) * 0.4d)) * 3d) + clamp_23(((J.Xn(p_383, ref S[1777]) - J.Xn(C_386, ref S[1778])) * 0.2d), (-7d), 7d));
double hy_388 = (48d + (Lib.Sin((J.N(J.Get(self, N.t, ref S[1779])) * 0.8d)) * 1.2d));
double hz_389 = (-62d);
if (J.T(held_384)) { if (J.Eq(J.Get(held_384, N.mode, ref S[1780]), (Val)("fist"))) { _ = (hx_387 = ((J.Xn(J.Get(held_384, N.pos, ref S[1781]), ref S[1782]) - J.Xn(C_386, ref S[1783])) * 0.55d));
_ = (hy_388 = 39d);
_ = (hz_389 = (-43d));
} else { _ = (hx_387 = (J.N(J.Get(held_384, N.s, ref S[1784])) * 11d));
_ = (hy_388 = 38d);
_ = (hz_389 = (-61d));
}
}
if ((J.Gn(self, N.reel, ref S[1786]) > 0d)) { _ = (hy_388 += 7d);
_ = (hz_389 = (hz_389 - 9d));
}
double e_390 = Lib.Min(1d, (J.N(dt_380) * ((J.Gn(self, N.reel, ref S[1788]) > 0d) ? 5d : 2.2d)));
_ = J.Set(H_385, N.x, ref S[1791], (J.Xn(H_385, ref S[1789]) + ((hx_387 - J.Xn(H_385, ref S[1790])) * e_390)));
_ = J.Set(H_385, N.y, ref S[1794], (J.Yn(H_385, ref S[1792]) + ((hy_388 - J.Yn(H_385, ref S[1793])) * e_390)));
_ = J.Set(H_385, N.z, ref S[1797], (J.Zn(H_385, ref S[1795]) + ((hz_389 - J.Zn(H_385, ref S[1796])) * e_390)));
_ = J.M(J.Get(J.Get(self, N.hd, ref S[1798]), N.position, ref S[1799]), N.set, ref S[1800], (J.Xn(C_386, ref S[1801]) + J.Xn(H_385, ref S[1802])), (J.Yn(C_386, ref S[1803]) + J.Yn(H_385, ref S[1804])), (J.Zn(C_386, ref S[1805]) + J.Zn(H_385, ref S[1806])));
double yaw_391 = clamp_23(Lib.Atan2(((J.Xn(p_383, ref S[1807]) - J.Xn(C_386, ref S[1808])) - J.Xn(H_385, ref S[1809])), ((J.Zn(p_383, ref S[1810]) - J.Zn(C_386, ref S[1811])) - J.Zn(H_385, ref S[1812]))), (-0.7d), 0.7d);
double pit_392 = ((clamp_23(Lib.Atan2(((J.Yn(C_386, ref S[1813]) + J.Yn(H_385, ref S[1814])) - J.Yn(p_383, ref S[1815])), Lib.Hypot(((J.Xn(p_383, ref S[1816]) - J.Xn(C_386, ref S[1817])) - J.Xn(H_385, ref S[1818])), ((J.Zn(p_383, ref S[1819]) - J.Zn(C_386, ref S[1820])) - J.Zn(H_385, ref S[1821])))), (-0.1d), 0.75d) * 0.7d) - ((J.Gn(self, N.reel, ref S[1823]) > 0d) ? 0.7d : 0d));
_ = J.M(J.Get(J.Get(self, N.hd, ref S[1824]), N.rotation, ref S[1825]), N.set, ref S[1826], (J.Xn(J.Get(J.Get(self, N.hd, ref S[1827]), N.rotation, ref S[1828]), ref S[1829]) + ((pit_392 - J.Xn(J.Get(J.Get(self, N.hd, ref S[1830]), N.rotation, ref S[1831]), ref S[1832])) * e_390)), (J.Yn(J.Get(J.Get(self, N.hd, ref S[1833]), N.rotation, ref S[1834]), ref S[1835]) + ((yaw_391 - J.Yn(J.Get(J.Get(self, N.hd, ref S[1836]), N.rotation, ref S[1837]), ref S[1838])) * e_390)), 0d, "YXZ");
_ = J.M(J.Get(self, N.hd, ref S[1839]), N.updateMatrixWorld, ref S[1840], true);
double bl_393 = ((Lib.Sin((J.N(J.Get(self, N.t, ref S[1842])) * 0.7d)) > 0.992d) ? 0.15d : 1d);
{ Arr t128 = J.It(J.Get(self, N.eyes, ref S[1843])); for (int it128 = 0; it128 < t128.n; it128++) { Val q_399 = t128.a[it128];
{ _ = J.Set(J.Get(q_399, N.scale, ref S[1845]), N.y, ref S[1846], bl_393);
} } }
_ = J.M(J.Get(self, N.gems, ref S[1847]), N.forEach, ref S[1848], J.F2((_83, q_400, i_401) => { _ = J.Set(J.Tmp(out Val t130, J.Get(J.Get(J.Get(J.Get(q_400, N.o, ref S[1849]), N.userData, ref S[1850]), N.rock, ref S[1851]), N.rotation, ref S[1852])), N.y, ref S[1854], (J.Yn(t130, ref S[1853]) + (J.N(dt_380) * (0.4d + (J.N(i_401) * 0.03d)))));
return default(Val);
}));
_ = J.Set(J.Get(J.Get(self, N.crown, ref S[1858]), N.rotation, ref S[1859]), N.y, ref S[1860], (Lib.Sin((J.N(J.Get(self, N.t, ref S[1857])) * 0.3d)) * 0.1d));
if (((((!J.T(J.Get(self, N.carry, ref S[1861])) && !J.T(J.Get(self, N.drop, ref S[1862]))) && !J.T(J.Get(pl_382, N.frozen, ref S[1863]))) && J.Eq(J.Get(self, N.wonT, ref S[1864]), default(Val))) && !(J.T(J.Get(self, N.all, ref S[1865])) && !J.Eq(J.Get(J.Get(self, N.all, ref S[1866]), N.mode, ref S[1867]), (Val)("play"))))) { Val i_402 = J.M(self, N.near, ref S[1868], J.M(J.M(v_19, N.copy, ref S[1869], p_383), N.setY, ref S[1870], (J.Yn(p_383, ref S[1871]) + 1.4d)));
if (((J.N(i_402) >= 0d) && (J.Gn(self, N.nd, ref S[1873]) < 5d))) { _ = J.M(self, N.tear, ref S[1874], i_402);
}
_ = J.Set(J.Get(self, N.mark, ref S[1877]), N.visible, ref S[1878], ((!!J.T(held_384) && !J.Eq(J.Get(held_384, N.mode, ref S[1876]), (Val)("ice"))) && (J.N(i_402) >= 0d)));
if (J.T(J.Get(J.Get(self, N.mark, ref S[1879]), N.visible, ref S[1880]))) { _ = J.M(J.Get(J.GetK(J.Get(self, N.gems, ref S[1881]), i_402), N.o, ref S[1882]), N.getWorldPosition, ref S[1883], J.Get(J.Get(self, N.mark, ref S[1884]), N.position, ref S[1885]));
}
} else { _ = J.Set(J.Get(self, N.mark, ref S[1887]), N.visible, ref S[1888], false);
}
if (J.T(J.Get(self, N.drop, ref S[1889]))) { Val q_403 = J.Get(self, N.drop, ref S[1890]);
_ = J.Set(q_403, N.t, ref S[1892], J.Add(J.Get(q_403, N.t, ref S[1891]), dt_380));
_ = J.Set(J.Tmp(out Val t135, J.Get(q_403, N.v, ref S[1893])), N.y, ref S[1895], (J.Yn(t135, ref S[1894]) - (20d * J.N(dt_380))));
_ = J.M(J.Get(q_403, N.p, ref S[1896]), N.addScaledVector, ref S[1897], J.Get(q_403, N.v, ref S[1898]), dt_380);
Val y_404 = J.Add(J.M(self, N.floor, ref S[1899], J.X(J.Get(q_403, N.p, ref S[1900]), ref S[1901]), J.Z(J.Get(q_403, N.p, ref S[1902]), ref S[1903])), (Val)(1d));
if (((J.Yn(J.Get(q_403, N.p, ref S[1906]), ref S[1907]) < J.N(y_404)) && (J.Yn(J.Get(q_403, N.v, ref S[1910]), ref S[1911]) < 0d))) { _ = J.Set(J.Get(q_403, N.p, ref S[1913]), N.y, ref S[1914], y_404);
_ = J.Set(J.Get(q_403, N.v, ref S[1920]), N.y, ref S[1921], ((J.N(J.Get(q_403, N.n, ref S[1917])) < 3d) ? Lib.Min(11d, (Math.Abs(J.Yn(J.Get(q_403, N.v, ref S[1918]), ref S[1919])) * 0.5d)) : 0d));
double s_405 = ((J.N(J.Get(q_403, N.n, ref S[1923])) < 3d) ? Lib.Min(1d, (5d / (J.T(out double t138, Lib.Hypot(J.Xn(J.Get(q_403, N.v, ref S[1924]), ref S[1925]), J.Zn(J.Get(q_403, N.v, ref S[1926]), ref S[1927]))) ? t138 : 1d))) : 0d);
_ = J.Set(J.Tmp(out Val t139, J.Get(q_403, N.v, ref S[1928])), N.x, ref S[1930], (J.Xn(t139, ref S[1929]) * s_405));
_ = J.Set(J.Tmp(out Val t140, J.Get(q_403, N.v, ref S[1931])), N.z, ref S[1933], (J.Zn(t140, ref S[1932]) * s_405));
if (((J.N(J.Set(q_403, N.n, ref S[1937], J.N(J.Get(q_403, N.n, ref S[1936])) + 1d)) - 1d) < 3d)) { _ = M_audio.sfx_20((Val)("clang"), default(Val));
_ = M_fx.burst_22(J.Get(q_403, N.p, ref S[1938]), J.O(L13, 14d, 16767370d, 5d, 0.6d, 0.5d));
}
}
_ = J.Set(J.Get(self, N.piece, ref S[1940]), N.visible, ref S[1941], true);
_ = J.M(J.Get(J.Get(self, N.piece, ref S[1942]), N.position, ref S[1943]), N.copy, ref S[1944], J.Get(q_403, N.p, ref S[1945]));
_ = J.M(J.Get(J.Get(self, N.piece, ref S[1946]), N.scale, ref S[1947]), N.setScalar, ref S[1948], 1.5d);
_ = J.Set(J.Get(self, N.mark, ref S[1950]), N.visible, ref S[1951], true);
_ = J.M(J.Get(J.Get(self, N.mark, ref S[1952]), N.position, ref S[1953]), N.copy, ref S[1954], J.Get(q_403, N.p, ref S[1955]));
if (((J.N(J.Get(q_403, N.t, ref S[1957])) > 1d) && (J.N(J.M(J.Get(q_403, N.p, ref S[1963]), N.distanceTo, ref S[1964], J.M(J.M(v_19, N.copy, ref S[1965], p_383), N.setY, ref S[1966], (J.Yn(p_383, ref S[1967]) + 1d)))) < 3d))) { _ = M_fx.burst_22(J.Get(q_403, N.p, ref S[1968]), J.O(L13, 40d, 16767370d, 8d, 0.8d, 0.6d));
_ = J.M(self, N.take, ref S[1969], J.Get(q_403, N.i, ref S[1970]));
} else if ((J.N(J.Get(q_403, N.t, ref S[1972])) > 11d)) { _ = J.Set(J.GetK(J.Get(self, N.gems, ref S[1975]), J.Get(q_403, N.i, ref S[1976])), N.on, ref S[1977], true);
_ = J.Set(J.Get(J.GetK(J.Get(self, N.gems, ref S[1981]), J.Get(q_403, N.i, ref S[1982])), N.o, ref S[1983]), N.visible, ref S[1984], true);
_ = J.Set(self, N.drop, ref S[1985], Val.Null);
_ = J.Set(J.Get(self, N.piece, ref S[1987]), N.visible, ref S[1988], false);
_ = M_audio.sfx_20((Val)("growl"), default(Val));
_ = J.M(J.Get(G_381, N.ui, ref S[1989]), N.hint, ref S[1990], "She's picked it up again. Freeze the other hand!", 4d);
}

}
if (J.T(J.Get(self, N.carry, ref S[1991]))) { _ = J.M(J.Get(J.Get(self, N.piece, ref S[1992]), N.position, ref S[1993]), N.set, ref S[1994], (J.Xn(p_383, ref S[1995]) - (J.Xn(J.Get(pl_382, N.vel, ref S[1996]), ref S[1997]) * 0.03d)), ((J.Yn(p_383, ref S[1998]) + 2.9d) + (Lib.Sin((J.N(J.Get(self, N.t, ref S[1999])) * 4d)) * 0.08d)), (J.Zn(p_383, ref S[2000]) - (J.Zn(J.Get(pl_382, N.vel, ref S[2001]), ref S[2002]) * 0.03d)));
_ = J.M(J.Get(J.Get(self, N.piece, ref S[2003]), N.scale, ref S[2004]), N.setScalar, ref S[2005], 1.15d);
if ((Lib.Random() < (J.N(dt_380) * 30d))) { _ = M_fx.spawn_19(J.Get(J.Get(self, N.piece, ref S[2006]), N.position, ref S[2007]), J.O(L0, ((Lib.Random() - 0.5d) * 2d), 0.5d, ((Lib.Random() - 0.5d) * 2d)), J.O(L20, 16767370d, 0.9d, 0.4d));
}
}
_ = J.Set(J.Tmp(out Val t146, J.Get(J.Get(J.Get(J.Get(self, N.piece, ref S[2008]), N.userData, ref S[2009]), N.rock, ref S[2010]), N.rotation, ref S[2011])), N.y, ref S[2013], (J.Yn(t146, ref S[2012]) + (J.N(dt_380) * 2d)));
{ Arr t147 = J.It(J.Get(self, N.holes, ref S[2014])); for (int it147 = 0; it147 < t147.n; it147++) { Val h_406 = t147.a[it147];
{ _ = J.Set(J.Get(h_406, N.beam, ref S[2018]), N.visible, ref S[2019], (!J.T(J.Get(h_406, N.on, ref S[2016])) && !!J.T(J.Get(self, N.carry, ref S[2017]))));
_ = J.Set(h_406, N.heat, ref S[2023], J.Add(J.Get(h_406, N.heat, ref S[2020]), (Val)((((J.T(J.Get(h_406, N.on, ref S[2021])) ? 1d : 0d) - J.N(J.Get(h_406, N.heat, ref S[2022]))) * Lib.Min(1d, (J.N(dt_380) * 1.4d))))));
double b_407 = (0.9d + (0.1d * Lib.Sin(((J.N(J.Get(self, N.t, ref S[2024])) * 2d) + J.Xn(J.Get(h_406, N.p, ref S[2025]), ref S[2026])))));
_ = J.M(J.Get(J.Get(h_406, N.mat, ref S[2027]), N.color, ref S[2028]), N.setRGB, ref S[2029], (0.12d + ((J.N(J.Get(h_406, N.heat, ref S[2030])) * 1.1d) * b_407)), (0.02d + ((J.N(J.Get(h_406, N.heat, ref S[2031])) * 0.5d) * b_407)), (0.01d + (J.N(J.Get(h_406, N.heat, ref S[2032])) * 0.1d)));
_ = J.M(J.Get(J.Get(J.Get(h_406, N.pit, ref S[2033]), N.material, ref S[2034]), N.color, ref S[2035]), N.setRGB, ref S[2036], (0.05d + (J.N(J.Get(h_406, N.heat, ref S[2037])) * 1.1d)), (0.02d + (J.N(J.Get(h_406, N.heat, ref S[2038])) * 0.6d)), (0.01d + (J.N(J.Get(h_406, N.heat, ref S[2039])) * 0.15d)));
if (J.T(J.Get(h_406, N.on, ref S[2040]))) { _ = J.Set(J.Tmp(out Val t150, J.Get(J.Get(J.Get(J.Get(h_406, N.seat, ref S[2041]), N.userData, ref S[2042]), N.rock, ref S[2043]), N.rotation, ref S[2044])), N.y, ref S[2046], (J.Yn(t150, ref S[2045]) + (J.N(dt_380) * 0.6d)));
}
} } }
{ double i_408 = (J.Len(J.Get(self, N.rings, ref S[2047])) - 1d);
for (; (i_408 >= 0d); i_408--) { { Val r_409 = J.At(J.Get(self, N.rings, ref S[2048]), i_408);
_ = J.Set(r_409, N.r, ref S[2050], (J.Gn(r_409, N.r, ref S[2049]) + (J.N(dt_380) * 17d)));
_ = J.M(J.Get(J.Get(r_409, N.m, ref S[2051]), N.scale, ref S[2052]), N.setScalar, ref S[2053], J.Get(r_409, N.r, ref S[2054]));
double d_410 = Lib.Hypot((J.Xn(p_383, ref S[2055]) - J.Xn(J.Get(J.Get(r_409, N.m, ref S[2056]), N.position, ref S[2057]), ref S[2058])), (J.Zn(p_383, ref S[2059]) - J.Zn(J.Get(J.Get(r_409, N.m, ref S[2060]), N.position, ref S[2061]), ref S[2062])));
if (((!J.T(J.Get(r_409, N.hit, ref S[2063])) && (Math.Abs((d_410 - J.Gn(r_409, N.r, ref S[2065]))) < 0.9d)) && (J.Yn(p_383, ref S[2070]) < (J.Yn(J.Get(J.Get(r_409, N.m, ref S[2071]), N.position, ref S[2072]), ref S[2073]) + 0.7d)))) { _ = J.Set(r_409, N.hit, ref S[2074], true);
_ = J.M(self, N.hit, ref S[2075], J.X(J.Get(J.Get(r_409, N.m, ref S[2076]), N.position, ref S[2077]), ref S[2078]), J.Z(J.Get(J.Get(r_409, N.m, ref S[2079]), N.position, ref S[2080]), ref S[2081]));
}
if ((J.Gn(r_409, N.r, ref S[2083]) > 27d)) { _ = J.M(J.Get(G_381, N.scene, ref S[2084]), N.remove, ref S[2085], J.Get(r_409, N.m, ref S[2086]));
_ = J.M(J.Get(self, N.rings, ref S[2087]), N.splice, ref S[2088], i_408, 1d);
}
} } }
{ Arr t151 = J.It(J.Get(self, N.bits, ref S[2089])); for (int it151 = 0; it151 < t151.n; it151++) { Val q_411 = t151.a[it151];
{ if (J.T(J.Get(J.Get(q_411, N.m, ref S[2090]), N.visible, ref S[2091]))) { _ = J.Set(q_411, N.t, ref S[2093], J.Add(J.Get(q_411, N.t, ref S[2092]), dt_380));
_ = J.Set(J.Tmp(out Val t152, J.Get(q_411, N.vel, ref S[2094])), N.y, ref S[2096], (J.Yn(t152, ref S[2095]) - (26d * J.N(dt_380))));
_ = J.M(J.Get(J.Get(q_411, N.m, ref S[2097]), N.position, ref S[2098]), N.addScaledVector, ref S[2099], J.Get(q_411, N.vel, ref S[2100]), dt_380);
_ = J.Set(J.Tmp(out Val t153, J.Get(J.Get(q_411, N.m, ref S[2101]), N.rotation, ref S[2102])), N.x, ref S[2104], (J.Xn(t153, ref S[2103]) + (J.N(dt_380) * 5d)));
_ = J.Set(J.Tmp(out Val t154, J.Get(J.Get(q_411, N.m, ref S[2105]), N.rotation, ref S[2106])), N.z, ref S[2108], (J.Zn(t154, ref S[2107]) + (J.N(dt_380) * 3d)));
double y_412 = M_world.groundAt_145(J.Xn(J.Get(J.Get(q_411, N.m, ref S[2109]), N.position, ref S[2110]), ref S[2111]), J.Zn(J.Get(J.Get(q_411, N.m, ref S[2112]), N.position, ref S[2113]), ref S[2114]), (J.Yn(J.Get(J.Get(q_411, N.m, ref S[2115]), N.position, ref S[2116]), ref S[2117]) + 1.5d));
if (((y_412 > (J.Yn(J.Get(J.Get(q_411, N.m, ref S[2121]), N.position, ref S[2122]), ref S[2123]) - 0.5d)) && (J.Yn(J.Get(q_411, N.vel, ref S[2126]), ref S[2127]) < 0d))) { _ = J.Set(J.Tmp(out Val t155, J.Get(q_411, N.vel, ref S[2128])), N.y, ref S[2130], (J.Yn(t155, ref S[2129]) * (-0.3d)));
_ = J.Set(J.Tmp(out Val t156, J.Get(q_411, N.vel, ref S[2131])), N.x, ref S[2133], (J.Xn(t156, ref S[2132]) * 0.6d));
_ = J.Set(J.Tmp(out Val t157, J.Get(q_411, N.vel, ref S[2134])), N.z, ref S[2136], (J.Zn(t157, ref S[2135]) * 0.6d));
_ = J.Set(J.Get(J.Get(q_411, N.m, ref S[2139]), N.position, ref S[2140]), N.y, ref S[2141], (y_412 + 0.5d));
}
if ((J.N(J.Get(q_411, N.t, ref S[2143])) > 2.4d)) { _ = J.M(J.Get(J.Get(q_411, N.m, ref S[2144]), N.scale, ref S[2145]), N.multiplyScalar, ref S[2146], (1d - Lib.Min(1d, (J.N(dt_380) * 4d))));
if ((J.N(J.Get(q_411, N.t, ref S[2148])) > 3.4d)) { _ = J.Set(J.Get(q_411, N.m, ref S[2150]), N.visible, ref S[2151], false);
}
}
}
} } }
return default(Val);
}
public static double clamp_23(double x_42, double a_43, double b_44) => Lib.Max(a_43, Lib.Min(b_44, x_42));
public static double wrap_24(double a_45) => Lib.Atan2(Lib.Sin(a_45), Lib.Cos(a_45));
public static double ease_25(Val k_46) => ((J.N(k_46) * J.N(k_46)) * (3d - (2d * J.N(k_46))));
public static Val handShape_37(Val add_47, Val par_48, Val mat_49, Val s_50) { Val h_51 = (Val)new Three.Group();
Val fs_52 = J.A();
_ = J.M(par_48, N.add, ref S[2152], h_51);
_ = J.C(add_47, M_beasts.egg_8(5.6d, PALM_35, 6.6d, J.F1((_88, q_55) => { double x_56 = J.Xn(q_55, ref S[2153]);
_ = J.Set(q_55, N.x, ref S[2156], (J.Xn(q_55, ref S[2154]) * (0.86d + (J.Zn(q_55, ref S[2155]) * 0.024d))));
_ = J.Set(q_55, N.y, ref S[2161], (J.Yn(q_55, ref S[2157]) + (((Lib.Cos((x_56 * 1.05d)) * 0.16d) * ((J.Yn(q_55, ref S[2159]) > 0d) ? 1d : 0d)) * clamp_23((J.Zn(q_55, ref S[2160]) / 5d), 0d, 1d))));
return default(Val);
}), 34d, 3d), h_51, mat_49);
{ double i_57 = 0d;
for (; (i_57 < 4d); i_57++) { { double x_58 = ((i_57 - 1.5d) * 2.75d);
Val L_59 = J.At(J.A(5.2d, 5.9d, 5.6d, 4.4d), ((J.N(s_50) > 0d) ? i_57 : (3d - i_57)));
double r_60 = 1.28d;
Val a_61 = (Val)new Three.Group();
Val b_62 = (Val)new Three.Group();
Val c_63 = (Val)new Three.Group();
_ = J.M(J.Get(a_61, N.position, ref S[2162]), N.set, ref S[2163], x_58, 0.1d, 5.4d);
_ = J.Set(J.Get(b_62, N.position, ref S[2165]), N.z, ref S[2166], L_59);
_ = J.Set(J.Get(c_63, N.position, ref S[2168]), N.z, ref S[2169], (J.N(L_59) * 0.72d));
_ = J.M(h_51, N.add, ref S[2170], a_61);
_ = J.M(a_61, N.add, ref S[2171], b_62);
_ = J.M(b_62, N.add, ref S[2172], c_63);
_ = J.Set(J.Get(a_61, N.rotation, ref S[2174]), N.y, ref S[2175], (x_58 * 0.03d));
_ = J.C(add_47, M_beasts.tube_10(J.A(J.A(0d, (-0.1d), (-2d)), J.A(0d, 0.1d, (J.N(L_59) * 0.45d)), J.A(0d, 0d, J.Add(L_59, (Val)(0.7d)))), J.A((r_60 * 1.02d), (r_60 * 0.84d), (r_60 * 0.93d), (r_60 * 0.9d)), 14d, 26d, default(Val)), a_61, mat_49);
_ = J.C(add_47, M_beasts.tube_10(J.A(J.A(0d, 0d, (-0.7d)), J.A(0d, 0.06d, (J.N(L_59) * 0.36d)), J.A(0d, 0d, ((J.N(L_59) * 0.72d) + 0.6d))), J.A((r_60 * 0.92d), (r_60 * 0.76d), (r_60 * 0.82d), (r_60 * 0.78d)), 14d, 24d, default(Val)), b_62, mat_49);
_ = J.C(add_47, M_beasts.tube_10(J.A(J.A(0d, 0d, (-0.6d)), J.A(0d, 0.04d, (J.N(L_59) * 0.3d)), J.A(0d, (-0.12d), (J.N(L_59) * 0.62d))), J.A((r_60 * 0.8d), (r_60 * 0.7d), (r_60 * 0.66d), (r_60 * 0.56d)), 14d, 18d, default(Val)), c_63, mat_49);
_ = J.M(fs_52, N.push, ref S[2176], J.O(L25, a_61, b_62, c_63));
} } }
Val a_53 = (Val)new Three.Group();
Val b_54 = (Val)new Three.Group();
_ = J.M(J.Get(a_53, N.position, ref S[2177]), N.set, ref S[2178], ((-J.N(s_50)) * 4.4d), (-0.2d), (-1.6d));
_ = J.Set(J.Get(b_54, N.position, ref S[2180]), N.z, ref S[2181], 4.6d);
_ = J.M(h_51, N.add, ref S[2182], a_53);
_ = J.M(a_53, N.add, ref S[2183], b_54);
_ = J.C(add_47, M_beasts.tube_10(J.A(J.A(0d, 0d, (-2.4d)), J.A(0d, 0.1d, 2.2d), J.A(0d, 0d, 5.3d)), J.A(2.1d, 1.5d, 1.28d, 1.2d), 14d, 26d, default(Val)), a_53, mat_49);
_ = J.C(add_47, M_beasts.tube_10(J.A(J.A(0d, 0d, (-0.7d)), J.A(0d, 0.05d, 1.8d), J.A(0d, (-0.1d), 3.8d)), J.A(1.22d, 1d, 0.92d, 0.74d), 14d, 18d, default(Val)), b_54, mat_49);
return J.O(L26, h_51, fs_52, J.O(L27, a_53, b_54), s_50);
}
public static Val curlHand_38(Val H_64, double c_65, Val t_66, Val open_67) { _ = J.M(J.Get(H_64, N.f, ref S[2184]), N.forEach, ref S[2185], J.F2((_90, q_69, i_70) => { double k_71 = (c_65 * (1d - J.N((J.T(open_67) ? J.GetK(open_67, i_70) : (Val)(0d)))));
double e_72 = ((Lib.Sin(J.N(J.Add((Val)(((J.N(t_66) * 1.6d) + (J.N(i_70) * 0.9d))), J.Get(H_64, N.s, ref S[2186])))) * 0.05d) * (1d - k_71));
_ = J.Set(J.Get(J.Get(q_69, N.a, ref S[2189]), N.rotation, ref S[2190]), N.x, ref S[2191], ((k_71 * 1.35d) + e_72));
_ = J.Set(J.Get(J.Get(q_69, N.b, ref S[2194]), N.rotation, ref S[2195]), N.x, ref S[2196], ((k_71 * 1.65d) + e_72));
_ = J.Set(J.Get(J.Get(q_69, N.c, ref S[2199]), N.rotation, ref S[2200]), N.x, ref S[2201], ((k_71 * 1.1d) + e_72));
return default(Val);
}));
double k_68 = (c_65 * (1d - J.N((J.T(open_67) ? J.At(open_67, 4d) : (Val)(0d)))));
_ = J.M(J.Get(J.Get(J.Get(H_64, N.th, ref S[2202]), N.a, ref S[2203]), N.rotation, ref S[2204]), N.set, ref S[2205], (0.25d + (k_68 * 0.5d)), ((-J.N(J.Get(H_64, N.s, ref S[2206]))) * (0.95d - (k_68 * 1.25d))), 0d, "YXZ");
_ = J.M(J.Get(J.Get(J.Get(H_64, N.th, ref S[2207]), N.b, ref S[2208]), N.rotation, ref S[2209]), N.set, ref S[2210], (k_68 * 0.5d), ((J.N(J.Get(H_64, N.s, ref S[2211])) * k_68) * 0.8d), 0d, "YXZ");
return default(Val);
}
public static bool m2_41(Val l_413) => !J.Eq(J.Get(J.Get(l_413, N.m, ref S[2212]), N.parent, ref S[2213]), Val.Null);
}
}
