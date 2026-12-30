// Written by unity/tools/translate from src/peal.js. Do not edit: change the browser game and run the tool again.
#pragma warning disable
using System;
using Unity.IL2CPP.CompilerServices;

namespace Wisp.Js {
[Il2CppSetOption(Option.NullChecks, false), Il2CppSetOption(Option.ArrayBoundsChecks, false)]
public static class M_peal {
static readonly Site[] S = new Site[766];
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
public static Val v_15;
public static Val w_16;
public static double REACH_17;
public static double ZIP_18;
public static double NEED_19;
public static double WAVE_20;
public static Val TUNE_21;
public static Val KITE_22;
public static Val RUNS_23;
public static readonly Cls Peal_25 = new Cls("Peal");
static Arr kept210;
internal static bool begun;
// As before the first start: nothing of the last one is held on to.
public static void Again() { begun = false; v_15 = default(Val); w_16 = default(Val); REACH_17 = default(double); ZIP_18 = default(double); NEED_19 = default(double); WAVE_20 = default(double); TUNE_21 = default(Val); KITE_22 = default(Val); RUNS_23 = default(Val); }
public static void Init() { if (begun) return; begun = true;
M_world.Init();
M_shaders.Init();
M_fx.Init();
M_audio.Init();
M_input.Init();
M_entities.Init();
M_ui.Init();
M_road.Init();
Main();
}
static Val Main() { Val self = default(Val);
v_15 = (Val)new Three.Vector3();
w_16 = (Val)new Three.Vector3();
REACH_17 = 25d;
ZIP_18 = 40d;
NEED_19 = 8d;
WAVE_20 = 64d;
TUNE_21 = J.A(0d, 2d, 4d, 7d, 9d, 12d, 14d, 16d, 19d, 21d, 24d, 26d, 28d, 31d, 33d, 36d);
KITE_22 = J.A(14178362d, 15249466d, 4889296d, 6994026d, 11563208d);
RUNS_23 = J.A(J.A(J.A(44d, 7d, (-6d)), J.A(32d, 10d, (-18d)), J.A(18d, 11d, (-37d)), J.A(1d, 12.5d, (-39d)), J.A((-12d), 14d, (-32d))), J.A(J.A((-31d), 14d, (-34d)), J.A((-21d), 17d, (-48d), "m"), J.A((-4d), 19.5d, (-51d)), J.A(11d, 22d, (-42d))), J.A(J.A(27d, 22d, (-30d)), J.A(41d, 24d, (-19d), "s", 5d), J.A(49d, 26d, (-3d)), J.A(50d, 28d, 13d, "m"), J.A(42d, 30d, 27d, "s", 4d), J.A(29d, 32d, 37d)), J.A(J.A(3d, 32d, 46d), J.A((-14d), 35d, 44d, "m"), J.A((-29d), 38d, 32d), J.A((-38d), 41d, 14d, "s", 6d), J.A((-35d), 44d, (-6d)), J.A((-22d), 47d, (-21d), "m"), J.A((-4d), 50d, (-27d)), J.A(13d, 53d, (-21d), "s", 5d), J.A(19d, 56d, (-4d))));
Peal_25.Setup(default(Val));
Peal_25.ctor = (Fn)J.F1(Peal_25_ctor).o;
Peal_25.Getter(N.taken, J.F0(Peal_25_get_taken));
Peal_25.Getter(N.set, J.F0(Peal_25_get_set));
Peal_25.Getter(N.busy, J.F0(Peal_25_get_busy));
Peal_25.Getter(N.T, J.F0(Peal_25_get_T));
Peal_25.Getter(N.after, J.F0(Peal_25_get_after));
Peal_25.Method(N.settle, J.F0(Peal_25_settle));
Peal_25.Method(N.fireAt, J.F2(Peal_25_fireAt));
Peal_25.Method(N.waterAt, J.F0(Peal_25_waterAt));
Peal_25.Method(N.gust, J.F0(Peal_25_gust));
Peal_25.Method(N.solidHit, J.F0(Peal_25_solidHit));
Peal_25.Method(N.interact, J.F0(Peal_25_interact));
Peal_25.Method(N.targets, J.F2(Peal_25_targets));
Peal_25.Method(N.clear, J.F1(Peal_25_clear));
Peal_25.Method(N.blocked, J.F2(Peal_25_blocked));
Peal_25.Method(N.pick, J.F1(Peal_25_pick));
Peal_25.Method(N.wants, J.F0(Peal_25_wants));
Peal_25.Method(N.fling, J.F0(Peal_25_fling));
Peal_25.Method(N.drop, J.F2(Peal_25_drop));
Peal_25.Method(N.swing, J.F3(Peal_25_swing));
Peal_25.Method(N.strike, J.F1(Peal_25_strike));
Peal_25.Method(N.answer, J.F1(Peal_25_answer));
Peal_25.Method(N.update, J.F1(Peal_25_update));
return default(Val);
}
public static Val Peal_25_ctor(Val self, Val G_40) { Val c_41 = default(Val);
Val mat_42 = default(Val);
_ = J.Set(self, N.G, ref S[0], G_40);
_ = J.Set(self, N.t, ref S[1], 0d);
_ = J.Set(self, N.stage, ref S[2], 0d);
_ = J.Set(self, N.S, ref S[8], (J.T(out Val t1, J.Get(J.Get(G_40, N.state, ref S[3]), N.peal, ref S[4])) ? t1 : J.Set(J.Get(G_40, N.state, ref S[6]), N.peal, ref S[7], J.O(L0, J.A(), 0d))));
_ = J.Set(self, N.chain, ref S[9], J.A());
_ = J.Set(self, N.zip, ref S[10], Val.Null);
_ = J.Set(self, N.aim, ref S[11], Val.Null);
c_41 = J.Set(self, N.c, ref S[12], M_world.P_147((Val)("gale"), 0d, 0d, 0d));
_ = J.Set(c_41, N.y, ref S[13], 8d);
_ = J.Set(self, N.bells, ref S[14], J.A());
mat_42 = M_shaders.patchLit_16((Val)new Three.MeshLambertMaterial(J.O(L1, true, Three.DoubleSide)));
_ = J.M(RUNS_23, N.forEach, ref S[15], J.F2((_2, run_43, r_44) => J.M(run_43, N.forEach, ref S[16], J.F2((_3, p3_0, i_50) => { Val x_45 = J.At(p3_0, 0d);
Val y_46 = J.At(p3_0, 1d);
Val z_47 = J.At(p3_0, 2d);
Val kind_48 = J.At(p3_0, 3d);
Val amp_49 = J.At(p3_0, 4d);
double id_51 = J.Len(J.Get(self, N.bells, ref S[17]));
Val b_52 = makeBell_24(J.Get(G_40, N.scene, ref S[18]), mat_42, (Val)new Three.Vector3(J.Add(J.X(c_41, ref S[19]), x_45), J.Add(J.Y(c_41, ref S[20]), y_46), J.Add(J.Z(c_41, ref S[21]), z_47)), (Val)(id_51), kind_48, amp_49);
_ = J.Set(b_52, N.ax, ref S[22], Lib.Atan2((-J.N(x_45)), J.N(z_47)));
Val holder_53 = J.Get(b_52, N.obj, ref S[23]);
if ((J.Eq(kind_48, (Val)("m")) && !J.T(J.M(J.Get(J.Get(self, N.S, ref S[24]), N.clear, ref S[25]), N.includes, ref S[26], id_51)))) { _ = J.Set(b_52, N.muff, ref S[27], (Val)new Three.Mesh(muffGeo_30(), M_entities.gloomMat_58(default(Val))));
_ = J.Set(J.Get(J.Get(b_52, N.muff, ref S[30]), N.position, ref S[31]), N.y, ref S[32], (-6.2d));
_ = J.Set(J.Get(J.Get(b_52, N.muff, ref S[35]), N.userData, ref S[36]), N.crisp, ref S[37], true);
_ = J.M(holder_53, N.add, ref S[38], J.Get(b_52, N.muff, ref S[39]));
}
_ = J.M(J.Get(self, N.bells, ref S[40]), N.push, ref S[41], b_52);
return default(Val);
}))));
{ Val at_54 = J.Set(self, N.at, ref S[45], (Val)new Three.Vector3(J.X(c_41, ref S[42]), (J.Yn(c_41, ref S[43]) + 62d), J.Z(c_41, ref S[44])));
Val g_55 = (Val)new Three.Group();
_ = J.M(J.Get(g_55, N.position, ref S[46]), N.copy, ref S[47], at_54);
Val rock_56 = (Val)new Three.Mesh((Val)new Three.IcosahedronGeometry(7d, 3d), M_shaders.patchLit_16((Val)new Three.MeshLambertMaterial(J.O(L2, 9078676d, true))));
{ Val p_58 = J.Get(J.Get(J.Get(rock_56, N.geometry, ref S[48]), N.attributes, ref S[49]), N.position, ref S[50]);
{ double i_59 = 0d;
for (; (i_59 < J.N(J.Get(p_58, N.count, ref S[52]))); i_59++) { { _ = J.M(v_15, N.fromBufferAttribute, ref S[53], p_58, i_59);
double k_60 = ((1d + (Lib.Sin(((J.Xn(v_15, ref S[54]) * 1.1d) + (J.Yn(v_15, ref S[55]) * 0.7d))) * 0.12d)) + (Lib.Sin(((J.Zn(v_15, ref S[56]) * 1.7d) - J.Xn(v_15, ref S[57]))) * 0.1d));
_ = J.M(p_58, N.setXYZ, ref S[58], i_59, ((J.Xn(v_15, ref S[59]) * k_60) * 1.2d), ((J.Yn(v_15, ref S[61]) > 0d) ? (J.Yn(v_15, ref S[62]) * 0.45d) : ((J.Yn(v_15, ref S[63]) * k_60) * 0.8d)), ((J.Zn(v_15, ref S[64]) * k_60) * 1.2d));
} } }
_ = J.M(J.Get(rock_56, N.geometry, ref S[65]), N.computeVertexNormals, ref S[66]);
}
_ = J.Set(J.Get(rock_56, N.position, ref S[68]), N.y, ref S[69], 11d);
_ = J.Set(rock_56, N.castShadow, ref S[70], true);
_ = J.M(g_55, N.add, ref S[71], rock_56);
_ = J.Set(self, N.big, ref S[72], (Val)new Three.Group());
_ = J.Set(J.Get(J.Get(self, N.big, ref S[75]), N.position, ref S[76]), N.y, ref S[77], 6d);
Val bm_57 = (Val)new Three.Mesh(bigGeo_29(), mat_42);
_ = J.Set(bm_57, N.castShadow, ref S[78], true);
_ = J.Set(J.Get(bm_57, N.userData, ref S[80]), N.crisp, ref S[81], true);
_ = J.M(J.Get(self, N.big, ref S[82]), N.add, ref S[83], bm_57);
_ = J.M(g_55, N.add, ref S[84], J.Get(self, N.big, ref S[85]));
_ = J.Set(self, N.piece, ref S[86], M_road.chunk_26(1.5d, 11d));
_ = J.Set(J.Get(J.Get(self, N.piece, ref S[89]), N.userData, ref S[90]), N.global, ref S[91], false);
_ = J.Set(J.Get(J.Get(self, N.piece, ref S[94]), N.position, ref S[95]), N.y, ref S[96], (-8.6d));
_ = J.M(J.Get(self, N.big, ref S[97]), N.add, ref S[98], J.Get(self, N.piece, ref S[99]));
_ = J.Set(self, N.halo, ref S[100], M_fx.glowSprite_24((Val)(16767120d), 13d, 0.4d));
_ = J.M(g_55, N.add, ref S[101], J.Get(self, N.halo, ref S[102]));
_ = J.M(J.Get(G_40, N.scene, ref S[103]), N.add, ref S[104], g_55);
_ = J.Set(self, N.great, ref S[105], J.O(L3, true, at_54, 0d, g_55));
}
if (J.T(J.Get(J.Get(G_40, N.state, ref S[106]), N.heart4, ref S[107]))) { _ = J.M(self, N.settle, ref S[108]);
}
return default(Val);
}
public static Val Peal_25_get_taken(Val self) { return (Val)(((J.N(J.Get(self, N.stage, ref S[110])) > 0d) || !!J.T(J.Get(J.Get(J.Get(self, N.G, ref S[111]), N.state, ref S[112]), N.heart4, ref S[113]))));
}
public static Val Peal_25_get_set(Val self) { Val G_61 = J.Get(self, N.G, ref S[114]);
return (J.Eq(J.Get(G_61, N.level, ref S[115]), (Val)("gale")) ? self : (J.Eq(J.Get(G_61, N.level, ref S[116]), (Val)("hush")) ? J.Get(J.Get(G_61, N.hush, ref S[117]), N.belfry, ref S[118]) : Val.Null));
}
public static Val Peal_25_get_busy(Val self) { return (Val)(((J.Eq(J.Get(self, N.stage, ref S[119]), (Val)(1d)) || J.Eq(J.Get(self, N.stage, ref S[120]), (Val)(2d))) || ((J.N(J.Get(self, N.t, ref S[123])) - J.N((J.NN(out Val t13, J.Get(self, N.landT, ref S[124])) ? t13 : (Val)((-99d))))) < 6d)));
}
public static Val Peal_25_get_T(Val self) { return J.Get(self, N.at, ref S[125]);
}
public static Val Peal_25_get_after(Val self) { return (Val)("Fly");
}
public static Val Peal_25_settle(Val self) { _ = J.Set(self, N.stage, ref S[126], 3d);
_ = J.Set(J.Get(self, N.piece, ref S[128]), N.visible, ref S[129], false);
{ Arr t15 = J.It(J.Get(self, N.bells, ref S[130])); for (int it15 = 0; it15 < t15.n; it15++) { Val b_62 = t15.a[it15];
{ if (J.T(J.Get(b_62, N.muff, ref S[131]))) { _ = J.M(J.Get(b_62, N.obj, ref S[132]), N.remove, ref S[133], J.Get(b_62, N.muff, ref S[134]));
_ = J.Set(b_62, N.muff, ref S[135], Val.Null);
}
} } }
return default(Val);
}
public static Val Peal_25_fireAt(Val self, Val pos_63, Val r_64) { if (!J.Eq(J.Get(J.Get(self, N.G, ref S[136]), N.level, ref S[137]), (Val)("gale"))) { return (Val)(false);
}
{ Arr t16 = J.It(J.Get(self, N.bells, ref S[138])); for (int it16 = 0; it16 < t16.n; it16++) { Val b_65 = t16.a[it16];
{ if ((J.T(J.Get(b_65, N.muff, ref S[139])) && (J.N(J.M(J.Get(b_65, N.pos, ref S[142]), N.distanceTo, ref S[143], pos_63)) < J.N(J.Add((Val)(1.4d), r_64))))) { _ = J.M(self, N.clear, ref S[144], b_65);
return (Val)(true);
}
} } }
return (Val)(false);
}
public static Val Peal_25_waterAt(Val self) { return (Val)(false);
}
public static Val Peal_25_gust(Val self) { return default(Val);
}
public static Val Peal_25_solidHit(Val self) { return (Val)(false);
}
public static Val Peal_25_interact(Val self) { return Val.Null;
}
public static Val Peal_25_targets(Val self, Val consider_66, Val wantFire_67) { if ((!J.T(wantFire_67) || !J.Eq(J.Get(J.Get(self, N.G, ref S[145]), N.level, ref S[146]), (Val)("gale")))) { return default(Val);
}
{ Arr t17 = J.It(J.Get(self, N.bells, ref S[147])); for (int it17 = 0; it17 < t17.n; it17++) { Val b_68 = t17.a[it17];
{ if (J.T(J.Get(b_68, N.muff, ref S[148]))) { _ = J.C(consider_66, J.M(J.Get(b_68, N.pos, ref S[149]), N.clone, ref S[150]), (J.T(J.Get(J.Get(J.Get(self, N.G, ref S[151]), N.player, ref S[152]), N.grounded, ref S[153])) ? 0.3d : 1.5d));
}
} } }
return default(Val);
}
public static Val Peal_25_clear(Val self, Val b_69) { _ = J.M(J.Get(b_69, N.obj, ref S[154]), N.remove, ref S[155], J.Get(b_69, N.muff, ref S[156]));
_ = J.Set(b_69, N.muff, ref S[157], Val.Null);
_ = J.M(J.Get(J.Get(self, N.S, ref S[158]), N.clear, ref S[159]), N.push, ref S[160], J.Get(b_69, N.id, ref S[161]));
_ = M_audio.sfx_20((Val)("ember"), default(Val));
_ = M_audio.bell_26((Val)((J.N(J.At(TUNE_21, 3d)) - 12d)), 0.7d);
_ = M_fx.burst_22(J.Get(b_69, N.pos, ref S[162]), J.O(L4, 40d, 12160255d, 7d, 0.8d, 0.5d));
_ = J.M(J.Get(self, N.G, ref S[163]), N.save, ref S[164]);
return default(Val);
}
public static Val Peal_25_blocked(Val self, Val a_70, Val q_71) { { Arr t18 = J.It(M_world.CRESTS_81); for (int it18 = 0; it18 < t18.n; it18++) { Val c_72 = t18.a[it18];
{ double x_73 = (J.Xn(J.Get(self, N.c, ref S[165]), ref S[166]) + J.Gn(c_72, N.lx, ref S[167]));
double z_74 = (J.Zn(J.Get(self, N.c, ref S[168]), ref S[169]) + J.Gn(c_72, N.lz, ref S[170]));
double top_75 = (J.Yn(J.Get(self, N.c, ref S[171]), ref S[172]) + J.Yn(c_72, ref S[173]));
{ double k_76 = 0.15d;
for (; (k_76 < 0.95d); _ = (k_76 += 0.1d)) { { double y_77 = (J.Yn(a_70, ref S[174]) + ((J.Yn(q_71, ref S[175]) - J.Yn(a_70, ref S[176])) * k_76));
if ((((y_77 < top_75) && (y_77 > (top_75 - 5d))) && (Lib.Hypot(((J.Xn(a_70, ref S[184]) + ((J.Xn(q_71, ref S[185]) - J.Xn(a_70, ref S[186])) * k_76)) - x_73), ((J.Zn(a_70, ref S[187]) + ((J.Zn(q_71, ref S[188]) - J.Zn(a_70, ref S[189])) * k_76)) - z_74)) < J.N(J.Get(c_72, N.R, ref S[190]))))) { return (Val)(true);
}
} } }
} } }
return (Val)(false);
}
public static Val Peal_25_pick(Val self, Val input_78) { Val p_81 = default(Val);
double fx_86 = default(double);
double fz_87 = default(double);
Val best_88 = default(Val);
double bs_89 = default(double);
Val G_79 = J.Get(self, N.G, ref S[191]);
Val pl_80 = J.Get(G_79, N.player, ref S[192]);
p_81 = J.M(J.M(w_16, N.copy, ref S[193], J.Get(pl_80, N.pos, ref S[194])), N.setY, ref S[195], (J.Yn(J.Get(pl_80, N.pos, ref S[196]), ref S[197]) + 1d));
double yaw_82 = J.Gn(J.Get(G_79, N.cam, ref S[198]), N.yaw, ref S[199]);
Val mx_83 = (J.T(out Val t19, (J.NN(out Val t20, input_78) ? J.Get(t20, N.moveX, ref S[200]) : default(Val))) ? t19 : (Val)(0d));
Val my_84 = (J.T(out Val t21, (J.NN(out Val t22, input_78) ? J.Get(t22, N.moveY, ref S[201]) : default(Val))) ? t21 : (Val)(0d));
bool st_85 = (Lib.Hypot(J.N(mx_83), J.N(my_84)) > 0.35d);
fx_86 = (-Lib.Sin(yaw_82));
fz_87 = (-Lib.Cos(yaw_82));
if (st_85) { double h_92 = Lib.Hypot(J.N(mx_83), J.N(my_84));
double a_93 = (((-Lib.Sin(yaw_82)) * (-J.N(my_84))) + (Lib.Cos(yaw_82) * J.N(mx_83)));
double b_94 = (((-Lib.Cos(yaw_82)) * (-J.N(my_84))) - (Lib.Sin(yaw_82) * J.N(mx_83)));
_ = (fx_86 = (a_93 / h_92));
_ = (fz_87 = (b_94 / h_92));
}
best_88 = Val.Null;
bs_89 = 1000000000d;
Val see_90(Val b_95, Val pos_96) { double dx_97 = (J.Xn(pos_96, ref S[202]) - J.Xn(p_81, ref S[203]));
double dz_98 = (J.Zn(pos_96, ref S[204]) - J.Zn(p_81, ref S[205]));
double h_99 = Lib.Hypot(dx_97, dz_98);
double d_100 = Lib.Hypot(h_99, (J.Yn(pos_96, ref S[206]) - J.Yn(p_81, ref S[207])));
if ((((d_100 > REACH_17) || (d_100 < 1.5d)) || (J.Yn(pos_96, ref S[210]) < (J.Yn(p_81, ref S[211]) - 9d)))) { return default(Val);
}
double cs_101 = ((h_99 < 2d) ? 0.7d : (((dx_97 * fx_86) + (dz_98 * fz_87)) / h_99));
if ((cs_101 < 0.35d)) { return default(Val);
}
double s_102 = ((((d_100 * 0.5d) + ((1d - cs_101) * 26d)) + (J.T(J.M(J.Get(self, N.chain, ref S[212]), N.includes, ref S[213], b_95)) ? 40d : 0d)) - (Lib.Min(4d, (J.Yn(pos_96, ref S[214]) - J.Yn(p_81, ref S[215]))) * 0.8d));
if (((s_102 < bs_89) && !J.T(J.M(self, N.blocked, ref S[216], p_81, pos_96)))) { _ = (bs_89 = s_102);
_ = (best_88 = b_95);
}
return default(Val);
}
Val set_91 = J.Get(self, N.set, ref S[217]);
{ Arr t23 = J.It(J.Get(set_91, N.bells, ref S[218])); for (int it23 = 0; it23 < t23.n; it23++) { Val b_103 = t23.a[it23];
{ if ((!J.T(J.Get(b_103, N.muff, ref S[219])) && (J.N(J.Get(b_103, N.ring, ref S[221])) < 0.6d))) { _ = see_90(b_103, J.Get(b_103, N.pos, ref S[222]));
}
} } }
if ((J.T(J.Get(set_91, N.great, ref S[223])) && ((!J.Eq(set_91, self) || J.Eq(J.Get(self, N.stage, ref S[224]), (Val)(0d))) || J.Eq(J.Get(self, N.stage, ref S[225]), (Val)(3d))))) { _ = see_90(J.Get(set_91, N.great, ref S[226]), J.M(J.M(J.Get(J.Get(set_91, N.great, ref S[227]), N.pos, ref S[228]), N.clone, ref S[229]), N.setY, ref S[230], (J.Yn(J.Get(J.Get(set_91, N.great, ref S[231]), N.pos, ref S[232]), ref S[233]) - 1.5d)));
}
if (!J.T(J.Get(pl_80, N.grounded, ref S[234]))) { { Arr t24 = J.It(J.Get(G_79, N.gloomlings, ref S[235])); for (int it24 = 0; it24 < t24.n; it24++) { Val g_104 = t24.a[it24];
{ if (((!J.T(J.Get(g_104, N.dead, ref S[236])) && J.T(J.Get(g_104, N.hover, ref S[237]))) && J.Eq(J.Get(g_104, N.isle, ref S[238]), J.Get(G_79, N.level, ref S[239])))) { _ = see_90(g_104, J.Get(g_104, N.pos, ref S[240]));
}
} } }
}
return best_88;
}
public static Val Peal_25_wants(Val self) { Val p_106 = default(Val);
double fx_108 = default(double);
double fz_109 = default(double);
Val G_105 = J.Get(self, N.G, ref S[241]);
p_106 = J.Get(J.Get(G_105, N.player, ref S[242]), N.pos, ref S[243]);
double yaw_107 = J.Gn(J.Get(G_105, N.cam, ref S[244]), N.yaw, ref S[245]);
fx_108 = (-Lib.Sin(yaw_107));
fz_109 = (-Lib.Cos(yaw_107));
bool at_110(Val q_111, double r_112, double k_113) { double dx_114 = (J.Xn(q_111, ref S[246]) - J.Xn(p_106, ref S[247]));
double dz_115 = (J.Zn(q_111, ref S[248]) - J.Zn(p_106, ref S[249]));
double d_116 = Lib.Hypot(dx_114, dz_115);
return (((d_116 < r_112) && (Math.Abs(((J.NN(out Val t26, J.Y(q_111, ref S[253])) ? J.N(t26) : J.Yn(p_106, ref S[254])) - J.Yn(p_106, ref S[255]))) < 5d)) && ((d_116 < 2d) || ((((dx_114 * fx_108) + (dz_115 * fz_109)) / d_116) > k_113)));
}
return (J.T(out Val t27, (J.T(out Val t28, (J.T(out Val t29, J.M(J.Get(J.Get(G_105, N.quests, ref S[256]), N.boulders, ref S[257]), N.some, ref S[258], J.F1((_22, b_117) => (Val)(at_110(J.Get(b_117, N.pos, ref S[259]), 7d, 0.6d))))) ? t29 : J.M(J.Get(J.Get(G_105, N.quests, ref S[260]), N.charges, ref S[261]), N.some, ref S[262], J.F1((_23, c_118) => (Val)((((J.Eq(J.Get(c_118, N.kind, ref S[263]), (Val)("wind")) && !J.T(J.Get(J.Get(c_118, N.group, ref S[264]), N.done, ref S[265]))) && !J.T(J.Get(c_118, N.lit, ref S[266]))) && at_110(J.Get(c_118, N.pos, ref S[267]), 9d, 0.6d))))))) ? t28 : J.M((J.T(out Val t31, (J.NN(out Val t32, J.Get(G_105, N.wonders, ref S[268])) ? J.Get(t32, N.chimes, ref S[269]) : default(Val))) ? t31 : J.A()), N.some, ref S[270], J.F1((_24, c_119) => (Val)(at_110(J.Get(c_119, N.pos, ref S[271]), 9d, 0.85d)))))) ? t27 : J.M(J.Get(G_105, N.mills, ref S[272]), N.some, ref S[273], J.F1((_25, m_120) => (Val)(at_110(J.O(L5, J.X(m_120, ref S[274]), J.Z(m_120, ref S[275])), 9d, 0.6d)))));
}
public static Val Peal_25_fling(Val self) { Val G_121 = J.Get(self, N.G, ref S[276]);
Val pl_122 = J.Get(G_121, N.player, ref S[277]);
if ((((!J.T(J.Get(self, N.set, ref S[278])) || J.T((J.NN(out Val t33, J.Get(G_121, N.ray, ref S[279])) ? J.Get(t33, N.riding, ref S[280]) : default(Val)))) || J.T(J.Get(G_121, N.hang, ref S[281]))) || J.Eq(J.Get(self, N.stage, ref S[282]), (Val)(2d)))) { return (Val)(false);
}
Val b_123 = J.Get(self, N.aim, ref S[283]);
if ((!J.T(b_123) || J.T(J.Get(b_123, N.dead, ref S[284])))) { return (Val)(false);
}
if ((J.T(J.Get(pl_122, N.grounded, ref S[285])) && J.T(J.M(J.Get(G_121, N.spells, ref S[286]), N.aim, ref S[287], 11d, false)))) { return (Val)(false);
}
_ = J.Set(self, N.zip, ref S[288], J.O(L6, b_123, 0d));
_ = J.Set(G_121, N.hang, ref S[289], self);
_ = J.Set(self, N.last, ref S[290], Val.Null);
_ = J.Set(pl_122, N.gliding, ref S[291], false);
_ = M_audio.sfx_20((Val)("gust"), default(Val));
_ = M_input.rumble_8(0.3d, 0.5d, 120d);
_ = M_fx.burst_22(J.Get(pl_122, N.pos, ref S[292]), J.O(L7, 26d, 13629183d, 7d, 0.5d, 0.45d, true));
return (Val)(true);
}
public static Val Peal_25_drop(Val self, Val vy_124, Val k_125) { Val G_126 = J.Get(self, N.G, ref S[293]);
Val pl_127 = J.Get(G_126, N.player, ref S[294]);
_ = J.Set(self, N.zip, ref S[295], Val.Null);
if (J.Eq(J.Get(G_126, N.hang, ref S[296]), self)) { _ = J.Set(G_126, N.hang, ref S[297], Val.Null);
}
_ = J.M(J.Get(J.Get(pl_127, N.model, ref S[298]), N.rotation, ref S[299]), N.set, ref S[300], 0d, 0d, 0d);
_ = Lib.Object_assign(pl_127, J.O(L8, false, Val.Null, true, 0d, false, 0d, false, false, 0.05d, 0d, 0d, false));
_ = J.Set(J.Get(pl_127, N.vel, ref S[302]), N.y, ref S[303], vy_124);
_ = J.Set(J.Tmp(out Val t35, J.Get(pl_127, N.vel, ref S[304])), N.x, ref S[306], (J.Xn(t35, ref S[305]) * J.N(k_125)));
_ = J.Set(J.Tmp(out Val t36, J.Get(pl_127, N.vel, ref S[307])), N.z, ref S[309], (J.Zn(t36, ref S[308]) * J.N(k_125)));
_ = J.Set(pl_127, N.flingV, ref S[314], Lib.Hypot(J.Xn(J.Get(pl_127, N.vel, ref S[310]), ref S[311]), J.Zn(J.Get(pl_127, N.vel, ref S[312]), ref S[313])));
return default(Val);
}
public static Val Peal_25_swing(Val self, Val dt_128, Val input_129, Val cam_130) { Val G_131 = J.Get(self, N.G, ref S[315]);
Val pl_132 = J.Get(G_131, N.player, ref S[316]);
Val z_133 = J.Get(self, N.zip, ref S[317]);
Val none_134 = (Val)J.O0().Spread(input_129).Put(N.pressed, (Val)J.O0());
if ((((!J.T(z_133) || !J.T(J.Get(self, N.set, ref S[318]))) || (J.T(J.Get(self, N.last, ref S[319])) && (J.N(J.M(J.Get(pl_132, N.pos, ref S[323]), N.distanceTo, ref S[324], J.Get(self, N.last, ref S[325]))) > 4d))) || J.T(J.Get(J.Get(z_133, N.b, ref S[326]), N.dead, ref S[327])))) { _ = J.Set(self, N.zip, ref S[328], Val.Null);
_ = J.Set(G_131, N.hang, ref S[329], Val.Null);
_ = J.M(pl_132, N.update, ref S[330], dt_128, input_129, J.Get(cam_130, N.yaw, ref S[331]), G_131);
return default(Val);
}
_ = J.Set(z_133, N.t, ref S[333], J.Add(J.Get(z_133, N.t, ref S[332]), dt_128));
Val b_135 = J.Get(z_133, N.b, ref S[334]);
Val to_136 = J.M(v_15, N.copy, ref S[335], J.Get(b_135, N.pos, ref S[336]));
_ = J.Set(to_136, N.y, ref S[339], (J.Yn(to_136, ref S[337]) - (J.T(J.Get(b_135, N.great, ref S[338])) ? 2.5d : 1.2d)));
_ = J.M(to_136, N.sub, ref S[340], J.Get(pl_132, N.pos, ref S[341]));
double d_137 = J.N(J.M(to_136, N.length, ref S[342]));
double sp_138 = (ZIP_18 * Lib.Min(1d, (0.5d + (J.N(J.Get(z_133, N.t, ref S[343])) * 3d))));
_ = J.M(to_136, N.divideScalar, ref S[344], (J.T(out double t37, d_137) ? t37 : 1d));
_ = J.M(J.M(J.Get(pl_132, N.vel, ref S[345]), N.copy, ref S[346], to_136), N.multiplyScalar, ref S[347], sp_138);
_ = J.Set(pl_132, N.yaw, ref S[350], Lib.Atan2(J.Xn(to_136, ref S[348]), J.Zn(to_136, ref S[349])));
if (((J.T(J.Get(J.Get(input_129, N.pressed, ref S[351]), N.dodge, ref S[352])) || J.T(J.Get(J.Get(input_129, N.pressed, ref S[353]), N.jump, ref S[354]))) || (J.N(J.Get(z_133, N.t, ref S[356])) > 1.6d))) { _ = J.M(self, N.drop, ref S[357], 9d, 0.4d);
_ = J.M(pl_132, N.update, ref S[358], dt_128, none_134, J.Get(cam_130, N.yaw, ref S[359]), G_131);
return default(Val);
}
if ((d_137 < ((sp_138 * J.N(dt_128)) + (J.T(J.Get(b_135, N.great, ref S[361])) ? 5.5d : 0.5d)))) { _ = J.M(self, N.strike, ref S[362], b_135);
_ = J.M(pl_132, N.update, ref S[363], dt_128, none_134, J.Get(cam_130, N.yaw, ref S[364]), G_131);
return default(Val);
}
_ = J.M(J.Get(pl_132, N.pos, ref S[365]), N.addScaledVector, ref S[366], to_136, (sp_138 * J.N(dt_128)));
_ = J.Set(self, N.last, ref S[369], J.M(J.Get(pl_132, N.pos, ref S[367]), N.clone, ref S[368]));
_ = J.M(pl_132, N.hangPose, ref S[370], dt_128, G_131, (0.9d - (J.Yn(to_136, ref S[371]) * 0.6d)), 0d);
_ = J.Set(pl_132, N.coyote, ref S[372], 0d);
{ double i_139 = 0d;
for (; (i_139 < 2d); i_139++) { { _ = M_fx.spawn_19(J.M(J.M(w_16, N.copy, ref S[373], J.Get(pl_132, N.pos, ref S[374])), N.setY, ref S[375], (J.Yn(J.Get(pl_132, N.pos, ref S[376]), ref S[377]) + (Lib.Random() * 1.4d))), J.O(L9, ((-J.Xn(to_136, ref S[378])) * 6d), ((-J.Yn(to_136, ref S[379])) * 6d), ((-J.Zn(to_136, ref S[380])) * 6d)), J.O(L10, 13629183d, 0.45d, 0.35d, 2d));
} } }
return default(Val);
}
public static Val Peal_25_strike(Val self, Val b_140) { Val G_141 = J.Get(self, N.G, ref S[381]);
Val pl_142 = J.Get(G_141, N.player, ref S[382]);
if (!J.T(J.M(J.Get(self, N.chain, ref S[383]), N.includes, ref S[384], b_140))) { _ = J.M(J.Get(self, N.chain, ref S[385]), N.push, ref S[386], b_140);
}
double n_143 = J.Len(J.Get(self, N.chain, ref S[387]));
_ = J.Set(J.Get(self, N.S, ref S[392]), N.best, ref S[393], Lib.Max(J.Gn(J.Get(self, N.S, ref S[389]), N.best, ref S[390]), (n_143 - (J.T(J.Get(b_140, N.great, ref S[391])) ? 1d : 0d))));
_ = J.Set(J.Get(J.Get(G_141, N.spells, ref S[396]), N.cd, ref S[397]), N.gale, ref S[398], 0.08d);
_ = J.Set(b_140, N.ring, ref S[399], 1d);
_ = M_input.rumble_8(0.4d, 0.6d, 140d);
Val set_144 = J.Get(self, N.set, ref S[400]);
if (J.T(J.Get(b_140, N.great, ref S[401]))) { if (J.T(J.Get(set_144, N.hit, ref S[402]))) { _ = J.M(set_144, N.hit, ref S[403], (n_143 - 1d));
} else { _ = J.M(self, N.answer, ref S[404], (n_143 - 1d));
}
return default(Val);
}
if (J.T(J.Get(b_140, N.hover, ref S[405]))) { _ = J.M(b_140, N.damage, ref S[406], 2d, J.Get(pl_142, N.pos, ref S[407]), G_141, 6d, true);
_ = M_audio.bell_26(J.At(TUNE_21, Lib.Min((n_143 - 1d), 15d)), 1d);
_ = M_fx.burst_22(J.Get(b_140, N.pos, ref S[408]), J.O(L4, 26d, 12160255d, 7d, 0.6d, 0.45d));
} else { _ = M_audio.bell_26(J.At(TUNE_21, Lib.Min((n_143 - 1d), 15d)), 1d);
if ((n_143 > 3d)) { _ = M_audio.bell_26((Val)((J.N(J.At(TUNE_21, Lib.Min((n_143 - 1d), 15d))) - 12d)), 0.5d);
}
_ = J.Set(b_140, N.swingT, ref S[409], 1d);
_ = M_fx.burst_22(J.Get(b_140, N.pos, ref S[410]), J.O(L4, (18d + (n_143 * 4d)), ((n_143 >= NEED_19) ? 16769162d : 14678783d), (6d + (n_143 * 0.5d)), 0.8d, 0.4d));
if (!J.T(J.Get(b_140, N.rung, ref S[411]))) { _ = J.Set(b_140, N.rung, ref S[412], true);
_ = J.M(J.Get(G_141, N.motes, ref S[413]), N.add, ref S[414], J.M(J.M(w_16, N.copy, ref S[415], J.Get(b_140, N.pos, ref S[416])), N.setY, ref S[417], (J.Yn(J.Get(b_140, N.pos, ref S[418]), ref S[419]) - 1d)), false);
}
}
Val nx_145 = (J.T(J.Get(b_140, N.hover, ref S[420])) ? Val.Null : (J.T(out Val t40, J.GetK(J.Get(set_144, N.bells, ref S[421]), J.Add(J.Get(b_140, N.id, ref S[422]), (Val)(1d)))) ? t40 : J.Get(set_144, N.great, ref S[423])));
if (J.T(nx_145)) { Val p_146 = J.Get(nx_145, N.pos, ref S[424]);
double l_147 = (J.T(out double t41, Lib.Hypot((J.Xn(p_146, ref S[425]) - J.Xn(J.Get(pl_142, N.pos, ref S[426]), ref S[427])), (J.Zn(p_146, ref S[428]) - J.Zn(J.Get(pl_142, N.pos, ref S[429]), ref S[430])))) ? t41 : 1d);
_ = J.Set(self, N.look, ref S[437], (Lib.Atan2((J.Xn(p_146, ref S[431]) - J.Xn(J.Get(pl_142, N.pos, ref S[432]), ref S[433])), (J.Zn(p_146, ref S[434]) - J.Zn(J.Get(pl_142, N.pos, ref S[435]), ref S[436]))) - Math.PI));
_ = J.Set(self, N.lookT, ref S[438], 0.8d);
_ = J.M(J.Get(pl_142, N.vel, ref S[439]), N.set, ref S[440], (((J.Xn(p_146, ref S[441]) - J.Xn(J.Get(pl_142, N.pos, ref S[442]), ref S[443])) / l_147) * 7d), 0d, (((J.Zn(p_146, ref S[444]) - J.Zn(J.Get(pl_142, N.pos, ref S[445]), ref S[446])) / l_147) * 7d));
} else { _ = J.M(J.Get(pl_142, N.vel, ref S[447]), N.multiplyScalar, ref S[448], 0.25d);
}
_ = J.M(self, N.drop, ref S[449], 13.5d, 1d);
return default(Val);
}
public static Val Peal_25_answer(Val self, Val n_148) { Val G_149 = J.Get(self, N.G, ref S[450]);
Val pl_150 = J.Get(G_149, N.player, ref S[451]);
Val out_151 = J.M(v_15, N.set, ref S[452], (J.Xn(J.Get(pl_150, N.pos, ref S[453]), ref S[454]) - J.Xn(J.Get(self, N.at, ref S[455]), ref S[456])), 0d, (J.Zn(J.Get(pl_150, N.pos, ref S[457]), ref S[458]) - J.Zn(J.Get(self, N.at, ref S[459]), ref S[460])));
if ((J.N(J.M(out_151, N.length, ref S[462])) < 0.5d)) { _ = J.M(out_151, N.set, ref S[463], 1d, 0d, 0d);
}
_ = J.M(out_151, N.normalize, ref S[464]);
if (J.Eq(J.Get(self, N.stage, ref S[465]), (Val)(3d))) { _ = M_audio.bell_26((Val)((-12d)), 1.5d);
_ = M_audio.bell_26((Val)(0d), 1d);
_ = M_audio.bell_26((Val)(7d), 0.8d);
_ = J.Set(J.Get(self, N.great, ref S[467]), N.ring, ref S[468], 1d);
_ = J.M(J.M(J.Get(pl_150, N.vel, ref S[469]), N.copy, ref S[470], out_151), N.multiplyScalar, ref S[471], 10d);
_ = J.M(self, N.drop, ref S[472], 24d, 1d);
_ = M_fx.burst_22(J.Get(self, N.at, ref S[473]), J.O(L4, 60d, 16769162d, 12d, 1.2d, 0.6d));
return default(Val);
}
if ((J.N(n_148) < NEED_19)) { _ = M_audio.bell_26((Val)((-24d)), 0.8d);
_ = J.Set(J.Get(self, N.great, ref S[475]), N.ring, ref S[476], 0.25d);
_ = J.M(J.M(J.Get(pl_150, N.vel, ref S[477]), N.copy, ref S[478], out_151), N.multiplyScalar, ref S[479], 12d);
_ = J.M(self, N.drop, ref S[480], 11d, 1d);
_ = J.M(J.Get(G_149, N.ui, ref S[481]), N.hint, ref S[482], "The great bell only hums. Ring more bells in a row before you reach it.", 5d);
return default(Val);
}
_ = J.Set(self, N.stage, ref S[483], 2d);
_ = J.Set(self, N.w, ref S[484], 0d);
Val h_152 = J.Get(G_149, N.heart4, ref S[485]);
Val S_153 = J.Get(G_149, N.state, ref S[486]);
_ = J.Set(h_152, N.awake, ref S[487], true);
_ = J.Set(S_153, N.chimes, ref S[488], J.A(1d, 1d, 1d));
_ = J.M(h_152, N.setProgress, ref S[489], 3d);
_ = J.Set(S_153, N.heart4, ref S[490], true);
{ Arr t44 = (kept210 ??= J.It(J.A((-24d), (-12d), 0d, 4d, 7d, 12d))); for (int it44 = 0; it44 < t44.n; it44++) { Val k_154 = t44.a[it44];
{ _ = M_audio.bell_26(k_154, 1.4d);
} } }
_ = M_audio.sfx_20((Val)("heart"), default(Val));
_ = J.M(J.Get(G_149, N.ui, ref S[491]), N.flash, ref S[492], 0.7d, "#fff2c8");
_ = J.M(G_149, N.shake, ref S[493], 0.6d);
_ = M_input.rumble_8(1d, 1d, 700d);
_ = M_fx.burst_22(J.Get(self, N.at, ref S[494]), J.O(L4, 160d, 16769162d, 20d, 1.8d, 0.8d));
_ = J.Set(J.Get(self, N.piece, ref S[496]), N.visible, ref S[497], false);
_ = J.Set(J.Get(G_149, N.road, ref S[499]), N.holding, ref S[500], true);
_ = J.M(J.M(J.Get(pl_150, N.vel, ref S[501]), N.copy, ref S[502], out_151), N.multiplyScalar, ref S[503], 13d);
_ = J.M(self, N.drop, ref S[504], 27d, 1d);
{ Arr t47 = J.It(J.Get(self, N.bells, ref S[505])); for (int it47 = 0; it47 < t47.n; it47++) { Val b_155 = t47.a[it47];
{ if (J.T(J.Get(b_155, N.muff, ref S[506]))) { _ = J.M(self, N.clear, ref S[507], b_155);
}
_ = J.Set(b_155, N.swingT, ref S[508], 1.6d);
} } }
_ = J.M(G_149, N.save, ref S[509]);
return default(Val);
}
public static Val Peal_25_update(Val self, Val dt_156) { Val G_157 = default(Val);
G_157 = J.Get(self, N.G, ref S[510]);
Val pl_158 = J.Get(G_157, N.player, ref S[511]);
Val p_159 = J.Get(pl_158, N.pos, ref S[512]);
Val set_160 = J.Get(self, N.set, ref S[513]);
if (!J.T(set_160)) { if (J.T(J.Get(self, N.zip, ref S[514]))) { _ = J.Set(self, N.zip, ref S[515], Val.Null);
if (J.Eq(J.Get(G_157, N.hang, ref S[516]), self)) { _ = J.Set(G_157, N.hang, ref S[517], Val.Null);
}
}
return default(Val);
}
_ = J.Set(self, N.t, ref S[519], J.Add(J.Get(self, N.t, ref S[518]), dt_156));
Val t_161 = J.Get(self, N.t, ref S[520]);
if (((J.Eq(J.Get(self, N.stage, ref S[521]), (Val)(0d)) && J.T(J.Get(J.Get(G_157, N.state, ref S[522]), N.heart4, ref S[523]))) && !J.T(J.Get(G_157, N.cut, ref S[524])))) { _ = J.M(self, N.settle, ref S[525]);
}
if (((J.T(J.Get(pl_158, N.grounded, ref S[526])) && !J.T(J.Get(self, N.zip, ref S[527]))) && J.T(J.Len(J.Get(self, N.chain, ref S[528]))))) { if (((J.Len(J.Get(self, N.chain, ref S[530])) > 3d) && !J.Eq(J.Get(self, N.stage, ref S[531]), (Val)(2d)))) { _ = M_audio.sfx_20((Val)("pop"), default(Val));
}
_ = J.Set(J.Get(self, N.chain, ref S[533]), N.length, ref S[534], 0d);
}
if ((J.Gn(self, N.lookT, ref S[536]) > 0d)) { _ = J.Set(self, N.lookT, ref S[538], (J.Gn(self, N.lookT, ref S[537]) - J.N(dt_156)));
if ((Math.Abs(J.N((J.T(out Val t51, (J.NN(out Val t52, J.Get(G_157, N.input, ref S[541])) ? J.Get(t52, N.lookX, ref S[542]) : default(Val))) ? t51 : (Val)(0d)))) < 0.2d)) { double a_163 = (J.N(J.Get(self, N.look, ref S[543])) - J.Gn(J.Get(G_157, N.cam, ref S[544]), N.yaw, ref S[545]));
_ = (a_163 = Lib.Atan2(Lib.Sin(a_163), Lib.Cos(a_163)));
_ = J.Set(J.Tmp(out Val t53, J.Get(G_157, N.cam, ref S[546])), N.yaw, ref S[548], (J.Gn(t53, N.yaw, ref S[547]) + (a_163 * Lib.Min(1d, (J.N(dt_156) * 6d)))));
}
}
_ = J.Set(self, N.aim, ref S[556], (((J.T(J.Get(self, N.zip, ref S[549])) || J.T((J.NN(out Val t54, J.Get(G_157, N.ray, ref S[550])) ? J.Get(t54, N.riding, ref S[551]) : default(Val)))) || (J.T(J.Get(pl_158, N.grounded, ref S[552])) && J.T(J.M(self, N.wants, ref S[553])))) ? Val.Null : J.M(self, N.pick, ref S[554], J.Get(G_157, N.input, ref S[555]))));
{ Arr t55 = J.It(J.Get(set_160, N.bells, ref S[557])); for (int it55 = 0; it55 < t55.n; it55++) { Val b_164 = t55.a[it55];
{ _ = J.Set(b_164, N.ring, ref S[559], Lib.Max(0d, (J.N(J.Get(b_164, N.ring, ref S[558])) - (J.N(dt_156) * 0.9d))));
_ = J.Set(b_164, N.swingT, ref S[561], Lib.Max(0d, ((J.T(out double t56, J.Gn(b_164, N.swingT, ref S[560])) ? t56 : 0d) - (J.N(dt_156) * 0.5d))));
double sway_165 = (J.Eq(J.Get(b_164, N.kind, ref S[562]), (Val)("s")) ? (Math.Asin((J.N(J.Get(b_164, N.amp, ref S[563])) / 12d)) * Lib.Sin(J.N(J.Add((Val)((J.N(t_161) * 1.25d)), J.Get(b_164, N.id, ref S[564]))))) : 0d);
Val o_166 = J.Get(b_164, N.obj, ref S[565]);
_ = J.Set(J.Tmp(out Val t57, J.M(J.Get(o_166, N.position, ref S[566]), N.copy, ref S[567], J.Get(b_164, N.home, ref S[568]))), N.y, ref S[571], (J.Yn(t57, ref S[569]) + (6d + (Lib.Sin(J.N(J.Add((Val)((J.N(t_161) * 0.9d)), J.Get(b_164, N.id, ref S[570])))) * 0.35d))));
if (J.Eq(J.Get(b_164, N.kind, ref S[572]), (Val)("s"))) { _ = J.Set(J.Tmp(out Val t58, J.Get(o_166, N.position, ref S[573])), N.x, ref S[578], (J.Xn(t58, ref S[574]) + ((Lib.Cos(J.Gn(b_164, N.ax, ref S[575])) * J.N(J.Get(b_164, N.amp, ref S[576]))) * Lib.Sin(J.N(J.Add((Val)((J.N(t_161) * 1.25d)), J.Get(b_164, N.id, ref S[577])))))));
_ = J.Set(J.Tmp(out Val t59, J.Get(o_166, N.position, ref S[579])), N.z, ref S[584], (J.Zn(t59, ref S[580]) + ((Lib.Sin(J.Gn(b_164, N.ax, ref S[581])) * J.N(J.Get(b_164, N.amp, ref S[582]))) * Lib.Sin(J.N(J.Add((Val)((J.N(t_161) * 1.25d)), J.Get(b_164, N.id, ref S[583])))))));
}
_ = J.M(J.Get(o_166, N.rotation, ref S[585]), N.set, ref S[586], (Lib.Sin(J.N(J.Add((Val)((J.N(t_161) * 0.8d)), J.Get(b_164, N.id, ref S[587])))) * 0.05d), 0d, ((sway_165 * 0.4d) + ((Lib.Sin((J.N(t_161) * 13d)) * 0.35d) * J.Gn(b_164, N.swingT, ref S[588]))));
_ = J.Set(J.Tmp(out Val t60, J.M(J.Get(b_164, N.pos, ref S[589]), N.copy, ref S[590], J.Get(o_166, N.position, ref S[591]))), N.y, ref S[593], (J.Yn(t60, ref S[592]) - 6d));
_ = J.Set(J.Get(J.Get(b_164, N.m, ref S[598]), N.rotation, ref S[599]), N.y, ref S[600], ((J.N(J.Get(b_164, N.id, ref S[596])) * 1.3d) + (Lib.Sin(J.N(J.Add((Val)((J.N(t_161) * 0.5d)), J.Get(b_164, N.id, ref S[597])))) * 0.3d)));
bool on_167 = J.Eq(J.Get(self, N.aim, ref S[601]), b_164);
Val k_168 = J.M(J.Get(self, N.chain, ref S[602]), N.includes, ref S[603], b_164);
_ = J.M(J.Get(J.Get(b_164, N.glow, ref S[604]), N.scale, ref S[605]), N.setScalar, ref S[606], (on_167 ? (5.5d + (Lib.Sin((J.N(t_161) * 9d)) * 0.8d)) : (J.T(k_168) ? 4d : 1.6d)));
_ = J.Set(J.Get(J.Get(b_164, N.glow, ref S[609]), N.material, ref S[610]), N.opacity, ref S[611], (on_167 ? 0.95d : (J.T(k_168) ? 0.7d : 0.3d)));
if (J.T(J.Get(b_164, N.muff, ref S[612]))) { _ = J.Set(J.Get(J.Get(b_164, N.muff, ref S[615]), N.rotation, ref S[616]), N.y, ref S[617], (J.N(t_161) * 0.6d));
}
} } }
if (!J.Eq(set_160, self)) { return default(Val);
}
Val gb_162 = J.Get(self, N.great, ref S[618]);
_ = J.Set(gb_162, N.ring, ref S[621], Lib.Max(0d, (J.N(J.Get(gb_162, N.ring, ref S[619])) - (J.N(dt_156) * (J.Eq(J.Get(self, N.stage, ref S[620]), (Val)(2d)) ? 0.12d : 0.5d)))));
_ = J.Set(J.Get(J.Get(self, N.big, ref S[625]), N.rotation, ref S[626]), N.z, ref S[627], (((Lib.Sin((J.N(t_161) * 3.2d)) * 0.45d) * J.N(J.Get(gb_162, N.ring, ref S[624]))) + (Lib.Sin((J.N(t_161) * 0.6d)) * 0.02d)));
_ = J.M(J.Get(J.Get(self, N.halo, ref S[628]), N.scale, ref S[629]), N.setScalar, ref S[630], (J.Eq(J.Get(self, N.aim, ref S[631]), gb_162) ? (18d + (Lib.Sin((J.N(t_161) * 9d)) * 2d)) : (10d + (J.Len(J.Get(self, N.chain, ref S[632])) * 0.8d))));
_ = J.Set(J.Get(J.Get(self, N.halo, ref S[637]), N.material, ref S[638]), N.opacity, ref S[639], (J.Eq(J.Get(self, N.aim, ref S[635]), gb_162) ? 0.9d : Lib.Min(0.85d, (0.25d + (J.Len(J.Get(self, N.chain, ref S[636])) * 0.07d)))));
if (J.Eq(J.Get(self, N.stage, ref S[640]), (Val)(2d))) { Val h_169 = J.Get(G_157, N.heart4, ref S[641]);
_ = J.Set(self, N.w, ref S[643], J.Add(J.Get(self, N.w, ref S[642]), dt_156));
double k_170 = Lib.Min(1d, (J.N(J.Get(self, N.w, ref S[644])) / 7d));
_ = J.Set(h_169, N.wave, ref S[645], ((WAVE_20 * (1d - Math.Pow((1d - k_170), 2d))) * ((k_170 < 1d) ? 1.25d : 1d)));
{ Arr t66 = J.It(J.Get(G_157, N.gloomlings, ref S[646])); for (int it66 = 0; it66 < t66.n; it66++) { Val g_171 = t66.a[it66];
{ if ((((!J.T(J.Get(g_171, N.dead, ref S[647])) && J.Eq(J.Get(g_171, N.isle, ref S[648]), (Val)("gale"))) && !J.T(J.Get(g_171, N.chief, ref S[649]))) && ((k_170 == 1d) || (J.N(J.M(J.Get(g_171, N.pos, ref S[654]), N.distanceTo, ref S[655], J.Get(h_169, N.pos, ref S[656]))) < J.N(J.Get(h_169, N.wave, ref S[657])))))) { _ = J.M(g_171, N.die, ref S[658], G_157, true);
}
} } }
if ((((!J.T(J.Get(self, N.caught, ref S[659])) && (J.Yn(J.Get(pl_158, N.vel, ref S[662]), ref S[663]) < (-4d))) && !J.T(J.Get(J.Get(G_157, N.ray, ref S[664]), N.riding, ref S[665]))) && !J.Eq(J.Get(J.Get(G_157, N.ray, ref S[666]), N.mode, ref S[667]), (Val)("come")))) { _ = J.Set(self, N.caught, ref S[668], true);
if (!J.T(J.Get(J.Get(G_157, N.state, ref S[669]), N.ray, ref S[670]))) { _ = J.Set(J.Get(G_157, N.state, ref S[672]), N.ray, ref S[673], 1d);
_ = J.M(J.Get(G_157, N.ui, ref S[674]), N.banner, ref S[675], "a friend of the wind", "Loft the skyray", "It came to see who was making all that noise");
_ = Lib.setTimeout(J.F0((_32) => J.M(J.Get(G_157, N.ui, ref S[676]), N.hint, ref S[677], string.Concat(M_ui.DPAD_DOWN_6, " calls Loft, wherever you are."), 8d)), 5000d);
}
Val r_172 = J.Get(G_157, N.ray, ref S[678]);
_ = J.Set(r_172, N.yaw, ref S[680], J.Get(pl_158, N.yaw, ref S[679]));
_ = J.M(J.Get(r_172, N.from, ref S[681]), N.set, ref S[682], (J.Xn(p_159, ref S[683]) - (Lib.Sin(J.Gn(pl_158, N.yaw, ref S[684])) * 20d)), (J.Yn(p_159, ref S[685]) - 16d), (J.Zn(p_159, ref S[686]) - (Lib.Cos(J.Gn(pl_158, N.yaw, ref S[687])) * 20d)));
_ = J.Set(r_172, N.stam, ref S[688], 1d);
_ = J.Set(r_172, N.mode, ref S[689], "come");
_ = J.Set(r_172, N.t, ref S[690], 0d);
_ = M_audio.sfx_20((Val)("wisp"), default(Val));
_ = J.M(G_157, N.save, ref S[691]);
}
if ((((k_170 == 1d) && J.T(J.Get(pl_158, N.grounded, ref S[692]))) && !J.T(J.Get(J.Get(G_157, N.ray, ref S[693]), N.riding, ref S[694])))) { _ = J.Set(self, N.stage, ref S[695], 3d);
_ = J.Set(self, N.landT, ref S[696], t_161);
_ = J.Set(h_169, N.wave, ref S[697], WAVE_20);
_ = J.M(pl_158, N.oneShot, ref S[698], "Cheer", 1.6d);
_ = M_audio.sfx_20((Val)("fanfare"), default(Val));
_ = J.M(G_157, N.onGalecrestAwake, ref S[699]);
}
}
return default(Val);
}
public static Val makeBell_24(Val scene_31, Val mat_32, Val home_33, Val id_34, Val kind_35, Val amp_36) { Val m_37 = (Val)new Three.Mesh(bellGeo_28(J.At(KITE_22, (J.N(id_34) % 5d))), mat_32);
Val obj_38 = (Val)new Three.Group();
Val glow_39 = M_fx.glowSprite_24((Val)(16769696d), 1.6d, 0.35d);
_ = J.Set(m_37, N.castShadow, ref S[700], true);
_ = J.Set(J.Get(m_37, N.userData, ref S[702]), N.crisp, ref S[703], true);
_ = J.Set(J.Tmp(out Val t69, J.M(J.Get(obj_38, N.position, ref S[704]), N.copy, ref S[705], home_33)), N.y, ref S[707], (J.Yn(t69, ref S[706]) + 6d));
_ = J.M(obj_38, N.add, ref S[708], m_37);
_ = J.Set(J.Get(m_37, N.position, ref S[710]), N.y, ref S[711], (-6d));
_ = J.Set(J.Get(glow_39, N.position, ref S[713]), N.y, ref S[714], (-6d));
_ = J.M(obj_38, N.add, ref S[715], glow_39);
_ = J.M(scene_31, N.add, ref S[716], obj_38);
return J.O(L11, id_34, home_33, J.M(home_33, N.clone, ref S[717]), kind_35, amp_36, obj_38, m_37, glow_39, 0d, false, 0d);
}
public static Val paint_26(Val g_173, Val c_174, Val f_175) { _ = (g_173 = (J.T(J.Get(g_173, N.index, ref S[718])) ? J.M(g_173, N.toNonIndexed, ref S[719]) : g_173));
Val n_176 = J.Get(J.Get(J.Get(g_173, N.attributes, ref S[720]), N.position, ref S[721]), N.count, ref S[722]);
Val a_177 = Lib.New_Float32Array((J.N(n_176) * 3d));
Val k_178 = (Val)new Three.Color(c_174);
Val q_179 = (Val)new Three.Color();
{ double i_180 = 0d;
for (; (i_180 < J.N(n_176)); i_180++) { { _ = J.M(q_179, N.copy, ref S[723], k_178);
if (J.T(f_175)) { _ = J.M(q_179, N.multiplyScalar, ref S[724], J.C(f_175, J.M(J.Get(J.Get(g_173, N.attributes, ref S[725]), N.position, ref S[726]), N.getX, ref S[727], i_180), J.M(J.Get(J.Get(g_173, N.attributes, ref S[728]), N.position, ref S[729]), N.getY, ref S[730], i_180)));
}
_ = J.M(a_177, N.set, ref S[731], J.A(J.Get(q_179, N.r, ref S[732]), J.Get(q_179, N.g, ref S[733]), J.Get(q_179, N.b, ref S[734])), (i_180 * 3d));
} } }
_ = J.M(g_173, N.setAttribute, ref S[735], "color", (Val)new Three.BufferAttribute(a_177, 3d));
_ = J.M(g_173, N.deleteAttribute, ref S[736], "uv");
return g_173;
}
public static Val profile_27(double k_181) => (Val)new Three.LatheGeometry(J.M(J.A(J.A(0.05d, 0.62d), J.A(0.24d, 0.6d), J.A(0.34d, 0.45d), J.A(0.4d, 0.1d), J.A(0.5d, (-0.25d)), J.A(0.72d, (-0.55d)), J.A(0.76d, (-0.68d)), J.A(0.66d, (-0.66d)), J.A(0.5d, (-0.35d))), N.map, ref S[737], J.F1((_36, p36_0) => { Val x_182 = J.At(p36_0, 0d);
Val y_183 = J.At(p36_0, 1d);
return (Val)new Three.Vector2((J.N(x_182) * k_181), (J.N(y_183) * k_181)); })), 20d);
public static Val bellGeo_28(Val col_184) { Val kite_185 = (Val)new Three.BufferGeometry();
_ = J.M(kite_185, N.setAttribute, ref S[738], "position", (Val)new Three.Float32BufferAttribute(J.A(0d, 1.7d, 0d, (-1.2d), 0.3d, 0.1d, 0d, 0d, 0.4d, 0d, 1.7d, 0d, 0d, 0d, 0.4d, 1.2d, 0.3d, 0.1d, (-1.2d), 0.3d, 0.1d, 0d, (-1.9d), 0d, 0d, 0d, 0.4d, 0d, 0d, 0.4d, 0d, (-1.9d), 0d, 1.2d, 0.3d, 0.1d), 3d));
_ = J.M(kite_185, N.setAttribute, ref S[739], "uv", (Val)new Three.Float32BufferAttribute(J.M(Lib.New_Array(24d), N.fill, ref S[740], 0d), 2d));
_ = J.M(kite_185, N.computeVertexNormals, ref S[741]);
_ = J.M(kite_185, N.rotateX, ref S[742], (-0.5d));
_ = J.M(kite_185, N.translate, ref S[743], 0d, 6.2d, 0d);
Val parts_186 = J.A(paint_26(kite_185, col_184, J.F1((_38, x_187) => (Val)(((J.N(x_187) > 0.01d) ? 1.15d : ((J.N(x_187) < (-0.01d)) ? 0.85d : 1d))))), paint_26(J.M((Val)new Three.CylinderGeometry(0.035d, 0.035d, 5.5d, 5d), N.translate, ref S[744], 0d, 3.3d, 0d), (Val)(6967344d), default(Val)), paint_26(profile_27(1.25d), (Val)(13146696d), default(Val)), paint_26(J.M((Val)new Three.SphereGeometry(0.2d, 10d, 8d), N.translate, ref S[745], 0d, (-0.85d), 0d), (Val)(8018472d), default(Val)));
{ double i_188 = 0d;
for (; (i_188 < 4d); i_188++) { { _ = J.M(parts_186, N.push, ref S[746], paint_26(J.M(J.M((Val)new Three.ConeGeometry(0.22d, 0.5d, 4d), N.rotateZ, ref S[747], (J.T((i_188 % 2d)) ? 1.57d : (-1.57d))), N.translate, ref S[748], (0.3d * Lib.Sin((i_188 * 1.7d))), (3.9d - (i_188 * 0.55d)), ((-0.9d) - (i_188 * 0.1d))), col_184, default(Val)));
} } }
return Three.mergeGeometries(parts_186);
}
public static Val bigGeo_29() { return Three.mergeGeometries(J.A(paint_26(J.M(profile_27(5d), N.translate, ref S[749], 0d, (-5.5d), 0d), (Val)(13672512d), default(Val)), paint_26(J.M((Val)new Three.SphereGeometry(0.9d, 16d, 12d), N.translate, ref S[750], 0d, (-9.2d), 0d), (Val)(8018472d), default(Val)), paint_26((Val)new Three.CylinderGeometry(0.25d, 0.25d, 5d, 8d), (Val)(5917242d), default(Val)), paint_26(J.M(J.M((Val)new Three.TorusGeometry(2.05d, 0.2d, 8d, 28d), N.rotateX, ref S[751], (Math.PI / 2d)), N.translate, ref S[752], 0d, (-5.2d), 0d), (Val)(10119720d), default(Val))));
}
public static Val muffGeo_30() { Val g_189 = (Val)new Three.IcosahedronGeometry(1.35d, 3d);
Val p_190 = J.Get(J.Get(g_189, N.attributes, ref S[753]), N.position, ref S[754]);
{ double i_191 = 0d;
for (; (i_191 < J.N(J.Get(p_190, N.count, ref S[756]))); i_191++) { { _ = J.M(v_15, N.fromBufferAttribute, ref S[757], p_190, i_191);
double k_192 = (1d + (Lib.Max(0d, ((Lib.Sin((J.Xn(v_15, ref S[758]) * 5d)) * Lib.Sin(((J.Yn(v_15, ref S[759]) * 4d) + 1d))) * Lib.Sin((J.Zn(v_15, ref S[760]) * 5d)))) * 0.7d));
_ = J.M(p_190, N.setXYZ, ref S[761], i_191, (J.Xn(v_15, ref S[762]) * k_192), (J.Yn(v_15, ref S[763]) * k_192), (J.Zn(v_15, ref S[764]) * k_192));
} } }
_ = J.M(g_189, N.computeVertexNormals, ref S[765]);
return g_189;
}
}
}
