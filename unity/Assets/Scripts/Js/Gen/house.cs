// Written by unity/tools/translate from src/house.js. Do not edit: change the browser game and run the tool again.
#pragma warning disable
using System;
using Unity.IL2CPP.CompilerServices;

namespace Wisp.Js {
[Il2CppSetOption(Option.NullChecks, false), Il2CppSetOption(Option.ArrayBoundsChecks, false)]
public static class M_house {
static readonly Site[] S = new Site[668];
static readonly Lit L0 = new Lit(N.nine, N.tall, N.wide, N.small);
static readonly Lit L1 = new Lit(N.w, N.d, N.h, N.roof, N.wall, N.tile, N.door, N.boot, N.sock, N.sp, N.name);
static readonly Lit L2 = new Lit(N.x, N.z, N.r, N.top, N.bottom, N.solid, N.vx, N.vz, N.vy);
static readonly Lit L3 = new Lit(N.p, N.d, N.s, N.t);
static readonly Lit L4 = new Lit(N.n, N.color, N.speed, N.life, N.size, N.up);
static readonly Lit L5 = new Lit(N.n, N.color, N.speed, N.life, N.size, N.flat);
static readonly Lit L6 = new Lit(N.x, N.z, N.r, N.top, N.bottom, N.house);
static readonly Lit L7 = new Lit(N.x, N.y, N.z);
static readonly Lit L8 = new Lit(N.color, N.life, N.size);
static readonly Lit L9 = new Lit(N.depth, N.bevelEnabled);
static readonly Lit L10 = new Lit(N.color);
static readonly Lit L11 = new Lit(N.e, N.f, N.ph, N.th, N.sh, N.bt, N.kn);
static readonly Lit L12 = new Lit(N.g, N.body, N.legs, N.wm, N.chim, N.K);
public static Val v_15;
public static Val a_16;
public static Val b_17;
public static Val c_18;
public static Val UP_19;
public static double STAND_22;
public static Val KINDS_23;
public static readonly Cls House_26 = new Cls("House");
public static Val v2c_27;
static Arr kept149;
static Arr kept150;
static Arr kept151;
static Arr kept152;
static Arr kept153;
internal static bool begun;
// As before the first start: nothing of the last one is held on to.
public static void Again() { begun = false; v_15 = default(Val); a_16 = default(Val); b_17 = default(Val); c_18 = default(Val); UP_19 = default(Val); STAND_22 = default(double); KINDS_23 = default(Val); v2c_27 = default(Val); }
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
v_15 = (Val)new Three.Vector3();
a_16 = (Val)new Three.Vector3();
b_17 = (Val)new Three.Vector3();
c_18 = (Val)new Three.Vector3();
UP_19 = (Val)new Three.Vector3(0d, 1d, 0d);
STAND_22 = 5.4d;
KINDS_23 = J.O(L0, J.O(L1, 2.5d, 2.9d, 3.2d, 2.9d, 15260864d, 9062970d, 3832426d, 9062954d, 14178890d, 12.5d, "Number Nine"), J.O(L1, 1.9d, 2d, 5.4d, 3.6d, 12110016d, 4872824d, 14198842d, 3816008d, 15255648d, 12.5d, "Number Four"), J.O(L1, 3.5d, 2.5d, 2.7d, 2.2d, 14727328d, 5929546d, 12077642d, 10119738d, 6987976d, 11d, "Number Seven"), J.O(L1, 1.7d, 1.8d, 2.4d, 2.1d, 13678808d, 11037242d, 4876976d, 5913178d, 9093242d, 17d, "Number Two"));
House_26.Setup(default(Val));
House_26.ctor = (Fn)J.F5(House_26_ctor).o;
House_26.Getter(N.roofY, J.F0(House_26_get_roofY));
House_26.Getter(N.floor, J.F0(House_26_get_floor));
House_26.Method(N.chimney, J.F1(House_26_chimney));
House_26.Method(N.board, J.F0(House_26_board));
House_26.Method(N.leave, J.F1(House_26_leave));
House_26.Method(N.cast, J.F1(House_26_cast));
House_26.Method(N.boom, J.F1(House_26_boom));
House_26.Method(N.hop, J.F0(House_26_hop));
House_26.Method(N.stomp, J.F0(House_26_stomp));
House_26.Method(N.move, J.F3(House_26_move));
House_26.Method(N.swing, J.F3(House_26_swing));
House_26.Method(N.pose, J.F1(House_26_pose));
House_26.Method(N.update, J.F1(House_26_update));
v2c_27 = (Val)new Three.Color();
return default(Val);
}
public static Val House_26_ctor(Val self, Val G_109, Val land_110, Val kind_111, Val pos_112, Val p1_4) { Val yaw_113 = J.Def(p1_4) ? p1_4 : (Val)(0d);
_ = J.Set(self, N.G, ref S[0], G_109);
_ = J.Set(self, N.land, ref S[1], land_110);
_ = J.Set(self, N.kind, ref S[2], kind_111);
_ = J.Set(self, N.K, ref S[3], J.GetK(KINDS_23, kind_111));
_ = J.Set(self, N.pos, ref S[5], J.M(pos_112, N.clone, ref S[4]));
_ = J.Set(self, N.home, ref S[7], J.M(pos_112, N.clone, ref S[6]));
_ = J.Set(self, N.yaw, ref S[8], yaw_113);
_ = J.Set(self, N.sp, ref S[9], 0d);
_ = J.Set(self, N.vy, ref S[10], 0d);
_ = J.Set(self, N.air, ref S[11], false);
_ = J.Set(self, N.f, ref S[12], 0d);
_ = J.Set(self, N.t, ref S[13], (Lib.Random() * 9d));
_ = J.Set(self, N.up, ref S[14], 0d);
_ = J.Set(self, N.want, ref S[15], 0d);
_ = J.Set(self, N.lit, ref S[16], 0d);
_ = J.Set(self, N.on, ref S[17], false);
_ = J.Set(self, N.off, ref S[18], 0d);
_ = J.Set(self, N.held, ref S[19], 0d);
_ = J.Set(self, N.tilt, ref S[20], 0d);
_ = J.Set(self, N.dip, ref S[21], 0d);
_ = J.Set(self, N.balls, ref S[22], J.A());
_ = J.Set(self, N.run, ref S[23], 0d);
_ = J.Set(self, N.shape, ref S[25], houseShape_24(kind_111, J.Get(land_110, N.clay, ref S[24]), (J.Len(kind_111) + 2d)));
_ = J.Set(J.Get(J.Get(J.Get(self, N.shape, ref S[29]), N.g, ref S[30]), N.userData, ref S[31]), N.level, ref S[32], "holl");
_ = J.M(J.Get(G_109, N.scene, ref S[33]), N.add, ref S[34], J.Get(J.Get(self, N.shape, ref S[35]), N.g, ref S[36]));
_ = J.Set(self, N.plat, ref S[41], J.O(L2, J.X(pos_112, ref S[37]), J.Z(pos_112, ref S[38]), J.Get(J.Get(self, N.K, ref S[39]), N.w, ref S[40]), 0d, 0d, true, 0d, 0d, 0d));
_ = J.M(J.Get(G_109, N.platforms, ref S[42]), N.push, ref S[43], J.Get(self, N.plat, ref S[44]));
_ = J.Set(self, N.last, ref S[47], J.M(J.Get(self, N.pos, ref S[45]), N.clone, ref S[46]));
_ = J.Set(self, N.wy, ref S[48], 0d);
_ = J.Set(self, N.glow, ref S[49], M_fx.glowSprite_24((Val)(16760944d), 0.01d, 0.55d));
_ = J.M(J.Get(J.Get(self, N.shape, ref S[50]), N.body, ref S[51]), N.add, ref S[52], J.Get(self, N.glow, ref S[53]));
_ = J.M(J.Get(J.Get(self, N.glow, ref S[54]), N.position, ref S[55]), N.set, ref S[56], 0d, 1.4d, J.Add(J.Get(J.Get(self, N.K, ref S[57]), N.d, ref S[58]), (Val)(1d)));
return default(Val);
}
public static Val House_26_get_roofY(Val self) { return J.Add(J.Add(J.Add(J.Y(J.Get(self, N.pos, ref S[59]), ref S[60]), J.Get(self, N.floor, ref S[61])), J.Get(J.Get(self, N.K, ref S[62]), N.h, ref S[63])), (Val)((J.N(J.Get(J.Get(self, N.K, ref S[64]), N.roof, ref S[65])) * 0.98d)));
}
public static Val House_26_get_floor(Val self) { return (Val)(((0.3d + (J.N(J.Get(self, N.up, ref S[66])) * STAND_22)) - J.N(J.Get(self, N.dip, ref S[67]))));
}
public static Val House_26_chimney(Val self, Val q_114) { return J.M(J.M(J.M(q_114, N.copy, ref S[68], J.Get(J.Get(self, N.shape, ref S[69]), N.chim, ref S[70])), N.applyAxisAngle, ref S[71], UP_19, J.Get(self, N.yaw, ref S[72])), N.add, ref S[73], J.M(v_15, N.set, ref S[74], J.X(J.Get(self, N.pos, ref S[75]), ref S[76]), J.Add(J.Y(J.Get(self, N.pos, ref S[77]), ref S[78]), J.Get(self, N.floor, ref S[79])), J.Z(J.Get(self, N.pos, ref S[80]), ref S[81])));
}
public static Val House_26_board(Val self) { Val G_115 = J.Get(self, N.G, ref S[82]);
Val pl_116 = J.Get(G_115, N.player, ref S[83]);
_ = J.Set(self, N.on, ref S[84], true);
_ = J.Set(self, N.want, ref S[85], 1d);
_ = J.Set(G_115, N.hang, ref S[86], self);
_ = J.Set(self, N.seat, ref S[87], Val.Null);
_ = J.M(J.Get(pl_116, N.vel, ref S[88]), N.set, ref S[89], 0d, 0d, 0d);
_ = J.Set(pl_116, N.pound, ref S[90], 0d);
_ = M_audio.sfx_20((Val)("pop"), default(Val));
_ = M_audio.sfx_20((Val)("thud"), default(Val));
if (J.Is1(out Val t2, J.Get(self, N.land, ref S[91])) && J.NN(out Val t3, J.Get(t2, N.onBoard, ref S[92]))) { _ = J.CS(t3, t2, self); }
if (!J.T(J.Get(J.Get(J.Get(G_115, N.state, ref S[93]), N.seen, ref S[94]), N.house, ref S[95]))) { _ = J.Set(J.Get(J.Get(G_115, N.state, ref S[98]), N.seen, ref S[99]), N.house, ref S[100], 1d);
_ = J.M(J.Get(G_115, N.ui, ref S[101]), N.hint, ref S[102], "<span class=\"btn a\">A</span> jumps. <span class=\"btn\">B</span> gets off. It has a chimney, too.", 9d);
}
return default(Val);
}
public static Val House_26_leave(Val self, Val p6_0) { Val hop_117 = J.Def(p6_0) ? p6_0 : (Val)(true);
Val G_118 = J.Get(self, N.G, ref S[103]);
Val pl_119 = J.Get(G_118, N.player, ref S[104]);
_ = J.Set(self, N.on, ref S[105], false);
_ = J.Set(self, N.off, ref S[106], 1d);
if (J.Eq(J.Get(G_118, N.hang, ref S[107]), self)) { _ = J.Set(G_118, N.hang, ref S[108], Val.Null);
}
_ = J.Set(G_118, N.camOut, ref S[109], 0d);
if (J.T(hop_117)) { _ = J.M((Val)M_land.Land_6, N.fling, ref S[110], pl_119, (Lib.Sin(J.Gn(self, N.yaw, ref S[111])) * 7d), 8d, (Lib.Cos(J.Gn(self, N.yaw, ref S[112])) * 7d));
_ = J.Set(pl_119, N.iframes, ref S[114], Lib.Max(J.Gn(pl_119, N.iframes, ref S[113]), 1d));
_ = M_audio.sfx_20((Val)("jump"), default(Val));
}
return default(Val);
}
public static Val House_26_cast(Val self, Val kind_120) { if (!J.T(J.Get(self, N.on, ref S[115]))) { return (Val)(false);
}
Val G_121 = J.Get(self, N.G, ref S[116]);
if (J.Eq(kind_120, (Val)("gale"))) { _ = J.Set(self, N.run, ref S[117], 3d);
_ = M_audio.sfx_20((Val)("gust"), default(Val));
return (Val)(true);
}
if (J.Eq(kind_120, (Val)("ember"))) { Val p_122 = J.M(self, N.chimney, ref S[118], (Val)new Three.Vector3());
Val foe_123 = (J.Is1(out Val t5, J.Get(self, N.land, ref S[119])) && J.NN(out Val t6, J.Get(t5, N.aimFor, ref S[120])) ? J.CS(t6, t5, self) : default(Val));
Val d_124 = default(Val);
if (J.T(foe_123)) { double dx_126 = (J.Xn(foe_123, ref S[121]) - J.Xn(p_122, ref S[122]));
double dz_127 = (J.Zn(foe_123, ref S[123]) - J.Zn(p_122, ref S[124]));
double T_128 = Lib.Max(0.35d, (Lib.Hypot(dx_126, dz_127) / 34d));
_ = (d_124 = (Val)new Three.Vector3((dx_126 / T_128), (((J.Yn(foe_123, ref S[125]) - J.Yn(p_122, ref S[126])) / T_128) + (11d * T_128)), (dz_127 / T_128)));
} else { _ = (d_124 = (Val)new Three.Vector3((Lib.Sin(J.Gn(self, N.yaw, ref S[127])) * 26d), 9d, (Lib.Cos(J.Gn(self, N.yaw, ref S[128])) * 26d)));
}
Val s_125 = M_fx.glowSprite_24((Val)(16747056d), 3.4d, 1d);
_ = J.M(J.Get(s_125, N.position, ref S[129]), N.copy, ref S[130], p_122);
_ = J.Set(J.Get(s_125, N.userData, ref S[132]), N.global, ref S[133], true);
_ = J.M(J.Get(G_121, N.scene, ref S[134]), N.add, ref S[135], s_125);
_ = J.M(J.Get(self, N.balls, ref S[136]), N.push, ref S[137], J.O(L3, p_122, d_124, s_125, 0d));
_ = J.Set(self, N.dip, ref S[138], 0.7d);
_ = M_audio.sfx_20((Val)("ember"), default(Val));
_ = M_audio.sfx_20((Val)("thud"), default(Val));
_ = M_input.rumble_8(0.5d, 0.3d, 120d);
_ = M_fx.burst_22(p_122, J.O(L4, 26d, 9079444d, 5d, 0.9d, 0.8d, 4d));
return (Val)(true);
}
return (Val)(false);
}
public static Val House_26_boom(Val self, Val p_129) { Val G_130 = J.Get(self, N.G, ref S[139]);
_ = M_fx.burst_22(p_129, J.O(L4, 60d, 16747050d, 12d, 0.7d, 0.8d, 4d));
_ = M_audio.sfx_20((Val)("terra"), default(Val));
_ = J.M(G_130, N.shake, ref S[140], 0.25d);
_ = J.M(J.Get(G_130, N.spells, ref S[141]), N.fireAt, ref S[142], p_129, 3.6d, 2d, true);
if (J.Is1(out Val t8, J.Get(self, N.land, ref S[143])) && J.NN(out Val t9, J.Get(t8, N.hitAt, ref S[144]))) { _ = J.CS(t9, t8, p_129, 4.5d, 1d); }
return default(Val);
}
public static Val House_26_hop(Val self) { if ((J.T(J.Get(self, N.air, ref S[145])) || (J.N(J.Get(self, N.up, ref S[147])) < 0.9d))) { return default(Val);
}
if ((J.N(J.Get(self, N.held, ref S[149])) > 0d)) { _ = J.Set(self, N.held, ref S[151], Lib.Max(0d, (J.N(J.Get(self, N.held, ref S[150])) - 1d)));
_ = J.Set(self, N.dip, ref S[152], 1.4d);
_ = M_audio.sfx_20((Val)("hit"), default(Val));
_ = M_input.rumble_8(0.6d, 0.4d, 100d);
if (J.Is1(out Val t10, J.Get(self, N.land, ref S[153])) && J.NN(out Val t11, J.Get(t10, N.freed, ref S[154]))) { _ = J.CS(t11, t10, self); }
if ((J.N(J.Get(self, N.held, ref S[156])) > 0d)) { return default(Val);
}
}
_ = J.Set(self, N.air, ref S[157], true);
_ = J.Set(self, N.vy, ref S[158], 17d);
_ = J.Set(self, N.dip, ref S[159], 1.2d);
_ = M_audio.sfx_20((Val)("jump"), default(Val));
_ = M_audio.sfx_20((Val)("thud"), default(Val));
return default(Val);
}
public static Val House_26_stomp(Val self) { Val G_131 = J.Get(self, N.G, ref S[160]);
Val p_132 = J.Get(self, N.pos, ref S[161]);
_ = J.Set(self, N.dip, ref S[162], 2.2d);
_ = M_audio.sfx_20((Val)("land"), default(Val));
_ = M_audio.sfx_20((Val)("thud"), default(Val));
if ((J.T(J.Get(self, N.on, ref S[163])) || (J.N(J.M(p_132, N.distanceTo, ref S[167], J.Get(J.Get(G_131, N.player, ref S[168]), N.pos, ref S[169]))) < 30d))) { _ = J.M(G_131, N.shake, ref S[170], 0.5d);
_ = M_input.rumble_8(1d, 0.6d, 180d);
}
_ = M_fx.burst_22(p_132, J.O(L5, 60d, 12629152d, 15d, 0.6d, 0.7d, true));
if (!J.T(J.Get(self, N.on, ref S[171]))) { return default(Val);
}
{ Arr t12 = J.It(J.Get(G_131, N.gloomlings, ref S[172])); for (int it12 = 0; it12 < t12.n; it12++) { Val g_133 = t12.a[it12];
{ if (((!J.T(J.Get(g_133, N.dead, ref S[173])) && (Lib.Hypot((J.Xn(J.Get(g_133, N.pos, ref S[180]), ref S[181]) - J.Xn(p_132, ref S[182])), (J.Zn(J.Get(g_133, N.pos, ref S[183]), ref S[184]) - J.Zn(p_132, ref S[185]))) < 7d)) && (Math.Abs((J.Yn(J.Get(g_133, N.pos, ref S[189]), ref S[190]) - J.Yn(p_132, ref S[191]))) < 4d))) { _ = J.M(g_133, N.damage, ref S[192], 9d, p_132, G_131, 15d, true);
}
} } }
if (J.Is1(out Val t13, J.Get(self, N.land, ref S[193])) && J.NN(out Val t14, J.Get(t13, N.stomped, ref S[194]))) { _ = J.CS(t14, t13, p_132, self); }
return default(Val);
}
public static Val House_26_move(Val self, Val dt_134, Val ax_135, Val az_136) { Val p_137 = J.Get(self, N.pos, ref S[195]);
double mag_138 = Lib.Min(1d, Lib.Hypot(J.N(ax_135), J.N(az_136)));
double turn_139 = 0d;
_ = J.Set(self, N.run, ref S[197], Lib.Max(0d, (J.N(J.Get(self, N.run, ref S[196])) - J.N(dt_134))));
bool can_140 = ((J.N(J.Get(self, N.up, ref S[199])) > 0.7d) && !J.T(J.Get(self, N.held, ref S[200])));
if (((mag_138 > 0.15d) && (J.N(J.Get(self, N.up, ref S[202])) > 0.6d))) { double d_147 = wrap_20((Lib.Atan2(J.N(ax_135), J.N(az_136)) - J.Gn(self, N.yaw, ref S[203])));
double r_148 = (((J.N(J.Get(self, N.run, ref S[205])) > 0d) ? 1.7d : 2.3d) * J.N(dt_134));
_ = (turn_139 = Lib.Max((-r_148), Lib.Min(r_148, d_147)));
_ = J.Set(self, N.yaw, ref S[207], wrap_20((J.Gn(self, N.yaw, ref S[206]) + turn_139)));
if ((Math.Abs(d_147) > 1.6d)) { _ = J.Set(self, N.sp, ref S[209], (J.N(J.Get(self, N.sp, ref S[208])) * (1d - (J.N(dt_134) * 1.6d))));
}
}
double want_141 = (can_140 ? ((mag_138 * J.N(J.Get(J.Get(self, N.K, ref S[210]), N.sp, ref S[211]))) * ((J.N(J.Get(self, N.run, ref S[213])) > 0d) ? 1.7d : 1d)) : 0d);
if (!J.T(J.Get(self, N.air, ref S[214]))) { _ = J.Set(self, N.sp, ref S[219], J.Add(J.Get(self, N.sp, ref S[215]), (Val)(((want_141 - J.N(J.Get(self, N.sp, ref S[216]))) * Lib.Min(1d, (J.N(dt_134) * ((want_141 > J.N(J.Get(self, N.sp, ref S[218]))) ? 1.8d : 1.5d)))))));
}
_ = J.Set(p_137, N.x, ref S[223], (J.Xn(p_137, ref S[220]) + ((Lib.Sin(J.Gn(self, N.yaw, ref S[221])) * J.N(J.Get(self, N.sp, ref S[222]))) * J.N(dt_134))));
_ = J.Set(p_137, N.z, ref S[227], (J.Zn(p_137, ref S[224]) + ((Lib.Cos(J.Gn(self, N.yaw, ref S[225])) * J.N(J.Get(self, N.sp, ref S[226]))) * J.N(dt_134))));
double cx_142 = (J.Xn(p_137, ref S[228]) - J.Xn(M_world.HOLL_124, ref S[229]));
double cz_143 = (J.Zn(p_137, ref S[230]) - J.Zn(M_world.HOLL_124, ref S[231]));
double r_144 = Lib.Hypot(cx_142, cz_143);
double R_145 = 103d;
if ((r_144 > R_145)) { _ = J.Set(p_137, N.x, ref S[233], (J.Xn(M_world.HOLL_124, ref S[232]) + ((cx_142 / r_144) * R_145)));
_ = J.Set(p_137, N.z, ref S[235], (J.Zn(M_world.HOLL_124, ref S[234]) + ((cz_143 / r_144) * R_145)));
_ = J.Set(self, N.sp, ref S[237], (J.N(J.Get(self, N.sp, ref S[236])) * (1d - Lib.Min(1d, (J.N(dt_134) * 4d)))));
}
{ Arr t15 = J.It(M_world.colliders_154); for (int it15 = 0; it15 < t15.n; it15++) { Val q_149 = t15.a[it15];
{ if ((((J.T(J.Get(q_149, N.camOnly, ref S[238])) || J.Eq(J.Get(q_149, N.house, ref S[239]), self)) || (J.N(J.Get(q_149, N.top, ref S[242])) < (J.Yn(p_137, ref S[243]) + 1.8d))) || (J.N((J.NN(out Val t17, J.Get(q_149, N.bottom, ref S[246])) ? t17 : (Val)((-1000000000d)))) > (J.Yn(p_137, ref S[247]) + 9d)))) { continue;
}
double dx_150 = (J.Xn(p_137, ref S[248]) - J.Xn(q_149, ref S[249]));
double dz_151 = (J.Zn(p_137, ref S[250]) - J.Zn(q_149, ref S[251]));
double m_152 = (J.Gn(q_149, N.r, ref S[252]) + 2.2d);
double d2_153 = ((dx_150 * dx_150) + (dz_151 * dz_151));
if (((d2_153 < (m_152 * m_152)) && (d2_153 > 0.000001d))) { double d_154 = Math.Sqrt(d2_153);
_ = J.Set(p_137, N.x, ref S[254], (J.Xn(q_149, ref S[253]) + ((dx_150 / d_154) * m_152)));
_ = J.Set(p_137, N.z, ref S[256], (J.Zn(q_149, ref S[255]) + ((dz_151 / d_154) * m_152)));
}
} } }
{ Arr t18 = J.It(J.Get(J.Get(self, N.land, ref S[257]), N.houses, ref S[258])); for (int it18 = 0; it18 < t18.n; it18++) { Val h_155 = t18.a[it18];
{ if (!J.Eq(h_155, self)) { double dx_156 = (J.Xn(p_137, ref S[259]) - J.Xn(J.Get(h_155, N.pos, ref S[260]), ref S[261]));
double dz_157 = (J.Zn(p_137, ref S[262]) - J.Zn(J.Get(h_155, N.pos, ref S[263]), ref S[264]));
double d_158 = (J.T(out double t19, Lib.Hypot(dx_156, dz_157)) ? t19 : 1d);
Val m_159 = J.Add(J.Add(J.Get(J.Get(self, N.K, ref S[265]), N.w, ref S[266]), J.Get(J.Get(h_155, N.K, ref S[267]), N.w, ref S[268])), (Val)(1.6d));
if ((d_158 < J.N(m_159))) { _ = J.Set(p_137, N.x, ref S[271], (J.Xn(J.Get(h_155, N.pos, ref S[269]), ref S[270]) + ((dx_156 / d_158) * J.N(m_159))));
_ = J.Set(p_137, N.z, ref S[274], (J.Zn(J.Get(h_155, N.pos, ref S[272]), ref S[273]) + ((dz_157 / d_158) * J.N(m_159))));
}
}
} } }
double gy_146 = M_world.groundAt_144(J.Xn(p_137, ref S[275]), J.Zn(p_137, ref S[276]), (J.Yn(p_137, ref S[277]) + 4d));
if (J.T(J.Get(self, N.air, ref S[278]))) { _ = J.Set(self, N.vy, ref S[280], (J.N(J.Get(self, N.vy, ref S[279])) - (34d * J.N(dt_134))));
_ = J.Set(p_137, N.y, ref S[283], (J.Yn(p_137, ref S[281]) + (J.N(J.Get(self, N.vy, ref S[282])) * J.N(dt_134))));
if ((J.Yn(p_137, ref S[285]) <= gy_146)) { _ = J.Set(p_137, N.y, ref S[286], gy_146);
_ = J.Set(self, N.air, ref S[287], false);
_ = J.Set(self, N.vy, ref S[288], 0d);
_ = J.M(self, N.stomp, ref S[289]);
}
} else { _ = J.Set(p_137, N.y, ref S[292], (J.Yn(p_137, ref S[290]) + ((gy_146 - J.Yn(p_137, ref S[291])) * Lib.Min(1d, (J.N(dt_134) * 9d)))));
}
_ = J.Set(self, N.roll, ref S[294], ((((-turn_139) / Lib.Max(J.N(dt_134), 0.001d)) * 0.045d) * Lib.Min(1d, (J.N(J.Get(self, N.sp, ref S[293])) / 8d))));
return default(Val);
}
public static Val House_26_swing(Val self, Val dt_160, Val input_161, Val cam_162) { Val G_163 = J.Get(self, N.G, ref S[295]);
Val pl_164 = J.Get(G_163, N.player, ref S[296]);
if ((!J.T(J.Get(self, N.on, ref S[297])) || (J.T(J.Get(self, N.seat, ref S[298])) && (J.N(J.M(J.Get(pl_164, N.pos, ref S[302]), N.distanceTo, ref S[303], J.Get(self, N.seat, ref S[304]))) > 6d)))) { _ = J.M(self, N.leave, ref S[305], false);
_ = J.M(pl_164, N.update, ref S[306], dt_160, input_161, J.Get(cam_162, N.yaw, ref S[307]), G_163);
return default(Val);
}
if (J.T(J.Get(J.Get(input_161, N.pressed, ref S[308]), N.dodge, ref S[309]))) { _ = J.M(self, N.leave, ref S[310]);
_ = J.M(pl_164, N.update, ref S[311], dt_160, (Val)J.O0().Spread(input_161).Put(N.pressed, (Val)J.O0()), J.Get(cam_162, N.yaw, ref S[312]), G_163);
return default(Val);
}
if (J.T(J.Get(J.Get(input_161, N.pressed, ref S[313]), N.jump, ref S[314]))) { _ = J.M(self, N.hop, ref S[315]);
}
double co_165 = Lib.Cos(J.Gn(cam_162, N.yaw, ref S[316]));
double s_166 = Lib.Sin(J.Gn(cam_162, N.yaw, ref S[317]));
double mx_167 = J.Gn(input_161, N.moveX, ref S[318]);
double my_168 = J.Gn(input_161, N.moveY, ref S[319]);
_ = J.M(self, N.move, ref S[320], dt_160, ((co_165 * mx_167) + (s_166 * my_168)), (((-s_166) * mx_167) + (co_165 * my_168)));
if (((J.T(J.Get(input_161, N.usingPad, ref S[321])) && (Math.Abs((J.T(out double t21, J.Gn(input_161, N.lookX, ref S[323])) ? t21 : 0d)) < 0.2d)) && (J.N(J.Get(self, N.sp, ref S[325])) > 3d))) { _ = J.Set(cam_162, N.yaw, ref S[329], (J.Gn(cam_162, N.yaw, ref S[326]) + (wrap_20(((J.Gn(self, N.yaw, ref S[327]) - Math.PI) - J.Gn(cam_162, N.yaw, ref S[328]))) * Lib.Min(1d, (J.N(dt_160) * 1.1d)))));
}
_ = J.Set(G_163, N.camOut, ref S[330], 11d);
_ = J.M(self, N.pose, ref S[331], 0d);
_ = J.M(J.Get(pl_164, N.pos, ref S[332]), N.set, ref S[333], (J.Xn(J.Get(self, N.pos, ref S[334]), ref S[335]) + ((Lib.Sin(J.Gn(self, N.yaw, ref S[336])) * J.N(J.Get(J.Get(self, N.K, ref S[337]), N.d, ref S[338]))) * 0.55d)), J.Add(J.Get(self, N.roofY, ref S[339]), (Val)(0.75d)), (J.Zn(J.Get(self, N.pos, ref S[340]), ref S[341]) + ((Lib.Cos(J.Gn(self, N.yaw, ref S[342])) * J.N(J.Get(J.Get(self, N.K, ref S[343]), N.d, ref S[344]))) * 0.55d)));
_ = J.M(J.Get(pl_164, N.vel, ref S[345]), N.set, ref S[346], 0d, 0d, 0d);
_ = J.Set(pl_164, N.lift, ref S[347], 0d);
_ = J.Set(pl_164, N.airT, ref S[348], 0d);
_ = J.Set(self, N.seat, ref S[351], J.M(J.Get(pl_164, N.pos, ref S[349]), N.clone, ref S[350]));
_ = J.Set(pl_164, N.yaw, ref S[353], J.Get(self, N.yaw, ref S[352]));
_ = J.M(pl_164, N.ridePose, ref S[354], dt_160, G_163, (-(J.T(out double t22, J.Gn(self, N.tilt, ref S[355])) ? t22 : 0d)), 0d);
_ = J.Set(pl_164, N.grounded, ref S[356], false);
_ = J.Set(pl_164, N.standingOn, ref S[357], Val.Null);
return default(Val);
}
public static Val House_26_pose(Val self, Val dt_169) { Val S_170 = J.Get(self, N.shape, ref S[358]);
Val K_171 = J.Get(self, N.K, ref S[359]);
double gait_172 = (Lib.Min(1d, (J.N(J.Get(self, N.sp, ref S[360])) / 6d)) * (J.T(J.Get(self, N.air, ref S[361])) ? 0d : 1d));
Val H_173 = J.Get(self, N.floor, ref S[362]);
_ = J.Set(self, N.tilt, ref S[369], (J.Gn(self, N.tilt, ref S[363]) + ((J.N(J.Add(J.Add((J.T(out Val t23, J.Get(self, N.roll, ref S[364])) ? t23 : (Val)(0d)), (Val)(((Lib.Sin(J.N(J.Get(self, N.f, ref S[365]))) * 0.045d) * gait_172))), (Val)((J.T(J.Get(self, N.held, ref S[366])) ? (Lib.Sin((J.N(J.Get(self, N.t, ref S[367])) * 13d)) * 0.05d) : 0d)))) - J.Gn(self, N.tilt, ref S[368])) * Lib.Min(1d, (J.N(dt_169) * 6d)))));
_ = J.M(J.Get(J.Get(S_170, N.g, ref S[370]), N.position, ref S[371]), N.copy, ref S[372], J.Get(self, N.pos, ref S[373]));
_ = J.Set(J.Get(J.Get(S_170, N.g, ref S[377]), N.rotation, ref S[378]), N.y, ref S[379], J.Get(self, N.yaw, ref S[376]));
_ = J.Set(J.Get(J.Get(S_170, N.body, ref S[383]), N.position, ref S[384]), N.y, ref S[385], J.Add(H_173, (Val)(((Math.Abs(Lib.Sin(J.N(J.Get(self, N.f, ref S[382])))) * 0.28d) * gait_172))));
_ = J.M(J.Get(J.Get(S_170, N.body, ref S[386]), N.rotation, ref S[387]), N.set, ref S[388], ((J.T(J.Get(self, N.air, ref S[389])) ? ((-J.N(J.Get(self, N.vy, ref S[390]))) * 0.006d) : 0d) + ((Lib.Cos((J.N(J.Get(self, N.f, ref S[391])) * 2d)) * 0.015d) * gait_172)), 0d, J.Get(self, N.tilt, ref S[392]));
{ Arr t26 = J.It(J.Get(S_170, N.legs, ref S[393])); for (int it26 = 0; it26 < t26.n; it26++) { Val l_174 = t26.a[it26];
{ Val ph_175 = J.Add(J.Get(self, N.f, ref S[394]), J.Get(l_174, N.ph, ref S[395]));
double hx_176 = (J.N(J.Get(l_174, N.e, ref S[396])) * (J.N(J.Get(K_171, N.w, ref S[397])) - 0.35d));
double hz_177 = (J.N(J.Get(l_174, N.f, ref S[398])) * (J.N(J.Get(K_171, N.d, ref S[399])) - 0.4d));
double sw_178 = ((Lib.Sin(J.N(ph_175)) * 1.9d) * gait_172);
double lift_179 = ((Lib.Max(0d, Lib.Cos(J.N(ph_175))) * 1.5d) * gait_172);
bool vis_180 = (J.N(J.Get(self, N.up, ref S[401])) > 0.04d);
_ = J.Set(J.Get(l_174, N.th, ref S[409]), N.visible, ref S[410], J.Set(J.Get(l_174, N.sh, ref S[407]), N.visible, ref S[408], J.Set(J.Get(l_174, N.bt, ref S[405]), N.visible, ref S[406], vis_180)));
if (!vis_180) { continue;
}
double fx_181 = (J.N(J.Get(l_174, N.e, ref S[411])) * J.N(J.Add(J.Get(K_171, N.w, ref S[412]), (Val)(0.45d))));
double fz_182 = ((hz_177 + (J.N(J.Get(l_174, N.f, ref S[413])) * 0.3d)) + sw_178);
double fy_183 = 0d;
if (!J.T(J.Get(self, N.air, ref S[414]))) { double s_189 = Lib.Sin(J.Gn(self, N.yaw, ref S[415]));
double co_190 = Lib.Cos(J.Gn(self, N.yaw, ref S[416]));
double g_191 = M_world.groundAt_144(((J.Xn(J.Get(self, N.pos, ref S[417]), ref S[418]) + (fx_181 * co_190)) + (fz_182 * s_189)), ((J.Zn(J.Get(self, N.pos, ref S[419]), ref S[420]) - (fx_181 * s_189)) + (fz_182 * co_190)), (J.Yn(J.Get(self, N.pos, ref S[421]), ref S[422]) + 3d));
if ((g_191 > (-100000000d))) { _ = (fy_183 = Lib.Max((-1.5d), Lib.Min(1.8d, (g_191 - J.Yn(J.Get(self, N.pos, ref S[423]), ref S[424])))));
}
} else { _ = (fy_183 = (0.9d + (Lib.Max(0d, J.N(J.Get(self, N.vy, ref S[425]))) * 0.02d)));
}
_ = J.M(b_17, N.set, ref S[426], fx_181, (fy_183 + lift_179), fz_182);
_ = J.M(c_18, N.set, ref S[427], hx_176, H_173, hz_177);
double L_184 = 3.35d;
double d_185 = Lib.Min((L_184 * 1.98d), J.N(J.M(c_18, N.distanceTo, ref S[428], b_17)));
double k_186 = Math.Sqrt(Lib.Max(0.05d, ((L_184 * L_184) - ((d_185 * d_185) / 4d))));
_ = J.M(v_15, N.lerpVectors, ref S[429], c_18, b_17, 0.5d);
_ = J.Set(v_15, N.x, ref S[432], (J.Xn(v_15, ref S[430]) + ((J.N(J.Get(l_174, N.e, ref S[431])) * k_186) * 0.75d)));
_ = J.Set(v_15, N.z, ref S[435], (J.Zn(v_15, ref S[433]) + ((J.N(J.Get(l_174, N.f, ref S[434])) * k_186) * 0.55d)));
_ = J.Set(v_15, N.y, ref S[437], (J.Yn(v_15, ref S[436]) + (k_186 * 0.25d)));
Val kn_187 = J.M(v_15, N.clone, ref S[438]);
Val foot_188 = J.M(J.M(b_17, N.clone, ref S[439]), N.add, ref S[440], (Val)new Three.Vector3(0d, 0.75d, 0d));
_ = between_25(J.Get(l_174, N.th, ref S[441]), c_18, kn_187, 1d);
_ = between_25(J.Get(l_174, N.sh, ref S[442]), kn_187, foot_188, 1d);
_ = J.M(J.Get(J.Get(l_174, N.bt, ref S[443]), N.position, ref S[444]), N.copy, ref S[445], b_17);
_ = J.M(J.Get(J.Get(l_174, N.bt, ref S[446]), N.rotation, ref S[447]), N.set, ref S[448], (lift_179 * 0.35d), (J.N(J.Get(l_174, N.e, ref S[449])) * 0.15d), 0d);
} } }
return default(Val);
}
public static Val House_26_update(Val self, Val dt_192) { Val G_193 = J.Get(self, N.G, ref S[450]);
Val pl_194 = J.Get(G_193, N.player, ref S[451]);
Val was_195 = J.Get(self, N.f, ref S[452]);
_ = J.Set(self, N.t, ref S[454], J.Add(J.Get(self, N.t, ref S[453]), dt_192));
_ = J.Set(self, N.off, ref S[456], Lib.Max(0d, (J.N(J.Get(self, N.off, ref S[455])) - J.N(dt_192))));
if ((J.T(J.Get(self, N.on, ref S[457])) && !J.Eq(J.Get(G_193, N.hang, ref S[458]), self))) { _ = J.M(self, N.leave, ref S[459], false);
}
_ = J.Set(self, N.up, ref S[463], J.Add(J.Get(self, N.up, ref S[460]), (Val)(((J.N(J.Get(self, N.want, ref S[461])) - J.N(J.Get(self, N.up, ref S[462]))) * Lib.Min(1d, (J.N(dt_192) * 2.6d))))));
_ = J.Set(self, N.dip, ref S[465], (J.N(J.Get(self, N.dip, ref S[464])) * Lib.Max(0d, (1d - (J.N(dt_192) * 5d)))));
if (!J.T(J.Get(self, N.on, ref S[466]))) { if (((J.T(J.Get(self, N.air, ref S[467])) || (J.N(J.Get(self, N.up, ref S[469])) > 0.5d)) || J.T(J.Get(self, N.wander, ref S[470])))) { if (J.Is1(out Val t30, J.Get(self, N.land, ref S[471])) && J.NN(out Val t31, J.Get(t30, N.steer, ref S[472]))) { _ = J.CS(t31, t30, self, dt_192); }
} else { _ = J.Set(self, N.sp, ref S[473], 0d);
}
}
if (!J.T(J.Get(self, N.air, ref S[474]))) { _ = J.Set(self, N.f, ref S[477], J.Add(J.Get(self, N.f, ref S[475]), (Val)(((J.N(J.Get(self, N.sp, ref S[476])) * J.N(dt_192)) * 0.62d))));
}
if (((J.N(J.Get(self, N.sp, ref S[479])) > 1d) && (Math.Floor((J.N(was_195) / Math.PI)) != Math.Floor((J.N(J.Get(self, N.f, ref S[480])) / Math.PI))))) { double near_199 = (J.T(J.Get(self, N.on, ref S[481])) ? 1d : (1d - (J.N(J.M(J.Get(pl_194, N.pos, ref S[482]), N.distanceTo, ref S[483], J.Get(self, N.pos, ref S[484]))) / 40d)));
if ((near_199 > 0d)) { _ = M_audio.sfx_20((Val)("land"), default(Val));
if (J.T(J.Get(self, N.on, ref S[485]))) { _ = M_input.rumble_8(0.25d, 0.1d, 50d);
}
}
_ = M_fx.burst_22(J.Get(self, N.pos, ref S[486]), J.O(L5, 6d, 11577488d, 4d, 0.4d, 0.5d, true));
}
_ = J.M(self, N.pose, ref S[487], dt_192);
Val P_196 = J.Get(self, N.plat, ref S[488]);
Val p_197 = J.Get(self, N.pos, ref S[489]);
_ = J.Set(P_196, N.vx, ref S[493], ((J.Xn(p_197, ref S[490]) - J.Xn(J.Get(self, N.last, ref S[491]), ref S[492])) / Lib.Max(J.N(dt_192), 0.001d)));
_ = J.Set(P_196, N.vz, ref S[497], ((J.Zn(p_197, ref S[494]) - J.Zn(J.Get(self, N.last, ref S[495]), ref S[496])) / Lib.Max(J.N(dt_192), 0.001d)));
_ = J.Set(P_196, N.x, ref S[499], J.X(p_197, ref S[498]));
_ = J.Set(P_196, N.z, ref S[501], J.Z(p_197, ref S[500]));
_ = J.Set(P_196, N.r, ref S[505], (J.T(J.Get(self, N.on, ref S[502])) ? 0.01d : (J.N(J.Get(J.Get(self, N.K, ref S[503]), N.w, ref S[504])) * 0.8d)));
double top_198 = (J.N(J.Get(self, N.roofY, ref S[506])) - (J.N(J.Get(J.Get(self, N.K, ref S[507]), N.roof, ref S[508])) * 0.35d));
_ = J.Set(P_196, N.vy, ref S[510], ((top_198 - J.N(J.Get(P_196, N.top, ref S[509]))) / Lib.Max(J.N(dt_192), 0.001d)));
_ = J.Set(P_196, N.top, ref S[511], top_198);
_ = J.Set(P_196, N.bottom, ref S[512], (top_198 - 0.6d));
_ = J.M(J.Get(self, N.last, ref S[513]), N.copy, ref S[514], p_197);
_ = (J.T(out Val t32, J.Get(self, N.col, ref S[515])) ? t32 : (Val)J.Set(self, N.col, ref S[520], J.Last(J.M(M_world.colliders_154, N.push, ref S[517], J.Set(self, N.col, ref S[518], J.O(L6, 0d, 0d, 0d, 0d, 0d, self))), J.Get(self, N.col, ref S[519]))));
_ = J.Set(J.Get(self, N.col, ref S[523]), N.x, ref S[524], J.X(p_197, ref S[522]));
_ = J.Set(J.Get(self, N.col, ref S[527]), N.z, ref S[528], J.Z(p_197, ref S[526]));
_ = J.Set(J.Get(self, N.col, ref S[535]), N.r, ref S[536], (J.T(J.Get(self, N.on, ref S[530])) ? 0.01d : (Lib.Min(J.N(J.Get(J.Get(self, N.K, ref S[531]), N.w, ref S[532])), J.N(J.Get(J.Get(self, N.K, ref S[533]), N.d, ref S[534]))) + 0.3d)));
_ = J.Set(J.Get(self, N.col, ref S[540]), N.bottom, ref S[541], (J.N(J.Add(J.Y(p_197, ref S[538]), J.Get(self, N.floor, ref S[539]))) - 0.4d));
_ = J.Set(J.Get(self, N.col, ref S[546]), N.top, ref S[547], (J.N(J.Get(self, N.roofY, ref S[543])) - (J.N(J.Get(J.Get(self, N.K, ref S[544]), N.roof, ref S[545])) * 0.6d)));
if ((J.T(J.Get(self, N.on, ref S[548])) || (Math.Abs(J.N(J.Get(self, N.sp, ref S[550]))) > 0.1d))) { _ = J.Set(J.Get(self, N.col, ref S[552]), N.r, ref S[553], 0.01d);
}
_ = J.M(J.Get(J.Get(J.Get(self, N.shape, ref S[554]), N.wm, ref S[555]), N.color, ref S[556]), N.lerp, ref S[557], J.M(v2c_27, N.set, ref S[558], (J.T(J.Get(self, N.lit, ref S[559])) ? 16765056d : 1842218d)), Lib.Min(1d, (J.N(dt_192) * 3d)));
_ = J.M(J.Get(J.Get(self, N.glow, ref S[560]), N.scale, ref S[561]), N.setScalar, ref S[562], (J.T(J.Get(self, N.lit, ref S[563])) ? 7d : 0.01d));
if ((J.T(J.Get(self, N.lit, ref S[564])) && (Lib.Random() < (J.N(dt_192) * 5d)))) { _ = J.M(self, N.chimney, ref S[565], a_16);
_ = M_fx.spawn_19(a_16, J.O(L7, 0.4d, 2.4d, 0.3d), J.O(L8, 10131620d, 1.8d, 0.9d));
}
{ double i_200 = (J.Len(J.Get(self, N.balls, ref S[566])) - 1d);
for (; (i_200 >= 0d); i_200--) { { Val q_201 = J.At(J.Get(self, N.balls, ref S[567]), i_200);
_ = J.Set(q_201, N.t, ref S[569], J.Add(J.Get(q_201, N.t, ref S[568]), dt_192));
_ = J.Set(J.Tmp(out Val t39, J.Get(q_201, N.d, ref S[570])), N.y, ref S[572], (J.Yn(t39, ref S[571]) - (22d * J.N(dt_192))));
_ = J.M(J.Get(q_201, N.p, ref S[573]), N.addScaledVector, ref S[574], J.Get(q_201, N.d, ref S[575]), dt_192);
_ = J.M(J.Get(J.Get(q_201, N.s, ref S[576]), N.position, ref S[577]), N.copy, ref S[578], J.Get(q_201, N.p, ref S[579]));
if ((Lib.Random() < (J.N(dt_192) * 60d))) { _ = M_fx.spawn_19(J.Get(q_201, N.p, ref S[580]), J.O(L7, 0d, 1d, 0d), J.O(L8, 16742944d, 0.4d, 0.7d));
}
double gy_202 = M_world.groundAt_144(J.Xn(J.Get(q_201, N.p, ref S[581]), ref S[582]), J.Zn(J.Get(q_201, N.p, ref S[583]), ref S[584]), (J.Yn(J.Get(q_201, N.p, ref S[585]), ref S[586]) + 3d));
if ((((J.N(J.Get(q_201, N.t, ref S[588])) > 4d) || (J.Yn(J.Get(q_201, N.p, ref S[591]), ref S[592]) < (gy_202 + 0.4d))) || J.T((J.Is1(out Val t40, J.Get(self, N.land, ref S[593])) && J.NN(out Val t41, J.Get(t40, N.ballHit, ref S[594])) ? J.CS(t41, t40, J.Get(q_201, N.p, ref S[595])) : default(Val))))) { _ = J.M(self, N.boom, ref S[596], J.Get(q_201, N.p, ref S[597]));
_ = J.M(J.Get(G_193, N.scene, ref S[598]), N.remove, ref S[599], J.Get(q_201, N.s, ref S[600]));
_ = J.M(J.Get(self, N.balls, ref S[601]), N.splice, ref S[602], i_200, 1d);
}
} } }
return default(Val);
}
public static double wrap_20(double x_28) => Lib.Atan2(Lib.Sin(x_28), Lib.Cos(x_28));
public static Val rng_21(double s_29) => J.F0((_17) => (Val)(((s_29 = ((s_29 * 16807d) % 2147483647d)) / 2147483647d)));
public static Val houseShape_24(Val k_30, Val mat_31, double seed_32) { Val K_33 = default(Val);
Val s_38 = default(Val);
Val o_40 = default(Val);
double beam_42 = default(double);
Val g_52 = default(Val);
Val tim_56 = default(Val);
Val shin_57 = default(Val);
Val bt_58 = default(Val);
K_33 = J.GetK(KINDS_23, k_30);
Val t42 = K_33;
Val w_34 = J.Get(t42, N.w, ref S[603]);
Val d_35 = J.Get(t42, N.d, ref S[604]);
Val h_36 = J.Get(t42, N.h, ref S[605]);
Val roof_37 = J.Get(t42, N.roof, ref S[606]);
s_38 = J.New((Val)M_beasts.Sculpt_13);
Val R_39 = rng_21(((seed_32 * 991d) + 7d));
o_40 = (Val)new Three.Color();
Val box_41(Val x_61, Val y_62, Val z_63, double sx_64, Val sy_65, double sz_66, Val col_67, Val e_68) => J.M(s_38, N.add, ref S[607], (Val)new Three.BoxGeometry(sx_64, sy_65, sz_66, 1d, 1d, 1d), col_67, J.A(x_61, y_62, z_63), (J.T(out Val t43, e_68) ? t43 : J.A(0d, 0d, 0d)));
beam_42 = 5913638d;
_ = J.M(s_38, N.add, ref S[608], (Val)new Three.BoxGeometry((J.N(w_34) * 2d), h_36, (J.N(d_35) * 2d), 6d, 6d, 6d), J.F1((_20, q_69) => J.M(J.M(o_40, N.set, ref S[609], J.Get(K_33, N.wall, ref S[610])), N.multiplyScalar, ref S[611], (0.86d + ((0.14d * Lib.Sin(((J.Xn(q_69, ref S[612]) * 4d) + (J.Yn(q_69, ref S[613]) * 3d)))) * Lib.Sin((J.Zn(q_69, ref S[614]) * 4d)))))), J.A(0d, (J.N(h_36) / 2d), 0d));
_ = box_41((Val)(0d), (Val)((-0.12d)), (Val)(0d), ((J.N(w_34) * 2d) + 0.5d), (Val)(0.36d), ((J.N(d_35) * 2d) + 0.5d), (Val)(6965808d), default(Val));
{ Arr t44 = (kept149 ??= J.It(J.A((-1d), 1d))); for (int it44 = 0; it44 < t44.n; it44++) { Val e_70 = t44.a[it44];
{ { Arr t45 = (kept150 ??= J.It(J.A((-1d), 1d))); for (int it45 = 0; it45 < t45.n; it45++) { Val f_71 = t45.a[it45];
{ _ = box_41((Val)((J.N(e_70) * J.N(w_34))), (Val)((J.N(h_36) / 2d)), (Val)((J.N(f_71) * J.N(d_35))), 0.34d, J.Add(h_36, (Val)(0.1d)), 0.34d, (Val)(beam_42), default(Val));
} } }
} } }
{ Arr t46 = (kept151 ??= J.It(J.A((-1d), 1d))); for (int it46 = 0; it46 < t46.n; it46++) { Val f_72 = t46.a[it46];
{ _ = box_41((Val)(0d), h_36, (Val)((J.N(f_72) * J.N(d_35))), ((J.N(w_34) * 2d) + 0.3d), (Val)(0.3d), 0.3d, (Val)(beam_42), default(Val));
_ = box_41((Val)((J.N(f_72) * J.N(w_34))), h_36, (Val)(0d), 0.3d, (Val)(0.3d), ((J.N(d_35) * 2d) + 0.3d), (Val)(beam_42), default(Val));
_ = box_41((Val)((J.N(f_72) * J.N(J.Add(w_34, (Val)(0.02d))))), (Val)((J.N(h_36) / 2d)), (Val)(0d), 0.12d, (Val)((J.N(h_36) * 1.05d)), 0.2d, (Val)(beam_42), J.A((0.6d * J.N(f_72)), 0d, 0d));
} } }
Val gable_43 = (Val)new Three.Shape();
_ = J.M(gable_43, N.moveTo, ref S[615], (-J.N(w_34)), 0d);
_ = J.M(gable_43, N.lineTo, ref S[616], w_34, 0d);
_ = J.M(gable_43, N.lineTo, ref S[617], 0d, roof_37);
Val gg_44 = (Val)new Three.ExtrudeGeometry(gable_43, J.O(L9, ((J.N(d_35) * 2d) - 0.1d), false));
_ = J.M(s_38, N.add, ref S[618], gg_44, J.M((Val)new Three.Color(J.Get(K_33, N.wall, ref S[619])), N.multiplyScalar, ref S[620], 0.9d), J.A(0d, h_36, ((-J.N(d_35)) + 0.05d)));
double L_45 = (Lib.Hypot(J.N(w_34), J.N(roof_37)) + 0.75d);
double an_46 = Lib.Atan2(J.N(roof_37), J.N(w_34));
double rows_47 = Lib.Round((L_45 / 0.42d));
{ Arr t47 = (kept152 ??= J.It(J.A((-1d), 1d))); for (int it47 = 0; it47 < t47.n; it47++) { Val e_73 = t47.a[it47];
{ { double i_74 = 0d;
for (; (i_74 < rows_47); i_74++) { { double q_75 = ((i_74 + 0.5d) / rows_47);
double x_76 = ((J.N(e_73) * J.N(J.Add(w_34, (Val)(0.62d)))) * (1d - q_75));
double y_77 = ((J.N(h_36) - 0.55d) + (J.N(J.Add(roof_37, (Val)(0.72d))) * q_75));
double n_78 = (Lib.Round(((J.N(d_35) * 2d) / 0.75d)) + 1d);
{ double j_79 = 0d;
for (; (j_79 < n_78); j_79++) { { double z_80 = (((-J.N(d_35)) - 0.35d) + (((j_79 + (J.T((i_74 % 2d)) ? 0.5d : 0d)) * ((J.N(d_35) * 2d) + 0.7d)) / n_78));
if ((z_80 < J.N(J.Add(d_35, (Val)(0.4d))))) { _ = J.M(s_38, N.add, ref S[621], (Val)new Three.BoxGeometry(0.56d, 0.13d, ((((J.N(d_35) * 2d) + 0.7d) / n_78) - 0.05d)), J.M(J.M(J.M(o_40, N.set, ref S[622], J.Get(K_33, N.tile, ref S[623])), N.multiplyScalar, ref S[624], (0.75d + (J.N(J.C(R_39)) * 0.42d))), N.clone, ref S[625]), J.A(x_76, (y_77 + 0.09d), (z_80 + 0.18d)), J.A(0d, 0d, (((-J.N(e_73)) * an_46) + ((J.N(J.C(R_39)) - 0.5d) * 0.08d))));
}
} } }
} } }
} } }
_ = J.M(s_38, N.add, ref S[626], M_beasts.tube_10(J.A(J.A(0d, J.Add(J.Add(h_36, roof_37), (Val)(0.12d)), ((-J.N(d_35)) - 0.5d)), J.A(0d, J.Add(J.Add(h_36, roof_37), (Val)(0.02d)), 0d), J.A(0d, J.Add(J.Add(h_36, roof_37), (Val)(0.12d)), J.Add(d_35, (Val)(0.5d)))), J.A(0.2d, 0.2d, 0.2d), 8d, 10d, default(Val)), J.M(J.M(J.M(o_40, N.set, ref S[627], J.Get(K_33, N.tile, ref S[628])), N.multiplyScalar, ref S[629], 0.7d), N.clone, ref S[630]));
double cx_48 = (J.N(w_34) * 0.52d);
double cz_49 = ((-J.N(d_35)) * 0.45d);
Val cy_50 = J.Add(J.Add(h_36, roof_37), (Val)(0.9d));
_ = box_41((Val)(cx_48), (Val)((J.N(cy_50) - 1.2d)), (Val)(cz_49), 0.9d, (Val)(2.9d), 0.9d, (Val)(10123880d), default(Val));
{ double i_81 = 0d;
for (; (i_81 < 9d); i_81++) { { _ = box_41((Val)((cx_48 + (((i_81 % 2d) - 0.5d) * 0.46d))), (Val)(((J.N(cy_50) - 0.7d) + ((double)(J.I(i_81) >> (J.I(1d) & 31)) * 0.28d))), (Val)((cz_49 + (J.T((i_81 % 3d)) ? 0.46d : (-0.46d)))), 0.34d, (Val)(0.2d), 0.06d, (Val)(8018506d), default(Val));
} } }
_ = box_41((Val)(cx_48), J.Add(cy_50, (Val)(0.25d)), (Val)(cz_49), 1.15d, (Val)(0.22d), 1.15d, (Val)(8018506d), default(Val));
_ = J.M(s_38, N.add, ref S[631], (Val)new Three.CylinderGeometry(0.24d, 0.3d, 0.6d, 12d), 12084282d, J.A(cx_48, J.Add(cy_50, (Val)(0.6d)), cz_49));
_ = box_41((Val)(0d), (Val)(1.1d), J.Add(d_35, (Val)(0.06d)), 1.25d, (Val)(2.2d), 0.16d, J.Get(K_33, N.door, ref S[632]), default(Val));
_ = box_41((Val)(0d), (Val)(2.3d), J.Add(d_35, (Val)(0.1d)), 1.6d, (Val)(0.2d), 0.26d, (Val)(beam_42), default(Val));
{ Arr t48 = (kept153 ??= J.It(J.A((-1d), 1d))); for (int it48 = 0; it48 < t48.n; it48++) { Val e_82 = t48.a[it48];
{ _ = box_41((Val)((J.N(e_82) * 0.75d)), (Val)(1.1d), J.Add(d_35, (Val)(0.1d)), 0.2d, (Val)(2.3d), 0.24d, (Val)(beam_42), default(Val));
} } }
_ = J.M(s_38, N.add, ref S[633], M_beasts.egg_8(0.09d, 0.09d, 0.09d, Val.Null, 10d, default(Val)), 15253584d, J.A(0.42d, 1.1d, J.Add(d_35, (Val)(0.2d))));
_ = J.M(s_38, N.add, ref S[634], (Val)new Three.TorusGeometry(0.16d, 0.04d, 7d, 16d), 15253584d, J.A(0d, 1.6d, J.Add(d_35, (Val)(0.2d))));
_ = box_41((Val)(0d), (Val)((-0.2d)), J.Add(d_35, (Val)(0.55d)), 1.6d, (Val)(0.22d), 0.8d, (Val)(11051152d), default(Val));
Val win_51 = J.A();
{ Arr t49 = J.It((Val)J.A0().Add(J.A(((-J.N(w_34)) * 0.62d), (J.N(h_36) * 0.55d), J.Add(d_35, (Val)(0.05d)), 0d)).Add(J.A((J.N(w_34) * 0.62d), (J.N(h_36) * 0.55d), J.Add(d_35, (Val)(0.05d)), 0d)).Add(J.A(J.Add(w_34, (Val)(0.05d)), (J.N(h_36) * 0.55d), (J.N(d_35) * 0.35d), 1d)).Add(J.A(((-J.N(w_34)) - 0.05d), (J.N(h_36) * 0.55d), (J.N(d_35) * 0.35d), 1d)).Add(J.A(J.Add(w_34, (Val)(0.05d)), (J.N(h_36) * 0.55d), ((-J.N(d_35)) * 0.5d), 1d)).Add(J.A(((-J.N(w_34)) - 0.05d), (J.N(h_36) * 0.55d), ((-J.N(d_35)) * 0.5d), 1d)).Add(J.A(0d, (J.N(h_36) * 0.55d), ((-J.N(d_35)) - 0.05d), 0d)).Add(J.A(0d, J.Add(h_36, (Val)((J.N(roof_37) * 0.4d))), J.Add(d_35, (Val)(0.03d)), 0d)).AddAll(((J.N(h_36) > 5d) ? J.A(J.A(((-J.N(w_34)) * 0.5d), 4.3d, J.Add(d_35, (Val)(0.05d)), 0d), J.A((J.N(w_34) * 0.5d), 4.3d, J.Add(d_35, (Val)(0.05d)), 0d)) : J.A()))); for (int it49 = 0; it49 < t49.n; it49++) { Val x_83 = J.At(t49.a[it49], 0d);
Val y_84 = J.At(t49.a[it49], 1d);
Val z_85 = J.At(t49.a[it49], 2d);
Val r_86 = J.At(t49.a[it49], 3d);
{ double sz_87 = (J.Gt(y_84, h_36) ? 0.6d : Lib.Min(0.95d, (J.N(w_34) * 0.5d)));
if ((((((!J.Eq(k_30, (Val)("wide")) && (J.N(w_34) < 2d)) && J.Gt(z_85, d_35)) && (J.N(y_84) < 2.4d)) && (Math.Abs(J.N(x_83)) > 0.1d)) && (Math.Abs(J.N(x_83)) < 1.2d))) { continue;
}
_ = J.M(win_51, N.push, ref S[635], J.A(x_83, y_84, z_85, r_86, sz_87));
Val g_88(double dx_89, double dy_90, double sx_91, double sy_92) => (J.T(r_86) ? box_41(x_83, J.Add(y_84, (Val)(dy_90)), J.Add(z_85, (Val)(dx_89)), 0.16d, (Val)(sy_92), sx_91, (Val)(beam_42), default(Val)) : box_41(J.Add(x_83, (Val)(dx_89)), J.Add(y_84, (Val)(dy_90)), z_85, sx_91, (Val)(sy_92), 0.16d, (Val)(beam_42), default(Val)));
_ = g_88(0d, ((sz_87 / 2d) + 0.06d), (sz_87 + 0.28d), 0.14d);
_ = g_88(0d, (((-sz_87) / 2d) - 0.08d), (sz_87 + 0.4d), 0.18d);
_ = g_88((((-sz_87) / 2d) - 0.06d), 0d, 0.12d, sz_87);
_ = g_88(((sz_87 / 2d) + 0.06d), 0d, 0.12d, sz_87);
_ = g_88(0d, 0d, 0.07d, sz_87);
_ = g_88(0d, 0d, sz_87, 0.07d);
} } }
g_52 = (Val)new Three.Group();
Val body_53 = (Val)new Three.Group();
_ = J.M(g_52, N.add, ref S[636], body_53);
_ = J.M(s_38, N.mesh, ref S[637], mat_31, body_53);
Val wm_54 = (Val)new Three.MeshBasicMaterial(J.O(L10, 1842218d));
Val ws_55 = J.New((Val)M_beasts.Sculpt_13);
{ Arr t50 = J.It(win_51); for (int it50 = 0; it50 < t50.n; it50++) { Val x_93 = J.At(t50.a[it50], 0d);
Val y_94 = J.At(t50.a[it50], 1d);
Val z_95 = J.At(t50.a[it50], 2d);
Val r_96 = J.At(t50.a[it50], 3d);
Val sz_97 = J.At(t50.a[it50], 4d);
{ _ = J.M(ws_55, N.add, ref S[638], (Val)new Three.BoxGeometry((J.T(r_96) ? (Val)(0.1d) : sz_97), sz_97, (J.T(r_96) ? sz_97 : (Val)(0.1d))), 16777215d, J.A(x_93, y_94, z_95));
} } }
_ = J.Set(J.M(ws_55, N.mesh, ref S[640], wm_54, body_53), N.castShadow, ref S[641], false);
tim_56 = J.New((Val)M_beasts.Sculpt_13);
_ = J.M(tim_56, N.add, ref S[642], M_beasts.tube_10(J.A(J.A(0d, 0d, 0d), J.A(0d, 0.5d, 0d), J.A(0d, 1d, 0d)), J.A(0.3d, 0.25d, 0.27d), 10d, 4d, default(Val)), 8016948d);
shin_57 = J.New((Val)M_beasts.Sculpt_13);
_ = J.M(shin_57, N.add, ref S[643], M_beasts.tube_10(J.A(J.A(0d, 0d, 0d), J.A(0d, 0.5d, 0d), J.A(0d, 1d, 0d)), J.A(0.27d, 0.24d, 0.3d), 10d, 4d, default(Val)), J.F1((_22, q_98) => J.M(o_40, N.set, ref S[644], (J.T((Math.Floor((J.Yn(q_98, ref S[645]) * 14d)) % 2d)) ? J.Gn(K_33, N.sock, ref S[646]) : 16051424d))));
bt_58 = J.New((Val)M_beasts.Sculpt_13);
_ = J.M(bt_58, N.add, ref S[647], M_beasts.egg_8(0.52d, 0.6d, 0.5d, Val.Null, 20d, 2.6d), J.Get(K_33, N.boot, ref S[648]), J.A(0d, 0.55d, 0d));
_ = J.M(bt_58, N.add, ref S[649], M_beasts.egg_8(0.52d, 0.42d, 0.78d, J.F1((_23, q_99) => { _ = J.Set(q_99, N.y, ref S[651], Lib.Max(J.Yn(q_99, ref S[650]), (-0.3d)));
return default(Val);
}), 22d, default(Val)), J.Get(K_33, N.boot, ref S[652]), J.A(0d, 0.32d, 0.42d));
_ = J.M(bt_58, N.add, ref S[653], M_beasts.egg_8(0.58d, 0.12d, 0.98d, Val.Null, 20d, 3d), 3023392d, J.A(0d, 0.06d, 0.3d));
{ double i_100 = 0d;
for (; (i_100 < 3d); i_100++) { { _ = J.M(bt_58, N.add, ref S[654], M_beasts.tube_10(J.A(J.A((-0.24d), (0.62d + (i_100 * 0.13d)), (0.62d - (i_100 * 0.12d))), J.A(0.24d, (0.66d + (i_100 * 0.13d)), (0.62d - (i_100 * 0.12d)))), J.A(0.035d, 0.035d), 5d, 2d, default(Val)), 16050376d);
} } }
Val legs_59 = J.M(J.A(J.A((-1d), 1d, 0d), J.A(1d, 1d, Math.PI), J.A((-1d), (-1d), Math.PI), J.A(1d, (-1d), 0d)), N.map, ref S[655], J.F1((_24, p24_0) => { Val e_101 = J.At(p24_0, 0d);
Val f_102 = J.At(p24_0, 1d);
Val ph_103 = J.At(p24_0, 2d);
return J.O(L11, e_101, f_102, ph_103, J.M(tim_56, N.mesh, ref S[656], mat_31, g_52), J.M(shin_57, N.mesh, ref S[657], mat_31, g_52), J.M(bt_58, N.mesh, ref S[658], mat_31, g_52), 0d); }));
Val smoke_60 = (Val)new Three.Vector3(cx_48, J.Add(cy_50, (Val)(1d)), cz_49);
return J.O(L12, g_52, body_53, legs_59, wm_54, smoke_60, K_33);
}
public static Val between_25(Val m_104, Val p_105, Val q_106, double w_107) { _ = J.M(J.Get(m_104, N.position, ref S[659]), N.copy, ref S[660], p_105);
_ = J.M(a_16, N.subVectors, ref S[661], q_106, p_105);
double l_108 = (J.T(out double t52, J.N(J.M(a_16, N.length, ref S[662]))) ? t52 : 0.001d);
_ = J.M(J.Get(m_104, N.quaternion, ref S[663]), N.setFromUnitVectors, ref S[664], UP_19, J.M(a_16, N.divideScalar, ref S[665], l_108));
_ = J.M(J.Get(m_104, N.scale, ref S[666]), N.set, ref S[667], w_107, l_108, w_107);
return default(Val);
}
}
}
