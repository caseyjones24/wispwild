// Written by unity/tools/translate from src/hush.js. Do not edit: change the browser game and run the tool again.
#pragma warning disable
using System;
using Unity.IL2CPP.CompilerServices;

namespace Wisp.Js {
[Il2CppSetOption(Option.NullChecks, false), Il2CppSetOption(Option.ArrayBoundsChecks, false)]
public static class M_hush {
static readonly Site[] S = new Site[1185];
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
static Arr kept166;
static Arr kept167;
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
Hush_31.Setup((Val)M_entities.Gloomling_79);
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
Val pos_33 = M_world.P_148((Val)("arena"), 0d, 0d, 0d);
_ = M_entities.Gloomling_79_ctor(self, pos_33, J.Get(G_32, N.scene, ref S[0]), "hush");
_ = J.Set(self, N.G, ref S[1], G_32);
_ = J.Set(self, N.scene, ref S[3], J.Get(G_32, N.scene, ref S[2]));
_ = J.Set(self, N.@base, ref S[5], J.M(pos_33, N.clone, ref S[4]));
_ = J.Set(self, N.boss, ref S[6], true);
_ = J.Set(self, N.fearless, ref S[7], true);
_ = J.Set(self, N.girth, ref S[8], 2.6d);
_ = J.Set(self, N.maxHp, ref S[10], J.Set(self, N.hp, ref S[9], 8d));
_ = J.Set(self, N.state, ref S[11], "sleep");
_ = J.Set(self, N.phase, ref S[12], 0d);
_ = J.Set(self, N.hits, ref S[13], 0d);
_ = J.Set(self, N.mode, ref S[14], "stalk");
_ = J.Set(self, N.mt, ref S[15], 2d);
_ = J.Set(self, N.orbT, ref S[16], 2d);
_ = J.Set(self, N.ringT, ref S[17], 5d);
_ = J.Set(self, N.addT, ref S[18], 6d);
_ = J.Set(self, N.orbs, ref S[19], J.A());
_ = J.Set(self, N.rings, ref S[20], J.A());
_ = J.Set(self, N.size, ref S[21], 1d);
_ = J.Set(self, N.sq, ref S[22], 1d);
_ = J.Set(self, N.safeT, ref S[23], 0d);
_ = J.Set(J.Tmp(out Val t1, J.Get(self, N.pos, ref S[24])), N.y, ref S[26], (J.Yn(t1, ref S[25]) + 7d));
_ = J.M(J.Get(J.Get(self, N.ice, ref S[27]), N.scale, ref S[28]), N.setScalar, ref S[29], 3.6d);
_ = J.Set(J.Get(J.Get(self, N.ice, ref S[32]), N.position, ref S[33]), N.y, ref S[34], 0d);
_ = J.Set(self, N.stacks, ref S[42], J.M(J.A(0.5d, 2.6d, 4.7d), N.map, ref S[35], J.F1((_2, a_38) => { Val q_39 = J.M(J.Get(G_32, N.hot, ref S[36]), N.stack, ref S[37], M_world.P_148((Val)("arena"), (Lib.Cos(J.N(a_38)) * 9.5d), (Lib.Sin(J.N(a_38)) * 9.5d), 0d), "l", 27d, true);
_ = J.Set(q_39, N.lv, ref S[38], "hush");
_ = J.Set(q_39, N.pf, ref S[41], J.At(J.Get(G_32, N.platforms, ref S[39]), (J.Len(J.Get(G_32, N.platforms, ref S[40])) - 1d)));
return q_39;
})));
mat_34 = M_shaders.patchLit_16((Val)new Three.MeshLambertMaterial(J.O(L0, true, Three.DoubleSide)));
Val h_35 = M_world.P_148((Val)("hush"), 0d, 0d, 0d);
Val ring_36(double n_40, double r_41, double a0_42, double a1_43, double y0_44, double y1_45, Val c_46) => Lib.Array_from(J.O(L1, n_40), J.F2((_4, __47, i_48) => { double a_49 = (((a0_42 + (((a1_43 - a0_42) * J.N(i_48)) / (n_40 - 1d))) * Math.PI) / 180d);
return M_peal.makeBell_24(J.Get(G_32, N.scene, ref S[43]), mat_34, (Val)new Three.Vector3((J.Xn(c_46, ref S[44]) + (Lib.Cos(a_49) * r_41)), (y0_44 + (((y1_45 - y0_44) * J.N(i_48)) / (n_40 - 1d))), (J.Zn(c_46, ref S[45]) + (Lib.Sin(a_49) * r_41))), i_48, (Val)(""), (Val)(0d));
}));
_ = J.Set(self, N.climb, ref S[49], J.O(L2, ring_36(7d, 35d, 196d, 330d, (J.Yn(h_35, ref S[46]) + 9d), (J.Yn(J.Get(self, N.@base, ref S[47]), ref S[48]) + 7d), h_35), Val.Null));
_ = J.Set(self, N.sky, ref S[57], J.O(L3, ring_36(10d, 19d, 0d, (360d * 0.9d), (J.Yn(J.Get(self, N.@base, ref S[50]), ref S[51]) + 8d), (J.Yn(J.Get(self, N.@base, ref S[52]), ref S[53]) + 17d), J.Get(self, N.@base, ref S[54])), J.O(L4, true, J.Get(self, N.pos, ref S[55]), 0d), J.F1((_5, n_50) => J.M(self, N.rung, ref S[56], n_50))));
{ Arr t3 = J.It(J.Get(J.Get(self, N.sky, ref S[58]), N.bells, ref S[59])); for (int it3 = 0; it3 < t3.n; it3++) { Val b_51 = t3.a[it3];
{ _ = J.Set(J.Get(b_51, N.obj, ref S[61]), N.visible, ref S[62], false);
} } }
Val lights_37 = J.A();
{ double i_52 = 0d;
for (; (i_52 < 100d); i_52++) { { double a_53 = (i_52 * 2.39996d);
double r_54 = (5d + (Math.Sqrt((i_52 / 100d)) * (M_world.ARENA_R_83 - 7d)));
double x_55 = (J.Xn(J.Get(self, N.@base, ref S[63]), ref S[64]) + (Lib.Cos(a_53) * r_54));
double z_56 = (J.Zn(J.Get(self, N.@base, ref S[65]), ref S[66]) + (Lib.Sin(a_53) * r_54));
_ = J.M(lights_37, N.push, ref S[67], J.O(L5, (Val)new Three.Vector3(x_55, (M_world.groundAt_145(x_55, z_56, (J.Yn(J.Get(self, N.@base, ref S[68]), ref S[69]) + 3d)) + 1.1d), z_56), J.At(SENT_30, (i_52 % 5d))));
} } }
_ = J.Set(self, N.last, ref S[72], J.New((Val)M_glim.Glim_20, G_32, J.O(L6, "hush", J.M(J.Get(self, N.@base, ref S[70]), N.clone, ref S[71]), LIGHTS_29, lights_37)));
return default(Val);
}
public static Val Hush_31_hunt(Val self, Val dt_57, Val pl_58) { Val G_59 = J.Get(self, N.G, ref S[73]);
Val h_60 = (J.T(out Val t5, J.Get(self, N.hn, ref S[74])) ? t5 : (Val)J.Set(self, N.hn, ref S[75], J.O(L7, 9d, "prowl", (Val)new Three.Vector3(), 0d, false)));
Val p_61 = J.Get(self, N.pos, ref S[76]);
Val c_62 = J.Get(self, N.@base, ref S[77]);
Val q_63 = J.Get(pl_58, N.pos, ref S[78]);
if (!J.T(J.Get(self, N.shadow, ref S[79]))) { _ = J.Set(self, N.shadow, ref S[81], (Val)new Three.Mesh(J.M((Val)new Three.CircleGeometry(1d, 30d), N.rotateX, ref S[80], ((-Math.PI) / 2d)), (Val)new Three.MeshBasicMaterial(J.O(L8, 6957776d, true, 0.5d, false, true, (-4d), (-4d)))));
_ = J.Set(J.Get(J.Get(self, N.shadow, ref S[84]), N.userData, ref S[85]), N.level, ref S[86], "hush");
_ = J.Set(J.Get(J.Get(self, N.shadow, ref S[89]), N.userData, ref S[90]), N.crisp, ref S[91], true);
_ = J.M(J.Get(self, N.scene, ref S[92]), N.add, ref S[93], J.Get(self, N.shadow, ref S[94]));
}
Val calm_64 = (J.T(out Val t8, (J.T(out Val t9, (J.T(out Val t10, (J.T(out Val t11, (J.T(out Val t12, (J.T(out Val t13, (Val)((!J.T(J.Get(pl_58, N.grounded, ref S[95])) && J.Eq(J.Get(h_60, N.m, ref S[96]), (Val)("prowl"))))) ? t13 : J.Get(G_59, N.hang, ref S[97]))) ? t12 : J.Get(J.Get(G_59, N.peal, ref S[98]), N.zip, ref S[99]))) ? t11 : J.M(J.Get(G_59, N.ui, ref S[100]), N.dialogueActive, ref S[101]))) ? t10 : J.Get(G_59, N.camView, ref S[102]))) ? t9 : (Val)((J.Yn(q_63, ref S[105]) > (J.Yn(c_62, ref S[106]) - 6d))))) ? t8 : (Val)(((Lib.Hypot((J.Xn(q_63, ref S[111]) - J.Xn(c_62, ref S[112])), (J.Zn(q_63, ref S[113]) - J.Zn(c_62, ref S[114]))) < 12d) && (J.Yn(q_63, ref S[117]) > (J.Yn(c_62, ref S[118]) - 14d)))));
_ = J.Set(J.Get(self, N.shadow, ref S[121]), N.visible, ref S[122], J.Eq(J.Get(h_60, N.m, ref S[120]), (Val)("tell")));
_ = J.Set(h_60, N.t, ref S[124], (J.N(J.Get(h_60, N.t, ref S[123])) - J.N(dt_57)));
if (J.Eq(J.Get(h_60, N.m, ref S[125]), (Val)("prowl"))) { double a_66 = (J.N(J.Get(self, N.t, ref S[126])) * 0.55d);
double r_67 = 46d;
_ = J.Set(p_61, N.x, ref S[130], (J.Xn(p_61, ref S[127]) + (((J.Xn(c_62, ref S[128]) + (Lib.Cos(a_66) * r_67)) - J.Xn(p_61, ref S[129])) * Lib.Min(1d, (J.N(dt_57) * 1.5d)))));
_ = J.Set(p_61, N.z, ref S[134], (J.Zn(p_61, ref S[131]) + (((J.Zn(c_62, ref S[132]) + (Lib.Sin(a_66) * r_67)) - J.Zn(p_61, ref S[133])) * Lib.Min(1d, (J.N(dt_57) * 1.5d)))));
_ = J.Set(p_61, N.y, ref S[139], (J.Yn(p_61, ref S[135]) + ((((J.Yn(q_63, ref S[136]) - 8d) + (Lib.Sin(J.N(J.Get(self, N.t, ref S[137]))) * 2d)) - J.Yn(p_61, ref S[138])) * Lib.Min(1d, (J.N(dt_57) * 1.5d)))));
if (((J.N(J.Get(h_60, N.t, ref S[141])) <= 0d) && !J.T(calm_64))) { _ = J.Set(h_60, N.m, ref S[142], "tell");
_ = J.Set(h_60, N.t, ref S[143], 1.15d);
_ = J.M(J.Get(h_60, N.at, ref S[144]), N.copy, ref S[145], q_63);
_ = M_audio.sfx_20((Val)("growl"), 1d);
_ = J.M(G_59, N.shake, ref S[146], 0.25d);
_ = M_input.rumble_8(0.5d, 0.2d, 400d);
if (!J.T(J.Get(self, N.told, ref S[147]))) { _ = J.Set(self, N.told, ref S[148], 1d);
_ = J.M(J.Get(G_59, N.ui, ref S[149]), N.call, ref S[150], "Ember", "It's right under us! Move!", 3d);
}
}
return default(Val);
}
if (J.Eq(J.Get(h_60, N.m, ref S[151]), (Val)("tell"))) { if (((J.N(J.Get(h_60, N.t, ref S[153])) > 0.5d) && J.T(J.Get(pl_58, N.grounded, ref S[154])))) { _ = J.M(J.Get(h_60, N.at, ref S[155]), N.lerp, ref S[156], q_63, Lib.Min(1d, (J.N(dt_57) * 4d)));
}
_ = J.Set(J.Tmp(out Val t17, J.M(J.Get(J.Get(self, N.shadow, ref S[157]), N.position, ref S[158]), N.copy, ref S[159], J.Get(h_60, N.at, ref S[160]))), N.y, ref S[162], (J.Yn(t17, ref S[161]) + 0.12d));
_ = J.M(J.Get(J.Get(self, N.shadow, ref S[163]), N.scale, ref S[164]), N.setScalar, ref S[165], ((2.9d * (1.15d - J.N(J.Get(h_60, N.t, ref S[166])))) + 0.6d));
_ = J.M(p_61, N.set, ref S[167], J.X(J.Get(h_60, N.at, ref S[168]), ref S[169]), (J.Yn(J.Get(h_60, N.at, ref S[170]), ref S[171]) - 11d), J.Z(J.Get(h_60, N.at, ref S[172]), ref S[173]));
if ((Lib.Random() < (J.N(dt_57) * 50d))) { _ = M_fx.spawn_19(J.M(v_24, N.set, ref S[174], (J.Xn(J.Get(h_60, N.at, ref S[175]), ref S[176]) + ((Lib.Random() - 0.5d) * 4d)), (J.Yn(J.Get(h_60, N.at, ref S[177]), ref S[178]) + 0.1d), (J.Zn(J.Get(h_60, N.at, ref S[179]), ref S[180]) + ((Lib.Random() - 0.5d) * 4d))), J.O(L9, 0d, 4d, 0d), J.O(L10, 10128040d, 0.5d, 0.4d, 9d));
}
if ((J.N(J.Get(h_60, N.t, ref S[182])) <= 0d)) { _ = J.Set(h_60, N.m, ref S[183], "bite");
_ = J.Set(h_60, N.t, ref S[184], 0.85d);
_ = J.Set(h_60, N.hit, ref S[185], false);
_ = M_audio.sfx_20((Val)("thud"), default(Val));
_ = M_audio.sfx_20((Val)("terra"), default(Val));
_ = J.M(G_59, N.shake, ref S[186], 0.6d);
_ = M_input.rumble_8(1d, 0.5d, 300d);
_ = M_fx.burst_22(J.Get(h_60, N.at, ref S[187]), J.O(L11, 60d, 9075360d, 11d, 0.8d, 0.7d, 5d));
}
return default(Val);
}
double k_65 = (1d - (J.N(J.Get(h_60, N.t, ref S[188])) / 0.85d));
_ = J.M(p_61, N.set, ref S[189], J.X(J.Get(h_60, N.at, ref S[190]), ref S[191]), ((J.Yn(J.Get(h_60, N.at, ref S[192]), ref S[193]) - 6d) + (Lib.Sin((k_65 * Math.PI)) * 8d)), J.Z(J.Get(h_60, N.at, ref S[194]), ref S[195]));
if (((((!J.T(J.Get(h_60, N.hit, ref S[196])) && (k_65 < 0.6d)) && !J.T(J.Get(G_59, N.peace, ref S[197]))) && (Lib.Hypot((J.Xn(q_63, ref S[202]) - J.Xn(p_61, ref S[203])), (J.Zn(q_63, ref S[204]) - J.Zn(p_61, ref S[205]))) < 3d)) && (Math.Abs((J.Yn(q_63, ref S[208]) - J.Yn(p_61, ref S[209]))) < 4.2d))) { _ = J.Set(h_60, N.hit, ref S[210], true);
_ = J.M(pl_58, N.hurt, ref S[211], p_61, G_59);
double dx_68 = (J.Xn(c_62, ref S[212]) - J.Xn(q_63, ref S[213]));
double dz_69 = (J.Zn(c_62, ref S[214]) - J.Zn(q_63, ref S[215]));
double d_70 = (J.T(out double t18, Lib.Hypot(dx_68, dz_69)) ? t18 : 1d);
_ = J.M((Val)M_land.Land_6, N.fling, ref S[216], pl_58, ((dx_68 / d_70) * 6d), 17d, ((dz_69 / d_70) * 6d));
}
if ((J.N(J.Get(h_60, N.t, ref S[218])) <= 0d)) { _ = J.Set(h_60, N.m, ref S[219], "prowl");
_ = J.Set(h_60, N.t, ref S[220], (5.2d + (Lib.Random() * 2d)));
}
return default(Val);
}
public static Val Hush_31_drop(Val self) { Val G_71 = default(Val);
Val s_73 = default(Val);
G_71 = J.Get(self, N.G, ref S[221]);
Val pl_72 = J.Get(G_71, N.player, ref S[222]);
s_73 = self;
_ = J.Set(self, N.falling, ref S[223], true);
_ = J.M(J.Get(self, N.last, ref S[224]), N.giveAll, ref S[225]);
_ = J.M(self, N.daybreak, ref S[226]);
_ = J.M(self, N.clear, ref S[227]);
{ Arr t19 = J.It(J.Get(G_71, N.gloomlings, ref S[228])); for (int it19 = 0; it19 < t19.n; it19++) { Val g_74 = t19.a[it19];
{ if ((J.T(J.Get(g_74, N.add, ref S[229])) && !J.T(J.Get(g_74, N.dead, ref S[230])))) { _ = J.M(g_74, N.die, ref S[231], G_71, true);
}
} } }
_ = J.Set(J.Get(G_71, N.loss, ref S[233]), N.gloom, ref S[234], 0.45d);
_ = J.Set(J.Get(self, N.core, ref S[236]), N.visible, ref S[237], true);
_ = J.Set(J.Get(self, N.ice, ref S[239]), N.visible, ref S[240], false);
_ = J.Set(J.Get(self, N.body, ref S[242]), N.visible, ref S[243], true);
_ = J.Set(self, N.dive, ref S[286], J.New((Val)M_fall.Fall_10, G_71, J.O(L12, J.M(J.M(J.Get(self, N.@base, ref S[244]), N.clone, ref S[245]), N.add, ref S[246], (Val)new Three.Vector3(0d, 330d, 0d)), (J.Yn(J.Get(self, N.@base, ref S[247]), ref S[248]) + 60d), 3d, J.F2((_8, p_75, t_76) => { _ = J.M(J.Get(s_73, N.pos, ref S[249]), N.copy, ref S[250], p_75);
_ = J.M(J.Get(J.Get(s_73, N.obj, ref S[251]), N.position, ref S[252]), N.copy, ref S[253], p_75);
_ = J.M(J.Get(J.Get(s_73, N.obj, ref S[254]), N.rotation, ref S[255]), N.set, ref S[256], (Lib.Sin((J.N(t_76) * 2d)) * 0.35d), (J.N(t_76) * 2.3d), (Lib.Cos((J.N(t_76) * 1.6d)) * 0.35d));
_ = J.Set(J.Get(J.Get(s_73, N.core, ref S[259]), N.position, ref S[260]), N.y, ref S[261], 2.5d);
_ = J.M(J.Get(J.Get(s_73, N.core, ref S[262]), N.scale, ref S[263]), N.setScalar, ref S[264], ((0.9d + (J.N(J.Get(J.Get(s_73, N.dive, ref S[265]), N.n, ref S[266])) * 0.35d)) + (Lib.Sin((J.N(t_76) * 7d)) * 0.08d)));
_ = J.M(J.Get(J.Get(s_73, N.coreGlow, ref S[267]), N.scale, ref S[268]), N.setScalar, ref S[269], 12d);
_ = J.M(J.Get(J.Get(s_73, N.obj, ref S[270]), N.scale, ref S[271]), N.setScalar, ref S[272], (1.25d - (J.N(J.Get(J.Get(s_73, N.dive, ref S[273]), N.n, ref S[274])) * 0.24d)));
_ = J.M(J.Get(J.Get(J.Get(s_73, N.body, ref S[275]), N.material, ref S[276]), N.emissive, ref S[277]), N.setHex, ref S[278], ((J.N(J.Get(J.Get(s_73, N.dive, ref S[281]), N.gap, ref S[282])) > 38.5d) ? 11574000d : 3810408d));
return default(Val);
}), J.F1((_9, n_77) => { if ((J.N(n_77) < 3d)) { _ = J.M(J.Get(G_71, N.ui, ref S[283]), N.call, ref S[284], "Ember", (J.Eq(n_77, (Val)(1d)) ? "Got it! It's coming apart! Again!" : "One more! Get it one more time!"), 2.5d);
}
return default(Val);
}), J.F0((_10) => J.M(s_73, N.landed3, ref S[285])))));
_ = J.M(J.Get(G_71, N.ui, ref S[287]), N.call, ref S[288], "Ember", "It's getting away! Jump!", 3d);
_ = J.M(J.Get(G_71, N.ui, ref S[289]), N.flash, ref S[290], 0.6d, "#fff3d0");
_ = J.M(J.Get(self, N.dive, ref S[291]), N.start, ref S[292]);
return default(Val);
}
public static Val Hush_31_landed3(Val self) { Val G_78 = J.Get(self, N.G, ref S[293]);
Val pl_79 = J.Get(G_78, N.player, ref S[294]);
Val b_80 = J.Get(self, N.@base, ref S[295]);
_ = J.Set(J.Get(G_78, N.loss, ref S[297]), N.gloom, ref S[298], 0d);
_ = J.Set(self, N.falling, ref S[299], false);
_ = J.M(J.Get(J.Get(self, N.coreGlow, ref S[300]), N.scale, ref S[301]), N.setScalar, ref S[302], 6d);
_ = J.M(J.Get(J.Get(self, N.obj, ref S[303]), N.rotation, ref S[304]), N.set, ref S[305], 0d, 0d, 0d);
_ = J.M(J.Get(J.Get(self, N.obj, ref S[306]), N.scale, ref S[307]), N.setScalar, ref S[308], 1d);
_ = J.Set(J.Tmp(out Val t26, J.M(J.Get(self, N.pos, ref S[309]), N.copy, ref S[310], b_80)), N.y, ref S[312], (J.Yn(t26, ref S[311]) + 4d));
_ = J.M(pl_79, N.teleport, ref S[313], J.M(J.M(v_24, N.set, ref S[314], J.X(b_80, ref S[315]), (J.Yn(b_80, ref S[316]) + 5d), (J.Zn(b_80, ref S[317]) + 7d)), N.clone, ref S[318]), Math.PI);
_ = J.M(G_78, N.snapCamera, ref S[319]);
_ = J.M(self, N.end, ref S[320]);
return default(Val);
}
public static Val Hush_31_showHand(Val self) { Val s_81 = default(Val);
double C_83 = default(double);
if (J.T(J.Get(self, N.hand, ref S[321]))) { return default(Val);
}
s_81 = J.New((Val)M_beasts.Sculpt_13);
Val g_82 = J.Set(self, N.hand, ref S[322], (Val)new Three.Group());
C_83 = 2761024d;
_ = J.M(s_81, N.add, ref S[323], M_beasts.egg_8(1.25d, 0.5d, 1.4d, Val.Null, 26d, default(Val)), C_83);
_ = J.M(J.A(J.A((-0.95d), 1.5d), J.A((-0.33d), 1.85d), J.A(0.33d, 1.75d), J.A(0.92d, 1.3d)), N.forEach, ref S[324], J.F1((_13, p13_0) => { Val x_84 = J.At(p13_0, 0d);
Val l_85 = J.At(p13_0, 1d);
return J.M(s_81, N.add, ref S[325], M_beasts.tube_10(J.A(J.A((J.N(x_84) * 0.8d), 0d, 0.7d), J.A(x_84, 0.18d, (1d + (J.N(l_85) * 0.5d))), J.A((J.N(x_84) * 1.02d), 0.6d, (1d + (J.N(l_85) * 0.95d))), J.A((J.N(x_84) * 0.95d), 1d, J.Add((Val)(1d), l_85))), J.A(0.36d, 0.31d, 0.26d, 0.2d), 12d, 18d, default(Val)), C_83); }));
_ = J.M(s_81, N.add, ref S[326], M_beasts.tube_10(J.A(J.A(1d, 0d, (-0.3d)), J.A(1.7d, 0.15d, 0.2d), J.A(2d, 0.6d, 0.6d)), J.A(0.42d, 0.34d, 0.24d), 12d, 14d, default(Val)), C_83);
_ = J.M(s_81, N.add, ref S[327], M_beasts.tube_10(J.A(J.A(0d, 0d, (-1d)), J.A(0d, 0.05d, (-1.9d)), J.A(0d, 0.3d, (-2.5d))), J.A(0.72d, 0.6d, 0.12d), 14d, 12d, default(Val)), C_83);
_ = J.M(s_81, N.mesh, ref S[328], M_entities.gloomMat_68(J.O(L13, 3813208d, 1708080d)), g_82);
_ = J.M(J.Get(g_82, N.position, ref S[329]), N.set, ref S[330], (J.Xn(J.Get(self, N.@base, ref S[331]), ref S[332]) + 3.4d), 0d, (J.Zn(J.Get(self, N.@base, ref S[333]), ref S[334]) + 5.5d));
_ = J.Set(J.Get(g_82, N.position, ref S[342]), N.y, ref S[343], (M_world.groundAt_145(J.Xn(J.Get(g_82, N.position, ref S[336]), ref S[337]), J.Zn(J.Get(g_82, N.position, ref S[338]), ref S[339]), (J.Yn(J.Get(self, N.@base, ref S[340]), ref S[341]) + 3d)) + 0.4d));
_ = J.Set(J.Get(g_82, N.rotation, ref S[345]), N.y, ref S[346], 2.5d);
_ = J.Set(J.Get(g_82, N.userData, ref S[348]), N.level, ref S[349], "hush");
_ = J.M(J.Get(self, N.scene, ref S[350]), N.add, ref S[351], g_82);
return default(Val);
}
public static Val Hush_31_get_belfry(Val self) { return ((J.T(J.Get(self, N.dead, ref S[352])) || J.Eq(J.Get(self, N.state, ref S[353]), (Val)("sleep"))) ? J.Get(self, N.climb, ref S[354]) : (J.Eq(J.Get(self, N.phase, ref S[355]), (Val)(2d)) ? J.Get(self, N.sky, ref S[356]) : Val.Null));
}
public static Val Hush_31_build(Val self, Val g_86) { _ = J.Set(self, N.body, ref S[357], (Val)new Three.Mesh(M_entities.sootGeo_69(2.6d, J.A(J.A(1.4d, 0.1d, 2.3d, 0.5d), J.A(3.5d, 0.55d, 1.7d, 0.45d), J.A(5.8d, 0.55d, 1.7d, 0.45d), J.A(2.6d, 0.95d, 1.2d, 0.4d), J.A(0.5d, 0.95d, 1.2d, 0.4d), J.A(4.7d, 0.9d, 1.4d, 0.4d)), 0.9d), M_entities.gloomMat_68(J.O(L13, 1840172d, 1379368d))));
_ = J.Set(J.Get(self, N.body, ref S[359]), N.castShadow, ref S[360], true);
_ = J.M(g_86, N.add, ref S[361], J.Get(self, N.body, ref S[362]));
_ = J.Set(self, N.core, ref S[363], (Val)new Three.Mesh((Val)new Three.IcosahedronGeometry(1.1d, 2d), (Val)new Three.MeshBasicMaterial(J.O(L14, 16765562d))));
_ = J.M(g_86, N.add, ref S[364], J.Get(self, N.core, ref S[365]));
_ = J.Set(self, N.coreGlow, ref S[366], M_fx.glowSprite_24((Val)(16760928d), 6d, 0.8d));
_ = J.M(J.Get(self, N.core, ref S[367]), N.add, ref S[368], J.Get(self, N.coreGlow, ref S[369]));
Val em_87 = (Val)new Three.MeshBasicMaterial(J.O(L14, 15920383d));
_ = J.Set(self, N.eyes, ref S[370], J.A());
{ Arr t31 = (kept166 ??= J.It(J.A((-1d), 1d))); for (int it31 = 0; it31 < t31.n; it31++) { Val s_88 = t31.a[it31];
{ Val e_89 = (Val)new Three.Mesh(M_entities.sulkEye_70(0.44d, s_88, 0.2d, 0.5d), em_87);
_ = J.M(J.Get(e_89, N.position, ref S[371]), N.set, ref S[372], (J.N(s_88) * 0.95d), 0.55d, 2.3d);
_ = J.M(g_86, N.add, ref S[373], e_89);
_ = J.M(J.Get(self, N.eyes, ref S[374]), N.push, ref S[375], e_89);
} } }
_ = J.Set(self, N.shroud, ref S[377], (Val)new Three.Sprite((Val)new Three.SpriteMaterial(J.O(L15, J.Get(M_fx.GLOW_15, N.tex, ref S[376]), 0d, true, 0.6d, false))));
_ = J.M(J.Get(J.Get(self, N.shroud, ref S[378]), N.scale, ref S[379]), N.setScalar, ref S[380], 13d);
_ = J.M(g_86, N.add, ref S[381], J.Get(self, N.shroud, ref S[382]));
return default(Val);
}
public static Val Hush_31_die(Val self) { return default(Val);
}
public static Val Hush_31_pose(Val self) { return default(Val);
}
public static Val Hush_31_landed(Val self) { return default(Val);
}
public static Val Hush_31_freeze(Val self, Val G_90) { if (((((J.N(J.Get(self, N.wary, ref S[384])) > 0d) || !J.Eq(J.Get(self, N.phase, ref S[385]), (Val)(1d))) || !J.Eq(J.Get(self, N.state, ref S[386]), (Val)("fight"))) || (J.N(J.Get(self, N.frozen, ref S[388])) > 0d))) { return default(Val);
}
_ = J.Set(self, N.frozen, ref S[389], 5d);
_ = J.Set(self, N.soak, ref S[390], 0d);
_ = J.Set(J.Get(self, N.ice, ref S[392]), N.visible, ref S[393], true);
_ = M_audio.sfx_20((Val)("ice"), default(Val));
_ = J.M(G_90, N.shake, ref S[394], 0.3d);
_ = M_fx.burst_22(J.Get(self, N.pos, ref S[395]), J.O(L16, 60d, 14677759d, 9d, 0.8d, 0.6d));
return default(Val);
}
public static Val Hush_31_damage(Val self, Val n_91, Val from_92, Val G_93) { if ((J.T(J.Get(self, N.dead, ref S[396])) || !J.Eq(J.Get(self, N.state, ref S[397]), (Val)("fight")))) { return (Val)(false);
}
if ((J.Eq(J.Get(self, N.phase, ref S[398]), (Val)(1d)) && (J.N(J.Get(self, N.frozen, ref S[400])) > 0d))) { _ = J.Set(self, N.frozen, ref S[401], 0d);
_ = J.Set(J.Get(self, N.ice, ref S[403]), N.visible, ref S[404], false);
_ = M_fx.burst_22(J.Get(self, N.pos, ref S[405]), J.O(L16, 90d, 14677759d, 14d, 1d, 0.7d));
_ = M_audio.sfx_20((Val)("ice"), default(Val));
_ = J.M(self, N.hurtIt, ref S[406]);
return (Val)(true);
}
if (((J.N(J.Get(self, N.phase, ref S[408])) < 3d) && (J.Gn(self, N.hitT, ref S[410]) <= 0.1d))) { _ = J.Set(self, N.chips, ref S[412], J.Add((J.T(out Val t34, J.Get(self, N.chips, ref S[411])) ? t34 : (Val)(0d)), n_91));
if ((J.N(J.Get(self, N.chips, ref S[414])) >= 16d)) { _ = J.Set(self, N.chips, ref S[415], 0d);
_ = J.M(self, N.hurtIt, ref S[416]);
return (Val)(true);
}
}
if ((J.Gn(self, N.hitT, ref S[418]) <= 0d)) { _ = J.Set(self, N.hitT, ref S[419], 0.12d);
_ = M_audio.sfx_20((Val)("hit"), 0.7d);
_ = M_fx.burst_22(J.M(v_24, N.copy, ref S[420], J.Get(self, N.pos, ref S[421])), J.O(L16, 8d, 10127056d, 5d, 0.3d, 0.35d));
if (J.Eq(J.Get(self, N.phase, ref S[422]), (Val)(0d))) { _ = J.M(G_93, N.hintOnce, ref S[423], "hush-up", "It isn't paying you any attention. You'll need to get above it.", 5d);
}
}
return (Val)(false);
}
public static Val Hush_31_hurtIt(Val self) { Val G_94 = J.Get(self, N.G, ref S[424]);
_ = (J.N(J.Set(self, N.hits, ref S[426], J.N(J.Get(self, N.hits, ref S[425])) + 1d)) - 1d);
_ = (J.N(J.Set(self, N.hp, ref S[428], J.Gn(self, N.hp, ref S[427]) - 1d)) + 1d);
_ = J.Set(self, N.hitT, ref S[429], 0.5d);
_ = M_audio.sfx_20((Val)("hit"), default(Val));
_ = M_audio.sfx_20((Val)("heart"), default(Val));
_ = J.M(G_94, N.hitStop, ref S[430], 0.12d);
_ = J.M(G_94, N.slowMo, ref S[431], 0.25d);
_ = J.M(G_94, N.shake, ref S[432], 0.6d);
_ = M_input.rumble_8(1d, 0.8d, 350d);
_ = M_fx.burst_22(J.Get(self, N.pos, ref S[433]), J.O(L16, 70d, 16765562d, 13d, 1d, 0.7d));
if (J.Eq(J.Get(self, N.phase, ref S[434]), (Val)(3d))) { _ = J.M(self, N.drop, ref S[435]);
return default(Val);
}
if (J.Lt(J.Get(self, N.hits, ref S[438]), J.GetK(NEEDS_27, J.Get(self, N.phase, ref S[439])))) { _ = J.Set(self, N.mode, ref S[440], "stalk");
_ = J.Set(self, N.mt, ref S[442], (J.Eq(J.Get(self, N.phase, ref S[441]), (Val)(1d)) ? 0.5d : 2.4d));
_ = J.Set(self, N.wary, ref S[444], J.Add((Val)(1d), J.Get(self, N.hits, ref S[443])));
_ = J.Set(self, N.ringT, ref S[445], 1.2d);
return default(Val);
}
_ = J.Set(self, N.hits, ref S[446], 0d);
_ = (J.N(J.Set(self, N.phase, ref S[448], J.N(J.Get(self, N.phase, ref S[447])) + 1d)) - 1d);
_ = J.M(self, N.enter, ref S[449]);
return default(Val);
}
public static Val Hush_31_enter(Val self) { Val G_95 = J.Get(self, N.G, ref S[450]);
_ = J.Set(self, N.mode, ref S[451], "stalk");
_ = J.Set(self, N.mt, ref S[452], 2.5d);
_ = J.Set(self, N.orbT, ref S[453], 3d);
_ = J.Set(self, N.ringT, ref S[454], 4d);
_ = J.Set(self, N.soak, ref S[457], J.Set(self, N.frozen, ref S[456], J.Set(self, N.wary, ref S[455], 0d)));
_ = J.Set(J.Get(self, N.ice, ref S[459]), N.visible, ref S[460], false);
_ = J.M(self, N.clear, ref S[461]);
{ Arr t36 = J.It(J.Get(J.Get(self, N.sky, ref S[462]), N.bells, ref S[463])); for (int it36 = 0; it36 < t36.n; it36++) { Val b_96 = t36.a[it36];
{ _ = J.Set(J.Get(b_96, N.obj, ref S[466]), N.visible, ref S[467], J.Eq(J.Get(self, N.phase, ref S[465]), (Val)(2d)));
} } }
_ = J.Set(J.Get(J.Get(self, N.sky, ref S[470]), N.great, ref S[471]), N.ring, ref S[472], 0d);
if (J.Eq(J.Get(self, N.phase, ref S[473]), (Val)(1d))) { _ = M_audio.sfx_20((Val)("thud"), default(Val));
_ = J.M(G_95, N.shake, ref S[474], 0.7d);
}
if (J.Eq(J.Get(self, N.phase, ref S[475]), (Val)(2d))) { _ = M_audio.sfx_20((Val)("gust"), default(Val));
{ Arr t39 = J.It(J.Get(J.Get(self, N.sky, ref S[476]), N.bells, ref S[477])); for (int it39 = 0; it39 < t39.n; it39++) { Val b_97 = t39.a[it39];
{ _ = M_fx.burst_22(J.Get(b_97, N.pos, ref S[478]), J.O(L16, 14d, 16769696d, 5d, 0.7d, 0.4d));
} } }
}
if (J.Eq(J.Get(self, N.phase, ref S[479]), (Val)(3d))) { _ = J.M(self, N.nightfall, ref S[480]);
}
return default(Val);
}
public static Val Hush_31_nightfall(Val self) { Val G_98 = J.Get(self, N.G, ref S[481]);
_ = J.Set(self, N.night, ref S[482], true);
_ = J.Set(self, N.nightT, ref S[483], 0d);
_ = J.Set(self, N.addT, ref S[484], 9d);
_ = J.Set(self, N.moor, ref S[487], (J.T(out Val t40, J.Get(self, N.moor, ref S[485])) ? t40 : J.Get(G_98, N.glim, ref S[486])));
_ = J.Set(G_98, N.glim, ref S[489], J.Get(self, N.last, ref S[488]));
_ = J.M(J.Get(self, N.last, ref S[490]), N.start, ref S[491], 3.2d);
{ Arr t41 = J.It(J.Get(self, N.stacks, ref S[492])); for (int it41 = 0; it41 < t41.n; it41++) { Val q_99 = t41.a[it41];
{ if (J.T(J.Get(q_99, N.on, ref S[493]))) { _ = J.M(J.Get(G_98, N.hot, ref S[494]), N.@out, ref S[495], q_99);
}
} } }
_ = M_audio.sfx_20((Val)("thunder"), default(Val));
_ = J.M(J.Get(G_98, N.ui, ref S[496]), N.flash, ref S[497], 1.2d, "#05030c");
_ = J.M(G_98, N.shake, ref S[498], 0.8d);
_ = J.M(J.Get(G_98, N.ui, ref S[499]), N.banner, ref S[500], "", "It puts out every light", "");
return default(Val);
}
public static Val Hush_31_daybreak(Val self) { Val G_100 = J.Get(self, N.G, ref S[501]);
_ = J.Set(self, N.night, ref S[502], false);
if (J.T(J.Get(self, N.moor, ref S[503]))) { _ = J.M(J.Get(self, N.last, ref S[504]), N.boost, ref S[505], 0d, true);
_ = J.Set(G_100, N.glim, ref S[507], J.Get(self, N.moor, ref S[506]));
}
return default(Val);
}
public static Val Hush_31_end(Val self) { Val G_101 = J.Get(self, N.G, ref S[508]);
Val pl_102 = J.Get(G_101, N.player, ref S[509]);
_ = J.Set(self, N.dead, ref S[510], true);
_ = J.M(self, N.showHand, ref S[511]);
_ = Lib.Object_assign(pl_102, J.O(L17, false, Val.Null, true, 0.1d, 0d));
_ = J.M(J.Get(pl_102, N.vel, ref S[512]), N.set, ref S[513], 0d, 20d, 0d);
_ = J.M(G_101, N.onHushDefeated, ref S[514], self);
return default(Val);
}
public static Val Hush_31_rung(Val self, Val n_103) { Val G_104 = J.Get(self, N.G, ref S[515]);
Val pl_105 = J.Get(G_104, N.player, ref S[516]);
_ = J.M(J.M(v_24, N.set, ref S[517], (J.Xn(J.Get(pl_105, N.pos, ref S[518]), ref S[519]) - J.Xn(J.Get(self, N.pos, ref S[520]), ref S[521])), 0d, (J.Zn(J.Get(pl_105, N.pos, ref S[522]), ref S[523]) - J.Zn(J.Get(self, N.pos, ref S[524]), ref S[525]))), N.normalize, ref S[526]);
_ = J.M(J.M(J.Get(pl_105, N.vel, ref S[527]), N.copy, ref S[528], v_24), N.multiplyScalar, ref S[529], 9d);
_ = J.M(J.Get(G_104, N.peal, ref S[530]), N.drop, ref S[531], 12d, 1d);
_ = J.Set(J.Get(J.Get(G_104, N.peal, ref S[534]), N.chain, ref S[535]), N.length, ref S[536], 0d);
if (J.Ge(n_103, J.At(TUNES_28, Lib.Min(1d, J.N(J.Get(self, N.hits, ref S[538])))))) { _ = J.M(self, N.hurtIt, ref S[539]);
} else { _ = J.Set(self, N.hitT, ref S[540], 0.2d);
_ = M_audio.sfx_20((Val)("clang"), default(Val));
_ = J.M(J.Get(G_104, N.ui, ref S[541]), N.hint, ref S[542], "It barely felt that. A longer tune would hit it harder.", 4d);
}
return default(Val);
}
public static Val Hush_31_reset(Val self, Val G_106) { if ((J.T(J.Get(self, N.dead, ref S[543])) || J.Eq(J.Get(self, N.state, ref S[544]), (Val)("sleep")))) { return default(Val);
}
_ = J.Set(self, N.state, ref S[545], "sleep");
_ = J.Set(self, N.hits, ref S[546], 0d);
_ = J.Set(self, N.hp, ref S[551], (J.Gn(self, N.maxHp, ref S[547]) - J.N(J.M(J.M(NEEDS_27, N.slice, ref S[548], 0d, J.Get(self, N.phase, ref S[549])), N.reduce, ref S[550], J.F2((_28, a_107, c_108) => J.Add(a_107, c_108)), 0d))));
_ = J.M(self, N.clear, ref S[552]);
_ = J.Set(self, N.frozen, ref S[554], J.Set(self, N.soak, ref S[553], 0d));
_ = J.Set(J.Get(self, N.ice, ref S[556]), N.visible, ref S[557], false);
{ Arr t44 = J.It(J.Get(J.Get(self, N.sky, ref S[558]), N.bells, ref S[559])); for (int it44 = 0; it44 < t44.n; it44++) { Val b_109 = t44.a[it44];
{ _ = J.Set(J.Get(b_109, N.obj, ref S[561]), N.visible, ref S[562], false);
} } }
if (J.T(J.Get(self, N.night, ref S[563]))) { _ = J.M(J.Get(self, N.last, ref S[564]), N.stop, ref S[565]);
_ = J.M(self, N.daybreak, ref S[566]);
}
return default(Val);
}
public static Val Hush_31_clear(Val self) { { Arr t46 = J.It(J.Get(self, N.orbs, ref S[567])); for (int it46 = 0; it46 < t46.n; it46++) { Val o_110 = t46.a[it46];
{ _ = J.M(J.Get(self, N.scene, ref S[568]), N.remove, ref S[569], J.Get(o_110, N.mesh, ref S[570]));
} } }
{ Arr t47 = J.It(J.Get(self, N.rings, ref S[571])); for (int it47 = 0; it47 < t47.n; it47++) { Val r_111 = t47.a[it47];
{ _ = J.M(J.Get(self, N.scene, ref S[572]), N.remove, ref S[573], J.Get(r_111, N.mesh, ref S[574]));
} } }
_ = J.Set(self, N.orbs, ref S[575], J.A());
_ = J.Set(self, N.rings, ref S[576], J.A());
return default(Val);
}
public static Val Hush_31_ringOut(Val self) { Val m_112 = (Val)new Three.Mesh(ringGeo_26, (Val)new Three.MeshBasicMaterial(J.O(L14, 9067760d)));
_ = J.Set(J.Get(m_112, N.rotation, ref S[578]), N.x, ref S[579], (Math.PI / 2d));
_ = J.M(J.Get(m_112, N.position, ref S[580]), N.set, ref S[581], J.X(J.Get(self, N.pos, ref S[582]), ref S[583]), (J.Yn(J.Get(self, N.@base, ref S[584]), ref S[585]) + 0.35d), J.Z(J.Get(self, N.pos, ref S[586]), ref S[587]));
_ = J.M(J.Get(self, N.scene, ref S[588]), N.add, ref S[589], m_112);
_ = J.M(J.Get(self, N.rings, ref S[590]), N.push, ref S[591], J.O(L18, m_112, J.X(J.Get(self, N.pos, ref S[592]), ref S[593]), J.Z(J.Get(self, N.pos, ref S[594]), ref S[595]), 1.5d, false));
_ = M_audio.sfx_20((Val)("terra"), default(Val));
return default(Val);
}
public static Val Hush_31_orb(Val self, Val sp_113) { Val pl_114 = J.Get(J.Get(self, N.G, ref S[596]), N.player, ref S[597]);
Val m_115 = (Val)new Three.Mesh(orbGeo_25, (Val)new Three.MeshBasicMaterial(J.O(L14, 2758224d)));
_ = J.M(m_115, N.add, ref S[598], M_fx.glowSprite_24((Val)(9067760d), 3d, 0.7d));
_ = J.M(J.Get(self, N.scene, ref S[599]), N.add, ref S[600], m_115);
Val from_116 = J.M(J.Get(self, N.pos, ref S[601]), N.clone, ref S[602]);
Val to_117 = (Val)new Three.Vector3((J.Xn(J.Get(pl_114, N.pos, ref S[603]), ref S[604]) + (J.Xn(J.Get(pl_114, N.vel, ref S[605]), ref S[606]) * 0.4d)), (J.Yn(J.Get(pl_114, N.pos, ref S[607]), ref S[608]) + 1d), (J.Zn(J.Get(pl_114, N.pos, ref S[609]), ref S[610]) + (J.Zn(J.Get(pl_114, N.vel, ref S[611]), ref S[612]) * 0.4d)));
_ = J.M(J.Get(self, N.orbs, ref S[613]), N.push, ref S[614], J.O(L19, m_115, from_116, J.M(J.M(J.M(to_117, N.sub, ref S[615], from_116), N.normalize, ref S[616]), N.multiplyScalar, ref S[617], sp_113), 4d));
_ = M_audio.sfx_20((Val)("tide"), 0.6d);
return default(Val);
}
public static Val Hush_31_update(Val self, Val dt_118, Val G_119) { Val p_121 = default(Val);
if ((J.T(J.Get(self, N.dead, ref S[618])) || J.T(J.Get(self, N.falling, ref S[619])))) { _ = J.M(J.Get(self, N.last, ref S[620]), N.update, ref S[621], dt_118);
if (J.T(J.Get(self, N.hand, ref S[622]))) { _ = J.Set(J.Get(J.Get(self, N.hand, ref S[627]), N.rotation, ref S[628]), N.z, ref S[629], (Lib.Sin(J.N(J.Set(self, N.t, ref S[626], J.Add(J.Get(self, N.t, ref S[625]), dt_118)))) * 0.03d));
}
return default(Val);
}
if ((J.T(J.Get(self, N.shadow, ref S[630])) && !J.Eq(J.Get(self, N.state, ref S[631]), (Val)("sleep")))) { _ = J.Set(J.Get(self, N.shadow, ref S[633]), N.visible, ref S[634], false);
}
if (!J.Eq(J.Get(G_119, N.level, ref S[635]), (Val)("hush"))) { _ = J.M(self, N.reset, ref S[636], G_119);
return default(Val);
}
_ = J.Set(self, N.t, ref S[638], J.Add(J.Get(self, N.t, ref S[637]), dt_118));
_ = J.Set(self, N.hitT, ref S[640], (J.Gn(self, N.hitT, ref S[639]) - J.N(dt_118)));
Val pl_120 = J.Get(G_119, N.player, ref S[641]);
p_121 = J.Get(self, N.pos, ref S[642]);
Val b_122 = J.Get(self, N.@base, ref S[643]);
double dx_123 = (J.Xn(J.Get(pl_120, N.pos, ref S[644]), ref S[645]) - J.Xn(p_121, ref S[646]));
double dz_124 = (J.Zn(J.Get(pl_120, N.pos, ref S[647]), ref S[648]) - J.Zn(p_121, ref S[649]));
double d_125 = (J.T(out double t51, Lib.Hypot(dx_123, dz_124)) ? t51 : 1d);
double out_126 = Lib.Hypot((J.Xn(J.Get(pl_120, N.pos, ref S[650]), ref S[651]) - J.Xn(b_122, ref S[652])), (J.Zn(J.Get(pl_120, N.pos, ref S[653]), ref S[654]) - J.Zn(b_122, ref S[655])));
bool on_127 = ((out_126 < (M_world.ARENA_R_83 + 3d)) && (J.Yn(J.Get(pl_120, N.pos, ref S[659]), ref S[660]) > (J.Yn(b_122, ref S[661]) - 4d)));
bool awake_128 = (on_127 && !J.T(J.Get(G_119, N.peace, ref S[662])));
double soak_129 = J.Gn(self, N.soak, ref S[663]);
_ = J.M(J.Get(self, N.vel, ref S[664]), N.set, ref S[665], 0d, 0d, 0d);
_ = J.Set(self, N.air, ref S[666], false);
_ = J.Set(self, N.stun, ref S[667], 0d);
Val to_130(double x_134, double y_135, double z_136, double k_137) { _ = J.Set(p_121, N.x, ref S[670], (J.Xn(p_121, ref S[668]) + ((x_134 - J.Xn(p_121, ref S[669])) * Lib.Min(1d, (J.N(dt_118) * k_137)))));
_ = J.Set(p_121, N.y, ref S[673], (J.Yn(p_121, ref S[671]) + ((y_135 - J.Yn(p_121, ref S[672])) * Lib.Min(1d, (J.N(dt_118) * k_137)))));
_ = J.Set(p_121, N.z, ref S[676], (J.Zn(p_121, ref S[674]) + ((z_136 - J.Zn(p_121, ref S[675])) * Lib.Min(1d, (J.N(dt_118) * k_137)))));
return default(Val);
}
double spin_131 = Lib.Atan2(dx_123, dz_124);
double size_132 = 1d;
if (J.Eq(J.Get(self, N.state, ref S[677]), (Val)("sleep"))) { if ((!on_127 && !J.T(J.Get(G_119, N.peace, ref S[678])))) { _ = J.M(self, N.hunt, ref S[679], dt_118, pl_120);
} else { if (J.T(J.Get(self, N.shadow, ref S[680]))) { _ = J.Set(J.Get(self, N.shadow, ref S[682]), N.visible, ref S[683], false);
}
_ = to_130(J.Xn(b_122, ref S[684]), (J.Yn(b_122, ref S[685]) + 7d), J.Zn(b_122, ref S[686]), 2d);
}
if (((awake_128 && J.T(J.Get(pl_120, N.grounded, ref S[687]))) && !J.Eq(J.Get(G_119, N.mode, ref S[688]), (Val)("title")))) { _ = J.Set(self, N.state, ref S[689], "fight");
_ = J.M(G_119, N.onHushWakes, ref S[690], J.Get(self, N.phase, ref S[691]));
_ = J.M(self, N.enter, ref S[692]);
}
} else if (J.Eq(J.Get(self, N.phase, ref S[693]), (Val)(0d))) { _ = to_130((J.Xn(b_122, ref S[694]) + (Lib.Cos((J.N(J.Get(self, N.t, ref S[695])) * 0.4d)) * 4d)), ((J.Yn(b_122, ref S[696]) + 9.5d) + (Lib.Sin((J.N(J.Get(self, N.t, ref S[697])) * 1.3d)) * 0.5d)), (J.Zn(b_122, ref S[698]) + (Lib.Sin((J.N(J.Get(self, N.t, ref S[699])) * 0.4d)) * 4d)), 2d);
_ = J.M(self, N.shoot, ref S[700], dt_118, awake_128, (2.4d - (J.N(J.Get(self, N.hits, ref S[701])) * 0.6d)), 12d);
if ((J.Set(self, N.ringT, ref S[705], (J.N(J.Get(self, N.ringT, ref S[704])) - J.N(dt_118))) <= 0d)) { _ = J.Set(self, N.ringT, ref S[707], (6d - J.N(J.Get(self, N.hits, ref S[706]))));
_ = J.M(self, N.ringOut, ref S[708]);
}
if ((((((J.Yn(J.Get(pl_120, N.vel, ref S[711]), ref S[712]) < 1d) && (d_125 < 3.7d)) && (J.Yn(J.Get(pl_120, N.pos, ref S[716]), ref S[717]) > (J.Yn(p_121, ref S[718]) + 0.4d))) && (J.Yn(J.Get(pl_120, N.pos, ref S[722]), ref S[723]) < (J.Yn(p_121, ref S[724]) + 4d))) && (J.Gn(self, N.hitT, ref S[726]) < 0.1d))) { _ = J.Set(pl_120, N.pound, ref S[727], 0d);
_ = J.M(J.Get(pl_120, N.vel, ref S[728]), N.set, ref S[729], ((dx_123 / d_125) * 7d), 17d, ((dz_124 / d_125) * 7d));
_ = J.Set(pl_120, N.launched, ref S[730], true);
_ = J.Set(pl_120, N.gliding, ref S[731], false);
_ = J.M(self, N.hurtIt, ref S[732]);
}
} else if (J.Eq(J.Get(self, N.phase, ref S[733]), (Val)(1d))) { double fl_138 = M_world.groundAt_145(J.Xn(p_121, ref S[734]), J.Zn(p_121, ref S[735]), (J.Yn(b_122, ref S[736]) + 4d));
double y_139 = (((fl_138 > (-100000000d)) ? fl_138 : J.Yn(b_122, ref S[737])) + 2.2d);
_ = J.Set(self, N.mt, ref S[739], (J.N(J.Get(self, N.mt, ref S[738])) - J.N(dt_118)));
if ((J.N(J.Get(self, N.frozen, ref S[741])) > 0d)) { _ = J.Set(p_121, N.y, ref S[744], (J.Yn(p_121, ref S[742]) + ((y_139 - J.Yn(p_121, ref S[743])) * Lib.Min(1d, (J.N(dt_118) * 9d)))));
if ((J.Set(self, N.frozen, ref S[748], (J.N(J.Get(self, N.frozen, ref S[747])) - J.N(dt_118))) <= 0d)) { _ = J.Set(J.Get(self, N.ice, ref S[750]), N.visible, ref S[751], false);
_ = J.Set(self, N.mode, ref S[752], "stalk");
_ = J.Set(self, N.mt, ref S[753], 1.2d);
_ = M_audio.sfx_20((Val)("ice"), default(Val));
}
_ = (spin_131 = J.Yn(J.Get(J.Get(self, N.obj, ref S[754]), N.rotation, ref S[755]), ref S[756]));
} else { if ((J.N(J.Get(self, N.wary, ref S[758])) > 0d)) { _ = J.Set(self, N.soak, ref S[759], 0d);
}
double slow_140 = ((J.Gn(self, N.soak, ref S[761]) > 0d) ? 0.5d : 1d);
_ = J.Set(self, N.soak, ref S[763], Lib.Max(0d, (J.Gn(self, N.soak, ref S[762]) - J.N(dt_118))));
double sp_141 = 0d;
if (J.Eq(J.Get(self, N.mode, ref S[764]), (Val)("stalk"))) { _ = (sp_141 = 5.5d);
_ = J.Set(self, N.dir, ref S[765], J.O(L20, (dx_123 / d_125), (dz_124 / d_125)));
if ((J.N(J.Get(self, N.mt, ref S[767])) <= 0d)) { _ = J.Set(self, N.mode, ref S[768], "tell");
_ = J.Set(self, N.mt, ref S[769], 0.85d);
_ = M_audio.sfx_20((Val)("growl"), 0.8d);
}
} else if (J.Eq(J.Get(self, N.mode, ref S[770]), (Val)("tell"))) { _ = (size_132 = (1.12d + (Lib.Sin((J.N(J.Get(self, N.t, ref S[771])) * 40d)) * 0.05d)));
if ((J.N(J.Get(self, N.mt, ref S[773])) > 0.18d)) { _ = J.Set(self, N.dir, ref S[774], J.O(L20, (dx_123 / d_125), (dz_124 / d_125)));
}
if ((J.N(J.Get(self, N.mt, ref S[776])) <= 0d)) { _ = J.Set(self, N.mode, ref S[777], "charge");
_ = J.Set(self, N.mt, ref S[778], 1.5d);
_ = M_audio.sfx_20((Val)("dodge"), default(Val));
_ = J.M(G_119, N.shake, ref S[779], 0.2d);
}
} else if (J.Eq(J.Get(self, N.mode, ref S[780]), (Val)("charge"))) { _ = (sp_141 = 25d);
if ((Lib.Random() < (J.N(dt_118) * 50d))) { _ = M_fx.spawn_19(J.M(v_24, N.set, ref S[781], J.X(p_121, ref S[782]), (J.Yn(p_121, ref S[783]) - 1.6d), J.Z(p_121, ref S[784])), J.O(L9, 0d, 2d, 0d), J.O(L21, 9067760d, 0.5d, 0.8d));
}
Val c_144 = J.M(J.Get(G_119, N.arenaCover, ref S[785]), N.find, ref S[786], J.F1((_34, q_145) => (Val)((Lib.Hypot(((J.Xn(p_121, ref S[796]) + J.Xn(J.Get(self, N.dir, ref S[797]), ref S[798])) - J.Xn(q_145, ref S[799])), ((J.Zn(p_121, ref S[800]) + J.Zn(J.Get(self, N.dir, ref S[801]), ref S[802])) - J.Zn(q_145, ref S[803]))) < (J.Gn(q_145, N.r, ref S[804]) + 2d)))));
if ((J.T(c_144) || (J.N(J.Get(self, N.mt, ref S[806])) <= 0d))) { _ = J.Set(self, N.wary, ref S[808], Lib.Max(0d, (J.N((J.T(out Val t54, J.Get(self, N.wary, ref S[807])) ? t54 : (Val)(0d))) - 1d)));
_ = J.Set(self, N.mode, ref S[809], "rest");
_ = J.Set(self, N.mt, ref S[811], (J.T(J.Get(self, N.wary, ref S[810])) ? 0.25d : (J.T(c_144) ? 2.6d : 1d)));
if (J.T(c_144)) { _ = M_audio.sfx_20((Val)("thud"), default(Val));
_ = J.M(G_119, N.shake, ref S[812], 0.5d);
_ = J.Set(self, N.hitT, ref S[813], 0.2d);
}
}
} else if ((J.N(J.Get(self, N.mt, ref S[815])) <= 0d)) { _ = J.Set(self, N.mode, ref S[816], "stalk");
_ = J.Set(self, N.mt, ref S[819], (J.T(J.Get(self, N.wary, ref S[817])) ? 0.2d : (1.8d - (J.N(J.Get(self, N.hits, ref S[818])) * 0.4d))));
}



double nx_142 = (J.Xn(p_121, ref S[820]) + (((J.N((J.T(out Val t55, (J.NN(out Val t56, J.Get(self, N.dir, ref S[821])) ? J.X(t56, ref S[822]) : default(Val))) ? t55 : (Val)(0d))) * sp_141) * slow_140) * J.N(dt_118)));
double nz_143 = (J.Zn(p_121, ref S[823]) + (((J.N((J.T(out Val t57, (J.NN(out Val t58, J.Get(self, N.dir, ref S[824])) ? J.Z(t58, ref S[825]) : default(Val))) ? t57 : (Val)(0d))) * sp_141) * slow_140) * J.N(dt_118)));
if ((Lib.Hypot((nx_142 - J.Xn(b_122, ref S[828])), (nz_143 - J.Zn(b_122, ref S[829]))) < (M_world.ARENA_R_83 - 3d))) { _ = J.Set(p_121, N.x, ref S[830], nx_142);
_ = J.Set(p_121, N.z, ref S[831], nz_143);
} else if (J.Eq(J.Get(self, N.mode, ref S[832]), (Val)("charge"))) { _ = J.Set(self, N.wary, ref S[834], Lib.Max(0d, (J.N((J.T(out Val t59, J.Get(self, N.wary, ref S[833])) ? t59 : (Val)(0d))) - 1d)));
_ = J.Set(self, N.mode, ref S[835], "rest");
_ = J.Set(self, N.mt, ref S[837], (J.T(J.Get(self, N.wary, ref S[836])) ? 0.25d : 1d));
}

_ = J.Set(p_121, N.y, ref S[842], (J.Yn(p_121, ref S[838]) + (((y_139 + (J.Eq(J.Get(self, N.mode, ref S[839]), (Val)("stalk")) ? (Math.Abs(Lib.Sin((J.N(J.Get(self, N.t, ref S[840])) * 7d))) * 0.4d) : 0d)) - J.Yn(p_121, ref S[841])) * Lib.Min(1d, (J.N(dt_118) * 9d)))));
if ((((awake_128 && !J.Eq(J.Get(self, N.mode, ref S[843]), (Val)("rest"))) && (d_125 < 3d)) && (Math.Abs(((J.Yn(J.Get(pl_120, N.pos, ref S[847]), ref S[848]) - J.Yn(p_121, ref S[849])) + 1d)) < 2.8d))) { _ = J.M(pl_120, N.hurt, ref S[850], p_121, G_119);
}
if (((soak_129 > 0d) && (Lib.Random() < (J.N(dt_118) * 20d)))) { _ = M_fx.spawn_19(J.M(v_24, N.set, ref S[851], (J.Xn(p_121, ref S[852]) + ((Lib.Random() - 0.5d) * 4d)), (J.Yn(p_121, ref S[853]) + 1d), (J.Zn(p_121, ref S[854]) + ((Lib.Random() - 0.5d) * 4d))), J.O(L9, 0d, (-1d), 0d), J.O(L10, 9425151d, 0.5d, 0.4d, 9d));
}
}
} else if (J.Eq(J.Get(self, N.phase, ref S[855]), (Val)(2d))) { _ = to_130(J.Xn(b_122, ref S[856]), ((J.Yn(b_122, ref S[857]) + 21d) + (Lib.Sin(J.N(J.Get(self, N.t, ref S[858]))) * 0.7d)), J.Zn(b_122, ref S[859]), 2d);
_ = J.M(self, N.shoot, ref S[860], dt_118, (awake_128 && !J.T(J.Get(J.Get(G_119, N.peal, ref S[861]), N.zip, ref S[862]))), 3.2d, 14d);
if (((J.Set(self, N.ringT, ref S[866], (J.N(J.Get(self, N.ringT, ref S[865])) - J.N(dt_118))) <= 0d) && J.T(J.Get(pl_120, N.grounded, ref S[867])))) { _ = J.Set(self, N.ringT, ref S[868], 6d);
_ = J.M(self, N.ringOut, ref S[869]);
}
} else { _ = J.Set(self, N.nightT, ref S[871], J.Add(J.Get(self, N.nightT, ref S[870]), dt_118));
_ = (size_132 = 1.75d);
double y_146 = (J.Yn(b_122, ref S[872]) + 3.6d);
double sp_147 = Lib.Min(5.6d, (1d + (J.N(J.Get(self, N.nightT, ref S[873])) * 0.2d)));
Val g_148 = J.Get(self, N.last, ref S[874]);
Val big_149 = J.Get(g_148, N.comet, ref S[875]);
if ((J.N(J.Get(self, N.nightT, ref S[877])) > 3d)) { double s_150 = (J.T(big_149) ? (-3d) : sp_147);
double nx_151 = (J.Xn(p_121, ref S[878]) + (((dx_123 / d_125) * s_150) * J.N(dt_118)));
double nz_152 = (J.Zn(p_121, ref S[879]) + (((dz_124 / d_125) * s_150) * J.N(dt_118)));
if ((Lib.Hypot((nx_151 - J.Xn(b_122, ref S[882])), (nz_152 - J.Zn(b_122, ref S[883]))) < (M_world.ARENA_R_83 - 4d))) { _ = J.Set(p_121, N.x, ref S[884], nx_151);
_ = J.Set(p_121, N.z, ref S[885], nz_152);
}
}
_ = J.Set(p_121, N.y, ref S[888], (J.Yn(p_121, ref S[886]) + ((y_146 - J.Yn(p_121, ref S[887])) * Lib.Min(1d, (J.N(dt_118) * 3d)))));
if (J.T(big_149)) { _ = (size_132 = (1.45d + (Lib.Sin((J.N(J.Get(self, N.t, ref S[889])) * 34d)) * 0.04d)));
}
if ((J.N(J.Get(self, N.nightT, ref S[891])) > 6d)) { _ = J.M(self, N.shoot, ref S[892], dt_118, (awake_128 && !J.T(big_149)), 4.2d, 11d);
}
if ((((J.N(J.Get(self, N.nightT, ref S[894])) > 4d) && (J.Set(self, N.addT, ref S[898], (J.Gn(self, N.addT, ref S[897]) - J.N(dt_118))) <= 0d)) && awake_128)) { _ = J.Set(self, N.addT, ref S[899], 14d);
_ = J.M(self, N.adds, ref S[900]);
}
if (((d_125 < 4.6d) && (Math.Abs(((J.Yn(J.Get(pl_120, N.pos, ref S[904]), ref S[905]) - J.Yn(p_121, ref S[906])) + 2.5d)) < 5.5d))) { if (J.T(big_149)) { _ = J.M(self, N.hurtIt, ref S[907]);
return default(Val);
}
if ((awake_128 && (J.N(J.Get(self, N.nightT, ref S[909])) > 3d))) { _ = J.M(pl_120, N.hurt, ref S[910], p_121, G_119);
}
}
}



if (!J.Eq(J.Get(self, N.phase, ref S[911]), (Val)(1d))) { _ = J.Set(self, N.soak, ref S[912], 0d);
}
if (((J.Eq(J.Get(self, N.state, ref S[913]), (Val)("fight")) && (J.Yn(J.Get(pl_120, N.pos, ref S[917]), ref S[918]) < (J.Yn(b_122, ref S[919]) - 7d))) && !J.T(J.Get(G_119, N.peace, ref S[920])))) { double k_153 = ((M_world.ARENA_R_83 - 6d) / (J.T(out double t62, out_126) ? t62 : 1d));
_ = J.M(pl_120, N.teleport, ref S[921], J.M(J.M(v_24, N.set, ref S[922], (J.Xn(b_122, ref S[923]) + ((J.Xn(J.Get(pl_120, N.pos, ref S[924]), ref S[925]) - J.Xn(b_122, ref S[926])) * k_153)), (J.Yn(b_122, ref S[927]) + 2d), (J.Zn(b_122, ref S[928]) + ((J.Zn(J.Get(pl_120, N.pos, ref S[929]), ref S[930]) - J.Zn(b_122, ref S[931])) * k_153))), N.clone, ref S[932]), J.Get(pl_120, N.yaw, ref S[933]));
_ = J.Set(pl_120, N.iframes, ref S[934], 0d);
_ = J.M(pl_120, N.hurt, ref S[935], p_121, G_119);
_ = J.M(J.Get(pl_120, N.vel, ref S[936]), N.set, ref S[937], 0d, 6d, 0d);
_ = J.M(J.Get(G_119, N.ui, ref S[938]), N.hint, ref S[939], "The wisps catch you.", 3d);
_ = M_audio.sfx_20((Val)("wisp"), default(Val));
}
_ = J.Set(self, N.size, ref S[942], J.Add(J.Get(self, N.size, ref S[940]), (Val)(((size_132 - J.N(J.Get(self, N.size, ref S[941]))) * Lib.Min(1d, (J.N(dt_118) * 6d))))));
_ = J.M(J.Get(J.Get(self, N.obj, ref S[943]), N.scale, ref S[944]), N.setScalar, ref S[945], J.Get(self, N.size, ref S[946]));
_ = J.Set(J.Get(J.Get(self, N.core, ref S[951]), N.position, ref S[952]), N.y, ref S[953], (J.Eq(J.Get(self, N.phase, ref S[949]), (Val)(0d)) ? 2.25d : (J.Eq(J.Get(self, N.phase, ref S[950]), (Val)(2d)) ? (-2.2d) : 0d)));
_ = J.Set(J.Get(self, N.core, ref S[959]), N.visible, ref S[960], ((J.Eq(J.Get(self, N.phase, ref S[955]), (Val)(0d)) || J.Eq(J.Get(self, N.phase, ref S[956]), (Val)(2d))) || (J.Gn(self, N.hitT, ref S[958]) > 0d)));
_ = J.M(J.Get(J.Get(self, N.core, ref S[961]), N.scale, ref S[962]), N.setScalar, ref S[963], (0.75d + (Lib.Sin((J.N(J.Get(self, N.t, ref S[964])) * 6d)) * 0.08d)));
_ = J.Set(J.Get(self, N.body, ref S[969]), N.visible, ref S[970], !((J.Gn(self, N.hitT, ref S[967]) > 0.1d) && J.T((Math.Floor((J.N(J.Get(self, N.t, ref S[968])) * 24d)) % 2d))));
Val L_133 = J.Get(J.Get(self, N.sky, ref S[971]), N.great, ref S[972]);
_ = J.Set(L_133, N.ring, ref S[974], Lib.Max(0d, (J.N(J.Get(L_133, N.ring, ref S[973])) - J.N(dt_118))));
_ = J.M(J.Get(J.Get(self, N.obj, ref S[975]), N.position, ref S[976]), N.copy, ref S[977], p_121);
_ = J.Set(J.Get(J.Get(self, N.obj, ref S[980]), N.rotation, ref S[981]), N.y, ref S[982], spin_131);
_ = J.Set(J.Get(J.Get(self, N.body, ref S[990]), N.rotation, ref S[991]), N.x, ref S[992], ((J.Eq(J.Get(self, N.mode, ref S[985]), (Val)("charge")) && J.Eq(J.Get(self, N.phase, ref S[986]), (Val)(1d))) ? (J.Xn(J.Get(J.Get(self, N.body, ref S[987]), N.rotation, ref S[988]), ref S[989]) + (J.N(dt_118) * 14d)) : 0d));
_ = J.M(J.Get(J.Get(J.Get(self, N.body, ref S[993]), N.material, ref S[994]), N.emissive, ref S[995]), N.setHex, ref S[996], ((J.Gn(self, N.hitT, ref S[998]) > 0d) ? 9071312d : ((soak_129 > 0d) ? 1854080d : ((J.Eq(J.Get(self, N.mode, ref S[999]), (Val)("tell")) && J.Eq(J.Get(self, N.phase, ref S[1000]), (Val)(1d))) ? 6957664d : 1379368d))));
_ = J.M(J.Get(self, N.last, ref S[1001]), N.update, ref S[1002], dt_118);
_ = J.M(self, N.shots, ref S[1003], dt_118);
return default(Val);
}
public static Val Hush_31_adds(Val self) { Val G_154 = J.Get(self, N.G, ref S[1004]);
double n_155 = J.Len(J.M(J.Get(G_154, N.gloomlings, ref S[1005]), N.filter, ref S[1006], J.F1((_36, g_156) => (J.T(out Val t69, J.Get(g_156, N.add, ref S[1007])) ? (Val)(!J.T(J.Get(g_156, N.dead, ref S[1008]))) : t69))));
if ((n_155 > 3d)) { return default(Val);
}
{ Arr t70 = (kept167 ??= J.It(J.A((-1d), 1d))); for (int it70 = 0; it70 < t70.n; it70++) { Val s_157 = t70.a[it70];
{ Val q_158 = M_world.P_148((Val)("arena"), (J.N(s_157) * 9d), (7d * J.N(s_157)), 0d);
Val a_159 = ((Lib.Random() < 0.25d) ? J.New((Val)M_entities.Gloomwing_85, q_158, J.Get(self, N.scene, ref S[1009]), "hush") : J.New((Val)M_entities.Gloomling_79, q_158, J.Get(self, N.scene, ref S[1010]), "hush"));
_ = J.Set(a_159, N.add, ref S[1011], true);
_ = J.Set(a_159, N.reward, ref S[1012], 2d);
_ = J.Set(a_159, N.need, ref S[1013], 12d);
_ = J.Set(a_159, N.lights, ref S[1014], J.A());
_ = J.M(J.Get(J.Get(self, N.last, ref S[1015]), N.foes, ref S[1016]), N.push, ref S[1017], a_159);
_ = J.M(J.Get(G_154, N.gloomlings, ref S[1018]), N.push, ref S[1019], a_159);
_ = M_fx.burst_22(J.M(J.M(J.Get(a_159, N.pos, ref S[1020]), N.clone, ref S[1021]), N.setY, ref S[1022], (J.Yn(J.Get(a_159, N.pos, ref S[1023]), ref S[1024]) + 1d)), J.O(L16, 16d, 6967216d, 4d, 0.6d, 0.5d));
} } }
return default(Val);
}
public static Val Hush_31_shoot(Val self, Val dt_160, Val ok_161, Val every_162, Val sp_163) { if (((J.Set(self, N.orbT, ref S[1028], (J.N(J.Get(self, N.orbT, ref S[1027])) - J.N(dt_160))) <= 0d) && J.T(ok_161))) { _ = J.Set(self, N.orbT, ref S[1029], every_162);
_ = J.M(self, N.orb, ref S[1030], sp_163);
}
return default(Val);
}
public static Val Hush_31_shots(Val self, Val dt_164) { Val G_165 = J.Get(self, N.G, ref S[1031]);
Val pl_166 = J.Get(G_165, N.player, ref S[1032]);
Val b_167 = J.Get(self, N.@base, ref S[1033]);
{ double i_168 = (J.Len(J.Get(self, N.orbs, ref S[1034])) - 1d);
for (; (i_168 >= 0d); i_168--) { { Val o_169 = default(Val);
o_169 = J.At(J.Get(self, N.orbs, ref S[1035]), i_168);
_ = J.Set(o_169, N.life, ref S[1037], (J.Gn(o_169, N.life, ref S[1036]) - J.N(dt_164)));
_ = J.M(J.Get(o_169, N.pos, ref S[1038]), N.addScaledVector, ref S[1039], J.Get(o_169, N.vel, ref S[1040]), dt_164);
_ = J.M(J.Get(J.Get(o_169, N.mesh, ref S[1041]), N.position, ref S[1042]), N.copy, ref S[1043], J.Get(o_169, N.pos, ref S[1044]));
if ((Lib.Random() < (J.N(dt_164) * 30d))) { _ = M_fx.spawn_19(J.Get(o_169, N.pos, ref S[1045]), J.O(L9, 0d, 0.5d, 0d), J.O(L21, 9067760d, 0.4d, 0.4d));
}
if ((J.T(J.Get(o_169, N.back, ref S[1046])) && (J.N(J.M(J.Get(o_169, N.pos, ref S[1050]), N.distanceTo, ref S[1051], J.Get(self, N.pos, ref S[1052]))) < 3.8d))) { _ = J.Set(self, N.hitT, ref S[1053], 0d);
_ = J.M(self, N.damage, ref S[1054], 5d, J.Get(o_169, N.pos, ref S[1055]), G_165);
_ = J.M(J.Get(self, N.scene, ref S[1056]), N.remove, ref S[1057], J.Get(o_169, N.mesh, ref S[1058]));
_ = J.M(J.Get(self, N.orbs, ref S[1059]), N.splice, ref S[1060], i_168, 1d);
if ((J.T(J.Get(self, N.falling, ref S[1061])) || J.T(J.Get(self, N.dead, ref S[1062])))) { return default(Val);
}
continue;
}
bool hitP_170 = ((!J.T(J.Get(G_165, N.peace, ref S[1063])) && !J.T(J.Get(o_169, N.back, ref S[1064]))) && (J.N(J.M(J.Get(o_169, N.pos, ref S[1074]), N.distanceTo, ref S[1075], J.M(v_24, N.set, ref S[1076], J.X(J.Get(pl_166, N.pos, ref S[1077]), ref S[1078]), (J.Yn(J.Get(pl_166, N.pos, ref S[1079]), ref S[1080]) + 1d), J.Z(J.Get(pl_166, N.pos, ref S[1081]), ref S[1082])))) < 1.35d));
if (hitP_170) { _ = J.M(pl_166, N.hurt, ref S[1083], J.Get(o_169, N.pos, ref S[1084]), G_165);
}
Val blocked_171 = J.M(J.Get(G_165, N.platforms, ref S[1085]), N.some, ref S[1086], J.F1((_39, c_172) => (J.T(out Val t71, (J.T(out Val t72, (J.T(out Val t73, (J.T(out Val t74, J.Get(c_172, N.solid, ref S[1087])) ? (Val)(!J.Eq(J.Get(c_172, N.@base, ref S[1088]), default(Val))) : t74)) ? (Val)((J.Yn(J.Get(o_169, N.pos, ref S[1092]), ref S[1093]) < J.N(J.Add(J.Get(c_172, N.top, ref S[1094]), (Val)(0.3d))))) : t73)) ? (Val)((J.Yn(J.Get(o_169, N.pos, ref S[1098]), ref S[1099]) > (J.N(J.Get(c_172, N.@base, ref S[1100])) - 0.5d))) : t72)) ? (Val)(((Math.Pow((J.Xn(J.Get(o_169, N.pos, ref S[1108]), ref S[1109]) - J.Xn(c_172, ref S[1110])), 2d) + Math.Pow((J.Zn(J.Get(o_169, N.pos, ref S[1111]), ref S[1112]) - J.Zn(c_172, ref S[1113])), 2d)) < Math.Pow((J.Gn(c_172, N.r, ref S[1114]) + 0.3d), 2d))) : t71)));
if ((((hitP_170 || J.T(blocked_171)) || (J.Gn(o_169, N.life, ref S[1116]) <= 0d)) || (J.Yn(J.Get(o_169, N.pos, ref S[1125]), ref S[1126]) < (M_world.groundAt_145(J.Xn(J.Get(o_169, N.pos, ref S[1127]), ref S[1128]), J.Zn(J.Get(o_169, N.pos, ref S[1129]), ref S[1130]), (J.Yn(J.Get(o_169, N.pos, ref S[1131]), ref S[1132]) + 2d)) + 0.2d)))) { _ = M_fx.burst_22(J.Get(o_169, N.pos, ref S[1133]), J.O(L16, 14d, 9067760d, 5d, 0.5d, 0.45d));
_ = J.M(J.Get(self, N.scene, ref S[1134]), N.remove, ref S[1135], J.Get(o_169, N.mesh, ref S[1136]));
_ = J.M(J.Get(self, N.orbs, ref S[1137]), N.splice, ref S[1138], i_168, 1d);
}
} } }
{ double i_173 = (J.Len(J.Get(self, N.rings, ref S[1139])) - 1d);
for (; (i_173 >= 0d); i_173--) { { Val r_174 = J.At(J.Get(self, N.rings, ref S[1140]), i_173);
_ = J.Set(r_174, N.r, ref S[1142], (J.Gn(r_174, N.r, ref S[1141]) + (9d * J.N(dt_164))));
_ = J.M(J.Get(J.Get(r_174, N.mesh, ref S[1143]), N.scale, ref S[1144]), N.set, ref S[1145], J.Get(r_174, N.r, ref S[1146]), J.Get(r_174, N.r, ref S[1147]), 6d);
if (((((!J.T(J.Get(G_165, N.peace, ref S[1148])) && !J.T(J.Get(r_174, N.hit, ref S[1149]))) && (Math.Abs((Lib.Hypot((J.Xn(J.Get(pl_166, N.pos, ref S[1157]), ref S[1158]) - J.Xn(r_174, ref S[1159])), (J.Zn(J.Get(pl_166, N.pos, ref S[1160]), ref S[1161]) - J.Zn(r_174, ref S[1162]))) - J.Gn(r_174, N.r, ref S[1163]))) < 0.8d)) && (J.Yn(J.Get(pl_166, N.pos, ref S[1167]), ref S[1168]) < (J.Yn(b_167, ref S[1169]) + 1.1d))) && (Math.Abs((J.Yn(J.Get(pl_166, N.pos, ref S[1173]), ref S[1174]) - J.Yn(b_167, ref S[1175]))) < 3d))) { _ = J.Set(r_174, N.hit, ref S[1176], true);
_ = J.M(pl_166, N.hurt, ref S[1177], b_167, G_165);
}
if ((J.Gn(r_174, N.r, ref S[1179]) > (M_world.ARENA_R_83 + 4d))) { _ = J.M(J.Get(self, N.scene, ref S[1180]), N.remove, ref S[1181], J.Get(r_174, N.mesh, ref S[1182]));
_ = J.M(J.Get(self, N.rings, ref S[1183]), N.splice, ref S[1184], i_173, 1d);
}
} } }
return default(Val);
}
}
}
