// Written by unity/tools/translate from src/dive.js. Do not edit: change the browser game and run the tool again.
#pragma warning disable
using System;
using Unity.IL2CPP.CompilerServices;

namespace Wisp.Js {
[Il2CppSetOption(Option.NullChecks, false), Il2CppSetOption(Option.ArrayBoundsChecks, false)]
public static class M_dive {
static readonly Site[] S = new Site[737];
static readonly Lit L0 = new Lit(N.color, N.emissive);
static readonly Lit L1 = new Lit(N.vertexColors, N.side);
static readonly Lit L2 = new Lit(N.bells, N.great, N.hit);
static readonly Lit L3 = new Lit(N.great, N.pos, N.ring);
static readonly Lit L4 = new Lit(N.vertexColors, N.emissive);
static readonly Lit L5 = new Lit(N.pos, N.at, N.fov);
static readonly Lit L6 = new Lit(N.t, N.at, N.lv);
static readonly Lit L7 = new Lit(N.n, N.color, N.speed, N.life, N.size, N.up);
static readonly Lit L8 = new Lit(N.x, N.z, N.h, N.k, N.got);
static readonly Lit L9 = new Lit(N.x, N.y, N.z);
static readonly Lit L10 = new Lit(N.color, N.life, N.size);
static readonly Lit L11 = new Lit(N.n, N.color, N.speed, N.life, N.size);
static readonly Lit L12 = new Lit(N.color, N.life, N.size, N.drag);
public static Val v_17;
public static Val w_18;
public static Val COUNT_21;
public static Val K_22;
public static double TOP_23;
public static double FIST_24;
public static double WIDE_25;
public static readonly Cls Dive_26 = new Cls("Dive");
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
{ Val m_55 = (Val)new Three.MeshLambertMaterial(J.O(L0, 14726216d, 4862472d));
Val b_56 = (Val)new Three.Mesh((Val)new Three.CylinderGeometry(4d, 4.6d, 3.6d, 18d), m_55);
Val h_57 = (Val)new Three.Mesh((Val)new Three.ConeGeometry(4.5d, 2.8d, 18d), m_55);
_ = J.Set(J.Get(b_56, N.position, ref S[60]), N.y, ref S[61], 1.8d);
_ = J.Set(J.Get(h_57, N.position, ref S[63]), N.y, ref S[64], 5d);
{ Arr t7 = J.It(J.A(b_56, h_57)); for (int it7 = 0; it7 < t7.n; it7++) { Val q_58 = t7.a[it7];
{ _ = J.Set(J.Get(q_58, N.userData, ref S[66]), N.look, ref S[67], "straw");
_ = J.M(J.Get(self, N.stack, ref S[68]), N.add, ref S[69], q_58);
} } }
_ = M_soften.soften_27(J.A(J.Get(self, N.stack, ref S[70])), (J.NN(out Val t9, J.Get(G_34, N.quality, ref S[71])) ? J.N(t9) : 1d), default(Val));
}
_ = J.M(g_36, N.add, ref S[72], J.Get(self, N.stack, ref S[73]));
_ = J.Set(self, N.sp, ref S[80], (Val)new Three.Vector3(J.X(c_35, ref S[74]), J.M(J.Get(G_34, N.giant, ref S[75]), N.floor, ref S[76], J.X(c_35, ref S[77]), (J.Zn(c_35, ref S[78]) + 14d)), (J.Zn(c_35, ref S[79]) + 14d)));
_ = J.M(J.Get(J.Get(self, N.stack, ref S[81]), N.position, ref S[82]), N.copy, ref S[83], J.Get(self, N.sp, ref S[84]));
_ = J.Set(self, N.fl, ref S[85], M_fx.glowSprite_24((Val)(16751162d), 0.01d, 1d));
_ = J.Set(J.Tmp(out Val t10, J.M(J.Get(J.Get(self, N.fl, ref S[86]), N.position, ref S[87]), N.copy, ref S[88], J.Get(self, N.sp, ref S[89]))), N.y, ref S[91], (J.Yn(t10, ref S[90]) + 4d));
_ = J.M(g_36, N.add, ref S[92], J.Get(self, N.fl, ref S[93]));
mat_39 = M_shaders.patchLit_16((Val)new Three.MeshLambertMaterial(J.O(L1, true, Three.DoubleSide)));
_ = J.Set(self, N.bells, ref S[108], J.M(J.A(0d, 1d, 2d, 3d, 4d, 5d, 6d, 7d), N.map, ref S[94], J.F1((_5, i_59) => { double a_60 = (0.4d + (J.N(i_59) * 0.95d));
double r_61 = (13d - (J.N(i_59) * 0.5d));
Val b_62 = M_peal.makeBell_24(J.Get(G_34, N.scene, ref S[95]), mat_39, (Val)new Three.Vector3((J.Xn(c_35, ref S[96]) + (Lib.Sin(a_60) * r_61)), ((J.Yn(c_35, ref S[97]) + 31d) + (J.N(i_59) * 13d)), ((J.Zn(c_35, ref S[98]) + 10d) + ((Lib.Cos(a_60) * r_61) * 0.8d))), i_59, (Val)("k"), (Val)(0d));
_ = J.Set(J.Get(J.Get(b_62, N.obj, ref S[101]), N.userData, ref S[102]), N.level, ref S[103], "shell");
_ = J.Set(J.Get(b_62, N.obj, ref S[105]), N.visible, ref S[106], false);
_ = M_levels.placeNew_13(J.Get(b_62, N.obj, ref S[107]));
return b_62;
})));
_ = J.Set(self, N.belfry, ref S[110], J.O(L2, J.Get(self, N.bells, ref S[109]), J.O(L3, true, (Val)new Three.Vector3(0d, (-9999d), 0d), 0d), J.F0((_6) => { return default(Val);
})));
Val isl_40 = J.New((Val)M_beasts.Sculpt_13);
double jag_41(Val a_63) => (((1d + (Lib.Sin(((J.N(a_63) * 3d) + 1d)) * 0.1d)) + (Lib.Sin((J.N(a_63) * 5d)) * 0.07d)) + (Lib.Sin((J.N(a_63) * 11d)) * 0.03d));
oc_42 = (Val)new Three.Color();
_ = J.M(isl_40, N.add, ref S[111], M_beasts.lathe_11(J.A(J.A(1d, 0d), J.A(0.96d, 0.05d), J.A(0.7d, 0.08d), J.A(0.45d, 0.13d), J.A(0.2d, 0.2d), J.A(0.01d, 0.22d)), J.F2((_8, q_64, a_65) => { double n_66 = jag_41(a_65);
_ = J.Set(q_64, N.x, ref S[113], (J.Xn(q_64, ref S[112]) * n_66));
_ = J.Set(q_64, N.z, ref S[115], (J.Zn(q_64, ref S[114]) * n_66));
return default(Val);
}), 40d), J.F1((_9, q_67) => J.M(J.M(oc_42, N.setHex, ref S[116], 6257228d), N.multiplyScalar, ref S[117], ((0.72d + ((0.3d * Lib.Sin(((J.Xn(q_67, ref S[118]) * 9d) + 2d))) * Lib.Sin((J.Zn(q_67, ref S[119]) * 8d)))) + J.Yn(q_67, ref S[120])))));
_ = J.M(isl_40, N.add, ref S[121], M_beasts.lathe_11(J.A(J.A(0.02d, (-1.1d)), J.A(0.22d, (-0.8d)), J.A(0.5d, (-0.4d)), J.A(0.85d, (-0.12d)), J.A(1d, 0d)), J.F2((_10, q_68, a_69) => { double n_70 = (jag_41(a_69) * (1d + (Lib.Sin(((J.N(a_69) * 9d) + (J.Yn(q_68, ref S[122]) * 12d))) * 0.05d)));
_ = J.Set(q_68, N.x, ref S[124], (J.Xn(q_68, ref S[123]) * n_70));
_ = J.Set(q_68, N.z, ref S[126], (J.Zn(q_68, ref S[125]) * n_70));
return default(Val);
}), 40d), 4865096d);
{ double i_71 = 0d;
for (; (i_71 < 26d); i_71++) { { double a_72 = (i_71 * 2.4d);
double r_73 = (0.2d + (((i_71 * 0.618d) % 1d) * 0.62d));
double h_74 = (0.06d + (((i_71 * 0.377d) % 1d) * 0.06d));
if (((i_71 % 6d) == 0d)) { _ = J.M(isl_40, N.add, ref S[127], (Val)new Three.BoxGeometry(0.1d, 0.07d, 0.07d), 14207144d, J.A((Lib.Cos(a_72) * r_73), 0.14d, (Lib.Sin(a_72) * r_73)), J.A(0d, a_72, 0d));
_ = J.M(isl_40, N.add, ref S[128], (Val)new Three.ConeGeometry(0.085d, 0.07d, 4d), 10508858d, J.A((Lib.Cos(a_72) * r_73), 0.21d, (Lib.Sin(a_72) * r_73)), J.A(0d, (a_72 + 0.78d), 0d));
} else { _ = J.M(isl_40, N.add, ref S[129], M_beasts.egg_8(h_74, (h_74 * 1.3d), h_74, Val.Null, 7d, default(Val)), (J.T((i_71 % 3d)) ? 4153148d : 5798466d), J.A((Lib.Cos(a_72) * r_73), (0.1d + h_74), (Lib.Sin(a_72) * r_73)));
}
} } }
Val geo_43 = J.Get(J.M(isl_40, N.mesh, ref S[130], (Val)new Three.MeshBasicMaterial(), (Val)new Three.Group()), N.geometry, ref S[131]);
Val im_44 = (Val)new Three.InstancedMesh(geo_43, (Val)new Three.MeshLambertMaterial(J.O(L4, true, 1578016d)), 12d);
Val m_45 = (Val)new Three.Matrix4();
_ = J.Set(im_44, N.frustumCulled, ref S[132], false);
_ = J.Set(J.Get(im_44, N.userData, ref S[134]), N.crisp, ref S[135], true);
{ double i_75 = 0d;
for (; (i_75 < 12d); i_75++) { { double a_76 = (((i_75 / 12d) * 6.283d) + 0.26d);
double r_77 = (210d + (((i_75 * 0.618d) % 1d) * 170d));
double s_78 = (24d + (((i_75 * 0.377d) % 1d) * 26d));
_ = J.M(im_44, N.setMatrixAt, ref S[136], i_75, J.M(J.M(m_45, N.makeScale, ref S[137], s_78, s_78, s_78), N.setPosition, ref S[138], (J.Xn(c_35, ref S[139]) + (Lib.Sin(a_76) * r_77)), ((J.Yn(c_35, ref S[140]) - 60d) + ((i_75 % 3d) * 14d)), (J.Zn(c_35, ref S[141]) + (Lib.Cos(a_76) * r_77))));
{ double j_79 = 0d;
for (; (j_79 < 4d); j_79++) { { Val l_80 = M_fx.glowSprite_24((Val)(16760928d), 11d, 0.9d);
_ = J.M(J.Get(l_80, N.position, ref S[142]), N.set, ref S[143], ((J.Xn(c_35, ref S[144]) + (Lib.Sin(a_76) * r_77)) + ((Lib.Sin(((j_79 * 2d) + i_75)) * s_78) * 0.55d)), ((J.Yn(c_35, ref S[145]) - 52d) + ((i_75 % 3d) * 14d)), ((J.Zn(c_35, ref S[146]) + (Lib.Cos(a_76) * r_77)) + ((Lib.Cos(((j_79 * 2d) + i_75)) * s_78) * 0.55d)));
_ = J.M(g_36, N.add, ref S[147], l_80);
} } }
} } }
_ = J.Set(self, N.isles, ref S[148], im_44);
_ = J.M(g_36, N.add, ref S[149], im_44);
_ = J.M(J.Get(G_34, N.scene, ref S[150]), N.add, ref S[151], g_36);
_ = M_levels.placeNew_13(g_36);
return default(Val);
}
public static Val Dive_26_giant(Val self, Val on_81) { Val B_82 = J.Get(J.Get(self, N.G, ref S[152]), N.giant, ref S[153]);
_ = J.Set(J.Get(B_82, N.b, ref S[155]), N.visible, ref S[156], on_81);
{ Arr t15 = J.It(J.Get(B_82, N.arms, ref S[157])); for (int it15 = 0; it15 < t15.n; it15++) { Val a_83 = t15.a[it15];
{ _ = J.Set(J.Get(a_83, N.g, ref S[159]), N.visible, ref S[160], on_81);
} } }
return default(Val);
}
public static Val Dive_26_start(Val self) { Val G_84 = J.Get(self, N.G, ref S[161]);
Val D_85 = J.Get(self, N.D, ref S[162]);
Val B_86 = J.Get(G_84, N.giant, ref S[163]);
Val c_87 = J.Get(B_86, N.c, ref S[164]);
Val pl_88 = J.Get(G_84, N.player, ref S[165]);
if (!J.T(J.Get(self, N.g, ref S[166]))) { _ = J.M(self, N.build, ref S[167]);
}
_ = J.Set(J.Get(self, N.g, ref S[169]), N.visible, ref S[170], true);
_ = J.Set(self, N.said, ref S[171], (Val)J.O0());
_ = J.Set(self, N.gloom, ref S[172], 0.1d);
_ = J.Set(self, N.mode, ref S[173], "fold");
_ = J.Set(self, N.t, ref S[174], 0d);
_ = J.Set(self, N.lit, ref S[175], 0d);
{ Arr t18 = J.It(J.Get(self, N.bells, ref S[176])); for (int it18 = 0; it18 < t18.n; it18++) { Val b_89 = t18.a[it18];
{ _ = J.Set(J.Get(b_89, N.obj, ref S[178]), N.visible, ref S[179], false);
_ = J.Set(b_89, N.rung, ref S[180], false);
} } }
_ = J.Set(J.Get(J.Get(G_84, N.peal, ref S[183]), N.chain, ref S[184]), N.length, ref S[185], 0d);
_ = J.Set(self, N.count, ref S[186], 0d);
_ = J.M(J.Get(D_85, N.fleet, ref S[187]), N.show, ref S[188], 1d, (J.N(J.Get(J.Get(D_85, N.fleet, ref S[191]), N.k, ref S[192])) < 0.5d));
_ = J.Set(J.Get(D_85, N.fleet, ref S[194]), N.perch, ref S[195], Val.Null);
_ = J.Set(J.Get(D_85, N.fleet, ref S[197]), N.took, ref S[198], 0d);
{ Arr t23 = J.It(J.Get(B_86, N.arms, ref S[199])); for (int it23 = 0; it23 < t23.n; it23++) { Val a_90 = t23.a[it23];
{ _ = J.M(a_90, N.release, ref S[200], true);
} } }
_ = J.M(self, N.giant, ref S[201], false);
_ = J.M(J.Get(J.Get(self, N.fist, ref S[202]), N.scale, ref S[203]), N.setScalar, ref S[204], 0.6d);
_ = J.Set(G_84, N.hang, ref S[205], Val.Null);
_ = J.Set(pl_88, N.hp, ref S[207], J.Get(pl_88, N.maxHp, ref S[206]));
_ = J.M(pl_88, N.teleport, ref S[208], (Val)new Three.Vector3(J.X(c_87, ref S[209]), J.Add(J.M(B_86, N.floor, ref S[210], J.X(c_87, ref S[211]), (J.Zn(c_87, ref S[212]) + 32d)), (Val)(0.1d)), (J.Zn(c_87, ref S[213]) + 32d)), Math.PI);
_ = J.Set(pl_88, N.frozen, ref S[214], true);
_ = J.M(J.Get(G_84, N.ui, ref S[215]), N.showHud, ref S[216], false);
_ = J.Set(G_84, N.camView, ref S[223], J.O(L5, (Val)new Three.Vector3((J.Xn(c_87, ref S[217]) + 7d), (J.Yn(c_87, ref S[218]) + 5d), (J.Zn(c_87, ref S[219]) + 44d)), (Val)new Three.Vector3(J.X(c_87, ref S[220]), (J.Yn(c_87, ref S[221]) + 18d), (J.Zn(c_87, ref S[222]) - 20d)), 58d));
_ = M_audio.sfx_20((Val)("growl"), default(Val));
_ = M_audio.sfx_20((Val)("thunder"), default(Val));
_ = J.M(D_85, N.person, ref S[224], J.Get(D_85, N.june, ref S[225]), J.Get(J.Get(D_85, N.fleet, ref S[226]), N.at, ref S[227]), c_87, "shell");
return default(Val);
}
public static Val Dive_26_stop(Val self) { Val G_91 = J.Get(self, N.G, ref S[228]);
Val o_92 = J.Get(J.Get(G_91, N.ray, ref S[229]), N.obj, ref S[230]);
if (J.T(J.Get(self, N.g, ref S[231]))) { _ = J.Set(J.Get(self, N.g, ref S[233]), N.visible, ref S[234], false);
}
{ Arr t25 = J.It((J.T(out Val t26, J.Get(self, N.bells, ref S[235])) ? t26 : J.A())); for (int it25 = 0; it25 < t25.n; it25++) { Val b_93 = t25.a[it25];
{ _ = J.Set(J.Get(b_93, N.obj, ref S[237]), N.visible, ref S[238], false);
} } }
if ((J.Eq(J.Get(G_91, N.hang, ref S[239]), self) || J.Eq(J.Get(G_91, N.hang, ref S[240]), J.Get(G_91, N.peal, ref S[241])))) { _ = J.Set(G_91, N.hang, ref S[242], Val.Null);
}
_ = J.Set(G_91, N.camView, ref S[243], Val.Null);
_ = M_audio.setQuiet_28(false);
_ = J.M(self, N.giant, ref S[244], true);
_ = J.Set(J.Get(G_91, N.player, ref S[246]), N.frozen, ref S[247], false);
_ = J.Set(o_92, N.visible, ref S[248], false);
_ = J.Set(J.Get(o_92, N.userData, ref S[250]), N.level, ref S[251], Val.Null);
_ = J.Set(J.Get(o_92, N.userData, ref S[253]), N.global, ref S[254], true);
_ = M_levels.placeNew_13(o_92);
_ = J.M(J.Get(J.Get(self, N.D, ref S[255]), N.fleet, ref S[256]), N.hide, ref S[257]);
return default(Val);
}
public static Val Dive_26_again(Val self) { _ = J.M(self, N.stop, ref S[258]);
_ = J.M(self, N.start, ref S[259]);
return (Val)(true);
}
public static Val Dive_26_get_still(Val self) { return (Val)((J.Eq(J.Get(self, N.mode, ref S[260]), (Val)("fold")) || J.Eq(J.Get(self, N.mode, ref S[261]), (Val)("white"))));
}
public static Val Dive_26_next(Val self) { return J.O(L6, (J.Eq(J.Get(self, N.mode, ref S[262]), (Val)("climb")) ? "Ring all eight bells" : (J.Eq(J.Get(self, N.mode, ref S[263]), (Val)("fall")) ? "Hit it with everything" : "Set the stack on fire")), J.Get(self, N.sp, ref S[264]), "shell");
}
public static Val Dive_26_once(Val self, Val k_94, Val f_95) { if (J.T(J.GetK(J.Get(self, N.said, ref S[265]), k_94))) { return default(Val);
}
_ = J.SetK(J.Get(self, N.said, ref S[267]), k_94, 1d);
_ = J.C(f_95);
return default(Val);
}
public static Val Dive_26_targets(Val self, Val consider_96, Val fire_97) { if (((J.T(fire_97) && J.Eq(J.Get(self, N.mode, ref S[268]), (Val)("stack"))) && !J.T(J.Get(self, N.lit, ref S[269])))) { _ = J.C(consider_96, J.M(J.M(J.M(v_17, N.copy, ref S[270], J.Get(self, N.sp, ref S[271])), N.setY, ref S[272], (J.Yn(J.Get(self, N.sp, ref S[273]), ref S[274]) + 2.5d)), N.clone, ref S[275]), 0.6d);
}
return default(Val);
}
public static Val Dive_26_fireAt(Val self, Val p_98) { if ((((!J.Eq(J.Get(self, N.mode, ref S[276]), (Val)("stack")) && !J.Eq(J.Get(self, N.mode, ref S[277]), (Val)("climb"))) || (Lib.Hypot((J.Xn(p_98, ref S[284]) - J.Xn(J.Get(self, N.sp, ref S[285]), ref S[286])), (J.Zn(p_98, ref S[287]) - J.Zn(J.Get(self, N.sp, ref S[288]), ref S[289]))) > 7d)) || (J.Yn(p_98, ref S[293]) > (J.Yn(J.Get(self, N.sp, ref S[294]), ref S[295]) + 10d)))) { return (Val)(false);
}
if (!J.T(J.Get(self, N.lit, ref S[296]))) { Val G_99 = J.Get(self, N.G, ref S[297]);
_ = J.Set(self, N.lit, ref S[298], 1d);
_ = M_audio.sfx_20((Val)("burn"), default(Val));
_ = M_audio.sfx_20((Val)("fanfare"), default(Val));
_ = J.M(G_99, N.shake, ref S[299], 0.4d);
_ = M_fx.burst_22(J.Get(J.Get(self, N.fl, ref S[300]), N.position, ref S[301]), J.O(L7, 120d, 16752704d, 13d, 1.1d, 0.9d, 6d));
_ = J.M(J.Get(G_99, N.ui, ref S[302]), N.objective, ref S[303], "Up the hot air, and ring all eight bells with gusts", 10d);
_ = J.M(J.Get(G_99, N.ui, ref S[304]), N.call, ref S[305], "Nell", "Eight! It's eight! Count with me!", 3d);
_ = J.Set(self, N.mode, ref S[306], "climb");
_ = J.Set(self, N.t, ref S[307], 0d);
{ Arr t33 = J.It(J.Get(self, N.bells, ref S[308])); for (int it33 = 0; it33 < t33.n; it33++) { Val b_100 = t33.a[it33];
{ _ = J.Set(J.Get(b_100, N.obj, ref S[310]), N.visible, ref S[311], true);
_ = J.Set(b_100, N.rung, ref S[312], false);
} } }
}
return (Val)(true);
}
public static Val Dive_26_cast(Val self, Val kind_101) { return (Val)((J.Eq(J.Get(self, N.mode, ref S[313]), (Val)("loft")) || J.Eq(J.Get(self, N.mode, ref S[314]), (Val)("fall"))));
}
public static Val Dive_26_loft(Val self) { Val G_102 = J.Get(self, N.G, ref S[315]);
Val o_103 = J.Get(J.Get(G_102, N.ray, ref S[316]), N.obj, ref S[317]);
Val pl_104 = J.Get(G_102, N.player, ref S[318]);
_ = J.Set(self, N.mode, ref S[319], "loft");
_ = J.Set(self, N.t, ref S[320], 0d);
_ = J.Set(self, N.a, ref S[323], J.M(J.Get(pl_104, N.pos, ref S[321]), N.clone, ref S[322]));
if (J.Eq(J.Get(G_102, N.hang, ref S[324]), J.Get(G_102, N.peal, ref S[325]))) { if (J.Is1(out Val t36, J.Get(G_102, N.peal, ref S[326])) && J.NN(out Val t37, J.Get(t36, N.drop, ref S[327]))) { _ = J.CS(t37, t36, 0d, 0d); }
}
_ = J.Set(G_102, N.hang, ref S[328], self);
_ = J.Set(o_103, N.visible, ref S[329], true);
_ = J.Set(J.Get(o_103, N.userData, ref S[331]), N.level, ref S[332], "shell");
_ = J.Set(J.Get(o_103, N.userData, ref S[334]), N.global, ref S[335], false);
_ = M_levels.placeNew_13(o_103);
{ Arr t40 = J.It(J.Get(self, N.bells, ref S[336])); for (int it40 = 0; it40 < t40.n; it40++) { Val b_105 = t40.a[it40];
{ _ = J.Set(J.Get(b_105, N.obj, ref S[338]), N.visible, ref S[339], false);
} } }
_ = M_audio.sfx_20((Val)("gust"), default(Val));
_ = J.M(J.Get(G_102, N.ui, ref S[340]), N.objective, ref S[341], "");
_ = J.M(J.Get(G_102, N.ui, ref S[342]), N.call, ref S[343], "Ember", "LOFT!", 2d);
return default(Val);
}
public static Val Dive_26_drop(Val self) { Val G_106 = J.Get(self, N.G, ref S[344]);
_ = J.Set(self, N.mode, ref S[345], "fall");
_ = J.Set(self, N.t, ref S[346], 0d);
_ = J.Set(self, N.x, ref S[347], 0d);
_ = J.Set(self, N.z, ref S[348], 0d);
_ = J.Set(self, N.vx, ref S[350], J.Set(self, N.vz, ref S[349], 0d));
_ = J.Set(self, N.h, ref S[351], TOP_23);
_ = J.Set(self, N.sp0, ref S[352], 6d);
_ = J.Set(self, N.got, ref S[353], 0d);
_ = J.Set(self, N.up, ref S[354], 0d);
_ = J.Set(self, N.spots, ref S[356], J.M(J.A(J.A((-9d), 8d), J.A(11d, 2d), J.A((-6d), (-10d)), J.A(7d, (-7d))), N.map, ref S[355], J.F2((_23, p23_0, i_109) => { Val x_107 = J.At(p23_0, 0d);
Val z_108 = J.At(p23_0, 1d);
return J.O(L8, x_107, z_108, (262d - (J.N(i_109) * 47d)), J.GetK(K_22, i_109), false); })));
_ = J.Set(self, N.o, ref S[366], (Val)new Three.Vector3(J.X(J.Get(J.Get(G_106, N.giant, ref S[357]), N.c, ref S[358]), ref S[359]), J.Y(J.Get(J.Get(G_106, N.giant, ref S[360]), N.c, ref S[361]), ref S[362]), (J.Zn(J.Get(J.Get(G_106, N.giant, ref S[363]), N.c, ref S[364]), ref S[365]) - 30d)));
_ = M_audio.setQuiet_28(true);
_ = J.M(J.Get(G_106, N.ui, ref S[367]), N.endCall, ref S[368]);
_ = J.M(J.Get(G_106, N.ui, ref S[369]), N.showHud, ref S[370], false);
_ = J.M(J.Get(G_106, N.ui, ref S[371]), N.hint, ref S[372], "<span class=\"btn\">LS</span> steer to your wisps", 5d);
return default(Val);
}
public static Val Dive_26_swing(Val self, Val dt_110, Val input_111) { Val G_112 = default(Val);
G_112 = J.Get(self, N.G, ref S[373]);
Val pl_113 = J.Get(G_112, N.player, ref S[374]);
Val o_114 = J.Get(J.Get(G_112, N.ray, ref S[375]), N.obj, ref S[376]);
Val c_115 = J.Get(J.Get(G_112, N.giant, ref S[377]), N.c, ref S[378]);
_ = J.M(J.Get(pl_113, N.vel, ref S[379]), N.set, ref S[380], 0d, 0d, 0d);
_ = J.M(J.Get(pl_113, N.lastSafe, ref S[381]), N.set, ref S[382], J.X(c_115, ref S[383]), (J.Yn(c_115, ref S[384]) + 1d), (J.Zn(c_115, ref S[385]) + 28d));
_ = J.Set(pl_113, N.iframes, ref S[387], Lib.Max(J.Gn(pl_113, N.iframes, ref S[386]), 0.2d));
if (J.Eq(J.Get(self, N.mode, ref S[388]), (Val)("loft"))) { Val t_121 = J.Get(self, N.t, ref S[389]);
double k_122 = sm_20((J.N(t_121) / 9d));
double a_123 = (0.4d + (J.N(t_121) * 0.32d));
double r_124 = (14d + (k_122 * 12d));
_ = J.M(w_18, N.set, ref S[390], (J.Xn(c_115, ref S[391]) + (Lib.Sin(a_123) * r_124)), ((J.Yn(c_115, ref S[392]) + 130d) + (k_122 * (TOP_23 - 130d))), ((J.Zn(c_115, ref S[393]) - (30d * k_122)) + (Lib.Cos(a_123) * r_124)));
if ((J.N(t_121) < 1.2d)) { _ = J.M(w_18, N.lerpVectors, ref S[394], J.Get(self, N.a, ref S[395]), J.M(w_18, N.clone, ref S[396]), sm_20((J.N(t_121) / 1.2d)));
}
double yaw_125 = (a_123 + 1.57d);
_ = J.M(J.Get(o_114, N.position, ref S[397]), N.copy, ref S[398], w_18);
_ = J.M(J.Get(o_114, N.rotation, ref S[399]), N.set, ref S[400], ((-0.35d) * (1d - k_122)), yaw_125, (-0.25d), "YXZ");
_ = J.M(J.Get(G_112, N.ray, ref S[401]), N.flap, ref S[402], dt_110, 1.4d);
_ = J.Set(J.Tmp(out Val t42, J.M(J.Get(pl_113, N.pos, ref S[403]), N.copy, ref S[404], w_18)), N.y, ref S[406], (J.Yn(t42, ref S[405]) + 0.7d));
_ = J.Set(pl_113, N.yaw, ref S[407], yaw_125);
_ = J.M(pl_113, N.ridePose, ref S[408], dt_110, G_112, 0d, (0.35d * (1d - k_122)));
_ = J.Set(pl_113, N.grounded, ref S[409], false);
double d_126 = (15d + (k_122 * 5d));
_ = J.Set(G_112, N.camView, ref S[414], J.O(L5, J.M(J.M(w_18, N.clone, ref S[410]), N.add, ref S[411], (Val)new Three.Vector3((Lib.Sin(a_123) * d_126), (6d + (k_122 * 5d)), (Lib.Cos(a_123) * d_126))), J.M(J.M(w_18, N.clone, ref S[412]), N.add, ref S[413], (Val)new Three.Vector3(0d, ((-2d) - (k_122 * 11d)), 0d)), 60d));
if ((J.N(t_121) > 7d)) { _ = J.M(self, N.once, ref S[415], "see", J.F0((_25) => J.M(J.Get(G_112, N.ui, ref S[416]), N.call, ref S[417], "Ember", "You can see everybody's house.", 3d)));
}
if ((J.N(t_121) > 8.6d)) { _ = J.M(self, N.once, ref S[418], "jump", J.F0((_26) => { _ = J.M(J.Get(G_112, N.ui, ref S[419]), N.showHud, ref S[420], true);
_ = J.M(J.Get(G_112, N.ui, ref S[421]), N.objective, ref S[422], "<span class=\"btn a\">A</span> Jump", 30d);
return default(Val);
}));
if (J.T(J.Get(J.Get(input_111, N.pressed, ref S[423]), N.jump, ref S[424]))) { _ = J.M(self, N.drop, ref S[425]);
return default(Val);
}
}
return default(Val);
}
if (!J.Eq(J.Get(self, N.mode, ref S[426]), (Val)("fall"))) { if (J.Eq(J.Get(G_112, N.hang, ref S[427]), self)) { _ = J.Set(G_112, N.hang, ref S[428], Val.Null);
}
return default(Val);
}
double e_116 = Lib.Min(1d, (J.N(dt_110) * 4d));
_ = J.Set(self, N.vx, ref S[432], (J.Gn(self, N.vx, ref S[429]) + ((((J.T(out double t43, J.Gn(input_111, N.moveX, ref S[430])) ? t43 : 0d) * 17d) - J.Gn(self, N.vx, ref S[431])) * e_116)));
_ = J.Set(self, N.vz, ref S[436], (J.Gn(self, N.vz, ref S[433]) + ((((J.T(out double t44, J.Gn(input_111, N.moveY, ref S[434])) ? t44 : 0d) * 17d) - J.Gn(self, N.vz, ref S[435])) * e_116)));
_ = J.Set(self, N.x, ref S[439], clamp_19((J.Xn(self, ref S[437]) + (J.Gn(self, N.vx, ref S[438]) * J.N(dt_110))), (-WIDE_25), WIDE_25));
_ = J.Set(self, N.z, ref S[442], clamp_19((J.Zn(self, ref S[440]) + (J.Gn(self, N.vz, ref S[441]) * J.N(dt_110))), (-WIDE_25), WIDE_25));
if ((J.N(J.Get(self, N.up, ref S[444])) > 0d)) { _ = J.Set(self, N.up, ref S[446], (J.N(J.Get(self, N.up, ref S[445])) - J.N(dt_110)));
_ = J.Set(self, N.h, ref S[448], J.Add(J.Get(self, N.h, ref S[447]), (Val)((62d * J.N(dt_110)))));
if ((Lib.Random() < (J.N(dt_110) * 60d))) { _ = M_fx.spawn_19(J.M(J.M(v_17, N.copy, ref S[449], J.Get(pl_113, N.pos, ref S[450])), N.add, ref S[451], J.M(w_18, N.set, ref S[452], ((Lib.Random() - 0.5d) * 12d), (-6d), ((Lib.Random() - 0.5d) * 12d))), J.O(L9, 0d, 34d, 0d), J.O(L10, 16747072d, 0.7d, 1.4d));
}
if ((J.N(J.Get(self, N.up, ref S[454])) <= 0d)) { _ = J.Set(self, N.sp0, ref S[455], 12d);
}
} else { _ = J.Set(self, N.sp0, ref S[457], Lib.Min(38d, J.N(J.Add(J.Get(self, N.sp0, ref S[456]), (Val)((J.N(dt_110) * 11d))))));
_ = J.Set(self, N.h, ref S[460], (J.N(J.Get(self, N.h, ref S[458])) - (J.N(J.Get(self, N.sp0, ref S[459])) * J.N(dt_110))));
}
Val p_117 = J.M(J.Get(pl_113, N.pos, ref S[461]), N.set, ref S[462], (J.Xn(J.Get(self, N.o, ref S[463]), ref S[464]) + J.Xn(self, ref S[465])), J.Add(J.Y(J.Get(self, N.o, ref S[466]), ref S[467]), J.Get(self, N.h, ref S[468])), (J.Zn(J.Get(self, N.o, ref S[469]), ref S[470]) + J.Zn(self, ref S[471])));
_ = J.Set(J.Tmp(out Val t45, J.Get(o_114, N.position, ref S[472])), N.y, ref S[474], (J.Yn(t45, ref S[473]) + (J.N(dt_110) * 9d)));
{ Arr t46 = J.It(J.Get(self, N.spots, ref S[475])); for (int it46 = 0; it46 < t46.n; it46++) { Val s_127 = t46.a[it46];
{ Val q_128 = J.Get(J.GetK(J.Get(G_112, N.wisps, ref S[476]), J.Get(s_127, N.k, ref S[477])), N.obj, ref S[478]);
_ = J.Set(q_128, N.visible, ref S[479], true);
if (J.T(J.Get(s_127, N.got, ref S[480]))) { double i_129 = J.N(J.M(K_22, N.indexOf, ref S[481], J.Get(s_127, N.k, ref S[482])));
double a_130 = ((J.N(J.Get(self, N.t, ref S[483])) * 1.7d) + (i_129 * 1.571d));
_ = J.M(v_17, N.set, ref S[484], (J.Xn(p_117, ref S[485]) + (Lib.Sin(a_130) * 1.7d)), ((J.Yn(p_117, ref S[486]) + 0.5d) + (Lib.Sin(((J.N(J.Get(self, N.t, ref S[487])) * 2d) + i_129)) * 0.3d)), (J.Zn(p_117, ref S[488]) + (Lib.Cos(a_130) * 1.7d)));
_ = J.M(J.Get(q_128, N.position, ref S[489]), N.lerp, ref S[490], v_17, Lib.Min(1d, (J.N(dt_110) * 9d)));
continue;
}
_ = J.Set(s_127, N.h, ref S[496], Lib.Min(J.N(J.Get(s_127, N.h, ref S[491])), Lib.Max((J.N(J.Get(self, N.h, ref S[492])) - 1d), (J.N(J.Get(self, N.h, ref S[493])) - ((J.N(J.Get(self, N.h, ref S[494])) - J.N(J.Get(s_127, N.h, ref S[495]))) * 1d)))));
_ = J.M(J.Get(q_128, N.position, ref S[497]), N.set, ref S[498], (J.Xn(J.Get(self, N.o, ref S[499]), ref S[500]) + J.Xn(s_127, ref S[501])), J.Add(J.Y(J.Get(self, N.o, ref S[502]), ref S[503]), J.Get(s_127, N.h, ref S[504])), (J.Zn(J.Get(self, N.o, ref S[505]), ref S[506]) + J.Zn(s_127, ref S[507])));
_ = J.M(J.Get(q_128, N.scale, ref S[508]), N.setScalar, ref S[509], 2.4d);
if ((((Lib.Hypot((J.Xn(self, ref S[514]) - J.Xn(s_127, ref S[515])), (J.Zn(self, ref S[516]) - J.Zn(s_127, ref S[517]))) < 5.5d) && (Math.Abs((J.N(J.Get(self, N.h, ref S[520])) - J.N(J.Get(s_127, N.h, ref S[521])))) < 5d)) || (J.N(J.Get(self, N.h, ref S[524])) < (J.N(J.Get(s_127, N.h, ref S[525])) - 3d)))) { _ = J.Set(s_127, N.got, ref S[526], true);
_ = (J.N(J.Set(self, N.got, ref S[528], J.N(J.Get(self, N.got, ref S[527])) + 1d)) - 1d);
_ = J.M(J.Get(q_128, N.scale, ref S[529]), N.setScalar, ref S[530], 1.3d);
_ = M_fx.burst_22(J.Get(q_128, N.position, ref S[531]), J.O(L11, 60d, J.Get(J.GetK(J.Get(G_112, N.wisps, ref S[532]), J.Get(s_127, N.k, ref S[533])), N.color, ref S[534]), 9d, 0.9d, 0.7d));
_ = M_input.rumble_8(0.3d, 0.6d, 180d);
}
} } }
bool near_118 = (J.N(J.Get(self, N.h, ref S[536])) < (FIST_24 + 62d));
_ = J.Set(self, N.dive, ref S[537], (near_118 ? 1d : 0d));
if ((near_118 && (J.N(J.Get(self, N.up, ref S[539])) <= 0d))) { _ = J.M(self, N.once, ref S[540], "b", J.F0((_27) => J.M(J.Get(G_112, N.ui, ref S[541]), N.hint, ref S[542], "<span class=\"btn\">B</span> with everything you've got", 3d)));
if (J.T(J.Get(J.Get(input_111, N.pressed, ref S[543]), N.dodge, ref S[544]))) { _ = J.Set(self, N.hitT, ref S[545], 1d);
}
}
_ = J.Set(pl_113, N.yaw, ref S[546], Math.PI);
_ = J.M(pl_113, N.hangPose, ref S[547], dt_110, G_112, (J.T(J.Get(self, N.hitT, ref S[548])) ? 0.1d : 2.6d), clamp_19(((-J.Gn(self, N.vx, ref S[549])) * 0.03d), (-0.5d), 0.5d));
double d_119 = (J.T(J.Get(self, N.hitT, ref S[550])) ? 9d : 7d);
Val cp_120 = J.M(v_17, N.set, ref S[551], ((J.Xn(p_117, ref S[552]) * 0.85d) + (J.Xn(J.Get(self, N.o, ref S[553]), ref S[554]) * 0.15d)), (J.Yn(p_117, ref S[555]) + d_119), (J.Zn(p_117, ref S[556]) + 5.5d));
_ = J.Set(G_112, N.camView, ref S[564], J.O(L5, J.M(cp_120, N.clone, ref S[557]), (Val)new Three.Vector3(((J.Xn(p_117, ref S[558]) * 0.7d) + (J.Xn(J.Get(self, N.o, ref S[559]), ref S[560]) * 0.3d)), (J.Yn(p_117, ref S[561]) - 14d), (J.Zn(p_117, ref S[562]) - 5d)), (62d + Lib.Min(16d, (J.N(J.Get(self, N.sp0, ref S[563])) * 0.42d)))));
{ double i_131 = 0d;
for (; (i_131 < 2d); i_131++) { { _ = M_fx.spawn_19(J.M(w_18, N.set, ref S[565], (J.Xn(p_117, ref S[566]) + ((Lib.Random() - 0.5d) * 26d)), (J.Yn(p_117, ref S[567]) - 30d), (J.Zn(p_117, ref S[568]) + ((Lib.Random() - 0.5d) * 26d))), J.O(L9, 0d, (J.N(J.Get(self, N.sp0, ref S[569])) * 1.4d), 0d), J.O(L12, 10137816d, 0.9d, 0.22d, 0d));
} } }
if ((J.T(J.Get(self, N.hitT, ref S[570])) && (Lib.Random() < (J.N(dt_110) * 90d)))) { _ = M_fx.spawn_19(p_117, J.O(L9, ((Lib.Random() - 0.5d) * 8d), 20d, ((Lib.Random() - 0.5d) * 8d)), J.O(L10, J.Get(J.GetK(J.Get(G_112, N.wisps, ref S[571]), J.At(K_22, Math.Floor((Lib.Random() * 4d)))), N.color, ref S[572]), 0.7d, 1d));
}
if ((J.N(J.Get(self, N.h, ref S[574])) < FIST_24)) { if (J.T(J.Get(self, N.hitT, ref S[575]))) { _ = J.M(self, N.hit, ref S[576]);
} else { _ = J.Set(self, N.up, ref S[577], 1.9d);
_ = J.Set(self, N.hitT, ref S[578], 0d);
_ = J.Set(J.Get(self, N.said, ref S[580]), N.b, ref S[581], 0d);
_ = J.M(G_112, N.shake, ref S[582], 0.7d);
_ = M_input.rumble_8(1d, 0.5d, 600d);
_ = J.M(J.Get(G_112, N.ui, ref S[583]), N.flash, ref S[584], 0.4d, "#ff8a40");
_ = M_fx.burst_22(p_117, J.O(L11, 90d, 16747072d, 16d, 0.9d, 1d));
_ = J.M(J.Get(G_112, N.ui, ref S[585]), N.hint, ref S[586], "Her breath throws you back up. Try again, with <span class=\"btn\">B</span>", 4d);
}
}
return default(Val);
}
public static Val Dive_26_hit(Val self) { Val G_132 = J.Get(self, N.G, ref S[587]);
_ = J.Set(self, N.mode, ref S[588], "white");
_ = J.Set(self, N.t, ref S[589], 0d);
_ = J.Set(self, N.hitT, ref S[590], 0d);
_ = J.Set(G_132, N.hang, ref S[591], self);
_ = M_audio.setQuiet_28(false);
_ = M_audio.sfx_20((Val)("thunder"), default(Val));
_ = M_audio.sfx_20((Val)("heart"), default(Val));
_ = M_audio.sfx_20((Val)("fanfare"), default(Val));
_ = M_audio.sfx_20((Val)("ice"), default(Val));
_ = J.M(G_132, N.hitStop, ref S[592], 0.3d);
_ = J.M(G_132, N.slowMo, ref S[593], 1.2d);
_ = J.M(G_132, N.shake, ref S[594], 1d);
_ = M_input.rumble_8(1d, 1d, 1400d);
{ Arr t48 = J.It(K_22); for (int it48 = 0; it48 < t48.n; it48++) { Val k_133 = t48.a[it48];
{ _ = M_fx.burst_22(J.Get(J.Get(G_132, N.player, ref S[595]), N.pos, ref S[596]), J.O(L11, 110d, J.Get(J.GetK(J.Get(G_132, N.wisps, ref S[597]), k_133), N.color, ref S[598]), 24d, 1.8d, 1.3d));
} } }
_ = J.M(J.Get(G_132, N.ui, ref S[599]), N.flash, ref S[600], 1d, "#fffaf0");
return default(Val);
}
public static Val Dive_26_update(Val self, Val dt_134) { Val G_135 = default(Val);
_ = J.Set(self, N.t, ref S[602], J.Add(J.Get(self, N.t, ref S[601]), dt_134));
G_135 = J.Get(self, N.G, ref S[603]);
Val D_136 = J.Get(self, N.D, ref S[604]);
Val F_137 = J.Get(D_136, N.fleet, ref S[605]);
Val c_138 = J.Get(J.Get(G_135, N.giant, ref S[606]), N.c, ref S[607]);
Val t_139 = J.Get(self, N.t, ref S[608]);
Val pl_140 = J.Get(G_135, N.player, ref S[609]);
Val B_141 = J.Get(G_135, N.giant, ref S[610]);
_ = J.M(F_137, N.update, ref S[611], dt_134);
double s_142 = J.Xn(J.Get(J.Get(self, N.fist, ref S[612]), N.scale, ref S[613]), ref S[614]);
_ = M_giant.curlHand_38(J.Get(self, N.H, ref S[615]), (J.T(J.Get(self, N.open, ref S[616])) ? 0d : 1d), J.Get(G_135, N.time, ref S[617]), Val.Null);
{ Arr t49 = J.It(J.Get(self, N.core, ref S[618])); for (int it49 = 0; it49 < t49.n; it49++) { Val q_143 = t49.a[it49];
{ _ = J.M(J.Get(q_143, N.scale, ref S[619]), N.setScalar, ref S[620], ((((J.Eq(q_143, J.At(J.Get(self, N.core, ref S[621]), 0d)) ? 46d : 22d) * s_142) / 4.6d) * (0.94d + (0.06d * Lib.Sin((J.N(J.Get(G_135, N.time, ref S[622])) * 5d))))));
} } }
_ = J.M(J.Get(J.Get(D_136, N.june, ref S[623]), N.pos, ref S[624]), N.set, ref S[625], (J.Xn(J.Get(F_137, N.at, ref S[626]), ref S[627]) - 0.6d), J.Get(J.Get(F_137, N.pf, ref S[628]), N.top, ref S[629]), (J.Zn(J.Get(F_137, N.at, ref S[630]), ref S[631]) - 2.2d));
_ = J.M(J.Get(D_136, N.june, ref S[632]), N.update, ref S[633], dt_134, G_135);
if (J.Eq(J.Get(self, N.mode, ref S[634]), (Val)("fold"))) { _ = J.M(J.Get(J.Get(self, N.fist, ref S[635]), N.scale, ref S[636]), N.setScalar, ref S[637], (0.6d + (4d * sm_20((J.N(t_139) / 3.6d)))));
_ = J.Set(J.Get(J.Get(self, N.fist, ref S[640]), N.rotation, ref S[641]), N.y, ref S[642], ((1d - sm_20((J.N(t_139) / 3.6d))) * 2d));
{ double i_144 = 0d;
for (; (i_144 < 3d); i_144++) { { double a_145 = (Lib.Random() * 6.283d);
double r_146 = 70d;
_ = M_fx.spawn_19(J.M(v_17, N.set, ref S[643], (J.Xn(c_138, ref S[644]) + (Lib.Sin(a_145) * r_146)), (J.Yn(c_138, ref S[645]) + (Lib.Random() * 60d)), ((J.Zn(c_138, ref S[646]) - 30d) + (Lib.Cos(a_145) * r_146))), J.O(L9, ((-Lib.Sin(a_145)) * 55d), 0d, ((-Lib.Cos(a_145)) * 55d)), J.O(L12, 4864632d, 1.2d, 2.4d, 0d));
} } }
if ((J.N(t_139) > 1.2d)) { _ = J.M(self, N.once, ref S[647], "a", J.F0((_30) => { _ = J.M(G_135, N.shake, ref S[648], 0.8d);
_ = M_input.rumble_8(0.8d, 0.6d, 1600d);
_ = J.M(J.Get(G_135, N.ui, ref S[649]), N.call, ref S[650], "Orrin", "That's all of it. That's all the dark there is, in one fist!", 3.4d);
return default(Val);
}));
}
if ((J.N(t_139) > 4.6d)) { _ = J.M(self, N.once, ref S[651], "b", J.F0((_31) => J.M(J.Get(G_135, N.ui, ref S[652]), N.call, ref S[653], "Bram", "There's a stack down there! I brought it! It's a big one!", 3d)));
}
if ((J.N(t_139) > 6.4d)) { _ = J.Set(self, N.mode, ref S[654], "stack");
_ = J.Set(pl_140, N.frozen, ref S[655], false);
_ = J.Set(G_135, N.camView, ref S[656], Val.Null);
_ = J.M(G_135, N.turnCamera, ref S[657], 0d, 0.05d);
_ = J.M(G_135, N.snapCamera, ref S[658]);
_ = J.M(J.Get(G_135, N.ui, ref S[659]), N.showHud, ref S[660], true);
_ = J.M(J.Get(G_135, N.ui, ref S[661]), N.objective, ref S[662], "Set Bram's stack on fire", 9d);
}
}
if (J.T(J.Get(self, N.lit, ref S[663]))) { _ = J.M(J.Get(J.Get(self, N.fl, ref S[664]), N.scale, ref S[665]), N.setScalar, ref S[666], (15d + Lib.Sin((J.N(J.Get(G_135, N.time, ref S[667])) * 13d))));
if ((Lib.Random() < (J.N(dt_134) * 30d))) { _ = M_fx.spawn_19(J.M(J.M(v_17, N.copy, ref S[668], J.Get(self, N.sp, ref S[669])), N.add, ref S[670], J.M(w_18, N.set, ref S[671], ((Lib.Random() - 0.5d) * 5d), 4d, ((Lib.Random() - 0.5d) * 5d))), J.O(L9, 0d, 16d, 0d), J.O(L10, 16752704d, 1.3d, 0.8d));
}
double d_147 = Lib.Hypot((J.Xn(J.Get(pl_140, N.pos, ref S[672]), ref S[673]) - J.Xn(J.Get(self, N.sp, ref S[674]), ref S[675])), (J.Zn(J.Get(pl_140, N.pos, ref S[676]), ref S[677]) - J.Zn(J.Get(self, N.sp, ref S[678]), ref S[679])));
if (((!J.T(J.Get(G_135, N.hang, ref S[680])) && (d_147 < 6.5d)) && (J.Yn(J.Get(pl_140, N.pos, ref S[684]), ref S[685]) < (J.Yn(c_138, ref S[686]) + 27d)))) { _ = J.Set(pl_140, N.lift, ref S[688], Lib.Max(J.N(J.Get(pl_140, N.lift, ref S[687])), 0.25d));
_ = J.Set(J.Get(pl_140, N.vel, ref S[692]), N.y, ref S[693], Lib.Max(J.Yn(J.Get(pl_140, N.vel, ref S[690]), ref S[691]), 21d));
}
} else { _ = J.M(J.Get(J.Get(self, N.fl, ref S[694]), N.scale, ref S[695]), N.setScalar, ref S[696], 0.01d);
}
if (J.Eq(J.Get(self, N.mode, ref S[697]), (Val)("climb"))) { double n_148 = J.Len(J.Get(J.Get(G_135, N.peal, ref S[698]), N.chain, ref S[699]));
{ Arr t52 = J.It(J.Get(self, N.bells, ref S[700])); for (int it52 = 0; it52 < t52.n; it52++) { Val b_149 = t52.a[it52];
{ _ = J.Set(b_149, N.ring, ref S[702], Lib.Max(0d, (J.N(J.Get(b_149, N.ring, ref S[701])) - (J.N(dt_134) * 0.35d))));
_ = J.Set(b_149, N.swingT, ref S[704], Lib.Max(0d, ((J.T(out double t53, J.Gn(b_149, N.swingT, ref S[703])) ? t53 : 0d) - J.N(dt_134))));
_ = J.Set(J.Get(J.Get(b_149, N.obj, ref S[709]), N.rotation, ref S[710]), N.z, ref S[711], (((Lib.Sin((J.N(t_139) * 13d)) * 0.35d) * J.Gn(b_149, N.swingT, ref S[707])) + (Lib.Sin(J.N(J.Add((Val)((J.N(t_139) * 1.2d)), J.Get(b_149, N.id, ref S[708])))) * 0.06d)));
bool on_150 = J.Eq(J.Get(J.Get(G_135, N.peal, ref S[712]), N.aim, ref S[713]), b_149);
_ = J.M(J.Get(J.Get(b_149, N.glow, ref S[714]), N.scale, ref S[715]), N.setScalar, ref S[716], (on_150 ? (5.5d + Lib.Sin((J.N(t_139) * 9d))) : 2.8d));
_ = J.Set(J.Get(J.Get(b_149, N.glow, ref S[719]), N.material, ref S[720]), N.opacity, ref S[721], (on_150 ? 0.95d : 0.5d));
} } }
if ((n_148 > J.N(J.Get(self, N.count, ref S[723])))) { _ = J.Set(self, N.count, ref S[724], n_148);
_ = J.M(J.Get(G_135, N.ui, ref S[725]), N.call, ref S[726], "Nell", J.At(COUNT_21, Lib.Min(7d, (n_148 - 1d))), 1.6d);
if ((n_148 >= 8d)) { _ = J.M(self, N.loft, ref S[727]);
}
} else if ((((n_148 < J.N(J.Get(self, N.count, ref S[729]))) && !J.T(J.Get(G_135, N.hang, ref S[730]))) && J.T(J.Get(pl_140, N.grounded, ref S[731])))) { _ = J.Set(self, N.count, ref S[732], 0d);
}

} else if (J.Eq(J.Get(self, N.mode, ref S[733]), (Val)("white"))) { _ = J.M(J.Get(G_135, N.ui, ref S[734]), N.flash, ref S[735], 1d, "#fffaf0");
if ((J.N(t_139) > 1.5d)) { _ = J.M(D_136, N.begin, ref S[736], 8d);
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
