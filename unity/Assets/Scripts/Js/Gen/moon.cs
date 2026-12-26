// Written by unity/tools/translate from src/moon.js. Do not edit: change the browser game and run the tool again.
#pragma warning disable
using System;
using Unity.IL2CPP.CompilerServices;

namespace Wisp.Js {
[Il2CppSetOption(Option.NullChecks, false), Il2CppSetOption(Option.ArrayBoundsChecks, false)]
public static class M_moon {
static readonly Site[] S = new Site[519];
static readonly Lit L0 = new Lit(N.color, N.transparent, N.opacity, N.depthWrite);
static readonly Lit L1 = new Lit(N.color, N.emissive, N.flatShading);
static readonly Lit L2 = new Lit(N.color, N.flatShading);
static readonly Lit L3 = new Lit(N.x, N.z, N.r, N.top, N.bottom, N.solid);
static readonly Lit L4 = new Lit(N.k, N.a, N.b, N.dir, N.len, N.slabs);
static readonly Lit L5 = new Lit(N.m, N.p, N.plat, N.on);
static readonly Lit L6 = new Lit(N.color);
static readonly Lit L7 = new Lit(N.color, N.wireframe);
static readonly Lit L8 = new Lit(N.g, N.t, N.want, N.lit);
static readonly Lit L9 = new Lit(N.color, N.transparent, N.opacity);
static readonly Lit L10 = new Lit(N.slabs);
static readonly Lit L11 = new Lit(N.n, N.color, N.speed, N.life, N.size, N.up);
static readonly Lit L12 = new Lit(N.x, N.y, N.z);
static readonly Lit L13 = new Lit(N.color, N.life, N.size, N.drag);
public static Val v3_20;
public static double LIGHT_R_21;
public static double LANTERN_R_22;
public static double STEP_23;
public static double MOON_GRAV_24;
public static readonly Cls Moon_25 = new Cls("Moon");
static Arr kept122;
internal static bool begun;
public static void Init() { if (begun) return; begun = true;
M_world.Init();
M_shaders.Init();
M_fx.Init();
M_audio.Init();
M_input.Init();
M_entities.Init();
M_quests.Init();
Main();
}
static Val Main() { Val self = default(Val);
v3_20 = (Val)new Three.Vector3();
LIGHT_R_21 = 14d;
LANTERN_R_22 = 6.5d;
STEP_23 = 2.3d;
MOON_GRAV_24 = 0.5d;
Moon_25.Setup(default(Val));
Moon_25.ctor = (Fn)J.F1(Moon_25_ctor).o;
Moon_25.Method(N.lights, J.F0(Moon_25_lights));
Moon_25.Method(N.lamp, J.F3(Moon_25_lamp));
Moon_25.Method(N.pad, J.F2(Moon_25_pad));
Moon_25.Method(N.slabRun, J.F2(Moon_25_slabRun));
Moon_25.Method(N.restore, J.F0(Moon_25_restore));
Moon_25.Method(N.kindle, J.F1(Moon_25_kindle));
Moon_25.Method(N.litAt, J.F1(Moon_25_litAt));
Moon_25.Method(N.fireAt, J.F2(Moon_25_fireAt));
Moon_25.Method(N.waterAt, J.F0(Moon_25_waterAt));
Moon_25.Method(N.gust, J.F2(Moon_25_gust));
Moon_25.Method(N.targets, J.F2(Moon_25_targets));
Moon_25.Method(N.solidHit, J.F0(Moon_25_solidHit));
Moon_25.Method(N.interact, J.F0(Moon_25_interact));
Moon_25.Method(N.update, J.F1(Moon_25_update));
return default(Val);
}
public static Val Moon_25_ctor(Val self, Val G_27) { Val s_28 = default(Val);
Val I_31 = default(Val);
Val padM_33 = default(Val);
_ = J.Set(self, N.G, ref S[0], G_27);
s_28 = J.Get(G_27, N.scene, ref S[1]);
Val st_29 = J.Get(G_27, N.state, ref S[2]);
_ = J.Set(st_29, N.moon, ref S[4], (J.T(out Val t1, J.Get(st_29, N.moon, ref S[3])) ? t1 : (Val)J.O0()));
Val M_30 = J.Get(st_29, N.moon, ref S[5]);
_ = J.Set(M_30, N.beacons, ref S[7], (J.T(out Val t2, J.Get(M_30, N.beacons, ref S[6])) ? t2 : J.A(0d, 0d, 0d)));
_ = J.Set(M_30, N.lamps, ref S[9], (J.T(out Val t3, J.Get(M_30, N.lamps, ref S[8])) ? t3 : (Val)J.O0()));
I_31 = J.Set(self, N.isl, ref S[12], J.M(M_world.ISLANDS_116, N.find, ref S[10], J.F1((_2, i_37) => (Val)(J.Eq(J.Get(i_37, N.id, ref S[11]), (Val)("moon"))))));
_ = J.Set(self, N.cy, ref S[14], J.Get(I_31, N.cy, ref S[13]));
_ = J.Set(self, N.C, ref S[15], M_world.P_134((Val)("moon"), 0d, 0d, 0d));
Val lv_32(Val o_38) { _ = J.Set(J.Get(o_38, N.userData, ref S[17]), N.level, ref S[18], "moon");
_ = J.M(s_28, N.add, ref S[19], o_38);
return o_38;
}
_ = J.Set(self, N.slabGeo, ref S[20], (Val)new Three.BoxGeometry(2.4d, 0.3d, 2.6d));
_ = J.Set(self, N.ghost, ref S[21], (Val)new Three.MeshBasicMaterial(J.O(L0, 9089279d, true, 0.16d, false)));
_ = J.Set(self, N.solidM, ref S[22], M_shaders.patchLit_16((Val)new Three.MeshLambertMaterial(J.O(L1, 14673652d, 2767466d, true))));
padM_33 = M_shaders.patchLit_16((Val)new Three.MeshLambertMaterial(J.O(L2, 10132136d, true)));
_ = J.Set(self, N.lamps, ref S[23], J.A());
_ = J.Set(self, N.bridges, ref S[24], J.A());
_ = J.Set(self, N.pads, ref S[25], J.A());
_ = J.Set(self, N.sets, ref S[26], J.A());
_ = J.Set(self, N.padM, ref S[27], padM_33);
Val mkLamp_34(string id_39, Val p_40, double sc_41) { Val b_42 = J.New((Val)M_entities.Brazier_49, id_39, p_40, s_28);
_ = J.M(J.Get(J.Get(b_42, N.obj, ref S[28]), N.scale, ref S[29]), N.setScalar, ref S[30], sc_41);
_ = J.Set(J.Get(b_42, N.top, ref S[33]), N.y, ref S[34], (J.Yn(p_40, ref S[32]) + (2.6d * sc_41)));
_ = J.Set(J.Get(J.Get(b_42, N.obj, ref S[37]), N.userData, ref S[38]), N.level, ref S[39], "moon");
_ = J.Set(b_42, N.isle, ref S[40], "moon");
_ = J.Set(b_42, N.mid, ref S[41], id_39);
_ = J.M(J.Get(self, N.lamps, ref S[42]), N.push, ref S[43], b_42);
return b_42;
}
Val pad_35(Val p_43, double r_44) { Val m_45 = lv_32((Val)new Three.Mesh((Val)new Three.CylinderGeometry(r_44, (r_44 * 0.6d), 1.4d, 9d), padM_33));
_ = J.M(J.M(J.Get(m_45, N.position, ref S[44]), N.copy, ref S[45], p_43), N.setY, ref S[46], (J.Yn(p_43, ref S[47]) - 0.7d));
_ = J.M(J.Get(G_27, N.platforms, ref S[48]), N.push, ref S[49], J.O(L3, J.X(p_43, ref S[50]), J.Z(p_43, ref S[51]), r_44, J.Y(p_43, ref S[52]), (J.Yn(p_43, ref S[53]) - 1.4d), true));
_ = J.M(J.Get(self, N.pads, ref S[54]), N.push, ref S[55], m_45);
return p_43;
}
_ = J.M(M_world.MOON_ISLETS_41, N.forEach, ref S[56], J.F2((_6, d_46, k_47) => { Val a_50 = default(Val);
Val b_51 = default(Val);
Val isl_48 = J.M(M_world.ISLANDS_116, N.find, ref S[57], J.F1((_7, i_58) => (Val)(J.Eq(J.Get(i_58, N.id, ref S[58]), J.Get(d_46, N.id, ref S[59])))));
Val dir_49 = J.M((Val)new Three.Vector3((J.Gn(isl_48, N.cx, ref S[60]) - J.Xn(J.Get(self, N.C, ref S[61]), ref S[62])), 0d, (J.Gn(isl_48, N.cz, ref S[63]) - J.Zn(J.Get(self, N.C, ref S[64]), ref S[65]))), N.normalize, ref S[66]);
a_50 = J.M(J.M(J.Get(self, N.C, ref S[67]), N.clone, ref S[68]), N.addScaledVector, ref S[69], dir_49, ((J.N(J.Get(I_31, N.R, ref S[70])) * J.N(J.Get(I_31, N.S, ref S[71]))) - 1.5d));
_ = J.Set(a_50, N.y, ref S[75], M_world.groundAt_132(J.Xn(a_50, ref S[72]), J.Zn(a_50, ref S[73]), (J.Gn(self, N.cy, ref S[74]) + 10d)));
if (!Lib.isFinite(J.Y(a_50, ref S[76]))) { _ = J.Set(a_50, N.y, ref S[78], J.Get(self, N.cy, ref S[77]));
}
b_51 = J.M((Val)new Three.Vector3(J.Get(isl_48, N.cx, ref S[79]), 0d, J.Get(isl_48, N.cz, ref S[80])), N.addScaledVector, ref S[81], dir_49, ((-J.N(J.Get(isl_48, N.R, ref S[82]))) + 3d));
_ = J.Set(b_51, N.y, ref S[86], M_world.groundAt_132(J.Xn(b_51, ref S[83]), J.Zn(b_51, ref S[84]), (J.Gn(isl_48, N.cy, ref S[85]) + 10d)));
if (!Lib.isFinite(J.Y(b_51, ref S[87]))) { _ = J.Set(b_51, N.y, ref S[89], J.Get(isl_48, N.cy, ref S[88]));
}
double len_52 = J.N(J.M(a_50, N.distanceTo, ref S[90], (Val)new Three.Vector3(J.X(b_51, ref S[91]), J.Y(a_50, ref S[92]), J.Z(b_51, ref S[93]))));
double n_53 = Lib.Round((len_52 / STEP_23));
Val at_54(Val t_59) => J.M(J.M(a_50, N.clone, ref S[94]), N.lerp, ref S[95], b_51, t_59);
Val br_55 = J.O(L4, k_47, a_50, b_51, dir_49, len_52, J.A());
double from_56 = 0d;
if (J.Eq(k_47, (Val)(2d))) { double stones_60 = 5d;
{ double i_61 = 1d;
for (; (i_61 <= stones_60); i_61++) { { Val p_62 = at_54((Val)(((i_61 / (stones_60 + 1d)) * 0.38d)));
_ = J.Set(p_62, N.y, ref S[97], (J.Yn(a_50, ref S[96]) + (i_61 * 1.4d)));
_ = pad_35(p_62, 1.4d);
} } }
_ = (from_56 = 0.4d);
_ = J.Set(br_55, N.stoneEnd, ref S[98], at_54((Val)(0.38d)));
_ = J.Set(J.Get(br_55, N.stoneEnd, ref S[101]), N.y, ref S[102], (J.Yn(a_50, ref S[100]) + (stones_60 * 1.4d)));
}
{ double i_63 = Math.Ceiling((from_56 * n_53));
for (; (i_63 <= n_53); i_63++) { { double t_64 = (i_63 / n_53);
Val p_65 = at_54((Val)(t_64));
if (J.Eq(k_47, (Val)(2d))) { _ = J.Set(p_65, N.y, ref S[106], Three.MathUtils.lerp(J.Y(J.Get(br_55, N.stoneEnd, ref S[103]), ref S[104]), J.Y(b_51, ref S[105]), Lib.Min(1d, ((t_64 - 0.4d) / 0.6d))));
}
Val m_66 = lv_32((Val)new Three.Mesh(J.Get(self, N.slabGeo, ref S[107]), J.Get(self, N.ghost, ref S[108])));
_ = J.M(J.M(J.Get(m_66, N.position, ref S[109]), N.copy, ref S[110], p_65), N.setY, ref S[111], (J.Yn(p_65, ref S[112]) - 0.15d));
_ = J.Set(J.Get(m_66, N.rotation, ref S[116]), N.y, ref S[117], Lib.Atan2(J.Xn(dir_49, ref S[114]), J.Zn(dir_49, ref S[115])));
_ = J.M(J.Get(br_55, N.slabs, ref S[118]), N.push, ref S[119], J.O(L5, m_66, p_65, J.O(L3, J.X(p_65, ref S[120]), J.Z(p_65, ref S[121]), 1.35d, J.Y(p_65, ref S[122]), (J.Yn(p_65, ref S[123]) - 0.4d), true), false));
} } }
if (J.Eq(k_47, (Val)(0d))) { { Val q_67 = J.M(J.M(J.M(a_50, N.clone, ref S[124]), N.addScaledVector, ref S[125], dir_49, (-3d)), N.add, ref S[126], J.M((Val)new Three.Vector3(J.Z(dir_49, ref S[127]), 0d, (-J.Xn(dir_49, ref S[128]))), N.multiplyScalar, ref S[129], 3.5d));
_ = J.Set(q_67, N.y, ref S[133], M_world.groundAt_132(J.Xn(q_67, ref S[130]), J.Zn(q_67, ref S[131]), (J.Gn(self, N.cy, ref S[132]) + 10d)));
_ = J.Set(br_55, N.lamps, ref S[134], J.A(mkLamp_34("n0", q_67, 1d)));
}
{ Arr t9 = (kept122 ??= J.It(J.A(0.3d, 0.7d))); for (int it9 = 0; it9 < t9.n; it9++) { Val t_68 = t9.a[it9];
{ Val p_69 = at_54(t_68);
Val q_70 = J.M(J.M(p_69, N.clone, ref S[135]), N.add, ref S[136], J.M((Val)new Three.Vector3((-J.Zn(dir_49, ref S[137])), 0d, J.X(dir_49, ref S[138])), N.multiplyScalar, ref S[139], 2.6d));
_ = pad_35(q_70, 1.8d);
_ = J.M(J.Get(br_55, N.lamps, ref S[140]), N.push, ref S[141], mkLamp_34(("n" + J.S(t_68)), q_70, 0.8d));
} } }
}
if (J.Eq(k_47, (Val)(2d))) { Val p_71 = at_54((Val)(0.7d));
Val q_72 = J.M(J.M(p_71, N.clone, ref S[142]), N.add, ref S[143], J.M((Val)new Three.Vector3(J.Z(dir_49, ref S[144]), 0d, (-J.Xn(dir_49, ref S[145]))), N.multiplyScalar, ref S[146], 3d));
_ = J.Set(q_72, N.y, ref S[148], J.Y(p_71, ref S[147]));
_ = pad_35(q_72, 1.6d);
_ = J.Set(br_55, N.lamps, ref S[149], J.A(mkLamp_34("e0", q_72, 0.8d)));
}
if (J.Eq(k_47, (Val)(1d))) { Val g_73 = lv_32((Val)new Three.Group());
Val lamp_74 = (Val)new Three.Mesh((Val)new Three.OctahedronGeometry(0.55d), (Val)new Three.MeshBasicMaterial(J.O(L6, 16773296d)));
_ = J.M(g_73, N.add, ref S[150], lamp_74);
_ = J.M(g_73, N.add, ref S[151], M_fx.glowSprite_24((Val)(16765056d), 5d, 0.85d));
Val cage_75 = (Val)new Three.Mesh((Val)new Three.CylinderGeometry(0.5d, 0.5d, 1.1d, 6d, 1d, true), (Val)new Three.MeshBasicMaterial(J.O(L7, 3816008d, true)));
_ = J.M(g_73, N.add, ref S[152], cage_75);
Val rail_76 = lv_32((Val)new Three.Mesh((Val)new Three.CylinderGeometry(0.06d, 0.06d, len_52, 4d), (Val)new Three.MeshBasicMaterial(J.O(L6, 6974080d))));
_ = J.M(J.M(J.Get(rail_76, N.position, ref S[153]), N.copy, ref S[154], J.M(J.M(a_50, N.clone, ref S[155]), N.lerp, ref S[156], b_51, 0.5d)), N.setY, ref S[157], (((J.Yn(a_50, ref S[158]) + J.Yn(b_51, ref S[159])) / 2d) + 4d));
_ = J.M(rail_76, N.lookAt, ref S[160], J.X(b_51, ref S[161]), (J.Yn(b_51, ref S[162]) + 4d), J.Z(b_51, ref S[163]));
_ = J.M(rail_76, N.rotateX, ref S[164], (Math.PI / 2d));
_ = J.Set(br_55, N.lantern, ref S[165], J.O(L8, g_73, 0.02d, 0.02d, true));
}
Val bp_57 = (Val)new Three.Vector3(J.Get(isl_48, N.cx, ref S[166]), 0d, J.Get(isl_48, N.cz, ref S[167]));
_ = J.Set(bp_57, N.y, ref S[171], M_world.groundAt_132(J.Xn(bp_57, ref S[168]), J.Zn(bp_57, ref S[169]), (J.Gn(isl_48, N.cy, ref S[170]) + 10d)));
_ = J.Set(br_55, N.beacon, ref S[172], mkLamp_34(("b" + J.S(k_47)), bp_57, 1.5d));
_ = J.Set(J.Get(br_55, N.beacon, ref S[174]), N.beaconOf, ref S[175], k_47);
_ = J.M(J.Get(self, N.bridges, ref S[176]), N.push, ref S[177], br_55);
return default(Val);
}));
_ = J.Set(self, N.heart, ref S[178], J.New((Val)M_entities.Heart_88, M_world.P_134((Val)("moon"), 0d, (-4d), 0d), s_28, 1d));
_ = J.M(J.Get(J.Get(J.Get(self, N.heart, ref S[179]), N.mat, ref S[180]), N.color, ref S[181]), N.setHex, ref S[182], 12110079d);
{ Val pl_77 = lv_32((Val)new Three.Mesh((Val)new Three.SphereGeometry(60d, 32d, 20d), (Val)new Three.MeshBasicMaterial(J.O(L6, 3828400d))));
_ = J.M(J.Get(pl_77, N.position, ref S[183]), N.set, ref S[184], (J.Xn(J.Get(self, N.C, ref S[185]), ref S[186]) + 220d), (J.Gn(self, N.cy, ref S[187]) + 120d), (J.Zn(J.Get(self, N.C, ref S[188]), ref S[189]) - 300d));
Val ring_78 = lv_32((Val)new Three.Mesh((Val)new Three.TorusGeometry(95d, 6d, 4d, 60d), (Val)new Three.MeshBasicMaterial(J.O(L9, 9085136d, true, 0.4d))));
_ = J.M(J.Get(ring_78, N.position, ref S[190]), N.copy, ref S[191], J.Get(pl_77, N.position, ref S[192]));
_ = J.M(J.Get(ring_78, N.rotation, ref S[193]), N.set, ref S[194], 1.2d, 0.3d, 0d);
}
{ Val cm_79 = (Val)new Three.MeshBasicMaterial(J.O(L0, 5921386d, true, 0.5d, false));
Val R_80 = mulberry_26(9d);
{ double i_81 = 0d;
for (; (i_81 < 14d); i_81++) { { double a_82 = (J.N(J.C(R_80)) * 6.283d);
double d_83 = (8d + (J.N(J.C(R_80)) * 30d));
Val p_84 = M_world.P_134((Val)("moon"), ((Lib.Cos(a_82) * d_83) / 1.6d), ((Lib.Sin(a_82) * d_83) / 1.6d), 0d);
Val m_85 = lv_32((Val)new Three.Mesh((Val)new Three.RingGeometry((1.2d + (J.N(J.C(R_80)) * 2d)), (2d + (J.N(J.C(R_80)) * 2.4d)), 18d), cm_79));
_ = J.Set(J.Get(m_85, N.rotation, ref S[196]), N.x, ref S[197], ((-Math.PI) / 2d));
_ = J.M(J.M(J.Get(m_85, N.position, ref S[198]), N.copy, ref S[199], p_84), N.setY, ref S[200], (J.Yn(p_84, ref S[201]) + 0.05d));
} } }
}
{ Val stoneM_87 = default(Val);
Val top_88 = default(Val);
Val Q_86 = J.Get(G_27, N.quests, ref S[202]);
stoneM_87 = M_shaders.patchLit_16((Val)new Three.MeshLambertMaterial(J.O(L2, 10132144d, true)));
top_88 = Val.Null;
_ = J.M(J.A(J.A(8d, 6d, 4.5d), J.A(12d, 2d, 9d), J.A(9d, (-3d), 13.5d)), N.forEach, ref S[203], J.F1((_9, p9_0) => { Val lx_89 = J.At(p9_0, 0d);
Val lz_90 = J.At(p9_0, 1d);
Val h_91 = J.At(p9_0, 2d);
Val q_92 = M_world.P_134((Val)("moon"), J.N(lx_89), J.N(lz_90), 0d);
_ = J.Set(q_92, N.y, ref S[205], J.Add(J.Y(q_92, ref S[204]), h_91));
Val m_93 = lv_32((Val)new Three.Mesh((Val)new Three.DodecahedronGeometry(1.5d, 0d), stoneM_87));
_ = J.M(J.M(J.Get(m_93, N.position, ref S[206]), N.copy, ref S[207], q_92), N.setY, ref S[208], (J.Yn(q_92, ref S[209]) - 0.7d));
_ = J.Set(J.Get(m_93, N.scale, ref S[211]), N.y, ref S[212], 0.55d);
_ = J.M(J.Get(G_27, N.platforms, ref S[213]), N.push, ref S[214], J.O(L3, J.X(q_92, ref S[215]), J.Z(q_92, ref S[216]), 1.5d, J.Y(q_92, ref S[217]), (J.Yn(q_92, ref S[218]) - 0.4d), true));
_ = (top_88 = q_92);
return default(Val);
}));
_ = J.SetK(J.Get(Q_86, N.blossoms, ref S[223]), "moon-float", J.New((Val)M_quests.Blossom_17, "moon-float", "moon", J.M(J.M(top_88, N.clone, ref S[220]), N.setY, ref S[221], (J.Yn(top_88, ref S[222]) + 1.3d)), s_28));
_ = J.M(J.Get(Q_86, N.summits, ref S[224]), N.push, ref S[225], J.New((Val)M_quests.Summit_26, "moon-float", top_88, 1.4d));
_ = J.Set(Q_86, N.all, ref S[227], Lib.Object_values(J.Get(Q_86, N.blossoms, ref S[226])));
}
Val foes_36 = J.M(J.A(J.A(12d, 14d, 1d), J.A((-14d), 10d, 1d), J.A(0d, (-22d), 1d), J.A(16d, (-12d), 0d), J.A((-16d), (-10d), 0d)), N.map, ref S[228], J.F1((_10, p10_0) => { Val x_94 = J.At(p10_0, 0d);
Val z_95 = J.At(p10_0, 1d);
Val k_96 = J.At(p10_0, 2d);
Val g_97 = (J.T(k_96) ? J.New((Val)M_entities.Gloomwing_78, M_world.P_134((Val)("moon"), J.N(x_94), J.N(z_95), 3d), s_28, "moon") : J.New((Val)M_entities.Gloomling_70, M_world.P_134((Val)("moon"), J.N(x_94), J.N(z_95), 0d), s_28, "moon"));
_ = J.Set(J.Get(J.Get(g_97, N.obj, ref S[231]), N.userData, ref S[232]), N.level, ref S[233], "moon");
return g_97;
}));
_ = J.MN(J.Get(G_27, N.gloomlings, ref S[234]), N.push, ref S[235], J.A0().AddAll(foes_36));
_ = J.Set(self, N.t, ref S[236], 0d);
return default(Val);
}
public static Val Moon_25_lights(Val self) { return J.Get(self, N.lamps, ref S[237]);
}
public static Val Moon_25_lamp(Val self, Val id_98, Val p_99, Val p12_2) { Val sc_100 = J.Def(p12_2) ? p12_2 : (Val)(1d);
Val b_101 = J.New((Val)M_entities.Brazier_49, id_98, p_99, J.Get(J.Get(self, N.G, ref S[238]), N.scene, ref S[239]));
_ = J.M(J.Get(J.Get(b_101, N.obj, ref S[240]), N.scale, ref S[241]), N.setScalar, ref S[242], sc_100);
_ = J.Set(J.Get(b_101, N.top, ref S[245]), N.y, ref S[246], (J.Yn(p_99, ref S[244]) + (2.6d * J.N(sc_100))));
_ = J.Set(J.Get(J.Get(b_101, N.obj, ref S[249]), N.userData, ref S[250]), N.level, ref S[251], "moon");
_ = J.Set(b_101, N.isle, ref S[252], "moon");
_ = J.Set(b_101, N.mid, ref S[253], id_98);
_ = J.M(J.Get(self, N.lamps, ref S[254]), N.push, ref S[255], b_101);
_ = J.M(J.Get(J.Get(self, N.G, ref S[256]), N.allLamps, ref S[257]), N.push, ref S[258], b_101);
return b_101;
}
public static Val Moon_25_pad(Val self, Val p_102, Val p13_1) { Val r_103 = J.Def(p13_1) ? p13_1 : (Val)(2.2d);
Val m_104 = (Val)new Three.Mesh((Val)new Three.CylinderGeometry(r_103, (J.N(r_103) * 0.6d), 1.4d, 9d), J.Get(self, N.padM, ref S[259]));
_ = J.Set(J.Get(m_104, N.userData, ref S[261]), N.level, ref S[262], "moon");
_ = J.M(J.Get(J.Get(self, N.G, ref S[263]), N.scene, ref S[264]), N.add, ref S[265], m_104);
_ = J.M(J.M(J.Get(m_104, N.position, ref S[266]), N.copy, ref S[267], p_102), N.setY, ref S[268], (J.Yn(p_102, ref S[269]) - 0.7d));
_ = J.M(J.Get(J.Get(self, N.G, ref S[270]), N.platforms, ref S[271]), N.push, ref S[272], J.O(L3, J.X(p_102, ref S[273]), J.Z(p_102, ref S[274]), r_103, J.Y(p_102, ref S[275]), (J.Yn(p_102, ref S[276]) - 1.4d), true));
_ = J.M(J.Get(self, N.pads, ref S[277]), N.push, ref S[278], m_104);
return m_104;
}
public static Val Moon_25_slabRun(Val self, Val points_105, Val yaw_106) { Val set_107 = J.O(L10, J.M(points_105, N.map, ref S[279], J.F2((_15, p_108, i_109) => { Val m_110 = (Val)new Three.Mesh(J.Get(self, N.slabGeo, ref S[280]), J.Get(self, N.ghost, ref S[281]));
_ = J.Set(J.Get(m_110, N.userData, ref S[283]), N.level, ref S[284], "moon");
_ = J.M(J.Get(J.Get(self, N.G, ref S[285]), N.scene, ref S[286]), N.add, ref S[287], m_110);
_ = J.M(J.M(J.Get(m_110, N.position, ref S[288]), N.copy, ref S[289], p_108), N.setY, ref S[290], (J.Yn(p_108, ref S[291]) - 0.15d));
_ = J.Set(J.Get(m_110, N.rotation, ref S[293]), N.y, ref S[294], (J.T(yaw_106) ? J.C(yaw_106, i_109) : (Val)(0d)));
return J.O(L5, m_110, p_108, J.O(L3, J.X(p_108, ref S[295]), J.Z(p_108, ref S[296]), 1.35d, J.Y(p_108, ref S[297]), (J.Yn(p_108, ref S[298]) - 0.4d), true), false);
})));
_ = J.M(J.Get(self, N.sets, ref S[299]), N.push, ref S[300], set_107);
return set_107;
}
public static Val Moon_25_restore(Val self) { Val M_111 = default(Val);
M_111 = J.Get(J.Get(J.Get(self, N.G, ref S[301]), N.state, ref S[302]), N.moon, ref S[303]);
{ Arr t20 = J.It(J.Get(self, N.lamps, ref S[304])); for (int it20 = 0; it20 < t20.n; it20++) { Val l_112 = t20.a[it20];
{ if (J.T(J.GetK(J.Get(M_111, N.lamps, ref S[305]), J.Get(l_112, N.mid, ref S[306])))) { _ = J.M(l_112, N.light, ref S[307], J.Get(self, N.G, ref S[308]), true);
}
} } }
_ = J.M(J.Get(self, N.bridges, ref S[309]), N.forEach, ref S[310], J.F2((_17, b_113, k_114) => { if (J.T(J.GetK(J.Get(M_111, N.beacons, ref S[311]), k_114))) { _ = J.M(J.Get(b_113, N.beacon, ref S[312]), N.light, ref S[313], J.Get(self, N.G, ref S[314]), true);
}
return default(Val);
}));
_ = J.M(J.Get(self, N.heart, ref S[315]), N.setProgress, ref S[316], J.Len(J.M(J.Get(M_111, N.beacons, ref S[317]), N.filter, ref S[318], Lib.g_Boolean)));
return default(Val);
}
public static Val Moon_25_kindle(Val self, Val l_115) { Val G_116 = J.Get(self, N.G, ref S[319]);
_ = J.M(l_115, N.light, ref S[320], G_116, true);
_ = J.Set(l_115, N.grow, ref S[321], 0d);
_ = M_audio.sfx_20((Val)("brazier"), 1d);
_ = M_fx.burst_22(J.Get(l_115, N.top, ref S[322]), J.O(L11, 40d, 16756832d, 7d, 1d, 0.5d, 3d));
_ = J.SetK(J.Get(J.Get(J.Get(G_116, N.state, ref S[327]), N.moon, ref S[328]), N.lamps, ref S[329]), J.Get(l_115, N.mid, ref S[326]), 1d);
if (!J.Eq(J.Get(l_115, N.beaconOf, ref S[330]), default(Val))) { Val M_117 = J.Get(J.Get(G_116, N.state, ref S[331]), N.moon, ref S[332]);
_ = J.SetK(J.Get(M_117, N.beacons, ref S[335]), J.Get(l_115, N.beaconOf, ref S[334]), 1d);
double n_118 = J.Len(J.M(J.Get(M_117, N.beacons, ref S[336]), N.filter, ref S[337], Lib.g_Boolean));
_ = J.M(J.Get(self, N.heart, ref S[338]), N.setProgress, ref S[339], n_118);
_ = M_audio.sfx_20((Val)("heart"), 1d);
_ = M_input.rumble_8(0.7d, 0.6d, 300d);
if ((n_118 < 3d)) { _ = J.M(J.Get(G_116, N.ui, ref S[340]), N.banner, ref S[341], "a moon beacon burns", string.Concat(J.S(n_118), " of 3"), "The night draws back a little");
_ = J.M(J.Get(G_116, N.ui, ref S[342]), N.objective, ref S[343], string.Concat("Light the three moon beacons &nbsp; ", J.S(n_118), " / 3"), 9d);
} else { _ = J.M(J.Get(G_116, N.ui, ref S[344]), N.banner, ref S[345], "all three burn", "The Moon Heart stirs", "Go back to the heart");
_ = J.M(J.Get(G_116, N.ui, ref S[346]), N.objective, ref S[347], "Wake the Moon Heart", 14d);
}
}
_ = J.M(G_116, N.save, ref S[348]);
return default(Val);
}
public static Val Moon_25_litAt(Val self, Val p_119) { { Arr t23 = J.It(J.Get(self, N.lamps, ref S[349])); for (int it23 = 0; it23 < t23.n; it23++) { Val l_121 = t23.a[it23];
{ if (((J.T(J.Get(l_121, N.lit, ref S[350])) && (Lib.Hypot((J.Xn(p_119, ref S[358]) - J.Xn(J.Get(l_121, N.pos, ref S[359]), ref S[360])), (J.Zn(p_119, ref S[361]) - J.Zn(J.Get(l_121, N.pos, ref S[362]), ref S[363]))) < (LIGHT_R_21 * Lib.Min(1d, (0.35d + (J.N(J.Get(l_121, N.grow, ref S[364])) * 1.3d)))))) && (Math.Abs((J.Yn(p_119, ref S[368]) - J.Yn(J.Get(l_121, N.pos, ref S[369]), ref S[370]))) < 9d))) { return (Val)(true);
}
} } }
{ Arr t24 = J.It((Val)J.A0().AddAll(J.Get(self, N.bridges, ref S[371])).AddAll(J.Get(self, N.sets, ref S[372]))); for (int it24 = 0; it24 < t24.n; it24++) { Val b_122 = t24.a[it24];
{ if ((J.T(J.Get(b_122, N.lantern, ref S[373])) && J.T(J.Get(J.Get(b_122, N.lantern, ref S[374]), N.lit, ref S[375])))) { Val q_123 = J.Get(J.Get(J.Get(b_122, N.lantern, ref S[376]), N.g, ref S[377]), N.position, ref S[378]);
if (((Lib.Hypot((J.Xn(p_119, ref S[383]) - J.Xn(q_123, ref S[384])), (J.Zn(p_119, ref S[385]) - J.Zn(q_123, ref S[386]))) < LANTERN_R_22) && (Math.Abs((J.Yn(p_119, ref S[389]) - J.Yn(q_123, ref S[390]))) < 9d))) { return (Val)(true);
}
}
} } }
Val pl_120 = J.Get(J.Get(J.Get(self, N.G, ref S[391]), N.player, ref S[392]), N.pos, ref S[393]);
if (((J.T((J.NN(out Val t25, J.Get(J.Get(J.Get(self, N.G, ref S[394]), N.state, ref S[395]), N.well, ref S[396])) ? J.Get(t25, N.done, ref S[397]) : default(Val))) && (Lib.Hypot((J.Xn(p_119, ref S[402]) - J.Xn(pl_120, ref S[403])), (J.Zn(p_119, ref S[404]) - J.Zn(pl_120, ref S[405]))) < 5.5d)) && (Math.Abs((J.Yn(p_119, ref S[408]) - J.Yn(pl_120, ref S[409]))) < 4d))) { return (Val)(true);
}
return (Val)(false);
}
public static Val Moon_25_fireAt(Val self, Val pos_124, Val r_125) { if (!J.Eq(J.Get(J.Get(self, N.G, ref S[410]), N.level, ref S[411]), (Val)("moon"))) { return (Val)(false);
}
bool hit_126 = false;
{ Arr t26 = J.It(J.Get(self, N.lamps, ref S[412])); for (int it26 = 0; it26 < t26.n; it26++) { Val l_127 = t26.a[it26];
{ if ((!J.T(J.Get(l_127, N.lit, ref S[413])) && (J.N(J.M(J.Get(l_127, N.top, ref S[416]), N.distanceTo, ref S[417], pos_124)) < J.N(J.Add(r_125, (Val)(1.6d)))))) { _ = J.M(self, N.kindle, ref S[418], l_127);
_ = (hit_126 = true);
}
} } }
return (Val)(hit_126);
}
public static Val Moon_25_waterAt(Val self) { return (Val)(false);
}
public static Val Moon_25_gust(Val self, Val pl_128, Val f_129) { if (!J.Eq(J.Get(J.Get(self, N.G, ref S[419]), N.level, ref S[420]), (Val)("moon"))) { return default(Val);
}
{ Arr t27 = J.It((Val)J.A0().AddAll(J.Get(self, N.bridges, ref S[421])).AddAll(J.Get(self, N.sets, ref S[422]))); for (int it27 = 0; it27 < t27.n; it27++) { Val b_130 = t27.a[it27];
{ Val L_131 = J.Get(b_130, N.lantern, ref S[423]);
if (!J.T(L_131)) { continue;
}
Val q_132 = J.Get(J.Get(L_131, N.g, ref S[424]), N.position, ref S[425]);
double dx_133 = (J.Xn(q_132, ref S[426]) - J.Xn(J.Get(pl_128, N.pos, ref S[427]), ref S[428]));
double dz_134 = (J.Zn(q_132, ref S[429]) - J.Zn(J.Get(pl_128, N.pos, ref S[430]), ref S[431]));
double d_135 = Lib.Hypot(dx_133, dz_134);
if ((((d_135 > 12d) || (Math.Abs(((J.Yn(q_132, ref S[435]) - 4d) - J.Yn(J.Get(pl_128, N.pos, ref S[436]), ref S[437]))) > 8d)) || ((((dx_133 * J.Xn(f_129, ref S[440])) + (dz_134 * J.Zn(f_129, ref S[441]))) / d_135) < 0.5d))) { continue;
}
double sign_136 = (J.T(out double t28, Lib.Sign(((J.Xn(f_129, ref S[442]) * J.Xn(J.Get(b_130, N.dir, ref S[443]), ref S[444])) + (J.Zn(f_129, ref S[445]) * J.Zn(J.Get(b_130, N.dir, ref S[446]), ref S[447]))))) ? t28 : 1d);
_ = J.Set(L_131, N.want, ref S[450], Lib.Max(0.02d, Lib.Min(0.98d, J.N(J.Add(J.Get(L_131, N.want, ref S[448]), (Val)(((sign_136 * 6d) / J.Gn(b_130, N.len, ref S[449]))))))));
_ = M_audio.sfx_20((Val)("windmill"), 1d);
} } }
return default(Val);
}
public static Val Moon_25_targets(Val self, Val consider_137, Val wantFire_138) { if ((!J.Eq(J.Get(J.Get(self, N.G, ref S[451]), N.level, ref S[452]), (Val)("moon")) || !J.T(wantFire_138))) { return default(Val);
}
{ Arr t29 = J.It(J.Get(self, N.lamps, ref S[453])); for (int it29 = 0; it29 < t29.n; it29++) { Val l_139 = t29.a[it29];
{ if (!J.T(J.Get(l_139, N.lit, ref S[454]))) { _ = J.C(consider_137, J.Get(l_139, N.top, ref S[455]), (!J.Eq(J.Get(l_139, N.beaconOf, ref S[456]), default(Val)) ? 0.1d : 0.2d));
}
} } }
return default(Val);
}
public static Val Moon_25_solidHit(Val self) { return (Val)(false);
}
public static Val Moon_25_interact(Val self) { return Val.Null;
}
public static Val Moon_25_update(Val self, Val dt_140) { Val G_141 = J.Get(self, N.G, ref S[457]);
_ = J.Set(self, N.t, ref S[459], J.Add(J.Get(self, N.t, ref S[458]), dt_140));
_ = J.Set(G_141, N.gravK, ref S[463], (J.Eq(J.Get(G_141, N.level, ref S[460]), (Val)("moon")) ? MOON_GRAV_24 : (J.T((J.NN(out Val t30, J.Get(G_141, N.charms, ref S[461])) ? J.M(t30, N.on, ref S[462], "moon") : default(Val))) ? 0.82d : 1d)));
if (!J.Eq(J.Get(G_141, N.level, ref S[464]), (Val)("moon"))) { return default(Val);
}
{ Arr t31 = J.It(J.Get(self, N.lamps, ref S[465])); for (int it31 = 0; it31 < t31.n; it31++) { Val l_142 = t31.a[it31];
{ _ = J.M(l_142, N.update, ref S[466], dt_140, G_141);
} } }
{ Arr t32 = J.It((Val)J.A0().AddAll(J.Get(self, N.bridges, ref S[467])).AddAll(J.Get(self, N.sets, ref S[468]))); for (int it32 = 0; it32 < t32.n; it32++) { Val b_143 = t32.a[it32];
{ if (J.T(J.Get(b_143, N.lantern, ref S[469]))) { Val L_144 = J.Get(b_143, N.lantern, ref S[470]);
_ = J.Set(L_144, N.t, ref S[474], J.Add(J.Get(L_144, N.t, ref S[471]), (Val)(((J.N(J.Get(L_144, N.want, ref S[472])) - J.N(J.Get(L_144, N.t, ref S[473]))) * Lib.Min(1d, (J.N(dt_140) * 1.6d))))));
Val p_145 = J.M(J.M(J.Get(b_143, N.a, ref S[475]), N.clone, ref S[476]), N.lerp, ref S[477], J.Get(b_143, N.b, ref S[478]), J.Get(L_144, N.t, ref S[479]));
_ = J.M(J.Get(J.Get(L_144, N.g, ref S[480]), N.position, ref S[481]), N.set, ref S[482], J.X(p_145, ref S[483]), ((J.Yn(p_145, ref S[484]) + 4d) + (Lib.Sin((J.N(J.Get(self, N.t, ref S[485])) * 2d)) * 0.15d)), J.Z(p_145, ref S[486]));
_ = J.Set(J.Tmp(out Val t33, J.Get(J.Get(L_144, N.g, ref S[487]), N.rotation, ref S[488])), N.y, ref S[490], J.Add(J.Y(t33, ref S[489]), dt_140));
}
{ Arr t34 = J.It(J.Get(b_143, N.slabs, ref S[491])); for (int it34 = 0; it34 < t34.n; it34++) { Val sl_146 = t34.a[it34];
{ Val on_147 = J.M(self, N.litAt, ref S[492], J.Get(sl_146, N.p, ref S[493]));
if (!J.Eq(on_147, J.Get(sl_146, N.on, ref S[494]))) { _ = J.Set(sl_146, N.on, ref S[495], on_147);
_ = J.Set(J.Get(sl_146, N.m, ref S[499]), N.material, ref S[500], (J.T(on_147) ? J.Get(self, N.solidM, ref S[497]) : J.Get(self, N.ghost, ref S[498])));
double i_148 = J.N(J.M(J.Get(G_141, N.platforms, ref S[501]), N.indexOf, ref S[502], J.Get(sl_146, N.plat, ref S[503])));
if ((J.T(on_147) && (i_148 < 0d))) { _ = J.M(J.Get(G_141, N.platforms, ref S[504]), N.push, ref S[505], J.Get(sl_146, N.plat, ref S[506]));
}
if ((!J.T(on_147) && (i_148 >= 0d))) { _ = J.M(J.Get(G_141, N.platforms, ref S[507]), N.splice, ref S[508], i_148, 1d);
}
}
} } }
} } }
if ((Lib.Random() < (J.N(dt_140) * 3d))) { _ = M_fx.spawn_19(J.M(v3_20, N.set, ref S[509], (J.Xn(J.Get(J.Get(G_141, N.player, ref S[510]), N.pos, ref S[511]), ref S[512]) + ((Lib.Random() - 0.5d) * 24d)), (J.Yn(J.Get(J.Get(G_141, N.player, ref S[513]), N.pos, ref S[514]), ref S[515]) + (Lib.Random() * 3d)), (J.Zn(J.Get(J.Get(G_141, N.player, ref S[516]), N.pos, ref S[517]), ref S[518]) + ((Lib.Random() - 0.5d) * 24d))), J.O(L12, 0d, 0.3d, 0d), J.O(L13, 13162751d, 3d, 0.2d, 0.2d));
}
return default(Val);
}
public static Val mulberry_26(double seed_149) { double a_150 = default(double);
a_150 = (double)((uint)J.I(seed_149) >> (J.I(0d) & 31));
return J.F0((_28) => { _ = (a_150 = (double)(J.I((a_150 + 1831565813d)) | J.I(0d)));
double t_151 = Lib.Imul((double)(J.I(a_150) ^ J.I((double)((uint)J.I(a_150) >> (J.I(15d) & 31)))), (double)(J.I(1d) | J.I(a_150)));
_ = (t_151 = (double)(J.I((t_151 + Lib.Imul((double)(J.I(t_151) ^ J.I((double)((uint)J.I(t_151) >> (J.I(7d) & 31)))), (double)(J.I(61d) | J.I(t_151))))) ^ J.I(t_151)));
return (Val)(((double)((uint)J.I((double)(J.I(t_151) ^ J.I((double)((uint)J.I(t_151) >> (J.I(14d) & 31))))) >> (J.I(0d) & 31)) / 4294967296d));
});
}
}
}
