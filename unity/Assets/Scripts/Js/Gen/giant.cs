// Written by unity/tools/translate from src/giant.js. Do not edit: change the browser game and run the tool again.
#pragma warning disable
using System;
using Unity.IL2CPP.CompilerServices;

namespace Wisp.Js {
[Il2CppSetOption(Option.NullChecks, false), Il2CppSetOption(Option.ArrayBoundsChecks, false)]
public static class M_giant {
static readonly Site[] S = new Site[2119];
static readonly Lit L0 = new Lit(N.x, N.y, N.z);
static readonly Lit L1 = new Lit(N.slam, N.stuck, N.sweep, N.ice, N.grab, N.fist, N.learned, N.got);
static readonly Lit L2 = new Lit(N.a, N.b, N.c);
static readonly Lit L3 = new Lit(N.a, N.b);
static readonly Lit L4 = new Lit(N.a, N.b, N.w, N.full);
static readonly Lit L5 = new Lit(N.x, N.z, N.r, N.top, N.bottom, N.solid);
static readonly Lit L6 = new Lit(N.color, N.emissive, N.rim);
static readonly Lit L7 = new Lit(N.color, N.emissive, N.emissiveIntensity, N.roughness, N.transparent, N.opacity, N.flatShading);
static readonly Lit L8 = new Lit(N.m, N.vel, N.t);
static readonly Lit L9 = new Lit(N.color, N.transparent, N.opacity, N.depthWrite, N.polygonOffset, N.polygonOffsetFactor, N.polygonOffsetUnits);
static readonly Lit L10 = new Lit(N.color);
static readonly Lit L11 = new Lit(N.color, N.fog);
static readonly Lit L12 = new Lit(N.o, N.q, N.on);
static readonly Lit L13 = new Lit(N.color, N.side, N.polygonOffset, N.polygonOffsetFactor, N.polygonOffsetUnits);
static readonly Lit L14 = new Lit(N.p, N.pit, N.mat, N.seat, N.beam, N.heat, N.on);
static readonly Lit L15 = new Lit(N.n, N.color, N.speed, N.life, N.size);
static readonly Lit L16 = new Lit(N.n, N.color, N.speed, N.life, N.size, N.up);
static readonly Lit L17 = new Lit(N.n, N.color, N.speed, N.life, N.size, N.flat);
static readonly Lit L18 = new Lit(N.m, N.r, N.hit);
static readonly Lit L19 = new Lit(N.m, N.s, N.hit);
static readonly Lit L20 = new Lit(N.color, N.life, N.size, N.gravity);
static readonly Lit L21 = new Lit(N.i, N.p, N.v, N.t, N.n);
static readonly Lit L22 = new Lit(N.color, N.life, N.size);
static readonly Lit L23 = new Lit(N.i);
static readonly Lit L24 = new Lit(N.html, N.act);
static readonly Lit L25 = new Lit(N.visible);
static readonly Lit L26 = new Lit(N.t, N.at, N.lv);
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
public static readonly Cls Arm_37 = new Cls("Arm");
public static readonly Cls Giant_38 = new Cls("Giant");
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
Arm_37.Setup(default(Val));
Arm_37.ctor = (Fn)J.F2(Arm_37_ctor).o;
Arm_37.Getter(N.held, J.F0(Arm_37_get_held));
Arm_37.Getter(N.free, J.F0(Arm_37_get_free));
Arm_37.Method(N.set, J.F1(Arm_37_set));
Arm_37.Method(N.to, J.F4(Arm_37_to));
Arm_37.Method(N.dress, J.F2(Arm_37_dress));
Arm_37.Method(N.on, J.F1(Arm_37_on));
Arm_37.Method(N.release, J.F1(Arm_37_release));
Arm_37.Method(N.pose, J.F1(Arm_37_pose));
Giant_38.Setup(default(Val));
Giant_38.ctor = (Fn)J.F1(Giant_38_ctor).o;
Giant_38.Method(N.floor, J.F2(Giant_38_floor));
Giant_38.Method(N.shadow, J.F0(Giant_38_shadow));
Giant_38.Method(N.body, J.F0(Giant_38_body));
Giant_38.Method(N.shell, J.F0(Giant_38_shell));
Giant_38.Getter(N.n, J.F0(Giant_38_get_n));
Giant_38.Getter(N.here, J.F0(Giant_38_get_here));
Giant_38.Getter(N.calm, J.F0(Giant_38_get_calm));
Giant_38.Method(N.say, J.F3(Giant_38_say));
Giant_38.Method(N.start, J.F0(Giant_38_start));
Giant_38.Method(N.lost, J.F1(Giant_38_lost));
Giant_38.Method(N.pick, J.F0(Giant_38_pick));
Giant_38.Method(N.strike, J.F0(Giant_38_strike));
Giant_38.Method(N.arm, J.F2(Giant_38_arm));
Giant_38.Method(N.hit, J.F2(Giant_38_hit));
Giant_38.Method(N.jam, J.F2(Giant_38_jam));
Giant_38.Method(N.crash, J.F2(Giant_38_crash));
Giant_38.Method(N.lumps, J.F2(Giant_38_lumps));
Giant_38.Method(N.skim, J.F2(Giant_38_skim));
Giant_38.Method(N.freeze, J.F1(Giant_38_freeze));
Giant_38.Method(N.shatter, J.F1(Giant_38_shatter));
Giant_38.Method(N.shed, J.F0(Giant_38_shed));
Giant_38.Method(N.near, J.F1(Giant_38_near));
Giant_38.Method(N.hot, J.F3(Giant_38_hot));
Giant_38.Method(N.fill, J.F1(Giant_38_fill));
Giant_38.Method(N.tear, J.F1(Giant_38_tear));
Giant_38.Method(N.take, J.F1(Giant_38_take));
Giant_38.Method(N.slot, J.F1(Giant_38_slot));
Giant_38.Method(N.home, J.F1(Giant_38_home));
Giant_38.Method(N.fireAt, J.F1(Giant_38_fireAt));
Giant_38.Method(N.waterAt, J.F2(Giant_38_waterAt));
Giant_38.Method(N.gust, J.F2(Giant_38_gust));
Giant_38.Method(N.pound, J.F2(Giant_38_pound));
Giant_38.Method(N.solidHit, J.F1(Giant_38_solidHit));
Giant_38.Method(N.targets, J.F3(Giant_38_targets));
Giant_38.Method(N.terraHere, J.F1(Giant_38_terraHere));
Giant_38.Method(N.interact, J.F1(Giant_38_interact));
Giant_38.Method(N.lights, J.F0(Giant_38_lights));
Giant_38.Method(N.next, J.F0(Giant_38_next));
Giant_38.Method(N.restore, J.F0(Giant_38_restore));
Giant_38.Method(N.update, J.F1(Giant_38_update));
return default(Val);
}
public static Val Arm_37_ctor(Val self, Val B_45, Val s_46) { _ = J.Set(self, N.B, ref S[0], B_45);
_ = J.Set(self, N.s, ref S[1], s_46);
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
Val C_47 = J.Get(B_45, N.c, ref S[13]);
Val g_48 = J.Set(self, N.g, ref S[14], (Val)new Three.Group());
_ = J.Set(self, N.S, ref S[21], (Val)new Three.Vector3((J.Xn(C_47, ref S[15]) + (J.N(s_46) * J.Xn(SHOULDER_26, ref S[16]))), (J.Yn(C_47, ref S[17]) + J.Yn(SHOULDER_26, ref S[18])), (J.Zn(C_47, ref S[19]) + J.Zn(SHOULDER_26, ref S[20]))));
_ = J.Set(self, N.E, ref S[22], (Val)new Three.Vector3());
_ = J.Set(self, N.W, ref S[23], (Val)new Three.Vector3());
_ = J.Set(self, N.meshes, ref S[24], J.A());
Val add_49(Val geo_53, Val par_54, Val p2_2) { Val mat_55 = J.Def(p2_2) ? p2_2 : J.Get(B_45, N.skin, ref S[25]);
Val m_56 = (Val)new Three.Mesh(geo_53, mat_55);
_ = J.Set(m_56, N.castShadow, ref S[26], true);
_ = J.Set(J.Get(m_56, N.userData, ref S[28]), N.crisp, ref S[29], true);
_ = J.Set(m_56, N.frustumCulled, ref S[30], false);
_ = J.M(par_54, N.add, ref S[31], m_56);
_ = J.M(J.Get(self, N.meshes, ref S[32]), N.push, ref S[33], m_56);
return m_56;
}
Val h_50 = J.Set(self, N.h, ref S[34], (Val)new Three.Group());
_ = J.M(g_48, N.add, ref S[35], h_50);
_ = add_49(M_beasts.egg_8(5.6d, PALM_35, 6.6d, J.F1((_3, q_57) => { double x_58 = J.Xn(q_57, ref S[36]);
_ = J.Set(q_57, N.x, ref S[39], (J.Xn(q_57, ref S[37]) * (0.86d + (J.Zn(q_57, ref S[38]) * 0.024d))));
_ = J.Set(q_57, N.y, ref S[44], (J.Yn(q_57, ref S[40]) + (((Lib.Cos((x_58 * 1.05d)) * 0.16d) * ((J.Yn(q_57, ref S[42]) > 0d) ? 1d : 0d)) * clamp_23((J.Zn(q_57, ref S[43]) / 5d), 0d, 1d))));
return default(Val);
}), 34d, 3d), h_50, default(Val));
_ = J.Set(self, N.f, ref S[45], J.A());
{ double i_59 = 0d;
for (; (i_59 < 4d); i_59++) { { double x_60 = ((i_59 - 1.5d) * 2.75d);
Val L_61 = J.At(J.A(5.2d, 5.9d, 5.6d, 4.4d), ((J.N(s_46) > 0d) ? i_59 : (3d - i_59)));
double r_62 = 1.28d;
Val a_63 = (Val)new Three.Group();
Val b_64 = (Val)new Three.Group();
Val c_65 = (Val)new Three.Group();
_ = J.M(J.Get(a_63, N.position, ref S[46]), N.set, ref S[47], x_60, 0.1d, 5.4d);
_ = J.Set(J.Get(b_64, N.position, ref S[49]), N.z, ref S[50], L_61);
_ = J.Set(J.Get(c_65, N.position, ref S[52]), N.z, ref S[53], (J.N(L_61) * 0.72d));
_ = J.M(h_50, N.add, ref S[54], a_63);
_ = J.M(a_63, N.add, ref S[55], b_64);
_ = J.M(b_64, N.add, ref S[56], c_65);
_ = J.Set(J.Get(a_63, N.rotation, ref S[58]), N.y, ref S[59], (x_60 * 0.03d));
_ = add_49(M_beasts.tube_10(J.A(J.A(0d, (-0.1d), (-2d)), J.A(0d, 0.1d, (J.N(L_61) * 0.45d)), J.A(0d, 0d, J.Add(L_61, (Val)(0.7d)))), J.A((r_62 * 1.02d), (r_62 * 0.84d), (r_62 * 0.93d), (r_62 * 0.9d)), 14d, 26d, default(Val)), a_63, default(Val));
_ = add_49(M_beasts.tube_10(J.A(J.A(0d, 0d, (-0.7d)), J.A(0d, 0.06d, (J.N(L_61) * 0.36d)), J.A(0d, 0d, ((J.N(L_61) * 0.72d) + 0.6d))), J.A((r_62 * 0.92d), (r_62 * 0.76d), (r_62 * 0.82d), (r_62 * 0.78d)), 14d, 24d, default(Val)), b_64, default(Val));
_ = add_49(M_beasts.tube_10(J.A(J.A(0d, 0d, (-0.6d)), J.A(0d, 0.04d, (J.N(L_61) * 0.3d)), J.A(0d, (-0.12d), (J.N(L_61) * 0.62d))), J.A((r_62 * 0.8d), (r_62 * 0.7d), (r_62 * 0.66d), (r_62 * 0.56d)), 14d, 18d, default(Val)), c_65, default(Val));
_ = J.M(J.Get(self, N.f, ref S[60]), N.push, ref S[61], J.O(L2, a_63, b_64, c_65));
} } }
{ Val a_66 = (Val)new Three.Group();
Val b_67 = (Val)new Three.Group();
_ = J.M(J.Get(a_66, N.position, ref S[62]), N.set, ref S[63], ((-J.N(s_46)) * 4.4d), (-0.2d), (-1.6d));
_ = J.Set(J.Get(b_67, N.position, ref S[65]), N.z, ref S[66], 4.6d);
_ = J.M(h_50, N.add, ref S[67], a_66);
_ = J.M(a_66, N.add, ref S[68], b_67);
_ = add_49(M_beasts.tube_10(J.A(J.A(0d, 0d, (-2.4d)), J.A(0d, 0.1d, 2.2d), J.A(0d, 0d, 5.3d)), J.A(2.1d, 1.5d, 1.28d, 1.2d), 14d, 26d, default(Val)), a_66, default(Val));
_ = add_49(M_beasts.tube_10(J.A(J.A(0d, 0d, (-0.7d)), J.A(0d, 0.05d, 1.8d), J.A(0d, (-0.1d), 3.8d)), J.A(1.22d, 1d, 0.92d, 0.74d), 14d, 18d, default(Val)), b_67, default(Val));
_ = J.Set(self, N.th, ref S[69], J.O(L3, a_66, b_67));
}
Val sleeve_51(double r0_68, double r1_69, Val seed_70) { Val o_71 = M_beasts.lathe_11(J.A(J.A(r0_68, 0d), J.A((r0_68 * 1.04d), 0.12d), J.A((((r0_68 * 2d) + r1_69) / 3d), 0.3d), J.A((((r0_68 + r1_69) / 2d) * 1.05d), 0.5d), J.A(((r0_68 + (r1_69 * 2d)) / 3d), 0.72d), J.A(r1_69, 1d)), J.F3((_5, q_72, a_73, k_74) => { double n_75 = ((1d + (Lib.Sin(J.N(J.Add((Val)(((J.N(a_73) * 5d) + (J.N(k_74) * 5d))), seed_70))) * 0.05d)) + (Lib.Sin((((J.N(a_73) * 9d) - (J.N(k_74) * 9d)) + (J.N(seed_70) * 2d))) * 0.03d));
_ = J.Set(q_72, N.x, ref S[71], (J.Xn(q_72, ref S[70]) * (n_75 * 1.16d)));
_ = J.Set(q_72, N.z, ref S[73], (J.Zn(q_72, ref S[72]) * (n_75 * 0.94d)));
return default(Val);
}), 32d);
return o_71;
}
_ = J.Set(self, N.fore, ref S[75], add_49(sleeve_51(4.4d, 4.3d, s_46), g_48, J.Get(B_45, N.coat, ref S[74])));
_ = J.Set(self, N.upper, ref S[77], add_49(sleeve_51(4.3d, 6.4d, (Val)(((J.N(s_46) * 2d) + 1d))), g_48, J.Get(B_45, N.coat, ref S[76])));
_ = J.Set(self, N.wrist, ref S[78], add_49(M_beasts.tube_10(J.A(J.A(0d, (-1d), 0d), J.A(0d, 2.5d, 0d), J.A(0d, 5d, 0d)), J.A(2.9d, 2.3d, 2.6d), 16d, 20d, default(Val)), g_48, default(Val)));
_ = J.Set(self, N.knob, ref S[80], add_49(M_beasts.egg_8(4.7d, 4.5d, 4.7d, Val.Null, 24d, default(Val)), g_48, J.Get(B_45, N.coat, ref S[79])));
Val pad_52 = add_49(M_beasts.egg_8(8d, 6.2d, 8d, Val.Null, 28d, default(Val)), g_48, J.Get(B_45, N.coat, ref S[81]));
_ = J.Set(J.Tmp(out Val t6, J.M(J.Get(pad_52, N.position, ref S[82]), N.copy, ref S[83], J.Get(self, N.S, ref S[84]))), N.y, ref S[86], (J.Yn(t6, ref S[85]) - 1d));
_ = J.Set(self, N.keepOn, ref S[87], pad_52);
_ = J.Set(self, N.fire, ref S[88], M_fx.glowSprite_24((Val)(16751162d), 0.01d, 1d));
_ = J.M(g_48, N.add, ref S[89], J.Get(self, N.fire, ref S[90]));
_ = J.Set(self, N.col, ref S[91], M_fx.lightBeam_29((Val)(16751168d), HOT_TOP_34, HOT_R_33));
_ = J.Set(J.Get(self, N.col, ref S[93]), N.visible, ref S[94], false);
_ = J.M(g_48, N.add, ref S[95], J.Get(self, N.col, ref S[96]));
_ = J.Set(self, N.shade, ref S[98], J.M(B_45, N.shadow, ref S[97]));
_ = J.M(g_48, N.add, ref S[99], J.Get(self, N.shade, ref S[100]));
_ = J.Set(J.Get(g_48, N.userData, ref S[102]), N.level, ref S[103], "shell");
_ = J.M(J.Get(J.Get(B_45, N.G, ref S[104]), N.scene, ref S[105]), N.add, ref S[106], g_48);
_ = J.Set(self, N.ramps, ref S[109], J.M(J.A(5d, 4.8d, 3.8d, 4.8d), N.map, ref S[107], J.F1((_6, r_76) => { Val q_77 = J.O(L4, (Val)new Three.Vector3(), (Val)new Three.Vector3(1d, 0d, 0d), (-1d), r_76);
_ = J.M(M_world.ramps_155, N.push, ref S[108], q_77);
return q_77;
})));
_ = J.Set(self, N.pf, ref S[118], J.O(L5, J.X(J.Get(self, N.S, ref S[110]), ref S[111]), J.Z(J.Get(self, N.S, ref S[112]), ref S[113]), 6d, (J.Yn(J.Get(self, N.S, ref S[114]), ref S[115]) + 5.1d), (J.Yn(J.Get(self, N.S, ref S[116]), ref S[117]) + 4.7d), true));
_ = J.M(J.Get(J.Get(B_45, N.G, ref S[119]), N.platforms, ref S[120]), N.push, ref S[121], J.Get(self, N.pf, ref S[122]));
_ = J.Set(self, N.home, ref S[126], (Val)new Three.Vector3((J.Xn(C_47, ref S[123]) + (J.N(s_46) * 25d)), (J.Yn(C_47, ref S[124]) + 17d), (J.Zn(C_47, ref S[125]) - 34d)));
_ = J.M(J.Get(self, N.pos, ref S[127]), N.copy, ref S[128], J.Get(self, N.home, ref S[129]));
_ = J.Set(self, N.lump, ref S[130], J.A());
return default(Val);
}
public static Val Arm_37_get_held(Val self) { return (Val)(((J.Eq(J.Get(self, N.mode, ref S[131]), (Val)("stuck")) || J.Eq(J.Get(self, N.mode, ref S[132]), (Val)("ice"))) || J.Eq(J.Get(self, N.mode, ref S[133]), (Val)("fist"))));
}
public static Val Arm_37_get_free(Val self) { return (Val)((J.Eq(J.Get(self, N.mode, ref S[134]), (Val)("idle")) && (J.N(J.Get(self, N.t, ref S[136])) > 0.6d)));
}
public static Val Arm_37_set(Val self, Val m_78) { _ = J.Set(self, N.mode, ref S[137], m_78);
_ = J.Set(self, N.t, ref S[138], 0d);
return default(Val);
}
public static Val Arm_37_to(Val self, Val x_79, Val y_80, Val z_81, Val k_82) { _ = J.Set(J.Tmp(out Val t11, J.Get(self, N.pos, ref S[139])), N.x, ref S[143], (J.Xn(t11, ref S[140]) + ((J.N(x_79) - J.Xn(J.Get(self, N.pos, ref S[141]), ref S[142])) * J.N(k_82))));
_ = J.Set(J.Tmp(out Val t12, J.Get(self, N.pos, ref S[144])), N.y, ref S[148], (J.Yn(t12, ref S[145]) + ((J.N(y_80) - J.Yn(J.Get(self, N.pos, ref S[146]), ref S[147])) * J.N(k_82))));
_ = J.Set(J.Tmp(out Val t13, J.Get(self, N.pos, ref S[149])), N.z, ref S[153], (J.Zn(t13, ref S[150]) + ((J.N(z_81) - J.Zn(J.Get(self, N.pos, ref S[151]), ref S[152])) * J.N(k_82))));
return default(Val);
}
public static Val Arm_37_dress(Val self, Val mat_83, Val coat_84) { { Arr t14 = J.It(J.Get(self, N.meshes, ref S[154])); for (int it14 = 0; it14 < t14.n; it14++) { Val m_85 = t14.a[it14];
{ _ = J.Set(m_85, N.material, ref S[159], ((((J.Eq(m_85, J.Get(self, N.fore, ref S[155])) || J.Eq(m_85, J.Get(self, N.upper, ref S[156]))) || J.Eq(m_85, J.Get(self, N.knob, ref S[157]))) || J.Eq(m_85, J.Get(self, N.keepOn, ref S[158]))) ? coat_84 : mat_83));
} } }
return default(Val);
}
public static Val Arm_37_on(Val self, Val p_86) { return J.M(J.Get(self, N.ramps, ref S[160]), N.some, ref S[161], J.F1((_13, r_87) => { double dx_88 = (J.Xn(J.Get(r_87, N.b, ref S[162]), ref S[163]) - J.Xn(J.Get(r_87, N.a, ref S[164]), ref S[165]));
double dz_89 = (J.Zn(J.Get(r_87, N.b, ref S[166]), ref S[167]) - J.Zn(J.Get(r_87, N.a, ref S[168]), ref S[169]));
double t_90 = ((((J.Xn(p_86, ref S[170]) - J.Xn(J.Get(r_87, N.a, ref S[171]), ref S[172])) * dx_88) + ((J.Zn(p_86, ref S[173]) - J.Zn(J.Get(r_87, N.a, ref S[174]), ref S[175])) * dz_89)) / ((dx_88 * dx_88) + (dz_89 * dz_89)));
if (((t_90 < (-0.02d)) || (t_90 > 1.02d))) { return (Val)(false);
}
return (Val)((((Lib.Hypot(((J.Xn(p_86, ref S[183]) - J.Xn(J.Get(r_87, N.a, ref S[184]), ref S[185])) - (dx_88 * t_90)), ((J.Zn(p_86, ref S[186]) - J.Zn(J.Get(r_87, N.a, ref S[187]), ref S[188])) - (dz_89 * t_90))) < J.N(J.Get(r_87, N.full, ref S[189]))) && (Math.Abs(((J.Yn(p_86, ref S[197]) - J.Yn(J.Get(r_87, N.a, ref S[198]), ref S[199])) - ((J.Yn(J.Get(r_87, N.b, ref S[200]), ref S[201]) - J.Yn(J.Get(r_87, N.a, ref S[202]), ref S[203])) * t_90))) < 2.5d)) && (J.Yn(p_86, ref S[208]) > (J.Yn(J.Get(J.Get(self, N.B, ref S[209]), N.c, ref S[210]), ref S[211]) + 1.5d))));
}));
}
public static Val Arm_37_release(Val self, Val now_91) { Val B_92 = J.Get(self, N.B, ref S[212]);
Val pl_93 = J.Get(J.Get(B_92, N.G, ref S[213]), N.player, ref S[214]);
if (J.Eq(J.Get(self, N.mode, ref S[215]), (Val)("ice"))) { _ = J.M(self, N.dress, ref S[216], J.Get(B_92, N.skin, ref S[217]), J.Get(B_92, N.coat, ref S[218]));
}
if ((!J.T(now_91) && J.T(J.M(self, N.on, ref S[219], J.Get(pl_93, N.pos, ref S[220]))))) { double x_94 = (J.Xn(J.Get(B_92, N.c, ref S[221]), ref S[222]) - J.Xn(J.Get(pl_93, N.pos, ref S[223]), ref S[224]));
double z_95 = (J.Zn(J.Get(B_92, N.c, ref S[225]), ref S[226]) - J.Zn(J.Get(pl_93, N.pos, ref S[227]), ref S[228]));
double d_96 = (J.T(out double t16, Lib.Hypot(x_94, z_95)) ? t16 : 1d);
_ = J.M((Val)M_land.Land_6, N.fling, ref S[229], pl_93, ((x_94 / d_96) * 12d), 17d, ((z_95 / d_96) * 12d));
_ = M_audio.sfx_20((Val)("gust"), default(Val));
_ = M_input.rumble_8(0.6d, 0.6d, 250d);
}
_ = J.M(J.Get(J.Get(self, N.fire, ref S[230]), N.scale, ref S[231]), N.setScalar, ref S[232], 0.01d);
_ = J.Set(J.Get(self, N.col, ref S[234]), N.visible, ref S[235], false);
_ = J.Set(self, N.shake, ref S[236], 0d);
_ = J.Set(self, N.wet, ref S[237], 0d);
{ Arr t18 = J.It(J.Get(self, N.ramps, ref S[238])); for (int it18 = 0; it18 < t18.n; it18++) { Val r_97 = t18.a[it18];
{ _ = J.Set(r_97, N.w, ref S[239], (-1d));
} } }
{ Arr t19 = J.It(J.Get(self, N.lump, ref S[240])); for (int it19 = 0; it19 < t19.n; it19++) { Val l_98 = t19.a[it19];
{ _ = J.Set(J.Get(l_98, N.m, ref S[242]), N.visible, ref S[243], false);
} } }
_ = J.Set(J.Get(self, N.lump, ref S[245]), N.length, ref S[246], 0d);
_ = J.M(self, N.set, ref S[247], "idle");
return default(Val);
}
public static Val Arm_37_pose(Val self, Val dt_99) { Val B_100 = default(Val);
Val s_101 = default(Val);
Val sh_102 = default(Val);
double c_104 = default(double);
B_100 = J.Get(self, N.B, ref S[248]);
s_101 = J.Get(self, N.s, ref S[249]);
sh_102 = J.Get(self, N.shake, ref S[250]);
double j_103(double n_111) => ((J.N(sh_102) * (Lib.Sin(((J.N(J.Get(J.Get(self, N.B, ref S[251]), N.t, ref S[252])) * 43d) + n_111)) + Lib.Sin(((J.N(J.Get(J.Get(self, N.B, ref S[253]), N.t, ref S[254])) * 29d) + (n_111 * 2d))))) * 0.12d);
_ = J.M(J.Get(J.Get(self, N.h, ref S[255]), N.position, ref S[256]), N.set, ref S[257], (J.Xn(J.Get(self, N.pos, ref S[258]), ref S[259]) + j_103(0d)), (J.Yn(J.Get(self, N.pos, ref S[260]), ref S[261]) + j_103(1d)), (J.Zn(J.Get(self, N.pos, ref S[262]), ref S[263]) + j_103(2d)));
_ = J.M(J.Get(J.Get(self, N.h, ref S[264]), N.rotation, ref S[265]), N.set, ref S[266], J.Get(self, N.k, ref S[267]), J.Get(self, N.yaw, ref S[268]), J.Get(self, N.roll, ref S[269]), "YXZ");
c_104 = J.Gn(self, N.curl, ref S[270]);
_ = J.M(J.Get(self, N.f, ref S[271]), N.forEach, ref S[272], J.F2((_17, q_112, i_113) => { double e_114 = ((Lib.Sin(J.N(J.Add((Val)(((J.N(J.Get(B_100, N.t, ref S[273])) * 1.6d) + (J.N(i_113) * 0.9d))), s_101))) * 0.05d) * (1d - c_104));
_ = J.Set(J.Get(J.Get(q_112, N.a, ref S[276]), N.rotation, ref S[277]), N.x, ref S[278], ((c_104 * 1.35d) + e_114));
_ = J.Set(J.Get(J.Get(q_112, N.b, ref S[281]), N.rotation, ref S[282]), N.x, ref S[283], ((c_104 * 1.65d) + e_114));
_ = J.Set(J.Get(J.Get(q_112, N.c, ref S[286]), N.rotation, ref S[287]), N.x, ref S[288], ((c_104 * 1.1d) + e_114));
return default(Val);
}));
_ = J.M(J.Get(J.Get(J.Get(self, N.th, ref S[289]), N.a, ref S[290]), N.rotation, ref S[291]), N.set, ref S[292], (0.25d + (c_104 * 0.5d)), ((-J.N(s_101)) * (0.95d - (c_104 * 1.25d))), 0d, "YXZ");
_ = J.M(J.Get(J.Get(J.Get(self, N.th, ref S[293]), N.b, ref S[294]), N.rotation, ref S[295]), N.set, ref S[296], (c_104 * 0.5d), ((J.N(s_101) * c_104) * 0.8d), 0d, "YXZ");
_ = J.M(J.Get(self, N.h, ref S[297]), N.updateMatrixWorld, ref S[298]);
_ = J.M(J.M(J.Get(self, N.W, ref S[299]), N.set, ref S[300], 0d, 0.1d, (-9.5d)), N.applyMatrix4, ref S[301], J.Get(J.Get(self, N.h, ref S[302]), N.matrixWorld, ref S[303]));
Val W_105 = J.Get(self, N.W, ref S[304]);
Val S_106 = J.Get(self, N.S, ref S[305]);
Val E_107 = J.M(J.Get(self, N.E, ref S[306]), N.lerpVectors, ref S[307], W_105, S_106, 0.5d);
_ = J.Set(E_107, N.x, ref S[309], (J.Xn(E_107, ref S[308]) + (J.N(s_101) * 7d)));
_ = J.Set(E_107, N.y, ref S[312], (J.Yn(E_107, ref S[310]) + (5d + Lib.Max(0d, (20d - (J.N(J.M(W_105, N.distanceTo, ref S[311], S_106)) * 0.2d))))));
Val lay_108(Val m_115, Val a_116, Val b_117) { _ = J.M(v_19, N.subVectors, ref S[313], b_117, a_116);
double L_118 = J.N(J.M(v_19, N.length, ref S[314]));
_ = J.M(J.Get(m_115, N.position, ref S[315]), N.copy, ref S[316], a_116);
_ = J.M(J.Get(m_115, N.quaternion, ref S[317]), N.setFromUnitVectors, ref S[318], up_21, J.M(v_19, N.divideScalar, ref S[319], L_118));
_ = J.M(J.Get(m_115, N.scale, ref S[320]), N.set, ref S[321], 1d, L_118, 1d);
return default(Val);
}
_ = lay_108(J.Get(self, N.fore, ref S[322]), W_105, E_107);
_ = lay_108(J.Get(self, N.upper, ref S[323]), E_107, S_106);
_ = J.M(J.Get(J.Get(self, N.knob, ref S[324]), N.position, ref S[325]), N.copy, ref S[326], E_107);
_ = J.M(J.M(w_20, N.set, ref S[327], 0d, 0.1d, (-5d)), N.applyMatrix4, ref S[328], J.Get(J.Get(self, N.h, ref S[329]), N.matrixWorld, ref S[330]));
_ = J.M(J.Get(J.Get(self, N.wrist, ref S[331]), N.position, ref S[332]), N.copy, ref S[333], w_20);
_ = J.M(J.Get(J.Get(self, N.wrist, ref S[334]), N.quaternion, ref S[335]), N.setFromUnitVectors, ref S[336], up_21, J.M(J.M(v_19, N.subVectors, ref S[337], W_105, w_20), N.normalize, ref S[338]));
if ((!J.T(J.Get(self, N.held, ref S[339])) || J.Eq(J.Get(self, N.mode, ref S[340]), (Val)("fist")))) { return default(Val);
}
Val at_109(Val q_119, double x_120, double y_121, double z_122) => J.M(q_119, N.set, ref S[341], ((J.Xn(J.Get(self, N.pos, ref S[342]), ref S[343]) + (Lib.Sin(J.Gn(self, N.yaw, ref S[344])) * z_122)) + (Lib.Cos(J.Gn(self, N.yaw, ref S[345])) * x_120)), (J.Yn(J.Get(self, N.pos, ref S[346]), ref S[347]) + y_121), ((J.Zn(J.Get(self, N.pos, ref S[348]), ref S[349]) + (Lib.Cos(J.Gn(self, N.yaw, ref S[350])) * z_122)) - (Lib.Sin(J.Gn(self, N.yaw, ref S[351])) * x_120)));
Val R_110 = J.Get(self, N.ramps, ref S[352]);
_ = at_109(J.Get(J.At(R_110, 0d), N.a, ref S[353]), 0d, 0d, 19d);
_ = J.Set(J.Get(J.At(R_110, 0d), N.a, ref S[362]), N.y, ref S[363], Lib.Min(J.Yn(J.Get(self, N.pos, ref S[355]), ref S[356]), J.N(J.Add(J.M(B_100, N.floor, ref S[357], J.X(J.Get(J.At(R_110, 0d), N.a, ref S[358]), ref S[359]), J.Z(J.Get(J.At(R_110, 0d), N.a, ref S[360]), ref S[361])), (Val)(0.2d)))));
_ = at_109(J.Get(J.At(R_110, 0d), N.b, ref S[364]), 0d, (PALM_35 + 0.1d), 5d);
_ = J.M(J.Get(J.At(R_110, 1d), N.a, ref S[365]), N.copy, ref S[366], J.Get(J.At(R_110, 0d), N.b, ref S[367]));
_ = at_109(J.Get(J.At(R_110, 1d), N.b, ref S[368]), 0d, (PALM_35 + 1.4d), (-8d));
_ = J.M(J.Get(J.At(R_110, 2d), N.a, ref S[369]), N.copy, ref S[370], J.Get(J.At(R_110, 1d), N.b, ref S[371]));
_ = J.Set(J.Tmp(out Val t26, J.M(J.Get(J.At(R_110, 2d), N.b, ref S[372]), N.copy, ref S[373], E_107)), N.y, ref S[375], (J.Yn(t26, ref S[374]) + 4.5d));
_ = J.M(J.Get(J.At(R_110, 3d), N.a, ref S[376]), N.copy, ref S[377], J.Get(J.At(R_110, 2d), N.b, ref S[378]));
_ = J.Set(J.Tmp(out Val t27, J.M(J.Get(J.At(R_110, 3d), N.b, ref S[379]), N.copy, ref S[380], S_106)), N.y, ref S[382], (J.Yn(t27, ref S[381]) + 5d));
{ Arr t28 = J.It(R_110); for (int it28 = 0; it28 < t28.n; it28++) { Val r_123 = t28.a[it28];
{ _ = J.Set(r_123, N.w, ref S[384], J.Get(r_123, N.full, ref S[383]));
} } }
return default(Val);
}
public static Val Giant_38_ctor(Val self, Val G_124) { _ = J.Set(self, N.G, ref S[385], G_124);
_ = J.Set(self, N.lv, ref S[386], "shell");
_ = J.Set(self, N.t, ref S[387], 0d);
_ = J.Set(self, N.S, ref S[393], J.Set(J.Get(G_124, N.state, ref S[391]), N.shell, ref S[392], (Val)J.O0().Put(N.n, 0d).Spread((J.T(out Val t30, J.Get(J.Get(G_124, N.state, ref S[389]), N.shell, ref S[390])) ? t30 : (Val)J.O0()))));
_ = J.Set(self, N.c, ref S[394], M_world.P_147((Val)("shell"), 0d, 0d, 0d));
_ = J.Set(self, N.said, ref S[395], (Val)J.O0());
_ = J.Set(self, N.gap, ref S[396], 4d);
_ = J.Set(self, N.turn, ref S[397], 0d);
_ = J.Set(self, N.carry, ref S[398], Val.Null);
_ = J.Set(self, N.drop, ref S[399], Val.Null);
_ = J.Set(self, N.rings, ref S[400], J.A());
_ = J.Set(self, N.bits, ref S[401], J.A());
_ = J.Set(self, N.head, ref S[402], J.O(L0, 0d, 47d, (-66d)));
_ = J.Set(self, N.skin, ref S[403], M_entities.gloomMat_58(J.O(L6, 6051442d, 1314847d, 6116496d)));
_ = J.Set(self, N.coat, ref S[404], M_entities.gloomMat_58(J.O(L6, 1775142d, 657170d, 4864632d)));
_ = J.Set(self, N.icy, ref S[405], M_shaders.shiny_9(J.O(L7, 13955583d, 4159664d, 0.7d, 0.2d, true, 0.93d, true)));
_ = J.M(self, N.body, ref S[406]);
_ = J.Set(self, N.arms, ref S[407], J.A(J.New((Val)Arm_37, self, 1d), J.New((Val)Arm_37, self, (-1d))));
_ = J.M(self, N.shell, ref S[408]);
_ = J.Set(self, N.piece, ref S[409], M_road.chunk_26(0.75d, 5d));
_ = J.Set(J.Get(self, N.piece, ref S[411]), N.visible, ref S[412], false);
_ = J.M(J.Get(G_124, N.scene, ref S[413]), N.add, ref S[414], J.Get(self, N.piece, ref S[415]));
_ = J.Set(self, N.mark, ref S[416], M_fx.lightBeam_29((Val)(16767370d), 30d, 1.4d));
_ = J.Set(J.Get(self, N.mark, ref S[418]), N.visible, ref S[419], false);
_ = J.Set(J.Get(J.Get(self, N.mark, ref S[422]), N.userData, ref S[423]), N.level, ref S[424], "shell");
_ = J.M(J.Get(G_124, N.scene, ref S[425]), N.add, ref S[426], J.Get(self, N.mark, ref S[427]));
Val ig_125 = (Val)new Three.IcosahedronGeometry(1.5d, 0d);
{ double i_126 = 0d;
for (; (i_126 < 34d); i_126++) { { Val m_127 = (Val)new Three.Mesh(ig_125, J.Get(self, N.icy, ref S[428]));
_ = J.Set(m_127, N.visible, ref S[429], false);
_ = J.Set(J.Get(m_127, N.userData, ref S[431]), N.crisp, ref S[432], true);
_ = J.Set(J.Get(m_127, N.userData, ref S[434]), N.level, ref S[435], "shell");
_ = J.M(J.Get(G_124, N.scene, ref S[436]), N.add, ref S[437], m_127);
_ = J.M(J.Get(self, N.bits, ref S[438]), N.push, ref S[439], J.O(L8, m_127, (Val)new Three.Vector3(), 9d));
} } }
_ = J.Set(self, N.lumpGeo, ref S[443], M_beasts.egg_8(1.3d, 1.2d, 1.3d, J.F1((_21, q_128) => { _ = J.M(q_128, N.multiplyScalar, ref S[440], (1d + ((Lib.Sin((J.Xn(q_128, ref S[441]) * 4d)) * Lib.Sin((J.Yn(q_128, ref S[442]) * 5d))) * 0.1d)));
return default(Val);
}), 16d, default(Val)));
return default(Val);
}
public static Val Giant_38_floor(Val self, Val x_129, Val z_130) { double y_131 = M_world.groundAt_144(J.N(x_129), J.N(z_130), (J.Yn(J.Get(self, N.c, ref S[444]), ref S[445]) + 8d));
return (Val)(((y_131 > (-100000000d)) ? y_131 : J.Yn(J.Get(self, N.c, ref S[446]), ref S[447])));
}
public static Val Giant_38_shadow(Val self) { Val m_132 = (Val)new Three.Mesh(J.M((Val)new Three.CircleGeometry(1d, 40d), N.rotateX, ref S[448], ((-Math.PI) / 2d)), (Val)new Three.MeshBasicMaterial(J.O(L9, 0d, true, 0d, false, true, (-3d), (-3d))));
_ = J.Set(J.Get(m_132, N.userData, ref S[450]), N.crisp, ref S[451], true);
_ = J.Set(m_132, N.renderOrder, ref S[452], 4d);
return m_132;
}
public static Val Giant_38_body(Val self) { Val h_137 = default(Val);
Val C_133 = J.Get(self, N.c, ref S[453]);
Val g_134 = J.Set(self, N.b, ref S[454], (Val)new Three.Group());
Val add_135(Val geo_138, Val mat_139, Val par_140) { Val m_141 = (Val)new Three.Mesh(geo_138, mat_139);
_ = J.Set(J.Get(m_141, N.userData, ref S[456]), N.crisp, ref S[457], true);
_ = J.Set(m_141, N.frustumCulled, ref S[458], false);
_ = J.M(par_140, N.add, ref S[459], m_141);
return m_141;
}
Val m_136 = add_135(M_beasts.lathe_11(J.A(J.A(64d, (-95d)), J.A(58d, (-60d)), J.A(47d, (-25d)), J.A(38d, 5d), J.A(31d, 22d), J.A(22d, 34d), J.A(12d, 41d), J.A(5d, 45d)), J.F3((_26, q_142, a_143, k_144) => { double f_145 = (1d + ((((Lib.Sin((J.N(a_143) * 9d)) * 0.05d) + (Lib.Sin(((J.N(a_143) * 17d) + 1d)) * 0.03d)) + (Lib.Sin(((J.N(a_143) * 5d) + (J.N(k_144) * 6d))) * 0.05d)) * (1d - (J.N(k_144) * 0.7d))));
_ = J.Set(q_142, N.x, ref S[461], (J.Xn(q_142, ref S[460]) * (f_145 * 1.05d)));
_ = J.Set(q_142, N.z, ref S[463], (J.Zn(q_142, ref S[462]) * (f_145 * 0.62d)));
return default(Val);
}), 72d), J.Get(self, N.coat, ref S[464]), g_134);
_ = J.M(J.Get(m_136, N.position, ref S[465]), N.set, ref S[466], J.X(C_133, ref S[467]), J.Y(C_133, ref S[468]), (J.Zn(C_133, ref S[469]) - 86d));
h_137 = J.Set(self, N.hd, ref S[470], (Val)new Three.Group());
_ = J.M(g_134, N.add, ref S[471], h_137);
_ = add_135(M_beasts.lathe_11(J.A(J.A(11d, (-13d)), J.A(12d, (-7d)), J.A(11.6d, 0d), J.A(9.4d, 7d), J.A(5.4d, 11.6d), J.A(0.4d, 13.6d)), J.F3((_27, q_146, a_147, k_148) => { double f_149 = Lib.Cos(J.N(a_147));
double open_150 = ((f_149 > 0d) ? (1d - ((Lib.Max(0d, (f_149 - 0.45d)) * 0.75d) * ((J.N(k_148) < 0.75d) ? 1d : 0.4d))) : 1d);
_ = J.Set(q_146, N.z, ref S[473], (J.Zn(q_146, ref S[472]) * (open_150 * 1.08d)));
_ = J.Set(q_146, N.x, ref S[475], (J.Xn(q_146, ref S[474]) * (1d + (Lib.Sin(((J.N(a_147) * 7d) + (J.N(k_148) * 4d))) * 0.025d))));
_ = J.Set(q_146, N.z, ref S[477], (J.Zn(q_146, ref S[476]) - ((J.N(k_148) * J.N(k_148)) * 3.2d)));
return default(Val);
}), 48d), J.Get(self, N.coat, ref S[478]), h_137);
_ = J.M(J.Get(add_135(M_beasts.egg_8(7.4d, 9d, 5.6d, Val.Null, 30d, default(Val)), (Val)new Three.MeshBasicMaterial(J.O(L10, 460045d)), h_137), N.position, ref S[479]), N.set, ref S[480], 0d, (-1.5d), 5.4d);
_ = J.Set(self, N.eyeMat, ref S[481], (Val)new Three.MeshBasicMaterial(J.O(L11, 16770744d, false)));
_ = J.Set(self, N.eyes, ref S[486], J.M(J.A((-1d), 1d), N.map, ref S[482], J.F1((_28, s_151) => { Val e_152 = add_135(M_entities.sulkEye_60(1.5d, s_151, 0.12d, (-0.28d)), J.Get(self, N.eyeMat, ref S[483]), h_137);
_ = J.M(J.Get(e_152, N.position, ref S[484]), N.set, ref S[485], (J.N(s_151) * 2.9d), 0d, 10.5d);
return e_152;
})));
_ = J.Set(self, N.look, ref S[487], M_fx.glowSprite_24((Val)(16763000d), 15d, 0.22d));
_ = J.M(J.Get(J.Get(self, N.look, ref S[488]), N.position, ref S[489]), N.set, ref S[490], 0d, 0d, 11d);
_ = J.M(h_137, N.add, ref S[491], J.Get(self, N.look, ref S[492]));
_ = J.Set(self, N.crown, ref S[493], (Val)new Three.Group());
_ = J.Set(J.Get(J.Get(self, N.crown, ref S[496]), N.position, ref S[497]), N.y, ref S[498], 8.5d);
_ = J.M(h_137, N.add, ref S[499], J.Get(self, N.crown, ref S[500]));
_ = J.Set(self, N.gems, ref S[501], J.A());
{ double i_153 = 0d;
for (; (i_153 < PIECES_28); i_153++) { { double a_154 = ((i_153 / PIECES_28) * TAU_22);
Val o_155 = M_road.chunk_26(1.25d, (i_153 + 2d));
_ = J.Set(J.Get(o_155, N.userData, ref S[503]), N.global, ref S[504], false);
_ = J.M(J.Get(o_155, N.position, ref S[505]), N.set, ref S[506], (Lib.Sin(a_154) * 9.6d), ((Lib.Cos((i_153 * 2.4d)) * 0.5d) + 1d), ((Lib.Cos(a_154) * 9.6d) - 1.4d));
_ = J.M(J.Get(self, N.crown, ref S[507]), N.add, ref S[508], o_155);
Val q_156 = add_135(M_beasts.tube_10(J.A(J.A((Lib.Sin(a_154) * 8.6d), (-3.4d), ((Lib.Cos(a_154) * 8.6d) - 1.4d)), J.A((Lib.Sin(a_154) * 9.9d), (-1.4d), ((Lib.Cos(a_154) * 9.9d) - 1.4d)), J.A((Lib.Sin(a_154) * 9.5d), 0.6d, ((Lib.Cos(a_154) * 9.5d) - 1.4d))), J.A(0.9d, 0.7d, 0.3d), 7d, 8d, default(Val)), J.Get(self, N.coat, ref S[509]), J.Get(self, N.crown, ref S[510]));
_ = J.M(J.Get(self, N.gems, ref S[511]), N.push, ref S[512], J.O(L12, o_155, q_156, true));
} } }
_ = J.Set(J.Get(g_134, N.userData, ref S[514]), N.level, ref S[515], "shell");
_ = J.M(J.Get(J.Get(self, N.G, ref S[516]), N.scene, ref S[517]), N.add, ref S[518], g_134);
return default(Val);
}
public static Val Giant_38_shell(Val self) { Val C_157 = default(Val);
Val dark_158 = default(Val);
double seed_159 = default(double);
C_157 = J.Get(self, N.c, ref S[519]);
dark_158 = M_entities.gloomMat_58(J.O(L6, 2761256d, 1051148d, 6961690d));
seed_159 = 5d;
double rnd_160() => ((seed_159 = ((seed_159 * 16807d) % 2147483647d)) / 2147483647d);
_ = J.Set(self, N.holes, ref S[580], J.M(HOLES_27, N.map, ref S[520], J.F2((_31, p31_0, i_163) => { Val x_161 = J.At(p31_0, 0d);
Val z_162 = J.At(p31_0, 1d);
Val p_164 = (Val)new Three.Vector3(J.Add(J.X(C_157, ref S[521]), x_161), J.M(self, N.floor, ref S[522], J.Add(J.X(C_157, ref S[523]), x_161), J.Add(J.Z(C_157, ref S[524]), z_162)), J.Add(J.Z(C_157, ref S[525]), z_162));
Val g_165 = (Val)new Three.Group();
Val pit_166 = (Val)new Three.Mesh(J.M((Val)new Three.CircleGeometry(2.9d, 30d), N.rotateX, ref S[526], ((-Math.PI) / 2d)), (Val)new Three.MeshBasicMaterial(J.O(L10, 1707014d)));
_ = J.Set(J.Tmp(out Val t41, J.M(J.Get(pit_166, N.position, ref S[527]), N.copy, ref S[528], p_164)), N.y, ref S[530], (J.Yn(t41, ref S[529]) + 0.08d));
_ = J.M(g_165, N.add, ref S[531], pit_166);
{ double k_175 = 0d;
for (; (k_175 < 11d); k_175++) { { double a_176 = (((k_175 / 11d) * TAU_22) + (rnd_160() * 0.3d));
Val r_177 = (Val)new Three.Mesh(M_beasts.egg_8((0.9d + (rnd_160() * 0.7d)), (0.5d + (rnd_160() * 0.5d)), 0.8d, Val.Null, 9d, 4d), dark_158);
_ = J.M(J.Get(r_177, N.position, ref S[532]), N.set, ref S[533], (J.Xn(p_164, ref S[534]) + (Lib.Cos(a_176) * 3.4d)), (J.Yn(p_164, ref S[535]) + 0.12d), (J.Zn(p_164, ref S[536]) + (Lib.Sin(a_176) * 3.4d)));
_ = J.M(J.Get(r_177, N.rotation, ref S[537]), N.set, ref S[538], (rnd_160() * 0.5d), (rnd_160() * 6d), (rnd_160() * 0.5d));
_ = J.Set(J.Get(r_177, N.userData, ref S[540]), N.crisp, ref S[541], true);
_ = J.M(g_165, N.add, ref S[542], r_177);
} } }
Val pos_167 = J.A();
Val idx_168 = J.A();
double n_169 = 15d;
{ double k_178 = 0d;
for (; (k_178 < n_169); k_178++) { { double a_179 = (((k_178 / n_169) * TAU_22) + (rnd_160() * 0.3d));
double px_180 = (J.Xn(p_164, ref S[543]) + (Lib.Cos(a_179) * 3.2d));
double pz_181 = (J.Zn(p_164, ref S[544]) + (Lib.Sin(a_179) * 3.2d));
double steps_182 = (5d + Math.Floor((rnd_160() * 5d)));
{ double j_183 = 0d;
for (; (j_183 < steps_182); j_183++) { { _ = (a_179 += ((rnd_160() - 0.5d) * 1.1d));
double L_184 = (2d + (rnd_160() * 1.6d));
double nx_185 = (px_180 + (Lib.Cos(a_179) * L_184));
double nz_186 = (pz_181 + (Lib.Sin(a_179) * L_184));
if ((Lib.Hypot((nx_185 - J.Xn(C_157, ref S[547])), (nz_186 - J.Zn(C_157, ref S[548]))) > 41d)) { break;
}
double wd_187 = ((0.26d * (1d - (j_183 / steps_182))) + 0.05d);
double sx_188 = ((-Lib.Sin(a_179)) * wd_187);
double sz_189 = (Lib.Cos(a_179) * wd_187);
double o_190 = (J.Len(pos_167) / 3d);
_ = J.MN(pos_167, N.push, ref S[549], J.L((px_180 - sx_188), J.Add(J.M(self, N.floor, ref S[550], px_180, pz_181), (Val)(0.07d)), (pz_181 - sz_189), (px_180 + sx_188), J.Add(J.M(self, N.floor, ref S[551], px_180, pz_181), (Val)(0.07d)), (pz_181 + sz_189), (nx_185 - (sx_188 * 0.7d)), J.Add(J.M(self, N.floor, ref S[552], nx_185, nz_186), (Val)(0.07d)), (nz_186 - (sz_189 * 0.7d)), (nx_185 + (sx_188 * 0.7d)), J.Add(J.M(self, N.floor, ref S[553], nx_185, nz_186), (Val)(0.07d)), (nz_186 + (sz_189 * 0.7d))));
_ = J.M(idx_168, N.push, ref S[554], o_190, (o_190 + 1d), (o_190 + 2d), (o_190 + 1d), (o_190 + 3d), (o_190 + 2d));
_ = (px_180 = nx_185);
_ = (pz_181 = nz_186);
} } }
} } }
Val ge_170 = (Val)new Three.BufferGeometry();
_ = J.M(ge_170, N.setAttribute, ref S[555], "position", (Val)new Three.Float32BufferAttribute(pos_167, 3d));
_ = J.M(ge_170, N.setIndex, ref S[556], idx_168);
Val mat_171 = (Val)new Three.MeshBasicMaterial(J.O(L13, 5905932d, Three.DoubleSide, true, (-2d), (-2d)));
Val cr_172 = (Val)new Three.Mesh(ge_170, mat_171);
_ = J.Set(J.Get(cr_172, N.userData, ref S[558]), N.crisp, ref S[559], true);
_ = J.M(g_165, N.add, ref S[560], cr_172);
Val seat_173 = M_road.chunk_26(1.05d, J.Add(i_163, (Val)(21d)));
_ = J.Set(J.Get(seat_173, N.userData, ref S[562]), N.global, ref S[563], false);
_ = J.Set(J.Tmp(out Val t45, J.M(J.Get(seat_173, N.position, ref S[564]), N.copy, ref S[565], p_164)), N.y, ref S[567], (J.Yn(t45, ref S[566]) + 0.6d));
_ = J.Set(seat_173, N.visible, ref S[568], false);
_ = J.M(g_165, N.add, ref S[569], seat_173);
Val beam_174 = M_fx.lightBeam_29((Val)(16756816d), 26d, 2.6d);
_ = J.M(J.Get(beam_174, N.position, ref S[570]), N.copy, ref S[571], p_164);
_ = J.Set(beam_174, N.visible, ref S[572], false);
_ = J.M(g_165, N.add, ref S[573], beam_174);
_ = J.Set(J.Get(g_165, N.userData, ref S[575]), N.level, ref S[576], "shell");
_ = J.M(J.Get(J.Get(self, N.G, ref S[577]), N.scene, ref S[578]), N.add, ref S[579], g_165);
return J.O(L14, p_164, pit_166, mat_171, seat_173, beam_174, 0d, false);
})));
return default(Val);
}
public static Val Giant_38_get_n(Val self) { return J.Get(J.Get(self, N.S, ref S[581]), N.n, ref S[582]);
}
public static Val Giant_38_get_here(Val self) { return (Val)(J.Eq(J.Get(J.Get(self, N.G, ref S[583]), N.level, ref S[584]), (Val)("shell")));
}
public static Val Giant_38_get_calm(Val self) { Val G_191 = J.Get(self, N.G, ref S[585]);
return (J.T(out Val t47, (J.T(out Val t48, (J.T(out Val t49, (Val)(!!J.T(J.Get(G_191, N.cut, ref S[586])))) ? t49 : J.M(J.Get(G_191, N.ui, ref S[587]), N.dialogueActive, ref S[588]))) ? t48 : (Val)(!!J.T(J.Get(G_191, N.celeb, ref S[589]))))) ? t47 : J.Get(G_191, N.peace, ref S[590]));
}
public static Val Giant_38_say(Val self, Val k_192, Val p35_1, Val p35_2) { Val who_193 = J.Def(p35_1) ? p35_1 : (Val)("Ember");
Val secs_194 = J.Def(p35_2) ? p35_2 : (Val)(4.5d);
if (J.T(J.GetK(J.Get(self, N.said, ref S[591]), k_192))) { return default(Val);
}
_ = J.SetK(J.Get(self, N.said, ref S[593]), k_192, 1d);
_ = J.M(J.Get(J.Get(self, N.G, ref S[594]), N.ui, ref S[595]), N.call, ref S[596], who_193, J.GetK(SAY_36, k_192), secs_194);
_ = M_audio.sfx_20((Val)("talk"), default(Val));
return default(Val);
}
public static Val Giant_38_start(Val self) { _ = J.Set(self, N.live, ref S[597], true);
_ = J.Set(self, N.gap, ref S[598], 3d);
_ = J.Set(self, N.turn, ref S[599], 0d);
_ = J.Set(self, N.carry, ref S[600], Val.Null);
_ = J.Set(self, N.drop, ref S[601], Val.Null);
_ = J.Set(J.Get(self, N.piece, ref S[603]), N.visible, ref S[604], false);
{ Arr t52 = J.It(J.Get(self, N.arms, ref S[605])); for (int it52 = 0; it52 < t52.n; it52++) { Val a_195 = t52.a[it52];
{ _ = J.M(a_195, N.release, ref S[606], true);
_ = J.M(J.Get(a_195, N.pos, ref S[607]), N.copy, ref S[608], J.Get(a_195, N.home, ref S[609]));
_ = J.Set(J.Get(a_195, N.g, ref S[611]), N.visible, ref S[612], true);
} } }
_ = J.M(J.Get(self, N.gems, ref S[613]), N.forEach, ref S[614], J.F2((_37, q_196, i_197) => { _ = J.Set(q_196, N.on, ref S[616], !J.T(J.M(self, N.lost, ref S[615], i_197)));
_ = J.Set(J.Get(q_196, N.o, ref S[619]), N.visible, ref S[620], J.Get(q_196, N.on, ref S[618]));
return default(Val);
}));
_ = J.M(J.Get(self, N.holes, ref S[621]), N.forEach, ref S[622], J.F2((_38, h_198, i_199) => { _ = J.Set(h_198, N.on, ref S[625], J.Lt(i_199, J.Get(self, N.n, ref S[624])));
_ = J.Set(h_198, N.heat, ref S[627], (J.T(J.Get(h_198, N.on, ref S[626])) ? 1d : 0d));
_ = J.Set(J.Get(h_198, N.seat, ref S[630]), N.visible, ref S[631], J.Get(h_198, N.on, ref S[629]));
return default(Val);
}));
_ = J.M(J.Get(J.Get(self, N.G, ref S[632]), N.ui, ref S[633]), N.banner, ref S[634], "she won't let go", "The giant", "Three pieces, three holes in the shell");
_ = J.M(J.Get(J.Get(self, N.G, ref S[635]), N.ui, ref S[636]), N.objective, ref S[637], "Tear a piece of the sun out of her crown", 10d);
_ = M_audio.sfx_20((Val)("thunder"), default(Val));
return default(Val);
}
public static Val Giant_38_lost(Val self, Val i_200) { return (J.T(J.Get(J.Get(self, N.S, ref S[638]), N.gone, ref S[639])) ? J.M(J.Get(J.Get(self, N.S, ref S[640]), N.gone, ref S[641]), N.includes, ref S[642], i_200) : (Val)(false));
}
public static Val Giant_38_pick(Val self) { Val l_201 = (J.Eq(J.Get(self, N.n, ref S[643]), (Val)(0d)) ? J.A("slam") : (J.Eq(J.Get(self, N.n, ref S[644]), (Val)(1d)) ? J.A("sweep", "slam", "sweep") : J.A("grab", "sweep", "grab", "slam")));
return J.At(l_201, (J.N(J.Get(self, N.turn, ref S[645])) % J.Len(l_201)));
}
public static Val Giant_38_strike(Val self) { Val pl_203 = default(Val);
Val k_202 = J.M(self, N.pick, ref S[646]);
pl_203 = J.Get(J.Get(self, N.G, ref S[647]), N.player, ref S[648]);
Val ready_204 = J.M(J.Get(self, N.arms, ref S[649]), N.filter, ref S[650], J.F1((_42, a_206) => J.Get(a_206, N.free, ref S[651])));
if (!J.T(J.Len(ready_204))) { return default(Val);
}
Val a_205 = J.At(ready_204, (J.N(J.Get(self, N.turn, ref S[652])) % J.Len(ready_204)));
if (!J.Eq(k_202, (Val)("sweep"))) { Val near_207 = J.M(ready_204, N.find, ref S[653], J.F1((_43, q_208) => (Val)(((J.N(J.Get(q_208, N.s, ref S[659])) * (J.Xn(J.Get(pl_203, N.pos, ref S[660]), ref S[661]) - J.Xn(J.Get(self, N.c, ref S[662]), ref S[663]))) > 0d))));
if ((J.T(near_207) && (Lib.Random() < 0.7d))) { _ = (a_205 = near_207);
}
}
_ = (J.N(J.Set(self, N.turn, ref S[665], J.N(J.Get(self, N.turn, ref S[664])) + 1d)) - 1d);
if (J.Eq(k_202, (Val)("slam"))) { _ = J.M(a_205, N.set, ref S[666], "rise");
_ = J.M(self, N.say, ref S[667], "slam");
} else if (J.Eq(k_202, (Val)("sweep"))) { _ = J.M(a_205, N.set, ref S[668], "wind");
_ = J.Set(a_205, N.zc, ref S[673], clamp_23(((J.Zn(J.Get(pl_203, N.pos, ref S[669]), ref S[670]) - J.Zn(J.Get(self, N.c, ref S[671]), ref S[672])) - 5d), (-24d), 20d));
_ = J.M(self, N.say, ref S[674], "sweep");
} else { _ = J.M(a_205, N.set, ref S[675], "reach");
_ = J.M(self, N.say, ref S[676], "grab");
}

_ = M_audio.sfx_20((Val)("growl"), default(Val));
_ = J.Set(self, N.gap, ref S[678], (J.Eq(J.Get(self, N.n, ref S[677]), (Val)(2d)) ? 1.5d : 2.2d));
return default(Val);
}
public static Val Giant_38_arm(Val self, Val a_209, Val dt_210) { Val G_211 = J.Get(self, N.G, ref S[679]);
Val pl_212 = J.Get(G_211, N.player, ref S[680]);
Val p_213 = J.Get(pl_212, N.pos, ref S[681]);
Val C_214 = J.Get(self, N.c, ref S[682]);
Val t_215 = J.Set(a_209, N.t, ref S[684], J.Add(J.Get(a_209, N.t, ref S[683]), dt_210));
double hx_216 = (J.Xn(p_213, ref S[685]) - J.Xn(J.Get(a_209, N.pos, ref S[686]), ref S[687]));
double hz_217 = (J.Zn(p_213, ref S[688]) - J.Zn(J.Get(a_209, N.pos, ref S[689]), ref S[690]));
double d_218 = Lib.Hypot(hx_216, hz_217);
double curl_219 = 0.3d;
double k_220 = 0d;
double roll_221 = 0d;
double yaw_222 = (Lib.Atan2((J.Xn(J.Get(a_209, N.pos, ref S[691]), ref S[692]) - J.Xn(J.Get(a_209, N.S, ref S[693]), ref S[694])), (J.Zn(J.Get(a_209, N.pos, ref S[695]), ref S[696]) - J.Zn(J.Get(a_209, N.S, ref S[697]), ref S[698]))) * 0.8d);
double sh_223 = 0d;
double shr_224 = 0d;
_ = J.Set(a_209, N.wet, ref S[700], Lib.Max(0d, (J.N(J.Get(a_209, N.wet, ref S[699])) - J.N(dt_210))));
double L_225 = Lib.Min(1d, (J.N(dt_210) * 3d));
if (J.Eq(J.Get(a_209, N.mode, ref S[701]), (Val)("idle"))) { _ = J.M(a_209, N.to, ref S[702], J.X(J.Get(a_209, N.home, ref S[703]), ref S[704]), (J.Yn(J.Get(a_209, N.home, ref S[705]), ref S[706]) + (Lib.Sin(J.N(J.Add((Val)((J.N(J.Get(self, N.t, ref S[707])) * 0.9d)), J.Get(a_209, N.s, ref S[708])))) * 1.6d)), (J.Zn(J.Get(a_209, N.home, ref S[709]), ref S[710]) + (Lib.Sin(((J.N(J.Get(self, N.t, ref S[711])) * 0.6d) + (J.N(J.Get(a_209, N.s, ref S[712])) * 2d))) * 1.5d)), Lib.Min(1d, (J.N(dt_210) * 2d)));
_ = (k_220 = 0.35d);
} else if (J.Eq(J.Get(a_209, N.mode, ref S[713]), (Val)("gone"))) { if ((J.N(t_215) > 7d)) { _ = J.Set(J.Get(a_209, N.g, ref S[715]), N.visible, ref S[716], true);
_ = J.M(a_209, N.release, ref S[717], true);
_ = J.Set(J.Tmp(out Val t58, J.M(J.Get(a_209, N.pos, ref S[718]), N.copy, ref S[719], J.Get(a_209, N.home, ref S[720]))), N.y, ref S[722], (J.Yn(t58, ref S[721]) - 40d));
}
} else if (J.Eq(J.Get(a_209, N.mode, ref S[723]), (Val)("rise"))) { double lag_228 = Lib.Min(1d, (J.N(dt_210) * ((J.N(t_215) < 1.7d) ? 5d : 0d)));
double tx_229 = clamp_23((J.Xn(p_213, ref S[724]) + (J.Xn(J.Get(pl_212, N.vel, ref S[725]), ref S[726]) * 0.12d)), (J.Xn(C_214, ref S[727]) - 30d), (J.Xn(C_214, ref S[728]) + 30d));
double tz_230 = clamp_23((J.Zn(p_213, ref S[729]) + (J.Zn(J.Get(pl_212, N.vel, ref S[730]), ref S[731]) * 0.12d)), (J.Zn(C_214, ref S[732]) - 26d), (J.Zn(C_214, ref S[733]) + 22d));
_ = J.Set(J.Tmp(out Val t59, J.Get(a_209, N.spot, ref S[734])), N.x, ref S[738], (J.Xn(t59, ref S[735]) + ((tx_229 - J.Xn(J.Get(a_209, N.spot, ref S[736]), ref S[737])) * ((J.N(t_215) < 0.1d) ? 1d : lag_228))));
_ = J.Set(J.Tmp(out Val t60, J.Get(a_209, N.spot, ref S[739])), N.z, ref S[743], (J.Zn(t60, ref S[740]) + ((tz_230 - J.Zn(J.Get(a_209, N.spot, ref S[741]), ref S[742])) * ((J.N(t_215) < 0.1d) ? 1d : lag_228))));
_ = J.Set(J.Get(a_209, N.spot, ref S[750]), N.y, ref S[751], J.M(self, N.floor, ref S[745], J.X(J.Get(a_209, N.spot, ref S[746]), ref S[747]), J.Z(J.Get(a_209, N.spot, ref S[748]), ref S[749])));
_ = J.M(a_209, N.to, ref S[752], J.X(J.Get(a_209, N.spot, ref S[753]), ref S[754]), ((J.Yn(J.Get(a_209, N.spot, ref S[755]), ref S[756]) + 24d) + ((J.N(t_215) > 1.7d) ? ((J.N(t_215) - 1.7d) * 8d) : 0d)), J.Z(J.Get(a_209, N.spot, ref S[757]), ref S[758]), Lib.Min(1d, (J.N(dt_210) * 6d)));
_ = (curl_219 = (-0.06d));
_ = (sh_223 = Lib.Min(1d, (J.N(t_215) / 1.4d)));
_ = (shr_224 = 9d);
if ((J.N(t_215) > 2.15d)) { _ = J.M(a_209, N.set, ref S[759], "fall");
_ = M_audio.sfx_20((Val)("gust"), default(Val));
}
} else if (J.Eq(J.Get(a_209, N.mode, ref S[760]), (Val)("fall"))) { _ = (curl_219 = 0d);
_ = (sh_223 = 1d);
_ = (shr_224 = 8d);
_ = J.Set(J.Tmp(out Val t62, J.Get(a_209, N.pos, ref S[761])), N.y, ref S[763], (J.Yn(t62, ref S[762]) - (120d * J.N(dt_210))));
Val stone_231 = J.M(J.Get(J.Get(G_211, N.spells, ref S[764]), N.pillars, ref S[765]), N.find, ref S[766], J.F1((_45, q_233) => (Val)(((J.Gn(q_233, N.life, ref S[768]) > 0.05d) && (Lib.Hypot((J.Xn(q_233, ref S[775]) - J.Xn(J.Get(a_209, N.pos, ref S[776]), ref S[777])), (J.Zn(q_233, ref S[778]) - J.Zn(J.Get(a_209, N.pos, ref S[779]), ref S[780]))) < 7.5d)))));
Val rest_232 = J.Add((J.T(stone_231) ? J.Get(stone_231, N.top, ref S[781]) : J.Y(J.Get(a_209, N.spot, ref S[782]), ref S[783])), (Val)(PALM_35));
if ((J.Yn(J.Get(a_209, N.pos, ref S[786]), ref S[787]) <= J.N(rest_232))) { _ = J.Set(J.Get(a_209, N.pos, ref S[789]), N.y, ref S[790], rest_232);
if (J.T(stone_231)) { _ = J.M(self, N.jam, ref S[791], a_209, stone_231);
} else { _ = J.M(self, N.crash, ref S[792], a_209, d_218);
}
}
} else if (J.Eq(J.Get(a_209, N.mode, ref S[793]), (Val)("down"))) { _ = (curl_219 = 0.02d);
if ((J.N(t_215) > 0.9d)) { _ = J.M(a_209, N.set, ref S[794], "idle");
}
} else if (J.Eq(J.Get(a_209, N.mode, ref S[795]), (Val)("stuck"))) { _ = (curl_219 = 0.2d);
double left_234 = (STUCK_T_30 - J.N(t_215));
_ = J.Set(a_209, N.shake, ref S[797], ((left_234 < 3d) ? 1.6d : (0.5d + (0.4d * Lib.Sin((J.N(J.Get(self, N.t, ref S[796])) * 3d))))));
if ((J.Gn(J.Get(a_209, N.stone, ref S[800]), N.life, ref S[801]) > 0d)) { _ = J.Set(J.Get(a_209, N.stone, ref S[805]), N.life, ref S[806], Lib.Max(J.Gn(J.Get(a_209, N.stone, ref S[803]), N.life, ref S[804]), 0.5d));
}
if (((left_234 < 3d) && (J.N(J.Add((Val)(left_234), dt_210)) >= 3d))) { _ = M_audio.sfx_20((Val)("growl"), default(Val));
_ = J.M(J.Get(G_211, N.ui, ref S[807]), N.hint, ref S[808], "She's pulling loose!", 2.5d);
}
_ = J.M(self, N.lumps, ref S[809], a_209, dt_210);
if ((left_234 <= 0d)) { _ = J.Set(J.Get(a_209, N.stone, ref S[811]), N.life, ref S[812], 0.01d);
_ = J.M(a_209, N.release, ref S[813]);
_ = J.M(G_211, N.shake, ref S[814], 0.5d);
}
} else if (J.Eq(J.Get(a_209, N.mode, ref S[815]), (Val)("wind"))) { double x_235 = (J.Xn(C_214, ref S[816]) + (J.N(J.Get(a_209, N.s, ref S[817])) * 41d));
_ = J.Set(a_209, N.zc, ref S[822], (J.Gn(a_209, N.zc, ref S[818]) + ((clamp_23(((J.Zn(p_213, ref S[819]) - J.Zn(C_214, ref S[820])) - 5d), (-24d), 20d) - J.Gn(a_209, N.zc, ref S[821])) * Lib.Min(1d, (J.N(dt_210) * 1.5d)))));
_ = J.M(a_209, N.to, ref S[823], x_235, J.Add(J.Add(J.M(self, N.floor, ref S[824], (J.Xn(C_214, ref S[825]) + (J.N(J.Get(a_209, N.s, ref S[826])) * 36d)), (J.Zn(C_214, ref S[827]) + J.Gn(a_209, N.zc, ref S[828]))), (Val)(PALM_35)), (Val)(0.4d)), (J.Zn(C_214, ref S[829]) + J.Gn(a_209, N.zc, ref S[830])), Lib.Min(1d, (J.N(dt_210) * 4d)));
_ = (curl_219 = 0.04d);
_ = J.Set(a_209, N.shake, ref S[831], ((J.N(t_215) > 1d) ? 0.7d : 0d));
_ = (yaw_222 = (J.N(J.Get(a_209, N.s, ref S[832])) * (-0.25d)));
if ((J.N(t_215) > 1.7d)) { _ = J.M(a_209, N.set, ref S[833], "sweep");
_ = J.Set(a_209, N.shake, ref S[834], 0d);
_ = J.Set(a_209, N.v, ref S[835], 0d);
_ = M_audio.sfx_20((Val)("gust"), default(Val));
}
} else if (J.Eq(J.Get(a_209, N.mode, ref S[836]), (Val)("sweep"))) { _ = J.Set(a_209, N.v, ref S[838], Lib.Min(36d, J.N(J.Add(J.Get(a_209, N.v, ref S[837]), (Val)((J.N(dt_210) * 40d))))));
_ = J.Set(J.Tmp(out Val t67, J.Get(a_209, N.pos, ref S[839])), N.x, ref S[843], (J.Xn(t67, ref S[840]) - ((J.N(J.Get(a_209, N.s, ref S[841])) * J.N(J.Get(a_209, N.v, ref S[842]))) * J.N(dt_210))));
_ = J.Set(J.Tmp(out Val t68, J.Get(a_209, N.pos, ref S[844])), N.y, ref S[853], (J.Yn(t68, ref S[845]) + (((J.N(J.Add(J.Add(J.M(self, N.floor, ref S[846], J.X(J.Get(a_209, N.pos, ref S[847]), ref S[848]), J.Z(J.Get(a_209, N.pos, ref S[849]), ref S[850])), (Val)(PALM_35)), (Val)(0.4d))) - J.Yn(J.Get(a_209, N.pos, ref S[851]), ref S[852])) * L_225) * 3d)));
_ = (curl_219 = 0.02d);
_ = (yaw_222 = (J.N(J.Get(a_209, N.s, ref S[854])) * (-0.12d)));
_ = (roll_221 = (J.N(J.Get(a_209, N.s, ref S[855])) * (-0.07d)));
_ = J.M(self, N.skim, ref S[856], a_209, dt_210);
if (((((Math.Abs(hx_216) < 6.6d) && (hz_217 > (-7.5d))) && (hz_217 < 17d)) && (J.Yn(p_213, ref S[860]) < (J.Yn(J.Get(a_209, N.pos, ref S[861]), ref S[862]) + 1.9d)))) { _ = J.M(self, N.hit, ref S[863], (J.Xn(J.Get(a_209, N.pos, ref S[864]), ref S[865]) - (J.N(J.Get(a_209, N.s, ref S[866])) * (-4d))), J.Z(p_213, ref S[867]));
}
if (((J.N(J.Get(a_209, N.s, ref S[872])) * (J.Xn(J.Get(a_209, N.pos, ref S[873]), ref S[874]) - J.Xn(C_214, ref S[875]))) < (-42d))) { _ = J.M(a_209, N.set, ref S[876], "idle");
}
} else if (J.Eq(J.Get(a_209, N.mode, ref S[877]), (Val)("ice"))) { _ = J.Set(a_209, N.v, ref S[879], Lib.Max(0d, (J.N((J.T(out Val t69, J.Get(a_209, N.v, ref S[878])) ? t69 : (Val)(0d))) - (J.N(dt_210) * 60d))));
_ = J.Set(J.Tmp(out Val t70, J.Get(a_209, N.pos, ref S[880])), N.x, ref S[884], (J.Xn(t70, ref S[881]) - ((J.N(J.Get(a_209, N.s, ref S[882])) * J.N(J.Get(a_209, N.v, ref S[883]))) * J.N(dt_210))));
_ = (curl_219 = 0.02d);
_ = (yaw_222 = J.Gn(a_209, N.yaw, ref S[885]));
if (((ICE_T_31 - J.N(t_215)) < 2.5d)) { _ = J.Set(a_209, N.shake, ref S[886], 0.7d);
}
if ((J.N(t_215) > ICE_T_31)) { _ = M_audio.sfx_20((Val)("ice"), default(Val));
_ = M_fx.burst_22(J.Get(a_209, N.pos, ref S[887]), J.O(L15, 50d, 14677759d, 9d, 0.8d, 0.6d));
_ = J.M(a_209, N.release, ref S[888]);
}
} else if (J.Eq(J.Get(a_209, N.mode, ref S[889]), (Val)("reach"))) { double l_236 = (J.T(out double t71, d_218) ? t71 : 1d);
if ((J.N(t_215) < 2.4d)) { _ = J.M(a_209, N.to, ref S[890], ((J.Xn(p_213, ref S[891]) - ((hx_216 / l_236) * 9d)) + ((l_236 < 1d) ? 6d : 0d)), J.Add(J.M(self, N.floor, ref S[892], J.X(p_213, ref S[893]), J.Z(p_213, ref S[894])), (Val)(7.5d)), (J.Zn(p_213, ref S[895]) - Lib.Max(5d, ((Math.Abs(hz_217) / l_236) * 9d))), Lib.Min(1d, (J.N(dt_210) * 2.6d)));
}
_ = (curl_219 = (-0.1d));
_ = (k_220 = ((-0.75d) + (Lib.Sin((J.N(J.Get(self, N.t, ref S[896])) * 5d)) * 0.05d)));
_ = (yaw_222 = (Lib.Atan2(hx_216, hz_217) * 0.6d));
_ = (sh_223 = 0.6d);
_ = (shr_224 = 6d);
if ((J.N(t_215) > 2.4d)) { _ = J.M(J.Get(a_209, N.spot, ref S[897]), N.copy, ref S[898], p_213);
}
if ((J.N(t_215) > 2.75d)) { _ = J.M(a_209, N.set, ref S[899], "snap");
_ = M_audio.sfx_20((Val)("gust"), default(Val));
}
} else if (J.Eq(J.Get(a_209, N.mode, ref S[900]), (Val)("snap"))) { _ = J.M(a_209, N.to, ref S[901], J.X(J.Get(a_209, N.spot, ref S[902]), ref S[903]), (J.Yn(J.Get(a_209, N.spot, ref S[904]), ref S[905]) + 2.6d), J.Z(J.Get(a_209, N.spot, ref S[906]), ref S[907]), Lib.Min(1d, (J.N(dt_210) * 14d)));
_ = (curl_219 = Lib.Min(1d, (J.N(t_215) * 4.5d)));
_ = (k_220 = (-0.3d));
if (((J.N(t_215) > 0.24d) && !J.T(J.Get(a_209, N.did, ref S[908])))) { _ = J.Set(a_209, N.did, ref S[909], 1d);
if (((((d_218 < 6d) && (J.Yn(p_213, ref S[913]) < (J.Yn(J.Get(a_209, N.pos, ref S[914]), ref S[915]) + 4d))) && !(J.Gn(pl_212, N.iframes, ref S[917]) > 0d)) && !J.T(J.Get(pl_212, N.frozen, ref S[918])))) { _ = J.M(a_209, N.set, ref S[919], "hold");
_ = J.Set(a_209, N.did, ref S[920], 0d);
_ = J.M(pl_212, N.hurt, ref S[921], J.Get(a_209, N.pos, ref S[922]), G_211);
}
}
if ((J.N(t_215) > 0.9d)) { _ = J.Set(a_209, N.did, ref S[923], 0d);
_ = J.M(a_209, N.set, ref S[924], "idle");
}
} else if (J.Eq(J.Get(a_209, N.mode, ref S[925]), (Val)("hold"))) { _ = J.M(a_209, N.to, ref S[926], J.X(J.Get(a_209, N.spot, ref S[927]), ref S[928]), J.Add(J.M(self, N.floor, ref S[929], J.X(J.Get(a_209, N.spot, ref S[930]), ref S[931]), J.Z(J.Get(a_209, N.spot, ref S[932]), ref S[933])), (Val)(15d)), J.Z(J.Get(a_209, N.spot, ref S[934]), ref S[935]), Lib.Min(1d, (J.N(dt_210) * 5d)));
_ = (curl_219 = 0.85d);
_ = J.Set(a_209, N.shake, ref S[936], 0.8d);
_ = J.Set(J.Tmp(out Val t72, J.M(p_213, N.copy, ref S[937], J.Get(a_209, N.pos, ref S[938]))), N.y, ref S[940], (J.Yn(t72, ref S[939]) - 0.4d));
_ = J.M(J.Get(pl_212, N.vel, ref S[941]), N.set, ref S[942], 0d, 0d, 0d);
_ = J.Set(pl_212, N.grounded, ref S[943], false);
_ = J.Set(pl_212, N.iframes, ref S[945], Lib.Max(J.Gn(pl_212, N.iframes, ref S[944]), 0.3d));
if ((J.N(t_215) > 0.75d)) { double x_237 = (J.Xn(C_214, ref S[946]) - J.Xn(p_213, ref S[947]));
double z_238 = ((J.Zn(C_214, ref S[948]) + 10d) - J.Zn(p_213, ref S[949]));
double q_239 = (J.T(out double t73, Lib.Hypot(x_237, z_238)) ? t73 : 1d);
_ = J.M((Val)M_land.Land_6, N.fling, ref S[950], pl_212, ((x_237 / q_239) * 11d), 13d, ((z_238 / q_239) * 11d));
_ = J.Set(a_209, N.shake, ref S[951], 0d);
_ = M_audio.sfx_20((Val)("gust"), default(Val));
_ = J.M(a_209, N.set, ref S[952], "idle");
}
} else if (J.Eq(J.Get(a_209, N.mode, ref S[953]), (Val)("fist"))) { _ = (curl_219 = 1d);
Val y_240 = J.Add(J.M(self, N.floor, ref S[954], J.X(J.Get(a_209, N.spot, ref S[955]), ref S[956]), J.Z(J.Get(a_209, N.spot, ref S[957]), ref S[958])), (Val)(3.4d));
_ = J.M(a_209, N.to, ref S[959], J.X(J.Get(a_209, N.spot, ref S[960]), ref S[961]), y_240, J.Z(J.Get(a_209, N.spot, ref S[962]), ref S[963]), Lib.Min(1d, (J.N(dt_210) * 6d)));
_ = (yaw_222 = 0d);
double left_241 = (FIST_T_32 - J.N(t_215));
double f_242 = (Lib.Min(1d, (J.N(t_215) * 2d)) * ((left_241 < 2.5d) ? (0.7d + (0.3d * Lib.Sin((J.N(J.Get(self, N.t, ref S[964])) * 24d)))) : 1d));
_ = J.Set(a_209, N.shake, ref S[965], ((left_241 < 2.5d) ? 1.3d : 0.35d));
_ = J.Set(J.Tmp(out Val t74, J.M(J.Get(J.Get(a_209, N.fire, ref S[966]), N.position, ref S[967]), N.copy, ref S[968], J.Get(a_209, N.pos, ref S[969]))), N.y, ref S[971], (J.Yn(t74, ref S[970]) + 0.6d));
_ = J.M(J.Get(J.Get(a_209, N.fire, ref S[972]), N.scale, ref S[973]), N.setScalar, ref S[974], ((17d * f_242) + Lib.Sin((J.N(J.Get(self, N.t, ref S[975])) * 13d))));
_ = J.Set(J.Get(a_209, N.col, ref S[977]), N.visible, ref S[978], true);
_ = J.M(J.Get(J.Get(a_209, N.col, ref S[979]), N.position, ref S[980]), N.set, ref S[981], J.X(J.Get(a_209, N.pos, ref S[982]), ref S[983]), (J.N(y_240) - 3d), J.Z(J.Get(a_209, N.pos, ref S[984]), ref S[985]));
_ = J.M(self, N.hot, ref S[986], a_209, y_240, dt_210);
if ((left_241 <= 0d)) { _ = M_audio.sfx_20((Val)("pop"), default(Val));
_ = M_fx.burst_22(J.Get(a_209, N.pos, ref S[987]), J.O(L16, 40d, 9076880d, 6d, 1.2d, 0.9d, 4d));
_ = J.M(a_209, N.release, ref S[988]);
}
}












double e_226 = Lib.Min(1d, (J.N(dt_210) * 9d));
if (!J.Eq(J.Get(a_209, N.mode, ref S[989]), (Val)("ice"))) { _ = J.Set(a_209, N.curl, ref S[992], (J.Gn(a_209, N.curl, ref S[990]) + ((curl_219 - J.Gn(a_209, N.curl, ref S[991])) * e_226)));
_ = J.Set(a_209, N.k, ref S[995], J.Add(J.Get(a_209, N.k, ref S[993]), (Val)(((k_220 - J.N(J.Get(a_209, N.k, ref S[994]))) * e_226))));
_ = J.Set(a_209, N.roll, ref S[998], J.Add(J.Get(a_209, N.roll, ref S[996]), (Val)(((roll_221 - J.N(J.Get(a_209, N.roll, ref S[997]))) * e_226))));
_ = J.Set(a_209, N.yaw, ref S[1001], (J.Gn(a_209, N.yaw, ref S[999]) + (wrap_24((yaw_222 - J.Gn(a_209, N.yaw, ref S[1000]))) * e_226)));
}
Val M_227 = J.Get(J.Get(a_209, N.shade, ref S[1002]), N.material, ref S[1003]);
_ = J.Set(M_227, N.opacity, ref S[1006], J.Add(J.Get(M_227, N.opacity, ref S[1004]), (Val)((((sh_223 * 0.62d) - J.N(J.Get(M_227, N.opacity, ref S[1005]))) * Lib.Min(1d, (J.N(dt_210) * 8d))))));
_ = J.Set(J.Get(a_209, N.shade, ref S[1010]), N.visible, ref S[1011], (J.N(J.Get(M_227, N.opacity, ref S[1009])) > 0.02d));
if (J.T(J.Get(J.Get(a_209, N.shade, ref S[1012]), N.visible, ref S[1013]))) { Val q_243 = (J.Eq(J.Get(a_209, N.mode, ref S[1014]), (Val)("reach")) ? J.Get(a_209, N.pos, ref S[1015]) : J.Get(a_209, N.spot, ref S[1016]));
_ = J.M(J.Get(J.Get(a_209, N.shade, ref S[1017]), N.position, ref S[1018]), N.set, ref S[1019], J.X(q_243, ref S[1020]), J.Add(J.M(self, N.floor, ref S[1021], J.X(q_243, ref S[1022]), J.Z(q_243, ref S[1023])), (Val)(0.12d)), J.Z(q_243, ref S[1024]));
_ = J.M(J.Get(J.Get(a_209, N.shade, ref S[1025]), N.scale, ref S[1026]), N.set, ref S[1027], ((J.T(out double t77, shr_224) ? t77 : 8d) * (1.5d - (sh_223 * 0.5d))), 1d, ((J.T(out double t78, shr_224) ? t78 : 8d) * (1.7d - (sh_223 * 0.5d))));
}
_ = J.M(a_209, N.pose, ref S[1028], dt_210);
return default(Val);
}
public static Val Giant_38_hit(Val self, Val x_244, Val z_245) { Val G_246 = J.Get(self, N.G, ref S[1029]);
Val pl_247 = J.Get(G_246, N.player, ref S[1030]);
if (J.T(J.Get(J.Get(self, N.G, ref S[1031]), N.peace, ref S[1032]))) { return default(Val);
}
_ = J.M(v_19, N.set, ref S[1033], x_244, J.Y(J.Get(pl_247, N.pos, ref S[1034]), ref S[1035]), z_245);
if (J.T(J.M(pl_247, N.hurt, ref S[1036], v_19, G_246))) { _ = J.M(G_246, N.shake, ref S[1037], 0.5d);
}
return default(Val);
}
public static Val Giant_38_jam(Val self, Val a_248, Val stone_249) { Val G_250 = J.Get(self, N.G, ref S[1038]);
_ = M_audio.sfx_20((Val)("thud"), default(Val));
_ = M_audio.sfx_20((Val)("terra"), default(Val));
_ = J.M(G_250, N.hitStop, ref S[1039], 0.14d);
_ = J.M(G_250, N.shake, ref S[1040], 0.9d);
_ = M_input.rumble_8(1d, 1d, 400d);
_ = M_fx.burst_22(J.M(v_19, N.set, ref S[1041], J.X(J.Get(a_248, N.pos, ref S[1042]), ref S[1043]), (J.Yn(J.Get(a_248, N.pos, ref S[1044]), ref S[1045]) - 2d), J.Z(J.Get(a_248, N.pos, ref S[1046]), ref S[1047])), J.O(L17, 60d, 14272936d, 12d, 0.8d, 0.7d, true));
if ((J.N(J.Get(self, N.n, ref S[1049])) > 0d)) { _ = J.Set(stone_249, N.life, ref S[1050], 0.01d);
_ = J.M(self, N.say, ref S[1051], "learned");
_ = J.M(a_248, N.set, ref S[1052], "down");
return default(Val);
}
_ = J.Set(a_248, N.stone, ref S[1053], stone_249);
_ = J.Set(a_248, N.lumpT, ref S[1054], 2.2d);
_ = J.M(a_248, N.set, ref S[1055], "stuck");
_ = M_audio.sfx_20((Val)("growl"), default(Val));
_ = J.M(self, N.say, ref S[1056], "stuck");
_ = J.M(J.Get(G_250, N.ui, ref S[1057]), N.objective, ref S[1058], "Run up her arm, and tear a piece out of the crown", 9d);
return default(Val);
}
public static Val Giant_38_crash(Val self, Val a_251, Val d_252) { Val G_253 = J.Get(self, N.G, ref S[1059]);
Val p_254 = J.Get(J.Get(G_253, N.player, ref S[1060]), N.pos, ref S[1061]);
_ = J.M(a_251, N.set, ref S[1062], "down");
_ = M_audio.sfx_20((Val)("thud"), default(Val));
_ = M_audio.sfx_20((Val)("thunder"), default(Val));
_ = J.M(G_253, N.shake, ref S[1063], 1d);
_ = M_input.rumble_8(1d, 0.9d, 350d);
_ = M_fx.burst_22(J.M(J.M(v_19, N.copy, ref S[1064], J.Get(a_251, N.pos, ref S[1065])), N.setY, ref S[1066], (J.Yn(J.Get(a_251, N.spot, ref S[1067]), ref S[1068]) + 0.4d)), J.O(L17, 70d, 12099728d, 16d, 0.7d, 0.7d, true));
if (((((Math.Abs((J.Xn(p_254, ref S[1072]) - J.Xn(J.Get(a_251, N.pos, ref S[1073]), ref S[1074]))) < 6.6d) && ((J.Zn(p_254, ref S[1078]) - J.Zn(J.Get(a_251, N.pos, ref S[1079]), ref S[1080])) > (-7d))) && ((J.Zn(p_254, ref S[1084]) - J.Zn(J.Get(a_251, N.pos, ref S[1085]), ref S[1086])) < 17d)) && (J.Yn(p_254, ref S[1090]) < (J.Yn(J.Get(a_251, N.spot, ref S[1091]), ref S[1092]) + 6d)))) { _ = J.M(self, N.hit, ref S[1093], J.X(J.Get(a_251, N.pos, ref S[1094]), ref S[1095]), (J.Zn(J.Get(a_251, N.pos, ref S[1096]), ref S[1097]) - 4d));
}
Val m_255 = (Val)new Three.Mesh((J.T(out Val t79, J.Get(self, N.ringGeo, ref S[1098])) ? t79 : (Val)J.Set(self, N.ringGeo, ref S[1099], (Val)new Three.TorusGeometry(1d, 0.03d, 5d, 60d))), (Val)new Three.MeshBasicMaterial(J.O(L10, 16752720d)));
_ = J.Set(J.Get(m_255, N.rotation, ref S[1101]), N.x, ref S[1102], (Math.PI / 2d));
_ = J.Set(J.Get(m_255, N.userData, ref S[1104]), N.level, ref S[1105], "shell");
_ = J.Set(J.Get(m_255, N.userData, ref S[1107]), N.crisp, ref S[1108], true);
_ = J.M(J.Get(m_255, N.position, ref S[1109]), N.set, ref S[1110], J.X(J.Get(a_251, N.pos, ref S[1111]), ref S[1112]), (J.Yn(J.Get(a_251, N.spot, ref S[1113]), ref S[1114]) + 0.5d), J.Z(J.Get(a_251, N.pos, ref S[1115]), ref S[1116]));
_ = J.M(J.Get(G_253, N.scene, ref S[1117]), N.add, ref S[1118], m_255);
_ = J.M(J.Get(self, N.rings, ref S[1119]), N.push, ref S[1120], J.O(L18, m_255, 7d, false));
return default(Val);
}
public static Val Giant_38_lumps(Val self, Val a_256, Val dt_257) { Val G_258 = J.Get(self, N.G, ref S[1121]);
Val p_259 = J.Get(J.Get(G_258, N.player, ref S[1122]), N.pos, ref S[1123]);
Val R_260 = J.Get(a_256, N.ramps, ref S[1124]);
Val on_261 = (J.T(out Val t83, J.M(a_256, N.on, ref S[1125], p_259)) ? (Val)((J.Yn(p_259, ref S[1129]) > (J.Yn(J.Get(a_256, N.pos, ref S[1130]), ref S[1131]) + 1d))) : t83);
if ((((J.T(on_261) && (J.N(J.M(p_259, N.distanceTo, ref S[1134], J.Get(a_256, N.S, ref S[1135]))) > 24d)) && (J.Set(a_256, N.lumpT, ref S[1139], (J.Gn(a_256, N.lumpT, ref S[1138]) - J.N(dt_257))) <= 0d)) && (J.N(J.Get(a_256, N.t, ref S[1141])) < (STUCK_T_30 - 3d)))) { _ = J.Set(a_256, N.lumpT, ref S[1142], 2.8d);
Val m_262 = (Val)new Three.Mesh(J.Get(self, N.lumpGeo, ref S[1143]), J.Get(self, N.skin, ref S[1144]));
_ = J.Set(J.Get(m_262, N.userData, ref S[1146]), N.level, ref S[1147], "shell");
_ = J.Set(J.Get(m_262, N.userData, ref S[1149]), N.crisp, ref S[1150], true);
_ = J.M(J.Get(G_258, N.scene, ref S[1151]), N.add, ref S[1152], m_262);
_ = J.M(J.Get(a_256, N.lump, ref S[1153]), N.push, ref S[1154], J.O(L19, m_262, 0.97d, false));
_ = M_audio.sfx_20((Val)("pop"), default(Val));
}
{ double i_263 = (J.Len(J.Get(a_256, N.lump, ref S[1155])) - 1d);
for (; (i_263 >= 0d); i_263--) { { Val l_264 = J.At(J.Get(a_256, N.lump, ref S[1156]), i_263);
double len_265 = (J.N(J.M(J.Get(J.At(R_260, 2d), N.a, ref S[1157]), N.distanceTo, ref S[1158], J.Get(J.At(R_260, 2d), N.b, ref S[1159]))) + J.N(J.M(J.Get(J.At(R_260, 3d), N.a, ref S[1160]), N.distanceTo, ref S[1161], J.Get(J.At(R_260, 3d), N.b, ref S[1162]))));
_ = J.Set(l_264, N.s, ref S[1164], (J.N(J.Get(l_264, N.s, ref S[1163])) - ((J.N(dt_257) * 15d) / len_265)));
Val j_266 = ((J.N(J.Get(l_264, N.s, ref S[1166])) > 0.5d) ? J.At(R_260, 3d) : J.At(R_260, 2d));
double q_267 = ((J.N(J.Get(l_264, N.s, ref S[1168])) > 0.5d) ? ((J.N(J.Get(l_264, N.s, ref S[1169])) - 0.5d) * 2d) : (J.N(J.Get(l_264, N.s, ref S[1170])) * 2d));
_ = J.Set(J.Tmp(out Val t86, J.M(J.Get(J.Get(l_264, N.m, ref S[1171]), N.position, ref S[1172]), N.lerpVectors, ref S[1173], J.Get(j_266, N.a, ref S[1174]), J.Get(j_266, N.b, ref S[1175]), q_267)), N.y, ref S[1177], (J.Yn(t86, ref S[1176]) + 1.1d));
_ = J.Set(J.Tmp(out Val t87, J.Get(J.Get(l_264, N.m, ref S[1178]), N.rotation, ref S[1179])), N.x, ref S[1181], (J.Xn(t87, ref S[1180]) + (J.N(dt_257) * 9d)));
if ((!J.T(J.Get(l_264, N.hit, ref S[1182])) && (J.N(J.M(J.Get(J.Get(l_264, N.m, ref S[1189]), N.position, ref S[1190]), N.distanceTo, ref S[1191], J.M(J.M(v_19, N.copy, ref S[1192], p_259), N.setY, ref S[1193], (J.Yn(p_259, ref S[1194]) + 0.8d)))) < 1.7d))) { _ = J.Set(l_264, N.hit, ref S[1195], true);
if ((!J.T(J.Get(G_258, N.peace, ref S[1196])) && J.T(J.M(J.Get(G_258, N.player, ref S[1197]), N.hurt, ref S[1198], J.Get(J.Get(l_264, N.m, ref S[1199]), N.position, ref S[1200]), G_258)))) { _ = J.Set(J.Tmp(out Val t88, J.Get(J.Get(G_258, N.player, ref S[1201]), N.vel, ref S[1202])), N.x, ref S[1204], (J.Xn(t88, ref S[1203]) * 0.5d));
_ = J.Set(J.Tmp(out Val t89, J.Get(J.Get(G_258, N.player, ref S[1205]), N.vel, ref S[1206])), N.z, ref S[1208], (J.Zn(t89, ref S[1207]) * 0.6d));
}
_ = J.Set(l_264, N.s, ref S[1209], 0d);
_ = M_fx.burst_22(J.Get(J.Get(l_264, N.m, ref S[1210]), N.position, ref S[1211]), J.O(L15, 20d, 6970000d, 6d, 0.6d, 0.6d));
}
if (((J.N(J.Get(l_264, N.s, ref S[1213])) < 0.02d) || !m2_39(l_264))) { _ = J.M(J.Get(G_258, N.scene, ref S[1214]), N.remove, ref S[1215], J.Get(l_264, N.m, ref S[1216]));
_ = J.M(J.Get(a_256, N.lump, ref S[1217]), N.splice, ref S[1218], i_263, 1d);
}
} } }
return default(Val);
}
public static Val Giant_38_skim(Val self, Val a_268, Val dt_269) { { double i_270 = 0d;
for (; (i_270 < 3d); i_270++) { { if ((Lib.Random() < (J.N(dt_269) * 60d))) { _ = M_fx.spawn_19(J.M(v_19, N.set, ref S[1219], (J.Xn(J.Get(a_268, N.pos, ref S[1220]), ref S[1221]) - (J.N(J.Get(a_268, N.s, ref S[1222])) * 5d)), (J.Yn(J.Get(a_268, N.pos, ref S[1223]), ref S[1224]) - 1d), ((J.Zn(J.Get(a_268, N.pos, ref S[1225]), ref S[1226]) + (Lib.Random() * 20d)) - 6d)), J.O(L0, ((-J.N(J.Get(a_268, N.s, ref S[1227]))) * (6d + (Lib.Random() * 8d))), (3d + (Lib.Random() * 5d)), ((Lib.Random() - 0.5d) * 5d)), J.O(L20, ((J.N(J.Get(a_268, N.wet, ref S[1229])) > 0d) ? 10476799d : 13150352d), 0.6d, 0.6d, 14d));
}
} } }
return default(Val);
}
public static Val Giant_38_freeze(Val self, Val a_271) { Val G_272 = J.Get(self, N.G, ref S[1230]);
if ((!J.Eq(J.Get(a_271, N.mode, ref S[1231]), (Val)("sweep")) && !J.Eq(J.Get(a_271, N.mode, ref S[1232]), (Val)("wind")))) { return default(Val);
}
if (J.Eq(J.Get(a_271, N.mode, ref S[1233]), (Val)("wind"))) { _ = J.Set(a_271, N.v, ref S[1234], 0d);
}
_ = J.M(a_271, N.set, ref S[1235], "ice");
_ = J.Set(a_271, N.wet, ref S[1236], 0d);
_ = J.Set(a_271, N.cracks, ref S[1237], 0d);
_ = J.Set(a_271, N.shake, ref S[1238], 0d);
_ = J.M(a_271, N.dress, ref S[1239], J.Get(self, N.icy, ref S[1240]), J.Get(self, N.icy, ref S[1241]));
_ = M_audio.sfx_20((Val)("ice"), default(Val));
_ = J.M(G_272, N.hitStop, ref S[1242], 0.12d);
_ = J.M(G_272, N.shake, ref S[1243], 0.6d);
_ = M_input.rumble_8(0.9d, 0.6d, 350d);
_ = M_fx.burst_22(J.Get(a_271, N.pos, ref S[1244]), J.O(L15, 110d, 14677759d, 15d, 1d, 0.8d));
_ = J.M(self, N.say, ref S[1245], "ice");
_ = J.M(J.Get(G_272, N.ui, ref S[1246]), N.objective, ref S[1247], "Smash the ice! Jump, let go of the stick, and dodge to slam down", 9d);
return default(Val);
}
public static Val Giant_38_shatter(Val self, Val a_273) { Val R_276 = default(Val);
Val G_274 = J.Get(self, N.G, ref S[1248]);
Val pl_275 = J.Get(G_274, N.player, ref S[1249]);
_ = M_audio.sfx_20((Val)("ice"), default(Val));
_ = M_audio.sfx_20((Val)("thunder"), default(Val));
_ = M_audio.sfx_20((Val)("growl"), default(Val));
_ = J.M(G_274, N.hitStop, ref S[1250], 0.16d);
_ = J.M(G_274, N.slowMo, ref S[1251], 0.5d);
_ = J.M(G_274, N.shake, ref S[1252], 1d);
_ = M_input.rumble_8(1d, 1d, 700d);
_ = J.M(J.Get(G_274, N.ui, ref S[1253]), N.flash, ref S[1254], 0.25d, "#e8f8ff");
R_276 = J.Get(a_273, N.ramps, ref S[1255]);
_ = J.M(J.Get(self, N.bits, ref S[1256]), N.forEach, ref S[1257], J.F2((_53, q_277, i_278) => { double k_279 = ((J.N(i_278) / J.Len(J.Get(self, N.bits, ref S[1258]))) * 4d);
Val r_280 = J.At(R_276, Lib.Min(3d, Math.Floor(k_279)));
_ = J.M(J.M(J.Get(J.Get(q_277, N.m, ref S[1259]), N.position, ref S[1260]), N.lerpVectors, ref S[1261], J.Get(r_280, N.a, ref S[1262]), J.Get(r_280, N.b, ref S[1263]), (k_279 % 1d)), N.add, ref S[1264], J.M(v_19, N.set, ref S[1265], ((Lib.Random() - 0.5d) * 6d), (Lib.Random() * 3d), ((Lib.Random() - 0.5d) * 6d)));
_ = J.M(J.Get(J.Get(q_277, N.m, ref S[1266]), N.scale, ref S[1267]), N.setScalar, ref S[1268], (0.25d + (Lib.Random() * 0.8d)));
_ = J.M(J.Get(q_277, N.vel, ref S[1269]), N.set, ref S[1270], ((Lib.Random() - 0.5d) * 22d), (8d + (Lib.Random() * 16d)), ((Lib.Random() - 0.3d) * 22d));
_ = J.Set(q_277, N.t, ref S[1271], 0d);
_ = J.Set(J.Get(q_277, N.m, ref S[1273]), N.visible, ref S[1274], true);
return default(Val);
}));
{ double i_281 = 0d;
for (; (i_281 < 4d); i_281++) { { _ = M_fx.burst_22(J.Get(J.At(R_276, i_281), N.b, ref S[1275]), J.O(L15, 40d, 14677759d, 14d, 1.1d, 0.8d));
} } }
_ = J.M(a_273, N.release, ref S[1276], true);
_ = J.M(a_273, N.set, ref S[1277], "gone");
_ = J.Set(J.Get(a_273, N.g, ref S[1279]), N.visible, ref S[1280], false);
{ Arr t92 = J.It(R_276); for (int it92 = 0; it92 < t92.n; it92++) { Val r_282 = t92.a[it92];
{ _ = J.Set(r_282, N.w, ref S[1281], (-1d));
} } }
if ((J.T(J.Get(pl_275, N.grounded, ref S[1282])) || (J.N(J.M(J.Get(pl_275, N.pos, ref S[1286]), N.distanceTo, ref S[1287], J.Get(a_273, N.pos, ref S[1288]))) < 12d))) { _ = J.M((Val)M_land.Land_6, N.fling, ref S[1289], pl_275, 0d, 16d, 5d);
}
_ = J.Set(self, N.reel, ref S[1290], 2.2d);
_ = J.M(self, N.shed, ref S[1291]);
return default(Val);
}
public static Val Giant_38_shed(Val self) { Val i_283 = J.M(self, N.near, ref S[1292], J.Get(J.Get(J.Get(self, N.G, ref S[1293]), N.player, ref S[1294]), N.pos, ref S[1295]));
Val q_284 = J.GetK(J.Get(self, N.gems, ref S[1296]), i_283);
if ((J.T(J.Get(self, N.carry, ref S[1297])) || J.T(J.Get(self, N.drop, ref S[1298])))) { return default(Val);
}
_ = J.M(J.Get(q_284, N.o, ref S[1299]), N.getWorldPosition, ref S[1300], v_19);
_ = J.Set(q_284, N.on, ref S[1301], false);
_ = J.Set(J.Get(q_284, N.o, ref S[1303]), N.visible, ref S[1304], false);
Val C_285 = J.Get(self, N.c, ref S[1305]);
Val p_286 = J.Get(J.Get(J.Get(self, N.G, ref S[1306]), N.player, ref S[1307]), N.pos, ref S[1308]);
double a_287 = (Lib.Random() * TAU_22);
double x_288 = clamp_23((J.Xn(p_286, ref S[1309]) + (Lib.Cos(a_287) * 14d)), (J.Xn(C_285, ref S[1310]) - 26d), (J.Xn(C_285, ref S[1311]) + 26d));
double z_289 = clamp_23((J.Zn(p_286, ref S[1312]) + (Lib.Sin(a_287) * 14d)), (J.Zn(C_285, ref S[1313]) - 20d), (J.Zn(C_285, ref S[1314]) + 24d));
double T_290 = 2d;
_ = J.Set(self, N.drop, ref S[1320], J.O(L21, i_283, J.M(v_19, N.clone, ref S[1315]), (Val)new Three.Vector3(((x_288 - J.Xn(v_19, ref S[1316])) / T_290), (((J.N(J.M(self, N.floor, ref S[1317], x_288, z_289)) - J.Yn(v_19, ref S[1318])) + (((0.5d * 20d) * T_290) * T_290)) / T_290), ((z_289 - J.Zn(v_19, ref S[1319])) / T_290)), 0d, 0d));
_ = J.M(J.Get(J.Get(self, N.G, ref S[1321]), N.ui, ref S[1322]), N.objective, ref S[1323], "Catch the piece before she picks it up!", 8d);
return default(Val);
}
public static Val Giant_38_near(Val self, Val p_291) { Val b_292 = default(Val);
double bd_293 = default(double);
b_292 = (Val)((-1d));
bd_293 = 1000000000d;
_ = J.M(J.Get(self, N.gems, ref S[1324]), N.forEach, ref S[1325], J.F2((_56, q_294, i_295) => { if (!J.T(J.Get(q_294, N.on, ref S[1326]))) { return default(Val);
}
double d_296 = J.N(J.M(J.M(J.Get(q_294, N.o, ref S[1327]), N.getWorldPosition, ref S[1328], w_20), N.distanceTo, ref S[1329], p_291));
if ((d_296 < bd_293)) { _ = (bd_293 = d_296);
_ = (b_292 = i_295);
}
return default(Val);
}));
_ = J.Set(self, N.nd, ref S[1330], bd_293);
return b_292;
}
public static Val Giant_38_hot(Val self, Val a_297, Val y_298, Val dt_299) { Val G_300 = J.Get(self, N.G, ref S[1331]);
Val pl_301 = J.Get(G_300, N.player, ref S[1332]);
Val p_302 = J.Get(pl_301, N.pos, ref S[1333]);
{ double i_303 = 0d;
for (; (i_303 < 3d); i_303++) { { if ((Lib.Random() < (J.N(dt_299) * 60d))) { double q_304 = (Lib.Random() * TAU_22);
double r_305 = (Lib.Random() * HOT_R_33);
_ = M_fx.spawn_19(J.M(v_19, N.set, ref S[1334], (J.Xn(J.Get(a_297, N.pos, ref S[1335]), ref S[1336]) + (Lib.Cos(q_304) * r_305)), J.Add(y_298, (Val)((Lib.Random() * 30d))), (J.Zn(J.Get(a_297, N.pos, ref S[1337]), ref S[1338]) + (Lib.Sin(q_304) * r_305))), J.O(L0, ((-Lib.Sin(q_304)) * 2d), 14d, (Lib.Cos(q_304) * 2d)), J.O(L22, ((Lib.Random() < 0.5d) ? 16751162d : 16767120d), 1.1d, 0.5d));
}
} } }
if ((((((Lib.Hypot((J.Xn(p_302, ref S[1345]) - J.Xn(J.Get(a_297, N.pos, ref S[1346]), ref S[1347])), (J.Zn(p_302, ref S[1348]) - J.Zn(J.Get(a_297, N.pos, ref S[1349]), ref S[1350]))) < HOT_R_33) && (J.Yn(p_302, ref S[1354]) < ((J.Yn(J.Get(self, N.c, ref S[1355]), ref S[1356]) + HOT_TOP_34) - 4d))) && !J.T(J.Get(pl_301, N.pound, ref S[1357]))) && !J.T(J.Get(self, N.carry, ref S[1358]))) && (J.N(J.Get(a_297, N.t, ref S[1360])) > 0.5d))) { _ = J.Set(pl_301, N.lift, ref S[1362], Lib.Max(J.N(J.Get(pl_301, N.lift, ref S[1361])), 21d));
_ = J.Set(pl_301, N.airDodged, ref S[1363], false);
_ = J.Set(pl_301, N.airDodges, ref S[1364], 0d);
_ = J.Set(pl_301, N.gustJumped, ref S[1365], false);
_ = J.Set(pl_301, N.longJ, ref S[1366], false);
if (J.T(J.Get(pl_301, N.grounded, ref S[1367]))) { _ = J.Set(J.Get(pl_301, N.vel, ref S[1369]), N.y, ref S[1370], 10d);
_ = J.Set(pl_301, N.grounded, ref S[1371], false);
_ = J.Set(pl_301, N.standingOn, ref S[1372], Val.Null);
_ = J.Set(pl_301, N.airT, ref S[1373], 0.13d);
_ = M_audio.sfx_20((Val)("glide"), default(Val));
}
_ = J.Set(pl_301, N.launched, ref S[1374], true);
}
return default(Val);
}
public static Val Giant_38_fill(Val self, Val a_306) { Val G_307 = J.Get(self, N.G, ref S[1375]);
_ = J.M(a_306, N.set, ref S[1376], "fist");
_ = J.Set(a_306, N.did, ref S[1377], 0d);
Val C_308 = J.Get(self, N.c, ref S[1378]);
_ = J.M(J.Get(a_306, N.spot, ref S[1379]), N.set, ref S[1380], clamp_23(J.Xn(J.Get(a_306, N.pos, ref S[1381]), ref S[1382]), (J.Xn(C_308, ref S[1383]) - 20d), (J.Xn(C_308, ref S[1384]) + 20d)), 0d, clamp_23(J.Zn(J.Get(a_306, N.pos, ref S[1385]), ref S[1386]), (J.Zn(C_308, ref S[1387]) - 18d), (J.Zn(C_308, ref S[1388]) - 6d)));
_ = M_audio.sfx_20((Val)("ember"), default(Val));
_ = M_audio.sfx_20((Val)("growl"), default(Val));
_ = J.M(G_307, N.shake, ref S[1389], 0.5d);
_ = M_input.rumble_8(0.7d, 0.7d, 300d);
_ = M_fx.burst_22(J.Get(a_306, N.pos, ref S[1390]), J.O(L15, 60d, 16752704d, 9d, 0.8d, 0.7d));
_ = J.M(self, N.say, ref S[1391], "fist");
_ = J.M(J.Get(G_307, N.ui, ref S[1392]), N.objective, ref S[1393], "Ride the hot air up to her crown", 9d);
return default(Val);
}
public static Val Giant_38_tear(Val self, Val i_309) { Val G_310 = J.Get(self, N.G, ref S[1394]);
Val pl_311 = J.Get(G_310, N.player, ref S[1395]);
Val q_312 = J.GetK(J.Get(self, N.gems, ref S[1396]), i_309);
_ = J.M(J.Get(q_312, N.o, ref S[1397]), N.getWorldPosition, ref S[1398], v_19);
_ = J.Set(q_312, N.on, ref S[1399], false);
_ = J.Set(J.Get(q_312, N.o, ref S[1401]), N.visible, ref S[1402], false);
_ = J.M(self, N.take, ref S[1403], i_309);
_ = J.M(G_310, N.hitStop, ref S[1404], 0.18d);
_ = J.M(G_310, N.slowMo, ref S[1405], 0.7d);
_ = J.M(G_310, N.shake, ref S[1406], 0.8d);
_ = M_input.rumble_8(1d, 1d, 600d);
_ = J.M(J.Get(G_310, N.ui, ref S[1407]), N.flash, ref S[1408], 0.3d, "#fff0c0");
_ = M_fx.burst_22(v_19, J.O(L15, 120d, 16767370d, 16d, 1.2d, 0.8d));
_ = M_audio.sfx_20((Val)("growl"), default(Val));
_ = J.Set(self, N.reel, ref S[1409], 2.6d);
{ Arr t96 = J.It(J.Get(self, N.arms, ref S[1410])); for (int it96 = 0; it96 < t96.n; it96++) { Val a_316 = t96.a[it96];
{ if (J.T(J.Get(a_316, N.held, ref S[1411]))) { if (J.T(J.Get(a_316, N.stone, ref S[1412]))) { _ = J.Set(J.Get(a_316, N.stone, ref S[1416]), N.life, ref S[1417], Lib.Min(J.Gn(J.Get(a_316, N.stone, ref S[1414]), N.life, ref S[1415]), 0.01d));
}
_ = J.M(a_316, N.release, ref S[1418], true);
}
} } }
double x_313 = (J.Xn(J.Get(self, N.c, ref S[1419]), ref S[1420]) - J.Xn(J.Get(pl_311, N.pos, ref S[1421]), ref S[1422]));
double z_314 = ((J.Zn(J.Get(self, N.c, ref S[1423]), ref S[1424]) + 6d) - J.Zn(J.Get(pl_311, N.pos, ref S[1425]), ref S[1426]));
double d_315 = (J.T(out double t98, Lib.Hypot(x_313, z_314)) ? t98 : 1d);
_ = J.M((Val)M_land.Land_6, N.fling, ref S[1427], pl_311, ((x_313 / d_315) * 17d), 15d, ((z_314 / d_315) * 17d));
_ = J.Set(pl_311, N.flingV, ref S[1428], 17d);
_ = J.Set(pl_311, N.yaw, ref S[1429], Lib.Atan2(x_313, z_314));
_ = J.Set(pl_311, N.iframes, ref S[1430], 1.5d);
return default(Val);
}
public static Val Giant_38_take(Val self, Val i_317) { Val G_318 = J.Get(self, N.G, ref S[1431]);
_ = J.Set(self, N.carry, ref S[1432], J.O(L23, i_317));
_ = J.Set(self, N.drop, ref S[1433], Val.Null);
_ = J.Set(J.Get(self, N.piece, ref S[1435]), N.visible, ref S[1436], true);
_ = M_audio.sfx_20((Val)("wisp"), default(Val));
_ = M_audio.sfx_20((Val)("chime"), default(Val));
_ = J.Set(self, N.gap, ref S[1437], 3d);
_ = J.M(self, N.say, ref S[1438], "got");
_ = J.M(J.Get(G_318, N.ui, ref S[1439]), N.objective, ref S[1440], "Slam it into a hole in the shell", 9d);
return default(Val);
}
public static Val Giant_38_slot(Val self, Val p_319) { Val b_320 = Val.Null;
double bd_321 = 6.2d;
{ Arr t100 = J.It(J.Get(self, N.holes, ref S[1441])); for (int it100 = 0; it100 < t100.n; it100++) { Val h_322 = t100.a[it100];
{ if (!J.T(J.Get(h_322, N.on, ref S[1442]))) { double d_323 = Lib.Hypot((J.Xn(p_319, ref S[1443]) - J.Xn(J.Get(h_322, N.p, ref S[1444]), ref S[1445])), (J.Zn(p_319, ref S[1446]) - J.Zn(J.Get(h_322, N.p, ref S[1447]), ref S[1448])));
if (((d_323 < bd_321) && (Math.Abs((J.Yn(p_319, ref S[1452]) - J.Yn(J.Get(h_322, N.p, ref S[1453]), ref S[1454]))) < 4d))) { _ = (bd_321 = d_323);
_ = (b_320 = h_322);
}
}
} } }
return b_320;
}
public static Val Giant_38_home(Val self, Val h_324) { Val G_325 = J.Get(self, N.G, ref S[1455]);
Val pl_326 = J.Get(G_325, N.player, ref S[1456]);
Val S_327 = J.Get(self, N.S, ref S[1457]);
_ = J.M((J.T(out Val t101, J.Get(S_327, N.gone, ref S[1458])) ? t101 : (Val)J.Set(S_327, N.gone, ref S[1459], J.A())), N.push, ref S[1460], J.Get(J.Get(self, N.carry, ref S[1461]), N.i, ref S[1462]));
_ = J.Set(self, N.carry, ref S[1463], Val.Null);
_ = J.Set(J.Get(self, N.piece, ref S[1465]), N.visible, ref S[1466], false);
_ = J.Set(h_324, N.on, ref S[1467], true);
_ = J.Set(J.Get(h_324, N.seat, ref S[1469]), N.visible, ref S[1470], true);
_ = (J.N(J.Set(S_327, N.n, ref S[1472], J.N(J.Get(S_327, N.n, ref S[1471])) + 1d)) - 1d);
_ = M_audio.sfx_20((Val)("heart"), default(Val));
_ = M_audio.sfx_20((Val)("thunder"), default(Val));
_ = M_audio.sfx_20((Val)("brazier"), default(Val));
_ = J.M(G_325, N.hitStop, ref S[1473], 0.2d);
_ = J.M(G_325, N.slowMo, ref S[1474], 0.6d);
_ = J.M(G_325, N.shake, ref S[1475], 1d);
_ = M_input.rumble_8(1d, 1d, 900d);
_ = J.M(J.Get(G_325, N.ui, ref S[1476]), N.flash, ref S[1477], 0.4d, "#ffe0a0");
{ double i_328 = 0d;
for (; (i_328 < 26d); i_328++) { { double a_329 = ((i_328 / 26d) * TAU_22);
_ = M_fx.burst_22(J.M(v_19, N.set, ref S[1478], (J.Xn(J.Get(h_324, N.p, ref S[1479]), ref S[1480]) + (Lib.Cos(a_329) * 4d)), (J.Yn(J.Get(h_324, N.p, ref S[1481]), ref S[1482]) + 0.5d), (J.Zn(J.Get(h_324, N.p, ref S[1483]), ref S[1484]) + (Lib.Sin(a_329) * 4d))), J.O(L16, 7d, (J.T((i_328 % 2d)) ? 16756800d : 16770720d), 9d, 1.2d, 0.7d, 8d));
} } }
_ = J.Set(pl_326, N.hp, ref S[1487], Lib.Min(J.Gn(pl_326, N.maxHp, ref S[1485]), (J.Gn(pl_326, N.hp, ref S[1486]) + 2d)));
if ((J.N(J.M(J.Get(pl_326, N.pos, ref S[1491]), N.distanceTo, ref S[1492], J.Get(h_324, N.p, ref S[1493]))) < 6d)) { _ = J.M((Val)M_land.Land_6, N.fling, ref S[1494], pl_326, 0d, 14d, 0d);
}
{ Arr t104 = J.It(J.Get(self, N.arms, ref S[1495])); for (int it104 = 0; it104 < t104.n; it104++) { Val a_330 = t104.a[it104];
{ if ((!J.T(J.Get(a_330, N.held, ref S[1496])) && !J.Eq(J.Get(a_330, N.mode, ref S[1497]), (Val)("gone")))) { _ = J.M(a_330, N.set, ref S[1498], "idle");
}
} } }
_ = J.Set(self, N.reel, ref S[1499], 3d);
_ = J.Set(self, N.gap, ref S[1500], 4.5d);
_ = J.Set(self, N.turn, ref S[1501], 0d);
_ = J.M(G_325, N.save, ref S[1502]);
_ = J.M(J.Get(G_325, N.ui, ref S[1503]), N.objective, ref S[1504], string.Concat("Pieces home &nbsp; ", J.S(J.Get(S_327, N.n, ref S[1505])), " / ", J.S(NEED_29)), 6d);
if ((J.N(J.Get(S_327, N.n, ref S[1507])) >= NEED_29)) { _ = J.Set(self, N.wonT, ref S[1508], 0d);
}
return default(Val);
}
public static Val Giant_38_fireAt(Val self, Val pos_331) { if (!J.T(J.Get(self, N.here, ref S[1509]))) { return (Val)(false);
}
{ Arr t105 = J.It(J.Get(self, N.arms, ref S[1510])); for (int it105 = 0; it105 < t105.n; it105++) { Val a_332 = t105.a[it105];
{ double d_333 = J.N(J.M(pos_331, N.distanceTo, ref S[1511], J.Get(a_332, N.pos, ref S[1512])));
if ((J.Eq(J.Get(a_332, N.mode, ref S[1513]), (Val)("reach")) && (d_333 < 7.5d))) { _ = J.M(self, N.fill, ref S[1514], a_332);
return (Val)(true);
}
if ((J.Eq(J.Get(a_332, N.mode, ref S[1515]), (Val)("ice")) && (d_333 < 9d))) { _ = (J.N(J.Set(a_332, N.cracks, ref S[1517], J.N(J.Get(a_332, N.cracks, ref S[1516])) + 1d)) - 1d);
_ = M_audio.sfx_20((Val)("ice"), default(Val));
_ = M_fx.burst_22(pos_331, J.O(L15, 24d, 14677759d, 7d, 0.6d, 0.5d));
_ = J.Set(a_332, N.shake, ref S[1518], 0.6d);
if ((J.N(J.Get(a_332, N.cracks, ref S[1520])) >= 4d)) { _ = J.M(self, N.shatter, ref S[1521], a_332);
}
return (Val)(true);
}
} } }
return (Val)(false);
}
public static Val Giant_38_waterAt(Val self, Val pos_334, Val r_335) { if (!J.T(J.Get(self, N.here, ref S[1522]))) { return (Val)(false);
}
bool hit_336 = false;
{ Arr t106 = J.It(J.Get(self, N.arms, ref S[1523])); for (int it106 = 0; it106 < t106.n; it106++) { Val a_337 = t106.a[it106];
{ if ((((((J.Eq(J.Get(a_337, N.mode, ref S[1524]), (Val)("wind")) || J.Eq(J.Get(a_337, N.mode, ref S[1525]), (Val)("sweep"))) && (Math.Abs((J.Xn(pos_334, ref S[1529]) - J.Xn(J.Get(a_337, N.pos, ref S[1530]), ref S[1531]))) < J.N(J.Add((Val)(8d), r_335)))) && ((J.Zn(pos_334, ref S[1535]) - J.Zn(J.Get(a_337, N.pos, ref S[1536]), ref S[1537])) > ((-9d) - J.N(r_335)))) && ((J.Zn(pos_334, ref S[1541]) - J.Zn(J.Get(a_337, N.pos, ref S[1542]), ref S[1543])) < J.N(J.Add((Val)(18d), r_335)))) && (Math.Abs((J.Yn(pos_334, ref S[1547]) - J.Yn(J.Get(a_337, N.pos, ref S[1548]), ref S[1549]))) < 8d))) { _ = J.Set(a_337, N.wet, ref S[1550], 7d);
_ = (hit_336 = true);
_ = M_fx.burst_22(J.Get(a_337, N.pos, ref S[1551]), J.O(L16, 60d, 10476799d, 9d, 0.7d, 0.6d, 2d));
_ = M_audio.sfx_20((Val)("splash"), default(Val));
}
} } }
return (Val)(hit_336);
}
public static Val Giant_38_gust(Val self, Val pl_338, Val f_339) { if (!J.T(J.Get(self, N.here, ref S[1552]))) { return default(Val);
}
{ Arr t107 = J.It(J.Get(self, N.arms, ref S[1553])); for (int it107 = 0; it107 < t107.n; it107++) { Val a_340 = t107.a[it107];
{ if ((J.N(J.Get(a_340, N.wet, ref S[1555])) > 0d)) { double x_341 = (J.Xn(J.Get(a_340, N.pos, ref S[1556]), ref S[1557]) - J.Xn(J.Get(pl_338, N.pos, ref S[1558]), ref S[1559]));
double z_342 = ((J.Zn(J.Get(a_340, N.pos, ref S[1560]), ref S[1561]) + 4d) - J.Zn(J.Get(pl_338, N.pos, ref S[1562]), ref S[1563]));
double d_343 = (J.T(out double t108, Lib.Hypot(x_341, z_342)) ? t108 : 1d);
if (((d_343 < 26d) && ((d_343 < 9d) || ((((x_341 * J.Xn(f_339, ref S[1566])) + (z_342 * J.Zn(f_339, ref S[1567]))) / d_343) > 0.35d)))) { _ = J.M(self, N.freeze, ref S[1568], a_340);
}
}
} } }
return default(Val);
}
public static Val Giant_38_pound(Val self, Val p_344, Val r_345) { if (!J.T(J.Get(self, N.here, ref S[1569]))) { return default(Val);
}
{ Arr t109 = J.It(J.Get(self, N.arms, ref S[1570])); for (int it109 = 0; it109 < t109.n; it109++) { Val a_346 = t109.a[it109];
{ if ((J.Eq(J.Get(a_346, N.mode, ref S[1571]), (Val)("ice")) && (J.T(J.M(a_346, N.on, ref S[1572], p_344)) || (Lib.Hypot((J.Xn(p_344, ref S[1579]) - J.Xn(J.Get(a_346, N.pos, ref S[1580]), ref S[1581])), (J.Zn(p_344, ref S[1582]) - J.Zn(J.Get(a_346, N.pos, ref S[1583]), ref S[1584]))) < J.N(J.Add((Val)(9d), r_345)))))) { _ = J.M(self, N.shatter, ref S[1585], a_346);
return default(Val);
}
} } }
if (J.T(J.Get(self, N.carry, ref S[1586]))) { Val h_347 = J.M(self, N.slot, ref S[1587], p_344);
if (J.T(h_347)) { _ = J.M(self, N.home, ref S[1588], h_347);
}
}
return default(Val);
}
public static Val Giant_38_solidHit(Val self, Val pos_348) { return (J.T(out Val t110, J.Get(self, N.here, ref S[1589])) ? J.M(J.Get(self, N.arms, ref S[1590]), N.some, ref S[1591], J.F1((_68, a_349) => (J.T(out Val t111, (J.T(out Val t112, (J.T(out Val t113, (J.T(out Val t114, J.M(J.A("wind", "sweep", "ice", "reach"), N.includes, ref S[1592], J.Get(a_349, N.mode, ref S[1593]))) ? (Val)((Math.Abs((J.Xn(pos_348, ref S[1597]) - J.Xn(J.Get(a_349, N.pos, ref S[1598]), ref S[1599]))) < 7d)) : t114)) ? (Val)(((J.Zn(pos_348, ref S[1603]) - J.Zn(J.Get(a_349, N.pos, ref S[1604]), ref S[1605])) > (-8d))) : t113)) ? (Val)(((J.Zn(pos_348, ref S[1609]) - J.Zn(J.Get(a_349, N.pos, ref S[1610]), ref S[1611])) < 15d)) : t112)) ? (Val)((Math.Abs((J.Yn(pos_348, ref S[1615]) - J.Yn(J.Get(a_349, N.pos, ref S[1616]), ref S[1617]))) < 3.4d)) : t111))) : t110);
}
public static Val Giant_38_targets(Val self, Val consider_350, Val fire_351, Val water_352) { if (!J.T(J.Get(self, N.here, ref S[1618]))) { return default(Val);
}
{ Arr t115 = J.It(J.Get(self, N.arms, ref S[1619])); for (int it115 = 0; it115 < t115.n; it115++) { Val a_353 = t115.a[it115];
{ if ((J.T(fire_351) && J.Eq(J.Get(a_353, N.mode, ref S[1620]), (Val)("reach")))) { _ = J.C(consider_350, J.M(J.Get(a_353, N.pos, ref S[1621]), N.clone, ref S[1622]), 0.9d);
}
if ((J.T(fire_351) && J.Eq(J.Get(a_353, N.mode, ref S[1623]), (Val)("ice")))) { _ = J.C(consider_350, J.M(J.Get(a_353, N.pos, ref S[1624]), N.clone, ref S[1625]), 0.3d);
}
if ((J.T(water_352) && (J.Eq(J.Get(a_353, N.mode, ref S[1626]), (Val)("wind")) || J.Eq(J.Get(a_353, N.mode, ref S[1627]), (Val)("sweep"))))) { _ = J.C(consider_350, J.M(J.M(v_19, N.set, ref S[1628], (J.Xn(J.Get(a_353, N.pos, ref S[1629]), ref S[1630]) - (J.N(J.Get(a_353, N.s, ref S[1631])) * (J.Eq(J.Get(a_353, N.mode, ref S[1632]), (Val)("sweep")) ? 9d : 0d))), (J.Yn(J.Get(a_353, N.pos, ref S[1633]), ref S[1634]) + 1d), (J.Zn(J.Get(a_353, N.pos, ref S[1635]), ref S[1636]) + 5d)), N.clone, ref S[1637]), 1d);
}
} } }
return default(Val);
}
public static Val Giant_38_terraHere(Val self, Val p_354) { if (!J.T(J.Get(self, N.here, ref S[1638]))) { return (Val)(false);
}
Val a_355 = J.M(J.Get(self, N.arms, ref S[1639]), N.find, ref S[1640], J.F1((_71, q_359) => (Val)((J.Eq(J.Get(q_359, N.mode, ref S[1641]), (Val)("rise")) && (Lib.Hypot((J.Xn(J.Get(q_359, N.spot, ref S[1648]), ref S[1649]) - J.Xn(p_354, ref S[1650])), (J.Zn(J.Get(q_359, N.spot, ref S[1651]), ref S[1652]) - J.Zn(p_354, ref S[1653]))) < 9d)))));
if (!J.T(a_355)) { return (Val)(false);
}
Val f_356 = J.M(J.Get(J.Get(self, N.G, ref S[1654]), N.player, ref S[1655]), N.facing, ref S[1656]);
double x_357 = (J.Xn(p_354, ref S[1657]) + (J.Xn(f_356, ref S[1658]) * 3.4d));
double z_358 = (J.Zn(p_354, ref S[1659]) + (J.Zn(f_356, ref S[1660]) * 3.4d));
_ = J.M(J.Get(J.Get(self, N.G, ref S[1661]), N.spells, ref S[1662]), N.stone, ref S[1663], x_357, J.M(self, N.floor, ref S[1664], x_357, z_358), z_358);
return (Val)(true);
}
public static Val Giant_38_interact(Val self, Val p_360) { Val h_361 = default(Val);
if ((!J.T(J.Get(self, N.here, ref S[1665])) || !J.T(J.Get(self, N.carry, ref S[1666])))) { return Val.Null;
}
h_361 = J.M(self, N.slot, ref S[1667], p_360);
return (J.T(h_361) ? J.O(L24, "<span class=\"btn x\">X</span> Slam it home", J.F0((_73) => J.M(self, N.home, ref S[1668], h_361))) : Val.Null);
}
public static Val Giant_38_lights(Val self) { Val B_362 = default(Val);
B_362 = self;
return J.A((Val)J.O0().Put(N.pos, J.Get(self, N.c, ref S[1669])).Put(N.top, J.Get(self, N.c, ref S[1670])).Put(N.lit, true).Put(N.grow, 1d).Getter(N.radius, J.F0((self75) => { return (Val)((24d + (J.N(J.Get(J.Get(B_362, N.S, ref S[1671]), N.n, ref S[1672])) * 12d)));
})).Put(N.kindle, J.F0((self76) => { return default(Val);
})).Put(N.update, J.F0((self77) => { return default(Val);
})).Put(N.beacon, J.O(L25, false)));
}
public static Val Giant_38_next(Val self) { return (J.T(J.Get(self, N.carry, ref S[1673])) ? J.O(L26, "Slam the piece into a hole in the shell", (J.NN(out Val t117, J.M(J.Get(self, N.holes, ref S[1674]), N.find, ref S[1675], J.F1((_79, h_363) => (Val)(!J.T(J.Get(h_363, N.on, ref S[1676])))))) ? J.Get(t117, N.p, ref S[1677]) : default(Val)), "shell") : J.O(L26, "Fill her hands, then take a piece from her crown", J.Get(self, N.c, ref S[1678]), "shell"));
}
public static Val Giant_38_restore(Val self) { return default(Val);
}
public static Val Giant_38_update(Val self, Val dt_364) { Val G_365 = J.Get(self, N.G, ref S[1679]);
Val pl_366 = J.Get(G_365, N.player, ref S[1680]);
Val p_367 = J.Get(pl_366, N.pos, ref S[1681]);
if (!J.T(J.Get(self, N.here, ref S[1682]))) { if (J.T(J.Get(self, N.live, ref S[1683]))) { _ = J.Set(self, N.live, ref S[1684], false);
{ Arr t118 = J.It(J.Get(self, N.arms, ref S[1685])); for (int it118 = 0; it118 < t118.n; it118++) { Val a_378 = t118.a[it118];
{ _ = J.M(a_378, N.release, ref S[1686], true);
} } }
_ = J.Set(J.Get(self, N.piece, ref S[1688]), N.visible, ref S[1689], false);
_ = J.Set(J.Get(self, N.mark, ref S[1691]), N.visible, ref S[1692], false);
{ Arr t121 = J.It(J.Get(self, N.rings, ref S[1693])); for (int it121 = 0; it121 < t121.n; it121++) { Val r_379 = t121.a[it121];
{ _ = J.M(J.Get(G_365, N.scene, ref S[1694]), N.remove, ref S[1695], J.Get(r_379, N.m, ref S[1696]));
} } }
_ = J.Set(J.Get(self, N.rings, ref S[1698]), N.length, ref S[1699], 0d);
}
return default(Val);
}
if (!J.T(J.Get(self, N.live, ref S[1700]))) { _ = J.M(self, N.start, ref S[1701]);
}
_ = J.Set(self, N.t, ref S[1703], J.Add(J.Get(self, N.t, ref S[1702]), dt_364));
_ = J.Set(G_365, N.camOut, ref S[1704], 6d);
Val held_368 = J.M(J.Get(self, N.arms, ref S[1705]), N.find, ref S[1706], J.F1((_82, a_380) => J.Get(a_380, N.held, ref S[1707])));
if (!J.Eq(J.Get(self, N.wonT, ref S[1708]), default(Val))) { _ = J.Set(self, N.wonT, ref S[1710], J.Add(J.Get(self, N.wonT, ref S[1709]), dt_364));
if ((J.N(J.Get(self, N.wonT, ref S[1712])) > 5d)) { _ = J.Set(self, N.wonT, ref S[1713], default(Val));
_ = J.Set(J.Get(self, N.S, ref S[1715]), N.n, ref S[1716], 0d);
_ = J.Set(J.Get(self, N.S, ref S[1718]), N.gone, ref S[1719], J.A());
_ = J.M(G_365, N.save, ref S[1720]);
_ = J.M(self, N.start, ref S[1721]);
return default(Val);
}
} else if (((((!J.T(J.Get(self, N.calm, ref S[1722])) && !J.T(held_368)) && !J.T(J.M(J.Get(self, N.arms, ref S[1723]), N.some, ref S[1724], J.F1((_83, a_381) => J.M(J.A("rise", "fall", "wind", "sweep", "reach", "snap", "hold"), N.includes, ref S[1725], J.Get(a_381, N.mode, ref S[1726])))))) && (J.Set(self, N.gap, ref S[1734], (J.N(J.Get(self, N.gap, ref S[1731])) - (J.N(dt_364) * ((J.T(J.Get(self, N.carry, ref S[1732])) || J.T(J.Get(self, N.drop, ref S[1733]))) ? 0.55d : 1d)))) <= 0d)) && !(J.Gn(self, N.reel, ref S[1736]) > 0.6d))) { _ = J.M(self, N.strike, ref S[1737]);
}

{ Arr t125 = J.It(J.Get(self, N.arms, ref S[1738])); for (int it125 = 0; it125 < t125.n; it125++) { Val a_382 = t125.a[it125];
{ _ = J.M(self, N.arm, ref S[1739], a_382, dt_364);
} } }
_ = J.Set(self, N.reel, ref S[1741], Lib.Max(0d, ((J.T(out double t126, J.Gn(self, N.reel, ref S[1740])) ? t126 : 0d) - J.N(dt_364))));
Val H_369 = J.Get(self, N.head, ref S[1742]);
Val C_370 = J.Get(self, N.c, ref S[1743]);
double hx_371 = ((Lib.Sin((J.N(J.Get(self, N.t, ref S[1744])) * 0.4d)) * 3d) + clamp_23(((J.Xn(p_367, ref S[1745]) - J.Xn(C_370, ref S[1746])) * 0.2d), (-7d), 7d));
double hy_372 = (48d + (Lib.Sin((J.N(J.Get(self, N.t, ref S[1747])) * 0.8d)) * 1.2d));
double hz_373 = (-62d);
if (J.T(held_368)) { if (J.Eq(J.Get(held_368, N.mode, ref S[1748]), (Val)("fist"))) { _ = (hx_371 = ((J.Xn(J.Get(held_368, N.pos, ref S[1749]), ref S[1750]) - J.Xn(C_370, ref S[1751])) * 0.55d));
_ = (hy_372 = 39d);
_ = (hz_373 = (-43d));
} else { _ = (hx_371 = (J.N(J.Get(held_368, N.s, ref S[1752])) * 11d));
_ = (hy_372 = 38d);
_ = (hz_373 = (-61d));
}
}
if ((J.Gn(self, N.reel, ref S[1754]) > 0d)) { _ = (hy_372 += 7d);
_ = (hz_373 = (hz_373 - 9d));
}
double e_374 = Lib.Min(1d, (J.N(dt_364) * ((J.Gn(self, N.reel, ref S[1756]) > 0d) ? 5d : 2.2d)));
_ = J.Set(H_369, N.x, ref S[1759], (J.Xn(H_369, ref S[1757]) + ((hx_371 - J.Xn(H_369, ref S[1758])) * e_374)));
_ = J.Set(H_369, N.y, ref S[1762], (J.Yn(H_369, ref S[1760]) + ((hy_372 - J.Yn(H_369, ref S[1761])) * e_374)));
_ = J.Set(H_369, N.z, ref S[1765], (J.Zn(H_369, ref S[1763]) + ((hz_373 - J.Zn(H_369, ref S[1764])) * e_374)));
_ = J.M(J.Get(J.Get(self, N.hd, ref S[1766]), N.position, ref S[1767]), N.set, ref S[1768], (J.Xn(C_370, ref S[1769]) + J.Xn(H_369, ref S[1770])), (J.Yn(C_370, ref S[1771]) + J.Yn(H_369, ref S[1772])), (J.Zn(C_370, ref S[1773]) + J.Zn(H_369, ref S[1774])));
double yaw_375 = clamp_23(Lib.Atan2(((J.Xn(p_367, ref S[1775]) - J.Xn(C_370, ref S[1776])) - J.Xn(H_369, ref S[1777])), ((J.Zn(p_367, ref S[1778]) - J.Zn(C_370, ref S[1779])) - J.Zn(H_369, ref S[1780]))), (-0.7d), 0.7d);
double pit_376 = ((clamp_23(Lib.Atan2(((J.Yn(C_370, ref S[1781]) + J.Yn(H_369, ref S[1782])) - J.Yn(p_367, ref S[1783])), Lib.Hypot(((J.Xn(p_367, ref S[1784]) - J.Xn(C_370, ref S[1785])) - J.Xn(H_369, ref S[1786])), ((J.Zn(p_367, ref S[1787]) - J.Zn(C_370, ref S[1788])) - J.Zn(H_369, ref S[1789])))), (-0.1d), 0.75d) * 0.7d) - ((J.Gn(self, N.reel, ref S[1791]) > 0d) ? 0.7d : 0d));
_ = J.M(J.Get(J.Get(self, N.hd, ref S[1792]), N.rotation, ref S[1793]), N.set, ref S[1794], (J.Xn(J.Get(J.Get(self, N.hd, ref S[1795]), N.rotation, ref S[1796]), ref S[1797]) + ((pit_376 - J.Xn(J.Get(J.Get(self, N.hd, ref S[1798]), N.rotation, ref S[1799]), ref S[1800])) * e_374)), (J.Yn(J.Get(J.Get(self, N.hd, ref S[1801]), N.rotation, ref S[1802]), ref S[1803]) + ((yaw_375 - J.Yn(J.Get(J.Get(self, N.hd, ref S[1804]), N.rotation, ref S[1805]), ref S[1806])) * e_374)), 0d, "YXZ");
_ = J.M(J.Get(self, N.hd, ref S[1807]), N.updateMatrixWorld, ref S[1808], true);
double bl_377 = ((Lib.Sin((J.N(J.Get(self, N.t, ref S[1810])) * 0.7d)) > 0.992d) ? 0.15d : 1d);
{ Arr t127 = J.It(J.Get(self, N.eyes, ref S[1811])); for (int it127 = 0; it127 < t127.n; it127++) { Val q_383 = t127.a[it127];
{ _ = J.Set(J.Get(q_383, N.scale, ref S[1813]), N.y, ref S[1814], bl_377);
} } }
_ = J.M(J.Get(self, N.gems, ref S[1815]), N.forEach, ref S[1816], J.F2((_84, q_384, i_385) => { _ = J.Set(J.Tmp(out Val t129, J.Get(J.Get(J.Get(J.Get(q_384, N.o, ref S[1817]), N.userData, ref S[1818]), N.rock, ref S[1819]), N.rotation, ref S[1820])), N.y, ref S[1822], (J.Yn(t129, ref S[1821]) + (J.N(dt_364) * (0.4d + (J.N(i_385) * 0.03d)))));
return default(Val);
}));
_ = J.Set(J.Get(J.Get(self, N.crown, ref S[1826]), N.rotation, ref S[1827]), N.y, ref S[1828], (Lib.Sin((J.N(J.Get(self, N.t, ref S[1825])) * 0.3d)) * 0.1d));
if ((((!J.T(J.Get(self, N.carry, ref S[1829])) && !J.T(J.Get(self, N.drop, ref S[1830]))) && !J.T(J.Get(pl_366, N.frozen, ref S[1831]))) && J.Eq(J.Get(self, N.wonT, ref S[1832]), default(Val)))) { Val i_386 = J.M(self, N.near, ref S[1833], J.M(J.M(v_19, N.copy, ref S[1834], p_367), N.setY, ref S[1835], (J.Yn(p_367, ref S[1836]) + 1.4d)));
if (((J.N(i_386) >= 0d) && (J.Gn(self, N.nd, ref S[1838]) < 5d))) { _ = J.M(self, N.tear, ref S[1839], i_386);
}
_ = J.Set(J.Get(self, N.mark, ref S[1842]), N.visible, ref S[1843], ((!!J.T(held_368) && !J.Eq(J.Get(held_368, N.mode, ref S[1841]), (Val)("ice"))) && (J.N(i_386) >= 0d)));
if (J.T(J.Get(J.Get(self, N.mark, ref S[1844]), N.visible, ref S[1845]))) { _ = J.M(J.Get(J.GetK(J.Get(self, N.gems, ref S[1846]), i_386), N.o, ref S[1847]), N.getWorldPosition, ref S[1848], J.Get(J.Get(self, N.mark, ref S[1849]), N.position, ref S[1850]));
}
} else { _ = J.Set(J.Get(self, N.mark, ref S[1852]), N.visible, ref S[1853], false);
}
if (J.T(J.Get(self, N.drop, ref S[1854]))) { Val q_387 = J.Get(self, N.drop, ref S[1855]);
_ = J.Set(q_387, N.t, ref S[1857], J.Add(J.Get(q_387, N.t, ref S[1856]), dt_364));
_ = J.Set(J.Tmp(out Val t134, J.Get(q_387, N.v, ref S[1858])), N.y, ref S[1860], (J.Yn(t134, ref S[1859]) - (20d * J.N(dt_364))));
_ = J.M(J.Get(q_387, N.p, ref S[1861]), N.addScaledVector, ref S[1862], J.Get(q_387, N.v, ref S[1863]), dt_364);
Val y_388 = J.Add(J.M(self, N.floor, ref S[1864], J.X(J.Get(q_387, N.p, ref S[1865]), ref S[1866]), J.Z(J.Get(q_387, N.p, ref S[1867]), ref S[1868])), (Val)(1d));
if (((J.Yn(J.Get(q_387, N.p, ref S[1871]), ref S[1872]) < J.N(y_388)) && (J.Yn(J.Get(q_387, N.v, ref S[1875]), ref S[1876]) < 0d))) { _ = J.Set(J.Get(q_387, N.p, ref S[1878]), N.y, ref S[1879], y_388);
_ = J.Set(J.Get(q_387, N.v, ref S[1885]), N.y, ref S[1886], ((J.N(J.Get(q_387, N.n, ref S[1882])) < 3d) ? Lib.Min(11d, (Math.Abs(J.Yn(J.Get(q_387, N.v, ref S[1883]), ref S[1884])) * 0.5d)) : 0d));
double s_389 = ((J.N(J.Get(q_387, N.n, ref S[1888])) < 3d) ? Lib.Min(1d, (5d / (J.T(out double t137, Lib.Hypot(J.Xn(J.Get(q_387, N.v, ref S[1889]), ref S[1890]), J.Zn(J.Get(q_387, N.v, ref S[1891]), ref S[1892]))) ? t137 : 1d))) : 0d);
_ = J.Set(J.Tmp(out Val t138, J.Get(q_387, N.v, ref S[1893])), N.x, ref S[1895], (J.Xn(t138, ref S[1894]) * s_389));
_ = J.Set(J.Tmp(out Val t139, J.Get(q_387, N.v, ref S[1896])), N.z, ref S[1898], (J.Zn(t139, ref S[1897]) * s_389));
if (((J.N(J.Set(q_387, N.n, ref S[1902], J.N(J.Get(q_387, N.n, ref S[1901])) + 1d)) - 1d) < 3d)) { _ = M_audio.sfx_20((Val)("clang"), default(Val));
_ = M_fx.burst_22(J.Get(q_387, N.p, ref S[1903]), J.O(L15, 14d, 16767370d, 5d, 0.6d, 0.5d));
}
}
_ = J.Set(J.Get(self, N.piece, ref S[1905]), N.visible, ref S[1906], true);
_ = J.M(J.Get(J.Get(self, N.piece, ref S[1907]), N.position, ref S[1908]), N.copy, ref S[1909], J.Get(q_387, N.p, ref S[1910]));
_ = J.M(J.Get(J.Get(self, N.piece, ref S[1911]), N.scale, ref S[1912]), N.setScalar, ref S[1913], 1.5d);
_ = J.Set(J.Get(self, N.mark, ref S[1915]), N.visible, ref S[1916], true);
_ = J.M(J.Get(J.Get(self, N.mark, ref S[1917]), N.position, ref S[1918]), N.copy, ref S[1919], J.Get(q_387, N.p, ref S[1920]));
if (((J.N(J.Get(q_387, N.t, ref S[1922])) > 1d) && (J.N(J.M(J.Get(q_387, N.p, ref S[1928]), N.distanceTo, ref S[1929], J.M(J.M(v_19, N.copy, ref S[1930], p_367), N.setY, ref S[1931], (J.Yn(p_367, ref S[1932]) + 1d)))) < 3d))) { _ = M_fx.burst_22(J.Get(q_387, N.p, ref S[1933]), J.O(L15, 40d, 16767370d, 8d, 0.8d, 0.6d));
_ = J.M(self, N.take, ref S[1934], J.Get(q_387, N.i, ref S[1935]));
} else if ((J.N(J.Get(q_387, N.t, ref S[1937])) > 11d)) { _ = J.Set(J.GetK(J.Get(self, N.gems, ref S[1940]), J.Get(q_387, N.i, ref S[1941])), N.on, ref S[1942], true);
_ = J.Set(J.Get(J.GetK(J.Get(self, N.gems, ref S[1946]), J.Get(q_387, N.i, ref S[1947])), N.o, ref S[1948]), N.visible, ref S[1949], true);
_ = J.Set(self, N.drop, ref S[1950], Val.Null);
_ = J.Set(J.Get(self, N.piece, ref S[1952]), N.visible, ref S[1953], false);
_ = M_audio.sfx_20((Val)("growl"), default(Val));
_ = J.M(J.Get(G_365, N.ui, ref S[1954]), N.hint, ref S[1955], "She's picked it up again. Freeze the other hand!", 4d);
}

}
if (J.T(J.Get(self, N.carry, ref S[1956]))) { _ = J.M(J.Get(J.Get(self, N.piece, ref S[1957]), N.position, ref S[1958]), N.set, ref S[1959], (J.Xn(p_367, ref S[1960]) - (J.Xn(J.Get(pl_366, N.vel, ref S[1961]), ref S[1962]) * 0.03d)), ((J.Yn(p_367, ref S[1963]) + 2.9d) + (Lib.Sin((J.N(J.Get(self, N.t, ref S[1964])) * 4d)) * 0.08d)), (J.Zn(p_367, ref S[1965]) - (J.Zn(J.Get(pl_366, N.vel, ref S[1966]), ref S[1967]) * 0.03d)));
_ = J.M(J.Get(J.Get(self, N.piece, ref S[1968]), N.scale, ref S[1969]), N.setScalar, ref S[1970], 1.15d);
if ((Lib.Random() < (J.N(dt_364) * 30d))) { _ = M_fx.spawn_19(J.Get(J.Get(self, N.piece, ref S[1971]), N.position, ref S[1972]), J.O(L0, ((Lib.Random() - 0.5d) * 2d), 0.5d, ((Lib.Random() - 0.5d) * 2d)), J.O(L22, 16767370d, 0.9d, 0.4d));
}
}
_ = J.Set(J.Tmp(out Val t145, J.Get(J.Get(J.Get(J.Get(self, N.piece, ref S[1973]), N.userData, ref S[1974]), N.rock, ref S[1975]), N.rotation, ref S[1976])), N.y, ref S[1978], (J.Yn(t145, ref S[1977]) + (J.N(dt_364) * 2d)));
{ Arr t146 = J.It(J.Get(self, N.holes, ref S[1979])); for (int it146 = 0; it146 < t146.n; it146++) { Val h_390 = t146.a[it146];
{ _ = J.Set(J.Get(h_390, N.beam, ref S[1983]), N.visible, ref S[1984], (!J.T(J.Get(h_390, N.on, ref S[1981])) && !!J.T(J.Get(self, N.carry, ref S[1982]))));
_ = J.Set(h_390, N.heat, ref S[1988], J.Add(J.Get(h_390, N.heat, ref S[1985]), (Val)((((J.T(J.Get(h_390, N.on, ref S[1986])) ? 1d : 0d) - J.N(J.Get(h_390, N.heat, ref S[1987]))) * Lib.Min(1d, (J.N(dt_364) * 1.4d))))));
double b_391 = (0.9d + (0.1d * Lib.Sin(((J.N(J.Get(self, N.t, ref S[1989])) * 2d) + J.Xn(J.Get(h_390, N.p, ref S[1990]), ref S[1991])))));
_ = J.M(J.Get(J.Get(h_390, N.mat, ref S[1992]), N.color, ref S[1993]), N.setRGB, ref S[1994], (0.12d + ((J.N(J.Get(h_390, N.heat, ref S[1995])) * 1.1d) * b_391)), (0.02d + ((J.N(J.Get(h_390, N.heat, ref S[1996])) * 0.5d) * b_391)), (0.01d + (J.N(J.Get(h_390, N.heat, ref S[1997])) * 0.1d)));
_ = J.M(J.Get(J.Get(J.Get(h_390, N.pit, ref S[1998]), N.material, ref S[1999]), N.color, ref S[2000]), N.setRGB, ref S[2001], (0.05d + (J.N(J.Get(h_390, N.heat, ref S[2002])) * 1.1d)), (0.02d + (J.N(J.Get(h_390, N.heat, ref S[2003])) * 0.6d)), (0.01d + (J.N(J.Get(h_390, N.heat, ref S[2004])) * 0.15d)));
if (J.T(J.Get(h_390, N.on, ref S[2005]))) { _ = J.Set(J.Tmp(out Val t149, J.Get(J.Get(J.Get(J.Get(h_390, N.seat, ref S[2006]), N.userData, ref S[2007]), N.rock, ref S[2008]), N.rotation, ref S[2009])), N.y, ref S[2011], (J.Yn(t149, ref S[2010]) + (J.N(dt_364) * 0.6d)));
}
} } }
{ double i_392 = (J.Len(J.Get(self, N.rings, ref S[2012])) - 1d);
for (; (i_392 >= 0d); i_392--) { { Val r_393 = J.At(J.Get(self, N.rings, ref S[2013]), i_392);
_ = J.Set(r_393, N.r, ref S[2015], (J.Gn(r_393, N.r, ref S[2014]) + (J.N(dt_364) * 17d)));
_ = J.M(J.Get(J.Get(r_393, N.m, ref S[2016]), N.scale, ref S[2017]), N.setScalar, ref S[2018], J.Get(r_393, N.r, ref S[2019]));
double d_394 = Lib.Hypot((J.Xn(p_367, ref S[2020]) - J.Xn(J.Get(J.Get(r_393, N.m, ref S[2021]), N.position, ref S[2022]), ref S[2023])), (J.Zn(p_367, ref S[2024]) - J.Zn(J.Get(J.Get(r_393, N.m, ref S[2025]), N.position, ref S[2026]), ref S[2027])));
if (((!J.T(J.Get(r_393, N.hit, ref S[2028])) && (Math.Abs((d_394 - J.Gn(r_393, N.r, ref S[2030]))) < 0.9d)) && (J.Yn(p_367, ref S[2035]) < (J.Yn(J.Get(J.Get(r_393, N.m, ref S[2036]), N.position, ref S[2037]), ref S[2038]) + 0.7d)))) { _ = J.Set(r_393, N.hit, ref S[2039], true);
_ = J.M(self, N.hit, ref S[2040], J.X(J.Get(J.Get(r_393, N.m, ref S[2041]), N.position, ref S[2042]), ref S[2043]), J.Z(J.Get(J.Get(r_393, N.m, ref S[2044]), N.position, ref S[2045]), ref S[2046]));
}
if ((J.Gn(r_393, N.r, ref S[2048]) > 27d)) { _ = J.M(J.Get(G_365, N.scene, ref S[2049]), N.remove, ref S[2050], J.Get(r_393, N.m, ref S[2051]));
_ = J.M(J.Get(self, N.rings, ref S[2052]), N.splice, ref S[2053], i_392, 1d);
}
} } }
{ Arr t150 = J.It(J.Get(self, N.bits, ref S[2054])); for (int it150 = 0; it150 < t150.n; it150++) { Val q_395 = t150.a[it150];
{ if (J.T(J.Get(J.Get(q_395, N.m, ref S[2055]), N.visible, ref S[2056]))) { _ = J.Set(q_395, N.t, ref S[2058], J.Add(J.Get(q_395, N.t, ref S[2057]), dt_364));
_ = J.Set(J.Tmp(out Val t151, J.Get(q_395, N.vel, ref S[2059])), N.y, ref S[2061], (J.Yn(t151, ref S[2060]) - (26d * J.N(dt_364))));
_ = J.M(J.Get(J.Get(q_395, N.m, ref S[2062]), N.position, ref S[2063]), N.addScaledVector, ref S[2064], J.Get(q_395, N.vel, ref S[2065]), dt_364);
_ = J.Set(J.Tmp(out Val t152, J.Get(J.Get(q_395, N.m, ref S[2066]), N.rotation, ref S[2067])), N.x, ref S[2069], (J.Xn(t152, ref S[2068]) + (J.N(dt_364) * 5d)));
_ = J.Set(J.Tmp(out Val t153, J.Get(J.Get(q_395, N.m, ref S[2070]), N.rotation, ref S[2071])), N.z, ref S[2073], (J.Zn(t153, ref S[2072]) + (J.N(dt_364) * 3d)));
double y_396 = M_world.groundAt_144(J.Xn(J.Get(J.Get(q_395, N.m, ref S[2074]), N.position, ref S[2075]), ref S[2076]), J.Zn(J.Get(J.Get(q_395, N.m, ref S[2077]), N.position, ref S[2078]), ref S[2079]), (J.Yn(J.Get(J.Get(q_395, N.m, ref S[2080]), N.position, ref S[2081]), ref S[2082]) + 1.5d));
if (((y_396 > (J.Yn(J.Get(J.Get(q_395, N.m, ref S[2086]), N.position, ref S[2087]), ref S[2088]) - 0.5d)) && (J.Yn(J.Get(q_395, N.vel, ref S[2091]), ref S[2092]) < 0d))) { _ = J.Set(J.Tmp(out Val t154, J.Get(q_395, N.vel, ref S[2093])), N.y, ref S[2095], (J.Yn(t154, ref S[2094]) * (-0.3d)));
_ = J.Set(J.Tmp(out Val t155, J.Get(q_395, N.vel, ref S[2096])), N.x, ref S[2098], (J.Xn(t155, ref S[2097]) * 0.6d));
_ = J.Set(J.Tmp(out Val t156, J.Get(q_395, N.vel, ref S[2099])), N.z, ref S[2101], (J.Zn(t156, ref S[2100]) * 0.6d));
_ = J.Set(J.Get(J.Get(q_395, N.m, ref S[2104]), N.position, ref S[2105]), N.y, ref S[2106], (y_396 + 0.5d));
}
if ((J.N(J.Get(q_395, N.t, ref S[2108])) > 2.4d)) { _ = J.M(J.Get(J.Get(q_395, N.m, ref S[2109]), N.scale, ref S[2110]), N.multiplyScalar, ref S[2111], (1d - Lib.Min(1d, (J.N(dt_364) * 4d))));
if ((J.N(J.Get(q_395, N.t, ref S[2113])) > 3.4d)) { _ = J.Set(J.Get(q_395, N.m, ref S[2115]), N.visible, ref S[2116], false);
}
}
}
} } }
return default(Val);
}
public static double clamp_23(double x_40, double a_41, double b_42) => Lib.Max(a_41, Lib.Min(b_42, x_40));
public static double wrap_24(double a_43) => Lib.Atan2(Lib.Sin(a_43), Lib.Cos(a_43));
public static double ease_25(Val k_44) => ((J.N(k_44) * J.N(k_44)) * (3d - (2d * J.N(k_44))));
public static bool m2_39(Val l_397) => !J.Eq(J.Get(J.Get(l_397, N.m, ref S[2117]), N.parent, ref S[2118]), Val.Null);
}
}
