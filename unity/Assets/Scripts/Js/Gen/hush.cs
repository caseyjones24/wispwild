// Written by unity/tools/translate from src/hush.js. Do not edit: change the browser game and run the tool again.
#pragma warning disable
using System;
using Unity.IL2CPP.CompilerServices;

namespace Wisp.Js {
[Il2CppSetOption(Option.NullChecks, false), Il2CppSetOption(Option.ArrayBoundsChecks, false)]
public static class M_hush {
static readonly Site[] S = new Site[1156];
static readonly Lit L0 = new Lit(N.vertexColors, N.side);
static readonly Lit L1 = new Lit(N.length);
static readonly Lit L2 = new Lit(N.bells, N.great);
static readonly Lit L3 = new Lit(N.bells, N.great, N.hit);
static readonly Lit L4 = new Lit(N.great, N.pos, N.ring);
static readonly Lit L5 = new Lit(N.home, N.col);
static readonly Lit L6 = new Lit(N.lv, N.c, N.need, N.lights);
static readonly Lit L7 = new Lit(N.t, N.m, N.at, N.k, N.hit);
static readonly Lit L8 = new Lit(N.color, N.transparent, N.opacity, N.depthWrite, N.polygonOffset, N.polygonOffsetFactor, N.polygonOffsetUnits);
static readonly Lit L9 = new Lit(N.x, N.y, N.z);
static readonly Lit L10 = new Lit(N.color, N.life, N.size, N.gravity);
static readonly Lit L11 = new Lit(N.n, N.color, N.speed, N.life, N.size, N.up);
static readonly Lit L12 = new Lit(N.at, N.low, N.hits, N.foe, N.hit, N.done);
static readonly Lit L13 = new Lit(N.color, N.emissive);
static readonly Lit L14 = new Lit(N.color);
static readonly Lit L15 = new Lit(N.map, N.color, N.transparent, N.opacity, N.depthWrite);
static readonly Lit L16 = new Lit(N.n, N.color, N.speed, N.life, N.size);
static readonly Lit L17 = new Lit(N.grounded, N.standingOn, N.launched, N.airT, N.coyote);
static readonly Lit L18 = new Lit(N.mesh, N.x, N.z, N.r, N.hit);
static readonly Lit L19 = new Lit(N.mesh, N.pos, N.vel, N.life);
static readonly Lit L20 = new Lit(N.x, N.z);
static readonly Lit L21 = new Lit(N.color, N.life, N.size);
public static Val v_24;
public static Val orbGeo_25;
public static Val ringGeo_26;
public static Val NEEDS_27;
public static Val TUNES_28;
public static double LIGHTS_29;
public static Val SENT_30;
public static readonly Cls Hush_31 = new Cls("Hush");
static Arr kept165;
static Arr kept166;
internal static bool begun;
// As before the first start: nothing of the last one is held on to.
public static void Again() { begun = false; v_24 = default(Val); orbGeo_25 = default(Val); ringGeo_26 = default(Val); NEEDS_27 = default(Val); TUNES_28 = default(Val); LIGHTS_29 = default(double); SENT_30 = default(Val); }
public static void Init() { if (begun) return; begun = true;
M_world.Init();
M_shaders.Init();
M_fx.Init();
M_audio.Init();
M_input.Init();
M_entities.Init();
M_peal.Init();
M_glim.Init();
M_fall.Init();
M_land.Init();
M_beasts.Init();
Main();
}
static Val Main() { Val self = default(Val);
v_24 = (Val)new Three.Vector3();
orbGeo_25 = (Val)new Three.SphereGeometry(0.5d, 12d, 9d);
ringGeo_26 = (Val)new Three.TorusGeometry(1d, 0.035d, 5d, 48d);
NEEDS_27 = J.A(2d, 3d, 2d, 1d);
TUNES_28 = J.A(5d, 7d);
LIGHTS_29 = 70d;
SENT_30 = J.A(16751168d, 6996223d, 14678271d, 13146879d, 16767370d);
Hush_31.Setup((Val)M_entities.Gloomling_69);
Hush_31.ctor = (Fn)J.F1(Hush_31_ctor).o;
Hush_31.Method(N.hunt, J.F2(Hush_31_hunt));
Hush_31.Method(N.drop, J.F0(Hush_31_drop));
Hush_31.Method(N.landed3, J.F0(Hush_31_landed3));
Hush_31.Method(N.showHand, J.F0(Hush_31_showHand));
Hush_31.Getter(N.belfry, J.F0(Hush_31_get_belfry));
Hush_31.Method(N.build, J.F1(Hush_31_build));
Hush_31.Method(N.die, J.F0(Hush_31_die));
Hush_31.Method(N.pose, J.F0(Hush_31_pose));
Hush_31.Method(N.landed, J.F0(Hush_31_landed));
Hush_31.Method(N.freeze, J.F1(Hush_31_freeze));
Hush_31.Method(N.damage, J.F3(Hush_31_damage));
Hush_31.Method(N.hurtIt, J.F0(Hush_31_hurtIt));
Hush_31.Method(N.enter, J.F0(Hush_31_enter));
Hush_31.Method(N.nightfall, J.F0(Hush_31_nightfall));
Hush_31.Method(N.daybreak, J.F0(Hush_31_daybreak));
Hush_31.Method(N.end, J.F0(Hush_31_end));
Hush_31.Method(N.rung, J.F1(Hush_31_rung));
Hush_31.Method(N.reset, J.F1(Hush_31_reset));
Hush_31.Method(N.clear, J.F0(Hush_31_clear));
Hush_31.Method(N.ringOut, J.F0(Hush_31_ringOut));
Hush_31.Method(N.orb, J.F1(Hush_31_orb));
Hush_31.Method(N.update, J.F2(Hush_31_update));
Hush_31.Method(N.adds, J.F0(Hush_31_adds));
Hush_31.Method(N.shoot, J.F4(Hush_31_shoot));
Hush_31.Method(N.shots, J.F1(Hush_31_shots));
return default(Val);
}
public static Val Hush_31_ctor(Val self, Val G_32) { Val mat_34 = default(Val);
Val pos_33 = M_world.P_147((Val)("arena"), 0d, 0d, 0d);
_ = M_entities.Gloomling_69_ctor(self, pos_33, J.Get(G_32, N.scene, ref S[0]), "hush");
_ = J.Set(self, N.G, ref S[1], G_32);
_ = J.Set(self, N.scene, ref S[3], J.Get(G_32, N.scene, ref S[2]));
_ = J.Set(self, N.@base, ref S[5], J.M(pos_33, N.clone, ref S[4]));
_ = J.Set(self, N.boss, ref S[6], true);
_ = J.Set(self, N.fearless, ref S[7], true);
_ = J.Set(self, N.maxHp, ref S[9], J.Set(self, N.hp, ref S[8], 8d));
_ = J.Set(self, N.state, ref S[10], "sleep");
_ = J.Set(self, N.phase, ref S[11], 0d);
_ = J.Set(self, N.hits, ref S[12], 0d);
_ = J.Set(self, N.mode, ref S[13], "stalk");
_ = J.Set(self, N.mt, ref S[14], 2d);
_ = J.Set(self, N.orbT, ref S[15], 2d);
_ = J.Set(self, N.ringT, ref S[16], 5d);
_ = J.Set(self, N.addT, ref S[17], 6d);
_ = J.Set(self, N.orbs, ref S[18], J.A());
_ = J.Set(self, N.rings, ref S[19], J.A());
_ = J.Set(self, N.size, ref S[20], 1d);
_ = J.Set(self, N.sq, ref S[21], 1d);
_ = J.Set(self, N.safeT, ref S[22], 0d);
_ = J.Set(J.Tmp(out Val t1, J.Get(self, N.pos, ref S[23])), N.y, ref S[25], (J.Yn(t1, ref S[24]) + 7d));
_ = J.M(J.Get(J.Get(self, N.ice, ref S[26]), N.scale, ref S[27]), N.setScalar, ref S[28], 3.6d);
_ = J.Set(J.Get(J.Get(self, N.ice, ref S[31]), N.position, ref S[32]), N.y, ref S[33], 0d);
_ = J.Set(self, N.stacks, ref S[41], J.M(J.A(0.5d, 2.6d, 4.7d), N.map, ref S[34], J.F1((_2, a_38) => { Val q_39 = J.M(J.Get(G_32, N.hot, ref S[35]), N.stack, ref S[36], M_world.P_147((Val)("arena"), (Lib.Cos(J.N(a_38)) * 9.5d), (Lib.Sin(J.N(a_38)) * 9.5d), 0d), "l", 27d, true);
_ = J.Set(q_39, N.lv, ref S[37], "hush");
_ = J.Set(q_39, N.pf, ref S[40], J.At(J.Get(G_32, N.platforms, ref S[38]), (J.Len(J.Get(G_32, N.platforms, ref S[39])) - 1d)));
return q_39;
})));
mat_34 = M_shaders.patchLit_16((Val)new Three.MeshLambertMaterial(J.O(L0, true, Three.DoubleSide)));
Val h_35 = M_world.P_147((Val)("hush"), 0d, 0d, 0d);
Val ring_36(double n_40, double r_41, double a0_42, double a1_43, double y0_44, double y1_45, Val c_46) => Lib.Array_from(J.O(L1, n_40), J.F2((_4, __47, i_48) => { double a_49 = (((a0_42 + (((a1_43 - a0_42) * J.N(i_48)) / (n_40 - 1d))) * Math.PI) / 180d);
return M_peal.makeBell_24(J.Get(G_32, N.scene, ref S[42]), mat_34, (Val)new Three.Vector3((J.Xn(c_46, ref S[43]) + (Lib.Cos(a_49) * r_41)), (y0_44 + (((y1_45 - y0_44) * J.N(i_48)) / (n_40 - 1d))), (J.Zn(c_46, ref S[44]) + (Lib.Sin(a_49) * r_41))), i_48, (Val)(""), (Val)(0d));
}));
_ = J.Set(self, N.climb, ref S[48], J.O(L2, ring_36(7d, 35d, 196d, 330d, (J.Yn(h_35, ref S[45]) + 9d), (J.Yn(J.Get(self, N.@base, ref S[46]), ref S[47]) + 7d), h_35), Val.Null));
_ = J.Set(self, N.sky, ref S[56], J.O(L3, ring_36(10d, 19d, 0d, (360d * 0.9d), (J.Yn(J.Get(self, N.@base, ref S[49]), ref S[50]) + 8d), (J.Yn(J.Get(self, N.@base, ref S[51]), ref S[52]) + 17d), J.Get(self, N.@base, ref S[53])), J.O(L4, true, J.Get(self, N.pos, ref S[54]), 0d), J.F1((_5, n_50) => J.M(self, N.rung, ref S[55], n_50))));
{ Arr t3 = J.It(J.Get(J.Get(self, N.sky, ref S[57]), N.bells, ref S[58])); for (int it3 = 0; it3 < t3.n; it3++) { Val b_51 = t3.a[it3];
{ _ = J.Set(J.Get(b_51, N.obj, ref S[60]), N.visible, ref S[61], false);
} } }
Val lights_37 = J.A();
{ double i_52 = 0d;
for (; (i_52 < 100d); i_52++) { { double a_53 = (i_52 * 2.39996d);
double r_54 = (5d + (Math.Sqrt((i_52 / 100d)) * (M_world.ARENA_R_83 - 7d)));
double x_55 = (J.Xn(J.Get(self, N.@base, ref S[62]), ref S[63]) + (Lib.Cos(a_53) * r_54));
double z_56 = (J.Zn(J.Get(self, N.@base, ref S[64]), ref S[65]) + (Lib.Sin(a_53) * r_54));
_ = J.M(lights_37, N.push, ref S[66], J.O(L5, (Val)new Three.Vector3(x_55, (M_world.groundAt_144(x_55, z_56, (J.Yn(J.Get(self, N.@base, ref S[67]), ref S[68]) + 3d)) + 1.1d), z_56), J.At(SENT_30, (i_52 % 5d))));
} } }
_ = J.Set(self, N.last, ref S[71], J.New((Val)M_glim.Glim_20, G_32, J.O(L6, "hush", J.M(J.Get(self, N.@base, ref S[69]), N.clone, ref S[70]), LIGHTS_29, lights_37)));
return default(Val);
}
public static Val Hush_31_hunt(Val self, Val dt_57, Val pl_58) { Val G_59 = J.Get(self, N.G, ref S[72]);
Val h_60 = (J.T(out Val t5, J.Get(self, N.hn, ref S[73])) ? t5 : (Val)J.Set(self, N.hn, ref S[74], J.O(L7, 9d, "prowl", (Val)new Three.Vector3(), 0d, false)));
Val p_61 = J.Get(self, N.pos, ref S[75]);
Val c_62 = J.Get(self, N.@base, ref S[76]);
Val q_63 = J.Get(pl_58, N.pos, ref S[77]);
if (!J.T(J.Get(self, N.shadow, ref S[78]))) { _ = J.Set(self, N.shadow, ref S[80], (Val)new Three.Mesh(J.M((Val)new Three.CircleGeometry(1d, 30d), N.rotateX, ref S[79], ((-Math.PI) / 2d)), (Val)new Three.MeshBasicMaterial(J.O(L8, 6957776d, true, 0.5d, false, true, (-4d), (-4d)))));
_ = J.Set(J.Get(J.Get(self, N.shadow, ref S[83]), N.userData, ref S[84]), N.level, ref S[85], "hush");
_ = J.Set(J.Get(J.Get(self, N.shadow, ref S[88]), N.userData, ref S[89]), N.crisp, ref S[90], true);
_ = J.M(J.Get(self, N.scene, ref S[91]), N.add, ref S[92], J.Get(self, N.shadow, ref S[93]));
}
Val calm_64 = (J.T(out Val t8, (J.T(out Val t9, (J.T(out Val t10, (J.T(out Val t11, (J.T(out Val t12, (J.T(out Val t13, (Val)((!J.T(J.Get(pl_58, N.grounded, ref S[94])) && J.Eq(J.Get(h_60, N.m, ref S[95]), (Val)("prowl"))))) ? t13 : J.Get(G_59, N.hang, ref S[96]))) ? t12 : J.Get(J.Get(G_59, N.peal, ref S[97]), N.zip, ref S[98]))) ? t11 : J.M(J.Get(G_59, N.ui, ref S[99]), N.dialogueActive, ref S[100]))) ? t10 : J.Get(G_59, N.camView, ref S[101]))) ? t9 : (Val)((J.Yn(q_63, ref S[104]) > (J.Yn(c_62, ref S[105]) - 6d))))) ? t8 : (Val)(((Lib.Hypot((J.Xn(q_63, ref S[110]) - J.Xn(c_62, ref S[111])), (J.Zn(q_63, ref S[112]) - J.Zn(c_62, ref S[113]))) < 12d) && (J.Yn(q_63, ref S[116]) > (J.Yn(c_62, ref S[117]) - 14d)))));
_ = J.Set(J.Get(self, N.shadow, ref S[120]), N.visible, ref S[121], J.Eq(J.Get(h_60, N.m, ref S[119]), (Val)("tell")));
_ = J.Set(h_60, N.t, ref S[123], (J.N(J.Get(h_60, N.t, ref S[122])) - J.N(dt_57)));
if (J.Eq(J.Get(h_60, N.m, ref S[124]), (Val)("prowl"))) { double a_66 = (J.N(J.Get(self, N.t, ref S[125])) * 0.55d);
double r_67 = 46d;
_ = J.Set(p_61, N.x, ref S[129], (J.Xn(p_61, ref S[126]) + (((J.Xn(c_62, ref S[127]) + (Lib.Cos(a_66) * r_67)) - J.Xn(p_61, ref S[128])) * Lib.Min(1d, (J.N(dt_57) * 1.5d)))));
_ = J.Set(p_61, N.z, ref S[133], (J.Zn(p_61, ref S[130]) + (((J.Zn(c_62, ref S[131]) + (Lib.Sin(a_66) * r_67)) - J.Zn(p_61, ref S[132])) * Lib.Min(1d, (J.N(dt_57) * 1.5d)))));
_ = J.Set(p_61, N.y, ref S[138], (J.Yn(p_61, ref S[134]) + ((((J.Yn(q_63, ref S[135]) - 8d) + (Lib.Sin(J.N(J.Get(self, N.t, ref S[136]))) * 2d)) - J.Yn(p_61, ref S[137])) * Lib.Min(1d, (J.N(dt_57) * 1.5d)))));
if (((J.N(J.Get(h_60, N.t, ref S[140])) <= 0d) && !J.T(calm_64))) { _ = J.Set(h_60, N.m, ref S[141], "tell");
_ = J.Set(h_60, N.t, ref S[142], 1.15d);
_ = J.M(J.Get(h_60, N.at, ref S[143]), N.copy, ref S[144], q_63);
_ = M_audio.sfx_20((Val)("growl"), 1d);
_ = J.M(G_59, N.shake, ref S[145], 0.25d);
_ = M_input.rumble_8(0.5d, 0.2d, 400d);
if (!J.T(J.Get(self, N.told, ref S[146]))) { _ = J.Set(self, N.told, ref S[147], 1d);
_ = J.M(J.Get(G_59, N.ui, ref S[148]), N.call, ref S[149], "Ember", "It's right under us! Move!", 3d);
}
}
return default(Val);
}
if (J.Eq(J.Get(h_60, N.m, ref S[150]), (Val)("tell"))) { if (((J.N(J.Get(h_60, N.t, ref S[152])) > 0.5d) && J.T(J.Get(pl_58, N.grounded, ref S[153])))) { _ = J.M(J.Get(h_60, N.at, ref S[154]), N.lerp, ref S[155], q_63, Lib.Min(1d, (J.N(dt_57) * 4d)));
}
_ = J.Set(J.Tmp(out Val t17, J.M(J.Get(J.Get(self, N.shadow, ref S[156]), N.position, ref S[157]), N.copy, ref S[158], J.Get(h_60, N.at, ref S[159]))), N.y, ref S[161], (J.Yn(t17, ref S[160]) + 0.12d));
_ = J.M(J.Get(J.Get(self, N.shadow, ref S[162]), N.scale, ref S[163]), N.setScalar, ref S[164], ((2.9d * (1.15d - J.N(J.Get(h_60, N.t, ref S[165])))) + 0.6d));
_ = J.M(p_61, N.set, ref S[166], J.X(J.Get(h_60, N.at, ref S[167]), ref S[168]), (J.Yn(J.Get(h_60, N.at, ref S[169]), ref S[170]) - 11d), J.Z(J.Get(h_60, N.at, ref S[171]), ref S[172]));
if ((Lib.Random() < (J.N(dt_57) * 50d))) { _ = M_fx.spawn_19(J.M(v_24, N.set, ref S[173], (J.Xn(J.Get(h_60, N.at, ref S[174]), ref S[175]) + ((Lib.Random() - 0.5d) * 4d)), (J.Yn(J.Get(h_60, N.at, ref S[176]), ref S[177]) + 0.1d), (J.Zn(J.Get(h_60, N.at, ref S[178]), ref S[179]) + ((Lib.Random() - 0.5d) * 4d))), J.O(L9, 0d, 4d, 0d), J.O(L10, 10128040d, 0.5d, 0.4d, 9d));
}
if ((J.N(J.Get(h_60, N.t, ref S[181])) <= 0d)) { _ = J.Set(h_60, N.m, ref S[182], "bite");
_ = J.Set(h_60, N.t, ref S[183], 0.85d);
_ = J.Set(h_60, N.hit, ref S[184], false);
_ = M_audio.sfx_20((Val)("thud"), default(Val));
_ = M_audio.sfx_20((Val)("terra"), default(Val));
_ = J.M(G_59, N.shake, ref S[185], 0.6d);
_ = M_input.rumble_8(1d, 0.5d, 300d);
_ = M_fx.burst_22(J.Get(h_60, N.at, ref S[186]), J.O(L11, 60d, 9075360d, 11d, 0.8d, 0.7d, 5d));
}
return default(Val);
}
double k_65 = (1d - (J.N(J.Get(h_60, N.t, ref S[187])) / 0.85d));
_ = J.M(p_61, N.set, ref S[188], J.X(J.Get(h_60, N.at, ref S[189]), ref S[190]), ((J.Yn(J.Get(h_60, N.at, ref S[191]), ref S[192]) - 6d) + (Lib.Sin((k_65 * Math.PI)) * 8d)), J.Z(J.Get(h_60, N.at, ref S[193]), ref S[194]));
if (((((!J.T(J.Get(h_60, N.hit, ref S[195])) && (k_65 < 0.6d)) && !J.T(J.Get(G_59, N.peace, ref S[196]))) && (Lib.Hypot((J.Xn(q_63, ref S[201]) - J.Xn(p_61, ref S[202])), (J.Zn(q_63, ref S[203]) - J.Zn(p_61, ref S[204]))) < 3d)) && (Math.Abs((J.Yn(q_63, ref S[207]) - J.Yn(p_61, ref S[208]))) < 4.2d))) { _ = J.Set(h_60, N.hit, ref S[209], true);
_ = J.M(pl_58, N.hurt, ref S[210], p_61, G_59);
double dx_68 = (J.Xn(c_62, ref S[211]) - J.Xn(q_63, ref S[212]));
double dz_69 = (J.Zn(c_62, ref S[213]) - J.Zn(q_63, ref S[214]));
double d_70 = (J.T(out double t18, Lib.Hypot(dx_68, dz_69)) ? t18 : 1d);
_ = J.M((Val)M_land.Land_6, N.fling, ref S[215], pl_58, ((dx_68 / d_70) * 6d), 17d, ((dz_69 / d_70) * 6d));
}
if ((J.N(J.Get(h_60, N.t, ref S[217])) <= 0d)) { _ = J.Set(h_60, N.m, ref S[218], "prowl");
_ = J.Set(h_60, N.t, ref S[219], (5.2d + (Lib.Random() * 2d)));
}
return default(Val);
}
public static Val Hush_31_drop(Val self) { Val G_71 = default(Val);
Val s_73 = default(Val);
G_71 = J.Get(self, N.G, ref S[220]);
Val pl_72 = J.Get(G_71, N.player, ref S[221]);
s_73 = self;
_ = J.Set(self, N.falling, ref S[222], true);
_ = J.M(J.Get(self, N.last, ref S[223]), N.giveAll, ref S[224]);
_ = J.M(self, N.daybreak, ref S[225]);
_ = J.M(self, N.clear, ref S[226]);
{ Arr t19 = J.It(J.Get(G_71, N.gloomlings, ref S[227])); for (int it19 = 0; it19 < t19.n; it19++) { Val g_74 = t19.a[it19];
{ if ((J.T(J.Get(g_74, N.add, ref S[228])) && !J.T(J.Get(g_74, N.dead, ref S[229])))) { _ = J.M(g_74, N.die, ref S[230], G_71, true);
}
} } }
_ = J.Set(J.Get(G_71, N.loss, ref S[232]), N.gloom, ref S[233], 0.45d);
_ = J.Set(J.Get(self, N.core, ref S[235]), N.visible, ref S[236], true);
_ = J.Set(J.Get(self, N.ice, ref S[238]), N.visible, ref S[239], false);
_ = J.Set(J.Get(self, N.body, ref S[241]), N.visible, ref S[242], true);
_ = J.Set(self, N.dive, ref S[285], J.New((Val)M_fall.Fall_10, G_71, J.O(L12, J.M(J.M(J.Get(self, N.@base, ref S[243]), N.clone, ref S[244]), N.add, ref S[245], (Val)new Three.Vector3(0d, 330d, 0d)), (J.Yn(J.Get(self, N.@base, ref S[246]), ref S[247]) + 60d), 3d, J.F2((_8, p_75, t_76) => { _ = J.M(J.Get(s_73, N.pos, ref S[248]), N.copy, ref S[249], p_75);
_ = J.M(J.Get(J.Get(s_73, N.obj, ref S[250]), N.position, ref S[251]), N.copy, ref S[252], p_75);
_ = J.M(J.Get(J.Get(s_73, N.obj, ref S[253]), N.rotation, ref S[254]), N.set, ref S[255], (Lib.Sin((J.N(t_76) * 2d)) * 0.35d), (J.N(t_76) * 2.3d), (Lib.Cos((J.N(t_76) * 1.6d)) * 0.35d));
_ = J.Set(J.Get(J.Get(s_73, N.core, ref S[258]), N.position, ref S[259]), N.y, ref S[260], 2.5d);
_ = J.M(J.Get(J.Get(s_73, N.core, ref S[261]), N.scale, ref S[262]), N.setScalar, ref S[263], ((0.9d + (J.N(J.Get(J.Get(s_73, N.dive, ref S[264]), N.n, ref S[265])) * 0.35d)) + (Lib.Sin((J.N(t_76) * 7d)) * 0.08d)));
_ = J.M(J.Get(J.Get(s_73, N.coreGlow, ref S[266]), N.scale, ref S[267]), N.setScalar, ref S[268], 12d);
_ = J.M(J.Get(J.Get(s_73, N.obj, ref S[269]), N.scale, ref S[270]), N.setScalar, ref S[271], (1.25d - (J.N(J.Get(J.Get(s_73, N.dive, ref S[272]), N.n, ref S[273])) * 0.24d)));
_ = J.M(J.Get(J.Get(J.Get(s_73, N.body, ref S[274]), N.material, ref S[275]), N.emissive, ref S[276]), N.setHex, ref S[277], ((J.N(J.Get(J.Get(s_73, N.dive, ref S[280]), N.gap, ref S[281])) > 38.5d) ? 11574000d : 3810408d));
return default(Val);
}), J.F1((_9, n_77) => { if ((J.N(n_77) < 3d)) { _ = J.M(J.Get(G_71, N.ui, ref S[282]), N.call, ref S[283], "Ember", (J.Eq(n_77, (Val)(1d)) ? "Got it! It's coming apart! Again!" : "One more! Get it one more time!"), 2.5d);
}
return default(Val);
}), J.F0((_10) => J.M(s_73, N.landed3, ref S[284])))));
_ = J.M(J.Get(G_71, N.ui, ref S[286]), N.call, ref S[287], "Ember", "It's getting away! Jump!", 3d);
_ = J.M(J.Get(G_71, N.ui, ref S[288]), N.flash, ref S[289], 0.6d, "#fff3d0");
_ = J.M(J.Get(self, N.dive, ref S[290]), N.start, ref S[291]);
return default(Val);
}
public static Val Hush_31_landed3(Val self) { Val G_78 = J.Get(self, N.G, ref S[292]);
Val pl_79 = J.Get(G_78, N.player, ref S[293]);
Val b_80 = J.Get(self, N.@base, ref S[294]);
_ = J.Set(J.Get(G_78, N.loss, ref S[296]), N.gloom, ref S[297], 0d);
_ = J.Set(self, N.falling, ref S[298], false);
_ = J.M(J.Get(J.Get(self, N.coreGlow, ref S[299]), N.scale, ref S[300]), N.setScalar, ref S[301], 6d);
_ = J.M(J.Get(J.Get(self, N.obj, ref S[302]), N.rotation, ref S[303]), N.set, ref S[304], 0d, 0d, 0d);
_ = J.M(J.Get(J.Get(self, N.obj, ref S[305]), N.scale, ref S[306]), N.setScalar, ref S[307], 1d);
_ = J.Set(J.Tmp(out Val t26, J.M(J.Get(self, N.pos, ref S[308]), N.copy, ref S[309], b_80)), N.y, ref S[311], (J.Yn(t26, ref S[310]) + 4d));
_ = J.M(pl_79, N.teleport, ref S[312], J.M(J.M(v_24, N.set, ref S[313], J.X(b_80, ref S[314]), (J.Yn(b_80, ref S[315]) + 5d), (J.Zn(b_80, ref S[316]) + 7d)), N.clone, ref S[317]), Math.PI);
_ = J.M(G_78, N.snapCamera, ref S[318]);
_ = J.M(self, N.end, ref S[319]);
return default(Val);
}
public static Val Hush_31_showHand(Val self) { Val s_81 = default(Val);
double C_83 = default(double);
if (J.T(J.Get(self, N.hand, ref S[320]))) { return default(Val);
}
s_81 = J.New((Val)M_beasts.Sculpt_13);
Val g_82 = J.Set(self, N.hand, ref S[321], (Val)new Three.Group());
C_83 = 2761024d;
_ = J.M(s_81, N.add, ref S[322], M_beasts.egg_8(1.25d, 0.5d, 1.4d, Val.Null, 26d, default(Val)), C_83);
_ = J.M(J.A(J.A((-0.95d), 1.5d), J.A((-0.33d), 1.85d), J.A(0.33d, 1.75d), J.A(0.92d, 1.3d)), N.forEach, ref S[323], J.F1((_13, p13_0) => { Val x_84 = J.At(p13_0, 0d);
Val l_85 = J.At(p13_0, 1d);
return J.M(s_81, N.add, ref S[324], M_beasts.tube_10(J.A(J.A((J.N(x_84) * 0.8d), 0d, 0.7d), J.A(x_84, 0.18d, (1d + (J.N(l_85) * 0.5d))), J.A((J.N(x_84) * 1.02d), 0.6d, (1d + (J.N(l_85) * 0.95d))), J.A((J.N(x_84) * 0.95d), 1d, J.Add((Val)(1d), l_85))), J.A(0.36d, 0.31d, 0.26d, 0.2d), 12d, 18d, default(Val)), C_83); }));
_ = J.M(s_81, N.add, ref S[325], M_beasts.tube_10(J.A(J.A(1d, 0d, (-0.3d)), J.A(1.7d, 0.15d, 0.2d), J.A(2d, 0.6d, 0.6d)), J.A(0.42d, 0.34d, 0.24d), 12d, 14d, default(Val)), C_83);
_ = J.M(s_81, N.add, ref S[326], M_beasts.tube_10(J.A(J.A(0d, 0d, (-1d)), J.A(0d, 0.05d, (-1.9d)), J.A(0d, 0.3d, (-2.5d))), J.A(0.72d, 0.6d, 0.12d), 14d, 12d, default(Val)), C_83);
_ = J.M(s_81, N.mesh, ref S[327], M_entities.gloomMat_58(J.O(L13, 3813208d, 1708080d)), g_82);
_ = J.M(J.Get(g_82, N.position, ref S[328]), N.set, ref S[329], (J.Xn(J.Get(self, N.@base, ref S[330]), ref S[331]) + 3.4d), 0d, (J.Zn(J.Get(self, N.@base, ref S[332]), ref S[333]) + 5.5d));
_ = J.Set(J.Get(g_82, N.position, ref S[341]), N.y, ref S[342], (M_world.groundAt_144(J.Xn(J.Get(g_82, N.position, ref S[335]), ref S[336]), J.Zn(J.Get(g_82, N.position, ref S[337]), ref S[338]), (J.Yn(J.Get(self, N.@base, ref S[339]), ref S[340]) + 3d)) + 0.4d));
_ = J.Set(J.Get(g_82, N.rotation, ref S[344]), N.y, ref S[345], 2.5d);
_ = J.Set(J.Get(g_82, N.userData, ref S[347]), N.level, ref S[348], "hush");
_ = J.M(J.Get(self, N.scene, ref S[349]), N.add, ref S[350], g_82);
return default(Val);
}
public static Val Hush_31_get_belfry(Val self) { return ((J.T(J.Get(self, N.dead, ref S[351])) || J.Eq(J.Get(self, N.state, ref S[352]), (Val)("sleep"))) ? J.Get(self, N.climb, ref S[353]) : (J.Eq(J.Get(self, N.phase, ref S[354]), (Val)(2d)) ? J.Get(self, N.sky, ref S[355]) : Val.Null));
}
public static Val Hush_31_build(Val self, Val g_86) { _ = J.Set(self, N.body, ref S[356], (Val)new Three.Mesh(M_entities.sootGeo_59(2.6d, J.A(J.A(1.4d, 0.1d, 2.3d, 0.5d), J.A(3.5d, 0.55d, 1.7d, 0.45d), J.A(5.8d, 0.55d, 1.7d, 0.45d), J.A(2.6d, 0.95d, 1.2d, 0.4d), J.A(0.5d, 0.95d, 1.2d, 0.4d), J.A(4.7d, 0.9d, 1.4d, 0.4d)), 0.9d), M_entities.gloomMat_58(J.O(L13, 1840172d, 1379368d))));
_ = J.Set(J.Get(self, N.body, ref S[358]), N.castShadow, ref S[359], true);
_ = J.M(g_86, N.add, ref S[360], J.Get(self, N.body, ref S[361]));
_ = J.Set(self, N.core, ref S[362], (Val)new Three.Mesh((Val)new Three.IcosahedronGeometry(1.1d, 2d), (Val)new Three.MeshBasicMaterial(J.O(L14, 16765562d))));
_ = J.M(g_86, N.add, ref S[363], J.Get(self, N.core, ref S[364]));
_ = J.Set(self, N.coreGlow, ref S[365], M_fx.glowSprite_24((Val)(16760928d), 6d, 0.8d));
_ = J.M(J.Get(self, N.core, ref S[366]), N.add, ref S[367], J.Get(self, N.coreGlow, ref S[368]));
Val em_87 = (Val)new Three.MeshBasicMaterial(J.O(L14, 15920383d));
_ = J.Set(self, N.eyes, ref S[369], J.A());
{ Arr t31 = (kept165 ??= J.It(J.A((-1d), 1d))); for (int it31 = 0; it31 < t31.n; it31++) { Val s_88 = t31.a[it31];
{ Val e_89 = (Val)new Three.Mesh(M_entities.sulkEye_60(0.44d, s_88, 0.2d, 0.5d), em_87);
_ = J.M(J.Get(e_89, N.position, ref S[370]), N.set, ref S[371], (J.N(s_88) * 0.95d), 0.55d, 2.3d);
_ = J.M(g_86, N.add, ref S[372], e_89);
_ = J.M(J.Get(self, N.eyes, ref S[373]), N.push, ref S[374], e_89);
} } }
_ = J.Set(self, N.shroud, ref S[376], (Val)new Three.Sprite((Val)new Three.SpriteMaterial(J.O(L15, J.Get(M_fx.GLOW_15, N.tex, ref S[375]), 0d, true, 0.6d, false))));
_ = J.M(J.Get(J.Get(self, N.shroud, ref S[377]), N.scale, ref S[378]), N.setScalar, ref S[379], 13d);
_ = J.M(g_86, N.add, ref S[380], J.Get(self, N.shroud, ref S[381]));
return default(Val);
}
public static Val Hush_31_die(Val self) { return default(Val);
}
public static Val Hush_31_pose(Val self) { return default(Val);
}
public static Val Hush_31_landed(Val self) { return default(Val);
}
public static Val Hush_31_freeze(Val self, Val G_90) { if (((((J.Gn(self, N.wary, ref S[383]) > 0d) || !J.Eq(J.Get(self, N.phase, ref S[384]), (Val)(1d))) || !J.Eq(J.Get(self, N.state, ref S[385]), (Val)("fight"))) || (J.N(J.Get(self, N.frozen, ref S[387])) > 0d))) { return default(Val);
}
_ = J.Set(self, N.frozen, ref S[388], 5d);
_ = J.Set(self, N.soak, ref S[389], 0d);
_ = J.Set(J.Get(self, N.ice, ref S[391]), N.visible, ref S[392], true);
_ = M_audio.sfx_20((Val)("ice"), default(Val));
_ = J.M(G_90, N.shake, ref S[393], 0.3d);
_ = M_fx.burst_22(J.Get(self, N.pos, ref S[394]), J.O(L16, 60d, 14677759d, 9d, 0.8d, 0.6d));
return default(Val);
}
public static Val Hush_31_damage(Val self, Val n_91, Val from_92, Val G_93) { if ((J.T(J.Get(self, N.dead, ref S[395])) || !J.Eq(J.Get(self, N.state, ref S[396]), (Val)("fight")))) { return (Val)(false);
}
if ((J.Eq(J.Get(self, N.phase, ref S[397]), (Val)(1d)) && (J.N(J.Get(self, N.frozen, ref S[399])) > 0d))) { _ = J.Set(self, N.frozen, ref S[400], 0d);
_ = J.Set(J.Get(self, N.ice, ref S[402]), N.visible, ref S[403], false);
_ = M_fx.burst_22(J.Get(self, N.pos, ref S[404]), J.O(L16, 90d, 14677759d, 14d, 1d, 0.7d));
_ = M_audio.sfx_20((Val)("ice"), default(Val));
_ = J.M(self, N.hurtIt, ref S[405]);
return (Val)(true);
}
if ((J.Gn(self, N.hitT, ref S[407]) <= 0d)) { _ = J.Set(self, N.hitT, ref S[408], 0.12d);
_ = M_audio.sfx_20((Val)("clang"), default(Val));
_ = M_fx.burst_22(J.M(v_24, N.copy, ref S[409], J.Get(self, N.pos, ref S[410])), J.O(L16, 8d, 10127056d, 5d, 0.3d, 0.35d));
if (J.Eq(J.Get(self, N.phase, ref S[411]), (Val)(0d))) { _ = J.M(G_93, N.hintOnce, ref S[412], "hush-up", "It isn't paying you any attention. You'll need to get above it.", 5d);
}
}
return (Val)(false);
}
public static Val Hush_31_hurtIt(Val self) { Val G_94 = J.Get(self, N.G, ref S[413]);
_ = (J.N(J.Set(self, N.hits, ref S[415], J.Gn(self, N.hits, ref S[414]) + 1d)) - 1d);
_ = (J.N(J.Set(self, N.hp, ref S[417], J.Gn(self, N.hp, ref S[416]) - 1d)) + 1d);
_ = J.Set(self, N.hitT, ref S[418], 0.5d);
_ = M_audio.sfx_20((Val)("hit"), default(Val));
_ = M_audio.sfx_20((Val)("heart"), default(Val));
_ = J.M(G_94, N.hitStop, ref S[419], 0.12d);
_ = J.M(G_94, N.slowMo, ref S[420], 0.25d);
_ = J.M(G_94, N.shake, ref S[421], 0.6d);
_ = M_input.rumble_8(1d, 0.8d, 350d);
_ = M_fx.burst_22(J.Get(self, N.pos, ref S[422]), J.O(L16, 70d, 16765562d, 13d, 1d, 0.7d));
if (J.Eq(J.Get(self, N.phase, ref S[423]), (Val)(3d))) { _ = J.M(self, N.drop, ref S[424]);
return default(Val);
}
if ((J.Gn(self, N.hits, ref S[427]) < J.N(J.GetK(NEEDS_27, J.Get(self, N.phase, ref S[428]))))) { _ = J.Set(self, N.mode, ref S[429], "stalk");
_ = J.Set(self, N.mt, ref S[431], (J.Eq(J.Get(self, N.phase, ref S[430]), (Val)(1d)) ? 0.5d : 2.4d));
_ = J.Set(self, N.wary, ref S[433], (1d + J.Gn(self, N.hits, ref S[432])));
_ = J.Set(self, N.ringT, ref S[434], 1.2d);
return default(Val);
}
_ = J.Set(self, N.hits, ref S[435], 0d);
_ = (J.N(J.Set(self, N.phase, ref S[437], J.N(J.Get(self, N.phase, ref S[436])) + 1d)) - 1d);
_ = J.M(self, N.enter, ref S[438]);
return default(Val);
}
public static Val Hush_31_enter(Val self) { Val G_95 = J.Get(self, N.G, ref S[439]);
_ = J.Set(self, N.mode, ref S[440], "stalk");
_ = J.Set(self, N.mt, ref S[441], 2.5d);
_ = J.Set(self, N.orbT, ref S[442], 3d);
_ = J.Set(self, N.ringT, ref S[443], 4d);
_ = J.Set(self, N.soak, ref S[446], J.Set(self, N.frozen, ref S[445], J.Set(self, N.wary, ref S[444], 0d)));
_ = J.Set(J.Get(self, N.ice, ref S[448]), N.visible, ref S[449], false);
_ = J.M(self, N.clear, ref S[450]);
{ Arr t35 = J.It(J.Get(J.Get(self, N.sky, ref S[451]), N.bells, ref S[452])); for (int it35 = 0; it35 < t35.n; it35++) { Val b_96 = t35.a[it35];
{ _ = J.Set(J.Get(b_96, N.obj, ref S[455]), N.visible, ref S[456], J.Eq(J.Get(self, N.phase, ref S[454]), (Val)(2d)));
} } }
_ = J.Set(J.Get(J.Get(self, N.sky, ref S[459]), N.great, ref S[460]), N.ring, ref S[461], 0d);
if (J.Eq(J.Get(self, N.phase, ref S[462]), (Val)(1d))) { _ = M_audio.sfx_20((Val)("thud"), default(Val));
_ = J.M(G_95, N.shake, ref S[463], 0.7d);
}
if (J.Eq(J.Get(self, N.phase, ref S[464]), (Val)(2d))) { _ = M_audio.sfx_20((Val)("gust"), default(Val));
{ Arr t38 = J.It(J.Get(J.Get(self, N.sky, ref S[465]), N.bells, ref S[466])); for (int it38 = 0; it38 < t38.n; it38++) { Val b_97 = t38.a[it38];
{ _ = M_fx.burst_22(J.Get(b_97, N.pos, ref S[467]), J.O(L16, 14d, 16769696d, 5d, 0.7d, 0.4d));
} } }
}
if (J.Eq(J.Get(self, N.phase, ref S[468]), (Val)(3d))) { _ = J.M(self, N.nightfall, ref S[469]);
}
return default(Val);
}
public static Val Hush_31_nightfall(Val self) { Val G_98 = J.Get(self, N.G, ref S[470]);
_ = J.Set(self, N.night, ref S[471], true);
_ = J.Set(self, N.nightT, ref S[472], 0d);
_ = J.Set(self, N.addT, ref S[473], 9d);
_ = J.Set(self, N.moor, ref S[476], (J.T(out Val t39, J.Get(self, N.moor, ref S[474])) ? t39 : J.Get(G_98, N.glim, ref S[475])));
_ = J.Set(G_98, N.glim, ref S[478], J.Get(self, N.last, ref S[477]));
_ = J.M(J.Get(self, N.last, ref S[479]), N.start, ref S[480], 3.2d);
{ Arr t40 = J.It(J.Get(self, N.stacks, ref S[481])); for (int it40 = 0; it40 < t40.n; it40++) { Val q_99 = t40.a[it40];
{ if (J.T(J.Get(q_99, N.on, ref S[482]))) { _ = J.M(J.Get(G_98, N.hot, ref S[483]), N.@out, ref S[484], q_99);
}
} } }
_ = M_audio.sfx_20((Val)("thunder"), default(Val));
_ = J.M(J.Get(G_98, N.ui, ref S[485]), N.flash, ref S[486], 1.2d, "#05030c");
_ = J.M(G_98, N.shake, ref S[487], 0.8d);
_ = J.M(J.Get(G_98, N.ui, ref S[488]), N.banner, ref S[489], "", "It puts out every light", "");
return default(Val);
}
public static Val Hush_31_daybreak(Val self) { Val G_100 = J.Get(self, N.G, ref S[490]);
_ = J.Set(self, N.night, ref S[491], false);
if (J.T(J.Get(self, N.moor, ref S[492]))) { _ = J.M(J.Get(self, N.last, ref S[493]), N.boost, ref S[494], 0d, true);
_ = J.Set(G_100, N.glim, ref S[496], J.Get(self, N.moor, ref S[495]));
}
return default(Val);
}
public static Val Hush_31_end(Val self) { Val G_101 = J.Get(self, N.G, ref S[497]);
Val pl_102 = J.Get(G_101, N.player, ref S[498]);
_ = J.Set(self, N.dead, ref S[499], true);
_ = J.M(self, N.showHand, ref S[500]);
_ = Lib.Object_assign(pl_102, J.O(L17, false, Val.Null, true, 0.1d, 0d));
_ = J.M(J.Get(pl_102, N.vel, ref S[501]), N.set, ref S[502], 0d, 20d, 0d);
_ = J.M(G_101, N.onHushDefeated, ref S[503], self);
return default(Val);
}
public static Val Hush_31_rung(Val self, Val n_103) { Val G_104 = J.Get(self, N.G, ref S[504]);
Val pl_105 = J.Get(G_104, N.player, ref S[505]);
_ = J.M(J.M(v_24, N.set, ref S[506], (J.Xn(J.Get(pl_105, N.pos, ref S[507]), ref S[508]) - J.Xn(J.Get(self, N.pos, ref S[509]), ref S[510])), 0d, (J.Zn(J.Get(pl_105, N.pos, ref S[511]), ref S[512]) - J.Zn(J.Get(self, N.pos, ref S[513]), ref S[514]))), N.normalize, ref S[515]);
_ = J.M(J.M(J.Get(pl_105, N.vel, ref S[516]), N.copy, ref S[517], v_24), N.multiplyScalar, ref S[518], 9d);
_ = J.M(J.Get(G_104, N.peal, ref S[519]), N.drop, ref S[520], 12d, 1d);
_ = J.Set(J.Get(J.Get(G_104, N.peal, ref S[523]), N.chain, ref S[524]), N.length, ref S[525], 0d);
if (J.Ge(n_103, J.At(TUNES_28, Lib.Min(1d, J.Gn(self, N.hits, ref S[527]))))) { _ = J.M(self, N.hurtIt, ref S[528]);
} else { _ = J.Set(self, N.hitT, ref S[529], 0.2d);
_ = M_audio.sfx_20((Val)("clang"), default(Val));
_ = J.M(J.Get(G_104, N.ui, ref S[530]), N.hint, ref S[531], "It barely felt that. A longer tune would hit it harder.", 4d);
}
return default(Val);
}
public static Val Hush_31_reset(Val self, Val G_106) { if ((J.T(J.Get(self, N.dead, ref S[532])) || J.Eq(J.Get(self, N.state, ref S[533]), (Val)("sleep")))) { return default(Val);
}
_ = J.Set(self, N.state, ref S[534], "sleep");
_ = J.Set(self, N.hits, ref S[535], 0d);
_ = J.Set(self, N.hp, ref S[540], (J.Gn(self, N.maxHp, ref S[536]) - J.N(J.M(J.M(NEEDS_27, N.slice, ref S[537], 0d, J.Get(self, N.phase, ref S[538])), N.reduce, ref S[539], J.F2((_28, a_107, c_108) => J.Add(a_107, c_108)), 0d))));
_ = J.M(self, N.clear, ref S[541]);
_ = J.Set(self, N.frozen, ref S[543], J.Set(self, N.soak, ref S[542], 0d));
_ = J.Set(J.Get(self, N.ice, ref S[545]), N.visible, ref S[546], false);
{ Arr t43 = J.It(J.Get(J.Get(self, N.sky, ref S[547]), N.bells, ref S[548])); for (int it43 = 0; it43 < t43.n; it43++) { Val b_109 = t43.a[it43];
{ _ = J.Set(J.Get(b_109, N.obj, ref S[550]), N.visible, ref S[551], false);
} } }
if (J.T(J.Get(self, N.night, ref S[552]))) { _ = J.M(J.Get(self, N.last, ref S[553]), N.stop, ref S[554]);
_ = J.M(self, N.daybreak, ref S[555]);
}
return default(Val);
}
public static Val Hush_31_clear(Val self) { { Arr t45 = J.It(J.Get(self, N.orbs, ref S[556])); for (int it45 = 0; it45 < t45.n; it45++) { Val o_110 = t45.a[it45];
{ _ = J.M(J.Get(self, N.scene, ref S[557]), N.remove, ref S[558], J.Get(o_110, N.mesh, ref S[559]));
} } }
{ Arr t46 = J.It(J.Get(self, N.rings, ref S[560])); for (int it46 = 0; it46 < t46.n; it46++) { Val r_111 = t46.a[it46];
{ _ = J.M(J.Get(self, N.scene, ref S[561]), N.remove, ref S[562], J.Get(r_111, N.mesh, ref S[563]));
} } }
_ = J.Set(self, N.orbs, ref S[564], J.A());
_ = J.Set(self, N.rings, ref S[565], J.A());
return default(Val);
}
public static Val Hush_31_ringOut(Val self) { Val m_112 = (Val)new Three.Mesh(ringGeo_26, (Val)new Three.MeshBasicMaterial(J.O(L14, 9067760d)));
_ = J.Set(J.Get(m_112, N.rotation, ref S[567]), N.x, ref S[568], (Math.PI / 2d));
_ = J.M(J.Get(m_112, N.position, ref S[569]), N.set, ref S[570], J.X(J.Get(self, N.pos, ref S[571]), ref S[572]), (J.Yn(J.Get(self, N.@base, ref S[573]), ref S[574]) + 0.35d), J.Z(J.Get(self, N.pos, ref S[575]), ref S[576]));
_ = J.M(J.Get(self, N.scene, ref S[577]), N.add, ref S[578], m_112);
_ = J.M(J.Get(self, N.rings, ref S[579]), N.push, ref S[580], J.O(L18, m_112, J.X(J.Get(self, N.pos, ref S[581]), ref S[582]), J.Z(J.Get(self, N.pos, ref S[583]), ref S[584]), 1.5d, false));
_ = M_audio.sfx_20((Val)("terra"), default(Val));
return default(Val);
}
public static Val Hush_31_orb(Val self, Val sp_113) { Val pl_114 = J.Get(J.Get(self, N.G, ref S[585]), N.player, ref S[586]);
Val m_115 = (Val)new Three.Mesh(orbGeo_25, (Val)new Three.MeshBasicMaterial(J.O(L14, 2758224d)));
_ = J.M(m_115, N.add, ref S[587], M_fx.glowSprite_24((Val)(9067760d), 3d, 0.7d));
_ = J.M(J.Get(self, N.scene, ref S[588]), N.add, ref S[589], m_115);
Val from_116 = J.M(J.Get(self, N.pos, ref S[590]), N.clone, ref S[591]);
Val to_117 = (Val)new Three.Vector3((J.Xn(J.Get(pl_114, N.pos, ref S[592]), ref S[593]) + (J.Xn(J.Get(pl_114, N.vel, ref S[594]), ref S[595]) * 0.4d)), (J.Yn(J.Get(pl_114, N.pos, ref S[596]), ref S[597]) + 1d), (J.Zn(J.Get(pl_114, N.pos, ref S[598]), ref S[599]) + (J.Zn(J.Get(pl_114, N.vel, ref S[600]), ref S[601]) * 0.4d)));
_ = J.M(J.Get(self, N.orbs, ref S[602]), N.push, ref S[603], J.O(L19, m_115, from_116, J.M(J.M(J.M(to_117, N.sub, ref S[604], from_116), N.normalize, ref S[605]), N.multiplyScalar, ref S[606], sp_113), 4d));
_ = M_audio.sfx_20((Val)("tide"), 0.6d);
return default(Val);
}
public static Val Hush_31_update(Val self, Val dt_118, Val G_119) { Val p_121 = default(Val);
if ((J.T(J.Get(self, N.dead, ref S[607])) || J.T(J.Get(self, N.falling, ref S[608])))) { _ = J.M(J.Get(self, N.last, ref S[609]), N.update, ref S[610], dt_118);
if (J.T(J.Get(self, N.hand, ref S[611]))) { _ = J.Set(J.Get(J.Get(self, N.hand, ref S[616]), N.rotation, ref S[617]), N.z, ref S[618], (Lib.Sin(J.N(J.Set(self, N.t, ref S[615], J.Add(J.Get(self, N.t, ref S[614]), dt_118)))) * 0.03d));
}
return default(Val);
}
if ((J.T(J.Get(self, N.shadow, ref S[619])) && !J.Eq(J.Get(self, N.state, ref S[620]), (Val)("sleep")))) { _ = J.Set(J.Get(self, N.shadow, ref S[622]), N.visible, ref S[623], false);
}
if (!J.Eq(J.Get(G_119, N.level, ref S[624]), (Val)("hush"))) { _ = J.M(self, N.reset, ref S[625], G_119);
return default(Val);
}
_ = J.Set(self, N.t, ref S[627], J.Add(J.Get(self, N.t, ref S[626]), dt_118));
_ = J.Set(self, N.hitT, ref S[629], (J.Gn(self, N.hitT, ref S[628]) - J.N(dt_118)));
Val pl_120 = J.Get(G_119, N.player, ref S[630]);
p_121 = J.Get(self, N.pos, ref S[631]);
Val b_122 = J.Get(self, N.@base, ref S[632]);
double dx_123 = (J.Xn(J.Get(pl_120, N.pos, ref S[633]), ref S[634]) - J.Xn(p_121, ref S[635]));
double dz_124 = (J.Zn(J.Get(pl_120, N.pos, ref S[636]), ref S[637]) - J.Zn(p_121, ref S[638]));
double d_125 = (J.T(out double t50, Lib.Hypot(dx_123, dz_124)) ? t50 : 1d);
double out_126 = Lib.Hypot((J.Xn(J.Get(pl_120, N.pos, ref S[639]), ref S[640]) - J.Xn(b_122, ref S[641])), (J.Zn(J.Get(pl_120, N.pos, ref S[642]), ref S[643]) - J.Zn(b_122, ref S[644])));
bool on_127 = ((out_126 < (M_world.ARENA_R_83 + 3d)) && (J.Yn(J.Get(pl_120, N.pos, ref S[648]), ref S[649]) > (J.Yn(b_122, ref S[650]) - 4d)));
bool awake_128 = (on_127 && !J.T(J.Get(G_119, N.peace, ref S[651])));
double soak_129 = J.Gn(self, N.soak, ref S[652]);
_ = J.M(J.Get(self, N.vel, ref S[653]), N.set, ref S[654], 0d, 0d, 0d);
_ = J.Set(self, N.air, ref S[655], false);
_ = J.Set(self, N.stun, ref S[656], 0d);
Val to_130(double x_134, double y_135, double z_136, double k_137) { _ = J.Set(p_121, N.x, ref S[659], (J.Xn(p_121, ref S[657]) + ((x_134 - J.Xn(p_121, ref S[658])) * Lib.Min(1d, (J.N(dt_118) * k_137)))));
_ = J.Set(p_121, N.y, ref S[662], (J.Yn(p_121, ref S[660]) + ((y_135 - J.Yn(p_121, ref S[661])) * Lib.Min(1d, (J.N(dt_118) * k_137)))));
_ = J.Set(p_121, N.z, ref S[665], (J.Zn(p_121, ref S[663]) + ((z_136 - J.Zn(p_121, ref S[664])) * Lib.Min(1d, (J.N(dt_118) * k_137)))));
return default(Val);
}
double spin_131 = Lib.Atan2(dx_123, dz_124);
double size_132 = 1d;
if (J.Eq(J.Get(self, N.state, ref S[666]), (Val)("sleep"))) { if ((!on_127 && !J.T(J.Get(G_119, N.peace, ref S[667])))) { _ = J.M(self, N.hunt, ref S[668], dt_118, pl_120);
} else { if (J.T(J.Get(self, N.shadow, ref S[669]))) { _ = J.Set(J.Get(self, N.shadow, ref S[671]), N.visible, ref S[672], false);
}
_ = to_130(J.Xn(b_122, ref S[673]), (J.Yn(b_122, ref S[674]) + 7d), J.Zn(b_122, ref S[675]), 2d);
}
if (((awake_128 && J.T(J.Get(pl_120, N.grounded, ref S[676]))) && !J.Eq(J.Get(G_119, N.mode, ref S[677]), (Val)("title")))) { _ = J.Set(self, N.state, ref S[678], "fight");
_ = J.M(G_119, N.onHushWakes, ref S[679], J.Get(self, N.phase, ref S[680]));
_ = J.M(self, N.enter, ref S[681]);
}
} else if (J.Eq(J.Get(self, N.phase, ref S[682]), (Val)(0d))) { _ = to_130((J.Xn(b_122, ref S[683]) + (Lib.Cos((J.N(J.Get(self, N.t, ref S[684])) * 0.4d)) * 4d)), ((J.Yn(b_122, ref S[685]) + 9.5d) + (Lib.Sin((J.N(J.Get(self, N.t, ref S[686])) * 1.3d)) * 0.5d)), (J.Zn(b_122, ref S[687]) + (Lib.Sin((J.N(J.Get(self, N.t, ref S[688])) * 0.4d)) * 4d)), 2d);
_ = J.M(self, N.shoot, ref S[689], dt_118, awake_128, (2.4d - (J.Gn(self, N.hits, ref S[690]) * 0.6d)), 12d);
if ((J.Set(self, N.ringT, ref S[694], (J.N(J.Get(self, N.ringT, ref S[693])) - J.N(dt_118))) <= 0d)) { _ = J.Set(self, N.ringT, ref S[696], (6d - J.Gn(self, N.hits, ref S[695])));
_ = J.M(self, N.ringOut, ref S[697]);
}
if ((((((J.Yn(J.Get(pl_120, N.vel, ref S[700]), ref S[701]) < 1d) && (d_125 < 3.7d)) && (J.Yn(J.Get(pl_120, N.pos, ref S[705]), ref S[706]) > (J.Yn(p_121, ref S[707]) + 0.4d))) && (J.Yn(J.Get(pl_120, N.pos, ref S[711]), ref S[712]) < (J.Yn(p_121, ref S[713]) + 4d))) && (J.Gn(self, N.hitT, ref S[715]) < 0.1d))) { _ = J.Set(pl_120, N.pound, ref S[716], 0d);
_ = J.M(J.Get(pl_120, N.vel, ref S[717]), N.set, ref S[718], ((dx_123 / d_125) * 7d), 17d, ((dz_124 / d_125) * 7d));
_ = J.Set(pl_120, N.launched, ref S[719], true);
_ = J.Set(pl_120, N.gliding, ref S[720], false);
_ = J.M(self, N.hurtIt, ref S[721]);
}
} else if (J.Eq(J.Get(self, N.phase, ref S[722]), (Val)(1d))) { double fl_138 = M_world.groundAt_144(J.Xn(p_121, ref S[723]), J.Zn(p_121, ref S[724]), (J.Yn(b_122, ref S[725]) + 4d));
double y_139 = (((fl_138 > (-100000000d)) ? fl_138 : J.Yn(b_122, ref S[726])) + 2.2d);
_ = J.Set(self, N.mt, ref S[728], (J.Gn(self, N.mt, ref S[727]) - J.N(dt_118)));
if ((J.N(J.Get(self, N.frozen, ref S[730])) > 0d)) { _ = J.Set(p_121, N.y, ref S[733], (J.Yn(p_121, ref S[731]) + ((y_139 - J.Yn(p_121, ref S[732])) * Lib.Min(1d, (J.N(dt_118) * 9d)))));
if ((J.Set(self, N.frozen, ref S[737], (J.N(J.Get(self, N.frozen, ref S[736])) - J.N(dt_118))) <= 0d)) { _ = J.Set(J.Get(self, N.ice, ref S[739]), N.visible, ref S[740], false);
_ = J.Set(self, N.mode, ref S[741], "stalk");
_ = J.Set(self, N.mt, ref S[742], 1.2d);
_ = M_audio.sfx_20((Val)("ice"), default(Val));
}
_ = (spin_131 = J.Yn(J.Get(J.Get(self, N.obj, ref S[743]), N.rotation, ref S[744]), ref S[745]));
} else { if ((J.Gn(self, N.wary, ref S[747]) > 0d)) { _ = J.Set(self, N.soak, ref S[748], 0d);
}
double slow_140 = ((J.Gn(self, N.soak, ref S[750]) > 0d) ? 0.5d : 1d);
_ = J.Set(self, N.soak, ref S[752], Lib.Max(0d, (J.Gn(self, N.soak, ref S[751]) - J.N(dt_118))));
double sp_141 = 0d;
if (J.Eq(J.Get(self, N.mode, ref S[753]), (Val)("stalk"))) { _ = (sp_141 = 5.5d);
_ = J.Set(self, N.dir, ref S[754], J.O(L20, (dx_123 / d_125), (dz_124 / d_125)));
if ((J.Gn(self, N.mt, ref S[756]) <= 0d)) { _ = J.Set(self, N.mode, ref S[757], "tell");
_ = J.Set(self, N.mt, ref S[758], 0.85d);
_ = M_audio.sfx_20((Val)("growl"), 0.8d);
}
} else if (J.Eq(J.Get(self, N.mode, ref S[759]), (Val)("tell"))) { _ = (size_132 = (1.12d + (Lib.Sin((J.N(J.Get(self, N.t, ref S[760])) * 40d)) * 0.05d)));
if ((J.Gn(self, N.mt, ref S[762]) > 0.18d)) { _ = J.Set(self, N.dir, ref S[763], J.O(L20, (dx_123 / d_125), (dz_124 / d_125)));
}
if ((J.Gn(self, N.mt, ref S[765]) <= 0d)) { _ = J.Set(self, N.mode, ref S[766], "charge");
_ = J.Set(self, N.mt, ref S[767], 1.5d);
_ = M_audio.sfx_20((Val)("dodge"), default(Val));
_ = J.M(G_119, N.shake, ref S[768], 0.2d);
}
} else if (J.Eq(J.Get(self, N.mode, ref S[769]), (Val)("charge"))) { _ = (sp_141 = 25d);
if ((Lib.Random() < (J.N(dt_118) * 50d))) { _ = M_fx.spawn_19(J.M(v_24, N.set, ref S[770], J.X(p_121, ref S[771]), (J.Yn(p_121, ref S[772]) - 1.6d), J.Z(p_121, ref S[773])), J.O(L9, 0d, 2d, 0d), J.O(L21, 9067760d, 0.5d, 0.8d));
}
Val c_144 = J.M(J.Get(G_119, N.arenaCover, ref S[774]), N.find, ref S[775], J.F1((_34, q_145) => (Val)((Lib.Hypot(((J.Xn(p_121, ref S[785]) + J.Xn(J.Get(self, N.dir, ref S[786]), ref S[787])) - J.Xn(q_145, ref S[788])), ((J.Zn(p_121, ref S[789]) + J.Zn(J.Get(self, N.dir, ref S[790]), ref S[791])) - J.Zn(q_145, ref S[792]))) < (J.Gn(q_145, N.r, ref S[793]) + 2d)))));
if ((J.T(c_144) || (J.Gn(self, N.mt, ref S[795]) <= 0d))) { _ = J.Set(self, N.wary, ref S[797], Lib.Max(0d, ((J.T(out double t53, J.Gn(self, N.wary, ref S[796])) ? t53 : 0d) - 1d)));
_ = J.Set(self, N.mode, ref S[798], "rest");
_ = J.Set(self, N.mt, ref S[800], (J.T(J.Get(self, N.wary, ref S[799])) ? 0.25d : (J.T(c_144) ? 2.6d : 1d)));
if (J.T(c_144)) { _ = M_audio.sfx_20((Val)("thud"), default(Val));
_ = J.M(G_119, N.shake, ref S[801], 0.5d);
_ = J.Set(self, N.hitT, ref S[802], 0.2d);
}
}
} else if ((J.Gn(self, N.mt, ref S[804]) <= 0d)) { _ = J.Set(self, N.mode, ref S[805], "stalk");
_ = J.Set(self, N.mt, ref S[808], (J.T(J.Get(self, N.wary, ref S[806])) ? 0.2d : (1.8d - (J.Gn(self, N.hits, ref S[807]) * 0.4d))));
}



double nx_142 = (J.Xn(p_121, ref S[809]) + (((J.N((J.T(out Val t54, (J.NN(out Val t55, J.Get(self, N.dir, ref S[810])) ? J.X(t55, ref S[811]) : default(Val))) ? t54 : (Val)(0d))) * sp_141) * slow_140) * J.N(dt_118)));
double nz_143 = (J.Zn(p_121, ref S[812]) + (((J.N((J.T(out Val t56, (J.NN(out Val t57, J.Get(self, N.dir, ref S[813])) ? J.Z(t57, ref S[814]) : default(Val))) ? t56 : (Val)(0d))) * sp_141) * slow_140) * J.N(dt_118)));
if ((Lib.Hypot((nx_142 - J.Xn(b_122, ref S[817])), (nz_143 - J.Zn(b_122, ref S[818]))) < (M_world.ARENA_R_83 - 3d))) { _ = J.Set(p_121, N.x, ref S[819], nx_142);
_ = J.Set(p_121, N.z, ref S[820], nz_143);
} else if (J.Eq(J.Get(self, N.mode, ref S[821]), (Val)("charge"))) { _ = J.Set(self, N.wary, ref S[823], Lib.Max(0d, ((J.T(out double t58, J.Gn(self, N.wary, ref S[822])) ? t58 : 0d) - 1d)));
_ = J.Set(self, N.mode, ref S[824], "rest");
_ = J.Set(self, N.mt, ref S[826], (J.T(J.Get(self, N.wary, ref S[825])) ? 0.25d : 1d));
}

_ = J.Set(p_121, N.y, ref S[831], (J.Yn(p_121, ref S[827]) + (((y_139 + (J.Eq(J.Get(self, N.mode, ref S[828]), (Val)("stalk")) ? (Math.Abs(Lib.Sin((J.N(J.Get(self, N.t, ref S[829])) * 7d))) * 0.4d) : 0d)) - J.Yn(p_121, ref S[830])) * Lib.Min(1d, (J.N(dt_118) * 9d)))));
if ((((awake_128 && !J.Eq(J.Get(self, N.mode, ref S[832]), (Val)("rest"))) && (d_125 < 3d)) && (Math.Abs(((J.Yn(J.Get(pl_120, N.pos, ref S[836]), ref S[837]) - J.Yn(p_121, ref S[838])) + 1d)) < 2.8d))) { _ = J.M(pl_120, N.hurt, ref S[839], p_121, G_119);
}
if (((soak_129 > 0d) && (Lib.Random() < (J.N(dt_118) * 20d)))) { _ = M_fx.spawn_19(J.M(v_24, N.set, ref S[840], (J.Xn(p_121, ref S[841]) + ((Lib.Random() - 0.5d) * 4d)), (J.Yn(p_121, ref S[842]) + 1d), (J.Zn(p_121, ref S[843]) + ((Lib.Random() - 0.5d) * 4d))), J.O(L9, 0d, (-1d), 0d), J.O(L10, 9425151d, 0.5d, 0.4d, 9d));
}
}
} else if (J.Eq(J.Get(self, N.phase, ref S[844]), (Val)(2d))) { _ = to_130(J.Xn(b_122, ref S[845]), ((J.Yn(b_122, ref S[846]) + 21d) + (Lib.Sin(J.N(J.Get(self, N.t, ref S[847]))) * 0.7d)), J.Zn(b_122, ref S[848]), 2d);
_ = J.M(self, N.shoot, ref S[849], dt_118, (awake_128 && !J.T(J.Get(J.Get(G_119, N.peal, ref S[850]), N.zip, ref S[851]))), 3.2d, 14d);
if (((J.Set(self, N.ringT, ref S[855], (J.N(J.Get(self, N.ringT, ref S[854])) - J.N(dt_118))) <= 0d) && J.T(J.Get(pl_120, N.grounded, ref S[856])))) { _ = J.Set(self, N.ringT, ref S[857], 6d);
_ = J.M(self, N.ringOut, ref S[858]);
}
} else { _ = J.Set(self, N.nightT, ref S[860], J.Add(J.Get(self, N.nightT, ref S[859]), dt_118));
_ = (size_132 = 1.75d);
double y_146 = (J.Yn(b_122, ref S[861]) + 3.6d);
double sp_147 = Lib.Min(5.6d, (1d + (J.N(J.Get(self, N.nightT, ref S[862])) * 0.2d)));
Val g_148 = J.Get(self, N.last, ref S[863]);
Val big_149 = J.Get(g_148, N.comet, ref S[864]);
if ((J.N(J.Get(self, N.nightT, ref S[866])) > 3d)) { double s_150 = (J.T(big_149) ? (-3d) : sp_147);
double nx_151 = (J.Xn(p_121, ref S[867]) + (((dx_123 / d_125) * s_150) * J.N(dt_118)));
double nz_152 = (J.Zn(p_121, ref S[868]) + (((dz_124 / d_125) * s_150) * J.N(dt_118)));
if ((Lib.Hypot((nx_151 - J.Xn(b_122, ref S[871])), (nz_152 - J.Zn(b_122, ref S[872]))) < (M_world.ARENA_R_83 - 4d))) { _ = J.Set(p_121, N.x, ref S[873], nx_151);
_ = J.Set(p_121, N.z, ref S[874], nz_152);
}
}
_ = J.Set(p_121, N.y, ref S[877], (J.Yn(p_121, ref S[875]) + ((y_146 - J.Yn(p_121, ref S[876])) * Lib.Min(1d, (J.N(dt_118) * 3d)))));
if (J.T(big_149)) { _ = (size_132 = (1.45d + (Lib.Sin((J.N(J.Get(self, N.t, ref S[878])) * 34d)) * 0.04d)));
}
if ((J.N(J.Get(self, N.nightT, ref S[880])) > 6d)) { _ = J.M(self, N.shoot, ref S[881], dt_118, (awake_128 && !J.T(big_149)), 4.2d, 11d);
}
if ((((J.N(J.Get(self, N.nightT, ref S[883])) > 4d) && (J.Set(self, N.addT, ref S[887], (J.Gn(self, N.addT, ref S[886]) - J.N(dt_118))) <= 0d)) && awake_128)) { _ = J.Set(self, N.addT, ref S[888], 14d);
_ = J.M(self, N.adds, ref S[889]);
}
if (((d_125 < 4.6d) && (Math.Abs(((J.Yn(J.Get(pl_120, N.pos, ref S[893]), ref S[894]) - J.Yn(p_121, ref S[895])) + 2.5d)) < 5.5d))) { if (J.T(big_149)) { _ = J.M(self, N.hurtIt, ref S[896]);
return default(Val);
}
if ((awake_128 && (J.N(J.Get(self, N.nightT, ref S[898])) > 3d))) { _ = J.M(pl_120, N.hurt, ref S[899], p_121, G_119);
}
}
}



if (!J.Eq(J.Get(self, N.phase, ref S[900]), (Val)(1d))) { _ = J.Set(self, N.soak, ref S[901], 0d);
}
if (((J.Eq(J.Get(self, N.state, ref S[902]), (Val)("fight")) && (J.Yn(J.Get(pl_120, N.pos, ref S[906]), ref S[907]) < (J.Yn(b_122, ref S[908]) - 7d))) && !J.T(J.Get(G_119, N.peace, ref S[909])))) { double k_153 = ((M_world.ARENA_R_83 - 6d) / (J.T(out double t61, out_126) ? t61 : 1d));
_ = J.M(pl_120, N.teleport, ref S[910], J.M(J.M(v_24, N.set, ref S[911], (J.Xn(b_122, ref S[912]) + ((J.Xn(J.Get(pl_120, N.pos, ref S[913]), ref S[914]) - J.Xn(b_122, ref S[915])) * k_153)), (J.Yn(b_122, ref S[916]) + 2d), (J.Zn(b_122, ref S[917]) + ((J.Zn(J.Get(pl_120, N.pos, ref S[918]), ref S[919]) - J.Zn(b_122, ref S[920])) * k_153))), N.clone, ref S[921]), J.Get(pl_120, N.yaw, ref S[922]));
_ = J.Set(pl_120, N.iframes, ref S[923], 0d);
_ = J.M(pl_120, N.hurt, ref S[924], p_121, G_119);
_ = J.M(J.Get(pl_120, N.vel, ref S[925]), N.set, ref S[926], 0d, 6d, 0d);
_ = J.M(J.Get(G_119, N.ui, ref S[927]), N.hint, ref S[928], "The wisps catch you.", 3d);
_ = M_audio.sfx_20((Val)("wisp"), default(Val));
}
_ = J.Set(self, N.size, ref S[931], J.Add(J.Get(self, N.size, ref S[929]), (Val)(((size_132 - J.N(J.Get(self, N.size, ref S[930]))) * Lib.Min(1d, (J.N(dt_118) * 6d))))));
_ = J.M(J.Get(J.Get(self, N.obj, ref S[932]), N.scale, ref S[933]), N.setScalar, ref S[934], J.Get(self, N.size, ref S[935]));
_ = J.Set(J.Get(J.Get(self, N.core, ref S[940]), N.position, ref S[941]), N.y, ref S[942], (J.Eq(J.Get(self, N.phase, ref S[938]), (Val)(0d)) ? 2.25d : (J.Eq(J.Get(self, N.phase, ref S[939]), (Val)(2d)) ? (-2.2d) : 0d)));
_ = J.Set(J.Get(self, N.core, ref S[948]), N.visible, ref S[949], ((J.Eq(J.Get(self, N.phase, ref S[944]), (Val)(0d)) || J.Eq(J.Get(self, N.phase, ref S[945]), (Val)(2d))) || (J.Gn(self, N.hitT, ref S[947]) > 0d)));
_ = J.M(J.Get(J.Get(self, N.core, ref S[950]), N.scale, ref S[951]), N.setScalar, ref S[952], (0.75d + (Lib.Sin((J.N(J.Get(self, N.t, ref S[953])) * 6d)) * 0.08d)));
_ = J.Set(J.Get(self, N.body, ref S[958]), N.visible, ref S[959], !((J.Gn(self, N.hitT, ref S[956]) > 0.1d) && J.T((Math.Floor((J.N(J.Get(self, N.t, ref S[957])) * 24d)) % 2d))));
Val L_133 = J.Get(J.Get(self, N.sky, ref S[960]), N.great, ref S[961]);
_ = J.Set(L_133, N.ring, ref S[963], Lib.Max(0d, (J.N(J.Get(L_133, N.ring, ref S[962])) - J.N(dt_118))));
_ = J.M(J.Get(J.Get(self, N.obj, ref S[964]), N.position, ref S[965]), N.copy, ref S[966], p_121);
_ = J.Set(J.Get(J.Get(self, N.obj, ref S[969]), N.rotation, ref S[970]), N.y, ref S[971], spin_131);
_ = J.Set(J.Get(J.Get(self, N.body, ref S[979]), N.rotation, ref S[980]), N.x, ref S[981], ((J.Eq(J.Get(self, N.mode, ref S[974]), (Val)("charge")) && J.Eq(J.Get(self, N.phase, ref S[975]), (Val)(1d))) ? (J.Xn(J.Get(J.Get(self, N.body, ref S[976]), N.rotation, ref S[977]), ref S[978]) + (J.N(dt_118) * 14d)) : 0d));
_ = J.M(J.Get(J.Get(J.Get(self, N.body, ref S[982]), N.material, ref S[983]), N.emissive, ref S[984]), N.setHex, ref S[985], ((J.Gn(self, N.hitT, ref S[987]) > 0d) ? 9071312d : ((soak_129 > 0d) ? 1854080d : ((J.Eq(J.Get(self, N.mode, ref S[988]), (Val)("tell")) && J.Eq(J.Get(self, N.phase, ref S[989]), (Val)(1d))) ? 6957664d : 1379368d))));
_ = J.M(J.Get(self, N.last, ref S[990]), N.update, ref S[991], dt_118);
_ = J.M(self, N.shots, ref S[992], dt_118);
return default(Val);
}
public static Val Hush_31_adds(Val self) { Val G_154 = J.Get(self, N.G, ref S[993]);
double n_155 = J.Len(J.M(J.Get(G_154, N.gloomlings, ref S[994]), N.filter, ref S[995], J.F1((_36, g_156) => (J.T(out Val t68, J.Get(g_156, N.add, ref S[996])) ? (Val)(!J.T(J.Get(g_156, N.dead, ref S[997]))) : t68))));
if ((n_155 > 3d)) { return default(Val);
}
{ Arr t69 = (kept166 ??= J.It(J.A((-1d), 1d))); for (int it69 = 0; it69 < t69.n; it69++) { Val s_157 = t69.a[it69];
{ Val q_158 = M_world.P_147((Val)("arena"), (J.N(s_157) * 9d), (7d * J.N(s_157)), 0d);
Val a_159 = ((Lib.Random() < 0.25d) ? J.New((Val)M_entities.Gloomwing_81, q_158, J.Get(self, N.scene, ref S[998]), "hush") : J.New((Val)M_entities.Gloomling_69, q_158, J.Get(self, N.scene, ref S[999]), "hush"));
_ = J.Set(a_159, N.add, ref S[1000], true);
_ = J.Set(a_159, N.reward, ref S[1001], 2d);
_ = J.Set(a_159, N.need, ref S[1002], 12d);
_ = J.Set(a_159, N.lights, ref S[1003], J.A());
_ = J.M(J.Get(J.Get(self, N.last, ref S[1004]), N.foes, ref S[1005]), N.push, ref S[1006], a_159);
_ = J.M(J.Get(G_154, N.gloomlings, ref S[1007]), N.push, ref S[1008], a_159);
_ = M_fx.burst_22(J.M(J.M(J.Get(a_159, N.pos, ref S[1009]), N.clone, ref S[1010]), N.setY, ref S[1011], (J.Yn(J.Get(a_159, N.pos, ref S[1012]), ref S[1013]) + 1d)), J.O(L16, 16d, 6967216d, 4d, 0.6d, 0.5d));
} } }
return default(Val);
}
public static Val Hush_31_shoot(Val self, Val dt_160, Val ok_161, Val every_162, Val sp_163) { if (((J.Set(self, N.orbT, ref S[1017], (J.N(J.Get(self, N.orbT, ref S[1016])) - J.N(dt_160))) <= 0d) && J.T(ok_161))) { _ = J.Set(self, N.orbT, ref S[1018], every_162);
_ = J.M(self, N.orb, ref S[1019], sp_163);
}
return default(Val);
}
public static Val Hush_31_shots(Val self, Val dt_164) { Val G_165 = J.Get(self, N.G, ref S[1020]);
Val pl_166 = J.Get(G_165, N.player, ref S[1021]);
Val b_167 = J.Get(self, N.@base, ref S[1022]);
{ double i_168 = (J.Len(J.Get(self, N.orbs, ref S[1023])) - 1d);
for (; (i_168 >= 0d); i_168--) { { Val o_169 = default(Val);
o_169 = J.At(J.Get(self, N.orbs, ref S[1024]), i_168);
_ = J.Set(o_169, N.life, ref S[1026], (J.Gn(o_169, N.life, ref S[1025]) - J.N(dt_164)));
_ = J.M(J.Get(o_169, N.pos, ref S[1027]), N.addScaledVector, ref S[1028], J.Get(o_169, N.vel, ref S[1029]), dt_164);
_ = J.M(J.Get(J.Get(o_169, N.mesh, ref S[1030]), N.position, ref S[1031]), N.copy, ref S[1032], J.Get(o_169, N.pos, ref S[1033]));
if ((Lib.Random() < (J.N(dt_164) * 30d))) { _ = M_fx.spawn_19(J.Get(o_169, N.pos, ref S[1034]), J.O(L9, 0d, 0.5d, 0d), J.O(L21, 9067760d, 0.4d, 0.4d));
}
bool hitP_170 = (!J.T(J.Get(G_165, N.peace, ref S[1035])) && (J.N(J.M(J.Get(o_169, N.pos, ref S[1045]), N.distanceTo, ref S[1046], J.M(v_24, N.set, ref S[1047], J.X(J.Get(pl_166, N.pos, ref S[1048]), ref S[1049]), (J.Yn(J.Get(pl_166, N.pos, ref S[1050]), ref S[1051]) + 1d), J.Z(J.Get(pl_166, N.pos, ref S[1052]), ref S[1053])))) < 1.35d));
if (hitP_170) { _ = J.M(pl_166, N.hurt, ref S[1054], J.Get(o_169, N.pos, ref S[1055]), G_165);
}
Val blocked_171 = J.M(J.Get(G_165, N.platforms, ref S[1056]), N.some, ref S[1057], J.F1((_39, c_172) => (J.T(out Val t70, (J.T(out Val t71, (J.T(out Val t72, (J.T(out Val t73, J.Get(c_172, N.solid, ref S[1058])) ? (Val)(!J.Eq(J.Get(c_172, N.@base, ref S[1059]), default(Val))) : t73)) ? (Val)((J.Yn(J.Get(o_169, N.pos, ref S[1063]), ref S[1064]) < J.N(J.Add(J.Get(c_172, N.top, ref S[1065]), (Val)(0.3d))))) : t72)) ? (Val)((J.Yn(J.Get(o_169, N.pos, ref S[1069]), ref S[1070]) > (J.N(J.Get(c_172, N.@base, ref S[1071])) - 0.5d))) : t71)) ? (Val)(((Math.Pow((J.Xn(J.Get(o_169, N.pos, ref S[1079]), ref S[1080]) - J.Xn(c_172, ref S[1081])), 2d) + Math.Pow((J.Zn(J.Get(o_169, N.pos, ref S[1082]), ref S[1083]) - J.Zn(c_172, ref S[1084])), 2d)) < Math.Pow((J.Gn(c_172, N.r, ref S[1085]) + 0.3d), 2d))) : t70)));
if ((((hitP_170 || J.T(blocked_171)) || (J.Gn(o_169, N.life, ref S[1087]) <= 0d)) || (J.Yn(J.Get(o_169, N.pos, ref S[1096]), ref S[1097]) < (M_world.groundAt_144(J.Xn(J.Get(o_169, N.pos, ref S[1098]), ref S[1099]), J.Zn(J.Get(o_169, N.pos, ref S[1100]), ref S[1101]), (J.Yn(J.Get(o_169, N.pos, ref S[1102]), ref S[1103]) + 2d)) + 0.2d)))) { _ = M_fx.burst_22(J.Get(o_169, N.pos, ref S[1104]), J.O(L16, 14d, 9067760d, 5d, 0.5d, 0.45d));
_ = J.M(J.Get(self, N.scene, ref S[1105]), N.remove, ref S[1106], J.Get(o_169, N.mesh, ref S[1107]));
_ = J.M(J.Get(self, N.orbs, ref S[1108]), N.splice, ref S[1109], i_168, 1d);
}
} } }
{ double i_173 = (J.Len(J.Get(self, N.rings, ref S[1110])) - 1d);
for (; (i_173 >= 0d); i_173--) { { Val r_174 = J.At(J.Get(self, N.rings, ref S[1111]), i_173);
_ = J.Set(r_174, N.r, ref S[1113], (J.Gn(r_174, N.r, ref S[1112]) + (9d * J.N(dt_164))));
_ = J.M(J.Get(J.Get(r_174, N.mesh, ref S[1114]), N.scale, ref S[1115]), N.set, ref S[1116], J.Get(r_174, N.r, ref S[1117]), J.Get(r_174, N.r, ref S[1118]), 6d);
if (((((!J.T(J.Get(G_165, N.peace, ref S[1119])) && !J.T(J.Get(r_174, N.hit, ref S[1120]))) && (Math.Abs((Lib.Hypot((J.Xn(J.Get(pl_166, N.pos, ref S[1128]), ref S[1129]) - J.Xn(r_174, ref S[1130])), (J.Zn(J.Get(pl_166, N.pos, ref S[1131]), ref S[1132]) - J.Zn(r_174, ref S[1133]))) - J.Gn(r_174, N.r, ref S[1134]))) < 0.8d)) && (J.Yn(J.Get(pl_166, N.pos, ref S[1138]), ref S[1139]) < (J.Yn(b_167, ref S[1140]) + 1.1d))) && (Math.Abs((J.Yn(J.Get(pl_166, N.pos, ref S[1144]), ref S[1145]) - J.Yn(b_167, ref S[1146]))) < 3d))) { _ = J.Set(r_174, N.hit, ref S[1147], true);
_ = J.M(pl_166, N.hurt, ref S[1148], b_167, G_165);
}
if ((J.Gn(r_174, N.r, ref S[1150]) > (M_world.ARENA_R_83 + 4d))) { _ = J.M(J.Get(self, N.scene, ref S[1151]), N.remove, ref S[1152], J.Get(r_174, N.mesh, ref S[1153]));
_ = J.M(J.Get(self, N.rings, ref S[1154]), N.splice, ref S[1155], i_173, 1d);
}
} } }
return default(Val);
}
}
}
