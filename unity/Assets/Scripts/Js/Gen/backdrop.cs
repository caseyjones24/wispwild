// Written by unity/tools/translate from src/backdrop.js. Do not edit: change the browser game and run the tool again.
#pragma warning disable
using System;
using Unity.IL2CPP.CompilerServices;

namespace Wisp.Js {
[Il2CppSetOption(Option.NullChecks, false), Il2CppSetOption(Option.ArrayBoundsChecks, false)]
public static class M_backdrop {
static readonly Site[] S = new Site[517];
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
Val w_64 = J.M(M_voyage.WORLDS_16, N.find, ref S[35], J.F1((_6, x_65) => (Val)(J.Eq(J.Get(x_65, N.id, ref S[36]), id_63))));
return (Val)new Three.Vector2((Lib.Cos(J.N(J.Get(w_64, N.a, ref S[37]))) * J.Gn(w_64, N.r, ref S[38])), (Lib.Sin(J.N(J.Get(w_64, N.a, ref S[39]))) * J.Gn(w_64, N.r, ref S[40])));
}));
glowTex_44 = radial_17(J.A(J.A(0d, "rgba(255,255,255,0.8)"), J.A(0.35d, "rgba(255,255,255,0.25)"), J.A(1d, "rgba(255,255,255,0)")), 128d);
_ = J.Set(self, N.planets, ref S[64], J.M(M_voyage.WORLDS_16, N.map, ref S[42], J.F2((_7, w_66, i_67) => { Val g_68 = (Val)new Three.Group();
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
{ Arr t6 = J.It(M_world.ISLANDS_127); for (int it6 = 0; it6 < t6.n; it6++) { Val isl_74 = t6.a[it6];
{ Val wid_75 = J.C(M_atlas.worldOfLevel_16, M_world.LEVEL_OF_131(J.Get(isl_74, N.id, ref S[65])));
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
_ = (z0_80 = Lib.Min(z0_80, J.Gn(i_87, N.cz, ref S[71])));
_ = (z1_81 = Lib.Max(z1_81, J.Gn(i_87, N.cz, ref S[72])));
_ = (y_82 += J.Gn(i_87, N.cy, ref S[73]));
} } }
C_83 = (Val)new Three.Vector3(((x0_78 + x1_79) / 2d), (y_82 / J.Len(isls_77)), ((z0_80 + z1_81) / 2d));
double ext_84 = 0d;
{ Arr t10 = J.It(isls_77); for (int it10 = 0; it10 < t10.n; it10++) { Val i_88 = t10.a[it10];
{ _ = (ext_84 = Lib.Max(ext_84, (Lib.Hypot((J.Gn(i_88, N.cx, ref S[74]) - J.Xn(C_83, ref S[75])), (J.Gn(i_88, N.cz, ref S[76]) - J.Zn(C_83, ref S[77]))) + (J.N(J.Get(i_88, N.R, ref S[78])) * J.N((J.T(out Val t11, J.Get(i_88, N.S, ref S[79])) ? t11 : (Val)(1d)))))));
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
if (!J.Eq(wid_122, J.Get(self, N.world, ref S[129]))) { { Arr t15 = J.It(J.Get(self, N.ring, ref S[130])); for (int it15 = 0; it15 < t15.n; it15++) { Val m_133 = t15.a[it15];
{ _ = J.M(m_133, N.removeFromParent, ref S[131]);
_ = J.M(J.Get(m_133, N.geometry, ref S[132]), N.dispose, ref S[133]);
_ = J.M(J.Get(m_133, N.material, ref S[134]), N.dispose, ref S[135]);
} } }
_ = J.Set(self, N.ring, ref S[137], (J.T(out Val t16, (J.Is1(out Val t17, J.Get(self, N.make, ref S[136])) && J.NN(out Val t18, J.GetK(t17, wid_122)) ? J.CS(t18, t17) : default(Val))) ? t16 : J.A()));
_ = J.Set(self, N.world, ref S[138], wid_122);
}
Val fog_123 = J.Get(J.Get(J.Get(G_119, N.scene, ref S[139]), N.fog, ref S[140]), N.color, ref S[141]);
{ Arr t19 = J.It(J.Get(self, N.ring, ref S[142])); for (int it19 = 0; it19 < t19.n; it19++) { Val m_134 = t19.a[it19];
{ _ = J.M(J.M(J.Get(J.Get(m_134, N.material, ref S[143]), N.color, ref S[144]), N.copy, ref S[145], fog_123), N.multiplyScalar, ref S[146], (J.N(J.Get(J.Get(m_134, N.userData, ref S[147]), N.k, ref S[148])) * (J.Eq(wid_122, (Val)("storm")) ? 1.35d : 1d)));
} } }
Val here_124 = J.M(self, N.mapPos, ref S[149], (J.Eq(wid_122, (Val)("sun")) ? (Val)("sun") : (J.T(J.M(M_voyage.WORLDS_16, N.some, ref S[150], J.F1((_14, w_135) => (Val)(J.Eq(J.Get(w_135, N.id, ref S[151]), wid_122))))) ? wid_122 : (Val)("wisp"))));
double bs_125 = Lib.Atan2((-J.Yn(here_124, ref S[152])), (-J.Xn(here_124, ref S[153])));
double dSun_126 = Lib.Max(J.N(J.M(here_124, N.length, ref S[154])), 10d);
double lit_127 = ((J.T(J.Get(s_120, N.sunEnd, ref S[155])) || J.T((J.NN(out Val t20, J.Get(s_120, N.sun, ref S[156])) ? J.Get(t20, N.given, ref S[157]) : default(Val)))) ? 1d : (J.T((J.NN(out Val t21, J.Get(G_119, N.opening, ref S[158])) ? J.Get(t21, N.day, ref S[159]) : default(Val))) ? (0.22d + (0.7d * J.N(J.Get(J.Get(G_119, N.opening, ref S[160]), N.day, ref S[161])))) : (0.22d + (0.42d * Lib.Min(1d, (J.N((J.T(out Val t22, (J.NN(out Val t23, J.Get(G_119, N.missions, ref S[162])) && J.NN(out Val t24, J.Get(t23, N.count, ref S[163])) ? J.CS(t24, t23) : default(Val))) ? t22 : (Val)(0d))) / 14d))))));
Val op_128 = ((J.T((J.NN(out Val t25, J.Get(G_119, N.opening, ref S[164])) ? J.Get(t25, N.playing, ref S[165]) : default(Val))) && J.Eq(J.Get(J.Get(G_119, N.opening, ref S[166]), N.stage, ref S[167]), (Val)("before"))) ? J.Get(G_119, N.opening, ref S[168]) : Val.Null);
bool whole_129 = ((lit_127 == 1d) || (!!J.T(op_128) && (J.Gn(op_128, N.apart, ref S[169]) == 0d)));
double pulse_130 = ((lit_127 < 1d) ? (1d + ((Lib.Sin((J.N(J.Get(self, N.t, ref S[170])) * 1.1d)) * 0.06d) * (1d - lit_127))) : 1d);
bool onSun_131 = J.Eq(wid_122, (Val)("sun"));
_ = J.Set(J.Get(self, N.disc, ref S[175]), N.visible, ref S[176], J.Set(J.Get(self, N.corona, ref S[173]), N.visible, ref S[174], !onSun_131));
_ = J.Set(J.Get(self, N.gloam, ref S[178]), N.visible, ref S[179], (!onSun_131 && (lit_127 < 1d)));
if (onSun_131) { { Arr t30 = J.It(J.Get(self, N.wedges, ref S[180])); for (int it30 = 0; it30 < t30.n; it30++) { Val w_136 = t30.a[it30];
{ _ = J.Set(J.Get(w_136, N.m, ref S[182]), N.visible, ref S[183], false);
} } }
}
if (!onSun_131) { double r_137 = Lib.Min(90d, Lib.Max(30d, (2600d / dSun_126)));
_ = J.M(J.M(J.Get(J.Get(self, N.disc, ref S[184]), N.position, ref S[185]), N.copy, ref S[186], J.Get(cam_121, N.position, ref S[187])), N.addScaledVector, ref S[188], J.Get(self, N.dir, ref S[189]), (D_12 + 20d));
_ = J.M(J.Get(J.Get(self, N.corona, ref S[190]), N.position, ref S[191]), N.copy, ref S[192], J.Get(J.Get(self, N.disc, ref S[193]), N.position, ref S[194]));
_ = J.M(J.Get(J.Get(self, N.disc, ref S[195]), N.quaternion, ref S[196]), N.copy, ref S[197], J.Get(cam_121, N.quaternion, ref S[198]));
_ = J.M(J.Get(J.Get(self, N.corona, ref S[199]), N.quaternion, ref S[200]), N.copy, ref S[201], J.Get(cam_121, N.quaternion, ref S[202]));
_ = J.M(J.Get(J.Get(self, N.disc, ref S[203]), N.scale, ref S[204]), N.setScalar, ref S[205], (r_137 * 2d));
_ = J.M(J.Get(J.Get(self, N.corona, ref S[206]), N.scale, ref S[207]), N.setScalar, ref S[208], ((r_137 * (5d + (5d * lit_127))) * pulse_130));
_ = J.M(J.M(J.Get(J.Get(self, N.gloam, ref S[209]), N.position, ref S[210]), N.copy, ref S[211], J.Get(cam_121, N.position, ref S[212])), N.addScaledVector, ref S[213], J.Get(self, N.dir, ref S[214]), (D_12 + 10d));
_ = J.M(J.Get(J.Get(self, N.gloam, ref S[215]), N.quaternion, ref S[216]), N.copy, ref S[217], J.Get(cam_121, N.quaternion, ref S[218]));
_ = J.M(J.Get(J.Get(self, N.gloam, ref S[219]), N.scale, ref S[220]), N.setScalar, ref S[221], (((r_137 * 2d) * Lib.Max(0d, (0.86d - (0.5d * lit_127)))) * (2d - pulse_130)));
_ = J.M(J.M(J.Get(J.Get(J.Get(self, N.disc, ref S[222]), N.material, ref S[223]), N.color, ref S[224]), N.copy, ref S[225], J.M(J.M(J.M(cA_15, N.set, ref S[226], 16742970d), N.lerp, ref S[227], J.M(cB_16, N.set, ref S[228], 16762992d), Lib.Min(1d, (lit_127 * 1.3d))), N.lerp, ref S[229], J.M(cB_16, N.set, ref S[230], 16774360d), (Lib.Max(0d, (lit_127 - 0.6d)) * 2.5d))), N.multiplyScalar, ref S[231], pulse_130);
if (!whole_129) { _ = J.M(J.Get(J.Get(J.Get(self, N.disc, ref S[232]), N.material, ref S[233]), N.color, ref S[234]), N.multiplyScalar, ref S[235], (J.T(op_128) ? 0.25d : 0.3d));
}
if (whole_129) { _ = J.Set(J.Get(self, N.gloam, ref S[237]), N.visible, ref S[238], false);
}
{ Arr t33 = J.It(J.Get(self, N.wedges, ref S[239])); for (int it33 = 0; it33 < t33.n; it33++) { Val w_138 = t33.a[it33];
{ Val on_139 = (J.T(out Val t34, (Val)(!whole_129)) ? (J.T(op_128) ? (Val)((J.Gn(op_128, N.apart, ref S[241]) < 1d)) : M_road.hasPiece_22(s_120, J.Get(w_138, N.q, ref S[242]))) : t34);
_ = J.Set(J.Get(w_138, N.m, ref S[244]), N.visible, ref S[245], on_139);
if (!J.T(on_139)) { continue;
}
double k_140 = (J.T(op_128) ? J.Gn(op_128, N.apart, ref S[246]) : 0d);
double sz_141 = (r_137 * 2d);
_ = J.M(J.Get(J.Get(w_138, N.m, ref S[247]), N.position, ref S[248]), N.copy, ref S[249], J.Get(J.Get(self, N.disc, ref S[250]), N.position, ref S[251]));
_ = J.M(J.Get(J.Get(w_138, N.m, ref S[252]), N.quaternion, ref S[253]), N.copy, ref S[254], J.Get(cam_121, N.quaternion, ref S[255]));
_ = J.M(J.Get(J.Get(w_138, N.m, ref S[256]), N.scale, ref S[257]), N.setScalar, ref S[258], (sz_141 * (1d - (k_140 * 0.6d))));
_ = J.M(J.M(tmp_14, N.set, ref S[259], Lib.Cos(J.N(J.Get(w_138, N.a, ref S[260]))), Lib.Sin(J.N(J.Get(w_138, N.a, ref S[261]))), 0d), N.applyQuaternion, ref S[262], J.Get(cam_121, N.quaternion, ref S[263]));
_ = J.M(J.Get(J.Get(w_138, N.m, ref S[264]), N.position, ref S[265]), N.addScaledVector, ref S[266], tmp_14, (sz_141 * (0.01d + (k_140 * 1.5d))));
_ = J.M(J.Get(J.Get(J.Get(w_138, N.m, ref S[267]), N.material, ref S[268]), N.color, ref S[269]), N.setRGB, ref S[270], (1.05d * pulse_130), (0.86d * pulse_130), (0.5d * pulse_130));
} } }
_ = J.M(J.M(J.Get(J.Get(J.Get(self, N.corona, ref S[271]), N.material, ref S[272]), N.color, ref S[273]), N.copy, ref S[274], J.M(J.M(cA_15, N.set, ref S[275], 9056280d), N.lerp, ref S[276], J.M(cB_16, N.set, ref S[277], 16756816d), lit_127)), N.multiplyScalar, ref S[278], (0.25d + (0.55d * lit_127)));
}
if (J.T(J.Get(J.Get(J.Get(J.Get(self, N.sky, ref S[279]), N.material, ref S[280]), N.uniforms, ref S[281]), N.uSunK, ref S[282]))) { _ = J.Set(J.Get(J.Get(J.Get(J.Get(self, N.sky, ref S[287]), N.material, ref S[288]), N.uniforms, ref S[289]), N.uSunK, ref S[290]), N.value, ref S[291], (onSun_131 ? 0d : lit_127));
}
Val wonderPlanet_132 = (J.NN(out Val t38, J.Get(G_119, N.wonders, ref S[292])) && J.NN(out Val t37, J.Get(t38, N.planet, ref S[293])) ? J.Get(t37, N.visible, ref S[294]) : default(Val));
{ Arr t39 = J.It(J.Get(self, N.planets, ref S[295])); for (int it39 = 0; it39 < t39.n; it39++) { Val p_142 = t39.a[it39];
{ Val id_143 = J.Get(J.Get(p_142, N.w, ref S[296]), N.id, ref S[297]);
Val show_144 = (J.T(out Val t40, (J.T(out Val t41, (Val)(!J.Eq(id_143, wid_122))) ? (J.T(J.GetK(M_keepsakes.KNOWN_12, id_143)) ? J.CS(J.GetK(J.Tmp(out Val t42, M_keepsakes.KNOWN_12), id_143), t42, s_120) : (Val)(!!J.T((J.NN(out Val t43, J.Get(s_120, N.wonders, ref S[298])) ? J.GetK(t43, id_143) : default(Val))))) : t41)) ? (Val)(!(J.Eq(id_143, (Val)("cinder")) && J.T(wonderPlanet_132))) : t40);
_ = J.Set(J.Get(p_142, N.g, ref S[300]), N.visible, ref S[301], show_144);
if (!J.T(show_144)) { continue;
}
Val q_145 = J.M(self, N.mapPos, ref S[302], id_143);
double bj_146 = Lib.Atan2((J.Yn(q_145, ref S[303]) - J.Yn(here_124, ref S[304])), (J.Xn(q_145, ref S[305]) - J.Xn(here_124, ref S[306])));
double dist_147 = Lib.Max(8d, J.N(J.M(q_145, N.distanceTo, ref S[307], here_124)));
double az_148 = (J.Gn(self, N.azSun, ref S[308]) + (bj_146 - bs_125));
double el_149 = J.Gn(p_142, N.elev, ref S[309]);
_ = J.M(tmp_14, N.set, ref S[310], (Lib.Cos(az_148) * Lib.Cos(el_149)), Lib.Sin(el_149), (Lib.Sin(az_148) * Lib.Cos(el_149)));
_ = J.M(J.M(J.Get(J.Get(p_142, N.g, ref S[311]), N.position, ref S[312]), N.copy, ref S[313], J.Get(cam_121, N.position, ref S[314])), N.addScaledVector, ref S[315], tmp_14, D_12);
double r_150 = Lib.Min(34d, Lib.Max(7d, ((J.N(J.Get(J.Get(p_142, N.w, ref S[316]), N.size, ref S[317])) * 520d) / dist_147)));
_ = J.M(J.Get(J.Get(p_142, N.g, ref S[318]), N.scale, ref S[319]), N.setScalar, ref S[320], r_150);
_ = J.M(J.Get(J.Get(p_142, N.halo, ref S[321]), N.quaternion, ref S[322]), N.copy, ref S[323], J.Get(cam_121, N.quaternion, ref S[324]));
_ = J.M(J.Get(J.Get(p_142, N.halo, ref S[325]), N.scale, ref S[326]), N.setScalar, ref S[327], 4.2d);
bool awake_151 = !!J.T((J.NN(out Val t45, J.Get(p_142, N.hall, ref S[328])) && J.NN(out Val t46, J.Get(t45, N.awake, ref S[329])) ? J.CS(t46, t45, s_120) : default(Val)));
bool beaten_152 = !!J.T((J.NN(out Val t47, J.Get(p_142, N.hall, ref S[330])) && J.NN(out Val t48, J.Get(t47, N.guard, ref S[331])) ? J.CS(t48, t47, s_120) : default(Val)));
_ = J.M(J.Get(J.Get(p_142, N.mat, ref S[332]), N.color, ref S[333]), N.set, ref S[334], J.Get(J.Get(p_142, N.w, ref S[335]), N.col, ref S[336]));
if (!awake_151) { _ = J.M(J.Get(J.Get(p_142, N.mat, ref S[337]), N.color, ref S[338]), N.lerp, ref S[339], J.M(cB_16, N.set, ref S[340], 13160672d), 0.6d);
}
_ = J.M(J.M(J.Get(J.Get(p_142, N.mat, ref S[341]), N.emissive, ref S[342]), N.copy, ref S[343], J.Get(J.Get(p_142, N.mat, ref S[344]), N.color, ref S[345])), N.multiplyScalar, ref S[346], (awake_151 ? 0.35d : 0.45d));
_ = J.Set(J.Get(p_142, N.halo, ref S[348]), N.visible, ref S[349], true);
_ = J.M(J.M(J.Get(J.Get(J.Get(p_142, N.halo, ref S[350]), N.material, ref S[351]), N.color, ref S[352]), N.copy, ref S[353], J.Get(J.Get(p_142, N.mat, ref S[354]), N.color, ref S[355])), N.multiplyScalar, ref S[356], (awake_151 ? 1d : 0.3d));
_ = J.Set(J.Get(p_142, N.ring, ref S[360]), N.visible, ref S[361], (beaten_152 || !!(J.T(J.Get(J.Get(p_142, N.w, ref S[358]), N.ring, ref S[359])) && awake_151)));
_ = J.Set(J.Tmp(out Val t52, J.Get(J.Get(p_142, N.ball, ref S[362]), N.rotation, ref S[363])), N.y, ref S[365], (J.Yn(t52, ref S[364]) + (J.N(dt_118) * 0.05d)));
} } }
return default(Val);
}
public static Val radial_17(Val stops_28, double n_29) { Val c_30 = J.M(Lib.g_document, N.createElement, ref S[366], "canvas");
_ = J.Set(c_30, N.width, ref S[368], J.Set(c_30, N.height, ref S[367], n_29));
Val g_31 = J.M(c_30, N.getContext, ref S[369], "2d");
Val gr_32 = J.M(g_31, N.createRadialGradient, ref S[370], (n_29 / 2d), (n_29 / 2d), 0d, (n_29 / 2d), (n_29 / 2d), (n_29 / 2d));
{ Arr t53 = J.It(stops_28); for (int it53 = 0; it53 < t53.n; it53++) { Val t_34 = J.At(t53.a[it53], 0d);
Val col_35 = J.At(t53.a[it53], 1d);
{ _ = J.M(gr_32, N.addColorStop, ref S[371], t_34, col_35);
} } }
_ = J.Set(g_31, N.fillStyle, ref S[372], gr_32);
_ = J.M(g_31, N.fillRect, ref S[373], 0d, 0d, n_29, n_29);
Val tex_33 = (Val)new Three.CanvasTexture(c_30);
_ = J.Set(tex_33, N.colorSpace, ref S[374], Three.SRGBColorSpace);
return tex_33;
}
public static Val rng_18(Val seed_36) { return Lib.Quick_dice(seed_36);
}
public static double H3_20(double x_153, double y_154, double z_155) { double s_156 = (Lib.Sin((((x_153 * 127.1d) + (y_154 * 311.7d)) + (z_155 * 74.7d))) * 43758.5453d);
return (s_156 - Math.Floor(s_156));
}
public static double ease_21(double t_157) => ((t_157 * t_157) * (3d - (2d * t_157)));
public static double noise_22(double x_158, double y_159, double z_160) { double i_161 = Math.Floor(x_158);
double j_162 = Math.Floor(y_159);
double k_163 = Math.Floor(z_160);
double u_164 = ease_21((x_158 - i_161));
double v_165 = ease_21((y_159 - j_162));
double w_166 = ease_21((z_160 - k_163));
double m_167(double a_168, double b_169, double t_170) => (a_168 + ((b_169 - a_168) * t_170));
return ((m_167(m_167(m_167(H3_20(i_161, j_162, k_163), H3_20((i_161 + 1d), j_162, k_163), u_164), m_167(H3_20(i_161, (j_162 + 1d), k_163), H3_20((i_161 + 1d), (j_162 + 1d), k_163), u_164), v_165), m_167(m_167(H3_20(i_161, j_162, (k_163 + 1d)), H3_20((i_161 + 1d), j_162, (k_163 + 1d)), u_164), m_167(H3_20(i_161, (j_162 + 1d), (k_163 + 1d)), H3_20((i_161 + 1d), (j_162 + 1d), (k_163 + 1d)), u_164), v_165), w_166) * 2d) - 1d);
}
public static Val rock_23(double r_171, double up_172, double down_173, double seed_174) { double N_175 = Lib.Round((44d * J.N(FINE_11)));
Val pos_176 = J.A();
Val idx_177 = J.A();
double ring_178(double a_185, double f_186, double k_187) => noise_22(((Lib.Cos(a_185) * f_186) + seed_174), (Lib.Sin(a_185) * f_186), k_187);
double rim_179(double a_188) => (r_171 * ((1d + (0.2d * ring_178(a_188, 1.6d, 3d))) + (0.1d * ring_178(a_188, 5d, 8d))));
Val top_180 = J.A(0d, 0.3d, 0.55d, 0.78d, 0.92d, 1d);
Val low_181 = J.A(J.A(0.03d, 1.03d), J.A(0.1d, 0.97d), J.A(0.17d, 0.98d), J.A(0.26d, 0.82d), J.A(0.36d, 0.76d), J.A(0.47d, 0.56d), J.A(0.6d, 0.43d), J.A(0.74d, 0.25d), J.A(0.88d, 0.12d), J.A(1d, 0.02d));
Val tips_182 = J.M(J.A(0d, 1d, 2d, 3d), N.map, ref S[375], J.F1((_24, k_189) => { double a_190 = ((J.N(k_189) * 1.7d) + seed_174);
double d_191 = (0.3d + (0.32d * H3_20(J.N(k_189), seed_174, 1d)));
return J.A((Lib.Cos(a_190) * d_191), (Lib.Sin(a_190) * d_191), (0.55d + (0.6d * H3_20(seed_174, J.N(k_189), 2d))));
}));
{ Arr t54 = J.It(top_180); for (int it54 = 0; it54 < t54.n; it54++) { Val t_192 = t54.a[it54];
{ { double i_193 = 0d;
for (; (i_193 < N_175); i_193++) { { double a_194 = ((i_193 / N_175) * 6.283185d);
double d_195 = (rim_179(a_194) * J.N(t_192));
double x_196 = (Lib.Cos(a_194) * d_195);
double z_197 = (Lib.Sin(a_194) * d_195);
_ = J.M(pos_176, N.push, ref S[376], x_196, (((up_172 * (1d - (J.N(t_192) * J.N(t_192)))) * (0.7d + (0.9d * noise_22((((x_196 / r_171) * 2.4d) + seed_174), ((z_197 / r_171) * 2.4d), 1d)))) + (((up_172 * 0.35d) * ring_178(a_194, 2.5d, 5d)) * J.N(t_192))), z_197);
} } }
} } }
{ Arr t55 = J.It(low_181); for (int it55 = 0; it55 < t55.n; it55++) { Val t_198 = J.At(t55.a[it55], 0d);
Val w_199 = J.At(t55.a[it55], 1d);
{ { double i_200 = 0d;
for (; (i_200 < N_175); i_200++) { { double a_201 = ((i_200 / N_175) * 6.283185d);
double c_202 = Lib.Cos(a_201);
double s_203 = Lib.Sin(a_201);
double k_204 = (J.N(w_199) * ((1d + (0.26d * noise_22(((c_202 * 2.8d) + seed_174), (s_203 * 2.8d), (J.N(t_198) * 5d)))) + (0.12d * noise_22(((c_202 * 6d) + seed_174), (s_203 * 6d), (J.N(t_198) * 9d)))));
double x_205 = (c_202 * k_204);
double z_206 = (s_203 * k_204);
double hang_207 = 0d;
{ Arr t56 = J.It(tips_182); for (int it56 = 0; it56 < t56.n; it56++) { Val px_208 = J.At(t56.a[it56], 0d);
Val pz_209 = J.At(t56.a[it56], 1d);
Val h_210 = J.At(t56.a[it56], 2d);
{ _ = (hang_207 = Lib.Max(hang_207, (J.N(h_210) * Lib.Max(0d, (1d - (Lib.Hypot((x_205 - J.N(px_208)), (z_206 - J.N(pz_209))) / 0.55d))))));
} } }
_ = J.M(pos_176, N.push, ref S[377], (x_205 * rim_179(a_201)), ((-down_173) * (((J.N(t_198) * 0.62d) + ((hang_207 * 0.75d) * ease_21(Lib.Min(1d, (J.N(t_198) * 1.6d))))) + (0.05d * noise_22((c_202 * 5d), ((s_203 * 5d) + seed_174), (J.N(t_198) * 6d))))), (z_206 * rim_179(a_201)));
} } }
} } }
double M_183 = (J.Len(top_180) + J.Len(low_181));
{ double j_211 = 0d;
for (; ((j_211 + 1d) < M_183); j_211++) { { { double i_212 = 0d;
for (; (i_212 < N_175); i_212++) { { double p_213 = ((j_211 * N_175) + i_212);
double n_214 = ((j_211 * N_175) + ((i_212 + 1d) % N_175));
_ = J.M(idx_177, N.push, ref S[378], p_213, n_214, (n_214 + N_175), p_213, (n_214 + N_175), (p_213 + N_175));
} } }
} } }
Val g_184 = (Val)new Three.BufferGeometry();
_ = J.M(g_184, N.setAttribute, ref S[379], "position", (Val)new Three.Float32BufferAttribute(pos_176, 3d));
_ = J.M(g_184, N.setIndex, ref S[380], idx_177);
_ = J.M(g_184, N.computeVertexNormals, ref S[381]);
return g_184;
}
public static Val worn_24(Val geo_215, Val leaf_216) { Val p_217 = (J.T(out Val t57, J.Get(geo_215, N.parameters, ref S[382])) ? t57 : (Val)J.O0());
Val T_218 = J.Get(geo_215, N.type, ref S[383]);
Val g_219 = geo_215;
double amp_220 = 0.1d;
Val size_221 = (Val)(1d);
if ((J.Eq(T_218, (Val)("CylinderGeometry")) || J.Eq(T_218, (Val)("ConeGeometry")))) { Val rt_226 = (J.NN(out Val t58, J.Get(p_217, N.radiusTop, ref S[384])) ? t58 : (Val)(0d));
Val rb_227 = (J.NN(out Val t59, J.Get(p_217, N.radiusBottom, ref S[385])) ? t59 : J.Get(p_217, N.radius, ref S[386]));
double R_228 = Lib.Max(J.N(rt_226), J.N(rb_227));
bool big_229 = (J.N(J.Get(p_217, N.radialSegments, ref S[388])) > 4d);
_ = (g_219 = (Val)new Three.CylinderGeometry(Lib.Max(J.N(rt_226), (R_228 * 0.03d)), Lib.Max(J.N(rb_227), (R_228 * 0.03d)), J.Get(p_217, N.height, ref S[389]), (big_229 ? Lib.Max(8d, Lib.Round((18d * J.N(FINE_11)))) : 6d), Lib.Min(12d, Lib.Max(3d, Lib.Round((((J.N(J.Get(p_217, N.height, ref S[390])) / R_228) * 2.5d) * J.N(FINE_11)))))));
_ = (size_221 = (Val)(R_228));
_ = (amp_220 = (big_229 ? 0.13d : 0d));
} else if (J.Eq(T_218, (Val)("SphereGeometry"))) { _ = (g_219 = (Val)new Three.SphereGeometry(J.Get(p_217, N.radius, ref S[391]), Lib.Round((18d * J.N(FINE_11))), Lib.Round((11d * J.N(FINE_11))), J.Get(p_217, N.phiStart, ref S[392]), J.Get(p_217, N.phiLength, ref S[393]), J.Get(p_217, N.thetaStart, ref S[394]), J.Get(p_217, N.thetaLength, ref S[395])));
_ = (size_221 = J.Get(p_217, N.radius, ref S[396]));
_ = (amp_220 = (J.T(leaf_216) ? 0.16d : 0.05d));
} else if ((J.Eq(T_218, (Val)("DodecahedronGeometry")) || J.Eq(T_218, (Val)("IcosahedronGeometry")))) { _ = (g_219 = (Val)new Three.SphereGeometry(J.Get(p_217, N.radius, ref S[397]), Lib.Round((18d * J.N(FINE_11))), Lib.Round((12d * J.N(FINE_11)))));
_ = (size_221 = J.Get(p_217, N.radius, ref S[398]));
_ = (amp_220 = 0.17d);
} else if (J.Eq(T_218, (Val)("TorusGeometry"))) { _ = (g_219 = (Val)new Three.TorusGeometry(J.Get(p_217, N.radius, ref S[399]), J.Get(p_217, N.tube, ref S[400]), 8d, 30d, J.Get(p_217, N.arc, ref S[401])));
_ = (size_221 = J.Get(p_217, N.tube, ref S[402]));
_ = (amp_220 = 0.1d);
} else if (J.Eq(T_218, (Val)("BoxGeometry"))) { return geo_215;
}




if (!J.Eq(g_219, geo_215)) { _ = J.M(geo_215, N.computeBoundingBox, ref S[403]);
_ = J.M(g_219, N.computeBoundingBox, ref S[404]);
Val a_230 = J.Get(geo_215, N.boundingBox, ref S[405]);
Val b_231 = J.Get(g_219, N.boundingBox, ref S[406]);
_ = J.M(g_219, N.scale, ref S[407], 1d, ((J.Yn(J.Get(a_230, N.max, ref S[408]), ref S[409]) - J.Yn(J.Get(a_230, N.min, ref S[410]), ref S[411])) / (J.Yn(J.Get(b_231, N.max, ref S[412]), ref S[413]) - J.Yn(J.Get(b_231, N.min, ref S[414]), ref S[415]))), 1d);
_ = J.M(geo_215, N.dispose, ref S[416]);
}
Val q_222 = J.Get(J.Get(g_219, N.attributes, ref S[417]), N.position, ref S[418]);
double o_223 = (H3_20(J.N(size_221), J.N((J.T(out Val t60, J.Get(p_217, N.height, ref S[419])) ? t60 : (Val)(1d))), 1d) * 50d);
if (J.T(amp_220)) { { double i_232 = 0d;
for (; (i_232 < J.N(J.Get(q_222, N.count, ref S[421]))); i_232++) { { double x_233 = J.N(J.M(q_222, N.getX, ref S[422], i_232));
double y_234 = J.N(J.M(q_222, N.getY, ref S[423], i_232));
double z_235 = J.N(J.M(q_222, N.getZ, ref S[424], i_232));
double f_236 = (1.7d / J.N(size_221));
double n_237 = (noise_22(((x_233 * f_236) + o_223), ((y_234 * f_236) * 0.7d), (z_235 * f_236)) + (0.5d * noise_22(((x_233 * f_236) * 2.4d), (((y_234 * f_236) * 2.4d) + o_223), ((z_235 * f_236) * 2.4d))));
double l_238 = (J.T(out double t61, Lib.Hypot(x_233, z_235)) ? t61 : 1d);
_ = J.M(q_222, N.setXYZ, ref S[425], i_232, (x_233 + ((((x_233 / l_238) * n_237) * amp_220) * J.N(size_221))), (y_234 + (J.T(leaf_216) ? (((n_237 * amp_220) * J.N(size_221)) * 0.7d) : 0d)), (z_235 + ((((z_235 / l_238) * n_237) * amp_220) * J.N(size_221))));
} } }
}
_ = J.M(g_219, N.computeVertexNormals, ref S[426]);
Val N_224 = J.Get(J.Get(g_219, N.attributes, ref S[427]), N.normal, ref S[428]);
Val w_225 = (J.Eq(T_218, (Val)("TorusGeometry")) ? (Val)(0d) : (J.T(out Val t62, J.Get(J.Get(g_219, N.parameters, ref S[429]), N.radialSegments, ref S[430])) ? t62 : J.Get(J.Get(g_219, N.parameters, ref S[431]), N.widthSegments, ref S[432])));
if (J.T(w_225)) { { Val i_239 = (Val)(0d);
for (; (J.Lt(J.Add(i_239, w_225), J.Get(N_224, N.count, ref S[434])) && (J.N(i_239) < (J.N(J.Add(w_225, (Val)(1d))) * J.N(J.Add((J.T(out Val t64, J.Get(J.Get(g_219, N.parameters, ref S[437]), N.heightSegments, ref S[438])) ? t64 : (Val)(1d)), (Val)(1d)))))); _ = (i_239 = J.Add(i_239, J.Add(w_225, (Val)(1d))))) { { double x_240 = (J.N(J.M(N_224, N.getX, ref S[439], i_239)) + J.N(J.M(N_224, N.getX, ref S[440], J.Add(i_239, w_225))));
double y_241 = (J.N(J.M(N_224, N.getY, ref S[441], i_239)) + J.N(J.M(N_224, N.getY, ref S[442], J.Add(i_239, w_225))));
double z_242 = (J.N(J.M(N_224, N.getZ, ref S[443], i_239)) + J.N(J.M(N_224, N.getZ, ref S[444], J.Add(i_239, w_225))));
double l_243 = (J.T(out double t65, Lib.Hypot(x_240, y_241, z_242)) ? t65 : 1d);
_ = J.M(N_224, N.setXYZ, ref S[445], i_239, (x_240 / l_243), (y_241 / l_243), (z_242 / l_243));
_ = J.M(N_224, N.setXYZ, ref S[446], J.Add(i_239, w_225), (x_240 / l_243), (y_241 / l_243), (z_242 / l_243));
} } }
}
return g_219;
}
public static Val crystal_25(double r_244, double h_245, double tip_246) { Val g_247 = Three.mergeGeometries(J.A(J.M((Val)new Three.CylinderGeometry(r_244, (r_244 * 0.8d), h_245, 6d), N.toNonIndexed, ref S[447]), J.M(J.M((Val)new Three.ConeGeometry(r_244, tip_246, 6d), N.translate, ref S[448], 0d, ((h_245 / 2d) + (tip_246 / 2d)), 0d), N.toNonIndexed, ref S[449])));
_ = J.M(g_247, N.computeVertexNormals, ref S[450]);
_ = J.M(g_247, N.setIndex, ref S[451], (Val)J.A0().AddAll(J.M(Lib.Array(J.Get(J.Get(J.Get(g_247, N.attributes, ref S[452]), N.position, ref S[453]), N.count, ref S[454])), N.keys, ref S[455])));
return g_247;
}
public static Val butte_26(double r_248, double h_249, double seed_250) { Val g_251 = (Val)new Three.CylinderGeometry(1d, 1d, h_249, 30d, 16d);
Val p_252 = J.Get(J.Get(g_251, N.attributes, ref S[456]), N.position, ref S[457]);
{ double i_253 = 0d;
for (; (i_253 < J.N(J.Get(p_252, N.count, ref S[459]))); i_253++) { { double x_254 = J.N(J.M(p_252, N.getX, ref S[460], i_253));
double y_255 = J.N(J.M(p_252, N.getY, ref S[461], i_253));
double z_256 = J.N(J.M(p_252, N.getZ, ref S[462], i_253));
double t_257 = ((y_255 / h_249) + 0.5d);
double l_258 = Lib.Hypot(x_254, z_256);
if ((l_258 < 0.01d)) { continue;
}
double c_259 = (x_254 / l_258);
double s_260 = (z_256 / l_258);
double b_261 = ((t_257 * 4d) + (0.7d * noise_22(((c_259 * 1.5d) + seed_250), (s_260 * 1.5d), 1d)));
double n_262 = Math.Floor(b_261);
double f_263 = ease_21(Lib.Min(1d, Lib.Max(0d, (((b_261 - n_262) - 0.7d) / 0.3d))));
double w_264 = ((1.25d - (0.17d * (n_262 + f_263))) + (0.5d * Lib.Max(0d, (0.3d - t_257))));
double k_265 = ((r_248 * w_264) * ((1d + (0.17d * noise_22(((c_259 * 1.7d) + seed_250), (s_260 * 1.7d), n_262))) + (0.08d * noise_22((c_259 * 6d), ((s_260 * 6d) + seed_250), (t_257 * 3d)))));
_ = J.M(p_252, N.setXYZ, ref S[463], i_253, (c_259 * k_265), (y_255 + ((t_257 > 0.99d) ? ((h_249 * 0.03d) * noise_22((c_259 * 2d), (s_260 * 2d), seed_250)) : 0d)), (s_260 * k_265));
} } }
_ = J.M(g_251, N.computeVertexNormals, ref S[464]);
return g_251;
}
public static Val shape_27(Val wid_266, Val parts_267, double x_268, double y_269, double z_270, double sc_271, Val R_272) { Val put_273 = default(Val);
Val stands_274 = default(Val);
double shade_275 = default(double);
put_273 = J.FN((_29, v29) => { Val geo_280 = J.Arg(v29, 0);
Val px_281 = J.Arg(v29, 1);
Val py_282 = J.Arg(v29, 2);
Val pz_283 = J.Arg(v29, 3);
Val rx_284 = J.Def(J.Arg(v29, 4)) ? J.Arg(v29, 4) : (Val)(0d);
Val rz_285 = J.Def(J.Arg(v29, 5)) ? J.Arg(v29, 5) : (Val)(0d);
Val ry_286 = J.Def(J.Arg(v29, 6)) ? J.Arg(v29, 6) : (Val)(0d);
_ = J.M(geo_280, N.rotateX, ref S[465], rx_284);
_ = J.M(geo_280, N.rotateZ, ref S[466], rz_285);
_ = J.M(geo_280, N.rotateY, ref S[467], ry_286);
_ = J.M(geo_280, N.translate, ref S[468], px_281, py_282, pz_283);
Val p_287 = J.Get(J.Get(geo_280, N.attributes, ref S[469]), N.position, ref S[470]);
Val a_288 = Lib.New_Float32Array((J.N(J.Get(p_287, N.count, ref S[471])) * 2d));
_ = J.M(geo_280, N.computeBoundingBox, ref S[472]);
double feet_289 = (J.T(stands_274) ? Lib.Max(12d, (-J.Yn(J.Get(J.Get(geo_280, N.boundingBox, ref S[473]), N.min, ref S[474]), ref S[475]))) : (sc_271 * 1.6d));
{ double i_290 = 0d;
for (; (i_290 < J.N(J.Get(p_287, N.count, ref S[477]))); i_290++) { { _ = J.SetK(a_288, (i_290 * 2d), (J.T(stands_274) ? (1.15d - ((J.N(J.M(p_287, N.getY, ref S[478], i_290)) + feet_289) / feet_289)) : ((-J.N(J.M(p_287, N.getY, ref S[479], i_290))) / feet_289)));
_ = J.SetK(a_288, ((i_290 * 2d) + 1d), shade_275);
} } }
_ = J.M(geo_280, N.setAttribute, ref S[480], "aFar", (Val)new Three.BufferAttribute(a_288, 2d));
_ = J.M(geo_280, N.deleteAttribute, ref S[481], "uv");
_ = J.M(geo_280, N.translate, ref S[482], x_268, y_269, z_270);
_ = J.M(parts_267, N.push, ref S[483], geo_280);
return default(Val);
});
stands_274 = J.M(J.A("cap", "prism", "rime", "cinder", "dune", "tide", "bub", "echo"), N.includes, ref S[484], wid_266);
shade_275 = 1d;
Val add_276(Val[] v30) { Val geo_291 = J.Arg(v30, 0);
Val at_292 = J.Rest(v30, 1);
Val p_293 = J.Get(geo_291, N.parameters, ref S[485]);
if (((J.Eq(J.Get(geo_291, N.type, ref S[486]), (Val)("CylinderGeometry")) && (J.N(J.Get(p_293, N.radiusTop, ref S[489])) > (J.N(J.Get(p_293, N.radiusBottom, ref S[490])) * 1.8d))) && (J.N(J.Get(p_293, N.radiusTop, ref S[492])) > (sc_271 * 0.5d)))) { _ = J.M(geo_291, N.dispose, ref S[493]);
_ = (shade_275 = 0.92d);
_ = J.C(put_273, rock_23((J.N(J.Get(p_293, N.radiusTop, ref S[494])) * 1.12d), (sc_271 * 0.1d), (sc_271 * 1.25d), (J.N(J.C(R_272)) * 90d)), J.At(at_292, 0d), J.Add(J.At(at_292, 1d), (Val)((J.N(J.Get(p_293, N.height, ref S[495])) / 2d))), J.At(at_292, 2d));
_ = (shade_275 = 1d);
return default(Val);
}
_ = J.CSN(put_273, default(Val), J.A0().Add(worn_24(geo_291, default(Val))).AddAll(at_292));
return default(Val);
}
Val crown_277(double r_294, double px_295, double py_296, double pz_297) { _ = (shade_275 = 0.84d);
_ = J.C(put_273, worn_24((Val)new Three.SphereGeometry(r_294, 8d, 6d), (Val)(true)), px_295, py_296, pz_297);
_ = (shade_275 = 1d);
return default(Val);
}
Val pine_278(double r_298, double h_299, double px_300, double py_301, double pz_302) { _ = (shade_275 = 0.84d);
{ double j_303 = 0d;
for (; (j_303 < 3d); j_303++) { { _ = J.C(put_273, worn_24((Val)new Three.ConeGeometry((r_298 * (1d - (j_303 * 0.24d))), (h_299 * 0.5d), 8d), default(Val)), px_300, (py_301 + (h_299 * (0.25d + (j_303 * 0.24d)))), pz_302);
} } }
_ = (shade_275 = 1d);
return default(Val);
}
Val isle_279(double trees_304) { double sd_305 = (J.N(J.C(R_272)) * 90d);
_ = J.C(put_273, rock_23(sc_271, (sc_271 * 0.2d), (sc_271 * (1d + (J.N(J.C(R_272)) * 0.7d))), sd_305), 0d, 0d, 0d);
if ((J.N(J.C(R_272)) < 0.6d)) { double a_306 = (J.N(J.C(R_272)) * 6.283d);
double r_307 = (sc_271 * (0.16d + (J.N(J.C(R_272)) * 0.14d)));
_ = J.C(put_273, rock_23(r_307, (r_307 * 0.3d), (r_307 * 1.6d), (sd_305 + 5d)), ((Lib.Cos(a_306) * sc_271) * 1.45d), ((sc_271 * (J.N(J.C(R_272)) - 0.6d)) * 0.7d), ((Lib.Sin(a_306) * sc_271) * 1.45d));
}
if ((J.T(trees_304) && (J.N(J.C(R_272)) < 0.6d))) { double h_308 = (sc_271 * (0.35d + (J.N(J.C(R_272)) * 0.35d)));
double a_309 = (J.N(J.C(R_272)) * 6.283d);
_ = (shade_275 = 0.94d);
_ = J.C(put_273, worn_24((Val)new Three.CylinderGeometry((sc_271 * 0.13d), (sc_271 * 0.3d), h_308, 8d), default(Val)), ((Lib.Cos(a_309) * sc_271) * 0.4d), ((sc_271 * 0.05d) + (h_308 / 2d)), ((Lib.Sin(a_309) * sc_271) * 0.4d));
_ = (shade_275 = 1d);
}
{ double k_310 = 0d;
for (; (k_310 < (trees_304 * 3d)); k_310++) { { double a_311 = (J.N(J.C(R_272)) * 6.283d);
double d_312 = ((J.N(J.C(R_272)) * sc_271) * 0.75d);
double h_313 = (sc_271 * (0.24d + (J.N(J.C(R_272)) * 0.24d)));
double px_314 = (Lib.Cos(a_311) * d_312);
double pz_315 = (Lib.Sin(a_311) * d_312);
double py_316 = ((sc_271 * 0.13d) * (1d - Math.Pow((d_312 / sc_271), 2d)));
if ((J.N(J.C(R_272)) < 0.45d)) { _ = pine_278((sc_271 * 0.1d), h_313, px_314, py_316, pz_315);
} else { _ = crown_277((sc_271 * (0.09d + (J.N(J.C(R_272)) * 0.07d))), px_314, (py_316 + (h_313 * 0.4d)), pz_315);
}
} } }
return default(Val);
}
if (J.Eq(wid_266, (Val)("cap"))) { double h_317 = (sc_271 * (1d + (J.N(J.C(R_272)) * 1.4d)));
{ Arr t66 = J.It(((J.N(J.C(R_272)) < 0.65d) ? J.A(J.A(0d, 1d, 1d), J.A(0.75d, 0.55d, 0.6d)) : J.A(J.A(0d, 1d, 1d)))); for (int it66 = 0; it66 < t66.n; it66++) { Val x1_318 = J.At(t66.a[it66], 0d);
Val k_319 = J.At(t66.a[it66], 1d);
Val q_320 = J.At(t66.a[it66], 2d);
{ _ = add_276(new Val[] { (Val)new Three.CylinderGeometry(((sc_271 * 0.13d) * J.N(q_320)), ((sc_271 * 0.24d) * J.N(q_320)), ((h_317 * J.N(k_319)) + 60d), 9d), (sc_271 * J.N(x1_318)), (((h_317 * J.N(k_319)) - 60d) / 2d), ((sc_271 * J.N(x1_318)) * 0.4d) });
_ = (shade_275 = 0.9d);
Val g_321 = (Val)new Three.SphereGeometry(((sc_271 * 0.66d) * J.N(q_320)), 24d, 12d, 0d, 6.2832d, 0d, 1.75d);
Val p_322 = J.Get(J.Get(g_321, N.attributes, ref S[496]), N.position, ref S[497]);
{ double i_323 = 0d;
for (; (i_323 < J.N(J.Get(p_322, N.count, ref S[499]))); i_323++) { { if ((J.N(J.M(p_322, N.getY, ref S[501], i_323)) < 0d)) { _ = J.M(p_322, N.setY, ref S[502], i_323, (J.N(J.M(p_322, N.getY, ref S[503], i_323)) * 1.4d));
}
} } }
_ = J.M(g_321, N.scale, ref S[504], 1d, 0.62d, 1d);
_ = J.M(g_321, N.computeVertexNormals, ref S[505]);
_ = J.C(put_273, g_321, (sc_271 * J.N(x1_318)), ((h_317 * J.N(k_319)) - (sc_271 * 0.05d)), ((sc_271 * J.N(x1_318)) * 0.4d));
_ = (shade_275 = 1d);
} } }
} else if (J.Eq(wid_266, (Val)("prism"))) { double n_324 = (4d + Math.Floor((J.N(J.C(R_272)) * 3d)));
{ double k_325 = 0d;
for (; (k_325 < n_324); k_325++) { { bool main_326 = (k_325 == 0d);
double h_327 = (sc_271 * J.N((main_326 ? J.Add((Val)(2d), J.C(R_272)) : (Val)((0.7d + (J.N(J.C(R_272)) * 0.9d))))));
double r_328 = (sc_271 * (main_326 ? 0.17d : (0.07d + (J.N(J.C(R_272)) * 0.07d))));
Val a_329 = J.Add((Val)((k_325 * 2.4d)), J.C(R_272));
double d_330 = (main_326 ? 0d : (sc_271 * (0.2d + (J.N(J.C(R_272)) * 0.2d))));
_ = (shade_275 = (0.9d + (J.N(J.C(R_272)) * 0.2d)));
_ = J.C(put_273, crystal_25(r_328, h_327, (r_328 * 2.2d)), (Lib.Cos(J.N(a_329)) * d_330), ((h_327 / 2d) - 30d), (Lib.Sin(J.N(a_329)) * d_330), (main_326 ? 0d : (Lib.Sin(J.N(a_329)) * 0.35d)), (main_326 ? 0.08d : ((-Lib.Cos(J.N(a_329))) * 0.35d)));
} } }
_ = (shade_275 = 1d);
} else if (J.Eq(wid_266, (Val)("roll"))) { double h_331 = (sc_271 * (0.9d + (J.N(J.C(R_272)) * 0.8d)));
_ = add_276(new Val[] { (Val)new Three.ConeGeometry((sc_271 * 0.9d), h_331, 8d), 0d, ((h_331 / 2d) - (sc_271 * 0.1d)), 0d });
{ double k_332 = 0d;
for (; (k_332 < 2d); k_332++) { { _ = add_276(new Val[] { (Val)new Three.DodecahedronGeometry((sc_271 * (0.12d + (J.N(J.C(R_272)) * 0.1d))), 0d), (((J.N(J.C(R_272)) - 0.5d) * sc_271) * 1.4d), (sc_271 * 0.1d), (((J.N(J.C(R_272)) - 0.5d) * sc_271) * 1.4d) });
} } }
_ = isle_279(1d);
} else if (J.Eq(wid_266, (Val)("wool"))) { { double j_333 = 0d;
for (; (j_333 < 3d); j_333++) { { double r_334 = (sc_271 * (0.5d + (J.N(J.C(R_272)) * 0.4d)));
_ = add_276(new Val[] { J.M((Val)new Three.SphereGeometry(r_334, 9d, 6d, 0d, (Math.PI * 2d), 0d, (Math.PI / 2d)), N.scale, ref S[506], 1d, 0.45d, 1d), (((J.N(J.C(R_272)) - 0.5d) * sc_271) * 1.4d), ((-r_334) * 0.1d), (((J.N(J.C(R_272)) - 0.5d) * sc_271) * 0.6d) });
} } }
_ = add_276(new Val[] { (Val)new Three.CylinderGeometry((sc_271 * 1.1d), (sc_271 * 0.2d), ((sc_271 * 1.2d) + 40d), 9d), 0d, (((-sc_271) * 0.6d) - 20d), 0d });
} else if (J.Eq(wid_266, (Val)("gliss"))) { _ = add_276(new Val[] { (Val)new Three.CylinderGeometry((sc_271 * 0.9d), (sc_271 * 0.95d), (sc_271 * 0.08d), 14d), 0d, (sc_271 * 0.04d), 0d });
_ = add_276(new Val[] { (Val)new Three.ConeGeometry((sc_271 * 0.08d), (sc_271 * 0.6d), 6d), (sc_271 * 0.3d), (sc_271 * 0.3d), ((-sc_271) * 0.1d) });
{ double k_335 = 0d;
for (; (k_335 < 5d); k_335++) { { double b_336 = (sc_271 * (0.08d + (J.N(J.C(R_272)) * 0.06d)));
_ = add_276(new Val[] { (Val)new Three.BoxGeometry(b_336, b_336, b_336), (((J.N(J.C(R_272)) - 0.5d) * sc_271) * 1.2d), ((b_336 / 2d) + (sc_271 * 0.08d)), (((J.N(J.C(R_272)) - 0.5d) * sc_271) * 0.8d) });
} } }
_ = add_276(new Val[] { (Val)new Three.CylinderGeometry((sc_271 * 1d), (sc_271 * 0.3d), ((sc_271 * 1.1d) + 40d), 8d), 0d, (((-sc_271) * 0.55d) - 20d), 0d });
} else if (J.Eq(wid_266, (Val)("mum"))) { _ = add_276(new Val[] { (Val)new Three.CylinderGeometry((sc_271 * 0.35d), (sc_271 * 0.38d), (sc_271 * 0.4d), 12d), (sc_271 * 0.3d), (sc_271 * 0.2d), 0d });
{ double k_337 = 0d;
for (; (k_337 < 4d); k_337++) { { double h_338 = (sc_271 * (0.4d + (J.N(J.C(R_272)) * 0.3d)));
_ = add_276(new Val[] { (Val)new Three.CylinderGeometry((sc_271 * 0.015d), (sc_271 * 0.02d), h_338, 4d), (((J.N(J.C(R_272)) - 0.5d) * sc_271) * 1.4d), (h_338 / 2d), (((J.N(J.C(R_272)) - 0.5d) * sc_271) * 0.8d) });
} } }
_ = add_276(new Val[] { (Val)new Three.ConeGeometry((sc_271 * 0.09d), (sc_271 * 0.55d), 5d), ((-sc_271) * 0.45d), (sc_271 * 0.27d), (sc_271 * 0.2d) });
_ = add_276(new Val[] { (Val)new Three.CylinderGeometry((sc_271 * 1d), (sc_271 * 0.3d), ((sc_271 * 1.1d) + 40d), 8d), 0d, (((-sc_271) * 0.55d) - 20d), 0d });
} else if (J.Eq(wid_266, (Val)("span"))) { { double k_339 = 0d;
for (; (k_339 < 3d); k_339++) { { double h_340 = (sc_271 * (0.5d + (J.N(J.C(R_272)) * 0.6d)));
double x_341 = (((J.N(J.C(R_272)) - 0.5d) * sc_271) * 1.4d);
double z_342 = (((J.N(J.C(R_272)) - 0.5d) * sc_271) * 0.8d);
_ = add_276(new Val[] { (Val)new Three.CylinderGeometry((sc_271 * 0.12d), (sc_271 * 0.2d), h_340, 6d), x_341, (h_340 / 2d), z_342 });
_ = add_276(new Val[] { (Val)new Three.BoxGeometry((sc_271 * 0.03d), (sc_271 * 0.03d), (sc_271 * 1.2d)), x_341, (h_340 + (sc_271 * 0.08d)), z_342 });
} } }
_ = add_276(new Val[] { (Val)new Three.CylinderGeometry((sc_271 * 1d), (sc_271 * 0.3d), ((sc_271 * 1.1d) + 40d), 8d), 0d, (((-sc_271) * 0.55d) - 20d), 0d });
} else if (J.Eq(wid_266, (Val)("sway"))) { { double k_343 = 0d;
for (; (k_343 < 4d); k_343++) { { double h_344 = (sc_271 * (0.8d + (J.N(J.C(R_272)) * 0.5d)));
double r_345 = (sc_271 * (0.05d + (J.N(J.C(R_272)) * 0.03d)));
double x_346 = (((J.N(J.C(R_272)) - 0.5d) * sc_271) * 1.3d);
double z_347 = (((J.N(J.C(R_272)) - 0.5d) * sc_271) * 0.8d);
_ = add_276(new Val[] { (Val)new Three.CylinderGeometry((r_345 * 0.6d), r_345, h_344, 8d), x_346, (h_344 / 2d), z_347 });
double cr_348 = (sc_271 * (0.2d + (J.N(J.C(R_272)) * 0.08d)));
_ = crown_277(cr_348, x_346, h_344, z_347);
_ = crown_277((cr_348 * 0.7d), (x_346 + (cr_348 * 0.8d)), (h_344 - (cr_348 * 0.3d)), z_347);
_ = crown_277((cr_348 * 0.7d), (x_346 - (cr_348 * 0.7d)), (h_344 - (cr_348 * 0.2d)), (z_347 + (cr_348 * 0.4d)));
} } }
_ = add_276(new Val[] { (Val)new Three.CylinderGeometry((sc_271 * 1d), (sc_271 * 0.25d), ((sc_271 * 1.1d) + 40d), 9d), 0d, (((-sc_271) * 0.55d) - 20d), 0d });
} else if (J.Eq(wid_266, (Val)("slip"))) { { double k_349 = 0d;
for (; (k_349 < 3d); k_349++) { { double h_350 = (sc_271 * (0.35d + (J.N(J.C(R_272)) * 0.3d)));
double r_351 = (sc_271 * (0.16d + (J.N(J.C(R_272)) * 0.08d)));
double x_352 = (((J.N(J.C(R_272)) - 0.5d) * sc_271) * 1.2d);
double z_353 = (((J.N(J.C(R_272)) - 0.5d) * sc_271) * 0.8d);
_ = add_276(new Val[] { (Val)new Three.CylinderGeometry((r_351 * 0.35d), r_351, h_350, 10d), x_352, (h_350 / 2d), z_353 });
_ = add_276(new Val[] { (Val)new Three.CylinderGeometry((r_351 * 0.22d), (r_351 * 0.3d), (h_350 * 0.5d), 8d), x_352, (h_350 * 1.2d), z_353 });
} } }
_ = add_276(new Val[] { (Val)new Three.CylinderGeometry((sc_271 * 1d), (sc_271 * 0.25d), ((sc_271 * 1.1d) + 40d), 9d), 0d, (((-sc_271) * 0.55d) - 20d), 0d });
} else if (J.Eq(wid_266, (Val)("lode"))) { { double k_354 = 0d;
for (; (k_354 < 4d); k_354++) { { double h_355 = (sc_271 * (0.5d + (J.N(J.C(R_272)) * 0.7d)));
double w_356 = (sc_271 * (0.12d + (J.N(J.C(R_272)) * 0.08d)));
_ = add_276(new Val[] { (Val)new Three.BoxGeometry(w_356, h_355, (w_356 * 0.7d)), (((J.N(J.C(R_272)) - 0.5d) * sc_271) * 1.3d), ((h_355 / 2d) - (sc_271 * 0.05d)), (((J.N(J.C(R_272)) - 0.5d) * sc_271) * 0.8d), 0d, ((J.N(J.C(R_272)) - 0.5d) * 0.25d), (J.N(J.C(R_272)) * 3d) });
} } }
_ = add_276(new Val[] { (Val)new Three.CylinderGeometry((sc_271 * 1d), (sc_271 * 0.2d), ((sc_271 * 1.1d) + 40d), 9d), 0d, (((-sc_271) * 0.55d) - 20d), 0d });
} else if (J.Eq(wid_266, (Val)("trun"))) { double h1_357 = (sc_271 * (0.5d + (J.N(J.C(R_272)) * 0.3d)));
_ = isle_279(1d);
_ = add_276(new Val[] { (Val)new Three.CylinderGeometry((sc_271 * 0.3d), (sc_271 * 0.55d), h1_357, 7d), ((-sc_271) * 0.15d), (h1_357 / 2d), 0d });
{ double k_358 = 0d;
for (; (k_358 < 2d); k_358++) { { double w_359 = (sc_271 * (0.6d + (J.N(J.C(R_272)) * 0.4d)));
_ = add_276(new Val[] { (Val)new Three.BoxGeometry(w_359, (sc_271 * 0.06d), (sc_271 * 0.08d)), (((J.N(J.C(R_272)) - 0.5d) * sc_271) * 0.6d), (h1_357 * (0.3d + (J.N(J.C(R_272)) * 0.4d))), (((J.N(J.C(R_272)) - 0.5d) * sc_271) * 0.6d), 0d, (J.N(J.C(R_272)) * 3d) });
} } }
} else if (J.Eq(wid_266, (Val)("weir"))) { double h1_360 = (sc_271 * (0.5d + (J.N(J.C(R_272)) * 0.4d)));
_ = add_276(new Val[] { (Val)new Three.CylinderGeometry((sc_271 * 0.9d), sc_271, h1_360, 9d), 0d, (h1_360 / 2d), 0d });
_ = add_276(new Val[] { (Val)new Three.CylinderGeometry((sc_271 * 0.5d), (sc_271 * 0.6d), (h1_360 * 0.8d), 9d), (((J.N(J.C(R_272)) - 0.5d) * sc_271) * 0.3d), (h1_360 * 1.4d), (((J.N(J.C(R_272)) - 0.5d) * sc_271) * 0.3d) });
_ = add_276(new Val[] { (Val)new Three.CylinderGeometry((sc_271 * 0.95d), (sc_271 * 0.2d), ((sc_271 * 1.2d) + 40d), 9d), 0d, (((-sc_271) * 0.6d) - 20d), 0d });
} else if (J.Eq(wid_266, (Val)("tind"))) { _ = isle_279(0d);
{ double k_361 = 0d;
for (; (k_361 < 4d); k_361++) { { double a_362 = (J.N(J.C(R_272)) * 6.283d);
double d_363 = ((sc_271 * J.N(J.C(R_272))) * 0.5d);
_ = add_276(new Val[] { (Val)new Three.ConeGeometry((sc_271 * (0.08d + (J.N(J.C(R_272)) * 0.06d))), (sc_271 * (0.2d + (J.N(J.C(R_272)) * 0.25d))), 5d), (Lib.Cos(a_362) * d_363), (sc_271 * 0.3d), (Lib.Sin(a_362) * d_363) });
} } }
} else if (J.Eq(wid_266, (Val)("year"))) { _ = isle_279(0d);
{ double k_364 = 0d;
for (; (k_364 < 5d); k_364++) { { double a_365 = (J.N(J.C(R_272)) * 6.283d);
double d_366 = ((sc_271 * J.N(J.C(R_272))) * 0.6d);
double h_367 = (sc_271 * (0.25d + (J.N(J.C(R_272)) * 0.3d)));
_ = add_276(new Val[] { (Val)new Three.CylinderGeometry((sc_271 * 0.03d), (sc_271 * 0.05d), h_367, 5d), (Lib.Cos(a_365) * d_366), ((sc_271 * 0.18d) + (h_367 / 2d)), (Lib.Sin(a_365) * d_366) });
_ = crown_277((sc_271 * (0.12d + (J.N(J.C(R_272)) * 0.07d))), (Lib.Cos(a_365) * d_366), ((sc_271 * 0.18d) + h_367), (Lib.Sin(a_365) * d_366));
} } }
} else if (J.Eq(wid_266, (Val)("ring"))) { _ = isle_279(1d);
{ double k_368 = 0d;
for (; (k_368 < 3d); k_368++) { { double a_369 = (J.N(J.C(R_272)) * 6.283d);
double d_370 = (sc_271 * (0.1d + (J.N(J.C(R_272)) * 0.5d)));
double h_371 = (sc_271 * (0.3d + (J.N(J.C(R_272)) * 0.4d)));
_ = add_276(new Val[] { (Val)new Three.BoxGeometry((sc_271 * 0.12d), h_371, (sc_271 * 0.08d)), (Lib.Cos(a_369) * d_370), ((sc_271 * 0.18d) + (h_371 / 2d)), (Lib.Sin(a_369) * d_370) });
} } }
if ((J.N(J.C(R_272)) < 0.7d)) { _ = add_276(new Val[] { (Val)new Three.TorusGeometry((sc_271 * 0.32d), (sc_271 * 0.07d), 5d, 14d), (((J.N(J.C(R_272)) - 0.5d) * sc_271) * 0.6d), (sc_271 * 0.5d), (((J.N(J.C(R_272)) - 0.5d) * sc_271) * 0.6d), 0d, 0d, (J.N(J.C(R_272)) * 3d) });
}
} else if (J.Eq(wid_266, (Val)("tee"))) { _ = isle_279(1d);
if ((J.N(J.C(R_272)) < 0.6d)) { double h_372 = (sc_271 * (0.8d + (J.N(J.C(R_272)) * 0.5d)));
double a_373 = (J.N(J.C(R_272)) * 6.283d);
_ = add_276(new Val[] { (Val)new Three.CylinderGeometry((sc_271 * 0.07d), (sc_271 * 0.12d), h_372, 6d), (sc_271 * 0.2d), ((sc_271 * 0.18d) + (h_372 / 2d)), 0d });
{ double k_374 = 0d;
for (; (k_374 < 2d); k_374++) { { _ = add_276(new Val[] { (Val)new Three.BoxGeometry((sc_271 * 0.06d), (h_372 * 0.9d), (sc_271 * 0.02d)), (sc_271 * 0.2d), ((sc_271 * 0.18d) + (h_372 * 0.92d)), (sc_271 * 0.1d), 0d, (((k_374 * Math.PI) / 2d) + a_373), 0d });
} } }
}
} else if ((J.Eq(wid_266, (Val)("tide")) || J.Eq(wid_266, (Val)("bub")))) { double h_375 = ((sc_271 * (1d + (J.N(J.C(R_272)) * 1.1d))) + 60d);
double w_376 = (sc_271 * (0.22d + (J.N(J.C(R_272)) * 0.16d)));
_ = J.C(put_273, butte_26(w_376, h_375, (J.N(J.C(R_272)) * 90d)), 0d, ((h_375 / 2d) - 70d), 0d);
if ((J.N(J.C(R_272)) < 0.7d)) { _ = J.C(put_273, butte_26((w_376 * 0.4d), (h_375 * 0.72d), (J.N(J.C(R_272)) * 90d)), (w_376 * 2.1d), ((h_375 * 0.36d) - 70d), (w_376 * 0.6d));
}
if ((J.N(J.C(R_272)) < 0.4d)) { _ = add_276(new Val[] { (Val)new Three.TorusGeometry((sc_271 * 0.5d), (sc_271 * 0.13d), 6d, 14d, (Math.PI * 0.95d)), (sc_271 * 0.55d), ((h_375 - 74d) - (sc_271 * 0.55d)), 0d });
}
} else if (J.Eq(wid_266, (Val)("rime"))) { { double k_377 = 0d;
for (; (k_377 < 3d); k_377++) { { double h_378 = (sc_271 * (1.2d + (J.N(J.C(R_272)) * 1.6d)));
_ = add_276(new Val[] { (Val)new Three.ConeGeometry((sc_271 * (0.4d + (J.N(J.C(R_272)) * 0.3d))), h_378, 7d), ((J.N(J.C(R_272)) - 0.5d) * sc_271), ((h_378 / 2d) - 25d), ((J.N(J.C(R_272)) - 0.5d) * sc_271) });
} } }
} else if (J.Eq(wid_266, (Val)("cinder"))) { double h_379 = (sc_271 * (0.9d + (J.N(J.C(R_272)) * 0.8d)));
_ = add_276(new Val[] { (Val)new Three.CylinderGeometry((sc_271 * 0.18d), (sc_271 * 0.9d), h_379, 9d), 0d, ((h_379 / 2d) - 30d), 0d });
} else if (J.Eq(wid_266, (Val)("dune"))) { double h_380 = (sc_271 * (0.6d + (J.N(J.C(R_272)) * 0.7d)));
double w_381 = (sc_271 * (0.5d + (J.N(J.C(R_272)) * 0.4d)));
_ = J.C(put_273, butte_26(w_381, (h_380 + 45d), (J.N(J.C(R_272)) * 90d)), 0d, ((h_380 - 45d) / 2d), 0d);
if ((J.N(J.C(R_272)) < 0.7d)) { _ = J.C(put_273, butte_26((sc_271 * 0.15d), ((h_380 * 0.8d) + 45d), (J.N(J.C(R_272)) * 90d)), (w_381 * 1.9d), (((h_380 * 0.8d) - 45d) / 2d), 0d);
}
} else if (J.Eq(wid_266, (Val)("clock"))) { if ((J.N(J.C(R_272)) < 0.5d)) { Val g_382 = (Val)new Three.TorusGeometry((sc_271 * 0.7d), (sc_271 * 0.1d), 5d, 18d);
_ = add_276(new Val[] { g_382, 0d, (sc_271 * 0.4d), 0d, 0d, 0d, (J.N(J.C(R_272)) * 3d) });
{ double k_383 = 0d;
for (; (k_383 < 8d); k_383++) { { double a_384 = ((k_383 / 8d) * 6.283d);
_ = add_276(new Val[] { (Val)new Three.BoxGeometry((sc_271 * 0.18d), (sc_271 * 0.18d), (sc_271 * 0.12d)), ((Lib.Cos(a_384) * sc_271) * 0.82d), ((sc_271 * 0.4d) + ((Lib.Sin(a_384) * sc_271) * 0.82d)), 0d });
} } }
} else { _ = isle_279(2d);
}
} else if (J.Eq(wid_266, (Val)("storm"))) { double L_385 = (sc_271 * (0.8d + (J.N(J.C(R_272)) * 0.5d)));
{ double k_386 = 0d;
for (; (k_386 < 26d); k_386++) { { double a_387 = (J.N(J.C(R_272)) * 6.283d);
double d_388 = Math.Sqrt(J.N(J.C(R_272)));
double tall_389 = ((Math.Pow((1d - d_388), 0.7d) * sc_271) * 1.05d);
double y_390 = (tall_389 * J.N(J.C(R_272)));
double r_391 = (sc_271 * ((0.13d + (0.17d * (1d - d_388))) + (0.05d * J.N(J.C(R_272)))));
_ = (shade_275 = (0.9d + ((0.12d * y_390) / sc_271)));
Val g_392 = worn_24((Val)new Three.SphereGeometry(r_391, 9d, 6d), (Val)(true));
Val q_393 = J.Get(J.Get(g_392, N.attributes, ref S[507]), N.position, ref S[508]);
{ double i_394 = 0d;
for (; (i_394 < J.N(J.Get(q_393, N.count, ref S[510]))); i_394++) { { if (((J.N(J.M(q_393, N.getY, ref S[512], i_394)) + y_390) < 0d)) { _ = J.M(q_393, N.setY, ref S[513], i_394, ((-y_390) + ((J.N(J.M(q_393, N.getY, ref S[514], i_394)) + y_390) * 0.25d)));
}
} } }
_ = J.M(g_392, N.computeVertexNormals, ref S[515]);
_ = J.C(put_273, g_392, ((Lib.Cos(a_387) * d_388) * L_385), y_390, (((Lib.Sin(a_387) * d_388) * L_385) * 0.7d));
} } }
_ = (shade_275 = 1d);
} else if (J.Eq(wid_266, (Val)("moon"))) { _ = J.C(put_273, rock_23((sc_271 * 0.55d), (sc_271 * 0.16d), (sc_271 * 0.5d), (J.N(J.C(R_272)) * 90d)), 0d, 0d, 0d, ((J.N(J.C(R_272)) - 0.5d) * 0.5d), ((J.N(J.C(R_272)) - 0.5d) * 0.5d));
if ((J.N(J.C(R_272)) < 0.6d)) { _ = J.C(put_273, rock_23((sc_271 * 0.2d), (sc_271 * 0.06d), (sc_271 * 0.22d), (J.N(J.C(R_272)) * 90d)), (sc_271 * 0.8d), (sc_271 * 0.2d), 0d);
}
} else if (J.Eq(wid_266, (Val)("bloom"))) { _ = isle_279(0d);
{ double k_395 = 0d;
for (; (k_395 < 3d); k_395++) { { double h_396 = (sc_271 * (0.6d + (J.N(J.C(R_272)) * 0.9d)));
double a_397 = (J.N(J.C(R_272)) * 6.283d);
double d_398 = ((J.N(J.C(R_272)) * sc_271) * 0.5d);
_ = add_276(new Val[] { (Val)new Three.CylinderGeometry((sc_271 * 0.03d), (sc_271 * 0.05d), h_396, 5d), (Lib.Cos(a_397) * d_398), ((sc_271 * 0.16d) + (h_396 / 2d)), (Lib.Sin(a_397) * d_398) });
_ = add_276(new Val[] { J.M((Val)new Three.SphereGeometry((sc_271 * 0.2d), 8d, 5d), N.scale, ref S[516], 1d, 0.35d, 1d), (Lib.Cos(a_397) * d_398), ((sc_271 * 0.16d) + h_396), (Lib.Sin(a_397) * d_398) });
} } }
} else if (J.Eq(wid_266, (Val)("echo"))) { double h_399 = (sc_271 * J.N(J.Add((Val)(1.2d), J.C(R_272))));
_ = add_276(new Val[] { (Val)new Three.CylinderGeometry((sc_271 * 0.2d), (sc_271 * 0.26d), (h_399 + 50d), 6d), ((-sc_271) * 0.4d), ((h_399 - 50d) / 2d), 0d });
_ = add_276(new Val[] { (Val)new Three.CylinderGeometry((sc_271 * 0.2d), (sc_271 * 0.26d), (h_399 + 50d), 6d), (sc_271 * 0.4d), ((h_399 - 50d) / 2d), 0d });
_ = add_276(new Val[] { (Val)new Three.BoxGeometry((sc_271 * 1.2d), (sc_271 * 0.18d), (sc_271 * 0.3d)), 0d, h_399, 0d });
} else { _ = isle_279((2d + Math.Floor((J.N(J.C(R_272)) * 3d))));
}
























return default(Val);
}
}
}
