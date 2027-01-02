// Written by unity/tools/translate from src/fight.js. Do not edit: change the browser game and run the tool again.
#pragma warning disable
using System;
using Unity.IL2CPP.CompilerServices;

namespace Wisp.Js {
[Il2CppSetOption(Option.NullChecks, false), Il2CppSetOption(Option.ArrayBoundsChecks, false)]
public static class M_fight {
static readonly Site[] S = new Site[745];
static readonly Lit L0 = new Lit(N.anim, N.sp, N.dur, N.at, N.n, N.r, N.arc, N.knock, N.turn);
static readonly Lit L1 = new Lit(N.color, N.transparent, N.opacity, N.depthWrite, N.side, N.blending);
static readonly Lit L2 = new Lit(N.x, N.z, N.gap);
static readonly Lit L3 = new Lit(N.n, N.color, N.speed, N.life, N.size);
static readonly Lit L4 = new Lit(N.color);
static readonly Lit L5 = new Lit(N.mesh, N.pos, N.vel, N.life, N.color, N.g, N.by);
static readonly Lit L6 = new Lit(N.n, N.color, N.speed, N.life, N.size, N.flat);
static readonly Lit L7 = new Lit(N.o, N.vel, N.t, N.s, N.r);
static readonly Lit L8 = new Lit(N.x, N.y, N.z);
static readonly Lit L9 = new Lit(N.color, N.life, N.size);
public static Val SWING_9;
public static double STOMP_10;
public static Val v_11;
public static Val v2_12;
public static Val q0_13;
public static Val orbGeo_14;
public static Val mats_15;
public static Val slashGeo_16;
public static readonly Cls Fight_17 = new Cls("Fight");
public static Val v2c_18;
internal static bool begun;
// As before the first start: nothing of the last one is held on to.
public static void Again() { begun = false; SWING_9 = default(Val); STOMP_10 = default(double); v_11 = default(Val); v2_12 = default(Val); q0_13 = default(Val); orbGeo_14 = default(Val); mats_15 = default(Val); slashGeo_16 = default(Val); v2c_18 = default(Val); }
public static void Init() { if (begun) return; begun = true;
M_world.Init();
M_fx.Init();
M_audio.Init();
M_input.Init();
Main();
}
static Val Main() { Val self = default(Val);
SWING_9 = J.A(J.O(L0, "1H_Melee_Attack_Slice_Diagonal", 2.7d, 0.34d, 0.11d, 1d, 2.2d, 0.05d, 4d, (-1d)), J.O(L0, "1H_Melee_Attack_Slice_Horizontal", 2.9d, 0.34d, 0.11d, 1d, 2.2d, 0.05d, 4d, 1d), J.O(L0, "2H_Melee_Attack_Spinning", 1.5d, 0.5d, 0.16d, 2d, 2.9d, (-2d), 14d, (-1d)));
STOMP_10 = 3d;
v_11 = (Val)new Three.Vector3();
v2_12 = (Val)new Three.Vector3();
q0_13 = (Val)new Three.Quaternion();
orbGeo_14 = (Val)new Three.SphereGeometry(0.42d, 12d, 9d);
mats_15 = (Val)J.O0();
slashGeo_16 = (Val)new Three.RingGeometry(1.5d, 2.9d, 30d, 1d, 0d, 2.5d);
_ = J.M(slashGeo_16, N.rotateX, ref S[0], ((-Math.PI) / 2d));
Fight_17.Setup(default(Val));
Fight_17.ctor = (Fn)J.F1(Fight_17_ctor).o;
Fight_17.Getter(N.busy, J.F0(Fight_17_get_busy));
Fight_17.Getter(N.boss, J.F0(Fight_17_get_boss));
Fight_17.Method(N.nearest, J.F1(Fight_17_nearest));
Fight_17.Method(N.step, J.F3(Fight_17_step));
Fight_17.Method(N.strike, J.F2(Fight_17_strike));
Fight_17.Method(N.bat, J.F3(Fight_17_bat));
Fight_17.Method(N.shoot, J.F6(Fight_17_shoot));
Fight_17.Method(N.drop, J.F1(Fight_17_drop));
Fight_17.Method(N.stomp, J.F1(Fight_17_stomp));
Fight_17.Method(N.muted, J.F1(Fight_17_muted));
Fight_17.Method(N.toss, J.F2(Fight_17_toss));
Fight_17.Method(N.update, J.F1(Fight_17_update));
Fight_17.Method(N.wall, J.F1(Fight_17_wall));
v2c_18 = (Val)new Three.Color();
return default(Val);
}
public static Val Fight_17_ctor(Val self, Val G_19) { _ = J.Set(self, N.G, ref S[1], G_19);
_ = J.Set(self, N.k, ref S[2], (-1d));
_ = J.Set(self, N.t, ref S[3], 0d);
_ = J.Set(self, N.buf, ref S[4], 0d);
_ = J.Set(self, N.win, ref S[5], 0d);
_ = J.Set(self, N.struck, ref S[6], true);
_ = J.Set(self, N.chain, ref S[7], 0d);
_ = J.Set(self, N.shots, ref S[8], J.A());
_ = J.Set(self, N.bits, ref S[9], J.A());
_ = J.Set(self, N.air, ref S[10], 0d);
_ = J.Set(self, N.slash, ref S[11], (Val)new Three.Mesh(slashGeo_16, (Val)new Three.MeshBasicMaterial(J.O(L1, 16773320d, true, 0d, false, Three.DoubleSide, Three.AdditiveBlending))));
_ = J.Set(J.Get(J.Get(self, N.slash, ref S[14]), N.userData, ref S[15]), N.global, ref S[16], true);
_ = J.Set(J.Get(J.Get(self, N.slash, ref S[19]), N.userData, ref S[20]), N.crisp, ref S[21], true);
_ = J.Set(J.Get(self, N.slash, ref S[23]), N.visible, ref S[24], false);
_ = J.M(J.Get(G_19, N.scene, ref S[25]), N.add, ref S[26], J.Get(self, N.slash, ref S[27]));
return default(Val);
}
public static Val Fight_17_get_busy(Val self) { return (Val)((J.N(J.Get(self, N.k, ref S[29])) >= 0d));
}
public static Val Fight_17_get_boss(Val self) { Val G_20 = J.Get(self, N.G, ref S[30]);
return (J.T(out Val t4, (J.T(out Val t5, (J.NN(out Val t6, J.Get(G_20, N.guardians, ref S[31])) ? J.Get(t6, N.active, ref S[32]) : default(Val))) ? t5 : (J.NN(out Val t7, J.Get(G_20, N.sun, ref S[33])) ? J.Get(t7, N.active, ref S[34]) : default(Val)))) ? t4 : Val.Null);
}
public static Val Fight_17_nearest(Val self, Val pl_21) { double fx_24 = default(double);
double fz_25 = default(double);
Val p_26 = default(Val);
Val best_27 = default(Val);
double bs_28 = default(double);
Val G_22 = J.Get(self, N.G, ref S[35]);
Val f_23 = J.M(pl_21, N.facing, ref S[36]);
fx_24 = J.Xn(f_23, ref S[37]);
fz_25 = J.Zn(f_23, ref S[38]);
p_26 = J.Get(pl_21, N.pos, ref S[39]);
best_27 = Val.Null;
bs_28 = 1000000000d;
Val see_29(Val q_31, Val girth_32) { double dx_33 = (J.Xn(q_31, ref S[40]) - J.Xn(p_26, ref S[41]));
double dz_34 = (J.Zn(q_31, ref S[42]) - J.Zn(p_26, ref S[43]));
double d_35 = (J.T(out double t8, Lib.Hypot(dx_33, dz_34)) ? t8 : 0.01d);
double gap_36 = (d_35 - J.N(girth_32));
if (((gap_36 > 4.2d) || (Math.Abs((J.Yn(q_31, ref S[46]) - J.Yn(p_26, ref S[47]))) > 4d))) { return default(Val);
}
double s_37 = (gap_36 - ((1.6d * ((dx_33 * fx_24) + (dz_34 * fz_25))) / d_35));
if ((s_37 < bs_28)) { _ = (bs_28 = s_37);
_ = (best_27 = J.O(L2, (dx_33 / d_35), (dz_34 / d_35), gap_36));
}
return default(Val);
}
if (!J.T(J.Get(G_22, N.peace, ref S[48]))) { { Arr t9 = J.It(J.Get(G_22, N.gloomlings, ref S[49])); for (int it9 = 0; it9 < t9.n; it9++) { Val g_38 = t9.a[it9];
{ if (!J.T(J.Get(g_38, N.dead, ref S[50]))) { _ = see_29(J.Get(g_38, N.pos, ref S[51]), (Val)((J.T(out double t10, J.Gn(g_38, N.girth, ref S[52])) ? t10 : 0.6d)));
}
} } }
}
Val b_30 = J.Get(self, N.boss, ref S[53]);
if (J.T(b_30)) { _ = see_29(J.M(b_30, N.centre, ref S[54]), J.Get(b_30, N.wide, ref S[55]));
}
return best_27;
}
public static Val Fight_17_step(Val self, Val dt_39, Val pl_40, Val input_41) { _ = J.Set(self, N.dt, ref S[56], dt_39);
if (J.T(J.Get(pl_40, N.grounded, ref S[57]))) { _ = J.Set(self, N.chain, ref S[58], 0d);
_ = J.Set(self, N.air, ref S[59], 0d);
}
_ = J.Set(self, N.buf, ref S[61], (J.N(J.Get(self, N.buf, ref S[60])) - J.N(dt_39)));
_ = J.Set(self, N.win, ref S[63], (J.N(J.Get(self, N.win, ref S[62])) - J.N(dt_39)));
if ((J.T(J.Get(J.Get(input_41, N.pressed, ref S[64]), N.swing, ref S[65])) && !J.T(J.Get(pl_40, N.frozen, ref S[66])))) { _ = J.Set(self, N.buf, ref S[67], 0.24d);
}
if ((J.N(J.Get(self, N.k, ref S[69])) >= 0d)) { Val s_42 = J.GetK(SWING_9, J.Get(self, N.k, ref S[70]));
_ = J.Set(self, N.t, ref S[72], J.Add(J.Get(self, N.t, ref S[71]), dt_39));
if ((!J.T(J.Get(self, N.struck, ref S[73])) && J.Ge(J.Get(self, N.t, ref S[76]), J.Get(s_42, N.at, ref S[77])))) { _ = J.Set(self, N.struck, ref S[78], true);
_ = J.M(self, N.strike, ref S[79], pl_40, s_42);
}
if ((((J.N(J.Get(self, N.t, ref S[82])) >= J.Gn(s_42, N.dur, ref S[83])) || (J.Gn(pl_40, N.dodgeT, ref S[85]) > 0d)) || J.T(J.Get(pl_40, N.pound, ref S[86])))) { _ = J.Set(self, N.win, ref S[91], (((J.N(J.Get(self, N.k, ref S[88])) < 2d) && (J.Gn(pl_40, N.dodgeT, ref S[90]) <= 0d)) ? 0.4d : 0d));
_ = J.Set(self, N.last, ref S[93], J.Get(self, N.k, ref S[92]));
_ = J.Set(self, N.k, ref S[94], (-1d));
}
}
if ((((((((J.N(J.Get(self, N.buf, ref S[96])) > 0d) && (J.N(J.Get(self, N.k, ref S[98])) < 0d)) && (J.Gn(pl_40, N.dodgeT, ref S[100]) <= 0d)) && !J.T(J.Get(pl_40, N.pound, ref S[101]))) && !J.T(J.Get(pl_40, N.frozen, ref S[102]))) && !(J.Gn(pl_40, N.cannonT, ref S[104]) > 0d)) && !J.T(J.Get(pl_40, N.swimming, ref S[105])))) { _ = J.Set(self, N.buf, ref S[106], 0d);
_ = J.Set(self, N.k, ref S[110], ((J.N(J.Get(self, N.win, ref S[108])) > 0d) ? J.Add(J.Get(self, N.last, ref S[109]), (Val)(1d)) : (Val)(0d)));
_ = J.Set(self, N.t, ref S[111], 0d);
_ = J.Set(self, N.struck, ref S[112], false);
Val s_43 = J.GetK(SWING_9, J.Get(self, N.k, ref S[113]));
Val q_44 = J.M(self, N.nearest, ref S[114], pl_40);
_ = J.Set(pl_40, N.gliding, ref S[115], false);
if (J.T(q_44)) { _ = J.Set(pl_40, N.yaw, ref S[118], Lib.Atan2(J.Xn(q_44, ref S[116]), J.Zn(q_44, ref S[117])));
}
Val f_45 = J.M(pl_40, N.facing, ref S[119]);
double push_46 = (J.T(q_44) ? Lib.Max(0d, Lib.Min(11d, ((J.N(J.Get(q_44, N.gap, ref S[120])) - 0.9d) / 0.13d))) : 3.5d);
if (J.T(J.Get(pl_40, N.grounded, ref S[121]))) { _ = J.Set(J.Get(pl_40, N.vel, ref S[124]), N.x, ref S[125], (J.Xn(f_45, ref S[123]) * push_46));
_ = J.Set(J.Get(pl_40, N.vel, ref S[128]), N.z, ref S[129], (J.Zn(f_45, ref S[127]) * push_46));
} else if (((J.N(J.Set(self, N.air, ref S[133], J.N(J.Get(self, N.air, ref S[132])) + 1d)) - 1d) < 3d)) { _ = J.Set(J.Get(pl_40, N.vel, ref S[137]), N.y, ref S[138], Lib.Max(J.Yn(J.Get(pl_40, N.vel, ref S[135]), ref S[136]), 2.5d));
_ = J.Set(pl_40, N.launched, ref S[139], true);
}

_ = J.M(pl_40, N.oneShot, ref S[140], J.Get(s_43, N.anim, ref S[141]), J.Get(s_43, N.dur, ref S[142]), J.Get(s_43, N.sp, ref S[143]));
_ = M_audio.sfx_20((Val)("dodge"), (J.Eq(J.Get(self, N.k, ref S[144]), (Val)(2d)) ? 0.9d : 0.55d));
Val m_47 = J.Get(self, N.slash, ref S[145]);
_ = J.Set(m_47, N.visible, ref S[146], true);
_ = J.M(J.Get(m_47, N.position, ref S[147]), N.set, ref S[148], J.X(J.Get(pl_40, N.pos, ref S[149]), ref S[150]), (J.Yn(J.Get(pl_40, N.pos, ref S[151]), ref S[152]) + 1.05d), J.Z(J.Get(pl_40, N.pos, ref S[153]), ref S[154]));
_ = J.Set(J.Get(m_47, N.userData, ref S[157]), N.yaw, ref S[158], J.Get(pl_40, N.yaw, ref S[156]));
_ = J.Set(J.Get(m_47, N.userData, ref S[160]), N.t, ref S[161], 0d);
_ = J.Set(J.Get(m_47, N.userData, ref S[163]), N.s, ref S[164], s_43);
if (J.T(J.Get(pl_40, N.look, ref S[165]))) { _ = J.M(J.M(J.Get(J.Get(m_47, N.material, ref S[166]), N.color, ref S[167]), N.copy, ref S[168], J.Get(J.Get(pl_40, N.look, ref S[169]), N.col, ref S[170])), N.lerp, ref S[171], J.M(v2c_18, N.set, ref S[172], 16777215d), 0.35d);
}
}
return default(Val);
}
public static Val Fight_17_strike(Val self, Val pl_48, Val s_49) { Val G_50 = J.Get(self, N.G, ref S[173]);
Val p_51 = J.Get(pl_48, N.pos, ref S[174]);
Val f_52 = J.M(J.M(pl_48, N.facing, ref S[175]), N.clone, ref S[176]);
double got_53 = 0d;
_ = J.Set(J.Get(G_50, N.spells, ref S[178]), N.hitKind, ref S[179], "staff");
{ Arr t18 = J.It(J.Get(G_50, N.gloomlings, ref S[180])); for (int it18 = 0; it18 < t18.n; it18++) { Val g_55 = t18.a[it18];
{ if (J.T(J.Get(g_55, N.dead, ref S[181]))) { continue;
}
double dx_56 = (J.Xn(J.Get(g_55, N.pos, ref S[182]), ref S[183]) - J.Xn(p_51, ref S[184]));
double dz_57 = (J.Zn(J.Get(g_55, N.pos, ref S[185]), ref S[186]) - J.Zn(p_51, ref S[187]));
double d_58 = (J.T(out double t19, Lib.Hypot(dx_56, dz_57)) ? t19 : 0.01d);
double dy_59 = (J.Yn(J.Get(g_55, N.pos, ref S[188]), ref S[189]) - J.Yn(p_51, ref S[190]));
if ((((((d_58 - (J.T(out double t21, J.Gn(g_55, N.girth, ref S[193])) ? t21 : 0.6d)) > J.Gn(s_49, N.r, ref S[194])) || (dy_59 > (2.4d + (J.T(out double t23, J.Gn(g_55, N.girth, ref S[196])) ? t23 : 0d)))) || (dy_59 < (-2.6d))) || ((d_58 > 0.9d) && ((((dx_56 * J.Xn(f_52, ref S[200])) + (dz_57 * J.Zn(f_52, ref S[201]))) / d_58) < J.N(J.Get(s_49, N.arc, ref S[202])))))) { continue;
}
if (J.T(J.M(g_55, N.damage, ref S[203], J.Get(s_49, N.n, ref S[204]), p_51, G_50, J.Get(s_49, N.knock, ref S[205]), false))) { got_53++;
} else { _ = (got_53 += 0.5d);
}
if ((J.N(J.Get(s_49, N.n, ref S[207])) > 1d)) { if (J.NN(out Val t24, J.Get(g_55, N.battered, ref S[208]))) { _ = J.CS(t24, g_55, G_50); }
}
} } }
Val b_54 = J.Get(self, N.boss, ref S[209]);
if (J.T(b_54)) { Val c_60 = J.M(b_54, N.centre, ref S[210]);
double dx_61 = (J.Xn(c_60, ref S[211]) - J.Xn(p_51, ref S[212]));
double dz_62 = (J.Zn(c_60, ref S[213]) - J.Zn(p_51, ref S[214]));
double d_63 = (J.T(out double t25, Lib.Hypot(dx_61, dz_62)) ? t25 : 0.01d);
if (((((d_63 - J.N(J.Get(b_54, N.wide, ref S[217]))) < J.Gn(s_49, N.r, ref S[218])) && (Math.Abs(((J.Yn(c_60, ref S[222]) - J.Yn(p_51, ref S[223])) - 1d)) < J.N(J.Add(J.Get(b_54, N.wide, ref S[224]), (Val)(2.6d))))) && ((((dx_61 * J.Xn(f_52, ref S[228])) + (dz_62 * J.Zn(f_52, ref S[229]))) / d_63) > (J.N(J.Get(s_49, N.arc, ref S[230])) - 0.2d)))) { _ = J.M(v_11, N.set, ref S[231], (J.Xn(p_51, ref S[232]) + ((dx_61 / d_63) * Lib.Min(d_63, 1.8d))), (J.Yn(p_51, ref S[233]) + 1.3d), (J.Zn(p_51, ref S[234]) + ((dz_62 / d_63) * Lib.Min(d_63, 1.8d))));
_ = J.M(b_54, N.struck, ref S[235], J.Get(s_49, N.n, ref S[236]), J.M(v_11, N.clone, ref S[237]));
got_53++;
}
}
{ Arr t26 = J.It(J.Get(G_50, N.extras, ref S[238])); for (int it26 = 0; it26 < t26.n; it26++) { Val m_64 = t26.a[it26];
{ if (J.T((J.NN(out Val t27, J.Get(m_64, N.staffHit, ref S[239])) ? J.CS(t27, m_64, p_51, f_52, J.Get(s_49, N.r, ref S[240]), J.Get(s_49, N.n, ref S[241])) : default(Val)))) { got_53++;
}
} } }
_ = J.Set(J.Get(G_50, N.spells, ref S[243]), N.hitKind, ref S[244], Val.Null);
if (J.T(J.M(self, N.bat, ref S[245], pl_48, f_52, (J.Gn(s_49, N.r, ref S[246]) + 1.2d)))) { got_53++;
}
if (J.T(got_53)) { _ = J.M(G_50, N.hitStop, ref S[247], ((J.N(J.Get(s_49, N.n, ref S[249])) > 1d) ? 0.1d : 0.045d));
_ = J.M(G_50, N.shake, ref S[250], ((J.N(J.Get(s_49, N.n, ref S[252])) > 1d) ? 0.3d : 0.12d));
_ = M_input.rumble_8(((J.N(J.Get(s_49, N.n, ref S[254])) > 1d) ? 0.8d : 0.4d), 0.4d, ((J.N(J.Get(s_49, N.n, ref S[256])) > 1d) ? 160d : 70d));
}
return default(Val);
}
public static Val Fight_17_bat(Val self, Val pl_65, Val f_66, Val r_67) { Val p_69 = default(Val);
double n_70 = default(double);
Val G_68 = J.Get(self, N.G, ref S[257]);
p_69 = J.Get(pl_65, N.pos, ref S[258]);
n_70 = 0d;
Val turn_71(Val o_74, Val to_75) { if (((J.T(J.Get(o_74, N.back, ref S[259])) || (Lib.Hypot((J.Xn(J.Get(o_74, N.pos, ref S[266]), ref S[267]) - J.Xn(p_69, ref S[268])), (J.Zn(J.Get(o_74, N.pos, ref S[269]), ref S[270]) - J.Zn(p_69, ref S[271]))) > J.N(r_67))) || (Math.Abs(((J.Yn(J.Get(o_74, N.pos, ref S[275]), ref S[276]) - J.Yn(p_69, ref S[277])) - 1d)) > 2.4d))) { return default(Val);
}
double sp_76 = Lib.Max(22d, (J.N(J.M(J.Get(o_74, N.vel, ref S[278]), N.length, ref S[279])) * 1.7d));
if (J.T(to_75)) { _ = J.M(J.M(J.M(v_11, N.copy, ref S[280], to_75), N.sub, ref S[281], J.Get(o_74, N.pos, ref S[282])), N.normalize, ref S[283]);
} else { _ = J.M(v_11, N.copy, ref S[284], f_66);
}
_ = J.M(J.M(J.Get(o_74, N.vel, ref S[285]), N.copy, ref S[286], v_11), N.multiplyScalar, ref S[287], sp_76);
_ = J.Set(o_74, N.back, ref S[288], true);
_ = J.Set(o_74, N.g, ref S[289], 0d);
_ = J.Set(o_74, N.life, ref S[290], 2.5d);
n_70++;
_ = M_fx.burst_22(J.Get(o_74, N.pos, ref S[291]), J.O(L3, 18d, 16773320d, 7d, 0.35d, 0.4d));
return default(Val);
}
{ Arr t29 = J.It(J.Get(self, N.shots, ref S[292])); for (int it29 = 0; it29 < t29.n; it29++) { Val o_77 = t29.a[it29];
{ _ = turn_71(o_77, ((J.T(J.Get(o_77, N.by, ref S[293])) && !J.T(J.Get(J.Get(o_77, N.by, ref S[294]), N.dead, ref S[295]))) ? J.M(J.M(v2_12, N.copy, ref S[296], J.Get(J.Get(o_77, N.by, ref S[297]), N.pos, ref S[298])), N.setY, ref S[299], (J.Yn(J.Get(J.Get(o_77, N.by, ref S[300]), N.pos, ref S[301]), ref S[302]) + 0.8d)) : Val.Null));
} } }
Val b_72 = J.Get(self, N.boss, ref S[303]);
if (J.T(b_72)) { { Arr t30 = J.It(J.Get(b_72, N.orbs, ref S[304])); for (int it30 = 0; it30 < t30.n; it30++) { Val o_78 = t30.a[it30];
{ _ = turn_71(o_78, J.M(b_72, N.centre, ref S[305]));
} } }
}
Val h_73 = J.Get(G_68, N.hush, ref S[306]);
if ((J.T(h_73) && J.T(J.Len(J.Get(h_73, N.orbs, ref S[307]))))) { { Arr t31 = J.It(J.Get(h_73, N.orbs, ref S[308])); for (int it31 = 0; it31 < t31.n; it31++) { Val o_79 = t31.a[it31];
{ _ = turn_71(o_79, J.Get(h_73, N.pos, ref S[309]));
} } }
}
if (J.T(n_70)) { _ = M_audio.sfx_20((Val)("clang"), default(Val));
_ = J.M(G_68, N.slowMo, ref S[310], 0.12d);
}
return (Val)(n_70);
}
public static Val Fight_17_shoot(Val self, Val by_80, Val from_81, Val to_82, Val speed_83, Val color_84, Val p10_5) { Val arc_85 = J.Def(p10_5) ? p10_5 : (Val)(0d);
Val m_86 = (Val)new Three.Mesh(orbGeo_14, (J.NN(out Val t32, J.GetK(mats_15, color_84)) ? t32 : (Val)J.SetK(mats_15, color_84, (Val)new Three.MeshBasicMaterial(J.O(L4, color_84)))));
_ = J.M(m_86, N.add, ref S[311], M_fx.glowSprite_24(color_84, 2.2d, 0.6d));
_ = J.Set(J.Get(m_86, N.userData, ref S[313]), N.global, ref S[314], true);
_ = J.M(J.Get(J.Get(self, N.G, ref S[315]), N.scene, ref S[316]), N.add, ref S[317], m_86);
Val vel_87 = J.M(J.M(to_82, N.clone, ref S[318]), N.sub, ref S[319], from_81);
double d_88 = J.N(J.M(vel_87, N.length, ref S[320]));
_ = J.M(J.M(vel_87, N.normalize, ref S[321]), N.multiplyScalar, ref S[322], speed_83);
if (J.T(arc_85)) { _ = J.Set(vel_87, N.y, ref S[324], (J.Yn(vel_87, ref S[323]) + ((J.N(arc_85) * d_88) / J.N(speed_83))));
}
_ = J.M(J.Get(self, N.shots, ref S[325]), N.push, ref S[326], J.O(L5, m_86, J.M(from_81, N.clone, ref S[327]), vel_87, 4d, color_84, (J.T(arc_85) ? (2d * J.N(arc_85)) : 0d), by_80));
_ = M_audio.sfx_20((Val)("tide"), 0.6d);
return default(Val);
}
public static Val Fight_17_drop(Val self, Val i_89) { Val o_90 = J.GetK(J.Get(self, N.shots, ref S[328]), i_89);
if (!J.T(J.Get(o_90, N.back, ref S[329]))) { if (J.NN(out Val t34, J.Get(o_90, N.end, ref S[330]))) { _ = J.CS(t34, o_90, J.Get(o_90, N.pos, ref S[331])); }
}
_ = M_fx.burst_22(J.Get(o_90, N.pos, ref S[332]), J.O(L3, 12d, J.Get(o_90, N.color, ref S[333]), 5d, 0.4d, 0.4d));
_ = J.M(J.Get(J.Get(self, N.G, ref S[334]), N.scene, ref S[335]), N.remove, ref S[336], J.Get(o_90, N.mesh, ref S[337]));
_ = J.M(J.Get(self, N.shots, ref S[338]), N.splice, ref S[339], i_89, 1d);
return default(Val);
}
public static Val Fight_17_stomp(Val self, Val pl_91) { Val G_92 = J.Get(self, N.G, ref S[340]);
Val p_93 = J.Get(pl_91, N.pos, ref S[341]);
double vy_94 = J.Yn(J.Get(pl_91, N.vel, ref S[342]), ref S[343]);
if ((((((vy_94 > (-2.6d)) || J.T(J.Get(pl_91, N.grounded, ref S[344]))) || J.T(J.Get(pl_91, N.pound, ref S[345]))) || J.T(J.Get(pl_91, N.gliding, ref S[346]))) || J.T(J.Get(G_92, N.peace, ref S[347])))) { return (Val)(false);
}
Val near_95 = Val.Null;
double nd_96 = 2.6d;
{ Arr t35 = J.It(J.Get(G_92, N.gloomlings, ref S[348])); for (int it35 = 0; it35 < t35.n; it35++) { Val g_97 = t35.a[it35];
{ if (((((J.T(J.Get(g_97, N.dead, ref S[349])) || J.T(J.Get(g_97, N.boss, ref S[350]))) || J.T(J.Get(g_97, N.noStomp, ref S[351]))) || (J.Yn(p_93, ref S[355]) < (J.Yn(J.Get(g_97, N.pos, ref S[356]), ref S[357]) + 1d))) || (J.Yn(p_93, ref S[361]) > (J.Yn(J.Get(g_97, N.pos, ref S[362]), ref S[363]) + 6d)))) { continue;
}
double d_98 = Lib.Hypot((J.Xn(J.Get(g_97, N.pos, ref S[364]), ref S[365]) - J.Xn(p_93, ref S[366])), (J.Zn(J.Get(g_97, N.pos, ref S[367]), ref S[368]) - J.Zn(p_93, ref S[369])));
if ((d_98 < nd_96)) { _ = (nd_96 = d_98);
_ = (near_95 = g_97);
}
} } }
if (((J.T(near_95) && !J.T(J.Get(near_95, N.hat, ref S[370]))) && (nd_96 > 0.25d))) { double dx_99 = (J.Xn(J.Get(near_95, N.pos, ref S[371]), ref S[372]) - J.Xn(p_93, ref S[373]));
double dz_100 = (J.Zn(J.Get(near_95, N.pos, ref S[374]), ref S[375]) - J.Zn(p_93, ref S[376]));
double k_101 = Lib.Min(1d, (J.N(J.Get(self, N.dt, ref S[377])) * 9d));
double s_102 = Lib.Min(6d, (nd_96 * 6d));
_ = J.Set(J.Tmp(out Val t36, J.Get(pl_91, N.vel, ref S[378])), N.x, ref S[382], (J.Xn(t36, ref S[379]) + ((((dx_99 / nd_96) * s_102) - J.Xn(J.Get(pl_91, N.vel, ref S[380]), ref S[381])) * k_101)));
_ = J.Set(J.Tmp(out Val t37, J.Get(pl_91, N.vel, ref S[383])), N.z, ref S[387], (J.Zn(t37, ref S[384]) + ((((dz_100 / nd_96) * s_102) - J.Zn(J.Get(pl_91, N.vel, ref S[385]), ref S[386])) * k_101)));
}
{ Arr t38 = J.It(J.Get(G_92, N.gloomlings, ref S[388])); for (int it38 = 0; it38 < t38.n; it38++) { Val g_103 = t38.a[it38];
{ if (((J.T(J.Get(g_103, N.dead, ref S[389])) || J.T(J.Get(g_103, N.boss, ref S[390]))) || J.T(J.Get(g_103, N.noStomp, ref S[391])))) { continue;
}
Val tall_104 = (J.T(out Val t39, J.Get(g_103, N.tall, ref S[392])) ? t39 : (Val)(1.5d));
double dy_105 = (J.Yn(p_93, ref S[393]) - J.Yn(J.Get(g_103, N.pos, ref S[394]), ref S[395]));
if ((((dy_105 < (J.N(tall_104) * 0.45d)) || (dy_105 > J.N(J.Add(tall_104, (Val)(0.4d))))) || (Lib.Hypot((J.Xn(p_93, ref S[403]) - J.Xn(J.Get(g_103, N.pos, ref S[404]), ref S[405])), (J.Zn(p_93, ref S[406]) - J.Zn(J.Get(g_103, N.pos, ref S[407]), ref S[408]))) > ((J.T(out double t41, J.Gn(g_103, N.girth, ref S[409])) ? t41 : 0.6d) + 0.75d)))) { continue;
}
Val up_106() { _ = J.Set(J.Get(pl_91, N.vel, ref S[412]), N.y, ref S[413], (J.NN(out Val t43, J.Get(pl_91, N.springy, ref S[411])) ? t43 : (Val)(15d)));
_ = J.Set(pl_91, N.launched, ref S[414], true);
_ = J.Set(pl_91, N.longJ, ref S[415], false);
_ = J.Set(pl_91, N.airDodged, ref S[416], false);
_ = J.Set(pl_91, N.airDodges, ref S[417], 0d);
_ = J.Set(pl_91, N.jumpsUsed, ref S[418], 0d);
_ = J.Set(pl_91, N.gustJumped, ref S[419], false);
_ = J.Set(pl_91, N.airT, ref S[420], 0.1d);
_ = J.Set(pl_91, N.coyote, ref S[421], 0d);
return default(Val);
}
if (J.T((J.NN(out Val t44, J.Get(g_103, N.spiked, ref S[422])) ? J.CS(t44, g_103, G_92) : default(Val)))) { _ = up_106();
_ = J.Set(pl_91, N.iframes, ref S[424], Lib.Min(J.Gn(pl_91, N.iframes, ref S[423]), 0d));
_ = J.M(pl_91, N.hurt, ref S[425], J.Get(g_103, N.pos, ref S[426]), G_92);
return (Val)(true);
}
Val spore_107 = (J.NN(out Val t45, J.Get(G_92, N.charms, ref S[427])) ? J.M(t45, N.on, ref S[428], "spore") : default(Val));
_ = (J.N(J.Set(self, N.chain, ref S[430], J.N(J.Get(self, N.chain, ref S[429])) + 1d)) - 1d);
_ = J.Set(pl_91, N.iframes, ref S[432], Lib.Max(J.Gn(pl_91, N.iframes, ref S[431]), 0.22d));
_ = up_106();
if (J.T(spore_107)) { _ = J.Set(J.Get(pl_91, N.vel, ref S[434]), N.y, ref S[435], 18d);
}
if ((J.N(J.Get(self, N.chain, ref S[437])) > 1d)) { _ = J.Set(g_103, N.reward, ref S[440], J.Add((J.NN(out Val t47, J.Get(g_103, N.reward, ref S[438])) ? t47 : (Val)(3d)), J.Get(self, N.chain, ref S[439])));
_ = M_audio.sfx_20((Val)("chime"), default(Val));
}
_ = J.Set(J.Get(G_92, N.spells, ref S[442]), N.hitKind, ref S[443], "stomp");
_ = J.M(g_103, N.damage, ref S[444], (J.T(spore_107) ? (STOMP_10 * 2d) : STOMP_10), J.M(v_11, N.copy, ref S[445], J.Get(g_103, N.pos, ref S[446])), G_92, 0.5d, false);
_ = J.Set(J.Get(G_92, N.spells, ref S[448]), N.hitKind, ref S[449], Val.Null);
if (!J.T(J.Get(g_103, N.dead, ref S[450]))) { _ = J.Set(g_103, N.stun, ref S[452], Lib.Max(J.Gn(g_103, N.stun, ref S[451]), 0.5d));
}
_ = M_audio.sfx_20((Val)("pop"), default(Val));
_ = M_input.rumble_8(0.5d, 0.3d, 90d);
_ = J.M(G_92, N.hitStop, ref S[453], 0.05d);
_ = M_fx.burst_22(p_93, J.O(L6, (14d + (J.N(J.Get(self, N.chain, ref S[454])) * 4d)), (J.T(spore_107) ? 14196991d : 16773320d), 4d, 0.4d, 0.4d, true));
return (Val)(true);
} } }
return (Val)(false);
}
public static Val Fight_17_muted(Val self, Val p_108) { { Arr t50 = J.It(J.Get(J.Get(self, N.G, ref S[455]), N.gloomlings, ref S[456])); for (int it50 = 0; it50 < t50.n; it50++) { Val g_109 = t50.a[it50];
{ if (((((J.T(J.Get(g_109, N.hush, ref S[457])) && !J.T(J.Get(g_109, N.dead, ref S[458]))) && (J.Gn(g_109, N.stun, ref S[460]) <= 0d)) && (Lib.Hypot((J.Xn(J.Get(g_109, N.pos, ref S[468]), ref S[469]) - J.Xn(p_108, ref S[470])), (J.Zn(J.Get(g_109, N.pos, ref S[471]), ref S[472]) - J.Zn(p_108, ref S[473]))) < J.N(J.Get(g_109, N.hush, ref S[474])))) && (Math.Abs((J.Yn(J.Get(g_109, N.pos, ref S[478]), ref S[479]) - J.Yn(p_108, ref S[480]))) < 6d))) { return g_109;
}
} } }
return Val.Null;
}
public static Val Fight_17_toss(Val self, Val o_110, Val p15_1) { Val up_111 = J.Def(p15_1) ? p15_1 : (Val)(5d);
Val p_112 = J.Get(J.Get(J.Get(self, N.G, ref S[481]), N.player, ref S[482]), N.pos, ref S[483]);
_ = J.M(o_110, N.updateWorldMatrix, ref S[484], true, false);
_ = J.M(J.Get(o_110, N.matrixWorld, ref S[485]), N.decompose, ref S[486], v_11, q0_13, v2_12);
Val at_113 = J.M(v_11, N.clone, ref S[487]);
Val s_114 = J.M(v2_12, N.clone, ref S[488]);
_ = J.M(J.Get(J.Get(self, N.G, ref S[489]), N.scene, ref S[490]), N.add, ref S[491], o_110);
_ = J.M(J.Get(o_110, N.position, ref S[492]), N.copy, ref S[493], at_113);
_ = J.M(J.Get(o_110, N.quaternion, ref S[494]), N.copy, ref S[495], q0_13);
_ = J.M(J.Get(o_110, N.scale, ref S[496]), N.copy, ref S[497], s_114);
_ = J.Set(J.Get(o_110, N.userData, ref S[499]), N.global, ref S[500], true);
_ = J.M(J.M(v_11, N.set, ref S[501], (J.Xn(at_113, ref S[502]) - J.Xn(p_112, ref S[503])), 0d, (J.Zn(at_113, ref S[504]) - J.Zn(p_112, ref S[505]))), N.normalize, ref S[506]);
_ = J.M(J.Get(self, N.bits, ref S[507]), N.push, ref S[508], J.O(L7, o_110, (Val)new Three.Vector3((J.Xn(v_11, ref S[509]) * 7d), J.Add(up_111, (Val)(3d)), (J.Zn(v_11, ref S[510]) * 7d)), 0d, s_114, (4d + (Lib.Random() * 6d))));
return default(Val);
}
public static Val Fight_17_update(Val self, Val dt_115) { { double i_119 = (J.Len(J.Get(self, N.bits, ref S[511])) - 1d);
for (; (i_119 >= 0d); i_119--) { { Val b_120 = J.At(J.Get(self, N.bits, ref S[512]), i_119);
Val o_121 = J.Get(b_120, N.o, ref S[513]);
_ = J.Set(b_120, N.t, ref S[515], J.Add(J.Get(b_120, N.t, ref S[514]), dt_115));
_ = J.Set(J.Tmp(out Val t52, J.Get(b_120, N.vel, ref S[516])), N.y, ref S[518], (J.Yn(t52, ref S[517]) - (22d * J.N(dt_115))));
_ = J.M(J.Get(o_121, N.position, ref S[519]), N.addScaledVector, ref S[520], J.Get(b_120, N.vel, ref S[521]), dt_115);
double gy_122 = (M_world.groundAt_145(J.Xn(J.Get(o_121, N.position, ref S[522]), ref S[523]), J.Zn(J.Get(o_121, N.position, ref S[524]), ref S[525]), (J.Yn(J.Get(o_121, N.position, ref S[526]), ref S[527]) + 1.5d)) + 0.3d);
if (((J.Yn(J.Get(o_121, N.position, ref S[530]), ref S[531]) < gy_122) && (J.Yn(J.Get(b_120, N.vel, ref S[534]), ref S[535]) < 0d))) { _ = J.Set(J.Get(o_121, N.position, ref S[537]), N.y, ref S[538], gy_122);
_ = J.M(J.Get(b_120, N.vel, ref S[539]), N.set, ref S[540], (J.Xn(J.Get(b_120, N.vel, ref S[541]), ref S[542]) * 0.5d), (J.Yn(J.Get(b_120, N.vel, ref S[543]), ref S[544]) * (-0.4d)), (J.Zn(J.Get(b_120, N.vel, ref S[545]), ref S[546]) * 0.5d));
_ = J.Set(b_120, N.r, ref S[548], (J.Gn(b_120, N.r, ref S[547]) * 0.5d));
if ((J.N(J.Get(b_120, N.t, ref S[550])) < 1.4d)) { _ = M_audio.sfx_20((Val)("thud"), 0.3d);
}
}
_ = J.Set(J.Tmp(out Val t54, J.Get(o_121, N.rotation, ref S[551])), N.x, ref S[554], (J.Xn(t54, ref S[552]) + (J.Gn(b_120, N.r, ref S[553]) * J.N(dt_115))));
_ = J.Set(J.Tmp(out Val t55, J.Get(o_121, N.rotation, ref S[555])), N.z, ref S[558], (J.Zn(t55, ref S[556]) + ((J.Gn(b_120, N.r, ref S[557]) * 0.7d) * J.N(dt_115))));
if ((J.N(J.Get(b_120, N.t, ref S[560])) > 1.6d)) { _ = J.M(J.M(J.Get(o_121, N.scale, ref S[561]), N.copy, ref S[562], J.Get(b_120, N.s, ref S[563])), N.multiplyScalar, ref S[564], Lib.Max(0.01d, (1d - ((J.N(J.Get(b_120, N.t, ref S[565])) - 1.6d) * 3d))));
}
if ((J.N(J.Get(b_120, N.t, ref S[567])) > 1.92d)) { _ = J.M(J.Get(J.Get(self, N.G, ref S[568]), N.scene, ref S[569]), N.remove, ref S[570], o_121);
_ = J.M(J.Get(self, N.bits, ref S[571]), N.splice, ref S[572], i_119, 1d);
}
} } }
Val G_116 = J.Get(self, N.G, ref S[573]);
Val pl_117 = J.Get(G_116, N.player, ref S[574]);
Val m_118 = J.Get(self, N.slash, ref S[575]);
if (J.T(J.Get(m_118, N.visible, ref S[576]))) { Val u_123 = J.Get(m_118, N.userData, ref S[577]);
Val s_124 = J.Get(u_123, N.s, ref S[578]);
double k_125 = (J.N(J.Set(u_123, N.t, ref S[580], J.Add(J.Get(u_123, N.t, ref S[579]), dt_115))) / (J.Gn(s_124, N.dur, ref S[581]) * 0.72d));
bool big_126 = (J.N(J.Get(s_124, N.n, ref S[583])) > 1d);
if ((k_125 >= 1d)) { _ = J.Set(m_118, N.visible, ref S[584], false);
} else { _ = J.M(J.Get(m_118, N.position, ref S[585]), N.set, ref S[586], J.X(J.Get(pl_117, N.pos, ref S[587]), ref S[588]), (J.Yn(J.Get(pl_117, N.pos, ref S[589]), ref S[590]) + 1.05d), J.Z(J.Get(pl_117, N.pos, ref S[591]), ref S[592]));
_ = J.Set(J.Get(m_118, N.rotation, ref S[596]), N.y, ref S[597], (((J.Gn(u_123, N.yaw, ref S[594]) - (Math.PI / 2d)) - 1.25d) + (J.N(J.Get(s_124, N.turn, ref S[595])) * (big_126 ? (k_125 * 6.3d) : ((k_125 - 0.5d) * 2.4d)))));
_ = J.M(J.Get(m_118, N.scale, ref S[598]), N.setScalar, ref S[599], (big_126 ? 1.2d : 0.95d));
_ = J.Set(J.Get(m_118, N.material, ref S[601]), N.opacity, ref S[602], ((0.75d * (1d - k_125)) * Lib.Min(1d, (k_125 * 8d))));
}
}
{ double i_127 = (J.Len(J.Get(self, N.shots, ref S[603])) - 1d);
for (; (i_127 >= 0d); i_127--) { { Val o_128 = J.At(J.Get(self, N.shots, ref S[604]), i_127);
_ = J.Set(o_128, N.life, ref S[606], (J.Gn(o_128, N.life, ref S[605]) - J.N(dt_115)));
_ = J.Set(J.Tmp(out Val t58, J.Get(o_128, N.vel, ref S[607])), N.y, ref S[610], (J.Yn(t58, ref S[608]) - (J.N(J.Get(o_128, N.g, ref S[609])) * J.N(dt_115))));
_ = J.M(J.Get(o_128, N.pos, ref S[611]), N.addScaledVector, ref S[612], J.Get(o_128, N.vel, ref S[613]), dt_115);
_ = J.M(J.Get(J.Get(o_128, N.mesh, ref S[614]), N.position, ref S[615]), N.copy, ref S[616], J.Get(o_128, N.pos, ref S[617]));
if ((Lib.Random() < (J.N(dt_115) * 30d))) { _ = M_fx.spawn_19(J.Get(o_128, N.pos, ref S[618]), J.O(L8, 0d, 0.5d, 0d), J.O(L9, (J.T(J.Get(o_128, N.back, ref S[619])) ? (Val)(16773320d) : J.Get(o_128, N.color, ref S[620])), 0.35d, 0.35d));
}
if (J.T(J.Get(o_128, N.back, ref S[621]))) { Val hit_129 = Val.Null;
{ Arr t59 = J.It(J.Get(G_116, N.gloomlings, ref S[622])); for (int it59 = 0; it59 < t59.n; it59++) { Val g_130 = t59.a[it59];
{ if (((!J.T(J.Get(g_130, N.dead, ref S[623])) && (Lib.Hypot((J.Xn(J.Get(g_130, N.pos, ref S[633]), ref S[634]) - J.Xn(J.Get(o_128, N.pos, ref S[635]), ref S[636])), (J.Zn(J.Get(g_130, N.pos, ref S[637]), ref S[638]) - J.Zn(J.Get(o_128, N.pos, ref S[639]), ref S[640]))) < (1.1d + (J.T(out double t61, J.Gn(g_130, N.girth, ref S[641])) ? t61 : 0.6d)))) && (Math.Abs(((J.Yn(J.Get(g_130, N.pos, ref S[647]), ref S[648]) + 0.8d) - J.Yn(J.Get(o_128, N.pos, ref S[649]), ref S[650]))) < (2.2d + (J.T(out double t63, J.Gn(g_130, N.girth, ref S[651])) ? t63 : 0d))))) { _ = (hit_129 = g_130);
break;
}
} } }
if (J.T(hit_129)) { _ = J.Set(hit_129, N.returned, ref S[652], true);
_ = J.M(hit_129, N.damage, ref S[653], 3d, J.Get(o_128, N.pos, ref S[654]), G_116, 9d, false);
_ = J.Set(hit_129, N.returned, ref S[655], false);
_ = J.M(self, N.drop, ref S[656], i_127);
continue;
}
} else if ((!J.T(J.Get(G_116, N.peace, ref S[657])) && (J.N(J.M(J.Get(o_128, N.pos, ref S[667]), N.distanceTo, ref S[668], J.M(v_11, N.set, ref S[669], J.X(J.Get(pl_117, N.pos, ref S[670]), ref S[671]), (J.Yn(J.Get(pl_117, N.pos, ref S[672]), ref S[673]) + 1d), J.Z(J.Get(pl_117, N.pos, ref S[674]), ref S[675])))) < 1.15d))) { _ = J.M(pl_117, N.hurt, ref S[676], J.Get(o_128, N.pos, ref S[677]), G_116);
_ = J.M(self, N.drop, ref S[678], i_127);
continue;
}

if (((((J.Gn(o_128, N.life, ref S[680]) <= 0d) || !J.Eq(J.Get(G_116, N.level, ref S[681]), (J.NN(out Val t66, J.Get(o_128, N.lv, ref S[682])) ? t66 : (Val)J.Set(o_128, N.lv, ref S[684], J.Get(G_116, N.level, ref S[683]))))) || (J.Yn(J.Get(o_128, N.pos, ref S[693]), ref S[694]) < (M_world.groundAt_145(J.Xn(J.Get(o_128, N.pos, ref S[695]), ref S[696]), J.Zn(J.Get(o_128, N.pos, ref S[697]), ref S[698]), (J.Yn(J.Get(o_128, N.pos, ref S[699]), ref S[700]) + 2d)) + 0.15d))) || J.T(J.M(self, N.wall, ref S[701], J.Get(o_128, N.pos, ref S[702]))))) { _ = J.M(self, N.drop, ref S[703], i_127);
}
} } }
return default(Val);
}
public static Val Fight_17_wall(Val self, Val q_131) { { Arr t67 = J.It(M_world.colliders_155); for (int it67 = 0; it67 < t67.n; it67++) { Val c_132 = t67.a[it67];
{ if ((((!J.T(J.Get(c_132, N.camOnly, ref S[704])) && (J.Yn(q_131, ref S[707]) < J.N(J.Get(c_132, N.top, ref S[708])))) && (J.Yn(q_131, ref S[711]) > J.N((J.NN(out Val t69, J.Get(c_132, N.bottom, ref S[712])) ? t69 : (Val)((-1000000000d)))))) && ((Math.Pow((J.Xn(q_131, ref S[718]) - J.Xn(c_132, ref S[719])), 2d) + Math.Pow((J.Zn(q_131, ref S[720]) - J.Zn(c_132, ref S[721])), 2d)) < Math.Pow((J.Gn(c_132, N.r, ref S[722]) + 0.25d), 2d)))) { return (Val)(true);
}
} } }
{ Arr t70 = J.It(J.Get(J.Get(self, N.G, ref S[723]), N.platforms, ref S[724])); for (int it70 = 0; it70 < t70.n; it70++) { Val c_133 = t70.a[it70];
{ if (((((J.T(J.Get(c_133, N.solid, ref S[725])) && !J.Eq(J.Get(c_133, N.@base, ref S[726]), default(Val))) && (J.Yn(q_131, ref S[729]) < J.N(J.Add(J.Get(c_133, N.top, ref S[730]), (Val)(0.2d))))) && (J.Yn(q_131, ref S[733]) > (J.N(J.Get(c_133, N.@base, ref S[734])) - 0.5d))) && ((Math.Pow((J.Xn(q_131, ref S[740]) - J.Xn(c_133, ref S[741])), 2d) + Math.Pow((J.Zn(q_131, ref S[742]) - J.Zn(c_133, ref S[743])), 2d)) < Math.Pow((J.Gn(c_133, N.r, ref S[744]) + 0.3d), 2d)))) { return (Val)(true);
}
} } }
return (Val)(false);
}
}
}
