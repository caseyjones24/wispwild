// Written by unity/tools/translate from src/dive.js. Do not edit: change the browser game and run the tool again.
#pragma warning disable
using System;
using Unity.IL2CPP.CompilerServices;

namespace Wisp.Js {
[Il2CppSetOption(Option.NullChecks, false), Il2CppSetOption(Option.ArrayBoundsChecks, false)]
public static class M_dive {
static readonly Site[] S = new Site[745];
static readonly Lit L0 = new Lit(N.color, N.emissive);
static readonly Lit L1 = new Lit(N.color);
static readonly Lit L2 = new Lit(N.vertexColors, N.side);
static readonly Lit L3 = new Lit(N.bells, N.great, N.hit);
static readonly Lit L4 = new Lit(N.great, N.pos, N.ring);
static readonly Lit L5 = new Lit(N.vertexColors, N.emissive);
static readonly Lit L6 = new Lit(N.pos, N.at, N.fov);
static readonly Lit L7 = new Lit(N.t, N.at, N.lv);
static readonly Lit L8 = new Lit(N.n, N.color, N.speed, N.life, N.size, N.up);
static readonly Lit L9 = new Lit(N.x, N.z, N.h, N.k, N.got);
static readonly Lit L10 = new Lit(N.x, N.y, N.z);
static readonly Lit L11 = new Lit(N.color, N.life, N.size);
static readonly Lit L12 = new Lit(N.n, N.color, N.speed, N.life, N.size);
static readonly Lit L13 = new Lit(N.color, N.life, N.size, N.drag);
public static Val v_17;
public static Val w_18;
public static Val COUNT_21;
public static Val K_22;
public static double TOP_23;
public static double FIST_24;
public static double WIDE_25;
public static readonly Cls Dive_26 = new Cls("Dive");
static Arr kept70;
internal static bool begun;
// As before the first start: nothing of the last one is held on to.
public static void Again() { begun = false; v_17 = default(Val); w_18 = default(Val); COUNT_21 = default(Val); K_22 = default(Val); TOP_23 = default(double); FIST_24 = default(double); WIDE_25 = default(double); }
public static void Init() { if (begun) return; begun = true;
M_fx.Init();
M_audio.Init();
M_input.Init();
M_shaders.Init();
M_beasts.Init();
M_giant.Init();
M_peal.Init();
M_levels.Init();
M_soften.Init();
Main();
}
static Val Main() { Val self = default(Val);
v_17 = (Val)new Three.Vector3();
w_18 = (Val)new Three.Vector3();
COUNT_21 = J.A("ONE!", "TWO!", "THREE!", "FOUR!", "FIVE!", "SIX!", "SEVEN!", "EIGHT!");
K_22 = J.A("ember", "gale", "terra", "tide");
TOP_23 = 330d;
FIST_24 = 47d;
WIDE_25 = 30d;
Dive_26.Setup(default(Val));
Dive_26.ctor = (Fn)J.F2(Dive_26_ctor).o;
Dive_26.Method(N.build, J.F0(Dive_26_build));
Dive_26.Method(N.giant, J.F1(Dive_26_giant));
Dive_26.Method(N.start, J.F0(Dive_26_start));
Dive_26.Method(N.stop, J.F0(Dive_26_stop));
Dive_26.Method(N.again, J.F0(Dive_26_again));
Dive_26.Getter(N.still, J.F0(Dive_26_get_still));
Dive_26.Method(N.next, J.F0(Dive_26_next));
Dive_26.Method(N.once, J.F2(Dive_26_once));
Dive_26.Method(N.targets, J.F2(Dive_26_targets));
Dive_26.Method(N.fireAt, J.F1(Dive_26_fireAt));
Dive_26.Method(N.cast, J.F1(Dive_26_cast));
Dive_26.Method(N.loft, J.F0(Dive_26_loft));
Dive_26.Method(N.drop, J.F0(Dive_26_drop));
Dive_26.Method(N.swing, J.F2(Dive_26_swing));
Dive_26.Method(N.hit, J.F0(Dive_26_hit));
Dive_26.Method(N.update, J.F1(Dive_26_update));
return default(Val);
}
public static Val Dive_26_ctor(Val self, Val G_32, Val D_33) { _ = J.Set(self, N.G, ref S[0], G_32);
_ = J.Set(self, N.D, ref S[1], D_33);
_ = J.Set(self, N.gloom, ref S[2], 0d);
_ = J.Set(self, N.mode, ref S[3], Val.Null);
_ = J.Set(self, N.t, ref S[4], 0d);
return default(Val);
}
public static Val Dive_26_build(Val self) { Val G_34 = default(Val);
Val c_35 = default(Val);
Val mat_39 = default(Val);
Val oc_42 = default(Val);
G_34 = J.Get(self, N.G, ref S[5]);
c_35 = J.Get(J.Get(G_34, N.giant, ref S[6]), N.c, ref S[7]);
Val g_36 = J.Set(self, N.g, ref S[8], (Val)new Three.Group());
_ = J.Set(J.Get(g_36, N.userData, ref S[10]), N.level, ref S[11], "shell");
Val add_37 = J.F3((_3, geo_46, par_47, mat_48) => { Val m_49 = (Val)new Three.Mesh(geo_46, mat_48);
_ = J.Set(J.Get(m_49, N.userData, ref S[13]), N.crisp, ref S[14], true);
_ = J.Set(m_49, N.frustumCulled, ref S[15], false);
_ = J.M(par_47, N.add, ref S[16], m_49);
return m_49;
});
_ = J.Set(self, N.fist, ref S[17], (Val)new Three.Group());
_ = J.M(g_36, N.add, ref S[18], J.Get(self, N.fist, ref S[19]));
_ = J.Set(self, N.H, ref S[23], M_giant.handShape_37(add_37, J.Get(self, N.fist, ref S[20]), J.Get(J.Get(G_34, N.giant, ref S[21]), N.skin, ref S[22]), (Val)(1d)));
_ = J.M(J.Get(J.Get(self, N.fist, ref S[24]), N.scale, ref S[25]), N.setScalar, ref S[26], 4.6d);
_ = J.M(J.Get(J.Get(self, N.fist, ref S[27]), N.position, ref S[28]), N.set, ref S[29], J.X(c_35, ref S[30]), (J.Yn(c_35, ref S[31]) + 15d), (J.Zn(c_35, ref S[32]) - 34d));
_ = J.Set(J.Get(J.Get(self, N.fist, ref S[35]), N.rotation, ref S[36]), N.x, ref S[37], (-1.42d));
_ = M_giant.curlHand_38(J.Get(self, N.H, ref S[38]), 1d, (Val)(0d), Val.Null);
Val col_38 = J.C(add_37, M_beasts.lathe_11(J.A(J.A(30d, (-40d)), J.A(25d, (-12d)), J.A(16d, 4d), J.A(10.5d, 10d), J.A(9d, 14d)), J.F3((_4, q_50, a_51, k_52) => { double n_53 = ((1d + (Lib.Sin(((J.N(a_51) * 9d) + (J.N(k_52) * 5d))) * 0.05d)) + (Lib.Sin((J.N(a_51) * 17d)) * 0.025d));
_ = J.Set(q_50, N.x, ref S[40], (J.Xn(q_50, ref S[39]) * n_53));
_ = J.Set(q_50, N.z, ref S[42], (J.Zn(q_50, ref S[41]) * n_53));
return default(Val);
}), 60d), g_36, J.Get(J.Get(G_34, N.giant, ref S[43]), N.coat, ref S[44]));
_ = J.M(J.Get(col_38, N.position, ref S[45]), N.set, ref S[46], J.X(c_35, ref S[47]), (J.Yn(c_35, ref S[48]) - 9d), (J.Zn(c_35, ref S[49]) - 35d));
_ = J.Set(self, N.core, ref S[50], J.A(M_fx.glowSprite_24((Val)(16760928d), 46d, 0.5d), M_fx.glowSprite_24((Val)(16773312d), 22d, 0.6d)));
{ Arr t4 = J.It(J.Get(self, N.core, ref S[51])); for (int it4 = 0; it4 < t4.n; it4++) { Val s_54 = t4.a[it4];
{ _ = J.M(J.Get(s_54, N.position, ref S[52]), N.set, ref S[53], J.X(c_35, ref S[54]), (J.Yn(c_35, ref S[55]) + 30d), (J.Zn(c_35, ref S[56]) - 24d));
_ = J.M(g_36, N.add, ref S[57], s_54);
} } }
_ = J.Set(self, N.stack, ref S[58], (Val)new Three.Group());
{ Val m_55 = M_shaders.patchLit_16((Val)new Three.MeshLambertMaterial(J.O(L0, 14198844d, 2759686d)));
Val b_56 = (Val)new Three.Mesh((Val)new Three.CylinderGeometry(4d, 4.6d, 3.6d, 18d), m_55);
Val h_57 = (Val)new Three.Mesh((Val)new Three.ConeGeometry(4.5d, 2.8d, 18d), m_55);
_ = J.Set(J.Get(b_56, N.position, ref S[60]), N.y, ref S[61], 1.8d);
_ = J.Set(J.Get(h_57, N.position, ref S[63]), N.y, ref S[64], 5d);
{ Arr t7 = J.It(J.A(b_56, h_57)); for (int it7 = 0; it7 < t7.n; it7++) { Val q_58 = t7.a[it7];
{ _ = J.Set(J.Get(q_58, N.userData, ref S[66]), N.look, ref S[67], "straw");
_ = J.M(J.Get(self, N.stack, ref S[68]), N.add, ref S[69], q_58);
} } }
{ Arr t9 = (kept70 ??= J.It(J.A(J.A(1.3d, 4.52d), J.A(2.7d, 4.28d)))); for (int it9 = 0; it9 < t9.n; it9++) { Val y_59 = J.At(t9.a[it9], 0d);
Val r_60 = J.At(t9.a[it9], 1d);
{ Val t_61 = (Val)new Three.Mesh((Val)new Three.TorusGeometry(r_60, 0.1d, 6d, 26d), (Val)new Three.MeshLambertMaterial(J.O(L1, 6964256d)));
_ = J.Set(J.Get(t_61, N.rotation, ref S[71]), N.x, ref S[72], (Math.PI / 2d));
_ = J.Set(J.Get(t_61, N.position, ref S[74]), N.y, ref S[75], y_59);
_ = J.M(J.Get(self, N.stack, ref S[76]), N.add, ref S[77], t_61);
} } }
_ = M_soften.soften_27(J.A(J.Get(self, N.stack, ref S[78])), (J.NN(out Val t12, J.Get(G_34, N.quality, ref S[79])) ? J.N(t12) : 1d), default(Val));
}
_ = J.M(g_36, N.add, ref S[80], J.Get(self, N.stack, ref S[81]));
_ = J.Set(self, N.sp, ref S[88], (Val)new Three.Vector3(J.X(c_35, ref S[82]), J.M(J.Get(G_34, N.giant, ref S[83]), N.floor, ref S[84], J.X(c_35, ref S[85]), (J.Zn(c_35, ref S[86]) + 14d)), (J.Zn(c_35, ref S[87]) + 14d)));
_ = J.M(J.Get(J.Get(self, N.stack, ref S[89]), N.position, ref S[90]), N.copy, ref S[91], J.Get(self, N.sp, ref S[92]));
_ = J.Set(self, N.fl, ref S[93], M_fx.glowSprite_24((Val)(16751162d), 0.01d, 1d));
_ = J.Set(J.Tmp(out Val t13, J.M(J.Get(J.Get(self, N.fl, ref S[94]), N.position, ref S[95]), N.copy, ref S[96], J.Get(self, N.sp, ref S[97]))), N.y, ref S[99], (J.Yn(t13, ref S[98]) + 4d));
_ = J.M(g_36, N.add, ref S[100], J.Get(self, N.fl, ref S[101]));
mat_39 = M_shaders.patchLit_16((Val)new Three.MeshLambertMaterial(J.O(L2, true, Three.DoubleSide)));
_ = J.Set(self, N.bells, ref S[116], J.M(J.A(0d, 1d, 2d, 3d, 4d, 5d, 6d, 7d), N.map, ref S[102], J.F1((_5, i_62) => { double a_63 = (0.4d + (J.N(i_62) * 0.95d));
double r_64 = (13d - (J.N(i_62) * 0.5d));
Val b_65 = M_peal.makeBell_24(J.Get(G_34, N.scene, ref S[103]), mat_39, (Val)new Three.Vector3((J.Xn(c_35, ref S[104]) + (Lib.Sin(a_63) * r_64)), ((J.Yn(c_35, ref S[105]) + 31d) + (J.N(i_62) * 13d)), ((J.Zn(c_35, ref S[106]) + 10d) + ((Lib.Cos(a_63) * r_64) * 0.8d))), i_62, (Val)("k"), (Val)(0d));
_ = J.Set(J.Get(J.Get(b_65, N.obj, ref S[109]), N.userData, ref S[110]), N.level, ref S[111], "shell");
_ = J.Set(J.Get(b_65, N.obj, ref S[113]), N.visible, ref S[114], false);
_ = M_levels.placeNew_13(J.Get(b_65, N.obj, ref S[115]));
return b_65;
})));
_ = J.Set(self, N.belfry, ref S[118], J.O(L3, J.Get(self, N.bells, ref S[117]), J.O(L4, true, (Val)new Three.Vector3(0d, (-9999d), 0d), 0d), J.F0((_6) => { return default(Val);
})));
Val isl_40 = J.New((Val)M_beasts.Sculpt_13);
double jag_41(Val a_66) => (((1d + (Lib.Sin(((J.N(a_66) * 3d) + 1d)) * 0.1d)) + (Lib.Sin((J.N(a_66) * 5d)) * 0.07d)) + (Lib.Sin((J.N(a_66) * 11d)) * 0.03d));
oc_42 = (Val)new Three.Color();
_ = J.M(isl_40, N.add, ref S[119], M_beasts.lathe_11(J.A(J.A(1d, 0d), J.A(0.96d, 0.05d), J.A(0.7d, 0.08d), J.A(0.45d, 0.13d), J.A(0.2d, 0.2d), J.A(0.01d, 0.22d)), J.F2((_8, q_67, a_68) => { double n_69 = jag_41(a_68);
_ = J.Set(q_67, N.x, ref S[121], (J.Xn(q_67, ref S[120]) * n_69));
_ = J.Set(q_67, N.z, ref S[123], (J.Zn(q_67, ref S[122]) * n_69));
return default(Val);
}), 40d), J.F1((_9, q_70) => J.M(J.M(oc_42, N.setHex, ref S[124], 6257228d), N.multiplyScalar, ref S[125], ((0.72d + ((0.3d * Lib.Sin(((J.Xn(q_70, ref S[126]) * 9d) + 2d))) * Lib.Sin((J.Zn(q_70, ref S[127]) * 8d)))) + J.Yn(q_70, ref S[128])))));
_ = J.M(isl_40, N.add, ref S[129], M_beasts.lathe_11(J.A(J.A(0.02d, (-1.1d)), J.A(0.22d, (-0.8d)), J.A(0.5d, (-0.4d)), J.A(0.85d, (-0.12d)), J.A(1d, 0d)), J.F2((_10, q_71, a_72) => { double n_73 = (jag_41(a_72) * (1d + (Lib.Sin(((J.N(a_72) * 9d) + (J.Yn(q_71, ref S[130]) * 12d))) * 0.05d)));
_ = J.Set(q_71, N.x, ref S[132], (J.Xn(q_71, ref S[131]) * n_73));
_ = J.Set(q_71, N.z, ref S[134], (J.Zn(q_71, ref S[133]) * n_73));
return default(Val);
}), 40d), 4865096d);
{ double i_74 = 0d;
for (; (i_74 < 26d); i_74++) { { double a_75 = (i_74 * 2.4d);
double r_76 = (0.2d + (((i_74 * 0.618d) % 1d) * 0.62d));
double h_77 = (0.06d + (((i_74 * 0.377d) % 1d) * 0.06d));
if (((i_74 % 6d) == 0d)) { _ = J.M(isl_40, N.add, ref S[135], (Val)new Three.BoxGeometry(0.1d, 0.07d, 0.07d), 14207144d, J.A((Lib.Cos(a_75) * r_76), 0.14d, (Lib.Sin(a_75) * r_76)), J.A(0d, a_75, 0d));
_ = J.M(isl_40, N.add, ref S[136], (Val)new Three.ConeGeometry(0.085d, 0.07d, 4d), 10508858d, J.A((Lib.Cos(a_75) * r_76), 0.21d, (Lib.Sin(a_75) * r_76)), J.A(0d, (a_75 + 0.78d), 0d));
} else { _ = J.M(isl_40, N.add, ref S[137], M_beasts.egg_8(h_77, (h_77 * 1.3d), h_77, Val.Null, 7d, default(Val)), (J.T((i_74 % 3d)) ? 4153148d : 5798466d), J.A((Lib.Cos(a_75) * r_76), (0.1d + h_77), (Lib.Sin(a_75) * r_76)));
}
} } }
Val geo_43 = J.Get(J.M(isl_40, N.mesh, ref S[138], (Val)new Three.MeshBasicMaterial(), (Val)new Three.Group()), N.geometry, ref S[139]);
Val im_44 = (Val)new Three.InstancedMesh(geo_43, (Val)new Three.MeshLambertMaterial(J.O(L5, true, 1578016d)), 12d);
Val m_45 = (Val)new Three.Matrix4();
_ = J.Set(im_44, N.frustumCulled, ref S[140], false);
_ = J.Set(J.Get(im_44, N.userData, ref S[142]), N.crisp, ref S[143], true);
{ double i_78 = 0d;
for (; (i_78 < 12d); i_78++) { { double a_79 = (((i_78 / 12d) * 6.283d) + 0.26d);
double r_80 = (210d + (((i_78 * 0.618d) % 1d) * 170d));
double s_81 = (24d + (((i_78 * 0.377d) % 1d) * 26d));
_ = J.M(im_44, N.setMatrixAt, ref S[144], i_78, J.M(J.M(m_45, N.makeScale, ref S[145], s_81, s_81, s_81), N.setPosition, ref S[146], (J.Xn(c_35, ref S[147]) + (Lib.Sin(a_79) * r_80)), ((J.Yn(c_35, ref S[148]) - 60d) + ((i_78 % 3d) * 14d)), (J.Zn(c_35, ref S[149]) + (Lib.Cos(a_79) * r_80))));
{ double j_82 = 0d;
for (; (j_82 < 4d); j_82++) { { Val l_83 = M_fx.glowSprite_24((Val)(16760928d), 11d, 0.9d);
_ = J.M(J.Get(l_83, N.position, ref S[150]), N.set, ref S[151], ((J.Xn(c_35, ref S[152]) + (Lib.Sin(a_79) * r_80)) + ((Lib.Sin(((j_82 * 2d) + i_78)) * s_81) * 0.55d)), ((J.Yn(c_35, ref S[153]) - 52d) + ((i_78 % 3d) * 14d)), ((J.Zn(c_35, ref S[154]) + (Lib.Cos(a_79) * r_80)) + ((Lib.Cos(((j_82 * 2d) + i_78)) * s_81) * 0.55d)));
_ = J.M(g_36, N.add, ref S[155], l_83);
} } }
} } }
_ = J.Set(self, N.isles, ref S[156], im_44);
_ = J.M(g_36, N.add, ref S[157], im_44);
_ = J.M(J.Get(G_34, N.scene, ref S[158]), N.add, ref S[159], g_36);
_ = M_levels.placeNew_13(g_36);
return default(Val);
}
public static Val Dive_26_giant(Val self, Val on_84) { Val B_85 = J.Get(J.Get(self, N.G, ref S[160]), N.giant, ref S[161]);
_ = J.Set(J.Get(B_85, N.b, ref S[163]), N.visible, ref S[164], on_84);
{ Arr t18 = J.It(J.Get(B_85, N.arms, ref S[165])); for (int it18 = 0; it18 < t18.n; it18++) { Val a_86 = t18.a[it18];
{ _ = J.Set(J.Get(a_86, N.g, ref S[167]), N.visible, ref S[168], on_84);
} } }
return default(Val);
}
public static Val Dive_26_start(Val self) { Val G_87 = J.Get(self, N.G, ref S[169]);
Val D_88 = J.Get(self, N.D, ref S[170]);
Val B_89 = J.Get(G_87, N.giant, ref S[171]);
Val c_90 = J.Get(B_89, N.c, ref S[172]);
Val pl_91 = J.Get(G_87, N.player, ref S[173]);
if (!J.T(J.Get(self, N.g, ref S[174]))) { _ = J.M(self, N.build, ref S[175]);
}
_ = J.Set(J.Get(self, N.g, ref S[177]), N.visible, ref S[178], true);
_ = J.Set(self, N.said, ref S[179], (Val)J.O0());
_ = J.Set(self, N.gloom, ref S[180], 0.1d);
_ = J.Set(self, N.mode, ref S[181], "fold");
_ = J.Set(self, N.t, ref S[182], 0d);
_ = J.Set(self, N.lit, ref S[183], 0d);
{ Arr t21 = J.It(J.Get(self, N.bells, ref S[184])); for (int it21 = 0; it21 < t21.n; it21++) { Val b_92 = t21.a[it21];
{ _ = J.Set(J.Get(b_92, N.obj, ref S[186]), N.visible, ref S[187], false);
_ = J.Set(b_92, N.rung, ref S[188], false);
} } }
_ = J.Set(J.Get(J.Get(G_87, N.peal, ref S[191]), N.chain, ref S[192]), N.length, ref S[193], 0d);
_ = J.Set(self, N.count, ref S[194], 0d);
_ = J.M(J.Get(D_88, N.fleet, ref S[195]), N.show, ref S[196], 1d, (J.N(J.Get(J.Get(D_88, N.fleet, ref S[199]), N.k, ref S[200])) < 0.5d));
_ = J.Set(J.Get(D_88, N.fleet, ref S[202]), N.perch, ref S[203], Val.Null);
_ = J.Set(J.Get(D_88, N.fleet, ref S[205]), N.took, ref S[206], 0d);
{ Arr t26 = J.It(J.Get(B_89, N.arms, ref S[207])); for (int it26 = 0; it26 < t26.n; it26++) { Val a_93 = t26.a[it26];
{ _ = J.M(a_93, N.release, ref S[208], true);
} } }
_ = J.M(self, N.giant, ref S[209], false);
_ = J.M(J.Get(J.Get(self, N.fist, ref S[210]), N.scale, ref S[211]), N.setScalar, ref S[212], 0.6d);
_ = J.Set(G_87, N.hang, ref S[213], Val.Null);
_ = J.Set(pl_91, N.hp, ref S[215], J.Get(pl_91, N.maxHp, ref S[214]));
_ = J.M(pl_91, N.teleport, ref S[216], (Val)new Three.Vector3(J.X(c_90, ref S[217]), J.Add(J.M(B_89, N.floor, ref S[218], J.X(c_90, ref S[219]), (J.Zn(c_90, ref S[220]) + 32d)), (Val)(0.1d)), (J.Zn(c_90, ref S[221]) + 32d)), Math.PI);
_ = J.Set(pl_91, N.frozen, ref S[222], true);
_ = J.M(J.Get(G_87, N.ui, ref S[223]), N.showHud, ref S[224], false);
_ = J.Set(G_87, N.camView, ref S[231], J.O(L6, (Val)new Three.Vector3((J.Xn(c_90, ref S[225]) + 7d), (J.Yn(c_90, ref S[226]) + 5d), (J.Zn(c_90, ref S[227]) + 44d)), (Val)new Three.Vector3(J.X(c_90, ref S[228]), (J.Yn(c_90, ref S[229]) + 18d), (J.Zn(c_90, ref S[230]) - 20d)), 58d));
_ = M_audio.sfx_20((Val)("growl"), default(Val));
_ = M_audio.sfx_20((Val)("thunder"), default(Val));
_ = J.M(D_88, N.person, ref S[232], J.Get(D_88, N.june, ref S[233]), J.Get(J.Get(D_88, N.fleet, ref S[234]), N.at, ref S[235]), c_90, "shell");
return default(Val);
}
public static Val Dive_26_stop(Val self) { Val G_94 = J.Get(self, N.G, ref S[236]);
Val o_95 = J.Get(J.Get(G_94, N.ray, ref S[237]), N.obj, ref S[238]);
if (J.T(J.Get(self, N.g, ref S[239]))) { _ = J.Set(J.Get(self, N.g, ref S[241]), N.visible, ref S[242], false);
}
{ Arr t28 = J.It((J.T(out Val t29, J.Get(self, N.bells, ref S[243])) ? t29 : J.A())); for (int it28 = 0; it28 < t28.n; it28++) { Val b_96 = t28.a[it28];
{ _ = J.Set(J.Get(b_96, N.obj, ref S[245]), N.visible, ref S[246], false);
} } }
if ((J.Eq(J.Get(G_94, N.hang, ref S[247]), self) || J.Eq(J.Get(G_94, N.hang, ref S[248]), J.Get(G_94, N.peal, ref S[249])))) { _ = J.Set(G_94, N.hang, ref S[250], Val.Null);
}
_ = J.Set(G_94, N.camView, ref S[251], Val.Null);
_ = M_audio.setQuiet_28(false);
_ = J.M(self, N.giant, ref S[252], true);
_ = J.Set(J.Get(G_94, N.player, ref S[254]), N.frozen, ref S[255], false);
_ = J.Set(o_95, N.visible, ref S[256], false);
_ = J.Set(J.Get(o_95, N.userData, ref S[258]), N.level, ref S[259], Val.Null);
_ = J.Set(J.Get(o_95, N.userData, ref S[261]), N.global, ref S[262], true);
_ = M_levels.placeNew_13(o_95);
_ = J.M(J.Get(J.Get(self, N.D, ref S[263]), N.fleet, ref S[264]), N.hide, ref S[265]);
return default(Val);
}
public static Val Dive_26_again(Val self) { _ = J.M(self, N.stop, ref S[266]);
_ = J.M(self, N.start, ref S[267]);
return (Val)(true);
}
public static Val Dive_26_get_still(Val self) { return (Val)((J.Eq(J.Get(self, N.mode, ref S[268]), (Val)("fold")) || J.Eq(J.Get(self, N.mode, ref S[269]), (Val)("white"))));
}
public static Val Dive_26_next(Val self) { return J.O(L7, (J.Eq(J.Get(self, N.mode, ref S[270]), (Val)("climb")) ? "Ring all eight bells" : (J.Eq(J.Get(self, N.mode, ref S[271]), (Val)("fall")) ? "Hit it with everything" : "Set the stack on fire")), J.Get(self, N.sp, ref S[272]), "shell");
}
public static Val Dive_26_once(Val self, Val k_97, Val f_98) { if (J.T(J.GetK(J.Get(self, N.said, ref S[273]), k_97))) { return default(Val);
}
_ = J.SetK(J.Get(self, N.said, ref S[275]), k_97, 1d);
_ = J.C(f_98);
return default(Val);
}
public static Val Dive_26_targets(Val self, Val consider_99, Val fire_100) { if (((J.T(fire_100) && J.Eq(J.Get(self, N.mode, ref S[276]), (Val)("stack"))) && !J.T(J.Get(self, N.lit, ref S[277])))) { _ = J.C(consider_99, J.M(J.M(J.M(v_17, N.copy, ref S[278], J.Get(self, N.sp, ref S[279])), N.setY, ref S[280], (J.Yn(J.Get(self, N.sp, ref S[281]), ref S[282]) + 2.5d)), N.clone, ref S[283]), 0.6d);
}
return default(Val);
}
public static Val Dive_26_fireAt(Val self, Val p_101) { if ((((!J.Eq(J.Get(self, N.mode, ref S[284]), (Val)("stack")) && !J.Eq(J.Get(self, N.mode, ref S[285]), (Val)("climb"))) || (Lib.Hypot((J.Xn(p_101, ref S[292]) - J.Xn(J.Get(self, N.sp, ref S[293]), ref S[294])), (J.Zn(p_101, ref S[295]) - J.Zn(J.Get(self, N.sp, ref S[296]), ref S[297]))) > 7d)) || (J.Yn(p_101, ref S[301]) > (J.Yn(J.Get(self, N.sp, ref S[302]), ref S[303]) + 10d)))) { return (Val)(false);
}
if (!J.T(J.Get(self, N.lit, ref S[304]))) { Val G_102 = J.Get(self, N.G, ref S[305]);
_ = J.Set(self, N.lit, ref S[306], 1d);
_ = M_audio.sfx_20((Val)("burn"), default(Val));
_ = M_audio.sfx_20((Val)("fanfare"), default(Val));
_ = J.M(G_102, N.shake, ref S[307], 0.4d);
_ = M_fx.burst_22(J.Get(J.Get(self, N.fl, ref S[308]), N.position, ref S[309]), J.O(L8, 120d, 16752704d, 13d, 1.1d, 0.9d, 6d));
_ = J.M(J.Get(G_102, N.ui, ref S[310]), N.objective, ref S[311], "Up the hot air, and ring all eight bells with gusts", 10d);
_ = J.M(J.Get(G_102, N.ui, ref S[312]), N.call, ref S[313], "Nell", "Eight! It's eight! Count with me!", 3d);
_ = J.Set(self, N.mode, ref S[314], "climb");
_ = J.Set(self, N.t, ref S[315], 0d);
{ Arr t36 = J.It(J.Get(self, N.bells, ref S[316])); for (int it36 = 0; it36 < t36.n; it36++) { Val b_103 = t36.a[it36];
{ _ = J.Set(J.Get(b_103, N.obj, ref S[318]), N.visible, ref S[319], true);
_ = J.Set(b_103, N.rung, ref S[320], false);
} } }
}
return (Val)(true);
}
public static Val Dive_26_cast(Val self, Val kind_104) { return (Val)((J.Eq(J.Get(self, N.mode, ref S[321]), (Val)("loft")) || J.Eq(J.Get(self, N.mode, ref S[322]), (Val)("fall"))));
}
public static Val Dive_26_loft(Val self) { Val G_105 = J.Get(self, N.G, ref S[323]);
Val o_106 = J.Get(J.Get(G_105, N.ray, ref S[324]), N.obj, ref S[325]);
Val pl_107 = J.Get(G_105, N.player, ref S[326]);
_ = J.Set(self, N.mode, ref S[327], "loft");
_ = J.Set(self, N.t, ref S[328], 0d);
_ = J.Set(self, N.a, ref S[331], J.M(J.Get(pl_107, N.pos, ref S[329]), N.clone, ref S[330]));
if (J.Eq(J.Get(G_105, N.hang, ref S[332]), J.Get(G_105, N.peal, ref S[333]))) { if (J.Is1(out Val t39, J.Get(G_105, N.peal, ref S[334])) && J.NN(out Val t40, J.Get(t39, N.drop, ref S[335]))) { _ = J.CS(t40, t39, 0d, 0d); }
}
_ = J.Set(G_105, N.hang, ref S[336], self);
_ = J.Set(o_106, N.visible, ref S[337], true);
_ = J.Set(J.Get(o_106, N.userData, ref S[339]), N.level, ref S[340], "shell");
_ = J.Set(J.Get(o_106, N.userData, ref S[342]), N.global, ref S[343], false);
_ = M_levels.placeNew_13(o_106);
{ Arr t43 = J.It(J.Get(self, N.bells, ref S[344])); for (int it43 = 0; it43 < t43.n; it43++) { Val b_108 = t43.a[it43];
{ _ = J.Set(J.Get(b_108, N.obj, ref S[346]), N.visible, ref S[347], false);
} } }
_ = M_audio.sfx_20((Val)("gust"), default(Val));
_ = J.M(J.Get(G_105, N.ui, ref S[348]), N.objective, ref S[349], "");
_ = J.M(J.Get(G_105, N.ui, ref S[350]), N.call, ref S[351], "Ember", "LOFT!", 2d);
return default(Val);
}
public static Val Dive_26_drop(Val self) { Val G_109 = J.Get(self, N.G, ref S[352]);
_ = J.Set(self, N.mode, ref S[353], "fall");
_ = J.Set(self, N.t, ref S[354], 0d);
_ = J.Set(self, N.x, ref S[355], 0d);
_ = J.Set(self, N.z, ref S[356], 0d);
_ = J.Set(self, N.vx, ref S[358], J.Set(self, N.vz, ref S[357], 0d));
_ = J.Set(self, N.h, ref S[359], TOP_23);
_ = J.Set(self, N.sp0, ref S[360], 6d);
_ = J.Set(self, N.got, ref S[361], 0d);
_ = J.Set(self, N.up, ref S[362], 0d);
_ = J.Set(self, N.spots, ref S[364], J.M(J.A(J.A((-9d), 8d), J.A(11d, 2d), J.A((-6d), (-10d)), J.A(7d, (-7d))), N.map, ref S[363], J.F2((_23, p23_0, i_112) => { Val x_110 = J.At(p23_0, 0d);
Val z_111 = J.At(p23_0, 1d);
return J.O(L9, x_110, z_111, (262d - (J.N(i_112) * 47d)), J.GetK(K_22, i_112), false); })));
_ = J.Set(self, N.o, ref S[374], (Val)new Three.Vector3(J.X(J.Get(J.Get(G_109, N.giant, ref S[365]), N.c, ref S[366]), ref S[367]), J.Y(J.Get(J.Get(G_109, N.giant, ref S[368]), N.c, ref S[369]), ref S[370]), (J.Zn(J.Get(J.Get(G_109, N.giant, ref S[371]), N.c, ref S[372]), ref S[373]) - 30d)));
_ = M_audio.setQuiet_28(true);
_ = J.M(J.Get(G_109, N.ui, ref S[375]), N.endCall, ref S[376]);
_ = J.M(J.Get(G_109, N.ui, ref S[377]), N.showHud, ref S[378], false);
_ = J.M(J.Get(G_109, N.ui, ref S[379]), N.hint, ref S[380], "<span class=\"btn\">LS</span> steer to your wisps", 5d);
return default(Val);
}
public static Val Dive_26_swing(Val self, Val dt_113, Val input_114) { Val G_115 = default(Val);
G_115 = J.Get(self, N.G, ref S[381]);
Val pl_116 = J.Get(G_115, N.player, ref S[382]);
Val o_117 = J.Get(J.Get(G_115, N.ray, ref S[383]), N.obj, ref S[384]);
Val c_118 = J.Get(J.Get(G_115, N.giant, ref S[385]), N.c, ref S[386]);
_ = J.M(J.Get(pl_116, N.vel, ref S[387]), N.set, ref S[388], 0d, 0d, 0d);
_ = J.M(J.Get(pl_116, N.lastSafe, ref S[389]), N.set, ref S[390], J.X(c_118, ref S[391]), (J.Yn(c_118, ref S[392]) + 1d), (J.Zn(c_118, ref S[393]) + 28d));
_ = J.Set(pl_116, N.iframes, ref S[395], Lib.Max(J.Gn(pl_116, N.iframes, ref S[394]), 0.2d));
if (J.Eq(J.Get(self, N.mode, ref S[396]), (Val)("loft"))) { Val t_124 = J.Get(self, N.t, ref S[397]);
double k_125 = sm_20((J.N(t_124) / 9d));
double a_126 = (0.4d + (J.N(t_124) * 0.32d));
double r_127 = (14d + (k_125 * 12d));
_ = J.M(w_18, N.set, ref S[398], (J.Xn(c_118, ref S[399]) + (Lib.Sin(a_126) * r_127)), ((J.Yn(c_118, ref S[400]) + 130d) + (k_125 * (TOP_23 - 130d))), ((J.Zn(c_118, ref S[401]) - (30d * k_125)) + (Lib.Cos(a_126) * r_127)));
if ((J.N(t_124) < 1.2d)) { _ = J.M(w_18, N.lerpVectors, ref S[402], J.Get(self, N.a, ref S[403]), J.M(w_18, N.clone, ref S[404]), sm_20((J.N(t_124) / 1.2d)));
}
double yaw_128 = (a_126 + 1.57d);
_ = J.M(J.Get(o_117, N.position, ref S[405]), N.copy, ref S[406], w_18);
_ = J.M(J.Get(o_117, N.rotation, ref S[407]), N.set, ref S[408], ((-0.35d) * (1d - k_125)), yaw_128, (-0.25d), "YXZ");
_ = J.M(J.Get(G_115, N.ray, ref S[409]), N.flap, ref S[410], dt_113, 1.4d);
_ = J.Set(J.Tmp(out Val t45, J.M(J.Get(pl_116, N.pos, ref S[411]), N.copy, ref S[412], w_18)), N.y, ref S[414], (J.Yn(t45, ref S[413]) + 0.7d));
_ = J.Set(pl_116, N.yaw, ref S[415], yaw_128);
_ = J.M(pl_116, N.ridePose, ref S[416], dt_113, G_115, 0d, (0.35d * (1d - k_125)));
_ = J.Set(pl_116, N.grounded, ref S[417], false);
double d_129 = (15d + (k_125 * 5d));
_ = J.Set(G_115, N.camView, ref S[422], J.O(L6, J.M(J.M(w_18, N.clone, ref S[418]), N.add, ref S[419], (Val)new Three.Vector3((Lib.Sin(a_126) * d_129), (6d + (k_125 * 5d)), (Lib.Cos(a_126) * d_129))), J.M(J.M(w_18, N.clone, ref S[420]), N.add, ref S[421], (Val)new Three.Vector3(0d, ((-2d) - (k_125 * 11d)), 0d)), 60d));
if ((J.N(t_124) > 7d)) { _ = J.M(self, N.once, ref S[423], "see", J.F0((_25) => J.M(J.Get(G_115, N.ui, ref S[424]), N.call, ref S[425], "Ember", "You can see everybody's house.", 3d)));
}
if ((J.N(t_124) > 8.6d)) { _ = J.M(self, N.once, ref S[426], "jump", J.F0((_26) => { _ = J.M(J.Get(G_115, N.ui, ref S[427]), N.showHud, ref S[428], true);
_ = J.M(J.Get(G_115, N.ui, ref S[429]), N.objective, ref S[430], "<span class=\"btn a\">A</span> Jump", 30d);
return default(Val);
}));
if (J.T(J.Get(J.Get(input_114, N.pressed, ref S[431]), N.jump, ref S[432]))) { _ = J.M(self, N.drop, ref S[433]);
return default(Val);
}
}
return default(Val);
}
if (!J.Eq(J.Get(self, N.mode, ref S[434]), (Val)("fall"))) { if (J.Eq(J.Get(G_115, N.hang, ref S[435]), self)) { _ = J.Set(G_115, N.hang, ref S[436], Val.Null);
}
return default(Val);
}
double e_119 = Lib.Min(1d, (J.N(dt_113) * 4d));
_ = J.Set(self, N.vx, ref S[440], J.Add(J.Get(self, N.vx, ref S[437]), (Val)(((((J.T(out double t46, J.Gn(input_114, N.moveX, ref S[438])) ? t46 : 0d) * 17d) - J.N(J.Get(self, N.vx, ref S[439]))) * e_119))));
_ = J.Set(self, N.vz, ref S[444], (J.Gn(self, N.vz, ref S[441]) + ((((J.T(out double t47, J.Gn(input_114, N.moveY, ref S[442])) ? t47 : 0d) * 17d) - J.Gn(self, N.vz, ref S[443])) * e_119)));
_ = J.Set(self, N.x, ref S[447], clamp_19((J.Xn(self, ref S[445]) + (J.N(J.Get(self, N.vx, ref S[446])) * J.N(dt_113))), (-WIDE_25), WIDE_25));
_ = J.Set(self, N.z, ref S[450], clamp_19((J.Zn(self, ref S[448]) + (J.Gn(self, N.vz, ref S[449]) * J.N(dt_113))), (-WIDE_25), WIDE_25));
if ((J.N(J.Get(self, N.up, ref S[452])) > 0d)) { _ = J.Set(self, N.up, ref S[454], (J.N(J.Get(self, N.up, ref S[453])) - J.N(dt_113)));
_ = J.Set(self, N.h, ref S[456], J.Add(J.Get(self, N.h, ref S[455]), (Val)((62d * J.N(dt_113)))));
if ((Lib.Random() < (J.N(dt_113) * 60d))) { _ = M_fx.spawn_19(J.M(J.M(v_17, N.copy, ref S[457], J.Get(pl_116, N.pos, ref S[458])), N.add, ref S[459], J.M(w_18, N.set, ref S[460], ((Lib.Random() - 0.5d) * 12d), (-6d), ((Lib.Random() - 0.5d) * 12d))), J.O(L10, 0d, 34d, 0d), J.O(L11, 16747072d, 0.7d, 1.4d));
}
if ((J.N(J.Get(self, N.up, ref S[462])) <= 0d)) { _ = J.Set(self, N.sp0, ref S[463], 12d);
}
} else { _ = J.Set(self, N.sp0, ref S[465], Lib.Min(38d, J.N(J.Add(J.Get(self, N.sp0, ref S[464]), (Val)((J.N(dt_113) * 11d))))));
_ = J.Set(self, N.h, ref S[468], (J.N(J.Get(self, N.h, ref S[466])) - (J.N(J.Get(self, N.sp0, ref S[467])) * J.N(dt_113))));
}
Val p_120 = J.M(J.Get(pl_116, N.pos, ref S[469]), N.set, ref S[470], (J.Xn(J.Get(self, N.o, ref S[471]), ref S[472]) + J.Xn(self, ref S[473])), J.Add(J.Y(J.Get(self, N.o, ref S[474]), ref S[475]), J.Get(self, N.h, ref S[476])), (J.Zn(J.Get(self, N.o, ref S[477]), ref S[478]) + J.Zn(self, ref S[479])));
_ = J.Set(J.Tmp(out Val t48, J.Get(o_117, N.position, ref S[480])), N.y, ref S[482], (J.Yn(t48, ref S[481]) + (J.N(dt_113) * 9d)));
{ Arr t49 = J.It(J.Get(self, N.spots, ref S[483])); for (int it49 = 0; it49 < t49.n; it49++) { Val s_130 = t49.a[it49];
{ Val q_131 = J.Get(J.GetK(J.Get(G_115, N.wisps, ref S[484]), J.Get(s_130, N.k, ref S[485])), N.obj, ref S[486]);
_ = J.Set(q_131, N.visible, ref S[487], true);
if (J.T(J.Get(s_130, N.got, ref S[488]))) { double i_132 = J.N(J.M(K_22, N.indexOf, ref S[489], J.Get(s_130, N.k, ref S[490])));
double a_133 = ((J.N(J.Get(self, N.t, ref S[491])) * 1.7d) + (i_132 * 1.571d));
_ = J.M(v_17, N.set, ref S[492], (J.Xn(p_120, ref S[493]) + (Lib.Sin(a_133) * 1.7d)), ((J.Yn(p_120, ref S[494]) + 0.5d) + (Lib.Sin(((J.N(J.Get(self, N.t, ref S[495])) * 2d) + i_132)) * 0.3d)), (J.Zn(p_120, ref S[496]) + (Lib.Cos(a_133) * 1.7d)));
_ = J.M(J.Get(q_131, N.position, ref S[497]), N.lerp, ref S[498], v_17, Lib.Min(1d, (J.N(dt_113) * 9d)));
continue;
}
_ = J.Set(s_130, N.h, ref S[504], Lib.Min(J.N(J.Get(s_130, N.h, ref S[499])), Lib.Max((J.N(J.Get(self, N.h, ref S[500])) - 1d), (J.N(J.Get(self, N.h, ref S[501])) - ((J.N(J.Get(self, N.h, ref S[502])) - J.N(J.Get(s_130, N.h, ref S[503]))) * 1d)))));
_ = J.M(J.Get(q_131, N.position, ref S[505]), N.set, ref S[506], (J.Xn(J.Get(self, N.o, ref S[507]), ref S[508]) + J.Xn(s_130, ref S[509])), J.Add(J.Y(J.Get(self, N.o, ref S[510]), ref S[511]), J.Get(s_130, N.h, ref S[512])), (J.Zn(J.Get(self, N.o, ref S[513]), ref S[514]) + J.Zn(s_130, ref S[515])));
_ = J.M(J.Get(q_131, N.scale, ref S[516]), N.setScalar, ref S[517], 2.4d);
if ((((Lib.Hypot((J.Xn(self, ref S[522]) - J.Xn(s_130, ref S[523])), (J.Zn(self, ref S[524]) - J.Zn(s_130, ref S[525]))) < 5.5d) && (Math.Abs((J.N(J.Get(self, N.h, ref S[528])) - J.N(J.Get(s_130, N.h, ref S[529])))) < 5d)) || (J.N(J.Get(self, N.h, ref S[532])) < (J.N(J.Get(s_130, N.h, ref S[533])) - 3d)))) { _ = J.Set(s_130, N.got, ref S[534], true);
_ = (J.N(J.Set(self, N.got, ref S[536], J.N(J.Get(self, N.got, ref S[535])) + 1d)) - 1d);
_ = J.M(J.Get(q_131, N.scale, ref S[537]), N.setScalar, ref S[538], 1.3d);
_ = M_fx.burst_22(J.Get(q_131, N.position, ref S[539]), J.O(L12, 60d, J.Get(J.GetK(J.Get(G_115, N.wisps, ref S[540]), J.Get(s_130, N.k, ref S[541])), N.color, ref S[542]), 9d, 0.9d, 0.7d));
_ = M_input.rumble_8(0.3d, 0.6d, 180d);
}
} } }
bool near_121 = (J.N(J.Get(self, N.h, ref S[544])) < (FIST_24 + 62d));
_ = J.Set(self, N.dive, ref S[545], (near_121 ? 1d : 0d));
if ((near_121 && (J.N(J.Get(self, N.up, ref S[547])) <= 0d))) { _ = J.M(self, N.once, ref S[548], "b", J.F0((_27) => J.M(J.Get(G_115, N.ui, ref S[549]), N.hint, ref S[550], "<span class=\"btn\">B</span> with everything you've got", 3d)));
if (J.T(J.Get(J.Get(input_114, N.pressed, ref S[551]), N.dodge, ref S[552]))) { _ = J.Set(self, N.hitT, ref S[553], 1d);
}
}
_ = J.Set(pl_116, N.yaw, ref S[554], Math.PI);
_ = J.M(pl_116, N.hangPose, ref S[555], dt_113, G_115, (J.T(J.Get(self, N.hitT, ref S[556])) ? 0.1d : 2.6d), clamp_19(((-J.N(J.Get(self, N.vx, ref S[557]))) * 0.03d), (-0.5d), 0.5d));
double d_122 = (J.T(J.Get(self, N.hitT, ref S[558])) ? 9d : 7d);
Val cp_123 = J.M(v_17, N.set, ref S[559], ((J.Xn(p_120, ref S[560]) * 0.85d) + (J.Xn(J.Get(self, N.o, ref S[561]), ref S[562]) * 0.15d)), (J.Yn(p_120, ref S[563]) + d_122), (J.Zn(p_120, ref S[564]) + 5.5d));
_ = J.Set(G_115, N.camView, ref S[572], J.O(L6, J.M(cp_123, N.clone, ref S[565]), (Val)new Three.Vector3(((J.Xn(p_120, ref S[566]) * 0.7d) + (J.Xn(J.Get(self, N.o, ref S[567]), ref S[568]) * 0.3d)), (J.Yn(p_120, ref S[569]) - 14d), (J.Zn(p_120, ref S[570]) - 5d)), (62d + Lib.Min(16d, (J.N(J.Get(self, N.sp0, ref S[571])) * 0.42d)))));
{ double i_134 = 0d;
for (; (i_134 < 2d); i_134++) { { _ = M_fx.spawn_19(J.M(w_18, N.set, ref S[573], (J.Xn(p_120, ref S[574]) + ((Lib.Random() - 0.5d) * 26d)), (J.Yn(p_120, ref S[575]) - 30d), (J.Zn(p_120, ref S[576]) + ((Lib.Random() - 0.5d) * 26d))), J.O(L10, 0d, (J.N(J.Get(self, N.sp0, ref S[577])) * 1.4d), 0d), J.O(L13, 10137816d, 0.9d, 0.22d, 0d));
} } }
if ((J.T(J.Get(self, N.hitT, ref S[578])) && (Lib.Random() < (J.N(dt_113) * 90d)))) { _ = M_fx.spawn_19(p_120, J.O(L10, ((Lib.Random() - 0.5d) * 8d), 20d, ((Lib.Random() - 0.5d) * 8d)), J.O(L11, J.Get(J.GetK(J.Get(G_115, N.wisps, ref S[579]), J.At(K_22, Math.Floor((Lib.Random() * 4d)))), N.color, ref S[580]), 0.7d, 1d));
}
if ((J.N(J.Get(self, N.h, ref S[582])) < FIST_24)) { if (J.T(J.Get(self, N.hitT, ref S[583]))) { _ = J.M(self, N.hit, ref S[584]);
} else { _ = J.Set(self, N.up, ref S[585], 1.9d);
_ = J.Set(self, N.hitT, ref S[586], 0d);
_ = J.Set(J.Get(self, N.said, ref S[588]), N.b, ref S[589], 0d);
_ = J.M(G_115, N.shake, ref S[590], 0.7d);
_ = M_input.rumble_8(1d, 0.5d, 600d);
_ = J.M(J.Get(G_115, N.ui, ref S[591]), N.flash, ref S[592], 0.4d, "#ff8a40");
_ = M_fx.burst_22(p_120, J.O(L12, 90d, 16747072d, 16d, 0.9d, 1d));
_ = J.M(J.Get(G_115, N.ui, ref S[593]), N.hint, ref S[594], "Her breath throws you back up. Try again, with <span class=\"btn\">B</span>", 4d);
}
}
return default(Val);
}
public static Val Dive_26_hit(Val self) { Val G_135 = J.Get(self, N.G, ref S[595]);
_ = J.Set(self, N.mode, ref S[596], "white");
_ = J.Set(self, N.t, ref S[597], 0d);
_ = J.Set(self, N.hitT, ref S[598], 0d);
_ = J.Set(G_135, N.hang, ref S[599], self);
_ = M_audio.setQuiet_28(false);
_ = M_audio.sfx_20((Val)("thunder"), default(Val));
_ = M_audio.sfx_20((Val)("heart"), default(Val));
_ = M_audio.sfx_20((Val)("fanfare"), default(Val));
_ = M_audio.sfx_20((Val)("ice"), default(Val));
_ = J.M(G_135, N.hitStop, ref S[600], 0.3d);
_ = J.M(G_135, N.slowMo, ref S[601], 1.2d);
_ = J.M(G_135, N.shake, ref S[602], 1d);
_ = M_input.rumble_8(1d, 1d, 1400d);
{ Arr t51 = J.It(K_22); for (int it51 = 0; it51 < t51.n; it51++) { Val k_136 = t51.a[it51];
{ _ = M_fx.burst_22(J.Get(J.Get(G_135, N.player, ref S[603]), N.pos, ref S[604]), J.O(L12, 110d, J.Get(J.GetK(J.Get(G_135, N.wisps, ref S[605]), k_136), N.color, ref S[606]), 24d, 1.8d, 1.3d));
} } }
_ = J.M(J.Get(G_135, N.ui, ref S[607]), N.flash, ref S[608], 1d, "#fffaf0");
return default(Val);
}
public static Val Dive_26_update(Val self, Val dt_137) { Val G_138 = default(Val);
_ = J.Set(self, N.t, ref S[610], J.Add(J.Get(self, N.t, ref S[609]), dt_137));
G_138 = J.Get(self, N.G, ref S[611]);
Val D_139 = J.Get(self, N.D, ref S[612]);
Val F_140 = J.Get(D_139, N.fleet, ref S[613]);
Val c_141 = J.Get(J.Get(G_138, N.giant, ref S[614]), N.c, ref S[615]);
Val t_142 = J.Get(self, N.t, ref S[616]);
Val pl_143 = J.Get(G_138, N.player, ref S[617]);
Val B_144 = J.Get(G_138, N.giant, ref S[618]);
_ = J.M(F_140, N.update, ref S[619], dt_137);
double s_145 = J.Xn(J.Get(J.Get(self, N.fist, ref S[620]), N.scale, ref S[621]), ref S[622]);
_ = M_giant.curlHand_38(J.Get(self, N.H, ref S[623]), (J.T(J.Get(self, N.open, ref S[624])) ? 0d : 1d), J.Get(G_138, N.time, ref S[625]), Val.Null);
{ Arr t52 = J.It(J.Get(self, N.core, ref S[626])); for (int it52 = 0; it52 < t52.n; it52++) { Val q_146 = t52.a[it52];
{ _ = J.M(J.Get(q_146, N.scale, ref S[627]), N.setScalar, ref S[628], ((((J.Eq(q_146, J.At(J.Get(self, N.core, ref S[629]), 0d)) ? 46d : 22d) * s_145) / 4.6d) * (0.94d + (0.06d * Lib.Sin((J.N(J.Get(G_138, N.time, ref S[630])) * 5d))))));
} } }
_ = J.M(J.Get(J.Get(D_139, N.june, ref S[631]), N.pos, ref S[632]), N.set, ref S[633], (J.Xn(J.Get(F_140, N.at, ref S[634]), ref S[635]) - 0.6d), J.Get(J.Get(F_140, N.pf, ref S[636]), N.top, ref S[637]), (J.Zn(J.Get(F_140, N.at, ref S[638]), ref S[639]) - 2.2d));
_ = J.M(J.Get(D_139, N.june, ref S[640]), N.update, ref S[641], dt_137, G_138);
if (J.Eq(J.Get(self, N.mode, ref S[642]), (Val)("fold"))) { _ = J.M(J.Get(J.Get(self, N.fist, ref S[643]), N.scale, ref S[644]), N.setScalar, ref S[645], (0.6d + (4d * sm_20((J.N(t_142) / 3.6d)))));
_ = J.Set(J.Get(J.Get(self, N.fist, ref S[648]), N.rotation, ref S[649]), N.y, ref S[650], ((1d - sm_20((J.N(t_142) / 3.6d))) * 2d));
{ double i_147 = 0d;
for (; (i_147 < 3d); i_147++) { { double a_148 = (Lib.Random() * 6.283d);
double r_149 = 70d;
_ = M_fx.spawn_19(J.M(v_17, N.set, ref S[651], (J.Xn(c_141, ref S[652]) + (Lib.Sin(a_148) * r_149)), (J.Yn(c_141, ref S[653]) + (Lib.Random() * 60d)), ((J.Zn(c_141, ref S[654]) - 30d) + (Lib.Cos(a_148) * r_149))), J.O(L10, ((-Lib.Sin(a_148)) * 55d), 0d, ((-Lib.Cos(a_148)) * 55d)), J.O(L13, 4864632d, 1.2d, 2.4d, 0d));
} } }
if ((J.N(t_142) > 1.2d)) { _ = J.M(self, N.once, ref S[655], "a", J.F0((_30) => { _ = J.M(G_138, N.shake, ref S[656], 0.8d);
_ = M_input.rumble_8(0.8d, 0.6d, 1600d);
_ = J.M(J.Get(G_138, N.ui, ref S[657]), N.call, ref S[658], "Orrin", "That's all of it. That's all the dark there is, in one fist!", 3.4d);
return default(Val);
}));
}
if ((J.N(t_142) > 4.6d)) { _ = J.M(self, N.once, ref S[659], "b", J.F0((_31) => J.M(J.Get(G_138, N.ui, ref S[660]), N.call, ref S[661], "Bram", "There's a stack down there! I brought it! It's a big one!", 3d)));
}
if ((J.N(t_142) > 6.4d)) { _ = J.Set(self, N.mode, ref S[662], "stack");
_ = J.Set(pl_143, N.frozen, ref S[663], false);
_ = J.Set(G_138, N.camView, ref S[664], Val.Null);
_ = J.M(G_138, N.turnCamera, ref S[665], 0d, 0.05d);
_ = J.M(G_138, N.snapCamera, ref S[666]);
_ = J.M(J.Get(G_138, N.ui, ref S[667]), N.showHud, ref S[668], true);
_ = J.M(J.Get(G_138, N.ui, ref S[669]), N.objective, ref S[670], "Set Bram's stack on fire", 9d);
}
}
if (J.T(J.Get(self, N.lit, ref S[671]))) { _ = J.M(J.Get(J.Get(self, N.fl, ref S[672]), N.scale, ref S[673]), N.setScalar, ref S[674], (15d + Lib.Sin((J.N(J.Get(G_138, N.time, ref S[675])) * 13d))));
if ((Lib.Random() < (J.N(dt_137) * 30d))) { _ = M_fx.spawn_19(J.M(J.M(v_17, N.copy, ref S[676], J.Get(self, N.sp, ref S[677])), N.add, ref S[678], J.M(w_18, N.set, ref S[679], ((Lib.Random() - 0.5d) * 5d), 4d, ((Lib.Random() - 0.5d) * 5d))), J.O(L10, 0d, 16d, 0d), J.O(L11, 16752704d, 1.3d, 0.8d));
}
double d_150 = Lib.Hypot((J.Xn(J.Get(pl_143, N.pos, ref S[680]), ref S[681]) - J.Xn(J.Get(self, N.sp, ref S[682]), ref S[683])), (J.Zn(J.Get(pl_143, N.pos, ref S[684]), ref S[685]) - J.Zn(J.Get(self, N.sp, ref S[686]), ref S[687])));
if (((!J.T(J.Get(G_138, N.hang, ref S[688])) && (d_150 < 6.5d)) && (J.Yn(J.Get(pl_143, N.pos, ref S[692]), ref S[693]) < (J.Yn(c_141, ref S[694]) + 27d)))) { _ = J.Set(pl_143, N.lift, ref S[696], Lib.Max(J.N(J.Get(pl_143, N.lift, ref S[695])), 0.25d));
_ = J.Set(J.Get(pl_143, N.vel, ref S[700]), N.y, ref S[701], Lib.Max(J.Yn(J.Get(pl_143, N.vel, ref S[698]), ref S[699]), 21d));
}
} else { _ = J.M(J.Get(J.Get(self, N.fl, ref S[702]), N.scale, ref S[703]), N.setScalar, ref S[704], 0.01d);
}
if (J.Eq(J.Get(self, N.mode, ref S[705]), (Val)("climb"))) { double n_151 = J.Len(J.Get(J.Get(G_138, N.peal, ref S[706]), N.chain, ref S[707]));
{ Arr t55 = J.It(J.Get(self, N.bells, ref S[708])); for (int it55 = 0; it55 < t55.n; it55++) { Val b_152 = t55.a[it55];
{ _ = J.Set(b_152, N.ring, ref S[710], Lib.Max(0d, (J.N(J.Get(b_152, N.ring, ref S[709])) - (J.N(dt_137) * 0.35d))));
_ = J.Set(b_152, N.swingT, ref S[712], Lib.Max(0d, ((J.T(out double t56, J.Gn(b_152, N.swingT, ref S[711])) ? t56 : 0d) - J.N(dt_137))));
_ = J.Set(J.Get(J.Get(b_152, N.obj, ref S[717]), N.rotation, ref S[718]), N.z, ref S[719], (((Lib.Sin((J.N(t_142) * 13d)) * 0.35d) * J.Gn(b_152, N.swingT, ref S[715])) + (Lib.Sin(J.N(J.Add((Val)((J.N(t_142) * 1.2d)), J.Get(b_152, N.id, ref S[716])))) * 0.06d)));
bool on_153 = J.Eq(J.Get(J.Get(G_138, N.peal, ref S[720]), N.aim, ref S[721]), b_152);
_ = J.M(J.Get(J.Get(b_152, N.glow, ref S[722]), N.scale, ref S[723]), N.setScalar, ref S[724], (on_153 ? (5.5d + Lib.Sin((J.N(t_142) * 9d))) : 2.8d));
_ = J.Set(J.Get(J.Get(b_152, N.glow, ref S[727]), N.material, ref S[728]), N.opacity, ref S[729], (on_153 ? 0.95d : 0.5d));
} } }
if ((n_151 > J.N(J.Get(self, N.count, ref S[731])))) { _ = J.Set(self, N.count, ref S[732], n_151);
_ = J.M(J.Get(G_138, N.ui, ref S[733]), N.call, ref S[734], "Nell", J.At(COUNT_21, Lib.Min(7d, (n_151 - 1d))), 1.6d);
if ((n_151 >= 8d)) { _ = J.M(self, N.loft, ref S[735]);
}
} else if ((((n_151 < J.N(J.Get(self, N.count, ref S[737]))) && !J.T(J.Get(G_138, N.hang, ref S[738]))) && J.T(J.Get(pl_143, N.grounded, ref S[739])))) { _ = J.Set(self, N.count, ref S[740], 0d);
}

} else if (J.Eq(J.Get(self, N.mode, ref S[741]), (Val)("white"))) { _ = J.M(J.Get(G_138, N.ui, ref S[742]), N.flash, ref S[743], 1d, "#fffaf0");
if ((J.N(t_142) > 1.5d)) { _ = J.M(D_139, N.begin, ref S[744], 8d);
}
}

return default(Val);
}
public static double clamp_19(double x_27, double a_28, double b_29) => Lib.Max(a_28, Lib.Min(b_29, x_27));
public static double sm_20(double k_30) { double x_31 = clamp_19(k_30, 0d, 1d);
return ((x_31 * x_31) * (3d - (2d * x_31)));
}
}
}
