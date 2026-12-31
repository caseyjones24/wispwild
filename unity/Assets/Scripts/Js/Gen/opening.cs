// Written by unity/tools/translate from src/opening.js. Do not edit: change the browser game and run the tool again.
#pragma warning disable
using System;
using Unity.IL2CPP.CompilerServices;

namespace Wisp.Js {
[Il2CppSetOption(Option.NullChecks, false), Il2CppSetOption(Option.ArrayBoundsChecks, false)]
public static class M_opening {
static readonly Site[] S = new Site[698];
static readonly Lit L0 = new Lit(N.color);
static readonly Lit L1 = new Lit(N.c, N.a, N.b, N.t0, N.T, N.up);
static readonly Lit L2 = new Lit(N.color, N.fog, N.depthWrite, N.side);
static readonly Lit L3 = new Lit(N.m, N.t);
static readonly Lit L4 = new Lit(N.pos, N.at, N.fov);
static readonly Lit L5 = new Lit(N.n, N.color, N.speed, N.life, N.size);
static readonly Lit L6 = new Lit(N.x, N.y, N.z);
static readonly Lit L7 = new Lit(N.color, N.life, N.size, N.drag);
public static Val v_12;
public static double CRACK_14;
public static double BREAK_15;
public static double LAND_16;
public static double DARK_17;
public static readonly Cls Opening_18 = new Cls("Opening");
internal static bool begun;
// As before the first start: nothing of the last one is held on to.
public static void Again() { begun = false; v_12 = default(Val); CRACK_14 = default(double); BREAK_15 = default(double); LAND_16 = default(double); DARK_17 = default(double); }
public static void Init() { if (begun) return; begun = true;
M_world.Init();
M_fx.Init();
M_audio.Init();
M_input.Init();
M_levels.Init();
M_road.Init();
Main();
}
static Val Main() { Val self = default(Val);
v_12 = (Val)new Three.Vector3();
CRACK_14 = 15.5d;
BREAK_15 = 18.6d;
LAND_16 = 28.4d;
DARK_17 = 47d;
Opening_18.Setup(default(Val));
Opening_18.ctor = (Fn)J.F1(Opening_18_ctor).o;
Opening_18.Method(N.start, J.F2(Opening_18_start));
Opening_18.Method(N.makeCrack, J.F0(Opening_18_makeCrack));
Opening_18.Method(N.say, J.F5(Opening_18_say));
Opening_18.Method(N.once, J.F3(Opening_18_once));
Opening_18.Method(N.sable, J.F2(Opening_18_sable));
Opening_18.Method(N.swing, J.F2(Opening_18_swing));
Opening_18.Method(N.before, J.F1(Opening_18_before));
Opening_18.Method(N.sky, J.F1(Opening_18_sky));
Opening_18.Method(N.clear, J.F0(Opening_18_clear));
Opening_18.Method(N.wake, J.F1(Opening_18_wake));
Opening_18.Method(N.talk, J.F0(Opening_18_talk));
Opening_18.Method(N.stop, J.F0(Opening_18_stop));
Opening_18.Method(N.fireAt, J.F0(Opening_18_fireAt));
Opening_18.Method(N.waterAt, J.F0(Opening_18_waterAt));
Opening_18.Method(N.gust, J.F0(Opening_18_gust));
Opening_18.Method(N.targets, J.F0(Opening_18_targets));
Opening_18.Method(N.solidHit, J.F0(Opening_18_solidHit));
Opening_18.Method(N.pound, J.F0(Opening_18_pound));
Opening_18.Method(N.interact, J.F0(Opening_18_interact));
Opening_18.Method(N.update, J.F0(Opening_18_update));
return default(Val);
}
public static Val Opening_18_ctor(Val self, Val G_23) { Val g_24 = default(Val);
Val iron_25 = default(Val);
_ = J.Set(self, N.G, ref S[0], G_23);
_ = J.Set(self, N.playing, ref S[1], false);
_ = J.Set(self, N.day, ref S[2], Val.Null);
_ = J.Set(self, N.apart, ref S[3], 0d);
_ = J.Set(self, N.t, ref S[4], 0d);
_ = J.Set(self, N.hold, ref S[5], 0d);
_ = J.Set(self, N.bits, ref S[6], J.A());
g_24 = J.Set(self, N.lantern, ref S[7], (Val)new Three.Group());
iron_25 = (Val)new Three.MeshLambertMaterial(J.O(L0, 9082024d));
Val put_26(Val geo_28, double y_29, Val p2_2) { Val m_30 = J.Def(p2_2) ? p2_2 : iron_25;
Val q_31 = (Val)new Three.Mesh(geo_28, m_30);
_ = J.Set(J.Get(q_31, N.position, ref S[9]), N.y, ref S[10], y_29);
_ = J.M(g_24, N.add, ref S[11], q_31);
return q_31;
}
_ = put_26((Val)new Three.CylinderGeometry(0.17d, 0.2d, 0.07d, 10d), 0.03d, default(Val));
_ = put_26((Val)new Three.CylinderGeometry(0.05d, 0.2d, 0.14d, 10d), 0.46d, default(Val));
Val ring_27 = put_26((Val)new Three.TorusGeometry(0.08d, 0.015d, 6d, 14d), 0.58d, default(Val));
_ = J.Set(ring_27, N.castShadow, ref S[12], false);
{ double i_32 = 0d;
for (; (i_32 < 4d); i_32++) { { Val b_33 = put_26((Val)new Three.CylinderGeometry(0.014d, 0.014d, 0.36d, 5d), 0.23d, default(Val));
double a_34 = (i_32 * 1.571d);
_ = J.Set(J.Get(b_33, N.position, ref S[14]), N.x, ref S[15], (Lib.Cos(a_34) * 0.15d));
_ = J.Set(J.Get(b_33, N.position, ref S[17]), N.z, ref S[18], (Lib.Sin(a_34) * 0.15d));
} } }
_ = J.Set(self, N.lamp, ref S[19], put_26((Val)new Three.SphereGeometry(0.085d, 12d, 10d), 0.2d, (Val)new Three.MeshBasicMaterial(J.O(L0, 3814976d))));
_ = J.Set(J.Get(J.Get(self, N.lamp, ref S[22]), N.scale, ref S[23]), N.y, ref S[24], 1.4d);
_ = J.Set(self, N.lampGlow, ref S[25], M_fx.glowSprite_24((Val)(16761962d), 0.01d, 0.9d));
_ = J.Set(J.Get(J.Get(self, N.lampGlow, ref S[28]), N.position, ref S[29]), N.y, ref S[30], 0.22d);
_ = J.M(g_24, N.add, ref S[31], J.Get(self, N.lampGlow, ref S[32]));
_ = J.Set(g_24, N.visible, ref S[33], false);
_ = J.Set(J.Get(g_24, N.userData, ref S[35]), N.level, ref S[36], "home");
_ = J.M(J.Get(G_23, N.scene, ref S[37]), N.add, ref S[38], g_24);
_ = J.Set(self, N.egg, ref S[39], M_road.chunk_26(0.13d, 9d));
_ = J.Set(J.Get(self, N.egg, ref S[41]), N.visible, ref S[42], false);
_ = J.M(J.Get(G_23, N.scene, ref S[43]), N.add, ref S[44], J.Get(self, N.egg, ref S[45]));
_ = J.Set(self, N.crack, ref S[46], Val.Null);
return default(Val);
}
public static Val Opening_18_start(Val self, Val old_35, Val after_36) { Val G_37 = J.Get(self, N.G, ref S[47]);
Val pl_38 = J.Get(G_37, N.player, ref S[48]);
Val H_39 = J.Get(G_37, N.house, ref S[49]);
_ = J.Set(self, N.playing, ref S[50], true);
_ = J.Set(self, N.old, ref S[51], old_35);
_ = J.Set(self, N.after, ref S[52], after_36);
_ = J.Set(self, N.t, ref S[53], 0d);
_ = J.Set(self, N.hold, ref S[54], 0d);
_ = J.Set(self, N.day, ref S[55], 1d);
_ = J.Set(self, N.apart, ref S[56], 0d);
_ = J.Set(self, N.from, ref S[59], J.M(J.Get(pl_38, N.pos, ref S[57]), N.clone, ref S[58]));
_ = J.Set(self, N.yaw0, ref S[61], J.Get(pl_38, N.yaw, ref S[60]));
_ = J.Set(self, N.said, ref S[62], (Val)J.O0());
_ = J.Set(self, N.stage, ref S[63], "before");
_ = J.Set(G_37, N.hang, ref S[64], self);
_ = J.M(pl_38, N.teleport, ref S[65], J.Get(H_39, N.roof, ref S[66]), (J.Gn(H_39, N.yaw, ref S[67]) + Math.PI));
_ = J.Set(G_37, N.region, ref S[68], "home");
_ = M_levels.showLevel_12(G_37, (Val)("home"));
if (J.NN(out Val t8, J.Get(G_37, N.needWorld, ref S[69]))) { _ = J.CS(t8, G_37, "home"); }
_ = J.Set(self, N.beams, ref S[72], J.Get(J.Get(M_world.world_170, N.beams, ref S[70]), N.visible, ref S[71]));
_ = J.Set(J.Get(M_world.world_170, N.beams, ref S[74]), N.visible, ref S[75], false);
_ = J.M(J.Get(G_37, N.ui, ref S[76]), N.showHud, ref S[77], false);
_ = J.M(J.Get(G_37, N.ui, ref S[78]), N.prompt, ref S[79], Val.Null);
_ = J.M(J.Get(G_37, N.ui, ref S[80]), N.objective, ref S[81], "", 0.01d);
_ = J.M(J.Get(G_37, N.ui, ref S[82]), N.flash, ref S[83], 1d, "#000");
_ = J.M(J.Get(G_37, N.ui, ref S[84]), N.skipHint, ref S[85], true);
{ Arr t10 = J.Walk(J.Get(G_37, N.wisps, ref S[86])); for (int it10 = 0; it10 < t10.n; it10++) { string k_43 = J.S(t10.a[it10]);
{ if ((J.T(J.Get(J.GetK(J.Get(G_37, N.wisps, ref S[87]), k_43), N.friend, ref S[88])) || (k_43 == "ember"))) { _ = J.Set(J.Get(J.GetK(J.Get(G_37, N.wisps, ref S[91]), k_43), N.obj, ref S[92]), N.visible, ref S[93], false);
}
} } }
_ = J.Set(self, N.gone, ref S[98], J.M(J.Get(G_37, N.gloomlings, ref S[94]), N.filter, ref S[95], J.F1((_4, g_44) => J.Get(J.Get(g_44, N.obj, ref S[96]), N.visible, ref S[97]))));
{ Arr t12 = J.It(J.Get(self, N.gone, ref S[99])); for (int it12 = 0; it12 < t12.n; it12++) { Val g_45 = t12.a[it12];
{ _ = J.Set(J.Get(g_45, N.obj, ref S[101]), N.visible, ref S[102], false);
} } }
_ = J.Set(self, N.keep, ref S[106], J.M(J.Get(J.Get(G_37, N.keeper, ref S[103]), N.pos, ref S[104]), N.clone, ref S[105]));
_ = J.Set(self, N.bits, ref S[107], J.A());
Val D_40 = J.Get(J.Get(G_37, N.backdrop, ref S[108]), N.dir, ref S[109]);
Val far_41 = J.M(J.M(D_40, N.clone, ref S[110]), N.multiplyScalar, ref S[111], 420d);
_ = J.Set(far_41, N.y, ref S[113], (J.Yn(far_41, ref S[112]) + 20d));
double R_42(double i_46) => (Math.Abs((Lib.Sin(((i_46 * 127.1d) + 3d)) * 43758.5d)) % 1d);
{ double i_47 = 0d;
for (; (i_47 < 14d); i_47++) { { Val c_48 = M_road.chunk_26((4d + (R_42(i_47) * 3d)), (i_47 + 1d));
double a_49 = (Lib.Atan2((-J.Zn(D_40, ref S[114])), (-J.Xn(D_40, ref S[115]))) + ((R_42((i_47 + 40d)) - 0.5d) * 4.4d));
double d_50 = (130d + (R_42((i_47 + 80d)) * 300d));
_ = J.Set(c_48, N.visible, ref S[116], false);
_ = J.M(J.Get(G_37, N.scene, ref S[117]), N.add, ref S[118], c_48);
_ = J.M(J.Get(self, N.bits, ref S[119]), N.push, ref S[120], J.O(L1, c_48, J.M(J.M(far_41, N.clone, ref S[121]), N.add, ref S[122], (Val)new Three.Vector3(((R_42((i_47 + 9d)) - 0.5d) * 60d), ((R_42((i_47 + 19d)) - 0.5d) * 50d), ((R_42((i_47 + 29d)) - 0.5d) * 60d))), (Val)new Three.Vector3((J.Xn(J.Get(H_39, N.p, ref S[123]), ref S[124]) + (Lib.Cos(a_49) * d_50)), (-60d), (J.Zn(J.Get(H_39, N.p, ref S[125]), ref S[126]) + (Lib.Sin(a_49) * d_50))), ((BREAK_15 + 0.2d) + (R_42((i_47 + 60d)) * 4.2d)), (4.6d + (R_42((i_47 + 70d)) * 2.6d)), (40d + (R_42((i_47 + 50d)) * 60d))));
} } }
_ = J.M(self, N.makeCrack, ref S[127]);
return default(Val);
}
public static Val Opening_18_makeCrack(Val self) { Val g_53 = default(Val);
Val mat_54 = default(Val);
Val G_51 = J.Get(self, N.G, ref S[128]);
Val D_52 = J.Get(J.Get(G_51, N.backdrop, ref S[129]), N.dir, ref S[130]);
g_53 = J.Set(self, N.crack, ref S[131], (Val)new Three.Group());
mat_54 = (Val)new Three.MeshBasicMaterial(J.O(L2, 16774876d, false, false, Three.DoubleSide));
_ = J.Set(self, N.parts, ref S[132], J.A());
double az_55 = Lib.Atan2(J.Zn(D_52, ref S[133]), J.Xn(D_52, ref S[134]));
double el_56 = Math.Asin(J.Yn(D_52, ref S[135]));
Val at_57(double a_60, double e_61) => J.M((Val)new Three.Vector3((Lib.Cos(a_60) * Lib.Cos(e_61)), Lib.Sin(e_61), (Lib.Sin(a_60) * Lib.Cos(e_61))), N.multiplyScalar, ref S[136], 820d);
double R_58(double i_62) => ((Math.Abs((Lib.Sin((i_62 * 91.7d)) * 9173.3d)) % 1d) - 0.5d);
Val run_59(double a0_63, double e0_64, double da_65, double de_66, double n_67, double w_68, double t0_69, double seed_70) { double a_71 = a0_63;
double e_72 = e0_64;
{ double i_73 = 0d;
for (; (i_73 < n_67); i_73++) { { double a1_74 = (a_71 + (da_65 * (0.7d + (R_58((seed_70 + i_73)) * 0.7d))));
double e1_75 = ((e_72 + de_66) + (R_58(((seed_70 + (i_73 * 3d)) + 1d)) * 0.13d));
Val p_76 = at_57(a_71, e_72);
Val q_77 = at_57(a1_74, e1_75);
double k_78 = ((w_68 * (1d - (i_73 / n_67))) + 0.5d);
Val u_79 = J.M(J.M(q_77, N.clone, ref S[137]), N.sub, ref S[138], p_76);
Val nn_80 = J.M(J.M(J.M(J.M(u_79, N.clone, ref S[139]), N.cross, ref S[140], p_76), N.normalize, ref S[141]), N.multiplyScalar, ref S[142], k_78);
Val geo_81 = (Val)new Three.BufferGeometry();
_ = J.M(geo_81, N.setAttribute, ref S[143], "position", (Val)new Three.BufferAttribute(Lib.New_Float32Array(J.A((J.Xn(p_76, ref S[144]) - J.Xn(nn_80, ref S[145])), (J.Yn(p_76, ref S[146]) - J.Yn(nn_80, ref S[147])), (J.Zn(p_76, ref S[148]) - J.Zn(nn_80, ref S[149])), (J.Xn(p_76, ref S[150]) + J.Xn(nn_80, ref S[151])), (J.Yn(p_76, ref S[152]) + J.Yn(nn_80, ref S[153])), (J.Zn(p_76, ref S[154]) + J.Zn(nn_80, ref S[155])), (J.Xn(q_77, ref S[156]) + (J.Xn(nn_80, ref S[157]) * 0.9d)), (J.Yn(q_77, ref S[158]) + (J.Yn(nn_80, ref S[159]) * 0.9d)), (J.Zn(q_77, ref S[160]) + (J.Zn(nn_80, ref S[161]) * 0.9d)), (J.Xn(p_76, ref S[162]) - J.Xn(nn_80, ref S[163])), (J.Yn(p_76, ref S[164]) - J.Yn(nn_80, ref S[165])), (J.Zn(p_76, ref S[166]) - J.Zn(nn_80, ref S[167])), (J.Xn(q_77, ref S[168]) + (J.Xn(nn_80, ref S[169]) * 0.9d)), (J.Yn(q_77, ref S[170]) + (J.Yn(nn_80, ref S[171]) * 0.9d)), (J.Zn(q_77, ref S[172]) + (J.Zn(nn_80, ref S[173]) * 0.9d)), (J.Xn(q_77, ref S[174]) - (J.Xn(nn_80, ref S[175]) * 0.9d)), (J.Yn(q_77, ref S[176]) - (J.Yn(nn_80, ref S[177]) * 0.9d)), (J.Zn(q_77, ref S[178]) - (J.Zn(nn_80, ref S[179]) * 0.9d)))), 3d));
Val m_82 = (Val)new Three.Mesh(geo_81, mat_54);
_ = J.Set(m_82, N.frustumCulled, ref S[180], false);
_ = J.Set(m_82, N.renderOrder, ref S[181], (-5d));
_ = J.Set(m_82, N.visible, ref S[182], false);
_ = J.Set(J.Get(m_82, N.userData, ref S[184]), N.crisp, ref S[185], true);
_ = J.M(g_53, N.add, ref S[186], m_82);
_ = J.M(J.Get(self, N.parts, ref S[187]), N.push, ref S[188], J.O(L3, m_82, (t0_69 + (i_73 * 0.055d))));
_ = (a_71 = a1_74);
_ = (e_72 = e1_75);
if ((((w_68 > 3d) && (i_73 > 3d)) && ((i_73 % 5d) == 2d))) { _ = run_59(a_71, e_72, (da_65 * 0.5d), (((R_58((seed_70 + (i_73 * 7d))) > 0d) ? 1d : (-1d)) * 0.07d), 6d, (w_68 * 0.45d), (t0_69 + (i_73 * 0.055d)), ((seed_70 + 50d) + i_73));
}
} } }
return default(Val);
}
_ = run_59(az_55, el_56, 0.085d, 0.012d, 24d, 4.6d, 0d, 3d);
_ = run_59(az_55, el_56, (-0.085d), 0.016d, 24d, 4.6d, 0d, 211d);
_ = run_59(az_55, el_56, 0.02d, 0.09d, 12d, 3.6d, 0.2d, 307d);
_ = J.Set(J.Get(g_53, N.userData, ref S[190]), N.global, ref S[191], true);
_ = J.Set(g_53, N.visible, ref S[192], false);
_ = J.M(J.Get(G_51, N.scene, ref S[193]), N.add, ref S[194], g_53);
_ = J.Set(self, N.crackMat, ref S[195], mat_54);
return default(Val);
}
public static Val Opening_18_say(Val self, Val k_83, Val t_84, Val who_85, Val text_86, Val p10_4) { Val secs_87 = J.Def(p10_4) ? p10_4 : (Val)(3d);
if ((J.Lt(J.Get(self, N.t, ref S[197]), t_84) || J.T(J.GetK(J.Get(self, N.said, ref S[198]), k_83)))) { return default(Val);
}
_ = J.SetK(J.Get(self, N.said, ref S[200]), k_83, 1d);
_ = J.M(J.Get(J.Get(self, N.G, ref S[201]), N.ui, ref S[202]), N.call, ref S[203], who_85, text_86, secs_87);
_ = M_audio.sfx_20((Val)("talk"), default(Val));
return default(Val);
}
public static Val Opening_18_once(Val self, Val k_88, Val t_89, Val f_90) { if ((J.Ge(J.Get(self, N.t, ref S[205]), t_89) && !J.T(J.GetK(J.Get(self, N.said, ref S[206]), k_88)))) { _ = J.SetK(J.Get(self, N.said, ref S[208]), k_88, 1d);
_ = J.C(f_90);
}
return default(Val);
}
public static Val Opening_18_sable(Val self, Val p_91, Val yaw_92) { Val k_93 = J.Get(J.Get(self, N.G, ref S[209]), N.keeper, ref S[210]);
_ = J.M(J.Get(k_93, N.pos, ref S[211]), N.copy, ref S[212], p_91);
_ = J.M(J.Get(J.Get(k_93, N.model, ref S[213]), N.position, ref S[214]), N.copy, ref S[215], p_91);
if (!J.Eq(yaw_92, default(Val))) { _ = J.Set(J.Get(J.Get(k_93, N.model, ref S[218]), N.rotation, ref S[219]), N.y, ref S[220], yaw_92);
}
return default(Val);
}
public static Val Opening_18_swing(Val self, Val dt_94, Val input_95) { Val G_96 = J.Get(self, N.G, ref S[221]);
Val pl_97 = J.Get(G_96, N.player, ref S[222]);
_ = J.Set(self, N.t, ref S[224], J.Add(J.Get(self, N.t, ref S[223]), dt_94));
if (J.Eq(J.Get(self, N.stage, ref S[225]), (Val)("before"))) { _ = J.Set(self, N.hold, ref S[229], (J.T(J.Get(J.Get(input_95, N.held, ref S[226]), N.back, ref S[227])) ? J.Add(J.Get(self, N.hold, ref S[228]), dt_94) : (Val)(0d)));
if (((J.N(J.Get(self, N.hold, ref S[231])) > 0.45d) && (J.N(J.Get(self, N.t, ref S[233])) < DARK_17))) { _ = J.Set(self, N.t, ref S[234], DARK_17);
_ = J.M(J.Get(G_96, N.ui, ref S[235]), N.endCall, ref S[236]);
_ = J.M(J.Get(G_96, N.ui, ref S[237]), N.fadeTo, ref S[238], 1d, 0.01d);
}
_ = J.M(self, N.before, ref S[239], dt_94);
} else { _ = J.M(self, N.wake, ref S[240], dt_94);
}
_ = J.M(J.Get(pl_97, N.vel, ref S[241]), N.set, ref S[242], 0d, 0d, 0d);
if (J.Eq(J.Get(G_96, N.hang, ref S[243]), self)) { _ = J.M(pl_97, N.hangPose, ref S[244], dt_94, G_96, 0d, 0d, (J.T(out Val t19, J.Get(self, N.anim, ref S[245])) ? t19 : (Val)("Idle")));
_ = J.Set(pl_97, N.grounded, ref S[246], true);
}
return default(Val);
}
public static Val Opening_18_before(Val self, Val dt_98) { Val G_99 = default(Val);
G_99 = J.Get(self, N.G, ref S[247]);
Val H_100 = J.Get(G_99, N.house, ref S[248]);
Val pl_101 = J.Get(G_99, N.player, ref S[249]);
Val t_102 = J.Get(self, N.t, ref S[250]);
Val D_103 = J.Get(J.Get(G_99, N.backdrop, ref S[251]), N.dir, ref S[252]);
Val D2_104 = J.M(J.M(J.M(v_12, N.set, ref S[253], J.X(D_103, ref S[254]), 0d, J.Z(D_103, ref S[255])), N.normalize, ref S[256]), N.clone, ref S[257]);
Val cam_105(Val pos_108, Val at_109, double fov_110) { _ = J.Set(G_99, N.camView, ref S[258], J.O(L4, pos_108, at_109, fov_110));
return default(Val);
}
Val yard_106 = J.Get(H_100, N.yard, ref S[259]);
Val gy_107(Val p_111, double up_112) => J.M(p_111, N.setY, ref S[260], (M_world.groundAt_145(J.Xn(p_111, ref S[261]), J.Zn(p_111, ref S[262]), (J.Yn(p_111, ref S[263]) + 6d)) + up_112));
_ = J.Set(self, N.anim, ref S[264], "Idle");
if ((J.N(t_102) < 9.4d)) { _ = J.Set(self, N.anim, ref S[265], "1H_Melee_Attack_Chop");
_ = J.M(J.Get(pl_101, N.pos, ref S[266]), N.copy, ref S[267], J.Get(H_100, N.roof, ref S[268]));
_ = J.Set(pl_101, N.yaw, ref S[270], (J.Gn(H_100, N.yaw, ref S[269]) - 1.75d));
double k_113 = (J.N(t_102) / 9.4d);
_ = cam_105(J.M(H_100, N.w, ref S[271], ((-6.2d) + (k_113 * 1.6d)), (7.6d - (k_113 * 0.5d)), 8.2d), J.M(H_100, N.w, ref S[272], (-1d), 5.2d, 1.4d), 46d);
_ = J.M(self, N.sable, ref S[273], J.M(J.M(H_100, N.w, ref S[274], (-4.9d), 0d, 9.2d), N.setY, ref S[275], J.Y(J.Get(H_100, N.yard, ref S[276]), ref S[277])), ((J.Gn(H_100, N.yaw, ref S[278]) + Math.PI) + 0.3d));
if (((Math.Floor((J.N(t_102) / 1.05d)) != Math.Floor(((J.N(t_102) - J.N(dt_98)) / 1.05d))) && (J.N(t_102) > 0.6d))) { _ = M_audio.sfx_20((Val)("thud"), 0.5d);
_ = M_fx.burst_22(J.M(H_100, N.w, ref S[279], (-2.1d), 5d, 2.4d), J.O(L5, 4d, 14202992d, 2d, 0.6d, 0.18d));
}
_ = J.M(self, N.say, ref S[280], "a", 1.4d, "Sable", "Mind that hole! There's a little room under it. It's only storage.", 3.8d);
_ = J.M(self, N.say, ref S[281], "b", 5.9d, "Sable", "Come on down. Soup's ready!", 3d);
} else if ((J.N(t_102) < 15d)) { Val T_114 = J.Get(H_100, N.table, ref S[282]);
double k_115 = ((J.N(t_102) - 9.4d) / 5.6d);
_ = J.M(J.M(J.Get(pl_101, N.pos, ref S[283]), N.copy, ref S[284], T_114), N.add, ref S[285], J.M(v_12, N.set, ref S[286], (-1.5d), 0d, 0.9d));
_ = J.Set(J.Get(pl_101, N.pos, ref S[293]), N.y, ref S[294], M_world.groundAt_145(J.Xn(J.Get(pl_101, N.pos, ref S[288]), ref S[289]), J.Zn(J.Get(pl_101, N.pos, ref S[290]), ref S[291]), (J.Yn(T_114, ref S[292]) + 2d)));
_ = J.Set(pl_101, N.yaw, ref S[301], Lib.Atan2((J.Xn(T_114, ref S[295]) - J.Xn(J.Get(pl_101, N.pos, ref S[296]), ref S[297])), (J.Zn(T_114, ref S[298]) - J.Zn(J.Get(pl_101, N.pos, ref S[299]), ref S[300]))));
_ = J.M(self, N.sable, ref S[302], gy_107(J.M(J.M(T_114, N.clone, ref S[303]), N.add, ref S[304], (Val)new Three.Vector3(1.6d, 0d, (-0.5d))), 0d), (-1.4d));
_ = cam_105(gy_107(J.M(J.M(T_114, N.clone, ref S[305]), N.add, ref S[306], (Val)new Three.Vector3(((-0.4d) + (k_115 * 0.5d)), 0d, (3.5d - (k_115 * 0.4d)))), 2.1d), J.M(J.M(T_114, N.clone, ref S[307]), N.add, ref S[308], (Val)new Three.Vector3(0d, 0.95d, 0d)), 44d);
_ = J.M(self, N.say, ref S[309], "c", 10.6d, "Sable", "Three bowls. I always do that.", 3.2d);
} else if ((J.N(t_102) < 24.5d)) { Val p_116 = M_world.P_148((Val)("home"), 1.2d, 1.8d, 0d);
Val s_117 = gy_107(J.M(J.M(p_116, N.clone, ref S[310]), N.add, ref S[311], (Val)new Three.Vector3(((-J.Zn(D2_104, ref S[312])) * 1.7d), 0d, (J.Xn(D2_104, ref S[313]) * 1.7d))), 0d);
_ = J.M(J.Get(pl_101, N.pos, ref S[314]), N.copy, ref S[315], p_116);
_ = J.Set(pl_101, N.yaw, ref S[318], Lib.Atan2(J.Xn(D2_104, ref S[316]), J.Zn(D2_104, ref S[317])));
_ = J.M(self, N.sable, ref S[319], s_117, J.Get(pl_101, N.yaw, ref S[320]));
Val pos_118 = gy_107(J.M(J.M(J.M(p_116, N.clone, ref S[321]), N.addScaledVector, ref S[322], D2_104, (-5.4d)), N.add, ref S[323], (Val)new Three.Vector3(((-J.Zn(D2_104, ref S[324])) * 0.9d), 0d, (J.Xn(D2_104, ref S[325]) * 0.9d))), 1.15d);
_ = cam_105(pos_118, J.M(J.M(J.M(pos_118, N.clone, ref S[326]), N.addScaledVector, ref S[327], D2_104, 10d), N.setY, ref S[328], (J.Yn(pos_118, ref S[329]) + 3.1d)), 62d);
} else if ((J.N(t_102) < 30.6d)) { double k_119 = ((J.N(t_102) - 24.5d) / 6.1d);
double a_120 = ((Lib.Atan2((-J.Zn(D_103, ref S[330])), (-J.Xn(D_103, ref S[331]))) + 0.7d) - (k_119 * 0.25d));
_ = cam_105((Val)new Three.Vector3(((J.Xn(J.Get(H_100, N.p, ref S[332]), ref S[333]) + (Lib.Cos(a_120) * 34d)) - 6d), ((J.Yn(J.Get(H_100, N.p, ref S[334]), ref S[335]) + 17d) - (k_119 * 4d)), ((J.Zn(J.Get(H_100, N.p, ref S[336]), ref S[337]) + (Lib.Sin(a_120) * 34d)) + 4d)), (Val)new Three.Vector3((J.Xn(J.Get(H_100, N.p, ref S[338]), ref S[339]) - 5d), (J.Yn(J.Get(H_100, N.p, ref S[340]), ref S[341]) + 1d), (J.Zn(J.Get(H_100, N.p, ref S[342]), ref S[343]) + 5d)), 50d);
_ = J.M(J.Get(pl_101, N.pos, ref S[344]), N.copy, ref S[345], M_world.P_148((Val)("home"), 1.2d, 1.8d, 0d));
_ = J.Set(pl_101, N.yaw, ref S[348], Lib.Atan2(J.Xn(D2_104, ref S[346]), J.Zn(D2_104, ref S[347])));
} else { Val L_122 = default(Val);
Val s_121 = J.M(H_100, N.w, ref S[349], 0.6d, 0d, 5.3d);
L_122 = J.M(H_100, N.w, ref S[350], (-0.35d), 0d, 5.5d);
{ Arr t21 = J.It(J.A(s_121, L_122)); for (int it21 = 0; it21 < t21.n; it21++) { Val q_127 = t21.a[it21];
{ _ = J.Set(q_127, N.y, ref S[355], M_world.groundAt_145(J.Xn(q_127, ref S[351]), J.Zn(q_127, ref S[352]), (J.Yn(J.Get(H_100, N.p, ref S[353]), ref S[354]) + 3d)));
} } }
Val n_123 = J.M(H_100, N.w, ref S[356], (-1.5d), 0d, 5.7d);
_ = J.Set(n_123, N.y, ref S[361], M_world.groundAt_145(J.Xn(n_123, ref S[357]), J.Zn(n_123, ref S[358]), (J.Yn(J.Get(H_100, N.p, ref S[359]), ref S[360]) + 3d)));
_ = J.M(self, N.sable, ref S[362], s_121, (J.Gn(H_100, N.yaw, ref S[363]) - 0.75d));
_ = J.M(J.Get(J.Get(self, N.lantern, ref S[364]), N.position, ref S[365]), N.copy, ref S[366], L_122);
_ = J.Set(J.Get(self, N.lantern, ref S[368]), N.visible, ref S[369], true);
double k_124 = sm_13(34.5d, 37.5d, t_102);
Val far_125 = J.M(H_100, N.w, ref S[370], (-5.2d), 0d, 6.4d);
_ = J.Set(far_125, N.y, ref S[375], M_world.groundAt_145(J.Xn(far_125, ref S[371]), J.Zn(far_125, ref S[372]), (J.Yn(J.Get(H_100, N.p, ref S[373]), ref S[374]) + 3d)));
_ = J.M(J.Get(pl_101, N.pos, ref S[376]), N.lerpVectors, ref S[377], far_125, n_123, k_124);
_ = J.Set(J.Get(pl_101, N.pos, ref S[385]), N.y, ref S[386], M_world.groundAt_145(J.Xn(J.Get(pl_101, N.pos, ref S[379]), ref S[380]), J.Zn(J.Get(pl_101, N.pos, ref S[381]), ref S[382]), (J.Yn(J.Get(H_100, N.p, ref S[383]), ref S[384]) + 3d)));
_ = J.Set(pl_101, N.yaw, ref S[393], Lib.Atan2((J.Xn(L_122, ref S[387]) - J.Xn(J.Get(pl_101, N.pos, ref S[388]), ref S[389])), (J.Zn(L_122, ref S[390]) - J.Zn(J.Get(pl_101, N.pos, ref S[391]), ref S[392]))));
_ = J.Set(self, N.anim, ref S[394], (((J.N(t_102) < 34.5d) || (J.N(t_102) > 37.4d)) ? "Idle" : "Walking_A"));
if (((J.N(t_102) > 38.4d) && (J.N(t_102) < 43.4d))) { _ = J.Set(self, N.anim, ref S[395], "Interact");
}
if ((J.N(t_102) >= 43.4d)) { _ = J.Set(self, N.anim, ref S[396], "Lie_Down");
}
double u_126 = sm_13(30.6d, 43d, t_102);
_ = cam_105(J.M(H_100, N.w, ref S[397], ((-0.5d) + (u_126 * 0.1d)), (1.3d - (u_126 * 0.1d)), (8.55d - (u_126 * 0.25d))), J.M(H_100, N.w, ref S[398], (-0.45d), 1d, 5.4d), 62d);
_ = J.M(self, N.say, ref S[399], "d", 31.2d, "Sable", "Come on. Light.", 2.6d);
_ = J.M(self, N.say, ref S[400], "e", 34.4d, "Sable", "Please light.", 2.6d);
{ Arr t24 = J.It(J.M(J.A(31d, 32.7d, 34.3d, 36d), N.entries, ref S[401])); for (int it24 = 0; it24 < t24.n; it24++) { Val i_128 = J.At(t24.a[it24], 0d);
Val q_129 = J.At(t24.a[it24], 1d);
{ _ = J.M(self, N.once, ref S[402], ("m" + J.S(i_128)), q_129, J.F0((_17) => { _ = M_audio.sfx_20((Val)("spark"), 0.5d);
_ = M_fx.burst_22(J.M(J.M(L_122, N.clone, ref S[403]), N.setY, ref S[404], (J.Yn(L_122, ref S[405]) + 0.5d)), J.O(L5, 9d, 16767370d, 1.6d, 0.35d, 0.16d));
return default(Val);
}));
} } }
if (((J.N(t_102) > 39d) && (J.N(t_102) < 43d))) { double q_130 = sm_13(39d, 42.6d, t_102);
_ = J.M(J.Get(J.Get(self, N.lampGlow, ref S[406]), N.scale, ref S[407]), N.setScalar, ref S[408], (0.01d + (q_130 * 3.4d)));
_ = J.M(J.Get(J.Get(J.Get(self, N.lamp, ref S[409]), N.material, ref S[410]), N.color, ref S[411]), N.setRGB, ref S[412], (0.23d + (q_130 * 0.77d)), (0.21d + (q_130 * 0.7d)), (0.25d + (q_130 * 0.4d)));
if ((Lib.Random() < (J.N(dt_98) * 60d))) { double a_131 = (Lib.Random() * 6.28d);
_ = M_fx.spawn_19((Val)new Three.Vector3((J.Xn(J.Get(pl_101, N.pos, ref S[413]), ref S[414]) + (Lib.Cos(a_131) * 0.5d)), ((J.Yn(J.Get(pl_101, N.pos, ref S[415]), ref S[416]) + 0.4d) + (Lib.Random() * 1.1d)), (J.Zn(J.Get(pl_101, N.pos, ref S[417]), ref S[418]) + (Lib.Sin(a_131) * 0.5d))), J.O(L6, ((J.Xn(L_122, ref S[419]) - J.Xn(J.Get(pl_101, N.pos, ref S[420]), ref S[421])) * 1.4d), ((((J.Yn(L_122, ref S[422]) + 0.2d) - J.Yn(J.Get(pl_101, N.pos, ref S[423]), ref S[424])) - 0.9d) * 1.2d), ((J.Zn(L_122, ref S[425]) - J.Zn(J.Get(pl_101, N.pos, ref S[426]), ref S[427])) * 1.4d)), J.O(L7, 16767370d, 0.8d, 0.22d, 0d));
}
}
_ = J.M(self, N.once, ref S[428], "lit", 42.6d, J.F0((_18) => { _ = M_audio.sfx_20((Val)("brazier"), default(Val));
_ = M_audio.sfx_20((Val)("wisp"), default(Val));
_ = M_input.rumble_8(0.6d, 0.6d, 500d);
_ = M_fx.burst_22(J.M(J.M(L_122, N.clone, ref S[429]), N.setY, ref S[430], (J.Yn(L_122, ref S[431]) + 0.3d)), J.O(L5, 60d, 16767370d, 5d, 1.1d, 0.35d));
return default(Val);
}));
_ = J.M(self, N.once, ref S[432], "fall", 43.9d, J.F0((_19) => M_audio.sfx_20((Val)("thud"), default(Val))));
_ = J.M(self, N.say, ref S[433], "f", 44.3d, "Sable", "You did it! It's... Hey. Hey! Oh, no.", 2.8d);
_ = J.M(self, N.once, ref S[434], "black", 45.4d, J.F0((_20) => J.M(J.Get(G_99, N.ui, ref S[435]), N.fadeTo, ref S[436], 1d, 1.4d)));
}



_ = J.M(self, N.sky, ref S[437], dt_98);
if ((J.N(t_102) < DARK_17)) { return default(Val);
}
_ = J.M(self, N.clear, ref S[438]);
_ = J.M(J.Get(G_99, N.ui, ref S[439]), N.skipHint, ref S[440], false);
if (J.T(J.Get(self, N.old, ref S[441]))) { _ = J.M(self, N.stop, ref S[442]);
_ = J.M(pl_101, N.teleport, ref S[443], J.Get(self, N.from, ref S[444]), J.Get(self, N.yaw0, ref S[445]));
_ = J.Set(G_99, N.region, ref S[448], J.Get(J.Get(G_99, N.state, ref S[446]), N.checkpoint, ref S[447]));
_ = M_levels.showLevel_12(G_99, J.M(G_99, N.levelOf, ref S[449], J.Get(J.Get(G_99, N.state, ref S[450]), N.checkpoint, ref S[451])));
_ = J.M(G_99, N.snapCamera, ref S[452]);
_ = J.M(J.Get(G_99, N.ui, ref S[453]), N.fadeTo, ref S[454], 0d, 1.2d);
_ = J.M(J.Get(G_99, N.ui, ref S[455]), N.showHud, ref S[456], true);
if (J.NN(out Val t25, J.Get(self, N.after, ref S[457]))) { _ = J.CS(t25, self); }
return default(Val);
}
_ = J.Set(self, N.stage, ref S[458], "wake");
_ = J.Set(self, N.t, ref S[459], 0d);
_ = J.Set(self, N.said, ref S[460], (Val)J.O0());
_ = J.Set(self, N.day, ref S[461], 0d);
_ = J.M(G_99, N.join, ref S[462], "ember");
return default(Val);
}
public static Val Opening_18_sky(Val self, Val dt_132) { Val G_133 = default(Val);
G_133 = J.Get(self, N.G, ref S[463]);
Val H_134 = J.Get(G_133, N.house, ref S[464]);
Val t_135 = J.Get(self, N.t, ref S[465]);
Val c_136 = J.Get(J.Get(G_133, N.camera, ref S[466]), N.position, ref S[467]);
_ = J.Set(J.Get(self, N.crack, ref S[469]), N.visible, ref S[470], ((J.N(t_135) > CRACK_14) && (J.N(t_135) < (BREAK_15 + 1.4d))));
_ = J.M(J.Get(J.Get(self, N.crack, ref S[471]), N.position, ref S[472]), N.copy, ref S[473], (J.T(J.Get(G_133, N.camView, ref S[474])) ? J.Get(J.Get(G_133, N.camView, ref S[475]), N.pos, ref S[476]) : c_136));
if (J.T(J.Get(J.Get(self, N.crack, ref S[477]), N.visible, ref S[478]))) { { Arr t28 = J.It(J.Get(self, N.parts, ref S[479])); for (int it28 = 0; it28 < t28.n; it28++) { Val q_138 = t28.a[it28];
{ _ = J.Set(J.Get(q_138, N.m, ref S[483]), N.visible, ref S[484], ((J.N(t_135) - CRACK_14) > (J.N(J.Get(q_138, N.t, ref S[482])) * 1.5d)));
} } }
double k_137 = ((J.N(t_135) < BREAK_15) ? 1d : Lib.Max(0d, (1d - ((J.N(t_135) - BREAK_15) / 1.4d))));
_ = J.M(J.Get(J.Get(self, N.crackMat, ref S[485]), N.color, ref S[486]), N.setRGB, ref S[487], k_137, (0.96d * k_137), (0.86d * k_137));
if ((k_137 < 0.5d)) { _ = J.Set(J.Get(self, N.crack, ref S[489]), N.visible, ref S[490], false);
}
}
_ = J.M(self, N.once, ref S[491], "crack", CRACK_14, J.F0((_22) => { _ = M_audio.sfx_20((Val)("thunder"), default(Val));
_ = J.M(G_133, N.shake, ref S[492], 0.5d);
_ = M_input.rumble_8(0.7d, 0.5d, 700d);
return default(Val);
}));
_ = J.M(self, N.once, ref S[493], "low", (CRACK_14 - 0.9d), J.F0((_23) => { _ = M_audio.sfx_20((Val)("growl"), 0.7d);
_ = M_input.rumble_8(0.3d, 0.1d, 800d);
_ = J.M(G_133, N.shake, ref S[494], 0.12d);
return default(Val);
}));
_ = J.M(self, N.once, ref S[495], "up", (CRACK_14 + 1.4d), J.F0((_24) => { _ = M_audio.sfx_20((Val)("thunder"), 0.7d);
_ = J.M(G_133, N.shake, ref S[496], 0.3d);
return default(Val);
}));
_ = J.M(self, N.once, ref S[497], "break", BREAK_15, J.F0((_25) => { _ = M_audio.sfx_20((Val)("heart"), default(Val));
_ = M_audio.sfx_20((Val)("thunder"), default(Val));
_ = M_audio.sfx_20((Val)("terra"), default(Val));
_ = J.M(G_133, N.shake, ref S[498], 1d);
_ = M_input.rumble_8(1d, 1d, 1200d);
_ = J.M(J.Get(G_133, N.ui, ref S[499]), N.flash, ref S[500], 0.9d, "#fff3d0");
return default(Val);
}));
_ = J.Set(self, N.apart, ref S[501], (Lib.Max(0d, (J.N(t_135) - BREAK_15)) / 1.6d));
_ = J.Set(self, N.day, ref S[502], (1d - sm_13(21d, 29.5d, t_135)));
{ Arr t31 = J.It(J.Get(self, N.bits, ref S[503])); for (int it31 = 0; it31 < t31.n; it31++) { Val b_139 = t31.a[it31];
{ double k_140 = ((J.N(t_135) - J.N(J.Get(b_139, N.t0, ref S[504]))) / J.N(J.Get(b_139, N.T, ref S[505])));
_ = J.Set(J.Get(b_139, N.c, ref S[507]), N.visible, ref S[508], ((k_140 > 0d) && (k_140 < 1d)));
if (!J.T(J.Get(J.Get(b_139, N.c, ref S[509]), N.visible, ref S[510]))) { if (((k_140 >= 1d) && !J.T(J.Get(b_139, N.done, ref S[511])))) { _ = J.Set(b_139, N.done, ref S[512], 1d);
_ = M_audio.sfx_20((Val)("thud"), 0.4d);
_ = J.M(G_133, N.shake, ref S[513], 0.1d);
}
continue;
}
double e_141 = (k_140 * (0.6d + (0.4d * k_140)));
_ = J.M(J.Get(J.Get(b_139, N.c, ref S[514]), N.position, ref S[515]), N.lerpVectors, ref S[516], J.Get(b_139, N.a, ref S[517]), J.Get(b_139, N.b, ref S[518]), e_141);
_ = J.Set(J.Tmp(out Val t34, J.Get(J.Get(b_139, N.c, ref S[519]), N.position, ref S[520])), N.y, ref S[523], (J.Yn(t34, ref S[521]) + (Lib.Sin((Lib.Min(1d, e_141) * Math.PI)) * J.N(J.Get(b_139, N.up, ref S[522])))));
_ = J.Set(J.Tmp(out Val t35, J.Get(J.Get(b_139, N.c, ref S[524]), N.rotation, ref S[525])), N.x, ref S[527], (J.Xn(t35, ref S[526]) + (J.N(dt_132) * 2d)));
_ = J.Set(J.Tmp(out Val t36, J.Get(J.Get(b_139, N.c, ref S[528]), N.rotation, ref S[529])), N.z, ref S[531], (J.Zn(t36, ref S[530]) + (J.N(dt_132) * 1.4d)));
{ double i_142 = 0d;
for (; (i_142 < 2d); i_142++) { { _ = M_fx.spawn_19(J.M(J.M(v_12, N.copy, ref S[532], J.Get(J.Get(b_139, N.c, ref S[533]), N.position, ref S[534])), N.add, ref S[535], (Val)new Three.Vector3(((Lib.Random() - 0.5d) * 4d), ((Lib.Random() - 0.5d) * 4d), ((Lib.Random() - 0.5d) * 4d))), J.O(L6, 0d, 2d, 0d), J.O(L7, (J.T(i_142) ? 16751162d : 5917264d), (J.T(i_142) ? 1.1d : 2.4d), (J.T(i_142) ? 5d : 7d), 0d));
} } }
} } }
if (((J.N(t_135) > (LAND_16 - 2.2d)) && (J.N(t_135) < DARK_17))) { Val to_144 = default(Val);
double k_143 = Lib.Min(1d, (((J.N(t_135) - LAND_16) + 2.2d) / 2.2d));
to_144 = J.M(H_134, N.w, ref S[536], (-3.4d), 0d, 6.4d);
_ = J.Set(to_144, N.y, ref S[541], (M_world.groundAt_145(J.Xn(to_144, ref S[537]), J.Zn(to_144, ref S[538]), (J.Yn(J.Get(H_134, N.p, ref S[539]), ref S[540]) + 3d)) + 0.12d));
_ = J.Set(J.Get(self, N.egg, ref S[543]), N.visible, ref S[544], true);
_ = J.M(J.Get(J.Get(self, N.egg, ref S[545]), N.position, ref S[546]), N.set, ref S[547], (J.Xn(to_144, ref S[548]) - ((1d - k_143) * 34d)), (J.Yn(to_144, ref S[549]) + ((1d - (k_143 * k_143)) * 48d)), (J.Zn(to_144, ref S[550]) + ((1d - k_143) * 30d)));
if ((k_143 < 1d)) { _ = J.M(J.Get(J.Get(self, N.egg, ref S[551]), N.scale, ref S[552]), N.setScalar, ref S[553], (4d - (3d * k_143)));
_ = M_fx.spawn_19(J.Get(J.Get(self, N.egg, ref S[554]), N.position, ref S[555]), J.O(L6, 0d, 1d, 0d), J.O(L7, 16756816d, 1.2d, 1.2d, 0d));
} else { _ = J.M(self, N.once, ref S[556], "egg", LAND_16, J.F0((_26) => { _ = M_audio.sfx_20((Val)("pop"), default(Val));
_ = M_fx.burst_22(to_144, J.O(L5, 30d, 16762976d, 4d, 0.8d, 0.3d));
_ = J.M(J.Get(J.Get(self, N.egg, ref S[557]), N.scale, ref S[558]), N.setScalar, ref S[559], 1d);
return default(Val);
}));
}
if ((J.N(t_135) > 35d)) { _ = J.Set(J.Get(self, N.egg, ref S[561]), N.visible, ref S[562], false);
}
}
return default(Val);
}
public static Val Opening_18_clear(Val self) { Val G_145 = J.Get(self, N.G, ref S[563]);
{ Arr t39 = J.It(J.Get(self, N.gone, ref S[564])); for (int it39 = 0; it39 < t39.n; it39++) { Val g_146 = t39.a[it39];
{ if (!J.T(J.Get(g_146, N.dead, ref S[565]))) { _ = J.Set(J.Get(g_146, N.obj, ref S[567]), N.visible, ref S[568], true);
}
} } }
_ = J.M(J.Get(G_145, N.scene, ref S[569]), N.remove, ref S[570], J.Get(self, N.crack, ref S[571]));
{ Arr t41 = J.It(J.Get(self, N.parts, ref S[572])); for (int it41 = 0; it41 < t41.n; it41++) { Val q_147 = t41.a[it41];
{ _ = J.M(J.Get(J.Get(q_147, N.m, ref S[573]), N.geometry, ref S[574]), N.dispose, ref S[575]);
} } }
{ Arr t42 = J.It(J.Get(self, N.bits, ref S[576])); for (int it42 = 0; it42 < t42.n; it42++) { Val b_148 = t42.a[it42];
{ _ = J.M(J.Get(G_145, N.scene, ref S[577]), N.remove, ref S[578], J.Get(b_148, N.c, ref S[579]));
_ = J.M(J.Get(J.Get(J.Get(J.Get(b_148, N.c, ref S[580]), N.userData, ref S[581]), N.rock, ref S[582]), N.geometry, ref S[583]), N.dispose, ref S[584]);
} } }
_ = J.Set(self, N.bits, ref S[585], J.A());
_ = J.Set(J.Get(self, N.egg, ref S[587]), N.visible, ref S[588], false);
_ = J.Set(J.Get(self, N.lantern, ref S[590]), N.visible, ref S[591], false);
_ = J.Set(self, N.apart, ref S[592], 0d);
_ = J.Set(J.Get(M_world.world_170, N.beams, ref S[595]), N.visible, ref S[596], J.Get(self, N.beams, ref S[594]));
_ = J.M(self, N.sable, ref S[597], J.Get(self, N.keep, ref S[598]), 0.6d);
return default(Val);
}
public static Val Opening_18_wake(Val self, Val dt_149) { Val G_150 = default(Val);
G_150 = J.Get(self, N.G, ref S[599]);
Val pl_151 = J.Get(G_150, N.player, ref S[600]);
Val t_152 = J.Get(self, N.t, ref S[601]);
Val e_153 = J.Get(J.Get(G_150, N.wisps, ref S[602]), N.ember, ref S[603]);
Val bed_154 = M_world.P_148((Val)("home"), 0.6d, 2.2d, 0d);
_ = J.M(J.Get(pl_151, N.pos, ref S[604]), N.copy, ref S[605], bed_154);
_ = J.Set(pl_151, N.yaw, ref S[606], 2.3d);
_ = J.Set(self, N.anim, ref S[607], "Lie_Idle");
Val n_155 = J.M(J.M(bed_154, N.clone, ref S[608]), N.add, ref S[609], (Val)new Three.Vector3((Lib.Sin(J.Gn(pl_151, N.yaw, ref S[610])) * (-0.55d)), 0.62d, (Lib.Cos(J.Gn(pl_151, N.yaw, ref S[611])) * (-0.55d))));
if ((J.N(t_152) < 2.2d)) { _ = J.Set(G_150, N.camView, ref S[617], J.O(L4, J.M(J.M(bed_154, N.clone, ref S[612]), N.add, ref S[613], (Val)new Three.Vector3(1.6d, 1.1d, 1.8d)), J.M(J.M(bed_154, N.clone, ref S[614]), N.setY, ref S[615], (J.Yn(bed_154, ref S[616]) + 0.35d)), 40d));
return default(Val);
}
_ = J.M(self, N.once, ref S[618], "in", 2.2d, J.F0((_29) => { _ = J.M(J.Get(G_150, N.ui, ref S[619]), N.fadeTo, ref S[620], 0d, 2.2d);
_ = J.M(J.Get(G_150, N.ui, ref S[621]), N.skipHint, ref S[622], false);
return default(Val);
}));
_ = J.Set(J.Get(e_153, N.obj, ref S[624]), N.visible, ref S[625], true);
_ = J.M(J.M(J.Get(J.Get(e_153, N.obj, ref S[626]), N.position, ref S[627]), N.copy, ref S[628], n_155), N.add, ref S[629], J.M(v_12, N.set, ref S[630], (Lib.Sin((J.N(t_152) * 3.1d)) * 0.05d), (Math.Abs(Lib.Sin((J.N(t_152) * 4d))) * 0.1d), 0d));
double k_156 = sm_13(2.2d, 12d, t_152);
_ = J.Set(G_150, N.camView, ref S[639], J.O(L4, J.M(J.M(bed_154, N.clone, ref S[631]), N.add, ref S[632], (Val)new Three.Vector3((1.5d - (k_156 * 0.3d)), (1d + (k_156 * 0.5d)), (2d + (k_156 * 0.5d)))), J.M(J.M(J.M(bed_154, N.clone, ref S[633]), N.lerp, ref S[634], J.Get(J.Get(G_150, N.keeper, ref S[635]), N.pos, ref S[636]), (0.2d * k_156)), N.setY, ref S[637], ((J.Yn(bed_154, ref S[638]) + 0.4d) + (k_156 * 0.35d))), 42d));
_ = J.M(self, N.say, ref S[640], "a", 3.4d, "Ember", "He's moving! Sable, he's moving!", 2.6d);
_ = J.M(self, N.say, ref S[641], "b", 6.2d, "Sable", "You said that on Monday.", 2.3d);
_ = J.M(self, N.say, ref S[642], "c", 8.7d, "Ember", "That was a beetle. This is really him.", 2.8d);
if ((J.N(t_152) > 11.2d)) { _ = J.Set(self, N.anim, ref S[643], "Lie_StandUp");
}
_ = J.M(self, N.once, ref S[644], "bowl", 11.7d, J.F0((_30) => { _ = M_audio.sfx_20((Val)("clang"), default(Val));
_ = M_fx.burst_22(J.M(J.M(J.Get(J.Get(G_150, N.keeper, ref S[645]), N.pos, ref S[646]), N.clone, ref S[647]), N.setY, ref S[648], (J.Yn(J.Get(J.Get(G_150, N.keeper, ref S[649]), N.pos, ref S[650]), ref S[651]) + 0.8d)), J.O(L5, 14d, 14198880d, 2.5d, 0.5d, 0.2d));
return default(Val);
}));
if ((J.N(t_152) > 12.8d)) { _ = J.M(self, N.once, ref S[652], "talk", 12.8d, J.F0((_31) => J.M(self, N.talk, ref S[653])));
}
return default(Val);
}
public static Val Opening_18_talk(Val self) { Val G_157 = default(Val);
G_157 = J.Get(self, N.G, ref S[654]);
_ = J.M(self, N.stop, ref S[655]);
_ = J.M(J.Get(G_157, N.player, ref S[656]), N.play, ref S[657], "Idle", 0.3d);
_ = J.M(J.Get(J.Get(G_157, N.player, ref S[658]), N.lastSafe, ref S[659]), N.copy, ref S[660], J.Get(J.Get(G_157, N.player, ref S[661]), N.pos, ref S[662]));
_ = J.M(J.Get(G_157, N.story, ref S[663]), N.scene, ref S[664], J.A(J.A("sable", "Oh. Hello. Don't get up. No, do. Can you?", "This is Ember. Ember's small, but..."), J.A("ember", "Medium.", "Tell him how long he's been asleep."), J.A("sable", "I was getting to that."), J.A("ember", "Three years!"), J.A("sable", "Ember! ...Yes. It's three years. I put a blanket on you when it snowed.", "You remember the sun breaking? We haven't had a morning since. Nothing grows.", "The pieces came down all over the islands. If we got them back, I think we could mend it.", "There's one up that tower on Emberfall. It was a lot brighter last week."), J.A("ember", "So are we going? We're going."), J.A("sable", "He's been awake for one minute.", "At least have some soup. Where did I put the soup?")), J.F0((_33) => { _ = M_audio.sfx_20((Val)("wisp"), default(Val));
_ = J.M(J.Get(G_157, N.ui, ref S[665]), N.banner, ref S[666], "three years later", "The Long Night", "Fourteen pieces of the sun");
_ = J.M(G_157, N.save, ref S[667]);
if (J.NN(out Val t47, J.Get(self, N.after, ref S[668]))) { _ = J.CS(t47, self); }
return default(Val);
}));
return default(Val);
}
public static Val Opening_18_stop(Val self) { Val G_158 = J.Get(self, N.G, ref S[669]);
_ = J.Set(self, N.playing, ref S[670], false);
_ = J.Set(self, N.day, ref S[671], Val.Null);
if (J.Eq(J.Get(G_158, N.hang, ref S[672]), self)) { _ = J.Set(G_158, N.hang, ref S[673], Val.Null);
}
_ = J.Set(G_158, N.camView, ref S[674], Val.Null);
_ = J.Set(J.Get(J.Get(J.Get(G_158, N.wisps, ref S[678]), N.ember, ref S[679]), N.obj, ref S[680]), N.visible, ref S[681], true);
{ Arr t49 = J.Walk(J.Get(G_158, N.wisps, ref S[682])); for (int it49 = 0; it49 < t49.n; it49++) { string k_159 = J.S(t49.a[it49]);
{ if (J.T(J.Get(J.GetK(J.Get(G_158, N.wisps, ref S[683]), k_159), N.friend, ref S[684]))) { _ = J.Set(J.Get(J.GetK(J.Get(G_158, N.wisps, ref S[687]), k_159), N.obj, ref S[688]), N.visible, ref S[689], true);
}
} } }
_ = J.Set(J.Get(J.Get(J.Get(G_158, N.state, ref S[693]), N.road, ref S[694]), N.said, ref S[695]), N.dawn, ref S[696], 1d);
_ = J.M(G_158, N.save, ref S[697]);
return default(Val);
}
public static Val Opening_18_fireAt(Val self) { return (Val)(false);
}
public static Val Opening_18_waterAt(Val self) { return (Val)(false);
}
public static Val Opening_18_gust(Val self) { return default(Val);
}
public static Val Opening_18_targets(Val self) { return default(Val);
}
public static Val Opening_18_solidHit(Val self) { return (Val)(false);
}
public static Val Opening_18_pound(Val self) { return default(Val);
}
public static Val Opening_18_interact(Val self) { return Val.Null;
}
public static Val Opening_18_update(Val self) { return default(Val);
}
public static double sm_13(double a_19, double b_20, Val x_21) { double t_22 = Lib.Min(1d, Lib.Max(0d, ((J.N(x_21) - a_19) / (b_20 - a_19))));
return ((t_22 * t_22) * (3d - (2d * t_22)));
}
}
}
