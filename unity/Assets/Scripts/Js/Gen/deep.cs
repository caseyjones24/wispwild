// Written by unity/tools/translate from src/deep.js. Do not edit: change the browser game and run the tool again.
#pragma warning disable
using System;
using Unity.IL2CPP.CompilerServices;

namespace Wisp.Js {
[Il2CppSetOption(Option.NullChecks, false), Il2CppSetOption(Option.ArrayBoundsChecks, false)]
public static class M_deep {
static readonly Site[] S = new Site[1224];
static readonly Lit L0 = new Lit(N.a, N.b, N.w);
static readonly Lit L1 = new Lit(N.vertexColors, N.side);
static readonly Lit L2 = new Lit(N.color);
static readonly Lit L3 = new Lit(N.x, N.y, N.z, N.tx, N.tz);
static readonly Lit L4 = new Lit(N.x, N.z, N.r, N.top, N.bottom);
static readonly Lit L5 = new Lit(N.t, N.at, N.lv);
static readonly Lit L6 = new Lit(N.id, N.shore, N.c, N.yaw, N.dir);
static readonly Lit L7 = new Lit(N.a, N.b);
static readonly Lit L8 = new Lit(N.pos, N.at, N.fov);
static readonly Lit L9 = new Lit(N.n, N.color, N.speed, N.life, N.size, N.flat);
static readonly Lit L10 = new Lit(N.n, N.color, N.speed, N.life, N.size, N.up);
static readonly Lit L11 = new Lit(N.html, N.act);
static readonly Lit L12 = new Lit(N.x, N.y, N.z);
static readonly Lit L13 = new Lit(N.color, N.life, N.size);
public static Val v_17;
public static double HIGH_18;
public static double LOW_19;
public static double TH_20;
public static double SEG_21;
public static double LEN_22;
public static double HALF_23;
public static Val BOW_24;
public static Val GONE_25;
public static Val HATCH_26;
public static Val SLANT_27;
public static Val WHEEL_28;
public static readonly Cls Deep_29 = new Cls("Deep");
public static Val v2_30;
static Arr kept67;
static Arr kept68;
static Arr kept69;
internal static bool begun;
// As before the first start: nothing of the last one is held on to.
public static void Again() { begun = false; v_17 = default(Val); HIGH_18 = default(double); LOW_19 = default(double); TH_20 = default(double); SEG_21 = default(double); LEN_22 = default(double); HALF_23 = default(double); BOW_24 = default(Val); GONE_25 = default(Val); HATCH_26 = default(Val); SLANT_27 = default(Val); WHEEL_28 = default(Val); v2_30 = default(Val); }
public static void Init() { if (begun) return; begun = true;
M_world.Init();
M_shaders.Init();
M_fx.Init();
M_audio.Init();
M_input.Init();
M_kin.Init();
M_road.Init();
Main();
}
static Val Main() { Val self = default(Val);
v_17 = (Val)new Three.Vector3();
HIGH_18 = 1.45d;
LOW_19 = (-19.5d);
TH_20 = 0.96d;
SEG_21 = 12d;
LEN_22 = 12.5d;
HALF_23 = 4.6d;
BOW_24 = J.A(J.A("juniper", "It's all right. I've got this.", "Lark? I'm Juniper. I've been reading your letters. I hope that's okay.", "I know about Isa. I know about all of it. I'm so sorry nobody came.", "These are yours. You can have them back."), J.A("lark", "Oh.", "That's the kindest thing anyone's done for me in nineteen years."));
GONE_25 = J.A(J.A("juniper", "She was crying. She meant it. I know she meant it."), J.A("ember", "She TOOK them!"), J.A("juniper", "The letter said she'd let go."), J.A("ember", "Then the letter's wrong!"));
HATCH_26 = J.A(J.A("orrin", "Oh. Hello.", "Please be real. I only have the one goat joke."), J.A("ember", "Are you ORRIN? We thought you were dead!"), J.A("orrin", "So did I, for the first month. Then I got company.", "Is that noise what I think it is?"), J.A("ember", "It's the sea! It's coming back! Run!"));
SLANT_27 = J.A(J.A("juniper", "You're Orrin. You're really Orrin."), J.A("orrin", "What's left. Three years in a bucket. What did I miss?"), J.A("juniper", "We found your letter. The one in the clock. We did what it said."), J.A("orrin", "...", "I didn't write that."), J.A("juniper", "It's signed."), J.A("orrin", "There isn't a single joke in it.", "It slants left. That's Lark. She always smudged."), J.A("juniper", "I knew that writing. I've been reading it for weeks. I told myself I didn't."));
WHEEL_28 = J.A(J.A("ember", "Why did you break it, though?"), J.A("orrin", "She was keeping all of it. Every day a little more. I begged her.", "I thought if I cracked it, some would get out. I didn't know it would do that.", "Nobody's laughing. No. Fair enough."), J.A("ember", "Was she inside?"), J.A("orrin", "Yes."), J.A("orrin", "You're a bright little thing, aren't you? Where did Sable say she found...", "Is anybody hungry? I'm hungry. I've had nothing but seaweed for three years."));
Deep_29.Setup(default(Val));
Deep_29.ctor = (Fn)J.F1(Deep_29_ctor).o;
Deep_29.Getter(N.story, J.F0(Deep_29_get_story));
Deep_29.Getter(N.due, J.F0(Deep_29_get_due));
Deep_29.Getter(N.low, J.F0(Deep_29_get_low));
Deep_29.Method(N.next, J.F0(Deep_29_next));
Deep_29.Method(N.crossing, J.F0(Deep_29_crossing));
Deep_29.Method(N.moor, J.F0(Deep_29_moor));
Deep_29.Method(N.meet, J.F0(Deep_29_meet));
Deep_29.Method(N.show, J.F3(Deep_29_show));
Deep_29.Method(N.bow, J.F1(Deep_29_bow));
Deep_29.Method(N.sounded, J.F1(Deep_29_sounded));
Deep_29.Method(N.open, J.F0(Deep_29_open));
Deep_29.Method(N.run, J.F0(Deep_29_run));
Deep_29.Method(N.caught, J.F0(Deep_29_caught));
Deep_29.Method(N.up, J.F0(Deep_29_up));
Deep_29.Method(N.wheel, J.F0(Deep_29_wheel));
Deep_29.Method(N.aboard, J.F0(Deep_29_aboard));
Deep_29.Getter(N.near, J.F0(Deep_29_get_near));
Deep_29.Method(N.targets, J.F3(Deep_29_targets));
Deep_29.Method(N.fireAt, J.F2(Deep_29_fireAt));
Deep_29.Method(N.waterAt, J.F2(Deep_29_waterAt));
Deep_29.Method(N.gust, J.F0(Deep_29_gust));
Deep_29.Method(N.pound, J.F2(Deep_29_pound));
Deep_29.Method(N.solidHit, J.F1(Deep_29_solidHit));
Deep_29.Method(N.interact, J.F1(Deep_29_interact));
Deep_29.Method(N.update, J.F1(Deep_29_update));
v2_30 = (Val)new Three.Color();
return default(Val);
}
public static Val Deep_29_ctor(Val self, Val G_31) { Val pts_39 = default(Val);
_ = J.Set(self, N.G, ref S[0], G_31);
_ = J.Set(self, N.S, ref S[6], J.Set(J.Get(G_31, N.state, ref S[4]), N.deep, ref S[5], (Val)J.O0().Spread((J.T(out Val t2, J.Get(J.Get(G_31, N.state, ref S[2]), N.deep, ref S[3])) ? t2 : (Val)J.O0()))));
Val S_32 = J.Get(self, N.S, ref S[7]);
if (J.T(J.Get(J.Get(G_31, N.state, ref S[8]), N.heart12, ref S[9]))) { _ = J.Set(S_32, N.bow, ref S[13], J.Set(S_32, N.@out, ref S[12], J.Set(S_32, N.open, ref S[11], J.Set(S_32, N.done, ref S[10], 1d))));
}
_ = J.Set(self, N.t, ref S[14], 0d);
_ = J.Set(self, N.mode, ref S[15], Val.Null);
_ = J.Set(self, N.hot, ref S[16], 0d);
_ = J.Set(self, N.hits, ref S[17], 0d);
_ = J.Set(self, N.y, ref S[20], ((J.T(J.Get(S_32, N.@out, ref S[18])) && !J.T(J.Get(S_32, N.done, ref S[19]))) ? LOW_19 : HIGH_18));
_ = J.Set(self, N.said, ref S[21], (Val)J.O0());
Val lv_33(Val o_57) { _ = J.Set(J.Get(o_57, N.userData, ref S[23]), N.level, ref S[24], "tide");
_ = J.M(J.Get(G_31, N.scene, ref S[25]), N.add, ref S[26], o_57);
return o_57;
}
Val w_34 = J.Set(self, N.sea, ref S[27], lv_33(M_shaders.makeWater_36(300d)));
_ = J.Set(w_34, N.geometry, ref S[29], J.M((Val)new Three.RingGeometry(52d, 300d, 96d, 6d), N.rotateX, ref S[28], ((-Math.PI) / 2d)));
_ = J.Set(w_34, N.renderOrder, ref S[30], 2d);
_ = J.Set(J.Get(w_34, N.material, ref S[32]), N.side, ref S[33], Three.DoubleSide);
_ = J.M(J.Get(w_34, N.position, ref S[34]), N.set, ref S[35], J.X(M_world.TIDE_68, ref S[36]), (J.Yn(M_world.TIDE_68, ref S[37]) + J.Yn(self, ref S[38])), J.Z(M_world.TIDE_68, ref S[39]));
double dx_35 = Lib.Sin(TH_20);
double dz_36 = Lib.Cos(TH_20);
double r_37 = 0d;
Val last_38 = Val.Null;
{ for (; (r_37 < 90d); _ = (r_37 += 0.5d)) { { double x_58 = (J.Xn(M_world.TIDE_68, ref S[40]) + (dx_35 * r_37));
double z_59 = (J.Zn(M_world.TIDE_68, ref S[41]) + (dz_36 * r_37));
double y_60 = M_world.groundAt_145(x_58, z_59, (J.Yn(M_world.TIDE_68, ref S[42]) + 30d));
if ((y_60 == (-double.PositiveInfinity))) { break;
}
_ = (last_38 = (Val)new Three.Vector3(x_58, y_60, z_59));
} } }
pts_39 = J.Set(self, N.pts, ref S[46], J.A(J.M(J.M(last_38, N.clone, ref S[43]), N.addScaledVector, ref S[44], J.M(v_17, N.set, ref S[45], dx_35, 0d, dz_36), (-1.6d))));
_ = J.Set(J.At(pts_39, 0d), N.y, ref S[50], M_world.groundAt_145(J.Xn(J.At(pts_39, 0d), ref S[47]), J.Zn(J.At(pts_39, 0d), ref S[48]), (J.Yn(M_world.TIDE_68, ref S[49]) + 30d)));
_ = J.Set(self, N.top, ref S[52], J.M(J.At(pts_39, 0d), N.clone, ref S[51]));
double a_40 = TH_20;
{ double i_61 = 0d;
for (; (i_61 < SEG_21); i_61++) { { _ = (a_40 = (TH_20 + (Lib.Sin(((i_61 * 1.25d) + 0.4d)) * 0.62d)));
Val q_62 = J.At(pts_39, (J.Len(pts_39) - 1d));
_ = J.M(pts_39, N.push, ref S[53], (Val)new Three.Vector3((J.Xn(q_62, ref S[54]) + (Lib.Sin(a_40) * LEN_22)), ((i_61 == (SEG_21 - 1d)) ? J.Yn(q_62, ref S[55]) : (J.Yn(q_62, ref S[56]) - (J.T(i_61) ? 1.62d : 0.8d))), (J.Zn(q_62, ref S[57]) + (Lib.Cos(a_40) * LEN_22))));
} } }
{ double i_63 = 0d;
for (; (i_63 < SEG_21); i_63++) { { _ = J.M(M_world.ramps_156, N.push, ref S[58], J.O(L0, J.At(pts_39, i_63), J.At(pts_39, (i_63 + 1d)), HALF_23));
} } }
{ Val pos_64 = J.A();
Val col_65 = J.A();
Val idx_66 = J.A();
Val X_67 = J.A((-10d), (-7d), (-4.9d), (-1.6d), 1.6d, 4.9d, 7d, 10d);
Val Y_68 = J.A((-16d), (-3.4d), (-0.1d), 0d, 0d, (-0.1d), (-3.4d), (-16d));
Val sand_69 = (Val)new Three.Color(13153418d);
Val wet_70 = (Val)new Three.Color(9405544d);
Val rock_71 = (Val)new Three.Color(4871520d);
Val c_72 = (Val)new Three.Color();
double N_73 = (SEG_21 * 5d);
{ double i_76 = 0d;
for (; (i_76 <= N_73); i_76++) { { double s_77 = Lib.Min((SEG_21 - 0.0001d), (i_76 / 5d));
double k_78 = Math.Floor(s_77);
double f_79 = (s_77 - k_78);
Val A_80 = J.At(pts_39, k_78);
Val B_81 = J.At(pts_39, (k_78 + 1d));
Val pr_82 = J.At(pts_39, Lib.Max(0d, (k_78 - ((f_79 < 0.5d) ? 1d : 0d))));
Val nx_83 = J.At(pts_39, Lib.Min(SEG_21, (k_78 + ((f_79 < 0.5d) ? 1d : 2d))));
double tx_84 = (J.Xn(nx_83, ref S[59]) - J.Xn(pr_82, ref S[60]));
double tz_85 = (J.Zn(nx_83, ref S[61]) - J.Zn(pr_82, ref S[62]));
double L_86 = (J.T(out double t6, Lib.Hypot(tx_84, tz_85)) ? t6 : 1d);
{ double j_87 = 0d;
for (; (j_87 < 8d); j_87++) { { bool e_88 = ((((j_87 == 0d) || (j_87 == 7d)) || (j_87 == 1d)) || (j_87 == 6d));
double n_89 = (Lib.Sin(((i_76 * 2.1d) + (j_87 * 1.7d))) * (e_88 ? 0.9d : 0d));
_ = J.M(pos_64, N.push, ref S[63], ((J.Xn(A_80, ref S[64]) + ((J.Xn(B_81, ref S[65]) - J.Xn(A_80, ref S[66])) * f_79)) + ((tz_85 / L_86) * J.N(J.Add(J.At(X_67, j_87), (Val)(n_89))))), J.Add(J.Add((Val)((J.Yn(A_80, ref S[67]) + ((J.Yn(B_81, ref S[68]) - J.Yn(A_80, ref S[69])) * f_79))), J.At(Y_68, j_87)), (Val)((e_88 ? (n_89 * 0.6d) : 0d))), ((J.Zn(A_80, ref S[70]) + ((J.Zn(B_81, ref S[71]) - J.Zn(A_80, ref S[72])) * f_79)) - ((tx_84 / L_86) * J.N(J.Add(J.At(X_67, j_87), (Val)(n_89))))));
_ = J.M(J.M(c_72, N.copy, ref S[73], (e_88 ? rock_71 : wet_70)), N.lerp, ref S[74], sand_69, (e_88 ? 0.1d : (0.5d + (0.4d * Lib.Sin(((i_76 * 0.9d) + j_87))))));
_ = J.M(col_65, N.push, ref S[75], J.Get(c_72, N.r, ref S[76]), J.Get(c_72, N.g, ref S[77]), J.Get(c_72, N.b, ref S[78]));
} } }
if ((i_76 < N_73)) { { double j_90 = 0d;
for (; (j_90 < 7d); j_90++) { { double q_91 = ((i_76 * 8d) + j_90);
_ = J.M(idx_66, N.push, ref S[79], q_91, (q_91 + 1d), (q_91 + 8d), (q_91 + 1d), (q_91 + 9d), (q_91 + 8d));
} } }
}
} } }
Val g_74 = (Val)new Three.BufferGeometry();
_ = J.M(g_74, N.setAttribute, ref S[80], "position", (Val)new Three.Float32BufferAttribute(pos_64, 3d));
_ = J.M(g_74, N.setAttribute, ref S[81], "color", (Val)new Three.Float32BufferAttribute(col_65, 3d));
_ = J.M(g_74, N.setIndex, ref S[82], idx_66);
_ = J.M(g_74, N.computeVertexNormals, ref S[83]);
Val m_75 = lv_33((Val)new Three.Mesh(g_74, M_shaders.patchLit_16((Val)new Three.MeshLambertMaterial(J.O(L1, true, Three.DoubleSide)))));
_ = J.Set(m_75, N.receiveShadow, ref S[84], true);
_ = J.Set(J.Get(m_75, N.userData, ref S[86]), N.crisp, ref S[87], true);
_ = J.Set(self, N.bed, ref S[88], m_75);
}
Val wood_41 = M_shaders.patchLit_16((Val)new Three.MeshLambertMaterial(J.O(L2, 5193008d)));
Val weed_42 = M_shaders.patchLit_16((Val)new Three.MeshLambertMaterial(J.O(L2, 4164182d)));
Val coral_43 = M_shaders.patchLit_16((Val)new Three.MeshLambertMaterial(J.O(L2, 14184538d)));
Val iron_44 = M_shaders.patchLit_16((Val)new Three.MeshLambertMaterial(J.O(L2, 9067070d)));
Val along_45 = J.F1((_3, s_92) => { double k_93 = Lib.Min((SEG_21 - 1d), Math.Floor(J.N(s_92)));
double f_94 = (J.N(s_92) - k_93);
Val A_95 = J.At(pts_39, k_93);
Val B_96 = J.At(pts_39, (k_93 + 1d));
double L_97 = Lib.Hypot((J.Xn(B_96, ref S[89]) - J.Xn(A_95, ref S[90])), (J.Zn(B_96, ref S[91]) - J.Zn(A_95, ref S[92])));
return J.O(L3, (J.Xn(A_95, ref S[93]) + ((J.Xn(B_96, ref S[94]) - J.Xn(A_95, ref S[95])) * f_94)), (J.Yn(A_95, ref S[96]) + ((J.Yn(B_96, ref S[97]) - J.Yn(A_95, ref S[98])) * f_94)), (J.Zn(A_95, ref S[99]) + ((J.Zn(B_96, ref S[100]) - J.Zn(A_95, ref S[101])) * f_94)), ((J.Xn(B_96, ref S[102]) - J.Xn(A_95, ref S[103])) / L_97), ((J.Zn(B_96, ref S[104]) - J.Zn(A_95, ref S[105])) / L_97));
});
_ = J.Set(self, N.along, ref S[106], along_45);
{ double i_98 = 0d;
for (; (i_98 < 7d); i_98++) { { Val q_99 = J.C(along_45, (4.2d + (i_98 * 0.36d)));
Val m_100 = lv_33((Val)new Three.Mesh((Val)new Three.TorusGeometry((5.4d - (Math.Abs((i_98 - 3d)) * 0.35d)), 0.3d, 8d, 28d, (Math.PI * (((i_98 % 3d) == 1d) ? 0.72d : 1d))), wood_41));
_ = J.M(J.Get(m_100, N.position, ref S[107]), N.set, ref S[108], J.X(q_99, ref S[109]), (J.Yn(q_99, ref S[110]) - 0.5d), J.Z(q_99, ref S[111]));
_ = J.Set(J.Get(m_100, N.rotation, ref S[115]), N.y, ref S[116], Lib.Atan2(J.Gn(q_99, N.tx, ref S[113]), J.Gn(q_99, N.tz, ref S[114])));
_ = J.Set(m_100, N.castShadow, ref S[117], true);
} } }
{ Arr t9 = (kept67 ??= J.It(J.A(J.A(2.5d, 0d), J.A(7.4d, 0d), J.A(9.6d, 0d)))); for (int it9 = 0; it9 < t9.n; it9++) { Val s_101 = J.At(t9.a[it9], 0d);
Val off_102 = J.At(t9.a[it9], 1d);
{ Val q_103 = J.C(along_45, s_101);
Val m_104 = lv_33((Val)new Three.Mesh((Val)new Three.CylinderGeometry(0.34d, 0.45d, 9d, 10d), wood_41));
_ = J.M(J.Get(m_104, N.position, ref S[118]), N.set, ref S[119], J.X(q_103, ref S[120]), (J.Yn(q_103, ref S[121]) + 0.42d), J.Z(q_103, ref S[122]));
_ = J.M(J.Get(m_104, N.rotation, ref S[123]), N.set, ref S[124], (Math.PI / 2d), 0d, ((Math.PI / 2d) - Lib.Atan2(J.Gn(q_103, N.tx, ref S[125]), J.Gn(q_103, N.tz, ref S[126]))), "YXZ");
_ = J.M(J.Get(m_104, N.rotation, ref S[127]), N.set, ref S[128], 0d, Lib.Atan2(J.Gn(q_103, N.tx, ref S[129]), J.Gn(q_103, N.tz, ref S[130])), (Math.PI / 2d), "YXZ");
_ = J.Set(m_104, N.castShadow, ref S[131], true);
{ double j_105 = (-4d);
for (; (j_105 <= 4d); j_105++) { { _ = J.M(M_world.colliders_155, N.push, ref S[132], J.O(L4, J.Add((Val)((J.Xn(q_103, ref S[133]) + (J.Gn(q_103, N.tz, ref S[134]) * j_105))), off_102), (J.Zn(q_103, ref S[135]) - (J.Gn(q_103, N.tx, ref S[136]) * j_105)), 0.6d, (J.Yn(q_103, ref S[137]) + 0.75d), (J.Yn(q_103, ref S[138]) - 2d)));
} } }
} } }
{ double n_106 = 90d;
Val im_107 = lv_33((Val)new Three.InstancedMesh(J.M((Val)new Three.ConeGeometry(0.2d, 2.6d, 5d), N.translate, ref S[139], 0d, 1.3d, 0d), weed_42, n_106));
Val cm_108 = lv_33((Val)new Three.InstancedMesh((Val)new Three.IcosahedronGeometry(0.6d, 1d), coral_43, 40d));
Val m4_109 = (Val)new Three.Matrix4();
Val e_110 = (Val)new Three.Euler();
Val q4_111 = (Val)new Three.Quaternion();
Val sc_112 = (Val)new Three.Vector3();
{ double i_113 = 0d;
for (; (i_113 < (n_106 + 40d)); i_113++) { { Val q_114 = J.C(along_45, (0.7d + (((i_113 * 0.618d) % 1d) * (SEG_21 - 1.2d))));
double sd_115 = (J.T((i_113 % 2d)) ? 1d : (-1d));
double o_116 = (sd_115 * (3.7d + (((i_113 * 0.37d) % 1d) * 1.1d)));
double k_117 = (0.6d + (((i_113 * 0.73d) % 1d) * 0.8d));
_ = J.M(q4_111, N.setFromEuler, ref S[140], J.M(e_110, N.set, ref S[141], (Lib.Sin(i_113) * 0.3d), i_113, (Lib.Cos((i_113 * 2d)) * 0.3d)));
_ = J.M(m4_109, N.compose, ref S[142], J.M(v_17, N.set, ref S[143], (J.Xn(q_114, ref S[144]) + (J.Gn(q_114, N.tz, ref S[145]) * o_116)), (J.Yn(q_114, ref S[146]) - 0.1d), (J.Zn(q_114, ref S[147]) - (J.Gn(q_114, N.tx, ref S[148]) * o_116))), q4_111, J.M(sc_112, N.set, ref S[149], k_117, k_117, k_117));
if ((i_113 < n_106)) { _ = J.M(im_107, N.setMatrixAt, ref S[150], i_113, m4_109);
} else { _ = J.M(cm_108, N.setMatrixAt, ref S[151], (i_113 - n_106), m4_109);
}
} } }
_ = J.Set(im_107, N.castShadow, ref S[153], J.Set(cm_108, N.castShadow, ref S[152], true));
}
Val E_46 = J.At(pts_39, SEG_21);
Val q_47 = J.C(along_45, (SEG_21 - 0.35d));
Val g_48 = J.Set(self, N.bell, ref S[154], lv_33((Val)new Three.Group()));
_ = J.Set(self, N.at, ref S[158], (Val)new Three.Vector3(J.X(q_47, ref S[155]), J.Y(q_47, ref S[156]), J.Z(q_47, ref S[157])));
_ = J.M(J.Get(g_48, N.position, ref S[159]), N.copy, ref S[160], J.Get(self, N.at, ref S[161]));
_ = J.Set(J.Get(g_48, N.rotation, ref S[165]), N.y, ref S[166], Lib.Atan2((-J.Gn(q_47, N.tx, ref S[163])), (-J.Gn(q_47, N.tz, ref S[164]))));
Val dome_49 = (Val)new Three.Mesh((Val)new Three.LatheGeometry(J.M(J.A(J.A(2.5d, 0d), J.A(2.5d, 0.35d), J.A(2.2d, 0.4d), J.A(2.15d, 2.3d), J.A(1.75d, 3.5d), J.A(0.95d, 4.2d), J.A(0d, 4.4d)), N.map, ref S[167], J.F1((_4, p4_0) => { Val x_118 = J.At(p4_0, 0d);
Val y_119 = J.At(p4_0, 1d);
return (Val)new Three.Vector2(x_118, y_119); })), 36d), iron_44);
_ = J.Set(dome_49, N.castShadow, ref S[168], true);
_ = J.M(g_48, N.add, ref S[169], dome_49);
Val loop_50 = (Val)new Three.Mesh((Val)new Three.TorusGeometry(0.5d, 0.12d, 8d, 20d), iron_44);
_ = J.Set(J.Get(loop_50, N.position, ref S[171]), N.y, ref S[172], 4.8d);
_ = J.M(g_48, N.add, ref S[173], loop_50);
{ double i_120 = 0d;
for (; (i_120 < 16d); i_120++) { { Val b_121 = (Val)new Three.Mesh((Val)new Three.SphereGeometry(0.1d, 8d, 6d), iron_44);
double A_122 = (((i_120 / 16d) * Math.PI) * 2d);
_ = J.M(J.Get(b_121, N.position, ref S[174]), N.set, ref S[175], (Lib.Cos(A_122) * 2.18d), 2.2d, (Lib.Sin(A_122) * 2.18d));
_ = J.M(g_48, N.add, ref S[176], b_121);
} } }
_ = J.Set(self, N.hatchM, ref S[177], (Val)new Three.MeshLambertMaterial(J.O(L2, 10117696d)));
Val h_51 = J.Set(self, N.hatch, ref S[178], (Val)new Three.Group());
Val d_52 = (Val)new Three.Mesh((Val)new Three.CylinderGeometry(1.05d, 1.05d, 0.3d, 28d), J.Get(self, N.hatchM, ref S[179]));
_ = J.Set(J.Get(d_52, N.rotation, ref S[181]), N.x, ref S[182], (Math.PI / 2d));
Val wh_53 = (Val)new Three.Mesh((Val)new Three.TorusGeometry(0.45d, 0.08d, 8d, 24d), J.Get(self, N.hatchM, ref S[183]));
_ = J.Set(J.Get(wh_53, N.position, ref S[185]), N.z, ref S[186], 0.32d);
_ = J.M(h_51, N.add, ref S[187], d_52, wh_53);
_ = J.M(J.Get(h_51, N.position, ref S[188]), N.set, ref S[189], 0d, 1.35d, 2.2d);
_ = J.M(g_48, N.add, ref S[190], h_51);
Val hole_54 = (Val)new Three.Mesh((Val)new Three.CircleGeometry(0.98d, 28d), (Val)new Three.MeshBasicMaterial(J.O(L2, 16758858d)));
_ = J.M(J.Get(hole_54, N.position, ref S[191]), N.set, ref S[192], 0d, 1.35d, 2.24d);
_ = J.M(g_48, N.add, ref S[193], hole_54);
{ Arr t14 = (kept68 ??= J.It(J.A((-1d), 1d))); for (int it14 = 0; it14 < t14.n; it14++) { Val s_123 = t14.a[it14];
{ Val wn_124 = (Val)new Three.Mesh((Val)new Three.CircleGeometry(0.32d, 20d), (Val)new Three.MeshBasicMaterial(J.O(L2, 16762976d)));
_ = J.M(J.Get(wn_124, N.position, ref S[194]), N.set, ref S[195], (J.N(s_123) * 1.55d), 2d, 1.55d);
_ = J.Set(J.Get(wn_124, N.rotation, ref S[197]), N.y, ref S[198], (J.N(s_123) * 0.78d));
_ = J.M(g_48, N.add, ref S[199], wn_124);
} } }
_ = J.Set(self, N.glow, ref S[200], M_fx.glowSprite_24((Val)(16758858d), 7d, 0.5d));
_ = J.M(J.Get(J.Get(self, N.glow, ref S[201]), N.position, ref S[202]), N.set, ref S[203], 0d, 1.6d, 2.6d);
_ = J.M(g_48, N.add, ref S[204], J.Get(self, N.glow, ref S[205]));
_ = J.M(g_48, N.traverse, ref S[206], J.F1((_5, o_125) => { if (J.T(J.Get(o_125, N.isMesh, ref S[207]))) { _ = J.Set(J.Get(o_125, N.userData, ref S[209]), N.crisp, ref S[210], true);
}
return default(Val);
}));
_ = J.Set(self, N.face, ref S[219], (Val)new Three.Vector3((J.Xn(J.Get(self, N.at, ref S[211]), ref S[212]) - (J.Gn(q_47, N.tx, ref S[213]) * 2.4d)), (J.Yn(J.Get(self, N.at, ref S[214]), ref S[215]) + 1.35d), (J.Zn(J.Get(self, N.at, ref S[216]), ref S[217]) - (J.Gn(q_47, N.tz, ref S[218]) * 2.4d))));
_ = J.M(M_world.colliders_155, N.push, ref S[220], J.O(L4, J.X(J.Get(self, N.at, ref S[221]), ref S[222]), J.Z(J.Get(self, N.at, ref S[223]), ref S[224]), 2.4d, (J.Yn(J.Get(self, N.at, ref S[225]), ref S[226]) + 4.4d), (J.Yn(J.Get(self, N.at, ref S[227]), ref S[228]) - 3d)));
_ = J.Set(self, N.beam, ref S[229], M_fx.lightBeam_29((Val)(16767370d), 20d, 0.9d));
_ = J.M(J.Get(J.Get(self, N.beam, ref S[230]), N.position, ref S[231]), N.copy, ref S[232], J.Get(self, N.top, ref S[233]));
_ = J.Set(J.Get(self, N.beam, ref S[235]), N.visible, ref S[236], false);
_ = lv_33(J.Get(self, N.beam, ref S[237]));
Val o_55 = J.Set(self, N.orrin, ref S[244], J.New((Val)M_kin.Actor_24, "orrin", J.M(J.M(J.Get(self, N.face, ref S[238]), N.clone, ref S[239]), N.setY, ref S[240], J.Y(J.Get(self, N.at, ref S[241]), ref S[242])), J.Get(G_31, N.scene, ref S[243]), "tide"));
Val k_56 = J.Set(self, N.lark, ref S[248], J.New((Val)M_kin.Actor_24, "lark", J.M(J.Get(self, N.at, ref S[245]), N.clone, ref S[246]), J.Get(G_31, N.scene, ref S[247]), "tide"));
{ Arr t18 = J.It(J.A(o_55, k_56)); for (int it18 = 0; it18 < t18.n; it18++) { Val q_126 = t18.a[it18];
{ _ = J.Set(J.Get(q_126, N.model, ref S[250]), N.visible, ref S[251], false);
if (J.T(J.Get(q_126, N.flame, ref S[252]))) { _ = J.Set(J.Get(J.Get(q_126, N.flame, ref S[255]), N.g, ref S[256]), N.visible, ref S[257], false);
}
} } }
_ = J.Set(self, N.lamp, ref S[258], lv_33(M_fx.glowSprite_24((Val)(13624063d), 6d, 0.95d)));
_ = J.Set(J.Get(self, N.lamp, ref S[260]), N.visible, ref S[261], false);
_ = J.Set(self, N.held, ref S[266], J.M(J.A(0d, 1d, 2d), N.map, ref S[262], J.F1((_6, i_127) => { Val c_128 = M_road.chunk_26(0.26d, J.Add(i_127, (Val)(3d)));
_ = J.Set(c_128, N.visible, ref S[263], false);
_ = J.M(J.Get(G_31, N.scene, ref S[264]), N.add, ref S[265], c_128);
return c_128;
})));
if (J.T(J.Get(self, N.due, ref S[267]))) { Val h_129 = J.Get(J.Get(G_31, N.heartOf, ref S[268]), N.tide, ref S[269]);
_ = J.Set(h_129, N.ready, ref S[270], false);
_ = J.M(h_129, N.setProgress, ref S[271], 2d);
}
return default(Val);
}
public static Val Deep_29_get_story(Val self) { return (J.T(out Val t22, (J.T(out Val t23, (J.T(out Val t24, J.M(J.Get(J.Get(self, N.G, ref S[272]), N.loss, ref S[273]), N.gone, ref S[274])) ? (Val)(!J.T(J.Get(J.Get(self, N.S, ref S[275]), N.done, ref S[276]))) : t24)) ? (Val)(!J.T(J.Get(J.Get(J.Get(self, N.G, ref S[277]), N.state, ref S[278]), N.heart12, ref S[279]))) : t23)) ? (Val)(!J.T((J.NN(out Val t25, J.Get(J.Get(J.Get(self, N.G, ref S[280]), N.state, ref S[281]), N.guard, ref S[282])) ? J.Get(t25, N.tide, ref S[283]) : default(Val)))) : t22);
}
public static Val Deep_29_get_due(Val self) { return (J.T(out Val t26, J.Get(self, N.story, ref S[284])) ? J.M(J.Get(J.Get(J.Get(J.Get(self, N.G, ref S[285]), N.state, ref S[286]), N.tide, ref S[287]), N.shrines, ref S[288]), N.every, ref S[289], Lib.g_Boolean) : t26);
}
public static Val Deep_29_get_low(Val self) { return (J.T(out Val t27, J.Get(self, N.due, ref S[290])) ? J.Get(J.Get(self, N.S, ref S[291]), N.@out, ref S[292]) : t27);
}
public static Val Deep_29_next(Val self) { Val G_130 = J.Get(self, N.G, ref S[293]);
if ((!J.Eq(J.Get(G_130, N.level, ref S[294]), (Val)("tide")) || !J.T(J.Get(self, N.due, ref S[295])))) { return Val.Null;
}
return (J.Eq(J.Get(self, N.mode, ref S[296]), (Val)("run")) ? J.O(L5, "Back up, before the sea does!", J.Get(self, N.top, ref S[297]), "tide") : J.O(L5, (J.T(J.Get(J.Get(self, N.S, ref S[298]), N.open, ref S[299])) ? "Bring Orrin up out of the sea" : "Follow the sea bed down to the light"), ((Lib.Hypot((J.Xn(J.Get(J.Get(G_130, N.player, ref S[308]), N.pos, ref S[309]), ref S[310]) - J.Xn(M_world.TIDE_68, ref S[311])), (J.Zn(J.Get(J.Get(G_130, N.player, ref S[312]), N.pos, ref S[313]), ref S[314]) - J.Zn(M_world.TIDE_68, ref S[315]))) < 60d) ? J.Get(self, N.top, ref S[316]) : J.Get(self, N.at, ref S[317])), "tide"));
}
public static Val Deep_29_crossing(Val self) { return (J.T(out Val t28, (J.T(out Val t29, J.M(J.Get(J.Get(self, N.G, ref S[318]), N.loss, ref S[319]), N.gone, ref S[320])) ? (Val)(!J.T(J.Get(J.Get(self, N.S, ref S[321]), N.bow, ref S[322]))) : t29)) ? (Val)(!J.T(J.Get(J.Get(J.Get(self, N.G, ref S[323]), N.state, ref S[324]), N.heart12, ref S[325]))) : t28);
}
public static Val Deep_29_moor(Val self) { Val d_131 = (Val)new Three.Vector3(0d, 0d, 1d);
Val c_132 = (Val)new Three.Vector3((J.Xn(M_world.TIDE_68, ref S[326]) - 30d), ((J.Yn(M_world.TIDE_68, ref S[327]) + HIGH_18) + 0.8d), (J.Zn(M_world.TIDE_68, ref S[328]) + 205d));
return J.O(L6, "cbow", J.M(J.M(c_132, N.clone, ref S[329]), N.addScaledVector, ref S[330], d_131, (-2.2d)), c_132, 0.5d, d_131);
}
public static Val Deep_29_meet(Val self) { Val V_134 = default(Val);
Val G_133 = J.Get(self, N.G, ref S[331]);
V_134 = J.Get(G_133, N.voyage, ref S[332]);
Val pl_135 = J.Get(G_133, N.player, ref S[333]);
_ = J.Set(J.Get(self, N.S, ref S[335]), N.bow, ref S[336], 1d);
{ Arr t31 = (kept69 ??= J.It(J.A("cinder", "rime", "clock"))); for (int it31 = 0; it31 < t31.n; it31++) { Val id_137 = t31.a[it31];
{ if (!J.T(J.M(J.Get(J.Get(J.Get(G_133, N.loss, ref S[337]), N.S, ref S[338]), N.taken, ref S[339]), N.includes, ref S[340], id_137))) { _ = J.M(J.Get(J.Get(J.Get(G_133, N.loss, ref S[341]), N.S, ref S[342]), N.taken, ref S[343]), N.push, ref S[344], id_137);
}
} } }
_ = J.Set(self, N.mode, ref S[345], "bow");
_ = J.Set(self, N.t, ref S[346], 0d);
_ = J.Set(pl_135, N.frozen, ref S[347], true);
_ = J.Set(J.Get(G_133, N.cold, ref S[349]), N.held, ref S[350], 1d);
_ = J.M(J.Get(G_133, N.ui, ref S[351]), N.showHud, ref S[352], false);
Val F_136(double z_138, double x_139) => J.M(V_134, N.deckAt, ref S[353], x_139, z_138);
_ = J.Set(self, N.stage, ref S[354], J.O(L7, F_136(62d, 14d), F_136(11.2d, 0d)));
{ Arr t33 = J.It(J.A(J.Get(J.Get(self, N.stage, ref S[355]), N.a, ref S[356]), J.Get(J.Get(self, N.stage, ref S[357]), N.b, ref S[358]))); for (int it33 = 0; it33 < t33.n; it33++) { Val q_140 = t33.a[it33];
{ _ = J.Set(q_140, N.y, ref S[360], ((J.Yn(M_world.TIDE_68, ref S[359]) + HIGH_18) + 0.05d));
} } }
_ = J.M(pl_135, N.teleport, ref S[361], J.M(F_136(1.4d, (-0.9d)), N.setY, ref S[362], (J.Yn(F_136(0d, 0d), ref S[363]) + 0.1d)), Lib.Atan2((J.Xn(J.Get(J.Get(self, N.stage, ref S[364]), N.b, ref S[365]), ref S[366]) - J.Xn(F_136(1.4d, 0d), ref S[367])), (J.Zn(J.Get(J.Get(self, N.stage, ref S[368]), N.b, ref S[369]), ref S[370]) - J.Zn(F_136(1.4d, 0d), ref S[371]))));
_ = J.M(J.Get(G_133, N.cold, ref S[372]), N.stand, ref S[373], F_136(5.4d, 0d), J.Get(J.Get(self, N.stage, ref S[374]), N.b, ref S[375]), "tide");
_ = J.M(J.Get(self, N.held, ref S[376]), N.forEach, ref S[377], J.F1((_15, c_141) => J.Set(c_141, N.visible, ref S[378], true)));
_ = J.M(self, N.show, ref S[379], J.Get(self, N.lark, ref S[380]), J.Get(J.Get(self, N.stage, ref S[381]), N.a, ref S[382]), J.Get(J.Get(self, N.stage, ref S[383]), N.b, ref S[384]));
_ = J.M(J.Get(self, N.lark, ref S[385]), N.play, ref S[386], "Walking_A", false, 0.8d);
_ = J.M(J.Get(G_133, N.ui, ref S[387]), N.call, ref S[388], "Ember", "There's a light out there. It's coming this way.", 4d);
return default(Val);
}
public static Val Deep_29_show(Val self, Val a_142, Val p_143, Val look_144) { _ = J.M(J.Get(a_142, N.pos, ref S[389]), N.copy, ref S[390], p_143);
_ = J.Set(a_142, N.yaw, ref S[395], Lib.Atan2((J.Xn(look_144, ref S[391]) - J.Xn(p_143, ref S[392])), (J.Zn(look_144, ref S[393]) - J.Zn(p_143, ref S[394]))));
_ = J.Set(a_142, N.watch, ref S[396], false);
_ = J.Set(J.Get(a_142, N.model, ref S[398]), N.visible, ref S[399], true);
_ = J.M(J.Get(J.Get(a_142, N.model, ref S[400]), N.position, ref S[401]), N.copy, ref S[402], p_143);
if ((J.T(J.Get(a_142, N.flame, ref S[403])) && J.Eq(a_142, J.Get(self, N.lark, ref S[404])))) { _ = J.Set(J.Get(J.Get(a_142, N.flame, ref S[407]), N.g, ref S[408]), N.visible, ref S[409], true);
}
return default(Val);
}
public static Val Deep_29_bow(Val self, Val dt_145) { Val G_146 = default(Val);
Val L_148 = default(Val);
Val J_149 = default(Val);
Val to_151 = default(Val);
double k_152 = default(double);
G_146 = J.Get(self, N.G, ref S[410]);
Val Z_147 = J.Get(self, N.stage, ref S[411]);
L_148 = J.Get(self, N.lark, ref S[412]);
J_149 = J.Get(J.Get(G_146, N.cold, ref S[413]), N.june, ref S[414]);
if (J.Eq(J.Get(self, N.mode, ref S[415]), (Val)("bow"))) { double k_153 = Lib.Min(1d, (J.N(J.Get(self, N.t, ref S[416])) / 8.5d));
_ = J.M(J.Get(L_148, N.pos, ref S[417]), N.lerpVectors, ref S[418], J.Get(Z_147, N.a, ref S[419]), J.Get(Z_147, N.b, ref S[420]), k_153);
_ = J.Set(J.Get(G_146, N.loss, ref S[422]), N.gloom, ref S[423], 0.6d);
_ = J.Set(G_146, N.camView, ref S[437], J.O(L8, J.M(J.M(J.Get(G_146, N.voyage, ref S[424]), N.deckAt, ref S[425], 3.4d, (-1.2d)), N.setY, ref S[426], (J.Yn(J.Get(Z_147, N.b, ref S[427]), ref S[428]) + 4.1d)), J.M(J.M(J.M(J.M(v_17, N.copy, ref S[429], J.Get(L_148, N.pos, ref S[430])), N.lerp, ref S[431], J.Get(J_149, N.pos, ref S[432]), 0.4d), N.setY, ref S[433], (J.Yn(J.Get(Z_147, N.b, ref S[434]), ref S[435]) + 1.9d)), N.clone, ref S[436]), 50d));
if ((k_153 == 1d)) { _ = J.Set(self, N.mode, ref S[438], "talk");
_ = J.M(L_148, N.play, ref S[439], "Idle");
_ = J.M(J.Get(G_146, N.story, ref S[440]), N.scene, ref S[441], BOW_24, J.F0((_18) => { _ = J.Set(self, N.mode, ref S[442], "give");
_ = J.Set(self, N.t, ref S[443], 0d);
_ = J.M(J.Get(G_146, N.ui, ref S[444]), N.showHud, ref S[445], false);
return default(Val);
}));
}
} else if ((J.Eq(J.Get(self, N.mode, ref S[446]), (Val)("give")) || J.Eq(J.Get(self, N.mode, ref S[447]), (Val)("leave")))) { _ = J.Set(J.Get(G_146, N.loss, ref S[449]), N.gloom, ref S[450], 0.6d);
if ((J.Eq(J.Get(self, N.mode, ref S[451]), (Val)("give")) && (J.N(J.Get(self, N.t, ref S[453])) > 1.8d))) { _ = J.Set(self, N.mode, ref S[454], "leave");
_ = J.Set(self, N.t, ref S[455], 0d);
_ = J.Set(L_148, N.yaw, ref S[457], (J.Gn(L_148, N.yaw, ref S[456]) + Math.PI));
_ = J.M(L_148, N.play, ref S[458], "Walking_A", false, 0.8d);
_ = J.M(J.Get(G_146, N.ui, ref S[459]), N.call, ref S[460], "Lark", "I'll look after them. I promise.", 4d);
}
_ = J.Set(G_146, N.camView, ref S[476], J.O(L8, J.M(J.M(J.Get(G_146, N.voyage, ref S[461]), N.deckAt, ref S[462], 2.9d, 1.6d), N.setY, ref S[463], (J.Yn(J.Get(Z_147, N.b, ref S[464]), ref S[465]) + 3.6d)), J.M(J.M(J.M(J.M(v_17, N.copy, ref S[466], (J.Eq(J.Get(self, N.mode, ref S[467]), (Val)("give")) ? J.Get(J_149, N.pos, ref S[468]) : J.Get(L_148, N.pos, ref S[469]))), N.lerp, ref S[470], J.Get(Z_147, N.b, ref S[471]), 0.5d), N.setY, ref S[472], (J.Yn(J.Get(Z_147, N.b, ref S[473]), ref S[474]) + 1.7d)), N.clone, ref S[475]), 46d));
if (J.Eq(J.Get(self, N.mode, ref S[477]), (Val)("leave"))) { _ = J.M(J.Get(L_148, N.pos, ref S[478]), N.lerpVectors, ref S[479], J.Get(Z_147, N.b, ref S[480]), J.Get(Z_147, N.a, ref S[481]), Lib.Min(1d, (J.N(J.Get(self, N.t, ref S[482])) / 8d)));
if ((J.N(J.Get(self, N.t, ref S[484])) > 5.5d)) { _ = J.Set(self, N.mode, ref S[485], "said");
_ = J.M(J.Get(G_146, N.story, ref S[486]), N.scene, ref S[487], GONE_25, J.F0((_19) => { _ = J.Set(self, N.mode, ref S[488], "fade");
_ = J.Set(self, N.t, ref S[489], 0d);
_ = J.M(J.Get(G_146, N.ui, ref S[490]), N.showHud, ref S[491], false);
_ = J.M(J.Get(G_146, N.ui, ref S[492]), N.fadeTo, ref S[493], 1d, 0.9d);
return default(Val);
}));
}
}
} else if (J.Eq(J.Get(self, N.mode, ref S[494]), (Val)("said"))) { _ = J.M(J.Get(L_148, N.pos, ref S[495]), N.lerpVectors, ref S[496], J.Get(Z_147, N.b, ref S[497]), J.Get(Z_147, N.a, ref S[498]), Lib.Min(1d, (J.N(J.Get(self, N.t, ref S[499])) / 8d)));
} else if ((J.Eq(J.Get(self, N.mode, ref S[500]), (Val)("fade")) && (J.N(J.Get(self, N.t, ref S[502])) > 1.1d))) { Val V_154 = J.Get(G_146, N.voyage, ref S[503]);
Val pl_155 = J.Get(G_146, N.player, ref S[504]);
_ = J.Set(self, N.mode, ref S[505], Val.Null);
_ = J.Set(J.Get(L_148, N.model, ref S[512]), N.visible, ref S[513], J.Set(J.Get(J.Get(L_148, N.flame, ref S[509]), N.g, ref S[510]), N.visible, ref S[511], false));
_ = J.Set(J.Get(self, N.lamp, ref S[515]), N.visible, ref S[516], false);
_ = J.M(J.Get(self, N.held, ref S[517]), N.forEach, ref S[518], J.F1((_20, c_157) => J.Set(c_157, N.visible, ref S[519], false)));
_ = J.M(V_154, N.moorAt, ref S[520], "tide");
Val h_156 = J.M(V_154, N.helmPos, ref S[521]);
_ = J.M(pl_155, N.teleport, ref S[522], J.M(h_156, N.addScaledVector, ref S[523], J.Get(J.Get(J.Get(V_154, N.moors, ref S[524]), N.tide, ref S[525]), N.dir, ref S[526]), (-0.01d)), J.Y(J.Get(J.Get(V_154, N.ship, ref S[527]), N.rotation, ref S[528]), ref S[529]));
_ = J.Set(pl_155, N.frozen, ref S[530], false);
_ = J.Set(G_146, N.camView, ref S[531], Val.Null);
_ = J.Set(J.Get(G_146, N.loss, ref S[533]), N.gloom, ref S[534], 0d);
_ = J.Set(J.Get(G_146, N.cold, ref S[536]), N.held, ref S[537], 0d);
_ = J.M(G_146, N.snapCamera, ref S[538]);
_ = J.M(J.Get(G_146, N.ui, ref S[539]), N.fadeTo, ref S[540], 0d, 1.2d);
_ = J.M(J.Get(G_146, N.ui, ref S[541]), N.showHud, ref S[542], true);
_ = J.M(J.Get(G_146, N.ui, ref S[543]), N.banner, ref S[544], "the last world", "Tidewell", "The sea that breathes");
_ = J.Set(J.Get(J.Get(G_146, N.state, ref S[547]), N.seen, ref S[548]), N.tide, ref S[549], 1d);
_ = J.M(J.Get(G_146, N.ui, ref S[550]), N.objective, ref S[551], "Sound the three conch shrines of Tidewell &nbsp; 0 / 3", 14d);
_ = J.M(G_146, N.save, ref S[552]);
return default(Val);
}



Val n_150 = J.Get(self, N.held, ref S[553]);
to_151 = ((J.Eq(J.Get(self, N.mode, ref S[554]), (Val)("bow")) || J.Eq(J.Get(self, N.mode, ref S[555]), (Val)("talk"))) ? J_149 : (J.Eq(J.Get(self, N.mode, ref S[556]), (Val)("give")) ? Val.Null : L_148));
k_152 = (J.Eq(J.Get(self, N.mode, ref S[557]), (Val)("give")) ? Lib.Min(1d, (J.N(J.Get(self, N.t, ref S[558])) / 1.4d)) : 0d);
_ = J.M(n_150, N.forEach, ref S[559], J.F2((_21, c_158, i_159) => { Val A_160 = J.M(J.M(v_17, N.copy, ref S[560], J.Get(J_149, N.pos, ref S[561])), N.addScaledVector, ref S[562], (Val)new Three.Vector3(Lib.Sin(J.Gn(J_149, N.yaw, ref S[563])), 0d, Lib.Cos(J.Gn(J_149, N.yaw, ref S[564]))), 0.55d);
Val B_161 = J.M(J.M(J.Get(L_148, N.pos, ref S[565]), N.clone, ref S[566]), N.addScaledVector, ref S[567], (Val)new Three.Vector3(Lib.Sin(J.Gn(L_148, N.yaw, ref S[568])), 0d, Lib.Cos(J.Gn(L_148, N.yaw, ref S[569]))), 0.5d);
Val p_162 = (J.Eq(to_151, J_149) ? A_160 : (J.Eq(to_151, L_148) ? B_161 : J.M(J.M(A_160, N.clone, ref S[570]), N.lerp, ref S[571], B_161, k_152)));
_ = J.M(J.Get(c_158, N.position, ref S[572]), N.set, ref S[573], (J.Xn(p_162, ref S[574]) + ((J.N(i_159) - 1d) * 0.36d)), (((J.Yn(p_162, ref S[575]) + 1.05d) + (Lib.Sin(J.N(J.Add((Val)((J.N(J.Get(self, N.t, ref S[576])) * 2d)), i_159))) * 0.04d)) + (Lib.Sin((k_152 * Math.PI)) * 0.8d)), J.Z(p_162, ref S[577]));
_ = J.Set(J.Tmp(out Val t44, J.Get(c_158, N.rotation, ref S[578])), N.y, ref S[580], J.Add(J.Y(t44, ref S[579]), dt_145));
return default(Val);
}));
if (J.T(J.Get(J.Get(L_148, N.model, ref S[581]), N.visible, ref S[582]))) { _ = J.M(L_148, N.update, ref S[583], dt_145, G_146);
_ = J.Set(J.Get(self, N.lamp, ref S[585]), N.visible, ref S[586], true);
_ = J.M(J.Get(J.Get(self, N.lamp, ref S[587]), N.position, ref S[588]), N.set, ref S[589], (J.Xn(J.Get(L_148, N.pos, ref S[590]), ref S[591]) + 0.5d), (J.Yn(J.Get(L_148, N.pos, ref S[592]), ref S[593]) + 1.1d), J.Z(J.Get(L_148, N.pos, ref S[594]), ref S[595]));
if ((Lib.Random() < (J.N(dt_145) * 8d))) { _ = M_fx.burst_22(J.M(v_17, N.set, ref S[596], J.X(J.Get(L_148, N.pos, ref S[597]), ref S[598]), J.Y(J.Get(Z_147, N.b, ref S[599]), ref S[600]), J.Z(J.Get(L_148, N.pos, ref S[601]), ref S[602])), J.O(L9, 3d, 13624063d, 1.4d, 0.8d, 0.35d, true));
}
}
return default(Val);
}
public static Val Deep_29_sounded(Val self, Val n_163) { Val G_164 = J.Get(self, N.G, ref S[603]);
if ((!J.T(J.Get(self, N.story, ref S[604])) || (J.N(n_163) < 3d))) { return (Val)(false);
}
_ = J.Set(J.Get(self, N.S, ref S[606]), N.@out, ref S[607], 1d);
_ = M_audio.sfx_20((Val)("thunder"), default(Val));
_ = J.M(G_164, N.shake, ref S[608], 0.6d);
_ = M_input.rumble_8(1d, 0.6d, 1200d);
_ = J.M(J.Get(G_164, N.ui, ref S[609]), N.banner, ref S[610], "all three sound", "The sea goes out", "All the way out");
_ = J.M(J.Get(G_164, N.ui, ref S[611]), N.call, ref S[612], "Juniper", "There's a light on the bottom! Past the rim, on the east side! There's something down there!", 6d);
_ = J.M(J.Get(G_164, N.ui, ref S[613]), N.objective, ref S[614], "Follow the sea bed down to the light", 14d);
_ = J.M(G_164, N.save, ref S[615]);
return (Val)(true);
}
public static Val Deep_29_open(Val self) { Val G_165 = J.Get(self, N.G, ref S[616]);
if (J.T(J.Get(J.Get(self, N.S, ref S[617]), N.open, ref S[618]))) { return default(Val);
}
_ = J.Set(J.Get(self, N.S, ref S[620]), N.open, ref S[621], 1d);
_ = J.Set(J.Get(self, N.hatch, ref S[623]), N.visible, ref S[624], false);
_ = M_audio.sfx_20((Val)("clang"), default(Val));
_ = M_audio.sfx_20((Val)("thud"), default(Val));
_ = J.M(G_165, N.shake, ref S[625], 0.7d);
_ = M_input.rumble_8(1d, 1d, 400d);
_ = M_fx.burst_22(J.Get(self, N.face, ref S[626]), J.O(L10, 80d, 16765056d, 11d, 1d, 0.7d, 4d));
_ = J.M(G_165, N.save, ref S[627]);
_ = J.Set(self, N.mode, ref S[628], "hatch");
_ = J.Set(self, N.t, ref S[629], 0d);
return default(Val);
}
public static Val Deep_29_run(Val self) { Val G_166 = J.Get(self, N.G, ref S[630]);
_ = J.Set(self, N.mode, ref S[631], "run");
_ = J.Set(self, N.y, ref S[632], LOW_19);
_ = J.Set(self, N.t, ref S[633], 0d);
_ = J.Set(self, N.said, ref S[634], (Val)J.O0());
_ = M_audio.sfx_20((Val)("thunder"), default(Val));
_ = J.M(G_166, N.shake, ref S[635], 0.5d);
_ = J.Set(J.Get(G_166, N.player, ref S[637]), N.frozen, ref S[638], false);
_ = J.M(G_166, N.turnCamera, ref S[639], (Lib.Atan2((J.Xn(J.Get(self, N.top, ref S[640]), ref S[641]) - J.Xn(J.Get(self, N.at, ref S[642]), ref S[643])), (J.Zn(J.Get(self, N.top, ref S[644]), ref S[645]) - J.Zn(J.Get(self, N.at, ref S[646]), ref S[647]))) - Math.PI), 0.2d);
_ = J.M(G_166, N.snapCamera, ref S[648]);
_ = J.Set(J.Get(self, N.orrin, ref S[650]), N.ran, ref S[651], true);
_ = J.M(J.Get(G_166, N.ui, ref S[652]), N.objective, ref S[653], "Back up, before the sea does!", 8d);
return default(Val);
}
public static Val Deep_29_caught(Val self) { Val G_167 = J.Get(self, N.G, ref S[654]);
Val pl_168 = J.Get(G_167, N.player, ref S[655]);
Val q_169 = J.M(self, N.along, ref S[656], (SEG_21 - 0.95d));
_ = M_audio.sfx_20((Val)("splash"), default(Val));
_ = J.M(J.Get(G_167, N.ui, ref S[657]), N.flash, ref S[658], 0.7d, "#1e4466");
_ = J.Set(pl_168, N.iframes, ref S[659], 0d);
_ = J.M(pl_168, N.hurt, ref S[660], J.M(v_17, N.set, ref S[661], J.X(J.Get(pl_168, N.pos, ref S[662]), ref S[663]), J.Y(self, ref S[664]), J.Z(J.Get(pl_168, N.pos, ref S[665]), ref S[666])), G_167);
if ((J.Gn(pl_168, N.hp, ref S[668]) <= 0d)) { _ = J.Set(self, N.mode, ref S[669], "wait");
_ = J.Set(self, N.y, ref S[670], LOW_19);
return default(Val);
}
_ = J.M(pl_168, N.teleport, ref S[671], (Val)new Three.Vector3(J.X(q_169, ref S[672]), (J.Yn(q_169, ref S[673]) + 0.2d), J.Z(q_169, ref S[674])));
_ = J.M(J.Get(pl_168, N.vel, ref S[675]), N.set, ref S[676], 0d, 0d, 0d);
_ = J.Set(pl_168, N.iframes, ref S[677], 1.2d);
_ = J.Set(J.M(J.Get(J.Get(self, N.orrin, ref S[684]), N.pos, ref S[685]), N.copy, ref S[686], J.Get(self, N.face, ref S[687])), N.y, ref S[688], J.Y(J.Get(self, N.at, ref S[682]), ref S[683]));
_ = J.M(self, N.run, ref S[689]);
_ = J.M(J.Get(G_167, N.ui, ref S[690]), N.call, ref S[691], "Orrin", "Not that way! That way's sea!", 3d);
return default(Val);
}
public static Val Deep_29_up(Val self) { Val G_170 = default(Val);
Val pl_171 = default(Val);
Val o_172 = default(Val);
Val p_173 = default(Val);
G_170 = J.Get(self, N.G, ref S[692]);
pl_171 = J.Get(G_170, N.player, ref S[693]);
o_172 = J.Get(self, N.orrin, ref S[694]);
p_173 = M_world.P_148((Val)("tide"), 0d, 5.6d, 0d);
Val s_174(double x_175, double z_176) { Val q_177 = M_world.P_148((Val)("tide"), x_175, z_176, 0d);
_ = J.Set(q_177, N.y, ref S[698], M_world.groundAt_145(J.Xn(q_177, ref S[695]), J.Zn(q_177, ref S[696]), (J.Yn(q_177, ref S[697]) + 3d)));
return q_177;
}
_ = J.Set(self, N.mode, ref S[699], "up");
_ = J.Set(J.Get(self, N.S, ref S[701]), N.done, ref S[702], 1d);
_ = J.Set(pl_171, N.frozen, ref S[703], true);
_ = J.M(J.Get(G_170, N.ui, ref S[704]), N.fadeTo, ref S[705], 1d, 0.5d);
_ = M_audio.sfx_20((Val)("splash"), default(Val));
_ = J.Set(self, N.t, ref S[706], 0d);
_ = J.Set(self, N.set, ref S[725], J.F0((_28) => { _ = J.M(pl_171, N.teleport, ref S[707], (Val)new Three.Vector3(J.X(p_173, ref S[708]), (M_world.groundAt_145(J.Xn(p_173, ref S[709]), J.Zn(p_173, ref S[710]), (J.Yn(p_173, ref S[711]) + 3d)) + 0.05d), J.Z(p_173, ref S[712])), Math.PI);
_ = J.M(self, N.show, ref S[713], o_172, s_174(1.1d, 4.3d), p_173);
_ = J.Set(o_172, N.ran, ref S[714], false);
_ = J.M(o_172, N.play, ref S[715], "Idle");
Val j_178 = s_174((-1.1d), 4.4d);
_ = J.Set(J.Get(G_170, N.cold, ref S[717]), N.held, ref S[718], 1d);
_ = J.M(J.Get(G_170, N.cold, ref S[719]), N.stand, ref S[720], j_178, J.Get(o_172, N.pos, ref S[721]), "tide");
_ = J.M(G_170, N.turnCamera, ref S[722], Math.PI, 0.2d);
_ = J.M(G_170, N.snapCamera, ref S[723]);
_ = J.Set(self, N.y, ref S[724], HIGH_18);
return default(Val);
}));
return default(Val);
}
public static Val Deep_29_wheel(Val self) { Val G_179 = default(Val);
G_179 = J.Get(self, N.G, ref S[726]);
if ((((!J.T(J.M(J.Get(G_179, N.loss, ref S[727]), N.gone, ref S[728])) || !J.T(J.Get(J.Get(G_179, N.state, ref S[729]), N.heart12, ref S[730]))) || J.T(J.Get(J.Get(self, N.S, ref S[731]), N.wheel, ref S[732]))) || (J.T(J.Get(G_179, N.simmed, ref S[733])) && !J.T(J.Get(G_179, N.readLetters, ref S[734]))))) { return (Val)(false);
}
_ = J.Set(J.Get(self, N.S, ref S[736]), N.wheel, ref S[737], 1d);
_ = J.M(self, N.aboard, ref S[738]);
_ = J.M(J.Get(G_179, N.story, ref S[739]), N.scene, ref S[740], WHEEL_28, J.F0((_30) => { _ = J.M(G_179, N.save, ref S[741]);
_ = J.M(J.Get(G_179, N.ui, ref S[742]), N.objective, ref S[743], "Sail home to Lantern Rest", 14d);
return default(Val);
}));
return (Val)(true);
}
public static Val Deep_29_aboard(Val self) { Val G_180 = J.Get(self, N.G, ref S[744]);
Val o_181 = J.Get(self, N.orrin, ref S[745]);
Val V_182 = J.Get(G_180, N.voyage, ref S[746]);
Val q_183 = J.M(V_182, N.deckAt, ref S[747], (-1.4d), (-2.2d));
if (((J.N(J.M(J.Get(o_181, N.pos, ref S[750]), N.distanceTo, ref S[751], q_183)) > 0.6d) || !J.T(J.Get(J.Get(o_181, N.model, ref S[752]), N.visible, ref S[753])))) { _ = J.M(self, N.show, ref S[754], o_181, q_183, J.Get(J.Get(G_180, N.player, ref S[755]), N.pos, ref S[756]));
_ = J.Set(o_181, N.ran, ref S[757], false);
_ = J.M(o_181, N.play, ref S[758], "Idle");
}
_ = J.Set(o_181, N.watch, ref S[759], true);
_ = J.Set(J.Get(J.Get(o_181, N.model, ref S[765]), N.userData, ref S[766]), N.level, ref S[767], J.Get(J.Get(J.Get(V_182, N.ship, ref S[762]), N.userData, ref S[763]), N.level, ref S[764]));
return default(Val);
}
public static Val Deep_29_get_near(Val self) { return (J.T(out Val t56, (J.T(out Val t57, (Val)(J.Eq(J.Get(J.Get(self, N.G, ref S[768]), N.level, ref S[769]), (Val)("tide")))) ? J.Get(self, N.low, ref S[770]) : t57)) ? (Val)(!J.T(J.Get(J.Get(self, N.S, ref S[771]), N.open, ref S[772]))) : t56);
}
public static Val Deep_29_targets(Val self, Val consider_184, Val wantFire_185, Val wantWater_186) { if (((J.T(J.Get(self, N.near, ref S[773])) && (J.N(J.M(J.Get(self, N.face, ref S[779]), N.distanceTo, ref S[780], J.Get(J.Get(J.Get(self, N.G, ref S[781]), N.player, ref S[782]), N.pos, ref S[783]))) < 20d)) && ((J.T(wantFire_185) && (J.N(J.Get(self, N.hot, ref S[785])) <= 0d)) || (J.T(wantWater_186) && (J.N(J.Get(self, N.hot, ref S[787])) > 0d))))) { _ = J.C(consider_184, J.Get(self, N.face, ref S[788]), 0.7d);
}
return default(Val);
}
public static Val Deep_29_fireAt(Val self, Val pos_187, Val r_188) { if ((!J.T(J.Get(self, N.near, ref S[789])) || (J.N(J.M(J.Get(self, N.face, ref S[792]), N.distanceTo, ref S[793], pos_187)) > J.N(J.Add(r_188, (Val)(1.6d)))))) { return (Val)(false);
}
if ((J.N(J.Get(self, N.hot, ref S[795])) <= 0d)) { _ = M_audio.sfx_20((Val)("burn"), default(Val));
_ = J.M(J.Get(J.Get(self, N.G, ref S[796]), N.ui, ref S[797]), N.call, ref S[798], "Ember", "It's glowing! Tide! Now! Go!", 3d);
}
_ = J.Set(self, N.hot, ref S[799], 9d);
return (Val)(true);
}
public static Val Deep_29_waterAt(Val self, Val pos_189, Val r_190) { if ((!J.T(J.Get(self, N.near, ref S[800])) || (J.N(J.M(J.Get(self, N.face, ref S[803]), N.distanceTo, ref S[804], pos_189)) > J.N(J.Add(r_190, (Val)(1.8d)))))) { return (Val)(false);
}
if ((J.N(J.Get(self, N.hot, ref S[806])) > 0d)) { _ = J.M(self, N.open, ref S[807]);
} else { _ = J.M(J.Get(self, N.G, ref S[808]), N.hintOnce, ref S[809], "deep-cold", "Water runs off the rusted hatch. Hot iron cracks when it's doused.", 6d);
}
return (Val)(true);
}
public static Val Deep_29_gust(Val self) { return default(Val);
}
public static Val Deep_29_pound(Val self, Val p_191, Val r_192) { if ((J.T(J.Get(self, N.near, ref S[810])) && (J.N(J.M(p_191, N.distanceTo, ref S[813], J.Get(self, N.face, ref S[814]))) < J.N(J.Add(r_192, (Val)(2.6d)))))) { _ = (J.N(J.Set(self, N.hits, ref S[816], J.N(J.Get(self, N.hits, ref S[815])) + 1d)) - 1d);
_ = M_audio.sfx_20((Val)("clang"), default(Val));
_ = J.M(J.Get(self, N.G, ref S[817]), N.shake, ref S[818], 0.3d);
if ((J.N(J.Get(self, N.hits, ref S[820])) >= 3d)) { _ = J.M(self, N.open, ref S[821]);
}
}
return default(Val);
}
public static Val Deep_29_solidHit(Val self, Val p_193) { return (Val)((J.Eq(J.Get(J.Get(self, N.G, ref S[822]), N.level, ref S[823]), (Val)("tide")) && ((((Lib.Hypot((J.Xn(p_193, ref S[830]) - J.Xn(J.Get(self, N.at, ref S[831]), ref S[832])), (J.Zn(p_193, ref S[833]) - J.Zn(J.Get(self, N.at, ref S[834]), ref S[835]))) < 2.4d) && (J.Yn(p_193, ref S[839]) > J.Yn(J.Get(self, N.at, ref S[840]), ref S[841]))) && (J.Yn(p_193, ref S[845]) < (J.Yn(J.Get(self, N.at, ref S[846]), ref S[847]) + 4.4d))) || ((!J.T(J.Get(self, N.low, ref S[848])) && (J.Yn(p_193, ref S[852]) < (J.Yn(M_world.TIDE_68, ref S[853]) + J.Yn(self, ref S[854])))) && (Lib.Hypot((J.Xn(p_193, ref S[859]) - J.Xn(M_world.TIDE_68, ref S[860])), (J.Zn(p_193, ref S[861]) - J.Zn(M_world.TIDE_68, ref S[862]))) > 62d)))));
}
public static Val Deep_29_interact(Val self, Val p_194) { return (((J.Eq(J.Get(J.Get(self, N.G, ref S[863]), N.level, ref S[864]), (Val)("tide")) && J.Eq(J.Get(self, N.mode, ref S[865]), (Val)("wait"))) && (J.N(J.M(p_194, N.distanceTo, ref S[869], J.Get(J.Get(self, N.orrin, ref S[870]), N.pos, ref S[871]))) < 5d)) ? J.O(L11, "<span class=\"btn x\">X</span> Come on, Orrin", J.F0((_40) => J.M(self, N.run, ref S[872]))) : Val.Null);
}
public static Val Deep_29_update(Val self, Val dt_195) { Val G_196 = default(Val);
Val pl_197 = default(Val);
G_196 = J.Get(self, N.G, ref S[873]);
pl_197 = J.Get(G_196, N.player, ref S[874]);
Val p_198 = J.Get(pl_197, N.pos, ref S[875]);
Val o_199 = J.Get(self, N.orrin, ref S[876]);
_ = J.Set(self, N.t, ref S[878], J.Add(J.Get(self, N.t, ref S[877]), dt_195));
Val ship_200 = J.Get(G_196, N.voyage, ref S[879]);
Val with__201 = (J.T(out Val t59, (J.T(out Val t60, (J.T(out Val t61, (J.T(out Val t62, (J.T(out Val t63, (J.T(out Val t64, (Val)(!J.T(J.Get(J.Get(G_196, N.dawn, ref S[880]), N.orrin, ref S[881])))) ? J.M(J.Get(G_196, N.loss, ref S[882]), N.gone, ref S[883]) : t64)) ? J.Get(J.Get(G_196, N.state, ref S[884]), N.heart12, ref S[885]) : t63)) ? (Val)(!J.T(J.Get(self, N.mode, ref S[886]))) : t62)) ? (Val)(!!J.T(J.Get(J.Get(self, N.S, ref S[887]), N.wheel, ref S[888]))) : t61)) ? J.Get(J.Get(ship_200, N.ship, ref S[889]), N.visible, ref S[890]) : t60)) ? (Val)(!J.T(J.Get(ship_200, N.travel, ref S[891]))) : t59);
if (J.T(with__201)) { _ = J.M(self, N.aboard, ref S[892]);
_ = J.M(o_199, N.update, ref S[893], dt_195, G_196);
}
if (!J.Eq(J.Get(G_196, N.level, ref S[894]), (Val)("tide"))) { if ((!J.T(with__201) && !J.T(J.Get(J.Get(G_196, N.dawn, ref S[895]), N.orrin, ref S[896])))) { _ = J.Set(J.Get(o_199, N.model, ref S[898]), N.visible, ref S[899], false);
}
if ((J.T(J.Get(self, N.mode, ref S[900])) && !J.Eq(J.Get(self, N.mode, ref S[901]), (Val)("bow")))) { _ = J.Set(self, N.mode, ref S[902], Val.Null);
}
return default(Val);
}
if (J.T(J.M(J.A("bow", "talk", "give", "leave", "said", "fade"), N.includes, ref S[903], J.Get(self, N.mode, ref S[904])))) { _ = J.M(self, N.bow, ref S[905], dt_195);
return default(Val);
}
Val out_202 = J.Get(self, N.low, ref S[906]);
if (J.Eq(J.Get(self, N.mode, ref S[907]), (Val)("run"))) { if (((!J.T(J.M(J.Get(G_196, N.ui, ref S[908]), N.dialogueActive, ref S[909])) && (J.N(J.Get(self, N.t, ref S[911])) > 1.6d)) && !J.T(J.Get(G_196, N.peace, ref S[912])))) { _ = J.Set(self, N.y, ref S[920], (J.Yn(self, ref S[913]) + (J.N(dt_195) * ((((J.Yn(p_198, ref S[917]) - J.Yn(M_world.TIDE_68, ref S[918])) - J.Yn(self, ref S[919])) > 6.5d) ? 1.75d : 1.05d))));
}
} else if (!J.Eq(J.Get(self, N.mode, ref S[921]), (Val)("up"))) { _ = J.Set(self, N.y, ref S[924], (J.Yn(self, ref S[922]) + (((J.T(out_202) ? LOW_19 : HIGH_18) - J.Yn(self, ref S[923])) * Lib.Min(1d, (J.N(dt_195) * (J.T(out_202) ? 0.7d : 1.5d))))));
}

_ = J.Set(J.Get(J.Get(self, N.sea, ref S[930]), N.position, ref S[931]), N.y, ref S[932], ((J.Yn(M_world.TIDE_68, ref S[927]) + J.Yn(self, ref S[928])) + (Lib.Sin((J.N(J.Get(G_196, N.time, ref S[929])) * 0.9d)) * 0.05d)));
_ = J.Set(J.Get(self, N.beam, ref S[936]), N.visible, ref S[937], (J.T(out Val t68, out_202) ? (Val)(!J.T(J.Get(J.Get(self, N.S, ref S[934]), N.open, ref S[935]))) : t68));
_ = J.Set(J.Get(self, N.hatch, ref S[941]), N.visible, ref S[942], !J.T(J.Get(J.Get(self, N.S, ref S[939]), N.open, ref S[940])));
if ((J.N(J.Get(self, N.hot, ref S[944])) > 0d)) { _ = J.Set(self, N.hot, ref S[946], (J.N(J.Get(self, N.hot, ref S[945])) - J.N(dt_195)));
if ((Lib.Random() < (J.N(dt_195) * 20d))) { _ = M_fx.spawn_19(J.Get(self, N.face, ref S[947]), J.O(L12, 0d, 2d, 0d), J.O(L13, 16747056d, 0.6d, 0.4d));
}
}
_ = J.M(J.M(J.Get(J.Get(self, N.hatchM, ref S[948]), N.color, ref S[949]), N.setHex, ref S[950], 10117696d), N.lerp, ref S[951], J.M(v2_30, N.setHex, ref S[952], 16742960d), Lib.Min(1d, (J.N(J.Get(self, N.hot, ref S[953])) / 3d)));
_ = J.M(J.M(J.Get(J.Get(self, N.hatchM, ref S[954]), N.emissive, ref S[955]), N.setHex, ref S[956], 16730640d), N.multiplyScalar, ref S[957], Lib.Min(0.9d, (J.N(J.Get(self, N.hot, ref S[958])) / 4d)));
_ = J.M(J.Get(J.Get(self, N.glow, ref S[959]), N.scale, ref S[960]), N.setScalar, ref S[961], ((J.T(J.Get(J.Get(self, N.S, ref S[962]), N.open, ref S[963])) ? 9d : 5d) + (Lib.Sin((J.N(J.Get(self, N.t, ref S[964])) * 3d)) * 0.4d)));
if ((J.T(out_202) && !J.T(J.Get(J.Get(self, N.S, ref S[965]), N.open, ref S[966])))) { double d_203 = J.N(J.M(p_198, N.distanceTo, ref S[967], J.Get(self, N.at, ref S[968])));
if (((d_203 < 34d) && !J.T(J.Get(J.Get(self, N.said, ref S[969]), N.a, ref S[970])))) { _ = J.Set(J.Get(self, N.said, ref S[972]), N.a, ref S[973], 1d);
_ = J.M(J.Get(G_196, N.ui, ref S[974]), N.call, ref S[975], "Somebody in the bell", "...so the goat says, \"That's not my hat!\"", 5d);
}
if ((((d_203 < 13d) && !J.T(J.Get(J.Get(self, N.said, ref S[976]), N.b, ref S[977]))) && (J.N(J.Get(self, N.t, ref S[979])) > 0d))) { _ = J.Set(J.Get(self, N.said, ref S[981]), N.b, ref S[982], 1d);
_ = J.Set(self, N.bT, ref S[983], 5d);
}
if (((J.Gn(self, N.bT, ref S[985]) > 0d) && (J.Set(self, N.bT, ref S[989], (J.Gn(self, N.bT, ref S[988]) - J.N(dt_195))) <= 0d))) { _ = J.M(J.Get(G_196, N.ui, ref S[990]), N.call, ref S[991], "Ember", "The hatch is rusted solid. Get it hot! Then get it wet!", 5d);
}
}
if ((J.Eq(J.Get(self, N.mode, ref S[992]), (Val)("hatch")) && (J.N(J.Get(self, N.t, ref S[994])) > 0.7d))) { _ = J.Set(self, N.mode, ref S[995], "meet");
_ = J.Set(pl_197, N.frozen, ref S[996], true);
Val f_204 = J.M(J.M(J.M(J.M(J.M(v_17, N.copy, ref S[997], J.Get(self, N.face, ref S[998])), N.sub, ref S[999], J.Get(self, N.at, ref S[1000])), N.setY, ref S[1001], 0d), N.normalize, ref S[1002]), N.clone, ref S[1003]);
_ = J.M(self, N.show, ref S[1004], o_199, J.M(J.M(J.M(J.Get(self, N.face, ref S[1005]), N.clone, ref S[1006]), N.addScaledVector, ref S[1007], f_204, 0.9d), N.setY, ref S[1008], J.Y(J.Get(self, N.at, ref S[1009]), ref S[1010])), p_198);
_ = J.M(J.Get(G_196, N.story, ref S[1011]), N.scene, ref S[1012], HATCH_26, J.F0((_42) => J.M(self, N.run, ref S[1013])));
}
if (((J.T(out_202) && J.T(J.Get(J.Get(self, N.S, ref S[1014]), N.open, ref S[1015]))) && !J.T(J.Get(self, N.mode, ref S[1016])))) { _ = J.Set(self, N.mode, ref S[1017], "wait");
_ = J.Set(self, N.y, ref S[1018], LOW_19);
_ = J.M(self, N.show, ref S[1019], o_199, J.M(J.M(J.Get(self, N.face, ref S[1020]), N.clone, ref S[1021]), N.setY, ref S[1022], J.Y(J.Get(self, N.at, ref S[1023]), ref S[1024])), J.Get(self, N.top, ref S[1025]));
}
if (J.Eq(J.Get(self, N.mode, ref S[1026]), (Val)("wait"))) { _ = J.Set(o_199, N.watch, ref S[1027], true);
}
if (J.Eq(J.Get(self, N.mode, ref S[1028]), (Val)("run"))) { Val b_205 = J.M(v_17, N.set, ref S[1029], (J.Xn(p_198, ref S[1030]) - (Lib.Sin(J.Gn(pl_197, N.yaw, ref S[1031])) * 2.2d)), J.Y(p_198, ref S[1032]), (J.Zn(p_198, ref S[1033]) - (Lib.Cos(J.Gn(pl_197, N.yaw, ref S[1034])) * 2.2d)));
double dx_206 = (J.Xn(b_205, ref S[1035]) - J.Xn(J.Get(o_199, N.pos, ref S[1036]), ref S[1037]));
double dz_207 = (J.Zn(b_205, ref S[1038]) - J.Zn(J.Get(o_199, N.pos, ref S[1039]), ref S[1040]));
double d_208 = Lib.Hypot(dx_206, dz_207);
if ((d_208 > 0.3d)) { double s_211 = Lib.Min(d_208, (J.N(dt_195) * Lib.Max(7d, (d_208 * 3d))));
_ = J.Set(J.Tmp(out Val t72, J.Get(o_199, N.pos, ref S[1041])), N.x, ref S[1043], (J.Xn(t72, ref S[1042]) + ((dx_206 / d_208) * s_211)));
_ = J.Set(J.Tmp(out Val t73, J.Get(o_199, N.pos, ref S[1044])), N.z, ref S[1046], (J.Zn(t73, ref S[1045]) + ((dz_207 / d_208) * s_211)));
_ = J.Set(o_199, N.yaw, ref S[1047], Lib.Atan2(dx_206, dz_207));
}
double y_209 = M_world.groundAt_145(J.Xn(J.Get(o_199, N.pos, ref S[1048]), ref S[1049]), J.Zn(J.Get(o_199, N.pos, ref S[1050]), ref S[1051]), (J.Yn(J.Get(o_199, N.pos, ref S[1052]), ref S[1053]) + 2d));
if ((y_209 > (-10000d))) { _ = J.Set(J.Tmp(out Val t74, J.Get(o_199, N.pos, ref S[1054])), N.y, ref S[1058], (J.Yn(t74, ref S[1055]) + ((y_209 - J.Yn(J.Get(o_199, N.pos, ref S[1056]), ref S[1057])) * Lib.Min(1d, (J.N(dt_195) * 12d)))));
}
_ = J.Set(o_199, N.watch, ref S[1059], false);
_ = J.M(o_199, N.play, ref S[1060], ((d_208 > 0.6d) ? "Running_A" : "Idle"), false, 1.3d);
double k_210 = J.N(J.M(p_198, N.distanceTo, ref S[1061], J.Get(self, N.at, ref S[1062])));
if (((k_210 > 22d) && !J.T(J.Get(J.Get(self, N.said, ref S[1063]), N.r1, ref S[1064])))) { _ = J.Set(J.Get(self, N.said, ref S[1066]), N.r1, ref S[1067], 1d);
_ = J.M(J.Get(G_196, N.ui, ref S[1068]), N.call, ref S[1069], "Orrin", "I haven't run anywhere in three years!", 3d);
}
if (((k_210 > 65d) && !J.T(J.Get(J.Get(self, N.said, ref S[1070]), N.r2, ref S[1071])))) { _ = J.Set(J.Get(self, N.said, ref S[1073]), N.r2, ref S[1074], 1d);
_ = J.M(J.Get(G_196, N.ui, ref S[1075]), N.call, ref S[1076], "Orrin", "My legs have gone to sleep! Both of them! Separately!", 3.5d);
}
if (((k_210 > 105d) && !J.T(J.Get(J.Get(self, N.said, ref S[1077]), N.r3, ref S[1078])))) { _ = J.Set(J.Get(self, N.said, ref S[1080]), N.r3, ref S[1081], 1d);
_ = J.M(J.Get(G_196, N.ui, ref S[1082]), N.call, ref S[1083], "Ember", "It's right behind us! Don't stop!", 3d);
}
if ((Lib.Random() < (J.N(dt_195) * 40d))) { double a_212 = (Lib.Random() * 6d);
_ = M_fx.burst_22(J.M(v_17, N.set, ref S[1084], (J.Xn(p_198, ref S[1085]) + (Lib.Cos(a_212) * 9d)), ((J.Yn(M_world.TIDE_68, ref S[1086]) + J.Yn(self, ref S[1087])) + 0.3d), (J.Zn(p_198, ref S[1088]) + (Lib.Sin(a_212) * 9d))), J.O(L10, 5d, 14677247d, 5d, 0.7d, 0.6d, 4d));
}
if ((J.Yn(p_198, ref S[1092]) < ((J.Yn(M_world.TIDE_68, ref S[1093]) + J.Yn(self, ref S[1094])) - 0.5d))) { _ = J.M(self, N.caught, ref S[1095]);
return default(Val);
}
if (((Lib.Hypot((J.Xn(p_198, ref S[1102]) - J.Xn(J.Get(self, N.top, ref S[1103]), ref S[1104])), (J.Zn(p_198, ref S[1105]) - J.Zn(J.Get(self, N.top, ref S[1106]), ref S[1107]))) < 3.4d) || ((Lib.Hypot((J.Xn(p_198, ref S[1118]) - J.Xn(M_world.TIDE_68, ref S[1119])), (J.Zn(p_198, ref S[1120]) - J.Zn(M_world.TIDE_68, ref S[1121]))) < Lib.Hypot((J.Xn(J.Get(self, N.top, ref S[1122]), ref S[1123]) - J.Xn(M_world.TIDE_68, ref S[1124])), (J.Zn(J.Get(self, N.top, ref S[1125]), ref S[1126]) - J.Zn(M_world.TIDE_68, ref S[1127])))) && (J.Yn(p_198, ref S[1130]) > (J.Yn(M_world.TIDE_68, ref S[1131]) + 1.5d))))) { _ = J.M(self, N.up, ref S[1132]);
return default(Val);
}
}
if (((J.Eq(J.Get(self, N.mode, ref S[1133]), (Val)("up")) && J.T(J.Get(self, N.set, ref S[1134]))) && (J.N(J.Get(self, N.t, ref S[1136])) > 0.7d))) { _ = J.M(self, N.set, ref S[1137]);
_ = J.Set(self, N.set, ref S[1138], Val.Null);
_ = J.M(J.Get(G_196, N.ui, ref S[1139]), N.fadeTo, ref S[1140], 0d, 0.8d);
_ = J.M(J.Get(G_196, N.story, ref S[1141]), N.scene, ref S[1142], SLANT_27, J.F0((_43) => { _ = J.Set(self, N.mode, ref S[1143], "stay");
_ = J.Set(pl_197, N.frozen, ref S[1144], false);
_ = J.Set(J.Get(G_196, N.cold, ref S[1146]), N.held, ref S[1147], 0d);
_ = J.M(J.Get(J.Get(G_196, N.heartOf, ref S[1148]), N.tide, ref S[1149]), N.setProgress, ref S[1150], 3d);
_ = J.M(J.Get(G_196, N.ui, ref S[1151]), N.objective, ref S[1152], "Wake the Tide Heart", 14d);
_ = J.M(G_196, N.save, ref S[1153]);
return default(Val);
}));
}
if (J.T(J.Get(J.Get(o_199, N.model, ref S[1154]), N.visible, ref S[1155]))) { _ = J.M(o_199, N.update, ref S[1156], dt_195, G_196);
}
if (J.T(J.Get(o_199, N.flame, ref S[1157]))) { _ = J.Set(J.Get(J.Get(o_199, N.flame, ref S[1160]), N.g, ref S[1161]), N.visible, ref S[1162], false);
}
if (((J.Eq(J.Get(self, N.mode, ref S[1163]), (Val)("stay")) && J.T(J.Get(J.Get(G_196, N.state, ref S[1164]), N.heart12, ref S[1165]))) && (J.N(J.M(p_198, N.distanceTo, ref S[1168], J.Get(o_199, N.pos, ref S[1169]))) > 22d))) { _ = J.Set(self, N.mode, ref S[1170], Val.Null);
_ = J.Set(J.Get(o_199, N.model, ref S[1172]), N.visible, ref S[1173], false);
}
if ((((((!J.T(J.Get(pl_197, N.frozen, ref S[1174])) && !J.T(J.Get(G_196, N.cut, ref S[1175]))) && (Lib.Hypot((J.Xn(p_198, ref S[1180]) - J.Xn(M_world.TIDE_68, ref S[1181])), (J.Zn(p_198, ref S[1182]) - J.Zn(M_world.TIDE_68, ref S[1183]))) > 56d)) && !J.T(J.Get(pl_197, N.standingOn, ref S[1184]))) && !J.Eq(J.Get(self, N.mode, ref S[1185]), (Val)("run"))) && !J.T((J.NN(out Val t81, J.Get(G_196, N.ray, ref S[1186])) ? J.Get(t81, N.riding, ref S[1187]) : default(Val))))) { if ((J.T(J.Get(pl_197, N.grounded, ref S[1188])) && (J.Yn(p_198, ref S[1192]) > ((J.Yn(M_world.TIDE_68, ref S[1193]) + J.Yn(self, ref S[1194])) + 0.2d)))) { _ = J.M((J.T(out Val t82, J.Get(self, N.dry, ref S[1195])) ? t82 : (Val)J.Set(self, N.dry, ref S[1196], (Val)new Three.Vector3())), N.copy, ref S[1197], p_198);
}
if ((((J.Yn(p_198, ref S[1201]) < ((J.Yn(M_world.TIDE_68, ref S[1202]) + J.Yn(self, ref S[1203])) - 1d)) && J.T(J.Get(self, N.dry, ref S[1204]))) || (J.T(out_202) && (J.Yn(p_198, ref S[1208]) < (J.Yn(J.Get(self, N.at, ref S[1209]), ref S[1210]) - 4d))))) { _ = M_audio.sfx_20((Val)("splash"), default(Val));
_ = J.M(J.Get(G_196, N.ui, ref S[1211]), N.flash, ref S[1212], 0.4d, "#cfefff");
_ = J.M(pl_197, N.teleport, ref S[1213], J.M(J.M(J.M(v_17, N.copy, ref S[1214], (J.T(out Val t83, J.Get(self, N.dry, ref S[1215])) ? t83 : J.Get(self, N.top, ref S[1216]))), N.setY, ref S[1217], (J.Yn((J.T(out Val t84, J.Get(self, N.dry, ref S[1218])) ? t84 : J.Get(self, N.top, ref S[1219])), ref S[1220]) + 0.3d)), N.clone, ref S[1221]));
_ = J.Set(pl_197, N.iframes, ref S[1222], 1d);
_ = J.M(G_196, N.snapCamera, ref S[1223]);
}
}
return default(Val);
}
}
}
