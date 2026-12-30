// Written by unity/tools/translate from src/boat.js. Do not edit: change the browser game and run the tool again.
#pragma warning disable
using System;
using Unity.IL2CPP.CompilerServices;

namespace Wisp.Js {
[Il2CppSetOption(Option.NullChecks, false), Il2CppSetOption(Option.ArrayBoundsChecks, false)]
public static class M_boat {
static readonly Site[] S = new Site[686];
static readonly Lit L0 = new Lit(N.x, N.z, N.dx, N.dz, N.t, N.a);
static readonly Lit L1 = new Lit(N.bird, N.hull);
static readonly Lit L2 = new Lit(N.x, N.z, N.r, N.top, N.bottom, N.solid, N.vx, N.vy, N.vz);
static readonly Lit L3 = new Lit(N.x, N.y, N.z);
static readonly Lit L4 = new Lit(N.color, N.life, N.size, N.drag);
static readonly Lit L5 = new Lit(N.n, N.color, N.speed, N.life, N.size, N.up);
static readonly Lit L6 = new Lit(N.n, N.color, N.speed, N.life, N.size, N.flat);
static readonly Lit L7 = new Lit(N.html, N.act);
static readonly Lit L8 = new Lit(N.color, N.life, N.size);
static readonly Lit L9 = new Lit(N.x, N.z, N.r, N.top, N.bottom, N.vx, N.vz, N.vy);
static readonly Lit L10 = new Lit(N.tex, N.grain);
static readonly Lit L11 = new Lit(N.vertexColors, N.side);
static readonly Lit L12 = new Lit(N.g, N.sail, N.belly, N.glow);
public static Val v_15;
public static Val v2_16;
public static double ROW_19;
public static double GRAV_20;
public static readonly Cls Sea_21 = new Cls("Sea");
public static readonly Cls Boat_24 = new Cls("Boat");
static Arr kept40;
static Arr kept41;
static Arr kept42;
internal static bool begun;
// As before the first start: nothing of the last one is held on to.
public static void Again() { begun = false; v_15 = default(Val); v2_16 = default(Val); ROW_19 = default(double); GRAV_20 = default(double); }
public static void Init() { if (begun) return; begun = true;
M_shaders.Init();
M_fx.Init();
M_audio.Init();
M_input.Init();
M_beasts.Init();
Main();
}
static Val Main() { Val self = default(Val);
v_15 = (Val)new Three.Vector3();
v2_16 = (Val)new Three.Vector3();
ROW_19 = 10d;
GRAV_20 = 22d;
Sea_21.Setup(default(Val));
Sea_21.ctor = (Fn)J.F5(Sea_21_ctor).o;
Sea_21.Method(N.depth, J.F2(Sea_21_depth));
Sea_21.Method(N.height, J.F2(Sea_21_height));
Sea_21.Method(N.surf, J.F2(Sea_21_surf));
Sea_21.Method(N.swell, J.F4(Sea_21_swell));
Sea_21.Method(N.update, J.F1(Sea_21_update));
Boat_24.Setup(default(Val));
Boat_24.ctor = (Fn)J.F4(Boat_24_ctor).o;
Boat_24.Method(N.board, J.F0(Boat_24_board));
Boat_24.Method(N.leave, J.F1(Boat_24_leave));
Boat_24.Method(N.cast, J.F1(Boat_24_cast));
Boat_24.Method(N.interact, J.F1(Boat_24_interact));
Boat_24.Method(N.open, J.F2(Boat_24_open));
Boat_24.Method(N.move, J.F3(Boat_24_move));
Boat_24.Method(N.swing, J.F3(Boat_24_swing));
Boat_24.Method(N.near, J.F1(Boat_24_near));
Boat_24.Method(N.update, J.F2(Boat_24_update));
return default(Val);
}
public static Val Sea_21_ctor(Val self, Val scene_30, Val c_31, Val R_32, Val bed_33, Val quality_34) { _ = J.Set(self, N.c, ref S[0], c_31);
_ = J.Set(self, N.bed, ref S[1], bed_33);
_ = J.Set(self, N.t, ref S[2], 0d);
_ = J.Set(self, N.sw, ref S[4], J.M(J.A(0d, 1d), N.map, ref S[3], J.F0((_2) => J.O(L0, 0d, 0d, 0d, 1d, 9d, 0d))));
_ = J.Set(self, N.k, ref S[5], 0d);
_ = J.Set(self, N.extra, ref S[6], J.A());
_ = J.Set(self, N.mesh, ref S[7], M_shaders.makeSea_38((J.N(R_32) * 2d), J.GetK(J.A(76d, 112d, 150d), quality_34), R_32, J.F2((_3, x_35, z_36) => (Val)((-J.N(J.C(bed_33, x_35, z_36)))))));
_ = J.M(J.Get(J.Get(self, N.mesh, ref S[8]), N.position, ref S[9]), N.set, ref S[10], J.X(c_31, ref S[11]), J.Y(c_31, ref S[12]), J.Z(c_31, ref S[13]));
_ = J.Set(J.Get(self, N.mesh, ref S[15]), N.renderOrder, ref S[16], 2d);
_ = J.Set(J.Get(J.Get(self, N.mesh, ref S[19]), N.userData, ref S[20]), N.level, ref S[21], "reed");
_ = J.Set(J.Get(J.Get(self, N.mesh, ref S[24]), N.userData, ref S[25]), N.crisp, ref S[26], true);
_ = J.M(scene_30, N.add, ref S[27], J.Get(self, N.mesh, ref S[28]));
return default(Val);
}
public static Val Sea_21_depth(Val self, Val x_37, Val z_38) { return (Val)((-J.N(J.M(self, N.bed, ref S[29], (J.N(x_37) - J.Xn(J.Get(self, N.c, ref S[30]), ref S[31])), (J.N(z_38) - J.Zn(J.Get(self, N.c, ref S[32]), ref S[33]))))));
}
public static Val Sea_21_height(Val self, Val x_39, Val z_40) { double X_41 = (J.N(x_39) - J.Xn(J.Get(self, N.c, ref S[34]), ref S[35]));
double Z_42 = (J.N(z_40) - J.Zn(J.Get(self, N.c, ref S[36]), ref S[37]));
double e_43 = sst_18(0d, 5d, (Val)((-J.N(J.M(self, N.bed, ref S[38], X_41, Z_42)))));
double h_44 = 0d;
{ Arr t4 = J.It(M_shaders.WAVES_37); for (int it4 = 0; it4 < t4.n; it4++) { Val kx_45 = J.At(t4.a[it4], 0d);
Val kz_46 = J.At(t4.a[it4], 1d);
Val w_47 = J.At(t4.a[it4], 2d);
Val a_48 = J.At(t4.a[it4], 3d);
{ _ = (h_44 += (J.N(a_48) * Lib.Sin((((X_41 * J.N(kx_45)) + (Z_42 * J.N(kz_46))) - (J.N(J.Get(self, N.t, ref S[39])) * J.N(w_47))))));
} } }
{ Arr t5 = J.It(J.Get(self, N.sw, ref S[40])); for (int it5 = 0; it5 < t5.n; it5++) { Val s_49 = t5.a[it5];
{ if ((J.N(J.Get(s_49, N.a, ref S[42])) > 0.01d)) { double dx_50 = (X_41 - J.Xn(s_49, ref S[43]));
double dz_51 = (Z_42 - J.Zn(s_49, ref S[44]));
double u_52 = ((dx_50 * J.N(J.Get(s_49, N.dx, ref S[45]))) + (dz_51 * J.N(J.Get(s_49, N.dz, ref S[46]))));
double c_53 = ((dx_50 * J.N(J.Get(s_49, N.dz, ref S[47]))) - (dz_51 * J.N(J.Get(s_49, N.dx, ref S[48]))));
_ = (h_44 += (J.N(J.Get(s_49, N.a, ref S[49])) * Math.Exp(((((-u_52) * u_52) / 22d) - ((c_53 * c_53) / 150d)))));
}
} } }
return (Val)((J.Yn(J.Get(self, N.c, ref S[50]), ref S[51]) + (h_44 * e_43)));
}
public static Val Sea_21_surf(Val self, Val x_54, Val z_55) { Val y_56 = J.M(self, N.height, ref S[52], x_54, z_55);
{ Arr t6 = J.It(J.Get(self, N.extra, ref S[53])); for (int it6 = 0; it6 < t6.n; it6++) { Val f_57 = t6.a[it6];
{ Val q_58 = J.C(f_57, x_54, z_55);
if (J.Gt(q_58, y_56)) { _ = (y_56 = q_58);
}
} } }
return y_56;
}
public static Val Sea_21_swell(Val self, Val x_59, Val z_60, Val dx_61, Val dz_62) { Val s_63 = J.At(J.Get(self, N.sw, ref S[54]), J.Set(self, N.k, ref S[56], (1d - J.N(J.Get(self, N.k, ref S[55])))));
_ = Lib.Object_assign(s_63, J.O(L0, (J.N(x_59) - J.Xn(J.Get(self, N.c, ref S[57]), ref S[58])), (J.N(z_60) - J.Zn(J.Get(self, N.c, ref S[59]), ref S[60])), dx_61, dz_62, 0d, 0d));
return default(Val);
}
public static Val Sea_21_update(Val self, Val dt_64) { Val u_65 = default(Val);
_ = J.Set(self, N.t, ref S[62], J.Add(J.Get(self, N.t, ref S[61]), dt_64));
u_65 = J.Get(J.Get(J.Get(self, N.mesh, ref S[63]), N.material, ref S[64]), N.uniforms, ref S[65]);
_ = J.Set(J.Get(u_65, N.uSeaT, ref S[68]), N.value, ref S[69], J.Get(self, N.t, ref S[67]));
_ = J.M(J.Get(self, N.sw, ref S[70]), N.forEach, ref S[71], J.F2((_9, s_66, i_67) => { _ = J.Set(s_66, N.t, ref S[73], J.Add(J.Get(s_66, N.t, ref S[72]), dt_64));
_ = J.Set(s_66, N.a, ref S[76], ((4d * sst_18(0d, 0.55d, J.Get(s_66, N.t, ref S[74]))) * (1d - sst_18(2.6d, 4.6d, J.Get(s_66, N.t, ref S[75])))));
_ = J.Set(s_66, N.x, ref S[79], (J.Xn(s_66, ref S[77]) + ((J.N(J.Get(s_66, N.dx, ref S[78])) * 21d) * J.N(dt_64))));
_ = J.Set(s_66, N.z, ref S[82], (J.Zn(s_66, ref S[80]) + ((J.N(J.Get(s_66, N.dz, ref S[81])) * 21d) * J.N(dt_64))));
_ = J.M(J.GetK(J.Get(J.Get(u_65, N.uSw, ref S[83]), N.value, ref S[84]), i_67), N.set, ref S[85], J.X(s_66, ref S[86]), J.Z(s_66, ref S[87]), J.Get(s_66, N.dx, ref S[88]), J.Get(s_66, N.dz, ref S[89]));
_ = J.M(J.Get(J.Get(u_65, N.uSa, ref S[90]), N.value, ref S[91]), N.setComponent, ref S[92], i_67, J.Get(s_66, N.a, ref S[93]));
return default(Val);
}));
return default(Val);
}
public static Val Boat_24_ctor(Val self, Val G_147, Val sea_148, Val home_149, Val yaw_150) { _ = J.Set(self, N.G, ref S[94], G_147);
_ = J.Set(self, N.sea, ref S[95], sea_148);
_ = J.Set(self, N.pos, ref S[97], J.M(home_149, N.clone, ref S[96]));
_ = J.Set(self, N.home, ref S[99], J.M(home_149, N.clone, ref S[98]));
_ = J.Set(self, N.yaw, ref S[100], yaw_150);
_ = J.Set(self, N.homeYaw, ref S[101], yaw_150);
_ = J.Set(self, N.sp, ref S[102], 0d);
_ = J.Set(self, N.vy, ref S[103], 0d);
_ = J.Set(self, N.puff, ref S[104], 0d);
_ = J.Set(self, N.on, ref S[105], false);
_ = J.Set(self, N.off, ref S[106], 0d);
_ = J.Set(self, N.t, ref S[107], 0d);
_ = J.Set(self, N.airT, ref S[108], 0d);
_ = J.Set(self, N.air, ref S[109], false);
_ = J.Set(self, N.airs, ref S[110], 0d);
_ = J.Set(self, N.locked, ref S[111], false);
_ = J.Set(self, N.rocks, ref S[112], J.A());
_ = J.Set(self, N.shape, ref S[113], boatShape_22(J.O(L1, 1d, 3111552d)));
_ = J.Set(J.Get(J.Get(J.Get(self, N.shape, ref S[117]), N.g, ref S[118]), N.userData, ref S[119]), N.level, ref S[120], "reed");
_ = J.M(J.Get(G_147, N.scene, ref S[121]), N.add, ref S[122], J.Get(J.Get(self, N.shape, ref S[123]), N.g, ref S[124]));
_ = J.Set(self, N.pf, ref S[129], J.O(L2, J.X(home_149, ref S[125]), J.Z(home_149, ref S[126]), 1.5d, (J.Yn(home_149, ref S[127]) + 0.3d), (J.Yn(home_149, ref S[128]) - 0.4d), true, 0d, 0d, 0d));
_ = J.M(J.Get(G_147, N.platforms, ref S[130]), N.push, ref S[131], J.Get(self, N.pf, ref S[132]));
return default(Val);
}
public static Val Boat_24_board(Val self) { Val G_151 = J.Get(self, N.G, ref S[133]);
Val pl_152 = J.Get(G_151, N.player, ref S[134]);
_ = J.Set(self, N.on, ref S[135], true);
_ = J.Set(self, N.going, ref S[136], Val.Null);
_ = J.Set(G_151, N.hang, ref S[137], self);
_ = J.M(J.Get(pl_152, N.vel, ref S[138]), N.set, ref S[139], 0d, 0d, 0d);
_ = J.Set(self, N.seat, ref S[140], Val.Null);
_ = J.Set(G_151, N.camOut, ref S[141], 5d);
_ = M_audio.sfx_20((Val)("land"), default(Val));
_ = J.Set(self, N.vy, ref S[142], (-2d));
if (!J.T(J.Get(J.Get(J.Get(G_151, N.state, ref S[143]), N.seen, ref S[144]), N.boat, ref S[145]))) { _ = J.Set(J.Get(J.Get(G_151, N.state, ref S[148]), N.seen, ref S[149]), N.boat, ref S[150], 1d);
_ = J.M(J.Get(G_151, N.ui, ref S[151]), N.hint, ref S[152], "A gust fills the sail. Tide throws up a wave. <span class=\"btn a\">A</span> jumps, best off a crest. <span class=\"btn\">B</span> hops off.", 12d);
}
return default(Val);
}
public static Val Boat_24_leave(Val self, Val p12_0) { Val hop_153 = J.Def(p12_0) ? p12_0 : (Val)(true);
Val G_154 = J.Get(self, N.G, ref S[153]);
Val pl_155 = J.Get(G_154, N.player, ref S[154]);
_ = J.Set(self, N.on, ref S[155], false);
_ = J.Set(self, N.off, ref S[156], 0.7d);
if (J.Eq(J.Get(G_154, N.hang, ref S[157]), self)) { _ = J.Set(G_154, N.hang, ref S[158], Val.Null);
}
_ = J.Set(G_154, N.camOut, ref S[159], 0d);
if (J.T(hop_153)) { double f_156 = (0.45d * J.N(J.Get(self, N.sp, ref S[160])));
_ = J.M(J.Get(pl_155, N.vel, ref S[161]), N.set, ref S[162], (Lib.Sin(J.Gn(self, N.yaw, ref S[163])) * f_156), 12.5d, (Lib.Cos(J.Gn(self, N.yaw, ref S[164])) * f_156));
_ = J.Set(pl_155, N.grounded, ref S[165], false);
_ = J.Set(pl_155, N.standingOn, ref S[166], Val.Null);
_ = J.Set(pl_155, N.launched, ref S[167], true);
_ = J.Set(pl_155, N.jumpsUsed, ref S[168], 0d);
_ = J.Set(pl_155, N.airDodged, ref S[169], false);
_ = J.Set(pl_155, N.airDodges, ref S[170], 0d);
_ = J.Set(pl_155, N.gustJumped, ref S[171], false);
_ = J.M(pl_155, N.play, ref S[172], "Jump_Start", 0.05d, true, 1.6d);
_ = J.Set(pl_155, N.lockT, ref S[173], 0.16d);
_ = M_audio.sfx_20((Val)("jump"), default(Val));
}
return default(Val);
}
public static Val Boat_24_cast(Val self, Val kind_157) { if ((!J.T(J.Get(self, N.on, ref S[174])) || J.T(J.Get(self, N.locked, ref S[175])))) { return (J.T(out Val t10, J.Get(self, N.on, ref S[176])) ? J.Get(self, N.locked, ref S[177]) : t10);
}
double s_158 = Lib.Sin(J.Gn(self, N.yaw, ref S[178]));
double c_159 = Lib.Cos(J.Gn(self, N.yaw, ref S[179]));
Val p_160 = J.Get(self, N.pos, ref S[180]);
if (J.Eq(kind_157, (Val)("gale"))) { _ = J.Set(self, N.puff, ref S[181], 1d);
_ = M_audio.sfx_20((Val)("gust"), default(Val));
_ = M_input.rumble_8(0.4d, 0.25d, 140d);
{ double i_161 = 0d;
for (; (i_161 < 26d); i_161++) { { _ = M_fx.spawn_19(J.M(v_15, N.set, ref S[182], ((J.Xn(p_160, ref S[183]) - (s_158 * 5d)) + ((Lib.Random() - 0.5d) * 5d)), ((J.Yn(p_160, ref S[184]) + 0.5d) + (Lib.Random() * 4d)), ((J.Zn(p_160, ref S[185]) - (c_159 * 5d)) + ((Lib.Random() - 0.5d) * 5d))), J.O(L3, (s_158 * 28d), 0d, (c_159 * 28d)), J.O(L4, 14218495d, 0.5d, 0.45d, 1.2d));
} } }
return (Val)(true);
}
if (J.Eq(kind_157, (Val)("tide"))) { _ = J.M(J.Get(self, N.sea, ref S[186]), N.swell, ref S[187], (J.Xn(p_160, ref S[188]) - (s_158 * 2d)), (J.Zn(p_160, ref S[189]) - (c_159 * 2d)), s_158, c_159);
_ = J.Set(self, N.puff, ref S[191], Lib.Max(J.N(J.Get(self, N.puff, ref S[190])), 0.8d));
_ = M_audio.sfx_20((Val)("tide"), default(Val));
_ = M_audio.sfx_20((Val)("splash"), default(Val));
_ = M_input.rumble_8(0.5d, 0.3d, 200d);
_ = M_fx.burst_22(J.M(v_15, N.copy, ref S[192], p_160), J.O(L5, 40d, 13497087d, 7d, 0.8d, 0.6d, 4d));
return (Val)(true);
}
if (J.Eq(kind_157, (Val)("terra"))) { _ = J.Set(self, N.drift, ref S[193], 0.7d);
_ = M_audio.sfx_20((Val)("terra"), default(Val));
_ = M_fx.burst_22(J.M(v_15, N.copy, ref S[194], p_160), J.O(L6, 26d, 13497087d, 6d, 0.6d, 0.5d, true));
return (Val)(true);
}
return (Val)(false);
}
public static Val Boat_24_interact(Val self, Val p_162) { if ((J.T(J.Get(self, N.on, ref S[195])) || (J.N(J.Get(self, N.off, ref S[197])) > 0d))) { return Val.Null;
}
if (((Lib.Hypot((J.Xn(p_162, ref S[204]) - J.Xn(J.Get(self, N.pos, ref S[205]), ref S[206])), (J.Zn(p_162, ref S[207]) - J.Zn(J.Get(self, N.pos, ref S[208]), ref S[209]))) < 4d) && (Math.Abs((J.Yn(p_162, ref S[213]) - J.Yn(J.Get(self, N.pos, ref S[214]), ref S[215]))) < 3.4d))) { return J.O(L7, "<span class=\"btn x\">X</span> Climb aboard", J.F0((_15) => J.M(self, N.board, ref S[216])));
}
return Val.Null;
}
public static Val Boat_24_open(Val self, Val x_163, Val z_164) { if ((J.N(J.M(J.Get(self, N.sea, ref S[219]), N.depth, ref S[220], x_163, z_164)) < 1.1d)) { return (Val)(false);
}
{ Arr t11 = J.It(J.Get(self, N.rocks, ref S[221])); for (int it11 = 0; it11 < t11.n; it11++) { Val r_165 = t11.a[it11];
{ if ((Lib.Hypot((J.N(x_163) - J.Xn(r_165, ref S[225])), (J.N(z_164) - J.Zn(r_165, ref S[226]))) < (J.Gn(r_165, N.r, ref S[227]) + 1.3d))) { return (Val)(false);
}
} } }
return (Val)(true);
}
public static Val Boat_24_move(Val self, Val dt_166, Val ax_167, Val az_168) { Val p_169 = J.Get(self, N.pos, ref S[228]);
Val G_170 = J.Get(self, N.G, ref S[229]);
double mag_171 = Lib.Min(1d, Lib.Hypot(J.N(ax_167), J.N(az_168)));
_ = J.Set(self, N.puff, ref S[231], Lib.Max(0d, (J.N(J.Get(self, N.puff, ref S[230])) - (J.N(dt_166) * 0.34d))));
_ = J.Set(self, N.drift, ref S[233], Lib.Max(0d, (J.N((J.T(out Val t12, J.Get(self, N.drift, ref S[232])) ? t12 : (Val)(0d))) - J.N(dt_166))));
double lean_172 = 0d;
if ((mag_171 > 0.15d)) { double d_178 = wrap_17((Lib.Atan2(J.N(ax_167), J.N(az_168)) - J.Gn(self, N.yaw, ref S[234])));
double rate_179 = ((J.T(J.Get(self, N.drift, ref S[235])) ? 7d : (J.T(J.Get(self, N.air, ref S[236])) ? 1.5d : 2.5d)) * Lib.Min(1d, (0.55d + (Math.Abs(J.N(J.Get(self, N.sp, ref S[237]))) / 16d))));
double step_180 = Lib.Max(((-rate_179) * J.N(dt_166)), Lib.Min((rate_179 * J.N(dt_166)), d_178));
_ = J.Set(self, N.yaw, ref S[239], wrap_17((J.Gn(self, N.yaw, ref S[238]) + step_180)));
_ = (lean_172 = ((((-step_180) / Lib.Max(J.N(dt_166), 0.001d)) * 0.1d) * Lib.Min(1d, (J.N(J.Get(self, N.sp, ref S[240])) / 10d))));
}
if (!J.T(J.Get(self, N.air, ref S[241]))) { double want_181 = (J.T(J.Get(self, N.locked, ref S[242])) ? 0d : Lib.Max((ROW_19 * mag_171), ((J.N(J.Get(self, N.puff, ref S[244])) > 0.04d) ? (9d + (17d * Math.Pow(J.N(J.Get(self, N.puff, ref S[245])), 0.6d))) : 0d)));
_ = J.Set(self, N.sp, ref S[251], J.Add(J.Get(self, N.sp, ref S[246]), (Val)(((want_181 - J.N(J.Get(self, N.sp, ref S[247]))) * Lib.Min(1d, (J.N(dt_166) * ((want_181 > J.N(J.Get(self, N.sp, ref S[249]))) ? 2.2d : (J.T(J.Get(self, N.drift, ref S[250])) ? 1.6d : 0.8d))))))));
}
double nx_173 = (J.Xn(p_169, ref S[252]) + ((Lib.Sin(J.Gn(self, N.yaw, ref S[253])) * J.N(J.Get(self, N.sp, ref S[254]))) * J.N(dt_166)));
double nz_174 = (J.Zn(p_169, ref S[255]) + ((Lib.Cos(J.Gn(self, N.yaw, ref S[256])) * J.N(J.Get(self, N.sp, ref S[257]))) * J.N(dt_166)));
if (J.T(J.M(self, N.open, ref S[258], nx_173, nz_174))) { _ = J.Set(p_169, N.x, ref S[259], nx_173);
_ = J.Set(p_169, N.z, ref S[260], nz_174);
} else { double hit_182 = Math.Abs(J.N(J.Get(self, N.sp, ref S[261])));
if (J.T(J.M(self, N.open, ref S[262], nx_173, J.Z(p_169, ref S[263])))) { _ = J.Set(p_169, N.x, ref S[264], nx_173);
_ = J.Set(self, N.sp, ref S[266], (J.N(J.Get(self, N.sp, ref S[265])) * (1d - (J.N(dt_166) * 3d))));
} else if (J.T(J.M(self, N.open, ref S[267], J.X(p_169, ref S[268]), nz_174))) { _ = J.Set(p_169, N.z, ref S[269], nz_174);
_ = J.Set(self, N.sp, ref S[271], (J.N(J.Get(self, N.sp, ref S[270])) * (1d - (J.N(dt_166) * 3d))));
} else { _ = J.Set(self, N.sp, ref S[273], (J.N(J.Get(self, N.sp, ref S[272])) * (-0.35d)));
if (!J.T(J.M(self, N.open, ref S[274], J.X(p_169, ref S[275]), J.Z(p_169, ref S[276])))) { double r_183 = ((Lib.Hypot((J.Xn(p_169, ref S[285]) - J.Xn(J.Get(J.Get(self, N.sea, ref S[286]), N.c, ref S[287]), ref S[288])), (J.Zn(p_169, ref S[289]) - J.Zn(J.Get(J.Get(self, N.sea, ref S[290]), N.c, ref S[291]), ref S[292]))) > 120d) ? (-1d) : 1d);
double a_184 = Lib.Atan2((J.Xn(p_169, ref S[293]) - J.Xn(J.Get(J.Get(self, N.sea, ref S[294]), N.c, ref S[295]), ref S[296])), (J.Zn(p_169, ref S[297]) - J.Zn(J.Get(J.Get(self, N.sea, ref S[298]), N.c, ref S[299]), ref S[300])));
Val best_185 = Val.Null;
Val bd_186 = (Val)((-1000000000d));
{ double k_187 = 0d;
for (; (k_187 < 12d); k_187++) { { double b_188 = (a_184 + (((k_187 / 12d) * Math.PI) * 2d));
Val q_189 = J.M(J.Get(self, N.sea, ref S[301]), N.depth, ref S[302], (J.Xn(p_169, ref S[303]) + (Lib.Sin(b_188) * 3d)), (J.Zn(p_169, ref S[304]) + (Lib.Cos(b_188) * 3d)));
if (J.Gt(q_189, bd_186)) { _ = (bd_186 = q_189);
_ = (best_185 = (Val)(b_188));
}
} } }
_ = J.Set(p_169, N.x, ref S[306], (J.Xn(p_169, ref S[305]) + ((Lib.Sin(J.N(best_185)) * J.N(dt_166)) * 9d)));
_ = J.Set(p_169, N.z, ref S[308], (J.Zn(p_169, ref S[307]) + ((Lib.Cos(J.N(best_185)) * J.N(dt_166)) * 9d)));
}
}

if (((hit_182 > 8d) && !J.T(J.Get(self, N.bumpT, ref S[309])))) { _ = J.Set(self, N.bumpT, ref S[310], 0.5d);
_ = M_audio.sfx_20((Val)("thud"), default(Val));
if (J.T(J.Get(self, N.on, ref S[311]))) { _ = M_input.rumble_8(0.6d, 0.3d, 140d);
_ = J.M(G_170, N.shake, ref S[312], 0.25d);
}
}
}
_ = J.Set(self, N.bumpT, ref S[314], Lib.Max(0d, ((J.T(out double t13, J.Gn(self, N.bumpT, ref S[313])) ? t13 : 0d) - J.N(dt_166))));
Val y_175 = J.M(J.Get(self, N.sea, ref S[315]), N.surf, ref S[316], J.X(p_169, ref S[317]), J.Z(p_169, ref S[318]));
double vs_176 = Lib.Max((-14d), Lib.Min(13d, ((J.N(y_175) - J.N((J.NN(out Val t14, J.Get(self, N.ly, ref S[319])) ? t14 : y_175))) / Lib.Max(J.N(dt_166), 0.001d))));
_ = J.Set(self, N.ly, ref S[320], y_175);
Val wasAir_177 = J.Get(self, N.air, ref S[321]);
_ = J.Set(self, N.vy, ref S[323], (J.N(J.Get(self, N.vy, ref S[322])) - (GRAV_20 * J.N(dt_166))));
if ((J.T(J.Get(self, N.jump, ref S[324])) && !J.T(J.Get(self, N.air, ref S[325])))) { _ = J.Set(self, N.vy, ref S[326], ((Lib.Max(0d, vs_176) * 0.9d) + 9.6d));
_ = J.Set(self, N.air, ref S[327], true);
_ = J.Set(self, N.airT, ref S[328], 0d);
_ = M_audio.sfx_20((Val)("jump"), default(Val));
_ = M_fx.burst_22(J.M(v_15, N.copy, ref S[329], p_169), J.O(L6, 20d, 14350079d, 5d, 0.5d, 0.5d, true));
}
_ = J.Set(self, N.jump, ref S[330], false);
_ = J.Set(p_169, N.y, ref S[333], (J.Yn(p_169, ref S[331]) + (J.N(J.Get(self, N.vy, ref S[332])) * J.N(dt_166))));
if (((J.Yn(p_169, ref S[335]) <= J.N(y_175)) || (((!J.T(wasAir_177) && !J.T(J.Get(self, N.air, ref S[336]))) && (J.N(J.Get(self, N.vy, ref S[338])) > ((vs_176 - ((GRAV_20 * J.N(dt_166)) * 1.02d)) - 0.4d))) && ((J.Yn(p_169, ref S[340]) - J.N(y_175)) < 0.25d)))) { if (J.T(wasAir_177)) { bool big_190 = (J.N(J.Get(self, N.airT, ref S[342])) > 0.45d);
_ = M_audio.sfx_20((Val)("splash"), default(Val));
if (big_190) { _ = (J.N(J.Set(self, N.airs, ref S[344], J.Gn(self, N.airs, ref S[343]) + 1d)) - 1d);
if (J.T(J.Get(self, N.on, ref S[345]))) { _ = M_input.rumble_8(0.5d, 0.4d, 130d);
_ = J.Set(self, N.sp, ref S[347], Lib.Min(27d, J.N(J.Add(J.Get(self, N.sp, ref S[346]), (Val)(3d)))));
}
}
_ = M_fx.burst_22(J.M(v_15, N.copy, ref S[348], p_169), J.O(L5, (big_190 ? 60d : 16d), 15006463d, (big_190 ? 10d : 5d), 0.8d, 0.6d, (big_190 ? 5d : 1d)));
}
_ = J.Set(p_169, N.y, ref S[349], y_175);
_ = J.Set(self, N.vy, ref S[350], vs_176);
_ = J.Set(self, N.air, ref S[351], false);
_ = J.Set(self, N.airT, ref S[352], 0d);
} else { _ = J.Set(self, N.air, ref S[353], true);
_ = J.Set(self, N.airT, ref S[355], J.Add(J.Get(self, N.airT, ref S[354]), dt_166));
}
return (Val)(lean_172);
}
public static Val Boat_24_swing(Val self, Val dt_191, Val input_192, Val cam_193) { Val G_194 = J.Get(self, N.G, ref S[356]);
Val pl_195 = J.Get(G_194, N.player, ref S[357]);
if ((!J.T(J.Get(self, N.on, ref S[358])) || (J.T(J.Get(self, N.seat, ref S[359])) && (J.N(J.M(J.Get(pl_195, N.pos, ref S[363]), N.distanceTo, ref S[364], J.Get(self, N.seat, ref S[365]))) > 6d)))) { _ = J.M(self, N.leave, ref S[366], false);
_ = J.M(pl_195, N.update, ref S[367], dt_191, input_192, J.Get(cam_193, N.yaw, ref S[368]), G_194);
return default(Val);
}
if (!J.T(J.Get(self, N.locked, ref S[369]))) { if (J.T(J.Get(J.Get(input_192, N.pressed, ref S[370]), N.dodge, ref S[371]))) { _ = J.M(self, N.leave, ref S[372]);
_ = J.M(pl_195, N.update, ref S[373], dt_191, (Val)J.O0().Spread(input_192).Put(N.pressed, (Val)J.O0()), J.Get(cam_193, N.yaw, ref S[374]), G_194);
return default(Val);
}
if (J.T(J.Get(J.Get(input_192, N.pressed, ref S[375]), N.jump, ref S[376]))) { _ = J.Set(self, N.jump, ref S[377], true);
}
}
double c_196 = Lib.Cos(J.Gn(cam_193, N.yaw, ref S[378]));
double s_197 = Lib.Sin(J.Gn(cam_193, N.yaw, ref S[379]));
double mx_198 = J.Gn(input_192, N.moveX, ref S[380]);
double my_199 = J.Gn(input_192, N.moveY, ref S[381]);
_ = J.Set(self, N.lean, ref S[383], J.M(self, N.move, ref S[382], dt_191, ((c_196 * mx_198) + (s_197 * my_199)), (((-s_197) * mx_198) + (c_196 * my_199))));
if (((J.T(J.Get(input_192, N.usingPad, ref S[384])) && (Math.Abs((J.T(out double t16, J.Gn(input_192, N.lookX, ref S[386])) ? t16 : 0d)) < 0.2d)) && (J.N(J.Get(self, N.sp, ref S[388])) > 4d))) { _ = J.Set(cam_193, N.yaw, ref S[392], (J.Gn(cam_193, N.yaw, ref S[389]) + (wrap_17(((J.Gn(self, N.yaw, ref S[390]) - Math.PI) - J.Gn(cam_193, N.yaw, ref S[391]))) * Lib.Min(1d, (J.N(dt_191) * 1.7d)))));
}
Val b_200 = J.M(J.M(v2_16, N.set, ref S[393], 0d, 0.32d, (-0.55d)), N.applyEuler, ref S[394], J.Get(J.Get(J.Get(self, N.shape, ref S[395]), N.g, ref S[396]), N.rotation, ref S[397]));
_ = J.M(J.M(J.Get(pl_195, N.pos, ref S[398]), N.copy, ref S[399], J.Get(self, N.pos, ref S[400])), N.add, ref S[401], b_200);
_ = J.M(J.Get(pl_195, N.vel, ref S[402]), N.set, ref S[403], (Lib.Sin(J.Gn(self, N.yaw, ref S[404])) * J.N(J.Get(self, N.sp, ref S[405]))), J.Get(self, N.vy, ref S[406]), (Lib.Cos(J.Gn(self, N.yaw, ref S[407])) * J.N(J.Get(self, N.sp, ref S[408]))));
_ = J.Set(pl_195, N.yaw, ref S[410], J.Get(self, N.yaw, ref S[409]));
_ = J.Set(pl_195, N.lift, ref S[411], 0d);
_ = J.Set(self, N.seat, ref S[414], J.M(J.Get(pl_195, N.pos, ref S[412]), N.clone, ref S[413]));
_ = J.M(pl_195, N.hangPose, ref S[415], dt_191, G_194, (J.T(out Val t17, J.Get(J.Get(self, N.shape, ref S[416]), N.pitch, ref S[417])) ? t17 : (Val)(0d)), (J.T(out Val t18, J.Get(J.Get(self, N.shape, ref S[418]), N.roll, ref S[419])) ? t18 : (Val)(0d)), ((J.T(J.Get(self, N.air, ref S[420])) && (J.N(J.Get(self, N.airT, ref S[422])) > 0.2d)) ? "Jump_Idle" : "Idle"));
_ = J.Set(pl_195, N.airT, ref S[423], 0d);
return default(Val);
}
public static Val Boat_24_near(Val self, Val p_201) { Val best_202 = Val.Null;
double bd_203 = 1000000000d;
{ double r_204 = 4d;
for (; ((r_204 < 34d) && !J.T(best_202)); _ = (r_204 += 3d)) { { { double k_205 = 0d;
for (; (k_205 < 16d); k_205++) { { double x_206 = (J.Xn(p_201, ref S[424]) + (Lib.Sin((k_205 * 0.393d)) * r_204));
double z_207 = (J.Zn(p_201, ref S[425]) + (Lib.Cos((k_205 * 0.393d)) * r_204));
if (((J.N(J.M(J.Get(self, N.sea, ref S[428]), N.depth, ref S[429], x_206, z_207)) > 2d) && J.T(J.M(self, N.open, ref S[430], x_206, z_207)))) { double d_208 = (r_204 + (0.02d * Lib.Hypot((x_206 - J.Xn(J.Get(self, N.pos, ref S[431]), ref S[432])), (z_207 - J.Zn(J.Get(self, N.pos, ref S[433]), ref S[434])))));
if ((d_208 < bd_203)) { _ = (bd_203 = d_208);
_ = (best_202 = (Val)new Three.Vector3(x_206, J.Y(J.Get(J.Get(self, N.sea, ref S[435]), N.c, ref S[436]), ref S[437]), z_207));
}
}
} } }
} } }
return best_202;
}
public static Val Boat_24_update(Val self, Val dt_209, Val swimming_210) { Val G_211 = J.Get(self, N.G, ref S[438]);
Val pl_212 = J.Get(G_211, N.player, ref S[439]);
Val p_213 = J.Get(self, N.pos, ref S[440]);
double ox_214 = J.Xn(p_213, ref S[441]);
double oz_215 = J.Zn(p_213, ref S[442]);
double oy_216 = J.Yn(p_213, ref S[443]);
_ = J.Set(self, N.t, ref S[445], J.Add(J.Get(self, N.t, ref S[444]), dt_209));
_ = J.Set(self, N.off, ref S[447], Lib.Max(0d, (J.N(J.Get(self, N.off, ref S[446])) - J.N(dt_209))));
if ((J.T(J.Get(self, N.on, ref S[448])) && !J.Eq(J.Get(G_211, N.hang, ref S[449]), self))) { _ = J.M(self, N.leave, ref S[450], false);
}
if ((((((!J.T(J.Get(self, N.on, ref S[451])) && (J.N(J.Get(self, N.off, ref S[453])) <= 0d)) && J.Eq(J.Get(pl_212, N.standingOn, ref S[454]), J.Get(self, N.pf, ref S[455]))) && !J.T(J.Get(G_211, N.hang, ref S[456]))) && !J.T(J.Get(pl_212, N.frozen, ref S[457]))) && !J.T(J.M(J.Get(G_211, N.ui, ref S[458]), N.dialogueActive, ref S[459])))) { _ = J.M(self, N.board, ref S[460]);
}
if (!J.T(J.Get(self, N.on, ref S[461]))) { _ = J.Set(self, N.lookT, ref S[463], ((J.T(out double t19, J.Gn(self, N.lookT, ref S[462])) ? t19 : 0d) - J.N(dt_209)));
double d_218 = Lib.Hypot((J.Xn(p_213, ref S[464]) - J.Xn(J.Get(pl_212, N.pos, ref S[465]), ref S[466])), (J.Zn(p_213, ref S[467]) - J.Zn(J.Get(pl_212, N.pos, ref S[468]), ref S[469])));
if ((J.Gn(self, N.lookT, ref S[471]) <= 0d)) { _ = J.Set(self, N.lookT, ref S[472], 1d);
if (((d_218 > 17d) && (J.T(J.Get(pl_212, N.grounded, ref S[473])) || J.T(swimming_210)))) { Val q_221 = J.M(self, N.near, ref S[474], J.Get(pl_212, N.pos, ref S[475]));
if ((J.T(q_221) && (Lib.Hypot((J.Xn(q_221, ref S[480]) - J.Xn(p_213, ref S[481])), (J.Zn(q_221, ref S[482]) - J.Zn(p_213, ref S[483]))) > 6d))) { _ = J.Set(self, N.going, ref S[484], q_221);
if ((Lib.Hypot((J.Xn(q_221, ref S[489]) - J.Xn(p_213, ref S[490])), (J.Zn(q_221, ref S[491]) - J.Zn(p_213, ref S[492]))) > 70d)) { double a_222 = Lib.Atan2((J.Xn(J.Get(J.Get(self, N.sea, ref S[493]), N.c, ref S[494]), ref S[495]) - J.Xn(q_221, ref S[496])), (J.Zn(J.Get(J.Get(self, N.sea, ref S[497]), N.c, ref S[498]), ref S[499]) - J.Zn(q_221, ref S[500])));
{ double r_223 = 45d;
for (; (r_223 > 5d); _ = (r_223 = (r_223 - 8d))) { { if (J.T(J.M(self, N.open, ref S[501], (J.Xn(q_221, ref S[502]) + (Lib.Sin(a_222) * r_223)), (J.Zn(q_221, ref S[503]) + (Lib.Cos(a_222) * r_223))))) { _ = J.Set(p_213, N.x, ref S[505], (J.Xn(q_221, ref S[504]) + (Lib.Sin(a_222) * r_223)));
_ = J.Set(p_213, N.z, ref S[507], (J.Zn(q_221, ref S[506]) + (Lib.Cos(a_222) * r_223)));
_ = J.Set(self, N.ly, ref S[508], default(Val));
break;
}
} } }
}
}
}
}
double ax_219 = 0d;
double az_220 = 0d;
if (J.T(J.Get(self, N.going, ref S[509]))) { double dx_224 = (J.Xn(J.Get(self, N.going, ref S[510]), ref S[511]) - J.Xn(p_213, ref S[512]));
double dz_225 = (J.Zn(J.Get(self, N.going, ref S[513]), ref S[514]) - J.Zn(p_213, ref S[515]));
double e_226 = Lib.Hypot(dx_224, dz_225);
_ = J.Set(self, N.goT, ref S[517], J.Add((J.T(out Val t20, J.Get(self, N.goT, ref S[516])) ? t20 : (Val)(0d)), dt_209));
if (((e_226 < 2.5d) || (J.N(J.Get(self, N.goT, ref S[519])) > 9d))) { if ((J.N(J.Get(self, N.goT, ref S[521])) > 9d)) { _ = J.Set(p_213, N.x, ref S[524], J.X(J.Get(self, N.going, ref S[522]), ref S[523]));
_ = J.Set(p_213, N.z, ref S[527], J.Z(J.Get(self, N.going, ref S[525]), ref S[526]));
_ = J.Set(self, N.ly, ref S[528], default(Val));
}
_ = J.Set(self, N.going, ref S[529], Val.Null);
_ = J.Set(self, N.goT, ref S[530], 0d);
} else { _ = (ax_219 = (dx_224 / e_226));
_ = (az_220 = (dz_225 / e_226));
_ = J.Set(self, N.puff, ref S[532], Lib.Max(J.N(J.Get(self, N.puff, ref S[531])), Lib.Min(0.5d, (e_226 / 60d))));
}
} else { _ = J.Set(self, N.puff, ref S[533], 0d);
}
_ = J.Set(self, N.lean, ref S[535], J.M(self, N.move, ref S[534], dt_209, ax_219, az_220));
}
_ = settle_23(J.Get(self, N.sea, ref S[536]), J.Get(self, N.shape, ref S[537]), p_213, J.Gn(self, N.yaw, ref S[538]), dt_209, (J.T(out Val t21, J.Get(self, N.lean, ref S[539])) ? t21 : (Val)(0d)), ((J.T(J.Get(self, N.air, ref S[540])) && (J.N(J.Get(self, N.airT, ref S[542])) > 0.12d)) ? Lib.Max((-0.45d), Lib.Min(0.45d, (J.N(J.Get(self, N.vy, ref S[543])) * 0.045d))) : 0d));
double k_217 = ((J.N(J.Get(self, N.puff, ref S[545])) > 0.05d) ? (0.4d + (J.N(J.Get(self, N.puff, ref S[546])) * 0.75d)) : (0.2d + (Lib.Sin((J.N(J.Get(self, N.t, ref S[547])) * 2d)) * 0.04d)));
_ = J.Set(self, N.bk, ref S[550], ((J.NN(out Val t22, J.Get(self, N.bk, ref S[548])) ? J.N(t22) : 0.2d) + ((k_217 - (J.NN(out Val t23, J.Get(self, N.bk, ref S[549])) ? J.N(t23) : 0.2d)) * Lib.Min(1d, (J.N(dt_209) * 6d)))));
_ = J.M(J.Get(self, N.shape, ref S[551]), N.belly, ref S[552], J.Get(self, N.bk, ref S[553]));
_ = J.Set(J.Get(J.Get(J.Get(self, N.shape, ref S[559]), N.sail, ref S[560]), N.rotation, ref S[561]), N.y, ref S[562], ((Lib.Sin((J.N(J.Get(self, N.t, ref S[557])) * 1.1d)) * 0.06d) + Lib.Max((-0.5d), Lib.Min(0.5d, (J.N((J.T(out Val t25, J.Get(self, N.lean, ref S[558])) ? t25 : (Val)(0d))) * 2d)))));
_ = J.M(J.Get(J.Get(J.Get(self, N.shape, ref S[563]), N.glow, ref S[564]), N.scale, ref S[565]), N.setScalar, ref S[566], (1.5d + (Lib.Sin((J.N(J.Get(self, N.t, ref S[567])) * 7d)) * 0.12d)));
if ((!J.T(J.Get(self, N.air, ref S[568])) && (J.N(J.Get(self, N.sp, ref S[570])) > 5d))) { { Arr t26 = (kept40 ??= J.It(J.A((-1d), 1d))); for (int it26 = 0; it26 < t26.n; it26++) { Val e_227 = t26.a[it26];
{ if ((Lib.Random() < ((J.N(dt_209) * J.N(J.Get(self, N.sp, ref S[572]))) * 1.6d))) { _ = M_fx.spawn_19(J.M(v_15, N.set, ref S[573], ((J.Xn(p_213, ref S[574]) + (Lib.Sin(J.Gn(self, N.yaw, ref S[575])) * 2d)) + (Lib.Cos(J.Gn(self, N.yaw, ref S[576])) * J.N(e_227))), (J.Yn(p_213, ref S[577]) + 0.25d), ((J.Zn(p_213, ref S[578]) + (Lib.Cos(J.Gn(self, N.yaw, ref S[579])) * 2d)) - (Lib.Sin(J.Gn(self, N.yaw, ref S[580])) * J.N(e_227)))), J.O(L3, (((Lib.Cos(J.Gn(self, N.yaw, ref S[581])) * J.N(e_227)) * J.N(J.Get(self, N.sp, ref S[582]))) * 0.25d), (1.5d + (J.N(J.Get(self, N.sp, ref S[583])) * 0.12d)), ((((-Lib.Sin(J.Gn(self, N.yaw, ref S[584]))) * J.N(e_227)) * J.N(J.Get(self, N.sp, ref S[585]))) * 0.25d)), J.O(L8, 15268607d, 0.55d, 0.45d));
}
} } }
}
_ = Lib.Object_assign(J.Get(self, N.pf, ref S[586]), J.O(L9, J.X(p_213, ref S[587]), J.Z(p_213, ref S[588]), (J.T(J.Get(self, N.on, ref S[589])) ? 0.01d : 1.5d), (J.Yn(p_213, ref S[590]) + 0.32d), (J.Yn(p_213, ref S[591]) - 0.4d), ((J.Xn(p_213, ref S[592]) - ox_214) / Lib.Max(J.N(dt_209), 0.001d)), ((J.Zn(p_213, ref S[593]) - oz_215) / Lib.Max(J.N(dt_209), 0.001d)), ((J.Yn(p_213, ref S[594]) - oy_216) / Lib.Max(J.N(dt_209), 0.001d))));
return default(Val);
}
public static double wrap_17(double a_25) => Lib.Atan2(Lib.Sin(a_25), Lib.Cos(a_25));
public static double sst_18(double a_26, double b_27, Val x_28) { double t_29 = Lib.Max(0d, Lib.Min(1d, ((J.N(x_28) - a_26) / (b_27 - a_26))));
return ((t_29 * t_29) * (3d - (2d * t_29)));
}
public static Val boatShape_22(Val p23_0) { Val o_68 = J.Def(p23_0) ? p23_0 : (Val)J.O0();
Val hull_72 = default(Val);
Val trim_73 = default(Val);
double wood_74 = default(double);
double L_75 = default(double);
double NI_76 = default(double);
double NJ_77 = default(double);
Val tmp_78 = default(Val);
double NX_83 = default(double);
double NY_84 = default(double);
Val sg_90 = default(Val);
Val was_92 = default(Val);
Val g_69 = (Val)new Three.Group();
Val s_70 = J.New((Val)M_beasts.Sculpt_13);
Val C_71(Val h_95) => (Val)new Three.Color(h_95);
hull_72 = C_71((J.NN(out Val t27, J.Get(o_68, N.hull, ref S[595])) ? t27 : (Val)(11035706d)));
trim_73 = C_71((J.NN(out Val t28, J.Get(o_68, N.trim, ref S[596])) ? t28 : (Val)(15786688d)));
wood_74 = 9067572d;
L_75 = 2.9d;
NI_76 = 22d;
NJ_77 = 12d;
tmp_78 = (Val)new Three.Color();
double W_79(Val t_96) => ((1.12d * Math.Sqrt(Lib.Max(0d, (1d - Math.Pow(Math.Abs(J.N(t_96)), 2.6d))))) + 0.03d);
double sheer_80(Val t_97) => ((0.62d + ((0.42d * J.N(t_97)) * J.N(t_97))) + ((J.N(t_97) > 0d) ? (0.22d * Math.Pow(J.N(t_97), 3d)) : 0d));
double D_81(double t_98) => (0.95d * (1d - ((0.35d * t_98) * t_98)));
Val skinG_82(double k_99, double up_100, bool flip_101) { Val pos_102 = J.A();
Val idx_103 = J.A();
{ double i_105 = 0d;
for (; (i_105 <= NI_76); i_105++) { { double t_106 = (((i_105 / NI_76) * 2d) - 1d);
{ double j_107 = 0d;
for (; (j_107 <= NJ_77); j_107++) { { double a_108 = ((Math.PI * j_107) / NJ_77);
double y_109 = (sheer_80((Val)(t_106)) - ((Math.Pow(Lib.Sin(a_108), 0.75d) * D_81(t_106)) * k_99));
_ = J.M(pos_102, N.push, ref S[597], ((Lib.Cos(a_108) * W_79((Val)(t_106))) * k_99), Lib.Max(up_100, y_109), ((t_106 * L_75) * (flip_101 ? 0.97d : 1d)));
} } }
} } }
{ double i_110 = 0d;
for (; (i_110 < NI_76); i_110++) { { { double j_111 = 0d;
for (; (j_111 < NJ_77); j_111++) { { double a_112 = ((i_110 * (NJ_77 + 1d)) + j_111);
double b_113 = ((a_112 + NJ_77) + 1d);
if (flip_101) { _ = J.M(idx_103, N.push, ref S[598], a_112, (a_112 + 1d), b_113, (a_112 + 1d), (b_113 + 1d), b_113);
} else { _ = J.M(idx_103, N.push, ref S[599], a_112, b_113, (a_112 + 1d), (a_112 + 1d), b_113, (b_113 + 1d));
}
} } }
} } }
Val q_104 = (Val)new Three.BufferGeometry();
_ = J.M(q_104, N.setAttribute, ref S[600], "position", (Val)new Three.Float32BufferAttribute(pos_102, 3d));
_ = J.M(q_104, N.setIndex, ref S[601], idx_103);
_ = J.M(q_104, N.computeVertexNormals, ref S[602]);
return q_104;
}
_ = J.M(s_70, N.add, ref S[603], skinG_82(1d, (-9d), false), J.F1((_29, q_114) => J.M(J.M(tmp_78, N.copy, ref S[604], ((J.Yn(q_114, ref S[607]) > (sheer_80((Val)((J.Zn(q_114, ref S[608]) / L_75))) - 0.24d)) ? trim_73 : hull_72)), N.multiplyScalar, ref S[609], (0.82d + (0.18d * Math.Abs(Lib.Sin((J.Yn(q_114, ref S[610]) * 15d))))))));
_ = J.M(s_70, N.add, ref S[611], skinG_82(0.9d, 0.12d, true), J.F1((_30, q_115) => J.M(J.M(tmp_78, N.set, ref S[612], wood_74), N.multiplyScalar, ref S[613], ((J.Yn(q_115, ref S[615]) < 0.13d) ? (0.7d + (0.12d * Lib.Sin((J.Xn(q_115, ref S[616]) * 14d)))) : 0.9d))));
{ Arr t29 = (kept41 ??= J.It(J.A((-1d), 1d))); for (int it29 = 0; it29 < t29.n; it29++) { Val e_116 = t29.a[it29];
{ _ = J.M(s_70, N.add, ref S[617], M_beasts.tube_10(J.M(J.A((-1d), (-0.6d), (-0.2d), 0.2d, 0.6d, 1d), N.map, ref S[618], J.F1((_31, t_117) => J.A((J.N(e_116) * W_79(t_117)), (sheer_80(t_117) + 0.02d), (J.N(t_117) * L_75)))), J.A(0.07d, 0.09d, 0.07d), 8d, 20d, default(Val)), 6964262d);
} } }
_ = J.M(s_70, N.add, ref S[619], (Val)new Three.BoxGeometry(1.9d, 0.09d, 0.42d), wood_74, J.A(0d, 0.48d, (-1.1d)));
_ = J.M(s_70, N.add, ref S[620], (Val)new Three.BoxGeometry(1.7d, 0.09d, 0.36d), wood_74, J.A(0d, 0.5d, 1.25d));
_ = J.M(s_70, N.add, ref S[621], M_beasts.tube_10(J.A(J.A(0d, 0.1d, 0.75d), J.A(0d, 2.4d, 0.72d), J.A(0d, 4.7d, 0.66d)), J.A(0.1d, 0.085d, 0.06d), 8d, 6d, default(Val)), 8016432d);
_ = J.M(s_70, N.add, ref S[622], M_beasts.tube_10(J.A(J.A(0d, 1.25d, 0.8d), J.A(0d, 1.2d, (-0.7d)), J.A(0d, 1.3d, (-2.1d))), J.A(0.055d, 0.055d, 0.045d), 6d, 6d, default(Val)), 8016432d);
_ = J.M(s_70, N.add, ref S[623], M_beasts.tube_10(J.A(J.A(0d, 1d, (L_75 + 0.02d)), J.A(0d, 1.45d, (L_75 + 0.12d)), J.A(0d, 1.95d, (L_75 + 0.05d))), J.A(0.12d, 0.11d, 0.09d), 8d, 6d, default(Val)), 6964262d);
if (J.T(J.Get(o_68, N.bird, ref S[624]))) { double B_118 = 15247432d;
_ = J.M(s_70, N.add, ref S[625], M_beasts.egg_8(0.27d, 0.27d, 0.36d, Val.Null, 16d, default(Val)), B_118, J.A(0d, 2.12d, (L_75 + 0.12d)));
_ = J.M(s_70, N.add, ref S[626], M_beasts.egg_8(0.09d, 0.07d, 0.24d, Val.Null, 10d, default(Val)), 14178362d, J.A(0d, 2.07d, (L_75 + 0.5d)));
{ Arr t30 = (kept42 ??= J.It(J.A((-1d), 1d))); for (int it30 = 0; it30 < t30.n; it30++) { Val e_119 = t30.a[it30];
{ _ = J.M(s_70, N.add, ref S[627], M_beasts.egg_8(0.07d, 0.08d, 0.06d, Val.Null, 10d, default(Val)), 1841184d, J.A((J.N(e_119) * 0.2d), 2.2d, (L_75 + 0.26d)));
_ = J.M(s_70, N.add, ref S[628], M_beasts.egg_8(0.05d, 0.02d, 0.24d, Val.Null, 8d, default(Val)), 9062954d, J.A((J.N(e_119) * 0.16d), 2.36d, (L_75 + 0.02d)), J.A(0.5d, 0d, 0d));
} } }
}
_ = J.M(s_70, N.add, ref S[629], M_beasts.tube_10(J.A(J.A(0d, 0.95d, ((-L_75) + 0.1d)), J.A(0d, 1.9d, ((-L_75) - 0.12d)), J.A(0d, 2.05d, ((-L_75) - 0.4d))), J.A(0.06d, 0.05d, 0.04d), 6d, 8d, default(Val)), 3813432d);
_ = J.M(s_70, N.add, ref S[630], M_beasts.lathe_11(J.A(J.A(0.02d, 0.42d), J.A(0.17d, 0.34d), J.A(0.15d, 0.3d), J.A(0.13d, 0.04d), J.A(0.17d, 0d), J.A(0.02d, (-0.03d))), Val.Null, 12d), 4865076d, J.A(0d, 1.6d, ((-L_75) - 0.42d)));
_ = J.M(s_70, N.mesh, ref S[631], M_beasts.skin_7(J.O(L10, 0d, 1.5d)), g_69);
NX_83 = 10d;
NY_84 = 10d;
Val sp_85 = J.A();
Val sc_86 = J.A();
Val si_87 = J.A();
Val a_88 = C_71((J.NN(out Val t31, J.Get(o_68, N.sail, ref S[632])) ? t31 : (Val)(16050380d)));
Val b_89 = C_71((J.NN(out Val t32, J.Get(o_68, N.stripe, ref S[633])) ? t32 : (Val)(14178362d)));
{ double j_120 = 0d;
for (; (j_120 <= NY_84); j_120++) { { { double i_121 = 0d;
for (; (i_121 <= NX_83); i_121++) { { double y_122 = (j_120 / NY_84);
double x_123 = (i_121 / NX_83);
_ = J.M(sp_85, N.push, ref S[634], 0d, (1.4d + (y_122 * 3.1d)), (((-x_123) * 2.85d) * (1d - (y_122 * 0.86d))));
Val q_124 = (J.T((Math.Floor((y_122 * 5d)) % 2d)) ? b_89 : a_88);
_ = J.M(sc_86, N.push, ref S[635], J.Get(q_124, N.r, ref S[636]), J.Get(q_124, N.g, ref S[637]), J.Get(q_124, N.b, ref S[638]));
} } }
} } }
{ double j_125 = 0d;
for (; (j_125 < NY_84); j_125++) { { { double i_126 = 0d;
for (; (i_126 < NX_83); i_126++) { { double q_127 = ((j_125 * (NX_83 + 1d)) + i_126);
double r_128 = ((q_127 + NX_83) + 1d);
_ = J.M(si_87, N.push, ref S[639], q_127, (q_127 + 1d), r_128, (q_127 + 1d), (r_128 + 1d), r_128);
} } }
} } }
sg_90 = (Val)new Three.BufferGeometry();
_ = J.M(sg_90, N.setAttribute, ref S[640], "position", (Val)new Three.Float32BufferAttribute(sp_85, 3d));
_ = J.M(sg_90, N.setAttribute, ref S[641], "color", (Val)new Three.Float32BufferAttribute(sc_86, 3d));
_ = J.M(sg_90, N.setIndex, ref S[642], si_87);
_ = J.M(sg_90, N.computeVertexNormals, ref S[643]);
Val sail_91 = (Val)new Three.Mesh(sg_90, M_shaders.patchLit_16((Val)new Three.MeshLambertMaterial(J.O(L11, true, Three.DoubleSide))));
_ = J.Set(J.Get(sail_91, N.position, ref S[645]), N.z, ref S[646], 0.72d);
_ = J.Set(sail_91, N.castShadow, ref S[647], true);
_ = J.Set(J.Get(sail_91, N.userData, ref S[649]), N.crisp, ref S[650], true);
_ = J.M(g_69, N.add, ref S[651], sail_91);
was_92 = (Val)(9d);
Val belly_93 = J.F1((_32, k_129) => { if ((Math.Abs((J.N(k_129) - J.N(was_92))) < 0.02d)) { return default(Val);
}
_ = (was_92 = k_129);
Val P_130 = J.Get(J.Get(sg_90, N.attributes, ref S[652]), N.position, ref S[653]);
{ double j_131 = 0d;
for (; (j_131 <= NY_84); j_131++) { { { double i_132 = 0d;
for (; (i_132 <= NX_83); i_132++) { { _ = J.M(P_130, N.setX, ref S[654], ((j_131 * (NX_83 + 1d)) + i_132), ((Lib.Sin((((i_132 / NX_83) * Math.PI) * 0.85d)) * Lib.Sin((Lib.Min(1d, (((j_131 / NY_84) * 1.15d) + 0.12d)) * Math.PI))) * J.N(k_129)));
} } }
} } }
_ = J.Set(P_130, N.needsUpdate, ref S[655], true);
_ = J.M(sg_90, N.computeVertexNormals, ref S[656]);
return default(Val);
});
_ = J.C(belly_93, 0.25d);
Val glow_94 = M_fx.glowSprite_24((Val)(16760928d), 0.01d, 0.95d);
_ = J.M(J.Get(glow_94, N.position, ref S[657]), N.set, ref S[658], 0d, 1.78d, ((-L_75) - 0.42d));
_ = J.M(g_69, N.add, ref S[659], glow_94);
return J.O(L12, g_69, sail_91, belly_93, glow_94);
}
public static Val settle_23(Val sea_133, Val sh_134, Val p_135, double yaw_136, Val dt_137, Val p33_5, double air_139) { Val lean_138 = J.Def(p33_5) ? p33_5 : (Val)(0d);
double s_140 = Lib.Sin(yaw_136);
double c_141 = Lib.Cos(yaw_136);
Val f_142 = J.M(sea_133, N.surf, ref S[660], (J.Xn(p_135, ref S[661]) + (s_140 * 2.2d)), (J.Zn(p_135, ref S[662]) + (c_141 * 2.2d)));
Val b_143 = J.M(sea_133, N.surf, ref S[663], (J.Xn(p_135, ref S[664]) - (s_140 * 2.2d)), (J.Zn(p_135, ref S[665]) - (c_141 * 2.2d)));
Val l_144 = J.M(sea_133, N.surf, ref S[666], (J.Xn(p_135, ref S[667]) + c_141), (J.Zn(p_135, ref S[668]) - s_140));
Val r_145 = J.M(sea_133, N.surf, ref S[669], (J.Xn(p_135, ref S[670]) - c_141), (J.Zn(p_135, ref S[671]) + s_140));
double k_146 = Lib.Min(1d, (J.N(dt_137) * 7d));
_ = J.Set(sh_134, N.pitch, ref S[674], J.Add((J.T(out Val t35, J.Get(sh_134, N.pitch, ref S[672])) ? t35 : (Val)(0d)), (Val)((((J.T(air_139) ? (-air_139) : (-Lib.Atan2((J.N(f_142) - J.N(b_143)), 4.4d))) - J.N((J.T(out Val t36, J.Get(sh_134, N.pitch, ref S[673])) ? t36 : (Val)(0d)))) * k_146))));
_ = J.Set(sh_134, N.roll, ref S[677], J.Add((J.T(out Val t37, J.Get(sh_134, N.roll, ref S[675])) ? t37 : (Val)(0d)), (Val)(((J.N(J.Add((Val)(((J.T(air_139) ? 0d : Lib.Atan2((J.N(l_144) - J.N(r_145)), 2d)) * 0.7d)), lean_138)) - J.N((J.T(out Val t38, J.Get(sh_134, N.roll, ref S[676])) ? t38 : (Val)(0d)))) * k_146))));
_ = J.M(J.Get(J.Get(sh_134, N.g, ref S[678]), N.position, ref S[679]), N.copy, ref S[680], p_135);
_ = J.M(J.Get(J.Get(sh_134, N.g, ref S[681]), N.rotation, ref S[682]), N.set, ref S[683], J.Get(sh_134, N.pitch, ref S[684]), yaw_136, J.Get(sh_134, N.roll, ref S[685]), "YXZ");
return default(Val);
}
}
}
