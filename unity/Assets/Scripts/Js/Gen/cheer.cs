// Written by unity/tools/translate from src/cheer.js. Do not edit: change the browser game and run the tool again.
#pragma warning disable
using System;
using Unity.IL2CPP.CompilerServices;

namespace Wisp.Js {
[Il2CppSetOption(Option.NullChecks, false), Il2CppSetOption(Option.ArrayBoundsChecks, false)]
public static class M_cheer {
static readonly Site[] S = new Site[145];
static readonly Lit L0 = new Lit(N.emissive, N.vertexColors, N.side);
static readonly Lit L1 = new Lit(N.n, N.color, N.speed, N.life, N.size, N.up);
static readonly Lit L2 = new Lit(N.t, N.x, N.y, N.z, N.top, N.c, N.up);
static readonly Lit L3 = new Lit(N.x, N.y, N.z);
static readonly Lit L4 = new Lit(N.color, N.life, N.size);
static readonly Lit L5 = new Lit(N.n, N.color, N.speed, N.life, N.size);
public static Val COL_11;
public static double EACH_12;
public static double MOST_13;
public static Val v_14;
public static readonly Cls Cheer_15 = new Cls("Cheer");
internal static bool begun;
// As before the first start: nothing of the last one is held on to.
public static void Again() { begun = false; COL_11 = default(Val); EACH_12 = default(double); MOST_13 = default(double); v_14 = default(Val); }
public static void Init() { if (begun) return; begun = true;
M_world.Init();
M_shaders.Init();
M_flora.Init();
M_fx.Init();
M_audio.Init();
M_levels.Init();
Main();
}
static Val Main() { Val self = default(Val);
COL_11 = J.A(16765040d, 16747162d, 9099519d, 12120202d, 13674751d, 16754784d);
EACH_12 = 26d;
MOST_13 = 24d;
v_14 = (Val)new Three.Vector3();
Cheer_15.Setup(default(Val));
Cheer_15.ctor = (Fn)J.F1(Cheer_15_ctor).o;
Cheer_15.Method(N.won, J.F2(Cheer_15_won));
Cheer_15.Method(N.show, J.F3(Cheer_15_show));
Cheer_15.Method(N.bed, J.F1(Cheer_15_bed));
Cheer_15.Method(N.update, J.F1(Cheer_15_update));
Cheer_15.Method(N.all, J.F0(Cheer_15_all));
return default(Val);
}
public static Val Cheer_15_ctor(Val self, Val G_16) { _ = J.Set(self, N.G, ref S[0], G_16);
Val s_17 = J.Set(self, N.S, ref S[6], J.Set(J.Get(G_16, N.state, ref S[4]), N.cheer, ref S[5], (Val)J.O0().Put(N.spots, (Val)J.O0()).Put(N.all, (Val)J.O0()).Spread((J.T(out Val t2, J.Get(J.Get(G_16, N.state, ref S[2]), N.cheer, ref S[3])) ? t2 : (Val)J.O0()))));
_ = J.Set(self, N.shells, ref S[7], J.A());
_ = J.Set(self, N.beds, ref S[8], (Val)J.O0());
_ = J.Set(self, N.askT, ref S[9], 0d);
_ = J.Set(self, N.geo, ref S[12], J.M(J.M(M_flora.flowerGeo_27(), N.clone, ref S[10]), N.scale, ref S[11], 1.5d, 1.15d, 1.5d));
_ = J.Set(self, N.mat, ref S[13], M_shaders.patchLit_16((Val)new Three.MeshLambertMaterial(J.O(L0, 1842204d, true, Three.DoubleSide))));
{ Arr t3 = J.Walk(J.Get(s_17, N.spots, ref S[14])); for (int it3 = 0; it3 < t3.n; it3++) { string lv_18 = J.S(t3.a[it3]);
{ _ = J.M(self, N.bed, ref S[15], lv_18);
} } }
return default(Val);
}
public static Val Cheer_15_won(Val self, Val lv_19, Val at_20) { Val L_21 = J.SetK(J.Get(J.Get(self, N.S, ref S[20]), N.spots, ref S[21]), lv_19, (J.T(out Val t5, J.GetK(J.Get(J.Get(self, N.S, ref S[18]), N.spots, ref S[19]), lv_19)) ? t5 : J.A()));
Val q_22 = M_world.surfaceAt_138(J.X(at_20, ref S[22]), J.Z(at_20, ref S[23]));
_ = J.M(self, N.show, ref S[24], at_20, 5d);
if (((((J.T(q_22) && (Math.Abs((J.Yn(q_22, ref S[27]) - J.Yn(at_20, ref S[28]))) < 5d)) && J.Eq(M_world.LEVEL_OF_133(J.Get(q_22, N.id, ref S[29])), lv_19)) && !J.T(M_world.lakeAt_146(J.Xn(at_20, ref S[30]), J.Zn(at_20, ref S[31]), true))) && (J.Len(L_21) < MOST_13))) { _ = J.M(L_21, N.push, ref S[32], J.A(J.N(J.M(J.X(at_20, ref S[33]), N.toFixed, ref S[34], 1d)), J.N(J.M(J.Y(q_22, ref S[35]), N.toFixed, ref S[36], 1d)), J.N(J.M(J.Z(at_20, ref S[37]), N.toFixed, ref S[38], 1d))));
_ = J.M(self, N.bed, ref S[39], lv_19);
_ = M_fx.burst_22(J.M(v_14, N.set, ref S[40], J.X(at_20, ref S[41]), (J.Yn(q_22, ref S[42]) + 0.5d), J.Z(at_20, ref S[43])), J.O(L1, 40d, 16761056d, 5d, 1.2d, 0.4d, 3d));
}
_ = J.Set(self, N.askT, ref S[44], 1d);
return default(Val);
}
public static Val Cheer_15_show(Val self, Val at_23, Val n_24, Val p3_2) { Val wide_25 = J.Def(p3_2) ? p3_2 : (Val)(12d);
{ double i_26 = 0d;
for (; (i_26 < J.N(n_24)); i_26++) { { double a_27 = ((i_26 * 2.4d) + J.Xn(at_23, ref S[45]));
_ = J.M(J.Get(self, N.shells, ref S[46]), N.push, ref S[47], J.O(L2, (0.3d + (i_26 * 0.55d)), (J.Xn(at_23, ref S[48]) + (Lib.Cos(a_27) * J.N(wide_25))), (J.Yn(at_23, ref S[49]) + 1d), (J.Zn(at_23, ref S[50]) + (Lib.Sin(a_27) * J.N(wide_25))), ((J.Yn(at_23, ref S[51]) + 19d) + ((i_26 % 3d) * 4d)), J.At(COL_11, ((i_26 + J.Len(J.Get(self, N.shells, ref S[52]))) % J.Len(COL_11))), 0d));
} } }
return default(Val);
}
public static Val Cheer_15_bed(Val self, Val lv_28) { Val m_31 = default(Val);
Val M_32 = default(Val);
Val q_33 = default(Val);
Val up_34 = default(Val);
Val c_35 = default(Val);
Val p_36 = default(Val);
Val k_37 = default(Val);
double n_38 = default(double);
Val L_29 = J.GetK(J.Get(J.Get(self, N.S, ref S[53]), N.spots, ref S[54]), lv_28);
Val old_30 = J.GetK(J.Get(self, N.beds, ref S[55]), lv_28);
if (J.T(old_30)) { _ = J.M(J.Get(J.Get(self, N.G, ref S[56]), N.scene, ref S[57]), N.remove, ref S[58], old_30);
_ = J.M(old_30, N.dispose, ref S[59]);
}
if ((!J.T(L_29) || !J.T(J.Len(L_29)))) { return default(Val);
}
m_31 = J.SetK(J.Get(self, N.beds, ref S[63]), lv_28, (Val)new Three.InstancedMesh(J.Get(self, N.geo, ref S[61]), J.Get(self, N.mat, ref S[62]), (J.Len(L_29) * EACH_12)));
M_32 = (Val)new Three.Matrix4();
q_33 = (Val)new Three.Quaternion();
up_34 = (Val)new Three.Vector3(0d, 1d, 0d);
c_35 = (Val)new Three.Color();
p_36 = (Val)new Three.Vector3();
k_37 = (Val)new Three.Vector3();
n_38 = 0d;
_ = J.M(L_29, N.forEach, ref S[64], J.F2((_5, p5_0, i_42) => { Val x_39 = J.At(p5_0, 0d);
Val y_40 = J.At(p5_0, 1d);
Val z_41 = J.At(p5_0, 2d);
double seed_43 = default(double);
seed_43 = ((Math.Abs(Lib.Round(((J.N(x_39) * 13d) + (J.N(z_41) * 7d)))) % 2147483646d) + 1d);
double r_44() => ((seed_43 = ((seed_43 * 16807d) % 2147483647d)) / 2147483647d);
{ double j_45 = 0d;
for (; (j_45 < EACH_12); j_45++) { { double a_46 = (r_44() * 6.283d);
double d_47 = (0.7d + (Math.Sqrt(r_44()) * 3.6d));
Val fx_48 = J.Add(x_39, (Val)((Lib.Cos(a_46) * d_47)));
Val fz_49 = J.Add(z_41, (Val)((Lib.Sin(a_46) * d_47)));
Val s_50 = M_world.surfaceAt_138(fx_48, fz_49);
double sc_51 = (0.75d + (r_44() * 0.6d));
double tint_52 = Math.Floor((r_44() * 3d));
double turn_53 = (r_44() * 6.283d);
if ((!J.T(s_50) || (Math.Abs((J.Yn(s_50, ref S[66]) - J.N(y_40))) > 1.6d))) { continue;
}
_ = J.M(m_31, N.setMatrixAt, ref S[67], n_38, J.M(M_32, N.compose, ref S[68], J.M(p_36, N.set, ref S[69], fx_48, J.Y(s_50, ref S[70]), fz_49), J.M(q_33, N.setFromAxisAngle, ref S[71], up_34, turn_53), J.M(k_37, N.set, ref S[72], sc_51, sc_51, sc_51)));
_ = J.M(m_31, N.setColorAt, ref S[73], n_38++, J.M(c_35, N.setHex, ref S[74], J.At(COL_11, (J.N(J.Add(i_42, (Val)(tint_52))) % J.Len(COL_11)))));
} } }
return default(Val);
}));
_ = J.Set(m_31, N.count, ref S[75], n_38);
_ = J.Set(m_31, N.frustumCulled, ref S[76], false);
_ = J.Set(J.Get(m_31, N.userData, ref S[78]), N.level, ref S[79], lv_28);
_ = J.M(J.Get(J.Get(self, N.G, ref S[80]), N.scene, ref S[81]), N.add, ref S[82], m_31);
_ = M_levels.placeNew_13(m_31);
return default(Val);
}
public static Val Cheer_15_update(Val self, Val dt_54) { { double i_55 = (J.Len(J.Get(self, N.shells, ref S[83])) - 1d);
for (; (i_55 >= 0d); i_55--) { { Val q_56 = J.At(J.Get(self, N.shells, ref S[84]), i_55);
if ((J.Set(q_56, N.t, ref S[88], (J.N(J.Get(q_56, N.t, ref S[87])) - J.N(dt_54))) > 0d)) { continue;
}
if (J.Eq(J.Get(q_56, N.up, ref S[89]), (Val)(0d))) { _ = M_audio.sfx_20((Val)("jump"), default(Val));
}
_ = J.Set(q_56, N.up, ref S[91], J.Add(J.Get(q_56, N.up, ref S[90]), dt_54));
double y_57 = (J.Yn(q_56, ref S[92]) + ((J.N(J.Get(q_56, N.top, ref S[93])) - J.Yn(q_56, ref S[94])) * Lib.Min(1d, (J.N(J.Get(q_56, N.up, ref S[95])) / 0.8d))));
_ = M_fx.spawn_19(J.M(v_14, N.set, ref S[96], J.X(q_56, ref S[97]), y_57, J.Z(q_56, ref S[98])), J.O(L3, 0d, (-2d), 0d), J.O(L4, 16771248d, 0.5d, 0.7d));
if ((J.N(J.Get(q_56, N.up, ref S[100])) >= 0.8d)) { _ = J.M(J.Get(self, N.shells, ref S[101]), N.splice, ref S[102], i_55, 1d);
_ = M_audio.sfx_20((Val)("pop"), default(Val));
_ = M_fx.burst_22(J.M(v_14, N.set, ref S[103], J.X(q_56, ref S[104]), J.Get(q_56, N.top, ref S[105]), J.Z(q_56, ref S[106])), J.O(L5, 60d, J.Get(q_56, N.c, ref S[107]), 11d, 1.5d, 0.9d));
_ = M_fx.burst_22(v_14, J.O(L5, 16d, 16777215d, 4d, 0.8d, 0.7d));
}
} } }
if (((((J.Gn(self, N.askT, ref S[109]) > 0d) && !J.T(J.Get(J.Get(self, N.G, ref S[110]), N.celeb, ref S[111]))) && !J.T(J.Get(J.Get(self, N.G, ref S[112]), N.cut, ref S[113]))) && (J.Set(self, N.askT, ref S[117], (J.Gn(self, N.askT, ref S[116]) - J.N(dt_54))) <= 0d))) { _ = J.M(self, N.all, ref S[118]);
}
return default(Val);
}
public static Val Cheer_15_all(Val self) { Val G_58 = J.Get(self, N.G, ref S[119]);
Val lv_59 = J.Get(G_58, N.level, ref S[120]);
Val g_60 = (J.NN(out Val t8, J.Get(G_58, N.atlas, ref S[121])) ? J.M(t8, N.goals, ref S[122], lv_59) : default(Val));
if ((((!J.T(g_60) || J.T(J.GetK(J.Get(J.Get(self, N.S, ref S[123]), N.all, ref S[124]), lv_59))) || (J.Len(J.Get(g_60, N.rows, ref S[126])) < 4d)) || J.T(J.M(J.Get(g_60, N.rows, ref S[127]), N.some, ref S[128], J.F1((_9, r_61) => (Val)(J.Lt(J.Get(r_61, N.n, ref S[131]), J.Get(r_61, N.of, ref S[132])))))))) { return default(Val);
}
_ = J.SetK(J.Get(J.Get(self, N.S, ref S[135]), N.all, ref S[136]), lv_59, 1d);
_ = J.M(self, N.show, ref S[137], J.Get(J.Get(G_58, N.player, ref S[138]), N.pos, ref S[139]), 16d, 18d);
_ = J.M(J.Get(G_58, N.ui, ref S[140]), N.banner, ref S[141], "everything done", J.Get(g_60, N.title, ref S[142]), "There's nothing left on your list here");
_ = M_audio.sfx_20((Val)("fanfare"), default(Val));
_ = J.M(G_58, N.addMotes, ref S[143], 50d);
_ = J.M(G_58, N.save, ref S[144]);
return default(Val);
}
}
}
