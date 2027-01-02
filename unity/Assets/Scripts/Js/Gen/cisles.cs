// Written by unity/tools/translate from src/cisles.js. Do not edit: change the browser game and run the tool again.
#pragma warning disable
using System;
using Unity.IL2CPP.CompilerServices;

namespace Wisp.Js {
[Il2CppSetOption(Option.NullChecks, false), Il2CppSetOption(Option.ArrayBoundsChecks, false)]
public static class M_cisles {
static readonly Site[] S = new Site[1058];
static readonly Lit L0 = new Lit(N.a, N.d);
static readonly Lit L1 = new Lit(N.z, N.w, N.x);
static readonly Lit L2 = new Lit(N.color, N.emissive, N.emissiveIntensity, N.rim);
static readonly Lit L3 = new Lit(N.color);
static readonly Lit L4 = new Lit(N.n, N.color, N.speed, N.life, N.size, N.up);
static readonly Lit L5 = new Lit(N.x, N.y, N.z);
static readonly Lit L6 = new Lit(N.color, N.life, N.size);
static readonly Lit L7 = new Lit(N.color, N.flatShading);
static readonly Lit L8 = new Lit(N.color, N.emissive, N.flatShading);
static readonly Lit L9 = new Lit(N.map, N.color);
static readonly Lit L10 = new Lit(N.x, N.z, N.r, N.top, N.bottom, N.solid);
static readonly Lit L11 = new Lit(N.m, N.p);
static readonly Lit L12 = new Lit(N.x, N.z, N.r, N.top, N.bottom, N.solid, N.@base);
static readonly Lit L13 = new Lit(N.run, N.k, N.pos, N.h, N.phase, N.lava, N.rock, N.glow, N.plat, N.frozen, N.lift);
static readonly Lit L14 = new Lit(N.i, N.pos, N.lit, N.radius);
static readonly Lit L15 = new Lit(N.x, N.z, N.r, N.top, N.camOnly);
static readonly Lit L16 = new Lit(N.cspout);
static readonly Lit L17 = new Lit(N.color, N.emissive, N.side, N.flatShading);
static readonly Lit L18 = new Lit(N.x, N.z, N.r, N.top);
static readonly Lit L19 = new Lit(N.i, N.pos, N.hang, N.shine, N.rung, N.swing);
static readonly Lit L20 = new Lit(N.x, N.z, N.r, N.top, N.bottom, N.solid, N.vx, N.vz, N.raft);
static readonly Lit L21 = new Lit(N.m, N.p, N.a, N.rr, N.push, N.bob);
static readonly Lit L22 = new Lit(N.i, N.pos, N.top, N.coals, N.glow, N.heap, N.@out, N.douse, N.hitCd, N.spawnT, N.kids);
static readonly Lit L23 = new Lit(N.n, N.color, N.speed, N.life, N.size);
static readonly Lit L24 = new Lit(N.n, N.color, N.speed, N.life, N.size, N.flat);
static readonly Lit L25 = new Lit(N.html, N.act);
static readonly Lit L26 = new Lit(N.color, N.life, N.size, N.gravity);
static readonly Lit L27 = new Lit(N.dx, N.dz, N.spouts, N.mesa, N.end, N.chimney);
public static Val v3_20;
public static Val RUNS_22;
public static double STEP_23;
public static Val SPOUT_H_24;
public static double MESA_H_25;
public static double MESA_R_26;
public static double COL_R_27;
public static double RUN_W_28;
public static double FROZEN_29;
public static double CYCLE_30;
public static double LEAP_31;
public static Val GEO_33;
public static double LAKE_R_34;
public static Val BELL_ISLETS_35;
public static Val MID_ISLET_36;
public static Val NESTS_37;
public static Val CREEK_38;
public static Val SPIRE_39;
public static string LAKE_ISLE_42;
public static Val cBody_43;
public static Val cEyes_44;
public static readonly Cls Cinderling_45 = new Cls("Cinderling");
public static readonly Cls CIsles_46 = new Cls("CIsles");
static Arr kept43;
static Arr kept44;
static Arr kept45;
static Arr kept46;
static Val runGeo_32_c; public static Val runGeo_32_v { get { if (!J.NN(runGeo_32_c)) runGeo_32_c = J.F1((_, a0) => runGeo_32(a0)); return runGeo_32_c; } }
internal static bool begun;
// As before the first start: nothing of the last one is held on to.
public static void Again() { begun = false; v3_20 = default(Val); RUNS_22 = default(Val); STEP_23 = default(double); SPOUT_H_24 = default(Val); MESA_H_25 = default(double); MESA_R_26 = default(double); COL_R_27 = default(double); RUN_W_28 = default(double); FROZEN_29 = default(double); CYCLE_30 = default(double); LEAP_31 = default(double); GEO_33 = default(Val); LAKE_R_34 = default(double); BELL_ISLETS_35 = default(Val); MID_ISLET_36 = default(Val); NESTS_37 = default(Val); CREEK_38 = default(Val); SPIRE_39 = default(Val); LAKE_ISLE_42 = default(string); cBody_43 = default(Val); cEyes_44 = default(Val); }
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
v3_20 = (Val)new Three.Vector3();
RUNS_22 = J.A(J.O(L0, J.A(8d, (-16d)), J.A(0d, (-1d))), J.O(L0, J.A((-16.4d), 11.2d), J.A((-0.6d), 0.8d)), J.O(L0, J.A(14d, 16d), J.A(0d, 1d)));
STEP_23 = 3.6d;
SPOUT_H_24 = J.A(2.6d, 5d, 7.4d);
MESA_H_25 = 9.8d;
MESA_R_26 = 3.2d;
COL_R_27 = 1.3d;
RUN_W_28 = 3.4d;
FROZEN_29 = 24d;
CYCLE_30 = 5.5d;
LEAP_31 = 2.6d;
GEO_33 = J.M(RUNS_22, N.map, ref S[0], runGeo_32_v);
LAKE_R_34 = 31d;
BELL_ISLETS_35 = J.M(J.A(200d, 320d, 80d), N.map, ref S[1], J.F1((_1, deg_58) => J.A((Lib.Cos(((J.N(deg_58) * Math.PI) / 180d)) * 16.8d), (Lib.Sin(((J.N(deg_58) * Math.PI) / 180d)) * 16.8d), 3.2d)));
MID_ISLET_36 = J.A(0d, 0d, 2.4d);
NESTS_37 = J.A(J.A((-22d), (-8d)), J.A(22d, (-10d)), J.A(0d, (-24d)));
CREEK_38 = J.O(L1, (16d * M_world.SC_28), 2.9d, 35d);
SPIRE_39 = J.A((-13d), 27d);
LAKE_ISLE_42 = "craft";
cBody_43 = M_entities.sootGeo_69(0.72d, J.A(J.A(1.4d, 0.12d, 0.7d, 0.55d), J.A(3.7d, 0.7d, 0.45d, 0.45d), J.A(5.6d, 0.7d, 0.5d, 0.45d), J.A(0.4d, 0.75d, 0.35d, 0.4d)), 0.82d);
cEyes_44 = J.A(M_entities.sulkEye_70(0.15d, (Val)((-1d)), 0.25d, 0.45d), M_entities.sulkEye_70(0.15d, (Val)(1d), 0.25d, 0.45d));
Cinderling_45.Setup((Val)M_entities.Gloomling_79);
Cinderling_45.ctor = (Fn)J.F3(Cinderling_45_ctor).o;
Cinderling_45.Method(N.build, J.F1(Cinderling_45_build));
Cinderling_45.Method(N.damage, J.F5(Cinderling_45_damage));
Cinderling_45.Method(N.update, J.F2(Cinderling_45_update));
CIsles_46.Setup(default(Val));
CIsles_46.ctor = (Fn)J.F1(CIsles_46_ctor).o;
CIsles_46.Method(N.lights, J.F0(CIsles_46_lights));
CIsles_46.Method(N.restore, J.F0(CIsles_46_restore));
CIsles_46.Method(N.progress, J.F0(CIsles_46_progress));
CIsles_46.Method(N.announce, J.F5(CIsles_46_announce));
CIsles_46.Method(N.kindle, J.F2(CIsles_46_kindle));
CIsles_46.Method(N.freeze, J.F1(CIsles_46_freeze));
CIsles_46.Method(N.melt, J.F1(CIsles_46_melt));
CIsles_46.Method(N.leap, J.F2(CIsles_46_leap));
CIsles_46.Method(N.placeRaft, J.F1(CIsles_46_placeRaft));
CIsles_46.Method(N.ring, J.F2(CIsles_46_ring));
CIsles_46.Method(N.quench, J.F2(CIsles_46_quench));
CIsles_46.Method(N.waterAt, J.F2(CIsles_46_waterAt));
CIsles_46.Method(N.fireAt, J.F2(CIsles_46_fireAt));
CIsles_46.Method(N.gust, J.F2(CIsles_46_gust));
CIsles_46.Method(N.targets, J.F3(CIsles_46_targets));
CIsles_46.Method(N.solidHit, J.F1(CIsles_46_solidHit));
CIsles_46.Method(N.interact, J.F1(CIsles_46_interact));
CIsles_46.Method(N.update, J.F1(CIsles_46_update));
return default(Val);
}
public static Val Cinderling_45_ctor(Val self, Val pos_73, Val scene_74, Val isle_75) { _ = M_entities.Gloomling_79_ctor(self, pos_73, scene_74, isle_75);
_ = J.Set(self, N.fearless, ref S[4], J.Set(self, N.fireproof, ref S[3], J.Set(self, N.wetHurts, ref S[2], true)));
_ = J.Set(self, N.hp, ref S[5], 3d);
_ = J.Set(self, N.speed, ref S[6], 4.3d);
_ = J.Set(self, N.reward, ref S[7], 4d);
_ = J.Set(self, N.lastSoak, ref S[8], 0d);
return default(Val);
}
public static Val Cinderling_45_build(Val self, Val g_76) { _ = J.Set(self, N.body, ref S[9], (Val)new Three.Mesh(cBody_43, M_entities.gloomMat_68(J.O(L2, 5906448d, 13120520d, 0.9d, 16752688d))));
_ = J.Set(J.Get(self, N.body, ref S[11]), N.castShadow, ref S[12], true);
_ = J.Set(J.Get(J.Get(self, N.body, ref S[15]), N.position, ref S[16]), N.y, ref S[17], 0.75d);
_ = J.M(g_76, N.add, ref S[18], J.Get(self, N.body, ref S[19]));
Val em_77 = (Val)new Three.MeshBasicMaterial(J.O(L3, (Val)new Three.Color(2d, 1.7d, 0.8d)));
{ Arr t3 = (kept43 ??= J.It(J.A((-1d), 1d))); for (int it3 = 0; it3 < t3.n; it3++) { Val sx_78 = t3.a[it3];
{ Val e_79 = (Val)new Three.Mesh(J.At(cEyes_44, ((J.N(sx_78) < 0d) ? 0d : 1d)), em_77);
_ = J.M(J.Get(e_79, N.position, ref S[20]), N.set, ref S[21], (J.N(sx_78) * 0.27d), 0.92d, 0.64d);
_ = J.Set(J.Get(e_79, N.rotation, ref S[23]), N.y, ref S[24], (J.N(sx_78) * 0.38d));
_ = J.M(g_76, N.add, ref S[25], e_79);
} } }
_ = J.Set(self, N.flame, ref S[26], M_fx.glowSprite_24((Val)(16742954d), 3d, 0.7d));
_ = J.Set(J.Get(J.Get(self, N.flame, ref S[29]), N.position, ref S[30]), N.y, ref S[31], 0.9d);
_ = J.M(g_76, N.add, ref S[32], J.Get(self, N.flame, ref S[33]));
return default(Val);
}
public static Val Cinderling_45_damage(Val self, Val n_80, Val from_81, Val G_82, Val knock_83, Val heavy_84) { if ((J.Eq(J.Get(J.Get(G_82, N.spells, ref S[34]), N.hitKind, ref S[35]), (Val)("fire")) && (J.N(J.Get(self, N.frozen, ref S[37])) <= 0d))) { _ = J.Set(self, N.hp, ref S[38], 3d);
_ = J.Set(self, N.hitT, ref S[39], 0.15d);
_ = J.Set(self, N.flare, ref S[40], 1d);
_ = M_fx.burst_22(J.M(v3_20, N.set, ref S[41], J.X(J.Get(self, N.pos, ref S[42]), ref S[43]), (J.Yn(J.Get(self, N.pos, ref S[44]), ref S[45]) + 1d), J.Z(J.Get(self, N.pos, ref S[46]), ref S[47])), J.O(L4, 16d, 16756816d, 5d, 0.5d, 0.5d, 3d));
_ = J.M(G_82, N.hintOnce, ref S[48], "cinderling", "Cinderlings drink fire. Water hurts them, and wind on a wet one freezes it.", 9d);
return (Val)(false);
}
return M_entities.Gloomling_79_damage(self, n_80, from_81, G_82, knock_83, heavy_84);
}
public static Val Cinderling_45_update(Val self, Val dt_85, Val G_86) { if (((!J.T(J.Get(self, N.dead, ref S[49])) && (J.Gn(self, N.soak, ref S[52]) > (J.Gn(self, N.lastSoak, ref S[53]) + 0.5d))) && (J.N(J.Get(self, N.frozen, ref S[55])) <= 0d))) { _ = J.Set(self, N.hp, ref S[57], (J.Gn(self, N.hp, ref S[56]) - 1d));
_ = J.Set(self, N.hitT, ref S[58], 0.25d);
_ = M_audio.sfx_20((Val)("burn"), 0.7d);
_ = M_fx.burst_22(J.M(v3_20, N.set, ref S[59], J.X(J.Get(self, N.pos, ref S[60]), ref S[61]), (J.Yn(J.Get(self, N.pos, ref S[62]), ref S[63]) + 1d), J.Z(J.Get(self, N.pos, ref S[64]), ref S[65])), J.O(L4, 20d, 14211296d, 4d, 0.9d, 0.7d, 3d));
if ((J.Gn(self, N.hp, ref S[67]) <= 0d)) { _ = J.M(self, N.die, ref S[68], G_86, true);
}
}
_ = J.Set(self, N.lastSoak, ref S[70], J.Get(self, N.soak, ref S[69]));
_ = J.Set(self, N.flare, ref S[72], Lib.Max(0d, (J.N((J.T(out Val t6, J.Get(self, N.flare, ref S[71])) ? t6 : (Val)(0d))) - J.N(dt_85))));
_ = M_entities.Gloomling_79_update(self, dt_85, G_86);
if (J.T(J.Get(self, N.dead, ref S[73]))) { return default(Val);
}
double k_87 = ((J.Gn(self, N.soak, ref S[75]) > 0d) ? 0.3d : 1d);
_ = J.Set(J.Get(J.Get(self, N.body, ref S[80]), N.material, ref S[81]), N.emissiveIntensity, ref S[82], (J.N(J.Add((Val)((0.6d + (0.3d * Lib.Sin((J.N(J.Get(self, N.t, ref S[78])) * 9d))))), J.Get(self, N.flare, ref S[79]))) * k_87));
_ = J.M(J.Get(J.Get(self, N.flame, ref S[83]), N.scale, ref S[84]), N.setScalar, ref S[85], (((2.6d + (J.N(J.Get(self, N.flare, ref S[86])) * 3d)) * k_87) + 0.3d));
if ((Lib.Random() < ((J.N(dt_85) * 6d) * k_87))) { _ = M_fx.spawn_19(J.M(v3_20, N.set, ref S[87], (J.Xn(J.Get(self, N.pos, ref S[88]), ref S[89]) + ((Lib.Random() - 0.5d) * 0.8d)), (J.Yn(J.Get(self, N.pos, ref S[90]), ref S[91]) + 1.2d), (J.Zn(J.Get(self, N.pos, ref S[92]), ref S[93]) + ((Lib.Random() - 0.5d) * 0.8d))), J.O(L5, 0d, (2d + (Lib.Random() * 2d)), 0d), J.O(L6, 16751162d, 0.6d, 0.25d));
}
return default(Val);
}
public static Val CIsles_46_ctor(Val self, Val G_88) { Val s_89 = default(Val);
Val Q_90 = default(Val);
Val basalt_93 = default(Val);
Val I_98 = default(Val);
double lavaY_99 = default(double);
_ = J.Set(self, N.G, ref S[94], G_88);
s_89 = J.Get(G_88, N.scene, ref S[95]);
Q_90 = J.Get(G_88, N.quests, ref S[96]);
Val st_91 = J.Get(G_88, N.state, ref S[97]);
_ = J.Set(st_91, N.cisles, ref S[99], (J.T(out Val t8, J.Get(st_91, N.cisles, ref S[98])) ? t8 : (Val)J.O0()));
Val C_92 = J.Get(st_91, N.cisles, ref S[100]);
{ Arr t9 = (kept44 ??= J.It(J.A("forge", "bells", "nests"))); for (int it9 = 0; it9 < t9.n; it9++) { Val k_101 = t9.a[it9];
{ _ = J.SetK(C_92, k_101, (J.T(out Val t10, J.GetK(C_92, k_101)) ? t10 : J.A(0d, 0d, 0d)));
} } }
basalt_93 = M_shaders.patchLit_16((Val)new Three.MeshLambertMaterial(J.O(L7, 3814464d, true)));
Val glassMat_94 = M_shaders.patchLit_16((Val)new Three.MeshLambertMaterial(J.O(L8, 10124008d, 2758216d, true)));
_ = J.Set(self, N.basalt, ref S[101], basalt_93);
_ = J.Set(self, N.lavaMat, ref S[104], (Val)new Three.MeshBasicMaterial(J.O(L9, J.Get(J.Get(G_88, N.cinder, ref S[102]), N.tex, ref S[103]), (Val)new Three.Color(1.6d, 0.8d, 0.45d))));
Val W_95(string id_102, Val wx_103, Val wz_104, double up_105) { Val I_106 = isl_21(id_102);
return (Val)new Three.Vector3(J.Add(J.Get(I_106, N.cx, ref S[105]), wx_103), (M_world.groundAt_145(J.N(J.Add(J.Get(I_106, N.cx, ref S[106]), wx_103)), J.N(J.Add(J.Get(I_106, N.cz, ref S[107]), wz_104)), (J.Gn(I_106, N.cy, ref S[108]) + 30d)) + up_105), J.Add(J.Get(I_106, N.cz, ref S[109]), wz_104));
}
Val summit_96(string id_107, string isle_108, Val pos_109, Val r_110) { _ = J.SetK(J.Get(Q_90, N.blossoms, ref S[114]), id_107, J.New((Val)M_quests.Blossom_17, id_107, isle_108, J.M(J.M(pos_109, N.clone, ref S[111]), N.setY, ref S[112], (J.Yn(pos_109, ref S[113]) + 1.3d)), s_89));
_ = J.M(J.Get(Q_90, N.summits, ref S[115]), N.push, ref S[116], J.New((Val)M_quests.Summit_26, id_107, pos_109, r_110));
return default(Val);
}
Val column_97(Val x_111, Val z_112, double base_113, double top_114, Val r_115, Val p9_5, double seg_117) { Val mat_116 = J.Def(p9_5) ? p9_5 : basalt_93;
Val m_118 = (Val)new Three.Mesh((Val)new Three.CylinderGeometry((J.N(r_115) * 0.94d), r_115, (top_114 - base_113), seg_117), mat_116);
_ = J.M(J.Get(m_118, N.position, ref S[117]), N.set, ref S[118], x_111, ((top_114 + base_113) / 2d), z_112);
_ = J.Set(m_118, N.castShadow, ref S[120], J.Set(m_118, N.receiveShadow, ref S[119], true));
_ = J.M(s_89, N.add, ref S[121], m_118);
Val p_119 = J.O(L10, x_111, z_112, r_115, top_114, base_113, true);
_ = J.M(J.Get(G_88, N.platforms, ref S[122]), N.push, ref S[123], p_119);
return J.O(L11, m_118, p_119);
}
_ = J.Set(self, N.spouts, ref S[124], J.A());
_ = J.Set(self, N.forges, ref S[125], J.A());
_ = J.M(GEO_33, N.forEach, ref S[126], J.F2((_10, g_120, ri_121) => { double base_122 = default(double);
base_122 = J.Yn(W_95("cspout", J.At(J.At(J.Get(g_120, N.spouts, ref S[127]), 0d), 0d), J.At(J.At(J.Get(g_120, N.spouts, ref S[128]), 0d), 1d), 0d), ref S[129]);
_ = J.M(J.Get(g_120, N.spouts, ref S[130]), N.forEach, ref S[131], J.F2((_11, p11_0, k_133) => { Val wx_131 = J.At(p11_0, 0d);
Val wz_132 = J.At(p11_0, 1d);
Val b_134 = W_95("cspout", wx_131, wz_132, 0d);
double h_135 = (J.N(J.Add((Val)(base_122), J.GetK(SPOUT_H_24, k_133))) - J.Yn(b_134, ref S[132]));
Val grp_136 = (Val)new Three.Group();
_ = J.M(J.Get(grp_136, N.position, ref S[133]), N.copy, ref S[134], b_134);
_ = J.Set(J.Get(grp_136, N.userData, ref S[136]), N.level, ref S[137], "cspout");
_ = J.M(s_89, N.add, ref S[138], grp_136);
Val mouth_137 = (Val)new Three.Mesh((Val)new Three.TorusGeometry(1.25d, 0.3d, 6d, 12d), basalt_93);
_ = J.Set(J.Get(mouth_137, N.rotation, ref S[140]), N.x, ref S[141], (Math.PI / 2d));
_ = J.Set(J.Get(mouth_137, N.position, ref S[143]), N.y, ref S[144], 0.2d);
_ = J.M(grp_136, N.add, ref S[145], mouth_137);
Val geo_138 = (Val)new Three.CylinderGeometry((COL_R_27 * 0.85d), COL_R_27, 1d, 7d);
_ = J.M(geo_138, N.translate, ref S[146], 0d, 0.5d, 0d);
Val lava_139 = (Val)new Three.Mesh(geo_138, J.Get(self, N.lavaMat, ref S[147]));
_ = J.Set(J.Get(lava_139, N.scale, ref S[149]), N.y, ref S[150], 0.01d);
_ = J.M(grp_136, N.add, ref S[151], lava_139);
Val rock_140 = (Val)new Three.Mesh(geo_138, basalt_93);
_ = J.Set(J.Get(rock_140, N.scale, ref S[153]), N.y, ref S[154], h_135);
_ = J.Set(rock_140, N.visible, ref S[155], false);
_ = J.Set(rock_140, N.castShadow, ref S[156], true);
_ = J.M(grp_136, N.add, ref S[157], rock_140);
Val glow_141 = M_fx.glowSprite_24((Val)(16742960d), 4d, 0.7d);
_ = J.Set(J.Get(glow_141, N.position, ref S[159]), N.y, ref S[160], 1d);
_ = J.M(grp_136, N.add, ref S[161], glow_141);
Val plat_142 = J.O(L12, J.X(b_134, ref S[162]), J.Z(b_134, ref S[163]), (COL_R_27 + 0.1d), (-10000d), ((-10000d) - 1d), true, J.Y(b_134, ref S[164]));
_ = J.M(J.Get(G_88, N.platforms, ref S[165]), N.push, ref S[166], plat_142);
_ = J.M(J.Get(self, N.spouts, ref S[167]), N.push, ref S[168], J.O(L13, ri_121, k_133, b_134, h_135, ((J.N(ri_121) * 1.7d) + (J.N(k_133) * (CYCLE_30 / 3d))), lava_139, rock_140, glow_141, plat_142, 0d, 0d));
return default(Val);
}));
Val t18 = J.Get(g_120, N.mesa, ref S[169]);
Val mx_123 = J.At(t18, 0d);
Val mz_124 = J.At(t18, 1d);
Val mb_125 = W_95("cspout", mx_123, mz_124, 0d);
Val mesa_126 = column_97(J.X(mb_125, ref S[170]), J.Z(mb_125, ref S[171]), (J.Yn(mb_125, ref S[172]) - 3d), (base_122 + MESA_H_25), (Val)(MESA_R_26), basalt_93, 6d);
Val f_127 = J.O(L14, ri_121, (Val)new Three.Vector3(J.X(mb_125, ref S[173]), (base_122 + MESA_H_25), J.Z(mb_125, ref S[174])), false, 12d);
Val fg_128 = (Val)new Three.Group();
_ = J.M(J.Get(fg_128, N.position, ref S[175]), N.copy, ref S[176], J.Get(f_127, N.pos, ref S[177]));
_ = J.M(s_89, N.add, ref S[178], fg_128);
Val bowl_129 = (Val)new Three.Mesh((Val)new Three.CylinderGeometry(1.1d, 0.7d, 0.9d, 8d), M_shaders.patchLit_16((Val)new Three.MeshLambertMaterial(J.O(L7, 5917266d, true))));
_ = J.Set(J.Get(bowl_129, N.position, ref S[180]), N.y, ref S[181], 0.45d);
_ = J.Set(bowl_129, N.castShadow, ref S[182], true);
_ = J.M(fg_128, N.add, ref S[183], bowl_129);
Val coal_130 = (Val)new Three.Mesh(J.M((Val)new Three.CircleGeometry(0.95d, 10d), N.rotateX, ref S[184], ((-Math.PI) / 2d)), (Val)new Three.MeshBasicMaterial(J.O(L3, 2761256d)));
_ = J.Set(J.Get(coal_130, N.position, ref S[186]), N.y, ref S[187], 0.91d);
_ = J.M(fg_128, N.add, ref S[188], coal_130);
_ = J.Set(f_127, N.coal, ref S[189], coal_130);
_ = J.Set(f_127, N.flame, ref S[190], M_fx.glowSprite_24((Val)(16752704d), 0.01d, 0.95d));
_ = J.Set(J.Get(J.Get(f_127, N.flame, ref S[193]), N.position, ref S[194]), N.y, ref S[195], 1.8d);
_ = J.M(fg_128, N.add, ref S[196], J.Get(f_127, N.flame, ref S[197]));
_ = J.Set(f_127, N.beacon, ref S[198], M_fx.glowSprite_24((Val)(16760944d), 6d, 0.25d));
_ = J.Set(J.Get(J.Get(f_127, N.beacon, ref S[201]), N.position, ref S[202]), N.y, ref S[203], 6d);
_ = J.M(fg_128, N.add, ref S[204], J.Get(f_127, N.beacon, ref S[205]));
_ = J.M(J.Get(self, N.forges, ref S[206]), N.push, ref S[207], f_127);
if (J.Eq(ri_121, (Val)(0d))) { Val t23 = J.Get(g_120, N.chimney, ref S[208]);
Val cx_143 = J.At(t23, 0d);
Val cz_144 = J.At(t23, 1d);
Val cb_145 = W_95("cspout", cx_143, cz_144, 0d);
Val ch_146 = column_97(J.X(cb_145, ref S[209]), J.Z(cb_145, ref S[210]), (J.Yn(cb_145, ref S[211]) - 3d), (base_122 + 12.2d), (Val)(2.2d), basalt_93, 6d);
_ = summit_96("cspout-chimney", "cspout", (Val)new Three.Vector3(J.X(cb_145, ref S[212]), (base_122 + 12.2d), J.Z(cb_145, ref S[213])), (Val)(2.2d));
_ = J.M(M_world.colliders_155, N.push, ref S[214], J.O(L15, J.X(cb_145, ref S[215]), J.Z(cb_145, ref S[216]), 2.2d, (base_122 + 12.2d), true));
}
_ = J.M(M_world.colliders_155, N.push, ref S[217], J.O(L15, J.X(mb_125, ref S[218]), J.Z(mb_125, ref S[219]), MESA_R_26, (base_122 + MESA_H_25), true));
return default(Val);
}));
_ = J.Set(self, N.hearts, ref S[220], J.O(L16, J.New((Val)M_entities.Heart_92, M_world.P_148((Val)("cspout"), (-4d), 0d, 0d), s_89, 0.9d)));
I_98 = isl_21("craft");
lavaY_99 = M_world.groundAt_145(J.Gn(I_98, N.cx, ref S[221]), J.N(J.Get(I_98, N.cz, ref S[222])), (J.Gn(I_98, N.cy, ref S[223]) + 5d));
_ = J.Set(self, N.lakeY, ref S[224], lavaY_99);
_ = J.Set(self, N.lakeC, ref S[227], (Val)new Three.Vector3(J.Get(I_98, N.cx, ref S[225]), lavaY_99, J.Get(I_98, N.cz, ref S[226])));
_ = J.Set(self, N.bells, ref S[228], J.A());
_ = J.M(BELL_ISLETS_35, N.forEach, ref S[229], J.F2((_12, p12_0, i_150) => { Val wx_147 = J.At(p12_0, 0d);
Val wz_148 = J.At(p12_0, 1d);
Val r_149 = J.At(p12_0, 2d);
Val x_151 = J.Add(J.Get(I_98, N.cx, ref S[230]), wx_147);
Val z_152 = J.Add(J.Get(I_98, N.cz, ref S[231]), wz_148);
double top_153 = (lavaY_99 + 1.6d);
_ = column_97(x_151, z_152, (lavaY_99 - 4d), top_153, r_149, basalt_93, 8d);
Val g_154 = (Val)new Three.Group();
_ = J.M(J.Get(g_154, N.position, ref S[232]), N.set, ref S[233], x_151, top_153, z_152);
_ = J.M(s_89, N.add, ref S[234], g_154);
Val post_155 = (Val)new Three.Mesh((Val)new Three.CylinderGeometry(0.14d, 0.18d, 3.4d, 6d), basalt_93);
_ = J.Set(J.Get(post_155, N.position, ref S[236]), N.y, ref S[237], 1.7d);
_ = J.M(g_154, N.add, ref S[238], post_155);
Val arm_156 = (Val)new Three.Mesh((Val)new Three.BoxGeometry(1.8d, 0.16d, 0.16d), basalt_93);
_ = J.Set(J.Get(arm_156, N.position, ref S[240]), N.y, ref S[241], 3.3d);
_ = J.M(g_154, N.add, ref S[242], arm_156);
Val bell_157 = (Val)new Three.Mesh((Val)new Three.CylinderGeometry(0.35d, 0.85d, 1.3d, 10d, 1d, true), M_shaders.patchLit_16((Val)new Three.MeshLambertMaterial(J.O(L17, 12099824d, 2363456d, Three.DoubleSide, true))));
_ = J.M(J.Get(bell_157, N.position, ref S[243]), N.set, ref S[244], 0d, 2.5d, 0d);
_ = J.Set(bell_157, N.castShadow, ref S[245], true);
Val hang_158 = (Val)new Three.Group();
_ = J.M(J.Get(hang_158, N.position, ref S[246]), N.set, ref S[247], 0.8d, 3.2d, 0d);
_ = J.M(J.Get(bell_157, N.position, ref S[248]), N.set, ref S[249], 0d, (-0.75d), 0d);
_ = J.M(hang_158, N.add, ref S[250], bell_157);
_ = J.M(g_154, N.add, ref S[251], hang_158);
Val shine_159 = M_fx.glowSprite_24((Val)(13678847d), 0.01d, 0.9d);
_ = J.M(J.Get(shine_159, N.position, ref S[252]), N.set, ref S[253], 0.8d, 2.4d, 0d);
_ = J.M(g_154, N.add, ref S[254], shine_159);
_ = J.M(M_world.colliders_155, N.push, ref S[255], J.O(L18, x_151, z_152, 0.4d, (top_153 + 3.4d)));
_ = J.M(J.Get(self, N.bells, ref S[256]), N.push, ref S[257], J.O(L19, i_150, (Val)new Three.Vector3(J.Add(x_151, (Val)(0.8d)), (top_153 + 2.4d), z_152), hang_158, shine_159, false, 0d));
return default(Val);
}));
{ Val t26 = MID_ISLET_36;
Val wx_160 = J.At(t26, 0d);
Val wz_161 = J.At(t26, 1d);
Val r_162 = J.At(t26, 2d);
Val x_163 = J.Add(J.Get(I_98, N.cx, ref S[258]), wx_160);
Val z_164 = J.Add(J.Get(I_98, N.cz, ref S[259]), wz_161);
_ = column_97(x_163, z_164, (lavaY_99 - 4d), (lavaY_99 + 1.2d), r_162, basalt_93, 7d);
_ = summit_96("craft-isle", "craft", (Val)new Three.Vector3(x_163, (lavaY_99 + 1.2d), z_164), r_162);
}
_ = J.Set(self, N.rafts, ref S[260], J.A());
Val pumice_100 = M_shaders.patchLit_16((Val)new Three.MeshLambertMaterial(J.O(L7, 12102298d, true)));
{ double k_165 = 0d;
for (; (k_165 < 5d); k_165++) { { double a_166 = ((((k_165 / 5d) * Math.PI) * 2d) + 0.4d);
double rr_167 = (24d + ((k_165 % 2d) * 3d));
Val geo_168 = (Val)new Three.DodecahedronGeometry(1d, 1d);
Val pa_169 = J.Get(J.Get(geo_168, N.attributes, ref S[261]), N.position, ref S[262]);
{ double i_173 = 0d;
for (; (i_173 < J.N(J.Get(pa_169, N.count, ref S[264]))); i_173++) { { double n_174 = (0.85d + (Math.Abs(Lib.Sin((((J.N(J.M(pa_169, N.getX, ref S[265], i_173)) * 7.1d) + (J.N(J.M(pa_169, N.getZ, ref S[266], i_173)) * 3.3d)) + k_165))) * 0.3d));
_ = J.M(pa_169, N.setXYZ, ref S[267], i_173, ((J.N(J.M(pa_169, N.getX, ref S[268], i_173)) * 2.1d) * n_174), ((J.N(J.M(pa_169, N.getY, ref S[269], i_173)) * 0.55d) * n_174), ((J.N(J.M(pa_169, N.getZ, ref S[270], i_173)) * 2.1d) * n_174));
} } }
_ = J.M(geo_168, N.computeVertexNormals, ref S[271]);
Val m_170 = (Val)new Three.Mesh(geo_168, pumice_100);
_ = J.Set(m_170, N.castShadow, ref S[273], J.Set(m_170, N.receiveShadow, ref S[272], true));
_ = J.Set(J.Get(m_170, N.userData, ref S[275]), N.level, ref S[276], "craft");
_ = J.M(s_89, N.add, ref S[277], m_170);
Val p_171 = J.O(L20, 0d, 0d, 2d, (lavaY_99 + 0.55d), (lavaY_99 - 0.6d), true, 0d, 0d, true);
Val raft_172 = J.O(L21, m_170, p_171, a_166, rr_167, (Val)new Three.Vector2(), k_165);
_ = J.M(self, N.placeRaft, ref S[278], raft_172);
_ = J.M(J.Get(G_88, N.platforms, ref S[279]), N.push, ref S[280], p_171);
_ = J.M(J.Get(self, N.rafts, ref S[281]), N.push, ref S[282], raft_172);
} } }
_ = J.Set(J.Get(self, N.hearts, ref S[284]), N.craft, ref S[285], J.New((Val)M_entities.Heart_92, M_world.P_148((Val)("craft"), 0d, (-30d), 0d), s_89, 0.9d));
_ = J.Set(self, N.nests, ref S[286], J.A());
_ = J.Set(self, N.cinderlings, ref S[287], J.A());
_ = J.M(NESTS_37, N.forEach, ref S[288], J.F2((_13, p13_0, i_177) => { Val lx_175 = J.At(p13_0, 0d);
Val lz_176 = J.At(p13_0, 1d);
Val p_178 = M_world.P_148((Val)("chollow"), J.N(lx_175), J.N(lz_176), 0d);
Val g_179 = (Val)new Three.Group();
_ = J.M(J.Get(g_179, N.position, ref S[289]), N.copy, ref S[290], p_178);
_ = J.M(s_89, N.add, ref S[291], g_179);
Val heap_180 = (Val)new Three.Mesh((Val)new Three.ConeGeometry(2.2d, 2d, 9d), basalt_93);
_ = J.Set(J.Get(heap_180, N.position, ref S[293]), N.y, ref S[294], 1d);
_ = J.Set(heap_180, N.castShadow, ref S[295], true);
_ = J.M(g_179, N.add, ref S[296], heap_180);
Val coals_181 = (Val)new Three.Mesh((Val)new Three.SphereGeometry(1.1d, 10d, 6d, 0d, (Math.PI * 2d), 0d, (Math.PI / 2d)), (Val)new Three.MeshBasicMaterial(J.O(L3, (Val)new Three.Color(1.8d, 0.6d, 0.15d))));
_ = J.Set(J.Get(coals_181, N.position, ref S[298]), N.y, ref S[299], 1.7d);
_ = J.M(g_179, N.add, ref S[300], coals_181);
Val glow_182 = M_fx.glowSprite_24((Val)(16738848d), 7d, 0.75d);
_ = J.Set(J.Get(glow_182, N.position, ref S[302]), N.y, ref S[303], 2.4d);
_ = J.M(g_179, N.add, ref S[304], glow_182);
_ = J.M(M_world.colliders_155, N.push, ref S[305], J.O(L18, J.X(p_178, ref S[306]), J.Z(p_178, ref S[307]), 1.9d, (J.Yn(p_178, ref S[308]) + 1.8d)));
_ = J.M(J.Get(self, N.nests, ref S[309]), N.push, ref S[310], J.O(L22, i_177, p_178, J.M(J.M(p_178, N.clone, ref S[311]), N.setY, ref S[312], (J.Yn(p_178, ref S[313]) + 2d)), coals_181, glow_182, heap_180, false, 0d, 0d, (2d + (J.N(i_177) * 2.5d)), J.A()));
return default(Val);
}));
{ Arr t32 = (kept45 ??= J.It(J.A(J.A((-8d), 6d), J.A(9d, 2d), J.A((-4d), (-12d)), J.A(12d, (-16d))))); for (int it32 = 0; it32 < t32.n; it32++) { Val lx_183 = J.At(t32.a[it32], 0d);
Val lz_184 = J.At(t32.a[it32], 1d);
{ Val c_185 = J.New((Val)Cinderling_45, M_world.P_148((Val)("chollow"), J.N(lx_183), J.N(lz_184), 0d), s_89, "chollow");
_ = J.M(J.Get(G_88, N.gloomlings, ref S[314]), N.push, ref S[315], c_185);
_ = J.M(J.Get(self, N.cinderlings, ref S[316]), N.push, ref S[317], c_185);
} } }
{ Val sb_186 = M_world.P_148((Val)("chollow"), J.N(J.At(SPIRE_39, 0d)), J.N(J.At(SPIRE_39, 1d)), 0d);
_ = column_97(J.X(sb_186, ref S[318]), J.Z(sb_186, ref S[319]), (J.Yn(sb_186, ref S[320]) - 3d), (J.Yn(sb_186, ref S[321]) + 7.2d), (Val)(2d), basalt_93, 6d);
_ = J.M(M_world.colliders_155, N.push, ref S[322], J.O(L15, J.X(sb_186, ref S[323]), J.Z(sb_186, ref S[324]), 2d, (J.Yn(sb_186, ref S[325]) + 7.2d), true));
_ = summit_96("chollow-spire", "chollow", (Val)new Three.Vector3(J.X(sb_186, ref S[326]), (J.Yn(sb_186, ref S[327]) + 7.2d), J.Z(sb_186, ref S[328])), (Val)(2d));
}
_ = J.Set(J.Get(self, N.hearts, ref S[330]), N.chollow, ref S[331], J.New((Val)M_entities.Heart_92, M_world.P_148((Val)("chollow"), 0d, 0d, 0d), s_89, 0.9d));
_ = J.Set(Q_90, N.all, ref S[333], Lib.Object_values(J.Get(Q_90, N.blossoms, ref S[332])));
{ Arr t34 = (kept46 ??= J.It(J.A(J.A("cspout", 30d, (-6d), 1.2d), J.A("cspout", 22d, 10d, 1.2d), J.A("cspout", (-20d), (-4d), 1.2d), J.A("cspout", (-24d), 18d, 1.2d), J.A("craft", (-34d), 6d, 1.2d), J.A("craft", (-14d), 24d, 1.2d), J.A("craft", 10d, (-30d), 1.2d), J.A("craft", 30d, 12d, 1.2d), J.A("chollow", 4d, 30d, 1.2d), J.A("chollow", (-16d), 0d, 1.2d), J.A("chollow", 18d, 8d, 1.2d), J.A("chollow", 0d, (-14d), 1.2d)))); for (int it34 = 0; it34 < t34.n; it34++) { Val id_187 = J.At(t34.a[it34], 0d);
Val lx_188 = J.At(t34.a[it34], 1d);
Val lz_189 = J.At(t34.a[it34], 2d);
Val up_190 = J.At(t34.a[it34], 3d);
{ _ = J.M(J.Get(G_88, N.motes, ref S[334]), N.add, ref S[335], M_world.P_148(id_187, J.N(lx_188), J.N(lz_189), J.N(up_190)));
} } }
{ Arr t35 = J.It(J.Get(self, N.forges, ref S[336])); for (int it35 = 0; it35 < t35.n; it35++) { Val f_191 = t35.a[it35];
{ _ = J.M(J.Get(G_88, N.motes, ref S[337]), N.add, ref S[338], J.M(J.M(J.Get(f_191, N.pos, ref S[339]), N.clone, ref S[340]), N.setY, ref S[341], (J.Yn(J.Get(f_191, N.pos, ref S[342]), ref S[343]) + 1.4d)));
_ = J.M(J.Get(G_88, N.motes, ref S[344]), N.add, ref S[345], J.M(J.M(J.Get(f_191, N.pos, ref S[346]), N.clone, ref S[347]), N.add, ref S[348], (Val)new Three.Vector3(1.6d, 1.2d, 0d)));
} } }
{ Arr t36 = J.It(J.Get(self, N.bells, ref S[349])); for (int it36 = 0; it36 < t36.n; it36++) { Val b_192 = t36.a[it36];
{ _ = J.M(J.Get(G_88, N.motes, ref S[350]), N.add, ref S[351], J.M(J.M(J.Get(b_192, N.pos, ref S[352]), N.clone, ref S[353]), N.setY, ref S[354], (J.Yn(J.Get(b_192, N.pos, ref S[355]), ref S[356]) - 1.4d)));
} } }
return default(Val);
}
public static Val CIsles_46_lights(Val self) { return J.Get(self, N.forges, ref S[357]);
}
public static Val CIsles_46_restore(Val self) { Val C_193 = default(Val);
C_193 = J.Get(J.Get(J.Get(self, N.G, ref S[358]), N.state, ref S[359]), N.cisles, ref S[360]);
_ = J.M(J.Get(self, N.forges, ref S[361]), N.forEach, ref S[362], J.F2((_16, f_194, i_195) => { if (J.T(J.GetK(J.Get(C_193, N.forge, ref S[363]), i_195))) { _ = J.M(self, N.kindle, ref S[364], f_194, true);
}
return default(Val);
}));
_ = J.M(J.Get(self, N.bells, ref S[365]), N.forEach, ref S[366], J.F2((_17, b_196, i_197) => { if (J.T(J.GetK(J.Get(C_193, N.bells, ref S[367]), i_197))) { _ = J.M(self, N.ring, ref S[368], b_196, true);
}
return default(Val);
}));
_ = J.M(J.Get(self, N.nests, ref S[369]), N.forEach, ref S[370], J.F2((_18, n_198, i_199) => { if (J.T(J.GetK(J.Get(C_193, N.nests, ref S[371]), i_199))) { _ = J.M(self, N.quench, ref S[372], n_198, true);
}
return default(Val);
}));
_ = J.M(self, N.progress, ref S[373]);
return default(Val);
}
public static Val CIsles_46_progress(Val self) { Val C_200 = J.Get(J.Get(J.Get(self, N.G, ref S[374]), N.state, ref S[375]), N.cisles, ref S[376]);
double n_201(Val a_202) => J.Len(J.M(a_202, N.filter, ref S[377], Lib.g_Boolean));
_ = J.M(J.Get(J.Get(self, N.hearts, ref S[378]), N.cspout, ref S[379]), N.setProgress, ref S[380], n_201(J.Get(C_200, N.forge, ref S[381])));
_ = J.M(J.Get(J.Get(self, N.hearts, ref S[382]), N.craft, ref S[383]), N.setProgress, ref S[384], n_201(J.Get(C_200, N.bells, ref S[385])));
_ = J.M(J.Get(J.Get(self, N.hearts, ref S[386]), N.chollow, ref S[387]), N.setProgress, ref S[388], n_201(J.Get(C_200, N.nests, ref S[389])));
return default(Val);
}
public static Val CIsles_46_announce(Val self, Val key_203, Val i_204, Val small_205, Val goal_206, Val all_207) { Val G_208 = J.Get(self, N.G, ref S[390]);
Val C_209 = J.Get(J.Get(G_208, N.state, ref S[391]), N.cisles, ref S[392]);
_ = J.SetK(J.GetK(C_209, key_203), i_204, 1d);
double n_210 = J.Len(J.M(J.GetK(C_209, key_203), N.filter, ref S[393], Lib.g_Boolean));
_ = J.M(self, N.progress, ref S[394]);
if ((n_210 < 3d)) { _ = J.M(J.Get(G_208, N.ui, ref S[395]), N.banner, ref S[396], small_205, string.Concat(J.S(n_210), " of 3"), "");
_ = J.M(J.Get(G_208, N.ui, ref S[397]), N.objective, ref S[398], string.Concat(J.S(goal_206), " &nbsp; ", J.S(n_210), " / 3"), 9d);
} else { _ = J.M(J.Get(G_208, N.ui, ref S[399]), N.banner, ref S[400], "all three", "The heart stirs", all_207);
_ = J.M(J.Get(G_208, N.ui, ref S[401]), N.objective, ref S[402], all_207, 14d);
}
_ = J.M(G_208, N.save, ref S[403]);
return default(Val);
}
public static Val CIsles_46_kindle(Val self, Val f_211, Val quiet_212) { _ = J.Set(f_211, N.lit, ref S[404], true);
_ = J.M(J.Get(J.Get(J.Get(f_211, N.coal, ref S[405]), N.material, ref S[406]), N.color, ref S[407]), N.setRGB, ref S[408], 2d, 0.9d, 0.3d);
_ = J.M(J.Get(J.Get(f_211, N.flame, ref S[409]), N.scale, ref S[410]), N.set, ref S[411], 3.2d, 4.2d, 1d);
_ = J.Set(J.Get(f_211, N.beacon, ref S[413]), N.visible, ref S[414], false);
if (J.T(quiet_212)) { return default(Val);
}
_ = M_audio.sfx_20((Val)("brazier"), default(Val));
_ = M_input.rumble_8(0.6d, 0.6d, 300d);
_ = M_fx.burst_22(J.M(J.M(J.Get(f_211, N.pos, ref S[415]), N.clone, ref S[416]), N.setY, ref S[417], (J.Yn(J.Get(f_211, N.pos, ref S[418]), ref S[419]) + 1.2d)), J.O(L4, 50d, 16756816d, 7d, 1d, 0.6d, 3d));
_ = J.M(self, N.announce, ref S[420], "forge", J.Get(f_211, N.i, ref S[421]), "a forge burns", "Light the three forges of Spoutfield", "Go to the heartstone in the middle of Spoutfield");
return default(Val);
}
public static Val CIsles_46_freeze(Val self, Val sp_213) { _ = J.Set(sp_213, N.frozen, ref S[422], FROZEN_29);
_ = J.Set(J.Get(sp_213, N.rock, ref S[424]), N.visible, ref S[425], true);
_ = J.Set(J.Get(J.Get(sp_213, N.rock, ref S[429]), N.scale, ref S[430]), N.y, ref S[431], J.Get(sp_213, N.h, ref S[428]));
_ = J.Set(J.Get(J.Get(sp_213, N.lava, ref S[434]), N.scale, ref S[435]), N.y, ref S[436], 0.01d);
_ = J.Set(J.Get(sp_213, N.plat, ref S[441]), N.top, ref S[442], J.Add(J.Y(J.Get(sp_213, N.pos, ref S[438]), ref S[439]), J.Get(sp_213, N.h, ref S[440])));
_ = J.Set(J.Get(sp_213, N.plat, ref S[446]), N.bottom, ref S[447], (J.Yn(J.Get(sp_213, N.pos, ref S[444]), ref S[445]) - 2d));
_ = M_audio.sfx_20((Val)("terra"), default(Val));
_ = M_fx.burst_22(J.M(J.M(J.Get(sp_213, N.pos, ref S[448]), N.clone, ref S[449]), N.setY, ref S[450], J.Add(J.Y(J.Get(sp_213, N.pos, ref S[451]), ref S[452]), J.Get(sp_213, N.h, ref S[453]))), J.O(L4, 30d, 14211296d, 5d, 1d, 0.7d, 3d));
_ = J.M(J.Get(self, N.G, ref S[454]), N.hintOnce, ref S[455], "spout", "Water froze the fountain mid-leap. The stone holds for a while; fire melts it. Freeze the whole run and climb it.", 10d);
return default(Val);
}
public static Val CIsles_46_melt(Val self, Val sp_214) { _ = J.Set(sp_214, N.frozen, ref S[456], 0d);
_ = J.Set(J.Get(sp_214, N.rock, ref S[458]), N.visible, ref S[459], false);
_ = J.Set(J.Get(sp_214, N.plat, ref S[461]), N.top, ref S[462], (-10000d));
_ = J.Set(J.Get(sp_214, N.plat, ref S[464]), N.bottom, ref S[465], ((-10000d) - 1d));
_ = M_fx.burst_22(J.M(J.M(J.Get(sp_214, N.pos, ref S[466]), N.clone, ref S[467]), N.setY, ref S[468], (J.Yn(J.Get(sp_214, N.pos, ref S[469]), ref S[470]) + (J.N(J.Get(sp_214, N.h, ref S[471])) * 0.6d))), J.O(L23, 24d, 16742960d, 5d, 0.8d, 0.5d));
return default(Val);
}
public static Val CIsles_46_leap(Val self, Val sp_215, Val t_216) { double ph_217 = (((J.N(J.Add(t_216, J.Get(sp_215, N.phase, ref S[472]))) % CYCLE_30) + CYCLE_30) % CYCLE_30);
if ((ph_217 > LEAP_31)) { return (Val)(0d);
}
return (Val)(Lib.Min(Lib.Min(1d, (ph_217 / 0.4d)), ((LEAP_31 - ph_217) / 0.35d)));
}
public static Val CIsles_46_placeRaft(Val self, Val r_218) { double x_219 = (J.Xn(J.Get(self, N.lakeC, ref S[473]), ref S[474]) + (Lib.Cos(J.N(J.Get(r_218, N.a, ref S[475]))) * J.Gn(r_218, N.rr, ref S[476])));
double z_220 = (J.Zn(J.Get(self, N.lakeC, ref S[477]), ref S[478]) + (Lib.Sin(J.N(J.Get(r_218, N.a, ref S[479]))) * J.Gn(r_218, N.rr, ref S[480])));
Val y_221 = J.Add(J.Add(J.Get(self, N.lakeY, ref S[481]), (Val)(0.05d)), (Val)((Lib.Sin(J.N(J.Add((Val)((J.N(J.Get(J.Get(self, N.G, ref S[482]), N.time, ref S[483])) * 1.3d)), J.Get(r_218, N.bob, ref S[484])))) * 0.06d)));
_ = J.M(J.Get(J.Get(r_218, N.m, ref S[485]), N.position, ref S[486]), N.set, ref S[487], x_219, y_221, z_220);
_ = J.Set(J.Get(r_218, N.p, ref S[489]), N.x, ref S[490], x_219);
_ = J.Set(J.Get(r_218, N.p, ref S[492]), N.z, ref S[493], z_220);
return default(Val);
}
public static Val CIsles_46_ring(Val self, Val b_222, Val quiet_223) { _ = J.Set(b_222, N.rung, ref S[494], true);
_ = J.M(J.Get(J.Get(b_222, N.shine, ref S[495]), N.scale, ref S[496]), N.setScalar, ref S[497], 4d);
_ = J.Set(b_222, N.swing, ref S[498], 1d);
if (J.T(quiet_223)) { return default(Val);
}
_ = M_audio.sfx_20((Val)("chime"), default(Val));
_ = Lib.setTimeout(J.F0((_28) => M_audio.sfx_20((Val)("chime"), default(Val))), 180d);
_ = M_input.rumble_8(0.4d, 0.6d, 200d);
_ = M_fx.burst_22(J.Get(b_222, N.pos, ref S[499]), J.O(L23, 40d, 14205183d, 6d, 1d, 0.5d));
_ = J.M(self, N.announce, ref S[500], "bells", J.Get(b_222, N.i, ref S[501]), "a glass bell rings", "Ring the three glass bells of Pumice Drift", "Go to the heartstone on the north shore");
return default(Val);
}
public static Val CIsles_46_quench(Val self, Val n_224, Val quiet_225) { _ = J.Set(n_224, N.@out, ref S[502], true);
_ = J.M(J.Get(J.Get(J.Get(n_224, N.coals, ref S[503]), N.material, ref S[504]), N.color, ref S[505]), N.setRGB, ref S[506], 0.18d, 0.16d, 0.2d);
_ = J.Set(J.Get(n_224, N.glow, ref S[508]), N.visible, ref S[509], false);
{ Arr t50 = J.It(J.Get(n_224, N.kids, ref S[510])); for (int it50 = 0; it50 < t50.n; it50++) { Val k_226 = t50.a[it50];
{ if (!J.T(J.Get(k_226, N.dead, ref S[511]))) { _ = J.M(k_226, N.die, ref S[512], J.Get(self, N.G, ref S[513]), true);
}
} } }
if (J.T(quiet_225)) { return default(Val);
}
_ = M_audio.sfx_20((Val)("splash"), default(Val));
_ = M_audio.sfx_20((Val)("burn"), default(Val));
_ = M_input.rumble_8(0.6d, 0.5d, 300d);
_ = M_fx.burst_22(J.Get(n_224, N.top, ref S[514]), J.O(L4, 60d, 14211296d, 6d, 1.4d, 0.9d, 4d));
_ = J.M(self, N.announce, ref S[515], "nests", J.Get(n_224, N.i, ref S[516]), "an ember nest goes out", "Douse the three ember nests of Cinder Hollow", "Go to the heartstone in the middle of the Hollow");
return default(Val);
}
public static Val CIsles_46_waterAt(Val self, Val pos_227, Val r_228) { bool hit_229 = false;
Val t_230 = J.Get(J.Get(self, N.G, ref S[517]), N.time, ref S[518]);
{ Arr t51 = J.It(J.Get(self, N.spouts, ref S[519])); for (int it51 = 0; it51 < t51.n; it51++) { Val sp_231 = t51.a[it51];
{ if (((((!J.T(J.Get(sp_231, N.frozen, ref S[520])) && (J.N(J.M(self, N.leap, ref S[522], sp_231, t_230)) > 0.3d)) && (Lib.Hypot((J.Xn(J.Get(sp_231, N.pos, ref S[529]), ref S[530]) - J.Xn(pos_227, ref S[531])), (J.Zn(J.Get(sp_231, N.pos, ref S[532]), ref S[533]) - J.Zn(pos_227, ref S[534]))) < J.N(J.Add(J.Add(r_228, (Val)(COL_R_27)), (Val)(0.6d))))) && (J.Yn(pos_227, ref S[538]) > (J.Yn(J.Get(sp_231, N.pos, ref S[539]), ref S[540]) - 1.5d))) && (J.Yn(pos_227, ref S[545]) < J.N(J.Add(J.Add(J.Y(J.Get(sp_231, N.pos, ref S[546]), ref S[547]), J.Get(sp_231, N.h, ref S[548])), (Val)(2.5d)))))) { _ = J.M(self, N.freeze, ref S[549], sp_231);
_ = (hit_229 = true);
}
} } }
{ Arr t52 = J.It(J.Get(self, N.nests, ref S[550])); for (int it52 = 0; it52 < t52.n; it52++) { Val n_232 = t52.a[it52];
{ if ((((!J.T(J.Get(n_232, N.@out, ref S[551])) && (J.Gn(n_232, N.hitCd, ref S[553]) <= 0d)) && (Lib.Hypot((J.Xn(J.Get(n_232, N.pos, ref S[560]), ref S[561]) - J.Xn(pos_227, ref S[562])), (J.Zn(J.Get(n_232, N.pos, ref S[563]), ref S[564]) - J.Zn(pos_227, ref S[565]))) < J.N(J.Add(r_228, (Val)(2.2d))))) && (Math.Abs((J.Yn(J.Get(n_232, N.top, ref S[569]), ref S[570]) - J.Yn(pos_227, ref S[571]))) < 4d))) { _ = (J.N(J.Set(n_232, N.douse, ref S[573], J.N(J.Get(n_232, N.douse, ref S[572])) + 1d)) - 1d);
_ = J.Set(n_232, N.hitCd, ref S[574], 0.3d);
_ = (hit_229 = true);
_ = M_fx.burst_22(J.Get(n_232, N.top, ref S[575]), J.O(L4, 24d, 14211296d, 4d, 1d, 0.7d, 3d));
_ = M_audio.sfx_20((Val)("burn"), 0.6d);
if ((J.N(J.Get(n_232, N.douse, ref S[577])) >= 3d)) { _ = J.M(self, N.quench, ref S[578], n_232, false);
} else { _ = J.M(J.Get(self, N.G, ref S[579]), N.hintOnce, ref S[580], "nest", "The nest hisses. Keep the water coming.", 6d);
}
}
} } }
return (Val)(hit_229);
}
public static Val CIsles_46_fireAt(Val self, Val pos_233, Val r_234) { bool hit_235 = false;
{ Arr t53 = J.It(J.Get(self, N.forges, ref S[581])); for (int it53 = 0; it53 < t53.n; it53++) { Val f_236 = t53.a[it53];
{ if ((((!J.T(J.Get(f_236, N.lit, ref S[582])) && (Lib.Hypot((J.Xn(J.Get(f_236, N.pos, ref S[589]), ref S[590]) - J.Xn(pos_233, ref S[591])), (J.Zn(J.Get(f_236, N.pos, ref S[592]), ref S[593]) - J.Zn(pos_233, ref S[594]))) < J.N(J.Add(r_234, (Val)(1.4d))))) && (J.Yn(pos_233, ref S[598]) > (J.Yn(J.Get(f_236, N.pos, ref S[599]), ref S[600]) - 0.6d))) && (J.Yn(pos_233, ref S[604]) < J.N(J.Add(J.Add(J.Y(J.Get(f_236, N.pos, ref S[605]), ref S[606]), r_234), (Val)(2d)))))) { _ = J.M(self, N.kindle, ref S[607], f_236, false);
_ = (hit_235 = true);
}
} } }
{ Arr t54 = J.It(J.Get(self, N.spouts, ref S[608])); for (int it54 = 0; it54 < t54.n; it54++) { Val sp_237 = t54.a[it54];
{ if ((((J.T(J.Get(sp_237, N.frozen, ref S[609])) && (Lib.Hypot((J.Xn(J.Get(sp_237, N.pos, ref S[616]), ref S[617]) - J.Xn(pos_233, ref S[618])), (J.Zn(J.Get(sp_237, N.pos, ref S[619]), ref S[620]) - J.Zn(pos_233, ref S[621]))) < J.N(J.Add(J.Add(r_234, (Val)(COL_R_27)), (Val)(0.4d))))) && (J.Yn(pos_233, ref S[625]) > (J.Yn(J.Get(sp_237, N.pos, ref S[626]), ref S[627]) - 1d))) && (J.Yn(pos_233, ref S[632]) < J.N(J.Add(J.Add(J.Y(J.Get(sp_237, N.pos, ref S[633]), ref S[634]), J.Get(sp_237, N.h, ref S[635])), (Val)(1d)))))) { _ = J.M(self, N.melt, ref S[636], sp_237);
_ = (hit_235 = true);
}
} } }
return (Val)(hit_235);
}
public static Val CIsles_46_gust(Val self, Val pl_238, Val f_239) { { Arr t55 = J.It(J.Get(self, N.bells, ref S[637])); for (int it55 = 0; it55 < t55.n; it55++) { Val b_240 = t55.a[it55];
{ double dx_241 = (J.Xn(J.Get(b_240, N.pos, ref S[638]), ref S[639]) - J.Xn(J.Get(pl_238, N.pos, ref S[640]), ref S[641]));
double dz_242 = (J.Zn(J.Get(b_240, N.pos, ref S[642]), ref S[643]) - J.Zn(J.Get(pl_238, N.pos, ref S[644]), ref S[645]));
double d_243 = Lib.Hypot(dx_241, dz_242);
if ((((!J.T(J.Get(b_240, N.rung, ref S[646])) && (d_243 < 12d)) && (Math.Abs((J.Yn(J.Get(b_240, N.pos, ref S[651]), ref S[652]) - J.Yn(J.Get(pl_238, N.pos, ref S[653]), ref S[654]))) < 7d)) && ((d_243 < 2.5d) || ((((dx_241 * J.Xn(f_239, ref S[657])) + (dz_242 * J.Zn(f_239, ref S[658]))) / d_243) > 0.6d)))) { _ = J.M(self, N.ring, ref S[659], b_240, false);
} else if ((d_243 < 12d)) { _ = J.Set(b_240, N.swing, ref S[661], Lib.Max(J.N(J.Get(b_240, N.swing, ref S[660])), 0.4d));
}

} } }
{ Arr t56 = J.It(J.Get(self, N.rafts, ref S[662])); for (int it56 = 0; it56 < t56.n; it56++) { Val r_244 = t56.a[it56];
{ if (J.Eq(J.Get(pl_238, N.standingOn, ref S[663]), J.Get(r_244, N.p, ref S[664]))) { _ = J.Set(J.Tmp(out Val t57, J.Get(r_244, N.push, ref S[665])), N.x, ref S[668], (J.Xn(t57, ref S[666]) + (J.Xn(f_239, ref S[667]) * 7.5d)));
_ = J.Set(J.Tmp(out Val t58, J.Get(r_244, N.push, ref S[669])), N.y, ref S[672], (J.Yn(t58, ref S[670]) + (J.Zn(f_239, ref S[671]) * 7.5d)));
_ = M_fx.burst_22(J.Get(pl_238, N.pos, ref S[673]), J.O(L24, 10d, 13629183d, 4d, 0.4d, 0.35d, true));
_ = J.M(J.Get(self, N.G, ref S[674]), N.hintOnce, ref S[675], "sail", "A gust from the raft fills it like a sail.", 7d);
continue;
}
double dx_245 = (J.Xn(J.Get(r_244, N.p, ref S[676]), ref S[677]) - J.Xn(J.Get(pl_238, N.pos, ref S[678]), ref S[679]));
double dz_246 = (J.Zn(J.Get(r_244, N.p, ref S[680]), ref S[681]) - J.Zn(J.Get(pl_238, N.pos, ref S[682]), ref S[683]));
double d_247 = Lib.Hypot(dx_245, dz_246);
if (((d_247 < 12d) && ((((dx_245 * J.Xn(f_239, ref S[686])) + (dz_246 * J.Zn(f_239, ref S[687]))) / (J.T(out double t60, d_247) ? t60 : 1d)) > 0.6d))) { _ = J.Set(J.Tmp(out Val t61, J.Get(r_244, N.push, ref S[688])), N.x, ref S[691], (J.Xn(t61, ref S[689]) + (J.Xn(f_239, ref S[690]) * 6d)));
_ = J.Set(J.Tmp(out Val t62, J.Get(r_244, N.push, ref S[692])), N.y, ref S[695], (J.Yn(t62, ref S[693]) + (J.Zn(f_239, ref S[694]) * 6d)));
}
} } }
return default(Val);
}
public static Val CIsles_46_targets(Val self, Val consider_248, Val wantFire_249, Val wantWater_250) { Val t_251 = J.Get(J.Get(self, N.G, ref S[696]), N.time, ref S[697]);
if (J.T(wantWater_250)) { { Arr t63 = J.It(J.Get(self, N.spouts, ref S[698])); for (int it63 = 0; it63 < t63.n; it63++) { Val sp_252 = t63.a[it63];
{ if ((!J.T(J.Get(sp_252, N.frozen, ref S[699])) && (J.N(J.M(self, N.leap, ref S[701], sp_252, t_251)) > 0d))) { _ = J.C(consider_248, J.M(J.M(J.Get(sp_252, N.pos, ref S[702]), N.clone, ref S[703]), N.setY, ref S[704], J.Add(J.Add(J.Y(J.Get(sp_252, N.pos, ref S[705]), ref S[706]), J.Get(sp_252, N.h, ref S[707])), (Val)(0.8d))), 0.3d);
}
} } }
{ Arr t64 = J.It(J.Get(self, N.nests, ref S[708])); for (int it64 = 0; it64 < t64.n; it64++) { Val n_253 = t64.a[it64];
{ if (!J.T(J.Get(n_253, N.@out, ref S[709]))) { _ = J.C(consider_248, J.Get(n_253, N.top, ref S[710]), 0.35d);
}
} } }
}
if (J.T(wantFire_249)) { { Arr t65 = J.It(J.Get(self, N.forges, ref S[711])); for (int it65 = 0; it65 < t65.n; it65++) { Val f_254 = t65.a[it65];
{ if ((!J.T(J.Get(f_254, N.lit, ref S[712])) && (J.Yn(J.Get(J.Get(J.Get(self, N.G, ref S[719]), N.player, ref S[720]), N.pos, ref S[721]), ref S[722]) > (J.Yn(J.Get(f_254, N.pos, ref S[723]), ref S[724]) - 2d)))) { _ = J.C(consider_248, J.M(J.M(J.Get(f_254, N.pos, ref S[725]), N.clone, ref S[726]), N.setY, ref S[727], (J.Yn(J.Get(f_254, N.pos, ref S[728]), ref S[729]) + 1.1d)), 0.3d);
}
} } }
}
if ((!J.T(wantFire_249) && !J.T(wantWater_250))) { { Arr t66 = J.It(J.Get(self, N.bells, ref S[730])); for (int it66 = 0; it66 < t66.n; it66++) { Val b_255 = t66.a[it66];
{ if (!J.T(J.Get(b_255, N.rung, ref S[731]))) { _ = J.C(consider_248, J.Get(b_255, N.pos, ref S[732]), 0.15d);
}
} } }
}
return default(Val);
}
public static Val CIsles_46_solidHit(Val self, Val p_256) { Val t_257 = default(Val);
t_257 = J.Get(J.Get(self, N.G, ref S[733]), N.time, ref S[734]);
return (J.T(out Val t67, J.M(J.Get(self, N.spouts, ref S[735]), N.some, ref S[736], J.F1((_35, sp_258) => (J.T(out Val t68, (J.T(out Val t69, (J.T(out Val t70, J.Get(sp_258, N.frozen, ref S[737])) ? t70 : (Val)((J.N(J.M(self, N.leap, ref S[739], sp_258, t_257)) > 0.2d)))) ? (Val)((Lib.Hypot((J.Xn(J.Get(sp_258, N.pos, ref S[746]), ref S[747]) - J.Xn(p_256, ref S[748])), (J.Zn(J.Get(sp_258, N.pos, ref S[749]), ref S[750]) - J.Zn(p_256, ref S[751]))) < (COL_R_27 + 0.4d))) : t69)) ? (Val)((J.Yn(p_256, ref S[759]) < J.N(J.Add(J.Y(J.Get(sp_258, N.pos, ref S[760]), ref S[761]), (J.T(J.Get(sp_258, N.frozen, ref S[762])) ? J.Add(J.Get(sp_258, N.h, ref S[763]), (Val)(0.2d)) : (Val)(((J.N(J.M(self, N.leap, ref S[764], sp_258, t_257)) * J.N(J.Get(sp_258, N.h, ref S[765]))) + 1.3d))))))) : t68)))) ? t67 : J.M(J.Get(self, N.nests, ref S[766]), N.some, ref S[767], J.F1((_36, n_259) => (Val)((J.N(J.M(J.Get(n_259, N.top, ref S[770]), N.distanceTo, ref S[771], p_256)) < 1.8d)))));
}
public static Val CIsles_46_interact(Val self, Val pl_260) { { Arr t71 = J.It(J.Get(self, N.forges, ref S[772])); for (int it71 = 0; it71 < t71.n; it71++) { Val f_261 = t71.a[it71];
{ if (((!J.T(J.Get(f_261, N.lit, ref S[773])) && (Lib.Hypot((J.Xn(J.Get(f_261, N.pos, ref S[780]), ref S[781]) - J.Xn(pl_260, ref S[782])), (J.Zn(J.Get(f_261, N.pos, ref S[783]), ref S[784]) - J.Zn(pl_260, ref S[785]))) < 3d)) && (Math.Abs((J.Yn(J.Get(f_261, N.pos, ref S[789]), ref S[790]) - J.Yn(pl_260, ref S[791]))) < 1.6d))) { return J.O(L25, "<span class=\"btn x\">X</span> Stoke the forge", J.F0((_38) => J.M(self, N.kindle, ref S[792], f_261, false)));
}
} } }
return Val.Null;
}
public static Val CIsles_46_update(Val self, Val dt_262) { Val G_263 = J.Get(self, N.G, ref S[793]);
Val pl_264 = J.Get(G_263, N.player, ref S[794]);
Val t_265 = J.Get(G_263, N.time, ref S[795]);
{ Arr t72 = J.Walk(J.Get(self, N.hearts, ref S[796])); for (int it72 = 0; it72 < t72.n; it72++) { string id_267 = J.S(t72.a[it72]);
{ _ = J.M(J.GetK(J.Get(self, N.hearts, ref S[797]), id_267), N.update, ref S[798], dt_262, G_263);
} } }
{ Arr t73 = J.It(J.Get(self, N.bells, ref S[799])); for (int it73 = 0; it73 < t73.n; it73++) { Val b_268 = t73.a[it73];
{ _ = J.Set(b_268, N.swing, ref S[801], Lib.Max(0d, (J.N(J.Get(b_268, N.swing, ref S[800])) - (J.N(dt_262) * 0.4d))));
_ = J.Set(J.Get(J.Get(b_268, N.hang, ref S[805]), N.rotation, ref S[806]), N.z, ref S[807], ((Lib.Sin((J.N(t_265) * 7d)) * 0.35d) * J.N(J.Get(b_268, N.swing, ref S[804]))));
if (J.T(J.Get(b_268, N.rung, ref S[808]))) { _ = J.M(J.Get(J.Get(b_268, N.shine, ref S[809]), N.scale, ref S[810]), N.setScalar, ref S[811], (3d + (Lib.Sin(J.N(J.Add((Val)((J.N(t_265) * 3d)), J.Get(b_268, N.i, ref S[812])))) * 0.4d)));
}
} } }
{ Arr t75 = J.It(J.Get(self, N.forges, ref S[813])); for (int it75 = 0; it75 < t75.n; it75++) { Val f_269 = t75.a[it75];
{ if (J.T(J.Get(f_269, N.lit, ref S[814]))) { _ = J.M(J.Get(J.Get(f_269, N.flame, ref S[815]), N.scale, ref S[816]), N.set, ref S[817], (3d + (Lib.Sin(J.N(J.Add((Val)((J.N(t_265) * 9d)), J.Get(f_269, N.i, ref S[818])))) * 0.3d)), (4d + (Lib.Sin((J.N(t_265) * 7d)) * 0.4d)), 1d);
}
} } }
Val lv_266 = J.Get(G_263, N.level, ref S[819]);
if (J.Eq(lv_266, (Val)("cspout"))) { { Arr t76 = J.It(J.Get(self, N.spouts, ref S[820])); for (int it76 = 0; it76 < t76.n; it76++) { Val sp_270 = t76.a[it76];
{ if (J.T(J.Get(sp_270, N.frozen, ref S[821]))) { _ = J.Set(sp_270, N.frozen, ref S[823], (J.N(J.Get(sp_270, N.frozen, ref S[822])) - J.N(dt_262)));
double shake_272 = ((J.N(J.Get(sp_270, N.frozen, ref S[825])) < 3d) ? (Lib.Sin((J.N(t_265) * 40d)) * 0.05d) : 0d);
_ = J.Set(J.Get(J.Get(sp_270, N.rock, ref S[828]), N.position, ref S[829]), N.x, ref S[830], shake_272);
if ((J.N(J.Get(sp_270, N.frozen, ref S[832])) <= 0d)) { _ = J.M(self, N.melt, ref S[833], sp_270);
}
continue;
}
Val k_271 = J.M(self, N.leap, ref S[834], sp_270, t_265);
_ = J.Set(J.Get(J.Get(sp_270, N.lava, ref S[838]), N.scale, ref S[839]), N.y, ref S[840], Lib.Max(0.01d, (J.N(k_271) * J.N(J.Get(sp_270, N.h, ref S[837])))));
_ = J.Set(J.Get(J.Get(sp_270, N.glow, ref S[844]), N.position, ref S[845]), N.y, ref S[846], (0.6d + (J.N(k_271) * J.N(J.Get(sp_270, N.h, ref S[843])))));
_ = J.M(J.Get(J.Get(sp_270, N.glow, ref S[847]), N.scale, ref S[848]), N.setScalar, ref S[849], (3d + (J.N(k_271) * 3d)));
if (((J.N(k_271) > 0d) && (Lib.Random() < (J.N(dt_262) * 20d)))) { _ = M_fx.spawn_19(J.M(v3_20, N.set, ref S[850], (J.Xn(J.Get(sp_270, N.pos, ref S[851]), ref S[852]) + (Lib.Random() - 0.5d)), (J.Yn(J.Get(sp_270, N.pos, ref S[853]), ref S[854]) + (J.N(k_271) * J.N(J.Get(sp_270, N.h, ref S[855])))), (J.Zn(J.Get(sp_270, N.pos, ref S[856]), ref S[857]) + (Lib.Random() - 0.5d))), J.O(L5, ((Lib.Random() - 0.5d) * 4d), (3d + (Lib.Random() * 4d)), ((Lib.Random() - 0.5d) * 4d)), J.O(L26, 16747066d, 0.9d, 0.35d, 14d));
}
if ((((J.N(k_271) <= 0d) && ((J.N(J.Add(t_265, J.Get(sp_270, N.phase, ref S[859]))) % CYCLE_30) > (CYCLE_30 - 1d))) && (Lib.Random() < (J.N(dt_262) * 10d)))) { _ = M_fx.spawn_19(J.M(v3_20, N.set, ref S[860], J.X(J.Get(sp_270, N.pos, ref S[861]), ref S[862]), (J.Yn(J.Get(sp_270, N.pos, ref S[863]), ref S[864]) + 0.3d), J.Z(J.Get(sp_270, N.pos, ref S[865]), ref S[866])), J.O(L5, 0d, 1.5d, 0d), J.O(L6, 16738848d, 0.5d, 0.4d));
}
if ((((((J.N(k_271) > 0.2d) && (J.Gn(pl_264, N.iframes, ref S[868]) <= 0d)) && (Lib.Hypot((J.Xn(J.Get(pl_264, N.pos, ref S[877]), ref S[878]) - J.Xn(J.Get(sp_270, N.pos, ref S[879]), ref S[880])), (J.Zn(J.Get(pl_264, N.pos, ref S[881]), ref S[882]) - J.Zn(J.Get(sp_270, N.pos, ref S[883]), ref S[884]))) < (COL_R_27 + 0.3d))) && (J.Yn(J.Get(pl_264, N.pos, ref S[889]), ref S[890]) > (J.Yn(J.Get(sp_270, N.pos, ref S[891]), ref S[892]) - 1d))) && (J.Yn(J.Get(pl_264, N.pos, ref S[898]), ref S[899]) < ((J.Yn(J.Get(sp_270, N.pos, ref S[900]), ref S[901]) + (J.N(k_271) * J.N(J.Get(sp_270, N.h, ref S[902])))) + 0.5d)))) { if (J.T(J.M(pl_264, N.hurt, ref S[903], J.Get(sp_270, N.pos, ref S[904]), G_263))) { _ = M_audio.sfx_20((Val)("burn"), default(Val));
_ = J.Set(J.Get(pl_264, N.vel, ref S[906]), N.y, ref S[907], 12d);
}
}
} } }
}
if (J.Eq(lv_266, (Val)("craft"))) { { Arr t81 = J.It(J.Get(self, N.rafts, ref S[908])); for (int it81 = 0; it81 < t81.n; it81++) { Val r_273 = t81.a[it81];
{ double ox_274 = J.Xn(J.Get(r_273, N.p, ref S[909]), ref S[910]);
double oz_275 = J.Zn(J.Get(r_273, N.p, ref S[911]), ref S[912]);
double drag_276 = Lib.Max(0d, (1d - (J.N(dt_262) * 0.55d)));
_ = J.M(J.Get(r_273, N.push, ref S[913]), N.multiplyScalar, ref S[914], drag_276);
_ = J.Set(r_273, N.a, ref S[917], J.Add(J.Get(r_273, N.a, ref S[915]), (Val)(((J.N(dt_262) * 1.1d) / J.Gn(r_273, N.rr, ref S[916])))));
Val x_277 = (Val)(((J.Xn(J.Get(self, N.lakeC, ref S[918]), ref S[919]) + (Lib.Cos(J.N(J.Get(r_273, N.a, ref S[920]))) * J.Gn(r_273, N.rr, ref S[921]))) + (J.Xn(J.Get(r_273, N.push, ref S[922]), ref S[923]) * J.N(dt_262))));
Val z_278 = (Val)(((J.Zn(J.Get(self, N.lakeC, ref S[924]), ref S[925]) + (Lib.Sin(J.N(J.Get(r_273, N.a, ref S[926]))) * J.Gn(r_273, N.rr, ref S[927]))) + (J.Yn(J.Get(r_273, N.push, ref S[928]), ref S[929]) * J.N(dt_262))));
{ Arr t82 = J.It((Val)J.A0().AddAll(BELL_ISLETS_35).Add(MID_ISLET_36)); for (int it82 = 0; it82 < t82.n; it82++) { Val wx_280 = J.At(t82.a[it82], 0d);
Val wz_281 = J.At(t82.a[it82], 1d);
Val ir_282 = J.At(t82.a[it82], 2d);
{ Val ix_283 = J.Add(J.X(J.Get(self, N.lakeC, ref S[930]), ref S[931]), wx_280);
Val iz_284 = J.Add(J.Z(J.Get(self, N.lakeC, ref S[932]), ref S[933]), wz_281);
double d_285 = Lib.Hypot((J.N(x_277) - J.N(ix_283)), (J.N(z_278) - J.N(iz_284)));
Val min_286 = J.Add(ir_282, (Val)(2.1d));
if ((d_285 < J.N(min_286))) { _ = (x_277 = J.Add(ix_283, (Val)((((J.N(x_277) - J.N(ix_283)) / d_285) * J.N(min_286)))));
_ = (z_278 = J.Add(iz_284, (Val)((((J.N(z_278) - J.N(iz_284)) / d_285) * J.N(min_286)))));
_ = J.M(J.Get(r_273, N.push, ref S[934]), N.multiplyScalar, ref S[935], 0.3d);
}
} } }
{ Arr t83 = J.It(J.Get(self, N.rafts, ref S[936])); for (int it83 = 0; it83 < t83.n; it83++) { Val o_287 = t83.a[it83];
{ if (!J.Eq(o_287, r_273)) { double d_288 = Lib.Hypot((J.N(x_277) - J.Xn(J.Get(o_287, N.p, ref S[937]), ref S[938])), (J.N(z_278) - J.Zn(J.Get(o_287, N.p, ref S[939]), ref S[940])));
if (((d_288 < 4.1d) && (d_288 > 0.01d))) { _ = (x_277 = (Val)((J.Xn(J.Get(o_287, N.p, ref S[941]), ref S[942]) + (((J.N(x_277) - J.Xn(J.Get(o_287, N.p, ref S[943]), ref S[944])) / d_288) * 4.1d))));
_ = (z_278 = (Val)((J.Zn(J.Get(o_287, N.p, ref S[945]), ref S[946]) + (((J.N(z_278) - J.Zn(J.Get(o_287, N.p, ref S[947]), ref S[948])) / d_288) * 4.1d))));
}
}
} } }
double rr_279 = Lib.Hypot((J.N(x_277) - J.Xn(J.Get(self, N.lakeC, ref S[949]), ref S[950])), (J.N(z_278) - J.Zn(J.Get(self, N.lakeC, ref S[951]), ref S[952])));
_ = (rr_279 = Lib.Min((LAKE_R_34 - 2.3d), Lib.Max(4.6d, rr_279)));
_ = J.Set(r_273, N.rr, ref S[953], rr_279);
_ = J.Set(r_273, N.a, ref S[958], Lib.Atan2((J.N(z_278) - J.Zn(J.Get(self, N.lakeC, ref S[954]), ref S[955])), (J.N(x_277) - J.Xn(J.Get(self, N.lakeC, ref S[956]), ref S[957]))));
_ = J.M(self, N.placeRaft, ref S[959], r_273);
_ = J.Set(J.Get(r_273, N.p, ref S[963]), N.vx, ref S[964], ((J.Xn(J.Get(r_273, N.p, ref S[961]), ref S[962]) - ox_274) / Lib.Max(J.N(dt_262), 0.0001d)));
_ = J.Set(J.Get(r_273, N.p, ref S[968]), N.vz, ref S[969], ((J.Zn(J.Get(r_273, N.p, ref S[966]), ref S[967]) - oz_275) / Lib.Max(J.N(dt_262), 0.0001d)));
_ = J.Set(J.Tmp(out Val t86, J.Get(J.Get(r_273, N.m, ref S[970]), N.rotation, ref S[971])), N.y, ref S[973], (J.Yn(t86, ref S[972]) + (J.N(dt_262) * 0.08d)));
} } }
}
if (J.Eq(lv_266, (Val)("chollow"))) { { Arr t87 = J.It(J.Get(self, N.nests, ref S[974])); for (int it87 = 0; it87 < t87.n; it87++) { Val n_289 = t87.a[it87];
{ _ = J.Set(n_289, N.hitCd, ref S[976], (J.Gn(n_289, N.hitCd, ref S[975]) - J.N(dt_262)));
if (J.T(J.Get(n_289, N.@out, ref S[977]))) { continue;
}
_ = J.M(J.Get(J.Get(n_289, N.coals, ref S[978]), N.scale, ref S[979]), N.setScalar, ref S[980], (1d + (Lib.Sin(J.N(J.Add((Val)((J.N(t_265) * 5d)), J.Get(n_289, N.i, ref S[981])))) * 0.06d)));
_ = J.M(J.Get(J.Get(n_289, N.glow, ref S[982]), N.scale, ref S[983]), N.setScalar, ref S[984], (6.5d + (Lib.Sin(J.N(J.Add((Val)((J.N(t_265) * 4d)), J.Get(n_289, N.i, ref S[985])))) * 0.6d)));
_ = J.Set(n_289, N.kids, ref S[989], J.M(J.Get(n_289, N.kids, ref S[986]), N.filter, ref S[987], J.F1((_40, k_290) => (Val)(!J.T(J.Get(k_290, N.dead, ref S[988]))))));
if ((((Lib.Hypot((J.Xn(J.Get(pl_264, N.pos, ref S[998]), ref S[999]) - J.Xn(J.Get(n_289, N.pos, ref S[1000]), ref S[1001])), (J.Zn(J.Get(pl_264, N.pos, ref S[1002]), ref S[1003]) - J.Zn(J.Get(n_289, N.pos, ref S[1004]), ref S[1005]))) < 34d) && (J.Len(J.Get(n_289, N.kids, ref S[1007])) < 2d)) && (J.Set(n_289, N.spawnT, ref S[1011], (J.Gn(n_289, N.spawnT, ref S[1010]) - J.N(dt_262))) <= 0d))) { _ = J.Set(n_289, N.spawnT, ref S[1012], 8d);
Val c_291 = J.New((Val)Cinderling_45, J.M(J.M(J.Get(n_289, N.pos, ref S[1013]), N.clone, ref S[1014]), N.add, ref S[1015], (Val)new Three.Vector3((Lib.Random() - 0.5d), 2.2d, (Lib.Random() - 0.5d))), J.Get(G_263, N.scene, ref S[1016]), "chollow");
_ = J.Set(c_291, N.air, ref S[1017], true);
_ = J.M(J.Get(c_291, N.vel, ref S[1018]), N.set, ref S[1019], ((Lib.Random() - 0.5d) * 6d), 8d, ((Lib.Random() - 0.5d) * 6d));
_ = J.Set(c_291, N.add, ref S[1020], true);
_ = J.M(J.Get(G_263, N.gloomlings, ref S[1021]), N.push, ref S[1022], c_291);
_ = J.M(J.Get(n_289, N.kids, ref S[1023]), N.push, ref S[1024], c_291);
_ = M_fx.burst_22(J.Get(n_289, N.top, ref S[1025]), J.O(L4, 20d, 16747066d, 5d, 0.6d, 0.5d, 3d));
_ = M_audio.sfx_20((Val)("burn"), 0.5d);
}
if ((Lib.Random() < (J.N(dt_262) * 8d))) { _ = M_fx.spawn_19(J.M(v3_20, N.set, ref S[1026], (J.Xn(J.Get(n_289, N.top, ref S[1027]), ref S[1028]) + ((Lib.Random() - 0.5d) * 1.5d)), J.Y(J.Get(n_289, N.top, ref S[1029]), ref S[1030]), (J.Zn(J.Get(n_289, N.top, ref S[1031]), ref S[1032]) + ((Lib.Random() - 0.5d) * 1.5d))), J.O(L5, 0d, (2d + (Lib.Random() * 3d)), 0d), J.O(L6, 16747066d, 1d, 0.3d));
}
} } }
}
return default(Val);
}
public static Val isl_21(string id_47) => J.M(M_world.ISLANDS_128, N.find, ref S[1033], J.F1((_42, i_48) => (Val)(J.Eq(J.Get(i_48, N.id, ref S[1034]), (Val)(id_47)))));
public static Val runGeo_32(Val r_49) { double dx_51 = default(double);
double dz_52 = default(double);
double ax_53 = default(double);
double az_54 = default(double);
double l_50 = Lib.Hypot(J.N(J.At(J.Get(r_49, N.d, ref S[1035]), 0d)), J.N(J.At(J.Get(r_49, N.d, ref S[1036]), 1d)));
dx_51 = (J.N(J.At(J.Get(r_49, N.d, ref S[1037]), 0d)) / l_50);
dz_52 = (J.N(J.At(J.Get(r_49, N.d, ref S[1038]), 1d)) / l_50);
ax_53 = (J.N(J.At(J.Get(r_49, N.a, ref S[1039]), 0d)) * M_world.SC_28);
az_54 = (J.N(J.At(J.Get(r_49, N.a, ref S[1040]), 1d)) * M_world.SC_28);
Val at_55(double t_56) => J.A((ax_53 + (dx_51 * t_56)), (az_54 + (dz_52 * t_56)));
return J.O(L27, dx_51, dz_52, J.M(J.A(0d, 1d, 2d), N.map, ref S[1041], J.F1((_45, k_57) => at_55((STEP_23 * J.N(k_57))))), at_55(((STEP_23 * 2d) + 5.5d)), at_55(((STEP_23 * 2d) + 2d)), J.A(((ax_53 + (dx_51 * ((STEP_23 * 2d) + 5.5d))) - (dz_52 * 6.6d)), ((az_54 + (dz_52 * ((STEP_23 * 2d) + 5.5d))) + (dx_51 * 6.6d))));
}
public static double segDist_40(Val x_59, Val z_60, Val a_61, Val b_62) { double dx_63 = (J.N(J.At(b_62, 0d)) - J.N(J.At(a_61, 0d)));
double dz_64 = (J.N(J.At(b_62, 1d)) - J.N(J.At(a_61, 1d)));
double t_65 = Lib.Max(0d, Lib.Min(1d, ((((J.N(x_59) - J.N(J.At(a_61, 0d))) * dx_63) + ((J.N(z_60) - J.N(J.At(a_61, 1d))) * dz_64)) / ((dx_63 * dx_63) + (dz_64 * dz_64)))));
return Lib.Hypot(((J.N(x_59) - J.N(J.At(a_61, 0d))) - (dx_63 * t_65)), ((J.N(z_60) - J.N(J.At(a_61, 1d))) - (dz_64 * t_65)));
}
public static Val lavaAt_41(Val id_66, Val wx_67, Val wz_68) { if (J.Eq(id_66, (Val)("cspout"))) { return J.M(GEO_33, N.some, ref S[1042], J.F1((_48, g_69) => (Val)(((segDist_40(wx_67, wz_68, J.At(J.Get(g_69, N.spouts, ref S[1045]), 0d), J.Get(g_69, N.end, ref S[1046])) < RUN_W_28) && (Lib.Hypot((J.N(wx_67) - J.N(J.At(J.Get(g_69, N.mesa, ref S[1049]), 0d))), (J.N(wz_68) - J.N(J.At(J.Get(g_69, N.mesa, ref S[1050]), 1d)))) > (MESA_R_26 + 0.3d))))));
}
if (J.Eq(id_66, (Val)("craft"))) { return (Val)(((Lib.Hypot(J.N(wx_67), J.N(wz_68)) < LAKE_R_34) && !J.T(J.M((Val)J.A0().AddAll(BELL_ISLETS_35).Add(MID_ISLET_36), N.some, ref S[1051], J.F1((_49, p49_0) => { Val x_70 = J.At(p49_0, 0d);
Val z_71 = J.At(p49_0, 1d);
Val r_72 = J.At(p49_0, 2d);
return (Val)((Lib.Hypot((J.N(wx_67) - J.N(x_70)), (J.N(wz_68) - J.N(z_71))) < J.N(J.Add(r_72, (Val)(0.4d))))); })))));
}
if (J.Eq(id_66, (Val)("chollow"))) { return (Val)(((Math.Abs((J.N(wz_68) - J.Zn(CREEK_38, ref S[1054]))) < J.N(J.Get(CREEK_38, N.w, ref S[1055]))) && (Math.Abs(J.N(wx_67)) < J.Xn(CREEK_38, ref S[1057]))));
}
return (Val)(false);
}
}
}
