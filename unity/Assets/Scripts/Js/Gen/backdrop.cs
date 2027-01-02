// Written by unity/tools/translate from src/backdrop.js. Do not edit: change the browser game and run the tool again.
#pragma warning disable
using System;
using Unity.IL2CPP.CompilerServices;

namespace Wisp.Js {
[Il2CppSetOption(Option.NullChecks, false), Il2CppSetOption(Option.ArrayBoundsChecks, false)]
public static class M_backdrop {
static readonly Site[] S = new Site[522];
static readonly Lit L0 = new Lit(N.transparent, N.blending, N.blendSrc, N.blendDst, N.depthWrite, N.fog);
static readonly Lit L1 = new Lit(N.map, N.transparent, N.blending, N.depthWrite, N.fog);
static readonly Lit L2 = new Lit(N.color, N.side, N.depthWrite, N.fog);
static readonly Lit L3 = new Lit(N.q, N.m, N.a);
static readonly Lit L4 = new Lit(N.color, N.emissive, N.fog, N.depthWrite);
static readonly Lit L5 = new Lit(N.map, N.color, N.transparent, N.blending, N.depthWrite, N.fog);
static readonly Lit L6 = new Lit(N.w, N.g, N.ball, N.mat, N.halo, N.ring, N.elev, N.hall);
static readonly Lit L7 = new Lit(N.vertexColors, N.fog);
public static Val FINE_11;
public static double D_12;
public static double ELEV_13;
public static Val tmp_14;
public static Val cA_15;
public static Val cB_16;
public static readonly Cls Backdrop_19 = new Cls("Backdrop");
internal static bool begun;
// As before the first start: nothing of the last one is held on to.
public static void Again() { begun = false; FINE_11 = default(Val); D_12 = default(double); ELEV_13 = default(double); tmp_14 = default(Val); cA_15 = default(Val); cB_16 = default(Val); }
public static void Init() { if (begun) return; begun = true;
M_road.Init();
M_world.Init();
M_voyage.Init();
M_keepsakes.Init();
M_atlas.Init();
Main();
}
static Val Main() { Val self = default(Val);
FINE_11 = (Val)(1d);
D_12 = 900d;
ELEV_13 = 0.33d;
tmp_14 = (Val)new Three.Vector3();
cA_15 = (Val)new Three.Color();
cB_16 = (Val)new Three.Color();
Backdrop_19.Setup(default(Val));
Backdrop_19.ctor = (Fn)J.F4(Backdrop_19_ctor).o;
Backdrop_19.Method(N.update, J.F1(Backdrop_19_update));
return default(Val);
}
public static Val Backdrop_19_ctor(Val self, Val G_37, Val scene_38, Val sky_39, Val sunDir_40) { Val glowTex_44 = default(Val);
_ = (FINE_11 = J.At(J.A(0.45d, 0.65d, 1d), (J.NN(out Val t1, J.Get(G_37, N.quality, ref S[0])) ? J.N(t1) : 1d)));
_ = J.Set(self, N.G, ref S[1], G_37);
_ = J.Set(self, N.sky, ref S[2], sky_39);
_ = J.Set(self, N.t, ref S[3], 0d);
Val h_41 = J.M((Val)new Three.Vector2(J.X(sunDir_40, ref S[4]), J.Z(sunDir_40, ref S[5])), N.normalize, ref S[6]);
_ = J.Set(self, N.azSun, ref S[9], Lib.Atan2(J.Yn(h_41, ref S[7]), J.Xn(h_41, ref S[8])));
_ = J.Set(self, N.dir, ref S[12], (Val)new Three.Vector3((Lib.Cos(J.Gn(self, N.azSun, ref S[10])) * Lib.Cos(ELEV_13)), Lib.Sin(ELEV_13), (Lib.Sin(J.Gn(self, N.azSun, ref S[11])) * Lib.Cos(ELEV_13))));
_ = J.M(J.Get(J.Get(J.Get(J.Get(sky_39, N.material, ref S[13]), N.uniforms, ref S[14]), N.uSun, ref S[15]), N.value, ref S[16]), N.copy, ref S[17], J.Get(self, N.dir, ref S[18]));
Val early_42(Val m_47, double ro_48) { _ = J.Set(m_47, N.renderOrder, ref S[19], ro_48);
_ = J.Set(m_47, N.frustumCulled, ref S[20], false);
_ = J.Set(J.Get(m_47, N.userData, ref S[22]), N.global, ref S[23], true);
_ = J.M(scene_38, N.add, ref S[24], m_47);
return m_47;
}
Val blendOver_43 = J.O(L0, false, Three.CustomBlending, Three.SrcAlphaFactor, Three.OneMinusSrcAlphaFactor, false, false);
_ = J.Set(self, N.corona, ref S[25], early_42((Val)new Three.Mesh((Val)new Three.PlaneGeometry(1d, 1d), (Val)new Three.MeshBasicMaterial(J.O(L1, radial_17(J.A(J.A(0d, "rgba(255,255,255,1)"), J.A(0.25d, "rgba(255,255,255,0.45)"), J.A(0.6d, "rgba(255,255,255,0.12)"), J.A(1d, "rgba(255,255,255,0)")), 128d), false, Three.AdditiveBlending, false, false))), (-9d)));
_ = J.Set(self, N.disc, ref S[26], early_42((Val)new Three.Mesh((Val)new Three.PlaneGeometry(1d, 1d), (Val)new Three.MeshBasicMaterial((Val)J.O0().Put(N.map, radial_17(J.A(J.A(0d, "rgba(255,255,255,1)"), J.A(0.62d, "rgba(235,235,235,1)"), J.A(0.8d, "rgba(200,200,200,1)"), J.A(0.86d, "rgba(255,255,255,0)"), J.A(1d, "rgba(255,255,255,0)")), 128d)).Spread(blendOver_43))), (-8d)));
_ = J.Set(self, N.gloam, ref S[27], early_42((Val)new Three.Mesh((Val)new Three.PlaneGeometry(1d, 1d), (Val)new Three.MeshBasicMaterial((Val)J.O0().Put(N.map, radial_17(J.A(J.A(0d, "rgba(255,255,255,1)"), J.A(0.7d, "rgba(255,255,255,0.97)"), J.A(0.92d, "rgba(255,255,255,0.5)"), J.A(1d, "rgba(255,255,255,0)")), 128d)).Put(N.color, 2233904d).Spread(blendOver_43))), (-7.9d)));
_ = J.Set(self, N.wedges, ref S[34], J.M(M_road.PIECES_20, N.map, ref S[28], J.F2((_3, q_49, i_50) => { double N_51 = J.Len(M_road.PIECES_20);
double a0_52 = ((J.N(J.Add(i_50, (Val)(0.08d))) / N_51) * 6.28318d);
double a1_53 = ((J.N(J.Add(i_50, (Val)(0.92d))) / N_51) * 6.28318d);
double r_54 = 0.44d;
Val geo_55 = (Val)new Three.BufferGeometry();
Val pos_56 = J.A();
Val pt_57(double a_61, double k_62) => J.A((Lib.Cos(a_61) * k_62), (Lib.Sin(a_61) * k_62), 0d);
double am_58 = ((a0_52 + a1_53) / 2d);
double rim_59 = (r_54 * (0.97d + (0.05d * Lib.Sin((J.N(i_50) * 5.3d)))));
_ = J.MN(pos_56, N.push, ref S[29], J.A0().AddAll(pt_57(am_58, (0.05d + (0.03d * Lib.Sin((J.N(i_50) * 7.1d)))))).AddAll(pt_57(a0_52, r_54)).AddAll(pt_57(am_58, rim_59)).AddAll(pt_57(am_58, (0.05d + (0.03d * Lib.Sin((J.N(i_50) * 7.1d)))))).AddAll(pt_57(am_58, rim_59)).AddAll(pt_57(a1_53, r_54)));
_ = J.M(geo_55, N.setAttribute, ref S[30], "position", (Val)new Three.BufferAttribute(Lib.New_Float32Array(pos_56), 3d));
Val m_60 = early_42((Val)new Three.Mesh(geo_55, (Val)new Three.MeshBasicMaterial(J.O(L2, 16767370d, Three.DoubleSide, false, false))), (-7.8d));
_ = J.Set(J.Get(m_60, N.userData, ref S[32]), N.crisp, ref S[33], true);
return J.O(L3, q_49, m_60, am_58);
})));
_ = J.Set(self, N.mapPos, ref S[41], J.F1((_5, id_63) => { if (J.Eq(id_63, (Val)("sun"))) { return (Val)new Three.Vector2(0d, 0d);
}
Val w_64 = J.M(M_voyage.WORLDS_17, N.find, ref S[35], J.F1((_6, x_65) => (Val)(J.Eq(J.Get(x_65, N.id, ref S[36]), id_63))));
return (Val)new Three.Vector2((Lib.Cos(J.N(J.Get(w_64, N.a, ref S[37]))) * J.Gn(w_64, N.r, ref S[38])), (Lib.Sin(J.N(J.Get(w_64, N.a, ref S[39]))) * J.Gn(w_64, N.r, ref S[40])));
}));
glowTex_44 = radial_17(J.A(J.A(0d, "rgba(255,255,255,0.8)"), J.A(0.35d, "rgba(255,255,255,0.25)"), J.A(1d, "rgba(255,255,255,0)")), 128d);
_ = J.Set(self, N.planets, ref S[64], J.M(M_voyage.WORLDS_17, N.map, ref S[42], J.F2((_7, w_66, i_67) => { Val g_68 = (Val)new Three.Group();
_ = J.Set(J.Get(g_68, N.userData, ref S[44]), N.global, ref S[45], true);
_ = J.M(scene_38, N.add, ref S[46], g_68);
Val mat_69 = (Val)new Three.MeshLambertMaterial(J.O(L4, J.Get(w_66, N.col, ref S[47]), 0d, false, false));
Val ball_70 = (Val)new Three.Mesh((Val)new Three.SphereGeometry(1d, 24d, 16d), mat_69);
_ = J.Set(ball_70, N.renderOrder, ref S[48], (-7d));
_ = J.Set(ball_70, N.frustumCulled, ref S[49], false);
_ = J.M(g_68, N.add, ref S[50], ball_70);
Val halo_71 = (Val)new Three.Mesh((Val)new Three.PlaneGeometry(1d, 1d), (Val)new Three.MeshBasicMaterial(J.O(L5, glowTex_44, J.Get(w_66, N.col, ref S[51]), false, Three.AdditiveBlending, false, false)));
_ = J.Set(halo_71, N.renderOrder, ref S[52], (-8d));
_ = J.Set(halo_71, N.frustumCulled, ref S[53], false);
_ = J.M(g_68, N.add, ref S[54], halo_71);
Val ring_72 = (Val)new Three.Mesh((Val)new Three.RingGeometry(1.5d, 1.9d, 48d), (Val)new Three.MeshBasicMaterial(J.O(L2, 16769184d, Three.DoubleSide, false, false)));
_ = J.Set(ring_72, N.renderOrder, ref S[55], (-6d));
_ = J.Set(ring_72, N.frustumCulled, ref S[56], false);
_ = J.Set(J.Get(ring_72, N.rotation, ref S[58]), N.x, ref S[59], (1.2d + ((J.N(i_67) % 3d) * 0.15d)));
_ = J.M(g_68, N.add, ref S[60], ring_72);
return J.O(L6, w_66, g_68, ball_70, mat_69, halo_71, ring_72, (0.12d + (0.2d * J.N(J.C(rng_18((Val)((31d + (J.N(i_67) * 17d)))))))), J.M(M_keepsakes.WORLDS_11, N.find, ref S[61], J.F1((_8, x_73) => (Val)(J.Eq(J.Get(x_73, N.id, ref S[62]), J.Get(w_66, N.id, ref S[63]))))));
})));
Val groups_45 = (Val)J.O0();
{ Arr t6 = J.It(M_world.ISLANDS_128); for (int it6 = 0; it6 < t6.n; it6++) { Val isl_74 = t6.a[it6];
{ Val wid_75 = J.C(M_atlas.worldOfLevel_16, M_world.LEVEL_OF_133(J.Get(isl_74, N.id, ref S[65])));
_ = J.M((J.NN(out Val t7, J.GetK(groups_45, wid_75)) ? t7 : (Val)J.SetK(groups_45, wid_75, J.A())), N.push, ref S[66], isl_74);
} } }
_ = J.Set(self, N.make, ref S[67], (Val)J.O0());
_ = J.Set(self, N.ring, ref S[68], J.A());
double seed_46 = 7d;
{ Arr t8 = J.It(Lib.Object_entries(groups_45)); for (int it8 = 0; it8 < t8.n; it8++) { Val wid_76 = J.At(t8.a[it8], 0d);
Val isls_77 = J.At(t8.a[it8], 1d);
{ Val C_83 = default(Val);
double inner_85 = default(double);
double outer_86 = default(double);
double x0_78 = 1000000000d;
double x1_79 = (-1000000000d);
double z0_80 = 1000000000d;
double z1_81 = (-1000000000d);
double y_82 = 0d;
{ Arr t9 = J.It(isls_77); for (int it9 = 0; it9 < t9.n; it9++) { Val i_87 = t9.a[it9];
{ _ = (x0_78 = Lib.Min(x0_78, J.Gn(i_87, N.cx, ref S[69])));
_ = (x1_79 = Lib.Max(x1_79, J.Gn(i_87, N.cx, ref S[70])));
_ = (z0_80 = Lib.Min(z0_80, J.N(J.Get(i_87, N.cz, ref S[71]))));
_ = (z1_81 = Lib.Max(z1_81, J.N(J.Get(i_87, N.cz, ref S[72]))));
_ = (y_82 += J.Gn(i_87, N.cy, ref S[73]));
} } }
C_83 = (Val)new Three.Vector3(((x0_78 + x1_79) / 2d), (y_82 / J.Len(isls_77)), ((z0_80 + z1_81) / 2d));
double ext_84 = 0d;
{ Arr t10 = J.It(isls_77); for (int it10 = 0; it10 < t10.n; it10++) { Val i_88 = t10.a[it10];
{ _ = (ext_84 = Lib.Max(ext_84, (Lib.Hypot((J.Gn(i_88, N.cx, ref S[74]) - J.Xn(C_83, ref S[75])), (J.N(J.Get(i_88, N.cz, ref S[76])) - J.Zn(C_83, ref S[77]))) + (J.N(J.Get(i_88, N.R, ref S[78])) * J.N((J.T(out Val t11, J.Get(i_88, N.S, ref S[79])) ? t11 : (Val)(1d)))))));
} } }
inner_85 = (ext_84 + 240d);
outer_86 = Lib.Min((inner_85 + 320d), (1420d - ext_84));
_ = J.SetK(J.Get(self, N.make, ref S[121]), wid_76, J.C(J.F1((_9, sd_89) => J.F0((_10) => { Val layer_90(double k_91, double n_92, double r0_93, double r1_94, double s0_95, double s1_96, Val seed_97) { Val R_98 = rng_18(seed_97);
Val parts_99 = J.A();
{ double j_107 = 0d;
for (; (j_107 < n_92); j_107++) { { double a_108 = ((((j_107 + (J.N(J.C(R_98)) * 0.7d)) / n_92) * Math.PI) * 2d);
double d_109 = (r0_93 + (J.N(J.C(R_98)) * (r1_94 - r0_93)));
double sc_110 = (s0_95 + (J.N(J.C(R_98)) * (s1_96 - s0_95)));
_ = shape_27(wid_76, parts_99, (J.Xn(C_83, ref S[81]) + (Lib.Cos(a_108) * d_109)), ((J.Yn(C_83, ref S[82]) - 20d) + (J.N(J.C(R_98)) * 50d)), (J.Zn(C_83, ref S[83]) + (Lib.Sin(a_108) * d_109)), sc_110, R_98);
} } }
Val geo_100 = Three.mergeGeometries(parts_99, false);
_ = J.M(parts_99, N.forEach, ref S[84], J.F1((_12, p_111) => J.M(p_111, N.dispose, ref S[85])));
Val nrm_101 = J.Get(J.Get(geo_100, N.attributes, ref S[86]), N.normal, ref S[87]);
Val pos_102 = J.Get(J.Get(geo_100, N.attributes, ref S[88]), N.position, ref S[89]);
Val own_103 = J.Get(J.Get(geo_100, N.attributes, ref S[90]), N.aFar, ref S[91]);
Val col_104 = Lib.New_Float32Array((J.N(J.Get(pos_102, N.count, ref S[92])) * 3d));
Val L_105 = J.M((Val)new Three.Vector3(J.X(J.Get(self, N.dir, ref S[93]), ref S[94]), 0.75d, J.Z(J.Get(self, N.dir, ref S[95]), ref S[96])), N.normalize, ref S[97]);
{ double v_112 = 0d;
for (; (v_112 < J.N(J.Get(pos_102, N.count, ref S[99]))); v_112++) { { double lit_113 = (((J.N(J.M(nrm_101, N.getX, ref S[100], v_112)) * J.Xn(L_105, ref S[101])) + (J.N(J.M(nrm_101, N.getY, ref S[102], v_112)) * J.Yn(L_105, ref S[103]))) + (J.N(J.M(nrm_101, N.getZ, ref S[104], v_112)) * J.Zn(L_105, ref S[105])));
double up_114 = Lib.Max(0d, J.N(J.M(nrm_101, N.getY, ref S[106], v_112)));
double c_115 = (((0.8d + (0.3d * lit_113)) + (0.1d * up_114)) * J.N(J.M(own_103, N.getY, ref S[107], v_112)));
double haze_116 = (Math.Pow(Lib.Min(1d, Lib.Max(0d, J.N(J.M(own_103, N.getX, ref S[108], v_112)))), 1.3d) * ((J.N(J.M(own_103, N.getX, ref S[110], v_112)) > 0.8d) ? 1d : 0.9d));
double q_117 = (c_115 + (((1d / k_91) - c_115) * haze_116));
_ = J.SetK(col_104, (v_112 * 3d), (q_117 * (1d + (0.05d * lit_113))));
_ = J.SetK(col_104, ((v_112 * 3d) + 1d), q_117);
_ = J.SetK(col_104, ((v_112 * 3d) + 2d), (q_117 * (1d - (0.05d * lit_113))));
} } }
_ = J.M(geo_100, N.setAttribute, ref S[111], "color", (Val)new Three.BufferAttribute(col_104, 3d));
_ = J.M(geo_100, N.deleteAttribute, ref S[112], "aFar");
Val m_106 = (Val)new Three.Mesh(geo_100, (Val)new Three.MeshBasicMaterial(J.O(L7, true, false)));
_ = J.Set(J.Get(m_106, N.userData, ref S[114]), N.global, ref S[115], true);
_ = J.Set(m_106, N.frustumCulled, ref S[116], false);
_ = J.Set(J.Get(m_106, N.userData, ref S[118]), N.k, ref S[119], k_91);
_ = J.M(scene_38, N.add, ref S[120], m_106);
return m_106;
}
return J.A(layer_90(0.6d, 9d, inner_85, (inner_85 + ((outer_86 - inner_85) * 0.4d)), 22d, 42d, J.Add(sd_89, (Val)(101d))), layer_90(0.8d, 12d, (inner_85 + ((outer_86 - inner_85) * 0.55d)), outer_86, 34d, 70d, J.Add(sd_89, (Val)(202d))));
})), seed_46));
_ = (seed_46 += 202d);
} } }
_ = J.Set(self, N.world, ref S[122], Val.Null);
return default(Val);
}
public static Val Backdrop_19_update(Val self, Val dt_118) { Val wid_122 = default(Val);
Val G_119 = J.Get(self, N.G, ref S[123]);
Val s_120 = J.Get(G_119, N.state, ref S[124]);
Val cam_121 = J.Get(G_119, N.camera, ref S[125]);
if (!J.T(cam_121)) { return default(Val);
}
_ = J.Set(self, N.t, ref S[127], J.Add(J.Get(self, N.t, ref S[126]), dt_118));
wid_122 = J.C(M_atlas.worldOfLevel_16, J.Get(G_119, N.level, ref S[128]));
if (!J.Eq(wid_122, J.Get(self, N.world, ref S[129]))) { { Arr t15 = J.It(J.Get(self, N.ring, ref S[130])); for (int it15 = 0; it15 < t15.n; it15++) { Val m_134 = t15.a[it15];
{ _ = J.M(m_134, N.removeFromParent, ref S[131]);
_ = J.M(J.Get(m_134, N.geometry, ref S[132]), N.dispose, ref S[133]);
_ = J.M(J.Get(m_134, N.material, ref S[134]), N.dispose, ref S[135]);
} } }
_ = J.Set(self, N.ring, ref S[137], (J.T(out Val t16, (J.Is1(out Val t17, J.Get(self, N.make, ref S[136])) && J.NN(out Val t18, J.GetK(t17, wid_122)) ? J.CS(t18, t17) : default(Val))) ? t16 : J.A()));
_ = J.Set(self, N.world, ref S[138], wid_122);
}
Val fog_123 = J.Get(J.Get(J.Get(G_119, N.scene, ref S[139]), N.fog, ref S[140]), N.color, ref S[141]);
Val sailing_124 = (J.NN(out Val t19, J.Get(G_119, N.dawn, ref S[142])) ? J.Get(J.Get(t19, N.reach, ref S[143]), N.on, ref S[144]) : default(Val));
{ Arr t20 = J.It(J.Get(self, N.ring, ref S[145])); for (int it20 = 0; it20 < t20.n; it20++) { Val m_135 = t20.a[it20];
{ _ = J.Set(m_135, N.visible, ref S[146], !J.T(sailing_124));
} } }
{ Arr t21 = J.It(J.Get(self, N.ring, ref S[147])); for (int it21 = 0; it21 < t21.n; it21++) { Val m_136 = t21.a[it21];
{ _ = J.M(J.M(J.Get(J.Get(m_136, N.material, ref S[148]), N.color, ref S[149]), N.copy, ref S[150], fog_123), N.multiplyScalar, ref S[151], (J.N(J.Get(J.Get(m_136, N.userData, ref S[152]), N.k, ref S[153])) * (J.Eq(wid_122, (Val)("storm")) ? 1.35d : 1d)));
} } }
Val here_125 = J.M(self, N.mapPos, ref S[154], (J.Eq(wid_122, (Val)("sun")) ? (Val)("sun") : (J.T(J.M(M_voyage.WORLDS_17, N.some, ref S[155], J.F1((_14, w_137) => (Val)(J.Eq(J.Get(w_137, N.id, ref S[156]), wid_122))))) ? wid_122 : (Val)("wisp"))));
double bs_126 = Lib.Atan2((-J.Yn(here_125, ref S[157])), (-J.Xn(here_125, ref S[158])));
double dSun_127 = Lib.Max(J.N(J.M(here_125, N.length, ref S[159])), 10d);
double lit_128 = ((J.T(J.Get(s_120, N.sunEnd, ref S[160])) || J.T((J.NN(out Val t22, J.Get(s_120, N.sun, ref S[161])) ? J.Get(t22, N.given, ref S[162]) : default(Val)))) ? 1d : (J.T((J.NN(out Val t23, J.Get(G_119, N.opening, ref S[163])) ? J.Get(t23, N.day, ref S[164]) : default(Val))) ? (0.22d + (0.7d * J.N(J.Get(J.Get(G_119, N.opening, ref S[165]), N.day, ref S[166])))) : (0.22d + (0.42d * Lib.Min(1d, (J.N((J.T(out Val t24, (J.NN(out Val t25, J.Get(G_119, N.missions, ref S[167])) && J.NN(out Val t26, J.Get(t25, N.count, ref S[168])) ? J.CS(t26, t25) : default(Val))) ? t24 : (Val)(0d))) / 14d))))));
Val op_129 = ((J.T((J.NN(out Val t27, J.Get(G_119, N.opening, ref S[169])) ? J.Get(t27, N.playing, ref S[170]) : default(Val))) && J.Eq(J.Get(J.Get(G_119, N.opening, ref S[171]), N.stage, ref S[172]), (Val)("before"))) ? J.Get(G_119, N.opening, ref S[173]) : Val.Null);
bool whole_130 = ((lit_128 == 1d) || (!!J.T(op_129) && J.Eq(J.Get(op_129, N.apart, ref S[174]), (Val)(0d))));
double pulse_131 = ((lit_128 < 1d) ? (1d + ((Lib.Sin((J.N(J.Get(self, N.t, ref S[175])) * 1.1d)) * 0.06d) * (1d - lit_128))) : 1d);
bool onSun_132 = J.Eq(wid_122, (Val)("sun"));
_ = J.Set(J.Get(self, N.disc, ref S[180]), N.visible, ref S[181], J.Set(J.Get(self, N.corona, ref S[178]), N.visible, ref S[179], !onSun_132));
_ = J.Set(J.Get(self, N.gloam, ref S[183]), N.visible, ref S[184], (!onSun_132 && (lit_128 < 1d)));
if (onSun_132) { { Arr t32 = J.It(J.Get(self, N.wedges, ref S[185])); for (int it32 = 0; it32 < t32.n; it32++) { Val w_138 = t32.a[it32];
{ _ = J.Set(J.Get(w_138, N.m, ref S[187]), N.visible, ref S[188], false);
} } }
}
if (!onSun_132) { double r_139 = Lib.Min(90d, Lib.Max(30d, (2600d / dSun_127)));
_ = J.M(J.M(J.Get(J.Get(self, N.disc, ref S[189]), N.position, ref S[190]), N.copy, ref S[191], J.Get(cam_121, N.position, ref S[192])), N.addScaledVector, ref S[193], J.Get(self, N.dir, ref S[194]), (D_12 + 20d));
_ = J.M(J.Get(J.Get(self, N.corona, ref S[195]), N.position, ref S[196]), N.copy, ref S[197], J.Get(J.Get(self, N.disc, ref S[198]), N.position, ref S[199]));
_ = J.M(J.Get(J.Get(self, N.disc, ref S[200]), N.quaternion, ref S[201]), N.copy, ref S[202], J.Get(cam_121, N.quaternion, ref S[203]));
_ = J.M(J.Get(J.Get(self, N.corona, ref S[204]), N.quaternion, ref S[205]), N.copy, ref S[206], J.Get(cam_121, N.quaternion, ref S[207]));
_ = J.M(J.Get(J.Get(self, N.disc, ref S[208]), N.scale, ref S[209]), N.setScalar, ref S[210], (r_139 * 2d));
_ = J.M(J.Get(J.Get(self, N.corona, ref S[211]), N.scale, ref S[212]), N.setScalar, ref S[213], ((r_139 * (5d + (5d * lit_128))) * pulse_131));
_ = J.M(J.M(J.Get(J.Get(self, N.gloam, ref S[214]), N.position, ref S[215]), N.copy, ref S[216], J.Get(cam_121, N.position, ref S[217])), N.addScaledVector, ref S[218], J.Get(self, N.dir, ref S[219]), (D_12 + 10d));
_ = J.M(J.Get(J.Get(self, N.gloam, ref S[220]), N.quaternion, ref S[221]), N.copy, ref S[222], J.Get(cam_121, N.quaternion, ref S[223]));
_ = J.M(J.Get(J.Get(self, N.gloam, ref S[224]), N.scale, ref S[225]), N.setScalar, ref S[226], (((r_139 * 2d) * Lib.Max(0d, (0.86d - (0.5d * lit_128)))) * (2d - pulse_131)));
_ = J.M(J.M(J.Get(J.Get(J.Get(self, N.disc, ref S[227]), N.material, ref S[228]), N.color, ref S[229]), N.copy, ref S[230], J.M(J.M(J.M(cA_15, N.set, ref S[231], 16742970d), N.lerp, ref S[232], J.M(cB_16, N.set, ref S[233], 16762992d), Lib.Min(1d, (lit_128 * 1.3d))), N.lerp, ref S[234], J.M(cB_16, N.set, ref S[235], 16774360d), (Lib.Max(0d, (lit_128 - 0.6d)) * 2.5d))), N.multiplyScalar, ref S[236], pulse_131);
if (!whole_130) { _ = J.M(J.Get(J.Get(J.Get(self, N.disc, ref S[237]), N.material, ref S[238]), N.color, ref S[239]), N.multiplyScalar, ref S[240], (J.T(op_129) ? 0.25d : 0.3d));
}
if (whole_130) { _ = J.Set(J.Get(self, N.gloam, ref S[242]), N.visible, ref S[243], false);
}
{ Arr t35 = J.It(J.Get(self, N.wedges, ref S[244])); for (int it35 = 0; it35 < t35.n; it35++) { Val w_140 = t35.a[it35];
{ Val on_141 = (J.T(out Val t36, (Val)(!whole_130)) ? (J.T(op_129) ? (Val)((J.N(J.Get(op_129, N.apart, ref S[246])) < 1d)) : M_road.hasPiece_22(s_120, J.Get(w_140, N.q, ref S[247]))) : t36);
_ = J.Set(J.Get(w_140, N.m, ref S[249]), N.visible, ref S[250], on_141);
if (!J.T(on_141)) { continue;
}
Val k_142 = (J.T(op_129) ? J.Get(op_129, N.apart, ref S[251]) : (Val)(0d));
double sz_143 = (r_139 * 2d);
_ = J.M(J.Get(J.Get(w_140, N.m, ref S[252]), N.position, ref S[253]), N.copy, ref S[254], J.Get(J.Get(self, N.disc, ref S[255]), N.position, ref S[256]));
_ = J.M(J.Get(J.Get(w_140, N.m, ref S[257]), N.quaternion, ref S[258]), N.copy, ref S[259], J.Get(cam_121, N.quaternion, ref S[260]));
_ = J.M(J.Get(J.Get(w_140, N.m, ref S[261]), N.scale, ref S[262]), N.setScalar, ref S[263], (sz_143 * (1d - (J.N(k_142) * 0.6d))));
_ = J.M(J.M(tmp_14, N.set, ref S[264], Lib.Cos(J.N(J.Get(w_140, N.a, ref S[265]))), Lib.Sin(J.N(J.Get(w_140, N.a, ref S[266]))), 0d), N.applyQuaternion, ref S[267], J.Get(cam_121, N.quaternion, ref S[268]));
_ = J.M(J.Get(J.Get(w_140, N.m, ref S[269]), N.position, ref S[270]), N.addScaledVector, ref S[271], tmp_14, (sz_143 * (0.01d + (J.N(k_142) * 1.5d))));
_ = J.M(J.Get(J.Get(J.Get(w_140, N.m, ref S[272]), N.material, ref S[273]), N.color, ref S[274]), N.setRGB, ref S[275], (1.05d * pulse_131), (0.86d * pulse_131), (0.5d * pulse_131));
} } }
_ = J.M(J.M(J.Get(J.Get(J.Get(self, N.corona, ref S[276]), N.material, ref S[277]), N.color, ref S[278]), N.copy, ref S[279], J.M(J.M(cA_15, N.set, ref S[280], 9056280d), N.lerp, ref S[281], J.M(cB_16, N.set, ref S[282], 16756816d), lit_128)), N.multiplyScalar, ref S[283], (0.25d + (0.55d * lit_128)));
}
if (J.T(J.Get(J.Get(J.Get(J.Get(self, N.sky, ref S[284]), N.material, ref S[285]), N.uniforms, ref S[286]), N.uSunK, ref S[287]))) { _ = J.Set(J.Get(J.Get(J.Get(J.Get(self, N.sky, ref S[292]), N.material, ref S[293]), N.uniforms, ref S[294]), N.uSunK, ref S[295]), N.value, ref S[296], (onSun_132 ? 0d : lit_128));
}
Val wonderPlanet_133 = (J.NN(out Val t40, J.Get(G_119, N.wonders, ref S[297])) && J.NN(out Val t39, J.Get(t40, N.planet, ref S[298])) ? J.Get(t39, N.visible, ref S[299]) : default(Val));
{ Arr t41 = J.It(J.Get(self, N.planets, ref S[300])); for (int it41 = 0; it41 < t41.n; it41++) { Val p_144 = t41.a[it41];
{ Val id_145 = J.Get(J.Get(p_144, N.w, ref S[301]), N.id, ref S[302]);
Val show_146 = (J.T(out Val t42, (J.T(out Val t43, (Val)(!J.Eq(id_145, wid_122))) ? (J.T(J.GetK(M_keepsakes.KNOWN_12, id_145)) ? J.CS(J.GetK(J.Tmp(out Val t44, M_keepsakes.KNOWN_12), id_145), t44, s_120) : (Val)(!!J.T((J.NN(out Val t45, J.Get(s_120, N.wonders, ref S[303])) ? J.GetK(t45, id_145) : default(Val))))) : t43)) ? (Val)(!(J.Eq(id_145, (Val)("cinder")) && J.T(wonderPlanet_133))) : t42);
_ = J.Set(J.Get(p_144, N.g, ref S[305]), N.visible, ref S[306], show_146);
if (!J.T(show_146)) { continue;
}
Val q_147 = J.M(self, N.mapPos, ref S[307], id_145);
double bj_148 = Lib.Atan2((J.Yn(q_147, ref S[308]) - J.Yn(here_125, ref S[309])), (J.Xn(q_147, ref S[310]) - J.Xn(here_125, ref S[311])));
double dist_149 = Lib.Max(8d, J.N(J.M(q_147, N.distanceTo, ref S[312], here_125)));
double az_150 = (J.Gn(self, N.azSun, ref S[313]) + (bj_148 - bs_126));
double el_151 = J.Gn(p_144, N.elev, ref S[314]);
_ = J.M(tmp_14, N.set, ref S[315], (Lib.Cos(az_150) * Lib.Cos(el_151)), Lib.Sin(el_151), (Lib.Sin(az_150) * Lib.Cos(el_151)));
_ = J.M(J.M(J.Get(J.Get(p_144, N.g, ref S[316]), N.position, ref S[317]), N.copy, ref S[318], J.Get(cam_121, N.position, ref S[319])), N.addScaledVector, ref S[320], tmp_14, D_12);
double r_152 = Lib.Min(34d, Lib.Max(7d, ((J.N(J.Get(J.Get(p_144, N.w, ref S[321]), N.size, ref S[322])) * 520d) / dist_149)));
_ = J.M(J.Get(J.Get(p_144, N.g, ref S[323]), N.scale, ref S[324]), N.setScalar, ref S[325], r_152);
_ = J.M(J.Get(J.Get(p_144, N.halo, ref S[326]), N.quaternion, ref S[327]), N.copy, ref S[328], J.Get(cam_121, N.quaternion, ref S[329]));
_ = J.M(J.Get(J.Get(p_144, N.halo, ref S[330]), N.scale, ref S[331]), N.setScalar, ref S[332], 4.2d);
bool awake_153 = !!J.T((J.NN(out Val t47, J.Get(p_144, N.hall, ref S[333])) && J.NN(out Val t48, J.Get(t47, N.awake, ref S[334])) ? J.CS(t48, t47, s_120) : default(Val)));
bool beaten_154 = !!J.T((J.NN(out Val t49, J.Get(p_144, N.hall, ref S[335])) && J.NN(out Val t50, J.Get(t49, N.guard, ref S[336])) ? J.CS(t50, t49, s_120) : default(Val)));
_ = J.M(J.Get(J.Get(p_144, N.mat, ref S[337]), N.color, ref S[338]), N.set, ref S[339], J.Get(J.Get(p_144, N.w, ref S[340]), N.col, ref S[341]));
if (!awake_153) { _ = J.M(J.Get(J.Get(p_144, N.mat, ref S[342]), N.color, ref S[343]), N.lerp, ref S[344], J.M(cB_16, N.set, ref S[345], 13160672d), 0.6d);
}
_ = J.M(J.M(J.Get(J.Get(p_144, N.mat, ref S[346]), N.emissive, ref S[347]), N.copy, ref S[348], J.Get(J.Get(p_144, N.mat, ref S[349]), N.color, ref S[350])), N.multiplyScalar, ref S[351], (awake_153 ? 0.35d : 0.45d));
_ = J.Set(J.Get(p_144, N.halo, ref S[353]), N.visible, ref S[354], true);
_ = J.M(J.M(J.Get(J.Get(J.Get(p_144, N.halo, ref S[355]), N.material, ref S[356]), N.color, ref S[357]), N.copy, ref S[358], J.Get(J.Get(p_144, N.mat, ref S[359]), N.color, ref S[360])), N.multiplyScalar, ref S[361], (awake_153 ? 1d : 0.3d));
_ = J.Set(J.Get(p_144, N.ring, ref S[365]), N.visible, ref S[366], (beaten_154 || !!(J.T(J.Get(J.Get(p_144, N.w, ref S[363]), N.ring, ref S[364])) && awake_153)));
_ = J.Set(J.Tmp(out Val t54, J.Get(J.Get(p_144, N.ball, ref S[367]), N.rotation, ref S[368])), N.y, ref S[370], (J.Yn(t54, ref S[369]) + (J.N(dt_118) * 0.05d)));
} } }
return default(Val);
}
public static Val radial_17(Val stops_28, double n_29) { Val c_30 = J.M(Lib.g_document, N.createElement, ref S[371], "canvas");
_ = J.Set(c_30, N.width, ref S[373], J.Set(c_30, N.height, ref S[372], n_29));
Val g_31 = J.M(c_30, N.getContext, ref S[374], "2d");
Val gr_32 = J.M(g_31, N.createRadialGradient, ref S[375], (n_29 / 2d), (n_29 / 2d), 0d, (n_29 / 2d), (n_29 / 2d), (n_29 / 2d));
{ Arr t55 = J.It(stops_28); for (int it55 = 0; it55 < t55.n; it55++) { Val t_34 = J.At(t55.a[it55], 0d);
Val col_35 = J.At(t55.a[it55], 1d);
{ _ = J.M(gr_32, N.addColorStop, ref S[376], t_34, col_35);
} } }
_ = J.Set(g_31, N.fillStyle, ref S[377], gr_32);
_ = J.M(g_31, N.fillRect, ref S[378], 0d, 0d, n_29, n_29);
Val tex_33 = (Val)new Three.CanvasTexture(c_30);
_ = J.Set(tex_33, N.colorSpace, ref S[379], Three.SRGBColorSpace);
return tex_33;
}
public static Val rng_18(Val seed_36) { return Lib.Quick_dice(seed_36);
}
public static double H3_20(double x_155, double y_156, double z_157) { double s_158 = (Lib.Sin((((x_155 * 127.1d) + (y_156 * 311.7d)) + (z_157 * 74.7d))) * 43758.5453d);
return (s_158 - Math.Floor(s_158));
}
public static double ease_21(double t_159) => ((t_159 * t_159) * (3d - (2d * t_159)));
public static double noise_22(double x_160, double y_161, double z_162) { double i_163 = Math.Floor(x_160);
double j_164 = Math.Floor(y_161);
double k_165 = Math.Floor(z_162);
double u_166 = ease_21((x_160 - i_163));
double v_167 = ease_21((y_161 - j_164));
double w_168 = ease_21((z_162 - k_165));
double m_169(double a_170, double b_171, double t_172) => (a_170 + ((b_171 - a_170) * t_172));
return ((m_169(m_169(m_169(H3_20(i_163, j_164, k_165), H3_20((i_163 + 1d), j_164, k_165), u_166), m_169(H3_20(i_163, (j_164 + 1d), k_165), H3_20((i_163 + 1d), (j_164 + 1d), k_165), u_166), v_167), m_169(m_169(H3_20(i_163, j_164, (k_165 + 1d)), H3_20((i_163 + 1d), j_164, (k_165 + 1d)), u_166), m_169(H3_20(i_163, (j_164 + 1d), (k_165 + 1d)), H3_20((i_163 + 1d), (j_164 + 1d), (k_165 + 1d)), u_166), v_167), w_168) * 2d) - 1d);
}
public static Val rock_23(double r_173, double up_174, double down_175, double seed_176) { double N_177 = Lib.Round((44d * J.N(FINE_11)));
Val pos_178 = J.A();
Val idx_179 = J.A();
double ring_180(double a_187, double f_188, double k_189) => noise_22(((Lib.Cos(a_187) * f_188) + seed_176), (Lib.Sin(a_187) * f_188), k_189);
double rim_181(double a_190) => (r_173 * ((1d + (0.2d * ring_180(a_190, 1.6d, 3d))) + (0.1d * ring_180(a_190, 5d, 8d))));
Val top_182 = J.A(0d, 0.3d, 0.55d, 0.78d, 0.92d, 1d);
Val low_183 = J.A(J.A(0.03d, 1.03d), J.A(0.1d, 0.97d), J.A(0.17d, 0.98d), J.A(0.26d, 0.82d), J.A(0.36d, 0.76d), J.A(0.47d, 0.56d), J.A(0.6d, 0.43d), J.A(0.74d, 0.25d), J.A(0.88d, 0.12d), J.A(1d, 0.02d));
Val tips_184 = J.M(J.A(0d, 1d, 2d, 3d), N.map, ref S[380], J.F1((_24, k_191) => { double a_192 = ((J.N(k_191) * 1.7d) + seed_176);
double d_193 = (0.3d + (0.32d * H3_20(J.N(k_191), seed_176, 1d)));
return J.A((Lib.Cos(a_192) * d_193), (Lib.Sin(a_192) * d_193), (0.55d + (0.6d * H3_20(seed_176, J.N(k_191), 2d))));
}));
{ Arr t56 = J.It(top_182); for (int it56 = 0; it56 < t56.n; it56++) { Val t_194 = t56.a[it56];
{ { double i_195 = 0d;
for (; (i_195 < N_177); i_195++) { { double a_196 = ((i_195 / N_177) * 6.283185d);
double d_197 = (rim_181(a_196) * J.N(t_194));
double x_198 = (Lib.Cos(a_196) * d_197);
double z_199 = (Lib.Sin(a_196) * d_197);
_ = J.M(pos_178, N.push, ref S[381], x_198, (((up_174 * (1d - (J.N(t_194) * J.N(t_194)))) * (0.7d + (0.9d * noise_22((((x_198 / r_173) * 2.4d) + seed_176), ((z_199 / r_173) * 2.4d), 1d)))) + (((up_174 * 0.35d) * ring_180(a_196, 2.5d, 5d)) * J.N(t_194))), z_199);
} } }
} } }
{ Arr t57 = J.It(low_183); for (int it57 = 0; it57 < t57.n; it57++) { Val t_200 = J.At(t57.a[it57], 0d);
Val w_201 = J.At(t57.a[it57], 1d);
{ { double i_202 = 0d;
for (; (i_202 < N_177); i_202++) { { double a_203 = ((i_202 / N_177) * 6.283185d);
double c_204 = Lib.Cos(a_203);
double s_205 = Lib.Sin(a_203);
double k_206 = (J.N(w_201) * ((1d + (0.26d * noise_22(((c_204 * 2.8d) + seed_176), (s_205 * 2.8d), (J.N(t_200) * 5d)))) + (0.12d * noise_22(((c_204 * 6d) + seed_176), (s_205 * 6d), (J.N(t_200) * 9d)))));
double x_207 = (c_204 * k_206);
double z_208 = (s_205 * k_206);
double hang_209 = 0d;
{ Arr t58 = J.It(tips_184); for (int it58 = 0; it58 < t58.n; it58++) { Val px_210 = J.At(t58.a[it58], 0d);
Val pz_211 = J.At(t58.a[it58], 1d);
Val h_212 = J.At(t58.a[it58], 2d);
{ _ = (hang_209 = Lib.Max(hang_209, (J.N(h_212) * Lib.Max(0d, (1d - (Lib.Hypot((x_207 - J.N(px_210)), (z_208 - J.N(pz_211))) / 0.55d))))));
} } }
_ = J.M(pos_178, N.push, ref S[382], (x_207 * rim_181(a_203)), ((-down_175) * (((J.N(t_200) * 0.62d) + ((hang_209 * 0.75d) * ease_21(Lib.Min(1d, (J.N(t_200) * 1.6d))))) + (0.05d * noise_22((c_204 * 5d), ((s_205 * 5d) + seed_176), (J.N(t_200) * 6d))))), (z_208 * rim_181(a_203)));
} } }
} } }
double M_185 = (J.Len(top_182) + J.Len(low_183));
{ double j_213 = 0d;
for (; ((j_213 + 1d) < M_185); j_213++) { { { double i_214 = 0d;
for (; (i_214 < N_177); i_214++) { { double p_215 = ((j_213 * N_177) + i_214);
double n_216 = ((j_213 * N_177) + ((i_214 + 1d) % N_177));
_ = J.M(idx_179, N.push, ref S[383], p_215, n_216, (n_216 + N_177), p_215, (n_216 + N_177), (p_215 + N_177));
} } }
} } }
Val g_186 = (Val)new Three.BufferGeometry();
_ = J.M(g_186, N.setAttribute, ref S[384], "position", (Val)new Three.Float32BufferAttribute(pos_178, 3d));
_ = J.M(g_186, N.setIndex, ref S[385], idx_179);
_ = J.M(g_186, N.computeVertexNormals, ref S[386]);
return g_186;
}
public static Val worn_24(Val geo_217, Val leaf_218) { Val p_219 = (J.T(out Val t59, J.Get(geo_217, N.parameters, ref S[387])) ? t59 : (Val)J.O0());
Val T_220 = J.Get(geo_217, N.type, ref S[388]);
Val g_221 = geo_217;
double amp_222 = 0.1d;
Val size_223 = (Val)(1d);
if ((J.Eq(T_220, (Val)("CylinderGeometry")) || J.Eq(T_220, (Val)("ConeGeometry")))) { Val rt_228 = (J.NN(out Val t60, J.Get(p_219, N.radiusTop, ref S[389])) ? t60 : (Val)(0d));
Val rb_229 = (J.NN(out Val t61, J.Get(p_219, N.radiusBottom, ref S[390])) ? t61 : J.Get(p_219, N.radius, ref S[391]));
double R_230 = Lib.Max(J.N(rt_228), J.N(rb_229));
bool big_231 = (J.N(J.Get(p_219, N.radialSegments, ref S[393])) > 4d);
_ = (g_221 = (Val)new Three.CylinderGeometry(Lib.Max(J.N(rt_228), (R_230 * 0.03d)), Lib.Max(J.N(rb_229), (R_230 * 0.03d)), J.Get(p_219, N.height, ref S[394]), (big_231 ? Lib.Max(8d, Lib.Round((18d * J.N(FINE_11)))) : 6d), Lib.Min(12d, Lib.Max(3d, Lib.Round((((J.N(J.Get(p_219, N.height, ref S[395])) / R_230) * 2.5d) * J.N(FINE_11)))))));
_ = (size_223 = (Val)(R_230));
_ = (amp_222 = (big_231 ? 0.13d : 0d));
} else if (J.Eq(T_220, (Val)("SphereGeometry"))) { _ = (g_221 = (Val)new Three.SphereGeometry(J.Get(p_219, N.radius, ref S[396]), Lib.Round((18d * J.N(FINE_11))), Lib.Round((11d * J.N(FINE_11))), J.Get(p_219, N.phiStart, ref S[397]), J.Get(p_219, N.phiLength, ref S[398]), J.Get(p_219, N.thetaStart, ref S[399]), J.Get(p_219, N.thetaLength, ref S[400])));
_ = (size_223 = J.Get(p_219, N.radius, ref S[401]));
_ = (amp_222 = (J.T(leaf_218) ? 0.16d : 0.05d));
} else if ((J.Eq(T_220, (Val)("DodecahedronGeometry")) || J.Eq(T_220, (Val)("IcosahedronGeometry")))) { _ = (g_221 = (Val)new Three.SphereGeometry(J.Get(p_219, N.radius, ref S[402]), Lib.Round((18d * J.N(FINE_11))), Lib.Round((12d * J.N(FINE_11)))));
_ = (size_223 = J.Get(p_219, N.radius, ref S[403]));
_ = (amp_222 = 0.17d);
} else if (J.Eq(T_220, (Val)("TorusGeometry"))) { _ = (g_221 = (Val)new Three.TorusGeometry(J.Get(p_219, N.radius, ref S[404]), J.Get(p_219, N.tube, ref S[405]), 8d, 30d, J.Get(p_219, N.arc, ref S[406])));
_ = (size_223 = J.Get(p_219, N.tube, ref S[407]));
_ = (amp_222 = 0.1d);
} else if (J.Eq(T_220, (Val)("BoxGeometry"))) { return geo_217;
}




if (!J.Eq(g_221, geo_217)) { _ = J.M(geo_217, N.computeBoundingBox, ref S[408]);
_ = J.M(g_221, N.computeBoundingBox, ref S[409]);
Val a_232 = J.Get(geo_217, N.boundingBox, ref S[410]);
Val b_233 = J.Get(g_221, N.boundingBox, ref S[411]);
_ = J.M(g_221, N.scale, ref S[412], 1d, ((J.Yn(J.Get(a_232, N.max, ref S[413]), ref S[414]) - J.Yn(J.Get(a_232, N.min, ref S[415]), ref S[416])) / (J.Yn(J.Get(b_233, N.max, ref S[417]), ref S[418]) - J.Yn(J.Get(b_233, N.min, ref S[419]), ref S[420]))), 1d);
_ = J.M(geo_217, N.dispose, ref S[421]);
}
Val q_224 = J.Get(J.Get(g_221, N.attributes, ref S[422]), N.position, ref S[423]);
double o_225 = (H3_20(J.N(size_223), J.N((J.T(out Val t62, J.Get(p_219, N.height, ref S[424])) ? t62 : (Val)(1d))), 1d) * 50d);
if (J.T(amp_222)) { { double i_234 = 0d;
for (; (i_234 < J.N(J.Get(q_224, N.count, ref S[426]))); i_234++) { { double x_235 = J.N(J.M(q_224, N.getX, ref S[427], i_234));
double y_236 = J.N(J.M(q_224, N.getY, ref S[428], i_234));
double z_237 = J.N(J.M(q_224, N.getZ, ref S[429], i_234));
double f_238 = (1.7d / J.N(size_223));
double n_239 = (noise_22(((x_235 * f_238) + o_225), ((y_236 * f_238) * 0.7d), (z_237 * f_238)) + (0.5d * noise_22(((x_235 * f_238) * 2.4d), (((y_236 * f_238) * 2.4d) + o_225), ((z_237 * f_238) * 2.4d))));
double l_240 = (J.T(out double t63, Lib.Hypot(x_235, z_237)) ? t63 : 1d);
_ = J.M(q_224, N.setXYZ, ref S[430], i_234, (x_235 + ((((x_235 / l_240) * n_239) * amp_222) * J.N(size_223))), (y_236 + (J.T(leaf_218) ? (((n_239 * amp_222) * J.N(size_223)) * 0.7d) : 0d)), (z_237 + ((((z_237 / l_240) * n_239) * amp_222) * J.N(size_223))));
} } }
}
_ = J.M(g_221, N.computeVertexNormals, ref S[431]);
Val N_226 = J.Get(J.Get(g_221, N.attributes, ref S[432]), N.normal, ref S[433]);
Val w_227 = (J.Eq(T_220, (Val)("TorusGeometry")) ? (Val)(0d) : (J.T(out Val t64, J.Get(J.Get(g_221, N.parameters, ref S[434]), N.radialSegments, ref S[435])) ? t64 : J.Get(J.Get(g_221, N.parameters, ref S[436]), N.widthSegments, ref S[437])));
if (J.T(w_227)) { { Val i_241 = (Val)(0d);
for (; (J.Lt(J.Add(i_241, w_227), J.Get(N_226, N.count, ref S[439])) && (J.N(i_241) < (J.N(J.Add(w_227, (Val)(1d))) * J.N(J.Add((J.T(out Val t66, J.Get(J.Get(g_221, N.parameters, ref S[442]), N.heightSegments, ref S[443])) ? t66 : (Val)(1d)), (Val)(1d)))))); _ = (i_241 = J.Add(i_241, J.Add(w_227, (Val)(1d))))) { { double x_242 = (J.N(J.M(N_226, N.getX, ref S[444], i_241)) + J.N(J.M(N_226, N.getX, ref S[445], J.Add(i_241, w_227))));
double y_243 = (J.N(J.M(N_226, N.getY, ref S[446], i_241)) + J.N(J.M(N_226, N.getY, ref S[447], J.Add(i_241, w_227))));
double z_244 = (J.N(J.M(N_226, N.getZ, ref S[448], i_241)) + J.N(J.M(N_226, N.getZ, ref S[449], J.Add(i_241, w_227))));
double l_245 = (J.T(out double t67, Lib.Hypot(x_242, y_243, z_244)) ? t67 : 1d);
_ = J.M(N_226, N.setXYZ, ref S[450], i_241, (x_242 / l_245), (y_243 / l_245), (z_244 / l_245));
_ = J.M(N_226, N.setXYZ, ref S[451], J.Add(i_241, w_227), (x_242 / l_245), (y_243 / l_245), (z_244 / l_245));
} } }
}
return g_221;
}
public static Val crystal_25(double r_246, double h_247, double tip_248) { Val g_249 = Three.mergeGeometries(J.A(J.M((Val)new Three.CylinderGeometry(r_246, (r_246 * 0.8d), h_247, 6d), N.toNonIndexed, ref S[452]), J.M(J.M((Val)new Three.ConeGeometry(r_246, tip_248, 6d), N.translate, ref S[453], 0d, ((h_247 / 2d) + (tip_248 / 2d)), 0d), N.toNonIndexed, ref S[454])));
_ = J.M(g_249, N.computeVertexNormals, ref S[455]);
_ = J.M(g_249, N.setIndex, ref S[456], (Val)J.A0().AddAll(J.M(Lib.Array(J.Get(J.Get(J.Get(g_249, N.attributes, ref S[457]), N.position, ref S[458]), N.count, ref S[459])), N.keys, ref S[460])));
return g_249;
}
public static Val butte_26(double r_250, double h_251, double seed_252) { Val g_253 = (Val)new Three.CylinderGeometry(1d, 1d, h_251, 30d, 16d);
Val p_254 = J.Get(J.Get(g_253, N.attributes, ref S[461]), N.position, ref S[462]);
{ double i_255 = 0d;
for (; (i_255 < J.N(J.Get(p_254, N.count, ref S[464]))); i_255++) { { double x_256 = J.N(J.M(p_254, N.getX, ref S[465], i_255));
double y_257 = J.N(J.M(p_254, N.getY, ref S[466], i_255));
double z_258 = J.N(J.M(p_254, N.getZ, ref S[467], i_255));
double t_259 = ((y_257 / h_251) + 0.5d);
double l_260 = Lib.Hypot(x_256, z_258);
if ((l_260 < 0.01d)) { continue;
}
double c_261 = (x_256 / l_260);
double s_262 = (z_258 / l_260);
double b_263 = ((t_259 * 4d) + (0.7d * noise_22(((c_261 * 1.5d) + seed_252), (s_262 * 1.5d), 1d)));
double n_264 = Math.Floor(b_263);
double f_265 = ease_21(Lib.Min(1d, Lib.Max(0d, (((b_263 - n_264) - 0.7d) / 0.3d))));
double w_266 = ((1.25d - (0.17d * (n_264 + f_265))) + (0.5d * Lib.Max(0d, (0.3d - t_259))));
double k_267 = ((r_250 * w_266) * ((1d + (0.17d * noise_22(((c_261 * 1.7d) + seed_252), (s_262 * 1.7d), n_264))) + (0.08d * noise_22((c_261 * 6d), ((s_262 * 6d) + seed_252), (t_259 * 3d)))));
_ = J.M(p_254, N.setXYZ, ref S[468], i_255, (c_261 * k_267), (y_257 + ((t_259 > 0.99d) ? ((h_251 * 0.03d) * noise_22((c_261 * 2d), (s_262 * 2d), seed_252)) : 0d)), (s_262 * k_267));
} } }
_ = J.M(g_253, N.computeVertexNormals, ref S[469]);
return g_253;
}
public static Val shape_27(Val wid_268, Val parts_269, double x_270, double y_271, double z_272, double sc_273, Val R_274) { Val put_275 = default(Val);
Val stands_276 = default(Val);
double shade_277 = default(double);
put_275 = J.FN((_29, v29) => { Val geo_282 = J.Arg(v29, 0);
Val px_283 = J.Arg(v29, 1);
Val py_284 = J.Arg(v29, 2);
Val pz_285 = J.Arg(v29, 3);
Val rx_286 = J.Def(J.Arg(v29, 4)) ? J.Arg(v29, 4) : (Val)(0d);
Val rz_287 = J.Def(J.Arg(v29, 5)) ? J.Arg(v29, 5) : (Val)(0d);
Val ry_288 = J.Def(J.Arg(v29, 6)) ? J.Arg(v29, 6) : (Val)(0d);
_ = J.M(geo_282, N.rotateX, ref S[470], rx_286);
_ = J.M(geo_282, N.rotateZ, ref S[471], rz_287);
_ = J.M(geo_282, N.rotateY, ref S[472], ry_288);
_ = J.M(geo_282, N.translate, ref S[473], px_283, py_284, pz_285);
Val p_289 = J.Get(J.Get(geo_282, N.attributes, ref S[474]), N.position, ref S[475]);
Val a_290 = Lib.New_Float32Array((J.N(J.Get(p_289, N.count, ref S[476])) * 2d));
_ = J.M(geo_282, N.computeBoundingBox, ref S[477]);
double feet_291 = (J.T(stands_276) ? Lib.Max(12d, (-J.Yn(J.Get(J.Get(geo_282, N.boundingBox, ref S[478]), N.min, ref S[479]), ref S[480]))) : (sc_273 * 1.6d));
{ double i_292 = 0d;
for (; (i_292 < J.N(J.Get(p_289, N.count, ref S[482]))); i_292++) { { _ = J.SetK(a_290, (i_292 * 2d), (J.T(stands_276) ? (1.15d - ((J.N(J.M(p_289, N.getY, ref S[483], i_292)) + feet_291) / feet_291)) : ((-J.N(J.M(p_289, N.getY, ref S[484], i_292))) / feet_291)));
_ = J.SetK(a_290, ((i_292 * 2d) + 1d), shade_277);
} } }
_ = J.M(geo_282, N.setAttribute, ref S[485], "aFar", (Val)new Three.BufferAttribute(a_290, 2d));
_ = J.M(geo_282, N.deleteAttribute, ref S[486], "uv");
_ = J.M(geo_282, N.translate, ref S[487], x_270, y_271, z_272);
_ = J.M(parts_269, N.push, ref S[488], geo_282);
return default(Val);
});
stands_276 = J.M(J.A("cap", "prism", "rime", "cinder", "dune", "tide", "bub", "echo"), N.includes, ref S[489], wid_268);
shade_277 = 1d;
Val add_278(Val[] v30) { Val geo_293 = J.Arg(v30, 0);
Val at_294 = J.Rest(v30, 1);
Val p_295 = J.Get(geo_293, N.parameters, ref S[490]);
if (((J.Eq(J.Get(geo_293, N.type, ref S[491]), (Val)("CylinderGeometry")) && (J.N(J.Get(p_295, N.radiusTop, ref S[494])) > (J.N(J.Get(p_295, N.radiusBottom, ref S[495])) * 1.8d))) && (J.N(J.Get(p_295, N.radiusTop, ref S[497])) > (sc_273 * 0.5d)))) { _ = J.M(geo_293, N.dispose, ref S[498]);
_ = (shade_277 = 0.92d);
_ = J.C(put_275, rock_23((J.N(J.Get(p_295, N.radiusTop, ref S[499])) * 1.12d), (sc_273 * 0.1d), (sc_273 * 1.25d), (J.N(J.C(R_274)) * 90d)), J.At(at_294, 0d), J.Add(J.At(at_294, 1d), (Val)((J.N(J.Get(p_295, N.height, ref S[500])) / 2d))), J.At(at_294, 2d));
_ = (shade_277 = 1d);
return default(Val);
}
_ = J.CSN(put_275, default(Val), J.A0().Add(worn_24(geo_293, default(Val))).AddAll(at_294));
return default(Val);
}
Val crown_279(double r_296, double px_297, double py_298, double pz_299) { _ = (shade_277 = 0.84d);
_ = J.C(put_275, worn_24((Val)new Three.SphereGeometry(r_296, 8d, 6d), (Val)(true)), px_297, py_298, pz_299);
_ = (shade_277 = 1d);
return default(Val);
}
Val pine_280(double r_300, double h_301, double px_302, double py_303, double pz_304) { _ = (shade_277 = 0.84d);
{ double j_305 = 0d;
for (; (j_305 < 3d); j_305++) { { _ = J.C(put_275, worn_24((Val)new Three.ConeGeometry((r_300 * (1d - (j_305 * 0.24d))), (h_301 * 0.5d), 8d), default(Val)), px_302, (py_303 + (h_301 * (0.25d + (j_305 * 0.24d)))), pz_304);
} } }
_ = (shade_277 = 1d);
return default(Val);
}
Val isle_281(double trees_306) { double sd_307 = (J.N(J.C(R_274)) * 90d);
_ = J.C(put_275, rock_23(sc_273, (sc_273 * 0.2d), (sc_273 * (1d + (J.N(J.C(R_274)) * 0.7d))), sd_307), 0d, 0d, 0d);
if ((J.N(J.C(R_274)) < 0.6d)) { double a_308 = (J.N(J.C(R_274)) * 6.283d);
double r_309 = (sc_273 * (0.16d + (J.N(J.C(R_274)) * 0.14d)));
_ = J.C(put_275, rock_23(r_309, (r_309 * 0.3d), (r_309 * 1.6d), (sd_307 + 5d)), ((Lib.Cos(a_308) * sc_273) * 1.45d), ((sc_273 * (J.N(J.C(R_274)) - 0.6d)) * 0.7d), ((Lib.Sin(a_308) * sc_273) * 1.45d));
}
if ((J.T(trees_306) && (J.N(J.C(R_274)) < 0.6d))) { double h_310 = (sc_273 * (0.35d + (J.N(J.C(R_274)) * 0.35d)));
double a_311 = (J.N(J.C(R_274)) * 6.283d);
_ = (shade_277 = 0.94d);
_ = J.C(put_275, worn_24((Val)new Three.CylinderGeometry((sc_273 * 0.13d), (sc_273 * 0.3d), h_310, 8d), default(Val)), ((Lib.Cos(a_311) * sc_273) * 0.4d), ((sc_273 * 0.05d) + (h_310 / 2d)), ((Lib.Sin(a_311) * sc_273) * 0.4d));
_ = (shade_277 = 1d);
}
{ double k_312 = 0d;
for (; (k_312 < (trees_306 * 3d)); k_312++) { { double a_313 = (J.N(J.C(R_274)) * 6.283d);
double d_314 = ((J.N(J.C(R_274)) * sc_273) * 0.75d);
double h_315 = (sc_273 * (0.24d + (J.N(J.C(R_274)) * 0.24d)));
double px_316 = (Lib.Cos(a_313) * d_314);
double pz_317 = (Lib.Sin(a_313) * d_314);
double py_318 = ((sc_273 * 0.13d) * (1d - Math.Pow((d_314 / sc_273), 2d)));
if ((J.N(J.C(R_274)) < 0.45d)) { _ = pine_280((sc_273 * 0.1d), h_315, px_316, py_318, pz_317);
} else { _ = crown_279((sc_273 * (0.09d + (J.N(J.C(R_274)) * 0.07d))), px_316, (py_318 + (h_315 * 0.4d)), pz_317);
}
} } }
return default(Val);
}
if (J.Eq(wid_268, (Val)("cap"))) { double h_319 = (sc_273 * (1d + (J.N(J.C(R_274)) * 1.4d)));
{ Arr t68 = J.It(((J.N(J.C(R_274)) < 0.65d) ? J.A(J.A(0d, 1d, 1d), J.A(0.75d, 0.55d, 0.6d)) : J.A(J.A(0d, 1d, 1d)))); for (int it68 = 0; it68 < t68.n; it68++) { Val x1_320 = J.At(t68.a[it68], 0d);
Val k_321 = J.At(t68.a[it68], 1d);
Val q_322 = J.At(t68.a[it68], 2d);
{ _ = add_278(new Val[] { (Val)new Three.CylinderGeometry(((sc_273 * 0.13d) * J.N(q_322)), ((sc_273 * 0.24d) * J.N(q_322)), ((h_319 * J.N(k_321)) + 60d), 9d), (sc_273 * J.N(x1_320)), (((h_319 * J.N(k_321)) - 60d) / 2d), ((sc_273 * J.N(x1_320)) * 0.4d) });
_ = (shade_277 = 0.9d);
Val g_323 = (Val)new Three.SphereGeometry(((sc_273 * 0.66d) * J.N(q_322)), 24d, 12d, 0d, 6.2832d, 0d, 1.75d);
Val p_324 = J.Get(J.Get(g_323, N.attributes, ref S[501]), N.position, ref S[502]);
{ double i_325 = 0d;
for (; (i_325 < J.N(J.Get(p_324, N.count, ref S[504]))); i_325++) { { if ((J.N(J.M(p_324, N.getY, ref S[506], i_325)) < 0d)) { _ = J.M(p_324, N.setY, ref S[507], i_325, (J.N(J.M(p_324, N.getY, ref S[508], i_325)) * 1.4d));
}
} } }
_ = J.M(g_323, N.scale, ref S[509], 1d, 0.62d, 1d);
_ = J.M(g_323, N.computeVertexNormals, ref S[510]);
_ = J.C(put_275, g_323, (sc_273 * J.N(x1_320)), ((h_319 * J.N(k_321)) - (sc_273 * 0.05d)), ((sc_273 * J.N(x1_320)) * 0.4d));
_ = (shade_277 = 1d);
} } }
} else if (J.Eq(wid_268, (Val)("prism"))) { double n_326 = (4d + Math.Floor((J.N(J.C(R_274)) * 3d)));
{ double k_327 = 0d;
for (; (k_327 < n_326); k_327++) { { bool main_328 = (k_327 == 0d);
double h_329 = (sc_273 * J.N((main_328 ? J.Add((Val)(2d), J.C(R_274)) : (Val)((0.7d + (J.N(J.C(R_274)) * 0.9d))))));
double r_330 = (sc_273 * (main_328 ? 0.17d : (0.07d + (J.N(J.C(R_274)) * 0.07d))));
Val a_331 = J.Add((Val)((k_327 * 2.4d)), J.C(R_274));
double d_332 = (main_328 ? 0d : (sc_273 * (0.2d + (J.N(J.C(R_274)) * 0.2d))));
_ = (shade_277 = (0.9d + (J.N(J.C(R_274)) * 0.2d)));
_ = J.C(put_275, crystal_25(r_330, h_329, (r_330 * 2.2d)), (Lib.Cos(J.N(a_331)) * d_332), ((h_329 / 2d) - 30d), (Lib.Sin(J.N(a_331)) * d_332), (main_328 ? 0d : (Lib.Sin(J.N(a_331)) * 0.35d)), (main_328 ? 0.08d : ((-Lib.Cos(J.N(a_331))) * 0.35d)));
} } }
_ = (shade_277 = 1d);
} else if (J.Eq(wid_268, (Val)("roll"))) { double h_333 = (sc_273 * (0.9d + (J.N(J.C(R_274)) * 0.8d)));
_ = add_278(new Val[] { (Val)new Three.ConeGeometry((sc_273 * 0.9d), h_333, 8d), 0d, ((h_333 / 2d) - (sc_273 * 0.1d)), 0d });
{ double k_334 = 0d;
for (; (k_334 < 2d); k_334++) { { _ = add_278(new Val[] { (Val)new Three.DodecahedronGeometry((sc_273 * (0.12d + (J.N(J.C(R_274)) * 0.1d))), 0d), (((J.N(J.C(R_274)) - 0.5d) * sc_273) * 1.4d), (sc_273 * 0.1d), (((J.N(J.C(R_274)) - 0.5d) * sc_273) * 1.4d) });
} } }
_ = isle_281(1d);
} else if (J.Eq(wid_268, (Val)("wool"))) { { double j_335 = 0d;
for (; (j_335 < 3d); j_335++) { { double r_336 = (sc_273 * (0.5d + (J.N(J.C(R_274)) * 0.4d)));
_ = add_278(new Val[] { J.M((Val)new Three.SphereGeometry(r_336, 9d, 6d, 0d, (Math.PI * 2d), 0d, (Math.PI / 2d)), N.scale, ref S[511], 1d, 0.45d, 1d), (((J.N(J.C(R_274)) - 0.5d) * sc_273) * 1.4d), ((-r_336) * 0.1d), (((J.N(J.C(R_274)) - 0.5d) * sc_273) * 0.6d) });
} } }
_ = add_278(new Val[] { (Val)new Three.CylinderGeometry((sc_273 * 1.1d), (sc_273 * 0.2d), ((sc_273 * 1.2d) + 40d), 9d), 0d, (((-sc_273) * 0.6d) - 20d), 0d });
} else if (J.Eq(wid_268, (Val)("gliss"))) { _ = add_278(new Val[] { (Val)new Three.CylinderGeometry((sc_273 * 0.9d), (sc_273 * 0.95d), (sc_273 * 0.08d), 14d), 0d, (sc_273 * 0.04d), 0d });
_ = add_278(new Val[] { (Val)new Three.ConeGeometry((sc_273 * 0.08d), (sc_273 * 0.6d), 6d), (sc_273 * 0.3d), (sc_273 * 0.3d), ((-sc_273) * 0.1d) });
{ double k_337 = 0d;
for (; (k_337 < 5d); k_337++) { { double b_338 = (sc_273 * (0.08d + (J.N(J.C(R_274)) * 0.06d)));
_ = add_278(new Val[] { (Val)new Three.BoxGeometry(b_338, b_338, b_338), (((J.N(J.C(R_274)) - 0.5d) * sc_273) * 1.2d), ((b_338 / 2d) + (sc_273 * 0.08d)), (((J.N(J.C(R_274)) - 0.5d) * sc_273) * 0.8d) });
} } }
_ = add_278(new Val[] { (Val)new Three.CylinderGeometry((sc_273 * 1d), (sc_273 * 0.3d), ((sc_273 * 1.1d) + 40d), 8d), 0d, (((-sc_273) * 0.55d) - 20d), 0d });
} else if (J.Eq(wid_268, (Val)("mum"))) { _ = add_278(new Val[] { (Val)new Three.CylinderGeometry((sc_273 * 0.35d), (sc_273 * 0.38d), (sc_273 * 0.4d), 12d), (sc_273 * 0.3d), (sc_273 * 0.2d), 0d });
{ double k_339 = 0d;
for (; (k_339 < 4d); k_339++) { { double h_340 = (sc_273 * (0.4d + (J.N(J.C(R_274)) * 0.3d)));
_ = add_278(new Val[] { (Val)new Three.CylinderGeometry((sc_273 * 0.015d), (sc_273 * 0.02d), h_340, 4d), (((J.N(J.C(R_274)) - 0.5d) * sc_273) * 1.4d), (h_340 / 2d), (((J.N(J.C(R_274)) - 0.5d) * sc_273) * 0.8d) });
} } }
_ = add_278(new Val[] { (Val)new Three.ConeGeometry((sc_273 * 0.09d), (sc_273 * 0.55d), 5d), ((-sc_273) * 0.45d), (sc_273 * 0.27d), (sc_273 * 0.2d) });
_ = add_278(new Val[] { (Val)new Three.CylinderGeometry((sc_273 * 1d), (sc_273 * 0.3d), ((sc_273 * 1.1d) + 40d), 8d), 0d, (((-sc_273) * 0.55d) - 20d), 0d });
} else if (J.Eq(wid_268, (Val)("span"))) { { double k_341 = 0d;
for (; (k_341 < 3d); k_341++) { { double h_342 = (sc_273 * (0.5d + (J.N(J.C(R_274)) * 0.6d)));
double x_343 = (((J.N(J.C(R_274)) - 0.5d) * sc_273) * 1.4d);
double z_344 = (((J.N(J.C(R_274)) - 0.5d) * sc_273) * 0.8d);
_ = add_278(new Val[] { (Val)new Three.CylinderGeometry((sc_273 * 0.12d), (sc_273 * 0.2d), h_342, 6d), x_343, (h_342 / 2d), z_344 });
_ = add_278(new Val[] { (Val)new Three.BoxGeometry((sc_273 * 0.03d), (sc_273 * 0.03d), (sc_273 * 1.2d)), x_343, (h_342 + (sc_273 * 0.08d)), z_344 });
} } }
_ = add_278(new Val[] { (Val)new Three.CylinderGeometry((sc_273 * 1d), (sc_273 * 0.3d), ((sc_273 * 1.1d) + 40d), 8d), 0d, (((-sc_273) * 0.55d) - 20d), 0d });
} else if (J.Eq(wid_268, (Val)("sway"))) { { double k_345 = 0d;
for (; (k_345 < 4d); k_345++) { { double h_346 = (sc_273 * (0.8d + (J.N(J.C(R_274)) * 0.5d)));
double r_347 = (sc_273 * (0.05d + (J.N(J.C(R_274)) * 0.03d)));
double x_348 = (((J.N(J.C(R_274)) - 0.5d) * sc_273) * 1.3d);
double z_349 = (((J.N(J.C(R_274)) - 0.5d) * sc_273) * 0.8d);
_ = add_278(new Val[] { (Val)new Three.CylinderGeometry((r_347 * 0.6d), r_347, h_346, 8d), x_348, (h_346 / 2d), z_349 });
double cr_350 = (sc_273 * (0.2d + (J.N(J.C(R_274)) * 0.08d)));
_ = crown_279(cr_350, x_348, h_346, z_349);
_ = crown_279((cr_350 * 0.7d), (x_348 + (cr_350 * 0.8d)), (h_346 - (cr_350 * 0.3d)), z_349);
_ = crown_279((cr_350 * 0.7d), (x_348 - (cr_350 * 0.7d)), (h_346 - (cr_350 * 0.2d)), (z_349 + (cr_350 * 0.4d)));
} } }
_ = add_278(new Val[] { (Val)new Three.CylinderGeometry((sc_273 * 1d), (sc_273 * 0.25d), ((sc_273 * 1.1d) + 40d), 9d), 0d, (((-sc_273) * 0.55d) - 20d), 0d });
} else if (J.Eq(wid_268, (Val)("slip"))) { { double k_351 = 0d;
for (; (k_351 < 3d); k_351++) { { double h_352 = (sc_273 * (0.35d + (J.N(J.C(R_274)) * 0.3d)));
double r_353 = (sc_273 * (0.16d + (J.N(J.C(R_274)) * 0.08d)));
double x_354 = (((J.N(J.C(R_274)) - 0.5d) * sc_273) * 1.2d);
double z_355 = (((J.N(J.C(R_274)) - 0.5d) * sc_273) * 0.8d);
_ = add_278(new Val[] { (Val)new Three.CylinderGeometry((r_353 * 0.35d), r_353, h_352, 10d), x_354, (h_352 / 2d), z_355 });
_ = add_278(new Val[] { (Val)new Three.CylinderGeometry((r_353 * 0.22d), (r_353 * 0.3d), (h_352 * 0.5d), 8d), x_354, (h_352 * 1.2d), z_355 });
} } }
_ = add_278(new Val[] { (Val)new Three.CylinderGeometry((sc_273 * 1d), (sc_273 * 0.25d), ((sc_273 * 1.1d) + 40d), 9d), 0d, (((-sc_273) * 0.55d) - 20d), 0d });
} else if (J.Eq(wid_268, (Val)("lode"))) { { double k_356 = 0d;
for (; (k_356 < 4d); k_356++) { { double h_357 = (sc_273 * (0.5d + (J.N(J.C(R_274)) * 0.7d)));
double w_358 = (sc_273 * (0.12d + (J.N(J.C(R_274)) * 0.08d)));
_ = add_278(new Val[] { (Val)new Three.BoxGeometry(w_358, h_357, (w_358 * 0.7d)), (((J.N(J.C(R_274)) - 0.5d) * sc_273) * 1.3d), ((h_357 / 2d) - (sc_273 * 0.05d)), (((J.N(J.C(R_274)) - 0.5d) * sc_273) * 0.8d), 0d, ((J.N(J.C(R_274)) - 0.5d) * 0.25d), (J.N(J.C(R_274)) * 3d) });
} } }
_ = add_278(new Val[] { (Val)new Three.CylinderGeometry((sc_273 * 1d), (sc_273 * 0.2d), ((sc_273 * 1.1d) + 40d), 9d), 0d, (((-sc_273) * 0.55d) - 20d), 0d });
} else if (J.Eq(wid_268, (Val)("trun"))) { double h1_359 = (sc_273 * (0.5d + (J.N(J.C(R_274)) * 0.3d)));
_ = isle_281(1d);
_ = add_278(new Val[] { (Val)new Three.CylinderGeometry((sc_273 * 0.3d), (sc_273 * 0.55d), h1_359, 7d), ((-sc_273) * 0.15d), (h1_359 / 2d), 0d });
{ double k_360 = 0d;
for (; (k_360 < 2d); k_360++) { { double w_361 = (sc_273 * (0.6d + (J.N(J.C(R_274)) * 0.4d)));
_ = add_278(new Val[] { (Val)new Three.BoxGeometry(w_361, (sc_273 * 0.06d), (sc_273 * 0.08d)), (((J.N(J.C(R_274)) - 0.5d) * sc_273) * 0.6d), (h1_359 * (0.3d + (J.N(J.C(R_274)) * 0.4d))), (((J.N(J.C(R_274)) - 0.5d) * sc_273) * 0.6d), 0d, (J.N(J.C(R_274)) * 3d) });
} } }
} else if (J.Eq(wid_268, (Val)("weir"))) { double h1_362 = (sc_273 * (0.5d + (J.N(J.C(R_274)) * 0.4d)));
_ = add_278(new Val[] { (Val)new Three.CylinderGeometry((sc_273 * 0.9d), sc_273, h1_362, 9d), 0d, (h1_362 / 2d), 0d });
_ = add_278(new Val[] { (Val)new Three.CylinderGeometry((sc_273 * 0.5d), (sc_273 * 0.6d), (h1_362 * 0.8d), 9d), (((J.N(J.C(R_274)) - 0.5d) * sc_273) * 0.3d), (h1_362 * 1.4d), (((J.N(J.C(R_274)) - 0.5d) * sc_273) * 0.3d) });
_ = add_278(new Val[] { (Val)new Three.CylinderGeometry((sc_273 * 0.95d), (sc_273 * 0.2d), ((sc_273 * 1.2d) + 40d), 9d), 0d, (((-sc_273) * 0.6d) - 20d), 0d });
} else if (J.Eq(wid_268, (Val)("tind"))) { _ = isle_281(0d);
{ double k_363 = 0d;
for (; (k_363 < 4d); k_363++) { { double a_364 = (J.N(J.C(R_274)) * 6.283d);
double d_365 = ((sc_273 * J.N(J.C(R_274))) * 0.5d);
_ = add_278(new Val[] { (Val)new Three.ConeGeometry((sc_273 * (0.08d + (J.N(J.C(R_274)) * 0.06d))), (sc_273 * (0.2d + (J.N(J.C(R_274)) * 0.25d))), 5d), (Lib.Cos(a_364) * d_365), (sc_273 * 0.3d), (Lib.Sin(a_364) * d_365) });
} } }
} else if (J.Eq(wid_268, (Val)("year"))) { _ = isle_281(0d);
{ double k_366 = 0d;
for (; (k_366 < 5d); k_366++) { { double a_367 = (J.N(J.C(R_274)) * 6.283d);
double d_368 = ((sc_273 * J.N(J.C(R_274))) * 0.6d);
double h_369 = (sc_273 * (0.25d + (J.N(J.C(R_274)) * 0.3d)));
_ = add_278(new Val[] { (Val)new Three.CylinderGeometry((sc_273 * 0.03d), (sc_273 * 0.05d), h_369, 5d), (Lib.Cos(a_367) * d_368), ((sc_273 * 0.18d) + (h_369 / 2d)), (Lib.Sin(a_367) * d_368) });
_ = crown_279((sc_273 * (0.12d + (J.N(J.C(R_274)) * 0.07d))), (Lib.Cos(a_367) * d_368), ((sc_273 * 0.18d) + h_369), (Lib.Sin(a_367) * d_368));
} } }
} else if (J.Eq(wid_268, (Val)("ring"))) { _ = isle_281(1d);
{ double k_370 = 0d;
for (; (k_370 < 3d); k_370++) { { double a_371 = (J.N(J.C(R_274)) * 6.283d);
double d_372 = (sc_273 * (0.1d + (J.N(J.C(R_274)) * 0.5d)));
double h_373 = (sc_273 * (0.3d + (J.N(J.C(R_274)) * 0.4d)));
_ = add_278(new Val[] { (Val)new Three.BoxGeometry((sc_273 * 0.12d), h_373, (sc_273 * 0.08d)), (Lib.Cos(a_371) * d_372), ((sc_273 * 0.18d) + (h_373 / 2d)), (Lib.Sin(a_371) * d_372) });
} } }
if ((J.N(J.C(R_274)) < 0.7d)) { _ = add_278(new Val[] { (Val)new Three.TorusGeometry((sc_273 * 0.32d), (sc_273 * 0.07d), 5d, 14d), (((J.N(J.C(R_274)) - 0.5d) * sc_273) * 0.6d), (sc_273 * 0.5d), (((J.N(J.C(R_274)) - 0.5d) * sc_273) * 0.6d), 0d, 0d, (J.N(J.C(R_274)) * 3d) });
}
} else if (J.Eq(wid_268, (Val)("tee"))) { _ = isle_281(1d);
if ((J.N(J.C(R_274)) < 0.6d)) { double h_374 = (sc_273 * (0.8d + (J.N(J.C(R_274)) * 0.5d)));
double a_375 = (J.N(J.C(R_274)) * 6.283d);
_ = add_278(new Val[] { (Val)new Three.CylinderGeometry((sc_273 * 0.07d), (sc_273 * 0.12d), h_374, 6d), (sc_273 * 0.2d), ((sc_273 * 0.18d) + (h_374 / 2d)), 0d });
{ double k_376 = 0d;
for (; (k_376 < 2d); k_376++) { { _ = add_278(new Val[] { (Val)new Three.BoxGeometry((sc_273 * 0.06d), (h_374 * 0.9d), (sc_273 * 0.02d)), (sc_273 * 0.2d), ((sc_273 * 0.18d) + (h_374 * 0.92d)), (sc_273 * 0.1d), 0d, (((k_376 * Math.PI) / 2d) + a_375), 0d });
} } }
}
} else if ((J.Eq(wid_268, (Val)("tide")) || J.Eq(wid_268, (Val)("bub")))) { double h_377 = ((sc_273 * (1d + (J.N(J.C(R_274)) * 1.1d))) + 60d);
double w_378 = (sc_273 * (0.22d + (J.N(J.C(R_274)) * 0.16d)));
_ = J.C(put_275, butte_26(w_378, h_377, (J.N(J.C(R_274)) * 90d)), 0d, ((h_377 / 2d) - 70d), 0d);
if ((J.N(J.C(R_274)) < 0.7d)) { _ = J.C(put_275, butte_26((w_378 * 0.4d), (h_377 * 0.72d), (J.N(J.C(R_274)) * 90d)), (w_378 * 2.1d), ((h_377 * 0.36d) - 70d), (w_378 * 0.6d));
}
if ((J.N(J.C(R_274)) < 0.4d)) { _ = add_278(new Val[] { (Val)new Three.TorusGeometry((sc_273 * 0.5d), (sc_273 * 0.13d), 6d, 14d, (Math.PI * 0.95d)), (sc_273 * 0.55d), ((h_377 - 74d) - (sc_273 * 0.55d)), 0d });
}
} else if (J.Eq(wid_268, (Val)("rime"))) { { double k_379 = 0d;
for (; (k_379 < 3d); k_379++) { { double h_380 = (sc_273 * (1.2d + (J.N(J.C(R_274)) * 1.6d)));
_ = add_278(new Val[] { (Val)new Three.ConeGeometry((sc_273 * (0.4d + (J.N(J.C(R_274)) * 0.3d))), h_380, 7d), ((J.N(J.C(R_274)) - 0.5d) * sc_273), ((h_380 / 2d) - 25d), ((J.N(J.C(R_274)) - 0.5d) * sc_273) });
} } }
} else if (J.Eq(wid_268, (Val)("cinder"))) { double h_381 = (sc_273 * (0.9d + (J.N(J.C(R_274)) * 0.8d)));
_ = add_278(new Val[] { (Val)new Three.CylinderGeometry((sc_273 * 0.18d), (sc_273 * 0.9d), h_381, 9d), 0d, ((h_381 / 2d) - 30d), 0d });
} else if (J.Eq(wid_268, (Val)("dune"))) { double h_382 = (sc_273 * (0.6d + (J.N(J.C(R_274)) * 0.7d)));
double w_383 = (sc_273 * (0.5d + (J.N(J.C(R_274)) * 0.4d)));
_ = J.C(put_275, butte_26(w_383, (h_382 + 45d), (J.N(J.C(R_274)) * 90d)), 0d, ((h_382 - 45d) / 2d), 0d);
if ((J.N(J.C(R_274)) < 0.7d)) { _ = J.C(put_275, butte_26((sc_273 * 0.15d), ((h_382 * 0.8d) + 45d), (J.N(J.C(R_274)) * 90d)), (w_383 * 1.9d), (((h_382 * 0.8d) - 45d) / 2d), 0d);
}
} else if (J.Eq(wid_268, (Val)("clock"))) { if ((J.N(J.C(R_274)) < 0.5d)) { Val g_384 = (Val)new Three.TorusGeometry((sc_273 * 0.7d), (sc_273 * 0.1d), 5d, 18d);
_ = add_278(new Val[] { g_384, 0d, (sc_273 * 0.4d), 0d, 0d, 0d, (J.N(J.C(R_274)) * 3d) });
{ double k_385 = 0d;
for (; (k_385 < 8d); k_385++) { { double a_386 = ((k_385 / 8d) * 6.283d);
_ = add_278(new Val[] { (Val)new Three.BoxGeometry((sc_273 * 0.18d), (sc_273 * 0.18d), (sc_273 * 0.12d)), ((Lib.Cos(a_386) * sc_273) * 0.82d), ((sc_273 * 0.4d) + ((Lib.Sin(a_386) * sc_273) * 0.82d)), 0d });
} } }
} else { _ = isle_281(2d);
}
} else if (J.Eq(wid_268, (Val)("storm"))) { double L_387 = (sc_273 * (0.8d + (J.N(J.C(R_274)) * 0.5d)));
{ double k_388 = 0d;
for (; (k_388 < 26d); k_388++) { { double a_389 = (J.N(J.C(R_274)) * 6.283d);
double d_390 = Math.Sqrt(J.N(J.C(R_274)));
double tall_391 = ((Math.Pow((1d - d_390), 0.7d) * sc_273) * 1.05d);
double y_392 = (tall_391 * J.N(J.C(R_274)));
double r_393 = (sc_273 * ((0.13d + (0.17d * (1d - d_390))) + (0.05d * J.N(J.C(R_274)))));
_ = (shade_277 = (0.9d + ((0.12d * y_392) / sc_273)));
Val g_394 = worn_24((Val)new Three.SphereGeometry(r_393, 9d, 6d), (Val)(true));
Val q_395 = J.Get(J.Get(g_394, N.attributes, ref S[512]), N.position, ref S[513]);
{ double i_396 = 0d;
for (; (i_396 < J.N(J.Get(q_395, N.count, ref S[515]))); i_396++) { { if (((J.N(J.M(q_395, N.getY, ref S[517], i_396)) + y_392) < 0d)) { _ = J.M(q_395, N.setY, ref S[518], i_396, ((-y_392) + ((J.N(J.M(q_395, N.getY, ref S[519], i_396)) + y_392) * 0.25d)));
}
} } }
_ = J.M(g_394, N.computeVertexNormals, ref S[520]);
_ = J.C(put_275, g_394, ((Lib.Cos(a_389) * d_390) * L_387), y_392, (((Lib.Sin(a_389) * d_390) * L_387) * 0.7d));
} } }
_ = (shade_277 = 1d);
} else if (J.Eq(wid_268, (Val)("moon"))) { _ = J.C(put_275, rock_23((sc_273 * 0.55d), (sc_273 * 0.16d), (sc_273 * 0.5d), (J.N(J.C(R_274)) * 90d)), 0d, 0d, 0d, ((J.N(J.C(R_274)) - 0.5d) * 0.5d), ((J.N(J.C(R_274)) - 0.5d) * 0.5d));
if ((J.N(J.C(R_274)) < 0.6d)) { _ = J.C(put_275, rock_23((sc_273 * 0.2d), (sc_273 * 0.06d), (sc_273 * 0.22d), (J.N(J.C(R_274)) * 90d)), (sc_273 * 0.8d), (sc_273 * 0.2d), 0d);
}
} else if (J.Eq(wid_268, (Val)("bloom"))) { _ = isle_281(0d);
{ double k_397 = 0d;
for (; (k_397 < 3d); k_397++) { { double h_398 = (sc_273 * (0.6d + (J.N(J.C(R_274)) * 0.9d)));
double a_399 = (J.N(J.C(R_274)) * 6.283d);
double d_400 = ((J.N(J.C(R_274)) * sc_273) * 0.5d);
_ = add_278(new Val[] { (Val)new Three.CylinderGeometry((sc_273 * 0.03d), (sc_273 * 0.05d), h_398, 5d), (Lib.Cos(a_399) * d_400), ((sc_273 * 0.16d) + (h_398 / 2d)), (Lib.Sin(a_399) * d_400) });
_ = add_278(new Val[] { J.M((Val)new Three.SphereGeometry((sc_273 * 0.2d), 8d, 5d), N.scale, ref S[521], 1d, 0.35d, 1d), (Lib.Cos(a_399) * d_400), ((sc_273 * 0.16d) + h_398), (Lib.Sin(a_399) * d_400) });
} } }
} else if (J.Eq(wid_268, (Val)("echo"))) { double h_401 = (sc_273 * J.N(J.Add((Val)(1.2d), J.C(R_274))));
_ = add_278(new Val[] { (Val)new Three.CylinderGeometry((sc_273 * 0.2d), (sc_273 * 0.26d), (h_401 + 50d), 6d), ((-sc_273) * 0.4d), ((h_401 - 50d) / 2d), 0d });
_ = add_278(new Val[] { (Val)new Three.CylinderGeometry((sc_273 * 0.2d), (sc_273 * 0.26d), (h_401 + 50d), 6d), (sc_273 * 0.4d), ((h_401 - 50d) / 2d), 0d });
_ = add_278(new Val[] { (Val)new Three.BoxGeometry((sc_273 * 1.2d), (sc_273 * 0.18d), (sc_273 * 0.3d)), 0d, h_401, 0d });
} else { _ = isle_281((2d + Math.Floor((J.N(J.C(R_274)) * 3d))));
}
























return default(Val);
}
}
}
