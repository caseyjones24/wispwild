// Written by unity/tools/translate from src/surf.js. Do not edit: change the browser game and run the tool again.
#pragma warning disable
using System;
using Unity.IL2CPP.CompilerServices;

namespace Wisp.Js {
[Il2CppSetOption(Option.NullChecks, false), Il2CppSetOption(Option.ArrayBoundsChecks, false)]
public static class M_surf {
static readonly Site[] S = new Site[1195];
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
public static Val v_16;
public static double R_17;
public static double STEP_18;
public static double W_19;
public static double REACH_20;
public static double WET_T_21;
public static double WAVE_22;
public static double HEAD_23;
public static double BASE_V_24;
public static double MAX_V_25;
public static double HOP_26;
public static Val UP_27;
public static Val DOWN_28;
public static Val TAIL_29;
public static Val GAPS_30;
public static Val THORNS_31;
public static Val LANDS_32;
public static Val CIS_33;
public static readonly Cls Surf_34 = new Cls("Surf");
internal static bool begun;
// As before the first start: nothing of the last one is held on to.
public static void Again() { begun = false; v_16 = default(Val); R_17 = default(double); STEP_18 = default(double); W_19 = default(double); REACH_20 = default(double); WET_T_21 = default(double); WAVE_22 = default(double); HEAD_23 = default(double); BASE_V_24 = default(double); MAX_V_25 = default(double); HOP_26 = default(double); UP_27 = default(Val); DOWN_28 = default(Val); TAIL_29 = default(Val); GAPS_30 = default(Val); THORNS_31 = default(Val); LANDS_32 = default(Val); CIS_33 = default(Val); }
public static void Init() { if (begun) return; begun = true;
M_world.Init();
M_shaders.Init();
M_fx.Init();
M_audio.Init();
M_input.Init();
M_entities.Init();
Main();
}
static Val Main() { Val self = default(Val);
v_16 = (Val)new Three.Vector3();
R_17 = (Math.PI / 180d);
STEP_18 = 1.2d;
W_19 = 1.7d;
REACH_20 = 80d;
WET_T_21 = 9d;
WAVE_22 = 78d;
HEAD_23 = 40d;
BASE_V_24 = 20d;
MAX_V_25 = 36d;
HOP_26 = 13d;
UP_27 = J.A(J.A(150d, 50d, 1.6d), J.A(128d, 53d, 5d), J.A(100d, 54d, 6d), J.A(60d, 54d, 9d), J.A(0d, 54d, 11.6d), J.A((-48d), 49d, 13.8d), J.A((-100d), 54d, 20d), J.A((-170d), 54d, 28d), J.A((-230d), 54d, 35d), J.A((-258d), 52d, 38.4d));
DOWN_28 = J.A(J.A(90d, 42d, 37.6d), J.A(70d, 40d, 36d), J.A(40d, 40d, 26d), J.A(15d, 40d, 24d), J.A(5d, 40d, 25.5d), J.A((-30d), 40d, 17d), J.A((-70d), 40d, 14.5d), J.A((-85d), 40d, 16d), J.A((-125d), 40d, 10d), J.A((-165d), 40d, 8.4d));
TAIL_29 = J.A(J.A((-38.5d), 0d, 7.6d), J.A((-34d), 8d, 7.2d), J.A((-27d), 12d, 7.6d), J.A((-20d), 12d, 9.6d));
GAPS_30 = J.A(J.A(104d, 6d), J.A(25d, 8d), J.A((-82d), 9d), J.A((-212d), 10d));
THORNS_31 = J.A(82d, (-14d), (-130d), (-244d));
LANDS_32 = J.A(J.O(L0, 60d, 48.4d, 9d, J.A(60d, 60d)), J.O(L1, true, J.A((-66d), 55d)), J.O(L0, (-170d), 48.4d, 28d, J.A((-170d), 60d)));
CIS_33 = J.O(L2, 95d, 47d, 38d, 6.6d);
Surf_34.Setup(default(Val));
Surf_34.ctor = (Fn)J.F1(Surf_34_ctor).o;
Surf_34.Getter(N.taken, J.F0(Surf_34_get_taken));
Surf_34.Getter(N.busy, J.F0(Surf_34_get_busy));
Surf_34.Getter(N.T, J.F0(Surf_34_get_T));
Surf_34.Getter(N.after, J.F0(Surf_34_get_after));
Surf_34.Method(N.settle, J.F0(Surf_34_settle));
Surf_34.Method(N.flume, J.F2(Surf_34_flume));
Surf_34.Method(N.pt, J.F3(Surf_34_pt));
Surf_34.Method(N.dir, J.F3(Surf_34_dir));
Surf_34.Method(N.gapAt, J.F2(Surf_34_gapAt));
Surf_34.Method(N.nearest, J.F3(Surf_34_nearest));
Surf_34.Method(N.build, J.F1(Surf_34_build));
Surf_34.Method(N.deck, J.F3(Surf_34_deck));
Surf_34.Method(N.wetAt, J.F2(Surf_34_wetAt));
Surf_34.Method(N.pour, J.F3(Surf_34_pour));
Surf_34.Method(N.waterAt, J.F2(Surf_34_waterAt));
Surf_34.Method(N.cast, J.F1(Surf_34_cast));
Surf_34.Method(N.gust, J.F0(Surf_34_gust));
Surf_34.Method(N.fireAt, J.F0(Surf_34_fireAt));
Surf_34.Method(N.solidHit, J.F1(Surf_34_solidHit));
Surf_34.Method(N.interact, J.F0(Surf_34_interact));
Surf_34.Method(N.targets, J.F3(Surf_34_targets));
Surf_34.Getter(N.riding, J.F0(Surf_34_get_riding));
Surf_34.Method(N.ride, J.F4(Surf_34_ride));
Surf_34.Method(N.off, J.F0(Surf_34_off));
Surf_34.Method(N.fly, J.F2(Surf_34_fly));
Surf_34.Method(N.swing, J.F3(Surf_34_swing));
Surf_34.Method(N.burstOut, J.F0(Surf_34_burstOut));
Surf_34.Method(N.wake, J.F0(Surf_34_wake));
Surf_34.Method(N.reach, J.F2(Surf_34_reach));
Surf_34.Method(N.update, J.F1(Surf_34_update));
return default(Val);
}
public static Val Surf_34_ctor(Val self, Val G_36) { Val c_37 = default(Val);
double seed_41 = default(double);
Val rand_42 = default(Val);
_ = J.Set(self, N.G, ref S[0], G_36);
_ = J.Set(self, N.t, ref S[1], 0d);
_ = J.Set(self, N.stage, ref S[2], 0d);
_ = J.Set(self, N.cur, ref S[3], Val.Null);
_ = J.Set(self, N.hop, ref S[4], Val.Null);
_ = J.Set(self, N.S, ref S[10], (J.T(out Val t1, J.Get(J.Get(G_36, N.state, ref S[5]), N.surf, ref S[6])) ? t1 : J.Set(J.Get(G_36, N.state, ref S[8]), N.surf, ref S[9], J.O(L3, J.A(0d, 0d, 0d)))));
c_37 = J.Set(self, N.c, ref S[11], M_world.P_147((Val)("mist"), 0d, 0d, 0d));
_ = J.Set(c_37, N.y, ref S[12], 4d);
_ = J.Set(self, N.wood, ref S[13], M_shaders.patchLit_16((Val)new Three.MeshLambertMaterial(J.O(L4, 8806460d, Three.DoubleSide))));
_ = J.Set(self, N.stone, ref S[14], M_shaders.patchLit_16((Val)new Three.MeshLambertMaterial(J.O(L5, 9211804d))));
Val polar_38(Val l_43) => J.M(l_43, N.map, ref S[15], J.F1((_3, p3_0) => { Val a_44 = J.At(p3_0, 0d);
Val r_45 = J.At(p3_0, 1d);
Val y_46 = J.At(p3_0, 2d);
return (Val)new Three.Vector3((J.Xn(c_37, ref S[16]) + (Lib.Cos((J.N(a_44) * R_17)) * J.N(r_45))), J.Add(J.Y(c_37, ref S[17]), y_46), (J.Zn(c_37, ref S[18]) + (Lib.Sin((J.N(a_44) * R_17)) * J.N(r_45)))); }));
Val arc_39(Val l_47) { Val o_48 = J.A();
{ double i_49_o = 0d;
for (; (i_49_o < (J.Len(l_47) - 1d)); i_49_o++) { double i_49 = i_49_o;
{ double n_50 = default(double);
n_50 = Math.Ceiling((Math.Abs((J.N(J.At(J.At(l_47, (i_49 + 1d)), 0d)) - J.N(J.At(J.At(l_47, i_49), 0d)))) / 6d));
{ double k_51_o = 0d;
for (; (k_51_o < n_50); k_51_o++) { double k_51 = k_51_o;
{ _ = J.M(o_48, N.push, ref S[19], J.M(J.At(l_47, i_49), N.map, ref S[20], J.F2((_5, q_52, j_53) => J.Add(q_52, (Val)((((J.N(J.GetK(J.At(l_47, (i_49 + 1d)), j_53)) - J.N(q_52)) * k_51) / n_50))))));
} } }
} } }
_ = J.M(o_48, N.push, ref S[21], J.At(l_47, (J.Len(l_47) - 1d)));
return o_48;
}
_ = J.Set(self, N.up, ref S[23], J.M(self, N.flume, ref S[22], polar_38(arc_39(UP_27)), "up"));
_ = J.Set(self, N.down, ref S[30], J.M(self, N.flume, ref S[24], J.M(polar_38(arc_39(DOWN_28)), N.concat, ref S[25], J.M(TAIL_29, N.map, ref S[26], J.F1((_6, p6_0) => { Val x_54 = J.At(p6_0, 0d);
Val z_55 = J.At(p6_0, 1d);
Val y_56 = J.At(p6_0, 2d);
return (Val)new Three.Vector3(J.Add(J.X(c_37, ref S[27]), x_54), J.Add(J.Y(c_37, ref S[28]), y_56), J.Add(J.Z(c_37, ref S[29]), z_55)); }))), "down"));
_ = J.Set(self, N.all, ref S[33], J.A(J.Get(self, N.up, ref S[31]), J.Get(self, N.down, ref S[32])));
double at_40(Val a_57) { Val q_58 = J.M(v_16, N.set, ref S[34], (J.Xn(c_37, ref S[35]) + (Lib.Cos((J.N(a_57) * R_17)) * 54d)), 0d, (J.Zn(c_37, ref S[36]) + (Lib.Sin((J.N(a_57) * R_17)) * 54d)));
Val n_59 = J.Get(J.Get(self, N.up, ref S[37]), N.n, ref S[38]);
double b_60 = 0d;
double bd_61 = 1000000000d;
double want_62 = (((150d - J.N(a_57)) / 406d) * J.N(n_59));
{ double i_63 = Lib.Max(0d, Math.Floor((want_62 - (J.N(n_59) * 0.12d))));
for (; (i_63 < Lib.Min(J.N(n_59), (want_62 + (J.N(n_59) * 0.12d)))); i_63++) { { Val p_64 = J.At(J.Get(J.Get(self, N.up, ref S[39]), N.p, ref S[40]), i_63);
double d_65 = Lib.Hypot((J.Xn(p_64, ref S[41]) - J.Xn(q_58, ref S[42])), (J.Zn(p_64, ref S[43]) - J.Zn(q_58, ref S[44])));
if ((d_65 < bd_61)) { _ = (bd_61 = d_65);
_ = (b_60 = i_63);
}
} } }
return (b_60 * STEP_18);
}
_ = J.Set(J.Get(self, N.up, ref S[47]), N.gaps, ref S[48], J.M(GAPS_30, N.map, ref S[46], J.F1((_8, p8_0) => { Val a_66 = J.At(p8_0, 0d);
Val w_67 = J.At(p8_0, 1d);
double s_68 = at_40(a_66);
return J.A((s_68 - (J.N(w_67) / 2d)), (s_68 + (J.N(w_67) / 2d)));
})));
{ Arr t4 = J.It(J.Get(self, N.all, ref S[49])); for (int it4 = 0; it4 < t4.n; it4++) { Val ch_69 = t4.a[it4];
{ _ = J.M(self, N.build, ref S[50], ch_69);
} } }
seed_41 = 7d;
rand_42 = J.F0((_9) => (Val)(((seed_41 = ((seed_41 * 16807d) % 2147483647d)) / 2147483647d)));
_ = J.Set(self, N.thorns, ref S[69], J.M(THORNS_31, N.map, ref S[51], J.F1((_10, a_70) => { Val q_72 = default(Val);
Val d_73 = default(Val);
double s_71 = at_40(a_70);
q_72 = J.M(self, N.pt, ref S[52], J.Get(self, N.up, ref S[53]), s_71, (Val)new Three.Vector3());
d_73 = J.M(self, N.dir, ref S[54], J.Get(self, N.up, ref S[55]), s_71);
Val bs_74 = J.M(J.A((-1.1d), 1.1d), N.map, ref S[56], J.F1((_11, k_75) => { Val b_76 = J.New((Val)M_entities.Bramble_57, (Val)new Three.Vector3((J.Xn(q_72, ref S[57]) - (J.Zn(d_73, ref S[58]) * J.N(k_75))), J.Y(q_72, ref S[59]), (J.Zn(q_72, ref S[60]) + (J.Xn(d_73, ref S[61]) * J.N(k_75)))), J.Get(G_36, N.scene, ref S[62]), rand_42, 1d);
_ = J.Set(J.Get(b_76, N.col, ref S[65]), N.bottom, ref S[66], (J.Yn(q_72, ref S[64]) - 1d));
_ = J.M(J.Get(G_36, N.brambles, ref S[67]), N.push, ref S[68], b_76);
return b_76;
}));
return J.O(L6, s_71, bs_74);
})));
_ = J.Set(self, N.lands, ref S[123], J.M(LANDS_32, N.map, ref S[70], J.F2((_12, l_77, i_78) => { Val p_79 = default(Val);
if (J.T(J.Get(l_77, N.ledge, ref S[71]))) { _ = (p_79 = M_world.P_147((Val)("ledge"), 0d, 0d, 0d));
} else { _ = (p_79 = (Val)new Three.Vector3((J.Xn(c_37, ref S[72]) + (Lib.Cos((J.N(J.Get(l_77, N.a, ref S[73])) * R_17)) * J.Gn(l_77, N.r, ref S[74]))), (J.Yn(c_37, ref S[75]) + J.Yn(l_77, ref S[76])), (J.Zn(c_37, ref S[77]) + (Lib.Sin((J.N(J.Get(l_77, N.a, ref S[78])) * R_17)) * J.Gn(l_77, N.r, ref S[79])))));
_ = J.M(self, N.deck, ref S[80], p_79, 3.9d);
}
Val spring_80 = J.New((Val)M_entities.Spring_55, i_78, p_79, J.Get(G_36, N.scene, ref S[81]));
_ = J.M(J.Get(J.Get(spring_80, N.obj, ref S[82]), N.scale, ref S[83]), N.setScalar, ref S[84], 0.8d);
Val col_81 = J.At(M_world.colliders_154, (J.Len(M_world.colliders_154) - 1d));
_ = J.Set(col_81, N.bottom, ref S[86], (J.Yn(p_79, ref S[85]) - 1d));
_ = J.Set(col_81, N.r, ref S[87], 1.4d);
_ = J.Set(J.Get(spring_80, N.beacon, ref S[89]), N.visible, ref S[90], false);
double x_82 = (J.Xn(c_37, ref S[91]) + (Lib.Cos((J.N(J.At(J.Get(l_77, N.g, ref S[92]), 0d)) * R_17)) * J.N(J.At(J.Get(l_77, N.g, ref S[93]), 1d))));
double z_83 = (J.Zn(c_37, ref S[94]) + (Lib.Sin((J.N(J.At(J.Get(l_77, N.g, ref S[95]), 0d)) * R_17)) * J.N(J.At(J.Get(l_77, N.g, ref S[96]), 1d))));
Val base_84 = (Val)new Three.Vector3(x_82, M_world.groundAt_144(x_82, z_83, (J.Yn(c_37, ref S[97]) + 8d)), z_83);
Val ring_85 = (Val)new Three.Mesh((Val)new Three.TorusGeometry(1.7d, 0.4d, 7d, 18d), J.Get(self, N.stone, ref S[98]));
_ = J.Set(J.Get(ring_85, N.rotation, ref S[100]), N.x, ref S[101], (Math.PI / 2d));
_ = J.Set(J.Tmp(out Val t8, J.M(J.Get(ring_85, N.position, ref S[102]), N.copy, ref S[103], base_84)), N.y, ref S[105], (J.Yn(t8, ref S[104]) + 0.25d));
_ = J.Set(ring_85, N.castShadow, ref S[107], J.Set(ring_85, N.receiveShadow, ref S[106], true));
_ = J.M(J.Get(G_36, N.scene, ref S[108]), N.add, ref S[109], ring_85);
Val jet_86 = (Val)new Three.Mesh(J.M((Val)new Three.CylinderGeometry(1.1d, 1.5d, 1d, 14d, 1d, true), N.translate, ref S[110], 0d, 0.5d, 0d), (J.T(out Val t9, J.Get(self, N.jetMat, ref S[111])) ? t9 : (Val)J.Set(self, N.jetMat, ref S[112], (Val)new Three.MeshBasicMaterial(J.O(L7, 10476799d, true, 0.42d, false, Three.DoubleSide)))));
_ = J.M(J.Get(jet_86, N.position, ref S[113]), N.copy, ref S[114], base_84);
_ = J.Set(J.Get(jet_86, N.scale, ref S[116]), N.y, ref S[117], 0.01d);
_ = J.Set(jet_86, N.visible, ref S[118], false);
_ = J.M(J.Get(G_36, N.scene, ref S[119]), N.add, ref S[120], jet_86);
return J.O(L8, i_78, p_79, spring_80, base_84, jet_86, ((J.Yn(p_79, ref S[121]) - J.Yn(base_84, ref S[122])) + 4d), false, 0d);
})));
{ Val p_87 = J.Set(self, N.cis, ref S[132], (Val)new Three.Vector3((J.Xn(c_37, ref S[124]) + (Lib.Cos((J.N(J.Get(CIS_33, N.a, ref S[125])) * R_17)) * J.Gn(CIS_33, N.r, ref S[126]))), (J.Yn(c_37, ref S[127]) + J.Yn(CIS_33, ref S[128])), (J.Zn(c_37, ref S[129]) + (Lib.Sin((J.N(J.Get(CIS_33, N.a, ref S[130])) * R_17)) * J.Gn(CIS_33, N.r, ref S[131])))));
_ = J.M(self, N.deck, ref S[133], p_87, J.Get(CIS_33, N.R, ref S[134]), true);
Val rim_88 = (Val)new Three.Mesh((Val)new Three.TorusGeometry(3d, 0.45d, 8d, 28d), J.Get(self, N.stone, ref S[135]));
_ = J.Set(J.Get(rim_88, N.rotation, ref S[137]), N.x, ref S[138], (Math.PI / 2d));
_ = J.Set(J.Tmp(out Val t12, J.M(J.Get(rim_88, N.position, ref S[139]), N.copy, ref S[140], p_87)), N.y, ref S[142], (J.Yn(t12, ref S[141]) + 0.35d));
_ = J.Set(rim_88, N.castShadow, ref S[143], true);
_ = J.M(J.Get(G_36, N.scene, ref S[144]), N.add, ref S[145], rim_88);
_ = J.Set(self, N.pool, ref S[147], (Val)new Three.Mesh(J.M((Val)new Three.CircleGeometry(2.9d, 28d), N.rotateX, ref S[146], ((-Math.PI) / 2d)), (Val)new Three.MeshBasicMaterial(J.O(L5, 4168400d))));
_ = J.Set(J.Tmp(out Val t13, J.M(J.Get(J.Get(self, N.pool, ref S[148]), N.position, ref S[149]), N.copy, ref S[150], p_87)), N.y, ref S[152], (J.Yn(t13, ref S[151]) + 0.42d));
_ = J.M(J.Get(G_36, N.scene, ref S[153]), N.add, ref S[154], J.Get(self, N.pool, ref S[155]));
_ = J.Set(self, N.glow, ref S[156], M_fx.glowSprite_24((Val)(9427199d), 9d, 0.6d));
_ = J.Set(J.Tmp(out Val t14, J.M(J.Get(J.Get(self, N.glow, ref S[157]), N.position, ref S[158]), N.copy, ref S[159], p_87)), N.y, ref S[161], (J.Yn(t14, ref S[160]) + 2d));
_ = J.M(J.Get(G_36, N.scene, ref S[162]), N.add, ref S[163], J.Get(self, N.glow, ref S[164]));
}
_ = J.M(J.Get(self, N.lands, ref S[165]), N.forEach, ref S[166], J.F1((_13, l_89) => { if (J.T(J.GetK(J.Get(J.Get(self, N.S, ref S[167]), N.l, ref S[168]), J.Get(l_89, N.i, ref S[169])))) { _ = J.M(self, N.reach, ref S[170], l_89, true);
}
return default(Val);
}));
if (J.T(J.Get(J.Get(G_36, N.state, ref S[171]), N.heart2, ref S[172]))) { _ = J.M(self, N.settle, ref S[173]);
}
return default(Val);
}
public static Val Surf_34_get_taken(Val self) { return (Val)(((J.N(J.Get(self, N.stage, ref S[175])) > 0d) || !!J.T(J.Get(J.Get(J.Get(self, N.G, ref S[176]), N.state, ref S[177]), N.heart2, ref S[178]))));
}
public static Val Surf_34_get_busy(Val self) { return (Val)(((J.Eq(J.Get(self, N.stage, ref S[179]), (Val)(1d)) || J.Eq(J.Get(self, N.stage, ref S[180]), (Val)(2d))) || ((J.N(J.Get(self, N.t, ref S[183])) - J.N((J.NN(out Val t18, J.Get(self, N.landT, ref S[184])) ? t18 : (Val)((-99d))))) < 6d)));
}
public static Val Surf_34_get_T(Val self) { return J.Get(self, N.cis, ref S[185]);
}
public static Val Surf_34_get_after(Val self) { return (Val)("Ride it down");
}
public static Val Surf_34_settle(Val self) { _ = J.Set(self, N.stage, ref S[186], 3d);
{ Arr t19 = J.It(J.Get(self, N.thorns, ref S[187])); for (int it19 = 0; it19 < t19.n; it19++) { Val th_90 = t19.a[it19];
{ { Arr t20 = J.It(J.Get(th_90, N.bs, ref S[188])); for (int it20 = 0; it20 < t20.n; it20++) { Val b_91 = t20.a[it20];
{ if (J.Eq(J.Get(b_91, N.state, ref S[189]), (Val)(0d))) { _ = J.Set(b_91, N.state, ref S[190], 1d);
_ = J.Set(b_91, N.t, ref S[191], 2d);
}
} } }
} } }
{ Arr t21 = J.It(J.Get(self, N.all, ref S[192])); for (int it21 = 0; it21 < t21.n; it21++) { Val ch_92 = t21.a[it21];
{ _ = J.Set(ch_92, N.ever, ref S[193], true);
} } }
{ Arr t22 = J.It(J.Get(self, N.lands, ref S[194])); for (int it22 = 0; it22 < t22.n; it22++) { Val l_93 = t22.a[it22];
{ _ = J.M(self, N.reach, ref S[195], l_93, true);
} } }
_ = J.Set(J.Get(self, N.glow, ref S[197]), N.visible, ref S[198], false);
return default(Val);
}
public static Val Surf_34_flume(Val self, Val ctrl_94, Val name_95) { Val curve_96 = (Val)new Three.CatmullRomCurve3(ctrl_94, false, "centripetal");
Val len_97 = J.M(curve_96, N.getLength, ref S[199]);
_ = J.Set(curve_96, N.arcLengthDivisions, ref S[200], 1200d);
_ = J.M(curve_96, N.updateArcLengths, ref S[201]);
double n_98 = Math.Floor((J.N(len_97) / STEP_18));
Val p_99 = J.A();
{ double i_100 = 0d;
for (; (i_100 <= n_98); i_100++) { { _ = J.M(p_99, N.push, ref S[202], J.M(curve_96, N.getPointAt, ref S[203], (i_100 / n_98)));
} } }
{ Arr t24 = J.It(p_99); for (int it24 = 0; it24 < t24.n; it24++) { Val q_101 = t24.a[it24];
{ double g_102 = M_world.groundAt_144(J.Xn(q_101, ref S[204]), J.Zn(q_101, ref S[205]), (J.Yn(q_101, ref S[206]) + 3d));
if (((g_102 > (J.Yn(q_101, ref S[208]) - 0.7d)) && (g_102 < (J.Yn(q_101, ref S[210]) + 4d)))) { _ = J.Set(q_101, N.y, ref S[211], (g_102 + 0.7d));
}
} } }
{ double k_103 = 0d;
for (; (k_103 < 6d); k_103++) { { { double i_104 = 1d;
for (; (i_104 < n_98); i_104++) { { _ = J.Set(J.At(p_99, i_104), N.y, ref S[215], (((J.Yn(J.At(p_99, (i_104 - 1d)), ref S[212]) + (J.Yn(J.At(p_99, i_104), ref S[213]) * 2d)) + J.Yn(J.At(p_99, (i_104 + 1d)), ref S[214])) / 4d));
} } }
} } }
return J.O(L9, name_95, p_99, n_98, (n_98 * STEP_18), J.A(), Val.Null, false);
}
public static Val Surf_34_pt(Val self, Val ch_105, Val s_106, Val p20_2) { Val o_107 = J.Def(p20_2) ? p20_2 : (Val)new Three.Vector3();
double f_108 = Lib.Max(0d, Lib.Min((J.N(J.Get(ch_105, N.n, ref S[216])) - 0.001d), (J.N(s_106) / STEP_18)));
double i_109 = Math.Floor(f_108);
return J.M(o_107, N.lerpVectors, ref S[217], J.At(J.Get(ch_105, N.p, ref S[218]), i_109), J.At(J.Get(ch_105, N.p, ref S[219]), (i_109 + 1d)), (f_108 - i_109));
}
public static Val Surf_34_dir(Val self, Val ch_110, Val s_111, Val p21_2) { Val o_112 = J.Def(p21_2) ? p21_2 : (Val)new Three.Vector3();
double i_113 = Lib.Max(1d, Lib.Min((J.N(J.Get(ch_110, N.n, ref S[220])) - 1d), Lib.Round((J.N(s_111) / STEP_18))));
return J.M(J.M(o_112, N.subVectors, ref S[221], J.At(J.Get(ch_110, N.p, ref S[222]), (i_113 + 1d)), J.At(J.Get(ch_110, N.p, ref S[223]), (i_113 - 1d))), N.normalize, ref S[224]);
}
public static Val Surf_34_gapAt(Val self, Val ch_114, Val s_115) { return J.M(J.Get(ch_114, N.gaps, ref S[225]), N.find, ref S[226], J.F1((_23, g_116) => (Val)((J.Gt(s_115, J.At(g_116, 0d)) && J.Lt(s_115, J.At(g_116, 1d))))));
}
public static Val Surf_34_nearest(Val self, Val ch_117, Val q_118, Val p24_2) { Val dy_119 = J.Def(p24_2) ? p24_2 : (Val)(3d);
double b_120 = (-1d);
double bd_121 = 1000000000d;
{ double i_122 = 0d;
for (; (i_122 <= J.N(J.Get(ch_117, N.n, ref S[228]))); i_122++) { { Val p_123 = J.At(J.Get(ch_117, N.p, ref S[229]), i_122);
if ((Math.Abs((J.Yn(p_123, ref S[232]) - J.Yn(q_118, ref S[233]))) > J.N(dy_119))) { continue;
}
double d_124 = (Math.Pow((J.Xn(p_123, ref S[234]) - J.Xn(q_118, ref S[235])), 2d) + Math.Pow((J.Zn(p_123, ref S[236]) - J.Zn(q_118, ref S[237])), 2d));
if ((d_124 < bd_121)) { _ = (bd_121 = d_124);
_ = (b_120 = i_122);
}
} } }
return ((b_120 < 0d) ? Val.Null : J.O(L10, ch_117, (b_120 * STEP_18), Math.Sqrt(bd_121)));
}
public static Val Surf_34_build(Val self, Val ch_125) { Val im_142 = default(Val);
Val G_126 = J.Get(self, N.G, ref S[238]);
Val prof_127 = J.A(J.A(((-W_19) - 0.18d), 0.85d), J.A(((-W_19) - 0.18d), (-0.32d)), J.A((W_19 + 0.18d), (-0.32d)), J.A((W_19 + 0.18d), 0.85d), J.A(W_19, 0.85d), J.A(W_19, 0d), J.A((-W_19), 0d), J.A((-W_19), 0.85d), J.A(((-W_19) - 0.18d), 0.85d));
Val pos_128 = J.A();
Val idx_129 = J.A();
Val wp_130 = J.A();
Val wu_131 = J.A();
Val wi_132 = J.A();
Val d_133 = (Val)new Three.Vector3();
double prev_134 = (-1d);
double wprev_135 = (-1d);
{ double i_143 = 0d;
for (; (i_143 <= J.N(J.Get(ch_125, N.n, ref S[240]))); i_143++) { { Val p_144 = J.At(J.Get(ch_125, N.p, ref S[241]), i_143);
bool open_145 = !J.T(J.M(self, N.gapAt, ref S[242], ch_125, (i_143 * STEP_18)));
_ = J.M(self, N.dir, ref S[243], ch_125, (i_143 * STEP_18), d_133);
double h_146 = Lib.Hypot(J.Xn(d_133, ref S[244]), J.Zn(d_133, ref S[245]));
double sx_147 = ((-J.Zn(d_133, ref S[246])) / h_146);
double sz_148 = (J.Xn(d_133, ref S[247]) / h_146);
if (open_145) { double b_150 = (J.Len(pos_128) / 3d);
{ Arr t27 = J.It(prof_127); for (int it27 = 0; it27 < t27.n; it27++) { Val a_151 = J.At(t27.a[it27], 0d);
Val y_152 = J.At(t27.a[it27], 1d);
{ _ = J.M(pos_128, N.push, ref S[248], (J.Xn(p_144, ref S[249]) + (sx_147 * J.N(a_151))), J.Add(J.Y(p_144, ref S[250]), y_152), (J.Zn(p_144, ref S[251]) + (sz_148 * J.N(a_151))));
} } }
if ((prev_134 >= 0d)) { { double k_153 = 0d;
for (; (k_153 < (J.Len(prof_127) - 1d)); k_153++) { { _ = J.M(idx_129, N.push, ref S[252], (prev_134 + k_153), (b_150 + k_153), ((prev_134 + k_153) + 1d), (b_150 + k_153), ((b_150 + k_153) + 1d), ((prev_134 + k_153) + 1d));
} } }
}
_ = (prev_134 = b_150);
} else { _ = (prev_134 = (-1d));
}
double w_149 = (J.Len(wp_130) / 3d);
{ Arr t28 = J.It(J.A((-W_19), W_19)); for (int it28 = 0; it28 < t28.n; it28++) { Val a_154 = t28.a[it28];
{ _ = J.M(wp_130, N.push, ref S[253], (J.Xn(p_144, ref S[254]) + (sx_147 * J.N(a_154))), (J.Yn(p_144, ref S[255]) + 0.34d), (J.Zn(p_144, ref S[256]) + (sz_148 * J.N(a_154))));
_ = J.M(wu_131, N.push, ref S[257], (J.N(a_154) / W_19), (i_143 * STEP_18));
} } }
if ((wprev_135 >= 0d)) { _ = J.M(wi_132, N.push, ref S[258], wprev_135, w_149, (wprev_135 + 1d), w_149, (w_149 + 1d), (wprev_135 + 1d));
}
_ = (wprev_135 = w_149);
} } }
Val g_136 = (Val)new Three.BufferGeometry();
_ = J.M(g_136, N.setAttribute, ref S[259], "position", (Val)new Three.Float32BufferAttribute(pos_128, 3d));
_ = J.M(g_136, N.setIndex, ref S[260], idx_129);
Val flat_137 = J.M(g_136, N.toNonIndexed, ref S[261]);
_ = J.M(flat_137, N.computeVertexNormals, ref S[262]);
Val m_138 = (Val)new Three.Mesh(flat_137, J.Get(self, N.wood, ref S[263]));
_ = J.Set(J.Get(m_138, N.userData, ref S[265]), N.look, ref S[266], "plain");
_ = J.Set(J.Get(m_138, N.userData, ref S[268]), N.crisp, ref S[269], true);
_ = J.Set(m_138, N.castShadow, ref S[271], J.Set(m_138, N.receiveShadow, ref S[270], true));
_ = J.M(J.Get(G_126, N.scene, ref S[272]), N.add, ref S[273], m_138);
Val wg_139 = (Val)new Three.BufferGeometry();
_ = J.M(wg_139, N.setAttribute, ref S[274], "position", (Val)new Three.Float32BufferAttribute(wp_130, 3d));
_ = J.M(wg_139, N.setAttribute, ref S[275], "uv", (Val)new Three.Float32BufferAttribute(wu_131, 2d));
_ = J.M(wg_139, N.setIndex, ref S[276], wi_132);
_ = J.Set(ch_125, N.mat, ref S[277], waterMat_35());
_ = J.Set(ch_125, N.water, ref S[279], (Val)new Three.Mesh(wg_139, J.Get(ch_125, N.mat, ref S[278])));
_ = J.Set(J.Get(J.Get(ch_125, N.water, ref S[282]), N.userData, ref S[283]), N.crisp, ref S[284], true);
_ = J.Set(J.Get(ch_125, N.water, ref S[286]), N.visible, ref S[287], false);
_ = J.M(J.Get(G_126, N.scene, ref S[288]), N.add, ref S[289], J.Get(ch_125, N.water, ref S[290]));
{ double i_155_o = 0d;
for (; (i_155_o < J.N(J.Get(ch_125, N.n, ref S[292]))); _ = (i_155_o += 5d)) { double i_155 = i_155_o;
{ double j_156 = default(double);
j_156 = Lib.Min(J.N(J.Get(ch_125, N.n, ref S[293])), (i_155 + 5d));
double a_157 = i_155;
double b_158 = j_156;
Val gp_159 = J.M(J.Get(ch_125, N.gaps, ref S[294]), N.find, ref S[295], J.F1((_26, q_160) => (Val)(((J.N(J.At(q_160, 1d)) > (i_155 * STEP_18)) && (J.N(J.At(q_160, 0d)) < (j_156 * STEP_18))))));
if (J.T(gp_159)) { if ((J.N(J.At(gp_159, 0d)) > (i_155 * STEP_18))) { _ = (b_158 = Math.Floor((J.N(J.At(gp_159, 0d)) / STEP_18)));
} else if ((J.N(J.At(gp_159, 1d)) < (j_156 * STEP_18))) { _ = (a_157 = Math.Ceiling((J.N(J.At(gp_159, 1d)) / STEP_18)));
} else { continue;
}

if ((b_158 <= a_157)) { continue;
}
}
_ = J.M(M_world.ramps_155, N.push, ref S[296], J.O(L11, J.M(J.At(J.Get(ch_125, N.p, ref S[297]), a_157), N.clone, ref S[298]), J.M(J.At(J.Get(ch_125, N.p, ref S[299]), b_158), N.clone, ref S[300]), (W_19 + 0.1d)));
} } }
Val posts_140 = J.A();
Val arms_141 = J.A();
{ double i_161 = 6d;
for (; (i_161 < J.N(J.Get(ch_125, N.n, ref S[302]))); _ = (i_161 += 13d)) { { Val p_162 = default(Val);
p_162 = J.At(J.Get(ch_125, N.p, ref S[303]), i_161);
if (J.T(J.M(self, N.gapAt, ref S[304], ch_125, (i_161 * STEP_18)))) { continue;
}
if (J.T(J.M(J.Get(ch_125, N.p, ref S[305]), N.some, ref S[306], J.F1((_27, q_164) => (Val)(((J.Yn(q_164, ref S[309]) < (J.Yn(p_162, ref S[310]) - 5d)) && (Lib.Hypot((J.Xn(q_164, ref S[315]) - J.Xn(p_162, ref S[316])), (J.Zn(q_164, ref S[317]) - J.Zn(p_162, ref S[318]))) < 3d))))))) { double dx_165 = (J.Xn(p_162, ref S[319]) - J.Xn(J.Get(self, N.c, ref S[320]), ref S[321]));
double dz_166 = (J.Zn(p_162, ref S[322]) - J.Zn(J.Get(self, N.c, ref S[323]), ref S[324]));
double h_167 = Lib.Hypot(dx_165, dz_166);
Val o_168 = (Val)new Three.Vector3((J.Xn(p_162, ref S[325]) + ((dx_165 / h_167) * 3.6d)), J.Y(p_162, ref S[326]), (J.Zn(p_162, ref S[327]) + ((dz_166 / h_167) * 3.6d)));
_ = J.M(arms_141, N.push, ref S[328], J.A(p_162, o_168));
_ = (p_162 = o_168);
}
double y_163 = M_world.groundAt_144(J.Xn(p_162, ref S[329]), J.Zn(p_162, ref S[330]), (J.Yn(p_162, ref S[331]) - 1.2d));
if ((!(y_163 > (-100000000d)) || ((J.Yn(p_162, ref S[333]) - y_163) < 1.4d))) { continue;
}
_ = J.M(posts_140, N.push, ref S[334], J.A(p_162, y_163));
_ = J.M(M_world.colliders_154, N.push, ref S[335], J.O(L12, J.X(p_162, ref S[336]), J.Z(p_162, ref S[337]), 0.42d, (J.Yn(p_162, ref S[338]) - 0.5d), (y_163 - 1d)));
} } }
im_142 = (Val)new Three.InstancedMesh(J.M((Val)new Three.CylinderGeometry(0.26d, 0.42d, 1d, 8d), N.translate, ref S[339], 0d, 0.5d, 0d), J.Get(self, N.wood, ref S[340]), J.Len(posts_140));
_ = J.M(posts_140, N.forEach, ref S[341], J.F2((_28, p28_0, i_171) => { Val p_169 = J.At(p28_0, 0d);
Val y_170 = J.At(p28_0, 1d);
return J.M(im_142, N.setMatrixAt, ref S[342], i_171, J.M(J.M((Val)new Three.Matrix4(), N.makeScale, ref S[343], 1d, ((J.Yn(p_169, ref S[344]) - J.N(y_170)) + 0.7d), 1d), N.setPosition, ref S[345], J.X(p_169, ref S[346]), (J.N(y_170) - 1d), J.Z(p_169, ref S[347]))); }));
_ = J.Set(im_142, N.castShadow, ref S[349], J.Set(im_142, N.receiveShadow, ref S[348], true));
_ = J.M(im_142, N.computeBoundingSphere, ref S[350]);
_ = J.M(im_142, N.computeBoundingBox, ref S[351]);
_ = J.M(J.Get(G_126, N.scene, ref S[352]), N.add, ref S[353], im_142);
{ Arr t35 = J.It(arms_141); for (int it35 = 0; it35 < t35.n; it35++) { Val p_172 = J.At(t35.a[it35], 0d);
Val o_173 = J.At(t35.a[it35], 1d);
{ Val m_174 = (Val)new Three.Mesh((Val)new Three.BoxGeometry(0.4d, 0.4d, 5.4d), J.Get(self, N.wood, ref S[354]));
_ = J.Set(J.Tmp(out Val t36, J.M(J.Get(m_174, N.position, ref S[355]), N.lerpVectors, ref S[356], p_172, o_173, 0.62d)), N.y, ref S[358], (J.Yn(t36, ref S[357]) - 0.55d));
_ = J.M(m_174, N.lookAt, ref S[359], J.X(o_173, ref S[360]), J.Y(J.Get(m_174, N.position, ref S[361]), ref S[362]), J.Z(o_173, ref S[363]));
_ = J.Set(m_174, N.castShadow, ref S[364], true);
_ = J.M(J.Get(G_126, N.scene, ref S[365]), N.add, ref S[366], m_174);
} } }
return default(Val);
}
public static Val Surf_34_deck(Val self, Val p_175, Val r_176, Val big_177) { Val G_178 = J.Get(self, N.G, ref S[367]);
Val m_179 = (Val)new Three.Mesh((Val)new Three.CylinderGeometry(r_176, (J.N(r_176) * 0.82d), 1.2d, 22d), J.Get(self, N.stone, ref S[368]));
_ = J.M(J.Get(m_179, N.position, ref S[369]), N.set, ref S[370], J.X(p_175, ref S[371]), (J.Yn(p_175, ref S[372]) - 0.6d), J.Z(p_175, ref S[373]));
_ = J.Set(m_179, N.castShadow, ref S[375], J.Set(m_179, N.receiveShadow, ref S[374], true));
_ = J.M(J.Get(G_178, N.scene, ref S[376]), N.add, ref S[377], m_179);
_ = J.M(J.Get(G_178, N.platforms, ref S[378]), N.push, ref S[379], J.O(L13, J.X(p_175, ref S[380]), J.Z(p_175, ref S[381]), r_176, J.Y(p_175, ref S[382]), (J.Yn(p_175, ref S[383]) - 0.4d), true));
double y_180 = M_world.groundAt_144(J.Xn(p_175, ref S[384]), J.Zn(p_175, ref S[385]), (J.Yn(p_175, ref S[386]) - 2d));
Val col_181 = (Val)new Three.Mesh((Val)new Three.CylinderGeometry((J.T(big_177) ? 2.6d : 1.1d), (J.T(big_177) ? 3.4d : 1.6d), ((J.Yn(p_175, ref S[387]) - y_180) + 1d), 14d), J.Get(self, N.stone, ref S[388]));
_ = J.M(J.Get(col_181, N.position, ref S[389]), N.set, ref S[390], J.X(p_175, ref S[391]), (((J.Yn(p_175, ref S[392]) + y_180) / 2d) - 1d), J.Z(p_175, ref S[393]));
_ = J.Set(J.Get(col_181, N.userData, ref S[395]), N.look, ref S[396], "brick");
_ = J.Set(col_181, N.castShadow, ref S[398], J.Set(col_181, N.receiveShadow, ref S[397], true));
_ = J.M(J.Get(G_178, N.scene, ref S[399]), N.add, ref S[400], col_181);
_ = J.M(M_world.colliders_154, N.push, ref S[401], J.O(L12, J.X(p_175, ref S[402]), J.Z(p_175, ref S[403]), (J.T(big_177) ? 3d : 1.4d), (J.Yn(p_175, ref S[404]) - 1.2d), (y_180 - 1d)));
return default(Val);
}
public static Val Surf_34_wetAt(Val self, Val ch_182, Val s_183) { Val w_184 = J.Get(ch_182, N.wet, ref S[405]);
return (J.T(out Val t38, J.Get(ch_182, N.ever, ref S[406])) ? t38 : (Val)(((!!J.T(w_184) && J.Gt(s_183, J.Get(w_184, N.a, ref S[408]))) && (J.N(s_183) < Lib.Min(J.N(J.Get(w_184, N.head, ref S[411])), J.N(J.Get(w_184, N.b, ref S[412])))))));
}
public static Val Surf_34_pour(Val self, Val ch_185, Val s_186, Val now_187) { Val w_188 = J.Get(ch_185, N.wet, ref S[413]);
if (J.T(J.Get(ch_185, N.ever, ref S[414]))) { return default(Val);
}
Val on_189 = (J.T(out Val t40, (J.T(out Val t41, w_188) ? (Val)((J.N(s_186) > (J.N(J.Get(w_188, N.a, ref S[416])) - 6d))) : t41)) ? (Val)(J.Lt(s_186, J.Add(J.Get(w_188, N.head, ref S[418]), (Val)(12d)))) : t40);
_ = J.Set(ch_185, N.wet, ref S[422], J.O(L14, (J.T(on_189) ? Lib.Max(J.N(J.Get(w_188, N.a, ref S[419])), (J.N(s_186) - 40d)) : (J.N(s_186) - 3d)), Lib.Min((J.Gn(ch_185, N.len, ref S[420]) + 1d), J.N(J.Add(s_186, (Val)(REACH_20)))), Lib.Max(J.N((J.T(on_189) ? J.Get(w_188, N.head, ref S[421]) : (Val)(0d))), J.N((J.T(now_187) ? J.Add(s_186, (Val)(26d)) : J.Add(s_186, (Val)(3d))))), WET_T_21));
if (J.Gt(J.Get(J.Get(ch_185, N.wet, ref S[427]), N.head, ref S[428]), J.Get(J.Get(ch_185, N.wet, ref S[429]), N.b, ref S[430]))) { _ = J.Set(J.Get(ch_185, N.wet, ref S[434]), N.b, ref S[435], J.Get(J.Get(ch_185, N.wet, ref S[432]), N.head, ref S[433]));
}
_ = M_audio.sfx_20((Val)("splash"), 1d);
return default(Val);
}
public static Val Surf_34_waterAt(Val self, Val pos_190, Val r_191) { Val G_192 = J.Get(self, N.G, ref S[436]);
if (!J.Eq(J.Get(G_192, N.level, ref S[437]), (Val)("mist"))) { return (Val)(false);
}
bool hit_193 = false;
if (((J.Eq(J.Get(self, N.stage, ref S[438]), (Val)(0d)) && (Lib.Hypot((J.Xn(pos_190, ref S[445]) - J.Xn(J.Get(self, N.cis, ref S[446]), ref S[447])), (J.Zn(pos_190, ref S[448]) - J.Zn(J.Get(self, N.cis, ref S[449]), ref S[450]))) < J.N(J.Add((Val)(3d), r_191)))) && (Math.Abs((J.Yn(pos_190, ref S[454]) - J.Yn(J.Get(self, N.cis, ref S[455]), ref S[456]))) < 4d))) { _ = J.M(self, N.burstOut, ref S[457]);
return (Val)(true);
}
if (J.T(J.Get(self, N.cur, ref S[458]))) { return (Val)(false);
}
{ Arr t43 = J.It(J.Get(self, N.all, ref S[459])); for (int it43 = 0; it43 < t43.n; it43++) { Val ch_194 = t43.a[it43];
{ if ((J.T(J.Get(ch_194, N.ever, ref S[460])) || (J.Eq(ch_194, J.Get(self, N.down, ref S[461])) && J.Eq(J.Get(self, N.stage, ref S[462]), (Val)(0d))))) { continue;
}
Val n_195 = J.M(self, N.nearest, ref S[463], ch_194, pos_190, 2.5d);
if ((J.T(n_195) && (J.N(J.Get(n_195, N.d, ref S[465])) < (W_19 + (J.N(r_191) * 0.6d))))) { _ = J.M(self, N.pour, ref S[466], ch_194, J.Get(n_195, N.s, ref S[467]));
_ = (hit_193 = true);
}
} } }
return (Val)(hit_193);
}
public static Val Surf_34_cast(Val self, Val kind_196) { if ((J.T(J.Get(self, N.cur, ref S[468])) && J.Eq(kind_196, (Val)("tide")))) { _ = J.M(self, N.pour, ref S[469], J.Get(J.Get(self, N.cur, ref S[470]), N.ch, ref S[471]), J.Get(J.Get(self, N.cur, ref S[472]), N.s, ref S[473]), true);
_ = M_fx.burst_22(J.Get(J.Get(J.Get(self, N.G, ref S[474]), N.player, ref S[475]), N.pos, ref S[476]), J.O(L15, 22d, 12577023d, 6d, 0.5d, 0.45d, 2d));
}
return default(Val);
}
public static Val Surf_34_gust(Val self) { if (J.T(J.Get(self, N.cur, ref S[477]))) { _ = J.Set(J.Get(self, N.cur, ref S[481]), N.v, ref S[482], Lib.Min(MAX_V_25, J.N(J.Add(J.Get(J.Get(self, N.cur, ref S[479]), N.v, ref S[480]), (Val)(9d)))));
_ = M_input.rumble_8(0.3d, 0.4d, 120d);
}
return default(Val);
}
public static Val Surf_34_fireAt(Val self) { return (Val)(false);
}
public static Val Surf_34_solidHit(Val self, Val pos_197) { Val r_198 = J.Get(self, N.cur, ref S[483]);
if (J.T(r_198)) { return (Val)(false);
}
if (((Lib.Hypot((J.Xn(pos_197, ref S[491]) - J.Xn(J.Get(self, N.cis, ref S[492]), ref S[493])), (J.Zn(pos_197, ref S[494]) - J.Zn(J.Get(self, N.cis, ref S[495]), ref S[496]))) < J.N(J.Get(CIS_33, N.R, ref S[497]))) && (Math.Abs((J.Yn(pos_197, ref S[501]) - J.Yn(J.Get(self, N.cis, ref S[502]), ref S[503]))) < 0.7d))) { return (Val)(true);
}
{ Arr t45 = J.It(J.Get(self, N.all, ref S[504])); for (int it45 = 0; it45 < t45.n; it45++) { Val ch_199 = t45.a[it45];
{ Val n_200 = J.M(self, N.nearest, ref S[505], ch_199, pos_197, 0.5d);
if ((((J.T(n_200) && (J.N(J.Get(n_200, N.d, ref S[507])) < W_19)) && !J.T(J.M(self, N.gapAt, ref S[508], ch_199, J.Get(n_200, N.s, ref S[509])))) && (J.Yn(pos_197, ref S[514]) > (J.Yn(J.At(J.Get(ch_199, N.p, ref S[515]), Lib.Round((J.N(J.Get(n_200, N.s, ref S[516])) / STEP_18))), ref S[517]) - 0.4d)))) { return (Val)(true);
}
} } }
return (Val)(false);
}
public static Val Surf_34_interact(Val self) { return Val.Null;
}
public static Val Surf_34_targets(Val self, Val consider_201, Val wantFire_202, Val wantWater_203) { if (((!J.T(wantWater_203) || !J.Eq(J.Get(J.Get(self, N.G, ref S[518]), N.level, ref S[519]), (Val)("mist"))) || J.T(J.Get(self, N.cur, ref S[520])))) { return default(Val);
}
Val p_204 = J.Get(J.Get(J.Get(self, N.G, ref S[521]), N.player, ref S[522]), N.pos, ref S[523]);
if (J.Eq(J.Get(self, N.stage, ref S[524]), (Val)(0d))) { _ = J.C(consider_201, J.M(J.M(J.M(v_16, N.copy, ref S[525], J.Get(self, N.cis, ref S[526])), N.setY, ref S[527], (J.Yn(J.Get(self, N.cis, ref S[528]), ref S[529]) + 0.5d)), N.clone, ref S[530]), 0.5d);
}
if (J.T(J.Get(J.Get(self, N.up, ref S[531]), N.ever, ref S[532]))) { return default(Val);
}
Val n_205 = J.M(self, N.nearest, ref S[533], J.Get(self, N.up, ref S[534]), p_204, 4d);
if ((J.T(n_205) && (J.N(J.Get(n_205, N.d, ref S[536])) < 16d))) { double s_206 = Lib.Min((J.Gn(J.Get(self, N.up, ref S[537]), N.len, ref S[538]) - 1d), J.N(J.Add(J.Get(n_205, N.s, ref S[539]), (Val)(((J.N(J.Get(n_205, N.d, ref S[541])) < 3d) ? 6d : 1d)))));
if (!J.T(J.M(self, N.wetAt, ref S[542], J.Get(self, N.up, ref S[543]), s_206))) { _ = J.C(consider_201, J.M(self, N.pt, ref S[544], J.Get(self, N.up, ref S[545]), s_206), 0.15d);
}
}
return default(Val);
}
public static Val Surf_34_get_riding(Val self) { return (Val)(!!J.T(J.Get(self, N.cur, ref S[546])));
}
public static Val Surf_34_ride(Val self, Val ch_207, Val s_208, Val lat_209, Val sp_210) { Val G_211 = J.Get(self, N.G, ref S[547]);
_ = J.Set(self, N.cur, ref S[548], J.O(L16, ch_207, s_208, lat_209, sp_210));
_ = J.Set(self, N.hop, ref S[549], Val.Null);
_ = J.Set(G_211, N.hang, ref S[550], self);
_ = J.Set(self, N.last, ref S[551], Val.Null);
_ = M_audio.sfx_20((Val)("splash"), 1d);
_ = M_input.rumble_8(0.3d, 0.3d, 120d);
return default(Val);
}
public static Val Surf_34_off(Val self) { Val G_212 = J.Get(self, N.G, ref S[552]);
_ = J.Set(self, N.cur, ref S[553], Val.Null);
if (J.Eq(J.Get(G_212, N.hang, ref S[554]), self)) { _ = J.Set(G_212, N.hang, ref S[555], Val.Null);
}
_ = J.Set(self, N.cool, ref S[556], 0.25d);
_ = J.M(J.Get(J.Get(J.Get(G_212, N.player, ref S[557]), N.model, ref S[558]), N.rotation, ref S[559]), N.set, ref S[560], 0d, 0d, 0d);
return default(Val);
}
public static Val Surf_34_fly(Val self, Val vy_213, Val p42_1) { Val k_214 = J.Def(p42_1) ? p42_1 : (Val)(1d);
Val G_215 = J.Get(self, N.G, ref S[561]);
Val pl_216 = J.Get(G_215, N.player, ref S[562]);
Val r_217 = J.Get(self, N.cur, ref S[563]);
Val d_218 = J.M(self, N.dir, ref S[564], J.Get(r_217, N.ch, ref S[565]), J.Get(r_217, N.s, ref S[566]));
_ = J.M(self, N.off, ref S[567]);
_ = J.M(J.Get(pl_216, N.vel, ref S[568]), N.set, ref S[569], ((J.Xn(d_218, ref S[570]) * J.N(J.Get(r_217, N.v, ref S[571]))) * J.N(k_214)), Lib.Max(J.N(vy_213), J.N(J.Add(vy_213, (Val)(((J.Yn(d_218, ref S[572]) * J.N(J.Get(r_217, N.v, ref S[573]))) * 0.6d))))), ((J.Zn(d_218, ref S[574]) * J.N(J.Get(r_217, N.v, ref S[575]))) * J.N(k_214)));
_ = J.Set(self, N.hop, ref S[578], J.O(L17, J.Get(r_217, N.ch, ref S[576]), (J.N(J.Get(r_217, N.v, ref S[577])) * J.N(k_214))));
_ = Lib.Object_assign(pl_216, J.O(L18, false, Val.Null, true, 0d, false, 0d, false, false, 0.05d, 0d, 0d, false, (J.N(J.Get(r_217, N.v, ref S[579])) * J.N(k_214))));
_ = M_audio.sfx_20((Val)("jump"), 1d);
return default(Val);
}
public static Val Surf_34_swing(Val self, Val dt_219, Val input_220, Val cam_221) { Val G_222 = J.Get(self, N.G, ref S[580]);
Val pl_223 = J.Get(G_222, N.player, ref S[581]);
Val r_224 = J.Get(self, N.cur, ref S[582]);
Val none_225 = (Val)J.O0().Spread(input_220).Put(N.pressed, (Val)J.O0());
if (((!J.T(r_224) || !J.Eq(J.Get(G_222, N.level, ref S[583]), (Val)("mist"))) || (J.T(J.Get(self, N.last, ref S[584])) && (J.N(J.M(J.Get(pl_223, N.pos, ref S[588]), N.distanceTo, ref S[589], J.Get(self, N.last, ref S[590]))) > 4d)))) { if (J.T(r_224)) { _ = J.M(self, N.off, ref S[591]);
} else { _ = J.Set(G_222, N.hang, ref S[592], Val.Null);
}
_ = J.M(pl_223, N.update, ref S[593], dt_219, input_220, J.Get(cam_221, N.yaw, ref S[594]), G_222);
return default(Val);
}
if (J.T(J.Get(J.Get(input_220, N.pressed, ref S[595]), N.jump, ref S[596]))) { _ = J.M(self, N.fly, ref S[597], HOP_26);
_ = J.M(pl_223, N.play, ref S[598], "Jump_Start", 0.05d, true, 1.6d);
_ = J.M(pl_223, N.update, ref S[599], dt_219, none_225, J.Get(cam_221, N.yaw, ref S[600]), G_222);
return default(Val);
}
if (J.T(J.Get(J.Get(input_220, N.pressed, ref S[601]), N.dodge, ref S[602]))) { Val d_233 = J.M(self, N.dir, ref S[603], J.Get(r_224, N.ch, ref S[604]), J.Get(r_224, N.s, ref S[605]));
double k_234 = (J.T(out double t46, Lib.Sign(J.Gn(input_220, N.moveX, ref S[606]))) ? t46 : 1d);
_ = J.M(self, N.fly, ref S[607], 5d, 0.4d);
_ = J.Set(J.Tmp(out Val t47, J.Get(pl_223, N.vel, ref S[608])), N.x, ref S[611], (J.Xn(t47, ref S[609]) - ((J.Zn(d_233, ref S[610]) * k_234) * 9d)));
_ = J.Set(J.Tmp(out Val t48, J.Get(pl_223, N.vel, ref S[612])), N.z, ref S[615], (J.Zn(t48, ref S[613]) + ((J.Xn(d_233, ref S[614]) * k_234) * 9d)));
_ = J.Set(self, N.hop, ref S[616], Val.Null);
_ = J.M(pl_223, N.update, ref S[617], dt_219, none_225, J.Get(cam_221, N.yaw, ref S[618]), G_222);
return default(Val);
}
Val d_226 = J.M(J.M(self, N.dir, ref S[619], J.Get(r_224, N.ch, ref S[620]), J.Get(r_224, N.s, ref S[621]), v_16), N.clone, ref S[622]);
Val wet_227 = J.M(self, N.wetAt, ref S[623], J.Get(r_224, N.ch, ref S[624]), J.Add(J.Get(r_224, N.s, ref S[625]), (Val)(0.5d)));
bool big_228 = J.Eq(J.Get(r_224, N.ch, ref S[626]), J.Get(self, N.down, ref S[627]));
_ = J.Set(r_224, N.v, ref S[631], J.Add(J.Get(r_224, N.v, ref S[628]), (Val)((J.T(wet_227) ? ((((BASE_V_24 + (big_228 ? 5d : 0d)) - J.N(J.Get(r_224, N.v, ref S[629]))) * Lib.Min(1d, (J.N(dt_219) * 0.9d))) - ((J.Yn(d_226, ref S[630]) * (big_228 ? 34d : 6d)) * J.N(dt_219))) : ((-14d) * J.N(dt_219))))));
_ = J.Set(r_224, N.v, ref S[633], Lib.Min(MAX_V_25, Lib.Max((big_228 ? 14d : 0d), J.N(J.Get(r_224, N.v, ref S[632])))));
_ = J.Set(r_224, N.lat, ref S[637], J.Add(J.Get(r_224, N.lat, ref S[634]), (Val)((((Lib.Max((-1d), Lib.Min(1d, J.Gn(input_220, N.moveX, ref S[635]))) * (W_19 - 0.55d)) - J.N(J.Get(r_224, N.lat, ref S[636]))) * Lib.Min(1d, (J.N(dt_219) * 6d))))));
Val s0_229 = J.Get(r_224, N.s, ref S[638]);
_ = J.Set(r_224, N.s, ref S[641], J.Add(J.Get(r_224, N.s, ref S[639]), (Val)((J.N(J.Get(r_224, N.v, ref S[640])) * J.N(dt_219)))));
if ((!J.T(wet_227) && (J.N(J.Get(r_224, N.v, ref S[643])) < 2d))) { _ = J.M(self, N.off, ref S[644]);
_ = J.M(J.Get(pl_223, N.vel, ref S[645]), N.set, ref S[646], 0d, 0d, 0d);
_ = J.M(pl_223, N.update, ref S[647], dt_219, none_225, J.Get(cam_221, N.yaw, ref S[648]), G_222);
return default(Val);
}
{ Arr t49 = J.It(J.Get(self, N.thorns, ref S[649])); for (int it49 = 0; it49 < t49.n; it49++) { Val th_235 = t49.a[it49];
{ if ((((J.Eq(J.Get(r_224, N.ch, ref S[650]), J.Get(self, N.up, ref S[651])) && (J.N(s0_229) < (J.N(J.Get(th_235, N.s, ref S[653])) - 1.2d))) && (J.N(J.Get(r_224, N.s, ref S[656])) >= (J.N(J.Get(th_235, N.s, ref S[657])) - 1.2d))) && J.T(J.M(J.Get(th_235, N.bs, ref S[658]), N.some, ref S[659], J.F1((_44, b_236) => (Val)(J.Eq(J.Get(b_236, N.state, ref S[660]), (Val)(0d)))))))) { _ = J.Set(r_224, N.s, ref S[662], (J.N(J.Get(th_235, N.s, ref S[661])) - 2.2d));
Val e_237 = J.M(self, N.pt, ref S[663], J.Get(r_224, N.ch, ref S[664]), J.Add(J.Get(r_224, N.s, ref S[665]), (Val)(3d)));
_ = J.M(self, N.off, ref S[666]);
_ = J.Set(J.Tmp(out Val t50, J.M(J.Get(pl_223, N.pos, ref S[667]), N.copy, ref S[668], J.M(self, N.pt, ref S[669], J.Get(r_224, N.ch, ref S[670]), J.Get(r_224, N.s, ref S[671])))), N.y, ref S[673], (J.Yn(t50, ref S[672]) + 0.2d));
_ = J.M(pl_223, N.hurt, ref S[674], e_237, G_222);
_ = J.M(pl_223, N.update, ref S[675], dt_219, none_225, J.Get(cam_221, N.yaw, ref S[676]), G_222);
_ = J.M(G_222, N.hintOnce, ref S[677], "surf-thorn", "Fire reaches further than you do. Try burning the thorns before you get there.", 5d);
return default(Val);
}
} } }
Val gp_230 = J.M(self, N.gapAt, ref S[678], J.Get(r_224, N.ch, ref S[679]), J.Get(r_224, N.s, ref S[680]));
if (J.T(gp_230)) { _ = J.M(self, N.fly, ref S[681], 3d);
_ = J.M(pl_223, N.update, ref S[682], dt_219, none_225, J.Get(cam_221, N.yaw, ref S[683]), G_222);
return default(Val);
}
if ((J.N(J.Get(r_224, N.s, ref S[687])) >= (J.Gn(J.Get(r_224, N.ch, ref S[688]), N.len, ref S[689]) - 1d))) { _ = J.Set(r_224, N.s, ref S[692], (J.Gn(J.Get(r_224, N.ch, ref S[690]), N.len, ref S[691]) - 1d));
if (big_228) { _ = J.Set(r_224, N.v, ref S[694], Lib.Max(26d, J.N(J.Get(r_224, N.v, ref S[693]))));
_ = J.M(self, N.fly, ref S[695], 17d, 0.72d);
_ = J.Set(pl_223, N.flingV, ref S[696], 0d);
_ = J.Set(self, N.hop, ref S[697], Val.Null);
_ = M_audio.sfx_20((Val)("fanfare"), 1d);
_ = M_input.rumble_8(0.8d, 0.8d, 300d);
_ = J.M(G_222, N.shake, ref S[698], 0.3d);
if (J.Eq(J.Get(self, N.stage, ref S[699]), (Val)(1d))) { _ = J.M(self, N.wake, ref S[700]);
}
} else { _ = J.M(self, N.fly, ref S[701], 7d, 0.3d);
double x_238 = (J.Xn(J.Get(self, N.cis, ref S[702]), ref S[703]) - J.Xn(J.Get(pl_223, N.pos, ref S[704]), ref S[705]));
double z_239 = (J.Zn(J.Get(self, N.cis, ref S[706]), ref S[707]) - J.Zn(J.Get(pl_223, N.pos, ref S[708]), ref S[709]));
double h_240 = (J.T(out double t51, Lib.Hypot(x_238, z_239)) ? t51 : 1d);
_ = J.Set(J.Get(pl_223, N.vel, ref S[711]), N.x, ref S[712], ((x_238 / h_240) * 8d));
_ = J.Set(J.Get(pl_223, N.vel, ref S[714]), N.z, ref S[715], ((z_239 / h_240) * 8d));
_ = J.Set(pl_223, N.flingV, ref S[716], 0d);
_ = J.Set(self, N.hop, ref S[717], Val.Null);
}
_ = J.M(pl_223, N.update, ref S[718], dt_219, none_225, J.Get(cam_221, N.yaw, ref S[719]), G_222);
return default(Val);
}
Val q_231 = J.M(self, N.pt, ref S[720], J.Get(r_224, N.ch, ref S[721]), J.Get(r_224, N.s, ref S[722]));
double h_232 = Lib.Hypot(J.Xn(d_226, ref S[723]), J.Zn(d_226, ref S[724]));
_ = J.M(J.Get(pl_223, N.pos, ref S[725]), N.set, ref S[726], (J.Xn(q_231, ref S[727]) - ((J.Zn(d_226, ref S[728]) / h_232) * J.N(J.Get(r_224, N.lat, ref S[729])))), (J.Yn(q_231, ref S[730]) + 0.3d), (J.Zn(q_231, ref S[731]) + ((J.Xn(d_226, ref S[732]) / h_232) * J.N(J.Get(r_224, N.lat, ref S[733])))));
_ = J.M(J.Get(pl_223, N.vel, ref S[734]), N.set, ref S[735], (J.Xn(d_226, ref S[736]) * J.N(J.Get(r_224, N.v, ref S[737]))), (J.Yn(d_226, ref S[738]) * J.N(J.Get(r_224, N.v, ref S[739]))), (J.Zn(d_226, ref S[740]) * J.N(J.Get(r_224, N.v, ref S[741]))));
_ = J.Set(self, N.last, ref S[744], J.M(J.Get(pl_223, N.pos, ref S[742]), N.clone, ref S[743]));
_ = J.Set(pl_223, N.yaw, ref S[747], Lib.Atan2(J.Xn(d_226, ref S[745]), J.Zn(d_226, ref S[746])));
if ((Math.Abs((J.T(out double t55, J.Gn(input_220, N.lookX, ref S[749])) ? t55 : 0d)) < 0.2d)) { double a_241 = ((J.Gn(pl_223, N.yaw, ref S[750]) - Math.PI) - J.Gn(cam_221, N.yaw, ref S[751]));
_ = (a_241 = Lib.Atan2(Lib.Sin(a_241), Lib.Cos(a_241)));
_ = J.Set(cam_221, N.yaw, ref S[753], (J.Gn(cam_221, N.yaw, ref S[752]) + (a_241 * Lib.Min(1d, (J.N(dt_219) * 3.2d)))));
}
{ Arr t56 = J.It(J.Get(G_222, N.gloomlings, ref S[754])); for (int it56 = 0; it56 < t56.n; it56++) { Val g_242 = t56.a[it56];
{ if (((!J.T(J.Get(g_242, N.dead, ref S[755])) && (Math.Abs((J.Yn(J.Get(g_242, N.pos, ref S[760]), ref S[761]) - J.Yn(J.Get(pl_223, N.pos, ref S[762]), ref S[763]))) < 2d)) && (Lib.Hypot((J.Xn(J.Get(g_242, N.pos, ref S[772]), ref S[773]) - J.Xn(J.Get(pl_223, N.pos, ref S[774]), ref S[775])), (J.Zn(J.Get(g_242, N.pos, ref S[776]), ref S[777]) - J.Zn(J.Get(pl_223, N.pos, ref S[778]), ref S[779]))) < 2d))) { _ = J.M(g_242, N.damage, ref S[780], 2d, J.Get(pl_223, N.pos, ref S[781]), G_222, 12d, true);
}
} } }
{ double i_243 = 0d;
for (; (i_243 < 3d); i_243++) { { if ((Lib.Random() < (J.N(dt_219) * 40d))) { double k_244 = ((Lib.Random() - 0.5d) * 2d);
_ = M_fx.spawn_19(J.M(v_16, N.set, ref S[782], (J.Xn(J.Get(pl_223, N.pos, ref S[783]), ref S[784]) - (J.Zn(d_226, ref S[785]) * k_244)), (J.Yn(J.Get(pl_223, N.pos, ref S[786]), ref S[787]) + 0.1d), (J.Zn(J.Get(pl_223, N.pos, ref S[788]), ref S[789]) + (J.Xn(d_226, ref S[790]) * k_244))), J.O(L19, (((-J.Xn(d_226, ref S[791])) * 5d) + ((Lib.Random() - 0.5d) * 3d)), (2d + (Lib.Random() * 3d)), (((-J.Zn(d_226, ref S[792])) * 5d) + ((Lib.Random() - 0.5d) * 3d))), J.O(L20, ((Lib.Random() < 0.5d) ? 16777215d : 10476799d), 0.5d, 0.4d, 12d));
}
} } }
_ = J.M(pl_223, N.hangPose, ref S[793], dt_219, G_222, (0.12d - (J.Yn(d_226, ref S[794]) * 0.5d)), ((-J.Gn(input_220, N.moveX, ref S[795])) * 0.35d));
_ = J.Set(pl_223, N.coyote, ref S[796], 0d);
return default(Val);
}
public static Val Surf_34_burstOut(Val self) { Val G_245 = J.Get(self, N.G, ref S[797]);
if (!J.Eq(J.Get(self, N.stage, ref S[798]), (Val)(0d))) { return default(Val);
}
_ = J.Set(self, N.stage, ref S[799], 1d);
_ = J.Set(self, N.burstT, ref S[800], 0d);
_ = J.Set(J.Get(self, N.glow, ref S[802]), N.visible, ref S[803], false);
_ = J.Set(J.Get(self, N.down, ref S[807]), N.wet, ref S[808], J.O(L14, (-5d), (J.Gn(J.Get(self, N.down, ref S[805]), N.len, ref S[806]) + 2d), 2d, 99d));
_ = M_audio.sfx_20((Val)("heart"), 1d);
_ = M_audio.sfx_20((Val)("tide"), 1d);
_ = M_input.rumble_8(1d, 1d, 600d);
_ = J.M(G_245, N.shake, ref S[809], 0.6d);
_ = M_fx.burst_22(J.M(J.M(v_16, N.copy, ref S[810], J.Get(self, N.cis, ref S[811])), N.setY, ref S[812], (J.Yn(J.Get(self, N.cis, ref S[813]), ref S[814]) + 1d)), J.O(L21, 140d, 10476799d, 14d, 1.4d, 0.8d, 8d, 16d));
_ = J.M(J.Get(G_245, N.ui, ref S[815]), N.banner, ref S[816], "it remembers", "The last water", "Ride it down");
_ = J.M(J.Get(G_245, N.ui, ref S[817]), N.objective, ref S[818], "Ride the last water down to the lake", 12d);
return default(Val);
}
public static Val Surf_34_wake(Val self) { Val G_246 = J.Get(self, N.G, ref S[819]);
Val h_247 = J.Get(G_246, N.heart2, ref S[820]);
Val S_248 = J.Get(G_246, N.state, ref S[821]);
if (!J.Eq(J.Get(self, N.stage, ref S[822]), (Val)(1d))) { return default(Val);
}
_ = J.Set(self, N.stage, ref S[823], 2d);
_ = J.Set(self, N.w, ref S[824], 0d);
_ = J.Set(h_247, N.awake, ref S[825], true);
_ = J.Set(S_248, N.springs, ref S[826], J.A(1d, 1d, 1d));
_ = J.M(h_247, N.setProgress, ref S[827], 3d);
_ = J.Set(S_248, N.heart2, ref S[828], true);
_ = J.Set(M_world.LAKE_86, N.level, ref S[830], Lib.Max(J.N(J.Get(M_world.LAKE_86, N.level, ref S[829])), (-8.6d)));
_ = J.Set(J.Get(self, N.up, ref S[835]), N.ever, ref S[836], J.Set(J.Get(self, N.down, ref S[833]), N.ever, ref S[834], true));
{ Arr t61 = J.It(J.Get(self, N.lands, ref S[837])); for (int it61 = 0; it61 < t61.n; it61++) { Val l_249 = t61.a[it61];
{ _ = J.M(self, N.reach, ref S[838], l_249, true);
} } }
_ = J.Set(self, N.glide, ref S[841], J.A(J.Get(G_246, N.glideMul, ref S[839]), J.Get(G_246, N.glideSpeedMul, ref S[840])));
_ = J.Set(G_246, N.glideMul, ref S[843], Lib.Min(0.6d, J.N((J.T(out Val t62, J.Get(G_246, N.glideMul, ref S[842])) ? t62 : (Val)(1d)))));
_ = M_audio.sfx_20((Val)("heart"), 1d);
_ = J.M(J.Get(G_246, N.ui, ref S[844]), N.flash, ref S[845], 0.6d, "#dff6ff");
_ = M_fx.burst_22(J.M(J.M(v_16, N.copy, ref S[846], J.Get(h_247, N.pos, ref S[847])), N.setY, ref S[848], (J.Yn(J.Get(h_247, N.pos, ref S[849]), ref S[850]) + 5d)), J.O(L22, 140d, 10476799d, 16d, 1.8d, 0.8d));
_ = J.M(G_246, N.save, ref S[851]);
return default(Val);
}
public static Val Surf_34_reach(Val self, Val l_250, Val quiet_251) { if (J.T(J.Get(l_250, N.on, ref S[852]))) { return default(Val);
}
_ = J.Set(l_250, N.on, ref S[853], true);
_ = J.M(J.Get(l_250, N.spring, ref S[854]), N.wake, ref S[855], J.Get(self, N.G, ref S[856]), true);
_ = J.SetK(J.Get(J.Get(self, N.S, ref S[860]), N.l, ref S[861]), J.Get(l_250, N.i, ref S[859]), 1d);
if (J.T(quiet_251)) { return default(Val);
}
_ = M_audio.sfx_20((Val)("brazier"), 1d);
_ = M_input.rumble_8(0.5d, 0.5d, 200d);
_ = M_fx.burst_22(J.Get(J.Get(l_250, N.spring, ref S[862]), N.top, ref S[863]), J.O(L21, 60d, 9425151d, 9d, 1.2d, 0.5d, 5d, 14d));
_ = J.M(J.Get(J.Get(self, N.G, ref S[864]), N.ui, ref S[865]), N.hint, ref S[866], "A geyser breaks out below. It will bring you back up here.", 5d);
_ = J.M(J.Get(self, N.G, ref S[867]), N.save, ref S[868]);
return default(Val);
}
public static Val Surf_34_update(Val self, Val dt_252) { Val G_253 = J.Get(self, N.G, ref S[869]);
if (!J.Eq(J.Get(G_253, N.level, ref S[870]), (Val)("mist"))) { if (J.T(J.Get(self, N.cur, ref S[871]))) { _ = J.M(self, N.off, ref S[872]);
}
return default(Val);
}
Val pl_254 = J.Get(G_253, N.player, ref S[873]);
Val p_255 = J.Get(pl_254, N.pos, ref S[874]);
_ = J.Set(self, N.t, ref S[876], J.Add(J.Get(self, N.t, ref S[875]), dt_252));
_ = J.Set(self, N.cool, ref S[878], Lib.Max(0d, ((J.T(out double t64, J.Gn(self, N.cool, ref S[877])) ? t64 : 0d) - J.N(dt_252))));
if (((J.Eq(J.Get(self, N.stage, ref S[879]), (Val)(0d)) && J.T(J.Get(J.Get(G_253, N.state, ref S[880]), N.heart2, ref S[881]))) && !J.T(J.Get(G_253, N.cut, ref S[882])))) { _ = J.M(self, N.settle, ref S[883]);
}
{ Arr t65 = J.It(J.Get(self, N.all, ref S[884])); for (int it65 = 0; it65 < t65.n; it65++) { Val ch_256 = t65.a[it65];
{ Val w_257 = J.Get(ch_256, N.wet, ref S[885]);
if ((J.T(w_257) && !J.T(J.Get(ch_256, N.ever, ref S[886])))) { _ = J.Set(w_257, N.head, ref S[889], Lib.Min(J.N(J.Get(w_257, N.b, ref S[887])), J.N(J.Add(J.Get(w_257, N.head, ref S[888]), (Val)((HEAD_23 * J.N(dt_252)))))));
_ = J.Set(w_257, N.t, ref S[891], (J.N(J.Get(w_257, N.t, ref S[890])) - J.N(dt_252)));
if ((J.N(J.Get(w_257, N.t, ref S[893])) <= 0d)) { _ = J.Set(ch_256, N.wet, ref S[894], Val.Null);
} else if (((J.N(J.Get(w_257, N.head, ref S[897])) < (J.N(J.Get(w_257, N.b, ref S[898])) - 0.5d)) && (Lib.Random() < (J.N(dt_252) * 60d)))) { Val q_260 = J.M(self, N.pt, ref S[899], ch_256, J.Get(w_257, N.head, ref S[900]));
_ = M_fx.spawn_19(J.M(v_16, N.set, ref S[901], (J.Xn(q_260, ref S[902]) + ((Lib.Random() - 0.5d) * 2d)), (J.Yn(q_260, ref S[903]) + 0.6d), (J.Zn(q_260, ref S[904]) + ((Lib.Random() - 0.5d) * 2d))), J.O(L19, 0d, (4d + (Lib.Random() * 3d)), 0d), J.O(L20, 15268095d, 0.5d, 0.6d, 14d));
}

}
Val u_258 = J.Get(J.Get(ch_256, N.mat, ref S[905]), N.uniforms, ref S[906]);
Val on_259 = (J.T(out Val t66, J.Get(ch_256, N.ever, ref S[907])) ? t66 : J.Get(ch_256, N.wet, ref S[908]));
_ = J.Set(J.Get(ch_256, N.water, ref S[910]), N.visible, ref S[911], !!J.T(on_259));
if (J.T(on_259)) { _ = J.Set(J.Get(u_258, N.uA, ref S[916]), N.value, ref S[917], (J.T(J.Get(ch_256, N.ever, ref S[913])) ? (Val)((-9d)) : J.Get(J.Get(ch_256, N.wet, ref S[914]), N.a, ref S[915])));
_ = J.Set(J.Get(u_258, N.uB, ref S[924]), N.value, ref S[925], (J.T(J.Get(ch_256, N.ever, ref S[919])) ? 10000d : Lib.Min(J.N(J.Get(J.Get(ch_256, N.wet, ref S[920]), N.head, ref S[921])), J.N(J.Get(J.Get(ch_256, N.wet, ref S[922]), N.b, ref S[923])))));
_ = J.Set(J.Get(u_258, N.uK, ref S[930]), N.value, ref S[931], (J.T(J.Get(ch_256, N.ever, ref S[927])) ? 1d : Lib.Min(1d, (J.N(J.Get(J.Get(ch_256, N.wet, ref S[928]), N.t, ref S[929])) / 1.5d))));
}
} } }
if ((((((!J.T(J.Get(self, N.cur, ref S[932])) && (J.Gn(self, N.cool, ref S[934]) <= 0d)) && !J.T(J.Get(G_253, N.hang, ref S[935]))) && !J.T((J.NN(out Val t71, J.Get(G_253, N.ray, ref S[936])) ? J.Get(t71, N.riding, ref S[937]) : default(Val)))) && !J.T(J.Get(pl_254, N.frozen, ref S[938]))) && !J.T(J.Get(pl_254, N.pound, ref S[939])))) { { Arr t72 = J.It(J.Get(self, N.all, ref S[940])); for (int it72 = 0; it72 < t72.n; it72++) { Val ch_261 = t72.a[it72];
{ Val n_262 = J.M(self, N.nearest, ref S[941], ch_261, p_255, 1.3d);
if (((((((!J.T(n_262) || (J.N(J.Get(n_262, N.d, ref S[943])) > (W_19 + 0.1d))) || J.T(J.M(self, N.gapAt, ref S[944], ch_261, J.Get(n_262, N.s, ref S[945])))) || (J.N(J.Get(n_262, N.s, ref S[948])) > (J.Gn(ch_261, N.len, ref S[949]) - 4d))) || !J.T(J.M(self, N.wetAt, ref S[950], ch_261, J.Get(n_262, N.s, ref S[951])))) || ((J.T(J.Get(ch_261, N.ever, ref S[952])) && J.Eq(J.Get(self, N.up, ref S[953]), ch_261)) && (J.N(J.Get(n_262, N.s, ref S[955])) < 0d))) || (J.Yn(J.Get(pl_254, N.vel, ref S[958]), ref S[959]) > 2d))) { continue;
}
Val d_263 = J.M(self, N.dir, ref S[960], ch_261, J.Get(n_262, N.s, ref S[961]));
Val q_264 = J.M(self, N.pt, ref S[962], ch_261, J.Get(n_262, N.s, ref S[963]));
double h_265 = Lib.Hypot(J.Xn(d_263, ref S[964]), J.Zn(d_263, ref S[965]));
double lat_266 = ((((J.Zn(p_255, ref S[966]) - J.Zn(q_264, ref S[967])) * J.Xn(d_263, ref S[968])) - ((J.Xn(p_255, ref S[969]) - J.Xn(q_264, ref S[970])) * J.Zn(d_263, ref S[971]))) / h_265);
if ((J.Yn(p_255, ref S[974]) > (J.Yn(q_264, ref S[975]) + 1.1d))) { continue;
}
double along_267 = ((J.Xn(J.Get(pl_254, N.vel, ref S[976]), ref S[977]) * J.Xn(d_263, ref S[978])) + (J.Zn(J.Get(pl_254, N.vel, ref S[979]), ref S[980]) * J.Zn(d_263, ref S[981])));
_ = J.M(self, N.ride, ref S[982], ch_261, J.Get(n_262, N.s, ref S[983]), lat_266, Lib.Max(9d, along_267));
_ = J.Set(pl_254, N.grounded, ref S[984], false);
break;
} } }
}
if (J.T(J.Get(self, N.hop, ref S[985]))) { Val h_268 = J.Get(self, N.hop, ref S[986]);
Val n_269 = (J.T(out Val t73, (Val)((((!J.T(J.Get(pl_254, N.grounded, ref S[987])) && !J.T(J.Get(self, N.cur, ref S[988]))) && !J.T(J.Get(pl_254, N.gliding, ref S[989]))) && !(J.Gn(pl_254, N.dodgeT, ref S[991]) > 0d)))) ? J.M(self, N.nearest, ref S[992], J.Get(h_268, N.ch, ref S[993]), p_255, 12d) : t73);
if ((!J.T(n_269) || (J.N(J.Get(n_269, N.d, ref S[995])) > 6d))) { _ = J.Set(self, N.hop, ref S[996], Val.Null);
} else { Val d_270 = J.M(self, N.dir, ref S[997], J.Get(h_268, N.ch, ref S[998]), J.Add(J.Get(n_269, N.s, ref S[999]), (Val)(1d)));
Val q_271 = J.M(self, N.pt, ref S[1000], J.Get(h_268, N.ch, ref S[1001]), J.Get(n_269, N.s, ref S[1002]));
double hh_272 = Lib.Hypot(J.Xn(d_270, ref S[1003]), J.Zn(d_270, ref S[1004]));
double off_273 = ((((J.Zn(p_255, ref S[1005]) - J.Zn(q_271, ref S[1006])) * J.Xn(d_270, ref S[1007])) - ((J.Xn(p_255, ref S[1008]) - J.Xn(q_271, ref S[1009])) * J.Zn(d_270, ref S[1010]))) / hh_272);
double side_274 = ((-off_273) * 4d);
_ = J.Set(J.Get(pl_254, N.vel, ref S[1015]), N.x, ref S[1016], (((J.Xn(d_270, ref S[1012]) / hh_272) * J.N(J.Get(h_268, N.v, ref S[1013]))) - ((J.Zn(d_270, ref S[1014]) / hh_272) * side_274)));
_ = J.Set(J.Get(pl_254, N.vel, ref S[1021]), N.z, ref S[1022], (((J.Zn(d_270, ref S[1018]) / hh_272) * J.N(J.Get(h_268, N.v, ref S[1019]))) + ((J.Xn(d_270, ref S[1020]) / hh_272) * side_274)));
_ = J.Set(pl_254, N.yaw, ref S[1025], Lib.Atan2(J.Xn(d_270, ref S[1023]), J.Zn(d_270, ref S[1024])));
}
}
{ Arr t77 = J.It(J.Get(self, N.lands, ref S[1026])); for (int it77 = 0; it77 < t77.n; it77++) { Val l_275 = t77.a[it77];
{ _ = J.M(J.Get(l_275, N.spring, ref S[1027]), N.update, ref S[1028], dt_252, G_253);
if (((!J.T(J.Get(l_275, N.on, ref S[1029])) && (Lib.Hypot((J.Xn(p_255, ref S[1036]) - J.Xn(J.Get(l_275, N.p, ref S[1037]), ref S[1038])), (J.Zn(p_255, ref S[1039]) - J.Zn(J.Get(l_275, N.p, ref S[1040]), ref S[1041]))) < 6.5d)) && (Math.Abs((J.Yn(p_255, ref S[1045]) - J.Yn(J.Get(l_275, N.p, ref S[1046]), ref S[1047]))) < 3d))) { _ = J.M(self, N.reach, ref S[1048], l_275);
}
if (!J.T(J.Get(l_275, N.on, ref S[1049]))) { continue;
}
_ = J.Set(l_275, N.k, ref S[1051], Lib.Min(1d, J.N(J.Add(J.Get(l_275, N.k, ref S[1050]), (Val)((J.N(dt_252) * 0.8d))))));
_ = J.Set(J.Get(l_275, N.jet, ref S[1053]), N.visible, ref S[1054], true);
_ = J.M(J.Get(J.Get(l_275, N.jet, ref S[1055]), N.scale, ref S[1056]), N.set, ref S[1057], (1d + (Lib.Sin((J.N(J.Get(self, N.t, ref S[1058])) * 9d)) * 0.05d)), ((J.N(J.Get(l_275, N.h, ref S[1059])) * J.N(J.Get(l_275, N.k, ref S[1060]))) * (1d + (Lib.Sin(J.N(J.Add((Val)((J.N(J.Get(self, N.t, ref S[1061])) * 5d)), J.Get(l_275, N.i, ref S[1062])))) * 0.02d))), 1d);
double far_276 = Lib.Hypot((J.Xn(p_255, ref S[1063]) - J.Xn(J.Get(l_275, N.@base, ref S[1064]), ref S[1065])), (J.Zn(p_255, ref S[1066]) - J.Zn(J.Get(l_275, N.@base, ref S[1067]), ref S[1068])));
if ((far_276 < 60d)) { { double i_277 = 0d;
for (; (i_277 < 2d); i_277++) { { if ((Lib.Random() < (J.N(dt_252) * 40d))) { _ = M_fx.spawn_19(J.M(v_16, N.set, ref S[1069], (J.Xn(J.Get(l_275, N.@base, ref S[1070]), ref S[1071]) + ((Lib.Random() - 0.5d) * 2d)), (J.Yn(J.Get(l_275, N.@base, ref S[1072]), ref S[1073]) + (Lib.Random() * J.N(J.Get(l_275, N.h, ref S[1074])))), (J.Zn(J.Get(l_275, N.@base, ref S[1075]), ref S[1076]) + ((Lib.Random() - 0.5d) * 2d))), J.O(L19, 0d, 9d, 0d), J.O(L23, 15268095d, 0.5d, 0.45d));
}
} } }
}
if ((((((far_276 < 2.2d) && (J.Yn(p_255, ref S[1080]) > (J.Yn(J.Get(l_275, N.@base, ref S[1081]), ref S[1082]) - 1d))) && (J.Yn(p_255, ref S[1088]) < (J.Yn(J.Get(l_275, N.@base, ref S[1089]), ref S[1090]) + (J.N(J.Get(l_275, N.h, ref S[1091])) * J.N(J.Get(l_275, N.k, ref S[1092])))))) && !J.T(J.Get(pl_254, N.pound, ref S[1093]))) && !J.T(J.Get(self, N.cur, ref S[1094])))) { _ = J.Set(pl_254, N.lift, ref S[1096], Lib.Max(J.N(J.Get(pl_254, N.lift, ref S[1095])), 17d));
if (J.T(J.Get(pl_254, N.grounded, ref S[1097]))) { _ = J.Set(J.Get(pl_254, N.vel, ref S[1099]), N.y, ref S[1100], 9d);
_ = J.Set(pl_254, N.grounded, ref S[1101], false);
_ = J.Set(pl_254, N.standingOn, ref S[1102], Val.Null);
_ = J.Set(pl_254, N.airT, ref S[1103], 0.13d);
_ = M_audio.sfx_20((Val)("splash"), 1d);
}
_ = J.Set(pl_254, N.launched, ref S[1104], true);
_ = J.Set(pl_254, N.airDodged, ref S[1105], false);
_ = J.Set(pl_254, N.airDodges, ref S[1106], 0d);
_ = J.Set(pl_254, N.gustJumped, ref S[1107], false);
}
} } }
_ = J.Set(J.Get(J.Get(self, N.pool, ref S[1113]), N.position, ref S[1114]), N.y, ref S[1115], ((J.Yn(J.Get(self, N.cis, ref S[1110]), ref S[1111]) + 0.42d) + (Lib.Sin((J.N(J.Get(self, N.t, ref S[1112])) * 1.4d)) * 0.03d)));
if (J.Eq(J.Get(self, N.stage, ref S[1116]), (Val)(1d))) { _ = J.Set(self, N.burstT, ref S[1118], J.Add(J.Get(self, N.burstT, ref S[1117]), dt_252));
if ((((J.N(J.Get(self, N.burstT, ref S[1120])) > 0.7d) && !J.T(J.Get(self, N.swept, ref S[1121]))) && !J.T(J.Get(self, N.cur, ref S[1122])))) { _ = J.Set(self, N.swept, ref S[1123], true);
if ((J.N(J.M(p_255, N.distanceTo, ref S[1127], J.Get(self, N.cis, ref S[1128]))) < J.N(J.Add(J.Get(CIS_33, N.R, ref S[1129]), (Val)(4d))))) { _ = J.Set(J.Tmp(out Val t81, J.M(p_255, N.copy, ref S[1130], J.M(self, N.pt, ref S[1131], J.Get(self, N.down, ref S[1132]), 1d))), N.y, ref S[1134], (J.Yn(t81, ref S[1133]) + 0.3d));
_ = J.M(self, N.ride, ref S[1135], J.Get(self, N.down, ref S[1136]), 1d, 0d, 14d);
}
}
if (((!J.T(J.Get(self, N.cur, ref S[1137])) && (J.N(J.Get(self, N.burstT, ref S[1139])) > 1.5d)) && (J.N(J.Get(J.Get(J.Get(self, N.down, ref S[1145]), N.wet, ref S[1146]), N.head, ref S[1147])) >= J.Gn(J.Get(self, N.down, ref S[1148]), N.len, ref S[1149])))) { _ = J.M(self, N.wake, ref S[1150]);
}
}
if (J.Eq(J.Get(self, N.stage, ref S[1151]), (Val)(2d))) { Val h_278 = J.Get(G_253, N.heart2, ref S[1152]);
_ = J.Set(M_world.LAKE_86, N.level, ref S[1155], Lib.Min(J.N(J.Get(M_world.LAKE_86, N.full, ref S[1153])), J.N(J.Add(J.Get(M_world.LAKE_86, N.level, ref S[1154]), (Val)((J.N(dt_252) * 2.6d))))));
if ((J.N(J.Get(self, N.w, ref S[1157])) < 1d)) { _ = J.Set(self, N.w, ref S[1159], Lib.Min(1d, J.N(J.Add(J.Get(self, N.w, ref S[1158]), (Val)((J.N(dt_252) / 7d))))));
_ = J.Set(h_278, N.wave, ref S[1161], (WAVE_22 * (1d - Math.Pow((1d - J.N(J.Get(self, N.w, ref S[1160]))), 2d))));
{ Arr t82 = J.It(J.Get(G_253, N.gloomlings, ref S[1162])); for (int it82 = 0; it82 < t82.n; it82++) { Val g_279 = t82.a[it82];
{ if ((((!J.T(J.Get(g_279, N.dead, ref S[1163])) && J.Eq(J.Get(g_279, N.isle, ref S[1164]), (Val)("mist"))) && !J.T(J.Get(g_279, N.chief, ref S[1165]))) && (J.Eq(J.Get(self, N.w, ref S[1166]), (Val)(1d)) || (J.N(J.M(J.Get(g_279, N.pos, ref S[1171]), N.distanceTo, ref S[1172], J.Get(h_278, N.pos, ref S[1173]))) < J.N(J.Get(h_278, N.wave, ref S[1174])))))) { _ = J.M(g_279, N.die, ref S[1175], G_253, true);
}
} } }
} else if (((J.T(J.Get(pl_254, N.grounded, ref S[1176])) && !J.T(J.Get(self, N.cur, ref S[1177]))) || (J.N(J.Set(self, N.w, ref S[1181], J.Add(J.Get(self, N.w, ref S[1180]), dt_252))) > 7d))) { _ = J.Set(self, N.stage, ref S[1182], 3d);
_ = J.Set(self, N.landT, ref S[1184], J.Get(self, N.t, ref S[1183]));
{ Val t83 = J.Get(self, N.glide, ref S[1185]);
J.Set(G_253, N.glideMul, ref S[1186], J.At(t83, 0d));
J.Set(G_253, N.glideSpeedMul, ref S[1187], J.At(t83, 1d));
}
_ = J.M(pl_254, N.oneShot, ref S[1188], "Cheer", 1.6d);
_ = M_audio.sfx_20((Val)("fanfare"), 1d);
_ = J.M(G_253, N.onMistmereAwake, ref S[1189]);
}

}
return default(Val);
}
public static Val waterMat_35() { Val m_280 = (Val)new Three.ShaderMaterial(J.O(L24, true, false, true, Three.DoubleSide, Three.UniformsUtils.merge(J.A(J.Get(Three.UniformsLib, N.fog, ref S[1190]), J.O(L25, J.O(L26, 0d), J.O(L26, 0d), J.O(L26, 1d)))), "varying vec2 vU;\n      #include <fog_pars_vertex>\n      void main(){ vU = uv; vec4 mvPosition = modelViewMatrix * vec4(position, 1.0); gl_Position = projectionMatrix * mvPosition;\n      #include <fog_vertex>\n      }", "uniform float uA, uB, uK, uTime; varying vec2 vU;\n      #include <fog_pars_fragment>\n      void main(){ if (vU.y < uA || vU.y > uB) discard;\n        float s = vU.y - uTime * 16.0, x = vU.x; float w = sin(s * 0.9 + sin(x * 5.0 + s * 0.35) * 1.6) * 0.5 + 0.5, l = smoothstep(0.86, 0.98, w);\n        float e = smoothstep(0.7, 1.0, abs(x)), f = smoothstep(5.0, 0.0, uB - vU.y);\n        vec3 c = mix(vec3(0.08, 0.42, 0.68), vec3(0.24, 0.72, 0.92), w * 0.6); c += (l * 0.45 + e * 0.5 + f * 0.9) * vec3(0.85, 0.95, 1.0);\n        gl_FragColor = vec4(c, (0.86 + f * 0.14) * uK);\n        #include <tonemapping_fragment>\n        #include <colorspace_fragment>\n        #include <fog_fragment>\n      }"));
_ = J.Set(J.Get(m_280, N.uniforms, ref S[1193]), N.uTime, ref S[1194], J.Get(M_shaders.U_3, N.uTime, ref S[1192]));
return m_280;
}
}
}
