// Written by unity/tools/translate from src/fleet.js. Do not edit: change the browser game and run the tool again.
#pragma warning disable
using System;
using Unity.IL2CPP.CompilerServices;

namespace Wisp.Js {
[Il2CppSetOption(Option.NullChecks, false), Il2CppSetOption(Option.ArrayBoundsChecks, false)]
public static class M_fleet {
static readonly Site[] S = new Site[260];
static readonly Lit L0 = new Lit(N.vertexColors, N.emissive);
static readonly Lit L1 = new Lit(N.x, N.z, N.y, N.yaw, N.s, N.d);
static readonly Lit L2 = new Lit(N.color, N.fog);
static readonly Lit L3 = new Lit(N.hull, N.trim);
static readonly Lit L4 = new Lit(N.vertexColors);
static readonly Lit L5 = new Lit(N.x, N.z, N.r, N.top, N.bottom, N.solid, N.vx, N.vy, N.vz);
static readonly Lit L6 = new Lit(N.x, N.y, N.z);
static readonly Lit L7 = new Lit(N.color, N.life, N.size);
public static Val v_13;
public static double N_14;
public static double LIGHTS_15;
public static Val COLS_18;
public static readonly Cls Fleet_19 = new Cls("Fleet");
static Arr kept110;
static Arr kept111;
static Arr kept112;
internal static bool begun;
// As before the first start: nothing of the last one is held on to.
public static void Again() { begun = false; v_13 = default(Val); N_14 = default(double); LIGHTS_15 = default(double); COLS_18 = default(Val); }
public static void Init() { if (begun) return; begun = true;
M_world.Init();
M_fx.Init();
M_beasts.Init();
M_shaders.Init();
M_balloon.Init();
M_boat.Init();
M_levels.Init();
Main();
}
static Val Main() { Val self = default(Val);
v_13 = (Val)new Three.Vector3();
N_14 = 44d;
LIGHTS_15 = 210d;
COLS_18 = J.A(15228986d, 15777856d, 5939400d, 15243952d, 8042608d, 13142736d, 15917756d);
Fleet_19.Setup(default(Val));
Fleet_19.ctor = (Fn)J.F1(Fleet_19_ctor).o;
Fleet_19.Method(N.build, J.F0(Fleet_19_build));
Fleet_19.Method(N.show, J.F2(Fleet_19_show));
Fleet_19.Method(N.hide, J.F0(Fleet_19_hide));
Fleet_19.Getter(N.on, J.F0(Fleet_19_get_on));
Fleet_19.Method(N.pose, J.F1(Fleet_19_pose));
Fleet_19.Method(N.update, J.F1(Fleet_19_update));
return default(Val);
}
public static Val Fleet_19_ctor(Val self, Val G_22) { _ = J.Set(self, N.G, ref S[0], G_22);
_ = J.Set(self, N.k, ref S[1], 0d);
_ = J.Set(self, N.to, ref S[2], 0d);
_ = J.Set(self, N.t, ref S[3], 0d);
_ = J.Set(self, N.c, ref S[7], (Val)new Three.Vector3(J.X(M_world.SHELL_65, ref S[4]), J.Y(M_world.SHELL_65, ref S[5]), J.Z(M_world.SHELL_65, ref S[6])));
_ = J.Set(self, N.took, ref S[8], 0d);
return default(Val);
}
public static Val Fleet_19_build(Val self) { Val o_26 = default(Val);
double n_27 = default(double);
Val G_23 = J.Get(self, N.G, ref S[9]);
Val g_24 = J.Set(self, N.g, ref S[10], (Val)new Three.Group());
_ = J.Set(J.Get(g_24, N.userData, ref S[12]), N.level, ref S[13], "shell");
Val s_25 = J.New((Val)M_beasts.Sculpt_13);
o_26 = (Val)new Three.Color();
n_27 = 12d;
_ = J.M(s_25, N.add, ref S[14], M_beasts.lathe_11(J.A(J.A(0.7d, 0d), J.A(1.1d, 0.5d), J.A(2.4d, 2.1d), J.A(3.8d, 4.3d), J.A(4.4d, 6.4d), J.A(4.2d, 8.2d), J.A(3d, 10.2d), J.A(1.2d, 11.3d), J.A(0.04d, 11.5d)), J.F2((_3, q_34, a_35) => { double k_36 = (1d + (0.04d * Math.Abs(Lib.Sin(((J.N(a_35) * n_27) / 2d)))));
_ = J.Set(q_34, N.x, ref S[16], (J.Xn(q_34, ref S[15]) * k_36));
_ = J.Set(q_34, N.z, ref S[18], (J.Zn(q_34, ref S[17]) * k_36));
return default(Val);
}), 36d), J.F1((_4, q_37) => { double i_38 = (Math.Floor(((((Lib.Atan2(J.Xn(q_37, ref S[19]), J.Zn(q_37, ref S[20])) / Math.PI) / 2d) + 1d) * n_27)) % n_27);
return J.M(J.M(o_26, N.setScalar, ref S[21], (J.T((i_38 % 2d)) ? 1d : 0.72d)), N.multiplyScalar, ref S[22], (0.62d + (0.38d * Lib.Max(0d, (1d - (J.Yn(q_37, ref S[23]) / 9d))))));
}), J.A(0d, 3.4d, 0d));
_ = J.M(s_25, N.add, ref S[24], M_beasts.egg_8(1.25d, 0.95d, 3d, J.F1((_5, q_39) => { if ((J.Yn(q_39, ref S[26]) > 0.1d)) { _ = J.Set(q_39, N.y, ref S[27], 0.1d);
}
return default(Val);
}), 18d, default(Val)), 9067064d, J.A(0d, 0.2d, 0d));
{ Arr t2 = (kept110 ??= J.It(J.A(J.A((-0.8d), (-1d)), J.A(0.8d, (-1d)), J.A((-0.8d), 1d), J.A(0.8d, 1d)))); for (int it2 = 0; it2 < t2.n; it2++) { Val x_40 = J.At(t2.a[it2], 0d);
Val z_41 = J.At(t2.a[it2], 1d);
{ _ = J.M(s_25, N.add, ref S[28], M_beasts.tube_10(J.A(J.A(x_40, 0.2d, (J.N(z_41) * 1.4d)), J.A((J.N(x_40) * 0.9d), 1.9d, (J.N(z_41) * 0.9d)), J.A((J.N(x_40) * 0.8d), 3.6d, (J.N(z_41) * 0.5d))), J.A(0.05d, 0.04d, 0.04d), 5d, 0d, default(Val)), 12099696d);
} } }
{ Arr t3 = (kept111 ??= J.It(J.A((-1.2d), 0d, 1.2d))); for (int it3 = 0; it3 < t3.n; it3++) { Val z_42 = t3.a[it3];
{ _ = J.M(s_25, N.add, ref S[29], M_beasts.egg_8(0.32d, 0.5d, 0.3d, Val.Null, 8d, default(Val)), 4864576d, J.A((J.N(z_42) * 0.2d), 0.65d, z_42));
} } }
Val geo_28 = J.Get(J.M(s_25, N.mesh, ref S[30], (Val)new Three.MeshBasicMaterial(), (Val)new Three.Group()), N.geometry, ref S[31]);
_ = J.Set(self, N.im, ref S[32], (Val)new Three.InstancedMesh(geo_28, (Val)new Three.MeshLambertMaterial(J.O(L0, true, 4860948d)), N_14));
_ = J.Set(J.Get(self, N.im, ref S[34]), N.frustumCulled, ref S[35], false);
_ = J.Set(J.Get(J.Get(self, N.im, ref S[38]), N.userData, ref S[39]), N.crisp, ref S[40], true);
_ = J.M(g_24, N.add, ref S[41], J.Get(self, N.im, ref S[42]));
_ = J.Set(self, N.slots, ref S[43], J.A());
_ = J.Set(self, N.glows, ref S[44], J.A());
{ double i_43 = 0d;
for (; (i_43 < N_14); i_43++) { { double a_44 = ((-2.35d) + (((i_43 * 0.61803d) % 1d) * 4.7d));
double r_45 = (62d + (((i_43 * 0.377d) % 1d) * 80d));
double y_46 = ((-4d) + (((i_43 * 0.7549d) % 1d) * 44d));
_ = J.M(J.Get(self, N.slots, ref S[45]), N.push, ref S[46], J.O(L1, (Lib.Sin(a_44) * r_45), (Lib.Cos(a_44) * r_45), y_46, ((a_44 + Math.PI) + (((i_43 % 5d) - 2d) * 0.2d)), (1.05d + ((i_43 % 4d) * 0.17d)), ((i_43 % 11d) * 0.05d)));
_ = J.M(J.Get(self, N.im, ref S[47]), N.setColorAt, ref S[48], i_43, J.M(o_26, N.setHex, ref S[49], J.At(COLS_18, (i_43 % J.Len(COLS_18)))));
if (((i_43 % 2d) == 0d)) { Val l_47 = M_fx.glowSprite_24((Val)(16757840d), 9d, 0.75d);
_ = J.M(g_24, N.add, ref S[50], l_47);
_ = J.M(J.Get(self, N.glows, ref S[51]), N.push, ref S[52], l_47);
} else { _ = J.M(J.Get(self, N.glows, ref S[53]), N.push, ref S[54], Val.Null);
}
} } }
_ = J.Set(self, N.dots, ref S[55], (Val)new Three.InstancedMesh((Val)new Three.OctahedronGeometry(0.5d, 1d), (Val)new Three.MeshBasicMaterial(J.O(L2, 16765048d, false)), LIGHTS_15));
_ = J.Set(J.Get(self, N.dots, ref S[57]), N.frustumCulled, ref S[58], false);
_ = J.Set(J.Get(J.Get(self, N.dots, ref S[61]), N.userData, ref S[62]), N.crisp, ref S[63], true);
_ = J.M(g_24, N.add, ref S[64], J.Get(self, N.dots, ref S[65]));
_ = J.Set(self, N.m, ref S[66], (Val)new Three.Matrix4());
_ = J.Set(self, N.q, ref S[67], (Val)new Three.Quaternion());
_ = J.Set(self, N.e, ref S[68], (Val)new Three.Euler());
_ = J.Set(self, N.sc, ref S[69], (Val)new Three.Vector3());
Val L_29 = J.Set(self, N.lead, ref S[70], (Val)new Three.Group());
Val b_30 = M_boat.boatShape_22(J.O(L3, 14186554d, 16179888d));
Val e_31 = M_balloon.balloonShape_24(J.A(15769648d, 16773328d, 14178362d));
_ = J.Set(J.Get(b_30, N.sail, ref S[72]), N.visible, ref S[73], false);
_ = J.M(J.Get(J.Get(b_30, N.g, ref S[74]), N.scale, ref S[75]), N.setScalar, ref S[76], 1.9d);
_ = J.M(L_29, N.add, ref S[77], J.Get(b_30, N.g, ref S[78]));
_ = J.Set(J.At(J.Get(J.Get(e_31, N.g, ref S[81]), N.children, ref S[82]), 1d), N.visible, ref S[83], false);
_ = J.M(J.Get(J.Get(e_31, N.g, ref S[84]), N.scale, ref S[85]), N.setScalar, ref S[86], 1.5d);
_ = J.Set(J.Get(J.Get(e_31, N.g, ref S[89]), N.position, ref S[90]), N.y, ref S[91], 3d);
_ = J.M(L_29, N.add, ref S[92], J.Get(e_31, N.g, ref S[93]));
Val ro_32 = J.New((Val)M_beasts.Sculpt_13);
{ Arr t11 = (kept112 ??= J.It(J.A(J.A((-1.9d), 3d), J.A(1.9d, 3d), J.A((-1.9d), (-3d)), J.A(1.9d, (-3d))))); for (int it11 = 0; it11 < t11.n; it11++) { Val x_48 = J.At(t11.a[it11], 0d);
Val z_49 = J.At(t11.a[it11], 1d);
{ _ = J.M(ro_32, N.add, ref S[94], M_beasts.tube_10(J.A(J.A(x_48, 0.8d, z_49), J.A((J.N(x_48) * 0.8d), 5d, (J.N(z_49) * 0.6d)), J.A((J.N(x_48) * 0.68d), 9.2d, (J.N(z_49) * 0.4d))), J.A(0.07d, 0.06d, 0.06d), 6d, 0d, default(Val)), 14205072d);
} } }
_ = J.M(ro_32, N.mesh, ref S[95], M_shaders.patchLit_16((Val)new Three.MeshLambertMaterial(J.O(L4, true))), L_29);
Val l_33 = J.Set(self, N.lamp, ref S[96], M_fx.glowSprite_24((Val)(16760928d), 7d, 0.9d));
_ = J.M(J.Get(l_33, N.position, ref S[97]), N.set, ref S[98], 0d, 2.4d, 3.6d);
_ = J.M(L_29, N.add, ref S[99], l_33);
_ = J.M(g_24, N.add, ref S[100], L_29);
_ = J.M(L_29, N.traverse, ref S[101], J.F1((_6, q_50) => { _ = J.Set(J.Get(q_50, N.userData, ref S[103]), N.crisp, ref S[104], true);
_ = J.Set(q_50, N.frustumCulled, ref S[105], false);
return default(Val);
}));
_ = J.Set(self, N.pf, ref S[106], J.O(L5, 0d, 0d, 2d, (-10000d), (-10000d), true, 0d, 0d, 0d));
_ = J.M(J.Get(G_23, N.platforms, ref S[107]), N.push, ref S[108], J.Get(self, N.pf, ref S[109]));
_ = J.M(J.Get(G_23, N.scene, ref S[110]), N.add, ref S[111], g_24);
_ = M_levels.placeNew_13(g_24);
_ = J.Set(self, N.at, ref S[112], (Val)new Three.Vector3());
_ = J.M(self, N.pose, ref S[113], 0d);
return default(Val);
}
public static Val Fleet_19_show(Val self, Val p7_0, Val now_52) { Val k_51 = J.Def(p7_0) ? p7_0 : (Val)(1d);
if (!J.T(J.Get(self, N.g, ref S[114]))) { _ = J.M(self, N.build, ref S[115]);
}
_ = J.Set(J.Get(self, N.g, ref S[117]), N.visible, ref S[118], true);
_ = J.Set(self, N.to, ref S[119], k_51);
if (J.T(now_52)) { _ = J.Set(self, N.k, ref S[120], k_51);
}
return default(Val);
}
public static Val Fleet_19_hide(Val self) { if (J.T(J.Get(self, N.g, ref S[121]))) { _ = J.Set(J.Get(self, N.g, ref S[123]), N.visible, ref S[124], false);
}
_ = J.Set(self, N.k, ref S[126], J.Set(self, N.to, ref S[125], 0d));
_ = J.Set(self, N.took, ref S[127], 0d);
if (J.T(J.Get(self, N.pf, ref S[128]))) { _ = J.Set(J.Get(self, N.pf, ref S[133]), N.top, ref S[134], J.Set(J.Get(self, N.pf, ref S[131]), N.bottom, ref S[132], (-10000d)));
}
return default(Val);
}
public static Val Fleet_19_get_on(Val self) { return (J.T(out Val t17, (Val)(!!J.T(J.Get(self, N.g, ref S[135])))) ? J.Get(J.Get(self, N.g, ref S[136]), N.visible, ref S[137]) : t17);
}
public static Val Fleet_19_pose(Val self, Val dt_53) { Val c_54 = default(Val);
Val t_55 = default(Val);
Val m_56 = default(Val);
c_54 = J.Get(self, N.c, ref S[138]);
t_55 = J.Get(self, N.t, ref S[139]);
m_56 = J.Get(self, N.m, ref S[140]);
_ = J.M(J.Get(self, N.slots, ref S[141]), N.forEach, ref S[142], J.F2((_11, q_59, i_60) => { double k_61 = ease_16((Val)(clamp_17(((J.N(J.Get(self, N.k, ref S[143])) * 1.6d) - J.N(J.Get(q_59, N.d, ref S[144]))))));
Val taken_62 = (((J.N(i_60) % 3d) == 0d) ? J.Get(self, N.took, ref S[145]) : (Val)(0d));
double x_63 = (J.Xn(c_54, ref S[146]) + J.Xn(q_59, ref S[147]));
double y_64 = (((J.Yn(c_54, ref S[148]) + J.Yn(q_59, ref S[149])) - ((1d - k_61) * 190d)) + (Lib.Sin(((J.N(t_55) * 0.7d) + (J.N(i_60) * 1.7d))) * 1.4d));
double z_65 = (J.Zn(c_54, ref S[150]) + J.Zn(q_59, ref S[151]));
_ = J.M(v_13, N.set, ref S[152], x_63, y_64, z_65);
if (((J.N(taken_62) > 0d) && J.T(J.Get(self, N.hand, ref S[153])))) { _ = J.M(v_13, N.lerp, ref S[154], J.Get(self, N.hand, ref S[155]), ease_16(taken_62));
}
double s_66 = (J.N(J.Get(q_59, N.s, ref S[156])) * (1d - (J.N(taken_62) * 0.92d)));
_ = J.M(J.Get(self, N.im, ref S[157]), N.setMatrixAt, ref S[158], i_60, J.M(m_56, N.compose, ref S[159], v_13, J.M(J.Get(self, N.q, ref S[160]), N.setFromEuler, ref S[161], J.M(J.Get(self, N.e, ref S[162]), N.set, ref S[163], (Lib.Sin(J.N(J.Add((Val)((J.N(t_55) * 0.8d)), i_60))) * 0.05d), J.Get(q_59, N.yaw, ref S[164]), (Lib.Cos(((J.N(t_55) * 0.6d) + (J.N(i_60) * 2d))) * 0.05d))), J.M(J.Get(self, N.sc, ref S[165]), N.set, ref S[166], s_66, s_66, s_66)));
Val l_67 = J.GetK(J.Get(self, N.glows, ref S[167]), i_60);
if (J.T(l_67)) { _ = J.Set(J.Tmp(out Val t18, J.M(J.Get(l_67, N.position, ref S[168]), N.copy, ref S[169], v_13)), N.y, ref S[171], (J.Yn(t18, ref S[170]) + (3.4d * s_66)));
_ = J.M(J.Get(l_67, N.scale, ref S[172]), N.setScalar, ref S[173], ((((9d * s_66) * (0.9d + (0.1d * Lib.Sin(((J.N(t_55) * 9d) + (J.N(i_60) * 3d)))))) * k_61) + 0.01d));
}
return default(Val);
}));
_ = J.Set(J.Get(J.Get(self, N.im, ref S[176]), N.instanceMatrix, ref S[177]), N.needsUpdate, ref S[178], true);
{ double i_68 = 0d;
for (; (i_68 < LIGHTS_15); i_68++) { { double a_69 = ((-2.7d) + (((i_68 * 0.61803d) % 1d) * 5.4d));
double r_70 = (150d + (((i_68 * 0.7549d) % 1d) * 190d));
double k_71 = ease_16((Val)(clamp_17(((J.N(J.Get(self, N.k, ref S[179])) * 1.8d) - ((i_68 % 17d) * 0.05d)))));
_ = J.M(v_13, N.set, ref S[180], (J.Xn(c_54, ref S[181]) + (Lib.Sin(a_69) * r_70)), ((((J.Yn(c_54, ref S[182]) - 40d) + (((i_68 * 0.569d) % 1d) * 120d)) - ((1d - k_71) * 220d)) + (Lib.Sin(((J.N(t_55) * 0.6d) + i_68)) * 2d)), (J.Zn(c_54, ref S[183]) + (Lib.Cos(a_69) * r_70)));
double s_72 = (((1.1d + (Lib.Sin(((J.N(t_55) * 3d) + (i_68 * 2.3d))) * 0.3d)) * k_71) + 0.001d);
_ = J.M(J.Get(self, N.dots, ref S[184]), N.setMatrixAt, ref S[185], i_68, J.M(m_56, N.compose, ref S[186], v_13, J.M(J.Get(self, N.q, ref S[187]), N.identity, ref S[188]), J.M(J.Get(self, N.sc, ref S[189]), N.set, ref S[190], s_72, s_72, s_72)));
} } }
_ = J.Set(J.Get(J.Get(self, N.dots, ref S[193]), N.instanceMatrix, ref S[194]), N.needsUpdate, ref S[195], true);
double k_57 = ease_16((Val)(clamp_17((J.N(J.Get(self, N.k, ref S[196])) * 1.5d))));
_ = J.M(J.Get(self, N.at, ref S[197]), N.set, ref S[198], (J.Xn(c_54, ref S[199]) + 9d), (((J.Yn(c_54, ref S[200]) + 9d) - ((1d - k_57) * 120d)) + (Lib.Sin((J.N(t_55) * 0.9d)) * 0.4d)), (J.Zn(c_54, ref S[201]) + 54d));
if (J.T(J.Get(self, N.perch, ref S[202]))) { _ = J.M(J.Get(self, N.at, ref S[203]), N.copy, ref S[204], J.Get(self, N.perch, ref S[205]));
}
_ = J.M(J.Get(J.Get(self, N.lead, ref S[206]), N.position, ref S[207]), N.copy, ref S[208], J.Get(self, N.at, ref S[209]));
_ = J.M(J.Get(J.Get(self, N.lead, ref S[210]), N.rotation, ref S[211]), N.set, ref S[212], (Lib.Sin((J.N(t_55) * 0.8d)) * 0.03d), (Math.PI + 0.3d), (Lib.Sin((J.N(t_55) * 0.7d)) * 0.04d));
double y_58 = (J.Yn(J.Get(self, N.at, ref S[213]), ref S[214]) + 0.75d);
_ = J.Set(J.Get(self, N.pf, ref S[216]), N.vy, ref S[217], 0d);
_ = J.Set(J.Get(self, N.pf, ref S[221]), N.x, ref S[222], J.X(J.Get(self, N.at, ref S[219]), ref S[220]));
_ = J.Set(J.Get(self, N.pf, ref S[226]), N.z, ref S[227], J.Z(J.Get(self, N.at, ref S[224]), ref S[225]));
_ = J.Set(J.Get(self, N.pf, ref S[229]), N.top, ref S[230], y_58);
_ = J.Set(J.Get(self, N.pf, ref S[232]), N.bottom, ref S[233], (y_58 - 0.6d));
_ = J.Set(J.Get(J.Get(self, N.lamp, ref S[236]), N.material, ref S[237]), N.opacity, ref S[238], (0.8d + (Lib.Sin((J.N(t_55) * 11d)) * 0.1d)));
return default(Val);
}
public static Val Fleet_19_update(Val self, Val dt_73) { if (!J.T(J.Get(self, N.on, ref S[239]))) { return default(Val);
}
_ = J.Set(self, N.t, ref S[241], J.Add(J.Get(self, N.t, ref S[240]), dt_73));
_ = J.Set(self, N.k, ref S[247], J.Add(J.Get(self, N.k, ref S[242]), (Val)((Lib.Sign((J.N(J.Get(self, N.to, ref S[243])) - J.N(J.Get(self, N.k, ref S[244])))) * Lib.Min(Math.Abs((J.N(J.Get(self, N.to, ref S[245])) - J.N(J.Get(self, N.k, ref S[246])))), (J.N(dt_73) * 0.24d))))));
_ = J.M(self, N.pose, ref S[248], dt_73);
if ((Lib.Random() < (J.N(dt_73) * 8d))) { Val q_74 = J.At(J.Get(self, N.slots, ref S[249]), Math.Floor((Lib.Random() * N_14)));
_ = M_fx.spawn_19(J.M(v_13, N.set, ref S[250], (J.Xn(J.Get(self, N.c, ref S[251]), ref S[252]) + J.Xn(q_74, ref S[253])), ((J.Yn(J.Get(self, N.c, ref S[254]), ref S[255]) + J.Yn(q_74, ref S[256])) + 3d), (J.Zn(J.Get(self, N.c, ref S[257]), ref S[258]) + J.Zn(q_74, ref S[259]))), J.O(L6, 0d, 2d, 0d), J.O(L7, 16760928d, 1.4d, 0.8d));
}
return default(Val);
}
public static double ease_16(Val k_20) => (1d - Math.Pow((1d - J.N(k_20)), 3d));
public static double clamp_17(double x_21) => Lib.Max(0d, Lib.Min(1d, x_21));
}
}
