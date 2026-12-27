// Written by unity/tools/translate from src/beasts.js. Do not edit: change the browser game and run the tool again.
#pragma warning disable
using System;
using Unity.IL2CPP.CompilerServices;

namespace Wisp.Js {
[Il2CppSetOption(Option.NullChecks, false), Il2CppSetOption(Option.ArrayBoundsChecks, false)]
public static class M_beasts {
static readonly Site[] S = new Site[1300];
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
FRIENDS_18 = J.O(L0, J.F0((self11) => { Val m_176 = default(Val);
Val s_177 = default(Val);
double O_178 = default(double);
double K_179 = default(double);
double D_180 = default(double);
Val bel_181 = default(Val);
Val tm_183 = default(Val);
Val hd_184 = default(Val);
Val h_185 = default(Val);
Val ears_186 = default(Val);
Val g_175 = (Val)new Three.Group();
m_176 = skin_7(J.O(L1, 3d, 1838084d));
s_177 = J.New((Val)Sculpt_13);
O_178 = 15764036d;
K_179 = 16769716d;
D_180 = 12079658d;
bel_181 = mix_14(K_179, O_178);
_ = J.M(s_177, N.add, ref S[66], egg_8(0.27d, 0.26d, 0.36d, default(Val), default(Val), default(Val)), J.F1((_12, v_187) => J.C(bel_181, ((J.Yn(v_187, ref S[67]) + 0.12d) * 5d))), J.A(0d, 0.36d, (-0.08d)));
_ = J.M(s_177, N.pair, ref S[68], J.F1((_13, e_188) => { { Arr t4 = (kept10 ??= J.It(J.A(0.14d, (-0.28d)))); for (int it4 = 0; it4 < t4.n; it4++) { Val z_189 = t4.a[it4];
{ _ = J.M(s_177, N.add, ref S[69], tube_10(J.A(J.A(0d, 0.12d, 0d), J.A(0d, (-0.06d), 0.01d), J.A(0d, (-0.17d), 0.05d)), J.A(0.1d, 0.085d, 0.1d), 10d, 0d, default(Val)), J.F1((_14, v_190) => ((J.Yn(v_190, ref S[71]) < (-0.1d)) ? C_4((Val)(D_180)) : C_4((Val)(O_178)))), J.A((J.N(e_188) * 0.15d), 0.2d, z_189));
} } }
return default(Val);
}));
_ = J.MN(s_177, N.shag, ref S[72], J.L(J.A(0d, 0.5d, 0.12d), J.A(0.24d, 0.2d, 0.22d), 46d, 0.16d, 0.05d, K_179, 0.7d, J.F1((_15, u_191) => (Val)((J.Zn(u_191, ref S[74]) > (-0.3d))))));
Val tail_182 = J.New((Val)Sculpt_13);
_ = J.M(tail_182, N.add, ref S[75], tube_10(J.A(J.A(0d, 0d, 0d), J.A(0d, 0.14d, (-0.14d)), J.A(0d, 0.34d, (-0.12d)), J.A(0.02d, 0.52d, (-0.2d))), J.A(0.05d, 0.11d, 0.09d, 0.01d), 10d, 0d, default(Val)), J.F1((_16, v_192) => J.C(mix_14(O_178, 16770698d), ((J.Yn(v_192, ref S[76]) - 0.05d) * 2.6d))));
tm_183 = J.M(tail_182, N.mesh, ref S[77], (Val)new Three.MeshBasicMaterial(J.O(L2, true)), g_175, J.A(0d, 0.45d, (-0.4d)));
_ = J.M(s_177, N.mesh, ref S[78], m_176, g_175);
hd_184 = J.New((Val)Sculpt_13);
_ = J.M(hd_184, N.add, ref S[79], egg_8(0.31d, 0.27d, 0.27d, J.F1((_17, v_193) => { if ((J.Yn(v_193, ref S[81]) < 0d)) { _ = J.Set(v_193, N.x, ref S[84], (J.Xn(v_193, ref S[82]) * (1d + (J.Yn(v_193, ref S[83]) * (-0.35d)))));
}
return default(Val);
}), default(Val), default(Val)), O_178);
_ = J.M(hd_184, N.add, ref S[85], egg_8(0.15d, 0.115d, 0.15d, default(Val), default(Val), default(Val)), K_179, J.A(0d, (-0.08d), 0.23d));
_ = J.M(hd_184, N.add, ref S[86], egg_8(0.05d, 0.038d, 0.035d, Val.Null, 10d, default(Val)), 3810336d, J.A(0d, (-0.02d), 0.375d));
_ = J.M(hd_184, N.add, ref S[87], tube_10(J.A(J.A((-0.075d), (-0.09d), 0.345d), J.A((-0.035d), (-0.12d), 0.365d), J.A(0d, (-0.095d), 0.38d), J.A(0.035d, (-0.12d), 0.365d), J.A(0.075d, (-0.09d), 0.345d)), J.A(0.01d, 0.01d, 0.01d), 6d, 0d, default(Val)), 5910564d);
_ = J.M(hd_184, N.add, ref S[88], egg_8(0.07d, 0.09d, 0.03d, Val.Null, 10d, default(Val)), K_179, J.A(0d, 0.13d, 0.235d), J.A((-0.45d), 0d, 0d));
_ = J.M(hd_184, N.pair, ref S[89], J.F1((_18, e_194) => { _ = eye_17(hd_184, (J.N(e_194) * 0.135d), 0.035d, 0.235d, 0.052d, (J.N(e_194) * 0.35d));
_ = J.M(hd_184, N.add, ref S[90], egg_8(0.045d, 0.02d, 0.02d, Val.Null, 8d, default(Val)), K_179, J.A((J.N(e_194) * 0.13d), 0.135d, 0.225d));
return default(Val);
}));
h_185 = J.M(hd_184, N.mesh, ref S[91], m_176, g_175, J.A(0d, 0.68d, 0.24d));
ears_186 = J.M(J.A((-1d), 1d), N.map, ref S[92], J.F1((_19, e_195) => { Val q_196 = J.New((Val)Sculpt_13);
_ = J.M(q_196, N.add, ref S[93], tube_10(J.A(J.A(0d, 0d, 0d), J.A((J.N(e_195) * 0.1d), 0.05d, 0d), J.A((J.N(e_195) * 0.19d), (-0.08d), 0.02d), J.A((J.N(e_195) * 0.2d), (-0.24d), 0.05d)), J.A(0.05d, 0.09d, 0.1d, 0.05d), 10d, 0d, default(Val)), D_180, J.A(0d, 0d, 0d), J.A(0d, 0d, 0d), J.A(1d, 1d, 0.6d));
return J.M(q_196, N.mesh, ref S[94], m_176, h_185, J.A((J.N(e_195) * 0.19d), 0.18d, 0d));
}));
return J.O(L3, g_175, J.F2((self20, t_197, go_198) => { _ = J.Set(J.Get(tm_183, N.rotation, ref S[96]), N.z, ref S[97], (Lib.Sin((J.N(t_197) * 9d)) * (J.T(go_198) ? 0.5d : 0.35d)));
_ = J.Set(J.Get(h_185, N.rotation, ref S[99]), N.z, ref S[100], (Lib.Sin((J.N(t_197) * 0.9d)) * 0.12d));
_ = J.Set(J.Get(h_185, N.position, ref S[102]), N.y, ref S[103], (0.68d + (Lib.Sin((J.N(t_197) * 2.4d)) * 0.012d)));
_ = J.M(ears_186, N.forEach, ref S[104], J.F2((_21, q_199, i_200) => (Val)(J.Set(J.Get(q_199, N.rotation, ref S[106]), N.z, ref S[107], (((J.T(i_200) ? 1d : (-1d)) * Lib.Sin((J.N(t_197) * (J.T(go_198) ? 12d : 2.4d)))) * (J.T(go_198) ? 0.3d : 0.05d))))));
return default(Val);
}));
}), J.F0((self22) => { Val g_201 = default(Val);
Val s_203 = default(Val);
Val M_204 = default(Val);
Val q_206 = default(Val);
g_201 = (Val)new Three.Group();
Val m_202 = skin_7(J.O(L1, 3d, 788486d));
s_203 = J.New((Val)Sculpt_13);
M_204 = mix_14(5914156d, 10122320d);
_ = J.M(s_203, N.add, ref S[108], egg_8(0.44d, 0.4d, 0.42d, J.F2((_23, v_207, u_208) => { double d_209 = ((J.Yn(u_208, ref S[110]) < 0d) ? (1d - ((0.2d * J.Yn(u_208, ref S[111])) * J.Yn(u_208, ref S[112]))) : 1d);
_ = J.Set(v_207, N.x, ref S[114], (J.Xn(v_207, ref S[113]) * d_209));
_ = J.Set(v_207, N.z, ref S[116], (J.Zn(v_207, ref S[115]) * d_209));
if ((J.Yn(u_208, ref S[118]) < (-0.5d))) { _ = J.Set(v_207, N.y, ref S[120], (J.Yn(v_207, ref S[119]) * 0.82d));
}
double a_210 = Lib.Atan2(J.Xn(u_208, ref S[121]), J.Zn(u_208, ref S[122]));
double k_211 = Lib.Max(0d, (1d - (Math.Abs((J.Yn(u_208, ref S[123]) - 0.25d)) * 2.6d)));
_ = J.M(v_207, N.multiplyScalar, ref S[124], (1d + ((k_211 * 0.05d) * Lib.Sin((a_210 * 6d)))));
return default(Val);
}), default(Val), default(Val)), J.F1((_24, v_212) => J.C(M_204, ((J.Yn(v_212, ref S[125]) + 0.35d) * 1.5d))), J.A(0d, 0.42d, 0d));
_ = J.M(s_203, N.add, ref S[126], egg_8(0.3d, 0.19d, 0.1d, default(Val), default(Val), default(Val)), 13148280d, J.A(0d, 0.4d, 0.35d), J.A((-0.1d), 0d, 0d));
_ = J.M(s_203, N.pair, ref S[127], J.F1((_25, e_213) => { _ = J.M(s_203, N.add, ref S[128], egg_8(0.14d, 0.08d, 0.18d, default(Val), default(Val), default(Val)), 4862500d, J.A((J.N(e_213) * 0.2d), 0.07d, 0.12d));
_ = J.M(s_203, N.add, ref S[129], egg_8(0.09d, 0.14d, 0.09d, default(Val), default(Val), default(Val)), 8017984d, J.A((J.N(e_213) * 0.42d), 0.36d, 0.1d), J.A(0d, 0d, (J.N(e_213) * 0.5d)));
_ = eye_17(s_203, (J.N(e_213) * 0.12d), 0.46d, 0.42d, 0.055d, (J.N(e_213) * 0.25d));
_ = J.M(s_203, N.add, ref S[130], egg_8(0.045d, 0.028d, 0.02d, Val.Null, 8d, default(Val)), 14719610d, J.A((J.N(e_213) * 0.2d), 0.385d, 0.42d), J.A(0d, (J.N(e_213) * 0.4d), 0d));
return default(Val);
}));
_ = J.M(s_203, N.add, ref S[131], tube_10(J.A(J.A((-0.06d), 0.36d, 0.452d), J.A(0d, 0.33d, 0.456d), J.A(0.06d, 0.36d, 0.452d)), J.A(0.011d, 0.011d, 0.011d), 6d, 0d, default(Val)), 4860444d);
_ = J.M(s_203, N.mesh, ref S[132], m_202, g_201);
Val sp_205 = J.New((Val)Sculpt_13);
_ = J.M(sp_205, N.add, ref S[133], tube_10(J.A(J.A(0d, 0d, 0d), J.A(0.02d, 0.12d, 0d), J.A(0d, 0.22d, 0.01d)), J.A(0.028d, 0.022d, 0.018d), 8d, 0d, default(Val)), 6987850d);
{ Arr t9 = (kept11 ??= J.It(J.A(J.A((-1.05d), 0.26d), J.A(0.95d, 0.3d)))); for (int it9 = 0; it9 < t9.n; it9++) { Val a_214 = J.At(t9.a[it9], 0d);
Val l_215 = J.At(t9.a[it9], 1d);
{ _ = J.M(sp_205, N.add, ref S[134], blade_12(l_215, 0.17d, 0.35d, 0.35d), 9227352d, J.A(0d, 0.2d, 0d), J.A(0d, 0d, a_214));
} } }
_ = J.M(sp_205, N.add, ref S[135], egg_8(0.05d, 0.07d, 0.05d, Val.Null, 10d, default(Val)), 6990079d, J.A(0d, 0.27d, 0d));
q_206 = J.M(sp_205, N.mesh, ref S[136], m_202, g_201, J.A(0d, 0.78d, 0d));
return J.O(L3, g_201, J.F2((self26, t_216, go_217) => { _ = J.Set(J.Get(q_206, N.rotation, ref S[138]), N.z, ref S[139], (Lib.Sin((J.N(t_216) * 2.1d)) * 0.16d));
_ = J.Set(J.Get(q_206, N.rotation, ref S[141]), N.x, ref S[142], (Lib.Sin((J.N(t_216) * 1.5d)) * 0.1d));
double k_218 = (Lib.Sin((J.N(t_216) * (J.T(go_217) ? 14d : 2.6d))) * (J.T(go_217) ? 0.05d : 0.02d));
_ = J.M(J.Get(J.At(J.Get(g_201, N.children, ref S[143]), 0d), N.scale, ref S[144]), N.set, ref S[145], (1d - k_218), (1d + k_218), (1d - k_218));
_ = J.Set(J.Get(q_206, N.position, ref S[147]), N.y, ref S[148], (0.78d * (1d + k_218)));
return default(Val);
}));
}), J.F0((self27) => { Val s_221 = default(Val);
Val B_223 = default(Val);
Val q_225 = default(Val);
Val g_219 = (Val)new Three.Group();
Val m_220 = skin_7(J.O(L1, 3d, 1713200d));
s_221 = J.New((Val)Sculpt_13);
double W_222 = 16055295d;
B_223 = mix_14(11065588d, 16777215d);
_ = J.M(s_221, N.add, ref S[149], egg_8(0.27d, 0.29d, 0.26d, default(Val), default(Val), default(Val)), J.F1((_28, v_226) => J.C(B_223, ((J.Yn(v_226, ref S[150]) * 2d) + 0.6d))), J.A(0d, 0.42d, 0d));
_ = J.MN(s_221, N.shag, ref S[151], J.L(J.A(0d, 0.44d, (-0.03d)), J.A(0.27d, 0.29d, 0.26d), 150d, 0.26d, 0.035d, J.F1((_29, u_227) => J.C(B_223, ((J.Yn(u_227, ref S[152]) * 0.5d) + 0.7d))), 0.25d, J.F1((_30, u_228) => (Val)(!(((J.Zn(u_228, ref S[154]) > 0.45d) && (J.Yn(u_228, ref S[156]) > (-0.65d))) && (J.Yn(u_228, ref S[158]) < 0.5d))))));
_ = J.M(s_221, N.add, ref S[159], egg_8(0.19d, 0.17d, 0.06d, default(Val), default(Val), default(Val)), 16773852d, J.A(0d, 0.42d, 0.225d));
_ = J.M(s_221, N.pair, ref S[160], J.F1((_31, e_229) => { _ = eye_17(s_221, (J.N(e_229) * 0.085d), 0.45d, 0.285d, 0.042d, (J.N(e_229) * 0.2d));
_ = J.M(s_221, N.add, ref S[161], egg_8(0.035d, 0.022d, 0.015d, Val.Null, 8d, default(Val)), 16758960d, J.A((J.N(e_229) * 0.135d), 0.385d, 0.268d));
_ = J.M(s_221, N.add, ref S[162], tube_10(J.A(J.A((J.N(e_229) * 0.1d), 0.2d, 0d), J.A((J.N(e_229) * 0.11d), 0.1d, 0.02d), J.A((J.N(e_229) * 0.11d), 0.04d, 0.03d)), J.A(0.028d, 0.024d, 0.03d), 8d, 0d, default(Val)), 14723168d);
_ = J.M(s_221, N.add, ref S[163], egg_8(0.065d, 0.032d, 0.11d, default(Val), default(Val), default(Val)), 14723168d, J.A((J.N(e_229) * 0.11d), 0.035d, 0.07d));
return default(Val);
}));
_ = J.M(s_221, N.add, ref S[164], egg_8(0.03d, 0.022d, 0.03d, Val.Null, 8d, default(Val)), 15769680d, J.A(0d, 0.4d, 0.292d));
_ = J.M(s_221, N.mesh, ref S[165], m_220, g_219);
Val p_224 = J.New((Val)Sculpt_13);
_ = J.M(p_224, N.add, ref S[166], tube_10(J.A(J.A(0d, 0d, 0d), J.A(0.01d, 0.2d, 0d), J.A(0d, 0.34d, 0d)), J.A(0.018d, 0.012d, 0.012d), 6d, 0d, default(Val)), 10139770d);
{ double k_230 = 0d;
for (; (k_230 < 16d); k_230++) { { double a_231 = (k_230 * 2.4d);
double o_232 = (0.45d + ((k_230 % 3d) * 0.32d));
_ = J.M(p_224, N.add, ref S[167], blade_12((Val)(0.26d), 0.05d, 0.3d, 0.35d), W_222, J.A(0d, 0.33d, 0d), J.A((Lib.Cos(a_231) * o_232), a_231, (Lib.Sin(a_231) * o_232)));
} } }
q_225 = J.M(p_224, N.mesh, ref S[168], m_220, g_219, J.A(0d, 0.68d, 0d));
return J.O(L3, g_219, J.F2((self32, t_233, go_234) => { _ = J.Set(J.Get(q_225, N.rotation, ref S[170]), N.z, ref S[171], (Lib.Sin((J.N(t_233) * 1.7d)) * 0.14d));
_ = J.Set(J.Get(q_225, N.rotation, ref S[173]), N.y, ref S[174], (J.N(t_233) * (J.T(go_234) ? 3d : 0.4d)));
return default(Val);
}));
}), J.F0((self33) => { Val g_235 = default(Val);
Val s_237 = default(Val);
Val P_239 = default(Val);
Val wm_240 = default(Val);
Val wings_241 = default(Val);
g_235 = (Val)new Three.Group();
Val m_236 = skin_7(J.O(L1, 3d, 3813400d));
s_237 = J.New((Val)Sculpt_13);
double F_238 = 16773836d;
P_239 = mix_14(16770186d, 16751296d);
_ = J.M(s_237, N.add, ref S[175], egg_8(0.15d, 0.15d, 0.28d, default(Val), default(Val), default(Val)), F_238, J.A(0d, 0.5d, (-0.12d)), J.A(0.5d, 0d, 0d));
_ = J.MN(s_237, N.shag, ref S[176], J.L(J.A(0d, 0.62d, 0.05d), J.A(0.2d, 0.17d, 0.18d), 110d, 0.13d, 0.04d, F_238, 0.6d));
_ = J.M(s_237, N.add, ref S[177], egg_8(0.18d, 0.165d, 0.16d, default(Val), default(Val), default(Val)), F_238, J.A(0d, 0.76d, 0.16d));
_ = J.M(s_237, N.pair, ref S[178], J.F1((_34, e_242) => { _ = eye_17(s_237, (J.N(e_242) * 0.085d), 0.775d, 0.285d, 0.056d, (J.N(e_242) * 0.35d));
_ = J.M(s_237, N.add, ref S[179], tube_10(J.A(J.A((J.N(e_242) * 0.06d), 0.9d, 0.2d), J.A((J.N(e_242) * 0.16d), 1.05d, 0.24d), J.A((J.N(e_242) * 0.28d), 1.1d, 0.2d)), J.A(0.014d, 0.012d, 0.008d), 6d, 0d, default(Val)), 13145194d);
{ double k_243 = 0d;
for (; (k_243 < 6d); k_243++) { { { Arr t15 = (kept12 ??= J.It(J.A((-1d), 1d))); for (int it15 = 0; it15 < t15.n; it15++) { Val u_244 = t15.a[it15];
{ _ = J.M(s_237, N.add, ref S[180], blade_12((Val)((0.1d - (k_243 * 0.008d))), 0.025d, 0.1d, 0.35d), 14725248d, J.A((J.N(e_242) * (0.1d + (k_243 * 0.034d))), (0.965d + (k_243 * 0.024d)), 0.225d), J.A(0d, 0d, (((-J.N(e_242)) * 1d) + (J.N(u_244) * 1.1d))));
} } }
} } }
return default(Val);
}));
_ = J.M(s_237, N.mesh, ref S[181], m_236, g_235);
wm_240 = (Val)new Three.MeshBasicMaterial(J.O(L4, true, Three.DoubleSide, true, 0.94d));
wings_241 = J.M(J.A((-1d), 1d), N.map, ref S[182], J.F1((_35, e_245) => { Val w_246 = J.New((Val)Sculpt_13);
{ Arr t16 = (kept13 ??= J.It(J.A(J.A(0.36d, 0.25d, 0.36d, 0.2d, 0.55d, 0d), J.A(0.25d, 0.2d, 0.27d, (-0.13d), (-0.5d), (-0.03d))))); for (int it16 = 0; it16 < t16.n; it16++) { Val rx_247 = J.At(t16.a[it16], 0d);
Val ry_248 = J.At(t16.a[it16], 1d);
Val x_249 = J.At(t16.a[it16], 2d);
Val y_250 = J.At(t16.a[it16], 3d);
Val a_251 = J.At(t16.a[it16], 4d);
Val z_252 = J.At(t16.a[it16], 5d);
{ _ = J.M(w_246, N.add, ref S[183], egg_8(J.N(rx_247), J.N(ry_248), 0.012d, J.F2((_36, v_253, u_254) => { _ = J.Set(v_253, N.y, ref S[186], (J.Yn(v_253, ref S[184]) * (0.72d + ((J.Xn(u_254, ref S[185]) * J.N(e_245)) * 0.3d))));
_ = J.Set(v_253, N.x, ref S[189], (J.Xn(v_253, ref S[187]) + (Lib.Sin((J.Yn(u_254, ref S[188]) * 9d)) * 0.012d)));
return default(Val);
}), 24d, default(Val)), J.F1((_37, v_255) => J.C(P_239, (((J.N(J.Add((Val)((J.Xn(v_255, ref S[190]) * J.N(e_245))), rx_247)) / (2d * J.N(rx_247))) * 1.1d) - 0.05d))), J.A((J.N(e_245) * J.N(x_249)), y_250, z_252), J.A(0d, 0d, (J.N(e_245) * J.N(a_251))));
{ Arr t17 = (kept14 ??= J.It(J.A(J.A(0.075d, 16776168d, 0.014d), J.A(0.04d, 8018586d, 0.022d)))); for (int it17 = 0; it17 < t17.n; it17++) { Val q_256 = J.At(t17.a[it17], 0d);
Val c_257 = J.At(t17.a[it17], 1d);
Val dz_258 = J.At(t17.a[it17], 2d);
{ { Arr t18 = (kept15 ??= J.It(J.A(1d, (-1d)))); for (int it18 = 0; it18 < t18.n; it18++) { Val f_259 = t18.a[it18];
{ _ = J.M(w_246, N.add, ref S[191], egg_8(J.N(q_256), J.N(q_256), 0.008d, Val.Null, 12d, default(Val)), c_257, J.A((J.N(e_245) * J.N(J.Add(x_249, (Val)(((J.N(rx_247) * 0.35d) * Lib.Cos(J.N(a_251))))))), J.Add(y_250, (Val)(((J.N(rx_247) * 0.35d) * Lib.Sin(J.N(a_251))))), J.Add(z_252, (Val)((J.N(f_259) * J.N(dz_258))))));
} } }
} } }
} } }
return J.M(w_246, N.mesh, ref S[192], wm_240, g_235, J.A((J.N(e_245) * 0.1d), 0.64d, (-0.02d)));
}));
return J.O(L3, g_235, J.F1((self38, t_260) => { double f_261 = default(double);
f_261 = (Lib.Sin((J.N(t_260) * 13d)) * 0.6d);
_ = J.M(wings_241, N.forEach, ref S[193], J.F2((_39, w_262, i_263) => (Val)(J.Set(J.Get(w_262, N.rotation, ref S[195]), N.y, ref S[196], ((J.T(i_263) ? (-1d) : 1d) * (0.35d + (f_261 * 0.8d)))))));
return default(Val);
}));
}), J.F0((self40) => { Val m_265 = default(Val);
Val s_266 = default(Val);
double O_267 = default(double);
double Y_269 = default(double);
Val bel_270 = default(Val);
Val tm_272 = default(Val);
Val hd_273 = default(Val);
Val h_274 = default(Val);
Val ears_275 = default(Val);
Val g_264 = (Val)new Three.Group();
m_265 = skin_7(J.O(L1, 3d, 1051680d));
s_266 = J.New((Val)Sculpt_13);
O_267 = 9404400d;
double K_268 = 15261951d;
Y_269 = 16765562d;
bel_270 = mix_14(K_268, O_267);
_ = J.M(s_266, N.add, ref S[197], egg_8(0.17d, 0.19d, 0.27d, default(Val), default(Val), default(Val)), J.F1((_41, v_276) => J.C(bel_270, ((J.Yn(v_276, ref S[198]) + 0.09d) * 7d))), J.A(0d, 0.32d, (-0.04d)), J.A((-0.35d), 0d, 0d));
_ = J.M(s_266, N.pair, ref S[199], J.F1((_42, e_277) => { _ = J.M(s_266, N.add, ref S[200], egg_8(0.075d, 0.12d, 0.13d, default(Val), default(Val), default(Val)), O_267, J.A((J.N(e_277) * 0.14d), 0.2d, (-0.16d)));
_ = J.M(s_266, N.add, ref S[201], egg_8(0.05d, 0.035d, 0.12d, default(Val), default(Val), default(Val)), Y_269, J.A((J.N(e_277) * 0.14d), 0.04d, (-0.06d)));
_ = J.M(s_266, N.add, ref S[202], tube_10(J.A(J.A((J.N(e_277) * 0.09d), 0.34d, 0.12d), J.A((J.N(e_277) * 0.1d), 0.18d, 0.2d), J.A((J.N(e_277) * 0.09d), 0.05d, 0.2d)), J.A(0.05d, 0.038d, 0.045d), 8d, 0d, default(Val)), J.F1((_43, v_278) => ((J.Yn(v_278, ref S[204]) < 0.1d) ? C_4((Val)(Y_269)) : C_4((Val)(O_267)))));
return default(Val);
}));
_ = J.M(s_266, N.mesh, ref S[205], m_265, g_264);
Val tl_271 = J.New((Val)Sculpt_13);
_ = J.M(tl_271, N.add, ref S[206], tube_10(J.A(J.A(0d, 0d, 0d), J.A(0d, 0.02d, (-0.2d)), J.A(0d, 0.26d, (-0.36d)), J.A(0d, 0.52d, (-0.26d)), J.A(0d, 0.6d, (-0.06d)), J.A(0d, 0.48d, 0.02d)), J.A(0.05d, 0.09d, 0.13d, 0.14d, 0.11d, 0.03d), 12d, 26d, default(Val)), J.F1((_44, v_279) => ((Lib.Sin(((J.Yn(v_279, ref S[209]) * 26d) - (J.Zn(v_279, ref S[210]) * 8d))) > 0.35d) ? C_4((Val)(Y_269)) : C_4((Val)(O_267)))));
tm_272 = J.M(tl_271, N.mesh, ref S[211], m_265, g_264, J.A(0d, 0.28d, (-0.24d)));
hd_273 = J.New((Val)Sculpt_13);
_ = J.M(hd_273, N.add, ref S[212], egg_8(0.2d, 0.17d, 0.19d, J.F1((_45, v_280) => { if ((J.Zn(v_280, ref S[214]) > 0d)) { double k_281 = (1d - (J.Zn(v_280, ref S[215]) * 1.5d));
_ = J.Set(v_280, N.x, ref S[217], (J.Xn(v_280, ref S[216]) * k_281));
_ = J.Set(v_280, N.y, ref S[219], (J.Yn(v_280, ref S[218]) * (k_281 * 1.05d)));
}
return default(Val);
}), default(Val), default(Val)), O_267);
_ = J.M(hd_273, N.add, ref S[220], egg_8(0.085d, 0.06d, 0.07d, default(Val), default(Val), default(Val)), K_268, J.A(0d, (-0.05d), 0.145d));
_ = J.M(hd_273, N.add, ref S[221], egg_8(0.028d, 0.022d, 0.02d, Val.Null, 8d, default(Val)), 3811408d, J.A(0d, (-0.02d), 0.212d));
_ = J.M(hd_273, N.pair, ref S[222], J.F1((_46, e_282) => { _ = eye_17(hd_273, (J.N(e_282) * 0.1d), 0.025d, 0.125d, 0.05d, (J.N(e_282) * 0.6d));
_ = J.M(hd_273, N.add, ref S[223], egg_8(0.03d, 0.018d, 0.012d, Val.Null, 8d, default(Val)), Y_269, J.A((J.N(e_282) * 0.09d), 0.105d, 0.115d), J.A(0d, (J.N(e_282) * 0.6d), (J.N(e_282) * (-0.3d))));
return default(Val);
}));
h_274 = J.M(hd_273, N.mesh, ref S[224], m_265, g_264, J.A(0d, 0.56d, 0.14d));
ears_275 = J.M(J.A((-1d), 1d), N.map, ref S[225], J.F1((_47, e_283) => { Val q_284 = J.New((Val)Sculpt_13);
_ = J.M(q_284, N.add, ref S[226], egg_8(0.095d, 0.24d, 0.035d, J.F2((_48, v_286, u_287) => { _ = J.Set(v_286, N.x, ref S[231], (J.Xn(v_286, ref S[227]) * ((J.Yn(u_287, ref S[229]) > 0d) ? (1d - (J.Yn(u_287, ref S[230]) * 0.45d)) : 1d)));
return default(Val);
}), default(Val), default(Val)), O_267, J.A(0d, 0.2d, 0d));
_ = J.M(q_284, N.add, ref S[232], egg_8(0.06d, 0.18d, 0.03d, J.F2((_49, v_288, u_289) => { _ = J.Set(v_288, N.x, ref S[237], (J.Xn(v_288, ref S[233]) * ((J.Yn(u_289, ref S[235]) > 0d) ? (1d - (J.Yn(u_289, ref S[236]) * 0.45d)) : 1d)));
return default(Val);
}), default(Val), default(Val)), 16758984d, J.A(0d, 0.19d, 0.014d));
Val o_285 = J.M(q_284, N.mesh, ref S[238], m_265, h_274, J.A((J.N(e_283) * 0.1d), 0.11d, (-0.03d)));
_ = J.Set(J.Get(o_285, N.rotation, ref S[240]), N.z, ref S[241], ((-J.N(e_283)) * 0.45d));
return o_285;
}));
return J.O(L3, g_264, J.F2((self50, t_290, go_291) => { double tw_292 = default(double);
_ = J.Set(J.Get(tm_272, N.rotation, ref S[243]), N.z, ref S[244], (Lib.Sin((J.N(t_290) * (J.T(go_291) ? 11d : 2d))) * 0.22d));
tw_292 = (Lib.Max(0d, (Lib.Sin((J.N(t_290) * 2.3d)) - 0.85d)) * 2.4d);
_ = J.M(ears_275, N.forEach, ref S[245], J.F2((_51, q_293, i_294) => { _ = J.Set(J.Get(q_293, N.rotation, ref S[247]), N.x, ref S[248], (J.T(go_291) ? (-0.7d) : ((-tw_292) * (J.T(i_294) ? 1d : 0.2d))));
return default(Val);
}));
_ = J.Set(J.Get(h_274, N.rotation, ref S[250]), N.y, ref S[251], (J.T(go_291) ? 0d : (Lib.Sin((J.N(t_290) * 0.8d)) * 0.4d)));
return default(Val);
}));
}));
BEASTS_24 = J.O(L5, J.F1((self52, g_346) => { double B_347 = default(double);
double D_348 = default(double);
double I_349 = default(double);
Val iron_351 = default(Val);
Val t_354 = default(Val);
Val a_357 = default(Val);
B_347 = 13672528d;
D_348 = 9069104d;
I_349 = 5657696d;
Val brass_350 = skin_7(J.O(L6, 2759174d, 4d));
iron_351 = skin_7(J.O(L7, 4d));
Val rivets_352(Val s_360, double n_361, double R_362, double y_363, double z_364, double c_365) { { double k_366 = 0d;
for (; (k_366 < n_361); k_366++) { { double a_367 = ((k_366 / n_361) * TAU_5);
_ = J.M(s_360, N.add, ref S[252], egg_8(0.07d, 0.07d, 0.05d, Val.Null, 8d, default(Val)), c_365, J.A((Lib.Sin(a_367) * R_362), (y_363 + (Lib.Cos(a_367) * R_362)), z_364));
} } }
return default(Val);
}
Val legs_353 = J.M(J.A((-1d), 1d), N.map, ref S[253], J.F1((_54, e_368) => { Val h_369 = grp_19(g_346, J.A((J.N(e_368) * 0.95d), 3d, 0d));
Val s_370 = J.New((Val)Sculpt_13);
_ = J.M(s_370, N.add, ref S[254], egg_8(0.5d, 0.45d, 0.5d, default(Val), default(Val), default(Val)), I_349, J.A(0d, (-0.1d), 0d));
_ = J.M(s_370, N.add, ref S[255], tube_10(J.A(J.A(0d, (-0.2d), 0d), J.A(0d, (-1.3d), 0.05d)), J.A(0.34d, 0.3d), 14d, 0d, default(Val)), I_349);
_ = J.M(s_370, N.add, ref S[256], egg_8(0.44d, 0.42d, 0.46d, default(Val), default(Val), default(Val)), B_347, J.A(0d, (-1.4d), 0.1d));
_ = J.M(s_370, N.add, ref S[257], lathe_11(J.M(J.A(J.A(0.32d, (-1.6d)), J.A(0.55d, (-2.3d)), J.A(0.68d, (-2.75d)), J.A(0.7d, (-2.95d)), J.A(0.01d, (-2.97d))), N.reverse, ref S[258]), default(Val), 28d), B_347);
_ = J.M(s_370, N.add, ref S[259], egg_8(0.62d, 0.3d, 0.95d, J.F1((_55, v_371) => { _ = J.Set(v_371, N.y, ref S[261], Lib.Max(J.Yn(v_371, ref S[260]), (-0.12d)));
return default(Val);
}), 22d, 2.6d), D_348, J.A(0d, (-2.86d), 0.3d));
_ = J.M(s_370, N.mesh, ref S[262], iron_351, h_369);
return h_369;
}));
t_354 = J.New((Val)Sculpt_13);
_ = J.M(t_354, N.add, ref S[263], egg_8(1.65d, 1.5d, 1.15d, J.F2((_56, v_372, u_373) => { double k_374 = (1d + (J.Yn(u_373, ref S[264]) * 0.12d));
_ = J.Set(v_372, N.x, ref S[266], (J.Xn(v_372, ref S[265]) * k_374));
return default(Val);
}), 40d, 3.4d), B_347, J.A(0d, 4.5d, 0d));
{ Arr t24 = (kept16 ??= J.It(J.A(3.45d, 5.6d))); for (int it24 = 0; it24 < t24.n; it24++) { Val y_375 = t24.a[it24];
{ _ = J.M(t_354, N.add, ref S[267], egg_8(1.68d, 0.12d, 1.2d, Val.Null, 36d, 3d), D_348, J.A(0d, y_375, 0d));
} } }
_ = J.M(t_354, N.add, ref S[268], lathe_11(J.A(J.A(0.6d, 0d), J.A(0.75d, 0.12d), J.A(0.62d, 0.3d), J.A(0.5d, 0.32d)), default(Val), 28d), D_348, J.A(0d, 5.85d, 0d));
_ = J.M(t_354, N.pair, ref S[269], J.F1((_57, e_376) => { _ = J.M(t_354, N.add, ref S[270], egg_8(0.72d, 0.62d, 0.72d, J.F1((_58, v_377) => { _ = J.Set(v_377, N.y, ref S[272], Lib.Max(J.Yn(v_377, ref S[271]), (-0.2d)));
return default(Val);
}), default(Val), default(Val)), B_347, J.A((J.N(e_376) * 1.85d), 5.35d, 0d), J.A(0d, 0d, (J.N(e_376) * (-0.35d))));
_ = J.M(t_354, N.add, ref S[273], tube_10(J.A(J.A((J.N(e_376) * 0.95d), 5.9d, 0.75d), J.A((J.N(e_376) * 1.25d), 4.6d, 1.12d), J.A((J.N(e_376) * 0.95d), 3.35d, 0.95d)), J.A(0.07d, 0.09d, 0.07d), 8d, 0d, default(Val)), D_348);
return default(Val);
}));
_ = J.M(t_354, N.add, ref S[274], lathe_11(J.A(J.A(0.86d, (-0.06d)), J.A(1d, 0.02d), J.A(1d, 0.12d), J.A(0.84d, 0.16d)), default(Val), 28d), D_348, J.A(0d, 4.4d, 1.02d), J.A((Math.PI / 2d), 0d, 0d));
_ = rivets_352(t_354, 10d, 0.93d, 4.4d, 1.2d, 15782026d);
_ = J.M(t_354, N.add, ref S[275], egg_8(0.82d, 0.8d, 0.82d, J.F1((_59, v_378) => { _ = J.Set(v_378, N.y, ref S[277], Lib.Max(J.Yn(v_378, ref S[276]), (-0.45d)));
return default(Val);
}), default(Val), default(Val)), B_347, J.A(0d, 6.62d, 0.05d));
_ = J.M(t_354, N.add, ref S[278], egg_8(0.88d, 0.12d, 0.9d, default(Val), default(Val), default(Val)), D_348, J.A(0d, 6.25d, 0.05d));
_ = J.M(t_354, N.add, ref S[279], blade_12((Val)(1.5d), 0.5d, 0d, 0.3d), 12077114d, J.A(0d, 7.05d, 0.75d), J.A((-1.45d), 0d, 0d), J.A(0.4d, 1d, 1d));
_ = J.M(t_354, N.add, ref S[280], egg_8(0.09d, 0.42d, 0.85d, default(Val), default(Val), default(Val)), 12077114d, J.A(0d, 7.3d, (-0.05d)));
_ = J.M(t_354, N.add, ref S[281], lathe_11(J.A(J.A(0.36d, (-0.06d)), J.A(0.46d, 0.02d), J.A(0.44d, 0.14d), J.A(0.32d, 0.14d)), default(Val), 28d), D_348, J.A(0d, 6.62d, 0.78d), J.A((Math.PI / 2d), 0d, 0d));
{ double k_379 = (-2d);
for (; (k_379 <= 2d); k_379++) { { _ = J.M(t_354, N.add, ref S[282], egg_8(0.05d, 0.16d, 0.05d, Val.Null, 8d, default(Val)), D_348, J.A((k_379 * 0.14d), 6.08d, (0.86d - (Math.Abs(k_379) * 0.04d))));
} } }
Val torso_355 = J.M(t_354, N.mesh, ref S[283], brass_350, g_346);
Val eye_356 = glowEye_20(g_346, g_346, egg_8(0.3d, 0.3d, 0.16d, default(Val), default(Val), default(Val)), 10152191d, J.A(0d, 6.62d, 0.86d), 0d);
a_357 = J.New((Val)Sculpt_13);
_ = J.M(a_357, N.pair, ref S[284], J.F1((_60, e_380) => { _ = J.M(a_357, N.add, ref S[285], tube_10(J.A(J.A((J.N(e_380) * 1.95d), 5.2d, 0d), J.A((J.N(e_380) * 2.2d), 4.3d, 0d), J.A((J.N(e_380) * 2.1d), 3.5d, 0.3d)), J.A(0.3d, 0.26d, 0.28d), 12d, 0d, default(Val)), I_349);
_ = J.M(a_357, N.add, ref S[286], egg_8(0.36d, 0.34d, 0.36d, default(Val), default(Val), default(Val)), B_347, J.A((J.N(e_380) * 2.2d), 4.25d, 0d));
_ = J.M(a_357, N.add, ref S[287], lathe_11(J.A(J.A(0.36d, (-0.5d)), J.A(0.46d, 0d), J.A(0.34d, 0.5d)), default(Val), 28d), B_347, J.A((J.N(e_380) * 2.12d), 3.4d, 0.28d), J.A((-0.3d), 0d, 0d));
_ = J.M(a_357, N.add, ref S[288], egg_8(0.44d, 0.42d, 0.46d, Val.Null, 20d, 2.8d), D_348, J.A((J.N(e_380) * 2.08d), 2.72d, 0.5d));
{ double k_381 = 0d;
for (; (k_381 < 3d); k_381++) { { _ = J.M(a_357, N.add, ref S[289], egg_8(0.12d, 0.26d, 0.16d, default(Val), default(Val), default(Val)), D_348, J.A(((J.N(e_380) * 2.08d) + ((k_381 - 1d) * 0.26d)), 2.4d, 0.66d));
} } }
return default(Val);
}));
_ = J.M(a_357, N.add, ref S[290], egg_8(1d, 0.45d, 0.8d, default(Val), default(Val), default(Val)), I_349, J.A(0d, 3d, 0d));
_ = J.M(a_357, N.mesh, ref S[291], iron_351, g_346);
Val d_358 = J.New((Val)Sculpt_13);
_ = J.M(d_358, N.add, ref S[292], egg_8(0.84d, 0.84d, 0.14d, default(Val), default(Val), default(Val)), I_349, J.A(0d, 0d, 0d));
{ Arr t25 = (kept17 ??= J.It(J.A((-0.35d), 0d, 0.35d))); for (int it25 = 0; it25 < t25.n; it25++) { Val q_382 = t25.a[it25];
{ _ = J.M(d_358, N.add, ref S[293], egg_8((0.55d - (Math.Abs(J.N(q_382)) * 0.4d)), 0.06d, 0.07d, Val.Null, 12d, default(Val)), 3025974d, J.A(0d, q_382, 0.14d));
} } }
_ = rivets_352(d_358, 8d, 0.66d, 0d, 0.09d, 9078932d);
Val door_359 = J.M(d_358, N.mesh, ref S[294], iron_351, g_346, J.A(0d, 4.4d, 1.12d));
return J.O(L8, legs_353, torso_355, eye_356, door_359, brass_350);
}), J.F2((self61, g_383, mat_384) => { Val s_385 = default(Val);
Val D_386 = default(Val);
s_385 = J.New((Val)Sculpt_13);
D_386 = mix_14(9079472d, 16777215d);
_ = J.M(s_385, N.add, ref S[295], lathe_11(J.A(J.A(0.25d, (-0.6d)), J.A(0.75d, 0.4d), J.A(1.05d, 1.6d), J.A(1.15d, 2.8d), J.A(1.35d, 3.9d), J.A(1.2d, 4.5d), J.A(0.6d, 4.95d), J.A(0.3d, 5d)), J.F3((_62, v_390, a_391, k_392) => { double f_393 = (1d - J.N(k_392));
_ = J.M(v_390, N.multiplyScalar, ref S[296], 1d);
double w_394 = ((1d + ((f_393 * 0.24d) * Lib.Sin((J.N(a_391) * 7d)))) + ((f_393 * 0.1d) * Lib.Sin(((J.N(a_391) * 13d) + 1d))));
_ = J.Set(v_390, N.x, ref S[298], (J.Xn(v_390, ref S[297]) * w_394));
_ = J.Set(v_390, N.z, ref S[300], (J.Zn(v_390, ref S[299]) * (w_394 * 0.9d)));
_ = J.Set(v_390, N.z, ref S[302], (J.Zn(v_390, ref S[301]) - ((f_393 * f_393) * 0.8d)));
_ = J.Set(v_390, N.y, ref S[304], (J.Yn(v_390, ref S[303]) + (Math.Pow(f_393, 3d) * ((Lib.Sin((J.N(a_391) * 5d)) * 0.8d) + (Lib.Sin(((J.N(a_391) * 9d) + 2d)) * 0.45d)))));
return default(Val);
}), 56d), J.F1((_63, v_395) => J.C(D_386, (J.Yn(v_395, ref S[305]) / 5d))));
_ = J.M(s_385, N.pair, ref S[306], J.F1((_64, e_396) => { _ = J.M(s_385, N.add, ref S[307], tube_10(J.A(J.A((J.N(e_396) * 0.95d), 4.25d, 0d), J.A((J.N(e_396) * 1.75d), 3.5d, 0.4d), J.A((J.N(e_396) * 2d), 2.7d, 1.2d)), J.A(0.36d, 0.42d, 0.62d), 14d, 0d, default(Val)), J.F1((_65, v_397) => J.C(D_386, (J.Yn(v_397, ref S[308]) / 5d))));
{ double k_398 = 0d;
for (; (k_398 < 4d); k_398++) { { _ = J.M(s_385, N.add, ref S[309], tube_10(J.A(J.A(0d, 0d, 0d), J.A((J.N(e_396) * 0.05d), (-0.3d), 0.3d), J.A(0d, (-0.75d), 0.42d)), J.A(0.075d, 0.06d, 0.01d), 7d, 0d, default(Val)), 14673151d, J.A(((J.N(e_396) * 2d) + ((k_398 - 1.5d) * 0.2d)), 2.75d, 1.35d));
} } }
{ double k_399 = 0d;
for (; (k_399 < 5d); k_399++) { { _ = J.M(s_385, N.add, ref S[310], blade_12((Val)((1.1d - ((k_399 % 2d) * 0.4d))), 0.34d, 0.25d, 0.35d), 11053260d, J.A((J.N(e_396) * (1.8d + ((k_399 % 3d) * 0.14d))), 2.75d, (0.75d + (k_399 * 0.1d))), J.A(Math.PI, k_399, 0d));
} } }
return default(Val);
}));
Val body_387 = J.M(s_385, N.mesh, ref S[311], mat_384, g_383);
Val h_388 = J.New((Val)Sculpt_13);
_ = J.M(h_388, N.add, ref S[312], egg_8(0.98d, 1.05d, 1d, J.F2((_66, v_400, u_401) => { if ((J.Zn(u_401, ref S[314]) > 0.25d)) { double k_402 = Lib.Hypot(J.Xn(u_401, ref S[315]), ((J.Yn(u_401, ref S[316]) * 0.85d) + 0.12d));
if ((k_402 < 0.72d)) { _ = J.Set(v_400, N.z, ref S[318], (J.Zn(v_400, ref S[317]) - ((0.72d - k_402) * 1.5d)));
}
}
if ((J.Yn(u_401, ref S[320]) > 0.4d)) { _ = J.Set(v_400, N.z, ref S[323], (J.Zn(v_400, ref S[321]) - ((J.Yn(u_401, ref S[322]) - 0.4d) * 1.5d)));
_ = J.Set(v_400, N.y, ref S[326], (J.Yn(v_400, ref S[324]) + ((J.Yn(u_401, ref S[325]) - 0.4d) * 0.45d)));
}
return default(Val);
}), 40d, default(Val)), J.F1((_67, v_403) => ((((J.Zn(v_403, ref S[328]) > 0d) && (J.Zn(v_403, ref S[330]) < 0.62d)) && (Lib.Hypot(J.Xn(v_403, ref S[333]), ((J.Yn(v_403, ref S[334]) * 0.85d) + 0.12d)) < 0.68d)) ? C_4((Val)(2368572d)) : C_4((Val)(15790335d)))));
Val headM_389 = J.M(h_388, N.mesh, ref S[335], mat_384, g_383, J.A(0d, 5.35d, 0.1d));
_ = J.Set(body_387, N.castShadow, ref S[337], J.Set(headM_389, N.castShadow, ref S[336], false));
return J.O(L9, body_387, headM_389, J.M(J.A((-1d), 1d), N.map, ref S[338], J.F1((_68, e_404) => glowEye_20(g_383, g_383, lidded_21(0.19d, e_404, 0.35d, 0.5d), 14214399d, J.A((J.N(e_404) * 0.3d), 5.33d, 0.72d), 0d))));
}), J.F2((self69, b_405, hide_406) => { Val h_412 = default(Val);
Val s_407 = J.New((Val)Sculpt_13);
Val back_408 = mix_14(16045728d, 16777215d);
double A_409 = 15255690d;
Val pts_410 = J.A(J.A(0d, (-2d), 0d), J.A(0d, 0.4d, (-0.2d)), J.A(0d, 2.4d, (-1d)), J.A(0d, 4.4d, (-1.6d)), J.A(0d, 6.1d, (-1.3d)), J.A(0d, 6.75d, (-0.2d)));
_ = J.M(s_407, N.add, ref S[339], tube_10(pts_410, J.A(1.5d, 1.45d, 1.3d, 1.15d, 1d, 0.95d), 26d, 90d, J.F1((_70, t_413) => (Val)((1d + (0.07d * Math.Pow(Math.Abs(Lib.Sin((J.N(t_413) * 34d))), 0.5d)))))), J.F1((_71, v_414) => ((J.Zn(v_414, ref S[344]) > (((-0.75d) - (Lib.Max(0d, (J.Yn(v_414, ref S[345]) - 5d)) * (-0.9d))) + ((J.Yn(v_414, ref S[347]) < 1d) ? 1.2d : 0d))) ? C_4((Val)(16773328d)) : C_4((Val)(13146722d)))));
{ double k_415 = 0d;
for (; (k_415 < 9d); k_415++) { { double t_416 = (0.12d + (k_415 * 0.095d));
Val c_417 = J.M((Val)new Three.CatmullRomCurve3(J.M(pts_410, N.map, ref S[348], J.F1((_72, q_418) => J.CSN(V_3_v, default(Val), J.A0().AddAll(q_418))))), N.getPoint, ref S[349], t_416);
_ = J.M(s_407, N.add, ref S[350], egg_8((0.75d - (k_415 * 0.045d)), 0.34d, 0.6d, J.F2((_73, v_419, u_420) => { if ((J.Zn(u_420, ref S[352]) < 0d)) { _ = J.Set(v_419, N.y, ref S[356], (J.Yn(v_419, ref S[353]) + ((J.Zn(u_420, ref S[354]) * J.Zn(u_420, ref S[355])) * 0.35d)));
}
return default(Val);
}), default(Val), default(Val)), 9067060d, J.A(J.X(c_417, ref S[357]), (J.Yn(c_417, ref S[358]) + 0.1d), ((J.Zn(c_417, ref S[359]) - 1.12d) + (k_415 * 0.045d))), J.A(0.5d, 0d, 0d));
} } }
_ = J.M(s_407, N.mesh, ref S[360], hide_406, b_405);
Val head_411 = grp_19(b_405, J.A(0d, 6.75d, (-0.1d)));
h_412 = J.New((Val)Sculpt_13);
_ = J.M(h_412, N.add, ref S[361], egg_8(1.05d, 0.95d, 0.9d, default(Val), default(Val), default(Val)), 12092750d, J.A(0d, 0d, 0.15d));
{ double k_421 = 0d;
for (; (k_421 < 4d); k_421++) { { double a_422 = ((Math.PI / 4d) + ((k_421 * Math.PI) / 2d));
double sx_423 = Lib.Sin(a_422);
double cy_424 = Lib.Cos(a_422);
Val pt_425 = J.New((Val)Sculpt_13);
_ = J.M(pt_425, N.add, ref S[362], egg_8(0.5d, 0.17d, 0.85d, J.F2((_74, v_427, u_428) => { _ = J.Set(v_427, N.x, ref S[365], (J.Xn(v_427, ref S[363]) * (1d - (Lib.Max(0d, J.Zn(u_428, ref S[364])) * 0.55d))));
_ = J.Set(v_427, N.y, ref S[371], (J.Yn(v_427, ref S[366]) + ((J.Zn(u_428, ref S[367]) * J.Zn(u_428, ref S[368])) * ((J.Zn(u_428, ref S[370]) > 0d) ? (-0.18d) : 0d))));
return default(Val);
}), default(Val), default(Val)), J.F1((_75, v_429) => ((J.Yn(v_429, ref S[373]) < (-0.02d)) ? C_4((Val)(13656154d)) : C_4((Val)(13144666d)))), J.A(0d, 0.52d, 1.15d), J.A((-0.42d), 0d, 0d));
{ double j_430 = 0d;
for (; (j_430 < 4d); j_430++) { { { Arr t26 = (kept18 ??= J.It(J.A((-1d), 1d))); for (int it26 = 0; it26 < t26.n; it26++) { Val e_431 = t26.a[it26];
{ _ = J.M(pt_425, N.add, ref S[374], tube_10(J.A(J.A(0d, 0d, 0d), J.A(0d, (-0.2d), 0.02d)), J.A(0.07d, 0.01d), 6d, 0d, default(Val)), 16774364d, J.A((J.N(e_431) * (0.36d - (j_430 * 0.07d))), (0.42d + (j_430 * 0.09d)), (0.85d + (j_430 * 0.28d))));
} } }
} } }
_ = J.M(h_412, N.put, ref S[375], J.M(pt_425, N.geo, ref S[376]), 16777215d, J.M((Val)new Three.Matrix4(), N.makeRotationZ, ref S[377], (-a_422)));
double n_426 = J.Len(J.Get(pt_425, N.col, ref S[378]));
{ double i_432 = 0d;
for (; (i_432 < n_426); i_432++) { { _ = J.SetK(J.Get(h_412, N.col, ref S[382]), ((J.Len(J.Get(h_412, N.col, ref S[380])) - n_426) + i_432), J.At(J.Get(pt_425, N.col, ref S[381]), i_432));
} } }
} } }
_ = J.M(h_412, N.add, ref S[383], egg_8(0.55d, 0.55d, 0.2d, default(Val), default(Val), default(Val)), 4856348d, J.A(0d, 0d, 0.92d));
_ = J.M(h_412, N.pair, ref S[384], J.F1((_76, e_433) => { { double k_434 = 0d;
for (; (k_434 < 2d); k_434++) { { _ = J.M(h_412, N.add, ref S[385], tube_10(J.A(J.A((J.N(e_433) * 0.6d), (0.6d - (k_434 * 0.25d)), (-0.2d)), J.A((J.N(e_433) * 1.05d), (1.05d - (k_434 * 0.4d)), (-0.7d)), J.A((J.N(e_433) * 1.2d), (1.2d - (k_434 * 0.6d)), (-1.4d))), J.A(0.16d, 0.1d, 0.01d), 8d, 0d, default(Val)), 8014380d);
} } }
return default(Val);
}));
_ = J.M(h_412, N.mesh, ref S[386], hide_406, head_411);
{ Arr t28 = (kept19 ??= J.It(J.A((-1d), 1d))); for (int it28 = 0; it28 < t28.n; it28++) { Val e_435 = t28.a[it28];
{ _ = glowEye_20(b_405, head_411, lidded_21(0.2d, e_435, 0.35d, 0.4d), 16742954d, J.A((J.N(e_435) * 0.72d), 0.62d, 0.72d), (J.N(e_435) * 0.7d));
} } }
return J.O(L10, head_411);
}), J.F2((self77, g_436, body_437) => { Val s_438 = default(Val);
double N_439 = default(double);
double D_440 = default(double);
double P_441 = default(double);
Val belly_442 = default(Val);
s_438 = J.New((Val)Sculpt_13);
N_439 = 9084624d;
D_440 = 5925530d;
P_441 = 16777215d;
belly_442 = mix_14(P_441, N_439);
Val pale_443 = body_437;
_ = J.M(s_438, N.add, ref S[387], egg_8(0.85d, 0.82d, 1.6d, J.F2((_78, v_445, u_446) => { if ((J.Zn(u_446, ref S[389]) < 0d)) { _ = J.Set(v_445, N.x, ref S[392], (J.Xn(v_445, ref S[390]) * (1d + (J.Zn(u_446, ref S[391]) * 0.4d))));
_ = J.Set(v_445, N.y, ref S[395], (J.Yn(v_445, ref S[393]) * (1d + (J.Zn(u_446, ref S[394]) * 0.35d))));
}
return default(Val);
}), default(Val), default(Val)), J.F1((_79, v_447) => J.C(belly_442, ((J.Yn(v_447, ref S[396]) * 1.6d) + 1d))));
_ = J.MN(s_438, N.shag, ref S[397], J.L(J.A(0d, 0.02d, 0.1d), J.A(0.86d, 0.8d, 1.45d), 190d, 0.42d, 0.14d, J.F1((_80, u_448) => J.C(belly_442, ((J.Yn(u_448, ref S[398]) * 1.4d) + 1d))), 0.8d));
_ = J.M(s_438, N.add, ref S[399], tube_10(J.A(J.A(0d, 0.2d, 1d), J.A(0d, 0.55d, 1.5d), J.A(0d, 0.75d, 1.85d)), J.A(0.6d, 0.55d, 0.5d), 16d, 0d, default(Val)), N_439);
_ = J.M(s_438, N.add, ref S[400], egg_8(0.54d, 0.5d, 0.56d, default(Val), default(Val), default(Val)), N_439, J.A(0d, 0.8d, 1.85d));
_ = J.M(s_438, N.add, ref S[401], egg_8(0.4d, 0.3d, 0.3d, default(Val), default(Val), default(Val)), P_441, J.A(0d, 0.62d, 2.08d));
_ = J.M(s_438, N.add, ref S[402], tube_10(J.A(J.A(0d, 0.72d, 2.25d), J.A(0d, 0.72d, 2.62d), J.A(0d, 0.42d, 2.84d)), J.A(0.21d, 0.17d, 0.015d), 12d, 0d, default(Val)), 15775804d);
_ = J.M(s_438, N.pair, ref S[403], J.F1((_81, e_449) => { _ = J.M(s_438, N.add, ref S[404], egg_8(0.12d, 0.05d, 0.3d, default(Val), default(Val), default(Val)), D_440, J.A((J.N(e_449) * 0.3d), 1.02d, 2.12d), J.A(0.35d, (J.N(e_449) * 0.35d), (J.N(e_449) * (-0.35d))));
{ double k_450 = 0d;
for (; (k_450 < 3d); k_450++) { { _ = J.M(s_438, N.add, ref S[405], blade_12((Val)((0.95d - (k_450 * 0.15d))), 0.2d, (-0.25d), 0.35d), (J.T(k_450) ? N_439 : 16769162d), J.A((J.N(e_449) * (0.12d + (k_450 * 0.1d))), 1.15d, (1.75d - (k_450 * 0.1d))), J.A(((-1.15d) - (k_450 * 0.18d)), 0d, ((-J.N(e_449)) * 0.3d)));
} } }
_ = J.M(s_438, N.add, ref S[406], tube_10(J.A(J.A((J.N(e_449) * 0.35d), (-0.6d), 0.1d), J.A((J.N(e_449) * 0.38d), (-0.95d), 0.15d)), J.A(0.2d, 0.1d), 10d, 0d, default(Val)), D_440);
{ double k_451 = (-1d);
for (; (k_451 <= 1d); k_451++) { { _ = J.M(s_438, N.add, ref S[407], tube_10(J.A(J.A((J.N(e_449) * 0.38d), (-0.95d), 0.15d), J.A(((J.N(e_449) * 0.38d) + (k_451 * 0.14d)), (-1.05d), 0.42d), J.A(((J.N(e_449) * 0.38d) + (k_451 * 0.17d)), (-1.22d), 0.5d)), J.A(0.07d, 0.06d, 0.01d), 7d, 0d, default(Val)), 14723136d);
} } }
return default(Val);
}));
{ double k_452 = (-3d);
for (; (k_452 <= 3d); k_452++) { { _ = J.M(s_438, N.add, ref S[408], blade_12((Val)((1.7d - (Math.Abs(k_452) * 0.12d))), 0.42d, 0.06d, 0.35d), J.F1((_82, v_453) => ((J.Yn(v_453, ref S[410]) > 1.15d) ? C_4((Val)(P_441)) : C_4((Val)(D_440)))), J.A((k_452 * 0.1d), (0.1d + (Math.Abs(k_452) * (-0.02d))), (-1.2d)), J.A((((-Math.PI) / 2d) - 0.08d), 0d, (k_452 * 0.17d)));
} } }
_ = J.M(s_438, N.mesh, ref S[411], body_437, g_436);
Val wings_444 = J.M(J.A((-1d), 1d), N.map, ref S[412], J.F1((_83, e_454) => { Val w_455 = grp_19(g_436, J.A((J.N(e_454) * 0.7d), 0.3d, 0.2d));
Val q_456 = J.New((Val)Sculpt_13);
_ = J.Set(w_455, N.sd, ref S[413], e_454);
_ = J.M(q_456, N.add, ref S[414], tube_10(J.A(J.A(0d, 0d, 0.2d), J.A((J.N(e_454) * 1.3d), 0.12d, 0.5d), J.A((J.N(e_454) * 2.7d), 0.08d, 0.25d)), J.A(0.34d, 0.24d, 0.13d), 12d, 0d, default(Val)), N_439);
{ double k_457 = 0d;
for (; (k_457 < 13d); k_457++) { { double L_461 = default(double);
double t_458 = (k_457 / 12d);
double x_459 = (0.15d + (t_458 * 2.7d));
double a_460 = (0.1d + ((t_458 * t_458) * 1.25d));
L_461 = ((1.5d + (t_458 * 0.95d)) - ((t_458 > 0.9d) ? 0.25d : 0d));
_ = J.M(q_456, N.add, ref S[415], blade_12((Val)(L_461), 0.46d, 0.05d, 0.35d), J.F1((_84, v_462) => ((J.Yn(v_462, ref S[417]) > (L_461 * 0.72d)) ? C_4((Val)(P_441)) : C_4((Val)(D_440)))), J.A((J.N(e_454) * x_459), (0.02d + ((k_457 % 2d) * 0.02d)), (0.35d - (t_458 * 0.15d))), J.A(((-Math.PI) / 2d), 0d, ((-J.N(e_454)) * a_460)));
if ((k_457 < 11d)) { _ = J.M(q_456, N.add, ref S[418], blade_12((Val)((L_461 * 0.52d)), 0.42d, 0.1d, 0.35d), N_439, J.A((J.N(e_454) * x_459), 0.12d, (0.42d - (t_458 * 0.12d))), J.A((((-Math.PI) / 2d) + 0.06d), 0d, (((-J.N(e_454)) * a_460) * 0.9d)));
}
if ((k_457 < 10d)) { _ = J.M(q_456, N.add, ref S[419], blade_12((Val)((L_461 * 0.28d)), 0.36d, 0.12d, 0.35d), 12110058d, J.A((J.N(e_454) * x_459), 0.2d, (0.46d - (t_458 * 0.1d))), J.A((((-Math.PI) / 2d) + 0.1d), 0d, (((-J.N(e_454)) * a_460) * 0.8d)));
}
} } }
_ = J.M(q_456, N.mesh, ref S[420], body_437, w_455);
return w_455;
}));
{ Arr t29 = (kept20 ??= J.It(J.A((-1d), 1d))); for (int it29 = 0; it29 < t29.n; it29++) { Val e_463 = t29.a[it29];
{ _ = glowEye_20(g_436, g_436, lidded_21(0.13d, e_463, 0.3d, 0.5d), 14217471d, J.A((J.N(e_463) * 0.36d), 0.92d, 2.2d), (J.N(e_463) * 0.7d));
} } }
return J.O(L11, wings_444);
}), J.F3((self85, par_464, mat_465, k_466) => { Val s_468 = default(Val);
Val P_469 = default(Val);
double G_470 = default(double);
Val wide_471 = default(Val);
Val tall_472 = default(Val);
Val g_467 = grp_19(par_464, default(Val));
s_468 = J.New((Val)Sculpt_13);
P_469 = mix_14(12111044d, 16777215d);
G_470 = 14200928d;
wide_471 = J.GetK(J.A(1d, 0.84d, 1.14d), k_466);
tall_472 = J.GetK(J.A(1.08d, 1.3d, 0.95d), k_466);
_ = J.M(s_468, N.add, ref S[421], egg_8((0.82d * J.N(wide_471)), (1d * J.N(tall_472)), 0.55d, J.F2((_86, v_475, u_476) => { if ((J.Zn(u_476, ref S[423]) < (-0.1d))) { _ = J.Set(v_475, N.z, ref S[424], (-0.05d));
}
if ((J.Yn(u_476, ref S[426]) < 0d)) { _ = J.Set(v_475, N.x, ref S[429], (J.Xn(v_475, ref S[427]) * (1d + (J.Yn(u_476, ref S[428]) * 0.28d))));
}
double n_477 = (Math.Exp((-Math.Pow((J.Xn(u_476, ref S[430]) * 6d), 2d))) * Math.Exp((-Math.Pow(((J.Yn(u_476, ref S[431]) - 0.05d) * 3.2d), 2d))));
_ = J.Set(v_475, N.z, ref S[434], (J.Zn(v_475, ref S[432]) + ((Lib.Max(0d, J.Zn(u_476, ref S[433])) * n_477) * 0.24d)));
{ Arr t30 = (kept21 ??= J.It(J.A((-1d), 1d))); for (int it30 = 0; it30 < t30.n; it30++) { Val e_478 = t30.a[it30];
{ double d_479 = Lib.Hypot(((J.Xn(u_476, ref S[435]) - (J.N(e_478) * 0.4d)) * 3.6d), ((J.Yn(u_476, ref S[436]) - 0.2d) * 5d));
if (((d_479 < 1d) && (J.Zn(u_476, ref S[438]) > 0d))) { _ = J.Set(v_475, N.z, ref S[440], (J.Zn(v_475, ref S[439]) - ((1d - d_479) * 0.22d)));
}
} } }
return default(Val);
}), 40d, default(Val)), J.F1((_87, v_480) => J.C(P_469, ((J.Yn(v_480, ref S[441]) * 0.5d) + 0.7d))));
_ = J.M(s_468, N.pair, ref S[442], J.F1((_88, e_481) => { _ = J.M(s_468, N.add, ref S[443], egg_8(0.2d, (0.1d + (J.Eq(k_466, (Val)(1d)) ? 0.05d : 0d)), 0.07d, J.F1((_89, v_482) => { _ = J.Set(v_482, N.y, ref S[447], (J.Yn(v_482, ref S[444]) + ((J.Xn(v_482, ref S[445]) * J.Xn(v_482, ref S[446])) * (-2.2d))));
return default(Val);
}), default(Val), default(Val)), 792084d, J.A(((J.N(e_481) * 0.33d) * J.N(wide_471)), (0.2d * J.N(tall_472)), 0.46d), J.A(0d, (J.N(e_481) * 0.3d), 0d));
_ = J.M(s_468, N.add, ref S[448], tube_10(J.A(J.A((J.N(e_481) * 0.12d), (0.42d * J.N(tall_472)), 0.52d), J.A(((J.N(e_481) * 0.36d) * J.N(wide_471)), (0.52d * J.N(tall_472)), 0.46d), J.A(((J.N(e_481) * 0.6d) * J.N(wide_471)), (0.36d * J.N(tall_472)), 0.3d)), J.A(0.035d, 0.06d, 0.02d), 8d, 0d, default(Val)), G_470);
_ = J.M(s_468, N.add, ref S[449], tube_10(J.A(J.A(((J.N(e_481) * 0.34d) * J.N(wide_471)), 0.02d, 0.48d), J.A(((J.N(e_481) * 0.33d) * J.N(wide_471)), (-0.28d), 0.46d)), J.A(0.045d, 0.012d), 7d, 0d, default(Val)), G_470);
return default(Val);
}));
Val mw_473 = J.GetK(J.A(0.2d, 0.14d, 0.27d), k_466);
Val mh_474 = J.GetK(J.A(0.22d, 0.3d, 0.15d), k_466);
_ = J.M(s_468, N.add, ref S[450], egg_8(J.N(J.Add(mw_473, (Val)(0.06d))), J.N(J.Add(mh_474, (Val)(0.06d))), 0.08d, default(Val), default(Val), default(Val)), G_470, J.A(0d, ((-0.46d) * J.N(tall_472)), 0.41d));
_ = J.M(s_468, N.add, ref S[451], egg_8(J.N(mw_473), J.N(mh_474), 0.1d, default(Val), default(Val), default(Val)), 792084d, J.A(0d, ((-0.46d) * J.N(tall_472)), 0.42d));
_ = J.M(s_468, N.add, ref S[452], egg_8(0.1d, 0.13d, 0.06d, default(Val), default(Val), default(Val)), G_470, J.A(0d, (0.66d * J.N(tall_472)), 0.42d));
_ = J.M(s_468, N.add, ref S[453], egg_8(0.055d, 0.075d, 0.05d, default(Val), default(Val), default(Val)), 10154200d, J.A(0d, (0.66d * J.N(tall_472)), 0.46d));
_ = J.M(s_468, N.add, ref S[454], tube_10(J.M((Val)J.A0().AddAll(Lib.Array(13d)), N.map, ref S[455], J.F2((_90, __483, i_484) => { double a_485 = ((-2.1d) + ((J.N(i_484) / 12d) * 4.2d));
return J.A(((Lib.Sin(a_485) * 0.86d) * J.N(wide_471)), ((Lib.Cos(a_485) * 1.02d) * J.N(tall_472)), 0d);
})), J.A(0.05d, 0.1d, 0.12d, 0.1d, 0.05d), 10d, 40d, default(Val)), G_470);
{ double i_486 = 0d;
for (; (i_486 < 9d); i_486++) { { double a_487 = ((-1.5d) + (i_486 * 0.375d));
_ = J.M(s_468, N.add, ref S[456], blade_12((Val)((0.55d + ((i_486 == 4d) ? 0.35d : ((i_486 % 2d) * 0.16d)))), 0.24d, (-0.25d), 0.35d), (J.T((i_486 % 2d)) ? 8046776d : 15267054d), J.A(((Lib.Sin(a_487) * 0.82d) * J.N(wide_471)), ((Lib.Cos(a_487) * 0.98d) * J.N(tall_472)), (-0.06d)), J.A(0d, 0d, (-a_487)));
} } }
{ double i_488 = 0d;
for (; (i_488 < 9d); i_488++) { { double x_489 = (((i_488 - 4d) * 0.17d) * J.N(wide_471));
_ = J.M(s_468, N.add, ref S[457], blade_12((Val)(((1.9d - (Math.Abs((i_488 - 4d)) * 0.13d)) + ((i_488 % 2d) * 0.3d))), 0.3d, (-0.35d), 0.35d), (J.T((i_488 % 2d)) ? 9097408d : 13625568d), J.A(x_489, (-0.3d), ((-0.12d) - ((i_488 % 2d) * 0.06d))), J.A(Math.PI, 0d, (x_489 * 0.25d)));
} } }
_ = J.M(s_468, N.mesh, ref S[458], mat_465, g_467);
return g_467;
}), J.F3((self91, g_490, stalkM_491, capM_492) => { Val s_493 = default(Val);
Val T_494 = default(Val);
double D_495 = default(double);
Val R_498 = default(Val);
s_493 = J.New((Val)Sculpt_13);
T_494 = mix_14(14206112d, 16774368d);
D_495 = 11045480d;
_ = J.M(s_493, N.add, ref S[459], lathe_11(J.A(J.A(0.9d, 0.02d), J.A(1.5d, 0.05d), J.A(1.55d, 0.4d), J.A(1.2d, 1.1d), J.A(1.02d, 2d), J.A(1.08d, 2.8d), J.A(1.05d, 3.3d), J.A(0.7d, 3.85d), J.A(0.02d, 4d)), J.F3((_92, v_500, a_501, k_502) => { double w_503 = (1d + ((0.03d * Lib.Sin((J.N(a_501) * 9d))) * (1d - J.N(k_502))));
_ = J.Set(v_500, N.x, ref S[461], (J.Xn(v_500, ref S[460]) * w_503));
_ = J.Set(v_500, N.z, ref S[463], (J.Zn(v_500, ref S[462]) * w_503));
return default(Val);
}), 36d), J.F1((_93, v_504) => J.C(T_494, (J.Yn(v_504, ref S[464]) / 3d))));
_ = J.M(s_493, N.add, ref S[465], lathe_11(J.A(J.A(1d, 0.25d), J.A(1.35d, 0.08d), J.A(1.62d, (-0.28d)), J.A(1.5d, (-0.22d)), J.A(1.05d, 0.1d)), J.F2((_94, v_505, a_506) => { _ = J.Set(v_505, N.y, ref S[469], (J.Yn(v_505, ref S[466]) + ((Lib.Sin((J.N(a_506) * 11d)) * 0.09d) * (Lib.Hypot(J.Xn(v_505, ref S[467]), J.Zn(v_505, ref S[468])) - 1d))));
return default(Val);
}), 60d), 16771272d, J.A(0d, 1.55d, 0d));
_ = J.M(s_493, N.pair, ref S[470], J.F1((_95, e_507) => { _ = J.M(s_493, N.add, ref S[471], tube_10(J.A(J.A((J.N(e_507) * 0.85d), 1.75d, 0.25d), J.A((J.N(e_507) * 1.45d), 1.35d, 0.5d), J.A((J.N(e_507) * 1.35d), 1d, 0.95d)), J.A(0.24d, 0.24d, 0.2d), 12d, 0d, default(Val)), J.M(J.C(T_494, 0.8d), N.getHex, ref S[472]));
_ = J.M(s_493, N.add, ref S[473], egg_8(0.3d, 0.27d, 0.3d, default(Val), default(Val), default(Val)), 16773336d, J.A((J.N(e_507) * 1.33d), 0.98d, 1d));
_ = J.M(s_493, N.add, ref S[474], egg_8(0.5d, 0.26d, 0.68d, default(Val), default(Val), default(Val)), D_495, J.A((J.N(e_507) * 0.62d), 0.18d, 0.95d));
_ = J.M(s_493, N.add, ref S[475], tube_10(J.A(J.A((J.N(e_507) * 0.12d), 2.42d, 1.02d), J.A((J.N(e_507) * 0.42d), 2.72d, 1d), J.A((J.N(e_507) * 0.78d), 2.68d, 0.78d)), J.A(0.07d, 0.1d, 0.03d), 8d, 0d, default(Val)), 8018498d);
_ = J.M(s_493, N.add, ref S[476], egg_8(0.24d, 0.13d, 0.08d, default(Val), default(Val), default(Val)), 15243904d, J.A((J.N(e_507) * 0.66d), 1.98d, 0.8d), J.A(0d, (J.N(e_507) * 0.6d), 0d));
return default(Val);
}));
_ = J.M(s_493, N.add, ref S[477], tube_10(J.A(J.A((-0.34d), 1.86d, 0.98d), J.A(0d, 1.98d, 1.05d), J.A(0.34d, 1.86d, 0.98d)), J.A(0.03d, 0.05d, 0.03d), 8d, 0d, default(Val)), 5913136d);
_ = J.M(s_493, N.add, ref S[478], egg_8(0.17d, 0.14d, 0.16d, default(Val), default(Val), default(Val)), 15781800d, J.A(0d, 2.2d, 1.06d));
Val stalk_496 = J.M(s_493, N.mesh, ref S[479], stalkM_491, g_490);
{ Arr t31 = (kept22 ??= J.It(J.A((-1d), 1d))); for (int it31 = 0; it31 < t31.n; it31++) { Val e_508 = t31.a[it31];
{ Val w_509 = glowEye_20(g_490, g_490, lidded_21(0.27d, e_508, 0.3d, 0.45d), 16774880d, J.A((J.N(e_508) * 0.42d), 2.4d, 0.93d), (J.N(e_508) * 0.3d));
Val pu_510 = glowEye_20(g_490, w_509, egg_8(0.1d, 0.13d, 0.05d, default(Val), default(Val), default(Val)), 2757664d, J.A(((-J.N(e_508)) * 0.04d), (-0.06d), 0.1d), 0d);
_ = J.Set(J.Get(pu_510, N.scale, ref S[481]), N.y, ref S[482], 0.9d);
} } }
Val c_497 = J.New((Val)Sculpt_13);
R_498 = mix_14(13118032d, 16738930d);
_ = J.M(c_497, N.add, ref S[483], lathe_11(J.A(J.A(0.35d, 0.02d), J.A(0.7d, (-0.06d)), J.A(0.95d, (-0.12d)), J.A(1.02d, (-0.02d)), J.A(0.98d, 0.2d), J.A(0.84d, 0.5d), J.A(0.58d, 0.8d), J.A(0.28d, 0.96d), J.A(0.01d, 1d)), J.F2((_96, v_511, a_512) => { if ((J.Yn(v_511, ref S[485]) < 0.1d)) { _ = J.Set(v_511, N.y, ref S[487], (J.Yn(v_511, ref S[486]) + (Lib.Sin((J.N(a_512) * 8d)) * 0.02d)));
}
return default(Val);
}), 44d), J.F1((_97, v_513) => (((J.Yn(v_513, ref S[489]) < (-0.03d)) && (Lib.Hypot(J.Xn(v_513, ref S[492]), J.Zn(v_513, ref S[493])) < 0.97d)) ? C_4((Val)(16770244d)) : J.C(R_498, J.Y(v_513, ref S[494])))));
{ double k_514 = 0d;
for (; (k_514 < 13d); k_514++) { { double a_515 = (k_514 * 2.4d);
double t_516 = (0.2d + (Math.Sqrt((k_514 / 13d)) * 0.68d));
double y_517 = (Math.Sqrt((1d - (t_516 * t_516))) * 0.98d);
double r_518 = (0.06d + (((k_514 * 7d) % 4d) * 0.024d));
Val o_519 = (Val)new Three.Object3D();
_ = J.M(J.Get(o_519, N.position, ref S[495]), N.set, ref S[496], (Lib.Cos(a_515) * t_516), y_517, (Lib.Sin(a_515) * t_516));
_ = J.M(o_519, N.lookAt, ref S[497], ((Lib.Cos(a_515) * t_516) * 2d), (y_517 * 2d), ((Lib.Sin(a_515) * t_516) * 2d));
_ = J.M(J.Get(o_519, N.scale, ref S[498]), N.set, ref S[499], r_518, r_518, 0.04d);
_ = J.M(o_519, N.updateMatrix, ref S[500]);
_ = J.M(c_497, N.put, ref S[501], egg_8(1d, 1d, 1d, Val.Null, 10d, default(Val)), 16774372d, J.Get(o_519, N.matrix, ref S[502]));
} } }
{ double k_520 = 0d;
for (; (k_520 < 7d); k_520++) { { double a_521 = ((k_520 / 7d) * TAU_5);
_ = J.M(c_497, N.add, ref S[503], tube_10(J.A(J.A(0d, 0d, 0d), J.A(0d, 0.2d, 0d), J.A(0d, (0.36d + (J.T((k_520 % 2d)) ? 0d : 0.1d)), 0d)), J.A(0.07d, 0.06d, 0.005d), 7d, 0d, default(Val)), 15777872d, J.A((Lib.Sin(a_521) * 0.3d), 0.92d, (Lib.Cos(a_521) * 0.3d)), J.A((Lib.Cos(a_521) * 0.3d), 0d, ((-Lib.Sin(a_521)) * 0.3d)));
_ = J.M(c_497, N.add, ref S[504], egg_8(0.05d, 0.05d, 0.05d, Val.Null, 8d, default(Val)), (J.T((k_520 % 2d)) ? 10119935d : 7000319d), J.A((Lib.Sin(a_521) * 0.36d), 0.98d, (Lib.Cos(a_521) * 0.36d)));
} } }
Val capMesh_499 = J.M(c_497, N.mesh, ref S[505], capM_492, g_490, J.A(0d, 3.2d, 0d));
return J.O(L12, stalk_496, capMesh_499);
}), J.F2((self98, g_522, shellM_523) => { Val up_530 = default(Val);
double rib_524(double x_531, double z_532) => Lib.Cos((Lib.Atan2(x_531, (z_532 + 3.4d)) * 26d));
Val shell_525(bool up_533) => egg_8(3.05d, (up_533 ? 1.75d : 1.3d), 3d, J.F2((_101, v_534, u_535) => { double k_536 = rib_524(J.Xn(v_534, ref S[506]), J.Zn(v_534, ref S[507]));
double r_537 = Lib.Hypot(J.Xn(u_535, ref S[508]), J.Zn(u_535, ref S[509]));
double away_538 = Lib.Min(1d, ((J.Zn(v_534, ref S[510]) + 3.1d) / 1.6d));
if ((up_533 ? (J.Yn(u_535, ref S[512]) < 0d) : (J.Yn(u_535, ref S[514]) > 0d))) { _ = J.Set(v_534, N.y, ref S[515], ((-0.02d) * (up_533 ? 1d : (-1d))));
} else { _ = J.Set(v_534, N.y, ref S[517], (J.Yn(v_534, ref S[516]) + (((((up_533 ? 1d : (-1d)) * k_536) * 0.11d) * r_537) * away_538)));
}
if ((r_537 > 0.86d)) { _ = J.Set(v_534, N.y, ref S[519], (J.Yn(v_534, ref S[518]) + ((((k_536 * 0.16d) * away_538) * (r_537 - 0.86d)) / 0.14d)));
}
_ = J.Set(v_534, N.x, ref S[521], (J.Xn(v_534, ref S[520]) * (1d + ((r_537 > 0.9d) ? (k_536 * 0.02d) : 0d))));
return default(Val);
}), 84d, default(Val));
Val band_526(Val v_539) { double d_540 = Lib.Hypot(J.Xn(v_539, ref S[522]), (J.Zn(v_539, ref S[523]) + 2.8d));
Val a_541 = J.C(mix_14(10139864d, 15785192d), (0.5d + (0.5d * Lib.Sin((d_540 * 3.1d)))));
return J.M(a_541, N.lerp, ref S[524], C_4((Val)(5929626d)), (Lib.Max(0d, (-rib_524(J.Xn(v_539, ref S[525]), J.Zn(v_539, ref S[526])))) * 0.35d));
}
Val lo_527 = J.New((Val)Sculpt_13);
_ = J.M(lo_527, N.add, ref S[527], shell_525(false), J.F1((_103, v_542) => (((J.Yn(v_542, ref S[529]) > (-0.05d)) && (Lib.Hypot(J.Xn(v_542, ref S[532]), J.Zn(v_542, ref S[533])) < 2.75d)) ? C_4((Val)(15239840d)) : band_526(v_542))));
_ = J.M(lo_527, N.add, ref S[534], egg_8(2.3d, 0.35d, 2.1d, J.F2((_104, v_543, u_544) => { _ = J.Set(v_543, N.y, ref S[538], (J.Yn(v_543, ref S[535]) + ((Lib.Sin((J.Xn(u_544, ref S[536]) * 9d)) * 0.06d) + (Lib.Sin((J.Zn(u_544, ref S[537]) * 8d)) * 0.06d))));
return default(Val);
}), default(Val), default(Val)), 15769776d, J.A(0d, 0.02d, 0.1d));
Val lower_528 = J.M(lo_527, N.mesh, ref S[539], shellM_523, g_522, J.A(0d, 1.35d, 0d));
Val lid_529 = grp_19(g_522, J.A(0d, 1.4d, (-2.6d)));
up_530 = J.New((Val)Sculpt_13);
_ = J.M(up_530, N.add, ref S[540], shell_525(true), J.F1((_105, v_545) => (((J.Yn(v_545, ref S[542]) < 0.01d) && (Lib.Hypot(J.Xn(v_545, ref S[545]), J.Zn(v_545, ref S[546])) < 2.75d)) ? C_4((Val)(13660296d)) : band_526(v_545))), J.A(0d, 0.02d, 2.6d));
_ = J.M(up_530, N.pair, ref S[547], J.F1((_106, e_546) => J.M(up_530, N.add, ref S[548], egg_8(0.8d, 0.16d, 0.55d, default(Val), default(Val), default(Val)), 9086148d, J.A((J.N(e_546) * 0.75d), 0.05d, (-0.1d)), J.A(0d, (J.N(e_546) * 0.3d), 0d))));
{ Arr t33 = (kept23 ??= J.It(J.A(J.A((-1.2d), 1.4d, 0.34d), J.A((-0.85d), 1.15d, 0.24d), J.A(1.5d, 2.6d, 0.3d), J.A(0.5d, 0.7d, 0.22d)))); for (int it33 = 0; it33 < t33.n; it33++) { Val x_547 = J.At(t33.a[it33], 0d);
Val z_548 = J.At(t33.a[it33], 1d);
Val r_549 = J.At(t33.a[it33], 2d);
{ double y_550 = (Math.Sqrt(Lib.Max(0d, ((1d - Math.Pow((J.N(x_547) / 3.05d), 2d)) - Math.Pow(((J.N(z_548) - 2.6d) / 3d), 2d)))) * 1.75d);
_ = J.M(up_530, N.add, ref S[549], lathe_11(J.A(J.A((J.N(r_549) * 1.15d), (-0.2d)), J.A((J.N(r_549) * 0.75d), (J.N(r_549) * 0.9d)), J.A((J.N(r_549) * 0.45d), (J.N(r_549) * 0.95d)), J.A((J.N(r_549) * 0.4d), (J.N(r_549) * 0.4d)), J.A(0.01d, (J.N(r_549) * 0.35d))), Val.Null, 12d), 14210244d, J.A(x_547, y_550, z_548), J.A(((J.N(z_548) - 2.6d) * 0.2d), 0d, ((-J.N(x_547)) * 0.25d)));
} } }
{ double k_551 = (-2d);
for (; (k_551 <= 2d); k_551++) { { _ = J.M(up_530, N.add, ref S[550], blade_12((Val)((1.5d + ((double)(J.I(k_551) & J.I(1d)) * 0.5d))), 0.22d, 0.5d, 0.35d), (J.T((double)(J.I(k_551) & J.I(1d))) ? 3836522d : 4892794d), J.A(((k_551 * 0.35d) - 0.6d), 1d, 0.5d), J.A((-0.5d), (k_551 * 0.5d), (k_551 * 0.2d)));
} } }
_ = J.M(up_530, N.mesh, ref S[551], shellM_523, lid_529);
{ double k_552 = (-3d);
for (; (k_552 <= 3d); k_552++) { { double a_553 = (k_552 * 0.36d);
Val q_554 = grp_19(lid_529, J.A((Lib.Sin(a_553) * 2.95d), (-0.02d), (2.6d + (Lib.Cos(a_553) * 2.9d))));
_ = J.Set(J.Get(q_554, N.rotation, ref S[553]), N.y, ref S[554], a_553);
_ = glowEye_20(g_522, q_554, egg_8(0.15d, 0.15d, 0.12d, Val.Null, 12d, default(Val)), 12580095d, J.A(0d, 0.02d, 0.05d), 0d);
_ = glowEye_20(g_522, q_554, egg_8(0.07d, 0.085d, 0.05d, Val.Null, 10d, default(Val)), 1192008d, J.A(0d, 0.02d, 0.15d), 0d);
} } }
return J.O(L13, lower_528, lid_529);
}), J.F2((self107, b_555, mat_556) => { Val N_557 = default(Val);
Val s_559 = default(Val);
double T_561 = default(double);
N_557 = mix_14(12102296d, 16777215d);
Val dent_558(double n_564, Val sd_565) { Val R_566 = default(Val);
Val d_567 = default(Val);
R_566 = rnd_6(sd_565);
d_567 = J.M((Val)J.A0().AddAll(Lib.Array(n_564)), N.map, ref S[555], J.F0((_109) => { double y_568 = ((J.N(J.C(R_566)) * 1.6d) - 0.8d);
double a_569 = (J.N(J.C(R_566)) * TAU_5);
double h_570 = Math.Sqrt((1d - (y_568 * y_568)));
return J.A(V_3((Val)((Lib.Sin(a_569) * h_570)), (Val)(y_568), (Val)((Lib.Cos(a_569) * h_570))), (0.22d + (J.N(J.C(R_566)) * 0.14d)));
}));
return J.F2((_110, v_571, u_572) => { { Arr t35 = J.It(d_567); for (int it35 = 0; it35 < t35.n; it35++) { Val q_573 = J.At(t35.a[it35], 0d);
Val w_574 = J.At(t35.a[it35], 1d);
{ double k_575 = (1d - (J.N(J.M(u_572, N.distanceTo, ref S[556], q_573)) / J.N(w_574)));
if ((k_575 > 0d)) { _ = J.M(v_571, N.multiplyScalar, ref S[557], (1d - (((0.09d * k_575) * k_575) * (3d - (2d * k_575)))));
}
} } }
_ = J.M(v_571, N.multiplyScalar, ref S[558], (1d + (0.02d * Lib.Sin(((J.Yn(u_572, ref S[559]) * 17d) + (J.Xn(u_572, ref S[560]) * 3d))))));
return default(Val);
});
}
s_559 = J.New((Val)Sculpt_13);
_ = J.M(s_559, N.add, ref S[561], egg_8(1.75d, 1.95d, 1.45d, J.F2((_111, v_576, u_577) => { _ = J.C(dent_558(26d, (Val)(3d)), v_576, u_577);
if ((J.Yn(u_577, ref S[563]) < 0d)) { _ = J.Set(v_576, N.z, ref S[566], (J.Zn(v_576, ref S[564]) * (1d - (J.Yn(u_577, ref S[565]) * 0.16d))));
}
return default(Val);
}), 44d, default(Val)), J.F1((_112, v_578) => J.C(N_557, ((J.Yn(v_578, ref S[567]) * 0.25d) + 0.6d))), J.A(0d, 2.65d, 0d));
_ = J.M(s_559, N.add, ref S[568], tube_10(J.A(J.A(0d, 3.9d, 0d), J.A(0d, 4.4d, 0.1d)), J.A(0.95d, 0.8d), 18d, 0d, default(Val)), J.M(J.C(N_557, 0.4d), N.getHex, ref S[569]));
_ = J.M(s_559, N.add, ref S[570], egg_8(1.05d, 0.9d, 0.95d, dent_558(9d, (Val)(8d)), 34d, default(Val)), J.M(J.C(N_557, 0.8d), N.getHex, ref S[571]), J.A(0d, 4.75d, 0.12d));
_ = J.M(s_559, N.pair, ref S[572], J.F1((_113, e_579) => { _ = J.M(s_559, N.add, ref S[573], tube_10(J.A(J.A((J.N(e_579) * 0.1d), 5.02d, 0.98d), J.A((J.N(e_579) * 0.4d), 5.12d, 1d), J.A((J.N(e_579) * 0.76d), 4.98d, 0.72d)), J.A(0.1d, 0.17d, 0.1d), 10d, 0d, default(Val)), J.M(J.C(N_557, 0.6d), N.getHex, ref S[574]));
_ = J.M(s_559, N.add, ref S[575], egg_8(0.62d, 0.5d, 0.6d, dent_558(5d, J.Add((Val)(5d), e_579)), default(Val), default(Val)), J.M(J.C(N_557, 0.7d), N.getHex, ref S[576]), J.A((J.N(e_579) * 1.5d), 3.85d, 0d));
return default(Val);
}));
_ = J.M(s_559, N.add, ref S[577], egg_8(0.24d, 0.2d, 0.22d, default(Val), default(Val), default(Val)), J.M(J.C(N_557, 0.9d), N.getHex, ref S[578]), J.A(0d, 4.72d, 1.06d));
_ = J.M(s_559, N.add, ref S[579], egg_8(0.42d, 0.09d, 0.08d, J.F1((_114, v_580) => { _ = J.Set(v_580, N.y, ref S[583], (J.Yn(v_580, ref S[580]) - ((J.Xn(v_580, ref S[581]) * J.Xn(v_580, ref S[582])) * 0.7d)));
return default(Val);
}), default(Val), default(Val)), 3813418d, J.A(0d, 4.36d, 0.95d));
{ double k_581 = 0d;
for (; (k_581 < 9d); k_581++) { { double a_582 = (k_581 * 2.4d);
double y_583 = (1.5d + ((k_581 % 4d) * 0.4d));
_ = J.M(s_559, N.add, ref S[584], tube_10(J.A(J.A((Lib.Sin(a_582) * 1.55d), (y_583 + 0.5d), (Lib.Cos(a_582) * 1.3d)), J.A((Lib.Sin(a_582) * 1.66d), y_583, (Lib.Cos(a_582) * 1.42d)), J.A((Lib.Sin(a_582) * 1.6d), (y_583 - 0.35d), (Lib.Cos(a_582) * 1.38d))), J.A(0.08d, 0.13d, 0.17d), 8d, 0d, default(Val)), J.M(J.C(N_557, 0.35d), N.getHex, ref S[585]));
} } }
_ = J.M(s_559, N.mesh, ref S[586], mat_556, b_555);
Val h_560 = J.New((Val)Sculpt_13);
T_561 = 12083770d;
_ = J.M(h_560, N.add, ref S[587], lathe_11(J.M(J.A(J.A(0.02d, 1.35d), J.A(0.62d, 1.3d), J.A(0.95d, 0.95d), J.A(0.98d, 0.45d), J.A(0.8d, 0.08d), J.A(0.95d, (-0.08d)), J.A(1.02d, (-0.12d))), N.reverse, ref S[588]), J.F2((_115, v_584, a_585) => { if ((J.Yn(v_584, ref S[590]) < 0d)) { _ = J.Set(v_584, N.y, ref S[592], (J.Yn(v_584, ref S[591]) + (Lib.Max(0d, Lib.Sin(((J.N(a_585) * 3d) + 1d))) * 0.2d)));
}
return default(Val);
}), 32d), J.F1((_116, v_586) => ((Math.Abs((J.Yn(v_586, ref S[594]) - 0.62d)) < 0.14d) ? C_4((Val)(15257760d)) : C_4((Val)(T_561)))));
_ = J.M(h_560, N.add, ref S[595], tube_10(J.A(J.A(0.92d, 0.95d, 0d), J.A(1.4d, 0.95d, 0d), J.A(1.4d, 0.4d, 0d), J.A(0.96d, 0.3d, 0d)), J.A(0.09d, 0.1d, 0.1d, 0.09d), 9d, 0d, default(Val)), T_561);
_ = J.M(h_560, N.add, ref S[596], blade_12((Val)(0.7d), 0.3d, 0.4d, 0.35d), 8040522d, J.A(0.1d, 1.3d, 0d), J.A(0.2d, 0d, (-0.3d)));
_ = J.M(h_560, N.add, ref S[597], blade_12((Val)(0.5d), 0.24d, 0.4d, 0.35d), 9225306d, J.A(0d, 1.3d, 0d), J.A((-0.2d), 2d, 0.4d));
_ = J.Set(J.Get(J.M(h_560, N.mesh, ref S[600], skin_7(default(Val)), b_555, J.A(0d, 5.25d, 0d)), N.rotation, ref S[601]), N.z, ref S[602], 0.14d);
Val arms_562 = J.M(J.A((-1d), 1d), N.map, ref S[603], J.F1((_117, e_587) => { Val g_588 = grp_19(b_555, J.A((J.N(e_587) * 1.8d), 3.4d, 0d));
Val q_589 = J.New((Val)Sculpt_13);
_ = J.M(q_589, N.add, ref S[604], tube_10(J.A(J.A(0d, 0.3d, 0d), J.A((J.N(e_587) * 0.15d), (-0.9d), 0.05d), J.A((J.N(e_587) * 0.05d), (-2.1d), 0.15d)), J.A(0.45d, 0.5d, 0.66d), 18d, 0d, default(Val)), J.M(J.C(N_557, 0.6d), N.getHex, ref S[605]));
_ = J.M(q_589, N.add, ref S[606], egg_8(0.76d, 0.66d, 0.6d, dent_558(6d, (Val)(11d)), default(Val), default(Val)), J.M(J.C(N_557, 0.8d), N.getHex, ref S[607]), J.A((J.N(e_587) * 0.05d), (-2.5d), 0.2d));
{ double k_590 = 0d;
for (; (k_590 < 3d); k_590++) { { _ = J.M(q_589, N.add, ref S[608], tube_10(J.A(J.A(0d, 0d, 0d), J.A(0d, (-0.35d), 0.1d), J.A(0d, (-0.55d), 0.3d)), J.A(0.24d, 0.23d, 0.2d), 10d, 0d, default(Val)), J.M(J.C(N_557, 0.7d), N.getHex, ref S[609]), J.A(((J.N(e_587) * 0.05d) + ((k_590 - 1d) * 0.42d)), (-2.75d), 0.32d));
} } }
_ = J.M(q_589, N.add, ref S[610], tube_10(J.A(J.A(((-J.N(e_587)) * 0.5d), (-2.35d), 0.3d), J.A(((-J.N(e_587)) * 0.8d), (-2.6d), 0.55d)), J.A(0.2d, 0.2d), 10d, 0d, default(Val)), J.M(J.C(N_557, 0.7d), N.getHex, ref S[611]));
_ = J.M(q_589, N.mesh, ref S[612], mat_556, g_588);
return g_588;
}));
Val legs_563 = J.M(J.A((-1d), 1d), N.map, ref S[613], J.F1((_118, e_591) => { Val g_592 = grp_19(b_555, J.A((J.N(e_591) * 0.8d), 1.4d, 0d));
Val q_593 = J.New((Val)Sculpt_13);
_ = J.M(q_593, N.add, ref S[614], tube_10(J.A(J.A(0d, 0.3d, 0d), J.A((J.N(e_591) * 0.05d), (-0.6d), 0d), J.A((J.N(e_591) * 0.08d), (-1.2d), 0.05d)), J.A(0.6d, 0.62d, 0.78d), 18d, 0d, default(Val)), J.M(J.C(N_557, 0.5d), N.getHex, ref S[615]));
_ = J.M(q_593, N.add, ref S[616], egg_8(0.85d, 0.36d, 1d, J.F1((_119, v_594) => { _ = J.Set(v_594, N.y, ref S[618], Lib.Max(J.Yn(v_594, ref S[617]), (-0.14d)));
return default(Val);
}), default(Val), default(Val)), J.M(J.C(N_557, 0.4d), N.getHex, ref S[619]), J.A((J.N(e_591) * 0.08d), (-1.2d), 0.22d));
_ = J.M(q_593, N.mesh, ref S[620], mat_556, g_592);
return g_592;
}));
return J.O(L14, arms_562, legs_563, J.M(J.A((-1d), 1d), N.map, ref S[621], J.F1((_120, e_595) => glowEye_20(b_555, b_555, lidded_21(0.19d, e_595, 0.3d, 0.25d), 16760944d, J.A((J.N(e_595) * 0.4d), 4.8d, 0.93d), (J.N(e_595) * 0.4d)))));
}), J.F2((self121, b_596, mat_597) => { Val M_598 = default(Val);
Val s_599 = default(Val);
double F_600 = default(double);
Val col_601 = default(Val);
M_598 = mix_14(4086316d, 8824912d);
s_599 = J.New((Val)Sculpt_13);
F_600 = 11043422d;
col_601 = J.F1((_122, u_604) => J.C(M_598, ((J.Yn(u_604, ref S[622]) * 0.5d) + 0.5d)));
_ = J.M(s_599, N.add, ref S[623], egg_8(1.5d, 1.6d, 1.2d, default(Val), default(Val), default(Val)), 4216878d, J.A(0d, 2.4d, 0d));
_ = J.MN(s_599, N.shag, ref S[624], J.L(J.A(0d, 2.4d, 0d), J.A(1.5d, 1.6d, 1.2d), 420d, 0.72d, 0.2d, col_601, 0.85d));
_ = J.M(s_599, N.add, ref S[625], egg_8(0.95d, 1.05d, 0.3d, default(Val), default(Val), default(Val)), 9662542d, J.A(0d, 2.35d, 1.02d), J.A(0.1d, 0d, 0d));
_ = J.M(s_599, N.add, ref S[626], egg_8(0.98d, 0.95d, 0.9d, default(Val), default(Val), default(Val)), 4216878d, J.A(0d, 4.15d, 0.1d));
_ = J.MN(s_599, N.shag, ref S[627], J.L(J.A(0d, 4.15d, 0.1d), J.A(0.98d, 0.95d, 0.9d), 240d, 0.6d, 0.17d, col_601, 0.8d, J.F1((_123, u_605) => (Val)(!((((J.Zn(u_605, ref S[629]) > 0.5d) && (Math.Abs(J.Xn(u_605, ref S[631])) < 0.72d)) && (J.Yn(u_605, ref S[633]) < 0.55d)) && (J.Yn(u_605, ref S[635]) > (-0.7d)))))));
_ = J.M(s_599, N.add, ref S[636], egg_8(0.7d, 0.66d, 0.36d, J.F2((_124, v_606, u_607) => { _ = J.Set(v_606, N.x, ref S[641], (J.Xn(v_606, ref S[637]) * ((J.Yn(u_607, ref S[639]) < 0d) ? (1d + (J.Yn(u_607, ref S[640]) * (-0.12d))) : 1d)));
return default(Val);
}), default(Val), default(Val)), F_600, J.A(0d, 4.1d, 0.74d));
_ = J.M(s_599, N.add, ref S[642], egg_8(0.52d, 0.36d, 0.36d, default(Val), default(Val), default(Val)), 12622450d, J.A(0d, 3.76d, 0.98d));
_ = J.M(s_599, N.pair, ref S[643], J.F1((_125, e_608) => { _ = J.M(s_599, N.add, ref S[644], tube_10(J.A(J.A((J.N(e_608) * 0.05d), 4.4d, 1.08d), J.A((J.N(e_608) * 0.34d), 4.47d, 1.08d), J.A((J.N(e_608) * 0.64d), 4.32d, 0.88d)), J.A(0.1d, 0.14d, 0.07d), 9d, 0d, default(Val)), 5137972d);
_ = J.M(s_599, N.add, ref S[645], egg_8(0.06d, 0.05d, 0.05d, Val.Null, 9d, default(Val)), 4863012d, J.A((J.N(e_608) * 0.11d), 3.96d, 1.3d));
_ = J.M(s_599, N.add, ref S[646], egg_8(0.28d, 0.42d, 0.14d, default(Val), default(Val), default(Val)), F_600, J.A((J.N(e_608) * 0.86d), 4.12d, 0.5d), J.A(0d, (J.N(e_608) * 0.5d), 0d));
_ = J.M(s_599, N.add, ref S[647], egg_8(0.2d, 0.24d, 0.1d, default(Val), default(Val), default(Val)), F_600, J.A((J.N(e_608) * 1.08d), 4.25d, 0.05d));
return default(Val);
}));
_ = J.M(s_599, N.add, ref S[648], tube_10(J.A(J.A((-0.36d), 3.66d, 1.24d), J.A(0d, 3.74d, 1.34d), J.A(0.36d, 3.66d, 1.24d)), J.A(0.025d, 0.045d, 0.025d), 8d, 0d, default(Val)), 5913130d);
_ = J.MN(s_599, N.shag, ref S[649], J.L(J.A(0d, 3.5d, 0.75d), J.A(0.42d, 0.3d, 0.45d), 60d, 0.85d, 0.13d, 12634256d, 0.95d, J.F1((_126, u_609) => (Val)(((J.Yn(u_609, ref S[651]) < 0.1d) && (J.Zn(u_609, ref S[653]) > (-0.2d)))))));
Val leaf_602 = J.A(5941308d, 9227336d, 14202940d, 15239738d);
{ double k_610 = 0d;
for (; (k_610 < 22d); k_610++) { { double a_611 = (k_610 * 2.4d);
double r_612 = ((k_610 < 11d) ? 0.72d : 0.5d);
_ = J.M(s_599, N.add, ref S[654], blade_12((Val)(((k_610 < 11d) ? 0.95d : 1.25d)), 0.42d, 0.3d, 0.35d), J.At(leaf_602, (k_610 % 4d)), J.A((Lib.Sin(a_611) * r_612), (4.82d + ((k_610 < 11d) ? 0d : 0.12d)), ((Lib.Cos(a_611) * r_612) + 0.05d)), J.A(((k_610 < 11d) ? 0.85d : 0.35d), a_611, 0d));
} } }
{ double k_613 = 0d;
for (; (k_613 < 5d); k_613++) { { double a_614 = ((-0.8d) + (k_613 * 0.4d));
_ = J.M(s_599, N.add, ref S[655], egg_8(0.13d, 0.13d, 0.13d, Val.Null, 12d, default(Val)), (J.T((k_613 % 2d)) ? 16738906d : 16766042d), J.A((Lib.Sin(a_614) * 0.86d), 4.92d, ((Lib.Cos(a_614) * 0.8d) + 0.1d)));
} } }
_ = J.M(s_599, N.mesh, ref S[656], mat_597, b_596);
Val limb_603(Val p_615, double L_616, double r_617, double hand_618) => J.F1((_128, e_619) => { Val g_620 = grp_19(b_596, J.A((J.N(e_619) * J.N(J.At(p_615, 0d))), J.At(p_615, 1d), J.At(p_615, 2d)));
Val q_621 = J.New((Val)Sculpt_13);
_ = J.M(q_621, N.add, ref S[657], tube_10(J.A(J.A(0d, 0.15d, 0d), J.A((J.N(e_619) * 0.12d), ((-L_616) * 0.5d), 0.05d), J.A(0d, (-L_616), 0.1d)), J.A(r_617, (r_617 * 0.9d), (r_617 * 0.75d)), 14d, 0d, default(Val)), 4216878d);
{ double k_622 = 0d;
for (; (k_622 < 3d); k_622++) { { _ = J.MN(q_621, N.shag, ref S[658], J.L(J.A((J.N(e_619) * 0.08d), ((-L_616) * (0.12d + (k_622 * 0.32d))), 0.05d), J.A((r_617 * 1.02d), (L_616 * 0.24d), (r_617 * 1.02d)), 62d, 0.62d, 0.16d, col_601, 0.92d, Val.Null, (k_622 + 2d)));
} } }
_ = J.M(q_621, N.add, ref S[659], egg_8(hand_618, (hand_618 * 0.8d), hand_618, default(Val), default(Val), default(Val)), F_600, J.A(0d, ((-L_616) - 0.12d), 0.14d));
{ double k_623 = 0d;
for (; (k_623 < 4d); k_623++) { { _ = J.M(q_621, N.add, ref S[660], tube_10(J.A(J.A(0d, 0d, 0d), J.A(0d, (-0.28d), 0.12d), J.A(0d, (-0.42d), 0.36d)), J.A(0.14d, 0.13d, 0.11d), 8d, 0d, default(Val)), F_600, J.A((((k_623 - 1.5d) * hand_618) * 0.52d), ((-L_616) - 0.25d), 0.24d));
} } }
_ = J.M(q_621, N.mesh, ref S[661], mat_597, g_620);
return g_620;
});
return J.O(L14, J.M(J.A((-1d), 1d), N.map, ref S[662], limb_603(J.A(1.45d, 3.2d, 0d), 2.6d, 0.42d, 0.48d)), J.M(J.A((-1d), 1d), N.map, ref S[663], limb_603(J.A(0.75d, 1.2d, 0d), 1.05d, 0.5d, 0.46d)), J.M(J.A((-1d), 1d), N.map, ref S[664], J.F1((_129, e_624) => glowEye_20(b_596, b_596, lidded_21(0.15d, e_624, 0.3d, 0.35d), 14221194d, J.A((J.N(e_624) * 0.3d), 4.24d, 1.04d), (J.N(e_624) * 0.25d)))));
}), J.F2((self130, b_625, mat_626) => { Val s_627 = default(Val);
Val W_628 = default(Val);
double D_629 = default(double);
s_627 = J.New((Val)Sculpt_13);
W_628 = mix_14(11577496d, 16183524d);
D_629 = 5918282d;
Val R_630 = rnd_6((Val)(4d));
Val curl_631 = tube_10(J.M((Val)J.A0().AddAll(Lib.Array(9d)), N.map, ref S[665], J.F2((_131, __634, i_635) => { double a_636 = (J.N(i_635) * 0.95d);
double r_637 = (0.27d * (1d - (J.N(i_635) / 12d)));
return J.A((Lib.Cos(a_636) * r_637), (Lib.Sin(a_636) * r_637), (J.N(i_635) * 0.02d));
})), J.A(0.13d, 0.15d, 0.14d, 0.09d), 5d, 12d, default(Val));
_ = J.M(s_627, N.add, ref S[666], egg_8(1.5d, 1.35d, 2.05d, default(Val), default(Val), default(Val)), 11577496d, J.A(0d, 2.45d, 0d));
{ double i_638 = 0d;
for (; (i_638 < 150d); i_638++) { { double y_639 = (1d - ((2d * (i_638 + 0.5d)) / 150d));
double a_640 = (i_638 * 2.39996d);
double h_641 = Math.Sqrt((1d - (y_639 * y_639)));
Val o_642 = (Val)new Three.Object3D();
double x_643 = (Lib.Cos(a_640) * h_641);
double z_644 = (Lib.Sin(a_640) * h_641);
if ((z_644 > 0.86d)) { continue;
}
_ = J.M(J.Get(o_642, N.position, ref S[667]), N.set, ref S[668], (x_643 * 1.52d), (2.45d + (y_639 * 1.37d)), (z_644 * 2.07d));
_ = J.M(o_642, N.lookAt, ref S[669], (x_643 * 4d), (2.45d + (y_639 * 4d)), (z_644 * 4d));
_ = J.M(o_642, N.rotateZ, ref S[670], (J.N(J.C(R_630)) * 6d));
_ = J.M(J.Get(o_642, N.scale, ref S[671]), N.setScalar, ref S[672], (0.95d + (J.N(J.C(R_630)) * 0.45d)));
_ = J.M(o_642, N.updateMatrix, ref S[673]);
_ = J.M(s_627, N.put, ref S[674], curl_631, J.M(J.C(W_628, (((y_639 * 0.5d) + 0.35d) + (J.N(J.C(R_630)) * 0.3d))), N.getHex, ref S[675]), J.Get(o_642, N.matrix, ref S[676]));
} } }
_ = J.M(s_627, N.add, ref S[677], tube_10(J.A(J.A(0d, 2.9d, 1.4d), J.A(0d, 3.15d, 1.95d)), J.A(0.75d, 0.62d), 16d, 0d, default(Val)), D_629);
_ = J.M(s_627, N.add, ref S[678], egg_8(0.62d, 0.66d, 0.72d, default(Val), default(Val), default(Val)), D_629, J.A(0d, 3.25d, 2.15d));
_ = J.M(s_627, N.add, ref S[679], tube_10(J.A(J.A(0d, 3.2d, 2.3d), J.A(0d, 2.95d, 2.85d), J.A(0d, 2.78d, 3.15d)), J.A(0.55d, 0.42d, 0.34d), 16d, 0d, default(Val)), D_629);
_ = J.M(s_627, N.add, ref S[680], egg_8(0.3d, 0.2d, 0.16d, default(Val), default(Val), default(Val)), 3024420d, J.A(0d, 2.88d, 3.36d));
_ = J.MN(s_627, N.shag, ref S[681], J.L(J.A(0d, 3.72d, 2d), J.A(0.5d, 0.25d, 0.42d), 46d, 0.42d, 0.12d, J.M(J.C(W_628, 0.8d), N.getHex, ref S[682]), 0.8d));
_ = J.MN(s_627, N.shag, ref S[683], J.L(J.A(0d, 2.55d, 2.95d), J.A(0.2d, 0.12d, 0.2d), 26d, 0.75d, 0.08d, J.M(J.C(W_628, 0.6d), N.getHex, ref S[684]), 0.95d, J.F1((_132, u_645) => (Val)((J.Yn(u_645, ref S[686]) < 0.3d)))));
_ = J.M(s_627, N.pair, ref S[687], J.F1((_133, e_646) => { _ = J.M(s_627, N.add, ref S[688], egg_8(0.36d, 0.1d, 0.17d, default(Val), default(Val), default(Val)), D_629, J.A((J.N(e_646) * 0.9d), 3.2d, 2d), J.A(0d, 0d, (J.N(e_646) * (-0.35d))));
_ = J.M(s_627, N.add, ref S[689], tube_10(J.A(J.A((J.N(e_646) * 0.12d), 3.58d, 2.68d), J.A((J.N(e_646) * 0.36d), 3.56d, 2.62d), J.A((J.N(e_646) * 0.58d), 3.42d, 2.42d)), J.A(0.07d, 0.1d, 0.05d), 8d, 0d, default(Val)), 4471352d);
return default(Val);
}));
_ = J.MN(s_627, N.shag, ref S[690], J.L(J.A(0d, 2.4d, (-2.05d)), J.A(0.3d, 0.3d, 0.25d), 34d, 0.5d, 0.12d, J.M(J.C(W_628, 0.7d), N.getHex, ref S[691]), 0.8d));
_ = J.M(s_627, N.mesh, ref S[692], mat_626, b_625);
Val horns_632 = J.M(J.A((-1d), 1d), N.map, ref S[693], J.F1((_134, e_647) => { Val h_648 = J.New((Val)Sculpt_13);
_ = spiral_22(e_647, 0.95d, 5.6d, 0.36d, 0.75d, 14732442d, h_648, J.A(0d, 0d, 0d), J.A(0d, 0d, 0d));
return J.M(h_648, N.mesh, ref S[694], mat_626, b_625, J.A((J.N(e_647) * 0.4d), 3.72d, 1.95d));
}));
Val legs_633 = J.M(J.A(J.A((-0.8d), 1.2d), J.A(0.8d, 1.2d), J.A((-0.8d), (-1.2d)), J.A(0.8d, (-1.2d))), N.map, ref S[695], J.F1((_135, p135_0) => { Val x_649 = J.At(p135_0, 0d);
Val z_650 = J.At(p135_0, 1d);
Val g_651 = grp_19(b_625, J.A(x_649, 1.4d, z_650));
Val q_652 = J.New((Val)Sculpt_13);
_ = J.M(q_652, N.add, ref S[696], tube_10(J.A(J.A(0d, 0.2d, 0d), J.A(0d, (-0.6d), ((J.N(z_650) > 0d) ? 0.06d : (-0.1d))), J.A(0d, (-1.2d), 0d)), J.A(0.4d, 0.24d, 0.2d), 12d, 0d, default(Val)), D_629);
_ = J.MN(q_652, N.shag, ref S[697], J.L(J.A(0d, (-0.05d), 0d), J.A(0.42d, 0.42d, 0.42d), 44d, 0.5d, 0.14d, J.M(J.C(W_628, 0.45d), N.getHex, ref S[698]), 0.85d));
_ = J.M(q_652, N.add, ref S[699], egg_8(0.28d, 0.22d, 0.34d, J.F1((_136, v_653) => { _ = J.Set(v_653, N.y, ref S[701], Lib.Max(J.Yn(v_653, ref S[700]), (-0.13d)));
return default(Val);
}), 16d, default(Val)), 2761762d, J.A(0d, (-1.27d), 0.06d));
_ = J.M(q_652, N.mesh, ref S[702], mat_626, g_651);
return g_651;
}));
return J.O(L15, horns_632, legs_633, J.M(J.A((-1d), 1d), N.map, ref S[703], J.F1((_137, e_654) => glowEye_20(b_625, b_625, lidded_21(0.13d, e_654, 0.25d, 0.4d), 16765066d, J.A((J.N(e_654) * 0.42d), 3.36d, 2.66d), (J.N(e_654) * 0.7d)))));
}), J.F2((self138, b_655, robeM_656) => { Val R_658 = default(Val);
double G_659 = default(double);
double Z_660 = default(double);
Val m_662 = default(Val);
Val Y_663 = default(Val);
Val s_657 = J.New((Val)Sculpt_13);
R_658 = mix_14(4856884d, 10107466d);
G_659 = 14725708d;
Z_660 = 10121272d;
_ = J.M(s_657, N.add, ref S[704], lathe_11(J.A(J.A(1.9d, 0.02d), J.A(2.05d, 0.12d), J.A(1.75d, 1d), J.A(1.35d, 2.1d), J.A(1.05d, 3d), J.A(1.05d, 3.6d), J.A(0.55d, 4d), J.A(0.4d, 4.1d)), J.F3((_139, v_665, a_666, k_667) => { double f_668 = (1d - J.N(k_667));
double w_669 = (1d + ((0.09d * f_668) * Lib.Sin((J.N(a_666) * 11d))));
_ = J.Set(v_665, N.x, ref S[706], (J.Xn(v_665, ref S[705]) * w_669));
_ = J.Set(v_665, N.z, ref S[708], (J.Zn(v_665, ref S[707]) * w_669));
return default(Val);
}), 88d), J.F1((_140, v_670) => J.C(R_658, ((J.Yn(v_670, ref S[709]) / 4d) + (0.12d * Lib.Sin((Lib.Atan2(J.Xn(v_670, ref S[710]), J.Zn(v_670, ref S[711])) * 11d)))))));
_ = J.M(s_657, N.add, ref S[712], lathe_11(J.A(J.A(1.94d, 0.04d), J.A(2.1d, 0.16d), J.A(2d, 0.42d)), J.F2((_141, v_671, a_672) => { double w_673 = (1d + (0.09d * Lib.Sin((J.N(a_672) * 11d))));
_ = J.Set(v_671, N.x, ref S[714], (J.Xn(v_671, ref S[713]) * w_673));
_ = J.Set(v_671, N.z, ref S[716], (J.Zn(v_671, ref S[715]) * w_673));
return default(Val);
}), 88d), G_659);
_ = J.M(s_657, N.add, ref S[717], egg_8(0.36d, 1.7d, 0.1d, Val.Null, 20d, default(Val)), G_659, J.A(0d, 2.1d, 1.28d), J.A((-0.32d), 0d, 0d));
{ double k_674 = 0d;
for (; (k_674 < 4d); k_674++) { { _ = J.M(s_657, N.add, ref S[718], egg_8(0.12d, 0.12d, 0.08d, Val.Null, 12d, default(Val)), 16773312d, J.A(0d, (3.2d - (k_674 * 0.6d)), (1.1d + (k_674 * 0.2d))));
} } }
_ = J.M(s_657, N.add, ref S[719], lathe_11(J.A(J.A(0.45d, 0.3d), J.A(1.1d, 0.12d), J.A(1.5d, (-0.12d)), J.A(1.42d, (-0.16d)), J.A(0.95d, 0d)), J.F2((_142, v_675, a_676) => { double r_677 = Lib.Hypot(J.Xn(v_675, ref S[720]), J.Zn(v_675, ref S[721]));
_ = J.Set(v_675, N.y, ref S[723], (J.Yn(v_675, ref S[722]) + ((Lib.Sin((J.N(a_676) * 17d)) * 0.13d) * (r_677 - 0.45d))));
return default(Val);
}), 100d), 16050904d, J.A(0d, 4d, 0d));
_ = J.M(s_657, N.add, ref S[724], egg_8(0.92d, 1d, 0.85d, default(Val), default(Val), default(Val)), Z_660, J.A(0d, 4.75d, (-0.08d)));
_ = J.M(s_657, N.add, ref S[725], lathe_11(J.A(J.A(0.5d, 0.2d), J.A(0.85d, 0.05d), J.A(1.9d, 0d), J.A(2.05d, 0.06d), J.A(2d, 0.14d), J.A(0.9d, 0.2d), J.A(0.8d, 0.4d), J.A(0.86d, 1d), J.A(0.7d, 1.12d), J.A(0.01d, 1.05d)), J.F2((_143, v_678, a_679) => { double r_680 = Lib.Hypot(J.Xn(v_678, ref S[726]), J.Zn(v_678, ref S[727]));
if ((r_680 > 1d)) { _ = J.Set(v_678, N.y, ref S[729], (J.Yn(v_678, ref S[728]) + ((Lib.Sin(((J.N(a_679) * 2d) + 1.2d)) * 0.22d) * (r_680 - 1d))));
}
return default(Val);
}), 60d), J.F1((_144, v_681) => ((((J.Yn(v_681, ref S[731]) > 0.22d) && (J.Yn(v_681, ref S[733]) < 0.46d)) && (Lib.Hypot(J.Xn(v_681, ref S[736]), J.Zn(v_681, ref S[737])) > 0.7d)) ? C_4((Val)(G_659)) : C_4((Val)(4857912d)))), J.A(0d, 5.5d, (-0.05d)), J.A((-0.1d), 0d, 0.08d));
{ double k_682 = 0d;
for (; (k_682 < 5d); k_682++) { { _ = J.M(s_657, N.add, ref S[738], blade_12((Val)((2.1d - (k_682 * 0.22d))), 0.5d, 0.45d, 0.35d), J.At(J.A(16050904d, 15231578d, 15777872d, 6994096d, 16050904d), k_682), J.A(0.75d, 5.95d, ((-0.1d) - (k_682 * 0.08d))), J.A(((-0.75d) - (k_682 * 0.16d)), 0.5d, ((-0.45d) + (k_682 * 0.1d))));
} } }
_ = J.M(s_657, N.mesh, ref S[739], robeM_656, b_655);
Val arms_661 = J.M(J.A((-1d), 1d), N.map, ref S[740], J.F1((_145, e_683) => { Val g_684 = grp_19(b_655, J.A((J.N(e_683) * 1.1d), 3.55d, 0d));
Val q_685 = J.New((Val)Sculpt_13);
_ = J.M(q_685, N.add, ref S[741], tube_10(J.A(J.A(((-J.N(e_683)) * 0.2d), 0.1d, 0d), J.A((J.N(e_683) * 0.35d), (-0.7d), 0.2d), J.A((J.N(e_683) * 0.4d), (-1.5d), 0.65d)), J.A(0.42d, 0.46d, 0.68d), 18d, 0d, default(Val)), J.F1((_146, v_686) => J.C(R_658, (0.5d + (J.Yn(v_686, ref S[742]) * 0.2d)))));
_ = J.M(q_685, N.add, ref S[743], lathe_11(J.A(J.A(0.7d, (-0.08d)), J.A(0.78d, 0d), J.A(0.7d, 0.1d)), default(Val), 28d), G_659, J.A((J.N(e_683) * 0.41d), (-1.52d), 0.68d), J.A(0.6d, 0d, 0d));
_ = J.M(q_685, N.add, ref S[744], egg_8(0.32d, 0.34d, 0.24d, default(Val), default(Val), default(Val)), Z_660, J.A((J.N(e_683) * 0.42d), (-1.85d), 0.85d));
{ double k_687 = 0d;
for (; (k_687 < 4d); k_687++) { { _ = J.M(q_685, N.add, ref S[745], tube_10(J.A(J.A(0d, 0d, 0d), J.A(0d, (-0.22d), 0.06d), J.A(0d, (-0.4d), 0.2d)), J.A(0.09d, 0.085d, 0.06d), 8d, 0d, default(Val)), Z_660, J.A(((J.N(e_683) * 0.42d) + ((k_687 - 1.5d) * 0.15d)), (-2.02d), 0.9d));
} } }
_ = J.M(q_685, N.mesh, ref S[746], robeM_656, g_684);
return g_684;
}));
m_662 = J.New((Val)Sculpt_13);
Y_663 = mix_14(13144108d, 16769162d);
_ = J.M(m_662, N.add, ref S[747], egg_8(0.82d, 0.92d, 0.42d, J.F2((_147, v_688, u_689) => { if ((J.Zn(u_689, ref S[749]) < 0d)) { _ = J.Set(v_688, N.z, ref S[751], (J.Zn(v_688, ref S[750]) * 0.2d));
}
double n_690 = Math.Exp(((-Math.Pow((J.Xn(u_689, ref S[752]) * 6d), 2d)) - Math.Pow((J.Yn(u_689, ref S[753]) * 3.4d), 2d)));
_ = J.Set(v_688, N.z, ref S[756], (J.Zn(v_688, ref S[754]) + ((Lib.Max(0d, J.Zn(u_689, ref S[755])) * n_690) * 0.2d)));
return default(Val);
}), 36d, default(Val)), J.F1((_148, v_691) => J.C(Y_663, ((J.Yn(v_691, ref S[757]) * 0.5d) + 0.55d))));
{ double k_692 = 0d;
for (; (k_692 < 16d); k_692++) { { double a_693 = ((k_692 / 16d) * TAU_5);
if ((Math.Abs((a_693 - Math.PI)) < 0.3d)) { continue;
}
_ = J.M(m_662, N.add, ref S[758], (J.T((k_692 % 2d)) ? tube_10(J.A(J.A(0d, 0d, 0d), J.A(0.05d, 0.22d, 0d), J.A((-0.04d), 0.44d, 0d)), J.A(0.09d, 0.07d, 0.01d), 8d, 0d, default(Val)) : blade_12((Val)(0.5d), 0.26d, 0d, 0.35d)), (J.T((k_692 % 2d)) ? 15247416d : 16767088d), J.A((Lib.Sin(a_693) * 0.78d), (Lib.Cos(a_693) * 0.88d), 0.04d), J.A(0d, 0d, (-a_693)));
} } }
_ = J.M(m_662, N.pair, ref S[759], J.F1((_149, e_694) => { _ = J.M(m_662, N.add, ref S[760], egg_8(0.21d, 0.13d, 0.06d, J.F1((_150, v_695) => { _ = J.Set(v_695, N.y, ref S[763], (J.Yn(v_695, ref S[761]) + ((J.Xn(v_695, ref S[762]) * J.N(e_694)) * 0.35d)));
return default(Val);
}), default(Val), default(Val)), 2364424d, J.A((J.N(e_694) * 0.32d), 0.16d, 0.36d), J.A(0d, (J.N(e_694) * 0.35d), 0d));
_ = J.M(m_662, N.add, ref S[764], egg_8(0.15d, 0.09d, 0.05d, default(Val), default(Val), default(Val)), 14182986d, J.A((J.N(e_694) * 0.46d), (-0.2d), 0.31d), J.A(0d, (J.N(e_694) * 0.6d), 0d));
_ = J.M(m_662, N.add, ref S[765], tube_10(J.A(J.A((J.N(e_694) * 0.12d), 0.38d, 0.43d), J.A((J.N(e_694) * 0.36d), 0.5d, 0.37d), J.A((J.N(e_694) * 0.6d), 0.36d, 0.24d)), J.A(0.035d, 0.05d, 0.02d), 8d, 0d, default(Val)), 10512928d);
return default(Val);
}));
_ = J.M(m_662, N.add, ref S[766], tube_10(J.A(J.A((-0.42d), (-0.36d), 0.3d), J.A((-0.2d), (-0.52d), 0.36d), J.A(0d, (-0.55d), 0.38d), J.A(0.2d, (-0.52d), 0.36d), J.A(0.42d, (-0.36d), 0.3d)), J.A(0.03d, 0.06d, 0.07d, 0.06d, 0.03d), 8d, 18d, default(Val)), 5909528d);
Val mask_664 = J.M(m_662, N.mesh, ref S[767], robeM_656, b_655, J.A(0d, 4.72d, 0.72d));
return J.O(L16, arms_661, mask_664, J.M(J.A((-1d), 1d), N.map, ref S[768], J.F1((_151, e_696) => glowEye_20(b_655, b_655, egg_8(0.085d, 0.075d, 0.05d, Val.Null, 12d, default(Val)), 16765040d, J.A((J.N(e_696) * 0.32d), 4.88d, 1.12d), 0d))));
}), J.F2((self152, b_697, mat_698) => { Val s_699 = default(Val);
Val H_700 = default(Val);
double D_701 = default(double);
double I_702 = default(double);
s_699 = J.New((Val)Sculpt_13);
H_700 = mix_14(10137792d, 6057602d);
D_701 = 9082016d;
I_702 = 16183004d;
Val fold_703 = J.F1((_153, t_705) => (Val)((1d + ((0.035d * Lib.Sin((J.N(t_705) * 60d))) * ((J.N(t_705) > 0.55d) ? 1d : 0.25d)))));
_ = J.M(s_699, N.add, ref S[769], tube_10(J.A(J.A(0d, 0.45d, (-3.6d)), J.A(0d, 0.6d, (-2.7d)), J.A(0d, 1.15d, (-1.2d)), J.A(0d, 1.65d, 0.4d), J.A(0d, 2d, 1.5d), J.A(0d, 2.25d, 2.2d)), J.A(0.3d, 0.65d, 1.45d, 1.75d, 1.45d, 1.05d), 34d, 80d, fold_703), J.F1((_154, v_706) => J.C(H_700, ((J.Yn(v_706, ref S[770]) - 0.3d) * 0.36d))));
_ = J.M(s_699, N.add, ref S[771], egg_8(1.05d, 0.98d, 1d, default(Val), default(Val), default(Val)), J.M(J.C(H_700, 0.75d), N.getHex, ref S[772]), J.A(0d, 2.3d, 2.15d));
_ = J.M(s_699, N.pair, ref S[773], J.F1((_155, e_707) => { _ = J.M(s_699, N.add, ref S[774], egg_8(0.46d, 0.4d, 0.42d, default(Val), default(Val), default(Val)), 12107972d, J.A((J.N(e_707) * 0.34d), 1.9d, 3d));
{ double k_708 = 0d;
for (; (k_708 < 7d); k_708++) { { _ = J.M(s_699, N.add, ref S[775], tube_10(J.A(J.A(0d, 0d, 0d), J.A((J.N(e_707) * 0.25d), (-0.12d), 0.2d), J.A((J.N(e_707) * 0.42d), (-0.42d), 0.24d)), J.A(0.022d, 0.016d, 0.004d), 5d, 6d, default(Val)), 16052456d, J.A((J.N(e_707) * (0.3d + ((k_708 % 3d) * 0.13d))), (1.86d - ((double)(J.I(k_708) >> (J.I(1d) & 31)) * 0.08d)), (3.34d - ((k_708 % 3d) * 0.06d))));
} } }
_ = J.M(s_699, N.add, ref S[776], tube_10(J.A(J.A((J.N(e_707) * 0.14d), 2.8d, 2.92d), J.A((J.N(e_707) * 0.42d), 2.86d, 2.86d), J.A((J.N(e_707) * 0.72d), 2.7d, 2.6d)), J.A(0.09d, 0.14d, 0.06d), 9d, 0d, default(Val)), J.M(J.C(H_700, 1d), N.getHex, ref S[777]));
_ = J.M(s_699, N.add, ref S[778], egg_8(0.95d, 0.16d, 0.5d, J.F2((_156, v_709, u_710) => { _ = J.Set(v_709, N.y, ref S[781], (J.Yn(v_709, ref S[779]) - ((J.Xn(u_710, ref S[780]) * J.N(e_707)) * 0.1d)));
return default(Val);
}), default(Val), default(Val)), D_701, J.A((J.N(e_707) * 1.75d), 0.32d, 1d), J.A(0d, (J.N(e_707) * (-0.5d)), (J.N(e_707) * (-0.18d))));
{ double k_711 = 0d;
for (; (k_711 < 3d); k_711++) { { _ = J.M(s_699, N.add, ref S[782], egg_8(0.12d, 0.08d, 0.2d, Val.Null, 10d, default(Val)), 4870750d, J.A((J.N(e_707) * (2.25d - (k_711 * 0.12d))), 0.2d, ((1.35d + (k_711 * 0.22d)) - 0.2d)));
} } }
_ = J.M(s_699, N.add, ref S[783], egg_8(0.38d, 0.1d, 0.9d, default(Val), default(Val), default(Val)), D_701, J.A((J.N(e_707) * 0.42d), 0.35d, (-4.05d)), J.A(0d, (J.N(e_707) * (-0.4d)), 0d));
return default(Val);
}));
_ = J.M(s_699, N.add, ref S[784], egg_8(0.24d, 0.17d, 0.18d, default(Val), default(Val), default(Val)), 3817032d, J.A(0d, 2.2d, 3.22d));
_ = J.M(s_699, N.add, ref S[785], egg_8(0.5d, 0.28d, 0.4d, default(Val), default(Val), default(Val)), 9068648d, J.A(0d, 1.6d, 2.85d));
_ = J.M(s_699, N.add, ref S[786], tube_10(J.A(J.A((-0.95d), 2.5d, 1.35d), J.A((-0.6d), 3.05d, 1.2d), J.A((-0.2d), 3.3d, 1.35d)), J.A(0.02d, 0.06d, 0.02d), 7d, 0d, default(Val)), 13148320d);
{ double k_712 = 0d;
for (; (k_712 < 17d); k_712++) { { double z_713 = (1.3d - (k_712 * 0.21d));
double t_714 = Lib.Sin((k_712 * 5.1d));
_ = J.M(s_699, N.add, ref S[787], tube_10(J.A(J.A(0d, (-0.2d), 0d), J.A(0d, 0.35d, (-0.08d)), J.A((t_714 * 0.05d), (0.62d + ((k_712 % 3d) * 0.22d)), (-0.25d))), J.A(0.17d, 0.12d, 0.01d), 6d, 0d, default(Val)), (J.T((k_712 % 3d)) ? 14217468d : 16777215d), J.A((t_714 * 0.5d), ((3.15d - (Math.Abs((z_713 - 0.5d)) * 0.36d)) - (Math.Abs(t_714) * 0.1d)), z_713), J.A(0d, 0d, ((-t_714) * 0.4d)));
} } }
_ = J.M(s_699, N.mesh, ref S[788], mat_698, b_697);
Val tusks_704 = J.M(J.A((-1d), 1d), N.map, ref S[789], J.F1((_157, e_715) => { Val q_716 = J.New((Val)Sculpt_13);
_ = J.M(q_716, N.add, ref S[790], tube_10(J.A(J.A(0d, 0.2d, 0d), J.A((J.N(e_715) * 0.08d), (-0.6d), 0.16d), J.A((J.N(e_715) * 0.12d), (-1.35d), 0.1d), J.A((J.N(e_715) * 0.05d), (-1.85d), (-0.12d))), J.A(0.2d, 0.19d, 0.13d, 0.015d), 12d, 24d, default(Val)), J.F1((_158, v_717) => J.C(mix_14(I_702, 14203016d), (J.Yn(v_717, ref S[791]) + 0.4d))));
return J.M(q_716, N.mesh, ref S[792], mat_698, b_697, J.A((J.N(e_715) * 0.42d), 1.72d, 3.05d));
}));
return J.O(L17, tusks_704, J.M(J.A((-1d), 1d), N.map, ref S[793], J.F1((_159, e_718) => glowEye_20(b_697, b_697, lidded_21(0.13d, e_718, 0.25d, 0.4d), 10149887d, J.A((J.N(e_718) * 0.46d), 2.6d, 2.95d), (J.N(e_718) * 0.5d)))));
}), J.F2((self160, b_719, mat_720) => { double I_722 = default(double);
double D_723 = default(double);
double R_724 = default(double);
Val head_725 = default(Val);
Val h_726 = default(Val);
Val s_721 = J.New((Val)Sculpt_13);
I_722 = 8160402d;
D_723 = 4080462d;
R_724 = 11036746d;
_ = J.M(s_721, N.add, ref S[794], egg_8(1.15d, 1d, 1.85d, Val.Null, 40d, 3d), I_722, J.A(0d, 2.1d, (-0.1d)));
{ double k_728 = 0d;
for (; (k_728 < 5d); k_728++) { { double z_729 = (1.25d - (k_728 * 0.68d));
_ = J.M(s_721, N.add, ref S[795], egg_8((1.24d - (Math.Abs((k_728 - 2d)) * 0.03d)), 0.62d, 0.42d, J.F2((_161, v_730, u_731) => { if ((J.Zn(u_731, ref S[797]) < 0d)) { _ = J.Set(v_730, N.y, ref S[801], (J.Yn(v_730, ref S[798]) + ((J.Zn(u_731, ref S[799]) * J.Zn(u_731, ref S[800])) * 0.16d)));
}
_ = J.Set(v_730, N.y, ref S[803], Lib.Max(J.Yn(v_730, ref S[802]), (-0.35d)));
return default(Val);
}), 30d, 2.6d), (J.T((k_728 % 2d)) ? D_723 : 5923182d), J.A(0d, 2.68d, z_729), J.A(0.12d, 0d, 0d));
{ double j_732 = (-3d);
for (; (j_732 <= 3d); j_732++) { { _ = J.M(s_721, N.add, ref S[804], egg_8(0.065d, 0.065d, 0.065d, Val.Null, 8d, default(Val)), 13159636d, J.A((Lib.Sin((j_732 * 0.38d)) * 1.2d), (2.72d + (Lib.Cos((j_732 * 0.38d)) * 0.5d)), (z_729 + 0.33d)));
} } }
} } }
_ = J.M(s_721, N.add, ref S[805], egg_8(1d, 0.5d, 1.6d, default(Val), default(Val), default(Val)), D_723, J.A(0d, 1.45d, (-0.1d)));
{ Arr t38 = (kept24 ??= J.It(J.A((-1d), 1d))); for (int it38 = 0; it38 < t38.n; it38++) { Val e_733 = t38.a[it38];
{ { double k_734 = 0d;
for (; (k_734 < 4d); k_734++) { { _ = J.M(s_721, N.add, ref S[806], egg_8(0.05d, 0.3d, 0.1d, Val.Null, 10d, default(Val)), 16747066d, J.A((J.N(e_733) * 1.14d), 1.95d, (0.55d - (k_734 * 0.42d))));
} } }
} } }
_ = J.M(s_721, N.add, ref S[807], tube_10(J.A(J.A(0d, 2.5d, (-1.8d)), J.A(0d, 2.9d, (-2.2d)), J.A(0d, 2.6d, (-2.5d))), J.A(0.14d, 0.12d, 0.06d), 10d, 0d, default(Val)), R_724);
_ = J.M(s_721, N.mesh, ref S[808], mat_720, b_719);
head_725 = grp_19(b_719, J.A(0d, 2.5d, 1.9d));
h_726 = J.New((Val)Sculpt_13);
_ = J.M(h_726, N.add, ref S[809], tube_10(J.A(J.A(0d, 0d, (-0.5d)), J.A(0d, 0.05d, 0.1d)), J.A(0.75d, 0.62d), 18d, 14d, J.F1((_162, t_735) => (Val)((1d + (0.05d * Lib.Sin((J.N(t_735) * 40d))))))), D_723);
_ = J.M(h_726, N.add, ref S[810], egg_8(0.7d, 0.72d, 0.78d, Val.Null, 30d, 2.7d), I_722, J.A(0d, 0.05d, 0.4d));
_ = J.M(h_726, N.add, ref S[811], egg_8(0.5d, 0.4d, 0.52d, Val.Null, 26d, 2.7d), D_723, J.A(0d, (-0.3d), 1.1d));
_ = J.M(h_726, N.add, ref S[812], egg_8(0.78d, 0.16d, 0.6d, Val.Null, 26d, 2.6d), D_723, J.A(0d, 0.62d, 0.45d), J.A(0.22d, 0d, 0d));
_ = J.M(h_726, N.add, ref S[813], egg_8(0.2d, 0.9d, 0.12d, Val.Null, 18d, 2.6d), R_724, J.A(0d, 0.28d, 1.14d), J.A((-0.35d), 0d, 0d));
_ = J.M(h_726, N.pair, ref S[814], J.F1((_163, e_736) => { _ = spiral_22(e_736, 0.98d, 5.2d, 0.4d, 0.8d, R_724, h_726, J.A((J.N(e_736) * 0.5d), 0.6d, 0.15d), J.A(0d, 0d, 0d));
_ = J.M(h_726, N.add, ref S[815], egg_8(0.07d, 0.07d, 0.07d, Val.Null, 8d, default(Val)), 16747066d, J.A((J.N(e_736) * 0.2d), (-0.32d), 1.6d));
{ Arr t39 = (kept25 ??= J.It(J.A(0.2d, (-0.15d)))); for (int it39 = 0; it39 < t39.n; it39++) { Val y_737 = t39.a[it39];
{ _ = J.M(h_726, N.add, ref S[816], egg_8(0.07d, 0.07d, 0.07d, Val.Null, 8d, default(Val)), 13159636d, J.A((J.N(e_736) * 0.7d), (J.N(y_737) - 0.1d), 0.6d));
} } }
return default(Val);
}));
_ = J.M(h_726, N.add, ref S[817], lathe_11(J.A(J.A(0.2d, (-0.03d)), J.A(0.26d, 0d), J.A(0.2d, 0.03d)), default(Val), 28d), 14729328d, J.A(0d, (-0.62d), 1.58d), J.A((Math.PI / 2d), 0d, 0d));
_ = J.M(h_726, N.mesh, ref S[818], mat_720, head_725);
Val legs_727 = J.M(J.A(J.A((-0.75d), (-1.2d)), J.A(0.75d, (-1.2d)), J.A((-0.75d), 1.2d), J.A(0.75d, 1.2d)), N.map, ref S[819], J.F1((_164, p164_0) => { Val x_738 = J.At(p164_0, 0d);
Val z_739 = J.At(p164_0, 1d);
Val g_740 = grp_19(b_719, J.A(x_738, 1.2d, z_739));
Val q_741 = J.New((Val)Sculpt_13);
_ = J.M(q_741, N.add, ref S[820], egg_8(0.42d, 0.45d, 0.45d, default(Val), default(Val), default(Val)), I_722, J.A(0d, 0.05d, 0d));
_ = J.M(q_741, N.add, ref S[821], tube_10(J.A(J.A(0d, 0d, 0d), J.A(0d, (-0.9d), 0d)), J.A(0.25d, 0.22d), 12d, 0d, default(Val)), D_723);
_ = J.M(q_741, N.add, ref S[822], egg_8(0.3d, 0.24d, 0.3d, default(Val), default(Val), default(Val)), R_724, J.A(0d, (-0.5d), 0d));
_ = J.M(q_741, N.add, ref S[823], lathe_11(J.A(J.A(0.01d, (-1.2d)), J.A(0.42d, (-1.18d)), J.A(0.42d, (-1.02d)), J.A(0.26d, (-0.75d))), default(Val), 28d), D_723);
_ = J.M(q_741, N.mesh, ref S[824], mat_720, g_740);
return g_740;
}));
return J.O(L18, head_725, legs_727, J.M(J.A((-1d), 1d), N.map, ref S[825], J.F1((_165, e_742) => glowEye_20(b_719, head_725, lidded_21(0.16d, e_742, 0.3d, 0.4d), 16756816d, J.A((J.N(e_742) * 0.42d), 0.2d, 1.05d), (J.N(e_742) * 0.35d)))));
}), J.F4((self166, mat_743, k_744, n_745, r_746) => { Val s_748 = default(Val);
Val T_749 = default(Val);
double F_750 = default(double);
Val g_747 = (Val)new Three.Group();
s_748 = J.New((Val)Sculpt_13);
T_749 = mix_14(15789256d, 5943488d);
F_750 = 15764074d;
_ = J.M(s_748, N.add, ref S[826], egg_8(J.N(r_746), (J.N(r_746) * 0.88d), (J.N(r_746) * 1.25d), Val.Null, 32d, default(Val)), J.F1((_167, v_751) => { double q_752 = (Lib.Sin((J.Xn(v_751, ref S[827]) * 7d)) * Lib.Sin(((J.Zn(v_751, ref S[828]) * 7d) + (J.Yn(v_751, ref S[829]) * 5d))));
return J.M(J.C(T_749, ((J.Yn(v_751, ref S[830]) / J.N(r_746)) + 0.75d)), N.lerp, ref S[831], C_4((Val)(2779784d)), ((J.Yn(v_751, ref S[833]) > 0d) ? (Lib.Max(0d, q_752) * 0.45d) : 0d));
}));
{ double i_753 = 0d;
for (; (i_753 < (J.T(k_744) ? 3d : 0d)); i_753++) { { _ = J.M(s_748, N.add, ref S[834], blade_12((Val)(((1.5d * (1d - ((J.N(k_744) / J.N(n_745)) * 0.45d))) - (i_753 * 0.2d))), 0.75d, (-0.35d), 0.35d), (J.T(i_753) ? 16035978d : F_750), J.A(0d, (J.N(r_746) * 0.72d), ((1d - i_753) * 0.55d)), J.A((-0.45d), ((Math.PI / 2d) * 0d), 0d), J.A(0.35d, 1d, 1.6d));
} } }
if (J.Eq(k_744, (Val)(2d))) { _ = J.M(s_748, N.pair, ref S[835], J.F1((_168, e_754) => { { double i_755 = 0d;
for (; (i_755 < 5d); i_755++) { { _ = J.M(s_748, N.add, ref S[836], blade_12((Val)((1.9d - (i_755 * 0.24d))), 0.55d, 0.15d, 0.35d), (J.T((i_755 % 2d)) ? 16035978d : F_750), J.A(((J.N(e_754) * J.N(r_746)) * 0.75d), (-0.1d), (0.2d - (i_755 * 0.16d))), J.A(((-0.35d) - (i_755 * 0.24d)), 0d, ((-J.N(e_754)) * 1.65d)));
} } }
return default(Val);
}));
}
if (J.Eq(k_744, (Val)((J.N(n_745) - 1d)))) { _ = J.M(s_748, N.pair, ref S[837], J.F1((_169, e_756) => { { double i_757 = 0d;
for (; (i_757 < 4d); i_757++) { { _ = J.M(s_748, N.add, ref S[838], blade_12((Val)((2.2d - (i_757 * 0.3d))), 0.6d, 0.1d, 0.35d), (J.T((i_757 % 2d)) ? 16035978d : F_750), J.A((J.N(e_756) * 0.1d), 0d, (-J.N(r_746))), J.A(((-Math.PI) / 2d), 0d, (J.N(e_756) * (0.25d + (i_757 * 0.3d)))));
} } }
return default(Val);
}));
}
if (J.Eq(k_744, (Val)(0d))) { _ = J.M(s_748, N.add, ref S[839], egg_8(1.05d, 0.62d, 1.35d, Val.Null, 30d, 2.4d), J.M(J.C(T_749, 0.95d), N.getHex, ref S[840]), J.A(0d, 0.12d, 1.35d));
_ = J.M(s_748, N.add, ref S[841], egg_8(0.95d, 0.3d, 1.2d, Val.Null, 28d, 2.4d), 15262908d, J.A(0d, (-0.62d), 1.2d), J.A(0.16d, 0d, 0d));
_ = J.M(s_748, N.add, ref S[842], egg_8(0.85d, 0.16d, 1.1d, default(Val), default(Val), default(Val)), 11029072d, J.A(0d, (-0.36d), 1.25d), J.A(0.08d, 0d, 0d));
_ = J.M(s_748, N.pair, ref S[843], J.F1((_170, e_758) => { { double i_759 = 0d;
for (; (i_759 < 6d); i_759++) { { _ = J.M(s_748, N.add, ref S[844], tube_10(J.A(J.A(0d, 0d, 0d), J.A(0d, (-0.3d), 0.03d)), J.A(0.085d, 0.01d), 6d, 0d, default(Val)), 16775920d, J.A((J.N(e_758) * (0.92d - ((i_759 * i_759) * 0.022d))), (-0.24d), (1.1d + (i_759 * 0.27d))));
} } }
_ = J.M(s_748, N.add, ref S[845], egg_8(0.14d, 0.1d, 0.12d, default(Val), default(Val), default(Val)), 2775664d, J.A((J.N(e_758) * 0.3d), 0.48d, 2.5d));
_ = J.M(s_748, N.add, ref S[846], tube_10(J.A(J.A((J.N(e_758) * 0.3d), 0.85d, 1.6d), J.A((J.N(e_758) * 0.72d), 0.98d, 1.3d), J.A((J.N(e_758) * 0.98d), 0.75d, 0.75d)), J.A(0.1d, 0.18d, 0.08d), 10d, 0d, default(Val)), 2779784d);
_ = J.M(s_748, N.add, ref S[847], tube_10(J.A(J.A((J.N(e_758) * 0.6d), 0.95d, 0.4d), J.A((J.N(e_758) * 0.95d), 1.7d, (-0.3d)), J.A((J.N(e_758) * 0.85d), 2.1d, (-1.3d))), J.A(0.24d, 0.16d, 0.01d), 12d, 0d, default(Val)), 16050372d);
{ double i_760 = 0d;
for (; (i_760 < 5d); i_760++) { { _ = J.M(s_748, N.add, ref S[848], blade_12((Val)((1.35d - (i_760 * 0.12d))), 0.5d, 0.2d, 0.35d), (J.T((i_760 % 2d)) ? 16035978d : F_750), J.A((J.N(e_758) * 1.2d), (0.35d - (i_760 * 0.24d)), 0.1d), J.A((-0.7d), 0d, ((-J.N(e_758)) * (0.9d + (i_760 * 0.35d)))));
} } }
_ = J.M(s_748, N.add, ref S[849], tube_10(J.A(J.A((J.N(e_758) * 0.75d), (-0.1d), 2.3d), J.A((J.N(e_758) * 1.4d), (-0.3d), 2.6d), J.A((J.N(e_758) * 1.8d), (-0.9d), 2d)), J.A(0.07d, 0.05d, 0.01d), 7d, 0d, default(Val)), F_750);
return default(Val);
}));
{ double i_761 = 0d;
for (; (i_761 < 4d); i_761++) { { _ = J.M(s_748, N.add, ref S[850], blade_12((Val)(1d), 0.5d, (-0.3d), 0.35d), F_750, J.A(0d, 1.05d, (0.5d - (i_761 * 0.4d))), J.A((-0.7d), 0d, 0d), J.A(0.35d, 1d, 1.4d));
} } }
}
_ = J.M(s_748, N.mesh, ref S[851], mat_743, g_747);
if (J.Eq(k_744, (Val)(0d))) { { Arr t40 = (kept26 ??= J.It(J.A((-1d), 1d))); for (int it40 = 0; it40 < t40.n; it40++) { Val e_762 = t40.a[it40];
{ _ = glowEye_20(g_747, g_747, lidded_21(0.24d, e_762, 0.3d, 0.35d), 16773792d, J.A((J.N(e_762) * 0.82d), 0.62d, 1.42d), (J.N(e_762) * 0.75d));
} } }
}
return g_747;
}), J.F3((self171, b_763, strawM_764, sackM_765) => { double wood_766 = default(double);
Val w_768 = default(Val);
Val Y_769 = default(Val);
Val st_770 = default(Val);
Val k_771 = default(Val);
Val J_772 = default(Val);
wood_766 = 9069122d;
Val woodM_767 = skin_7(default(Val));
w_768 = J.New((Val)Sculpt_13);
Y_769 = J.F1((_172, u_773) => J.C(mix_14(12101752d, 16777215d), ((J.Yn(u_773, ref S[852]) * 0.4d) + 0.65d)));
_ = J.M(w_768, N.add, ref S[853], tube_10(J.A(J.A(0d, 0d, 0d), J.A(0.06d, 1.6d, 0d), J.A(0d, 3.2d, 0d)), J.A(0.3d, 0.24d, 0.24d), 9d, 0d, default(Val)), wood_766);
_ = J.M(w_768, N.add, ref S[854], tube_10(J.A(J.A((-2.7d), 4.95d, 0d), J.A(0d, 5.1d, 0d), J.A(2.7d, 4.95d, 0d)), J.A(0.15d, 0.17d, 0.15d), 9d, 0d, default(Val)), wood_766);
_ = J.M(w_768, N.pair, ref S[855], J.F1((_173, e_774) => { { double k_775 = 0d;
for (; (k_775 < 4d); k_775++) { { _ = J.M(w_768, N.add, ref S[856], tube_10(J.A(J.A(0d, 0d, 0d), J.A((J.N(e_774) * 0.45d), ((k_775 - 1.5d) * 0.28d), 0.1d), J.A((J.N(e_774) * 0.9d), (((k_775 - 1.5d) * 0.42d) - 0.12d), 0.25d)), J.A(0.075d, 0.06d, 0.02d), 6d, 0d, default(Val)), wood_766, J.A((J.N(e_774) * 2.7d), 4.95d, 0d));
} } }
return default(Val);
}));
_ = J.M(w_768, N.add, ref S[857], lathe_11(J.A(J.A(0.75d, 0.1d), J.A(2.1d, (-0.08d)), J.A(2.2d, 0d), J.A(2.1d, 0.08d), J.A(1d, 0.22d), J.A(0.85d, 0.8d), J.A(0.55d, 1.45d), J.A(0.12d, 1.9d), J.A(0.01d, 1.9d)), J.F2((_174, v_776, a_777) => { double r_778 = Lib.Hypot(J.Xn(v_776, ref S[858]), J.Zn(v_776, ref S[859]));
if ((r_778 > 1d)) { _ = J.Set(v_776, N.y, ref S[861], (J.Yn(v_776, ref S[860]) + ((Lib.Sin(((J.N(a_777) * 3d) + 1d)) * 0.2d) * (r_778 - 1d))));
}
if ((J.Yn(v_776, ref S[863]) > 0.8d)) { _ = J.Set(v_776, N.x, ref S[866], (J.Xn(v_776, ref S[864]) + ((J.Yn(v_776, ref S[865]) - 0.8d) * 0.4d)));
}
return default(Val);
}), 48d), J.F1((_175, v_779) => ((((J.Yn(v_779, ref S[868]) > 0.2d) && (J.Yn(v_779, ref S[870]) < 0.52d)) && (Lib.Hypot(J.Xn(v_779, ref S[873]), J.Zn(v_779, ref S[874])) > 0.8d)) ? C_4((Val)(12077114d)) : C_4((Val)(6179382d)))), J.A(0d, 6.7d, 0d), J.A((-0.08d), 0d, 0.1d));
_ = J.M(w_768, N.add, ref S[875], blade_12((Val)(0.9d), 0.3d, 0.3d, 0.35d), 15790320d, J.A(0.85d, 7d, 0.3d), J.A(0d, 0d, (-0.5d)));
_ = J.M(w_768, N.mesh, ref S[876], woodM_767, b_763);
st_770 = J.New((Val)Sculpt_13);
_ = J.M(st_770, N.add, ref S[877], egg_8(1.1d, 1.5d, 1d, default(Val), default(Val), default(Val)), 11049064d, J.A(0d, 2.3d, 0d));
{ double k_780 = 0d;
for (; (k_780 < 4d); k_780++) { { _ = J.MN(st_770, N.shag, ref S[878], J.L(J.A(0d, (3.2d - (k_780 * 0.5d)), 0d), J.A((0.95d + (k_780 * 0.15d)), 0.5d, (0.9d + (k_780 * 0.14d))), 110d, 1.5d, 0.1d, Y_769, 0.92d, J.F1((_176, u_781) => (Val)((J.Yn(u_781, ref S[880]) < 0.5d))), (k_780 + 1d)));
} } }
_ = J.MN(st_770, N.shag, ref S[881], J.L(J.A(0d, 5.25d, 0d), J.A(0.75d, 0.25d, 0.7d), 80d, 0.6d, 0.07d, Y_769, 0.6d));
_ = J.M(st_770, N.pair, ref S[882], J.F1((_177, e_782) => J.MN(st_770, N.shag, ref S[883], J.L(J.A((J.N(e_782) * 2.45d), 4.95d, 0d), J.A(0.34d, 0.34d, 0.34d), 60d, 0.85d, 0.07d, Y_769, 0.5d))));
_ = J.MN(st_770, N.shag, ref S[884], J.L(J.A(0d, 6.55d, 0d), J.A(0.92d, 0.3d, 0.9d), 70d, 0.8d, 0.07d, Y_769, 0.85d, J.F1((_178, u_783) => (Val)((J.Zn(u_783, ref S[886]) < 0.55d)))));
_ = J.M(st_770, N.mesh, ref S[887], strawM_764, b_763);
k_771 = J.New((Val)Sculpt_13);
J_772 = mix_14(10126440d, 15785144d);
_ = J.M(k_771, N.add, ref S[888], lathe_11(J.A(J.A(1.25d, 3d), J.A(1.35d, 3.2d), J.A(1.2d, 4.2d), J.A(1.15d, 4.9d), J.A(0.7d, 5.25d), J.A(0.4d, 5.35d)), J.F3((_179, v_784, a_785, t_786) => { double q_787 = (1d + ((0.04d * Lib.Sin((J.N(a_785) * 8d))) * (1d - J.N(t_786))));
_ = J.Set(v_784, N.x, ref S[890], (J.Xn(v_784, ref S[889]) * q_787));
_ = J.Set(v_784, N.z, ref S[892], (J.Zn(v_784, ref S[891]) * q_787));
_ = J.Set(v_784, N.y, ref S[894], (J.Yn(v_784, ref S[893]) + ((Math.Pow((1d - J.N(t_786)), 4d) * Lib.Sin((J.N(a_785) * 9d))) * 0.16d)));
return default(Val);
}), 54d), J.F1((_180, v_788) => J.C(J_772, ((J.Yn(v_788, ref S[895]) - 3d) * 0.4d))));
_ = J.M(k_771, N.pair, ref S[896], J.F1((_181, e_789) => { _ = J.M(k_771, N.add, ref S[897], tube_10(J.A(J.A((J.N(e_789) * 0.9d), 5d, 0d), J.A((J.N(e_789) * 1.7d), 4.98d, 0d), J.A((J.N(e_789) * 2.4d), 4.9d, 0d)), J.A(0.48d, 0.46d, 0.5d), 16d, 0d, default(Val)), J.M(J.C(J_772, 0.75d), N.getHex, ref S[898]));
_ = J.M(k_771, N.add, ref S[899], egg_8(0.3d, 0.34d, 0.06d, Val.Null, 12d, 4d), ((J.N(e_789) > 0d) ? 12081738d : 5929626d), J.A((J.N(e_789) * 0.5d), 3.7d, 1.2d), J.A(0d, (J.N(e_789) * 0.35d), (J.N(e_789) * 0.2d)));
return default(Val);
}));
_ = J.M(k_771, N.add, ref S[900], egg_8(0.98d, 0.95d, 0.92d, J.F2((_182, v_790, u_791) => { double a_792 = Lib.Atan2(J.Xn(u_791, ref S[901]), J.Zn(u_791, ref S[902]));
if ((J.Yn(u_791, ref S[904]) < (-0.4d))) { double q_793 = (1d + (0.08d * Lib.Sin((a_792 * 10d))));
_ = J.Set(v_790, N.x, ref S[906], (J.Xn(v_790, ref S[905]) * q_793));
_ = J.Set(v_790, N.z, ref S[908], (J.Zn(v_790, ref S[907]) * q_793));
}
return default(Val);
}), 40d, default(Val)), J.M(J.C(J_772, 0.85d), N.getHex, ref S[909]), J.A(0d, 6.05d, 0d));
_ = J.M(k_771, N.add, ref S[910], tube_10(J.M((Val)J.A0().AddAll(Lib.Array(9d)), N.map, ref S[911], J.F2((_183, __794, i_795) => J.A(((J.N(i_795) - 4d) * 0.14d), ((5.66d - (Math.Abs((J.N(i_795) % 2d)) * 0.09d)) - ((1d - Math.Pow(((J.N(i_795) - 4d) / 4d), 2d)) * 0.1d)), (0.82d + ((1d - Math.Pow(((J.N(i_795) - 4d) / 4d), 2d)) * 0.12d))))), J.A(0.03d, 0.03d), 6d, 30d, default(Val)), 3811872d);
_ = J.M(k_771, N.add, ref S[912], tube_10(J.A(J.A(0d, 6.02d, 0.85d), J.A(0.04d, 5.98d, 1.2d), J.A((-0.02d), 6.05d, 1.5d)), J.A(0.13d, 0.09d, 0.02d), 9d, 0d, default(Val)), 15237690d);
_ = J.M(k_771, N.pair, ref S[913], J.F1((_184, e_796) => J.M(k_771, N.add, ref S[914], egg_8(0.27d, 0.27d, 0.07d, Val.Null, 16d, default(Val)), 3811872d, J.A((J.N(e_796) * 0.37d), 6.25d, 0.82d), J.A((-0.1d), (J.N(e_796) * 0.35d), 0d))));
_ = J.M(k_771, N.mesh, ref S[915], sackM_765, b_763);
{ Arr t41 = (kept27 ??= J.It(J.A((-1d), 1d))); for (int it41 = 0; it41 < t41.n; it41++) { Val e_797 = t41.a[it41];
{ _ = glowEye_20(b_763, b_763, lidded_21(0.19d, e_797, 0.3d, 0.35d), 16752704d, J.A((J.N(e_797) * 0.38d), 6.24d, 0.88d), (J.N(e_797) * 0.35d));
} } }
return default(Val);
}), J.F3((self185, w_798, ball_799, bellyM_800) => { Val A_801 = default(Val);
double K_802 = default(double);
Val s_805 = default(Val);
A_801 = mix_14(7236194d, 13156524d);
K_802 = 13146742d;
double M_803 = 8034890d;
Val mat_804 = skin_7(J.O(L7, 3d));
s_805 = J.New((Val)Sculpt_13);
_ = J.M(s_805, N.add, ref S[916], egg_8(1.75d, 1.7d, 2.3d, J.F1((_186, v_808) => { if ((J.Yn(v_808, ref S[918]) < 0d)) { _ = J.Set(v_808, N.y, ref S[920], (J.Yn(v_808, ref S[919]) * 0.25d));
}
return default(Val);
}), 36d, default(Val)), J.M(J.C(A_801, 0.2d), N.getHex, ref S[921]), J.A(0d, 0.6d, 0d));
{ double k_809 = 0d;
for (; (k_809 < 7d); k_809++) { { double r_811 = default(double);
double t_810 = ((k_809 - 3d) / 3d);
r_811 = (1.92d * Math.Sqrt((1d - ((t_810 * t_810) * 0.62d))));
_ = J.M(s_805, N.add, ref S[922], egg_8(r_811, r_811, 0.52d, J.F1((_187, v_812) => { if ((J.Yn(v_812, ref S[924]) < (-0.05d))) { _ = J.Set(v_812, N.y, ref S[925], (-0.05d));
}
double a_813 = Lib.Atan2(J.Xn(v_812, ref S[926]), J.Yn(v_812, ref S[927]));
_ = J.Set(v_812, N.x, ref S[929], (J.Xn(v_812, ref S[928]) * (1d + (0.025d * Lib.Cos((a_813 * 14d))))));
_ = J.Set(v_812, N.y, ref S[931], (J.Yn(v_812, ref S[930]) * (1d + (0.025d * Lib.Cos((a_813 * 14d))))));
return default(Val);
}), 40d, default(Val)), J.F1((_188, v_814) => J.C(A_801, ((0.3d + ((J.Yn(v_814, ref S[932]) / r_811) * 0.45d)) + (0.14d * Lib.Cos((Lib.Atan2(J.Xn(v_814, ref S[933]), J.Yn(v_814, ref S[934])) * 14d)))))), J.A(0d, 0.6d, (t_810 * 1.95d)), J.A((t_810 * 0.45d), 0d, 0d));
} } }
{ double k_815 = 0d;
for (; (k_815 < 5d); k_815++) { { _ = J.M(s_805, N.add, ref S[935], egg_8((0.34d + ((k_815 % 2d) * 0.16d)), 0.12d, 0.3d, default(Val), default(Val), default(Val)), M_803, J.A((Lib.Sin((k_815 * 2.2d)) * 0.8d), (2.25d - ((k_815 % 3d) * 0.12d)), ((k_815 - 2d) * 0.55d)), J.A(((k_815 - 2d) * 0.15d), 0d, ((-Lib.Sin((k_815 * 2.2d))) * 0.45d)));
} } }
_ = J.M(s_805, N.add, ref S[936], tube_10(J.A(J.A(0d, 0.85d, 1.7d), J.A(0d, 0.95d, 2.3d), J.A(0d, 0.78d, 2.9d), J.A(0d, 0.66d, 3.35d)), J.A(0.75d, 0.6d, 0.38d, 0.2d), 18d, 0d, default(Val)), K_802);
_ = J.M(s_805, N.add, ref S[937], egg_8(0.17d, 0.14d, 0.13d, default(Val), default(Val), default(Val)), 3810848d, J.A(0d, 0.72d, 3.42d));
_ = J.M(s_805, N.add, ref S[938], egg_8(0.52d, 0.16d, 0.62d, default(Val), default(Val), default(Val)), J.M(J.C(A_801, 0.7d), N.getHex, ref S[939]), J.A(0d, 1.42d, 2.3d), J.A(0.28d, 0d, 0d));
_ = J.M(s_805, N.pair, ref S[940], J.F1((_189, e_816) => { _ = J.M(s_805, N.add, ref S[941], egg_8(0.17d, 0.42d, 0.09d, default(Val), default(Val), default(Val)), K_802, J.A((J.N(e_816) * 0.46d), 1.72d, 2d), J.A((-0.35d), 0d, (J.N(e_816) * (-0.35d))));
_ = J.M(s_805, N.add, ref S[942], egg_8(0.1d, 0.3d, 0.06d, default(Val), default(Val), default(Val)), 15251616d, J.A((J.N(e_816) * 0.46d), 1.71d, 2.08d), J.A((-0.35d), 0d, (J.N(e_816) * (-0.35d))));
_ = J.M(s_805, N.add, ref S[943], egg_8(0.16d, 0.05d, 0.12d, default(Val), default(Val), default(Val)), 9070672d, J.A((J.N(e_816) * 0.36d), 1.27d, 2.68d), J.A(0.3d, (J.N(e_816) * 0.5d), (J.N(e_816) * (-0.35d))));
{ Arr t42 = (kept28 ??= J.It(J.A((-1.1d), 1.15d))); for (int it42 = 0; it42 < t42.n; it42++) { Val z_817 = t42.a[it42];
{ _ = J.M(s_805, N.add, ref S[944], tube_10(J.A(J.A((J.N(e_816) * 1.15d), 0.75d, z_817), J.A((J.N(e_816) * 1.42d), 0.4d, J.Add(z_817, (Val)(0.05d))), J.A((J.N(e_816) * 1.42d), 0.12d, J.Add(z_817, (Val)(0.12d)))), J.A(0.42d, 0.34d, 0.34d), 12d, 0d, default(Val)), K_802);
{ double k_818 = (-1d);
for (; (k_818 <= 1d); k_818++) { { _ = J.M(s_805, N.add, ref S[945], tube_10(J.A(J.A(0d, 0.05d, 0d), J.A(0d, 0.04d, 0.24d), J.A(0d, (-0.06d), 0.42d)), J.A(0.1d, 0.09d, 0.01d), 7d, 0d, default(Val)), 15787212d, J.A(((J.N(e_816) * 1.42d) + (k_818 * 0.18d)), 0.12d, J.Add(z_817, (Val)(0.3d))));
} } }
} } }
return default(Val);
}));
_ = J.M(s_805, N.add, ref S[946], tube_10(J.A(J.A(0d, 0.75d, (-1.9d)), J.A(0d, 0.6d, (-2.6d)), J.A(0.15d, 0.45d, (-3.3d)), J.A(0.45d, 0.5d, (-3.8d))), J.A(0.5d, 0.36d, 0.22d, 0.03d), 14d, 40d, J.F1((_190, t_819) => (Val)((1d + (0.1d * Lib.Sin((J.N(t_819) * 50d))))))), J.M(J.C(A_801, 0.6d), N.getHex, ref S[947]));
_ = J.M(s_805, N.mesh, ref S[948], mat_804, w_798);
Val be_806 = (Val)new Three.Mesh(egg_8(1.6d, 0.5d, 2d, default(Val), default(Val), default(Val)), bellyM_800);
_ = J.Set(J.Get(be_806, N.position, ref S[950]), N.y, ref S[951], 0.48d);
_ = J.Set(J.Get(be_806, N.userData, ref S[953]), N.crisp, ref S[954], true);
_ = J.M(w_798, N.add, ref S[955], be_806);
{ Arr t45 = (kept29 ??= J.It(J.A((-1d), 1d))); for (int it45 = 0; it45 < t45.n; it45++) { Val e_820 = t45.a[it45];
{ _ = glowEye_20(w_798, w_798, lidded_21(0.13d, e_820, 0.3d, 0.35d), 16760928d, J.A((J.N(e_820) * 0.38d), 1.12d, 2.76d), (J.N(e_820) * 0.6d));
} } }
Val b_807 = J.New((Val)Sculpt_13);
{ double k_821 = 0d;
for (; (k_821 < 9d); k_821++) { { double a_822 = ((k_821 / 9d) * Math.PI);
_ = J.M(b_807, N.add, ref S[956], egg_8(1.93d, 1.93d, 0.42d, J.F1((_191, v_823) => { double q_824 = Lib.Atan2(J.Xn(v_823, ref S[957]), J.Yn(v_823, ref S[958]));
_ = J.Set(v_823, N.x, ref S[960], (J.Xn(v_823, ref S[959]) * (1d + (0.02d * Lib.Cos((q_824 * 14d))))));
_ = J.Set(v_823, N.y, ref S[962], (J.Yn(v_823, ref S[961]) * (1d + (0.02d * Lib.Cos((q_824 * 14d))))));
return default(Val);
}), 34d, default(Val)), J.F1((_192, v_825) => J.C(A_801, ((0.5d + (0.2d * Lib.Cos((Lib.Atan2(J.Xn(v_825, ref S[963]), J.Yn(v_825, ref S[964])) * 14d)))) + (J.Zn(v_825, ref S[965]) * 0.3d)))), J.A(0d, 0d, 0d), J.A(0d, a_822, 0d));
} } }
{ double k_826 = 0d;
for (; (k_826 < 5d); k_826++) { { double y_827 = (0.5d - (k_826 * 0.2d));
double a_828 = (k_826 * 2.4d);
double h_829 = Math.Sqrt((1d - (y_827 * y_827)));
Val o_830 = (Val)new Three.Object3D();
_ = J.M(J.Get(o_830, N.position, ref S[966]), N.set, ref S[967], ((Lib.Cos(a_828) * h_829) * 1.9d), (y_827 * 1.9d), ((Lib.Sin(a_828) * h_829) * 1.9d));
_ = J.M(o_830, N.lookAt, ref S[968], 0d, 0d, 0d);
_ = J.M(o_830, N.updateMatrix, ref S[969]);
_ = J.M(b_807, N.put, ref S[970], egg_8(0.4d, 0.34d, 0.12d, default(Val), default(Val), default(Val)), M_803, J.Get(o_830, N.matrix, ref S[971]));
} } }
_ = J.M(b_807, N.mesh, ref S[972], mat_804, ball_799);
return default(Val);
}), J.F2((self193, g_831, iceMat_832) => { Val s_833 = default(Val);
Val R_834 = default(Val);
Val q_839 = default(Val);
Val Q_840 = default(Val);
s_833 = J.New((Val)Sculpt_13);
R_834 = mix_14(5004404d, 11058384d);
Val lump_835(Val k_842) => J.F2((_195, v_843, u_844) => { _ = J.M(v_843, N.multiplyScalar, ref S[973], ((1d + ((0.05d * Lib.Sin(J.N(J.Add((Val)((J.Xn(u_844, ref S[974]) * 5d)), k_842)))) * Lib.Sin(((J.Yn(u_844, ref S[975]) * 6d) + (J.N(k_842) * 2d))))) + (0.03d * Lib.Sin(J.N(J.Add((Val)((J.Zn(u_844, ref S[976]) * 9d)), k_842))))));
return default(Val);
});
Val add_836(Val r_845, Val p_846, Val k_847, Val c_848, Val rot_849) => J.M(s_833, N.add, ref S[977], J.CSN(egg_8_v, default(Val), J.A0().AddAll(r_845).Add(lump_835(k_847)).Add(26d).Add(2.6d)), (J.NN(out Val t46, c_848) ? t46 : J.F1((_197, v_850) => J.C(R_834, (((J.Yn(v_850, ref S[978]) / J.N(J.At(r_845, 1d))) * 0.4d) + 0.45d)))), p_846, rot_849);
_ = add_836(J.A(1.55d, 1.45d, 1.15d), J.A(0d, 3.35d, 0d), (Val)(1d), default(Val), default(Val));
_ = add_836(J.A(1.05d, 0.6d, 0.9d), J.A(0d, 2.1d, 0d), (Val)(4d), default(Val), default(Val));
_ = add_836(J.A(0.72d, 0.74d, 0.7d), J.A(0d, 5.05d, 0.25d), (Val)(2d), default(Val), default(Val));
_ = add_836(J.A(0.8d, 0.2d, 0.42d), J.A(0d, 5.42d, 0.6d), (Val)(3d), (Val)(6320780d), J.A(0.25d, 0d, 0d));
_ = J.M(s_833, N.add, ref S[979], egg_8(0.17d, 0.2d, 0.2d, default(Val), default(Val), default(Val)), 10137798d, J.A(0d, 4.98d, 0.96d));
_ = J.M(s_833, N.pair, ref S[980], J.F1((_198, e_851) => { _ = add_836(J.A(0.8d, 0.62d, 0.72d), J.A((J.N(e_851) * 1.62d), 4.25d, 0d), J.Add((Val)(5d), e_851), Val.Null, J.A(0d, 0d, (J.N(e_851) * (-0.3d))));
_ = add_836(J.A(0.48d, 0.85d, 0.5d), J.A((J.N(e_851) * 2.05d), 3.2d, 0.1d), J.Add((Val)(7d), e_851), default(Val), default(Val));
_ = add_836(J.A(0.66d, 0.72d, 0.62d), J.A((J.N(e_851) * 2.1d), 2.2d, 0.35d), J.Add((Val)(9d), e_851), default(Val), default(Val));
{ double k_852 = 0d;
for (; (k_852 < 3d); k_852++) { { _ = J.M(s_833, N.add, ref S[981], egg_8(0.2d, 0.32d, 0.22d, Val.Null, 14d, 2.6d), 8558254d, J.A(((J.N(e_851) * 2.1d) + ((k_852 - 1d) * 0.36d)), 1.62d, 0.6d), J.A(0.3d, 0d, 0d));
} } }
_ = add_836(J.A(0.62d, 0.95d, 0.62d), J.A((J.N(e_851) * 0.85d), 1.15d, 0d), J.Add((Val)(11d), e_851), default(Val), default(Val));
_ = add_836(J.A(0.78d, 0.34d, 0.95d), J.A((J.N(e_851) * 0.88d), 0.28d, 0.2d), J.Add((Val)(13d), e_851), default(Val), default(Val));
return default(Val);
}));
_ = J.MN(s_833, N.shag, ref S[982], J.L(J.A(0d, 4.72d, 0.55d), J.A(0.55d, 0.3d, 0.42d), 90d, 1.5d, 0.12d, 15792895d, 0.95d, J.F1((_199, u_853) => (Val)(((J.Yn(u_853, ref S[984]) < 0.2d) && (J.Zn(u_853, ref S[986]) > (-0.1d)))))));
_ = J.M(s_833, N.add, ref S[987], egg_8(0.4d, 0.05d, 0.05d, default(Val), default(Val), default(Val)), 2765896d, J.A(0d, 4.72d, 0.96d));
Val inner_837 = J.M(s_833, N.mesh, ref S[988], skin_7(default(Val)), g_831);
Val shell_838 = grp_19(g_831, default(Val));
q_839 = J.New((Val)Sculpt_13);
Q_840 = J.A(12577023d, 15005951d, 10147064d);
Val put_841(double r_854, double h_855, Val p_856, Val rot_857, double k_858) => J.M(q_839, N.add, ref S[989], shard_23(r_854, h_855, 0.32d), J.At(Q_840, (k_858 % 3d)), p_856, rot_857);
{ double k_859 = 0d;
for (; (k_859 < 13d); k_859++) { { double a_860 = ((k_859 / 13d) * TAU_5);
double y_861 = (2.9d + (((k_859 * 5d) % 4d) * 0.42d));
_ = put_841((0.34d + ((k_859 % 3d) * 0.1d)), (1.5d + (((k_859 * 3d) % 4d) * 0.34d)), J.A((Lib.Sin(a_860) * 1.15d), y_861, (Lib.Cos(a_860) * 0.85d)), J.A((Lib.Cos(a_860) * 1d), 0d, ((-Lib.Sin(a_860)) * 1d)), k_859);
} } }
_ = J.M(q_839, N.pair, ref S[990], J.F1((_201, e_862) => { { double k_863 = 0d;
for (; (k_863 < 4d); k_863++) { { _ = put_841(0.3d, (1.9d - (k_863 * 0.3d)), J.A((J.N(e_862) * (1.5d + (k_863 * 0.16d))), (4.5d - (k_863 * 0.1d)), (0.25d - (k_863 * 0.22d))), J.A(((-0.3d) + (k_863 * 0.05d)), 0d, (J.N(e_862) * ((-0.35d) - (k_863 * 0.26d)))), k_863);
} } }
{ double k_864 = 0d;
for (; (k_864 < 3d); k_864++) { { _ = put_841(0.22d, 1d, J.A((J.N(e_862) * 2.3d), (2.3d + (k_864 * 0.45d)), 0.1d), J.A(0d, 0d, (J.N(e_862) * ((-1.1d) + (k_864 * 0.1d)))), k_864);
} } }
_ = put_841(0.26d, 0.9d, J.A((J.N(e_862) * 0.95d), 1.5d, 0.45d), J.A(1.1d, 0d, 0d), 1d);
return default(Val);
}));
{ double k_865 = (-2d);
for (; (k_865 <= 2d); k_865++) { { _ = put_841(0.2d, (1.5d - (Math.Abs(k_865) * 0.32d)), J.A((k_865 * 0.27d), 5.5d, 0.25d), J.A((-0.12d), 0d, ((-k_865) * 0.22d)), (k_865 + 2d));
} } }
_ = J.M(q_839, N.mesh, ref S[991], iceMat_832, shell_838);
return J.O(L19, inner_837, shell_838, J.M(J.A((-1d), 1d), N.map, ref S[992], J.F1((_202, e_866) => glowEye_20(g_831, g_831, lidded_21(0.17d, e_866, 0.25d, 0.4d), 10158056d, J.A((J.N(e_866) * 0.32d), 5.14d, 0.86d), (J.N(e_866) * 0.3d)))));
}), J.F2((self203, g_867, mat_868) => { Val T_870 = default(Val);
Val st_872 = default(Val);
Val P_875 = default(Val);
Val s_869 = J.New((Val)Sculpt_13);
T_870 = mix_14(2902562d, 5933624d);
Val R_871 = rnd_6((Val)(9d));
_ = J.M(s_869, N.add, ref S[993], egg_8(2.7d, 2.1d, 2.7d, J.F2((_204, v_878, u_879) => { if ((J.Yn(v_878, ref S[995]) < 0d)) { _ = J.Set(v_878, N.y, ref S[997], (J.Yn(v_878, ref S[996]) * 0.1d));
}
_ = J.M(v_878, N.multiplyScalar, ref S[998], (1d + ((0.05d * Lib.Sin((J.Xn(u_879, ref S[999]) * 7d))) * Lib.Sin((J.Zn(u_879, ref S[1000]) * 6d)))));
return default(Val);
}), 30d, default(Val)), J.F1((_205, v_880) => J.C(T_870, (J.Yn(v_880, ref S[1001]) * 0.35d))));
{ double k_881 = 0d;
for (; (k_881 < 15d); k_881++) { { double a_882 = ((k_881 / 15d) * TAU_5);
double b_883 = ((a_882 + 0.9d) + (J.N(J.C(R_871)) * 0.8d));
double h_884 = (1.5d + (J.N(J.C(R_871)) * 1.5d));
Val pts_885 = J.A(J.A((Lib.Sin(a_882) * 3.1d), 0d, (Lib.Cos(a_882) * 3.1d)), J.A((Lib.Sin(((a_882 + b_883) / 2d)) * 2.95d), (h_884 * 0.85d), (Lib.Cos(((a_882 + b_883) / 2d)) * 2.95d)), J.A((Lib.Sin(b_883) * 2.1d), (h_884 + 0.35d), (Lib.Cos(b_883) * 2.1d)), J.A((Lib.Sin((b_883 + 0.6d)) * 1d), (h_884 + 0.5d), (Lib.Cos((b_883 + 0.6d)) * 1d)));
Val cv_886 = (Val)new Three.CatmullRomCurve3(J.M(pts_885, N.map, ref S[1002], J.F1((_206, q_887) => J.CSN(V_3_v, default(Val), J.A0().AddAll(q_887)))));
_ = J.M(s_869, N.add, ref S[1003], tube_10(pts_885, J.A(0.24d, 0.22d, 0.17d, 0.08d), 9d, 22d, default(Val)), (J.T((k_881 % 3d)) ? 5913156d : 4872752d));
{ double j_888 = 0d;
for (; (j_888 < 6d); j_888++) { { Val c_889 = J.M(cv_886, N.getPoint, ref S[1004], (0.08d + (j_888 * 0.15d)));
Val n_890 = J.M(V_3(J.X(c_889, ref S[1005]), (Val)(1.2d), J.Z(c_889, ref S[1006])), N.normalize, ref S[1007]);
Val o_891 = (Val)new Three.Object3D();
_ = J.M(J.Get(o_891, N.position, ref S[1008]), N.copy, ref S[1009], c_889);
_ = J.M(J.Get(o_891, N.quaternion, ref S[1010]), N.setFromUnitVectors, ref S[1011], V_3((Val)(0d), (Val)(1d), (Val)(0d)), n_890);
_ = J.M(o_891, N.updateMatrix, ref S[1012]);
_ = J.M(s_869, N.put, ref S[1013], tube_10(J.A(J.A(0d, 0d, 0d), J.A(0.02d, 0.4d, 0d), J.A(0.14d, 0.72d, 0d)), J.A(0.13d, 0.08d, 0.005d), 6d, 6d, default(Val)), 13148304d, J.Get(o_891, N.matrix, ref S[1014]));
} } }
if (J.T((k_881 % 2d))) { _ = J.M(s_869, N.add, ref S[1015], blade_12((Val)(0.9d), 0.55d, 0.3d, 0.35d), 6986300d, J.At(pts_885, 1d), J.A(0.9d, a_882, 0d));
}
} } }
_ = J.M(s_869, N.mesh, ref S[1016], mat_868, g_867);
st_872 = J.New((Val)Sculpt_13);
_ = J.M(st_872, N.add, ref S[1017], tube_10(J.A(J.A(0d, 1.6d, 0d), J.A(0.3d, 3.2d, 0.1d), J.A((-0.12d), 5d, 0d), J.A(0d, 6.9d, 0d)), J.A(0.85d, 0.6d, 0.46d, 0.55d), 16d, 34d, default(Val)), J.F1((_207, v_892) => J.C(T_870, (J.Yn(v_892, ref S[1018]) * 0.13d))));
{ double k_893 = 0d;
for (; (k_893 < 9d); k_893++) { { double y_894 = (2.6d + (k_893 * 0.45d));
double a_895 = (k_893 * 2.4d);
_ = J.M(st_872, N.add, ref S[1019], tube_10(J.A(J.A(0d, 0d, 0d), J.A(0d, 0.12d, 0.34d), J.A(0d, 0.02d, 0.62d)), J.A(0.13d, 0.08d, 0.005d), 6d, 6d, default(Val)), 13148304d, J.A(((Lib.Sin(a_895) * 0.4d) + 0.08d), y_894, (Lib.Cos(a_895) * 0.4d)), J.A(0d, a_895, 0d));
} } }
_ = J.M(st_872, N.pair, ref S[1020], J.F1((_208, e_896) => { _ = J.M(st_872, N.add, ref S[1021], blade_12((Val)(2.6d), 1.1d, 0.35d, 0.35d), 5937722d, J.A((J.N(e_896) * 0.2d), 4.2d, 0d), J.A(0.2d, 0d, ((-J.N(e_896)) * 1.15d)));
_ = J.M(st_872, N.add, ref S[1022], blade_12((Val)(1.8d), 0.8d, 0.3d, 0.35d), 6990914d, J.A((J.N(e_896) * 0.1d), 5.2d, 0.1d), J.A(0.7d, 0d, ((-J.N(e_896)) * 0.9d)));
return default(Val);
}));
{ double k_897 = 0d;
for (; (k_897 < 6d); k_897++) { { _ = J.M(st_872, N.add, ref S[1023], blade_12((Val)(1.35d), 0.7d, 0.5d, 0.35d), 5937722d, J.A(0d, 6.75d, 0d), J.A(1.15d, ((k_897 / 6d) * TAU_5), 0d));
} } }
Val stem_873 = J.M(st_872, N.mesh, ref S[1024], skin_7(default(Val)), g_867);
Val head_874 = grp_19(g_867, J.A(0d, 7d, 0d));
P_875 = mix_14(9049152d, 16738962d);
Val pet_876(double len_898, double w_899, double curl_900) { Val G_901 = (Val)new Three.SphereGeometry(1d, 16d, 12d);
Val p_902 = J.Get(J.Get(G_901, N.attributes, ref S[1025]), N.position, ref S[1026]);
{ double i_903 = 0d;
for (; (i_903 < J.N(J.Get(p_902, N.count, ref S[1028]))); i_903++) { { double x_904 = J.N(J.M(p_902, N.getX, ref S[1029], i_903));
double y_905 = J.N(J.M(p_902, N.getY, ref S[1030], i_903));
double z_906 = J.N(J.M(p_902, N.getZ, ref S[1031], i_903));
double t_907 = ((y_905 + 1d) / 2d);
_ = J.M(p_902, N.setXYZ, ref S[1032], i_903, ((x_904 * w_899) * (0.55d + (0.6d * Lib.Sin((t_907 * 2.4d))))), (t_907 * len_898), (((z_906 * 0.09d) - (((x_904 * x_904) * w_899) * 0.55d)) + ((t_907 > 0.72d) ? ((Math.Pow((t_907 - 0.72d), 2d) * curl_900) * 9d) : 0d)));
} } }
_ = J.M(G_901, N.computeVertexNormals, ref S[1033]);
return G_901;
}
Val petals_877 = J.A();
{ double i_908 = 0d;
for (; (i_908 < 6d); i_908++) { { Val piv_909 = grp_19(head_874, default(Val));
_ = J.Set(J.Get(piv_909, N.rotation, ref S[1035]), N.y, ref S[1036], ((i_908 / 6d) * TAU_5));
Val hold_910 = grp_19(piv_909, default(Val));
Val q_911 = J.New((Val)Sculpt_13);
_ = J.M(q_911, N.add, ref S[1037], pet_876(3d, 1.15d, 0.8d), J.F1((_210, v_912) => J.C(P_875, (J.Yn(v_912, ref S[1038]) / 3d))), J.A(0d, 0d, 0.72d), J.A((-0.22d), 0d, 0d));
_ = J.M(q_911, N.add, ref S[1039], pet_876(2.6d, 0.95d, 0.5d), J.F1((_211, v_913) => J.C(P_875, ((J.Yn(v_913, ref S[1040]) / 3d) - 0.1d))), J.A(0d, 0d, 0.45d), J.A((-0.14d), 0.5d, 0d));
_ = J.M(q_911, N.mesh, ref S[1041], mat_868, hold_910);
_ = J.M(petals_877, N.push, ref S[1042], hold_910);
} } }
return J.O(L20, stem_873, head_874, petals_877);
}), J.F2((self212, g_914, mat_915) => { Val s_916 = default(Val);
double rock_917 = default(double);
Val w_920 = default(Val);
Val cr_922 = default(Val);
s_916 = J.New((Val)Sculpt_13);
rock_917 = 6969996d;
Val legs_918 = J.M(J.A((-1d), 1d), N.map, ref S[1043], J.F1((_213, e_924) => { Val h_925 = grp_19(g_914, J.A((J.N(e_924) * 1d), 2.4d, 0d));
Val q_926 = J.New((Val)Sculpt_13);
_ = J.M(q_926, N.add, ref S[1044], egg_8(0.58d, 0.6d, 0.58d, Val.Null, 20d, 2.7d), rock_917, J.A(0d, (-0.35d), 0d));
_ = J.M(q_926, N.add, ref S[1045], egg_8(0.66d, 0.75d, 0.68d, J.F1((_214, v_928) => { _ = J.Set(v_928, N.x, ref S[1048], (J.Xn(v_928, ref S[1046]) * (1d - (J.Yn(v_928, ref S[1047]) * 0.25d))));
_ = J.Set(v_928, N.z, ref S[1051], (J.Zn(v_928, ref S[1049]) * (1d - (J.Yn(v_928, ref S[1050]) * 0.25d))));
return default(Val);
}), 22d, 3d), 5917818d, J.A(0d, (-1.45d), 0.05d));
_ = J.M(q_926, N.add, ref S[1052], egg_8(0.74d, 0.28d, 0.92d, Val.Null, 22d, 3d), 8022684d, J.A(0d, (-2.12d), 0.16d));
_ = J.M(q_926, N.mesh, ref S[1053], skin_7(default(Val)), h_925);
Val c_927 = J.New((Val)Sculpt_13);
_ = J.M(c_927, N.add, ref S[1054], shard_23(0.2d, 0.8d, 0.32d), 16777215d, J.A((J.N(e_924) * 0.35d), (-1d), 0.25d), J.A(0.2d, 0d, (J.N(e_924) * (-0.9d))));
_ = J.M(c_927, N.add, ref S[1055], shard_23(0.15d, 0.6d, 0.32d), 14737663d, J.A((J.N(e_924) * 0.4d), (-1.35d), 0d), J.A((-0.2d), 0d, (J.N(e_924) * (-1.1d))));
_ = J.M(c_927, N.mesh, ref S[1056], mat_915, h_925);
return h_925;
}));
Val body_919 = J.New((Val)Sculpt_13);
w_920 = J.A(16777215d, 15132415d, 16182015d);
{ double k_929 = 0d;
for (; (k_929 < 16d); k_929++) { { double y_930 = (1d - ((2d * (k_929 + 0.5d)) / 16d));
double a_931 = (k_929 * 2.4d);
double h_932 = Math.Sqrt((1d - (y_930 * y_930)));
Val o_933 = (Val)new Three.Object3D();
_ = J.M(J.Get(o_933, N.position, ref S[1057]), N.set, ref S[1058], ((Lib.Cos(a_931) * h_932) * 0.5d), (y_930 * 0.6d), ((Lib.Sin(a_931) * h_932) * 0.5d));
_ = J.M(J.Get(o_933, N.quaternion, ref S[1059]), N.setFromUnitVectors, ref S[1060], V_3((Val)(0d), (Val)(1d), (Val)(0d)), J.M(V_3((Val)((Lib.Cos(a_931) * h_932)), (Val)((y_930 * 1.25d)), (Val)((Lib.Sin(a_931) * h_932))), N.normalize, ref S[1061]));
_ = J.M(o_933, N.updateMatrix, ref S[1062]);
_ = J.M(body_919, N.put, ref S[1063], shard_23(0.62d, (1.5d + ((k_929 % 3d) * 0.32d)), 0.32d), J.At(w_920, (k_929 % 3d)), J.Get(o_933, N.matrix, ref S[1064]));
} } }
Val bm_921 = J.M(body_919, N.mesh, ref S[1065], mat_915, g_914, J.A(0d, 4.35d, 0d));
_ = J.M(s_916, N.add, ref S[1066], egg_8(1.05d, 0.5d, 0.85d, Val.Null, 24d, 3d), rock_917, J.A(0d, 2.65d, 0d));
_ = J.M(s_916, N.pair, ref S[1067], J.F1((_215, e_934) => J.M(s_916, N.add, ref S[1068], egg_8(0.7d, 0.55d, 0.65d, Val.Null, 22d, 2.8d), rock_917, J.A((J.N(e_934) * 1.95d), 5.45d, 0d), J.A(0d, 0d, (J.N(e_934) * (-0.3d))))));
_ = J.M(s_916, N.add, ref S[1069], egg_8(0.82d, 0.75d, 0.75d, J.F1((_216, v_935) => { _ = J.Set(v_935, N.x, ref S[1072], (J.Xn(v_935, ref S[1070]) * (1d + (J.Yn(v_935, ref S[1071]) * 0.16d))));
return default(Val);
}), 26d, 3d), rock_917, J.A(0d, 6.85d, 0.1d));
_ = J.M(s_916, N.add, ref S[1073], egg_8(0.9d, 0.2d, 0.55d, Val.Null, 22d, 3d), 5917818d, J.A(0d, 7.28d, 0.42d), J.A(0.2d, 0d, 0d));
_ = J.M(s_916, N.add, ref S[1074], egg_8(0.62d, 0.22d, 0.5d, Val.Null, 22d, 3d), 8022684d, J.A(0d, 6.3d, 0.42d));
_ = J.M(s_916, N.mesh, ref S[1075], skin_7(default(Val)), g_914);
cr_922 = J.New((Val)Sculpt_13);
{ double k_936 = (-2d);
for (; (k_936 <= 2d); k_936++) { { _ = J.M(cr_922, N.add, ref S[1076], shard_23(0.24d, (1.35d - (Math.Abs(k_936) * 0.3d)), 0.32d), J.At(w_920, ((k_936 + 2d) % 3d)), J.A((k_936 * 0.33d), 7.35d, (-0.05d)), J.A((-0.15d), 0d, ((-k_936) * 0.2d)));
} } }
_ = J.M(cr_922, N.pair, ref S[1077], J.F1((_217, e_937) => { { double k_938 = 0d;
for (; (k_938 < 3d); k_938++) { { _ = J.M(cr_922, N.add, ref S[1078], shard_23(0.24d, (1.1d - (k_938 * 0.2d)), 0.32d), J.At(w_920, k_938), J.A((J.N(e_937) * (1.75d + (k_938 * 0.28d))), (5.75d - (k_938 * 0.12d)), ((-0.1d) + (k_938 * 0.1d))), J.A(0d, 0d, (J.N(e_937) * ((-0.25d) - (k_938 * 0.32d)))));
} } }
return default(Val);
}));
_ = J.M(cr_922, N.mesh, ref S[1079], mat_915, g_914);
Val arms_923 = J.M(J.A((-1d), 1d), N.map, ref S[1080], J.F1((_218, e_939) => { Val h_940 = grp_19(g_914, J.A((J.N(e_939) * 2.1d), 5.2d, 0d));
Val q_941 = J.New((Val)Sculpt_13);
_ = J.M(q_941, N.add, ref S[1081], tube_10(J.A(J.A(0d, 0d, 0d), J.A((J.N(e_939) * 0.15d), (-0.9d), 0d)), J.A(0.36d, 0.32d), 10d, 0d, default(Val)), 5917818d);
_ = J.M(q_941, N.add, ref S[1082], egg_8(0.55d, 0.8d, 0.55d, Val.Null, 22d, 2.8d), rock_917, J.A((J.N(e_939) * 0.16d), (-1.55d), 0.05d));
_ = J.M(q_941, N.add, ref S[1083], egg_8(0.6d, 0.45d, 0.6d, Val.Null, 22d, 3d), 8022684d, J.A((J.N(e_939) * 0.16d), (-2.4d), 0.15d));
_ = J.M(q_941, N.mesh, ref S[1084], skin_7(default(Val)), h_940);
Val c_942 = J.New((Val)Sculpt_13);
{ double k_943 = 0d;
for (; (k_943 < 3d); k_943++) { { _ = J.M(c_942, N.add, ref S[1085], shard_23(0.17d, 0.85d, 0.32d), J.At(w_920, k_943), J.A(((J.N(e_939) * 0.16d) + ((k_943 - 1d) * 0.34d)), (-2.6d), 0.3d), J.A(2.5d, 0d, 0d));
} } }
_ = J.M(c_942, N.add, ref S[1086], shard_23(0.22d, 0.9d, 0.32d), J.At(w_920, 0d), J.A((J.N(e_939) * 0.55d), (-1.5d), 0d), J.A(0d, 0d, (J.N(e_939) * (-0.9d))));
_ = J.M(c_942, N.mesh, ref S[1087], mat_915, h_940);
return h_940;
}));
return J.O(L21, legs_918, arms_923, bm_921);
}), J.F2((self219, b_944, bellyM_945) => { Val s_946 = default(Val);
Val S_947 = default(Val);
double W_948 = default(double);
s_946 = J.New((Val)Sculpt_13);
S_947 = mix_14(5136934d, 10137674d);
W_948 = 12630106d;
Val R_949 = rnd_6((Val)(6d));
_ = J.M(s_946, N.add, ref S[1088], egg_8(1.9d, 1.3d, 1.7d, J.F2((_220, v_954, u_955) => { if ((J.Yn(u_955, ref S[1090]) < 0d)) { _ = J.Set(v_954, N.y, ref S[1092], (J.Yn(v_954, ref S[1091]) * 0.8d));
}
_ = J.M(v_954, N.multiplyScalar, ref S[1093], (1d + ((0.012d * Lib.Sin((J.Xn(u_955, ref S[1094]) * 21d))) * Lib.Sin((J.Zn(u_955, ref S[1095]) * 19d)))));
return default(Val);
}), 40d, default(Val)), J.F1((_221, v_956) => J.C(S_947, ((J.Yn(v_956, ref S[1096]) * 0.4d) + 0.45d))), J.A(0d, 1.2d, 0d));
{ double k_957 = 0d;
for (; (k_957 < 34d); k_957++) { { double a_958 = (J.N(J.C(R_949)) * TAU_5);
double y_959 = (0.1d + (J.N(J.C(R_949)) * 0.75d));
double h_960 = Math.Sqrt((1d - (y_959 * y_959)));
double r_961 = (0.07d + (J.N(J.C(R_949)) * 0.13d));
if (((Lib.Cos(a_958) * h_960) > 0.62d)) { continue;
}
_ = J.M(s_946, N.add, ref S[1097], egg_8(r_961, r_961, r_961, Val.Null, 10d, default(Val)), (J.T((k_957 % 3d)) ? W_948 : 6979120d), J.A(((Lib.Sin(a_958) * h_960) * 1.86d), (1.2d + (y_959 * 1.27d)), ((Lib.Cos(a_958) * h_960) * 1.66d)));
} } }
_ = J.M(s_946, N.add, ref S[1098], tube_10(J.A(J.A((-1.55d), 1.42d, 0.95d), J.A((-0.8d), 1.2d, 1.56d), J.A(0d, 1.26d, 1.72d), J.A(0.8d, 1.2d, 1.56d), J.A(1.55d, 1.42d, 0.95d)), J.A(0.03d, 0.075d, 0.07d, 0.075d, 0.03d), 8d, 30d, default(Val)), 3818520d);
_ = J.M(s_946, N.pair, ref S[1099], J.F1((_222, e_962) => { _ = J.M(s_946, N.add, ref S[1100], egg_8(0.5d, 0.5d, 0.48d, default(Val), default(Val), default(Val)), J.F1((_223, v_963) => J.C(S_947, (J.Yn(v_963, ref S[1101]) + 0.6d))), J.A((J.N(e_962) * 0.78d), 2.22d, 0.9d));
_ = J.M(s_946, N.add, ref S[1102], egg_8(0.06d, 0.045d, 0.04d, Val.Null, 8d, default(Val)), 2764816d, J.A((J.N(e_962) * 0.17d), 1.72d, 1.62d));
_ = J.M(s_946, N.add, ref S[1103], egg_8(0.72d, 0.62d, 0.95d, default(Val), default(Val), default(Val)), J.M(J.C(S_947, 0.45d), N.getHex, ref S[1104]), J.A((J.N(e_962) * 1.55d), 0.62d, (-0.55d)), J.A(0d, (J.N(e_962) * 0.3d), 0d));
_ = J.M(s_946, N.add, ref S[1105], tube_10(J.A(J.A((J.N(e_962) * 1.2d), 1d, 0.9d), J.A((J.N(e_962) * 1.62d), 0.7d, 1.15d), J.A((J.N(e_962) * 1.55d), 0.2d, 1.35d)), J.A(0.36d, 0.32d, 0.26d), 12d, 0d, default(Val)), J.M(J.C(S_947, 0.5d), N.getHex, ref S[1106]));
{ Arr t49 = (kept30 ??= J.It(J.A(J.A(1.55d, 1.5d, 0d), J.A(1.85d, (-0.2d), 0.5d)))); for (int it49 = 0; it49 < t49.n; it49++) { Val x_964 = J.At(t49.a[it49], 0d);
Val z_965 = J.At(t49.a[it49], 1d);
Val a_966 = J.At(t49.a[it49], 2d);
{ { double k_967 = (-1d);
for (; (k_967 <= 1d); k_967++) { { _ = J.M(s_946, N.add, ref S[1107], tube_10(J.A(J.A((J.N(e_962) * J.N(x_964)), 0.14d, z_965), J.A(((J.N(e_962) * J.N(x_964)) + (Lib.Sin(((J.N(e_962) * J.N(a_966)) + (k_967 * 0.5d))) * 0.4d)), 0.12d, J.Add(z_965, (Val)((Lib.Cos((k_967 * 0.5d)) * 0.45d))))), J.A(0.14d, 0.09d), 8d, 0d, default(Val)), J.M(J.C(S_947, 0.6d), N.getHex, ref S[1108]));
_ = J.M(s_946, N.add, ref S[1109], egg_8(0.14d, 0.09d, 0.14d, Val.Null, 10d, default(Val)), W_948, J.A(((J.N(e_962) * J.N(x_964)) + (Lib.Sin(((J.N(e_962) * J.N(a_966)) + (k_967 * 0.5d))) * 0.48d)), 0.1d, J.Add(z_965, (Val)((Lib.Cos((k_967 * 0.5d)) * 0.52d)))));
} } }
} } }
return default(Val);
}));
_ = J.M(s_946, N.mesh, ref S[1110], skin_7(default(Val)), b_944);
Val be_950 = (Val)new Three.Mesh(egg_8(1.55d, 0.8d, 1.45d, default(Val), default(Val), default(Val)), bellyM_945);
_ = J.M(J.Get(be_950, N.position, ref S[1111]), N.set, ref S[1112], 0d, 0.82d, 0.22d);
_ = J.Set(J.Get(be_950, N.userData, ref S[1114]), N.crisp, ref S[1115], true);
_ = J.M(b_944, N.add, ref S[1116], be_950);
Val a_951 = J.New((Val)Sculpt_13);
double I_952 = 6974584d;
double D_953 = 4474447d;
_ = J.M(a_951, N.add, ref S[1117], egg_8(0.95d, 0.26d, 0.5d, Val.Null, 28d, 5d), I_952, J.A(0d, 2.95d, (-0.35d)));
_ = J.M(a_951, N.add, ref S[1118], egg_8(0.5d, 0.3d, 0.36d, Val.Null, 22d, 4d), D_953, J.A(0d, 2.58d, (-0.35d)));
_ = J.M(a_951, N.add, ref S[1119], egg_8(0.78d, 0.14d, 0.52d, Val.Null, 24d, 4d), D_953, J.A(0d, 2.36d, (-0.35d)));
_ = J.M(a_951, N.add, ref S[1120], tube_10(J.A(J.A(0.8d, 2.98d, (-0.35d)), J.A(1.35d, 3d, (-0.35d)), J.A(1.75d, 3.08d, (-0.35d))), J.A(0.24d, 0.16d, 0.02d), 12d, 0d, default(Val)), I_952);
_ = J.M(a_951, N.add, ref S[1121], tube_10(J.A(J.A((-1.2d), 1.9d, (-0.6d)), J.A((-0.6d), 2.42d, (-0.35d)), J.A(0d, 2.52d, (-0.3d)), J.A(0.6d, 2.42d, (-0.35d)), J.A(1.2d, 1.9d, (-0.6d))), J.A(0.09d, 0.09d, 0.09d), 8d, 24d, J.F1((_224, t_968) => (Val)((1d + (0.25d * Lib.Sin((J.N(t_968) * 90d))))))), 9075296d);
_ = J.M(a_951, N.mesh, ref S[1122], skin_7(default(Val)), b_944);
{ Arr t51 = (kept31 ??= J.It(J.A((-1d), 1d))); for (int it51 = 0; it51 < t51.n; it51++) { Val e_969 = t51.a[it51];
{ Val q_970 = glowEye_20(b_944, b_944, lidded_21(0.3d, e_969, 0.35d, 0.2d), 16765024d, J.A((J.N(e_969) * 0.86d), 2.3d, 1.26d), (J.N(e_969) * 0.35d));
_ = glowEye_20(b_944, q_970, egg_8(0.2d, 0.065d, 0.05d, Val.Null, 12d, default(Val)), 2759688d, J.A(0d, (-0.02d), 0.13d), 0d);
} } }
return default(Val);
}), J.F2((self225, g_971, nk_972) => { Val s_973 = default(Val);
Val L_974 = default(Val);
double D_975 = default(double);
Val n_977 = default(Val);
s_973 = J.New((Val)Sculpt_13);
L_974 = mix_14(7630988d, 13157594d);
D_975 = 5920366d;
double M_976 = 6982226d;
_ = J.M(s_973, N.add, ref S[1123], egg_8(1.1d, 1d, 2d, J.F2((_226, v_979, u_980) => { if ((J.Zn(u_980, ref S[1125]) > 0.2d)) { _ = J.Set(v_979, N.y, ref S[1128], (J.Yn(v_979, ref S[1126]) * (1d + ((J.Zn(u_980, ref S[1127]) - 0.2d) * 0.22d))));
_ = J.Set(v_979, N.x, ref S[1130], (J.Xn(v_979, ref S[1129]) * 1.06d));
}
if ((J.Yn(u_980, ref S[1132]) < 0d)) { _ = J.Set(v_979, N.y, ref S[1134], (J.Yn(v_979, ref S[1133]) * 0.86d));
}
return default(Val);
}), 34d, 2.3d), J.F1((_227, v_981) => J.C(L_974, ((J.Yn(v_981, ref S[1135]) * 0.5d) + 0.45d))), J.A(0d, 2.4d, 0d));
_ = J.M(s_973, N.pair, ref S[1136], J.F1((_228, e_982) => { { Arr t52 = (kept32 ??= J.It(J.A(J.A(0.75d, 0.5d), J.A((-0.95d), 0.42d)))); for (int it52 = 0; it52 < t52.n; it52++) { Val z_983 = J.At(t52.a[it52], 0d);
Val r_984 = J.At(t52.a[it52], 1d);
{ _ = J.M(s_973, N.add, ref S[1137], tube_10(J.M((Val)J.A0().AddAll(Lib.Array(16d)), N.map, ref S[1138], J.F2((_229, __985, i_986) => { double a_987 = (J.N(i_986) * 0.72d);
double q_988 = (J.N(r_984) * (1d - (J.N(i_986) / 17d)));
double y_989 = (Lib.Sin(a_987) * q_988);
Val zz_990 = J.Add(z_983, (Val)((Lib.Cos(a_987) * q_988)));
return J.A((J.N(e_982) * ((1.07d * Math.Sqrt(Lib.Max(0.05d, ((1d - Math.Pow((y_989 / 1.02d), 2d)) - (Math.Pow((J.N(zz_990) / 2.1d), 2d) * 0.75d))))) + 0.02d)), (2.45d + y_989), zz_990);
})), J.A(0.05d, 0.045d, 0.03d), 6d, 60d, default(Val)), 5130872d);
} } }
return default(Val);
}));
{ Arr t53 = (kept33 ??= J.It(J.A(J.A((-0.62d), (-1.25d)), J.A(0.62d, (-1.25d)), J.A((-0.62d), 1.15d), J.A(0.62d, 1.15d)))); for (int it53 = 0; it53 < t53.n; it53++) { Val x_991 = J.At(t53.a[it53], 0d);
Val z_992 = J.At(t53.a[it53], 1d);
{ _ = J.M(s_973, N.add, ref S[1139], tube_10(J.A(J.A(x_991, 2.3d, z_992), J.A((J.N(x_991) * 1.08d), 1.25d, J.Add(z_992, (Val)(((J.N(z_992) < 0d) ? (-0.14d) : 0.08d)))), J.A((J.N(x_991) * 1.05d), 0.3d, z_992)), J.A(0.46d, 0.22d, 0.19d), 12d, 0d, default(Val)), J.M(J.C(L_974, 0.35d), N.getHex, ref S[1140]));
_ = J.M(s_973, N.add, ref S[1141], egg_8(0.26d, 0.2d, 0.32d, J.F1((_230, v_993) => { _ = J.Set(v_993, N.y, ref S[1143], Lib.Max(J.Yn(v_993, ref S[1142]), (-0.13d)));
return default(Val);
}), 16d, default(Val)), 4078162d, J.A((J.N(x_991) * 1.05d), 0.14d, J.Add(z_992, (Val)(0.06d))));
} } }
{ double k_994 = 0d;
for (; (k_994 < 3d); k_994++) { { _ = J.M(s_973, N.add, ref S[1144], egg_8(0.36d, 0.09d, 0.42d, default(Val), default(Val), default(Val)), M_976, J.A((Lib.Sin((k_994 * 2.2d)) * 0.4d), (3.3d - ((k_994 % 2d) * 0.05d)), ((1.2d - (k_994 * 0.5d)) - ((k_994 > 2d) ? 0.3d : 0d))), J.A(0d, 0d, ((-Lib.Sin((k_994 * 2.2d))) * 0.4d)));
} } }
_ = J.M(s_973, N.add, ref S[1145], tube_10(J.A(J.A(0d, 2.75d, (-1.85d)), J.A(0d, 2.85d, (-2.25d)), J.A(0d, 2.5d, (-2.45d))), J.A(0.22d, 0.2d, 0.04d), 10d, 0d, default(Val)), J.M(J.C(L_974, 0.7d), N.getHex, ref S[1146]));
_ = J.M(s_973, N.mesh, ref S[1147], skin_7(default(Val)), g_971);
n_977 = J.New((Val)Sculpt_13);
_ = J.M(n_977, N.add, ref S[1148], tube_10(J.A(J.A(0d, (-0.4d), (-0.25d)), J.A(0d, 0.5d, 0.1d), J.A(0d, 1.3d, 0.4d)), J.A(0.72d, 0.5d, 0.42d), 18d, 0d, default(Val)), J.F1((_231, v_995) => J.C(L_974, ((J.Yn(v_995, ref S[1149]) * 0.3d) + 0.5d))));
_ = J.MN(n_977, N.shag, ref S[1150], J.L(J.A(0d, 0.1d, 0.35d), J.A(0.5d, 0.65d, 0.4d), 60d, 0.7d, 0.14d, 14210278d, 0.9d, J.F1((_232, u_996) => (Val)((J.Zn(u_996, ref S[1152]) > 0.1d)))));
_ = J.M(n_977, N.add, ref S[1153], egg_8(0.42d, 0.42d, 0.55d, default(Val), default(Val), default(Val)), J.M(J.C(L_974, 0.7d), N.getHex, ref S[1154]), J.A(0d, 1.45d, 0.6d));
_ = J.M(n_977, N.add, ref S[1155], tube_10(J.A(J.A(0d, 1.42d, 0.8d), J.A(0d, 1.26d, 1.3d), J.A(0d, 1.18d, 1.55d)), J.A(0.36d, 0.25d, 0.2d), 14d, 0d, default(Val)), J.M(J.C(L_974, 0.75d), N.getHex, ref S[1156]));
_ = J.M(n_977, N.add, ref S[1157], egg_8(0.17d, 0.12d, 0.12d, default(Val), default(Val), default(Val)), 4078162d, J.A(0d, 1.24d, 1.68d));
_ = J.M(n_977, N.pair, ref S[1158], J.F1((_233, e_997) => { _ = J.M(n_977, N.add, ref S[1159], egg_8(0.34d, 0.1d, 0.16d, default(Val), default(Val), default(Val)), J.M(J.C(L_974, 0.6d), N.getHex, ref S[1160]), J.A((J.N(e_997) * 0.62d), 1.6d, 0.35d), J.A(0d, (J.N(e_997) * 0.4d), (J.N(e_997) * 0.35d)));
_ = J.M(n_977, N.add, ref S[1161], tube_10(J.A(J.A((J.N(e_997) * 0.22d), 1.75d, 0.45d), J.A((J.N(e_997) * 0.4d), 2d, 0.45d), J.A((J.N(e_997) * 0.55d), 1.85d, 0.5d)), J.A(0.13d, 0.12d, 0.1d), 9d, 0d, default(Val)), D_975);
return default(Val);
}));
Val ring_978 = J.A();
{ double i_998 = 0d;
for (; (i_998 <= 24d); i_998++) { { double a_999 = (((-Math.PI) / 2d) + ((i_998 / 24d) * TAU_5));
_ = J.M(ring_978, N.push, ref S[1162], J.A((Lib.Cos(a_999) * 1.45d), (3d + (Lib.Sin(a_999) * 1.45d)), 0.5d));
} } }
_ = J.M(n_977, N.add, ref S[1163], tube_10(ring_978, J.A(0.15d, 0.17d, 0.14d, 0.17d, 0.15d), 10d, 90d, J.F1((_234, t_1000) => (Val)((1d + (0.09d * Lib.Sin((J.N(t_1000) * 150d))))))), J.F1((_235, v_1001) => J.C(mix_14(5920366d, 10130612d), ((J.Yn(v_1001, ref S[1164]) - 1.5d) / 3d))));
{ double k_1002 = 0d;
for (; (k_1002 < 9d); k_1002++) { { double a_1003 = (Math.PI * (0.08d + ((k_1002 / 8d) * 0.84d)));
double l_1004 = (0.62d + ((k_1002 % 2d) * 0.4d));
_ = J.M(n_977, N.add, ref S[1165], tube_10(J.A(J.A(0d, 0d, 0d), J.A(0d, (l_1004 * 0.5d), 0.05d), J.A((0.08d * ((k_1002 < 4d) ? 1d : (-1d))), l_1004, 0d)), J.A(0.12d, 0.08d, 0.01d), 8d, 0d, default(Val)), 11578056d, J.A((Lib.Cos(a_1003) * 1.52d), (3d + (Lib.Sin(a_1003) * 1.52d)), 0.5d), J.A(0d, 0d, (a_1003 - (Math.PI / 2d))));
} } }
_ = J.M(n_977, N.mesh, ref S[1166], skin_7(default(Val)), nk_972);
{ Arr t54 = (kept34 ??= J.It(J.A((-1d), 1d))); for (int it54 = 0; it54 < t54.n; it54++) { Val e_1005 = t54.a[it54];
{ _ = glowEye_20(nk_972, nk_972, lidded_21(0.1d, e_1005, 0.3d, 0.3d), 14734591d, J.A((J.N(e_1005) * 0.36d), 1.55d, 0.88d), (J.N(e_1005) * 0.9d));
} } }
return default(Val);
}), J.F1((self236, b_1006) => { Val s_1007 = default(Val);
Val R_1009 = default(Val);
double B_1010 = default(double);
double D_1011 = default(double);
s_1007 = J.New((Val)Sculpt_13);
double I_1008 = 5658726d;
R_1009 = mix_14(8010278d, 12610116d);
B_1010 = 14199888d;
D_1011 = 3158074d;
Val along_1012(Val o_1018, Val prof_1019, Val c_1020, Val p_1021, double n_1022) => J.M(o_1018, N.add, ref S[1167], lathe_11(prof_1019, Val.Null, n_1022), c_1020, p_1021, J.A((Math.PI / 2d), 0d, 0d));
_ = J.M(s_1007, N.add, ref S[1168], egg_8(1.25d, 0.42d, 2.6d, Val.Null, 34d, 5d), I_1008, J.A(0d, 1.15d, 0d));
_ = J.M(s_1007, N.add, ref S[1169], egg_8(1.38d, 0.1d, 2.75d, Val.Null, 34d, 6d), D_1011, J.A(0d, 1.6d, 0d));
_ = along_1012(s_1007, J.A(J.A(1.1d, (-1.7d)), J.A(1.18d, (-1.65d)), J.A(1.18d, 1.75d), J.A(1.05d, 1.9d)), J.F1((_238, v_1023) => J.C(R_1009, (0.55d + (0.25d * Lib.Sin((J.Xn(v_1023, ref S[1170]) * 3d)))))), J.A(0d, 2.55d, 0.5d), 30d);
{ Arr t55 = (kept35 ??= J.It(J.A((-0.7d), 0.35d, 1.4d))); for (int it55 = 0; it55 < t55.n; it55++) { Val z_1024 = t55.a[it55];
{ _ = along_1012(s_1007, J.A(J.A(1.16d, (-0.09d)), J.A(1.27d, (-0.05d)), J.A(1.27d, 0.05d), J.A(1.16d, 0.09d)), (Val)(B_1010), J.A(0d, 2.55d, z_1024), 30d);
{ double k_1025 = 0d;
for (; (k_1025 < 12d); k_1025++) { { double a_1026 = ((k_1025 / 12d) * TAU_5);
_ = J.M(s_1007, N.add, ref S[1171], egg_8(0.05d, 0.05d, 0.05d, Val.Null, 6d, default(Val)), 16047256d, J.A((Lib.Sin(a_1026) * 1.3d), (2.55d + (Lib.Cos(a_1026) * 1.3d)), z_1024));
} } }
} } }
_ = along_1012(s_1007, J.M(J.A(J.A(0.01d, 0.34d), J.A(0.55d, 0.28d), J.A(0.95d, 0.12d), J.A(1.08d, 0d)), N.reverse, ref S[1172]), (Val)(6974586d), J.A(0d, 2.55d, 2.35d), 30d);
_ = along_1012(s_1007, J.A(J.A(1.05d, (-0.1d)), J.A(1.22d, 0d), J.A(1.05d, 0.1d)), (Val)(B_1010), J.A(0d, 2.55d, 2.38d), 30d);
_ = J.M(s_1007, N.pair, ref S[1173], J.F1((_239, e_1027) => { _ = J.M(s_1007, N.add, ref S[1174], tube_10(J.A(J.A((J.N(e_1027) * 0.18d), 3.02d, 2.68d), J.A((J.N(e_1027) * 0.52d), 3.12d, 2.6d), J.A((J.N(e_1027) * 0.88d), 2.92d, 2.5d)), J.A(0.09d, 0.14d, 0.07d), 9d, 0d, default(Val)), D_1011);
_ = J.M(s_1007, N.add, ref S[1175], lathe_11(J.A(J.A(0.26d, (-0.04d)), J.A(0.34d, 0d), J.A(0.26d, 0.06d)), default(Val), 28d), B_1010, J.A((J.N(e_1027) * 0.46d), 2.68d, 2.62d), J.A((Math.PI / 2d), 0d, 0d));
_ = J.M(s_1007, N.add, ref S[1176], tube_10(J.A(J.A((J.N(e_1027) * 1d), 3.35d, 1.9d), J.A((J.N(e_1027) * 1.05d), 3.4d, 0d), J.A((J.N(e_1027) * 1.05d), 3.4d, (-1.1d))), J.A(0.05d, 0.05d), 7d, 0d, default(Val)), B_1010);
return default(Val);
}));
{ double k_1028 = (-3d);
for (; (k_1028 <= 3d); k_1028++) { { _ = J.M(s_1007, N.add, ref S[1177], egg_8(0.1d, 0.17d, 0.07d, Val.Null, 10d, 3d), 15787204d, J.A((k_1028 * 0.2d), (2.02d + ((k_1028 * k_1028) * 0.018d)), (2.62d - ((k_1028 * k_1028) * 0.012d))));
} } }
_ = J.M(s_1007, N.add, ref S[1178], tube_10(J.A(J.A((-0.8d), 2.28d, 2.52d), J.A(0d, 2.18d, 2.72d), J.A(0.8d, 2.28d, 2.52d)), J.A(0.06d, 0.09d, 0.06d), 8d, 0d, default(Val)), D_1011);
_ = J.M(s_1007, N.add, ref S[1179], tube_10(J.A(J.A((-0.75d), 1.92d, 2.5d), J.A(0d, 1.82d, 2.68d), J.A(0.75d, 1.92d, 2.5d)), J.A(0.06d, 0.08d, 0.06d), 8d, 0d, default(Val)), D_1011);
_ = J.M(s_1007, N.add, ref S[1180], egg_8(1.2d, 1.25d, 0.85d, Val.Null, 32d, 5d), 6959654d, J.A(0d, 2.75d, (-1.85d)));
_ = J.M(s_1007, N.add, ref S[1181], egg_8(1.4d, 0.16d, 1.1d, J.F1((_240, v_1029) => { _ = J.Set(v_1029, N.y, ref S[1185], (J.Yn(v_1029, ref S[1182]) - ((J.Xn(v_1029, ref S[1183]) * J.Xn(v_1029, ref S[1184])) * 0.09d)));
return default(Val);
}), 30d, 4d), D_1011, J.A(0d, 4.1d, (-1.85d)));
_ = J.M(s_1007, N.pair, ref S[1186], J.F1((_241, e_1030) => { _ = J.M(s_1007, N.add, ref S[1187], egg_8(0.06d, 0.4d, 0.42d, Val.Null, 18d, 4d), 16762992d, J.A((J.N(e_1030) * 1.19d), 3.15d, (-1.85d)));
_ = J.M(s_1007, N.add, ref S[1188], egg_8(0.05d, 0.46d, 0.05d, Val.Null, 8d, default(Val)), D_1011, J.A((J.N(e_1030) * 1.24d), 3.15d, (-1.85d)));
return default(Val);
}));
_ = J.M(s_1007, N.add, ref S[1189], lathe_11(J.A(J.A(0.4d, 0d), J.A(0.44d, 0.35d), J.A(0.3d, 0.62d), J.A(0.01d, 0.7d)), default(Val), 28d), B_1010, J.A(0d, 3.6d, 0.35d));
{ double k_1031 = (-4d);
for (; (k_1031 <= 4d); k_1031++) { { _ = J.M(s_1007, N.add, ref S[1190], tube_10(J.A(J.A((k_1031 * 0.1d), 1.5d, 2.6d), J.A((k_1031 * 0.22d), 0.9d, 3.15d), J.A((k_1031 * 0.31d), 0.32d, (3.5d - (Math.Abs(k_1031) * 0.13d)))), J.A(0.08d, 0.07d, 0.07d), 7d, 0d, default(Val)), B_1010);
} } }
_ = J.M(s_1007, N.add, ref S[1191], tube_10(J.A(J.A((-1.3d), 0.34d, 2.98d), J.A(0d, 0.32d, 3.52d), J.A(1.3d, 0.34d, 2.98d)), J.A(0.09d, 0.1d, 0.09d), 8d, 0d, default(Val)), B_1010);
_ = J.M(s_1007, N.mesh, ref S[1192], skin_7(default(Val)), b_1006);
Val c_1013 = J.New((Val)Sculpt_13);
_ = J.M(c_1013, N.add, ref S[1193], lathe_11(J.A(J.A(0.55d, 0d), J.A(0.4d, 0.2d), J.A(0.33d, 1d), J.A(0.62d, 1.5d), J.A(0.68d, 1.7d), J.A(0.6d, 1.72d), J.A(0.4d, 1.3d)), default(Val), 28d), D_1011);
_ = J.M(c_1013, N.add, ref S[1194], lathe_11(J.A(J.A(0.62d, 1.48d), J.A(0.72d, 1.56d), J.A(0.7d, 1.66d)), default(Val), 28d), B_1010);
Val chim_1014 = J.M(c_1013, N.mesh, ref S[1195], skin_7(default(Val)), b_1006, J.A(0d, 3.55d, 1.6d));
Val wheels_1015 = J.A();
Val wg_1016 = J.C(J.F0((_242) => { Val w_1032 = J.New((Val)Sculpt_13);
_ = J.M(w_1032, N.add, ref S[1196], lathe_11(J.A(J.A(0.55d, (-0.12d)), J.A(0.72d, (-0.12d)), J.A(0.78d, (-0.05d)), J.A(0.72d, 0.12d), J.A(0.55d, 0.12d)), Val.Null, 26d), 3158074d, J.A(0d, 0d, 0d), J.A(0d, 0d, (Math.PI / 2d)));
{ double k_1033 = 0d;
for (; (k_1033 < 8d); k_1033++) { { _ = J.M(w_1032, N.add, ref S[1197], tube_10(J.A(J.A(0d, 0.1d, 0d), J.A(0d, 0.6d, 0d)), J.A(0.06d, 0.045d), 6d, 0d, default(Val)), 11029044d, J.A(0d, 0d, 0d), J.A(((k_1033 / 8d) * TAU_5), 0d, 0d));
} } }
_ = J.M(w_1032, N.add, ref S[1198], egg_8(0.18d, 0.16d, 0.16d, default(Val), default(Val), default(Val)), B_1010, J.A(0d, 0d, 0d));
_ = J.M(w_1032, N.add, ref S[1199], egg_8(0.1d, 0.24d, 0.16d, default(Val), default(Val), default(Val)), 11029044d, J.A(0d, 0.42d, 0d));
return J.M(w_1032, N.geo, ref S[1200]);
}));
Val wm_1017 = skin_7(default(Val));
{ Arr t56 = (kept36 ??= J.It(J.A((-1.7d), 0d, 1.7d))); for (int it56 = 0; it56 < t56.n; it56++) { Val z_1034 = t56.a[it56];
{ { Arr t57 = (kept37 ??= J.It(J.A((-1d), 1d))); for (int it57 = 0; it57 < t57.n; it57++) { Val e_1035 = t57.a[it57];
{ Val w_1036 = (Val)new Three.Mesh(wg_1016, wm_1017);
_ = J.M(J.Get(w_1036, N.position, ref S[1201]), N.set, ref S[1202], (J.N(e_1035) * 1.3d), 0.72d, z_1034);
_ = J.Set(w_1036, N.castShadow, ref S[1203], true);
_ = J.Set(J.Get(w_1036, N.userData, ref S[1205]), N.crisp, ref S[1206], true);
_ = J.M(b_1006, N.add, ref S[1207], w_1036);
_ = J.M(wheels_1015, N.push, ref S[1208], w_1036);
} } }
} } }
return J.O(L22, chim_1014, wheels_1015, J.M(J.A((-1d), 1d), N.map, ref S[1209], J.F1((_243, e_1037) => glowEye_20(b_1006, b_1006, lidded_21(0.25d, e_1037, 0.3d, 0.4d), 16765562d, J.A((J.N(e_1037) * 0.46d), 2.68d, 2.66d), 0d))));
}));
return default(Val);
}
public static Val Sculpt_13_ctor(Val self) { _ = J.Set(self, N.pos, ref S[0], J.A());
_ = J.Set(self, N.nor, ref S[1], J.A());
_ = J.Set(self, N.col, ref S[2], J.A());
_ = J.Set(self, N.idx, ref S[3], J.A());
return default(Val);
}
public static Val Sculpt_13_add(Val self, Val g_113, Val color_114, Val p2_2, Val p2_3, Val p2_4) { Val p_115 = J.Def(p2_2) ? p2_2 : J.A(0d, 0d, 0d);
Val r_116 = J.Def(p2_3) ? p2_3 : J.A(0d, 0d, 0d);
Val s_117 = J.Def(p2_4) ? p2_4 : (Val)(1d);
Val m_118 = J.M((Val)new Three.Matrix4(), N.compose, ref S[4], J.CSN(V_3_v, default(Val), J.A0().AddAll(p_115)), J.M((Val)new Three.Quaternion(), N.setFromEuler, ref S[5], (Val)new Three.Euler(J.A0().AddAll(r_116))), (J.T(Lib.Array_isArray(s_117)) ? J.CSN(V_3_v, default(Val), J.A0().AddAll(s_117)) : V_3(s_117, s_117, s_117)));
return J.M(self, N.put, ref S[6], g_113, color_114, m_118);
}
public static Val Sculpt_13_put(Val self, Val g_119, Val color_120, Val m_121) { return Lib.Quick_put(self, g_119, ((J.TypeOf(color_120) == "function") ? color_120 : C_4(color_120)), m_121);
}
public static Val Sculpt_13_pair(Val self, Val fn_122) { _ = J.C(fn_122, (-1d));
_ = J.C(fn_122, 1d);
return self;
}
public static Val Sculpt_13_shag(Val self, Val[] v5) { Val c_123 = J.Arg(v5, 0);
Val r_124 = J.Arg(v5, 1);
Val n_125 = J.Arg(v5, 2);
Val len_126 = J.Arg(v5, 3);
Val w_127 = J.Arg(v5, 4);
Val color_128 = J.Arg(v5, 5);
Val droop_129 = J.Def(J.Arg(v5, 6)) ? J.Arg(v5, 6) : (Val)(0.6d);
Val keep_130 = J.Arg(v5, 7);
Val seed_131 = J.Def(J.Arg(v5, 8)) ? J.Arg(v5, 8) : (Val)(1d);
Val d_134 = default(Val);
Val side_135 = default(Val);
Val q_136 = default(Val);
Val base_137 = default(Val);
Val k_138 = default(Val);
Val R_132 = rnd_6(seed_131);
Val u_133 = V_3(default(Val), default(Val), default(Val));
d_134 = V_3(default(Val), default(Val), default(Val));
side_135 = V_3(default(Val), default(Val), default(Val));
q_136 = V_3(default(Val), default(Val), default(Val));
base_137 = V_3(default(Val), default(Val), default(Val));
k_138 = V_3(default(Val), default(Val), default(Val));
Val col_139 = ((J.TypeOf(color_128) == "function") ? color_128 : J.C(J.F1((_6, a_140) => J.F0((_7) => a_140)), C_4(color_128)));
{ double i_141 = 0d;
for (; (i_141 < J.N(n_125)); i_141++) { { Val n0_146 = default(Val);
double W_148 = default(double);
Val tint_150 = default(Val);
double y_142 = (1d - ((2d * (i_141 + 0.5d)) / J.N(n_125)));
double a_143 = (i_141 * 2.39996d);
double h_144 = Math.Sqrt((1d - (y_142 * y_142)));
_ = J.M(u_133, N.set, ref S[7], (Lib.Cos(a_143) * h_144), y_142, (Lib.Sin(a_143) * h_144));
Val j_145 = J.C(R_132);
if ((J.T(keep_130) && !J.T(J.C(keep_130, u_133)))) { continue;
}
_ = J.M(base_137, N.set, ref S[8], (J.Xn(u_133, ref S[9]) * J.N(J.At(r_124, 0d))), (J.Yn(u_133, ref S[10]) * J.N(J.At(r_124, 1d))), (J.Zn(u_133, ref S[11]) * J.N(J.At(r_124, 2d))));
n0_146 = J.M(V_3((Val)((J.Xn(u_133, ref S[12]) / J.N(J.At(r_124, 0d)))), (Val)((J.Yn(u_133, ref S[13]) / J.N(J.At(r_124, 1d)))), (Val)((J.Zn(u_133, ref S[14]) / J.N(J.At(r_124, 2d))))), N.normalize, ref S[15]);
_ = J.M(J.M(d_134, N.set, ref S[16], 0d, (-1d), (-0.15d)), N.addScaledVector, ref S[17], n0_146, (-J.N(J.M(d_134, N.dot, ref S[18], n0_146))));
if ((J.N(J.M(d_134, N.lengthSq, ref S[20])) < 0.0001d)) { _ = J.M(d_134, N.set, ref S[21], 0d, 0d, (-1d));
}
_ = J.M(d_134, N.normalize, ref S[22]);
_ = J.M(J.M(side_135, N.crossVectors, ref S[23], d_134, n0_146), N.normalize, ref S[24]);
double L_147 = (J.N(len_126) * (0.7d + (0.6d * J.N(j_145))));
W_148 = (J.N(w_127) * (0.8d + (0.4d * J.N(J.C(R_132)))));
double o_149 = (J.Len(J.Get(self, N.pos, ref S[25])) / 3d);
tint_150 = J.C(col_139, u_133);
double t1_151 = (0.78d + (0.1d * J.N(j_145)));
double t2_152 = (1.02d + (0.22d * J.N(j_145)));
Val pt_153(double al_154, double ac_155, double up_156, double t_157) { _ = J.M(J.M(J.M(J.M(q_136, N.copy, ref S[26], base_137), N.addScaledVector, ref S[27], d_134, al_154), N.addScaledVector, ref S[28], side_135, ac_155), N.addScaledVector, ref S[29], n0_146, up_156);
_ = J.M(J.Get(self, N.pos, ref S[30]), N.push, ref S[31], J.Add(J.X(q_136, ref S[32]), J.At(c_123, 0d)), J.Add(J.Y(q_136, ref S[33]), J.At(c_123, 1d)), J.Add(J.Z(q_136, ref S[34]), J.At(c_123, 2d)));
_ = J.M(J.M(J.M(k_138, N.copy, ref S[35], n0_146), N.addScaledVector, ref S[36], side_135, ((ac_155 / W_148) * 0.9d)), N.normalize, ref S[37]);
_ = J.M(J.Get(self, N.nor, ref S[38]), N.push, ref S[39], J.X(k_138, ref S[40]), J.Y(k_138, ref S[41]), J.Z(k_138, ref S[42]));
_ = J.M(J.Get(self, N.col, ref S[43]), N.push, ref S[44], (J.Gn(tint_150, N.r, ref S[45]) * t_157), (J.N(J.Get(tint_150, N.g, ref S[46])) * t_157), (J.N(J.Get(tint_150, N.b, ref S[47])) * t_157));
return default(Val);
}
_ = pt_153(((-L_147) * 0.25d), 0d, (-0.02d), t1_151);
_ = pt_153(((L_147 * 0.25d) * J.N(droop_129)), (-W_148), (J.N(len_126) * 0.1d), t1_151);
_ = pt_153(((L_147 * 0.25d) * J.N(droop_129)), W_148, (J.N(len_126) * 0.1d), t1_151);
_ = pt_153((L_147 * J.N(droop_129)), ((J.N(J.C(R_132)) - 0.5d) * W_148), ((J.N(len_126) * (1d - J.N(droop_129))) + (J.N(len_126) * 0.22d)), t2_152);
_ = pt_153(((L_147 * 0.3d) * J.N(droop_129)), 0d, (J.N(len_126) * 0.32d), 1d);
_ = J.MN(J.Get(self, N.idx, ref S[48]), N.push, ref S[49], J.L(o_149, (o_149 + 1d), (o_149 + 4d), o_149, (o_149 + 4d), (o_149 + 2d), (o_149 + 1d), (o_149 + 3d), (o_149 + 4d), (o_149 + 4d), (o_149 + 3d), (o_149 + 2d)));
} } }
return self;
}
public static Val Sculpt_13_geo(Val self) { Val g_158 = (Val)new Three.BufferGeometry();
_ = J.M(g_158, N.setAttribute, ref S[50], "position", (Val)new Three.Float32BufferAttribute(J.Get(self, N.pos, ref S[51]), 3d));
_ = J.M(g_158, N.setAttribute, ref S[52], "normal", (Val)new Three.Float32BufferAttribute(J.Get(self, N.nor, ref S[53]), 3d));
_ = J.M(g_158, N.setAttribute, ref S[54], "color", (Val)new Three.Float32BufferAttribute(J.Get(self, N.col, ref S[55]), 3d));
_ = J.M(g_158, N.setIndex, ref S[56], J.Get(self, N.idx, ref S[57]));
return g_158;
}
public static Val Sculpt_13_mesh(Val self, Val mat_159, Val par_160, Val p10_2) { Val p_161 = J.Def(p10_2) ? p10_2 : J.A(0d, 0d, 0d);
Val m_162 = (Val)new Three.Mesh(J.M(self, N.geo, ref S[58]), (J.T(out Val t1, mat_159) ? t1 : skin_7(default(Val))));
_ = J.MN(J.Get(m_162, N.position, ref S[59]), N.set, ref S[60], J.A0().AddAll(p_161));
_ = J.Set(m_162, N.castShadow, ref S[61], true);
_ = J.Set(J.Get(m_162, N.userData, ref S[63]), N.crisp, ref S[64], true);
if (J.NN(out Val t3, par_160)) { _ = J.M(t3, N.add, ref S[65], m_162); }
return m_162;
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
{ double i_66 = 0d;
for (; (i_66 <= n_56); i_66++) { { double t_67 = (i_66 / n_56);
double e_68 = Lib.Min(1d, ((Lib.Min(t_67, (1d - t_67)) * n_56) / 2d));
_ = J.M(cv_55, N.getPoint, ref S[1232], t_67, c_62);
_ = J.M(cv_55, N.getTangent, ref S[1233], t_67, T_59);
_ = J.M(N_60, N.addScaledVector, ref S[1234], T_59, (-J.N(J.M(N_60, N.dot, ref S[1235], T_59))));
if ((J.N(J.M(N_60, N.lengthSq, ref S[1237])) < 0.000001d)) { _ = J.M(J.M(N_60, N.set, ref S[1238], 0d, 0d, 1d), N.addScaledVector, ref S[1239], T_59, (-J.Zn(T_59, ref S[1240])));
}
_ = J.M(N_60, N.normalize, ref S[1241]);
_ = J.M(B_61, N.crossVectors, ref S[1242], T_59, N_60);
double q_69 = (t_67 * (J.Len(rads_51) - 1d));
double k_70 = Lib.Min((J.Len(rads_51) - 2d), Math.Floor(q_69));
Val r_71 = J.Add(J.At(rads_51, k_70), (Val)(((J.N(J.At(rads_51, (k_70 + 1d))) - J.N(J.At(rads_51, k_70))) * (q_69 - k_70))));
_ = (r_71 = (J.N(r_71) * ((Math.Sqrt((1d - Math.Pow((1d - e_68), 2d))) * 0.98d) + 0.02d)));
if (J.T(ring_54)) { _ = (r_71 = (J.N(r_71) * J.N(J.C(ring_54, t_67))));
}
{ double s_72 = 0d;
for (; (s_72 <= sides_52); s_72++) { { double a_73 = ((s_72 / sides_52) * TAU_5);
_ = J.M(pos_57, N.push, ref S[1243], (J.Xn(c_62, ref S[1244]) + (((J.Xn(N_60, ref S[1245]) * Lib.Cos(a_73)) + (J.Xn(B_61, ref S[1246]) * Lib.Sin(a_73))) * J.N(r_71))), (J.Yn(c_62, ref S[1247]) + (((J.Yn(N_60, ref S[1248]) * Lib.Cos(a_73)) + (J.Yn(B_61, ref S[1249]) * Lib.Sin(a_73))) * J.N(r_71))), (J.Zn(c_62, ref S[1250]) + (((J.Zn(N_60, ref S[1251]) * Lib.Cos(a_73)) + (J.Zn(B_61, ref S[1252]) * Lib.Sin(a_73))) * J.N(r_71))));
} } }
} } }
{ double i_74 = 0d;
for (; (i_74 < n_56); i_74++) { { { double s_75 = 0d;
for (; (s_75 < sides_52); s_75++) { { double a_76 = ((i_74 * W_63) + s_75);
double b_77 = (a_76 + W_63);
_ = J.M(idx_58, N.push, ref S[1253], a_76, (a_76 + 1d), b_77, (a_76 + 1d), (b_77 + 1d), b_77);
} } }
} } }
Val g_64 = (Val)new Three.BufferGeometry();
_ = J.M(g_64, N.setAttribute, ref S[1254], "position", (Val)new Three.Float32BufferAttribute(pos_57, 3d));
_ = J.M(g_64, N.setIndex, ref S[1255], idx_58);
_ = J.M(g_64, N.computeVertexNormals, ref S[1256]);
_ = seam_9(g_64, (Val)(sides_52));
return g_64;
}
public static Val lathe_11(Val prof_78, Val f_79, double n_80) { Val pos_81 = default(Val);
Val v_83 = default(Val);
pos_81 = J.A();
Val idx_82 = J.A();
v_83 = V_3(default(Val), default(Val), default(Val));
_ = J.M(prof_78, N.forEach, ref S[1257], J.F2((_254, p254_0, j_87) => { Val r_85 = J.At(p254_0, 0d);
Val y_86 = J.At(p254_0, 1d);
{ double i_88 = 0d;
for (; (i_88 <= n_80); i_88++) { { double a_89 = ((i_88 / n_80) * TAU_5);
_ = J.M(v_83, N.set, ref S[1258], (Lib.Sin(a_89) * J.N(r_85)), y_86, (Lib.Cos(a_89) * J.N(r_85)));
if (J.T(f_79)) { _ = J.C(f_79, v_83, a_89, (J.N(j_87) / (J.Len(prof_78) - 1d)));
}
_ = J.M(pos_81, N.push, ref S[1259], J.X(v_83, ref S[1260]), J.Y(v_83, ref S[1261]), J.Z(v_83, ref S[1262]));
} } }
return default(Val);
}));
{ double j_90 = 0d;
for (; ((j_90 + 1d) < J.Len(prof_78)); j_90++) { { { double i_91 = 0d;
for (; (i_91 < n_80); i_91++) { { double a_92 = ((j_90 * (n_80 + 1d)) + i_91);
double b_93 = ((a_92 + n_80) + 1d);
_ = J.M(idx_82, N.push, ref S[1263], a_92, (a_92 + 1d), b_93, (a_92 + 1d), (b_93 + 1d), b_93);
} } }
} } }
Val g_84 = (Val)new Three.BufferGeometry();
_ = J.M(g_84, N.setAttribute, ref S[1264], "position", (Val)new Three.Float32BufferAttribute(pos_81, 3d));
_ = J.M(g_84, N.setIndex, ref S[1265], idx_82);
_ = J.M(g_84, N.computeVertexNormals, ref S[1266]);
_ = seam_9(g_84, (Val)(n_80));
return g_84;
}
public static Val blade_12(Val len_94, double w_95, double bend_96, double tip_97) { Val pos_98 = J.A();
Val nor_99 = J.A();
Val idx_100 = J.A();
double n_101 = 5d;
{ Arr t63 = (kept38 ??= J.It(J.A(1d, (-1d)))); for (int it63 = 0; it63 < t63.n; it63++) { Val s_103 = t63.a[it63];
{ { double i_104 = 0d;
for (; (i_104 <= n_101); i_104++) { { double t_105 = (i_104 / n_101);
double k_106 = ((w_95 * Math.Pow(Lib.Sin((Math.PI * Lib.Min(1d, (0.18d + (t_105 * (1d - (tip_97 * 0.3d))))))), 0.8d)) * ((t_105 > 0.999d) ? 0.06d : 1d));
{ Arr t64 = (kept39 ??= J.It(J.A((-1d), 0d, 1d))); for (int it64 = 0; it64 < t64.n; it64++) { Val e_107 = t64.a[it64];
{ _ = J.M(pos_98, N.push, ref S[1267], ((J.N(e_107) * k_106) * 0.5d), (t_105 * J.N(len_94)), ((((bend_96 * J.N(len_94)) * t_105) * t_105) + (J.T(e_107) ? 0d : (w_95 * 0.1d))));
_ = J.M(nor_99, N.push, ref S[1268], (J.N(e_107) * 0.35d), 0.1d, s_103);
} } }
} } }
} } }
{ double q_108 = 0d;
for (; (q_108 < 2d); q_108++) { { { double i_109 = 0d;
for (; (i_109 < n_101); i_109++) { { { double e_110 = 0d;
for (; (e_110 < 2d); e_110++) { { double a_111 = ((((q_108 * (n_101 + 1d)) * 3d) + (i_109 * 3d)) + e_110);
double b_112 = (a_111 + 3d);
if (J.T(q_108)) { _ = J.M(idx_100, N.push, ref S[1269], a_111, b_112, (a_111 + 1d), (a_111 + 1d), b_112, (b_112 + 1d));
} else { _ = J.M(idx_100, N.push, ref S[1270], a_111, (a_111 + 1d), b_112, (a_111 + 1d), (b_112 + 1d), b_112);
}
} } }
} } }
} } }
Val g_102 = (Val)new Three.BufferGeometry();
_ = J.M(g_102, N.setAttribute, ref S[1271], "position", (Val)new Three.Float32BufferAttribute(pos_98, 3d));
_ = J.M(g_102, N.setAttribute, ref S[1272], "normal", (Val)new Three.Float32BufferAttribute(nor_99, 3d));
_ = J.M(g_102, N.setIndex, ref S[1273], idx_100);
return g_102;
}
public static Val mix_14(double a_163, double b_164) { Val A_165 = default(Val);
Val B_166 = default(Val);
Val o_167 = default(Val);
A_165 = C_4((Val)(a_163));
B_166 = C_4((Val)(b_164));
o_167 = (Val)new Three.Color();
return J.F1((_257, k_168) => J.M(J.M(o_167, N.copy, ref S[1274], A_165), N.lerp, ref S[1275], B_166, Lib.Max(0d, Lib.Min(1d, J.N(k_168)))));
}
public static Val eye_17(Val s_169, double x_170, double y_171, double z_172, double r_173, double turn_174) { _ = J.M(s_169, N.add, ref S[1276], eyeBall_15, 2365986d, J.A(x_170, y_171, z_172), J.A(0d, turn_174, 0d), r_173);
_ = J.M(s_169, N.add, ref S[1277], glint_16, 16777215d, J.A((x_170 + (r_173 * 0.3d)), (y_171 + (r_173 * 0.42d)), (z_172 + (r_173 * 0.46d))), J.A(0d, turn_174, 0d), (r_173 * 0.28d));
return default(Val);
}
public static Val grp_19(Val par_295, Val p259_1) { Val p_296 = J.Def(p259_1) ? p259_1 : J.A(0d, 0d, 0d);
Val g_297 = (Val)new Three.Group();
_ = J.MN(J.Get(g_297, N.position, ref S[1278]), N.set, ref S[1279], J.A0().AddAll(p_296));
if (J.NN(out Val t65, par_295)) { _ = J.M(t65, N.add, ref S[1280], g_297); }
return g_297;
}
public static Val glowEye_20(Val g_298, Val par_299, Val geo_300, double col_301, Val p_302, double ry_303) { Val m_304 = (Val)new Three.Mesh(geo_300, (Val)new Three.MeshBasicMaterial(J.O(L23, col_301)));
_ = J.MN(J.Get(m_304, N.position, ref S[1281]), N.set, ref S[1282], J.A0().AddAll(p_302));
_ = J.Set(J.Get(m_304, N.rotation, ref S[1284]), N.y, ref S[1285], ry_303);
_ = J.Set(J.Get(m_304, N.userData, ref S[1287]), N.crisp, ref S[1288], true);
_ = J.M(par_299, N.add, ref S[1289], m_304);
return m_304;
}
public static Val lidded_21(double r_305, Val e_306, double lid_307, double slant_308) { return egg_8(r_305, (r_305 * 1.1d), (r_305 * 0.45d), J.F1((_262, v_309) => { _ = J.Set(v_309, N.y, ref S[1292], Lib.Min(J.Yn(v_309, ref S[1290]), ((r_305 * lid_307) + ((J.Xn(v_309, ref S[1291]) * J.N(e_306)) * slant_308))));
return default(Val);
}), 16d, default(Val));
}
public static Val spiral_22(Val e_310, Val R_311, Val turns_312, Val rad_313, Val out_314, Val col_315, Val s_316, Val p_317, Val r_318) { Val pts_319 = J.A();
Val rs_320 = J.A();
{ double i_322 = 0d;
for (; (i_322 <= 14d); i_322++) { { double t_323 = (i_322 / 14d);
double a_324 = (1.9d - (t_323 * J.N(turns_312)));
double k_325 = (J.N(R_311) * (1d - (t_323 * 0.5d)));
_ = J.M(pts_319, N.push, ref S[1293], J.A((((J.N(e_310) * J.N(out_314)) * t_323) * t_323), (Lib.Sin(a_324) * k_325), (Lib.Cos(a_324) * (-k_325))));
_ = J.M(rs_320, N.push, ref S[1294], (J.N(rad_313) * (1d - (t_323 * 0.85d))));
} } }
Val o_321 = J.M(J.At(pts_319, 0d), N.slice, ref S[1295]);
{ Arr t68 = J.It(pts_319); for (int it68 = 0; it68 < t68.n; it68++) { Val q_326 = t68.a[it68];
{ { double i_327 = 0d;
for (; (i_327 < 3d); i_327++) { { _ = J.SetK(q_326, i_327, (J.N(J.GetK(q_326, i_327)) - J.N(J.At(o_321, i_327))));
} } }
} } }
_ = J.M(s_316, N.add, ref S[1296], tube_10(pts_319, rs_320, 10d, 76d, J.F1((_264, t_328) => (Val)((1d + (0.06d * Lib.Sin((J.N(t_328) * 80d))))))), col_315, p_317, r_318);
return default(Val);
}
public static Val shard_23(double r_329, double h_330, double tip_331) { Val pos_332 = J.A();
Val q_333(double a_335, double y_336, double k_337) => J.A(((Lib.Sin(a_335) * r_329) * k_337), y_336, ((Lib.Cos(a_335) * r_329) * k_337));
{ double i_338 = 0d;
for (; (i_338 < 6d); i_338++) { { double a_339 = ((i_338 / 6d) * TAU_5);
double b_340 = (((i_338 + 1d) / 6d) * TAU_5);
Val A_341 = q_333(a_339, 0d, 0.72d);
Val B_342 = q_333(b_340, 0d, 0.72d);
Val D_343 = q_333(a_339, (h_330 * (1d - tip_331)), 1d);
Val E_344 = q_333(b_340, (h_330 * (1d - tip_331)), 1d);
Val T_345 = J.A((r_329 * 0.12d), h_330, 0d);
_ = J.MN(pos_332, N.push, ref S[1297], J.A0().AddAll(A_341).AddAll(B_342).AddAll(E_344).AddAll(A_341).AddAll(E_344).AddAll(D_343).AddAll(D_343).AddAll(E_344).AddAll(T_345).AddAll(B_342).AddAll(A_341).Add(0d).Add(0d).Add(0d));
} } }
Val g_334 = (Val)new Three.BufferGeometry();
_ = J.M(g_334, N.setAttribute, ref S[1298], "position", (Val)new Three.Float32BufferAttribute(pos_332, 3d));
_ = J.M(g_334, N.computeVertexNormals, ref S[1299]);
return g_334;
}
}
}
