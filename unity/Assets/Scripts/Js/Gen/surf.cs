// Written by unity/tools/translate from src/surf.js. Do not edit: change the browser game and run the tool again.
#pragma warning disable
using System;
using Unity.IL2CPP.CompilerServices;

namespace Wisp.Js {
[Il2CppSetOption(Option.NullChecks, false), Il2CppSetOption(Option.ArrayBoundsChecks, false)]
public static class M_surf {
static readonly Site[] S = new Site[1259];
static readonly Lit L0 = new Lit(N.a, N.r, N.y, N.g);
static readonly Lit L1 = new Lit(N.ledge, N.g);
static readonly Lit L2 = new Lit(N.a, N.r, N.y, N.R);
static readonly Lit L3 = new Lit(N.l);
static readonly Lit L4 = new Lit(N.color, N.side);
static readonly Lit L5 = new Lit(N.color);
static readonly Lit L6 = new Lit(N.s, N.bs);
static readonly Lit L7 = new Lit(N.color, N.transparent, N.opacity, N.depthWrite, N.side);
static readonly Lit L8 = new Lit(N.i, N.p, N.spring, N.@base, N.jet, N.h, N.on, N.k);
static readonly Lit L9 = new Lit(N.name, N.p, N.n, N.len, N.gaps, N.wet, N.ever);
static readonly Lit L10 = new Lit(N.ch, N.s, N.d);
static readonly Lit L11 = new Lit(N.a, N.b, N.w);
static readonly Lit L12 = new Lit(N.x, N.z, N.r, N.top, N.bottom);
static readonly Lit L13 = new Lit(N.x, N.z, N.r, N.top, N.bottom, N.solid);
static readonly Lit L14 = new Lit(N.a, N.b, N.head, N.t);
static readonly Lit L15 = new Lit(N.n, N.color, N.speed, N.life, N.size, N.up);
static readonly Lit L16 = new Lit(N.ch, N.s, N.lat, N.v);
static readonly Lit L17 = new Lit(N.ch, N.v);
static readonly Lit L18 = new Lit(N.grounded, N.standingOn, N.launched, N.jumpsUsed, N.doubled, N.airDodges, N.airDodged, N.gustJumped, N.airT, N.coyote, N.jumpBuf, N.longJ, N.flingV);
static readonly Lit L19 = new Lit(N.x, N.y, N.z);
static readonly Lit L20 = new Lit(N.color, N.life, N.size, N.gravity);
static readonly Lit L21 = new Lit(N.n, N.color, N.speed, N.life, N.size, N.up, N.gravity);
static readonly Lit L22 = new Lit(N.n, N.color, N.speed, N.life, N.size);
static readonly Lit L23 = new Lit(N.color, N.life, N.size);
static readonly Lit L24 = new Lit(N.transparent, N.depthWrite, N.fog, N.side, N.uniforms, N.vertexShader, N.fragmentShader);
static readonly Lit L25 = new Lit(N.uA, N.uB, N.uK);
static readonly Lit L26 = new Lit(N.value);
public static Val v_17;
public static double R_18;
public static double STEP_19;
public static double W_20;
public static double REACH_21;
public static double WET_T_22;
public static double WAVE_23;
public static double HEAD_24;
public static double BASE_V_25;
public static double MAX_V_26;
public static double HOP_27;
public static Val UP_28;
public static Val DOWN_29;
public static Val TAIL_30;
public static Val GAPS_31;
public static Val THORNS_32;
public static Val LANDS_33;
public static Val CIS_34;
public static readonly Cls Surf_35 = new Cls("Surf");
internal static bool begun;
// As before the first start: nothing of the last one is held on to.
public static void Again() { begun = false; v_17 = default(Val); R_18 = default(double); STEP_19 = default(double); W_20 = default(double); REACH_21 = default(double); WET_T_22 = default(double); WAVE_23 = default(double); HEAD_24 = default(double); BASE_V_25 = default(double); MAX_V_26 = default(double); HOP_27 = default(double); UP_28 = default(Val); DOWN_29 = default(Val); TAIL_30 = default(Val); GAPS_31 = default(Val); THORNS_32 = default(Val); LANDS_33 = default(Val); CIS_34 = default(Val); }
public static void Init() { if (begun) return; begun = true;
M_world.Init();
M_shaders.Init();
M_fx.Init();
M_audio.Init();
M_input.Init();
M_entities.Init();
M_road.Init();
Main();
}
static Val Main() { Val self = default(Val);
v_17 = (Val)new Three.Vector3();
R_18 = (Math.PI / 180d);
STEP_19 = 1.2d;
W_20 = 1.7d;
REACH_21 = 80d;
WET_T_22 = 9d;
WAVE_23 = 78d;
HEAD_24 = 40d;
BASE_V_25 = 20d;
MAX_V_26 = 36d;
HOP_27 = 13d;
UP_28 = J.A(J.A(150d, 50d, 1.6d), J.A(128d, 53d, 5d), J.A(100d, 54d, 6d), J.A(60d, 54d, 9d), J.A(0d, 54d, 11.6d), J.A((-48d), 49d, 13.8d), J.A((-100d), 54d, 20d), J.A((-170d), 54d, 28d), J.A((-230d), 54d, 35d), J.A((-258d), 52d, 38.4d));
DOWN_29 = J.A(J.A(90d, 42d, 37.6d), J.A(70d, 40d, 36d), J.A(40d, 40d, 26d), J.A(15d, 40d, 24d), J.A(5d, 40d, 25.5d), J.A((-30d), 40d, 17d), J.A((-70d), 40d, 14.5d), J.A((-85d), 40d, 16d), J.A((-125d), 40d, 10d), J.A((-165d), 40d, 8.4d));
TAIL_30 = J.A(J.A((-38.5d), 0d, 7.6d), J.A((-34d), 8d, 7.2d), J.A((-27d), 12d, 7.6d), J.A((-20d), 12d, 9.6d));
GAPS_31 = J.A(J.A(104d, 6d), J.A(25d, 8d), J.A((-82d), 9d), J.A((-212d), 10d));
THORNS_32 = J.A(82d, (-14d), (-130d), (-244d));
LANDS_33 = J.A(J.O(L0, 60d, 48.4d, 9d, J.A(60d, 60d)), J.O(L1, true, J.A((-66d), 55d)), J.O(L0, (-170d), 48.4d, 28d, J.A((-170d), 60d)));
CIS_34 = J.O(L2, 95d, 47d, 38d, 6.6d);
Surf_35.Setup(default(Val));
Surf_35.ctor = (Fn)J.F1(Surf_35_ctor).o;
Surf_35.Getter(N.taken, J.F0(Surf_35_get_taken));
Surf_35.Getter(N.busy, J.F0(Surf_35_get_busy));
Surf_35.Getter(N.T, J.F0(Surf_35_get_T));
Surf_35.Getter(N.after, J.F0(Surf_35_get_after));
Surf_35.Method(N.settle, J.F0(Surf_35_settle));
Surf_35.Method(N.flume, J.F2(Surf_35_flume));
Surf_35.Method(N.pt, J.F3(Surf_35_pt));
Surf_35.Method(N.dir, J.F3(Surf_35_dir));
Surf_35.Method(N.gapAt, J.F2(Surf_35_gapAt));
Surf_35.Method(N.nearest, J.F3(Surf_35_nearest));
Surf_35.Method(N.build, J.F1(Surf_35_build));
Surf_35.Method(N.deck, J.F3(Surf_35_deck));
Surf_35.Method(N.wetAt, J.F2(Surf_35_wetAt));
Surf_35.Method(N.pour, J.F3(Surf_35_pour));
Surf_35.Method(N.waterAt, J.F2(Surf_35_waterAt));
Surf_35.Method(N.cast, J.F1(Surf_35_cast));
Surf_35.Method(N.gust, J.F0(Surf_35_gust));
Surf_35.Method(N.fireAt, J.F0(Surf_35_fireAt));
Surf_35.Method(N.solidHit, J.F1(Surf_35_solidHit));
Surf_35.Method(N.interact, J.F0(Surf_35_interact));
Surf_35.Method(N.targets, J.F3(Surf_35_targets));
Surf_35.Getter(N.riding, J.F0(Surf_35_get_riding));
Surf_35.Method(N.ride, J.F4(Surf_35_ride));
Surf_35.Method(N.off, J.F0(Surf_35_off));
Surf_35.Method(N.fly, J.F2(Surf_35_fly));
Surf_35.Method(N.swing, J.F3(Surf_35_swing));
Surf_35.Method(N.burstOut, J.F0(Surf_35_burstOut));
Surf_35.Method(N.wake, J.F0(Surf_35_wake));
Surf_35.Method(N.reach, J.F2(Surf_35_reach));
Surf_35.Method(N.update, J.F1(Surf_35_update));
return default(Val);
}
public static Val Surf_35_ctor(Val self, Val G_37) { Val c_38 = default(Val);
double seed_42 = default(double);
Val rand_43 = default(Val);
_ = J.Set(self, N.G, ref S[0], G_37);
_ = J.Set(self, N.t, ref S[1], 0d);
_ = J.Set(self, N.stage, ref S[2], 0d);
_ = J.Set(self, N.cur, ref S[3], Val.Null);
_ = J.Set(self, N.hop, ref S[4], Val.Null);
_ = J.Set(self, N.S, ref S[10], (J.T(out Val t1, J.Get(J.Get(G_37, N.state, ref S[5]), N.surf, ref S[6])) ? t1 : J.Set(J.Get(G_37, N.state, ref S[8]), N.surf, ref S[9], J.O(L3, J.A(0d, 0d, 0d)))));
c_38 = J.Set(self, N.c, ref S[11], M_world.P_148((Val)("mist"), 0d, 0d, 0d));
_ = J.Set(c_38, N.y, ref S[12], 4d);
_ = J.Set(self, N.wood, ref S[13], M_shaders.patchLit_16((Val)new Three.MeshLambertMaterial(J.O(L4, 8806460d, Three.DoubleSide))));
_ = J.Set(self, N.stone, ref S[14], M_shaders.patchLit_16((Val)new Three.MeshLambertMaterial(J.O(L5, 9211804d))));
Val polar_39(Val l_44) => J.M(l_44, N.map, ref S[15], J.F1((_3, p3_0) => { Val a_45 = J.At(p3_0, 0d);
Val r_46 = J.At(p3_0, 1d);
Val y_47 = J.At(p3_0, 2d);
return (Val)new Three.Vector3((J.Xn(c_38, ref S[16]) + (Lib.Cos((J.N(a_45) * R_18)) * J.N(r_46))), J.Add(J.Y(c_38, ref S[17]), y_47), (J.Zn(c_38, ref S[18]) + (Lib.Sin((J.N(a_45) * R_18)) * J.N(r_46)))); }));
Val arc_40(Val l_48) { Val o_49 = J.A();
{ double i_50_o = 0d;
for (; (i_50_o < (J.Len(l_48) - 1d)); i_50_o++) { double i_50 = i_50_o;
{ double n_51 = default(double);
n_51 = Math.Ceiling((Math.Abs((J.N(J.At(J.At(l_48, (i_50 + 1d)), 0d)) - J.N(J.At(J.At(l_48, i_50), 0d)))) / 6d));
{ double k_52_o = 0d;
for (; (k_52_o < n_51); k_52_o++) { double k_52 = k_52_o;
{ _ = J.M(o_49, N.push, ref S[19], J.M(J.At(l_48, i_50), N.map, ref S[20], J.F2((_5, q_53, j_54) => J.Add(q_53, (Val)((((J.N(J.GetK(J.At(l_48, (i_50 + 1d)), j_54)) - J.N(q_53)) * k_52) / n_51))))));
} } }
} } }
_ = J.M(o_49, N.push, ref S[21], J.At(l_48, (J.Len(l_48) - 1d)));
return o_49;
}
_ = J.Set(self, N.up, ref S[23], J.M(self, N.flume, ref S[22], polar_39(arc_40(UP_28)), "up"));
_ = J.Set(self, N.down, ref S[30], J.M(self, N.flume, ref S[24], J.M(polar_39(arc_40(DOWN_29)), N.concat, ref S[25], J.M(TAIL_30, N.map, ref S[26], J.F1((_6, p6_0) => { Val x_55 = J.At(p6_0, 0d);
Val z_56 = J.At(p6_0, 1d);
Val y_57 = J.At(p6_0, 2d);
return (Val)new Three.Vector3(J.Add(J.X(c_38, ref S[27]), x_55), J.Add(J.Y(c_38, ref S[28]), y_57), J.Add(J.Z(c_38, ref S[29]), z_56)); }))), "down"));
_ = J.Set(self, N.all, ref S[33], J.A(J.Get(self, N.up, ref S[31]), J.Get(self, N.down, ref S[32])));
double at_41(Val a_58) { Val q_59 = J.M(v_17, N.set, ref S[34], (J.Xn(c_38, ref S[35]) + (Lib.Cos((J.N(a_58) * R_18)) * 54d)), 0d, (J.Zn(c_38, ref S[36]) + (Lib.Sin((J.N(a_58) * R_18)) * 54d)));
Val n_60 = J.Get(J.Get(self, N.up, ref S[37]), N.n, ref S[38]);
double b_61 = 0d;
double bd_62 = 1000000000d;
double want_63 = (((150d - J.N(a_58)) / 406d) * J.N(n_60));
{ double i_64 = Lib.Max(0d, Math.Floor((want_63 - (J.N(n_60) * 0.12d))));
for (; (i_64 < Lib.Min(J.N(n_60), (want_63 + (J.N(n_60) * 0.12d)))); i_64++) { { Val p_65 = J.At(J.Get(J.Get(self, N.up, ref S[39]), N.p, ref S[40]), i_64);
double d_66 = Lib.Hypot((J.Xn(p_65, ref S[41]) - J.Xn(q_59, ref S[42])), (J.Zn(p_65, ref S[43]) - J.Zn(q_59, ref S[44])));
if ((d_66 < bd_62)) { _ = (bd_62 = d_66);
_ = (b_61 = i_64);
}
} } }
return (b_61 * STEP_19);
}
_ = J.Set(J.Get(self, N.up, ref S[47]), N.gaps, ref S[48], J.M(GAPS_31, N.map, ref S[46], J.F1((_8, p8_0) => { Val a_67 = J.At(p8_0, 0d);
Val w_68 = J.At(p8_0, 1d);
double s_69 = at_41(a_67);
return J.A((s_69 - (J.N(w_68) / 2d)), (s_69 + (J.N(w_68) / 2d)));
})));
{ Arr t4 = J.It(J.Get(self, N.all, ref S[49])); for (int it4 = 0; it4 < t4.n; it4++) { Val ch_70 = t4.a[it4];
{ _ = J.M(self, N.build, ref S[50], ch_70);
} } }
seed_42 = 7d;
rand_43 = J.F0((_9) => (Val)(((seed_42 = ((seed_42 * 16807d) % 2147483647d)) / 2147483647d)));
_ = J.Set(self, N.thorns, ref S[69], J.M(THORNS_32, N.map, ref S[51], J.F1((_10, a_71) => { Val q_73 = default(Val);
Val d_74 = default(Val);
double s_72 = at_41(a_71);
q_73 = J.M(self, N.pt, ref S[52], J.Get(self, N.up, ref S[53]), s_72, (Val)new Three.Vector3());
d_74 = J.M(self, N.dir, ref S[54], J.Get(self, N.up, ref S[55]), s_72);
Val bs_75 = J.M(J.A((-1.1d), 1.1d), N.map, ref S[56], J.F1((_11, k_76) => { Val b_77 = J.New((Val)M_entities.Bramble_61, (Val)new Three.Vector3((J.Xn(q_73, ref S[57]) - (J.Zn(d_74, ref S[58]) * J.N(k_76))), J.Y(q_73, ref S[59]), (J.Zn(q_73, ref S[60]) + (J.Xn(d_74, ref S[61]) * J.N(k_76)))), J.Get(G_37, N.scene, ref S[62]), rand_43, 1d);
_ = J.Set(J.Get(b_77, N.col, ref S[65]), N.bottom, ref S[66], (J.Yn(q_73, ref S[64]) - 1d));
_ = J.M(J.Get(G_37, N.brambles, ref S[67]), N.push, ref S[68], b_77);
return b_77;
}));
return J.O(L6, s_72, bs_75);
})));
_ = J.Set(self, N.lands, ref S[123], J.M(LANDS_33, N.map, ref S[70], J.F2((_12, l_78, i_79) => { Val p_80 = default(Val);
if (J.T(J.Get(l_78, N.ledge, ref S[71]))) { _ = (p_80 = M_world.P_148((Val)("ledge"), 0d, 0d, 0d));
} else { _ = (p_80 = (Val)new Three.Vector3((J.Xn(c_38, ref S[72]) + (Lib.Cos((J.N(J.Get(l_78, N.a, ref S[73])) * R_18)) * J.Gn(l_78, N.r, ref S[74]))), (J.Yn(c_38, ref S[75]) + J.Yn(l_78, ref S[76])), (J.Zn(c_38, ref S[77]) + (Lib.Sin((J.N(J.Get(l_78, N.a, ref S[78])) * R_18)) * J.Gn(l_78, N.r, ref S[79])))));
_ = J.M(self, N.deck, ref S[80], p_80, 3.9d);
}
Val spring_81 = J.New((Val)M_entities.Spring_59, i_79, p_80, J.Get(G_37, N.scene, ref S[81]));
_ = J.M(J.Get(J.Get(spring_81, N.obj, ref S[82]), N.scale, ref S[83]), N.setScalar, ref S[84], 0.8d);
Val col_82 = J.At(M_world.colliders_155, (J.Len(M_world.colliders_155) - 1d));
_ = J.Set(col_82, N.bottom, ref S[86], (J.Yn(p_80, ref S[85]) - 1d));
_ = J.Set(col_82, N.r, ref S[87], 1.4d);
_ = J.Set(J.Get(spring_81, N.beacon, ref S[89]), N.visible, ref S[90], false);
double x_83 = (J.Xn(c_38, ref S[91]) + (Lib.Cos((J.N(J.At(J.Get(l_78, N.g, ref S[92]), 0d)) * R_18)) * J.N(J.At(J.Get(l_78, N.g, ref S[93]), 1d))));
double z_84 = (J.Zn(c_38, ref S[94]) + (Lib.Sin((J.N(J.At(J.Get(l_78, N.g, ref S[95]), 0d)) * R_18)) * J.N(J.At(J.Get(l_78, N.g, ref S[96]), 1d))));
Val base_85 = (Val)new Three.Vector3(x_83, M_world.groundAt_145(x_83, z_84, (J.Yn(c_38, ref S[97]) + 8d)), z_84);
Val ring_86 = (Val)new Three.Mesh((Val)new Three.TorusGeometry(1.7d, 0.4d, 7d, 18d), J.Get(self, N.stone, ref S[98]));
_ = J.Set(J.Get(ring_86, N.rotation, ref S[100]), N.x, ref S[101], (Math.PI / 2d));
_ = J.Set(J.Tmp(out Val t8, J.M(J.Get(ring_86, N.position, ref S[102]), N.copy, ref S[103], base_85)), N.y, ref S[105], (J.Yn(t8, ref S[104]) + 0.25d));
_ = J.Set(ring_86, N.castShadow, ref S[107], J.Set(ring_86, N.receiveShadow, ref S[106], true));
_ = J.M(J.Get(G_37, N.scene, ref S[108]), N.add, ref S[109], ring_86);
Val jet_87 = (Val)new Three.Mesh(J.M((Val)new Three.CylinderGeometry(1.1d, 1.5d, 1d, 14d, 1d, true), N.translate, ref S[110], 0d, 0.5d, 0d), (J.T(out Val t9, J.Get(self, N.jetMat, ref S[111])) ? t9 : (Val)J.Set(self, N.jetMat, ref S[112], (Val)new Three.MeshBasicMaterial(J.O(L7, 10476799d, true, 0.42d, false, Three.DoubleSide)))));
_ = J.M(J.Get(jet_87, N.position, ref S[113]), N.copy, ref S[114], base_85);
_ = J.Set(J.Get(jet_87, N.scale, ref S[116]), N.y, ref S[117], 0.01d);
_ = J.Set(jet_87, N.visible, ref S[118], false);
_ = J.M(J.Get(G_37, N.scene, ref S[119]), N.add, ref S[120], jet_87);
return J.O(L8, i_79, p_80, spring_81, base_85, jet_87, ((J.Yn(p_80, ref S[121]) - J.Yn(base_85, ref S[122])) + 4d), false, 0d);
})));
{ Val p_88 = J.Set(self, N.cis, ref S[132], (Val)new Three.Vector3((J.Xn(c_38, ref S[124]) + (Lib.Cos((J.N(J.Get(CIS_34, N.a, ref S[125])) * R_18)) * J.Gn(CIS_34, N.r, ref S[126]))), (J.Yn(c_38, ref S[127]) + J.Yn(CIS_34, ref S[128])), (J.Zn(c_38, ref S[129]) + (Lib.Sin((J.N(J.Get(CIS_34, N.a, ref S[130])) * R_18)) * J.Gn(CIS_34, N.r, ref S[131])))));
_ = J.M(self, N.deck, ref S[133], p_88, J.Get(CIS_34, N.R, ref S[134]), true);
Val rim_89 = (Val)new Three.Mesh((Val)new Three.TorusGeometry(3d, 0.45d, 8d, 28d), J.Get(self, N.stone, ref S[135]));
_ = J.Set(J.Get(rim_89, N.rotation, ref S[137]), N.x, ref S[138], (Math.PI / 2d));
_ = J.Set(J.Tmp(out Val t12, J.M(J.Get(rim_89, N.position, ref S[139]), N.copy, ref S[140], p_88)), N.y, ref S[142], (J.Yn(t12, ref S[141]) + 0.35d));
_ = J.Set(rim_89, N.castShadow, ref S[143], true);
_ = J.M(J.Get(G_37, N.scene, ref S[144]), N.add, ref S[145], rim_89);
_ = J.Set(self, N.pool, ref S[147], (Val)new Three.Mesh(J.M((Val)new Three.CircleGeometry(2.9d, 28d), N.rotateX, ref S[146], ((-Math.PI) / 2d)), (Val)new Three.MeshBasicMaterial(J.O(L5, 4168400d))));
_ = J.Set(J.Tmp(out Val t13, J.M(J.Get(J.Get(self, N.pool, ref S[148]), N.position, ref S[149]), N.copy, ref S[150], p_88)), N.y, ref S[152], (J.Yn(t13, ref S[151]) + 0.42d));
_ = J.M(J.Get(G_37, N.scene, ref S[153]), N.add, ref S[154], J.Get(self, N.pool, ref S[155]));
_ = J.Set(self, N.glow, ref S[156], M_fx.glowSprite_24((Val)(16761962d), 11d, 0.5d));
_ = J.Set(J.Tmp(out Val t14, J.M(J.Get(J.Get(self, N.glow, ref S[157]), N.position, ref S[158]), N.copy, ref S[159], p_88)), N.y, ref S[161], (J.Yn(t14, ref S[160]) + 2d));
_ = J.M(J.Get(G_37, N.scene, ref S[162]), N.add, ref S[163], J.Get(self, N.glow, ref S[164]));
_ = J.Set(self, N.cork, ref S[165], M_road.chunk_26(1.55d, 8d));
_ = J.Set(J.Get(J.Get(self, N.cork, ref S[168]), N.userData, ref S[169]), N.global, ref S[170], false);
_ = J.Set(J.Tmp(out Val t16, J.M(J.Get(J.Get(self, N.cork, ref S[171]), N.position, ref S[172]), N.copy, ref S[173], p_88)), N.y, ref S[175], (J.Yn(t16, ref S[174]) + 0.9d));
_ = J.M(J.Get(G_37, N.scene, ref S[176]), N.add, ref S[177], J.Get(self, N.cork, ref S[178]));
}
_ = J.M(J.Get(self, N.lands, ref S[179]), N.forEach, ref S[180], J.F1((_13, l_90) => { if (J.T(J.GetK(J.Get(J.Get(self, N.S, ref S[181]), N.l, ref S[182]), J.Get(l_90, N.i, ref S[183])))) { _ = J.M(self, N.reach, ref S[184], l_90, true);
}
return default(Val);
}));
if (J.T(J.Get(J.Get(G_37, N.state, ref S[185]), N.heart2, ref S[186]))) { _ = J.M(self, N.settle, ref S[187]);
}
return default(Val);
}
public static Val Surf_35_get_taken(Val self) { return (Val)(((J.N(J.Get(self, N.stage, ref S[189])) > 0d) || !!J.T(J.Get(J.Get(J.Get(self, N.G, ref S[190]), N.state, ref S[191]), N.heart2, ref S[192]))));
}
public static Val Surf_35_get_busy(Val self) { return (Val)(((J.Eq(J.Get(self, N.stage, ref S[193]), (Val)(1d)) || J.Eq(J.Get(self, N.stage, ref S[194]), (Val)(2d))) || ((J.N(J.Get(self, N.t, ref S[197])) - J.N((J.NN(out Val t20, J.Get(self, N.landT, ref S[198])) ? t20 : (Val)((-99d))))) < 6d)));
}
public static Val Surf_35_get_T(Val self) { return J.Get(self, N.cis, ref S[199]);
}
public static Val Surf_35_get_after(Val self) { return (Val)("Ride it down");
}
public static Val Surf_35_settle(Val self) { _ = J.Set(self, N.stage, ref S[200], 3d);
{ Arr t21 = J.It(J.Get(self, N.thorns, ref S[201])); for (int it21 = 0; it21 < t21.n; it21++) { Val th_91 = t21.a[it21];
{ { Arr t22 = J.It(J.Get(th_91, N.bs, ref S[202])); for (int it22 = 0; it22 < t22.n; it22++) { Val b_92 = t22.a[it22];
{ if (J.Eq(J.Get(b_92, N.state, ref S[203]), (Val)(0d))) { _ = J.Set(b_92, N.state, ref S[204], 1d);
_ = J.Set(b_92, N.t, ref S[205], 2d);
}
} } }
} } }
{ Arr t23 = J.It(J.Get(self, N.all, ref S[206])); for (int it23 = 0; it23 < t23.n; it23++) { Val ch_93 = t23.a[it23];
{ _ = J.Set(ch_93, N.ever, ref S[207], true);
} } }
{ Arr t24 = J.It(J.Get(self, N.lands, ref S[208])); for (int it24 = 0; it24 < t24.n; it24++) { Val l_94 = t24.a[it24];
{ _ = J.M(self, N.reach, ref S[209], l_94, true);
} } }
_ = J.Set(J.Get(self, N.glow, ref S[214]), N.visible, ref S[215], J.Set(J.Get(self, N.cork, ref S[212]), N.visible, ref S[213], false));
return default(Val);
}
public static Val Surf_35_flume(Val self, Val ctrl_95, Val name_96) { Val curve_97 = (Val)new Three.CatmullRomCurve3(ctrl_95, false, "centripetal");
Val len_98 = J.M(curve_97, N.getLength, ref S[216]);
_ = J.Set(curve_97, N.arcLengthDivisions, ref S[217], 1200d);
_ = J.M(curve_97, N.updateArcLengths, ref S[218]);
double n_99 = Math.Floor((J.N(len_98) / STEP_19));
Val p_100 = J.A();
{ double i_101 = 0d;
for (; (i_101 <= n_99); i_101++) { { _ = J.M(p_100, N.push, ref S[219], J.M(curve_97, N.getPointAt, ref S[220], (i_101 / n_99)));
} } }
{ Arr t27 = J.It(p_100); for (int it27 = 0; it27 < t27.n; it27++) { Val q_102 = t27.a[it27];
{ double g_103 = M_world.groundAt_145(J.Xn(q_102, ref S[221]), J.Zn(q_102, ref S[222]), (J.Yn(q_102, ref S[223]) + 3d));
if (((g_103 > (J.Yn(q_102, ref S[225]) - 0.7d)) && (g_103 < (J.Yn(q_102, ref S[227]) + 4d)))) { _ = J.Set(q_102, N.y, ref S[228], (g_103 + 0.7d));
}
} } }
{ double k_104 = 0d;
for (; (k_104 < 6d); k_104++) { { { double i_105 = 1d;
for (; (i_105 < n_99); i_105++) { { _ = J.Set(J.At(p_100, i_105), N.y, ref S[232], (((J.Yn(J.At(p_100, (i_105 - 1d)), ref S[229]) + (J.Yn(J.At(p_100, i_105), ref S[230]) * 2d)) + J.Yn(J.At(p_100, (i_105 + 1d)), ref S[231])) / 4d));
} } }
} } }
return J.O(L9, name_96, p_100, n_99, (n_99 * STEP_19), J.A(), Val.Null, false);
}
public static Val Surf_35_pt(Val self, Val ch_106, Val s_107, Val p20_2) { Val o_108 = J.Def(p20_2) ? p20_2 : (Val)new Three.Vector3();
double f_109 = Lib.Max(0d, Lib.Min((J.N(J.Get(ch_106, N.n, ref S[233])) - 0.001d), (J.N(s_107) / STEP_19)));
double i_110 = Math.Floor(f_109);
return J.M(o_108, N.lerpVectors, ref S[234], J.At(J.Get(ch_106, N.p, ref S[235]), i_110), J.At(J.Get(ch_106, N.p, ref S[236]), (i_110 + 1d)), (f_109 - i_110));
}
public static Val Surf_35_dir(Val self, Val ch_111, Val s_112, Val p21_2) { Val o_113 = J.Def(p21_2) ? p21_2 : (Val)new Three.Vector3();
double i_114 = Lib.Max(1d, Lib.Min((J.N(J.Get(ch_111, N.n, ref S[237])) - 1d), Lib.Round((J.N(s_112) / STEP_19))));
return J.M(J.M(o_113, N.subVectors, ref S[238], J.At(J.Get(ch_111, N.p, ref S[239]), (i_114 + 1d)), J.At(J.Get(ch_111, N.p, ref S[240]), (i_114 - 1d))), N.normalize, ref S[241]);
}
public static Val Surf_35_gapAt(Val self, Val ch_115, Val s_116) { return J.M(J.Get(ch_115, N.gaps, ref S[242]), N.find, ref S[243], J.F1((_23, g_117) => (Val)((J.Gt(s_116, J.At(g_117, 0d)) && J.Lt(s_116, J.At(g_117, 1d))))));
}
public static Val Surf_35_nearest(Val self, Val ch_118, Val q_119, Val p24_2) { Val dy_120 = J.Def(p24_2) ? p24_2 : (Val)(3d);
double b_121 = (-1d);
double bd_122 = 1000000000d;
{ double i_123 = 0d;
for (; (i_123 <= J.N(J.Get(ch_118, N.n, ref S[245]))); i_123++) { { Val p_124 = J.At(J.Get(ch_118, N.p, ref S[246]), i_123);
if ((Math.Abs((J.Yn(p_124, ref S[249]) - J.Yn(q_119, ref S[250]))) > J.N(dy_120))) { continue;
}
double d_125 = (Math.Pow((J.Xn(p_124, ref S[251]) - J.Xn(q_119, ref S[252])), 2d) + Math.Pow((J.Zn(p_124, ref S[253]) - J.Zn(q_119, ref S[254])), 2d));
if ((d_125 < bd_122)) { _ = (bd_122 = d_125);
_ = (b_121 = i_123);
}
} } }
return ((b_121 < 0d) ? Val.Null : J.O(L10, ch_118, (b_121 * STEP_19), Math.Sqrt(bd_122)));
}
public static Val Surf_35_build(Val self, Val ch_126) { Val im_143 = default(Val);
Val G_127 = J.Get(self, N.G, ref S[255]);
Val prof_128 = J.A(J.A(((-W_20) - 0.18d), 0.85d), J.A(((-W_20) - 0.18d), (-0.32d)), J.A((W_20 + 0.18d), (-0.32d)), J.A((W_20 + 0.18d), 0.85d), J.A(W_20, 0.85d), J.A(W_20, 0d), J.A((-W_20), 0d), J.A((-W_20), 0.85d), J.A(((-W_20) - 0.18d), 0.85d));
Val pos_129 = J.A();
Val idx_130 = J.A();
Val wp_131 = J.A();
Val wu_132 = J.A();
Val wi_133 = J.A();
Val d_134 = (Val)new Three.Vector3();
double prev_135 = (-1d);
double wprev_136 = (-1d);
{ double i_144 = 0d;
for (; (i_144 <= J.N(J.Get(ch_126, N.n, ref S[257]))); i_144++) { { Val p_145 = J.At(J.Get(ch_126, N.p, ref S[258]), i_144);
bool open_146 = !J.T(J.M(self, N.gapAt, ref S[259], ch_126, (i_144 * STEP_19)));
_ = J.M(self, N.dir, ref S[260], ch_126, (i_144 * STEP_19), d_134);
double h_147 = Lib.Hypot(J.Xn(d_134, ref S[261]), J.Zn(d_134, ref S[262]));
double sx_148 = ((-J.Zn(d_134, ref S[263])) / h_147);
double sz_149 = (J.Xn(d_134, ref S[264]) / h_147);
if (open_146) { double b_151 = (J.Len(pos_129) / 3d);
{ Arr t30 = J.It(prof_128); for (int it30 = 0; it30 < t30.n; it30++) { Val a_152 = J.At(t30.a[it30], 0d);
Val y_153 = J.At(t30.a[it30], 1d);
{ _ = J.M(pos_129, N.push, ref S[265], (J.Xn(p_145, ref S[266]) + (sx_148 * J.N(a_152))), J.Add(J.Y(p_145, ref S[267]), y_153), (J.Zn(p_145, ref S[268]) + (sz_149 * J.N(a_152))));
} } }
if ((prev_135 >= 0d)) { { double k_154 = 0d;
for (; (k_154 < (J.Len(prof_128) - 1d)); k_154++) { { _ = J.M(idx_130, N.push, ref S[269], (prev_135 + k_154), (b_151 + k_154), ((prev_135 + k_154) + 1d), (b_151 + k_154), ((b_151 + k_154) + 1d), ((prev_135 + k_154) + 1d));
} } }
}
_ = (prev_135 = b_151);
} else { _ = (prev_135 = (-1d));
}
double w_150 = (J.Len(wp_131) / 3d);
{ Arr t31 = J.It(J.A((-W_20), W_20)); for (int it31 = 0; it31 < t31.n; it31++) { Val a_155 = t31.a[it31];
{ _ = J.M(wp_131, N.push, ref S[270], (J.Xn(p_145, ref S[271]) + (sx_148 * J.N(a_155))), (J.Yn(p_145, ref S[272]) + 0.34d), (J.Zn(p_145, ref S[273]) + (sz_149 * J.N(a_155))));
_ = J.M(wu_132, N.push, ref S[274], (J.N(a_155) / W_20), (i_144 * STEP_19));
} } }
if ((wprev_136 >= 0d)) { _ = J.M(wi_133, N.push, ref S[275], wprev_136, w_150, (wprev_136 + 1d), w_150, (w_150 + 1d), (wprev_136 + 1d));
}
_ = (wprev_136 = w_150);
} } }
Val g_137 = (Val)new Three.BufferGeometry();
_ = J.M(g_137, N.setAttribute, ref S[276], "position", (Val)new Three.Float32BufferAttribute(pos_129, 3d));
_ = J.M(g_137, N.setIndex, ref S[277], idx_130);
Val flat_138 = J.M(g_137, N.toNonIndexed, ref S[278]);
_ = J.M(flat_138, N.computeVertexNormals, ref S[279]);
Val m_139 = (Val)new Three.Mesh(flat_138, J.Get(self, N.wood, ref S[280]));
_ = J.Set(J.Get(m_139, N.userData, ref S[282]), N.look, ref S[283], "plain");
_ = J.Set(J.Get(m_139, N.userData, ref S[285]), N.crisp, ref S[286], true);
_ = J.Set(m_139, N.castShadow, ref S[288], J.Set(m_139, N.receiveShadow, ref S[287], true));
_ = J.M(J.Get(G_127, N.scene, ref S[289]), N.add, ref S[290], m_139);
Val wg_140 = (Val)new Three.BufferGeometry();
_ = J.M(wg_140, N.setAttribute, ref S[291], "position", (Val)new Three.Float32BufferAttribute(wp_131, 3d));
_ = J.M(wg_140, N.setAttribute, ref S[292], "uv", (Val)new Three.Float32BufferAttribute(wu_132, 2d));
_ = J.M(wg_140, N.setIndex, ref S[293], wi_133);
_ = J.Set(ch_126, N.mat, ref S[294], waterMat_36());
_ = J.Set(ch_126, N.water, ref S[296], (Val)new Three.Mesh(wg_140, J.Get(ch_126, N.mat, ref S[295])));
_ = J.Set(J.Get(J.Get(ch_126, N.water, ref S[299]), N.userData, ref S[300]), N.crisp, ref S[301], true);
_ = J.Set(J.Get(ch_126, N.water, ref S[303]), N.visible, ref S[304], false);
_ = J.M(J.Get(G_127, N.scene, ref S[305]), N.add, ref S[306], J.Get(ch_126, N.water, ref S[307]));
{ double i_156_o = 0d;
for (; (i_156_o < J.N(J.Get(ch_126, N.n, ref S[309]))); _ = (i_156_o += 5d)) { double i_156 = i_156_o;
{ double j_157 = default(double);
j_157 = Lib.Min(J.N(J.Get(ch_126, N.n, ref S[310])), (i_156 + 5d));
double a_158 = i_156;
double b_159 = j_157;
Val gp_160 = J.M(J.Get(ch_126, N.gaps, ref S[311]), N.find, ref S[312], J.F1((_26, q_161) => (Val)(((J.N(J.At(q_161, 1d)) > (i_156 * STEP_19)) && (J.N(J.At(q_161, 0d)) < (j_157 * STEP_19))))));
if (J.T(gp_160)) { if ((J.N(J.At(gp_160, 0d)) > (i_156 * STEP_19))) { _ = (b_159 = Math.Floor((J.N(J.At(gp_160, 0d)) / STEP_19)));
} else if ((J.N(J.At(gp_160, 1d)) < (j_157 * STEP_19))) { _ = (a_158 = Math.Ceiling((J.N(J.At(gp_160, 1d)) / STEP_19)));
} else { continue;
}

if ((b_159 <= a_158)) { continue;
}
}
_ = J.M(M_world.ramps_156, N.push, ref S[313], J.O(L11, J.M(J.At(J.Get(ch_126, N.p, ref S[314]), a_158), N.clone, ref S[315]), J.M(J.At(J.Get(ch_126, N.p, ref S[316]), b_159), N.clone, ref S[317]), (W_20 + 0.1d)));
} } }
Val posts_141 = J.A();
Val arms_142 = J.A();
{ double i_162 = 6d;
for (; (i_162 < J.N(J.Get(ch_126, N.n, ref S[319]))); _ = (i_162 += 13d)) { { Val p_163 = default(Val);
p_163 = J.At(J.Get(ch_126, N.p, ref S[320]), i_162);
if (J.T(J.M(self, N.gapAt, ref S[321], ch_126, (i_162 * STEP_19)))) { continue;
}
if (J.T(J.M(J.Get(ch_126, N.p, ref S[322]), N.some, ref S[323], J.F1((_27, q_165) => (Val)(((J.Yn(q_165, ref S[326]) < (J.Yn(p_163, ref S[327]) - 5d)) && (Lib.Hypot((J.Xn(q_165, ref S[332]) - J.Xn(p_163, ref S[333])), (J.Zn(q_165, ref S[334]) - J.Zn(p_163, ref S[335]))) < 3d))))))) { double dx_166 = (J.Xn(p_163, ref S[336]) - J.Xn(J.Get(self, N.c, ref S[337]), ref S[338]));
double dz_167 = (J.Zn(p_163, ref S[339]) - J.Zn(J.Get(self, N.c, ref S[340]), ref S[341]));
double h_168 = Lib.Hypot(dx_166, dz_167);
Val o_169 = (Val)new Three.Vector3((J.Xn(p_163, ref S[342]) + ((dx_166 / h_168) * 3.6d)), J.Y(p_163, ref S[343]), (J.Zn(p_163, ref S[344]) + ((dz_167 / h_168) * 3.6d)));
_ = J.M(arms_142, N.push, ref S[345], J.A(p_163, o_169));
_ = (p_163 = o_169);
}
double y_164 = M_world.groundAt_145(J.Xn(p_163, ref S[346]), J.Zn(p_163, ref S[347]), (J.Yn(p_163, ref S[348]) - 1.2d));
if ((!(y_164 > (-100000000d)) || ((J.Yn(p_163, ref S[350]) - y_164) < 1.4d))) { continue;
}
_ = J.M(posts_141, N.push, ref S[351], J.A(p_163, y_164));
_ = J.M(M_world.colliders_155, N.push, ref S[352], J.O(L12, J.X(p_163, ref S[353]), J.Z(p_163, ref S[354]), 0.42d, (J.Yn(p_163, ref S[355]) - 0.5d), (y_164 - 1d)));
} } }
im_143 = (Val)new Three.InstancedMesh(J.M((Val)new Three.CylinderGeometry(0.26d, 0.42d, 1d, 8d), N.translate, ref S[356], 0d, 0.5d, 0d), J.Get(self, N.wood, ref S[357]), J.Len(posts_141));
_ = J.M(posts_141, N.forEach, ref S[358], J.F2((_28, p28_0, i_172) => { Val p_170 = J.At(p28_0, 0d);
Val y_171 = J.At(p28_0, 1d);
return J.M(im_143, N.setMatrixAt, ref S[359], i_172, J.M(J.M((Val)new Three.Matrix4(), N.makeScale, ref S[360], 1d, ((J.Yn(p_170, ref S[361]) - J.N(y_171)) + 0.7d), 1d), N.setPosition, ref S[362], J.X(p_170, ref S[363]), (J.N(y_171) - 1d), J.Z(p_170, ref S[364]))); }));
_ = J.Set(im_143, N.castShadow, ref S[366], J.Set(im_143, N.receiveShadow, ref S[365], true));
_ = J.M(im_143, N.computeBoundingSphere, ref S[367]);
_ = J.M(im_143, N.computeBoundingBox, ref S[368]);
_ = J.M(J.Get(G_127, N.scene, ref S[369]), N.add, ref S[370], im_143);
{ Arr t38 = J.It(arms_142); for (int it38 = 0; it38 < t38.n; it38++) { Val p_173 = J.At(t38.a[it38], 0d);
Val o_174 = J.At(t38.a[it38], 1d);
{ Val m_175 = (Val)new Three.Mesh((Val)new Three.BoxGeometry(0.4d, 0.4d, 5.4d), J.Get(self, N.wood, ref S[371]));
_ = J.Set(J.Tmp(out Val t39, J.M(J.Get(m_175, N.position, ref S[372]), N.lerpVectors, ref S[373], p_173, o_174, 0.62d)), N.y, ref S[375], (J.Yn(t39, ref S[374]) - 0.55d));
_ = J.M(m_175, N.lookAt, ref S[376], J.X(o_174, ref S[377]), J.Y(J.Get(m_175, N.position, ref S[378]), ref S[379]), J.Z(o_174, ref S[380]));
_ = J.Set(m_175, N.castShadow, ref S[381], true);
_ = J.M(J.Get(G_127, N.scene, ref S[382]), N.add, ref S[383], m_175);
} } }
return default(Val);
}
public static Val Surf_35_deck(Val self, Val p_176, Val r_177, Val big_178) { Val G_179 = J.Get(self, N.G, ref S[384]);
Val m_180 = (Val)new Three.Mesh((Val)new Three.CylinderGeometry(r_177, (J.N(r_177) * 0.82d), 1.2d, 22d), J.Get(self, N.stone, ref S[385]));
_ = J.M(J.Get(m_180, N.position, ref S[386]), N.set, ref S[387], J.X(p_176, ref S[388]), (J.Yn(p_176, ref S[389]) - 0.6d), J.Z(p_176, ref S[390]));
_ = J.Set(m_180, N.castShadow, ref S[392], J.Set(m_180, N.receiveShadow, ref S[391], true));
_ = J.M(J.Get(G_179, N.scene, ref S[393]), N.add, ref S[394], m_180);
_ = J.M(J.Get(G_179, N.platforms, ref S[395]), N.push, ref S[396], J.O(L13, J.X(p_176, ref S[397]), J.Z(p_176, ref S[398]), r_177, J.Y(p_176, ref S[399]), (J.Yn(p_176, ref S[400]) - 0.4d), true));
double y_181 = M_world.groundAt_145(J.Xn(p_176, ref S[401]), J.Zn(p_176, ref S[402]), (J.Yn(p_176, ref S[403]) - 2d));
Val col_182 = (Val)new Three.Mesh((Val)new Three.CylinderGeometry((J.T(big_178) ? 2.6d : 1.1d), (J.T(big_178) ? 3.4d : 1.6d), ((J.Yn(p_176, ref S[404]) - y_181) + 1d), 14d), J.Get(self, N.stone, ref S[405]));
_ = J.M(J.Get(col_182, N.position, ref S[406]), N.set, ref S[407], J.X(p_176, ref S[408]), (((J.Yn(p_176, ref S[409]) + y_181) / 2d) - 1d), J.Z(p_176, ref S[410]));
_ = J.Set(J.Get(col_182, N.userData, ref S[412]), N.look, ref S[413], "brick");
_ = J.Set(col_182, N.castShadow, ref S[415], J.Set(col_182, N.receiveShadow, ref S[414], true));
_ = J.M(J.Get(G_179, N.scene, ref S[416]), N.add, ref S[417], col_182);
_ = J.M(M_world.colliders_155, N.push, ref S[418], J.O(L12, J.X(p_176, ref S[419]), J.Z(p_176, ref S[420]), (J.T(big_178) ? 3d : 1.4d), (J.Yn(p_176, ref S[421]) - 1.2d), (y_181 - 1d)));
return default(Val);
}
public static Val Surf_35_wetAt(Val self, Val ch_183, Val s_184) { Val w_185 = J.Get(ch_183, N.wet, ref S[422]);
return (J.T(out Val t41, J.Get(ch_183, N.ever, ref S[423])) ? t41 : (Val)(((!!J.T(w_185) && J.Gt(s_184, J.Get(w_185, N.a, ref S[425]))) && (J.N(s_184) < Lib.Min(J.N(J.Get(w_185, N.head, ref S[428])), J.N(J.Get(w_185, N.b, ref S[429])))))));
}
public static Val Surf_35_pour(Val self, Val ch_186, Val s_187, Val now_188) { Val w_189 = J.Get(ch_186, N.wet, ref S[430]);
if (J.T(J.Get(ch_186, N.ever, ref S[431]))) { return default(Val);
}
Val on_190 = (J.T(out Val t43, (J.T(out Val t44, w_189) ? (Val)((J.N(s_187) > (J.N(J.Get(w_189, N.a, ref S[433])) - 6d))) : t44)) ? (Val)(J.Lt(s_187, J.Add(J.Get(w_189, N.head, ref S[435]), (Val)(12d)))) : t43);
_ = J.Set(ch_186, N.wet, ref S[439], J.O(L14, (J.T(on_190) ? Lib.Max(J.N(J.Get(w_189, N.a, ref S[436])), (J.N(s_187) - 40d)) : (J.N(s_187) - 3d)), Lib.Min((J.Gn(ch_186, N.len, ref S[437]) + 1d), J.N(J.Add(s_187, (Val)(REACH_21)))), Lib.Max(J.N((J.T(on_190) ? J.Get(w_189, N.head, ref S[438]) : (Val)(0d))), J.N((J.T(now_188) ? J.Add(s_187, (Val)(26d)) : J.Add(s_187, (Val)(3d))))), WET_T_22));
if (J.Gt(J.Get(J.Get(ch_186, N.wet, ref S[444]), N.head, ref S[445]), J.Get(J.Get(ch_186, N.wet, ref S[446]), N.b, ref S[447]))) { _ = J.Set(J.Get(ch_186, N.wet, ref S[451]), N.b, ref S[452], J.Get(J.Get(ch_186, N.wet, ref S[449]), N.head, ref S[450]));
}
_ = M_audio.sfx_20((Val)("splash"), default(Val));
return default(Val);
}
public static Val Surf_35_waterAt(Val self, Val pos_191, Val r_192) { Val G_193 = J.Get(self, N.G, ref S[453]);
if (!J.Eq(J.Get(G_193, N.level, ref S[454]), (Val)("mist"))) { return (Val)(false);
}
bool hit_194 = false;
if (((J.Eq(J.Get(self, N.stage, ref S[455]), (Val)(0d)) && (Lib.Hypot((J.Xn(pos_191, ref S[462]) - J.Xn(J.Get(self, N.cis, ref S[463]), ref S[464])), (J.Zn(pos_191, ref S[465]) - J.Zn(J.Get(self, N.cis, ref S[466]), ref S[467]))) < J.N(J.Add((Val)(3d), r_192)))) && (Math.Abs((J.Yn(pos_191, ref S[471]) - J.Yn(J.Get(self, N.cis, ref S[472]), ref S[473]))) < 4d))) { _ = J.M(self, N.burstOut, ref S[474]);
return (Val)(true);
}
if (J.T(J.Get(self, N.cur, ref S[475]))) { return (Val)(false);
}
{ Arr t46 = J.It(J.Get(self, N.all, ref S[476])); for (int it46 = 0; it46 < t46.n; it46++) { Val ch_195 = t46.a[it46];
{ if ((J.T(J.Get(ch_195, N.ever, ref S[477])) || (J.Eq(ch_195, J.Get(self, N.down, ref S[478])) && J.Eq(J.Get(self, N.stage, ref S[479]), (Val)(0d))))) { continue;
}
Val n_196 = J.M(self, N.nearest, ref S[480], ch_195, pos_191, 2.5d);
if ((J.T(n_196) && (J.N(J.Get(n_196, N.d, ref S[482])) < (W_20 + (J.N(r_192) * 0.6d))))) { _ = J.M(self, N.pour, ref S[483], ch_195, J.Get(n_196, N.s, ref S[484]));
_ = (hit_194 = true);
}
} } }
return (Val)(hit_194);
}
public static Val Surf_35_cast(Val self, Val kind_197) { if ((J.T(J.Get(self, N.cur, ref S[485])) && J.Eq(kind_197, (Val)("tide")))) { _ = J.M(self, N.pour, ref S[486], J.Get(J.Get(self, N.cur, ref S[487]), N.ch, ref S[488]), J.Get(J.Get(self, N.cur, ref S[489]), N.s, ref S[490]), true);
_ = M_fx.burst_22(J.Get(J.Get(J.Get(self, N.G, ref S[491]), N.player, ref S[492]), N.pos, ref S[493]), J.O(L15, 22d, 12577023d, 6d, 0.5d, 0.45d, 2d));
}
return default(Val);
}
public static Val Surf_35_gust(Val self) { if (J.T(J.Get(self, N.cur, ref S[494]))) { _ = J.Set(J.Get(self, N.cur, ref S[498]), N.v, ref S[499], Lib.Min(MAX_V_26, J.N(J.Add(J.Get(J.Get(self, N.cur, ref S[496]), N.v, ref S[497]), (Val)(9d)))));
_ = M_input.rumble_8(0.3d, 0.4d, 120d);
}
return default(Val);
}
public static Val Surf_35_fireAt(Val self) { return (Val)(false);
}
public static Val Surf_35_solidHit(Val self, Val pos_198) { Val r_199 = J.Get(self, N.cur, ref S[500]);
if (J.T(r_199)) { return (Val)(false);
}
if (((Lib.Hypot((J.Xn(pos_198, ref S[508]) - J.Xn(J.Get(self, N.cis, ref S[509]), ref S[510])), (J.Zn(pos_198, ref S[511]) - J.Zn(J.Get(self, N.cis, ref S[512]), ref S[513]))) < J.N(J.Get(CIS_34, N.R, ref S[514]))) && (Math.Abs((J.Yn(pos_198, ref S[518]) - J.Yn(J.Get(self, N.cis, ref S[519]), ref S[520]))) < 0.7d))) { return (Val)(true);
}
{ Arr t48 = J.It(J.Get(self, N.all, ref S[521])); for (int it48 = 0; it48 < t48.n; it48++) { Val ch_200 = t48.a[it48];
{ Val n_201 = J.M(self, N.nearest, ref S[522], ch_200, pos_198, 0.5d);
if ((((J.T(n_201) && (J.N(J.Get(n_201, N.d, ref S[524])) < W_20)) && !J.T(J.M(self, N.gapAt, ref S[525], ch_200, J.Get(n_201, N.s, ref S[526])))) && (J.Yn(pos_198, ref S[531]) > (J.Yn(J.At(J.Get(ch_200, N.p, ref S[532]), Lib.Round((J.N(J.Get(n_201, N.s, ref S[533])) / STEP_19))), ref S[534]) - 0.4d)))) { return (Val)(true);
}
} } }
return (Val)(false);
}
public static Val Surf_35_interact(Val self) { return Val.Null;
}
public static Val Surf_35_targets(Val self, Val consider_202, Val wantFire_203, Val wantWater_204) { if (((!J.T(wantWater_204) || !J.Eq(J.Get(J.Get(self, N.G, ref S[535]), N.level, ref S[536]), (Val)("mist"))) || J.T(J.Get(self, N.cur, ref S[537])))) { return default(Val);
}
Val p_205 = J.Get(J.Get(J.Get(self, N.G, ref S[538]), N.player, ref S[539]), N.pos, ref S[540]);
if (J.Eq(J.Get(self, N.stage, ref S[541]), (Val)(0d))) { _ = J.C(consider_202, J.M(J.M(J.M(v_17, N.copy, ref S[542], J.Get(self, N.cis, ref S[543])), N.setY, ref S[544], (J.Yn(J.Get(self, N.cis, ref S[545]), ref S[546]) + 0.5d)), N.clone, ref S[547]), 0.5d);
}
if (J.T(J.Get(J.Get(self, N.up, ref S[548]), N.ever, ref S[549]))) { return default(Val);
}
Val n_206 = J.M(self, N.nearest, ref S[550], J.Get(self, N.up, ref S[551]), p_205, 4d);
if ((J.T(n_206) && (J.N(J.Get(n_206, N.d, ref S[553])) < 16d))) { double s_207 = Lib.Min((J.Gn(J.Get(self, N.up, ref S[554]), N.len, ref S[555]) - 1d), J.N(J.Add(J.Get(n_206, N.s, ref S[556]), (Val)(((J.N(J.Get(n_206, N.d, ref S[558])) < 3d) ? 6d : 1d)))));
if (!J.T(J.M(self, N.wetAt, ref S[559], J.Get(self, N.up, ref S[560]), s_207))) { _ = J.C(consider_202, J.M(self, N.pt, ref S[561], J.Get(self, N.up, ref S[562]), s_207), 0.15d);
}
}
return default(Val);
}
public static Val Surf_35_get_riding(Val self) { return (Val)(!!J.T(J.Get(self, N.cur, ref S[563])));
}
public static Val Surf_35_ride(Val self, Val ch_208, Val s_209, Val lat_210, Val sp_211) { Val G_212 = J.Get(self, N.G, ref S[564]);
_ = J.Set(self, N.cur, ref S[565], J.O(L16, ch_208, s_209, lat_210, sp_211));
_ = J.Set(self, N.hop, ref S[566], Val.Null);
_ = J.Set(G_212, N.hang, ref S[567], self);
_ = J.Set(self, N.last, ref S[568], Val.Null);
_ = M_audio.sfx_20((Val)("splash"), default(Val));
_ = M_input.rumble_8(0.3d, 0.3d, 120d);
return default(Val);
}
public static Val Surf_35_off(Val self) { Val G_213 = J.Get(self, N.G, ref S[569]);
_ = J.Set(self, N.cur, ref S[570], Val.Null);
if (J.Eq(J.Get(G_213, N.hang, ref S[571]), self)) { _ = J.Set(G_213, N.hang, ref S[572], Val.Null);
}
_ = J.Set(self, N.cool, ref S[573], 0.25d);
_ = J.M(J.Get(J.Get(J.Get(G_213, N.player, ref S[574]), N.model, ref S[575]), N.rotation, ref S[576]), N.set, ref S[577], 0d, 0d, 0d);
return default(Val);
}
public static Val Surf_35_fly(Val self, Val vy_214, Val p42_1) { Val k_215 = J.Def(p42_1) ? p42_1 : (Val)(1d);
Val G_216 = J.Get(self, N.G, ref S[578]);
Val pl_217 = J.Get(G_216, N.player, ref S[579]);
Val r_218 = J.Get(self, N.cur, ref S[580]);
Val d_219 = J.M(self, N.dir, ref S[581], J.Get(r_218, N.ch, ref S[582]), J.Get(r_218, N.s, ref S[583]));
_ = J.M(self, N.off, ref S[584]);
_ = J.M(J.Get(pl_217, N.vel, ref S[585]), N.set, ref S[586], ((J.Xn(d_219, ref S[587]) * J.N(J.Get(r_218, N.v, ref S[588]))) * J.N(k_215)), Lib.Max(J.N(vy_214), J.N(J.Add(vy_214, (Val)(((J.Yn(d_219, ref S[589]) * J.N(J.Get(r_218, N.v, ref S[590]))) * 0.6d))))), ((J.Zn(d_219, ref S[591]) * J.N(J.Get(r_218, N.v, ref S[592]))) * J.N(k_215)));
_ = J.Set(self, N.hop, ref S[595], J.O(L17, J.Get(r_218, N.ch, ref S[593]), (J.N(J.Get(r_218, N.v, ref S[594])) * J.N(k_215))));
_ = Lib.Object_assign(pl_217, J.O(L18, false, Val.Null, true, 0d, false, 0d, false, false, 0.05d, 0d, 0d, false, (J.N(J.Get(r_218, N.v, ref S[596])) * J.N(k_215))));
_ = M_audio.sfx_20((Val)("jump"), default(Val));
return default(Val);
}
public static Val Surf_35_swing(Val self, Val dt_220, Val input_221, Val cam_222) { Val G_223 = J.Get(self, N.G, ref S[597]);
Val pl_224 = J.Get(G_223, N.player, ref S[598]);
Val r_225 = J.Get(self, N.cur, ref S[599]);
Val none_226 = (Val)J.O0().Spread(input_221).Put(N.pressed, (Val)J.O0());
if (((!J.T(r_225) || !J.Eq(J.Get(G_223, N.level, ref S[600]), (Val)("mist"))) || (J.T(J.Get(self, N.last, ref S[601])) && (J.N(J.M(J.Get(pl_224, N.pos, ref S[605]), N.distanceTo, ref S[606], J.Get(self, N.last, ref S[607]))) > 4d)))) { if (J.T(r_225)) { _ = J.M(self, N.off, ref S[608]);
} else { _ = J.Set(G_223, N.hang, ref S[609], Val.Null);
}
_ = J.M(pl_224, N.update, ref S[610], dt_220, input_221, J.Get(cam_222, N.yaw, ref S[611]), G_223);
return default(Val);
}
if (J.T(J.Get(J.Get(input_221, N.pressed, ref S[612]), N.jump, ref S[613]))) { _ = J.M(self, N.fly, ref S[614], HOP_27);
_ = J.M(pl_224, N.play, ref S[615], "Jump_Start", 0.05d, true, 1.6d);
_ = J.M(pl_224, N.update, ref S[616], dt_220, none_226, J.Get(cam_222, N.yaw, ref S[617]), G_223);
return default(Val);
}
if (J.T(J.Get(J.Get(input_221, N.pressed, ref S[618]), N.dodge, ref S[619]))) { Val d_234 = J.M(self, N.dir, ref S[620], J.Get(r_225, N.ch, ref S[621]), J.Get(r_225, N.s, ref S[622]));
double k_235 = (J.T(out double t49, Lib.Sign(J.Gn(input_221, N.moveX, ref S[623]))) ? t49 : 1d);
_ = J.M(self, N.fly, ref S[624], 5d, 0.4d);
_ = J.Set(J.Tmp(out Val t50, J.Get(pl_224, N.vel, ref S[625])), N.x, ref S[628], (J.Xn(t50, ref S[626]) - ((J.Zn(d_234, ref S[627]) * k_235) * 9d)));
_ = J.Set(J.Tmp(out Val t51, J.Get(pl_224, N.vel, ref S[629])), N.z, ref S[632], (J.Zn(t51, ref S[630]) + ((J.Xn(d_234, ref S[631]) * k_235) * 9d)));
_ = J.Set(self, N.hop, ref S[633], Val.Null);
_ = J.M(pl_224, N.update, ref S[634], dt_220, none_226, J.Get(cam_222, N.yaw, ref S[635]), G_223);
return default(Val);
}
Val d_227 = J.M(J.M(self, N.dir, ref S[636], J.Get(r_225, N.ch, ref S[637]), J.Get(r_225, N.s, ref S[638]), v_17), N.clone, ref S[639]);
Val wet_228 = J.M(self, N.wetAt, ref S[640], J.Get(r_225, N.ch, ref S[641]), J.Add(J.Get(r_225, N.s, ref S[642]), (Val)(0.5d)));
bool big_229 = J.Eq(J.Get(r_225, N.ch, ref S[643]), J.Get(self, N.down, ref S[644]));
_ = J.Set(r_225, N.v, ref S[648], J.Add(J.Get(r_225, N.v, ref S[645]), (Val)((J.T(wet_228) ? ((((BASE_V_25 + (big_229 ? 5d : 0d)) - J.N(J.Get(r_225, N.v, ref S[646]))) * Lib.Min(1d, (J.N(dt_220) * 0.9d))) - ((J.Yn(d_227, ref S[647]) * (big_229 ? 34d : 6d)) * J.N(dt_220))) : ((-14d) * J.N(dt_220))))));
_ = J.Set(r_225, N.v, ref S[650], Lib.Min(MAX_V_26, Lib.Max((big_229 ? 14d : 0d), J.N(J.Get(r_225, N.v, ref S[649])))));
_ = J.Set(r_225, N.lat, ref S[654], J.Add(J.Get(r_225, N.lat, ref S[651]), (Val)((((Lib.Max((-1d), Lib.Min(1d, J.Gn(input_221, N.moveX, ref S[652]))) * (W_20 - 0.55d)) - J.N(J.Get(r_225, N.lat, ref S[653]))) * Lib.Min(1d, (J.N(dt_220) * 6d))))));
Val s0_230 = J.Get(r_225, N.s, ref S[655]);
_ = J.Set(r_225, N.s, ref S[658], J.Add(J.Get(r_225, N.s, ref S[656]), (Val)((J.N(J.Get(r_225, N.v, ref S[657])) * J.N(dt_220)))));
if ((!J.T(wet_228) && (J.N(J.Get(r_225, N.v, ref S[660])) < 2d))) { _ = J.M(self, N.off, ref S[661]);
_ = J.M(J.Get(pl_224, N.vel, ref S[662]), N.set, ref S[663], 0d, 0d, 0d);
_ = J.M(pl_224, N.update, ref S[664], dt_220, none_226, J.Get(cam_222, N.yaw, ref S[665]), G_223);
return default(Val);
}
{ Arr t52 = J.It(J.Get(self, N.thorns, ref S[666])); for (int it52 = 0; it52 < t52.n; it52++) { Val th_236 = t52.a[it52];
{ if ((((J.Eq(J.Get(r_225, N.ch, ref S[667]), J.Get(self, N.up, ref S[668])) && (J.N(s0_230) < (J.N(J.Get(th_236, N.s, ref S[670])) - 1.2d))) && (J.N(J.Get(r_225, N.s, ref S[673])) >= (J.N(J.Get(th_236, N.s, ref S[674])) - 1.2d))) && J.T(J.M(J.Get(th_236, N.bs, ref S[675]), N.some, ref S[676], J.F1((_44, b_237) => (Val)(J.Eq(J.Get(b_237, N.state, ref S[677]), (Val)(0d)))))))) { _ = J.Set(r_225, N.s, ref S[679], (J.N(J.Get(th_236, N.s, ref S[678])) - 2.2d));
Val e_238 = J.M(self, N.pt, ref S[680], J.Get(r_225, N.ch, ref S[681]), J.Add(J.Get(r_225, N.s, ref S[682]), (Val)(3d)));
_ = J.M(self, N.off, ref S[683]);
_ = J.Set(J.Tmp(out Val t53, J.M(J.Get(pl_224, N.pos, ref S[684]), N.copy, ref S[685], J.M(self, N.pt, ref S[686], J.Get(r_225, N.ch, ref S[687]), J.Get(r_225, N.s, ref S[688])))), N.y, ref S[690], (J.Yn(t53, ref S[689]) + 0.2d));
_ = J.M(pl_224, N.hurt, ref S[691], e_238, G_223);
_ = J.M(pl_224, N.update, ref S[692], dt_220, none_226, J.Get(cam_222, N.yaw, ref S[693]), G_223);
_ = J.M(G_223, N.hintOnce, ref S[694], "surf-thorn", "Fire reaches further than you do. Try burning the thorns before you get there.", 5d);
return default(Val);
}
} } }
Val gp_231 = J.M(self, N.gapAt, ref S[695], J.Get(r_225, N.ch, ref S[696]), J.Get(r_225, N.s, ref S[697]));
if (J.T(gp_231)) { _ = J.M(self, N.fly, ref S[698], 3d);
_ = J.M(pl_224, N.update, ref S[699], dt_220, none_226, J.Get(cam_222, N.yaw, ref S[700]), G_223);
return default(Val);
}
if ((J.N(J.Get(r_225, N.s, ref S[704])) >= (J.Gn(J.Get(r_225, N.ch, ref S[705]), N.len, ref S[706]) - 1d))) { _ = J.Set(r_225, N.s, ref S[709], (J.Gn(J.Get(r_225, N.ch, ref S[707]), N.len, ref S[708]) - 1d));
if (big_229) { _ = J.Set(r_225, N.v, ref S[711], Lib.Max(26d, J.N(J.Get(r_225, N.v, ref S[710]))));
_ = J.M(self, N.fly, ref S[712], 17d, 0.72d);
_ = J.Set(pl_224, N.flingV, ref S[713], 0d);
_ = J.Set(self, N.hop, ref S[714], Val.Null);
_ = M_audio.sfx_20((Val)("fanfare"), default(Val));
_ = M_input.rumble_8(0.8d, 0.8d, 300d);
_ = J.M(G_223, N.shake, ref S[715], 0.3d);
if (J.Eq(J.Get(self, N.stage, ref S[716]), (Val)(1d))) { _ = J.M(self, N.wake, ref S[717]);
}
} else { _ = J.M(self, N.fly, ref S[718], 7d, 0.3d);
double x_239 = (J.Xn(J.Get(self, N.cis, ref S[719]), ref S[720]) - J.Xn(J.Get(pl_224, N.pos, ref S[721]), ref S[722]));
double z_240 = (J.Zn(J.Get(self, N.cis, ref S[723]), ref S[724]) - J.Zn(J.Get(pl_224, N.pos, ref S[725]), ref S[726]));
double h_241 = (J.T(out double t54, Lib.Hypot(x_239, z_240)) ? t54 : 1d);
_ = J.Set(J.Get(pl_224, N.vel, ref S[728]), N.x, ref S[729], ((x_239 / h_241) * 8d));
_ = J.Set(J.Get(pl_224, N.vel, ref S[731]), N.z, ref S[732], ((z_240 / h_241) * 8d));
_ = J.Set(pl_224, N.flingV, ref S[733], 0d);
_ = J.Set(self, N.hop, ref S[734], Val.Null);
}
_ = J.M(pl_224, N.update, ref S[735], dt_220, none_226, J.Get(cam_222, N.yaw, ref S[736]), G_223);
return default(Val);
}
Val q_232 = J.M(self, N.pt, ref S[737], J.Get(r_225, N.ch, ref S[738]), J.Get(r_225, N.s, ref S[739]));
double h_233 = Lib.Hypot(J.Xn(d_227, ref S[740]), J.Zn(d_227, ref S[741]));
_ = J.M(J.Get(pl_224, N.pos, ref S[742]), N.set, ref S[743], (J.Xn(q_232, ref S[744]) - ((J.Zn(d_227, ref S[745]) / h_233) * J.N(J.Get(r_225, N.lat, ref S[746])))), (J.Yn(q_232, ref S[747]) + 0.3d), (J.Zn(q_232, ref S[748]) + ((J.Xn(d_227, ref S[749]) / h_233) * J.N(J.Get(r_225, N.lat, ref S[750])))));
_ = J.M(J.Get(pl_224, N.vel, ref S[751]), N.set, ref S[752], (J.Xn(d_227, ref S[753]) * J.N(J.Get(r_225, N.v, ref S[754]))), (J.Yn(d_227, ref S[755]) * J.N(J.Get(r_225, N.v, ref S[756]))), (J.Zn(d_227, ref S[757]) * J.N(J.Get(r_225, N.v, ref S[758]))));
_ = J.Set(self, N.last, ref S[761], J.M(J.Get(pl_224, N.pos, ref S[759]), N.clone, ref S[760]));
_ = J.Set(pl_224, N.yaw, ref S[764], Lib.Atan2(J.Xn(d_227, ref S[762]), J.Zn(d_227, ref S[763])));
if ((Math.Abs((J.T(out double t58, J.Gn(input_221, N.lookX, ref S[766])) ? t58 : 0d)) < 0.2d)) { double a_242 = ((J.Gn(pl_224, N.yaw, ref S[767]) - Math.PI) - J.Gn(cam_222, N.yaw, ref S[768]));
_ = (a_242 = Lib.Atan2(Lib.Sin(a_242), Lib.Cos(a_242)));
_ = J.Set(cam_222, N.yaw, ref S[770], (J.Gn(cam_222, N.yaw, ref S[769]) + (a_242 * Lib.Min(1d, (J.N(dt_220) * 3.2d)))));
}
{ Arr t59 = J.It(J.Get(G_223, N.gloomlings, ref S[771])); for (int it59 = 0; it59 < t59.n; it59++) { Val g_243 = t59.a[it59];
{ if (((!J.T(J.Get(g_243, N.dead, ref S[772])) && (Math.Abs((J.Yn(J.Get(g_243, N.pos, ref S[777]), ref S[778]) - J.Yn(J.Get(pl_224, N.pos, ref S[779]), ref S[780]))) < 2d)) && (Lib.Hypot((J.Xn(J.Get(g_243, N.pos, ref S[789]), ref S[790]) - J.Xn(J.Get(pl_224, N.pos, ref S[791]), ref S[792])), (J.Zn(J.Get(g_243, N.pos, ref S[793]), ref S[794]) - J.Zn(J.Get(pl_224, N.pos, ref S[795]), ref S[796]))) < 2d))) { _ = J.M(g_243, N.damage, ref S[797], 2d, J.Get(pl_224, N.pos, ref S[798]), G_223, 12d, true);
}
} } }
{ double i_244 = 0d;
for (; (i_244 < 3d); i_244++) { { if ((Lib.Random() < (J.N(dt_220) * 40d))) { double k_245 = ((Lib.Random() - 0.5d) * 2d);
_ = M_fx.spawn_19(J.M(v_17, N.set, ref S[799], (J.Xn(J.Get(pl_224, N.pos, ref S[800]), ref S[801]) - (J.Zn(d_227, ref S[802]) * k_245)), (J.Yn(J.Get(pl_224, N.pos, ref S[803]), ref S[804]) + 0.1d), (J.Zn(J.Get(pl_224, N.pos, ref S[805]), ref S[806]) + (J.Xn(d_227, ref S[807]) * k_245))), J.O(L19, (((-J.Xn(d_227, ref S[808])) * 5d) + ((Lib.Random() - 0.5d) * 3d)), (2d + (Lib.Random() * 3d)), (((-J.Zn(d_227, ref S[809])) * 5d) + ((Lib.Random() - 0.5d) * 3d))), J.O(L20, ((Lib.Random() < 0.5d) ? 16777215d : 10476799d), 0.5d, 0.4d, 12d));
}
} } }
_ = J.M(pl_224, N.hangPose, ref S[810], dt_220, G_223, (0.12d - (J.Yn(d_227, ref S[811]) * 0.5d)), ((-J.Gn(input_221, N.moveX, ref S[812])) * 0.35d));
_ = J.Set(pl_224, N.coyote, ref S[813], 0d);
return default(Val);
}
public static Val Surf_35_burstOut(Val self) { Val G_246 = J.Get(self, N.G, ref S[814]);
if (!J.Eq(J.Get(self, N.stage, ref S[815]), (Val)(0d))) { return default(Val);
}
_ = J.Set(self, N.stage, ref S[816], 1d);
_ = J.Set(self, N.burstT, ref S[817], 0d);
_ = J.Set(J.Get(self, N.glow, ref S[819]), N.visible, ref S[820], false);
_ = J.Set(J.Get(self, N.down, ref S[824]), N.wet, ref S[825], J.O(L14, (-5d), (J.Gn(J.Get(self, N.down, ref S[822]), N.len, ref S[823]) + 2d), 2d, 99d));
_ = M_audio.sfx_20((Val)("heart"), default(Val));
_ = M_audio.sfx_20((Val)("tide"), default(Val));
_ = M_input.rumble_8(1d, 1d, 600d);
_ = J.M(G_246, N.shake, ref S[826], 0.6d);
_ = M_fx.burst_22(J.M(J.M(v_17, N.copy, ref S[827], J.Get(self, N.cis, ref S[828])), N.setY, ref S[829], (J.Yn(J.Get(self, N.cis, ref S[830]), ref S[831]) + 1d)), J.O(L21, 140d, 10476799d, 14d, 1.4d, 0.8d, 8d, 16d));
_ = J.M(J.Get(G_246, N.ui, ref S[832]), N.banner, ref S[833], "there goes the cork", "Hold on!", "Ride it down", true);
_ = J.M(J.Get(G_246, N.ui, ref S[834]), N.objective, ref S[835], "Ride the water down with the piece", 12d);
_ = M_audio.sfx_20((Val)("pop"), default(Val));
return default(Val);
}
public static Val Surf_35_wake(Val self) { Val G_247 = J.Get(self, N.G, ref S[836]);
Val h_248 = J.Get(G_247, N.heart2, ref S[837]);
Val S_249 = J.Get(G_247, N.state, ref S[838]);
if (!J.Eq(J.Get(self, N.stage, ref S[839]), (Val)(1d))) { return default(Val);
}
_ = J.Set(self, N.stage, ref S[840], 2d);
_ = J.Set(self, N.w, ref S[841], 0d);
_ = J.Set(h_248, N.awake, ref S[842], true);
_ = J.Set(S_249, N.springs, ref S[843], J.A(1d, 1d, 1d));
_ = J.M(h_248, N.setProgress, ref S[844], 3d);
_ = J.Set(S_249, N.heart2, ref S[845], true);
_ = J.Set(M_world.LAKE_86, N.level, ref S[847], Lib.Max(J.N(J.Get(M_world.LAKE_86, N.level, ref S[846])), (-8.6d)));
_ = J.Set(J.Get(self, N.up, ref S[852]), N.ever, ref S[853], J.Set(J.Get(self, N.down, ref S[850]), N.ever, ref S[851], true));
{ Arr t64 = J.It(J.Get(self, N.lands, ref S[854])); for (int it64 = 0; it64 < t64.n; it64++) { Val l_250 = t64.a[it64];
{ _ = J.M(self, N.reach, ref S[855], l_250, true);
} } }
_ = J.Set(self, N.glide, ref S[858], J.A(J.Get(G_247, N.glideMul, ref S[856]), J.Get(G_247, N.glideSpeedMul, ref S[857])));
_ = J.Set(G_247, N.glideMul, ref S[860], Lib.Min(0.6d, J.N((J.T(out Val t65, J.Get(G_247, N.glideMul, ref S[859])) ? t65 : (Val)(1d)))));
_ = M_audio.sfx_20((Val)("heart"), default(Val));
_ = J.M(J.Get(G_247, N.ui, ref S[861]), N.flash, ref S[862], 0.6d, "#dff6ff");
_ = M_fx.burst_22(J.M(J.M(v_17, N.copy, ref S[863], J.Get(h_248, N.pos, ref S[864])), N.setY, ref S[865], (J.Yn(J.Get(h_248, N.pos, ref S[866]), ref S[867]) + 5d)), J.O(L22, 140d, 10476799d, 16d, 1.8d, 0.8d));
_ = J.M(G_247, N.save, ref S[868]);
return default(Val);
}
public static Val Surf_35_reach(Val self, Val l_251, Val quiet_252) { if (J.T(J.Get(l_251, N.on, ref S[869]))) { return default(Val);
}
_ = J.Set(l_251, N.on, ref S[870], true);
_ = J.M(J.Get(l_251, N.spring, ref S[871]), N.wake, ref S[872], J.Get(self, N.G, ref S[873]), true);
_ = J.SetK(J.Get(J.Get(self, N.S, ref S[877]), N.l, ref S[878]), J.Get(l_251, N.i, ref S[876]), 1d);
if (J.T(quiet_252)) { return default(Val);
}
_ = M_audio.sfx_20((Val)("brazier"), default(Val));
_ = M_input.rumble_8(0.5d, 0.5d, 200d);
_ = M_fx.burst_22(J.Get(J.Get(l_251, N.spring, ref S[879]), N.top, ref S[880]), J.O(L21, 60d, 9425151d, 9d, 1.2d, 0.5d, 5d, 14d));
_ = J.M(J.Get(J.Get(self, N.G, ref S[881]), N.ui, ref S[882]), N.hint, ref S[883], "A geyser breaks out below. It will bring you back up here.", 5d);
_ = J.M(J.Get(self, N.G, ref S[884]), N.save, ref S[885]);
return default(Val);
}
public static Val Surf_35_update(Val self, Val dt_253) { Val G_254 = J.Get(self, N.G, ref S[886]);
if (!J.Eq(J.Get(G_254, N.level, ref S[887]), (Val)("mist"))) { if (J.T(J.Get(self, N.cur, ref S[888]))) { _ = J.M(self, N.off, ref S[889]);
}
return default(Val);
}
Val pl_255 = J.Get(G_254, N.player, ref S[890]);
Val p_256 = J.Get(pl_255, N.pos, ref S[891]);
_ = J.Set(self, N.t, ref S[893], J.Add(J.Get(self, N.t, ref S[892]), dt_253));
_ = J.Set(self, N.cool, ref S[895], Lib.Max(0d, ((J.T(out double t67, J.Gn(self, N.cool, ref S[894])) ? t67 : 0d) - J.N(dt_253))));
if (((J.Eq(J.Get(self, N.stage, ref S[896]), (Val)(0d)) && J.T(J.Get(J.Get(G_254, N.state, ref S[897]), N.heart2, ref S[898]))) && !J.T(J.Get(G_254, N.cut, ref S[899])))) { _ = J.M(self, N.settle, ref S[900]);
}
{ Arr t68 = J.It(J.Get(self, N.all, ref S[901])); for (int it68 = 0; it68 < t68.n; it68++) { Val ch_257 = t68.a[it68];
{ Val w_258 = J.Get(ch_257, N.wet, ref S[902]);
if ((J.T(w_258) && !J.T(J.Get(ch_257, N.ever, ref S[903])))) { _ = J.Set(w_258, N.head, ref S[906], Lib.Min(J.N(J.Get(w_258, N.b, ref S[904])), J.N(J.Add(J.Get(w_258, N.head, ref S[905]), (Val)((HEAD_24 * J.N(dt_253)))))));
_ = J.Set(w_258, N.t, ref S[908], (J.N(J.Get(w_258, N.t, ref S[907])) - J.N(dt_253)));
if ((J.N(J.Get(w_258, N.t, ref S[910])) <= 0d)) { _ = J.Set(ch_257, N.wet, ref S[911], Val.Null);
} else if (((J.N(J.Get(w_258, N.head, ref S[914])) < (J.N(J.Get(w_258, N.b, ref S[915])) - 0.5d)) && (Lib.Random() < (J.N(dt_253) * 60d)))) { Val q_261 = J.M(self, N.pt, ref S[916], ch_257, J.Get(w_258, N.head, ref S[917]));
_ = M_fx.spawn_19(J.M(v_17, N.set, ref S[918], (J.Xn(q_261, ref S[919]) + ((Lib.Random() - 0.5d) * 2d)), (J.Yn(q_261, ref S[920]) + 0.6d), (J.Zn(q_261, ref S[921]) + ((Lib.Random() - 0.5d) * 2d))), J.O(L19, 0d, (4d + (Lib.Random() * 3d)), 0d), J.O(L20, 15268095d, 0.5d, 0.6d, 14d));
}

}
Val u_259 = J.Get(J.Get(ch_257, N.mat, ref S[922]), N.uniforms, ref S[923]);
Val on_260 = (J.T(out Val t69, J.Get(ch_257, N.ever, ref S[924])) ? t69 : J.Get(ch_257, N.wet, ref S[925]));
_ = J.Set(J.Get(ch_257, N.water, ref S[927]), N.visible, ref S[928], !!J.T(on_260));
if (J.T(on_260)) { _ = J.Set(J.Get(u_259, N.uA, ref S[933]), N.value, ref S[934], (J.T(J.Get(ch_257, N.ever, ref S[930])) ? (Val)((-9d)) : J.Get(J.Get(ch_257, N.wet, ref S[931]), N.a, ref S[932])));
_ = J.Set(J.Get(u_259, N.uB, ref S[941]), N.value, ref S[942], (J.T(J.Get(ch_257, N.ever, ref S[936])) ? 10000d : Lib.Min(J.N(J.Get(J.Get(ch_257, N.wet, ref S[937]), N.head, ref S[938])), J.N(J.Get(J.Get(ch_257, N.wet, ref S[939]), N.b, ref S[940])))));
_ = J.Set(J.Get(u_259, N.uK, ref S[947]), N.value, ref S[948], (J.T(J.Get(ch_257, N.ever, ref S[944])) ? 1d : Lib.Min(1d, (J.N(J.Get(J.Get(ch_257, N.wet, ref S[945]), N.t, ref S[946])) / 1.5d))));
}
} } }
if ((((((!J.T(J.Get(self, N.cur, ref S[949])) && (J.Gn(self, N.cool, ref S[951]) <= 0d)) && !J.T(J.Get(G_254, N.hang, ref S[952]))) && !J.T((J.NN(out Val t74, J.Get(G_254, N.ray, ref S[953])) ? J.Get(t74, N.riding, ref S[954]) : default(Val)))) && !J.T(J.Get(pl_255, N.frozen, ref S[955]))) && !J.T(J.Get(pl_255, N.pound, ref S[956])))) { { Arr t75 = J.It(J.Get(self, N.all, ref S[957])); for (int it75 = 0; it75 < t75.n; it75++) { Val ch_262 = t75.a[it75];
{ Val n_263 = J.M(self, N.nearest, ref S[958], ch_262, p_256, 1.3d);
if (((((((!J.T(n_263) || (J.N(J.Get(n_263, N.d, ref S[960])) > (W_20 + 0.1d))) || J.T(J.M(self, N.gapAt, ref S[961], ch_262, J.Get(n_263, N.s, ref S[962])))) || (J.N(J.Get(n_263, N.s, ref S[965])) > (J.Gn(ch_262, N.len, ref S[966]) - 4d))) || !J.T(J.M(self, N.wetAt, ref S[967], ch_262, J.Get(n_263, N.s, ref S[968])))) || ((J.T(J.Get(ch_262, N.ever, ref S[969])) && J.Eq(J.Get(self, N.up, ref S[970]), ch_262)) && (J.N(J.Get(n_263, N.s, ref S[972])) < 0d))) || (J.Yn(J.Get(pl_255, N.vel, ref S[975]), ref S[976]) > 2d))) { continue;
}
Val d_264 = J.M(self, N.dir, ref S[977], ch_262, J.Get(n_263, N.s, ref S[978]));
Val q_265 = J.M(self, N.pt, ref S[979], ch_262, J.Get(n_263, N.s, ref S[980]));
double h_266 = Lib.Hypot(J.Xn(d_264, ref S[981]), J.Zn(d_264, ref S[982]));
double lat_267 = ((((J.Zn(p_256, ref S[983]) - J.Zn(q_265, ref S[984])) * J.Xn(d_264, ref S[985])) - ((J.Xn(p_256, ref S[986]) - J.Xn(q_265, ref S[987])) * J.Zn(d_264, ref S[988]))) / h_266);
if ((J.Yn(p_256, ref S[991]) > (J.Yn(q_265, ref S[992]) + 1.1d))) { continue;
}
double along_268 = ((J.Xn(J.Get(pl_255, N.vel, ref S[993]), ref S[994]) * J.Xn(d_264, ref S[995])) + (J.Zn(J.Get(pl_255, N.vel, ref S[996]), ref S[997]) * J.Zn(d_264, ref S[998])));
_ = J.M(self, N.ride, ref S[999], ch_262, J.Get(n_263, N.s, ref S[1000]), lat_267, Lib.Max(9d, along_268));
_ = J.Set(pl_255, N.grounded, ref S[1001], false);
break;
} } }
}
if (J.T(J.Get(self, N.hop, ref S[1002]))) { Val h_269 = J.Get(self, N.hop, ref S[1003]);
Val n_270 = (J.T(out Val t76, (Val)((((!J.T(J.Get(pl_255, N.grounded, ref S[1004])) && !J.T(J.Get(self, N.cur, ref S[1005]))) && !J.T(J.Get(pl_255, N.gliding, ref S[1006]))) && !(J.Gn(pl_255, N.dodgeT, ref S[1008]) > 0d)))) ? J.M(self, N.nearest, ref S[1009], J.Get(h_269, N.ch, ref S[1010]), p_256, 12d) : t76);
if ((!J.T(n_270) || (J.N(J.Get(n_270, N.d, ref S[1012])) > 6d))) { _ = J.Set(self, N.hop, ref S[1013], Val.Null);
} else { Val d_271 = J.M(self, N.dir, ref S[1014], J.Get(h_269, N.ch, ref S[1015]), J.Add(J.Get(n_270, N.s, ref S[1016]), (Val)(1d)));
Val q_272 = J.M(self, N.pt, ref S[1017], J.Get(h_269, N.ch, ref S[1018]), J.Get(n_270, N.s, ref S[1019]));
double hh_273 = Lib.Hypot(J.Xn(d_271, ref S[1020]), J.Zn(d_271, ref S[1021]));
double off_274 = ((((J.Zn(p_256, ref S[1022]) - J.Zn(q_272, ref S[1023])) * J.Xn(d_271, ref S[1024])) - ((J.Xn(p_256, ref S[1025]) - J.Xn(q_272, ref S[1026])) * J.Zn(d_271, ref S[1027]))) / hh_273);
double side_275 = ((-off_274) * 4d);
_ = J.Set(J.Get(pl_255, N.vel, ref S[1032]), N.x, ref S[1033], (((J.Xn(d_271, ref S[1029]) / hh_273) * J.N(J.Get(h_269, N.v, ref S[1030]))) - ((J.Zn(d_271, ref S[1031]) / hh_273) * side_275)));
_ = J.Set(J.Get(pl_255, N.vel, ref S[1038]), N.z, ref S[1039], (((J.Zn(d_271, ref S[1035]) / hh_273) * J.N(J.Get(h_269, N.v, ref S[1036]))) + ((J.Xn(d_271, ref S[1037]) / hh_273) * side_275)));
_ = J.Set(pl_255, N.yaw, ref S[1042], Lib.Atan2(J.Xn(d_271, ref S[1040]), J.Zn(d_271, ref S[1041])));
}
}
{ Arr t80 = J.It(J.Get(self, N.lands, ref S[1043])); for (int it80 = 0; it80 < t80.n; it80++) { Val l_276 = t80.a[it80];
{ _ = J.M(J.Get(l_276, N.spring, ref S[1044]), N.update, ref S[1045], dt_253, G_254);
if (((!J.T(J.Get(l_276, N.on, ref S[1046])) && (Lib.Hypot((J.Xn(p_256, ref S[1053]) - J.Xn(J.Get(l_276, N.p, ref S[1054]), ref S[1055])), (J.Zn(p_256, ref S[1056]) - J.Zn(J.Get(l_276, N.p, ref S[1057]), ref S[1058]))) < 6.5d)) && (Math.Abs((J.Yn(p_256, ref S[1062]) - J.Yn(J.Get(l_276, N.p, ref S[1063]), ref S[1064]))) < 3d))) { _ = J.M(self, N.reach, ref S[1065], l_276);
}
if (!J.T(J.Get(l_276, N.on, ref S[1066]))) { continue;
}
_ = J.Set(l_276, N.k, ref S[1068], Lib.Min(1d, J.N(J.Add(J.Get(l_276, N.k, ref S[1067]), (Val)((J.N(dt_253) * 0.8d))))));
_ = J.Set(J.Get(l_276, N.jet, ref S[1070]), N.visible, ref S[1071], true);
_ = J.M(J.Get(J.Get(l_276, N.jet, ref S[1072]), N.scale, ref S[1073]), N.set, ref S[1074], (1d + (Lib.Sin((J.N(J.Get(self, N.t, ref S[1075])) * 9d)) * 0.05d)), ((J.N(J.Get(l_276, N.h, ref S[1076])) * J.N(J.Get(l_276, N.k, ref S[1077]))) * (1d + (Lib.Sin(J.N(J.Add((Val)((J.N(J.Get(self, N.t, ref S[1078])) * 5d)), J.Get(l_276, N.i, ref S[1079])))) * 0.02d))), 1d);
double far_277 = Lib.Hypot((J.Xn(p_256, ref S[1080]) - J.Xn(J.Get(l_276, N.@base, ref S[1081]), ref S[1082])), (J.Zn(p_256, ref S[1083]) - J.Zn(J.Get(l_276, N.@base, ref S[1084]), ref S[1085])));
if ((far_277 < 60d)) { { double i_278 = 0d;
for (; (i_278 < 2d); i_278++) { { if ((Lib.Random() < (J.N(dt_253) * 40d))) { _ = M_fx.spawn_19(J.M(v_17, N.set, ref S[1086], (J.Xn(J.Get(l_276, N.@base, ref S[1087]), ref S[1088]) + ((Lib.Random() - 0.5d) * 2d)), (J.Yn(J.Get(l_276, N.@base, ref S[1089]), ref S[1090]) + (Lib.Random() * J.N(J.Get(l_276, N.h, ref S[1091])))), (J.Zn(J.Get(l_276, N.@base, ref S[1092]), ref S[1093]) + ((Lib.Random() - 0.5d) * 2d))), J.O(L19, 0d, 9d, 0d), J.O(L23, 15268095d, 0.5d, 0.45d));
}
} } }
}
if ((((((far_277 < 2.2d) && (J.Yn(p_256, ref S[1097]) > (J.Yn(J.Get(l_276, N.@base, ref S[1098]), ref S[1099]) - 1d))) && (J.Yn(p_256, ref S[1105]) < (J.Yn(J.Get(l_276, N.@base, ref S[1106]), ref S[1107]) + (J.N(J.Get(l_276, N.h, ref S[1108])) * J.N(J.Get(l_276, N.k, ref S[1109])))))) && !J.T(J.Get(pl_255, N.pound, ref S[1110]))) && !J.T(J.Get(self, N.cur, ref S[1111])))) { _ = J.Set(pl_255, N.lift, ref S[1113], Lib.Max(J.N(J.Get(pl_255, N.lift, ref S[1112])), 17d));
if (J.T(J.Get(pl_255, N.grounded, ref S[1114]))) { _ = J.Set(J.Get(pl_255, N.vel, ref S[1116]), N.y, ref S[1117], 9d);
_ = J.Set(pl_255, N.grounded, ref S[1118], false);
_ = J.Set(pl_255, N.standingOn, ref S[1119], Val.Null);
_ = J.Set(pl_255, N.airT, ref S[1120], 0.13d);
_ = M_audio.sfx_20((Val)("splash"), default(Val));
}
_ = J.Set(pl_255, N.launched, ref S[1121], true);
_ = J.Set(pl_255, N.airDodged, ref S[1122], false);
_ = J.Set(pl_255, N.airDodges, ref S[1123], 0d);
_ = J.Set(pl_255, N.gustJumped, ref S[1124], false);
}
} } }
if (J.T(J.Get(J.Get(self, N.cork, ref S[1125]), N.visible, ref S[1126]))) { Val b_279 = (J.T(out Val t83, J.Get(self, N.burstT, ref S[1127])) ? t83 : (Val)(0d));
if (J.Eq(J.Get(self, N.stage, ref S[1128]), (Val)(0d))) { _ = J.M(J.Get(J.Get(self, N.cork, ref S[1129]), N.position, ref S[1130]), N.set, ref S[1131], (J.Xn(J.Get(self, N.cis, ref S[1132]), ref S[1133]) + (Lib.Sin((J.N(J.Get(self, N.t, ref S[1134])) * 31d)) * 0.02d)), ((J.Yn(J.Get(self, N.cis, ref S[1135]), ref S[1136]) + 0.9d) + (Lib.Max(0d, (Lib.Sin((J.N(J.Get(self, N.t, ref S[1137])) * 2.3d)) - 0.9d)) * 1.5d)), J.Z(J.Get(self, N.cis, ref S[1138]), ref S[1139]));
if ((Lib.Random() < (J.N(dt_253) * 5d))) { _ = M_fx.spawn_19(J.M(J.M(v_17, N.copy, ref S[1140], J.Get(self, N.cis, ref S[1141])), N.setY, ref S[1142], (J.Yn(J.Get(self, N.cis, ref S[1143]), ref S[1144]) + 0.8d)), J.O(L19, ((Lib.Random() - 0.5d) * 5d), (3d + (Lib.Random() * 3d)), ((Lib.Random() - 0.5d) * 5d)), J.O(L20, 12577023d, 0.5d, 0.35d, 14d));
}
} else { double k_280 = Lib.Min(1d, (J.N(b_279) / 1.3d));
_ = J.M(J.M(v_17, N.copy, ref S[1145], p_256), N.setY, ref S[1146], (J.Yn(p_256, ref S[1147]) + 2.6d));
_ = J.M(J.Get(J.Get(self, N.cork, ref S[1148]), N.position, ref S[1149]), N.lerpVectors, ref S[1150], J.Get(self, N.cis, ref S[1151]), v_17, (k_280 * k_280));
_ = J.Set(J.Tmp(out Val t84, J.Get(J.Get(self, N.cork, ref S[1152]), N.position, ref S[1153])), N.y, ref S[1155], (J.Yn(t84, ref S[1154]) + (Lib.Sin((k_280 * Math.PI)) * 16d)));
_ = J.M(J.Get(J.Get(self, N.cork, ref S[1156]), N.scale, ref S[1157]), N.setScalar, ref S[1158], (1d - (k_280 * 0.55d)));
if ((k_280 == 1d)) { _ = J.Set(J.Get(self, N.cork, ref S[1160]), N.visible, ref S[1161], false);
_ = J.Set(J.Get(G_254, N.road, ref S[1163]), N.holding, ref S[1164], true);
}
}
_ = J.Set(J.Tmp(out Val t87, J.Get(J.Get(J.Get(J.Get(self, N.cork, ref S[1165]), N.userData, ref S[1166]), N.rock, ref S[1167]), N.rotation, ref S[1168])), N.y, ref S[1171], (J.Yn(t87, ref S[1169]) + (J.N(dt_253) * (J.T(J.Get(self, N.stage, ref S[1170])) ? 9d : 0.15d))));
}
_ = J.Set(J.Get(J.Get(self, N.pool, ref S[1177]), N.position, ref S[1178]), N.y, ref S[1179], ((J.Yn(J.Get(self, N.cis, ref S[1174]), ref S[1175]) + 0.42d) + (Lib.Sin((J.N(J.Get(self, N.t, ref S[1176])) * 1.4d)) * 0.03d)));
if (J.Eq(J.Get(self, N.stage, ref S[1180]), (Val)(1d))) { _ = J.Set(self, N.burstT, ref S[1182], J.Add(J.Get(self, N.burstT, ref S[1181]), dt_253));
if ((((J.N(J.Get(self, N.burstT, ref S[1184])) > 0.7d) && !J.T(J.Get(self, N.swept, ref S[1185]))) && !J.T(J.Get(self, N.cur, ref S[1186])))) { _ = J.Set(self, N.swept, ref S[1187], true);
if ((J.N(J.M(p_256, N.distanceTo, ref S[1191], J.Get(self, N.cis, ref S[1192]))) < J.N(J.Add(J.Get(CIS_34, N.R, ref S[1193]), (Val)(4d))))) { _ = J.Set(J.Tmp(out Val t89, J.M(p_256, N.copy, ref S[1194], J.M(self, N.pt, ref S[1195], J.Get(self, N.down, ref S[1196]), 1d))), N.y, ref S[1198], (J.Yn(t89, ref S[1197]) + 0.3d));
_ = J.M(self, N.ride, ref S[1199], J.Get(self, N.down, ref S[1200]), 1d, 0d, 14d);
}
}
if (((!J.T(J.Get(self, N.cur, ref S[1201])) && (J.N(J.Get(self, N.burstT, ref S[1203])) > 1.5d)) && (J.N(J.Get(J.Get(J.Get(self, N.down, ref S[1209]), N.wet, ref S[1210]), N.head, ref S[1211])) >= J.Gn(J.Get(self, N.down, ref S[1212]), N.len, ref S[1213])))) { _ = J.M(self, N.wake, ref S[1214]);
}
}
if (J.Eq(J.Get(self, N.stage, ref S[1215]), (Val)(2d))) { Val h_281 = J.Get(G_254, N.heart2, ref S[1216]);
_ = J.Set(M_world.LAKE_86, N.level, ref S[1219], Lib.Min(J.N(J.Get(M_world.LAKE_86, N.full, ref S[1217])), J.N(J.Add(J.Get(M_world.LAKE_86, N.level, ref S[1218]), (Val)((J.N(dt_253) * 2.6d))))));
if ((J.N(J.Get(self, N.w, ref S[1221])) < 1d)) { _ = J.Set(self, N.w, ref S[1223], Lib.Min(1d, J.N(J.Add(J.Get(self, N.w, ref S[1222]), (Val)((J.N(dt_253) / 7d))))));
_ = J.Set(h_281, N.wave, ref S[1225], (WAVE_23 * (1d - Math.Pow((1d - J.N(J.Get(self, N.w, ref S[1224]))), 2d))));
{ Arr t90 = J.It(J.Get(G_254, N.gloomlings, ref S[1226])); for (int it90 = 0; it90 < t90.n; it90++) { Val g_282 = t90.a[it90];
{ if ((((!J.T(J.Get(g_282, N.dead, ref S[1227])) && J.Eq(J.Get(g_282, N.isle, ref S[1228]), (Val)("mist"))) && !J.T(J.Get(g_282, N.chief, ref S[1229]))) && (J.Eq(J.Get(self, N.w, ref S[1230]), (Val)(1d)) || (J.N(J.M(J.Get(g_282, N.pos, ref S[1235]), N.distanceTo, ref S[1236], J.Get(h_281, N.pos, ref S[1237]))) < J.N(J.Get(h_281, N.wave, ref S[1238])))))) { _ = J.M(g_282, N.die, ref S[1239], G_254, true);
}
} } }
} else if (((J.T(J.Get(pl_255, N.grounded, ref S[1240])) && !J.T(J.Get(self, N.cur, ref S[1241]))) || (J.N(J.Set(self, N.w, ref S[1245], J.Add(J.Get(self, N.w, ref S[1244]), dt_253))) > 7d))) { _ = J.Set(self, N.stage, ref S[1246], 3d);
_ = J.Set(self, N.landT, ref S[1248], J.Get(self, N.t, ref S[1247]));
{ Val t91 = J.Get(self, N.glide, ref S[1249]);
J.Set(G_254, N.glideMul, ref S[1250], J.At(t91, 0d));
J.Set(G_254, N.glideSpeedMul, ref S[1251], J.At(t91, 1d));
}
_ = J.M(pl_255, N.oneShot, ref S[1252], "Cheer", 1.6d);
_ = M_audio.sfx_20((Val)("fanfare"), default(Val));
_ = J.M(G_254, N.onMistmereAwake, ref S[1253]);
}

}
return default(Val);
}
public static Val waterMat_36() { Val m_283 = (Val)new Three.ShaderMaterial(J.O(L24, true, false, true, Three.DoubleSide, Three.UniformsUtils.merge(J.A(J.Get(Three.UniformsLib, N.fog, ref S[1254]), J.O(L25, J.O(L26, 0d), J.O(L26, 0d), J.O(L26, 1d)))), "varying vec2 vU;\n      #include <fog_pars_vertex>\n      void main(){ vU = uv; vec4 mvPosition = modelViewMatrix * vec4(position, 1.0); gl_Position = projectionMatrix * mvPosition;\n      #include <fog_vertex>\n      }", "uniform float uA, uB, uK, uTime; varying vec2 vU;\n      #include <fog_pars_fragment>\n      void main(){ if (vU.y < uA || vU.y > uB) discard;\n        float s = vU.y - uTime * 16.0, x = vU.x; float w = sin(s * 0.9 + sin(x * 5.0 + s * 0.35) * 1.6) * 0.5 + 0.5, l = smoothstep(0.86, 0.98, w);\n        float e = smoothstep(0.7, 1.0, abs(x)), f = smoothstep(5.0, 0.0, uB - vU.y);\n        vec3 c = mix(vec3(0.08, 0.42, 0.68), vec3(0.24, 0.72, 0.92), w * 0.6); c += (l * 0.45 + e * 0.5 + f * 0.9) * vec3(0.85, 0.95, 1.0);\n        gl_FragColor = vec4(c, (0.86 + f * 0.14) * uK);\n        #include <tonemapping_fragment>\n        #include <colorspace_fragment>\n        #include <fog_fragment>\n      }"));
_ = J.Set(J.Get(m_283, N.uniforms, ref S[1257]), N.uTime, ref S[1258], J.Get(M_shaders.U_3, N.uTime, ref S[1256]));
return m_283;
}
}
}
