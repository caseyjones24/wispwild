// Written by unity/tools/translate from src/hare.js. Do not edit: change the browser game and run the tool again.
#pragma warning disable
using System;
using Unity.IL2CPP.CompilerServices;

namespace Wisp.Js {
[Il2CppSetOption(Option.NullChecks, false), Il2CppSetOption(Option.ArrayBoundsChecks, false)]
public static class M_hare {
static readonly Site[] S = new Site[594];
static readonly Lit L0 = new Lit(N.x, N.y, N.z);
static readonly Lit L1 = new Lit(N.color, N.life, N.size);
static readonly Lit L2 = new Lit(N.n, N.color, N.speed, N.life, N.size, N.flat);
static readonly Lit L3 = new Lit(N.grain);
static readonly Lit L4 = new Lit(N.g, N.body, N.head, N.ears, N.legs);
public static Val v_17;
public static double CRUISE_19;
public static double MAX_20;
public static readonly Cls Hare_22 = new Cls("Hare");
internal static bool begun;
// As before the first start: nothing of the last one is held on to.
public static void Again() { begun = false; v_17 = default(Val); CRUISE_19 = default(double); MAX_20 = default(double); }
public static void Init() { if (begun) return; begun = true;
M_world.Init();
M_fx.Init();
M_audio.Init();
M_input.Init();
M_beasts.Init();
M_land.Init();
Main();
}
static Val Main() { Val self = default(Val);
v_17 = (Val)new Three.Vector3();
CRUISE_19 = 17d;
MAX_20 = 47d;
Hare_22.Setup(default(Val));
Hare_22.ctor = (Fn)J.F3(Hare_22_ctor).o;
Hare_22.Method(N.slope, J.F0(Hare_22_slope));
Hare_22.Method(N.board, J.F0(Hare_22_board));
Hare_22.Method(N.leave, J.F1(Hare_22_leave));
Hare_22.Method(N.cast, J.F1(Hare_22_cast));
Hare_22.Method(N.move, J.F4(Hare_22_move));
Hare_22.Method(N.swing, J.F3(Hare_22_swing));
Hare_22.Method(N.sit, J.F0(Hare_22_sit));
Hare_22.Method(N.update, J.F1(Hare_22_update));
return default(Val);
}
public static Val Hare_22_ctor(Val self, Val G_56, Val pos_57, Val land_58) { _ = J.Set(self, N.G, ref S[0], G_56);
_ = J.Set(self, N.land, ref S[1], land_58);
_ = J.Set(self, N.lv, ref S[2], "down");
_ = J.Set(self, N.pos, ref S[4], J.M(pos_57, N.clone, ref S[3]));
_ = J.Set(self, N.home, ref S[6], J.M(pos_57, N.clone, ref S[5]));
_ = J.Set(self, N.yaw, ref S[7], 0.6d);
_ = J.Set(self, N.sp, ref S[8], 0d);
_ = J.Set(self, N.vy, ref S[9], 0d);
_ = J.Set(self, N.t, ref S[10], 0d);
_ = J.Set(self, N.off, ref S[11], 0d);
_ = J.Set(self, N.on, ref S[12], false);
_ = J.Set(self, N.air, ref S[13], false);
_ = J.Set(self, N.airT, ref S[14], 0d);
_ = J.Set(self, N.hold, ref S[15], 0d);
_ = J.Set(self, N.chain, ref S[16], 0d);
_ = J.Set(self, N.pitch, ref S[17], 0d);
_ = J.Set(self, N.roll, ref S[18], 0d);
_ = J.Set(self, N.f, ref S[19], 0d);
_ = J.Set(self, N.from, ref S[21], J.M(pos_57, N.clone, ref S[20]));
_ = J.Set(self, N.top, ref S[23], J.Y(pos_57, ref S[22]));
_ = J.Set(self, N.asleep, ref S[27], !J.T((J.NN(out Val t1, J.Get(J.Get(G_56, N.state, ref S[24]), N.down, ref S[25])) ? J.Get(t1, N.hare, ref S[26]) : default(Val))));
_ = J.Set(self, N.shape, ref S[28], hareShape_21());
_ = J.M(J.Get(J.Get(J.Get(self, N.shape, ref S[29]), N.g, ref S[30]), N.scale, ref S[31]), N.setScalar, ref S[32], 1.25d);
_ = J.Set(J.Get(J.Get(J.Get(self, N.shape, ref S[36]), N.g, ref S[37]), N.userData, ref S[38]), N.level, ref S[39], "down");
_ = J.M(J.Get(G_56, N.scene, ref S[40]), N.add, ref S[41], J.Get(J.Get(self, N.shape, ref S[42]), N.g, ref S[43]));
return default(Val);
}
public static Val Hare_22_slope(Val self) { Val p_59 = J.Get(self, N.pos, ref S[44]);
double s_60 = Lib.Sin(J.Gn(self, N.yaw, ref S[45]));
double c_61 = Lib.Cos(J.Gn(self, N.yaw, ref S[46]));
double a_62 = M_world.groundAt_144((J.Xn(p_59, ref S[47]) + (s_60 * 1.2d)), (J.Zn(p_59, ref S[48]) + (c_61 * 1.2d)), (J.Yn(p_59, ref S[49]) + 6d));
double b_63 = M_world.groundAt_144((J.Xn(p_59, ref S[50]) - (s_60 * 1.2d)), (J.Zn(p_59, ref S[51]) - (c_61 * 1.2d)), (J.Yn(p_59, ref S[52]) + 6d));
return (Val)((((a_62 > (-100000000d)) && (b_63 > (-100000000d))) ? Lib.Max((-1.6d), Lib.Min(1.6d, ((a_62 - b_63) / 2.4d))) : 0d));
}
public static Val Hare_22_board(Val self) { Val G_64 = J.Get(self, N.G, ref S[53]);
Val pl_65 = J.Get(G_64, N.player, ref S[54]);
_ = J.Set(self, N.on, ref S[55], true);
_ = J.Set(G_64, N.hang, ref S[56], self);
_ = J.Set(G_64, N.camOut, ref S[57], 6d);
_ = J.Set(self, N.seat, ref S[58], Val.Null);
_ = J.M(J.Get(pl_65, N.vel, ref S[59]), N.set, ref S[60], 0d, 0d, 0d);
_ = J.Set(pl_65, N.pound, ref S[61], 0d);
_ = J.Set(self, N.sp, ref S[63], Lib.Max(J.N(J.Get(self, N.sp, ref S[62])), 3d));
_ = M_audio.sfx_20((Val)("pop"), default(Val));
if (J.T(J.Get(self, N.asleep, ref S[64]))) { _ = J.Set(self, N.asleep, ref S[65], false);
_ = J.Set(J.Get(J.Get(G_64, N.state, ref S[68]), N.down, ref S[69]), N.hare, ref S[70], 1d);
_ = J.M(G_64, N.save, ref S[71]);
_ = J.Set(self, N.sp, ref S[72], 26d);
_ = J.Set(self, N.vy, ref S[73], 13d);
_ = J.Set(self, N.air, ref S[74], true);
_ = J.Set(self, N.airT, ref S[75], 0d);
_ = J.Set(self, N.from, ref S[78], J.M(J.Get(self, N.pos, ref S[76]), N.clone, ref S[77]));
_ = J.Set(self, N.top, ref S[81], J.Y(J.Get(self, N.pos, ref S[79]), ref S[80]));
_ = J.Set(J.Tmp(out Val t4, J.Get(self, N.pos, ref S[82])), N.y, ref S[84], (J.Yn(t4, ref S[83]) + 0.3d));
_ = M_audio.sfx_20((Val)("jump"), default(Val));
_ = M_input.rumble_8(0.8d, 0.5d, 300d);
_ = J.M(G_64, N.shake, ref S[85], 0.3d);
}
if (J.Is1(out Val t5, J.Get(self, N.land, ref S[86])) && J.NN(out Val t6, J.Get(t5, N.onBoard, ref S[87]))) { _ = J.CS(t6, t5); }
if (!J.T(J.Get(J.Get(J.Get(G_64, N.state, ref S[88]), N.seen, ref S[89]), N.hare, ref S[90]))) { _ = J.Set(J.Get(J.Get(G_64, N.state, ref S[93]), N.seen, ref S[94]), N.hare, ref S[95], 1d);
_ = J.M(J.Get(G_64, N.ui, ref S[96]), N.hint, ref S[97], "Hold <span class=\"btn a\">A</span> going down, let go going up. <span class=\"btn\">B</span> gets off.", 12d);
}
return default(Val);
}
public static Val Hare_22_leave(Val self, Val p4_0) { Val hop_66 = J.Def(p4_0) ? p4_0 : (Val)(true);
Val G_67 = J.Get(self, N.G, ref S[98]);
Val pl_68 = J.Get(G_67, N.player, ref S[99]);
_ = J.Set(self, N.on, ref S[100], false);
_ = J.Set(self, N.off, ref S[101], 0.8d);
if (J.Eq(J.Get(G_67, N.hang, ref S[102]), self)) { _ = J.Set(G_67, N.hang, ref S[103], Val.Null);
}
_ = J.Set(G_67, N.camOut, ref S[104], 0d);
if (J.T(hop_66)) { _ = J.M((Val)M_land.Land_6, N.fling, ref S[105], pl_68, ((Lib.Sin(J.Gn(self, N.yaw, ref S[106])) * J.N(J.Get(self, N.sp, ref S[107]))) * 0.5d), 12d, ((Lib.Cos(J.Gn(self, N.yaw, ref S[108])) * J.N(J.Get(self, N.sp, ref S[109]))) * 0.5d));
_ = M_audio.sfx_20((Val)("jump"), default(Val));
}
return default(Val);
}
public static Val Hare_22_cast(Val self, Val kind_69) { if ((!J.T(J.Get(self, N.on, ref S[110])) || !J.Eq(kind_69, (Val)("gale")))) { return (Val)(false);
}
_ = J.Set(self, N.sp, ref S[112], Lib.Min(MAX_20, J.N(J.Add(J.Get(self, N.sp, ref S[111]), (Val)(12d)))));
if ((J.T(J.Get(self, N.air, ref S[113])) && !J.T(J.Get(self, N.puffed, ref S[114])))) { _ = J.Set(self, N.puffed, ref S[115], true);
_ = J.Set(self, N.vy, ref S[117], Lib.Max(J.N(J.Add(J.Get(self, N.vy, ref S[116]), (Val)(4d))), 6d));
}
_ = M_audio.sfx_20((Val)("gust"), default(Val));
_ = M_input.rumble_8(0.4d, 0.2d, 130d);
{ double i_70 = 0d;
for (; (i_70 < 24d); i_70++) { { _ = M_fx.spawn_19(J.M(v_17, N.set, ref S[118], (J.Xn(J.Get(self, N.pos, ref S[119]), ref S[120]) + ((Lib.Random() - 0.5d) * 3d)), (J.Yn(J.Get(self, N.pos, ref S[121]), ref S[122]) + (Lib.Random() * 3d)), (J.Zn(J.Get(self, N.pos, ref S[123]), ref S[124]) + ((Lib.Random() - 0.5d) * 3d))), J.O(L0, ((-Lib.Sin(J.Gn(self, N.yaw, ref S[125]))) * 22d), 1d, ((-Lib.Cos(J.Gn(self, N.yaw, ref S[126]))) * 22d)), J.O(L1, 14743295d, 0.45d, 0.4d));
} } }
return (Val)(true);
}
public static Val Hare_22_move(Val self, Val dt_71, Val ax_72, Val az_73, Val heavy_74) { Val p_75 = J.Get(self, N.pos, ref S[127]);
Val G_76 = J.Get(self, N.G, ref S[128]);
double mag_77 = Lib.Min(1d, Lib.Hypot(J.N(ax_72), J.N(az_73)));
double turn_78 = 0d;
if ((mag_77 > 0.15d)) { double d_82 = wrap_18((Lib.Atan2(J.N(ax_72), J.N(az_73)) - J.Gn(self, N.yaw, ref S[129])));
double r_83 = ((J.T(J.Get(self, N.air, ref S[130])) ? 1.5d : (3.4d - (1.5d * Lib.Min(1d, (J.N(J.Get(self, N.sp, ref S[131])) / MAX_20))))) * J.N(dt_71));
_ = (turn_78 = Lib.Max((-r_83), Lib.Min(r_83, d_82)));
_ = J.Set(self, N.yaw, ref S[133], wrap_18((J.Gn(self, N.yaw, ref S[132]) + turn_78)));
if (((Math.Abs(d_82) > 2.2d) && !J.T(J.Get(self, N.air, ref S[134])))) { _ = J.Set(self, N.sp, ref S[136], (J.N(J.Get(self, N.sp, ref S[135])) * (1d - (J.N(dt_71) * 2.5d))));
}
}
if (!J.T(J.Get(self, N.air, ref S[137]))) { double s_84 = J.N(J.M(self, N.slope, ref S[138]));
Val was_85 = J.Get(self, N.hold, ref S[139]);
_ = J.Set(self, N.hold, ref S[141], (J.T(heavy_74) ? Lib.Min(1d, J.N(J.Add(J.Get(self, N.hold, ref S[140]), (Val)((J.N(dt_71) * 2.2d))))) : 0d));
double pull_86 = ((-s_84) * (J.T(heavy_74) ? 46d : 27d));
_ = J.Set(self, N.sp, ref S[143], J.Add(J.Get(self, N.sp, ref S[142]), (Val)((pull_86 * J.N(dt_71)))));
double want_87 = (CRUISE_19 * mag_77);
if ((J.N(J.Get(self, N.sp, ref S[145])) < want_87)) { _ = J.Set(self, N.sp, ref S[148], J.Add(J.Get(self, N.sp, ref S[146]), (Val)(((want_87 - J.N(J.Get(self, N.sp, ref S[147]))) * Lib.Min(1d, (J.N(dt_71) * 1.8d))))));
} else { _ = J.Set(self, N.sp, ref S[151], (J.N(J.Get(self, N.sp, ref S[149])) - (((J.N(J.Get(self, N.sp, ref S[150])) - want_87) * J.N(dt_71)) * ((mag_77 > 0.15d) ? 0.16d : 1.3d))));
}
_ = J.Set(self, N.sp, ref S[153], Lib.Max(0d, Lib.Min(MAX_20, J.N(J.Get(self, N.sp, ref S[152])))));
double len_88 = Math.Sqrt((1d + (s_84 * s_84)));
double ds_89 = ((J.N(J.Get(self, N.sp, ref S[154])) * J.N(dt_71)) / len_88);
_ = J.Set(p_75, N.x, ref S[157], (J.Xn(p_75, ref S[155]) + (Lib.Sin(J.Gn(self, N.yaw, ref S[156])) * ds_89)));
_ = J.Set(p_75, N.z, ref S[160], (J.Zn(p_75, ref S[158]) + (Lib.Cos(J.Gn(self, N.yaw, ref S[159])) * ds_89)));
double gy_90 = M_world.groundAt_144(J.Xn(p_75, ref S[161]), J.Zn(p_75, ref S[162]), (J.Yn(p_75, ref S[163]) + 6d));
double vs_91 = ((s_84 * J.N(J.Get(self, N.sp, ref S[164]))) / len_88);
if ((gy_90 < (-100000000d))) { _ = J.Set(self, N.air, ref S[165], true);
_ = J.Set(self, N.vy, ref S[166], 0d);
} else if ((J.T(was_85) && !J.T(heavy_74))) { _ = J.Set(self, N.air, ref S[167], true);
_ = J.Set(self, N.vy, ref S[168], ((Lib.Max(vs_91, 0d) + 8d) + (J.N(was_85) * 8d)));
_ = J.Set(p_75, N.y, ref S[169], (gy_90 + 0.1d));
_ = M_audio.sfx_20((Val)("jump"), default(Val));
_ = M_input.rumble_8(0.3d, 0.3d, 80d);
} else { double next_92 = J.N(J.M(self, N.slope, ref S[170]));
if ((((!J.T(heavy_74) && (J.N(J.Get(self, N.sp, ref S[172])) > 15d)) && ((((next_92 - s_84) * J.N(J.Get(self, N.sp, ref S[174]))) / Lib.Max(J.N(dt_71), 0.001d)) < (-30d))) && (vs_91 > 2d))) { _ = J.Set(self, N.air, ref S[175], true);
_ = J.Set(self, N.vy, ref S[176], vs_91);
_ = J.Set(p_75, N.y, ref S[178], Lib.Max(gy_90, J.Yn(p_75, ref S[177])));
} else { _ = J.Set(p_75, N.y, ref S[179], gy_90);
}
}

if (J.T(J.Get(self, N.air, ref S[180]))) { _ = J.Set(self, N.airT, ref S[181], 0d);
_ = J.Set(self, N.from, ref S[183], J.M(p_75, N.clone, ref S[182]));
_ = J.Set(self, N.top, ref S[185], J.Y(p_75, ref S[184]));
}
} else { _ = J.Set(self, N.airT, ref S[187], J.Add(J.Get(self, N.airT, ref S[186]), dt_71));
_ = J.Set(self, N.vy, ref S[191], (J.N(J.Get(self, N.vy, ref S[188])) - ((J.T(heavy_74) ? 78d : ((J.N(J.Get(self, N.vy, ref S[190])) > 0d) ? 19d : 14d)) * J.N(dt_71))));
if (!J.T(heavy_74)) { _ = J.Set(self, N.vy, ref S[193], Lib.Max(J.N(J.Get(self, N.vy, ref S[192])), (-24d)));
}
_ = J.Set(p_75, N.x, ref S[197], (J.Xn(p_75, ref S[194]) + ((Lib.Sin(J.Gn(self, N.yaw, ref S[195])) * J.N(J.Get(self, N.sp, ref S[196]))) * J.N(dt_71))));
_ = J.Set(p_75, N.z, ref S[201], (J.Zn(p_75, ref S[198]) + ((Lib.Cos(J.Gn(self, N.yaw, ref S[199])) * J.N(J.Get(self, N.sp, ref S[200]))) * J.N(dt_71))));
_ = J.Set(p_75, N.y, ref S[204], (J.Yn(p_75, ref S[202]) + (J.N(J.Get(self, N.vy, ref S[203])) * J.N(dt_71))));
_ = J.Set(self, N.top, ref S[207], Lib.Max(J.N(J.Get(self, N.top, ref S[205])), J.Yn(p_75, ref S[206])));
_ = J.Set(self, N.dive, ref S[210], (J.T(out Val t8, heavy_74) ? (Val)((J.N(J.Get(self, N.vy, ref S[209])) < (-14d))) : t8));
double gy_93 = M_world.groundAt_144(J.Xn(p_75, ref S[211]), J.Zn(p_75, ref S[212]), (J.Yn(p_75, ref S[213]) + 3.5d));
if ((J.Yn(p_75, ref S[215]) <= gy_93)) { _ = J.Set(p_75, N.y, ref S[216], gy_93);
double s_94 = J.N(J.M(self, N.slope, ref S[217]));
double len_95 = Math.Sqrt((1d + (s_94 * s_94)));
Val hard_96 = J.Get(self, N.vy, ref S[218]);
double sp_97 = (J.N(J.Add(J.Get(self, N.sp, ref S[219]), (Val)((J.N(J.Get(self, N.vy, ref S[220])) * s_94)))) / len_95);
_ = J.Set(self, N.air, ref S[221], false);
_ = J.Set(self, N.puffed, ref S[222], false);
_ = J.Set(self, N.hold, ref S[223], 0d);
bool good_98 = ((s_94 < (-0.12d)) && (J.N(J.Get(self, N.airT, ref S[225])) > 0.35d));
if ((J.N(J.Get(self, N.airT, ref S[227])) > 0.3d)) { _ = M_audio.sfx_20((Val)("land"), default(Val));
_ = M_fx.burst_22(p_75, J.O(L2, (good_98 ? 34d : 14d), (good_98 ? 16773280d : 14213280d), (good_98 ? 9d : 5d), 0.5d, 0.5d, true));
}
_ = J.Set(self, N.sp, ref S[229], Lib.Max((J.N(J.Get(self, N.sp, ref S[228])) * 0.45d), Lib.Min(MAX_20, sp_97)));
if (good_98) { _ = J.Set(self, N.sp, ref S[231], Lib.Min(MAX_20, J.N(J.Add(J.Get(self, N.sp, ref S[230]), (Val)(5d)))));
_ = (J.N(J.Set(self, N.chain, ref S[233], J.N(J.Get(self, N.chain, ref S[232])) + 1d)) - 1d);
if (J.T(J.Get(self, N.on, ref S[234]))) { _ = M_audio.bell_26((Val)(((-5d) + Lib.Min(14d, (J.N(J.Get(self, N.chain, ref S[235])) * 2d)))), 0.6d);
_ = M_input.rumble_8(0.4d, 0.3d, 90d);
}
} else if ((J.N(J.Get(self, N.airT, ref S[237])) > 0.35d)) { _ = J.Set(self, N.chain, ref S[238], 0d);
}

double far_99 = (J.T(J.Get(self, N.from, ref S[239])) ? Lib.Hypot((J.Xn(p_75, ref S[240]) - J.Xn(J.Get(self, N.from, ref S[241]), ref S[242])), (J.Zn(p_75, ref S[243]) - J.Zn(J.Get(self, N.from, ref S[244]), ref S[245]))) : 0d);
if (J.T(J.Get(self, N.on, ref S[246]))) { if (J.Is1(out Val t9, J.Get(self, N.land, ref S[247])) && J.NN(out Val t10, J.Get(t9, N.landed, ref S[248]))) { _ = J.CS(t10, t9, far_99, (J.N(J.Get(self, N.top, ref S[249])) - J.Yn(p_75, ref S[250]))); }
if ((J.N(hard_96) <= (-22d))) { _ = J.M(G_76, N.shake, ref S[251], 0.4d);
_ = M_input.rumble_8(0.9d, 0.5d, 200d);
_ = M_audio.sfx_20((Val)("thud"), default(Val));
if (J.Is1(out Val t11, J.Get(self, N.land, ref S[252])) && J.NN(out Val t12, J.Get(t11, N.slam, ref S[253]))) { _ = J.CS(t12, t11, p_75); }
}
}
_ = J.Set(self, N.vy, ref S[254], 0d);
}
}
double cx_79 = (J.Xn(p_75, ref S[255]) - J.Xn(M_world.DOWN_122, ref S[256]));
double cz_80 = (J.Zn(p_75, ref S[257]) - J.Zn(M_world.DOWN_122, ref S[258]));
double r_81 = Lib.Hypot(cx_79, cz_80);
if ((r_81 > 149d)) { _ = J.Set(p_75, N.x, ref S[260], (J.Xn(M_world.DOWN_122, ref S[259]) + ((cx_79 / r_81) * 149d)));
_ = J.Set(p_75, N.z, ref S[262], (J.Zn(M_world.DOWN_122, ref S[261]) + ((cz_80 / r_81) * 149d)));
double out_100 = Lib.Atan2(cx_79, cz_80);
double d_101 = wrap_18((J.Gn(self, N.yaw, ref S[263]) - out_100));
if ((Math.Abs(d_101) < 1.5d)) { _ = J.Set(self, N.yaw, ref S[265], wrap_18((J.Gn(self, N.yaw, ref S[264]) + ((((d_101 >= 0d) ? 1d : (-1d)) * J.N(dt_71)) * 5d))));
}
}
if ((J.Yn(p_75, ref S[268]) < (J.Yn(M_world.DOWN_122, ref S[269]) - 30d))) { _ = J.M(p_75, N.copy, ref S[270], J.Get(self, N.home, ref S[271]));
_ = J.Set(self, N.air, ref S[272], false);
_ = J.Set(self, N.sp, ref S[273], 0d);
}
{ Arr t13 = J.It(M_world.colliders_154); for (int it13 = 0; it13 < t13.n; it13++) { Val c_102 = t13.a[it13];
{ if (((J.T(J.Get(c_102, N.camOnly, ref S[274])) || (J.Yn(p_75, ref S[277]) > (J.N(J.Get(c_102, N.top, ref S[278])) - 0.3d))) || ((J.Yn(p_75, ref S[281]) + 1.5d) < J.N((J.NN(out Val t15, J.Get(c_102, N.bottom, ref S[282])) ? t15 : (Val)((-1000000000d))))))) { continue;
}
double dx_103 = (J.Xn(p_75, ref S[283]) - J.Xn(c_102, ref S[284]));
double dz_104 = (J.Zn(p_75, ref S[285]) - J.Zn(c_102, ref S[286]));
double q_105 = (J.Gn(c_102, N.r, ref S[287]) + 0.9d);
double d2_106 = ((dx_103 * dx_103) + (dz_104 * dz_104));
if (((d2_106 < (q_105 * q_105)) && (d2_106 > 0.000001d))) { double d_107 = Math.Sqrt(d2_106);
_ = J.Set(p_75, N.x, ref S[289], (J.Xn(c_102, ref S[288]) + ((dx_103 / d_107) * q_105)));
_ = J.Set(p_75, N.z, ref S[291], (J.Zn(c_102, ref S[290]) + ((dz_104 / d_107) * q_105)));
if ((!J.T(J.Get(self, N.air, ref S[292])) && (J.N(J.Get(self, N.sp, ref S[294])) > 6d))) { _ = J.Set(self, N.air, ref S[295], true);
_ = J.Set(self, N.vy, ref S[296], 12d);
_ = J.Set(self, N.airT, ref S[297], 0d);
_ = J.Set(self, N.from, ref S[299], J.M(p_75, N.clone, ref S[298]));
_ = J.Set(self, N.top, ref S[301], J.Y(p_75, ref S[300]));
}
_ = J.Set(self, N.sp, ref S[303], (J.N(J.Get(self, N.sp, ref S[302])) * (1d - Lib.Min(1d, (J.N(dt_71) * 3d)))));
}
} } }
_ = J.Set(self, N.roll, ref S[306], J.Add(J.Get(self, N.roll, ref S[304]), (Val)(((Lib.Max((-0.4d), Lib.Min(0.4d, (((-turn_78) / Lib.Max(J.N(dt_71), 0.001d)) * 0.14d))) - J.N(J.Get(self, N.roll, ref S[305]))) * Lib.Min(1d, (J.N(dt_71) * 7d))))));
return default(Val);
}
public static Val Hare_22_swing(Val self, Val dt_108, Val input_109, Val cam_110) { Val G_111 = J.Get(self, N.G, ref S[307]);
Val pl_112 = J.Get(G_111, N.player, ref S[308]);
if ((!J.T(J.Get(self, N.on, ref S[309])) || (J.T(J.Get(self, N.seat, ref S[310])) && (J.N(J.M(J.Get(pl_112, N.pos, ref S[314]), N.distanceTo, ref S[315], J.Get(self, N.seat, ref S[316]))) > 6d)))) { _ = J.M(self, N.leave, ref S[317], false);
_ = J.M(pl_112, N.update, ref S[318], dt_108, input_109, J.Get(cam_110, N.yaw, ref S[319]), G_111);
return default(Val);
}
if (J.T(J.Get(J.Get(input_109, N.pressed, ref S[320]), N.dodge, ref S[321]))) { _ = J.M(self, N.leave, ref S[322]);
_ = J.M(pl_112, N.update, ref S[323], dt_108, (Val)J.O0().Spread(input_109).Put(N.pressed, (Val)J.O0()), J.Get(cam_110, N.yaw, ref S[324]), G_111);
return default(Val);
}
double c_113 = Lib.Cos(J.Gn(cam_110, N.yaw, ref S[325]));
double s_114 = Lib.Sin(J.Gn(cam_110, N.yaw, ref S[326]));
double mx_115 = J.Gn(input_109, N.moveX, ref S[327]);
double my_116 = J.Gn(input_109, N.moveY, ref S[328]);
_ = J.M(self, N.move, ref S[329], dt_108, ((c_113 * mx_115) + (s_114 * my_116)), (((-s_114) * mx_115) + (c_113 * my_116)), !!J.T(J.Get(J.Get(input_109, N.held, ref S[330]), N.jump, ref S[331])));
if (((J.T(J.Get(input_109, N.usingPad, ref S[332])) && (Math.Abs((J.T(out double t17, J.Gn(input_109, N.lookX, ref S[334])) ? t17 : 0d)) < 0.2d)) && (J.N(J.Get(self, N.sp, ref S[336])) > 5d))) { _ = J.Set(cam_110, N.yaw, ref S[340], (J.Gn(cam_110, N.yaw, ref S[337]) + (wrap_18(((J.Gn(self, N.yaw, ref S[338]) - Math.PI) - J.Gn(cam_110, N.yaw, ref S[339]))) * Lib.Min(1d, (J.N(dt_108) * 2d)))));
}
_ = J.Set(G_111, N.camOut, ref S[342], (5d + Lib.Min(5d, (J.N(J.Get(self, N.sp, ref S[341])) * 0.11d))));
_ = J.M(self, N.sit, ref S[343], dt_108);
_ = J.M(J.Get(pl_112, N.vel, ref S[344]), N.set, ref S[345], (Lib.Sin(J.Gn(self, N.yaw, ref S[346])) * J.N(J.Get(self, N.sp, ref S[347]))), J.Get(self, N.vy, ref S[348]), (Lib.Cos(J.Gn(self, N.yaw, ref S[349])) * J.N(J.Get(self, N.sp, ref S[350]))));
_ = J.Set(pl_112, N.lift, ref S[351], 0d);
_ = J.Set(pl_112, N.airT, ref S[352], 0d);
_ = J.Set(self, N.seat, ref S[355], J.M(J.Get(pl_112, N.pos, ref S[353]), N.clone, ref S[354]));
if (!J.Eq(J.Get(pl_112, N.yaw, ref S[356]), default(Val))) { _ = J.Set(pl_112, N.yaw, ref S[358], J.Get(self, N.yaw, ref S[357]));
}
_ = J.M(pl_112, N.ridePose, ref S[359], dt_108, G_111, (J.N(J.Get(self, N.roll, ref S[360])) * 0.6d), ((-J.N(J.Get(self, N.pitch, ref S[361]))) * 0.5d));
_ = J.Set(pl_112, N.grounded, ref S[362], false);
_ = J.Set(pl_112, N.standingOn, ref S[363], Val.Null);
return default(Val);
}
public static Val Hare_22_sit(Val self) { _ = J.M(J.Get(J.Get(J.Get(self, N.G, ref S[364]), N.player, ref S[365]), N.pos, ref S[366]), N.set, ref S[367], J.X(J.Get(self, N.pos, ref S[368]), ref S[369]), J.Add((Val)((J.Yn(J.Get(self, N.pos, ref S[370]), ref S[371]) + 2.5d)), (J.T(out Val t18, J.Get(self, N.bob, ref S[372])) ? t18 : (Val)(0d))), J.Z(J.Get(self, N.pos, ref S[373]), ref S[374]));
return default(Val);
}
public static Val Hare_22_update(Val self, Val dt_117) { bool gal_123 = default(bool);
double run_124 = default(double);
double back_128 = default(double);
Val G_118 = J.Get(self, N.G, ref S[375]);
Val pl_119 = J.Get(G_118, N.player, ref S[376]);
Val p_120 = J.Get(self, N.pos, ref S[377]);
Val S_121 = J.Get(self, N.shape, ref S[378]);
_ = J.Set(self, N.t, ref S[380], J.Add(J.Get(self, N.t, ref S[379]), dt_117));
_ = J.Set(self, N.off, ref S[382], Lib.Max(0d, (J.N(J.Get(self, N.off, ref S[381])) - J.N(dt_117))));
if ((J.T(J.Get(self, N.on, ref S[383])) && !J.Eq(J.Get(G_118, N.hang, ref S[384]), self))) { _ = J.M(self, N.leave, ref S[385], false);
}
double d_122 = Lib.Hypot((J.Xn(p_120, ref S[386]) - J.Xn(J.Get(pl_119, N.pos, ref S[387]), ref S[388])), (J.Zn(p_120, ref S[389]) - J.Zn(J.Get(pl_119, N.pos, ref S[390]), ref S[391])));
if (!J.T(J.Get(self, N.on, ref S[392]))) { if ((((((((J.N(J.Get(self, N.off, ref S[394])) <= 0d) && !J.T(J.Get(G_118, N.hang, ref S[395]))) && !J.T(J.Get(pl_119, N.frozen, ref S[396]))) && !J.T(J.Get(pl_119, N.grounded, ref S[397]))) && (J.Yn(J.Get(pl_119, N.vel, ref S[400]), ref S[401]) < 0d)) && (d_122 < 1.7d)) && (Math.Abs(((J.Yn(J.Get(pl_119, N.pos, ref S[405]), ref S[406]) - J.Yn(p_120, ref S[407])) - 1.9d)) < 1.1d))) { _ = J.M(self, N.board, ref S[408]);
return default(Val);
}
if (!J.T(J.Get(self, N.asleep, ref S[409]))) { double ax_129 = 0d;
double az_130 = 0d;
if ((d_122 > 16d)) { _ = (ax_129 = ((J.Xn(J.Get(pl_119, N.pos, ref S[410]), ref S[411]) - J.Xn(p_120, ref S[412])) / d_122));
_ = (az_130 = ((J.Zn(J.Get(pl_119, N.pos, ref S[413]), ref S[414]) - J.Zn(p_120, ref S[415])) / d_122));
if (((d_122 > 120d) && J.T(J.Get(pl_119, N.grounded, ref S[416])))) { _ = J.M(p_120, N.set, ref S[417], (J.Xn(J.Get(pl_119, N.pos, ref S[418]), ref S[419]) - (ax_129 * 45d)), 0d, (J.Zn(J.Get(pl_119, N.pos, ref S[420]), ref S[421]) - (az_130 * 45d)));
_ = J.Set(p_120, N.y, ref S[424], M_world.groundAt_144(J.Xn(p_120, ref S[422]), J.Zn(p_120, ref S[423]), 1000000000d));
}
}
_ = J.M(self, N.move, ref S[425], dt_117, (ax_129 * Lib.Min(1d, (d_122 / 30d))), (az_130 * Lib.Min(1d, (d_122 / 30d))), false);
if (((d_122 < 14d) && !J.T(J.Get(self, N.air, ref S[426])))) { _ = J.Set(self, N.sp, ref S[428], (J.N(J.Get(self, N.sp, ref S[427])) * (1d - Lib.Min(1d, (J.N(dt_117) * 4d)))));
}
}
}
gal_123 = (!J.T(J.Get(self, N.air, ref S[429])) && (J.N(J.Get(self, N.sp, ref S[431])) > 2d));
run_124 = Lib.Min(1d, (J.N(J.Get(self, N.sp, ref S[432])) / 14d));
_ = J.Set(self, N.f, ref S[435], J.Add(J.Get(self, N.f, ref S[433]), (Val)((J.N(dt_117) * (4d + (J.N(J.Get(self, N.sp, ref S[434])) * 0.42d))))));
double beat_125 = Lib.Sin(J.N(J.Get(self, N.f, ref S[436])));
double sl_126 = (J.T(J.Get(self, N.air, ref S[437])) ? Lib.Atan2(J.N(J.Get(self, N.vy, ref S[438])), Lib.Max(8d, J.N(J.Get(self, N.sp, ref S[439])))) : Math.Atan(J.N(J.M(self, N.slope, ref S[440]))));
_ = J.Set(self, N.pitch, ref S[444], J.Add(J.Get(self, N.pitch, ref S[441]), (Val)((((-sl_126) - J.N(J.Get(self, N.pitch, ref S[442]))) * Lib.Min(1d, (J.N(dt_117) * (J.T(J.Get(self, N.air, ref S[443])) ? 5d : 11d)))))));
_ = J.Set(self, N.bob, ref S[445], (gal_123 ? ((Lib.Max(0d, beat_125) * 0.35d) * run_124) : 0d));
double low_127 = (J.T(J.Get(self, N.asleep, ref S[446])) ? 0.62d : (J.N(J.Get(self, N.hold, ref S[447])) * 0.3d));
_ = J.M(J.Get(J.Get(S_121, N.g, ref S[448]), N.position, ref S[449]), N.copy, ref S[450], p_120);
_ = J.M(J.Get(J.Get(S_121, N.g, ref S[451]), N.rotation, ref S[452]), N.set, ref S[453], J.Get(self, N.pitch, ref S[454]), J.Get(self, N.yaw, ref S[455]), J.Get(self, N.roll, ref S[456]), "YXZ");
_ = J.Set(J.Get(J.Get(S_121, N.body, ref S[460]), N.position, ref S[461]), N.y, ref S[462], J.Add((Val)((1.08d - (low_127 * 0.8d))), J.Get(self, N.bob, ref S[459])));
_ = J.Set(J.Get(J.Get(S_121, N.body, ref S[466]), N.rotation, ref S[467]), N.x, ref S[468], (gal_123 ? ((Lib.Cos(J.N(J.Get(self, N.f, ref S[465]))) * 0.16d) * run_124) : 0d));
_ = J.M(J.Get(J.Get(S_121, N.body, ref S[469]), N.scale, ref S[470]), N.set, ref S[471], (1d + (low_127 * 0.12d)), ((1d - (low_127 * 0.12d)) + (J.T(J.Get(self, N.asleep, ref S[472])) ? (Lib.Sin((J.N(J.Get(self, N.t, ref S[473])) * 1.5d)) * 0.025d) : 0d)), 1d);
_ = J.M(J.Get(S_121, N.legs, ref S[474]), N.forEach, ref S[475], J.F2((_10, l_131, i_132) => { bool b_133 = (J.N(i_132) > 1d);
_ = J.Set(J.Get(l_131, N.rotation, ref S[482]), N.x, ref S[483], (J.T(J.Get(self, N.asleep, ref S[477])) ? (b_133 ? 0.2d : (-1.3d)) : (J.T(J.Get(self, N.air, ref S[478])) ? ((J.T(J.Get(self, N.hold, ref S[479])) || J.T(J.Get(self, N.dive, ref S[480]))) ? (b_133 ? (-0.5d) : 0.6d) : (b_133 ? 0.95d : (-1.05d))) : (gal_123 ? ((Lib.Sin(J.N(J.Add(J.Add(J.Get(self, N.f, ref S[481]), (Val)((b_133 ? 2.1d : 0d))), (Val)(((J.N(i_132) % 2d) * 0.35d))))) * 0.95d) * run_124) : 0d))));
return default(Val);
}));
back_128 = (J.T(J.Get(self, N.asleep, ref S[484])) ? 1.45d : Lib.Min(1.35d, ((0.1d + (J.N(J.Get(self, N.sp, ref S[485])) * 0.03d)) + (J.T(J.Get(self, N.dive, ref S[486])) ? 0.3d : 0d))));
_ = J.M(J.Get(S_121, N.ears, ref S[487]), N.forEach, ref S[488], J.F2((_11, e_134, i_135) => { _ = J.Set(J.Tmp(out Val t22, J.Get(e_134, N.rotation, ref S[489])), N.x, ref S[496], (J.Xn(t22, ref S[490]) + ((((-back_128) + (Lib.Sin(((J.N(J.Get(self, N.t, ref S[491])) * (3d + (J.N(J.Get(self, N.sp, ref S[492])) * 0.3d))) + (J.N(i_135) * 1.7d))) * (0.05d + (J.N(J.Get(self, N.sp, ref S[493])) * 0.004d)))) - J.Xn(J.Get(e_134, N.rotation, ref S[494]), ref S[495])) * Lib.Min(1d, (J.N(dt_117) * 6d)))));
return default(Val);
}));
_ = J.Set(J.Get(J.Get(S_121, N.head, ref S[502]), N.rotation, ref S[503]), N.x, ref S[504], (((-J.N(J.Get(self, N.pitch, ref S[499]))) * 0.45d) + (J.T(J.Get(self, N.asleep, ref S[500])) ? 0.45d : (Lib.Sin((J.N(J.Get(self, N.t, ref S[501])) * 1.3d)) * 0.05d))));
_ = J.Set(J.Get(J.Get(S_121, N.head, ref S[516]), N.rotation, ref S[517]), N.y, ref S[518], (((!J.T(J.Get(self, N.on, ref S[507])) && !J.T(J.Get(self, N.asleep, ref S[508]))) && (d_122 < 14d)) ? Lib.Max((-0.8d), Lib.Min(0.8d, wrap_18((Lib.Atan2((J.Xn(J.Get(pl_119, N.pos, ref S[509]), ref S[510]) - J.Xn(p_120, ref S[511])), (J.Zn(J.Get(pl_119, N.pos, ref S[512]), ref S[513]) - J.Zn(p_120, ref S[514]))) - J.Gn(self, N.yaw, ref S[515]))))) : 0d));
if ((((J.T(J.Get(self, N.on, ref S[519])) && !J.T(J.Get(self, N.air, ref S[520]))) && (J.N(J.Get(self, N.sp, ref S[522])) > 20d)) && (Lib.Random() < (J.N(dt_117) * J.N(J.Get(self, N.sp, ref S[524])))))) { _ = M_fx.spawn_19(J.M(v_17, N.set, ref S[525], J.X(p_120, ref S[526]), (J.Yn(p_120, ref S[527]) + 0.2d), J.Z(p_120, ref S[528])), J.O(L0, ((Lib.Random() - 0.5d) * 5d), 2.5d, ((Lib.Random() - 0.5d) * 5d)), J.O(L1, 14215328d, 0.5d, 0.4d));
}
return default(Val);
}
public static double wrap_18(double a_23) => Lib.Atan2(Lib.Sin(a_23), Lib.Cos(a_23));
public static Val hareShape_21() { Val body_25 = default(Val);
Val m_26 = default(Val);
Val o_27 = default(Val);
Val A_28 = default(Val);
Val B_29 = default(Val);
Val D_30 = default(Val);
Val coat_31 = default(Val);
Val h_33 = default(Val);
Val head_34 = default(Val);
Val g_24 = (Val)new Three.Group();
body_25 = (Val)new Three.Group();
m_26 = M_beasts.skin_7(J.O(L3, 2d));
o_27 = (Val)new Three.Color();
A_28 = (Val)new Three.Color(11565642d);
B_29 = (Val)new Three.Color(15918284d);
D_30 = (Val)new Three.Color(8014382d);
_ = J.M(g_24, N.add, ref S[529], body_25);
coat_31 = J.F1((_14, q_37) => J.M(J.M(J.M(o_27, N.copy, ref S[530], A_28), N.lerp, ref S[531], D_30, ((Lib.Max(0d, J.Yn(q_37, ref S[532])) * 0.35d) + Lib.Max(0d, (Lib.Sin(((J.Xn(q_37, ref S[533]) * 5d) + (J.Zn(q_37, ref S[534]) * 4d))) * 0.1d)))), N.lerp, ref S[535], B_29, Lib.Min(1d, Lib.Max(0d, ((-J.Yn(q_37, ref S[536])) * 1.5d)))));
Val s_32 = J.New((Val)M_beasts.Sculpt_13);
_ = J.M(s_32, N.add, ref S[537], M_beasts.egg_8(0.72d, 0.74d, 1.35d, J.F2((_15, q_38, u_39) => { _ = J.Set(q_38, N.y, ref S[542], (J.Yn(q_38, ref S[538]) + (((J.Zn(u_39, ref S[540]) < 0d) ? 0.16d : 0d) * (-J.Zn(u_39, ref S[541])))));
return default(Val);
}), 34d, default(Val)), coat_31);
_ = J.M(s_32, N.add, ref S[543], M_beasts.egg_8(0.52d, 0.56d, 0.6d, Val.Null, 22d, default(Val)), coat_31, J.A(0d, 0.12d, 0.95d));
_ = J.MN(s_32, N.shag, ref S[544], J.L(J.A(0d, 0.05d, 0.1d), J.A(0.68d, 0.7d, 1.2d), 260d, 0.3d, 0.07d, J.F1((_16, u_40) => J.M(o_27, N.copy, ref S[545], ((J.Yn(u_40, ref S[547]) < (-0.3d)) ? B_29 : ((J.Yn(u_40, ref S[549]) > 0.5d) ? D_30 : A_28)))), 0.7d, J.F1((_17, u_41) => (Val)((J.Zn(u_41, ref S[551]) < 0.75d))), 5d));
_ = J.MN(s_32, N.shag, ref S[552], J.L(J.A(0d, (-0.1d), 1.25d), J.A(0.42d, 0.45d, 0.34d), 90d, 0.34d, 0.07d, 15918284d, 0.7d, J.F1((_18, u_42) => (Val)((J.Zn(u_42, ref S[554]) > (-0.2d)))), 9d));
_ = J.M(s_32, N.add, ref S[555], M_beasts.egg_8(0.4d, 0.4d, 0.4d, Val.Null, 16d, default(Val)), B_29, J.A(0d, 0.35d, (-1.5d)));
_ = J.MN(s_32, N.shag, ref S[556], J.L(J.A(0d, 0.35d, (-1.5d)), J.A(0.36d, 0.36d, 0.36d), 70d, 0.22d, 0.07d, 16446180d, 0.5d, Val.Null, 3d));
_ = J.M(s_32, N.add, ref S[557], M_beasts.egg_8(0.5d, 0.1d, 0.5d, Val.Null, 20d, default(Val)), 4160154d, J.A(0d, 0.76d, 0.1d));
_ = J.M(s_32, N.add, ref S[558], M_beasts.egg_8(0.4d, 0.09d, 0.4d, Val.Null, 18d, default(Val)), 15249482d, J.A(0d, 0.81d, 0.1d));
_ = J.M(s_32, N.mesh, ref S[559], m_26, body_25);
h_33 = J.New((Val)M_beasts.Sculpt_13);
_ = J.M(h_33, N.add, ref S[560], M_beasts.egg_8(0.4d, 0.42d, 0.56d, J.F2((_19, q_43, u_44) => { if ((J.Zn(u_44, ref S[562]) > 0d)) { _ = J.Set(q_43, N.x, ref S[565], (J.Xn(q_43, ref S[563]) * (1d - (0.28d * J.Zn(u_44, ref S[564])))));
_ = J.Set(q_43, N.y, ref S[568], (J.Yn(q_43, ref S[566]) * (1d - (0.2d * J.Zn(u_44, ref S[567])))));
}
return default(Val);
}), 26d, default(Val)), coat_31);
_ = J.M(h_33, N.pair, ref S[569], J.F1((_20, e_45) => { _ = J.M(h_33, N.add, ref S[570], M_beasts.egg_8(0.17d, 0.15d, 0.17d, Val.Null, 14d, default(Val)), B_29, J.A((J.N(e_45) * 0.1d), (-0.13d), 0.45d));
_ = M_beasts.eye_17(h_33, (J.N(e_45) * 0.31d), 0.1d, 0.24d, 0.105d, (J.N(e_45) * 1d));
{ double i_46 = 0d;
for (; (i_46 < 3d); i_46++) { { _ = J.M(h_33, N.add, ref S[571], M_beasts.tube_10(J.A(J.A((J.N(e_45) * 0.18d), (-0.1d), 0.5d), J.A((J.N(e_45) * 0.5d), ((-0.06d) + (i_46 * 0.09d)), 0.55d)), J.A(0.012d, 0.004d), 4d, 3d, default(Val)), 16447214d);
} } }
_ = J.MN(h_33, N.shag, ref S[572], J.L(J.A((J.N(e_45) * 0.2d), 0d, 0.05d), J.A(0.24d, 0.3d, 0.3d), 26d, 0.18d, 0.06d, 13144160d, 0.6d, J.F1((_21, u_47) => (Val)(((J.Xn(u_47, ref S[574]) * J.N(e_45)) > 0.2d))), 11d));
return default(Val);
}));
_ = J.M(h_33, N.add, ref S[575], M_beasts.egg_8(0.07d, 0.05d, 0.05d, Val.Null, 10d, default(Val)), 14187130d, J.A(0d, (-0.02d), 0.6d));
head_34 = J.M(h_33, N.mesh, ref S[576], m_26, body_25, J.A(0d, 0.72d, 1.32d));
Val ears_35 = J.M(J.A((-1d), 1d), N.map, ref S[577], J.F1((_22, e_48) => { Val q_49 = J.New((Val)M_beasts.Sculpt_13);
_ = J.M(q_49, N.add, ref S[578], M_beasts.blade_12((Val)(1.65d), 0.42d, 0.4d, 0.15d), J.F1((_23, k_51) => J.M(o_27, N.copy, ref S[579], ((J.Yn(k_51, ref S[581]) > 0.86d) ? D_30 : A_28))));
_ = J.M(q_49, N.add, ref S[582], M_beasts.blade_12((Val)(1.4d), 0.26d, 0.4d, 0.15d), 15249562d, J.A(0d, 0.05d, 0.03d));
Val x_50 = J.M(q_49, N.mesh, ref S[583], m_26, head_34, J.A((J.N(e_48) * 0.16d), 0.34d, (-0.08d)));
_ = J.Set(J.Get(x_50, N.rotation, ref S[585]), N.z, ref S[586], ((-J.N(e_48)) * 0.18d));
return x_50;
}));
Val legs_36 = J.M(J.A(J.A((-1d), 0.85d), J.A(1d, 0.85d), J.A((-1d), (-0.75d)), J.A(1d, (-0.75d))), N.map, ref S[587], J.F2((_24, p24_0, i_54) => { Val e_52 = J.At(p24_0, 0d);
Val z_53 = J.At(p24_0, 1d);
Val q_55 = J.New((Val)M_beasts.Sculpt_13);
if ((J.N(i_54) < 2d)) { _ = J.M(q_55, N.add, ref S[588], M_beasts.tube_10(J.A(J.A(0d, 0.1d, 0d), J.A(0d, (-0.35d), 0.06d), J.A(0d, (-0.78d), 0d)), J.A(0.2d, 0.13d, 0.1d), 10d, 0d, default(Val)), coat_31);
_ = J.M(q_55, N.add, ref S[589], M_beasts.egg_8(0.13d, 0.09d, 0.2d, Val.Null, 12d, default(Val)), B_29, J.A(0d, (-0.82d), 0.07d));
} else { _ = J.M(q_55, N.add, ref S[590], M_beasts.egg_8(0.32d, 0.5d, 0.5d, Val.Null, 20d, default(Val)), coat_31, J.A(0d, (-0.05d), 0.05d));
_ = J.M(q_55, N.add, ref S[591], M_beasts.tube_10(J.A(J.A(0d, (-0.3d), (-0.1d)), J.A(0d, (-0.6d), (-0.32d)), J.A(0d, (-0.8d), (-0.1d))), J.A(0.17d, 0.12d, 0.1d), 10d, 0d, default(Val)), coat_31);
_ = J.M(q_55, N.add, ref S[592], M_beasts.egg_8(0.15d, 0.09d, 0.42d, Val.Null, 14d, default(Val)), B_29, J.A(0d, (-0.83d), 0.16d));
}
return J.M(q_55, N.mesh, ref S[593], m_26, body_25, J.A((J.N(e_52) * 0.42d), (-0.2d), z_53));
}));
return J.O(L4, g_24, body_25, head_34, ears_35, legs_36);
}
}
}
