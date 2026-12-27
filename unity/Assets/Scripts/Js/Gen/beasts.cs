// Written by unity/tools/translate from src/beasts.js. Do not edit: change the browser game and run the tool again.
#pragma warning disable
using System;
using Unity.IL2CPP.CompilerServices;

namespace Wisp.Js {
[Il2CppSetOption(Option.NullChecks, false), Il2CppSetOption(Option.ArrayBoundsChecks, false)]
public static class M_beasts {
static readonly Site[] S = new Site[1278];
static readonly Lit L0 = new Lit(N.pup, N.puff, N.hop, N.moth, N.skit);
static readonly Lit L1 = new Lit(N.grain, N.emissive);
static readonly Lit L2 = new Lit(N.vertexColors);
static readonly Lit L3 = new Lit(N.obj, N.tick);
static readonly Lit L4 = new Lit(N.vertexColors, N.side, N.transparent, N.opacity);
static readonly Lit L5 = new Lit(N.sentinel, N.shade, N.wyrm, N.hawk, N.choir, N.sporeking, N.maw, N.daub, N.king, N.hornback, N.masquer, N.tusker, N.ram, N.leviathan, N.haywarden, N.rumbleback, N.warden, N.thornmother, N.golem, N.toad, N.ringhorn, N.hauler);
static readonly Lit L6 = new Lit(N.emissive, N.tex);
static readonly Lit L7 = new Lit(N.tex);
static readonly Lit L8 = new Lit(N.legs, N.torso, N.eye, N.door, N.bMat);
static readonly Lit L9 = new Lit(N.body, N.headM, N.eyes);
static readonly Lit L10 = new Lit(N.head);
static readonly Lit L11 = new Lit(N.wings);
static readonly Lit L12 = new Lit(N.stalk, N.capMesh);
static readonly Lit L13 = new Lit(N.lower, N.lid);
static readonly Lit L14 = new Lit(N.arms, N.legs, N.eyes);
static readonly Lit L15 = new Lit(N.horns, N.legs, N.eyes);
static readonly Lit L16 = new Lit(N.arms, N.mask, N.eyes);
static readonly Lit L17 = new Lit(N.tusks, N.eyes);
static readonly Lit L18 = new Lit(N.head, N.legs, N.eyes);
static readonly Lit L19 = new Lit(N.inner, N.shell, N.eyes);
static readonly Lit L20 = new Lit(N.stem, N.head, N.petals);
static readonly Lit L21 = new Lit(N.legs, N.arms, N.body);
static readonly Lit L22 = new Lit(N.chim, N.wheels, N.eyes);
static readonly Lit L23 = new Lit(N.color);
public static double TAU_5;
public static readonly Cls Sculpt_13 = new Cls("Sculpt");
public static Val eyeBall_15;
public static Val glint_16;
public static Val FRIENDS_18;
public static Val BEASTS_24;
static Arr kept10;
static Arr kept11;
static Arr kept12;
static Arr kept13;
static Arr kept14;
static Arr kept15;
static Arr kept16;
static Arr kept17;
static Arr kept18;
static Arr kept19;
static Arr kept20;
static Arr kept21;
static Arr kept22;
static Arr kept23;
static Arr kept24;
static Arr kept25;
static Arr kept26;
static Arr kept27;
static Arr kept28;
static Arr kept29;
static Arr kept30;
static Arr kept31;
static Arr kept32;
static Arr kept33;
static Arr kept34;
static Arr kept35;
static Arr kept36;
static Arr kept37;
static Arr kept38;
static Arr kept39;
static Val V_3_c; public static Val V_3_v { get { if (!J.NN(V_3_c)) V_3_c = J.F3((_, a0, a1, a2) => V_3(a0, a1, a2)); return V_3_c; } }
static Val egg_8_c; public static Val egg_8_v { get { if (!J.NN(egg_8_c)) egg_8_c = J.F6((_, a0, a1, a2, a3, a4, a5) => egg_8(J.N(a0), J.N(a1), J.N(a2), a3, a4, a5)); return egg_8_c; } }
internal static bool begun;
// As before the first start: nothing of the last one is held on to.
public static void Again() { begun = false; TAU_5 = default(double); eyeBall_15 = default(Val); glint_16 = default(Val); FRIENDS_18 = default(Val); BEASTS_24 = default(Val); }
public static void Init() { if (begun) return; begun = true;
M_shaders.Init();
Main();
}
static Val Main() { Val self = default(Val);
TAU_5 = (Math.PI * 2d);
Sculpt_13.Setup(default(Val));
Sculpt_13.ctor = (Fn)J.F0(Sculpt_13_ctor).o;
Sculpt_13.Method(N.add, J.F5(Sculpt_13_add));
Sculpt_13.Method(N.put, J.F3(Sculpt_13_put));
Sculpt_13.Method(N.pair, J.F1(Sculpt_13_pair));
Sculpt_13.Method(N.shag, J.FN(Sculpt_13_shag));
Sculpt_13.Method(N.geo, J.F0(Sculpt_13_geo));
Sculpt_13.Method(N.mesh, J.F3(Sculpt_13_mesh));
eyeBall_15 = egg_8(1d, 1.15d, 0.5d, Val.Null, 14d, default(Val));
glint_16 = egg_8(1d, 1d, 0.5d, Val.Null, 8d, default(Val));
FRIENDS_18 = J.O(L0, J.F0((self11) => { Val m_164 = default(Val);
Val s_165 = default(Val);
double O_166 = default(double);
double K_167 = default(double);
double D_168 = default(double);
Val bel_169 = default(Val);
Val tm_171 = default(Val);
Val hd_172 = default(Val);
Val h_173 = default(Val);
Val ears_174 = default(Val);
Val g_163 = (Val)new Three.Group();
m_164 = skin_7(J.O(L1, 3d, 1838084d));
s_165 = J.New((Val)Sculpt_13);
O_166 = 15764036d;
K_167 = 16769716d;
D_168 = 12079658d;
bel_169 = mix_14(K_167, O_166);
_ = J.M(s_165, N.add, ref S[66], egg_8(0.27d, 0.26d, 0.36d, default(Val), default(Val), default(Val)), J.F1((_12, v_175) => J.C(bel_169, ((J.Yn(v_175, ref S[67]) + 0.12d) * 5d))), J.A(0d, 0.36d, (-0.08d)));
_ = J.M(s_165, N.pair, ref S[68], J.F1((_13, e_176) => { { Arr t4 = (kept10 ??= J.It(J.A(0.14d, (-0.28d)))); for (int it4 = 0; it4 < t4.n; it4++) { Val z_177 = t4.a[it4];
{ _ = J.M(s_165, N.add, ref S[69], tube_10(J.A(J.A(0d, 0.12d, 0d), J.A(0d, (-0.06d), 0.01d), J.A(0d, (-0.17d), 0.05d)), J.A(0.1d, 0.085d, 0.1d), 10d, 0d, default(Val)), J.F1((_14, v_178) => ((J.Yn(v_178, ref S[71]) < (-0.1d)) ? C_4((Val)(D_168)) : C_4((Val)(O_166)))), J.A((J.N(e_176) * 0.15d), 0.2d, z_177));
} } }
return default(Val);
}));
_ = J.MN(s_165, N.shag, ref S[72], J.L(J.A(0d, 0.5d, 0.12d), J.A(0.24d, 0.2d, 0.22d), 46d, 0.16d, 0.05d, K_167, 0.7d, J.F1((_15, u_179) => (Val)((J.Zn(u_179, ref S[74]) > (-0.3d))))));
Val tail_170 = J.New((Val)Sculpt_13);
_ = J.M(tail_170, N.add, ref S[75], tube_10(J.A(J.A(0d, 0d, 0d), J.A(0d, 0.14d, (-0.14d)), J.A(0d, 0.34d, (-0.12d)), J.A(0.02d, 0.52d, (-0.2d))), J.A(0.05d, 0.11d, 0.09d, 0.01d), 10d, 0d, default(Val)), J.F1((_16, v_180) => J.C(mix_14(O_166, 16770698d), ((J.Yn(v_180, ref S[76]) - 0.05d) * 2.6d))));
tm_171 = J.M(tail_170, N.mesh, ref S[77], (Val)new Three.MeshBasicMaterial(J.O(L2, true)), g_163, J.A(0d, 0.45d, (-0.4d)));
_ = J.M(s_165, N.mesh, ref S[78], m_164, g_163);
hd_172 = J.New((Val)Sculpt_13);
_ = J.M(hd_172, N.add, ref S[79], egg_8(0.31d, 0.27d, 0.27d, J.F1((_17, v_181) => { if ((J.Yn(v_181, ref S[81]) < 0d)) { _ = J.Set(v_181, N.x, ref S[84], (J.Xn(v_181, ref S[82]) * (1d + (J.Yn(v_181, ref S[83]) * (-0.35d)))));
}
return default(Val);
}), default(Val), default(Val)), O_166);
_ = J.M(hd_172, N.add, ref S[85], egg_8(0.15d, 0.115d, 0.15d, default(Val), default(Val), default(Val)), K_167, J.A(0d, (-0.08d), 0.23d));
_ = J.M(hd_172, N.add, ref S[86], egg_8(0.05d, 0.038d, 0.035d, Val.Null, 10d, default(Val)), 3810336d, J.A(0d, (-0.02d), 0.375d));
_ = J.M(hd_172, N.add, ref S[87], tube_10(J.A(J.A((-0.075d), (-0.09d), 0.345d), J.A((-0.035d), (-0.12d), 0.365d), J.A(0d, (-0.095d), 0.38d), J.A(0.035d, (-0.12d), 0.365d), J.A(0.075d, (-0.09d), 0.345d)), J.A(0.01d, 0.01d, 0.01d), 6d, 0d, default(Val)), 5910564d);
_ = J.M(hd_172, N.add, ref S[88], egg_8(0.07d, 0.09d, 0.03d, Val.Null, 10d, default(Val)), K_167, J.A(0d, 0.13d, 0.235d), J.A((-0.45d), 0d, 0d));
_ = J.M(hd_172, N.pair, ref S[89], J.F1((_18, e_182) => { _ = eye_17(hd_172, (J.N(e_182) * 0.135d), 0.035d, 0.235d, 0.052d, (J.N(e_182) * 0.35d));
_ = J.M(hd_172, N.add, ref S[90], egg_8(0.045d, 0.02d, 0.02d, Val.Null, 8d, default(Val)), K_167, J.A((J.N(e_182) * 0.13d), 0.135d, 0.225d));
return default(Val);
}));
h_173 = J.M(hd_172, N.mesh, ref S[91], m_164, g_163, J.A(0d, 0.68d, 0.24d));
ears_174 = J.M(J.A((-1d), 1d), N.map, ref S[92], J.F1((_19, e_183) => { Val q_184 = J.New((Val)Sculpt_13);
_ = J.M(q_184, N.add, ref S[93], tube_10(J.A(J.A(0d, 0d, 0d), J.A((J.N(e_183) * 0.1d), 0.05d, 0d), J.A((J.N(e_183) * 0.19d), (-0.08d), 0.02d), J.A((J.N(e_183) * 0.2d), (-0.24d), 0.05d)), J.A(0.05d, 0.09d, 0.1d, 0.05d), 10d, 0d, default(Val)), D_168, J.A(0d, 0d, 0d), J.A(0d, 0d, 0d), J.A(1d, 1d, 0.6d));
return J.M(q_184, N.mesh, ref S[94], m_164, h_173, J.A((J.N(e_183) * 0.19d), 0.18d, 0d));
}));
return J.O(L3, g_163, J.F2((self20, t_185, go_186) => { _ = J.Set(J.Get(tm_171, N.rotation, ref S[96]), N.z, ref S[97], (Lib.Sin((J.N(t_185) * 9d)) * (J.T(go_186) ? 0.5d : 0.35d)));
_ = J.Set(J.Get(h_173, N.rotation, ref S[99]), N.z, ref S[100], (Lib.Sin((J.N(t_185) * 0.9d)) * 0.12d));
_ = J.Set(J.Get(h_173, N.position, ref S[102]), N.y, ref S[103], (0.68d + (Lib.Sin((J.N(t_185) * 2.4d)) * 0.012d)));
_ = J.M(ears_174, N.forEach, ref S[104], J.F2((_21, q_187, i_188) => (Val)(J.Set(J.Get(q_187, N.rotation, ref S[106]), N.z, ref S[107], (((J.T(i_188) ? 1d : (-1d)) * Lib.Sin((J.N(t_185) * (J.T(go_186) ? 12d : 2.4d)))) * (J.T(go_186) ? 0.3d : 0.05d))))));
return default(Val);
}));
}), J.F0((self22) => { Val g_189 = default(Val);
Val s_191 = default(Val);
Val M_192 = default(Val);
Val q_194 = default(Val);
g_189 = (Val)new Three.Group();
Val m_190 = skin_7(J.O(L1, 3d, 788486d));
s_191 = J.New((Val)Sculpt_13);
M_192 = mix_14(5914156d, 10122320d);
_ = J.M(s_191, N.add, ref S[108], egg_8(0.44d, 0.4d, 0.42d, J.F2((_23, v_195, u_196) => { double d_197 = ((J.Yn(u_196, ref S[110]) < 0d) ? (1d - ((0.2d * J.Yn(u_196, ref S[111])) * J.Yn(u_196, ref S[112]))) : 1d);
_ = J.Set(v_195, N.x, ref S[114], (J.Xn(v_195, ref S[113]) * d_197));
_ = J.Set(v_195, N.z, ref S[116], (J.Zn(v_195, ref S[115]) * d_197));
if ((J.Yn(u_196, ref S[118]) < (-0.5d))) { _ = J.Set(v_195, N.y, ref S[120], (J.Yn(v_195, ref S[119]) * 0.82d));
}
double a_198 = Lib.Atan2(J.Xn(u_196, ref S[121]), J.Zn(u_196, ref S[122]));
double k_199 = Lib.Max(0d, (1d - (Math.Abs((J.Yn(u_196, ref S[123]) - 0.25d)) * 2.6d)));
_ = J.M(v_195, N.multiplyScalar, ref S[124], (1d + ((k_199 * 0.05d) * Lib.Sin((a_198 * 6d)))));
return default(Val);
}), default(Val), default(Val)), J.F1((_24, v_200) => J.C(M_192, ((J.Yn(v_200, ref S[125]) + 0.35d) * 1.5d))), J.A(0d, 0.42d, 0d));
_ = J.M(s_191, N.add, ref S[126], egg_8(0.3d, 0.19d, 0.1d, default(Val), default(Val), default(Val)), 13148280d, J.A(0d, 0.4d, 0.35d), J.A((-0.1d), 0d, 0d));
_ = J.M(s_191, N.pair, ref S[127], J.F1((_25, e_201) => { _ = J.M(s_191, N.add, ref S[128], egg_8(0.14d, 0.08d, 0.18d, default(Val), default(Val), default(Val)), 4862500d, J.A((J.N(e_201) * 0.2d), 0.07d, 0.12d));
_ = J.M(s_191, N.add, ref S[129], egg_8(0.09d, 0.14d, 0.09d, default(Val), default(Val), default(Val)), 8017984d, J.A((J.N(e_201) * 0.42d), 0.36d, 0.1d), J.A(0d, 0d, (J.N(e_201) * 0.5d)));
_ = eye_17(s_191, (J.N(e_201) * 0.12d), 0.46d, 0.42d, 0.055d, (J.N(e_201) * 0.25d));
_ = J.M(s_191, N.add, ref S[130], egg_8(0.045d, 0.028d, 0.02d, Val.Null, 8d, default(Val)), 14719610d, J.A((J.N(e_201) * 0.2d), 0.385d, 0.42d), J.A(0d, (J.N(e_201) * 0.4d), 0d));
return default(Val);
}));
_ = J.M(s_191, N.add, ref S[131], tube_10(J.A(J.A((-0.06d), 0.36d, 0.452d), J.A(0d, 0.33d, 0.456d), J.A(0.06d, 0.36d, 0.452d)), J.A(0.011d, 0.011d, 0.011d), 6d, 0d, default(Val)), 4860444d);
_ = J.M(s_191, N.mesh, ref S[132], m_190, g_189);
Val sp_193 = J.New((Val)Sculpt_13);
_ = J.M(sp_193, N.add, ref S[133], tube_10(J.A(J.A(0d, 0d, 0d), J.A(0.02d, 0.12d, 0d), J.A(0d, 0.22d, 0.01d)), J.A(0.028d, 0.022d, 0.018d), 8d, 0d, default(Val)), 6987850d);
{ Arr t9 = (kept11 ??= J.It(J.A(J.A((-1.05d), 0.26d), J.A(0.95d, 0.3d)))); for (int it9 = 0; it9 < t9.n; it9++) { Val a_202 = J.At(t9.a[it9], 0d);
Val l_203 = J.At(t9.a[it9], 1d);
{ _ = J.M(sp_193, N.add, ref S[134], blade_12(l_203, 0.17d, 0.35d, 0.35d), 9227352d, J.A(0d, 0.2d, 0d), J.A(0d, 0d, a_202));
} } }
_ = J.M(sp_193, N.add, ref S[135], egg_8(0.05d, 0.07d, 0.05d, Val.Null, 10d, default(Val)), 6990079d, J.A(0d, 0.27d, 0d));
q_194 = J.M(sp_193, N.mesh, ref S[136], m_190, g_189, J.A(0d, 0.78d, 0d));
return J.O(L3, g_189, J.F2((self26, t_204, go_205) => { _ = J.Set(J.Get(q_194, N.rotation, ref S[138]), N.z, ref S[139], (Lib.Sin((J.N(t_204) * 2.1d)) * 0.16d));
_ = J.Set(J.Get(q_194, N.rotation, ref S[141]), N.x, ref S[142], (Lib.Sin((J.N(t_204) * 1.5d)) * 0.1d));
double k_206 = (Lib.Sin((J.N(t_204) * (J.T(go_205) ? 14d : 2.6d))) * (J.T(go_205) ? 0.05d : 0.02d));
_ = J.M(J.Get(J.At(J.Get(g_189, N.children, ref S[143]), 0d), N.scale, ref S[144]), N.set, ref S[145], (1d - k_206), (1d + k_206), (1d - k_206));
_ = J.Set(J.Get(q_194, N.position, ref S[147]), N.y, ref S[148], (0.78d * (1d + k_206)));
return default(Val);
}));
}), J.F0((self27) => { Val s_209 = default(Val);
Val B_211 = default(Val);
Val q_213 = default(Val);
Val g_207 = (Val)new Three.Group();
Val m_208 = skin_7(J.O(L1, 3d, 1713200d));
s_209 = J.New((Val)Sculpt_13);
double W_210 = 16055295d;
B_211 = mix_14(11065588d, 16777215d);
_ = J.M(s_209, N.add, ref S[149], egg_8(0.27d, 0.29d, 0.26d, default(Val), default(Val), default(Val)), J.F1((_28, v_214) => J.C(B_211, ((J.Yn(v_214, ref S[150]) * 2d) + 0.6d))), J.A(0d, 0.42d, 0d));
_ = J.MN(s_209, N.shag, ref S[151], J.L(J.A(0d, 0.44d, (-0.03d)), J.A(0.27d, 0.29d, 0.26d), 150d, 0.26d, 0.035d, J.F1((_29, u_215) => J.C(B_211, ((J.Yn(u_215, ref S[152]) * 0.5d) + 0.7d))), 0.25d, J.F1((_30, u_216) => (Val)(!(((J.Zn(u_216, ref S[154]) > 0.45d) && (J.Yn(u_216, ref S[156]) > (-0.65d))) && (J.Yn(u_216, ref S[158]) < 0.5d))))));
_ = J.M(s_209, N.add, ref S[159], egg_8(0.19d, 0.17d, 0.06d, default(Val), default(Val), default(Val)), 16773852d, J.A(0d, 0.42d, 0.225d));
_ = J.M(s_209, N.pair, ref S[160], J.F1((_31, e_217) => { _ = eye_17(s_209, (J.N(e_217) * 0.085d), 0.45d, 0.285d, 0.042d, (J.N(e_217) * 0.2d));
_ = J.M(s_209, N.add, ref S[161], egg_8(0.035d, 0.022d, 0.015d, Val.Null, 8d, default(Val)), 16758960d, J.A((J.N(e_217) * 0.135d), 0.385d, 0.268d));
_ = J.M(s_209, N.add, ref S[162], tube_10(J.A(J.A((J.N(e_217) * 0.1d), 0.2d, 0d), J.A((J.N(e_217) * 0.11d), 0.1d, 0.02d), J.A((J.N(e_217) * 0.11d), 0.04d, 0.03d)), J.A(0.028d, 0.024d, 0.03d), 8d, 0d, default(Val)), 14723168d);
_ = J.M(s_209, N.add, ref S[163], egg_8(0.065d, 0.032d, 0.11d, default(Val), default(Val), default(Val)), 14723168d, J.A((J.N(e_217) * 0.11d), 0.035d, 0.07d));
return default(Val);
}));
_ = J.M(s_209, N.add, ref S[164], egg_8(0.03d, 0.022d, 0.03d, Val.Null, 8d, default(Val)), 15769680d, J.A(0d, 0.4d, 0.292d));
_ = J.M(s_209, N.mesh, ref S[165], m_208, g_207);
Val p_212 = J.New((Val)Sculpt_13);
_ = J.M(p_212, N.add, ref S[166], tube_10(J.A(J.A(0d, 0d, 0d), J.A(0.01d, 0.2d, 0d), J.A(0d, 0.34d, 0d)), J.A(0.018d, 0.012d, 0.012d), 6d, 0d, default(Val)), 10139770d);
{ double k_218 = 0d;
for (; (k_218 < 16d); k_218++) { { double a_219 = (k_218 * 2.4d);
double o_220 = (0.45d + ((k_218 % 3d) * 0.32d));
_ = J.M(p_212, N.add, ref S[167], blade_12((Val)(0.26d), 0.05d, 0.3d, 0.35d), W_210, J.A(0d, 0.33d, 0d), J.A((Lib.Cos(a_219) * o_220), a_219, (Lib.Sin(a_219) * o_220)));
} } }
q_213 = J.M(p_212, N.mesh, ref S[168], m_208, g_207, J.A(0d, 0.68d, 0d));
return J.O(L3, g_207, J.F2((self32, t_221, go_222) => { _ = J.Set(J.Get(q_213, N.rotation, ref S[170]), N.z, ref S[171], (Lib.Sin((J.N(t_221) * 1.7d)) * 0.14d));
_ = J.Set(J.Get(q_213, N.rotation, ref S[173]), N.y, ref S[174], (J.N(t_221) * (J.T(go_222) ? 3d : 0.4d)));
return default(Val);
}));
}), J.F0((self33) => { Val g_223 = default(Val);
Val s_225 = default(Val);
Val P_227 = default(Val);
Val wm_228 = default(Val);
Val wings_229 = default(Val);
g_223 = (Val)new Three.Group();
Val m_224 = skin_7(J.O(L1, 3d, 3813400d));
s_225 = J.New((Val)Sculpt_13);
double F_226 = 16773836d;
P_227 = mix_14(16770186d, 16751296d);
_ = J.M(s_225, N.add, ref S[175], egg_8(0.15d, 0.15d, 0.28d, default(Val), default(Val), default(Val)), F_226, J.A(0d, 0.5d, (-0.12d)), J.A(0.5d, 0d, 0d));
_ = J.MN(s_225, N.shag, ref S[176], J.L(J.A(0d, 0.62d, 0.05d), J.A(0.2d, 0.17d, 0.18d), 110d, 0.13d, 0.04d, F_226, 0.6d));
_ = J.M(s_225, N.add, ref S[177], egg_8(0.18d, 0.165d, 0.16d, default(Val), default(Val), default(Val)), F_226, J.A(0d, 0.76d, 0.16d));
_ = J.M(s_225, N.pair, ref S[178], J.F1((_34, e_230) => { _ = eye_17(s_225, (J.N(e_230) * 0.085d), 0.775d, 0.285d, 0.056d, (J.N(e_230) * 0.35d));
_ = J.M(s_225, N.add, ref S[179], tube_10(J.A(J.A((J.N(e_230) * 0.06d), 0.9d, 0.2d), J.A((J.N(e_230) * 0.16d), 1.05d, 0.24d), J.A((J.N(e_230) * 0.28d), 1.1d, 0.2d)), J.A(0.014d, 0.012d, 0.008d), 6d, 0d, default(Val)), 13145194d);
{ double k_231 = 0d;
for (; (k_231 < 6d); k_231++) { { { Arr t15 = (kept12 ??= J.It(J.A((-1d), 1d))); for (int it15 = 0; it15 < t15.n; it15++) { Val u_232 = t15.a[it15];
{ _ = J.M(s_225, N.add, ref S[180], blade_12((Val)((0.1d - (k_231 * 0.008d))), 0.025d, 0.1d, 0.35d), 14725248d, J.A((J.N(e_230) * (0.1d + (k_231 * 0.034d))), (0.965d + (k_231 * 0.024d)), 0.225d), J.A(0d, 0d, (((-J.N(e_230)) * 1d) + (J.N(u_232) * 1.1d))));
} } }
} } }
return default(Val);
}));
_ = J.M(s_225, N.mesh, ref S[181], m_224, g_223);
wm_228 = (Val)new Three.MeshBasicMaterial(J.O(L4, true, Three.DoubleSide, true, 0.94d));
wings_229 = J.M(J.A((-1d), 1d), N.map, ref S[182], J.F1((_35, e_233) => { Val w_234 = J.New((Val)Sculpt_13);
{ Arr t16 = (kept13 ??= J.It(J.A(J.A(0.36d, 0.25d, 0.36d, 0.2d, 0.55d, 0d), J.A(0.25d, 0.2d, 0.27d, (-0.13d), (-0.5d), (-0.03d))))); for (int it16 = 0; it16 < t16.n; it16++) { Val rx_235 = J.At(t16.a[it16], 0d);
Val ry_236 = J.At(t16.a[it16], 1d);
Val x_237 = J.At(t16.a[it16], 2d);
Val y_238 = J.At(t16.a[it16], 3d);
Val a_239 = J.At(t16.a[it16], 4d);
Val z_240 = J.At(t16.a[it16], 5d);
{ _ = J.M(w_234, N.add, ref S[183], egg_8(J.N(rx_235), J.N(ry_236), 0.012d, J.F2((_36, v_241, u_242) => { _ = J.Set(v_241, N.y, ref S[186], (J.Yn(v_241, ref S[184]) * (0.72d + ((J.Xn(u_242, ref S[185]) * J.N(e_233)) * 0.3d))));
_ = J.Set(v_241, N.x, ref S[189], (J.Xn(v_241, ref S[187]) + (Lib.Sin((J.Yn(u_242, ref S[188]) * 9d)) * 0.012d)));
return default(Val);
}), 24d, default(Val)), J.F1((_37, v_243) => J.C(P_227, (((J.N(J.Add((Val)((J.Xn(v_243, ref S[190]) * J.N(e_233))), rx_235)) / (2d * J.N(rx_235))) * 1.1d) - 0.05d))), J.A((J.N(e_233) * J.N(x_237)), y_238, z_240), J.A(0d, 0d, (J.N(e_233) * J.N(a_239))));
{ Arr t17 = (kept14 ??= J.It(J.A(J.A(0.075d, 16776168d, 0.014d), J.A(0.04d, 8018586d, 0.022d)))); for (int it17 = 0; it17 < t17.n; it17++) { Val q_244 = J.At(t17.a[it17], 0d);
Val c_245 = J.At(t17.a[it17], 1d);
Val dz_246 = J.At(t17.a[it17], 2d);
{ { Arr t18 = (kept15 ??= J.It(J.A(1d, (-1d)))); for (int it18 = 0; it18 < t18.n; it18++) { Val f_247 = t18.a[it18];
{ _ = J.M(w_234, N.add, ref S[191], egg_8(J.N(q_244), J.N(q_244), 0.008d, Val.Null, 12d, default(Val)), c_245, J.A((J.N(e_233) * J.N(J.Add(x_237, (Val)(((J.N(rx_235) * 0.35d) * Lib.Cos(J.N(a_239))))))), J.Add(y_238, (Val)(((J.N(rx_235) * 0.35d) * Lib.Sin(J.N(a_239))))), J.Add(z_240, (Val)((J.N(f_247) * J.N(dz_246))))));
} } }
} } }
} } }
return J.M(w_234, N.mesh, ref S[192], wm_228, g_223, J.A((J.N(e_233) * 0.1d), 0.64d, (-0.02d)));
}));
return J.O(L3, g_223, J.F1((self38, t_248) => { double f_249 = default(double);
f_249 = (Lib.Sin((J.N(t_248) * 13d)) * 0.6d);
_ = J.M(wings_229, N.forEach, ref S[193], J.F2((_39, w_250, i_251) => (Val)(J.Set(J.Get(w_250, N.rotation, ref S[195]), N.y, ref S[196], ((J.T(i_251) ? (-1d) : 1d) * (0.35d + (f_249 * 0.8d)))))));
return default(Val);
}));
}), J.F0((self40) => { Val m_253 = default(Val);
Val s_254 = default(Val);
double O_255 = default(double);
double Y_257 = default(double);
Val bel_258 = default(Val);
Val tm_260 = default(Val);
Val hd_261 = default(Val);
Val h_262 = default(Val);
Val ears_263 = default(Val);
Val g_252 = (Val)new Three.Group();
m_253 = skin_7(J.O(L1, 3d, 1051680d));
s_254 = J.New((Val)Sculpt_13);
O_255 = 9404400d;
double K_256 = 15261951d;
Y_257 = 16765562d;
bel_258 = mix_14(K_256, O_255);
_ = J.M(s_254, N.add, ref S[197], egg_8(0.17d, 0.19d, 0.27d, default(Val), default(Val), default(Val)), J.F1((_41, v_264) => J.C(bel_258, ((J.Yn(v_264, ref S[198]) + 0.09d) * 7d))), J.A(0d, 0.32d, (-0.04d)), J.A((-0.35d), 0d, 0d));
_ = J.M(s_254, N.pair, ref S[199], J.F1((_42, e_265) => { _ = J.M(s_254, N.add, ref S[200], egg_8(0.075d, 0.12d, 0.13d, default(Val), default(Val), default(Val)), O_255, J.A((J.N(e_265) * 0.14d), 0.2d, (-0.16d)));
_ = J.M(s_254, N.add, ref S[201], egg_8(0.05d, 0.035d, 0.12d, default(Val), default(Val), default(Val)), Y_257, J.A((J.N(e_265) * 0.14d), 0.04d, (-0.06d)));
_ = J.M(s_254, N.add, ref S[202], tube_10(J.A(J.A((J.N(e_265) * 0.09d), 0.34d, 0.12d), J.A((J.N(e_265) * 0.1d), 0.18d, 0.2d), J.A((J.N(e_265) * 0.09d), 0.05d, 0.2d)), J.A(0.05d, 0.038d, 0.045d), 8d, 0d, default(Val)), J.F1((_43, v_266) => ((J.Yn(v_266, ref S[204]) < 0.1d) ? C_4((Val)(Y_257)) : C_4((Val)(O_255)))));
return default(Val);
}));
_ = J.M(s_254, N.mesh, ref S[205], m_253, g_252);
Val tl_259 = J.New((Val)Sculpt_13);
_ = J.M(tl_259, N.add, ref S[206], tube_10(J.A(J.A(0d, 0d, 0d), J.A(0d, 0.02d, (-0.2d)), J.A(0d, 0.26d, (-0.36d)), J.A(0d, 0.52d, (-0.26d)), J.A(0d, 0.6d, (-0.06d)), J.A(0d, 0.48d, 0.02d)), J.A(0.05d, 0.09d, 0.13d, 0.14d, 0.11d, 0.03d), 12d, 26d, default(Val)), J.F1((_44, v_267) => ((Lib.Sin(((J.Yn(v_267, ref S[209]) * 26d) - (J.Zn(v_267, ref S[210]) * 8d))) > 0.35d) ? C_4((Val)(Y_257)) : C_4((Val)(O_255)))));
tm_260 = J.M(tl_259, N.mesh, ref S[211], m_253, g_252, J.A(0d, 0.28d, (-0.24d)));
hd_261 = J.New((Val)Sculpt_13);
_ = J.M(hd_261, N.add, ref S[212], egg_8(0.2d, 0.17d, 0.19d, J.F1((_45, v_268) => { if ((J.Zn(v_268, ref S[214]) > 0d)) { double k_269 = (1d - (J.Zn(v_268, ref S[215]) * 1.5d));
_ = J.Set(v_268, N.x, ref S[217], (J.Xn(v_268, ref S[216]) * k_269));
_ = J.Set(v_268, N.y, ref S[219], (J.Yn(v_268, ref S[218]) * (k_269 * 1.05d)));
}
return default(Val);
}), default(Val), default(Val)), O_255);
_ = J.M(hd_261, N.add, ref S[220], egg_8(0.085d, 0.06d, 0.07d, default(Val), default(Val), default(Val)), K_256, J.A(0d, (-0.05d), 0.145d));
_ = J.M(hd_261, N.add, ref S[221], egg_8(0.028d, 0.022d, 0.02d, Val.Null, 8d, default(Val)), 3811408d, J.A(0d, (-0.02d), 0.212d));
_ = J.M(hd_261, N.pair, ref S[222], J.F1((_46, e_270) => { _ = eye_17(hd_261, (J.N(e_270) * 0.1d), 0.025d, 0.125d, 0.05d, (J.N(e_270) * 0.6d));
_ = J.M(hd_261, N.add, ref S[223], egg_8(0.03d, 0.018d, 0.012d, Val.Null, 8d, default(Val)), Y_257, J.A((J.N(e_270) * 0.09d), 0.105d, 0.115d), J.A(0d, (J.N(e_270) * 0.6d), (J.N(e_270) * (-0.3d))));
return default(Val);
}));
h_262 = J.M(hd_261, N.mesh, ref S[224], m_253, g_252, J.A(0d, 0.56d, 0.14d));
ears_263 = J.M(J.A((-1d), 1d), N.map, ref S[225], J.F1((_47, e_271) => { Val q_272 = J.New((Val)Sculpt_13);
_ = J.M(q_272, N.add, ref S[226], egg_8(0.095d, 0.24d, 0.035d, J.F2((_48, v_274, u_275) => { _ = J.Set(v_274, N.x, ref S[231], (J.Xn(v_274, ref S[227]) * ((J.Yn(u_275, ref S[229]) > 0d) ? (1d - (J.Yn(u_275, ref S[230]) * 0.45d)) : 1d)));
return default(Val);
}), default(Val), default(Val)), O_255, J.A(0d, 0.2d, 0d));
_ = J.M(q_272, N.add, ref S[232], egg_8(0.06d, 0.18d, 0.03d, J.F2((_49, v_276, u_277) => { _ = J.Set(v_276, N.x, ref S[237], (J.Xn(v_276, ref S[233]) * ((J.Yn(u_277, ref S[235]) > 0d) ? (1d - (J.Yn(u_277, ref S[236]) * 0.45d)) : 1d)));
return default(Val);
}), default(Val), default(Val)), 16758984d, J.A(0d, 0.19d, 0.014d));
Val o_273 = J.M(q_272, N.mesh, ref S[238], m_253, h_262, J.A((J.N(e_271) * 0.1d), 0.11d, (-0.03d)));
_ = J.Set(J.Get(o_273, N.rotation, ref S[240]), N.z, ref S[241], ((-J.N(e_271)) * 0.45d));
return o_273;
}));
return J.O(L3, g_252, J.F2((self50, t_278, go_279) => { double tw_280 = default(double);
_ = J.Set(J.Get(tm_260, N.rotation, ref S[243]), N.z, ref S[244], (Lib.Sin((J.N(t_278) * (J.T(go_279) ? 11d : 2d))) * 0.22d));
tw_280 = (Lib.Max(0d, (Lib.Sin((J.N(t_278) * 2.3d)) - 0.85d)) * 2.4d);
_ = J.M(ears_263, N.forEach, ref S[245], J.F2((_51, q_281, i_282) => { _ = J.Set(J.Get(q_281, N.rotation, ref S[247]), N.x, ref S[248], (J.T(go_279) ? (-0.7d) : ((-tw_280) * (J.T(i_282) ? 1d : 0.2d))));
return default(Val);
}));
_ = J.Set(J.Get(h_262, N.rotation, ref S[250]), N.y, ref S[251], (J.T(go_279) ? 0d : (Lib.Sin((J.N(t_278) * 0.8d)) * 0.4d)));
return default(Val);
}));
}));
BEASTS_24 = J.O(L5, J.F1((self52, g_334) => { double B_335 = default(double);
double D_336 = default(double);
double I_337 = default(double);
Val iron_339 = default(Val);
Val t_342 = default(Val);
Val a_345 = default(Val);
B_335 = 13672528d;
D_336 = 9069104d;
I_337 = 5657696d;
Val brass_338 = skin_7(J.O(L6, 2759174d, 4d));
iron_339 = skin_7(J.O(L7, 4d));
Val rivets_340(Val s_348, double n_349, double R_350, double y_351, double z_352, double c_353) { { double k_354 = 0d;
for (; (k_354 < n_349); k_354++) { { double a_355 = ((k_354 / n_349) * TAU_5);
_ = J.M(s_348, N.add, ref S[252], egg_8(0.07d, 0.07d, 0.05d, Val.Null, 8d, default(Val)), c_353, J.A((Lib.Sin(a_355) * R_350), (y_351 + (Lib.Cos(a_355) * R_350)), z_352));
} } }
return default(Val);
}
Val legs_341 = J.M(J.A((-1d), 1d), N.map, ref S[253], J.F1((_54, e_356) => { Val h_357 = grp_19(g_334, J.A((J.N(e_356) * 0.95d), 3d, 0d));
Val s_358 = J.New((Val)Sculpt_13);
_ = J.M(s_358, N.add, ref S[254], egg_8(0.5d, 0.45d, 0.5d, default(Val), default(Val), default(Val)), I_337, J.A(0d, (-0.1d), 0d));
_ = J.M(s_358, N.add, ref S[255], tube_10(J.A(J.A(0d, (-0.2d), 0d), J.A(0d, (-1.3d), 0.05d)), J.A(0.34d, 0.3d), 14d, 0d, default(Val)), I_337);
_ = J.M(s_358, N.add, ref S[256], egg_8(0.44d, 0.42d, 0.46d, default(Val), default(Val), default(Val)), B_335, J.A(0d, (-1.4d), 0.1d));
_ = J.M(s_358, N.add, ref S[257], lathe_11(J.M(J.A(J.A(0.32d, (-1.6d)), J.A(0.55d, (-2.3d)), J.A(0.68d, (-2.75d)), J.A(0.7d, (-2.95d)), J.A(0.01d, (-2.97d))), N.reverse, ref S[258]), default(Val), 28d), B_335);
_ = J.M(s_358, N.add, ref S[259], egg_8(0.62d, 0.3d, 0.95d, J.F1((_55, v_359) => { _ = J.Set(v_359, N.y, ref S[261], Lib.Max(J.Yn(v_359, ref S[260]), (-0.12d)));
return default(Val);
}), 22d, 2.6d), D_336, J.A(0d, (-2.86d), 0.3d));
_ = J.M(s_358, N.mesh, ref S[262], iron_339, h_357);
return h_357;
}));
t_342 = J.New((Val)Sculpt_13);
_ = J.M(t_342, N.add, ref S[263], egg_8(1.65d, 1.5d, 1.15d, J.F2((_56, v_360, u_361) => { double k_362 = (1d + (J.Yn(u_361, ref S[264]) * 0.12d));
_ = J.Set(v_360, N.x, ref S[266], (J.Xn(v_360, ref S[265]) * k_362));
return default(Val);
}), 40d, 3.4d), B_335, J.A(0d, 4.5d, 0d));
{ Arr t24 = (kept16 ??= J.It(J.A(3.45d, 5.6d))); for (int it24 = 0; it24 < t24.n; it24++) { Val y_363 = t24.a[it24];
{ _ = J.M(t_342, N.add, ref S[267], egg_8(1.68d, 0.12d, 1.2d, Val.Null, 36d, 3d), D_336, J.A(0d, y_363, 0d));
} } }
_ = J.M(t_342, N.add, ref S[268], lathe_11(J.A(J.A(0.6d, 0d), J.A(0.75d, 0.12d), J.A(0.62d, 0.3d), J.A(0.5d, 0.32d)), default(Val), 28d), D_336, J.A(0d, 5.85d, 0d));
_ = J.M(t_342, N.pair, ref S[269], J.F1((_57, e_364) => { _ = J.M(t_342, N.add, ref S[270], egg_8(0.72d, 0.62d, 0.72d, J.F1((_58, v_365) => { _ = J.Set(v_365, N.y, ref S[272], Lib.Max(J.Yn(v_365, ref S[271]), (-0.2d)));
return default(Val);
}), default(Val), default(Val)), B_335, J.A((J.N(e_364) * 1.85d), 5.35d, 0d), J.A(0d, 0d, (J.N(e_364) * (-0.35d))));
_ = J.M(t_342, N.add, ref S[273], tube_10(J.A(J.A((J.N(e_364) * 0.95d), 5.9d, 0.75d), J.A((J.N(e_364) * 1.25d), 4.6d, 1.12d), J.A((J.N(e_364) * 0.95d), 3.35d, 0.95d)), J.A(0.07d, 0.09d, 0.07d), 8d, 0d, default(Val)), D_336);
return default(Val);
}));
_ = J.M(t_342, N.add, ref S[274], lathe_11(J.A(J.A(0.86d, (-0.06d)), J.A(1d, 0.02d), J.A(1d, 0.12d), J.A(0.84d, 0.16d)), default(Val), 28d), D_336, J.A(0d, 4.4d, 1.02d), J.A((Math.PI / 2d), 0d, 0d));
_ = rivets_340(t_342, 10d, 0.93d, 4.4d, 1.2d, 15782026d);
_ = J.M(t_342, N.add, ref S[275], egg_8(0.82d, 0.8d, 0.82d, J.F1((_59, v_366) => { _ = J.Set(v_366, N.y, ref S[277], Lib.Max(J.Yn(v_366, ref S[276]), (-0.45d)));
return default(Val);
}), default(Val), default(Val)), B_335, J.A(0d, 6.62d, 0.05d));
_ = J.M(t_342, N.add, ref S[278], egg_8(0.88d, 0.12d, 0.9d, default(Val), default(Val), default(Val)), D_336, J.A(0d, 6.25d, 0.05d));
_ = J.M(t_342, N.add, ref S[279], blade_12((Val)(1.5d), 0.5d, 0d, 0.3d), 12077114d, J.A(0d, 7.05d, 0.75d), J.A((-1.45d), 0d, 0d), J.A(0.4d, 1d, 1d));
_ = J.M(t_342, N.add, ref S[280], egg_8(0.09d, 0.42d, 0.85d, default(Val), default(Val), default(Val)), 12077114d, J.A(0d, 7.3d, (-0.05d)));
_ = J.M(t_342, N.add, ref S[281], lathe_11(J.A(J.A(0.36d, (-0.06d)), J.A(0.46d, 0.02d), J.A(0.44d, 0.14d), J.A(0.32d, 0.14d)), default(Val), 28d), D_336, J.A(0d, 6.62d, 0.78d), J.A((Math.PI / 2d), 0d, 0d));
{ double k_367 = (-2d);
for (; (k_367 <= 2d); k_367++) { { _ = J.M(t_342, N.add, ref S[282], egg_8(0.05d, 0.16d, 0.05d, Val.Null, 8d, default(Val)), D_336, J.A((k_367 * 0.14d), 6.08d, (0.86d - (Math.Abs(k_367) * 0.04d))));
} } }
Val torso_343 = J.M(t_342, N.mesh, ref S[283], brass_338, g_334);
Val eye_344 = glowEye_20(g_334, g_334, egg_8(0.3d, 0.3d, 0.16d, default(Val), default(Val), default(Val)), 10152191d, J.A(0d, 6.62d, 0.86d), 0d);
a_345 = J.New((Val)Sculpt_13);
_ = J.M(a_345, N.pair, ref S[284], J.F1((_60, e_368) => { _ = J.M(a_345, N.add, ref S[285], tube_10(J.A(J.A((J.N(e_368) * 1.95d), 5.2d, 0d), J.A((J.N(e_368) * 2.2d), 4.3d, 0d), J.A((J.N(e_368) * 2.1d), 3.5d, 0.3d)), J.A(0.3d, 0.26d, 0.28d), 12d, 0d, default(Val)), I_337);
_ = J.M(a_345, N.add, ref S[286], egg_8(0.36d, 0.34d, 0.36d, default(Val), default(Val), default(Val)), B_335, J.A((J.N(e_368) * 2.2d), 4.25d, 0d));
_ = J.M(a_345, N.add, ref S[287], lathe_11(J.A(J.A(0.36d, (-0.5d)), J.A(0.46d, 0d), J.A(0.34d, 0.5d)), default(Val), 28d), B_335, J.A((J.N(e_368) * 2.12d), 3.4d, 0.28d), J.A((-0.3d), 0d, 0d));
_ = J.M(a_345, N.add, ref S[288], egg_8(0.44d, 0.42d, 0.46d, Val.Null, 20d, 2.8d), D_336, J.A((J.N(e_368) * 2.08d), 2.72d, 0.5d));
{ double k_369 = 0d;
for (; (k_369 < 3d); k_369++) { { _ = J.M(a_345, N.add, ref S[289], egg_8(0.12d, 0.26d, 0.16d, default(Val), default(Val), default(Val)), D_336, J.A(((J.N(e_368) * 2.08d) + ((k_369 - 1d) * 0.26d)), 2.4d, 0.66d));
} } }
return default(Val);
}));
_ = J.M(a_345, N.add, ref S[290], egg_8(1d, 0.45d, 0.8d, default(Val), default(Val), default(Val)), I_337, J.A(0d, 3d, 0d));
_ = J.M(a_345, N.mesh, ref S[291], iron_339, g_334);
Val d_346 = J.New((Val)Sculpt_13);
_ = J.M(d_346, N.add, ref S[292], egg_8(0.84d, 0.84d, 0.14d, default(Val), default(Val), default(Val)), I_337, J.A(0d, 0d, 0d));
{ Arr t25 = (kept17 ??= J.It(J.A((-0.35d), 0d, 0.35d))); for (int it25 = 0; it25 < t25.n; it25++) { Val q_370 = t25.a[it25];
{ _ = J.M(d_346, N.add, ref S[293], egg_8((0.55d - (Math.Abs(J.N(q_370)) * 0.4d)), 0.06d, 0.07d, Val.Null, 12d, default(Val)), 3025974d, J.A(0d, q_370, 0.14d));
} } }
_ = rivets_340(d_346, 8d, 0.66d, 0d, 0.09d, 9078932d);
Val door_347 = J.M(d_346, N.mesh, ref S[294], iron_339, g_334, J.A(0d, 4.4d, 1.12d));
return J.O(L8, legs_341, torso_343, eye_344, door_347, brass_338);
}), J.F2((self61, g_371, mat_372) => { Val s_373 = default(Val);
Val D_374 = default(Val);
s_373 = J.New((Val)Sculpt_13);
D_374 = mix_14(9079472d, 16777215d);
_ = J.M(s_373, N.add, ref S[295], lathe_11(J.A(J.A(0.25d, (-0.6d)), J.A(0.75d, 0.4d), J.A(1.05d, 1.6d), J.A(1.15d, 2.8d), J.A(1.35d, 3.9d), J.A(1.2d, 4.5d), J.A(0.6d, 4.95d), J.A(0.3d, 5d)), J.F3((_62, v_378, a_379, k_380) => { double f_381 = (1d - J.N(k_380));
_ = J.M(v_378, N.multiplyScalar, ref S[296], 1d);
double w_382 = ((1d + ((f_381 * 0.24d) * Lib.Sin((J.N(a_379) * 7d)))) + ((f_381 * 0.1d) * Lib.Sin(((J.N(a_379) * 13d) + 1d))));
_ = J.Set(v_378, N.x, ref S[298], (J.Xn(v_378, ref S[297]) * w_382));
_ = J.Set(v_378, N.z, ref S[300], (J.Zn(v_378, ref S[299]) * (w_382 * 0.9d)));
_ = J.Set(v_378, N.z, ref S[302], (J.Zn(v_378, ref S[301]) - ((f_381 * f_381) * 0.8d)));
_ = J.Set(v_378, N.y, ref S[304], (J.Yn(v_378, ref S[303]) + (Math.Pow(f_381, 3d) * ((Lib.Sin((J.N(a_379) * 5d)) * 0.8d) + (Lib.Sin(((J.N(a_379) * 9d) + 2d)) * 0.45d)))));
return default(Val);
}), 56d), J.F1((_63, v_383) => J.C(D_374, (J.Yn(v_383, ref S[305]) / 5d))));
_ = J.M(s_373, N.pair, ref S[306], J.F1((_64, e_384) => { _ = J.M(s_373, N.add, ref S[307], tube_10(J.A(J.A((J.N(e_384) * 0.95d), 4.25d, 0d), J.A((J.N(e_384) * 1.75d), 3.5d, 0.4d), J.A((J.N(e_384) * 2d), 2.7d, 1.2d)), J.A(0.36d, 0.42d, 0.62d), 14d, 0d, default(Val)), J.F1((_65, v_385) => J.C(D_374, (J.Yn(v_385, ref S[308]) / 5d))));
{ double k_386 = 0d;
for (; (k_386 < 4d); k_386++) { { _ = J.M(s_373, N.add, ref S[309], tube_10(J.A(J.A(0d, 0d, 0d), J.A((J.N(e_384) * 0.05d), (-0.3d), 0.3d), J.A(0d, (-0.75d), 0.42d)), J.A(0.075d, 0.06d, 0.01d), 7d, 0d, default(Val)), 14673151d, J.A(((J.N(e_384) * 2d) + ((k_386 - 1.5d) * 0.2d)), 2.75d, 1.35d));
} } }
{ double k_387 = 0d;
for (; (k_387 < 5d); k_387++) { { _ = J.M(s_373, N.add, ref S[310], blade_12((Val)((1.1d - ((k_387 % 2d) * 0.4d))), 0.34d, 0.25d, 0.35d), 11053260d, J.A((J.N(e_384) * (1.8d + ((k_387 % 3d) * 0.14d))), 2.75d, (0.75d + (k_387 * 0.1d))), J.A(Math.PI, k_387, 0d));
} } }
return default(Val);
}));
Val body_375 = J.M(s_373, N.mesh, ref S[311], mat_372, g_371);
Val h_376 = J.New((Val)Sculpt_13);
_ = J.M(h_376, N.add, ref S[312], egg_8(0.98d, 1.05d, 1d, J.F2((_66, v_388, u_389) => { if ((J.Zn(u_389, ref S[314]) > 0.25d)) { double k_390 = Lib.Hypot(J.Xn(u_389, ref S[315]), ((J.Yn(u_389, ref S[316]) * 0.85d) + 0.12d));
if ((k_390 < 0.72d)) { _ = J.Set(v_388, N.z, ref S[318], (J.Zn(v_388, ref S[317]) - ((0.72d - k_390) * 1.5d)));
}
}
if ((J.Yn(u_389, ref S[320]) > 0.4d)) { _ = J.Set(v_388, N.z, ref S[323], (J.Zn(v_388, ref S[321]) - ((J.Yn(u_389, ref S[322]) - 0.4d) * 1.5d)));
_ = J.Set(v_388, N.y, ref S[326], (J.Yn(v_388, ref S[324]) + ((J.Yn(u_389, ref S[325]) - 0.4d) * 0.45d)));
}
return default(Val);
}), 40d, default(Val)), J.F1((_67, v_391) => ((((J.Zn(v_391, ref S[328]) > 0d) && (J.Zn(v_391, ref S[330]) < 0.62d)) && (Lib.Hypot(J.Xn(v_391, ref S[333]), ((J.Yn(v_391, ref S[334]) * 0.85d) + 0.12d)) < 0.68d)) ? C_4((Val)(2368572d)) : C_4((Val)(15790335d)))));
Val headM_377 = J.M(h_376, N.mesh, ref S[335], mat_372, g_371, J.A(0d, 5.35d, 0.1d));
_ = J.Set(body_375, N.castShadow, ref S[337], J.Set(headM_377, N.castShadow, ref S[336], false));
return J.O(L9, body_375, headM_377, J.M(J.A((-1d), 1d), N.map, ref S[338], J.F1((_68, e_392) => glowEye_20(g_371, g_371, lidded_21(0.19d, e_392, 0.35d, 0.5d), 14214399d, J.A((J.N(e_392) * 0.3d), 5.33d, 0.72d), 0d))));
}), J.F2((self69, b_393, hide_394) => { Val h_400 = default(Val);
Val s_395 = J.New((Val)Sculpt_13);
Val back_396 = mix_14(16045728d, 16777215d);
double A_397 = 15255690d;
Val pts_398 = J.A(J.A(0d, (-2d), 0d), J.A(0d, 0.4d, (-0.2d)), J.A(0d, 2.4d, (-1d)), J.A(0d, 4.4d, (-1.6d)), J.A(0d, 6.1d, (-1.3d)), J.A(0d, 6.75d, (-0.2d)));
_ = J.M(s_395, N.add, ref S[339], tube_10(pts_398, J.A(1.5d, 1.45d, 1.3d, 1.15d, 1d, 0.95d), 26d, 90d, J.F1((_70, t_401) => (Val)((1d + (0.07d * Math.Pow(Math.Abs(Lib.Sin((J.N(t_401) * 34d))), 0.5d)))))), J.F1((_71, v_402) => ((J.Zn(v_402, ref S[344]) > (((-0.75d) - (Lib.Max(0d, (J.Yn(v_402, ref S[345]) - 5d)) * (-0.9d))) + ((J.Yn(v_402, ref S[347]) < 1d) ? 1.2d : 0d))) ? C_4((Val)(16773328d)) : C_4((Val)(13146722d)))));
{ double k_403 = 0d;
for (; (k_403 < 9d); k_403++) { { double t_404 = (0.12d + (k_403 * 0.095d));
Val c_405 = J.M((Val)new Three.CatmullRomCurve3(J.M(pts_398, N.map, ref S[348], J.F1((_72, q_406) => J.CSN(V_3_v, default(Val), J.A0().AddAll(q_406))))), N.getPoint, ref S[349], t_404);
_ = J.M(s_395, N.add, ref S[350], egg_8((0.75d - (k_403 * 0.045d)), 0.34d, 0.6d, J.F2((_73, v_407, u_408) => { if ((J.Zn(u_408, ref S[352]) < 0d)) { _ = J.Set(v_407, N.y, ref S[356], (J.Yn(v_407, ref S[353]) + ((J.Zn(u_408, ref S[354]) * J.Zn(u_408, ref S[355])) * 0.35d)));
}
return default(Val);
}), default(Val), default(Val)), 9067060d, J.A(J.X(c_405, ref S[357]), (J.Yn(c_405, ref S[358]) + 0.1d), ((J.Zn(c_405, ref S[359]) - 1.12d) + (k_403 * 0.045d))), J.A(0.5d, 0d, 0d));
} } }
_ = J.M(s_395, N.mesh, ref S[360], hide_394, b_393);
Val head_399 = grp_19(b_393, J.A(0d, 6.75d, (-0.1d)));
h_400 = J.New((Val)Sculpt_13);
_ = J.M(h_400, N.add, ref S[361], egg_8(1.05d, 0.95d, 0.9d, default(Val), default(Val), default(Val)), 12092750d, J.A(0d, 0d, 0.15d));
{ double k_409 = 0d;
for (; (k_409 < 4d); k_409++) { { double a_410 = ((Math.PI / 4d) + ((k_409 * Math.PI) / 2d));
double sx_411 = Lib.Sin(a_410);
double cy_412 = Lib.Cos(a_410);
Val pt_413 = J.New((Val)Sculpt_13);
_ = J.M(pt_413, N.add, ref S[362], egg_8(0.5d, 0.17d, 0.85d, J.F2((_74, v_415, u_416) => { _ = J.Set(v_415, N.x, ref S[365], (J.Xn(v_415, ref S[363]) * (1d - (Lib.Max(0d, J.Zn(u_416, ref S[364])) * 0.55d))));
_ = J.Set(v_415, N.y, ref S[371], (J.Yn(v_415, ref S[366]) + ((J.Zn(u_416, ref S[367]) * J.Zn(u_416, ref S[368])) * ((J.Zn(u_416, ref S[370]) > 0d) ? (-0.18d) : 0d))));
return default(Val);
}), default(Val), default(Val)), J.F1((_75, v_417) => ((J.Yn(v_417, ref S[373]) < (-0.02d)) ? C_4((Val)(13656154d)) : C_4((Val)(13144666d)))), J.A(0d, 0.52d, 1.15d), J.A((-0.42d), 0d, 0d));
{ double j_418 = 0d;
for (; (j_418 < 4d); j_418++) { { { Arr t26 = (kept18 ??= J.It(J.A((-1d), 1d))); for (int it26 = 0; it26 < t26.n; it26++) { Val e_419 = t26.a[it26];
{ _ = J.M(pt_413, N.add, ref S[374], tube_10(J.A(J.A(0d, 0d, 0d), J.A(0d, (-0.2d), 0.02d)), J.A(0.07d, 0.01d), 6d, 0d, default(Val)), 16774364d, J.A((J.N(e_419) * (0.36d - (j_418 * 0.07d))), (0.42d + (j_418 * 0.09d)), (0.85d + (j_418 * 0.28d))));
} } }
} } }
_ = J.M(h_400, N.put, ref S[375], J.M(pt_413, N.geo, ref S[376]), 16777215d, J.M((Val)new Three.Matrix4(), N.makeRotationZ, ref S[377], (-a_410)));
double n_414 = J.Len(J.Get(pt_413, N.col, ref S[378]));
{ double i_420 = 0d;
for (; (i_420 < n_414); i_420++) { { _ = J.SetK(J.Get(h_400, N.col, ref S[382]), ((J.Len(J.Get(h_400, N.col, ref S[380])) - n_414) + i_420), J.At(J.Get(pt_413, N.col, ref S[381]), i_420));
} } }
} } }
_ = J.M(h_400, N.add, ref S[383], egg_8(0.55d, 0.55d, 0.2d, default(Val), default(Val), default(Val)), 4856348d, J.A(0d, 0d, 0.92d));
_ = J.M(h_400, N.pair, ref S[384], J.F1((_76, e_421) => { { double k_422 = 0d;
for (; (k_422 < 2d); k_422++) { { _ = J.M(h_400, N.add, ref S[385], tube_10(J.A(J.A((J.N(e_421) * 0.6d), (0.6d - (k_422 * 0.25d)), (-0.2d)), J.A((J.N(e_421) * 1.05d), (1.05d - (k_422 * 0.4d)), (-0.7d)), J.A((J.N(e_421) * 1.2d), (1.2d - (k_422 * 0.6d)), (-1.4d))), J.A(0.16d, 0.1d, 0.01d), 8d, 0d, default(Val)), 8014380d);
} } }
return default(Val);
}));
_ = J.M(h_400, N.mesh, ref S[386], hide_394, head_399);
{ Arr t28 = (kept19 ??= J.It(J.A((-1d), 1d))); for (int it28 = 0; it28 < t28.n; it28++) { Val e_423 = t28.a[it28];
{ _ = glowEye_20(b_393, head_399, lidded_21(0.2d, e_423, 0.35d, 0.4d), 16742954d, J.A((J.N(e_423) * 0.72d), 0.62d, 0.72d), (J.N(e_423) * 0.7d));
} } }
return J.O(L10, head_399);
}), J.F2((self77, g_424, body_425) => { Val s_426 = default(Val);
double N_427 = default(double);
double D_428 = default(double);
double P_429 = default(double);
Val belly_430 = default(Val);
s_426 = J.New((Val)Sculpt_13);
N_427 = 9084624d;
D_428 = 5925530d;
P_429 = 16777215d;
belly_430 = mix_14(P_429, N_427);
Val pale_431 = body_425;
_ = J.M(s_426, N.add, ref S[387], egg_8(0.85d, 0.82d, 1.6d, J.F2((_78, v_433, u_434) => { if ((J.Zn(u_434, ref S[389]) < 0d)) { _ = J.Set(v_433, N.x, ref S[392], (J.Xn(v_433, ref S[390]) * (1d + (J.Zn(u_434, ref S[391]) * 0.4d))));
_ = J.Set(v_433, N.y, ref S[395], (J.Yn(v_433, ref S[393]) * (1d + (J.Zn(u_434, ref S[394]) * 0.35d))));
}
return default(Val);
}), default(Val), default(Val)), J.F1((_79, v_435) => J.C(belly_430, ((J.Yn(v_435, ref S[396]) * 1.6d) + 1d))));
_ = J.MN(s_426, N.shag, ref S[397], J.L(J.A(0d, 0.02d, 0.1d), J.A(0.86d, 0.8d, 1.45d), 190d, 0.42d, 0.14d, J.F1((_80, u_436) => J.C(belly_430, ((J.Yn(u_436, ref S[398]) * 1.4d) + 1d))), 0.8d));
_ = J.M(s_426, N.add, ref S[399], tube_10(J.A(J.A(0d, 0.2d, 1d), J.A(0d, 0.55d, 1.5d), J.A(0d, 0.75d, 1.85d)), J.A(0.6d, 0.55d, 0.5d), 16d, 0d, default(Val)), N_427);
_ = J.M(s_426, N.add, ref S[400], egg_8(0.54d, 0.5d, 0.56d, default(Val), default(Val), default(Val)), N_427, J.A(0d, 0.8d, 1.85d));
_ = J.M(s_426, N.add, ref S[401], egg_8(0.4d, 0.3d, 0.3d, default(Val), default(Val), default(Val)), P_429, J.A(0d, 0.62d, 2.08d));
_ = J.M(s_426, N.add, ref S[402], tube_10(J.A(J.A(0d, 0.72d, 2.25d), J.A(0d, 0.72d, 2.62d), J.A(0d, 0.42d, 2.84d)), J.A(0.21d, 0.17d, 0.015d), 12d, 0d, default(Val)), 15775804d);
_ = J.M(s_426, N.pair, ref S[403], J.F1((_81, e_437) => { _ = J.M(s_426, N.add, ref S[404], egg_8(0.12d, 0.05d, 0.3d, default(Val), default(Val), default(Val)), D_428, J.A((J.N(e_437) * 0.3d), 1.02d, 2.12d), J.A(0.35d, (J.N(e_437) * 0.35d), (J.N(e_437) * (-0.35d))));
{ double k_438 = 0d;
for (; (k_438 < 3d); k_438++) { { _ = J.M(s_426, N.add, ref S[405], blade_12((Val)((0.95d - (k_438 * 0.15d))), 0.2d, (-0.25d), 0.35d), (J.T(k_438) ? N_427 : 16769162d), J.A((J.N(e_437) * (0.12d + (k_438 * 0.1d))), 1.15d, (1.75d - (k_438 * 0.1d))), J.A(((-1.15d) - (k_438 * 0.18d)), 0d, ((-J.N(e_437)) * 0.3d)));
} } }
_ = J.M(s_426, N.add, ref S[406], tube_10(J.A(J.A((J.N(e_437) * 0.35d), (-0.6d), 0.1d), J.A((J.N(e_437) * 0.38d), (-0.95d), 0.15d)), J.A(0.2d, 0.1d), 10d, 0d, default(Val)), D_428);
{ double k_439 = (-1d);
for (; (k_439 <= 1d); k_439++) { { _ = J.M(s_426, N.add, ref S[407], tube_10(J.A(J.A((J.N(e_437) * 0.38d), (-0.95d), 0.15d), J.A(((J.N(e_437) * 0.38d) + (k_439 * 0.14d)), (-1.05d), 0.42d), J.A(((J.N(e_437) * 0.38d) + (k_439 * 0.17d)), (-1.22d), 0.5d)), J.A(0.07d, 0.06d, 0.01d), 7d, 0d, default(Val)), 14723136d);
} } }
return default(Val);
}));
{ double k_440 = (-3d);
for (; (k_440 <= 3d); k_440++) { { _ = J.M(s_426, N.add, ref S[408], blade_12((Val)((1.7d - (Math.Abs(k_440) * 0.12d))), 0.42d, 0.06d, 0.35d), J.F1((_82, v_441) => ((J.Yn(v_441, ref S[410]) > 1.15d) ? C_4((Val)(P_429)) : C_4((Val)(D_428)))), J.A((k_440 * 0.1d), (0.1d + (Math.Abs(k_440) * (-0.02d))), (-1.2d)), J.A((((-Math.PI) / 2d) - 0.08d), 0d, (k_440 * 0.17d)));
} } }
_ = J.M(s_426, N.mesh, ref S[411], body_425, g_424);
Val wings_432 = J.M(J.A((-1d), 1d), N.map, ref S[412], J.F1((_83, e_442) => { Val w_443 = grp_19(g_424, J.A((J.N(e_442) * 0.7d), 0.3d, 0.2d));
Val q_444 = J.New((Val)Sculpt_13);
_ = J.Set(w_443, N.sd, ref S[413], e_442);
_ = J.M(q_444, N.add, ref S[414], tube_10(J.A(J.A(0d, 0d, 0.2d), J.A((J.N(e_442) * 1.3d), 0.12d, 0.5d), J.A((J.N(e_442) * 2.7d), 0.08d, 0.25d)), J.A(0.34d, 0.24d, 0.13d), 12d, 0d, default(Val)), N_427);
{ double k_445 = 0d;
for (; (k_445 < 13d); k_445++) { { double L_449 = default(double);
double t_446 = (k_445 / 12d);
double x_447 = (0.15d + (t_446 * 2.7d));
double a_448 = (0.1d + ((t_446 * t_446) * 1.25d));
L_449 = ((1.5d + (t_446 * 0.95d)) - ((t_446 > 0.9d) ? 0.25d : 0d));
_ = J.M(q_444, N.add, ref S[415], blade_12((Val)(L_449), 0.46d, 0.05d, 0.35d), J.F1((_84, v_450) => ((J.Yn(v_450, ref S[417]) > (L_449 * 0.72d)) ? C_4((Val)(P_429)) : C_4((Val)(D_428)))), J.A((J.N(e_442) * x_447), (0.02d + ((k_445 % 2d) * 0.02d)), (0.35d - (t_446 * 0.15d))), J.A(((-Math.PI) / 2d), 0d, ((-J.N(e_442)) * a_448)));
if ((k_445 < 11d)) { _ = J.M(q_444, N.add, ref S[418], blade_12((Val)((L_449 * 0.52d)), 0.42d, 0.1d, 0.35d), N_427, J.A((J.N(e_442) * x_447), 0.12d, (0.42d - (t_446 * 0.12d))), J.A((((-Math.PI) / 2d) + 0.06d), 0d, (((-J.N(e_442)) * a_448) * 0.9d)));
}
if ((k_445 < 10d)) { _ = J.M(q_444, N.add, ref S[419], blade_12((Val)((L_449 * 0.28d)), 0.36d, 0.12d, 0.35d), 12110058d, J.A((J.N(e_442) * x_447), 0.2d, (0.46d - (t_446 * 0.1d))), J.A((((-Math.PI) / 2d) + 0.1d), 0d, (((-J.N(e_442)) * a_448) * 0.8d)));
}
} } }
_ = J.M(q_444, N.mesh, ref S[420], body_425, w_443);
return w_443;
}));
{ Arr t29 = (kept20 ??= J.It(J.A((-1d), 1d))); for (int it29 = 0; it29 < t29.n; it29++) { Val e_451 = t29.a[it29];
{ _ = glowEye_20(g_424, g_424, lidded_21(0.13d, e_451, 0.3d, 0.5d), 14217471d, J.A((J.N(e_451) * 0.36d), 0.92d, 2.2d), (J.N(e_451) * 0.7d));
} } }
return J.O(L11, wings_432);
}), J.F3((self85, par_452, mat_453, k_454) => { Val s_456 = default(Val);
Val P_457 = default(Val);
double G_458 = default(double);
Val wide_459 = default(Val);
Val tall_460 = default(Val);
Val g_455 = grp_19(par_452, default(Val));
s_456 = J.New((Val)Sculpt_13);
P_457 = mix_14(12111044d, 16777215d);
G_458 = 14200928d;
wide_459 = J.GetK(J.A(1d, 0.84d, 1.14d), k_454);
tall_460 = J.GetK(J.A(1.08d, 1.3d, 0.95d), k_454);
_ = J.M(s_456, N.add, ref S[421], egg_8((0.82d * J.N(wide_459)), (1d * J.N(tall_460)), 0.55d, J.F2((_86, v_463, u_464) => { if ((J.Zn(u_464, ref S[423]) < (-0.1d))) { _ = J.Set(v_463, N.z, ref S[424], (-0.05d));
}
if ((J.Yn(u_464, ref S[426]) < 0d)) { _ = J.Set(v_463, N.x, ref S[429], (J.Xn(v_463, ref S[427]) * (1d + (J.Yn(u_464, ref S[428]) * 0.28d))));
}
double n_465 = (Math.Exp((-Math.Pow((J.Xn(u_464, ref S[430]) * 6d), 2d))) * Math.Exp((-Math.Pow(((J.Yn(u_464, ref S[431]) - 0.05d) * 3.2d), 2d))));
_ = J.Set(v_463, N.z, ref S[434], (J.Zn(v_463, ref S[432]) + ((Lib.Max(0d, J.Zn(u_464, ref S[433])) * n_465) * 0.24d)));
{ Arr t30 = (kept21 ??= J.It(J.A((-1d), 1d))); for (int it30 = 0; it30 < t30.n; it30++) { Val e_466 = t30.a[it30];
{ double d_467 = Lib.Hypot(((J.Xn(u_464, ref S[435]) - (J.N(e_466) * 0.4d)) * 3.6d), ((J.Yn(u_464, ref S[436]) - 0.2d) * 5d));
if (((d_467 < 1d) && (J.Zn(u_464, ref S[438]) > 0d))) { _ = J.Set(v_463, N.z, ref S[440], (J.Zn(v_463, ref S[439]) - ((1d - d_467) * 0.22d)));
}
} } }
return default(Val);
}), 40d, default(Val)), J.F1((_87, v_468) => J.C(P_457, ((J.Yn(v_468, ref S[441]) * 0.5d) + 0.7d))));
_ = J.M(s_456, N.pair, ref S[442], J.F1((_88, e_469) => { _ = J.M(s_456, N.add, ref S[443], egg_8(0.2d, (0.1d + (J.Eq(k_454, (Val)(1d)) ? 0.05d : 0d)), 0.07d, J.F1((_89, v_470) => { _ = J.Set(v_470, N.y, ref S[447], (J.Yn(v_470, ref S[444]) + ((J.Xn(v_470, ref S[445]) * J.Xn(v_470, ref S[446])) * (-2.2d))));
return default(Val);
}), default(Val), default(Val)), 792084d, J.A(((J.N(e_469) * 0.33d) * J.N(wide_459)), (0.2d * J.N(tall_460)), 0.46d), J.A(0d, (J.N(e_469) * 0.3d), 0d));
_ = J.M(s_456, N.add, ref S[448], tube_10(J.A(J.A((J.N(e_469) * 0.12d), (0.42d * J.N(tall_460)), 0.52d), J.A(((J.N(e_469) * 0.36d) * J.N(wide_459)), (0.52d * J.N(tall_460)), 0.46d), J.A(((J.N(e_469) * 0.6d) * J.N(wide_459)), (0.36d * J.N(tall_460)), 0.3d)), J.A(0.035d, 0.06d, 0.02d), 8d, 0d, default(Val)), G_458);
_ = J.M(s_456, N.add, ref S[449], tube_10(J.A(J.A(((J.N(e_469) * 0.34d) * J.N(wide_459)), 0.02d, 0.48d), J.A(((J.N(e_469) * 0.33d) * J.N(wide_459)), (-0.28d), 0.46d)), J.A(0.045d, 0.012d), 7d, 0d, default(Val)), G_458);
return default(Val);
}));
Val mw_461 = J.GetK(J.A(0.2d, 0.14d, 0.27d), k_454);
Val mh_462 = J.GetK(J.A(0.22d, 0.3d, 0.15d), k_454);
_ = J.M(s_456, N.add, ref S[450], egg_8(J.N(J.Add(mw_461, (Val)(0.06d))), J.N(J.Add(mh_462, (Val)(0.06d))), 0.08d, default(Val), default(Val), default(Val)), G_458, J.A(0d, ((-0.46d) * J.N(tall_460)), 0.41d));
_ = J.M(s_456, N.add, ref S[451], egg_8(J.N(mw_461), J.N(mh_462), 0.1d, default(Val), default(Val), default(Val)), 792084d, J.A(0d, ((-0.46d) * J.N(tall_460)), 0.42d));
_ = J.M(s_456, N.add, ref S[452], egg_8(0.1d, 0.13d, 0.06d, default(Val), default(Val), default(Val)), G_458, J.A(0d, (0.66d * J.N(tall_460)), 0.42d));
_ = J.M(s_456, N.add, ref S[453], egg_8(0.055d, 0.075d, 0.05d, default(Val), default(Val), default(Val)), 10154200d, J.A(0d, (0.66d * J.N(tall_460)), 0.46d));
_ = J.M(s_456, N.add, ref S[454], tube_10(J.M((Val)J.A0().AddAll(Lib.Array(13d)), N.map, ref S[455], J.F2((_90, __471, i_472) => { double a_473 = ((-2.1d) + ((J.N(i_472) / 12d) * 4.2d));
return J.A(((Lib.Sin(a_473) * 0.86d) * J.N(wide_459)), ((Lib.Cos(a_473) * 1.02d) * J.N(tall_460)), 0d);
})), J.A(0.05d, 0.1d, 0.12d, 0.1d, 0.05d), 10d, 40d, default(Val)), G_458);
{ double i_474 = 0d;
for (; (i_474 < 9d); i_474++) { { double a_475 = ((-1.5d) + (i_474 * 0.375d));
_ = J.M(s_456, N.add, ref S[456], blade_12((Val)((0.55d + ((i_474 == 4d) ? 0.35d : ((i_474 % 2d) * 0.16d)))), 0.24d, (-0.25d), 0.35d), (J.T((i_474 % 2d)) ? 8046776d : 15267054d), J.A(((Lib.Sin(a_475) * 0.82d) * J.N(wide_459)), ((Lib.Cos(a_475) * 0.98d) * J.N(tall_460)), (-0.06d)), J.A(0d, 0d, (-a_475)));
} } }
{ double i_476 = 0d;
for (; (i_476 < 9d); i_476++) { { double x_477 = (((i_476 - 4d) * 0.17d) * J.N(wide_459));
_ = J.M(s_456, N.add, ref S[457], blade_12((Val)(((1.9d - (Math.Abs((i_476 - 4d)) * 0.13d)) + ((i_476 % 2d) * 0.3d))), 0.3d, (-0.35d), 0.35d), (J.T((i_476 % 2d)) ? 9097408d : 13625568d), J.A(x_477, (-0.3d), ((-0.12d) - ((i_476 % 2d) * 0.06d))), J.A(Math.PI, 0d, (x_477 * 0.25d)));
} } }
_ = J.M(s_456, N.mesh, ref S[458], mat_453, g_455);
return g_455;
}), J.F3((self91, g_478, stalkM_479, capM_480) => { Val s_481 = default(Val);
Val T_482 = default(Val);
double D_483 = default(double);
Val R_486 = default(Val);
s_481 = J.New((Val)Sculpt_13);
T_482 = mix_14(14206112d, 16774368d);
D_483 = 11045480d;
_ = J.M(s_481, N.add, ref S[459], lathe_11(J.A(J.A(0.9d, 0.02d), J.A(1.5d, 0.05d), J.A(1.55d, 0.4d), J.A(1.2d, 1.1d), J.A(1.02d, 2d), J.A(1.08d, 2.8d), J.A(1.05d, 3.3d), J.A(0.7d, 3.85d), J.A(0.02d, 4d)), J.F3((_92, v_488, a_489, k_490) => { double w_491 = (1d + ((0.03d * Lib.Sin((J.N(a_489) * 9d))) * (1d - J.N(k_490))));
_ = J.Set(v_488, N.x, ref S[461], (J.Xn(v_488, ref S[460]) * w_491));
_ = J.Set(v_488, N.z, ref S[463], (J.Zn(v_488, ref S[462]) * w_491));
return default(Val);
}), 36d), J.F1((_93, v_492) => J.C(T_482, (J.Yn(v_492, ref S[464]) / 3d))));
_ = J.M(s_481, N.add, ref S[465], lathe_11(J.A(J.A(1d, 0.25d), J.A(1.35d, 0.08d), J.A(1.62d, (-0.28d)), J.A(1.5d, (-0.22d)), J.A(1.05d, 0.1d)), J.F2((_94, v_493, a_494) => { _ = J.Set(v_493, N.y, ref S[469], (J.Yn(v_493, ref S[466]) + ((Lib.Sin((J.N(a_494) * 11d)) * 0.09d) * (Lib.Hypot(J.Xn(v_493, ref S[467]), J.Zn(v_493, ref S[468])) - 1d))));
return default(Val);
}), 60d), 16771272d, J.A(0d, 1.55d, 0d));
_ = J.M(s_481, N.pair, ref S[470], J.F1((_95, e_495) => { _ = J.M(s_481, N.add, ref S[471], tube_10(J.A(J.A((J.N(e_495) * 0.85d), 1.75d, 0.25d), J.A((J.N(e_495) * 1.45d), 1.35d, 0.5d), J.A((J.N(e_495) * 1.35d), 1d, 0.95d)), J.A(0.24d, 0.24d, 0.2d), 12d, 0d, default(Val)), J.M(J.C(T_482, 0.8d), N.getHex, ref S[472]));
_ = J.M(s_481, N.add, ref S[473], egg_8(0.3d, 0.27d, 0.3d, default(Val), default(Val), default(Val)), 16773336d, J.A((J.N(e_495) * 1.33d), 0.98d, 1d));
_ = J.M(s_481, N.add, ref S[474], egg_8(0.5d, 0.26d, 0.68d, default(Val), default(Val), default(Val)), D_483, J.A((J.N(e_495) * 0.62d), 0.18d, 0.95d));
_ = J.M(s_481, N.add, ref S[475], tube_10(J.A(J.A((J.N(e_495) * 0.12d), 2.42d, 1.02d), J.A((J.N(e_495) * 0.42d), 2.72d, 1d), J.A((J.N(e_495) * 0.78d), 2.68d, 0.78d)), J.A(0.07d, 0.1d, 0.03d), 8d, 0d, default(Val)), 8018498d);
_ = J.M(s_481, N.add, ref S[476], egg_8(0.24d, 0.13d, 0.08d, default(Val), default(Val), default(Val)), 15243904d, J.A((J.N(e_495) * 0.66d), 1.98d, 0.8d), J.A(0d, (J.N(e_495) * 0.6d), 0d));
return default(Val);
}));
_ = J.M(s_481, N.add, ref S[477], tube_10(J.A(J.A((-0.34d), 1.86d, 0.98d), J.A(0d, 1.98d, 1.05d), J.A(0.34d, 1.86d, 0.98d)), J.A(0.03d, 0.05d, 0.03d), 8d, 0d, default(Val)), 5913136d);
_ = J.M(s_481, N.add, ref S[478], egg_8(0.17d, 0.14d, 0.16d, default(Val), default(Val), default(Val)), 15781800d, J.A(0d, 2.2d, 1.06d));
Val stalk_484 = J.M(s_481, N.mesh, ref S[479], stalkM_479, g_478);
{ Arr t31 = (kept22 ??= J.It(J.A((-1d), 1d))); for (int it31 = 0; it31 < t31.n; it31++) { Val e_496 = t31.a[it31];
{ Val w_497 = glowEye_20(g_478, g_478, lidded_21(0.27d, e_496, 0.3d, 0.45d), 16774880d, J.A((J.N(e_496) * 0.42d), 2.4d, 0.93d), (J.N(e_496) * 0.3d));
Val pu_498 = glowEye_20(g_478, w_497, egg_8(0.1d, 0.13d, 0.05d, default(Val), default(Val), default(Val)), 2757664d, J.A(((-J.N(e_496)) * 0.04d), (-0.06d), 0.1d), 0d);
_ = J.Set(J.Get(pu_498, N.scale, ref S[481]), N.y, ref S[482], 0.9d);
} } }
Val c_485 = J.New((Val)Sculpt_13);
R_486 = mix_14(13118032d, 16738930d);
_ = J.M(c_485, N.add, ref S[483], lathe_11(J.A(J.A(0.35d, 0.02d), J.A(0.7d, (-0.06d)), J.A(0.95d, (-0.12d)), J.A(1.02d, (-0.02d)), J.A(0.98d, 0.2d), J.A(0.84d, 0.5d), J.A(0.58d, 0.8d), J.A(0.28d, 0.96d), J.A(0.01d, 1d)), J.F2((_96, v_499, a_500) => { if ((J.Yn(v_499, ref S[485]) < 0.1d)) { _ = J.Set(v_499, N.y, ref S[487], (J.Yn(v_499, ref S[486]) + (Lib.Sin((J.N(a_500) * 8d)) * 0.02d)));
}
return default(Val);
}), 44d), J.F1((_97, v_501) => (((J.Yn(v_501, ref S[489]) < (-0.03d)) && (Lib.Hypot(J.Xn(v_501, ref S[492]), J.Zn(v_501, ref S[493])) < 0.97d)) ? C_4((Val)(16770244d)) : J.C(R_486, J.Y(v_501, ref S[494])))));
{ double k_502 = 0d;
for (; (k_502 < 13d); k_502++) { { double a_503 = (k_502 * 2.4d);
double t_504 = (0.2d + (Math.Sqrt((k_502 / 13d)) * 0.68d));
double y_505 = (Math.Sqrt((1d - (t_504 * t_504))) * 0.98d);
double r_506 = (0.06d + (((k_502 * 7d) % 4d) * 0.024d));
Val o_507 = (Val)new Three.Object3D();
_ = J.M(J.Get(o_507, N.position, ref S[495]), N.set, ref S[496], (Lib.Cos(a_503) * t_504), y_505, (Lib.Sin(a_503) * t_504));
_ = J.M(o_507, N.lookAt, ref S[497], ((Lib.Cos(a_503) * t_504) * 2d), (y_505 * 2d), ((Lib.Sin(a_503) * t_504) * 2d));
_ = J.M(J.Get(o_507, N.scale, ref S[498]), N.set, ref S[499], r_506, r_506, 0.04d);
_ = J.M(o_507, N.updateMatrix, ref S[500]);
_ = J.M(c_485, N.put, ref S[501], egg_8(1d, 1d, 1d, Val.Null, 10d, default(Val)), 16774372d, J.Get(o_507, N.matrix, ref S[502]));
} } }
{ double k_508 = 0d;
for (; (k_508 < 7d); k_508++) { { double a_509 = ((k_508 / 7d) * TAU_5);
_ = J.M(c_485, N.add, ref S[503], tube_10(J.A(J.A(0d, 0d, 0d), J.A(0d, 0.2d, 0d), J.A(0d, (0.36d + (J.T((k_508 % 2d)) ? 0d : 0.1d)), 0d)), J.A(0.07d, 0.06d, 0.005d), 7d, 0d, default(Val)), 15777872d, J.A((Lib.Sin(a_509) * 0.3d), 0.92d, (Lib.Cos(a_509) * 0.3d)), J.A((Lib.Cos(a_509) * 0.3d), 0d, ((-Lib.Sin(a_509)) * 0.3d)));
_ = J.M(c_485, N.add, ref S[504], egg_8(0.05d, 0.05d, 0.05d, Val.Null, 8d, default(Val)), (J.T((k_508 % 2d)) ? 10119935d : 7000319d), J.A((Lib.Sin(a_509) * 0.36d), 0.98d, (Lib.Cos(a_509) * 0.36d)));
} } }
Val capMesh_487 = J.M(c_485, N.mesh, ref S[505], capM_480, g_478, J.A(0d, 3.2d, 0d));
return J.O(L12, stalk_484, capMesh_487);
}), J.F2((self98, g_510, shellM_511) => { Val up_518 = default(Val);
double rib_512(double x_519, double z_520) => Lib.Cos((Lib.Atan2(x_519, (z_520 + 3.4d)) * 26d));
Val shell_513(bool up_521) => egg_8(3.05d, (up_521 ? 1.75d : 1.3d), 3d, J.F2((_101, v_522, u_523) => { double k_524 = rib_512(J.Xn(v_522, ref S[506]), J.Zn(v_522, ref S[507]));
double r_525 = Lib.Hypot(J.Xn(u_523, ref S[508]), J.Zn(u_523, ref S[509]));
double away_526 = Lib.Min(1d, ((J.Zn(v_522, ref S[510]) + 3.1d) / 1.6d));
if ((up_521 ? (J.Yn(u_523, ref S[512]) < 0d) : (J.Yn(u_523, ref S[514]) > 0d))) { _ = J.Set(v_522, N.y, ref S[515], ((-0.02d) * (up_521 ? 1d : (-1d))));
} else { _ = J.Set(v_522, N.y, ref S[517], (J.Yn(v_522, ref S[516]) + (((((up_521 ? 1d : (-1d)) * k_524) * 0.11d) * r_525) * away_526)));
}
if ((r_525 > 0.86d)) { _ = J.Set(v_522, N.y, ref S[519], (J.Yn(v_522, ref S[518]) + ((((k_524 * 0.16d) * away_526) * (r_525 - 0.86d)) / 0.14d)));
}
_ = J.Set(v_522, N.x, ref S[521], (J.Xn(v_522, ref S[520]) * (1d + ((r_525 > 0.9d) ? (k_524 * 0.02d) : 0d))));
return default(Val);
}), 84d, default(Val));
Val band_514(Val v_527) { double d_528 = Lib.Hypot(J.Xn(v_527, ref S[522]), (J.Zn(v_527, ref S[523]) + 2.8d));
Val a_529 = J.C(mix_14(10139864d, 15785192d), (0.5d + (0.5d * Lib.Sin((d_528 * 3.1d)))));
return J.M(a_529, N.lerp, ref S[524], C_4((Val)(5929626d)), (Lib.Max(0d, (-rib_512(J.Xn(v_527, ref S[525]), J.Zn(v_527, ref S[526])))) * 0.35d));
}
Val lo_515 = J.New((Val)Sculpt_13);
_ = J.M(lo_515, N.add, ref S[527], shell_513(false), J.F1((_103, v_530) => (((J.Yn(v_530, ref S[529]) > (-0.05d)) && (Lib.Hypot(J.Xn(v_530, ref S[532]), J.Zn(v_530, ref S[533])) < 2.75d)) ? C_4((Val)(15239840d)) : band_514(v_530))));
_ = J.M(lo_515, N.add, ref S[534], egg_8(2.3d, 0.35d, 2.1d, J.F2((_104, v_531, u_532) => { _ = J.Set(v_531, N.y, ref S[538], (J.Yn(v_531, ref S[535]) + ((Lib.Sin((J.Xn(u_532, ref S[536]) * 9d)) * 0.06d) + (Lib.Sin((J.Zn(u_532, ref S[537]) * 8d)) * 0.06d))));
return default(Val);
}), default(Val), default(Val)), 15769776d, J.A(0d, 0.02d, 0.1d));
Val lower_516 = J.M(lo_515, N.mesh, ref S[539], shellM_511, g_510, J.A(0d, 1.35d, 0d));
Val lid_517 = grp_19(g_510, J.A(0d, 1.4d, (-2.6d)));
up_518 = J.New((Val)Sculpt_13);
_ = J.M(up_518, N.add, ref S[540], shell_513(true), J.F1((_105, v_533) => (((J.Yn(v_533, ref S[542]) < 0.01d) && (Lib.Hypot(J.Xn(v_533, ref S[545]), J.Zn(v_533, ref S[546])) < 2.75d)) ? C_4((Val)(13660296d)) : band_514(v_533))), J.A(0d, 0.02d, 2.6d));
_ = J.M(up_518, N.pair, ref S[547], J.F1((_106, e_534) => J.M(up_518, N.add, ref S[548], egg_8(0.8d, 0.16d, 0.55d, default(Val), default(Val), default(Val)), 9086148d, J.A((J.N(e_534) * 0.75d), 0.05d, (-0.1d)), J.A(0d, (J.N(e_534) * 0.3d), 0d))));
{ Arr t33 = (kept23 ??= J.It(J.A(J.A((-1.2d), 1.4d, 0.34d), J.A((-0.85d), 1.15d, 0.24d), J.A(1.5d, 2.6d, 0.3d), J.A(0.5d, 0.7d, 0.22d)))); for (int it33 = 0; it33 < t33.n; it33++) { Val x_535 = J.At(t33.a[it33], 0d);
Val z_536 = J.At(t33.a[it33], 1d);
Val r_537 = J.At(t33.a[it33], 2d);
{ double y_538 = (Math.Sqrt(Lib.Max(0d, ((1d - Math.Pow((J.N(x_535) / 3.05d), 2d)) - Math.Pow(((J.N(z_536) - 2.6d) / 3d), 2d)))) * 1.75d);
_ = J.M(up_518, N.add, ref S[549], lathe_11(J.A(J.A((J.N(r_537) * 1.15d), (-0.2d)), J.A((J.N(r_537) * 0.75d), (J.N(r_537) * 0.9d)), J.A((J.N(r_537) * 0.45d), (J.N(r_537) * 0.95d)), J.A((J.N(r_537) * 0.4d), (J.N(r_537) * 0.4d)), J.A(0.01d, (J.N(r_537) * 0.35d))), Val.Null, 12d), 14210244d, J.A(x_535, y_538, z_536), J.A(((J.N(z_536) - 2.6d) * 0.2d), 0d, ((-J.N(x_535)) * 0.25d)));
} } }
{ double k_539 = (-2d);
for (; (k_539 <= 2d); k_539++) { { _ = J.M(up_518, N.add, ref S[550], blade_12((Val)((1.5d + ((double)(J.I(k_539) & J.I(1d)) * 0.5d))), 0.22d, 0.5d, 0.35d), (J.T((double)(J.I(k_539) & J.I(1d))) ? 3836522d : 4892794d), J.A(((k_539 * 0.35d) - 0.6d), 1d, 0.5d), J.A((-0.5d), (k_539 * 0.5d), (k_539 * 0.2d)));
} } }
_ = J.M(up_518, N.mesh, ref S[551], shellM_511, lid_517);
{ double k_540 = (-3d);
for (; (k_540 <= 3d); k_540++) { { double a_541 = (k_540 * 0.36d);
Val q_542 = grp_19(lid_517, J.A((Lib.Sin(a_541) * 2.95d), (-0.02d), (2.6d + (Lib.Cos(a_541) * 2.9d))));
_ = J.Set(J.Get(q_542, N.rotation, ref S[553]), N.y, ref S[554], a_541);
_ = glowEye_20(g_510, q_542, egg_8(0.15d, 0.15d, 0.12d, Val.Null, 12d, default(Val)), 12580095d, J.A(0d, 0.02d, 0.05d), 0d);
_ = glowEye_20(g_510, q_542, egg_8(0.07d, 0.085d, 0.05d, Val.Null, 10d, default(Val)), 1192008d, J.A(0d, 0.02d, 0.15d), 0d);
} } }
return J.O(L13, lower_516, lid_517);
}), J.F2((self107, b_543, mat_544) => { Val N_545 = default(Val);
Val s_547 = default(Val);
double T_549 = default(double);
N_545 = mix_14(12102296d, 16777215d);
Val dent_546(double n_552, Val sd_553) { Val R_554 = default(Val);
Val d_555 = default(Val);
R_554 = rnd_6(sd_553);
d_555 = J.M((Val)J.A0().AddAll(Lib.Array(n_552)), N.map, ref S[555], J.F0((_109) => { double y_556 = ((J.N(J.C(R_554)) * 1.6d) - 0.8d);
double a_557 = (J.N(J.C(R_554)) * TAU_5);
double h_558 = Math.Sqrt((1d - (y_556 * y_556)));
return J.A(V_3((Val)((Lib.Sin(a_557) * h_558)), (Val)(y_556), (Val)((Lib.Cos(a_557) * h_558))), (0.22d + (J.N(J.C(R_554)) * 0.14d)));
}));
return J.F2((_110, v_559, u_560) => { { Arr t35 = J.It(d_555); for (int it35 = 0; it35 < t35.n; it35++) { Val q_561 = J.At(t35.a[it35], 0d);
Val w_562 = J.At(t35.a[it35], 1d);
{ double k_563 = (1d - (J.N(J.M(u_560, N.distanceTo, ref S[556], q_561)) / J.N(w_562)));
if ((k_563 > 0d)) { _ = J.M(v_559, N.multiplyScalar, ref S[557], (1d - (((0.09d * k_563) * k_563) * (3d - (2d * k_563)))));
}
} } }
_ = J.M(v_559, N.multiplyScalar, ref S[558], (1d + (0.02d * Lib.Sin(((J.Yn(u_560, ref S[559]) * 17d) + (J.Xn(u_560, ref S[560]) * 3d))))));
return default(Val);
});
}
s_547 = J.New((Val)Sculpt_13);
_ = J.M(s_547, N.add, ref S[561], egg_8(1.75d, 1.95d, 1.45d, J.F2((_111, v_564, u_565) => { _ = J.C(dent_546(26d, (Val)(3d)), v_564, u_565);
if ((J.Yn(u_565, ref S[563]) < 0d)) { _ = J.Set(v_564, N.z, ref S[566], (J.Zn(v_564, ref S[564]) * (1d - (J.Yn(u_565, ref S[565]) * 0.16d))));
}
return default(Val);
}), 44d, default(Val)), J.F1((_112, v_566) => J.C(N_545, ((J.Yn(v_566, ref S[567]) * 0.25d) + 0.6d))), J.A(0d, 2.65d, 0d));
_ = J.M(s_547, N.add, ref S[568], tube_10(J.A(J.A(0d, 3.9d, 0d), J.A(0d, 4.4d, 0.1d)), J.A(0.95d, 0.8d), 18d, 0d, default(Val)), J.M(J.C(N_545, 0.4d), N.getHex, ref S[569]));
_ = J.M(s_547, N.add, ref S[570], egg_8(1.05d, 0.9d, 0.95d, dent_546(9d, (Val)(8d)), 34d, default(Val)), J.M(J.C(N_545, 0.8d), N.getHex, ref S[571]), J.A(0d, 4.75d, 0.12d));
_ = J.M(s_547, N.pair, ref S[572], J.F1((_113, e_567) => { _ = J.M(s_547, N.add, ref S[573], tube_10(J.A(J.A((J.N(e_567) * 0.1d), 5.02d, 0.98d), J.A((J.N(e_567) * 0.4d), 5.12d, 1d), J.A((J.N(e_567) * 0.76d), 4.98d, 0.72d)), J.A(0.1d, 0.17d, 0.1d), 10d, 0d, default(Val)), J.M(J.C(N_545, 0.6d), N.getHex, ref S[574]));
_ = J.M(s_547, N.add, ref S[575], egg_8(0.62d, 0.5d, 0.6d, dent_546(5d, J.Add((Val)(5d), e_567)), default(Val), default(Val)), J.M(J.C(N_545, 0.7d), N.getHex, ref S[576]), J.A((J.N(e_567) * 1.5d), 3.85d, 0d));
return default(Val);
}));
_ = J.M(s_547, N.add, ref S[577], egg_8(0.24d, 0.2d, 0.22d, default(Val), default(Val), default(Val)), J.M(J.C(N_545, 0.9d), N.getHex, ref S[578]), J.A(0d, 4.72d, 1.06d));
_ = J.M(s_547, N.add, ref S[579], egg_8(0.42d, 0.09d, 0.08d, J.F1((_114, v_568) => { _ = J.Set(v_568, N.y, ref S[583], (J.Yn(v_568, ref S[580]) - ((J.Xn(v_568, ref S[581]) * J.Xn(v_568, ref S[582])) * 0.7d)));
return default(Val);
}), default(Val), default(Val)), 3813418d, J.A(0d, 4.36d, 0.95d));
{ double k_569 = 0d;
for (; (k_569 < 9d); k_569++) { { double a_570 = (k_569 * 2.4d);
double y_571 = (1.5d + ((k_569 % 4d) * 0.4d));
_ = J.M(s_547, N.add, ref S[584], tube_10(J.A(J.A((Lib.Sin(a_570) * 1.55d), (y_571 + 0.5d), (Lib.Cos(a_570) * 1.3d)), J.A((Lib.Sin(a_570) * 1.66d), y_571, (Lib.Cos(a_570) * 1.42d)), J.A((Lib.Sin(a_570) * 1.6d), (y_571 - 0.35d), (Lib.Cos(a_570) * 1.38d))), J.A(0.08d, 0.13d, 0.17d), 8d, 0d, default(Val)), J.M(J.C(N_545, 0.35d), N.getHex, ref S[585]));
} } }
_ = J.M(s_547, N.mesh, ref S[586], mat_544, b_543);
Val h_548 = J.New((Val)Sculpt_13);
T_549 = 12083770d;
_ = J.M(h_548, N.add, ref S[587], lathe_11(J.M(J.A(J.A(0.02d, 1.35d), J.A(0.62d, 1.3d), J.A(0.95d, 0.95d), J.A(0.98d, 0.45d), J.A(0.8d, 0.08d), J.A(0.95d, (-0.08d)), J.A(1.02d, (-0.12d))), N.reverse, ref S[588]), J.F2((_115, v_572, a_573) => { if ((J.Yn(v_572, ref S[590]) < 0d)) { _ = J.Set(v_572, N.y, ref S[592], (J.Yn(v_572, ref S[591]) + (Lib.Max(0d, Lib.Sin(((J.N(a_573) * 3d) + 1d))) * 0.2d)));
}
return default(Val);
}), 32d), J.F1((_116, v_574) => ((Math.Abs((J.Yn(v_574, ref S[594]) - 0.62d)) < 0.14d) ? C_4((Val)(15257760d)) : C_4((Val)(T_549)))));
_ = J.M(h_548, N.add, ref S[595], tube_10(J.A(J.A(0.92d, 0.95d, 0d), J.A(1.4d, 0.95d, 0d), J.A(1.4d, 0.4d, 0d), J.A(0.96d, 0.3d, 0d)), J.A(0.09d, 0.1d, 0.1d, 0.09d), 9d, 0d, default(Val)), T_549);
_ = J.M(h_548, N.add, ref S[596], blade_12((Val)(0.7d), 0.3d, 0.4d, 0.35d), 8040522d, J.A(0.1d, 1.3d, 0d), J.A(0.2d, 0d, (-0.3d)));
_ = J.M(h_548, N.add, ref S[597], blade_12((Val)(0.5d), 0.24d, 0.4d, 0.35d), 9225306d, J.A(0d, 1.3d, 0d), J.A((-0.2d), 2d, 0.4d));
_ = J.Set(J.Get(J.M(h_548, N.mesh, ref S[600], skin_7(default(Val)), b_543, J.A(0d, 5.25d, 0d)), N.rotation, ref S[601]), N.z, ref S[602], 0.14d);
Val arms_550 = J.M(J.A((-1d), 1d), N.map, ref S[603], J.F1((_117, e_575) => { Val g_576 = grp_19(b_543, J.A((J.N(e_575) * 1.8d), 3.4d, 0d));
Val q_577 = J.New((Val)Sculpt_13);
_ = J.M(q_577, N.add, ref S[604], tube_10(J.A(J.A(0d, 0.3d, 0d), J.A((J.N(e_575) * 0.15d), (-0.9d), 0.05d), J.A((J.N(e_575) * 0.05d), (-2.1d), 0.15d)), J.A(0.45d, 0.5d, 0.66d), 18d, 0d, default(Val)), J.M(J.C(N_545, 0.6d), N.getHex, ref S[605]));
_ = J.M(q_577, N.add, ref S[606], egg_8(0.76d, 0.66d, 0.6d, dent_546(6d, (Val)(11d)), default(Val), default(Val)), J.M(J.C(N_545, 0.8d), N.getHex, ref S[607]), J.A((J.N(e_575) * 0.05d), (-2.5d), 0.2d));
{ double k_578 = 0d;
for (; (k_578 < 3d); k_578++) { { _ = J.M(q_577, N.add, ref S[608], tube_10(J.A(J.A(0d, 0d, 0d), J.A(0d, (-0.35d), 0.1d), J.A(0d, (-0.55d), 0.3d)), J.A(0.24d, 0.23d, 0.2d), 10d, 0d, default(Val)), J.M(J.C(N_545, 0.7d), N.getHex, ref S[609]), J.A(((J.N(e_575) * 0.05d) + ((k_578 - 1d) * 0.42d)), (-2.75d), 0.32d));
} } }
_ = J.M(q_577, N.add, ref S[610], tube_10(J.A(J.A(((-J.N(e_575)) * 0.5d), (-2.35d), 0.3d), J.A(((-J.N(e_575)) * 0.8d), (-2.6d), 0.55d)), J.A(0.2d, 0.2d), 10d, 0d, default(Val)), J.M(J.C(N_545, 0.7d), N.getHex, ref S[611]));
_ = J.M(q_577, N.mesh, ref S[612], mat_544, g_576);
return g_576;
}));
Val legs_551 = J.M(J.A((-1d), 1d), N.map, ref S[613], J.F1((_118, e_579) => { Val g_580 = grp_19(b_543, J.A((J.N(e_579) * 0.8d), 1.4d, 0d));
Val q_581 = J.New((Val)Sculpt_13);
_ = J.M(q_581, N.add, ref S[614], tube_10(J.A(J.A(0d, 0.3d, 0d), J.A((J.N(e_579) * 0.05d), (-0.6d), 0d), J.A((J.N(e_579) * 0.08d), (-1.2d), 0.05d)), J.A(0.6d, 0.62d, 0.78d), 18d, 0d, default(Val)), J.M(J.C(N_545, 0.5d), N.getHex, ref S[615]));
_ = J.M(q_581, N.add, ref S[616], egg_8(0.85d, 0.36d, 1d, J.F1((_119, v_582) => { _ = J.Set(v_582, N.y, ref S[618], Lib.Max(J.Yn(v_582, ref S[617]), (-0.14d)));
return default(Val);
}), default(Val), default(Val)), J.M(J.C(N_545, 0.4d), N.getHex, ref S[619]), J.A((J.N(e_579) * 0.08d), (-1.2d), 0.22d));
_ = J.M(q_581, N.mesh, ref S[620], mat_544, g_580);
return g_580;
}));
return J.O(L14, arms_550, legs_551, J.M(J.A((-1d), 1d), N.map, ref S[621], J.F1((_120, e_583) => glowEye_20(b_543, b_543, lidded_21(0.19d, e_583, 0.3d, 0.25d), 16760944d, J.A((J.N(e_583) * 0.4d), 4.8d, 0.93d), (J.N(e_583) * 0.4d)))));
}), J.F2((self121, b_584, mat_585) => { Val M_586 = default(Val);
Val s_587 = default(Val);
double F_588 = default(double);
Val col_589 = default(Val);
M_586 = mix_14(4086316d, 8824912d);
s_587 = J.New((Val)Sculpt_13);
F_588 = 11043422d;
col_589 = J.F1((_122, u_592) => J.C(M_586, ((J.Yn(u_592, ref S[622]) * 0.5d) + 0.5d)));
_ = J.M(s_587, N.add, ref S[623], egg_8(1.5d, 1.6d, 1.2d, default(Val), default(Val), default(Val)), 4216878d, J.A(0d, 2.4d, 0d));
_ = J.MN(s_587, N.shag, ref S[624], J.L(J.A(0d, 2.4d, 0d), J.A(1.5d, 1.6d, 1.2d), 420d, 0.72d, 0.2d, col_589, 0.85d));
_ = J.M(s_587, N.add, ref S[625], egg_8(0.95d, 1.05d, 0.3d, default(Val), default(Val), default(Val)), 9662542d, J.A(0d, 2.35d, 1.02d), J.A(0.1d, 0d, 0d));
_ = J.M(s_587, N.add, ref S[626], egg_8(0.98d, 0.95d, 0.9d, default(Val), default(Val), default(Val)), 4216878d, J.A(0d, 4.15d, 0.1d));
_ = J.MN(s_587, N.shag, ref S[627], J.L(J.A(0d, 4.15d, 0.1d), J.A(0.98d, 0.95d, 0.9d), 240d, 0.6d, 0.17d, col_589, 0.8d, J.F1((_123, u_593) => (Val)(!((((J.Zn(u_593, ref S[629]) > 0.5d) && (Math.Abs(J.Xn(u_593, ref S[631])) < 0.72d)) && (J.Yn(u_593, ref S[633]) < 0.55d)) && (J.Yn(u_593, ref S[635]) > (-0.7d)))))));
_ = J.M(s_587, N.add, ref S[636], egg_8(0.7d, 0.66d, 0.36d, J.F2((_124, v_594, u_595) => { _ = J.Set(v_594, N.x, ref S[641], (J.Xn(v_594, ref S[637]) * ((J.Yn(u_595, ref S[639]) < 0d) ? (1d + (J.Yn(u_595, ref S[640]) * (-0.12d))) : 1d)));
return default(Val);
}), default(Val), default(Val)), F_588, J.A(0d, 4.1d, 0.74d));
_ = J.M(s_587, N.add, ref S[642], egg_8(0.52d, 0.36d, 0.36d, default(Val), default(Val), default(Val)), 12622450d, J.A(0d, 3.76d, 0.98d));
_ = J.M(s_587, N.pair, ref S[643], J.F1((_125, e_596) => { _ = J.M(s_587, N.add, ref S[644], tube_10(J.A(J.A((J.N(e_596) * 0.05d), 4.4d, 1.08d), J.A((J.N(e_596) * 0.34d), 4.47d, 1.08d), J.A((J.N(e_596) * 0.64d), 4.32d, 0.88d)), J.A(0.1d, 0.14d, 0.07d), 9d, 0d, default(Val)), 5137972d);
_ = J.M(s_587, N.add, ref S[645], egg_8(0.06d, 0.05d, 0.05d, Val.Null, 9d, default(Val)), 4863012d, J.A((J.N(e_596) * 0.11d), 3.96d, 1.3d));
_ = J.M(s_587, N.add, ref S[646], egg_8(0.28d, 0.42d, 0.14d, default(Val), default(Val), default(Val)), F_588, J.A((J.N(e_596) * 0.86d), 4.12d, 0.5d), J.A(0d, (J.N(e_596) * 0.5d), 0d));
_ = J.M(s_587, N.add, ref S[647], egg_8(0.2d, 0.24d, 0.1d, default(Val), default(Val), default(Val)), F_588, J.A((J.N(e_596) * 1.08d), 4.25d, 0.05d));
return default(Val);
}));
_ = J.M(s_587, N.add, ref S[648], tube_10(J.A(J.A((-0.36d), 3.66d, 1.24d), J.A(0d, 3.74d, 1.34d), J.A(0.36d, 3.66d, 1.24d)), J.A(0.025d, 0.045d, 0.025d), 8d, 0d, default(Val)), 5913130d);
_ = J.MN(s_587, N.shag, ref S[649], J.L(J.A(0d, 3.5d, 0.75d), J.A(0.42d, 0.3d, 0.45d), 60d, 0.85d, 0.13d, 12634256d, 0.95d, J.F1((_126, u_597) => (Val)(((J.Yn(u_597, ref S[651]) < 0.1d) && (J.Zn(u_597, ref S[653]) > (-0.2d)))))));
Val leaf_590 = J.A(5941308d, 9227336d, 14202940d, 15239738d);
{ double k_598 = 0d;
for (; (k_598 < 22d); k_598++) { { double a_599 = (k_598 * 2.4d);
double r_600 = ((k_598 < 11d) ? 0.72d : 0.5d);
_ = J.M(s_587, N.add, ref S[654], blade_12((Val)(((k_598 < 11d) ? 0.95d : 1.25d)), 0.42d, 0.3d, 0.35d), J.At(leaf_590, (k_598 % 4d)), J.A((Lib.Sin(a_599) * r_600), (4.82d + ((k_598 < 11d) ? 0d : 0.12d)), ((Lib.Cos(a_599) * r_600) + 0.05d)), J.A(((k_598 < 11d) ? 0.85d : 0.35d), a_599, 0d));
} } }
{ double k_601 = 0d;
for (; (k_601 < 5d); k_601++) { { double a_602 = ((-0.8d) + (k_601 * 0.4d));
_ = J.M(s_587, N.add, ref S[655], egg_8(0.13d, 0.13d, 0.13d, Val.Null, 12d, default(Val)), (J.T((k_601 % 2d)) ? 16738906d : 16766042d), J.A((Lib.Sin(a_602) * 0.86d), 4.92d, ((Lib.Cos(a_602) * 0.8d) + 0.1d)));
} } }
_ = J.M(s_587, N.mesh, ref S[656], mat_585, b_584);
Val limb_591(Val p_603, double L_604, double r_605, double hand_606) => J.F1((_128, e_607) => { Val g_608 = grp_19(b_584, J.A((J.N(e_607) * J.N(J.At(p_603, 0d))), J.At(p_603, 1d), J.At(p_603, 2d)));
Val q_609 = J.New((Val)Sculpt_13);
_ = J.M(q_609, N.add, ref S[657], tube_10(J.A(J.A(0d, 0.15d, 0d), J.A((J.N(e_607) * 0.12d), ((-L_604) * 0.5d), 0.05d), J.A(0d, (-L_604), 0.1d)), J.A(r_605, (r_605 * 0.9d), (r_605 * 0.75d)), 14d, 0d, default(Val)), 4216878d);
{ double k_610 = 0d;
for (; (k_610 < 3d); k_610++) { { _ = J.MN(q_609, N.shag, ref S[658], J.L(J.A((J.N(e_607) * 0.08d), ((-L_604) * (0.12d + (k_610 * 0.32d))), 0.05d), J.A((r_605 * 1.02d), (L_604 * 0.24d), (r_605 * 1.02d)), 62d, 0.62d, 0.16d, col_589, 0.92d, Val.Null, (k_610 + 2d)));
} } }
_ = J.M(q_609, N.add, ref S[659], egg_8(hand_606, (hand_606 * 0.8d), hand_606, default(Val), default(Val), default(Val)), F_588, J.A(0d, ((-L_604) - 0.12d), 0.14d));
{ double k_611 = 0d;
for (; (k_611 < 4d); k_611++) { { _ = J.M(q_609, N.add, ref S[660], tube_10(J.A(J.A(0d, 0d, 0d), J.A(0d, (-0.28d), 0.12d), J.A(0d, (-0.42d), 0.36d)), J.A(0.14d, 0.13d, 0.11d), 8d, 0d, default(Val)), F_588, J.A((((k_611 - 1.5d) * hand_606) * 0.52d), ((-L_604) - 0.25d), 0.24d));
} } }
_ = J.M(q_609, N.mesh, ref S[661], mat_585, g_608);
return g_608;
});
return J.O(L14, J.M(J.A((-1d), 1d), N.map, ref S[662], limb_591(J.A(1.45d, 3.2d, 0d), 2.6d, 0.42d, 0.48d)), J.M(J.A((-1d), 1d), N.map, ref S[663], limb_591(J.A(0.75d, 1.2d, 0d), 1.05d, 0.5d, 0.46d)), J.M(J.A((-1d), 1d), N.map, ref S[664], J.F1((_129, e_612) => glowEye_20(b_584, b_584, lidded_21(0.15d, e_612, 0.3d, 0.35d), 14221194d, J.A((J.N(e_612) * 0.3d), 4.24d, 1.04d), (J.N(e_612) * 0.25d)))));
}), J.F2((self130, b_613, mat_614) => { Val s_615 = default(Val);
Val W_616 = default(Val);
double D_617 = default(double);
s_615 = J.New((Val)Sculpt_13);
W_616 = mix_14(11577496d, 16183524d);
D_617 = 5918282d;
Val R_618 = rnd_6((Val)(4d));
Val curl_619 = tube_10(J.M((Val)J.A0().AddAll(Lib.Array(9d)), N.map, ref S[665], J.F2((_131, __622, i_623) => { double a_624 = (J.N(i_623) * 0.95d);
double r_625 = (0.27d * (1d - (J.N(i_623) / 12d)));
return J.A((Lib.Cos(a_624) * r_625), (Lib.Sin(a_624) * r_625), (J.N(i_623) * 0.02d));
})), J.A(0.13d, 0.15d, 0.14d, 0.09d), 5d, 12d, default(Val));
_ = J.M(s_615, N.add, ref S[666], egg_8(1.5d, 1.35d, 2.05d, default(Val), default(Val), default(Val)), 11577496d, J.A(0d, 2.45d, 0d));
{ double i_626 = 0d;
for (; (i_626 < 150d); i_626++) { { double y_627 = (1d - ((2d * (i_626 + 0.5d)) / 150d));
double a_628 = (i_626 * 2.39996d);
double h_629 = Math.Sqrt((1d - (y_627 * y_627)));
Val o_630 = (Val)new Three.Object3D();
double x_631 = (Lib.Cos(a_628) * h_629);
double z_632 = (Lib.Sin(a_628) * h_629);
if ((z_632 > 0.86d)) { continue;
}
_ = J.M(J.Get(o_630, N.position, ref S[667]), N.set, ref S[668], (x_631 * 1.52d), (2.45d + (y_627 * 1.37d)), (z_632 * 2.07d));
_ = J.M(o_630, N.lookAt, ref S[669], (x_631 * 4d), (2.45d + (y_627 * 4d)), (z_632 * 4d));
_ = J.M(o_630, N.rotateZ, ref S[670], (J.N(J.C(R_618)) * 6d));
_ = J.M(J.Get(o_630, N.scale, ref S[671]), N.setScalar, ref S[672], (0.95d + (J.N(J.C(R_618)) * 0.45d)));
_ = J.M(o_630, N.updateMatrix, ref S[673]);
_ = J.M(s_615, N.put, ref S[674], curl_619, J.M(J.C(W_616, (((y_627 * 0.5d) + 0.35d) + (J.N(J.C(R_618)) * 0.3d))), N.getHex, ref S[675]), J.Get(o_630, N.matrix, ref S[676]));
} } }
_ = J.M(s_615, N.add, ref S[677], tube_10(J.A(J.A(0d, 2.9d, 1.4d), J.A(0d, 3.15d, 1.95d)), J.A(0.75d, 0.62d), 16d, 0d, default(Val)), D_617);
_ = J.M(s_615, N.add, ref S[678], egg_8(0.62d, 0.66d, 0.72d, default(Val), default(Val), default(Val)), D_617, J.A(0d, 3.25d, 2.15d));
_ = J.M(s_615, N.add, ref S[679], tube_10(J.A(J.A(0d, 3.2d, 2.3d), J.A(0d, 2.95d, 2.85d), J.A(0d, 2.78d, 3.15d)), J.A(0.55d, 0.42d, 0.34d), 16d, 0d, default(Val)), D_617);
_ = J.M(s_615, N.add, ref S[680], egg_8(0.3d, 0.2d, 0.16d, default(Val), default(Val), default(Val)), 3024420d, J.A(0d, 2.88d, 3.36d));
_ = J.MN(s_615, N.shag, ref S[681], J.L(J.A(0d, 3.72d, 2d), J.A(0.5d, 0.25d, 0.42d), 46d, 0.42d, 0.12d, J.M(J.C(W_616, 0.8d), N.getHex, ref S[682]), 0.8d));
_ = J.MN(s_615, N.shag, ref S[683], J.L(J.A(0d, 2.55d, 2.95d), J.A(0.2d, 0.12d, 0.2d), 26d, 0.75d, 0.08d, J.M(J.C(W_616, 0.6d), N.getHex, ref S[684]), 0.95d, J.F1((_132, u_633) => (Val)((J.Yn(u_633, ref S[686]) < 0.3d)))));
_ = J.M(s_615, N.pair, ref S[687], J.F1((_133, e_634) => { _ = J.M(s_615, N.add, ref S[688], egg_8(0.36d, 0.1d, 0.17d, default(Val), default(Val), default(Val)), D_617, J.A((J.N(e_634) * 0.9d), 3.2d, 2d), J.A(0d, 0d, (J.N(e_634) * (-0.35d))));
_ = J.M(s_615, N.add, ref S[689], tube_10(J.A(J.A((J.N(e_634) * 0.12d), 3.58d, 2.68d), J.A((J.N(e_634) * 0.36d), 3.56d, 2.62d), J.A((J.N(e_634) * 0.58d), 3.42d, 2.42d)), J.A(0.07d, 0.1d, 0.05d), 8d, 0d, default(Val)), 4471352d);
return default(Val);
}));
_ = J.MN(s_615, N.shag, ref S[690], J.L(J.A(0d, 2.4d, (-2.05d)), J.A(0.3d, 0.3d, 0.25d), 34d, 0.5d, 0.12d, J.M(J.C(W_616, 0.7d), N.getHex, ref S[691]), 0.8d));
_ = J.M(s_615, N.mesh, ref S[692], mat_614, b_613);
Val horns_620 = J.M(J.A((-1d), 1d), N.map, ref S[693], J.F1((_134, e_635) => { Val h_636 = J.New((Val)Sculpt_13);
_ = spiral_22(e_635, 0.95d, 5.6d, 0.36d, 0.75d, 14732442d, h_636, J.A(0d, 0d, 0d), J.A(0d, 0d, 0d));
return J.M(h_636, N.mesh, ref S[694], mat_614, b_613, J.A((J.N(e_635) * 0.4d), 3.72d, 1.95d));
}));
Val legs_621 = J.M(J.A(J.A((-0.8d), 1.2d), J.A(0.8d, 1.2d), J.A((-0.8d), (-1.2d)), J.A(0.8d, (-1.2d))), N.map, ref S[695], J.F1((_135, p135_0) => { Val x_637 = J.At(p135_0, 0d);
Val z_638 = J.At(p135_0, 1d);
Val g_639 = grp_19(b_613, J.A(x_637, 1.4d, z_638));
Val q_640 = J.New((Val)Sculpt_13);
_ = J.M(q_640, N.add, ref S[696], tube_10(J.A(J.A(0d, 0.2d, 0d), J.A(0d, (-0.6d), ((J.N(z_638) > 0d) ? 0.06d : (-0.1d))), J.A(0d, (-1.2d), 0d)), J.A(0.4d, 0.24d, 0.2d), 12d, 0d, default(Val)), D_617);
_ = J.MN(q_640, N.shag, ref S[697], J.L(J.A(0d, (-0.05d), 0d), J.A(0.42d, 0.42d, 0.42d), 44d, 0.5d, 0.14d, J.M(J.C(W_616, 0.45d), N.getHex, ref S[698]), 0.85d));
_ = J.M(q_640, N.add, ref S[699], egg_8(0.28d, 0.22d, 0.34d, J.F1((_136, v_641) => { _ = J.Set(v_641, N.y, ref S[701], Lib.Max(J.Yn(v_641, ref S[700]), (-0.13d)));
return default(Val);
}), 16d, default(Val)), 2761762d, J.A(0d, (-1.27d), 0.06d));
_ = J.M(q_640, N.mesh, ref S[702], mat_614, g_639);
return g_639;
}));
return J.O(L15, horns_620, legs_621, J.M(J.A((-1d), 1d), N.map, ref S[703], J.F1((_137, e_642) => glowEye_20(b_613, b_613, lidded_21(0.13d, e_642, 0.25d, 0.4d), 16765066d, J.A((J.N(e_642) * 0.42d), 3.36d, 2.66d), (J.N(e_642) * 0.7d)))));
}), J.F2((self138, b_643, robeM_644) => { Val R_646 = default(Val);
double G_647 = default(double);
double Z_648 = default(double);
Val m_650 = default(Val);
Val Y_651 = default(Val);
Val s_645 = J.New((Val)Sculpt_13);
R_646 = mix_14(4856884d, 10107466d);
G_647 = 14725708d;
Z_648 = 10121272d;
_ = J.M(s_645, N.add, ref S[704], lathe_11(J.A(J.A(1.9d, 0.02d), J.A(2.05d, 0.12d), J.A(1.75d, 1d), J.A(1.35d, 2.1d), J.A(1.05d, 3d), J.A(1.05d, 3.6d), J.A(0.55d, 4d), J.A(0.4d, 4.1d)), J.F3((_139, v_653, a_654, k_655) => { double f_656 = (1d - J.N(k_655));
double w_657 = (1d + ((0.09d * f_656) * Lib.Sin((J.N(a_654) * 11d))));
_ = J.Set(v_653, N.x, ref S[706], (J.Xn(v_653, ref S[705]) * w_657));
_ = J.Set(v_653, N.z, ref S[708], (J.Zn(v_653, ref S[707]) * w_657));
return default(Val);
}), 88d), J.F1((_140, v_658) => J.C(R_646, ((J.Yn(v_658, ref S[709]) / 4d) + (0.12d * Lib.Sin((Lib.Atan2(J.Xn(v_658, ref S[710]), J.Zn(v_658, ref S[711])) * 11d)))))));
_ = J.M(s_645, N.add, ref S[712], lathe_11(J.A(J.A(1.94d, 0.04d), J.A(2.1d, 0.16d), J.A(2d, 0.42d)), J.F2((_141, v_659, a_660) => { double w_661 = (1d + (0.09d * Lib.Sin((J.N(a_660) * 11d))));
_ = J.Set(v_659, N.x, ref S[714], (J.Xn(v_659, ref S[713]) * w_661));
_ = J.Set(v_659, N.z, ref S[716], (J.Zn(v_659, ref S[715]) * w_661));
return default(Val);
}), 88d), G_647);
_ = J.M(s_645, N.add, ref S[717], egg_8(0.36d, 1.7d, 0.1d, Val.Null, 20d, default(Val)), G_647, J.A(0d, 2.1d, 1.28d), J.A((-0.32d), 0d, 0d));
{ double k_662 = 0d;
for (; (k_662 < 4d); k_662++) { { _ = J.M(s_645, N.add, ref S[718], egg_8(0.12d, 0.12d, 0.08d, Val.Null, 12d, default(Val)), 16773312d, J.A(0d, (3.2d - (k_662 * 0.6d)), (1.1d + (k_662 * 0.2d))));
} } }
_ = J.M(s_645, N.add, ref S[719], lathe_11(J.A(J.A(0.45d, 0.3d), J.A(1.1d, 0.12d), J.A(1.5d, (-0.12d)), J.A(1.42d, (-0.16d)), J.A(0.95d, 0d)), J.F2((_142, v_663, a_664) => { double r_665 = Lib.Hypot(J.Xn(v_663, ref S[720]), J.Zn(v_663, ref S[721]));
_ = J.Set(v_663, N.y, ref S[723], (J.Yn(v_663, ref S[722]) + ((Lib.Sin((J.N(a_664) * 17d)) * 0.13d) * (r_665 - 0.45d))));
return default(Val);
}), 100d), 16050904d, J.A(0d, 4d, 0d));
_ = J.M(s_645, N.add, ref S[724], egg_8(0.92d, 1d, 0.85d, default(Val), default(Val), default(Val)), Z_648, J.A(0d, 4.75d, (-0.08d)));
_ = J.M(s_645, N.add, ref S[725], lathe_11(J.A(J.A(0.5d, 0.2d), J.A(0.85d, 0.05d), J.A(1.9d, 0d), J.A(2.05d, 0.06d), J.A(2d, 0.14d), J.A(0.9d, 0.2d), J.A(0.8d, 0.4d), J.A(0.86d, 1d), J.A(0.7d, 1.12d), J.A(0.01d, 1.05d)), J.F2((_143, v_666, a_667) => { double r_668 = Lib.Hypot(J.Xn(v_666, ref S[726]), J.Zn(v_666, ref S[727]));
if ((r_668 > 1d)) { _ = J.Set(v_666, N.y, ref S[729], (J.Yn(v_666, ref S[728]) + ((Lib.Sin(((J.N(a_667) * 2d) + 1.2d)) * 0.22d) * (r_668 - 1d))));
}
return default(Val);
}), 60d), J.F1((_144, v_669) => ((((J.Yn(v_669, ref S[731]) > 0.22d) && (J.Yn(v_669, ref S[733]) < 0.46d)) && (Lib.Hypot(J.Xn(v_669, ref S[736]), J.Zn(v_669, ref S[737])) > 0.7d)) ? C_4((Val)(G_647)) : C_4((Val)(4857912d)))), J.A(0d, 5.5d, (-0.05d)), J.A((-0.1d), 0d, 0.08d));
{ double k_670 = 0d;
for (; (k_670 < 5d); k_670++) { { _ = J.M(s_645, N.add, ref S[738], blade_12((Val)((2.1d - (k_670 * 0.22d))), 0.5d, 0.45d, 0.35d), J.At(J.A(16050904d, 15231578d, 15777872d, 6994096d, 16050904d), k_670), J.A(0.75d, 5.95d, ((-0.1d) - (k_670 * 0.08d))), J.A(((-0.75d) - (k_670 * 0.16d)), 0.5d, ((-0.45d) + (k_670 * 0.1d))));
} } }
_ = J.M(s_645, N.mesh, ref S[739], robeM_644, b_643);
Val arms_649 = J.M(J.A((-1d), 1d), N.map, ref S[740], J.F1((_145, e_671) => { Val g_672 = grp_19(b_643, J.A((J.N(e_671) * 1.1d), 3.55d, 0d));
Val q_673 = J.New((Val)Sculpt_13);
_ = J.M(q_673, N.add, ref S[741], tube_10(J.A(J.A(((-J.N(e_671)) * 0.2d), 0.1d, 0d), J.A((J.N(e_671) * 0.35d), (-0.7d), 0.2d), J.A((J.N(e_671) * 0.4d), (-1.5d), 0.65d)), J.A(0.42d, 0.46d, 0.68d), 18d, 0d, default(Val)), J.F1((_146, v_674) => J.C(R_646, (0.5d + (J.Yn(v_674, ref S[742]) * 0.2d)))));
_ = J.M(q_673, N.add, ref S[743], lathe_11(J.A(J.A(0.7d, (-0.08d)), J.A(0.78d, 0d), J.A(0.7d, 0.1d)), default(Val), 28d), G_647, J.A((J.N(e_671) * 0.41d), (-1.52d), 0.68d), J.A(0.6d, 0d, 0d));
_ = J.M(q_673, N.add, ref S[744], egg_8(0.32d, 0.34d, 0.24d, default(Val), default(Val), default(Val)), Z_648, J.A((J.N(e_671) * 0.42d), (-1.85d), 0.85d));
{ double k_675 = 0d;
for (; (k_675 < 4d); k_675++) { { _ = J.M(q_673, N.add, ref S[745], tube_10(J.A(J.A(0d, 0d, 0d), J.A(0d, (-0.22d), 0.06d), J.A(0d, (-0.4d), 0.2d)), J.A(0.09d, 0.085d, 0.06d), 8d, 0d, default(Val)), Z_648, J.A(((J.N(e_671) * 0.42d) + ((k_675 - 1.5d) * 0.15d)), (-2.02d), 0.9d));
} } }
_ = J.M(q_673, N.mesh, ref S[746], robeM_644, g_672);
return g_672;
}));
m_650 = J.New((Val)Sculpt_13);
Y_651 = mix_14(13144108d, 16769162d);
_ = J.M(m_650, N.add, ref S[747], egg_8(0.82d, 0.92d, 0.42d, J.F2((_147, v_676, u_677) => { if ((J.Zn(u_677, ref S[749]) < 0d)) { _ = J.Set(v_676, N.z, ref S[751], (J.Zn(v_676, ref S[750]) * 0.2d));
}
double n_678 = Math.Exp(((-Math.Pow((J.Xn(u_677, ref S[752]) * 6d), 2d)) - Math.Pow((J.Yn(u_677, ref S[753]) * 3.4d), 2d)));
_ = J.Set(v_676, N.z, ref S[756], (J.Zn(v_676, ref S[754]) + ((Lib.Max(0d, J.Zn(u_677, ref S[755])) * n_678) * 0.2d)));
return default(Val);
}), 36d, default(Val)), J.F1((_148, v_679) => J.C(Y_651, ((J.Yn(v_679, ref S[757]) * 0.5d) + 0.55d))));
{ double k_680 = 0d;
for (; (k_680 < 16d); k_680++) { { double a_681 = ((k_680 / 16d) * TAU_5);
if ((Math.Abs((a_681 - Math.PI)) < 0.3d)) { continue;
}
_ = J.M(m_650, N.add, ref S[758], (J.T((k_680 % 2d)) ? tube_10(J.A(J.A(0d, 0d, 0d), J.A(0.05d, 0.22d, 0d), J.A((-0.04d), 0.44d, 0d)), J.A(0.09d, 0.07d, 0.01d), 8d, 0d, default(Val)) : blade_12((Val)(0.5d), 0.26d, 0d, 0.35d)), (J.T((k_680 % 2d)) ? 15247416d : 16767088d), J.A((Lib.Sin(a_681) * 0.78d), (Lib.Cos(a_681) * 0.88d), 0.04d), J.A(0d, 0d, (-a_681)));
} } }
_ = J.M(m_650, N.pair, ref S[759], J.F1((_149, e_682) => { _ = J.M(m_650, N.add, ref S[760], egg_8(0.21d, 0.13d, 0.06d, J.F1((_150, v_683) => { _ = J.Set(v_683, N.y, ref S[763], (J.Yn(v_683, ref S[761]) + ((J.Xn(v_683, ref S[762]) * J.N(e_682)) * 0.35d)));
return default(Val);
}), default(Val), default(Val)), 2364424d, J.A((J.N(e_682) * 0.32d), 0.16d, 0.36d), J.A(0d, (J.N(e_682) * 0.35d), 0d));
_ = J.M(m_650, N.add, ref S[764], egg_8(0.15d, 0.09d, 0.05d, default(Val), default(Val), default(Val)), 14182986d, J.A((J.N(e_682) * 0.46d), (-0.2d), 0.31d), J.A(0d, (J.N(e_682) * 0.6d), 0d));
_ = J.M(m_650, N.add, ref S[765], tube_10(J.A(J.A((J.N(e_682) * 0.12d), 0.38d, 0.43d), J.A((J.N(e_682) * 0.36d), 0.5d, 0.37d), J.A((J.N(e_682) * 0.6d), 0.36d, 0.24d)), J.A(0.035d, 0.05d, 0.02d), 8d, 0d, default(Val)), 10512928d);
return default(Val);
}));
_ = J.M(m_650, N.add, ref S[766], tube_10(J.A(J.A((-0.42d), (-0.36d), 0.3d), J.A((-0.2d), (-0.52d), 0.36d), J.A(0d, (-0.55d), 0.38d), J.A(0.2d, (-0.52d), 0.36d), J.A(0.42d, (-0.36d), 0.3d)), J.A(0.03d, 0.06d, 0.07d, 0.06d, 0.03d), 8d, 18d, default(Val)), 5909528d);
Val mask_652 = J.M(m_650, N.mesh, ref S[767], robeM_644, b_643, J.A(0d, 4.72d, 0.72d));
return J.O(L16, arms_649, mask_652, J.M(J.A((-1d), 1d), N.map, ref S[768], J.F1((_151, e_684) => glowEye_20(b_643, b_643, egg_8(0.085d, 0.075d, 0.05d, Val.Null, 12d, default(Val)), 16765040d, J.A((J.N(e_684) * 0.32d), 4.88d, 1.12d), 0d))));
}), J.F2((self152, b_685, mat_686) => { Val s_687 = default(Val);
Val H_688 = default(Val);
double D_689 = default(double);
double I_690 = default(double);
s_687 = J.New((Val)Sculpt_13);
H_688 = mix_14(10137792d, 6057602d);
D_689 = 9082016d;
I_690 = 16183004d;
Val fold_691 = J.F1((_153, t_693) => (Val)((1d + ((0.035d * Lib.Sin((J.N(t_693) * 60d))) * ((J.N(t_693) > 0.55d) ? 1d : 0.25d)))));
_ = J.M(s_687, N.add, ref S[769], tube_10(J.A(J.A(0d, 0.45d, (-3.6d)), J.A(0d, 0.6d, (-2.7d)), J.A(0d, 1.15d, (-1.2d)), J.A(0d, 1.65d, 0.4d), J.A(0d, 2d, 1.5d), J.A(0d, 2.25d, 2.2d)), J.A(0.3d, 0.65d, 1.45d, 1.75d, 1.45d, 1.05d), 34d, 80d, fold_691), J.F1((_154, v_694) => J.C(H_688, ((J.Yn(v_694, ref S[770]) - 0.3d) * 0.36d))));
_ = J.M(s_687, N.add, ref S[771], egg_8(1.05d, 0.98d, 1d, default(Val), default(Val), default(Val)), J.M(J.C(H_688, 0.75d), N.getHex, ref S[772]), J.A(0d, 2.3d, 2.15d));
_ = J.M(s_687, N.pair, ref S[773], J.F1((_155, e_695) => { _ = J.M(s_687, N.add, ref S[774], egg_8(0.46d, 0.4d, 0.42d, default(Val), default(Val), default(Val)), 12107972d, J.A((J.N(e_695) * 0.34d), 1.9d, 3d));
{ double k_696 = 0d;
for (; (k_696 < 7d); k_696++) { { _ = J.M(s_687, N.add, ref S[775], tube_10(J.A(J.A(0d, 0d, 0d), J.A((J.N(e_695) * 0.25d), (-0.12d), 0.2d), J.A((J.N(e_695) * 0.42d), (-0.42d), 0.24d)), J.A(0.022d, 0.016d, 0.004d), 5d, 6d, default(Val)), 16052456d, J.A((J.N(e_695) * (0.3d + ((k_696 % 3d) * 0.13d))), (1.86d - ((double)(J.I(k_696) >> (J.I(1d) & 31)) * 0.08d)), (3.34d - ((k_696 % 3d) * 0.06d))));
} } }
_ = J.M(s_687, N.add, ref S[776], tube_10(J.A(J.A((J.N(e_695) * 0.14d), 2.8d, 2.92d), J.A((J.N(e_695) * 0.42d), 2.86d, 2.86d), J.A((J.N(e_695) * 0.72d), 2.7d, 2.6d)), J.A(0.09d, 0.14d, 0.06d), 9d, 0d, default(Val)), J.M(J.C(H_688, 1d), N.getHex, ref S[777]));
_ = J.M(s_687, N.add, ref S[778], egg_8(0.95d, 0.16d, 0.5d, J.F2((_156, v_697, u_698) => { _ = J.Set(v_697, N.y, ref S[781], (J.Yn(v_697, ref S[779]) - ((J.Xn(u_698, ref S[780]) * J.N(e_695)) * 0.1d)));
return default(Val);
}), default(Val), default(Val)), D_689, J.A((J.N(e_695) * 1.75d), 0.32d, 1d), J.A(0d, (J.N(e_695) * (-0.5d)), (J.N(e_695) * (-0.18d))));
{ double k_699 = 0d;
for (; (k_699 < 3d); k_699++) { { _ = J.M(s_687, N.add, ref S[782], egg_8(0.12d, 0.08d, 0.2d, Val.Null, 10d, default(Val)), 4870750d, J.A((J.N(e_695) * (2.25d - (k_699 * 0.12d))), 0.2d, ((1.35d + (k_699 * 0.22d)) - 0.2d)));
} } }
_ = J.M(s_687, N.add, ref S[783], egg_8(0.38d, 0.1d, 0.9d, default(Val), default(Val), default(Val)), D_689, J.A((J.N(e_695) * 0.42d), 0.35d, (-4.05d)), J.A(0d, (J.N(e_695) * (-0.4d)), 0d));
return default(Val);
}));
_ = J.M(s_687, N.add, ref S[784], egg_8(0.24d, 0.17d, 0.18d, default(Val), default(Val), default(Val)), 3817032d, J.A(0d, 2.2d, 3.22d));
_ = J.M(s_687, N.add, ref S[785], egg_8(0.5d, 0.28d, 0.4d, default(Val), default(Val), default(Val)), 9068648d, J.A(0d, 1.6d, 2.85d));
_ = J.M(s_687, N.add, ref S[786], tube_10(J.A(J.A((-0.95d), 2.5d, 1.35d), J.A((-0.6d), 3.05d, 1.2d), J.A((-0.2d), 3.3d, 1.35d)), J.A(0.02d, 0.06d, 0.02d), 7d, 0d, default(Val)), 13148320d);
{ double k_700 = 0d;
for (; (k_700 < 17d); k_700++) { { double z_701 = (1.3d - (k_700 * 0.21d));
double t_702 = Lib.Sin((k_700 * 5.1d));
_ = J.M(s_687, N.add, ref S[787], tube_10(J.A(J.A(0d, (-0.2d), 0d), J.A(0d, 0.35d, (-0.08d)), J.A((t_702 * 0.05d), (0.62d + ((k_700 % 3d) * 0.22d)), (-0.25d))), J.A(0.17d, 0.12d, 0.01d), 6d, 0d, default(Val)), (J.T((k_700 % 3d)) ? 14217468d : 16777215d), J.A((t_702 * 0.5d), ((3.15d - (Math.Abs((z_701 - 0.5d)) * 0.36d)) - (Math.Abs(t_702) * 0.1d)), z_701), J.A(0d, 0d, ((-t_702) * 0.4d)));
} } }
_ = J.M(s_687, N.mesh, ref S[788], mat_686, b_685);
Val tusks_692 = J.M(J.A((-1d), 1d), N.map, ref S[789], J.F1((_157, e_703) => { Val q_704 = J.New((Val)Sculpt_13);
_ = J.M(q_704, N.add, ref S[790], tube_10(J.A(J.A(0d, 0.2d, 0d), J.A((J.N(e_703) * 0.08d), (-0.6d), 0.16d), J.A((J.N(e_703) * 0.12d), (-1.35d), 0.1d), J.A((J.N(e_703) * 0.05d), (-1.85d), (-0.12d))), J.A(0.2d, 0.19d, 0.13d, 0.015d), 12d, 24d, default(Val)), J.F1((_158, v_705) => J.C(mix_14(I_690, 14203016d), (J.Yn(v_705, ref S[791]) + 0.4d))));
return J.M(q_704, N.mesh, ref S[792], mat_686, b_685, J.A((J.N(e_703) * 0.42d), 1.72d, 3.05d));
}));
return J.O(L17, tusks_692, J.M(J.A((-1d), 1d), N.map, ref S[793], J.F1((_159, e_706) => glowEye_20(b_685, b_685, lidded_21(0.13d, e_706, 0.25d, 0.4d), 10149887d, J.A((J.N(e_706) * 0.46d), 2.6d, 2.95d), (J.N(e_706) * 0.5d)))));
}), J.F2((self160, b_707, mat_708) => { double I_710 = default(double);
double D_711 = default(double);
double R_712 = default(double);
Val head_713 = default(Val);
Val h_714 = default(Val);
Val s_709 = J.New((Val)Sculpt_13);
I_710 = 8160402d;
D_711 = 4080462d;
R_712 = 11036746d;
_ = J.M(s_709, N.add, ref S[794], egg_8(1.15d, 1d, 1.85d, Val.Null, 40d, 3d), I_710, J.A(0d, 2.1d, (-0.1d)));
{ double k_716 = 0d;
for (; (k_716 < 5d); k_716++) { { double z_717 = (1.25d - (k_716 * 0.68d));
_ = J.M(s_709, N.add, ref S[795], egg_8((1.24d - (Math.Abs((k_716 - 2d)) * 0.03d)), 0.62d, 0.42d, J.F2((_161, v_718, u_719) => { if ((J.Zn(u_719, ref S[797]) < 0d)) { _ = J.Set(v_718, N.y, ref S[801], (J.Yn(v_718, ref S[798]) + ((J.Zn(u_719, ref S[799]) * J.Zn(u_719, ref S[800])) * 0.16d)));
}
_ = J.Set(v_718, N.y, ref S[803], Lib.Max(J.Yn(v_718, ref S[802]), (-0.35d)));
return default(Val);
}), 30d, 2.6d), (J.T((k_716 % 2d)) ? D_711 : 5923182d), J.A(0d, 2.68d, z_717), J.A(0.12d, 0d, 0d));
{ double j_720 = (-3d);
for (; (j_720 <= 3d); j_720++) { { _ = J.M(s_709, N.add, ref S[804], egg_8(0.065d, 0.065d, 0.065d, Val.Null, 8d, default(Val)), 13159636d, J.A((Lib.Sin((j_720 * 0.38d)) * 1.2d), (2.72d + (Lib.Cos((j_720 * 0.38d)) * 0.5d)), (z_717 + 0.33d)));
} } }
} } }
_ = J.M(s_709, N.add, ref S[805], egg_8(1d, 0.5d, 1.6d, default(Val), default(Val), default(Val)), D_711, J.A(0d, 1.45d, (-0.1d)));
{ Arr t38 = (kept24 ??= J.It(J.A((-1d), 1d))); for (int it38 = 0; it38 < t38.n; it38++) { Val e_721 = t38.a[it38];
{ { double k_722 = 0d;
for (; (k_722 < 4d); k_722++) { { _ = J.M(s_709, N.add, ref S[806], egg_8(0.05d, 0.3d, 0.1d, Val.Null, 10d, default(Val)), 16747066d, J.A((J.N(e_721) * 1.14d), 1.95d, (0.55d - (k_722 * 0.42d))));
} } }
} } }
_ = J.M(s_709, N.add, ref S[807], tube_10(J.A(J.A(0d, 2.5d, (-1.8d)), J.A(0d, 2.9d, (-2.2d)), J.A(0d, 2.6d, (-2.5d))), J.A(0.14d, 0.12d, 0.06d), 10d, 0d, default(Val)), R_712);
_ = J.M(s_709, N.mesh, ref S[808], mat_708, b_707);
head_713 = grp_19(b_707, J.A(0d, 2.5d, 1.9d));
h_714 = J.New((Val)Sculpt_13);
_ = J.M(h_714, N.add, ref S[809], tube_10(J.A(J.A(0d, 0d, (-0.5d)), J.A(0d, 0.05d, 0.1d)), J.A(0.75d, 0.62d), 18d, 14d, J.F1((_162, t_723) => (Val)((1d + (0.05d * Lib.Sin((J.N(t_723) * 40d))))))), D_711);
_ = J.M(h_714, N.add, ref S[810], egg_8(0.7d, 0.72d, 0.78d, Val.Null, 30d, 2.7d), I_710, J.A(0d, 0.05d, 0.4d));
_ = J.M(h_714, N.add, ref S[811], egg_8(0.5d, 0.4d, 0.52d, Val.Null, 26d, 2.7d), D_711, J.A(0d, (-0.3d), 1.1d));
_ = J.M(h_714, N.add, ref S[812], egg_8(0.78d, 0.16d, 0.6d, Val.Null, 26d, 2.6d), D_711, J.A(0d, 0.62d, 0.45d), J.A(0.22d, 0d, 0d));
_ = J.M(h_714, N.add, ref S[813], egg_8(0.2d, 0.9d, 0.12d, Val.Null, 18d, 2.6d), R_712, J.A(0d, 0.28d, 1.14d), J.A((-0.35d), 0d, 0d));
_ = J.M(h_714, N.pair, ref S[814], J.F1((_163, e_724) => { _ = spiral_22(e_724, 0.98d, 5.2d, 0.4d, 0.8d, R_712, h_714, J.A((J.N(e_724) * 0.5d), 0.6d, 0.15d), J.A(0d, 0d, 0d));
_ = J.M(h_714, N.add, ref S[815], egg_8(0.07d, 0.07d, 0.07d, Val.Null, 8d, default(Val)), 16747066d, J.A((J.N(e_724) * 0.2d), (-0.32d), 1.6d));
{ Arr t39 = (kept25 ??= J.It(J.A(0.2d, (-0.15d)))); for (int it39 = 0; it39 < t39.n; it39++) { Val y_725 = t39.a[it39];
{ _ = J.M(h_714, N.add, ref S[816], egg_8(0.07d, 0.07d, 0.07d, Val.Null, 8d, default(Val)), 13159636d, J.A((J.N(e_724) * 0.7d), (J.N(y_725) - 0.1d), 0.6d));
} } }
return default(Val);
}));
_ = J.M(h_714, N.add, ref S[817], lathe_11(J.A(J.A(0.2d, (-0.03d)), J.A(0.26d, 0d), J.A(0.2d, 0.03d)), default(Val), 28d), 14729328d, J.A(0d, (-0.62d), 1.58d), J.A((Math.PI / 2d), 0d, 0d));
_ = J.M(h_714, N.mesh, ref S[818], mat_708, head_713);
Val legs_715 = J.M(J.A(J.A((-0.75d), (-1.2d)), J.A(0.75d, (-1.2d)), J.A((-0.75d), 1.2d), J.A(0.75d, 1.2d)), N.map, ref S[819], J.F1((_164, p164_0) => { Val x_726 = J.At(p164_0, 0d);
Val z_727 = J.At(p164_0, 1d);
Val g_728 = grp_19(b_707, J.A(x_726, 1.2d, z_727));
Val q_729 = J.New((Val)Sculpt_13);
_ = J.M(q_729, N.add, ref S[820], egg_8(0.42d, 0.45d, 0.45d, default(Val), default(Val), default(Val)), I_710, J.A(0d, 0.05d, 0d));
_ = J.M(q_729, N.add, ref S[821], tube_10(J.A(J.A(0d, 0d, 0d), J.A(0d, (-0.9d), 0d)), J.A(0.25d, 0.22d), 12d, 0d, default(Val)), D_711);
_ = J.M(q_729, N.add, ref S[822], egg_8(0.3d, 0.24d, 0.3d, default(Val), default(Val), default(Val)), R_712, J.A(0d, (-0.5d), 0d));
_ = J.M(q_729, N.add, ref S[823], lathe_11(J.A(J.A(0.01d, (-1.2d)), J.A(0.42d, (-1.18d)), J.A(0.42d, (-1.02d)), J.A(0.26d, (-0.75d))), default(Val), 28d), D_711);
_ = J.M(q_729, N.mesh, ref S[824], mat_708, g_728);
return g_728;
}));
return J.O(L18, head_713, legs_715, J.M(J.A((-1d), 1d), N.map, ref S[825], J.F1((_165, e_730) => glowEye_20(b_707, head_713, lidded_21(0.16d, e_730, 0.3d, 0.4d), 16756816d, J.A((J.N(e_730) * 0.42d), 0.2d, 1.05d), (J.N(e_730) * 0.35d)))));
}), J.F4((self166, mat_731, k_732, n_733, r_734) => { Val s_736 = default(Val);
Val T_737 = default(Val);
double F_738 = default(double);
Val g_735 = (Val)new Three.Group();
s_736 = J.New((Val)Sculpt_13);
T_737 = mix_14(15789256d, 5943488d);
F_738 = 15764074d;
_ = J.M(s_736, N.add, ref S[826], egg_8(J.N(r_734), (J.N(r_734) * 0.88d), (J.N(r_734) * 1.25d), Val.Null, 32d, default(Val)), J.F1((_167, v_739) => { double q_740 = (Lib.Sin((J.Xn(v_739, ref S[827]) * 7d)) * Lib.Sin(((J.Zn(v_739, ref S[828]) * 7d) + (J.Yn(v_739, ref S[829]) * 5d))));
return J.M(J.C(T_737, ((J.Yn(v_739, ref S[830]) / J.N(r_734)) + 0.75d)), N.lerp, ref S[831], C_4((Val)(2779784d)), ((J.Yn(v_739, ref S[833]) > 0d) ? (Lib.Max(0d, q_740) * 0.45d) : 0d));
}));
{ double i_741 = 0d;
for (; (i_741 < (J.T(k_732) ? 3d : 0d)); i_741++) { { _ = J.M(s_736, N.add, ref S[834], blade_12((Val)(((1.5d * (1d - ((J.N(k_732) / J.N(n_733)) * 0.45d))) - (i_741 * 0.2d))), 0.75d, (-0.35d), 0.35d), (J.T(i_741) ? 16035978d : F_738), J.A(0d, (J.N(r_734) * 0.72d), ((1d - i_741) * 0.55d)), J.A((-0.45d), ((Math.PI / 2d) * 0d), 0d), J.A(0.35d, 1d, 1.6d));
} } }
if (J.Eq(k_732, (Val)(2d))) { _ = J.M(s_736, N.pair, ref S[835], J.F1((_168, e_742) => { { double i_743 = 0d;
for (; (i_743 < 5d); i_743++) { { _ = J.M(s_736, N.add, ref S[836], blade_12((Val)((1.9d - (i_743 * 0.24d))), 0.55d, 0.15d, 0.35d), (J.T((i_743 % 2d)) ? 16035978d : F_738), J.A(((J.N(e_742) * J.N(r_734)) * 0.75d), (-0.1d), (0.2d - (i_743 * 0.16d))), J.A(((-0.35d) - (i_743 * 0.24d)), 0d, ((-J.N(e_742)) * 1.65d)));
} } }
return default(Val);
}));
}
if (J.Eq(k_732, (Val)((J.N(n_733) - 1d)))) { _ = J.M(s_736, N.pair, ref S[837], J.F1((_169, e_744) => { { double i_745 = 0d;
for (; (i_745 < 4d); i_745++) { { _ = J.M(s_736, N.add, ref S[838], blade_12((Val)((2.2d - (i_745 * 0.3d))), 0.6d, 0.1d, 0.35d), (J.T((i_745 % 2d)) ? 16035978d : F_738), J.A((J.N(e_744) * 0.1d), 0d, (-J.N(r_734))), J.A(((-Math.PI) / 2d), 0d, (J.N(e_744) * (0.25d + (i_745 * 0.3d)))));
} } }
return default(Val);
}));
}
if (J.Eq(k_732, (Val)(0d))) { _ = J.M(s_736, N.add, ref S[839], egg_8(1.05d, 0.62d, 1.35d, Val.Null, 30d, 2.4d), J.M(J.C(T_737, 0.95d), N.getHex, ref S[840]), J.A(0d, 0.12d, 1.35d));
_ = J.M(s_736, N.add, ref S[841], egg_8(0.95d, 0.3d, 1.2d, Val.Null, 28d, 2.4d), 15262908d, J.A(0d, (-0.62d), 1.2d), J.A(0.16d, 0d, 0d));
_ = J.M(s_736, N.add, ref S[842], egg_8(0.85d, 0.16d, 1.1d, default(Val), default(Val), default(Val)), 11029072d, J.A(0d, (-0.36d), 1.25d), J.A(0.08d, 0d, 0d));
_ = J.M(s_736, N.pair, ref S[843], J.F1((_170, e_746) => { { double i_747 = 0d;
for (; (i_747 < 6d); i_747++) { { _ = J.M(s_736, N.add, ref S[844], tube_10(J.A(J.A(0d, 0d, 0d), J.A(0d, (-0.3d), 0.03d)), J.A(0.085d, 0.01d), 6d, 0d, default(Val)), 16775920d, J.A((J.N(e_746) * (0.92d - ((i_747 * i_747) * 0.022d))), (-0.24d), (1.1d + (i_747 * 0.27d))));
} } }
_ = J.M(s_736, N.add, ref S[845], egg_8(0.14d, 0.1d, 0.12d, default(Val), default(Val), default(Val)), 2775664d, J.A((J.N(e_746) * 0.3d), 0.48d, 2.5d));
_ = J.M(s_736, N.add, ref S[846], tube_10(J.A(J.A((J.N(e_746) * 0.3d), 0.85d, 1.6d), J.A((J.N(e_746) * 0.72d), 0.98d, 1.3d), J.A((J.N(e_746) * 0.98d), 0.75d, 0.75d)), J.A(0.1d, 0.18d, 0.08d), 10d, 0d, default(Val)), 2779784d);
_ = J.M(s_736, N.add, ref S[847], tube_10(J.A(J.A((J.N(e_746) * 0.6d), 0.95d, 0.4d), J.A((J.N(e_746) * 0.95d), 1.7d, (-0.3d)), J.A((J.N(e_746) * 0.85d), 2.1d, (-1.3d))), J.A(0.24d, 0.16d, 0.01d), 12d, 0d, default(Val)), 16050372d);
{ double i_748 = 0d;
for (; (i_748 < 5d); i_748++) { { _ = J.M(s_736, N.add, ref S[848], blade_12((Val)((1.35d - (i_748 * 0.12d))), 0.5d, 0.2d, 0.35d), (J.T((i_748 % 2d)) ? 16035978d : F_738), J.A((J.N(e_746) * 1.2d), (0.35d - (i_748 * 0.24d)), 0.1d), J.A((-0.7d), 0d, ((-J.N(e_746)) * (0.9d + (i_748 * 0.35d)))));
} } }
_ = J.M(s_736, N.add, ref S[849], tube_10(J.A(J.A((J.N(e_746) * 0.75d), (-0.1d), 2.3d), J.A((J.N(e_746) * 1.4d), (-0.3d), 2.6d), J.A((J.N(e_746) * 1.8d), (-0.9d), 2d)), J.A(0.07d, 0.05d, 0.01d), 7d, 0d, default(Val)), F_738);
return default(Val);
}));
{ double i_749 = 0d;
for (; (i_749 < 4d); i_749++) { { _ = J.M(s_736, N.add, ref S[850], blade_12((Val)(1d), 0.5d, (-0.3d), 0.35d), F_738, J.A(0d, 1.05d, (0.5d - (i_749 * 0.4d))), J.A((-0.7d), 0d, 0d), J.A(0.35d, 1d, 1.4d));
} } }
}
_ = J.M(s_736, N.mesh, ref S[851], mat_731, g_735);
if (J.Eq(k_732, (Val)(0d))) { { Arr t40 = (kept26 ??= J.It(J.A((-1d), 1d))); for (int it40 = 0; it40 < t40.n; it40++) { Val e_750 = t40.a[it40];
{ _ = glowEye_20(g_735, g_735, lidded_21(0.24d, e_750, 0.3d, 0.35d), 16773792d, J.A((J.N(e_750) * 0.82d), 0.62d, 1.42d), (J.N(e_750) * 0.75d));
} } }
}
return g_735;
}), J.F3((self171, b_751, strawM_752, sackM_753) => { double wood_754 = default(double);
Val w_756 = default(Val);
Val Y_757 = default(Val);
Val st_758 = default(Val);
Val k_759 = default(Val);
Val J_760 = default(Val);
wood_754 = 9069122d;
Val woodM_755 = skin_7(default(Val));
w_756 = J.New((Val)Sculpt_13);
Y_757 = J.F1((_172, u_761) => J.C(mix_14(12101752d, 16777215d), ((J.Yn(u_761, ref S[852]) * 0.4d) + 0.65d)));
_ = J.M(w_756, N.add, ref S[853], tube_10(J.A(J.A(0d, 0d, 0d), J.A(0.06d, 1.6d, 0d), J.A(0d, 3.2d, 0d)), J.A(0.3d, 0.24d, 0.24d), 9d, 0d, default(Val)), wood_754);
_ = J.M(w_756, N.add, ref S[854], tube_10(J.A(J.A((-2.7d), 4.95d, 0d), J.A(0d, 5.1d, 0d), J.A(2.7d, 4.95d, 0d)), J.A(0.15d, 0.17d, 0.15d), 9d, 0d, default(Val)), wood_754);
_ = J.M(w_756, N.pair, ref S[855], J.F1((_173, e_762) => { { double k_763 = 0d;
for (; (k_763 < 4d); k_763++) { { _ = J.M(w_756, N.add, ref S[856], tube_10(J.A(J.A(0d, 0d, 0d), J.A((J.N(e_762) * 0.45d), ((k_763 - 1.5d) * 0.28d), 0.1d), J.A((J.N(e_762) * 0.9d), (((k_763 - 1.5d) * 0.42d) - 0.12d), 0.25d)), J.A(0.075d, 0.06d, 0.02d), 6d, 0d, default(Val)), wood_754, J.A((J.N(e_762) * 2.7d), 4.95d, 0d));
} } }
return default(Val);
}));
_ = J.M(w_756, N.add, ref S[857], lathe_11(J.A(J.A(0.75d, 0.1d), J.A(2.1d, (-0.08d)), J.A(2.2d, 0d), J.A(2.1d, 0.08d), J.A(1d, 0.22d), J.A(0.85d, 0.8d), J.A(0.55d, 1.45d), J.A(0.12d, 1.9d), J.A(0.01d, 1.9d)), J.F2((_174, v_764, a_765) => { double r_766 = Lib.Hypot(J.Xn(v_764, ref S[858]), J.Zn(v_764, ref S[859]));
if ((r_766 > 1d)) { _ = J.Set(v_764, N.y, ref S[861], (J.Yn(v_764, ref S[860]) + ((Lib.Sin(((J.N(a_765) * 3d) + 1d)) * 0.2d) * (r_766 - 1d))));
}
if ((J.Yn(v_764, ref S[863]) > 0.8d)) { _ = J.Set(v_764, N.x, ref S[866], (J.Xn(v_764, ref S[864]) + ((J.Yn(v_764, ref S[865]) - 0.8d) * 0.4d)));
}
return default(Val);
}), 48d), J.F1((_175, v_767) => ((((J.Yn(v_767, ref S[868]) > 0.2d) && (J.Yn(v_767, ref S[870]) < 0.52d)) && (Lib.Hypot(J.Xn(v_767, ref S[873]), J.Zn(v_767, ref S[874])) > 0.8d)) ? C_4((Val)(12077114d)) : C_4((Val)(6179382d)))), J.A(0d, 6.7d, 0d), J.A((-0.08d), 0d, 0.1d));
_ = J.M(w_756, N.add, ref S[875], blade_12((Val)(0.9d), 0.3d, 0.3d, 0.35d), 15790320d, J.A(0.85d, 7d, 0.3d), J.A(0d, 0d, (-0.5d)));
_ = J.M(w_756, N.mesh, ref S[876], woodM_755, b_751);
st_758 = J.New((Val)Sculpt_13);
_ = J.M(st_758, N.add, ref S[877], egg_8(1.1d, 1.5d, 1d, default(Val), default(Val), default(Val)), 11049064d, J.A(0d, 2.3d, 0d));
{ double k_768 = 0d;
for (; (k_768 < 4d); k_768++) { { _ = J.MN(st_758, N.shag, ref S[878], J.L(J.A(0d, (3.2d - (k_768 * 0.5d)), 0d), J.A((0.95d + (k_768 * 0.15d)), 0.5d, (0.9d + (k_768 * 0.14d))), 110d, 1.5d, 0.1d, Y_757, 0.92d, J.F1((_176, u_769) => (Val)((J.Yn(u_769, ref S[880]) < 0.5d))), (k_768 + 1d)));
} } }
_ = J.MN(st_758, N.shag, ref S[881], J.L(J.A(0d, 5.25d, 0d), J.A(0.75d, 0.25d, 0.7d), 80d, 0.6d, 0.07d, Y_757, 0.6d));
_ = J.M(st_758, N.pair, ref S[882], J.F1((_177, e_770) => J.MN(st_758, N.shag, ref S[883], J.L(J.A((J.N(e_770) * 2.45d), 4.95d, 0d), J.A(0.34d, 0.34d, 0.34d), 60d, 0.85d, 0.07d, Y_757, 0.5d))));
_ = J.MN(st_758, N.shag, ref S[884], J.L(J.A(0d, 6.55d, 0d), J.A(0.92d, 0.3d, 0.9d), 70d, 0.8d, 0.07d, Y_757, 0.85d, J.F1((_178, u_771) => (Val)((J.Zn(u_771, ref S[886]) < 0.55d)))));
_ = J.M(st_758, N.mesh, ref S[887], strawM_752, b_751);
k_759 = J.New((Val)Sculpt_13);
J_760 = mix_14(10126440d, 15785144d);
_ = J.M(k_759, N.add, ref S[888], lathe_11(J.A(J.A(1.25d, 3d), J.A(1.35d, 3.2d), J.A(1.2d, 4.2d), J.A(1.15d, 4.9d), J.A(0.7d, 5.25d), J.A(0.4d, 5.35d)), J.F3((_179, v_772, a_773, t_774) => { double q_775 = (1d + ((0.04d * Lib.Sin((J.N(a_773) * 8d))) * (1d - J.N(t_774))));
_ = J.Set(v_772, N.x, ref S[890], (J.Xn(v_772, ref S[889]) * q_775));
_ = J.Set(v_772, N.z, ref S[892], (J.Zn(v_772, ref S[891]) * q_775));
_ = J.Set(v_772, N.y, ref S[894], (J.Yn(v_772, ref S[893]) + ((Math.Pow((1d - J.N(t_774)), 4d) * Lib.Sin((J.N(a_773) * 9d))) * 0.16d)));
return default(Val);
}), 54d), J.F1((_180, v_776) => J.C(J_760, ((J.Yn(v_776, ref S[895]) - 3d) * 0.4d))));
_ = J.M(k_759, N.pair, ref S[896], J.F1((_181, e_777) => { _ = J.M(k_759, N.add, ref S[897], tube_10(J.A(J.A((J.N(e_777) * 0.9d), 5d, 0d), J.A((J.N(e_777) * 1.7d), 4.98d, 0d), J.A((J.N(e_777) * 2.4d), 4.9d, 0d)), J.A(0.48d, 0.46d, 0.5d), 16d, 0d, default(Val)), J.M(J.C(J_760, 0.75d), N.getHex, ref S[898]));
_ = J.M(k_759, N.add, ref S[899], egg_8(0.3d, 0.34d, 0.06d, Val.Null, 12d, 4d), ((J.N(e_777) > 0d) ? 12081738d : 5929626d), J.A((J.N(e_777) * 0.5d), 3.7d, 1.2d), J.A(0d, (J.N(e_777) * 0.35d), (J.N(e_777) * 0.2d)));
return default(Val);
}));
_ = J.M(k_759, N.add, ref S[900], egg_8(0.98d, 0.95d, 0.92d, J.F2((_182, v_778, u_779) => { double a_780 = Lib.Atan2(J.Xn(u_779, ref S[901]), J.Zn(u_779, ref S[902]));
if ((J.Yn(u_779, ref S[904]) < (-0.4d))) { double q_781 = (1d + (0.08d * Lib.Sin((a_780 * 10d))));
_ = J.Set(v_778, N.x, ref S[906], (J.Xn(v_778, ref S[905]) * q_781));
_ = J.Set(v_778, N.z, ref S[908], (J.Zn(v_778, ref S[907]) * q_781));
}
return default(Val);
}), 40d, default(Val)), J.M(J.C(J_760, 0.85d), N.getHex, ref S[909]), J.A(0d, 6.05d, 0d));
_ = J.M(k_759, N.add, ref S[910], tube_10(J.M((Val)J.A0().AddAll(Lib.Array(9d)), N.map, ref S[911], J.F2((_183, __782, i_783) => J.A(((J.N(i_783) - 4d) * 0.14d), ((5.66d - (Math.Abs((J.N(i_783) % 2d)) * 0.09d)) - ((1d - Math.Pow(((J.N(i_783) - 4d) / 4d), 2d)) * 0.1d)), (0.82d + ((1d - Math.Pow(((J.N(i_783) - 4d) / 4d), 2d)) * 0.12d))))), J.A(0.03d, 0.03d), 6d, 30d, default(Val)), 3811872d);
_ = J.M(k_759, N.add, ref S[912], tube_10(J.A(J.A(0d, 6.02d, 0.85d), J.A(0.04d, 5.98d, 1.2d), J.A((-0.02d), 6.05d, 1.5d)), J.A(0.13d, 0.09d, 0.02d), 9d, 0d, default(Val)), 15237690d);
_ = J.M(k_759, N.pair, ref S[913], J.F1((_184, e_784) => J.M(k_759, N.add, ref S[914], egg_8(0.27d, 0.27d, 0.07d, Val.Null, 16d, default(Val)), 3811872d, J.A((J.N(e_784) * 0.37d), 6.25d, 0.82d), J.A((-0.1d), (J.N(e_784) * 0.35d), 0d))));
_ = J.M(k_759, N.mesh, ref S[915], sackM_753, b_751);
{ Arr t41 = (kept27 ??= J.It(J.A((-1d), 1d))); for (int it41 = 0; it41 < t41.n; it41++) { Val e_785 = t41.a[it41];
{ _ = glowEye_20(b_751, b_751, lidded_21(0.19d, e_785, 0.3d, 0.35d), 16752704d, J.A((J.N(e_785) * 0.38d), 6.24d, 0.88d), (J.N(e_785) * 0.35d));
} } }
return default(Val);
}), J.F3((self185, w_786, ball_787, bellyM_788) => { Val A_789 = default(Val);
double K_790 = default(double);
Val s_793 = default(Val);
A_789 = mix_14(7236194d, 13156524d);
K_790 = 13146742d;
double M_791 = 8034890d;
Val mat_792 = skin_7(J.O(L7, 3d));
s_793 = J.New((Val)Sculpt_13);
_ = J.M(s_793, N.add, ref S[916], egg_8(1.75d, 1.7d, 2.3d, J.F1((_186, v_796) => { if ((J.Yn(v_796, ref S[918]) < 0d)) { _ = J.Set(v_796, N.y, ref S[920], (J.Yn(v_796, ref S[919]) * 0.25d));
}
return default(Val);
}), 36d, default(Val)), J.M(J.C(A_789, 0.2d), N.getHex, ref S[921]), J.A(0d, 0.6d, 0d));
{ double k_797 = 0d;
for (; (k_797 < 7d); k_797++) { { double r_799 = default(double);
double t_798 = ((k_797 - 3d) / 3d);
r_799 = (1.92d * Math.Sqrt((1d - ((t_798 * t_798) * 0.62d))));
_ = J.M(s_793, N.add, ref S[922], egg_8(r_799, r_799, 0.52d, J.F1((_187, v_800) => { if ((J.Yn(v_800, ref S[924]) < (-0.05d))) { _ = J.Set(v_800, N.y, ref S[925], (-0.05d));
}
double a_801 = Lib.Atan2(J.Xn(v_800, ref S[926]), J.Yn(v_800, ref S[927]));
_ = J.Set(v_800, N.x, ref S[929], (J.Xn(v_800, ref S[928]) * (1d + (0.025d * Lib.Cos((a_801 * 14d))))));
_ = J.Set(v_800, N.y, ref S[931], (J.Yn(v_800, ref S[930]) * (1d + (0.025d * Lib.Cos((a_801 * 14d))))));
return default(Val);
}), 40d, default(Val)), J.F1((_188, v_802) => J.C(A_789, ((0.3d + ((J.Yn(v_802, ref S[932]) / r_799) * 0.45d)) + (0.14d * Lib.Cos((Lib.Atan2(J.Xn(v_802, ref S[933]), J.Yn(v_802, ref S[934])) * 14d)))))), J.A(0d, 0.6d, (t_798 * 1.95d)), J.A((t_798 * 0.45d), 0d, 0d));
} } }
{ double k_803 = 0d;
for (; (k_803 < 5d); k_803++) { { _ = J.M(s_793, N.add, ref S[935], egg_8((0.34d + ((k_803 % 2d) * 0.16d)), 0.12d, 0.3d, default(Val), default(Val), default(Val)), M_791, J.A((Lib.Sin((k_803 * 2.2d)) * 0.8d), (2.25d - ((k_803 % 3d) * 0.12d)), ((k_803 - 2d) * 0.55d)), J.A(((k_803 - 2d) * 0.15d), 0d, ((-Lib.Sin((k_803 * 2.2d))) * 0.45d)));
} } }
_ = J.M(s_793, N.add, ref S[936], tube_10(J.A(J.A(0d, 0.85d, 1.7d), J.A(0d, 0.95d, 2.3d), J.A(0d, 0.78d, 2.9d), J.A(0d, 0.66d, 3.35d)), J.A(0.75d, 0.6d, 0.38d, 0.2d), 18d, 0d, default(Val)), K_790);
_ = J.M(s_793, N.add, ref S[937], egg_8(0.17d, 0.14d, 0.13d, default(Val), default(Val), default(Val)), 3810848d, J.A(0d, 0.72d, 3.42d));
_ = J.M(s_793, N.add, ref S[938], egg_8(0.52d, 0.16d, 0.62d, default(Val), default(Val), default(Val)), J.M(J.C(A_789, 0.7d), N.getHex, ref S[939]), J.A(0d, 1.42d, 2.3d), J.A(0.28d, 0d, 0d));
_ = J.M(s_793, N.pair, ref S[940], J.F1((_189, e_804) => { _ = J.M(s_793, N.add, ref S[941], egg_8(0.17d, 0.42d, 0.09d, default(Val), default(Val), default(Val)), K_790, J.A((J.N(e_804) * 0.46d), 1.72d, 2d), J.A((-0.35d), 0d, (J.N(e_804) * (-0.35d))));
_ = J.M(s_793, N.add, ref S[942], egg_8(0.1d, 0.3d, 0.06d, default(Val), default(Val), default(Val)), 15251616d, J.A((J.N(e_804) * 0.46d), 1.71d, 2.08d), J.A((-0.35d), 0d, (J.N(e_804) * (-0.35d))));
_ = J.M(s_793, N.add, ref S[943], egg_8(0.16d, 0.05d, 0.12d, default(Val), default(Val), default(Val)), 9070672d, J.A((J.N(e_804) * 0.36d), 1.27d, 2.68d), J.A(0.3d, (J.N(e_804) * 0.5d), (J.N(e_804) * (-0.35d))));
{ Arr t42 = (kept28 ??= J.It(J.A((-1.1d), 1.15d))); for (int it42 = 0; it42 < t42.n; it42++) { Val z_805 = t42.a[it42];
{ _ = J.M(s_793, N.add, ref S[944], tube_10(J.A(J.A((J.N(e_804) * 1.15d), 0.75d, z_805), J.A((J.N(e_804) * 1.42d), 0.4d, J.Add(z_805, (Val)(0.05d))), J.A((J.N(e_804) * 1.42d), 0.12d, J.Add(z_805, (Val)(0.12d)))), J.A(0.42d, 0.34d, 0.34d), 12d, 0d, default(Val)), K_790);
{ double k_806 = (-1d);
for (; (k_806 <= 1d); k_806++) { { _ = J.M(s_793, N.add, ref S[945], tube_10(J.A(J.A(0d, 0.05d, 0d), J.A(0d, 0.04d, 0.24d), J.A(0d, (-0.06d), 0.42d)), J.A(0.1d, 0.09d, 0.01d), 7d, 0d, default(Val)), 15787212d, J.A(((J.N(e_804) * 1.42d) + (k_806 * 0.18d)), 0.12d, J.Add(z_805, (Val)(0.3d))));
} } }
} } }
return default(Val);
}));
_ = J.M(s_793, N.add, ref S[946], tube_10(J.A(J.A(0d, 0.75d, (-1.9d)), J.A(0d, 0.6d, (-2.6d)), J.A(0.15d, 0.45d, (-3.3d)), J.A(0.45d, 0.5d, (-3.8d))), J.A(0.5d, 0.36d, 0.22d, 0.03d), 14d, 40d, J.F1((_190, t_807) => (Val)((1d + (0.1d * Lib.Sin((J.N(t_807) * 50d))))))), J.M(J.C(A_789, 0.6d), N.getHex, ref S[947]));
_ = J.M(s_793, N.mesh, ref S[948], mat_792, w_786);
Val be_794 = (Val)new Three.Mesh(egg_8(1.6d, 0.5d, 2d, default(Val), default(Val), default(Val)), bellyM_788);
_ = J.Set(J.Get(be_794, N.position, ref S[950]), N.y, ref S[951], 0.48d);
_ = J.Set(J.Get(be_794, N.userData, ref S[953]), N.crisp, ref S[954], true);
_ = J.M(w_786, N.add, ref S[955], be_794);
{ Arr t45 = (kept29 ??= J.It(J.A((-1d), 1d))); for (int it45 = 0; it45 < t45.n; it45++) { Val e_808 = t45.a[it45];
{ _ = glowEye_20(w_786, w_786, lidded_21(0.13d, e_808, 0.3d, 0.35d), 16760928d, J.A((J.N(e_808) * 0.38d), 1.12d, 2.76d), (J.N(e_808) * 0.6d));
} } }
Val b_795 = J.New((Val)Sculpt_13);
{ double k_809 = 0d;
for (; (k_809 < 9d); k_809++) { { double a_810 = ((k_809 / 9d) * Math.PI);
_ = J.M(b_795, N.add, ref S[956], egg_8(1.93d, 1.93d, 0.42d, J.F1((_191, v_811) => { double q_812 = Lib.Atan2(J.Xn(v_811, ref S[957]), J.Yn(v_811, ref S[958]));
_ = J.Set(v_811, N.x, ref S[960], (J.Xn(v_811, ref S[959]) * (1d + (0.02d * Lib.Cos((q_812 * 14d))))));
_ = J.Set(v_811, N.y, ref S[962], (J.Yn(v_811, ref S[961]) * (1d + (0.02d * Lib.Cos((q_812 * 14d))))));
return default(Val);
}), 34d, default(Val)), J.F1((_192, v_813) => J.C(A_789, ((0.5d + (0.2d * Lib.Cos((Lib.Atan2(J.Xn(v_813, ref S[963]), J.Yn(v_813, ref S[964])) * 14d)))) + (J.Zn(v_813, ref S[965]) * 0.3d)))), J.A(0d, 0d, 0d), J.A(0d, a_810, 0d));
} } }
{ double k_814 = 0d;
for (; (k_814 < 5d); k_814++) { { double y_815 = (0.5d - (k_814 * 0.2d));
double a_816 = (k_814 * 2.4d);
double h_817 = Math.Sqrt((1d - (y_815 * y_815)));
Val o_818 = (Val)new Three.Object3D();
_ = J.M(J.Get(o_818, N.position, ref S[966]), N.set, ref S[967], ((Lib.Cos(a_816) * h_817) * 1.9d), (y_815 * 1.9d), ((Lib.Sin(a_816) * h_817) * 1.9d));
_ = J.M(o_818, N.lookAt, ref S[968], 0d, 0d, 0d);
_ = J.M(o_818, N.updateMatrix, ref S[969]);
_ = J.M(b_795, N.put, ref S[970], egg_8(0.4d, 0.34d, 0.12d, default(Val), default(Val), default(Val)), M_791, J.Get(o_818, N.matrix, ref S[971]));
} } }
_ = J.M(b_795, N.mesh, ref S[972], mat_792, ball_787);
return default(Val);
}), J.F2((self193, g_819, iceMat_820) => { Val s_821 = default(Val);
Val R_822 = default(Val);
Val q_827 = default(Val);
Val Q_828 = default(Val);
s_821 = J.New((Val)Sculpt_13);
R_822 = mix_14(5004404d, 11058384d);
Val lump_823(Val k_830) => J.F2((_195, v_831, u_832) => { _ = J.M(v_831, N.multiplyScalar, ref S[973], ((1d + ((0.05d * Lib.Sin(J.N(J.Add((Val)((J.Xn(u_832, ref S[974]) * 5d)), k_830)))) * Lib.Sin(((J.Yn(u_832, ref S[975]) * 6d) + (J.N(k_830) * 2d))))) + (0.03d * Lib.Sin(J.N(J.Add((Val)((J.Zn(u_832, ref S[976]) * 9d)), k_830))))));
return default(Val);
});
Val add_824(Val r_833, Val p_834, Val k_835, Val c_836, Val rot_837) => J.M(s_821, N.add, ref S[977], J.CSN(egg_8_v, default(Val), J.A0().AddAll(r_833).Add(lump_823(k_835)).Add(26d).Add(2.6d)), (J.NN(out Val t46, c_836) ? t46 : J.F1((_197, v_838) => J.C(R_822, (((J.Yn(v_838, ref S[978]) / J.N(J.At(r_833, 1d))) * 0.4d) + 0.45d)))), p_834, rot_837);
_ = add_824(J.A(1.55d, 1.45d, 1.15d), J.A(0d, 3.35d, 0d), (Val)(1d), default(Val), default(Val));
_ = add_824(J.A(1.05d, 0.6d, 0.9d), J.A(0d, 2.1d, 0d), (Val)(4d), default(Val), default(Val));
_ = add_824(J.A(0.72d, 0.74d, 0.7d), J.A(0d, 5.05d, 0.25d), (Val)(2d), default(Val), default(Val));
_ = add_824(J.A(0.8d, 0.2d, 0.42d), J.A(0d, 5.42d, 0.6d), (Val)(3d), (Val)(6320780d), J.A(0.25d, 0d, 0d));
_ = J.M(s_821, N.add, ref S[979], egg_8(0.17d, 0.2d, 0.2d, default(Val), default(Val), default(Val)), 10137798d, J.A(0d, 4.98d, 0.96d));
_ = J.M(s_821, N.pair, ref S[980], J.F1((_198, e_839) => { _ = add_824(J.A(0.8d, 0.62d, 0.72d), J.A((J.N(e_839) * 1.62d), 4.25d, 0d), J.Add((Val)(5d), e_839), Val.Null, J.A(0d, 0d, (J.N(e_839) * (-0.3d))));
_ = add_824(J.A(0.48d, 0.85d, 0.5d), J.A((J.N(e_839) * 2.05d), 3.2d, 0.1d), J.Add((Val)(7d), e_839), default(Val), default(Val));
_ = add_824(J.A(0.66d, 0.72d, 0.62d), J.A((J.N(e_839) * 2.1d), 2.2d, 0.35d), J.Add((Val)(9d), e_839), default(Val), default(Val));
{ double k_840 = 0d;
for (; (k_840 < 3d); k_840++) { { _ = J.M(s_821, N.add, ref S[981], egg_8(0.2d, 0.32d, 0.22d, Val.Null, 14d, 2.6d), 8558254d, J.A(((J.N(e_839) * 2.1d) + ((k_840 - 1d) * 0.36d)), 1.62d, 0.6d), J.A(0.3d, 0d, 0d));
} } }
_ = add_824(J.A(0.62d, 0.95d, 0.62d), J.A((J.N(e_839) * 0.85d), 1.15d, 0d), J.Add((Val)(11d), e_839), default(Val), default(Val));
_ = add_824(J.A(0.78d, 0.34d, 0.95d), J.A((J.N(e_839) * 0.88d), 0.28d, 0.2d), J.Add((Val)(13d), e_839), default(Val), default(Val));
return default(Val);
}));
_ = J.MN(s_821, N.shag, ref S[982], J.L(J.A(0d, 4.72d, 0.55d), J.A(0.55d, 0.3d, 0.42d), 90d, 1.5d, 0.12d, 15792895d, 0.95d, J.F1((_199, u_841) => (Val)(((J.Yn(u_841, ref S[984]) < 0.2d) && (J.Zn(u_841, ref S[986]) > (-0.1d)))))));
_ = J.M(s_821, N.add, ref S[987], egg_8(0.4d, 0.05d, 0.05d, default(Val), default(Val), default(Val)), 2765896d, J.A(0d, 4.72d, 0.96d));
Val inner_825 = J.M(s_821, N.mesh, ref S[988], skin_7(default(Val)), g_819);
Val shell_826 = grp_19(g_819, default(Val));
q_827 = J.New((Val)Sculpt_13);
Q_828 = J.A(12577023d, 15005951d, 10147064d);
Val put_829(double r_842, double h_843, Val p_844, Val rot_845, double k_846) => J.M(q_827, N.add, ref S[989], shard_23(r_842, h_843, 0.32d), J.At(Q_828, (k_846 % 3d)), p_844, rot_845);
{ double k_847 = 0d;
for (; (k_847 < 13d); k_847++) { { double a_848 = ((k_847 / 13d) * TAU_5);
double y_849 = (2.9d + (((k_847 * 5d) % 4d) * 0.42d));
_ = put_829((0.34d + ((k_847 % 3d) * 0.1d)), (1.5d + (((k_847 * 3d) % 4d) * 0.34d)), J.A((Lib.Sin(a_848) * 1.15d), y_849, (Lib.Cos(a_848) * 0.85d)), J.A((Lib.Cos(a_848) * 1d), 0d, ((-Lib.Sin(a_848)) * 1d)), k_847);
} } }
_ = J.M(q_827, N.pair, ref S[990], J.F1((_201, e_850) => { { double k_851 = 0d;
for (; (k_851 < 4d); k_851++) { { _ = put_829(0.3d, (1.9d - (k_851 * 0.3d)), J.A((J.N(e_850) * (1.5d + (k_851 * 0.16d))), (4.5d - (k_851 * 0.1d)), (0.25d - (k_851 * 0.22d))), J.A(((-0.3d) + (k_851 * 0.05d)), 0d, (J.N(e_850) * ((-0.35d) - (k_851 * 0.26d)))), k_851);
} } }
{ double k_852 = 0d;
for (; (k_852 < 3d); k_852++) { { _ = put_829(0.22d, 1d, J.A((J.N(e_850) * 2.3d), (2.3d + (k_852 * 0.45d)), 0.1d), J.A(0d, 0d, (J.N(e_850) * ((-1.1d) + (k_852 * 0.1d)))), k_852);
} } }
_ = put_829(0.26d, 0.9d, J.A((J.N(e_850) * 0.95d), 1.5d, 0.45d), J.A(1.1d, 0d, 0d), 1d);
return default(Val);
}));
{ double k_853 = (-2d);
for (; (k_853 <= 2d); k_853++) { { _ = put_829(0.2d, (1.5d - (Math.Abs(k_853) * 0.32d)), J.A((k_853 * 0.27d), 5.5d, 0.25d), J.A((-0.12d), 0d, ((-k_853) * 0.22d)), (k_853 + 2d));
} } }
_ = J.M(q_827, N.mesh, ref S[991], iceMat_820, shell_826);
return J.O(L19, inner_825, shell_826, J.M(J.A((-1d), 1d), N.map, ref S[992], J.F1((_202, e_854) => glowEye_20(g_819, g_819, lidded_21(0.17d, e_854, 0.25d, 0.4d), 10158056d, J.A((J.N(e_854) * 0.32d), 5.14d, 0.86d), (J.N(e_854) * 0.3d)))));
}), J.F2((self203, g_855, mat_856) => { Val T_858 = default(Val);
Val st_860 = default(Val);
Val P_863 = default(Val);
Val s_857 = J.New((Val)Sculpt_13);
T_858 = mix_14(2902562d, 5933624d);
Val R_859 = rnd_6((Val)(9d));
_ = J.M(s_857, N.add, ref S[993], egg_8(2.7d, 2.1d, 2.7d, J.F2((_204, v_866, u_867) => { if ((J.Yn(v_866, ref S[995]) < 0d)) { _ = J.Set(v_866, N.y, ref S[997], (J.Yn(v_866, ref S[996]) * 0.1d));
}
_ = J.M(v_866, N.multiplyScalar, ref S[998], (1d + ((0.05d * Lib.Sin((J.Xn(u_867, ref S[999]) * 7d))) * Lib.Sin((J.Zn(u_867, ref S[1000]) * 6d)))));
return default(Val);
}), 30d, default(Val)), J.F1((_205, v_868) => J.C(T_858, (J.Yn(v_868, ref S[1001]) * 0.35d))));
{ double k_869 = 0d;
for (; (k_869 < 15d); k_869++) { { double a_870 = ((k_869 / 15d) * TAU_5);
double b_871 = ((a_870 + 0.9d) + (J.N(J.C(R_859)) * 0.8d));
double h_872 = (1.5d + (J.N(J.C(R_859)) * 1.5d));
Val pts_873 = J.A(J.A((Lib.Sin(a_870) * 3.1d), 0d, (Lib.Cos(a_870) * 3.1d)), J.A((Lib.Sin(((a_870 + b_871) / 2d)) * 2.95d), (h_872 * 0.85d), (Lib.Cos(((a_870 + b_871) / 2d)) * 2.95d)), J.A((Lib.Sin(b_871) * 2.1d), (h_872 + 0.35d), (Lib.Cos(b_871) * 2.1d)), J.A((Lib.Sin((b_871 + 0.6d)) * 1d), (h_872 + 0.5d), (Lib.Cos((b_871 + 0.6d)) * 1d)));
Val cv_874 = (Val)new Three.CatmullRomCurve3(J.M(pts_873, N.map, ref S[1002], J.F1((_206, q_875) => J.CSN(V_3_v, default(Val), J.A0().AddAll(q_875)))));
_ = J.M(s_857, N.add, ref S[1003], tube_10(pts_873, J.A(0.24d, 0.22d, 0.17d, 0.08d), 9d, 22d, default(Val)), (J.T((k_869 % 3d)) ? 5913156d : 4872752d));
{ double j_876 = 0d;
for (; (j_876 < 6d); j_876++) { { Val c_877 = J.M(cv_874, N.getPoint, ref S[1004], (0.08d + (j_876 * 0.15d)));
Val n_878 = J.M(V_3(J.X(c_877, ref S[1005]), (Val)(1.2d), J.Z(c_877, ref S[1006])), N.normalize, ref S[1007]);
Val o_879 = (Val)new Three.Object3D();
_ = J.M(J.Get(o_879, N.position, ref S[1008]), N.copy, ref S[1009], c_877);
_ = J.M(J.Get(o_879, N.quaternion, ref S[1010]), N.setFromUnitVectors, ref S[1011], V_3((Val)(0d), (Val)(1d), (Val)(0d)), n_878);
_ = J.M(o_879, N.updateMatrix, ref S[1012]);
_ = J.M(s_857, N.put, ref S[1013], tube_10(J.A(J.A(0d, 0d, 0d), J.A(0.02d, 0.4d, 0d), J.A(0.14d, 0.72d, 0d)), J.A(0.13d, 0.08d, 0.005d), 6d, 6d, default(Val)), 13148304d, J.Get(o_879, N.matrix, ref S[1014]));
} } }
if (J.T((k_869 % 2d))) { _ = J.M(s_857, N.add, ref S[1015], blade_12((Val)(0.9d), 0.55d, 0.3d, 0.35d), 6986300d, J.At(pts_873, 1d), J.A(0.9d, a_870, 0d));
}
} } }
_ = J.M(s_857, N.mesh, ref S[1016], mat_856, g_855);
st_860 = J.New((Val)Sculpt_13);
_ = J.M(st_860, N.add, ref S[1017], tube_10(J.A(J.A(0d, 1.6d, 0d), J.A(0.3d, 3.2d, 0.1d), J.A((-0.12d), 5d, 0d), J.A(0d, 6.9d, 0d)), J.A(0.85d, 0.6d, 0.46d, 0.55d), 16d, 34d, default(Val)), J.F1((_207, v_880) => J.C(T_858, (J.Yn(v_880, ref S[1018]) * 0.13d))));
{ double k_881 = 0d;
for (; (k_881 < 9d); k_881++) { { double y_882 = (2.6d + (k_881 * 0.45d));
double a_883 = (k_881 * 2.4d);
_ = J.M(st_860, N.add, ref S[1019], tube_10(J.A(J.A(0d, 0d, 0d), J.A(0d, 0.12d, 0.34d), J.A(0d, 0.02d, 0.62d)), J.A(0.13d, 0.08d, 0.005d), 6d, 6d, default(Val)), 13148304d, J.A(((Lib.Sin(a_883) * 0.4d) + 0.08d), y_882, (Lib.Cos(a_883) * 0.4d)), J.A(0d, a_883, 0d));
} } }
_ = J.M(st_860, N.pair, ref S[1020], J.F1((_208, e_884) => { _ = J.M(st_860, N.add, ref S[1021], blade_12((Val)(2.6d), 1.1d, 0.35d, 0.35d), 5937722d, J.A((J.N(e_884) * 0.2d), 4.2d, 0d), J.A(0.2d, 0d, ((-J.N(e_884)) * 1.15d)));
_ = J.M(st_860, N.add, ref S[1022], blade_12((Val)(1.8d), 0.8d, 0.3d, 0.35d), 6990914d, J.A((J.N(e_884) * 0.1d), 5.2d, 0.1d), J.A(0.7d, 0d, ((-J.N(e_884)) * 0.9d)));
return default(Val);
}));
{ double k_885 = 0d;
for (; (k_885 < 6d); k_885++) { { _ = J.M(st_860, N.add, ref S[1023], blade_12((Val)(1.35d), 0.7d, 0.5d, 0.35d), 5937722d, J.A(0d, 6.75d, 0d), J.A(1.15d, ((k_885 / 6d) * TAU_5), 0d));
} } }
Val stem_861 = J.M(st_860, N.mesh, ref S[1024], skin_7(default(Val)), g_855);
Val head_862 = grp_19(g_855, J.A(0d, 7d, 0d));
P_863 = mix_14(9049152d, 16738962d);
Val pet_864(double len_886, double w_887, double curl_888) { Val G_889 = (Val)new Three.SphereGeometry(1d, 16d, 12d);
Val p_890 = J.Get(J.Get(G_889, N.attributes, ref S[1025]), N.position, ref S[1026]);
{ double i_891 = 0d;
for (; (i_891 < J.N(J.Get(p_890, N.count, ref S[1028]))); i_891++) { { double x_892 = J.N(J.M(p_890, N.getX, ref S[1029], i_891));
double y_893 = J.N(J.M(p_890, N.getY, ref S[1030], i_891));
double z_894 = J.N(J.M(p_890, N.getZ, ref S[1031], i_891));
double t_895 = ((y_893 + 1d) / 2d);
_ = J.M(p_890, N.setXYZ, ref S[1032], i_891, ((x_892 * w_887) * (0.55d + (0.6d * Lib.Sin((t_895 * 2.4d))))), (t_895 * len_886), (((z_894 * 0.09d) - (((x_892 * x_892) * w_887) * 0.55d)) + ((t_895 > 0.72d) ? ((Math.Pow((t_895 - 0.72d), 2d) * curl_888) * 9d) : 0d)));
} } }
_ = J.M(G_889, N.computeVertexNormals, ref S[1033]);
return G_889;
}
Val petals_865 = J.A();
{ double i_896 = 0d;
for (; (i_896 < 6d); i_896++) { { Val piv_897 = grp_19(head_862, default(Val));
_ = J.Set(J.Get(piv_897, N.rotation, ref S[1035]), N.y, ref S[1036], ((i_896 / 6d) * TAU_5));
Val hold_898 = grp_19(piv_897, default(Val));
Val q_899 = J.New((Val)Sculpt_13);
_ = J.M(q_899, N.add, ref S[1037], pet_864(3d, 1.15d, 0.8d), J.F1((_210, v_900) => J.C(P_863, (J.Yn(v_900, ref S[1038]) / 3d))), J.A(0d, 0d, 0.72d), J.A((-0.22d), 0d, 0d));
_ = J.M(q_899, N.add, ref S[1039], pet_864(2.6d, 0.95d, 0.5d), J.F1((_211, v_901) => J.C(P_863, ((J.Yn(v_901, ref S[1040]) / 3d) - 0.1d))), J.A(0d, 0d, 0.45d), J.A((-0.14d), 0.5d, 0d));
_ = J.M(q_899, N.mesh, ref S[1041], mat_856, hold_898);
_ = J.M(petals_865, N.push, ref S[1042], hold_898);
} } }
return J.O(L20, stem_861, head_862, petals_865);
}), J.F2((self212, g_902, mat_903) => { Val s_904 = default(Val);
double rock_905 = default(double);
Val w_908 = default(Val);
Val cr_910 = default(Val);
s_904 = J.New((Val)Sculpt_13);
rock_905 = 6969996d;
Val legs_906 = J.M(J.A((-1d), 1d), N.map, ref S[1043], J.F1((_213, e_912) => { Val h_913 = grp_19(g_902, J.A((J.N(e_912) * 1d), 2.4d, 0d));
Val q_914 = J.New((Val)Sculpt_13);
_ = J.M(q_914, N.add, ref S[1044], egg_8(0.58d, 0.6d, 0.58d, Val.Null, 20d, 2.7d), rock_905, J.A(0d, (-0.35d), 0d));
_ = J.M(q_914, N.add, ref S[1045], egg_8(0.66d, 0.75d, 0.68d, J.F1((_214, v_916) => { _ = J.Set(v_916, N.x, ref S[1048], (J.Xn(v_916, ref S[1046]) * (1d - (J.Yn(v_916, ref S[1047]) * 0.25d))));
_ = J.Set(v_916, N.z, ref S[1051], (J.Zn(v_916, ref S[1049]) * (1d - (J.Yn(v_916, ref S[1050]) * 0.25d))));
return default(Val);
}), 22d, 3d), 5917818d, J.A(0d, (-1.45d), 0.05d));
_ = J.M(q_914, N.add, ref S[1052], egg_8(0.74d, 0.28d, 0.92d, Val.Null, 22d, 3d), 8022684d, J.A(0d, (-2.12d), 0.16d));
_ = J.M(q_914, N.mesh, ref S[1053], skin_7(default(Val)), h_913);
Val c_915 = J.New((Val)Sculpt_13);
_ = J.M(c_915, N.add, ref S[1054], shard_23(0.2d, 0.8d, 0.32d), 16777215d, J.A((J.N(e_912) * 0.35d), (-1d), 0.25d), J.A(0.2d, 0d, (J.N(e_912) * (-0.9d))));
_ = J.M(c_915, N.add, ref S[1055], shard_23(0.15d, 0.6d, 0.32d), 14737663d, J.A((J.N(e_912) * 0.4d), (-1.35d), 0d), J.A((-0.2d), 0d, (J.N(e_912) * (-1.1d))));
_ = J.M(c_915, N.mesh, ref S[1056], mat_903, h_913);
return h_913;
}));
Val body_907 = J.New((Val)Sculpt_13);
w_908 = J.A(16777215d, 15132415d, 16182015d);
{ double k_917 = 0d;
for (; (k_917 < 16d); k_917++) { { double y_918 = (1d - ((2d * (k_917 + 0.5d)) / 16d));
double a_919 = (k_917 * 2.4d);
double h_920 = Math.Sqrt((1d - (y_918 * y_918)));
Val o_921 = (Val)new Three.Object3D();
_ = J.M(J.Get(o_921, N.position, ref S[1057]), N.set, ref S[1058], ((Lib.Cos(a_919) * h_920) * 0.5d), (y_918 * 0.6d), ((Lib.Sin(a_919) * h_920) * 0.5d));
_ = J.M(J.Get(o_921, N.quaternion, ref S[1059]), N.setFromUnitVectors, ref S[1060], V_3((Val)(0d), (Val)(1d), (Val)(0d)), J.M(V_3((Val)((Lib.Cos(a_919) * h_920)), (Val)((y_918 * 1.25d)), (Val)((Lib.Sin(a_919) * h_920))), N.normalize, ref S[1061]));
_ = J.M(o_921, N.updateMatrix, ref S[1062]);
_ = J.M(body_907, N.put, ref S[1063], shard_23(0.62d, (1.5d + ((k_917 % 3d) * 0.32d)), 0.32d), J.At(w_908, (k_917 % 3d)), J.Get(o_921, N.matrix, ref S[1064]));
} } }
Val bm_909 = J.M(body_907, N.mesh, ref S[1065], mat_903, g_902, J.A(0d, 4.35d, 0d));
_ = J.M(s_904, N.add, ref S[1066], egg_8(1.05d, 0.5d, 0.85d, Val.Null, 24d, 3d), rock_905, J.A(0d, 2.65d, 0d));
_ = J.M(s_904, N.pair, ref S[1067], J.F1((_215, e_922) => J.M(s_904, N.add, ref S[1068], egg_8(0.7d, 0.55d, 0.65d, Val.Null, 22d, 2.8d), rock_905, J.A((J.N(e_922) * 1.95d), 5.45d, 0d), J.A(0d, 0d, (J.N(e_922) * (-0.3d))))));
_ = J.M(s_904, N.add, ref S[1069], egg_8(0.82d, 0.75d, 0.75d, J.F1((_216, v_923) => { _ = J.Set(v_923, N.x, ref S[1072], (J.Xn(v_923, ref S[1070]) * (1d + (J.Yn(v_923, ref S[1071]) * 0.16d))));
return default(Val);
}), 26d, 3d), rock_905, J.A(0d, 6.85d, 0.1d));
_ = J.M(s_904, N.add, ref S[1073], egg_8(0.9d, 0.2d, 0.55d, Val.Null, 22d, 3d), 5917818d, J.A(0d, 7.28d, 0.42d), J.A(0.2d, 0d, 0d));
_ = J.M(s_904, N.add, ref S[1074], egg_8(0.62d, 0.22d, 0.5d, Val.Null, 22d, 3d), 8022684d, J.A(0d, 6.3d, 0.42d));
_ = J.M(s_904, N.mesh, ref S[1075], skin_7(default(Val)), g_902);
cr_910 = J.New((Val)Sculpt_13);
{ double k_924 = (-2d);
for (; (k_924 <= 2d); k_924++) { { _ = J.M(cr_910, N.add, ref S[1076], shard_23(0.24d, (1.35d - (Math.Abs(k_924) * 0.3d)), 0.32d), J.At(w_908, ((k_924 + 2d) % 3d)), J.A((k_924 * 0.33d), 7.35d, (-0.05d)), J.A((-0.15d), 0d, ((-k_924) * 0.2d)));
} } }
_ = J.M(cr_910, N.pair, ref S[1077], J.F1((_217, e_925) => { { double k_926 = 0d;
for (; (k_926 < 3d); k_926++) { { _ = J.M(cr_910, N.add, ref S[1078], shard_23(0.24d, (1.1d - (k_926 * 0.2d)), 0.32d), J.At(w_908, k_926), J.A((J.N(e_925) * (1.75d + (k_926 * 0.28d))), (5.75d - (k_926 * 0.12d)), ((-0.1d) + (k_926 * 0.1d))), J.A(0d, 0d, (J.N(e_925) * ((-0.25d) - (k_926 * 0.32d)))));
} } }
return default(Val);
}));
_ = J.M(cr_910, N.mesh, ref S[1079], mat_903, g_902);
Val arms_911 = J.M(J.A((-1d), 1d), N.map, ref S[1080], J.F1((_218, e_927) => { Val h_928 = grp_19(g_902, J.A((J.N(e_927) * 2.1d), 5.2d, 0d));
Val q_929 = J.New((Val)Sculpt_13);
_ = J.M(q_929, N.add, ref S[1081], tube_10(J.A(J.A(0d, 0d, 0d), J.A((J.N(e_927) * 0.15d), (-0.9d), 0d)), J.A(0.36d, 0.32d), 10d, 0d, default(Val)), 5917818d);
_ = J.M(q_929, N.add, ref S[1082], egg_8(0.55d, 0.8d, 0.55d, Val.Null, 22d, 2.8d), rock_905, J.A((J.N(e_927) * 0.16d), (-1.55d), 0.05d));
_ = J.M(q_929, N.add, ref S[1083], egg_8(0.6d, 0.45d, 0.6d, Val.Null, 22d, 3d), 8022684d, J.A((J.N(e_927) * 0.16d), (-2.4d), 0.15d));
_ = J.M(q_929, N.mesh, ref S[1084], skin_7(default(Val)), h_928);
Val c_930 = J.New((Val)Sculpt_13);
{ double k_931 = 0d;
for (; (k_931 < 3d); k_931++) { { _ = J.M(c_930, N.add, ref S[1085], shard_23(0.17d, 0.85d, 0.32d), J.At(w_908, k_931), J.A(((J.N(e_927) * 0.16d) + ((k_931 - 1d) * 0.34d)), (-2.6d), 0.3d), J.A(2.5d, 0d, 0d));
} } }
_ = J.M(c_930, N.add, ref S[1086], shard_23(0.22d, 0.9d, 0.32d), J.At(w_908, 0d), J.A((J.N(e_927) * 0.55d), (-1.5d), 0d), J.A(0d, 0d, (J.N(e_927) * (-0.9d))));
_ = J.M(c_930, N.mesh, ref S[1087], mat_903, h_928);
return h_928;
}));
return J.O(L21, legs_906, arms_911, bm_909);
}), J.F2((self219, b_932, bellyM_933) => { Val s_934 = default(Val);
Val S_935 = default(Val);
double W_936 = default(double);
s_934 = J.New((Val)Sculpt_13);
S_935 = mix_14(5136934d, 10137674d);
W_936 = 12630106d;
Val R_937 = rnd_6((Val)(6d));
_ = J.M(s_934, N.add, ref S[1088], egg_8(1.9d, 1.3d, 1.7d, J.F2((_220, v_942, u_943) => { if ((J.Yn(u_943, ref S[1090]) < 0d)) { _ = J.Set(v_942, N.y, ref S[1092], (J.Yn(v_942, ref S[1091]) * 0.8d));
}
_ = J.M(v_942, N.multiplyScalar, ref S[1093], (1d + ((0.012d * Lib.Sin((J.Xn(u_943, ref S[1094]) * 21d))) * Lib.Sin((J.Zn(u_943, ref S[1095]) * 19d)))));
return default(Val);
}), 40d, default(Val)), J.F1((_221, v_944) => J.C(S_935, ((J.Yn(v_944, ref S[1096]) * 0.4d) + 0.45d))), J.A(0d, 1.2d, 0d));
{ double k_945 = 0d;
for (; (k_945 < 34d); k_945++) { { double a_946 = (J.N(J.C(R_937)) * TAU_5);
double y_947 = (0.1d + (J.N(J.C(R_937)) * 0.75d));
double h_948 = Math.Sqrt((1d - (y_947 * y_947)));
double r_949 = (0.07d + (J.N(J.C(R_937)) * 0.13d));
if (((Lib.Cos(a_946) * h_948) > 0.62d)) { continue;
}
_ = J.M(s_934, N.add, ref S[1097], egg_8(r_949, r_949, r_949, Val.Null, 10d, default(Val)), (J.T((k_945 % 3d)) ? W_936 : 6979120d), J.A(((Lib.Sin(a_946) * h_948) * 1.86d), (1.2d + (y_947 * 1.27d)), ((Lib.Cos(a_946) * h_948) * 1.66d)));
} } }
_ = J.M(s_934, N.add, ref S[1098], tube_10(J.A(J.A((-1.55d), 1.42d, 0.95d), J.A((-0.8d), 1.2d, 1.56d), J.A(0d, 1.26d, 1.72d), J.A(0.8d, 1.2d, 1.56d), J.A(1.55d, 1.42d, 0.95d)), J.A(0.03d, 0.075d, 0.07d, 0.075d, 0.03d), 8d, 30d, default(Val)), 3818520d);
_ = J.M(s_934, N.pair, ref S[1099], J.F1((_222, e_950) => { _ = J.M(s_934, N.add, ref S[1100], egg_8(0.5d, 0.5d, 0.48d, default(Val), default(Val), default(Val)), J.F1((_223, v_951) => J.C(S_935, (J.Yn(v_951, ref S[1101]) + 0.6d))), J.A((J.N(e_950) * 0.78d), 2.22d, 0.9d));
_ = J.M(s_934, N.add, ref S[1102], egg_8(0.06d, 0.045d, 0.04d, Val.Null, 8d, default(Val)), 2764816d, J.A((J.N(e_950) * 0.17d), 1.72d, 1.62d));
_ = J.M(s_934, N.add, ref S[1103], egg_8(0.72d, 0.62d, 0.95d, default(Val), default(Val), default(Val)), J.M(J.C(S_935, 0.45d), N.getHex, ref S[1104]), J.A((J.N(e_950) * 1.55d), 0.62d, (-0.55d)), J.A(0d, (J.N(e_950) * 0.3d), 0d));
_ = J.M(s_934, N.add, ref S[1105], tube_10(J.A(J.A((J.N(e_950) * 1.2d), 1d, 0.9d), J.A((J.N(e_950) * 1.62d), 0.7d, 1.15d), J.A((J.N(e_950) * 1.55d), 0.2d, 1.35d)), J.A(0.36d, 0.32d, 0.26d), 12d, 0d, default(Val)), J.M(J.C(S_935, 0.5d), N.getHex, ref S[1106]));
{ Arr t49 = (kept30 ??= J.It(J.A(J.A(1.55d, 1.5d, 0d), J.A(1.85d, (-0.2d), 0.5d)))); for (int it49 = 0; it49 < t49.n; it49++) { Val x_952 = J.At(t49.a[it49], 0d);
Val z_953 = J.At(t49.a[it49], 1d);
Val a_954 = J.At(t49.a[it49], 2d);
{ { double k_955 = (-1d);
for (; (k_955 <= 1d); k_955++) { { _ = J.M(s_934, N.add, ref S[1107], tube_10(J.A(J.A((J.N(e_950) * J.N(x_952)), 0.14d, z_953), J.A(((J.N(e_950) * J.N(x_952)) + (Lib.Sin(((J.N(e_950) * J.N(a_954)) + (k_955 * 0.5d))) * 0.4d)), 0.12d, J.Add(z_953, (Val)((Lib.Cos((k_955 * 0.5d)) * 0.45d))))), J.A(0.14d, 0.09d), 8d, 0d, default(Val)), J.M(J.C(S_935, 0.6d), N.getHex, ref S[1108]));
_ = J.M(s_934, N.add, ref S[1109], egg_8(0.14d, 0.09d, 0.14d, Val.Null, 10d, default(Val)), W_936, J.A(((J.N(e_950) * J.N(x_952)) + (Lib.Sin(((J.N(e_950) * J.N(a_954)) + (k_955 * 0.5d))) * 0.48d)), 0.1d, J.Add(z_953, (Val)((Lib.Cos((k_955 * 0.5d)) * 0.52d)))));
} } }
} } }
return default(Val);
}));
_ = J.M(s_934, N.mesh, ref S[1110], skin_7(default(Val)), b_932);
Val be_938 = (Val)new Three.Mesh(egg_8(1.55d, 0.8d, 1.45d, default(Val), default(Val), default(Val)), bellyM_933);
_ = J.M(J.Get(be_938, N.position, ref S[1111]), N.set, ref S[1112], 0d, 0.82d, 0.22d);
_ = J.Set(J.Get(be_938, N.userData, ref S[1114]), N.crisp, ref S[1115], true);
_ = J.M(b_932, N.add, ref S[1116], be_938);
Val a_939 = J.New((Val)Sculpt_13);
double I_940 = 6974584d;
double D_941 = 4474447d;
_ = J.M(a_939, N.add, ref S[1117], egg_8(0.95d, 0.26d, 0.5d, Val.Null, 28d, 5d), I_940, J.A(0d, 2.95d, (-0.35d)));
_ = J.M(a_939, N.add, ref S[1118], egg_8(0.5d, 0.3d, 0.36d, Val.Null, 22d, 4d), D_941, J.A(0d, 2.58d, (-0.35d)));
_ = J.M(a_939, N.add, ref S[1119], egg_8(0.78d, 0.14d, 0.52d, Val.Null, 24d, 4d), D_941, J.A(0d, 2.36d, (-0.35d)));
_ = J.M(a_939, N.add, ref S[1120], tube_10(J.A(J.A(0.8d, 2.98d, (-0.35d)), J.A(1.35d, 3d, (-0.35d)), J.A(1.75d, 3.08d, (-0.35d))), J.A(0.24d, 0.16d, 0.02d), 12d, 0d, default(Val)), I_940);
_ = J.M(a_939, N.add, ref S[1121], tube_10(J.A(J.A((-1.2d), 1.9d, (-0.6d)), J.A((-0.6d), 2.42d, (-0.35d)), J.A(0d, 2.52d, (-0.3d)), J.A(0.6d, 2.42d, (-0.35d)), J.A(1.2d, 1.9d, (-0.6d))), J.A(0.09d, 0.09d, 0.09d), 8d, 24d, J.F1((_224, t_956) => (Val)((1d + (0.25d * Lib.Sin((J.N(t_956) * 90d))))))), 9075296d);
_ = J.M(a_939, N.mesh, ref S[1122], skin_7(default(Val)), b_932);
{ Arr t51 = (kept31 ??= J.It(J.A((-1d), 1d))); for (int it51 = 0; it51 < t51.n; it51++) { Val e_957 = t51.a[it51];
{ Val q_958 = glowEye_20(b_932, b_932, lidded_21(0.3d, e_957, 0.35d, 0.2d), 16765024d, J.A((J.N(e_957) * 0.86d), 2.3d, 1.26d), (J.N(e_957) * 0.35d));
_ = glowEye_20(b_932, q_958, egg_8(0.2d, 0.065d, 0.05d, Val.Null, 12d, default(Val)), 2759688d, J.A(0d, (-0.02d), 0.13d), 0d);
} } }
return default(Val);
}), J.F2((self225, g_959, nk_960) => { Val s_961 = default(Val);
Val L_962 = default(Val);
double D_963 = default(double);
Val n_965 = default(Val);
s_961 = J.New((Val)Sculpt_13);
L_962 = mix_14(7630988d, 13157594d);
D_963 = 5920366d;
double M_964 = 6982226d;
_ = J.M(s_961, N.add, ref S[1123], egg_8(1.1d, 1d, 2d, J.F2((_226, v_967, u_968) => { if ((J.Zn(u_968, ref S[1125]) > 0.2d)) { _ = J.Set(v_967, N.y, ref S[1128], (J.Yn(v_967, ref S[1126]) * (1d + ((J.Zn(u_968, ref S[1127]) - 0.2d) * 0.22d))));
_ = J.Set(v_967, N.x, ref S[1130], (J.Xn(v_967, ref S[1129]) * 1.06d));
}
if ((J.Yn(u_968, ref S[1132]) < 0d)) { _ = J.Set(v_967, N.y, ref S[1134], (J.Yn(v_967, ref S[1133]) * 0.86d));
}
return default(Val);
}), 34d, 2.3d), J.F1((_227, v_969) => J.C(L_962, ((J.Yn(v_969, ref S[1135]) * 0.5d) + 0.45d))), J.A(0d, 2.4d, 0d));
_ = J.M(s_961, N.pair, ref S[1136], J.F1((_228, e_970) => { { Arr t52 = (kept32 ??= J.It(J.A(J.A(0.75d, 0.5d), J.A((-0.95d), 0.42d)))); for (int it52 = 0; it52 < t52.n; it52++) { Val z_971 = J.At(t52.a[it52], 0d);
Val r_972 = J.At(t52.a[it52], 1d);
{ _ = J.M(s_961, N.add, ref S[1137], tube_10(J.M((Val)J.A0().AddAll(Lib.Array(16d)), N.map, ref S[1138], J.F2((_229, __973, i_974) => { double a_975 = (J.N(i_974) * 0.72d);
double q_976 = (J.N(r_972) * (1d - (J.N(i_974) / 17d)));
double y_977 = (Lib.Sin(a_975) * q_976);
Val zz_978 = J.Add(z_971, (Val)((Lib.Cos(a_975) * q_976)));
return J.A((J.N(e_970) * ((1.07d * Math.Sqrt(Lib.Max(0.05d, ((1d - Math.Pow((y_977 / 1.02d), 2d)) - (Math.Pow((J.N(zz_978) / 2.1d), 2d) * 0.75d))))) + 0.02d)), (2.45d + y_977), zz_978);
})), J.A(0.05d, 0.045d, 0.03d), 6d, 60d, default(Val)), 5130872d);
} } }
return default(Val);
}));
{ Arr t53 = (kept33 ??= J.It(J.A(J.A((-0.62d), (-1.25d)), J.A(0.62d, (-1.25d)), J.A((-0.62d), 1.15d), J.A(0.62d, 1.15d)))); for (int it53 = 0; it53 < t53.n; it53++) { Val x_979 = J.At(t53.a[it53], 0d);
Val z_980 = J.At(t53.a[it53], 1d);
{ _ = J.M(s_961, N.add, ref S[1139], tube_10(J.A(J.A(x_979, 2.3d, z_980), J.A((J.N(x_979) * 1.08d), 1.25d, J.Add(z_980, (Val)(((J.N(z_980) < 0d) ? (-0.14d) : 0.08d)))), J.A((J.N(x_979) * 1.05d), 0.3d, z_980)), J.A(0.46d, 0.22d, 0.19d), 12d, 0d, default(Val)), J.M(J.C(L_962, 0.35d), N.getHex, ref S[1140]));
_ = J.M(s_961, N.add, ref S[1141], egg_8(0.26d, 0.2d, 0.32d, J.F1((_230, v_981) => { _ = J.Set(v_981, N.y, ref S[1143], Lib.Max(J.Yn(v_981, ref S[1142]), (-0.13d)));
return default(Val);
}), 16d, default(Val)), 4078162d, J.A((J.N(x_979) * 1.05d), 0.14d, J.Add(z_980, (Val)(0.06d))));
} } }
{ double k_982 = 0d;
for (; (k_982 < 3d); k_982++) { { _ = J.M(s_961, N.add, ref S[1144], egg_8(0.36d, 0.09d, 0.42d, default(Val), default(Val), default(Val)), M_964, J.A((Lib.Sin((k_982 * 2.2d)) * 0.4d), (3.3d - ((k_982 % 2d) * 0.05d)), ((1.2d - (k_982 * 0.5d)) - ((k_982 > 2d) ? 0.3d : 0d))), J.A(0d, 0d, ((-Lib.Sin((k_982 * 2.2d))) * 0.4d)));
} } }
_ = J.M(s_961, N.add, ref S[1145], tube_10(J.A(J.A(0d, 2.75d, (-1.85d)), J.A(0d, 2.85d, (-2.25d)), J.A(0d, 2.5d, (-2.45d))), J.A(0.22d, 0.2d, 0.04d), 10d, 0d, default(Val)), J.M(J.C(L_962, 0.7d), N.getHex, ref S[1146]));
_ = J.M(s_961, N.mesh, ref S[1147], skin_7(default(Val)), g_959);
n_965 = J.New((Val)Sculpt_13);
_ = J.M(n_965, N.add, ref S[1148], tube_10(J.A(J.A(0d, (-0.4d), (-0.25d)), J.A(0d, 0.5d, 0.1d), J.A(0d, 1.3d, 0.4d)), J.A(0.72d, 0.5d, 0.42d), 18d, 0d, default(Val)), J.F1((_231, v_983) => J.C(L_962, ((J.Yn(v_983, ref S[1149]) * 0.3d) + 0.5d))));
_ = J.MN(n_965, N.shag, ref S[1150], J.L(J.A(0d, 0.1d, 0.35d), J.A(0.5d, 0.65d, 0.4d), 60d, 0.7d, 0.14d, 14210278d, 0.9d, J.F1((_232, u_984) => (Val)((J.Zn(u_984, ref S[1152]) > 0.1d)))));
_ = J.M(n_965, N.add, ref S[1153], egg_8(0.42d, 0.42d, 0.55d, default(Val), default(Val), default(Val)), J.M(J.C(L_962, 0.7d), N.getHex, ref S[1154]), J.A(0d, 1.45d, 0.6d));
_ = J.M(n_965, N.add, ref S[1155], tube_10(J.A(J.A(0d, 1.42d, 0.8d), J.A(0d, 1.26d, 1.3d), J.A(0d, 1.18d, 1.55d)), J.A(0.36d, 0.25d, 0.2d), 14d, 0d, default(Val)), J.M(J.C(L_962, 0.75d), N.getHex, ref S[1156]));
_ = J.M(n_965, N.add, ref S[1157], egg_8(0.17d, 0.12d, 0.12d, default(Val), default(Val), default(Val)), 4078162d, J.A(0d, 1.24d, 1.68d));
_ = J.M(n_965, N.pair, ref S[1158], J.F1((_233, e_985) => { _ = J.M(n_965, N.add, ref S[1159], egg_8(0.34d, 0.1d, 0.16d, default(Val), default(Val), default(Val)), J.M(J.C(L_962, 0.6d), N.getHex, ref S[1160]), J.A((J.N(e_985) * 0.62d), 1.6d, 0.35d), J.A(0d, (J.N(e_985) * 0.4d), (J.N(e_985) * 0.35d)));
_ = J.M(n_965, N.add, ref S[1161], tube_10(J.A(J.A((J.N(e_985) * 0.22d), 1.75d, 0.45d), J.A((J.N(e_985) * 0.4d), 2d, 0.45d), J.A((J.N(e_985) * 0.55d), 1.85d, 0.5d)), J.A(0.13d, 0.12d, 0.1d), 9d, 0d, default(Val)), D_963);
return default(Val);
}));
Val ring_966 = J.A();
{ double i_986 = 0d;
for (; (i_986 <= 24d); i_986++) { { double a_987 = (((-Math.PI) / 2d) + ((i_986 / 24d) * TAU_5));
_ = J.M(ring_966, N.push, ref S[1162], J.A((Lib.Cos(a_987) * 1.45d), (3d + (Lib.Sin(a_987) * 1.45d)), 0.5d));
} } }
_ = J.M(n_965, N.add, ref S[1163], tube_10(ring_966, J.A(0.15d, 0.17d, 0.14d, 0.17d, 0.15d), 10d, 90d, J.F1((_234, t_988) => (Val)((1d + (0.09d * Lib.Sin((J.N(t_988) * 150d))))))), J.F1((_235, v_989) => J.C(mix_14(5920366d, 10130612d), ((J.Yn(v_989, ref S[1164]) - 1.5d) / 3d))));
{ double k_990 = 0d;
for (; (k_990 < 9d); k_990++) { { double a_991 = (Math.PI * (0.08d + ((k_990 / 8d) * 0.84d)));
double l_992 = (0.62d + ((k_990 % 2d) * 0.4d));
_ = J.M(n_965, N.add, ref S[1165], tube_10(J.A(J.A(0d, 0d, 0d), J.A(0d, (l_992 * 0.5d), 0.05d), J.A((0.08d * ((k_990 < 4d) ? 1d : (-1d))), l_992, 0d)), J.A(0.12d, 0.08d, 0.01d), 8d, 0d, default(Val)), 11578056d, J.A((Lib.Cos(a_991) * 1.52d), (3d + (Lib.Sin(a_991) * 1.52d)), 0.5d), J.A(0d, 0d, (a_991 - (Math.PI / 2d))));
} } }
_ = J.M(n_965, N.mesh, ref S[1166], skin_7(default(Val)), nk_960);
{ Arr t54 = (kept34 ??= J.It(J.A((-1d), 1d))); for (int it54 = 0; it54 < t54.n; it54++) { Val e_993 = t54.a[it54];
{ _ = glowEye_20(nk_960, nk_960, lidded_21(0.1d, e_993, 0.3d, 0.3d), 14734591d, J.A((J.N(e_993) * 0.36d), 1.55d, 0.88d), (J.N(e_993) * 0.9d));
} } }
return default(Val);
}), J.F1((self236, b_994) => { Val s_995 = default(Val);
Val R_997 = default(Val);
double B_998 = default(double);
double D_999 = default(double);
s_995 = J.New((Val)Sculpt_13);
double I_996 = 5658726d;
R_997 = mix_14(8010278d, 12610116d);
B_998 = 14199888d;
D_999 = 3158074d;
Val along_1000(Val o_1006, Val prof_1007, Val c_1008, Val p_1009, double n_1010) => J.M(o_1006, N.add, ref S[1167], lathe_11(prof_1007, Val.Null, n_1010), c_1008, p_1009, J.A((Math.PI / 2d), 0d, 0d));
_ = J.M(s_995, N.add, ref S[1168], egg_8(1.25d, 0.42d, 2.6d, Val.Null, 34d, 5d), I_996, J.A(0d, 1.15d, 0d));
_ = J.M(s_995, N.add, ref S[1169], egg_8(1.38d, 0.1d, 2.75d, Val.Null, 34d, 6d), D_999, J.A(0d, 1.6d, 0d));
_ = along_1000(s_995, J.A(J.A(1.1d, (-1.7d)), J.A(1.18d, (-1.65d)), J.A(1.18d, 1.75d), J.A(1.05d, 1.9d)), J.F1((_238, v_1011) => J.C(R_997, (0.55d + (0.25d * Lib.Sin((J.Xn(v_1011, ref S[1170]) * 3d)))))), J.A(0d, 2.55d, 0.5d), 30d);
{ Arr t55 = (kept35 ??= J.It(J.A((-0.7d), 0.35d, 1.4d))); for (int it55 = 0; it55 < t55.n; it55++) { Val z_1012 = t55.a[it55];
{ _ = along_1000(s_995, J.A(J.A(1.16d, (-0.09d)), J.A(1.27d, (-0.05d)), J.A(1.27d, 0.05d), J.A(1.16d, 0.09d)), (Val)(B_998), J.A(0d, 2.55d, z_1012), 30d);
{ double k_1013 = 0d;
for (; (k_1013 < 12d); k_1013++) { { double a_1014 = ((k_1013 / 12d) * TAU_5);
_ = J.M(s_995, N.add, ref S[1171], egg_8(0.05d, 0.05d, 0.05d, Val.Null, 6d, default(Val)), 16047256d, J.A((Lib.Sin(a_1014) * 1.3d), (2.55d + (Lib.Cos(a_1014) * 1.3d)), z_1012));
} } }
} } }
_ = along_1000(s_995, J.M(J.A(J.A(0.01d, 0.34d), J.A(0.55d, 0.28d), J.A(0.95d, 0.12d), J.A(1.08d, 0d)), N.reverse, ref S[1172]), (Val)(6974586d), J.A(0d, 2.55d, 2.35d), 30d);
_ = along_1000(s_995, J.A(J.A(1.05d, (-0.1d)), J.A(1.22d, 0d), J.A(1.05d, 0.1d)), (Val)(B_998), J.A(0d, 2.55d, 2.38d), 30d);
_ = J.M(s_995, N.pair, ref S[1173], J.F1((_239, e_1015) => { _ = J.M(s_995, N.add, ref S[1174], tube_10(J.A(J.A((J.N(e_1015) * 0.18d), 3.02d, 2.68d), J.A((J.N(e_1015) * 0.52d), 3.12d, 2.6d), J.A((J.N(e_1015) * 0.88d), 2.92d, 2.5d)), J.A(0.09d, 0.14d, 0.07d), 9d, 0d, default(Val)), D_999);
_ = J.M(s_995, N.add, ref S[1175], lathe_11(J.A(J.A(0.26d, (-0.04d)), J.A(0.34d, 0d), J.A(0.26d, 0.06d)), default(Val), 28d), B_998, J.A((J.N(e_1015) * 0.46d), 2.68d, 2.62d), J.A((Math.PI / 2d), 0d, 0d));
_ = J.M(s_995, N.add, ref S[1176], tube_10(J.A(J.A((J.N(e_1015) * 1d), 3.35d, 1.9d), J.A((J.N(e_1015) * 1.05d), 3.4d, 0d), J.A((J.N(e_1015) * 1.05d), 3.4d, (-1.1d))), J.A(0.05d, 0.05d), 7d, 0d, default(Val)), B_998);
return default(Val);
}));
{ double k_1016 = (-3d);
for (; (k_1016 <= 3d); k_1016++) { { _ = J.M(s_995, N.add, ref S[1177], egg_8(0.1d, 0.17d, 0.07d, Val.Null, 10d, 3d), 15787204d, J.A((k_1016 * 0.2d), (2.02d + ((k_1016 * k_1016) * 0.018d)), (2.62d - ((k_1016 * k_1016) * 0.012d))));
} } }
_ = J.M(s_995, N.add, ref S[1178], tube_10(J.A(J.A((-0.8d), 2.28d, 2.52d), J.A(0d, 2.18d, 2.72d), J.A(0.8d, 2.28d, 2.52d)), J.A(0.06d, 0.09d, 0.06d), 8d, 0d, default(Val)), D_999);
_ = J.M(s_995, N.add, ref S[1179], tube_10(J.A(J.A((-0.75d), 1.92d, 2.5d), J.A(0d, 1.82d, 2.68d), J.A(0.75d, 1.92d, 2.5d)), J.A(0.06d, 0.08d, 0.06d), 8d, 0d, default(Val)), D_999);
_ = J.M(s_995, N.add, ref S[1180], egg_8(1.2d, 1.25d, 0.85d, Val.Null, 32d, 5d), 6959654d, J.A(0d, 2.75d, (-1.85d)));
_ = J.M(s_995, N.add, ref S[1181], egg_8(1.4d, 0.16d, 1.1d, J.F1((_240, v_1017) => { _ = J.Set(v_1017, N.y, ref S[1185], (J.Yn(v_1017, ref S[1182]) - ((J.Xn(v_1017, ref S[1183]) * J.Xn(v_1017, ref S[1184])) * 0.09d)));
return default(Val);
}), 30d, 4d), D_999, J.A(0d, 4.1d, (-1.85d)));
_ = J.M(s_995, N.pair, ref S[1186], J.F1((_241, e_1018) => { _ = J.M(s_995, N.add, ref S[1187], egg_8(0.06d, 0.4d, 0.42d, Val.Null, 18d, 4d), 16762992d, J.A((J.N(e_1018) * 1.19d), 3.15d, (-1.85d)));
_ = J.M(s_995, N.add, ref S[1188], egg_8(0.05d, 0.46d, 0.05d, Val.Null, 8d, default(Val)), D_999, J.A((J.N(e_1018) * 1.24d), 3.15d, (-1.85d)));
return default(Val);
}));
_ = J.M(s_995, N.add, ref S[1189], lathe_11(J.A(J.A(0.4d, 0d), J.A(0.44d, 0.35d), J.A(0.3d, 0.62d), J.A(0.01d, 0.7d)), default(Val), 28d), B_998, J.A(0d, 3.6d, 0.35d));
{ double k_1019 = (-4d);
for (; (k_1019 <= 4d); k_1019++) { { _ = J.M(s_995, N.add, ref S[1190], tube_10(J.A(J.A((k_1019 * 0.1d), 1.5d, 2.6d), J.A((k_1019 * 0.22d), 0.9d, 3.15d), J.A((k_1019 * 0.31d), 0.32d, (3.5d - (Math.Abs(k_1019) * 0.13d)))), J.A(0.08d, 0.07d, 0.07d), 7d, 0d, default(Val)), B_998);
} } }
_ = J.M(s_995, N.add, ref S[1191], tube_10(J.A(J.A((-1.3d), 0.34d, 2.98d), J.A(0d, 0.32d, 3.52d), J.A(1.3d, 0.34d, 2.98d)), J.A(0.09d, 0.1d, 0.09d), 8d, 0d, default(Val)), B_998);
_ = J.M(s_995, N.mesh, ref S[1192], skin_7(default(Val)), b_994);
Val c_1001 = J.New((Val)Sculpt_13);
_ = J.M(c_1001, N.add, ref S[1193], lathe_11(J.A(J.A(0.55d, 0d), J.A(0.4d, 0.2d), J.A(0.33d, 1d), J.A(0.62d, 1.5d), J.A(0.68d, 1.7d), J.A(0.6d, 1.72d), J.A(0.4d, 1.3d)), default(Val), 28d), D_999);
_ = J.M(c_1001, N.add, ref S[1194], lathe_11(J.A(J.A(0.62d, 1.48d), J.A(0.72d, 1.56d), J.A(0.7d, 1.66d)), default(Val), 28d), B_998);
Val chim_1002 = J.M(c_1001, N.mesh, ref S[1195], skin_7(default(Val)), b_994, J.A(0d, 3.55d, 1.6d));
Val wheels_1003 = J.A();
Val wg_1004 = J.C(J.F0((_242) => { Val w_1020 = J.New((Val)Sculpt_13);
_ = J.M(w_1020, N.add, ref S[1196], lathe_11(J.A(J.A(0.55d, (-0.12d)), J.A(0.72d, (-0.12d)), J.A(0.78d, (-0.05d)), J.A(0.72d, 0.12d), J.A(0.55d, 0.12d)), Val.Null, 26d), 3158074d, J.A(0d, 0d, 0d), J.A(0d, 0d, (Math.PI / 2d)));
{ double k_1021 = 0d;
for (; (k_1021 < 8d); k_1021++) { { _ = J.M(w_1020, N.add, ref S[1197], tube_10(J.A(J.A(0d, 0.1d, 0d), J.A(0d, 0.6d, 0d)), J.A(0.06d, 0.045d), 6d, 0d, default(Val)), 11029044d, J.A(0d, 0d, 0d), J.A(((k_1021 / 8d) * TAU_5), 0d, 0d));
} } }
_ = J.M(w_1020, N.add, ref S[1198], egg_8(0.18d, 0.16d, 0.16d, default(Val), default(Val), default(Val)), B_998, J.A(0d, 0d, 0d));
_ = J.M(w_1020, N.add, ref S[1199], egg_8(0.1d, 0.24d, 0.16d, default(Val), default(Val), default(Val)), 11029044d, J.A(0d, 0.42d, 0d));
return J.M(w_1020, N.geo, ref S[1200]);
}));
Val wm_1005 = skin_7(default(Val));
{ Arr t56 = (kept36 ??= J.It(J.A((-1.7d), 0d, 1.7d))); for (int it56 = 0; it56 < t56.n; it56++) { Val z_1022 = t56.a[it56];
{ { Arr t57 = (kept37 ??= J.It(J.A((-1d), 1d))); for (int it57 = 0; it57 < t57.n; it57++) { Val e_1023 = t57.a[it57];
{ Val w_1024 = (Val)new Three.Mesh(wg_1004, wm_1005);
_ = J.M(J.Get(w_1024, N.position, ref S[1201]), N.set, ref S[1202], (J.N(e_1023) * 1.3d), 0.72d, z_1022);
_ = J.Set(w_1024, N.castShadow, ref S[1203], true);
_ = J.Set(J.Get(w_1024, N.userData, ref S[1205]), N.crisp, ref S[1206], true);
_ = J.M(b_994, N.add, ref S[1207], w_1024);
_ = J.M(wheels_1003, N.push, ref S[1208], w_1024);
} } }
} } }
return J.O(L22, chim_1002, wheels_1003, J.M(J.A((-1d), 1d), N.map, ref S[1209], J.F1((_243, e_1025) => glowEye_20(b_994, b_994, lidded_21(0.25d, e_1025, 0.3d, 0.4d), 16765562d, J.A((J.N(e_1025) * 0.46d), 2.68d, 2.66d), 0d))));
}));
return default(Val);
}
public static Val Sculpt_13_ctor(Val self) { _ = J.Set(self, N.pos, ref S[0], J.A());
_ = J.Set(self, N.nor, ref S[1], J.A());
_ = J.Set(self, N.col, ref S[2], J.A());
_ = J.Set(self, N.idx, ref S[3], J.A());
return default(Val);
}
public static Val Sculpt_13_add(Val self, Val g_101, Val color_102, Val p2_2, Val p2_3, Val p2_4) { Val p_103 = J.Def(p2_2) ? p2_2 : J.A(0d, 0d, 0d);
Val r_104 = J.Def(p2_3) ? p2_3 : J.A(0d, 0d, 0d);
Val s_105 = J.Def(p2_4) ? p2_4 : (Val)(1d);
Val m_106 = J.M((Val)new Three.Matrix4(), N.compose, ref S[4], J.CSN(V_3_v, default(Val), J.A0().AddAll(p_103)), J.M((Val)new Three.Quaternion(), N.setFromEuler, ref S[5], (Val)new Three.Euler(J.A0().AddAll(r_104))), (J.T(Lib.Array_isArray(s_105)) ? J.CSN(V_3_v, default(Val), J.A0().AddAll(s_105)) : V_3(s_105, s_105, s_105)));
return J.M(self, N.put, ref S[6], g_101, color_102, m_106);
}
public static Val Sculpt_13_put(Val self, Val g_107, Val color_108, Val m_109) { return Lib.Quick_put(self, g_107, ((J.TypeOf(color_108) == "function") ? color_108 : C_4(color_108)), m_109);
}
public static Val Sculpt_13_pair(Val self, Val fn_110) { _ = J.C(fn_110, (-1d));
_ = J.C(fn_110, 1d);
return self;
}
public static Val Sculpt_13_shag(Val self, Val[] v5) { Val c_111 = J.Arg(v5, 0);
Val r_112 = J.Arg(v5, 1);
Val n_113 = J.Arg(v5, 2);
Val len_114 = J.Arg(v5, 3);
Val w_115 = J.Arg(v5, 4);
Val color_116 = J.Arg(v5, 5);
Val droop_117 = J.Def(J.Arg(v5, 6)) ? J.Arg(v5, 6) : (Val)(0.6d);
Val keep_118 = J.Arg(v5, 7);
Val seed_119 = J.Def(J.Arg(v5, 8)) ? J.Arg(v5, 8) : (Val)(1d);
Val d_122 = default(Val);
Val side_123 = default(Val);
Val q_124 = default(Val);
Val base_125 = default(Val);
Val k_126 = default(Val);
Val R_120 = rnd_6(seed_119);
Val u_121 = V_3(default(Val), default(Val), default(Val));
d_122 = V_3(default(Val), default(Val), default(Val));
side_123 = V_3(default(Val), default(Val), default(Val));
q_124 = V_3(default(Val), default(Val), default(Val));
base_125 = V_3(default(Val), default(Val), default(Val));
k_126 = V_3(default(Val), default(Val), default(Val));
Val col_127 = ((J.TypeOf(color_116) == "function") ? color_116 : J.C(J.F1((_6, a_128) => J.F0((_7) => a_128)), C_4(color_116)));
{ double i_129 = 0d;
for (; (i_129 < J.N(n_113)); i_129++) { { Val n0_134 = default(Val);
double W_136 = default(double);
Val tint_138 = default(Val);
double y_130 = (1d - ((2d * (i_129 + 0.5d)) / J.N(n_113)));
double a_131 = (i_129 * 2.39996d);
double h_132 = Math.Sqrt((1d - (y_130 * y_130)));
_ = J.M(u_121, N.set, ref S[7], (Lib.Cos(a_131) * h_132), y_130, (Lib.Sin(a_131) * h_132));
Val j_133 = J.C(R_120);
if ((J.T(keep_118) && !J.T(J.C(keep_118, u_121)))) { continue;
}
_ = J.M(base_125, N.set, ref S[8], (J.Xn(u_121, ref S[9]) * J.N(J.At(r_112, 0d))), (J.Yn(u_121, ref S[10]) * J.N(J.At(r_112, 1d))), (J.Zn(u_121, ref S[11]) * J.N(J.At(r_112, 2d))));
n0_134 = J.M(V_3((Val)((J.Xn(u_121, ref S[12]) / J.N(J.At(r_112, 0d)))), (Val)((J.Yn(u_121, ref S[13]) / J.N(J.At(r_112, 1d)))), (Val)((J.Zn(u_121, ref S[14]) / J.N(J.At(r_112, 2d))))), N.normalize, ref S[15]);
_ = J.M(J.M(d_122, N.set, ref S[16], 0d, (-1d), (-0.15d)), N.addScaledVector, ref S[17], n0_134, (-J.N(J.M(d_122, N.dot, ref S[18], n0_134))));
if ((J.N(J.M(d_122, N.lengthSq, ref S[20])) < 0.0001d)) { _ = J.M(d_122, N.set, ref S[21], 0d, 0d, (-1d));
}
_ = J.M(d_122, N.normalize, ref S[22]);
_ = J.M(J.M(side_123, N.crossVectors, ref S[23], d_122, n0_134), N.normalize, ref S[24]);
double L_135 = (J.N(len_114) * (0.7d + (0.6d * J.N(j_133))));
W_136 = (J.N(w_115) * (0.8d + (0.4d * J.N(J.C(R_120)))));
double o_137 = (J.Len(J.Get(self, N.pos, ref S[25])) / 3d);
tint_138 = J.C(col_127, u_121);
double t1_139 = (0.78d + (0.1d * J.N(j_133)));
double t2_140 = (1.02d + (0.22d * J.N(j_133)));
Val pt_141(double al_142, double ac_143, double up_144, double t_145) { _ = J.M(J.M(J.M(J.M(q_124, N.copy, ref S[26], base_125), N.addScaledVector, ref S[27], d_122, al_142), N.addScaledVector, ref S[28], side_123, ac_143), N.addScaledVector, ref S[29], n0_134, up_144);
_ = J.M(J.Get(self, N.pos, ref S[30]), N.push, ref S[31], J.Add(J.X(q_124, ref S[32]), J.At(c_111, 0d)), J.Add(J.Y(q_124, ref S[33]), J.At(c_111, 1d)), J.Add(J.Z(q_124, ref S[34]), J.At(c_111, 2d)));
_ = J.M(J.M(J.M(k_126, N.copy, ref S[35], n0_134), N.addScaledVector, ref S[36], side_123, ((ac_143 / W_136) * 0.9d)), N.normalize, ref S[37]);
_ = J.M(J.Get(self, N.nor, ref S[38]), N.push, ref S[39], J.X(k_126, ref S[40]), J.Y(k_126, ref S[41]), J.Z(k_126, ref S[42]));
_ = J.M(J.Get(self, N.col, ref S[43]), N.push, ref S[44], (J.Gn(tint_138, N.r, ref S[45]) * t_145), (J.N(J.Get(tint_138, N.g, ref S[46])) * t_145), (J.N(J.Get(tint_138, N.b, ref S[47])) * t_145));
return default(Val);
}
_ = pt_141(((-L_135) * 0.25d), 0d, (-0.02d), t1_139);
_ = pt_141(((L_135 * 0.25d) * J.N(droop_117)), (-W_136), (J.N(len_114) * 0.1d), t1_139);
_ = pt_141(((L_135 * 0.25d) * J.N(droop_117)), W_136, (J.N(len_114) * 0.1d), t1_139);
_ = pt_141((L_135 * J.N(droop_117)), ((J.N(J.C(R_120)) - 0.5d) * W_136), ((J.N(len_114) * (1d - J.N(droop_117))) + (J.N(len_114) * 0.22d)), t2_140);
_ = pt_141(((L_135 * 0.3d) * J.N(droop_117)), 0d, (J.N(len_114) * 0.32d), 1d);
_ = J.MN(J.Get(self, N.idx, ref S[48]), N.push, ref S[49], J.L(o_137, (o_137 + 1d), (o_137 + 4d), o_137, (o_137 + 4d), (o_137 + 2d), (o_137 + 1d), (o_137 + 3d), (o_137 + 4d), (o_137 + 4d), (o_137 + 3d), (o_137 + 2d)));
} } }
return self;
}
public static Val Sculpt_13_geo(Val self) { Val g_146 = (Val)new Three.BufferGeometry();
_ = J.M(g_146, N.setAttribute, ref S[50], "position", (Val)new Three.Float32BufferAttribute(J.Get(self, N.pos, ref S[51]), 3d));
_ = J.M(g_146, N.setAttribute, ref S[52], "normal", (Val)new Three.Float32BufferAttribute(J.Get(self, N.nor, ref S[53]), 3d));
_ = J.M(g_146, N.setAttribute, ref S[54], "color", (Val)new Three.Float32BufferAttribute(J.Get(self, N.col, ref S[55]), 3d));
_ = J.M(g_146, N.setIndex, ref S[56], J.Get(self, N.idx, ref S[57]));
return g_146;
}
public static Val Sculpt_13_mesh(Val self, Val mat_147, Val par_148, Val p10_2) { Val p_149 = J.Def(p10_2) ? p10_2 : J.A(0d, 0d, 0d);
Val m_150 = (Val)new Three.Mesh(J.M(self, N.geo, ref S[58]), (J.T(out Val t1, mat_147) ? t1 : skin_7(default(Val))));
_ = J.MN(J.Get(m_150, N.position, ref S[59]), N.set, ref S[60], J.A0().AddAll(p_149));
_ = J.Set(m_150, N.castShadow, ref S[61], true);
_ = J.Set(J.Get(m_150, N.userData, ref S[63]), N.crisp, ref S[64], true);
if (J.NN(out Val t3, par_148)) { _ = J.M(t3, N.add, ref S[65], m_150); }
return m_150;
}
public static Val V_3(Val x_25, Val y_26, Val z_27) => (Val)new Three.Vector3(x_25, y_26, z_27);
public static Val C_4(Val c_28) => (Val)new Three.Color(c_28);
public static Val rnd_6(Val seed_29) { double s_30 = default(double);
s_30 = ((J.N(seed_29) * 7919d) + 13d);
return J.F0((_247) => (Val)(((s_30 = ((s_30 * 16807d) % 2147483647d)) / 2147483647d)));
}
public static Val skin_7(Val p248_0) { Val t59 = J.Def(p248_0) ? p248_0 : (Val)J.O0();
Val t60 = J.Get(t59, N.tex, ref S[1210]);
if (!J.Def(t60)) t60 = (Val)(0d);
Val tex_31 = t60;
Val t61 = J.Get(t59, N.grain, ref S[1211]);
if (!J.Def(t61)) t61 = (Val)(1d);
Val grain_32 = t61;
Val o_33 = J.Without(t59, N.tex, N.grain);
return M_shaders.patchHide_25((Val)new Three.MeshLambertMaterial((Val)J.O0().Put(N.vertexColors, true).Spread(o_33)), tex_31, grain_32); }
public static Val egg_8(double rx_34, double ry_35, double rz_36, Val f_37, Val p249_4, Val p249_5) { Val n_38 = J.Def(p249_4) ? p249_4 : (Val)(26d);
Val sq_39 = J.Def(p249_5) ? p249_5 : (Val)(2d);
Val g_40 = (Val)new Three.SphereGeometry(1d, n_38, Lib.Round((J.N(n_38) * 0.7d)));
Val p_41 = J.Get(J.Get(g_40, N.attributes, ref S[1212]), N.position, ref S[1213]);
Val v_42 = V_3(default(Val), default(Val), default(Val));
Val u_43 = V_3(default(Val), default(Val), default(Val));
_ = Lib.Quick_egg(p_41, rx_34, ry_35, rz_36, f_37, sq_39);
_ = J.M(g_40, N.computeVertexNormals, ref S[1214]);
_ = seam_9(g_40, n_38);
return g_40;
}
public static Val seam_9(Val g_44, Val n_45) { Val N_46 = J.Get(J.Get(g_44, N.attributes, ref S[1215]), N.normal, ref S[1216]);
Val a_47 = V_3(default(Val), default(Val), default(Val));
Val b_48 = V_3(default(Val), default(Val), default(Val));
{ Val i_49 = (Val)(0d);
for (; J.Lt(J.Add(i_49, n_45), J.Get(N_46, N.count, ref S[1218])); _ = (i_49 = J.Add(i_49, J.Add(n_45, (Val)(1d))))) { { _ = J.M(J.M(J.M(a_47, N.fromBufferAttribute, ref S[1219], N_46, i_49), N.add, ref S[1220], J.M(b_48, N.fromBufferAttribute, ref S[1221], N_46, J.Add(i_49, n_45))), N.normalize, ref S[1222]);
_ = J.M(N_46, N.setXYZ, ref S[1223], i_49, J.X(a_47, ref S[1224]), J.Y(a_47, ref S[1225]), J.Z(a_47, ref S[1226]));
_ = J.M(N_46, N.setXYZ, ref S[1227], J.Add(i_49, n_45), J.X(a_47, ref S[1228]), J.Y(a_47, ref S[1229]), J.Z(a_47, ref S[1230]));
} } }
return default(Val);
}
public static Val tube_10(Val pts_50, Val rads_51, double sides_52, double steps_53, Val ring_54) { Val cv_55 = (Val)new Three.CatmullRomCurve3(J.M(pts_50, N.map, ref S[1231], J.F1((_252, q_65) => J.CSN(V_3_v, default(Val), J.A0().AddAll(q_65)))));
double n_56 = (J.T(out double t62, steps_53) ? t62 : (J.Len(pts_50) * 5d));
Val pos_57 = J.A();
Val idx_58 = J.A();
Val T_59 = V_3(default(Val), default(Val), default(Val));
Val N_60 = V_3((Val)(1d), (Val)(0d), (Val)(0d));
Val B_61 = V_3(default(Val), default(Val), default(Val));
Val c_62 = V_3(default(Val), default(Val), default(Val));
double W_63 = (sides_52 + 1d);
_ = Lib.Quick_tube(cv_55, n_56, sides_52, rads_51, ring_54, pos_57, idx_58);
Val g_64 = (Val)new Three.BufferGeometry();
_ = J.M(g_64, N.setAttribute, ref S[1232], "position", (Val)new Three.Float32BufferAttribute(pos_57, 3d));
_ = J.M(g_64, N.setIndex, ref S[1233], idx_58);
_ = J.M(g_64, N.computeVertexNormals, ref S[1234]);
_ = seam_9(g_64, (Val)(sides_52));
return g_64;
}
public static Val lathe_11(Val prof_66, Val f_67, double n_68) { Val pos_69 = default(Val);
Val v_71 = default(Val);
pos_69 = J.A();
Val idx_70 = J.A();
v_71 = V_3(default(Val), default(Val), default(Val));
_ = J.M(prof_66, N.forEach, ref S[1235], J.F2((_254, p254_0, j_75) => { Val r_73 = J.At(p254_0, 0d);
Val y_74 = J.At(p254_0, 1d);
{ double i_76 = 0d;
for (; (i_76 <= n_68); i_76++) { { double a_77 = ((i_76 / n_68) * TAU_5);
_ = J.M(v_71, N.set, ref S[1236], (Lib.Sin(a_77) * J.N(r_73)), y_74, (Lib.Cos(a_77) * J.N(r_73)));
if (J.T(f_67)) { _ = J.C(f_67, v_71, a_77, (J.N(j_75) / (J.Len(prof_66) - 1d)));
}
_ = J.M(pos_69, N.push, ref S[1237], J.X(v_71, ref S[1238]), J.Y(v_71, ref S[1239]), J.Z(v_71, ref S[1240]));
} } }
return default(Val);
}));
{ double j_78 = 0d;
for (; ((j_78 + 1d) < J.Len(prof_66)); j_78++) { { { double i_79 = 0d;
for (; (i_79 < n_68); i_79++) { { double a_80 = ((j_78 * (n_68 + 1d)) + i_79);
double b_81 = ((a_80 + n_68) + 1d);
_ = J.M(idx_70, N.push, ref S[1241], a_80, (a_80 + 1d), b_81, (a_80 + 1d), (b_81 + 1d), b_81);
} } }
} } }
Val g_72 = (Val)new Three.BufferGeometry();
_ = J.M(g_72, N.setAttribute, ref S[1242], "position", (Val)new Three.Float32BufferAttribute(pos_69, 3d));
_ = J.M(g_72, N.setIndex, ref S[1243], idx_70);
_ = J.M(g_72, N.computeVertexNormals, ref S[1244]);
_ = seam_9(g_72, (Val)(n_68));
return g_72;
}
public static Val blade_12(Val len_82, double w_83, double bend_84, double tip_85) { Val pos_86 = J.A();
Val nor_87 = J.A();
Val idx_88 = J.A();
double n_89 = 5d;
{ Arr t63 = (kept38 ??= J.It(J.A(1d, (-1d)))); for (int it63 = 0; it63 < t63.n; it63++) { Val s_91 = t63.a[it63];
{ { double i_92 = 0d;
for (; (i_92 <= n_89); i_92++) { { double t_93 = (i_92 / n_89);
double k_94 = ((w_83 * Math.Pow(Lib.Sin((Math.PI * Lib.Min(1d, (0.18d + (t_93 * (1d - (tip_85 * 0.3d))))))), 0.8d)) * ((t_93 > 0.999d) ? 0.06d : 1d));
{ Arr t64 = (kept39 ??= J.It(J.A((-1d), 0d, 1d))); for (int it64 = 0; it64 < t64.n; it64++) { Val e_95 = t64.a[it64];
{ _ = J.M(pos_86, N.push, ref S[1245], ((J.N(e_95) * k_94) * 0.5d), (t_93 * J.N(len_82)), ((((bend_84 * J.N(len_82)) * t_93) * t_93) + (J.T(e_95) ? 0d : (w_83 * 0.1d))));
_ = J.M(nor_87, N.push, ref S[1246], (J.N(e_95) * 0.35d), 0.1d, s_91);
} } }
} } }
} } }
{ double q_96 = 0d;
for (; (q_96 < 2d); q_96++) { { { double i_97 = 0d;
for (; (i_97 < n_89); i_97++) { { { double e_98 = 0d;
for (; (e_98 < 2d); e_98++) { { double a_99 = ((((q_96 * (n_89 + 1d)) * 3d) + (i_97 * 3d)) + e_98);
double b_100 = (a_99 + 3d);
if (J.T(q_96)) { _ = J.M(idx_88, N.push, ref S[1247], a_99, b_100, (a_99 + 1d), (a_99 + 1d), b_100, (b_100 + 1d));
} else { _ = J.M(idx_88, N.push, ref S[1248], a_99, (a_99 + 1d), b_100, (a_99 + 1d), (b_100 + 1d), b_100);
}
} } }
} } }
} } }
Val g_90 = (Val)new Three.BufferGeometry();
_ = J.M(g_90, N.setAttribute, ref S[1249], "position", (Val)new Three.Float32BufferAttribute(pos_86, 3d));
_ = J.M(g_90, N.setAttribute, ref S[1250], "normal", (Val)new Three.Float32BufferAttribute(nor_87, 3d));
_ = J.M(g_90, N.setIndex, ref S[1251], idx_88);
return g_90;
}
public static Val mix_14(double a_151, double b_152) { Val A_153 = default(Val);
Val B_154 = default(Val);
Val o_155 = default(Val);
A_153 = C_4((Val)(a_151));
B_154 = C_4((Val)(b_152));
o_155 = (Val)new Three.Color();
return J.F1((_257, k_156) => J.M(J.M(o_155, N.copy, ref S[1252], A_153), N.lerp, ref S[1253], B_154, Lib.Max(0d, Lib.Min(1d, J.N(k_156)))));
}
public static Val eye_17(Val s_157, double x_158, double y_159, double z_160, double r_161, double turn_162) { _ = J.M(s_157, N.add, ref S[1254], eyeBall_15, 2365986d, J.A(x_158, y_159, z_160), J.A(0d, turn_162, 0d), r_161);
_ = J.M(s_157, N.add, ref S[1255], glint_16, 16777215d, J.A((x_158 + (r_161 * 0.3d)), (y_159 + (r_161 * 0.42d)), (z_160 + (r_161 * 0.46d))), J.A(0d, turn_162, 0d), (r_161 * 0.28d));
return default(Val);
}
public static Val grp_19(Val par_283, Val p259_1) { Val p_284 = J.Def(p259_1) ? p259_1 : J.A(0d, 0d, 0d);
Val g_285 = (Val)new Three.Group();
_ = J.MN(J.Get(g_285, N.position, ref S[1256]), N.set, ref S[1257], J.A0().AddAll(p_284));
if (J.NN(out Val t65, par_283)) { _ = J.M(t65, N.add, ref S[1258], g_285); }
return g_285;
}
public static Val glowEye_20(Val g_286, Val par_287, Val geo_288, double col_289, Val p_290, double ry_291) { Val m_292 = (Val)new Three.Mesh(geo_288, (Val)new Three.MeshBasicMaterial(J.O(L23, col_289)));
_ = J.MN(J.Get(m_292, N.position, ref S[1259]), N.set, ref S[1260], J.A0().AddAll(p_290));
_ = J.Set(J.Get(m_292, N.rotation, ref S[1262]), N.y, ref S[1263], ry_291);
_ = J.Set(J.Get(m_292, N.userData, ref S[1265]), N.crisp, ref S[1266], true);
_ = J.M(par_287, N.add, ref S[1267], m_292);
return m_292;
}
public static Val lidded_21(double r_293, Val e_294, double lid_295, double slant_296) { return egg_8(r_293, (r_293 * 1.1d), (r_293 * 0.45d), J.F1((_262, v_297) => { _ = J.Set(v_297, N.y, ref S[1270], Lib.Min(J.Yn(v_297, ref S[1268]), ((r_293 * lid_295) + ((J.Xn(v_297, ref S[1269]) * J.N(e_294)) * slant_296))));
return default(Val);
}), 16d, default(Val));
}
public static Val spiral_22(Val e_298, Val R_299, Val turns_300, Val rad_301, Val out_302, Val col_303, Val s_304, Val p_305, Val r_306) { Val pts_307 = J.A();
Val rs_308 = J.A();
{ double i_310 = 0d;
for (; (i_310 <= 14d); i_310++) { { double t_311 = (i_310 / 14d);
double a_312 = (1.9d - (t_311 * J.N(turns_300)));
double k_313 = (J.N(R_299) * (1d - (t_311 * 0.5d)));
_ = J.M(pts_307, N.push, ref S[1271], J.A((((J.N(e_298) * J.N(out_302)) * t_311) * t_311), (Lib.Sin(a_312) * k_313), (Lib.Cos(a_312) * (-k_313))));
_ = J.M(rs_308, N.push, ref S[1272], (J.N(rad_301) * (1d - (t_311 * 0.85d))));
} } }
Val o_309 = J.M(J.At(pts_307, 0d), N.slice, ref S[1273]);
{ Arr t68 = J.It(pts_307); for (int it68 = 0; it68 < t68.n; it68++) { Val q_314 = t68.a[it68];
{ { double i_315 = 0d;
for (; (i_315 < 3d); i_315++) { { _ = J.SetK(q_314, i_315, (J.N(J.GetK(q_314, i_315)) - J.N(J.At(o_309, i_315))));
} } }
} } }
_ = J.M(s_304, N.add, ref S[1274], tube_10(pts_307, rs_308, 10d, 76d, J.F1((_264, t_316) => (Val)((1d + (0.06d * Lib.Sin((J.N(t_316) * 80d))))))), col_303, p_305, r_306);
return default(Val);
}
public static Val shard_23(double r_317, double h_318, double tip_319) { Val pos_320 = J.A();
Val q_321(double a_323, double y_324, double k_325) => J.A(((Lib.Sin(a_323) * r_317) * k_325), y_324, ((Lib.Cos(a_323) * r_317) * k_325));
{ double i_326 = 0d;
for (; (i_326 < 6d); i_326++) { { double a_327 = ((i_326 / 6d) * TAU_5);
double b_328 = (((i_326 + 1d) / 6d) * TAU_5);
Val A_329 = q_321(a_327, 0d, 0.72d);
Val B_330 = q_321(b_328, 0d, 0.72d);
Val D_331 = q_321(a_327, (h_318 * (1d - tip_319)), 1d);
Val E_332 = q_321(b_328, (h_318 * (1d - tip_319)), 1d);
Val T_333 = J.A((r_317 * 0.12d), h_318, 0d);
_ = J.MN(pos_320, N.push, ref S[1275], J.A0().AddAll(A_329).AddAll(B_330).AddAll(E_332).AddAll(A_329).AddAll(E_332).AddAll(D_331).AddAll(D_331).AddAll(E_332).AddAll(T_333).AddAll(B_330).AddAll(A_329).Add(0d).Add(0d).Add(0d));
} } }
Val g_322 = (Val)new Three.BufferGeometry();
_ = J.M(g_322, N.setAttribute, ref S[1276], "position", (Val)new Three.Float32BufferAttribute(pos_320, 3d));
_ = J.M(g_322, N.computeVertexNormals, ref S[1277]);
return g_322;
}
}
}
