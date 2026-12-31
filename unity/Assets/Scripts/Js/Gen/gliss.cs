// Written by unity/tools/translate from src/gliss.js. Do not edit: change the browser game and run the tool again.
#pragma warning disable
using System;
using Unity.IL2CPP.CompilerServices;

namespace Wisp.Js {
[Il2CppSetOption(Option.NullChecks, false), Il2CppSetOption(Option.ArrayBoundsChecks, false)]
public static class M_gliss {
static readonly Site[] S = new Site[1648];
static readonly Lit L0 = new Lit(N.emissive);
static readonly Lit L1 = new Lit(N.ice, N.@base, N.deck);
static readonly Lit L2 = new Lit(N.k, N.x0, N.z0, N.y, N.cols, N.nr, N.wall, N.@base);
static readonly Lit L3 = new Lit(N.R, N.i, N.j, N.pos, N.pressed, N.g);
static readonly Lit L4 = new Lit(N.x, N.z, N.r, N.top, N.bottom);
static readonly Lit L5 = new Lit(N.x, N.z, N.r, N.top, N.bottom, N.solid);
static readonly Lit L6 = new Lit(N.a, N.b, N.w);
static readonly Lit L7 = new Lit(N.x, N.z, N.r, N.top);
static readonly Lit L8 = new Lit(N.i, N.pos, N.lamp);
static readonly Lit L9 = new Lit(N.g, N.at, N.cc);
static readonly Lit L10 = new Lit(N.color);
static readonly Lit L11 = new Lit(N.R, N.home, N.i, N.j, N.dir, N.t, N.y, N.g, N.sinkT, N.backT, N.gone, N.meltT);
static readonly Lit L12 = new Lit(N.x, N.z, N.r, N.top, N.bottom, N.solid, N.vx, N.vz, N.iceBlock);
static readonly Lit L13 = new Lit(N.x, N.z, N.r, N.top, N.bottom, N.iceBlock);
static readonly Lit L14 = new Lit(N.R, N.i, N.j);
static readonly Lit L15 = new Lit(N.n, N.color, N.speed, N.life, N.size);
static readonly Lit L16 = new Lit(N.n, N.color, N.speed, N.life, N.size, N.flat);
static readonly Lit L17 = new Lit(N.n, N.color, N.speed, N.life, N.size, N.up);
static readonly Lit L18 = new Lit(N.R, N.i, N.j, N.x, N.z, N.y, N.h, N.life, N.m, N.born);
static readonly Lit L19 = new Lit(N.x, N.z, N.r, N.top, N.bottom, N.solid, N.vy);
public static double CS_20;
public static double BW_21;
public static double BH_22;
public static double SLIDE_V_23;
public static double NH_24;
public static double LH_25;
public static double FLOE_H_26;
public static double STUD_H_27;
public static double STUD_T_28;
public static double MAX_STUD_29;
public static double STUD_V_30;
public static double FREEZE_T_31;
public static double MELT_T_32;
public static double SINK_T_33;
public static double BACK_T_34;
public static double GUST_R_35;
public static double SLIP_36;
public static double CAGE_V_37;
public static Val v3_38;
public static Val cf_39;
public static Val m4_40;
public static Val q0_41;
public static Val sc_42;
public static Val ps_43;
public static string ROCK_44;
public static string WATER_45;
public static readonly Cls Gliss_46 = new Cls("Gliss");
static Arr kept124;
static Arr kept125;
internal static bool begun;
// As before the first start: nothing of the last one is held on to.
public static void Again() { begun = false; CS_20 = default(double); BW_21 = default(double); BH_22 = default(double); SLIDE_V_23 = default(double); NH_24 = default(double); LH_25 = default(double); FLOE_H_26 = default(double); STUD_H_27 = default(double); STUD_T_28 = default(double); MAX_STUD_29 = default(double); STUD_V_30 = default(double); FREEZE_T_31 = default(double); MELT_T_32 = default(double); SINK_T_33 = default(double); BACK_T_34 = default(double); GUST_R_35 = default(double); SLIP_36 = default(double); CAGE_V_37 = default(double); v3_38 = default(Val); cf_39 = default(Val); m4_40 = default(Val); q0_41 = default(Val); sc_42 = default(Val); ps_43 = default(Val); ROCK_44 = default(string); WATER_45 = default(string); }
public static void Init() { if (begun) return; begun = true;
M_world.Init();
M_flora.Init();
M_shaders.Init();
M_fx.Init();
M_audio.Init();
M_input.Init();
M_entities.Init();
M_quests.Init();
Main();
}
static Val Main() { Val self = default(Val);
CS_20 = J.Gn(M_world.GL_104, N.CS, ref S[0]);
BW_21 = 2.7d;
BH_22 = 2.4d;
SLIDE_V_23 = 11d;
NH_24 = 6.6d;
LH_25 = 1.2d;
FLOE_H_26 = 3.6d;
STUD_H_27 = 1.4d;
STUD_T_28 = 14d;
MAX_STUD_29 = 2d;
STUD_V_30 = 7d;
FREEZE_T_31 = 20d;
MELT_T_32 = 25d;
SINK_T_33 = 1.2d;
BACK_T_34 = 2d;
GUST_R_35 = 15d;
SLIP_36 = 0.2d;
CAGE_V_37 = 1.6d;
v3_38 = (Val)new Three.Vector3();
cf_39 = (Val)new Three.Vector3();
m4_40 = (Val)new Three.Matrix4();
q0_41 = (Val)new Three.Quaternion();
sc_42 = (Val)new Three.Vector3();
ps_43 = (Val)new Three.Vector3();
ROCK_44 = "#NLR";
WATER_45 = "~o";
Gliss_46.Setup(default(Val));
Gliss_46.ctor = (Fn)J.F1(Gliss_46_ctor).o;
Gliss_46.Method(N.cellPos, J.F3(Gliss_46_cellPos));
Gliss_46.Method(N.plateMesh, J.F1(Gliss_46_plateMesh));
Gliss_46.Method(N.block, J.F3(Gliss_46_block));
Gliss_46.Method(N.bpos, J.F1(Gliss_46_bpos));
Gliss_46.Method(N.place, J.F1(Gliss_46_place));
Gliss_46.Method(N.idx, J.F3(Gliss_46_idx));
Gliss_46.Method(N.kind, J.F3(Gliss_46_kind));
Gliss_46.Method(N.cellAt, J.F3(Gliss_46_cellAt));
Gliss_46.Method(N.blockAt, J.F4(Gliss_46_blockAt));
Gliss_46.Method(N.studAt, J.F3(Gliss_46_studAt));
Gliss_46.Method(N.blocked, J.F4(Gliss_46_blocked));
Gliss_46.Method(N.push, J.F2(Gliss_46_push));
Gliss_46.Method(N.stepBlock, J.F2(Gliss_46_stepBlock));
Gliss_46.Method(N.caught, J.F1(Gliss_46_caught));
Gliss_46.Method(N.sink, J.F1(Gliss_46_sink));
Gliss_46.Method(N.respawn, J.F1(Gliss_46_respawn));
Gliss_46.Method(N.melt, J.F1(Gliss_46_melt));
Gliss_46.Method(N.stud, J.F4(Gliss_46_stud));
Gliss_46.Method(N.freeze, J.F3(Gliss_46_freeze));
Gliss_46.Method(N.lampOpen, J.F1(Gliss_46_lampOpen));
Gliss_46.Method(N.onPlate, J.F1(Gliss_46_onPlate));
Gliss_46.Method(N.riding, J.F0(Gliss_46_riding));
Gliss_46.Method(N.look, J.F1(Gliss_46_look));
Gliss_46.Method(N.here, J.F0(Gliss_46_here));
Gliss_46.Method(N.fireAt, J.F2(Gliss_46_fireAt));
Gliss_46.Method(N.waterAt, J.F2(Gliss_46_waterAt));
Gliss_46.Method(N.cageHit, J.F1(Gliss_46_cageHit));
Gliss_46.Method(N.solidHit, J.F1(Gliss_46_solidHit));
Gliss_46.Method(N.gust, J.F2(Gliss_46_gust));
Gliss_46.Method(N.sight, J.F3(Gliss_46_sight));
Gliss_46.Method(N.terraAt, J.F1(Gliss_46_terraAt));
Gliss_46.Method(N.terraHere, J.F1(Gliss_46_terraHere));
Gliss_46.Method(N.targets, J.F3(Gliss_46_targets));
Gliss_46.Method(N.pound, J.F0(Gliss_46_pound));
Gliss_46.Method(N.interact, J.F0(Gliss_46_interact));
Gliss_46.Method(N.lights, J.F0(Gliss_46_lights));
Gliss_46.Method(N.lightLamp, J.F1(Gliss_46_lightLamp));
Gliss_46.Method(N.restore, J.F0(Gliss_46_restore));
Gliss_46.Method(N.reset, J.F0(Gliss_46_reset));
Gliss_46.Method(N.clear, J.F2(Gliss_46_clear));
Gliss_46.Method(N.draw, J.F0(Gliss_46_draw));
Gliss_46.Method(N.update, J.F1(Gliss_46_update));
Gliss_46.Method(N.sweep, J.F0(Gliss_46_sweep));
return default(Val);
}
public static Val Gliss_46_ctor(Val self, Val G_49) { Val s_50 = default(Val);
Val lv_55 = default(Val);
Val W_57 = default(Val);
_ = J.Set(self, N.G, ref S[1], G_49);
s_50 = J.Get(G_49, N.scene, ref S[2]);
Val st_51 = J.Get(G_49, N.state, ref S[3]);
_ = J.Set(st_51, N.gliss, ref S[5], (J.T(out Val t1, J.Get(st_51, N.gliss, ref S[4])) ? t1 : (Val)J.O0()));
Val S_52 = J.Get(st_51, N.gliss, ref S[6]);
_ = J.Set(S_52, N.lamps, ref S[8], (J.T(out Val t2, J.Get(S_52, N.lamps, ref S[7])) ? t2 : J.A(0d, 0d, 0d)));
_ = J.Set(S_52, N.ivo, ref S[10], (J.T(out Val t3, J.Get(S_52, N.ivo, ref S[9])) ? t3 : (Val)(0d)));
_ = J.Set(self, N.t, ref S[11], 0d);
_ = J.Set(self, N.lamps, ref S[12], J.A());
_ = J.Set(self, N.blocks, ref S[13], J.A());
_ = J.Set(self, N.studs, ref S[14], J.A());
_ = J.Set(self, N.plates, ref S[15], J.A());
_ = J.Set(self, N.rinks, ref S[16], (Val)J.O0());
_ = J.Set(self, N.feat, ref S[17], false);
_ = J.Set(self, N.safe, ref S[18], Val.Null);
_ = J.Set(self, N.cageK, ref S[19], J.A(0d, 0d));
Val isl_53 = J.Set(self, N.isl, ref S[22], J.M(M_world.ISLANDS_128, N.find, ref S[20], J.F1((_2, i_67) => (Val)(J.Eq(J.Get(i_67, N.id, ref S[21]), (Val)("gliss"))))));
Val WI_54 = J.M(M_world.ISLANDS_128, N.find, ref S[23], J.F1((_3, i_68) => (Val)(J.Eq(J.Get(i_68, N.id, ref S[24]), (Val)("glissW")))));
lv_55 = J.Set(self, N.lv, ref S[29], J.F1((_4, o_69) => { _ = J.Set(J.Get(o_69, N.userData, ref S[26]), N.level, ref S[27], "gliss");
_ = J.M(s_50, N.add, ref S[28], o_69);
return o_69;
}));
Val L_56(double c_70, Val p5_1) { Val o_71 = J.Def(p5_1) ? p5_1 : (Val)J.O0();
return M_shaders.patchLit_16((Val)new Three.MeshLambertMaterial((Val)J.O0().Put(N.color, c_70).Put(N.flatShading, true).Spread(o_71))); }
_ = J.Set(self, N.iceM, ref S[30], L_56(8835826d, J.O(L0, 933464d)));
_ = J.Set(self, N.rockM, ref S[31], L_56(8029332d, default(Val)));
_ = J.Set(self, N.darkM, ref S[32], L_56(4081238d, default(Val)));
_ = J.Set(self, N.snowM, ref S[33], L_56(15659768d, default(Val)));
_ = J.Set(self, N.woodM, ref S[34], L_56(8018490d, default(Val)));
_ = J.Set(self, N.ironM, ref S[35], L_56(4869720d, default(Val)));
_ = J.Set(self, N.waterM, ref S[36], L_56(1982038d, J.O(L0, 530984d)));
_ = J.Set(self, N.frostM, ref S[37], L_56(15924223d, J.O(L0, 3822692d)));
_ = J.Set(self, N.plugM, ref S[38], L_56(11064556d, J.O(L0, 1717316d)));
_ = J.Set(self, N.crackM, ref S[39], L_56(5929618d, default(Val)));
W_57 = J.Set(self, N.W, ref S[46], J.F3((_6, dx_72, dz_73, p6_2) => { Val yRef_74 = J.Def(p6_2) ? p6_2 : (Val)((J.Yn(M_world.GLISS_54, ref S[40]) + 30d));
Val p_75 = (Val)new Three.Vector3(J.Add(J.X(M_world.GLISS_54, ref S[41]), dx_72), 0d, J.Add(J.Z(M_world.GLISS_54, ref S[42]), dz_73));
_ = J.Set(p_75, N.y, ref S[45], M_world.groundAt_145(J.Xn(p_75, ref S[43]), J.Zn(p_75, ref S[44]), J.N(yRef_74)));
return p_75;
}));
Val box_58 = J.Set(self, N.box, ref S[54], J.FN((_7, v7) => { Val w_76 = J.Arg(v7, 0);
Val h_77 = J.Arg(v7, 1);
Val d_78 = J.Arg(v7, 2);
Val m_79 = J.Arg(v7, 3);
Val x_80 = J.Arg(v7, 4);
Val y_81 = J.Arg(v7, 5);
Val z_82 = J.Arg(v7, 6);
Val ry_83 = J.Def(J.Arg(v7, 7)) ? J.Arg(v7, 7) : (Val)(0d);
Val b_84 = J.C(lv_55, (Val)new Three.Mesh((Val)new Three.BoxGeometry(w_76, h_77, d_78), m_79));
_ = J.M(J.Get(b_84, N.position, ref S[47]), N.set, ref S[48], x_80, y_81, z_82);
_ = J.Set(J.Get(b_84, N.rotation, ref S[50]), N.y, ref S[51], ry_83);
_ = J.Set(b_84, N.castShadow, ref S[53], J.Set(b_84, N.receiveShadow, ref S[52], true));
return b_84;
}));
Val lvY_59 = J.O(L1, J.Add(J.Y(M_world.GLISS_54, ref S[55]), J.Get(M_world.GL_104, N.ice, ref S[56])), J.Add(J.Y(M_world.GLISS_54, ref S[57]), J.Get(M_world.GL_104, N.@base, ref S[58])), J.Add(J.Y(M_world.GLISS_54, ref S[59]), J.Get(M_world.GL_104, N.deck, ref S[60])));
Val waters_60 = J.A();
Val drifts_61 = J.A();
Val cracks_62 = J.A();
{ Arr t6 = J.Walk(J.Get(M_world.GL_104, N.rinks, ref S[61])); for (int it6 = 0; it6 < t6.n; it6++) { string k_85 = J.S(t6.a[it6]);
{ Val D_86 = J.GetK(J.Get(M_world.GL_104, N.rinks, ref S[62]), k_85);
Val R_87 = J.O(L2, k_85, (J.Xn(M_world.GLISS_54, ref S[63]) + J.Gn(D_86, N.x0, ref S[64])), (J.Zn(M_world.GLISS_54, ref S[65]) + J.Gn(D_86, N.z0, ref S[66])), (!J.Eq(J.Y(D_86, ref S[67]), default(Val)) ? (Val)((J.Yn(M_world.GLISS_54, ref S[68]) + J.Yn(D_86, ref S[69]))) : J.GetK(lvY_59, J.Get(D_86, N.lv, ref S[70]))), J.Len(J.At(J.Get(D_86, N.rows, ref S[71]), 0d)), J.Len(J.Get(D_86, N.rows, ref S[72])), !!J.T(J.Get(D_86, N.wall, ref S[73])), J.M(J.Get(D_86, N.rows, ref S[74]), N.map, ref S[75], J.F1((_8, r_90) => J.M(r_90, N.split, ref S[76], ""))));
double n_88 = (J.N(J.Get(R_87, N.cols, ref S[77])) * J.Gn(R_87, N.nr, ref S[78]));
_ = J.Set(R_87, N.t, ref S[79], Lib.New_Float32Array(n_88));
_ = J.Set(R_87, N.plug, ref S[80], Lib.New_Uint8Array(n_88));
_ = J.SetK(J.Get(self, N.rinks, ref S[82]), k_85, R_87);
{ double j_91 = 0d;
for (; (j_91 < J.Gn(R_87, N.nr, ref S[84])); j_91++) { { { double i_92 = 0d;
for (; (i_92 < J.N(J.Get(R_87, N.cols, ref S[86]))); i_92++) { { Val c_93 = J.At(J.At(J.Get(R_87, N.@base, ref S[87]), j_91), i_92);
Val p_94 = J.M(self, N.cellPos, ref S[88], R_87, i_92, j_91);
if (((J.Eq(c_93, (Val)("~")) || J.Eq(c_93, (Val)("o"))) || J.Eq(c_93, (Val)("c")))) { _ = J.M(waters_60, N.push, ref S[89], J.A(R_87, i_92, j_91));
}
if (J.Eq(c_93, (Val)("s"))) { _ = J.M(drifts_61, N.push, ref S[90], J.A(R_87, i_92, j_91));
}
if (J.Eq(c_93, (Val)("c"))) { _ = J.M(cracks_62, N.push, ref S[91], J.A(R_87, i_92, j_91));
}
if (J.Eq(c_93, (Val)("B"))) { _ = J.SetK(J.At(J.Get(R_87, N.@base, ref S[93]), j_91), i_92, ".");
_ = J.M(self, N.block, ref S[94], R_87, i_92, j_91);
}
if (J.Eq(c_93, (Val)("P"))) { _ = J.M(J.Get(self, N.plates, ref S[95]), N.push, ref S[96], J.O(L3, R_87, i_92, j_91, p_94, false, J.M(self, N.plateMesh, ref S[97], p_94)));
}
if (J.Eq(c_93, (Val)("#"))) { double h_95 = (J.T(J.Get(R_87, N.wall, ref S[98])) ? 3.6d : 1.7d);
if (J.T(J.Get(R_87, N.wall, ref S[99]))) { _ = J.CSN(box_58, default(Val), J.L(CS_20, h_95, CS_20, J.Get(self, N.snowM, ref S[100]), J.X(p_94, ref S[101]), (J.Yn(R_87, ref S[102]) + (h_95 / 2d)), J.Z(p_94, ref S[103])));
} else { Val m_96 = J.C(lv_55, (Val)new Three.Mesh((Val)new Three.DodecahedronGeometry(1.75d, 0d), J.Get(self, N.rockM, ref S[104])));
_ = J.M(J.Get(m_96, N.position, ref S[105]), N.set, ref S[106], J.X(p_94, ref S[107]), (J.Yn(R_87, ref S[108]) + 0.6d), J.Z(p_94, ref S[109]));
_ = J.M(J.Get(m_96, N.rotation, ref S[110]), N.set, ref S[111], i_92, j_91, (i_92 + j_91));
_ = J.Set(J.Get(m_96, N.scale, ref S[113]), N.y, ref S[114], 0.75d);
_ = J.Set(m_96, N.castShadow, ref S[115], true);
}
_ = J.M(M_world.colliders_155, N.push, ref S[116], J.O(L4, J.X(p_94, ref S[117]), J.Z(p_94, ref S[118]), 1.6d, ((J.Yn(R_87, ref S[119]) + h_95) - 0.35d), (J.Yn(R_87, ref S[120]) - 1d)));
_ = J.M(J.Get(G_49, N.platforms, ref S[121]), N.push, ref S[122], J.O(L5, J.X(p_94, ref S[123]), J.Z(p_94, ref S[124]), 1.3d, (J.Yn(R_87, ref S[125]) + h_95), ((J.Yn(R_87, ref S[126]) + h_95) - 0.45d), true));
}
if (J.Eq(c_93, (Val)("L"))) { Val m_97 = J.C(lv_55, (Val)new Three.Mesh((Val)new Three.CylinderGeometry(1.3d, 1.6d, (LH_25 + 0.6d), 8d), J.Get(self, N.rockM, ref S[127])));
_ = J.M(J.Get(m_97, N.position, ref S[128]), N.set, ref S[129], J.X(p_94, ref S[130]), (J.Yn(R_87, ref S[131]) + ((LH_25 - 0.6d) / 2d)), J.Z(p_94, ref S[132]));
_ = J.M(M_world.colliders_155, N.push, ref S[133], J.O(L4, J.X(p_94, ref S[134]), J.Z(p_94, ref S[135]), 1.5d, ((J.Yn(R_87, ref S[136]) + LH_25) - 0.35d), (J.Yn(R_87, ref S[137]) - 1d)));
_ = J.M(J.Get(G_49, N.platforms, ref S[138]), N.push, ref S[139], J.O(L5, J.X(p_94, ref S[140]), J.Z(p_94, ref S[141]), 1.55d, (J.Yn(R_87, ref S[142]) + LH_25), ((J.Yn(R_87, ref S[143]) + LH_25) - 0.45d), true));
}
if (J.Eq(c_93, (Val)("N"))) { Val m_98 = J.C(lv_55, (Val)new Three.Mesh((Val)new Three.CylinderGeometry(1.15d, 1.6d, NH_24, 7d), J.Get(self, N.rockM, ref S[144])));
_ = J.M(J.Get(m_98, N.position, ref S[145]), N.set, ref S[146], J.X(p_94, ref S[147]), (J.Yn(R_87, ref S[148]) + (NH_24 / 2d)), J.Z(p_94, ref S[149]));
_ = J.Set(m_98, N.castShadow, ref S[150], true);
Val cap_99 = J.C(lv_55, (Val)new Three.Mesh((Val)new Three.CylinderGeometry(2.2d, 1.3d, 0.9d, 8d), J.Get(self, N.rockM, ref S[151])));
_ = J.M(J.Get(cap_99, N.position, ref S[152]), N.set, ref S[153], J.X(p_94, ref S[154]), ((J.Yn(R_87, ref S[155]) + NH_24) - 0.45d), J.Z(p_94, ref S[156]));
_ = J.Set(cap_99, N.castShadow, ref S[157], true);
Val sn_100 = J.C(lv_55, (Val)new Three.Mesh((Val)new Three.CylinderGeometry(2.15d, 2.2d, 0.12d, 8d), J.Get(self, N.snowM, ref S[158])));
_ = J.M(J.Get(sn_100, N.position, ref S[159]), N.set, ref S[160], J.X(p_94, ref S[161]), ((J.Yn(R_87, ref S[162]) + NH_24) + 0.02d), J.Z(p_94, ref S[163]));
_ = J.M(M_world.colliders_155, N.push, ref S[164], J.O(L4, J.X(p_94, ref S[165]), J.Z(p_94, ref S[166]), 1.45d, ((J.Yn(R_87, ref S[167]) + NH_24) - 0.35d), (J.Yn(R_87, ref S[168]) - 1d)), J.O(L4, J.X(p_94, ref S[169]), J.Z(p_94, ref S[170]), 2.1d, ((J.Yn(R_87, ref S[171]) + NH_24) - 0.35d), ((J.Yn(R_87, ref S[172]) + NH_24) - 0.9d)));
_ = J.M(J.Get(G_49, N.platforms, ref S[173]), N.push, ref S[174], J.O(L5, J.X(p_94, ref S[175]), J.Z(p_94, ref S[176]), 2.15d, (J.Yn(R_87, ref S[177]) + NH_24), ((J.Yn(R_87, ref S[178]) + NH_24) - 0.45d), true));
_ = J.Set(self, N.needle, ref S[182], J.M(J.M(p_94, N.clone, ref S[179]), N.setY, ref S[180], (J.Yn(R_87, ref S[181]) + NH_24)));
}
} } }
} } }
Val fr_89 = J.A();
{ double j_101 = 0d;
for (; (j_101 < J.Gn(R_87, N.nr, ref S[184])); j_101++) { { { double i_102 = 0d;
for (; (i_102 < J.N(J.Get(R_87, N.cols, ref S[186]))); i_102++) { { if (J.Eq(J.At(J.At(J.Get(R_87, N.@base, ref S[187]), j_101), i_102), (Val)("R"))) { _ = J.M(fr_89, N.push, ref S[188], J.M(self, N.cellPos, ref S[189], R_87, i_102, j_101));
}
} } }
} } }
if (J.T(J.Len(fr_89))) { Val c_103 = J.M(J.M(fr_89, N.reduce, ref S[190], J.F2((_9, a_105, q_106) => J.M(a_105, N.add, ref S[191], q_106)), (Val)new Three.Vector3()), N.multiplyScalar, ref S[192], (1d / J.Len(fr_89)));
_ = J.Set(c_103, N.y, ref S[194], J.Y(R_87, ref S[193]));
_ = J.Set(self, N.floe, ref S[198], J.M(J.M(c_103, N.clone, ref S[195]), N.setY, ref S[196], (J.Yn(R_87, ref S[197]) + FLOE_H_26)));
Val m_104 = J.C(lv_55, (Val)new Three.Mesh((Val)new Three.CylinderGeometry(2.6d, 3.1d, (FLOE_H_26 + 0.4d), 9d), J.Get(self, N.snowM, ref S[199])));
_ = J.M(J.Get(m_104, N.position, ref S[200]), N.set, ref S[201], J.X(c_103, ref S[202]), ((J.Yn(R_87, ref S[203]) + (FLOE_H_26 / 2d)) - 0.2d), J.Z(c_103, ref S[204]));
_ = J.Set(m_104, N.castShadow, ref S[205], true);
_ = J.M(M_world.colliders_155, N.push, ref S[206], J.O(L4, J.X(c_103, ref S[207]), J.Z(c_103, ref S[208]), 3d, ((J.Yn(R_87, ref S[209]) + FLOE_H_26) - 0.35d), (J.Yn(R_87, ref S[210]) - 1d)));
_ = J.M(J.Get(G_49, N.platforms, ref S[211]), N.push, ref S[212], J.O(L5, J.X(c_103, ref S[213]), J.Z(c_103, ref S[214]), 2.8d, (J.Yn(R_87, ref S[215]) + FLOE_H_26), ((J.Yn(R_87, ref S[216]) + FLOE_H_26) - 0.45d), true));
}
if (((k_85 != "cause") && !J.T(J.Get(R_87, N.wall, ref S[217])))) { double w_107 = (J.N(J.Get(R_87, N.cols, ref S[218])) * CS_20);
double h_108 = (J.Gn(R_87, N.nr, ref S[219]) * CS_20);
double cx_109 = (J.Gn(R_87, N.x0, ref S[220]) + (w_107 / 2d));
double cz_110 = (J.Gn(R_87, N.z0, ref S[221]) + (h_108 / 2d));
_ = J.CSN(box_58, default(Val), J.L((w_107 + 1.2d), 0.45d, 0.6d, J.Get(self, N.snowM, ref S[222]), cx_109, (J.Yn(R_87, ref S[223]) + 0.12d), (J.Gn(R_87, N.z0, ref S[224]) - 0.3d)));
_ = J.CSN(box_58, default(Val), J.L((w_107 + 1.2d), 0.45d, 0.6d, J.Get(self, N.snowM, ref S[225]), cx_109, (J.Yn(R_87, ref S[226]) + 0.12d), ((J.Gn(R_87, N.z0, ref S[227]) + h_108) + 0.3d)));
_ = J.CSN(box_58, default(Val), J.L(0.6d, 0.45d, h_108, J.Get(self, N.snowM, ref S[228]), (J.Gn(R_87, N.x0, ref S[229]) - 0.3d), (J.Yn(R_87, ref S[230]) + 0.12d), cz_110));
_ = J.CSN(box_58, default(Val), J.L(0.6d, 0.45d, h_108, J.Get(self, N.snowM, ref S[231]), ((J.Gn(R_87, N.x0, ref S[232]) + w_107) + 0.3d), (J.Yn(R_87, ref S[233]) + 0.12d), cz_110));
}
} } }
Val im_63(Val geo_111, Val mat_112, Val list_113) { Val m_114 = J.C(lv_55, (Val)new Three.InstancedMesh(geo_111, mat_112, Lib.Max(1d, J.Len(list_113))));
_ = J.Set(m_114, N.frustumCulled, ref S[234], false);
_ = J.Set(m_114, N.receiveShadow, ref S[235], true);
_ = J.Set(J.Get(m_114, N.userData, ref S[237]), N.cells, ref S[238], list_113);
return m_114;
}
Val flat_64(double h_115) { Val g_116 = (Val)new Three.BoxGeometry((CS_20 - 0.06d), h_115, (CS_20 - 0.06d));
_ = J.M(g_116, N.translate, ref S[239], 0d, (h_115 / 2d), 0d);
return g_116;
}
_ = J.Set(self, N.waterIM, ref S[242], im_63(J.C(J.F0((_12) => { Val g_117 = (Val)new Three.BoxGeometry((CS_20 + 0.02d), 0.05d, (CS_20 + 0.02d));
_ = J.M(g_117, N.translate, ref S[240], 0d, 0.025d, 0d);
return g_117;
})), J.Get(self, N.waterM, ref S[241]), waters_60));
_ = J.Set(self, N.frostIM, ref S[244], im_63(flat_64(0.12d), J.Get(self, N.frostM, ref S[243]), waters_60));
_ = J.Set(self, N.plugIM, ref S[246], im_63(flat_64(0.1d), J.Get(self, N.plugM, ref S[245]), waters_60));
{ Val g_118 = (Val)new Three.SphereGeometry(1.5d, 8d, 5d, 0d, 6.283d, 0d, (Math.PI / 2d));
_ = J.M(g_118, N.scale, ref S[247], 1d, 0.55d, 1d);
_ = J.Set(self, N.driftIM, ref S[249], im_63(g_118, J.Get(self, N.snowM, ref S[248]), drifts_61));
}
{ Val parts_119 = J.M(J.A(J.A(0d, 0d, 2.6d, 0.4d), J.A(0.6d, 0.5d, 1.4d, (-0.9d)), J.A((-0.7d), (-0.4d), 1.2d, 1.1d), J.A(0.2d, (-0.9d), 1d, 0.3d)), N.map, ref S[250], J.F1((_13, p13_0) => { Val x_120 = J.At(p13_0, 0d);
Val z_121 = J.At(p13_0, 1d);
Val l_122 = J.At(p13_0, 2d);
Val a_123 = J.At(p13_0, 3d);
Val g_124 = (Val)new Three.BoxGeometry(l_122, 0.04d, 0.09d);
_ = J.M(g_124, N.rotateY, ref S[251], a_123);
_ = J.M(g_124, N.translate, ref S[252], x_120, 0.03d, z_121);
return g_124;
}));
_ = J.Set(self, N.crackIM, ref S[254], im_63(mergeGeos_47(parts_119), J.Get(self, N.crackM, ref S[253]), cracks_62));
}
_ = J.Set(self, N.dirty, ref S[255], true);
{ Val R_125 = J.Get(J.Get(self, N.rinks, ref S[256]), N.cause, ref S[257]);
double zc_126 = (J.Gn(R_125, N.z0, ref S[258]) + (CS_20 / 2d));
double y_127 = J.Yn(R_125, ref S[259]);
double xa_128 = (J.Gn(R_125, N.x0, ref S[260]) + (CS_20 * 1.5d));
double xb_129 = ((J.Xn(M_world.GLISS_54, ref S[261]) + J.Gn(J.Get(M_world.GL_104, N.dock, ref S[262]), N.x1, ref S[263])) - 2d);
_ = J.M(M_world.ramps_156, N.push, ref S[264], J.O(L6, (Val)new Three.Vector3(xa_128, y_127, zc_126), (Val)new Three.Vector3(xb_129, y_127, zc_126), ((CS_20 / 2d) + 0.05d)));
_ = J.CSN(box_58, default(Val), J.L((xb_129 - xa_128), 1.4d, (CS_20 + 1.6d), J.Get(self, N.rockM, ref S[265]), ((xa_128 + xb_129) / 2d), (y_127 - 0.72d), zc_126));
_ = J.CSN(box_58, default(Val), J.L((xb_129 - xa_128), 0.04d, CS_20, J.Get(self, N.iceM, ref S[266]), ((xa_128 + xb_129) / 2d), (y_127 + 0.01d), zc_126));
{ Arr t11 = (kept124 ??= J.It(J.A((-1d), 1d))); for (int it11 = 0; it11 < t11.n; it11++) { Val e_130 = t11.a[it11];
{ _ = J.CSN(box_58, default(Val), J.L((xb_129 - xa_128), 0.8d, 0.5d, J.Get(self, N.darkM, ref S[267]), ((xa_128 + xb_129) / 2d), (y_127 + 0.4d), (zc_126 + (J.N(e_130) * ((CS_20 / 2d) + 0.4d)))));
{ double x_131 = xa_128;
for (; (x_131 <= xb_129); _ = (x_131 += 1.6d)) { { _ = J.M(M_world.colliders_155, N.push, ref S[268], J.O(L4, x_131, (zc_126 + (J.N(e_130) * ((CS_20 / 2d) + 0.4d))), 0.5d, (y_127 + 0.8d), (y_127 - 1.5d)));
} } }
} } }
{ double x_132 = (xa_128 + 8d);
for (; (x_132 < (xb_129 - 4d)); _ = (x_132 += 16d)) { { Val pier_133 = J.C(lv_55, (Val)new Three.Mesh((Val)new Three.CylinderGeometry(1.1d, 0.6d, 9d, 7d), J.Get(self, N.rockM, ref S[269])));
_ = J.M(J.Get(pier_133, N.position, ref S[270]), N.set, ref S[271], x_132, (y_127 - 5.8d), zc_126);
} } }
}
{ Val R_134 = J.Get(J.Get(self, N.rinks, ref S[272]), N.ivo, ref S[273]);
double w_135 = (J.N(J.Get(R_134, N.cols, ref S[274])) * CS_20);
double h_136 = (J.Gn(R_134, N.nr, ref S[275]) * CS_20);
double cx_137 = (J.Gn(R_134, N.x0, ref S[276]) + (w_135 / 2d));
double cz_138 = (J.Gn(R_134, N.z0, ref S[277]) + (h_136 / 2d));
double hx_139 = ((J.Gn(R_134, N.x0, ref S[278]) + w_135) + 4d);
double hz_140 = ((J.Gn(R_134, N.z0, ref S[279]) + h_136) - 3d);
_ = J.CSN(box_58, default(Val), J.L(4.4d, 3.2d, 4d, J.Get(self, N.woodM, ref S[280]), hx_139, (J.Yn(R_134, ref S[281]) + 1.6d), hz_140));
Val rf_141 = J.CSN(box_58, default(Val), J.L(5.2d, 0.3d, 4.8d, J.Get(self, N.darkM, ref S[282]), hx_139, (J.Yn(R_134, ref S[283]) + 3.4d), hz_140));
_ = J.Set(J.Get(rf_141, N.rotation, ref S[285]), N.z, ref S[286], 0.12d);
_ = J.M(M_world.colliders_155, N.push, ref S[287], J.O(L7, hx_139, hz_140, 2.4d, (J.Yn(R_134, ref S[288]) + 3.3d)));
{ double k_142 = 0d;
for (; (k_142 < 3d); k_142++) { { _ = J.CSN(box_58, default(Val), J.L(1.2d, 0.9d, 1.2d, J.Get(self, N.iceM, ref S[289]), ((hx_139 - 0.6d) + (k_142 * 0.7d)), ((J.Yn(R_134, ref S[290]) + 0.45d) + ((k_142 == 1d) ? 0.9d : 0d)), (hz_140 + 2.8d)));
} } }
_ = J.Set(self, N.ivoAt, ref S[295], J.C(W_57, J.X(J.Get(M_world.GL_104, N.ivo, ref S[291]), ref S[292]), J.Z(J.Get(M_world.GL_104, N.ivo, ref S[293]), ref S[294])));
}
Val lamp_65(double i_143, Val p_144) { Val b_145 = J.New((Val)M_entities.Brazier_49, ("gliss" + J.S(i_143)), p_144, s_50);
_ = J.Set(J.Get(J.Get(b_145, N.obj, ref S[298]), N.userData, ref S[299]), N.level, ref S[300], "gliss");
_ = J.M(M_world.colliders_155, N.push, ref S[301], J.O(L4, J.X(p_144, ref S[302]), J.Z(p_144, ref S[303]), 0.6d, (J.Yn(p_144, ref S[304]) + 2.4d), (J.Yn(p_144, ref S[305]) - 0.2d)));
_ = J.SetK(J.Get(self, N.lamps, ref S[308]), i_143, J.O(L8, i_143, J.M(p_144, N.clone, ref S[307]), b_145));
return default(Val);
}
_ = lamp_65(0d, J.M(J.Get(self, N.needle, ref S[309]), N.clone, ref S[310]));
{ Val R_146 = J.Get(J.Get(self, N.rinks, ref S[311]), N.north, ref S[312]);
Val at_147 = Val.Null;
{ double j_148 = 0d;
for (; (j_148 < J.Gn(R_146, N.nr, ref S[314])); j_148++) { { { double i_149 = 0d;
for (; (i_149 < J.N(J.Get(R_146, N.cols, ref S[316]))); i_149++) { { if (J.Eq(J.At(J.At(J.Get(R_146, N.@base, ref S[317]), j_148), i_149), (Val)("L"))) { _ = (at_147 = J.M(J.M(self, N.cellPos, ref S[318], R_146, i_149, j_148), N.setY, ref S[319], (J.Yn(R_146, ref S[320]) + LH_25)));
}
} } }
} } }
_ = lamp_65(1d, at_147);
}
{ Val p_150 = (Val)new Three.Vector3((J.Gn(WI_54, N.cx, ref S[321]) - 4d), 0d, J.Get(WI_54, N.cz, ref S[322]));
_ = J.Set(p_150, N.y, ref S[326], M_world.groundAt_145(J.Xn(p_150, ref S[323]), J.Zn(p_150, ref S[324]), (J.Gn(WI_54, N.cy, ref S[325]) + 5d)));
_ = lamp_65(2d, p_150);
}
_ = J.Set(self, N.cages, ref S[347], J.M(J.A(1d, 2d), N.map, ref S[327], J.F1((_15, i_151) => { Val cg_152 = J.C(lv_55, (Val)new Three.Group());
Val p_153 = J.Get(J.GetK(J.Get(self, N.lamps, ref S[328]), i_151), N.pos, ref S[329]);
_ = J.M(J.Get(cg_152, N.position, ref S[330]), N.copy, ref S[331], p_153);
{ double k_156 = 0d;
for (; (k_156 < 10d); k_156++) { { double a_157 = ((k_156 / 10d) * 6.283d);
Val b_158 = (Val)new Three.Mesh((Val)new Three.CylinderGeometry(0.07d, 0.07d, 4.4d, 4d), J.Get(self, N.ironM, ref S[332]));
_ = J.M(J.Get(b_158, N.position, ref S[333]), N.set, ref S[334], (Lib.Cos(a_157) * 1.6d), 2d, (Lib.Sin(a_157) * 1.6d));
_ = J.M(cg_152, N.add, ref S[335], b_158);
} } }
Val lid_154 = (Val)new Three.Mesh((Val)new Three.ConeGeometry(1.9d, 1.2d, 10d), J.Get(self, N.ironM, ref S[336]));
_ = J.Set(J.Get(lid_154, N.position, ref S[338]), N.y, ref S[339], 4.7d);
_ = J.M(cg_152, N.add, ref S[340], lid_154);
Val cc_155 = J.O(L4, J.X(p_153, ref S[341]), J.Z(p_153, ref S[342]), 1.85d, (J.Yn(p_153, ref S[343]) + 4.4d), (J.Yn(p_153, ref S[344]) - 1d));
_ = J.M(M_world.colliders_155, N.push, ref S[345], cc_155);
return J.O(L9, cg_152, J.M(p_153, N.clone, ref S[346]), cc_155);
})));
{ Val at_159 = J.M(J.M(J.Get(self, N.floe, ref S[348]), N.clone, ref S[349]), N.setY, ref S[350], (J.Yn(J.Get(self, N.floe, ref S[351]), ref S[352]) + 1.1d));
Val Q_160 = J.Get(G_49, N.quests, ref S[353]);
_ = J.SetK(J.Get(Q_160, N.blossoms, ref S[355]), "gliss-floe", J.New((Val)M_quests.Blossom_17, "gliss-floe", "gliss", at_159, s_50));
_ = J.M(J.GetK(J.Get(Q_160, N.blossoms, ref S[356]), "gliss-floe"), N.show, ref S[357], true);
_ = J.Set(Q_160, N.all, ref S[359], Lib.Object_values(J.Get(Q_160, N.blossoms, ref S[358])));
}
{ Val pines_161 = J.A();
Val R_162 = mulberry_48(4717d);
Val spikeM_163 = L_56(13626104d, J.O(L0, 1585214d));
{ double k_164 = 0d;
for (; (k_164 < 150d); k_164++) { { double a_165 = (J.N(J.C(R_162)) * 6.283d);
double d_166 = (20d + (J.N(J.C(R_162)) * 56d));
Val p_167 = J.C(W_57, (Lib.Cos(a_165) * d_166), (Lib.Sin(a_165) * d_166));
if (((J.Yn(p_167, ref S[360]) == (-double.PositiveInfinity)) || J.T(J.M(self, N.clear, ref S[361], p_167, 2d)))) { continue;
}
if (((k_164 % 3d) == 0d)) { double k2_168 = (5d + ((k_164 * 0.37d) % 1.6d));
_ = J.M(pines_161, N.push, ref S[362], J.M(J.M(J.M((Val)new Three.Matrix4(), N.makeRotationY, ref S[363], (k_164 * 1.7d)), N.scale, ref S[364], (Val)new Three.Vector3(k2_168, k2_168, k2_168)), N.setPosition, ref S[365], J.X(p_167, ref S[366]), (J.Yn(p_167, ref S[367]) - 0.1d), J.Z(p_167, ref S[368])));
_ = J.M(M_world.colliders_155, N.push, ref S[369], J.O(L7, J.X(p_167, ref S[370]), J.Z(p_167, ref S[371]), 0.45d, (J.Yn(p_167, ref S[372]) + 4d)));
} else if (((k_164 % 3d) == 1d)) { Val m_169 = J.C(lv_55, (Val)new Three.Mesh((Val)new Three.ConeGeometry((0.35d + (J.N(J.C(R_162)) * 0.4d)), (1.4d + (J.N(J.C(R_162)) * 2.2d)), 5d), spikeM_163));
_ = J.M(J.M(J.Get(m_169, N.position, ref S[373]), N.copy, ref S[374], p_167), N.setY, ref S[375], (J.Yn(p_167, ref S[376]) + 0.6d));
_ = J.M(J.Get(m_169, N.rotation, ref S[377]), N.set, ref S[378], ((J.N(J.C(R_162)) - 0.5d) * 0.5d), (J.N(J.C(R_162)) * 3d), ((J.N(J.C(R_162)) - 0.5d) * 0.5d));
} else { Val m_170 = J.C(lv_55, (Val)new Three.Mesh((Val)new Three.DodecahedronGeometry((0.8d + (J.N(J.C(R_162)) * 1.1d)), 0d), J.Get(self, N.rockM, ref S[379])));
_ = J.M(J.M(J.Get(m_170, N.position, ref S[380]), N.copy, ref S[381], p_167), N.setY, ref S[382], (J.Yn(p_167, ref S[383]) + 0.2d));
_ = J.M(J.Get(m_170, N.rotation, ref S[384]), N.set, ref S[385], (J.N(J.C(R_162)) * 3d), (J.N(J.C(R_162)) * 3d), (J.N(J.C(R_162)) * 3d));
_ = J.Set(J.Get(m_170, N.scale, ref S[387]), N.y, ref S[388], 0.55d);
_ = J.M(M_world.colliders_155, N.push, ref S[389], J.O(L7, J.X(p_167, ref S[390]), J.Z(p_167, ref S[391]), 0.9d, (J.Yn(p_167, ref S[392]) + 0.8d)));
}

} } }
{ Arr t18 = J.It(M_flora.plant_22(s_50, "pine", pines_161, J.A(16777215d, 15791610d, 15002868d), mulberry_48(4718d), (J.NN(out Val t19, J.Get(G_49, N.quality, ref S[393])) ? J.N(t19) : 1d), true)); for (int it18 = 0; it18 < t18.n; it18++) { Val m_171 = t18.a[it18];
{ _ = J.C(lv_55, m_171);
} } }
}
{ Val hp_172 = J.C(W_57, J.X(J.Get(M_world.GL_104, N.heart, ref S[394]), ref S[395]), J.Z(J.Get(M_world.GL_104, N.heart, ref S[396]), ref S[397]));
_ = J.Set(self, N.heart, ref S[398], J.New((Val)M_entities.Heart_88, hp_172, s_50, 1d));
_ = J.M(J.Get(J.Get(J.Get(self, N.heart, ref S[399]), N.mat, ref S[400]), N.color, ref S[401]), N.setHex, ref S[402], 12575990d);
}
Val foes_66 = J.M(J.A(J.A(8d, 30d, 0d), J.A(44d, (-26d), 1d), J.A((-12d), 30d, 0d), J.A(36d, 18d, 0d), J.A((-24d), (-40d), 1d), J.A(58d, 22d, 0d)), N.map, ref S[403], J.F1((_16, p16_0) => { Val x_173 = J.At(p16_0, 0d);
Val z_174 = J.At(p16_0, 1d);
Val k_175 = J.At(p16_0, 2d);
Val p_176 = J.C(W_57, x_173, z_174);
if (J.T(k_175)) { _ = J.Set(p_176, N.y, ref S[405], (J.Yn(p_176, ref S[404]) + 3d));
}
Val g_177 = (J.T(k_175) ? J.New((Val)M_entities.Gloomwing_81, p_176, s_50, "gliss") : J.New((Val)M_entities.Gloomling_69, p_176, s_50, "gliss"));
_ = J.Set(J.Get(J.Get(g_177, N.obj, ref S[408]), N.userData, ref S[409]), N.level, ref S[410], "gliss");
return g_177;
}));
_ = J.MN(J.Get(G_49, N.gloomlings, ref S[411]), N.push, ref S[412], J.A0().AddAll(foes_66));
_ = J.Set(self, N.foes, ref S[413], foes_66);
return default(Val);
}
public static Val Gliss_46_cellPos(Val self, Val R_178, Val i_179, Val j_180) { return (Val)new Three.Vector3((J.Gn(R_178, N.x0, ref S[414]) + (J.N(J.Add(i_179, (Val)(0.5d))) * CS_20)), J.Y(R_178, ref S[415]), (J.Gn(R_178, N.z0, ref S[416]) + (J.N(J.Add(j_180, (Val)(0.5d))) * CS_20)));
}
public static Val Gliss_46_plateMesh(Val self, Val p_181) { Val g_182 = J.M(self, N.lv, ref S[417], (Val)new Three.Group());
_ = J.M(J.Get(g_182, N.position, ref S[418]), N.copy, ref S[419], p_181);
Val d_183 = (Val)new Three.Mesh((Val)new Three.CylinderGeometry(1.35d, 1.45d, 0.24d, 14d), J.Get(self, N.rockM, ref S[420]));
_ = J.Set(J.Get(d_183, N.position, ref S[422]), N.y, ref S[423], 0.1d);
_ = J.Set(d_183, N.receiveShadow, ref S[424], true);
_ = J.M(g_182, N.add, ref S[425], d_183);
Val ring_184 = (Val)new Three.Mesh((Val)new Three.TorusGeometry(1.1d, 0.07d, 4d, 18d), (Val)new Three.MeshBasicMaterial(J.O(L10, 6982304d)));
_ = J.Set(J.Get(ring_184, N.rotation, ref S[427]), N.x, ref S[428], (Math.PI / 2d));
_ = J.Set(J.Get(ring_184, N.position, ref S[430]), N.y, ref S[431], 0.24d);
_ = J.M(g_182, N.add, ref S[432], ring_184);
_ = J.Set(J.Get(g_182, N.userData, ref S[434]), N.ring, ref S[435], ring_184);
return g_182;
}
public static Val Gliss_46_block(Val self, Val R_185, Val i_186, Val j_187) { Val G_188 = J.Get(self, N.G, ref S[436]);
Val g_189 = J.M(self, N.lv, ref S[437], (Val)new Three.Group());
Val body_190 = (Val)new Three.Mesh((Val)new Three.BoxGeometry(BW_21, BH_22, BW_21), J.Get(self, N.iceM, ref S[438]));
_ = J.Set(J.Get(body_190, N.position, ref S[440]), N.y, ref S[441], (BH_22 / 2d));
_ = J.Set(body_190, N.castShadow, ref S[442], true);
_ = J.M(g_189, N.add, ref S[443], body_190);
Val top_191 = (Val)new Three.Mesh((Val)new Three.BoxGeometry((BW_21 - 0.5d), 0.08d, (BW_21 - 0.5d)), J.Get(self, N.frostM, ref S[444]));
_ = J.Set(J.Get(top_191, N.position, ref S[446]), N.y, ref S[447], (BH_22 + 0.02d));
_ = J.M(g_189, N.add, ref S[448], top_191);
{ Arr t27 = (kept125 ??= J.It(J.A((-1d), 1d))); for (int it27 = 0; it27 < t27.n; it27++) { Val e_193 = t27.a[it27];
{ Val st_194 = (Val)new Three.Mesh((Val)new Three.BoxGeometry((BW_21 + 0.02d), 0.1d, 0.12d), J.Get(self, N.frostM, ref S[449]));
_ = J.M(J.Get(st_194, N.position, ref S[450]), N.set, ref S[451], 0d, (BH_22 * (0.35d + (J.N(e_193) * 0.12d))), ((BW_21 / 2d) - 0.02d));
_ = J.M(g_189, N.add, ref S[452], st_194);
} } }
Val b_192 = J.O(L11, R_185, J.A(i_186, j_187), i_186, j_187, Val.Null, 0d, J.Y(R_185, ref S[453]), g_189, 0d, 0d, false, 0d);
_ = J.Set(b_192, N.pf, ref S[454], J.O(L12, 0d, 0d, 1.55d, 0d, 0d, true, 0d, 0d, b_192));
_ = J.M(J.Get(G_188, N.platforms, ref S[455]), N.push, ref S[456], J.Get(b_192, N.pf, ref S[457]));
_ = J.Set(b_192, N.cc, ref S[458], J.O(L13, 0d, 0d, 1.35d, 0d, 0d, b_192));
_ = J.M(M_world.colliders_155, N.push, ref S[459], J.Get(b_192, N.cc, ref S[460]));
_ = J.M(J.Get(self, N.blocks, ref S[461]), N.push, ref S[462], b_192);
_ = J.M(self, N.place, ref S[463], b_192);
return b_192;
}
public static Val Gliss_46_bpos(Val self, Val b_195) { Val t28 = (J.T(out Val t29, J.Get(b_195, N.dir, ref S[464])) ? t29 : J.A(0d, 0d));
Val di_196 = J.At(t28, 0d);
Val dj_197 = J.At(t28, 1d);
Val R_198 = J.Get(b_195, N.R, ref S[465]);
return J.M(v3_38, N.set, ref S[466], (J.Gn(R_198, N.x0, ref S[467]) + (J.N(J.Add(J.Add(J.Get(b_195, N.i, ref S[468]), (Val)(0.5d)), (Val)((J.N(di_196) * J.N(J.Get(b_195, N.t, ref S[469])))))) * CS_20)), J.Y(b_195, ref S[470]), (J.Gn(R_198, N.z0, ref S[471]) + (J.N(J.Add(J.Add(J.Get(b_195, N.j, ref S[472]), (Val)(0.5d)), (Val)((J.N(dj_197) * J.N(J.Get(b_195, N.t, ref S[473])))))) * CS_20)));
}
public static Val Gliss_46_place(Val self, Val b_199) { Val p_200 = J.M(self, N.bpos, ref S[474], b_199);
_ = J.M(J.Get(J.Get(b_199, N.g, ref S[475]), N.position, ref S[476]), N.copy, ref S[477], p_200);
_ = J.Set(J.Get(b_199, N.g, ref S[480]), N.visible, ref S[481], !J.T(J.Get(b_199, N.gone, ref S[479])));
Val pf_201 = J.Get(b_199, N.pf, ref S[482]);
Val c_202 = J.Get(b_199, N.cc, ref S[483]);
bool on_203 = (!J.T(J.Get(b_199, N.gone, ref S[484])) && (J.Gn(b_199, N.sinkT, ref S[486]) <= 0d));
double mv_204 = (J.T(J.Get(b_199, N.dir, ref S[487])) ? SLIDE_V_23 : 0d);
_ = J.Set(pf_201, N.x, ref S[490], J.Set(c_202, N.x, ref S[489], J.X(p_200, ref S[488])));
_ = J.Set(pf_201, N.z, ref S[493], J.Set(c_202, N.z, ref S[492], J.Z(p_200, ref S[491])));
_ = J.Set(pf_201, N.top, ref S[495], (on_203 ? (J.Yn(p_200, ref S[494]) + BH_22) : (-1000000000d)));
_ = J.Set(pf_201, N.bottom, ref S[497], (J.N(J.Get(pf_201, N.top, ref S[496])) - 0.45d));
_ = J.Set(pf_201, N.vx, ref S[499], (J.N((J.T(out Val t31, (J.NN(out Val t32, J.Get(b_199, N.dir, ref S[498])) ? J.At(t32, 0d) : default(Val))) ? t31 : (Val)(0d))) * mv_204));
_ = J.Set(pf_201, N.vz, ref S[501], (J.N((J.T(out Val t33, (J.NN(out Val t34, J.Get(b_199, N.dir, ref S[500])) ? J.At(t34, 1d) : default(Val))) ? t33 : (Val)(0d))) * mv_204));
_ = J.Set(c_202, N.top, ref S[503], (on_203 ? ((J.Yn(p_200, ref S[502]) + BH_22) - 0.35d) : (-1000000000d)));
_ = J.Set(c_202, N.bottom, ref S[505], (J.Yn(p_200, ref S[504]) - 0.5d));
return default(Val);
}
public static Val Gliss_46_idx(Val self, Val R_205, Val i_206, Val j_207) { return J.Add((Val)((J.N(j_207) * J.N(J.Get(R_205, N.cols, ref S[506])))), i_206);
}
public static Val Gliss_46_kind(Val self, Val R_208, Val i_209, Val j_210) { if (((((J.N(i_209) < 0d) || (J.N(j_210) < 0d)) || J.Ge(i_209, J.Get(R_208, N.cols, ref S[508]))) || (J.N(j_210) >= J.Gn(R_208, N.nr, ref S[510])))) { return (Val)(" ");
}
Val c_211 = J.GetK(J.GetK(J.Get(R_208, N.@base, ref S[511]), j_210), i_209);
Val n_212 = J.M(self, N.idx, ref S[512], R_208, i_209, j_210);
if (J.T(J.M((Val)(ROCK_44), N.includes, ref S[513], c_211))) { return (Val)("#");
}
if ((J.Eq(c_211, (Val)("~")) || J.Eq(c_211, (Val)("o")))) { if (J.T(J.GetK(J.Get(R_208, N.plug, ref S[514]), n_212))) { return (Val)("=");
}
if ((J.Eq(J.Get(R_208, N.k, ref S[515]), (Val)("cause")) && J.T(J.At(J.Get(J.Get(J.Get(J.Get(self, N.G, ref S[516]), N.state, ref S[517]), N.gliss, ref S[518]), N.lamps, ref S[519]), 2d)))) { return (Val)("=");
}
return ((J.Eq(c_211, (Val)("~")) && (J.N(J.GetK(J.Get(R_208, N.t, ref S[521]), n_212)) > 0d)) ? (Val)("f") : c_211);
}
if (J.Eq(c_211, (Val)("c"))) { return (Val)(((J.N(J.GetK(J.Get(R_208, N.t, ref S[523]), n_212)) > 0d) ? (J.T(J.GetK(J.Get(R_208, N.plug, ref S[524]), n_212)) ? "=" : "~") : "c"));
}
if (J.Eq(c_211, (Val)("s"))) { return (Val)(((J.N(J.GetK(J.Get(R_208, N.t, ref S[526]), n_212)) > 0d) ? "." : "s"));
}
return c_211;
}
public static Val Gliss_46_cellAt(Val self, Val x_213, Val z_214, Val y_215) { { Arr t35 = J.Walk(J.Get(self, N.rinks, ref S[527])); for (int it35 = 0; it35 < t35.n; it35++) { string k_216 = J.S(t35.a[it35]);
{ Val R_217 = J.GetK(J.Get(self, N.rinks, ref S[528]), k_216);
if ((Math.Abs((J.N(y_215) - J.Yn(R_217, ref S[530]))) > 1.2d)) { continue;
}
double i_218 = Math.Floor(((J.N(x_213) - J.Gn(R_217, N.x0, ref S[531])) / CS_20));
double j_219 = Math.Floor(((J.N(z_214) - J.Gn(R_217, N.z0, ref S[532])) / CS_20));
if (((((i_218 >= 0d) && (j_219 >= 0d)) && (i_218 < J.N(J.Get(R_217, N.cols, ref S[534])))) && (j_219 < J.Gn(R_217, N.nr, ref S[536])))) { return J.O(L14, R_217, i_218, j_219);
}
} } }
return Val.Null;
}
public static Val Gliss_46_blockAt(Val self, Val R_220, Val i_221, Val j_222, Val not_223) { return J.M(J.Get(self, N.blocks, ref S[537]), N.find, ref S[538], J.F1((_26, b_224) => (J.T(out Val t36, (Val)((((!J.Eq(b_224, not_223) && !J.T(J.Get(b_224, N.gone, ref S[539]))) && (J.Gn(b_224, N.sinkT, ref S[541]) <= 0d)) && J.Eq(J.Get(b_224, N.R, ref S[542]), R_220)))) ? (J.T(out Val t38, (Val)((J.Eq(J.Get(b_224, N.i, ref S[543]), i_221) && J.Eq(J.Get(b_224, N.j, ref S[544]), j_222)))) ? t38 : (J.T(out Val t40, (J.T(out Val t41, (J.T(out Val t42, J.Get(b_224, N.dir, ref S[545])) ? (Val)((J.N(J.Get(b_224, N.t, ref S[547])) > 0d)) : t42)) ? (Val)(J.Eq(J.Add(J.Get(b_224, N.i, ref S[548]), J.At(J.Get(b_224, N.dir, ref S[549]), 0d)), i_221)) : t41)) ? (Val)(J.Eq(J.Add(J.Get(b_224, N.j, ref S[550]), J.At(J.Get(b_224, N.dir, ref S[551]), 1d)), j_222)) : t40)) : t36)));
}
public static Val Gliss_46_studAt(Val self, Val R_225, Val i_226, Val j_227) { return J.M(J.Get(self, N.studs, ref S[552]), N.find, ref S[553], J.F1((_28, u_228) => (Val)((((J.Eq(J.Get(u_228, N.R, ref S[554]), R_225) && J.Eq(J.Get(u_228, N.i, ref S[555]), i_226)) && J.Eq(J.Get(u_228, N.j, ref S[556]), j_227)) && (J.N(J.Get(u_228, N.h, ref S[558])) > 0.3d)))));
}
public static Val Gliss_46_blocked(Val self, Val R_229, Val i_230, Val j_231, Val b_232) { Val k_233 = J.M(self, N.kind, ref S[559], R_229, i_230, j_231);
if ((J.Eq(k_233, (Val)("#")) || J.Eq(k_233, (Val)(" ")))) { return (Val)(true);
}
if ((J.T(J.M(self, N.blockAt, ref S[560], R_229, i_230, j_231, b_232)) || J.T(J.M(self, N.studAt, ref S[561], R_229, i_230, j_231)))) { return (Val)(true);
}
Val p_234 = J.M(self, N.cellPos, ref S[562], R_229, i_230, j_231);
{ Arr t44 = J.It(J.Get(J.Get(J.Get(self, N.G, ref S[563]), N.spells, ref S[564]), N.pillars, ref S[565])); for (int it44 = 0; it44 < t44.n; it44++) { Val q_235 = t44.a[it44];
{ if ((((J.Gn(q_235, N.life, ref S[567]) > 0d) && (J.N(J.Get(q_235, N.top, ref S[570])) > (J.Yn(R_229, ref S[571]) + 0.6d))) && (Lib.Hypot((J.Xn(q_235, ref S[577]) - J.Xn(p_234, ref S[578])), (J.Zn(q_235, ref S[579]) - J.Zn(p_234, ref S[580]))) < (J.Gn(q_235, N.r, ref S[581]) + 1.1d)))) { return (Val)(true);
}
} } }
return (Val)(false);
}
public static Val Gliss_46_push(Val self, Val b_236, Val d_237) { if (((J.T(J.Get(b_236, N.dir, ref S[582])) || (J.Gn(b_236, N.sinkT, ref S[584]) > 0d)) || J.T(J.Get(b_236, N.gone, ref S[585])))) { return (Val)(false);
}
Val t45 = d_237;
Val di_238 = J.At(t45, 0d);
Val dj_239 = J.At(t45, 1d);
if (J.T(J.M(self, N.blocked, ref S[586], J.Get(b_236, N.R, ref S[587]), J.Add(J.Get(b_236, N.i, ref S[588]), di_238), J.Add(J.Get(b_236, N.j, ref S[589]), dj_239), b_236))) { _ = M_audio.sfx_20((Val)("thud"), default(Val));
_ = M_fx.burst_22(J.M(J.M(J.M(self, N.bpos, ref S[590], b_236), N.clone, ref S[591]), N.setY, ref S[592], (J.Yn(b_236, ref S[593]) + 1.2d)), J.O(L15, 10d, 14677247d, 3d, 0.4d, 0.4d));
_ = J.M(J.Get(self, N.G, ref S[594]), N.hintOnce, ref S[595], "gliss-stuck", "Something stops it that way. A block slides until it meets rock, another block or a stud.", 8d);
return (Val)(false);
}
_ = J.Set(b_236, N.dir, ref S[596], d_237);
_ = J.Set(b_236, N.t, ref S[597], 0d);
_ = J.Set(b_236, N.pushT, ref S[599], J.Get(self, N.t, ref S[598]));
_ = M_audio.sfx_20((Val)("ice"), default(Val));
_ = M_audio.sfx_20((Val)("gust"), default(Val));
_ = J.M(J.Get(self, N.G, ref S[600]), N.hintOnce, ref S[601], "gliss-slide", "It slides until something stops it. It stops on snow and on a plate, and it sinks in open water.", 9d);
return (Val)(true);
}
public static Val Gliss_46_stepBlock(Val self, Val b_240, Val dt_241) { Val R_242 = J.Get(b_240, N.R, ref S[602]);
if ((J.Gn(b_240, N.sinkT, ref S[604]) > 0d)) { _ = J.Set(b_240, N.sinkT, ref S[606], (J.Gn(b_240, N.sinkT, ref S[605]) - J.N(dt_241)));
_ = J.Set(b_240, N.y, ref S[609], (J.Yn(R_242, ref S[607]) - ((1d - (Lib.Max(0d, J.Gn(b_240, N.sinkT, ref S[608])) / SINK_T_33)) * (BH_22 + 0.4d))));
if ((J.Gn(b_240, N.sinkT, ref S[611]) <= 0d)) { _ = J.Set(b_240, N.gone, ref S[612], true);
_ = J.Set(b_240, N.backT, ref S[613], BACK_T_34);
}
return default(Val);
}
if (J.T(J.Get(b_240, N.gone, ref S[614]))) { if ((((J.Set(b_240, N.backT, ref S[618], (J.N(J.Get(b_240, N.backT, ref S[617])) - J.N(dt_241))) <= 0d) && !J.T(J.M(self, N.blockAt, ref S[619], R_242, J.At(J.Get(b_240, N.home, ref S[620]), 0d), J.At(J.Get(b_240, N.home, ref S[621]), 1d), b_240))) && !J.T(J.M(self, N.studAt, ref S[622], R_242, J.At(J.Get(b_240, N.home, ref S[623]), 0d), J.At(J.Get(b_240, N.home, ref S[624]), 1d))))) { _ = J.M(self, N.respawn, ref S[625], b_240);
}
return default(Val);
}
if (!J.T(J.Get(b_240, N.dir, ref S[626]))) { return default(Val);
}
Val t46 = J.Get(b_240, N.dir, ref S[627]);
Val di_243 = J.At(t46, 0d);
Val dj_244 = J.At(t46, 1d);
if (((J.N(J.Get(b_240, N.t, ref S[629])) > 0d) && J.T(J.M(self, N.blocked, ref S[630], R_242, J.Add(J.Get(b_240, N.i, ref S[631]), di_243), J.Add(J.Get(b_240, N.j, ref S[632]), dj_244), b_240)))) { _ = J.M(self, N.caught, ref S[633], b_240);
_ = J.Set(b_240, N.dir, ref S[634], Val.Null);
_ = J.Set(b_240, N.t, ref S[635], 0d);
_ = M_audio.sfx_20((Val)("thud"), default(Val));
return default(Val);
}
_ = J.Set(b_240, N.t, ref S[637], J.Add(J.Get(b_240, N.t, ref S[636]), (Val)(((SLIDE_V_23 * J.N(dt_241)) / CS_20))));
while ((J.T(J.Get(b_240, N.dir, ref S[638])) && (J.N(J.Get(b_240, N.t, ref S[640])) >= 1d))) { _ = J.Set(b_240, N.i, ref S[642], J.Add(J.Get(b_240, N.i, ref S[641]), di_243));
_ = J.Set(b_240, N.j, ref S[644], J.Add(J.Get(b_240, N.j, ref S[643]), dj_244));
_ = J.Set(b_240, N.t, ref S[646], (J.N(J.Get(b_240, N.t, ref S[645])) - 1d));
Val k_245 = J.M(self, N.kind, ref S[647], R_242, J.Get(b_240, N.i, ref S[648]), J.Get(b_240, N.j, ref S[649]));
if ((J.Eq(k_245, (Val)("~")) || J.Eq(k_245, (Val)("o")))) { _ = J.M(self, N.sink, ref S[650], b_240);
return default(Val);
}
if ((J.Eq(k_245, (Val)("s")) || J.Eq(k_245, (Val)("P")))) { _ = J.Set(b_240, N.dir, ref S[651], Val.Null);
_ = J.Set(b_240, N.t, ref S[652], 0d);
_ = M_audio.sfx_20((Val)("thud"), default(Val));
_ = M_fx.burst_22(J.M(J.M(J.M(self, N.bpos, ref S[653], b_240), N.clone, ref S[654]), N.setY, ref S[655], (J.Yn(b_240, ref S[656]) + 0.4d)), J.O(L16, 12d, 16054527d, 3d, 0.5d, 0.45d, true));
return default(Val);
}
if (J.T(J.M(self, N.blocked, ref S[657], R_242, J.Add(J.Get(b_240, N.i, ref S[658]), di_243), J.Add(J.Get(b_240, N.j, ref S[659]), dj_244), b_240))) { _ = J.M(self, N.caught, ref S[660], b_240);
_ = J.Set(b_240, N.dir, ref S[661], Val.Null);
_ = J.Set(b_240, N.t, ref S[662], 0d);
_ = M_audio.sfx_20((Val)("thud"), default(Val));
_ = M_input.rumble_8(0.3d, 0.2d, 80d);
return default(Val);
}
}
return default(Val);
}
public static Val Gliss_46_caught(Val self, Val b_246) { Val u_247 = J.M(self, N.studAt, ref S[663], J.Get(b_246, N.R, ref S[664]), J.Add(J.Get(b_246, N.i, ref S[665]), J.At(J.Get(b_246, N.dir, ref S[666]), 0d)), J.Add(J.Get(b_246, N.j, ref S[667]), J.At(J.Get(b_246, N.dir, ref S[668]), 1d)));
if ((J.T(u_247) && J.Gt(J.Get(u_247, N.born, ref S[671]), J.Get(b_246, N.pushT, ref S[672])))) { _ = J.Set(self, N.feat, ref S[673], true);
}
return default(Val);
}
public static Val Gliss_46_sink(Val self, Val b_248) { Val R_249 = J.Get(b_248, N.R, ref S[674]);
Val n_250 = J.M(self, N.idx, ref S[675], R_249, J.Get(b_248, N.i, ref S[676]), J.Get(b_248, N.j, ref S[677]));
_ = J.Set(b_248, N.dir, ref S[678], Val.Null);
_ = J.Set(b_248, N.t, ref S[679], 0d);
_ = J.Set(b_248, N.sinkT, ref S[680], SINK_T_33);
_ = J.SetK(J.Get(R_249, N.plug, ref S[682]), n_250, 1d);
_ = J.Set(self, N.dirty, ref S[683], true);
_ = M_audio.sfx_20((Val)("splash"), default(Val));
_ = M_fx.burst_22(J.M(J.M(self, N.cellPos, ref S[684], R_249, J.Get(b_248, N.i, ref S[685]), J.Get(b_248, N.j, ref S[686])), N.setY, ref S[687], (J.Yn(R_249, ref S[688]) + 0.3d)), J.O(L17, 40d, 13627391d, 6d, 0.8d, 0.55d, 3d));
_ = J.M(J.Get(self, N.G, ref S[689]), N.hintOnce, ref S[690], "gliss-plug", "It sank and plugged the hole with ice. A new block forms where it started.", 9d);
return default(Val);
}
public static Val Gliss_46_respawn(Val self, Val b_251) { _ = J.Set(b_251, N.gone, ref S[691], false);
_ = J.Set(b_251, N.sinkT, ref S[692], 0d);
_ = J.Set(b_251, N.dir, ref S[693], Val.Null);
_ = J.Set(b_251, N.t, ref S[694], 0d);
_ = J.Set(b_251, N.i, ref S[696], J.At(J.Get(b_251, N.home, ref S[695]), 0d));
_ = J.Set(b_251, N.j, ref S[698], J.At(J.Get(b_251, N.home, ref S[697]), 1d));
_ = J.Set(b_251, N.y, ref S[701], J.Y(J.Get(b_251, N.R, ref S[699]), ref S[700]));
_ = M_audio.sfx_20((Val)("ice"), default(Val));
_ = M_fx.burst_22(J.M(J.M(J.M(self, N.bpos, ref S[702], b_251), N.clone, ref S[703]), N.setY, ref S[704], (J.Yn(b_251, ref S[705]) + 1.2d)), J.O(L15, 24d, 14677247d, 4d, 0.6d, 0.45d));
return default(Val);
}
public static Val Gliss_46_melt(Val self, Val b_252) { if ((J.T(J.Get(b_252, N.gone, ref S[706])) || (J.Gn(b_252, N.sinkT, ref S[708]) > 0d))) { return default(Val);
}
_ = M_audio.sfx_20((Val)("burn"), default(Val));
_ = M_fx.burst_22(J.M(J.M(J.M(self, N.bpos, ref S[709], b_252), N.clone, ref S[710]), N.setY, ref S[711], (J.Yn(b_252, ref S[712]) + 1.2d)), J.O(L17, 30d, 13627391d, 5d, 0.7d, 0.5d, 2d));
_ = J.Set(b_252, N.gone, ref S[713], true);
_ = J.Set(b_252, N.dir, ref S[714], Val.Null);
_ = J.Set(b_252, N.t, ref S[715], 0d);
_ = J.Set(b_252, N.backT, ref S[716], 1.2d);
_ = J.M(J.Get(self, N.G, ref S[717]), N.hintOnce, ref S[718], "gliss-melt", "Melted. A new block freezes where it started.", 7d);
return default(Val);
}
public static Val Gliss_46_stud(Val self, Val R_253, Val i_254, Val j_255, Val p_256) { Val G_257 = J.Get(self, N.G, ref S[719]);
Val x_258 = default(Val);
Val z_259 = default(Val);
Val y_260 = default(Val);
if (J.T(R_253)) { Val k_263 = J.M(self, N.kind, ref S[720], R_253, i_254, j_255);
if ((J.Eq(k_263, (Val)("~")) || J.Eq(k_263, (Val)("o")))) { _ = J.M(G_257, N.hintOnce, ref S[721], "gliss-deep", "Open water: a stud cannot rise through it. Freeze it first.", 8d);
_ = M_audio.sfx_20((Val)("splash"), default(Val));
return (Val)(true);
}
if ((J.Eq(k_263, (Val)("#")) || J.T(J.M(self, N.blockAt, ref S[722], R_253, i_254, j_255)))) { _ = M_fx.burst_22(J.M(J.M(self, N.cellPos, ref S[723], R_253, i_254, j_255), N.setY, ref S[724], (J.Yn(R_253, ref S[725]) + 0.4d)), J.O(L15, 10d, 14674160d, 3d, 0.4d, 0.4d));
return (Val)(true);
}
Val c_264 = J.M(self, N.cellPos, ref S[726], R_253, i_254, j_255);
_ = (x_258 = J.X(c_264, ref S[727]));
_ = (z_259 = J.Z(c_264, ref S[728]));
_ = (y_260 = J.Y(R_253, ref S[729]));
Val old_265 = J.M(self, N.studAt, ref S[730], R_253, i_254, j_255);
if (J.T(old_265)) { _ = J.Set(old_265, N.life, ref S[731], STUD_T_28);
return (Val)(true);
}
} else { _ = (x_258 = J.X(p_256, ref S[732]));
_ = (z_259 = J.Z(p_256, ref S[733]));
_ = (y_260 = J.Add(J.Y(M_world.GLISS_54, ref S[734]), J.Get(M_world.GL_104, N.ice, ref S[735])));
}
if ((J.Len(J.Get(self, N.studs, ref S[737])) >= MAX_STUD_29)) { Val o_266 = J.M(J.Get(self, N.studs, ref S[738]), N.reduce, ref S[739], J.F2((_37, a_267, u_268) => ((J.Gn(u_268, N.life, ref S[742]) < J.Gn(a_267, N.life, ref S[743])) ? u_268 : a_267)));
_ = J.Set(o_266, N.life, ref S[745], Lib.Min(J.Gn(o_266, N.life, ref S[744]), 0.01d));
}
Val m_261 = J.M(self, N.lv, ref S[746], (Val)new Three.Mesh((Val)new Three.CylinderGeometry(1.2d, 1.45d, (STUD_H_27 + 1d), 7d), J.Get(self, N.rockM, ref S[747])));
_ = J.Set(m_261, N.castShadow, ref S[748], true);
Val u_262 = J.O(L18, R_253, i_254, j_255, x_258, z_259, y_260, 0d, STUD_T_28, m_261, J.Get(self, N.t, ref S[749]));
_ = J.Set(u_262, N.pf, ref S[750], J.O(L19, x_258, z_259, 1.3d, y_260, (J.N(y_260) - 0.45d), true, 0d));
_ = J.M(J.Get(G_257, N.platforms, ref S[751]), N.push, ref S[752], J.Get(u_262, N.pf, ref S[753]));
_ = J.Set(u_262, N.cc, ref S[754], J.O(L4, x_258, z_259, 1.25d, y_260, (J.N(y_260) - 1d)));
_ = J.M(M_world.colliders_155, N.push, ref S[755], J.Get(u_262, N.cc, ref S[756]));
_ = J.M(J.Get(self, N.studs, ref S[757]), N.push, ref S[758], u_262);
_ = M_audio.sfx_20((Val)("terra"), default(Val));
_ = J.M(G_257, N.shake, ref S[759], 0.2d);
_ = M_fx.burst_22(J.M(v3_38, N.set, ref S[760], x_258, J.Add(y_260, (Val)(0.3d)), z_259), J.O(L16, 26d, 14674160d, 5d, 0.6d, 0.5d, true));
_ = J.M(G_257, N.hintOnce, ref S[761], "gliss-stud", "On the ice, Terra raises only a stud from the lake bed: short, but a block stops against it.", 9d);
return (Val)(true);
}
public static Val Gliss_46_freeze(Val self, Val R_269, Val i_270, Val j_271) { double n_272 = 0d;
{ double b_273 = (-1d);
for (; (b_273 <= 1d); b_273++) { { { double a_274 = (-1d);
for (; (a_274 <= 1d); a_274++) { { Val ii_275 = J.Add(i_270, (Val)(a_274));
Val jj_276 = J.Add(j_271, (Val)(b_273));
if (((((J.N(ii_275) < 0d) || (J.N(jj_276) < 0d)) || J.Ge(ii_275, J.Get(R_269, N.cols, ref S[763]))) || (J.N(jj_276) >= J.Gn(R_269, N.nr, ref S[765])))) { continue;
}
Val c_277 = J.GetK(J.GetK(J.Get(R_269, N.@base, ref S[766]), jj_276), ii_275);
Val q_278 = J.M(self, N.idx, ref S[767], R_269, ii_275, jj_276);
if ((J.Eq(c_277, (Val)("~")) && !J.T(J.GetK(J.Get(R_269, N.plug, ref S[768]), q_278)))) { _ = J.SetK(J.Get(R_269, N.t, ref S[770]), q_278, FREEZE_T_31);
n_272++;
}
} } }
} } }
if (J.T(n_272)) { _ = J.Set(self, N.dirty, ref S[771], true);
_ = M_audio.sfx_20((Val)("ice"), default(Val));
_ = M_fx.burst_22(J.M(J.M(self, N.cellPos, ref S[772], R_269, i_270, j_271), N.setY, ref S[773], (J.Yn(R_269, ref S[774]) + 0.3d)), J.O(L16, 30d, 15268095d, 5d, 0.6d, 0.5d, true));
_ = J.M(J.Get(self, N.G, ref S[775]), N.hintOnce, ref S[776], "gliss-freeze", "The water froze where the splash landed, but new ice does not last. Hurry across.", 9d);
}
return (Val)(n_272);
}
public static Val Gliss_46_lampOpen(Val self, Val i_279) { Val p_280 = J.Get(J.Get(J.Get(self, N.G, ref S[777]), N.player, ref S[778]), N.pos, ref S[779]);
Val l_281 = J.GetK(J.Get(self, N.lamps, ref S[780]), i_279);
return (Val)((J.Eq(i_279, (Val)(0d)) ? ((Lib.Hypot((J.Xn(p_280, ref S[787]) - J.Xn(J.Get(l_281, N.pos, ref S[788]), ref S[789])), (J.Zn(p_280, ref S[790]) - J.Zn(J.Get(l_281, N.pos, ref S[791]), ref S[792]))) < 4d) && (Math.Abs((J.Yn(p_280, ref S[796]) - J.Yn(J.Get(l_281, N.pos, ref S[797]), ref S[798]))) < 1.6d)) : (J.N(J.At(J.Get(self, N.cageK, ref S[800]), (J.N(i_279) - 1d))) > 0.8d)));
}
public static Val Gliss_46_onPlate(Val self, Val b_282) { return (J.T(out Val t49, (Val)(!J.T(J.Get(b_282, N.dir, ref S[801])))) ? J.M(J.Get(self, N.plates, ref S[802]), N.some, ref S[803], J.F1((_41, q_283) => (Val)(((J.Eq(J.Get(q_283, N.R, ref S[804]), J.Get(b_282, N.R, ref S[805])) && J.Eq(J.Get(q_283, N.i, ref S[806]), J.Get(b_282, N.i, ref S[807]))) && J.Eq(J.Get(q_283, N.j, ref S[808]), J.Get(b_282, N.j, ref S[809])))))) : t49);
}
public static Val Gliss_46_riding(Val self) { Val on_284 = J.Get(J.Get(J.Get(self, N.G, ref S[810]), N.player, ref S[811]), N.standingOn, ref S[812]);
return (J.T(out Val t51, (J.NN(out Val t52, on_284) ? J.Get(t52, N.iceBlock, ref S[813]) : default(Val))) ? t51 : Val.Null);
}
public static Val Gliss_46_look(Val self, Val q_285) { Val G_286 = J.Get(self, N.G, ref S[814]);
Val p_287 = J.Get(J.Get(G_286, N.player, ref S[815]), N.pos, ref S[816]);
_ = J.M(cf_39, N.set, ref S[817], (-Lib.Sin(J.Gn(J.Get(G_286, N.cam, ref S[818]), N.yaw, ref S[819]))), 0d, (-Lib.Cos(J.Gn(J.Get(G_286, N.cam, ref S[820]), N.yaw, ref S[821]))));
double dx_288 = (J.Xn(q_285, ref S[822]) - J.Xn(p_287, ref S[823]));
double dz_289 = (J.Zn(q_285, ref S[824]) - J.Zn(p_287, ref S[825]));
double d_290 = (J.T(out double t53, Lib.Hypot(dx_288, dz_289)) ? t53 : 1d);
return (Val)((((dx_288 * J.Xn(cf_39, ref S[826])) + (dz_289 * J.Zn(cf_39, ref S[827]))) / d_290));
}
public static Val Gliss_46_here(Val self) { return (Val)(J.Eq(J.Get(J.Get(self, N.G, ref S[828]), N.level, ref S[829]), (Val)("gliss")));
}
public static Val Gliss_46_fireAt(Val self, Val pos_291, Val r_292) { if (!J.T(J.M(self, N.here, ref S[830]))) { return (Val)(false);
}
Val S_293 = J.Get(J.Get(J.Get(self, N.G, ref S[831]), N.state, ref S[832]), N.gliss, ref S[833]);
{ Arr t54 = J.It(J.Get(self, N.lamps, ref S[834])); for (int it54 = 0; it54 < t54.n; it54++) { Val l_296 = t54.a[it54];
{ if (((!J.T(J.GetK(J.Get(S_293, N.lamps, ref S[835]), J.Get(l_296, N.i, ref S[836]))) && J.T(J.M(self, N.lampOpen, ref S[837], J.Get(l_296, N.i, ref S[838])))) && (J.N(J.M(pos_291, N.distanceTo, ref S[842], J.Get(J.Get(l_296, N.lamp, ref S[843]), N.top, ref S[844]))) < J.N(J.Add((Val)(1.6d), r_292))))) { _ = J.M(self, N.lightLamp, ref S[845], J.Get(l_296, N.i, ref S[846]));
return (Val)(true);
}
} } }
if (J.T(J.M(self, N.cageHit, ref S[847], pos_291))) { return (Val)(true);
}
{ Arr t55 = J.It(J.Get(self, N.blocks, ref S[848])); for (int it55 = 0; it55 < t55.n; it55++) { Val b_297 = t55.a[it55];
{ if (((!J.T(J.Get(b_297, N.gone, ref S[849])) && (J.Gn(b_297, N.sinkT, ref S[851]) <= 0d)) && (J.N(J.M(pos_291, N.distanceTo, ref S[857], J.M(J.M(v3_38, N.copy, ref S[858], J.M(self, N.bpos, ref S[859], b_297)), N.setY, ref S[860], (J.Yn(b_297, ref S[861]) + (BH_22 / 2d))))) < J.N(J.Add((Val)(1.7d), r_292))))) { if ((!J.Eq(J.M(self, N.riding, ref S[862]), b_297) && !J.T(J.M(self, N.onPlate, ref S[863], b_297)))) { _ = J.M(self, N.melt, ref S[864], b_297);
}
return (Val)(true);
}
} } }
Val c_294 = J.M(self, N.cellAt, ref S[865], J.X(pos_291, ref S[866]), J.Z(pos_291, ref S[867]), (J.Yn(pos_291, ref S[868]) - 0.6d));
if ((!J.T(c_294) || (J.Yn(pos_291, ref S[872]) > (J.Yn(J.Get(c_294, N.R, ref S[873]), ref S[874]) + 1.2d)))) { return (Val)(false);
}
Val t56 = c_294;
Val R_295 = J.Get(t56, N.R, ref S[875]);
{ double b_298 = (-1d);
for (; (b_298 <= 1d); b_298++) { { { double a_299 = (-1d);
for (; (a_299 <= 1d); a_299++) { { Val i_300 = J.Add(J.Get(c_294, N.i, ref S[876]), (Val)(a_299));
Val j_301 = J.Add(J.Get(c_294, N.j, ref S[877]), (Val)(b_298));
if (((((J.N(i_300) < 0d) || (J.N(j_301) < 0d)) || J.Ge(i_300, J.Get(R_295, N.cols, ref S[879]))) || (J.N(j_301) >= J.Gn(R_295, N.nr, ref S[881])))) { continue;
}
Val q_302 = J.M(self, N.cellPos, ref S[882], R_295, i_300, j_301);
if ((Lib.Hypot((J.Xn(q_302, ref S[887]) - J.Xn(pos_291, ref S[888])), (J.Zn(q_302, ref S[889]) - J.Zn(pos_291, ref S[890]))) > J.N(J.Add((Val)(1.6d), r_292)))) { continue;
}
Val k_303 = J.M(self, N.kind, ref S[891], R_295, i_300, j_301);
Val n_304 = J.M(self, N.idx, ref S[892], R_295, i_300, j_301);
if (J.Eq(k_303, (Val)("s"))) { _ = J.SetK(J.Get(R_295, N.t, ref S[894]), n_304, MELT_T_32);
_ = J.Set(self, N.dirty, ref S[895], true);
_ = M_audio.sfx_20((Val)("burn"), default(Val));
_ = M_fx.burst_22(J.M(q_302, N.setY, ref S[896], (J.Yn(R_295, ref S[897]) + 0.6d)), J.O(L17, 30d, 16767136d, 4d, 0.6d, 0.5d, 2d));
_ = J.M(J.Get(self, N.G, ref S[898]), N.hintOnce, ref S[899], "gliss-drift", "The drift melted to ice: a block slides on over it now. The snow drifts back after a while.", 9d);
return (Val)(true);
}
if (J.Eq(k_303, (Val)("c"))) { _ = J.SetK(J.Get(R_295, N.t, ref S[901]), n_304, MELT_T_32);
_ = J.Set(self, N.dirty, ref S[902], true);
_ = M_audio.sfx_20((Val)("splash"), default(Val));
_ = M_fx.burst_22(J.M(q_302, N.setY, ref S[903], (J.Yn(R_295, ref S[904]) + 0.3d)), J.O(L17, 30d, 13627391d, 4d, 0.6d, 0.5d, 2d));
return (Val)(true);
}
if (J.Eq(k_303, (Val)("f"))) { _ = J.SetK(J.Get(R_295, N.t, ref S[906]), n_304, 0.001d);
_ = J.Set(self, N.dirty, ref S[907], true);
_ = M_audio.sfx_20((Val)("splash"), default(Val));
return (Val)(true);
}
} } }
} } }
return (Val)(false);
}
public static Val Gliss_46_waterAt(Val self, Val pos_305, Val r_306) { if (!J.T(J.M(self, N.here, ref S[908]))) { return (Val)(false);
}
if (J.T(J.M(self, N.cageHit, ref S[909], pos_305))) { return (Val)(true);
}
Val c_307 = J.M(self, N.cellAt, ref S[910], J.X(pos_305, ref S[911]), J.Z(pos_305, ref S[912]), (J.Yn(pos_305, ref S[913]) - 0.6d));
if ((!J.T(c_307) || (J.Yn(pos_305, ref S[917]) > (J.Yn(J.Get(c_307, N.R, ref S[918]), ref S[919]) + 1.4d)))) { return (Val)(false);
}
Val k_308 = J.M(self, N.kind, ref S[920], J.Get(c_307, N.R, ref S[921]), J.Get(c_307, N.i, ref S[922]), J.Get(c_307, N.j, ref S[923]));
if (J.Eq(k_308, (Val)("o"))) { _ = J.M(J.Get(self, N.G, ref S[924]), N.hintOnce, ref S[925], "gliss-spring", "A warm spring: it never freezes. Only a sunk block fills it.", 8d);
return (Val)(true);
}
return (Val)(((J.N(J.M(self, N.freeze, ref S[930], J.Get(c_307, N.R, ref S[931]), J.Get(c_307, N.i, ref S[932]), J.Get(c_307, N.j, ref S[933]))) > 0d) || J.Eq(k_308, (Val)("~"))));
}
public static Val Gliss_46_cageHit(Val self, Val pos_309) { { double i_310 = 0d;
for (; (i_310 < 2d); i_310++) { { Val C_311 = J.At(J.Get(self, N.cages, ref S[934]), i_310);
if (((((J.N(J.At(J.Get(self, N.cageK, ref S[936]), i_310)) < 0.8d) && (Math.Abs((Lib.Hypot((J.Xn(pos_309, ref S[943]) - J.Xn(J.Get(C_311, N.at, ref S[944]), ref S[945])), (J.Zn(pos_309, ref S[946]) - J.Zn(J.Get(C_311, N.at, ref S[947]), ref S[948]))) - 1.6d)) < 0.5d)) && (J.Yn(pos_309, ref S[953]) < ((J.Yn(J.Get(C_311, N.at, ref S[954]), ref S[955]) + 4.4d) + (J.N(J.At(J.Get(self, N.cageK, ref S[956]), i_310)) * 5d)))) && (J.Yn(pos_309, ref S[960]) > (J.Yn(J.Get(C_311, N.at, ref S[961]), ref S[962]) - 0.5d)))) { return (Val)(true);
}
} } }
return (Val)(false);
}
public static Val Gliss_46_solidHit(Val self, Val pos_312) { if (!J.T(J.M(self, N.here, ref S[963]))) { return (Val)(false);
}
if (J.T(J.M(self, N.cageHit, ref S[964], pos_312))) { return (Val)(true);
}
{ Val c_313 = J.M(self, N.cellAt, ref S[965], J.X(pos_312, ref S[966]), J.Z(pos_312, ref S[967]), J.Y(pos_312, ref S[968]));
if ((J.T(c_313) && (J.Yn(pos_312, ref S[972]) < (J.Yn(J.Get(c_313, N.R, ref S[973]), ref S[974]) + 0.2d)))) { return (Val)(true);
}
}
{ Arr t61 = J.It(J.Get(self, N.blocks, ref S[975])); for (int it61 = 0; it61 < t61.n; it61++) { Val b_314 = t61.a[it61];
{ if (((!J.T(J.Get(b_314, N.gone, ref S[976])) && (J.Gn(b_314, N.sinkT, ref S[978]) <= 0d)) && (J.N(J.M(pos_312, N.distanceTo, ref S[984], J.M(J.M(v3_38, N.copy, ref S[985], J.M(self, N.bpos, ref S[986], b_314)), N.setY, ref S[987], (J.Yn(b_314, ref S[988]) + (BH_22 / 2d))))) < 1.5d))) { return (Val)(true);
}
} } }
return (Val)(false);
}
public static Val Gliss_46_gust(Val self, Val pl_315, Val f_316) { if ((!J.T(J.M(self, N.here, ref S[989])) || J.T((J.NN(out Val t62, J.Get(J.Get(self, N.G, ref S[990]), N.ray, ref S[991])) ? J.Get(t62, N.riding, ref S[992]) : default(Val))))) { return default(Val);
}
Val on_317 = J.M(self, N.riding, ref S[993]);
if (J.T(on_317)) { _ = J.M(self, N.push, ref S[994], on_317, ((Math.Abs(J.Xn(f_316, ref S[997])) > Math.Abs(J.Zn(f_316, ref S[998]))) ? J.A(Lib.Sign(J.Xn(f_316, ref S[999])), 0d) : J.A(0d, Lib.Sign(J.Zn(f_316, ref S[1000])))));
return default(Val);
}
Val p_318 = J.Get(pl_315, N.pos, ref S[1001]);
Val best_319 = Val.Null;
double bd_320 = GUST_R_35;
{ Arr t63 = J.It(J.Get(self, N.blocks, ref S[1002])); for (int it63 = 0; it63 < t63.n; it63++) { Val b_324 = t63.a[it63];
{ if (((J.T(J.Get(b_324, N.gone, ref S[1003])) || (J.Gn(b_324, N.sinkT, ref S[1005]) > 0d)) || J.T(J.Get(b_324, N.dir, ref S[1006])))) { continue;
}
Val q_325 = J.M(self, N.bpos, ref S[1007], b_324);
double dx_326 = (J.Xn(q_325, ref S[1008]) - J.Xn(p_318, ref S[1009]));
double dz_327 = (J.Zn(q_325, ref S[1010]) - J.Zn(p_318, ref S[1011]));
double d_328 = Lib.Hypot(dx_326, dz_327);
if (((d_328 >= bd_320) || (Math.Abs((J.Yn(b_324, ref S[1014]) - J.Yn(p_318, ref S[1015]))) > 4d))) { continue;
}
if (((d_328 > 2.4d) && ((((dx_326 * J.Xn(f_316, ref S[1018])) + (dz_327 * J.Zn(f_316, ref S[1019]))) / d_328) < 0.6d))) { continue;
}
if ((J.T(J.Get(J.Get(b_324, N.R, ref S[1020]), N.wall, ref S[1021])) && !J.T(J.M(self, N.sight, ref S[1022], J.Get(b_324, N.R, ref S[1023]), p_318, q_325)))) { continue;
}
_ = (bd_320 = d_328);
_ = (best_319 = b_324);
} } }
if (!J.T(best_319)) { return default(Val);
}
Val q_321 = J.M(J.M(self, N.bpos, ref S[1024], best_319), N.clone, ref S[1025]);
double dx_322 = (J.Xn(q_321, ref S[1026]) - J.Xn(p_318, ref S[1027]));
double dz_323 = (J.Zn(q_321, ref S[1028]) - J.Zn(p_318, ref S[1029]));
_ = J.M(self, N.push, ref S[1030], best_319, ((Math.Abs(dx_322) > Math.Abs(dz_323)) ? J.A(Lib.Sign(dx_322), 0d) : J.A(0d, Lib.Sign(dz_323))));
return default(Val);
}
public static Val Gliss_46_sight(Val self, Val R_329, Val p_330, Val q_331) { double n_332 = Math.Ceiling((Lib.Hypot((J.Xn(q_331, ref S[1031]) - J.Xn(p_330, ref S[1032])), (J.Zn(q_331, ref S[1033]) - J.Zn(p_330, ref S[1034]))) / 0.8d));
{ double k_333 = 1d;
for (; (k_333 < n_332); k_333++) { { double x_334 = (J.Xn(p_330, ref S[1035]) + (((J.Xn(q_331, ref S[1036]) - J.Xn(p_330, ref S[1037])) * k_333) / n_332));
double z_335 = (J.Zn(p_330, ref S[1038]) + (((J.Zn(q_331, ref S[1039]) - J.Zn(p_330, ref S[1040])) * k_333) / n_332));
double i_336 = Math.Floor(((x_334 - J.Gn(R_329, N.x0, ref S[1041])) / CS_20));
double j_337 = Math.Floor(((z_335 - J.Gn(R_329, N.z0, ref S[1042])) / CS_20));
if ((((((i_336 >= 0d) && (j_337 >= 0d)) && (i_336 < J.N(J.Get(R_329, N.cols, ref S[1044])))) && (j_337 < J.Gn(R_329, N.nr, ref S[1046]))) && J.Eq(J.At(J.At(J.Get(R_329, N.@base, ref S[1047]), j_337), i_336), (Val)("#")))) { return (Val)(false);
}
} } }
return (Val)(true);
}
public static Val Gliss_46_terraAt(Val self, Val t_338) { if (!J.T(J.M(self, N.here, ref S[1048]))) { return (Val)(false);
}
Val c_339 = J.M(self, N.cellAt, ref S[1049], J.X(t_338, ref S[1050]), J.Z(t_338, ref S[1051]), J.Y(t_338, ref S[1052]));
if (J.T(c_339)) { return J.M(self, N.stud, ref S[1053], J.Get(c_339, N.R, ref S[1054]), J.Get(c_339, N.i, ref S[1055]), J.Get(c_339, N.j, ref S[1056]));
}
if ((M_world.glissOnIce_108(J.Xn(t_338, ref S[1057]), J.Zn(t_338, ref S[1058])) && (Math.Abs((J.Yn(t_338, ref S[1062]) - J.N(J.Add(J.Y(M_world.GLISS_54, ref S[1063]), J.Get(M_world.GL_104, N.ice, ref S[1064]))))) < 1.2d))) { return J.M(self, N.stud, ref S[1065], Val.Null, 0d, 0d, t_338);
}
return (Val)(false);
}
public static Val Gliss_46_terraHere(Val self, Val p_340) { if (!J.T(J.M(self, N.here, ref S[1066]))) { return (Val)(false);
}
Val c_341 = J.M(self, N.cellAt, ref S[1067], J.X(p_340, ref S[1068]), J.Z(p_340, ref S[1069]), J.Y(p_340, ref S[1070]));
if (J.T(c_341)) { return J.M(self, N.stud, ref S[1071], J.Get(c_341, N.R, ref S[1072]), J.Get(c_341, N.i, ref S[1073]), J.Get(c_341, N.j, ref S[1074]));
}
if ((M_world.glissOnIce_108(J.Xn(p_340, ref S[1075]), J.Zn(p_340, ref S[1076])) && (Math.Abs((J.Yn(p_340, ref S[1080]) - J.N(J.Add(J.Y(M_world.GLISS_54, ref S[1081]), J.Get(M_world.GL_104, N.ice, ref S[1082]))))) < 1.2d))) { return J.M(self, N.stud, ref S[1083], Val.Null, 0d, 0d, p_340);
}
return (Val)(false);
}
public static Val Gliss_46_targets(Val self, Val consider_342, Val wantFire_343, Val wantWater_344) { Val p_346 = default(Val);
if (!J.T(J.M(self, N.here, ref S[1084]))) { return default(Val);
}
Val G_345 = J.Get(self, N.G, ref S[1085]);
p_346 = J.Get(J.Get(G_345, N.player, ref S[1086]), N.pos, ref S[1087]);
Val k_347 = (J.T(wantFire_343) ? (Val)("ember") : (J.T(wantWater_344) ? (Val)("tide") : J.Get(J.Get(G_345, N.spells, ref S[1088]), N.kind, ref S[1089])));
Val S_348 = J.Get(J.Get(G_345, N.state, ref S[1090]), N.gliss, ref S[1091]);
bool near_349(Val q_353, double r_354, double dy_355) => ((Lib.Hypot((J.Xn(q_353, ref S[1096]) - J.Xn(p_346, ref S[1097])), (J.Zn(q_353, ref S[1098]) - J.Zn(p_346, ref S[1099]))) < r_354) && (Math.Abs((J.Yn(q_353, ref S[1102]) - J.Yn(p_346, ref S[1103]))) < dy_355));
Val ride_350 = J.M(self, N.riding, ref S[1104]);
double fx_351 = (-Lib.Sin(J.Gn(J.Get(G_345, N.cam, ref S[1105]), N.yaw, ref S[1106])));
double fz_352 = (-Lib.Cos(J.Gn(J.Get(G_345, N.cam, ref S[1107]), N.yaw, ref S[1108])));
if ((J.Eq(k_347, (Val)("ember")) || J.Eq(k_347, (Val)("fire")))) { { Arr t64 = J.It(J.Get(self, N.lamps, ref S[1109])); for (int it64 = 0; it64 < t64.n; it64++) { Val l_356 = t64.a[it64];
{ if (((!J.T(J.GetK(J.Get(S_348, N.lamps, ref S[1110]), J.Get(l_356, N.i, ref S[1111]))) && J.T(J.M(self, N.lampOpen, ref S[1112], J.Get(l_356, N.i, ref S[1113])))) && near_349(J.Get(J.Get(l_356, N.lamp, ref S[1114]), N.top, ref S[1115]), 26d, 12d))) { _ = J.C(consider_342, J.M(J.Get(J.Get(l_356, N.lamp, ref S[1116]), N.top, ref S[1117]), N.clone, ref S[1118]), 0.6d);
}
} } }
{ Arr t65 = J.It(J.Get(self, N.blocks, ref S[1119])); for (int it65 = 0; it65 < t65.n; it65++) { Val b_357 = t65.a[it65];
{ if (((((!J.Eq(b_357, ride_350) && !J.T(J.Get(b_357, N.gone, ref S[1120]))) && (J.Gn(b_357, N.sinkT, ref S[1122]) <= 0d)) && !J.T(J.M(self, N.onPlate, ref S[1123], b_357))) && near_349(J.M(self, N.bpos, ref S[1124], b_357), 22d, 6d))) { Val l_358 = J.M(self, N.look, ref S[1125], J.M(self, N.bpos, ref S[1126], b_357));
if ((J.N(l_358) > 0.97d)) { _ = J.C(consider_342, J.M(J.M(J.M(self, N.bpos, ref S[1127], b_357), N.clone, ref S[1128]), N.setY, ref S[1129], (J.Yn(b_357, ref S[1130]) + (BH_22 / 2d))), (0.3d + ((J.N(l_358) - 0.97d) * 10d)));
}
}
} } }
}
{ Arr t66 = J.Walk(J.Get(self, N.rinks, ref S[1131])); for (int it66 = 0; it66 < t66.n; it66++) { string key_359 = J.S(t66.a[it66]);
{ Val R_360 = J.GetK(J.Get(self, N.rinks, ref S[1132]), key_359);
if ((Math.Abs((J.Yn(R_360, ref S[1135]) - J.Yn(p_346, ref S[1136]))) > 6d)) { continue;
}
double i0_361 = Lib.Max(0d, Math.Floor((((J.Xn(p_346, ref S[1137]) - 26d) - J.Gn(R_360, N.x0, ref S[1138])) / CS_20)));
double i1_362 = Lib.Min((J.N(J.Get(R_360, N.cols, ref S[1139])) - 1d), Math.Floor((((J.Xn(p_346, ref S[1140]) + 26d) - J.Gn(R_360, N.x0, ref S[1141])) / CS_20)));
double j0_363 = Lib.Max(0d, Math.Floor((((J.Zn(p_346, ref S[1142]) - 26d) - J.Gn(R_360, N.z0, ref S[1143])) / CS_20)));
double j1_364 = Lib.Min((J.Gn(R_360, N.nr, ref S[1144]) - 1d), Math.Floor((((J.Zn(p_346, ref S[1145]) + 26d) - J.Gn(R_360, N.z0, ref S[1146])) / CS_20)));
{ double j_365 = j0_363;
for (; (j_365 <= j1_364); j_365++) { { { double i_366 = i0_361;
for (; (i_366 <= i1_362); i_366++) { { Val c_367 = J.M(self, N.kind, ref S[1147], R_360, i_366, j_365);
if (!J.T(J.M((Val)("s~cf"), N.includes, ref S[1148], c_367))) { continue;
}
Val q_368 = J.M(self, N.cellPos, ref S[1149], R_360, i_366, j_365);
double dx_369 = (J.Xn(q_368, ref S[1150]) - J.Xn(p_346, ref S[1151]));
double dz_370 = (J.Zn(q_368, ref S[1152]) - J.Zn(p_346, ref S[1153]));
double d_371 = Lib.Hypot(dx_369, dz_370);
if (((d_371 < 1.5d) || (d_371 > 26d))) { continue;
}
if ((((J.Eq(k_347, (Val)("ember")) || J.Eq(k_347, (Val)("fire"))) && (J.Eq(c_367, (Val)("s")) || J.Eq(c_367, (Val)("c")))) && (d_371 < 22d))) { Val l_372 = J.M(self, N.look, ref S[1154], q_368);
_ = J.C(consider_342, J.M(q_368, N.setY, ref S[1155], (J.Yn(R_360, ref S[1156]) + 0.3d)), ((J.Eq(c_367, (Val)("s")) ? 0.3d : 0.15d) + ((J.N(l_372) > 0.97d) ? 0.35d : 0d)));
} else if (((J.Eq(k_347, (Val)("tide")) || J.Eq(k_347, (Val)("water"))) && (J.Eq(c_367, (Val)("~")) || (J.Eq(c_367, (Val)("f")) && (J.N(J.GetK(J.Get(R_360, N.t, ref S[1159]), J.M(self, N.idx, ref S[1160], R_360, i_366, j_365))) < 6d))))) { double bonus_373 = 0.2d;
if (J.T((J.NN(out Val t67, ride_350) ? J.Get(t67, N.dir, ref S[1161]) : default(Val)))) { double al_374 = ((dx_369 * J.N(J.At(J.Get(ride_350, N.dir, ref S[1162]), 0d))) + (dz_370 * J.N(J.At(J.Get(ride_350, N.dir, ref S[1163]), 1d))));
double side_375 = Math.Abs(((dx_369 * J.N(J.At(J.Get(ride_350, N.dir, ref S[1164]), 1d))) - (dz_370 * J.N(J.At(J.Get(ride_350, N.dir, ref S[1165]), 0d)))));
_ = (bonus_373 = ((((al_374 > 7d) && (al_374 < 24d)) && (side_375 < 2d)) ? (0.9d - (Math.Abs((al_374 - 14d)) * 0.02d)) : (-1d)));
} else if (((((dx_369 * fx_351) + (dz_370 * fz_352)) / d_371) < 0.5d)) { continue;
}

_ = J.C(consider_342, J.M(q_368, N.setY, ref S[1166], (J.Yn(R_360, ref S[1167]) + 0.1d)), bonus_373);
}

} } }
} } }
} } }
return default(Val);
}
public static Val Gliss_46_pound(Val self) { return default(Val);
}
public static Val Gliss_46_interact(Val self) { return Val.Null;
}
public static Val Gliss_46_lights(Val self) { return J.M(J.Get(self, N.lamps, ref S[1168]), N.map, ref S[1169], J.F1((_58, l_376) => J.Get(l_376, N.lamp, ref S[1170])));
}
public static Val Gliss_46_lightLamp(Val self, Val i_377) { Val G_378 = J.Get(self, N.G, ref S[1171]);
Val S_379 = J.Get(J.Get(G_378, N.state, ref S[1172]), N.gliss, ref S[1173]);
Val l_380 = J.GetK(J.Get(self, N.lamps, ref S[1174]), i_377);
if ((!J.T(l_380) || J.T(J.GetK(J.Get(S_379, N.lamps, ref S[1175]), i_377)))) { return default(Val);
}
_ = J.SetK(J.Get(S_379, N.lamps, ref S[1177]), i_377, 1d);
_ = J.M(J.Get(l_380, N.lamp, ref S[1178]), N.light, ref S[1179], G_378, true);
_ = M_audio.sfx_20((Val)("brazier"), default(Val));
_ = M_fx.burst_22(J.Get(J.Get(l_380, N.lamp, ref S[1180]), N.top, ref S[1181]), J.O(L17, 60d, 12577023d, 8d, 1.1d, 0.5d, 3d));
double n_381 = J.Len(J.M(J.Get(S_379, N.lamps, ref S[1182]), N.filter, ref S[1183], Lib.g_Boolean));
_ = J.M(J.Get(self, N.heart, ref S[1184]), N.setProgress, ref S[1185], n_381);
_ = M_audio.sfx_20((Val)("heart"), default(Val));
_ = M_input.rumble_8(0.8d, 0.6d, 300d);
if (J.Eq(i_377, (Val)(2d))) { _ = J.Set(self, N.dirty, ref S[1186], true);
_ = J.M(J.Get(G_378, N.ui, ref S[1187]), N.hint, ref S[1188], "The causeway froze from end to end: you can walk home.", 9d);
}
if ((n_381 < 3d)) { _ = J.M(J.Get(G_378, N.ui, ref S[1189]), N.banner, ref S[1190], "a frost lantern is lit", string.Concat(J.S(n_381), " of 3"), "Its glow finds the heart");
_ = J.M(J.Get(G_378, N.ui, ref S[1191]), N.objective, ref S[1192], string.Concat("Light the three frost lanterns of Glissmere &nbsp; ", J.S(n_381), " / 3"), 9d);
} else { _ = J.M(J.Get(G_378, N.ui, ref S[1193]), N.banner, ref S[1194], "all three are lit", "The Floe Heart stirs", "Go to the heart");
_ = J.M(J.Get(G_378, N.ui, ref S[1195]), N.objective, ref S[1196], "The Floe Heart is ready: go to it", 12d);
}
_ = J.M(G_378, N.save, ref S[1197]);
return default(Val);
}
public static Val Gliss_46_restore(Val self) { Val G_382 = default(Val);
Val S_383 = default(Val);
G_382 = J.Get(self, N.G, ref S[1198]);
S_383 = J.Get(J.Get(G_382, N.state, ref S[1199]), N.gliss, ref S[1200]);
_ = J.M(J.Get(self, N.lamps, ref S[1201]), N.forEach, ref S[1202], J.F2((_61, l_384, i_385) => { if (J.T(J.GetK(J.Get(S_383, N.lamps, ref S[1203]), i_385))) { _ = J.M(J.Get(l_384, N.lamp, ref S[1204]), N.light, ref S[1205], G_382, true);
}
return default(Val);
}));
_ = J.M(J.Get(self, N.heart, ref S[1206]), N.setProgress, ref S[1207], J.Len(J.M(J.Get(S_383, N.lamps, ref S[1208]), N.filter, ref S[1209], Lib.g_Boolean)));
return default(Val);
}
public static Val Gliss_46_reset(Val self) { { Arr t69 = J.It(J.Get(self, N.blocks, ref S[1210])); for (int it69 = 0; it69 < t69.n; it69++) { Val b_386 = t69.a[it69];
{ _ = J.Set(b_386, N.gone, ref S[1211], false);
_ = J.Set(b_386, N.sinkT, ref S[1212], 0d);
_ = J.Set(b_386, N.dir, ref S[1213], Val.Null);
_ = J.Set(b_386, N.t, ref S[1214], 0d);
_ = J.Set(b_386, N.i, ref S[1216], J.At(J.Get(b_386, N.home, ref S[1215]), 0d));
_ = J.Set(b_386, N.j, ref S[1218], J.At(J.Get(b_386, N.home, ref S[1217]), 1d));
_ = J.Set(b_386, N.y, ref S[1221], J.Y(J.Get(b_386, N.R, ref S[1219]), ref S[1220]));
_ = J.M(self, N.place, ref S[1222], b_386);
} } }
{ Arr t70 = J.Walk(J.Get(self, N.rinks, ref S[1223])); for (int it70 = 0; it70 < t70.n; it70++) { string k_387 = J.S(t70.a[it70]);
{ _ = J.M(J.Get(J.GetK(J.Get(self, N.rinks, ref S[1224]), k_387), N.t, ref S[1225]), N.fill, ref S[1226], 0d);
_ = J.M(J.Get(J.GetK(J.Get(self, N.rinks, ref S[1227]), k_387), N.plug, ref S[1228]), N.fill, ref S[1229], 0d);
} } }
{ Arr t71 = J.It(J.Get(self, N.studs, ref S[1230])); for (int it71 = 0; it71 < t71.n; it71++) { Val u_388 = t71.a[it71];
{ _ = J.Set(u_388, N.life, ref S[1232], Lib.Min(J.Gn(u_388, N.life, ref S[1231]), 0.01d));
} } }
_ = J.Set(self, N.dirty, ref S[1233], true);
return default(Val);
}
public static Val Gliss_46_clear(Val self, Val p_389, Val r_390) { double ox_391 = (J.Xn(p_389, ref S[1234]) - J.Xn(M_world.GLISS_54, ref S[1235]));
double oz_392 = (J.Zn(p_389, ref S[1236]) - J.Zn(M_world.GLISS_54, ref S[1237]));
if (M_world.glissOnIce_108(J.Xn(p_389, ref S[1238]), J.Zn(p_389, ref S[1239]))) { return (Val)(true);
}
{ Arr t72 = J.Walk(J.Get(M_world.GL_104, N.rinks, ref S[1240])); for (int it72 = 0; it72 < t72.n; it72++) { string k_394 = J.S(t72.a[it72]);
{ Val D_395 = J.GetK(J.Get(M_world.GL_104, N.rinks, ref S[1241]), k_394);
double w_396 = (J.Len(J.At(J.Get(D_395, N.rows, ref S[1242]), 0d)) * CS_20);
double h_397 = (J.Len(J.Get(D_395, N.rows, ref S[1243])) * CS_20);
if (((((ox_391 > ((J.Gn(D_395, N.x0, ref S[1245]) - 3d) - J.N(r_390))) && (ox_391 < J.N(J.Add((Val)(((J.Gn(D_395, N.x0, ref S[1247]) + w_396) + 3d)), r_390)))) && (oz_392 > ((J.Gn(D_395, N.z0, ref S[1249]) - 3d) - J.N(r_390)))) && (oz_392 < J.N(J.Add((Val)(((J.Gn(D_395, N.z0, ref S[1251]) + h_397) + 3d)), r_390))))) { return (Val)(true);
}
} } }
Val D_393 = J.Get(M_world.GL_104, N.dock, ref S[1252]);
if (((((ox_391 > (J.Gn(D_393, N.x0, ref S[1254]) - 3d)) && (ox_391 < (J.Gn(D_393, N.x1, ref S[1256]) + 3d))) && (oz_392 > (J.Gn(D_393, N.z0, ref S[1258]) - 3d))) && (oz_392 < (J.Gn(D_393, N.z1, ref S[1260]) + 3d)))) { return (Val)(true);
}
return (Val)((((Lib.Hypot((ox_391 - J.Xn(J.Get(M_world.GL_104, N.heart, ref S[1265]), ref S[1266])), (oz_392 - J.Zn(J.Get(M_world.GL_104, N.heart, ref S[1267]), ref S[1268]))) < J.N(J.Add((Val)(7d), r_390))) || (Lib.Hypot(ox_391, (oz_392 - 64d)) < J.N(J.Add((Val)(10d), r_390)))) || (Lib.Hypot((ox_391 - J.Xn(J.Get(M_world.GL_104, N.ivo, ref S[1273]), ref S[1274])), (oz_392 - J.Zn(J.Get(M_world.GL_104, N.ivo, ref S[1275]), ref S[1276]))) < J.N(J.Add((Val)(4d), r_390)))));
}
public static Val Gliss_46_draw(Val self) { Val hide_398(Val M_400, Val n_401) { _ = J.M(m4_40, N.compose, ref S[1277], J.M(ps_43, N.set, ref S[1278], 0d, (-10000d), 0d), q0_41, J.M(sc_42, N.set, ref S[1279], 0d, 0d, 0d));
_ = J.M(M_400, N.setMatrixAt, ref S[1280], n_401, m4_40);
return default(Val);
}
Val put_399(Val M_402, Val n_403, Val R_404, Val i_405, Val j_406, double dy_407) { Val c_408 = J.M(self, N.cellPos, ref S[1281], R_404, i_405, j_406);
_ = J.M(m4_40, N.compose, ref S[1282], J.M(ps_43, N.set, ref S[1283], J.X(c_408, ref S[1284]), (J.Yn(R_404, ref S[1285]) + dy_407), J.Z(c_408, ref S[1286])), q0_41, J.M(sc_42, N.set, ref S[1287], 1d, 1d, 1d));
_ = J.M(M_402, N.setMatrixAt, ref S[1288], n_403, m4_40);
return default(Val);
}
_ = J.M(J.Get(J.Get(J.Get(self, N.waterIM, ref S[1289]), N.userData, ref S[1290]), N.cells, ref S[1291]), N.forEach, ref S[1292], J.F2((_67, p67_0, n_412) => { Val R_409 = J.At(p67_0, 0d);
Val i_410 = J.At(p67_0, 1d);
Val j_411 = J.At(p67_0, 2d);
Val k_413 = J.M(self, N.kind, ref S[1293], R_409, i_410, j_411);
Val q_414 = J.M(self, N.idx, ref S[1294], R_409, i_410, j_411);
if (((J.Eq(k_413, (Val)("~")) || J.Eq(k_413, (Val)("o"))) || J.Eq(k_413, (Val)("f")))) { _ = put_399(J.Get(self, N.waterIM, ref S[1295]), n_412, R_409, i_410, j_411, 0.02d);
} else { _ = hide_398(J.Get(self, N.waterIM, ref S[1296]), n_412);
}
if (J.Eq(k_413, (Val)("f"))) { _ = put_399(J.Get(self, N.frostIM, ref S[1297]), n_412, R_409, i_410, j_411, 0.03d);
double f_415 = Lib.Min(1d, (J.N(J.GetK(J.Get(R_409, N.t, ref S[1298]), q_414)) / 4d));
_ = J.M(J.Get(self, N.frostIM, ref S[1299]), N.setMatrixAt, ref S[1300], n_412, J.M(m4_40, N.compose, ref S[1301], J.M(ps_43, N.set, ref S[1302], J.X(J.M(self, N.cellPos, ref S[1303], R_409, i_410, j_411), ref S[1304]), (J.Yn(R_409, ref S[1305]) + 0.03d), J.Z(J.M(self, N.cellPos, ref S[1306], R_409, i_410, j_411), ref S[1307])), q0_41, J.M(sc_42, N.set, ref S[1308], (0.5d + (f_415 * 0.5d)), 1d, (0.5d + (f_415 * 0.5d)))));
} else { _ = hide_398(J.Get(self, N.frostIM, ref S[1309]), n_412);
}
if (J.Eq(k_413, (Val)("="))) { _ = put_399(J.Get(self, N.plugIM, ref S[1310]), n_412, R_409, i_410, j_411, 0.03d);
} else { _ = hide_398(J.Get(self, N.plugIM, ref S[1311]), n_412);
}
return default(Val);
}));
_ = J.M(J.Get(J.Get(J.Get(self, N.driftIM, ref S[1312]), N.userData, ref S[1313]), N.cells, ref S[1314]), N.forEach, ref S[1315], J.F2((_68, p68_0, n_419) => { Val R_416 = J.At(p68_0, 0d);
Val i_417 = J.At(p68_0, 1d);
Val j_418 = J.At(p68_0, 2d);
if (J.Eq(J.M(self, N.kind, ref S[1316], R_416, i_417, j_418), (Val)("s"))) { _ = put_399(J.Get(self, N.driftIM, ref S[1317]), n_419, R_416, i_417, j_418, 0d);
} else { _ = hide_398(J.Get(self, N.driftIM, ref S[1318]), n_419);
}
return default(Val);
}));
_ = J.M(J.Get(J.Get(J.Get(self, N.crackIM, ref S[1319]), N.userData, ref S[1320]), N.cells, ref S[1321]), N.forEach, ref S[1322], J.F2((_69, p69_0, n_423) => { Val R_420 = J.At(p69_0, 0d);
Val i_421 = J.At(p69_0, 1d);
Val j_422 = J.At(p69_0, 2d);
if (J.Eq(J.M(self, N.kind, ref S[1323], R_420, i_421, j_422), (Val)("c"))) { _ = put_399(J.Get(self, N.crackIM, ref S[1324]), n_423, R_420, i_421, j_422, 0d);
} else { _ = hide_398(J.Get(self, N.crackIM, ref S[1325]), n_423);
}
return default(Val);
}));
{ Arr t74 = J.It(J.A(J.Get(self, N.waterIM, ref S[1326]), J.Get(self, N.frostIM, ref S[1327]), J.Get(self, N.plugIM, ref S[1328]), J.Get(self, N.driftIM, ref S[1329]), J.Get(self, N.crackIM, ref S[1330]))); for (int it74 = 0; it74 < t74.n; it74++) { Val M_424 = t74.a[it74];
{ _ = J.Set(J.Get(M_424, N.instanceMatrix, ref S[1332]), N.needsUpdate, ref S[1333], true);
} } }
return default(Val);
}
public static Val Gliss_46_update(Val self, Val dt_425) { Val G_426 = default(Val);
Val S_427 = default(Val);
Val p_429 = default(Val);
G_426 = J.Get(self, N.G, ref S[1334]);
_ = J.Set(self, N.t, ref S[1336], J.Add(J.Get(self, N.t, ref S[1335]), dt_425));
_ = J.M(J.Get(self, N.heart, ref S[1337]), N.update, ref S[1338], dt_425, G_426);
{ Arr t76 = J.It(J.Get(self, N.lamps, ref S[1339])); for (int it76 = 0; it76 < t76.n; it76++) { Val l_434 = t76.a[it76];
{ if (J.Is1(out Val t77, J.Get(l_434, N.lamp, ref S[1340])) && J.NN(out Val t78, J.Get(t77, N.update, ref S[1341]))) { _ = J.CS(t78, t77, dt_425, G_426); }
} } }
if (!J.T(J.M(self, N.here, ref S[1342]))) { _ = J.Set(G_426, N.slipK, ref S[1343], 1d);
if (J.T(J.Get(self, N.wasHere, ref S[1344]))) { _ = J.Set(self, N.wasHere, ref S[1345], false);
_ = J.M(self, N.reset, ref S[1346]);
}
return default(Val);
}
_ = J.Set(self, N.wasHere, ref S[1347], true);
S_427 = J.Get(J.Get(G_426, N.state, ref S[1348]), N.gliss, ref S[1349]);
Val pl_428 = J.Get(G_426, N.player, ref S[1350]);
p_429 = J.Get(pl_428, N.pos, ref S[1351]);
{ Arr t79 = J.Walk(J.Get(self, N.rinks, ref S[1352])); for (int it79 = 0; it79 < t79.n; it79++) { string k_435 = J.S(t79.a[it79]);
{ Val R_436 = default(Val);
R_436 = J.GetK(J.Get(self, N.rinks, ref S[1353]), k_435);
Val T_437 = J.Get(R_436, N.t, ref S[1354]);
{ double n_438 = 0d;
for (; (n_438 < J.Len(T_437)); n_438++) { { if ((J.N(J.At(T_437, n_438)) > 0d)) { Val was_439 = J.At(T_437, n_438);
_ = J.SetK(T_437, n_438, Lib.Max(0d, (J.N(was_439) - J.N(dt_425))));
if (((J.Eq(J.At(T_437, n_438), (Val)(0d)) || ((J.N(was_439) > 4d) && (J.N(J.At(T_437, n_438)) <= 4d))) || ((J.N(J.At(T_437, n_438)) < 4d) && (Math.Floor((J.N(was_439) * 4d)) != Math.Floor((J.N(J.At(T_437, n_438)) * 4d)))))) { _ = J.Set(self, N.dirty, ref S[1355], true);
}
if (J.Eq(J.At(T_437, n_438), (Val)(0d))) { double j_440 = default(double);
double i_441 = default(double);
j_440 = Math.Floor((n_438 / J.N(J.Get(R_436, N.cols, ref S[1356]))));
i_441 = (n_438 % J.N(J.Get(R_436, N.cols, ref S[1357])));
Val c_442 = J.At(J.At(J.Get(R_436, N.@base, ref S[1358]), j_440), i_441);
if (J.Eq(c_442, (Val)("c"))) { _ = J.SetK(J.Get(R_436, N.plug, ref S[1360]), n_438, 0d);
}
if ((J.Eq(c_442, (Val)("~")) || J.Eq(c_442, (Val)("c")))) { Val b_443 = J.M(J.Get(self, N.blocks, ref S[1361]), N.find, ref S[1362], J.F1((_71, b_444) => (Val)((((((!J.T(J.Get(b_444, N.gone, ref S[1363])) && (J.Gn(b_444, N.sinkT, ref S[1365]) <= 0d)) && J.Eq(J.Get(b_444, N.R, ref S[1366]), R_436)) && J.Eq(J.Get(b_444, N.i, ref S[1367]), (Val)(i_441))) && J.Eq(J.Get(b_444, N.j, ref S[1368]), (Val)(j_440))) && !J.T(J.Get(b_444, N.dir, ref S[1369]))))));
if ((J.T(b_443) && !J.T(J.At(J.Get(R_436, N.plug, ref S[1370]), n_438)))) { _ = J.M(self, N.sink, ref S[1371], b_443);
}
}
}
}
} } }
} } }
if (J.T(J.Get(self, N.dirty, ref S[1372]))) { _ = J.Set(self, N.dirty, ref S[1373], false);
_ = J.M(self, N.draw, ref S[1374]);
}
double sliding_430 = 0d;
{ Arr t82 = J.It(J.Get(self, N.blocks, ref S[1375])); for (int it82 = 0; it82 < t82.n; it82++) { Val b_445 = t82.a[it82];
{ _ = J.M(self, N.stepBlock, ref S[1376], b_445, dt_425);
_ = J.M(self, N.place, ref S[1377], b_445);
if (J.T(J.Get(b_445, N.dir, ref S[1378]))) { sliding_430++;
}
} } }
if (!J.T(J.Get(S_427, N.ivo, ref S[1379]))) { Val R_446 = default(Val);
R_446 = J.Get(J.Get(self, N.rinks, ref S[1380]), N.ivo, ref S[1381]);
if (J.T(J.M(J.A(2d, 4d, 6d), N.every, ref S[1382], J.F1((_72, i_447) => J.M(J.Get(self, N.blocks, ref S[1383]), N.some, ref S[1384], J.F1((_73, b_448) => (Val)((((((J.Eq(J.Get(b_448, N.R, ref S[1385]), R_446) && !J.T(J.Get(b_448, N.dir, ref S[1386]))) && !J.T(J.Get(b_448, N.gone, ref S[1387]))) && (J.Gn(b_448, N.sinkT, ref S[1389]) <= 0d)) && J.Eq(J.Get(b_448, N.i, ref S[1390]), i_447)) && J.Eq(J.Get(b_448, N.j, ref S[1391]), (Val)(0d)))))))))) { _ = J.Set(S_427, N.ivo, ref S[1392], 1d);
_ = M_audio.sfx_20((Val)("fanfare"), default(Val));
_ = J.M(J.Get(G_426, N.ui, ref S[1393]), N.banner, ref S[1394], "all three in their bays", "Square and true", "Tell Ivo");
_ = J.M(G_426, N.save, ref S[1395]);
}
}
{ Arr t84 = J.It(J.Get(self, N.studs, ref S[1396])); for (int it84 = 0; it84 < t84.n; it84++) { Val u_449 = t84.a[it84];
{ _ = J.Set(u_449, N.life, ref S[1398], (J.Gn(u_449, N.life, ref S[1397]) - J.N(dt_425)));
double want_450 = ((J.Gn(u_449, N.life, ref S[1400]) > 0d) ? STUD_H_27 : 0d);
double d_451 = (want_450 - J.N(J.Get(u_449, N.h, ref S[1401])));
double mv_452 = (Lib.Sign(d_451) * Lib.Min(Math.Abs(d_451), (STUD_V_30 * J.N(dt_425))));
_ = J.Set(u_449, N.h, ref S[1403], J.Add(J.Get(u_449, N.h, ref S[1402]), (Val)(mv_452)));
_ = J.Set(J.Get(u_449, N.pf, ref S[1407]), N.top, ref S[1408], J.Add(J.Y(u_449, ref S[1405]), J.Get(u_449, N.h, ref S[1406])));
_ = J.Set(J.Get(u_449, N.pf, ref S[1412]), N.bottom, ref S[1413], (J.N(J.Get(J.Get(u_449, N.pf, ref S[1410]), N.top, ref S[1411])) - 0.45d));
_ = J.Set(J.Get(u_449, N.pf, ref S[1415]), N.vy, ref S[1416], (mv_452 / J.N(dt_425)));
_ = J.Set(J.Get(u_449, N.cc, ref S[1420]), N.top, ref S[1421], (J.N(J.Add(J.Y(u_449, ref S[1418]), J.Get(u_449, N.h, ref S[1419]))) - 0.3d));
_ = J.M(J.Get(J.Get(u_449, N.m, ref S[1422]), N.position, ref S[1423]), N.set, ref S[1424], J.X(u_449, ref S[1425]), (J.N(J.Add(J.Y(u_449, ref S[1426]), J.Get(u_449, N.h, ref S[1427]))) - ((STUD_H_27 + 1d) / 2d)), J.Z(u_449, ref S[1428]));
} } }
_ = J.Set(self, N.studs, ref S[1456], J.M(J.Get(self, N.studs, ref S[1429]), N.filter, ref S[1430], J.F1((_74, u_453) => { if (((J.Gn(u_453, N.life, ref S[1432]) <= 0d) && (J.N(J.Get(u_453, N.h, ref S[1434])) <= 0.001d))) { _ = J.M(J.Get(J.Get(self, N.G, ref S[1435]), N.scene, ref S[1436]), N.remove, ref S[1437], J.Get(u_453, N.m, ref S[1438]));
_ = J.Set(J.Get(u_453, N.pf, ref S[1440]), N.solid, ref S[1441], false);
_ = J.Set(J.Get(u_453, N.pf, ref S[1443]), N.top, ref S[1444], (-1000000000d));
_ = J.Set(J.Get(u_453, N.cc, ref S[1446]), N.top, ref S[1447], (-1000000000d));
double i_454 = J.N(J.M(J.Get(G_426, N.platforms, ref S[1448]), N.indexOf, ref S[1449], J.Get(u_453, N.pf, ref S[1450])));
if ((i_454 >= 0d)) { _ = J.M(J.Get(G_426, N.platforms, ref S[1451]), N.splice, ref S[1452], i_454, 1d);
}
double c_455 = J.N(J.M(M_world.colliders_155, N.indexOf, ref S[1453], J.Get(u_453, N.cc, ref S[1454])));
if ((c_455 >= 0d)) { _ = J.M(M_world.colliders_155, N.splice, ref S[1455], c_455, 1d);
}
return (Val)(false);
}
return (Val)(true);
})));
{ Arr t92 = J.It(J.Get(self, N.plates, ref S[1457])); for (int it92 = 0; it92 < t92.n; it92++) { Val q_456 = t92.a[it92];
{ Val was_457 = J.Get(q_456, N.pressed, ref S[1458]);
_ = J.Set(q_456, N.pressed, ref S[1471], J.M(J.Get(self, N.blocks, ref S[1459]), N.some, ref S[1460], J.F1((_75, b_458) => (Val)((((((!J.T(J.Get(b_458, N.gone, ref S[1461])) && (J.Gn(b_458, N.sinkT, ref S[1463]) <= 0d)) && !J.T(J.Get(b_458, N.dir, ref S[1464]))) && J.Eq(J.Get(b_458, N.R, ref S[1465]), J.Get(q_456, N.R, ref S[1466]))) && J.Eq(J.Get(b_458, N.i, ref S[1467]), J.Get(q_456, N.i, ref S[1468]))) && J.Eq(J.Get(b_458, N.j, ref S[1469]), J.Get(q_456, N.j, ref S[1470])))))));
if (!J.Eq(J.Get(q_456, N.pressed, ref S[1472]), was_457)) { _ = M_audio.sfx_20((Val)((J.T(J.Get(q_456, N.pressed, ref S[1473])) ? "chime" : "clang")), default(Val));
_ = J.M(J.Get(J.Get(J.Get(J.Get(J.Get(q_456, N.g, ref S[1474]), N.userData, ref S[1475]), N.ring, ref S[1476]), N.material, ref S[1477]), N.color, ref S[1478]), N.setHex, ref S[1479], (J.T(J.Get(q_456, N.pressed, ref S[1480])) ? 12577023d : 6982304d));
_ = J.Set(J.Get(J.Get(q_456, N.g, ref S[1486]), N.position, ref S[1487]), N.y, ref S[1488], (J.Yn(J.Get(q_456, N.pos, ref S[1483]), ref S[1484]) - (J.T(J.Get(q_456, N.pressed, ref S[1485])) ? 0.1d : 0d)));
}
} } }
_ = J.M(J.Get(self, N.cages, ref S[1489]), N.forEach, ref S[1490], J.F2((_76, C_459, n_460) => { Val q_461 = J.M(J.Get(self, N.plates, ref S[1491]), N.find, ref S[1492], J.F1((_77, pl_463) => (Val)(J.Eq(J.Get(pl_463, N.R, ref S[1493]), (J.T(n_460) ? J.Get(J.Get(self, N.rinks, ref S[1494]), N.cause, ref S[1495]) : J.Get(J.Get(self, N.rinks, ref S[1496]), N.north, ref S[1497]))))));
double want_462 = ((J.T((J.NN(out Val t95, q_461) ? J.Get(t95, N.pressed, ref S[1498]) : default(Val))) || J.T(J.GetK(J.Get(S_427, N.lamps, ref S[1499]), J.Add(n_460, (Val)(1d))))) ? 1d : 0d);
_ = J.SetK(J.Tmp(out Val t96, J.Get(self, N.cageK, ref S[1500])), n_460, J.Add(J.GetK(t96, n_460), (Val)((Lib.Sign((want_462 - J.N(J.GetK(J.Get(self, N.cageK, ref S[1501]), n_460)))) * Lib.Min(Math.Abs((want_462 - J.N(J.GetK(J.Get(self, N.cageK, ref S[1502]), n_460)))), (CAGE_V_37 * J.N(dt_425)))))));
_ = J.Set(J.Get(J.Get(C_459, N.g, ref S[1508]), N.position, ref S[1509]), N.y, ref S[1510], (J.Yn(J.Get(C_459, N.at, ref S[1505]), ref S[1506]) + (J.N(J.GetK(J.Get(self, N.cageK, ref S[1507]), n_460)) * 5d)));
_ = J.Set(J.Get(C_459, N.cc, ref S[1515]), N.bottom, ref S[1516], ((J.Yn(J.Get(C_459, N.at, ref S[1512]), ref S[1513]) - 1d) + (J.N(J.GetK(J.Get(self, N.cageK, ref S[1514]), n_460)) * 5d)));
_ = J.Set(J.Get(C_459, N.cc, ref S[1521]), N.top, ref S[1522], ((J.Yn(J.Get(C_459, N.at, ref S[1518]), ref S[1519]) + 4.4d) + (J.N(J.GetK(J.Get(self, N.cageK, ref S[1520]), n_460)) * 5d)));
return default(Val);
}));
{ Arr t100 = J.It(J.Get(self, N.lamps, ref S[1523])); for (int it100 = 0; it100 < t100.n; it100++) { Val l_464 = t100.a[it100];
{ if ((((!J.T(J.GetK(J.Get(S_427, N.lamps, ref S[1524]), J.Get(l_464, N.i, ref S[1525]))) && J.T(J.M(self, N.lampOpen, ref S[1526], J.Get(l_464, N.i, ref S[1527])))) && (Lib.Hypot((J.Xn(p_429, ref S[1534]) - J.Xn(J.Get(l_464, N.pos, ref S[1535]), ref S[1536])), (J.Zn(p_429, ref S[1537]) - J.Zn(J.Get(l_464, N.pos, ref S[1538]), ref S[1539]))) < 2.4d)) && (Math.Abs((J.Yn(p_429, ref S[1543]) - J.Yn(J.Get(l_464, N.pos, ref S[1544]), ref S[1545]))) < 1.8d))) { _ = J.M(self, N.lightLamp, ref S[1546], J.Get(l_464, N.i, ref S[1547]));
}
} } }
Val busy_431 = (J.T(out Val t101, (J.T(out Val t102, J.Get(G_426, N.cut, ref S[1548])) ? t102 : J.Get(J.Get(G_426, N.voyage, ref S[1549]), N.travel, ref S[1550]))) ? t101 : J.Get(pl_428, N.frozen, ref S[1551]));
Val slick_432 = (Val)(false);
if (((J.T(J.Get(pl_428, N.grounded, ref S[1552])) && !J.T(J.Get(pl_428, N.standingOn, ref S[1553]))) && !J.T(busy_431))) { Val c_465 = J.M(self, N.cellAt, ref S[1554], J.X(p_429, ref S[1555]), J.Z(p_429, ref S[1556]), J.Y(p_429, ref S[1557]));
if (J.T(c_465)) { Val k_466 = J.M(self, N.kind, ref S[1558], J.Get(c_465, N.R, ref S[1559]), J.Get(c_465, N.i, ref S[1560]), J.Get(c_465, N.j, ref S[1561]));
if (((J.Eq(k_466, (Val)("~")) || J.Eq(k_466, (Val)("o"))) && (J.Yn(p_429, ref S[1565]) < (J.Yn(J.Get(c_465, N.R, ref S[1566]), ref S[1567]) + 0.4d)))) { _ = J.M(self, N.sweep, ref S[1568]);
return default(Val);
}
_ = (slick_432 = J.M((Val)(".=fc"), N.includes, ref S[1569], k_466));
if (((!J.Eq(k_466, (Val)("f")) && !J.Eq(k_466, (Val)("~"))) && !J.Eq(k_466, (Val)("o")))) { _ = J.M(J.Set(self, N.safe, ref S[1571], (J.T(out Val t103, J.Get(self, N.safe, ref S[1570])) ? t103 : (Val)new Three.Vector3())), N.copy, ref S[1572], p_429);
}
} else { _ = (slick_432 = (Val)((M_world.glissOnIce_108(J.Xn(p_429, ref S[1573]), J.Zn(p_429, ref S[1574])) && (J.Yn(p_429, ref S[1578]) < J.N(J.Add(J.Add(J.Y(M_world.GLISS_54, ref S[1579]), J.Get(M_world.GL_104, N.ice, ref S[1580])), (Val)(0.3d)))))));
_ = J.M(J.Set(self, N.safe, ref S[1582], (J.T(out Val t105, J.Get(self, N.safe, ref S[1581])) ? t105 : (Val)new Three.Vector3())), N.copy, ref S[1583], p_429);
}
}
_ = J.Set(G_426, N.slipK, ref S[1584], (J.T(slick_432) ? SLIP_36 : 1d));
Val near_433(Val q_467, double r_468, double dy_469) => (J.T(out Val t106, (J.T(out Val t107, q_467) ? (Val)((Lib.Hypot((J.Xn(p_429, ref S[1589]) - J.Xn(q_467, ref S[1590])), (J.Zn(p_429, ref S[1591]) - J.Zn(q_467, ref S[1592]))) < r_468)) : t107)) ? (Val)((Math.Abs((J.Yn(p_429, ref S[1595]) - J.Yn(q_467, ref S[1596]))) < dy_469)) : t106);
if (J.T(J.M(J.Get(self, N.blocks, ref S[1597]), N.some, ref S[1598], J.F1((_79, b_470) => (J.T(out Val t108, (Val)(!J.T(J.Get(b_470, N.gone, ref S[1599])))) ? near_433(J.M(self, N.bpos, ref S[1600], b_470), 7d, 8d) : t108))))) { _ = J.M(G_426, N.hintOnce, ref S[1601], "gliss-first", "An ice block. A gust shoves it away from you, and it slides until something stops it.", 10d);
}
if (J.T(slick_432)) { _ = J.M(G_426, N.hintOnce, ref S[1602], "gliss-slip", "Ice: you slip. Snow holds your feet.", 7d);
}
if ((!J.T(J.At(J.Get(S_427, N.lamps, ref S[1603]), 0d)) && J.T(near_433(J.Get(self, N.needle, ref S[1604]), 16d, 10d)))) { _ = J.M(G_426, N.hintOnce, ref S[1605], "gliss-east", "The needle is too high to climb. A block stopped beside it is a step. Terra raises a stud on the ice: a block stops against it.", 12d);
}
if ((!J.T(J.At(J.Get(S_427, N.lamps, ref S[1606]), 1d)) && J.T(near_433(J.Get(J.At(J.Get(self, N.lamps, ref S[1607]), 1d), N.pos, ref S[1608]), 20d, 8d)))) { _ = J.M(G_426, N.hintOnce, ref S[1609], "gliss-north", "The cage lifts while a block sits on the plate beside it. Ember melts a drift; Tide freezes open water for a while.", 12d);
}
if ((!J.T(J.At(J.Get(S_427, N.lamps, ref S[1610]), 2d)) && J.T(near_433(J.M(self, N.W, ref S[1611], (-58d), (-38.5d)), 10d, 8d)))) { _ = J.M(G_426, N.hintOnce, ref S[1612], "gliss-west", "The causeway runs out to the islet, gapped with open water. Stand on the block and gust the way you face to ride it; Tide freezes the gaps ahead.", 12d);
}
if (J.T(near_433(J.Get(self, N.floe, ref S[1613]), 22d, 10d))) { _ = J.M(G_426, N.hintOnce, ref S[1614], "gliss-lead", "A floe stack out in the open water. Tide freezes a path, a patch at a time, and new ice does not last.", 10d);
}
return default(Val);
}
public static Val Gliss_46_sweep(Val self) { Val G_471 = J.Get(self, N.G, ref S[1615]);
Val pl_472 = J.Get(G_471, N.player, ref S[1616]);
_ = M_audio.sfx_20((Val)("splash"), default(Val));
_ = M_fx.burst_22(J.M(v3_38, N.set, ref S[1617], J.X(J.Get(pl_472, N.pos, ref S[1618]), ref S[1619]), (J.Yn(J.Get(pl_472, N.pos, ref S[1620]), ref S[1621]) + 0.3d), J.Z(J.Get(pl_472, N.pos, ref S[1622]), ref S[1623])), J.O(L17, 36d, 14677247d, 6d, 0.9d, 0.55d, 3d));
Val dest_473 = (J.T(out Val t109, J.Get(self, N.safe, ref S[1624])) ? t109 : J.M(self, N.W, ref S[1625], 0d, 64d));
_ = J.M(pl_472, N.teleport, ref S[1626], J.M(J.M(dest_473, N.clone, ref S[1627]), N.setY, ref S[1628], (J.Yn(dest_473, ref S[1629]) + 0.3d)));
_ = J.M(J.Get(pl_472, N.vel, ref S[1630]), N.set, ref S[1631], 0d, 0d, 0d);
_ = J.Set(pl_472, N.iframes, ref S[1632], 1d);
_ = J.M(J.Get(G_471, N.ui, ref S[1633]), N.flash, ref S[1634], 0.4d, "#cfefff");
_ = J.M(G_471, N.snapCamera, ref S[1635]);
_ = J.M(G_471, N.hintOnce, ref S[1636], "gliss-cold", "The cold water threw you back to firm ice.", 7d);
return default(Val);
}
public static Val mergeGeos_47(Val list_474) { Val pos_475 = J.A();
Val nor_476 = J.A();
Val idx_477 = J.A();
double off_478 = 0d;
{ Arr t110 = J.It(list_474); for (int it110 = 0; it110 < t110.n; it110++) { Val g_480 = t110.a[it110];
{ Val gi_481 = J.M(g_480, N.toNonIndexed, ref S[1637]);
Val a_482 = J.Get(J.Get(J.Get(gi_481, N.attributes, ref S[1638]), N.position, ref S[1639]), N.array, ref S[1640]);
Val b_483 = J.Get(J.Get(J.Get(gi_481, N.attributes, ref S[1641]), N.normal, ref S[1642]), N.array, ref S[1643]);
{ double k_484 = 0d;
for (; (k_484 < J.Len(a_482)); k_484++) { { _ = J.M(pos_475, N.push, ref S[1644], J.At(a_482, k_484));
_ = J.M(nor_476, N.push, ref S[1645], J.At(b_483, k_484));
} } }
_ = (off_478 += (J.Len(a_482) / 3d));
} } }
Val g_479 = (Val)new Three.BufferGeometry();
_ = J.M(g_479, N.setAttribute, ref S[1646], "position", (Val)new Three.Float32BufferAttribute(pos_475, 3d));
_ = J.M(g_479, N.setAttribute, ref S[1647], "normal", (Val)new Three.Float32BufferAttribute(nor_476, 3d));
return g_479;
}
public static Val mulberry_48(double seed_485) { return Lib.Quick_dice(seed_485);
}
}
}
