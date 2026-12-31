// Written by unity/tools/translate from src/playhouse.js. Do not edit: change the browser game and run the tool again.
#pragma warning disable
using System;
using Unity.IL2CPP.CompilerServices;

namespace Wisp.Js {
[Il2CppSetOption(Option.NullChecks, false), Il2CppSetOption(Option.ArrayBoundsChecks, false)]
public static class M_playhouse {
static readonly Site[] S = new Site[325];
static readonly Lit L0 = new Lit(N.key, N.isle, N.home, N.level, N.world, N.@short, N.title, N.where, N.tagline, N.mission, N.hint, N.stone, N.prize);
static readonly Lit L1 = new Lit(N.name, N.desc, N.color);
static readonly Lit L2 = new Lit(N.color, N.flatShading);
static readonly Lit L3 = new Lit(N.x, N.z, N.r, N.top);
static readonly Lit L4 = new Lit(N.color);
static readonly Lit L5 = new Lit(N.x, N.z, N.r, N.top, N.bottom, N.solid);
static readonly Lit L6 = new Lit(N.x, N.z, N.r, N.y);
static readonly Lit L7 = new Lit(N.pen, N.zone, N.yaw);
static readonly Lit L8 = new Lit(N.color, N.side);
static readonly Lit L9 = new Lit(N.pen, N.yaw);
static readonly Lit L10 = new Lit(N.x, N.z, N.r, N.top, N.bottom, N.solid, N.vy);
static readonly Lit L11 = new Lit(N.x0, N.x1, N.z0, N.z1);
public static double F1_6;
public static double F2_7;
public static double TOP_8;
public static double R1_9;
public static double R2_10;
public static double RT_11;
public static double DRUM_12;
public static double LIFT1_V_13;
public static double LIFT2_V_14;
public static double BACK_T_15;
public static readonly Cls Playhouse_17 = new Cls("Playhouse");
static Arr kept224;
static Arr kept225;
internal static bool begun;
// As before the first start: nothing of the last one is held on to.
public static void Again() { begun = false; F1_6 = default(double); F2_7 = default(double); TOP_8 = default(double); R1_9 = default(double); R2_10 = default(double); RT_11 = default(double); DRUM_12 = default(double); LIFT1_V_13 = default(double); LIFT2_V_14 = default(double); BACK_T_15 = default(double); }
public static void Init() { if (begun) return; begun = true;
M_dungeon.Init();
M_shaders.Init();
M_world.Init();
M_audio.Init();
Main();
}
static Val Main() { Val self = default(Val);
F1_6 = 10d;
F2_7 = 19d;
TOP_8 = 27d;
R1_9 = 8d;
R2_10 = 9.5d;
RT_11 = 6.5d;
DRUM_12 = 4d;
LIFT1_V_13 = 3.2d;
LIFT2_V_14 = 6d;
BACK_T_15 = 3d;
Playhouse_17.Setup((Val)M_dungeon.Dungeon_16);
Playhouse_17.ctor = (Fn)J.F1(Playhouse_17_ctor).o;
Playhouse_17.Method(N.solidHit, J.F1(Playhouse_17_solidHit));
Playhouse_17.Method(N.tick, J.F1(Playhouse_17_tick));
Playhouse_17.Method(N.prize, J.F0(Playhouse_17_prize));
return default(Val);
}
public static Val Playhouse_17_ctor(Val self, Val G_22) { Val Mu_23 = default(Val);
Val C_24 = default(Val);
double y0_25 = default(double);
Val lv_26 = default(Val);
Val woodM_28 = default(Val);
Val redM_30 = default(Val);
_ = M_dungeon.Dungeon_16_ctor(self, G_22, J.O(L0, "play", "mplay", "mum", "mum", "mum", "Playhouse", "The Playhouse", "east of Mummerfold", "The troupe's old theatre", "Reach the gallery atop the Playhouse", "The Playhouse keeps the green's rules: ember wakes a mummer, Tide puts it to sleep, a gust turns it, and only a mummer presses a plate.", 10128504d, J.O(L1, "The Dancer's Slippers", "Jump again just as you land, and you leap higher", 15253600d)));
Mu_23 = J.Set(self, N.Mu, ref S[1], J.Get(G_22, N.mum, ref S[0]));
C_24 = J.Get(self, N.C, ref S[2]);
y0_25 = J.Gn(self, N.y0, ref S[3]);
lv_26 = J.Get(self, N.lv, ref S[4]);
Val L_27(double c_45) => M_shaders.patchLit_16((Val)new Three.MeshLambertMaterial(J.O(L2, c_45, true)));
woodM_28 = L_27(8018490d);
Val darkM_29 = L_27(4864554d);
redM_30 = L_27(11026496d);
Val goldM_31 = L_27(15253600d);
Val clothM_32 = L_27(8010314d);
Val creamM_33 = L_27(15260864d);
Val w_34 = J.Set(self, N.w, ref S[7], J.F3((_3, dx_46, dz_47, p3_2) => { Val y_48 = J.Def(p3_2) ? p3_2 : (Val)(y0_25);
return (Val)new Three.Vector3(J.Add(J.X(C_24, ref S[5]), dx_46), y_48, J.Add(J.Z(C_24, ref S[6]), dz_47)); }));
Val R_35(double x0_49, double x1_50, double z0_51, double z1_52) => rect_16((J.Xn(C_24, ref S[8]) + x0_49), (J.Xn(C_24, ref S[9]) + x1_50), (J.Zn(C_24, ref S[10]) + z0_51), (J.Zn(C_24, ref S[11]) + z1_52));
_ = J.Set(self, N.decks, ref S[12], J.A());
Val deck_36(Val p_53, double y_54, double r_55) { Val f_56 = J.M(self, N.floor, ref S[13], p_53, y_54, r_55, 15253600d);
Val d_57 = J.O(L3, J.X(p_53, ref S[14]), J.Z(p_53, ref S[15]), r_55, y_54);
_ = J.M(J.Get(self, N.decks, ref S[16]), N.push, ref S[17], d_57);
_ = J.M(J.Get(Mu_23, N.decks, ref S[18]), N.push, ref S[19], d_57);
return f_56;
}
Val box_37(double sx_58, double sy_59, double sz_60, Val m_61, Val p_62, double ry_63) { Val b_64 = J.C(lv_26, (Val)new Three.Mesh((Val)new Three.BoxGeometry(sx_58, sy_59, sz_60), m_61));
_ = J.M(J.Get(b_64, N.position, ref S[20]), N.copy, ref S[21], p_62);
_ = J.Set(J.Get(b_64, N.rotation, ref S[23]), N.y, ref S[24], ry_63);
_ = J.Set(b_64, N.castShadow, ref S[26], J.Set(b_64, N.receiveShadow, ref S[25], true));
return b_64;
}
Val post_38(Val p_65, double h_66, double r_67, Val p7_3) { Val m_68 = J.Def(p7_3) ? p7_3 : woodM_28;
Val c_69 = J.C(lv_26, (Val)new Three.Mesh((Val)new Three.CylinderGeometry(r_67, r_67, h_66, 6d), m_68));
_ = J.M(J.Get(c_69, N.position, ref S[27]), N.set, ref S[28], J.X(p_65, ref S[29]), (J.Yn(p_65, ref S[30]) + (h_66 / 2d)), J.Z(p_65, ref S[31]));
_ = J.Set(c_69, N.castShadow, ref S[32], true);
return c_69;
}
Val sides_39(Val Q_70) => J.A(J.A(J.A(J.Get(Q_70, N.x0, ref S[33]), J.Get(Q_70, N.z0, ref S[34])), J.A(J.Get(Q_70, N.x1, ref S[35]), J.Get(Q_70, N.z0, ref S[36]))), J.A(J.A(J.Get(Q_70, N.x1, ref S[37]), J.Get(Q_70, N.z0, ref S[38])), J.A(J.Get(Q_70, N.x1, ref S[39]), J.Get(Q_70, N.z1, ref S[40]))), J.A(J.A(J.Get(Q_70, N.x1, ref S[41]), J.Get(Q_70, N.z1, ref S[42])), J.A(J.Get(Q_70, N.x0, ref S[43]), J.Get(Q_70, N.z1, ref S[44]))), J.A(J.A(J.Get(Q_70, N.x0, ref S[45]), J.Get(Q_70, N.z1, ref S[46])), J.A(J.Get(Q_70, N.x0, ref S[47]), J.Get(Q_70, N.z0, ref S[48]))));
Val rails_40(Val Q_71, double y_72, Val p9_2) { Val m_73 = J.Def(p9_2) ? p9_2 : redM_30;
{ Arr t2 = J.It(sides_39(Q_71)); for (int it2 = 0; it2 < t2.n; it2++) { Val a_74 = J.At(t2.a[it2], 0d);
Val b_75 = J.At(t2.a[it2], 1d);
{ double len_76 = Lib.Hypot((J.N(J.At(b_75, 0d)) - J.N(J.At(a_74, 0d))), (J.N(J.At(b_75, 1d)) - J.N(J.At(a_74, 1d))));
_ = box_37((len_76 + 0.2d), 0.16d, 0.16d, m_73, (Val)new Three.Vector3((J.N(J.Add(J.At(a_74, 0d), J.At(b_75, 0d))) / 2d), (y_72 + 0.55d), (J.N(J.Add(J.At(a_74, 1d), J.At(b_75, 1d))) / 2d)), Lib.Atan2((-(J.N(J.At(b_75, 1d)) - J.N(J.At(a_74, 1d)))), (J.N(J.At(b_75, 0d)) - J.N(J.At(a_74, 0d)))));
} } }
{ Arr t3 = J.It(J.A(J.Get(Q_71, N.x0, ref S[49]), J.Get(Q_71, N.x1, ref S[50]))); for (int it3 = 0; it3 < t3.n; it3++) { Val x_77 = t3.a[it3];
{ { Arr t4 = J.It(J.A(J.Get(Q_71, N.z0, ref S[51]), J.Get(Q_71, N.z1, ref S[52]))); for (int it4 = 0; it4 < t4.n; it4++) { Val z_78 = t4.a[it4];
{ _ = post_38((Val)new Three.Vector3(x_77, y_72, z_78), 0.75d, 0.12d, m_73);
} } }
} } }
return default(Val);
}
Val disc_41(Val p_79, double r_80, double y_81, Val p10_3) { Val m_82 = J.Def(p10_3) ? p10_3 : woodM_28;
Val g_83 = J.C(lv_26, (Val)new Three.Group());
_ = J.M(J.M(J.Get(g_83, N.position, ref S[53]), N.copy, ref S[54], p_79), N.setY, ref S[55], y_81);
Val d_84 = (Val)new Three.Mesh((Val)new Three.CylinderGeometry(r_80, (r_80 * 0.94d), 0.36d, 24d), m_82);
_ = J.Set(J.Get(d_84, N.position, ref S[57]), N.y, ref S[58], (-0.18d));
_ = J.Set(d_84, N.castShadow, ref S[60], J.Set(d_84, N.receiveShadow, ref S[59], true));
_ = J.M(g_83, N.add, ref S[61], d_84);
Val rg_85 = (Val)new Three.Mesh((Val)new Three.TorusGeometry((r_80 - 0.08d), 0.09d, 4d, 28d), (Val)new Three.MeshBasicMaterial(J.O(L4, 15253600d)));
_ = J.Set(J.Get(rg_85, N.rotation, ref S[63]), N.x, ref S[64], (Math.PI / 2d));
_ = J.Set(J.Get(rg_85, N.position, ref S[66]), N.y, ref S[67], 0.04d);
_ = J.M(g_83, N.add, ref S[68], rg_85);
return g_83;
}
{ Val g_86 = J.C(lv_26, (Val)new Three.Mesh((Val)new Three.CylinderGeometry(DRUM_12, (DRUM_12 + 0.3d), TOP_8, 20d), darkM_29));
_ = J.M(J.Get(g_86, N.position, ref S[69]), N.copy, ref S[70], J.C(w_34, 0d, 0d, ((y0_25 + (TOP_8 / 2d)) - 0.4d)));
_ = J.Set(g_86, N.castShadow, ref S[71], true);
{ double y_87 = 3d;
for (; (y_87 < TOP_8); _ = (y_87 += 5d)) { { Val b_88 = J.C(lv_26, (Val)new Three.Mesh((Val)new Three.TorusGeometry((DRUM_12 + 0.12d), 0.14d, 4d, 28d), (J.T(((double)(J.I((y_87 / 5d)) | J.I(0d)) % 2d)) ? redM_30 : goldM_31)));
_ = J.Set(J.Get(b_88, N.rotation, ref S[73]), N.x, ref S[74], (Math.PI / 2d));
_ = J.M(J.Get(b_88, N.position, ref S[75]), N.copy, ref S[76], J.C(w_34, 0d, 0d, (y0_25 + y_87)));
} } }
{ double k_89 = 0d;
for (; (k_89 < 6d); k_89++) { { double a_90 = (((k_89 / 6d) * 6.283d) + 0.3d);
Val m_91 = J.C(lv_26, (Val)new Three.Mesh((Val)new Three.SphereGeometry(0.7d, 10d, 8d, 0d, 6.283d, 0d, 1.6d), (J.T((k_89 % 2d)) ? goldM_31 : creamM_33)));
_ = J.M(J.Get(m_91, N.position, ref S[77]), N.copy, ref S[78], J.C(w_34, (Lib.Cos(a_90) * (DRUM_12 + 0.15d)), (Lib.Sin(a_90) * (DRUM_12 + 0.15d)), (y0_25 + 6.5d)));
_ = J.M(m_91, N.lookAt, ref S[79], J.C(w_34, (Lib.Cos(a_90) * 9d), (Lib.Sin(a_90) * 9d), (y0_25 + 6.5d)));
_ = J.M(m_91, N.rotateX, ref S[80], (Math.PI / 2d));
_ = J.M(J.Get(m_91, N.scale, ref S[81]), N.set, ref S[82], 1d, 0.5d, 1.1d);
} } }
_ = J.M(M_world.colliders_155, N.push, ref S[83], J.O(L3, J.X(C_24, ref S[84]), J.Z(C_24, ref S[85]), DRUM_12, ((y0_25 + TOP_8) - 0.5d)));
}
Val T_42 = J.Set(self, N.topAt, ref S[86], J.C(w_34, 0d, 0d, (y0_25 + TOP_8)));
_ = deck_36(T_42, (y0_25 + TOP_8), RT_11);
{ double k_92 = 0d;
for (; (k_92 < 10d); k_92++) { { double a_93 = ((k_92 / 10d) * 6.283d);
_ = post_38(J.C(w_34, (Lib.Cos(a_93) * (RT_11 - 0.3d)), (Lib.Sin(a_93) * (RT_11 - 0.3d)), (y0_25 + TOP_8)), 2.6d, 0.12d, goldM_31);
} } }
{ Val rim_94 = J.C(lv_26, (Val)new Three.Mesh((Val)new Three.TorusGeometry((RT_11 - 0.3d), 0.1d, 4d, 40d), redM_30));
_ = J.Set(J.Get(rim_94, N.rotation, ref S[88]), N.x, ref S[89], (Math.PI / 2d));
_ = J.M(J.M(J.Get(rim_94, N.position, ref S[90]), N.copy, ref S[91], T_42), N.setY, ref S[92], ((y0_25 + TOP_8) + 2.6d));
{ double k_95 = 0d;
for (; (k_95 < 10d); k_95++) { { double a_96 = (((k_95 + 0.5d) / 10d) * 6.283d);
Val f_97 = J.C(lv_26, (Val)new Three.Mesh((Val)new Three.ConeGeometry(0.5d, 1d, 3d), (J.T((k_95 % 2d)) ? redM_30 : goldM_31)));
_ = J.M(J.Get(f_97, N.position, ref S[93]), N.copy, ref S[94], J.C(w_34, (Lib.Cos(a_96) * (RT_11 - 0.3d)), (Lib.Sin(a_96) * (RT_11 - 0.3d)), ((y0_25 + TOP_8) + 2.1d)));
_ = J.Set(J.Get(f_97, N.rotation, ref S[96]), N.x, ref S[97], Math.PI);
} } }
}
{ Val sp_98 = J.Set(self, N.stageAt, ref S[98], J.C(w_34, (-12d), 6d, y0_25));
_ = disc_41(sp_98, 3.2d, (y0_25 + 0.3d), default(Val));
_ = J.M(J.Get(G_22, N.platforms, ref S[99]), N.push, ref S[100], J.O(L5, J.X(sp_98, ref S[101]), J.Z(sp_98, ref S[102]), 3.2d, (y0_25 + 0.3d), (y0_25 - 0.2d), true));
_ = J.Set(self, N.stageZone, ref S[105], J.O(L6, J.X(sp_98, ref S[103]), J.Z(sp_98, ref S[104]), 3d, (y0_25 + 0.3d)));
{ Arr t11 = (kept224 ??= J.It(J.A((-1d), 1d))); for (int it11 = 0; it11 < t11.n; it11++) { Val e_101 = t11.a[it11];
{ _ = post_38(J.C(w_34, ((-12d) + (J.N(e_101) * 2.6d)), 3.4d, y0_25), 3.4d, 0.14d, redM_30);
} } }
_ = box_37(5.6d, 0.9d, 0.1d, clothM_32, J.C(w_34, (-12d), 3.4d, (y0_25 + 3d)), 0d);
Val tr_99 = J.Set(self, N.track0, ref S[106], R_35((-7.5d), 6.5d, (-10.3d), (-7.7d)));
_ = rails_40(tr_99, y0_25, default(Val));
_ = J.Set(self, N.m0, ref S[109], J.M(Mu_23, N.mummer, ref S[107], "P0", J.C(w_34, (-6.25d), (-9d), y0_25), J.O(L7, J.A(tr_99), J.Get(self, N.stageZone, ref S[108]), (Math.PI / 2d))));
_ = J.M(Mu_23, N.place, ref S[110], J.Get(self, N.m0, ref S[111]));
Val mk_100 = J.C(lv_26, (Val)new Three.Mesh((Val)new Three.RingGeometry(0.85d, 1.1d, 20d), (Val)new Three.MeshBasicMaterial(J.O(L8, 15253600d, Three.DoubleSide))));
_ = J.Set(J.Get(mk_100, N.rotation, ref S[113]), N.x, ref S[114], ((-Math.PI) / 2d));
_ = J.M(J.Get(mk_100, N.position, ref S[115]), N.copy, ref S[116], J.C(w_34, 5.25d, (-9d), (y0_25 + 0.07d)));
}
Val f1_43 = J.Set(self, N.f1, ref S[117], J.C(w_34, 14d, (-9d), (y0_25 + F1_6)));
_ = deck_36(f1_43, (y0_25 + F1_6), R1_9);
_ = J.M(self, N.columns, ref S[118], f1_43, 5d, (R1_9 - 1.2d), F1_6, 0d);
{ double yF_102 = (y0_25 + F1_6);
Val pen_103 = J.Set(self, N.pen1, ref S[119], R_35(13d, 18.5d, (-14.5d), (-9d)));
_ = rails_40(pen_103, yF_102, default(Val));
{ Arr t13 = J.It(J.A(J.Get(pen_103, N.x0, ref S[120]), J.Get(pen_103, N.x1, ref S[121]))); for (int it13 = 0; it13 < t13.n; it13++) { Val x_105 = t13.a[it13];
{ { Arr t14 = J.It(J.A(J.Get(pen_103, N.z0, ref S[122]), J.Get(pen_103, N.z1, ref S[123]))); for (int it14 = 0; it14 < t14.n; it14++) { Val z_106 = t14.a[it14];
{ _ = post_38((Val)new Three.Vector3(x_105, yF_102, z_106), 4.4d, 0.16d, default(Val));
} } }
} } }
_ = box_37(((J.Gn(pen_103, N.x1, ref S[124]) - J.Gn(pen_103, N.x0, ref S[125])) + 0.8d), 0.25d, ((J.Gn(pen_103, N.z1, ref S[126]) - J.Gn(pen_103, N.z0, ref S[127])) + 0.8d), clothM_32, (Val)new Three.Vector3(((J.Gn(pen_103, N.x0, ref S[128]) + J.Gn(pen_103, N.x1, ref S[129])) / 2d), (yF_102 + 4.5d), ((J.Gn(pen_103, N.z0, ref S[130]) + J.Gn(pen_103, N.z1, ref S[131])) / 2d)), 0d);
{ Arr t15 = J.It(sides_39(pen_103)); for (int it15 = 0; it15 < t15.n; it15++) { Val a_107 = J.At(t15.a[it15], 0d);
Val b_108 = J.At(t15.a[it15], 1d);
{ double len_109 = Lib.Hypot((J.N(J.At(b_108, 0d)) - J.N(J.At(a_107, 0d))), (J.N(J.At(b_108, 1d)) - J.N(J.At(a_107, 1d))));
_ = box_37((len_109 + 0.4d), 1.2d, 0.08d, ((Math.Abs((J.N(J.At(a_107, 1d)) - J.N(J.At(b_108, 1d)))) < 0.01d) ? redM_30 : clothM_32), (Val)new Three.Vector3((J.N(J.Add(J.At(a_107, 0d), J.At(b_108, 0d))) / 2d), (yF_102 + 3.85d), (J.N(J.Add(J.At(a_107, 1d), J.At(b_108, 1d))) / 2d)), Lib.Atan2((-(J.N(J.At(b_108, 1d)) - J.N(J.At(a_107, 1d)))), (J.N(J.At(b_108, 0d)) - J.N(J.At(a_107, 0d)))));
} } }
_ = J.Set(self, N.m1, ref S[133], J.M(Mu_23, N.mummer, ref S[132], "P1", J.C(w_34, 14.5d, (-10.5d), yF_102), J.O(L9, J.A(pen_103), Math.PI)));
_ = J.Set(J.Get(self, N.m1, ref S[135]), N.dry, ref S[136], true);
_ = J.M(Mu_23, N.place, ref S[137], J.Get(self, N.m1, ref S[138]));
_ = J.Set(self, N.plate1, ref S[140], J.M(Mu_23, N.plate, ref S[139], "P1", J.C(w_34, 17d, (-13d), yF_102)));
Val lp_104 = J.Set(self, N.lift1At, ref S[141], J.C(w_34, 15.45d, 0.2d, yF_102));
_ = J.Set(self, N.lift1, ref S[144], J.O(L10, J.X(lp_104, ref S[142]), J.Z(lp_104, ref S[143]), 1.6d, yF_102, (yF_102 - 0.4d), true, 0d));
_ = J.M(J.Get(G_22, N.platforms, ref S[145]), N.push, ref S[146], J.Get(self, N.lift1, ref S[147]));
_ = J.Set(self, N.lift1M, ref S[148], disc_41(lp_104, 1.6d, yF_102, default(Val)));
{ Arr t17 = (kept225 ??= J.It(J.A((-1d), 1d))); for (int it17 = 0; it17 < t17.n; it17++) { Val e_110 = t17.a[it17];
{ Val rope_111 = J.C(lv_26, (Val)new Three.Mesh((Val)new Three.CylinderGeometry(0.04d, 0.04d, ((F2_7 + 5d) - F1_6), 4d), woodM_28));
_ = J.M(J.Get(rope_111, N.position, ref S[149]), N.set, ref S[150], (J.Xn(lp_104, ref S[151]) + (J.N(e_110) * 1.35d)), (yF_102 + (((F2_7 + 5d) - F1_6) / 2d)), J.Z(lp_104, ref S[152]));
} } }
_ = box_37(3.4d, 0.3d, 0.3d, darkM_29, (Val)new Three.Vector3(J.X(lp_104, ref S[153]), ((y0_25 + F2_7) + 5d), J.Z(lp_104, ref S[154])), 0d);
}
Val f2_44 = J.Set(self, N.f2, ref S[155], J.C(w_34, 8d, 8d, (y0_25 + F2_7)));
_ = deck_36(f2_44, (y0_25 + F2_7), R2_10);
_ = J.M(self, N.columns, ref S[156], f2_44, 4d, (R2_10 - 1.2d), F2_7, 1.6d);
{ double yF_112 = (y0_25 + F2_7);
Val tr_113 = J.Set(self, N.track2, ref S[157], R_35(11.7d, 14.3d, 2.5d, 15d));
_ = rails_40(tr_113, yF_112, goldM_31);
_ = J.Set(self, N.z2a, ref S[159], (J.Zn(C_24, ref S[158]) + 3.75d));
_ = J.Set(self, N.z2b, ref S[161], (J.Zn(C_24, ref S[160]) + 13.75d));
Val lp_114 = J.Set(self, N.lift2At, ref S[162], J.C(w_34, 7.5d, 5.5d, yF_112));
_ = J.Set(self, N.lift2, ref S[165], J.O(L10, J.X(lp_114, ref S[163]), J.Z(lp_114, ref S[164]), 3d, yF_112, (yF_112 - 0.4d), true, 0d));
_ = J.M(J.Get(G_22, N.platforms, ref S[166]), N.push, ref S[167], J.Get(self, N.lift2, ref S[168]));
_ = J.Set(self, N.liftZone, ref S[171], J.O(L6, J.X(lp_114, ref S[169]), J.Z(lp_114, ref S[170]), 2.8d, yF_112));
_ = J.Set(self, N.m2, ref S[176], J.M(Mu_23, N.mummer, ref S[172], "P2", (Val)new Three.Vector3((J.Xn(C_24, ref S[173]) + 13d), yF_112, J.Get(self, N.z2a, ref S[174])), J.O(L7, J.A(tr_113), J.Get(self, N.liftZone, ref S[175]), 0d)));
_ = J.M(Mu_23, N.place, ref S[177], J.Get(self, N.m2, ref S[178]));
_ = J.Set(self, N.lift2M, ref S[179], disc_41(lp_114, 3d, yF_112, default(Val)));
Val pul_115 = J.Set(self, N.pulley, ref S[180], J.C(lv_26, (Val)new Three.Mesh((Val)new Three.TorusGeometry(0.8d, 0.16d, 6d, 16d), darkM_29)));
_ = J.M(J.Get(pul_115, N.position, ref S[181]), N.copy, ref S[182], J.C(w_34, 10.6d, 4d, ((y0_25 + TOP_8) + 1.5d)));
_ = J.Set(J.Get(pul_115, N.rotation, ref S[184]), N.y, ref S[185], (Math.PI / 2d));
_ = post_38(J.C(w_34, 10.6d, 4d, yF_112), ((TOP_8 + 0.7d) - F2_7), 0.2d, darkM_29);
{ double k_116 = 0d;
for (; (k_116 < 4d); k_116++) { { Val sp_117 = (Val)new Three.Mesh((Val)new Three.BoxGeometry(0.08d, 1.5d, 0.08d), darkM_29);
_ = J.Set(J.Get(sp_117, N.rotation, ref S[187]), N.z, ref S[188], ((k_116 / 4d) * Math.PI));
_ = J.M(pul_115, N.add, ref S[189], sp_117);
} } }
}
_ = J.M(self, N.makeChest, ref S[190], J.M(T_42, N.clone, ref S[191]), 6961722d, 15253600d);
_ = J.M(self, N.beam, ref S[192], J.M(J.M(T_42, N.clone, ref S[193]), N.setY, ref S[194], ((y0_25 + TOP_8) + 8d)), 15253600d);
return default(Val);
}
public static Val Playhouse_17_solidHit(Val self, Val pos_118) { if (!J.T(J.M(self, N.here, ref S[195]))) { return (Val)(false);
}
{ Arr t20 = J.It(J.Get(self, N.decks, ref S[196])); for (int it20 = 0; it20 < t20.n; it20++) { Val d_119 = t20.a[it20];
{ if ((((Lib.Hypot((J.Xn(pos_118, ref S[202]) - J.Xn(d_119, ref S[203])), (J.Zn(pos_118, ref S[204]) - J.Zn(d_119, ref S[205]))) < J.Gn(d_119, N.r, ref S[206])) && (J.Yn(pos_118, ref S[209]) < J.N(J.Add(J.Get(d_119, N.top, ref S[210]), (Val)(0.25d))))) && (J.Yn(pos_118, ref S[213]) > (J.N(J.Get(d_119, N.top, ref S[214])) - 0.9d)))) { return (Val)(true);
}
} } }
return (Val)(false);
}
public static Val Playhouse_17_tick(Val self, Val dt_120) { Val p_122 = default(Val);
Val G_121 = J.Get(self, N.G, ref S[215]);
p_122 = J.Get(J.Get(G_121, N.player, ref S[216]), N.pos, ref S[217]);
double y0_123 = J.Gn(self, N.y0, ref S[218]);
Val pl_124 = J.Get(G_121, N.player, ref S[219]);
Val Mu_125 = J.Get(self, N.Mu, ref S[220]);
{ Val L_127 = J.Get(self, N.lift1, ref S[221]);
bool on_128 = J.Eq(J.Get(pl_124, N.standingOn, ref S[222]), L_127);
_ = J.Set(self, N.offT, ref S[224], (on_128 ? (Val)(0d) : J.Add((Val)((J.T(out double t21, J.Gn(self, N.offT, ref S[223])) ? t21 : 0d)), dt_120)));
double want_129 = (((J.T(J.Get(J.Get(self, N.plate1, ref S[225]), N.pressed, ref S[226])) && (on_128 || (J.Gn(self, N.offT, ref S[228]) < 1.5d))) && (on_128 || (J.N(J.Get(L_127, N.top, ref S[230])) > ((y0_123 + F1_6) + 0.05d)))) ? (y0_123 + F2_7) : (y0_123 + F1_6));
double d_130 = (want_129 - J.N(J.Get(L_127, N.top, ref S[231])));
double mv_131 = (Lib.Sign(d_130) * Lib.Min(Math.Abs(d_130), (((d_130 > 0d) ? LIFT1_V_13 : (LIFT1_V_13 * 0.8d)) * J.N(dt_120))));
_ = J.Set(L_127, N.top, ref S[233], J.Add(J.Get(L_127, N.top, ref S[232]), (Val)(mv_131)));
_ = J.Set(L_127, N.bottom, ref S[235], (J.N(J.Get(L_127, N.top, ref S[234])) - 0.4d));
_ = J.Set(L_127, N.vy, ref S[236], (mv_131 / Lib.Max(J.N(dt_120), 0.0001d)));
_ = J.Set(J.Get(J.Get(self, N.lift1M, ref S[240]), N.position, ref S[241]), N.y, ref S[242], J.Get(L_127, N.top, ref S[239]));
bool moving_132 = (Math.Abs(mv_131) > 0.0001d);
if ((moving_132 && !J.T(J.Get(self, N.l1Moving, ref S[243])))) { _ = M_audio.sfx_20((Val)("terra"), default(Val));
}
_ = J.Set(self, N.l1Moving, ref S[244], moving_132);
}
{ Val m_133 = J.Get(self, N.m2, ref S[245]);
Val L_134 = J.Get(self, N.lift2, ref S[246]);
bool on_135 = J.Eq(J.Get(pl_124, N.standingOn, ref S[247]), L_134);
if ((((!on_135 && (J.N(J.Get(L_134, N.top, ref S[249])) > ((y0_123 + F2_7) + 0.3d))) && (Math.Abs((J.Yn(p_122, ref S[251]) - (y0_123 + F2_7))) < 1d)) && (Lib.Hypot((J.Xn(p_122, ref S[258]) - J.Xn(J.Get(self, N.f2, ref S[259]), ref S[260])), (J.Zn(p_122, ref S[261]) - J.Zn(J.Get(self, N.f2, ref S[262]), ref S[263]))) < (R2_10 + 1d)))) { _ = J.Set(self, N.backT, ref S[265], J.Add((J.T(out Val t23, J.Get(self, N.backT, ref S[264])) ? t23 : (Val)(0d)), dt_120));
} else { _ = J.Set(self, N.backT, ref S[266], 0d);
}
if ((J.N(J.Get(self, N.backT, ref S[268])) > BACK_T_15)) { _ = J.Set(J.Get(m_133, N.pos, ref S[273]), N.z, ref S[274], Lib.Max(J.Gn(self, N.z2a, ref S[270]), (J.Zn(J.Get(m_133, N.pos, ref S[271]), ref S[272]) - (4d * J.N(dt_120)))));
_ = J.Set(m_133, N.turn, ref S[276], J.Get(m_133, N.turn0, ref S[275]));
_ = J.M(Mu_125, N.place, ref S[277], m_133);
}
double k_136 = Lib.Min(1d, Lib.Max(0d, ((J.Zn(J.Get(m_133, N.pos, ref S[278]), ref S[279]) - J.Gn(self, N.z2a, ref S[280])) / (J.Gn(self, N.z2b, ref S[281]) - J.Gn(self, N.z2a, ref S[282])))));
double want_137 = ((y0_123 + F2_7) + (k_136 * (TOP_8 - F2_7)));
double d_138 = (want_137 - J.N(J.Get(L_134, N.top, ref S[283])));
double mv_139 = (Lib.Sign(d_138) * Lib.Min(Math.Abs(d_138), (LIFT2_V_14 * J.N(dt_120))));
_ = J.Set(L_134, N.top, ref S[285], J.Add(J.Get(L_134, N.top, ref S[284]), (Val)(mv_139)));
_ = J.Set(L_134, N.bottom, ref S[287], (J.N(J.Get(L_134, N.top, ref S[286])) - 0.4d));
_ = J.Set(L_134, N.vy, ref S[288], (mv_139 / Lib.Max(J.N(dt_120), 0.0001d)));
_ = J.Set(J.Get(J.Get(self, N.lift2M, ref S[292]), N.position, ref S[293]), N.y, ref S[294], J.Get(L_134, N.top, ref S[291]));
_ = J.Set(J.Get(self, N.liftZone, ref S[297]), N.y, ref S[298], J.Get(L_134, N.top, ref S[296]));
_ = J.Set(J.Get(J.Get(self, N.pulley, ref S[301]), N.rotation, ref S[302]), N.x, ref S[303], (k_136 * 9d));
}
bool near_126(Val q_140, double r_141, double dy_142) => ((Lib.Hypot((J.Xn(p_122, ref S[308]) - J.Xn(q_140, ref S[309])), (J.Zn(p_122, ref S[310]) - J.Zn(q_140, ref S[311]))) < r_141) && (Math.Abs((J.Yn(p_122, ref S[314]) - J.Yn(q_140, ref S[315]))) < dy_142));
if (near_126(J.Get(self, N.stageAt, ref S[316]), 9d, 3d)) { _ = J.M(G_121, N.hintOnce, ref S[317], "play-g", "The track's mummer copies you only while you stand on the little stage. Step off, go round, step on again.", 11d);
}
if (near_126(J.Get(self, N.f1, ref S[318]), (R1_9 + 1d), 3d)) { _ = J.M(G_121, N.hintOnce, ref S[319], "play-f1", "The canopy keeps the rain off this one: it will not sleep. Its plate works the lift. Turn it, so the walk to the lift drives it into its corner.", 13d);
}
if (near_126(J.Get(self, N.f2, ref S[320]), (R2_10 + 1d), 3d)) { _ = J.M(G_121, N.hintOnce, ref S[321], "play-f2", "The lift rises as the mummer walks its track, and it copies you only while you stand on the lift. One side of a square, a gust, the next side.", 13d);
}
return default(Val);
}
public static Val Playhouse_17_prize(Val self) { _ = J.M(J.Get(J.Get(self, N.G, ref S[322]), N.ui, ref S[323]), N.hint, ref S[324], "Jump again just as you land, and you leap higher.", 8d);
return default(Val);
}
public static Val rect_16(double x0_18, double x1_19, double z0_20, double z1_21) => J.O(L11, Lib.Min(x0_18, x1_19), Lib.Max(x0_18, x1_19), Lib.Min(z0_20, z1_21), Lib.Max(z0_20, z1_21));
}
}
