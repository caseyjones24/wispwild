// Written by unity/tools/translate from src/fall.js. Do not edit: change the browser game and run the tool again.
#pragma warning disable
using System;
using Unity.IL2CPP.CompilerServices;

namespace Wisp.Js {
[Il2CppSetOption(Option.NullChecks, false), Il2CppSetOption(Option.ArrayBoundsChecks, false)]
public static class M_fall {
static readonly Site[] S = new Site[378];
static readonly Lit L0 = new Lit(N.color, N.transparent, N.opacity, N.depthWrite, N.fog, N.blending);
static readonly Lit L1 = new Lit(N.color, N.fog);
static readonly Lit L2 = new Lit(N.m, N.kind, N.x, N.z, N.y);
static readonly Lit L3 = new Lit(N.pos, N.at, N.fov);
static readonly Lit L4 = new Lit(N.n, N.color, N.speed, N.life, N.size);
static readonly Lit L5 = new Lit(N.x, N.y, N.z);
static readonly Lit L6 = new Lit(N.color, N.life, N.size, N.drag);
public static Val v_7;
public static double R_8;
public static readonly Cls Fall_10 = new Cls("Fall");
internal static bool begun;
// As before the first start: nothing of the last one is held on to.
public static void Again() { begun = false; v_7 = default(Val); R_8 = default(double); }
public static void Init() { if (begun) return; begun = true;
M_fx.Init();
M_audio.Init();
M_input.Init();
Main();
}
static Val Main() { Val self = default(Val);
v_7 = (Val)new Three.Vector3();
R_8 = 13d;
Fall_10.Setup(default(Val));
Fall_10.ctor = (Fn)J.F2(Fall_10_ctor).o;
Fall_10.Method(N.start, J.F0(Fall_10_start));
Fall_10.Method(N.add, J.F4(Fall_10_add));
Fall_10.Method(N.view, J.F1(Fall_10_view));
Fall_10.Method(N.swing, J.F2(Fall_10_swing));
Fall_10.Method(N.end, J.F0(Fall_10_end));
return default(Val);
}
public static Val Fall_10_ctor(Val self, Val G_14, Val o_15) { _ = J.Set(self, N.G, ref S[0], G_14);
_ = J.Set(self, N.o, ref S[1], o_15);
_ = J.Set(self, N.on, ref S[2], false);
_ = J.Set(self, N.t, ref S[3], 0d);
_ = J.Set(self, N.grp, ref S[4], (Val)new Three.Group());
_ = J.Set(J.Get(J.Get(self, N.grp, ref S[7]), N.userData, ref S[8]), N.global, ref S[9], true);
_ = J.Set(self, N.things, ref S[10], J.A());
_ = J.Set(self, N.streaks, ref S[11], J.A());
Val sm_16 = (Val)new Three.MeshBasicMaterial(J.O(L0, 13623551d, true, 0.28d, false, false, Three.AdditiveBlending));
Val sg_17 = (Val)new Three.BoxGeometry(0.05d, 6d, 0.05d);
{ double i_18 = 0d;
for (; (i_18 < 46d); i_18++) { { Val m_19 = (Val)new Three.Mesh(sg_17, sm_16);
_ = J.Set(J.Get(m_19, N.userData, ref S[13]), N.crisp, ref S[14], true);
double a_20 = (i_18 * 2.4d);
double r_21 = (5d + ((i_18 * 7d) % 23d));
_ = J.M(J.Get(m_19, N.position, ref S[15]), N.set, ref S[16], (Lib.Cos(a_20) * r_21), (((i_18 * 13d) % 90d) - 60d), (Lib.Sin(a_20) * r_21));
_ = J.M(J.Get(self, N.streaks, ref S[17]), N.push, ref S[18], m_19);
_ = J.M(J.Get(self, N.grp, ref S[19]), N.add, ref S[20], m_19);
} } }
_ = J.Set(self, N.puffs, ref S[21], J.A());
{ double i_22 = 0d;
for (; (i_22 < 14d); i_22++) { { Val m_23 = M_fx.glowSprite_24((Val)(9082040d), (16d + ((i_22 % 4d) * 6d)), 0.13d);
double a_24 = (i_22 * 1.7d);
_ = J.M(J.Get(m_23, N.position, ref S[22]), N.set, ref S[23], (Lib.Cos(a_24) * (15d + ((i_22 % 5d) * 5d))), ((i_22 * 9d) - 90d), (Lib.Sin(a_24) * (15d + ((i_22 % 5d) * 5d))));
_ = J.M(J.Get(self, N.puffs, ref S[24]), N.push, ref S[25], m_23);
_ = J.M(J.Get(self, N.grp, ref S[26]), N.add, ref S[27], m_23);
} } }
_ = J.Set(self, N.ringG, ref S[29], J.M((Val)new Three.TorusGeometry(2.7d, 0.16d, 8d, 40d), N.rotateX, ref S[28], (Math.PI / 2d)));
_ = J.Set(self, N.ringM, ref S[30], (Val)new Three.MeshBasicMaterial(J.O(L1, 16765024d, false)));
_ = J.Set(self, N.lumpG, ref S[31], (Val)new Three.IcosahedronGeometry(1.25d, 1d));
_ = J.Set(self, N.lumpM, ref S[34], (Val)new Three.MeshBasicMaterial(J.O(L1, (J.T(out Val t3, J.Get(J.Get(self, N.o, ref S[32]), N.col, ref S[33])) ? t3 : (Val)(5913232d)), false)));
return default(Val);
}
public static Val Fall_10_start(Val self) { Val G_25 = J.Get(self, N.G, ref S[35]);
Val pl_26 = J.Get(G_25, N.player, ref S[36]);
_ = J.Set(self, N.on, ref S[37], true);
_ = J.Set(self, N.t, ref S[38], 0d);
_ = J.Set(self, N.n, ref S[39], 0d);
_ = J.Set(self, N.x, ref S[40], 0d);
_ = J.Set(self, N.z, ref S[41], 5d);
_ = J.Set(self, N.vx, ref S[42], 0d);
_ = J.Set(self, N.vz, ref S[43], 0d);
_ = J.Set(self, N.gap, ref S[44], 42d);
_ = J.Set(self, N.spin, ref S[45], 0d);
_ = J.Set(self, N.throwT, ref S[46], 1.6d);
_ = J.Set(self, N.ringT, ref S[47], 3d);
_ = J.Set(self, N.boost, ref S[48], 0d);
_ = J.Set(self, N.stunT, ref S[49], 0d);
_ = J.Set(self, N.foe, ref S[50], (Val)new Three.Vector3());
_ = J.Set(self, N.fx, ref S[51], 0d);
_ = J.Set(self, N.fz, ref S[52], 0d);
_ = J.Set(self, N.at, ref S[56], J.M(J.Get(J.Get(self, N.o, ref S[53]), N.at, ref S[54]), N.clone, ref S[55]));
_ = J.M(J.Get(J.Get(self, N.grp, ref S[57]), N.position, ref S[58]), N.copy, ref S[59], J.Get(self, N.at, ref S[60]));
_ = J.M(J.Get(G_25, N.scene, ref S[61]), N.add, ref S[62], J.Get(self, N.grp, ref S[63]));
_ = J.Set(G_25, N.hang, ref S[64], self);
_ = J.Set(pl_26, N.gliding, ref S[65], false);
_ = J.Set(J.Get(pl_26, N.sail, ref S[67]), N.visible, ref S[68], false);
_ = J.Set(pl_26, N.pound, ref S[69], 0d);
_ = J.M(J.Get(G_25, N.ui, ref S[70]), N.showHud, ref S[71], true);
_ = J.M(J.Get(G_25, N.ui, ref S[72]), N.prompt, ref S[73], Val.Null);
_ = J.M(J.Get(G_25, N.ui, ref S[74]), N.objective, ref S[75], (J.T(out Val t5, J.Get(J.Get(self, N.o, ref S[76]), N.goal, ref S[77])) ? t5 : (Val)("Hold <span class=\"btn a\">A</span> to dive after it")), 6d);
_ = M_audio.sfx_20((Val)("gust"), default(Val));
_ = J.M(self, N.view, ref S[78], 1d);
return default(Val);
}
public static Val Fall_10_add(Val self, Val kind_27, Val x_28, Val z_29, Val y_30) { Val m_31 = (J.Eq(kind_27, (Val)("ring")) ? (Val)new Three.Mesh(J.Get(self, N.ringG, ref S[79]), J.Get(self, N.ringM, ref S[80])) : (Val)new Three.Mesh(J.Get(self, N.lumpG, ref S[81]), J.Get(self, N.lumpM, ref S[82])));
_ = J.Set(J.Get(m_31, N.userData, ref S[84]), N.crisp, ref S[85], true);
_ = J.M(m_31, N.add, ref S[86], M_fx.glowSprite_24((Val)((J.Eq(kind_27, (Val)("ring")) ? 16760896d : 10119920d)), (J.Eq(kind_27, (Val)("ring")) ? 8d : 5d), 0.45d));
_ = J.M(J.Get(m_31, N.position, ref S[87]), N.set, ref S[88], x_28, y_30, z_29);
_ = J.M(J.Get(self, N.grp, ref S[89]), N.add, ref S[90], m_31);
_ = J.M(J.Get(self, N.things, ref S[91]), N.push, ref S[92], J.O(L2, m_31, kind_27, x_28, z_29, y_30));
return default(Val);
}
public static Val Fall_10_view(Val self, Val p4_0) { Val k_32 = J.Def(p4_0) ? p4_0 : (Val)(0.12d);
Val G_33 = J.Get(self, N.G, ref S[93]);
Val c_34 = (J.T(out Val t7, J.Get(self, N.cp, ref S[94])) ? t7 : (Val)J.Set(self, N.cp, ref S[95], (Val)new Three.Vector3()));
Val a_35 = (J.T(out Val t8, J.Get(self, N.ca, ref S[96])) ? t8 : (Val)J.Set(self, N.ca, ref S[97], (Val)new Three.Vector3()));
double sh_36 = ((J.Gn(self, N.stunT, ref S[99]) > 0d) ? (Lib.Sin((J.N(J.Get(self, N.t, ref S[100])) * 60d)) * 0.25d) : 0d);
_ = J.M(v_7, N.set, ref S[101], ((J.Xn(J.Get(self, N.at, ref S[102]), ref S[103]) + (J.Xn(self, ref S[104]) * 0.82d)) + sh_36), (J.Yn(J.Get(self, N.at, ref S[105]), ref S[106]) + 7.6d), ((J.Zn(J.Get(self, N.at, ref S[107]), ref S[108]) + (J.Zn(self, ref S[109]) * 0.82d)) + 6.4d));
_ = J.M(c_34, N.lerp, ref S[110], v_7, k_32);
_ = J.M(v_7, N.set, ref S[111], ((J.Xn(J.Get(self, N.at, ref S[112]), ref S[113]) + (J.Xn(self, ref S[114]) * 0.7d)) + (J.Gn(self, N.fx, ref S[115]) * 0.2d)), (J.Yn(J.Get(self, N.at, ref S[116]), ref S[117]) - 9d), (((J.Zn(J.Get(self, N.at, ref S[118]), ref S[119]) + (J.Zn(self, ref S[120]) * 0.7d)) + (J.Gn(self, N.fz, ref S[121]) * 0.2d)) - 1.5d));
_ = J.M(a_35, N.lerp, ref S[122], v_7, k_32);
_ = J.Set(G_33, N.camView, ref S[124], J.O(L3, c_34, a_35, (62d + Lib.Min(12d, (J.T(out double t9, (J.N(J.Get(self, N.dive, ref S[123])) * 6d)) ? t9 : 0d)))));
return default(Val);
}
public static Val Fall_10_swing(Val self, Val dt_37, Val input_38) { Val G_39 = J.Get(self, N.G, ref S[125]);
Val pl_40 = J.Get(G_39, N.player, ref S[126]);
Val o_41 = J.Get(self, N.o, ref S[127]);
if (!J.T(J.Get(self, N.on, ref S[128]))) { return default(Val);
}
_ = J.Set(self, N.t, ref S[130], J.Add(J.Get(self, N.t, ref S[129]), dt_37));
if (!J.Eq(J.Get(o_41, N.low, ref S[131]), default(Val))) { _ = J.Set(J.Get(self, N.at, ref S[137]), N.y, ref S[138], Lib.Max(J.N(J.Get(o_41, N.low, ref S[133])), (J.Yn(J.Get(self, N.at, ref S[134]), ref S[135]) - (J.N(dt_37) * (4d + (J.N(J.Get(self, N.n, ref S[136])) * 3d))))));
_ = J.M(J.Get(J.Get(self, N.grp, ref S[139]), N.position, ref S[140]), N.copy, ref S[141], J.Get(self, N.at, ref S[142]));
}
_ = J.Set(self, N.stunT, ref S[144], (J.Gn(self, N.stunT, ref S[143]) - J.N(dt_37)));
_ = J.Set(self, N.boost, ref S[146], Lib.Max(0d, (J.N(J.Get(self, N.boost, ref S[145])) - J.N(dt_37))));
bool ok_42 = (J.Gn(self, N.stunT, ref S[148]) <= 0d);
double ax_43 = (ok_42 ? (J.T(out double t11, J.Gn(input_38, N.moveX, ref S[149])) ? t11 : 0d) : 0d);
double az_44 = (ok_42 ? (J.T(out double t12, J.Gn(input_38, N.moveY, ref S[150])) ? t12 : 0d) : 0d);
Val dive_45 = (J.T(out Val t13, (Val)(ok_42)) ? (J.T(out Val t14, J.Get(J.Get(input_38, N.held, ref S[151]), N.jump, ref S[152])) ? t14 : (Val)(false)) : t13);
_ = J.Set(self, N.dive, ref S[153], (J.T(dive_45) ? 1d : 0d));
double k_46 = Lib.Min(1d, (J.N(dt_37) * 5d));
double sp_47 = (J.T(dive_45) ? 11d : 15d);
_ = J.Set(self, N.vx, ref S[156], J.Add(J.Get(self, N.vx, ref S[154]), (Val)((((ax_43 * sp_47) - J.N(J.Get(self, N.vx, ref S[155]))) * k_46))));
_ = J.Set(self, N.vz, ref S[159], (J.Gn(self, N.vz, ref S[157]) + (((az_44 * sp_47) - J.Gn(self, N.vz, ref S[158])) * k_46)));
_ = J.Set(self, N.x, ref S[162], (J.Xn(self, ref S[160]) + (J.N(J.Get(self, N.vx, ref S[161])) * J.N(dt_37))));
_ = J.Set(self, N.z, ref S[165], (J.Zn(self, ref S[163]) + (J.Gn(self, N.vz, ref S[164]) * J.N(dt_37))));
double r_48 = Lib.Hypot(J.Xn(self, ref S[166]), J.Zn(self, ref S[167]));
if ((r_48 > R_8)) { _ = J.Set(self, N.x, ref S[169], (J.Xn(self, ref S[168]) * (R_8 / r_48)));
_ = J.Set(self, N.z, ref S[171], (J.Zn(self, ref S[170]) * (R_8 / r_48)));
}
double rate_49 = (((J.T(dive_45) ? 7.4d : 3d) + ((J.N(J.Get(self, N.boost, ref S[173])) > 0d) ? 13d : 0d)) - ((J.Gn(self, N.stunT, ref S[175]) > 0d) ? 9d : 0d));
_ = J.Set(self, N.gap, ref S[177], clamp_9((J.N(J.Get(self, N.gap, ref S[176])) - (rate_49 * J.N(dt_37))), 0d, 50d));
double up_50 = ((32d + (rate_49 * 2.4d)) * J.N(dt_37));
double w_51 = (5d + (J.N(J.Get(self, N.n, ref S[178])) * 1.7d));
_ = J.Set(self, N.fx, ref S[181], (Lib.Sin((J.N(J.Get(self, N.t, ref S[179])) * (0.75d + (J.N(J.Get(self, N.n, ref S[180])) * 0.16d)))) * w_51));
_ = J.Set(self, N.fz, ref S[184], ((Lib.Cos(((J.N(J.Get(self, N.t, ref S[182])) * (0.52d + (J.N(J.Get(self, N.n, ref S[183])) * 0.13d))) + 1d)) * w_51) * 0.7d));
_ = J.M(J.Get(self, N.foe, ref S[185]), N.set, ref S[186], (J.Xn(J.Get(self, N.at, ref S[187]), ref S[188]) + J.Gn(self, N.fx, ref S[189])), ((J.Yn(J.Get(self, N.at, ref S[190]), ref S[191]) - 2d) - J.N(J.Get(self, N.gap, ref S[192]))), (J.Zn(J.Get(self, N.at, ref S[193]), ref S[194]) + J.Gn(self, N.fz, ref S[195])));
_ = J.M(o_41, N.foe, ref S[196], J.Get(self, N.foe, ref S[197]), J.Get(self, N.t, ref S[198]), dt_37);
if ((J.Set(self, N.throwT, ref S[202], (J.Gn(self, N.throwT, ref S[201]) - J.N(dt_37))) <= 0d)) { _ = J.Set(self, N.throwT, ref S[205], ((J.T(out double t15, J.Gn(o_41, N.throwT, ref S[203])) ? t15 : 1.15d) - (J.N(J.Get(self, N.n, ref S[204])) * 0.18d)));
_ = J.M(self, N.add, ref S[206], "lump", clamp_9(((J.Xn(self, ref S[207]) + (J.N(J.Get(self, N.vx, ref S[208])) * 0.5d)) + ((Lib.Random() - 0.5d) * 7d)), (-R_8), R_8), clamp_9(((J.Zn(self, ref S[209]) + (J.Gn(self, N.vz, ref S[210]) * 0.5d)) + ((Lib.Random() - 0.5d) * 7d)), (-R_8), R_8), (-52d));
_ = M_audio.sfx_20((Val)("tide"), 0.4d);
}
if ((J.Set(self, N.ringT, ref S[214], (J.N(J.Get(self, N.ringT, ref S[213])) - J.N(dt_37))) <= 0d)) { _ = J.Set(self, N.ringT, ref S[215], 3.1d);
double a_52 = (Lib.Random() * 6.283d);
_ = J.M(self, N.add, ref S[216], "ring", (Lib.Cos(a_52) * 7d), (Lib.Sin(a_52) * 6d), (-60d));
}
{ double i_53 = (J.Len(J.Get(self, N.things, ref S[217])) - 1d);
for (; (i_53 >= 0d); i_53--) { { Val q_54 = J.At(J.Get(self, N.things, ref S[218]), i_53);
double was_55 = J.Yn(q_54, ref S[219]);
_ = J.Set(q_54, N.y, ref S[221], (J.Yn(q_54, ref S[220]) + up_50));
_ = J.Set(J.Get(J.Get(q_54, N.m, ref S[225]), N.position, ref S[226]), N.y, ref S[227], J.Y(q_54, ref S[224]));
if (J.Eq(J.Get(q_54, N.kind, ref S[228]), (Val)("lump"))) { _ = J.Set(J.Tmp(out Val t17, J.Get(J.Get(q_54, N.m, ref S[229]), N.rotation, ref S[230])), N.x, ref S[232], (J.Xn(t17, ref S[231]) + (J.N(dt_37) * 4d)));
}
if ((((was_55 < 1d) && (J.Yn(q_54, ref S[234]) >= 1d)) || (Math.Abs(J.Yn(q_54, ref S[236])) < 1d))) { double d_56 = Lib.Hypot((J.Xn(q_54, ref S[237]) - J.Xn(self, ref S[238])), (J.Zn(q_54, ref S[239]) - J.Zn(self, ref S[240])));
if ((J.Eq(J.Get(q_54, N.kind, ref S[241]), (Val)("ring")) && (d_56 < 3.2d))) { _ = J.Set(self, N.boost, ref S[242], 0.75d);
_ = M_audio.sfx_20((Val)("chime"), default(Val));
_ = M_audio.sfx_20((Val)("gust"), 0.6d);
_ = M_input.rumble_8(0.4d, 0.4d, 150d);
_ = M_fx.burst_22(J.M(v_7, N.set, ref S[243], (J.Xn(J.Get(self, N.at, ref S[244]), ref S[245]) + J.Xn(q_54, ref S[246])), J.Y(J.Get(self, N.at, ref S[247]), ref S[248]), (J.Zn(J.Get(self, N.at, ref S[249]), ref S[250]) + J.Zn(q_54, ref S[251]))), J.O(L4, 40d, 16765024d, 9d, 0.6d, 0.5d));
_ = J.Set(q_54, N.y, ref S[252], 99d);
} else if ((((J.Eq(J.Get(q_54, N.kind, ref S[253]), (Val)("lump")) && (d_56 < 2.1d)) && (J.Gn(self, N.stunT, ref S[255]) <= (-0.8d))) && !J.T(J.Get(G_39, N.peace, ref S[256])))) { _ = J.Set(self, N.stunT, ref S[257], 0.75d);
_ = J.Set(self, N.boost, ref S[258], 0d);
_ = M_audio.sfx_20((Val)("hurt"), default(Val));
_ = M_audio.sfx_20((Val)("thud"), default(Val));
_ = M_input.rumble_8(0.9d, 0.6d, 300d);
_ = J.M(J.Get(G_39, N.ui, ref S[259]), N.flash, ref S[260], 0.3d, "#2a1238");
_ = M_fx.burst_22(J.M(v_7, N.set, ref S[261], (J.Xn(J.Get(self, N.at, ref S[262]), ref S[263]) + J.Xn(q_54, ref S[264])), J.Y(J.Get(self, N.at, ref S[265]), ref S[266]), (J.Zn(J.Get(self, N.at, ref S[267]), ref S[268]) + J.Zn(q_54, ref S[269]))), J.O(L4, 40d, 9067760d, 9d, 0.7d, 0.6d));
_ = J.Set(q_54, N.y, ref S[270], 99d);
}

}
if ((J.Yn(q_54, ref S[272]) > 16d)) { _ = J.M(J.Get(self, N.grp, ref S[273]), N.remove, ref S[274], J.Get(q_54, N.m, ref S[275]));
_ = J.M(J.Get(self, N.things, ref S[276]), N.splice, ref S[277], i_53, 1d);
}
} } }
{ Arr t18 = J.It(J.Get(self, N.streaks, ref S[278])); for (int it18 = 0; it18 < t18.n; it18++) { Val m_57 = t18.a[it18];
{ _ = J.Set(J.Tmp(out Val t19, J.Get(m_57, N.position, ref S[279])), N.y, ref S[281], (J.Yn(t19, ref S[280]) + (up_50 * 1.7d)));
if ((J.Yn(J.Get(m_57, N.position, ref S[284]), ref S[285]) > 24d)) { _ = J.Set(J.Tmp(out Val t20, J.Get(m_57, N.position, ref S[286])), N.y, ref S[288], (J.Yn(t20, ref S[287]) - 90d));
}
} } }
{ Arr t21 = J.It(J.Get(self, N.puffs, ref S[289])); for (int it21 = 0; it21 < t21.n; it21++) { Val m_58 = t21.a[it21];
{ _ = J.Set(J.Tmp(out Val t22, J.Get(m_58, N.position, ref S[290])), N.y, ref S[292], (J.Yn(t22, ref S[291]) + up_50));
if ((J.Yn(J.Get(m_58, N.position, ref S[295]), ref S[296]) > 30d)) { _ = J.Set(J.Tmp(out Val t23, J.Get(m_58, N.position, ref S[297])), N.y, ref S[299], (J.Yn(t23, ref S[298]) - 126d));
}
} } }
if ((Lib.Random() < (J.N(dt_37) * 40d))) { _ = M_fx.spawn_19(J.M(J.M(v_7, N.copy, ref S[300], J.Get(self, N.foe, ref S[301])), N.setY, ref S[302], (J.Yn(J.Get(self, N.foe, ref S[303]), ref S[304]) + 1d)), J.O(L5, ((Lib.Random() - 0.5d) * 4d), 14d, ((Lib.Random() - 0.5d) * 4d)), J.O(L6, ((J.N(J.Get(self, N.n, ref S[306])) > 1d) ? 16765024d : 9067760d), 0.8d, 0.7d, 0d));
}
if ((J.N(J.Get(self, N.gap, ref S[308])) < 1.6d)) { double d_59 = Lib.Hypot((J.Gn(self, N.fx, ref S[309]) - J.Xn(self, ref S[310])), (J.Gn(self, N.fz, ref S[311]) - J.Zn(self, ref S[312])));
if ((d_59 < 4.4d)) { _ = (J.N(J.Set(self, N.n, ref S[314], J.N(J.Get(self, N.n, ref S[313])) + 1d)) - 1d);
_ = J.Set(self, N.gap, ref S[315], 40d);
_ = J.Set(self, N.boost, ref S[316], 0d);
_ = M_audio.sfx_20((Val)("hit"), default(Val));
_ = M_audio.sfx_20((Val)("heart"), default(Val));
_ = J.M(G_39, N.hitStop, ref S[317], 0.14d);
_ = J.M(G_39, N.slowMo, ref S[318], 0.3d);
_ = J.M(G_39, N.shake, ref S[319], 0.6d);
_ = M_input.rumble_8(1d, 0.9d, 380d);
_ = M_fx.burst_22(J.Get(self, N.foe, ref S[320]), J.O(L4, 90d, 16765562d, 15d, 1d, 0.8d));
if (J.T(J.Get(o_41, N.hit, ref S[321]))) { _ = J.M(o_41, N.hit, ref S[322], J.Get(self, N.n, ref S[323]), J.Get(self, N.foe, ref S[324]));
}
if (J.Ge(J.Get(self, N.n, ref S[327]), J.Get(o_41, N.hits, ref S[328]))) { _ = J.M(self, N.end, ref S[329]);
return default(Val);
}
} else { _ = J.Set(self, N.gap, ref S[330], 1.6d);
}
}
_ = J.Set(self, N.spin, ref S[332], J.Add(J.Get(self, N.spin, ref S[331]), dt_37));
_ = J.M(J.Get(pl_40, N.pos, ref S[333]), N.set, ref S[334], (J.Xn(J.Get(self, N.at, ref S[335]), ref S[336]) + J.Xn(self, ref S[337])), J.Y(J.Get(self, N.at, ref S[338]), ref S[339]), (J.Zn(J.Get(self, N.at, ref S[340]), ref S[341]) + J.Zn(self, ref S[342])));
_ = J.M(J.Get(pl_40, N.vel, ref S[343]), N.set, ref S[344], 0d, 0d, 0d);
_ = J.Set(pl_40, N.yaw, ref S[349], Lib.Atan2((J.Gn(self, N.fx, ref S[345]) - J.Xn(self, ref S[346])), (J.T(out double t24, (J.Gn(self, N.fz, ref S[347]) - J.Zn(self, ref S[348]))) ? t24 : (-1d))));
_ = J.Set(pl_40, N.iframes, ref S[351], Lib.Max(J.Gn(pl_40, N.iframes, ref S[350]), 0.1d));
_ = J.M(pl_40, N.hangPose, ref S[352], dt_37, G_39, ((J.Gn(self, N.stunT, ref S[354]) > 0d) ? (J.N(J.Get(self, N.t, ref S[355])) * 9d) : (J.T(dive_45) ? 2.5d : 1.45d)), clamp_9(((-J.N(J.Get(self, N.vx, ref S[356]))) * 0.03d), (-0.5d), 0.5d));
if ((J.Gn(self, N.stunT, ref S[358]) > 0d)) { _ = J.Set(J.Get(pl_40, N.model, ref S[360]), N.visible, ref S[361], true);
}
_ = J.M(self, N.view, ref S[362]);
return default(Val);
}
public static Val Fall_10_end(Val self) { Val G_60 = J.Get(self, N.G, ref S[363]);
_ = J.Set(self, N.on, ref S[364], false);
if (J.Eq(J.Get(G_60, N.hang, ref S[365]), self)) { _ = J.Set(G_60, N.hang, ref S[366], Val.Null);
}
_ = J.Set(G_60, N.camView, ref S[367], Val.Null);
_ = J.M(J.Get(G_60, N.scene, ref S[368]), N.remove, ref S[369], J.Get(self, N.grp, ref S[370]));
{ Arr t26 = J.It(J.Get(self, N.things, ref S[371])); for (int it26 = 0; it26 < t26.n; it26++) { Val q_61 = t26.a[it26];
{ _ = J.M(J.Get(self, N.grp, ref S[372]), N.remove, ref S[373], J.Get(q_61, N.m, ref S[374]));
} } }
_ = J.Set(self, N.things, ref S[375], J.A());
_ = J.M(J.Get(self, N.o, ref S[376]), N.done, ref S[377]);
return default(Val);
}
public static double clamp_9(double x_11, double a_12, double b_13) => Lib.Max(a_12, Lib.Min(b_13, x_11));
}
}
