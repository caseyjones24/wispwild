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
public static Val Backdrop_17_ctor(Val self, Val G_36, Val scene_37, Val sky_38, Val sunDir_39) { Val glowTex_43 = default(Val);
_ = (FINE_9 = J.At(J.A(0.45d, 0.65d, 1d), (J.NN(out Val t1, J.Get(G_36, N.quality, ref S[0])) ? J.N(t1) : 1d)));
_ = J.Set(self, N.G, ref S[1], G_36);
_ = J.Set(self, N.sky, ref S[2], sky_38);
_ = J.Set(self, N.t, ref S[3], 0d);
Val h_40 = J.M((Val)new Three.Vector2(J.X(sunDir_39, ref S[4]), J.Z(sunDir_39, ref S[5])), N.normalize, ref S[6]);
_ = J.Set(self, N.azSun, ref S[9], Lib.Atan2(J.Yn(h_40, ref S[7]), J.Xn(h_40, ref S[8])));
_ = J.Set(self, N.dir, ref S[12], (Val)new Three.Vector3((Lib.Cos(J.Gn(self, N.azSun, ref S[10])) * Lib.Cos(ELEV_11)), Lib.Sin(ELEV_11), (Lib.Sin(J.Gn(self, N.azSun, ref S[11])) * Lib.Cos(ELEV_11))));
_ = J.M(J.Get(J.Get(J.Get(J.Get(sky_38, N.material, ref S[13]), N.uniforms, ref S[14]), N.uSun, ref S[15]), N.value, ref S[16]), N.copy, ref S[17], J.Get(self, N.dir, ref S[18]));
Val early_41(Val m_46, double ro_47) { _ = J.Set(m_46, N.renderOrder, ref S[19], ro_47);
_ = J.Set(m_46, N.frustumCulled, ref S[20], false);
_ = J.Set(J.Get(m_46, N.userData, ref S[22]), N.global, ref S[23], true);
_ = J.M(scene_37, N.add, ref S[24], m_46);
return m_46;
}
Val blendOver_42 = J.O(L0, false, Three.CustomBlending, Three.SrcAlphaFactor, Three.OneMinusSrcAlphaFactor, false, false);
_ = J.Set(self, N.corona, ref S[25], early_41((Val)new Three.Mesh((Val)new Three.PlaneGeometry(1d, 1d), (Val)new Three.MeshBasicMaterial(J.O(L1, radial_15(J.A(J.A(0d, "rgba(255,255,255,1)"), J.A(0.25d, "rgba(255,255,255,0.45)"), J.A(0.6d, "rgba(255,255,255,0.12)"), J.A(1d, "rgba(255,255,255,0)"))), false, Three.AdditiveBlending, false, false))), (-9d)));
_ = J.Set(self, N.disc, ref S[26], early_41((Val)new Three.Mesh((Val)new Three.PlaneGeometry(1d, 1d), (Val)new Three.MeshBasicMaterial((Val)J.O0().Put(N.map, radial_15(J.A(J.A(0d, "rgba(255,255,255,1)"), J.A(0.62d, "rgba(235,235,235,1)"), J.A(0.8d, "rgba(200,200,200,1)"), J.A(0.86d, "rgba(255,255,255,0)"), J.A(1d, "rgba(255,255,255,0)")))).Spread(blendOver_42))), (-8d)));
_ = J.Set(self, N.gloam, ref S[27], early_41((Val)new Three.Mesh((Val)new Three.PlaneGeometry(1d, 1d), (Val)new Three.MeshBasicMaterial((Val)J.O0().Put(N.map, radial_15(J.A(J.A(0d, "rgba(255,255,255,1)"), J.A(0.7d, "rgba(255,255,255,0.97)"), J.A(0.92d, "rgba(255,255,255,0.5)"), J.A(1d, "rgba(255,255,255,0)")))).Put(N.color, 2233904d).Spread(blendOver_42))), (-7.9d)));
_ = J.Set(self, N.mapPos, ref S[34], J.F1((_3, id_48) => { if (J.Eq(id_48, (Val)("sun"))) { return (Val)new Three.Vector2(0d, 0d);
}
Val w_49 = J.M(M_voyage.WORLDS_16, N.find, ref S[28], J.F1((_4, x_50) => (Val)(J.Eq(J.Get(x_50, N.id, ref S[29]), id_48))));
return (Val)new Three.Vector2((Lib.Cos(J.N(J.Get(w_49, N.a, ref S[30]))) * J.Gn(w_49, N.r, ref S[31])), (Lib.Sin(J.N(J.Get(w_49, N.a, ref S[32]))) * J.Gn(w_49, N.r, ref S[33])));
}));
glowTex_43 = radial_15(J.A(J.A(0d, "rgba(255,255,255,0.8)"), J.A(0.35d, "rgba(255,255,255,0.25)"), J.A(1d, "rgba(255,255,255,0)")));
_ = J.Set(self, N.planets, ref S[57], J.M(M_voyage.WORLDS_16, N.map, ref S[35], J.F2((_5, w_51, i_52) => { Val g_53 = (Val)new Three.Group();
_ = J.Set(J.Get(g_53, N.userData, ref S[37]), N.global, ref S[38], true);
_ = J.M(scene_37, N.add, ref S[39], g_53);
Val mat_54 = (Val)new Three.MeshLambertMaterial(J.O(L2, J.Get(w_51, N.col, ref S[40]), 0d, false, false));
Val ball_55 = (Val)new Three.Mesh((Val)new Three.SphereGeometry(1d, 24d, 16d), mat_54);
_ = J.Set(ball_55, N.renderOrder, ref S[41], (-7d));
_ = J.Set(ball_55, N.frustumCulled, ref S[42], false);
_ = J.M(g_53, N.add, ref S[43], ball_55);
Val halo_56 = (Val)new Three.Mesh((Val)new Three.PlaneGeometry(1d, 1d), (Val)new Three.MeshBasicMaterial(J.O(L3, glowTex_43, J.Get(w_51, N.col, ref S[44]), false, Three.AdditiveBlending, false, false)));
_ = J.Set(halo_56, N.renderOrder, ref S[45], (-8d));
_ = J.Set(halo_56, N.frustumCulled, ref S[46], false);
_ = J.M(g_53, N.add, ref S[47], halo_56);
Val ring_57 = (Val)new Three.Mesh((Val)new Three.RingGeometry(1.5d, 1.9d, 48d), (Val)new Three.MeshBasicMaterial(J.O(L4, 16769184d, Three.DoubleSide, false, false)));
_ = J.Set(ring_57, N.renderOrder, ref S[48], (-6d));
_ = J.Set(ring_57, N.frustumCulled, ref S[49], false);
_ = J.Set(J.Get(ring_57, N.rotation, ref S[51]), N.x, ref S[52], (1.2d + ((J.N(i_52) % 3d) * 0.15d)));
_ = J.M(g_53, N.add, ref S[53], ring_57);
return J.O(L5, w_51, g_53, ball_55, mat_54, halo_56, ring_57, (0.12d + (0.2d * J.N(J.C(rng_16((Val)((31d + (J.N(i_52) * 17d)))))))), J.M(M_keepsakes.WORLDS_11, N.find, ref S[54], J.F1((_6, x_58) => (Val)(J.Eq(J.Get(x_58, N.id, ref S[55]), J.Get(w_51, N.id, ref S[56]))))));
})));
Val groups_44 = (Val)J.O0();
{ Arr t5 = J.It(M_world.ISLANDS_116); for (int it5 = 0; it5 < t5.n; it5++) { Val isl_59 = t5.a[it5];
{ Val wid_60 = J.C(M_atlas.worldOfLevel_15, M_world.LEVEL_OF_120(J.Get(isl_59, N.id, ref S[58])));
_ = J.M((J.NN(out Val t6, J.GetK(groups_44, wid_60)) ? t6 : (Val)J.SetK(groups_44, wid_60, J.A())), N.push, ref S[59], isl_59);
} } }
_ = J.Set(self, N.make, ref S[60], (Val)J.O0());
_ = J.Set(self, N.ring, ref S[61], J.A());
double seed_45 = 7d;
{ Arr t7 = J.It(Lib.Object_entries(groups_44)); for (int it7 = 0; it7 < t7.n; it7++) { Val wid_61 = J.At(t7.a[it7], 0d);
Val isls_62 = J.At(t7.a[it7], 1d);
{ Val C_68 = default(Val);
double inner_70 = default(double);
double outer_71 = default(double);
double x0_63 = 1000000000d;
double x1_64 = (-1000000000d);
double z0_65 = 1000000000d;
double z1_66 = (-1000000000d);
double y_67 = 0d;
{ Arr t8 = J.It(isls_62); for (int it8 = 0; it8 < t8.n; it8++) { Val i_72 = t8.a[it8];
{ _ = (x0_63 = Lib.Min(x0_63, J.Gn(i_72, N.cx, ref S[62])));
_ = (x1_64 = Lib.Max(x1_64, J.Gn(i_72, N.cx, ref S[63])));
_ = (z0_65 = Lib.Min(z0_65, J.Gn(i_72, N.cz, ref S[64])));
_ = (z1_66 = Lib.Max(z1_66, J.Gn(i_72, N.cz, ref S[65])));
_ = (y_67 += J.Gn(i_72, N.cy, ref S[66]));
} } }
C_68 = (Val)new Three.Vector3(((x0_63 + x1_64) / 2d), (y_67 / J.Len(isls_62)), ((z0_65 + z1_66) / 2d));
double ext_69 = 0d;
{ Arr t9 = J.It(isls_62); for (int it9 = 0; it9 < t9.n; it9++) { Val i_73 = t9.a[it9];
{ _ = (ext_69 = Lib.Max(ext_69, (Lib.Hypot((J.Gn(i_73, N.cx, ref S[67]) - J.Xn(C_68, ref S[68])), (J.Gn(i_73, N.cz, ref S[69]) - J.Zn(C_68, ref S[70]))) + (J.N(J.Get(i_73, N.R, ref S[71])) * J.N((J.T(out Val t10, J.Get(i_73, N.S, ref S[72])) ? t10 : (Val)(1d)))))));
} } }
inner_70 = (ext_69 + 240d);
outer_71 = Lib.Min((inner_70 + 320d), (1420d - ext_69));
_ = J.SetK(J.Get(self, N.make, ref S[114]), wid_61, J.C(J.F1((_7, sd_74) => J.F0((_8) => { Val layer_75(double k_76, double n_77, double r0_78, double r1_79, double s0_80, double s1_81, Val seed_82) { Val R_83 = rng_16(seed_82);
Val parts_84 = J.A();
{ double j_92 = 0d;
for (; (j_92 < n_77); j_92++) { { double a_93 = ((((j_92 + (J.N(J.C(R_83)) * 0.7d)) / n_77) * Math.PI) * 2d);
double d_94 = (r0_78 + (J.N(J.C(R_83)) * (r1_79 - r0_78)));
double sc_95 = (s0_80 + (J.N(J.C(R_83)) * (s1_81 - s0_80)));
_ = shape_25(wid_61, parts_84, (J.Xn(C_68, ref S[74]) + (Lib.Cos(a_93) * d_94)), ((J.Yn(C_68, ref S[75]) - 20d) + (J.N(J.C(R_83)) * 50d)), (J.Zn(C_68, ref S[76]) + (Lib.Sin(a_93) * d_94)), sc_95, R_83);
} } }
Val geo_85 = Three.mergeGeometries(parts_84, false);
_ = J.M(parts_84, N.forEach, ref S[77], J.F1((_10, p_96) => J.M(p_96, N.dispose, ref S[78])));
Val nrm_86 = J.Get(J.Get(geo_85, N.attributes, ref S[79]), N.normal, ref S[80]);
Val pos_87 = J.Get(J.Get(geo_85, N.attributes, ref S[81]), N.position, ref S[82]);
Val own_88 = J.Get(J.Get(geo_85, N.attributes, ref S[83]), N.aFar, ref S[84]);
Val col_89 = Lib.New_Float32Array((J.N(J.Get(pos_87, N.count, ref S[85])) * 3d));
Val L_90 = J.M((Val)new Three.Vector3(J.X(J.Get(self, N.dir, ref S[86]), ref S[87]), 0.75d, J.Z(J.Get(self, N.dir, ref S[88]), ref S[89])), N.normalize, ref S[90]);
{ double v_97 = 0d;
for (; (v_97 < J.N(J.Get(pos_87, N.count, ref S[92]))); v_97++) { { double lit_98 = (((J.N(J.M(nrm_86, N.getX, ref S[93], v_97)) * J.Xn(L_90, ref S[94])) + (J.N(J.M(nrm_86, N.getY, ref S[95], v_97)) * J.Yn(L_90, ref S[96]))) + (J.N(J.M(nrm_86, N.getZ, ref S[97], v_97)) * J.Zn(L_90, ref S[98])));
double up_99 = Lib.Max(0d, J.N(J.M(nrm_86, N.getY, ref S[99], v_97)));
double c_100 = (((0.8d + (0.3d * lit_98)) + (0.1d * up_99)) * J.N(J.M(own_88, N.getY, ref S[100], v_97)));
double haze_101 = (Math.Pow(Lib.Min(1d, Lib.Max(0d, J.N(J.M(own_88, N.getX, ref S[101], v_97)))), 1.3d) * ((J.N(J.M(own_88, N.getX, ref S[103], v_97)) > 0.8d) ? 1d : 0.9d));
double q_102 = (c_100 + (((1d / k_76) - c_100) * haze_101));
_ = J.SetK(col_89, (v_97 * 3d), (q_102 * (1d + (0.05d * lit_98))));
_ = J.SetK(col_89, ((v_97 * 3d) + 1d), q_102);
_ = J.SetK(col_89, ((v_97 * 3d) + 2d), (q_102 * (1d - (0.05d * lit_98))));
} } }
_ = J.M(geo_85, N.setAttribute, ref S[104], "color", (Val)new Three.BufferAttribute(col_89, 3d));
_ = J.M(geo_85, N.deleteAttribute, ref S[105], "aFar");
Val m_91 = (Val)new Three.Mesh(geo_85, (Val)new Three.MeshBasicMaterial(J.O(L6, true, false)));
_ = J.Set(J.Get(m_91, N.userData, ref S[107]), N.global, ref S[108], true);
_ = J.Set(m_91, N.frustumCulled, ref S[109], false);
_ = J.Set(J.Get(m_91, N.userData, ref S[111]), N.k, ref S[112], k_76);
_ = J.M(scene_37, N.add, ref S[113], m_91);
return m_91;
}
return J.A(layer_75(0.6d, 9d, inner_70, (inner_70 + ((outer_71 - inner_70) * 0.4d)), 22d, 42d, J.Add(sd_74, (Val)(101d))), layer_75(0.8d, 12d, (inner_70 + ((outer_71 - inner_70) * 0.55d)), outer_71, 34d, 70d, J.Add(sd_74, (Val)(202d))));
})), seed_45));
_ = (seed_45 += 202d);
} } }
_ = J.Set(self, N.world, ref S[115], Val.Null);
return default(Val);
}
public static Val Backdrop_17_update(Val self, Val dt_103) { Val wid_107 = default(Val);
Val G_104 = J.Get(self, N.G, ref S[116]);
Val s_105 = J.Get(G_104, N.state, ref S[117]);
Val cam_106 = J.Get(G_104, N.camera, ref S[118]);
if (!J.T(cam_106)) { return default(Val);
}
_ = J.Set(self, N.t, ref S[120], J.Add(J.Get(self, N.t, ref S[119]), dt_103));
wid_107 = J.C(M_atlas.worldOfLevel_15, J.Get(G_104, N.level, ref S[121]));
if (!J.Eq(wid_107, J.Get(self, N.world, ref S[122]))) { { Arr t14 = J.It(J.Get(self, N.ring, ref S[123])); for (int it14 = 0; it14 < t14.n; it14++) { Val m_116 = t14.a[it14];
{ _ = J.M(m_116, N.removeFromParent, ref S[124]);
_ = J.M(J.Get(m_116, N.geometry, ref S[125]), N.dispose, ref S[126]);
_ = J.M(J.Get(m_116, N.material, ref S[127]), N.dispose, ref S[128]);
} } }
_ = J.Set(self, N.ring, ref S[130], (J.T(out Val t15, (J.Is1(out Val t16, J.Get(self, N.make, ref S[129])) && J.NN(out Val t17, J.GetK(t16, wid_107)) ? J.CS(t17, t16) : default(Val))) ? t15 : J.A()));
_ = J.Set(self, N.world, ref S[131], wid_107);
}
Val fog_108 = J.Get(J.Get(J.Get(G_104, N.scene, ref S[132]), N.fog, ref S[133]), N.color, ref S[134]);
{ Arr t18 = J.It(J.Get(self, N.ring, ref S[135])); for (int it18 = 0; it18 < t18.n; it18++) { Val m_117 = t18.a[it18];
{ _ = J.M(J.M(J.Get(J.Get(m_117, N.material, ref S[136]), N.color, ref S[137]), N.copy, ref S[138], fog_108), N.multiplyScalar, ref S[139], (J.N(J.Get(J.Get(m_117, N.userData, ref S[140]), N.k, ref S[141])) * (J.Eq(wid_107, (Val)("storm")) ? 1.35d : 1d)));
} } }
Val here_109 = J.M(self, N.mapPos, ref S[142], (J.Eq(wid_107, (Val)("sun")) ? (Val)("sun") : (J.T(J.M(M_voyage.WORLDS_16, N.some, ref S[143], J.F1((_12, w_118) => (Val)(J.Eq(J.Get(w_118, N.id, ref S[144]), wid_107))))) ? wid_107 : (Val)("wisp"))));
double bs_110 = Lib.Atan2((-J.Yn(here_109, ref S[145])), (-J.Xn(here_109, ref S[146])));
double dSun_111 = Lib.Max(J.N(J.M(here_109, N.length, ref S[147])), 10d);
double lit_112 = ((J.T(J.Get(s_105, N.sunEnd, ref S[148])) || J.T((J.NN(out Val t19, J.Get(s_105, N.sun, ref S[149])) ? J.Get(t19, N.given, ref S[150]) : default(Val)))) ? 1d : (0.22d + (0.42d * Lib.Min(1d, (J.N((J.T(out Val t20, (J.NN(out Val t21, J.Get(G_104, N.missions, ref S[151])) && J.NN(out Val t22, J.Get(t21, N.count, ref S[152])) ? J.CS(t22, t21) : default(Val))) ? t20 : (Val)(0d))) / 74d)))));
double pulse_113 = ((lit_112 < 1d) ? (1d + ((Lib.Sin((J.N(J.Get(self, N.t, ref S[153])) * 1.1d)) * 0.06d) * (1d - lit_112))) : 1d);
bool onSun_114 = J.Eq(wid_107, (Val)("sun"));
_ = J.Set(J.Get(self, N.disc, ref S[158]), N.visible, ref S[159], J.Set(J.Get(self, N.corona, ref S[156]), N.visible, ref S[157], !onSun_114));
_ = J.Set(J.Get(self, N.gloam, ref S[161]), N.visible, ref S[162], (!onSun_114 && (lit_112 < 1d)));
if (!onSun_114) { double r_119 = Lib.Min(90d, Lib.Max(30d, (2600d / dSun_111)));
_ = J.M(J.M(J.Get(J.Get(self, N.disc, ref S[163]), N.position, ref S[164]), N.copy, ref S[165], J.Get(cam_106, N.position, ref S[166])), N.addScaledVector, ref S[167], J.Get(self, N.dir, ref S[168]), (D_10 + 20d));
_ = J.M(J.Get(J.Get(self, N.corona, ref S[169]), N.position, ref S[170]), N.copy, ref S[171], J.Get(J.Get(self, N.disc, ref S[172]), N.position, ref S[173]));
_ = J.M(J.Get(J.Get(self, N.disc, ref S[174]), N.quaternion, ref S[175]), N.copy, ref S[176], J.Get(cam_106, N.quaternion, ref S[177]));
_ = J.M(J.Get(J.Get(self, N.corona, ref S[178]), N.quaternion, ref S[179]), N.copy, ref S[180], J.Get(cam_106, N.quaternion, ref S[181]));
_ = J.M(J.Get(J.Get(self, N.disc, ref S[182]), N.scale, ref S[183]), N.setScalar, ref S[184], (r_119 * 2d));
_ = J.M(J.Get(J.Get(self, N.corona, ref S[185]), N.scale, ref S[186]), N.setScalar, ref S[187], ((r_119 * (5d + (5d * lit_112))) * pulse_113));
_ = J.M(J.M(J.Get(J.Get(self, N.gloam, ref S[188]), N.position, ref S[189]), N.copy, ref S[190], J.Get(cam_106, N.position, ref S[191])), N.addScaledVector, ref S[192], J.Get(self, N.dir, ref S[193]), (D_10 + 10d));
_ = J.M(J.Get(J.Get(self, N.gloam, ref S[194]), N.quaternion, ref S[195]), N.copy, ref S[196], J.Get(cam_106, N.quaternion, ref S[197]));
_ = J.M(J.Get(J.Get(self, N.gloam, ref S[198]), N.scale, ref S[199]), N.setScalar, ref S[200], (((r_119 * 2d) * Lib.Max(0d, (0.86d - (0.5d * lit_112)))) * (2d - pulse_113)));
_ = J.M(J.M(J.Get(J.Get(J.Get(self, N.disc, ref S[201]), N.material, ref S[202]), N.color, ref S[203]), N.copy, ref S[204], J.M(J.M(J.M(cA_13, N.set, ref S[205], 16742970d), N.lerp, ref S[206], J.M(cB_14, N.set, ref S[207], 16762992d), Lib.Min(1d, (lit_112 * 1.3d))), N.lerp, ref S[208], J.M(cB_14, N.set, ref S[209], 16774360d), (Lib.Max(0d, (lit_112 - 0.6d)) * 2.5d))), N.multiplyScalar, ref S[210], pulse_113);
_ = J.M(J.M(J.Get(J.Get(J.Get(self, N.corona, ref S[211]), N.material, ref S[212]), N.color, ref S[213]), N.copy, ref S[214], J.M(J.M(cA_13, N.set, ref S[215], 9056280d), N.lerp, ref S[216], J.M(cB_14, N.set, ref S[217], 16756816d), lit_112)), N.multiplyScalar, ref S[218], (0.25d + (0.55d * lit_112)));
}
if (J.T(J.Get(J.Get(J.Get(J.Get(self, N.sky, ref S[219]), N.material, ref S[220]), N.uniforms, ref S[221]), N.uSunK, ref S[222]))) { _ = J.Set(J.Get(J.Get(J.Get(J.Get(self, N.sky, ref S[227]), N.material, ref S[228]), N.uniforms, ref S[229]), N.uSunK, ref S[230]), N.value, ref S[231], (onSun_114 ? 0d : lit_112));
}
Val wonderPlanet_115 = (J.NN(out Val t29, J.Get(G_104, N.wonders, ref S[232])) && J.NN(out Val t28, J.Get(t29, N.planet, ref S[233])) ? J.Get(t28, N.visible, ref S[234]) : default(Val));
{ Arr t30 = J.It(J.Get(self, N.planets, ref S[235])); for (int it30 = 0; it30 < t30.n; it30++) { Val p_120 = t30.a[it30];
{ Val id_121 = J.Get(J.Get(p_120, N.w, ref S[236]), N.id, ref S[237]);
Val show_122 = (J.T(out Val t31, (J.T(out Val t32, (Val)(!J.Eq(id_121, wid_107))) ? (J.T(J.GetK(M_keepsakes.KNOWN_12, id_121)) ? J.CS(J.GetK(J.Tmp(out Val t33, M_keepsakes.KNOWN_12), id_121), t33, s_105) : (Val)(!!J.T((J.NN(out Val t34, J.Get(s_105, N.wonders, ref S[238])) ? J.GetK(t34, id_121) : default(Val))))) : t32)) ? (Val)(!(J.Eq(id_121, (Val)("cinder")) && J.T(wonderPlanet_115))) : t31);
_ = J.Set(J.Get(p_120, N.g, ref S[240]), N.visible, ref S[241], show_122);
if (!J.T(show_122)) { continue;
}
Val q_123 = J.M(self, N.mapPos, ref S[242], id_121);
double bj_124 = Lib.Atan2((J.Yn(q_123, ref S[243]) - J.Yn(here_109, ref S[244])), (J.Xn(q_123, ref S[245]) - J.Xn(here_109, ref S[246])));
double dist_125 = Lib.Max(8d, J.N(J.M(q_123, N.distanceTo, ref S[247], here_109)));
double az_126 = (J.Gn(self, N.azSun, ref S[248]) + (bj_124 - bs_110));
double el_127 = J.Gn(p_120, N.elev, ref S[249]);
_ = J.M(tmp_12, N.set, ref S[250], (Lib.Cos(az_126) * Lib.Cos(el_127)), Lib.Sin(el_127), (Lib.Sin(az_126) * Lib.Cos(el_127)));
_ = J.M(J.M(J.Get(J.Get(p_120, N.g, ref S[251]), N.position, ref S[252]), N.copy, ref S[253], J.Get(cam_106, N.position, ref S[254])), N.addScaledVector, ref S[255], tmp_12, D_10);
double r_128 = Lib.Min(34d, Lib.Max(7d, ((J.N(J.Get(J.Get(p_120, N.w, ref S[256]), N.size, ref S[257])) * 520d) / dist_125)));
_ = J.M(J.Get(J.Get(p_120, N.g, ref S[258]), N.scale, ref S[259]), N.setScalar, ref S[260], r_128);
_ = J.M(J.Get(J.Get(p_120, N.halo, ref S[261]), N.quaternion, ref S[262]), N.copy, ref S[263], J.Get(cam_106, N.quaternion, ref S[264]));
_ = J.M(J.Get(J.Get(p_120, N.halo, ref S[265]), N.scale, ref S[266]), N.setScalar, ref S[267], 4.2d);
bool awake_129 = !!J.T((J.NN(out Val t36, J.Get(p_120, N.hall, ref S[268])) && J.NN(out Val t37, J.Get(t36, N.awake, ref S[269])) ? J.CS(t37, t36, s_105) : default(Val)));
bool beaten_130 = !!J.T((J.NN(out Val t38, J.Get(p_120, N.hall, ref S[270])) && J.NN(out Val t39, J.Get(t38, N.guard, ref S[271])) ? J.CS(t39, t38, s_105) : default(Val)));
_ = J.M(J.Get(J.Get(p_120, N.mat, ref S[272]), N.color, ref S[273]), N.set, ref S[274], J.Get(J.Get(p_120, N.w, ref S[275]), N.col, ref S[276]));
if (!awake_129) { _ = J.M(J.Get(J.Get(p_120, N.mat, ref S[277]), N.color, ref S[278]), N.lerp, ref S[279], J.M(cB_14, N.set, ref S[280], 13160672d), 0.6d);
}
_ = J.M(J.M(J.Get(J.Get(p_120, N.mat, ref S[281]), N.emissive, ref S[282]), N.copy, ref S[283], J.Get(J.Get(p_120, N.mat, ref S[284]), N.color, ref S[285])), N.multiplyScalar, ref S[286], (awake_129 ? 0.35d : 0.45d));
_ = J.Set(J.Get(p_120, N.halo, ref S[288]), N.visible, ref S[289], true);
_ = J.M(J.M(J.Get(J.Get(J.Get(p_120, N.halo, ref S[290]), N.material, ref S[291]), N.color, ref S[292]), N.copy, ref S[293], J.Get(J.Get(p_120, N.mat, ref S[294]), N.color, ref S[295])), N.multiplyScalar, ref S[296], (awake_129 ? 1d : 0.3d));
_ = J.Set(J.Get(p_120, N.ring, ref S[300]), N.visible, ref S[301], (beaten_130 || !!(J.T(J.Get(J.Get(p_120, N.w, ref S[298]), N.ring, ref S[299])) && awake_129)));
_ = J.Set(J.Tmp(out Val t43, J.Get(J.Get(p_120, N.ball, ref S[302]), N.rotation, ref S[303])), N.y, ref S[305], (J.Yn(t43, ref S[304]) + (J.N(dt_103) * 0.05d)));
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
public static Val rng_16(Val seed_33) { double a_34 = default(double);
a_34 = (double)((uint)J.I(J.N(seed_33)) >> (J.I(0d) & 31));
return J.F0((_15) => { _ = (a_34 = (double)(J.I((a_34 + 1831565813d)) | J.I(0d)));
double t_35 = Lib.Imul((double)(J.I(a_34) ^ J.I((double)((uint)J.I(a_34) >> (J.I(15d) & 31)))), (double)(J.I(1d) | J.I(a_34)));
_ = (t_35 = (double)(J.I((t_35 + Lib.Imul((double)(J.I(t_35) ^ J.I((double)((uint)J.I(t_35) >> (J.I(7d) & 31)))), (double)(J.I(61d) | J.I(t_35))))) ^ J.I(t_35)));
return (Val)(((double)((uint)J.I((double)(J.I(t_35) ^ J.I((double)((uint)J.I(t_35) >> (J.I(14d) & 31))))) >> (J.I(0d) & 31)) / 4294967296d));
});
}
public static double H3_18(double x_131, double y_132, double z_133) { double s_134 = (Lib.Sin((((x_131 * 127.1d) + (y_132 * 311.7d)) + (z_133 * 74.7d))) * 43758.5453d);
return (s_134 - Math.Floor(s_134));
}
public static double ease_19(double t_135) => ((t_135 * t_135) * (3d - (2d * t_135)));
public static double noise_20(double x_136, double y_137, double z_138) { double i_139 = Math.Floor(x_136);
double j_140 = Math.Floor(y_137);
double k_141 = Math.Floor(z_138);
double u_142 = ease_19((x_136 - i_139));
double v_143 = ease_19((y_137 - j_140));
double w_144 = ease_19((z_138 - k_141));
double m_145(double a_146, double b_147, double t_148) => (a_146 + ((b_147 - a_146) * t_148));
return ((m_145(m_145(m_145(H3_18(i_139, j_140, k_141), H3_18((i_139 + 1d), j_140, k_141), u_142), m_145(H3_18(i_139, (j_140 + 1d), k_141), H3_18((i_139 + 1d), (j_140 + 1d), k_141), u_142), v_143), m_145(m_145(H3_18(i_139, j_140, (k_141 + 1d)), H3_18((i_139 + 1d), j_140, (k_141 + 1d)), u_142), m_145(H3_18(i_139, (j_140 + 1d), (k_141 + 1d)), H3_18((i_139 + 1d), (j_140 + 1d), (k_141 + 1d)), u_142), v_143), w_144) * 2d) - 1d);
}
public static Val rock_21(double r_149, double up_150, double down_151, double seed_152) { double N_153 = Lib.Round((44d * J.N(FINE_9)));
Val pos_154 = J.A();
Val idx_155 = J.A();
double ring_156(double a_163, double f_164, double k_165) => noise_20(((Lib.Cos(a_163) * f_164) + seed_152), (Lib.Sin(a_163) * f_164), k_165);
double rim_157(double a_166) => (r_149 * ((1d + (0.2d * ring_156(a_166, 1.6d, 3d))) + (0.1d * ring_156(a_166, 5d, 8d))));
Val top_158 = J.A(0d, 0.3d, 0.55d, 0.78d, 0.92d, 1d);
Val low_159 = J.A(J.A(0.03d, 1.03d), J.A(0.1d, 0.97d), J.A(0.17d, 0.98d), J.A(0.26d, 0.82d), J.A(0.36d, 0.76d), J.A(0.47d, 0.56d), J.A(0.6d, 0.43d), J.A(0.74d, 0.25d), J.A(0.88d, 0.12d), J.A(1d, 0.02d));
Val tips_160 = J.M(J.A(0d, 1d, 2d, 3d), N.map, ref S[315], J.F1((_23, k_167) => { double a_168 = ((J.N(k_167) * 1.7d) + seed_152);
double d_169 = (0.3d + (0.32d * H3_18(J.N(k_167), seed_152, 1d)));
return J.A((Lib.Cos(a_168) * d_169), (Lib.Sin(a_168) * d_169), (0.55d + (0.6d * H3_18(seed_152, J.N(k_167), 2d))));
}));
{ Arr t45 = J.It(top_158); for (int it45 = 0; it45 < t45.n; it45++) { Val t_170 = t45.a[it45];
{ { double i_171 = 0d;
for (; (i_171 < N_153); i_171++) { { double a_172 = ((i_171 / N_153) * 6.283185d);
double d_173 = (rim_157(a_172) * J.N(t_170));
double x_174 = (Lib.Cos(a_172) * d_173);
double z_175 = (Lib.Sin(a_172) * d_173);
_ = J.M(pos_154, N.push, ref S[316], x_174, (((up_150 * (1d - (J.N(t_170) * J.N(t_170)))) * (0.7d + (0.9d * noise_20((((x_174 / r_149) * 2.4d) + seed_152), ((z_175 / r_149) * 2.4d), 1d)))) + (((up_150 * 0.35d) * ring_156(a_172, 2.5d, 5d)) * J.N(t_170))), z_175);
} } }
} } }
{ Arr t46 = J.It(low_159); for (int it46 = 0; it46 < t46.n; it46++) { Val t_176 = J.At(t46.a[it46], 0d);
Val w_177 = J.At(t46.a[it46], 1d);
{ { double i_178 = 0d;
for (; (i_178 < N_153); i_178++) { { double a_179 = ((i_178 / N_153) * 6.283185d);
double c_180 = Lib.Cos(a_179);
double s_181 = Lib.Sin(a_179);
double k_182 = (J.N(w_177) * ((1d + (0.26d * noise_20(((c_180 * 2.8d) + seed_152), (s_181 * 2.8d), (J.N(t_176) * 5d)))) + (0.12d * noise_20(((c_180 * 6d) + seed_152), (s_181 * 6d), (J.N(t_176) * 9d)))));
double x_183 = (c_180 * k_182);
double z_184 = (s_181 * k_182);
double hang_185 = 0d;
{ Arr t47 = J.It(tips_160); for (int it47 = 0; it47 < t47.n; it47++) { Val px_186 = J.At(t47.a[it47], 0d);
Val pz_187 = J.At(t47.a[it47], 1d);
Val h_188 = J.At(t47.a[it47], 2d);
{ _ = (hang_185 = Lib.Max(hang_185, (J.N(h_188) * Lib.Max(0d, (1d - (Lib.Hypot((x_183 - J.N(px_186)), (z_184 - J.N(pz_187))) / 0.55d))))));
} } }
_ = J.M(pos_154, N.push, ref S[317], (x_183 * rim_157(a_179)), ((-down_151) * (((J.N(t_176) * 0.62d) + ((hang_185 * 0.75d) * ease_19(Lib.Min(1d, (J.N(t_176) * 1.6d))))) + (0.05d * noise_20((c_180 * 5d), ((s_181 * 5d) + seed_152), (J.N(t_176) * 6d))))), (z_184 * rim_157(a_179)));
} } }
} } }
double M_161 = (J.Len(top_158) + J.Len(low_159));
{ double j_189 = 0d;
for (; ((j_189 + 1d) < M_161); j_189++) { { { double i_190 = 0d;
for (; (i_190 < N_153); i_190++) { { double p_191 = ((j_189 * N_153) + i_190);
double n_192 = ((j_189 * N_153) + ((i_190 + 1d) % N_153));
_ = J.M(idx_155, N.push, ref S[318], p_191, n_192, (n_192 + N_153), p_191, (n_192 + N_153), (p_191 + N_153));
} } }
} } }
Val g_162 = (Val)new Three.BufferGeometry();
_ = J.M(g_162, N.setAttribute, ref S[319], "position", (Val)new Three.Float32BufferAttribute(pos_154, 3d));
_ = J.M(g_162, N.setIndex, ref S[320], idx_155);
_ = J.M(g_162, N.computeVertexNormals, ref S[321]);
return g_162;
}
public static Val worn_22(Val geo_193, Val leaf_194) { Val p_195 = (J.T(out Val t48, J.Get(geo_193, N.parameters, ref S[322])) ? t48 : (Val)J.O0());
Val T_196 = J.Get(geo_193, N.type, ref S[323]);
Val g_197 = geo_193;
double amp_198 = 0.1d;
Val size_199 = (Val)(1d);
if ((J.Eq(T_196, (Val)("CylinderGeometry")) || J.Eq(T_196, (Val)("ConeGeometry")))) { Val rt_204 = (J.NN(out Val t49, J.Get(p_195, N.radiusTop, ref S[324])) ? t49 : (Val)(0d));
Val rb_205 = (J.NN(out Val t50, J.Get(p_195, N.radiusBottom, ref S[325])) ? t50 : J.Get(p_195, N.radius, ref S[326]));
double R_206 = Lib.Max(J.N(rt_204), J.N(rb_205));
bool big_207 = (J.N(J.Get(p_195, N.radialSegments, ref S[328])) > 4d);
_ = (g_197 = (Val)new Three.CylinderGeometry(Lib.Max(J.N(rt_204), (R_206 * 0.03d)), Lib.Max(J.N(rb_205), (R_206 * 0.03d)), J.Get(p_195, N.height, ref S[329]), (big_207 ? Lib.Max(8d, Lib.Round((18d * J.N(FINE_9)))) : 6d), Lib.Min(12d, Lib.Max(3d, Lib.Round((((J.Gn(p_195, N.height, ref S[330]) / R_206) * 2.5d) * J.N(FINE_9)))))));
_ = (size_199 = (Val)(R_206));
_ = (amp_198 = (big_207 ? 0.13d : 0d));
} else if (J.Eq(T_196, (Val)("SphereGeometry"))) { _ = (g_197 = (Val)new Three.SphereGeometry(J.Get(p_195, N.radius, ref S[331]), Lib.Round((18d * J.N(FINE_9))), Lib.Round((11d * J.N(FINE_9))), J.Get(p_195, N.phiStart, ref S[332]), J.Get(p_195, N.phiLength, ref S[333]), J.Get(p_195, N.thetaStart, ref S[334]), J.Get(p_195, N.thetaLength, ref S[335])));
_ = (size_199 = J.Get(p_195, N.radius, ref S[336]));
_ = (amp_198 = (J.T(leaf_194) ? 0.16d : 0.05d));
} else if ((J.Eq(T_196, (Val)("DodecahedronGeometry")) || J.Eq(T_196, (Val)("IcosahedronGeometry")))) { _ = (g_197 = (Val)new Three.SphereGeometry(J.Get(p_195, N.radius, ref S[337]), Lib.Round((18d * J.N(FINE_9))), Lib.Round((12d * J.N(FINE_9)))));
_ = (size_199 = J.Get(p_195, N.radius, ref S[338]));
_ = (amp_198 = 0.17d);
} else if (J.Eq(T_196, (Val)("TorusGeometry"))) { _ = (g_197 = (Val)new Three.TorusGeometry(J.Get(p_195, N.radius, ref S[339]), J.Get(p_195, N.tube, ref S[340]), 8d, 30d, J.Get(p_195, N.arc, ref S[341])));
_ = (size_199 = J.Get(p_195, N.tube, ref S[342]));
_ = (amp_198 = 0.1d);
} else if (J.Eq(T_196, (Val)("BoxGeometry"))) { return geo_193;
}




if (!J.Eq(g_197, geo_193)) { _ = J.M(geo_193, N.computeBoundingBox, ref S[343]);
_ = J.M(g_197, N.computeBoundingBox, ref S[344]);
Val a_208 = J.Get(geo_193, N.boundingBox, ref S[345]);
Val b_209 = J.Get(g_197, N.boundingBox, ref S[346]);
_ = J.M(g_197, N.scale, ref S[347], 1d, ((J.Yn(J.Get(a_208, N.max, ref S[348]), ref S[349]) - J.Yn(J.Get(a_208, N.min, ref S[350]), ref S[351])) / (J.Yn(J.Get(b_209, N.max, ref S[352]), ref S[353]) - J.Yn(J.Get(b_209, N.min, ref S[354]), ref S[355]))), 1d);
_ = J.M(geo_193, N.dispose, ref S[356]);
}
Val q_200 = J.Get(J.Get(g_197, N.attributes, ref S[357]), N.position, ref S[358]);
double o_201 = (H3_18(J.N(size_199), (J.T(out double t51, J.Gn(p_195, N.height, ref S[359])) ? t51 : 1d), 1d) * 50d);
if (J.T(amp_198)) { { double i_210 = 0d;
for (; (i_210 < J.N(J.Get(q_200, N.count, ref S[361]))); i_210++) { { double x_211 = J.N(J.M(q_200, N.getX, ref S[362], i_210));
double y_212 = J.N(J.M(q_200, N.getY, ref S[363], i_210));
double z_213 = J.N(J.M(q_200, N.getZ, ref S[364], i_210));
double f_214 = (1.7d / J.N(size_199));
double n_215 = (noise_20(((x_211 * f_214) + o_201), ((y_212 * f_214) * 0.7d), (z_213 * f_214)) + (0.5d * noise_20(((x_211 * f_214) * 2.4d), (((y_212 * f_214) * 2.4d) + o_201), ((z_213 * f_214) * 2.4d))));
double l_216 = (J.T(out double t52, Lib.Hypot(x_211, z_213)) ? t52 : 1d);
_ = J.M(q_200, N.setXYZ, ref S[365], i_210, (x_211 + ((((x_211 / l_216) * n_215) * amp_198) * J.N(size_199))), (y_212 + (J.T(leaf_194) ? (((n_215 * amp_198) * J.N(size_199)) * 0.7d) : 0d)), (z_213 + ((((z_213 / l_216) * n_215) * amp_198) * J.N(size_199))));
} } }
}
_ = J.M(g_197, N.computeVertexNormals, ref S[366]);
Val N_202 = J.Get(J.Get(g_197, N.attributes, ref S[367]), N.normal, ref S[368]);
Val w_203 = (J.Eq(T_196, (Val)("TorusGeometry")) ? (Val)(0d) : (J.T(out Val t53, J.Get(J.Get(g_197, N.parameters, ref S[369]), N.radialSegments, ref S[370])) ? t53 : J.Get(J.Get(g_197, N.parameters, ref S[371]), N.widthSegments, ref S[372])));
if (J.T(w_203)) { { Val i_217 = (Val)(0d);
for (; (J.Lt(J.Add(i_217, w_203), J.Get(N_202, N.count, ref S[374])) && (J.N(i_217) < (J.N(J.Add(w_203, (Val)(1d))) * J.N(J.Add((J.T(out Val t55, J.Get(J.Get(g_197, N.parameters, ref S[377]), N.heightSegments, ref S[378])) ? t55 : (Val)(1d)), (Val)(1d)))))); _ = (i_217 = J.Add(i_217, J.Add(w_203, (Val)(1d))))) { { double x_218 = (J.N(J.M(N_202, N.getX, ref S[379], i_217)) + J.N(J.M(N_202, N.getX, ref S[380], J.Add(i_217, w_203))));
double y_219 = (J.N(J.M(N_202, N.getY, ref S[381], i_217)) + J.N(J.M(N_202, N.getY, ref S[382], J.Add(i_217, w_203))));
double z_220 = (J.N(J.M(N_202, N.getZ, ref S[383], i_217)) + J.N(J.M(N_202, N.getZ, ref S[384], J.Add(i_217, w_203))));
double l_221 = (J.T(out double t56, Lib.Hypot(x_218, y_219, z_220)) ? t56 : 1d);
_ = J.M(N_202, N.setXYZ, ref S[385], i_217, (x_218 / l_221), (y_219 / l_221), (z_220 / l_221));
_ = J.M(N_202, N.setXYZ, ref S[386], J.Add(i_217, w_203), (x_218 / l_221), (y_219 / l_221), (z_220 / l_221));
} } }
}
return g_197;
}
public static Val crystal_23(double r_222, double h_223, double tip_224) { Val g_225 = Three.mergeGeometries(J.A(J.M((Val)new Three.CylinderGeometry(r_222, (r_222 * 0.8d), h_223, 6d), N.toNonIndexed, ref S[387]), J.M(J.M((Val)new Three.ConeGeometry(r_222, tip_224, 6d), N.translate, ref S[388], 0d, ((h_223 / 2d) + (tip_224 / 2d)), 0d), N.toNonIndexed, ref S[389])));
_ = J.M(g_225, N.computeVertexNormals, ref S[390]);
_ = J.M(g_225, N.setIndex, ref S[391], (Val)J.A0().AddAll(J.M(Lib.Array(J.Get(J.Get(J.Get(g_225, N.attributes, ref S[392]), N.position, ref S[393]), N.count, ref S[394])), N.keys, ref S[395])));
return g_225;
}
public static Val butte_24(double r_226, double h_227, double seed_228) { Val g_229 = (Val)new Three.CylinderGeometry(1d, 1d, h_227, 30d, 16d);
Val p_230 = J.Get(J.Get(g_229, N.attributes, ref S[396]), N.position, ref S[397]);
{ double i_231 = 0d;
for (; (i_231 < J.N(J.Get(p_230, N.count, ref S[399]))); i_231++) { { double x_232 = J.N(J.M(p_230, N.getX, ref S[400], i_231));
double y_233 = J.N(J.M(p_230, N.getY, ref S[401], i_231));
double z_234 = J.N(J.M(p_230, N.getZ, ref S[402], i_231));
double t_235 = ((y_233 / h_227) + 0.5d);
double l_236 = Lib.Hypot(x_232, z_234);
if ((l_236 < 0.01d)) { continue;
}
double c_237 = (x_232 / l_236);
double s_238 = (z_234 / l_236);
double b_239 = ((t_235 * 4d) + (0.7d * noise_20(((c_237 * 1.5d) + seed_228), (s_238 * 1.5d), 1d)));
double n_240 = Math.Floor(b_239);
double f_241 = ease_19(Lib.Min(1d, Lib.Max(0d, (((b_239 - n_240) - 0.7d) / 0.3d))));
double w_242 = ((1.25d - (0.17d * (n_240 + f_241))) + (0.5d * Lib.Max(0d, (0.3d - t_235))));
double k_243 = ((r_226 * w_242) * ((1d + (0.17d * noise_20(((c_237 * 1.7d) + seed_228), (s_238 * 1.7d), n_240))) + (0.08d * noise_20((c_237 * 6d), ((s_238 * 6d) + seed_228), (t_235 * 3d)))));
_ = J.M(p_230, N.setXYZ, ref S[403], i_231, (c_237 * k_243), (y_233 + ((t_235 > 0.99d) ? ((h_227 * 0.03d) * noise_20((c_237 * 2d), (s_238 * 2d), seed_228)) : 0d)), (s_238 * k_243));
} } }
_ = J.M(g_229, N.computeVertexNormals, ref S[404]);
return g_229;
}
public static Val shape_25(Val wid_244, Val parts_245, double x_246, double y_247, double z_248, double sc_249, Val R_250) { Val put_251 = default(Val);
Val stands_252 = default(Val);
double shade_253 = default(double);
put_251 = J.FN((_28, v28) => { Val geo_258 = J.Arg(v28, 0);
Val px_259 = J.Arg(v28, 1);
Val py_260 = J.Arg(v28, 2);
Val pz_261 = J.Arg(v28, 3);
Val rx_262 = J.Def(J.Arg(v28, 4)) ? J.Arg(v28, 4) : (Val)(0d);
Val rz_263 = J.Def(J.Arg(v28, 5)) ? J.Arg(v28, 5) : (Val)(0d);
Val ry_264 = J.Def(J.Arg(v28, 6)) ? J.Arg(v28, 6) : (Val)(0d);
_ = J.M(geo_258, N.rotateX, ref S[405], rx_262);
_ = J.M(geo_258, N.rotateZ, ref S[406], rz_263);
_ = J.M(geo_258, N.rotateY, ref S[407], ry_264);
_ = J.M(geo_258, N.translate, ref S[408], px_259, py_260, pz_261);
Val p_265 = J.Get(J.Get(geo_258, N.attributes, ref S[409]), N.position, ref S[410]);
Val a_266 = Lib.New_Float32Array((J.N(J.Get(p_265, N.count, ref S[411])) * 2d));
_ = J.M(geo_258, N.computeBoundingBox, ref S[412]);
double feet_267 = (J.T(stands_252) ? Lib.Max(12d, (-J.Yn(J.Get(J.Get(geo_258, N.boundingBox, ref S[413]), N.min, ref S[414]), ref S[415]))) : (sc_249 * 1.6d));
{ double i_268 = 0d;
for (; (i_268 < J.N(J.Get(p_265, N.count, ref S[417]))); i_268++) { { _ = J.SetK(a_266, (i_268 * 2d), (J.T(stands_252) ? (1.15d - ((J.N(J.M(p_265, N.getY, ref S[418], i_268)) + feet_267) / feet_267)) : ((-J.N(J.M(p_265, N.getY, ref S[419], i_268))) / feet_267)));
_ = J.SetK(a_266, ((i_268 * 2d) + 1d), shade_253);
} } }
_ = J.M(geo_258, N.setAttribute, ref S[420], "aFar", (Val)new Three.BufferAttribute(a_266, 2d));
_ = J.M(geo_258, N.deleteAttribute, ref S[421], "uv");
_ = J.M(geo_258, N.translate, ref S[422], x_246, y_247, z_248);
_ = J.M(parts_245, N.push, ref S[423], geo_258);
return default(Val);
});
stands_252 = J.M(J.A("cap", "prism", "rime", "cinder", "dune", "tide", "bub", "echo"), N.includes, ref S[424], wid_244);
shade_253 = 1d;
Val add_254(Val[] v29) { Val geo_269 = J.Arg(v29, 0);
Val at_270 = J.Rest(v29, 1);
Val p_271 = J.Get(geo_269, N.parameters, ref S[425]);
if (((J.Eq(J.Get(geo_269, N.type, ref S[426]), (Val)("CylinderGeometry")) && (J.N(J.Get(p_271, N.radiusTop, ref S[429])) > (J.N(J.Get(p_271, N.radiusBottom, ref S[430])) * 1.8d))) && (J.N(J.Get(p_271, N.radiusTop, ref S[432])) > (sc_249 * 0.5d)))) { _ = J.M(geo_269, N.dispose, ref S[433]);
_ = (shade_253 = 0.92d);
_ = J.C(put_251, rock_21((J.N(J.Get(p_271, N.radiusTop, ref S[434])) * 1.12d), (sc_249 * 0.1d), (sc_249 * 1.25d), (J.N(J.C(R_250)) * 90d)), J.At(at_270, 0d), J.Add(J.At(at_270, 1d), (Val)((J.Gn(p_271, N.height, ref S[435]) / 2d))), J.At(at_270, 2d));
_ = (shade_253 = 1d);
return default(Val);
}
_ = J.CSN(put_251, default(Val), J.A0().Add(worn_22(geo_269, default(Val))).AddAll(at_270));
return default(Val);
}
Val crown_255(double r_272, double px_273, double py_274, double pz_275) { _ = (shade_253 = 0.84d);
_ = J.C(put_251, worn_22((Val)new Three.SphereGeometry(r_272, 8d, 6d), (Val)(true)), px_273, py_274, pz_275);
_ = (shade_253 = 1d);
return default(Val);
}
Val pine_256(double r_276, double h_277, double px_278, double py_279, double pz_280) { _ = (shade_253 = 0.84d);
{ double j_281 = 0d;
for (; (j_281 < 3d); j_281++) { { _ = J.C(put_251, worn_22((Val)new Three.ConeGeometry((r_276 * (1d - (j_281 * 0.24d))), (h_277 * 0.5d), 8d), default(Val)), px_278, (py_279 + (h_277 * (0.25d + (j_281 * 0.24d)))), pz_280);
} } }
_ = (shade_253 = 1d);
return default(Val);
}
Val isle_257(double trees_282) { double sd_283 = (J.N(J.C(R_250)) * 90d);
_ = J.C(put_251, rock_21(sc_249, (sc_249 * 0.2d), (sc_249 * (1d + (J.N(J.C(R_250)) * 0.7d))), sd_283), 0d, 0d, 0d);
if ((J.N(J.C(R_250)) < 0.6d)) { double a_284 = (J.N(J.C(R_250)) * 6.283d);
double r_285 = (sc_249 * (0.16d + (J.N(J.C(R_250)) * 0.14d)));
_ = J.C(put_251, rock_21(r_285, (r_285 * 0.3d), (r_285 * 1.6d), (sd_283 + 5d)), ((Lib.Cos(a_284) * sc_249) * 1.45d), ((sc_249 * (J.N(J.C(R_250)) - 0.6d)) * 0.7d), ((Lib.Sin(a_284) * sc_249) * 1.45d));
}
if ((J.T(trees_282) && (J.N(J.C(R_250)) < 0.6d))) { double h_286 = (sc_249 * (0.35d + (J.N(J.C(R_250)) * 0.35d)));
double a_287 = (J.N(J.C(R_250)) * 6.283d);
_ = (shade_253 = 0.94d);
_ = J.C(put_251, worn_22((Val)new Three.CylinderGeometry((sc_249 * 0.13d), (sc_249 * 0.3d), h_286, 8d), default(Val)), ((Lib.Cos(a_287) * sc_249) * 0.4d), ((sc_249 * 0.05d) + (h_286 / 2d)), ((Lib.Sin(a_287) * sc_249) * 0.4d));
_ = (shade_253 = 1d);
}
{ double k_288 = 0d;
for (; (k_288 < (trees_282 * 3d)); k_288++) { { double a_289 = (J.N(J.C(R_250)) * 6.283d);
double d_290 = ((J.N(J.C(R_250)) * sc_249) * 0.75d);
double h_291 = (sc_249 * (0.24d + (J.N(J.C(R_250)) * 0.24d)));
double px_292 = (Lib.Cos(a_289) * d_290);
double pz_293 = (Lib.Sin(a_289) * d_290);
double py_294 = ((sc_249 * 0.13d) * (1d - Math.Pow((d_290 / sc_249), 2d)));
if ((J.N(J.C(R_250)) < 0.45d)) { _ = pine_256((sc_249 * 0.1d), h_291, px_292, py_294, pz_293);
} else { _ = crown_255((sc_249 * (0.09d + (J.N(J.C(R_250)) * 0.07d))), px_292, (py_294 + (h_291 * 0.4d)), pz_293);
}
} } }
return default(Val);
}
if (J.Eq(wid_244, (Val)("cap"))) { double h_295 = (sc_249 * (1d + (J.N(J.C(R_250)) * 1.4d)));
{ Arr t57 = J.It(((J.N(J.C(R_250)) < 0.65d) ? J.A(J.A(0d, 1d, 1d), J.A(0.75d, 0.55d, 0.6d)) : J.A(J.A(0d, 1d, 1d)))); for (int it57 = 0; it57 < t57.n; it57++) { Val x1_296 = J.At(t57.a[it57], 0d);
Val k_297 = J.At(t57.a[it57], 1d);
Val q_298 = J.At(t57.a[it57], 2d);
{ _ = add_254(new Val[] { (Val)new Three.CylinderGeometry(((sc_249 * 0.13d) * J.N(q_298)), ((sc_249 * 0.24d) * J.N(q_298)), ((h_295 * J.N(k_297)) + 60d), 9d), (sc_249 * J.N(x1_296)), (((h_295 * J.N(k_297)) - 60d) / 2d), ((sc_249 * J.N(x1_296)) * 0.4d) });
_ = (shade_253 = 0.9d);
Val g_299 = (Val)new Three.SphereGeometry(((sc_249 * 0.66d) * J.N(q_298)), 24d, 12d, 0d, 6.2832d, 0d, 1.75d);
Val p_300 = J.Get(J.Get(g_299, N.attributes, ref S[436]), N.position, ref S[437]);
{ double i_301 = 0d;
for (; (i_301 < J.N(J.Get(p_300, N.count, ref S[439]))); i_301++) { { if ((J.N(J.M(p_300, N.getY, ref S[441], i_301)) < 0d)) { _ = J.M(p_300, N.setY, ref S[442], i_301, (J.N(J.M(p_300, N.getY, ref S[443], i_301)) * 1.4d));
}
} } }
_ = J.M(g_299, N.scale, ref S[444], 1d, 0.62d, 1d);
_ = J.M(g_299, N.computeVertexNormals, ref S[445]);
_ = J.C(put_251, g_299, (sc_249 * J.N(x1_296)), ((h_295 * J.N(k_297)) - (sc_249 * 0.05d)), ((sc_249 * J.N(x1_296)) * 0.4d));
_ = (shade_253 = 1d);
} } }
} else if (J.Eq(wid_244, (Val)("prism"))) { double n_302 = (4d + Math.Floor((J.N(J.C(R_250)) * 3d)));
{ double k_303 = 0d;
for (; (k_303 < n_302); k_303++) { { bool main_304 = (k_303 == 0d);
double h_305 = (sc_249 * J.N((main_304 ? J.Add((Val)(2d), J.C(R_250)) : (Val)((0.7d + (J.N(J.C(R_250)) * 0.9d))))));
double r_306 = (sc_249 * (main_304 ? 0.17d : (0.07d + (J.N(J.C(R_250)) * 0.07d))));
Val a_307 = J.Add((Val)((k_303 * 2.4d)), J.C(R_250));
double d_308 = (main_304 ? 0d : (sc_249 * (0.2d + (J.N(J.C(R_250)) * 0.2d))));
_ = (shade_253 = (0.9d + (J.N(J.C(R_250)) * 0.2d)));
_ = J.C(put_251, crystal_23(r_306, h_305, (r_306 * 2.2d)), (Lib.Cos(J.N(a_307)) * d_308), ((h_305 / 2d) - 30d), (Lib.Sin(J.N(a_307)) * d_308), (main_304 ? 0d : (Lib.Sin(J.N(a_307)) * 0.35d)), (main_304 ? 0.08d : ((-Lib.Cos(J.N(a_307))) * 0.35d)));
} } }
_ = (shade_253 = 1d);
} else if (J.Eq(wid_244, (Val)("roll"))) { double h_309 = (sc_249 * (0.9d + (J.N(J.C(R_250)) * 0.8d)));
_ = add_254(new Val[] { (Val)new Three.ConeGeometry((sc_249 * 0.9d), h_309, 8d), 0d, ((h_309 / 2d) - (sc_249 * 0.1d)), 0d });
{ double k_310 = 0d;
for (; (k_310 < 2d); k_310++) { { _ = add_254(new Val[] { (Val)new Three.DodecahedronGeometry((sc_249 * (0.12d + (J.N(J.C(R_250)) * 0.1d))), 0d), (((J.N(J.C(R_250)) - 0.5d) * sc_249) * 1.4d), (sc_249 * 0.1d), (((J.N(J.C(R_250)) - 0.5d) * sc_249) * 1.4d) });
} } }
_ = isle_257(1d);
} else if (J.Eq(wid_244, (Val)("wool"))) { { double j_311 = 0d;
for (; (j_311 < 3d); j_311++) { { double r_312 = (sc_249 * (0.5d + (J.N(J.C(R_250)) * 0.4d)));
_ = add_254(new Val[] { J.M((Val)new Three.SphereGeometry(r_312, 9d, 6d, 0d, (Math.PI * 2d), 0d, (Math.PI / 2d)), N.scale, ref S[446], 1d, 0.45d, 1d), (((J.N(J.C(R_250)) - 0.5d) * sc_249) * 1.4d), ((-r_312) * 0.1d), (((J.N(J.C(R_250)) - 0.5d) * sc_249) * 0.6d) });
} } }
_ = add_254(new Val[] { (Val)new Three.CylinderGeometry((sc_249 * 1.1d), (sc_249 * 0.2d), ((sc_249 * 1.2d) + 40d), 9d), 0d, (((-sc_249) * 0.6d) - 20d), 0d });
} else if (J.Eq(wid_244, (Val)("gliss"))) { _ = add_254(new Val[] { (Val)new Three.CylinderGeometry((sc_249 * 0.9d), (sc_249 * 0.95d), (sc_249 * 0.08d), 14d), 0d, (sc_249 * 0.04d), 0d });
_ = add_254(new Val[] { (Val)new Three.ConeGeometry((sc_249 * 0.08d), (sc_249 * 0.6d), 6d), (sc_249 * 0.3d), (sc_249 * 0.3d), ((-sc_249) * 0.1d) });
{ double k_313 = 0d;
for (; (k_313 < 5d); k_313++) { { double b_314 = (sc_249 * (0.08d + (J.N(J.C(R_250)) * 0.06d)));
_ = add_254(new Val[] { (Val)new Three.BoxGeometry(b_314, b_314, b_314), (((J.N(J.C(R_250)) - 0.5d) * sc_249) * 1.2d), ((b_314 / 2d) + (sc_249 * 0.08d)), (((J.N(J.C(R_250)) - 0.5d) * sc_249) * 0.8d) });
} } }
_ = add_254(new Val[] { (Val)new Three.CylinderGeometry((sc_249 * 1d), (sc_249 * 0.3d), ((sc_249 * 1.1d) + 40d), 8d), 0d, (((-sc_249) * 0.55d) - 20d), 0d });
} else if (J.Eq(wid_244, (Val)("mum"))) { _ = add_254(new Val[] { (Val)new Three.CylinderGeometry((sc_249 * 0.35d), (sc_249 * 0.38d), (sc_249 * 0.4d), 12d), (sc_249 * 0.3d), (sc_249 * 0.2d), 0d });
{ double k_315 = 0d;
for (; (k_315 < 4d); k_315++) { { double h_316 = (sc_249 * (0.4d + (J.N(J.C(R_250)) * 0.3d)));
_ = add_254(new Val[] { (Val)new Three.CylinderGeometry((sc_249 * 0.015d), (sc_249 * 0.02d), h_316, 4d), (((J.N(J.C(R_250)) - 0.5d) * sc_249) * 1.4d), (h_316 / 2d), (((J.N(J.C(R_250)) - 0.5d) * sc_249) * 0.8d) });
} } }
_ = add_254(new Val[] { (Val)new Three.ConeGeometry((sc_249 * 0.09d), (sc_249 * 0.55d), 5d), ((-sc_249) * 0.45d), (sc_249 * 0.27d), (sc_249 * 0.2d) });
_ = add_254(new Val[] { (Val)new Three.CylinderGeometry((sc_249 * 1d), (sc_249 * 0.3d), ((sc_249 * 1.1d) + 40d), 8d), 0d, (((-sc_249) * 0.55d) - 20d), 0d });
} else if (J.Eq(wid_244, (Val)("span"))) { { double k_317 = 0d;
for (; (k_317 < 3d); k_317++) { { double h_318 = (sc_249 * (0.5d + (J.N(J.C(R_250)) * 0.6d)));
double x_319 = (((J.N(J.C(R_250)) - 0.5d) * sc_249) * 1.4d);
double z_320 = (((J.N(J.C(R_250)) - 0.5d) * sc_249) * 0.8d);
_ = add_254(new Val[] { (Val)new Three.CylinderGeometry((sc_249 * 0.12d), (sc_249 * 0.2d), h_318, 6d), x_319, (h_318 / 2d), z_320 });
_ = add_254(new Val[] { (Val)new Three.BoxGeometry((sc_249 * 0.03d), (sc_249 * 0.03d), (sc_249 * 1.2d)), x_319, (h_318 + (sc_249 * 0.08d)), z_320 });
} } }
_ = add_254(new Val[] { (Val)new Three.CylinderGeometry((sc_249 * 1d), (sc_249 * 0.3d), ((sc_249 * 1.1d) + 40d), 8d), 0d, (((-sc_249) * 0.55d) - 20d), 0d });
} else if (J.Eq(wid_244, (Val)("sway"))) { { double k_321 = 0d;
for (; (k_321 < 4d); k_321++) { { double h_322 = (sc_249 * (0.8d + (J.N(J.C(R_250)) * 0.5d)));
double r_323 = (sc_249 * (0.05d + (J.N(J.C(R_250)) * 0.03d)));
double x_324 = (((J.N(J.C(R_250)) - 0.5d) * sc_249) * 1.3d);
double z_325 = (((J.N(J.C(R_250)) - 0.5d) * sc_249) * 0.8d);
_ = add_254(new Val[] { (Val)new Three.CylinderGeometry((r_323 * 0.6d), r_323, h_322, 8d), x_324, (h_322 / 2d), z_325 });
double cr_326 = (sc_249 * (0.2d + (J.N(J.C(R_250)) * 0.08d)));
_ = crown_255(cr_326, x_324, h_322, z_325);
_ = crown_255((cr_326 * 0.7d), (x_324 + (cr_326 * 0.8d)), (h_322 - (cr_326 * 0.3d)), z_325);
_ = crown_255((cr_326 * 0.7d), (x_324 - (cr_326 * 0.7d)), (h_322 - (cr_326 * 0.2d)), (z_325 + (cr_326 * 0.4d)));
} } }
_ = add_254(new Val[] { (Val)new Three.CylinderGeometry((sc_249 * 1d), (sc_249 * 0.25d), ((sc_249 * 1.1d) + 40d), 9d), 0d, (((-sc_249) * 0.55d) - 20d), 0d });
} else if (J.Eq(wid_244, (Val)("slip"))) { { double k_327 = 0d;
for (; (k_327 < 3d); k_327++) { { double h_328 = (sc_249 * (0.35d + (J.N(J.C(R_250)) * 0.3d)));
double r_329 = (sc_249 * (0.16d + (J.N(J.C(R_250)) * 0.08d)));
double x_330 = (((J.N(J.C(R_250)) - 0.5d) * sc_249) * 1.2d);
double z_331 = (((J.N(J.C(R_250)) - 0.5d) * sc_249) * 0.8d);
_ = add_254(new Val[] { (Val)new Three.CylinderGeometry((r_329 * 0.35d), r_329, h_328, 10d), x_330, (h_328 / 2d), z_331 });
_ = add_254(new Val[] { (Val)new Three.CylinderGeometry((r_329 * 0.22d), (r_329 * 0.3d), (h_328 * 0.5d), 8d), x_330, (h_328 * 1.2d), z_331 });
} } }
_ = add_254(new Val[] { (Val)new Three.CylinderGeometry((sc_249 * 1d), (sc_249 * 0.25d), ((sc_249 * 1.1d) + 40d), 9d), 0d, (((-sc_249) * 0.55d) - 20d), 0d });
} else if (J.Eq(wid_244, (Val)("lode"))) { { double k_332 = 0d;
for (; (k_332 < 4d); k_332++) { { double h_333 = (sc_249 * (0.5d + (J.N(J.C(R_250)) * 0.7d)));
double w_334 = (sc_249 * (0.12d + (J.N(J.C(R_250)) * 0.08d)));
_ = add_254(new Val[] { (Val)new Three.BoxGeometry(w_334, h_333, (w_334 * 0.7d)), (((J.N(J.C(R_250)) - 0.5d) * sc_249) * 1.3d), ((h_333 / 2d) - (sc_249 * 0.05d)), (((J.N(J.C(R_250)) - 0.5d) * sc_249) * 0.8d), 0d, ((J.N(J.C(R_250)) - 0.5d) * 0.25d), (J.N(J.C(R_250)) * 3d) });
} } }
_ = add_254(new Val[] { (Val)new Three.CylinderGeometry((sc_249 * 1d), (sc_249 * 0.2d), ((sc_249 * 1.1d) + 40d), 9d), 0d, (((-sc_249) * 0.55d) - 20d), 0d });
} else if (J.Eq(wid_244, (Val)("trun"))) { double h1_335 = (sc_249 * (0.5d + (J.N(J.C(R_250)) * 0.3d)));
_ = isle_257(1d);
_ = add_254(new Val[] { (Val)new Three.CylinderGeometry((sc_249 * 0.3d), (sc_249 * 0.55d), h1_335, 7d), ((-sc_249) * 0.15d), (h1_335 / 2d), 0d });
{ double k_336 = 0d;
for (; (k_336 < 2d); k_336++) { { double w_337 = (sc_249 * (0.6d + (J.N(J.C(R_250)) * 0.4d)));
_ = add_254(new Val[] { (Val)new Three.BoxGeometry(w_337, (sc_249 * 0.06d), (sc_249 * 0.08d)), (((J.N(J.C(R_250)) - 0.5d) * sc_249) * 0.6d), (h1_335 * (0.3d + (J.N(J.C(R_250)) * 0.4d))), (((J.N(J.C(R_250)) - 0.5d) * sc_249) * 0.6d), 0d, (J.N(J.C(R_250)) * 3d) });
} } }
} else if (J.Eq(wid_244, (Val)("weir"))) { double h1_338 = (sc_249 * (0.5d + (J.N(J.C(R_250)) * 0.4d)));
_ = add_254(new Val[] { (Val)new Three.CylinderGeometry((sc_249 * 0.9d), sc_249, h1_338, 9d), 0d, (h1_338 / 2d), 0d });
_ = add_254(new Val[] { (Val)new Three.CylinderGeometry((sc_249 * 0.5d), (sc_249 * 0.6d), (h1_338 * 0.8d), 9d), (((J.N(J.C(R_250)) - 0.5d) * sc_249) * 0.3d), (h1_338 * 1.4d), (((J.N(J.C(R_250)) - 0.5d) * sc_249) * 0.3d) });
_ = add_254(new Val[] { (Val)new Three.CylinderGeometry((sc_249 * 0.95d), (sc_249 * 0.2d), ((sc_249 * 1.2d) + 40d), 9d), 0d, (((-sc_249) * 0.6d) - 20d), 0d });
} else if (J.Eq(wid_244, (Val)("tind"))) { _ = isle_257(0d);
{ double k_339 = 0d;
for (; (k_339 < 4d); k_339++) { { double a_340 = (J.N(J.C(R_250)) * 6.283d);
double d_341 = ((sc_249 * J.N(J.C(R_250))) * 0.5d);
_ = add_254(new Val[] { (Val)new Three.ConeGeometry((sc_249 * (0.08d + (J.N(J.C(R_250)) * 0.06d))), (sc_249 * (0.2d + (J.N(J.C(R_250)) * 0.25d))), 5d), (Lib.Cos(a_340) * d_341), (sc_249 * 0.3d), (Lib.Sin(a_340) * d_341) });
} } }
} else if (J.Eq(wid_244, (Val)("year"))) { _ = isle_257(0d);
{ double k_342 = 0d;
for (; (k_342 < 5d); k_342++) { { double a_343 = (J.N(J.C(R_250)) * 6.283d);
double d_344 = ((sc_249 * J.N(J.C(R_250))) * 0.6d);
double h_345 = (sc_249 * (0.25d + (J.N(J.C(R_250)) * 0.3d)));
_ = add_254(new Val[] { (Val)new Three.CylinderGeometry((sc_249 * 0.03d), (sc_249 * 0.05d), h_345, 5d), (Lib.Cos(a_343) * d_344), ((sc_249 * 0.18d) + (h_345 / 2d)), (Lib.Sin(a_343) * d_344) });
_ = crown_255((sc_249 * (0.12d + (J.N(J.C(R_250)) * 0.07d))), (Lib.Cos(a_343) * d_344), ((sc_249 * 0.18d) + h_345), (Lib.Sin(a_343) * d_344));
} } }
} else if (J.Eq(wid_244, (Val)("ring"))) { _ = isle_257(1d);
{ double k_346 = 0d;
for (; (k_346 < 3d); k_346++) { { double a_347 = (J.N(J.C(R_250)) * 6.283d);
double d_348 = (sc_249 * (0.1d + (J.N(J.C(R_250)) * 0.5d)));
double h_349 = (sc_249 * (0.3d + (J.N(J.C(R_250)) * 0.4d)));
_ = add_254(new Val[] { (Val)new Three.BoxGeometry((sc_249 * 0.12d), h_349, (sc_249 * 0.08d)), (Lib.Cos(a_347) * d_348), ((sc_249 * 0.18d) + (h_349 / 2d)), (Lib.Sin(a_347) * d_348) });
} } }
if ((J.N(J.C(R_250)) < 0.7d)) { _ = add_254(new Val[] { (Val)new Three.TorusGeometry((sc_249 * 0.32d), (sc_249 * 0.07d), 5d, 14d), (((J.N(J.C(R_250)) - 0.5d) * sc_249) * 0.6d), (sc_249 * 0.5d), (((J.N(J.C(R_250)) - 0.5d) * sc_249) * 0.6d), 0d, 0d, (J.N(J.C(R_250)) * 3d) });
}
} else if (J.Eq(wid_244, (Val)("tee"))) { _ = isle_257(1d);
if ((J.N(J.C(R_250)) < 0.6d)) { double h_350 = (sc_249 * (0.8d + (J.N(J.C(R_250)) * 0.5d)));
double a_351 = (J.N(J.C(R_250)) * 6.283d);
_ = add_254(new Val[] { (Val)new Three.CylinderGeometry((sc_249 * 0.07d), (sc_249 * 0.12d), h_350, 6d), (sc_249 * 0.2d), ((sc_249 * 0.18d) + (h_350 / 2d)), 0d });
{ double k_352 = 0d;
for (; (k_352 < 2d); k_352++) { { _ = add_254(new Val[] { (Val)new Three.BoxGeometry((sc_249 * 0.06d), (h_350 * 0.9d), (sc_249 * 0.02d)), (sc_249 * 0.2d), ((sc_249 * 0.18d) + (h_350 * 0.92d)), (sc_249 * 0.1d), 0d, (((k_352 * Math.PI) / 2d) + a_351), 0d });
} } }
}
} else if ((J.Eq(wid_244, (Val)("tide")) || J.Eq(wid_244, (Val)("bub")))) { double h_353 = ((sc_249 * (1d + (J.N(J.C(R_250)) * 1.1d))) + 60d);
double w_354 = (sc_249 * (0.22d + (J.N(J.C(R_250)) * 0.16d)));
_ = J.C(put_251, butte_24(w_354, h_353, (J.N(J.C(R_250)) * 90d)), 0d, ((h_353 / 2d) - 70d), 0d);
if ((J.N(J.C(R_250)) < 0.7d)) { _ = J.C(put_251, butte_24((w_354 * 0.4d), (h_353 * 0.72d), (J.N(J.C(R_250)) * 90d)), (w_354 * 2.1d), ((h_353 * 0.36d) - 70d), (w_354 * 0.6d));
}
if ((J.N(J.C(R_250)) < 0.4d)) { _ = add_254(new Val[] { (Val)new Three.TorusGeometry((sc_249 * 0.5d), (sc_249 * 0.13d), 6d, 14d, (Math.PI * 0.95d)), (sc_249 * 0.55d), ((h_353 - 74d) - (sc_249 * 0.55d)), 0d });
}
} else if (J.Eq(wid_244, (Val)("rime"))) { { double k_355 = 0d;
for (; (k_355 < 3d); k_355++) { { double h_356 = (sc_249 * (1.2d + (J.N(J.C(R_250)) * 1.6d)));
_ = add_254(new Val[] { (Val)new Three.ConeGeometry((sc_249 * (0.4d + (J.N(J.C(R_250)) * 0.3d))), h_356, 7d), ((J.N(J.C(R_250)) - 0.5d) * sc_249), ((h_356 / 2d) - 25d), ((J.N(J.C(R_250)) - 0.5d) * sc_249) });
} } }
} else if (J.Eq(wid_244, (Val)("cinder"))) { double h_357 = (sc_249 * (0.9d + (J.N(J.C(R_250)) * 0.8d)));
_ = add_254(new Val[] { (Val)new Three.CylinderGeometry((sc_249 * 0.18d), (sc_249 * 0.9d), h_357, 9d), 0d, ((h_357 / 2d) - 30d), 0d });
} else if (J.Eq(wid_244, (Val)("dune"))) { double h_358 = (sc_249 * (0.6d + (J.N(J.C(R_250)) * 0.7d)));
double w_359 = (sc_249 * (0.5d + (J.N(J.C(R_250)) * 0.4d)));
_ = J.C(put_251, butte_24(w_359, (h_358 + 45d), (J.N(J.C(R_250)) * 90d)), 0d, ((h_358 - 45d) / 2d), 0d);
if ((J.N(J.C(R_250)) < 0.7d)) { _ = J.C(put_251, butte_24((sc_249 * 0.15d), ((h_358 * 0.8d) + 45d), (J.N(J.C(R_250)) * 90d)), (w_359 * 1.9d), (((h_358 * 0.8d) - 45d) / 2d), 0d);
}
} else if (J.Eq(wid_244, (Val)("clock"))) { if ((J.N(J.C(R_250)) < 0.5d)) { Val g_360 = (Val)new Three.TorusGeometry((sc_249 * 0.7d), (sc_249 * 0.1d), 5d, 18d);
_ = add_254(new Val[] { g_360, 0d, (sc_249 * 0.4d), 0d, 0d, 0d, (J.N(J.C(R_250)) * 3d) });
{ double k_361 = 0d;
for (; (k_361 < 8d); k_361++) { { double a_362 = ((k_361 / 8d) * 6.283d);
_ = add_254(new Val[] { (Val)new Three.BoxGeometry((sc_249 * 0.18d), (sc_249 * 0.18d), (sc_249 * 0.12d)), ((Lib.Cos(a_362) * sc_249) * 0.82d), ((sc_249 * 0.4d) + ((Lib.Sin(a_362) * sc_249) * 0.82d)), 0d });
} } }
} else { _ = isle_257(2d);
}
} else if (J.Eq(wid_244, (Val)("storm"))) { double L_363 = (sc_249 * (0.8d + (J.N(J.C(R_250)) * 0.5d)));
{ double k_364 = 0d;
for (; (k_364 < 26d); k_364++) { { double a_365 = (J.N(J.C(R_250)) * 6.283d);
double d_366 = Math.Sqrt(J.N(J.C(R_250)));
double tall_367 = ((Math.Pow((1d - d_366), 0.7d) * sc_249) * 1.05d);
double y_368 = (tall_367 * J.N(J.C(R_250)));
double r_369 = (sc_249 * ((0.13d + (0.17d * (1d - d_366))) + (0.05d * J.N(J.C(R_250)))));
_ = (shade_253 = (0.9d + ((0.12d * y_368) / sc_249)));
Val g_370 = worn_22((Val)new Three.SphereGeometry(r_369, 9d, 6d), (Val)(true));
Val q_371 = J.Get(J.Get(g_370, N.attributes, ref S[447]), N.position, ref S[448]);
{ double i_372 = 0d;
for (; (i_372 < J.N(J.Get(q_371, N.count, ref S[450]))); i_372++) { { if (((J.N(J.M(q_371, N.getY, ref S[452], i_372)) + y_368) < 0d)) { _ = J.M(q_371, N.setY, ref S[453], i_372, ((-y_368) + ((J.N(J.M(q_371, N.getY, ref S[454], i_372)) + y_368) * 0.25d)));
}
} } }
_ = J.M(g_370, N.computeVertexNormals, ref S[455]);
_ = J.C(put_251, g_370, ((Lib.Cos(a_365) * d_366) * L_363), y_368, (((Lib.Sin(a_365) * d_366) * L_363) * 0.7d));
} } }
_ = (shade_253 = 1d);
} else if (J.Eq(wid_244, (Val)("moon"))) { _ = J.C(put_251, rock_21((sc_249 * 0.55d), (sc_249 * 0.16d), (sc_249 * 0.5d), (J.N(J.C(R_250)) * 90d)), 0d, 0d, 0d, ((J.N(J.C(R_250)) - 0.5d) * 0.5d), ((J.N(J.C(R_250)) - 0.5d) * 0.5d));
if ((J.N(J.C(R_250)) < 0.6d)) { _ = J.C(put_251, rock_21((sc_249 * 0.2d), (sc_249 * 0.06d), (sc_249 * 0.22d), (J.N(J.C(R_250)) * 90d)), (sc_249 * 0.8d), (sc_249 * 0.2d), 0d);
}
} else if (J.Eq(wid_244, (Val)("bloom"))) { _ = isle_257(0d);
{ double k_373 = 0d;
for (; (k_373 < 3d); k_373++) { { double h_374 = (sc_249 * (0.6d + (J.N(J.C(R_250)) * 0.9d)));
double a_375 = (J.N(J.C(R_250)) * 6.283d);
double d_376 = ((J.N(J.C(R_250)) * sc_249) * 0.5d);
_ = add_254(new Val[] { (Val)new Three.CylinderGeometry((sc_249 * 0.03d), (sc_249 * 0.05d), h_374, 5d), (Lib.Cos(a_375) * d_376), ((sc_249 * 0.16d) + (h_374 / 2d)), (Lib.Sin(a_375) * d_376) });
_ = add_254(new Val[] { J.M((Val)new Three.SphereGeometry((sc_249 * 0.2d), 8d, 5d), N.scale, ref S[456], 1d, 0.35d, 1d), (Lib.Cos(a_375) * d_376), ((sc_249 * 0.16d) + h_374), (Lib.Sin(a_375) * d_376) });
} } }
} else if (J.Eq(wid_244, (Val)("echo"))) { double h_377 = (sc_249 * J.N(J.Add((Val)(1.2d), J.C(R_250))));
_ = add_254(new Val[] { (Val)new Three.CylinderGeometry((sc_249 * 0.2d), (sc_249 * 0.26d), (h_377 + 50d), 6d), ((-sc_249) * 0.4d), ((h_377 - 50d) / 2d), 0d });
_ = add_254(new Val[] { (Val)new Three.CylinderGeometry((sc_249 * 0.2d), (sc_249 * 0.26d), (h_377 + 50d), 6d), (sc_249 * 0.4d), ((h_377 - 50d) / 2d), 0d });
_ = add_254(new Val[] { (Val)new Three.BoxGeometry((sc_249 * 1.2d), (sc_249 * 0.18d), (sc_249 * 0.3d)), 0d, h_377, 0d });
} else { _ = isle_257((2d + Math.Floor((J.N(J.C(R_250)) * 3d))));
}
























return default(Val);
}
}
}
