// Written by unity/tools/translate from src/peal.js. Do not edit: change the browser game and run the tool again.
#pragma warning disable
using System;
using Unity.IL2CPP.CompilerServices;

namespace Wisp.Js {
[Il2CppSetOption(Option.NullChecks, false), Il2CppSetOption(Option.ArrayBoundsChecks, false)]
public static class M_peal {
static readonly Site[] S = new Site[743];
static readonly Lit L0 = new Lit(N.clear, N.best);
static readonly Lit L1 = new Lit(N.vertexColors, N.side);
static readonly Lit L2 = new Lit(N.color, N.flatShading);
static readonly Lit L3 = new Lit(N.great, N.pos, N.ring, N.obj);
static readonly Lit L4 = new Lit(N.n, N.color, N.speed, N.life, N.size);
static readonly Lit L5 = new Lit(N.x, N.z);
static readonly Lit L6 = new Lit(N.b, N.t);
static readonly Lit L7 = new Lit(N.n, N.color, N.speed, N.life, N.size, N.flat);
static readonly Lit L8 = new Lit(N.grounded, N.standingOn, N.launched, N.jumpsUsed, N.doubled, N.airDodges, N.airDodged, N.gustJumped, N.airT, N.coyote, N.jumpBuf, N.longJ);
static readonly Lit L9 = new Lit(N.x, N.y, N.z);
static readonly Lit L10 = new Lit(N.color, N.life, N.size, N.drag);
static readonly Lit L11 = new Lit(N.id, N.home, N.pos, N.kind, N.amp, N.obj, N.m, N.glow, N.ring, N.rung, N.ax);
public static Val v_14;
public static Val w_15;
public static double REACH_16;
public static double ZIP_17;
public static double NEED_18;
public static double WAVE_19;
public static Val TUNE_20;
public static Val KITE_21;
public static Val RUNS_22;
public static readonly Cls Peal_24 = new Cls("Peal");
static Arr kept196;
internal static bool begun;
// As before the first start: nothing of the last one is held on to.
public static void Again() { begun = false; v_14 = default(Val); w_15 = default(Val); REACH_16 = default(double); ZIP_17 = default(double); NEED_18 = default(double); WAVE_19 = default(double); TUNE_20 = default(Val); KITE_21 = default(Val); RUNS_22 = default(Val); }
public static void Init() { if (begun) return; begun = true;
M_world.Init();
M_shaders.Init();
M_fx.Init();
M_audio.Init();
M_input.Init();
M_entities.Init();
M_ui.Init();
Main();
}
static Val Main() { Val self = default(Val);
v_14 = (Val)new Three.Vector3();
w_15 = (Val)new Three.Vector3();
REACH_16 = 25d;
ZIP_17 = 40d;
NEED_18 = 8d;
WAVE_19 = 64d;
TUNE_20 = J.A(0d, 2d, 4d, 7d, 9d, 12d, 14d, 16d, 19d, 21d, 24d, 26d, 28d, 31d, 33d, 36d);
KITE_21 = J.A(14178362d, 15249466d, 4889296d, 6994026d, 11563208d);
RUNS_22 = J.A(J.A(J.A(44d, 7d, (-6d)), J.A(32d, 10d, (-18d)), J.A(18d, 11d, (-37d)), J.A(1d, 12.5d, (-39d)), J.A((-12d), 14d, (-32d))), J.A(J.A((-31d), 14d, (-34d)), J.A((-21d), 17d, (-48d), "m"), J.A((-4d), 19.5d, (-51d)), J.A(11d, 22d, (-42d))), J.A(J.A(27d, 22d, (-30d)), J.A(41d, 24d, (-19d), "s", 5d), J.A(49d, 26d, (-3d)), J.A(50d, 28d, 13d, "m"), J.A(42d, 30d, 27d, "s", 4d), J.A(29d, 32d, 37d)), J.A(J.A(3d, 32d, 46d), J.A((-14d), 35d, 44d, "m"), J.A((-29d), 38d, 32d), J.A((-38d), 41d, 14d, "s", 6d), J.A((-35d), 44d, (-6d)), J.A((-22d), 47d, (-21d), "m"), J.A((-4d), 50d, (-27d)), J.A(13d, 53d, (-21d), "s", 5d), J.A(19d, 56d, (-4d))));
Peal_24.Setup(default(Val));
Peal_24.ctor = (Fn)J.F1(Peal_24_ctor).o;
Peal_24.Getter(N.taken, J.F0(Peal_24_get_taken));
Peal_24.Getter(N.set, J.F0(Peal_24_get_set));
Peal_24.Getter(N.busy, J.F0(Peal_24_get_busy));
Peal_24.Getter(N.T, J.F0(Peal_24_get_T));
Peal_24.Getter(N.after, J.F0(Peal_24_get_after));
Peal_24.Method(N.settle, J.F0(Peal_24_settle));
Peal_24.Method(N.fireAt, J.F2(Peal_24_fireAt));
Peal_24.Method(N.waterAt, J.F0(Peal_24_waterAt));
Peal_24.Method(N.gust, J.F0(Peal_24_gust));
Peal_24.Method(N.solidHit, J.F0(Peal_24_solidHit));
Peal_24.Method(N.interact, J.F0(Peal_24_interact));
Peal_24.Method(N.targets, J.F2(Peal_24_targets));
Peal_24.Method(N.clear, J.F1(Peal_24_clear));
Peal_24.Method(N.blocked, J.F2(Peal_24_blocked));
Peal_24.Method(N.pick, J.F1(Peal_24_pick));
Peal_24.Method(N.wants, J.F0(Peal_24_wants));
Peal_24.Method(N.fling, J.F0(Peal_24_fling));
Peal_24.Method(N.drop, J.F2(Peal_24_drop));
Peal_24.Method(N.swing, J.F3(Peal_24_swing));
Peal_24.Method(N.strike, J.F1(Peal_24_strike));
Peal_24.Method(N.answer, J.F1(Peal_24_answer));
Peal_24.Method(N.update, J.F1(Peal_24_update));
return default(Val);
}
public static Val Peal_24_ctor(Val self, Val G_39) { Val c_40 = default(Val);
Val mat_41 = default(Val);
_ = J.Set(self, N.G, ref S[0], G_39);
_ = J.Set(self, N.t, ref S[1], 0d);
_ = J.Set(self, N.stage, ref S[2], 0d);
_ = J.Set(self, N.S, ref S[8], (J.T(out Val t1, J.Get(J.Get(G_39, N.state, ref S[3]), N.peal, ref S[4])) ? t1 : J.Set(J.Get(G_39, N.state, ref S[6]), N.peal, ref S[7], J.O(L0, J.A(), 0d))));
_ = J.Set(self, N.chain, ref S[9], J.A());
_ = J.Set(self, N.zip, ref S[10], Val.Null);
_ = J.Set(self, N.aim, ref S[11], Val.Null);
c_40 = J.Set(self, N.c, ref S[12], M_world.P_146((Val)("gale"), 0d, 0d, 0d));
_ = J.Set(c_40, N.y, ref S[13], 8d);
_ = J.Set(self, N.bells, ref S[14], J.A());
mat_41 = M_shaders.patchLit_16((Val)new Three.MeshLambertMaterial(J.O(L1, true, Three.DoubleSide)));
_ = J.M(RUNS_22, N.forEach, ref S[15], J.F2((_2, run_42, r_43) => J.M(run_42, N.forEach, ref S[16], J.F2((_3, p3_0, i_49) => { Val x_44 = J.At(p3_0, 0d);
Val y_45 = J.At(p3_0, 1d);
Val z_46 = J.At(p3_0, 2d);
Val kind_47 = J.At(p3_0, 3d);
Val amp_48 = J.At(p3_0, 4d);
double id_50 = J.Len(J.Get(self, N.bells, ref S[17]));
Val b_51 = makeBell_23(J.Get(G_39, N.scene, ref S[18]), mat_41, (Val)new Three.Vector3(J.Add(J.X(c_40, ref S[19]), x_44), J.Add(J.Y(c_40, ref S[20]), y_45), J.Add(J.Z(c_40, ref S[21]), z_46)), (Val)(id_50), kind_47, amp_48);
_ = J.Set(b_51, N.ax, ref S[22], Lib.Atan2((-J.N(x_44)), J.N(z_46)));
Val holder_52 = J.Get(b_51, N.obj, ref S[23]);
if ((J.Eq(kind_47, (Val)("m")) && !J.T(J.M(J.Get(J.Get(self, N.S, ref S[24]), N.clear, ref S[25]), N.includes, ref S[26], id_50)))) { _ = J.Set(b_51, N.muff, ref S[27], (Val)new Three.Mesh(muffGeo_29(), M_entities.gloomMat_58(default(Val))));
_ = J.Set(J.Get(J.Get(b_51, N.muff, ref S[30]), N.position, ref S[31]), N.y, ref S[32], (-6.2d));
_ = J.Set(J.Get(J.Get(b_51, N.muff, ref S[35]), N.userData, ref S[36]), N.crisp, ref S[37], true);
_ = J.M(holder_52, N.add, ref S[38], J.Get(b_51, N.muff, ref S[39]));
}
_ = J.M(J.Get(self, N.bells, ref S[40]), N.push, ref S[41], b_51);
return default(Val);
}))));
{ Val at_53 = J.Set(self, N.at, ref S[45], (Val)new Three.Vector3(J.X(c_40, ref S[42]), (J.Yn(c_40, ref S[43]) + 62d), J.Z(c_40, ref S[44])));
Val g_54 = (Val)new Three.Group();
_ = J.M(J.Get(g_54, N.position, ref S[46]), N.copy, ref S[47], at_53);
Val rock_55 = (Val)new Three.Mesh((Val)new Three.IcosahedronGeometry(7d, 3d), M_shaders.patchLit_16((Val)new Three.MeshLambertMaterial(J.O(L2, 9078676d, true))));
{ Val p_57 = J.Get(J.Get(J.Get(rock_55, N.geometry, ref S[48]), N.attributes, ref S[49]), N.position, ref S[50]);
{ double i_58 = 0d;
for (; (i_58 < J.N(J.Get(p_57, N.count, ref S[52]))); i_58++) { { _ = J.M(v_14, N.fromBufferAttribute, ref S[53], p_57, i_58);
double k_59 = ((1d + (Lib.Sin(((J.Xn(v_14, ref S[54]) * 1.1d) + (J.Yn(v_14, ref S[55]) * 0.7d))) * 0.12d)) + (Lib.Sin(((J.Zn(v_14, ref S[56]) * 1.7d) - J.Xn(v_14, ref S[57]))) * 0.1d));
_ = J.M(p_57, N.setXYZ, ref S[58], i_58, ((J.Xn(v_14, ref S[59]) * k_59) * 1.2d), ((J.Yn(v_14, ref S[61]) > 0d) ? (J.Yn(v_14, ref S[62]) * 0.45d) : ((J.Yn(v_14, ref S[63]) * k_59) * 0.8d)), ((J.Zn(v_14, ref S[64]) * k_59) * 1.2d));
} } }
_ = J.M(J.Get(rock_55, N.geometry, ref S[65]), N.computeVertexNormals, ref S[66]);
}
_ = J.Set(J.Get(rock_55, N.position, ref S[68]), N.y, ref S[69], 11d);
_ = J.Set(rock_55, N.castShadow, ref S[70], true);
_ = J.M(g_54, N.add, ref S[71], rock_55);
_ = J.Set(self, N.big, ref S[72], (Val)new Three.Group());
_ = J.Set(J.Get(J.Get(self, N.big, ref S[75]), N.position, ref S[76]), N.y, ref S[77], 6d);
Val bm_56 = (Val)new Three.Mesh(bigGeo_28(), mat_41);
_ = J.Set(bm_56, N.castShadow, ref S[78], true);
_ = J.Set(J.Get(bm_56, N.userData, ref S[80]), N.crisp, ref S[81], true);
_ = J.M(J.Get(self, N.big, ref S[82]), N.add, ref S[83], bm_56);
_ = J.M(g_54, N.add, ref S[84], J.Get(self, N.big, ref S[85]));
_ = J.Set(self, N.halo, ref S[86], M_fx.glowSprite_24((Val)(16767120d), 13d, 0.4d));
_ = J.M(g_54, N.add, ref S[87], J.Get(self, N.halo, ref S[88]));
_ = J.M(J.Get(G_39, N.scene, ref S[89]), N.add, ref S[90], g_54);
_ = J.Set(self, N.great, ref S[91], J.O(L3, true, at_53, 0d, g_54));
}
if (J.T(J.Get(J.Get(G_39, N.state, ref S[92]), N.heart4, ref S[93]))) { _ = J.M(self, N.settle, ref S[94]);
}
return default(Val);
}
public static Val Peal_24_get_taken(Val self) { return (Val)(((J.N(J.Get(self, N.stage, ref S[96])) > 0d) || !!J.T(J.Get(J.Get(J.Get(self, N.G, ref S[97]), N.state, ref S[98]), N.heart4, ref S[99]))));
}
public static Val Peal_24_get_set(Val self) { Val G_60 = J.Get(self, N.G, ref S[100]);
return (J.Eq(J.Get(G_60, N.level, ref S[101]), (Val)("gale")) ? self : (J.Eq(J.Get(G_60, N.level, ref S[102]), (Val)("hush")) ? J.Get(J.Get(G_60, N.hush, ref S[103]), N.belfry, ref S[104]) : Val.Null));
}
public static Val Peal_24_get_busy(Val self) { return (Val)(((J.Eq(J.Get(self, N.stage, ref S[105]), (Val)(1d)) || J.Eq(J.Get(self, N.stage, ref S[106]), (Val)(2d))) || ((J.N(J.Get(self, N.t, ref S[109])) - J.N((J.NN(out Val t11, J.Get(self, N.landT, ref S[110])) ? t11 : (Val)((-99d))))) < 6d)));
}
public static Val Peal_24_get_T(Val self) { return J.Get(self, N.at, ref S[111]);
}
public static Val Peal_24_get_after(Val self) { return (Val)("Fly");
}
public static Val Peal_24_settle(Val self) { _ = J.Set(self, N.stage, ref S[112], 3d);
{ Arr t12 = J.It(J.Get(self, N.bells, ref S[113])); for (int it12 = 0; it12 < t12.n; it12++) { Val b_61 = t12.a[it12];
{ if (J.T(J.Get(b_61, N.muff, ref S[114]))) { _ = J.M(J.Get(b_61, N.obj, ref S[115]), N.remove, ref S[116], J.Get(b_61, N.muff, ref S[117]));
_ = J.Set(b_61, N.muff, ref S[118], Val.Null);
}
} } }
return default(Val);
}
public static Val Peal_24_fireAt(Val self, Val pos_62, Val r_63) { if (!J.Eq(J.Get(J.Get(self, N.G, ref S[119]), N.level, ref S[120]), (Val)("gale"))) { return (Val)(false);
}
{ Arr t13 = J.It(J.Get(self, N.bells, ref S[121])); for (int it13 = 0; it13 < t13.n; it13++) { Val b_64 = t13.a[it13];
{ if ((J.T(J.Get(b_64, N.muff, ref S[122])) && (J.N(J.M(J.Get(b_64, N.pos, ref S[125]), N.distanceTo, ref S[126], pos_62)) < J.N(J.Add((Val)(1.4d), r_63))))) { _ = J.M(self, N.clear, ref S[127], b_64);
return (Val)(true);
}
} } }
return (Val)(false);
}
public static Val Peal_24_waterAt(Val self) { return (Val)(false);
}
public static Val Peal_24_gust(Val self) { return default(Val);
}
public static Val Peal_24_solidHit(Val self) { return (Val)(false);
}
public static Val Peal_24_interact(Val self) { return Val.Null;
}
public static Val Peal_24_targets(Val self, Val consider_65, Val wantFire_66) { if ((!J.T(wantFire_66) || !J.Eq(J.Get(J.Get(self, N.G, ref S[128]), N.level, ref S[129]), (Val)("gale")))) { return default(Val);
}
{ Arr t14 = J.It(J.Get(self, N.bells, ref S[130])); for (int it14 = 0; it14 < t14.n; it14++) { Val b_67 = t14.a[it14];
{ if (J.T(J.Get(b_67, N.muff, ref S[131]))) { _ = J.C(consider_65, J.M(J.Get(b_67, N.pos, ref S[132]), N.clone, ref S[133]), (J.T(J.Get(J.Get(J.Get(self, N.G, ref S[134]), N.player, ref S[135]), N.grounded, ref S[136])) ? 0.3d : 1.5d));
}
} } }
return default(Val);
}
public static Val Peal_24_clear(Val self, Val b_68) { _ = J.M(J.Get(b_68, N.obj, ref S[137]), N.remove, ref S[138], J.Get(b_68, N.muff, ref S[139]));
_ = J.Set(b_68, N.muff, ref S[140], Val.Null);
_ = J.M(J.Get(J.Get(self, N.S, ref S[141]), N.clear, ref S[142]), N.push, ref S[143], J.Get(b_68, N.id, ref S[144]));
_ = M_audio.sfx_20((Val)("ember"), 1d);
_ = M_audio.bell_26((Val)((J.N(J.At(TUNE_20, 3d)) - 12d)), 0.7d);
_ = M_fx.burst_22(J.Get(b_68, N.pos, ref S[145]), J.O(L4, 40d, 12160255d, 7d, 0.8d, 0.5d));
_ = J.M(J.Get(self, N.G, ref S[146]), N.save, ref S[147]);
return default(Val);
}
public static Val Peal_24_blocked(Val self, Val a_69, Val q_70) { { Arr t15 = J.It(M_world.CRESTS_80); for (int it15 = 0; it15 < t15.n; it15++) { Val c_71 = t15.a[it15];
{ double x_72 = (J.Xn(J.Get(self, N.c, ref S[148]), ref S[149]) + J.Gn(c_71, N.lx, ref S[150]));
double z_73 = (J.Zn(J.Get(self, N.c, ref S[151]), ref S[152]) + J.Gn(c_71, N.lz, ref S[153]));
double top_74 = (J.Yn(J.Get(self, N.c, ref S[154]), ref S[155]) + J.Yn(c_71, ref S[156]));
{ double k_75 = 0.15d;
for (; (k_75 < 0.95d); _ = (k_75 += 0.1d)) { { double y_76 = (J.Yn(a_69, ref S[157]) + ((J.Yn(q_70, ref S[158]) - J.Yn(a_69, ref S[159])) * k_75));
if ((((y_76 < top_74) && (y_76 > (top_74 - 5d))) && (Lib.Hypot(((J.Xn(a_69, ref S[167]) + ((J.Xn(q_70, ref S[168]) - J.Xn(a_69, ref S[169])) * k_75)) - x_72), ((J.Zn(a_69, ref S[170]) + ((J.Zn(q_70, ref S[171]) - J.Zn(a_69, ref S[172])) * k_75)) - z_73)) < J.N(J.Get(c_71, N.R, ref S[173]))))) { return (Val)(true);
}
} } }
} } }
return (Val)(false);
}
public static Val Peal_24_pick(Val self, Val input_77) { Val p_80 = default(Val);
double fx_85 = default(double);
double fz_86 = default(double);
Val best_87 = default(Val);
double bs_88 = default(double);
Val G_78 = J.Get(self, N.G, ref S[174]);
Val pl_79 = J.Get(G_78, N.player, ref S[175]);
p_80 = J.M(J.M(w_15, N.copy, ref S[176], J.Get(pl_79, N.pos, ref S[177])), N.setY, ref S[178], (J.Yn(J.Get(pl_79, N.pos, ref S[179]), ref S[180]) + 1d));
double yaw_81 = J.Gn(J.Get(G_78, N.cam, ref S[181]), N.yaw, ref S[182]);
Val mx_82 = (J.T(out Val t16, (J.NN(out Val t17, input_77) ? J.Get(t17, N.moveX, ref S[183]) : default(Val))) ? t16 : (Val)(0d));
Val my_83 = (J.T(out Val t18, (J.NN(out Val t19, input_77) ? J.Get(t19, N.moveY, ref S[184]) : default(Val))) ? t18 : (Val)(0d));
bool st_84 = (Lib.Hypot(J.N(mx_82), J.N(my_83)) > 0.35d);
fx_85 = (-Lib.Sin(yaw_81));
fz_86 = (-Lib.Cos(yaw_81));
if (st_84) { double h_91 = Lib.Hypot(J.N(mx_82), J.N(my_83));
double a_92 = (((-Lib.Sin(yaw_81)) * (-J.N(my_83))) + (Lib.Cos(yaw_81) * J.N(mx_82)));
double b_93 = (((-Lib.Cos(yaw_81)) * (-J.N(my_83))) - (Lib.Sin(yaw_81) * J.N(mx_82)));
_ = (fx_85 = (a_92 / h_91));
_ = (fz_86 = (b_93 / h_91));
}
best_87 = Val.Null;
bs_88 = 1000000000d;
Val see_89(Val b_94, Val pos_95) { double dx_96 = (J.Xn(pos_95, ref S[185]) - J.Xn(p_80, ref S[186]));
double dz_97 = (J.Zn(pos_95, ref S[187]) - J.Zn(p_80, ref S[188]));
double h_98 = Lib.Hypot(dx_96, dz_97);
double d_99 = Lib.Hypot(h_98, (J.Yn(pos_95, ref S[189]) - J.Yn(p_80, ref S[190])));
if ((((d_99 > REACH_16) || (d_99 < 1.5d)) || (J.Yn(pos_95, ref S[193]) < (J.Yn(p_80, ref S[194]) - 9d)))) { return default(Val);
}
double cs_100 = ((h_98 < 2d) ? 0.7d : (((dx_96 * fx_85) + (dz_97 * fz_86)) / h_98));
if ((cs_100 < 0.35d)) { return default(Val);
}
double s_101 = ((((d_99 * 0.5d) + ((1d - cs_100) * 26d)) + (J.T(J.M(J.Get(self, N.chain, ref S[195]), N.includes, ref S[196], b_94)) ? 40d : 0d)) - (Lib.Min(4d, (J.Yn(pos_95, ref S[197]) - J.Yn(p_80, ref S[198]))) * 0.8d));
if (((s_101 < bs_88) && !J.T(J.M(self, N.blocked, ref S[199], p_80, pos_95)))) { _ = (bs_88 = s_101);
_ = (best_87 = b_94);
}
return default(Val);
}
Val set_90 = J.Get(self, N.set, ref S[200]);
{ Arr t20 = J.It(J.Get(set_90, N.bells, ref S[201])); for (int it20 = 0; it20 < t20.n; it20++) { Val b_102 = t20.a[it20];
{ if ((!J.T(J.Get(b_102, N.muff, ref S[202])) && (J.N(J.Get(b_102, N.ring, ref S[204])) < 0.6d))) { _ = see_89(b_102, J.Get(b_102, N.pos, ref S[205]));
}
} } }
if ((J.T(J.Get(set_90, N.great, ref S[206])) && ((!J.Eq(set_90, self) || J.Eq(J.Get(self, N.stage, ref S[207]), (Val)(0d))) || J.Eq(J.Get(self, N.stage, ref S[208]), (Val)(3d))))) { _ = see_89(J.Get(set_90, N.great, ref S[209]), J.M(J.M(J.Get(J.Get(set_90, N.great, ref S[210]), N.pos, ref S[211]), N.clone, ref S[212]), N.setY, ref S[213], (J.Yn(J.Get(J.Get(set_90, N.great, ref S[214]), N.pos, ref S[215]), ref S[216]) - 1.5d)));
}
if (!J.T(J.Get(pl_79, N.grounded, ref S[217]))) { { Arr t21 = J.It(J.Get(G_78, N.gloomlings, ref S[218])); for (int it21 = 0; it21 < t21.n; it21++) { Val g_103 = t21.a[it21];
{ if (((!J.T(J.Get(g_103, N.dead, ref S[219])) && J.T(J.Get(g_103, N.hover, ref S[220]))) && J.Eq(J.Get(g_103, N.isle, ref S[221]), J.Get(G_78, N.level, ref S[222])))) { _ = see_89(g_103, J.Get(g_103, N.pos, ref S[223]));
}
} } }
}
return best_87;
}
public static Val Peal_24_wants(Val self) { Val p_105 = default(Val);
double fx_107 = default(double);
double fz_108 = default(double);
Val G_104 = J.Get(self, N.G, ref S[224]);
p_105 = J.Get(J.Get(G_104, N.player, ref S[225]), N.pos, ref S[226]);
double yaw_106 = J.Gn(J.Get(G_104, N.cam, ref S[227]), N.yaw, ref S[228]);
fx_107 = (-Lib.Sin(yaw_106));
fz_108 = (-Lib.Cos(yaw_106));
bool at_109(Val q_110, double r_111, double k_112) { double dx_113 = (J.Xn(q_110, ref S[229]) - J.Xn(p_105, ref S[230]));
double dz_114 = (J.Zn(q_110, ref S[231]) - J.Zn(p_105, ref S[232]));
double d_115 = Lib.Hypot(dx_113, dz_114);
return (((d_115 < r_111) && (Math.Abs(((J.NN(out Val t23, J.Y(q_110, ref S[236])) ? J.N(t23) : J.Yn(p_105, ref S[237])) - J.Yn(p_105, ref S[238]))) < 5d)) && ((d_115 < 2d) || ((((dx_113 * fx_107) + (dz_114 * fz_108)) / d_115) > k_112)));
}
return (J.T(out Val t24, (J.T(out Val t25, (J.T(out Val t26, J.M(J.Get(J.Get(G_104, N.quests, ref S[239]), N.boulders, ref S[240]), N.some, ref S[241], J.F1((_22, b_116) => (Val)(at_109(J.Get(b_116, N.pos, ref S[242]), 7d, 0.6d))))) ? t26 : J.M(J.Get(J.Get(G_104, N.quests, ref S[243]), N.charges, ref S[244]), N.some, ref S[245], J.F1((_23, c_117) => (Val)((((J.Eq(J.Get(c_117, N.kind, ref S[246]), (Val)("wind")) && !J.T(J.Get(J.Get(c_117, N.group, ref S[247]), N.done, ref S[248]))) && !J.T(J.Get(c_117, N.lit, ref S[249]))) && at_109(J.Get(c_117, N.pos, ref S[250]), 9d, 0.6d))))))) ? t25 : J.M((J.T(out Val t28, (J.NN(out Val t29, J.Get(G_104, N.wonders, ref S[251])) ? J.Get(t29, N.chimes, ref S[252]) : default(Val))) ? t28 : J.A()), N.some, ref S[253], J.F1((_24, c_118) => (Val)(at_109(J.Get(c_118, N.pos, ref S[254]), 9d, 0.85d)))))) ? t24 : J.M(J.Get(G_104, N.mills, ref S[255]), N.some, ref S[256], J.F1((_25, m_119) => (Val)(at_109(J.O(L5, J.X(m_119, ref S[257]), J.Z(m_119, ref S[258])), 9d, 0.6d)))));
}
public static Val Peal_24_fling(Val self) { Val G_120 = J.Get(self, N.G, ref S[259]);
Val pl_121 = J.Get(G_120, N.player, ref S[260]);
if ((((!J.T(J.Get(self, N.set, ref S[261])) || J.T((J.NN(out Val t30, J.Get(G_120, N.ray, ref S[262])) ? J.Get(t30, N.riding, ref S[263]) : default(Val)))) || J.T(J.Get(G_120, N.hang, ref S[264]))) || J.Eq(J.Get(self, N.stage, ref S[265]), (Val)(2d)))) { return (Val)(false);
}
Val b_122 = J.Get(self, N.aim, ref S[266]);
if ((!J.T(b_122) || J.T(J.Get(b_122, N.dead, ref S[267])))) { return (Val)(false);
}
if ((J.T(J.Get(pl_121, N.grounded, ref S[268])) && J.T(J.M(J.Get(G_120, N.spells, ref S[269]), N.aim, ref S[270], 11d, false)))) { return (Val)(false);
}
_ = J.Set(self, N.zip, ref S[271], J.O(L6, b_122, 0d));
_ = J.Set(G_120, N.hang, ref S[272], self);
_ = J.Set(self, N.last, ref S[273], Val.Null);
_ = J.Set(pl_121, N.gliding, ref S[274], false);
_ = M_audio.sfx_20((Val)("gust"), 1d);
_ = M_input.rumble_8(0.3d, 0.5d, 120d);
_ = M_fx.burst_22(J.Get(pl_121, N.pos, ref S[275]), J.O(L7, 26d, 13629183d, 7d, 0.5d, 0.45d, true));
return (Val)(true);
}
public static Val Peal_24_drop(Val self, Val vy_123, Val k_124) { Val G_125 = J.Get(self, N.G, ref S[276]);
Val pl_126 = J.Get(G_125, N.player, ref S[277]);
_ = J.Set(self, N.zip, ref S[278], Val.Null);
if (J.Eq(J.Get(G_125, N.hang, ref S[279]), self)) { _ = J.Set(G_125, N.hang, ref S[280], Val.Null);
}
_ = J.M(J.Get(J.Get(pl_126, N.model, ref S[281]), N.rotation, ref S[282]), N.set, ref S[283], 0d, 0d, 0d);
_ = Lib.Object_assign(pl_126, J.O(L8, false, Val.Null, true, 0d, false, 0d, false, false, 0.05d, 0d, 0d, false));
_ = J.Set(J.Get(pl_126, N.vel, ref S[285]), N.y, ref S[286], vy_123);
_ = J.Set(J.Tmp(out Val t32, J.Get(pl_126, N.vel, ref S[287])), N.x, ref S[289], (J.Xn(t32, ref S[288]) * J.N(k_124)));
_ = J.Set(J.Tmp(out Val t33, J.Get(pl_126, N.vel, ref S[290])), N.z, ref S[292], (J.Zn(t33, ref S[291]) * J.N(k_124)));
_ = J.Set(pl_126, N.flingV, ref S[297], Lib.Hypot(J.Xn(J.Get(pl_126, N.vel, ref S[293]), ref S[294]), J.Zn(J.Get(pl_126, N.vel, ref S[295]), ref S[296])));
return default(Val);
}
public static Val Peal_24_swing(Val self, Val dt_127, Val input_128, Val cam_129) { Val G_130 = J.Get(self, N.G, ref S[298]);
Val pl_131 = J.Get(G_130, N.player, ref S[299]);
Val z_132 = J.Get(self, N.zip, ref S[300]);
Val none_133 = (Val)J.O0().Spread(input_128).Put(N.pressed, (Val)J.O0());
if ((((!J.T(z_132) || !J.T(J.Get(self, N.set, ref S[301]))) || (J.T(J.Get(self, N.last, ref S[302])) && (J.N(J.M(J.Get(pl_131, N.pos, ref S[306]), N.distanceTo, ref S[307], J.Get(self, N.last, ref S[308]))) > 4d))) || J.T(J.Get(J.Get(z_132, N.b, ref S[309]), N.dead, ref S[310])))) { _ = J.Set(self, N.zip, ref S[311], Val.Null);
_ = J.Set(G_130, N.hang, ref S[312], Val.Null);
_ = J.M(pl_131, N.update, ref S[313], dt_127, input_128, J.Get(cam_129, N.yaw, ref S[314]), G_130);
return default(Val);
}
_ = J.Set(z_132, N.t, ref S[316], J.Add(J.Get(z_132, N.t, ref S[315]), dt_127));
Val b_134 = J.Get(z_132, N.b, ref S[317]);
Val to_135 = J.M(v_14, N.copy, ref S[318], J.Get(b_134, N.pos, ref S[319]));
_ = J.Set(to_135, N.y, ref S[322], (J.Yn(to_135, ref S[320]) - (J.T(J.Get(b_134, N.great, ref S[321])) ? 2.5d : 1.2d)));
_ = J.M(to_135, N.sub, ref S[323], J.Get(pl_131, N.pos, ref S[324]));
double d_136 = J.N(J.M(to_135, N.length, ref S[325]));
double sp_137 = (ZIP_17 * Lib.Min(1d, (0.5d + (J.N(J.Get(z_132, N.t, ref S[326])) * 3d))));
_ = J.M(to_135, N.divideScalar, ref S[327], (J.T(out double t34, d_136) ? t34 : 1d));
_ = J.M(J.M(J.Get(pl_131, N.vel, ref S[328]), N.copy, ref S[329], to_135), N.multiplyScalar, ref S[330], sp_137);
_ = J.Set(pl_131, N.yaw, ref S[333], Lib.Atan2(J.Xn(to_135, ref S[331]), J.Zn(to_135, ref S[332])));
if (((J.T(J.Get(J.Get(input_128, N.pressed, ref S[334]), N.dodge, ref S[335])) || J.T(J.Get(J.Get(input_128, N.pressed, ref S[336]), N.jump, ref S[337]))) || (J.N(J.Get(z_132, N.t, ref S[339])) > 1.6d))) { _ = J.M(self, N.drop, ref S[340], 9d, 0.4d);
_ = J.M(pl_131, N.update, ref S[341], dt_127, none_133, J.Get(cam_129, N.yaw, ref S[342]), G_130);
return default(Val);
}
if ((d_136 < ((sp_137 * J.N(dt_127)) + (J.T(J.Get(b_134, N.great, ref S[344])) ? 5.5d : 0.5d)))) { _ = J.M(self, N.strike, ref S[345], b_134);
_ = J.M(pl_131, N.update, ref S[346], dt_127, none_133, J.Get(cam_129, N.yaw, ref S[347]), G_130);
return default(Val);
}
_ = J.M(J.Get(pl_131, N.pos, ref S[348]), N.addScaledVector, ref S[349], to_135, (sp_137 * J.N(dt_127)));
_ = J.Set(self, N.last, ref S[352], J.M(J.Get(pl_131, N.pos, ref S[350]), N.clone, ref S[351]));
_ = J.M(pl_131, N.hangPose, ref S[353], dt_127, G_130, (0.9d - (J.Yn(to_135, ref S[354]) * 0.6d)), 0d);
_ = J.Set(pl_131, N.coyote, ref S[355], 0d);
{ double i_138 = 0d;
for (; (i_138 < 2d); i_138++) { { _ = M_fx.spawn_19(J.M(J.M(w_15, N.copy, ref S[356], J.Get(pl_131, N.pos, ref S[357])), N.setY, ref S[358], (J.Yn(J.Get(pl_131, N.pos, ref S[359]), ref S[360]) + (Lib.Random() * 1.4d))), J.O(L9, ((-J.Xn(to_135, ref S[361])) * 6d), ((-J.Yn(to_135, ref S[362])) * 6d), ((-J.Zn(to_135, ref S[363])) * 6d)), J.O(L10, 13629183d, 0.45d, 0.35d, 2d));
} } }
return default(Val);
}
public static Val Peal_24_strike(Val self, Val b_139) { Val G_140 = J.Get(self, N.G, ref S[364]);
Val pl_141 = J.Get(G_140, N.player, ref S[365]);
if (!J.T(J.M(J.Get(self, N.chain, ref S[366]), N.includes, ref S[367], b_139))) { _ = J.M(J.Get(self, N.chain, ref S[368]), N.push, ref S[369], b_139);
}
double n_142 = J.Len(J.Get(self, N.chain, ref S[370]));
_ = J.Set(J.Get(self, N.S, ref S[375]), N.best, ref S[376], Lib.Max(J.Gn(J.Get(self, N.S, ref S[372]), N.best, ref S[373]), (n_142 - (J.T(J.Get(b_139, N.great, ref S[374])) ? 1d : 0d))));
_ = J.Set(J.Get(J.Get(G_140, N.spells, ref S[379]), N.cd, ref S[380]), N.gale, ref S[381], 0.08d);
_ = J.Set(b_139, N.ring, ref S[382], 1d);
_ = M_input.rumble_8(0.4d, 0.6d, 140d);
Val set_143 = J.Get(self, N.set, ref S[383]);
if (J.T(J.Get(b_139, N.great, ref S[384]))) { if (J.T(J.Get(set_143, N.hit, ref S[385]))) { _ = J.M(set_143, N.hit, ref S[386], (n_142 - 1d));
} else { _ = J.M(self, N.answer, ref S[387], (n_142 - 1d));
}
return default(Val);
}
if (J.T(J.Get(b_139, N.hover, ref S[388]))) { _ = J.M(b_139, N.damage, ref S[389], 2d, J.Get(pl_141, N.pos, ref S[390]), G_140, 6d, true);
_ = M_audio.bell_26(J.At(TUNE_20, Lib.Min((n_142 - 1d), 15d)), 1d);
_ = M_fx.burst_22(J.Get(b_139, N.pos, ref S[391]), J.O(L4, 26d, 12160255d, 7d, 0.6d, 0.45d));
} else { _ = M_audio.bell_26(J.At(TUNE_20, Lib.Min((n_142 - 1d), 15d)), 1d);
if ((n_142 > 3d)) { _ = M_audio.bell_26((Val)((J.N(J.At(TUNE_20, Lib.Min((n_142 - 1d), 15d))) - 12d)), 0.5d);
}
_ = J.Set(b_139, N.swingT, ref S[392], 1d);
_ = M_fx.burst_22(J.Get(b_139, N.pos, ref S[393]), J.O(L4, (18d + (n_142 * 4d)), ((n_142 >= NEED_18) ? 16769162d : 14678783d), (6d + (n_142 * 0.5d)), 0.8d, 0.4d));
if (!J.T(J.Get(b_139, N.rung, ref S[394]))) { _ = J.Set(b_139, N.rung, ref S[395], true);
_ = J.M(J.Get(G_140, N.motes, ref S[396]), N.add, ref S[397], J.M(J.M(w_15, N.copy, ref S[398], J.Get(b_139, N.pos, ref S[399])), N.setY, ref S[400], (J.Yn(J.Get(b_139, N.pos, ref S[401]), ref S[402]) - 1d)), false);
}
}
Val nx_144 = (J.T(J.Get(b_139, N.hover, ref S[403])) ? Val.Null : (J.T(out Val t37, J.GetK(J.Get(set_143, N.bells, ref S[404]), J.Add(J.Get(b_139, N.id, ref S[405]), (Val)(1d)))) ? t37 : J.Get(set_143, N.great, ref S[406])));
if (J.T(nx_144)) { Val p_145 = J.Get(nx_144, N.pos, ref S[407]);
double l_146 = (J.T(out double t38, Lib.Hypot((J.Xn(p_145, ref S[408]) - J.Xn(J.Get(pl_141, N.pos, ref S[409]), ref S[410])), (J.Zn(p_145, ref S[411]) - J.Zn(J.Get(pl_141, N.pos, ref S[412]), ref S[413])))) ? t38 : 1d);
_ = J.Set(self, N.look, ref S[420], (Lib.Atan2((J.Xn(p_145, ref S[414]) - J.Xn(J.Get(pl_141, N.pos, ref S[415]), ref S[416])), (J.Zn(p_145, ref S[417]) - J.Zn(J.Get(pl_141, N.pos, ref S[418]), ref S[419]))) - Math.PI));
_ = J.Set(self, N.lookT, ref S[421], 0.8d);
_ = J.M(J.Get(pl_141, N.vel, ref S[422]), N.set, ref S[423], (((J.Xn(p_145, ref S[424]) - J.Xn(J.Get(pl_141, N.pos, ref S[425]), ref S[426])) / l_146) * 7d), 0d, (((J.Zn(p_145, ref S[427]) - J.Zn(J.Get(pl_141, N.pos, ref S[428]), ref S[429])) / l_146) * 7d));
} else { _ = J.M(J.Get(pl_141, N.vel, ref S[430]), N.multiplyScalar, ref S[431], 0.25d);
}
_ = J.M(self, N.drop, ref S[432], 13.5d, 1d);
return default(Val);
}
public static Val Peal_24_answer(Val self, Val n_147) { Val G_148 = J.Get(self, N.G, ref S[433]);
Val pl_149 = J.Get(G_148, N.player, ref S[434]);
Val out_150 = J.M(v_14, N.set, ref S[435], (J.Xn(J.Get(pl_149, N.pos, ref S[436]), ref S[437]) - J.Xn(J.Get(self, N.at, ref S[438]), ref S[439])), 0d, (J.Zn(J.Get(pl_149, N.pos, ref S[440]), ref S[441]) - J.Zn(J.Get(self, N.at, ref S[442]), ref S[443])));
if ((J.N(J.M(out_150, N.length, ref S[445])) < 0.5d)) { _ = J.M(out_150, N.set, ref S[446], 1d, 0d, 0d);
}
_ = J.M(out_150, N.normalize, ref S[447]);
if (J.Eq(J.Get(self, N.stage, ref S[448]), (Val)(3d))) { _ = M_audio.bell_26((Val)((-12d)), 1.5d);
_ = M_audio.bell_26((Val)(0d), 1d);
_ = M_audio.bell_26((Val)(7d), 0.8d);
_ = J.Set(J.Get(self, N.great, ref S[450]), N.ring, ref S[451], 1d);
_ = J.M(J.M(J.Get(pl_149, N.vel, ref S[452]), N.copy, ref S[453], out_150), N.multiplyScalar, ref S[454], 10d);
_ = J.M(self, N.drop, ref S[455], 24d, 1d);
_ = M_fx.burst_22(J.Get(self, N.at, ref S[456]), J.O(L4, 60d, 16769162d, 12d, 1.2d, 0.6d));
return default(Val);
}
if ((J.N(n_147) < NEED_18)) { _ = M_audio.bell_26((Val)((-24d)), 0.8d);
_ = J.Set(J.Get(self, N.great, ref S[458]), N.ring, ref S[459], 0.25d);
_ = J.M(J.M(J.Get(pl_149, N.vel, ref S[460]), N.copy, ref S[461], out_150), N.multiplyScalar, ref S[462], 12d);
_ = J.M(self, N.drop, ref S[463], 11d, 1d);
_ = J.M(J.Get(G_148, N.ui, ref S[464]), N.hint, ref S[465], "The great bell only hums. Ring more bells in a row before you reach it.", 5d);
return default(Val);
}
_ = J.Set(self, N.stage, ref S[466], 2d);
_ = J.Set(self, N.w, ref S[467], 0d);
Val h_151 = J.Get(G_148, N.heart4, ref S[468]);
Val S_152 = J.Get(G_148, N.state, ref S[469]);
_ = J.Set(h_151, N.awake, ref S[470], true);
_ = J.Set(S_152, N.chimes, ref S[471], J.A(1d, 1d, 1d));
_ = J.M(h_151, N.setProgress, ref S[472], 3d);
_ = J.Set(S_152, N.heart4, ref S[473], true);
{ Arr t41 = (kept196 ??= J.It(J.A((-24d), (-12d), 0d, 4d, 7d, 12d))); for (int it41 = 0; it41 < t41.n; it41++) { Val k_153 = t41.a[it41];
{ _ = M_audio.bell_26(k_153, 1.4d);
} } }
_ = M_audio.sfx_20((Val)("heart"), 1d);
_ = J.M(J.Get(G_148, N.ui, ref S[474]), N.flash, ref S[475], 0.7d, "#fff2c8");
_ = J.M(G_148, N.shake, ref S[476], 0.6d);
_ = M_input.rumble_8(1d, 1d, 700d);
_ = M_fx.burst_22(J.Get(self, N.at, ref S[477]), J.O(L4, 160d, 16769162d, 20d, 1.8d, 0.8d));
_ = J.M(J.M(J.Get(pl_149, N.vel, ref S[478]), N.copy, ref S[479], out_150), N.multiplyScalar, ref S[480], 13d);
_ = J.M(self, N.drop, ref S[481], 27d, 1d);
{ Arr t42 = J.It(J.Get(self, N.bells, ref S[482])); for (int it42 = 0; it42 < t42.n; it42++) { Val b_154 = t42.a[it42];
{ if (J.T(J.Get(b_154, N.muff, ref S[483]))) { _ = J.M(self, N.clear, ref S[484], b_154);
}
_ = J.Set(b_154, N.swingT, ref S[485], 1.6d);
} } }
_ = J.M(G_148, N.save, ref S[486]);
return default(Val);
}
public static Val Peal_24_update(Val self, Val dt_155) { Val G_156 = default(Val);
G_156 = J.Get(self, N.G, ref S[487]);
Val pl_157 = J.Get(G_156, N.player, ref S[488]);
Val p_158 = J.Get(pl_157, N.pos, ref S[489]);
Val set_159 = J.Get(self, N.set, ref S[490]);
if (!J.T(set_159)) { if (J.T(J.Get(self, N.zip, ref S[491]))) { _ = J.Set(self, N.zip, ref S[492], Val.Null);
if (J.Eq(J.Get(G_156, N.hang, ref S[493]), self)) { _ = J.Set(G_156, N.hang, ref S[494], Val.Null);
}
}
return default(Val);
}
_ = J.Set(self, N.t, ref S[496], J.Add(J.Get(self, N.t, ref S[495]), dt_155));
Val t_160 = J.Get(self, N.t, ref S[497]);
if (((J.Eq(J.Get(self, N.stage, ref S[498]), (Val)(0d)) && J.T(J.Get(J.Get(G_156, N.state, ref S[499]), N.heart4, ref S[500]))) && !J.T(J.Get(G_156, N.cut, ref S[501])))) { _ = J.M(self, N.settle, ref S[502]);
}
if (((J.T(J.Get(pl_157, N.grounded, ref S[503])) && !J.T(J.Get(self, N.zip, ref S[504]))) && J.T(J.Len(J.Get(self, N.chain, ref S[505]))))) { if (((J.Len(J.Get(self, N.chain, ref S[507])) > 3d) && !J.Eq(J.Get(self, N.stage, ref S[508]), (Val)(2d)))) { _ = M_audio.sfx_20((Val)("pop"), 1d);
}
_ = J.Set(J.Get(self, N.chain, ref S[510]), N.length, ref S[511], 0d);
}
if ((J.Gn(self, N.lookT, ref S[513]) > 0d)) { _ = J.Set(self, N.lookT, ref S[515], (J.Gn(self, N.lookT, ref S[514]) - J.N(dt_155)));
if ((Math.Abs(J.N((J.T(out Val t46, (J.NN(out Val t47, J.Get(G_156, N.input, ref S[518])) ? J.Get(t47, N.lookX, ref S[519]) : default(Val))) ? t46 : (Val)(0d)))) < 0.2d)) { double a_162 = (J.N(J.Get(self, N.look, ref S[520])) - J.Gn(J.Get(G_156, N.cam, ref S[521]), N.yaw, ref S[522]));
_ = (a_162 = Lib.Atan2(Lib.Sin(a_162), Lib.Cos(a_162)));
_ = J.Set(J.Tmp(out Val t48, J.Get(G_156, N.cam, ref S[523])), N.yaw, ref S[525], (J.Gn(t48, N.yaw, ref S[524]) + (a_162 * Lib.Min(1d, (J.N(dt_155) * 6d)))));
}
}
_ = J.Set(self, N.aim, ref S[533], (((J.T(J.Get(self, N.zip, ref S[526])) || J.T((J.NN(out Val t49, J.Get(G_156, N.ray, ref S[527])) ? J.Get(t49, N.riding, ref S[528]) : default(Val)))) || (J.T(J.Get(pl_157, N.grounded, ref S[529])) && J.T(J.M(self, N.wants, ref S[530])))) ? Val.Null : J.M(self, N.pick, ref S[531], J.Get(G_156, N.input, ref S[532]))));
{ Arr t50 = J.It(J.Get(set_159, N.bells, ref S[534])); for (int it50 = 0; it50 < t50.n; it50++) { Val b_163 = t50.a[it50];
{ _ = J.Set(b_163, N.ring, ref S[536], Lib.Max(0d, (J.N(J.Get(b_163, N.ring, ref S[535])) - (J.N(dt_155) * 0.9d))));
_ = J.Set(b_163, N.swingT, ref S[538], Lib.Max(0d, ((J.T(out double t51, J.Gn(b_163, N.swingT, ref S[537])) ? t51 : 0d) - (J.N(dt_155) * 0.5d))));
double sway_164 = (J.Eq(J.Get(b_163, N.kind, ref S[539]), (Val)("s")) ? (Math.Asin((J.N(J.Get(b_163, N.amp, ref S[540])) / 12d)) * Lib.Sin(J.N(J.Add((Val)((J.N(t_160) * 1.25d)), J.Get(b_163, N.id, ref S[541]))))) : 0d);
Val o_165 = J.Get(b_163, N.obj, ref S[542]);
_ = J.Set(J.Tmp(out Val t52, J.M(J.Get(o_165, N.position, ref S[543]), N.copy, ref S[544], J.Get(b_163, N.home, ref S[545]))), N.y, ref S[548], (J.Yn(t52, ref S[546]) + (6d + (Lib.Sin(J.N(J.Add((Val)((J.N(t_160) * 0.9d)), J.Get(b_163, N.id, ref S[547])))) * 0.35d))));
if (J.Eq(J.Get(b_163, N.kind, ref S[549]), (Val)("s"))) { _ = J.Set(J.Tmp(out Val t53, J.Get(o_165, N.position, ref S[550])), N.x, ref S[555], (J.Xn(t53, ref S[551]) + ((Lib.Cos(J.Gn(b_163, N.ax, ref S[552])) * J.N(J.Get(b_163, N.amp, ref S[553]))) * Lib.Sin(J.N(J.Add((Val)((J.N(t_160) * 1.25d)), J.Get(b_163, N.id, ref S[554])))))));
_ = J.Set(J.Tmp(out Val t54, J.Get(o_165, N.position, ref S[556])), N.z, ref S[561], (J.Zn(t54, ref S[557]) + ((Lib.Sin(J.Gn(b_163, N.ax, ref S[558])) * J.N(J.Get(b_163, N.amp, ref S[559]))) * Lib.Sin(J.N(J.Add((Val)((J.N(t_160) * 1.25d)), J.Get(b_163, N.id, ref S[560])))))));
}
_ = J.M(J.Get(o_165, N.rotation, ref S[562]), N.set, ref S[563], (Lib.Sin(J.N(J.Add((Val)((J.N(t_160) * 0.8d)), J.Get(b_163, N.id, ref S[564])))) * 0.05d), 0d, ((sway_164 * 0.4d) + ((Lib.Sin((J.N(t_160) * 13d)) * 0.35d) * J.Gn(b_163, N.swingT, ref S[565]))));
_ = J.Set(J.Tmp(out Val t55, J.M(J.Get(b_163, N.pos, ref S[566]), N.copy, ref S[567], J.Get(o_165, N.position, ref S[568]))), N.y, ref S[570], (J.Yn(t55, ref S[569]) - 6d));
_ = J.Set(J.Get(J.Get(b_163, N.m, ref S[575]), N.rotation, ref S[576]), N.y, ref S[577], ((J.N(J.Get(b_163, N.id, ref S[573])) * 1.3d) + (Lib.Sin(J.N(J.Add((Val)((J.N(t_160) * 0.5d)), J.Get(b_163, N.id, ref S[574])))) * 0.3d)));
bool on_166 = J.Eq(J.Get(self, N.aim, ref S[578]), b_163);
Val k_167 = J.M(J.Get(self, N.chain, ref S[579]), N.includes, ref S[580], b_163);
_ = J.M(J.Get(J.Get(b_163, N.glow, ref S[581]), N.scale, ref S[582]), N.setScalar, ref S[583], (on_166 ? (5.5d + (Lib.Sin((J.N(t_160) * 9d)) * 0.8d)) : (J.T(k_167) ? 4d : 1.6d)));
_ = J.Set(J.Get(J.Get(b_163, N.glow, ref S[586]), N.material, ref S[587]), N.opacity, ref S[588], (on_166 ? 0.95d : (J.T(k_167) ? 0.7d : 0.3d)));
if (J.T(J.Get(b_163, N.muff, ref S[589]))) { _ = J.Set(J.Get(J.Get(b_163, N.muff, ref S[592]), N.rotation, ref S[593]), N.y, ref S[594], (J.N(t_160) * 0.6d));
}
} } }
if (!J.Eq(set_159, self)) { return default(Val);
}
Val gb_161 = J.Get(self, N.great, ref S[595]);
_ = J.Set(gb_161, N.ring, ref S[598], Lib.Max(0d, (J.N(J.Get(gb_161, N.ring, ref S[596])) - (J.N(dt_155) * (J.Eq(J.Get(self, N.stage, ref S[597]), (Val)(2d)) ? 0.12d : 0.5d)))));
_ = J.Set(J.Get(J.Get(self, N.big, ref S[602]), N.rotation, ref S[603]), N.z, ref S[604], (((Lib.Sin((J.N(t_160) * 3.2d)) * 0.45d) * J.N(J.Get(gb_161, N.ring, ref S[601]))) + (Lib.Sin((J.N(t_160) * 0.6d)) * 0.02d)));
_ = J.M(J.Get(J.Get(self, N.halo, ref S[605]), N.scale, ref S[606]), N.setScalar, ref S[607], (J.Eq(J.Get(self, N.aim, ref S[608]), gb_161) ? (18d + (Lib.Sin((J.N(t_160) * 9d)) * 2d)) : (10d + (J.Len(J.Get(self, N.chain, ref S[609])) * 0.8d))));
_ = J.Set(J.Get(J.Get(self, N.halo, ref S[614]), N.material, ref S[615]), N.opacity, ref S[616], (J.Eq(J.Get(self, N.aim, ref S[612]), gb_161) ? 0.9d : Lib.Min(0.85d, (0.25d + (J.Len(J.Get(self, N.chain, ref S[613])) * 0.07d)))));
if (J.Eq(J.Get(self, N.stage, ref S[617]), (Val)(2d))) { Val h_168 = J.Get(G_156, N.heart4, ref S[618]);
_ = J.Set(self, N.w, ref S[620], J.Add(J.Get(self, N.w, ref S[619]), dt_155));
double k_169 = Lib.Min(1d, (J.N(J.Get(self, N.w, ref S[621])) / 7d));
_ = J.Set(h_168, N.wave, ref S[622], ((WAVE_19 * (1d - Math.Pow((1d - k_169), 2d))) * ((k_169 < 1d) ? 1.25d : 1d)));
{ Arr t61 = J.It(J.Get(G_156, N.gloomlings, ref S[623])); for (int it61 = 0; it61 < t61.n; it61++) { Val g_170 = t61.a[it61];
{ if ((((!J.T(J.Get(g_170, N.dead, ref S[624])) && J.Eq(J.Get(g_170, N.isle, ref S[625]), (Val)("gale"))) && !J.T(J.Get(g_170, N.chief, ref S[626]))) && ((k_169 == 1d) || (J.N(J.M(J.Get(g_170, N.pos, ref S[631]), N.distanceTo, ref S[632], J.Get(h_168, N.pos, ref S[633]))) < J.N(J.Get(h_168, N.wave, ref S[634])))))) { _ = J.M(g_170, N.die, ref S[635], G_156, true);
}
} } }
if ((((!J.T(J.Get(self, N.caught, ref S[636])) && (J.Yn(J.Get(pl_157, N.vel, ref S[639]), ref S[640]) < (-4d))) && !J.T(J.Get(J.Get(G_156, N.ray, ref S[641]), N.riding, ref S[642]))) && !J.Eq(J.Get(J.Get(G_156, N.ray, ref S[643]), N.mode, ref S[644]), (Val)("come")))) { _ = J.Set(self, N.caught, ref S[645], true);
if (!J.T(J.Get(J.Get(G_156, N.state, ref S[646]), N.ray, ref S[647]))) { _ = J.Set(J.Get(G_156, N.state, ref S[649]), N.ray, ref S[650], 1d);
_ = J.M(J.Get(G_156, N.ui, ref S[651]), N.banner, ref S[652], "a friend of the wind", "Loft the skyray", "It's been waiting for someone to ring that bell");
_ = Lib.setTimeout(J.F0((_32) => J.M(J.Get(G_156, N.ui, ref S[653]), N.hint, ref S[654], string.Concat(M_ui.DPAD_DOWN_6, " calls Loft, wherever you are."), 8d)), 5000d);
}
Val r_171 = J.Get(G_156, N.ray, ref S[655]);
_ = J.Set(r_171, N.yaw, ref S[657], J.Get(pl_157, N.yaw, ref S[656]));
_ = J.M(J.Get(r_171, N.from, ref S[658]), N.set, ref S[659], (J.Xn(p_158, ref S[660]) - (Lib.Sin(J.Gn(pl_157, N.yaw, ref S[661])) * 20d)), (J.Yn(p_158, ref S[662]) - 16d), (J.Zn(p_158, ref S[663]) - (Lib.Cos(J.Gn(pl_157, N.yaw, ref S[664])) * 20d)));
_ = J.Set(r_171, N.stam, ref S[665], 1d);
_ = J.Set(r_171, N.mode, ref S[666], "come");
_ = J.Set(r_171, N.t, ref S[667], 0d);
_ = M_audio.sfx_20((Val)("wisp"), 1d);
_ = J.M(G_156, N.save, ref S[668]);
}
if ((((k_169 == 1d) && J.T(J.Get(pl_157, N.grounded, ref S[669]))) && !J.T(J.Get(J.Get(G_156, N.ray, ref S[670]), N.riding, ref S[671])))) { _ = J.Set(self, N.stage, ref S[672], 3d);
_ = J.Set(self, N.landT, ref S[673], t_160);
_ = J.Set(h_168, N.wave, ref S[674], WAVE_19);
_ = J.M(pl_157, N.oneShot, ref S[675], "Cheer", 1.6d);
_ = M_audio.sfx_20((Val)("fanfare"), 1d);
_ = J.M(G_156, N.onGalecrestAwake, ref S[676]);
}
}
return default(Val);
}
public static Val makeBell_23(Val scene_30, Val mat_31, Val home_32, Val id_33, Val kind_34, Val amp_35) { Val m_36 = (Val)new Three.Mesh(bellGeo_27(J.At(KITE_21, (J.N(id_33) % 5d))), mat_31);
Val obj_37 = (Val)new Three.Group();
Val glow_38 = M_fx.glowSprite_24((Val)(16769696d), 1.6d, 0.35d);
_ = J.Set(m_36, N.castShadow, ref S[677], true);
_ = J.Set(J.Get(m_36, N.userData, ref S[679]), N.crisp, ref S[680], true);
_ = J.Set(J.Tmp(out Val t64, J.M(J.Get(obj_37, N.position, ref S[681]), N.copy, ref S[682], home_32)), N.y, ref S[684], (J.Yn(t64, ref S[683]) + 6d));
_ = J.M(obj_37, N.add, ref S[685], m_36);
_ = J.Set(J.Get(m_36, N.position, ref S[687]), N.y, ref S[688], (-6d));
_ = J.Set(J.Get(glow_38, N.position, ref S[690]), N.y, ref S[691], (-6d));
_ = J.M(obj_37, N.add, ref S[692], glow_38);
_ = J.M(scene_30, N.add, ref S[693], obj_37);
return J.O(L11, id_33, home_32, J.M(home_32, N.clone, ref S[694]), kind_34, amp_35, obj_37, m_36, glow_38, 0d, false, 0d);
}
public static Val paint_25(Val g_172, Val c_173, Val f_174) { _ = (g_172 = (J.T(J.Get(g_172, N.index, ref S[695])) ? J.M(g_172, N.toNonIndexed, ref S[696]) : g_172));
Val n_175 = J.Get(J.Get(J.Get(g_172, N.attributes, ref S[697]), N.position, ref S[698]), N.count, ref S[699]);
Val a_176 = Lib.New_Float32Array((J.N(n_175) * 3d));
Val k_177 = (Val)new Three.Color(c_173);
Val q_178 = (Val)new Three.Color();
{ double i_179 = 0d;
for (; (i_179 < J.N(n_175)); i_179++) { { _ = J.M(q_178, N.copy, ref S[700], k_177);
if (J.T(f_174)) { _ = J.M(q_178, N.multiplyScalar, ref S[701], J.C(f_174, J.M(J.Get(J.Get(g_172, N.attributes, ref S[702]), N.position, ref S[703]), N.getX, ref S[704], i_179), J.M(J.Get(J.Get(g_172, N.attributes, ref S[705]), N.position, ref S[706]), N.getY, ref S[707], i_179)));
}
_ = J.M(a_176, N.set, ref S[708], J.A(J.Get(q_178, N.r, ref S[709]), J.Get(q_178, N.g, ref S[710]), J.Get(q_178, N.b, ref S[711])), (i_179 * 3d));
} } }
_ = J.M(g_172, N.setAttribute, ref S[712], "color", (Val)new Three.BufferAttribute(a_176, 3d));
_ = J.M(g_172, N.deleteAttribute, ref S[713], "uv");
return g_172;
}
public static Val profile_26(double k_180) => (Val)new Three.LatheGeometry(J.M(J.A(J.A(0.05d, 0.62d), J.A(0.24d, 0.6d), J.A(0.34d, 0.45d), J.A(0.4d, 0.1d), J.A(0.5d, (-0.25d)), J.A(0.72d, (-0.55d)), J.A(0.76d, (-0.68d)), J.A(0.66d, (-0.66d)), J.A(0.5d, (-0.35d))), N.map, ref S[714], J.F1((_36, p36_0) => { Val x_181 = J.At(p36_0, 0d);
Val y_182 = J.At(p36_0, 1d);
return (Val)new Three.Vector2((J.N(x_181) * k_180), (J.N(y_182) * k_180)); })), 20d);
public static Val bellGeo_27(Val col_183) { Val kite_184 = (Val)new Three.BufferGeometry();
_ = J.M(kite_184, N.setAttribute, ref S[715], "position", (Val)new Three.Float32BufferAttribute(J.A(0d, 1.7d, 0d, (-1.2d), 0.3d, 0.1d, 0d, 0d, 0.4d, 0d, 1.7d, 0d, 0d, 0d, 0.4d, 1.2d, 0.3d, 0.1d, (-1.2d), 0.3d, 0.1d, 0d, (-1.9d), 0d, 0d, 0d, 0.4d, 0d, 0d, 0.4d, 0d, (-1.9d), 0d, 1.2d, 0.3d, 0.1d), 3d));
_ = J.M(kite_184, N.setAttribute, ref S[716], "uv", (Val)new Three.Float32BufferAttribute(J.M(Lib.New_Array(24d), N.fill, ref S[717], 0d), 2d));
_ = J.M(kite_184, N.computeVertexNormals, ref S[718]);
_ = J.M(kite_184, N.rotateX, ref S[719], (-0.5d));
_ = J.M(kite_184, N.translate, ref S[720], 0d, 6.2d, 0d);
Val parts_185 = J.A(paint_25(kite_184, col_183, J.F1((_38, x_186) => (Val)(((J.N(x_186) > 0.01d) ? 1.15d : ((J.N(x_186) < (-0.01d)) ? 0.85d : 1d))))), paint_25(J.M((Val)new Three.CylinderGeometry(0.035d, 0.035d, 5.5d, 5d), N.translate, ref S[721], 0d, 3.3d, 0d), (Val)(6967344d), default(Val)), paint_25(profile_26(1.25d), (Val)(13146696d), default(Val)), paint_25(J.M((Val)new Three.SphereGeometry(0.2d, 10d, 8d), N.translate, ref S[722], 0d, (-0.85d), 0d), (Val)(8018472d), default(Val)));
{ double i_187 = 0d;
for (; (i_187 < 4d); i_187++) { { _ = J.M(parts_185, N.push, ref S[723], paint_25(J.M(J.M((Val)new Three.ConeGeometry(0.22d, 0.5d, 4d), N.rotateZ, ref S[724], (J.T((i_187 % 2d)) ? 1.57d : (-1.57d))), N.translate, ref S[725], (0.3d * Lib.Sin((i_187 * 1.7d))), (3.9d - (i_187 * 0.55d)), ((-0.9d) - (i_187 * 0.1d))), col_183, default(Val)));
} } }
return Three.mergeGeometries(parts_185);
}
public static Val bigGeo_28() { return Three.mergeGeometries(J.A(paint_25(J.M(profile_26(5d), N.translate, ref S[726], 0d, (-5.5d), 0d), (Val)(13672512d), default(Val)), paint_25(J.M((Val)new Three.SphereGeometry(0.9d, 16d, 12d), N.translate, ref S[727], 0d, (-9.2d), 0d), (Val)(8018472d), default(Val)), paint_25((Val)new Three.CylinderGeometry(0.25d, 0.25d, 5d, 8d), (Val)(5917242d), default(Val)), paint_25(J.M(J.M((Val)new Three.TorusGeometry(2.05d, 0.2d, 8d, 28d), N.rotateX, ref S[728], (Math.PI / 2d)), N.translate, ref S[729], 0d, (-5.2d), 0d), (Val)(10119720d), default(Val))));
}
public static Val muffGeo_29() { Val g_188 = (Val)new Three.IcosahedronGeometry(1.35d, 3d);
Val p_189 = J.Get(J.Get(g_188, N.attributes, ref S[730]), N.position, ref S[731]);
{ double i_190 = 0d;
for (; (i_190 < J.N(J.Get(p_189, N.count, ref S[733]))); i_190++) { { _ = J.M(v_14, N.fromBufferAttribute, ref S[734], p_189, i_190);
double k_191 = (1d + (Lib.Max(0d, ((Lib.Sin((J.Xn(v_14, ref S[735]) * 5d)) * Lib.Sin(((J.Yn(v_14, ref S[736]) * 4d) + 1d))) * Lib.Sin((J.Zn(v_14, ref S[737]) * 5d)))) * 0.7d));
_ = J.M(p_189, N.setXYZ, ref S[738], i_190, (J.Xn(v_14, ref S[739]) * k_191), (J.Yn(v_14, ref S[740]) * k_191), (J.Zn(v_14, ref S[741]) * k_191));
} } }
_ = J.M(g_188, N.computeVertexNormals, ref S[742]);
return g_188;
}
}
}
