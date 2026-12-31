// Written by unity/tools/translate from src/rimelight.js. Do not edit: change the browser game and run the tool again.
#pragma warning disable
using System;
using Unity.IL2CPP.CompilerServices;

namespace Wisp.Js {
[Il2CppSetOption(Option.NullChecks, false), Il2CppSetOption(Option.ArrayBoundsChecks, false)]
public static class M_rimelight {
static readonly Site[] S = new Site[377];
static readonly Lit L0 = new Lit(N.key, N.isle, N.home, N.level, N.world, N.@short, N.title, N.where, N.tagline, N.mission, N.hint, N.stone, N.prize);
static readonly Lit L1 = new Lit(N.name, N.desc, N.color);
static readonly Lit L2 = new Lit(N.emissive);
static readonly Lit L3 = new Lit(N.a, N.b, N.w);
static readonly Lit L4 = new Lit(N.x0, N.x1, N.z0, N.z1, N.y);
static readonly Lit L5 = new Lit(N.x, N.z, N.r, N.top);
static readonly Lit L6 = new Lit(N.x, N.z, N.r, N.top, N.bottom, N.solid);
static readonly Lit L7 = new Lit(N.p, N.y, N.m, N.pf, N.on);
static readonly Lit L8 = new Lit(N.x, N.z, N.r, N.top, N.bottom, N.solid, N.vy);
static readonly Lit L9 = new Lit(N.color);
static readonly Lit L10 = new Lit(N.x, N.z, N.r, N.top, N.bottom, N.solid, N.y);
static readonly Lit L11 = new Lit(N.m, N.pf);
static readonly Lit L12 = new Lit(N.n, N.color, N.speed, N.life, N.size);
static readonly Lit L13 = new Lit(N.x, N.y, N.z);
static readonly Lit L14 = new Lit(N.color, N.life, N.size);
public static double LIFT_V_11;
public static double STEPS_12;
public static double STEP_R_13;
public static double STAIR_R_14;
public static double SPIRE_R_15;
public static double TOP_R_16;
public static double STEP_T_17;
public static Val v3_18;
public static readonly Cls Rimelight_19 = new Cls("Rimelight");
static Arr kept228;
static Arr kept229;
internal static bool begun;
// As before the first start: nothing of the last one is held on to.
public static void Again() { begun = false; LIFT_V_11 = default(double); STEPS_12 = default(double); STEP_R_13 = default(double); STAIR_R_14 = default(double); SPIRE_R_15 = default(double); TOP_R_16 = default(double); STEP_T_17 = default(double); v3_18 = default(Val); }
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
LIFT_V_11 = 3.4d;
STEPS_12 = 12d;
STEP_R_13 = 1.25d;
STAIR_R_14 = 6.5d;
SPIRE_R_15 = 2.4d;
TOP_R_16 = 5.5d;
STEP_T_17 = 0.18d;
v3_18 = (Val)new Three.Vector3();
Rimelight_19.Setup((Val)M_dungeon.Dungeon_16);
Rimelight_19.ctor = (Fn)J.F1(Rimelight_19_ctor).o;
Rimelight_19.Method(N.restoreMore, J.F0(Rimelight_19_restoreMore));
Rimelight_19.Method(N.showIcicles, J.F0(Rimelight_19_showIcicles));
Rimelight_19.Method(N.prize, J.F0(Rimelight_19_prize));
Rimelight_19.Method(N.onDeck, J.F2(Rimelight_19_onDeck));
Rimelight_19.Method(N.fizzle, J.F1(Rimelight_19_fizzle));
Rimelight_19.Method(N.terraHere, J.F1(Rimelight_19_terraHere));
Rimelight_19.Method(N.terraAt, J.F1(Rimelight_19_terraAt));
Rimelight_19.Method(N.solidHit, J.F1(Rimelight_19_solidHit));
Rimelight_19.Method(N.tick, J.F1(Rimelight_19_tick));
return default(Val);
}
public static Val Rimelight_19_ctor(Val self, Val G_20) { Val C_22 = default(Val);
double y0_23 = default(double);
Val lv_24 = default(Val);
Val R0_25 = default(Val);
Val R2_27 = default(Val);
Val iceM_29 = default(Val);
Val snowM_30 = default(Val);
Val deepM_31 = default(Val);
Val frostM_32 = default(Val);
Val w_33 = default(Val);
_ = M_dungeon.Dungeon_16_ctor(self, G_20, J.O(L0, "rlight", "glight", "gliss", "gliss", "gliss", "Rimelight", "The Rimelight", "east of Glissmere", "A spire of old ice", "Reach the lantern atop the Rimelight", "The Rimelight keeps the mere's rules: a gust shoves a block, Terra raises a stud, Ember melts a block home, and a block that sinks plugs the water.", 12571360d, J.O(L1, "The Skater's Blades", "Sprint a moment and you skate faster still", 12575990d)));
Val Gl_21 = J.Set(self, N.Gl, ref S[1], J.Get(G_20, N.gliss, ref S[0]));
C_22 = J.Get(self, N.C, ref S[2]);
y0_23 = J.Gn(self, N.y0, ref S[3]);
lv_24 = J.Get(self, N.lv, ref S[4]);
R0_25 = J.Get(J.Get(Gl_21, N.rinks, ref S[5]), N.l0, ref S[6]);
Val R1_26 = J.Get(J.Get(Gl_21, N.rinks, ref S[7]), N.l1, ref S[8]);
R2_27 = J.Get(J.Get(Gl_21, N.rinks, ref S[9]), N.l2, ref S[10]);
Val L_28(double c_44, Val p2_1) { Val o_45 = J.Def(p2_1) ? p2_1 : (Val)J.O0();
return M_shaders.patchLit_16((Val)new Three.MeshLambertMaterial((Val)J.O0().Put(N.color, c_44).Put(N.flatShading, true).Spread(o_45))); }
iceM_29 = J.Set(self, N.iceM, ref S[11], L_28(10935540d, J.O(L2, 1326674d)));
snowM_30 = L_28(15659768d, default(Val));
deepM_31 = L_28(6990028d, J.O(L2, 666170d));
frostM_32 = L_28(15924223d, J.O(L2, 3822692d));
w_33 = J.Set(self, N.w, ref S[14], J.F3((_3, dx_46, dz_47, p3_2) => { Val y_48 = J.Def(p3_2) ? p3_2 : (Val)(y0_23);
return (Val)new Three.Vector3(J.Add(J.X(C_22, ref S[12]), dx_46), y_48, J.Add(J.Z(C_22, ref S[13]), dz_47)); }));
Val box_34(double sx_49, double sy_50, double sz_51, Val m_52, Val p_53, double ry_54) { Val b_55 = J.C(lv_24, (Val)new Three.Mesh((Val)new Three.BoxGeometry(sx_49, sy_50, sz_51), m_52));
_ = J.M(J.Get(b_55, N.position, ref S[15]), N.copy, ref S[16], p_53);
_ = J.Set(J.Get(b_55, N.rotation, ref S[18]), N.y, ref S[19], ry_54);
_ = J.Set(b_55, N.castShadow, ref S[21], J.Set(b_55, N.receiveShadow, ref S[20], true));
return b_55;
}
double F1_35 = J.N(J.Set(self, N.F1, ref S[23], J.Y(R1_26, ref S[22])));
double F2_36 = J.N(J.Set(self, N.F2, ref S[25], J.Y(R2_27, ref S[24])));
double TOP_37 = J.Set(self, N.TOPy, ref S[28], (y0_23 + J.Gn(J.Get(M_world.GL_104, N.light, ref S[26]), N.TOP, ref S[27])));
_ = J.Set(self, N.decks, ref S[29], J.A());
Val deck_38(double x0_56, double x1_57, double z0_58, double z1_59, double y_60, bool legs_61) { double zc_62 = ((z0_58 + z1_59) / 2d);
_ = J.M(M_world.ramps_155, N.push, ref S[30], J.O(L3, J.C(w_33, x0_56, zc_62, y_60), J.C(w_33, x1_57, zc_62, y_60), ((z1_59 - z0_58) / 2d)));
_ = box_34((x1_57 - x0_56), 1d, (z1_59 - z0_58), snowM_30, J.C(w_33, ((x0_56 + x1_57) / 2d), zc_62, (y_60 - 0.5d)), 0d);
_ = J.M(J.Get(self, N.decks, ref S[31]), N.push, ref S[32], J.O(L4, (J.Xn(C_22, ref S[33]) + x0_56), (J.Xn(C_22, ref S[34]) + x1_57), (J.Zn(C_22, ref S[35]) + z0_58), (J.Zn(C_22, ref S[36]) + z1_59), y_60));
if (legs_61) { { Arr t2 = J.It(J.A((x0_56 + 1.2d), (x1_57 - 1.2d))); for (int it2 = 0; it2 < t2.n; it2++) { Val x_63 = t2.a[it2];
{ { Arr t3 = J.It(J.A((z0_58 + 1.2d), (z1_59 - 1.2d))); for (int it3 = 0; it3 < t3.n; it3++) { Val z_64 = t3.a[it3];
{ double h_65 = ((y_60 - 1d) - y0_23);
Val c_66 = J.C(lv_24, (Val)new Three.Mesh((Val)new Three.CylinderGeometry(0.7d, 1d, h_65, 6d), iceM_29));
_ = J.M(J.Get(c_66, N.position, ref S[37]), N.copy, ref S[38], J.C(w_33, x_63, z_64, (y0_23 + (h_65 / 2d))));
_ = J.Set(c_66, N.castShadow, ref S[39], true);
_ = J.M(M_world.colliders_154, N.push, ref S[40], J.O(L5, J.Add(J.X(C_22, ref S[41]), x_63), J.Add(J.Z(C_22, ref S[42]), z_64), 1d, (y_60 - 1.1d)));
} } }
} } }
}
return default(Val);
}
Val inlay_39(Val R_67) { double wd_68 = (J.N(J.Get(R_67, N.cols, ref S[43])) * J.Gn(M_world.GL_104, N.CS, ref S[44]));
double ht_69 = (J.Gn(R_67, N.nr, ref S[45]) * J.Gn(M_world.GL_104, N.CS, ref S[46]));
_ = box_34(wd_68, 0.03d, ht_69, deepM_31, (Val)new Three.Vector3((J.Gn(R_67, N.x0, ref S[47]) + (wd_68 / 2d)), J.Y(R_67, ref S[48]), (J.Gn(R_67, N.z0, ref S[49]) + (ht_69 / 2d))), 0d);
return default(Val);
}
double lx_40(Val R_70) => (J.Gn(R_70, N.x0, ref S[50]) - J.Xn(C_22, ref S[51]));
double lz_41(Val R_71) => (J.Gn(R_71, N.z0, ref S[52]) - J.Zn(C_22, ref S[53]));
_ = inlay_39(R0_25);
_ = deck_38((lx_40(R1_26) - 3d), (lx_40(R1_26) + 24d), (lz_41(R1_26) - 3d), (lz_41(R1_26) + 24d), F1_35, true);
_ = inlay_39(R1_26);
_ = deck_38((lx_40(R2_27) - 3d), (lx_40(R2_27) + 24d), (lz_41(R2_27) - 3d), (lz_41(R2_27) + 24d), F2_36, true);
_ = inlay_39(R2_27);
Val S_42 = J.Set(self, N.spireAt, ref S[54], J.C(w_33, (-19d), 0d));
{ Val g_72 = J.C(lv_24, (Val)new Three.Mesh((Val)new Three.CylinderGeometry(SPIRE_R_15, (SPIRE_R_15 + 0.8d), (TOP_37 - y0_23), 8d), iceM_29));
_ = J.M(J.M(J.Get(g_72, N.position, ref S[55]), N.copy, ref S[56], S_42), N.setY, ref S[57], ((y0_23 + ((TOP_37 - y0_23) / 2d)) - 0.4d));
_ = J.Set(g_72, N.castShadow, ref S[58], true);
{ double k_73 = 0d;
for (; (k_73 < 7d); k_73++) { { double a_74 = ((k_73 / 7d) * 6.283d);
Val sp_75 = J.C(lv_24, (Val)new Three.Mesh((Val)new Three.ConeGeometry(0.7d, (5d + ((k_73 % 3d) * 2d)), 5d), frostM_32));
_ = J.M(J.M(J.Get(sp_75, N.position, ref S[59]), N.copy, ref S[60], S_42), N.add, ref S[61], J.M(v3_18, N.set, ref S[62], (Lib.Cos(a_74) * (SPIRE_R_15 + 0.9d)), (1.6d + (k_73 % 3d)), (Lib.Sin(a_74) * (SPIRE_R_15 + 0.9d))));
_ = J.M(J.Get(sp_75, N.rotation, ref S[63]), N.set, ref S[64], (Lib.Sin(a_74) * 0.25d), 0d, ((-Lib.Cos(a_74)) * 0.25d));
} } }
_ = J.M(M_world.colliders_154, N.push, ref S[65], J.O(L5, J.X(S_42, ref S[66]), J.Z(S_42, ref S[67]), (SPIRE_R_15 + 0.3d), (TOP_37 - 0.35d)));
}
Val T_43 = J.Set(self, N.topAt, ref S[70], J.M(J.M(S_42, N.clone, ref S[68]), N.setY, ref S[69], TOP_37));
_ = J.M(self, N.floor, ref S[71], T_43, TOP_37, TOP_R_16, 12575990d);
{ double k_76 = 0d;
for (; (k_76 < 8d); k_76++) { { double a_77 = (((k_76 / 8d) * 6.283d) + 0.2d);
Val c_78 = J.C(lv_24, (Val)new Three.Mesh((Val)new Three.ConeGeometry(0.35d, (2.2d + (k_76 % 2d)), 5d), frostM_32));
_ = J.M(J.M(J.Get(c_78, N.position, ref S[72]), N.copy, ref S[73], T_43), N.add, ref S[74], J.M(v3_18, N.set, ref S[75], (Lib.Cos(a_77) * (TOP_R_16 - 0.4d)), 1.1d, (Lib.Sin(a_77) * (TOP_R_16 - 0.4d))));
} } }
{ double k_79 = 0d;
for (; (k_79 < 10d); k_79++) { { double a_80 = ((k_79 / 10d) * 6.283d);
Val c_81 = J.C(lv_24, (Val)new Three.Mesh((Val)new Three.ConeGeometry(0.3d, (1.4d + ((k_79 % 3d) * 0.8d)), 5d), iceM_29));
_ = J.M(J.M(J.Get(c_81, N.position, ref S[76]), N.copy, ref S[77], T_43), N.add, ref S[78], J.M(v3_18, N.set, ref S[79], (Lib.Cos(a_80) * (TOP_R_16 - 0.6d)), ((-1.4d) - ((k_79 % 3d) * 0.4d)), (Lib.Sin(a_80) * (TOP_R_16 - 0.6d))));
_ = J.Set(J.Get(c_81, N.rotation, ref S[81]), N.x, ref S[82], Math.PI);
} } }
_ = J.M(self, N.makeChest, ref S[83], J.M(T_43, N.clone, ref S[84]), 5929618d, 12575990d);
_ = J.M(self, N.beam, ref S[85], J.M(J.M(T_43, N.clone, ref S[86]), N.setY, ref S[87], (TOP_37 + 2d)), 12575990d);
_ = J.Set(self, N.steps, ref S[88], J.A());
{ double k_82 = 0d;
for (; (k_82 < STEPS_12); k_82++) { { double a_83 = (0.8d + (k_82 * 0.3d));
double y_84 = (F2_36 + (((k_82 + 1d) * (TOP_37 - F2_36)) / (STEPS_12 + 0.5d)));
Val p_85 = J.M(J.M(J.M(S_42, N.clone, ref S[89]), N.add, ref S[90], J.M(v3_18, N.set, ref S[91], (Lib.Cos(a_83) * STAIR_R_14), 0d, (Lib.Sin(a_83) * STAIR_R_14))), N.setY, ref S[92], y_84);
Val m_86 = J.C(lv_24, (Val)new Three.Mesh((Val)new Three.CylinderGeometry(STEP_R_13, (STEP_R_13 * 0.5d), 0.6d, 7d), iceM_29));
_ = J.M(J.M(J.Get(m_86, N.position, ref S[93]), N.copy, ref S[94], p_85), N.setY, ref S[95], (y_84 - 0.3d));
_ = J.M(J.Get(m_86, N.scale, ref S[96]), N.setScalar, ref S[97], 0.01d);
_ = J.Set(m_86, N.visible, ref S[98], false);
Val pf_87 = J.O(L6, J.X(p_85, ref S[99]), J.Z(p_85, ref S[100]), STEP_R_13, (-1000000000d), (-1000000000d), false);
_ = J.M(J.Get(G_20, N.platforms, ref S[101]), N.push, ref S[102], pf_87);
_ = J.M(J.Get(self, N.steps, ref S[103]), N.push, ref S[104], J.O(L7, p_85, y_84, m_86, pf_87, false));
} } }
_ = J.Set(self, N.stairT, ref S[105], 0d);
_ = J.Set(self, N.springs, ref S[106], J.A());
{ double i_88 = 0d;
for (; (i_88 < J.N(J.Get(R0_25, N.cols, ref S[108]))); i_88++) { { { double j_89 = 0d;
for (; (j_89 < J.Gn(R0_25, N.nr, ref S[110])); j_89++) { { if (J.Eq(J.At(J.At(J.Get(R0_25, N.@base, ref S[111]), j_89), i_88), (Val)("o"))) { _ = J.M(J.Get(self, N.springs, ref S[112]), N.push, ref S[113], J.A(i_88, j_89));
}
} } }
} } }
_ = J.Set(self, N.plate0, ref S[117], J.M(J.Get(Gl_21, N.plates, ref S[114]), N.find, ref S[115], J.F1((_9, q_90) => (Val)(J.Eq(J.Get(q_90, N.R, ref S[116]), R0_25)))));
{ Val lp_91 = J.Set(self, N.liftAt, ref S[118], J.C(w_33, 9d, 0d));
_ = J.Set(self, N.lift, ref S[121], J.O(L8, J.X(lp_91, ref S[119]), J.Z(lp_91, ref S[120]), 1.6d, (y0_23 + 0.3d), (y0_23 - 0.1d), true, 0d));
_ = J.M(J.Get(G_20, N.platforms, ref S[122]), N.push, ref S[123], J.Get(self, N.lift, ref S[124]));
Val g_92 = J.Set(self, N.liftM, ref S[125], J.C(lv_24, (Val)new Three.Group()));
_ = J.M(J.M(J.Get(g_92, N.position, ref S[126]), N.copy, ref S[127], lp_91), N.setY, ref S[128], J.Get(J.Get(self, N.lift, ref S[129]), N.top, ref S[130]));
Val d_93 = (Val)new Three.Mesh((Val)new Three.CylinderGeometry(1.6d, 1.3d, 0.5d, 10d), iceM_29);
_ = J.Set(J.Get(d_93, N.position, ref S[132]), N.y, ref S[133], (-0.25d));
_ = J.Set(d_93, N.castShadow, ref S[135], J.Set(d_93, N.receiveShadow, ref S[134], true));
_ = J.M(g_92, N.add, ref S[136], d_93);
Val rg_94 = (Val)new Three.Mesh((Val)new Three.TorusGeometry(1.5d, 0.08d, 4d, 20d), (Val)new Three.MeshBasicMaterial(J.O(L9, 12575990d)));
_ = J.Set(J.Get(rg_94, N.rotation, ref S[138]), N.x, ref S[139], (Math.PI / 2d));
_ = J.Set(J.Get(rg_94, N.position, ref S[141]), N.y, ref S[142], 0.04d);
_ = J.M(g_92, N.add, ref S[143], rg_94);
{ Arr t8 = (kept228 ??= J.It(J.A((-1d), 1d))); for (int it8 = 0; it8 < t8.n; it8++) { Val e_95 = t8.a[it8];
{ Val post_96 = J.C(lv_24, (Val)new Three.Mesh((Val)new Three.CylinderGeometry(0.16d, 0.2d, ((F1_35 - y0_23) + 3d), 6d), iceM_29));
_ = J.M(J.M(J.M(J.Get(post_96, N.position, ref S[144]), N.copy, ref S[145], lp_91), N.add, ref S[146], J.M(v3_18, N.set, ref S[147], (J.N(e_95) * 2.2d), 0d, 0d)), N.setY, ref S[148], (y0_23 + (((F1_35 - y0_23) + 3d) / 2d)));
_ = J.M(M_world.colliders_154, N.push, ref S[149], J.O(L5, (J.Xn(lp_91, ref S[150]) + (J.N(e_95) * 2.2d)), J.Z(lp_91, ref S[151]), 0.25d, (F1_35 + 2.5d)));
} } }
}
{ double z0_97 = (lz_41(R1_26) + 18d);
double z1_98 = (lz_41(R2_27) - 3d);
_ = J.M(M_world.ramps_155, N.push, ref S[152], J.O(L3, J.C(w_33, 0d, z0_97, F2_36), J.C(w_33, 0d, z1_98, F2_36), 1.5d));
_ = box_34(3d, 0.6d, (z1_98 - z0_97), iceM_29, J.C(w_33, 0d, ((z0_97 + z1_98) / 2d), (F2_36 - 0.3d)), 0d);
{ Arr t9 = (kept229 ??= J.It(J.A((-1d), 1d))); for (int it9 = 0; it9 < t9.n; it9++) { Val e_99 = t9.a[it9];
{ _ = box_34(0.18d, 0.7d, (z1_98 - z0_97), frostM_32, J.C(w_33, (J.N(e_99) * 1.45d), ((z0_97 + z1_98) / 2d), (F2_36 + 0.35d)), 0d);
} } }
{ double k_100 = 0d;
for (; (k_100 < 7d); k_100++) { { Val c_101 = J.C(lv_24, (Val)new Three.Mesh((Val)new Three.ConeGeometry(0.22d, (1d + ((k_100 % 3d) * 0.7d)), 5d), frostM_32));
_ = J.M(J.Get(c_101, N.position, ref S[153]), N.copy, ref S[154], J.C(w_33, ((-1.2d) + (k_100 * 0.4d)), ((z0_97 + 0.3d) + ((k_100 % 2d) * 0.5d)), ((F2_36 - 0.9d) - ((k_100 % 3d) * 0.35d))));
_ = J.Set(J.Get(c_101, N.rotation, ref S[156]), N.x, ref S[157], Math.PI);
} } }
_ = J.Set(self, N.gangTip, ref S[158], J.C(w_33, 0d, (z0_97 + 1.2d), F2_36));
}
_ = J.Set(self, N.icicles, ref S[168], J.M(J.A(J.A(3.2d, (-2.6d), (F1_35 + 2.3d)), J.A(3.2d, 0.4d, (F1_35 + 4.6d))), N.map, ref S[159], J.F1((_10, p10_0) => { Val x_102 = J.At(p10_0, 0d);
Val z_103 = J.At(p10_0, 1d);
Val y_104 = J.At(p10_0, 2d);
Val p_105 = J.C(w_33, x_102, z_103, y_104);
Val m_106 = J.C(lv_24, (Val)new Three.Mesh((Val)new Three.CylinderGeometry(1.1d, 0.2d, 1.6d, 6d), frostM_32));
_ = J.M(J.M(J.Get(m_106, N.position, ref S[160]), N.copy, ref S[161], p_105), N.setY, ref S[162], (J.N(y_104) - 0.8d));
_ = J.Set(m_106, N.visible, ref S[163], false);
Val pf_107 = J.O(L10, J.X(p_105, ref S[164]), J.Z(p_105, ref S[165]), 1.1d, (-1000000000d), (-1000000000d), false, y_104);
_ = J.M(J.Get(G_20, N.platforms, ref S[166]), N.push, ref S[167], pf_107);
return J.O(L11, m_106, pf_107);
})));
_ = J.Set(self, N.plates2, ref S[172], J.M(J.Get(Gl_21, N.plates, ref S[169]), N.filter, ref S[170], J.F1((_11, q_108) => (Val)(J.Eq(J.Get(q_108, N.R, ref S[171]), R2_27)))));
return default(Val);
}
public static Val Rimelight_19_restoreMore(Val self) { Val S_109 = J.Get(self, N.S, ref S[173]);
if (J.T(J.Get(S_109, N.f2, ref S[174]))) { _ = J.M(self, N.showIcicles, ref S[175]);
}
if (J.T(J.Get(S_109, N.stair, ref S[176]))) { _ = J.Set(self, N.stairT, ref S[177], 99d);
}
return default(Val);
}
public static Val Rimelight_19_showIcicles(Val self) { { Arr t11 = J.It(J.Get(self, N.icicles, ref S[178])); for (int it11 = 0; it11 < t11.n; it11++) { Val c_110 = t11.a[it11];
{ _ = J.Set(J.Get(c_110, N.m, ref S[180]), N.visible, ref S[181], true);
_ = J.Set(J.Get(c_110, N.pf, ref S[183]), N.solid, ref S[184], true);
_ = J.Set(J.Get(c_110, N.pf, ref S[188]), N.top, ref S[189], J.Y(J.Get(c_110, N.pf, ref S[186]), ref S[187]));
_ = J.Set(J.Get(c_110, N.pf, ref S[193]), N.bottom, ref S[194], (J.Yn(J.Get(c_110, N.pf, ref S[191]), ref S[192]) - 0.4d));
} } }
return default(Val);
}
public static Val Rimelight_19_prize(Val self) { return default(Val);
}
public static Val Rimelight_19_onDeck(Val self, Val p_111, Val p15_1) { Val dy_112 = J.Def(p15_1) ? p15_1 : (Val)(1.5d);
return J.M(J.Get(self, N.decks, ref S[195]), N.find, ref S[196], J.F1((_16, d_113) => (Val)((((((J.Xn(p_111, ref S[199]) > J.Gn(d_113, N.x0, ref S[200])) && (J.Xn(p_111, ref S[203]) < J.Gn(d_113, N.x1, ref S[204]))) && (J.Zn(p_111, ref S[207]) > J.Gn(d_113, N.z0, ref S[208]))) && (J.Zn(p_111, ref S[211]) < J.Gn(d_113, N.z1, ref S[212]))) && (Math.Abs((J.Yn(p_111, ref S[215]) - J.Yn(d_113, ref S[216]))) < J.N(dy_112))))));
}
public static Val Rimelight_19_fizzle(Val self, Val p_114) { _ = M_fx.burst_22(J.M(v3_18, N.set, ref S[217], J.X(p_114, ref S[218]), (J.Yn(p_114, ref S[219]) + 0.3d), J.Z(p_114, ref S[220])), J.O(L12, 10d, 14677247d, 2d, 0.4d, 0.3d));
_ = J.M(J.Get(self, N.G, ref S[221]), N.hintOnce, ref S[222], "rlight-terra", "The Rimelight's floors are too thin for a pillar. On the ice, Terra raises a stud.", 8d);
return (Val)(true);
}
public static Val Rimelight_19_terraHere(Val self, Val p_115) { if (((!J.T(J.M(self, N.here, ref S[223])) || J.T(J.M(J.Get(self, N.Gl, ref S[224]), N.cellAt, ref S[225], J.X(p_115, ref S[226]), J.Z(p_115, ref S[227]), J.Y(p_115, ref S[228])))) || !J.T(J.M(self, N.onDeck, ref S[229], p_115)))) { return (Val)(false);
}
return J.M(self, N.fizzle, ref S[230], p_115);
}
public static Val Rimelight_19_terraAt(Val self, Val t_116) { if ((((!J.T(J.M(self, N.here, ref S[231])) || J.T(J.M(J.Get(self, N.Gl, ref S[232]), N.cellAt, ref S[233], J.X(t_116, ref S[234]), J.Z(t_116, ref S[235]), J.Y(t_116, ref S[236])))) || !J.T(J.M(self, N.onDeck, ref S[237], t_116))) || !J.T(J.M(self, N.onDeck, ref S[238], J.Get(J.Get(J.Get(self, N.G, ref S[239]), N.player, ref S[240]), N.pos, ref S[241]))))) { return (Val)(false);
}
return J.M(self, N.fizzle, ref S[242], t_116);
}
public static Val Rimelight_19_solidHit(Val self, Val pos_117) { if (!J.T(J.M(self, N.here, ref S[243]))) { return (Val)(false);
}
Val d_118 = J.M(self, N.onDeck, ref S[244], pos_117, 1.2d);
return (Val)((!!J.T(d_118) && (J.Yn(pos_117, ref S[247]) < (J.Yn(d_118, ref S[248]) + 0.2d))));
}
public static Val Rimelight_19_tick(Val self, Val dt_119) { Val p_123 = default(Val);
Val G_120 = J.Get(self, N.G, ref S[249]);
Val S_121 = J.Get(self, N.S, ref S[250]);
Val pl_122 = J.Get(G_120, N.player, ref S[251]);
p_123 = J.Get(pl_122, N.pos, ref S[252]);
Val Gl_124 = J.Get(self, N.Gl, ref S[253]);
if ((Lib.Random() < (J.N(dt_119) * 14d))) { Val t18 = J.At(J.Get(self, N.springs, ref S[254]), (double)(J.I((Lib.Random() * J.Len(J.Get(self, N.springs, ref S[255])))) | J.I(0d)));
Val i_126 = J.At(t18, 0d);
Val j_127 = J.At(t18, 1d);
Val R_128 = J.Get(J.Get(Gl_124, N.rinks, ref S[256]), N.l0, ref S[257]);
if (J.Eq(J.M(Gl_124, N.kind, ref S[258], R_128, i_126, j_127), (Val)("o"))) { Val c_129 = J.M(Gl_124, N.cellPos, ref S[259], R_128, i_126, j_127);
_ = M_fx.spawn_19(J.M(v3_18, N.set, ref S[260], (J.Xn(c_129, ref S[261]) + ((Lib.Random() - 0.5d) * 2.4d)), (J.Yn(c_129, ref S[262]) + 0.2d), (J.Zn(c_129, ref S[263]) + ((Lib.Random() - 0.5d) * 2.4d))), J.O(L13, 0d, 1.4d, 0d), J.O(L14, 15398655d, 1.4d, 0.9d));
}
}
{ Val L_130 = J.Get(self, N.lift, ref S[264]);
bool on_131 = J.Eq(J.Get(pl_122, N.standingOn, ref S[265]), L_130);
Val go_132 = (J.T(out Val t19, J.Get(S_121, N.lift, ref S[266])) ? t19 : (J.NN(out Val t20, J.Get(self, N.plate0, ref S[267])) ? J.Get(t20, N.pressed, ref S[268]) : default(Val)));
_ = J.Set(self, N.offT, ref S[270], (on_131 ? (Val)(0d) : J.Add((Val)((J.T(out double t21, J.Gn(self, N.offT, ref S[269])) ? t21 : 0d)), dt_119)));
if (((J.T(go_132) && !J.T(J.Get(S_121, N.lift, ref S[271]))) && on_131)) { _ = J.Set(S_121, N.lift, ref S[272], 1d);
_ = J.M(G_120, N.save, ref S[273]);
_ = M_audio.sfx_20((Val)("chime"), default(Val));
}
Val want_133 = ((J.T(go_132) && on_131) ? J.Get(self, N.F1, ref S[274]) : ((J.Gn(self, N.offT, ref S[276]) > 1.5d) ? (Val)((J.Gn(self, N.y0, ref S[277]) + 0.3d)) : J.Get(L_130, N.top, ref S[278])));
double d_134 = (J.N(want_133) - J.N(J.Get(L_130, N.top, ref S[279])));
double mv_135 = (Lib.Sign(d_134) * Lib.Min(Math.Abs(d_134), (LIFT_V_11 * J.N(dt_119))));
_ = J.Set(L_130, N.top, ref S[281], J.Add(J.Get(L_130, N.top, ref S[280]), (Val)(mv_135)));
_ = J.Set(L_130, N.bottom, ref S[283], (J.N(J.Get(L_130, N.top, ref S[282])) - 0.4d));
_ = J.Set(L_130, N.vy, ref S[284], (mv_135 / Lib.Max(J.N(dt_119), 0.0001d)));
_ = J.Set(J.Get(J.Get(self, N.liftM, ref S[288]), N.position, ref S[289]), N.y, ref S[290], J.Get(L_130, N.top, ref S[287]));
}
if (((!J.T(J.Get(S_121, N.f2, ref S[291])) && J.T(J.Get(pl_122, N.grounded, ref S[292]))) && J.Eq((J.NN(out Val t23, J.M(self, N.onDeck, ref S[293], p_123, 0.6d)) ? J.Y(t23, ref S[294]) : default(Val)), J.Get(self, N.F2, ref S[295])))) { _ = J.Set(S_121, N.f2, ref S[296], 1d);
_ = J.M(self, N.showIcicles, ref S[297]);
_ = J.M(G_120, N.save, ref S[298]);
_ = M_audio.sfx_20((Val)("ice"), default(Val));
_ = J.M(J.Get(G_120, N.ui, ref S[299]), N.banner, ref S[300], "the Rimelight", "The second floor", "Icicles grow down from the gangway");
}
if (((!J.T(J.Get(S_121, N.stair, ref S[301])) && J.T(J.Len(J.Get(self, N.plates2, ref S[302])))) && J.T(J.M(J.Get(self, N.plates2, ref S[303]), N.every, ref S[304], J.F1((_22, q_136) => J.Get(q_136, N.pressed, ref S[305])))))) { _ = J.Set(S_121, N.stair, ref S[306], 1d);
_ = J.Set(self, N.stairT, ref S[307], 0d);
_ = J.M(G_120, N.save, ref S[308]);
_ = M_audio.sfx_20((Val)("fanfare"), default(Val));
_ = M_input.rumble_8(0.6d, 0.5d, 500d);
_ = J.M(J.Get(G_120, N.ui, ref S[309]), N.banner, ref S[310], "both plates held", "The stair grows", "Round the spire, to the top");
}
if (J.T(J.Get(S_121, N.stair, ref S[311]))) { _ = J.Set(self, N.stairT, ref S[313], J.Add(J.Get(self, N.stairT, ref S[312]), dt_119));
{ double k_137 = 0d;
for (; (k_137 < J.Len(J.Get(self, N.steps, ref S[315]))); k_137++) { { Val s_138 = J.At(J.Get(self, N.steps, ref S[316]), k_137);
bool due_139 = (J.N(J.Get(self, N.stairT, ref S[318])) > (k_137 * STEP_T_17));
if ((due_139 && !J.T(J.Get(s_138, N.on, ref S[319])))) { _ = J.Set(s_138, N.on, ref S[320], true);
_ = J.Set(J.Get(s_138, N.m, ref S[322]), N.visible, ref S[323], true);
_ = J.Set(J.Get(s_138, N.pf, ref S[325]), N.solid, ref S[326], true);
_ = J.Set(J.Get(s_138, N.pf, ref S[329]), N.top, ref S[330], J.Y(s_138, ref S[328]));
_ = J.Set(J.Get(s_138, N.pf, ref S[333]), N.bottom, ref S[334], (J.Yn(s_138, ref S[332]) - 0.4d));
if ((J.N(J.Get(self, N.stairT, ref S[336])) < 30d)) { _ = M_audio.sfx_20((Val)("ice"), default(Val));
_ = M_fx.burst_22(J.Get(s_138, N.p, ref S[337]), J.O(L12, 12d, 15268095d, 3d, 0.5d, 0.4d));
}
}
if ((J.T(J.Get(s_138, N.on, ref S[338])) && (J.Xn(J.Get(J.Get(s_138, N.m, ref S[342]), N.scale, ref S[343]), ref S[344]) < 1d))) { _ = J.M(J.Get(J.Get(s_138, N.m, ref S[345]), N.scale, ref S[346]), N.setScalar, ref S[347], Lib.Min(1d, (J.Xn(J.Get(J.Get(s_138, N.m, ref S[348]), N.scale, ref S[349]), ref S[350]) + (J.N(dt_119) * 5d))));
}
} } }
}
Val near_125(Val q_140, double r_141, double dy_142) => (J.T(out Val t28, (J.T(out Val t29, q_140) ? (Val)((Lib.Hypot((J.Xn(p_123, ref S[355]) - J.Xn(q_140, ref S[356])), (J.Zn(p_123, ref S[357]) - J.Zn(q_140, ref S[358]))) < r_141)) : t29)) ? (Val)((Math.Abs((J.Yn(p_123, ref S[361]) - J.Yn(q_140, ref S[362]))) < dy_142)) : t28);
if (J.T(near_125(J.Get(self, N.liftAt, ref S[363]), 18d, 4d))) { _ = J.M(G_120, N.hintOnce, ref S[364], "rlight-0", "Warm springs: they never freeze. A block that sinks in one plugs it, and forms again at home. The plate by the lift wants a block.", 12d);
}
if (((Math.Abs((J.Yn(p_123, ref S[367]) - J.Gn(self, N.F1, ref S[368]))) < 1.5d) && J.T(J.M(self, N.onDeck, ref S[369], p_123)))) { _ = J.M(G_120, N.hintOnce, ref S[370], "rlight-1", "The gangway overhead is a double jump from a block's top. A stud stops a sliding block where no rock will.", 12d);
}
if (((Math.Abs((J.Yn(p_123, ref S[373]) - J.Gn(self, N.F2, ref S[374]))) < 1.5d) && J.T(J.M(self, N.onDeck, ref S[375], p_123)))) { _ = J.M(G_120, N.hintOnce, ref S[376], "rlight-2", "Two plates. A block on each, and the spire grows a stair. Ember melts a block back home if one sticks.", 12d);
}
return default(Val);
}
}
}
