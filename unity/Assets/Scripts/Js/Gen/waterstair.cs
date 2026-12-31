// Written by unity/tools/translate from src/waterstair.js. Do not edit: change the browser game and run the tool again.
#pragma warning disable
using System;
using Unity.IL2CPP.CompilerServices;

namespace Wisp.Js {
[Il2CppSetOption(Option.NullChecks, false), Il2CppSetOption(Option.ArrayBoundsChecks, false)]
public static class M_waterstair {
static readonly Site[] S = new Site[775];
static readonly Lit L0 = new Lit(N.key, N.isle, N.home, N.level, N.world, N.@short, N.title, N.where, N.tagline, N.mission, N.hint, N.stone, N.prize);
static readonly Lit L1 = new Lit(N.name, N.desc, N.color);
static readonly Lit L2 = new Lit(N.color, N.emissive, N.transparent, N.opacity);
static readonly Lit L3 = new Lit(N.color, N.emissive, N.transparent, N.opacity, N.side);
static readonly Lit L4 = new Lit(N.x, N.z, N.r, N.top, N.bottom);
static readonly Lit L5 = new Lit(N.id, N.p, N.outs);
static readonly Lit L6 = new Lit(N.color, N.transparent, N.opacity);
static readonly Lit L7 = new Lit(N.fall);
static readonly Lit L8 = new Lit(N.x, N.z, N.r, N.top);
static readonly Lit L9 = new Lit(N.x, N.z, N.r, N.top, N.bottom, N.solid, N.vy);
static readonly Lit L10 = new Lit(N.x, N.z, N.r, N.top, N.bottom, N.solid);
static readonly Lit L11 = new Lit(N.gated);
static readonly Lit L12 = new Lit(N.n, N.color, N.speed, N.life, N.size, N.up);
static readonly Lit L13 = new Lit(N.x, N.y, N.z);
static readonly Lit L14 = new Lit(N.color, N.life, N.size);
public static double F1_11;
public static double F2_12;
public static double TOP_13;
public static double LOCK_H_14;
public static double STEAM_T_15;
public static double LIFT_Q_16;
public static double EASE_17;
public static Val v3_18;
public static Val v4_19;
public static readonly Cls Waterstair_20 = new Cls("Waterstair");
static Arr kept298;
static Arr kept299;
static Arr kept300;
static Arr kept301;
internal static bool begun;
// As before the first start: nothing of the last one is held on to.
public static void Again() { begun = false; F1_11 = default(double); F2_12 = default(double); TOP_13 = default(double); LOCK_H_14 = default(double); STEAM_T_15 = default(double); LIFT_Q_16 = default(double); EASE_17 = default(double); v3_18 = default(Val); v4_19 = default(Val); }
public static void Init() { if (begun) return; begun = true;
M_dungeon.Init();
M_shaders.Init();
M_world.Init();
M_audio.Init();
M_fx.Init();
M_input.Init();
Main();
}
static Val Main() { Val self = default(Val);
F1_11 = 14d;
F2_12 = 27d;
TOP_13 = 38d;
LOCK_H_14 = F1_11;
STEAM_T_15 = 7d;
LIFT_Q_16 = 0.6d;
EASE_17 = 1.4d;
v3_18 = (Val)new Three.Vector3();
v4_19 = (Val)new Three.Vector3();
Waterstair_20.Setup((Val)M_dungeon.Dungeon_16);
Waterstair_20.ctor = (Fn)J.F1(Waterstair_20_ctor).o;
Waterstair_20.Getter(N.gateOpen, J.F0(Waterstair_20_get_gateOpen));
Waterstair_20.Method(N.dammed, J.F1(Waterstair_20_dammed));
Waterstair_20.Method(N.open, J.F1(Waterstair_20_open));
Waterstair_20.Method(N.flow, J.F1(Waterstair_20_flow));
Waterstair_20.Method(N.q, J.F1(Waterstair_20_q));
Waterstair_20.Method(N.restoreMore, J.F0(Waterstair_20_restoreMore));
Waterstair_20.Method(N.prize, J.F0(Waterstair_20_prize));
Waterstair_20.Method(N.terraAt, J.F1(Waterstair_20_terraAt));
Waterstair_20.Method(N.targets, J.F3(Waterstair_20_targets));
Waterstair_20.Method(N.fireAt, J.F2(Waterstair_20_fireAt));
Waterstair_20.Method(N.gust, J.F2(Waterstair_20_gust));
Waterstair_20.Method(N.tick, J.F1(Waterstair_20_tick));
return default(Val);
}
public static Val Waterstair_20_ctor(Val self, Val G_21) { Val C_22 = default(Val);
double y0_23 = default(double);
Val stoneM_29 = default(Val);
Val mossM_31 = default(Val);
_ = M_dungeon.Dungeon_16_ctor(self, G_21, J.O(L0, "wstair", "wstair", "weir", "weir", "weir", "Waterstair", "The Waterstair", "east of Weirholm", "Every floor its own spring", "Reach the top of the Waterstair", "Each floor of the Waterstair has a spring that splits its water like the hill's. Dam a channel with Terra, even up on a floor.", 9081496d, J.O(L1, "The Rain Gourd", "Tide is ready again twice as fast", 5943528d)));
C_22 = J.Get(self, N.C, ref S[0]);
y0_23 = J.Gn(self, N.y0, ref S[1]);
Val at_24(double x_42, double z_43, double y_44) => (Val)new Three.Vector3((J.Xn(C_22, ref S[2]) + x_42), (y0_23 + y_44), (J.Zn(C_22, ref S[3]) + z_43));
Val gat_25(double x_45, double z_46, Val edge_47) { Val p_48 = at_24(x_45, z_46, 0d);
double y_49 = M_world.groundAt_144(J.Xn(p_48, ref S[4]), J.Zn(p_48, ref S[5]), (y0_23 + 4d));
_ = J.Set(p_48, N.y, ref S[6], (((y_49 == (-double.PositiveInfinity)) || J.T(edge_47)) ? (y0_23 + 0.2d) : y_49));
return p_48;
}
Val s_26 = J.Get(G_21, N.scene, ref S[7]);
Val L_27(double c_50, Val p4_1) { Val o_51 = J.Def(p4_1) ? p4_1 : (Val)J.O0();
return M_shaders.patchLit_16((Val)new Three.MeshLambertMaterial((Val)J.O0().Put(N.color, c_50).Put(N.flatShading, true).Spread(o_51))); }
Val woodM_28 = J.Set(self, N.woodM, ref S[8], L_27(6965806d, default(Val)));
stoneM_29 = J.Get(self, N.stoneM, ref S[9]);
Val darkM_30 = L_27(4870216d, default(Val));
_ = J.Set(self, N.waterM, ref S[10], (Val)new Three.MeshLambertMaterial(J.O(L2, 4889304d, 1194586d, true, 0.88d)));
_ = J.Set(self, N.fallM, ref S[11], (Val)new Three.MeshLambertMaterial(J.O(L3, 11065592d, 2775674d, true, 0.8d, Three.DoubleSide)));
mossM_31 = L_27(4880970d, default(Val));
Val deck_32(Val p_52, double r_53) { _ = J.M(self, N.floor, ref S[12], p_52, J.Y(p_52, ref S[13]), r_53, 8048895d);
double h_54 = (J.Yn(p_52, ref S[14]) - y0_23);
Val col_55 = J.M(self, N.lv, ref S[15], (Val)new Three.Mesh((Val)new Three.CylinderGeometry(1.1d, 1.5d, h_54, 8d), stoneM_29));
_ = J.M(J.M(J.Get(col_55, N.position, ref S[16]), N.copy, ref S[17], p_52), N.setY, ref S[18], ((J.Yn(p_52, ref S[19]) - (h_54 / 2d)) - 0.6d));
_ = J.Set(col_55, N.castShadow, ref S[20], true);
{ Arr t1 = (kept298 ??= J.It(J.A(0.12d, 0.5d))); for (int it1 = 0; it1 < t1.n; it1++) { Val t_56 = t1.a[it1];
{ Val band_57 = J.M(self, N.lv, ref S[21], (Val)new Three.Mesh((Val)new Three.CylinderGeometry(((1.5d - (J.N(t_56) * 0.4d)) + 0.06d), ((1.5d - (J.N(t_56) * 0.4d)) + 0.1d), 1.2d, 8d), mossM_31));
_ = J.M(J.M(J.Get(band_57, N.position, ref S[22]), N.copy, ref S[23], p_52), N.setY, ref S[24], (y0_23 + (h_54 * J.N(t_56))));
} } }
_ = J.M(M_world.colliders_154, N.push, ref S[25], J.O(L4, J.X(p_52, ref S[26]), J.Z(p_52, ref S[27]), 1.4d, (J.Yn(p_52, ref S[28]) - 0.8d), (y0_23 - 1d)));
return default(Val);
}
_ = J.Set(self, N.f1, ref S[29], at_24(10d, (-4d), F1_11));
_ = deck_32(J.Get(self, N.f1, ref S[30]), 7d);
_ = J.Set(self, N.f2, ref S[31], at_24(2d, (-12.5d), F2_12));
_ = deck_32(J.Get(self, N.f2, ref S[32]), 6d);
_ = J.Set(self, N.topC, ref S[33], at_24((-9.5d), (-15d), TOP_13));
_ = deck_32(J.Get(self, N.topC, ref S[34]), 5d);
_ = J.M(self, N.beam, ref S[35], J.Get(self, N.topC, ref S[36]), 5943528d);
_ = J.Set(self, N.springs, ref S[37], J.A());
_ = J.Set(self, N.edges, ref S[38], J.A());
Val spring_33(string id_58, Val p_59) { Val sp_60 = J.O(L5, id_58, p_59, J.A());
_ = J.M(J.Get(self, N.springs, ref S[39]), N.push, ref S[40], sp_60);
Val g_61 = J.M(self, N.lv, ref S[41], (Val)new Three.Group());
_ = J.M(J.Get(g_61, N.position, ref S[42]), N.copy, ref S[43], p_59);
Val rim_62 = (Val)new Three.Mesh((Val)new Three.TorusGeometry(1.2d, 0.3d, 6d, 14d), stoneM_29);
_ = J.Set(J.Get(rim_62, N.rotation, ref S[45]), N.x, ref S[46], (Math.PI / 2d));
_ = J.Set(J.Get(rim_62, N.position, ref S[48]), N.y, ref S[49], 0.3d);
_ = J.M(g_61, N.add, ref S[50], rim_62);
Val w_63 = (Val)new Three.Mesh((Val)new Three.CircleGeometry(1.1d, 14d), J.Get(self, N.waterM, ref S[51]));
_ = J.Set(J.Get(w_63, N.rotation, ref S[53]), N.x, ref S[54], ((-Math.PI) / 2d));
_ = J.Set(J.Get(w_63, N.position, ref S[56]), N.y, ref S[57], 0.3d);
_ = J.M(g_61, N.add, ref S[58], w_63);
_ = J.M(M_world.colliders_154, N.push, ref S[59], J.O(L4, J.X(p_59, ref S[60]), J.Z(p_59, ref S[61]), 1.3d, (J.Yn(p_59, ref S[62]) + 0.5d), (J.Yn(p_59, ref S[63]) - 1d)));
return sp_60;
}
Val chan_34(Val sp_64, string id_65, Val pts_66, Val p7_3) { Val o_67 = J.Def(p7_3) ? p7_3 : (Val)J.O0();
Val ps_68 = J.M(pts_66, N.map, ref S[64], J.F1((_8, q_73) => J.M(q_73, N.clone, ref S[65])));
Val e_69 = (Val)J.O0().Put(N.id, id_65).Put(N.sp, sp_64).Put(N.pts, ps_68).Put(N.q, 0d).Put(N.want, 0d).Spread(o_67);
Val a_70 = J.At(ps_68, 0d);
Val b_71 = J.At(ps_68, 1d);
Val d_72 = J.M(J.M(J.M(J.M(v3_18, N.copy, ref S[66], b_71), N.sub, ref S[67], a_70), N.setY, ref S[68], 0d), N.normalize, ref S[69]);
_ = J.Set(e_69, N.dam, ref S[72], J.M(J.M(a_70, N.clone, ref S[70]), N.addScaledVector, ref S[71], d_72, 1.5d));
_ = J.Set(e_69, N.water, ref S[73], J.A());
{ double k_74 = 0d;
for (; (k_74 < (J.Len(ps_68) - 1d)); k_74++) { { Val A_75 = J.At(ps_68, k_74);
Val B_76 = J.At(ps_68, (k_74 + 1d));
double len_77 = Lib.Hypot((J.Xn(B_76, ref S[74]) - J.Xn(A_75, ref S[75])), (J.Zn(B_76, ref S[76]) - J.Zn(A_75, ref S[77])));
double yaw_78 = Lib.Atan2((J.Xn(B_76, ref S[78]) - J.Xn(A_75, ref S[79])), (J.Zn(B_76, ref S[80]) - J.Zn(A_75, ref S[81])));
Val mid_79 = J.M(J.M(A_75, N.clone, ref S[82]), N.lerp, ref S[83], B_76, 0.5d);
{ Arr t6 = (kept299 ??= J.It(J.A(J.A(2d, 0.3d, (-0.1d)), J.A(0.3d, 0.62d, 0.25d)))); for (int it6 = 0; it6 < t6.n; it6++) { Val sx_81 = J.At(t6.a[it6], 0d);
Val h_82 = J.At(t6.a[it6], 1d);
Val y_83 = J.At(t6.a[it6], 2d);
{ { Arr t7 = J.It(((J.N(sx_81) < 1d) ? J.A((-0.84d), 0.84d) : J.A(0d))); for (int it7 = 0; it7 < t7.n; it7++) { Val off_84 = t7.a[it7];
{ Val m_85 = J.M(self, N.lv, ref S[84], (Val)new Three.Mesh((Val)new Three.BoxGeometry(sx_81, h_82, (len_77 + 0.05d)), stoneM_29));
_ = J.M(J.M(J.Get(m_85, N.position, ref S[85]), N.copy, ref S[86], mid_79), N.add, ref S[87], J.M(v4_19, N.set, ref S[88], (Lib.Cos(yaw_78) * J.N(off_84)), y_83, ((-Lib.Sin(yaw_78)) * J.N(off_84))));
_ = J.Set(J.Get(m_85, N.rotation, ref S[90]), N.y, ref S[91], yaw_78);
} } }
} } }
Val w_80 = J.M(self, N.lv, ref S[92], (Val)new Three.Mesh((Val)new Three.BoxGeometry(1.4d, 0.16d, (len_77 + 0.05d)), J.Get(self, N.waterM, ref S[93])));
_ = J.M(J.M(J.Get(w_80, N.position, ref S[94]), N.copy, ref S[95], mid_79), N.setY, ref S[96], (J.Yn(mid_79, ref S[97]) + 0.12d));
_ = J.Set(J.Get(w_80, N.rotation, ref S[99]), N.y, ref S[100], yaw_78);
_ = J.M(J.Get(e_69, N.water, ref S[101]), N.push, ref S[102], w_80);
} } }
if (J.T(J.Get(o_67, N.fall, ref S[103]))) { Val end_86 = J.At(ps_68, (J.Len(ps_68) - 1d));
Val f_87 = J.M(self, N.lv, ref S[104], (Val)new Three.Mesh((Val)new Three.PlaneGeometry(1.4d, 1d), J.Get(self, N.fallM, ref S[105])));
_ = J.M(J.Get(f_87, N.geometry, ref S[106]), N.translate, ref S[107], 0d, (-0.5d), 0d);
_ = J.M(J.M(J.Get(f_87, N.position, ref S[108]), N.copy, ref S[109], end_86), N.setY, ref S[110], (J.Yn(end_86, ref S[111]) + 0.15d));
_ = J.Set(J.Get(f_87, N.rotation, ref S[117]), N.y, ref S[118], Lib.Atan2((J.Xn(end_86, ref S[113]) - J.Xn(J.At(ps_68, (J.Len(ps_68) - 2d)), ref S[114])), (J.Zn(end_86, ref S[115]) - J.Zn(J.At(ps_68, (J.Len(ps_68) - 2d)), ref S[116]))));
_ = J.Set(J.Get(f_87, N.scale, ref S[121]), N.y, ref S[122], J.Get(o_67, N.fall, ref S[120]));
_ = J.Set(e_69, N.fallM, ref S[123], f_87);
}
if (J.T(J.Get(o_67, N.fall, ref S[124]))) { Val end_88 = J.At(ps_68, (J.Len(ps_68) - 1d));
double gy_89 = M_world.groundAt_144(J.Xn(end_88, ref S[125]), J.Zn(end_88, ref S[126]), (J.Yn(end_88, ref S[127]) - 1d));
if ((gy_89 > ((J.Yn(end_88, ref S[130]) - J.N(J.Get(o_67, N.fall, ref S[131]))) - 2d))) { Val fm_90 = J.M(self, N.lv, ref S[132], (Val)new Three.Mesh((Val)new Three.CircleGeometry(1.5d, 12d), (Val)new Three.MeshBasicMaterial(J.O(L6, 15267583d, true, 0.75d))));
_ = J.Set(J.Get(fm_90, N.rotation, ref S[134]), N.x, ref S[135], ((-Math.PI) / 2d));
_ = J.M(J.Get(fm_90, N.position, ref S[136]), N.set, ref S[137], J.X(end_88, ref S[138]), (gy_89 + 0.08d), J.Z(end_88, ref S[139]));
_ = J.Set(e_69, N.foam, ref S[140], fm_90);
}
}
_ = J.M(J.Get(sp_64, N.outs, ref S[141]), N.push, ref S[142], e_69);
_ = J.M(J.Get(self, N.edges, ref S[143]), N.push, ref S[144], e_69);
return e_69;
}
Val s0_35 = spring_33("s0", gat_25((-6d), 2d, default(Val)));
Val lk_36 = J.Set(self, N.lockC, ref S[145], at_24(6d, 8d, 0d));
_ = J.Set(lk_36, N.y, ref S[148], M_world.groundAt_144(J.Xn(lk_36, ref S[146]), J.Zn(lk_36, ref S[147]), (y0_23 + 4d)));
_ = chan_34(s0_35, "lock", J.A(gat_25((-4.8d), 2.6d, default(Val)), gat_25(2.6d, 7.4d, default(Val))), default(Val));
_ = chan_34(s0_35, "spill", J.A(gat_25((-6d), 0.8d, default(Val)), gat_25((-6d), (-14d), default(Val)), gat_25((-11d), (-24.5d), (Val)(true))), J.O(L7, 16d));
_ = J.Set(self, N.pond, ref S[149], gat_25((-14d), 10d, default(Val)));
_ = chan_34(s0_35, "pond", J.A(gat_25((-7.2d), 2.6d, default(Val)), gat_25((-12.4d), 8.8d, default(Val))), default(Val));
{ Val g_91 = J.M(self, N.lv, ref S[150], (Val)new Three.Group());
_ = J.M(J.Get(g_91, N.position, ref S[151]), N.copy, ref S[152], J.Get(self, N.pond, ref S[153]));
Val r_92 = (Val)new Three.Mesh((Val)new Three.TorusGeometry(2.2d, 0.3d, 6d, 16d), stoneM_29);
_ = J.Set(J.Get(r_92, N.rotation, ref S[155]), N.x, ref S[156], (Math.PI / 2d));
_ = J.Set(J.Get(r_92, N.position, ref S[158]), N.y, ref S[159], 0.2d);
_ = J.M(g_91, N.add, ref S[160], r_92);
Val w_93 = (Val)new Three.Mesh((Val)new Three.CircleGeometry(2.1d, 16d), J.Get(self, N.waterM, ref S[161]));
_ = J.Set(J.Get(w_93, N.rotation, ref S[163]), N.x, ref S[164], ((-Math.PI) / 2d));
_ = J.Set(J.Get(w_93, N.position, ref S[166]), N.y, ref S[167], 0.15d);
_ = J.M(g_91, N.add, ref S[168], w_93);
}
{ double R_94 = 3.4d;
double H_95 = LOCK_H_14;
double top_96 = ((J.Yn(lk_36, ref S[169]) + H_95) + 0.3d);
Val g_97 = J.M(self, N.lv, ref S[170], (Val)new Three.Group());
_ = J.M(J.Get(g_97, N.position, ref S[171]), N.copy, ref S[172], lk_36);
double n_98 = 14d;
{ double k_104 = 0d;
for (; (k_104 < n_98); k_104++) { { double a_105 = (((k_104 / n_98) * Math.PI) * 2d);
if ((Math.Abs(Lib.Atan2(Lib.Sin((a_105 - Math.PI)), Lib.Cos((a_105 - Math.PI)))) < 0.3d)) { continue;
}
double x_106 = (Lib.Cos(a_105) * R_94);
double z_107 = (Lib.Sin(a_105) * R_94);
Val c_108 = (Val)new Three.Mesh((Val)new Three.BoxGeometry(1.7d, (H_95 + 1d), 0.8d), stoneM_29);
_ = J.M(J.Get(c_108, N.position, ref S[173]), N.set, ref S[174], x_106, ((H_95 + 1d) / 2d), z_107);
_ = J.Set(J.Get(c_108, N.rotation, ref S[176]), N.y, ref S[177], ((-a_105) + (Math.PI / 2d)));
_ = J.Set(c_108, N.castShadow, ref S[178], true);
_ = J.M(g_97, N.add, ref S[179], c_108);
_ = J.M(M_world.colliders_154, N.push, ref S[180], J.O(L8, (J.Xn(lk_36, ref S[181]) + x_106), (J.Zn(lk_36, ref S[182]) + z_107), 0.85d, (top_96 - 0.3d)));
} } }
Val lin_99 = (Val)new Three.Mesh((Val)new Three.BoxGeometry(1d, 1d, 2.2d), darkM_30);
_ = J.M(J.Get(lin_99, N.position, ref S[183]), N.set, ref S[184], (-R_94), 3.2d, 0d);
_ = J.M(g_97, N.add, ref S[185], lin_99);
_ = J.Set(self, N.lockWater, ref S[187], (Val)new Three.Mesh((Val)new Three.CylinderGeometry((R_94 - 0.5d), (R_94 - 0.5d), 1d, 18d), J.Get(self, N.waterM, ref S[186])));
_ = J.M(g_97, N.add, ref S[188], J.Get(self, N.lockWater, ref S[189]));
Val fl_100 = J.Set(self, N.@float, ref S[190], (Val)new Three.Group());
_ = J.M(g_97, N.add, ref S[191], fl_100);
_ = J.M(fl_100, N.add, ref S[192], (Val)new Three.Mesh((Val)new Three.CylinderGeometry(2.3d, 2.3d, 0.5d, 12d), woodM_28));
_ = J.Set(self, N.floatPf, ref S[197], J.O(L9, J.X(lk_36, ref S[193]), J.Z(lk_36, ref S[194]), 2.3d, (J.Yn(lk_36, ref S[195]) + 0.3d), (J.Yn(lk_36, ref S[196]) - 0.15d), true, 0d));
_ = J.M(J.Get(G_21, N.platforms, ref S[198]), N.push, ref S[199], J.Get(self, N.floatPf, ref S[200]));
_ = J.Set(self, N.lockLevel, ref S[201], 0d);
Val to_101 = J.M(J.M(J.M(J.M(v3_18, N.copy, ref S[202], J.Get(self, N.f1, ref S[203])), N.sub, ref S[204], lk_36), N.setY, ref S[205], 0d), N.normalize, ref S[206]);
Val bp_102 = J.M(J.M(lk_36, N.clone, ref S[207]), N.addScaledVector, ref S[208], to_101, (R_94 + 2.2d));
_ = J.Set(bp_102, N.y, ref S[209], top_96);
Val bal_103 = J.M(self, N.lv, ref S[210], (Val)new Three.Mesh((Val)new Three.CylinderGeometry(2.4d, 1.9d, 0.6d, 12d), stoneM_29));
_ = J.M(J.M(J.Get(bal_103, N.position, ref S[211]), N.copy, ref S[212], bp_102), N.setY, ref S[213], (top_96 - 0.3d));
_ = J.M(J.Get(G_21, N.platforms, ref S[214]), N.push, ref S[215], J.O(L10, J.X(bp_102, ref S[216]), J.Z(bp_102, ref S[217]), 2.4d, top_96, (top_96 - 0.5d), true));
}
Val f1_37 = J.Get(self, N.f1, ref S[218]);
Val s1_38 = spring_33("s1", J.M(J.M(f1_37, N.clone, ref S[219]), N.add, ref S[220], J.M(v3_18, N.set, ref S[221], 1d, 0d, 0.5d)));
_ = J.Set(self, N.poolC, ref S[225], J.M(J.M(f1_37, N.clone, ref S[222]), N.add, ref S[223], J.M(v3_18, N.set, ref S[224], (-3.6d), 0d, (-3.4d))));
_ = chan_34(s1_38, "south", J.A(J.M(J.M(f1_37, N.clone, ref S[226]), N.add, ref S[227], J.M(v3_18, N.set, ref S[228], 1d, 0d, 1.7d)), J.M(J.M(f1_37, N.clone, ref S[229]), N.add, ref S[230], J.M(v3_18, N.set, ref S[231], 1d, 0d, 7.4d))), J.O(L7, F1_11));
_ = chan_34(s1_38, "east", J.A(J.M(J.M(f1_37, N.clone, ref S[232]), N.add, ref S[233], J.M(v3_18, N.set, ref S[234], 2.2d, 0d, 0.5d)), J.M(J.M(f1_37, N.clone, ref S[235]), N.add, ref S[236], J.M(v3_18, N.set, ref S[237], 7.4d, 0d, 0.5d))), J.O(L7, F1_11));
Val toPool_39 = chan_34(s1_38, "pool", J.A(J.M(J.M(f1_37, N.clone, ref S[238]), N.add, ref S[239], J.M(v3_18, N.set, ref S[240], (-0.2d), 0d, (-0.2d))), J.M(J.M(J.Get(self, N.poolC, ref S[241]), N.clone, ref S[242]), N.add, ref S[243], J.M(v3_18, N.set, ref S[244], 1.6d, 0d, 1.4d))), J.O(L11, true));
{ Val p_109 = J.M(J.M(J.At(J.Get(toPool_39, N.pts, ref S[245]), 0d), N.clone, ref S[246]), N.lerp, ref S[247], J.At(J.Get(toPool_39, N.pts, ref S[248]), 1d), 0.55d);
double yaw_110 = Lib.Atan2((J.Xn(J.At(J.Get(toPool_39, N.pts, ref S[249]), 1d), ref S[250]) - J.Xn(J.At(J.Get(toPool_39, N.pts, ref S[251]), 0d), ref S[252])), (J.Zn(J.At(J.Get(toPool_39, N.pts, ref S[253]), 1d), ref S[254]) - J.Zn(J.At(J.Get(toPool_39, N.pts, ref S[255]), 0d), ref S[256])));
Val g_111 = J.M(self, N.lv, ref S[257], (Val)new Three.Group());
_ = J.M(J.Get(g_111, N.position, ref S[258]), N.copy, ref S[259], p_109);
_ = J.Set(J.Get(g_111, N.rotation, ref S[261]), N.y, ref S[262], yaw_110);
_ = J.Set(self, N.gateAt, ref S[263], p_109);
{ Arr t19 = (kept300 ??= J.It(J.A((-1d), 1d))); for (int it19 = 0; it19 < t19.n; it19++) { Val sd_114 = t19.a[it19];
{ Val post_115 = (Val)new Three.Mesh((Val)new Three.BoxGeometry(0.35d, 2.2d, 0.35d), woodM_28);
_ = J.M(J.Get(post_115, N.position, ref S[264]), N.set, ref S[265], (J.N(sd_114) * 1.1d), 1.1d, 0d);
_ = J.M(g_111, N.add, ref S[266], post_115);
} } }
Val hinge_112 = (Val)new Three.Group();
_ = J.M(J.Get(hinge_112, N.position, ref S[267]), N.set, ref S[268], (-1d), 0d, 0d);
_ = J.M(g_111, N.add, ref S[269], hinge_112);
Val leaf_113 = (Val)new Three.Mesh((Val)new Three.BoxGeometry(2d, 1.5d, 0.22d), woodM_28);
_ = J.M(J.Get(leaf_113, N.position, ref S[270]), N.set, ref S[271], 1d, 0.8d, 0d);
_ = J.M(hinge_112, N.add, ref S[272], leaf_113);
_ = J.Set(self, N.gateLeaf, ref S[273], hinge_112);
_ = J.Set(self, N.gateA, ref S[274], 0d);
}
{ Val g_116 = J.M(self, N.lv, ref S[275], (Val)new Three.Group());
_ = J.M(J.Get(g_116, N.position, ref S[276]), N.copy, ref S[277], J.Get(self, N.poolC, ref S[278]));
Val r_117 = (Val)new Three.Mesh((Val)new Three.TorusGeometry(2d, 0.35d, 6d, 16d), stoneM_29);
_ = J.Set(J.Get(r_117, N.rotation, ref S[280]), N.x, ref S[281], (Math.PI / 2d));
_ = J.Set(J.Get(r_117, N.position, ref S[283]), N.y, ref S[284], 0.35d);
_ = J.M(g_116, N.add, ref S[285], r_117);
_ = J.Set(self, N.poolW, ref S[287], (Val)new Three.Mesh((Val)new Three.CircleGeometry(1.9d, 16d), J.Get(self, N.waterM, ref S[286])));
_ = J.Set(J.Get(J.Get(self, N.poolW, ref S[290]), N.rotation, ref S[291]), N.x, ref S[292], ((-Math.PI) / 2d));
_ = J.M(g_116, N.add, ref S[293], J.Get(self, N.poolW, ref S[294]));
_ = J.Set(self, N.poolLevel, ref S[295], 0d);
_ = J.Set(self, N.steamT, ref S[296], 0d);
}
Val f2_40 = J.Get(self, N.f2, ref S[297]);
Val s2_41 = spring_33("s2", J.M(J.M(f2_40, N.clone, ref S[298]), N.add, ref S[299], J.M(v3_18, N.set, ref S[300], 0d, 0d, (-1.5d))));
_ = chan_34(s2_41, "north", J.A(J.M(J.M(f2_40, N.clone, ref S[301]), N.add, ref S[302], J.M(v3_18, N.set, ref S[303], 0d, 0d, (-2.9d))), J.M(J.M(f2_40, N.clone, ref S[304]), N.add, ref S[305], J.M(v3_18, N.set, ref S[306], 0d, 0d, (-6.4d)))), J.O(L7, F2_12));
_ = chan_34(s2_41, "eastF2", J.A(J.M(J.M(f2_40, N.clone, ref S[307]), N.add, ref S[308], J.M(v3_18, N.set, ref S[309], 1.4d, 0d, (-1.5d))), J.M(J.M(f2_40, N.clone, ref S[310]), N.add, ref S[311], J.M(v3_18, N.set, ref S[312], 6.4d, 0d, (-1.5d)))), J.O(L7, F2_12));
_ = J.Set(self, N.wheelAt, ref S[316], J.M(J.M(f2_40, N.clone, ref S[313]), N.add, ref S[314], J.M(v3_18, N.set, ref S[315], (-3.4d), 0d, 2.6d)));
_ = chan_34(s2_41, "wheel", J.A(J.M(J.M(f2_40, N.clone, ref S[317]), N.add, ref S[318], J.M(v3_18, N.set, ref S[319], (-1.1d), 0d, (-0.6d))), J.M(J.M(J.Get(self, N.wheelAt, ref S[320]), N.clone, ref S[321]), N.add, ref S[322], J.M(v3_18, N.set, ref S[323], 1.2d, 0d, (-0.6d)))), default(Val));
{ Val g_118 = J.M(self, N.lv, ref S[324], (Val)new Three.Group());
_ = J.M(J.Get(g_118, N.position, ref S[325]), N.copy, ref S[326], J.Get(self, N.wheelAt, ref S[327]));
_ = J.Set(self, N.wheel, ref S[328], (Val)new Three.Group());
_ = J.M(J.Get(J.Get(self, N.wheel, ref S[329]), N.position, ref S[330]), N.set, ref S[331], 0d, 1.9d, 0d);
_ = J.M(g_118, N.add, ref S[332], J.Get(self, N.wheel, ref S[333]));
_ = J.M(J.Get(self, N.wheel, ref S[334]), N.add, ref S[335], (Val)new Three.Mesh((Val)new Three.TorusGeometry(1.7d, 0.14d, 5d, 16d), woodM_28));
{ double k_119 = 0d;
for (; (k_119 < 8d); k_119++) { { double a_120 = (((k_119 / 8d) * Math.PI) * 2d);
Val pad_121 = (Val)new Three.Mesh((Val)new Three.BoxGeometry(0.7d, 0.1d, 1d), woodM_28);
_ = J.M(J.Get(pad_121, N.position, ref S[336]), N.set, ref S[337], (Lib.Cos(a_120) * 1.75d), (Lib.Sin(a_120) * 1.75d), 0d);
_ = J.Set(J.Get(pad_121, N.rotation, ref S[339]), N.z, ref S[340], a_120);
_ = J.M(J.Get(self, N.wheel, ref S[341]), N.add, ref S[342], pad_121);
} } }
{ Arr t24 = (kept301 ??= J.It(J.A((-1d), 1d))); for (int it24 = 0; it24 < t24.n; it24++) { Val sd_122 = t24.a[it24];
{ Val post_123 = (Val)new Three.Mesh((Val)new Three.BoxGeometry(0.3d, 2.2d, 0.3d), darkM_30);
_ = J.M(J.Get(post_123, N.position, ref S[343]), N.set, ref S[344], 0d, 1.1d, (J.N(sd_122) * 0.7d));
_ = J.M(g_118, N.add, ref S[345], post_123);
} } }
_ = J.M(M_world.colliders_154, N.push, ref S[346], J.O(L4, J.X(J.Get(self, N.wheelAt, ref S[347]), ref S[348]), J.Z(J.Get(self, N.wheelAt, ref S[349]), ref S[350]), 1.4d, (J.Yn(J.Get(self, N.wheelAt, ref S[351]), ref S[352]) + 3.6d), (J.Yn(J.Get(self, N.wheelAt, ref S[353]), ref S[354]) - 1d)));
_ = J.Set(self, N.wheelA, ref S[355], 0d);
}
{ Val lp_124 = J.Set(self, N.liftAt, ref S[359], J.M(J.M(f2_40, N.clone, ref S[356]), N.add, ref S[357], J.M(v3_18, N.set, ref S[358], (-5.6d), 0d, (-2.4d))));
_ = J.Set(self, N.liftK, ref S[360], 0d);
Val g_125 = J.Set(self, N.liftG, ref S[362], J.M(self, N.lv, ref S[361], (Val)new Three.Group()));
_ = J.M(J.Get(g_125, N.position, ref S[363]), N.copy, ref S[364], lp_124);
_ = J.M(g_125, N.add, ref S[365], (Val)new Three.Mesh((Val)new Three.CylinderGeometry(1.7d, 1.7d, 0.35d, 10d), woodM_28));
{ double k_127 = 0d;
for (; (k_127 < 4d); k_127++) { { double a_128 = ((((k_127 / 4d) * Math.PI) * 2d) + 0.4d);
Val rail_129 = (Val)new Three.Mesh((Val)new Three.BoxGeometry(0.12d, 1d, 0.12d), darkM_30);
_ = J.M(J.Get(rail_129, N.position, ref S[366]), N.set, ref S[367], (Lib.Cos(a_128) * 1.6d), 0.5d, (Lib.Sin(a_128) * 1.6d));
_ = J.M(g_125, N.add, ref S[368], rail_129);
} } }
_ = J.Set(self, N.chain, ref S[370], J.M(self, N.lv, ref S[369], (Val)new Three.Mesh((Val)new Three.CylinderGeometry(0.06d, 0.06d, 1d, 4d), darkM_30)));
_ = J.Set(self, N.liftPf, ref S[375], J.O(L9, J.X(lp_124, ref S[371]), J.Z(lp_124, ref S[372]), 1.7d, (J.Yn(lp_124, ref S[373]) + 0.18d), (J.Yn(lp_124, ref S[374]) - 0.3d), true, 0d));
_ = J.M(J.Get(G_21, N.platforms, ref S[376]), N.push, ref S[377], J.Get(self, N.liftPf, ref S[378]));
Val arm_126 = J.M(self, N.lv, ref S[379], (Val)new Three.Mesh((Val)new Three.BoxGeometry(0.3d, 0.3d, 3.2d), darkM_30));
_ = J.M(J.M(J.Get(arm_126, N.position, ref S[380]), N.copy, ref S[381], lp_124), N.setY, ref S[382], ((y0_23 + TOP_13) + 4d));
}
_ = J.M(self, N.makeChest, ref S[383], J.M(J.M(J.Get(self, N.topC, ref S[384]), N.clone, ref S[385]), N.add, ref S[386], J.M(v3_18, N.set, ref S[387], 0d, 0d, (-1.5d))), 5917242d, 5943528d);
return default(Val);
}
public static Val Waterstair_20_get_gateOpen(Val self) { return (Val)(!!J.T(J.Get(J.Get(self, N.S, ref S[388]), N.gate, ref S[389])));
}
public static Val Waterstair_20_dammed(Val self, Val e_130) { Val ps_131 = (J.T(out Val t25, (J.NN(out Val t26, J.Get(J.Get(self, N.G, ref S[390]), N.spells, ref S[391])) ? J.Get(t26, N.pillars, ref S[392]) : default(Val))) ? t25 : J.A());
return (J.T(out Val t27, J.M(ps_131, N.find, ref S[393], J.F1((_11, p_132) => (Val)((((J.Gn(p_132, N.life, ref S[395]) > 0d) && (Lib.Hypot((J.Xn(p_132, ref S[403]) - J.Xn(J.Get(e_130, N.dam, ref S[404]), ref S[405])), (J.Zn(p_132, ref S[406]) - J.Zn(J.Get(e_130, N.dam, ref S[407]), ref S[408]))) < (J.Gn(p_132, N.r, ref S[409]) + 0.4d))) && (Math.Abs((J.N(J.Get(p_132, N.@base, ref S[413])) - J.Yn(J.Get(e_130, N.dam, ref S[414]), ref S[415]))) < 2d)))))) ? t27 : Val.Null);
}
public static Val Waterstair_20_open(Val self, Val e_133) { return (Val)((!J.T(J.M(self, N.dammed, ref S[416], e_133)) && !(J.T(J.Get(e_133, N.gated, ref S[417])) && !J.T(J.Get(self, N.gateOpen, ref S[418])))));
}
public static Val Waterstair_20_flow(Val self, Val dt_134) { { Arr t30 = J.It(J.Get(self, N.springs, ref S[419])); for (int it30 = 0; it30 < t30.n; it30++) { Val sp_135 = t30.a[it30];
{ Val op_136 = J.M(J.Get(sp_135, N.outs, ref S[420]), N.filter, ref S[421], J.F1((_14, e_137) => J.M(self, N.open, ref S[422], e_137)));
{ Arr t31 = J.It(J.Get(sp_135, N.outs, ref S[423])); for (int it31 = 0; it31 < t31.n; it31++) { Val e_138 = t31.a[it31];
{ _ = J.Set(e_138, N.want, ref S[425], (J.T(J.M(op_136, N.includes, ref S[424], e_138)) ? (1d / J.Len(op_136)) : 0d));
Val p_139 = J.M(self, N.dammed, ref S[426], e_138);
if ((J.T(p_139) && (J.Gn(p_139, N.life, ref S[428]) > 0.5d))) { _ = J.Set(p_139, N.life, ref S[430], Lib.Max(J.Gn(p_139, N.life, ref S[429]), 1.5d));
}
_ = J.Set(e_138, N.q, ref S[434], J.Add(J.Get(e_138, N.q, ref S[431]), (Val)(Lib.Max(((-EASE_17) * J.N(dt_134)), Lib.Min((EASE_17 * J.N(dt_134)), (J.N(J.Get(e_138, N.want, ref S[432])) - J.N(J.Get(e_138, N.q, ref S[433]))))))));
if ((J.N(J.Get(e_138, N.q, ref S[436])) < 0.004d)) { _ = J.Set(e_138, N.q, ref S[437], 0d);
}
double k_140 = ((J.N(J.Get(e_138, N.q, ref S[439])) < 0.01d) ? 0d : (0.35d + (0.65d * J.N(J.Get(e_138, N.q, ref S[440])))));
{ Arr t32 = J.It(J.Get(e_138, N.water, ref S[441])); for (int it32 = 0; it32 < t32.n; it32++) { Val w_141 = t32.a[it32];
{ _ = J.Set(w_141, N.visible, ref S[442], (k_140 > 0d));
_ = J.M(J.Get(w_141, N.scale, ref S[443]), N.set, ref S[444], k_140, (0.6d + (J.N(J.Get(e_138, N.q, ref S[445])) * 1.6d)), 1d);
} } }
if (J.T(J.Get(e_138, N.fallM, ref S[446]))) { _ = J.Set(J.Get(e_138, N.fallM, ref S[448]), N.visible, ref S[449], (k_140 > 0d));
}
if (J.T(J.Get(e_138, N.foam, ref S[450]))) { _ = J.Set(J.Get(e_138, N.foam, ref S[452]), N.visible, ref S[453], (k_140 > 0d));
}
} } }
} } }
return default(Val);
}
public static Val Waterstair_20_q(Val self, Val id_142) { return J.Get(J.M(J.Get(self, N.edges, ref S[454]), N.find, ref S[455], J.F1((_16, e_143) => (Val)(J.Eq(J.Get(e_143, N.id, ref S[456]), id_142)))), N.q, ref S[457]);
}
public static Val Waterstair_20_restoreMore(Val self) { _ = J.Set(self, N.gateA, ref S[460], (J.T(J.Get(J.Get(self, N.S, ref S[458]), N.gate, ref S[459])) ? 1d : 0d));
return default(Val);
}
public static Val Waterstair_20_prize(Val self) { _ = J.M(J.Get(J.Get(self, N.G, ref S[461]), N.ui, ref S[462]), N.hint, ref S[463], "The Rain Gourd: Tide is ready again twice as fast.", 6d);
return default(Val);
}
public static Val Waterstair_20_terraAt(Val self, Val t_144) { if (!J.T(J.M(self, N.here, ref S[464]))) { return (Val)(false);
}
{ Arr t35 = J.It(J.Get(self, N.edges, ref S[465])); for (int it35 = 0; it35 < t35.n; it35++) { Val e_145 = t35.a[it35];
{ if ((((!J.T(J.M(self, N.dammed, ref S[466], e_145)) && (Lib.Hypot((J.Xn(t_144, ref S[473]) - J.Xn(J.Get(e_145, N.dam, ref S[474]), ref S[475])), (J.Zn(t_144, ref S[476]) - J.Zn(J.Get(e_145, N.dam, ref S[477]), ref S[478]))) < 0.6d)) && (Math.Abs((J.Yn(t_144, ref S[482]) - J.Yn(J.Get(e_145, N.dam, ref S[483]), ref S[484]))) < 1.5d)) && (J.Yn(J.Get(e_145, N.dam, ref S[488]), ref S[489]) > (J.Gn(self, N.y0, ref S[490]) + 4d)))) { _ = J.M(J.Get(J.Get(self, N.G, ref S[491]), N.spells, ref S[492]), N.stone, ref S[493], J.X(J.Get(e_145, N.dam, ref S[494]), ref S[495]), J.Y(J.Get(e_145, N.dam, ref S[496]), ref S[497]), J.Z(J.Get(e_145, N.dam, ref S[498]), ref S[499]));
return (Val)(true);
}
} } }
return (Val)(false);
}
public static Val Waterstair_20_targets(Val self, Val consider_146, Val wantFire_147, Val wantWater_148) { if (!J.T(J.M(self, N.here, ref S[500]))) { return default(Val);
}
Val G_149 = J.Get(self, N.G, ref S[501]);
Val pl_150 = J.Get(J.Get(G_149, N.player, ref S[502]), N.pos, ref S[503]);
Val k_151 = (J.T(wantFire_147) ? (Val)("ember") : (J.T(wantWater_148) ? (Val)("tide") : J.Get(J.Get(G_149, N.spells, ref S[504]), N.kind, ref S[505])));
if (J.Eq(k_151, (Val)("terra"))) { { Arr t36 = J.It(J.Get(self, N.edges, ref S[506])); for (int it36 = 0; it36 < t36.n; it36++) { Val e_152 = t36.a[it36];
{ if (J.T(J.M(self, N.dammed, ref S[507], e_152))) { continue;
}
double d_153 = Lib.Hypot((J.Xn(J.Get(e_152, N.dam, ref S[508]), ref S[509]) - J.Xn(pl_150, ref S[510])), (J.Zn(J.Get(e_152, N.dam, ref S[511]), ref S[512]) - J.Zn(pl_150, ref S[513])));
if ((((d_153 > 1.2d) && (d_153 < 8d)) && (Math.Abs((J.Yn(J.Get(e_152, N.dam, ref S[517]), ref S[518]) - J.Yn(pl_150, ref S[519]))) < 2.5d))) { _ = J.C(consider_146, J.M(J.Get(e_152, N.dam, ref S[520]), N.clone, ref S[521]), 0.3d);
}
} } }
}
if (((((J.Eq(k_151, (Val)("ember")) || J.Eq(k_151, (Val)("fire"))) && (J.Gn(self, N.poolLevel, ref S[523]) > 0.6d)) && (J.Gn(self, N.steamT, ref S[525]) <= 0d)) && (Math.Abs((J.Yn(J.Get(self, N.poolC, ref S[529]), ref S[530]) - J.Yn(pl_150, ref S[531]))) < 3d))) { Val c_154 = J.Get(self, N.poolC, ref S[532]);
double d_155 = Lib.Hypot((J.Xn(pl_150, ref S[533]) - J.Xn(c_154, ref S[534])), (J.Zn(pl_150, ref S[535]) - J.Zn(c_154, ref S[536])));
_ = J.C(consider_146, ((d_155 < 2.2d) ? J.M(J.M(c_154, N.clone, ref S[537]), N.add, ref S[538], J.M(v4_19, N.set, ref S[539], (Lib.Sin(J.Gn(J.Get(G_149, N.player, ref S[540]), N.yaw, ref S[541])) * 1.6d), 0.4d, (Lib.Cos(J.Gn(J.Get(G_149, N.player, ref S[542]), N.yaw, ref S[543])) * 1.6d))) : J.M(J.M(c_154, N.clone, ref S[544]), N.setY, ref S[545], (J.Yn(c_154, ref S[546]) + 0.4d))), 0.2d);
}
return default(Val);
}
public static Val Waterstair_20_fireAt(Val self, Val pos_156, Val r_157) { if (!J.T(J.M(self, N.here, ref S[547]))) { return (Val)(false);
}
Val c_158 = J.Get(self, N.poolC, ref S[548]);
if (((((J.Gn(self, N.poolLevel, ref S[550]) > 0.6d) && (J.Gn(self, N.steamT, ref S[552]) <= 0d)) && (Lib.Hypot((J.Xn(pos_156, ref S[557]) - J.Xn(c_158, ref S[558])), (J.Zn(pos_156, ref S[559]) - J.Zn(c_158, ref S[560]))) < J.N(J.Add((Val)(2.2d), r_157)))) && (Math.Abs((J.Yn(pos_156, ref S[563]) - J.Yn(c_158, ref S[564]))) < 2.5d))) { _ = J.Set(self, N.steamT, ref S[565], STEAM_T_15);
_ = J.Set(self, N.poolLevel, ref S[566], 0.4d);
_ = M_audio.sfx_20((Val)("burn"), default(Val));
_ = M_audio.sfx_20((Val)("splash"), 0.5d);
_ = M_fx.burst_22(J.M(J.M(c_158, N.clone, ref S[567]), N.setY, ref S[568], (J.Yn(c_158, ref S[569]) + 1d)), J.O(L12, 60d, 15791352d, 6d, 1.4d, 0.9d, 6d));
_ = J.M(J.Get(self, N.G, ref S[570]), N.hintOnce, ref S[571], "wstair-steam", "Steam! Ride it up.", 5d);
return (Val)(true);
}
return (Val)(false);
}
public static Val Waterstair_20_gust(Val self, Val pl_159, Val f_160) { if (!J.T(J.M(self, N.here, ref S[572]))) { return default(Val);
}
Val g_161 = J.Get(self, N.gateAt, ref S[573]);
double dx_162 = (J.Xn(g_161, ref S[574]) - J.Xn(J.Get(pl_159, N.pos, ref S[575]), ref S[576]));
double dz_163 = (J.Zn(g_161, ref S[577]) - J.Zn(J.Get(pl_159, N.pos, ref S[578]), ref S[579]));
double d_164 = Lib.Hypot(dx_162, dz_163);
if ((((d_164 < 8d) && (Math.Abs((J.Yn(g_161, ref S[583]) - J.Yn(J.Get(pl_159, N.pos, ref S[584]), ref S[585]))) < 4d)) && ((((dx_162 * J.Xn(f_160, ref S[588])) + (dz_163 * J.Zn(f_160, ref S[589]))) / (J.T(out double t38, d_164) ? t38 : 1d)) > 0.5d))) { _ = J.Set(J.Get(self, N.S, ref S[593]), N.gate, ref S[594], (J.T(J.Get(J.Get(self, N.S, ref S[591]), N.gate, ref S[592])) ? 0d : 1d));
_ = M_audio.sfx_20((Val)("clang"), default(Val));
_ = J.M(J.Get(J.Get(self, N.G, ref S[595]), N.ui, ref S[596]), N.hint, ref S[597], (J.T(J.Get(J.Get(self, N.S, ref S[598]), N.gate, ref S[599])) ? "The sluice gate swings open" : "The sluice gate swings shut"), 2.5d);
_ = J.M(J.Get(self, N.G, ref S[600]), N.save, ref S[601]);
}
return default(Val);
}
public static Val Waterstair_20_tick(Val self, Val dt_165) { Val G_166 = J.Get(self, N.G, ref S[602]);
Val S_167 = J.Get(self, N.S, ref S[603]);
Val pl_168 = J.Get(G_166, N.player, ref S[604]);
Val p_169 = J.Get(pl_168, N.pos, ref S[605]);
_ = J.M(self, N.flow, ref S[606], dt_165);
_ = J.Set(self, N.gateA, ref S[610], (J.Gn(self, N.gateA, ref S[607]) + (((J.T(J.Get(S_167, N.gate, ref S[608])) ? 1d : 0d) - J.Gn(self, N.gateA, ref S[609])) * Lib.Min(1d, (J.N(dt_165) * 4d)))));
_ = J.Set(J.Get(J.Get(self, N.gateLeaf, ref S[614]), N.rotation, ref S[615]), N.y, ref S[616], ((-J.Gn(self, N.gateA, ref S[613])) * 1.5d));
{ bool aboard_170 = J.Eq(J.Get(pl_168, N.standingOn, ref S[617]), J.Get(self, N.floatPf, ref S[618]));
double want_171 = (aboard_170 ? (LOCK_H_14 * Lib.Min(1d, (J.N(J.M(self, N.q, ref S[619], "lock")) / 0.98d))) : 0d);
double was_172 = J.Gn(self, N.lockLevel, ref S[620]);
_ = J.Set(self, N.lockLevel, ref S[623], (J.Gn(self, N.lockLevel, ref S[621]) + Lib.Max(((-(aboard_170 ? 0.6d : 2.5d)) * J.N(dt_165)), Lib.Min((2.4d * J.N(dt_165)), (want_171 - J.Gn(self, N.lockLevel, ref S[622]))))));
double y_173 = ((J.Yn(J.Get(self, N.lockC, ref S[624]), ref S[625]) + 0.3d) + J.Gn(self, N.lockLevel, ref S[626]));
_ = J.Set(J.Get(self, N.floatPf, ref S[629]), N.vy, ref S[630], ((J.Gn(self, N.lockLevel, ref S[628]) - was_172) / Lib.Max(J.N(dt_165), 0.0001d)));
_ = J.Set(J.Get(self, N.floatPf, ref S[632]), N.top, ref S[633], y_173);
_ = J.Set(J.Get(self, N.floatPf, ref S[635]), N.bottom, ref S[636], (y_173 - 0.45d));
_ = J.Set(J.Get(J.Get(self, N.@float, ref S[641]), N.position, ref S[642]), N.y, ref S[643], ((y_173 - J.Yn(J.Get(self, N.lockC, ref S[639]), ref S[640])) - 0.25d));
_ = J.Set(J.Get(J.Get(self, N.lockWater, ref S[647]), N.scale, ref S[648]), N.y, ref S[649], Lib.Max(0.01d, (J.Gn(self, N.lockLevel, ref S[646]) + 0.2d)));
_ = J.Set(J.Get(J.Get(self, N.lockWater, ref S[653]), N.position, ref S[654]), N.y, ref S[655], ((J.Gn(self, N.lockLevel, ref S[652]) + 0.2d) / 2d));
if (aboard_170) { _ = J.M(G_166, N.hintOnce, ref S[656], "wstair-lock", "The lock fills only as high as its share of the spring. Send it all the water.", 8d);
}
}
{ Val q_174 = J.M(self, N.q, ref S[657], "pool");
if ((J.N(q_174) >= 0.45d)) { _ = J.Set(self, N.poolLevel, ref S[659], Lib.Min(1d, (J.Gn(self, N.poolLevel, ref S[658]) + ((J.N(dt_165) * 0.4d) * J.N(q_174)))));
}
_ = J.Set(J.Get(J.Get(self, N.poolW, ref S[663]), N.position, ref S[664]), N.y, ref S[665], (0.05d + (J.Gn(self, N.poolLevel, ref S[662]) * 0.45d)));
_ = J.Set(J.Get(self, N.poolW, ref S[669]), N.visible, ref S[670], (J.Gn(self, N.poolLevel, ref S[668]) > 0.02d));
if ((J.Gn(self, N.steamT, ref S[672]) > 0d)) { _ = J.Set(self, N.steamT, ref S[674], (J.Gn(self, N.steamT, ref S[673]) - J.N(dt_165)));
Val c_175 = J.Get(self, N.poolC, ref S[675]);
if ((Lib.Random() < (J.N(dt_165) * 30d))) { _ = M_fx.spawn_19(J.M(v3_18, N.set, ref S[676], (J.Xn(c_175, ref S[677]) + ((Lib.Random() - 0.5d) * 3d)), (J.Yn(c_175, ref S[678]) + 0.6d), (J.Zn(c_175, ref S[679]) + ((Lib.Random() - 0.5d) * 3d))), J.O(L13, 0d, (8d + (Lib.Random() * 6d)), 0d), J.O(L14, 15791352d, 2d, 1d));
}
if (((((Lib.Hypot((J.Xn(p_169, ref S[684]) - J.Xn(c_175, ref S[685])), (J.Zn(p_169, ref S[686]) - J.Zn(c_175, ref S[687]))) < 3.6d) && (J.Yn(p_169, ref S[690]) > (J.Yn(c_175, ref S[691]) - 0.5d))) && (J.Yn(p_169, ref S[694]) < ((J.Gn(self, N.y0, ref S[695]) + F2_12) + 4d))) && !J.T((J.NN(out Val t49, J.Get(G_166, N.ray, ref S[696])) ? J.Get(t49, N.riding, ref S[697]) : default(Val))))) { _ = J.Set(pl_168, N.lift, ref S[699], Lib.Max(J.N(J.Get(pl_168, N.lift, ref S[698])), 15d));
_ = J.Set(J.Tmp(out Val t50, J.Get(pl_168, N.vel, ref S[700])), N.x, ref S[704], (J.Xn(t50, ref S[701]) + (((J.Xn(c_175, ref S[702]) - J.Xn(p_169, ref S[703])) * J.N(dt_165)) * 2d)));
_ = J.Set(J.Tmp(out Val t51, J.Get(pl_168, N.vel, ref S[705])), N.z, ref S[709], (J.Zn(t51, ref S[706]) + (((J.Zn(c_175, ref S[707]) - J.Zn(p_169, ref S[708])) * J.N(dt_165)) * 2d)));
if (J.T(J.Get(pl_168, N.grounded, ref S[710]))) { _ = J.Set(J.Get(pl_168, N.vel, ref S[712]), N.y, ref S[713], 9d);
_ = J.Set(pl_168, N.grounded, ref S[714], false);
_ = J.Set(pl_168, N.standingOn, ref S[715], Val.Null);
}
}
}
}
{ Val q_176 = J.M(self, N.q, ref S[716], "wheel");
double was_177 = J.Gn(self, N.liftK, ref S[717]);
_ = J.Set(self, N.wheelA, ref S[719], (J.Gn(self, N.wheelA, ref S[718]) + ((J.N(dt_165) * J.N(q_176)) * 2.4d)));
_ = J.Set(J.Get(J.Get(self, N.wheel, ref S[723]), N.rotation, ref S[724]), N.z, ref S[725], J.Get(self, N.wheelA, ref S[722]));
bool aboard_178 = J.Eq(J.Get(pl_168, N.standingOn, ref S[726]), J.Get(self, N.liftPf, ref S[727]));
if ((aboard_178 && (J.N(q_176) >= LIFT_Q_16))) { _ = J.Set(self, N.liftK, ref S[729], Lib.Min(1d, (J.Gn(self, N.liftK, ref S[728]) + (J.N(dt_165) * 0.11d))));
} else if ((!aboard_178 || (J.N(q_176) < LIFT_Q_16))) { _ = J.Set(self, N.liftK, ref S[731], Lib.Max(0d, (J.Gn(self, N.liftK, ref S[730]) - (J.N(dt_165) * (aboard_178 ? 0.05d : 0.12d)))));
}

double y_179 = (J.Yn(J.Get(self, N.liftAt, ref S[732]), ref S[733]) + (J.Gn(self, N.liftK, ref S[734]) * (TOP_13 - F2_12)));
_ = J.Set(J.Get(self, N.liftPf, ref S[737]), N.vy, ref S[738], (((J.Gn(self, N.liftK, ref S[736]) - was_177) * (TOP_13 - F2_12)) / Lib.Max(J.N(dt_165), 0.0001d)));
_ = J.Set(J.Get(self, N.liftPf, ref S[740]), N.top, ref S[741], (y_179 + 0.18d));
_ = J.Set(J.Get(self, N.liftPf, ref S[743]), N.bottom, ref S[744], (y_179 - 0.3d));
_ = J.Set(J.Get(J.Get(self, N.liftG, ref S[747]), N.position, ref S[748]), N.y, ref S[749], y_179);
double ty_180 = ((J.Gn(self, N.y0, ref S[750]) + TOP_13) + 4d);
_ = J.M(J.Get(J.Get(self, N.chain, ref S[751]), N.position, ref S[752]), N.set, ref S[753], J.X(J.Get(self, N.liftAt, ref S[754]), ref S[755]), ((y_179 + ty_180) / 2d), J.Z(J.Get(self, N.liftAt, ref S[756]), ref S[757]));
_ = J.Set(J.Get(J.Get(self, N.chain, ref S[760]), N.scale, ref S[761]), N.y, ref S[762], Lib.Max(0.1d, (ty_180 - y_179)));
if (((J.N(q_176) < LIFT_Q_16) && J.Eq(J.Get(pl_168, N.standingOn, ref S[763]), J.Get(self, N.liftPf, ref S[764])))) { _ = J.M(G_166, N.hintOnce, ref S[765], "wstair-lift", "The wheel turns, but too weakly to wind the lift. Send it more of the spring.", 6d);
}
}
{ Arr t59 = J.It(J.Get(self, N.edges, ref S[766])); for (int it59 = 0; it59 < t59.n; it59++) { Val e_181 = t59.a[it59];
{ if (((J.T(J.Get(e_181, N.fallM, ref S[767])) && (J.N(J.Get(e_181, N.q, ref S[769])) > 0.05d)) && (Lib.Random() < (J.N(dt_165) * 4d)))) { Val end_182 = J.At(J.Get(e_181, N.pts, ref S[770]), (J.Len(J.Get(e_181, N.pts, ref S[771])) - 1d));
_ = M_fx.spawn_19(J.M(J.M(v3_18, N.copy, ref S[772], end_182), N.setY, ref S[773], (J.Yn(end_182, ref S[774]) - 1d)), J.O(L13, ((Lib.Random() - 0.5d) * 2d), (-2d), ((Lib.Random() - 0.5d) * 2d)), J.O(L14, 15267071d, 0.6d, 0.35d));
}
} } }
return default(Val);
}
}
}
