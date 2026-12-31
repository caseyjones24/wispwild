// Written by unity/tools/translate from src/tind.js. Do not edit: change the browser game and run the tool again.
#pragma warning disable
using System;
using Unity.IL2CPP.CompilerServices;

namespace Wisp.Js {
[Il2CppSetOption(Option.NullChecks, false), Il2CppSetOption(Option.ArrayBoundsChecks, false)]
public static class M_tind {
static readonly Site[] S = new Site[1324];
static readonly Lit L0 = new Lit(N.grass, N.thorn, N.thatch, N.rick, N.fuse, N.straw);
static readonly Lit L1 = new Lit(N.burn, N.regrow);
static readonly Lit L2 = new Lit(N.burn, N.regrow, N.slow, N.reach, N.noLift);
static readonly Lit L3 = new Lit(N.dry, N.dry2, N.ash, N.wet, N.thorn);
static readonly Lit L4 = new Lit(N.c, N.r);
static readonly Lit L5 = new Lit(N.x, N.z, N.r, N.top);
static readonly Lit L6 = new Lit(N.x, N.z, N.r, N.top, N.bottom, N.solid);
static readonly Lit L7 = new Lit(N.color);
static readonly Lit L8 = new Lit(N.color, N.vertexColors);
static readonly Lit L9 = new Lit(N.color, N.transparent, N.opacity, N.depthWrite);
static readonly Lit L10 = new Lit(N.arm, N.yaw);
static readonly Lit L11 = new Lit(N.i, N.kind, N.x, N.y, N.z, N.rnd, N.st, N.t, N.age, N.nb);
static readonly Lit L12 = new Lit(N.i, N.pos, N.how, N.lamp);
static readonly Lit L13 = new Lit(N.color, N.flatShading);
static readonly Lit L14 = new Lit(N.color, N.emissive);
static readonly Lit L15 = new Lit(N.n, N.color, N.speed, N.life, N.size);
static readonly Lit L16 = new Lit(N.n, N.color, N.speed, N.life, N.size, N.up);
static readonly Lit L17 = new Lit(N.x, N.y, N.z);
static readonly Lit L18 = new Lit(N.color, N.life, N.size);
static readonly Lit L19 = new Lit(N.color, N.life, N.size, N.drag);
public static double CS_19;
public static double TICK_20;
public static double WET_T_21;
public static double REGROW_22;
public static double WINDV_23;
public static double SURF_T_24;
public static double DRY_25;
public static double BURN_26;
public static double ASH_27;
public static double WET_28;
public static Val KIND_29;
public static double SPARE_30;
public static Val WIND_NAME_31;
public static Val v3_33;
public static Val m4_34;
public static Val q4_35;
public static Val s3_36;
public static Val col_37;
public static Val COL_38;
public static readonly Cls Tind_40 = new Cls("Tind");
static Arr kept283;
static Arr kept284;
static Arr kept285;
internal static bool begun;
// As before the first start: nothing of the last one is held on to.
public static void Again() { begun = false; CS_19 = default(double); TICK_20 = default(double); WET_T_21 = default(double); REGROW_22 = default(double); WINDV_23 = default(double); SURF_T_24 = default(double); DRY_25 = default(double); BURN_26 = default(double); ASH_27 = default(double); WET_28 = default(double); KIND_29 = default(Val); SPARE_30 = default(double); WIND_NAME_31 = default(Val); v3_33 = default(Val); m4_34 = default(Val); q4_35 = default(Val); s3_36 = default(Val); col_37 = default(Val); COL_38 = default(Val); }
public static void Init() { if (begun) return; begun = true;
M_world.Init();
M_shaders.Init();
M_fx.Init();
M_audio.Init();
M_input.Init();
M_entities.Init();
M_quests.Init();
Main();
}
static Val Main() { Val self = default(Val);
CS_19 = 3d;
TICK_20 = 0.1d;
WET_T_21 = 14d;
REGROW_22 = 40d;
WINDV_23 = 3.5d;
SURF_T_24 = 10d;
DRY_25 = 0d;
BURN_26 = 1d;
ASH_27 = 2d;
WET_28 = 3d;
KIND_29 = J.O(L0, J.O(L1, 3d, REGROW_22), J.O(L1, 4.5d, 70d), J.O(L1, 2.4d, 18d), J.O(L1, 12d, 26d), J.O(L2, 2.8d, 6d, 2.5d, 1.9d, true), J.O(L1, 4d, 15d));
SPARE_30 = 300d;
WIND_NAME_31 = J.A("east", "south-east", "south", "south-west", "west", "north-west", "north", "north-east");
v3_33 = (Val)new Three.Vector3();
m4_34 = (Val)new Three.Matrix4();
q4_35 = (Val)new Three.Quaternion();
s3_36 = (Val)new Three.Vector3();
col_37 = (Val)new Three.Color();
COL_38 = J.O(L3, (Val)new Three.Color(14202976d), (Val)new Three.Color(12095552d), (Val)new Three.Color(3814964d), (Val)new Three.Color(5929536d), (Val)new Three.Color(6965818d));
Tind_40.Setup(default(Val));
Tind_40.ctor = (Fn)J.F1(Tind_40_ctor).o;
Tind_40.Method(N.cell, J.F5(Tind_40_cell));
Tind_40.Method(N.addCell, J.F5(Tind_40_addCell));
Tind_40.Method(N.relink, J.F0(Tind_40_relink));
Tind_40.Method(N.rick, J.F1(Tind_40_rick));
Tind_40.Method(N.lamp, J.F3(Tind_40_lamp));
Tind_40.Method(N.link, J.F0(Tind_40_link));
Tind_40.Method(N.nearest, J.F3(Tind_40_nearest));
Tind_40.Method(N.drawTuft, J.F1(Tind_40_drawTuft));
Tind_40.Method(N.drawCell, J.F1(Tind_40_drawCell));
Tind_40.Getter(N.wind, J.F0(Tind_40_get_wind));
Tind_40.Method(N.windV, J.F0(Tind_40_windV));
Tind_40.Method(N.blocked, J.F1(Tind_40_blocked));
Tind_40.Method(N.ignite, J.F2(Tind_40_ignite));
Tind_40.Method(N.wet, J.F1(Tind_40_wet));
Tind_40.Method(N.hideFlame, J.F1(Tind_40_hideFlame));
Tind_40.Method(N.step, J.F0(Tind_40_step));
Tind_40.Method(N.underPlayer, J.F1(Tind_40_underPlayer));
Tind_40.Method(N.liftTop, J.F3(Tind_40_liftTop));
Tind_40.Method(N.smokes, J.F2(Tind_40_smokes));
Tind_40.Method(N.burningAt, J.F2(Tind_40_burningAt));
Tind_40.Method(N.igniteAt, J.F2(Tind_40_igniteAt));
Tind_40.Method(N.setWind, J.F2(Tind_40_setWind));
Tind_40.Method(N.lightLamp, J.F1(Tind_40_lightLamp));
Tind_40.Method(N.here, J.F0(Tind_40_here));
Tind_40.Method(N.fireAt, J.F2(Tind_40_fireAt));
Tind_40.Method(N.waterAt, J.F2(Tind_40_waterAt));
Tind_40.Method(N.gust, J.F2(Tind_40_gust));
Tind_40.Method(N.targets, J.F3(Tind_40_targets));
Tind_40.Method(N.solidHit, J.F1(Tind_40_solidHit));
Tind_40.Method(N.pound, J.F0(Tind_40_pound));
Tind_40.Method(N.interact, J.F0(Tind_40_interact));
Tind_40.Method(N.lights, J.F0(Tind_40_lights));
Tind_40.Method(N.restore, J.F0(Tind_40_restore));
Tind_40.Method(N.hud, J.F0(Tind_40_hud));
Tind_40.Method(N.update, J.F1(Tind_40_update));
return default(Val);
}
public static Val Tind_40_ctor(Val self, Val G_47) { Val s_48 = default(Val);
_ = J.Set(self, N.G, ref S[0], G_47);
s_48 = J.Get(G_47, N.scene, ref S[1]);
Val st_49 = J.Get(G_47, N.state, ref S[2]);
_ = J.Set(st_49, N.tind, ref S[4], (J.T(out Val t1, J.Get(st_49, N.tind, ref S[3])) ? t1 : (Val)J.O0()));
Val S_50 = J.Get(st_49, N.tind, ref S[5]);
_ = J.Set(S_50, N.lamps, ref S[7], (J.T(out Val t2, J.Get(S_50, N.lamps, ref S[6])) ? t2 : J.A(0d, 0d, 0d)));
if (J.Eq(J.Get(S_50, N.wind, ref S[8]), default(Val))) { _ = J.Set(S_50, N.wind, ref S[9], 4d);
}
_ = J.Set(self, N.t, ref S[10], 0d);
_ = J.Set(self, N.acc, ref S[11], 0d);
_ = J.Set(self, N.nT, ref S[12], 0d);
_ = J.Set(self, N.lifts, ref S[13], J.A());
_ = J.Set(self, N.cells, ref S[14], J.A());
_ = J.Set(self, N.burning, ref S[15], J.A());
_ = J.Set(self, N.timed, ref S[16], J.A());
_ = J.Set(self, N.lamps, ref S[17], J.A());
_ = J.Set(self, N.ricks, ref S[18], J.A());
_ = J.Set(self, N.vanes, ref S[19], J.A());
_ = J.Set(self, N.onBurn, ref S[20], J.A());
_ = J.Set(self, N.pillars, ref S[21], J.A());
_ = J.Set(self, N.isl, ref S[24], J.M(M_world.ISLANDS_128, N.find, ref S[22], J.F1((_2, i_67) => (Val)(J.Eq(J.Get(i_67, N.id, ref S[23]), (Val)("tind"))))));
Val isl_51 = J.Get(self, N.isl, ref S[25]);
Val Sc_52 = J.Get(isl_51, N.S, ref S[26]);
Val lv_53 = J.Set(self, N.lv, ref S[31], J.F1((_3, o_68) => { _ = J.Set(J.Get(o_68, N.userData, ref S[28]), N.level, ref S[29], "tind");
_ = J.M(s_48, N.add, ref S[30], o_68);
return o_68;
}));
Val L_54(double c_69, Val p4_1) { Val o_70 = J.Def(p4_1) ? p4_1 : (Val)J.O0();
return M_shaders.patchLit_16((Val)new Three.MeshLambertMaterial((Val)J.O0().Put(N.color, c_69).Put(N.flatShading, true).Spread(o_70))); }
_ = J.Set(self, N.stoneM, ref S[32], L_54(9075306d, default(Val)));
_ = J.Set(self, N.darkM, ref S[33], L_54(4865588d, default(Val)));
_ = J.Set(self, N.woodM, ref S[34], L_54(8018490d, default(Val)));
_ = J.Set(self, N.strawM, ref S[35], L_54(14202976d, default(Val)));
_ = J.Set(self, N.thornM, ref S[36], L_54(5914160d, default(Val)));
Val snap_55 = J.Set(self, N.snap, ref S[41], J.F1((_5, p_71) => { _ = J.Set(p_71, N.y, ref S[40], M_world.groundAt_144(J.Xn(p_71, ref S[37]), J.Zn(p_71, ref S[38]), (J.Yn(p_71, ref S[39]) + 8d)));
return p_71;
}));
Val D_56(double lx_72, double lz_73) => M_world.P_147((Val)("tind"), lx_72, lz_73, 0d);
Val spawnP_57 = D_56(0d, 38d);
Val heartP_58 = D_56(J.Xn(J.Get(M_world.TF_91, N.heart, ref S[42]), ref S[43]), J.Zn(J.Get(M_world.TF_91, N.heart, ref S[44]), ref S[45]));
Val pathA_59 = D_56(0d, 42d);
Val pathB_60 = D_56(0d, 9d);
_ = J.Set(self, N.keepOut, ref S[58], J.A(J.O(L4, spawnP_57, 7d), J.O(L4, heartP_58, 8d), J.O(L4, D_56(J.Xn(J.Get(M_world.TF_91, N.mesa, ref S[46]), ref S[47]), J.Zn(J.Get(M_world.TF_91, N.mesa, ref S[48]), ref S[49])), ((J.Gn(J.Get(M_world.TF_91, N.mesa, ref S[50]), N.r, ref S[51]) + 1.3d) * J.N(Sc_52))), J.O(L4, D_56(J.Xn(J.Get(M_world.TF_91, N.needle, ref S[52]), ref S[53]), J.Zn(J.Get(M_world.TF_91, N.needle, ref S[54]), ref S[55])), ((J.Gn(J.Get(M_world.TF_91, N.needle, ref S[56]), N.r, ref S[57]) * J.N(Sc_52)) + 0.6d))));
Val m_61 = (J.NN(out Val t5, J.Get(G_47, N.voyage, ref S[59])) && J.NN(out Val t4, J.Get(t5, N.moors, ref S[60])) ? J.Get(t4, N.tind, ref S[61]) : default(Val));
if (J.T(m_61)) { _ = J.M(J.Get(self, N.keepOut, ref S[62]), N.push, ref S[63], J.O(L4, J.M(J.Get(m_61, N.shore, ref S[64]), N.clone, ref S[65]), 6d));
}
double segD_62(Val p_74, Val a_75, Val b_76) { double abx_77 = (J.Xn(b_76, ref S[66]) - J.Xn(a_75, ref S[67]));
double abz_78 = (J.Zn(b_76, ref S[68]) - J.Zn(a_75, ref S[69]));
double t_79 = Lib.Max(0d, Lib.Min(1d, ((((J.Xn(p_74, ref S[70]) - J.Xn(a_75, ref S[71])) * abx_77) + ((J.Zn(p_74, ref S[72]) - J.Zn(a_75, ref S[73])) * abz_78)) / ((abx_77 * abx_77) + (abz_78 * abz_78)))));
return Lib.Hypot(((J.Xn(p_74, ref S[74]) - J.Xn(a_75, ref S[75])) - (abx_77 * t_79)), ((J.Zn(p_74, ref S[76]) - J.Zn(a_75, ref S[77])) - (abz_78 * t_79)));
}
Val R_63 = mulberry_43(4091d);
double half_64 = (Math.Ceiling(((J.N(J.Get(isl_51, N.R, ref S[78])) * J.N(Sc_52)) / CS_19)) + 1d);
_ = J.Set(self, N.grid, ref S[79], Lib.New_Map());
double key_65(double ix_80, double iz_81) => ((ix_80 * 1000d) + iz_81);
{ double ix_82 = (-half_64);
for (; (ix_82 <= half_64); ix_82++) { { { double iz_83 = (-half_64);
for (; (iz_83 <= half_64); iz_83++) { { double x_84 = default(double);
Val z_85 = default(Val);
x_84 = ((J.Gn(isl_51, N.cx, ref S[80]) + (ix_82 * CS_19)) + (((J.N(J.C(R_63)) - 0.5d) * CS_19) * 0.5d));
z_85 = J.Add(J.Add(J.Get(isl_51, N.cz, ref S[81]), (Val)((iz_83 * CS_19))), (Val)((((J.N(J.C(R_63)) - 0.5d) * CS_19) * 0.5d)));
Val rnd_86 = J.C(R_63);
double lx_87 = ((x_84 - J.Gn(isl_51, N.cx, ref S[82])) / J.N(Sc_52));
double lz_88 = ((J.N(z_85) - J.N(J.Get(isl_51, N.cz, ref S[83]))) / J.N(Sc_52));
if ((Lib.Hypot(lx_87, lz_88) > (J.N(J.Get(isl_51, N.R, ref S[85])) - 2.5d))) { continue;
}
double y_89 = M_world.groundAt_144(x_84, J.N(z_85), (J.Gn(isl_51, N.cy, ref S[86]) + 30d));
if (((y_89 == (-double.PositiveInfinity)) || (y_89 > J.N(J.Add(J.Add(J.Get(isl_51, N.cy, ref S[89]), J.Get(M_world.TF_91, N.@base, ref S[90])), (Val)(3.5d)))))) { continue;
}
_ = J.M(v3_33, N.set, ref S[91], x_84, y_89, z_85);
if ((J.T(J.M(J.Get(self, N.keepOut, ref S[92]), N.some, ref S[93], J.F1((_9, k_91) => (Val)((Lib.Hypot((x_84 - J.Xn(J.Get(k_91, N.c, ref S[99]), ref S[100])), (J.N(z_85) - J.Zn(J.Get(k_91, N.c, ref S[101]), ref S[102]))) < J.Gn(k_91, N.r, ref S[103])))))) || (segD_62(v3_33, pathA_59, pathB_60) < 2.6d))) { continue;
}
Val c_90 = J.M(self, N.cell, ref S[104], "grass", x_84, y_89, z_85, rnd_86);
_ = J.M(J.Get(self, N.grid, ref S[105]), N.set, ref S[106], key_65(ix_82, iz_83), J.Get(c_90, N.i, ref S[107]));
_ = J.Set(c_90, N.ix, ref S[108], ix_82);
_ = J.Set(c_90, N.iz, ref S[109], iz_83);
} } }
} } }
_ = J.Set(self, N.nGrass, ref S[111], J.Get(self, N.nT, ref S[110]));
{ Val mc_92 = D_56(J.Xn(J.Get(M_world.TF_91, N.mesa, ref S[112]), ref S[113]), J.Zn(J.Get(M_world.TF_91, N.mesa, ref S[114]), ref S[115]));
_ = J.M(M_world.colliders_154, N.push, ref S[116], J.O(L5, J.X(mc_92, ref S[117]), J.Z(mc_92, ref S[118]), (((J.Gn(J.Get(M_world.TF_91, N.mesa, ref S[119]), N.r, ref S[120]) + 1.2d) * J.N(Sc_52)) - 0.45d), (J.N(J.Add(J.Add(J.Get(isl_51, N.cy, ref S[121]), J.Get(M_world.TF_91, N.@base, ref S[122])), J.Get(J.Get(M_world.TF_91, N.mesa, ref S[123]), N.h, ref S[124]))) - 0.3d)));
_ = J.Set(self, N.mesaTop, ref S[129], J.C(snap_55, D_56(J.Xn(J.Get(M_world.TF_91, N.mesa, ref S[125]), ref S[126]), J.Zn(J.Get(M_world.TF_91, N.mesa, ref S[127]), ref S[128]))));
_ = J.M(self, N.lamp, ref S[130], 0d, J.C(snap_55, D_56((J.Xn(J.Get(M_world.TF_91, N.mesa, ref S[131]), ref S[132]) + 1.5d), (J.Zn(J.Get(M_world.TF_91, N.mesa, ref S[133]), ref S[134]) + 1.5d))), "mesa");
}
{ Val nc_93 = J.C(snap_55, D_56(J.Xn(J.Get(M_world.TF_91, N.needle, ref S[135]), ref S[136]), J.Zn(J.Get(M_world.TF_91, N.needle, ref S[137]), ref S[138])));
double r_94 = (J.Gn(J.Get(M_world.TF_91, N.needle, ref S[139]), N.r, ref S[140]) * J.N(Sc_52));
Val h_95 = J.Get(J.Get(M_world.TF_91, N.needle, ref S[141]), N.h, ref S[142]);
Val g_96 = J.C(lv_53, (Val)new Three.Group());
_ = J.M(J.Get(g_96, N.position, ref S[143]), N.copy, ref S[144], nc_93);
Val body_97 = (Val)new Three.Mesh((Val)new Three.CylinderGeometry((r_94 * 0.8d), (r_94 * 1.15d), h_95, 7d), J.Get(self, N.stoneM, ref S[145]));
_ = J.Set(J.Get(body_97, N.position, ref S[147]), N.y, ref S[148], (J.N(h_95) / 2d));
_ = J.M(g_96, N.add, ref S[149], body_97);
Val cap_98 = (Val)new Three.Mesh((Val)new Three.CylinderGeometry((r_94 * 0.95d), (r_94 * 0.8d), 0.5d, 7d), J.Get(self, N.darkM, ref S[150]));
_ = J.Set(J.Get(cap_98, N.position, ref S[152]), N.y, ref S[153], h_95);
_ = J.M(g_96, N.add, ref S[154], cap_98);
_ = J.M(M_world.colliders_154, N.push, ref S[155], J.O(L5, J.X(nc_93, ref S[156]), J.Z(nc_93, ref S[157]), (r_94 * 1.05d), (J.N(J.Add(J.Y(nc_93, ref S[158]), h_95)) - 0.3d)));
_ = J.M(J.Get(G_47, N.platforms, ref S[159]), N.push, ref S[160], J.O(L6, J.X(nc_93, ref S[161]), J.Z(nc_93, ref S[162]), (r_94 * 0.95d), J.Add(J.Add(J.Y(nc_93, ref S[163]), h_95), (Val)(0.25d)), (J.N(J.Add(J.Y(nc_93, ref S[164]), h_95)) - 0.3d), true));
Val bp_99 = J.M(J.M(nc_93, N.clone, ref S[165]), N.setY, ref S[166], J.Add(J.Add(J.Y(nc_93, ref S[167]), h_95), (Val)(0.25d)));
Val Q_100 = J.Get(G_47, N.quests, ref S[168]);
_ = J.Set(self, N.needleTop, ref S[169], bp_99);
_ = J.SetK(J.Get(Q_100, N.blossoms, ref S[174]), "tind-needle", J.New((Val)M_quests.Blossom_17, "tind-needle", "tind", J.M(J.M(bp_99, N.clone, ref S[171]), N.setY, ref S[172], (J.Yn(bp_99, ref S[173]) + 1.3d)), s_48));
_ = J.M(J.Get(Q_100, N.summits, ref S[175]), N.push, ref S[176], J.New((Val)M_quests.Summit_26, "tind-needle", bp_99, 2.2d));
_ = J.Set(Q_100, N.all, ref S[178], Lib.Object_values(J.Get(Q_100, N.blossoms, ref S[177])));
}
_ = J.Set(self, N.rickN, ref S[180], J.M(self, N.rick, ref S[179], J.C(snap_55, D_56(0d, (-36d)))));
{ Val ni_101 = J.M(M_world.ISLANDS_128, N.find, ref S[181], J.F1((_10, i_103) => (Val)(J.Eq(J.Get(i_103, N.id, ref S[182]), (Val)("tindN")))));
Val c_102 = J.Set(self, N.nIslet, ref S[186], J.C(snap_55, (Val)new Three.Vector3(J.Get(ni_101, N.cx, ref S[183]), (J.Gn(ni_101, N.cy, ref S[184]) + 4d), J.Get(ni_101, N.cz, ref S[185]))));
_ = J.M(self, N.lamp, ref S[187], 1d, J.C(snap_55, J.M(J.M(c_102, N.clone, ref S[188]), N.add, ref S[189], J.M(v3_33, N.set, ref S[190], 2.5d, 0d, (-2d)))), "north");
_ = J.Set(self, N.rickHome, ref S[195], J.M(self, N.rick, ref S[191], J.C(snap_55, J.M(J.M(c_102, N.clone, ref S[192]), N.add, ref S[193], J.M(v3_33, N.set, ref S[194], (-2d), 0d, 2.5d)))));
}
{ Val wi_104 = J.M(M_world.ISLANDS_128, N.find, ref S[196], J.F1((_11, i_115) => (Val)(J.Eq(J.Get(i_115, N.id, ref S[197]), (Val)("tindW")))));
Val z_105 = J.Get(wi_104, N.cz, ref S[198]);
double ax_106 = (J.Gn(isl_51, N.cx, ref S[199]) - (40d * J.N(Sc_52)));
double ay_107 = 0d;
{ double x_116 = ax_106;
for (; (x_116 > (J.Gn(isl_51, N.cx, ref S[202]) - ((J.N(J.Get(isl_51, N.R, ref S[203])) * J.N(Sc_52)) * 1.3d))); _ = (x_116 = (x_116 - 0.25d))) { { double y_117 = M_world.groundAt_144(x_116, J.N(z_105), (J.Gn(isl_51, N.cy, ref S[204]) + 20d));
if ((y_117 == (-double.PositiveInfinity))) { break;
}
_ = (ax_106 = x_116);
_ = (ay_107 = y_117);
} } }
double bx_108 = J.Gn(wi_104, N.cx, ref S[205]);
double by_109 = 0d;
{ double x_118 = J.Gn(wi_104, N.cx, ref S[206]);
for (; (x_118 < (J.Gn(wi_104, N.cx, ref S[209]) + (J.N(J.Get(wi_104, N.R, ref S[210])) * 1.4d))); _ = (x_118 += 0.25d)) { { double y_119 = M_world.groundAt_144(x_118, J.N(z_105), (J.Gn(wi_104, N.cy, ref S[211]) + 20d));
if ((y_119 == (-double.PositiveInfinity))) { break;
}
_ = (bx_108 = x_118);
_ = (by_109 = y_119);
} } }
double edgeX_110 = ax_106;
_ = (ax_106 += 0.3d);
_ = (bx_108 = (bx_108 - 0.8d));
double n_111 = Math.Ceiling(((ax_106 - bx_108) / 2.4d));
_ = J.Set(self, N.bridge, ref S[212], J.A());
Val bm_112 = L_54(13148240d, default(Val));
Val rope_113 = (Val)new Three.MeshBasicMaterial(J.O(L7, 5914664d));
{ double k_120 = 0d;
for (; (k_120 <= n_111); k_120++) { { double t_121 = (k_120 / n_111);
double x_122 = (ax_106 + ((bx_108 - ax_106) * t_121));
double y_123 = ((ay_107 + ((by_109 - ay_107) * t_121)) - 0.05d);
Val c_124 = J.M(self, N.cell, ref S[213], "thatch", x_122, y_123, z_105, J.C(R_63));
Val mesh_125 = (Val)new Three.Mesh((Val)new Three.BoxGeometry(2.6d, 0.3d, 3.2d), bm_112);
_ = J.M(J.Get(mesh_125, N.position, ref S[214]), N.set, ref S[215], x_122, (y_123 - 0.15d), z_105);
_ = J.Set(J.Get(mesh_125, N.rotation, ref S[217]), N.y, ref S[218], ((J.N(J.C(R_63)) - 0.5d) * 0.06d));
_ = J.C(lv_53, mesh_125);
_ = J.Set(c_124, N.mesh, ref S[219], mesh_125);
_ = J.Set(J.Get(mesh_125, N.userData, ref S[221]), N.m0, ref S[222], bm_112);
{ Arr t11 = (kept283 ??= J.It(J.A((-1d), 1d))); for (int it11 = 0; it11 < t11.n; it11++) { Val e_126 = t11.a[it11];
{ Val post_127 = (Val)new Three.Mesh((Val)new Three.CylinderGeometry(0.08d, 0.1d, 1.1d, 4d), rope_113);
_ = J.M(J.Get(post_127, N.position, ref S[223]), N.set, ref S[224], 0d, 0.6d, (J.N(e_126) * 1.5d));
_ = J.M(mesh_125, N.add, ref S[225], post_127);
} } }
_ = J.Set(c_124, N.pf, ref S[226], J.O(L6, x_122, z_105, 1.75d, y_123, (y_123 - 0.45d), true));
_ = J.M(J.Get(G_47, N.platforms, ref S[227]), N.push, ref S[228], J.Get(c_124, N.pf, ref S[229]));
_ = J.M(J.Get(self, N.bridge, ref S[230]), N.push, ref S[231], c_124);
} } }
_ = J.Set(self, N.bridgeA, ref S[232], (Val)new Three.Vector3(ax_106, ay_107, z_105));
_ = J.Set(self, N.bridgeB, ref S[233], (Val)new Three.Vector3(bx_108, by_109, z_105));
_ = J.Set(self, N.thorns, ref S[234], J.A());
{ Arr t12 = (kept284 ??= J.It(J.A((-4.8d), (-2.4d), 0d, 2.4d, 4.8d))); for (int it12 = 0; it12 < t12.n; it12++) { Val dz_128 = t12.a[it12];
{ double x_129 = (edgeX_110 + 2d);
Val c_130 = J.M(self, N.cell, ref S[235], "thorn", x_129, M_world.groundAt_144(x_129, J.N(J.Add(z_105, dz_128)), (ay_107 + 4d)), J.Add(z_105, dz_128), J.C(R_63));
Val g_131 = J.C(lv_53, (Val)new Three.Group());
_ = J.M(J.Get(g_131, N.position, ref S[236]), N.set, ref S[237], J.X(c_130, ref S[238]), J.Y(c_130, ref S[239]), J.Z(c_130, ref S[240]));
{ double k_132 = 0d;
for (; (k_132 < 7d); k_132++) { { Val sp_133 = (Val)new Three.Mesh((Val)new Three.ConeGeometry(0.35d, (3.2d + (J.N(J.C(R_63)) * 2.4d)), 5d), J.Get(self, N.thornM, ref S[241]));
_ = J.M(J.Get(sp_133, N.position, ref S[242]), N.set, ref S[243], ((J.N(J.C(R_63)) - 0.5d) * 1.6d), 1.6d, ((J.N(J.C(R_63)) - 0.5d) * 1.6d));
_ = J.M(J.Get(sp_133, N.rotation, ref S[244]), N.set, ref S[245], ((J.N(J.C(R_63)) - 0.5d) * 0.9d), 0d, ((J.N(J.C(R_63)) - 0.5d) * 0.9d));
_ = J.M(g_131, N.add, ref S[246], sp_133);
} } }
_ = J.Set(c_130, N.mesh, ref S[247], g_131);
_ = J.Set(c_130, N.col, ref S[251], J.O(L5, J.X(c_130, ref S[248]), J.Z(c_130, ref S[249]), 1.6d, (J.Yn(c_130, ref S[250]) + 7d)));
_ = J.M(M_world.colliders_154, N.push, ref S[252], J.Get(c_130, N.col, ref S[253]));
_ = J.M(J.Get(self, N.thorns, ref S[254]), N.push, ref S[255], c_130);
} } }
{ Arr t13 = (kept285 ??= J.It(J.A((-1d), 1d))); for (int it13 = 0; it13 < t13.n; it13++) { Val e_134 = t13.a[it13];
{ { double k_135 = 0d;
for (; (k_135 < 4d); k_135++) { { Val zz_136 = J.Add(z_105, (Val)((J.N(e_134) * (8d + (k_135 * 2.6d)))));
double x_137 = (edgeX_110 + 4d);
{ for (; (x_137 > (edgeX_110 - 10d)); _ = (x_137 = (x_137 - 0.25d))) { { if ((M_world.groundAt_144((x_137 - 0.25d), J.N(zz_136), (ay_107 + 6d)) == (-double.PositiveInfinity))) { break;
}
} } }
double y_138 = M_world.groundAt_144((x_137 + 0.8d), J.N(zz_136), (ay_107 + 6d));
Val b_139 = (Val)new Three.Mesh((Val)new Three.DodecahedronGeometry(1.5d, 0d), J.Get(self, N.stoneM, ref S[256]));
_ = J.M(J.Get(b_139, N.position, ref S[257]), N.set, ref S[258], (x_137 + 0.8d), (y_138 + 0.9d), zz_136);
_ = J.M(J.Get(b_139, N.scale, ref S[259]), N.set, ref S[260], 1d, 1.6d, 1d);
_ = J.M(J.Get(b_139, N.rotation, ref S[261]), N.set, ref S[262], J.C(R_63), (J.N(J.C(R_63)) * 6d), J.C(R_63));
_ = J.C(lv_53, b_139);
_ = J.M(M_world.colliders_154, N.push, ref S[263], J.O(L5, (x_137 + 0.8d), zz_136, 1.5d, (y_138 + 4.2d)));
} } }
} } }
Val wc_114 = J.Set(self, N.wIslet, ref S[267], J.C(snap_55, (Val)new Three.Vector3(J.Get(wi_104, N.cx, ref S[264]), (J.Gn(wi_104, N.cy, ref S[265]) + 4d), J.Get(wi_104, N.cz, ref S[266]))));
_ = J.M(self, N.lamp, ref S[268], 2d, J.C(snap_55, J.M(J.M(wc_114, N.clone, ref S[269]), N.add, ref S[270], J.M(v3_33, N.set, ref S[271], (-2.5d), 0d, (-1.5d)))), "west");
}
_ = J.M(self, N.link, ref S[272]);
{ Val geo_140 = strawGeo_44();
Val mat_141 = M_shaders.patchLit_16((Val)new Three.MeshLambertMaterial(J.O(L8, 16777215d, true)));
_ = J.Set(self, N.tufts, ref S[274], (Val)new Three.InstancedMesh(geo_140, mat_141, (J.Gn(self, N.nGrass, ref S[273]) + SPARE_30)));
_ = J.Set(J.Get(self, N.tufts, ref S[277]), N.count, ref S[278], J.Get(self, N.nT, ref S[276]));
_ = J.Set(J.Get(J.Get(self, N.tufts, ref S[281]), N.userData, ref S[282]), N.level, ref S[283], "tind");
_ = J.Set(J.Get(self, N.tufts, ref S[285]), N.frustumCulled, ref S[286], false);
_ = J.M(s_48, N.add, ref S[287], J.Get(self, N.tufts, ref S[288]));
{ Arr t17 = J.It(J.Get(self, N.cells, ref S[289])); for (int it17 = 0; it17 < t17.n; it17++) { Val c_144 = t17.a[it17];
{ if (!J.Eq(J.Get(c_144, N.ti, ref S[290]), default(Val))) { _ = J.Set(c_144, N.@base, ref S[292], (0.85d + (J.N(J.Get(c_144, N.rnd, ref S[291])) * 0.5d)));
_ = J.M(self, N.drawTuft, ref S[293], c_144);
}
} } }
Val fg_142 = (Val)new Three.ConeGeometry(0.85d, 2.4d, 6d, 1d, true);
_ = J.M(fg_142, N.translate, ref S[294], 0d, 1.2d, 0d);
_ = J.Set(self, N.flames, ref S[296], (Val)new Three.InstancedMesh(fg_142, (Val)new Three.MeshBasicMaterial(J.O(L9, 16734740d, true, 0.8d, false)), (J.Len(J.Get(self, N.cells, ref S[295])) + SPARE_30)));
Val cg_143 = (Val)new Three.ConeGeometry(0.5d, 1.9d, 5d);
_ = J.M(cg_143, N.translate, ref S[297], 0d, 0.95d, 0d);
_ = J.Set(self, N.cap, ref S[299], (J.Len(J.Get(self, N.cells, ref S[298])) + SPARE_30));
_ = J.Set(self, N.cores, ref S[301], (Val)new Three.InstancedMesh(cg_143, (Val)new Three.MeshBasicMaterial(J.O(L7, 16764992d)), J.Get(self, N.cap, ref S[300])));
{ Arr t18 = J.It(J.A(J.Get(self, N.flames, ref S[302]), J.Get(self, N.cores, ref S[303]))); for (int it18 = 0; it18 < t18.n; it18++) { Val im_145 = t18.a[it18];
{ _ = J.Set(J.Get(im_145, N.userData, ref S[305]), N.level, ref S[306], "tind");
_ = J.Set(im_145, N.frustumCulled, ref S[307], false);
_ = J.M(s_48, N.add, ref S[308], im_145);
_ = J.M(m4_34, N.makeScale, ref S[309], 0d, 0d, 0d);
{ double i_146 = 0d;
for (; (i_146 < J.N(J.Get(self, N.cap, ref S[311]))); i_146++) { { _ = J.M(im_145, N.setMatrixAt, ref S[312], i_146, m4_34);
} } }
_ = J.Set(im_145, N.count, ref S[314], J.Len(J.Get(self, N.cells, ref S[313])));
} } }
}
{ Arr t20 = J.It(J.A(D_56(5d, 33d), D_56((-4d), 9d))); for (int it20 = 0; it20 < t20.n; it20++) { Val at_147 = t20.a[it20];
{ Val b_148 = J.C(snap_55, at_147);
Val g_149 = J.C(lv_53, (Val)new Three.Group());
_ = J.M(J.Get(g_149, N.position, ref S[315]), N.copy, ref S[316], b_148);
Val pole_150 = (Val)new Three.Mesh((Val)new Three.CylinderGeometry(0.08d, 0.12d, 3.6d, 5d), J.Get(self, N.darkM, ref S[317]));
_ = J.Set(J.Get(pole_150, N.position, ref S[319]), N.y, ref S[320], 1.8d);
_ = J.M(g_149, N.add, ref S[321], pole_150);
Val arm_151 = (Val)new Three.Group();
_ = J.Set(J.Get(arm_151, N.position, ref S[323]), N.y, ref S[324], 3.6d);
_ = J.M(g_149, N.add, ref S[325], arm_151);
Val head_152 = (Val)new Three.Mesh((Val)new Three.ConeGeometry(0.3d, 0.9d, 4d), (Val)new Three.MeshBasicMaterial(J.O(L7, 16747056d)));
_ = J.Set(J.Get(head_152, N.rotation, ref S[327]), N.z, ref S[328], ((-Math.PI) / 2d));
_ = J.Set(J.Get(head_152, N.position, ref S[330]), N.x, ref S[331], 0.9d);
_ = J.M(arm_151, N.add, ref S[332], head_152);
Val tail_153 = (Val)new Three.Mesh((Val)new Three.BoxGeometry(0.7d, 0.5d, 0.06d), J.Get(self, N.strawM, ref S[333]));
_ = J.Set(J.Get(tail_153, N.position, ref S[335]), N.x, ref S[336], (-0.8d));
_ = J.M(arm_151, N.add, ref S[337], tail_153);
Val rod_154 = (Val)new Three.Mesh((Val)new Three.BoxGeometry(1.8d, 0.06d, 0.06d), J.Get(self, N.darkM, ref S[338]));
_ = J.M(arm_151, N.add, ref S[339], rod_154);
_ = J.M(M_world.colliders_154, N.push, ref S[340], J.O(L5, J.X(b_148, ref S[341]), J.Z(b_148, ref S[342]), 0.3d, (J.Yn(b_148, ref S[343]) + 3.6d)));
_ = J.M(J.Get(self, N.vanes, ref S[344]), N.push, ref S[345], J.O(L10, arm_151, (((-J.N(J.Get(S_50, N.wind, ref S[346]))) * Math.PI) / 4d)));
} } }
_ = J.Set(self, N.heart, ref S[347], J.New((Val)M_entities.Heart_88, heartP_58, s_48, 1d));
_ = J.M(J.Get(J.Get(J.Get(self, N.heart, ref S[348]), N.mat, ref S[349]), N.color, ref S[350]), N.setHex, ref S[351], 16751184d);
Val foes_66 = J.M(J.A(J.A(14d, 26d, 0d), J.A((-12d), 14d, 0d), J.A((-16d), (-26d), 1d), J.A(18d, (-24d), 0d), J.A((-30d), 4d, 0d), J.A(22d, 10d, 1d)), N.map, ref S[352], J.F1((_12, p12_0) => { Val x_155 = J.At(p12_0, 0d);
Val z_156 = J.At(p12_0, 1d);
Val k_157 = J.At(p12_0, 2d);
Val g_158 = (J.T(k_157) ? J.New((Val)M_entities.Gloomwing_81, M_world.P_147((Val)("tind"), J.N(x_155), J.N(z_156), 3d), s_48, "tind") : J.New((Val)M_entities.Gloomling_69, M_world.P_147((Val)("tind"), J.N(x_155), J.N(z_156), 0d), s_48, "tind"));
_ = J.Set(J.Get(J.Get(g_158, N.obj, ref S[355]), N.userData, ref S[356]), N.level, ref S[357], "tind");
return g_158;
}));
_ = J.MN(J.Get(G_47, N.gloomlings, ref S[358]), N.push, ref S[359], J.A0().AddAll(foes_66));
_ = J.Set(self, N.foes, ref S[360], foes_66);
_ = J.M(self, N.hud, ref S[361]);
return default(Val);
}
public static Val Tind_40_cell(Val self, Val kind_159, Val x_160, Val y_161, Val z_162, Val rnd_163) { Val c_164 = J.O(L11, J.Len(J.Get(self, N.cells, ref S[362])), kind_159, x_160, y_161, z_162, rnd_163, DRY_25, 0d, 0d, J.A());
if (J.Eq(kind_159, (Val)("grass"))) { _ = J.Set(c_164, N.ti, ref S[365], (J.N(J.Set(self, N.nT, ref S[364], J.Gn(self, N.nT, ref S[363]) + 1d)) - 1d));
}
_ = J.M(J.Get(self, N.cells, ref S[366]), N.push, ref S[367], c_164);
return c_164;
}
public static Val Tind_40_addCell(Val self, Val kind_165, Val x_166, Val y_167, Val z_168, Val p14_4) { Val o_169 = J.Def(p14_4) ? p14_4 : (Val)J.O0();
if ((J.Len(J.Get(self, N.cells, ref S[370])) >= J.N(J.Get(self, N.cap, ref S[371])))) { return Val.Null;
}
Val c_170 = J.M(self, N.cell, ref S[372], kind_165, x_166, y_167, z_168, (J.NN(out Val t27, J.Get(o_169, N.rnd, ref S[373])) ? t27 : (Val)(Lib.Random())));
_ = Lib.Object_assign(c_170, o_169);
if (J.Eq(kind_165, (Val)("grass"))) { if ((J.Gn(c_170, N.ti, ref S[378]) >= J.N(J.Get(J.Get(J.Get(self, N.tufts, ref S[379]), N.instanceMatrix, ref S[380]), N.count, ref S[381])))) { _ = (J.N(J.Set(self, N.nT, ref S[383], J.Gn(self, N.nT, ref S[382]) - 1d)) + 1d);
_ = J.M(J.Get(self, N.cells, ref S[384]), N.pop, ref S[385]);
return Val.Null;
}
_ = J.Set(c_170, N.@base, ref S[387], (0.85d + (J.N(J.Get(c_170, N.rnd, ref S[386])) * 0.5d)));
_ = J.Set(J.Get(self, N.tufts, ref S[390]), N.count, ref S[391], J.Get(self, N.nT, ref S[389]));
Val isl_171 = J.Get(self, N.isl, ref S[392]);
double k_172 = ((Lib.Round(((J.N(x_166) - J.Gn(isl_171, N.cx, ref S[393])) / CS_19)) * 1000d) + Lib.Round(((J.N(z_168) - J.N(J.Get(isl_171, N.cz, ref S[394]))) / CS_19)));
if (!J.T(J.M(J.Get(self, N.grid, ref S[395]), N.has, ref S[396], k_172))) { _ = J.M(J.Get(self, N.grid, ref S[397]), N.set, ref S[398], k_172, J.Get(c_170, N.i, ref S[399]));
}
}
_ = J.M(m4_34, N.makeScale, ref S[400], 0d, 0d, 0d);
_ = J.M(J.Get(self, N.flames, ref S[401]), N.setMatrixAt, ref S[402], J.Get(c_170, N.i, ref S[403]), m4_34);
_ = J.M(J.Get(self, N.cores, ref S[404]), N.setMatrixAt, ref S[405], J.Get(c_170, N.i, ref S[406]), m4_34);
_ = J.Set(J.Get(self, N.flames, ref S[412]), N.count, ref S[413], J.Set(J.Get(self, N.cores, ref S[410]), N.count, ref S[411], J.Len(J.Get(self, N.cells, ref S[409]))));
_ = J.M(self, N.drawCell, ref S[414], c_170);
return c_170;
}
public static Val Tind_40_relink(Val self) { _ = J.M(self, N.link, ref S[415]);
return default(Val);
}
public static Val Tind_40_rick(Val self, Val base_173) { Val g_174 = J.M(self, N.lv, ref S[416], (Val)new Three.Group());
_ = J.M(J.Get(g_174, N.position, ref S[417]), N.copy, ref S[418], base_173);
Val body_175 = (Val)new Three.Mesh((Val)new Three.CylinderGeometry(2d, 2.4d, 3.2d, 10d), J.Get(self, N.strawM, ref S[419]));
_ = J.Set(J.Get(body_175, N.position, ref S[421]), N.y, ref S[422], 1.6d);
_ = J.M(g_174, N.add, ref S[423], body_175);
Val top_176 = (Val)new Three.Mesh((Val)new Three.ConeGeometry(2.2d, 2d, 10d), J.Get(self, N.strawM, ref S[424]));
_ = J.Set(J.Get(top_176, N.position, ref S[426]), N.y, ref S[427], 4.2d);
_ = J.M(g_174, N.add, ref S[428], top_176);
{ double k_178 = 0d;
for (; (k_178 < 3d); k_178++) { { Val band_179 = (Val)new Three.Mesh((Val)new Three.TorusGeometry((2.15d + (k_178 * 0.08d)), 0.06d, 4d, 18d), J.Get(self, N.woodM, ref S[429]));
_ = J.Set(J.Get(band_179, N.rotation, ref S[431]), N.x, ref S[432], (Math.PI / 2d));
_ = J.Set(J.Get(band_179, N.position, ref S[434]), N.y, ref S[435], (0.6d + (k_178 * 1.1d)));
_ = J.M(g_174, N.add, ref S[436], band_179);
} } }
Val c_177 = J.M(self, N.cell, ref S[437], "rick", J.X(base_173, ref S[438]), J.Y(base_173, ref S[439]), J.Z(base_173, ref S[440]), 0.5d);
_ = J.Set(c_177, N.mesh, ref S[441], g_174);
_ = J.Set(c_177, N.col, ref S[445], J.O(L5, J.X(base_173, ref S[442]), J.Z(base_173, ref S[443]), 2.3d, (J.Yn(base_173, ref S[444]) + 4.6d)));
_ = J.M(M_world.colliders_154, N.push, ref S[446], J.Get(c_177, N.col, ref S[447]));
_ = J.M(J.Get(self, N.ricks, ref S[448]), N.push, ref S[449], c_177);
return c_177;
}
public static Val Tind_40_lamp(Val self, Val i_180, Val pos_181, Val how_182) { Val b_183 = J.New((Val)M_entities.Brazier_49, ("tind" + J.S(i_180)), pos_181, J.Get(J.Get(self, N.G, ref S[450]), N.scene, ref S[451]));
_ = J.Set(J.Get(J.Get(b_183, N.obj, ref S[454]), N.userData, ref S[455]), N.level, ref S[456], "tind");
_ = J.SetK(J.Get(self, N.lamps, ref S[459]), i_180, J.O(L12, i_180, J.M(pos_181, N.clone, ref S[458]), how_182, b_183));
return default(Val);
}
public static Val Tind_40_link(Val self) { _ = Lib.Quick_link(J.Get(self, N.cells, ref S[460]), KIND_29, (CS_19 * 1.6d), CS_19);
return default(Val);
}
public static Val Tind_40_nearest(Val self, Val x_184, Val z_185, Val p19_2) { Val r_186 = J.Def(p19_2) ? p19_2 : (Val)(CS_19);
Val isl_187 = J.Get(self, N.isl, ref S[461]);
double ix_188 = Lib.Round(((J.N(x_184) - J.Gn(isl_187, N.cx, ref S[462])) / CS_19));
double iz_189 = Lib.Round(((J.N(z_185) - J.N(J.Get(isl_187, N.cz, ref S[463]))) / CS_19));
Val best_190 = Val.Null;
Val bd_191 = r_186;
{ double a_192 = (-1d);
for (; (a_192 <= 1d); a_192++) { { { double b_193 = (-1d);
for (; (b_193 <= 1d); b_193++) { { Val i_194 = J.M(J.Get(self, N.grid, ref S[464]), N.get, ref S[465], ((((ix_188 + a_192) * 1000d) + iz_189) + b_193));
if (J.Eq(i_194, default(Val))) { continue;
}
Val c_195 = J.GetK(J.Get(self, N.cells, ref S[466]), i_194);
double d_196 = Lib.Hypot((J.Xn(c_195, ref S[467]) - J.N(x_184)), (J.Zn(c_195, ref S[468]) - J.N(z_185)));
if ((d_196 < J.N(bd_191))) { _ = (bd_191 = (Val)(d_196));
_ = (best_190 = c_195);
}
} } }
} } }
return best_190;
}
public static Val Tind_40_drawTuft(Val self, Val c_197) { if (J.Eq(J.Get(c_197, N.ti, ref S[469]), default(Val))) { return default(Val);
}
double k_198 = (J.Eq(J.Get(c_197, N.st, ref S[470]), (Val)(ASH_27)) ? Lib.Max(0.18d, Lib.Min(1d, (J.N(J.Get(c_197, N.t, ref S[471])) / REGROW_22))) : 1d);
Val sc_199 = J.Get(c_197, N.@base, ref S[472]);
_ = J.M(q4_35, N.setFromAxisAngle, ref S[473], J.M(v3_33, N.set, ref S[474], 0d, 1d, 0d), (J.N(J.Get(c_197, N.rnd, ref S[475])) * 6.283d));
_ = J.M(s3_36, N.set, ref S[476], sc_199, (J.N(sc_199) * (J.Eq(J.Get(c_197, N.st, ref S[477]), (Val)(ASH_27)) ? (Lib.Min(0.22d, (k_198 * 0.6d)) + ((k_198 >= 1d) ? 1d : 0d)) : (J.Eq(J.Get(c_197, N.st, ref S[478]), (Val)(WET_28)) ? 0.9d : 1d))), sc_199);
_ = J.M(m4_34, N.compose, ref S[479], J.M(v3_33, N.set, ref S[480], J.X(c_197, ref S[481]), (J.Yn(c_197, ref S[482]) - 0.05d), J.Z(c_197, ref S[483])), q4_35, s3_36);
_ = J.M(J.Get(self, N.tufts, ref S[484]), N.setMatrixAt, ref S[485], J.Get(c_197, N.ti, ref S[486]), m4_34);
if (J.Eq(J.Get(c_197, N.st, ref S[487]), (Val)(ASH_27))) { _ = J.M(col_37, N.copy, ref S[488], J.Get(COL_38, N.ash, ref S[489]));
} else if (J.Eq(J.Get(c_197, N.st, ref S[490]), (Val)(WET_28))) { _ = J.M(col_37, N.copy, ref S[491], J.Get(COL_38, N.wet, ref S[492]));
} else if (J.Eq(J.Get(c_197, N.st, ref S[493]), (Val)(BURN_26))) { _ = J.M(col_37, N.setHex, ref S[494], 9058840d);
} else { _ = J.M(J.M(col_37, N.copy, ref S[495], J.Get(COL_38, N.dry, ref S[496])), N.lerp, ref S[497], J.Get(COL_38, N.dry2, ref S[498]), J.Get(c_197, N.rnd, ref S[499]));
}


_ = J.M(J.Get(self, N.tufts, ref S[500]), N.setColorAt, ref S[501], J.Get(c_197, N.ti, ref S[502]), col_37);
_ = J.Set(self, N.dirty, ref S[503], true);
return default(Val);
}
public static Val Tind_40_drawCell(Val self, Val c_200) { if (!J.Eq(J.Get(c_200, N.ti, ref S[504]), default(Val))) { return J.M(self, N.drawTuft, ref S[505], c_200);
}
if ((((J.Eq(J.Get(c_200, N.kind, ref S[506]), (Val)("thatch")) || J.Eq(J.Get(c_200, N.kind, ref S[507]), (Val)("fuse"))) || J.Eq(J.Get(c_200, N.kind, ref S[508]), (Val)("straw"))) && J.T(J.Get(c_200, N.mesh, ref S[509])))) { _ = J.Set(J.Get(c_200, N.mesh, ref S[512]), N.visible, ref S[513], !J.Eq(J.Get(c_200, N.st, ref S[511]), (Val)(ASH_27)));
_ = J.Set(J.Get(c_200, N.mesh, ref S[531]), N.material, ref S[532], (J.Eq(J.Get(c_200, N.st, ref S[515]), (Val)(WET_28)) ? (J.T(out Val t39, J.Get(self, N.wetThatch, ref S[516])) ? t39 : J.Set(self, N.wetThatch, ref S[517], M_shaders.patchLit_16((Val)new Three.MeshLambertMaterial(J.O(L13, 6978112d, true))))) : (J.Eq(J.Get(c_200, N.st, ref S[518]), (Val)(BURN_26)) ? (J.T(out Val t40, J.Get(self, N.burnThatch, ref S[519])) ? t40 : J.Set(self, N.burnThatch, ref S[520], (Val)new Three.MeshLambertMaterial(J.O(L14, 6957584d, 4198400d)))) : (J.T(out Val t41, J.Get(J.Get(J.Get(c_200, N.mesh, ref S[521]), N.userData, ref S[522]), N.m0, ref S[523])) ? t41 : J.Set(J.Get(J.Get(c_200, N.mesh, ref S[528]), N.userData, ref S[529]), N.m0, ref S[530], J.Get(J.Get(c_200, N.mesh, ref S[526]), N.material, ref S[527]))))));
if (J.T(J.Get(c_200, N.pf, ref S[533]))) { _ = J.Set(J.Get(c_200, N.pf, ref S[536]), N.solid, ref S[537], !J.Eq(J.Get(c_200, N.st, ref S[535]), (Val)(ASH_27)));
}
}
if (J.Eq(J.Get(c_200, N.kind, ref S[538]), (Val)("thorn"))) { _ = J.Set(J.Get(c_200, N.mesh, ref S[541]), N.visible, ref S[542], !J.Eq(J.Get(c_200, N.st, ref S[540]), (Val)(ASH_27)));
_ = J.Set(J.Get(c_200, N.col, ref S[546]), N.top, ref S[547], (J.Eq(J.Get(c_200, N.st, ref S[544]), (Val)(ASH_27)) ? (-1000000000d) : (J.Yn(c_200, ref S[545]) + 7d)));
}
if (J.Eq(J.Get(c_200, N.kind, ref S[548]), (Val)("rick"))) { _ = J.Set(J.Get(c_200, N.mesh, ref S[551]), N.visible, ref S[552], !J.Eq(J.Get(c_200, N.st, ref S[550]), (Val)(ASH_27)));
_ = J.Set(J.Get(c_200, N.col, ref S[556]), N.top, ref S[557], (J.Eq(J.Get(c_200, N.st, ref S[554]), (Val)(ASH_27)) ? (-1000000000d) : (J.Yn(c_200, ref S[555]) + 4.6d)));
}
return default(Val);
}
public static Val Tind_40_get_wind(Val self) { return J.Get(J.Get(J.Get(J.Get(self, N.G, ref S[558]), N.state, ref S[559]), N.tind, ref S[560]), N.wind, ref S[561]);
}
public static Val Tind_40_windV(Val self) { return windDir_32(J.Get(self, N.wind, ref S[562]));
}
public static Val Tind_40_blocked(Val self, Val c_201) { { Arr t48 = J.It(J.Get(self, N.pillars, ref S[563])); for (int it48 = 0; it48 < t48.n; it48++) { Val p_202 = t48.a[it48];
{ if ((Lib.Hypot((J.Xn(c_201, ref S[569]) - J.Xn(p_202, ref S[570])), (J.Zn(c_201, ref S[571]) - J.Zn(p_202, ref S[572]))) < (J.Gn(p_202, N.r, ref S[573]) + 1.1d))) { return (Val)(true);
}
} } }
return (Val)(false);
}
public static Val Tind_40_ignite(Val self, Val c_203, Val quiet_204) { if ((!J.Eq(J.Get(c_203, N.st, ref S[574]), (Val)(DRY_25)) || J.T(J.M(self, N.blocked, ref S[575], c_203)))) { return (Val)(false);
}
_ = J.Set(c_203, N.st, ref S[576], BURN_26);
_ = J.Set(c_203, N.age, ref S[577], 0d);
_ = J.M(J.Get(self, N.burning, ref S[578]), N.push, ref S[579], c_203);
_ = J.M(self, N.drawCell, ref S[580], c_203);
if ((!J.T(quiet_204) && ((J.N(J.Get(J.Get(self, N.G, ref S[584]), N.time, ref S[585])) - J.N((J.T(out Val t50, J.Get(self, N.crackT, ref S[586])) ? t50 : (Val)(0d)))) > 0.4d))) { _ = J.Set(self, N.crackT, ref S[589], J.Get(J.Get(self, N.G, ref S[587]), N.time, ref S[588]));
_ = M_audio.sfx_20((Val)("brazier"), 0.5d);
}
{ Arr t51 = J.It(J.Get(self, N.onBurn, ref S[590])); for (int it51 = 0; it51 < t51.n; it51++) { Val f_205 = t51.a[it51];
{ _ = J.C(f_205, c_203);
} } }
return (Val)(true);
}
public static Val Tind_40_wet(Val self, Val c_206) { if (J.Eq(J.Get(c_206, N.st, ref S[591]), (Val)(ASH_27))) { return (Val)(false);
}
Val was_207 = J.Get(c_206, N.st, ref S[592]);
if (J.Eq(was_207, (Val)(BURN_26))) { _ = J.M(J.Get(self, N.burning, ref S[593]), N.splice, ref S[594], J.M(J.Get(self, N.burning, ref S[595]), N.indexOf, ref S[596], c_206), 1d);
}
_ = J.Set(c_206, N.st, ref S[597], WET_28);
_ = J.Set(c_206, N.t, ref S[598], WET_T_21);
if (!J.T(J.M(J.Get(self, N.timed, ref S[599]), N.includes, ref S[600], c_206))) { _ = J.M(J.Get(self, N.timed, ref S[601]), N.push, ref S[602], c_206);
}
_ = J.M(self, N.drawCell, ref S[603], c_206);
_ = J.M(self, N.hideFlame, ref S[604], c_206);
return (Val)((J.Eq(was_207, (Val)(BURN_26)) || J.Eq(was_207, (Val)(DRY_25))));
}
public static Val Tind_40_hideFlame(Val self, Val c_208) { _ = J.M(m4_34, N.makeScale, ref S[605], 0d, 0d, 0d);
_ = J.M(J.Get(self, N.flames, ref S[606]), N.setMatrixAt, ref S[607], J.Get(c_208, N.i, ref S[608]), m4_34);
_ = J.M(J.Get(self, N.cores, ref S[609]), N.setMatrixAt, ref S[610], J.Get(c_208, N.i, ref S[611]), m4_34);
_ = J.Set(self, N.flamesDirty, ref S[612], true);
return default(Val);
}
public static Val Tind_40_step(Val self) { Val w_209 = J.M(self, N.windV, ref S[613]);
Val out_210 = J.A();
_ = J.Set(self, N.pillars, ref S[628], J.M((J.T(out Val t53, (J.NN(out Val t54, J.Get(J.Get(self, N.G, ref S[614]), N.spells, ref S[615])) ? J.Get(t54, N.pillars, ref S[616]) : default(Val))) ? t53 : J.A()), N.filter, ref S[617], J.F1((_29, p_211) => (Val)(((J.Gn(p_211, N.life, ref S[619]) > 0d) && (Math.Abs(((J.N(J.Get(p_211, N.@base, ref S[624])) - J.Gn(J.Get(self, N.isl, ref S[625]), N.cy, ref S[626])) - J.N(J.Get(M_world.TF_91, N.@base, ref S[627])))) < 30d))))));
{ double k_212 = (J.Len(J.Get(self, N.burning, ref S[629])) - 1d);
for (; (k_212 >= 0d); k_212--) { { Val c_213 = J.At(J.Get(self, N.burning, ref S[630]), k_212);
_ = J.Set(c_213, N.age, ref S[632], (J.Gn(c_213, N.age, ref S[631]) + TICK_20));
if ((J.T(J.M(self, N.blocked, ref S[633], c_213)) || (J.Gn(c_213, N.age, ref S[637]) >= J.N(J.Get(J.GetK(KIND_29, J.Get(c_213, N.kind, ref S[638])), N.burn, ref S[639]))))) { _ = J.M(J.Get(self, N.burning, ref S[640]), N.splice, ref S[641], k_212, 1d);
_ = J.Set(c_213, N.st, ref S[642], ASH_27);
_ = J.Set(c_213, N.t, ref S[643], 0d);
_ = J.M(J.Get(self, N.timed, ref S[644]), N.push, ref S[645], c_213);
_ = J.M(self, N.drawCell, ref S[646], c_213);
_ = J.M(self, N.hideFlame, ref S[647], c_213);
continue;
}
{ Arr t56 = J.It(J.Get(c_213, N.nb, ref S[648])); for (int it56 = 0; it56 < t56.n; it56++) { Val n_214 = t56.a[it56];
{ Val o_215 = J.GetK(J.Get(self, N.cells, ref S[649]), J.Get(n_214, N.j, ref S[650]));
if (!J.Eq(J.Get(o_215, N.st, ref S[651]), (Val)(DRY_25))) { continue;
}
if ((J.Gn(c_213, N.age, ref S[660]) >= ((delayFor_39(((J.Xn(n_214, ref S[661]) * J.Xn(w_209, ref S[662])) + (J.Zn(n_214, ref S[663]) * J.Zn(w_209, ref S[664])))) * J.N(J.Get(n_214, N.d, ref S[665]))) * J.N((J.T(out Val t58, J.Get(J.GetK(KIND_29, J.Get(c_213, N.kind, ref S[666])), N.slow, ref S[667])) ? t58 : (Val)(1d)))))) { _ = J.M(out_210, N.push, ref S[668], o_215);
}
} } }
} } }
{ Arr t59 = J.It(out_210); for (int it59 = 0; it59 < t59.n; it59++) { Val o_216 = t59.a[it59];
{ _ = J.M(self, N.ignite, ref S[669], o_216, true);
} } }
{ double k_217 = (J.Len(J.Get(self, N.timed, ref S[670])) - 1d);
for (; (k_217 >= 0d); k_217--) { { Val c_218 = J.At(J.Get(self, N.timed, ref S[671]), k_217);
if (J.Eq(J.Get(c_218, N.st, ref S[672]), (Val)(WET_28))) { _ = J.Set(c_218, N.t, ref S[674], (J.N(J.Get(c_218, N.t, ref S[673])) - TICK_20));
if ((J.N(J.Get(c_218, N.t, ref S[676])) <= 0d)) { _ = J.Set(c_218, N.st, ref S[677], DRY_25);
_ = J.M(J.Get(self, N.timed, ref S[678]), N.splice, ref S[679], k_217, 1d);
_ = J.M(self, N.drawCell, ref S[680], c_218);
}
} else if (J.Eq(J.Get(c_218, N.st, ref S[681]), (Val)(ASH_27))) { if ((J.Eq(J.Get(c_218, N.kind, ref S[682]), (Val)("thorn")) && J.T(J.At(J.Get(J.Get(J.Get(J.Get(self, N.G, ref S[683]), N.state, ref S[684]), N.tind, ref S[685]), N.lamps, ref S[686]), 2d)))) { continue;
}
_ = J.Set(c_218, N.t, ref S[688], J.Add(J.Get(c_218, N.t, ref S[687]), (Val)(TICK_20)));
double rg_219 = J.Gn(J.GetK(KIND_29, J.Get(c_218, N.kind, ref S[689])), N.regrow, ref S[690]);
if ((!J.Eq(J.Get(c_218, N.ti, ref S[691]), default(Val)) && (Math.Floor((J.N(J.Get(c_218, N.t, ref S[692])) / 4d)) != Math.Floor(((J.N(J.Get(c_218, N.t, ref S[693])) - TICK_20) / 4d))))) { _ = J.M(self, N.drawCell, ref S[694], c_218);
}
if (((J.N(J.Get(c_218, N.t, ref S[696])) >= rg_219) && !J.T(J.M(self, N.underPlayer, ref S[697], c_218)))) { _ = J.Set(c_218, N.st, ref S[698], DRY_25);
_ = J.M(J.Get(self, N.timed, ref S[699]), N.splice, ref S[700], k_217, 1d);
_ = J.M(self, N.drawCell, ref S[701], c_218);
if (!J.Eq(J.Get(c_218, N.kind, ref S[702]), (Val)("grass"))) { _ = M_fx.burst_22(J.M(v3_33, N.set, ref S[703], J.X(c_218, ref S[704]), (J.Yn(c_218, ref S[705]) + 1d), J.Z(c_218, ref S[706])), J.O(L15, 14d, 14202976d, 2d, 0.6d, 0.4d));
}
}
} else { _ = J.M(J.Get(self, N.timed, ref S[707]), N.splice, ref S[708], k_217, 1d);
}

} } }
return default(Val);
}
public static Val Tind_40_underPlayer(Val self, Val c_220) { Val p_221 = J.Get(J.Get(J.Get(self, N.G, ref S[709]), N.player, ref S[710]), N.pos, ref S[711]);
return (Val)(((Lib.Hypot((J.Xn(p_221, ref S[716]) - J.Xn(c_220, ref S[717])), (J.Zn(p_221, ref S[718]) - J.Zn(c_220, ref S[719]))) < 2.6d) && (Math.Abs((J.Yn(p_221, ref S[722]) - J.Yn(c_220, ref S[723]))) < 3d)));
}
public static Val Tind_40_liftTop(Val self, Val x_222, Val z_223, Val y_224) { double n_225 = 0d;
double near_226 = double.PositiveInfinity;
Val rick_227 = Val.Null;
Val nc_228 = Val.Null;
{ Arr t61 = J.It(J.Get(self, N.lifts, ref S[724])); for (int it61 = 0; it61 < t61.n; it61++) { Val L_229 = t61.a[it61];
{ if ((((J.T(J.M(L_229, N.on, ref S[725])) && (Lib.Hypot((J.N(x_222) - J.Xn(L_229, ref S[729])), (J.N(z_223) - J.Zn(L_229, ref S[730]))) < J.Gn(L_229, N.r, ref S[731]))) && (J.N(y_224) > (J.Gn(L_229, N.y0, ref S[733]) - 0.5d))) && J.Lt(y_224, J.Add(J.Get(L_229, N.top, ref S[735]), (Val)(2d))))) { _ = J.Set(self, N.fromRick, ref S[736], true);
return J.Get(L_229, N.top, ref S[737]);
}
} } }
{ Arr t62 = J.It(J.Get(self, N.burning, ref S[738])); for (int it62 = 0; it62 < t62.n; it62++) { Val c_230 = t62.a[it62];
{ if ((((Math.Abs((J.Yn(c_230, ref S[740]) - J.N(y_224))) > 40d) || J.T(J.Get(J.GetK(KIND_29, J.Get(c_230, N.kind, ref S[741])), N.noLift, ref S[742]))) || (J.Yn(c_230, ref S[744]) > J.N(J.Add(y_224, (Val)(1.5d)))))) { continue;
}
double d_231 = Lib.Hypot((J.Xn(c_230, ref S[745]) - J.N(x_222)), (J.Zn(c_230, ref S[746]) - J.N(z_223)));
if ((J.Eq(J.Get(c_230, N.kind, ref S[747]), (Val)("rick")) && (d_231 < 3.4d))) { _ = (rick_227 = c_230);
}
if ((d_231 < 7d)) { n_225++;
}
if ((d_231 < near_226)) { _ = (near_226 = d_231);
_ = (nc_228 = c_230);
}
} } }
_ = J.Set(self, N.fromRick, ref S[748], !!J.T(rick_227));
if (J.T(rick_227)) { return (Val)((J.Yn(rick_227, ref S[749]) + 30d));
}
if ((near_226 > 3d)) { return (Val)(0d);
}
return (Val)((J.Yn(nc_228, ref S[750]) + Lib.Min(34d, (5d + (1.8d * n_225)))));
}
public static Val Tind_40_smokes(Val self, Val pos_232, Val p32_1) { Val R_233 = J.Def(p32_1) ? p32_1 : (Val)(9d);
Val w_234 = J.M(self, N.windV, ref S[751]);
{ Arr t63 = J.It(J.Get(self, N.burning, ref S[752])); for (int it63 = 0; it63 < t63.n; it63++) { Val c_235 = t63.a[it63];
{ double dx_236 = (J.Xn(pos_232, ref S[753]) - J.Xn(c_235, ref S[754]));
double dz_237 = (J.Zn(pos_232, ref S[755]) - J.Zn(c_235, ref S[756]));
double d_238 = Lib.Hypot(dx_236, dz_237);
if (((((d_238 < J.N(R_233)) && (d_238 > 0.5d)) && ((((dx_236 * J.Xn(w_234, ref S[759])) + (dz_237 * J.Zn(w_234, ref S[760]))) / d_238) > 0.6d)) && (Math.Abs((J.Yn(pos_232, ref S[763]) - J.Yn(c_235, ref S[764]))) < 5d))) { return (Val)(true);
}
} } }
return (Val)(false);
}
public static Val Tind_40_burningAt(Val self, Val pos_239, Val p33_1) { Val r_240 = J.Def(p33_1) ? p33_1 : (Val)(1.8d);
{ Arr t64 = J.It(J.Get(self, N.burning, ref S[765])); for (int it64 = 0; it64 < t64.n; it64++) { Val c_241 = t64.a[it64];
{ if (((Lib.Hypot((J.Xn(c_241, ref S[770]) - J.Xn(pos_239, ref S[771])), (J.Zn(c_241, ref S[772]) - J.Zn(pos_239, ref S[773]))) < J.N(r_240)) && (Math.Abs((J.Yn(c_241, ref S[776]) - J.Yn(pos_239, ref S[777]))) < 3d))) { return c_241;
}
} } }
return Val.Null;
}
public static Val Tind_40_igniteAt(Val self, Val pos_242, Val r_243) { bool hit_244 = false;
{ Arr t65 = J.It(J.Get(self, N.cells, ref S[778])); for (int it65 = 0; it65 < t65.n; it65++) { Val c_245 = t65.a[it65];
{ if (((J.Eq(J.Get(c_245, N.st, ref S[779]), (Val)(DRY_25)) && (Lib.Hypot((J.Xn(c_245, ref S[784]) - J.Xn(pos_242, ref S[785])), (J.Zn(c_245, ref S[786]) - J.Zn(pos_242, ref S[787]))) < J.N(r_243))) && (Math.Abs((J.Yn(c_245, ref S[790]) - J.Yn(pos_242, ref S[791]))) < 3d))) { if (J.T(J.M(self, N.ignite, ref S[792], c_245))) { _ = (hit_244 = true);
}
}
} } }
return (Val)(hit_244);
}
public static Val Tind_40_setWind(Val self, Val k_246, Val quiet_247) { Val G_248 = J.Get(self, N.G, ref S[793]);
Val S_249 = J.Get(J.Get(G_248, N.state, ref S[794]), N.tind, ref S[795]);
_ = (k_246 = (Val)((((J.N(k_246) % 8d) + 8d) % 8d)));
if ((J.Eq(J.Get(S_249, N.wind, ref S[796]), k_246) && !J.T(quiet_247))) { _ = J.M(J.Get(G_248, N.ui, ref S[797]), N.hint, ref S[798], string.Concat("The wind blows ", J.S(J.GetK(WIND_NAME_31, k_246))), 1.5d);
return default(Val);
}
_ = J.Set(S_249, N.wind, ref S[799], k_246);
if (J.T(quiet_247)) { return default(Val);
}
_ = M_audio.sfx_20((Val)("windmill"), default(Val));
_ = J.M(J.Get(G_248, N.ui, ref S[800]), N.hint, ref S[801], string.Concat("The wind turns: it blows ", J.S(J.GetK(WIND_NAME_31, k_246)), " now"), 2.5d);
_ = J.M(G_248, N.hintOnce, ref S[802], "tind-wind", "A gust turns the wind on Tinderfell to the way you face. Fire runs fast with the wind, slowly across it, and never against it. The weathervanes show it.", 9d);
_ = J.M(G_248, N.save, ref S[803]);
return default(Val);
}
public static Val Tind_40_lightLamp(Val self, Val i_250) { Val G_251 = J.Get(self, N.G, ref S[804]);
Val S_252 = J.Get(J.Get(G_251, N.state, ref S[805]), N.tind, ref S[806]);
Val l_253 = J.GetK(J.Get(self, N.lamps, ref S[807]), i_250);
if ((!J.T(l_253) || J.T(J.GetK(J.Get(S_252, N.lamps, ref S[808]), i_250)))) { return default(Val);
}
_ = J.SetK(J.Get(S_252, N.lamps, ref S[810]), i_250, 1d);
_ = J.M(J.Get(l_253, N.lamp, ref S[811]), N.light, ref S[812], G_251, true);
_ = M_audio.sfx_20((Val)("brazier"), default(Val));
_ = M_fx.burst_22(J.Get(J.Get(l_253, N.lamp, ref S[813]), N.top, ref S[814]), J.O(L16, 60d, 16756832d, 8d, 1.1d, 0.5d, 3d));
double n_254 = J.Len(J.M(J.Get(S_252, N.lamps, ref S[815]), N.filter, ref S[816], Lib.g_Boolean));
_ = J.M(J.Get(self, N.heart, ref S[817]), N.setProgress, ref S[818], n_254);
_ = M_audio.sfx_20((Val)("heart"), default(Val));
_ = M_input.rumble_8(0.8d, 0.6d, 300d);
if ((n_254 < 3d)) { _ = J.M(J.Get(G_251, N.ui, ref S[819]), N.banner, ref S[820], "a beacon burns", string.Concat(J.S(n_254), " of 3"), "Its light finds the heart");
_ = J.M(J.Get(G_251, N.ui, ref S[821]), N.objective, ref S[822], string.Concat("Light the three beacons of Tinderfell &nbsp; ", J.S(n_254), " / 3"), 9d);
} else { _ = J.M(J.Get(G_251, N.ui, ref S[823]), N.banner, ref S[824], "all three burn", "The Tinder Heart stirs", "Go to the heart");
_ = J.M(J.Get(G_251, N.ui, ref S[825]), N.objective, ref S[826], "Wake the Tinder Heart", 14d);
}
_ = J.M(G_251, N.save, ref S[827]);
return default(Val);
}
public static Val Tind_40_here(Val self) { return (Val)(J.Eq(J.Get(J.Get(self, N.G, ref S[828]), N.level, ref S[829]), (Val)("tind")));
}
public static Val Tind_40_fireAt(Val self, Val pos_255, Val r_256) { if (!J.T(J.M(self, N.here, ref S[830]))) { return (Val)(false);
}
bool hit_257 = false;
{ Arr t67 = J.It(J.Get(self, N.lamps, ref S[831])); for (int it67 = 0; it67 < t67.n; it67++) { Val l_258 = t67.a[it67];
{ if ((!J.T(J.Get(J.Get(l_258, N.lamp, ref S[832]), N.lit, ref S[833])) && (J.N(J.M(J.Get(J.Get(l_258, N.lamp, ref S[837]), N.top, ref S[838]), N.distanceTo, ref S[839], pos_255)) < J.N(J.Add(r_256, (Val)(1.2d)))))) { _ = J.M(self, N.lightLamp, ref S[840], J.Get(l_258, N.i, ref S[841]));
return (Val)(true);
}
} } }
{ Arr t68 = J.It(J.Get(self, N.ricks, ref S[842])); for (int it68 = 0; it68 < t68.n; it68++) { Val c_259 = t68.a[it68];
{ if ((((J.Eq(J.Get(c_259, N.st, ref S[843]), (Val)(DRY_25)) && (Lib.Hypot((J.Xn(c_259, ref S[848]) - J.Xn(pos_255, ref S[849])), (J.Zn(c_259, ref S[850]) - J.Zn(pos_255, ref S[851]))) < J.N(J.Add(r_256, (Val)(2.6d))))) && (J.Yn(pos_255, ref S[854]) > (J.Yn(c_259, ref S[855]) - 0.5d))) && (J.Yn(pos_255, ref S[858]) < (J.Yn(c_259, ref S[859]) + 5.5d)))) { _ = J.M(self, N.ignite, ref S[860], c_259);
_ = G_hint_41(J.Get(self, N.G, ref S[861]));
return (Val)(true);
}
} } }
{ Arr t69 = J.It(J.Get(self, N.cells, ref S[862])); for (int it69 = 0; it69 < t69.n; it69++) { Val c_260 = t69.a[it69];
{ if (((!J.Eq(J.Get(c_260, N.st, ref S[863]), (Val)(DRY_25)) || J.Eq(J.Get(c_260, N.kind, ref S[864]), (Val)("rick"))) || J.T(J.Get(c_260, N.noLight, ref S[865])))) { continue;
}
double d_261 = Lib.Hypot((J.Xn(c_260, ref S[866]) - J.Xn(pos_255, ref S[867])), (J.Zn(c_260, ref S[868]) - J.Zn(pos_255, ref S[869])));
double dy_262 = (J.Yn(pos_255, ref S[870]) - J.Yn(c_260, ref S[871]));
if (((d_261 < J.N(J.Add(r_256, (Val)((J.Eq(J.Get(c_260, N.kind, ref S[873]), (Val)("thorn")) ? 2d : 1.6d))))) && (J.Eq(J.Get(c_260, N.kind, ref S[874]), (Val)("thorn")) ? (Math.Abs((dy_262 - 1.6d)) < 3d) : ((dy_262 < 0.3d) && (dy_262 > (-1.2d)))))) { if (J.T(J.M(self, N.ignite, ref S[875], c_260))) { _ = (hit_257 = true);
}
}
} } }
if (hit_257) { _ = J.M(J.Get(self, N.G, ref S[876]), N.hintOnce, ref S[877], "tind-fire", "The grass is alight, and the fire runs with the wind. Over burning grass the hot air lifts you: the more of it alight, the higher.", 9d);
}
return (Val)(hit_257);
}
public static Val Tind_40_waterAt(Val self, Val pos_263, Val r_264) { if (!J.T(J.M(self, N.here, ref S[878]))) { return (Val)(false);
}
bool hit_265 = false;
{ Arr t70 = J.It(J.Get(self, N.cells, ref S[879])); for (int it70 = 0; it70 < t70.n; it70++) { Val c_266 = t70.a[it70];
{ if ((((!J.Eq(J.Get(c_266, N.st, ref S[880]), (Val)(ASH_27)) && !J.Eq(J.Get(c_266, N.kind, ref S[881]), (Val)("thorn"))) && (Lib.Hypot((J.Xn(c_266, ref S[886]) - J.Xn(pos_263, ref S[887])), (J.Zn(c_266, ref S[888]) - J.Zn(pos_263, ref S[889]))) < J.N(J.Add(r_264, (Val)(2.6d))))) && (Math.Abs((J.Yn(c_266, ref S[892]) - J.Yn(pos_263, ref S[893]))) < 3d))) { if (J.Eq(J.Get(c_266, N.st, ref S[894]), (Val)(BURN_26))) { _ = M_fx.burst_22(J.M(v3_33, N.set, ref S[895], J.X(c_266, ref S[896]), (J.Yn(c_266, ref S[897]) + 1d), J.Z(c_266, ref S[898])), J.O(L16, 10d, 13162728d, 3d, 0.6d, 0.45d, 1d));
}
if (J.T(J.M(self, N.wet, ref S[899], c_266))) { _ = (hit_265 = true);
}
}
} } }
if (hit_265) { _ = M_audio.sfx_20((Val)("splash"), 0.6d);
_ = J.M(J.Get(self, N.G, ref S[900]), N.hintOnce, ref S[901], "tind-wet", "Wet grass will not burn for a while, and a fire that reaches it goes out.", 7d);
}
return (Val)(hit_265);
}
public static Val Tind_40_gust(Val self, Val pl_267, Val f_268) { if ((!J.T(J.M(self, N.here, ref S[902])) || J.T((J.NN(out Val t71, J.Get(J.Get(self, N.G, ref S[903]), N.ray, ref S[904])) ? J.Get(t71, N.riding, ref S[905]) : default(Val))))) { return default(Val);
}
double a_269 = Lib.Atan2(J.Zn(f_268, ref S[906]), J.Xn(f_268, ref S[907]));
_ = J.M(self, N.setWind, ref S[908], Lib.Round((a_269 / (Math.PI / 4d))));
return default(Val);
}
public static Val Tind_40_targets(Val self, Val consider_270, Val wantFire_271, Val wantWater_272) { if (!J.T(J.M(self, N.here, ref S[909]))) { return default(Val);
}
Val G_273 = J.Get(self, N.G, ref S[910]);
Val pl_274 = J.Get(G_273, N.player, ref S[911]);
Val kind_275 = (J.T(wantFire_271) ? (Val)("fire") : (J.T(wantWater_272) ? (Val)("water") : J.Get(J.Get(G_273, N.spells, ref S[912]), N.kind, ref S[913])));
if ((J.Eq(kind_275, (Val)("fire")) || J.Eq(kind_275, (Val)("ember")))) { { Arr t72 = J.It(J.Get(self, N.lamps, ref S[914])); for (int it72 = 0; it72 < t72.n; it72++) { Val l_278 = t72.a[it72];
{ if ((!J.T(J.Get(J.Get(l_278, N.lamp, ref S[915]), N.lit, ref S[916])) && (Math.Abs((J.Yn(J.Get(J.Get(l_278, N.lamp, ref S[922]), N.top, ref S[923]), ref S[924]) - J.Yn(J.Get(pl_274, N.pos, ref S[925]), ref S[926]))) < 6d))) { _ = J.C(consider_270, J.M(J.Get(J.Get(l_278, N.lamp, ref S[927]), N.top, ref S[928]), N.clone, ref S[929]), 0.3d);
}
} } }
{ Arr t73 = J.It(J.Get(self, N.ricks, ref S[930])); for (int it73 = 0; it73 < t73.n; it73++) { Val c_279 = t73.a[it73];
{ if ((J.Eq(J.Get(c_279, N.st, ref S[931]), (Val)(DRY_25)) && (Math.Abs((J.Yn(c_279, ref S[935]) - J.Yn(J.Get(pl_274, N.pos, ref S[936]), ref S[937]))) < 5d))) { _ = J.C(consider_270, J.M(J.M(v3_33, N.set, ref S[938], J.X(c_279, ref S[939]), (J.Yn(c_279, ref S[940]) + 1.6d), J.Z(c_279, ref S[941])), N.clone, ref S[942]), 0.1d);
}
} } }
{ Arr t74 = J.It(J.Get(self, N.thorns, ref S[943])); for (int it74 = 0; it74 < t74.n; it74++) { Val c_280 = t74.a[it74];
{ if ((J.Eq(J.Get(c_280, N.st, ref S[944]), (Val)(DRY_25)) && (Math.Abs((J.Yn(c_280, ref S[948]) - J.Yn(J.Get(pl_274, N.pos, ref S[949]), ref S[950]))) < 5d))) { _ = J.C(consider_270, J.M(J.M(v3_33, N.set, ref S[951], J.X(c_280, ref S[952]), (J.Yn(c_280, ref S[953]) + 1.6d), J.Z(c_280, ref S[954])), N.clone, ref S[955]), 0.05d);
}
} } }
Val f_276 = J.M(pl_274, N.facing, ref S[956]);
Val c_277 = J.M(self, N.nearest, ref S[957], (J.Xn(J.Get(pl_274, N.pos, ref S[958]), ref S[959]) + (J.Xn(f_276, ref S[960]) * 4.5d)), (J.Zn(J.Get(pl_274, N.pos, ref S[961]), ref S[962]) + (J.Zn(f_276, ref S[963]) * 4.5d)));
if (((J.T(c_277) && J.Eq(J.Get(c_277, N.st, ref S[964]), (Val)(DRY_25))) && (Math.Abs((J.Yn(c_277, ref S[968]) - J.Yn(J.Get(pl_274, N.pos, ref S[969]), ref S[970]))) < 2.5d))) { _ = J.C(consider_270, J.M(J.M(v3_33, N.set, ref S[971], J.X(c_277, ref S[972]), (J.Yn(c_277, ref S[973]) + 0.2d), J.Z(c_277, ref S[974])), N.clone, ref S[975]), (-0.45d));
}
}
if ((J.Eq(kind_275, (Val)("water")) || J.Eq(kind_275, (Val)("tide")))) { Val f_281 = J.M(pl_274, N.facing, ref S[976]);
Val best_282 = Val.Null;
double bd_283 = 9d;
{ Arr t75 = J.It(J.Get(self, N.burning, ref S[977])); for (int it75 = 0; it75 < t75.n; it75++) { Val c_284 = t75.a[it75];
{ double dx_285 = (J.Xn(c_284, ref S[978]) - J.Xn(J.Get(pl_274, N.pos, ref S[979]), ref S[980]));
double dz_286 = (J.Zn(c_284, ref S[981]) - J.Zn(J.Get(pl_274, N.pos, ref S[982]), ref S[983]));
double d_287 = Lib.Hypot(dx_285, dz_286);
if (((d_287 < bd_283) && ((((dx_285 * J.Xn(f_281, ref S[986])) + (dz_286 * J.Zn(f_281, ref S[987]))) / (J.T(out double t77, d_287) ? t77 : 1d)) > 0.5d))) { _ = (bd_283 = d_287);
_ = (best_282 = c_284);
}
} } }
if (J.T(best_282)) { _ = J.C(consider_270, J.M(J.M(v3_33, N.set, ref S[988], J.X(best_282, ref S[989]), (J.Yn(best_282, ref S[990]) + 0.3d), J.Z(best_282, ref S[991])), N.clone, ref S[992]), (-0.2d));
}
{ Arr t78 = J.It(J.Get(self, N.bridge, ref S[993])); for (int it78 = 0; it78 < t78.n; it78++) { Val c_288 = t78.a[it78];
{ if (((J.Eq(J.Get(c_288, N.st, ref S[994]), (Val)(DRY_25)) && (Lib.Hypot((J.Xn(c_288, ref S[1001]) - J.Xn(J.Get(pl_274, N.pos, ref S[1002]), ref S[1003])), (J.Zn(c_288, ref S[1004]) - J.Zn(J.Get(pl_274, N.pos, ref S[1005]), ref S[1006]))) < 9d)) && (Math.Abs((J.Yn(c_288, ref S[1010]) - J.Yn(J.Get(pl_274, N.pos, ref S[1011]), ref S[1012]))) < 3d))) { _ = J.C(consider_270, J.M(J.M(v3_33, N.set, ref S[1013], J.X(c_288, ref S[1014]), (J.Yn(c_288, ref S[1015]) + 0.2d), J.Z(c_288, ref S[1016])), N.clone, ref S[1017]), (-0.3d));
break;
}
} } }
}
return default(Val);
}
public static Val Tind_40_solidHit(Val self, Val pos_289) { if (!J.T(J.M(self, N.here, ref S[1018]))) { return (Val)(false);
}
{ Arr t79 = J.It(J.Get(self, N.bridge, ref S[1019])); for (int it79 = 0; it79 < t79.n; it79++) { Val c_290 = t79.a[it79];
{ if (((((J.T(J.Get(J.Get(c_290, N.pf, ref S[1020]), N.solid, ref S[1021])) && (Math.Abs((J.Xn(pos_289, ref S[1024]) - J.Xn(c_290, ref S[1025]))) < 1.4d)) && (Math.Abs((J.Zn(pos_289, ref S[1028]) - J.Zn(c_290, ref S[1029]))) < 1.7d)) && (J.Yn(pos_289, ref S[1032]) < (J.Yn(c_290, ref S[1033]) + 0.3d))) && (J.Yn(pos_289, ref S[1036]) > (J.Yn(c_290, ref S[1037]) - 0.8d)))) { return (Val)(true);
}
} } }
return (Val)(false);
}
public static Val Tind_40_pound(Val self) { return default(Val);
}
public static Val Tind_40_interact(Val self) { return Val.Null;
}
public static Val Tind_40_lights(Val self) { return J.M(J.Get(self, N.lamps, ref S[1038]), N.map, ref S[1039], J.F1((_46, l_291) => J.Get(l_291, N.lamp, ref S[1040])));
}
public static Val Tind_40_restore(Val self) { Val G_292 = default(Val);
Val S_293 = default(Val);
G_292 = J.Get(self, N.G, ref S[1041]);
S_293 = J.Get(J.Get(G_292, N.state, ref S[1042]), N.tind, ref S[1043]);
_ = J.M(J.Get(self, N.lamps, ref S[1044]), N.forEach, ref S[1045], J.F2((_48, l_294, i_295) => { if (J.T(J.GetK(J.Get(S_293, N.lamps, ref S[1046]), i_295))) { _ = J.M(J.Get(l_294, N.lamp, ref S[1047]), N.light, ref S[1048], G_292, true);
}
return default(Val);
}));
_ = J.M(J.Get(self, N.heart, ref S[1049]), N.setProgress, ref S[1050], J.Len(J.M(J.Get(S_293, N.lamps, ref S[1051]), N.filter, ref S[1052], Lib.g_Boolean)));
if (J.T(J.At(J.Get(S_293, N.lamps, ref S[1053]), 2d))) { { Arr t80 = J.It(J.Get(self, N.thorns, ref S[1054])); for (int it80 = 0; it80 < t80.n; it80++) { Val c_296 = t80.a[it80];
{ _ = J.Set(c_296, N.st, ref S[1055], ASH_27);
_ = J.Set(c_296, N.t, ref S[1056], 0d);
_ = J.M(self, N.drawCell, ref S[1057], c_296);
} } }
}
_ = J.M(J.Get(self, N.vanes, ref S[1058]), N.forEach, ref S[1059], J.F1((_49, v_297) => (Val)(J.Set(v_297, N.yaw, ref S[1061], (((-J.N(J.Get(S_293, N.wind, ref S[1060]))) * Math.PI) / 4d)))));
return default(Val);
}
public static Val Tind_40_hud(Val self) { Val bar_298 = J.M(Lib.g_document, N.createElement, ref S[1062], "div");
_ = J.Set(J.Get(bar_298, N.style, ref S[1064]), N.cssText, ref S[1065], "position:absolute;left:0;top:10.5vh;display:none;align-items:center;gap:1vh;font:2.2vh sans-serif;color:#ffe8c8;text-shadow:0 1px 3px #000");
_ = J.Set(bar_298, N.innerHTML, ref S[1066], "<span class=\"warr\" style=\"display:inline-block;font-size:3.4vh;color:#ff9a40\">&#10148;</span><span class=\"wlab\"></span>");
_ = J.M((J.T(out Val t82, J.M(Lib.g_document, N.getElementById, ref S[1067], "hud")) ? t82 : J.Get(Lib.g_document, N.body, ref S[1068])), N.appendChild, ref S[1069], bar_298);
_ = J.Set(self, N.bar, ref S[1070], bar_298);
_ = J.Set(self, N.arr, ref S[1072], J.M(bar_298, N.querySelector, ref S[1071], ".warr"));
_ = J.Set(self, N.lab, ref S[1074], J.M(bar_298, N.querySelector, ref S[1073], ".wlab"));
return default(Val);
}
public static Val Tind_40_update(Val self, Val dt_299) { Val p_305 = default(Val);
Val G_300 = J.Get(self, N.G, ref S[1075]);
_ = J.Set(self, N.t, ref S[1077], J.Add(J.Get(self, N.t, ref S[1076]), dt_299));
_ = J.M(J.Get(self, N.heart, ref S[1078]), N.update, ref S[1079], dt_299, G_300);
{ Arr t83 = J.It(J.Get(self, N.lamps, ref S[1080])); for (int it83 = 0; it83 < t83.n; it83++) { Val l_312 = t83.a[it83];
{ if (J.Is1(out Val t84, J.Get(l_312, N.lamp, ref S[1081])) && J.NN(out Val t85, J.Get(t84, N.update, ref S[1082]))) { _ = J.CS(t85, t84, dt_299, G_300); }
} } }
Val here_301 = J.M(self, N.here, ref S[1083]);
_ = J.Set(J.Get(J.Get(self, N.bar, ref S[1088]), N.style, ref S[1089]), N.display, ref S[1090], (((J.T(here_301) && !J.T(J.Get(G_300, N.cut, ref S[1086]))) && !J.T(J.Get(G_300, N.mapView, ref S[1087]))) ? "flex" : "none"));
if (!J.T(here_301)) { return default(Val);
}
Val S_302 = J.Get(J.Get(G_300, N.state, ref S[1091]), N.tind, ref S[1092]);
Val w_303 = J.M(self, N.windV, ref S[1093]);
Val pl_304 = J.Get(G_300, N.player, ref S[1094]);
p_305 = J.Get(pl_304, N.pos, ref S[1095]);
_ = J.Set(self, N.acc, ref S[1097], J.Add(J.Get(self, N.acc, ref S[1096]), dt_299));
double n_306 = 0d;
while (((J.N(J.Get(self, N.acc, ref S[1099])) >= TICK_20) && (n_306++ < 4d))) { _ = J.Set(self, N.acc, ref S[1101], (J.N(J.Get(self, N.acc, ref S[1100])) - TICK_20));
_ = J.M(self, N.step, ref S[1102]);
}
{ Arr t87 = J.It(J.Get(self, N.burning, ref S[1103])); for (int it87 = 0; it87 < t87.n; it87++) { Val c_313 = t87.a[it87];
{ double k_314 = (Lib.Min(1d, (J.Gn(c_313, N.age, ref S[1104]) / 0.4d)) * Lib.Min(1d, ((J.N(J.Get(J.GetK(KIND_29, J.Get(c_313, N.kind, ref S[1105])), N.burn, ref S[1106])) - J.Gn(c_313, N.age, ref S[1107])) / 0.6d)));
double big_315 = (J.Eq(J.Get(c_313, N.kind, ref S[1108]), (Val)("rick")) ? 2.6d : (J.Eq(J.Get(c_313, N.kind, ref S[1109]), (Val)("thorn")) ? 1.6d : 1d));
double fl_316 = (((0.8d + (Lib.Sin(((J.N(J.Get(self, N.t, ref S[1110])) * 17d) + (J.N(J.Get(c_313, N.i, ref S[1111])) * 1.7d))) * 0.2d)) * k_314) * big_315);
_ = J.M(q4_35, N.setFromAxisAngle, ref S[1112], J.M(v3_33, N.set, ref S[1113], 0d, 1d, 0d), (J.N(J.Get(c_313, N.rnd, ref S[1114])) * 6.283d));
_ = J.M(s3_36, N.set, ref S[1115], fl_316, (fl_316 * (1.1d + (Lib.Sin(J.N(J.Add((Val)((J.N(J.Get(self, N.t, ref S[1116])) * 11d)), J.Get(c_313, N.i, ref S[1117])))) * 0.25d))), fl_316);
_ = J.M(m4_34, N.compose, ref S[1118], J.M(v3_33, N.set, ref S[1119], J.X(c_313, ref S[1120]), J.Y(c_313, ref S[1121]), J.Z(c_313, ref S[1122])), q4_35, s3_36);
_ = J.M(J.Get(self, N.flames, ref S[1123]), N.setMatrixAt, ref S[1124], J.Get(c_313, N.i, ref S[1125]), m4_34);
_ = J.M(s3_36, N.multiplyScalar, ref S[1126], 0.8d);
_ = J.Set(s3_36, N.y, ref S[1128], (J.Yn(s3_36, ref S[1127]) * 1.2d));
_ = J.M(m4_34, N.compose, ref S[1129], v3_33, q4_35, s3_36);
_ = J.M(J.Get(self, N.cores, ref S[1130]), N.setMatrixAt, ref S[1131], J.Get(c_313, N.i, ref S[1132]), m4_34);
} } }
if ((J.T(J.Len(J.Get(self, N.burning, ref S[1133]))) || J.T(J.Get(self, N.flamesDirty, ref S[1134])))) { _ = J.Set(J.Get(J.Get(self, N.flames, ref S[1137]), N.instanceMatrix, ref S[1138]), N.needsUpdate, ref S[1139], true);
_ = J.Set(J.Get(J.Get(self, N.cores, ref S[1142]), N.instanceMatrix, ref S[1143]), N.needsUpdate, ref S[1144], true);
_ = J.Set(self, N.flamesDirty, ref S[1145], false);
}
if (J.T(J.Get(self, N.dirty, ref S[1146]))) { _ = J.Set(J.Get(J.Get(self, N.tufts, ref S[1149]), N.instanceMatrix, ref S[1150]), N.needsUpdate, ref S[1151], true);
if (J.T(J.Get(J.Get(self, N.tufts, ref S[1152]), N.instanceColor, ref S[1153]))) { _ = J.Set(J.Get(J.Get(self, N.tufts, ref S[1156]), N.instanceColor, ref S[1157]), N.needsUpdate, ref S[1158], true);
}
_ = J.Set(self, N.dirty, ref S[1159], false);
}
double nb_307 = J.Len(J.Get(self, N.burning, ref S[1160]));
{ double k_317 = 0d;
for (; (k_317 < Lib.Min(nb_307, 10d)); k_317++) { { if ((Lib.Random() > (J.N(dt_299) * 30d))) { continue;
}
Val c_318 = J.At(J.Get(self, N.burning, ref S[1161]), Math.Floor((Lib.Random() * nb_307)));
_ = M_fx.spawn_19(J.M(v3_33, N.set, ref S[1162], (J.Xn(c_318, ref S[1163]) + ((Lib.Random() - 0.5d) * 2d)), (J.Yn(c_318, ref S[1164]) + 1.2d), (J.Zn(c_318, ref S[1165]) + ((Lib.Random() - 0.5d) * 2d))), J.O(L17, (J.Xn(w_303, ref S[1166]) * 2d), (4d + (Lib.Random() * 4d)), (J.Zn(w_303, ref S[1167]) * 2d)), J.O(L18, ((Lib.Random() < 0.5d) ? 16756800d : 16738848d), 0.8d, 0.4d));
if ((Lib.Random() < 0.5d)) { _ = M_fx.spawn_19(J.M(v3_33, N.set, ref S[1168], J.X(c_318, ref S[1169]), (J.Yn(c_318, ref S[1170]) + 2.5d), J.Z(c_318, ref S[1171])), J.O(L17, (J.Xn(w_303, ref S[1172]) * 4d), 2.2d, (J.Zn(w_303, ref S[1173]) * 4d)), J.O(L19, 10129544d, 2.4d, 0.8d, 0.02d));
}
} } }
Val near_308(Val q_319, double r_320) => (J.T(out Val t92, q_319) ? (Val)((Lib.Hypot((J.Xn(p_305, ref S[1178]) - J.Xn(q_319, ref S[1179])), (J.Zn(p_305, ref S[1180]) - J.Zn(q_319, ref S[1181]))) < r_320)) : t92);
if ((!J.T(J.At(J.Get(S_302, N.lamps, ref S[1182]), 0d)) && J.T(near_308(J.Get(self, N.mesaTop, ref S[1183]), 20d)))) { _ = J.M(G_300, N.hintOnce, ref S[1184], "tind-mesa", "The beacon is up on the mesa. One burning tuft will not lift you that high: bring a whole field of fire to the cliff foot. Turn the wind toward the mesa and light the grass upwind.", 10d);
}
if (((!J.T(J.At(J.Get(S_302, N.lamps, ref S[1185]), 2d)) && !J.Eq(J.Get(J.At(J.Get(self, N.thorns, ref S[1186]), 2d), N.st, ref S[1187]), (Val)(ASH_27))) && J.T(near_308(J.At(J.Get(self, N.thorns, ref S[1188]), 2d), 12d)))) { _ = J.M(G_300, N.hintOnce, ref S[1189], "tind-thorns", "Thorns choke the thatch bridge. Burn them, but mind the wind: fire runs along thatch too. Turn the wind away from the bridge, or soak the bridge first.", 10d);
}
if ((!J.T(J.At(J.Get(S_302, N.lamps, ref S[1190]), 1d)) && J.T(near_308(J.Get(self, N.rickN, ref S[1191]), 10d)))) { _ = J.M(G_300, N.hintOnce, ref S[1192], "tind-rickn", "A hayrick burns long, and its hot air goes very high. Turn the wind north first: a glider rides the wind all the way to the islet.", 10d);
}
if ((J.T(near_308(J.Get(self, N.needleTop, ref S[1193]), 12d)) && !J.T((J.NN(out Val t93, J.Get(J.Get(G_300, N.state, ref S[1194]), N.blossoms, ref S[1195])) ? J.GetK(t93, "tind-needle") : default(Val))))) { _ = J.M(G_300, N.hintOnce, ref S[1196], "tind-needle", "Only a great blaze lifts you this high. Light the grass far upwind, so the wind builds the fire before it reaches the needle.", 10d);
}
Val top_309 = (J.T((J.NN(out Val t94, J.Get(G_300, N.ray, ref S[1197])) ? J.Get(t94, N.riding, ref S[1198]) : default(Val))) ? (Val)(0d) : J.M(self, N.liftTop, ref S[1199], J.X(p_305, ref S[1200]), J.Z(p_305, ref S[1201]), J.Y(p_305, ref S[1202])));
if ((J.T(top_309) && (J.Yn(p_305, ref S[1204]) < J.N(top_309)))) { _ = J.Set(pl_304, N.lift, ref S[1206], Lib.Max(J.N(J.Get(pl_304, N.lift, ref S[1205])), 17d));
if (J.T(J.Get(pl_304, N.grounded, ref S[1207]))) { _ = J.Set(J.Get(pl_304, N.vel, ref S[1209]), N.y, ref S[1210], 9d);
_ = J.Set(pl_304, N.grounded, ref S[1211], false);
_ = J.Set(pl_304, N.standingOn, ref S[1212], Val.Null);
}
_ = J.M(G_300, N.hintOnce, ref S[1213], "tind-lift", "The hot air has you. The bigger the blaze under you, the higher it carries you.", 6d);
}
if ((J.T(J.Get(pl_304, N.grounded, ref S[1214])) || J.T((J.NN(out Val t96, J.Get(G_300, N.ray, ref S[1215])) ? J.Get(t96, N.riding, ref S[1216]) : default(Val))))) { _ = J.Set(self, N.surfT, ref S[1217], 0d);
} else if ((J.T(top_309) && !J.T(J.Get(self, N.fromRick, ref S[1218])))) { _ = J.Set(self, N.surfT, ref S[1220], J.Add((J.T(out Val t97, J.Get(self, N.surfT, ref S[1219])) ? t97 : (Val)(0d)), dt_299));
if ((J.N(J.Get(self, N.surfT, ref S[1222])) >= SURF_T_24)) { _ = J.Set(self, N.surfAt, ref S[1224], J.Get(G_300, N.time, ref S[1223]));
}
}

if (((J.T(J.Get(pl_304, N.gliding, ref S[1225])) && !J.T(J.Get(pl_304, N.grounded, ref S[1226]))) && !J.T(J.Get(G_300, N.cut, ref S[1227])))) { _ = J.Set(p_305, N.x, ref S[1230], (J.Xn(p_305, ref S[1228]) + ((J.Xn(w_303, ref S[1229]) * WINDV_23) * J.N(dt_299))));
_ = J.Set(p_305, N.z, ref S[1233], (J.Zn(p_305, ref S[1231]) + ((J.Zn(w_303, ref S[1232]) * WINDV_23) * J.N(dt_299))));
}
{ Arr t98 = J.It(J.Get(self, N.foes, ref S[1234])); for (int it98 = 0; it98 < t98.n; it98++) { Val g_321 = t98.a[it98];
{ if ((J.T(J.Get(g_321, N.dead, ref S[1235])) || (J.Set(g_321, N.burnT, ref S[1239], ((J.T(out double t100, J.Gn(g_321, N.burnT, ref S[1238])) ? t100 : 0d) - J.N(dt_299))) > 0d))) { continue;
}
Val c_322 = J.M(self, N.burningAt, ref S[1240], J.Get(g_321, N.pos, ref S[1241]), 1.8d);
if (J.T(c_322)) { _ = J.Set(g_321, N.burnT, ref S[1242], 0.8d);
_ = J.M(g_321, N.damage, ref S[1243], 1d, J.M(J.M(v3_33, N.set, ref S[1244], J.X(c_322, ref S[1245]), J.Y(c_322, ref S[1246]), J.Z(c_322, ref S[1247])), N.clone, ref S[1248]), G_300, 6d);
}
} } }
double yaw_310 = (((-J.N(J.Get(S_302, N.wind, ref S[1249]))) * Math.PI) / 4d);
{ Arr t101 = J.It(J.Get(self, N.vanes, ref S[1250])); for (int it101 = 0; it101 < t101.n; it101++) { Val v_323 = t101.a[it101];
{ double d_324 = (yaw_310 - J.Gn(v_323, N.yaw, ref S[1251]));
_ = (d_324 = Lib.Atan2(Lib.Sin(d_324), Lib.Cos(d_324)));
_ = J.Set(v_323, N.yaw, ref S[1253], (J.Gn(v_323, N.yaw, ref S[1252]) + (d_324 * Lib.Min(1d, (J.N(dt_299) * 3d)))));
_ = J.Set(J.Get(J.Get(v_323, N.arm, ref S[1258]), N.rotation, ref S[1259]), N.y, ref S[1260], (J.Gn(v_323, N.yaw, ref S[1256]) + (Lib.Sin((J.N(J.Get(self, N.t, ref S[1257])) * 3d)) * 0.05d)));
} } }
if ((Lib.Random() < (J.N(dt_299) * 8d))) { _ = M_fx.spawn_19(J.M(v3_33, N.set, ref S[1261], ((J.Xn(p_305, ref S[1262]) - (J.Xn(w_303, ref S[1263]) * 14d)) + ((Lib.Random() - 0.5d) * 20d)), ((J.Yn(p_305, ref S[1264]) + 1d) + (Lib.Random() * 5d)), ((J.Zn(p_305, ref S[1265]) - (J.Zn(w_303, ref S[1266]) * 14d)) + ((Lib.Random() - 0.5d) * 20d))), J.O(L17, (J.Xn(w_303, ref S[1267]) * 6d), 0.3d, (J.Zn(w_303, ref S[1268]) * 6d)), J.O(L19, 16773328d, 4d, 0.16d, 0d));
}
Val cam_311 = J.Get(G_300, N.cam, ref S[1269]);
if (J.T(cam_311)) { _ = J.M(v3_33, N.set, ref S[1270], (-Lib.Sin(J.Gn(cam_311, N.yaw, ref S[1271]))), 0d, (-Lib.Cos(J.Gn(cam_311, N.yaw, ref S[1272]))));
double a_325 = Lib.Atan2(((J.Xn(w_303, ref S[1273]) * J.Zn(v3_33, ref S[1274])) - (J.Zn(w_303, ref S[1275]) * J.Xn(v3_33, ref S[1276]))), ((J.Xn(w_303, ref S[1277]) * J.Xn(v3_33, ref S[1278])) + (J.Zn(w_303, ref S[1279]) * J.Zn(v3_33, ref S[1280]))));
_ = J.Set(J.Get(J.Get(self, N.arr, ref S[1284]), N.style, ref S[1285]), N.transform, ref S[1286], string.Concat("rotate(", J.S(J.M((Val)(((((-a_325) * 180d) / Math.PI) - 90d)), N.toFixed, ref S[1283], 0d)), "deg)"));
}
_ = J.Set(J.Get(self, N.lab, ref S[1289]), N.textContent, ref S[1290], string.Concat("Wind: ", J.S(J.GetK(WIND_NAME_31, J.Get(S_302, N.wind, ref S[1288])))));
return default(Val);
}
public static Val windDir_32(Val k_45) => (Val)new Three.Vector3(Lib.Cos(((J.N(k_45) * Math.PI) / 4d)), 0d, Lib.Sin(((J.N(k_45) * Math.PI) / 4d)));
public static double delayFor_39(double a_46) { return ((a_46 >= 0.75d) ? 0.32d : ((a_46 >= 0.25d) ? 0.55d : ((a_46 >= (-0.25d)) ? 1.6d : double.PositiveInfinity)));
}
public static Val G_hint_41(Val G_326) { _ = J.M(G_326, N.hintOnce, ref S[1291], "tind-rick", "A hayrick burns long and its hot air rises very high. Ride it up, then glide with the wind.", 8d);
return default(Val);
}
public static Val mergeAll_42(Val parts0_327) { Val parts_328 = J.M(parts0_327, N.map, ref S[1292], J.F1((_57, g_334) => (J.T(J.Get(g_334, N.index, ref S[1293])) ? J.M(g_334, N.toNonIndexed, ref S[1294]) : g_334)));
Val n_329 = (Val)(0d);
{ Arr t105 = J.It(parts_328); for (int it105 = 0; it105 < t105.n; it105++) { Val g_335 = t105.a[it105];
{ _ = (n_329 = J.Add(n_329, J.Get(J.Get(J.Get(g_335, N.attributes, ref S[1295]), N.position, ref S[1296]), N.count, ref S[1297])));
} } }
Val pos_330 = Lib.New_Float32Array((J.N(n_329) * 3d));
Val nor_331 = Lib.New_Float32Array((J.N(n_329) * 3d));
Val o_332 = (Val)(0d);
{ Arr t106 = J.It(parts_328); for (int it106 = 0; it106 < t106.n; it106++) { Val g_336 = t106.a[it106];
{ _ = J.M(g_336, N.computeVertexNormals, ref S[1298]);
_ = J.M(pos_330, N.set, ref S[1299], J.Get(J.Get(J.Get(g_336, N.attributes, ref S[1300]), N.position, ref S[1301]), N.array, ref S[1302]), (J.N(o_332) * 3d));
_ = J.M(nor_331, N.set, ref S[1303], J.Get(J.Get(J.Get(g_336, N.attributes, ref S[1304]), N.normal, ref S[1305]), N.array, ref S[1306]), (J.N(o_332) * 3d));
_ = (o_332 = J.Add(o_332, J.Get(J.Get(J.Get(g_336, N.attributes, ref S[1307]), N.position, ref S[1308]), N.count, ref S[1309])));
} } }
Val geo_333 = (Val)new Three.BufferGeometry();
_ = J.M(geo_333, N.setAttribute, ref S[1310], "position", (Val)new Three.BufferAttribute(J.M(pos_330, N.slice, ref S[1311], 0d, (J.N(o_332) * 3d)), 3d));
_ = J.M(geo_333, N.setAttribute, ref S[1312], "normal", (Val)new Three.BufferAttribute(J.M(nor_331, N.slice, ref S[1313], 0d, (J.N(o_332) * 3d)), 3d));
return geo_333;
}
public static Val mulberry_43(double seed_337) { return Lib.Quick_dice(seed_337);
}
public static Val strawGeo_44() { Val pos_338 = J.A();
Val nor_339 = J.A();
Val col_340 = J.A();
Val idx_341 = J.A();
{ double k_343 = 0d;
for (; (k_343 < 19d); k_343++) { { double a_344 = (k_343 * 2.4d);
double r_345 = (0.16d + ((0.24d * Math.Sqrt(k_343)) * 0.95d));
double h_346 = (0.95d + (((k_343 * 7d) % 5d) * 0.17d));
double ln_347 = (0.16d + ((k_343 % 3d) * 0.13d));
double f_348 = ((a_344 + 1.2d) + (k_343 * 1.7d));
double w_349 = 0.062d;
double bx_350 = (Lib.Cos(a_344) * r_345);
double bz_351 = (Lib.Sin(a_344) * r_345);
double dx_352 = Lib.Cos(((a_344 * 1.3d) + 0.6d));
double dz_353 = Lib.Sin(((a_344 * 1.3d) + 0.6d));
double sx_354 = (Lib.Cos(f_348) * w_349);
double sz_355 = (Lib.Sin(f_348) * w_349);
double b_356 = (J.Len(pos_338) / 3d);
{ Arr t107 = J.It((Val)J.A0().Add(J.A(0d, 1d, 0.5d)).Add(J.A(0.55d, 0.85d, 0.85d)).Add(J.A((J.T((k_343 % 2d)) ? 0.8d : 1d), (J.T((k_343 % 2d)) ? 1.5d : 0d), 1.05d)).AddAll((J.T((k_343 % 2d)) ? J.A(J.A(1.08d, 0d, 1.2d)) : J.A()))); for (int it107 = 0; it107 < t107.n; it107++) { Val t_357 = J.At(t107.a[it107], 0d);
Val ww_358 = J.At(t107.a[it107], 1d);
Val q_359 = J.At(t107.a[it107], 2d);
{ double l_360 = (((ln_347 * J.N(t_357)) * J.N(t_357)) * 1.7d);
{ Arr t108 = J.It((J.T(ww_358) ? J.A((-1d), 1d) : J.A(0d))); for (int it108 = 0; it108 < t108.n; it108++) { Val s_361 = t108.a[it108];
{ _ = J.M(pos_338, N.push, ref S[1314], ((bx_350 + (dx_352 * l_360)) + ((sx_354 * J.N(ww_358)) * J.N(s_361))), (h_346 * J.N(t_357)), ((bz_351 + (dz_353 * l_360)) + ((sz_355 * J.N(ww_358)) * J.N(s_361))));
_ = J.M(nor_339, N.push, ref S[1315], (dx_352 * 0.3d), 0.92d, (dz_353 * 0.3d));
_ = J.M(col_340, N.push, ref S[1316], q_359, (J.N(q_359) * 0.97d), (J.N(q_359) * 0.86d));
} } }
} } }
_ = J.M(idx_341, N.push, ref S[1317], b_356, (b_356 + 1d), (b_356 + 2d), (b_356 + 1d), (b_356 + 3d), (b_356 + 2d));
if (J.T((k_343 % 2d))) { _ = J.MN(idx_341, N.push, ref S[1318], J.L((b_356 + 2d), (b_356 + 3d), (b_356 + 4d), (b_356 + 3d), (b_356 + 5d), (b_356 + 4d), (b_356 + 4d), (b_356 + 5d), (b_356 + 6d)));
} else { _ = J.M(idx_341, N.push, ref S[1319], (b_356 + 2d), (b_356 + 3d), (b_356 + 4d));
}
} } }
Val g_342 = (Val)new Three.BufferGeometry();
{ Arr t109 = J.It(J.A(J.A("position", pos_338), J.A("normal", nor_339), J.A("color", col_340))); for (int it109 = 0; it109 < t109.n; it109++) { Val n_362 = J.At(t109.a[it109], 0d);
Val d_363 = J.At(t109.a[it109], 1d);
{ _ = J.M(g_342, N.setAttribute, ref S[1320], n_362, (Val)new Three.Float32BufferAttribute(d_363, 3d));
} } }
_ = J.M(g_342, N.setIndex, ref S[1321], (Val)J.A0().AddAll(idx_341).AddAll(J.M(J.M(idx_341, N.slice, ref S[1322]), N.reverse, ref S[1323])));
return g_342;
}
}
}
