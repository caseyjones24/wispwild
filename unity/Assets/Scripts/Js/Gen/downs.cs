// Written by unity/tools/translate from src/downs.js. Do not edit: change the browser game and run the tool again.
#pragma warning disable
using System;
using Unity.IL2CPP.CompilerServices;

namespace Wisp.Js {
[Il2CppSetOption(Option.NullChecks, false), Il2CppSetOption(Option.ArrayBoundsChecks, false)]
public static class M_downs {
static readonly Site[] S = new Site[1369];
static readonly Lit L0 = new Lit(N.R, N.speed, N.heart, N.title, N.names);
static readonly Lit L1 = new Lit(N.marl, N.perrin, N.sedge, N.voice, N.bram, N.wren, N.nell, N.agnes, N.linnet);
static readonly Lit L2 = new Lit(N.k, N.name, N.at);
static readonly Lit L3 = new Lit(N.k, N.name, N.open, N.at);
static readonly Lit L4 = new Lit(N.marl, N.perrin, N.sedge);
static readonly Lit L5 = new Lit(N.color);
static readonly Lit L6 = new Lit(N.x, N.z, N.r, N.top);
static readonly Lit L7 = new Lit(N.x, N.z, N.r, N.top, N.bottom, N.solid);
static readonly Lit L8 = new Lit(N.color, N.transparent, N.opacity, N.depthWrite, N.blending);
static readonly Lit L9 = new Lit(N.r, N.t);
static readonly Lit L10 = new Lit(N.x, N.y, N.z, N.s, N.on, N.t);
static readonly Lit L11 = new Lit(N.x, N.y, N.z);
static readonly Lit L12 = new Lit(N.color, N.life, N.size, N.drag);
static readonly Lit L13 = new Lit(N.color, N.side, N.emissive);
static readonly Lit L14 = new Lit(N.g, N.p, N.i, N.got);
static readonly Lit L15 = new Lit(N.run, N.u, N.p, N.got, N.k, N.on);
static readonly Lit L16 = new Lit(N.mode, N.p, N.yaw, N.t, N.hp, N.sp);
static readonly Lit L17 = new Lit(N.n, N.color, N.speed, N.life, N.size, N.up);
static readonly Lit L18 = new Lit(N.color, N.life, N.size);
static readonly Lit L19 = new Lit(N.n, N.color, N.speed, N.life, N.size);
static readonly Lit L20 = new Lit(N.html, N.act);
static readonly Lit L21 = new Lit(N.t, N.at, N.lv);
public static Val v_24;
public static Val v2_25;
public static double TAU_26;
public static Val eu_29;
public static Val RUNS_31;
public static Val WORDS_32;
public static Val KITES_33;
public static double MOLE_34;
public static readonly Cls Downs_35 = new Cls("Downs");
static Arr kept71;
static Arr kept72;
static Arr kept73;
static Arr kept74;
static Arr kept75;
static Arr kept76;
internal static bool begun;
// As before the first start: nothing of the last one is held on to.
public static void Again() { begun = false; v_24 = default(Val); v2_25 = default(Val); TAU_26 = default(double); eu_29 = default(Val); RUNS_31 = default(Val); WORDS_32 = default(Val); KITES_33 = default(Val); MOLE_34 = default(double); }
public static void Init() { if (begun) return; begun = true;
M_world.Init();
M_fx.Init();
M_audio.Init();
M_input.Init();
M_shaders.Init();
M_entities.Init();
M_beasts.Init();
M_land.Init();
M_hare.Init();
Main();
}
static Val Main() { Val self = default(Val);
v_24 = (Val)new Three.Vector3();
v2_25 = (Val)new Three.Vector3();
TAU_26 = (Math.PI * 2d);
eu_29 = (Val)new Three.Euler();
RUNS_31 = J.A(J.A(J.A(84d, 14d), J.A(58d, 46d), J.A(16d, 72d), J.A((-30d), 84d), J.A((-78d), 64d), J.A((-108d), 20d), J.A((-92d), (-34d)), J.A((-52d), (-62d))), J.A(J.A((-52d), (-62d)), J.A((-10d), (-92d)), J.A(40d, (-96d)), J.A(86d, (-66d)), J.A(96d, (-22d)), J.A(58d, 0d), J.A(30d, 50d), J.A((-6d), 96d), J.A((-58d), 104d)), J.A(J.A((-58d), 104d), J.A((-104d), 70d), J.A((-120d), 6d), J.A((-96d), (-62d)), J.A((-40d), (-108d)), J.A(24d, (-112d)), J.A(76d, (-78d)), J.A(70d, (-20d)), J.A(34d, 24d), J.A((-10d), 40d)));
WORDS_32 = J.A("Hello! Is anybody there? It's only me!", "I haven't got my light anymore! It's okay! I gave it to some boats!", "If anybody else is awake, please say something! Anything!");
KITES_33 = J.A(J.A(70d, (-34d)), J.A(40d, (-58d)), J.A(6d, (-78d)), J.A((-32d), (-84d)), J.A((-70d), (-66d)), J.A((-98d), (-34d)), J.A((-112d), 8d));
MOLE_34 = 12d;
Downs_35.Setup((Val)M_land.Land_6);
Downs_35.ctor = (Fn)J.F1(Downs_35_ctor).o;
Downs_35.Method(N.hamlet, J.F0(Downs_35_hamlet));
Downs_35.Method(N.horn, J.F0(Downs_35_horn));
Downs_35.Method(N.clocks, J.F0(Downs_35_clocks));
Downs_35.Method(N.setClock, J.F2(Downs_35_setClock));
Downs_35.Method(N.smash, J.F2(Downs_35_smash));
Downs_35.Method(N.kiteShapes, J.F0(Downs_35_kiteShapes));
Downs_35.Method(N.voiceShape, J.F0(Downs_35_voiceShape));
Downs_35.Method(N.moleShape, J.F0(Downs_35_moleShape));
Downs_35.Getter(N.boss, J.F0(Downs_35_get_boss));
Downs_35.Method(N.moleHurt, J.F1(Downs_35_moleHurt));
Downs_35.Method(N.slam, J.F1(Downs_35_slam));
Downs_35.Method(N.mole, J.F1(Downs_35_mole));
Downs_35.Method(N.voice, J.F1(Downs_35_voice));
Downs_35.Method(N.open, J.F0(Downs_35_open));
Downs_35.Method(N.gather, J.F0(Downs_35_gather));
Downs_35.Method(N.back, J.F0(Downs_35_back));
Downs_35.Method(N.hear, J.F0(Downs_35_hear));
Downs_35.Method(N.at, J.F1(Downs_35_at));
Downs_35.Method(N.onBoard, J.F0(Downs_35_onBoard));
Downs_35.Method(N.landed, J.F2(Downs_35_landed));
Downs_35.Method(N.endKites, J.F0(Downs_35_endKites));
Downs_35.Method(N.kite, J.F1(Downs_35_kite));
Downs_35.Method(N.arc, J.F3(Downs_35_arc));
Downs_35.Method(N.lines, J.F1(Downs_35_lines));
Downs_35.Method(N.board, J.F1(Downs_35_board));
Downs_35.Method(N.cast, J.F1(Downs_35_cast));
Downs_35.Method(N.pound, J.F1(Downs_35_pound));
Downs_35.Method(N.lights, J.F0(Downs_35_lights));
Downs_35.Method(N.next, J.F0(Downs_35_next));
Downs_35.Method(N.update, J.F1(Downs_35_update));
return default(Val);
}
public static Val Downs_35_ctor(Val self, Val G_42) { _ = M_land.Land_6_ctor(self, G_42, "down", J.O(L0, 270d, 60d, J.A(J.X(J.Get(M_world.DOWN_122, N.horn, ref S[0]), ref S[1]), J.Z(J.Get(M_world.DOWN_122, N.horn, ref S[2]), ref S[3])), "The Long Downs", J.O(L1, "Marl, who listens", "Perrin", "Aunt Sedge", "A voice", "Bram, a long way off", "Wren, a long way off", "Nell, a long way off", "Agnes, a long way off", "Linnet, a long way off")));
_ = J.M(self, N.hamlet, ref S[4]);
_ = J.M(self, N.horn, ref S[5]);
_ = J.M(self, N.clocks, ref S[6]);
_ = J.M(self, N.kiteShapes, ref S[7]);
_ = J.M(self, N.moleShape, ref S[8]);
_ = J.M(self, N.voiceShape, ref S[9]);
_ = J.Set(self, N.hare, ref S[10], J.New((Val)M_hare.Hare_22, G_42, at_30((Val)(92d), (Val)(16d), 0d), self));
_ = J.M(self, N.shards, ref S[11], J.A(J.O(L2, "voice", "Catch the voice", at_30((Val)(100d), (Val)(8d), 2d)), J.O(L2, "kites", "Seven kites, one flight", at_30((Val)(104d), (Val)((-8d)), 2d)), J.O(L2, "leap", "Ninety yards in one bound", at_30((Val)(102d), (Val)(4d), 2d)), J.O(L3, "mole", "The Moudie", J.F0((_2) => (Val)(!!J.T(J.Get(J.Get(self, N.S, ref S[12]), N.open, ref S[13])))), at_30((Val)(98d), (Val)((-4d)), 2d))));
_ = J.M(self, N.people, ref S[14], J.O(L4, at_30((Val)(118d), (Val)((-12d)), 0d), at_30((Val)(106d), (Val)((-13d)), 0d), at_30((Val)(108d), (Val)(9d), 0d)));
{ Arr t1 = J.Walk(J.Get(self, N.a, ref S[15])); for (int it1 = 0; it1 < t1.n; it1++) { string id_43 = J.S(t1.a[it1]);
{ _ = J.Set(J.GetK(J.Get(self, N.a, ref S[17]), id_43), N.yaw, ref S[18], (-1.57d));
} } }
return default(Val);
}
public static Val Downs_35_hamlet(Val self) { Val s_44 = default(Val);
Val o_45 = default(Val);
s_44 = J.New((Val)M_beasts.Sculpt_13);
o_45 = (Val)new Three.Color();
Val R_46 = rng_28(77d);
Val win_47 = J.New((Val)M_beasts.Sculpt_13);
Val wm_48 = J.Set(self, N.wm, ref S[21], (Val)new Three.MeshBasicMaterial(J.O(L5, (J.T(J.Get(J.Get(self, N.S, ref S[19]), N.open, ref S[20])) ? 16766088d : 2894904d))));
{ Arr t3 = (kept71 ??= J.It(J.A(J.A(134d, (-17d), (-0.9d), 3.8d), J.A(122d, 19d, (-2.2d), 3.5d), J.A(140d, 12d, (-1.7d), 4.1d)))); for (int it3 = 0; it3 < t3.n; it3++) { Val x_49 = J.At(t3.a[it3], 0d);
Val z_50 = J.At(t3.a[it3], 1d);
Val ry_51 = J.At(t3.a[it3], 2d);
Val r_52 = J.At(t3.a[it3], 3d);
{ Val M_54 = default(Val);
Val p_53 = at_30(x_49, z_50, 0d);
M_54 = J.M(J.M((Val)new Three.Matrix4(), N.makeRotationY, ref S[22], ry_51), N.setPosition, ref S[23], p_53);
Val A_55(Val g_57, Val c_58, double x_59, double y_60, Val p4_4, Val p4_5) { Val z_61 = J.Def(p4_4) ? p4_4 : (Val)(0d);
Val e_62 = J.Def(p4_5) ? p4_5 : J.A(0d, 0d, 0d);
return J.M(s_44, N.put, ref S[24], g_57, c_58, J.M(J.M(M_54, N.clone, ref S[25]), N.multiply, ref S[26], J.M((Val)new Three.Matrix4(), N.compose, ref S[27], (Val)new Three.Vector3(x_59, y_60, z_61), J.M((Val)new Three.Quaternion(), N.setFromEuler, ref S[28], (Val)new Three.Euler(J.A0().AddAll(e_62))), (Val)new Three.Vector3(1d, 1d, 1d)))); }
_ = A_55(M_beasts.lathe_11(J.A(J.A(J.Add(r_52, (Val)(0.25d)), (-1d)), J.A(J.Add(r_52, (Val)(0.1d)), 0.4d), J.A((J.N(r_52) - 0.05d), 2.3d), J.A((J.N(r_52) - 0.3d), 2.5d)), Val.Null, 40d), J.F1((_5, q_63) => J.M(J.M(o_45, N.set, ref S[29], 12102808d), N.multiplyScalar, ref S[30], (0.72d + (0.28d * Math.Abs((Lib.Sin((J.Yn(q_63, ref S[31]) * 5.5d)) * Lib.Sin(((Lib.Atan2(J.Xn(q_63, ref S[32]), J.Zn(q_63, ref S[33])) * 9d) + (Math.Floor((J.Yn(q_63, ref S[34]) * 1.75d)) * 1.7d))))))))), 0d, 0d, default(Val), default(Val));
Val top_56 = M_beasts.lathe_11(J.A(J.A(J.Add(r_52, (Val)(0.9d)), 2.05d), J.A(J.Add(r_52, (Val)(0.95d)), 2.35d), J.A((J.N(r_52) * 0.8d), 3.7d), J.A((J.N(r_52) * 0.4d), 4.6d), J.A(0.02d, 4.85d)), Val.Null, 40d);
_ = A_55(top_56, J.F1((_6, q_64) => J.M(J.M(o_45, N.set, ref S[35], 8038472d), N.lerp, ref S[36], (Val)new Three.Color(4880952d), (0.5d + ((0.5d * Lib.Sin((J.Xn(q_64, ref S[37]) * 3d))) * Lib.Sin((J.Zn(q_64, ref S[38]) * 3.4d)))))), 0d, 0d, default(Val), default(Val));
{ double i_65 = 0d;
for (; (i_65 < 60d); i_65++) { { double a_66 = (i_65 * 2.4d);
double k_67 = (Math.Sqrt(((i_65 + 0.5d) / 60d)) * J.N(J.Add(r_52, (Val)(0.6d))));
double y_68 = (4.85d - (Math.Pow((k_67 / J.N(J.Add(r_52, (Val)(0.9d)))), 2d) * 2.5d));
_ = A_55(M_beasts.blade_12((Val)((0.5d + (J.N(J.C(R_46)) * 0.4d))), 0.12d, 0.3d, 0.35d), (Val)((J.T((i_65 % 7d)) ? 8829008d : 16048240d)), (Lib.Cos(a_66) * k_67), (y_68 - 0.1d), (Lib.Sin(a_66) * k_67), J.A(0d, (a_66 * 3d), ((J.N(J.C(R_46)) - 0.5d) * 0.5d)));
} } }
_ = A_55(J.M((Val)new Three.CylinderGeometry(0.75d, 0.75d, 0.3d, 24d), N.rotateX, ref S[39], (Math.PI / 2d)), (Val)(4160154d), 0d, 1.05d, J.Add(r_52, (Val)(0.05d)), default(Val));
_ = A_55(M_beasts.egg_8(0.07d, 0.07d, 0.07d, Val.Null, 8d, default(Val)), (Val)(15253584d), 0.45d, 1.05d, J.Add(r_52, (Val)(0.24d)), default(Val));
{ Arr t4 = (kept72 ??= J.It(J.A((-1d), 1d))); for (int it4 = 0; it4 < t4.n; it4++) { Val e_69 = t4.a[it4];
{ _ = J.M(win_47, N.put, ref S[40], J.M((Val)new Three.CylinderGeometry(0.36d, 0.36d, 0.16d, 16d), N.rotateX, ref S[41], (Math.PI / 2d)), 16777215d, J.M(J.M(M_54, N.clone, ref S[42]), N.multiply, ref S[43], J.M((Val)new Three.Matrix4(), N.compose, ref S[44], (Val)new Three.Vector3((Lib.Sin((J.N(e_69) * 0.55d)) * J.N(J.Add(r_52, (Val)(0.03d)))), 1.5d, (Lib.Cos((J.N(e_69) * 0.55d)) * J.N(J.Add(r_52, (Val)(0.03d))))), J.M((Val)new Three.Quaternion(), N.setFromEuler, ref S[45], (Val)new Three.Euler(0d, (J.N(e_69) * 0.55d), 0d)), (Val)new Three.Vector3(1d, 1d, 1d))));
} } }
_ = A_55(M_beasts.tube_10(J.A(J.A(1.2d, 3.6d, (-1d)), J.A(1.5d, 5.2d, (-1.2d)), J.A(2.3d, 6d, (-1.8d))), J.A(0.1d, 0.14d, 0.2d), 10d, 10d, default(Val)), (Val)(13146684d), 0d, 0d, default(Val), default(Val));
_ = A_55(M_beasts.lathe_11(J.A(J.A(0.2d, 0d), J.A(0.3d, 0.35d), J.A(0.75d, 0.95d), J.A(0.8d, 0.98d), J.A(0.24d, 0.35d)), Val.Null, 22d), (Val)(14198856d), 2.25d, 5.95d, (-1.75d), J.A((-0.55d), 0.9d, (-0.6d)));
_ = J.M(M_world.colliders_155, N.push, ref S[46], J.O(L6, J.X(p_53, ref S[47]), J.Z(p_53, ref S[48]), J.Add(r_52, (Val)(0.2d)), (J.Yn(p_53, ref S[49]) + 3.4d)));
_ = J.M(J.Get(J.Get(self, N.G, ref S[50]), N.platforms, ref S[51]), N.push, ref S[52], J.O(L7, J.X(p_53, ref S[53]), J.Z(p_53, ref S[54]), (J.N(r_52) * 0.75d), (J.Yn(p_53, ref S[55]) + 4.15d), (J.Yn(p_53, ref S[56]) + 3.4d), true));
} } }
{ double i_70 = 0d;
for (; (i_70 < 16d); i_70++) { { double a_71 = ((i_70 / 16d) * TAU_26);
double x_72 = (112d + (Lib.Cos(a_71) * 7d));
double z_73 = ((-28d) + (Lib.Sin(a_71) * 5d));
Val p_74 = at_30((Val)(x_72), (Val)(z_73), 0d);
_ = J.M(s_44, N.add, ref S[57], M_beasts.tube_10(J.A(J.A(J.X(p_74, ref S[58]), (J.Yn(p_74, ref S[59]) - 0.3d), J.Z(p_74, ref S[60])), J.A(J.X(p_74, ref S[61]), (J.Yn(p_74, ref S[62]) + 1.1d), J.Z(p_74, ref S[63]))), J.A(0.09d, 0.08d), 7d, 2d, default(Val)), 9070660d);
double b_75 = (((i_70 + 1d) / 16d) * TAU_26);
Val q_76 = at_30((Val)((112d + (Lib.Cos(b_75) * 7d))), (Val)(((-28d) + (Lib.Sin(b_75) * 5d))), 0d);
if ((i_70 != 5d)) { { Arr t5 = (kept73 ??= J.It(J.A(0.5d, 0.95d))); for (int it5 = 0; it5 < t5.n; it5++) { Val h_77 = t5.a[it5];
{ _ = J.M(s_44, N.add, ref S[64], M_beasts.tube_10(J.A(J.A(J.X(p_74, ref S[65]), J.Add(J.Y(p_74, ref S[66]), h_77), J.Z(p_74, ref S[67])), J.A(J.X(q_76, ref S[68]), J.Add(J.Y(q_76, ref S[69]), h_77), J.Z(q_76, ref S[70]))), J.A(0.05d, 0.05d), 6d, 2d, default(Val)), 11043928d);
} } }
}
} } }
_ = J.M(s_44, N.mesh, ref S[71], J.Get(self, N.clay, ref S[72]), J.Get(self, N.props, ref S[73]));
_ = J.Set(J.M(win_47, N.mesh, ref S[76], wm_48, J.Get(self, N.props, ref S[77])), N.castShadow, ref S[78], false);
return default(Val);
}
public static Val Downs_35_horn(Val self) { Val o_80 = default(Val);
Val p_78 = J.Set(self, N.hp, ref S[83], at_30(J.X(J.Get(M_world.DOWN_122, N.horn, ref S[79]), ref S[80]), J.Z(J.Get(M_world.DOWN_122, N.horn, ref S[81]), ref S[82]), 0d));
Val s_79 = J.New((Val)M_beasts.Sculpt_13);
o_80 = (Val)new Three.Color();
Val brass_81 = J.F1((_8, q_83) => J.M(J.M(o_80, N.set, ref S[84], 14196796d), N.lerp, ref S[85], (Val)new Three.Color(4885112d), Lib.Max(0d, (Lib.Sin(((J.Yn(q_83, ref S[86]) * 1.3d) + J.Xn(q_83, ref S[87]))) * 0.45d))));
_ = J.M(s_79, N.add, ref S[88], M_beasts.tube_10(J.A(J.A(0d, (-1d), 0d), J.A(0d, 2.5d, 0d), J.A((-0.6d), 5.2d, 0d), J.A((-3.2d), 6.6d, 0d), J.A((-5.2d), 5.4d, 0d), J.A((-4.8d), 3.4d, 0d), J.A((-2.6d), 3.2d, 0d), J.A(0.6d, 5.4d, 0d), J.A(3d, 8.4d, 0d)), J.A(0.5d, 0.55d, 0.6d, 0.65d, 0.7d, 0.75d, 0.85d, 1d, 1.35d), 22d, 90d, default(Val)), brass_81);
Val bell0_82 = M_beasts.lathe_11(J.A(J.A(1.3d, 0d), J.A(1.6d, 1.6d), J.A(2.5d, 3.4d), J.A(4.6d, 5.2d), J.A(4.9d, 5.25d), J.A(4.7d, 5.05d), J.A(2.35d, 3.3d), J.A(1.4d, 1.6d), J.A(1.1d, 0d)), J.F1((_9, q_84) => { double a_85 = Lib.Atan2(J.Xn(q_84, ref S[89]), J.Zn(q_84, ref S[90]));
double k_86 = (Lib.Max(0d, (J.Yn(q_84, ref S[91]) - 3d)) * 0.07d);
_ = J.Set(q_84, N.x, ref S[93], (J.Xn(q_84, ref S[92]) * (1d + ((Lib.Sin((a_85 * 9d)) * k_86) * 0.3d))));
_ = J.Set(q_84, N.z, ref S[95], (J.Zn(q_84, ref S[94]) * (1d + ((Lib.Sin((a_85 * 9d)) * k_86) * 0.3d))));
return default(Val);
}), 54d);
_ = J.M(s_79, N.add, ref S[96], bell0_82, J.F1((_10, q_87) => J.M(o_80, N.set, ref S[97], ((J.Yn(q_87, ref S[99]) > 3d) ? 15779944d : 14196796d))), J.A(2.8d, 8.1d, 0d), J.A(0d, 0d, (-0.72d)));
_ = J.M(s_79, N.add, ref S[100], M_beasts.lathe_11(J.A(J.A(2.6d, (-1.5d)), J.A(2.3d, 0.3d), J.A(1.5d, 0.7d), J.A(0.9d, 1.5d), J.A(0.02d, 1.55d)), Val.Null, 26d), 9077880d);
{ Arr t7 = (kept74 ??= J.It(J.A(J.A((-3.2d), 2.2d, 0d), J.A(1d, 2.8d, 0d)))); for (int it7 = 0; it7 < t7.n; it7++) { Val x_88 = J.At(t7.a[it7], 0d);
Val y_89 = J.At(t7.a[it7], 1d);
Val z_90 = J.At(t7.a[it7], 2d);
{ _ = J.M(s_79, N.add, ref S[101], M_beasts.tube_10(J.A(J.A(x_88, (-1d), z_90), J.A((J.N(x_88) * 0.95d), J.Add(y_89, (Val)(((J.N(x_88) > 0d) ? 2.4d : 1d))), z_90)), J.A(0.22d, 0.18d), 9d, 4d, default(Val)), 8016948d);
} } }
_ = J.Set(self, N.hm, ref S[104], J.M(s_79, N.mesh, ref S[102], J.Get(self, N.clay, ref S[103])));
_ = J.Set(J.Get(J.Get(self, N.hm, ref S[107]), N.userData, ref S[108]), N.look, ref S[109], "plain");
_ = J.Set(J.Get(J.Get(self, N.hm, ref S[112]), N.userData, ref S[113]), N.crisp, ref S[114], true);
_ = J.M(self, N.put, ref S[115], J.Get(self, N.hm, ref S[116]), p_78, 0.5d);
_ = J.M(M_world.colliders_155, N.push, ref S[117], J.O(L6, J.X(p_78, ref S[118]), J.Z(p_78, ref S[119]), 1.7d, (J.Yn(p_78, ref S[120]) + 5d)));
_ = J.Set(self, N.mouth, ref S[125], J.M(J.M(J.M(J.M(v2_25, N.set, ref S[121], 6.4d, 12d, 0d), N.applyAxisAngle, ref S[122], (Val)new Three.Vector3(0d, 1d, 0d), 0.5d), N.add, ref S[123], p_78), N.clone, ref S[124]));
_ = J.Set(self, N.hg, ref S[126], M_fx.glowSprite_24((Val)(16769184d), 0.01d, 0.8d));
_ = J.M(J.Get(J.Get(self, N.hg, ref S[127]), N.position, ref S[128]), N.copy, ref S[129], J.Get(self, N.mouth, ref S[130]));
_ = J.M(J.Get(self, N.props, ref S[131]), N.add, ref S[132], J.Get(self, N.hg, ref S[133]));
_ = J.Set(self, N.rings, ref S[134], J.A());
{ double i_91 = 0d;
for (; (i_91 < 4d); i_91++) { { Val r_92 = (Val)new Three.Mesh((Val)new Three.TorusGeometry(1d, 0.03d, 6d, 48d), (Val)new Three.MeshBasicMaterial(J.O(L8, 16769184d, true, 0d, false, Three.AdditiveBlending)));
_ = J.Set(J.Tmp(out Val t10, J.M(J.Get(r_92, N.position, ref S[135]), N.copy, ref S[136], p_78)), N.y, ref S[138], (J.Yn(t10, ref S[137]) + 10d));
_ = J.Set(J.Get(r_92, N.rotation, ref S[140]), N.x, ref S[141], (Math.PI / 2d));
_ = J.Set(r_92, N.visible, ref S[142], false);
_ = J.Set(J.Get(r_92, N.userData, ref S[144]), N.crisp, ref S[145], true);
_ = J.M(J.Get(self, N.props, ref S[146]), N.add, ref S[147], r_92);
_ = J.M(J.Get(self, N.rings, ref S[148]), N.push, ref S[149], J.O(L9, r_92, 9d));
} } }
return default(Val);
}
public static Val Downs_35_clocks(Val self) { Val s_93 = J.New((Val)M_beasts.Sculpt_13);
Val R_94 = rng_28(4242d);
_ = J.M(s_93, N.add, ref S[150], M_beasts.tube_10(J.A(J.A(0d, (-0.3d), 0d), J.A(0.1d, 1.6d, 0d), J.A(0d, 3.2d, 0d)), J.A(0.07d, 0.06d, 0.05d), 7d, 8d, default(Val)), 8034888d);
_ = J.M(s_93, N.add, ref S[151], M_beasts.egg_8(0.16d, 0.14d, 0.16d, Val.Null, 10d, default(Val)), 12099696d, J.A(0d, 3.25d, 0d));
{ double i_96 = 0d;
for (; (i_96 < 64d); i_96++) { { double y_97 = (1d - ((2d * (i_96 + 0.5d)) / 64d));
double a_98 = (i_96 * 2.39996d);
double h_99 = Math.Sqrt((1d - (y_97 * y_97)));
Val d_100 = (Val)new Three.Vector3((Lib.Cos(a_98) * h_99), y_97, (Lib.Sin(a_98) * h_99));
Val q_101 = J.M((Val)new Three.Quaternion(), N.setFromUnitVectors, ref S[152], (Val)new Three.Vector3(0d, 1d, 0d), d_100);
_ = J.M(s_93, N.put, ref S[153], (Val)new Three.ConeGeometry(0.17d, 0.26d, 5d, 1d, true), 16776432d, J.M((Val)new Three.Matrix4(), N.compose, ref S[154], J.M(J.M(J.M(d_100, N.clone, ref S[155]), N.multiplyScalar, ref S[156], 1.02d), N.add, ref S[157], (Val)new Three.Vector3(0d, 3.25d, 0d)), J.M(J.M(q_101, N.clone, ref S[158]), N.multiply, ref S[159], (Val)new Three.Quaternion(1d, 0d, 0d, 0d)), (Val)new Three.Vector3(1d, 1d, 1d)));
} } }
_ = J.Set(self, N.ck, ref S[160], J.A());
{ double i_102 = 0d;
for (; ((i_102 < 900d) && (J.Len(J.Get(self, N.ck, ref S[162])) < 60d)); i_102++) { { double x_105 = default(double);
double z_106 = default(double);
double a_103 = (J.N(J.C(R_94)) * TAU_26);
double r_104 = (25d + (J.N(J.C(R_94)) * 118d));
x_105 = (Lib.Cos(a_103) * r_104);
z_106 = (Lib.Sin(a_103) * r_104);
double y_107 = M_world.downH_123((Val)(x_105), (Val)(z_106));
if ((((((Lib.Hypot((x_105 - 124d), z_106) < 34d) || (Lib.Hypot((x_105 - J.Xn(J.Get(M_world.DOWN_122, N.torn, ref S[167]), ref S[168])), (z_106 - J.Zn(J.Get(M_world.DOWN_122, N.torn, ref S[169]), ref S[170]))) < 40d)) || (y_107 < (M_world.downH_123((Val)((x_105 + 6d)), (Val)(z_106)) - 0.5d))) || (y_107 < (M_world.downH_123((Val)((x_105 - 6d)), (Val)(z_106)) - 0.5d))) || J.T(J.M(J.Get(self, N.ck, ref S[171]), N.some, ref S[172], J.F1((_12, q_109) => (Val)((Lib.Hypot(((J.Xn(q_109, ref S[177]) - J.Xn(M_world.DOWN_122, ref S[178])) - x_105), ((J.Zn(q_109, ref S[179]) - J.Zn(M_world.DOWN_122, ref S[180])) - z_106)) < 9d))))))) { continue;
}
Val p_108 = at_30((Val)(x_105), (Val)(z_106), 0d);
_ = J.M(J.Get(self, N.ck, ref S[181]), N.push, ref S[182], J.O(L10, J.X(p_108, ref S[183]), J.Y(p_108, ref S[184]), J.Z(p_108, ref S[185]), (0.8d + (J.N(J.C(R_94)) * 0.5d)), true, 0d));
} } }
Val mat_95 = J.M(J.Get(self, N.clay, ref S[186]), N.clone, ref S[187]);
_ = J.Set(mat_95, N.side, ref S[188], Three.DoubleSide);
_ = J.Set(mat_95, N.onBeforeCompile, ref S[191], J.Get(J.Get(self, N.clay, ref S[189]), N.onBeforeCompile, ref S[190]));
_ = J.Set(mat_95, N.customProgramCacheKey, ref S[194], J.Get(J.Get(self, N.clay, ref S[192]), N.customProgramCacheKey, ref S[193]));
_ = J.Set(self, N.cm, ref S[197], (Val)new Three.InstancedMesh(J.M(s_93, N.geo, ref S[195]), mat_95, J.Len(J.Get(self, N.ck, ref S[196]))));
_ = J.Set(J.Get(self, N.cm, ref S[199]), N.frustumCulled, ref S[200], false);
_ = J.Set(J.Get(J.Get(self, N.cm, ref S[203]), N.userData, ref S[204]), N.crisp, ref S[205], true);
_ = J.Set(J.Get(self, N.cm, ref S[207]), N.castShadow, ref S[208], true);
_ = J.M(J.Get(self, N.props, ref S[209]), N.add, ref S[210], J.Get(self, N.cm, ref S[211]));
_ = J.M(J.Get(self, N.ck, ref S[212]), N.forEach, ref S[213], J.F2((_13, c_110, i_111) => J.M(self, N.setClock, ref S[214], c_110, i_111)));
return default(Val);
}
public static Val Downs_35_setClock(Val self, Val c_112, Val i_113) { Val k_114 = (J.T(J.Get(c_112, N.on, ref S[215])) ? J.Get(c_112, N.s, ref S[216]) : (Val)(0.001d));
_ = J.M(J.Get(self, N.cm, ref S[217]), N.setMatrixAt, ref S[218], i_113, J.M((Val)new Three.Matrix4(), N.compose, ref S[219], J.M(v_24, N.set, ref S[220], J.X(c_112, ref S[221]), J.Y(c_112, ref S[222]), J.Z(c_112, ref S[223])), J.M((Val)new Three.Quaternion(), N.setFromEuler, ref S[224], J.M(eu_29, N.set, ref S[225], 0d, i_113, 0d)), (Val)new Three.Vector3(k_114, k_114, k_114)));
_ = J.Set(J.Get(J.Get(self, N.cm, ref S[228]), N.instanceMatrix, ref S[229]), N.needsUpdate, ref S[230], true);
return default(Val);
}
public static Val Downs_35_smash(Val self, Val p_115, Val r_116) { bool hit_117 = default(bool);
hit_117 = false;
_ = J.M(J.Get(self, N.ck, ref S[231]), N.forEach, ref S[232], J.F2((_16, c_118, i_119) => { if ((((J.T(J.Get(c_118, N.on, ref S[233])) && (Lib.Hypot((J.Xn(c_118, ref S[238]) - J.Xn(p_115, ref S[239])), (J.Zn(c_118, ref S[240]) - J.Zn(p_115, ref S[241]))) < J.N(J.Add(r_116, (Val)(0.9d))))) && (J.Yn(p_115, ref S[244]) < (J.Yn(c_118, ref S[245]) + 5d))) && (J.Yn(p_115, ref S[248]) > (J.Yn(c_118, ref S[249]) - 1.5d)))) { _ = (hit_117 = true);
_ = J.Set(c_118, N.on, ref S[250], false);
_ = J.Set(c_118, N.t, ref S[251], 0d);
_ = J.M(self, N.setClock, ref S[252], c_118, i_119);
_ = M_audio.sfx_20((Val)("pop"), default(Val));
_ = M_audio.bell_26((Val)((7d + ((J.N(i_119) % 5d) * 2d))), 0.35d);
{ double n_120 = 0d;
for (; (n_120 < 34d); n_120++) { { _ = M_fx.spawn_19(J.M(v_24, N.set, ref S[253], (J.Xn(c_118, ref S[254]) + ((Lib.Random() - 0.5d) * 2d)), ((J.Yn(c_118, ref S[255]) + 3d) + Lib.Random()), (J.Zn(c_118, ref S[256]) + ((Lib.Random() - 0.5d) * 2d))), J.O(L11, ((Lib.Random() - 0.5d) * 7d), (3d + (Lib.Random() * 6d)), ((Lib.Random() - 0.5d) * 7d)), J.O(L12, 16776432d, 1.6d, 0.35d, 0.8d));
} } }
_ = J.M(J.Get(J.Get(self, N.G, ref S[257]), N.motes, ref S[258]), N.add, ref S[259], J.M(v2_25, N.set, ref S[260], J.X(c_118, ref S[261]), (J.Yn(c_118, ref S[262]) + 2d), J.Z(c_118, ref S[263])), false);
if (J.T(J.Get(J.Get(self, N.hare, ref S[264]), N.on, ref S[265]))) { _ = J.Set(J.Get(self, N.hare, ref S[269]), N.sp, ref S[270], Lib.Min(47d, J.N(J.Add(J.Get(J.Get(self, N.hare, ref S[267]), N.sp, ref S[268]), (Val)(4d)))));
if (J.T(J.Get(J.Get(self, N.hare, ref S[271]), N.air, ref S[272]))) { _ = J.Set(J.Get(self, N.hare, ref S[276]), N.vy, ref S[277], Lib.Max(J.N(J.Get(J.Get(self, N.hare, ref S[274]), N.vy, ref S[275])), 9d));
}
}
}
return default(Val);
}));
return (Val)(hit_117);
}
public static Val Downs_35_kiteShapes(Val self) { Val cols_121 = default(Val);
Val flat_123 = default(Val);
cols_121 = J.A(15226938d, 15773760d, 5943402d, 4889304d, 11561680d, 15764144d, 4241584d);
Val geo_122 = (Val)new Three.BufferGeometry();
_ = J.M(geo_122, N.setAttribute, ref S[278], "position", (Val)new Three.Float32BufferAttribute(J.A(0d, 2.2d, 0d, (-1.5d), 0.6d, 0.15d, 0d, 0.6d, 0.5d, 1.5d, 0.6d, 0.15d, 0d, (-2.4d), 0d), 3d));
_ = J.M(geo_122, N.setIndex, ref S[279], J.A(0d, 1d, 2d, 0d, 2d, 3d, 1d, 4d, 2d, 2d, 4d, 3d));
flat_123 = J.M(geo_122, N.toNonIndexed, ref S[280]);
_ = J.M(flat_123, N.computeVertexNormals, ref S[281]);
_ = J.Set(self, N.kites, ref S[297], J.M(KITES_33, N.map, ref S[282], J.F2((_18, p18_0, i_126) => { Val x_124 = J.At(p18_0, 0d);
Val z_125 = J.At(p18_0, 1d);
Val g_127 = (Val)new Three.Group();
Val m_128 = (Val)new Three.Mesh(flat_123, M_shaders.patchLit_16((Val)new Three.MeshLambertMaterial(J.O(L13, J.GetK(cols_121, i_126), Three.DoubleSide, J.M((Val)new Three.Color(J.GetK(cols_121, i_126)), N.multiplyScalar, ref S[283], 0.25d)))));
_ = J.M(J.Get(m_128, N.scale, ref S[284]), N.setScalar, ref S[285], 1.5d);
_ = J.Set(J.Get(m_128, N.userData, ref S[287]), N.crisp, ref S[288], true);
_ = J.M(g_127, N.add, ref S[289], m_128);
Val s_129 = J.New((Val)M_beasts.Sculpt_13);
{ double k_131 = 0d;
for (; (k_131 < 7d); k_131++) { { _ = J.M(s_129, N.add, ref S[290], M_beasts.egg_8(0.32d, 0.16d, 0.06d, Val.Null, 8d, default(Val)), (J.T((k_131 % 2d)) ? (Val)(16314588d) : J.GetK(cols_121, i_126)), J.A((Lib.Sin((k_131 * 0.9d)) * 0.4d), ((-4.2d) - (k_131 * 0.75d)), 0d), J.A(0d, 0d, (J.T((k_131 % 2d)) ? 0.4d : (-0.4d))));
} } }
_ = J.M(s_129, N.mesh, ref S[291], J.Get(self, N.clay, ref S[292]), g_127);
Val p_130 = at_30(x_124, z_125, (J.T(i_126) ? (14d + ((J.N(i_126) % 2d) * 3d)) : 9.5d));
_ = J.M(J.Get(g_127, N.position, ref S[293]), N.copy, ref S[294], p_130);
_ = J.M(J.Get(self, N.props, ref S[295]), N.add, ref S[296], g_127);
return J.O(L14, g_127, p_130, i_126, 0d);
})));
_ = J.Set(self, N.kn, ref S[298], 0d);
return default(Val);
}
public static Val Downs_35_voiceShape(Val self) { _ = J.Set(self, N.vc, ref S[299], M_fx.glowSprite_24((Val)(12580095d), 3.4d, 0.95d));
_ = J.Set(self, N.vc2, ref S[300], M_fx.glowSprite_24((Val)(16777215d), 1.4d, 1d));
_ = J.M(J.Get(self, N.props, ref S[301]), N.add, ref S[302], J.Get(self, N.vc, ref S[303]), J.Get(self, N.vc2, ref S[304]));
_ = J.Set(self, N.vs, ref S[307], J.O(L15, 0d, 0d, (Val)new Three.Vector3(), 0d, 0d, !J.T(J.Get(J.Get(self, N.S, ref S[305]), N.open, ref S[306]))));
_ = J.Set(self, N.paths, ref S[310], J.M(RUNS_31, N.map, ref S[308], J.F1((_20, r_132) => (Val)new Three.CatmullRomCurve3(J.M(r_132, N.map, ref S[309], J.F1((_21, p21_0) => { Val x_133 = J.At(p21_0, 0d);
Val z_134 = J.At(p21_0, 1d);
return on_36(x_133, z_134); })), false, "catmullrom", 0.5d))));
_ = J.Set(self, N.lens, ref S[314], J.M(J.Get(self, N.paths, ref S[311]), N.map, ref S[312], J.F1((_22, c_135) => J.M(c_135, N.getLength, ref S[313]))));
return default(Val);
}
public static Val Downs_35_moleShape(Val self) { Val o_143 = default(Val);
Val g_136 = J.Set(self, N.mg, ref S[315], (Val)new Three.Group());
Val m_137 = M_entities.gloomMat_58(default(Val));
Val hd_138 = (Val)new Three.Mesh(M_entities.sootGeo_59(2.2d, J.A(J.A(1.57d, 0.4d, 0.9d, 0.4d), J.A(0.9d, 1.1d, 0.7d, 0.3d), J.A(2.2d, 1.1d, 0.7d, 0.3d)), 0.8d), m_137);
_ = J.M(J.Get(hd_138, N.scale, ref S[316]), N.set, ref S[317], 1d, 0.95d, 1.1d);
_ = J.Set(J.Get(hd_138, N.position, ref S[319]), N.y, ref S[320], 1.2d);
_ = J.M(g_136, N.add, ref S[321], hd_138);
Val s_139 = J.New((Val)M_beasts.Sculpt_13);
_ = J.M(s_139, N.add, ref S[322], M_beasts.egg_8(0.55d, 0.45d, 0.7d, Val.Null, 18d, default(Val)), 15769768d, J.A(0d, 1.3d, 2.5d));
{ double i_144 = 0d;
for (; (i_144 < 9d); i_144++) { { double a_145 = ((i_144 / 9d) * TAU_26);
_ = J.M(s_139, N.add, ref S[323], M_beasts.egg_8(0.12d, 0.12d, 0.42d, Val.Null, 8d, default(Val)), 16300216d, J.A((Lib.Cos(a_145) * 0.5d), (1.3d + (Lib.Sin(a_145) * 0.45d)), 2.95d), J.A((Lib.Sin(a_145) * (-0.5d)), (Lib.Cos(a_145) * 0.5d), 0d));
} } }
{ Arr t21 = (kept75 ??= J.It(J.A((-1d), 1d))); for (int it21 = 0; it21 < t21.n; it21++) { Val e_146 = t21.a[it21];
{ _ = J.M(s_139, N.add, ref S[324], M_beasts.egg_8(0.85d, 0.3d, 0.8d, Val.Null, 16d, default(Val)), 15243936d, J.A((J.N(e_146) * 2.3d), 0.6d, 1.3d));
{ double k_147 = (-1d);
for (; (k_147 < 3d); k_147++) { { _ = J.M(s_139, N.add, ref S[325], M_beasts.tube_10(J.A(J.A((((J.N(e_146) * 2.3d) + (k_147 * 0.38d)) - 0.2d), 0.6d, 1.9d), J.A((((J.N(e_146) * 2.35d) + (k_147 * 0.42d)) - 0.2d), 0.7d, 2.6d), J.A((((J.N(e_146) * 2.35d) + (k_147 * 0.42d)) - 0.2d), 0.3d, 3d)), J.A(0.14d, 0.1d, 0.02d), 7d, 6d, default(Val)), 16050904d);
} } }
} } }
_ = J.M(s_139, N.mesh, ref S[326], J.Get(self, N.clay, ref S[327]), g_136);
Val eyeM_140 = (Val)new Three.MeshBasicMaterial(J.O(L5, 16773320d));
{ Arr t22 = (kept76 ??= J.It(J.A((-1d), 1d))); for (int it22 = 0; it22 < t22.n; it22++) { Val e_148 = t22.a[it22];
{ Val q_149 = (Val)new Three.Mesh(M_entities.sulkEye_60(0.34d, e_148, 0.25d, 0.45d), eyeM_140);
_ = J.M(J.Get(q_149, N.position, ref S[328]), N.set, ref S[329], (J.N(e_148) * 0.8d), 2.3d, 1.95d);
_ = J.Set(J.Get(q_149, N.rotation, ref S[331]), N.y, ref S[332], (J.N(e_148) * 0.3d));
_ = J.M(g_136, N.add, ref S[333], q_149);
} } }
_ = J.Set(g_136, N.visible, ref S[334], false);
_ = J.M(J.Get(self, N.props, ref S[335]), N.add, ref S[336], g_136);
Val md_141 = J.New((Val)M_beasts.Sculpt_13);
Val R_142 = rng_28(31d);
o_143 = (Val)new Three.Color();
_ = J.M(md_141, N.add, ref S[337], M_beasts.egg_8(3.2d, 1.5d, 3.2d, J.F2((_24, q_150, u_151) => { double n_152 = (1d + ((Lib.Sin((J.Xn(u_151, ref S[338]) * 9d)) * Lib.Sin(((J.Zn(u_151, ref S[339]) * 8d) + 1d))) * 0.09d));
_ = J.M(q_150, N.multiplyScalar, ref S[340], n_152);
return default(Val);
}), 26d, default(Val)), J.F1((_25, q_153) => J.M(J.M(o_143, N.set, ref S[341], 5915696d), N.multiplyScalar, ref S[342], (0.8d + (0.3d * Math.Abs(Lib.Sin(((J.Xn(q_153, ref S[343]) * 3d) + (J.Zn(q_153, ref S[344]) * 5d)))))))));
{ double i_154 = 0d;
for (; (i_154 < 22d); i_154++) { { double a_155 = (J.N(J.C(R_142)) * TAU_26);
double r_156 = (1.4d + (J.N(J.C(R_142)) * 1.9d));
_ = J.M(md_141, N.add, ref S[345], M_beasts.egg_8((0.25d + (J.N(J.C(R_142)) * 0.3d)), (0.2d + (J.N(J.C(R_142)) * 0.2d)), 0.3d, Val.Null, 8d, default(Val)), (J.T((i_154 % 3d)) ? 6967864d : 8034888d), J.A((Lib.Cos(a_155) * r_156), (1.3d - (r_156 * 0.32d)), (Lib.Sin(a_155) * r_156)), J.A(J.C(R_142), J.C(R_142), J.C(R_142)));
} } }
_ = J.Set(self, N.md, ref S[348], J.M(md_141, N.mesh, ref S[346], J.Get(self, N.clay, ref S[347])));
_ = J.Set(J.Get(self, N.md, ref S[350]), N.visible, ref S[351], false);
_ = J.M(J.Get(self, N.props, ref S[352]), N.add, ref S[353], J.Get(self, N.md, ref S[354]));
_ = J.Set(self, N.mo, ref S[361], J.O(L16, (J.T(J.Get(J.Get(self, N.S, ref S[355]), N.mole, ref S[356])) ? "gone" : "wait"), at_30(J.X(J.Get(M_world.DOWN_122, N.torn, ref S[357]), ref S[358]), J.Z(J.Get(M_world.DOWN_122, N.torn, ref S[359]), ref S[360]), 0d), 0d, 0d, MOLE_34, 0d));
return default(Val);
}
public static Val Downs_35_get_boss(Val self) { Val m_157 = default(Val);
m_157 = J.Get(self, N.mo, ref S[362]);
return (!J.T(J.M(J.A("gone", "wait"), N.includes, ref S[363], J.Get(m_157, N.mode, ref S[364]))) ? (J.T(out Val t25, J.Get(self, N.bo, ref S[365])) ? t25 : (Val)J.Set(self, N.bo, ref S[369], (Val)J.O0().Put(N.name, "The Moudie").Put(N.maxHp, MOLE_34).Getter(N.hp, J.F0((self27) => { return J.Get(m_157, N.hp, ref S[366]);
})).Getter(N.dead, J.F0((self28) => { return (Val)((J.Gn(m_157, N.hp, ref S[368]) <= 0d));
})))) : Val.Null);
}
public static Val Downs_35_moleHurt(Val self, Val n_158) { Val m_159 = J.Get(self, N.mo, ref S[370]);
Val G_160 = J.Get(self, N.G, ref S[371]);
if ((!J.T(J.M(J.A("roam", "wind", "up", "dazed"), N.includes, ref S[372], J.Get(m_159, N.mode, ref S[373]))) || (J.Gn(m_159, N.hp, ref S[375]) <= 0d))) { return default(Val);
}
_ = J.Set(m_159, N.hp, ref S[377], (J.Gn(m_159, N.hp, ref S[376]) - J.N(n_158)));
_ = M_audio.sfx_20((Val)("hit"), default(Val));
_ = M_audio.sfx_20((Val)("growl"), default(Val));
_ = M_fx.burst_22(J.M(J.M(v_24, N.copy, ref S[378], J.Get(m_159, N.p, ref S[379])), N.setY, ref S[380], (J.Yn(J.Get(m_159, N.p, ref S[381]), ref S[382]) + 2d)), J.O(L17, 70d, 9399551d, 12d, 0.9d, 0.7d, 5d));
if (J.NN(out Val t26, J.Get(G_160, N.hitStop, ref S[383]))) { _ = J.CS(t26, G_160, 0.1d); }
_ = J.M(G_160, N.shake, ref S[384], 0.6d);
_ = J.Set(m_159, N.mode, ref S[387], ((J.Gn(m_159, N.hp, ref S[386]) <= 0d) ? "dying" : "dazed"));
_ = J.Set(m_159, N.t, ref S[388], 0d);
_ = J.M(self, N.once, ref S[389], ("m" + J.S(J.Get(m_159, N.hp, ref S[390]))), J.At(J.A("sedge", "perrin"), (double)(J.I(((J.Gn(m_159, N.hp, ref S[391]) / 3d) % 2d)) | J.I(0d))), J.At(J.A("", "One more! You need to get higher!", "It really didn't like that! Do it again!", "You landed right on it! Did you mean to do that?"), Lib.Max(1d, Lib.Round((J.Gn(m_159, N.hp, ref S[392]) / 3d)))), 3.5d);
return default(Val);
}
public static Val Downs_35_slam(Val self, Val p_161) { if (!J.Eq(J.Get(J.Get(self, N.G, ref S[393]), N.level, ref S[394]), (Val)("down"))) { return default(Val);
}
Val m_162 = J.Get(self, N.mo, ref S[395]);
if ((Lib.Hypot((J.Xn(J.Get(m_162, N.p, ref S[402]), ref S[403]) - J.Xn(p_161, ref S[404])), (J.Zn(J.Get(m_162, N.p, ref S[405]), ref S[406]) - J.Zn(p_161, ref S[407]))) < 6.5d)) { _ = J.M(self, N.moleHurt, ref S[408], (J.Eq(J.Get(m_162, N.mode, ref S[409]), (Val)("dazed")) ? 2d : 3d));
_ = J.Set(J.Get(self, N.hare, ref S[411]), N.vy, ref S[412], 17d);
_ = J.Set(J.Get(self, N.hare, ref S[414]), N.air, ref S[415], true);
_ = J.Set(J.Get(self, N.hare, ref S[417]), N.airT, ref S[418], 0d);
_ = J.Set(J.Get(self, N.hare, ref S[423]), N.from, ref S[424], J.M(J.Get(J.Get(self, N.hare, ref S[420]), N.pos, ref S[421]), N.clone, ref S[422]));
_ = J.Set(J.Get(self, N.hare, ref S[429]), N.top, ref S[430], J.Y(J.Get(J.Get(self, N.hare, ref S[426]), N.pos, ref S[427]), ref S[428]));
}
{ Arr t32 = J.It(J.Get(J.Get(self, N.G, ref S[431]), N.gloomlings, ref S[432])); for (int it32 = 0; it32 < t32.n; it32++) { Val g_163 = t32.a[it32];
{ if ((!J.T(J.Get(g_163, N.dead, ref S[433])) && (Lib.Hypot((J.Xn(J.Get(g_163, N.pos, ref S[440]), ref S[441]) - J.Xn(p_161, ref S[442])), (J.Zn(J.Get(g_163, N.pos, ref S[443]), ref S[444]) - J.Zn(p_161, ref S[445]))) < 6d))) { _ = J.M(g_163, N.damage, ref S[446], 3d, p_161, J.Get(self, N.G, ref S[447]), 14d, true);
}
} } }
return default(Val);
}
public static Val Downs_35_mole(Val self, Val dt_164) { Val m_165 = J.Get(self, N.mo, ref S[448]);
Val G_166 = J.Get(self, N.G, ref S[449]);
Val pl_167 = J.Get(G_166, N.player, ref S[450]);
Val H_168 = J.Get(self, N.hare, ref S[451]);
_ = J.Set(m_165, N.t, ref S[453], J.Add(J.Get(m_165, N.t, ref S[452]), dt_164));
if (J.Eq(J.Get(m_165, N.mode, ref S[454]), (Val)("gone"))) { return default(Val);
}
double cx_169 = (J.Xn(M_world.DOWN_122, ref S[455]) + J.Xn(J.Get(M_world.DOWN_122, N.torn, ref S[456]), ref S[457]));
double cz_170 = (J.Zn(M_world.DOWN_122, ref S[458]) + J.Zn(J.Get(M_world.DOWN_122, N.torn, ref S[459]), ref S[460]));
double d_171 = Lib.Hypot((J.Xn(J.Get(pl_167, N.pos, ref S[461]), ref S[462]) - J.Xn(J.Get(m_165, N.p, ref S[463]), ref S[464])), (J.Zn(J.Get(pl_167, N.pos, ref S[465]), ref S[466]) - J.Zn(J.Get(m_165, N.p, ref S[467]), ref S[468])));
bool inside_172 = (Lib.Hypot((J.Xn(J.Get(pl_167, N.pos, ref S[473]), ref S[474]) - cx_169), (J.Zn(J.Get(pl_167, N.pos, ref S[475]), ref S[476]) - cz_170)) < 66d);
if (J.Eq(J.Get(m_165, N.mode, ref S[477]), (Val)("wait"))) { if ((((J.T(J.Get(J.Get(self, N.S, ref S[478]), N.open, ref S[479])) && (Lib.Hypot((J.Xn(J.Get(pl_167, N.pos, ref S[484]), ref S[485]) - cx_169), (J.Zn(J.Get(pl_167, N.pos, ref S[486]), ref S[487]) - cz_170)) < 30d)) && !J.T(J.Get(G_166, N.celeb, ref S[488]))) && !J.T(J.M(J.Get(G_166, N.ui, ref S[489]), N.dialogueActive, ref S[490])))) { _ = J.Set(m_165, N.mode, ref S[491], "roam");
_ = J.Set(m_165, N.t, ref S[492], 0d);
_ = J.Set(m_165, N.hp, ref S[493], MOLE_34);
_ = M_audio.sfx_20((Val)("growl"), default(Val));
_ = J.M(G_166, N.shake, ref S[494], 0.5d);
_ = J.M(self, N.once, ref S[495], "mole", "sedge", "That's the Moudie! It's got a soft head. Get up as high as you can and land on it!", 6d);
}
return default(Val);
}
if ((!inside_172 && !J.Eq(J.Get(m_165, N.mode, ref S[496]), (Val)("dying")))) { _ = J.Set(m_165, N.away, ref S[498], J.Add((J.T(out Val t33, J.Get(m_165, N.away, ref S[497])) ? t33 : (Val)(0d)), dt_164));
if ((J.N(J.Get(m_165, N.away, ref S[500])) > 7d)) { _ = J.Set(m_165, N.mode, ref S[501], "wait");
_ = J.M(J.Get(m_165, N.p, ref S[502]), N.copy, ref S[503], at_30(J.X(J.Get(M_world.DOWN_122, N.torn, ref S[504]), ref S[505]), J.Z(J.Get(M_world.DOWN_122, N.torn, ref S[506]), ref S[507]), 0d));
_ = J.Set(m_165, N.away, ref S[508], 0d);
_ = J.Set(J.Get(self, N.md, ref S[513]), N.visible, ref S[514], J.Set(J.Get(self, N.mg, ref S[511]), N.visible, ref S[512], false));
return default(Val);
}
} else { _ = J.Set(m_165, N.away, ref S[515], 0d);
}
double hurry_173 = (1d + ((MOLE_34 - J.Gn(m_165, N.hp, ref S[516])) * 0.045d));
if (J.Eq(J.Get(m_165, N.mode, ref S[517]), (Val)("roam"))) { double want_175 = Lib.Atan2((J.Xn(J.Get(pl_167, N.pos, ref S[518]), ref S[519]) - J.Xn(J.Get(m_165, N.p, ref S[520]), ref S[521])), (J.Zn(J.Get(pl_167, N.pos, ref S[522]), ref S[523]) - J.Zn(J.Get(m_165, N.p, ref S[524]), ref S[525])));
_ = J.Set(m_165, N.yaw, ref S[528], wrap_27((J.Gn(m_165, N.yaw, ref S[526]) + Lib.Max(((-1.9d) * J.N(dt_164)), Lib.Min((1.9d * J.N(dt_164)), wrap_27((want_175 - J.Gn(m_165, N.yaw, ref S[527]))))))));
_ = J.Set(m_165, N.sp, ref S[531], J.Add(J.Get(m_165, N.sp, ref S[529]), (Val)((((13d * hurry_173) - J.N(J.Get(m_165, N.sp, ref S[530]))) * Lib.Min(1d, (J.N(dt_164) * 2d))))));
double nx_176 = (J.Xn(J.Get(m_165, N.p, ref S[532]), ref S[533]) + ((Lib.Sin(J.Gn(m_165, N.yaw, ref S[534])) * J.N(J.Get(m_165, N.sp, ref S[535]))) * J.N(dt_164)));
double nz_177 = (J.Zn(J.Get(m_165, N.p, ref S[536]), ref S[537]) + ((Lib.Cos(J.Gn(m_165, N.yaw, ref S[538])) * J.N(J.Get(m_165, N.sp, ref S[539]))) * J.N(dt_164)));
if ((Lib.Hypot((nx_176 - cx_169), (nz_177 - cz_170)) < 48d)) { _ = J.Set(J.Get(m_165, N.p, ref S[541]), N.x, ref S[542], nx_176);
_ = J.Set(J.Get(m_165, N.p, ref S[544]), N.z, ref S[545], nz_177);
}
if ((((d_171 < 6d) && (J.N(J.Get(m_165, N.t, ref S[547])) > 1.2d)) && ((J.Yn(J.Get(pl_167, N.pos, ref S[552]), ref S[553]) - J.Yn(J.Get(m_165, N.p, ref S[554]), ref S[555])) < 7d))) { _ = J.Set(m_165, N.mode, ref S[556], "wind");
_ = J.Set(m_165, N.t, ref S[557], 0d);
_ = M_audio.sfx_20((Val)("growl"), default(Val));
}
} else if (J.Eq(J.Get(m_165, N.mode, ref S[558]), (Val)("wind"))) { if ((Lib.Random() < (J.N(dt_164) * 60d))) { _ = M_fx.spawn_19(J.M(v_24, N.set, ref S[559], (J.Xn(J.Get(m_165, N.p, ref S[560]), ref S[561]) + ((Lib.Random() - 0.5d) * 6d)), (J.Yn(J.Get(m_165, N.p, ref S[562]), ref S[563]) + 0.6d), (J.Zn(J.Get(m_165, N.p, ref S[564]), ref S[565]) + ((Lib.Random() - 0.5d) * 6d))), J.O(L11, 0d, 8d, 0d), J.O(L18, 10123866d, 0.5d, 0.6d));
}
if ((J.N(J.Get(m_165, N.t, ref S[567])) > 0.55d)) { _ = J.Set(m_165, N.mode, ref S[568], "up");
_ = J.Set(m_165, N.t, ref S[569], 0d);
_ = M_audio.sfx_20((Val)("thud"), default(Val));
_ = M_fx.burst_22(J.Get(m_165, N.p, ref S[570]), J.O(L17, 60d, 8018490d, 11d, 0.8d, 0.7d, 6d));
_ = J.M(G_166, N.shake, ref S[571], 0.4d);
if ((((!J.T(J.Get(G_166, N.peace, ref S[572])) && (d_171 < 4.2d)) && ((J.Yn(J.Get(pl_167, N.pos, ref S[577]), ref S[578]) - J.Yn(J.Get(m_165, N.p, ref S[579]), ref S[580])) < 5d)) && (J.Gn(pl_167, N.iframes, ref S[582]) <= 0d))) { _ = J.M(pl_167, N.hurt, ref S[583], J.Get(m_165, N.p, ref S[584]), G_166);
if (J.T(J.Get(H_168, N.on, ref S[585]))) { _ = J.Set(H_168, N.vy, ref S[586], 15d);
_ = J.Set(H_168, N.air, ref S[587], true);
_ = J.Set(H_168, N.airT, ref S[588], 0d);
_ = J.Set(H_168, N.from, ref S[591], J.M(J.Get(H_168, N.pos, ref S[589]), N.clone, ref S[590]));
_ = J.Set(H_168, N.top, ref S[594], J.Y(J.Get(H_168, N.pos, ref S[592]), ref S[593]));
_ = J.Set(H_168, N.sp, ref S[596], (J.N(J.Get(H_168, N.sp, ref S[595])) * 0.7d));
}
}
}
} else if (J.Eq(J.Get(m_165, N.mode, ref S[597]), (Val)("up"))) { if ((J.N(J.Get(m_165, N.t, ref S[599])) > 1.5d)) { _ = J.Set(m_165, N.mode, ref S[600], "roam");
_ = J.Set(m_165, N.t, ref S[601], 0d);
}
} else if (J.Eq(J.Get(m_165, N.mode, ref S[602]), (Val)("dazed"))) { if ((J.N(J.Get(m_165, N.t, ref S[604])) > 3.4d)) { _ = J.Set(m_165, N.mode, ref S[605], "roam");
_ = J.Set(m_165, N.t, ref S[606], 0d);
_ = J.M(J.Get(m_165, N.p, ref S[607]), N.copy, ref S[608], at_30((Val)((J.Xn(J.Get(M_world.DOWN_122, N.torn, ref S[609]), ref S[610]) + ((Lib.Random() - 0.5d) * 50d))), (Val)((J.Zn(J.Get(M_world.DOWN_122, N.torn, ref S[611]), ref S[612]) + ((Lib.Random() - 0.5d) * 50d))), 0d));
{ double i_178 = 0d;
for (; (i_178 < 2d); i_178++) { { Val g_179 = J.New((Val)M_entities.Gloomling_69, at_30((Val)((((J.Xn(J.Get(m_165, N.p, ref S[613]), ref S[614]) - J.Xn(M_world.DOWN_122, ref S[615])) + (4d * i_178)) - 2d)), (Val)(((J.Zn(J.Get(m_165, N.p, ref S[616]), ref S[617]) - J.Zn(M_world.DOWN_122, ref S[618])) + 3d)), 0d), J.Get(G_166, N.scene, ref S[619]), "down");
_ = J.Set(g_179, N.reward, ref S[620], 2d);
_ = J.M(J.Get(G_166, N.gloomlings, ref S[621]), N.push, ref S[622], g_179);
} } }
}
} else if (J.Eq(J.Get(m_165, N.mode, ref S[623]), (Val)("dying"))) { if ((Lib.Random() < (J.N(dt_164) * 12d))) { _ = M_fx.burst_22(J.M(J.M(v_24, N.copy, ref S[624], J.Get(m_165, N.p, ref S[625])), N.setY, ref S[626], ((J.Yn(J.Get(m_165, N.p, ref S[627]), ref S[628]) + 2d) + (Lib.Random() * 2d))), J.O(L17, 24d, 16769184d, 9d, 1d, 0.6d, 5d));
_ = M_audio.sfx_20((Val)("pop"), default(Val));
}
if ((J.N(J.Get(m_165, N.t, ref S[630])) > 2d)) { _ = J.Set(m_165, N.mode, ref S[631], "gone");
_ = J.Set(J.Get(self, N.S, ref S[633]), N.mole, ref S[634], 1d);
_ = J.Set(J.Get(self, N.S, ref S[636]), N.heard, ref S[637], 0d);
_ = J.Set(self, N.hearT, ref S[638], 5d);
_ = J.Set(J.Get(self, N.md, ref S[643]), N.visible, ref S[644], J.Set(J.Get(self, N.mg, ref S[641]), N.visible, ref S[642], false));
_ = M_audio.sfx_20((Val)("fanfare"), default(Val));
_ = M_fx.burst_22(J.Get(m_165, N.p, ref S[645]), J.O(L17, 120d, 12116080d, 12d, 1.4d, 0.7d, 7d));
_ = J.M(self, N.win, ref S[646], "mole", J.Get(m_165, N.p, ref S[647]));
_ = J.M(self, N.call, ref S[648], "sedge", "And leave the piece! Thank you!", 5d);
return default(Val);
}
}




_ = J.Set(J.Get(m_165, N.p, ref S[654]), N.y, ref S[655], M_world.groundAt_145(J.Xn(J.Get(m_165, N.p, ref S[650]), ref S[651]), J.Zn(J.Get(m_165, N.p, ref S[652]), ref S[653]), 1000000000d));
double up_174 = ((J.Eq(J.Get(m_165, N.mode, ref S[656]), (Val)("roam")) || J.Eq(J.Get(m_165, N.mode, ref S[657]), (Val)("wind"))) ? 0d : (J.Eq(J.Get(m_165, N.mode, ref S[658]), (Val)("up")) ? (Lib.Min(1d, (J.N(J.Get(m_165, N.t, ref S[659])) * 7d)) * Lib.Min(1d, ((1.5d - J.N(J.Get(m_165, N.t, ref S[660]))) * 4d))) : (J.Eq(J.Get(m_165, N.mode, ref S[661]), (Val)("dying")) ? (1d - (J.N(J.Get(m_165, N.t, ref S[662])) * 0.35d)) : 1d)));
_ = J.Set(J.Get(self, N.md, ref S[664]), N.visible, ref S[665], true);
_ = J.Set(J.Tmp(out Val t44, J.M(J.Get(J.Get(self, N.md, ref S[666]), N.position, ref S[667]), N.copy, ref S[668], J.Get(m_165, N.p, ref S[669]))), N.y, ref S[671], (J.Yn(t44, ref S[670]) - 0.5d));
_ = J.Set(J.Get(J.Get(self, N.md, ref S[676]), N.rotation, ref S[677]), N.y, ref S[678], ((J.N(J.Get(self, N.t, ref S[674])) * 2d) * (J.Eq(J.Get(m_165, N.mode, ref S[675]), (Val)("roam")) ? 1d : 0d)));
_ = J.M(J.Get(J.Get(self, N.md, ref S[679]), N.scale, ref S[680]), N.setScalar, ref S[681], (1d + (Lib.Sin((J.N(J.Get(self, N.t, ref S[682])) * 14d)) * 0.03d)));
_ = J.Set(J.Get(self, N.mg, ref S[684]), N.visible, ref S[685], (up_174 > 0.02d));
_ = J.Set(J.Tmp(out Val t47, J.M(J.Get(J.Get(self, N.mg, ref S[686]), N.position, ref S[687]), N.copy, ref S[688], J.Get(m_165, N.p, ref S[689]))), N.y, ref S[691], (J.Yn(t47, ref S[690]) + ((-3.4d) + (up_174 * 3.4d))));
_ = J.M(J.Get(J.Get(self, N.mg, ref S[692]), N.rotation, ref S[693]), N.set, ref S[694], (J.Eq(J.Get(m_165, N.mode, ref S[695]), (Val)("dazed")) ? (-1d) : 0d), J.Get(m_165, N.yaw, ref S[696]), (J.Eq(J.Get(m_165, N.mode, ref S[697]), (Val)("dazed")) ? (Lib.Sin((J.N(J.Get(self, N.t, ref S[698])) * 9d)) * 0.25d) : 0d));
if ((J.Eq(J.Get(m_165, N.mode, ref S[699]), (Val)("dazed")) && (Lib.Random() < (J.N(dt_164) * 12d)))) { _ = M_fx.spawn_19(J.M(v_24, N.set, ref S[700], (J.Xn(J.Get(m_165, N.p, ref S[701]), ref S[702]) + (Lib.Cos((J.N(J.Get(self, N.t, ref S[703])) * 5d)) * 2d)), (J.Yn(J.Get(m_165, N.p, ref S[704]), ref S[705]) + 4.5d), (J.Zn(J.Get(m_165, N.p, ref S[706]), ref S[707]) + (Lib.Sin((J.N(J.Get(self, N.t, ref S[708])) * 5d)) * 2d))), J.O(L11, 0d, 1d, 0d), J.O(L18, 16769120d, 0.5d, 0.6d));
}
if ((J.Eq(J.Get(m_165, N.mode, ref S[709]), (Val)("roam")) && (Lib.Random() < (J.N(dt_164) * 40d)))) { _ = M_fx.spawn_19(J.M(v_24, N.set, ref S[710], (J.Xn(J.Get(m_165, N.p, ref S[711]), ref S[712]) + ((Lib.Random() - 0.5d) * 4d)), (J.Yn(J.Get(m_165, N.p, ref S[713]), ref S[714]) + 1d), (J.Zn(J.Get(m_165, N.p, ref S[715]), ref S[716]) + ((Lib.Random() - 0.5d) * 4d))), J.O(L11, ((Lib.Random() - 0.5d) * 4d), 5d, ((Lib.Random() - 0.5d) * 4d)), J.O(L18, 8018490d, 0.6d, 0.5d));
}
if ((((J.T(J.Get(H_168, N.on, ref S[717])) && (J.N(J.Get(H_168, N.vy, ref S[719])) < (-10d))) && !J.Eq(J.Get(m_165, N.mode, ref S[720]), (Val)("dying"))) && (d_171 < 15d))) { double k_180 = Lib.Min(1d, (J.N(dt_164) * 3.5d));
_ = J.Set(J.Tmp(out Val t48, J.Get(H_168, N.pos, ref S[721])), N.x, ref S[727], (J.Xn(t48, ref S[722]) + ((J.Xn(J.Get(m_165, N.p, ref S[723]), ref S[724]) - J.Xn(J.Get(H_168, N.pos, ref S[725]), ref S[726])) * k_180)));
_ = J.Set(J.Tmp(out Val t49, J.Get(H_168, N.pos, ref S[728])), N.z, ref S[734], (J.Zn(t49, ref S[729]) + ((J.Zn(J.Get(m_165, N.p, ref S[730]), ref S[731]) - J.Zn(J.Get(H_168, N.pos, ref S[732]), ref S[733])) * k_180)));
}
return default(Val);
}
public static Val Downs_35_voice(Val self, Val dt_181) { Val q_182 = J.Get(self, N.vs, ref S[735]);
Val G_183 = J.Get(self, N.G, ref S[736]);
Val H_184 = J.Get(self, N.hare, ref S[737]);
Val pl_185 = J.Get(G_183, N.player, ref S[738]);
_ = J.Set(J.Get(self, N.vc, ref S[744]), N.visible, ref S[745], J.Set(J.Get(self, N.vc2, ref S[742]), N.visible, ref S[743], J.Get(q_182, N.on, ref S[741])));
if (!J.T(J.Get(q_182, N.on, ref S[746]))) { return default(Val);
}
Val c_186 = J.GetK(J.Get(self, N.paths, ref S[747]), J.Get(q_182, N.run, ref S[748]));
Val L_187 = J.GetK(J.Get(self, N.lens, ref S[749]), J.Get(q_182, N.run, ref S[750]));
double d_188 = J.N(J.M(J.Get(pl_185, N.pos, ref S[751]), N.distanceTo, ref S[752], J.Get(q_182, N.p, ref S[753])));
double sp_189 = 0d;
if ((J.N(J.Get(q_182, N.wait, ref S[755])) > 0d)) { _ = J.Set(q_182, N.wait, ref S[757], (J.N(J.Get(q_182, N.wait, ref S[756])) - J.N(dt_181)));
} else if (J.T(J.Get(H_184, N.on, ref S[758]))) { _ = (sp_189 = ((d_188 < 16d) ? (24d + (J.N(J.Get(q_182, N.run, ref S[759])) * 2d)) : ((d_188 < 40d) ? (19d + (J.N(J.Get(q_182, N.run, ref S[760])) * 1.5d)) : 9d)));
} else { _ = (sp_189 = ((d_188 < 14d) ? 19d : 0d));
}

_ = J.Set(q_182, N.sp, ref S[763], J.Add((J.T(out Val t52, J.Get(q_182, N.sp, ref S[761])) ? t52 : (Val)(0d)), (Val)(((sp_189 - J.N((J.T(out Val t53, J.Get(q_182, N.sp, ref S[762])) ? t53 : (Val)(0d)))) * Lib.Min(1d, (J.N(dt_181) * 2.5d))))));
_ = J.Set(q_182, N.u, ref S[766], J.Add(J.Get(q_182, N.u, ref S[764]), (Val)(((J.N(J.Get(q_182, N.sp, ref S[765])) * J.N(dt_181)) / J.N(L_187)))));
if ((J.N(J.Get(q_182, N.u, ref S[768])) >= 1d)) { _ = J.Set(q_182, N.u, ref S[770], (J.Eq(J.Get(q_182, N.run, ref S[769]), (Val)(2d)) ? 0.35d : 0.2d));
}
_ = J.M(c_186, N.getPointAt, ref S[771], Lib.Min(1d, J.N(J.Get(q_182, N.u, ref S[772]))), v_24);
double gy_190 = M_world.groundAt_145(J.Xn(v_24, ref S[773]), J.Zn(v_24, ref S[774]), 1000000000d);
_ = J.Set(q_182, N.y, ref S[777], Lib.Max((gy_190 + 1.8d), ((J.NN(out Val t54, J.Y(q_182, ref S[775])) ? J.N(t54) : (gy_190 + 2d)) - (J.N(dt_181) * (2d + (J.N(J.Get(q_182, N.sp, ref S[776])) * 0.32d))))));
_ = J.M(J.Get(q_182, N.p, ref S[778]), N.set, ref S[779], J.X(v_24, ref S[780]), (J.Yn(q_182, ref S[781]) + (Lib.Sin((J.N(J.Get(self, N.t, ref S[782])) * 3d)) * 0.3d)), J.Z(v_24, ref S[783]));
_ = J.M(J.Get(J.Get(self, N.vc, ref S[784]), N.position, ref S[785]), N.copy, ref S[786], J.Get(q_182, N.p, ref S[787]));
_ = J.M(J.Get(J.Get(self, N.vc2, ref S[788]), N.position, ref S[789]), N.copy, ref S[790], J.Get(q_182, N.p, ref S[791]));
_ = J.M(J.Get(J.Get(self, N.vc, ref S[792]), N.scale, ref S[793]), N.setScalar, ref S[794], ((3.4d + (Lib.Sin((J.N(J.Get(self, N.t, ref S[795])) * 9d)) * 0.5d)) + (J.N(J.Get(q_182, N.k, ref S[796])) * 3d)));
if ((Lib.Random() < (J.N(dt_181) * 40d))) { _ = M_fx.spawn_19(J.M(v2_25, N.copy, ref S[797], J.Get(q_182, N.p, ref S[798])), J.O(L11, ((Lib.Random() - 0.5d) * 2d), ((Lib.Random() - 0.5d) * 2d), ((Lib.Random() - 0.5d) * 2d)), J.O(L18, ((Lib.Random() < 0.5d) ? 12580095d : 16773312d), 1.1d, 0.55d));
}
if (((d_188 < 11d) && J.T(J.Get(H_184, N.on, ref S[799])))) { _ = J.Set(q_182, N.k, ref S[802], J.Add(J.Get(q_182, N.k, ref S[800]), (Val)((J.N(dt_181) / (1.6d + (J.N(J.Get(q_182, N.run, ref S[801])) * 0.5d))))));
_ = J.Set(q_182, N.nt, ref S[804], ((J.T(out double t55, J.Gn(q_182, N.nt, ref S[803])) ? t55 : 0d) - J.N(dt_181)));
if ((J.Gn(q_182, N.nt, ref S[806]) <= 0d)) { _ = J.Set(q_182, N.nt, ref S[807], 0.22d);
_ = M_audio.bell_26((Val)(Lib.Round((J.N(J.Get(q_182, N.k, ref S[808])) * 14d))), 0.4d);
}
} else { _ = J.Set(q_182, N.k, ref S[810], Lib.Max(0d, (J.N(J.Get(q_182, N.k, ref S[809])) - (J.N(dt_181) * 0.25d))));
}
if ((J.N(J.Get(q_182, N.k, ref S[812])) >= 1d)) { _ = J.Set(q_182, N.k, ref S[813], 0d);
_ = (J.N(J.Set(q_182, N.got, ref S[815], J.N(J.Get(q_182, N.got, ref S[814])) + 1d)) - 1d);
_ = M_audio.sfx_20((Val)("spark"), default(Val));
_ = M_audio.sfx_20((Val)("chime"), default(Val));
_ = M_input.rumble_8(0.5d, 0.5d, 200d);
_ = M_fx.burst_22(J.Get(q_182, N.p, ref S[816]), J.O(L19, 70d, 12580095d, 9d, 1.1d, 0.6d));
_ = J.M(self, N.call, ref S[817], "voice", J.At(WORDS_32, (J.N(J.Get(q_182, N.got, ref S[818])) - 1d)), 6d);
if (J.Eq(J.Get(q_182, N.got, ref S[819]), (Val)(3d))) { _ = J.Set(q_182, N.on, ref S[820], false);
_ = J.Set(self, N.openT, ref S[821], 3.2d);
} else { _ = (J.N(J.Set(q_182, N.run, ref S[823], J.N(J.Get(q_182, N.run, ref S[822])) + 1d)) - 1d);
_ = J.Set(q_182, N.u, ref S[824], 0d);
_ = J.Set(q_182, N.wait, ref S[825], 0.5d);
_ = J.Set(q_182, N.sp, ref S[826], 34d);
}
} else if (((d_188 < 30d) && !J.T(J.Get(J.Get(self, N.said, ref S[827]), N.hear, ref S[828])))) { _ = J.M(self, N.once, ref S[829], "hear", "voice", "...anybody...", 3d);
}

return default(Val);
}
public static Val Downs_35_open(Val self) { Val G_191 = default(Val);
G_191 = J.Get(self, N.G, ref S[830]);
_ = J.M(self, N.wake, ref S[831]);
_ = J.M(self, N.gather, ref S[832]);
_ = J.M(J.Get(G_191, N.story, ref S[833]), N.scene, ref S[834], J.A(J.A("marl", "That was a person! A girl stood right here on this hill and shouted, \"Is anybody there?\" For a day and a night, by the sound of it.", "And nobody answered. You used to be able to hear a pin drop on Mistmere from up here. I was right down the hill, and I never heard a thing."), J.A("sedge", "It's that mole. A piece of the sun came down in the bottom field, and the mole dragged it down its hole to keep its feet warm.", "These hills haven't carried a sound since."), J.A("marl", "So she thought there was nobody left. She went south to look for them, into the darkest place there is."), J.A("ember", "That was Juniper! We've got to get that piece back, and then we've got to find her!")), J.F0((_34) => { _ = J.M(J.Get(G_191, N.ui, ref S[835]), N.banner, ref S[836], "nobody answered her", "The Long Downs", "Get the piece back from the mole");
_ = J.M(self, N.win, ref S[837], "voice", at_30((Val)((J.Xn(J.Get(M_world.DOWN_122, N.horn, ref S[838]), ref S[839]) + 9d)), (Val)((J.Zn(J.Get(M_world.DOWN_122, N.horn, ref S[840]), ref S[841]) + 12d)), 0d));
_ = J.M(self, N.back, ref S[842]);
return default(Val);
}));
return default(Val);
}
public static Val Downs_35_gather(Val self) { Val G_192 = J.Get(self, N.G, ref S[843]);
if (J.T(J.Get(J.Get(self, N.hare, ref S[844]), N.on, ref S[845]))) { _ = J.M(J.Get(self, N.hare, ref S[846]), N.leave, ref S[847], false);
}
_ = J.Set(J.Get(self, N.hare, ref S[849]), N.sp, ref S[850], 0d);
_ = J.M(J.Get(G_192, N.player, ref S[851]), N.teleport, ref S[852], at_30((Val)((J.Xn(J.Get(M_world.DOWN_122, N.horn, ref S[853]), ref S[854]) + 7d)), (Val)((J.Zn(J.Get(M_world.DOWN_122, N.horn, ref S[855]), ref S[856]) + 9d)), 0.3d), 2.6d);
_ = J.M(J.Get(J.Get(self, N.a, ref S[857]), N.marl, ref S[858]), N.stand, ref S[859], at_30((Val)((J.Xn(J.Get(M_world.DOWN_122, N.horn, ref S[860]), ref S[861]) + 4.6d)), (Val)((J.Zn(J.Get(M_world.DOWN_122, N.horn, ref S[862]), ref S[863]) + 5.4d)), 0d));
_ = J.M(J.Get(J.Get(self, N.a, ref S[864]), N.sedge, ref S[865]), N.stand, ref S[866], at_30((Val)((J.Xn(J.Get(M_world.DOWN_122, N.horn, ref S[867]), ref S[868]) + 7.5d)), (Val)((J.Zn(J.Get(M_world.DOWN_122, N.horn, ref S[869]), ref S[870]) + 4d)), 0d));
return default(Val);
}
public static Val Downs_35_back(Val self) { _ = J.M(J.Get(J.Get(self, N.a, ref S[871]), N.marl, ref S[872]), N.stand, ref S[873], J.Get(J.Get(self, N.spot, ref S[874]), N.marl, ref S[875]));
_ = J.M(J.Get(J.Get(self, N.a, ref S[876]), N.sedge, ref S[877]), N.stand, ref S[878], J.Get(J.Get(self, N.spot, ref S[879]), N.sedge, ref S[880]));
return default(Val);
}
public static Val Downs_35_hear(Val self) { Val G_193 = default(Val);
G_193 = J.Get(self, N.G, ref S[881]);
Val S_194 = J.Get(G_193, N.state, ref S[882]);
_ = J.Set(J.Get(self, N.S, ref S[884]), N.heard, ref S[885], 1d);
_ = J.M(G_193, N.save, ref S[886]);
_ = J.M(self, N.gather, ref S[887]);
_ = J.Set(self, N.ringT, ref S[888], 0.01d);
_ = M_audio.sfx_20((Val)("horn"), default(Val));
_ = J.M(J.Get(G_193, N.story, ref S[889]), N.scene, ref S[890], (Val)J.A0().Add(J.A("marl", "Shh! Listen! That's the horn! You can hear everything!")).Add(J.A("bram", "Hello? This is Bram, on Emberfall! Is that Juniper? I turned around! Tell her I turned around!")).Add(J.A("wren", "We heard you! We're all awake over here! Does anybody want a ferry ticket?")).Add(J.A("nell", "Speak up! I can hardly hear you!")).AddAll((J.T((J.NN(out Val t58, J.Get(S_194, N.wick, ref S[891])) ? J.Get(t58, N.met, ref S[892]) : default(Val))) ? J.A(J.A("agnes", "June? Juniper, is that you?")) : J.A())).AddAll((J.T((J.NN(out Val t59, J.Get(S_194, N.reed, ref S[893])) ? J.Get(t59, N.met, ref S[894]) : default(Val))) ? J.A(J.A("linnet", "I can hear eleven people! Twelve! Is she there?")) : J.A())).Add(J.A("marl", "That's everybody. That's everybody she was looking for, and she's gone where she can't hear a word of it.")).Add(J.A("sedge", "She didn't have a light with her. She didn't even have a coat.")), J.F0((_38) => { _ = J.M(J.Get(G_193, N.ui, ref S[895]), N.banner, ref S[896], "the hills can hear again", "The Long Downs", "You've never heard so many people talking at once");
_ = J.M(self, N.back, ref S[897]);
return default(Val);
}));
return default(Val);
}
public static Val Downs_35_at(Val self, Val who_195) { return (J.T(out Val t60, (J.NN(out Val t61, J.GetK(J.Get(self, N.a, ref S[898]), who_195)) ? J.Get(t61, N.pos, ref S[899]) : default(Val))) ? t60 : (J.T(J.GetK(J.Get(self, N.names, ref S[900]), who_195)) ? (J.T(out Val t62, J.Get(self, N.hornAt, ref S[901])) ? t62 : (Val)J.Set(self, N.hornAt, ref S[905], J.M(J.M(J.Get(self, N.hp, ref S[902]), N.clone, ref S[903]), N.add, ref S[904], (Val)new Three.Vector3(2d, 7d, 1d)))) : default(Val)));
}
public static Val Downs_35_onBoard(Val self) { _ = J.Set(self, N.kn, ref S[906], 0d);
if ((J.T(J.Get(J.Get(self, N.S, ref S[907]), N.hare, ref S[908])) && !J.T(J.Get(J.Get(self, N.said, ref S[909]), N.up, ref S[910])))) { _ = J.Set(J.Get(self, N.said, ref S[912]), N.up, ref S[913], 1d);
_ = J.M(self, N.call, ref S[914], "sedge", "She's awake! Nobody's ridden her in years! Hold on tight!", 5d);
}
return default(Val);
}
public static Val Downs_35_landed(Val self, Val far_196, Val drop_197) { Val G_198 = J.Get(self, N.G, ref S[915]);
double kites_199 = J.Gn(self, N.kn, ref S[916]);
_ = J.M(self, N.endKites, ref S[917]);
if (((J.N(far_196) < 45d) || J.T(kites_199))) { return default(Val);
}
double n_200 = Lib.Round(J.N(far_196));
bool best_201 = (n_200 > (J.T(out double t65, J.Gn(J.Get(self, N.S, ref S[920]), N.best, ref S[921])) ? t65 : 0d));
if (best_201) { _ = J.Set(J.Get(self, N.S, ref S[923]), N.best, ref S[924], n_200);
}
_ = J.M(J.Get(G_198, N.ui, ref S[925]), N.objective, ref S[926], string.Concat(J.S(n_200), " yards", (best_201 ? ". Your best yet" : "")), 3.5d);
if ((n_200 >= 90d)) { _ = J.M(self, N.win, ref S[927], "leap", J.M(J.M(v2_25, N.copy, ref S[928], J.Get(J.Get(self, N.hare, ref S[929]), N.pos, ref S[930])), N.add, ref S[931], J.M(v_24, N.set, ref S[932], (Lib.Sin(J.Gn(J.Get(self, N.hare, ref S[933]), N.yaw, ref S[934])) * 14d), 1d, (Lib.Cos(J.Gn(J.Get(self, N.hare, ref S[935]), N.yaw, ref S[936])) * 14d))));
} else if ((n_200 > 60d)) { _ = J.M(self, N.once, ref S[937], "near", "perrin", "I was counting that! I nearly ran out of numbers!", 4d);
}

return default(Val);
}
public static Val Downs_35_endKites(Val self) { if ((J.T(J.Get(self, N.kn, ref S[938])) && !J.T(J.M(self, N.done, ref S[939], "kites")))) { if ((J.Gn(self, N.kn, ref S[941]) > 2d)) { _ = J.M(J.Get(J.Get(self, N.G, ref S[942]), N.ui, ref S[943]), N.hint, ref S[944], string.Concat(J.S(J.Get(self, N.kn, ref S[945])), " of 7 kites before you came down"), 3d);
}
}
_ = J.Set(self, N.kn, ref S[946], 0d);
{ Arr t67 = J.It(J.Get(self, N.kites, ref S[947])); for (int it67 = 0; it67 < t67.n; it67++) { Val k_202 = t67.a[it67];
{ _ = J.Set(k_202, N.got, ref S[948], 0d);
} } }
return default(Val);
}
public static Val Downs_35_kite(Val self, Val dt_203) { Val H_204 = J.Get(self, N.hare, ref S[949]);
Val pl_205 = J.Get(J.Get(self, N.G, ref S[950]), N.player, ref S[951]);
Val p_206 = (J.T(J.Get(H_204, N.on, ref S[952])) ? J.Get(H_204, N.pos, ref S[953]) : J.Get(pl_205, N.pos, ref S[954]));
Val air_207 = (J.T(J.Get(H_204, N.on, ref S[955])) ? J.Get(H_204, N.air, ref S[956]) : (Val)(!J.T(J.Get(pl_205, N.grounded, ref S[957]))));
if (((!J.T(air_207) && J.T(J.Get(self, N.kn, ref S[958]))) && !J.T(J.Get(H_204, N.on, ref S[959])))) { _ = J.M(self, N.endKites, ref S[960]);
}
{ Arr t68 = J.It(J.Get(self, N.kites, ref S[961])); for (int it68 = 0; it68 < t68.n; it68++) { Val k_208 = t68.a[it68];
{ double bob_209 = (Lib.Sin(J.N(J.Add((Val)((J.N(J.Get(self, N.t, ref S[962])) * 1.3d)), J.Get(k_208, N.i, ref S[963])))) * 1.1d);
_ = J.M(J.Get(J.Get(k_208, N.g, ref S[964]), N.position, ref S[965]), N.set, ref S[966], (J.Xn(J.Get(k_208, N.p, ref S[967]), ref S[968]) + (Lib.Sin(((J.N(J.Get(self, N.t, ref S[969])) * 0.7d) + (J.N(J.Get(k_208, N.i, ref S[970])) * 2d))) * 1.6d)), (J.Yn(J.Get(k_208, N.p, ref S[971]), ref S[972]) + bob_209), J.Z(J.Get(k_208, N.p, ref S[973]), ref S[974]));
_ = J.M(J.Get(J.Get(k_208, N.g, ref S[975]), N.rotation, ref S[976]), N.set, ref S[977], (-0.35d), ((Lib.Sin(J.N(J.Add((Val)((J.N(J.Get(self, N.t, ref S[978])) * 0.6d)), J.Get(k_208, N.i, ref S[979])))) * 0.4d) + 2.4d), ((Lib.Sin(J.N(J.Add((Val)((J.N(J.Get(self, N.t, ref S[980])) * 1.7d)), J.Get(k_208, N.i, ref S[981])))) * 0.2d) + (J.N(J.Get(k_208, N.got, ref S[982])) * 0d)));
if (((J.N(J.Get(k_208, N.got, ref S[984])) > 0d) && !J.T(J.M(self, N.done, ref S[985], "kites")))) { _ = J.Set(J.Tmp(out Val t69, J.Get(J.Get(k_208, N.g, ref S[986]), N.rotation, ref S[987])), N.y, ref S[990], (J.Yn(t69, ref S[988]) + (J.N(J.Get(self, N.t, ref S[989])) * 9d)));
}
if (((J.T(air_207) && !J.T(J.Get(k_208, N.got, ref S[991]))) && (J.N(J.M(J.M(v_24, N.copy, ref S[1000], J.Get(J.Get(k_208, N.g, ref S[1001]), N.position, ref S[1002])), N.distanceTo, ref S[1003], J.M(v2_25, N.set, ref S[1004], J.X(p_206, ref S[1005]), (J.Yn(p_206, ref S[1006]) + 1.5d), J.Z(p_206, ref S[1007])))) < 6.2d))) { _ = J.Set(k_208, N.got, ref S[1008], 1d);
_ = (J.N(J.Set(self, N.kn, ref S[1010], J.Gn(self, N.kn, ref S[1009]) + 1d)) - 1d);
_ = M_audio.bell_26(J.At(J.A(0d, 4d, 7d, 12d, 16d, 19d, 24d), Lib.Min(6d, (J.Gn(self, N.kn, ref S[1011]) - 1d))), 0.8d);
_ = M_audio.sfx_20((Val)("mote"), default(Val));
_ = M_input.rumble_8(0.4d, 0.4d, 100d);
_ = M_fx.burst_22(J.Get(J.Get(k_208, N.g, ref S[1012]), N.position, ref S[1013]), J.O(L19, 30d, 16773312d, 8d, 0.7d, 0.5d));
_ = J.M(J.Get(J.Get(self, N.G, ref S[1014]), N.motes, ref S[1015]), N.add, ref S[1016], J.M(J.Get(J.Get(k_208, N.g, ref S[1017]), N.position, ref S[1018]), N.clone, ref S[1019]), false);
if (J.T(J.Get(H_204, N.on, ref S[1020]))) { _ = J.Set(H_204, N.vy, ref S[1021], 15d);
Val nx_210 = J.GetK(J.Get(self, N.kites, ref S[1022]), J.Add(J.Get(k_208, N.i, ref S[1023]), (Val)((J.T(out double t70, J.Gn(H_204, N.kdir, ref S[1024])) ? t70 : 1d))));
_ = J.Set(H_204, N.sp, ref S[1026], Lib.Max(27d, Lib.Min(J.N(J.Get(H_204, N.sp, ref S[1025])), 34d)));
if ((J.T(nx_210) && !J.T(J.Get(nx_210, N.got, ref S[1027])))) { _ = J.Set(H_204, N.vy, ref S[1032], J.M(self, N.arc, ref S[1028], J.Get(H_204, N.pos, ref S[1029]), J.Get(nx_210, N.p, ref S[1030]), J.Get(H_204, N.sp, ref S[1031])));
}
_ = (J.T(out Val t71, J.Get(H_204, N.from, ref S[1033])) ? t71 : (Val)J.Set(H_204, N.from, ref S[1036], J.M(J.Get(H_204, N.pos, ref S[1034]), N.clone, ref S[1035])));
if ((J.T(nx_210) && !J.T(J.Get(nx_210, N.got, ref S[1037])))) { double w_211 = Lib.Atan2((J.Xn(J.Get(nx_210, N.p, ref S[1038]), ref S[1039]) - J.Xn(J.Get(H_204, N.pos, ref S[1040]), ref S[1041])), (J.Zn(J.Get(nx_210, N.p, ref S[1042]), ref S[1043]) - J.Zn(J.Get(H_204, N.pos, ref S[1044]), ref S[1045])));
if ((Math.Abs(wrap_27((w_211 - J.Gn(H_204, N.yaw, ref S[1047])))) < 1.2d)) { _ = J.Set(H_204, N.yaw, ref S[1050], (J.Gn(H_204, N.yaw, ref S[1048]) + (wrap_27((w_211 - J.Gn(H_204, N.yaw, ref S[1049]))) * 0.7d)));
}
}
}
if ((J.Gn(self, N.kn, ref S[1052]) > 1d)) { _ = J.M(J.Get(J.Get(self, N.G, ref S[1053]), N.ui, ref S[1054]), N.objective, ref S[1055], string.Concat(J.S(J.Get(self, N.kn, ref S[1056])), " / 7"), 1.6d);
}
if ((J.Gn(self, N.kn, ref S[1057]) == 7d)) { _ = M_audio.sfx_20((Val)("fanfare"), default(Val));
_ = J.M(self, N.call, ref S[1058], "perrin", "You got every single one! Can you do it backwards?", 5d);
_ = J.M(self, N.win, ref S[1059], "kites", (J.T(J.Get(H_204, N.on, ref S[1060])) ? J.M(v2_25, N.set, ref S[1061], (J.Xn(J.Get(H_204, N.pos, ref S[1062]), ref S[1063]) + (Lib.Sin(J.Gn(H_204, N.yaw, ref S[1064])) * 20d)), (J.Yn(J.Get(H_204, N.pos, ref S[1065]), ref S[1066]) + 1d), (J.Zn(J.Get(H_204, N.pos, ref S[1067]), ref S[1068]) + (Lib.Cos(J.Gn(H_204, N.yaw, ref S[1069])) * 20d))) : J.Get(pl_205, N.pos, ref S[1070])));
}
}
} } }
if (((J.T(J.Get(H_204, N.on, ref S[1071])) && J.T(J.Get(H_204, N.air, ref S[1072]))) && (J.Gn(self, N.kn, ref S[1073]) == 0d))) { _ = J.Set(H_204, N.kdir, ref S[1076], ((Lib.Cos((J.Gn(H_204, N.yaw, ref S[1075]) - Lib.Atan2((-1d), (-0.1d)))) > 0d) ? 1d : (-1d)));
}
return default(Val);
}
public static Val Downs_35_arc(Val self, Val p_212, Val q_213, Val sp_214) { double T_215 = Lib.Max(0.5d, (Lib.Hypot((J.Xn(q_213, ref S[1077]) - J.Xn(p_212, ref S[1078])), (J.Zn(q_213, ref S[1079]) - J.Zn(p_212, ref S[1080]))) / J.N(sp_214)));
double lo_216 = 0d;
double hi_217 = 40d;
{ double i_218 = 0d;
for (; (i_218 < 18d); i_218++) { { double u_219 = ((lo_216 + hi_217) / 2d);
double up_220 = Lib.Min(T_215, (u_219 / 19d));
double dn_221 = (T_215 - up_220);
double y_222 = (((u_219 * up_220) - ((9.5d * up_220) * up_220)) - ((7d * dn_221) * dn_221));
if ((((J.Yn(p_212, ref S[1083]) + 1.5d) + y_222) < J.Yn(q_213, ref S[1084]))) { _ = (lo_216 = u_219);
} else { _ = (hi_217 = u_219);
}
} } }
return (Val)(hi_217);
}
public static Val Downs_35_lines(Val self, Val id_223) { Val S_224 = J.Get(self, N.S, ref S[1085]);
if (!J.T(J.Get(S_224, N.open, ref S[1086]))) { return J.GetK(J.O(L4, J.M(self, N.pick, ref S[1087], id_223, J.A(J.A("Sorry, did you say something? No? I've been listening for three years, and I haven't heard a thing.", "You can usually hear everything from up here. You could hear the sea, and people arguing three islands away. Now it's just silent."), J.A("There's something running around out there. It looks like it's shouting, but I can't hear it at all. If you could catch it, maybe we'd find out what it's saying."))), J.M(self, N.pick, ref S[1088], id_223, J.A(J.A("My kites got stuck up in the sky. I've decided I like them there.", "If you jumped off that hill fast enough, I bet you could hit all seven in one go. I've thought about this a lot."))), (J.T(J.Get(J.Get(self, N.S, ref S[1089]), N.hare, ref S[1090])) ? J.M(self, N.pick, ref S[1091], id_223, J.A(J.A("Hold on tight going downhill to pick up speed, then let her jump at the top. That's all there is to it."), J.A("She's never thrown anybody off. A few people have let go, though."))) : J.A("You see that hill with ears? That's not a hill. That's Thistle.", "She lay down when everything went quiet, and nobody's been brave enough to wake her. I think you'd have to jump on her."))), id_223);
}
return J.GetK(J.O(L4, (!J.T(J.Get(S_224, N.mole, ref S[1092])) ? J.A("All this time, that was a person out there. And I told everybody it was the wind.", "Get that piece out of the mole's hole, and these hills will carry again. Then we can at least tell her we're here.") : J.M(self, N.pick, ref S[1093], id_223, J.A(J.A("I can hear everything again! Somebody in Highwick's burning a pie, and somebody out at sea is singing completely out of tune.", "It's wonderful. I haven't slept for days, and I don't care."), J.A("Juniper went south, past Duskmoor. Every night before bed I listen out in that direction, just in case.")))), J.M(self, N.pick, ref S[1094], id_223, J.A(J.A((("Your best jump so far is " + J.S((J.T(out double t72, J.Gn(S_224, N.best, ref S[1095])) ? t72 : 0d))) + " yards. I wrote it on my arm so I won't forget.")), J.A("When I'm ten I'm going to try that jump myself. Sedge says I have to wait until I'm eleven, but we'll see."))), (J.T(J.Get(S_224, N.mole, ref S[1096])) ? J.M(self, N.pick, ref S[1097], id_223, J.A(J.A("Look at that field! The grass is growing back, and there isn't a single hole in it."), J.A("Thistle likes you. She ate my hat, but she likes you."))) : J.A("That mole's the size of my cottage. It's dug up the bottom field four times, and it's got your piece of the sun down there for a foot warmer.", "Moles have soft heads, though. If somebody landed on it from high enough up, I don't think it'd come back. I'm just saying."))), id_223);
}
public static Val Downs_35_board(Val self, Val p_225) { Val H_226 = default(Val);
H_226 = J.Get(self, N.hare, ref S[1098]);
if ((((J.N(J.Get(H_226, N.off, ref S[1100])) <= 0d) && (Lib.Hypot((J.Xn(p_225, ref S[1107]) - J.Xn(J.Get(H_226, N.pos, ref S[1108]), ref S[1109])), (J.Zn(p_225, ref S[1110]) - J.Zn(J.Get(H_226, N.pos, ref S[1111]), ref S[1112]))) < 3.6d)) && (Math.Abs((J.Yn(p_225, ref S[1116]) - J.Yn(J.Get(H_226, N.pos, ref S[1117]), ref S[1118]))) < 4d))) { return J.O(L20, string.Concat("<span class=\"btn x\">X</span> ", (J.T(J.Get(H_226, N.asleep, ref S[1119])) ? "Wake her" : "Climb on")), J.F0((_47) => J.M(H_226, N.board, ref S[1120])));
}
return Val.Null;
}
public static Val Downs_35_cast(Val self, Val kind_227) { return (J.T(out Val t73, (Val)(J.Eq(J.Get(J.Get(self, N.G, ref S[1121]), N.level, ref S[1122]), (Val)("down")))) ? J.M(J.Get(self, N.hare, ref S[1123]), N.cast, ref S[1124], kind_227) : t73);
}
public static Val Downs_35_pound(Val self, Val p_228) { if ((J.Eq(J.Get(J.Get(self, N.G, ref S[1125]), N.level, ref S[1126]), (Val)("down")) && (Lib.Hypot((J.Xn(J.Get(J.Get(self, N.mo, ref S[1135]), N.p, ref S[1136]), ref S[1137]) - J.Xn(p_228, ref S[1138])), (J.Zn(J.Get(J.Get(self, N.mo, ref S[1139]), N.p, ref S[1140]), ref S[1141]) - J.Zn(p_228, ref S[1142]))) < 5d))) { _ = J.M(self, N.moleHurt, ref S[1143], 1d);
}
return default(Val);
}
public static Val Downs_35_lights(Val self) { return J.A();
}
public static Val Downs_35_next(Val self) { Val S_229 = J.Get(self, N.S, ref S[1144]);
if (!J.T(J.Get(S_229, N.hare, ref S[1145]))) { return J.O(L21, "Jump on the sleeping hare", J.Get(J.Get(self, N.hare, ref S[1146]), N.pos, ref S[1147]), "down");
}
if (!J.T(J.Get(S_229, N.open, ref S[1148]))) { return J.O(L21, "Run down the voice", J.Get(J.Get(self, N.vs, ref S[1149]), N.p, ref S[1150]), "down");
}
if (!J.T(J.Get(S_229, N.mole, ref S[1151]))) { return J.O(L21, "Get the piece back from the mole", J.Get(J.Get(self, N.mo, ref S[1152]), N.p, ref S[1153]), "down");
}
if (!J.T(J.M(self, N.done, ref S[1154], "kites"))) { return J.O(L21, "Fly through the seven kites", J.Get(J.At(J.Get(self, N.kites, ref S[1155]), 0d), N.p, ref S[1156]), "down");
}
return Val.Null;
}
public static Val Downs_35_update(Val self, Val dt_230) { Val pl_233 = default(Val);
Val G_231 = J.Get(self, N.G, ref S[1157]);
Val S_232 = J.Get(self, N.S, ref S[1158]);
pl_233 = J.Get(G_231, N.player, ref S[1159]);
if (!J.T(J.M(self, N.tick, ref S[1160], dt_230))) { if (J.T(J.Get(J.Get(self, N.hare, ref S[1161]), N.on, ref S[1162]))) { _ = J.M(J.Get(self, N.hare, ref S[1163]), N.leave, ref S[1164], false);
}
return default(Val);
}
if (!J.Eq(J.Get(G_231, N.level, ref S[1165]), (Val)("down"))) { return default(Val);
}
_ = J.M(J.Get(J.Get(self, N.wm, ref S[1166]), N.color, ref S[1167]), N.lerp, ref S[1168], (Val)new Three.Color((J.T(J.Get(S_232, N.open, ref S[1169])) ? 16766088d : 2894904d)), Lib.Min(1d, J.N(dt_230)));
_ = J.M(J.Get(self, N.hare, ref S[1170]), N.update, ref S[1171], dt_230);
Val fast_234 = (J.T(out Val t74, J.Get(J.Get(self, N.hare, ref S[1172]), N.on, ref S[1173])) ? (Val)((J.N(J.Get(J.Get(self, N.hare, ref S[1176]), N.sp, ref S[1177])) > 9d)) : t74);
if ((J.T(fast_234) || (J.Gn(pl_233, N.dodgeT, ref S[1179]) > 0d))) { _ = J.M(self, N.smash, ref S[1180], (J.T(fast_234) ? J.Get(J.Get(self, N.hare, ref S[1181]), N.pos, ref S[1182]) : J.Get(pl_233, N.pos, ref S[1183])), 1.7d);
}
if (J.T(fast_234)) { { Arr t75 = J.It(J.Get(G_231, N.gloomlings, ref S[1184])); for (int it75 = 0; it75 < t75.n; it75++) { Val g_235 = t75.a[it75];
{ if ((((!J.T(J.Get(g_235, N.dead, ref S[1185])) && (Lib.Hypot((J.Xn(J.Get(g_235, N.pos, ref S[1196]), ref S[1197]) - J.Xn(J.Get(J.Get(self, N.hare, ref S[1198]), N.pos, ref S[1199]), ref S[1200])), (J.Zn(J.Get(g_235, N.pos, ref S[1201]), ref S[1202]) - J.Zn(J.Get(J.Get(self, N.hare, ref S[1203]), N.pos, ref S[1204]), ref S[1205]))) < 2.6d)) && (Math.Abs((J.Yn(J.Get(g_235, N.pos, ref S[1211]), ref S[1212]) - J.Yn(J.Get(J.Get(self, N.hare, ref S[1213]), N.pos, ref S[1214]), ref S[1215]))) < 3d)) && !J.Gt(J.Get(g_235, N.hareT, ref S[1218]), J.Get(G_231, N.time, ref S[1219])))) { _ = J.Set(g_235, N.hareT, ref S[1221], J.Add(J.Get(G_231, N.time, ref S[1220]), (Val)(0.6d)));
_ = J.M(g_235, N.damage, ref S[1222], 3d, J.Get(J.Get(self, N.hare, ref S[1223]), N.pos, ref S[1224]), G_231, 16d, true);
_ = M_input.rumble_8(0.5d, 0.3d, 80d);
}
} } }
}
_ = J.M(J.Get(self, N.ck, ref S[1225]), N.forEach, ref S[1226], J.F2((_53, c_236, i_237) => { if (((!J.T(J.Get(c_236, N.on, ref S[1227])) && (J.N(J.Set(c_236, N.t, ref S[1231], J.Add(J.Get(c_236, N.t, ref S[1230]), dt_230))) > 40d)) && (Lib.Hypot((J.Xn(c_236, ref S[1238]) - J.Xn(J.Get(pl_233, N.pos, ref S[1239]), ref S[1240])), (J.Zn(c_236, ref S[1241]) - J.Zn(J.Get(pl_233, N.pos, ref S[1242]), ref S[1243]))) > 50d))) { _ = J.Set(c_236, N.on, ref S[1244], true);
_ = J.M(self, N.setClock, ref S[1245], c_236, i_237);
}
return default(Val);
}));
_ = J.M(self, N.voice, ref S[1246], dt_230);
_ = J.M(self, N.kite, ref S[1247], dt_230);
_ = J.M(self, N.mole, ref S[1248], dt_230);
if (((J.Gn(self, N.openT, ref S[1250]) > 0d) && (J.Set(self, N.openT, ref S[1254], (J.Gn(self, N.openT, ref S[1253]) - J.N(dt_230))) <= 0d))) { if ((J.T(J.Get(G_231, N.celeb, ref S[1255])) || (J.T(J.Get(J.Get(self, N.hare, ref S[1256]), N.air, ref S[1257])) && J.T(J.Get(J.Get(self, N.hare, ref S[1258]), N.on, ref S[1259]))))) { _ = J.Set(self, N.openT, ref S[1260], 0.1d);
} else { _ = J.M(self, N.open, ref S[1261]);
}
}
if ((J.Eq(J.Get(S_232, N.heard, ref S[1262]), (Val)(0d)) && (J.Set(self, N.hearT, ref S[1266], ((J.NN(out Val t77, J.Get(self, N.hearT, ref S[1265])) ? J.N(t77) : 3d) - J.N(dt_230))) <= 0d))) { if (((((J.T(J.Get(G_231, N.celeb, ref S[1267])) || J.T(J.Get(G_231, N.cut, ref S[1268]))) || J.T(J.M(J.Get(G_231, N.ui, ref S[1269]), N.dialogueActive, ref S[1270]))) || (J.T(J.Get(J.Get(self, N.hare, ref S[1271]), N.air, ref S[1272])) && J.T(J.Get(J.Get(self, N.hare, ref S[1273]), N.on, ref S[1274])))) || (!J.T(J.Get(pl_233, N.grounded, ref S[1275])) && !J.T(J.Get(J.Get(self, N.hare, ref S[1276]), N.on, ref S[1277]))))) { _ = J.Set(self, N.hearT, ref S[1278], 0.2d);
} else { _ = J.M(self, N.hear, ref S[1279]);
}
}
if (J.T(J.Get(S_232, N.mole, ref S[1280]))) { _ = J.Set(self, N.ringT, ref S[1282], (J.N((J.T(out Val t78, J.Get(self, N.ringT, ref S[1281])) ? t78 : (Val)(0d))) - J.N(dt_230)));
if ((J.N(J.Get(self, N.ringT, ref S[1284])) <= 0d)) { _ = J.Set(self, N.ringT, ref S[1285], 1.1d);
Val r_238 = J.At(J.M(J.Get(self, N.rings, ref S[1286]), N.sort, ref S[1287], J.F2((_54, a_239, b_240) => (Val)((J.N(J.Get(b_240, N.t, ref S[1288])) - J.N(J.Get(a_239, N.t, ref S[1289])))))), 0d);
_ = J.Set(r_238, N.t, ref S[1290], 0d);
_ = J.Set(J.Get(r_238, N.r, ref S[1292]), N.visible, ref S[1293], true);
}
}
{ Arr t80 = J.It(J.Get(self, N.rings, ref S[1294])); for (int it80 = 0; it80 < t80.n; it80++) { Val r_241 = t80.a[it80];
{ if (J.T(J.Get(J.Get(r_241, N.r, ref S[1295]), N.visible, ref S[1296]))) { _ = J.Set(r_241, N.t, ref S[1298], J.Add(J.Get(r_241, N.t, ref S[1297]), dt_230));
_ = J.M(J.Get(J.Get(r_241, N.r, ref S[1299]), N.scale, ref S[1300]), N.setScalar, ref S[1301], (4d + (J.N(J.Get(r_241, N.t, ref S[1302])) * 17d)));
_ = J.Set(J.Get(J.Get(r_241, N.r, ref S[1306]), N.material, ref S[1307]), N.opacity, ref S[1308], (0.35d * Lib.Max(0d, (1d - (J.N(J.Get(r_241, N.t, ref S[1305])) / 4.2d)))));
if ((J.N(J.Get(r_241, N.t, ref S[1310])) > 4.2d)) { _ = J.Set(J.Get(r_241, N.r, ref S[1312]), N.visible, ref S[1313], false);
}
}
} } }
_ = J.M(J.Get(J.Get(self, N.hg, ref S[1314]), N.scale, ref S[1315]), N.setScalar, ref S[1316], (J.T(J.Get(S_232, N.open, ref S[1317])) ? (6d + Lib.Sin((J.N(J.Get(self, N.t, ref S[1318])) * 3d))) : 0.01d));
if (((J.T(J.Get(S_232, N.mole, ref S[1319])) && !J.Eq(J.Get(S_232, N.heard, ref S[1320]), (Val)(0d))) && !J.T(J.M(J.Get(G_231, N.ui, ref S[1321]), N.dialogueActive, ref S[1322])))) { _ = J.Set(self, N.farT, ref S[1324], ((J.NN(out Val t83, J.Get(self, N.farT, ref S[1323])) ? J.N(t83) : 25d) - J.N(dt_230)));
if ((J.Gn(self, N.farT, ref S[1326]) <= 0d)) { _ = J.Set(self, N.farT, ref S[1327], (38d + (Lib.Random() * 25d)));
Val L_242 = J.A(J.A("Bram", "I've just put the kettle on, if anyone wants a cup of tea!"), J.A("Wren", "That lantern was only borrowed, you know! I want it back!"), J.A("Nell", "I can hear you frowning from all the way over here!"), J.A("Moss", "Good night, everyone! Yes, I know it's lunchtime!"));
if (J.T((J.NN(out Val t84, J.Get(J.Get(G_231, N.state, ref S[1328]), N.wick, ref S[1329])) ? J.Get(t84, N.open, ref S[1330]) : default(Val)))) { _ = J.M(L_242, N.push, ref S[1331], J.A("Tully", "Who took all the seeded rolls?"), J.A("Fitch", "They can all hear me! I can say anything I want! Bottom!"));
}
if (J.T((J.NN(out Val t85, J.Get(J.Get(G_231, N.state, ref S[1332]), N.reed, ref S[1333])) ? J.Get(t85, N.open, ref S[1334]) : default(Val)))) { _ = J.M(L_242, N.push, ref S[1335], J.A("Linnet", "Every boat's home tonight!"), J.A("Cobb", "The boat isn't leaking! It's meant to do that!"));
}
Val t86 = J.At(L_242, Math.Floor((Lib.Random() * J.Len(L_242))));
Val w_243 = J.At(t86, 0d);
Val l_244 = J.At(t86, 1d);
_ = J.M(J.Get(G_231, N.ui, ref S[1336]), N.call, ref S[1337], (J.S(w_243) + ", on the wind"), l_244, 4d);
}
}
if ((((!J.T(J.Get(J.Get(self, N.said, ref S[1338]), N.hi, ref S[1339])) && (Lib.Hypot((J.Xn(J.Get(pl_233, N.pos, ref S[1350]), ref S[1351]) - J.Xn(J.Get(J.Get(self, N.spot, ref S[1352]), N.marl, ref S[1353]), ref S[1354])), (J.Zn(J.Get(pl_233, N.pos, ref S[1355]), ref S[1356]) - J.Zn(J.Get(J.Get(self, N.spot, ref S[1357]), N.marl, ref S[1358]), ref S[1359]))) < 20d)) && J.T(J.Get(pl_233, N.grounded, ref S[1360]))) && !J.T(J.Get(S_232, N.open, ref S[1361])))) { _ = J.M(self, N.once, ref S[1362], "hi", "marl", "Speak up, I can't hear you! Oh, you didn't say anything? Good. I thought I'd gone deaf again.", 5d);
}
return default(Val);
}
public static double wrap_27(double a_37) => Lib.Atan2(Lib.Sin(a_37), Lib.Cos(a_37));
public static Val rng_28(double s_38) => J.F0((_57) => (Val)(((s_38 = ((s_38 * 16807d) % 2147483647d)) / 2147483647d)));
public static Val at_30(Val x_39, Val z_40, double up_41) => (Val)new Three.Vector3(J.Add(J.X(M_world.DOWN_122, ref S[1363]), x_39), ((J.Yn(M_world.DOWN_122, ref S[1364]) + M_world.downH_123(x_39, z_40)) + up_41), J.Add(J.Z(M_world.DOWN_122, ref S[1365]), z_40));
public static Val on_36(Val x_245, Val z_246) => (Val)new Three.Vector3(J.Add(J.X(M_world.DOWN_122, ref S[1366]), x_245), J.Y(M_world.DOWN_122, ref S[1367]), J.Add(J.Z(M_world.DOWN_122, ref S[1368]), z_246));
}
}
