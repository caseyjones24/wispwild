// Written by unity/tools/translate from src/pig.js. Do not edit: change the browser game and run the tool again.
#pragma warning disable
using System;
using Unity.IL2CPP.CompilerServices;

namespace Wisp.Js {
[Il2CppSetOption(Option.NullChecks, false), Il2CppSetOption(Option.ArrayBoundsChecks, false)]
public static class M_pig {
static readonly Site[] S = new Site[619];
static readonly Lit L0 = new Lit(N.n, N.color, N.speed, N.life, N.size, N.flat);
static readonly Lit L1 = new Lit(N.x, N.y, N.z);
static readonly Lit L2 = new Lit(N.color, N.life, N.size);
static readonly Lit L3 = new Lit(N.grain, N.emissive);
static readonly Lit L4 = new Lit(N.g, N.body, N.head, N.ears, N.tail, N.legs);
public static Val v_14;
public static double V0_15;
public static double BOOST_16;
public static double HOLD_17;
public static readonly Cls Pig_20 = new Cls("Pig");
internal static bool begun;
// As before the first start: nothing of the last one is held on to.
public static void Again() { begun = false; v_14 = default(Val); V0_15 = default(double); BOOST_16 = default(double); HOLD_17 = default(double); }
public static void Init() { if (begun) return; begun = true;
M_world.Init();
M_fx.Init();
M_audio.Init();
M_input.Init();
M_beasts.Init();
Main();
}
static Val Main() { Val self = default(Val);
v_14 = (Val)new Three.Vector3();
V0_15 = 16.5d;
BOOST_16 = 25d;
HOLD_17 = 6.5d;
Pig_20.Setup(default(Val));
Pig_20.ctor = (Fn)J.F4(Pig_20_ctor).o;
Pig_20.Method(N.mount, J.F1(Pig_20_mount));
Pig_20.Method(N.squeal, J.F0(Pig_20_squeal));
Pig_20.Method(N.leave, J.F2(Pig_20_leave));
Pig_20.Method(N.run, J.F3(Pig_20_run));
Pig_20.Method(N.hop, J.F1(Pig_20_hop));
Pig_20.Method(N.smash, J.F0(Pig_20_smash));
Pig_20.Method(N.swing, J.F3(Pig_20_swing));
Pig_20.Method(N.drive, J.F3(Pig_20_drive));
Pig_20.Method(N.update, J.F2(Pig_20_update));
return default(Val);
}
public static Val Pig_20_ctor(Val self, Val G_60, Val pos_61, Val lv_62, Val p1_3) { Val o_63 = J.Def(p1_3) ? p1_3 : (Val)J.O0();
_ = J.Set(self, N.G, ref S[0], G_60);
_ = J.Set(self, N.lv, ref S[1], lv_62);
_ = J.Set(self, N.home, ref S[3], J.M(pos_61, N.clone, ref S[2]));
_ = J.Set(self, N.pos, ref S[5], J.M(pos_61, N.clone, ref S[4]));
_ = J.Set(self, N.vy, ref S[6], 0d);
_ = J.Set(self, N.sp, ref S[7], 0d);
_ = J.Set(self, N.yaw, ref S[9], (J.T(out double t1, J.Gn(o_63, N.yaw, ref S[8])) ? t1 : 0d));
_ = J.Set(self, N.t, ref S[10], (Lib.Random() * 9d));
_ = J.Set(self, N.air, ref S[11], false);
_ = J.Set(self, N.name, ref S[13], (J.T(out Val t2, J.Get(o_63, N.name, ref S[12])) ? t2 : (Val)("Pudding")));
_ = J.Set(self, N.shape, ref S[17], pigShape_19(J.Get(o_63, N.col, ref S[14]), J.Get(o_63, N.spot, ref S[15]), J.Get(o_63, N.seed, ref S[16])));
_ = J.Set(J.Get(J.Get(J.Get(self, N.shape, ref S[21]), N.g, ref S[22]), N.userData, ref S[23]), N.level, ref S[24], lv_62);
_ = J.M(J.Get(G_60, N.scene, ref S[25]), N.add, ref S[26], J.Get(J.Get(self, N.shape, ref S[27]), N.g, ref S[28]));
_ = J.M(J.Get(J.Get(J.Get(self, N.shape, ref S[29]), N.g, ref S[30]), N.scale, ref S[31]), N.setScalar, ref S[32], (J.T(out double t4, J.Gn(o_63, N.scale, ref S[33])) ? t4 : 1.12d));
_ = J.Set(self, N.state, ref S[35], (J.T(out Val t5, J.Get(o_63, N.state, ref S[34])) ? t5 : (Val)("wild")));
_ = J.Set(self, N.boost, ref S[36], 0d);
_ = J.Set(self, N.dizzy, ref S[37], 0d);
_ = J.Set(self, N.on, ref S[38], false);
_ = J.Set(self, N.lean, ref S[39], 0d);
_ = J.Set(self, N.st, ref S[40], 0d);
_ = J.Set(self, N.go, ref S[41], 0d);
_ = J.Set(self, N.off, ref S[42], 0d);
return default(Val);
}
public static Val Pig_20_mount(Val self, Val tame_64) { Val G_65 = J.Get(self, N.G, ref S[43]);
Val pl_66 = J.Get(G_65, N.player, ref S[44]);
_ = J.Set(self, N.on, ref S[45], true);
_ = J.Set(G_65, N.hang, ref S[46], self);
_ = J.Set(self, N.holdT, ref S[47], 0d);
_ = J.Set(self, N.bal, ref S[48], 0d);
_ = J.Set(pl_66, N.yaw, ref S[50], J.Get(self, N.yaw, ref S[49]));
_ = J.M(J.Get(pl_66, N.vel, ref S[51]), N.set, ref S[52], 0d, 0d, 0d);
_ = J.Set(pl_66, N.pound, ref S[53], 0d);
_ = J.M(J.Get(pl_66, N.pos, ref S[54]), N.set, ref S[55], J.X(J.Get(self, N.pos, ref S[56]), ref S[57]), (J.Yn(J.Get(self, N.pos, ref S[58]), ref S[59]) + 1.6d), J.Z(J.Get(self, N.pos, ref S[60]), ref S[61]));
_ = J.Set(self, N.seat, ref S[64], J.M(J.Get(pl_66, N.pos, ref S[62]), N.clone, ref S[63]));
_ = J.Set(G_65, N.camOut, ref S[65], 3d);
_ = M_audio.sfx_20((Val)("pop"), default(Val));
_ = J.M(self, N.squeal, ref S[66]);
_ = M_input.rumble_8(0.5d, 0.5d, 200d);
if (!J.T(tame_64)) { _ = J.Set(self, N.state, ref S[67], "rodeo");
_ = J.M(J.Get(G_65, N.ui, ref S[68]), N.hint, ref S[69], "Hold on! Lean the <b>other way</b> from her.", HOLD_17);
} else if (!J.T(J.Get(J.Get(J.Get(G_65, N.state, ref S[70]), N.seen, ref S[71]), N.pig, ref S[72]))) { _ = J.Set(J.Get(J.Get(G_65, N.state, ref S[75]), N.seen, ref S[76]), N.pig, ref S[77], 1d);
_ = J.M(J.Get(G_65, N.ui, ref S[78]), N.hint, ref S[79], "<span class=\"btn a\">A</span> jumps, <span class=\"btn\">B</span> hops off. She does not stop for gloomlings.", 8d);
}

return default(Val);
}
public static Val Pig_20_squeal(Val self) { _ = M_audio.sfx_20((Val)("slip"), default(Val));
_ = M_audio.sfx_20((Val)("pop"), default(Val));
return default(Val);
}
public static Val Pig_20_leave(Val self, Val p4_0, Val p4_1) { Val up_67 = J.Def(p4_0) ? p4_0 : (Val)(9d);
Val side_68 = J.Def(p4_1) ? p4_1 : (Val)(0d);
Val G_69 = J.Get(self, N.G, ref S[80]);
Val pl_70 = J.Get(G_69, N.player, ref S[81]);
_ = J.Set(self, N.on, ref S[82], false);
_ = J.Set(self, N.off, ref S[83], 0.8d);
if (J.Eq(J.Get(G_69, N.hang, ref S[84]), self)) { _ = J.Set(G_69, N.hang, ref S[85], Val.Null);
}
_ = J.Set(G_69, N.camOut, ref S[86], 0d);
_ = J.M(J.Get(pl_70, N.vel, ref S[87]), N.set, ref S[88], (((Lib.Sin(J.Gn(self, N.yaw, ref S[89])) * J.N(J.Get(self, N.sp, ref S[90]))) * 0.5d) + (Lib.Cos(J.Gn(self, N.yaw, ref S[91])) * J.N(side_68))), up_67, (((Lib.Cos(J.Gn(self, N.yaw, ref S[92])) * J.N(J.Get(self, N.sp, ref S[93]))) * 0.5d) - (Lib.Sin(J.Gn(self, N.yaw, ref S[94])) * J.N(side_68))));
_ = J.Set(pl_70, N.grounded, ref S[95], false);
_ = J.Set(pl_70, N.standingOn, ref S[96], Val.Null);
_ = J.Set(pl_70, N.jumpsUsed, ref S[97], 0d);
_ = J.Set(pl_70, N.airDodged, ref S[98], false);
_ = J.Set(pl_70, N.airDodges, ref S[99], 0d);
_ = J.Set(pl_70, N.gustJumped, ref S[100], false);
return default(Val);
}
public static Val Pig_20_run(Val self, Val dt_71, Val sp_72, Val p5_2) { Val tame_73 = J.Def(p5_2) ? p5_2 : (Val)(true);
Val p_74 = J.Get(self, N.pos, ref S[101]);
double fx_75 = Lib.Sin(J.Gn(self, N.yaw, ref S[102]));
double fz_76 = Lib.Cos(J.Gn(self, N.yaw, ref S[103]));
Val hit_77 = Val.Null;
double nx_78 = (J.Xn(p_74, ref S[104]) + ((fx_75 * J.N(sp_72)) * J.N(dt_71)));
double nz_79 = (J.Zn(p_74, ref S[105]) + ((fz_76 * J.N(sp_72)) * J.N(dt_71)));
double gy_80 = M_world.groundAt_145(nx_78, nz_79, (J.Yn(p_74, ref S[106]) + 1.4d));
if ((((gy_80 < (-100000000d)) && !J.T(J.Get(self, N.air, ref S[107]))) && !J.T(J.Get(self, N.on, ref S[108])))) { return (Val)("edge");
}
_ = J.Set(p_74, N.x, ref S[109], nx_78);
_ = J.Set(p_74, N.z, ref S[110], nz_79);
{ Arr t7 = J.It(M_world.colliders_155); for (int it7 = 0; it7 < t7.n; it7++) { Val c_82 = t7.a[it7];
{ if (((J.T(J.Get(c_82, N.camOnly, ref S[111])) || (J.Yn(p_74, ref S[114]) > (J.N(J.Get(c_82, N.top, ref S[115])) - 0.4d))) || ((J.Yn(p_74, ref S[118]) + 1d) < J.N((J.NN(out Val t9, J.Get(c_82, N.bottom, ref S[119])) ? t9 : (Val)((-1000000000d))))))) { continue;
}
double dx_83 = (J.Xn(p_74, ref S[120]) - J.Xn(c_82, ref S[121]));
double dz_84 = (J.Zn(p_74, ref S[122]) - J.Zn(c_82, ref S[123]));
double r_85 = (J.Gn(c_82, N.r, ref S[124]) + 0.75d);
double d2_86 = ((dx_83 * dx_83) + (dz_84 * dz_84));
if (((d2_86 < (r_85 * r_85)) && (d2_86 > 0.000001d))) { double d_87 = Math.Sqrt(d2_86);
double into_88 = ((-((fx_75 * dx_83) + (fz_76 * dz_84))) / d_87);
_ = J.Set(p_74, N.x, ref S[126], (J.Xn(c_82, ref S[125]) + ((dx_83 / d_87) * r_85)));
_ = J.Set(p_74, N.z, ref S[128], (J.Zn(c_82, ref S[127]) + ((dz_84 / d_87) * r_85)));
if ((into_88 > 0.75d)) { _ = (hit_77 = c_82);
}
}
} } }
double g_81 = M_world.groundAt_145(J.Xn(p_74, ref S[129]), J.Zn(p_74, ref S[130]), (J.Yn(p_74, ref S[131]) + 1.4d));
if (J.T(J.Get(self, N.air, ref S[132]))) { _ = J.Set(self, N.vy, ref S[134], (J.N(J.Get(self, N.vy, ref S[133])) - (34d * J.N(dt_71))));
_ = J.Set(p_74, N.y, ref S[137], (J.Yn(p_74, ref S[135]) + (J.N(J.Get(self, N.vy, ref S[136])) * J.N(dt_71))));
if ((J.Yn(p_74, ref S[139]) <= g_81)) { _ = J.Set(p_74, N.y, ref S[140], g_81);
_ = J.Set(self, N.air, ref S[141], false);
if ((J.N(J.Get(self, N.vy, ref S[143])) < (-12d))) { _ = M_audio.sfx_20((Val)("land"), default(Val));
_ = M_input.rumble_8(0.4d, 0.3d, 90d);
_ = M_fx.burst_22(p_74, J.O(L0, 14d, 14731408d, 4d, 0.4d, 0.4d, true));
}
_ = J.Set(self, N.vy, ref S[144], 0d);
}
} else if ((g_81 < (J.Yn(p_74, ref S[146]) - 0.9d))) { _ = J.Set(self, N.air, ref S[147], true);
_ = J.Set(self, N.vy, ref S[149], Lib.Max(0d, (J.T(out double t10, J.Gn(self, N.rise, ref S[148])) ? t10 : 0d)));
} else { _ = J.Set(self, N.rise, ref S[151], Lib.Min(9d, ((g_81 - J.Yn(p_74, ref S[150])) / Lib.Max(J.N(dt_71), 0.001d))));
_ = J.Set(p_74, N.y, ref S[152], g_81);
}

if ((J.Yn(p_74, ref S[154]) < (-30d))) { _ = J.M(p_74, N.copy, ref S[155], J.Get(self, N.home, ref S[156]));
_ = J.Set(self, N.air, ref S[157], false);
_ = J.Set(self, N.vy, ref S[158], 0d);
_ = J.Set(self, N.sp, ref S[159], 0d);
}
return hit_77;
}
public static Val Pig_20_hop(Val self, Val p6_0) { Val k_89 = J.Def(p6_0) ? p6_0 : (Val)(13d);
if (J.T(J.Get(self, N.air, ref S[160]))) { return default(Val);
}
_ = J.Set(self, N.air, ref S[161], true);
_ = J.Set(self, N.vy, ref S[163], J.Add(k_89, (Val)(Lib.Max(0d, ((J.T(out double t11, J.Gn(self, N.rise, ref S[162])) ? t11 : 0d) * 0.35d)))));
_ = J.Set(J.Tmp(out Val t12, J.Get(self, N.pos, ref S[164])), N.y, ref S[166], (J.Yn(t12, ref S[165]) + 0.05d));
_ = M_audio.sfx_20((Val)("jump"), default(Val));
return default(Val);
}
public static Val Pig_20_smash(Val self) { Val G_90 = J.Get(self, N.G, ref S[167]);
Val p_91 = J.Get(self, N.pos, ref S[168]);
if ((Math.Abs(J.N(J.Get(self, N.sp, ref S[170]))) < 9d)) { return default(Val);
}
{ Arr t13 = J.It(J.Get(G_90, N.gloomlings, ref S[171])); for (int it13 = 0; it13 < t13.n; it13++) { Val g_92 = t13.a[it13];
{ if ((((!J.T(J.Get(g_92, N.dead, ref S[172])) && (Lib.Hypot((J.Xn(J.Get(g_92, N.pos, ref S[179]), ref S[180]) - J.Xn(p_91, ref S[181])), (J.Zn(J.Get(g_92, N.pos, ref S[182]), ref S[183]) - J.Zn(p_91, ref S[184]))) < 2.1d)) && (Math.Abs((J.Yn(J.Get(g_92, N.pos, ref S[188]), ref S[189]) - J.Yn(p_91, ref S[190]))) < 2.2d)) && !J.Gt(J.Get(g_92, N.pigT, ref S[193]), J.Get(G_90, N.time, ref S[194])))) { _ = J.Set(g_92, N.pigT, ref S[196], J.Add(J.Get(G_90, N.time, ref S[195]), (Val)(0.6d)));
_ = J.M(g_92, N.damage, ref S[197], 2d, p_91, G_90, 15d, true);
_ = J.M(J.Get(self, N.G, ref S[198]), N.shake, ref S[199], 0.2d);
_ = M_input.rumble_8(0.5d, 0.3d, 90d);
}
} } }
if (J.NN(out Val t14, J.Get(G_90, N.lands, ref S[200])) && J.NN(out Val t15, J.Get(t14, N.smash, ref S[201]))) { _ = J.CS(t15, t14, p_91, 1.7d); }
return default(Val);
}
public static Val Pig_20_swing(Val self, Val dt_93, Val input_94, Val cam_95) { Val G_96 = J.Get(self, N.G, ref S[202]);
Val pl_97 = J.Get(G_96, N.player, ref S[203]);
Val none_98 = (Val)J.O0().Spread(input_94).Put(N.pressed, (Val)J.O0());
if ((!J.T(J.Get(self, N.on, ref S[204])) || (J.N(J.M(J.Get(pl_97, N.pos, ref S[208]), N.distanceTo, ref S[209], J.Get(self, N.seat, ref S[210]))) > 5d))) { _ = J.M(self, N.leave, ref S[211], 0d);
_ = J.M(pl_97, N.update, ref S[212], dt_93, input_94, J.Get(cam_95, N.yaw, ref S[213]), G_96);
return default(Val);
}
_ = J.Set(self, N.off, ref S[214], 0d);
if (J.Eq(J.Get(self, N.state, ref S[215]), (Val)("rodeo"))) { _ = J.Set(self, N.holdT, ref S[217], J.Add(J.Get(self, N.holdT, ref S[216]), dt_93));
_ = J.Set(self, N.yaw, ref S[221], (J.Gn(self, N.yaw, ref S[218]) + (((Lib.Sin((J.N(J.Get(self, N.t, ref S[219])) * 1.7d)) * 1.9d) + (Lib.Sin((J.N(J.Get(self, N.t, ref S[220])) * 3.1d)) * 1.4d)) * J.N(dt_93))));
_ = J.Set(self, N.sp, ref S[224], J.Add(J.Get(self, N.sp, ref S[222]), (Val)(((12d - J.N(J.Get(self, N.sp, ref S[223]))) * Lib.Min(1d, (J.N(dt_93) * 3d))))));
if ((J.T(J.M(self, N.run, ref S[225], dt_93, J.Get(self, N.sp, ref S[226]))) || (M_world.groundAt_145((J.Xn(J.Get(self, N.pos, ref S[235]), ref S[236]) + (Lib.Sin(J.Gn(self, N.yaw, ref S[237])) * 7d)), (J.Zn(J.Get(self, N.pos, ref S[238]), ref S[239]) + (Lib.Cos(J.Gn(self, N.yaw, ref S[240])) * 7d)), (J.Yn(J.Get(self, N.pos, ref S[241]), ref S[242]) + 3d)) < (-100000000d)))) { _ = J.Set(self, N.yaw, ref S[244], (J.Gn(self, N.yaw, ref S[243]) + (J.N(dt_93) * 9d)));
}
if ((Lib.Sin((J.N(J.Get(self, N.t, ref S[246])) * 7d)) > 0.9d)) { _ = J.M(self, N.hop, ref S[247], 6d);
}
double shove_100 = ((Lib.Sin((J.N(J.Get(self, N.t, ref S[248])) * 1.35d)) * 1.25d) + (Lib.Sin(((J.N(J.Get(self, N.t, ref S[249])) * 2.6d) + 1d)) * 0.6d));
double k_101 = Lib.Min(1d, (J.N(J.Get(self, N.holdT, ref S[250])) / 2d));
_ = J.Set(self, N.bal, ref S[254], (J.Gn(self, N.bal, ref S[251]) + ((((shove_100 * k_101) + (J.Gn(self, N.bal, ref S[252]) * 0.8d)) + ((J.T(out double t16, J.Gn(input_94, N.moveX, ref S[253])) ? t16 : 0d) * 3.2d)) * J.N(dt_93))));
_ = J.Set(self, N.bal, ref S[256], (J.Gn(self, N.bal, ref S[255]) * (1d - (J.N(dt_93) * 0.35d))));
_ = J.Set(self, N.lean, ref S[260], J.Add(J.Get(self, N.lean, ref S[257]), (Val)((((J.Gn(self, N.bal, ref S[258]) * 0.95d) - J.N(J.Get(self, N.lean, ref S[259]))) * Lib.Min(1d, (J.N(dt_93) * 9d))))));
if ((Math.Abs(J.Gn(self, N.bal, ref S[262])) > 1.05d)) { _ = J.M(self, N.leave, ref S[263], 11d, (Lib.Sign(J.Gn(self, N.bal, ref S[264])) * (-9d)));
_ = J.Set(self, N.state, ref S[265], "wild");
_ = J.M(self, N.squeal, ref S[266]);
_ = J.M(J.Get(G_96, N.ui, ref S[267]), N.call, ref S[268], "Gus", "Ouch. That's exactly how she got me!", 4d);
_ = J.M(pl_97, N.update, ref S[269], dt_93, none_98, J.Get(cam_95, N.yaw, ref S[270]), G_96);
return default(Val);
}
if ((J.N(J.Get(self, N.holdT, ref S[272])) > HOLD_17)) { _ = J.Set(self, N.state, ref S[273], "tame");
_ = J.Set(self, N.bal, ref S[274], 0d);
if (J.NN(out Val t17, J.Get(self, N.onTame, ref S[275]))) { _ = J.CS(t17, self); }
}
} else { if (J.T(J.Get(J.Get(input_94, N.pressed, ref S[276]), N.dodge, ref S[277]))) { _ = J.M(self, N.leave, ref S[278]);
_ = J.M(pl_97, N.update, ref S[279], dt_93, none_98, J.Get(cam_95, N.yaw, ref S[280]), G_96);
return default(Val);
}
if (J.T(J.Get(J.Get(input_94, N.pressed, ref S[281]), N.jump, ref S[282]))) { _ = J.M(self, N.hop, ref S[283]);
}
double mx_102 = J.Gn(input_94, N.moveX, ref S[284]);
double my_103 = J.Gn(input_94, N.moveY, ref S[285]);
double mag_104 = Lib.Min(1d, Lib.Hypot(mx_102, my_103));
double c_105 = Lib.Cos(J.Gn(cam_95, N.yaw, ref S[286]));
double s_106 = Lib.Sin(J.Gn(cam_95, N.yaw, ref S[287]));
double top_107 = (((J.N(J.Get(self, N.boost, ref S[289])) > 0d) ? BOOST_16 : V0_15) * mag_104);
_ = J.Set(self, N.boost, ref S[291], Lib.Max(0d, (J.N(J.Get(self, N.boost, ref S[290])) - J.N(dt_93))));
if (J.T(J.Get(self, N.locked, ref S[292]))) { _ = J.Set(self, N.sp, ref S[293], 0d);
} else if ((mag_104 > 0.15d)) { double d_108 = wrap_18((Lib.Atan2(((c_105 * mx_102) + (s_106 * my_103)), (((-s_106) * mx_102) + (c_105 * my_103))) - J.Gn(self, N.yaw, ref S[294])));
double turn_109 = ((3.9d - (Lib.Min(1d, (J.N(J.Get(self, N.sp, ref S[295])) / BOOST_16)) * 1.5d)) * J.N(dt_93));
_ = J.Set(self, N.yaw, ref S[297], (J.Gn(self, N.yaw, ref S[296]) + Lib.Max((-turn_109), Lib.Min(turn_109, d_108))));
_ = J.Set(self, N.lean, ref S[301], J.Add(J.Get(self, N.lean, ref S[298]), (Val)(((Lib.Max((-0.38d), Lib.Min(0.38d, ((((-d_108) * 0.4d) * J.N(J.Get(self, N.sp, ref S[299]))) / V0_15))) - J.N(J.Get(self, N.lean, ref S[300]))) * Lib.Min(1d, (J.N(dt_93) * 7d))))));
_ = J.Set(self, N.sp, ref S[306], J.Add(J.Get(self, N.sp, ref S[302]), (Val)((((top_107 * ((Math.Abs(d_108) > 2d) ? 0.35d : 1d)) - J.N(J.Get(self, N.sp, ref S[303]))) * Lib.Min(1d, (J.N(dt_93) * ((top_107 > J.N(J.Get(self, N.sp, ref S[305]))) ? 1.7d : 2.6d)))))));
} else { _ = J.Set(self, N.sp, ref S[308], (J.N(J.Get(self, N.sp, ref S[307])) * Lib.Max(0d, (1d - (J.N(dt_93) * 2.4d)))));
_ = J.Set(self, N.lean, ref S[310], (J.N(J.Get(self, N.lean, ref S[309])) * (1d - (J.N(dt_93) * 6d))));
}

if ((J.T(J.M(self, N.run, ref S[311], dt_93, J.Get(self, N.sp, ref S[312]))) && (J.N(J.Get(self, N.sp, ref S[314])) > 8d))) { _ = J.Set(self, N.sp, ref S[316], (J.N(J.Get(self, N.sp, ref S[315])) * (-0.35d)));
_ = J.M(self, N.squeal, ref S[317]);
_ = J.M(G_96, N.shake, ref S[318], 0.3d);
_ = M_input.rumble_8(0.7d, 0.4d, 150d);
}
if (((J.T(J.Get(input_94, N.usingPad, ref S[319])) && (Math.Abs((J.T(out double t19, J.Gn(input_94, N.lookX, ref S[321])) ? t19 : 0d)) < 0.2d)) && (J.N(J.Get(self, N.sp, ref S[323])) > 3d))) { _ = J.Set(cam_95, N.yaw, ref S[327], (J.Gn(cam_95, N.yaw, ref S[324]) + (wrap_18(((J.Gn(self, N.yaw, ref S[325]) - Math.PI) - J.Gn(cam_95, N.yaw, ref S[326]))) * Lib.Min(1d, (J.N(dt_93) * 2.2d)))));
}
}
_ = J.M(self, N.smash, ref S[328]);
if (((!J.T(J.Get(self, N.air, ref S[329])) && (J.N(J.Get(self, N.sp, ref S[331])) > 10d)) && (Lib.Random() < (J.N(dt_93) * 30d)))) { _ = M_fx.spawn_19(J.M(J.M(v_14, N.copy, ref S[332], J.Get(self, N.pos, ref S[333])), N.setY, ref S[334], (J.Yn(J.Get(self, N.pos, ref S[335]), ref S[336]) + 0.2d)), J.O(L1, ((-Lib.Sin(J.Gn(self, N.yaw, ref S[337]))) * 4d), 2d, ((-Lib.Cos(J.Gn(self, N.yaw, ref S[338]))) * 4d)), J.O(L2, ((J.N(J.Get(self, N.boost, ref S[340])) > 0d) ? 16760912d : 14205072d), 0.5d, 0.5d));
}
double bob_99 = (J.T(J.Get(self, N.air, ref S[341])) ? 0d : ((Math.Abs(Lib.Sin((((J.N(J.Get(self, N.t, ref S[342])) * 1d) * Lib.Max(4d, J.N(J.Get(self, N.sp, ref S[343])))) * 0.75d))) * 0.14d) * Lib.Min(1d, (Math.Abs(J.N(J.Get(self, N.sp, ref S[344]))) / 8d))));
_ = J.M(J.Get(pl_97, N.pos, ref S[345]), N.set, ref S[346], J.X(J.Get(self, N.pos, ref S[347]), ref S[348]), ((J.Yn(J.Get(self, N.pos, ref S[349]), ref S[350]) + 1.62d) + bob_99), J.Z(J.Get(self, N.pos, ref S[351]), ref S[352]));
_ = J.M(J.Get(pl_97, N.vel, ref S[353]), N.set, ref S[354], (Lib.Sin(J.Gn(self, N.yaw, ref S[355])) * J.N(J.Get(self, N.sp, ref S[356]))), J.Get(self, N.vy, ref S[357]), (Lib.Cos(J.Gn(self, N.yaw, ref S[358])) * J.N(J.Get(self, N.sp, ref S[359]))));
_ = J.Set(pl_97, N.yaw, ref S[361], J.Get(self, N.yaw, ref S[360]));
_ = J.Set(pl_97, N.grounded, ref S[362], false);
_ = J.Set(pl_97, N.airT, ref S[363], 0d);
_ = J.Set(self, N.seat, ref S[366], J.M(J.Get(pl_97, N.pos, ref S[364]), N.clone, ref S[365]));
if (((M_world.groundAt_145(J.Xn(J.Get(pl_97, N.pos, ref S[373]), ref S[374]), J.Zn(J.Get(pl_97, N.pos, ref S[375]), ref S[376]), J.Yn(J.Get(pl_97, N.pos, ref S[377]), ref S[378])) > (-100000000d)) && !J.T(J.Get(self, N.air, ref S[379])))) { _ = J.M(J.Get(pl_97, N.lastSafe, ref S[380]), N.copy, ref S[381], J.Get(self, N.pos, ref S[382]));
}
_ = J.M(pl_97, N.ridePose, ref S[383], dt_93, G_96, J.Get(self, N.lean, ref S[384]), 0d);
if (J.Eq(J.Get(self, N.state, ref S[385]), (Val)("rodeo"))) { _ = J.Set(J.Get(J.Get(pl_97, N.model, ref S[389]), N.rotation, ref S[390]), N.z, ref S[391], ((-J.N(J.Get(self, N.lean, ref S[388]))) * 1.3d));
}
return default(Val);
}
public static Val Pig_20_drive(Val self, Val dt_110, Val yaw_111, Val sp_112) { _ = J.Set(self, N.yaw, ref S[394], (J.Gn(self, N.yaw, ref S[392]) + Lib.Max(((-5d) * J.N(dt_110)), Lib.Min((5d * J.N(dt_110)), wrap_18((J.N(yaw_111) - J.Gn(self, N.yaw, ref S[393])))))));
_ = J.Set(self, N.sp, ref S[397], J.Add(J.Get(self, N.sp, ref S[395]), (Val)(((J.N(sp_112) - J.N(J.Get(self, N.sp, ref S[396]))) * Lib.Min(1d, (J.N(dt_110) * 2.5d))))));
return J.M(self, N.run, ref S[398], dt_110, J.Get(self, N.sp, ref S[399]));
}
public static Val Pig_20_update(Val self, Val dt_113, Val p10_1) { Val near_114 = J.Def(p10_1) ? p10_1 : (Val)(true);
double run_119 = default(double);
double f_120 = default(double);
Val G_115 = J.Get(self, N.G, ref S[400]);
Val pl_116 = J.Get(G_115, N.player, ref S[401]);
Val p_117 = J.Get(self, N.pos, ref S[402]);
Val S_118 = J.Get(self, N.shape, ref S[403]);
_ = J.Set(self, N.t, ref S[405], J.Add(J.Get(self, N.t, ref S[404]), dt_113));
_ = J.Set(self, N.off, ref S[407], Lib.Max(0d, (J.N(J.Get(self, N.off, ref S[406])) - J.N(dt_113))));
if ((J.T(J.Get(self, N.on, ref S[408])) && !J.Eq(J.Get(G_115, N.hang, ref S[409]), self))) { _ = J.M(self, N.leave, ref S[410], 0d);
}
if ((!J.T(J.Get(self, N.on, ref S[411])) && !J.T(J.Get(self, N.racing, ref S[412])))) { double dx_121 = (J.Xn(p_117, ref S[413]) - J.Xn(J.Get(pl_116, N.pos, ref S[414]), ref S[415]));
double dz_122 = (J.Zn(p_117, ref S[416]) - J.Zn(J.Get(pl_116, N.pos, ref S[417]), ref S[418]));
double d_123 = Lib.Hypot(dx_121, dz_122);
if (J.Eq(J.Get(self, N.state, ref S[419]), (Val)("wild"))) { if (((d_123 < 13d) && (J.N(J.Get(self, N.off, ref S[421])) <= 0d))) { _ = J.Set(self, N.go, ref S[422], 1.4d);
}
_ = J.Set(self, N.go, ref S[424], Lib.Max(0d, (J.N(J.Get(self, N.go, ref S[423])) - J.N(dt_113))));
double want_124 = 0d;
double y_125 = (J.Gn(self, N.yaw, ref S[425]) + (Lib.Sin((J.N(J.Get(self, N.t, ref S[426])) * 0.5d)) * 0.01d));
if ((J.N(J.Get(self, N.go, ref S[428])) > 0d)) { _ = (want_124 = 10.4d);
_ = (y_125 = (Lib.Atan2(dx_121, dz_122) + (Lib.Sin((J.N(J.Get(self, N.t, ref S[429])) * 1.9d)) * 0.9d)));
double h_127 = Lib.Hypot((J.Xn(p_117, ref S[430]) - J.Xn(J.Get(self, N.home, ref S[431]), ref S[432])), (J.Zn(p_117, ref S[433]) - J.Zn(J.Get(self, N.home, ref S[434]), ref S[435])));
if ((h_127 > 34d)) { _ = (y_125 = (Lib.Atan2((J.Xn(J.Get(self, N.home, ref S[436]), ref S[437]) - J.Xn(p_117, ref S[438])), (J.Zn(J.Get(self, N.home, ref S[439]), ref S[440]) - J.Zn(p_117, ref S[441]))) + (Lib.Sin(J.N(J.Get(self, N.t, ref S[442]))) * 0.7d)));
}
if ((M_world.groundAt_145((J.Xn(p_117, ref S[446]) + (Lib.Sin(y_125) * 7d)), (J.Zn(p_117, ref S[447]) + (Lib.Cos(y_125) * 7d)), (J.Yn(p_117, ref S[448]) + 4d)) < (-100000000d))) { _ = (y_125 = Lib.Atan2((J.Xn(J.Get(self, N.home, ref S[449]), ref S[450]) - J.Xn(p_117, ref S[451])), (J.Zn(J.Get(self, N.home, ref S[452]), ref S[453]) - J.Zn(p_117, ref S[454]))));
}
if ((Lib.Random() < (J.N(dt_113) * 0.8d))) { _ = J.M(self, N.squeal, ref S[455]);
}
}
Val hit_126 = J.M(self, N.drive, ref S[456], dt_113, y_125, want_124);
if (J.T(hit_126)) { _ = J.Set(self, N.yaw, ref S[458], (J.Gn(self, N.yaw, ref S[457]) + (J.N(dt_113) * 12d)));
}
if (((((((d_123 < 2d) && (Math.Abs(((J.Yn(J.Get(pl_116, N.pos, ref S[462]), ref S[463]) - J.Yn(p_117, ref S[464])) - 0.8d)) < 2d)) && (J.N(J.Get(self, N.off, ref S[466])) <= 0d)) && !J.T(J.Get(pl_116, N.frozen, ref S[467]))) && !J.T(J.Get(G_115, N.hang, ref S[468]))) && (((J.T(J.Get(pl_116, N.sprint, ref S[469])) || !J.T(J.Get(pl_116, N.grounded, ref S[470]))) || (J.Gn(pl_116, N.dodgeT, ref S[472]) > 0d)) || (J.N(J.Get(self, N.sp, ref S[474])) < 2d)))) { _ = J.M(self, N.mount, ref S[475], false);
}
} else if (J.Eq(J.Get(self, N.state, ref S[476]), (Val)("tame"))) { bool far_128 = (((d_123 > 46d) && J.Eq(J.Get(G_115, N.level, ref S[477]), J.Get(self, N.lv, ref S[478]))) && !J.T(J.Get(self, N.air, ref S[479])));
if (far_128) { _ = J.Set(self, N.come, ref S[480], true);
}
if ((d_123 < 9d)) { _ = J.Set(self, N.come, ref S[481], false);
}
if (J.T(J.Get(self, N.come, ref S[482]))) { if (J.T(J.M(self, N.drive, ref S[483], dt_113, Lib.Atan2((-dx_121), (-dz_122)), 13d))) { _ = J.M(self, N.hop, ref S[484], 11d);
_ = J.Set(self, N.yaw, ref S[486], (J.Gn(self, N.yaw, ref S[485]) + (J.N(dt_113) * 6d)));
}
} else { _ = J.M(self, N.drive, ref S[487], dt_113, J.Get(self, N.yaw, ref S[488]), 0d);
}
}

}
run_119 = Lib.Min(1d, (Math.Abs(J.N(J.Get(self, N.sp, ref S[489]))) / 9d));
f_120 = (J.N(J.Get(self, N.t, ref S[490])) * (5d + (Math.Abs(J.N(J.Get(self, N.sp, ref S[491]))) * 0.75d)));
_ = J.M(J.Get(J.Get(S_118, N.g, ref S[492]), N.position, ref S[493]), N.copy, ref S[494], p_117);
_ = J.Set(J.Get(J.Get(S_118, N.g, ref S[498]), N.rotation, ref S[499]), N.y, ref S[500], J.Get(self, N.yaw, ref S[497]));
_ = J.Set(J.Get(J.Get(S_118, N.body, ref S[504]), N.rotation, ref S[505]), N.z, ref S[506], (J.N(J.Get(self, N.lean, ref S[503])) * 0.8d));
_ = J.Set(J.Get(J.Get(S_118, N.body, ref S[511]), N.rotation, ref S[512]), N.x, ref S[513], (J.T(J.Get(self, N.air, ref S[509])) ? (-Lib.Max((-0.4d), Lib.Min(0.4d, (J.N(J.Get(self, N.vy, ref S[510])) * 0.03d)))) : ((Lib.Sin(f_120) * 0.07d) * run_119)));
_ = J.Set(J.Get(J.Get(S_118, N.body, ref S[518]), N.position, ref S[519]), N.y, ref S[520], ((1.02d + (J.T(J.Get(self, N.air, ref S[516])) ? 0d : ((Math.Abs(Lib.Sin((f_120 * 0.5d))) * 0.14d) * run_119))) + (Lib.Sin((J.N(J.Get(self, N.t, ref S[517])) * 2d)) * 0.012d)));
_ = J.M(J.Get(S_118, N.legs, ref S[521]), N.forEach, ref S[522], J.F2((_11, l_129, i_130) => { _ = J.Set(J.Get(l_129, N.rotation, ref S[525]), N.x, ref S[526], (J.T(J.Get(self, N.air, ref S[524])) ? ((J.N(i_130) < 2d) ? (-0.8d) : 0.8d) : ((Lib.Sin((f_120 + (J.T((J.N(i_130) % 3d)) ? Math.PI : 0d))) * 0.85d) * run_119)));
return default(Val);
}));
_ = J.Set(J.Get(J.Get(S_118, N.tail, ref S[530]), N.rotation, ref S[531]), N.z, ref S[532], (Lib.Sin((J.N(J.Get(self, N.t, ref S[529])) * 7d)) * 0.4d));
_ = J.M(J.Get(S_118, N.ears, ref S[533]), N.forEach, ref S[534], J.F2((_12, e_131, i_132) => { _ = J.Set(J.Get(e_131, N.rotation, ref S[538]), N.x, ref S[539], ((((-run_119) * 0.7d) + (Lib.Sin(J.N(J.Add((Val)((J.N(J.Get(self, N.t, ref S[536])) * 3d)), i_132))) * 0.08d)) - (J.T(J.Get(self, N.air, ref S[537])) ? 0.5d : 0d)));
return default(Val);
}));
_ = J.Set(J.Get(J.Get(S_118, N.head, ref S[543]), N.rotation, ref S[544]), N.x, ref S[545], ((Lib.Sin((J.N(J.Get(self, N.t, ref S[542])) * 1.3d)) * 0.06d) + (J.T(run_119) ? (Lib.Sin((f_120 + 1d)) * 0.05d) : 0d)));
_ = J.Set(J.Get(J.Get(S_118, N.head, ref S[550]), N.rotation, ref S[551]), N.y, ref S[552], (J.T(J.Get(self, N.on, ref S[548])) ? 0d : ((Lib.Sin((J.N(J.Get(self, N.t, ref S[549])) * 0.6d)) * 0.3d) * (1d - run_119))));
return default(Val);
}
public static double wrap_18(double a_21) => Lib.Atan2(Lib.Sin(a_21), Lib.Cos(a_21));
public static Val pigShape_19(Val p14_0, Val p14_1, Val p14_2) { Val col_22 = J.Def(p14_0) ? p14_0 : (Val)(15771808d);
Val spot_23 = J.Def(p14_1) ? p14_1 : (Val)(9067082d);
Val seed_24 = J.Def(p14_2) ? p14_2 : (Val)(1d);
Val m_26 = default(Val);
Val A_27 = default(Val);
Val B_28 = default(Val);
Val P_29 = default(Val);
Val o_30 = default(Val);
Val coat_31 = default(Val);
Val body_32 = default(Val);
Val s_33 = default(Val);
Val h_37 = default(Val);
Val head_38 = default(Val);
Val g_25 = (Val)new Three.Group();
m_26 = M_beasts.skin_7(J.O(L3, 2.4d, 1706504d));
A_27 = (Val)new Three.Color(col_22);
B_28 = (Val)new Three.Color(spot_23);
P_29 = J.M((Val)new Three.Color(col_22), N.lerp, ref S[553], (Val)new Three.Color(16769236d), 0.45d);
o_30 = (Val)new Three.Color();
coat_31 = J.F1((_15, q_41) => { double n_42 = ((Lib.Sin(J.N(J.Add((Val)((J.Xn(q_41, ref S[554]) * 3.1d)), seed_24))) + Lib.Sin(((J.Zn(q_41, ref S[555]) * 2.7d) + (J.N(seed_24) * 2.1d)))) + Lib.Sin(J.N(J.Add((Val)((J.Yn(q_41, ref S[556]) * 3.7d)), seed_24))));
return J.M(J.M(o_30, N.copy, ref S[557], (((n_42 > 1.15d) && (J.Yn(q_41, ref S[559]) > (-0.1d))) ? B_28 : A_27)), N.lerp, ref S[560], P_29, Lib.Max(0d, ((-J.Yn(q_41, ref S[561])) * 0.9d)));
});
body_32 = (Val)new Three.Group();
_ = J.Set(J.Get(body_32, N.position, ref S[563]), N.y, ref S[564], 1.02d);
_ = J.M(g_25, N.add, ref S[565], body_32);
s_33 = J.New((Val)M_beasts.Sculpt_13);
_ = J.M(s_33, N.add, ref S[566], M_beasts.egg_8(0.78d, 0.72d, 1.12d, J.F2((_16, q_43, u_44) => { _ = J.Set(q_43, N.y, ref S[570], (J.Yn(q_43, ref S[567]) * ((J.Yn(u_44, ref S[569]) < 0d) ? 1.06d : 0.96d)));
_ = J.Set(q_43, N.x, ref S[573], (J.Xn(q_43, ref S[571]) * (1d + (0.12d * Lib.Max(0d, (-J.Zn(u_44, ref S[572])))))));
return default(Val);
}), 34d, default(Val)), coat_31);
_ = J.M(s_33, N.pair, ref S[574], J.F1((_17, e_45) => { _ = J.M(s_33, N.add, ref S[575], M_beasts.egg_8(0.36d, 0.42d, 0.42d, Val.Null, 18d, default(Val)), coat_31, J.A((J.N(e_45) * 0.42d), (-0.2d), (-0.62d)));
_ = J.M(s_33, N.add, ref S[576], M_beasts.egg_8(0.3d, 0.36d, 0.34d, Val.Null, 18d, default(Val)), coat_31, J.A((J.N(e_45) * 0.42d), (-0.24d), 0.6d));
return default(Val);
}));
_ = J.MN(s_33, N.shag, ref S[577], J.L(J.A(0d, 0.1d, 0d), J.A(0.7d, 0.66d, 1.05d), 90d, 0.2d, 0.03d, col_22, 0.25d, J.F1((_18, u_46) => (Val)(((J.Yn(u_46, ref S[579]) > 0.75d) && (Math.Abs(J.Xn(u_46, ref S[581])) < 0.35d)))), seed_24));
_ = J.M(s_33, N.add, ref S[582], M_beasts.egg_8(0.46d, 0.09d, 0.42d, Val.Null, 22d, default(Val)), 13125690d, J.A(0d, 0.68d, 0.02d));
_ = J.M(s_33, N.add, ref S[583], M_beasts.tube_10(J.A(J.A((-0.8d), 0.1d, 0.05d), J.A((-0.55d), 0.62d, 0.05d), J.A(0d, 0.73d, 0.05d), J.A(0.55d, 0.62d, 0.05d), J.A(0.8d, 0.1d, 0.05d), J.A(0.5d, (-0.62d), 0.05d), J.A(0d, (-0.78d), 0.05d), J.A((-0.5d), (-0.62d), 0.05d), J.A((-0.8d), 0.1d, 0.05d)), J.A(0.05d, 0.05d, 0.05d), 6d, 40d, default(Val)), 8012838d);
_ = J.M(s_33, N.mesh, ref S[584], m_26, body_32);
Val tail_34 = J.New((Val)M_beasts.Sculpt_13);
Val pts_35 = J.A();
{ double i_47 = 0d;
for (; (i_47 < 18d); i_47++) { { double a_48 = (i_47 * 0.75d);
_ = J.M(pts_35, N.push, ref S[585], J.A((Lib.Cos(a_48) * 0.1d), (Lib.Sin(a_48) * 0.1d), ((-i_47) * 0.018d)));
} } }
_ = J.M(tail_34, N.add, ref S[586], M_beasts.tube_10(pts_35, J.A(0.05d, 0.045d, 0.02d), 7d, 60d, default(Val)), col_22);
Val tm_36 = J.M(tail_34, N.mesh, ref S[587], m_26, body_32, J.A(0d, 0.25d, (-1.1d)));
h_37 = J.New((Val)M_beasts.Sculpt_13);
_ = J.M(h_37, N.add, ref S[588], M_beasts.egg_8(0.5d, 0.48d, 0.52d, J.F2((_19, q_49, u_50) => { if ((J.Zn(u_50, ref S[590]) > 0d)) { _ = J.Set(q_49, N.x, ref S[593], (J.Xn(q_49, ref S[591]) * (1d - (0.2d * J.Zn(u_50, ref S[592])))));
_ = J.Set(q_49, N.y, ref S[596], (J.Yn(q_49, ref S[594]) * (1d - (0.18d * J.Zn(u_50, ref S[595])))));
}
return default(Val);
}), 28d, default(Val)), coat_31);
_ = J.M(h_37, N.add, ref S[597], M_beasts.egg_8(0.27d, 0.23d, 0.2d, Val.Null, 20d, 3d), P_29, J.A(0d, (-0.1d), 0.5d));
_ = J.M(h_37, N.add, ref S[598], M_beasts.egg_8(0.25d, 0.21d, 0.05d, Val.Null, 20d, default(Val)), J.M((Val)new Three.Color(col_22), N.multiplyScalar, ref S[599], 0.86d), J.A(0d, (-0.09d), 0.69d));
_ = J.M(h_37, N.pair, ref S[600], J.F1((_20, e_51) => { _ = J.M(h_37, N.add, ref S[601], M_beasts.egg_8(0.05d, 0.075d, 0.03d, Val.Null, 10d, default(Val)), 5909034d, J.A((J.N(e_51) * 0.09d), (-0.08d), 0.735d));
_ = M_beasts.eye_17(h_37, (J.N(e_51) * 0.25d), 0.14d, 0.4d, 0.07d, (J.N(e_51) * 0.4d));
_ = J.M(h_37, N.add, ref S[602], M_beasts.egg_8(0.08d, 0.05d, 0.03d, Val.Null, 10d, default(Val)), 15759994d, J.A((J.N(e_51) * 0.33d), (-0.05d), 0.36d), J.A(0d, (J.N(e_51) * 0.7d), 0d));
return default(Val);
}));
_ = J.M(h_37, N.add, ref S[603], M_beasts.tube_10(J.A(J.A((-0.17d), (-0.26d), 0.47d), J.A(0d, (-0.31d), 0.53d), J.A(0.17d, (-0.26d), 0.47d)), J.A(0.014d, 0.016d, 0.014d), 6d, 0d, default(Val)), 6958890d);
head_38 = J.M(h_37, N.mesh, ref S[604], m_26, body_32, J.A(0d, 0.2d, 1.16d));
Val ears_39 = J.M(J.A((-1d), 1d), N.map, ref S[605], J.F1((_21, e_52) => { Val q_53 = J.New((Val)M_beasts.Sculpt_13);
_ = J.M(q_53, N.add, ref S[606], M_beasts.blade_12((Val)(0.44d), 0.38d, 0.5d, 0.2d), J.F1((_22, k_54) => J.M(J.M(o_30, N.copy, ref S[607], A_27), N.lerp, ref S[608], P_29, J.Y(k_54, ref S[609]))), J.A(0d, 0d, 0d), J.A(0.75d, 0d, 0d));
return J.M(q_53, N.mesh, ref S[610], m_26, head_38, J.A((J.N(e_52) * 0.27d), 0.36d, 0.06d));
}));
_ = J.M(ears_39, N.forEach, ref S[611], J.F2((_23, q_55, i_56) => { _ = J.Set(J.Get(q_55, N.rotation, ref S[613]), N.z, ref S[614], ((J.T(i_56) ? (-1d) : 1d) * 0.5d));
return default(Val);
}));
Val legs_40 = J.M(J.A(J.A((-1d), 1d), J.A(1d, 1d), J.A((-1d), (-1d)), J.A(1d, (-1d))), N.map, ref S[615], J.F1((_24, p24_0) => { Val e_57 = J.At(p24_0, 0d);
Val f_58 = J.At(p24_0, 1d);
Val q_59 = J.New((Val)M_beasts.Sculpt_13);
_ = J.M(q_59, N.add, ref S[616], M_beasts.tube_10(J.A(J.A(0d, 0.1d, 0d), J.A(0d, (-0.22d), 0.02d), J.A(0d, (-0.44d), 0d)), J.A(0.21d, 0.16d, 0.13d), 12d, 0d, default(Val)), coat_31);
_ = J.M(q_59, N.add, ref S[617], M_beasts.egg_8(0.15d, 0.1d, 0.17d, Val.Null, 14d, 3d), 5913140d, J.A(0d, (-0.5d), 0.02d));
return J.M(q_59, N.mesh, ref S[618], m_26, body_32, J.A((J.N(e_57) * 0.4d), (-0.42d), (J.N(f_58) * 0.6d)));
}));
return J.O(L4, g_25, body_32, head_38, ears_39, tm_36, legs_40);
}
}
}
