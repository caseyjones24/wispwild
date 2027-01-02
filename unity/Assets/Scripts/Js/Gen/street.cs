// Written by unity/tools/translate from src/street.js. Do not edit: change the browser game and run the tool again.
#pragma warning disable
using System;
using Unity.IL2CPP.CompilerServices;

namespace Wisp.Js {
[Il2CppSetOption(Option.NullChecks, false), Il2CppSetOption(Option.ArrayBoundsChecks, false)]
public static class M_street {
static readonly Site[] S = new Site[956];
static readonly Lit L0 = new Lit(N.vertexColors);
static readonly Lit L1 = new Lit(N.i, N.x, N.z, N.y, N.r, N.kind, N.m, N.dy, N.sink, N.crack, N.lit, N.pf);
static readonly Lit L2 = new Lit(N.x, N.z, N.r, N.top, N.bottom, N.solid);
static readonly Lit L3 = new Lit(N.color);
static readonly Lit L4 = new Lit(N.m, N.z, N.y, N.v);
static readonly Lit L5 = new Lit(N.map, N.color);
static readonly Lit L6 = new Lit(N.t, N.at, N.lv);
static readonly Lit L7 = new Lit(N.n, N.color, N.speed, N.life, N.size, N.up);
static readonly Lit L8 = new Lit(N.html, N.act);
static readonly Lit L9 = new Lit(N.x, N.y, N.z);
static readonly Lit L10 = new Lit(N.color, N.life, N.size, N.gravity);
static readonly Lit L11 = new Lit(N.color, N.life, N.size);
static readonly Lit L12 = new Lit(N.n, N.color, N.speed, N.life, N.size);
public static Val v_15;
public static double X_16;
public static double Z_17;
public static double UP_18;
public static double DOWN_19;
public static Val ROOFS_20;
public static Val QUAY_21;
public static Val END_22;
public static double BACK_23;
public static readonly Cls Street_24 = new Cls("Street");
static Arr kept274;
internal static bool begun;
// As before the first start: nothing of the last one is held on to.
public static void Again() { begun = false; v_15 = default(Val); X_16 = default(double); Z_17 = default(double); UP_18 = default(double); DOWN_19 = default(double); ROOFS_20 = default(Val); QUAY_21 = default(Val); END_22 = default(Val); BACK_23 = default(double); }
public static void Init() { if (begun) return; begun = true;
M_world.Init();
M_shaders.Init();
M_fx.Init();
M_audio.Init();
M_input.Init();
M_kin.Init();
M_beasts.Init();
Main();
}
static Val Main() { Val self = default(Val);
v_15 = (Val)new Three.Vector3();
X_16 = J.Xn(M_world.CINDER_30, ref S[0]);
Z_17 = J.Zn(M_world.CINDER_30, ref S[1]);
UP_18 = 31d;
DOWN_19 = 44d;
ROOFS_20 = J.A(J.A(0d, 318d, 3d, 6.5d, "r"), J.A((-2d), 304d, 3.8d, 4d, "r"), J.A(4d, 292d, 4.8d, 4.2d, "f"), J.A(0d, 266d, 14d, 4.6d, "r"), J.A((-6d), 254.5d, 13.6d, 3.6d, "c"), J.A((-1d), 243d, 14d, 3.6d, "c"), J.A(5d, 231d, 14.6d, 4.2d, "f"), J.A((-6d), 204d, 24d, 4.6d, "r"), J.A((-1d), 192d, 24d, 3.6d, "c"), J.A(5d, 181d, 23.6d, 3.6d, "c"), J.A(2d, 169d, 24.6d, 4.2d, "f"), J.A((-8d), 143d, 33d, 4.6d, "r"), J.A((-3d), 131d, 32.6d, 3.6d, "c"), J.A(4d, 120d, 32d, 3.6d, "c"), J.A(0d, 107d, 32.6d, 4.8d, "f"));
QUAY_21 = (Val)new Three.Vector3(J.Add((Val)(X_16), J.At(J.At(ROOFS_20, 0d), 0d)), J.At(J.At(ROOFS_20, 0d), 2d), J.Add((Val)(Z_17), J.At(J.At(ROOFS_20, 0d), 1d)));
END_22 = (Val)new Three.Vector3(X_16, 0d, (Z_17 + 66d));
BACK_23 = 27d;
Street_24.Setup(default(Val));
Street_24.ctor = (Fn)J.F1(Street_24_ctor).o;
Street_24.Getter(N.on, J.F0(Street_24_get_on));
Street_24.Method(N.quay, J.F1(Street_24_quay));
Street_24.Method(N.step, J.F0(Street_24_step));
Street_24.Method(N.clear, J.F0(Street_24_clear));
Street_24.Method(N.spawnAt, J.F0(Street_24_spawnAt));
Street_24.Method(N.next, J.F0(Street_24_next));
Street_24.Method(N.begin, J.F0(Street_24_begin));
Street_24.Method(N.throwTo, J.F1(Street_24_throwTo));
Street_24.Method(N.fireAt, J.F2(Street_24_fireAt));
Street_24.Method(N.waterAt, J.F0(Street_24_waterAt));
Street_24.Method(N.gust, J.F0(Street_24_gust));
Street_24.Method(N.pound, J.F0(Street_24_pound));
Street_24.Method(N.targets, J.F2(Street_24_targets));
Street_24.Method(N.solidHit, J.F1(Street_24_solidHit));
Street_24.Method(N.interact, J.F1(Street_24_interact));
Street_24.Method(N.talk, J.F0(Street_24_talk));
Street_24.Method(N.update, J.F1(Street_24_update));
Street_24.Method(N.drop, J.F1(Street_24_drop));
Street_24.Method(N.fall, J.F0(Street_24_fall));
Street_24.Method(N.rise, J.F1(Street_24_rise));
Street_24.Method(N.again, J.F0(Street_24_again));
Street_24.Method(N.across, J.F0(Street_24_across));
return default(Val);
}
public static Val Street_24_ctor(Val self, Val G_25) { Val g_26 = default(Val);
Val clay_27 = default(Val);
_ = J.Set(self, N.G, ref S[2], G_25);
_ = J.Set(self, N.S, ref S[8], J.Set(J.Get(G_25, N.state, ref S[6]), N.street, ref S[7], (Val)J.O0().Spread((J.T(out Val t2, J.Get(J.Get(G_25, N.state, ref S[4]), N.street, ref S[5])) ? t2 : (Val)J.O0()))));
if ((J.T(J.Get(J.Get(G_25, N.state, ref S[9]), N.heart6, ref S[10])) || J.T(J.Get(J.Get(G_25, N.state, ref S[11]), N.sunEnd, ref S[12])))) { _ = J.Set(J.Get(self, N.S, ref S[17]), N.done, ref S[18], J.Set(J.Get(self, N.S, ref S[15]), N.tide, ref S[16], 1d));
}
_ = J.Set(self, N.t, ref S[19], 0d);
_ = J.Set(self, N.run, ref S[20], 0d);
_ = J.Set(self, N.front, ref S[21], 1000000000d);
_ = J.Set(self, N.last, ref S[22], 0d);
_ = J.Set(self, N.said, ref S[23], (Val)J.O0());
_ = J.Set(self, N.y, ref S[24], (-3d));
_ = J.Set(self, N.bombs, ref S[25], J.A());
g_26 = J.Set(self, N.g, ref S[26], (Val)new Three.Group());
_ = J.Set(J.Get(g_26, N.userData, ref S[28]), N.level, ref S[29], "cinder");
_ = J.M(J.Get(G_25, N.scene, ref S[30]), N.add, ref S[31], g_26);
_ = J.Set(END_22, N.y, ref S[34], M_world.groundAt_145(J.Xn(END_22, ref S[32]), J.Zn(END_22, ref S[33]), 40d));
clay_27 = J.Set(self, N.clay, ref S[35], M_shaders.patchLit_16((Val)new Three.MeshLambertMaterial(J.O(L0, true))));
Val kiln_28(Val r_35, Val h_36, bool f_37) { Val s_38 = J.New((Val)M_beasts.Sculpt_13);
double B_39 = 10115648d;
double D_40 = 7224880d;
double K_41 = 13150344d;
_ = J.M(s_38, N.add, ref S[36], M_beasts.lathe_11(J.A(J.A((J.N(r_35) * 1.5d), (-J.N(h_36))), J.A((J.N(r_35) * 1.46d), ((-J.N(h_36)) * 0.72d)), J.A((J.N(r_35) * 1.2d), ((-J.N(h_36)) * 0.3d)), J.A((J.N(r_35) * 0.98d), (-1.6d)), J.A((J.N(r_35) * 0.96d), (-0.7d))), J.F3((_3, q_43, a_44, k_45) => { double n_46 = (1d + (Lib.Sin((J.N(a_44) * 9d)) * 0.012d));
_ = J.Set(q_43, N.x, ref S[38], (J.Xn(q_43, ref S[37]) * n_46));
_ = J.Set(q_43, N.z, ref S[40], (J.Zn(q_43, ref S[39]) * n_46));
return default(Val);
}), 28d), B_39);
_ = J.M(s_38, N.add, ref S[41], M_beasts.lathe_11(J.A(J.A((J.N(r_35) * 0.96d), (-0.75d)), J.A((J.N(r_35) * 1.05d), (-0.6d)), J.A((J.N(r_35) * 1.05d), (-0.1d)), J.A((J.N(r_35) * 1d), 0d), J.A(0.02d, 0d)), Val.Null, 28d), K_41);
{ Arr t6 = (kept274 ??= J.It(J.A((-2.6d), (-5.4d), (-8.6d)))); for (int it6 = 0; it6 < t6.n; it6++) { Val y_47 = t6.a[it6];
{ if ((J.N(y_47) > (-J.N(h_36)))) { _ = J.M(s_38, N.add, ref S[42], M_beasts.lathe_11(J.A(J.A((J.N(r_35) * (1d + ((-J.N(y_47)) * 0.024d))), (J.N(y_47) - 0.16d)), J.A((J.N(r_35) * (1.04d + ((-J.N(y_47)) * 0.024d))), y_47), J.A((J.N(r_35) * (1d + ((-J.N(y_47)) * 0.024d))), J.Add(y_47, (Val)(0.16d)))), Val.Null, 28d), 3945536d);
}
} } }
if (f_37) { _ = J.M(s_38, N.add, ref S[43], M_beasts.lathe_11(J.A(J.A(1.75d, 0d), J.A(1.7d, 0.5d), J.A(1.5d, 0.62d), J.A(1.35d, 0.5d), J.A(1.3d, 0.1d)), Val.Null, 22d), D_40);
}
Val m_42 = (Val)new Three.Group();
_ = J.M(s_38, N.mesh, ref S[44], clay_27, m_42);
return m_42;
}
Val geo_29 = (Val)J.O0();
_ = J.Set(self, N.roofs, ref S[85], J.M(ROOFS_20, N.map, ref S[45], J.F2((_4, p4_0, i_53) => { Val x_48 = J.At(p4_0, 0d);
Val z_49 = J.At(p4_0, 1d);
Val y_50 = J.At(p4_0, 2d);
Val r_51 = J.At(p4_0, 3d);
Val kind_52 = J.At(p4_0, 4d);
Val h_54 = J.Add(y_50, (Val)(8d));
Val key_55 = J.Add(J.Add(kind_52, r_51), (Val)(Lib.Round((J.N(h_54) / 9d))));
Val m_56 = (J.T(i_53) ? kiln_28(r_51, h_54, J.Eq(kind_52, (Val)("f"))) : J.M(self, N.quay, ref S[46], r_51));
_ = J.M(J.Get(m_56, N.position, ref S[47]), N.set, ref S[48], J.Add((Val)(X_16), x_48), y_50, J.Add((Val)(Z_17), z_49));
_ = J.Set(J.Get(m_56, N.userData, ref S[50]), N.level, ref S[51], "cinder");
_ = J.M(g_26, N.add, ref S[52], m_56);
Val q_57 = J.O(L1, i_53, J.Add((Val)(X_16), x_48), J.Add((Val)(Z_17), z_49), y_50, r_51, kind_52, m_56, 0d, 0d, 0d, 0d, J.O(L2, J.Add((Val)(X_16), x_48), J.Add((Val)(Z_17), z_49), (J.N(r_51) * 1.02d), y_50, (J.N(y_50) - 7d), true));
_ = J.M(J.Get(J.Get(q_57, N.m, ref S[53]), N.scale, ref S[54]), N.setScalar, ref S[55], 1d);
_ = J.M(J.Get(G_25, N.platforms, ref S[56]), N.push, ref S[57], J.Get(q_57, N.pf, ref S[58]));
if (J.Eq(kind_52, (Val)("f"))) { _ = J.Set(q_57, N.mouth, ref S[60], (Val)new Three.Mesh(J.M((Val)new Three.CircleGeometry(1.36d, 22d), N.rotateX, ref S[59], ((-Math.PI) / 2d)), (Val)new Three.MeshBasicMaterial(J.O(L3, 4856336d))));
_ = J.Set(J.Get(J.Get(q_57, N.mouth, ref S[63]), N.position, ref S[64]), N.y, ref S[65], 0.3d);
_ = J.M(m_56, N.add, ref S[66], J.Get(q_57, N.mouth, ref S[67]));
_ = J.Set(q_57, N.glow, ref S[68], M_fx.glowSprite_24((Val)(16747056d), 0.01d, 0.9d));
_ = J.Set(J.Get(J.Get(q_57, N.glow, ref S[71]), N.position, ref S[72]), N.y, ref S[73], 1.2d);
_ = J.M(m_56, N.add, ref S[74], J.Get(q_57, N.glow, ref S[75]));
_ = J.Set(q_57, N.col, ref S[76], M_fx.lightBeam_29((Val)(16752704d), 26d, 1.5d));
_ = J.Set(J.Get(q_57, N.col, ref S[78]), N.visible, ref S[79], false);
_ = J.M(m_56, N.add, ref S[80], J.Get(q_57, N.col, ref S[81]));
_ = J.Set(q_57, N.at, ref S[84], (Val)new Three.Vector3(J.X(q_57, ref S[82]), J.Add(y_50, (Val)(0.6d)), J.Z(q_57, ref S[83])));
}
return q_57;
})));
_ = J.Set(self, N.side, ref S[86], J.A());
Val lit_30 = (Val)new Three.MeshBasicMaterial(J.O(L3, 16754768d));
Val wg_31 = (Val)new Three.PlaneGeometry(1.1d, 1.7d);
{ double i_58 = 0d;
for (; (i_58 < 26d); i_58++) { { double s_59 = (J.T((i_58 % 2d)) ? 1d : (-1d));
double z_60 = (322d - (i_58 * 8.6d));
double hgt_61 = ((6d + ((i_58 * 37d) % 13d)) + ((322d - z_60) * 0.08d));
double r_62 = (3d + (((i_58 * 7d) % 5d) * 0.5d));
Val m_63 = kiln_28((Val)(r_62), (Val)((hgt_61 + 8d)), false);
_ = J.M(J.Get(m_63, N.position, ref S[87]), N.set, ref S[88], (X_16 + (s_59 * (19d + ((i_58 * 13d) % 9d)))), hgt_61, (Z_17 + z_60));
_ = J.Set(J.Get(m_63, N.rotation, ref S[90]), N.y, ref S[91], i_58);
_ = J.M(g_26, N.add, ref S[92], m_63);
{ double k_64 = 0d;
for (; (k_64 < 2d); k_64++) { { Val w_65 = (Val)new Three.Mesh(wg_31, lit_30);
_ = J.M(J.Get(w_65, N.position, ref S[93]), N.set, ref S[94], ((((-s_59) * Lib.Cos((k_64 - 0.5d))) * r_62) * 1.13d), ((-3d) - (k_64 * 2.4d)), ((Lib.Sin((k_64 - 0.5d)) * r_62) * 1.13d));
_ = J.Set(J.Get(w_65, N.rotation, ref S[96]), N.y, ref S[97], (((((-s_59) * Math.PI) / 2d) + (s_59 * (k_64 - 0.5d))) - i_58));
_ = J.Set(J.Get(w_65, N.rotation, ref S[99]), N.y, ref S[100], 0d);
_ = J.M(w_65, N.lookAt, ref S[101], (J.Xn(J.Get(w_65, N.position, ref S[102]), ref S[103]) * 3d), J.Y(J.Get(w_65, N.position, ref S[104]), ref S[105]), (J.Zn(J.Get(w_65, N.position, ref S[106]), ref S[107]) * 3d));
_ = J.M(m_63, N.add, ref S[108], w_65);
} } }
_ = J.M(J.Get(self, N.side, ref S[109]), N.push, ref S[110], J.O(L4, m_63, (Z_17 + z_60), hgt_61, 0d));
} } }
Val mat_32 = J.Set(self, N.mat, ref S[114], (Val)new Three.MeshBasicMaterial(J.O(L5, J.M(J.Get(J.Get(G_25, N.cinder, ref S[111]), N.tex, ref S[112]), N.clone, ref S[113]), (Val)new Three.Color(1.6d, 0.8d, 0.45d))));
_ = J.Set(J.Get(mat_32, N.map, ref S[119]), N.wrapS, ref S[120], J.Set(J.Get(mat_32, N.map, ref S[117]), N.wrapT, ref S[118], Three.RepeatWrapping));
_ = J.M(J.Get(J.Get(mat_32, N.map, ref S[121]), N.repeat, ref S[122]), N.set, ref S[123], 12d, 32d);
Val pl_33 = J.Set(self, N.lava, ref S[125], (Val)new Three.Mesh(J.M((Val)new Three.PlaneGeometry(150d, 330d), N.rotateX, ref S[124], ((-Math.PI) / 2d)), mat_32));
_ = J.M(J.Get(pl_33, N.position, ref S[126]), N.set, ref S[127], X_16, J.Y(self, ref S[128]), (Z_17 + 246d));
_ = J.Set(J.Get(pl_33, N.userData, ref S[130]), N.crisp, ref S[131], true);
_ = J.M(g_26, N.add, ref S[132], pl_33);
Val lip_34 = J.Set(self, N.lip, ref S[134], (Val)new Three.Mesh(J.M((Val)new Three.CylinderGeometry(3.4d, 3.4d, 96d, 14d, 1d), N.rotateZ, ref S[133], (Math.PI / 2d)), mat_32));
_ = J.Set(J.Get(lip_34, N.scale, ref S[136]), N.y, ref S[137], 0.7d);
_ = J.Set(J.Get(lip_34, N.userData, ref S[139]), N.crisp, ref S[140], true);
_ = J.M(g_26, N.add, ref S[141], lip_34);
_ = J.Set(self, N.lipGlow, ref S[142], J.A());
{ double i_66 = (-3d);
for (; (i_66 <= 3d); i_66++) { { Val q_67 = M_fx.glowSprite_24((Val)(16742952d), 22d, 0.4d);
_ = J.M(g_26, N.add, ref S[143], q_67);
_ = J.M(J.Get(self, N.lipGlow, ref S[144]), N.push, ref S[145], q_67);
} } }
_ = J.Set(self, N.ferro, ref S[150], J.New((Val)M_kin.Actor_24, "ferro", (Val)new Three.Vector3((J.Xn(QUAY_21, ref S[146]) - 3d), J.Y(QUAY_21, ref S[147]), (J.Zn(QUAY_21, ref S[148]) - 1.4d)), J.Get(G_25, N.scene, ref S[149]), "cinder"));
_ = J.M(J.Get(self, N.ferro, ref S[151]), N.stand, ref S[152]);
_ = J.Set(self, N.nan, ref S[154], J.New((Val)M_kin.Actor_24, "nan", (Val)new Three.Vector3((X_16 + 5.5d), 0d, (Z_17 + 60d)), J.Get(G_25, N.scene, ref S[153]), "cinder"));
_ = J.Set(J.Get(J.Get(self, N.nan, ref S[163]), N.pos, ref S[164]), N.y, ref S[165], M_world.groundAt_145(J.Xn(J.Get(J.Get(self, N.nan, ref S[157]), N.pos, ref S[158]), ref S[159]), J.Zn(J.Get(J.Get(self, N.nan, ref S[160]), N.pos, ref S[161]), ref S[162]), 40d));
_ = J.Set(J.Get(self, N.nan, ref S[167]), N.rest, ref S[168], "Sit_Floor_Idle");
_ = J.M(J.Get(self, N.nan, ref S[169]), N.play, ref S[170], "Sit_Floor_Idle");
_ = J.Set(J.Get(self, N.nan, ref S[172]), N.watch, ref S[173], false);
_ = J.Set(J.Get(self, N.nan, ref S[175]), N.yaw, ref S[176], (-0.5d));
_ = J.M(self, N.step, ref S[177]);
if (J.T(J.Get(J.Get(self, N.S, ref S[178]), N.done, ref S[179]))) { _ = J.M(self, N.clear, ref S[180]);
}
return default(Val);
}
public static Val Street_24_get_on(Val self) { return (Val)((!J.T(J.Get(J.Get(self, N.S, ref S[181]), N.done, ref S[182])) && !!J.T((J.NN(out Val t24, J.Get(J.Get(self, N.G, ref S[183]), N.loss, ref S[184])) ? J.M(t24, N.gone, ref S[185]) : default(Val)))));
}
public static Val Street_24_quay(Val self, Val r_68) { Val s_69 = J.New((Val)M_beasts.Sculpt_13);
Val g_70 = (Val)new Three.Group();
_ = J.M(s_69, N.add, ref S[186], M_beasts.lathe_11(J.A(J.A((J.N(r_68) * 0.8d), (-9d)), J.A((J.N(r_68) * 0.86d), (-4d)), J.A((J.N(r_68) * 0.96d), (-1.2d)), J.A(r_68, (-0.5d)), J.A(r_68, 0d), J.A(0.02d, 0d)), Val.Null, 30d), 9075316d);
{ double i_71 = 0d;
for (; (i_71 < 5d); i_71++) { { double a_72 = (2.2d + (i_71 * 0.42d));
double x_73 = ((Lib.Cos(a_72) * J.N(r_68)) * 0.72d);
double z_74 = (((Lib.Sin(a_72) * J.N(r_68)) * 0.72d) - 2d);
_ = J.M(s_69, N.add, ref S[187], M_beasts.lathe_11(J.A(J.A(0.02d, 0d), J.A(0.3d, 0d), J.A(0.42d, 0.35d), J.A(0.3d, 0.75d), J.A(0.14d, 0.95d), J.A(0.24d, 1.15d)), Val.Null, 16d), J.At(J.A(8048872d, 15239872d, 15777888d, 9101472d, 11569904d), i_71), J.A(x_73, 0d, z_74), J.A(0d, 0d, 0d), (1d + ((i_71 % 2d) * 0.4d)));
} } }
_ = J.M(s_69, N.mesh, ref S[188], J.Get(self, N.clay, ref S[189]), g_70);
return g_70;
}
public static Val Street_24_step(Val self) { Val s_75 = J.New((Val)M_beasts.Sculpt_13);
Val p_76 = J.Get(J.Get(self, N.nan, ref S[190]), N.pos, ref S[191]);
_ = J.M(s_75, N.add, ref S[192], (Val)new Three.BoxGeometry(2.6d, 0.34d, 1.5d), 10128000d, J.A(0d, 0.12d, 0d));
Val m_77 = (Val)new Three.Group();
_ = J.M(s_75, N.mesh, ref S[193], J.Get(self, N.clay, ref S[194]), m_77);
_ = J.M(J.Get(m_77, N.position, ref S[195]), N.copy, ref S[196], p_76);
_ = J.Set(J.Get(m_77, N.rotation, ref S[198]), N.y, ref S[199], (-0.5d));
_ = J.Set(J.Get(m_77, N.userData, ref S[201]), N.level, ref S[202], "cinder");
_ = J.M(J.Get(J.Get(self, N.G, ref S[203]), N.scene, ref S[204]), N.add, ref S[205], m_77);
_ = J.Set(J.Tmp(out Val t27, J.Get(J.Get(self, N.nan, ref S[206]), N.pos, ref S[207])), N.y, ref S[209], (J.Yn(t27, ref S[208]) + 0.28d));
_ = J.Set(self, N.lap, ref S[212], J.M(J.M(p_76, N.clone, ref S[210]), N.add, ref S[211], (Val)new Three.Vector3((-0.25d), 1.05d, 0.55d)));
return default(Val);
}
public static Val Street_24_clear(Val self) { { Arr t28 = J.It(J.Get(self, N.roofs, ref S[213])); for (int it28 = 0; it28 < t28.n; it28++) { Val q_78 = t28.a[it28];
{ _ = J.Set(J.Get(q_78, N.pf, ref S[215]), N.top, ref S[216], (-10000d));
_ = J.Set(J.Get(q_78, N.pf, ref S[218]), N.bottom, ref S[219], ((-10000d) - 1d));
} } }
_ = J.Set(J.Get(self, N.g, ref S[221]), N.visible, ref S[222], false);
_ = J.Set(J.Get(J.Get(self, N.ferro, ref S[225]), N.model, ref S[226]), N.visible, ref S[227], false);
if (J.T(J.Get(J.Get(self, N.ferro, ref S[228]), N.flame, ref S[229]))) { _ = J.Set(J.Get(J.Get(J.Get(self, N.ferro, ref S[233]), N.flame, ref S[234]), N.g, ref S[235]), N.visible, ref S[236], false);
}
if (J.T(J.Get(J.Get(self, N.S, ref S[237]), N.tide, ref S[238]))) { _ = J.Set(J.Get(J.Get(self, N.nan, ref S[241]), N.model, ref S[242]), N.visible, ref S[243], true);
}
return default(Val);
}
public static Val Street_24_spawnAt(Val self) { return (J.T(J.Get(self, N.on, ref S[244])) ? (Val)new Three.Vector3(J.X(QUAY_21, ref S[245]), (J.Yn(QUAY_21, ref S[246]) + 0.2d), J.Z(QUAY_21, ref S[247])) : Val.Null);
}
public static Val Street_24_next(Val self) { return (J.T(J.Get(self, N.on, ref S[248])) ? J.O(L6, "Get across the roofs before the street sinks", J.Get(J.At(J.Get(self, N.roofs, ref S[249]), Lib.Min(J.N(J.Add(J.Get(self, N.last, ref S[250]), (Val)(1d))), (J.Len(J.Get(self, N.roofs, ref S[251])) - 1d))), N.pf, ref S[252]), "cinder") : (((J.T(J.Get(J.Get(self, N.S, ref S[253]), N.done, ref S[254])) && !J.T(J.Get(J.Get(self, N.S, ref S[255]), N.tide, ref S[256]))) && J.T(J.M(J.Get(J.Get(J.Get(J.Get(self, N.G, ref S[257]), N.loss, ref S[258]), N.S, ref S[259]), N.wisps, ref S[260]), N.includes, ref S[261], "tide"))) ? J.O(L6, "Talk to the old woman on the step", J.Get(J.Get(self, N.nan, ref S[262]), N.pos, ref S[263]), "cinder") : Val.Null));
}
public static Val Street_24_begin(Val self) { Val G_79 = J.Get(self, N.G, ref S[264]);
_ = J.Set(self, N.run, ref S[265], 1d);
_ = J.Set(self, N.front, ref S[267], (J.Zn(QUAY_21, ref S[266]) + 34d));
_ = M_audio.sfx_20((Val)("thunder"), default(Val));
_ = J.M(G_79, N.shake, ref S[268], 0.8d);
_ = M_input.rumble_8(1d, 0.8d, 900d);
_ = J.M(J.Get(G_79, N.ui, ref S[269]), N.call, ref S[270], "Juniper", "The street's sinking! Take the roofs! I'll bring the ship round!", 5d);
_ = J.M(J.Get(G_79, N.ui, ref S[271]), N.objective, ref S[272], "Get across the roofs before the street sinks", 9d);
_ = J.Set(self, N.sayT, ref S[273], 5.2d);
_ = J.Set(self, N.sayQ, ref S[274], J.A("Ferro", "I'll go with the ship! The vases can't swim!"));
return default(Val);
}
public static Val Street_24_throwTo(Val self, Val q_80) { Val G_81 = J.Get(self, N.G, ref S[275]);
Val pl_82 = J.Get(G_81, N.player, ref S[276]);
Val n_83 = J.GetK(J.Get(self, N.roofs, ref S[277]), J.Add(J.Get(q_80, N.i, ref S[278]), (Val)(1d)));
Val to_84 = (J.T(n_83) ? J.M(v_15, N.set, ref S[279], J.X(n_83, ref S[280]), J.Y(n_83, ref S[281]), J.Z(n_83, ref S[282])) : J.M(v_15, N.copy, ref S[283], END_22));
double gk_85 = (J.T(out double t35, J.Gn(G_81, N.gravK, ref S[284])) ? t35 : 1d);
double dy_86 = (J.Yn(to_84, ref S[285]) - J.Yn(J.Get(pl_82, N.pos, ref S[286]), ref S[287]));
double h_87 = (Lib.Max(dy_86, 0d) + (J.T(n_83) ? 6.5d : 15d));
double vy_88 = Math.Sqrt((((2d * UP_18) * gk_85) * h_87));
double T_89 = ((vy_88 / (UP_18 * gk_85)) + Math.Sqrt(((2d * (h_87 - dy_86)) / (DOWN_19 * gk_85))));
_ = J.Set(J.Get(pl_82, N.pos, ref S[292]), N.y, ref S[293], Lib.Max(J.Yn(J.Get(pl_82, N.pos, ref S[289]), ref S[290]), (J.Yn(q_80, ref S[291]) + 0.5d)));
_ = J.M(J.Get(pl_82, N.vel, ref S[294]), N.set, ref S[295], ((J.Xn(to_84, ref S[296]) - J.Xn(J.Get(pl_82, N.pos, ref S[297]), ref S[298])) / T_89), vy_88, ((J.Zn(to_84, ref S[299]) - J.Zn(J.Get(pl_82, N.pos, ref S[300]), ref S[301])) / T_89));
_ = J.Set(pl_82, N.grounded, ref S[302], false);
_ = J.Set(pl_82, N.standingOn, ref S[303], Val.Null);
_ = J.Set(pl_82, N.launched, ref S[304], true);
_ = J.Set(pl_82, N.jumpsUsed, ref S[305], 0d);
_ = J.Set(pl_82, N.pound, ref S[306], 0d);
_ = J.Set(pl_82, N.dodgeT, ref S[307], 0d);
_ = J.Set(pl_82, N.airT, ref S[308], 0.1d);
_ = J.Set(pl_82, N.cannonT, ref S[309], (T_89 + 0.3d));
_ = J.Set(pl_82, N.yaw, ref S[314], Lib.Atan2(J.Xn(J.Get(pl_82, N.vel, ref S[310]), ref S[311]), J.Zn(J.Get(pl_82, N.vel, ref S[312]), ref S[313])));
_ = J.M(pl_82, N.play, ref S[315], "Jump_Start", 0.05d, true, 1.5d);
_ = M_audio.sfx_20((Val)("thunder"), default(Val));
_ = M_audio.sfx_20((Val)("gust"), default(Val));
_ = M_input.rumble_8(1d, 0.7d, 350d);
_ = J.M(G_81, N.shake, ref S[316], 0.5d);
_ = M_fx.burst_22(J.Get(q_80, N.at, ref S[317]), J.O(L7, 90d, 16752704d, 14d, 1d, 0.9d, 12d));
_ = J.Set(self, N.flew, ref S[319], J.Get(q_80, N.i, ref S[318]));
if (!J.T(n_83)) { _ = J.M(J.Get(G_81, N.ui, ref S[320]), N.call, ref S[321], "Ember", "We're higher than the lighthouse!", 4d);
} else if (J.Eq(J.Get(q_80, N.i, ref S[322]), (Val)(2d))) { _ = J.M(J.Get(G_81, N.ui, ref S[323]), N.call, ref S[324], "Ember", "Ha! That's for Tide! And Terra! And Gale!", 4d);
} else if (J.Eq(J.Get(q_80, N.i, ref S[325]), (Val)(6d))) { _ = J.M(J.Get(G_81, N.ui, ref S[326]), N.call, ref S[327], "Ember", "Don't look back! I looked back!", 4d);
}


return default(Val);
}
public static Val Street_24_fireAt(Val self, Val pos_90, Val r_91) { if (!J.T(J.Get(self, N.run, ref S[328]))) { return (Val)(false);
}
bool hit_92 = false;
{ Arr t37 = J.It(J.Get(self, N.roofs, ref S[329])); for (int it37 = 0; it37 < t37.n; it37++) { Val q_93 = t37.a[it37];
{ if (((((J.T(J.Get(q_93, N.at, ref S[330])) && !J.T(J.Get(q_93, N.lit, ref S[331]))) && !J.T(J.Get(q_93, N.sink, ref S[332]))) && (Lib.Hypot((J.Xn(q_93, ref S[337]) - J.Xn(pos_90, ref S[338])), (J.Zn(q_93, ref S[339]) - J.Zn(pos_90, ref S[340]))) < J.N(J.Add(r_91, (Val)(1.7d))))) && (Math.Abs((J.Yn(J.Get(q_93, N.at, ref S[344]), ref S[345]) - J.Yn(pos_90, ref S[346]))) < J.N(J.Add(r_91, (Val)(1.6d)))))) { _ = J.Set(q_93, N.lit, ref S[347], 9d);
_ = (hit_92 = true);
_ = M_audio.sfx_20((Val)("burn"), default(Val));
_ = M_audio.sfx_20((Val)("brazier"), default(Val));
_ = M_fx.burst_22(J.Get(q_93, N.at, ref S[348]), J.O(L7, 50d, 16752704d, 9d, 0.8d, 0.7d, 9d));
if (!J.T(J.Get(J.Get(self, N.said, ref S[349]), N.lit, ref S[350]))) { _ = J.Set(J.Get(self, N.said, ref S[352]), N.lit, ref S[353], 1d);
_ = J.M(J.Get(J.Get(self, N.G, ref S[354]), N.ui, ref S[355]), N.call, ref S[356], "Ember", "It's lit! Jump in!", 3d);
}
}
} } }
return (Val)(hit_92);
}
public static Val Street_24_waterAt(Val self) { return (Val)(false);
}
public static Val Street_24_gust(Val self) { return default(Val);
}
public static Val Street_24_pound(Val self) { return default(Val);
}
public static Val Street_24_targets(Val self, Val consider_94, Val wantFire_95) { if (((J.T(J.Get(self, N.on, ref S[357])) && J.T(wantFire_95)) && J.Eq(J.Get(J.Get(self, N.G, ref S[358]), N.level, ref S[359]), (Val)("cinder")))) { { Arr t39 = J.It(J.Get(self, N.roofs, ref S[360])); for (int it39 = 0; it39 < t39.n; it39++) { Val q_96 = t39.a[it39];
{ if (((J.T(J.Get(q_96, N.at, ref S[361])) && !J.T(J.Get(q_96, N.lit, ref S[362]))) && !J.T(J.Get(q_96, N.sink, ref S[363])))) { _ = J.C(consider_94, J.Get(q_96, N.at, ref S[364]), 0.5d);
}
} } }
}
return default(Val);
}
public static Val Street_24_solidHit(Val self, Val p_97) { return (J.T(out Val t40, (J.T(out Val t41, J.Get(J.Get(self, N.g, ref S[365]), N.visible, ref S[366])) ? (Val)(J.Eq(J.Get(J.Get(self, N.G, ref S[367]), N.level, ref S[368]), (Val)("cinder"))) : t41)) ? J.M(J.Get(self, N.roofs, ref S[369]), N.some, ref S[370], J.F1((_19, q_98) => (Val)((((!J.T(J.Get(q_98, N.at, ref S[371])) && (J.Yn(p_97, ref S[375]) < ((J.Yn(q_98, ref S[376]) + J.Gn(q_98, N.dy, ref S[377])) - 0.2d))) && (J.Yn(p_97, ref S[380]) > (J.Yn(q_98, ref S[381]) - 9d))) && (Lib.Hypot((J.Xn(p_97, ref S[387]) - J.Xn(q_98, ref S[388])), (J.Zn(p_97, ref S[389]) - J.Zn(q_98, ref S[390]))) < J.Gn(q_98, N.r, ref S[391])))))) : t40);
}
public static Val Street_24_interact(Val self, Val p_99) { return ((((J.Eq(J.Get(J.Get(self, N.G, ref S[392]), N.level, ref S[393]), (Val)("cinder")) && !J.T(J.Get(self, N.on, ref S[394]))) && J.T(J.Get(J.Get(J.Get(self, N.nan, ref S[395]), N.model, ref S[396]), N.visible, ref S[397]))) && (J.N(J.M(p_99, N.distanceTo, ref S[401], J.Get(J.Get(self, N.nan, ref S[402]), N.pos, ref S[403]))) < 3.6d)) ? J.O(L8, "<span class=\"btn x\">X</span> Talk to the old woman", J.F0((_21) => J.M(self, N.talk, ref S[404]))) : Val.Null);
}
public static Val Street_24_talk(Val self) { Val G_100 = default(Val);
G_100 = J.Get(self, N.G, ref S[405]);
if ((!J.T(J.M(J.Get(J.Get(J.Get(G_100, N.loss, ref S[406]), N.S, ref S[407]), N.wisps, ref S[408]), N.includes, ref S[409], "tide")) || J.T(J.Get(J.Get(self, N.S, ref S[410]), N.tide, ref S[411])))) { _ = J.Set(self, N.n, ref S[413], J.Add((J.T(out Val t43, J.Get(self, N.n, ref S[412])) ? t43 : (Val)(0d)), (Val)(1d)));
_ = J.M(J.Get(G_100, N.ui, ref S[414]), N.say, ref S[415], "The old woman on the step", J.A((J.T(J.Get(J.Get(G_100, N.state, ref S[416]), N.heart6, ref S[417])) ? J.At(J.A("It's chilly tonight. I'd forgotten chilly. I've put a cardigan on.", "They're all standing round that cold furnace looking at their hands. It'll do them good."), (J.N(J.Get(self, N.n, ref S[418])) % 2d)) : J.At(J.A("The furnace is right in the middle of town. You can't miss it. It's the thing that's on fire.", "I told them one bowl. \"We only want to make one bowl.\" That was three years ago.", "No, I'm all right here. I've got my feet in a bucket."), (J.N(J.Get(self, N.n, ref S[419])) % 3d)))));
return default(Val);
}
_ = J.M(J.Get(G_100, N.story, ref S[420]), N.scene, ref S[421], J.A(J.A("nan", "Is this yours? It came in at my window and put my stove out.", "I didn't mind. It's the first time I've been cool in three years."), J.A("ember", "Tide! You're huge! How did you get so big?"), J.A("nan", "It's been in my rain barrel. And the bath. And then the well.", "Your piece of the sun is in the big furnace. They put it in to make one bowl, and it was the loveliest bowl anybody ever saw, and they've not been able to stop since.", "Somebody has to put that fire out. They won't.")), J.F0((_23) => { _ = J.Set(J.Get(self, N.S, ref S[423]), N.tide, ref S[424], 1d);
_ = J.M(J.Get(G_100, N.loss, ref S[425]), N.back, ref S[426], "tide");
_ = J.M(J.Get(G_100, N.ui, ref S[427]), N.objective, ref S[428], J.M(J.Get(G_100, N.cinder, ref S[429]), N.goal, ref S[430]), 14d);
_ = J.M(G_100, N.save, ref S[431]);
return default(Val);
}));
return default(Val);
}
public static Val Street_24_update(Val self, Val dt_101) { Val G_102 = J.Get(self, N.G, ref S[432]);
Val pl_103 = J.Get(G_102, N.player, ref S[433]);
Val p_104 = J.Get(pl_103, N.pos, ref S[434]);
if (!J.Eq(J.Get(G_102, N.level, ref S[435]), (Val)("cinder"))) { return default(Val);
}
_ = J.Set(self, N.t, ref S[437], J.Add(J.Get(self, N.t, ref S[436]), dt_101));
Val Wd_105 = (J.T(out Val t45, (J.NN(out Val t46, J.Get(G_102, N.loss, ref S[438])) ? J.M(t46, N.gone, ref S[439]) : default(Val))) ? t45 : (J.T(out Val t47, J.Get(J.Get(self, N.S, ref S[440]), N.done, ref S[441])) ? J.Get(J.Get(self, N.S, ref S[442]), N.nan, ref S[443]) : t47));
_ = J.Set(J.Get(J.Get(self, N.nan, ref S[450]), N.model, ref S[451]), N.visible, ref S[452], (!!J.T((J.NN(out Val t50, J.Get(G_102, N.loss, ref S[446])) ? J.M(t50, N.gone, ref S[447]) : default(Val))) || !!J.T(J.Get(J.Get(G_102, N.state, ref S[448]), N.heart6, ref S[449]))));
if (J.T(J.Get(J.Get(self, N.nan, ref S[453]), N.flame, ref S[454]))) { _ = J.Set(J.Get(J.Get(J.Get(self, N.nan, ref S[458]), N.flame, ref S[459]), N.g, ref S[460]), N.visible, ref S[461], false);
}
if ((J.T(J.Get(J.Get(J.Get(self, N.nan, ref S[462]), N.model, ref S[463]), N.visible, ref S[464])) && (Lib.Hypot((J.Xn(p_104, ref S[473]) - J.Xn(J.Get(J.Get(self, N.nan, ref S[474]), N.pos, ref S[475]), ref S[476])), (J.Zn(p_104, ref S[477]) - J.Zn(J.Get(J.Get(self, N.nan, ref S[478]), N.pos, ref S[479]), ref S[480]))) < 80d))) { _ = J.M(J.Get(self, N.nan, ref S[481]), N.update, ref S[482], dt_101, G_102);
}
if (((J.T(J.Get(J.Get(J.Get(self, N.nan, ref S[483]), N.model, ref S[484]), N.visible, ref S[485])) && !J.T(J.Get(J.Get(self, N.S, ref S[486]), N.tide, ref S[487]))) && J.T(J.M(J.Get(J.Get(J.Get(G_102, N.loss, ref S[488]), N.S, ref S[489]), N.wisps, ref S[490]), N.includes, ref S[491], "tide")))) { Val w_108 = J.Get(J.Get(G_102, N.wisps, ref S[492]), N.tide, ref S[493]);
_ = J.Set(J.Get(w_108, N.obj, ref S[495]), N.visible, ref S[496], true);
_ = J.Set(J.Tmp(out Val t53, J.M(J.Get(J.Get(w_108, N.obj, ref S[497]), N.position, ref S[498]), N.copy, ref S[499], J.Get(self, N.lap, ref S[500]))), N.y, ref S[503], (J.Yn(t53, ref S[501]) + (Lib.Sin((J.N(J.Get(self, N.t, ref S[502])) * 1.8d)) * 0.06d)));
_ = J.M(J.Get(J.Get(w_108, N.obj, ref S[504]), N.scale, ref S[505]), N.setScalar, ref S[506], 1.35d);
_ = J.Set(J.Get(J.Get(w_108, N.obj, ref S[509]), N.userData, ref S[510]), N.level, ref S[511], "cinder");
}
if (!J.T(J.Get(self, N.on, ref S[512]))) { if (J.T(J.Get(J.Get(self, N.g, ref S[513]), N.visible, ref S[514]))) { _ = J.M(self, N.clear, ref S[515]);
}
return default(Val);
}
if (!J.T(J.Get(J.Get(self, N.g, ref S[516]), N.visible, ref S[517]))) { _ = J.Set(J.Get(self, N.g, ref S[519]), N.visible, ref S[520], true);
}
if (((!J.Eq(J.Get(J.Get(G_102, N.voyage, ref S[521]), N.at, ref S[522]), (Val)("cstreet")) && !J.T(J.Get(J.Get(G_102, N.voyage, ref S[523]), N.travel, ref S[524]))) && J.T(J.Get(J.Get(G_102, N.state, ref S[525]), N.ship, ref S[526])))) { _ = J.M(J.Get(G_102, N.voyage, ref S[527]), N.moorAt, ref S[528], "cstreet");
}
_ = J.M(J.Get(self, N.ferro, ref S[529]), N.update, ref S[530], dt_101, G_102);
_ = J.Set(J.Tmp(out Val t56, J.Get(J.Get(J.Get(self, N.mat, ref S[531]), N.map, ref S[532]), N.offset, ref S[533])), N.y, ref S[535], (J.Yn(t56, ref S[534]) + (J.N(dt_101) * 0.012d)));
_ = J.Set(J.Tmp(out Val t57, J.Get(J.Get(J.Get(self, N.mat, ref S[536]), N.map, ref S[537]), N.offset, ref S[538])), N.x, ref S[540], (J.Xn(t57, ref S[539]) + (J.N(dt_101) * 0.004d)));
if (((J.Set(self, N.sayT, ref S[544], (J.Gn(self, N.sayT, ref S[543]) - J.N(dt_101))) <= 0d) && J.T(J.Get(self, N.sayQ, ref S[545])))) { _ = J.MN(J.Get(G_102, N.ui, ref S[547]), N.call, ref S[548], J.A0().AddAll(J.Get(self, N.sayQ, ref S[546])).Add(4d));
_ = J.Set(self, N.sayQ, ref S[549], Val.Null);
}
if (!J.T(J.Get(self, N.run, ref S[550]))) { _ = J.Set(J.Get(self, N.lip, ref S[552]), N.visible, ref S[553], false);
_ = J.Set(self, N.wait, ref S[559], J.Add((J.T(out Val t59, J.Get(self, N.wait, ref S[554])) ? t59 : (Val)(0d)), (((J.T(J.Get(pl_103, N.grounded, ref S[555])) && !J.T(J.Get(pl_103, N.frozen, ref S[556]))) && !J.T(J.Get(J.Get(G_102, N.voyage, ref S[557]), N.travel, ref S[558]))) ? dt_101 : (Val)(0d))));
if (((J.N(J.Get(self, N.wait, ref S[561])) > 1.2d) && !J.T(J.Get(J.Get(self, N.said, ref S[562]), N.hi, ref S[563])))) { _ = J.Set(J.Get(self, N.said, ref S[565]), N.hi, ref S[566], 1d);
_ = J.M(J.Get(G_102, N.ui, ref S[567]), N.call, ref S[568], "Ferro", "You've come at a bad time! No, you haven't! Look at this vase!", 4d);
}
if (((J.N(J.Get(self, N.wait, ref S[570])) > 4.6d) || ((J.N(J.Get(self, N.wait, ref S[572])) > 0d) && (J.Zn(p_104, ref S[575]) < (J.Zn(QUAY_21, ref S[576]) - 7d))))) { _ = J.M(self, N.begin, ref S[577]);
}
return default(Val);
}
double lead_106 = (J.N(J.Get(self, N.front, ref S[578])) - J.Zn(p_104, ref S[579]));
double sp_107 = ((lead_106 > 40d) ? 15d : ((lead_106 > 26d) ? 8.4d : 6.2d));
if ((J.Gn(pl_103, N.hp, ref S[581]) > 0d)) { _ = J.Set(self, N.front, ref S[583], (J.N(J.Get(self, N.front, ref S[582])) - (sp_107 * J.N(dt_101))));
}
_ = J.Set(self, N.y, ref S[585], Lib.Min(1.2d, (J.Yn(self, ref S[584]) + (J.N(dt_101) * 0.1d))));
_ = J.Set(J.Get(J.Get(self, N.lava, ref S[589]), N.position, ref S[590]), N.y, ref S[591], J.Y(self, ref S[588]));
_ = J.Set(J.Get(self, N.lip, ref S[593]), N.visible, ref S[594], true);
_ = J.M(J.Get(J.Get(self, N.lip, ref S[595]), N.position, ref S[596]), N.set, ref S[597], X_16, ((J.Yn(self, ref S[598]) + 0.2d) + (Lib.Sin((J.N(J.Get(self, N.t, ref S[599])) * 3d)) * 0.3d)), J.Get(self, N.front, ref S[600]));
_ = J.Set(J.Tmp(out Val t63, J.Get(J.Get(self, N.lip, ref S[601]), N.rotation, ref S[602])), N.x, ref S[604], (J.Xn(t63, ref S[603]) - (J.N(dt_101) * 1.4d)));
_ = J.M(J.Get(self, N.lipGlow, ref S[605]), N.forEach, ref S[606], J.F2((_25, q_109, i_110) => J.M(J.Get(q_109, N.position, ref S[607]), N.set, ref S[608], (X_16 + ((J.N(i_110) - 3d) * 14d)), ((J.Yn(self, ref S[609]) + 3.5d) + (Lib.Sin(J.N(J.Add((Val)((J.N(J.Get(self, N.t, ref S[610])) * 4d)), i_110))) * 0.8d)), (J.N(J.Get(self, N.front, ref S[611])) - 1d))));
if ((Lib.Random() < (J.N(dt_101) * 50d))) { _ = M_fx.spawn_19(J.M(v_15, N.set, ref S[612], (X_16 + ((Lib.Random() - 0.5d) * 70d)), (J.Yn(self, ref S[613]) + 2d), (J.N(J.Get(self, N.front, ref S[614])) - 2d)), J.O(L9, 0d, (7d + (Lib.Random() * 6d)), (-5d)), J.O(L10, ((Lib.Random() < 0.5d) ? 16742952d : 16760928d), 1.2d, 0.8d, 9d));
}
if (((Math.Floor((J.N(J.Get(self, N.t, ref S[615])) * 0.7d)) != Math.Floor(((J.N(J.Get(self, N.t, ref S[616])) - J.N(dt_101)) * 0.7d))) && (lead_106 < 34d))) { _ = M_audio.sfx_20((Val)("growl"), 0.3d);
_ = J.M(G_102, N.shake, ref S[617], 0.12d);
}
{ Arr t64 = J.It(J.Get(self, N.roofs, ref S[618])); for (int it64 = 0; it64 < t64.n; it64++) { Val q_111 = t64.a[it64];
{ bool here_112 = J.Eq(J.Get(pl_103, N.standingOn, ref S[619]), J.Get(q_111, N.pf, ref S[620]));
if (((here_112 && J.T(J.Get(pl_103, N.grounded, ref S[621]))) && !J.T(J.Get(q_111, N.sink, ref S[622])))) { if (J.Gt(J.Get(q_111, N.i, ref S[625]), J.Get(self, N.last, ref S[626]))) { _ = J.Set(self, N.last, ref S[628], J.Get(q_111, N.i, ref S[627]));
if (J.Eq(J.Get(q_111, N.i, ref S[629]), (Val)(11d))) { _ = J.M(J.Get(G_102, N.ui, ref S[630]), N.call, ref S[631], "Ember", "I can see the end! There's somebody sitting on a step!", 4d);
}
if (J.Eq(J.Get(q_111, N.i, ref S[632]), (Val)(14d))) { _ = J.M(J.Get(G_102, N.ui, ref S[633]), N.call, ref S[634], "Ember", "Big one! That's the big one! Light it!", 4d);
}
}
if ((J.Eq(J.Get(q_111, N.kind, ref S[635]), (Val)("c")) && !J.T(J.Get(q_111, N.crack, ref S[636])))) { _ = J.Set(q_111, N.crack, ref S[637], 1.7d);
_ = M_audio.sfx_20((Val)("clang"), default(Val));
_ = J.M(G_102, N.hintOnce, ref S[638], "street-crack", "That roof is going! Keep moving!", 3d);
}
}
if (((J.N(J.Get(q_111, N.crack, ref S[640])) > 0d) && (J.Set(q_111, N.crack, ref S[644], (J.N(J.Get(q_111, N.crack, ref S[643])) - J.N(dt_101))) <= 0d))) { _ = J.M(self, N.drop, ref S[645], q_111);
}
if ((!J.T(J.Get(q_111, N.sink, ref S[646])) && (J.Zn(q_111, ref S[649]) > (J.N(J.Get(self, N.front, ref S[650])) - 1d)))) { _ = J.M(self, N.drop, ref S[651], q_111);
}
if (J.T(J.Get(q_111, N.sink, ref S[652]))) { _ = J.Set(q_111, N.sink, ref S[654], J.Add(J.Get(q_111, N.sink, ref S[653]), dt_101));
double a_113 = Lib.Max(0d, (J.N(J.Get(q_111, N.sink, ref S[655])) - 0.5d));
_ = J.Set(q_111, N.dy, ref S[657], (-Lib.Min((J.Yn(q_111, ref S[656]) + 9d), ((a_113 * a_113) * 7d))));
_ = J.Set(J.Get(J.Get(q_111, N.m, ref S[663]), N.position, ref S[664]), N.y, ref S[665], ((J.Yn(q_111, ref S[660]) + J.Gn(q_111, N.dy, ref S[661])) + (J.T(a_113) ? 0d : (Lib.Sin((J.N(J.Get(self, N.t, ref S[662])) * 60d)) * 0.06d))));
_ = J.Set(J.Get(J.Get(q_111, N.m, ref S[668]), N.rotation, ref S[669]), N.x, ref S[670], ((-a_113) * 0.06d));
_ = J.Set(J.Get(J.Get(q_111, N.m, ref S[674]), N.rotation, ref S[675]), N.z, ref S[676], ((Lib.Sin((J.N(J.Get(q_111, N.i, ref S[673])) * 3d)) * a_113) * 0.09d));
_ = J.Set(J.Get(q_111, N.pf, ref S[684]), N.top, ref S[685], ((J.Gn(q_111, N.dy, ref S[680]) < (-J.Yn(q_111, ref S[681]))) ? (-10000d) : (J.Yn(q_111, ref S[682]) + J.Gn(q_111, N.dy, ref S[683]))));
_ = J.Set(J.Get(q_111, N.pf, ref S[689]), N.bottom, ref S[690], (J.N(J.Get(J.Get(q_111, N.pf, ref S[687]), N.top, ref S[688])) - 7d));
if ((J.Gn(q_111, N.dy, ref S[693]) <= (-(J.Yn(q_111, ref S[694]) + 9d)))) { _ = J.Set(J.Get(q_111, N.m, ref S[696]), N.visible, ref S[697], false);
}
}
if ((J.N(J.Get(q_111, N.crack, ref S[699])) > 0d)) { _ = J.Set(J.Get(J.Get(q_111, N.m, ref S[703]), N.rotation, ref S[704]), N.z, ref S[705], (Lib.Sin((J.N(J.Get(self, N.t, ref S[702])) * 40d)) * 0.008d));
}
if (J.T(J.Get(q_111, N.at, ref S[706]))) { if ((J.N(J.Get(q_111, N.lit, ref S[708])) > 0d)) { _ = J.Set(q_111, N.lit, ref S[710], (J.N(J.Get(q_111, N.lit, ref S[709])) - J.N(dt_101)));
_ = J.M(J.Get(J.Get(J.Get(q_111, N.mouth, ref S[711]), N.material, ref S[712]), N.color, ref S[713]), N.setHex, ref S[714], 16760928d);
_ = J.M(J.Get(J.Get(q_111, N.glow, ref S[715]), N.scale, ref S[716]), N.setScalar, ref S[717], (9d + Lib.Sin((J.N(J.Get(self, N.t, ref S[718])) * 14d))));
_ = J.Set(J.Get(q_111, N.col, ref S[720]), N.visible, ref S[721], true);
if ((Lib.Random() < (J.N(dt_101) * 60d))) { _ = M_fx.spawn_19(J.M(v_15, N.set, ref S[722], (J.Xn(q_111, ref S[723]) + ((Lib.Random() - 0.5d) * 2d)), (J.Yn(q_111, ref S[724]) + 0.6d), (J.Zn(q_111, ref S[725]) + ((Lib.Random() - 0.5d) * 2d))), J.O(L9, 0d, 16d, 0d), J.O(L11, ((Lib.Random() < 0.5d) ? 16742952d : 16765056d), 1d, 0.7d));
}
if ((((((!J.T(J.Get(q_111, N.sink, ref S[726])) && (Lib.Hypot((J.Xn(p_104, ref S[731]) - J.Xn(q_111, ref S[732])), (J.Zn(p_104, ref S[733]) - J.Zn(q_111, ref S[734]))) < 1.9d)) && (J.Yn(p_104, ref S[737]) > (J.Yn(q_111, ref S[738]) - 0.3d))) && (J.Yn(p_104, ref S[741]) < (J.Yn(q_111, ref S[742]) + 4d))) && !(J.Gn(pl_103, N.cannonT, ref S[744]) > 0d)) && (J.Gn(pl_103, N.hp, ref S[746]) > 0d))) { _ = J.M(self, N.throwTo, ref S[747], q_111);
}
} else { _ = J.Set(q_111, N.lit, ref S[748], 0d);
_ = J.M(J.Get(J.Get(J.Get(q_111, N.mouth, ref S[749]), N.material, ref S[750]), N.color, ref S[751]), N.setHex, ref S[752], 5906452d);
_ = J.M(J.Get(J.Get(q_111, N.glow, ref S[753]), N.scale, ref S[754]), N.setScalar, ref S[755], (2.4d + (Lib.Sin((J.N(J.Get(self, N.t, ref S[756])) * 3d)) * 0.4d)));
_ = J.Set(J.Get(q_111, N.col, ref S[758]), N.visible, ref S[759], false);
}
}
} } }
{ Arr t74 = J.It(J.Get(self, N.side, ref S[760])); for (int it74 = 0; it74 < t74.n; it74++) { Val q_114 = t74.a[it74];
{ if (((J.Zn(q_114, ref S[763]) > (J.N(J.Get(self, N.front, ref S[764])) - 4d)) && (J.N(J.Get(q_114, N.v, ref S[766])) < 9d))) { if (!J.T(J.Get(q_114, N.v, ref S[767]))) { _ = M_fx.burst_22(J.M(v_15, N.set, ref S[768], J.X(J.Get(J.Get(q_114, N.m, ref S[769]), N.position, ref S[770]), ref S[771]), (J.Yn(self, ref S[772]) + 2d), J.Z(q_114, ref S[773])), J.O(L7, 40d, 16747056d, 10d, 1.1d, 1d, 9d));
_ = M_audio.sfx_20((Val)("thud"), 0.5d);
}
_ = J.Set(q_114, N.v, ref S[775], J.Add(J.Get(q_114, N.v, ref S[774]), dt_101));
_ = J.Set(J.Get(J.Get(q_114, N.m, ref S[781]), N.position, ref S[782]), N.y, ref S[783], (J.Yn(q_114, ref S[778]) - ((J.N(J.Get(q_114, N.v, ref S[779])) * J.N(J.Get(q_114, N.v, ref S[780]))) * 3d)));
_ = J.Set(J.Get(J.Get(q_114, N.m, ref S[790]), N.rotation, ref S[791]), N.z, ref S[792], ((J.N(J.Get(q_114, N.v, ref S[786])) * 0.07d) * Lib.Sign((J.Xn(J.Get(J.Get(q_114, N.m, ref S[787]), N.position, ref S[788]), ref S[789]) - X_16))));
if ((J.N(J.Get(q_114, N.v, ref S[794])) >= 9d)) { _ = J.Set(J.Get(q_114, N.m, ref S[796]), N.visible, ref S[797], false);
}
}
} } }
if (((((J.Yn(p_104, ref S[800]) < (J.Yn(self, ref S[801]) + 1.2d)) && (J.Zn(p_104, ref S[803]) > (Z_17 + 84d))) && (J.Gn(pl_103, N.hp, ref S[805]) > 0d)) && !J.T(J.Get(pl_103, N.frozen, ref S[806])))) { _ = J.M(self, N.fall, ref S[807]);
return default(Val);
}
if (((J.T(J.Get(pl_103, N.grounded, ref S[808])) && !J.T(J.Get(pl_103, N.standingOn, ref S[809]))) && (J.Zn(p_104, ref S[811]) < (Z_17 + 82d)))) { _ = J.M(self, N.across, ref S[812]);
}
return default(Val);
}
public static Val Street_24_drop(Val self, Val q_115) { if (J.T(J.Get(q_115, N.sink, ref S[813]))) { return default(Val);
}
_ = J.Set(q_115, N.sink, ref S[814], 0.001d);
_ = J.Set(q_115, N.crack, ref S[815], 0d);
_ = M_audio.sfx_20((Val)("thud"), default(Val));
if ((Math.Abs((J.Zn(q_115, ref S[821]) - J.Zn(J.Get(J.Get(J.Get(self, N.G, ref S[822]), N.player, ref S[823]), N.pos, ref S[824]), ref S[825]))) < 30d)) { _ = J.M(J.Get(self, N.G, ref S[826]), N.shake, ref S[827], 0.3d);
_ = M_input.rumble_8(0.6d, 0.3d, 200d);
}
_ = M_fx.burst_22(J.M(v_15, N.set, ref S[828], J.X(q_115, ref S[829]), J.Y(q_115, ref S[830]), J.Z(q_115, ref S[831])), J.O(L12, 40d, 11571328d, 7d, 0.8d, 0.7d));
return default(Val);
}
public static Val Street_24_fall(Val self) { Val G_116 = J.Get(self, N.G, ref S[832]);
Val pl_117 = J.Get(G_116, N.player, ref S[833]);
Val i_118 = J.Get(self, N.last, ref S[834]);
_ = J.Set(pl_117, N.iframes, ref S[835], 0d);
_ = J.M(pl_117, N.hurt, ref S[836], J.M(v_15, N.set, ref S[837], J.X(J.Get(pl_117, N.pos, ref S[838]), ref S[839]), J.Y(self, ref S[840]), J.Z(J.Get(pl_117, N.pos, ref S[841]), ref S[842])), G_116);
_ = M_audio.sfx_20((Val)("burn"), default(Val));
_ = J.M(J.Get(G_116, N.ui, ref S[843]), N.flash, ref S[844], 0.45d, "#ff7a30");
_ = M_fx.burst_22(J.Get(pl_117, N.pos, ref S[845]), J.O(L7, 60d, 16747056d, 10d, 0.9d, 0.8d, 8d));
if ((J.Gn(pl_117, N.hp, ref S[847]) <= 0d)) { return default(Val);
}
{ Val k_120 = i_118;
for (; (J.N(k_120) < J.Len(J.Get(self, N.roofs, ref S[849]))); _ = (J.N(k_120 = J.N(k_120) + 1d) - 1d)) { { Val q_121 = J.GetK(J.Get(self, N.roofs, ref S[850]), k_120);
if ((J.Eq(J.Get(q_121, N.kind, ref S[851]), (Val)("c")) && (J.N(k_120) < (J.Len(J.Get(self, N.roofs, ref S[853])) - 1d)))) { continue;
}
_ = (i_118 = k_120);
break;
} } }
_ = J.M(self, N.rise, ref S[854], i_118);
Val q_119 = J.GetK(J.Get(self, N.roofs, ref S[855]), i_118);
_ = J.M(pl_117, N.teleport, ref S[856], (Val)new Three.Vector3(J.X(q_119, ref S[857]), (J.Yn(q_119, ref S[858]) + 0.3d), (J.Zn(q_119, ref S[859]) + (J.T(J.Get(q_119, N.at, ref S[860])) ? 3d : 0d))), Math.PI);
_ = J.Set(pl_117, N.iframes, ref S[861], 1.5d);
_ = J.Set(pl_117, N.cannonT, ref S[862], 0d);
_ = J.Set(self, N.front, ref S[864], (J.Zn(q_119, ref S[863]) + BACK_23));
_ = J.M(G_116, N.turnCamera, ref S[865], Math.PI, 0.2d);
_ = J.M(G_116, N.snapCamera, ref S[866]);
return default(Val);
}
public static Val Street_24_rise(Val self, Val from_122) { { Arr t78 = J.It(J.Get(self, N.roofs, ref S[867])); for (int it78 = 0; it78 < t78.n; it78++) { Val q_123 = t78.a[it78];
{ if (J.Ge(J.Get(q_123, N.i, ref S[869]), from_122)) { _ = J.Set(q_123, N.sink, ref S[873], J.Set(q_123, N.crack, ref S[872], J.Set(q_123, N.dy, ref S[871], J.Set(q_123, N.lit, ref S[870], 0d))));
_ = J.Set(J.Get(q_123, N.m, ref S[875]), N.visible, ref S[876], true);
_ = J.Set(J.Get(J.Get(q_123, N.m, ref S[880]), N.position, ref S[881]), N.y, ref S[882], J.Y(q_123, ref S[879]));
_ = J.M(J.Get(J.Get(q_123, N.m, ref S[883]), N.rotation, ref S[884]), N.set, ref S[885], 0d, 0d, 0d);
_ = J.Set(J.Get(q_123, N.pf, ref S[888]), N.top, ref S[889], J.Y(q_123, ref S[887]));
_ = J.Set(J.Get(q_123, N.pf, ref S[892]), N.bottom, ref S[893], (J.Yn(q_123, ref S[891]) - 7d));
}
} } }
{ Arr t83 = J.It(J.Get(self, N.side, ref S[894])); for (int it83 = 0; it83 < t83.n; it83++) { Val s_124 = t83.a[it83];
{ if (((J.Zn(s_124, ref S[897]) < J.N(J.Get(self, N.front, ref S[898]))) && J.T(J.Get(s_124, N.v, ref S[899])))) { _ = J.Set(s_124, N.v, ref S[900], 0d);
_ = J.Set(J.Get(s_124, N.m, ref S[902]), N.visible, ref S[903], true);
_ = J.Set(J.Get(J.Get(s_124, N.m, ref S[907]), N.position, ref S[908]), N.y, ref S[909], J.Y(s_124, ref S[906]));
_ = J.Set(J.Get(J.Get(s_124, N.m, ref S[912]), N.rotation, ref S[913]), N.z, ref S[914], 0d);
}
} } }
_ = J.Set(self, N.last, ref S[916], Lib.Min(J.N(J.Get(self, N.last, ref S[915])), J.N(from_122)));
return default(Val);
}
public static Val Street_24_again(Val self) { _ = J.M(self, N.rise, ref S[917], 0d);
_ = J.Set(self, N.last, ref S[918], 0d);
_ = J.Set(self, N.run, ref S[919], 0d);
_ = J.Set(self, N.wait, ref S[920], 1d);
_ = J.Set(self, N.front, ref S[921], 1000000000d);
_ = J.Set(self, N.y, ref S[922], (-3d));
{ Arr t87 = J.It(J.Get(self, N.side, ref S[923])); for (int it87 = 0; it87 < t87.n; it87++) { Val s_125 = t87.a[it87];
{ _ = J.Set(s_125, N.v, ref S[924], 0d);
_ = J.Set(J.Get(s_125, N.m, ref S[926]), N.visible, ref S[927], true);
_ = J.Set(J.Get(J.Get(s_125, N.m, ref S[931]), N.position, ref S[932]), N.y, ref S[933], J.Y(s_125, ref S[930]));
_ = J.Set(J.Get(J.Get(s_125, N.m, ref S[936]), N.rotation, ref S[937]), N.z, ref S[938], 0d);
} } }
return default(Val);
}
public static Val Street_24_across(Val self) { Val G_126 = J.Get(self, N.G, ref S[939]);
_ = J.Set(J.Get(self, N.S, ref S[941]), N.done, ref S[942], 1d);
_ = J.Set(self, N.run, ref S[943], 0d);
_ = J.M(self, N.clear, ref S[944]);
_ = J.M(J.Get(G_126, N.voyage, ref S[945]), N.moorAt, ref S[946], "cinder");
_ = J.Set(J.Get(G_126, N.state, ref S[948]), N.checkpoint, ref S[949], "cinder");
_ = M_audio.sfx_20((Val)("thud"), default(Val));
_ = J.M(G_126, N.shake, ref S[950], 0.4d);
_ = J.M(J.Get(G_126, N.ui, ref S[951]), N.banner, ref S[952], "Cinderglass", "The town that couldn't stop", "");
_ = J.M(J.Get(G_126, N.ui, ref S[953]), N.objective, ref S[954], "Talk to the old woman on the step", 10d);
_ = J.M(G_126, N.save, ref S[955]);
return default(Val);
}
}
}
