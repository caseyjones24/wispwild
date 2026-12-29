// Written by unity/tools/translate from src/backdrop.js. Do not edit: change the browser game and run the tool again.
#pragma warning disable
using System;
using Unity.IL2CPP.CompilerServices;

namespace Wisp.Js {
[Il2CppSetOption(Option.NullChecks, false), Il2CppSetOption(Option.ArrayBoundsChecks, false)]
public static class M_backdrop {
static readonly Site[] S = new Site[457];
static readonly Lit L0 = new Lit(N.transparent, N.blending, N.blendSrc, N.blendDst, N.depthWrite, N.fog);
static readonly Lit L1 = new Lit(N.map, N.transparent, N.blending, N.depthWrite, N.fog);
static readonly Lit L2 = new Lit(N.color, N.emissive, N.fog, N.depthWrite);
static readonly Lit L3 = new Lit(N.map, N.color, N.transparent, N.blending, N.depthWrite, N.fog);
static readonly Lit L4 = new Lit(N.color, N.side, N.depthWrite, N.fog);
static readonly Lit L5 = new Lit(N.w, N.g, N.ball, N.mat, N.halo, N.ring, N.elev, N.hall);
static readonly Lit L6 = new Lit(N.vertexColors, N.fog);
public static Val FINE_9;
public static double D_10;
public static double ELEV_11;
public static Val tmp_12;
public static Val cA_13;
public static Val cB_14;
public static readonly Cls Backdrop_17 = new Cls("Backdrop");
internal static bool begun;
// As before the first start: nothing of the last one is held on to.
public static void Again() { begun = false; FINE_9 = default(Val); D_10 = default(double); ELEV_11 = default(double); tmp_12 = default(Val); cA_13 = default(Val); cB_14 = default(Val); }
public static void Init() { if (begun) return; begun = true;
M_world.Init();
M_voyage.Init();
M_keepsakes.Init();
M_atlas.Init();
Main();
}
static Val Main() { Val self = default(Val);
FINE_9 = (Val)(1d);
D_10 = 900d;
ELEV_11 = 0.33d;
tmp_12 = (Val)new Three.Vector3();
cA_13 = (Val)new Three.Color();
cB_14 = (Val)new Three.Color();
Backdrop_17.Setup(default(Val));
Backdrop_17.ctor = (Fn)J.F4(Backdrop_17_ctor).o;
Backdrop_17.Method(N.update, J.F1(Backdrop_17_update));
return default(Val);
}
public static Val Backdrop_17_ctor(Val self, Val G_35, Val scene_36, Val sky_37, Val sunDir_38) { Val glowTex_42 = default(Val);
_ = (FINE_9 = J.At(J.A(0.45d, 0.65d, 1d), (J.NN(out Val t1, J.Get(G_35, N.quality, ref S[0])) ? J.N(t1) : 1d)));
_ = J.Set(self, N.G, ref S[1], G_35);
_ = J.Set(self, N.sky, ref S[2], sky_37);
_ = J.Set(self, N.t, ref S[3], 0d);
Val h_39 = J.M((Val)new Three.Vector2(J.X(sunDir_38, ref S[4]), J.Z(sunDir_38, ref S[5])), N.normalize, ref S[6]);
_ = J.Set(self, N.azSun, ref S[9], Lib.Atan2(J.Yn(h_39, ref S[7]), J.Xn(h_39, ref S[8])));
_ = J.Set(self, N.dir, ref S[12], (Val)new Three.Vector3((Lib.Cos(J.Gn(self, N.azSun, ref S[10])) * Lib.Cos(ELEV_11)), Lib.Sin(ELEV_11), (Lib.Sin(J.Gn(self, N.azSun, ref S[11])) * Lib.Cos(ELEV_11))));
_ = J.M(J.Get(J.Get(J.Get(J.Get(sky_37, N.material, ref S[13]), N.uniforms, ref S[14]), N.uSun, ref S[15]), N.value, ref S[16]), N.copy, ref S[17], J.Get(self, N.dir, ref S[18]));
Val early_40(Val m_45, double ro_46) { _ = J.Set(m_45, N.renderOrder, ref S[19], ro_46);
_ = J.Set(m_45, N.frustumCulled, ref S[20], false);
_ = J.Set(J.Get(m_45, N.userData, ref S[22]), N.global, ref S[23], true);
_ = J.M(scene_36, N.add, ref S[24], m_45);
return m_45;
}
Val blendOver_41 = J.O(L0, false, Three.CustomBlending, Three.SrcAlphaFactor, Three.OneMinusSrcAlphaFactor, false, false);
_ = J.Set(self, N.corona, ref S[25], early_40((Val)new Three.Mesh((Val)new Three.PlaneGeometry(1d, 1d), (Val)new Three.MeshBasicMaterial(J.O(L1, radial_15(J.A(J.A(0d, "rgba(255,255,255,1)"), J.A(0.25d, "rgba(255,255,255,0.45)"), J.A(0.6d, "rgba(255,255,255,0.12)"), J.A(1d, "rgba(255,255,255,0)")), 128d), false, Three.AdditiveBlending, false, false))), (-9d)));
_ = J.Set(self, N.disc, ref S[26], early_40((Val)new Three.Mesh((Val)new Three.PlaneGeometry(1d, 1d), (Val)new Three.MeshBasicMaterial((Val)J.O0().Put(N.map, radial_15(J.A(J.A(0d, "rgba(255,255,255,1)"), J.A(0.62d, "rgba(235,235,235,1)"), J.A(0.8d, "rgba(200,200,200,1)"), J.A(0.86d, "rgba(255,255,255,0)"), J.A(1d, "rgba(255,255,255,0)")), 128d)).Spread(blendOver_41))), (-8d)));
_ = J.Set(self, N.gloam, ref S[27], early_40((Val)new Three.Mesh((Val)new Three.PlaneGeometry(1d, 1d), (Val)new Three.MeshBasicMaterial((Val)J.O0().Put(N.map, radial_15(J.A(J.A(0d, "rgba(255,255,255,1)"), J.A(0.7d, "rgba(255,255,255,0.97)"), J.A(0.92d, "rgba(255,255,255,0.5)"), J.A(1d, "rgba(255,255,255,0)")), 128d)).Put(N.color, 2233904d).Spread(blendOver_41))), (-7.9d)));
_ = J.Set(self, N.mapPos, ref S[34], J.F1((_3, id_47) => { if (J.Eq(id_47, (Val)("sun"))) { return (Val)new Three.Vector2(0d, 0d);
}
Val w_48 = J.M(M_voyage.WORLDS_16, N.find, ref S[28], J.F1((_4, x_49) => (Val)(J.Eq(J.Get(x_49, N.id, ref S[29]), id_47))));
return (Val)new Three.Vector2((Lib.Cos(J.N(J.Get(w_48, N.a, ref S[30]))) * J.Gn(w_48, N.r, ref S[31])), (Lib.Sin(J.N(J.Get(w_48, N.a, ref S[32]))) * J.Gn(w_48, N.r, ref S[33])));
}));
glowTex_42 = radial_15(J.A(J.A(0d, "rgba(255,255,255,0.8)"), J.A(0.35d, "rgba(255,255,255,0.25)"), J.A(1d, "rgba(255,255,255,0)")), 128d);
_ = J.Set(self, N.planets, ref S[57], J.M(M_voyage.WORLDS_16, N.map, ref S[35], J.F2((_5, w_50, i_51) => { Val g_52 = (Val)new Three.Group();
_ = J.Set(J.Get(g_52, N.userData, ref S[37]), N.global, ref S[38], true);
_ = J.M(scene_36, N.add, ref S[39], g_52);
Val mat_53 = (Val)new Three.MeshLambertMaterial(J.O(L2, J.Get(w_50, N.col, ref S[40]), 0d, false, false));
Val ball_54 = (Val)new Three.Mesh((Val)new Three.SphereGeometry(1d, 24d, 16d), mat_53);
_ = J.Set(ball_54, N.renderOrder, ref S[41], (-7d));
_ = J.Set(ball_54, N.frustumCulled, ref S[42], false);
_ = J.M(g_52, N.add, ref S[43], ball_54);
Val halo_55 = (Val)new Three.Mesh((Val)new Three.PlaneGeometry(1d, 1d), (Val)new Three.MeshBasicMaterial(J.O(L3, glowTex_42, J.Get(w_50, N.col, ref S[44]), false, Three.AdditiveBlending, false, false)));
_ = J.Set(halo_55, N.renderOrder, ref S[45], (-8d));
_ = J.Set(halo_55, N.frustumCulled, ref S[46], false);
_ = J.M(g_52, N.add, ref S[47], halo_55);
Val ring_56 = (Val)new Three.Mesh((Val)new Three.RingGeometry(1.5d, 1.9d, 48d), (Val)new Three.MeshBasicMaterial(J.O(L4, 16769184d, Three.DoubleSide, false, false)));
_ = J.Set(ring_56, N.renderOrder, ref S[48], (-6d));
_ = J.Set(ring_56, N.frustumCulled, ref S[49], false);
_ = J.Set(J.Get(ring_56, N.rotation, ref S[51]), N.x, ref S[52], (1.2d + ((J.N(i_51) % 3d) * 0.15d)));
_ = J.M(g_52, N.add, ref S[53], ring_56);
return J.O(L5, w_50, g_52, ball_54, mat_53, halo_55, ring_56, (0.12d + (0.2d * J.N(J.C(rng_16((Val)((31d + (J.N(i_51) * 17d)))))))), J.M(M_keepsakes.WORLDS_11, N.find, ref S[54], J.F1((_6, x_57) => (Val)(J.Eq(J.Get(x_57, N.id, ref S[55]), J.Get(w_50, N.id, ref S[56]))))));
})));
Val groups_43 = (Val)J.O0();
{ Arr t5 = J.It(M_world.ISLANDS_127); for (int it5 = 0; it5 < t5.n; it5++) { Val isl_58 = t5.a[it5];
{ Val wid_59 = J.C(M_atlas.worldOfLevel_16, M_world.LEVEL_OF_131(J.Get(isl_58, N.id, ref S[58])));
_ = J.M((J.NN(out Val t6, J.GetK(groups_43, wid_59)) ? t6 : (Val)J.SetK(groups_43, wid_59, J.A())), N.push, ref S[59], isl_58);
} } }
_ = J.Set(self, N.make, ref S[60], (Val)J.O0());
_ = J.Set(self, N.ring, ref S[61], J.A());
double seed_44 = 7d;
{ Arr t7 = J.It(Lib.Object_entries(groups_43)); for (int it7 = 0; it7 < t7.n; it7++) { Val wid_60 = J.At(t7.a[it7], 0d);
Val isls_61 = J.At(t7.a[it7], 1d);
{ Val C_67 = default(Val);
double inner_69 = default(double);
double outer_70 = default(double);
double x0_62 = 1000000000d;
double x1_63 = (-1000000000d);
double z0_64 = 1000000000d;
double z1_65 = (-1000000000d);
double y_66 = 0d;
{ Arr t8 = J.It(isls_61); for (int it8 = 0; it8 < t8.n; it8++) { Val i_71 = t8.a[it8];
{ _ = (x0_62 = Lib.Min(x0_62, J.Gn(i_71, N.cx, ref S[62])));
_ = (x1_63 = Lib.Max(x1_63, J.Gn(i_71, N.cx, ref S[63])));
_ = (z0_64 = Lib.Min(z0_64, J.Gn(i_71, N.cz, ref S[64])));
_ = (z1_65 = Lib.Max(z1_65, J.Gn(i_71, N.cz, ref S[65])));
_ = (y_66 += J.Gn(i_71, N.cy, ref S[66]));
} } }
C_67 = (Val)new Three.Vector3(((x0_62 + x1_63) / 2d), (y_66 / J.Len(isls_61)), ((z0_64 + z1_65) / 2d));
double ext_68 = 0d;
{ Arr t9 = J.It(isls_61); for (int it9 = 0; it9 < t9.n; it9++) { Val i_72 = t9.a[it9];
{ _ = (ext_68 = Lib.Max(ext_68, (Lib.Hypot((J.Gn(i_72, N.cx, ref S[67]) - J.Xn(C_67, ref S[68])), (J.Gn(i_72, N.cz, ref S[69]) - J.Zn(C_67, ref S[70]))) + (J.N(J.Get(i_72, N.R, ref S[71])) * J.N((J.T(out Val t10, J.Get(i_72, N.S, ref S[72])) ? t10 : (Val)(1d)))))));
} } }
inner_69 = (ext_68 + 240d);
outer_70 = Lib.Min((inner_69 + 320d), (1420d - ext_68));
_ = J.SetK(J.Get(self, N.make, ref S[114]), wid_60, J.C(J.F1((_7, sd_73) => J.F0((_8) => { Val layer_74(double k_75, double n_76, double r0_77, double r1_78, double s0_79, double s1_80, Val seed_81) { Val R_82 = rng_16(seed_81);
Val parts_83 = J.A();
{ double j_91 = 0d;
for (; (j_91 < n_76); j_91++) { { double a_92 = ((((j_91 + (J.N(J.C(R_82)) * 0.7d)) / n_76) * Math.PI) * 2d);
double d_93 = (r0_77 + (J.N(J.C(R_82)) * (r1_78 - r0_77)));
double sc_94 = (s0_79 + (J.N(J.C(R_82)) * (s1_80 - s0_79)));
_ = shape_25(wid_60, parts_83, (J.Xn(C_67, ref S[74]) + (Lib.Cos(a_92) * d_93)), ((J.Yn(C_67, ref S[75]) - 20d) + (J.N(J.C(R_82)) * 50d)), (J.Zn(C_67, ref S[76]) + (Lib.Sin(a_92) * d_93)), sc_94, R_82);
} } }
Val geo_84 = Three.mergeGeometries(parts_83, false);
_ = J.M(parts_83, N.forEach, ref S[77], J.F1((_10, p_95) => J.M(p_95, N.dispose, ref S[78])));
Val nrm_85 = J.Get(J.Get(geo_84, N.attributes, ref S[79]), N.normal, ref S[80]);
Val pos_86 = J.Get(J.Get(geo_84, N.attributes, ref S[81]), N.position, ref S[82]);
Val own_87 = J.Get(J.Get(geo_84, N.attributes, ref S[83]), N.aFar, ref S[84]);
Val col_88 = Lib.New_Float32Array((J.N(J.Get(pos_86, N.count, ref S[85])) * 3d));
Val L_89 = J.M((Val)new Three.Vector3(J.X(J.Get(self, N.dir, ref S[86]), ref S[87]), 0.75d, J.Z(J.Get(self, N.dir, ref S[88]), ref S[89])), N.normalize, ref S[90]);
{ double v_96 = 0d;
for (; (v_96 < J.N(J.Get(pos_86, N.count, ref S[92]))); v_96++) { { double lit_97 = (((J.N(J.M(nrm_85, N.getX, ref S[93], v_96)) * J.Xn(L_89, ref S[94])) + (J.N(J.M(nrm_85, N.getY, ref S[95], v_96)) * J.Yn(L_89, ref S[96]))) + (J.N(J.M(nrm_85, N.getZ, ref S[97], v_96)) * J.Zn(L_89, ref S[98])));
double up_98 = Lib.Max(0d, J.N(J.M(nrm_85, N.getY, ref S[99], v_96)));
double c_99 = (((0.8d + (0.3d * lit_97)) + (0.1d * up_98)) * J.N(J.M(own_87, N.getY, ref S[100], v_96)));
double haze_100 = (Math.Pow(Lib.Min(1d, Lib.Max(0d, J.N(J.M(own_87, N.getX, ref S[101], v_96)))), 1.3d) * ((J.N(J.M(own_87, N.getX, ref S[103], v_96)) > 0.8d) ? 1d : 0.9d));
double q_101 = (c_99 + (((1d / k_75) - c_99) * haze_100));
_ = J.SetK(col_88, (v_96 * 3d), (q_101 * (1d + (0.05d * lit_97))));
_ = J.SetK(col_88, ((v_96 * 3d) + 1d), q_101);
_ = J.SetK(col_88, ((v_96 * 3d) + 2d), (q_101 * (1d - (0.05d * lit_97))));
} } }
_ = J.M(geo_84, N.setAttribute, ref S[104], "color", (Val)new Three.BufferAttribute(col_88, 3d));
_ = J.M(geo_84, N.deleteAttribute, ref S[105], "aFar");
Val m_90 = (Val)new Three.Mesh(geo_84, (Val)new Three.MeshBasicMaterial(J.O(L6, true, false)));
_ = J.Set(J.Get(m_90, N.userData, ref S[107]), N.global, ref S[108], true);
_ = J.Set(m_90, N.frustumCulled, ref S[109], false);
_ = J.Set(J.Get(m_90, N.userData, ref S[111]), N.k, ref S[112], k_75);
_ = J.M(scene_36, N.add, ref S[113], m_90);
return m_90;
}
return J.A(layer_74(0.6d, 9d, inner_69, (inner_69 + ((outer_70 - inner_69) * 0.4d)), 22d, 42d, J.Add(sd_73, (Val)(101d))), layer_74(0.8d, 12d, (inner_69 + ((outer_70 - inner_69) * 0.55d)), outer_70, 34d, 70d, J.Add(sd_73, (Val)(202d))));
})), seed_44));
_ = (seed_44 += 202d);
} } }
_ = J.Set(self, N.world, ref S[115], Val.Null);
return default(Val);
}
public static Val Backdrop_17_update(Val self, Val dt_102) { Val wid_106 = default(Val);
Val G_103 = J.Get(self, N.G, ref S[116]);
Val s_104 = J.Get(G_103, N.state, ref S[117]);
Val cam_105 = J.Get(G_103, N.camera, ref S[118]);
if (!J.T(cam_105)) { return default(Val);
}
_ = J.Set(self, N.t, ref S[120], J.Add(J.Get(self, N.t, ref S[119]), dt_102));
wid_106 = J.C(M_atlas.worldOfLevel_16, J.Get(G_103, N.level, ref S[121]));
if (!J.Eq(wid_106, J.Get(self, N.world, ref S[122]))) { { Arr t14 = J.It(J.Get(self, N.ring, ref S[123])); for (int it14 = 0; it14 < t14.n; it14++) { Val m_115 = t14.a[it14];
{ _ = J.M(m_115, N.removeFromParent, ref S[124]);
_ = J.M(J.Get(m_115, N.geometry, ref S[125]), N.dispose, ref S[126]);
_ = J.M(J.Get(m_115, N.material, ref S[127]), N.dispose, ref S[128]);
} } }
_ = J.Set(self, N.ring, ref S[130], (J.T(out Val t15, (J.Is1(out Val t16, J.Get(self, N.make, ref S[129])) && J.NN(out Val t17, J.GetK(t16, wid_106)) ? J.CS(t17, t16) : default(Val))) ? t15 : J.A()));
_ = J.Set(self, N.world, ref S[131], wid_106);
}
Val fog_107 = J.Get(J.Get(J.Get(G_103, N.scene, ref S[132]), N.fog, ref S[133]), N.color, ref S[134]);
{ Arr t18 = J.It(J.Get(self, N.ring, ref S[135])); for (int it18 = 0; it18 < t18.n; it18++) { Val m_116 = t18.a[it18];
{ _ = J.M(J.M(J.Get(J.Get(m_116, N.material, ref S[136]), N.color, ref S[137]), N.copy, ref S[138], fog_107), N.multiplyScalar, ref S[139], (J.N(J.Get(J.Get(m_116, N.userData, ref S[140]), N.k, ref S[141])) * (J.Eq(wid_106, (Val)("storm")) ? 1.35d : 1d)));
} } }
Val here_108 = J.M(self, N.mapPos, ref S[142], (J.Eq(wid_106, (Val)("sun")) ? (Val)("sun") : (J.T(J.M(M_voyage.WORLDS_16, N.some, ref S[143], J.F1((_12, w_117) => (Val)(J.Eq(J.Get(w_117, N.id, ref S[144]), wid_106))))) ? wid_106 : (Val)("wisp"))));
double bs_109 = Lib.Atan2((-J.Yn(here_108, ref S[145])), (-J.Xn(here_108, ref S[146])));
double dSun_110 = Lib.Max(J.N(J.M(here_108, N.length, ref S[147])), 10d);
double lit_111 = ((J.T(J.Get(s_104, N.sunEnd, ref S[148])) || J.T((J.NN(out Val t19, J.Get(s_104, N.sun, ref S[149])) ? J.Get(t19, N.given, ref S[150]) : default(Val)))) ? 1d : (0.22d + (0.42d * Lib.Min(1d, (J.N((J.T(out Val t20, (J.NN(out Val t21, J.Get(G_103, N.missions, ref S[151])) && J.NN(out Val t22, J.Get(t21, N.count, ref S[152])) ? J.CS(t22, t21) : default(Val))) ? t20 : (Val)(0d))) / 74d)))));
double pulse_112 = ((lit_111 < 1d) ? (1d + ((Lib.Sin((J.N(J.Get(self, N.t, ref S[153])) * 1.1d)) * 0.06d) * (1d - lit_111))) : 1d);
bool onSun_113 = J.Eq(wid_106, (Val)("sun"));
_ = J.Set(J.Get(self, N.disc, ref S[158]), N.visible, ref S[159], J.Set(J.Get(self, N.corona, ref S[156]), N.visible, ref S[157], !onSun_113));
_ = J.Set(J.Get(self, N.gloam, ref S[161]), N.visible, ref S[162], (!onSun_113 && (lit_111 < 1d)));
if (!onSun_113) { double r_118 = Lib.Min(90d, Lib.Max(30d, (2600d / dSun_110)));
_ = J.M(J.M(J.Get(J.Get(self, N.disc, ref S[163]), N.position, ref S[164]), N.copy, ref S[165], J.Get(cam_105, N.position, ref S[166])), N.addScaledVector, ref S[167], J.Get(self, N.dir, ref S[168]), (D_10 + 20d));
_ = J.M(J.Get(J.Get(self, N.corona, ref S[169]), N.position, ref S[170]), N.copy, ref S[171], J.Get(J.Get(self, N.disc, ref S[172]), N.position, ref S[173]));
_ = J.M(J.Get(J.Get(self, N.disc, ref S[174]), N.quaternion, ref S[175]), N.copy, ref S[176], J.Get(cam_105, N.quaternion, ref S[177]));
_ = J.M(J.Get(J.Get(self, N.corona, ref S[178]), N.quaternion, ref S[179]), N.copy, ref S[180], J.Get(cam_105, N.quaternion, ref S[181]));
_ = J.M(J.Get(J.Get(self, N.disc, ref S[182]), N.scale, ref S[183]), N.setScalar, ref S[184], (r_118 * 2d));
_ = J.M(J.Get(J.Get(self, N.corona, ref S[185]), N.scale, ref S[186]), N.setScalar, ref S[187], ((r_118 * (5d + (5d * lit_111))) * pulse_112));
_ = J.M(J.M(J.Get(J.Get(self, N.gloam, ref S[188]), N.position, ref S[189]), N.copy, ref S[190], J.Get(cam_105, N.position, ref S[191])), N.addScaledVector, ref S[192], J.Get(self, N.dir, ref S[193]), (D_10 + 10d));
_ = J.M(J.Get(J.Get(self, N.gloam, ref S[194]), N.quaternion, ref S[195]), N.copy, ref S[196], J.Get(cam_105, N.quaternion, ref S[197]));
_ = J.M(J.Get(J.Get(self, N.gloam, ref S[198]), N.scale, ref S[199]), N.setScalar, ref S[200], (((r_118 * 2d) * Lib.Max(0d, (0.86d - (0.5d * lit_111)))) * (2d - pulse_112)));
_ = J.M(J.M(J.Get(J.Get(J.Get(self, N.disc, ref S[201]), N.material, ref S[202]), N.color, ref S[203]), N.copy, ref S[204], J.M(J.M(J.M(cA_13, N.set, ref S[205], 16742970d), N.lerp, ref S[206], J.M(cB_14, N.set, ref S[207], 16762992d), Lib.Min(1d, (lit_111 * 1.3d))), N.lerp, ref S[208], J.M(cB_14, N.set, ref S[209], 16774360d), (Lib.Max(0d, (lit_111 - 0.6d)) * 2.5d))), N.multiplyScalar, ref S[210], pulse_112);
_ = J.M(J.M(J.Get(J.Get(J.Get(self, N.corona, ref S[211]), N.material, ref S[212]), N.color, ref S[213]), N.copy, ref S[214], J.M(J.M(cA_13, N.set, ref S[215], 9056280d), N.lerp, ref S[216], J.M(cB_14, N.set, ref S[217], 16756816d), lit_111)), N.multiplyScalar, ref S[218], (0.25d + (0.55d * lit_111)));
}
if (J.T(J.Get(J.Get(J.Get(J.Get(self, N.sky, ref S[219]), N.material, ref S[220]), N.uniforms, ref S[221]), N.uSunK, ref S[222]))) { _ = J.Set(J.Get(J.Get(J.Get(J.Get(self, N.sky, ref S[227]), N.material, ref S[228]), N.uniforms, ref S[229]), N.uSunK, ref S[230]), N.value, ref S[231], (onSun_113 ? 0d : lit_111));
}
Val wonderPlanet_114 = (J.NN(out Val t29, J.Get(G_103, N.wonders, ref S[232])) && J.NN(out Val t28, J.Get(t29, N.planet, ref S[233])) ? J.Get(t28, N.visible, ref S[234]) : default(Val));
{ Arr t30 = J.It(J.Get(self, N.planets, ref S[235])); for (int it30 = 0; it30 < t30.n; it30++) { Val p_119 = t30.a[it30];
{ Val id_120 = J.Get(J.Get(p_119, N.w, ref S[236]), N.id, ref S[237]);
Val show_121 = (J.T(out Val t31, (J.T(out Val t32, (Val)(!J.Eq(id_120, wid_106))) ? (J.T(J.GetK(M_keepsakes.KNOWN_12, id_120)) ? J.CS(J.GetK(J.Tmp(out Val t33, M_keepsakes.KNOWN_12), id_120), t33, s_104) : (Val)(!!J.T((J.NN(out Val t34, J.Get(s_104, N.wonders, ref S[238])) ? J.GetK(t34, id_120) : default(Val))))) : t32)) ? (Val)(!(J.Eq(id_120, (Val)("cinder")) && J.T(wonderPlanet_114))) : t31);
_ = J.Set(J.Get(p_119, N.g, ref S[240]), N.visible, ref S[241], show_121);
if (!J.T(show_121)) { continue;
}
Val q_122 = J.M(self, N.mapPos, ref S[242], id_120);
double bj_123 = Lib.Atan2((J.Yn(q_122, ref S[243]) - J.Yn(here_108, ref S[244])), (J.Xn(q_122, ref S[245]) - J.Xn(here_108, ref S[246])));
double dist_124 = Lib.Max(8d, J.N(J.M(q_122, N.distanceTo, ref S[247], here_108)));
double az_125 = (J.Gn(self, N.azSun, ref S[248]) + (bj_123 - bs_109));
double el_126 = J.Gn(p_119, N.elev, ref S[249]);
_ = J.M(tmp_12, N.set, ref S[250], (Lib.Cos(az_125) * Lib.Cos(el_126)), Lib.Sin(el_126), (Lib.Sin(az_125) * Lib.Cos(el_126)));
_ = J.M(J.M(J.Get(J.Get(p_119, N.g, ref S[251]), N.position, ref S[252]), N.copy, ref S[253], J.Get(cam_105, N.position, ref S[254])), N.addScaledVector, ref S[255], tmp_12, D_10);
double r_127 = Lib.Min(34d, Lib.Max(7d, ((J.N(J.Get(J.Get(p_119, N.w, ref S[256]), N.size, ref S[257])) * 520d) / dist_124)));
_ = J.M(J.Get(J.Get(p_119, N.g, ref S[258]), N.scale, ref S[259]), N.setScalar, ref S[260], r_127);
_ = J.M(J.Get(J.Get(p_119, N.halo, ref S[261]), N.quaternion, ref S[262]), N.copy, ref S[263], J.Get(cam_105, N.quaternion, ref S[264]));
_ = J.M(J.Get(J.Get(p_119, N.halo, ref S[265]), N.scale, ref S[266]), N.setScalar, ref S[267], 4.2d);
bool awake_128 = !!J.T((J.NN(out Val t36, J.Get(p_119, N.hall, ref S[268])) && J.NN(out Val t37, J.Get(t36, N.awake, ref S[269])) ? J.CS(t37, t36, s_104) : default(Val)));
bool beaten_129 = !!J.T((J.NN(out Val t38, J.Get(p_119, N.hall, ref S[270])) && J.NN(out Val t39, J.Get(t38, N.guard, ref S[271])) ? J.CS(t39, t38, s_104) : default(Val)));
_ = J.M(J.Get(J.Get(p_119, N.mat, ref S[272]), N.color, ref S[273]), N.set, ref S[274], J.Get(J.Get(p_119, N.w, ref S[275]), N.col, ref S[276]));
if (!awake_128) { _ = J.M(J.Get(J.Get(p_119, N.mat, ref S[277]), N.color, ref S[278]), N.lerp, ref S[279], J.M(cB_14, N.set, ref S[280], 13160672d), 0.6d);
}
_ = J.M(J.M(J.Get(J.Get(p_119, N.mat, ref S[281]), N.emissive, ref S[282]), N.copy, ref S[283], J.Get(J.Get(p_119, N.mat, ref S[284]), N.color, ref S[285])), N.multiplyScalar, ref S[286], (awake_128 ? 0.35d : 0.45d));
_ = J.Set(J.Get(p_119, N.halo, ref S[288]), N.visible, ref S[289], true);
_ = J.M(J.M(J.Get(J.Get(J.Get(p_119, N.halo, ref S[290]), N.material, ref S[291]), N.color, ref S[292]), N.copy, ref S[293], J.Get(J.Get(p_119, N.mat, ref S[294]), N.color, ref S[295])), N.multiplyScalar, ref S[296], (awake_128 ? 1d : 0.3d));
_ = J.Set(J.Get(p_119, N.ring, ref S[300]), N.visible, ref S[301], (beaten_129 || !!(J.T(J.Get(J.Get(p_119, N.w, ref S[298]), N.ring, ref S[299])) && awake_128)));
_ = J.Set(J.Tmp(out Val t43, J.Get(J.Get(p_119, N.ball, ref S[302]), N.rotation, ref S[303])), N.y, ref S[305], (J.Yn(t43, ref S[304]) + (J.N(dt_102) * 0.05d)));
} } }
return default(Val);
}
public static Val radial_15(Val stops_26, double n_27) { Val c_28 = J.M(Lib.g_document, N.createElement, ref S[306], "canvas");
_ = J.Set(c_28, N.width, ref S[308], J.Set(c_28, N.height, ref S[307], n_27));
Val g_29 = J.M(c_28, N.getContext, ref S[309], "2d");
Val gr_30 = J.M(g_29, N.createRadialGradient, ref S[310], (n_27 / 2d), (n_27 / 2d), 0d, (n_27 / 2d), (n_27 / 2d), (n_27 / 2d));
{ Arr t44 = J.It(stops_26); for (int it44 = 0; it44 < t44.n; it44++) { Val t_32 = J.At(t44.a[it44], 0d);
Val col_33 = J.At(t44.a[it44], 1d);
{ _ = J.M(gr_30, N.addColorStop, ref S[311], t_32, col_33);
} } }
_ = J.Set(g_29, N.fillStyle, ref S[312], gr_30);
_ = J.M(g_29, N.fillRect, ref S[313], 0d, 0d, n_27, n_27);
Val tex_31 = (Val)new Three.CanvasTexture(c_28);
_ = J.Set(tex_31, N.colorSpace, ref S[314], Three.SRGBColorSpace);
return tex_31;
}
public static Val rng_16(Val seed_34) { return Lib.Quick_dice(seed_34);
}
public static double H3_18(double x_130, double y_131, double z_132) { double s_133 = (Lib.Sin((((x_130 * 127.1d) + (y_131 * 311.7d)) + (z_132 * 74.7d))) * 43758.5453d);
return (s_133 - Math.Floor(s_133));
}
public static double ease_19(double t_134) => ((t_134 * t_134) * (3d - (2d * t_134)));
public static double noise_20(Val x_135, Val y_136, double z_137) { double i_138 = Math.Floor(J.N(x_135));
double j_139 = Math.Floor(J.N(y_136));
double k_140 = Math.Floor(z_137);
double u_141 = ease_19((J.N(x_135) - i_138));
double v_142 = ease_19((J.N(y_136) - j_139));
double w_143 = ease_19((z_137 - k_140));
double m_144(double a_145, double b_146, double t_147) => (a_145 + ((b_146 - a_145) * t_147));
return ((m_144(m_144(m_144(H3_18(i_138, j_139, k_140), H3_18((i_138 + 1d), j_139, k_140), u_141), m_144(H3_18(i_138, (j_139 + 1d), k_140), H3_18((i_138 + 1d), (j_139 + 1d), k_140), u_141), v_142), m_144(m_144(H3_18(i_138, j_139, (k_140 + 1d)), H3_18((i_138 + 1d), j_139, (k_140 + 1d)), u_141), m_144(H3_18(i_138, (j_139 + 1d), (k_140 + 1d)), H3_18((i_138 + 1d), (j_139 + 1d), (k_140 + 1d)), u_141), v_142), w_143) * 2d) - 1d);
}
public static Val rock_21(double r_148, Val up_149, Val down_150, Val seed_151) { double N_152 = Lib.Round((44d * J.N(FINE_9)));
Val pos_153 = J.A();
Val idx_154 = J.A();
double ring_155(double a_162, double f_163, double k_164) => noise_20(J.Add((Val)((Lib.Cos(a_162) * f_163)), seed_151), (Val)((Lib.Sin(a_162) * f_163)), k_164);
double rim_156(double a_165) => (r_148 * ((1d + (0.2d * ring_155(a_165, 1.6d, 3d))) + (0.1d * ring_155(a_165, 5d, 8d))));
Val top_157 = J.A(0d, 0.3d, 0.55d, 0.78d, 0.92d, 1d);
Val low_158 = J.A(J.A(0.03d, 1.03d), J.A(0.1d, 0.97d), J.A(0.17d, 0.98d), J.A(0.26d, 0.82d), J.A(0.36d, 0.76d), J.A(0.47d, 0.56d), J.A(0.6d, 0.43d), J.A(0.74d, 0.25d), J.A(0.88d, 0.12d), J.A(1d, 0.02d));
Val tips_159 = J.M(J.A(0d, 1d, 2d, 3d), N.map, ref S[315], J.F1((_22, k_166) => { Val a_167 = J.Add((Val)((J.N(k_166) * 1.7d)), seed_151);
double d_168 = (0.3d + (0.32d * H3_18(J.N(k_166), J.N(seed_151), 1d)));
return J.A((Lib.Cos(J.N(a_167)) * d_168), (Lib.Sin(J.N(a_167)) * d_168), (0.55d + (0.6d * H3_18(J.N(seed_151), J.N(k_166), 2d))));
}));
{ Arr t45 = J.It(top_157); for (int it45 = 0; it45 < t45.n; it45++) { Val t_169 = t45.a[it45];
{ { double i_170 = 0d;
for (; (i_170 < N_152); i_170++) { { double a_171 = ((i_170 / N_152) * 6.283185d);
double d_172 = (rim_156(a_171) * J.N(t_169));
double x_173 = (Lib.Cos(a_171) * d_172);
double z_174 = (Lib.Sin(a_171) * d_172);
_ = J.M(pos_153, N.push, ref S[316], x_173, (((J.N(up_149) * (1d - (J.N(t_169) * J.N(t_169)))) * (0.7d + (0.9d * noise_20(J.Add((Val)(((x_173 / r_148) * 2.4d)), seed_151), (Val)(((z_174 / r_148) * 2.4d)), 1d)))) + (((J.N(up_149) * 0.35d) * ring_155(a_171, 2.5d, 5d)) * J.N(t_169))), z_174);
} } }
} } }
{ Arr t46 = J.It(low_158); for (int it46 = 0; it46 < t46.n; it46++) { Val t_175 = J.At(t46.a[it46], 0d);
Val w_176 = J.At(t46.a[it46], 1d);
{ { double i_177 = 0d;
for (; (i_177 < N_152); i_177++) { { double a_178 = ((i_177 / N_152) * 6.283185d);
double c_179 = Lib.Cos(a_178);
double s_180 = Lib.Sin(a_178);
double k_181 = (J.N(w_176) * ((1d + (0.26d * noise_20(J.Add((Val)((c_179 * 2.8d)), seed_151), (Val)((s_180 * 2.8d)), (J.N(t_175) * 5d)))) + (0.12d * noise_20(J.Add((Val)((c_179 * 6d)), seed_151), (Val)((s_180 * 6d)), (J.N(t_175) * 9d)))));
double x_182 = (c_179 * k_181);
double z_183 = (s_180 * k_181);
double hang_184 = 0d;
{ Arr t47 = J.It(tips_159); for (int it47 = 0; it47 < t47.n; it47++) { Val px_185 = J.At(t47.a[it47], 0d);
Val pz_186 = J.At(t47.a[it47], 1d);
Val h_187 = J.At(t47.a[it47], 2d);
{ _ = (hang_184 = Lib.Max(hang_184, (J.N(h_187) * Lib.Max(0d, (1d - (Lib.Hypot((x_182 - J.N(px_185)), (z_183 - J.N(pz_186))) / 0.55d))))));
} } }
_ = J.M(pos_153, N.push, ref S[317], (x_182 * rim_156(a_178)), ((-J.N(down_150)) * (((J.N(t_175) * 0.62d) + ((hang_184 * 0.75d) * ease_19(Lib.Min(1d, (J.N(t_175) * 1.6d))))) + (0.05d * noise_20((Val)((c_179 * 5d)), J.Add((Val)((s_180 * 5d)), seed_151), (J.N(t_175) * 6d))))), (z_183 * rim_156(a_178)));
} } }
} } }
double M_160 = (J.Len(top_157) + J.Len(low_158));
{ double j_188 = 0d;
for (; ((j_188 + 1d) < M_160); j_188++) { { { double i_189 = 0d;
for (; (i_189 < N_152); i_189++) { { double p_190 = ((j_188 * N_152) + i_189);
double n_191 = ((j_188 * N_152) + ((i_189 + 1d) % N_152));
_ = J.M(idx_154, N.push, ref S[318], p_190, n_191, (n_191 + N_152), p_190, (n_191 + N_152), (p_190 + N_152));
} } }
} } }
Val g_161 = (Val)new Three.BufferGeometry();
_ = J.M(g_161, N.setAttribute, ref S[319], "position", (Val)new Three.Float32BufferAttribute(pos_153, 3d));
_ = J.M(g_161, N.setIndex, ref S[320], idx_154);
_ = J.M(g_161, N.computeVertexNormals, ref S[321]);
return g_161;
}
public static Val worn_22(Val geo_192, Val leaf_193) { Val p_194 = (J.T(out Val t48, J.Get(geo_192, N.parameters, ref S[322])) ? t48 : (Val)J.O0());
Val T_195 = J.Get(geo_192, N.type, ref S[323]);
Val g_196 = geo_192;
double amp_197 = 0.1d;
Val size_198 = (Val)(1d);
if ((J.Eq(T_195, (Val)("CylinderGeometry")) || J.Eq(T_195, (Val)("ConeGeometry")))) { Val rt_203 = (J.NN(out Val t49, J.Get(p_194, N.radiusTop, ref S[324])) ? t49 : (Val)(0d));
Val rb_204 = (J.NN(out Val t50, J.Get(p_194, N.radiusBottom, ref S[325])) ? t50 : J.Get(p_194, N.radius, ref S[326]));
double R_205 = Lib.Max(J.N(rt_203), J.N(rb_204));
bool big_206 = (J.N(J.Get(p_194, N.radialSegments, ref S[328])) > 4d);
_ = (g_196 = (Val)new Three.CylinderGeometry(Lib.Max(J.N(rt_203), (R_205 * 0.03d)), Lib.Max(J.N(rb_204), (R_205 * 0.03d)), J.Get(p_194, N.height, ref S[329]), (big_206 ? Lib.Max(8d, Lib.Round((18d * J.N(FINE_9)))) : 6d), Lib.Min(12d, Lib.Max(3d, Lib.Round((((J.N(J.Get(p_194, N.height, ref S[330])) / R_205) * 2.5d) * J.N(FINE_9)))))));
_ = (size_198 = (Val)(R_205));
_ = (amp_197 = (big_206 ? 0.13d : 0d));
} else if (J.Eq(T_195, (Val)("SphereGeometry"))) { _ = (g_196 = (Val)new Three.SphereGeometry(J.Get(p_194, N.radius, ref S[331]), Lib.Round((18d * J.N(FINE_9))), Lib.Round((11d * J.N(FINE_9))), J.Get(p_194, N.phiStart, ref S[332]), J.Get(p_194, N.phiLength, ref S[333]), J.Get(p_194, N.thetaStart, ref S[334]), J.Get(p_194, N.thetaLength, ref S[335])));
_ = (size_198 = J.Get(p_194, N.radius, ref S[336]));
_ = (amp_197 = (J.T(leaf_193) ? 0.16d : 0.05d));
} else if ((J.Eq(T_195, (Val)("DodecahedronGeometry")) || J.Eq(T_195, (Val)("IcosahedronGeometry")))) { _ = (g_196 = (Val)new Three.SphereGeometry(J.Get(p_194, N.radius, ref S[337]), Lib.Round((18d * J.N(FINE_9))), Lib.Round((12d * J.N(FINE_9)))));
_ = (size_198 = J.Get(p_194, N.radius, ref S[338]));
_ = (amp_197 = 0.17d);
} else if (J.Eq(T_195, (Val)("TorusGeometry"))) { _ = (g_196 = (Val)new Three.TorusGeometry(J.Get(p_194, N.radius, ref S[339]), J.Get(p_194, N.tube, ref S[340]), 8d, 30d, J.Get(p_194, N.arc, ref S[341])));
_ = (size_198 = J.Get(p_194, N.tube, ref S[342]));
_ = (amp_197 = 0.1d);
} else if (J.Eq(T_195, (Val)("BoxGeometry"))) { return geo_192;
}




if (!J.Eq(g_196, geo_192)) { _ = J.M(geo_192, N.computeBoundingBox, ref S[343]);
_ = J.M(g_196, N.computeBoundingBox, ref S[344]);
Val a_207 = J.Get(geo_192, N.boundingBox, ref S[345]);
Val b_208 = J.Get(g_196, N.boundingBox, ref S[346]);
_ = J.M(g_196, N.scale, ref S[347], 1d, ((J.Yn(J.Get(a_207, N.max, ref S[348]), ref S[349]) - J.Yn(J.Get(a_207, N.min, ref S[350]), ref S[351])) / (J.Yn(J.Get(b_208, N.max, ref S[352]), ref S[353]) - J.Yn(J.Get(b_208, N.min, ref S[354]), ref S[355]))), 1d);
_ = J.M(geo_192, N.dispose, ref S[356]);
}
Val q_199 = J.Get(J.Get(g_196, N.attributes, ref S[357]), N.position, ref S[358]);
double o_200 = (H3_18(J.N(size_198), J.N((J.T(out Val t51, J.Get(p_194, N.height, ref S[359])) ? t51 : (Val)(1d))), 1d) * 50d);
if (J.T(amp_197)) { { double i_209 = 0d;
for (; (i_209 < J.N(J.Get(q_199, N.count, ref S[361]))); i_209++) { { double x_210 = J.N(J.M(q_199, N.getX, ref S[362], i_209));
double y_211 = J.N(J.M(q_199, N.getY, ref S[363], i_209));
double z_212 = J.N(J.M(q_199, N.getZ, ref S[364], i_209));
double f_213 = (1.7d / J.N(size_198));
double n_214 = (noise_20((Val)(((x_210 * f_213) + o_200)), (Val)(((y_211 * f_213) * 0.7d)), (z_212 * f_213)) + (0.5d * noise_20((Val)(((x_210 * f_213) * 2.4d)), (Val)((((y_211 * f_213) * 2.4d) + o_200)), ((z_212 * f_213) * 2.4d))));
double l_215 = (J.T(out double t52, Lib.Hypot(x_210, z_212)) ? t52 : 1d);
_ = J.M(q_199, N.setXYZ, ref S[365], i_209, (x_210 + ((((x_210 / l_215) * n_214) * amp_197) * J.N(size_198))), (y_211 + (J.T(leaf_193) ? (((n_214 * amp_197) * J.N(size_198)) * 0.7d) : 0d)), (z_212 + ((((z_212 / l_215) * n_214) * amp_197) * J.N(size_198))));
} } }
}
_ = J.M(g_196, N.computeVertexNormals, ref S[366]);
Val N_201 = J.Get(J.Get(g_196, N.attributes, ref S[367]), N.normal, ref S[368]);
Val w_202 = (J.Eq(T_195, (Val)("TorusGeometry")) ? (Val)(0d) : (J.T(out Val t53, J.Get(J.Get(g_196, N.parameters, ref S[369]), N.radialSegments, ref S[370])) ? t53 : J.Get(J.Get(g_196, N.parameters, ref S[371]), N.widthSegments, ref S[372])));
if (J.T(w_202)) { { Val i_216 = (Val)(0d);
for (; (J.Lt(J.Add(i_216, w_202), J.Get(N_201, N.count, ref S[374])) && (J.N(i_216) < (J.N(J.Add(w_202, (Val)(1d))) * J.N(J.Add((J.T(out Val t55, J.Get(J.Get(g_196, N.parameters, ref S[377]), N.heightSegments, ref S[378])) ? t55 : (Val)(1d)), (Val)(1d)))))); _ = (i_216 = J.Add(i_216, J.Add(w_202, (Val)(1d))))) { { double x_217 = (J.N(J.M(N_201, N.getX, ref S[379], i_216)) + J.N(J.M(N_201, N.getX, ref S[380], J.Add(i_216, w_202))));
double y_218 = (J.N(J.M(N_201, N.getY, ref S[381], i_216)) + J.N(J.M(N_201, N.getY, ref S[382], J.Add(i_216, w_202))));
double z_219 = (J.N(J.M(N_201, N.getZ, ref S[383], i_216)) + J.N(J.M(N_201, N.getZ, ref S[384], J.Add(i_216, w_202))));
double l_220 = (J.T(out double t56, Lib.Hypot(x_217, y_218, z_219)) ? t56 : 1d);
_ = J.M(N_201, N.setXYZ, ref S[385], i_216, (x_217 / l_220), (y_218 / l_220), (z_219 / l_220));
_ = J.M(N_201, N.setXYZ, ref S[386], J.Add(i_216, w_202), (x_217 / l_220), (y_218 / l_220), (z_219 / l_220));
} } }
}
return g_196;
}
public static Val crystal_23(double r_221, double h_222, double tip_223) { Val g_224 = Three.mergeGeometries(J.A(J.M((Val)new Three.CylinderGeometry(r_221, (r_221 * 0.8d), h_222, 6d), N.toNonIndexed, ref S[387]), J.M(J.M((Val)new Three.ConeGeometry(r_221, tip_223, 6d), N.translate, ref S[388], 0d, ((h_222 / 2d) + (tip_223 / 2d)), 0d), N.toNonIndexed, ref S[389])));
_ = J.M(g_224, N.computeVertexNormals, ref S[390]);
_ = J.M(g_224, N.setIndex, ref S[391], (Val)J.A0().AddAll(J.M(Lib.Array(J.Get(J.Get(J.Get(g_224, N.attributes, ref S[392]), N.position, ref S[393]), N.count, ref S[394])), N.keys, ref S[395])));
return g_224;
}
public static Val butte_24(double r_225, double h_226, double seed_227) { Val g_228 = (Val)new Three.CylinderGeometry(1d, 1d, h_226, 30d, 16d);
Val p_229 = J.Get(J.Get(g_228, N.attributes, ref S[396]), N.position, ref S[397]);
{ double i_230 = 0d;
for (; (i_230 < J.N(J.Get(p_229, N.count, ref S[399]))); i_230++) { { double x_231 = J.N(J.M(p_229, N.getX, ref S[400], i_230));
double y_232 = J.N(J.M(p_229, N.getY, ref S[401], i_230));
double z_233 = J.N(J.M(p_229, N.getZ, ref S[402], i_230));
double t_234 = ((y_232 / h_226) + 0.5d);
double l_235 = Lib.Hypot(x_231, z_233);
if ((l_235 < 0.01d)) { continue;
}
double c_236 = (x_231 / l_235);
double s_237 = (z_233 / l_235);
double b_238 = ((t_234 * 4d) + (0.7d * noise_20((Val)(((c_236 * 1.5d) + seed_227)), (Val)((s_237 * 1.5d)), 1d)));
double n_239 = Math.Floor(b_238);
double f_240 = ease_19(Lib.Min(1d, Lib.Max(0d, (((b_238 - n_239) - 0.7d) / 0.3d))));
double w_241 = ((1.25d - (0.17d * (n_239 + f_240))) + (0.5d * Lib.Max(0d, (0.3d - t_234))));
double k_242 = ((r_225 * w_241) * ((1d + (0.17d * noise_20((Val)(((c_236 * 1.7d) + seed_227)), (Val)((s_237 * 1.7d)), n_239))) + (0.08d * noise_20((Val)((c_236 * 6d)), (Val)(((s_237 * 6d) + seed_227)), (t_234 * 3d)))));
_ = J.M(p_229, N.setXYZ, ref S[403], i_230, (c_236 * k_242), (y_232 + ((t_234 > 0.99d) ? ((h_226 * 0.03d) * noise_20((Val)((c_236 * 2d)), (Val)((s_237 * 2d)), seed_227)) : 0d)), (s_237 * k_242));
} } }
_ = J.M(g_228, N.computeVertexNormals, ref S[404]);
return g_228;
}
public static Val shape_25(Val wid_243, Val parts_244, double x_245, double y_246, double z_247, double sc_248, Val R_249) { Val put_250 = default(Val);
Val stands_251 = default(Val);
double shade_252 = default(double);
put_250 = J.FN((_27, v27) => { Val geo_257 = J.Arg(v27, 0);
Val px_258 = J.Arg(v27, 1);
Val py_259 = J.Arg(v27, 2);
Val pz_260 = J.Arg(v27, 3);
Val rx_261 = J.Def(J.Arg(v27, 4)) ? J.Arg(v27, 4) : (Val)(0d);
Val rz_262 = J.Def(J.Arg(v27, 5)) ? J.Arg(v27, 5) : (Val)(0d);
Val ry_263 = J.Def(J.Arg(v27, 6)) ? J.Arg(v27, 6) : (Val)(0d);
_ = J.M(geo_257, N.rotateX, ref S[405], rx_261);
_ = J.M(geo_257, N.rotateZ, ref S[406], rz_262);
_ = J.M(geo_257, N.rotateY, ref S[407], ry_263);
_ = J.M(geo_257, N.translate, ref S[408], px_258, py_259, pz_260);
Val p_264 = J.Get(J.Get(geo_257, N.attributes, ref S[409]), N.position, ref S[410]);
Val a_265 = Lib.New_Float32Array((J.N(J.Get(p_264, N.count, ref S[411])) * 2d));
_ = J.M(geo_257, N.computeBoundingBox, ref S[412]);
double feet_266 = (J.T(stands_251) ? Lib.Max(12d, (-J.Yn(J.Get(J.Get(geo_257, N.boundingBox, ref S[413]), N.min, ref S[414]), ref S[415]))) : (sc_248 * 1.6d));
{ double i_267 = 0d;
for (; (i_267 < J.N(J.Get(p_264, N.count, ref S[417]))); i_267++) { { _ = J.SetK(a_265, (i_267 * 2d), (J.T(stands_251) ? (1.15d - ((J.N(J.M(p_264, N.getY, ref S[418], i_267)) + feet_266) / feet_266)) : ((-J.N(J.M(p_264, N.getY, ref S[419], i_267))) / feet_266)));
_ = J.SetK(a_265, ((i_267 * 2d) + 1d), shade_252);
} } }
_ = J.M(geo_257, N.setAttribute, ref S[420], "aFar", (Val)new Three.BufferAttribute(a_265, 2d));
_ = J.M(geo_257, N.deleteAttribute, ref S[421], "uv");
_ = J.M(geo_257, N.translate, ref S[422], x_245, y_246, z_247);
_ = J.M(parts_244, N.push, ref S[423], geo_257);
return default(Val);
});
stands_251 = J.M(J.A("cap", "prism", "rime", "cinder", "dune", "tide", "bub", "echo"), N.includes, ref S[424], wid_243);
shade_252 = 1d;
Val add_253(Val[] v28) { Val geo_268 = J.Arg(v28, 0);
Val at_269 = J.Rest(v28, 1);
Val p_270 = J.Get(geo_268, N.parameters, ref S[425]);
if (((J.Eq(J.Get(geo_268, N.type, ref S[426]), (Val)("CylinderGeometry")) && (J.N(J.Get(p_270, N.radiusTop, ref S[429])) > (J.N(J.Get(p_270, N.radiusBottom, ref S[430])) * 1.8d))) && (J.N(J.Get(p_270, N.radiusTop, ref S[432])) > (sc_248 * 0.5d)))) { _ = J.M(geo_268, N.dispose, ref S[433]);
_ = (shade_252 = 0.92d);
_ = J.C(put_250, rock_21((J.N(J.Get(p_270, N.radiusTop, ref S[434])) * 1.12d), (Val)((sc_248 * 0.1d)), (Val)((sc_248 * 1.25d)), (Val)((J.N(J.C(R_249)) * 90d))), J.At(at_269, 0d), J.Add(J.At(at_269, 1d), (Val)((J.N(J.Get(p_270, N.height, ref S[435])) / 2d))), J.At(at_269, 2d));
_ = (shade_252 = 1d);
return default(Val);
}
_ = J.CSN(put_250, default(Val), J.A0().Add(worn_22(geo_268, default(Val))).AddAll(at_269));
return default(Val);
}
Val crown_254(double r_271, double px_272, double py_273, double pz_274) { _ = (shade_252 = 0.84d);
_ = J.C(put_250, worn_22((Val)new Three.SphereGeometry(r_271, 8d, 6d), (Val)(true)), px_272, py_273, pz_274);
_ = (shade_252 = 1d);
return default(Val);
}
Val pine_255(double r_275, double h_276, double px_277, double py_278, double pz_279) { _ = (shade_252 = 0.84d);
{ double j_280 = 0d;
for (; (j_280 < 3d); j_280++) { { _ = J.C(put_250, worn_22((Val)new Three.ConeGeometry((r_275 * (1d - (j_280 * 0.24d))), (h_276 * 0.5d), 8d), default(Val)), px_277, (py_278 + (h_276 * (0.25d + (j_280 * 0.24d)))), pz_279);
} } }
_ = (shade_252 = 1d);
return default(Val);
}
Val isle_256(double trees_281) { double sd_282 = (J.N(J.C(R_249)) * 90d);
_ = J.C(put_250, rock_21(sc_248, (Val)((sc_248 * 0.2d)), (Val)((sc_248 * (1d + (J.N(J.C(R_249)) * 0.7d)))), (Val)(sd_282)), 0d, 0d, 0d);
if ((J.N(J.C(R_249)) < 0.6d)) { double a_283 = (J.N(J.C(R_249)) * 6.283d);
double r_284 = (sc_248 * (0.16d + (J.N(J.C(R_249)) * 0.14d)));
_ = J.C(put_250, rock_21(r_284, (Val)((r_284 * 0.3d)), (Val)((r_284 * 1.6d)), (Val)((sd_282 + 5d))), ((Lib.Cos(a_283) * sc_248) * 1.45d), ((sc_248 * (J.N(J.C(R_249)) - 0.6d)) * 0.7d), ((Lib.Sin(a_283) * sc_248) * 1.45d));
}
if ((J.T(trees_281) && (J.N(J.C(R_249)) < 0.6d))) { double h_285 = (sc_248 * (0.35d + (J.N(J.C(R_249)) * 0.35d)));
double a_286 = (J.N(J.C(R_249)) * 6.283d);
_ = (shade_252 = 0.94d);
_ = J.C(put_250, worn_22((Val)new Three.CylinderGeometry((sc_248 * 0.13d), (sc_248 * 0.3d), h_285, 8d), default(Val)), ((Lib.Cos(a_286) * sc_248) * 0.4d), ((sc_248 * 0.05d) + (h_285 / 2d)), ((Lib.Sin(a_286) * sc_248) * 0.4d));
_ = (shade_252 = 1d);
}
{ double k_287 = 0d;
for (; (k_287 < (trees_281 * 3d)); k_287++) { { double a_288 = (J.N(J.C(R_249)) * 6.283d);
double d_289 = ((J.N(J.C(R_249)) * sc_248) * 0.75d);
double h_290 = (sc_248 * (0.24d + (J.N(J.C(R_249)) * 0.24d)));
double px_291 = (Lib.Cos(a_288) * d_289);
double pz_292 = (Lib.Sin(a_288) * d_289);
double py_293 = ((sc_248 * 0.13d) * (1d - Math.Pow((d_289 / sc_248), 2d)));
if ((J.N(J.C(R_249)) < 0.45d)) { _ = pine_255((sc_248 * 0.1d), h_290, px_291, py_293, pz_292);
} else { _ = crown_254((sc_248 * (0.09d + (J.N(J.C(R_249)) * 0.07d))), px_291, (py_293 + (h_290 * 0.4d)), pz_292);
}
} } }
return default(Val);
}
if (J.Eq(wid_243, (Val)("cap"))) { double h_294 = (sc_248 * (1d + (J.N(J.C(R_249)) * 1.4d)));
{ Arr t57 = J.It(((J.N(J.C(R_249)) < 0.65d) ? J.A(J.A(0d, 1d, 1d), J.A(0.75d, 0.55d, 0.6d)) : J.A(J.A(0d, 1d, 1d)))); for (int it57 = 0; it57 < t57.n; it57++) { Val x1_295 = J.At(t57.a[it57], 0d);
Val k_296 = J.At(t57.a[it57], 1d);
Val q_297 = J.At(t57.a[it57], 2d);
{ _ = add_253(new Val[] { (Val)new Three.CylinderGeometry(((sc_248 * 0.13d) * J.N(q_297)), ((sc_248 * 0.24d) * J.N(q_297)), ((h_294 * J.N(k_296)) + 60d), 9d), (sc_248 * J.N(x1_295)), (((h_294 * J.N(k_296)) - 60d) / 2d), ((sc_248 * J.N(x1_295)) * 0.4d) });
_ = (shade_252 = 0.9d);
Val g_298 = (Val)new Three.SphereGeometry(((sc_248 * 0.66d) * J.N(q_297)), 24d, 12d, 0d, 6.2832d, 0d, 1.75d);
Val p_299 = J.Get(J.Get(g_298, N.attributes, ref S[436]), N.position, ref S[437]);
{ double i_300 = 0d;
for (; (i_300 < J.N(J.Get(p_299, N.count, ref S[439]))); i_300++) { { if ((J.N(J.M(p_299, N.getY, ref S[441], i_300)) < 0d)) { _ = J.M(p_299, N.setY, ref S[442], i_300, (J.N(J.M(p_299, N.getY, ref S[443], i_300)) * 1.4d));
}
} } }
_ = J.M(g_298, N.scale, ref S[444], 1d, 0.62d, 1d);
_ = J.M(g_298, N.computeVertexNormals, ref S[445]);
_ = J.C(put_250, g_298, (sc_248 * J.N(x1_295)), ((h_294 * J.N(k_296)) - (sc_248 * 0.05d)), ((sc_248 * J.N(x1_295)) * 0.4d));
_ = (shade_252 = 1d);
} } }
} else if (J.Eq(wid_243, (Val)("prism"))) { double n_301 = (4d + Math.Floor((J.N(J.C(R_249)) * 3d)));
{ double k_302 = 0d;
for (; (k_302 < n_301); k_302++) { { bool main_303 = (k_302 == 0d);
double h_304 = (sc_248 * J.N((main_303 ? J.Add((Val)(2d), J.C(R_249)) : (Val)((0.7d + (J.N(J.C(R_249)) * 0.9d))))));
double r_305 = (sc_248 * (main_303 ? 0.17d : (0.07d + (J.N(J.C(R_249)) * 0.07d))));
Val a_306 = J.Add((Val)((k_302 * 2.4d)), J.C(R_249));
double d_307 = (main_303 ? 0d : (sc_248 * (0.2d + (J.N(J.C(R_249)) * 0.2d))));
_ = (shade_252 = (0.9d + (J.N(J.C(R_249)) * 0.2d)));
_ = J.C(put_250, crystal_23(r_305, h_304, (r_305 * 2.2d)), (Lib.Cos(J.N(a_306)) * d_307), ((h_304 / 2d) - 30d), (Lib.Sin(J.N(a_306)) * d_307), (main_303 ? 0d : (Lib.Sin(J.N(a_306)) * 0.35d)), (main_303 ? 0.08d : ((-Lib.Cos(J.N(a_306))) * 0.35d)));
} } }
_ = (shade_252 = 1d);
} else if (J.Eq(wid_243, (Val)("roll"))) { double h_308 = (sc_248 * (0.9d + (J.N(J.C(R_249)) * 0.8d)));
_ = add_253(new Val[] { (Val)new Three.ConeGeometry((sc_248 * 0.9d), h_308, 8d), 0d, ((h_308 / 2d) - (sc_248 * 0.1d)), 0d });
{ double k_309 = 0d;
for (; (k_309 < 2d); k_309++) { { _ = add_253(new Val[] { (Val)new Three.DodecahedronGeometry((sc_248 * (0.12d + (J.N(J.C(R_249)) * 0.1d))), 0d), (((J.N(J.C(R_249)) - 0.5d) * sc_248) * 1.4d), (sc_248 * 0.1d), (((J.N(J.C(R_249)) - 0.5d) * sc_248) * 1.4d) });
} } }
_ = isle_256(1d);
} else if (J.Eq(wid_243, (Val)("wool"))) { { double j_310 = 0d;
for (; (j_310 < 3d); j_310++) { { double r_311 = (sc_248 * (0.5d + (J.N(J.C(R_249)) * 0.4d)));
_ = add_253(new Val[] { J.M((Val)new Three.SphereGeometry(r_311, 9d, 6d, 0d, (Math.PI * 2d), 0d, (Math.PI / 2d)), N.scale, ref S[446], 1d, 0.45d, 1d), (((J.N(J.C(R_249)) - 0.5d) * sc_248) * 1.4d), ((-r_311) * 0.1d), (((J.N(J.C(R_249)) - 0.5d) * sc_248) * 0.6d) });
} } }
_ = add_253(new Val[] { (Val)new Three.CylinderGeometry((sc_248 * 1.1d), (sc_248 * 0.2d), ((sc_248 * 1.2d) + 40d), 9d), 0d, (((-sc_248) * 0.6d) - 20d), 0d });
} else if (J.Eq(wid_243, (Val)("gliss"))) { _ = add_253(new Val[] { (Val)new Three.CylinderGeometry((sc_248 * 0.9d), (sc_248 * 0.95d), (sc_248 * 0.08d), 14d), 0d, (sc_248 * 0.04d), 0d });
_ = add_253(new Val[] { (Val)new Three.ConeGeometry((sc_248 * 0.08d), (sc_248 * 0.6d), 6d), (sc_248 * 0.3d), (sc_248 * 0.3d), ((-sc_248) * 0.1d) });
{ double k_312 = 0d;
for (; (k_312 < 5d); k_312++) { { double b_313 = (sc_248 * (0.08d + (J.N(J.C(R_249)) * 0.06d)));
_ = add_253(new Val[] { (Val)new Three.BoxGeometry(b_313, b_313, b_313), (((J.N(J.C(R_249)) - 0.5d) * sc_248) * 1.2d), ((b_313 / 2d) + (sc_248 * 0.08d)), (((J.N(J.C(R_249)) - 0.5d) * sc_248) * 0.8d) });
} } }
_ = add_253(new Val[] { (Val)new Three.CylinderGeometry((sc_248 * 1d), (sc_248 * 0.3d), ((sc_248 * 1.1d) + 40d), 8d), 0d, (((-sc_248) * 0.55d) - 20d), 0d });
} else if (J.Eq(wid_243, (Val)("mum"))) { _ = add_253(new Val[] { (Val)new Three.CylinderGeometry((sc_248 * 0.35d), (sc_248 * 0.38d), (sc_248 * 0.4d), 12d), (sc_248 * 0.3d), (sc_248 * 0.2d), 0d });
{ double k_314 = 0d;
for (; (k_314 < 4d); k_314++) { { double h_315 = (sc_248 * (0.4d + (J.N(J.C(R_249)) * 0.3d)));
_ = add_253(new Val[] { (Val)new Three.CylinderGeometry((sc_248 * 0.015d), (sc_248 * 0.02d), h_315, 4d), (((J.N(J.C(R_249)) - 0.5d) * sc_248) * 1.4d), (h_315 / 2d), (((J.N(J.C(R_249)) - 0.5d) * sc_248) * 0.8d) });
} } }
_ = add_253(new Val[] { (Val)new Three.ConeGeometry((sc_248 * 0.09d), (sc_248 * 0.55d), 5d), ((-sc_248) * 0.45d), (sc_248 * 0.27d), (sc_248 * 0.2d) });
_ = add_253(new Val[] { (Val)new Three.CylinderGeometry((sc_248 * 1d), (sc_248 * 0.3d), ((sc_248 * 1.1d) + 40d), 8d), 0d, (((-sc_248) * 0.55d) - 20d), 0d });
} else if (J.Eq(wid_243, (Val)("span"))) { { double k_316 = 0d;
for (; (k_316 < 3d); k_316++) { { double h_317 = (sc_248 * (0.5d + (J.N(J.C(R_249)) * 0.6d)));
double x_318 = (((J.N(J.C(R_249)) - 0.5d) * sc_248) * 1.4d);
double z_319 = (((J.N(J.C(R_249)) - 0.5d) * sc_248) * 0.8d);
_ = add_253(new Val[] { (Val)new Three.CylinderGeometry((sc_248 * 0.12d), (sc_248 * 0.2d), h_317, 6d), x_318, (h_317 / 2d), z_319 });
_ = add_253(new Val[] { (Val)new Three.BoxGeometry((sc_248 * 0.03d), (sc_248 * 0.03d), (sc_248 * 1.2d)), x_318, (h_317 + (sc_248 * 0.08d)), z_319 });
} } }
_ = add_253(new Val[] { (Val)new Three.CylinderGeometry((sc_248 * 1d), (sc_248 * 0.3d), ((sc_248 * 1.1d) + 40d), 8d), 0d, (((-sc_248) * 0.55d) - 20d), 0d });
} else if (J.Eq(wid_243, (Val)("sway"))) { { double k_320 = 0d;
for (; (k_320 < 4d); k_320++) { { double h_321 = (sc_248 * (0.8d + (J.N(J.C(R_249)) * 0.5d)));
double r_322 = (sc_248 * (0.05d + (J.N(J.C(R_249)) * 0.03d)));
double x_323 = (((J.N(J.C(R_249)) - 0.5d) * sc_248) * 1.3d);
double z_324 = (((J.N(J.C(R_249)) - 0.5d) * sc_248) * 0.8d);
_ = add_253(new Val[] { (Val)new Three.CylinderGeometry((r_322 * 0.6d), r_322, h_321, 8d), x_323, (h_321 / 2d), z_324 });
double cr_325 = (sc_248 * (0.2d + (J.N(J.C(R_249)) * 0.08d)));
_ = crown_254(cr_325, x_323, h_321, z_324);
_ = crown_254((cr_325 * 0.7d), (x_323 + (cr_325 * 0.8d)), (h_321 - (cr_325 * 0.3d)), z_324);
_ = crown_254((cr_325 * 0.7d), (x_323 - (cr_325 * 0.7d)), (h_321 - (cr_325 * 0.2d)), (z_324 + (cr_325 * 0.4d)));
} } }
_ = add_253(new Val[] { (Val)new Three.CylinderGeometry((sc_248 * 1d), (sc_248 * 0.25d), ((sc_248 * 1.1d) + 40d), 9d), 0d, (((-sc_248) * 0.55d) - 20d), 0d });
} else if (J.Eq(wid_243, (Val)("slip"))) { { double k_326 = 0d;
for (; (k_326 < 3d); k_326++) { { double h_327 = (sc_248 * (0.35d + (J.N(J.C(R_249)) * 0.3d)));
double r_328 = (sc_248 * (0.16d + (J.N(J.C(R_249)) * 0.08d)));
double x_329 = (((J.N(J.C(R_249)) - 0.5d) * sc_248) * 1.2d);
double z_330 = (((J.N(J.C(R_249)) - 0.5d) * sc_248) * 0.8d);
_ = add_253(new Val[] { (Val)new Three.CylinderGeometry((r_328 * 0.35d), r_328, h_327, 10d), x_329, (h_327 / 2d), z_330 });
_ = add_253(new Val[] { (Val)new Three.CylinderGeometry((r_328 * 0.22d), (r_328 * 0.3d), (h_327 * 0.5d), 8d), x_329, (h_327 * 1.2d), z_330 });
} } }
_ = add_253(new Val[] { (Val)new Three.CylinderGeometry((sc_248 * 1d), (sc_248 * 0.25d), ((sc_248 * 1.1d) + 40d), 9d), 0d, (((-sc_248) * 0.55d) - 20d), 0d });
} else if (J.Eq(wid_243, (Val)("lode"))) { { double k_331 = 0d;
for (; (k_331 < 4d); k_331++) { { double h_332 = (sc_248 * (0.5d + (J.N(J.C(R_249)) * 0.7d)));
double w_333 = (sc_248 * (0.12d + (J.N(J.C(R_249)) * 0.08d)));
_ = add_253(new Val[] { (Val)new Three.BoxGeometry(w_333, h_332, (w_333 * 0.7d)), (((J.N(J.C(R_249)) - 0.5d) * sc_248) * 1.3d), ((h_332 / 2d) - (sc_248 * 0.05d)), (((J.N(J.C(R_249)) - 0.5d) * sc_248) * 0.8d), 0d, ((J.N(J.C(R_249)) - 0.5d) * 0.25d), (J.N(J.C(R_249)) * 3d) });
} } }
_ = add_253(new Val[] { (Val)new Three.CylinderGeometry((sc_248 * 1d), (sc_248 * 0.2d), ((sc_248 * 1.1d) + 40d), 9d), 0d, (((-sc_248) * 0.55d) - 20d), 0d });
} else if (J.Eq(wid_243, (Val)("trun"))) { double h1_334 = (sc_248 * (0.5d + (J.N(J.C(R_249)) * 0.3d)));
_ = isle_256(1d);
_ = add_253(new Val[] { (Val)new Three.CylinderGeometry((sc_248 * 0.3d), (sc_248 * 0.55d), h1_334, 7d), ((-sc_248) * 0.15d), (h1_334 / 2d), 0d });
{ double k_335 = 0d;
for (; (k_335 < 2d); k_335++) { { double w_336 = (sc_248 * (0.6d + (J.N(J.C(R_249)) * 0.4d)));
_ = add_253(new Val[] { (Val)new Three.BoxGeometry(w_336, (sc_248 * 0.06d), (sc_248 * 0.08d)), (((J.N(J.C(R_249)) - 0.5d) * sc_248) * 0.6d), (h1_334 * (0.3d + (J.N(J.C(R_249)) * 0.4d))), (((J.N(J.C(R_249)) - 0.5d) * sc_248) * 0.6d), 0d, (J.N(J.C(R_249)) * 3d) });
} } }
} else if (J.Eq(wid_243, (Val)("weir"))) { double h1_337 = (sc_248 * (0.5d + (J.N(J.C(R_249)) * 0.4d)));
_ = add_253(new Val[] { (Val)new Three.CylinderGeometry((sc_248 * 0.9d), sc_248, h1_337, 9d), 0d, (h1_337 / 2d), 0d });
_ = add_253(new Val[] { (Val)new Three.CylinderGeometry((sc_248 * 0.5d), (sc_248 * 0.6d), (h1_337 * 0.8d), 9d), (((J.N(J.C(R_249)) - 0.5d) * sc_248) * 0.3d), (h1_337 * 1.4d), (((J.N(J.C(R_249)) - 0.5d) * sc_248) * 0.3d) });
_ = add_253(new Val[] { (Val)new Three.CylinderGeometry((sc_248 * 0.95d), (sc_248 * 0.2d), ((sc_248 * 1.2d) + 40d), 9d), 0d, (((-sc_248) * 0.6d) - 20d), 0d });
} else if (J.Eq(wid_243, (Val)("tind"))) { _ = isle_256(0d);
{ double k_338 = 0d;
for (; (k_338 < 4d); k_338++) { { double a_339 = (J.N(J.C(R_249)) * 6.283d);
double d_340 = ((sc_248 * J.N(J.C(R_249))) * 0.5d);
_ = add_253(new Val[] { (Val)new Three.ConeGeometry((sc_248 * (0.08d + (J.N(J.C(R_249)) * 0.06d))), (sc_248 * (0.2d + (J.N(J.C(R_249)) * 0.25d))), 5d), (Lib.Cos(a_339) * d_340), (sc_248 * 0.3d), (Lib.Sin(a_339) * d_340) });
} } }
} else if (J.Eq(wid_243, (Val)("year"))) { _ = isle_256(0d);
{ double k_341 = 0d;
for (; (k_341 < 5d); k_341++) { { double a_342 = (J.N(J.C(R_249)) * 6.283d);
double d_343 = ((sc_248 * J.N(J.C(R_249))) * 0.6d);
double h_344 = (sc_248 * (0.25d + (J.N(J.C(R_249)) * 0.3d)));
_ = add_253(new Val[] { (Val)new Three.CylinderGeometry((sc_248 * 0.03d), (sc_248 * 0.05d), h_344, 5d), (Lib.Cos(a_342) * d_343), ((sc_248 * 0.18d) + (h_344 / 2d)), (Lib.Sin(a_342) * d_343) });
_ = crown_254((sc_248 * (0.12d + (J.N(J.C(R_249)) * 0.07d))), (Lib.Cos(a_342) * d_343), ((sc_248 * 0.18d) + h_344), (Lib.Sin(a_342) * d_343));
} } }
} else if (J.Eq(wid_243, (Val)("ring"))) { _ = isle_256(1d);
{ double k_345 = 0d;
for (; (k_345 < 3d); k_345++) { { double a_346 = (J.N(J.C(R_249)) * 6.283d);
double d_347 = (sc_248 * (0.1d + (J.N(J.C(R_249)) * 0.5d)));
double h_348 = (sc_248 * (0.3d + (J.N(J.C(R_249)) * 0.4d)));
_ = add_253(new Val[] { (Val)new Three.BoxGeometry((sc_248 * 0.12d), h_348, (sc_248 * 0.08d)), (Lib.Cos(a_346) * d_347), ((sc_248 * 0.18d) + (h_348 / 2d)), (Lib.Sin(a_346) * d_347) });
} } }
if ((J.N(J.C(R_249)) < 0.7d)) { _ = add_253(new Val[] { (Val)new Three.TorusGeometry((sc_248 * 0.32d), (sc_248 * 0.07d), 5d, 14d), (((J.N(J.C(R_249)) - 0.5d) * sc_248) * 0.6d), (sc_248 * 0.5d), (((J.N(J.C(R_249)) - 0.5d) * sc_248) * 0.6d), 0d, 0d, (J.N(J.C(R_249)) * 3d) });
}
} else if (J.Eq(wid_243, (Val)("tee"))) { _ = isle_256(1d);
if ((J.N(J.C(R_249)) < 0.6d)) { double h_349 = (sc_248 * (0.8d + (J.N(J.C(R_249)) * 0.5d)));
double a_350 = (J.N(J.C(R_249)) * 6.283d);
_ = add_253(new Val[] { (Val)new Three.CylinderGeometry((sc_248 * 0.07d), (sc_248 * 0.12d), h_349, 6d), (sc_248 * 0.2d), ((sc_248 * 0.18d) + (h_349 / 2d)), 0d });
{ double k_351 = 0d;
for (; (k_351 < 2d); k_351++) { { _ = add_253(new Val[] { (Val)new Three.BoxGeometry((sc_248 * 0.06d), (h_349 * 0.9d), (sc_248 * 0.02d)), (sc_248 * 0.2d), ((sc_248 * 0.18d) + (h_349 * 0.92d)), (sc_248 * 0.1d), 0d, (((k_351 * Math.PI) / 2d) + a_350), 0d });
} } }
}
} else if ((J.Eq(wid_243, (Val)("tide")) || J.Eq(wid_243, (Val)("bub")))) { double h_352 = ((sc_248 * (1d + (J.N(J.C(R_249)) * 1.1d))) + 60d);
double w_353 = (sc_248 * (0.22d + (J.N(J.C(R_249)) * 0.16d)));
_ = J.C(put_250, butte_24(w_353, h_352, (J.N(J.C(R_249)) * 90d)), 0d, ((h_352 / 2d) - 70d), 0d);
if ((J.N(J.C(R_249)) < 0.7d)) { _ = J.C(put_250, butte_24((w_353 * 0.4d), (h_352 * 0.72d), (J.N(J.C(R_249)) * 90d)), (w_353 * 2.1d), ((h_352 * 0.36d) - 70d), (w_353 * 0.6d));
}
if ((J.N(J.C(R_249)) < 0.4d)) { _ = add_253(new Val[] { (Val)new Three.TorusGeometry((sc_248 * 0.5d), (sc_248 * 0.13d), 6d, 14d, (Math.PI * 0.95d)), (sc_248 * 0.55d), ((h_352 - 74d) - (sc_248 * 0.55d)), 0d });
}
} else if (J.Eq(wid_243, (Val)("rime"))) { { double k_354 = 0d;
for (; (k_354 < 3d); k_354++) { { double h_355 = (sc_248 * (1.2d + (J.N(J.C(R_249)) * 1.6d)));
_ = add_253(new Val[] { (Val)new Three.ConeGeometry((sc_248 * (0.4d + (J.N(J.C(R_249)) * 0.3d))), h_355, 7d), ((J.N(J.C(R_249)) - 0.5d) * sc_248), ((h_355 / 2d) - 25d), ((J.N(J.C(R_249)) - 0.5d) * sc_248) });
} } }
} else if (J.Eq(wid_243, (Val)("cinder"))) { double h_356 = (sc_248 * (0.9d + (J.N(J.C(R_249)) * 0.8d)));
_ = add_253(new Val[] { (Val)new Three.CylinderGeometry((sc_248 * 0.18d), (sc_248 * 0.9d), h_356, 9d), 0d, ((h_356 / 2d) - 30d), 0d });
} else if (J.Eq(wid_243, (Val)("dune"))) { double h_357 = (sc_248 * (0.6d + (J.N(J.C(R_249)) * 0.7d)));
double w_358 = (sc_248 * (0.5d + (J.N(J.C(R_249)) * 0.4d)));
_ = J.C(put_250, butte_24(w_358, (h_357 + 45d), (J.N(J.C(R_249)) * 90d)), 0d, ((h_357 - 45d) / 2d), 0d);
if ((J.N(J.C(R_249)) < 0.7d)) { _ = J.C(put_250, butte_24((sc_248 * 0.15d), ((h_357 * 0.8d) + 45d), (J.N(J.C(R_249)) * 90d)), (w_358 * 1.9d), (((h_357 * 0.8d) - 45d) / 2d), 0d);
}
} else if (J.Eq(wid_243, (Val)("clock"))) { if ((J.N(J.C(R_249)) < 0.5d)) { Val g_359 = (Val)new Three.TorusGeometry((sc_248 * 0.7d), (sc_248 * 0.1d), 5d, 18d);
_ = add_253(new Val[] { g_359, 0d, (sc_248 * 0.4d), 0d, 0d, 0d, (J.N(J.C(R_249)) * 3d) });
{ double k_360 = 0d;
for (; (k_360 < 8d); k_360++) { { double a_361 = ((k_360 / 8d) * 6.283d);
_ = add_253(new Val[] { (Val)new Three.BoxGeometry((sc_248 * 0.18d), (sc_248 * 0.18d), (sc_248 * 0.12d)), ((Lib.Cos(a_361) * sc_248) * 0.82d), ((sc_248 * 0.4d) + ((Lib.Sin(a_361) * sc_248) * 0.82d)), 0d });
} } }
} else { _ = isle_256(2d);
}
} else if (J.Eq(wid_243, (Val)("storm"))) { double L_362 = (sc_248 * (0.8d + (J.N(J.C(R_249)) * 0.5d)));
{ double k_363 = 0d;
for (; (k_363 < 26d); k_363++) { { double a_364 = (J.N(J.C(R_249)) * 6.283d);
double d_365 = Math.Sqrt(J.N(J.C(R_249)));
double tall_366 = ((Math.Pow((1d - d_365), 0.7d) * sc_248) * 1.05d);
double y_367 = (tall_366 * J.N(J.C(R_249)));
double r_368 = (sc_248 * ((0.13d + (0.17d * (1d - d_365))) + (0.05d * J.N(J.C(R_249)))));
_ = (shade_252 = (0.9d + ((0.12d * y_367) / sc_248)));
Val g_369 = worn_22((Val)new Three.SphereGeometry(r_368, 9d, 6d), (Val)(true));
Val q_370 = J.Get(J.Get(g_369, N.attributes, ref S[447]), N.position, ref S[448]);
{ double i_371 = 0d;
for (; (i_371 < J.N(J.Get(q_370, N.count, ref S[450]))); i_371++) { { if (((J.N(J.M(q_370, N.getY, ref S[452], i_371)) + y_367) < 0d)) { _ = J.M(q_370, N.setY, ref S[453], i_371, ((-y_367) + ((J.N(J.M(q_370, N.getY, ref S[454], i_371)) + y_367) * 0.25d)));
}
} } }
_ = J.M(g_369, N.computeVertexNormals, ref S[455]);
_ = J.C(put_250, g_369, ((Lib.Cos(a_364) * d_365) * L_362), y_367, (((Lib.Sin(a_364) * d_365) * L_362) * 0.7d));
} } }
_ = (shade_252 = 1d);
} else if (J.Eq(wid_243, (Val)("moon"))) { _ = J.C(put_250, rock_21((sc_248 * 0.55d), (Val)((sc_248 * 0.16d)), (Val)((sc_248 * 0.5d)), (Val)((J.N(J.C(R_249)) * 90d))), 0d, 0d, 0d, ((J.N(J.C(R_249)) - 0.5d) * 0.5d), ((J.N(J.C(R_249)) - 0.5d) * 0.5d));
if ((J.N(J.C(R_249)) < 0.6d)) { _ = J.C(put_250, rock_21((sc_248 * 0.2d), (Val)((sc_248 * 0.06d)), (Val)((sc_248 * 0.22d)), (Val)((J.N(J.C(R_249)) * 90d))), (sc_248 * 0.8d), (sc_248 * 0.2d), 0d);
}
} else if (J.Eq(wid_243, (Val)("bloom"))) { _ = isle_256(0d);
{ double k_372 = 0d;
for (; (k_372 < 3d); k_372++) { { double h_373 = (sc_248 * (0.6d + (J.N(J.C(R_249)) * 0.9d)));
double a_374 = (J.N(J.C(R_249)) * 6.283d);
double d_375 = ((J.N(J.C(R_249)) * sc_248) * 0.5d);
_ = add_253(new Val[] { (Val)new Three.CylinderGeometry((sc_248 * 0.03d), (sc_248 * 0.05d), h_373, 5d), (Lib.Cos(a_374) * d_375), ((sc_248 * 0.16d) + (h_373 / 2d)), (Lib.Sin(a_374) * d_375) });
_ = add_253(new Val[] { J.M((Val)new Three.SphereGeometry((sc_248 * 0.2d), 8d, 5d), N.scale, ref S[456], 1d, 0.35d, 1d), (Lib.Cos(a_374) * d_375), ((sc_248 * 0.16d) + h_373), (Lib.Sin(a_374) * d_375) });
} } }
} else if (J.Eq(wid_243, (Val)("echo"))) { double h_376 = (sc_248 * J.N(J.Add((Val)(1.2d), J.C(R_249))));
_ = add_253(new Val[] { (Val)new Three.CylinderGeometry((sc_248 * 0.2d), (sc_248 * 0.26d), (h_376 + 50d), 6d), ((-sc_248) * 0.4d), ((h_376 - 50d) / 2d), 0d });
_ = add_253(new Val[] { (Val)new Three.CylinderGeometry((sc_248 * 0.2d), (sc_248 * 0.26d), (h_376 + 50d), 6d), (sc_248 * 0.4d), ((h_376 - 50d) / 2d), 0d });
_ = add_253(new Val[] { (Val)new Three.BoxGeometry((sc_248 * 1.2d), (sc_248 * 0.18d), (sc_248 * 0.3d)), 0d, h_376, 0d });
} else { _ = isle_256((2d + Math.Floor((J.N(J.C(R_249)) * 3d))));
}
























return default(Val);
}
}
}
