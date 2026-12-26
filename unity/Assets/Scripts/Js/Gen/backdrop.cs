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
public static Val Backdrop_17_ctor(Val self, Val G_34, Val scene_35, Val sky_36, Val sunDir_37) { Val glowTex_41 = default(Val);
_ = (FINE_9 = J.At(J.A(0.45d, 0.65d, 1d), (J.NN(out Val t1, J.Get(G_34, N.quality, ref S[0])) ? J.N(t1) : 1d)));
_ = J.Set(self, N.G, ref S[1], G_34);
_ = J.Set(self, N.sky, ref S[2], sky_36);
_ = J.Set(self, N.t, ref S[3], 0d);
Val h_38 = J.M((Val)new Three.Vector2(J.X(sunDir_37, ref S[4]), J.Z(sunDir_37, ref S[5])), N.normalize, ref S[6]);
_ = J.Set(self, N.azSun, ref S[9], Lib.Atan2(J.Yn(h_38, ref S[7]), J.Xn(h_38, ref S[8])));
_ = J.Set(self, N.dir, ref S[12], (Val)new Three.Vector3((Lib.Cos(J.Gn(self, N.azSun, ref S[10])) * Lib.Cos(ELEV_11)), Lib.Sin(ELEV_11), (Lib.Sin(J.Gn(self, N.azSun, ref S[11])) * Lib.Cos(ELEV_11))));
_ = J.M(J.Get(J.Get(J.Get(J.Get(sky_36, N.material, ref S[13]), N.uniforms, ref S[14]), N.uSun, ref S[15]), N.value, ref S[16]), N.copy, ref S[17], J.Get(self, N.dir, ref S[18]));
Val early_39(Val m_44, double ro_45) { _ = J.Set(m_44, N.renderOrder, ref S[19], ro_45);
_ = J.Set(m_44, N.frustumCulled, ref S[20], false);
_ = J.Set(J.Get(m_44, N.userData, ref S[22]), N.global, ref S[23], true);
_ = J.M(scene_35, N.add, ref S[24], m_44);
return m_44;
}
Val blendOver_40 = J.O(L0, false, Three.CustomBlending, Three.SrcAlphaFactor, Three.OneMinusSrcAlphaFactor, false, false);
_ = J.Set(self, N.corona, ref S[25], early_39((Val)new Three.Mesh((Val)new Three.PlaneGeometry(1d, 1d), (Val)new Three.MeshBasicMaterial(J.O(L1, radial_15(J.A(J.A(0d, "rgba(255,255,255,1)"), J.A(0.25d, "rgba(255,255,255,0.45)"), J.A(0.6d, "rgba(255,255,255,0.12)"), J.A(1d, "rgba(255,255,255,0)"))), false, Three.AdditiveBlending, false, false))), (-9d)));
_ = J.Set(self, N.disc, ref S[26], early_39((Val)new Three.Mesh((Val)new Three.PlaneGeometry(1d, 1d), (Val)new Three.MeshBasicMaterial((Val)J.O0().Put(N.map, radial_15(J.A(J.A(0d, "rgba(255,255,255,1)"), J.A(0.62d, "rgba(235,235,235,1)"), J.A(0.8d, "rgba(200,200,200,1)"), J.A(0.86d, "rgba(255,255,255,0)"), J.A(1d, "rgba(255,255,255,0)")))).Spread(blendOver_40))), (-8d)));
_ = J.Set(self, N.gloam, ref S[27], early_39((Val)new Three.Mesh((Val)new Three.PlaneGeometry(1d, 1d), (Val)new Three.MeshBasicMaterial((Val)J.O0().Put(N.map, radial_15(J.A(J.A(0d, "rgba(255,255,255,1)"), J.A(0.7d, "rgba(255,255,255,0.97)"), J.A(0.92d, "rgba(255,255,255,0.5)"), J.A(1d, "rgba(255,255,255,0)")))).Put(N.color, 2233904d).Spread(blendOver_40))), (-7.9d)));
_ = J.Set(self, N.mapPos, ref S[34], J.F1((_3, id_46) => { if (J.Eq(id_46, (Val)("sun"))) { return (Val)new Three.Vector2(0d, 0d);
}
Val w_47 = J.M(M_voyage.WORLDS_16, N.find, ref S[28], J.F1((_4, x_48) => (Val)(J.Eq(J.Get(x_48, N.id, ref S[29]), id_46))));
return (Val)new Three.Vector2((Lib.Cos(J.N(J.Get(w_47, N.a, ref S[30]))) * J.Gn(w_47, N.r, ref S[31])), (Lib.Sin(J.N(J.Get(w_47, N.a, ref S[32]))) * J.Gn(w_47, N.r, ref S[33])));
}));
glowTex_41 = radial_15(J.A(J.A(0d, "rgba(255,255,255,0.8)"), J.A(0.35d, "rgba(255,255,255,0.25)"), J.A(1d, "rgba(255,255,255,0)")));
_ = J.Set(self, N.planets, ref S[57], J.M(M_voyage.WORLDS_16, N.map, ref S[35], J.F2((_5, w_49, i_50) => { Val g_51 = (Val)new Three.Group();
_ = J.Set(J.Get(g_51, N.userData, ref S[37]), N.global, ref S[38], true);
_ = J.M(scene_35, N.add, ref S[39], g_51);
Val mat_52 = (Val)new Three.MeshLambertMaterial(J.O(L2, J.Get(w_49, N.col, ref S[40]), 0d, false, false));
Val ball_53 = (Val)new Three.Mesh((Val)new Three.SphereGeometry(1d, 24d, 16d), mat_52);
_ = J.Set(ball_53, N.renderOrder, ref S[41], (-7d));
_ = J.Set(ball_53, N.frustumCulled, ref S[42], false);
_ = J.M(g_51, N.add, ref S[43], ball_53);
Val halo_54 = (Val)new Three.Mesh((Val)new Three.PlaneGeometry(1d, 1d), (Val)new Three.MeshBasicMaterial(J.O(L3, glowTex_41, J.Get(w_49, N.col, ref S[44]), false, Three.AdditiveBlending, false, false)));
_ = J.Set(halo_54, N.renderOrder, ref S[45], (-8d));
_ = J.Set(halo_54, N.frustumCulled, ref S[46], false);
_ = J.M(g_51, N.add, ref S[47], halo_54);
Val ring_55 = (Val)new Three.Mesh((Val)new Three.RingGeometry(1.5d, 1.9d, 48d), (Val)new Three.MeshBasicMaterial(J.O(L4, 16769184d, Three.DoubleSide, false, false)));
_ = J.Set(ring_55, N.renderOrder, ref S[48], (-6d));
_ = J.Set(ring_55, N.frustumCulled, ref S[49], false);
_ = J.Set(J.Get(ring_55, N.rotation, ref S[51]), N.x, ref S[52], (1.2d + ((J.N(i_50) % 3d) * 0.15d)));
_ = J.M(g_51, N.add, ref S[53], ring_55);
return J.O(L5, w_49, g_51, ball_53, mat_52, halo_54, ring_55, (0.12d + (0.2d * J.N(J.C(rng_16((Val)((31d + (J.N(i_50) * 17d)))))))), J.M(M_keepsakes.WORLDS_11, N.find, ref S[54], J.F1((_6, x_56) => (Val)(J.Eq(J.Get(x_56, N.id, ref S[55]), J.Get(w_49, N.id, ref S[56]))))));
})));
Val groups_42 = (Val)J.O0();
{ Arr t5 = J.It(M_world.ISLANDS_121); for (int it5 = 0; it5 < t5.n; it5++) { Val isl_57 = t5.a[it5];
{ Val wid_58 = J.C(M_atlas.worldOfLevel_15, M_world.LEVEL_OF_125(J.Get(isl_57, N.id, ref S[58])));
_ = J.M((J.NN(out Val t6, J.GetK(groups_42, wid_58)) ? t6 : (Val)J.SetK(groups_42, wid_58, J.A())), N.push, ref S[59], isl_57);
} } }
_ = J.Set(self, N.make, ref S[60], (Val)J.O0());
_ = J.Set(self, N.ring, ref S[61], J.A());
double seed_43 = 7d;
{ Arr t7 = J.It(Lib.Object_entries(groups_42)); for (int it7 = 0; it7 < t7.n; it7++) { Val wid_59 = J.At(t7.a[it7], 0d);
Val isls_60 = J.At(t7.a[it7], 1d);
{ Val C_66 = default(Val);
double inner_68 = default(double);
double outer_69 = default(double);
double x0_61 = 1000000000d;
double x1_62 = (-1000000000d);
double z0_63 = 1000000000d;
double z1_64 = (-1000000000d);
double y_65 = 0d;
{ Arr t8 = J.It(isls_60); for (int it8 = 0; it8 < t8.n; it8++) { Val i_70 = t8.a[it8];
{ _ = (x0_61 = Lib.Min(x0_61, J.Gn(i_70, N.cx, ref S[62])));
_ = (x1_62 = Lib.Max(x1_62, J.Gn(i_70, N.cx, ref S[63])));
_ = (z0_63 = Lib.Min(z0_63, J.Gn(i_70, N.cz, ref S[64])));
_ = (z1_64 = Lib.Max(z1_64, J.Gn(i_70, N.cz, ref S[65])));
_ = (y_65 += J.Gn(i_70, N.cy, ref S[66]));
} } }
C_66 = (Val)new Three.Vector3(((x0_61 + x1_62) / 2d), (y_65 / J.Len(isls_60)), ((z0_63 + z1_64) / 2d));
double ext_67 = 0d;
{ Arr t9 = J.It(isls_60); for (int it9 = 0; it9 < t9.n; it9++) { Val i_71 = t9.a[it9];
{ _ = (ext_67 = Lib.Max(ext_67, (Lib.Hypot((J.Gn(i_71, N.cx, ref S[67]) - J.Xn(C_66, ref S[68])), (J.Gn(i_71, N.cz, ref S[69]) - J.Zn(C_66, ref S[70]))) + (J.N(J.Get(i_71, N.R, ref S[71])) * J.N((J.T(out Val t10, J.Get(i_71, N.S, ref S[72])) ? t10 : (Val)(1d)))))));
} } }
inner_68 = (ext_67 + 240d);
outer_69 = Lib.Min((inner_68 + 320d), (1420d - ext_67));
_ = J.SetK(J.Get(self, N.make, ref S[114]), wid_59, J.C(J.F1((_7, sd_72) => J.F0((_8) => { Val layer_73(double k_74, double n_75, double r0_76, double r1_77, double s0_78, double s1_79, Val seed_80) { Val R_81 = rng_16(seed_80);
Val parts_82 = J.A();
{ double j_90 = 0d;
for (; (j_90 < n_75); j_90++) { { double a_91 = ((((j_90 + (J.N(J.C(R_81)) * 0.7d)) / n_75) * Math.PI) * 2d);
double d_92 = (r0_76 + (J.N(J.C(R_81)) * (r1_77 - r0_76)));
double sc_93 = (s0_78 + (J.N(J.C(R_81)) * (s1_79 - s0_78)));
_ = shape_25(wid_59, parts_82, (J.Xn(C_66, ref S[74]) + (Lib.Cos(a_91) * d_92)), ((J.Yn(C_66, ref S[75]) - 20d) + (J.N(J.C(R_81)) * 50d)), (J.Zn(C_66, ref S[76]) + (Lib.Sin(a_91) * d_92)), sc_93, R_81);
} } }
Val geo_83 = Three.mergeGeometries(parts_82, false);
_ = J.M(parts_82, N.forEach, ref S[77], J.F1((_10, p_94) => J.M(p_94, N.dispose, ref S[78])));
Val nrm_84 = J.Get(J.Get(geo_83, N.attributes, ref S[79]), N.normal, ref S[80]);
Val pos_85 = J.Get(J.Get(geo_83, N.attributes, ref S[81]), N.position, ref S[82]);
Val own_86 = J.Get(J.Get(geo_83, N.attributes, ref S[83]), N.aFar, ref S[84]);
Val col_87 = Lib.New_Float32Array((J.N(J.Get(pos_85, N.count, ref S[85])) * 3d));
Val L_88 = J.M((Val)new Three.Vector3(J.X(J.Get(self, N.dir, ref S[86]), ref S[87]), 0.75d, J.Z(J.Get(self, N.dir, ref S[88]), ref S[89])), N.normalize, ref S[90]);
{ double v_95 = 0d;
for (; (v_95 < J.N(J.Get(pos_85, N.count, ref S[92]))); v_95++) { { double lit_96 = (((J.N(J.M(nrm_84, N.getX, ref S[93], v_95)) * J.Xn(L_88, ref S[94])) + (J.N(J.M(nrm_84, N.getY, ref S[95], v_95)) * J.Yn(L_88, ref S[96]))) + (J.N(J.M(nrm_84, N.getZ, ref S[97], v_95)) * J.Zn(L_88, ref S[98])));
double up_97 = Lib.Max(0d, J.N(J.M(nrm_84, N.getY, ref S[99], v_95)));
double c_98 = (((0.8d + (0.3d * lit_96)) + (0.1d * up_97)) * J.N(J.M(own_86, N.getY, ref S[100], v_95)));
double haze_99 = (Math.Pow(Lib.Min(1d, Lib.Max(0d, J.N(J.M(own_86, N.getX, ref S[101], v_95)))), 1.3d) * ((J.N(J.M(own_86, N.getX, ref S[103], v_95)) > 0.8d) ? 1d : 0.9d));
double q_100 = (c_98 + (((1d / k_74) - c_98) * haze_99));
_ = J.SetK(col_87, (v_95 * 3d), (q_100 * (1d + (0.05d * lit_96))));
_ = J.SetK(col_87, ((v_95 * 3d) + 1d), q_100);
_ = J.SetK(col_87, ((v_95 * 3d) + 2d), (q_100 * (1d - (0.05d * lit_96))));
} } }
_ = J.M(geo_83, N.setAttribute, ref S[104], "color", (Val)new Three.BufferAttribute(col_87, 3d));
_ = J.M(geo_83, N.deleteAttribute, ref S[105], "aFar");
Val m_89 = (Val)new Three.Mesh(geo_83, (Val)new Three.MeshBasicMaterial(J.O(L6, true, false)));
_ = J.Set(J.Get(m_89, N.userData, ref S[107]), N.global, ref S[108], true);
_ = J.Set(m_89, N.frustumCulled, ref S[109], false);
_ = J.Set(J.Get(m_89, N.userData, ref S[111]), N.k, ref S[112], k_74);
_ = J.M(scene_35, N.add, ref S[113], m_89);
return m_89;
}
return J.A(layer_73(0.6d, 9d, inner_68, (inner_68 + ((outer_69 - inner_68) * 0.4d)), 22d, 42d, J.Add(sd_72, (Val)(101d))), layer_73(0.8d, 12d, (inner_68 + ((outer_69 - inner_68) * 0.55d)), outer_69, 34d, 70d, J.Add(sd_72, (Val)(202d))));
})), seed_43));
_ = (seed_43 += 202d);
} } }
_ = J.Set(self, N.world, ref S[115], Val.Null);
return default(Val);
}
public static Val Backdrop_17_update(Val self, Val dt_101) { Val wid_105 = default(Val);
Val G_102 = J.Get(self, N.G, ref S[116]);
Val s_103 = J.Get(G_102, N.state, ref S[117]);
Val cam_104 = J.Get(G_102, N.camera, ref S[118]);
if (!J.T(cam_104)) { return default(Val);
}
_ = J.Set(self, N.t, ref S[120], J.Add(J.Get(self, N.t, ref S[119]), dt_101));
wid_105 = J.C(M_atlas.worldOfLevel_15, J.Get(G_102, N.level, ref S[121]));
if (!J.Eq(wid_105, J.Get(self, N.world, ref S[122]))) { { Arr t14 = J.It(J.Get(self, N.ring, ref S[123])); for (int it14 = 0; it14 < t14.n; it14++) { Val m_114 = t14.a[it14];
{ _ = J.M(m_114, N.removeFromParent, ref S[124]);
_ = J.M(J.Get(m_114, N.geometry, ref S[125]), N.dispose, ref S[126]);
_ = J.M(J.Get(m_114, N.material, ref S[127]), N.dispose, ref S[128]);
} } }
_ = J.Set(self, N.ring, ref S[130], (J.T(out Val t15, (J.Is1(out Val t16, J.Get(self, N.make, ref S[129])) && J.NN(out Val t17, J.GetK(t16, wid_105)) ? J.CS(t17, t16) : default(Val))) ? t15 : J.A()));
_ = J.Set(self, N.world, ref S[131], wid_105);
}
Val fog_106 = J.Get(J.Get(J.Get(G_102, N.scene, ref S[132]), N.fog, ref S[133]), N.color, ref S[134]);
{ Arr t18 = J.It(J.Get(self, N.ring, ref S[135])); for (int it18 = 0; it18 < t18.n; it18++) { Val m_115 = t18.a[it18];
{ _ = J.M(J.M(J.Get(J.Get(m_115, N.material, ref S[136]), N.color, ref S[137]), N.copy, ref S[138], fog_106), N.multiplyScalar, ref S[139], (J.N(J.Get(J.Get(m_115, N.userData, ref S[140]), N.k, ref S[141])) * (J.Eq(wid_105, (Val)("storm")) ? 1.35d : 1d)));
} } }
Val here_107 = J.M(self, N.mapPos, ref S[142], (J.Eq(wid_105, (Val)("sun")) ? (Val)("sun") : (J.T(J.M(M_voyage.WORLDS_16, N.some, ref S[143], J.F1((_12, w_116) => (Val)(J.Eq(J.Get(w_116, N.id, ref S[144]), wid_105))))) ? wid_105 : (Val)("wisp"))));
double bs_108 = Lib.Atan2((-J.Yn(here_107, ref S[145])), (-J.Xn(here_107, ref S[146])));
double dSun_109 = Lib.Max(J.N(J.M(here_107, N.length, ref S[147])), 10d);
double lit_110 = ((J.T(J.Get(s_103, N.sunEnd, ref S[148])) || J.T((J.NN(out Val t19, J.Get(s_103, N.sun, ref S[149])) ? J.Get(t19, N.given, ref S[150]) : default(Val)))) ? 1d : (0.22d + (0.42d * Lib.Min(1d, (J.N((J.T(out Val t20, (J.NN(out Val t21, J.Get(G_102, N.missions, ref S[151])) && J.NN(out Val t22, J.Get(t21, N.count, ref S[152])) ? J.CS(t22, t21) : default(Val))) ? t20 : (Val)(0d))) / 74d)))));
double pulse_111 = ((lit_110 < 1d) ? (1d + ((Lib.Sin((J.N(J.Get(self, N.t, ref S[153])) * 1.1d)) * 0.06d) * (1d - lit_110))) : 1d);
bool onSun_112 = J.Eq(wid_105, (Val)("sun"));
_ = J.Set(J.Get(self, N.disc, ref S[158]), N.visible, ref S[159], J.Set(J.Get(self, N.corona, ref S[156]), N.visible, ref S[157], !onSun_112));
_ = J.Set(J.Get(self, N.gloam, ref S[161]), N.visible, ref S[162], (!onSun_112 && (lit_110 < 1d)));
if (!onSun_112) { double r_117 = Lib.Min(90d, Lib.Max(30d, (2600d / dSun_109)));
_ = J.M(J.M(J.Get(J.Get(self, N.disc, ref S[163]), N.position, ref S[164]), N.copy, ref S[165], J.Get(cam_104, N.position, ref S[166])), N.addScaledVector, ref S[167], J.Get(self, N.dir, ref S[168]), (D_10 + 20d));
_ = J.M(J.Get(J.Get(self, N.corona, ref S[169]), N.position, ref S[170]), N.copy, ref S[171], J.Get(J.Get(self, N.disc, ref S[172]), N.position, ref S[173]));
_ = J.M(J.Get(J.Get(self, N.disc, ref S[174]), N.quaternion, ref S[175]), N.copy, ref S[176], J.Get(cam_104, N.quaternion, ref S[177]));
_ = J.M(J.Get(J.Get(self, N.corona, ref S[178]), N.quaternion, ref S[179]), N.copy, ref S[180], J.Get(cam_104, N.quaternion, ref S[181]));
_ = J.M(J.Get(J.Get(self, N.disc, ref S[182]), N.scale, ref S[183]), N.setScalar, ref S[184], (r_117 * 2d));
_ = J.M(J.Get(J.Get(self, N.corona, ref S[185]), N.scale, ref S[186]), N.setScalar, ref S[187], ((r_117 * (5d + (5d * lit_110))) * pulse_111));
_ = J.M(J.M(J.Get(J.Get(self, N.gloam, ref S[188]), N.position, ref S[189]), N.copy, ref S[190], J.Get(cam_104, N.position, ref S[191])), N.addScaledVector, ref S[192], J.Get(self, N.dir, ref S[193]), (D_10 + 10d));
_ = J.M(J.Get(J.Get(self, N.gloam, ref S[194]), N.quaternion, ref S[195]), N.copy, ref S[196], J.Get(cam_104, N.quaternion, ref S[197]));
_ = J.M(J.Get(J.Get(self, N.gloam, ref S[198]), N.scale, ref S[199]), N.setScalar, ref S[200], (((r_117 * 2d) * Lib.Max(0d, (0.86d - (0.5d * lit_110)))) * (2d - pulse_111)));
_ = J.M(J.M(J.Get(J.Get(J.Get(self, N.disc, ref S[201]), N.material, ref S[202]), N.color, ref S[203]), N.copy, ref S[204], J.M(J.M(J.M(cA_13, N.set, ref S[205], 16742970d), N.lerp, ref S[206], J.M(cB_14, N.set, ref S[207], 16762992d), Lib.Min(1d, (lit_110 * 1.3d))), N.lerp, ref S[208], J.M(cB_14, N.set, ref S[209], 16774360d), (Lib.Max(0d, (lit_110 - 0.6d)) * 2.5d))), N.multiplyScalar, ref S[210], pulse_111);
_ = J.M(J.M(J.Get(J.Get(J.Get(self, N.corona, ref S[211]), N.material, ref S[212]), N.color, ref S[213]), N.copy, ref S[214], J.M(J.M(cA_13, N.set, ref S[215], 9056280d), N.lerp, ref S[216], J.M(cB_14, N.set, ref S[217], 16756816d), lit_110)), N.multiplyScalar, ref S[218], (0.25d + (0.55d * lit_110)));
}
if (J.T(J.Get(J.Get(J.Get(J.Get(self, N.sky, ref S[219]), N.material, ref S[220]), N.uniforms, ref S[221]), N.uSunK, ref S[222]))) { _ = J.Set(J.Get(J.Get(J.Get(J.Get(self, N.sky, ref S[227]), N.material, ref S[228]), N.uniforms, ref S[229]), N.uSunK, ref S[230]), N.value, ref S[231], (onSun_112 ? 0d : lit_110));
}
Val wonderPlanet_113 = (J.NN(out Val t29, J.Get(G_102, N.wonders, ref S[232])) && J.NN(out Val t28, J.Get(t29, N.planet, ref S[233])) ? J.Get(t28, N.visible, ref S[234]) : default(Val));
{ Arr t30 = J.It(J.Get(self, N.planets, ref S[235])); for (int it30 = 0; it30 < t30.n; it30++) { Val p_118 = t30.a[it30];
{ Val id_119 = J.Get(J.Get(p_118, N.w, ref S[236]), N.id, ref S[237]);
Val show_120 = (J.T(out Val t31, (J.T(out Val t32, (Val)(!J.Eq(id_119, wid_105))) ? (J.T(J.GetK(M_keepsakes.KNOWN_12, id_119)) ? J.CS(J.GetK(J.Tmp(out Val t33, M_keepsakes.KNOWN_12), id_119), t33, s_103) : (Val)(!!J.T((J.NN(out Val t34, J.Get(s_103, N.wonders, ref S[238])) ? J.GetK(t34, id_119) : default(Val))))) : t32)) ? (Val)(!(J.Eq(id_119, (Val)("cinder")) && J.T(wonderPlanet_113))) : t31);
_ = J.Set(J.Get(p_118, N.g, ref S[240]), N.visible, ref S[241], show_120);
if (!J.T(show_120)) { continue;
}
Val q_121 = J.M(self, N.mapPos, ref S[242], id_119);
double bj_122 = Lib.Atan2((J.Yn(q_121, ref S[243]) - J.Yn(here_107, ref S[244])), (J.Xn(q_121, ref S[245]) - J.Xn(here_107, ref S[246])));
double dist_123 = Lib.Max(8d, J.N(J.M(q_121, N.distanceTo, ref S[247], here_107)));
double az_124 = (J.Gn(self, N.azSun, ref S[248]) + (bj_122 - bs_108));
double el_125 = J.Gn(p_118, N.elev, ref S[249]);
_ = J.M(tmp_12, N.set, ref S[250], (Lib.Cos(az_124) * Lib.Cos(el_125)), Lib.Sin(el_125), (Lib.Sin(az_124) * Lib.Cos(el_125)));
_ = J.M(J.M(J.Get(J.Get(p_118, N.g, ref S[251]), N.position, ref S[252]), N.copy, ref S[253], J.Get(cam_104, N.position, ref S[254])), N.addScaledVector, ref S[255], tmp_12, D_10);
double r_126 = Lib.Min(34d, Lib.Max(7d, ((J.N(J.Get(J.Get(p_118, N.w, ref S[256]), N.size, ref S[257])) * 520d) / dist_123)));
_ = J.M(J.Get(J.Get(p_118, N.g, ref S[258]), N.scale, ref S[259]), N.setScalar, ref S[260], r_126);
_ = J.M(J.Get(J.Get(p_118, N.halo, ref S[261]), N.quaternion, ref S[262]), N.copy, ref S[263], J.Get(cam_104, N.quaternion, ref S[264]));
_ = J.M(J.Get(J.Get(p_118, N.halo, ref S[265]), N.scale, ref S[266]), N.setScalar, ref S[267], 4.2d);
bool awake_127 = !!J.T((J.NN(out Val t36, J.Get(p_118, N.hall, ref S[268])) && J.NN(out Val t37, J.Get(t36, N.awake, ref S[269])) ? J.CS(t37, t36, s_103) : default(Val)));
bool beaten_128 = !!J.T((J.NN(out Val t38, J.Get(p_118, N.hall, ref S[270])) && J.NN(out Val t39, J.Get(t38, N.guard, ref S[271])) ? J.CS(t39, t38, s_103) : default(Val)));
_ = J.M(J.Get(J.Get(p_118, N.mat, ref S[272]), N.color, ref S[273]), N.set, ref S[274], J.Get(J.Get(p_118, N.w, ref S[275]), N.col, ref S[276]));
if (!awake_127) { _ = J.M(J.Get(J.Get(p_118, N.mat, ref S[277]), N.color, ref S[278]), N.lerp, ref S[279], J.M(cB_14, N.set, ref S[280], 13160672d), 0.6d);
}
_ = J.M(J.M(J.Get(J.Get(p_118, N.mat, ref S[281]), N.emissive, ref S[282]), N.copy, ref S[283], J.Get(J.Get(p_118, N.mat, ref S[284]), N.color, ref S[285])), N.multiplyScalar, ref S[286], (awake_127 ? 0.35d : 0.45d));
_ = J.Set(J.Get(p_118, N.halo, ref S[288]), N.visible, ref S[289], true);
_ = J.M(J.M(J.Get(J.Get(J.Get(p_118, N.halo, ref S[290]), N.material, ref S[291]), N.color, ref S[292]), N.copy, ref S[293], J.Get(J.Get(p_118, N.mat, ref S[294]), N.color, ref S[295])), N.multiplyScalar, ref S[296], (awake_127 ? 1d : 0.3d));
_ = J.Set(J.Get(p_118, N.ring, ref S[300]), N.visible, ref S[301], (beaten_128 || !!(J.T(J.Get(J.Get(p_118, N.w, ref S[298]), N.ring, ref S[299])) && awake_127)));
_ = J.Set(J.Tmp(out Val t43, J.Get(J.Get(p_118, N.ball, ref S[302]), N.rotation, ref S[303])), N.y, ref S[305], (J.Yn(t43, ref S[304]) + (J.N(dt_101) * 0.05d)));
} } }
return default(Val);
}
public static Val radial_15(Val stops_26) { Val c_27 = J.M(Lib.g_document, N.createElement, ref S[306], "canvas");
_ = J.Set(c_27, N.width, ref S[308], J.Set(c_27, N.height, ref S[307], 128d));
Val g_28 = J.M(c_27, N.getContext, ref S[309], "2d");
Val gr_29 = J.M(g_28, N.createRadialGradient, ref S[310], 64d, 64d, 0d, 64d, 64d, 64d);
{ Arr t44 = J.It(stops_26); for (int it44 = 0; it44 < t44.n; it44++) { Val t_31 = J.At(t44.a[it44], 0d);
Val col_32 = J.At(t44.a[it44], 1d);
{ _ = J.M(gr_29, N.addColorStop, ref S[311], t_31, col_32);
} } }
_ = J.Set(g_28, N.fillStyle, ref S[312], gr_29);
_ = J.M(g_28, N.fillRect, ref S[313], 0d, 0d, 128d, 128d);
Val tex_30 = (Val)new Three.CanvasTexture(c_27);
_ = J.Set(tex_30, N.colorSpace, ref S[314], Three.SRGBColorSpace);
return tex_30;
}
public static Val rng_16(Val seed_33) { return Lib.Quick_dice(seed_33);
}
public static double H3_18(double x_129, double y_130, double z_131) { double s_132 = (Lib.Sin((((x_129 * 127.1d) + (y_130 * 311.7d)) + (z_131 * 74.7d))) * 43758.5453d);
return (s_132 - Math.Floor(s_132));
}
public static double ease_19(double t_133) => ((t_133 * t_133) * (3d - (2d * t_133)));
public static double noise_20(double x_134, double y_135, double z_136) { double i_137 = Math.Floor(x_134);
double j_138 = Math.Floor(y_135);
double k_139 = Math.Floor(z_136);
double u_140 = ease_19((x_134 - i_137));
double v_141 = ease_19((y_135 - j_138));
double w_142 = ease_19((z_136 - k_139));
double m_143(double a_144, double b_145, double t_146) => (a_144 + ((b_145 - a_144) * t_146));
return ((m_143(m_143(m_143(H3_18(i_137, j_138, k_139), H3_18((i_137 + 1d), j_138, k_139), u_140), m_143(H3_18(i_137, (j_138 + 1d), k_139), H3_18((i_137 + 1d), (j_138 + 1d), k_139), u_140), v_141), m_143(m_143(H3_18(i_137, j_138, (k_139 + 1d)), H3_18((i_137 + 1d), j_138, (k_139 + 1d)), u_140), m_143(H3_18(i_137, (j_138 + 1d), (k_139 + 1d)), H3_18((i_137 + 1d), (j_138 + 1d), (k_139 + 1d)), u_140), v_141), w_142) * 2d) - 1d);
}
public static Val rock_21(double r_147, double up_148, double down_149, double seed_150) { double N_151 = Lib.Round((44d * J.N(FINE_9)));
Val pos_152 = J.A();
Val idx_153 = J.A();
double ring_154(double a_161, double f_162, double k_163) => noise_20(((Lib.Cos(a_161) * f_162) + seed_150), (Lib.Sin(a_161) * f_162), k_163);
double rim_155(double a_164) => (r_147 * ((1d + (0.2d * ring_154(a_164, 1.6d, 3d))) + (0.1d * ring_154(a_164, 5d, 8d))));
Val top_156 = J.A(0d, 0.3d, 0.55d, 0.78d, 0.92d, 1d);
Val low_157 = J.A(J.A(0.03d, 1.03d), J.A(0.1d, 0.97d), J.A(0.17d, 0.98d), J.A(0.26d, 0.82d), J.A(0.36d, 0.76d), J.A(0.47d, 0.56d), J.A(0.6d, 0.43d), J.A(0.74d, 0.25d), J.A(0.88d, 0.12d), J.A(1d, 0.02d));
Val tips_158 = J.M(J.A(0d, 1d, 2d, 3d), N.map, ref S[315], J.F1((_22, k_165) => { double a_166 = ((J.N(k_165) * 1.7d) + seed_150);
double d_167 = (0.3d + (0.32d * H3_18(J.N(k_165), seed_150, 1d)));
return J.A((Lib.Cos(a_166) * d_167), (Lib.Sin(a_166) * d_167), (0.55d + (0.6d * H3_18(seed_150, J.N(k_165), 2d))));
}));
{ Arr t45 = J.It(top_156); for (int it45 = 0; it45 < t45.n; it45++) { Val t_168 = t45.a[it45];
{ { double i_169 = 0d;
for (; (i_169 < N_151); i_169++) { { double a_170 = ((i_169 / N_151) * 6.283185d);
double d_171 = (rim_155(a_170) * J.N(t_168));
double x_172 = (Lib.Cos(a_170) * d_171);
double z_173 = (Lib.Sin(a_170) * d_171);
_ = J.M(pos_152, N.push, ref S[316], x_172, (((up_148 * (1d - (J.N(t_168) * J.N(t_168)))) * (0.7d + (0.9d * noise_20((((x_172 / r_147) * 2.4d) + seed_150), ((z_173 / r_147) * 2.4d), 1d)))) + (((up_148 * 0.35d) * ring_154(a_170, 2.5d, 5d)) * J.N(t_168))), z_173);
} } }
} } }
{ Arr t46 = J.It(low_157); for (int it46 = 0; it46 < t46.n; it46++) { Val t_174 = J.At(t46.a[it46], 0d);
Val w_175 = J.At(t46.a[it46], 1d);
{ { double i_176 = 0d;
for (; (i_176 < N_151); i_176++) { { double a_177 = ((i_176 / N_151) * 6.283185d);
double c_178 = Lib.Cos(a_177);
double s_179 = Lib.Sin(a_177);
double k_180 = (J.N(w_175) * ((1d + (0.26d * noise_20(((c_178 * 2.8d) + seed_150), (s_179 * 2.8d), (J.N(t_174) * 5d)))) + (0.12d * noise_20(((c_178 * 6d) + seed_150), (s_179 * 6d), (J.N(t_174) * 9d)))));
double x_181 = (c_178 * k_180);
double z_182 = (s_179 * k_180);
double hang_183 = 0d;
{ Arr t47 = J.It(tips_158); for (int it47 = 0; it47 < t47.n; it47++) { Val px_184 = J.At(t47.a[it47], 0d);
Val pz_185 = J.At(t47.a[it47], 1d);
Val h_186 = J.At(t47.a[it47], 2d);
{ _ = (hang_183 = Lib.Max(hang_183, (J.N(h_186) * Lib.Max(0d, (1d - (Lib.Hypot((x_181 - J.N(px_184)), (z_182 - J.N(pz_185))) / 0.55d))))));
} } }
_ = J.M(pos_152, N.push, ref S[317], (x_181 * rim_155(a_177)), ((-down_149) * (((J.N(t_174) * 0.62d) + ((hang_183 * 0.75d) * ease_19(Lib.Min(1d, (J.N(t_174) * 1.6d))))) + (0.05d * noise_20((c_178 * 5d), ((s_179 * 5d) + seed_150), (J.N(t_174) * 6d))))), (z_182 * rim_155(a_177)));
} } }
} } }
double M_159 = (J.Len(top_156) + J.Len(low_157));
{ double j_187 = 0d;
for (; ((j_187 + 1d) < M_159); j_187++) { { { double i_188 = 0d;
for (; (i_188 < N_151); i_188++) { { double p_189 = ((j_187 * N_151) + i_188);
double n_190 = ((j_187 * N_151) + ((i_188 + 1d) % N_151));
_ = J.M(idx_153, N.push, ref S[318], p_189, n_190, (n_190 + N_151), p_189, (n_190 + N_151), (p_189 + N_151));
} } }
} } }
Val g_160 = (Val)new Three.BufferGeometry();
_ = J.M(g_160, N.setAttribute, ref S[319], "position", (Val)new Three.Float32BufferAttribute(pos_152, 3d));
_ = J.M(g_160, N.setIndex, ref S[320], idx_153);
_ = J.M(g_160, N.computeVertexNormals, ref S[321]);
return g_160;
}
public static Val worn_22(Val geo_191, Val leaf_192) { Val p_193 = (J.T(out Val t48, J.Get(geo_191, N.parameters, ref S[322])) ? t48 : (Val)J.O0());
Val T_194 = J.Get(geo_191, N.type, ref S[323]);
Val g_195 = geo_191;
double amp_196 = 0.1d;
Val size_197 = (Val)(1d);
if ((J.Eq(T_194, (Val)("CylinderGeometry")) || J.Eq(T_194, (Val)("ConeGeometry")))) { Val rt_202 = (J.NN(out Val t49, J.Get(p_193, N.radiusTop, ref S[324])) ? t49 : (Val)(0d));
Val rb_203 = (J.NN(out Val t50, J.Get(p_193, N.radiusBottom, ref S[325])) ? t50 : J.Get(p_193, N.radius, ref S[326]));
double R_204 = Lib.Max(J.N(rt_202), J.N(rb_203));
bool big_205 = (J.N(J.Get(p_193, N.radialSegments, ref S[328])) > 4d);
_ = (g_195 = (Val)new Three.CylinderGeometry(Lib.Max(J.N(rt_202), (R_204 * 0.03d)), Lib.Max(J.N(rb_203), (R_204 * 0.03d)), J.Get(p_193, N.height, ref S[329]), (big_205 ? Lib.Max(8d, Lib.Round((18d * J.N(FINE_9)))) : 6d), Lib.Min(12d, Lib.Max(3d, Lib.Round((((J.N(J.Get(p_193, N.height, ref S[330])) / R_204) * 2.5d) * J.N(FINE_9)))))));
_ = (size_197 = (Val)(R_204));
_ = (amp_196 = (big_205 ? 0.13d : 0d));
} else if (J.Eq(T_194, (Val)("SphereGeometry"))) { _ = (g_195 = (Val)new Three.SphereGeometry(J.Get(p_193, N.radius, ref S[331]), Lib.Round((18d * J.N(FINE_9))), Lib.Round((11d * J.N(FINE_9))), J.Get(p_193, N.phiStart, ref S[332]), J.Get(p_193, N.phiLength, ref S[333]), J.Get(p_193, N.thetaStart, ref S[334]), J.Get(p_193, N.thetaLength, ref S[335])));
_ = (size_197 = J.Get(p_193, N.radius, ref S[336]));
_ = (amp_196 = (J.T(leaf_192) ? 0.16d : 0.05d));
} else if ((J.Eq(T_194, (Val)("DodecahedronGeometry")) || J.Eq(T_194, (Val)("IcosahedronGeometry")))) { _ = (g_195 = (Val)new Three.SphereGeometry(J.Get(p_193, N.radius, ref S[337]), Lib.Round((18d * J.N(FINE_9))), Lib.Round((12d * J.N(FINE_9)))));
_ = (size_197 = J.Get(p_193, N.radius, ref S[338]));
_ = (amp_196 = 0.17d);
} else if (J.Eq(T_194, (Val)("TorusGeometry"))) { _ = (g_195 = (Val)new Three.TorusGeometry(J.Get(p_193, N.radius, ref S[339]), J.Get(p_193, N.tube, ref S[340]), 8d, 30d, J.Get(p_193, N.arc, ref S[341])));
_ = (size_197 = J.Get(p_193, N.tube, ref S[342]));
_ = (amp_196 = 0.1d);
} else if (J.Eq(T_194, (Val)("BoxGeometry"))) { return geo_191;
}




if (!J.Eq(g_195, geo_191)) { _ = J.M(geo_191, N.computeBoundingBox, ref S[343]);
_ = J.M(g_195, N.computeBoundingBox, ref S[344]);
Val a_206 = J.Get(geo_191, N.boundingBox, ref S[345]);
Val b_207 = J.Get(g_195, N.boundingBox, ref S[346]);
_ = J.M(g_195, N.scale, ref S[347], 1d, ((J.Yn(J.Get(a_206, N.max, ref S[348]), ref S[349]) - J.Yn(J.Get(a_206, N.min, ref S[350]), ref S[351])) / (J.Yn(J.Get(b_207, N.max, ref S[352]), ref S[353]) - J.Yn(J.Get(b_207, N.min, ref S[354]), ref S[355]))), 1d);
_ = J.M(geo_191, N.dispose, ref S[356]);
}
Val q_198 = J.Get(J.Get(g_195, N.attributes, ref S[357]), N.position, ref S[358]);
double o_199 = (H3_18(J.N(size_197), J.N((J.T(out Val t51, J.Get(p_193, N.height, ref S[359])) ? t51 : (Val)(1d))), 1d) * 50d);
if (J.T(amp_196)) { { double i_208 = 0d;
for (; (i_208 < J.N(J.Get(q_198, N.count, ref S[361]))); i_208++) { { double x_209 = J.N(J.M(q_198, N.getX, ref S[362], i_208));
double y_210 = J.N(J.M(q_198, N.getY, ref S[363], i_208));
double z_211 = J.N(J.M(q_198, N.getZ, ref S[364], i_208));
double f_212 = (1.7d / J.N(size_197));
double n_213 = (noise_20(((x_209 * f_212) + o_199), ((y_210 * f_212) * 0.7d), (z_211 * f_212)) + (0.5d * noise_20(((x_209 * f_212) * 2.4d), (((y_210 * f_212) * 2.4d) + o_199), ((z_211 * f_212) * 2.4d))));
double l_214 = (J.T(out double t52, Lib.Hypot(x_209, z_211)) ? t52 : 1d);
_ = J.M(q_198, N.setXYZ, ref S[365], i_208, (x_209 + ((((x_209 / l_214) * n_213) * amp_196) * J.N(size_197))), (y_210 + (J.T(leaf_192) ? (((n_213 * amp_196) * J.N(size_197)) * 0.7d) : 0d)), (z_211 + ((((z_211 / l_214) * n_213) * amp_196) * J.N(size_197))));
} } }
}
_ = J.M(g_195, N.computeVertexNormals, ref S[366]);
Val N_200 = J.Get(J.Get(g_195, N.attributes, ref S[367]), N.normal, ref S[368]);
Val w_201 = (J.Eq(T_194, (Val)("TorusGeometry")) ? (Val)(0d) : (J.T(out Val t53, J.Get(J.Get(g_195, N.parameters, ref S[369]), N.radialSegments, ref S[370])) ? t53 : J.Get(J.Get(g_195, N.parameters, ref S[371]), N.widthSegments, ref S[372])));
if (J.T(w_201)) { { Val i_215 = (Val)(0d);
for (; (J.Lt(J.Add(i_215, w_201), J.Get(N_200, N.count, ref S[374])) && (J.N(i_215) < (J.N(J.Add(w_201, (Val)(1d))) * J.N(J.Add((J.T(out Val t55, J.Get(J.Get(g_195, N.parameters, ref S[377]), N.heightSegments, ref S[378])) ? t55 : (Val)(1d)), (Val)(1d)))))); _ = (i_215 = J.Add(i_215, J.Add(w_201, (Val)(1d))))) { { double x_216 = (J.N(J.M(N_200, N.getX, ref S[379], i_215)) + J.N(J.M(N_200, N.getX, ref S[380], J.Add(i_215, w_201))));
double y_217 = (J.N(J.M(N_200, N.getY, ref S[381], i_215)) + J.N(J.M(N_200, N.getY, ref S[382], J.Add(i_215, w_201))));
double z_218 = (J.N(J.M(N_200, N.getZ, ref S[383], i_215)) + J.N(J.M(N_200, N.getZ, ref S[384], J.Add(i_215, w_201))));
double l_219 = (J.T(out double t56, Lib.Hypot(x_216, y_217, z_218)) ? t56 : 1d);
_ = J.M(N_200, N.setXYZ, ref S[385], i_215, (x_216 / l_219), (y_217 / l_219), (z_218 / l_219));
_ = J.M(N_200, N.setXYZ, ref S[386], J.Add(i_215, w_201), (x_216 / l_219), (y_217 / l_219), (z_218 / l_219));
} } }
}
return g_195;
}
public static Val crystal_23(double r_220, double h_221, double tip_222) { Val g_223 = Three.mergeGeometries(J.A(J.M((Val)new Three.CylinderGeometry(r_220, (r_220 * 0.8d), h_221, 6d), N.toNonIndexed, ref S[387]), J.M(J.M((Val)new Three.ConeGeometry(r_220, tip_222, 6d), N.translate, ref S[388], 0d, ((h_221 / 2d) + (tip_222 / 2d)), 0d), N.toNonIndexed, ref S[389])));
_ = J.M(g_223, N.computeVertexNormals, ref S[390]);
_ = J.M(g_223, N.setIndex, ref S[391], (Val)J.A0().AddAll(J.M(Lib.Array(J.Get(J.Get(J.Get(g_223, N.attributes, ref S[392]), N.position, ref S[393]), N.count, ref S[394])), N.keys, ref S[395])));
return g_223;
}
public static Val butte_24(double r_224, double h_225, double seed_226) { Val g_227 = (Val)new Three.CylinderGeometry(1d, 1d, h_225, 30d, 16d);
Val p_228 = J.Get(J.Get(g_227, N.attributes, ref S[396]), N.position, ref S[397]);
{ double i_229 = 0d;
for (; (i_229 < J.N(J.Get(p_228, N.count, ref S[399]))); i_229++) { { double x_230 = J.N(J.M(p_228, N.getX, ref S[400], i_229));
double y_231 = J.N(J.M(p_228, N.getY, ref S[401], i_229));
double z_232 = J.N(J.M(p_228, N.getZ, ref S[402], i_229));
double t_233 = ((y_231 / h_225) + 0.5d);
double l_234 = Lib.Hypot(x_230, z_232);
if ((l_234 < 0.01d)) { continue;
}
double c_235 = (x_230 / l_234);
double s_236 = (z_232 / l_234);
double b_237 = ((t_233 * 4d) + (0.7d * noise_20(((c_235 * 1.5d) + seed_226), (s_236 * 1.5d), 1d)));
double n_238 = Math.Floor(b_237);
double f_239 = ease_19(Lib.Min(1d, Lib.Max(0d, (((b_237 - n_238) - 0.7d) / 0.3d))));
double w_240 = ((1.25d - (0.17d * (n_238 + f_239))) + (0.5d * Lib.Max(0d, (0.3d - t_233))));
double k_241 = ((r_224 * w_240) * ((1d + (0.17d * noise_20(((c_235 * 1.7d) + seed_226), (s_236 * 1.7d), n_238))) + (0.08d * noise_20((c_235 * 6d), ((s_236 * 6d) + seed_226), (t_233 * 3d)))));
_ = J.M(p_228, N.setXYZ, ref S[403], i_229, (c_235 * k_241), (y_231 + ((t_233 > 0.99d) ? ((h_225 * 0.03d) * noise_20((c_235 * 2d), (s_236 * 2d), seed_226)) : 0d)), (s_236 * k_241));
} } }
_ = J.M(g_227, N.computeVertexNormals, ref S[404]);
return g_227;
}
public static Val shape_25(Val wid_242, Val parts_243, double x_244, double y_245, double z_246, double sc_247, Val R_248) { Val put_249 = default(Val);
Val stands_250 = default(Val);
double shade_251 = default(double);
put_249 = J.FN((_27, v27) => { Val geo_256 = J.Arg(v27, 0);
Val px_257 = J.Arg(v27, 1);
Val py_258 = J.Arg(v27, 2);
Val pz_259 = J.Arg(v27, 3);
Val rx_260 = J.Def(J.Arg(v27, 4)) ? J.Arg(v27, 4) : (Val)(0d);
Val rz_261 = J.Def(J.Arg(v27, 5)) ? J.Arg(v27, 5) : (Val)(0d);
Val ry_262 = J.Def(J.Arg(v27, 6)) ? J.Arg(v27, 6) : (Val)(0d);
_ = J.M(geo_256, N.rotateX, ref S[405], rx_260);
_ = J.M(geo_256, N.rotateZ, ref S[406], rz_261);
_ = J.M(geo_256, N.rotateY, ref S[407], ry_262);
_ = J.M(geo_256, N.translate, ref S[408], px_257, py_258, pz_259);
Val p_263 = J.Get(J.Get(geo_256, N.attributes, ref S[409]), N.position, ref S[410]);
Val a_264 = Lib.New_Float32Array((J.N(J.Get(p_263, N.count, ref S[411])) * 2d));
_ = J.M(geo_256, N.computeBoundingBox, ref S[412]);
double feet_265 = (J.T(stands_250) ? Lib.Max(12d, (-J.Yn(J.Get(J.Get(geo_256, N.boundingBox, ref S[413]), N.min, ref S[414]), ref S[415]))) : (sc_247 * 1.6d));
{ double i_266 = 0d;
for (; (i_266 < J.N(J.Get(p_263, N.count, ref S[417]))); i_266++) { { _ = J.SetK(a_264, (i_266 * 2d), (J.T(stands_250) ? (1.15d - ((J.N(J.M(p_263, N.getY, ref S[418], i_266)) + feet_265) / feet_265)) : ((-J.N(J.M(p_263, N.getY, ref S[419], i_266))) / feet_265)));
_ = J.SetK(a_264, ((i_266 * 2d) + 1d), shade_251);
} } }
_ = J.M(geo_256, N.setAttribute, ref S[420], "aFar", (Val)new Three.BufferAttribute(a_264, 2d));
_ = J.M(geo_256, N.deleteAttribute, ref S[421], "uv");
_ = J.M(geo_256, N.translate, ref S[422], x_244, y_245, z_246);
_ = J.M(parts_243, N.push, ref S[423], geo_256);
return default(Val);
});
stands_250 = J.M(J.A("cap", "prism", "rime", "cinder", "dune", "tide", "bub", "echo"), N.includes, ref S[424], wid_242);
shade_251 = 1d;
Val add_252(Val[] v28) { Val geo_267 = J.Arg(v28, 0);
Val at_268 = J.Rest(v28, 1);
Val p_269 = J.Get(geo_267, N.parameters, ref S[425]);
if (((J.Eq(J.Get(geo_267, N.type, ref S[426]), (Val)("CylinderGeometry")) && (J.N(J.Get(p_269, N.radiusTop, ref S[429])) > (J.N(J.Get(p_269, N.radiusBottom, ref S[430])) * 1.8d))) && (J.N(J.Get(p_269, N.radiusTop, ref S[432])) > (sc_247 * 0.5d)))) { _ = J.M(geo_267, N.dispose, ref S[433]);
_ = (shade_251 = 0.92d);
_ = J.C(put_249, rock_21((J.N(J.Get(p_269, N.radiusTop, ref S[434])) * 1.12d), (sc_247 * 0.1d), (sc_247 * 1.25d), (J.N(J.C(R_248)) * 90d)), J.At(at_268, 0d), J.Add(J.At(at_268, 1d), (Val)((J.N(J.Get(p_269, N.height, ref S[435])) / 2d))), J.At(at_268, 2d));
_ = (shade_251 = 1d);
return default(Val);
}
_ = J.CSN(put_249, default(Val), J.A0().Add(worn_22(geo_267, default(Val))).AddAll(at_268));
return default(Val);
}
Val crown_253(double r_270, double px_271, double py_272, double pz_273) { _ = (shade_251 = 0.84d);
_ = J.C(put_249, worn_22((Val)new Three.SphereGeometry(r_270, 8d, 6d), (Val)(true)), px_271, py_272, pz_273);
_ = (shade_251 = 1d);
return default(Val);
}
Val pine_254(double r_274, double h_275, double px_276, double py_277, double pz_278) { _ = (shade_251 = 0.84d);
{ double j_279 = 0d;
for (; (j_279 < 3d); j_279++) { { _ = J.C(put_249, worn_22((Val)new Three.ConeGeometry((r_274 * (1d - (j_279 * 0.24d))), (h_275 * 0.5d), 8d), default(Val)), px_276, (py_277 + (h_275 * (0.25d + (j_279 * 0.24d)))), pz_278);
} } }
_ = (shade_251 = 1d);
return default(Val);
}
Val isle_255(double trees_280) { double sd_281 = (J.N(J.C(R_248)) * 90d);
_ = J.C(put_249, rock_21(sc_247, (sc_247 * 0.2d), (sc_247 * (1d + (J.N(J.C(R_248)) * 0.7d))), sd_281), 0d, 0d, 0d);
if ((J.N(J.C(R_248)) < 0.6d)) { double a_282 = (J.N(J.C(R_248)) * 6.283d);
double r_283 = (sc_247 * (0.16d + (J.N(J.C(R_248)) * 0.14d)));
_ = J.C(put_249, rock_21(r_283, (r_283 * 0.3d), (r_283 * 1.6d), (sd_281 + 5d)), ((Lib.Cos(a_282) * sc_247) * 1.45d), ((sc_247 * (J.N(J.C(R_248)) - 0.6d)) * 0.7d), ((Lib.Sin(a_282) * sc_247) * 1.45d));
}
if ((J.T(trees_280) && (J.N(J.C(R_248)) < 0.6d))) { double h_284 = (sc_247 * (0.35d + (J.N(J.C(R_248)) * 0.35d)));
double a_285 = (J.N(J.C(R_248)) * 6.283d);
_ = (shade_251 = 0.94d);
_ = J.C(put_249, worn_22((Val)new Three.CylinderGeometry((sc_247 * 0.13d), (sc_247 * 0.3d), h_284, 8d), default(Val)), ((Lib.Cos(a_285) * sc_247) * 0.4d), ((sc_247 * 0.05d) + (h_284 / 2d)), ((Lib.Sin(a_285) * sc_247) * 0.4d));
_ = (shade_251 = 1d);
}
{ double k_286 = 0d;
for (; (k_286 < (trees_280 * 3d)); k_286++) { { double a_287 = (J.N(J.C(R_248)) * 6.283d);
double d_288 = ((J.N(J.C(R_248)) * sc_247) * 0.75d);
double h_289 = (sc_247 * (0.24d + (J.N(J.C(R_248)) * 0.24d)));
double px_290 = (Lib.Cos(a_287) * d_288);
double pz_291 = (Lib.Sin(a_287) * d_288);
double py_292 = ((sc_247 * 0.13d) * (1d - Math.Pow((d_288 / sc_247), 2d)));
if ((J.N(J.C(R_248)) < 0.45d)) { _ = pine_254((sc_247 * 0.1d), h_289, px_290, py_292, pz_291);
} else { _ = crown_253((sc_247 * (0.09d + (J.N(J.C(R_248)) * 0.07d))), px_290, (py_292 + (h_289 * 0.4d)), pz_291);
}
} } }
return default(Val);
}
if (J.Eq(wid_242, (Val)("cap"))) { double h_293 = (sc_247 * (1d + (J.N(J.C(R_248)) * 1.4d)));
{ Arr t57 = J.It(((J.N(J.C(R_248)) < 0.65d) ? J.A(J.A(0d, 1d, 1d), J.A(0.75d, 0.55d, 0.6d)) : J.A(J.A(0d, 1d, 1d)))); for (int it57 = 0; it57 < t57.n; it57++) { Val x1_294 = J.At(t57.a[it57], 0d);
Val k_295 = J.At(t57.a[it57], 1d);
Val q_296 = J.At(t57.a[it57], 2d);
{ _ = add_252(new Val[] { (Val)new Three.CylinderGeometry(((sc_247 * 0.13d) * J.N(q_296)), ((sc_247 * 0.24d) * J.N(q_296)), ((h_293 * J.N(k_295)) + 60d), 9d), (sc_247 * J.N(x1_294)), (((h_293 * J.N(k_295)) - 60d) / 2d), ((sc_247 * J.N(x1_294)) * 0.4d) });
_ = (shade_251 = 0.9d);
Val g_297 = (Val)new Three.SphereGeometry(((sc_247 * 0.66d) * J.N(q_296)), 24d, 12d, 0d, 6.2832d, 0d, 1.75d);
Val p_298 = J.Get(J.Get(g_297, N.attributes, ref S[436]), N.position, ref S[437]);
{ double i_299 = 0d;
for (; (i_299 < J.N(J.Get(p_298, N.count, ref S[439]))); i_299++) { { if ((J.N(J.M(p_298, N.getY, ref S[441], i_299)) < 0d)) { _ = J.M(p_298, N.setY, ref S[442], i_299, (J.N(J.M(p_298, N.getY, ref S[443], i_299)) * 1.4d));
}
} } }
_ = J.M(g_297, N.scale, ref S[444], 1d, 0.62d, 1d);
_ = J.M(g_297, N.computeVertexNormals, ref S[445]);
_ = J.C(put_249, g_297, (sc_247 * J.N(x1_294)), ((h_293 * J.N(k_295)) - (sc_247 * 0.05d)), ((sc_247 * J.N(x1_294)) * 0.4d));
_ = (shade_251 = 1d);
} } }
} else if (J.Eq(wid_242, (Val)("prism"))) { double n_300 = (4d + Math.Floor((J.N(J.C(R_248)) * 3d)));
{ double k_301 = 0d;
for (; (k_301 < n_300); k_301++) { { bool main_302 = (k_301 == 0d);
double h_303 = (sc_247 * J.N((main_302 ? J.Add((Val)(2d), J.C(R_248)) : (Val)((0.7d + (J.N(J.C(R_248)) * 0.9d))))));
double r_304 = (sc_247 * (main_302 ? 0.17d : (0.07d + (J.N(J.C(R_248)) * 0.07d))));
Val a_305 = J.Add((Val)((k_301 * 2.4d)), J.C(R_248));
double d_306 = (main_302 ? 0d : (sc_247 * (0.2d + (J.N(J.C(R_248)) * 0.2d))));
_ = (shade_251 = (0.9d + (J.N(J.C(R_248)) * 0.2d)));
_ = J.C(put_249, crystal_23(r_304, h_303, (r_304 * 2.2d)), (Lib.Cos(J.N(a_305)) * d_306), ((h_303 / 2d) - 30d), (Lib.Sin(J.N(a_305)) * d_306), (main_302 ? 0d : (Lib.Sin(J.N(a_305)) * 0.35d)), (main_302 ? 0.08d : ((-Lib.Cos(J.N(a_305))) * 0.35d)));
} } }
_ = (shade_251 = 1d);
} else if (J.Eq(wid_242, (Val)("roll"))) { double h_307 = (sc_247 * (0.9d + (J.N(J.C(R_248)) * 0.8d)));
_ = add_252(new Val[] { (Val)new Three.ConeGeometry((sc_247 * 0.9d), h_307, 8d), 0d, ((h_307 / 2d) - (sc_247 * 0.1d)), 0d });
{ double k_308 = 0d;
for (; (k_308 < 2d); k_308++) { { _ = add_252(new Val[] { (Val)new Three.DodecahedronGeometry((sc_247 * (0.12d + (J.N(J.C(R_248)) * 0.1d))), 0d), (((J.N(J.C(R_248)) - 0.5d) * sc_247) * 1.4d), (sc_247 * 0.1d), (((J.N(J.C(R_248)) - 0.5d) * sc_247) * 1.4d) });
} } }
_ = isle_255(1d);
} else if (J.Eq(wid_242, (Val)("wool"))) { { double j_309 = 0d;
for (; (j_309 < 3d); j_309++) { { double r_310 = (sc_247 * (0.5d + (J.N(J.C(R_248)) * 0.4d)));
_ = add_252(new Val[] { J.M((Val)new Three.SphereGeometry(r_310, 9d, 6d, 0d, (Math.PI * 2d), 0d, (Math.PI / 2d)), N.scale, ref S[446], 1d, 0.45d, 1d), (((J.N(J.C(R_248)) - 0.5d) * sc_247) * 1.4d), ((-r_310) * 0.1d), (((J.N(J.C(R_248)) - 0.5d) * sc_247) * 0.6d) });
} } }
_ = add_252(new Val[] { (Val)new Three.CylinderGeometry((sc_247 * 1.1d), (sc_247 * 0.2d), ((sc_247 * 1.2d) + 40d), 9d), 0d, (((-sc_247) * 0.6d) - 20d), 0d });
} else if (J.Eq(wid_242, (Val)("gliss"))) { _ = add_252(new Val[] { (Val)new Three.CylinderGeometry((sc_247 * 0.9d), (sc_247 * 0.95d), (sc_247 * 0.08d), 14d), 0d, (sc_247 * 0.04d), 0d });
_ = add_252(new Val[] { (Val)new Three.ConeGeometry((sc_247 * 0.08d), (sc_247 * 0.6d), 6d), (sc_247 * 0.3d), (sc_247 * 0.3d), ((-sc_247) * 0.1d) });
{ double k_311 = 0d;
for (; (k_311 < 5d); k_311++) { { double b_312 = (sc_247 * (0.08d + (J.N(J.C(R_248)) * 0.06d)));
_ = add_252(new Val[] { (Val)new Three.BoxGeometry(b_312, b_312, b_312), (((J.N(J.C(R_248)) - 0.5d) * sc_247) * 1.2d), ((b_312 / 2d) + (sc_247 * 0.08d)), (((J.N(J.C(R_248)) - 0.5d) * sc_247) * 0.8d) });
} } }
_ = add_252(new Val[] { (Val)new Three.CylinderGeometry((sc_247 * 1d), (sc_247 * 0.3d), ((sc_247 * 1.1d) + 40d), 8d), 0d, (((-sc_247) * 0.55d) - 20d), 0d });
} else if (J.Eq(wid_242, (Val)("mum"))) { _ = add_252(new Val[] { (Val)new Three.CylinderGeometry((sc_247 * 0.35d), (sc_247 * 0.38d), (sc_247 * 0.4d), 12d), (sc_247 * 0.3d), (sc_247 * 0.2d), 0d });
{ double k_313 = 0d;
for (; (k_313 < 4d); k_313++) { { double h_314 = (sc_247 * (0.4d + (J.N(J.C(R_248)) * 0.3d)));
_ = add_252(new Val[] { (Val)new Three.CylinderGeometry((sc_247 * 0.015d), (sc_247 * 0.02d), h_314, 4d), (((J.N(J.C(R_248)) - 0.5d) * sc_247) * 1.4d), (h_314 / 2d), (((J.N(J.C(R_248)) - 0.5d) * sc_247) * 0.8d) });
} } }
_ = add_252(new Val[] { (Val)new Three.ConeGeometry((sc_247 * 0.09d), (sc_247 * 0.55d), 5d), ((-sc_247) * 0.45d), (sc_247 * 0.27d), (sc_247 * 0.2d) });
_ = add_252(new Val[] { (Val)new Three.CylinderGeometry((sc_247 * 1d), (sc_247 * 0.3d), ((sc_247 * 1.1d) + 40d), 8d), 0d, (((-sc_247) * 0.55d) - 20d), 0d });
} else if (J.Eq(wid_242, (Val)("span"))) { { double k_315 = 0d;
for (; (k_315 < 3d); k_315++) { { double h_316 = (sc_247 * (0.5d + (J.N(J.C(R_248)) * 0.6d)));
double x_317 = (((J.N(J.C(R_248)) - 0.5d) * sc_247) * 1.4d);
double z_318 = (((J.N(J.C(R_248)) - 0.5d) * sc_247) * 0.8d);
_ = add_252(new Val[] { (Val)new Three.CylinderGeometry((sc_247 * 0.12d), (sc_247 * 0.2d), h_316, 6d), x_317, (h_316 / 2d), z_318 });
_ = add_252(new Val[] { (Val)new Three.BoxGeometry((sc_247 * 0.03d), (sc_247 * 0.03d), (sc_247 * 1.2d)), x_317, (h_316 + (sc_247 * 0.08d)), z_318 });
} } }
_ = add_252(new Val[] { (Val)new Three.CylinderGeometry((sc_247 * 1d), (sc_247 * 0.3d), ((sc_247 * 1.1d) + 40d), 8d), 0d, (((-sc_247) * 0.55d) - 20d), 0d });
} else if (J.Eq(wid_242, (Val)("sway"))) { { double k_319 = 0d;
for (; (k_319 < 4d); k_319++) { { double h_320 = (sc_247 * (0.8d + (J.N(J.C(R_248)) * 0.5d)));
double r_321 = (sc_247 * (0.05d + (J.N(J.C(R_248)) * 0.03d)));
double x_322 = (((J.N(J.C(R_248)) - 0.5d) * sc_247) * 1.3d);
double z_323 = (((J.N(J.C(R_248)) - 0.5d) * sc_247) * 0.8d);
_ = add_252(new Val[] { (Val)new Three.CylinderGeometry((r_321 * 0.6d), r_321, h_320, 8d), x_322, (h_320 / 2d), z_323 });
double cr_324 = (sc_247 * (0.2d + (J.N(J.C(R_248)) * 0.08d)));
_ = crown_253(cr_324, x_322, h_320, z_323);
_ = crown_253((cr_324 * 0.7d), (x_322 + (cr_324 * 0.8d)), (h_320 - (cr_324 * 0.3d)), z_323);
_ = crown_253((cr_324 * 0.7d), (x_322 - (cr_324 * 0.7d)), (h_320 - (cr_324 * 0.2d)), (z_323 + (cr_324 * 0.4d)));
} } }
_ = add_252(new Val[] { (Val)new Three.CylinderGeometry((sc_247 * 1d), (sc_247 * 0.25d), ((sc_247 * 1.1d) + 40d), 9d), 0d, (((-sc_247) * 0.55d) - 20d), 0d });
} else if (J.Eq(wid_242, (Val)("slip"))) { { double k_325 = 0d;
for (; (k_325 < 3d); k_325++) { { double h_326 = (sc_247 * (0.35d + (J.N(J.C(R_248)) * 0.3d)));
double r_327 = (sc_247 * (0.16d + (J.N(J.C(R_248)) * 0.08d)));
double x_328 = (((J.N(J.C(R_248)) - 0.5d) * sc_247) * 1.2d);
double z_329 = (((J.N(J.C(R_248)) - 0.5d) * sc_247) * 0.8d);
_ = add_252(new Val[] { (Val)new Three.CylinderGeometry((r_327 * 0.35d), r_327, h_326, 10d), x_328, (h_326 / 2d), z_329 });
_ = add_252(new Val[] { (Val)new Three.CylinderGeometry((r_327 * 0.22d), (r_327 * 0.3d), (h_326 * 0.5d), 8d), x_328, (h_326 * 1.2d), z_329 });
} } }
_ = add_252(new Val[] { (Val)new Three.CylinderGeometry((sc_247 * 1d), (sc_247 * 0.25d), ((sc_247 * 1.1d) + 40d), 9d), 0d, (((-sc_247) * 0.55d) - 20d), 0d });
} else if (J.Eq(wid_242, (Val)("lode"))) { { double k_330 = 0d;
for (; (k_330 < 4d); k_330++) { { double h_331 = (sc_247 * (0.5d + (J.N(J.C(R_248)) * 0.7d)));
double w_332 = (sc_247 * (0.12d + (J.N(J.C(R_248)) * 0.08d)));
_ = add_252(new Val[] { (Val)new Three.BoxGeometry(w_332, h_331, (w_332 * 0.7d)), (((J.N(J.C(R_248)) - 0.5d) * sc_247) * 1.3d), ((h_331 / 2d) - (sc_247 * 0.05d)), (((J.N(J.C(R_248)) - 0.5d) * sc_247) * 0.8d), 0d, ((J.N(J.C(R_248)) - 0.5d) * 0.25d), (J.N(J.C(R_248)) * 3d) });
} } }
_ = add_252(new Val[] { (Val)new Three.CylinderGeometry((sc_247 * 1d), (sc_247 * 0.2d), ((sc_247 * 1.1d) + 40d), 9d), 0d, (((-sc_247) * 0.55d) - 20d), 0d });
} else if (J.Eq(wid_242, (Val)("trun"))) { double h1_333 = (sc_247 * (0.5d + (J.N(J.C(R_248)) * 0.3d)));
_ = isle_255(1d);
_ = add_252(new Val[] { (Val)new Three.CylinderGeometry((sc_247 * 0.3d), (sc_247 * 0.55d), h1_333, 7d), ((-sc_247) * 0.15d), (h1_333 / 2d), 0d });
{ double k_334 = 0d;
for (; (k_334 < 2d); k_334++) { { double w_335 = (sc_247 * (0.6d + (J.N(J.C(R_248)) * 0.4d)));
_ = add_252(new Val[] { (Val)new Three.BoxGeometry(w_335, (sc_247 * 0.06d), (sc_247 * 0.08d)), (((J.N(J.C(R_248)) - 0.5d) * sc_247) * 0.6d), (h1_333 * (0.3d + (J.N(J.C(R_248)) * 0.4d))), (((J.N(J.C(R_248)) - 0.5d) * sc_247) * 0.6d), 0d, (J.N(J.C(R_248)) * 3d) });
} } }
} else if (J.Eq(wid_242, (Val)("weir"))) { double h1_336 = (sc_247 * (0.5d + (J.N(J.C(R_248)) * 0.4d)));
_ = add_252(new Val[] { (Val)new Three.CylinderGeometry((sc_247 * 0.9d), sc_247, h1_336, 9d), 0d, (h1_336 / 2d), 0d });
_ = add_252(new Val[] { (Val)new Three.CylinderGeometry((sc_247 * 0.5d), (sc_247 * 0.6d), (h1_336 * 0.8d), 9d), (((J.N(J.C(R_248)) - 0.5d) * sc_247) * 0.3d), (h1_336 * 1.4d), (((J.N(J.C(R_248)) - 0.5d) * sc_247) * 0.3d) });
_ = add_252(new Val[] { (Val)new Three.CylinderGeometry((sc_247 * 0.95d), (sc_247 * 0.2d), ((sc_247 * 1.2d) + 40d), 9d), 0d, (((-sc_247) * 0.6d) - 20d), 0d });
} else if (J.Eq(wid_242, (Val)("tind"))) { _ = isle_255(0d);
{ double k_337 = 0d;
for (; (k_337 < 4d); k_337++) { { double a_338 = (J.N(J.C(R_248)) * 6.283d);
double d_339 = ((sc_247 * J.N(J.C(R_248))) * 0.5d);
_ = add_252(new Val[] { (Val)new Three.ConeGeometry((sc_247 * (0.08d + (J.N(J.C(R_248)) * 0.06d))), (sc_247 * (0.2d + (J.N(J.C(R_248)) * 0.25d))), 5d), (Lib.Cos(a_338) * d_339), (sc_247 * 0.3d), (Lib.Sin(a_338) * d_339) });
} } }
} else if (J.Eq(wid_242, (Val)("year"))) { _ = isle_255(0d);
{ double k_340 = 0d;
for (; (k_340 < 5d); k_340++) { { double a_341 = (J.N(J.C(R_248)) * 6.283d);
double d_342 = ((sc_247 * J.N(J.C(R_248))) * 0.6d);
double h_343 = (sc_247 * (0.25d + (J.N(J.C(R_248)) * 0.3d)));
_ = add_252(new Val[] { (Val)new Three.CylinderGeometry((sc_247 * 0.03d), (sc_247 * 0.05d), h_343, 5d), (Lib.Cos(a_341) * d_342), ((sc_247 * 0.18d) + (h_343 / 2d)), (Lib.Sin(a_341) * d_342) });
_ = crown_253((sc_247 * (0.12d + (J.N(J.C(R_248)) * 0.07d))), (Lib.Cos(a_341) * d_342), ((sc_247 * 0.18d) + h_343), (Lib.Sin(a_341) * d_342));
} } }
} else if (J.Eq(wid_242, (Val)("ring"))) { _ = isle_255(1d);
{ double k_344 = 0d;
for (; (k_344 < 3d); k_344++) { { double a_345 = (J.N(J.C(R_248)) * 6.283d);
double d_346 = (sc_247 * (0.1d + (J.N(J.C(R_248)) * 0.5d)));
double h_347 = (sc_247 * (0.3d + (J.N(J.C(R_248)) * 0.4d)));
_ = add_252(new Val[] { (Val)new Three.BoxGeometry((sc_247 * 0.12d), h_347, (sc_247 * 0.08d)), (Lib.Cos(a_345) * d_346), ((sc_247 * 0.18d) + (h_347 / 2d)), (Lib.Sin(a_345) * d_346) });
} } }
if ((J.N(J.C(R_248)) < 0.7d)) { _ = add_252(new Val[] { (Val)new Three.TorusGeometry((sc_247 * 0.32d), (sc_247 * 0.07d), 5d, 14d), (((J.N(J.C(R_248)) - 0.5d) * sc_247) * 0.6d), (sc_247 * 0.5d), (((J.N(J.C(R_248)) - 0.5d) * sc_247) * 0.6d), 0d, 0d, (J.N(J.C(R_248)) * 3d) });
}
} else if (J.Eq(wid_242, (Val)("tee"))) { _ = isle_255(1d);
if ((J.N(J.C(R_248)) < 0.6d)) { double h_348 = (sc_247 * (0.8d + (J.N(J.C(R_248)) * 0.5d)));
double a_349 = (J.N(J.C(R_248)) * 6.283d);
_ = add_252(new Val[] { (Val)new Three.CylinderGeometry((sc_247 * 0.07d), (sc_247 * 0.12d), h_348, 6d), (sc_247 * 0.2d), ((sc_247 * 0.18d) + (h_348 / 2d)), 0d });
{ double k_350 = 0d;
for (; (k_350 < 2d); k_350++) { { _ = add_252(new Val[] { (Val)new Three.BoxGeometry((sc_247 * 0.06d), (h_348 * 0.9d), (sc_247 * 0.02d)), (sc_247 * 0.2d), ((sc_247 * 0.18d) + (h_348 * 0.92d)), (sc_247 * 0.1d), 0d, (((k_350 * Math.PI) / 2d) + a_349), 0d });
} } }
}
} else if ((J.Eq(wid_242, (Val)("tide")) || J.Eq(wid_242, (Val)("bub")))) { double h_351 = ((sc_247 * (1d + (J.N(J.C(R_248)) * 1.1d))) + 60d);
double w_352 = (sc_247 * (0.22d + (J.N(J.C(R_248)) * 0.16d)));
_ = J.C(put_249, butte_24(w_352, h_351, (J.N(J.C(R_248)) * 90d)), 0d, ((h_351 / 2d) - 70d), 0d);
if ((J.N(J.C(R_248)) < 0.7d)) { _ = J.C(put_249, butte_24((w_352 * 0.4d), (h_351 * 0.72d), (J.N(J.C(R_248)) * 90d)), (w_352 * 2.1d), ((h_351 * 0.36d) - 70d), (w_352 * 0.6d));
}
if ((J.N(J.C(R_248)) < 0.4d)) { _ = add_252(new Val[] { (Val)new Three.TorusGeometry((sc_247 * 0.5d), (sc_247 * 0.13d), 6d, 14d, (Math.PI * 0.95d)), (sc_247 * 0.55d), ((h_351 - 74d) - (sc_247 * 0.55d)), 0d });
}
} else if (J.Eq(wid_242, (Val)("rime"))) { { double k_353 = 0d;
for (; (k_353 < 3d); k_353++) { { double h_354 = (sc_247 * (1.2d + (J.N(J.C(R_248)) * 1.6d)));
_ = add_252(new Val[] { (Val)new Three.ConeGeometry((sc_247 * (0.4d + (J.N(J.C(R_248)) * 0.3d))), h_354, 7d), ((J.N(J.C(R_248)) - 0.5d) * sc_247), ((h_354 / 2d) - 25d), ((J.N(J.C(R_248)) - 0.5d) * sc_247) });
} } }
} else if (J.Eq(wid_242, (Val)("cinder"))) { double h_355 = (sc_247 * (0.9d + (J.N(J.C(R_248)) * 0.8d)));
_ = add_252(new Val[] { (Val)new Three.CylinderGeometry((sc_247 * 0.18d), (sc_247 * 0.9d), h_355, 9d), 0d, ((h_355 / 2d) - 30d), 0d });
} else if (J.Eq(wid_242, (Val)("dune"))) { double h_356 = (sc_247 * (0.6d + (J.N(J.C(R_248)) * 0.7d)));
double w_357 = (sc_247 * (0.5d + (J.N(J.C(R_248)) * 0.4d)));
_ = J.C(put_249, butte_24(w_357, (h_356 + 45d), (J.N(J.C(R_248)) * 90d)), 0d, ((h_356 - 45d) / 2d), 0d);
if ((J.N(J.C(R_248)) < 0.7d)) { _ = J.C(put_249, butte_24((sc_247 * 0.15d), ((h_356 * 0.8d) + 45d), (J.N(J.C(R_248)) * 90d)), (w_357 * 1.9d), (((h_356 * 0.8d) - 45d) / 2d), 0d);
}
} else if (J.Eq(wid_242, (Val)("clock"))) { if ((J.N(J.C(R_248)) < 0.5d)) { Val g_358 = (Val)new Three.TorusGeometry((sc_247 * 0.7d), (sc_247 * 0.1d), 5d, 18d);
_ = add_252(new Val[] { g_358, 0d, (sc_247 * 0.4d), 0d, 0d, 0d, (J.N(J.C(R_248)) * 3d) });
{ double k_359 = 0d;
for (; (k_359 < 8d); k_359++) { { double a_360 = ((k_359 / 8d) * 6.283d);
_ = add_252(new Val[] { (Val)new Three.BoxGeometry((sc_247 * 0.18d), (sc_247 * 0.18d), (sc_247 * 0.12d)), ((Lib.Cos(a_360) * sc_247) * 0.82d), ((sc_247 * 0.4d) + ((Lib.Sin(a_360) * sc_247) * 0.82d)), 0d });
} } }
} else { _ = isle_255(2d);
}
} else if (J.Eq(wid_242, (Val)("storm"))) { double L_361 = (sc_247 * (0.8d + (J.N(J.C(R_248)) * 0.5d)));
{ double k_362 = 0d;
for (; (k_362 < 26d); k_362++) { { double a_363 = (J.N(J.C(R_248)) * 6.283d);
double d_364 = Math.Sqrt(J.N(J.C(R_248)));
double tall_365 = ((Math.Pow((1d - d_364), 0.7d) * sc_247) * 1.05d);
double y_366 = (tall_365 * J.N(J.C(R_248)));
double r_367 = (sc_247 * ((0.13d + (0.17d * (1d - d_364))) + (0.05d * J.N(J.C(R_248)))));
_ = (shade_251 = (0.9d + ((0.12d * y_366) / sc_247)));
Val g_368 = worn_22((Val)new Three.SphereGeometry(r_367, 9d, 6d), (Val)(true));
Val q_369 = J.Get(J.Get(g_368, N.attributes, ref S[447]), N.position, ref S[448]);
{ double i_370 = 0d;
for (; (i_370 < J.N(J.Get(q_369, N.count, ref S[450]))); i_370++) { { if (((J.N(J.M(q_369, N.getY, ref S[452], i_370)) + y_366) < 0d)) { _ = J.M(q_369, N.setY, ref S[453], i_370, ((-y_366) + ((J.N(J.M(q_369, N.getY, ref S[454], i_370)) + y_366) * 0.25d)));
}
} } }
_ = J.M(g_368, N.computeVertexNormals, ref S[455]);
_ = J.C(put_249, g_368, ((Lib.Cos(a_363) * d_364) * L_361), y_366, (((Lib.Sin(a_363) * d_364) * L_361) * 0.7d));
} } }
_ = (shade_251 = 1d);
} else if (J.Eq(wid_242, (Val)("moon"))) { _ = J.C(put_249, rock_21((sc_247 * 0.55d), (sc_247 * 0.16d), (sc_247 * 0.5d), (J.N(J.C(R_248)) * 90d)), 0d, 0d, 0d, ((J.N(J.C(R_248)) - 0.5d) * 0.5d), ((J.N(J.C(R_248)) - 0.5d) * 0.5d));
if ((J.N(J.C(R_248)) < 0.6d)) { _ = J.C(put_249, rock_21((sc_247 * 0.2d), (sc_247 * 0.06d), (sc_247 * 0.22d), (J.N(J.C(R_248)) * 90d)), (sc_247 * 0.8d), (sc_247 * 0.2d), 0d);
}
} else if (J.Eq(wid_242, (Val)("bloom"))) { _ = isle_255(0d);
{ double k_371 = 0d;
for (; (k_371 < 3d); k_371++) { { double h_372 = (sc_247 * (0.6d + (J.N(J.C(R_248)) * 0.9d)));
double a_373 = (J.N(J.C(R_248)) * 6.283d);
double d_374 = ((J.N(J.C(R_248)) * sc_247) * 0.5d);
_ = add_252(new Val[] { (Val)new Three.CylinderGeometry((sc_247 * 0.03d), (sc_247 * 0.05d), h_372, 5d), (Lib.Cos(a_373) * d_374), ((sc_247 * 0.16d) + (h_372 / 2d)), (Lib.Sin(a_373) * d_374) });
_ = add_252(new Val[] { J.M((Val)new Three.SphereGeometry((sc_247 * 0.2d), 8d, 5d), N.scale, ref S[456], 1d, 0.35d, 1d), (Lib.Cos(a_373) * d_374), ((sc_247 * 0.16d) + h_372), (Lib.Sin(a_373) * d_374) });
} } }
} else if (J.Eq(wid_242, (Val)("echo"))) { double h_375 = (sc_247 * J.N(J.Add((Val)(1.2d), J.C(R_248))));
_ = add_252(new Val[] { (Val)new Three.CylinderGeometry((sc_247 * 0.2d), (sc_247 * 0.26d), (h_375 + 50d), 6d), ((-sc_247) * 0.4d), ((h_375 - 50d) / 2d), 0d });
_ = add_252(new Val[] { (Val)new Three.CylinderGeometry((sc_247 * 0.2d), (sc_247 * 0.26d), (h_375 + 50d), 6d), (sc_247 * 0.4d), ((h_375 - 50d) / 2d), 0d });
_ = add_252(new Val[] { (Val)new Three.BoxGeometry((sc_247 * 1.2d), (sc_247 * 0.18d), (sc_247 * 0.3d)), 0d, h_375, 0d });
} else { _ = isle_255((2d + Math.Floor((J.N(J.C(R_248)) * 3d))));
}
























return default(Val);
}
}
}
