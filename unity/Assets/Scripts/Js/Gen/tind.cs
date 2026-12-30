// Written by unity/tools/translate from src/tind.js. Do not edit: change the browser game and run the tool again.
#pragma warning disable
using System;
using Unity.IL2CPP.CompilerServices;

namespace Wisp.Js {
[Il2CppSetOption(Option.NullChecks, false), Il2CppSetOption(Option.ArrayBoundsChecks, false)]
public static class M_tind {
static readonly Site[] S = new Site[1348];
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
static readonly Lit L13 = new Lit(N.j, N.x, N.z, N.d);
static readonly Lit L14 = new Lit(N.color, N.flatShading);
static readonly Lit L15 = new Lit(N.color, N.emissive);
static readonly Lit L16 = new Lit(N.n, N.color, N.speed, N.life, N.size);
static readonly Lit L17 = new Lit(N.n, N.color, N.speed, N.life, N.size, N.up);
static readonly Lit L18 = new Lit(N.x, N.y, N.z);
static readonly Lit L19 = new Lit(N.color, N.life, N.size);
static readonly Lit L20 = new Lit(N.color, N.life, N.size, N.drag);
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
static Arr kept281;
static Arr kept282;
static Arr kept283;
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
{ Arr t11 = (kept281 ??= J.It(J.A((-1d), 1d))); for (int it11 = 0; it11 < t11.n; it11++) { Val e_126 = t11.a[it11];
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
{ Arr t12 = (kept282 ??= J.It(J.A((-4.8d), (-2.4d), 0d, 2.4d, 4.8d))); for (int it12 = 0; it12 < t12.n; it12++) { Val dz_128 = t12.a[it12];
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
{ Arr t13 = (kept283 ??= J.It(J.A((-1d), 1d))); for (int it13 = 0; it13 < t13.n; it13++) { Val e_134 = t13.a[it13];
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
public static Val Tind_40_link(Val self) { Val C_184 = J.Get(self, N.cells, ref S[460]);
double near_185 = (CS_19 * 1.6d);
{ Arr t37 = J.It(C_184); for (int it37 = 0; it37 < t37.n; it37++) { Val a_186 = t37.a[it37];
{ _ = J.Set(a_186, N.nb, ref S[461], J.A());
} } }
{ double i_187 = 0d;
for (; (i_187 < J.Len(C_184)); i_187++) { { Val a_188 = J.At(C_184, i_187);
{ double j_189 = (i_187 + 1d);
for (; (j_189 < J.Len(C_184)); j_189++) { { Val b_190 = J.At(C_184, j_189);
if ((Math.Abs((J.Yn(a_188, ref S[464]) - J.Yn(b_190, ref S[465]))) > 2.6d)) { continue;
}
double dx_191 = (J.Xn(b_190, ref S[466]) - J.Xn(a_188, ref S[467]));
double dz_192 = (J.Zn(b_190, ref S[468]) - J.Zn(a_188, ref S[469]));
if (((Math.Abs(dx_191) > (near_185 + 3d)) || (Math.Abs(dz_192) > (near_185 + 3d)))) { continue;
}
Val ka_193 = J.GetK(KIND_29, J.Get(a_188, N.kind, ref S[470]));
Val kb_194 = J.GetK(KIND_29, J.Get(b_190, N.kind, ref S[471]));
if (((J.T(J.Get(ka_193, N.reach, ref S[472])) || J.T(J.Get(kb_194, N.reach, ref S[473]))) && !J.Eq(J.Get(a_188, N.kind, ref S[474]), J.Get(b_190, N.kind, ref S[475])))) { continue;
}
double d_195 = Lib.Hypot(dx_191, dz_192);
Val reach_196 = (J.T(out Val t38, J.Get(ka_193, N.reach, ref S[476])) ? t38 : (Val)(((near_185 + ((J.Eq(J.Get(a_188, N.kind, ref S[477]), (Val)("rick")) || J.Eq(J.Get(b_190, N.kind, ref S[478]), (Val)("rick"))) ? 2d : 0d)) - ((J.Eq(J.Get(a_188, N.kind, ref S[479]), (Val)("thatch")) && J.Eq(J.Get(b_190, N.kind, ref S[480]), (Val)("thatch"))) ? 0.4d : 0d))));
if (((d_195 > J.N(reach_196)) || (d_195 < 0.01d))) { continue;
}
_ = J.M(J.Get(a_188, N.nb, ref S[481]), N.push, ref S[482], J.O(L13, j_189, (dx_191 / d_195), (dz_192 / d_195), Lib.Max(1d, (d_195 / CS_19))));
_ = J.M(J.Get(b_190, N.nb, ref S[483]), N.push, ref S[484], J.O(L13, i_187, ((-dx_191) / d_195), ((-dz_192) / d_195), Lib.Max(1d, (d_195 / CS_19))));
} } }
} } }
return default(Val);
}
public static Val Tind_40_nearest(Val self, Val x_197, Val z_198, Val p19_2) { Val r_199 = J.Def(p19_2) ? p19_2 : (Val)(CS_19);
Val isl_200 = J.Get(self, N.isl, ref S[485]);
double ix_201 = Lib.Round(((J.N(x_197) - J.Gn(isl_200, N.cx, ref S[486])) / CS_19));
double iz_202 = Lib.Round(((J.N(z_198) - J.N(J.Get(isl_200, N.cz, ref S[487]))) / CS_19));
Val best_203 = Val.Null;
Val bd_204 = r_199;
{ double a_205 = (-1d);
for (; (a_205 <= 1d); a_205++) { { { double b_206 = (-1d);
for (; (b_206 <= 1d); b_206++) { { Val i_207 = J.M(J.Get(self, N.grid, ref S[488]), N.get, ref S[489], ((((ix_201 + a_205) * 1000d) + iz_202) + b_206));
if (J.Eq(i_207, default(Val))) { continue;
}
Val c_208 = J.GetK(J.Get(self, N.cells, ref S[490]), i_207);
double d_209 = Lib.Hypot((J.Xn(c_208, ref S[491]) - J.N(x_197)), (J.Zn(c_208, ref S[492]) - J.N(z_198)));
if ((d_209 < J.N(bd_204))) { _ = (bd_204 = (Val)(d_209));
_ = (best_203 = c_208);
}
} } }
} } }
return best_203;
}
public static Val Tind_40_drawTuft(Val self, Val c_210) { if (J.Eq(J.Get(c_210, N.ti, ref S[493]), default(Val))) { return default(Val);
}
double k_211 = (J.Eq(J.Get(c_210, N.st, ref S[494]), (Val)(ASH_27)) ? Lib.Max(0.18d, Lib.Min(1d, (J.N(J.Get(c_210, N.t, ref S[495])) / REGROW_22))) : 1d);
Val sc_212 = J.Get(c_210, N.@base, ref S[496]);
_ = J.M(q4_35, N.setFromAxisAngle, ref S[497], J.M(v3_33, N.set, ref S[498], 0d, 1d, 0d), (J.N(J.Get(c_210, N.rnd, ref S[499])) * 6.283d));
_ = J.M(s3_36, N.set, ref S[500], sc_212, (J.N(sc_212) * (J.Eq(J.Get(c_210, N.st, ref S[501]), (Val)(ASH_27)) ? (Lib.Min(0.22d, (k_211 * 0.6d)) + ((k_211 >= 1d) ? 1d : 0d)) : (J.Eq(J.Get(c_210, N.st, ref S[502]), (Val)(WET_28)) ? 0.9d : 1d))), sc_212);
_ = J.M(m4_34, N.compose, ref S[503], J.M(v3_33, N.set, ref S[504], J.X(c_210, ref S[505]), (J.Yn(c_210, ref S[506]) - 0.05d), J.Z(c_210, ref S[507])), q4_35, s3_36);
_ = J.M(J.Get(self, N.tufts, ref S[508]), N.setMatrixAt, ref S[509], J.Get(c_210, N.ti, ref S[510]), m4_34);
if (J.Eq(J.Get(c_210, N.st, ref S[511]), (Val)(ASH_27))) { _ = J.M(col_37, N.copy, ref S[512], J.Get(COL_38, N.ash, ref S[513]));
} else if (J.Eq(J.Get(c_210, N.st, ref S[514]), (Val)(WET_28))) { _ = J.M(col_37, N.copy, ref S[515], J.Get(COL_38, N.wet, ref S[516]));
} else if (J.Eq(J.Get(c_210, N.st, ref S[517]), (Val)(BURN_26))) { _ = J.M(col_37, N.setHex, ref S[518], 9058840d);
} else { _ = J.M(J.M(col_37, N.copy, ref S[519], J.Get(COL_38, N.dry, ref S[520])), N.lerp, ref S[521], J.Get(COL_38, N.dry2, ref S[522]), J.Get(c_210, N.rnd, ref S[523]));
}


_ = J.M(J.Get(self, N.tufts, ref S[524]), N.setColorAt, ref S[525], J.Get(c_210, N.ti, ref S[526]), col_37);
_ = J.Set(self, N.dirty, ref S[527], true);
return default(Val);
}
public static Val Tind_40_drawCell(Val self, Val c_213) { if (!J.Eq(J.Get(c_213, N.ti, ref S[528]), default(Val))) { return J.M(self, N.drawTuft, ref S[529], c_213);
}
if ((((J.Eq(J.Get(c_213, N.kind, ref S[530]), (Val)("thatch")) || J.Eq(J.Get(c_213, N.kind, ref S[531]), (Val)("fuse"))) || J.Eq(J.Get(c_213, N.kind, ref S[532]), (Val)("straw"))) && J.T(J.Get(c_213, N.mesh, ref S[533])))) { _ = J.Set(J.Get(c_213, N.mesh, ref S[536]), N.visible, ref S[537], !J.Eq(J.Get(c_213, N.st, ref S[535]), (Val)(ASH_27)));
_ = J.Set(J.Get(c_213, N.mesh, ref S[555]), N.material, ref S[556], (J.Eq(J.Get(c_213, N.st, ref S[539]), (Val)(WET_28)) ? (J.T(out Val t41, J.Get(self, N.wetThatch, ref S[540])) ? t41 : J.Set(self, N.wetThatch, ref S[541], M_shaders.patchLit_16((Val)new Three.MeshLambertMaterial(J.O(L14, 6978112d, true))))) : (J.Eq(J.Get(c_213, N.st, ref S[542]), (Val)(BURN_26)) ? (J.T(out Val t42, J.Get(self, N.burnThatch, ref S[543])) ? t42 : J.Set(self, N.burnThatch, ref S[544], (Val)new Three.MeshLambertMaterial(J.O(L15, 6957584d, 4198400d)))) : (J.T(out Val t43, J.Get(J.Get(J.Get(c_213, N.mesh, ref S[545]), N.userData, ref S[546]), N.m0, ref S[547])) ? t43 : J.Set(J.Get(J.Get(c_213, N.mesh, ref S[552]), N.userData, ref S[553]), N.m0, ref S[554], J.Get(J.Get(c_213, N.mesh, ref S[550]), N.material, ref S[551]))))));
if (J.T(J.Get(c_213, N.pf, ref S[557]))) { _ = J.Set(J.Get(c_213, N.pf, ref S[560]), N.solid, ref S[561], !J.Eq(J.Get(c_213, N.st, ref S[559]), (Val)(ASH_27)));
}
}
if (J.Eq(J.Get(c_213, N.kind, ref S[562]), (Val)("thorn"))) { _ = J.Set(J.Get(c_213, N.mesh, ref S[565]), N.visible, ref S[566], !J.Eq(J.Get(c_213, N.st, ref S[564]), (Val)(ASH_27)));
_ = J.Set(J.Get(c_213, N.col, ref S[570]), N.top, ref S[571], (J.Eq(J.Get(c_213, N.st, ref S[568]), (Val)(ASH_27)) ? (-1000000000d) : (J.Yn(c_213, ref S[569]) + 7d)));
}
if (J.Eq(J.Get(c_213, N.kind, ref S[572]), (Val)("rick"))) { _ = J.Set(J.Get(c_213, N.mesh, ref S[575]), N.visible, ref S[576], !J.Eq(J.Get(c_213, N.st, ref S[574]), (Val)(ASH_27)));
_ = J.Set(J.Get(c_213, N.col, ref S[580]), N.top, ref S[581], (J.Eq(J.Get(c_213, N.st, ref S[578]), (Val)(ASH_27)) ? (-1000000000d) : (J.Yn(c_213, ref S[579]) + 4.6d)));
}
return default(Val);
}
public static Val Tind_40_get_wind(Val self) { return J.Get(J.Get(J.Get(J.Get(self, N.G, ref S[582]), N.state, ref S[583]), N.tind, ref S[584]), N.wind, ref S[585]);
}
public static Val Tind_40_windV(Val self) { return windDir_32(J.Get(self, N.wind, ref S[586]));
}
public static Val Tind_40_blocked(Val self, Val c_214) { { Arr t50 = J.It(J.Get(self, N.pillars, ref S[587])); for (int it50 = 0; it50 < t50.n; it50++) { Val p_215 = t50.a[it50];
{ if ((Lib.Hypot((J.Xn(c_214, ref S[593]) - J.Xn(p_215, ref S[594])), (J.Zn(c_214, ref S[595]) - J.Zn(p_215, ref S[596]))) < (J.Gn(p_215, N.r, ref S[597]) + 1.1d))) { return (Val)(true);
}
} } }
return (Val)(false);
}
public static Val Tind_40_ignite(Val self, Val c_216, Val quiet_217) { if ((!J.Eq(J.Get(c_216, N.st, ref S[598]), (Val)(DRY_25)) || J.T(J.M(self, N.blocked, ref S[599], c_216)))) { return (Val)(false);
}
_ = J.Set(c_216, N.st, ref S[600], BURN_26);
_ = J.Set(c_216, N.age, ref S[601], 0d);
_ = J.M(J.Get(self, N.burning, ref S[602]), N.push, ref S[603], c_216);
_ = J.M(self, N.drawCell, ref S[604], c_216);
if ((!J.T(quiet_217) && ((J.N(J.Get(J.Get(self, N.G, ref S[608]), N.time, ref S[609])) - J.N((J.T(out Val t52, J.Get(self, N.crackT, ref S[610])) ? t52 : (Val)(0d)))) > 0.4d))) { _ = J.Set(self, N.crackT, ref S[613], J.Get(J.Get(self, N.G, ref S[611]), N.time, ref S[612]));
_ = M_audio.sfx_20((Val)("brazier"), 0.5d);
}
{ Arr t53 = J.It(J.Get(self, N.onBurn, ref S[614])); for (int it53 = 0; it53 < t53.n; it53++) { Val f_218 = t53.a[it53];
{ _ = J.C(f_218, c_216);
} } }
return (Val)(true);
}
public static Val Tind_40_wet(Val self, Val c_219) { if (J.Eq(J.Get(c_219, N.st, ref S[615]), (Val)(ASH_27))) { return (Val)(false);
}
Val was_220 = J.Get(c_219, N.st, ref S[616]);
if (J.Eq(was_220, (Val)(BURN_26))) { _ = J.M(J.Get(self, N.burning, ref S[617]), N.splice, ref S[618], J.M(J.Get(self, N.burning, ref S[619]), N.indexOf, ref S[620], c_219), 1d);
}
_ = J.Set(c_219, N.st, ref S[621], WET_28);
_ = J.Set(c_219, N.t, ref S[622], WET_T_21);
if (!J.T(J.M(J.Get(self, N.timed, ref S[623]), N.includes, ref S[624], c_219))) { _ = J.M(J.Get(self, N.timed, ref S[625]), N.push, ref S[626], c_219);
}
_ = J.M(self, N.drawCell, ref S[627], c_219);
_ = J.M(self, N.hideFlame, ref S[628], c_219);
return (Val)((J.Eq(was_220, (Val)(BURN_26)) || J.Eq(was_220, (Val)(DRY_25))));
}
public static Val Tind_40_hideFlame(Val self, Val c_221) { _ = J.M(m4_34, N.makeScale, ref S[629], 0d, 0d, 0d);
_ = J.M(J.Get(self, N.flames, ref S[630]), N.setMatrixAt, ref S[631], J.Get(c_221, N.i, ref S[632]), m4_34);
_ = J.M(J.Get(self, N.cores, ref S[633]), N.setMatrixAt, ref S[634], J.Get(c_221, N.i, ref S[635]), m4_34);
_ = J.Set(self, N.flamesDirty, ref S[636], true);
return default(Val);
}
public static Val Tind_40_step(Val self) { Val w_222 = J.M(self, N.windV, ref S[637]);
Val out_223 = J.A();
_ = J.Set(self, N.pillars, ref S[652], J.M((J.T(out Val t55, (J.NN(out Val t56, J.Get(J.Get(self, N.G, ref S[638]), N.spells, ref S[639])) ? J.Get(t56, N.pillars, ref S[640]) : default(Val))) ? t55 : J.A()), N.filter, ref S[641], J.F1((_29, p_224) => (Val)(((J.Gn(p_224, N.life, ref S[643]) > 0d) && (Math.Abs(((J.N(J.Get(p_224, N.@base, ref S[648])) - J.Gn(J.Get(self, N.isl, ref S[649]), N.cy, ref S[650])) - J.N(J.Get(M_world.TF_91, N.@base, ref S[651])))) < 30d))))));
{ double k_225 = (J.Len(J.Get(self, N.burning, ref S[653])) - 1d);
for (; (k_225 >= 0d); k_225--) { { Val c_226 = J.At(J.Get(self, N.burning, ref S[654]), k_225);
_ = J.Set(c_226, N.age, ref S[656], (J.Gn(c_226, N.age, ref S[655]) + TICK_20));
if ((J.T(J.M(self, N.blocked, ref S[657], c_226)) || (J.Gn(c_226, N.age, ref S[661]) >= J.N(J.Get(J.GetK(KIND_29, J.Get(c_226, N.kind, ref S[662])), N.burn, ref S[663]))))) { _ = J.M(J.Get(self, N.burning, ref S[664]), N.splice, ref S[665], k_225, 1d);
_ = J.Set(c_226, N.st, ref S[666], ASH_27);
_ = J.Set(c_226, N.t, ref S[667], 0d);
_ = J.M(J.Get(self, N.timed, ref S[668]), N.push, ref S[669], c_226);
_ = J.M(self, N.drawCell, ref S[670], c_226);
_ = J.M(self, N.hideFlame, ref S[671], c_226);
continue;
}
{ Arr t58 = J.It(J.Get(c_226, N.nb, ref S[672])); for (int it58 = 0; it58 < t58.n; it58++) { Val n_227 = t58.a[it58];
{ Val o_228 = J.GetK(J.Get(self, N.cells, ref S[673]), J.Get(n_227, N.j, ref S[674]));
if (!J.Eq(J.Get(o_228, N.st, ref S[675]), (Val)(DRY_25))) { continue;
}
if ((J.Gn(c_226, N.age, ref S[684]) >= ((delayFor_39(((J.Xn(n_227, ref S[685]) * J.Xn(w_222, ref S[686])) + (J.Zn(n_227, ref S[687]) * J.Zn(w_222, ref S[688])))) * J.N(J.Get(n_227, N.d, ref S[689]))) * J.N((J.T(out Val t60, J.Get(J.GetK(KIND_29, J.Get(c_226, N.kind, ref S[690])), N.slow, ref S[691])) ? t60 : (Val)(1d)))))) { _ = J.M(out_223, N.push, ref S[692], o_228);
}
} } }
} } }
{ Arr t61 = J.It(out_223); for (int it61 = 0; it61 < t61.n; it61++) { Val o_229 = t61.a[it61];
{ _ = J.M(self, N.ignite, ref S[693], o_229, true);
} } }
{ double k_230 = (J.Len(J.Get(self, N.timed, ref S[694])) - 1d);
for (; (k_230 >= 0d); k_230--) { { Val c_231 = J.At(J.Get(self, N.timed, ref S[695]), k_230);
if (J.Eq(J.Get(c_231, N.st, ref S[696]), (Val)(WET_28))) { _ = J.Set(c_231, N.t, ref S[698], (J.N(J.Get(c_231, N.t, ref S[697])) - TICK_20));
if ((J.N(J.Get(c_231, N.t, ref S[700])) <= 0d)) { _ = J.Set(c_231, N.st, ref S[701], DRY_25);
_ = J.M(J.Get(self, N.timed, ref S[702]), N.splice, ref S[703], k_230, 1d);
_ = J.M(self, N.drawCell, ref S[704], c_231);
}
} else if (J.Eq(J.Get(c_231, N.st, ref S[705]), (Val)(ASH_27))) { if ((J.Eq(J.Get(c_231, N.kind, ref S[706]), (Val)("thorn")) && J.T(J.At(J.Get(J.Get(J.Get(J.Get(self, N.G, ref S[707]), N.state, ref S[708]), N.tind, ref S[709]), N.lamps, ref S[710]), 2d)))) { continue;
}
_ = J.Set(c_231, N.t, ref S[712], J.Add(J.Get(c_231, N.t, ref S[711]), (Val)(TICK_20)));
double rg_232 = J.Gn(J.GetK(KIND_29, J.Get(c_231, N.kind, ref S[713])), N.regrow, ref S[714]);
if ((!J.Eq(J.Get(c_231, N.ti, ref S[715]), default(Val)) && (Math.Floor((J.N(J.Get(c_231, N.t, ref S[716])) / 4d)) != Math.Floor(((J.N(J.Get(c_231, N.t, ref S[717])) - TICK_20) / 4d))))) { _ = J.M(self, N.drawCell, ref S[718], c_231);
}
if (((J.N(J.Get(c_231, N.t, ref S[720])) >= rg_232) && !J.T(J.M(self, N.underPlayer, ref S[721], c_231)))) { _ = J.Set(c_231, N.st, ref S[722], DRY_25);
_ = J.M(J.Get(self, N.timed, ref S[723]), N.splice, ref S[724], k_230, 1d);
_ = J.M(self, N.drawCell, ref S[725], c_231);
if (!J.Eq(J.Get(c_231, N.kind, ref S[726]), (Val)("grass"))) { _ = M_fx.burst_22(J.M(v3_33, N.set, ref S[727], J.X(c_231, ref S[728]), (J.Yn(c_231, ref S[729]) + 1d), J.Z(c_231, ref S[730])), J.O(L16, 14d, 14202976d, 2d, 0.6d, 0.4d));
}
}
} else { _ = J.M(J.Get(self, N.timed, ref S[731]), N.splice, ref S[732], k_230, 1d);
}

} } }
return default(Val);
}
public static Val Tind_40_underPlayer(Val self, Val c_233) { Val p_234 = J.Get(J.Get(J.Get(self, N.G, ref S[733]), N.player, ref S[734]), N.pos, ref S[735]);
return (Val)(((Lib.Hypot((J.Xn(p_234, ref S[740]) - J.Xn(c_233, ref S[741])), (J.Zn(p_234, ref S[742]) - J.Zn(c_233, ref S[743]))) < 2.6d) && (Math.Abs((J.Yn(p_234, ref S[746]) - J.Yn(c_233, ref S[747]))) < 3d)));
}
public static Val Tind_40_liftTop(Val self, Val x_235, Val z_236, Val y_237) { double n_238 = 0d;
double near_239 = double.PositiveInfinity;
Val rick_240 = Val.Null;
Val nc_241 = Val.Null;
{ Arr t63 = J.It(J.Get(self, N.lifts, ref S[748])); for (int it63 = 0; it63 < t63.n; it63++) { Val L_242 = t63.a[it63];
{ if ((((J.T(J.M(L_242, N.on, ref S[749])) && (Lib.Hypot((J.N(x_235) - J.Xn(L_242, ref S[753])), (J.N(z_236) - J.Zn(L_242, ref S[754]))) < J.Gn(L_242, N.r, ref S[755]))) && (J.N(y_237) > (J.Gn(L_242, N.y0, ref S[757]) - 0.5d))) && J.Lt(y_237, J.Add(J.Get(L_242, N.top, ref S[759]), (Val)(2d))))) { _ = J.Set(self, N.fromRick, ref S[760], true);
return J.Get(L_242, N.top, ref S[761]);
}
} } }
{ Arr t64 = J.It(J.Get(self, N.burning, ref S[762])); for (int it64 = 0; it64 < t64.n; it64++) { Val c_243 = t64.a[it64];
{ if ((((Math.Abs((J.Yn(c_243, ref S[764]) - J.N(y_237))) > 40d) || J.T(J.Get(J.GetK(KIND_29, J.Get(c_243, N.kind, ref S[765])), N.noLift, ref S[766]))) || (J.Yn(c_243, ref S[768]) > J.N(J.Add(y_237, (Val)(1.5d)))))) { continue;
}
double d_244 = Lib.Hypot((J.Xn(c_243, ref S[769]) - J.N(x_235)), (J.Zn(c_243, ref S[770]) - J.N(z_236)));
if ((J.Eq(J.Get(c_243, N.kind, ref S[771]), (Val)("rick")) && (d_244 < 3.4d))) { _ = (rick_240 = c_243);
}
if ((d_244 < 7d)) { n_238++;
}
if ((d_244 < near_239)) { _ = (near_239 = d_244);
_ = (nc_241 = c_243);
}
} } }
_ = J.Set(self, N.fromRick, ref S[772], !!J.T(rick_240));
if (J.T(rick_240)) { return (Val)((J.Yn(rick_240, ref S[773]) + 30d));
}
if ((near_239 > 3d)) { return (Val)(0d);
}
return (Val)((J.Yn(nc_241, ref S[774]) + Lib.Min(34d, (5d + (1.8d * n_238)))));
}
public static Val Tind_40_smokes(Val self, Val pos_245, Val p32_1) { Val R_246 = J.Def(p32_1) ? p32_1 : (Val)(9d);
Val w_247 = J.M(self, N.windV, ref S[775]);
{ Arr t65 = J.It(J.Get(self, N.burning, ref S[776])); for (int it65 = 0; it65 < t65.n; it65++) { Val c_248 = t65.a[it65];
{ double dx_249 = (J.Xn(pos_245, ref S[777]) - J.Xn(c_248, ref S[778]));
double dz_250 = (J.Zn(pos_245, ref S[779]) - J.Zn(c_248, ref S[780]));
double d_251 = Lib.Hypot(dx_249, dz_250);
if (((((d_251 < J.N(R_246)) && (d_251 > 0.5d)) && ((((dx_249 * J.Xn(w_247, ref S[783])) + (dz_250 * J.Zn(w_247, ref S[784]))) / d_251) > 0.6d)) && (Math.Abs((J.Yn(pos_245, ref S[787]) - J.Yn(c_248, ref S[788]))) < 5d))) { return (Val)(true);
}
} } }
return (Val)(false);
}
public static Val Tind_40_burningAt(Val self, Val pos_252, Val p33_1) { Val r_253 = J.Def(p33_1) ? p33_1 : (Val)(1.8d);
{ Arr t66 = J.It(J.Get(self, N.burning, ref S[789])); for (int it66 = 0; it66 < t66.n; it66++) { Val c_254 = t66.a[it66];
{ if (((Lib.Hypot((J.Xn(c_254, ref S[794]) - J.Xn(pos_252, ref S[795])), (J.Zn(c_254, ref S[796]) - J.Zn(pos_252, ref S[797]))) < J.N(r_253)) && (Math.Abs((J.Yn(c_254, ref S[800]) - J.Yn(pos_252, ref S[801]))) < 3d))) { return c_254;
}
} } }
return Val.Null;
}
public static Val Tind_40_igniteAt(Val self, Val pos_255, Val r_256) { bool hit_257 = false;
{ Arr t67 = J.It(J.Get(self, N.cells, ref S[802])); for (int it67 = 0; it67 < t67.n; it67++) { Val c_258 = t67.a[it67];
{ if (((J.Eq(J.Get(c_258, N.st, ref S[803]), (Val)(DRY_25)) && (Lib.Hypot((J.Xn(c_258, ref S[808]) - J.Xn(pos_255, ref S[809])), (J.Zn(c_258, ref S[810]) - J.Zn(pos_255, ref S[811]))) < J.N(r_256))) && (Math.Abs((J.Yn(c_258, ref S[814]) - J.Yn(pos_255, ref S[815]))) < 3d))) { if (J.T(J.M(self, N.ignite, ref S[816], c_258))) { _ = (hit_257 = true);
}
}
} } }
return (Val)(hit_257);
}
public static Val Tind_40_setWind(Val self, Val k_259, Val quiet_260) { Val G_261 = J.Get(self, N.G, ref S[817]);
Val S_262 = J.Get(J.Get(G_261, N.state, ref S[818]), N.tind, ref S[819]);
_ = (k_259 = (Val)((((J.N(k_259) % 8d) + 8d) % 8d)));
if ((J.Eq(J.Get(S_262, N.wind, ref S[820]), k_259) && !J.T(quiet_260))) { _ = J.M(J.Get(G_261, N.ui, ref S[821]), N.hint, ref S[822], string.Concat("The wind blows ", J.S(J.GetK(WIND_NAME_31, k_259))), 1.5d);
return default(Val);
}
_ = J.Set(S_262, N.wind, ref S[823], k_259);
if (J.T(quiet_260)) { return default(Val);
}
_ = M_audio.sfx_20((Val)("windmill"), default(Val));
_ = J.M(J.Get(G_261, N.ui, ref S[824]), N.hint, ref S[825], string.Concat("The wind turns: it blows ", J.S(J.GetK(WIND_NAME_31, k_259)), " now"), 2.5d);
_ = J.M(G_261, N.hintOnce, ref S[826], "tind-wind", "A gust turns the wind on Tinderfell to the way you face. Fire runs fast with the wind, slowly across it, and never against it. The weathervanes show it.", 9d);
_ = J.M(G_261, N.save, ref S[827]);
return default(Val);
}
public static Val Tind_40_lightLamp(Val self, Val i_263) { Val G_264 = J.Get(self, N.G, ref S[828]);
Val S_265 = J.Get(J.Get(G_264, N.state, ref S[829]), N.tind, ref S[830]);
Val l_266 = J.GetK(J.Get(self, N.lamps, ref S[831]), i_263);
if ((!J.T(l_266) || J.T(J.GetK(J.Get(S_265, N.lamps, ref S[832]), i_263)))) { return default(Val);
}
_ = J.SetK(J.Get(S_265, N.lamps, ref S[834]), i_263, 1d);
_ = J.M(J.Get(l_266, N.lamp, ref S[835]), N.light, ref S[836], G_264, true);
_ = M_audio.sfx_20((Val)("brazier"), default(Val));
_ = M_fx.burst_22(J.Get(J.Get(l_266, N.lamp, ref S[837]), N.top, ref S[838]), J.O(L17, 60d, 16756832d, 8d, 1.1d, 0.5d, 3d));
double n_267 = J.Len(J.M(J.Get(S_265, N.lamps, ref S[839]), N.filter, ref S[840], Lib.g_Boolean));
_ = J.M(J.Get(self, N.heart, ref S[841]), N.setProgress, ref S[842], n_267);
_ = M_audio.sfx_20((Val)("heart"), default(Val));
_ = M_input.rumble_8(0.8d, 0.6d, 300d);
if ((n_267 < 3d)) { _ = J.M(J.Get(G_264, N.ui, ref S[843]), N.banner, ref S[844], "a beacon burns", string.Concat(J.S(n_267), " of 3"), "Its light finds the heart");
_ = J.M(J.Get(G_264, N.ui, ref S[845]), N.objective, ref S[846], string.Concat("Light the three beacons of Tinderfell &nbsp; ", J.S(n_267), " / 3"), 9d);
} else { _ = J.M(J.Get(G_264, N.ui, ref S[847]), N.banner, ref S[848], "all three burn", "The Tinder Heart stirs", "Go to the heart");
_ = J.M(J.Get(G_264, N.ui, ref S[849]), N.objective, ref S[850], "Wake the Tinder Heart", 14d);
}
_ = J.M(G_264, N.save, ref S[851]);
return default(Val);
}
public static Val Tind_40_here(Val self) { return (Val)(J.Eq(J.Get(J.Get(self, N.G, ref S[852]), N.level, ref S[853]), (Val)("tind")));
}
public static Val Tind_40_fireAt(Val self, Val pos_268, Val r_269) { if (!J.T(J.M(self, N.here, ref S[854]))) { return (Val)(false);
}
bool hit_270 = false;
{ Arr t69 = J.It(J.Get(self, N.lamps, ref S[855])); for (int it69 = 0; it69 < t69.n; it69++) { Val l_271 = t69.a[it69];
{ if ((!J.T(J.Get(J.Get(l_271, N.lamp, ref S[856]), N.lit, ref S[857])) && (J.N(J.M(J.Get(J.Get(l_271, N.lamp, ref S[861]), N.top, ref S[862]), N.distanceTo, ref S[863], pos_268)) < J.N(J.Add(r_269, (Val)(1.2d)))))) { _ = J.M(self, N.lightLamp, ref S[864], J.Get(l_271, N.i, ref S[865]));
return (Val)(true);
}
} } }
{ Arr t70 = J.It(J.Get(self, N.ricks, ref S[866])); for (int it70 = 0; it70 < t70.n; it70++) { Val c_272 = t70.a[it70];
{ if ((((J.Eq(J.Get(c_272, N.st, ref S[867]), (Val)(DRY_25)) && (Lib.Hypot((J.Xn(c_272, ref S[872]) - J.Xn(pos_268, ref S[873])), (J.Zn(c_272, ref S[874]) - J.Zn(pos_268, ref S[875]))) < J.N(J.Add(r_269, (Val)(2.6d))))) && (J.Yn(pos_268, ref S[878]) > (J.Yn(c_272, ref S[879]) - 0.5d))) && (J.Yn(pos_268, ref S[882]) < (J.Yn(c_272, ref S[883]) + 5.5d)))) { _ = J.M(self, N.ignite, ref S[884], c_272);
_ = G_hint_41(J.Get(self, N.G, ref S[885]));
return (Val)(true);
}
} } }
{ Arr t71 = J.It(J.Get(self, N.cells, ref S[886])); for (int it71 = 0; it71 < t71.n; it71++) { Val c_273 = t71.a[it71];
{ if (((!J.Eq(J.Get(c_273, N.st, ref S[887]), (Val)(DRY_25)) || J.Eq(J.Get(c_273, N.kind, ref S[888]), (Val)("rick"))) || J.T(J.Get(c_273, N.noLight, ref S[889])))) { continue;
}
double d_274 = Lib.Hypot((J.Xn(c_273, ref S[890]) - J.Xn(pos_268, ref S[891])), (J.Zn(c_273, ref S[892]) - J.Zn(pos_268, ref S[893])));
double dy_275 = (J.Yn(pos_268, ref S[894]) - J.Yn(c_273, ref S[895]));
if (((d_274 < J.N(J.Add(r_269, (Val)((J.Eq(J.Get(c_273, N.kind, ref S[897]), (Val)("thorn")) ? 2d : 1.6d))))) && (J.Eq(J.Get(c_273, N.kind, ref S[898]), (Val)("thorn")) ? (Math.Abs((dy_275 - 1.6d)) < 3d) : ((dy_275 < 0.3d) && (dy_275 > (-1.2d)))))) { if (J.T(J.M(self, N.ignite, ref S[899], c_273))) { _ = (hit_270 = true);
}
}
} } }
if (hit_270) { _ = J.M(J.Get(self, N.G, ref S[900]), N.hintOnce, ref S[901], "tind-fire", "The grass is alight, and the fire runs with the wind. Over burning grass the hot air lifts you: the more of it alight, the higher.", 9d);
}
return (Val)(hit_270);
}
public static Val Tind_40_waterAt(Val self, Val pos_276, Val r_277) { if (!J.T(J.M(self, N.here, ref S[902]))) { return (Val)(false);
}
bool hit_278 = false;
{ Arr t72 = J.It(J.Get(self, N.cells, ref S[903])); for (int it72 = 0; it72 < t72.n; it72++) { Val c_279 = t72.a[it72];
{ if ((((!J.Eq(J.Get(c_279, N.st, ref S[904]), (Val)(ASH_27)) && !J.Eq(J.Get(c_279, N.kind, ref S[905]), (Val)("thorn"))) && (Lib.Hypot((J.Xn(c_279, ref S[910]) - J.Xn(pos_276, ref S[911])), (J.Zn(c_279, ref S[912]) - J.Zn(pos_276, ref S[913]))) < J.N(J.Add(r_277, (Val)(2.6d))))) && (Math.Abs((J.Yn(c_279, ref S[916]) - J.Yn(pos_276, ref S[917]))) < 3d))) { if (J.Eq(J.Get(c_279, N.st, ref S[918]), (Val)(BURN_26))) { _ = M_fx.burst_22(J.M(v3_33, N.set, ref S[919], J.X(c_279, ref S[920]), (J.Yn(c_279, ref S[921]) + 1d), J.Z(c_279, ref S[922])), J.O(L17, 10d, 13162728d, 3d, 0.6d, 0.45d, 1d));
}
if (J.T(J.M(self, N.wet, ref S[923], c_279))) { _ = (hit_278 = true);
}
}
} } }
if (hit_278) { _ = M_audio.sfx_20((Val)("splash"), 0.6d);
_ = J.M(J.Get(self, N.G, ref S[924]), N.hintOnce, ref S[925], "tind-wet", "Wet grass will not burn for a while, and a fire that reaches it goes out.", 7d);
}
return (Val)(hit_278);
}
public static Val Tind_40_gust(Val self, Val pl_280, Val f_281) { if ((!J.T(J.M(self, N.here, ref S[926])) || J.T((J.NN(out Val t73, J.Get(J.Get(self, N.G, ref S[927]), N.ray, ref S[928])) ? J.Get(t73, N.riding, ref S[929]) : default(Val))))) { return default(Val);
}
double a_282 = Lib.Atan2(J.Zn(f_281, ref S[930]), J.Xn(f_281, ref S[931]));
_ = J.M(self, N.setWind, ref S[932], Lib.Round((a_282 / (Math.PI / 4d))));
return default(Val);
}
public static Val Tind_40_targets(Val self, Val consider_283, Val wantFire_284, Val wantWater_285) { if (!J.T(J.M(self, N.here, ref S[933]))) { return default(Val);
}
Val G_286 = J.Get(self, N.G, ref S[934]);
Val pl_287 = J.Get(G_286, N.player, ref S[935]);
Val kind_288 = (J.T(wantFire_284) ? (Val)("fire") : (J.T(wantWater_285) ? (Val)("water") : J.Get(J.Get(G_286, N.spells, ref S[936]), N.kind, ref S[937])));
if ((J.Eq(kind_288, (Val)("fire")) || J.Eq(kind_288, (Val)("ember")))) { { Arr t74 = J.It(J.Get(self, N.lamps, ref S[938])); for (int it74 = 0; it74 < t74.n; it74++) { Val l_291 = t74.a[it74];
{ if ((!J.T(J.Get(J.Get(l_291, N.lamp, ref S[939]), N.lit, ref S[940])) && (Math.Abs((J.Yn(J.Get(J.Get(l_291, N.lamp, ref S[946]), N.top, ref S[947]), ref S[948]) - J.Yn(J.Get(pl_287, N.pos, ref S[949]), ref S[950]))) < 6d))) { _ = J.C(consider_283, J.M(J.Get(J.Get(l_291, N.lamp, ref S[951]), N.top, ref S[952]), N.clone, ref S[953]), 0.3d);
}
} } }
{ Arr t75 = J.It(J.Get(self, N.ricks, ref S[954])); for (int it75 = 0; it75 < t75.n; it75++) { Val c_292 = t75.a[it75];
{ if ((J.Eq(J.Get(c_292, N.st, ref S[955]), (Val)(DRY_25)) && (Math.Abs((J.Yn(c_292, ref S[959]) - J.Yn(J.Get(pl_287, N.pos, ref S[960]), ref S[961]))) < 5d))) { _ = J.C(consider_283, J.M(J.M(v3_33, N.set, ref S[962], J.X(c_292, ref S[963]), (J.Yn(c_292, ref S[964]) + 1.6d), J.Z(c_292, ref S[965])), N.clone, ref S[966]), 0.1d);
}
} } }
{ Arr t76 = J.It(J.Get(self, N.thorns, ref S[967])); for (int it76 = 0; it76 < t76.n; it76++) { Val c_293 = t76.a[it76];
{ if ((J.Eq(J.Get(c_293, N.st, ref S[968]), (Val)(DRY_25)) && (Math.Abs((J.Yn(c_293, ref S[972]) - J.Yn(J.Get(pl_287, N.pos, ref S[973]), ref S[974]))) < 5d))) { _ = J.C(consider_283, J.M(J.M(v3_33, N.set, ref S[975], J.X(c_293, ref S[976]), (J.Yn(c_293, ref S[977]) + 1.6d), J.Z(c_293, ref S[978])), N.clone, ref S[979]), 0.05d);
}
} } }
Val f_289 = J.M(pl_287, N.facing, ref S[980]);
Val c_290 = J.M(self, N.nearest, ref S[981], (J.Xn(J.Get(pl_287, N.pos, ref S[982]), ref S[983]) + (J.Xn(f_289, ref S[984]) * 4.5d)), (J.Zn(J.Get(pl_287, N.pos, ref S[985]), ref S[986]) + (J.Zn(f_289, ref S[987]) * 4.5d)));
if (((J.T(c_290) && J.Eq(J.Get(c_290, N.st, ref S[988]), (Val)(DRY_25))) && (Math.Abs((J.Yn(c_290, ref S[992]) - J.Yn(J.Get(pl_287, N.pos, ref S[993]), ref S[994]))) < 2.5d))) { _ = J.C(consider_283, J.M(J.M(v3_33, N.set, ref S[995], J.X(c_290, ref S[996]), (J.Yn(c_290, ref S[997]) + 0.2d), J.Z(c_290, ref S[998])), N.clone, ref S[999]), (-0.45d));
}
}
if ((J.Eq(kind_288, (Val)("water")) || J.Eq(kind_288, (Val)("tide")))) { Val f_294 = J.M(pl_287, N.facing, ref S[1000]);
Val best_295 = Val.Null;
double bd_296 = 9d;
{ Arr t77 = J.It(J.Get(self, N.burning, ref S[1001])); for (int it77 = 0; it77 < t77.n; it77++) { Val c_297 = t77.a[it77];
{ double dx_298 = (J.Xn(c_297, ref S[1002]) - J.Xn(J.Get(pl_287, N.pos, ref S[1003]), ref S[1004]));
double dz_299 = (J.Zn(c_297, ref S[1005]) - J.Zn(J.Get(pl_287, N.pos, ref S[1006]), ref S[1007]));
double d_300 = Lib.Hypot(dx_298, dz_299);
if (((d_300 < bd_296) && ((((dx_298 * J.Xn(f_294, ref S[1010])) + (dz_299 * J.Zn(f_294, ref S[1011]))) / (J.T(out double t79, d_300) ? t79 : 1d)) > 0.5d))) { _ = (bd_296 = d_300);
_ = (best_295 = c_297);
}
} } }
if (J.T(best_295)) { _ = J.C(consider_283, J.M(J.M(v3_33, N.set, ref S[1012], J.X(best_295, ref S[1013]), (J.Yn(best_295, ref S[1014]) + 0.3d), J.Z(best_295, ref S[1015])), N.clone, ref S[1016]), (-0.2d));
}
{ Arr t80 = J.It(J.Get(self, N.bridge, ref S[1017])); for (int it80 = 0; it80 < t80.n; it80++) { Val c_301 = t80.a[it80];
{ if (((J.Eq(J.Get(c_301, N.st, ref S[1018]), (Val)(DRY_25)) && (Lib.Hypot((J.Xn(c_301, ref S[1025]) - J.Xn(J.Get(pl_287, N.pos, ref S[1026]), ref S[1027])), (J.Zn(c_301, ref S[1028]) - J.Zn(J.Get(pl_287, N.pos, ref S[1029]), ref S[1030]))) < 9d)) && (Math.Abs((J.Yn(c_301, ref S[1034]) - J.Yn(J.Get(pl_287, N.pos, ref S[1035]), ref S[1036]))) < 3d))) { _ = J.C(consider_283, J.M(J.M(v3_33, N.set, ref S[1037], J.X(c_301, ref S[1038]), (J.Yn(c_301, ref S[1039]) + 0.2d), J.Z(c_301, ref S[1040])), N.clone, ref S[1041]), (-0.3d));
break;
}
} } }
}
return default(Val);
}
public static Val Tind_40_solidHit(Val self, Val pos_302) { if (!J.T(J.M(self, N.here, ref S[1042]))) { return (Val)(false);
}
{ Arr t81 = J.It(J.Get(self, N.bridge, ref S[1043])); for (int it81 = 0; it81 < t81.n; it81++) { Val c_303 = t81.a[it81];
{ if (((((J.T(J.Get(J.Get(c_303, N.pf, ref S[1044]), N.solid, ref S[1045])) && (Math.Abs((J.Xn(pos_302, ref S[1048]) - J.Xn(c_303, ref S[1049]))) < 1.4d)) && (Math.Abs((J.Zn(pos_302, ref S[1052]) - J.Zn(c_303, ref S[1053]))) < 1.7d)) && (J.Yn(pos_302, ref S[1056]) < (J.Yn(c_303, ref S[1057]) + 0.3d))) && (J.Yn(pos_302, ref S[1060]) > (J.Yn(c_303, ref S[1061]) - 0.8d)))) { return (Val)(true);
}
} } }
return (Val)(false);
}
public static Val Tind_40_pound(Val self) { return default(Val);
}
public static Val Tind_40_interact(Val self) { return Val.Null;
}
public static Val Tind_40_lights(Val self) { return J.M(J.Get(self, N.lamps, ref S[1062]), N.map, ref S[1063], J.F1((_46, l_304) => J.Get(l_304, N.lamp, ref S[1064])));
}
public static Val Tind_40_restore(Val self) { Val G_305 = default(Val);
Val S_306 = default(Val);
G_305 = J.Get(self, N.G, ref S[1065]);
S_306 = J.Get(J.Get(G_305, N.state, ref S[1066]), N.tind, ref S[1067]);
_ = J.M(J.Get(self, N.lamps, ref S[1068]), N.forEach, ref S[1069], J.F2((_48, l_307, i_308) => { if (J.T(J.GetK(J.Get(S_306, N.lamps, ref S[1070]), i_308))) { _ = J.M(J.Get(l_307, N.lamp, ref S[1071]), N.light, ref S[1072], G_305, true);
}
return default(Val);
}));
_ = J.M(J.Get(self, N.heart, ref S[1073]), N.setProgress, ref S[1074], J.Len(J.M(J.Get(S_306, N.lamps, ref S[1075]), N.filter, ref S[1076], Lib.g_Boolean)));
if (J.T(J.At(J.Get(S_306, N.lamps, ref S[1077]), 2d))) { { Arr t82 = J.It(J.Get(self, N.thorns, ref S[1078])); for (int it82 = 0; it82 < t82.n; it82++) { Val c_309 = t82.a[it82];
{ _ = J.Set(c_309, N.st, ref S[1079], ASH_27);
_ = J.Set(c_309, N.t, ref S[1080], 0d);
_ = J.M(self, N.drawCell, ref S[1081], c_309);
} } }
}
_ = J.M(J.Get(self, N.vanes, ref S[1082]), N.forEach, ref S[1083], J.F1((_49, v_310) => (Val)(J.Set(v_310, N.yaw, ref S[1085], (((-J.N(J.Get(S_306, N.wind, ref S[1084]))) * Math.PI) / 4d)))));
return default(Val);
}
public static Val Tind_40_hud(Val self) { Val bar_311 = J.M(Lib.g_document, N.createElement, ref S[1086], "div");
_ = J.Set(J.Get(bar_311, N.style, ref S[1088]), N.cssText, ref S[1089], "position:absolute;left:0;top:10.5vh;display:none;align-items:center;gap:1vh;font:2.2vh sans-serif;color:#ffe8c8;text-shadow:0 1px 3px #000");
_ = J.Set(bar_311, N.innerHTML, ref S[1090], "<span class=\"warr\" style=\"display:inline-block;font-size:3.4vh;color:#ff9a40\">&#10148;</span><span class=\"wlab\"></span>");
_ = J.M((J.T(out Val t84, J.M(Lib.g_document, N.getElementById, ref S[1091], "hud")) ? t84 : J.Get(Lib.g_document, N.body, ref S[1092])), N.appendChild, ref S[1093], bar_311);
_ = J.Set(self, N.bar, ref S[1094], bar_311);
_ = J.Set(self, N.arr, ref S[1096], J.M(bar_311, N.querySelector, ref S[1095], ".warr"));
_ = J.Set(self, N.lab, ref S[1098], J.M(bar_311, N.querySelector, ref S[1097], ".wlab"));
return default(Val);
}
public static Val Tind_40_update(Val self, Val dt_312) { Val p_318 = default(Val);
Val G_313 = J.Get(self, N.G, ref S[1099]);
_ = J.Set(self, N.t, ref S[1101], J.Add(J.Get(self, N.t, ref S[1100]), dt_312));
_ = J.M(J.Get(self, N.heart, ref S[1102]), N.update, ref S[1103], dt_312, G_313);
{ Arr t85 = J.It(J.Get(self, N.lamps, ref S[1104])); for (int it85 = 0; it85 < t85.n; it85++) { Val l_325 = t85.a[it85];
{ if (J.Is1(out Val t86, J.Get(l_325, N.lamp, ref S[1105])) && J.NN(out Val t87, J.Get(t86, N.update, ref S[1106]))) { _ = J.CS(t87, t86, dt_312, G_313); }
} } }
Val here_314 = J.M(self, N.here, ref S[1107]);
_ = J.Set(J.Get(J.Get(self, N.bar, ref S[1112]), N.style, ref S[1113]), N.display, ref S[1114], (((J.T(here_314) && !J.T(J.Get(G_313, N.cut, ref S[1110]))) && !J.T(J.Get(G_313, N.mapView, ref S[1111]))) ? "flex" : "none"));
if (!J.T(here_314)) { return default(Val);
}
Val S_315 = J.Get(J.Get(G_313, N.state, ref S[1115]), N.tind, ref S[1116]);
Val w_316 = J.M(self, N.windV, ref S[1117]);
Val pl_317 = J.Get(G_313, N.player, ref S[1118]);
p_318 = J.Get(pl_317, N.pos, ref S[1119]);
_ = J.Set(self, N.acc, ref S[1121], J.Add(J.Get(self, N.acc, ref S[1120]), dt_312));
double n_319 = 0d;
while (((J.N(J.Get(self, N.acc, ref S[1123])) >= TICK_20) && (n_319++ < 4d))) { _ = J.Set(self, N.acc, ref S[1125], (J.N(J.Get(self, N.acc, ref S[1124])) - TICK_20));
_ = J.M(self, N.step, ref S[1126]);
}
{ Arr t89 = J.It(J.Get(self, N.burning, ref S[1127])); for (int it89 = 0; it89 < t89.n; it89++) { Val c_326 = t89.a[it89];
{ double k_327 = (Lib.Min(1d, (J.Gn(c_326, N.age, ref S[1128]) / 0.4d)) * Lib.Min(1d, ((J.N(J.Get(J.GetK(KIND_29, J.Get(c_326, N.kind, ref S[1129])), N.burn, ref S[1130])) - J.Gn(c_326, N.age, ref S[1131])) / 0.6d)));
double big_328 = (J.Eq(J.Get(c_326, N.kind, ref S[1132]), (Val)("rick")) ? 2.6d : (J.Eq(J.Get(c_326, N.kind, ref S[1133]), (Val)("thorn")) ? 1.6d : 1d));
double fl_329 = (((0.8d + (Lib.Sin(((J.N(J.Get(self, N.t, ref S[1134])) * 17d) + (J.N(J.Get(c_326, N.i, ref S[1135])) * 1.7d))) * 0.2d)) * k_327) * big_328);
_ = J.M(q4_35, N.setFromAxisAngle, ref S[1136], J.M(v3_33, N.set, ref S[1137], 0d, 1d, 0d), (J.N(J.Get(c_326, N.rnd, ref S[1138])) * 6.283d));
_ = J.M(s3_36, N.set, ref S[1139], fl_329, (fl_329 * (1.1d + (Lib.Sin(J.N(J.Add((Val)((J.N(J.Get(self, N.t, ref S[1140])) * 11d)), J.Get(c_326, N.i, ref S[1141])))) * 0.25d))), fl_329);
_ = J.M(m4_34, N.compose, ref S[1142], J.M(v3_33, N.set, ref S[1143], J.X(c_326, ref S[1144]), J.Y(c_326, ref S[1145]), J.Z(c_326, ref S[1146])), q4_35, s3_36);
_ = J.M(J.Get(self, N.flames, ref S[1147]), N.setMatrixAt, ref S[1148], J.Get(c_326, N.i, ref S[1149]), m4_34);
_ = J.M(s3_36, N.multiplyScalar, ref S[1150], 0.8d);
_ = J.Set(s3_36, N.y, ref S[1152], (J.Yn(s3_36, ref S[1151]) * 1.2d));
_ = J.M(m4_34, N.compose, ref S[1153], v3_33, q4_35, s3_36);
_ = J.M(J.Get(self, N.cores, ref S[1154]), N.setMatrixAt, ref S[1155], J.Get(c_326, N.i, ref S[1156]), m4_34);
} } }
if ((J.T(J.Len(J.Get(self, N.burning, ref S[1157]))) || J.T(J.Get(self, N.flamesDirty, ref S[1158])))) { _ = J.Set(J.Get(J.Get(self, N.flames, ref S[1161]), N.instanceMatrix, ref S[1162]), N.needsUpdate, ref S[1163], true);
_ = J.Set(J.Get(J.Get(self, N.cores, ref S[1166]), N.instanceMatrix, ref S[1167]), N.needsUpdate, ref S[1168], true);
_ = J.Set(self, N.flamesDirty, ref S[1169], false);
}
if (J.T(J.Get(self, N.dirty, ref S[1170]))) { _ = J.Set(J.Get(J.Get(self, N.tufts, ref S[1173]), N.instanceMatrix, ref S[1174]), N.needsUpdate, ref S[1175], true);
if (J.T(J.Get(J.Get(self, N.tufts, ref S[1176]), N.instanceColor, ref S[1177]))) { _ = J.Set(J.Get(J.Get(self, N.tufts, ref S[1180]), N.instanceColor, ref S[1181]), N.needsUpdate, ref S[1182], true);
}
_ = J.Set(self, N.dirty, ref S[1183], false);
}
double nb_320 = J.Len(J.Get(self, N.burning, ref S[1184]));
{ double k_330 = 0d;
for (; (k_330 < Lib.Min(nb_320, 10d)); k_330++) { { if ((Lib.Random() > (J.N(dt_312) * 30d))) { continue;
}
Val c_331 = J.At(J.Get(self, N.burning, ref S[1185]), Math.Floor((Lib.Random() * nb_320)));
_ = M_fx.spawn_19(J.M(v3_33, N.set, ref S[1186], (J.Xn(c_331, ref S[1187]) + ((Lib.Random() - 0.5d) * 2d)), (J.Yn(c_331, ref S[1188]) + 1.2d), (J.Zn(c_331, ref S[1189]) + ((Lib.Random() - 0.5d) * 2d))), J.O(L18, (J.Xn(w_316, ref S[1190]) * 2d), (4d + (Lib.Random() * 4d)), (J.Zn(w_316, ref S[1191]) * 2d)), J.O(L19, ((Lib.Random() < 0.5d) ? 16756800d : 16738848d), 0.8d, 0.4d));
if ((Lib.Random() < 0.5d)) { _ = M_fx.spawn_19(J.M(v3_33, N.set, ref S[1192], J.X(c_331, ref S[1193]), (J.Yn(c_331, ref S[1194]) + 2.5d), J.Z(c_331, ref S[1195])), J.O(L18, (J.Xn(w_316, ref S[1196]) * 4d), 2.2d, (J.Zn(w_316, ref S[1197]) * 4d)), J.O(L20, 10129544d, 2.4d, 0.8d, 0.02d));
}
} } }
Val near_321(Val q_332, double r_333) => (J.T(out Val t94, q_332) ? (Val)((Lib.Hypot((J.Xn(p_318, ref S[1202]) - J.Xn(q_332, ref S[1203])), (J.Zn(p_318, ref S[1204]) - J.Zn(q_332, ref S[1205]))) < r_333)) : t94);
if ((!J.T(J.At(J.Get(S_315, N.lamps, ref S[1206]), 0d)) && J.T(near_321(J.Get(self, N.mesaTop, ref S[1207]), 20d)))) { _ = J.M(G_313, N.hintOnce, ref S[1208], "tind-mesa", "The beacon is up on the mesa. One burning tuft will not lift you that high: bring a whole field of fire to the cliff foot. Turn the wind toward the mesa and light the grass upwind.", 10d);
}
if (((!J.T(J.At(J.Get(S_315, N.lamps, ref S[1209]), 2d)) && !J.Eq(J.Get(J.At(J.Get(self, N.thorns, ref S[1210]), 2d), N.st, ref S[1211]), (Val)(ASH_27))) && J.T(near_321(J.At(J.Get(self, N.thorns, ref S[1212]), 2d), 12d)))) { _ = J.M(G_313, N.hintOnce, ref S[1213], "tind-thorns", "Thorns choke the thatch bridge. Burn them, but mind the wind: fire runs along thatch too. Turn the wind away from the bridge, or soak the bridge first.", 10d);
}
if ((!J.T(J.At(J.Get(S_315, N.lamps, ref S[1214]), 1d)) && J.T(near_321(J.Get(self, N.rickN, ref S[1215]), 10d)))) { _ = J.M(G_313, N.hintOnce, ref S[1216], "tind-rickn", "A hayrick burns long, and its hot air goes very high. Turn the wind north first: a glider rides the wind all the way to the islet.", 10d);
}
if ((J.T(near_321(J.Get(self, N.needleTop, ref S[1217]), 12d)) && !J.T((J.NN(out Val t95, J.Get(J.Get(G_313, N.state, ref S[1218]), N.blossoms, ref S[1219])) ? J.GetK(t95, "tind-needle") : default(Val))))) { _ = J.M(G_313, N.hintOnce, ref S[1220], "tind-needle", "Only a great blaze lifts you this high. Light the grass far upwind, so the wind builds the fire before it reaches the needle.", 10d);
}
Val top_322 = (J.T((J.NN(out Val t96, J.Get(G_313, N.ray, ref S[1221])) ? J.Get(t96, N.riding, ref S[1222]) : default(Val))) ? (Val)(0d) : J.M(self, N.liftTop, ref S[1223], J.X(p_318, ref S[1224]), J.Z(p_318, ref S[1225]), J.Y(p_318, ref S[1226])));
if ((J.T(top_322) && (J.Yn(p_318, ref S[1228]) < J.N(top_322)))) { _ = J.Set(pl_317, N.lift, ref S[1230], Lib.Max(J.N(J.Get(pl_317, N.lift, ref S[1229])), 17d));
if (J.T(J.Get(pl_317, N.grounded, ref S[1231]))) { _ = J.Set(J.Get(pl_317, N.vel, ref S[1233]), N.y, ref S[1234], 9d);
_ = J.Set(pl_317, N.grounded, ref S[1235], false);
_ = J.Set(pl_317, N.standingOn, ref S[1236], Val.Null);
}
_ = J.M(G_313, N.hintOnce, ref S[1237], "tind-lift", "The hot air has you. The bigger the blaze under you, the higher it carries you.", 6d);
}
if ((J.T(J.Get(pl_317, N.grounded, ref S[1238])) || J.T((J.NN(out Val t98, J.Get(G_313, N.ray, ref S[1239])) ? J.Get(t98, N.riding, ref S[1240]) : default(Val))))) { _ = J.Set(self, N.surfT, ref S[1241], 0d);
} else if ((J.T(top_322) && !J.T(J.Get(self, N.fromRick, ref S[1242])))) { _ = J.Set(self, N.surfT, ref S[1244], J.Add((J.T(out Val t99, J.Get(self, N.surfT, ref S[1243])) ? t99 : (Val)(0d)), dt_312));
if ((J.N(J.Get(self, N.surfT, ref S[1246])) >= SURF_T_24)) { _ = J.Set(self, N.surfAt, ref S[1248], J.Get(G_313, N.time, ref S[1247]));
}
}

if (((J.T(J.Get(pl_317, N.gliding, ref S[1249])) && !J.T(J.Get(pl_317, N.grounded, ref S[1250]))) && !J.T(J.Get(G_313, N.cut, ref S[1251])))) { _ = J.Set(p_318, N.x, ref S[1254], (J.Xn(p_318, ref S[1252]) + ((J.Xn(w_316, ref S[1253]) * WINDV_23) * J.N(dt_312))));
_ = J.Set(p_318, N.z, ref S[1257], (J.Zn(p_318, ref S[1255]) + ((J.Zn(w_316, ref S[1256]) * WINDV_23) * J.N(dt_312))));
}
{ Arr t100 = J.It(J.Get(self, N.foes, ref S[1258])); for (int it100 = 0; it100 < t100.n; it100++) { Val g_334 = t100.a[it100];
{ if ((J.T(J.Get(g_334, N.dead, ref S[1259])) || (J.Set(g_334, N.burnT, ref S[1263], ((J.T(out double t102, J.Gn(g_334, N.burnT, ref S[1262])) ? t102 : 0d) - J.N(dt_312))) > 0d))) { continue;
}
Val c_335 = J.M(self, N.burningAt, ref S[1264], J.Get(g_334, N.pos, ref S[1265]), 1.8d);
if (J.T(c_335)) { _ = J.Set(g_334, N.burnT, ref S[1266], 0.8d);
_ = J.M(g_334, N.damage, ref S[1267], 1d, J.M(J.M(v3_33, N.set, ref S[1268], J.X(c_335, ref S[1269]), J.Y(c_335, ref S[1270]), J.Z(c_335, ref S[1271])), N.clone, ref S[1272]), G_313, 6d);
}
} } }
double yaw_323 = (((-J.N(J.Get(S_315, N.wind, ref S[1273]))) * Math.PI) / 4d);
{ Arr t103 = J.It(J.Get(self, N.vanes, ref S[1274])); for (int it103 = 0; it103 < t103.n; it103++) { Val v_336 = t103.a[it103];
{ double d_337 = (yaw_323 - J.Gn(v_336, N.yaw, ref S[1275]));
_ = (d_337 = Lib.Atan2(Lib.Sin(d_337), Lib.Cos(d_337)));
_ = J.Set(v_336, N.yaw, ref S[1277], (J.Gn(v_336, N.yaw, ref S[1276]) + (d_337 * Lib.Min(1d, (J.N(dt_312) * 3d)))));
_ = J.Set(J.Get(J.Get(v_336, N.arm, ref S[1282]), N.rotation, ref S[1283]), N.y, ref S[1284], (J.Gn(v_336, N.yaw, ref S[1280]) + (Lib.Sin((J.N(J.Get(self, N.t, ref S[1281])) * 3d)) * 0.05d)));
} } }
if ((Lib.Random() < (J.N(dt_312) * 8d))) { _ = M_fx.spawn_19(J.M(v3_33, N.set, ref S[1285], ((J.Xn(p_318, ref S[1286]) - (J.Xn(w_316, ref S[1287]) * 14d)) + ((Lib.Random() - 0.5d) * 20d)), ((J.Yn(p_318, ref S[1288]) + 1d) + (Lib.Random() * 5d)), ((J.Zn(p_318, ref S[1289]) - (J.Zn(w_316, ref S[1290]) * 14d)) + ((Lib.Random() - 0.5d) * 20d))), J.O(L18, (J.Xn(w_316, ref S[1291]) * 6d), 0.3d, (J.Zn(w_316, ref S[1292]) * 6d)), J.O(L20, 16773328d, 4d, 0.16d, 0d));
}
Val cam_324 = J.Get(G_313, N.cam, ref S[1293]);
if (J.T(cam_324)) { _ = J.M(v3_33, N.set, ref S[1294], (-Lib.Sin(J.Gn(cam_324, N.yaw, ref S[1295]))), 0d, (-Lib.Cos(J.Gn(cam_324, N.yaw, ref S[1296]))));
double a_338 = Lib.Atan2(((J.Xn(w_316, ref S[1297]) * J.Zn(v3_33, ref S[1298])) - (J.Zn(w_316, ref S[1299]) * J.Xn(v3_33, ref S[1300]))), ((J.Xn(w_316, ref S[1301]) * J.Xn(v3_33, ref S[1302])) + (J.Zn(w_316, ref S[1303]) * J.Zn(v3_33, ref S[1304]))));
_ = J.Set(J.Get(J.Get(self, N.arr, ref S[1308]), N.style, ref S[1309]), N.transform, ref S[1310], string.Concat("rotate(", J.S(J.M((Val)(((((-a_338) * 180d) / Math.PI) - 90d)), N.toFixed, ref S[1307], 0d)), "deg)"));
}
_ = J.Set(J.Get(self, N.lab, ref S[1313]), N.textContent, ref S[1314], string.Concat("Wind: ", J.S(J.GetK(WIND_NAME_31, J.Get(S_315, N.wind, ref S[1312])))));
return default(Val);
}
public static Val windDir_32(Val k_45) => (Val)new Three.Vector3(Lib.Cos(((J.N(k_45) * Math.PI) / 4d)), 0d, Lib.Sin(((J.N(k_45) * Math.PI) / 4d)));
public static double delayFor_39(double a_46) { return ((a_46 >= 0.75d) ? 0.32d : ((a_46 >= 0.25d) ? 0.55d : ((a_46 >= (-0.25d)) ? 1.6d : double.PositiveInfinity)));
}
public static Val G_hint_41(Val G_339) { _ = J.M(G_339, N.hintOnce, ref S[1315], "tind-rick", "A hayrick burns long and its hot air rises very high. Ride it up, then glide with the wind.", 8d);
return default(Val);
}
public static Val mergeAll_42(Val parts0_340) { Val parts_341 = J.M(parts0_340, N.map, ref S[1316], J.F1((_57, g_347) => (J.T(J.Get(g_347, N.index, ref S[1317])) ? J.M(g_347, N.toNonIndexed, ref S[1318]) : g_347)));
Val n_342 = (Val)(0d);
{ Arr t107 = J.It(parts_341); for (int it107 = 0; it107 < t107.n; it107++) { Val g_348 = t107.a[it107];
{ _ = (n_342 = J.Add(n_342, J.Get(J.Get(J.Get(g_348, N.attributes, ref S[1319]), N.position, ref S[1320]), N.count, ref S[1321])));
} } }
Val pos_343 = Lib.New_Float32Array((J.N(n_342) * 3d));
Val nor_344 = Lib.New_Float32Array((J.N(n_342) * 3d));
Val o_345 = (Val)(0d);
{ Arr t108 = J.It(parts_341); for (int it108 = 0; it108 < t108.n; it108++) { Val g_349 = t108.a[it108];
{ _ = J.M(g_349, N.computeVertexNormals, ref S[1322]);
_ = J.M(pos_343, N.set, ref S[1323], J.Get(J.Get(J.Get(g_349, N.attributes, ref S[1324]), N.position, ref S[1325]), N.array, ref S[1326]), (J.N(o_345) * 3d));
_ = J.M(nor_344, N.set, ref S[1327], J.Get(J.Get(J.Get(g_349, N.attributes, ref S[1328]), N.normal, ref S[1329]), N.array, ref S[1330]), (J.N(o_345) * 3d));
_ = (o_345 = J.Add(o_345, J.Get(J.Get(J.Get(g_349, N.attributes, ref S[1331]), N.position, ref S[1332]), N.count, ref S[1333])));
} } }
Val geo_346 = (Val)new Three.BufferGeometry();
_ = J.M(geo_346, N.setAttribute, ref S[1334], "position", (Val)new Three.BufferAttribute(J.M(pos_343, N.slice, ref S[1335], 0d, (J.N(o_345) * 3d)), 3d));
_ = J.M(geo_346, N.setAttribute, ref S[1336], "normal", (Val)new Three.BufferAttribute(J.M(nor_344, N.slice, ref S[1337], 0d, (J.N(o_345) * 3d)), 3d));
return geo_346;
}
public static Val mulberry_43(double seed_350) { return Lib.Quick_dice(seed_350);
}
public static Val strawGeo_44() { Val pos_351 = J.A();
Val nor_352 = J.A();
Val col_353 = J.A();
Val idx_354 = J.A();
{ double k_356 = 0d;
for (; (k_356 < 19d); k_356++) { { double a_357 = (k_356 * 2.4d);
double r_358 = (0.16d + ((0.24d * Math.Sqrt(k_356)) * 0.95d));
double h_359 = (0.95d + (((k_356 * 7d) % 5d) * 0.17d));
double ln_360 = (0.16d + ((k_356 % 3d) * 0.13d));
double f_361 = ((a_357 + 1.2d) + (k_356 * 1.7d));
double w_362 = 0.062d;
double bx_363 = (Lib.Cos(a_357) * r_358);
double bz_364 = (Lib.Sin(a_357) * r_358);
double dx_365 = Lib.Cos(((a_357 * 1.3d) + 0.6d));
double dz_366 = Lib.Sin(((a_357 * 1.3d) + 0.6d));
double sx_367 = (Lib.Cos(f_361) * w_362);
double sz_368 = (Lib.Sin(f_361) * w_362);
double b_369 = (J.Len(pos_351) / 3d);
{ Arr t109 = J.It((Val)J.A0().Add(J.A(0d, 1d, 0.5d)).Add(J.A(0.55d, 0.85d, 0.85d)).Add(J.A((J.T((k_356 % 2d)) ? 0.8d : 1d), (J.T((k_356 % 2d)) ? 1.5d : 0d), 1.05d)).AddAll((J.T((k_356 % 2d)) ? J.A(J.A(1.08d, 0d, 1.2d)) : J.A()))); for (int it109 = 0; it109 < t109.n; it109++) { Val t_370 = J.At(t109.a[it109], 0d);
Val ww_371 = J.At(t109.a[it109], 1d);
Val q_372 = J.At(t109.a[it109], 2d);
{ double l_373 = (((ln_360 * J.N(t_370)) * J.N(t_370)) * 1.7d);
{ Arr t110 = J.It((J.T(ww_371) ? J.A((-1d), 1d) : J.A(0d))); for (int it110 = 0; it110 < t110.n; it110++) { Val s_374 = t110.a[it110];
{ _ = J.M(pos_351, N.push, ref S[1338], ((bx_363 + (dx_365 * l_373)) + ((sx_367 * J.N(ww_371)) * J.N(s_374))), (h_359 * J.N(t_370)), ((bz_364 + (dz_366 * l_373)) + ((sz_368 * J.N(ww_371)) * J.N(s_374))));
_ = J.M(nor_352, N.push, ref S[1339], (dx_365 * 0.3d), 0.92d, (dz_366 * 0.3d));
_ = J.M(col_353, N.push, ref S[1340], q_372, (J.N(q_372) * 0.97d), (J.N(q_372) * 0.86d));
} } }
} } }
_ = J.M(idx_354, N.push, ref S[1341], b_369, (b_369 + 1d), (b_369 + 2d), (b_369 + 1d), (b_369 + 3d), (b_369 + 2d));
if (J.T((k_356 % 2d))) { _ = J.MN(idx_354, N.push, ref S[1342], J.L((b_369 + 2d), (b_369 + 3d), (b_369 + 4d), (b_369 + 3d), (b_369 + 5d), (b_369 + 4d), (b_369 + 4d), (b_369 + 5d), (b_369 + 6d)));
} else { _ = J.M(idx_354, N.push, ref S[1343], (b_369 + 2d), (b_369 + 3d), (b_369 + 4d));
}
} } }
Val g_355 = (Val)new Three.BufferGeometry();
{ Arr t111 = J.It(J.A(J.A("position", pos_351), J.A("normal", nor_352), J.A("color", col_353))); for (int it111 = 0; it111 < t111.n; it111++) { Val n_375 = J.At(t111.a[it111], 0d);
Val d_376 = J.At(t111.a[it111], 1d);
{ _ = J.M(g_355, N.setAttribute, ref S[1344], n_375, (Val)new Three.Float32BufferAttribute(d_376, 3d));
} } }
_ = J.M(g_355, N.setIndex, ref S[1345], (Val)J.A0().AddAll(idx_354).AddAll(J.M(J.M(idx_354, N.slice, ref S[1346]), N.reverse, ref S[1347])));
return g_355;
}
}
}
