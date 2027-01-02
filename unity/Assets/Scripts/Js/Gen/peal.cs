// Written by unity/tools/translate from src/peal.js. Do not edit: change the browser game and run the tool again.
#pragma warning disable
using System;
using Unity.IL2CPP.CompilerServices;

namespace Wisp.Js {
[Il2CppSetOption(Option.NullChecks, false), Il2CppSetOption(Option.ArrayBoundsChecks, false)]
public static class M_peal {
static readonly Site[] S = new Site[769];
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
static Arr kept223;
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
c_41 = J.Set(self, N.c, ref S[12], M_world.P_148((Val)("gale"), 0d, 0d, 0d));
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
if ((J.Eq(kind_48, (Val)("m")) && !J.T(J.M(J.Get(J.Get(self, N.S, ref S[24]), N.clear, ref S[25]), N.includes, ref S[26], id_51)))) { _ = J.Set(b_52, N.muff, ref S[27], (Val)new Three.Mesh(muffGeo_30(), M_entities.gloomMat_62(default(Val))));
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
return (J.Eq(J.Get(G_61, N.level, ref S[115]), (Val)("gale")) ? self : (J.Eq(J.Get(G_61, N.level, ref S[116]), (Val)("hush")) ? J.Get(J.Get(G_61, N.hush, ref S[117]), N.belfry, ref S[118]) : (J.Eq(J.Get(G_61, N.level, ref S[119]), (Val)("shell")) ? (J.T(out Val t11, (J.NN(out Val t12, J.Get(G_61, N.dawn, ref S[120])) ? J.Get(t12, N.belfry, ref S[121]) : default(Val))) ? t11 : Val.Null) : Val.Null)));
}
public static Val Peal_25_get_busy(Val self) { return (Val)(((J.Eq(J.Get(self, N.stage, ref S[122]), (Val)(1d)) || J.Eq(J.Get(self, N.stage, ref S[123]), (Val)(2d))) || ((J.N(J.Get(self, N.t, ref S[126])) - J.N((J.NN(out Val t15, J.Get(self, N.landT, ref S[127])) ? t15 : (Val)((-99d))))) < 6d)));
}
public static Val Peal_25_get_T(Val self) { return J.Get(self, N.at, ref S[128]);
}
public static Val Peal_25_get_after(Val self) { return (Val)("Fly");
}
public static Val Peal_25_settle(Val self) { _ = J.Set(self, N.stage, ref S[129], 3d);
_ = J.Set(J.Get(self, N.piece, ref S[131]), N.visible, ref S[132], false);
{ Arr t17 = J.It(J.Get(self, N.bells, ref S[133])); for (int it17 = 0; it17 < t17.n; it17++) { Val b_62 = t17.a[it17];
{ if (J.T(J.Get(b_62, N.muff, ref S[134]))) { _ = J.M(J.Get(b_62, N.obj, ref S[135]), N.remove, ref S[136], J.Get(b_62, N.muff, ref S[137]));
_ = J.Set(b_62, N.muff, ref S[138], Val.Null);
}
} } }
return default(Val);
}
public static Val Peal_25_fireAt(Val self, Val pos_63, Val r_64) { if (!J.Eq(J.Get(J.Get(self, N.G, ref S[139]), N.level, ref S[140]), (Val)("gale"))) { return (Val)(false);
}
{ Arr t18 = J.It(J.Get(self, N.bells, ref S[141])); for (int it18 = 0; it18 < t18.n; it18++) { Val b_65 = t18.a[it18];
{ if ((J.T(J.Get(b_65, N.muff, ref S[142])) && (J.N(J.M(J.Get(b_65, N.pos, ref S[145]), N.distanceTo, ref S[146], pos_63)) < J.N(J.Add((Val)(1.4d), r_64))))) { _ = J.M(self, N.clear, ref S[147], b_65);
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
public static Val Peal_25_targets(Val self, Val consider_66, Val wantFire_67) { if ((!J.T(wantFire_67) || !J.Eq(J.Get(J.Get(self, N.G, ref S[148]), N.level, ref S[149]), (Val)("gale")))) { return default(Val);
}
{ Arr t19 = J.It(J.Get(self, N.bells, ref S[150])); for (int it19 = 0; it19 < t19.n; it19++) { Val b_68 = t19.a[it19];
{ if (J.T(J.Get(b_68, N.muff, ref S[151]))) { _ = J.C(consider_66, J.M(J.Get(b_68, N.pos, ref S[152]), N.clone, ref S[153]), (J.T(J.Get(J.Get(J.Get(self, N.G, ref S[154]), N.player, ref S[155]), N.grounded, ref S[156])) ? 0.3d : 1.5d));
}
} } }
return default(Val);
}
public static Val Peal_25_clear(Val self, Val b_69) { _ = J.M(J.Get(b_69, N.obj, ref S[157]), N.remove, ref S[158], J.Get(b_69, N.muff, ref S[159]));
_ = J.Set(b_69, N.muff, ref S[160], Val.Null);
_ = J.M(J.Get(J.Get(self, N.S, ref S[161]), N.clear, ref S[162]), N.push, ref S[163], J.Get(b_69, N.id, ref S[164]));
_ = M_audio.sfx_20((Val)("ember"), default(Val));
_ = M_audio.bell_26((Val)((J.N(J.At(TUNE_21, 3d)) - 12d)), 0.7d);
_ = M_fx.burst_22(J.Get(b_69, N.pos, ref S[165]), J.O(L4, 40d, 12160255d, 7d, 0.8d, 0.5d));
_ = J.M(J.Get(self, N.G, ref S[166]), N.save, ref S[167]);
return default(Val);
}
public static Val Peal_25_blocked(Val self, Val a_70, Val q_71) { { Arr t20 = J.It(M_world.CRESTS_81); for (int it20 = 0; it20 < t20.n; it20++) { Val c_72 = t20.a[it20];
{ double x_73 = (J.Xn(J.Get(self, N.c, ref S[168]), ref S[169]) + J.Gn(c_72, N.lx, ref S[170]));
Val z_74 = J.Add(J.Z(J.Get(self, N.c, ref S[171]), ref S[172]), J.Get(c_72, N.lz, ref S[173]));
double top_75 = (J.Yn(J.Get(self, N.c, ref S[174]), ref S[175]) + J.Yn(c_72, ref S[176]));
{ double k_76 = 0.15d;
for (; (k_76 < 0.95d); _ = (k_76 += 0.1d)) { { double y_77 = (J.Yn(a_70, ref S[177]) + ((J.Yn(q_71, ref S[178]) - J.Yn(a_70, ref S[179])) * k_76));
if ((((y_77 < top_75) && (y_77 > (top_75 - 5d))) && (Lib.Hypot(((J.Xn(a_70, ref S[187]) + ((J.Xn(q_71, ref S[188]) - J.Xn(a_70, ref S[189])) * k_76)) - x_73), ((J.Zn(a_70, ref S[190]) + ((J.Zn(q_71, ref S[191]) - J.Zn(a_70, ref S[192])) * k_76)) - J.N(z_74))) < J.N(J.Get(c_72, N.R, ref S[193]))))) { return (Val)(true);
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
Val G_79 = J.Get(self, N.G, ref S[194]);
Val pl_80 = J.Get(G_79, N.player, ref S[195]);
p_81 = J.M(J.M(w_16, N.copy, ref S[196], J.Get(pl_80, N.pos, ref S[197])), N.setY, ref S[198], (J.Yn(J.Get(pl_80, N.pos, ref S[199]), ref S[200]) + 1d));
double yaw_82 = J.Gn(J.Get(G_79, N.cam, ref S[201]), N.yaw, ref S[202]);
Val mx_83 = (J.T(out Val t21, (J.NN(out Val t22, input_78) ? J.Get(t22, N.moveX, ref S[203]) : default(Val))) ? t21 : (Val)(0d));
Val my_84 = (J.T(out Val t23, (J.NN(out Val t24, input_78) ? J.Get(t24, N.moveY, ref S[204]) : default(Val))) ? t23 : (Val)(0d));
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
Val see_90(Val b_95, Val pos_96) { double dx_97 = (J.Xn(pos_96, ref S[205]) - J.Xn(p_81, ref S[206]));
double dz_98 = (J.Zn(pos_96, ref S[207]) - J.Zn(p_81, ref S[208]));
double h_99 = Lib.Hypot(dx_97, dz_98);
double d_100 = Lib.Hypot(h_99, (J.Yn(pos_96, ref S[209]) - J.Yn(p_81, ref S[210])));
if ((((d_100 > REACH_17) || (d_100 < 1.5d)) || (J.Yn(pos_96, ref S[213]) < (J.Yn(p_81, ref S[214]) - 9d)))) { return default(Val);
}
double cs_101 = ((h_99 < 2d) ? 0.7d : (((dx_97 * fx_86) + (dz_98 * fz_87)) / h_99));
if ((cs_101 < 0.35d)) { return default(Val);
}
double s_102 = ((((d_100 * 0.5d) + ((1d - cs_101) * 26d)) + (J.T(J.M(J.Get(self, N.chain, ref S[215]), N.includes, ref S[216], b_95)) ? 40d : 0d)) - (Lib.Min(4d, (J.Yn(pos_96, ref S[217]) - J.Yn(p_81, ref S[218]))) * 0.8d));
if (((s_102 < bs_89) && !J.T(J.M(self, N.blocked, ref S[219], p_81, pos_96)))) { _ = (bs_89 = s_102);
_ = (best_88 = b_95);
}
return default(Val);
}
Val set_91 = J.Get(self, N.set, ref S[220]);
{ Arr t25 = J.It(J.Get(set_91, N.bells, ref S[221])); for (int it25 = 0; it25 < t25.n; it25++) { Val b_103 = t25.a[it25];
{ if ((!J.T(J.Get(b_103, N.muff, ref S[222])) && (J.N(J.Get(b_103, N.ring, ref S[224])) < 0.6d))) { _ = see_90(b_103, J.Get(b_103, N.pos, ref S[225]));
}
} } }
if ((J.T(J.Get(set_91, N.great, ref S[226])) && ((!J.Eq(set_91, self) || J.Eq(J.Get(self, N.stage, ref S[227]), (Val)(0d))) || J.Eq(J.Get(self, N.stage, ref S[228]), (Val)(3d))))) { _ = see_90(J.Get(set_91, N.great, ref S[229]), J.M(J.M(J.Get(J.Get(set_91, N.great, ref S[230]), N.pos, ref S[231]), N.clone, ref S[232]), N.setY, ref S[233], (J.Yn(J.Get(J.Get(set_91, N.great, ref S[234]), N.pos, ref S[235]), ref S[236]) - 1.5d)));
}
if (!J.T(J.Get(pl_80, N.grounded, ref S[237]))) { { Arr t26 = J.It(J.Get(G_79, N.gloomlings, ref S[238])); for (int it26 = 0; it26 < t26.n; it26++) { Val g_104 = t26.a[it26];
{ if (((!J.T(J.Get(g_104, N.dead, ref S[239])) && J.T(J.Get(g_104, N.hover, ref S[240]))) && J.Eq(J.Get(g_104, N.isle, ref S[241]), J.Get(G_79, N.level, ref S[242])))) { _ = see_90(g_104, J.Get(g_104, N.pos, ref S[243]));
}
} } }
}
return best_88;
}
public static Val Peal_25_wants(Val self) { Val p_106 = default(Val);
double fx_108 = default(double);
double fz_109 = default(double);
Val G_105 = J.Get(self, N.G, ref S[244]);
p_106 = J.Get(J.Get(G_105, N.player, ref S[245]), N.pos, ref S[246]);
double yaw_107 = J.Gn(J.Get(G_105, N.cam, ref S[247]), N.yaw, ref S[248]);
fx_108 = (-Lib.Sin(yaw_107));
fz_109 = (-Lib.Cos(yaw_107));
bool at_110(Val q_111, double r_112, double k_113) { double dx_114 = (J.Xn(q_111, ref S[249]) - J.Xn(p_106, ref S[250]));
double dz_115 = (J.Zn(q_111, ref S[251]) - J.Zn(p_106, ref S[252]));
double d_116 = Lib.Hypot(dx_114, dz_115);
return (((d_116 < r_112) && (Math.Abs(((J.NN(out Val t28, J.Y(q_111, ref S[256])) ? J.N(t28) : J.Yn(p_106, ref S[257])) - J.Yn(p_106, ref S[258]))) < 5d)) && ((d_116 < 2d) || ((((dx_114 * fx_108) + (dz_115 * fz_109)) / d_116) > k_113)));
}
return (J.T(out Val t29, (J.T(out Val t30, (J.T(out Val t31, J.M(J.Get(J.Get(G_105, N.quests, ref S[259]), N.boulders, ref S[260]), N.some, ref S[261], J.F1((_22, b_117) => (Val)(at_110(J.Get(b_117, N.pos, ref S[262]), 7d, 0.6d))))) ? t31 : J.M(J.Get(J.Get(G_105, N.quests, ref S[263]), N.charges, ref S[264]), N.some, ref S[265], J.F1((_23, c_118) => (Val)((((J.Eq(J.Get(c_118, N.kind, ref S[266]), (Val)("wind")) && !J.T(J.Get(J.Get(c_118, N.group, ref S[267]), N.done, ref S[268]))) && !J.T(J.Get(c_118, N.lit, ref S[269]))) && at_110(J.Get(c_118, N.pos, ref S[270]), 9d, 0.6d))))))) ? t30 : J.M((J.T(out Val t33, (J.NN(out Val t34, J.Get(G_105, N.wonders, ref S[271])) ? J.Get(t34, N.chimes, ref S[272]) : default(Val))) ? t33 : J.A()), N.some, ref S[273], J.F1((_24, c_119) => (Val)(at_110(J.Get(c_119, N.pos, ref S[274]), 9d, 0.85d)))))) ? t29 : J.M(J.Get(G_105, N.mills, ref S[275]), N.some, ref S[276], J.F1((_25, m_120) => (Val)(at_110(J.O(L5, J.X(m_120, ref S[277]), J.Z(m_120, ref S[278])), 9d, 0.6d)))));
}
public static Val Peal_25_fling(Val self) { Val G_121 = J.Get(self, N.G, ref S[279]);
Val pl_122 = J.Get(G_121, N.player, ref S[280]);
if ((((!J.T(J.Get(self, N.set, ref S[281])) || J.T((J.NN(out Val t35, J.Get(G_121, N.ray, ref S[282])) ? J.Get(t35, N.riding, ref S[283]) : default(Val)))) || J.T(J.Get(G_121, N.hang, ref S[284]))) || J.Eq(J.Get(self, N.stage, ref S[285]), (Val)(2d)))) { return (Val)(false);
}
Val b_123 = J.Get(self, N.aim, ref S[286]);
if ((!J.T(b_123) || J.T(J.Get(b_123, N.dead, ref S[287])))) { return (Val)(false);
}
if ((J.T(J.Get(pl_122, N.grounded, ref S[288])) && J.T(J.M(J.Get(G_121, N.spells, ref S[289]), N.aim, ref S[290], 11d, false)))) { return (Val)(false);
}
_ = J.Set(self, N.zip, ref S[291], J.O(L6, b_123, 0d));
_ = J.Set(G_121, N.hang, ref S[292], self);
_ = J.Set(self, N.last, ref S[293], Val.Null);
_ = J.Set(pl_122, N.gliding, ref S[294], false);
_ = M_audio.sfx_20((Val)("gust"), default(Val));
_ = M_input.rumble_8(0.3d, 0.5d, 120d);
_ = M_fx.burst_22(J.Get(pl_122, N.pos, ref S[295]), J.O(L7, 26d, 13629183d, 7d, 0.5d, 0.45d, true));
return (Val)(true);
}
public static Val Peal_25_drop(Val self, Val vy_124, Val k_125) { Val G_126 = J.Get(self, N.G, ref S[296]);
Val pl_127 = J.Get(G_126, N.player, ref S[297]);
_ = J.Set(self, N.zip, ref S[298], Val.Null);
if (J.Eq(J.Get(G_126, N.hang, ref S[299]), self)) { _ = J.Set(G_126, N.hang, ref S[300], Val.Null);
}
_ = J.M(J.Get(J.Get(pl_127, N.model, ref S[301]), N.rotation, ref S[302]), N.set, ref S[303], 0d, 0d, 0d);
_ = Lib.Object_assign(pl_127, J.O(L8, false, Val.Null, true, 0d, false, 0d, false, false, 0.05d, 0d, 0d, false));
_ = J.Set(J.Get(pl_127, N.vel, ref S[305]), N.y, ref S[306], vy_124);
_ = J.Set(J.Tmp(out Val t37, J.Get(pl_127, N.vel, ref S[307])), N.x, ref S[309], (J.Xn(t37, ref S[308]) * J.N(k_125)));
_ = J.Set(J.Tmp(out Val t38, J.Get(pl_127, N.vel, ref S[310])), N.z, ref S[312], (J.Zn(t38, ref S[311]) * J.N(k_125)));
_ = J.Set(pl_127, N.flingV, ref S[317], Lib.Hypot(J.Xn(J.Get(pl_127, N.vel, ref S[313]), ref S[314]), J.Zn(J.Get(pl_127, N.vel, ref S[315]), ref S[316])));
return default(Val);
}
public static Val Peal_25_swing(Val self, Val dt_128, Val input_129, Val cam_130) { Val G_131 = J.Get(self, N.G, ref S[318]);
Val pl_132 = J.Get(G_131, N.player, ref S[319]);
Val z_133 = J.Get(self, N.zip, ref S[320]);
Val none_134 = (Val)J.O0().Spread(input_129).Put(N.pressed, (Val)J.O0());
if ((((!J.T(z_133) || !J.T(J.Get(self, N.set, ref S[321]))) || (J.T(J.Get(self, N.last, ref S[322])) && (J.N(J.M(J.Get(pl_132, N.pos, ref S[326]), N.distanceTo, ref S[327], J.Get(self, N.last, ref S[328]))) > 4d))) || J.T(J.Get(J.Get(z_133, N.b, ref S[329]), N.dead, ref S[330])))) { _ = J.Set(self, N.zip, ref S[331], Val.Null);
_ = J.Set(G_131, N.hang, ref S[332], Val.Null);
_ = J.M(pl_132, N.update, ref S[333], dt_128, input_129, J.Get(cam_130, N.yaw, ref S[334]), G_131);
return default(Val);
}
_ = J.Set(z_133, N.t, ref S[336], J.Add(J.Get(z_133, N.t, ref S[335]), dt_128));
Val b_135 = J.Get(z_133, N.b, ref S[337]);
Val to_136 = J.M(v_15, N.copy, ref S[338], J.Get(b_135, N.pos, ref S[339]));
_ = J.Set(to_136, N.y, ref S[342], (J.Yn(to_136, ref S[340]) - (J.T(J.Get(b_135, N.great, ref S[341])) ? 2.5d : 1.2d)));
_ = J.M(to_136, N.sub, ref S[343], J.Get(pl_132, N.pos, ref S[344]));
double d_137 = J.N(J.M(to_136, N.length, ref S[345]));
double sp_138 = (ZIP_18 * Lib.Min(1d, (0.5d + (J.N(J.Get(z_133, N.t, ref S[346])) * 3d))));
_ = J.M(to_136, N.divideScalar, ref S[347], (J.T(out double t39, d_137) ? t39 : 1d));
_ = J.M(J.M(J.Get(pl_132, N.vel, ref S[348]), N.copy, ref S[349], to_136), N.multiplyScalar, ref S[350], sp_138);
_ = J.Set(pl_132, N.yaw, ref S[353], Lib.Atan2(J.Xn(to_136, ref S[351]), J.Zn(to_136, ref S[352])));
if (((J.T(J.Get(J.Get(input_129, N.pressed, ref S[354]), N.dodge, ref S[355])) || J.T(J.Get(J.Get(input_129, N.pressed, ref S[356]), N.jump, ref S[357]))) || (J.N(J.Get(z_133, N.t, ref S[359])) > 1.6d))) { _ = J.M(self, N.drop, ref S[360], 9d, 0.4d);
_ = J.M(pl_132, N.update, ref S[361], dt_128, none_134, J.Get(cam_130, N.yaw, ref S[362]), G_131);
return default(Val);
}
if ((d_137 < ((sp_138 * J.N(dt_128)) + (J.T(J.Get(b_135, N.great, ref S[364])) ? 5.5d : 0.5d)))) { _ = J.M(self, N.strike, ref S[365], b_135);
_ = J.M(pl_132, N.update, ref S[366], dt_128, none_134, J.Get(cam_130, N.yaw, ref S[367]), G_131);
return default(Val);
}
_ = J.M(J.Get(pl_132, N.pos, ref S[368]), N.addScaledVector, ref S[369], to_136, (sp_138 * J.N(dt_128)));
_ = J.Set(self, N.last, ref S[372], J.M(J.Get(pl_132, N.pos, ref S[370]), N.clone, ref S[371]));
_ = J.M(pl_132, N.hangPose, ref S[373], dt_128, G_131, (0.9d - (J.Yn(to_136, ref S[374]) * 0.6d)), 0d);
_ = J.Set(pl_132, N.coyote, ref S[375], 0d);
{ double i_139 = 0d;
for (; (i_139 < 2d); i_139++) { { _ = M_fx.spawn_19(J.M(J.M(w_16, N.copy, ref S[376], J.Get(pl_132, N.pos, ref S[377])), N.setY, ref S[378], (J.Yn(J.Get(pl_132, N.pos, ref S[379]), ref S[380]) + (Lib.Random() * 1.4d))), J.O(L9, ((-J.Xn(to_136, ref S[381])) * 6d), ((-J.Yn(to_136, ref S[382])) * 6d), ((-J.Zn(to_136, ref S[383])) * 6d)), J.O(L10, 13629183d, 0.45d, 0.35d, 2d));
} } }
return default(Val);
}
public static Val Peal_25_strike(Val self, Val b_140) { Val G_141 = J.Get(self, N.G, ref S[384]);
Val pl_142 = J.Get(G_141, N.player, ref S[385]);
if (!J.T(J.M(J.Get(self, N.chain, ref S[386]), N.includes, ref S[387], b_140))) { _ = J.M(J.Get(self, N.chain, ref S[388]), N.push, ref S[389], b_140);
}
double n_143 = J.Len(J.Get(self, N.chain, ref S[390]));
_ = J.Set(J.Get(self, N.S, ref S[395]), N.best, ref S[396], Lib.Max(J.Gn(J.Get(self, N.S, ref S[392]), N.best, ref S[393]), (n_143 - (J.T(J.Get(b_140, N.great, ref S[394])) ? 1d : 0d))));
_ = J.Set(J.Get(J.Get(G_141, N.spells, ref S[399]), N.cd, ref S[400]), N.gale, ref S[401], 0.08d);
_ = J.Set(b_140, N.ring, ref S[402], 1d);
_ = M_input.rumble_8(0.4d, 0.6d, 140d);
Val set_144 = J.Get(self, N.set, ref S[403]);
if (J.T(J.Get(b_140, N.great, ref S[404]))) { if (J.T(J.Get(set_144, N.hit, ref S[405]))) { _ = J.M(set_144, N.hit, ref S[406], (n_143 - 1d));
} else { _ = J.M(self, N.answer, ref S[407], (n_143 - 1d));
}
return default(Val);
}
if (J.T(J.Get(b_140, N.hover, ref S[408]))) { _ = J.M(b_140, N.damage, ref S[409], 2d, J.Get(pl_142, N.pos, ref S[410]), G_141, 6d, true);
_ = M_audio.bell_26(J.At(TUNE_21, Lib.Min((n_143 - 1d), 15d)), 1d);
_ = M_fx.burst_22(J.Get(b_140, N.pos, ref S[411]), J.O(L4, 26d, 12160255d, 7d, 0.6d, 0.45d));
} else { _ = M_audio.bell_26(J.At(TUNE_21, Lib.Min((n_143 - 1d), 15d)), 1d);
if ((n_143 > 3d)) { _ = M_audio.bell_26((Val)((J.N(J.At(TUNE_21, Lib.Min((n_143 - 1d), 15d))) - 12d)), 0.5d);
}
_ = J.Set(b_140, N.swingT, ref S[412], 1d);
_ = M_fx.burst_22(J.Get(b_140, N.pos, ref S[413]), J.O(L4, (18d + (n_143 * 4d)), ((n_143 >= NEED_19) ? 16769162d : 14678783d), (6d + (n_143 * 0.5d)), 0.8d, 0.4d));
if (!J.T(J.Get(b_140, N.rung, ref S[414]))) { _ = J.Set(b_140, N.rung, ref S[415], true);
_ = J.M(J.Get(G_141, N.motes, ref S[416]), N.add, ref S[417], J.M(J.M(w_16, N.copy, ref S[418], J.Get(b_140, N.pos, ref S[419])), N.setY, ref S[420], (J.Yn(J.Get(b_140, N.pos, ref S[421]), ref S[422]) - 1d)), false);
}
}
Val nx_145 = (J.T(J.Get(b_140, N.hover, ref S[423])) ? Val.Null : (J.T(out Val t42, J.GetK(J.Get(set_144, N.bells, ref S[424]), J.Add(J.Get(b_140, N.id, ref S[425]), (Val)(1d)))) ? t42 : J.Get(set_144, N.great, ref S[426])));
if (J.T(nx_145)) { Val p_146 = J.Get(nx_145, N.pos, ref S[427]);
double l_147 = (J.T(out double t43, Lib.Hypot((J.Xn(p_146, ref S[428]) - J.Xn(J.Get(pl_142, N.pos, ref S[429]), ref S[430])), (J.Zn(p_146, ref S[431]) - J.Zn(J.Get(pl_142, N.pos, ref S[432]), ref S[433])))) ? t43 : 1d);
_ = J.Set(self, N.look, ref S[440], (Lib.Atan2((J.Xn(p_146, ref S[434]) - J.Xn(J.Get(pl_142, N.pos, ref S[435]), ref S[436])), (J.Zn(p_146, ref S[437]) - J.Zn(J.Get(pl_142, N.pos, ref S[438]), ref S[439]))) - Math.PI));
_ = J.Set(self, N.lookT, ref S[441], 0.8d);
_ = J.M(J.Get(pl_142, N.vel, ref S[442]), N.set, ref S[443], (((J.Xn(p_146, ref S[444]) - J.Xn(J.Get(pl_142, N.pos, ref S[445]), ref S[446])) / l_147) * 7d), 0d, (((J.Zn(p_146, ref S[447]) - J.Zn(J.Get(pl_142, N.pos, ref S[448]), ref S[449])) / l_147) * 7d));
} else { _ = J.M(J.Get(pl_142, N.vel, ref S[450]), N.multiplyScalar, ref S[451], 0.25d);
}
_ = J.M(self, N.drop, ref S[452], 13.5d, 1d);
return default(Val);
}
public static Val Peal_25_answer(Val self, Val n_148) { Val G_149 = J.Get(self, N.G, ref S[453]);
Val pl_150 = J.Get(G_149, N.player, ref S[454]);
Val out_151 = J.M(v_15, N.set, ref S[455], (J.Xn(J.Get(pl_150, N.pos, ref S[456]), ref S[457]) - J.Xn(J.Get(self, N.at, ref S[458]), ref S[459])), 0d, (J.Zn(J.Get(pl_150, N.pos, ref S[460]), ref S[461]) - J.Zn(J.Get(self, N.at, ref S[462]), ref S[463])));
if ((J.N(J.M(out_151, N.length, ref S[465])) < 0.5d)) { _ = J.M(out_151, N.set, ref S[466], 1d, 0d, 0d);
}
_ = J.M(out_151, N.normalize, ref S[467]);
if (J.Eq(J.Get(self, N.stage, ref S[468]), (Val)(3d))) { _ = M_audio.bell_26((Val)((-12d)), 1.5d);
_ = M_audio.bell_26((Val)(0d), 1d);
_ = M_audio.bell_26((Val)(7d), 0.8d);
_ = J.Set(J.Get(self, N.great, ref S[470]), N.ring, ref S[471], 1d);
_ = J.M(J.M(J.Get(pl_150, N.vel, ref S[472]), N.copy, ref S[473], out_151), N.multiplyScalar, ref S[474], 10d);
_ = J.M(self, N.drop, ref S[475], 24d, 1d);
_ = M_fx.burst_22(J.Get(self, N.at, ref S[476]), J.O(L4, 60d, 16769162d, 12d, 1.2d, 0.6d));
return default(Val);
}
if ((J.N(n_148) < NEED_19)) { _ = M_audio.bell_26((Val)((-24d)), 0.8d);
_ = J.Set(J.Get(self, N.great, ref S[478]), N.ring, ref S[479], 0.25d);
_ = J.M(J.M(J.Get(pl_150, N.vel, ref S[480]), N.copy, ref S[481], out_151), N.multiplyScalar, ref S[482], 12d);
_ = J.M(self, N.drop, ref S[483], 11d, 1d);
_ = J.M(J.Get(G_149, N.ui, ref S[484]), N.hint, ref S[485], "The great bell only hums. Ring more bells in a row before you reach it.", 5d);
return default(Val);
}
_ = J.Set(self, N.stage, ref S[486], 2d);
_ = J.Set(self, N.w, ref S[487], 0d);
Val h_152 = J.Get(G_149, N.heart4, ref S[488]);
Val S_153 = J.Get(G_149, N.state, ref S[489]);
_ = J.Set(h_152, N.awake, ref S[490], true);
_ = J.Set(S_153, N.chimes, ref S[491], J.A(1d, 1d, 1d));
_ = J.M(h_152, N.setProgress, ref S[492], 3d);
_ = J.Set(S_153, N.heart4, ref S[493], true);
{ Arr t46 = (kept223 ??= J.It(J.A((-24d), (-12d), 0d, 4d, 7d, 12d))); for (int it46 = 0; it46 < t46.n; it46++) { Val k_154 = t46.a[it46];
{ _ = M_audio.bell_26(k_154, 1.4d);
} } }
_ = M_audio.sfx_20((Val)("heart"), default(Val));
_ = J.M(J.Get(G_149, N.ui, ref S[494]), N.flash, ref S[495], 0.7d, "#fff2c8");
_ = J.M(G_149, N.shake, ref S[496], 0.6d);
_ = M_input.rumble_8(1d, 1d, 700d);
_ = M_fx.burst_22(J.Get(self, N.at, ref S[497]), J.O(L4, 160d, 16769162d, 20d, 1.8d, 0.8d));
_ = J.Set(J.Get(self, N.piece, ref S[499]), N.visible, ref S[500], false);
_ = J.Set(J.Get(G_149, N.road, ref S[502]), N.holding, ref S[503], true);
_ = J.M(J.M(J.Get(pl_150, N.vel, ref S[504]), N.copy, ref S[505], out_151), N.multiplyScalar, ref S[506], 13d);
_ = J.M(self, N.drop, ref S[507], 27d, 1d);
{ Arr t49 = J.It(J.Get(self, N.bells, ref S[508])); for (int it49 = 0; it49 < t49.n; it49++) { Val b_155 = t49.a[it49];
{ if (J.T(J.Get(b_155, N.muff, ref S[509]))) { _ = J.M(self, N.clear, ref S[510], b_155);
}
_ = J.Set(b_155, N.swingT, ref S[511], 1.6d);
} } }
_ = J.M(G_149, N.save, ref S[512]);
return default(Val);
}
public static Val Peal_25_update(Val self, Val dt_156) { Val G_157 = default(Val);
G_157 = J.Get(self, N.G, ref S[513]);
Val pl_158 = J.Get(G_157, N.player, ref S[514]);
Val p_159 = J.Get(pl_158, N.pos, ref S[515]);
Val set_160 = J.Get(self, N.set, ref S[516]);
if (!J.T(set_160)) { if (J.T(J.Get(self, N.zip, ref S[517]))) { _ = J.Set(self, N.zip, ref S[518], Val.Null);
if (J.Eq(J.Get(G_157, N.hang, ref S[519]), self)) { _ = J.Set(G_157, N.hang, ref S[520], Val.Null);
}
}
return default(Val);
}
_ = J.Set(self, N.t, ref S[522], J.Add(J.Get(self, N.t, ref S[521]), dt_156));
Val t_161 = J.Get(self, N.t, ref S[523]);
if (((J.Eq(J.Get(self, N.stage, ref S[524]), (Val)(0d)) && J.T(J.Get(J.Get(G_157, N.state, ref S[525]), N.heart4, ref S[526]))) && !J.T(J.Get(G_157, N.cut, ref S[527])))) { _ = J.M(self, N.settle, ref S[528]);
}
if (((J.T(J.Get(pl_158, N.grounded, ref S[529])) && !J.T(J.Get(self, N.zip, ref S[530]))) && J.T(J.Len(J.Get(self, N.chain, ref S[531]))))) { if (((J.Len(J.Get(self, N.chain, ref S[533])) > 3d) && !J.Eq(J.Get(self, N.stage, ref S[534]), (Val)(2d)))) { _ = M_audio.sfx_20((Val)("pop"), default(Val));
}
_ = J.Set(J.Get(self, N.chain, ref S[536]), N.length, ref S[537], 0d);
}
if ((J.Gn(self, N.lookT, ref S[539]) > 0d)) { _ = J.Set(self, N.lookT, ref S[541], (J.Gn(self, N.lookT, ref S[540]) - J.N(dt_156)));
if ((Math.Abs(J.N((J.T(out Val t53, (J.NN(out Val t54, J.Get(G_157, N.input, ref S[544])) ? J.Get(t54, N.lookX, ref S[545]) : default(Val))) ? t53 : (Val)(0d)))) < 0.2d)) { double a_163 = (J.N(J.Get(self, N.look, ref S[546])) - J.Gn(J.Get(G_157, N.cam, ref S[547]), N.yaw, ref S[548]));
_ = (a_163 = Lib.Atan2(Lib.Sin(a_163), Lib.Cos(a_163)));
_ = J.Set(J.Tmp(out Val t55, J.Get(G_157, N.cam, ref S[549])), N.yaw, ref S[551], (J.Gn(t55, N.yaw, ref S[550]) + (a_163 * Lib.Min(1d, (J.N(dt_156) * 6d)))));
}
}
_ = J.Set(self, N.aim, ref S[559], (((J.T(J.Get(self, N.zip, ref S[552])) || J.T((J.NN(out Val t56, J.Get(G_157, N.ray, ref S[553])) ? J.Get(t56, N.riding, ref S[554]) : default(Val)))) || (J.T(J.Get(pl_158, N.grounded, ref S[555])) && J.T(J.M(self, N.wants, ref S[556])))) ? Val.Null : J.M(self, N.pick, ref S[557], J.Get(G_157, N.input, ref S[558]))));
{ Arr t57 = J.It(J.Get(set_160, N.bells, ref S[560])); for (int it57 = 0; it57 < t57.n; it57++) { Val b_164 = t57.a[it57];
{ _ = J.Set(b_164, N.ring, ref S[562], Lib.Max(0d, (J.N(J.Get(b_164, N.ring, ref S[561])) - (J.N(dt_156) * 0.9d))));
_ = J.Set(b_164, N.swingT, ref S[564], Lib.Max(0d, ((J.T(out double t58, J.Gn(b_164, N.swingT, ref S[563])) ? t58 : 0d) - (J.N(dt_156) * 0.5d))));
double sway_165 = (J.Eq(J.Get(b_164, N.kind, ref S[565]), (Val)("s")) ? (Math.Asin((J.N(J.Get(b_164, N.amp, ref S[566])) / 12d)) * Lib.Sin(J.N(J.Add((Val)((J.N(t_161) * 1.25d)), J.Get(b_164, N.id, ref S[567]))))) : 0d);
Val o_166 = J.Get(b_164, N.obj, ref S[568]);
_ = J.Set(J.Tmp(out Val t59, J.M(J.Get(o_166, N.position, ref S[569]), N.copy, ref S[570], J.Get(b_164, N.home, ref S[571]))), N.y, ref S[574], (J.Yn(t59, ref S[572]) + (6d + (Lib.Sin(J.N(J.Add((Val)((J.N(t_161) * 0.9d)), J.Get(b_164, N.id, ref S[573])))) * 0.35d))));
if (J.Eq(J.Get(b_164, N.kind, ref S[575]), (Val)("s"))) { _ = J.Set(J.Tmp(out Val t60, J.Get(o_166, N.position, ref S[576])), N.x, ref S[581], (J.Xn(t60, ref S[577]) + ((Lib.Cos(J.Gn(b_164, N.ax, ref S[578])) * J.N(J.Get(b_164, N.amp, ref S[579]))) * Lib.Sin(J.N(J.Add((Val)((J.N(t_161) * 1.25d)), J.Get(b_164, N.id, ref S[580])))))));
_ = J.Set(J.Tmp(out Val t61, J.Get(o_166, N.position, ref S[582])), N.z, ref S[587], (J.Zn(t61, ref S[583]) + ((Lib.Sin(J.Gn(b_164, N.ax, ref S[584])) * J.N(J.Get(b_164, N.amp, ref S[585]))) * Lib.Sin(J.N(J.Add((Val)((J.N(t_161) * 1.25d)), J.Get(b_164, N.id, ref S[586])))))));
}
_ = J.M(J.Get(o_166, N.rotation, ref S[588]), N.set, ref S[589], (Lib.Sin(J.N(J.Add((Val)((J.N(t_161) * 0.8d)), J.Get(b_164, N.id, ref S[590])))) * 0.05d), 0d, ((sway_165 * 0.4d) + ((Lib.Sin((J.N(t_161) * 13d)) * 0.35d) * J.Gn(b_164, N.swingT, ref S[591]))));
_ = J.Set(J.Tmp(out Val t62, J.M(J.Get(b_164, N.pos, ref S[592]), N.copy, ref S[593], J.Get(o_166, N.position, ref S[594]))), N.y, ref S[596], (J.Yn(t62, ref S[595]) - 6d));
_ = J.Set(J.Get(J.Get(b_164, N.m, ref S[601]), N.rotation, ref S[602]), N.y, ref S[603], ((J.N(J.Get(b_164, N.id, ref S[599])) * 1.3d) + (Lib.Sin(J.N(J.Add((Val)((J.N(t_161) * 0.5d)), J.Get(b_164, N.id, ref S[600])))) * 0.3d)));
bool on_167 = J.Eq(J.Get(self, N.aim, ref S[604]), b_164);
Val k_168 = J.M(J.Get(self, N.chain, ref S[605]), N.includes, ref S[606], b_164);
_ = J.M(J.Get(J.Get(b_164, N.glow, ref S[607]), N.scale, ref S[608]), N.setScalar, ref S[609], (on_167 ? (5.5d + (Lib.Sin((J.N(t_161) * 9d)) * 0.8d)) : (J.T(k_168) ? 4d : 1.6d)));
_ = J.Set(J.Get(J.Get(b_164, N.glow, ref S[612]), N.material, ref S[613]), N.opacity, ref S[614], (on_167 ? 0.95d : (J.T(k_168) ? 0.7d : 0.3d)));
if (J.T(J.Get(b_164, N.muff, ref S[615]))) { _ = J.Set(J.Get(J.Get(b_164, N.muff, ref S[618]), N.rotation, ref S[619]), N.y, ref S[620], (J.N(t_161) * 0.6d));
}
} } }
if (!J.Eq(set_160, self)) { return default(Val);
}
Val gb_162 = J.Get(self, N.great, ref S[621]);
_ = J.Set(gb_162, N.ring, ref S[624], Lib.Max(0d, (J.N(J.Get(gb_162, N.ring, ref S[622])) - (J.N(dt_156) * (J.Eq(J.Get(self, N.stage, ref S[623]), (Val)(2d)) ? 0.12d : 0.5d)))));
_ = J.Set(J.Get(J.Get(self, N.big, ref S[628]), N.rotation, ref S[629]), N.z, ref S[630], (((Lib.Sin((J.N(t_161) * 3.2d)) * 0.45d) * J.N(J.Get(gb_162, N.ring, ref S[627]))) + (Lib.Sin((J.N(t_161) * 0.6d)) * 0.02d)));
_ = J.M(J.Get(J.Get(self, N.halo, ref S[631]), N.scale, ref S[632]), N.setScalar, ref S[633], (J.Eq(J.Get(self, N.aim, ref S[634]), gb_162) ? (18d + (Lib.Sin((J.N(t_161) * 9d)) * 2d)) : (10d + (J.Len(J.Get(self, N.chain, ref S[635])) * 0.8d))));
_ = J.Set(J.Get(J.Get(self, N.halo, ref S[640]), N.material, ref S[641]), N.opacity, ref S[642], (J.Eq(J.Get(self, N.aim, ref S[638]), gb_162) ? 0.9d : Lib.Min(0.85d, (0.25d + (J.Len(J.Get(self, N.chain, ref S[639])) * 0.07d)))));
if (J.Eq(J.Get(self, N.stage, ref S[643]), (Val)(2d))) { Val h_169 = J.Get(G_157, N.heart4, ref S[644]);
_ = J.Set(self, N.w, ref S[646], J.Add(J.Get(self, N.w, ref S[645]), dt_156));
double k_170 = Lib.Min(1d, (J.N(J.Get(self, N.w, ref S[647])) / 7d));
_ = J.Set(h_169, N.wave, ref S[648], ((WAVE_20 * (1d - Math.Pow((1d - k_170), 2d))) * ((k_170 < 1d) ? 1.25d : 1d)));
{ Arr t68 = J.It(J.Get(G_157, N.gloomlings, ref S[649])); for (int it68 = 0; it68 < t68.n; it68++) { Val g_171 = t68.a[it68];
{ if ((((!J.T(J.Get(g_171, N.dead, ref S[650])) && J.Eq(J.Get(g_171, N.isle, ref S[651]), (Val)("gale"))) && !J.T(J.Get(g_171, N.chief, ref S[652]))) && ((k_170 == 1d) || (J.N(J.M(J.Get(g_171, N.pos, ref S[657]), N.distanceTo, ref S[658], J.Get(h_169, N.pos, ref S[659]))) < J.N(J.Get(h_169, N.wave, ref S[660])))))) { _ = J.M(g_171, N.die, ref S[661], G_157, true);
}
} } }
if ((((!J.T(J.Get(self, N.caught, ref S[662])) && (J.Yn(J.Get(pl_158, N.vel, ref S[665]), ref S[666]) < (-4d))) && !J.T(J.Get(J.Get(G_157, N.ray, ref S[667]), N.riding, ref S[668]))) && !J.Eq(J.Get(J.Get(G_157, N.ray, ref S[669]), N.mode, ref S[670]), (Val)("come")))) { _ = J.Set(self, N.caught, ref S[671], true);
if (!J.T(J.Get(J.Get(G_157, N.state, ref S[672]), N.ray, ref S[673]))) { _ = J.Set(J.Get(G_157, N.state, ref S[675]), N.ray, ref S[676], 1d);
_ = J.M(J.Get(G_157, N.ui, ref S[677]), N.banner, ref S[678], "a friend of the wind", "Loft the skyray", "It came to see who was making all that noise");
_ = Lib.setTimeout(J.F0((_32) => J.M(J.Get(G_157, N.ui, ref S[679]), N.hint, ref S[680], string.Concat(M_ui.DPAD_DOWN_6, " calls Loft, wherever you are."), 8d)), 5000d);
}
Val r_172 = J.Get(G_157, N.ray, ref S[681]);
_ = J.Set(r_172, N.yaw, ref S[683], J.Get(pl_158, N.yaw, ref S[682]));
_ = J.M(J.Get(r_172, N.from, ref S[684]), N.set, ref S[685], (J.Xn(p_159, ref S[686]) - (Lib.Sin(J.Gn(pl_158, N.yaw, ref S[687])) * 20d)), (J.Yn(p_159, ref S[688]) - 16d), (J.Zn(p_159, ref S[689]) - (Lib.Cos(J.Gn(pl_158, N.yaw, ref S[690])) * 20d)));
_ = J.Set(r_172, N.stam, ref S[691], 1d);
_ = J.Set(r_172, N.mode, ref S[692], "come");
_ = J.Set(r_172, N.t, ref S[693], 0d);
_ = M_audio.sfx_20((Val)("wisp"), default(Val));
_ = J.M(G_157, N.save, ref S[694]);
}
if ((((k_170 == 1d) && J.T(J.Get(pl_158, N.grounded, ref S[695]))) && !J.T(J.Get(J.Get(G_157, N.ray, ref S[696]), N.riding, ref S[697])))) { _ = J.Set(self, N.stage, ref S[698], 3d);
_ = J.Set(self, N.landT, ref S[699], t_161);
_ = J.Set(h_169, N.wave, ref S[700], WAVE_20);
_ = J.M(pl_158, N.oneShot, ref S[701], "Cheer", 1.6d);
_ = M_audio.sfx_20((Val)("fanfare"), default(Val));
_ = J.M(G_157, N.onGalecrestAwake, ref S[702]);
}
}
return default(Val);
}
public static Val makeBell_24(Val scene_31, Val mat_32, Val home_33, Val id_34, Val kind_35, Val amp_36) { Val m_37 = (Val)new Three.Mesh(bellGeo_28(J.At(KITE_22, (J.N(id_34) % 5d))), mat_32);
Val obj_38 = (Val)new Three.Group();
Val glow_39 = M_fx.glowSprite_24((Val)(16769696d), 1.6d, 0.35d);
_ = J.Set(m_37, N.castShadow, ref S[703], true);
_ = J.Set(J.Get(m_37, N.userData, ref S[705]), N.crisp, ref S[706], true);
_ = J.Set(J.Tmp(out Val t71, J.M(J.Get(obj_38, N.position, ref S[707]), N.copy, ref S[708], home_33)), N.y, ref S[710], (J.Yn(t71, ref S[709]) + 6d));
_ = J.M(obj_38, N.add, ref S[711], m_37);
_ = J.Set(J.Get(m_37, N.position, ref S[713]), N.y, ref S[714], (-6d));
_ = J.Set(J.Get(glow_39, N.position, ref S[716]), N.y, ref S[717], (-6d));
_ = J.M(obj_38, N.add, ref S[718], glow_39);
_ = J.M(scene_31, N.add, ref S[719], obj_38);
return J.O(L11, id_34, home_33, J.M(home_33, N.clone, ref S[720]), kind_35, amp_36, obj_38, m_37, glow_39, 0d, false, 0d);
}
public static Val paint_26(Val g_173, Val c_174, Val f_175) { _ = (g_173 = (J.T(J.Get(g_173, N.index, ref S[721])) ? J.M(g_173, N.toNonIndexed, ref S[722]) : g_173));
Val n_176 = J.Get(J.Get(J.Get(g_173, N.attributes, ref S[723]), N.position, ref S[724]), N.count, ref S[725]);
Val a_177 = Lib.New_Float32Array((J.N(n_176) * 3d));
Val k_178 = (Val)new Three.Color(c_174);
Val q_179 = (Val)new Three.Color();
{ double i_180 = 0d;
for (; (i_180 < J.N(n_176)); i_180++) { { _ = J.M(q_179, N.copy, ref S[726], k_178);
if (J.T(f_175)) { _ = J.M(q_179, N.multiplyScalar, ref S[727], J.C(f_175, J.M(J.Get(J.Get(g_173, N.attributes, ref S[728]), N.position, ref S[729]), N.getX, ref S[730], i_180), J.M(J.Get(J.Get(g_173, N.attributes, ref S[731]), N.position, ref S[732]), N.getY, ref S[733], i_180)));
}
_ = J.M(a_177, N.set, ref S[734], J.A(J.Get(q_179, N.r, ref S[735]), J.Get(q_179, N.g, ref S[736]), J.Get(q_179, N.b, ref S[737])), (i_180 * 3d));
} } }
_ = J.M(g_173, N.setAttribute, ref S[738], "color", (Val)new Three.BufferAttribute(a_177, 3d));
_ = J.M(g_173, N.deleteAttribute, ref S[739], "uv");
return g_173;
}
public static Val profile_27(double k_181) => (Val)new Three.LatheGeometry(J.M(J.A(J.A(0.05d, 0.62d), J.A(0.24d, 0.6d), J.A(0.34d, 0.45d), J.A(0.4d, 0.1d), J.A(0.5d, (-0.25d)), J.A(0.72d, (-0.55d)), J.A(0.76d, (-0.68d)), J.A(0.66d, (-0.66d)), J.A(0.5d, (-0.35d))), N.map, ref S[740], J.F1((_36, p36_0) => { Val x_182 = J.At(p36_0, 0d);
Val y_183 = J.At(p36_0, 1d);
return (Val)new Three.Vector2((J.N(x_182) * k_181), (J.N(y_183) * k_181)); })), 20d);
public static Val bellGeo_28(Val col_184) { Val kite_185 = (Val)new Three.BufferGeometry();
_ = J.M(kite_185, N.setAttribute, ref S[741], "position", (Val)new Three.Float32BufferAttribute(J.A(0d, 1.7d, 0d, (-1.2d), 0.3d, 0.1d, 0d, 0d, 0.4d, 0d, 1.7d, 0d, 0d, 0d, 0.4d, 1.2d, 0.3d, 0.1d, (-1.2d), 0.3d, 0.1d, 0d, (-1.9d), 0d, 0d, 0d, 0.4d, 0d, 0d, 0.4d, 0d, (-1.9d), 0d, 1.2d, 0.3d, 0.1d), 3d));
_ = J.M(kite_185, N.setAttribute, ref S[742], "uv", (Val)new Three.Float32BufferAttribute(J.M(Lib.New_Array(24d), N.fill, ref S[743], 0d), 2d));
_ = J.M(kite_185, N.computeVertexNormals, ref S[744]);
_ = J.M(kite_185, N.rotateX, ref S[745], (-0.5d));
_ = J.M(kite_185, N.translate, ref S[746], 0d, 6.2d, 0d);
Val parts_186 = J.A(paint_26(kite_185, col_184, J.F1((_38, x_187) => (Val)(((J.N(x_187) > 0.01d) ? 1.15d : ((J.N(x_187) < (-0.01d)) ? 0.85d : 1d))))), paint_26(J.M((Val)new Three.CylinderGeometry(0.035d, 0.035d, 5.5d, 5d), N.translate, ref S[747], 0d, 3.3d, 0d), (Val)(6967344d), default(Val)), paint_26(profile_27(1.25d), (Val)(13146696d), default(Val)), paint_26(J.M((Val)new Three.SphereGeometry(0.2d, 10d, 8d), N.translate, ref S[748], 0d, (-0.85d), 0d), (Val)(8018472d), default(Val)));
{ double i_188 = 0d;
for (; (i_188 < 4d); i_188++) { { _ = J.M(parts_186, N.push, ref S[749], paint_26(J.M(J.M((Val)new Three.ConeGeometry(0.22d, 0.5d, 4d), N.rotateZ, ref S[750], (J.T((i_188 % 2d)) ? 1.57d : (-1.57d))), N.translate, ref S[751], (0.3d * Lib.Sin((i_188 * 1.7d))), (3.9d - (i_188 * 0.55d)), ((-0.9d) - (i_188 * 0.1d))), col_184, default(Val)));
} } }
return Three.mergeGeometries(parts_186);
}
public static Val bigGeo_29() { return Three.mergeGeometries(J.A(paint_26(J.M(profile_27(5d), N.translate, ref S[752], 0d, (-5.5d), 0d), (Val)(13672512d), default(Val)), paint_26(J.M((Val)new Three.SphereGeometry(0.9d, 16d, 12d), N.translate, ref S[753], 0d, (-9.2d), 0d), (Val)(8018472d), default(Val)), paint_26((Val)new Three.CylinderGeometry(0.25d, 0.25d, 5d, 8d), (Val)(5917242d), default(Val)), paint_26(J.M(J.M((Val)new Three.TorusGeometry(2.05d, 0.2d, 8d, 28d), N.rotateX, ref S[754], (Math.PI / 2d)), N.translate, ref S[755], 0d, (-5.2d), 0d), (Val)(10119720d), default(Val))));
}
public static Val muffGeo_30() { Val g_189 = (Val)new Three.IcosahedronGeometry(1.35d, 3d);
Val p_190 = J.Get(J.Get(g_189, N.attributes, ref S[756]), N.position, ref S[757]);
{ double i_191 = 0d;
for (; (i_191 < J.N(J.Get(p_190, N.count, ref S[759]))); i_191++) { { _ = J.M(v_15, N.fromBufferAttribute, ref S[760], p_190, i_191);
double k_192 = (1d + (Lib.Max(0d, ((Lib.Sin((J.Xn(v_15, ref S[761]) * 5d)) * Lib.Sin(((J.Yn(v_15, ref S[762]) * 4d) + 1d))) * Lib.Sin((J.Zn(v_15, ref S[763]) * 5d)))) * 0.7d));
_ = J.M(p_190, N.setXYZ, ref S[764], i_191, (J.Xn(v_15, ref S[765]) * k_192), (J.Yn(v_15, ref S[766]) * k_192), (J.Zn(v_15, ref S[767]) * k_192));
} } }
_ = J.M(g_189, N.computeVertexNormals, ref S[768]);
return g_189;
}
}
}
