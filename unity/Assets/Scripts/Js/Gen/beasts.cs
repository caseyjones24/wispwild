// Written by unity/tools/translate from src/beasts.js. Do not edit: change the browser game and run the tool again.
#pragma warning disable
using System;
using Unity.IL2CPP.CompilerServices;

namespace Wisp.Js {
[Il2CppSetOption(Option.NullChecks, false), Il2CppSetOption(Option.ArrayBoundsChecks, false)]
public static class M_beasts {
static readonly Site[] S = new Site[1314];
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
FRIENDS_18 = J.O(L0, J.F0((self11) => { Val m_178 = default(Val);
Val s_179 = default(Val);
double O_180 = default(double);
double K_181 = default(double);
double D_182 = default(double);
Val bel_183 = default(Val);
Val tm_185 = default(Val);
Val hd_186 = default(Val);
Val h_187 = default(Val);
Val ears_188 = default(Val);
Val g_177 = (Val)new Three.Group();
m_178 = skin_7(J.O(L1, 3d, 1838084d));
s_179 = J.New((Val)Sculpt_13);
O_180 = 15764036d;
K_181 = 16769716d;
D_182 = 12079658d;
bel_183 = mix_14(K_181, O_180);
_ = J.M(s_179, N.add, ref S[66], egg_8(0.27d, 0.26d, 0.36d, default(Val), default(Val), default(Val)), J.F1((_12, v_189) => J.C(bel_183, ((J.Yn(v_189, ref S[67]) + 0.12d) * 5d))), J.A(0d, 0.36d, (-0.08d)));
_ = J.M(s_179, N.pair, ref S[68], J.F1((_13, e_190) => { { Arr t4 = (kept10 ??= J.It(J.A(0.14d, (-0.28d)))); for (int it4 = 0; it4 < t4.n; it4++) { Val z_191 = t4.a[it4];
{ _ = J.M(s_179, N.add, ref S[69], tube_10(J.A(J.A(0d, 0.12d, 0d), J.A(0d, (-0.06d), 0.01d), J.A(0d, (-0.17d), 0.05d)), J.A(0.1d, 0.085d, 0.1d), 10d, 0d, default(Val)), J.F1((_14, v_192) => ((J.Yn(v_192, ref S[71]) < (-0.1d)) ? C_4((Val)(D_182)) : C_4((Val)(O_180)))), J.A((J.N(e_190) * 0.15d), 0.2d, z_191));
} } }
return default(Val);
}));
_ = J.MN(s_179, N.shag, ref S[72], J.L(J.A(0d, 0.5d, 0.12d), J.A(0.24d, 0.2d, 0.22d), 46d, 0.16d, 0.05d, K_181, 0.7d, J.F1((_15, u_193) => (Val)((J.Zn(u_193, ref S[74]) > (-0.3d))))));
Val tail_184 = J.New((Val)Sculpt_13);
_ = J.M(tail_184, N.add, ref S[75], tube_10(J.A(J.A(0d, 0d, 0d), J.A(0d, 0.14d, (-0.14d)), J.A(0d, 0.34d, (-0.12d)), J.A(0.02d, 0.52d, (-0.2d))), J.A(0.05d, 0.11d, 0.09d, 0.01d), 10d, 0d, default(Val)), J.F1((_16, v_194) => J.C(mix_14(O_180, 16770698d), ((J.Yn(v_194, ref S[76]) - 0.05d) * 2.6d))));
tm_185 = J.M(tail_184, N.mesh, ref S[77], (Val)new Three.MeshBasicMaterial(J.O(L2, true)), g_177, J.A(0d, 0.45d, (-0.4d)));
_ = J.M(s_179, N.mesh, ref S[78], m_178, g_177);
hd_186 = J.New((Val)Sculpt_13);
_ = J.M(hd_186, N.add, ref S[79], egg_8(0.31d, 0.27d, 0.27d, J.F1((_17, v_195) => { if ((J.Yn(v_195, ref S[81]) < 0d)) { _ = J.Set(v_195, N.x, ref S[84], (J.Xn(v_195, ref S[82]) * (1d + (J.Yn(v_195, ref S[83]) * (-0.35d)))));
}
return default(Val);
}), default(Val), default(Val)), O_180);
_ = J.M(hd_186, N.add, ref S[85], egg_8(0.15d, 0.115d, 0.15d, default(Val), default(Val), default(Val)), K_181, J.A(0d, (-0.08d), 0.23d));
_ = J.M(hd_186, N.add, ref S[86], egg_8(0.05d, 0.038d, 0.035d, Val.Null, 10d, default(Val)), 3810336d, J.A(0d, (-0.02d), 0.375d));
_ = J.M(hd_186, N.add, ref S[87], tube_10(J.A(J.A((-0.075d), (-0.09d), 0.345d), J.A((-0.035d), (-0.12d), 0.365d), J.A(0d, (-0.095d), 0.38d), J.A(0.035d, (-0.12d), 0.365d), J.A(0.075d, (-0.09d), 0.345d)), J.A(0.01d, 0.01d, 0.01d), 6d, 0d, default(Val)), 5910564d);
_ = J.M(hd_186, N.add, ref S[88], egg_8(0.07d, 0.09d, 0.03d, Val.Null, 10d, default(Val)), K_181, J.A(0d, 0.13d, 0.235d), J.A((-0.45d), 0d, 0d));
_ = J.M(hd_186, N.pair, ref S[89], J.F1((_18, e_196) => { _ = eye_17(hd_186, (J.N(e_196) * 0.135d), 0.035d, 0.235d, 0.052d, (J.N(e_196) * 0.35d));
_ = J.M(hd_186, N.add, ref S[90], egg_8(0.045d, 0.02d, 0.02d, Val.Null, 8d, default(Val)), K_181, J.A((J.N(e_196) * 0.13d), 0.135d, 0.225d));
return default(Val);
}));
h_187 = J.M(hd_186, N.mesh, ref S[91], m_178, g_177, J.A(0d, 0.68d, 0.24d));
ears_188 = J.M(J.A((-1d), 1d), N.map, ref S[92], J.F1((_19, e_197) => { Val q_198 = J.New((Val)Sculpt_13);
_ = J.M(q_198, N.add, ref S[93], tube_10(J.A(J.A(0d, 0d, 0d), J.A((J.N(e_197) * 0.1d), 0.05d, 0d), J.A((J.N(e_197) * 0.19d), (-0.08d), 0.02d), J.A((J.N(e_197) * 0.2d), (-0.24d), 0.05d)), J.A(0.05d, 0.09d, 0.1d, 0.05d), 10d, 0d, default(Val)), D_182, J.A(0d, 0d, 0d), J.A(0d, 0d, 0d), J.A(1d, 1d, 0.6d));
return J.M(q_198, N.mesh, ref S[94], m_178, h_187, J.A((J.N(e_197) * 0.19d), 0.18d, 0d));
}));
return J.O(L3, g_177, J.F2((self20, t_199, go_200) => { _ = J.Set(J.Get(tm_185, N.rotation, ref S[96]), N.z, ref S[97], (Lib.Sin((J.N(t_199) * 9d)) * (J.T(go_200) ? 0.5d : 0.35d)));
_ = J.Set(J.Get(h_187, N.rotation, ref S[99]), N.z, ref S[100], (Lib.Sin((J.N(t_199) * 0.9d)) * 0.12d));
_ = J.Set(J.Get(h_187, N.position, ref S[102]), N.y, ref S[103], (0.68d + (Lib.Sin((J.N(t_199) * 2.4d)) * 0.012d)));
_ = J.M(ears_188, N.forEach, ref S[104], J.F2((_21, q_201, i_202) => (Val)(J.Set(J.Get(q_201, N.rotation, ref S[106]), N.z, ref S[107], (((J.T(i_202) ? 1d : (-1d)) * Lib.Sin((J.N(t_199) * (J.T(go_200) ? 12d : 2.4d)))) * (J.T(go_200) ? 0.3d : 0.05d))))));
return default(Val);
}));
}), J.F0((self22) => { Val g_203 = default(Val);
Val s_205 = default(Val);
Val M_206 = default(Val);
Val q_208 = default(Val);
g_203 = (Val)new Three.Group();
Val m_204 = skin_7(J.O(L1, 3d, 788486d));
s_205 = J.New((Val)Sculpt_13);
M_206 = mix_14(5914156d, 10122320d);
_ = J.M(s_205, N.add, ref S[108], egg_8(0.44d, 0.4d, 0.42d, J.F2((_23, v_209, u_210) => { double d_211 = ((J.Yn(u_210, ref S[110]) < 0d) ? (1d - ((0.2d * J.Yn(u_210, ref S[111])) * J.Yn(u_210, ref S[112]))) : 1d);
_ = J.Set(v_209, N.x, ref S[114], (J.Xn(v_209, ref S[113]) * d_211));
_ = J.Set(v_209, N.z, ref S[116], (J.Zn(v_209, ref S[115]) * d_211));
if ((J.Yn(u_210, ref S[118]) < (-0.5d))) { _ = J.Set(v_209, N.y, ref S[120], (J.Yn(v_209, ref S[119]) * 0.82d));
}
double a_212 = Lib.Atan2(J.Xn(u_210, ref S[121]), J.Zn(u_210, ref S[122]));
double k_213 = Lib.Max(0d, (1d - (Math.Abs((J.Yn(u_210, ref S[123]) - 0.25d)) * 2.6d)));
_ = J.M(v_209, N.multiplyScalar, ref S[124], (1d + ((k_213 * 0.05d) * Lib.Sin((a_212 * 6d)))));
return default(Val);
}), default(Val), default(Val)), J.F1((_24, v_214) => J.C(M_206, ((J.Yn(v_214, ref S[125]) + 0.35d) * 1.5d))), J.A(0d, 0.42d, 0d));
_ = J.M(s_205, N.add, ref S[126], egg_8(0.3d, 0.19d, 0.1d, default(Val), default(Val), default(Val)), 13148280d, J.A(0d, 0.4d, 0.35d), J.A((-0.1d), 0d, 0d));
_ = J.M(s_205, N.pair, ref S[127], J.F1((_25, e_215) => { _ = J.M(s_205, N.add, ref S[128], egg_8(0.14d, 0.08d, 0.18d, default(Val), default(Val), default(Val)), 4862500d, J.A((J.N(e_215) * 0.2d), 0.07d, 0.12d));
_ = J.M(s_205, N.add, ref S[129], egg_8(0.09d, 0.14d, 0.09d, default(Val), default(Val), default(Val)), 8017984d, J.A((J.N(e_215) * 0.42d), 0.36d, 0.1d), J.A(0d, 0d, (J.N(e_215) * 0.5d)));
_ = eye_17(s_205, (J.N(e_215) * 0.12d), 0.46d, 0.42d, 0.055d, (J.N(e_215) * 0.25d));
_ = J.M(s_205, N.add, ref S[130], egg_8(0.045d, 0.028d, 0.02d, Val.Null, 8d, default(Val)), 14719610d, J.A((J.N(e_215) * 0.2d), 0.385d, 0.42d), J.A(0d, (J.N(e_215) * 0.4d), 0d));
return default(Val);
}));
_ = J.M(s_205, N.add, ref S[131], tube_10(J.A(J.A((-0.06d), 0.36d, 0.452d), J.A(0d, 0.33d, 0.456d), J.A(0.06d, 0.36d, 0.452d)), J.A(0.011d, 0.011d, 0.011d), 6d, 0d, default(Val)), 4860444d);
_ = J.M(s_205, N.mesh, ref S[132], m_204, g_203);
Val sp_207 = J.New((Val)Sculpt_13);
_ = J.M(sp_207, N.add, ref S[133], tube_10(J.A(J.A(0d, 0d, 0d), J.A(0.02d, 0.12d, 0d), J.A(0d, 0.22d, 0.01d)), J.A(0.028d, 0.022d, 0.018d), 8d, 0d, default(Val)), 6987850d);
{ Arr t9 = (kept11 ??= J.It(J.A(J.A((-1.05d), 0.26d), J.A(0.95d, 0.3d)))); for (int it9 = 0; it9 < t9.n; it9++) { Val a_216 = J.At(t9.a[it9], 0d);
Val l_217 = J.At(t9.a[it9], 1d);
{ _ = J.M(sp_207, N.add, ref S[134], blade_12(l_217, 0.17d, 0.35d, 0.35d), 9227352d, J.A(0d, 0.2d, 0d), J.A(0d, 0d, a_216));
} } }
_ = J.M(sp_207, N.add, ref S[135], egg_8(0.05d, 0.07d, 0.05d, Val.Null, 10d, default(Val)), 6990079d, J.A(0d, 0.27d, 0d));
q_208 = J.M(sp_207, N.mesh, ref S[136], m_204, g_203, J.A(0d, 0.78d, 0d));
return J.O(L3, g_203, J.F2((self26, t_218, go_219) => { _ = J.Set(J.Get(q_208, N.rotation, ref S[138]), N.z, ref S[139], (Lib.Sin((J.N(t_218) * 2.1d)) * 0.16d));
_ = J.Set(J.Get(q_208, N.rotation, ref S[141]), N.x, ref S[142], (Lib.Sin((J.N(t_218) * 1.5d)) * 0.1d));
double k_220 = (Lib.Sin((J.N(t_218) * (J.T(go_219) ? 14d : 2.6d))) * (J.T(go_219) ? 0.05d : 0.02d));
_ = J.M(J.Get(J.At(J.Get(g_203, N.children, ref S[143]), 0d), N.scale, ref S[144]), N.set, ref S[145], (1d - k_220), (1d + k_220), (1d - k_220));
_ = J.Set(J.Get(q_208, N.position, ref S[147]), N.y, ref S[148], (0.78d * (1d + k_220)));
return default(Val);
}));
}), J.F0((self27) => { Val s_223 = default(Val);
Val B_225 = default(Val);
Val q_227 = default(Val);
Val g_221 = (Val)new Three.Group();
Val m_222 = skin_7(J.O(L1, 3d, 1713200d));
s_223 = J.New((Val)Sculpt_13);
double W_224 = 16055295d;
B_225 = mix_14(11065588d, 16777215d);
_ = J.M(s_223, N.add, ref S[149], egg_8(0.27d, 0.29d, 0.26d, default(Val), default(Val), default(Val)), J.F1((_28, v_228) => J.C(B_225, ((J.Yn(v_228, ref S[150]) * 2d) + 0.6d))), J.A(0d, 0.42d, 0d));
_ = J.MN(s_223, N.shag, ref S[151], J.L(J.A(0d, 0.44d, (-0.03d)), J.A(0.27d, 0.29d, 0.26d), 150d, 0.26d, 0.035d, J.F1((_29, u_229) => J.C(B_225, ((J.Yn(u_229, ref S[152]) * 0.5d) + 0.7d))), 0.25d, J.F1((_30, u_230) => (Val)(!(((J.Zn(u_230, ref S[154]) > 0.45d) && (J.Yn(u_230, ref S[156]) > (-0.65d))) && (J.Yn(u_230, ref S[158]) < 0.5d))))));
_ = J.M(s_223, N.add, ref S[159], egg_8(0.19d, 0.17d, 0.06d, default(Val), default(Val), default(Val)), 16773852d, J.A(0d, 0.42d, 0.225d));
_ = J.M(s_223, N.pair, ref S[160], J.F1((_31, e_231) => { _ = eye_17(s_223, (J.N(e_231) * 0.085d), 0.45d, 0.285d, 0.042d, (J.N(e_231) * 0.2d));
_ = J.M(s_223, N.add, ref S[161], egg_8(0.035d, 0.022d, 0.015d, Val.Null, 8d, default(Val)), 16758960d, J.A((J.N(e_231) * 0.135d), 0.385d, 0.268d));
_ = J.M(s_223, N.add, ref S[162], tube_10(J.A(J.A((J.N(e_231) * 0.1d), 0.2d, 0d), J.A((J.N(e_231) * 0.11d), 0.1d, 0.02d), J.A((J.N(e_231) * 0.11d), 0.04d, 0.03d)), J.A(0.028d, 0.024d, 0.03d), 8d, 0d, default(Val)), 14723168d);
_ = J.M(s_223, N.add, ref S[163], egg_8(0.065d, 0.032d, 0.11d, default(Val), default(Val), default(Val)), 14723168d, J.A((J.N(e_231) * 0.11d), 0.035d, 0.07d));
return default(Val);
}));
_ = J.M(s_223, N.add, ref S[164], egg_8(0.03d, 0.022d, 0.03d, Val.Null, 8d, default(Val)), 15769680d, J.A(0d, 0.4d, 0.292d));
_ = J.M(s_223, N.mesh, ref S[165], m_222, g_221);
Val p_226 = J.New((Val)Sculpt_13);
_ = J.M(p_226, N.add, ref S[166], tube_10(J.A(J.A(0d, 0d, 0d), J.A(0.01d, 0.2d, 0d), J.A(0d, 0.34d, 0d)), J.A(0.018d, 0.012d, 0.012d), 6d, 0d, default(Val)), 10139770d);
{ double k_232 = 0d;
for (; (k_232 < 16d); k_232++) { { double a_233 = (k_232 * 2.4d);
double o_234 = (0.45d + ((k_232 % 3d) * 0.32d));
_ = J.M(p_226, N.add, ref S[167], blade_12((Val)(0.26d), 0.05d, 0.3d, 0.35d), W_224, J.A(0d, 0.33d, 0d), J.A((Lib.Cos(a_233) * o_234), a_233, (Lib.Sin(a_233) * o_234)));
} } }
q_227 = J.M(p_226, N.mesh, ref S[168], m_222, g_221, J.A(0d, 0.68d, 0d));
return J.O(L3, g_221, J.F2((self32, t_235, go_236) => { _ = J.Set(J.Get(q_227, N.rotation, ref S[170]), N.z, ref S[171], (Lib.Sin((J.N(t_235) * 1.7d)) * 0.14d));
_ = J.Set(J.Get(q_227, N.rotation, ref S[173]), N.y, ref S[174], (J.N(t_235) * (J.T(go_236) ? 3d : 0.4d)));
return default(Val);
}));
}), J.F0((self33) => { Val g_237 = default(Val);
Val s_239 = default(Val);
Val P_241 = default(Val);
Val wm_242 = default(Val);
Val wings_243 = default(Val);
g_237 = (Val)new Three.Group();
Val m_238 = skin_7(J.O(L1, 3d, 3813400d));
s_239 = J.New((Val)Sculpt_13);
double F_240 = 16773836d;
P_241 = mix_14(16770186d, 16751296d);
_ = J.M(s_239, N.add, ref S[175], egg_8(0.15d, 0.15d, 0.28d, default(Val), default(Val), default(Val)), F_240, J.A(0d, 0.5d, (-0.12d)), J.A(0.5d, 0d, 0d));
_ = J.MN(s_239, N.shag, ref S[176], J.L(J.A(0d, 0.62d, 0.05d), J.A(0.2d, 0.17d, 0.18d), 110d, 0.13d, 0.04d, F_240, 0.6d));
_ = J.M(s_239, N.add, ref S[177], egg_8(0.18d, 0.165d, 0.16d, default(Val), default(Val), default(Val)), F_240, J.A(0d, 0.76d, 0.16d));
_ = J.M(s_239, N.pair, ref S[178], J.F1((_34, e_244) => { _ = eye_17(s_239, (J.N(e_244) * 0.085d), 0.775d, 0.285d, 0.056d, (J.N(e_244) * 0.35d));
_ = J.M(s_239, N.add, ref S[179], tube_10(J.A(J.A((J.N(e_244) * 0.06d), 0.9d, 0.2d), J.A((J.N(e_244) * 0.16d), 1.05d, 0.24d), J.A((J.N(e_244) * 0.28d), 1.1d, 0.2d)), J.A(0.014d, 0.012d, 0.008d), 6d, 0d, default(Val)), 13145194d);
{ double k_245 = 0d;
for (; (k_245 < 6d); k_245++) { { { Arr t15 = (kept12 ??= J.It(J.A((-1d), 1d))); for (int it15 = 0; it15 < t15.n; it15++) { Val u_246 = t15.a[it15];
{ _ = J.M(s_239, N.add, ref S[180], blade_12((Val)((0.1d - (k_245 * 0.008d))), 0.025d, 0.1d, 0.35d), 14725248d, J.A((J.N(e_244) * (0.1d + (k_245 * 0.034d))), (0.965d + (k_245 * 0.024d)), 0.225d), J.A(0d, 0d, (((-J.N(e_244)) * 1d) + (J.N(u_246) * 1.1d))));
} } }
} } }
return default(Val);
}));
_ = J.M(s_239, N.mesh, ref S[181], m_238, g_237);
wm_242 = (Val)new Three.MeshBasicMaterial(J.O(L4, true, Three.DoubleSide, true, 0.94d));
wings_243 = J.M(J.A((-1d), 1d), N.map, ref S[182], J.F1((_35, e_247) => { Val w_248 = J.New((Val)Sculpt_13);
{ Arr t16 = (kept13 ??= J.It(J.A(J.A(0.36d, 0.25d, 0.36d, 0.2d, 0.55d, 0d), J.A(0.25d, 0.2d, 0.27d, (-0.13d), (-0.5d), (-0.03d))))); for (int it16 = 0; it16 < t16.n; it16++) { Val rx_249 = J.At(t16.a[it16], 0d);
Val ry_250 = J.At(t16.a[it16], 1d);
Val x_251 = J.At(t16.a[it16], 2d);
Val y_252 = J.At(t16.a[it16], 3d);
Val a_253 = J.At(t16.a[it16], 4d);
Val z_254 = J.At(t16.a[it16], 5d);
{ _ = J.M(w_248, N.add, ref S[183], egg_8(J.N(rx_249), J.N(ry_250), 0.012d, J.F2((_36, v_255, u_256) => { _ = J.Set(v_255, N.y, ref S[186], (J.Yn(v_255, ref S[184]) * (0.72d + ((J.Xn(u_256, ref S[185]) * J.N(e_247)) * 0.3d))));
_ = J.Set(v_255, N.x, ref S[189], (J.Xn(v_255, ref S[187]) + (Lib.Sin((J.Yn(u_256, ref S[188]) * 9d)) * 0.012d)));
return default(Val);
}), 24d, default(Val)), J.F1((_37, v_257) => J.C(P_241, (((J.N(J.Add((Val)((J.Xn(v_257, ref S[190]) * J.N(e_247))), rx_249)) / (2d * J.N(rx_249))) * 1.1d) - 0.05d))), J.A((J.N(e_247) * J.N(x_251)), y_252, z_254), J.A(0d, 0d, (J.N(e_247) * J.N(a_253))));
{ Arr t17 = (kept14 ??= J.It(J.A(J.A(0.075d, 16776168d, 0.014d), J.A(0.04d, 8018586d, 0.022d)))); for (int it17 = 0; it17 < t17.n; it17++) { Val q_258 = J.At(t17.a[it17], 0d);
Val c_259 = J.At(t17.a[it17], 1d);
Val dz_260 = J.At(t17.a[it17], 2d);
{ { Arr t18 = (kept15 ??= J.It(J.A(1d, (-1d)))); for (int it18 = 0; it18 < t18.n; it18++) { Val f_261 = t18.a[it18];
{ _ = J.M(w_248, N.add, ref S[191], egg_8(J.N(q_258), J.N(q_258), 0.008d, Val.Null, 12d, default(Val)), c_259, J.A((J.N(e_247) * J.N(J.Add(x_251, (Val)(((J.N(rx_249) * 0.35d) * Lib.Cos(J.N(a_253))))))), J.Add(y_252, (Val)(((J.N(rx_249) * 0.35d) * Lib.Sin(J.N(a_253))))), J.Add(z_254, (Val)((J.N(f_261) * J.N(dz_260))))));
} } }
} } }
} } }
return J.M(w_248, N.mesh, ref S[192], wm_242, g_237, J.A((J.N(e_247) * 0.1d), 0.64d, (-0.02d)));
}));
return J.O(L3, g_237, J.F1((self38, t_262) => { double f_263 = default(double);
f_263 = (Lib.Sin((J.N(t_262) * 13d)) * 0.6d);
_ = J.M(wings_243, N.forEach, ref S[193], J.F2((_39, w_264, i_265) => (Val)(J.Set(J.Get(w_264, N.rotation, ref S[195]), N.y, ref S[196], ((J.T(i_265) ? (-1d) : 1d) * (0.35d + (f_263 * 0.8d)))))));
return default(Val);
}));
}), J.F0((self40) => { Val m_267 = default(Val);
Val s_268 = default(Val);
double O_269 = default(double);
double Y_271 = default(double);
Val bel_272 = default(Val);
Val tm_274 = default(Val);
Val hd_275 = default(Val);
Val h_276 = default(Val);
Val ears_277 = default(Val);
Val g_266 = (Val)new Three.Group();
m_267 = skin_7(J.O(L1, 3d, 1051680d));
s_268 = J.New((Val)Sculpt_13);
O_269 = 9404400d;
double K_270 = 15261951d;
Y_271 = 16765562d;
bel_272 = mix_14(K_270, O_269);
_ = J.M(s_268, N.add, ref S[197], egg_8(0.17d, 0.19d, 0.27d, default(Val), default(Val), default(Val)), J.F1((_41, v_278) => J.C(bel_272, ((J.Yn(v_278, ref S[198]) + 0.09d) * 7d))), J.A(0d, 0.32d, (-0.04d)), J.A((-0.35d), 0d, 0d));
_ = J.M(s_268, N.pair, ref S[199], J.F1((_42, e_279) => { _ = J.M(s_268, N.add, ref S[200], egg_8(0.075d, 0.12d, 0.13d, default(Val), default(Val), default(Val)), O_269, J.A((J.N(e_279) * 0.14d), 0.2d, (-0.16d)));
_ = J.M(s_268, N.add, ref S[201], egg_8(0.05d, 0.035d, 0.12d, default(Val), default(Val), default(Val)), Y_271, J.A((J.N(e_279) * 0.14d), 0.04d, (-0.06d)));
_ = J.M(s_268, N.add, ref S[202], tube_10(J.A(J.A((J.N(e_279) * 0.09d), 0.34d, 0.12d), J.A((J.N(e_279) * 0.1d), 0.18d, 0.2d), J.A((J.N(e_279) * 0.09d), 0.05d, 0.2d)), J.A(0.05d, 0.038d, 0.045d), 8d, 0d, default(Val)), J.F1((_43, v_280) => ((J.Yn(v_280, ref S[204]) < 0.1d) ? C_4((Val)(Y_271)) : C_4((Val)(O_269)))));
return default(Val);
}));
_ = J.M(s_268, N.mesh, ref S[205], m_267, g_266);
Val tl_273 = J.New((Val)Sculpt_13);
_ = J.M(tl_273, N.add, ref S[206], tube_10(J.A(J.A(0d, 0d, 0d), J.A(0d, 0.02d, (-0.2d)), J.A(0d, 0.26d, (-0.36d)), J.A(0d, 0.52d, (-0.26d)), J.A(0d, 0.6d, (-0.06d)), J.A(0d, 0.48d, 0.02d)), J.A(0.05d, 0.09d, 0.13d, 0.14d, 0.11d, 0.03d), 12d, 26d, default(Val)), J.F1((_44, v_281) => ((Lib.Sin(((J.Yn(v_281, ref S[209]) * 26d) - (J.Zn(v_281, ref S[210]) * 8d))) > 0.35d) ? C_4((Val)(Y_271)) : C_4((Val)(O_269)))));
tm_274 = J.M(tl_273, N.mesh, ref S[211], m_267, g_266, J.A(0d, 0.28d, (-0.24d)));
hd_275 = J.New((Val)Sculpt_13);
_ = J.M(hd_275, N.add, ref S[212], egg_8(0.2d, 0.17d, 0.19d, J.F1((_45, v_282) => { if ((J.Zn(v_282, ref S[214]) > 0d)) { double k_283 = (1d - (J.Zn(v_282, ref S[215]) * 1.5d));
_ = J.Set(v_282, N.x, ref S[217], (J.Xn(v_282, ref S[216]) * k_283));
_ = J.Set(v_282, N.y, ref S[219], (J.Yn(v_282, ref S[218]) * (k_283 * 1.05d)));
}
return default(Val);
}), default(Val), default(Val)), O_269);
_ = J.M(hd_275, N.add, ref S[220], egg_8(0.085d, 0.06d, 0.07d, default(Val), default(Val), default(Val)), K_270, J.A(0d, (-0.05d), 0.145d));
_ = J.M(hd_275, N.add, ref S[221], egg_8(0.028d, 0.022d, 0.02d, Val.Null, 8d, default(Val)), 3811408d, J.A(0d, (-0.02d), 0.212d));
_ = J.M(hd_275, N.pair, ref S[222], J.F1((_46, e_284) => { _ = eye_17(hd_275, (J.N(e_284) * 0.1d), 0.025d, 0.125d, 0.05d, (J.N(e_284) * 0.6d));
_ = J.M(hd_275, N.add, ref S[223], egg_8(0.03d, 0.018d, 0.012d, Val.Null, 8d, default(Val)), Y_271, J.A((J.N(e_284) * 0.09d), 0.105d, 0.115d), J.A(0d, (J.N(e_284) * 0.6d), (J.N(e_284) * (-0.3d))));
return default(Val);
}));
h_276 = J.M(hd_275, N.mesh, ref S[224], m_267, g_266, J.A(0d, 0.56d, 0.14d));
ears_277 = J.M(J.A((-1d), 1d), N.map, ref S[225], J.F1((_47, e_285) => { Val q_286 = J.New((Val)Sculpt_13);
_ = J.M(q_286, N.add, ref S[226], egg_8(0.095d, 0.24d, 0.035d, J.F2((_48, v_288, u_289) => { _ = J.Set(v_288, N.x, ref S[231], (J.Xn(v_288, ref S[227]) * ((J.Yn(u_289, ref S[229]) > 0d) ? (1d - (J.Yn(u_289, ref S[230]) * 0.45d)) : 1d)));
return default(Val);
}), default(Val), default(Val)), O_269, J.A(0d, 0.2d, 0d));
_ = J.M(q_286, N.add, ref S[232], egg_8(0.06d, 0.18d, 0.03d, J.F2((_49, v_290, u_291) => { _ = J.Set(v_290, N.x, ref S[237], (J.Xn(v_290, ref S[233]) * ((J.Yn(u_291, ref S[235]) > 0d) ? (1d - (J.Yn(u_291, ref S[236]) * 0.45d)) : 1d)));
return default(Val);
}), default(Val), default(Val)), 16758984d, J.A(0d, 0.19d, 0.014d));
Val o_287 = J.M(q_286, N.mesh, ref S[238], m_267, h_276, J.A((J.N(e_285) * 0.1d), 0.11d, (-0.03d)));
_ = J.Set(J.Get(o_287, N.rotation, ref S[240]), N.z, ref S[241], ((-J.N(e_285)) * 0.45d));
return o_287;
}));
return J.O(L3, g_266, J.F2((self50, t_292, go_293) => { double tw_294 = default(double);
_ = J.Set(J.Get(tm_274, N.rotation, ref S[243]), N.z, ref S[244], (Lib.Sin((J.N(t_292) * (J.T(go_293) ? 11d : 2d))) * 0.22d));
tw_294 = (Lib.Max(0d, (Lib.Sin((J.N(t_292) * 2.3d)) - 0.85d)) * 2.4d);
_ = J.M(ears_277, N.forEach, ref S[245], J.F2((_51, q_295, i_296) => { _ = J.Set(J.Get(q_295, N.rotation, ref S[247]), N.x, ref S[248], (J.T(go_293) ? (-0.7d) : ((-tw_294) * (J.T(i_296) ? 1d : 0.2d))));
return default(Val);
}));
_ = J.Set(J.Get(h_276, N.rotation, ref S[250]), N.y, ref S[251], (J.T(go_293) ? 0d : (Lib.Sin((J.N(t_292) * 0.8d)) * 0.4d)));
return default(Val);
}));
}));
BEASTS_24 = J.O(L5, J.F1((self52, g_348) => { double B_349 = default(double);
double D_350 = default(double);
double I_351 = default(double);
Val iron_353 = default(Val);
Val t_356 = default(Val);
Val a_359 = default(Val);
B_349 = 13672528d;
D_350 = 9069104d;
I_351 = 5657696d;
Val brass_352 = skin_7(J.O(L6, 2759174d, 4d));
iron_353 = skin_7(J.O(L7, 4d));
Val rivets_354(Val s_362, double n_363, double R_364, double y_365, double z_366, double c_367) { { double k_368 = 0d;
for (; (k_368 < n_363); k_368++) { { double a_369 = ((k_368 / n_363) * TAU_5);
_ = J.M(s_362, N.add, ref S[252], egg_8(0.07d, 0.07d, 0.05d, Val.Null, 8d, default(Val)), c_367, J.A((Lib.Sin(a_369) * R_364), (y_365 + (Lib.Cos(a_369) * R_364)), z_366));
} } }
return default(Val);
}
Val legs_355 = J.M(J.A((-1d), 1d), N.map, ref S[253], J.F1((_54, e_370) => { Val h_371 = grp_19(g_348, J.A((J.N(e_370) * 0.95d), 3d, 0d));
Val s_372 = J.New((Val)Sculpt_13);
_ = J.M(s_372, N.add, ref S[254], egg_8(0.5d, 0.45d, 0.5d, default(Val), default(Val), default(Val)), I_351, J.A(0d, (-0.1d), 0d));
_ = J.M(s_372, N.add, ref S[255], tube_10(J.A(J.A(0d, (-0.2d), 0d), J.A(0d, (-1.3d), 0.05d)), J.A(0.34d, 0.3d), 14d, 0d, default(Val)), I_351);
_ = J.M(s_372, N.add, ref S[256], egg_8(0.44d, 0.42d, 0.46d, default(Val), default(Val), default(Val)), B_349, J.A(0d, (-1.4d), 0.1d));
_ = J.M(s_372, N.add, ref S[257], lathe_11(J.M(J.A(J.A(0.32d, (-1.6d)), J.A(0.55d, (-2.3d)), J.A(0.68d, (-2.75d)), J.A(0.7d, (-2.95d)), J.A(0.01d, (-2.97d))), N.reverse, ref S[258]), default(Val), 28d), B_349);
_ = J.M(s_372, N.add, ref S[259], egg_8(0.62d, 0.3d, 0.95d, J.F1((_55, v_373) => { _ = J.Set(v_373, N.y, ref S[261], Lib.Max(J.Yn(v_373, ref S[260]), (-0.12d)));
return default(Val);
}), 22d, 2.6d), D_350, J.A(0d, (-2.86d), 0.3d));
_ = J.M(s_372, N.mesh, ref S[262], iron_353, h_371);
return h_371;
}));
t_356 = J.New((Val)Sculpt_13);
_ = J.M(t_356, N.add, ref S[263], egg_8(1.65d, 1.5d, 1.15d, J.F2((_56, v_374, u_375) => { double k_376 = (1d + (J.Yn(u_375, ref S[264]) * 0.12d));
_ = J.Set(v_374, N.x, ref S[266], (J.Xn(v_374, ref S[265]) * k_376));
return default(Val);
}), 40d, 3.4d), B_349, J.A(0d, 4.5d, 0d));
{ Arr t24 = (kept16 ??= J.It(J.A(3.45d, 5.6d))); for (int it24 = 0; it24 < t24.n; it24++) { Val y_377 = t24.a[it24];
{ _ = J.M(t_356, N.add, ref S[267], egg_8(1.68d, 0.12d, 1.2d, Val.Null, 36d, 3d), D_350, J.A(0d, y_377, 0d));
} } }
_ = J.M(t_356, N.add, ref S[268], lathe_11(J.A(J.A(0.6d, 0d), J.A(0.75d, 0.12d), J.A(0.62d, 0.3d), J.A(0.5d, 0.32d)), default(Val), 28d), D_350, J.A(0d, 5.85d, 0d));
_ = J.M(t_356, N.pair, ref S[269], J.F1((_57, e_378) => { _ = J.M(t_356, N.add, ref S[270], egg_8(0.72d, 0.62d, 0.72d, J.F1((_58, v_379) => { _ = J.Set(v_379, N.y, ref S[272], Lib.Max(J.Yn(v_379, ref S[271]), (-0.2d)));
return default(Val);
}), default(Val), default(Val)), B_349, J.A((J.N(e_378) * 1.85d), 5.35d, 0d), J.A(0d, 0d, (J.N(e_378) * (-0.35d))));
_ = J.M(t_356, N.add, ref S[273], tube_10(J.A(J.A((J.N(e_378) * 0.95d), 5.9d, 0.75d), J.A((J.N(e_378) * 1.25d), 4.6d, 1.12d), J.A((J.N(e_378) * 0.95d), 3.35d, 0.95d)), J.A(0.07d, 0.09d, 0.07d), 8d, 0d, default(Val)), D_350);
return default(Val);
}));
_ = J.M(t_356, N.add, ref S[274], lathe_11(J.A(J.A(0.86d, (-0.06d)), J.A(1d, 0.02d), J.A(1d, 0.12d), J.A(0.84d, 0.16d)), default(Val), 28d), D_350, J.A(0d, 4.4d, 1.02d), J.A((Math.PI / 2d), 0d, 0d));
_ = rivets_354(t_356, 10d, 0.93d, 4.4d, 1.2d, 15782026d);
_ = J.M(t_356, N.add, ref S[275], egg_8(0.82d, 0.8d, 0.82d, J.F1((_59, v_380) => { _ = J.Set(v_380, N.y, ref S[277], Lib.Max(J.Yn(v_380, ref S[276]), (-0.45d)));
return default(Val);
}), default(Val), default(Val)), B_349, J.A(0d, 6.62d, 0.05d));
_ = J.M(t_356, N.add, ref S[278], egg_8(0.88d, 0.12d, 0.9d, default(Val), default(Val), default(Val)), D_350, J.A(0d, 6.25d, 0.05d));
_ = J.M(t_356, N.add, ref S[279], blade_12((Val)(1.5d), 0.5d, 0d, 0.3d), 12077114d, J.A(0d, 7.05d, 0.75d), J.A((-1.45d), 0d, 0d), J.A(0.4d, 1d, 1d));
_ = J.M(t_356, N.add, ref S[280], egg_8(0.09d, 0.42d, 0.85d, default(Val), default(Val), default(Val)), 12077114d, J.A(0d, 7.3d, (-0.05d)));
_ = J.M(t_356, N.add, ref S[281], lathe_11(J.A(J.A(0.36d, (-0.06d)), J.A(0.46d, 0.02d), J.A(0.44d, 0.14d), J.A(0.32d, 0.14d)), default(Val), 28d), D_350, J.A(0d, 6.62d, 0.78d), J.A((Math.PI / 2d), 0d, 0d));
{ double k_381 = (-2d);
for (; (k_381 <= 2d); k_381++) { { _ = J.M(t_356, N.add, ref S[282], egg_8(0.05d, 0.16d, 0.05d, Val.Null, 8d, default(Val)), D_350, J.A((k_381 * 0.14d), 6.08d, (0.86d - (Math.Abs(k_381) * 0.04d))));
} } }
Val torso_357 = J.M(t_356, N.mesh, ref S[283], brass_352, g_348);
Val eye_358 = glowEye_20(g_348, g_348, egg_8(0.3d, 0.3d, 0.16d, default(Val), default(Val), default(Val)), 10152191d, J.A(0d, 6.62d, 0.86d), 0d);
a_359 = J.New((Val)Sculpt_13);
_ = J.M(a_359, N.pair, ref S[284], J.F1((_60, e_382) => { _ = J.M(a_359, N.add, ref S[285], tube_10(J.A(J.A((J.N(e_382) * 1.95d), 5.2d, 0d), J.A((J.N(e_382) * 2.2d), 4.3d, 0d), J.A((J.N(e_382) * 2.1d), 3.5d, 0.3d)), J.A(0.3d, 0.26d, 0.28d), 12d, 0d, default(Val)), I_351);
_ = J.M(a_359, N.add, ref S[286], egg_8(0.36d, 0.34d, 0.36d, default(Val), default(Val), default(Val)), B_349, J.A((J.N(e_382) * 2.2d), 4.25d, 0d));
_ = J.M(a_359, N.add, ref S[287], lathe_11(J.A(J.A(0.36d, (-0.5d)), J.A(0.46d, 0d), J.A(0.34d, 0.5d)), default(Val), 28d), B_349, J.A((J.N(e_382) * 2.12d), 3.4d, 0.28d), J.A((-0.3d), 0d, 0d));
_ = J.M(a_359, N.add, ref S[288], egg_8(0.44d, 0.42d, 0.46d, Val.Null, 20d, 2.8d), D_350, J.A((J.N(e_382) * 2.08d), 2.72d, 0.5d));
{ double k_383 = 0d;
for (; (k_383 < 3d); k_383++) { { _ = J.M(a_359, N.add, ref S[289], egg_8(0.12d, 0.26d, 0.16d, default(Val), default(Val), default(Val)), D_350, J.A(((J.N(e_382) * 2.08d) + ((k_383 - 1d) * 0.26d)), 2.4d, 0.66d));
} } }
return default(Val);
}));
_ = J.M(a_359, N.add, ref S[290], egg_8(1d, 0.45d, 0.8d, default(Val), default(Val), default(Val)), I_351, J.A(0d, 3d, 0d));
_ = J.M(a_359, N.mesh, ref S[291], iron_353, g_348);
Val d_360 = J.New((Val)Sculpt_13);
_ = J.M(d_360, N.add, ref S[292], egg_8(0.84d, 0.84d, 0.14d, default(Val), default(Val), default(Val)), I_351, J.A(0d, 0d, 0d));
{ Arr t25 = (kept17 ??= J.It(J.A((-0.35d), 0d, 0.35d))); for (int it25 = 0; it25 < t25.n; it25++) { Val q_384 = t25.a[it25];
{ _ = J.M(d_360, N.add, ref S[293], egg_8((0.55d - (Math.Abs(J.N(q_384)) * 0.4d)), 0.06d, 0.07d, Val.Null, 12d, default(Val)), 3025974d, J.A(0d, q_384, 0.14d));
} } }
_ = rivets_354(d_360, 8d, 0.66d, 0d, 0.09d, 9078932d);
Val door_361 = J.M(d_360, N.mesh, ref S[294], iron_353, g_348, J.A(0d, 4.4d, 1.12d));
return J.O(L8, legs_355, torso_357, eye_358, door_361, brass_352);
}), J.F2((self61, g_385, mat_386) => { Val s_387 = default(Val);
Val D_388 = default(Val);
s_387 = J.New((Val)Sculpt_13);
D_388 = mix_14(9079472d, 16777215d);
_ = J.M(s_387, N.add, ref S[295], lathe_11(J.A(J.A(0.25d, (-0.6d)), J.A(0.75d, 0.4d), J.A(1.05d, 1.6d), J.A(1.15d, 2.8d), J.A(1.35d, 3.9d), J.A(1.2d, 4.5d), J.A(0.6d, 4.95d), J.A(0.3d, 5d)), J.F3((_62, v_392, a_393, k_394) => { double f_395 = (1d - J.N(k_394));
_ = J.M(v_392, N.multiplyScalar, ref S[296], 1d);
double w_396 = ((1d + ((f_395 * 0.24d) * Lib.Sin((J.N(a_393) * 7d)))) + ((f_395 * 0.1d) * Lib.Sin(((J.N(a_393) * 13d) + 1d))));
_ = J.Set(v_392, N.x, ref S[298], (J.Xn(v_392, ref S[297]) * w_396));
_ = J.Set(v_392, N.z, ref S[300], (J.Zn(v_392, ref S[299]) * (w_396 * 0.9d)));
_ = J.Set(v_392, N.z, ref S[302], (J.Zn(v_392, ref S[301]) - ((f_395 * f_395) * 0.8d)));
_ = J.Set(v_392, N.y, ref S[304], (J.Yn(v_392, ref S[303]) + (Math.Pow(f_395, 3d) * ((Lib.Sin((J.N(a_393) * 5d)) * 0.8d) + (Lib.Sin(((J.N(a_393) * 9d) + 2d)) * 0.45d)))));
return default(Val);
}), 56d), J.F1((_63, v_397) => J.C(D_388, (J.Yn(v_397, ref S[305]) / 5d))));
_ = J.M(s_387, N.pair, ref S[306], J.F1((_64, e_398) => { _ = J.M(s_387, N.add, ref S[307], tube_10(J.A(J.A((J.N(e_398) * 0.95d), 4.25d, 0d), J.A((J.N(e_398) * 1.75d), 3.5d, 0.4d), J.A((J.N(e_398) * 2d), 2.7d, 1.2d)), J.A(0.36d, 0.42d, 0.62d), 14d, 0d, default(Val)), J.F1((_65, v_399) => J.C(D_388, (J.Yn(v_399, ref S[308]) / 5d))));
{ double k_400 = 0d;
for (; (k_400 < 4d); k_400++) { { _ = J.M(s_387, N.add, ref S[309], tube_10(J.A(J.A(0d, 0d, 0d), J.A((J.N(e_398) * 0.05d), (-0.3d), 0.3d), J.A(0d, (-0.75d), 0.42d)), J.A(0.075d, 0.06d, 0.01d), 7d, 0d, default(Val)), 14673151d, J.A(((J.N(e_398) * 2d) + ((k_400 - 1.5d) * 0.2d)), 2.75d, 1.35d));
} } }
{ double k_401 = 0d;
for (; (k_401 < 5d); k_401++) { { _ = J.M(s_387, N.add, ref S[310], blade_12((Val)((1.1d - ((k_401 % 2d) * 0.4d))), 0.34d, 0.25d, 0.35d), 11053260d, J.A((J.N(e_398) * (1.8d + ((k_401 % 3d) * 0.14d))), 2.75d, (0.75d + (k_401 * 0.1d))), J.A(Math.PI, k_401, 0d));
} } }
return default(Val);
}));
Val body_389 = J.M(s_387, N.mesh, ref S[311], mat_386, g_385);
Val h_390 = J.New((Val)Sculpt_13);
_ = J.M(h_390, N.add, ref S[312], egg_8(0.98d, 1.05d, 1d, J.F2((_66, v_402, u_403) => { if ((J.Zn(u_403, ref S[314]) > 0.25d)) { double k_404 = Lib.Hypot(J.Xn(u_403, ref S[315]), ((J.Yn(u_403, ref S[316]) * 0.85d) + 0.12d));
if ((k_404 < 0.72d)) { _ = J.Set(v_402, N.z, ref S[318], (J.Zn(v_402, ref S[317]) - ((0.72d - k_404) * 1.5d)));
}
}
if ((J.Yn(u_403, ref S[320]) > 0.4d)) { _ = J.Set(v_402, N.z, ref S[323], (J.Zn(v_402, ref S[321]) - ((J.Yn(u_403, ref S[322]) - 0.4d) * 1.5d)));
_ = J.Set(v_402, N.y, ref S[326], (J.Yn(v_402, ref S[324]) + ((J.Yn(u_403, ref S[325]) - 0.4d) * 0.45d)));
}
return default(Val);
}), 40d, default(Val)), J.F1((_67, v_405) => ((((J.Zn(v_405, ref S[328]) > 0d) && (J.Zn(v_405, ref S[330]) < 0.62d)) && (Lib.Hypot(J.Xn(v_405, ref S[333]), ((J.Yn(v_405, ref S[334]) * 0.85d) + 0.12d)) < 0.68d)) ? C_4((Val)(2368572d)) : C_4((Val)(15790335d)))));
Val headM_391 = J.M(h_390, N.mesh, ref S[335], mat_386, g_385, J.A(0d, 5.35d, 0.1d));
_ = J.Set(body_389, N.castShadow, ref S[337], J.Set(headM_391, N.castShadow, ref S[336], false));
return J.O(L9, body_389, headM_391, J.M(J.A((-1d), 1d), N.map, ref S[338], J.F1((_68, e_406) => glowEye_20(g_385, g_385, lidded_21(0.19d, e_406, 0.35d, 0.5d), 14214399d, J.A((J.N(e_406) * 0.3d), 5.33d, 0.72d), 0d))));
}), J.F2((self69, b_407, hide_408) => { Val h_414 = default(Val);
Val s_409 = J.New((Val)Sculpt_13);
Val back_410 = mix_14(16045728d, 16777215d);
double A_411 = 15255690d;
Val pts_412 = J.A(J.A(0d, (-2d), 0d), J.A(0d, 0.4d, (-0.2d)), J.A(0d, 2.4d, (-1d)), J.A(0d, 4.4d, (-1.6d)), J.A(0d, 6.1d, (-1.3d)), J.A(0d, 6.75d, (-0.2d)));
_ = J.M(s_409, N.add, ref S[339], tube_10(pts_412, J.A(1.5d, 1.45d, 1.3d, 1.15d, 1d, 0.95d), 26d, 90d, J.F1((_70, t_415) => (Val)((1d + (0.07d * Math.Pow(Math.Abs(Lib.Sin((J.N(t_415) * 34d))), 0.5d)))))), J.F1((_71, v_416) => ((J.Zn(v_416, ref S[344]) > (((-0.75d) - (Lib.Max(0d, (J.Yn(v_416, ref S[345]) - 5d)) * (-0.9d))) + ((J.Yn(v_416, ref S[347]) < 1d) ? 1.2d : 0d))) ? C_4((Val)(16773328d)) : C_4((Val)(13146722d)))));
{ double k_417 = 0d;
for (; (k_417 < 9d); k_417++) { { double t_418 = (0.12d + (k_417 * 0.095d));
Val c_419 = J.M((Val)new Three.CatmullRomCurve3(J.M(pts_412, N.map, ref S[348], J.F1((_72, q_420) => J.CSN(V_3_v, default(Val), J.A0().AddAll(q_420))))), N.getPoint, ref S[349], t_418);
_ = J.M(s_409, N.add, ref S[350], egg_8((0.75d - (k_417 * 0.045d)), 0.34d, 0.6d, J.F2((_73, v_421, u_422) => { if ((J.Zn(u_422, ref S[352]) < 0d)) { _ = J.Set(v_421, N.y, ref S[356], (J.Yn(v_421, ref S[353]) + ((J.Zn(u_422, ref S[354]) * J.Zn(u_422, ref S[355])) * 0.35d)));
}
return default(Val);
}), default(Val), default(Val)), 9067060d, J.A(J.X(c_419, ref S[357]), (J.Yn(c_419, ref S[358]) + 0.1d), ((J.Zn(c_419, ref S[359]) - 1.12d) + (k_417 * 0.045d))), J.A(0.5d, 0d, 0d));
} } }
_ = J.M(s_409, N.mesh, ref S[360], hide_408, b_407);
Val head_413 = grp_19(b_407, J.A(0d, 6.75d, (-0.1d)));
h_414 = J.New((Val)Sculpt_13);
_ = J.M(h_414, N.add, ref S[361], egg_8(1.05d, 0.95d, 0.9d, default(Val), default(Val), default(Val)), 12092750d, J.A(0d, 0d, 0.15d));
{ double k_423 = 0d;
for (; (k_423 < 4d); k_423++) { { double a_424 = ((Math.PI / 4d) + ((k_423 * Math.PI) / 2d));
double sx_425 = Lib.Sin(a_424);
double cy_426 = Lib.Cos(a_424);
Val pt_427 = J.New((Val)Sculpt_13);
_ = J.M(pt_427, N.add, ref S[362], egg_8(0.5d, 0.17d, 0.85d, J.F2((_74, v_429, u_430) => { _ = J.Set(v_429, N.x, ref S[365], (J.Xn(v_429, ref S[363]) * (1d - (Lib.Max(0d, J.Zn(u_430, ref S[364])) * 0.55d))));
_ = J.Set(v_429, N.y, ref S[371], (J.Yn(v_429, ref S[366]) + ((J.Zn(u_430, ref S[367]) * J.Zn(u_430, ref S[368])) * ((J.Zn(u_430, ref S[370]) > 0d) ? (-0.18d) : 0d))));
return default(Val);
}), default(Val), default(Val)), J.F1((_75, v_431) => ((J.Yn(v_431, ref S[373]) < (-0.02d)) ? C_4((Val)(13656154d)) : C_4((Val)(13144666d)))), J.A(0d, 0.52d, 1.15d), J.A((-0.42d), 0d, 0d));
{ double j_432 = 0d;
for (; (j_432 < 4d); j_432++) { { { Arr t26 = (kept18 ??= J.It(J.A((-1d), 1d))); for (int it26 = 0; it26 < t26.n; it26++) { Val e_433 = t26.a[it26];
{ _ = J.M(pt_427, N.add, ref S[374], tube_10(J.A(J.A(0d, 0d, 0d), J.A(0d, (-0.2d), 0.02d)), J.A(0.07d, 0.01d), 6d, 0d, default(Val)), 16774364d, J.A((J.N(e_433) * (0.36d - (j_432 * 0.07d))), (0.42d + (j_432 * 0.09d)), (0.85d + (j_432 * 0.28d))));
} } }
} } }
_ = J.M(h_414, N.put, ref S[375], J.M(pt_427, N.geo, ref S[376]), 16777215d, J.M((Val)new Three.Matrix4(), N.makeRotationZ, ref S[377], (-a_424)));
double n_428 = J.Len(J.Get(pt_427, N.col, ref S[378]));
{ double i_434 = 0d;
for (; (i_434 < n_428); i_434++) { { _ = J.SetK(J.Get(h_414, N.col, ref S[382]), ((J.Len(J.Get(h_414, N.col, ref S[380])) - n_428) + i_434), J.At(J.Get(pt_427, N.col, ref S[381]), i_434));
} } }
} } }
_ = J.M(h_414, N.add, ref S[383], egg_8(0.55d, 0.55d, 0.2d, default(Val), default(Val), default(Val)), 4856348d, J.A(0d, 0d, 0.92d));
_ = J.M(h_414, N.pair, ref S[384], J.F1((_76, e_435) => { { double k_436 = 0d;
for (; (k_436 < 2d); k_436++) { { _ = J.M(h_414, N.add, ref S[385], tube_10(J.A(J.A((J.N(e_435) * 0.6d), (0.6d - (k_436 * 0.25d)), (-0.2d)), J.A((J.N(e_435) * 1.05d), (1.05d - (k_436 * 0.4d)), (-0.7d)), J.A((J.N(e_435) * 1.2d), (1.2d - (k_436 * 0.6d)), (-1.4d))), J.A(0.16d, 0.1d, 0.01d), 8d, 0d, default(Val)), 8014380d);
} } }
return default(Val);
}));
_ = J.M(h_414, N.mesh, ref S[386], hide_408, head_413);
{ Arr t28 = (kept19 ??= J.It(J.A((-1d), 1d))); for (int it28 = 0; it28 < t28.n; it28++) { Val e_437 = t28.a[it28];
{ _ = glowEye_20(b_407, head_413, lidded_21(0.2d, e_437, 0.35d, 0.4d), 16742954d, J.A((J.N(e_437) * 0.72d), 0.62d, 0.72d), (J.N(e_437) * 0.7d));
} } }
return J.O(L10, head_413);
}), J.F2((self77, g_438, body_439) => { Val s_440 = default(Val);
double N_441 = default(double);
double D_442 = default(double);
double P_443 = default(double);
Val belly_444 = default(Val);
s_440 = J.New((Val)Sculpt_13);
N_441 = 9084624d;
D_442 = 5925530d;
P_443 = 16777215d;
belly_444 = mix_14(P_443, N_441);
Val pale_445 = body_439;
_ = J.M(s_440, N.add, ref S[387], egg_8(0.85d, 0.82d, 1.6d, J.F2((_78, v_447, u_448) => { if ((J.Zn(u_448, ref S[389]) < 0d)) { _ = J.Set(v_447, N.x, ref S[392], (J.Xn(v_447, ref S[390]) * (1d + (J.Zn(u_448, ref S[391]) * 0.4d))));
_ = J.Set(v_447, N.y, ref S[395], (J.Yn(v_447, ref S[393]) * (1d + (J.Zn(u_448, ref S[394]) * 0.35d))));
}
return default(Val);
}), default(Val), default(Val)), J.F1((_79, v_449) => J.C(belly_444, ((J.Yn(v_449, ref S[396]) * 1.6d) + 1d))));
_ = J.MN(s_440, N.shag, ref S[397], J.L(J.A(0d, 0.02d, 0.1d), J.A(0.86d, 0.8d, 1.45d), 190d, 0.42d, 0.14d, J.F1((_80, u_450) => J.C(belly_444, ((J.Yn(u_450, ref S[398]) * 1.4d) + 1d))), 0.8d));
_ = J.M(s_440, N.add, ref S[399], tube_10(J.A(J.A(0d, 0.2d, 1d), J.A(0d, 0.55d, 1.5d), J.A(0d, 0.75d, 1.85d)), J.A(0.6d, 0.55d, 0.5d), 16d, 0d, default(Val)), N_441);
_ = J.M(s_440, N.add, ref S[400], egg_8(0.54d, 0.5d, 0.56d, default(Val), default(Val), default(Val)), N_441, J.A(0d, 0.8d, 1.85d));
_ = J.M(s_440, N.add, ref S[401], egg_8(0.4d, 0.3d, 0.3d, default(Val), default(Val), default(Val)), P_443, J.A(0d, 0.62d, 2.08d));
_ = J.M(s_440, N.add, ref S[402], tube_10(J.A(J.A(0d, 0.72d, 2.25d), J.A(0d, 0.72d, 2.62d), J.A(0d, 0.42d, 2.84d)), J.A(0.21d, 0.17d, 0.015d), 12d, 0d, default(Val)), 15775804d);
_ = J.M(s_440, N.pair, ref S[403], J.F1((_81, e_451) => { _ = J.M(s_440, N.add, ref S[404], egg_8(0.12d, 0.05d, 0.3d, default(Val), default(Val), default(Val)), D_442, J.A((J.N(e_451) * 0.3d), 1.02d, 2.12d), J.A(0.35d, (J.N(e_451) * 0.35d), (J.N(e_451) * (-0.35d))));
{ double k_452 = 0d;
for (; (k_452 < 3d); k_452++) { { _ = J.M(s_440, N.add, ref S[405], blade_12((Val)((0.95d - (k_452 * 0.15d))), 0.2d, (-0.25d), 0.35d), (J.T(k_452) ? N_441 : 16769162d), J.A((J.N(e_451) * (0.12d + (k_452 * 0.1d))), 1.15d, (1.75d - (k_452 * 0.1d))), J.A(((-1.15d) - (k_452 * 0.18d)), 0d, ((-J.N(e_451)) * 0.3d)));
} } }
_ = J.M(s_440, N.add, ref S[406], tube_10(J.A(J.A((J.N(e_451) * 0.35d), (-0.6d), 0.1d), J.A((J.N(e_451) * 0.38d), (-0.95d), 0.15d)), J.A(0.2d, 0.1d), 10d, 0d, default(Val)), D_442);
{ double k_453 = (-1d);
for (; (k_453 <= 1d); k_453++) { { _ = J.M(s_440, N.add, ref S[407], tube_10(J.A(J.A((J.N(e_451) * 0.38d), (-0.95d), 0.15d), J.A(((J.N(e_451) * 0.38d) + (k_453 * 0.14d)), (-1.05d), 0.42d), J.A(((J.N(e_451) * 0.38d) + (k_453 * 0.17d)), (-1.22d), 0.5d)), J.A(0.07d, 0.06d, 0.01d), 7d, 0d, default(Val)), 14723136d);
} } }
return default(Val);
}));
{ double k_454 = (-3d);
for (; (k_454 <= 3d); k_454++) { { _ = J.M(s_440, N.add, ref S[408], blade_12((Val)((1.7d - (Math.Abs(k_454) * 0.12d))), 0.42d, 0.06d, 0.35d), J.F1((_82, v_455) => ((J.Yn(v_455, ref S[410]) > 1.15d) ? C_4((Val)(P_443)) : C_4((Val)(D_442)))), J.A((k_454 * 0.1d), (0.1d + (Math.Abs(k_454) * (-0.02d))), (-1.2d)), J.A((((-Math.PI) / 2d) - 0.08d), 0d, (k_454 * 0.17d)));
} } }
_ = J.M(s_440, N.mesh, ref S[411], body_439, g_438);
Val wings_446 = J.M(J.A((-1d), 1d), N.map, ref S[412], J.F1((_83, e_456) => { Val w_457 = grp_19(g_438, J.A((J.N(e_456) * 0.7d), 0.3d, 0.2d));
Val q_458 = J.New((Val)Sculpt_13);
_ = J.Set(w_457, N.sd, ref S[413], e_456);
_ = J.M(q_458, N.add, ref S[414], tube_10(J.A(J.A(0d, 0d, 0.2d), J.A((J.N(e_456) * 1.3d), 0.12d, 0.5d), J.A((J.N(e_456) * 2.7d), 0.08d, 0.25d)), J.A(0.34d, 0.24d, 0.13d), 12d, 0d, default(Val)), N_441);
{ double k_459 = 0d;
for (; (k_459 < 13d); k_459++) { { double L_463 = default(double);
double t_460 = (k_459 / 12d);
double x_461 = (0.15d + (t_460 * 2.7d));
double a_462 = (0.1d + ((t_460 * t_460) * 1.25d));
L_463 = ((1.5d + (t_460 * 0.95d)) - ((t_460 > 0.9d) ? 0.25d : 0d));
_ = J.M(q_458, N.add, ref S[415], blade_12((Val)(L_463), 0.46d, 0.05d, 0.35d), J.F1((_84, v_464) => ((J.Yn(v_464, ref S[417]) > (L_463 * 0.72d)) ? C_4((Val)(P_443)) : C_4((Val)(D_442)))), J.A((J.N(e_456) * x_461), (0.02d + ((k_459 % 2d) * 0.02d)), (0.35d - (t_460 * 0.15d))), J.A(((-Math.PI) / 2d), 0d, ((-J.N(e_456)) * a_462)));
if ((k_459 < 11d)) { _ = J.M(q_458, N.add, ref S[418], blade_12((Val)((L_463 * 0.52d)), 0.42d, 0.1d, 0.35d), N_441, J.A((J.N(e_456) * x_461), 0.12d, (0.42d - (t_460 * 0.12d))), J.A((((-Math.PI) / 2d) + 0.06d), 0d, (((-J.N(e_456)) * a_462) * 0.9d)));
}
if ((k_459 < 10d)) { _ = J.M(q_458, N.add, ref S[419], blade_12((Val)((L_463 * 0.28d)), 0.36d, 0.12d, 0.35d), 12110058d, J.A((J.N(e_456) * x_461), 0.2d, (0.46d - (t_460 * 0.1d))), J.A((((-Math.PI) / 2d) + 0.1d), 0d, (((-J.N(e_456)) * a_462) * 0.8d)));
}
} } }
_ = J.M(q_458, N.mesh, ref S[420], body_439, w_457);
return w_457;
}));
{ Arr t29 = (kept20 ??= J.It(J.A((-1d), 1d))); for (int it29 = 0; it29 < t29.n; it29++) { Val e_465 = t29.a[it29];
{ _ = glowEye_20(g_438, g_438, lidded_21(0.13d, e_465, 0.3d, 0.5d), 14217471d, J.A((J.N(e_465) * 0.36d), 0.92d, 2.2d), (J.N(e_465) * 0.7d));
} } }
return J.O(L11, wings_446);
}), J.F3((self85, par_466, mat_467, k_468) => { Val s_470 = default(Val);
Val P_471 = default(Val);
double G_472 = default(double);
Val wide_473 = default(Val);
Val tall_474 = default(Val);
Val g_469 = grp_19(par_466, default(Val));
s_470 = J.New((Val)Sculpt_13);
P_471 = mix_14(12111044d, 16777215d);
G_472 = 14200928d;
wide_473 = J.GetK(J.A(1d, 0.84d, 1.14d), k_468);
tall_474 = J.GetK(J.A(1.08d, 1.3d, 0.95d), k_468);
_ = J.M(s_470, N.add, ref S[421], egg_8((0.82d * J.N(wide_473)), (1d * J.N(tall_474)), 0.55d, J.F2((_86, v_477, u_478) => { if ((J.Zn(u_478, ref S[423]) < (-0.1d))) { _ = J.Set(v_477, N.z, ref S[424], (-0.05d));
}
if ((J.Yn(u_478, ref S[426]) < 0d)) { _ = J.Set(v_477, N.x, ref S[429], (J.Xn(v_477, ref S[427]) * (1d + (J.Yn(u_478, ref S[428]) * 0.28d))));
}
double n_479 = (Math.Exp((-Math.Pow((J.Xn(u_478, ref S[430]) * 6d), 2d))) * Math.Exp((-Math.Pow(((J.Yn(u_478, ref S[431]) - 0.05d) * 3.2d), 2d))));
_ = J.Set(v_477, N.z, ref S[434], (J.Zn(v_477, ref S[432]) + ((Lib.Max(0d, J.Zn(u_478, ref S[433])) * n_479) * 0.24d)));
{ Arr t30 = (kept21 ??= J.It(J.A((-1d), 1d))); for (int it30 = 0; it30 < t30.n; it30++) { Val e_480 = t30.a[it30];
{ double d_481 = Lib.Hypot(((J.Xn(u_478, ref S[435]) - (J.N(e_480) * 0.4d)) * 3.6d), ((J.Yn(u_478, ref S[436]) - 0.2d) * 5d));
if (((d_481 < 1d) && (J.Zn(u_478, ref S[438]) > 0d))) { _ = J.Set(v_477, N.z, ref S[440], (J.Zn(v_477, ref S[439]) - ((1d - d_481) * 0.22d)));
}
} } }
return default(Val);
}), 40d, default(Val)), J.F1((_87, v_482) => J.C(P_471, ((J.Yn(v_482, ref S[441]) * 0.5d) + 0.7d))));
_ = J.M(s_470, N.pair, ref S[442], J.F1((_88, e_483) => { _ = J.M(s_470, N.add, ref S[443], egg_8(0.2d, (0.1d + (J.Eq(k_468, (Val)(1d)) ? 0.05d : 0d)), 0.07d, J.F1((_89, v_484) => { _ = J.Set(v_484, N.y, ref S[447], (J.Yn(v_484, ref S[444]) + ((J.Xn(v_484, ref S[445]) * J.Xn(v_484, ref S[446])) * (-2.2d))));
return default(Val);
}), default(Val), default(Val)), 792084d, J.A(((J.N(e_483) * 0.33d) * J.N(wide_473)), (0.2d * J.N(tall_474)), 0.46d), J.A(0d, (J.N(e_483) * 0.3d), 0d));
_ = J.M(s_470, N.add, ref S[448], tube_10(J.A(J.A((J.N(e_483) * 0.12d), (0.42d * J.N(tall_474)), 0.52d), J.A(((J.N(e_483) * 0.36d) * J.N(wide_473)), (0.52d * J.N(tall_474)), 0.46d), J.A(((J.N(e_483) * 0.6d) * J.N(wide_473)), (0.36d * J.N(tall_474)), 0.3d)), J.A(0.035d, 0.06d, 0.02d), 8d, 0d, default(Val)), G_472);
_ = J.M(s_470, N.add, ref S[449], tube_10(J.A(J.A(((J.N(e_483) * 0.34d) * J.N(wide_473)), 0.02d, 0.48d), J.A(((J.N(e_483) * 0.33d) * J.N(wide_473)), (-0.28d), 0.46d)), J.A(0.045d, 0.012d), 7d, 0d, default(Val)), G_472);
return default(Val);
}));
Val mw_475 = J.GetK(J.A(0.2d, 0.14d, 0.27d), k_468);
Val mh_476 = J.GetK(J.A(0.22d, 0.3d, 0.15d), k_468);
_ = J.M(s_470, N.add, ref S[450], egg_8(J.N(J.Add(mw_475, (Val)(0.06d))), J.N(J.Add(mh_476, (Val)(0.06d))), 0.08d, default(Val), default(Val), default(Val)), G_472, J.A(0d, ((-0.46d) * J.N(tall_474)), 0.41d));
_ = J.M(s_470, N.add, ref S[451], egg_8(J.N(mw_475), J.N(mh_476), 0.1d, default(Val), default(Val), default(Val)), 792084d, J.A(0d, ((-0.46d) * J.N(tall_474)), 0.42d));
_ = J.M(s_470, N.add, ref S[452], egg_8(0.1d, 0.13d, 0.06d, default(Val), default(Val), default(Val)), G_472, J.A(0d, (0.66d * J.N(tall_474)), 0.42d));
_ = J.M(s_470, N.add, ref S[453], egg_8(0.055d, 0.075d, 0.05d, default(Val), default(Val), default(Val)), 10154200d, J.A(0d, (0.66d * J.N(tall_474)), 0.46d));
_ = J.M(s_470, N.add, ref S[454], tube_10(J.M((Val)J.A0().AddAll(Lib.Array(13d)), N.map, ref S[455], J.F2((_90, __485, i_486) => { double a_487 = ((-2.1d) + ((J.N(i_486) / 12d) * 4.2d));
return J.A(((Lib.Sin(a_487) * 0.86d) * J.N(wide_473)), ((Lib.Cos(a_487) * 1.02d) * J.N(tall_474)), 0d);
})), J.A(0.05d, 0.1d, 0.12d, 0.1d, 0.05d), 10d, 40d, default(Val)), G_472);
{ double i_488 = 0d;
for (; (i_488 < 9d); i_488++) { { double a_489 = ((-1.5d) + (i_488 * 0.375d));
_ = J.M(s_470, N.add, ref S[456], blade_12((Val)((0.55d + ((i_488 == 4d) ? 0.35d : ((i_488 % 2d) * 0.16d)))), 0.24d, (-0.25d), 0.35d), (J.T((i_488 % 2d)) ? 8046776d : 15267054d), J.A(((Lib.Sin(a_489) * 0.82d) * J.N(wide_473)), ((Lib.Cos(a_489) * 0.98d) * J.N(tall_474)), (-0.06d)), J.A(0d, 0d, (-a_489)));
} } }
{ double i_490 = 0d;
for (; (i_490 < 9d); i_490++) { { double x_491 = (((i_490 - 4d) * 0.17d) * J.N(wide_473));
_ = J.M(s_470, N.add, ref S[457], blade_12((Val)(((1.9d - (Math.Abs((i_490 - 4d)) * 0.13d)) + ((i_490 % 2d) * 0.3d))), 0.3d, (-0.35d), 0.35d), (J.T((i_490 % 2d)) ? 9097408d : 13625568d), J.A(x_491, (-0.3d), ((-0.12d) - ((i_490 % 2d) * 0.06d))), J.A(Math.PI, 0d, (x_491 * 0.25d)));
} } }
_ = J.M(s_470, N.mesh, ref S[458], mat_467, g_469);
return g_469;
}), J.F3((self91, g_492, stalkM_493, capM_494) => { Val s_495 = default(Val);
Val T_496 = default(Val);
double D_497 = default(double);
Val R_500 = default(Val);
s_495 = J.New((Val)Sculpt_13);
T_496 = mix_14(14206112d, 16774368d);
D_497 = 11045480d;
_ = J.M(s_495, N.add, ref S[459], lathe_11(J.A(J.A(0.9d, 0.02d), J.A(1.5d, 0.05d), J.A(1.55d, 0.4d), J.A(1.2d, 1.1d), J.A(1.02d, 2d), J.A(1.08d, 2.8d), J.A(1.05d, 3.3d), J.A(0.7d, 3.85d), J.A(0.02d, 4d)), J.F3((_92, v_502, a_503, k_504) => { double w_505 = (1d + ((0.03d * Lib.Sin((J.N(a_503) * 9d))) * (1d - J.N(k_504))));
_ = J.Set(v_502, N.x, ref S[461], (J.Xn(v_502, ref S[460]) * w_505));
_ = J.Set(v_502, N.z, ref S[463], (J.Zn(v_502, ref S[462]) * w_505));
return default(Val);
}), 36d), J.F1((_93, v_506) => J.C(T_496, (J.Yn(v_506, ref S[464]) / 3d))));
_ = J.M(s_495, N.add, ref S[465], lathe_11(J.A(J.A(1d, 0.25d), J.A(1.35d, 0.08d), J.A(1.62d, (-0.28d)), J.A(1.5d, (-0.22d)), J.A(1.05d, 0.1d)), J.F2((_94, v_507, a_508) => { _ = J.Set(v_507, N.y, ref S[469], (J.Yn(v_507, ref S[466]) + ((Lib.Sin((J.N(a_508) * 11d)) * 0.09d) * (Lib.Hypot(J.Xn(v_507, ref S[467]), J.Zn(v_507, ref S[468])) - 1d))));
return default(Val);
}), 60d), 16771272d, J.A(0d, 1.55d, 0d));
_ = J.M(s_495, N.pair, ref S[470], J.F1((_95, e_509) => { _ = J.M(s_495, N.add, ref S[471], tube_10(J.A(J.A((J.N(e_509) * 0.85d), 1.75d, 0.25d), J.A((J.N(e_509) * 1.45d), 1.35d, 0.5d), J.A((J.N(e_509) * 1.35d), 1d, 0.95d)), J.A(0.24d, 0.24d, 0.2d), 12d, 0d, default(Val)), J.M(J.C(T_496, 0.8d), N.getHex, ref S[472]));
_ = J.M(s_495, N.add, ref S[473], egg_8(0.3d, 0.27d, 0.3d, default(Val), default(Val), default(Val)), 16773336d, J.A((J.N(e_509) * 1.33d), 0.98d, 1d));
_ = J.M(s_495, N.add, ref S[474], egg_8(0.5d, 0.26d, 0.68d, default(Val), default(Val), default(Val)), D_497, J.A((J.N(e_509) * 0.62d), 0.18d, 0.95d));
_ = J.M(s_495, N.add, ref S[475], tube_10(J.A(J.A((J.N(e_509) * 0.12d), 2.42d, 1.02d), J.A((J.N(e_509) * 0.42d), 2.72d, 1d), J.A((J.N(e_509) * 0.78d), 2.68d, 0.78d)), J.A(0.07d, 0.1d, 0.03d), 8d, 0d, default(Val)), 8018498d);
_ = J.M(s_495, N.add, ref S[476], egg_8(0.24d, 0.13d, 0.08d, default(Val), default(Val), default(Val)), 15243904d, J.A((J.N(e_509) * 0.66d), 1.98d, 0.8d), J.A(0d, (J.N(e_509) * 0.6d), 0d));
return default(Val);
}));
_ = J.M(s_495, N.add, ref S[477], tube_10(J.A(J.A((-0.34d), 1.86d, 0.98d), J.A(0d, 1.98d, 1.05d), J.A(0.34d, 1.86d, 0.98d)), J.A(0.03d, 0.05d, 0.03d), 8d, 0d, default(Val)), 5913136d);
_ = J.M(s_495, N.add, ref S[478], egg_8(0.17d, 0.14d, 0.16d, default(Val), default(Val), default(Val)), 15781800d, J.A(0d, 2.2d, 1.06d));
Val stalk_498 = J.M(s_495, N.mesh, ref S[479], stalkM_493, g_492);
{ Arr t31 = (kept22 ??= J.It(J.A((-1d), 1d))); for (int it31 = 0; it31 < t31.n; it31++) { Val e_510 = t31.a[it31];
{ Val w_511 = glowEye_20(g_492, g_492, lidded_21(0.27d, e_510, 0.3d, 0.45d), 16774880d, J.A((J.N(e_510) * 0.42d), 2.4d, 0.93d), (J.N(e_510) * 0.3d));
Val pu_512 = glowEye_20(g_492, w_511, egg_8(0.1d, 0.13d, 0.05d, default(Val), default(Val), default(Val)), 2757664d, J.A(((-J.N(e_510)) * 0.04d), (-0.06d), 0.1d), 0d);
_ = J.Set(J.Get(pu_512, N.scale, ref S[481]), N.y, ref S[482], 0.9d);
} } }
Val c_499 = J.New((Val)Sculpt_13);
R_500 = mix_14(13118032d, 16738930d);
_ = J.M(c_499, N.add, ref S[483], lathe_11(J.A(J.A(0.35d, 0.02d), J.A(0.7d, (-0.06d)), J.A(0.95d, (-0.12d)), J.A(1.02d, (-0.02d)), J.A(0.98d, 0.2d), J.A(0.84d, 0.5d), J.A(0.58d, 0.8d), J.A(0.28d, 0.96d), J.A(0.01d, 1d)), J.F2((_96, v_513, a_514) => { if ((J.Yn(v_513, ref S[485]) < 0.1d)) { _ = J.Set(v_513, N.y, ref S[487], (J.Yn(v_513, ref S[486]) + (Lib.Sin((J.N(a_514) * 8d)) * 0.02d)));
}
return default(Val);
}), 44d), J.F1((_97, v_515) => (((J.Yn(v_515, ref S[489]) < (-0.03d)) && (Lib.Hypot(J.Xn(v_515, ref S[492]), J.Zn(v_515, ref S[493])) < 0.97d)) ? C_4((Val)(16770244d)) : J.C(R_500, J.Y(v_515, ref S[494])))));
{ double k_516 = 0d;
for (; (k_516 < 13d); k_516++) { { double a_517 = (k_516 * 2.4d);
double t_518 = (0.2d + (Math.Sqrt((k_516 / 13d)) * 0.68d));
double y_519 = (Math.Sqrt((1d - (t_518 * t_518))) * 0.98d);
double r_520 = (0.06d + (((k_516 * 7d) % 4d) * 0.024d));
Val o_521 = (Val)new Three.Object3D();
_ = J.M(J.Get(o_521, N.position, ref S[495]), N.set, ref S[496], (Lib.Cos(a_517) * t_518), y_519, (Lib.Sin(a_517) * t_518));
_ = J.M(o_521, N.lookAt, ref S[497], ((Lib.Cos(a_517) * t_518) * 2d), (y_519 * 2d), ((Lib.Sin(a_517) * t_518) * 2d));
_ = J.M(J.Get(o_521, N.scale, ref S[498]), N.set, ref S[499], r_520, r_520, 0.04d);
_ = J.M(o_521, N.updateMatrix, ref S[500]);
_ = J.M(c_499, N.put, ref S[501], egg_8(1d, 1d, 1d, Val.Null, 10d, default(Val)), 16774372d, J.Get(o_521, N.matrix, ref S[502]));
} } }
{ double k_522 = 0d;
for (; (k_522 < 7d); k_522++) { { double a_523 = ((k_522 / 7d) * TAU_5);
_ = J.M(c_499, N.add, ref S[503], tube_10(J.A(J.A(0d, 0d, 0d), J.A(0d, 0.2d, 0d), J.A(0d, (0.36d + (J.T((k_522 % 2d)) ? 0d : 0.1d)), 0d)), J.A(0.07d, 0.06d, 0.005d), 7d, 0d, default(Val)), 15777872d, J.A((Lib.Sin(a_523) * 0.3d), 0.92d, (Lib.Cos(a_523) * 0.3d)), J.A((Lib.Cos(a_523) * 0.3d), 0d, ((-Lib.Sin(a_523)) * 0.3d)));
_ = J.M(c_499, N.add, ref S[504], egg_8(0.05d, 0.05d, 0.05d, Val.Null, 8d, default(Val)), (J.T((k_522 % 2d)) ? 10119935d : 7000319d), J.A((Lib.Sin(a_523) * 0.36d), 0.98d, (Lib.Cos(a_523) * 0.36d)));
} } }
Val capMesh_501 = J.M(c_499, N.mesh, ref S[505], capM_494, g_492, J.A(0d, 3.2d, 0d));
return J.O(L12, stalk_498, capMesh_501);
}), J.F2((self98, g_524, shellM_525) => { Val up_532 = default(Val);
double rib_526(double x_533, double z_534) => Lib.Cos((Lib.Atan2(x_533, (z_534 + 3.4d)) * 26d));
Val shell_527(bool up_535) => egg_8(3.05d, (up_535 ? 1.75d : 1.3d), 3d, J.F2((_101, v_536, u_537) => { double k_538 = rib_526(J.Xn(v_536, ref S[506]), J.Zn(v_536, ref S[507]));
double r_539 = Lib.Hypot(J.Xn(u_537, ref S[508]), J.Zn(u_537, ref S[509]));
double away_540 = Lib.Min(1d, ((J.Zn(v_536, ref S[510]) + 3.1d) / 1.6d));
if ((up_535 ? (J.Yn(u_537, ref S[512]) < 0d) : (J.Yn(u_537, ref S[514]) > 0d))) { _ = J.Set(v_536, N.y, ref S[515], ((-0.02d) * (up_535 ? 1d : (-1d))));
} else { _ = J.Set(v_536, N.y, ref S[517], (J.Yn(v_536, ref S[516]) + (((((up_535 ? 1d : (-1d)) * k_538) * 0.11d) * r_539) * away_540)));
}
if ((r_539 > 0.86d)) { _ = J.Set(v_536, N.y, ref S[519], (J.Yn(v_536, ref S[518]) + ((((k_538 * 0.16d) * away_540) * (r_539 - 0.86d)) / 0.14d)));
}
_ = J.Set(v_536, N.x, ref S[521], (J.Xn(v_536, ref S[520]) * (1d + ((r_539 > 0.9d) ? (k_538 * 0.02d) : 0d))));
return default(Val);
}), 84d, default(Val));
Val band_528(Val v_541) { double d_542 = Lib.Hypot(J.Xn(v_541, ref S[522]), (J.Zn(v_541, ref S[523]) + 2.8d));
Val a_543 = J.C(mix_14(10139864d, 15785192d), (0.5d + (0.5d * Lib.Sin((d_542 * 3.1d)))));
return J.M(a_543, N.lerp, ref S[524], C_4((Val)(5929626d)), (Lib.Max(0d, (-rib_526(J.Xn(v_541, ref S[525]), J.Zn(v_541, ref S[526])))) * 0.35d));
}
Val lo_529 = J.New((Val)Sculpt_13);
_ = J.M(lo_529, N.add, ref S[527], shell_527(false), J.F1((_103, v_544) => (((J.Yn(v_544, ref S[529]) > (-0.05d)) && (Lib.Hypot(J.Xn(v_544, ref S[532]), J.Zn(v_544, ref S[533])) < 2.75d)) ? C_4((Val)(15239840d)) : band_528(v_544))));
_ = J.M(lo_529, N.add, ref S[534], egg_8(2.3d, 0.35d, 2.1d, J.F2((_104, v_545, u_546) => { _ = J.Set(v_545, N.y, ref S[538], (J.Yn(v_545, ref S[535]) + ((Lib.Sin((J.Xn(u_546, ref S[536]) * 9d)) * 0.06d) + (Lib.Sin((J.Zn(u_546, ref S[537]) * 8d)) * 0.06d))));
return default(Val);
}), default(Val), default(Val)), 15769776d, J.A(0d, 0.02d, 0.1d));
Val lower_530 = J.M(lo_529, N.mesh, ref S[539], shellM_525, g_524, J.A(0d, 1.35d, 0d));
Val lid_531 = grp_19(g_524, J.A(0d, 1.4d, (-2.6d)));
up_532 = J.New((Val)Sculpt_13);
_ = J.M(up_532, N.add, ref S[540], shell_527(true), J.F1((_105, v_547) => (((J.Yn(v_547, ref S[542]) < 0.01d) && (Lib.Hypot(J.Xn(v_547, ref S[545]), J.Zn(v_547, ref S[546])) < 2.75d)) ? C_4((Val)(13660296d)) : band_528(v_547))), J.A(0d, 0.02d, 2.6d));
_ = J.M(up_532, N.pair, ref S[547], J.F1((_106, e_548) => J.M(up_532, N.add, ref S[548], egg_8(0.8d, 0.16d, 0.55d, default(Val), default(Val), default(Val)), 9086148d, J.A((J.N(e_548) * 0.75d), 0.05d, (-0.1d)), J.A(0d, (J.N(e_548) * 0.3d), 0d))));
{ Arr t33 = (kept23 ??= J.It(J.A(J.A((-1.2d), 1.4d, 0.34d), J.A((-0.85d), 1.15d, 0.24d), J.A(1.5d, 2.6d, 0.3d), J.A(0.5d, 0.7d, 0.22d)))); for (int it33 = 0; it33 < t33.n; it33++) { Val x_549 = J.At(t33.a[it33], 0d);
Val z_550 = J.At(t33.a[it33], 1d);
Val r_551 = J.At(t33.a[it33], 2d);
{ double y_552 = (Math.Sqrt(Lib.Max(0d, ((1d - Math.Pow((J.N(x_549) / 3.05d), 2d)) - Math.Pow(((J.N(z_550) - 2.6d) / 3d), 2d)))) * 1.75d);
_ = J.M(up_532, N.add, ref S[549], lathe_11(J.A(J.A((J.N(r_551) * 1.15d), (-0.2d)), J.A((J.N(r_551) * 0.75d), (J.N(r_551) * 0.9d)), J.A((J.N(r_551) * 0.45d), (J.N(r_551) * 0.95d)), J.A((J.N(r_551) * 0.4d), (J.N(r_551) * 0.4d)), J.A(0.01d, (J.N(r_551) * 0.35d))), Val.Null, 12d), 14210244d, J.A(x_549, y_552, z_550), J.A(((J.N(z_550) - 2.6d) * 0.2d), 0d, ((-J.N(x_549)) * 0.25d)));
} } }
{ double k_553 = (-2d);
for (; (k_553 <= 2d); k_553++) { { _ = J.M(up_532, N.add, ref S[550], blade_12((Val)((1.5d + ((double)(J.I(k_553) & J.I(1d)) * 0.5d))), 0.22d, 0.5d, 0.35d), (J.T((double)(J.I(k_553) & J.I(1d))) ? 3836522d : 4892794d), J.A(((k_553 * 0.35d) - 0.6d), 1d, 0.5d), J.A((-0.5d), (k_553 * 0.5d), (k_553 * 0.2d)));
} } }
_ = J.M(up_532, N.mesh, ref S[551], shellM_525, lid_531);
{ double k_554 = (-3d);
for (; (k_554 <= 3d); k_554++) { { double a_555 = (k_554 * 0.36d);
Val q_556 = grp_19(lid_531, J.A((Lib.Sin(a_555) * 2.95d), (-0.02d), (2.6d + (Lib.Cos(a_555) * 2.9d))));
_ = J.Set(J.Get(q_556, N.rotation, ref S[553]), N.y, ref S[554], a_555);
_ = glowEye_20(g_524, q_556, egg_8(0.15d, 0.15d, 0.12d, Val.Null, 12d, default(Val)), 12580095d, J.A(0d, 0.02d, 0.05d), 0d);
_ = glowEye_20(g_524, q_556, egg_8(0.07d, 0.085d, 0.05d, Val.Null, 10d, default(Val)), 1192008d, J.A(0d, 0.02d, 0.15d), 0d);
} } }
return J.O(L13, lower_530, lid_531);
}), J.F2((self107, b_557, mat_558) => { Val N_559 = default(Val);
Val s_561 = default(Val);
double T_563 = default(double);
N_559 = mix_14(12102296d, 16777215d);
Val dent_560(double n_566, Val sd_567) { Val R_568 = default(Val);
Val d_569 = default(Val);
R_568 = rnd_6(sd_567);
d_569 = J.M((Val)J.A0().AddAll(Lib.Array(n_566)), N.map, ref S[555], J.F0((_109) => { double y_570 = ((J.N(J.C(R_568)) * 1.6d) - 0.8d);
double a_571 = (J.N(J.C(R_568)) * TAU_5);
double h_572 = Math.Sqrt((1d - (y_570 * y_570)));
return J.A(V_3((Val)((Lib.Sin(a_571) * h_572)), (Val)(y_570), (Val)((Lib.Cos(a_571) * h_572))), (0.22d + (J.N(J.C(R_568)) * 0.14d)));
}));
return J.F2((_110, v_573, u_574) => { { Arr t35 = J.It(d_569); for (int it35 = 0; it35 < t35.n; it35++) { Val q_575 = J.At(t35.a[it35], 0d);
Val w_576 = J.At(t35.a[it35], 1d);
{ double k_577 = (1d - (J.N(J.M(u_574, N.distanceTo, ref S[556], q_575)) / J.N(w_576)));
if ((k_577 > 0d)) { _ = J.M(v_573, N.multiplyScalar, ref S[557], (1d - (((0.09d * k_577) * k_577) * (3d - (2d * k_577)))));
}
} } }
_ = J.M(v_573, N.multiplyScalar, ref S[558], (1d + (0.02d * Lib.Sin(((J.Yn(u_574, ref S[559]) * 17d) + (J.Xn(u_574, ref S[560]) * 3d))))));
return default(Val);
});
}
s_561 = J.New((Val)Sculpt_13);
_ = J.M(s_561, N.add, ref S[561], egg_8(1.75d, 1.95d, 1.45d, J.F2((_111, v_578, u_579) => { _ = J.C(dent_560(26d, (Val)(3d)), v_578, u_579);
if ((J.Yn(u_579, ref S[563]) < 0d)) { _ = J.Set(v_578, N.z, ref S[566], (J.Zn(v_578, ref S[564]) * (1d - (J.Yn(u_579, ref S[565]) * 0.16d))));
}
return default(Val);
}), 44d, default(Val)), J.F1((_112, v_580) => J.C(N_559, ((J.Yn(v_580, ref S[567]) * 0.25d) + 0.6d))), J.A(0d, 2.65d, 0d));
_ = J.M(s_561, N.add, ref S[568], tube_10(J.A(J.A(0d, 3.9d, 0d), J.A(0d, 4.4d, 0.1d)), J.A(0.95d, 0.8d), 18d, 0d, default(Val)), J.M(J.C(N_559, 0.4d), N.getHex, ref S[569]));
_ = J.M(s_561, N.add, ref S[570], egg_8(1.05d, 0.9d, 0.95d, dent_560(9d, (Val)(8d)), 34d, default(Val)), J.M(J.C(N_559, 0.8d), N.getHex, ref S[571]), J.A(0d, 4.75d, 0.12d));
_ = J.M(s_561, N.pair, ref S[572], J.F1((_113, e_581) => { _ = J.M(s_561, N.add, ref S[573], tube_10(J.A(J.A((J.N(e_581) * 0.1d), 5.02d, 0.98d), J.A((J.N(e_581) * 0.4d), 5.12d, 1d), J.A((J.N(e_581) * 0.76d), 4.98d, 0.72d)), J.A(0.1d, 0.17d, 0.1d), 10d, 0d, default(Val)), J.M(J.C(N_559, 0.6d), N.getHex, ref S[574]));
_ = J.M(s_561, N.add, ref S[575], egg_8(0.62d, 0.5d, 0.6d, dent_560(5d, J.Add((Val)(5d), e_581)), default(Val), default(Val)), J.M(J.C(N_559, 0.7d), N.getHex, ref S[576]), J.A((J.N(e_581) * 1.5d), 3.85d, 0d));
return default(Val);
}));
_ = J.M(s_561, N.add, ref S[577], egg_8(0.24d, 0.2d, 0.22d, default(Val), default(Val), default(Val)), J.M(J.C(N_559, 0.9d), N.getHex, ref S[578]), J.A(0d, 4.72d, 1.06d));
_ = J.M(s_561, N.add, ref S[579], egg_8(0.42d, 0.09d, 0.08d, J.F1((_114, v_582) => { _ = J.Set(v_582, N.y, ref S[583], (J.Yn(v_582, ref S[580]) - ((J.Xn(v_582, ref S[581]) * J.Xn(v_582, ref S[582])) * 0.7d)));
return default(Val);
}), default(Val), default(Val)), 3813418d, J.A(0d, 4.36d, 0.95d));
{ double k_583 = 0d;
for (; (k_583 < 9d); k_583++) { { double a_584 = (k_583 * 2.4d);
double y_585 = (1.5d + ((k_583 % 4d) * 0.4d));
_ = J.M(s_561, N.add, ref S[584], tube_10(J.A(J.A((Lib.Sin(a_584) * 1.55d), (y_585 + 0.5d), (Lib.Cos(a_584) * 1.3d)), J.A((Lib.Sin(a_584) * 1.66d), y_585, (Lib.Cos(a_584) * 1.42d)), J.A((Lib.Sin(a_584) * 1.6d), (y_585 - 0.35d), (Lib.Cos(a_584) * 1.38d))), J.A(0.08d, 0.13d, 0.17d), 8d, 0d, default(Val)), J.M(J.C(N_559, 0.35d), N.getHex, ref S[585]));
} } }
_ = J.M(s_561, N.mesh, ref S[586], mat_558, b_557);
Val h_562 = J.New((Val)Sculpt_13);
T_563 = 12083770d;
_ = J.M(h_562, N.add, ref S[587], lathe_11(J.M(J.A(J.A(0.02d, 1.35d), J.A(0.62d, 1.3d), J.A(0.95d, 0.95d), J.A(0.98d, 0.45d), J.A(0.8d, 0.08d), J.A(0.95d, (-0.08d)), J.A(1.02d, (-0.12d))), N.reverse, ref S[588]), J.F2((_115, v_586, a_587) => { if ((J.Yn(v_586, ref S[590]) < 0d)) { _ = J.Set(v_586, N.y, ref S[592], (J.Yn(v_586, ref S[591]) + (Lib.Max(0d, Lib.Sin(((J.N(a_587) * 3d) + 1d))) * 0.2d)));
}
return default(Val);
}), 32d), J.F1((_116, v_588) => ((Math.Abs((J.Yn(v_588, ref S[594]) - 0.62d)) < 0.14d) ? C_4((Val)(15257760d)) : C_4((Val)(T_563)))));
_ = J.M(h_562, N.add, ref S[595], tube_10(J.A(J.A(0.92d, 0.95d, 0d), J.A(1.4d, 0.95d, 0d), J.A(1.4d, 0.4d, 0d), J.A(0.96d, 0.3d, 0d)), J.A(0.09d, 0.1d, 0.1d, 0.09d), 9d, 0d, default(Val)), T_563);
_ = J.M(h_562, N.add, ref S[596], blade_12((Val)(0.7d), 0.3d, 0.4d, 0.35d), 8040522d, J.A(0.1d, 1.3d, 0d), J.A(0.2d, 0d, (-0.3d)));
_ = J.M(h_562, N.add, ref S[597], blade_12((Val)(0.5d), 0.24d, 0.4d, 0.35d), 9225306d, J.A(0d, 1.3d, 0d), J.A((-0.2d), 2d, 0.4d));
_ = J.Set(J.Get(J.M(h_562, N.mesh, ref S[600], skin_7(default(Val)), b_557, J.A(0d, 5.25d, 0d)), N.rotation, ref S[601]), N.z, ref S[602], 0.14d);
Val arms_564 = J.M(J.A((-1d), 1d), N.map, ref S[603], J.F1((_117, e_589) => { Val g_590 = grp_19(b_557, J.A((J.N(e_589) * 1.8d), 3.4d, 0d));
Val q_591 = J.New((Val)Sculpt_13);
_ = J.M(q_591, N.add, ref S[604], tube_10(J.A(J.A(0d, 0.3d, 0d), J.A((J.N(e_589) * 0.15d), (-0.9d), 0.05d), J.A((J.N(e_589) * 0.05d), (-2.1d), 0.15d)), J.A(0.45d, 0.5d, 0.66d), 18d, 0d, default(Val)), J.M(J.C(N_559, 0.6d), N.getHex, ref S[605]));
_ = J.M(q_591, N.add, ref S[606], egg_8(0.76d, 0.66d, 0.6d, dent_560(6d, (Val)(11d)), default(Val), default(Val)), J.M(J.C(N_559, 0.8d), N.getHex, ref S[607]), J.A((J.N(e_589) * 0.05d), (-2.5d), 0.2d));
{ double k_592 = 0d;
for (; (k_592 < 3d); k_592++) { { _ = J.M(q_591, N.add, ref S[608], tube_10(J.A(J.A(0d, 0d, 0d), J.A(0d, (-0.35d), 0.1d), J.A(0d, (-0.55d), 0.3d)), J.A(0.24d, 0.23d, 0.2d), 10d, 0d, default(Val)), J.M(J.C(N_559, 0.7d), N.getHex, ref S[609]), J.A(((J.N(e_589) * 0.05d) + ((k_592 - 1d) * 0.42d)), (-2.75d), 0.32d));
} } }
_ = J.M(q_591, N.add, ref S[610], tube_10(J.A(J.A(((-J.N(e_589)) * 0.5d), (-2.35d), 0.3d), J.A(((-J.N(e_589)) * 0.8d), (-2.6d), 0.55d)), J.A(0.2d, 0.2d), 10d, 0d, default(Val)), J.M(J.C(N_559, 0.7d), N.getHex, ref S[611]));
_ = J.M(q_591, N.mesh, ref S[612], mat_558, g_590);
return g_590;
}));
Val legs_565 = J.M(J.A((-1d), 1d), N.map, ref S[613], J.F1((_118, e_593) => { Val g_594 = grp_19(b_557, J.A((J.N(e_593) * 0.8d), 1.4d, 0d));
Val q_595 = J.New((Val)Sculpt_13);
_ = J.M(q_595, N.add, ref S[614], tube_10(J.A(J.A(0d, 0.3d, 0d), J.A((J.N(e_593) * 0.05d), (-0.6d), 0d), J.A((J.N(e_593) * 0.08d), (-1.2d), 0.05d)), J.A(0.6d, 0.62d, 0.78d), 18d, 0d, default(Val)), J.M(J.C(N_559, 0.5d), N.getHex, ref S[615]));
_ = J.M(q_595, N.add, ref S[616], egg_8(0.85d, 0.36d, 1d, J.F1((_119, v_596) => { _ = J.Set(v_596, N.y, ref S[618], Lib.Max(J.Yn(v_596, ref S[617]), (-0.14d)));
return default(Val);
}), default(Val), default(Val)), J.M(J.C(N_559, 0.4d), N.getHex, ref S[619]), J.A((J.N(e_593) * 0.08d), (-1.2d), 0.22d));
_ = J.M(q_595, N.mesh, ref S[620], mat_558, g_594);
return g_594;
}));
return J.O(L14, arms_564, legs_565, J.M(J.A((-1d), 1d), N.map, ref S[621], J.F1((_120, e_597) => glowEye_20(b_557, b_557, lidded_21(0.19d, e_597, 0.3d, 0.25d), 16760944d, J.A((J.N(e_597) * 0.4d), 4.8d, 0.93d), (J.N(e_597) * 0.4d)))));
}), J.F2((self121, b_598, mat_599) => { Val M_600 = default(Val);
Val s_601 = default(Val);
double F_602 = default(double);
Val col_603 = default(Val);
M_600 = mix_14(4086316d, 8824912d);
s_601 = J.New((Val)Sculpt_13);
F_602 = 11043422d;
col_603 = J.F1((_122, u_606) => J.C(M_600, ((J.Yn(u_606, ref S[622]) * 0.5d) + 0.5d)));
_ = J.M(s_601, N.add, ref S[623], egg_8(1.5d, 1.6d, 1.2d, default(Val), default(Val), default(Val)), 4216878d, J.A(0d, 2.4d, 0d));
_ = J.MN(s_601, N.shag, ref S[624], J.L(J.A(0d, 2.4d, 0d), J.A(1.5d, 1.6d, 1.2d), 420d, 0.72d, 0.2d, col_603, 0.85d));
_ = J.M(s_601, N.add, ref S[625], egg_8(0.95d, 1.05d, 0.3d, default(Val), default(Val), default(Val)), 9662542d, J.A(0d, 2.35d, 1.02d), J.A(0.1d, 0d, 0d));
_ = J.M(s_601, N.add, ref S[626], egg_8(0.98d, 0.95d, 0.9d, default(Val), default(Val), default(Val)), 4216878d, J.A(0d, 4.15d, 0.1d));
_ = J.MN(s_601, N.shag, ref S[627], J.L(J.A(0d, 4.15d, 0.1d), J.A(0.98d, 0.95d, 0.9d), 240d, 0.6d, 0.17d, col_603, 0.8d, J.F1((_123, u_607) => (Val)(!((((J.Zn(u_607, ref S[629]) > 0.5d) && (Math.Abs(J.Xn(u_607, ref S[631])) < 0.72d)) && (J.Yn(u_607, ref S[633]) < 0.55d)) && (J.Yn(u_607, ref S[635]) > (-0.7d)))))));
_ = J.M(s_601, N.add, ref S[636], egg_8(0.7d, 0.66d, 0.36d, J.F2((_124, v_608, u_609) => { _ = J.Set(v_608, N.x, ref S[641], (J.Xn(v_608, ref S[637]) * ((J.Yn(u_609, ref S[639]) < 0d) ? (1d + (J.Yn(u_609, ref S[640]) * (-0.12d))) : 1d)));
return default(Val);
}), default(Val), default(Val)), F_602, J.A(0d, 4.1d, 0.74d));
_ = J.M(s_601, N.add, ref S[642], egg_8(0.52d, 0.36d, 0.36d, default(Val), default(Val), default(Val)), 12622450d, J.A(0d, 3.76d, 0.98d));
_ = J.M(s_601, N.pair, ref S[643], J.F1((_125, e_610) => { _ = J.M(s_601, N.add, ref S[644], tube_10(J.A(J.A((J.N(e_610) * 0.05d), 4.4d, 1.08d), J.A((J.N(e_610) * 0.34d), 4.47d, 1.08d), J.A((J.N(e_610) * 0.64d), 4.32d, 0.88d)), J.A(0.1d, 0.14d, 0.07d), 9d, 0d, default(Val)), 5137972d);
_ = J.M(s_601, N.add, ref S[645], egg_8(0.06d, 0.05d, 0.05d, Val.Null, 9d, default(Val)), 4863012d, J.A((J.N(e_610) * 0.11d), 3.96d, 1.3d));
_ = J.M(s_601, N.add, ref S[646], egg_8(0.28d, 0.42d, 0.14d, default(Val), default(Val), default(Val)), F_602, J.A((J.N(e_610) * 0.86d), 4.12d, 0.5d), J.A(0d, (J.N(e_610) * 0.5d), 0d));
_ = J.M(s_601, N.add, ref S[647], egg_8(0.2d, 0.24d, 0.1d, default(Val), default(Val), default(Val)), F_602, J.A((J.N(e_610) * 1.08d), 4.25d, 0.05d));
return default(Val);
}));
_ = J.M(s_601, N.add, ref S[648], tube_10(J.A(J.A((-0.36d), 3.66d, 1.24d), J.A(0d, 3.74d, 1.34d), J.A(0.36d, 3.66d, 1.24d)), J.A(0.025d, 0.045d, 0.025d), 8d, 0d, default(Val)), 5913130d);
_ = J.MN(s_601, N.shag, ref S[649], J.L(J.A(0d, 3.5d, 0.75d), J.A(0.42d, 0.3d, 0.45d), 60d, 0.85d, 0.13d, 12634256d, 0.95d, J.F1((_126, u_611) => (Val)(((J.Yn(u_611, ref S[651]) < 0.1d) && (J.Zn(u_611, ref S[653]) > (-0.2d)))))));
Val leaf_604 = J.A(5941308d, 9227336d, 14202940d, 15239738d);
{ double k_612 = 0d;
for (; (k_612 < 22d); k_612++) { { double a_613 = (k_612 * 2.4d);
double r_614 = ((k_612 < 11d) ? 0.72d : 0.5d);
_ = J.M(s_601, N.add, ref S[654], blade_12((Val)(((k_612 < 11d) ? 0.95d : 1.25d)), 0.42d, 0.3d, 0.35d), J.At(leaf_604, (k_612 % 4d)), J.A((Lib.Sin(a_613) * r_614), (4.82d + ((k_612 < 11d) ? 0d : 0.12d)), ((Lib.Cos(a_613) * r_614) + 0.05d)), J.A(((k_612 < 11d) ? 0.85d : 0.35d), a_613, 0d));
} } }
{ double k_615 = 0d;
for (; (k_615 < 5d); k_615++) { { double a_616 = ((-0.8d) + (k_615 * 0.4d));
_ = J.M(s_601, N.add, ref S[655], egg_8(0.13d, 0.13d, 0.13d, Val.Null, 12d, default(Val)), (J.T((k_615 % 2d)) ? 16738906d : 16766042d), J.A((Lib.Sin(a_616) * 0.86d), 4.92d, ((Lib.Cos(a_616) * 0.8d) + 0.1d)));
} } }
_ = J.M(s_601, N.mesh, ref S[656], mat_599, b_598);
Val limb_605(Val p_617, double L_618, double r_619, double hand_620) => J.F1((_128, e_621) => { Val g_622 = grp_19(b_598, J.A((J.N(e_621) * J.N(J.At(p_617, 0d))), J.At(p_617, 1d), J.At(p_617, 2d)));
Val q_623 = J.New((Val)Sculpt_13);
_ = J.M(q_623, N.add, ref S[657], tube_10(J.A(J.A(0d, 0.15d, 0d), J.A((J.N(e_621) * 0.12d), ((-L_618) * 0.5d), 0.05d), J.A(0d, (-L_618), 0.1d)), J.A(r_619, (r_619 * 0.9d), (r_619 * 0.75d)), 14d, 0d, default(Val)), 4216878d);
{ double k_624 = 0d;
for (; (k_624 < 3d); k_624++) { { _ = J.MN(q_623, N.shag, ref S[658], J.L(J.A((J.N(e_621) * 0.08d), ((-L_618) * (0.12d + (k_624 * 0.32d))), 0.05d), J.A((r_619 * 1.02d), (L_618 * 0.24d), (r_619 * 1.02d)), 62d, 0.62d, 0.16d, col_603, 0.92d, Val.Null, (k_624 + 2d)));
} } }
_ = J.M(q_623, N.add, ref S[659], egg_8(hand_620, (hand_620 * 0.8d), hand_620, default(Val), default(Val), default(Val)), F_602, J.A(0d, ((-L_618) - 0.12d), 0.14d));
{ double k_625 = 0d;
for (; (k_625 < 4d); k_625++) { { _ = J.M(q_623, N.add, ref S[660], tube_10(J.A(J.A(0d, 0d, 0d), J.A(0d, (-0.28d), 0.12d), J.A(0d, (-0.42d), 0.36d)), J.A(0.14d, 0.13d, 0.11d), 8d, 0d, default(Val)), F_602, J.A((((k_625 - 1.5d) * hand_620) * 0.52d), ((-L_618) - 0.25d), 0.24d));
} } }
_ = J.M(q_623, N.mesh, ref S[661], mat_599, g_622);
return g_622;
});
return J.O(L14, J.M(J.A((-1d), 1d), N.map, ref S[662], limb_605(J.A(1.45d, 3.2d, 0d), 2.6d, 0.42d, 0.48d)), J.M(J.A((-1d), 1d), N.map, ref S[663], limb_605(J.A(0.75d, 1.2d, 0d), 1.05d, 0.5d, 0.46d)), J.M(J.A((-1d), 1d), N.map, ref S[664], J.F1((_129, e_626) => glowEye_20(b_598, b_598, lidded_21(0.15d, e_626, 0.3d, 0.35d), 14221194d, J.A((J.N(e_626) * 0.3d), 4.24d, 1.04d), (J.N(e_626) * 0.25d)))));
}), J.F2((self130, b_627, mat_628) => { Val s_629 = default(Val);
Val W_630 = default(Val);
double D_631 = default(double);
s_629 = J.New((Val)Sculpt_13);
W_630 = mix_14(11577496d, 16183524d);
D_631 = 5918282d;
Val R_632 = rnd_6((Val)(4d));
Val curl_633 = tube_10(J.M((Val)J.A0().AddAll(Lib.Array(9d)), N.map, ref S[665], J.F2((_131, __636, i_637) => { double a_638 = (J.N(i_637) * 0.95d);
double r_639 = (0.27d * (1d - (J.N(i_637) / 12d)));
return J.A((Lib.Cos(a_638) * r_639), (Lib.Sin(a_638) * r_639), (J.N(i_637) * 0.02d));
})), J.A(0.13d, 0.15d, 0.14d, 0.09d), 5d, 12d, default(Val));
_ = J.M(s_629, N.add, ref S[666], egg_8(1.5d, 1.35d, 2.05d, default(Val), default(Val), default(Val)), 11577496d, J.A(0d, 2.45d, 0d));
{ double i_640 = 0d;
for (; (i_640 < 150d); i_640++) { { double y_641 = (1d - ((2d * (i_640 + 0.5d)) / 150d));
double a_642 = (i_640 * 2.39996d);
double h_643 = Math.Sqrt((1d - (y_641 * y_641)));
Val o_644 = (Val)new Three.Object3D();
double x_645 = (Lib.Cos(a_642) * h_643);
double z_646 = (Lib.Sin(a_642) * h_643);
if ((z_646 > 0.86d)) { continue;
}
_ = J.M(J.Get(o_644, N.position, ref S[667]), N.set, ref S[668], (x_645 * 1.52d), (2.45d + (y_641 * 1.37d)), (z_646 * 2.07d));
_ = J.M(o_644, N.lookAt, ref S[669], (x_645 * 4d), (2.45d + (y_641 * 4d)), (z_646 * 4d));
_ = J.M(o_644, N.rotateZ, ref S[670], (J.N(J.C(R_632)) * 6d));
_ = J.M(J.Get(o_644, N.scale, ref S[671]), N.setScalar, ref S[672], (0.95d + (J.N(J.C(R_632)) * 0.45d)));
_ = J.M(o_644, N.updateMatrix, ref S[673]);
_ = J.M(s_629, N.put, ref S[674], curl_633, J.M(J.C(W_630, (((y_641 * 0.5d) + 0.35d) + (J.N(J.C(R_632)) * 0.3d))), N.getHex, ref S[675]), J.Get(o_644, N.matrix, ref S[676]));
} } }
_ = J.M(s_629, N.add, ref S[677], tube_10(J.A(J.A(0d, 2.9d, 1.4d), J.A(0d, 3.15d, 1.95d)), J.A(0.75d, 0.62d), 16d, 0d, default(Val)), D_631);
_ = J.M(s_629, N.add, ref S[678], egg_8(0.62d, 0.66d, 0.72d, default(Val), default(Val), default(Val)), D_631, J.A(0d, 3.25d, 2.15d));
_ = J.M(s_629, N.add, ref S[679], tube_10(J.A(J.A(0d, 3.2d, 2.3d), J.A(0d, 2.95d, 2.85d), J.A(0d, 2.78d, 3.15d)), J.A(0.55d, 0.42d, 0.34d), 16d, 0d, default(Val)), D_631);
_ = J.M(s_629, N.add, ref S[680], egg_8(0.3d, 0.2d, 0.16d, default(Val), default(Val), default(Val)), 3024420d, J.A(0d, 2.88d, 3.36d));
_ = J.MN(s_629, N.shag, ref S[681], J.L(J.A(0d, 3.72d, 2d), J.A(0.5d, 0.25d, 0.42d), 46d, 0.42d, 0.12d, J.M(J.C(W_630, 0.8d), N.getHex, ref S[682]), 0.8d));
_ = J.MN(s_629, N.shag, ref S[683], J.L(J.A(0d, 2.55d, 2.95d), J.A(0.2d, 0.12d, 0.2d), 26d, 0.75d, 0.08d, J.M(J.C(W_630, 0.6d), N.getHex, ref S[684]), 0.95d, J.F1((_132, u_647) => (Val)((J.Yn(u_647, ref S[686]) < 0.3d)))));
_ = J.M(s_629, N.pair, ref S[687], J.F1((_133, e_648) => { _ = J.M(s_629, N.add, ref S[688], egg_8(0.36d, 0.1d, 0.17d, default(Val), default(Val), default(Val)), D_631, J.A((J.N(e_648) * 0.9d), 3.2d, 2d), J.A(0d, 0d, (J.N(e_648) * (-0.35d))));
_ = J.M(s_629, N.add, ref S[689], tube_10(J.A(J.A((J.N(e_648) * 0.12d), 3.58d, 2.68d), J.A((J.N(e_648) * 0.36d), 3.56d, 2.62d), J.A((J.N(e_648) * 0.58d), 3.42d, 2.42d)), J.A(0.07d, 0.1d, 0.05d), 8d, 0d, default(Val)), 4471352d);
return default(Val);
}));
_ = J.MN(s_629, N.shag, ref S[690], J.L(J.A(0d, 2.4d, (-2.05d)), J.A(0.3d, 0.3d, 0.25d), 34d, 0.5d, 0.12d, J.M(J.C(W_630, 0.7d), N.getHex, ref S[691]), 0.8d));
_ = J.M(s_629, N.mesh, ref S[692], mat_628, b_627);
Val horns_634 = J.M(J.A((-1d), 1d), N.map, ref S[693], J.F1((_134, e_649) => { Val h_650 = J.New((Val)Sculpt_13);
_ = spiral_22(e_649, 0.95d, 5.6d, 0.36d, 0.75d, 14732442d, h_650, J.A(0d, 0d, 0d), J.A(0d, 0d, 0d));
return J.M(h_650, N.mesh, ref S[694], mat_628, b_627, J.A((J.N(e_649) * 0.4d), 3.72d, 1.95d));
}));
Val legs_635 = J.M(J.A(J.A((-0.8d), 1.2d), J.A(0.8d, 1.2d), J.A((-0.8d), (-1.2d)), J.A(0.8d, (-1.2d))), N.map, ref S[695], J.F1((_135, p135_0) => { Val x_651 = J.At(p135_0, 0d);
Val z_652 = J.At(p135_0, 1d);
Val g_653 = grp_19(b_627, J.A(x_651, 1.4d, z_652));
Val q_654 = J.New((Val)Sculpt_13);
_ = J.M(q_654, N.add, ref S[696], tube_10(J.A(J.A(0d, 0.2d, 0d), J.A(0d, (-0.6d), ((J.N(z_652) > 0d) ? 0.06d : (-0.1d))), J.A(0d, (-1.2d), 0d)), J.A(0.4d, 0.24d, 0.2d), 12d, 0d, default(Val)), D_631);
_ = J.MN(q_654, N.shag, ref S[697], J.L(J.A(0d, (-0.05d), 0d), J.A(0.42d, 0.42d, 0.42d), 44d, 0.5d, 0.14d, J.M(J.C(W_630, 0.45d), N.getHex, ref S[698]), 0.85d));
_ = J.M(q_654, N.add, ref S[699], egg_8(0.28d, 0.22d, 0.34d, J.F1((_136, v_655) => { _ = J.Set(v_655, N.y, ref S[701], Lib.Max(J.Yn(v_655, ref S[700]), (-0.13d)));
return default(Val);
}), 16d, default(Val)), 2761762d, J.A(0d, (-1.27d), 0.06d));
_ = J.M(q_654, N.mesh, ref S[702], mat_628, g_653);
return g_653;
}));
return J.O(L15, horns_634, legs_635, J.M(J.A((-1d), 1d), N.map, ref S[703], J.F1((_137, e_656) => glowEye_20(b_627, b_627, lidded_21(0.13d, e_656, 0.25d, 0.4d), 16765066d, J.A((J.N(e_656) * 0.42d), 3.36d, 2.66d), (J.N(e_656) * 0.7d)))));
}), J.F2((self138, b_657, robeM_658) => { Val R_660 = default(Val);
double G_661 = default(double);
double Z_662 = default(double);
Val m_664 = default(Val);
Val Y_665 = default(Val);
Val s_659 = J.New((Val)Sculpt_13);
R_660 = mix_14(4856884d, 10107466d);
G_661 = 14725708d;
Z_662 = 10121272d;
_ = J.M(s_659, N.add, ref S[704], lathe_11(J.A(J.A(1.9d, 0.02d), J.A(2.05d, 0.12d), J.A(1.75d, 1d), J.A(1.35d, 2.1d), J.A(1.05d, 3d), J.A(1.05d, 3.6d), J.A(0.55d, 4d), J.A(0.4d, 4.1d)), J.F3((_139, v_667, a_668, k_669) => { double f_670 = (1d - J.N(k_669));
double w_671 = (1d + ((0.09d * f_670) * Lib.Sin((J.N(a_668) * 11d))));
_ = J.Set(v_667, N.x, ref S[706], (J.Xn(v_667, ref S[705]) * w_671));
_ = J.Set(v_667, N.z, ref S[708], (J.Zn(v_667, ref S[707]) * w_671));
return default(Val);
}), 88d), J.F1((_140, v_672) => J.C(R_660, ((J.Yn(v_672, ref S[709]) / 4d) + (0.12d * Lib.Sin((Lib.Atan2(J.Xn(v_672, ref S[710]), J.Zn(v_672, ref S[711])) * 11d)))))));
_ = J.M(s_659, N.add, ref S[712], lathe_11(J.A(J.A(1.94d, 0.04d), J.A(2.1d, 0.16d), J.A(2d, 0.42d)), J.F2((_141, v_673, a_674) => { double w_675 = (1d + (0.09d * Lib.Sin((J.N(a_674) * 11d))));
_ = J.Set(v_673, N.x, ref S[714], (J.Xn(v_673, ref S[713]) * w_675));
_ = J.Set(v_673, N.z, ref S[716], (J.Zn(v_673, ref S[715]) * w_675));
return default(Val);
}), 88d), G_661);
_ = J.M(s_659, N.add, ref S[717], egg_8(0.36d, 1.7d, 0.1d, Val.Null, 20d, default(Val)), G_661, J.A(0d, 2.1d, 1.28d), J.A((-0.32d), 0d, 0d));
{ double k_676 = 0d;
for (; (k_676 < 4d); k_676++) { { _ = J.M(s_659, N.add, ref S[718], egg_8(0.12d, 0.12d, 0.08d, Val.Null, 12d, default(Val)), 16773312d, J.A(0d, (3.2d - (k_676 * 0.6d)), (1.1d + (k_676 * 0.2d))));
} } }
_ = J.M(s_659, N.add, ref S[719], lathe_11(J.A(J.A(0.45d, 0.3d), J.A(1.1d, 0.12d), J.A(1.5d, (-0.12d)), J.A(1.42d, (-0.16d)), J.A(0.95d, 0d)), J.F2((_142, v_677, a_678) => { double r_679 = Lib.Hypot(J.Xn(v_677, ref S[720]), J.Zn(v_677, ref S[721]));
_ = J.Set(v_677, N.y, ref S[723], (J.Yn(v_677, ref S[722]) + ((Lib.Sin((J.N(a_678) * 17d)) * 0.13d) * (r_679 - 0.45d))));
return default(Val);
}), 100d), 16050904d, J.A(0d, 4d, 0d));
_ = J.M(s_659, N.add, ref S[724], egg_8(0.92d, 1d, 0.85d, default(Val), default(Val), default(Val)), Z_662, J.A(0d, 4.75d, (-0.08d)));
_ = J.M(s_659, N.add, ref S[725], lathe_11(J.A(J.A(0.5d, 0.2d), J.A(0.85d, 0.05d), J.A(1.9d, 0d), J.A(2.05d, 0.06d), J.A(2d, 0.14d), J.A(0.9d, 0.2d), J.A(0.8d, 0.4d), J.A(0.86d, 1d), J.A(0.7d, 1.12d), J.A(0.01d, 1.05d)), J.F2((_143, v_680, a_681) => { double r_682 = Lib.Hypot(J.Xn(v_680, ref S[726]), J.Zn(v_680, ref S[727]));
if ((r_682 > 1d)) { _ = J.Set(v_680, N.y, ref S[729], (J.Yn(v_680, ref S[728]) + ((Lib.Sin(((J.N(a_681) * 2d) + 1.2d)) * 0.22d) * (r_682 - 1d))));
}
return default(Val);
}), 60d), J.F1((_144, v_683) => ((((J.Yn(v_683, ref S[731]) > 0.22d) && (J.Yn(v_683, ref S[733]) < 0.46d)) && (Lib.Hypot(J.Xn(v_683, ref S[736]), J.Zn(v_683, ref S[737])) > 0.7d)) ? C_4((Val)(G_661)) : C_4((Val)(4857912d)))), J.A(0d, 5.5d, (-0.05d)), J.A((-0.1d), 0d, 0.08d));
{ double k_684 = 0d;
for (; (k_684 < 5d); k_684++) { { _ = J.M(s_659, N.add, ref S[738], blade_12((Val)((2.1d - (k_684 * 0.22d))), 0.5d, 0.45d, 0.35d), J.At(J.A(16050904d, 15231578d, 15777872d, 6994096d, 16050904d), k_684), J.A(0.75d, 5.95d, ((-0.1d) - (k_684 * 0.08d))), J.A(((-0.75d) - (k_684 * 0.16d)), 0.5d, ((-0.45d) + (k_684 * 0.1d))));
} } }
_ = J.M(s_659, N.mesh, ref S[739], robeM_658, b_657);
Val arms_663 = J.M(J.A((-1d), 1d), N.map, ref S[740], J.F1((_145, e_685) => { Val g_686 = grp_19(b_657, J.A((J.N(e_685) * 1.1d), 3.55d, 0d));
Val q_687 = J.New((Val)Sculpt_13);
_ = J.M(q_687, N.add, ref S[741], tube_10(J.A(J.A(((-J.N(e_685)) * 0.2d), 0.1d, 0d), J.A((J.N(e_685) * 0.35d), (-0.7d), 0.2d), J.A((J.N(e_685) * 0.4d), (-1.5d), 0.65d)), J.A(0.42d, 0.46d, 0.68d), 18d, 0d, default(Val)), J.F1((_146, v_688) => J.C(R_660, (0.5d + (J.Yn(v_688, ref S[742]) * 0.2d)))));
_ = J.M(q_687, N.add, ref S[743], lathe_11(J.A(J.A(0.7d, (-0.08d)), J.A(0.78d, 0d), J.A(0.7d, 0.1d)), default(Val), 28d), G_661, J.A((J.N(e_685) * 0.41d), (-1.52d), 0.68d), J.A(0.6d, 0d, 0d));
_ = J.M(q_687, N.add, ref S[744], egg_8(0.32d, 0.34d, 0.24d, default(Val), default(Val), default(Val)), Z_662, J.A((J.N(e_685) * 0.42d), (-1.85d), 0.85d));
{ double k_689 = 0d;
for (; (k_689 < 4d); k_689++) { { _ = J.M(q_687, N.add, ref S[745], tube_10(J.A(J.A(0d, 0d, 0d), J.A(0d, (-0.22d), 0.06d), J.A(0d, (-0.4d), 0.2d)), J.A(0.09d, 0.085d, 0.06d), 8d, 0d, default(Val)), Z_662, J.A(((J.N(e_685) * 0.42d) + ((k_689 - 1.5d) * 0.15d)), (-2.02d), 0.9d));
} } }
_ = J.M(q_687, N.mesh, ref S[746], robeM_658, g_686);
return g_686;
}));
m_664 = J.New((Val)Sculpt_13);
Y_665 = mix_14(13144108d, 16769162d);
_ = J.M(m_664, N.add, ref S[747], egg_8(0.82d, 0.92d, 0.42d, J.F2((_147, v_690, u_691) => { if ((J.Zn(u_691, ref S[749]) < 0d)) { _ = J.Set(v_690, N.z, ref S[751], (J.Zn(v_690, ref S[750]) * 0.2d));
}
double n_692 = Math.Exp(((-Math.Pow((J.Xn(u_691, ref S[752]) * 6d), 2d)) - Math.Pow((J.Yn(u_691, ref S[753]) * 3.4d), 2d)));
_ = J.Set(v_690, N.z, ref S[756], (J.Zn(v_690, ref S[754]) + ((Lib.Max(0d, J.Zn(u_691, ref S[755])) * n_692) * 0.2d)));
return default(Val);
}), 36d, default(Val)), J.F1((_148, v_693) => J.C(Y_665, ((J.Yn(v_693, ref S[757]) * 0.5d) + 0.55d))));
{ double k_694 = 0d;
for (; (k_694 < 16d); k_694++) { { double a_695 = ((k_694 / 16d) * TAU_5);
if ((Math.Abs((a_695 - Math.PI)) < 0.3d)) { continue;
}
_ = J.M(m_664, N.add, ref S[758], (J.T((k_694 % 2d)) ? tube_10(J.A(J.A(0d, 0d, 0d), J.A(0.05d, 0.22d, 0d), J.A((-0.04d), 0.44d, 0d)), J.A(0.09d, 0.07d, 0.01d), 8d, 0d, default(Val)) : blade_12((Val)(0.5d), 0.26d, 0d, 0.35d)), (J.T((k_694 % 2d)) ? 15247416d : 16767088d), J.A((Lib.Sin(a_695) * 0.78d), (Lib.Cos(a_695) * 0.88d), 0.04d), J.A(0d, 0d, (-a_695)));
} } }
_ = J.M(m_664, N.pair, ref S[759], J.F1((_149, e_696) => { _ = J.M(m_664, N.add, ref S[760], egg_8(0.21d, 0.13d, 0.06d, J.F1((_150, v_697) => { _ = J.Set(v_697, N.y, ref S[763], (J.Yn(v_697, ref S[761]) + ((J.Xn(v_697, ref S[762]) * J.N(e_696)) * 0.35d)));
return default(Val);
}), default(Val), default(Val)), 2364424d, J.A((J.N(e_696) * 0.32d), 0.16d, 0.36d), J.A(0d, (J.N(e_696) * 0.35d), 0d));
_ = J.M(m_664, N.add, ref S[764], egg_8(0.15d, 0.09d, 0.05d, default(Val), default(Val), default(Val)), 14182986d, J.A((J.N(e_696) * 0.46d), (-0.2d), 0.31d), J.A(0d, (J.N(e_696) * 0.6d), 0d));
_ = J.M(m_664, N.add, ref S[765], tube_10(J.A(J.A((J.N(e_696) * 0.12d), 0.38d, 0.43d), J.A((J.N(e_696) * 0.36d), 0.5d, 0.37d), J.A((J.N(e_696) * 0.6d), 0.36d, 0.24d)), J.A(0.035d, 0.05d, 0.02d), 8d, 0d, default(Val)), 10512928d);
return default(Val);
}));
_ = J.M(m_664, N.add, ref S[766], tube_10(J.A(J.A((-0.42d), (-0.36d), 0.3d), J.A((-0.2d), (-0.52d), 0.36d), J.A(0d, (-0.55d), 0.38d), J.A(0.2d, (-0.52d), 0.36d), J.A(0.42d, (-0.36d), 0.3d)), J.A(0.03d, 0.06d, 0.07d, 0.06d, 0.03d), 8d, 18d, default(Val)), 5909528d);
Val mask_666 = J.M(m_664, N.mesh, ref S[767], robeM_658, b_657, J.A(0d, 4.72d, 0.72d));
return J.O(L16, arms_663, mask_666, J.M(J.A((-1d), 1d), N.map, ref S[768], J.F1((_151, e_698) => glowEye_20(b_657, b_657, egg_8(0.085d, 0.075d, 0.05d, Val.Null, 12d, default(Val)), 16765040d, J.A((J.N(e_698) * 0.32d), 4.88d, 1.12d), 0d))));
}), J.F2((self152, b_699, mat_700) => { Val s_701 = default(Val);
Val H_702 = default(Val);
double D_703 = default(double);
double I_704 = default(double);
s_701 = J.New((Val)Sculpt_13);
H_702 = mix_14(10137792d, 6057602d);
D_703 = 9082016d;
I_704 = 16183004d;
Val fold_705 = J.F1((_153, t_707) => (Val)((1d + ((0.035d * Lib.Sin((J.N(t_707) * 60d))) * ((J.N(t_707) > 0.55d) ? 1d : 0.25d)))));
_ = J.M(s_701, N.add, ref S[769], tube_10(J.A(J.A(0d, 0.45d, (-3.6d)), J.A(0d, 0.6d, (-2.7d)), J.A(0d, 1.15d, (-1.2d)), J.A(0d, 1.65d, 0.4d), J.A(0d, 2d, 1.5d), J.A(0d, 2.25d, 2.2d)), J.A(0.3d, 0.65d, 1.45d, 1.75d, 1.45d, 1.05d), 34d, 80d, fold_705), J.F1((_154, v_708) => J.C(H_702, ((J.Yn(v_708, ref S[770]) - 0.3d) * 0.36d))));
_ = J.M(s_701, N.add, ref S[771], egg_8(1.05d, 0.98d, 1d, default(Val), default(Val), default(Val)), J.M(J.C(H_702, 0.75d), N.getHex, ref S[772]), J.A(0d, 2.3d, 2.15d));
_ = J.M(s_701, N.pair, ref S[773], J.F1((_155, e_709) => { _ = J.M(s_701, N.add, ref S[774], egg_8(0.46d, 0.4d, 0.42d, default(Val), default(Val), default(Val)), 12107972d, J.A((J.N(e_709) * 0.34d), 1.9d, 3d));
{ double k_710 = 0d;
for (; (k_710 < 7d); k_710++) { { _ = J.M(s_701, N.add, ref S[775], tube_10(J.A(J.A(0d, 0d, 0d), J.A((J.N(e_709) * 0.25d), (-0.12d), 0.2d), J.A((J.N(e_709) * 0.42d), (-0.42d), 0.24d)), J.A(0.022d, 0.016d, 0.004d), 5d, 6d, default(Val)), 16052456d, J.A((J.N(e_709) * (0.3d + ((k_710 % 3d) * 0.13d))), (1.86d - ((double)(J.I(k_710) >> (J.I(1d) & 31)) * 0.08d)), (3.34d - ((k_710 % 3d) * 0.06d))));
} } }
_ = J.M(s_701, N.add, ref S[776], tube_10(J.A(J.A((J.N(e_709) * 0.14d), 2.8d, 2.92d), J.A((J.N(e_709) * 0.42d), 2.86d, 2.86d), J.A((J.N(e_709) * 0.72d), 2.7d, 2.6d)), J.A(0.09d, 0.14d, 0.06d), 9d, 0d, default(Val)), J.M(J.C(H_702, 1d), N.getHex, ref S[777]));
_ = J.M(s_701, N.add, ref S[778], egg_8(0.95d, 0.16d, 0.5d, J.F2((_156, v_711, u_712) => { _ = J.Set(v_711, N.y, ref S[781], (J.Yn(v_711, ref S[779]) - ((J.Xn(u_712, ref S[780]) * J.N(e_709)) * 0.1d)));
return default(Val);
}), default(Val), default(Val)), D_703, J.A((J.N(e_709) * 1.75d), 0.32d, 1d), J.A(0d, (J.N(e_709) * (-0.5d)), (J.N(e_709) * (-0.18d))));
{ double k_713 = 0d;
for (; (k_713 < 3d); k_713++) { { _ = J.M(s_701, N.add, ref S[782], egg_8(0.12d, 0.08d, 0.2d, Val.Null, 10d, default(Val)), 4870750d, J.A((J.N(e_709) * (2.25d - (k_713 * 0.12d))), 0.2d, ((1.35d + (k_713 * 0.22d)) - 0.2d)));
} } }
_ = J.M(s_701, N.add, ref S[783], egg_8(0.38d, 0.1d, 0.9d, default(Val), default(Val), default(Val)), D_703, J.A((J.N(e_709) * 0.42d), 0.35d, (-4.05d)), J.A(0d, (J.N(e_709) * (-0.4d)), 0d));
return default(Val);
}));
_ = J.M(s_701, N.add, ref S[784], egg_8(0.24d, 0.17d, 0.18d, default(Val), default(Val), default(Val)), 3817032d, J.A(0d, 2.2d, 3.22d));
_ = J.M(s_701, N.add, ref S[785], egg_8(0.5d, 0.28d, 0.4d, default(Val), default(Val), default(Val)), 9068648d, J.A(0d, 1.6d, 2.85d));
_ = J.M(s_701, N.add, ref S[786], tube_10(J.A(J.A((-0.95d), 2.5d, 1.35d), J.A((-0.6d), 3.05d, 1.2d), J.A((-0.2d), 3.3d, 1.35d)), J.A(0.02d, 0.06d, 0.02d), 7d, 0d, default(Val)), 13148320d);
{ double k_714 = 0d;
for (; (k_714 < 17d); k_714++) { { double z_715 = (1.3d - (k_714 * 0.21d));
double t_716 = Lib.Sin((k_714 * 5.1d));
_ = J.M(s_701, N.add, ref S[787], tube_10(J.A(J.A(0d, (-0.2d), 0d), J.A(0d, 0.35d, (-0.08d)), J.A((t_716 * 0.05d), (0.62d + ((k_714 % 3d) * 0.22d)), (-0.25d))), J.A(0.17d, 0.12d, 0.01d), 6d, 0d, default(Val)), (J.T((k_714 % 3d)) ? 14217468d : 16777215d), J.A((t_716 * 0.5d), ((3.15d - (Math.Abs((z_715 - 0.5d)) * 0.36d)) - (Math.Abs(t_716) * 0.1d)), z_715), J.A(0d, 0d, ((-t_716) * 0.4d)));
} } }
_ = J.M(s_701, N.mesh, ref S[788], mat_700, b_699);
Val tusks_706 = J.M(J.A((-1d), 1d), N.map, ref S[789], J.F1((_157, e_717) => { Val q_718 = J.New((Val)Sculpt_13);
_ = J.M(q_718, N.add, ref S[790], tube_10(J.A(J.A(0d, 0.2d, 0d), J.A((J.N(e_717) * 0.08d), (-0.6d), 0.16d), J.A((J.N(e_717) * 0.12d), (-1.35d), 0.1d), J.A((J.N(e_717) * 0.05d), (-1.85d), (-0.12d))), J.A(0.2d, 0.19d, 0.13d, 0.015d), 12d, 24d, default(Val)), J.F1((_158, v_719) => J.C(mix_14(I_704, 14203016d), (J.Yn(v_719, ref S[791]) + 0.4d))));
return J.M(q_718, N.mesh, ref S[792], mat_700, b_699, J.A((J.N(e_717) * 0.42d), 1.72d, 3.05d));
}));
return J.O(L17, tusks_706, J.M(J.A((-1d), 1d), N.map, ref S[793], J.F1((_159, e_720) => glowEye_20(b_699, b_699, lidded_21(0.13d, e_720, 0.25d, 0.4d), 10149887d, J.A((J.N(e_720) * 0.46d), 2.6d, 2.95d), (J.N(e_720) * 0.5d)))));
}), J.F2((self160, b_721, mat_722) => { double I_724 = default(double);
double D_725 = default(double);
double R_726 = default(double);
Val head_727 = default(Val);
Val h_728 = default(Val);
Val s_723 = J.New((Val)Sculpt_13);
I_724 = 8160402d;
D_725 = 4080462d;
R_726 = 11036746d;
_ = J.M(s_723, N.add, ref S[794], egg_8(1.15d, 1d, 1.85d, Val.Null, 40d, 3d), I_724, J.A(0d, 2.1d, (-0.1d)));
{ double k_730 = 0d;
for (; (k_730 < 5d); k_730++) { { double z_731 = (1.25d - (k_730 * 0.68d));
_ = J.M(s_723, N.add, ref S[795], egg_8((1.24d - (Math.Abs((k_730 - 2d)) * 0.03d)), 0.62d, 0.42d, J.F2((_161, v_732, u_733) => { if ((J.Zn(u_733, ref S[797]) < 0d)) { _ = J.Set(v_732, N.y, ref S[801], (J.Yn(v_732, ref S[798]) + ((J.Zn(u_733, ref S[799]) * J.Zn(u_733, ref S[800])) * 0.16d)));
}
_ = J.Set(v_732, N.y, ref S[803], Lib.Max(J.Yn(v_732, ref S[802]), (-0.35d)));
return default(Val);
}), 30d, 2.6d), (J.T((k_730 % 2d)) ? D_725 : 5923182d), J.A(0d, 2.68d, z_731), J.A(0.12d, 0d, 0d));
{ double j_734 = (-3d);
for (; (j_734 <= 3d); j_734++) { { _ = J.M(s_723, N.add, ref S[804], egg_8(0.065d, 0.065d, 0.065d, Val.Null, 8d, default(Val)), 13159636d, J.A((Lib.Sin((j_734 * 0.38d)) * 1.2d), (2.72d + (Lib.Cos((j_734 * 0.38d)) * 0.5d)), (z_731 + 0.33d)));
} } }
} } }
_ = J.M(s_723, N.add, ref S[805], egg_8(1d, 0.5d, 1.6d, default(Val), default(Val), default(Val)), D_725, J.A(0d, 1.45d, (-0.1d)));
{ Arr t38 = (kept24 ??= J.It(J.A((-1d), 1d))); for (int it38 = 0; it38 < t38.n; it38++) { Val e_735 = t38.a[it38];
{ { double k_736 = 0d;
for (; (k_736 < 4d); k_736++) { { _ = J.M(s_723, N.add, ref S[806], egg_8(0.05d, 0.3d, 0.1d, Val.Null, 10d, default(Val)), 16747066d, J.A((J.N(e_735) * 1.14d), 1.95d, (0.55d - (k_736 * 0.42d))));
} } }
} } }
_ = J.M(s_723, N.add, ref S[807], tube_10(J.A(J.A(0d, 2.5d, (-1.8d)), J.A(0d, 2.9d, (-2.2d)), J.A(0d, 2.6d, (-2.5d))), J.A(0.14d, 0.12d, 0.06d), 10d, 0d, default(Val)), R_726);
_ = J.M(s_723, N.mesh, ref S[808], mat_722, b_721);
head_727 = grp_19(b_721, J.A(0d, 2.5d, 1.9d));
h_728 = J.New((Val)Sculpt_13);
_ = J.M(h_728, N.add, ref S[809], tube_10(J.A(J.A(0d, 0d, (-0.5d)), J.A(0d, 0.05d, 0.1d)), J.A(0.75d, 0.62d), 18d, 14d, J.F1((_162, t_737) => (Val)((1d + (0.05d * Lib.Sin((J.N(t_737) * 40d))))))), D_725);
_ = J.M(h_728, N.add, ref S[810], egg_8(0.7d, 0.72d, 0.78d, Val.Null, 30d, 2.7d), I_724, J.A(0d, 0.05d, 0.4d));
_ = J.M(h_728, N.add, ref S[811], egg_8(0.5d, 0.4d, 0.52d, Val.Null, 26d, 2.7d), D_725, J.A(0d, (-0.3d), 1.1d));
_ = J.M(h_728, N.add, ref S[812], egg_8(0.78d, 0.16d, 0.6d, Val.Null, 26d, 2.6d), D_725, J.A(0d, 0.62d, 0.45d), J.A(0.22d, 0d, 0d));
_ = J.M(h_728, N.add, ref S[813], egg_8(0.2d, 0.9d, 0.12d, Val.Null, 18d, 2.6d), R_726, J.A(0d, 0.28d, 1.14d), J.A((-0.35d), 0d, 0d));
_ = J.M(h_728, N.pair, ref S[814], J.F1((_163, e_738) => { _ = spiral_22(e_738, 0.98d, 5.2d, 0.4d, 0.8d, R_726, h_728, J.A((J.N(e_738) * 0.5d), 0.6d, 0.15d), J.A(0d, 0d, 0d));
_ = J.M(h_728, N.add, ref S[815], egg_8(0.07d, 0.07d, 0.07d, Val.Null, 8d, default(Val)), 16747066d, J.A((J.N(e_738) * 0.2d), (-0.32d), 1.6d));
{ Arr t39 = (kept25 ??= J.It(J.A(0.2d, (-0.15d)))); for (int it39 = 0; it39 < t39.n; it39++) { Val y_739 = t39.a[it39];
{ _ = J.M(h_728, N.add, ref S[816], egg_8(0.07d, 0.07d, 0.07d, Val.Null, 8d, default(Val)), 13159636d, J.A((J.N(e_738) * 0.7d), (J.N(y_739) - 0.1d), 0.6d));
} } }
return default(Val);
}));
_ = J.M(h_728, N.add, ref S[817], lathe_11(J.A(J.A(0.2d, (-0.03d)), J.A(0.26d, 0d), J.A(0.2d, 0.03d)), default(Val), 28d), 14729328d, J.A(0d, (-0.62d), 1.58d), J.A((Math.PI / 2d), 0d, 0d));
_ = J.M(h_728, N.mesh, ref S[818], mat_722, head_727);
Val legs_729 = J.M(J.A(J.A((-0.75d), (-1.2d)), J.A(0.75d, (-1.2d)), J.A((-0.75d), 1.2d), J.A(0.75d, 1.2d)), N.map, ref S[819], J.F1((_164, p164_0) => { Val x_740 = J.At(p164_0, 0d);
Val z_741 = J.At(p164_0, 1d);
Val g_742 = grp_19(b_721, J.A(x_740, 1.2d, z_741));
Val q_743 = J.New((Val)Sculpt_13);
_ = J.M(q_743, N.add, ref S[820], egg_8(0.42d, 0.45d, 0.45d, default(Val), default(Val), default(Val)), I_724, J.A(0d, 0.05d, 0d));
_ = J.M(q_743, N.add, ref S[821], tube_10(J.A(J.A(0d, 0d, 0d), J.A(0d, (-0.9d), 0d)), J.A(0.25d, 0.22d), 12d, 0d, default(Val)), D_725);
_ = J.M(q_743, N.add, ref S[822], egg_8(0.3d, 0.24d, 0.3d, default(Val), default(Val), default(Val)), R_726, J.A(0d, (-0.5d), 0d));
_ = J.M(q_743, N.add, ref S[823], lathe_11(J.A(J.A(0.01d, (-1.2d)), J.A(0.42d, (-1.18d)), J.A(0.42d, (-1.02d)), J.A(0.26d, (-0.75d))), default(Val), 28d), D_725);
_ = J.M(q_743, N.mesh, ref S[824], mat_722, g_742);
return g_742;
}));
return J.O(L18, head_727, legs_729, J.M(J.A((-1d), 1d), N.map, ref S[825], J.F1((_165, e_744) => glowEye_20(b_721, head_727, lidded_21(0.16d, e_744, 0.3d, 0.4d), 16756816d, J.A((J.N(e_744) * 0.42d), 0.2d, 1.05d), (J.N(e_744) * 0.35d)))));
}), J.F4((self166, mat_745, k_746, n_747, r_748) => { Val s_750 = default(Val);
Val T_751 = default(Val);
double F_752 = default(double);
Val g_749 = (Val)new Three.Group();
s_750 = J.New((Val)Sculpt_13);
T_751 = mix_14(15789256d, 5943488d);
F_752 = 15764074d;
_ = J.M(s_750, N.add, ref S[826], egg_8(J.N(r_748), (J.N(r_748) * 0.88d), (J.N(r_748) * 1.25d), Val.Null, 32d, default(Val)), J.F1((_167, v_753) => { double q_754 = (Lib.Sin((J.Xn(v_753, ref S[827]) * 7d)) * Lib.Sin(((J.Zn(v_753, ref S[828]) * 7d) + (J.Yn(v_753, ref S[829]) * 5d))));
return J.M(J.C(T_751, ((J.Yn(v_753, ref S[830]) / J.N(r_748)) + 0.75d)), N.lerp, ref S[831], C_4((Val)(2779784d)), ((J.Yn(v_753, ref S[833]) > 0d) ? (Lib.Max(0d, q_754) * 0.45d) : 0d));
}));
{ double i_755 = 0d;
for (; (i_755 < (J.T(k_746) ? 3d : 0d)); i_755++) { { _ = J.M(s_750, N.add, ref S[834], blade_12((Val)(((1.5d * (1d - ((J.N(k_746) / J.N(n_747)) * 0.45d))) - (i_755 * 0.2d))), 0.75d, (-0.35d), 0.35d), (J.T(i_755) ? 16035978d : F_752), J.A(0d, (J.N(r_748) * 0.72d), ((1d - i_755) * 0.55d)), J.A((-0.45d), ((Math.PI / 2d) * 0d), 0d), J.A(0.35d, 1d, 1.6d));
} } }
if (J.Eq(k_746, (Val)(2d))) { _ = J.M(s_750, N.pair, ref S[835], J.F1((_168, e_756) => { { double i_757 = 0d;
for (; (i_757 < 5d); i_757++) { { _ = J.M(s_750, N.add, ref S[836], blade_12((Val)((1.9d - (i_757 * 0.24d))), 0.55d, 0.15d, 0.35d), (J.T((i_757 % 2d)) ? 16035978d : F_752), J.A(((J.N(e_756) * J.N(r_748)) * 0.75d), (-0.1d), (0.2d - (i_757 * 0.16d))), J.A(((-0.35d) - (i_757 * 0.24d)), 0d, ((-J.N(e_756)) * 1.65d)));
} } }
return default(Val);
}));
}
if (J.Eq(k_746, (Val)((J.N(n_747) - 1d)))) { _ = J.M(s_750, N.pair, ref S[837], J.F1((_169, e_758) => { { double i_759 = 0d;
for (; (i_759 < 4d); i_759++) { { _ = J.M(s_750, N.add, ref S[838], blade_12((Val)((2.2d - (i_759 * 0.3d))), 0.6d, 0.1d, 0.35d), (J.T((i_759 % 2d)) ? 16035978d : F_752), J.A((J.N(e_758) * 0.1d), 0d, (-J.N(r_748))), J.A(((-Math.PI) / 2d), 0d, (J.N(e_758) * (0.25d + (i_759 * 0.3d)))));
} } }
return default(Val);
}));
}
if (J.Eq(k_746, (Val)(0d))) { _ = J.M(s_750, N.add, ref S[839], egg_8(1.05d, 0.62d, 1.35d, Val.Null, 30d, 2.4d), J.M(J.C(T_751, 0.95d), N.getHex, ref S[840]), J.A(0d, 0.12d, 1.35d));
_ = J.M(s_750, N.add, ref S[841], egg_8(0.95d, 0.3d, 1.2d, Val.Null, 28d, 2.4d), 15262908d, J.A(0d, (-0.62d), 1.2d), J.A(0.16d, 0d, 0d));
_ = J.M(s_750, N.add, ref S[842], egg_8(0.85d, 0.16d, 1.1d, default(Val), default(Val), default(Val)), 11029072d, J.A(0d, (-0.36d), 1.25d), J.A(0.08d, 0d, 0d));
_ = J.M(s_750, N.pair, ref S[843], J.F1((_170, e_760) => { { double i_761 = 0d;
for (; (i_761 < 6d); i_761++) { { _ = J.M(s_750, N.add, ref S[844], tube_10(J.A(J.A(0d, 0d, 0d), J.A(0d, (-0.3d), 0.03d)), J.A(0.085d, 0.01d), 6d, 0d, default(Val)), 16775920d, J.A((J.N(e_760) * (0.92d - ((i_761 * i_761) * 0.022d))), (-0.24d), (1.1d + (i_761 * 0.27d))));
} } }
_ = J.M(s_750, N.add, ref S[845], egg_8(0.14d, 0.1d, 0.12d, default(Val), default(Val), default(Val)), 2775664d, J.A((J.N(e_760) * 0.3d), 0.48d, 2.5d));
_ = J.M(s_750, N.add, ref S[846], tube_10(J.A(J.A((J.N(e_760) * 0.3d), 0.85d, 1.6d), J.A((J.N(e_760) * 0.72d), 0.98d, 1.3d), J.A((J.N(e_760) * 0.98d), 0.75d, 0.75d)), J.A(0.1d, 0.18d, 0.08d), 10d, 0d, default(Val)), 2779784d);
_ = J.M(s_750, N.add, ref S[847], tube_10(J.A(J.A((J.N(e_760) * 0.6d), 0.95d, 0.4d), J.A((J.N(e_760) * 0.95d), 1.7d, (-0.3d)), J.A((J.N(e_760) * 0.85d), 2.1d, (-1.3d))), J.A(0.24d, 0.16d, 0.01d), 12d, 0d, default(Val)), 16050372d);
{ double i_762 = 0d;
for (; (i_762 < 5d); i_762++) { { _ = J.M(s_750, N.add, ref S[848], blade_12((Val)((1.35d - (i_762 * 0.12d))), 0.5d, 0.2d, 0.35d), (J.T((i_762 % 2d)) ? 16035978d : F_752), J.A((J.N(e_760) * 1.2d), (0.35d - (i_762 * 0.24d)), 0.1d), J.A((-0.7d), 0d, ((-J.N(e_760)) * (0.9d + (i_762 * 0.35d)))));
} } }
_ = J.M(s_750, N.add, ref S[849], tube_10(J.A(J.A((J.N(e_760) * 0.75d), (-0.1d), 2.3d), J.A((J.N(e_760) * 1.4d), (-0.3d), 2.6d), J.A((J.N(e_760) * 1.8d), (-0.9d), 2d)), J.A(0.07d, 0.05d, 0.01d), 7d, 0d, default(Val)), F_752);
return default(Val);
}));
{ double i_763 = 0d;
for (; (i_763 < 4d); i_763++) { { _ = J.M(s_750, N.add, ref S[850], blade_12((Val)(1d), 0.5d, (-0.3d), 0.35d), F_752, J.A(0d, 1.05d, (0.5d - (i_763 * 0.4d))), J.A((-0.7d), 0d, 0d), J.A(0.35d, 1d, 1.4d));
} } }
}
_ = J.M(s_750, N.mesh, ref S[851], mat_745, g_749);
if (J.Eq(k_746, (Val)(0d))) { { Arr t40 = (kept26 ??= J.It(J.A((-1d), 1d))); for (int it40 = 0; it40 < t40.n; it40++) { Val e_764 = t40.a[it40];
{ _ = glowEye_20(g_749, g_749, lidded_21(0.24d, e_764, 0.3d, 0.35d), 16773792d, J.A((J.N(e_764) * 0.82d), 0.62d, 1.42d), (J.N(e_764) * 0.75d));
} } }
}
return g_749;
}), J.F3((self171, b_765, strawM_766, sackM_767) => { double wood_768 = default(double);
Val w_770 = default(Val);
Val Y_771 = default(Val);
Val st_772 = default(Val);
Val k_773 = default(Val);
Val J_774 = default(Val);
wood_768 = 9069122d;
Val woodM_769 = skin_7(default(Val));
w_770 = J.New((Val)Sculpt_13);
Y_771 = J.F1((_172, u_775) => J.C(mix_14(12101752d, 16777215d), ((J.Yn(u_775, ref S[852]) * 0.4d) + 0.65d)));
_ = J.M(w_770, N.add, ref S[853], tube_10(J.A(J.A(0d, 0d, 0d), J.A(0.06d, 1.6d, 0d), J.A(0d, 3.2d, 0d)), J.A(0.3d, 0.24d, 0.24d), 9d, 0d, default(Val)), wood_768);
_ = J.M(w_770, N.add, ref S[854], tube_10(J.A(J.A((-2.7d), 4.95d, 0d), J.A(0d, 5.1d, 0d), J.A(2.7d, 4.95d, 0d)), J.A(0.15d, 0.17d, 0.15d), 9d, 0d, default(Val)), wood_768);
_ = J.M(w_770, N.pair, ref S[855], J.F1((_173, e_776) => { { double k_777 = 0d;
for (; (k_777 < 4d); k_777++) { { _ = J.M(w_770, N.add, ref S[856], tube_10(J.A(J.A(0d, 0d, 0d), J.A((J.N(e_776) * 0.45d), ((k_777 - 1.5d) * 0.28d), 0.1d), J.A((J.N(e_776) * 0.9d), (((k_777 - 1.5d) * 0.42d) - 0.12d), 0.25d)), J.A(0.075d, 0.06d, 0.02d), 6d, 0d, default(Val)), wood_768, J.A((J.N(e_776) * 2.7d), 4.95d, 0d));
} } }
return default(Val);
}));
_ = J.M(w_770, N.add, ref S[857], lathe_11(J.A(J.A(0.75d, 0.1d), J.A(2.1d, (-0.08d)), J.A(2.2d, 0d), J.A(2.1d, 0.08d), J.A(1d, 0.22d), J.A(0.85d, 0.8d), J.A(0.55d, 1.45d), J.A(0.12d, 1.9d), J.A(0.01d, 1.9d)), J.F2((_174, v_778, a_779) => { double r_780 = Lib.Hypot(J.Xn(v_778, ref S[858]), J.Zn(v_778, ref S[859]));
if ((r_780 > 1d)) { _ = J.Set(v_778, N.y, ref S[861], (J.Yn(v_778, ref S[860]) + ((Lib.Sin(((J.N(a_779) * 3d) + 1d)) * 0.2d) * (r_780 - 1d))));
}
if ((J.Yn(v_778, ref S[863]) > 0.8d)) { _ = J.Set(v_778, N.x, ref S[866], (J.Xn(v_778, ref S[864]) + ((J.Yn(v_778, ref S[865]) - 0.8d) * 0.4d)));
}
return default(Val);
}), 48d), J.F1((_175, v_781) => ((((J.Yn(v_781, ref S[868]) > 0.2d) && (J.Yn(v_781, ref S[870]) < 0.52d)) && (Lib.Hypot(J.Xn(v_781, ref S[873]), J.Zn(v_781, ref S[874])) > 0.8d)) ? C_4((Val)(12077114d)) : C_4((Val)(6179382d)))), J.A(0d, 6.7d, 0d), J.A((-0.08d), 0d, 0.1d));
_ = J.M(w_770, N.add, ref S[875], blade_12((Val)(0.9d), 0.3d, 0.3d, 0.35d), 15790320d, J.A(0.85d, 7d, 0.3d), J.A(0d, 0d, (-0.5d)));
_ = J.M(w_770, N.mesh, ref S[876], woodM_769, b_765);
st_772 = J.New((Val)Sculpt_13);
_ = J.M(st_772, N.add, ref S[877], egg_8(1.1d, 1.5d, 1d, default(Val), default(Val), default(Val)), 11049064d, J.A(0d, 2.3d, 0d));
{ double k_782 = 0d;
for (; (k_782 < 4d); k_782++) { { _ = J.MN(st_772, N.shag, ref S[878], J.L(J.A(0d, (3.2d - (k_782 * 0.5d)), 0d), J.A((0.95d + (k_782 * 0.15d)), 0.5d, (0.9d + (k_782 * 0.14d))), 110d, 1.5d, 0.1d, Y_771, 0.92d, J.F1((_176, u_783) => (Val)((J.Yn(u_783, ref S[880]) < 0.5d))), (k_782 + 1d)));
} } }
_ = J.MN(st_772, N.shag, ref S[881], J.L(J.A(0d, 5.25d, 0d), J.A(0.75d, 0.25d, 0.7d), 80d, 0.6d, 0.07d, Y_771, 0.6d));
_ = J.M(st_772, N.pair, ref S[882], J.F1((_177, e_784) => J.MN(st_772, N.shag, ref S[883], J.L(J.A((J.N(e_784) * 2.45d), 4.95d, 0d), J.A(0.34d, 0.34d, 0.34d), 60d, 0.85d, 0.07d, Y_771, 0.5d))));
_ = J.MN(st_772, N.shag, ref S[884], J.L(J.A(0d, 6.55d, 0d), J.A(0.92d, 0.3d, 0.9d), 70d, 0.8d, 0.07d, Y_771, 0.85d, J.F1((_178, u_785) => (Val)((J.Zn(u_785, ref S[886]) < 0.55d)))));
_ = J.M(st_772, N.mesh, ref S[887], strawM_766, b_765);
k_773 = J.New((Val)Sculpt_13);
J_774 = mix_14(10126440d, 15785144d);
_ = J.M(k_773, N.add, ref S[888], lathe_11(J.A(J.A(1.25d, 3d), J.A(1.35d, 3.2d), J.A(1.2d, 4.2d), J.A(1.15d, 4.9d), J.A(0.7d, 5.25d), J.A(0.4d, 5.35d)), J.F3((_179, v_786, a_787, t_788) => { double q_789 = (1d + ((0.04d * Lib.Sin((J.N(a_787) * 8d))) * (1d - J.N(t_788))));
_ = J.Set(v_786, N.x, ref S[890], (J.Xn(v_786, ref S[889]) * q_789));
_ = J.Set(v_786, N.z, ref S[892], (J.Zn(v_786, ref S[891]) * q_789));
_ = J.Set(v_786, N.y, ref S[894], (J.Yn(v_786, ref S[893]) + ((Math.Pow((1d - J.N(t_788)), 4d) * Lib.Sin((J.N(a_787) * 9d))) * 0.16d)));
return default(Val);
}), 54d), J.F1((_180, v_790) => J.C(J_774, ((J.Yn(v_790, ref S[895]) - 3d) * 0.4d))));
_ = J.M(k_773, N.pair, ref S[896], J.F1((_181, e_791) => { _ = J.M(k_773, N.add, ref S[897], tube_10(J.A(J.A((J.N(e_791) * 0.9d), 5d, 0d), J.A((J.N(e_791) * 1.7d), 4.98d, 0d), J.A((J.N(e_791) * 2.4d), 4.9d, 0d)), J.A(0.48d, 0.46d, 0.5d), 16d, 0d, default(Val)), J.M(J.C(J_774, 0.75d), N.getHex, ref S[898]));
_ = J.M(k_773, N.add, ref S[899], egg_8(0.3d, 0.34d, 0.06d, Val.Null, 12d, 4d), ((J.N(e_791) > 0d) ? 12081738d : 5929626d), J.A((J.N(e_791) * 0.5d), 3.7d, 1.2d), J.A(0d, (J.N(e_791) * 0.35d), (J.N(e_791) * 0.2d)));
return default(Val);
}));
_ = J.M(k_773, N.add, ref S[900], egg_8(0.98d, 0.95d, 0.92d, J.F2((_182, v_792, u_793) => { double a_794 = Lib.Atan2(J.Xn(u_793, ref S[901]), J.Zn(u_793, ref S[902]));
if ((J.Yn(u_793, ref S[904]) < (-0.4d))) { double q_795 = (1d + (0.08d * Lib.Sin((a_794 * 10d))));
_ = J.Set(v_792, N.x, ref S[906], (J.Xn(v_792, ref S[905]) * q_795));
_ = J.Set(v_792, N.z, ref S[908], (J.Zn(v_792, ref S[907]) * q_795));
}
return default(Val);
}), 40d, default(Val)), J.M(J.C(J_774, 0.85d), N.getHex, ref S[909]), J.A(0d, 6.05d, 0d));
_ = J.M(k_773, N.add, ref S[910], tube_10(J.M((Val)J.A0().AddAll(Lib.Array(9d)), N.map, ref S[911], J.F2((_183, __796, i_797) => J.A(((J.N(i_797) - 4d) * 0.14d), ((5.66d - (Math.Abs((J.N(i_797) % 2d)) * 0.09d)) - ((1d - Math.Pow(((J.N(i_797) - 4d) / 4d), 2d)) * 0.1d)), (0.82d + ((1d - Math.Pow(((J.N(i_797) - 4d) / 4d), 2d)) * 0.12d))))), J.A(0.03d, 0.03d), 6d, 30d, default(Val)), 3811872d);
_ = J.M(k_773, N.add, ref S[912], tube_10(J.A(J.A(0d, 6.02d, 0.85d), J.A(0.04d, 5.98d, 1.2d), J.A((-0.02d), 6.05d, 1.5d)), J.A(0.13d, 0.09d, 0.02d), 9d, 0d, default(Val)), 15237690d);
_ = J.M(k_773, N.pair, ref S[913], J.F1((_184, e_798) => J.M(k_773, N.add, ref S[914], egg_8(0.27d, 0.27d, 0.07d, Val.Null, 16d, default(Val)), 3811872d, J.A((J.N(e_798) * 0.37d), 6.25d, 0.82d), J.A((-0.1d), (J.N(e_798) * 0.35d), 0d))));
_ = J.M(k_773, N.mesh, ref S[915], sackM_767, b_765);
{ Arr t41 = (kept27 ??= J.It(J.A((-1d), 1d))); for (int it41 = 0; it41 < t41.n; it41++) { Val e_799 = t41.a[it41];
{ _ = glowEye_20(b_765, b_765, lidded_21(0.19d, e_799, 0.3d, 0.35d), 16752704d, J.A((J.N(e_799) * 0.38d), 6.24d, 0.88d), (J.N(e_799) * 0.35d));
} } }
return default(Val);
}), J.F3((self185, w_800, ball_801, bellyM_802) => { Val A_803 = default(Val);
double K_804 = default(double);
Val s_807 = default(Val);
A_803 = mix_14(7236194d, 13156524d);
K_804 = 13146742d;
double M_805 = 8034890d;
Val mat_806 = skin_7(J.O(L7, 3d));
s_807 = J.New((Val)Sculpt_13);
_ = J.M(s_807, N.add, ref S[916], egg_8(1.75d, 1.7d, 2.3d, J.F1((_186, v_810) => { if ((J.Yn(v_810, ref S[918]) < 0d)) { _ = J.Set(v_810, N.y, ref S[920], (J.Yn(v_810, ref S[919]) * 0.25d));
}
return default(Val);
}), 36d, default(Val)), J.M(J.C(A_803, 0.2d), N.getHex, ref S[921]), J.A(0d, 0.6d, 0d));
{ double k_811 = 0d;
for (; (k_811 < 7d); k_811++) { { double r_813 = default(double);
double t_812 = ((k_811 - 3d) / 3d);
r_813 = (1.92d * Math.Sqrt((1d - ((t_812 * t_812) * 0.62d))));
_ = J.M(s_807, N.add, ref S[922], egg_8(r_813, r_813, 0.52d, J.F1((_187, v_814) => { if ((J.Yn(v_814, ref S[924]) < (-0.05d))) { _ = J.Set(v_814, N.y, ref S[925], (-0.05d));
}
double a_815 = Lib.Atan2(J.Xn(v_814, ref S[926]), J.Yn(v_814, ref S[927]));
_ = J.Set(v_814, N.x, ref S[929], (J.Xn(v_814, ref S[928]) * (1d + (0.025d * Lib.Cos((a_815 * 14d))))));
_ = J.Set(v_814, N.y, ref S[931], (J.Yn(v_814, ref S[930]) * (1d + (0.025d * Lib.Cos((a_815 * 14d))))));
return default(Val);
}), 40d, default(Val)), J.F1((_188, v_816) => J.C(A_803, ((0.3d + ((J.Yn(v_816, ref S[932]) / r_813) * 0.45d)) + (0.14d * Lib.Cos((Lib.Atan2(J.Xn(v_816, ref S[933]), J.Yn(v_816, ref S[934])) * 14d)))))), J.A(0d, 0.6d, (t_812 * 1.95d)), J.A((t_812 * 0.45d), 0d, 0d));
} } }
{ double k_817 = 0d;
for (; (k_817 < 5d); k_817++) { { _ = J.M(s_807, N.add, ref S[935], egg_8((0.34d + ((k_817 % 2d) * 0.16d)), 0.12d, 0.3d, default(Val), default(Val), default(Val)), M_805, J.A((Lib.Sin((k_817 * 2.2d)) * 0.8d), (2.25d - ((k_817 % 3d) * 0.12d)), ((k_817 - 2d) * 0.55d)), J.A(((k_817 - 2d) * 0.15d), 0d, ((-Lib.Sin((k_817 * 2.2d))) * 0.45d)));
} } }
_ = J.M(s_807, N.add, ref S[936], tube_10(J.A(J.A(0d, 0.85d, 1.7d), J.A(0d, 0.95d, 2.3d), J.A(0d, 0.78d, 2.9d), J.A(0d, 0.66d, 3.35d)), J.A(0.75d, 0.6d, 0.38d, 0.2d), 18d, 0d, default(Val)), K_804);
_ = J.M(s_807, N.add, ref S[937], egg_8(0.17d, 0.14d, 0.13d, default(Val), default(Val), default(Val)), 3810848d, J.A(0d, 0.72d, 3.42d));
_ = J.M(s_807, N.add, ref S[938], egg_8(0.52d, 0.16d, 0.62d, default(Val), default(Val), default(Val)), J.M(J.C(A_803, 0.7d), N.getHex, ref S[939]), J.A(0d, 1.42d, 2.3d), J.A(0.28d, 0d, 0d));
_ = J.M(s_807, N.pair, ref S[940], J.F1((_189, e_818) => { _ = J.M(s_807, N.add, ref S[941], egg_8(0.17d, 0.42d, 0.09d, default(Val), default(Val), default(Val)), K_804, J.A((J.N(e_818) * 0.46d), 1.72d, 2d), J.A((-0.35d), 0d, (J.N(e_818) * (-0.35d))));
_ = J.M(s_807, N.add, ref S[942], egg_8(0.1d, 0.3d, 0.06d, default(Val), default(Val), default(Val)), 15251616d, J.A((J.N(e_818) * 0.46d), 1.71d, 2.08d), J.A((-0.35d), 0d, (J.N(e_818) * (-0.35d))));
_ = J.M(s_807, N.add, ref S[943], egg_8(0.16d, 0.05d, 0.12d, default(Val), default(Val), default(Val)), 9070672d, J.A((J.N(e_818) * 0.36d), 1.27d, 2.68d), J.A(0.3d, (J.N(e_818) * 0.5d), (J.N(e_818) * (-0.35d))));
{ Arr t42 = (kept28 ??= J.It(J.A((-1.1d), 1.15d))); for (int it42 = 0; it42 < t42.n; it42++) { Val z_819 = t42.a[it42];
{ _ = J.M(s_807, N.add, ref S[944], tube_10(J.A(J.A((J.N(e_818) * 1.15d), 0.75d, z_819), J.A((J.N(e_818) * 1.42d), 0.4d, J.Add(z_819, (Val)(0.05d))), J.A((J.N(e_818) * 1.42d), 0.12d, J.Add(z_819, (Val)(0.12d)))), J.A(0.42d, 0.34d, 0.34d), 12d, 0d, default(Val)), K_804);
{ double k_820 = (-1d);
for (; (k_820 <= 1d); k_820++) { { _ = J.M(s_807, N.add, ref S[945], tube_10(J.A(J.A(0d, 0.05d, 0d), J.A(0d, 0.04d, 0.24d), J.A(0d, (-0.06d), 0.42d)), J.A(0.1d, 0.09d, 0.01d), 7d, 0d, default(Val)), 15787212d, J.A(((J.N(e_818) * 1.42d) + (k_820 * 0.18d)), 0.12d, J.Add(z_819, (Val)(0.3d))));
} } }
} } }
return default(Val);
}));
_ = J.M(s_807, N.add, ref S[946], tube_10(J.A(J.A(0d, 0.75d, (-1.9d)), J.A(0d, 0.6d, (-2.6d)), J.A(0.15d, 0.45d, (-3.3d)), J.A(0.45d, 0.5d, (-3.8d))), J.A(0.5d, 0.36d, 0.22d, 0.03d), 14d, 40d, J.F1((_190, t_821) => (Val)((1d + (0.1d * Lib.Sin((J.N(t_821) * 50d))))))), J.M(J.C(A_803, 0.6d), N.getHex, ref S[947]));
_ = J.M(s_807, N.mesh, ref S[948], mat_806, w_800);
Val be_808 = (Val)new Three.Mesh(egg_8(1.6d, 0.5d, 2d, default(Val), default(Val), default(Val)), bellyM_802);
_ = J.Set(J.Get(be_808, N.position, ref S[950]), N.y, ref S[951], 0.48d);
_ = J.Set(J.Get(be_808, N.userData, ref S[953]), N.crisp, ref S[954], true);
_ = J.M(w_800, N.add, ref S[955], be_808);
{ Arr t45 = (kept29 ??= J.It(J.A((-1d), 1d))); for (int it45 = 0; it45 < t45.n; it45++) { Val e_822 = t45.a[it45];
{ _ = glowEye_20(w_800, w_800, lidded_21(0.13d, e_822, 0.3d, 0.35d), 16760928d, J.A((J.N(e_822) * 0.38d), 1.12d, 2.76d), (J.N(e_822) * 0.6d));
} } }
Val b_809 = J.New((Val)Sculpt_13);
{ double k_823 = 0d;
for (; (k_823 < 9d); k_823++) { { double a_824 = ((k_823 / 9d) * Math.PI);
_ = J.M(b_809, N.add, ref S[956], egg_8(1.93d, 1.93d, 0.42d, J.F1((_191, v_825) => { double q_826 = Lib.Atan2(J.Xn(v_825, ref S[957]), J.Yn(v_825, ref S[958]));
_ = J.Set(v_825, N.x, ref S[960], (J.Xn(v_825, ref S[959]) * (1d + (0.02d * Lib.Cos((q_826 * 14d))))));
_ = J.Set(v_825, N.y, ref S[962], (J.Yn(v_825, ref S[961]) * (1d + (0.02d * Lib.Cos((q_826 * 14d))))));
return default(Val);
}), 34d, default(Val)), J.F1((_192, v_827) => J.C(A_803, ((0.5d + (0.2d * Lib.Cos((Lib.Atan2(J.Xn(v_827, ref S[963]), J.Yn(v_827, ref S[964])) * 14d)))) + (J.Zn(v_827, ref S[965]) * 0.3d)))), J.A(0d, 0d, 0d), J.A(0d, a_824, 0d));
} } }
{ double k_828 = 0d;
for (; (k_828 < 5d); k_828++) { { double y_829 = (0.5d - (k_828 * 0.2d));
double a_830 = (k_828 * 2.4d);
double h_831 = Math.Sqrt((1d - (y_829 * y_829)));
Val o_832 = (Val)new Three.Object3D();
_ = J.M(J.Get(o_832, N.position, ref S[966]), N.set, ref S[967], ((Lib.Cos(a_830) * h_831) * 1.9d), (y_829 * 1.9d), ((Lib.Sin(a_830) * h_831) * 1.9d));
_ = J.M(o_832, N.lookAt, ref S[968], 0d, 0d, 0d);
_ = J.M(o_832, N.updateMatrix, ref S[969]);
_ = J.M(b_809, N.put, ref S[970], egg_8(0.4d, 0.34d, 0.12d, default(Val), default(Val), default(Val)), M_805, J.Get(o_832, N.matrix, ref S[971]));
} } }
_ = J.M(b_809, N.mesh, ref S[972], mat_806, ball_801);
return default(Val);
}), J.F2((self193, g_833, iceMat_834) => { Val s_835 = default(Val);
Val R_836 = default(Val);
Val q_841 = default(Val);
Val Q_842 = default(Val);
s_835 = J.New((Val)Sculpt_13);
R_836 = mix_14(5004404d, 11058384d);
Val lump_837(Val k_844) => J.F2((_195, v_845, u_846) => { _ = J.M(v_845, N.multiplyScalar, ref S[973], ((1d + ((0.05d * Lib.Sin(J.N(J.Add((Val)((J.Xn(u_846, ref S[974]) * 5d)), k_844)))) * Lib.Sin(((J.Yn(u_846, ref S[975]) * 6d) + (J.N(k_844) * 2d))))) + (0.03d * Lib.Sin(J.N(J.Add((Val)((J.Zn(u_846, ref S[976]) * 9d)), k_844))))));
return default(Val);
});
Val add_838(Val r_847, Val p_848, Val k_849, Val c_850, Val rot_851) => J.M(s_835, N.add, ref S[977], J.CSN(egg_8_v, default(Val), J.A0().AddAll(r_847).Add(lump_837(k_849)).Add(26d).Add(2.6d)), (J.NN(out Val t46, c_850) ? t46 : J.F1((_197, v_852) => J.C(R_836, (((J.Yn(v_852, ref S[978]) / J.N(J.At(r_847, 1d))) * 0.4d) + 0.45d)))), p_848, rot_851);
_ = add_838(J.A(1.55d, 1.45d, 1.15d), J.A(0d, 3.35d, 0d), (Val)(1d), default(Val), default(Val));
_ = add_838(J.A(1.05d, 0.6d, 0.9d), J.A(0d, 2.1d, 0d), (Val)(4d), default(Val), default(Val));
_ = add_838(J.A(0.72d, 0.74d, 0.7d), J.A(0d, 5.05d, 0.25d), (Val)(2d), default(Val), default(Val));
_ = add_838(J.A(0.8d, 0.2d, 0.42d), J.A(0d, 5.42d, 0.6d), (Val)(3d), (Val)(6320780d), J.A(0.25d, 0d, 0d));
_ = J.M(s_835, N.add, ref S[979], egg_8(0.17d, 0.2d, 0.2d, default(Val), default(Val), default(Val)), 10137798d, J.A(0d, 4.98d, 0.96d));
_ = J.M(s_835, N.pair, ref S[980], J.F1((_198, e_853) => { _ = add_838(J.A(0.8d, 0.62d, 0.72d), J.A((J.N(e_853) * 1.62d), 4.25d, 0d), J.Add((Val)(5d), e_853), Val.Null, J.A(0d, 0d, (J.N(e_853) * (-0.3d))));
_ = add_838(J.A(0.48d, 0.85d, 0.5d), J.A((J.N(e_853) * 2.05d), 3.2d, 0.1d), J.Add((Val)(7d), e_853), default(Val), default(Val));
_ = add_838(J.A(0.66d, 0.72d, 0.62d), J.A((J.N(e_853) * 2.1d), 2.2d, 0.35d), J.Add((Val)(9d), e_853), default(Val), default(Val));
{ double k_854 = 0d;
for (; (k_854 < 3d); k_854++) { { _ = J.M(s_835, N.add, ref S[981], egg_8(0.2d, 0.32d, 0.22d, Val.Null, 14d, 2.6d), 8558254d, J.A(((J.N(e_853) * 2.1d) + ((k_854 - 1d) * 0.36d)), 1.62d, 0.6d), J.A(0.3d, 0d, 0d));
} } }
_ = add_838(J.A(0.62d, 0.95d, 0.62d), J.A((J.N(e_853) * 0.85d), 1.15d, 0d), J.Add((Val)(11d), e_853), default(Val), default(Val));
_ = add_838(J.A(0.78d, 0.34d, 0.95d), J.A((J.N(e_853) * 0.88d), 0.28d, 0.2d), J.Add((Val)(13d), e_853), default(Val), default(Val));
return default(Val);
}));
_ = J.MN(s_835, N.shag, ref S[982], J.L(J.A(0d, 4.72d, 0.55d), J.A(0.55d, 0.3d, 0.42d), 90d, 1.5d, 0.12d, 15792895d, 0.95d, J.F1((_199, u_855) => (Val)(((J.Yn(u_855, ref S[984]) < 0.2d) && (J.Zn(u_855, ref S[986]) > (-0.1d)))))));
_ = J.M(s_835, N.add, ref S[987], egg_8(0.4d, 0.05d, 0.05d, default(Val), default(Val), default(Val)), 2765896d, J.A(0d, 4.72d, 0.96d));
Val inner_839 = J.M(s_835, N.mesh, ref S[988], skin_7(default(Val)), g_833);
Val shell_840 = grp_19(g_833, default(Val));
q_841 = J.New((Val)Sculpt_13);
Q_842 = J.A(12577023d, 15005951d, 10147064d);
Val put_843(double r_856, double h_857, Val p_858, Val rot_859, double k_860) => J.M(q_841, N.add, ref S[989], shard_23(r_856, h_857, 0.32d), J.At(Q_842, (k_860 % 3d)), p_858, rot_859);
{ double k_861 = 0d;
for (; (k_861 < 13d); k_861++) { { double a_862 = ((k_861 / 13d) * TAU_5);
double y_863 = (2.9d + (((k_861 * 5d) % 4d) * 0.42d));
_ = put_843((0.34d + ((k_861 % 3d) * 0.1d)), (1.5d + (((k_861 * 3d) % 4d) * 0.34d)), J.A((Lib.Sin(a_862) * 1.15d), y_863, (Lib.Cos(a_862) * 0.85d)), J.A((Lib.Cos(a_862) * 1d), 0d, ((-Lib.Sin(a_862)) * 1d)), k_861);
} } }
_ = J.M(q_841, N.pair, ref S[990], J.F1((_201, e_864) => { { double k_865 = 0d;
for (; (k_865 < 4d); k_865++) { { _ = put_843(0.3d, (1.9d - (k_865 * 0.3d)), J.A((J.N(e_864) * (1.5d + (k_865 * 0.16d))), (4.5d - (k_865 * 0.1d)), (0.25d - (k_865 * 0.22d))), J.A(((-0.3d) + (k_865 * 0.05d)), 0d, (J.N(e_864) * ((-0.35d) - (k_865 * 0.26d)))), k_865);
} } }
{ double k_866 = 0d;
for (; (k_866 < 3d); k_866++) { { _ = put_843(0.22d, 1d, J.A((J.N(e_864) * 2.3d), (2.3d + (k_866 * 0.45d)), 0.1d), J.A(0d, 0d, (J.N(e_864) * ((-1.1d) + (k_866 * 0.1d)))), k_866);
} } }
_ = put_843(0.26d, 0.9d, J.A((J.N(e_864) * 0.95d), 1.5d, 0.45d), J.A(1.1d, 0d, 0d), 1d);
return default(Val);
}));
{ double k_867 = (-2d);
for (; (k_867 <= 2d); k_867++) { { _ = put_843(0.2d, (1.5d - (Math.Abs(k_867) * 0.32d)), J.A((k_867 * 0.27d), 5.5d, 0.25d), J.A((-0.12d), 0d, ((-k_867) * 0.22d)), (k_867 + 2d));
} } }
_ = J.M(q_841, N.mesh, ref S[991], iceMat_834, shell_840);
return J.O(L19, inner_839, shell_840, J.M(J.A((-1d), 1d), N.map, ref S[992], J.F1((_202, e_868) => glowEye_20(g_833, g_833, lidded_21(0.17d, e_868, 0.25d, 0.4d), 10158056d, J.A((J.N(e_868) * 0.32d), 5.14d, 0.86d), (J.N(e_868) * 0.3d)))));
}), J.F2((self203, g_869, mat_870) => { Val T_872 = default(Val);
Val st_874 = default(Val);
Val P_877 = default(Val);
Val s_871 = J.New((Val)Sculpt_13);
T_872 = mix_14(2902562d, 5933624d);
Val R_873 = rnd_6((Val)(9d));
_ = J.M(s_871, N.add, ref S[993], egg_8(2.7d, 2.1d, 2.7d, J.F2((_204, v_880, u_881) => { if ((J.Yn(v_880, ref S[995]) < 0d)) { _ = J.Set(v_880, N.y, ref S[997], (J.Yn(v_880, ref S[996]) * 0.1d));
}
_ = J.M(v_880, N.multiplyScalar, ref S[998], (1d + ((0.05d * Lib.Sin((J.Xn(u_881, ref S[999]) * 7d))) * Lib.Sin((J.Zn(u_881, ref S[1000]) * 6d)))));
return default(Val);
}), 30d, default(Val)), J.F1((_205, v_882) => J.C(T_872, (J.Yn(v_882, ref S[1001]) * 0.35d))));
{ double k_883 = 0d;
for (; (k_883 < 15d); k_883++) { { double a_884 = ((k_883 / 15d) * TAU_5);
double b_885 = ((a_884 + 0.9d) + (J.N(J.C(R_873)) * 0.8d));
double h_886 = (1.5d + (J.N(J.C(R_873)) * 1.5d));
Val pts_887 = J.A(J.A((Lib.Sin(a_884) * 3.1d), 0d, (Lib.Cos(a_884) * 3.1d)), J.A((Lib.Sin(((a_884 + b_885) / 2d)) * 2.95d), (h_886 * 0.85d), (Lib.Cos(((a_884 + b_885) / 2d)) * 2.95d)), J.A((Lib.Sin(b_885) * 2.1d), (h_886 + 0.35d), (Lib.Cos(b_885) * 2.1d)), J.A((Lib.Sin((b_885 + 0.6d)) * 1d), (h_886 + 0.5d), (Lib.Cos((b_885 + 0.6d)) * 1d)));
Val cv_888 = (Val)new Three.CatmullRomCurve3(J.M(pts_887, N.map, ref S[1002], J.F1((_206, q_889) => J.CSN(V_3_v, default(Val), J.A0().AddAll(q_889)))));
_ = J.M(s_871, N.add, ref S[1003], tube_10(pts_887, J.A(0.24d, 0.22d, 0.17d, 0.08d), 9d, 22d, default(Val)), (J.T((k_883 % 3d)) ? 5913156d : 4872752d));
{ double j_890 = 0d;
for (; (j_890 < 6d); j_890++) { { Val c_891 = J.M(cv_888, N.getPoint, ref S[1004], (0.08d + (j_890 * 0.15d)));
Val n_892 = J.M(V_3(J.X(c_891, ref S[1005]), (Val)(1.2d), J.Z(c_891, ref S[1006])), N.normalize, ref S[1007]);
Val o_893 = (Val)new Three.Object3D();
_ = J.M(J.Get(o_893, N.position, ref S[1008]), N.copy, ref S[1009], c_891);
_ = J.M(J.Get(o_893, N.quaternion, ref S[1010]), N.setFromUnitVectors, ref S[1011], V_3((Val)(0d), (Val)(1d), (Val)(0d)), n_892);
_ = J.M(o_893, N.updateMatrix, ref S[1012]);
_ = J.M(s_871, N.put, ref S[1013], tube_10(J.A(J.A(0d, 0d, 0d), J.A(0.02d, 0.4d, 0d), J.A(0.14d, 0.72d, 0d)), J.A(0.13d, 0.08d, 0.005d), 6d, 6d, default(Val)), 13148304d, J.Get(o_893, N.matrix, ref S[1014]));
} } }
if (J.T((k_883 % 2d))) { _ = J.M(s_871, N.add, ref S[1015], blade_12((Val)(0.9d), 0.55d, 0.3d, 0.35d), 6986300d, J.At(pts_887, 1d), J.A(0.9d, a_884, 0d));
}
} } }
_ = J.M(s_871, N.mesh, ref S[1016], mat_870, g_869);
st_874 = J.New((Val)Sculpt_13);
_ = J.M(st_874, N.add, ref S[1017], tube_10(J.A(J.A(0d, 1.6d, 0d), J.A(0.3d, 3.2d, 0.1d), J.A((-0.12d), 5d, 0d), J.A(0d, 6.9d, 0d)), J.A(0.85d, 0.6d, 0.46d, 0.55d), 16d, 34d, default(Val)), J.F1((_207, v_894) => J.C(T_872, (J.Yn(v_894, ref S[1018]) * 0.13d))));
{ double k_895 = 0d;
for (; (k_895 < 9d); k_895++) { { double y_896 = (2.6d + (k_895 * 0.45d));
double a_897 = (k_895 * 2.4d);
_ = J.M(st_874, N.add, ref S[1019], tube_10(J.A(J.A(0d, 0d, 0d), J.A(0d, 0.12d, 0.34d), J.A(0d, 0.02d, 0.62d)), J.A(0.13d, 0.08d, 0.005d), 6d, 6d, default(Val)), 13148304d, J.A(((Lib.Sin(a_897) * 0.4d) + 0.08d), y_896, (Lib.Cos(a_897) * 0.4d)), J.A(0d, a_897, 0d));
} } }
_ = J.M(st_874, N.pair, ref S[1020], J.F1((_208, e_898) => { _ = J.M(st_874, N.add, ref S[1021], blade_12((Val)(2.6d), 1.1d, 0.35d, 0.35d), 5937722d, J.A((J.N(e_898) * 0.2d), 4.2d, 0d), J.A(0.2d, 0d, ((-J.N(e_898)) * 1.15d)));
_ = J.M(st_874, N.add, ref S[1022], blade_12((Val)(1.8d), 0.8d, 0.3d, 0.35d), 6990914d, J.A((J.N(e_898) * 0.1d), 5.2d, 0.1d), J.A(0.7d, 0d, ((-J.N(e_898)) * 0.9d)));
return default(Val);
}));
{ double k_899 = 0d;
for (; (k_899 < 6d); k_899++) { { _ = J.M(st_874, N.add, ref S[1023], blade_12((Val)(1.35d), 0.7d, 0.5d, 0.35d), 5937722d, J.A(0d, 6.75d, 0d), J.A(1.15d, ((k_899 / 6d) * TAU_5), 0d));
} } }
Val stem_875 = J.M(st_874, N.mesh, ref S[1024], skin_7(default(Val)), g_869);
Val head_876 = grp_19(g_869, J.A(0d, 7d, 0d));
P_877 = mix_14(9049152d, 16738962d);
Val pet_878(double len_900, double w_901, double curl_902) { Val G_903 = (Val)new Three.SphereGeometry(1d, 16d, 12d);
Val p_904 = J.Get(J.Get(G_903, N.attributes, ref S[1025]), N.position, ref S[1026]);
{ double i_905 = 0d;
for (; (i_905 < J.N(J.Get(p_904, N.count, ref S[1028]))); i_905++) { { double x_906 = J.N(J.M(p_904, N.getX, ref S[1029], i_905));
double y_907 = J.N(J.M(p_904, N.getY, ref S[1030], i_905));
double z_908 = J.N(J.M(p_904, N.getZ, ref S[1031], i_905));
double t_909 = ((y_907 + 1d) / 2d);
_ = J.M(p_904, N.setXYZ, ref S[1032], i_905, ((x_906 * w_901) * (0.55d + (0.6d * Lib.Sin((t_909 * 2.4d))))), (t_909 * len_900), (((z_908 * 0.09d) - (((x_906 * x_906) * w_901) * 0.55d)) + ((t_909 > 0.72d) ? ((Math.Pow((t_909 - 0.72d), 2d) * curl_902) * 9d) : 0d)));
} } }
_ = J.M(G_903, N.computeVertexNormals, ref S[1033]);
return G_903;
}
Val petals_879 = J.A();
{ double i_910 = 0d;
for (; (i_910 < 6d); i_910++) { { Val piv_911 = grp_19(head_876, default(Val));
_ = J.Set(J.Get(piv_911, N.rotation, ref S[1035]), N.y, ref S[1036], ((i_910 / 6d) * TAU_5));
Val hold_912 = grp_19(piv_911, default(Val));
Val q_913 = J.New((Val)Sculpt_13);
_ = J.M(q_913, N.add, ref S[1037], pet_878(3d, 1.15d, 0.8d), J.F1((_210, v_914) => J.C(P_877, (J.Yn(v_914, ref S[1038]) / 3d))), J.A(0d, 0d, 0.72d), J.A((-0.22d), 0d, 0d));
_ = J.M(q_913, N.add, ref S[1039], pet_878(2.6d, 0.95d, 0.5d), J.F1((_211, v_915) => J.C(P_877, ((J.Yn(v_915, ref S[1040]) / 3d) - 0.1d))), J.A(0d, 0d, 0.45d), J.A((-0.14d), 0.5d, 0d));
_ = J.M(q_913, N.mesh, ref S[1041], mat_870, hold_912);
_ = J.M(petals_879, N.push, ref S[1042], hold_912);
} } }
return J.O(L20, stem_875, head_876, petals_879);
}), J.F2((self212, g_916, mat_917) => { Val s_918 = default(Val);
double rock_919 = default(double);
Val w_922 = default(Val);
Val cr_924 = default(Val);
s_918 = J.New((Val)Sculpt_13);
rock_919 = 6969996d;
Val legs_920 = J.M(J.A((-1d), 1d), N.map, ref S[1043], J.F1((_213, e_926) => { Val h_927 = grp_19(g_916, J.A((J.N(e_926) * 1d), 2.4d, 0d));
Val q_928 = J.New((Val)Sculpt_13);
_ = J.M(q_928, N.add, ref S[1044], egg_8(0.58d, 0.6d, 0.58d, Val.Null, 20d, 2.7d), rock_919, J.A(0d, (-0.35d), 0d));
_ = J.M(q_928, N.add, ref S[1045], egg_8(0.66d, 0.75d, 0.68d, J.F1((_214, v_930) => { _ = J.Set(v_930, N.x, ref S[1048], (J.Xn(v_930, ref S[1046]) * (1d - (J.Yn(v_930, ref S[1047]) * 0.25d))));
_ = J.Set(v_930, N.z, ref S[1051], (J.Zn(v_930, ref S[1049]) * (1d - (J.Yn(v_930, ref S[1050]) * 0.25d))));
return default(Val);
}), 22d, 3d), 5917818d, J.A(0d, (-1.45d), 0.05d));
_ = J.M(q_928, N.add, ref S[1052], egg_8(0.74d, 0.28d, 0.92d, Val.Null, 22d, 3d), 8022684d, J.A(0d, (-2.12d), 0.16d));
_ = J.M(q_928, N.mesh, ref S[1053], skin_7(default(Val)), h_927);
Val c_929 = J.New((Val)Sculpt_13);
_ = J.M(c_929, N.add, ref S[1054], shard_23(0.2d, 0.8d, 0.32d), 16777215d, J.A((J.N(e_926) * 0.35d), (-1d), 0.25d), J.A(0.2d, 0d, (J.N(e_926) * (-0.9d))));
_ = J.M(c_929, N.add, ref S[1055], shard_23(0.15d, 0.6d, 0.32d), 14737663d, J.A((J.N(e_926) * 0.4d), (-1.35d), 0d), J.A((-0.2d), 0d, (J.N(e_926) * (-1.1d))));
_ = J.M(c_929, N.mesh, ref S[1056], mat_917, h_927);
return h_927;
}));
Val body_921 = J.New((Val)Sculpt_13);
w_922 = J.A(16777215d, 15132415d, 16182015d);
{ double k_931 = 0d;
for (; (k_931 < 16d); k_931++) { { double y_932 = (1d - ((2d * (k_931 + 0.5d)) / 16d));
double a_933 = (k_931 * 2.4d);
double h_934 = Math.Sqrt((1d - (y_932 * y_932)));
Val o_935 = (Val)new Three.Object3D();
_ = J.M(J.Get(o_935, N.position, ref S[1057]), N.set, ref S[1058], ((Lib.Cos(a_933) * h_934) * 0.5d), (y_932 * 0.6d), ((Lib.Sin(a_933) * h_934) * 0.5d));
_ = J.M(J.Get(o_935, N.quaternion, ref S[1059]), N.setFromUnitVectors, ref S[1060], V_3((Val)(0d), (Val)(1d), (Val)(0d)), J.M(V_3((Val)((Lib.Cos(a_933) * h_934)), (Val)((y_932 * 1.25d)), (Val)((Lib.Sin(a_933) * h_934))), N.normalize, ref S[1061]));
_ = J.M(o_935, N.updateMatrix, ref S[1062]);
_ = J.M(body_921, N.put, ref S[1063], shard_23(0.62d, (1.5d + ((k_931 % 3d) * 0.32d)), 0.32d), J.At(w_922, (k_931 % 3d)), J.Get(o_935, N.matrix, ref S[1064]));
} } }
Val bm_923 = J.M(body_921, N.mesh, ref S[1065], mat_917, g_916, J.A(0d, 4.35d, 0d));
_ = J.M(s_918, N.add, ref S[1066], egg_8(1.05d, 0.5d, 0.85d, Val.Null, 24d, 3d), rock_919, J.A(0d, 2.65d, 0d));
_ = J.M(s_918, N.pair, ref S[1067], J.F1((_215, e_936) => J.M(s_918, N.add, ref S[1068], egg_8(0.7d, 0.55d, 0.65d, Val.Null, 22d, 2.8d), rock_919, J.A((J.N(e_936) * 1.95d), 5.45d, 0d), J.A(0d, 0d, (J.N(e_936) * (-0.3d))))));
_ = J.M(s_918, N.add, ref S[1069], egg_8(0.82d, 0.75d, 0.75d, J.F1((_216, v_937) => { _ = J.Set(v_937, N.x, ref S[1072], (J.Xn(v_937, ref S[1070]) * (1d + (J.Yn(v_937, ref S[1071]) * 0.16d))));
return default(Val);
}), 26d, 3d), rock_919, J.A(0d, 6.85d, 0.1d));
_ = J.M(s_918, N.add, ref S[1073], egg_8(0.9d, 0.2d, 0.55d, Val.Null, 22d, 3d), 5917818d, J.A(0d, 7.28d, 0.42d), J.A(0.2d, 0d, 0d));
_ = J.M(s_918, N.add, ref S[1074], egg_8(0.62d, 0.22d, 0.5d, Val.Null, 22d, 3d), 8022684d, J.A(0d, 6.3d, 0.42d));
_ = J.M(s_918, N.mesh, ref S[1075], skin_7(default(Val)), g_916);
cr_924 = J.New((Val)Sculpt_13);
{ double k_938 = (-2d);
for (; (k_938 <= 2d); k_938++) { { _ = J.M(cr_924, N.add, ref S[1076], shard_23(0.24d, (1.35d - (Math.Abs(k_938) * 0.3d)), 0.32d), J.At(w_922, ((k_938 + 2d) % 3d)), J.A((k_938 * 0.33d), 7.35d, (-0.05d)), J.A((-0.15d), 0d, ((-k_938) * 0.2d)));
} } }
_ = J.M(cr_924, N.pair, ref S[1077], J.F1((_217, e_939) => { { double k_940 = 0d;
for (; (k_940 < 3d); k_940++) { { _ = J.M(cr_924, N.add, ref S[1078], shard_23(0.24d, (1.1d - (k_940 * 0.2d)), 0.32d), J.At(w_922, k_940), J.A((J.N(e_939) * (1.75d + (k_940 * 0.28d))), (5.75d - (k_940 * 0.12d)), ((-0.1d) + (k_940 * 0.1d))), J.A(0d, 0d, (J.N(e_939) * ((-0.25d) - (k_940 * 0.32d)))));
} } }
return default(Val);
}));
_ = J.M(cr_924, N.mesh, ref S[1079], mat_917, g_916);
Val arms_925 = J.M(J.A((-1d), 1d), N.map, ref S[1080], J.F1((_218, e_941) => { Val h_942 = grp_19(g_916, J.A((J.N(e_941) * 2.1d), 5.2d, 0d));
Val q_943 = J.New((Val)Sculpt_13);
_ = J.M(q_943, N.add, ref S[1081], tube_10(J.A(J.A(0d, 0d, 0d), J.A((J.N(e_941) * 0.15d), (-0.9d), 0d)), J.A(0.36d, 0.32d), 10d, 0d, default(Val)), 5917818d);
_ = J.M(q_943, N.add, ref S[1082], egg_8(0.55d, 0.8d, 0.55d, Val.Null, 22d, 2.8d), rock_919, J.A((J.N(e_941) * 0.16d), (-1.55d), 0.05d));
_ = J.M(q_943, N.add, ref S[1083], egg_8(0.6d, 0.45d, 0.6d, Val.Null, 22d, 3d), 8022684d, J.A((J.N(e_941) * 0.16d), (-2.4d), 0.15d));
_ = J.M(q_943, N.mesh, ref S[1084], skin_7(default(Val)), h_942);
Val c_944 = J.New((Val)Sculpt_13);
{ double k_945 = 0d;
for (; (k_945 < 3d); k_945++) { { _ = J.M(c_944, N.add, ref S[1085], shard_23(0.17d, 0.85d, 0.32d), J.At(w_922, k_945), J.A(((J.N(e_941) * 0.16d) + ((k_945 - 1d) * 0.34d)), (-2.6d), 0.3d), J.A(2.5d, 0d, 0d));
} } }
_ = J.M(c_944, N.add, ref S[1086], shard_23(0.22d, 0.9d, 0.32d), J.At(w_922, 0d), J.A((J.N(e_941) * 0.55d), (-1.5d), 0d), J.A(0d, 0d, (J.N(e_941) * (-0.9d))));
_ = J.M(c_944, N.mesh, ref S[1087], mat_917, h_942);
return h_942;
}));
return J.O(L21, legs_920, arms_925, bm_923);
}), J.F2((self219, b_946, bellyM_947) => { Val s_948 = default(Val);
Val S_949 = default(Val);
double W_950 = default(double);
s_948 = J.New((Val)Sculpt_13);
S_949 = mix_14(5136934d, 10137674d);
W_950 = 12630106d;
Val R_951 = rnd_6((Val)(6d));
_ = J.M(s_948, N.add, ref S[1088], egg_8(1.9d, 1.3d, 1.7d, J.F2((_220, v_956, u_957) => { if ((J.Yn(u_957, ref S[1090]) < 0d)) { _ = J.Set(v_956, N.y, ref S[1092], (J.Yn(v_956, ref S[1091]) * 0.8d));
}
_ = J.M(v_956, N.multiplyScalar, ref S[1093], (1d + ((0.012d * Lib.Sin((J.Xn(u_957, ref S[1094]) * 21d))) * Lib.Sin((J.Zn(u_957, ref S[1095]) * 19d)))));
return default(Val);
}), 40d, default(Val)), J.F1((_221, v_958) => J.C(S_949, ((J.Yn(v_958, ref S[1096]) * 0.4d) + 0.45d))), J.A(0d, 1.2d, 0d));
{ double k_959 = 0d;
for (; (k_959 < 34d); k_959++) { { double a_960 = (J.N(J.C(R_951)) * TAU_5);
double y_961 = (0.1d + (J.N(J.C(R_951)) * 0.75d));
double h_962 = Math.Sqrt((1d - (y_961 * y_961)));
double r_963 = (0.07d + (J.N(J.C(R_951)) * 0.13d));
if (((Lib.Cos(a_960) * h_962) > 0.62d)) { continue;
}
_ = J.M(s_948, N.add, ref S[1097], egg_8(r_963, r_963, r_963, Val.Null, 10d, default(Val)), (J.T((k_959 % 3d)) ? W_950 : 6979120d), J.A(((Lib.Sin(a_960) * h_962) * 1.86d), (1.2d + (y_961 * 1.27d)), ((Lib.Cos(a_960) * h_962) * 1.66d)));
} } }
_ = J.M(s_948, N.add, ref S[1098], tube_10(J.A(J.A((-1.55d), 1.42d, 0.95d), J.A((-0.8d), 1.2d, 1.56d), J.A(0d, 1.26d, 1.72d), J.A(0.8d, 1.2d, 1.56d), J.A(1.55d, 1.42d, 0.95d)), J.A(0.03d, 0.075d, 0.07d, 0.075d, 0.03d), 8d, 30d, default(Val)), 3818520d);
_ = J.M(s_948, N.pair, ref S[1099], J.F1((_222, e_964) => { _ = J.M(s_948, N.add, ref S[1100], egg_8(0.5d, 0.5d, 0.48d, default(Val), default(Val), default(Val)), J.F1((_223, v_965) => J.C(S_949, (J.Yn(v_965, ref S[1101]) + 0.6d))), J.A((J.N(e_964) * 0.78d), 2.22d, 0.9d));
_ = J.M(s_948, N.add, ref S[1102], egg_8(0.06d, 0.045d, 0.04d, Val.Null, 8d, default(Val)), 2764816d, J.A((J.N(e_964) * 0.17d), 1.72d, 1.62d));
_ = J.M(s_948, N.add, ref S[1103], egg_8(0.72d, 0.62d, 0.95d, default(Val), default(Val), default(Val)), J.M(J.C(S_949, 0.45d), N.getHex, ref S[1104]), J.A((J.N(e_964) * 1.55d), 0.62d, (-0.55d)), J.A(0d, (J.N(e_964) * 0.3d), 0d));
_ = J.M(s_948, N.add, ref S[1105], tube_10(J.A(J.A((J.N(e_964) * 1.2d), 1d, 0.9d), J.A((J.N(e_964) * 1.62d), 0.7d, 1.15d), J.A((J.N(e_964) * 1.55d), 0.2d, 1.35d)), J.A(0.36d, 0.32d, 0.26d), 12d, 0d, default(Val)), J.M(J.C(S_949, 0.5d), N.getHex, ref S[1106]));
{ Arr t49 = (kept30 ??= J.It(J.A(J.A(1.55d, 1.5d, 0d), J.A(1.85d, (-0.2d), 0.5d)))); for (int it49 = 0; it49 < t49.n; it49++) { Val x_966 = J.At(t49.a[it49], 0d);
Val z_967 = J.At(t49.a[it49], 1d);
Val a_968 = J.At(t49.a[it49], 2d);
{ { double k_969 = (-1d);
for (; (k_969 <= 1d); k_969++) { { _ = J.M(s_948, N.add, ref S[1107], tube_10(J.A(J.A((J.N(e_964) * J.N(x_966)), 0.14d, z_967), J.A(((J.N(e_964) * J.N(x_966)) + (Lib.Sin(((J.N(e_964) * J.N(a_968)) + (k_969 * 0.5d))) * 0.4d)), 0.12d, J.Add(z_967, (Val)((Lib.Cos((k_969 * 0.5d)) * 0.45d))))), J.A(0.14d, 0.09d), 8d, 0d, default(Val)), J.M(J.C(S_949, 0.6d), N.getHex, ref S[1108]));
_ = J.M(s_948, N.add, ref S[1109], egg_8(0.14d, 0.09d, 0.14d, Val.Null, 10d, default(Val)), W_950, J.A(((J.N(e_964) * J.N(x_966)) + (Lib.Sin(((J.N(e_964) * J.N(a_968)) + (k_969 * 0.5d))) * 0.48d)), 0.1d, J.Add(z_967, (Val)((Lib.Cos((k_969 * 0.5d)) * 0.52d)))));
} } }
} } }
return default(Val);
}));
_ = J.M(s_948, N.mesh, ref S[1110], skin_7(default(Val)), b_946);
Val be_952 = (Val)new Three.Mesh(egg_8(1.55d, 0.8d, 1.45d, default(Val), default(Val), default(Val)), bellyM_947);
_ = J.M(J.Get(be_952, N.position, ref S[1111]), N.set, ref S[1112], 0d, 0.82d, 0.22d);
_ = J.Set(J.Get(be_952, N.userData, ref S[1114]), N.crisp, ref S[1115], true);
_ = J.M(b_946, N.add, ref S[1116], be_952);
Val a_953 = J.New((Val)Sculpt_13);
double I_954 = 6974584d;
double D_955 = 4474447d;
_ = J.M(a_953, N.add, ref S[1117], egg_8(0.95d, 0.26d, 0.5d, Val.Null, 28d, 5d), I_954, J.A(0d, 2.95d, (-0.35d)));
_ = J.M(a_953, N.add, ref S[1118], egg_8(0.5d, 0.3d, 0.36d, Val.Null, 22d, 4d), D_955, J.A(0d, 2.58d, (-0.35d)));
_ = J.M(a_953, N.add, ref S[1119], egg_8(0.78d, 0.14d, 0.52d, Val.Null, 24d, 4d), D_955, J.A(0d, 2.36d, (-0.35d)));
_ = J.M(a_953, N.add, ref S[1120], tube_10(J.A(J.A(0.8d, 2.98d, (-0.35d)), J.A(1.35d, 3d, (-0.35d)), J.A(1.75d, 3.08d, (-0.35d))), J.A(0.24d, 0.16d, 0.02d), 12d, 0d, default(Val)), I_954);
_ = J.M(a_953, N.add, ref S[1121], tube_10(J.A(J.A((-1.2d), 1.9d, (-0.6d)), J.A((-0.6d), 2.42d, (-0.35d)), J.A(0d, 2.52d, (-0.3d)), J.A(0.6d, 2.42d, (-0.35d)), J.A(1.2d, 1.9d, (-0.6d))), J.A(0.09d, 0.09d, 0.09d), 8d, 24d, J.F1((_224, t_970) => (Val)((1d + (0.25d * Lib.Sin((J.N(t_970) * 90d))))))), 9075296d);
_ = J.M(a_953, N.mesh, ref S[1122], skin_7(default(Val)), b_946);
{ Arr t51 = (kept31 ??= J.It(J.A((-1d), 1d))); for (int it51 = 0; it51 < t51.n; it51++) { Val e_971 = t51.a[it51];
{ Val q_972 = glowEye_20(b_946, b_946, lidded_21(0.3d, e_971, 0.35d, 0.2d), 16765024d, J.A((J.N(e_971) * 0.86d), 2.3d, 1.26d), (J.N(e_971) * 0.35d));
_ = glowEye_20(b_946, q_972, egg_8(0.2d, 0.065d, 0.05d, Val.Null, 12d, default(Val)), 2759688d, J.A(0d, (-0.02d), 0.13d), 0d);
} } }
return default(Val);
}), J.F2((self225, g_973, nk_974) => { Val s_975 = default(Val);
Val L_976 = default(Val);
double D_977 = default(double);
Val n_979 = default(Val);
s_975 = J.New((Val)Sculpt_13);
L_976 = mix_14(7630988d, 13157594d);
D_977 = 5920366d;
double M_978 = 6982226d;
_ = J.M(s_975, N.add, ref S[1123], egg_8(1.1d, 1d, 2d, J.F2((_226, v_981, u_982) => { if ((J.Zn(u_982, ref S[1125]) > 0.2d)) { _ = J.Set(v_981, N.y, ref S[1128], (J.Yn(v_981, ref S[1126]) * (1d + ((J.Zn(u_982, ref S[1127]) - 0.2d) * 0.22d))));
_ = J.Set(v_981, N.x, ref S[1130], (J.Xn(v_981, ref S[1129]) * 1.06d));
}
if ((J.Yn(u_982, ref S[1132]) < 0d)) { _ = J.Set(v_981, N.y, ref S[1134], (J.Yn(v_981, ref S[1133]) * 0.86d));
}
return default(Val);
}), 34d, 2.3d), J.F1((_227, v_983) => J.C(L_976, ((J.Yn(v_983, ref S[1135]) * 0.5d) + 0.45d))), J.A(0d, 2.4d, 0d));
_ = J.M(s_975, N.pair, ref S[1136], J.F1((_228, e_984) => { { Arr t52 = (kept32 ??= J.It(J.A(J.A(0.75d, 0.5d), J.A((-0.95d), 0.42d)))); for (int it52 = 0; it52 < t52.n; it52++) { Val z_985 = J.At(t52.a[it52], 0d);
Val r_986 = J.At(t52.a[it52], 1d);
{ _ = J.M(s_975, N.add, ref S[1137], tube_10(J.M((Val)J.A0().AddAll(Lib.Array(16d)), N.map, ref S[1138], J.F2((_229, __987, i_988) => { double a_989 = (J.N(i_988) * 0.72d);
double q_990 = (J.N(r_986) * (1d - (J.N(i_988) / 17d)));
double y_991 = (Lib.Sin(a_989) * q_990);
Val zz_992 = J.Add(z_985, (Val)((Lib.Cos(a_989) * q_990)));
return J.A((J.N(e_984) * ((1.07d * Math.Sqrt(Lib.Max(0.05d, ((1d - Math.Pow((y_991 / 1.02d), 2d)) - (Math.Pow((J.N(zz_992) / 2.1d), 2d) * 0.75d))))) + 0.02d)), (2.45d + y_991), zz_992);
})), J.A(0.05d, 0.045d, 0.03d), 6d, 60d, default(Val)), 5130872d);
} } }
return default(Val);
}));
{ Arr t53 = (kept33 ??= J.It(J.A(J.A((-0.62d), (-1.25d)), J.A(0.62d, (-1.25d)), J.A((-0.62d), 1.15d), J.A(0.62d, 1.15d)))); for (int it53 = 0; it53 < t53.n; it53++) { Val x_993 = J.At(t53.a[it53], 0d);
Val z_994 = J.At(t53.a[it53], 1d);
{ _ = J.M(s_975, N.add, ref S[1139], tube_10(J.A(J.A(x_993, 2.3d, z_994), J.A((J.N(x_993) * 1.08d), 1.25d, J.Add(z_994, (Val)(((J.N(z_994) < 0d) ? (-0.14d) : 0.08d)))), J.A((J.N(x_993) * 1.05d), 0.3d, z_994)), J.A(0.46d, 0.22d, 0.19d), 12d, 0d, default(Val)), J.M(J.C(L_976, 0.35d), N.getHex, ref S[1140]));
_ = J.M(s_975, N.add, ref S[1141], egg_8(0.26d, 0.2d, 0.32d, J.F1((_230, v_995) => { _ = J.Set(v_995, N.y, ref S[1143], Lib.Max(J.Yn(v_995, ref S[1142]), (-0.13d)));
return default(Val);
}), 16d, default(Val)), 4078162d, J.A((J.N(x_993) * 1.05d), 0.14d, J.Add(z_994, (Val)(0.06d))));
} } }
{ double k_996 = 0d;
for (; (k_996 < 3d); k_996++) { { _ = J.M(s_975, N.add, ref S[1144], egg_8(0.36d, 0.09d, 0.42d, default(Val), default(Val), default(Val)), M_978, J.A((Lib.Sin((k_996 * 2.2d)) * 0.4d), (3.3d - ((k_996 % 2d) * 0.05d)), ((1.2d - (k_996 * 0.5d)) - ((k_996 > 2d) ? 0.3d : 0d))), J.A(0d, 0d, ((-Lib.Sin((k_996 * 2.2d))) * 0.4d)));
} } }
_ = J.M(s_975, N.add, ref S[1145], tube_10(J.A(J.A(0d, 2.75d, (-1.85d)), J.A(0d, 2.85d, (-2.25d)), J.A(0d, 2.5d, (-2.45d))), J.A(0.22d, 0.2d, 0.04d), 10d, 0d, default(Val)), J.M(J.C(L_976, 0.7d), N.getHex, ref S[1146]));
_ = J.M(s_975, N.mesh, ref S[1147], skin_7(default(Val)), g_973);
n_979 = J.New((Val)Sculpt_13);
_ = J.M(n_979, N.add, ref S[1148], tube_10(J.A(J.A(0d, (-0.4d), (-0.25d)), J.A(0d, 0.5d, 0.1d), J.A(0d, 1.3d, 0.4d)), J.A(0.72d, 0.5d, 0.42d), 18d, 0d, default(Val)), J.F1((_231, v_997) => J.C(L_976, ((J.Yn(v_997, ref S[1149]) * 0.3d) + 0.5d))));
_ = J.MN(n_979, N.shag, ref S[1150], J.L(J.A(0d, 0.1d, 0.35d), J.A(0.5d, 0.65d, 0.4d), 60d, 0.7d, 0.14d, 14210278d, 0.9d, J.F1((_232, u_998) => (Val)((J.Zn(u_998, ref S[1152]) > 0.1d)))));
_ = J.M(n_979, N.add, ref S[1153], egg_8(0.42d, 0.42d, 0.55d, default(Val), default(Val), default(Val)), J.M(J.C(L_976, 0.7d), N.getHex, ref S[1154]), J.A(0d, 1.45d, 0.6d));
_ = J.M(n_979, N.add, ref S[1155], tube_10(J.A(J.A(0d, 1.42d, 0.8d), J.A(0d, 1.26d, 1.3d), J.A(0d, 1.18d, 1.55d)), J.A(0.36d, 0.25d, 0.2d), 14d, 0d, default(Val)), J.M(J.C(L_976, 0.75d), N.getHex, ref S[1156]));
_ = J.M(n_979, N.add, ref S[1157], egg_8(0.17d, 0.12d, 0.12d, default(Val), default(Val), default(Val)), 4078162d, J.A(0d, 1.24d, 1.68d));
_ = J.M(n_979, N.pair, ref S[1158], J.F1((_233, e_999) => { _ = J.M(n_979, N.add, ref S[1159], egg_8(0.34d, 0.1d, 0.16d, default(Val), default(Val), default(Val)), J.M(J.C(L_976, 0.6d), N.getHex, ref S[1160]), J.A((J.N(e_999) * 0.62d), 1.6d, 0.35d), J.A(0d, (J.N(e_999) * 0.4d), (J.N(e_999) * 0.35d)));
_ = J.M(n_979, N.add, ref S[1161], tube_10(J.A(J.A((J.N(e_999) * 0.22d), 1.75d, 0.45d), J.A((J.N(e_999) * 0.4d), 2d, 0.45d), J.A((J.N(e_999) * 0.55d), 1.85d, 0.5d)), J.A(0.13d, 0.12d, 0.1d), 9d, 0d, default(Val)), D_977);
return default(Val);
}));
Val ring_980 = J.A();
{ double i_1000 = 0d;
for (; (i_1000 <= 24d); i_1000++) { { double a_1001 = (((-Math.PI) / 2d) + ((i_1000 / 24d) * TAU_5));
_ = J.M(ring_980, N.push, ref S[1162], J.A((Lib.Cos(a_1001) * 1.45d), (3d + (Lib.Sin(a_1001) * 1.45d)), 0.5d));
} } }
_ = J.M(n_979, N.add, ref S[1163], tube_10(ring_980, J.A(0.15d, 0.17d, 0.14d, 0.17d, 0.15d), 10d, 90d, J.F1((_234, t_1002) => (Val)((1d + (0.09d * Lib.Sin((J.N(t_1002) * 150d))))))), J.F1((_235, v_1003) => J.C(mix_14(5920366d, 10130612d), ((J.Yn(v_1003, ref S[1164]) - 1.5d) / 3d))));
{ double k_1004 = 0d;
for (; (k_1004 < 9d); k_1004++) { { double a_1005 = (Math.PI * (0.08d + ((k_1004 / 8d) * 0.84d)));
double l_1006 = (0.62d + ((k_1004 % 2d) * 0.4d));
_ = J.M(n_979, N.add, ref S[1165], tube_10(J.A(J.A(0d, 0d, 0d), J.A(0d, (l_1006 * 0.5d), 0.05d), J.A((0.08d * ((k_1004 < 4d) ? 1d : (-1d))), l_1006, 0d)), J.A(0.12d, 0.08d, 0.01d), 8d, 0d, default(Val)), 11578056d, J.A((Lib.Cos(a_1005) * 1.52d), (3d + (Lib.Sin(a_1005) * 1.52d)), 0.5d), J.A(0d, 0d, (a_1005 - (Math.PI / 2d))));
} } }
_ = J.M(n_979, N.mesh, ref S[1166], skin_7(default(Val)), nk_974);
{ Arr t54 = (kept34 ??= J.It(J.A((-1d), 1d))); for (int it54 = 0; it54 < t54.n; it54++) { Val e_1007 = t54.a[it54];
{ _ = glowEye_20(nk_974, nk_974, lidded_21(0.1d, e_1007, 0.3d, 0.3d), 14734591d, J.A((J.N(e_1007) * 0.36d), 1.55d, 0.88d), (J.N(e_1007) * 0.9d));
} } }
return default(Val);
}), J.F1((self236, b_1008) => { Val s_1009 = default(Val);
Val R_1011 = default(Val);
double B_1012 = default(double);
double D_1013 = default(double);
s_1009 = J.New((Val)Sculpt_13);
double I_1010 = 5658726d;
R_1011 = mix_14(8010278d, 12610116d);
B_1012 = 14199888d;
D_1013 = 3158074d;
Val along_1014(Val o_1020, Val prof_1021, Val c_1022, Val p_1023, double n_1024) => J.M(o_1020, N.add, ref S[1167], lathe_11(prof_1021, Val.Null, n_1024), c_1022, p_1023, J.A((Math.PI / 2d), 0d, 0d));
_ = J.M(s_1009, N.add, ref S[1168], egg_8(1.25d, 0.42d, 2.6d, Val.Null, 34d, 5d), I_1010, J.A(0d, 1.15d, 0d));
_ = J.M(s_1009, N.add, ref S[1169], egg_8(1.38d, 0.1d, 2.75d, Val.Null, 34d, 6d), D_1013, J.A(0d, 1.6d, 0d));
_ = along_1014(s_1009, J.A(J.A(1.1d, (-1.7d)), J.A(1.18d, (-1.65d)), J.A(1.18d, 1.75d), J.A(1.05d, 1.9d)), J.F1((_238, v_1025) => J.C(R_1011, (0.55d + (0.25d * Lib.Sin((J.Xn(v_1025, ref S[1170]) * 3d)))))), J.A(0d, 2.55d, 0.5d), 30d);
{ Arr t55 = (kept35 ??= J.It(J.A((-0.7d), 0.35d, 1.4d))); for (int it55 = 0; it55 < t55.n; it55++) { Val z_1026 = t55.a[it55];
{ _ = along_1014(s_1009, J.A(J.A(1.16d, (-0.09d)), J.A(1.27d, (-0.05d)), J.A(1.27d, 0.05d), J.A(1.16d, 0.09d)), (Val)(B_1012), J.A(0d, 2.55d, z_1026), 30d);
{ double k_1027 = 0d;
for (; (k_1027 < 12d); k_1027++) { { double a_1028 = ((k_1027 / 12d) * TAU_5);
_ = J.M(s_1009, N.add, ref S[1171], egg_8(0.05d, 0.05d, 0.05d, Val.Null, 6d, default(Val)), 16047256d, J.A((Lib.Sin(a_1028) * 1.3d), (2.55d + (Lib.Cos(a_1028) * 1.3d)), z_1026));
} } }
} } }
_ = along_1014(s_1009, J.M(J.A(J.A(0.01d, 0.34d), J.A(0.55d, 0.28d), J.A(0.95d, 0.12d), J.A(1.08d, 0d)), N.reverse, ref S[1172]), (Val)(6974586d), J.A(0d, 2.55d, 2.35d), 30d);
_ = along_1014(s_1009, J.A(J.A(1.05d, (-0.1d)), J.A(1.22d, 0d), J.A(1.05d, 0.1d)), (Val)(B_1012), J.A(0d, 2.55d, 2.38d), 30d);
_ = J.M(s_1009, N.pair, ref S[1173], J.F1((_239, e_1029) => { _ = J.M(s_1009, N.add, ref S[1174], tube_10(J.A(J.A((J.N(e_1029) * 0.18d), 3.02d, 2.68d), J.A((J.N(e_1029) * 0.52d), 3.12d, 2.6d), J.A((J.N(e_1029) * 0.88d), 2.92d, 2.5d)), J.A(0.09d, 0.14d, 0.07d), 9d, 0d, default(Val)), D_1013);
_ = J.M(s_1009, N.add, ref S[1175], lathe_11(J.A(J.A(0.26d, (-0.04d)), J.A(0.34d, 0d), J.A(0.26d, 0.06d)), default(Val), 28d), B_1012, J.A((J.N(e_1029) * 0.46d), 2.68d, 2.62d), J.A((Math.PI / 2d), 0d, 0d));
_ = J.M(s_1009, N.add, ref S[1176], tube_10(J.A(J.A((J.N(e_1029) * 1d), 3.35d, 1.9d), J.A((J.N(e_1029) * 1.05d), 3.4d, 0d), J.A((J.N(e_1029) * 1.05d), 3.4d, (-1.1d))), J.A(0.05d, 0.05d), 7d, 0d, default(Val)), B_1012);
return default(Val);
}));
{ double k_1030 = (-3d);
for (; (k_1030 <= 3d); k_1030++) { { _ = J.M(s_1009, N.add, ref S[1177], egg_8(0.1d, 0.17d, 0.07d, Val.Null, 10d, 3d), 15787204d, J.A((k_1030 * 0.2d), (2.02d + ((k_1030 * k_1030) * 0.018d)), (2.62d - ((k_1030 * k_1030) * 0.012d))));
} } }
_ = J.M(s_1009, N.add, ref S[1178], tube_10(J.A(J.A((-0.8d), 2.28d, 2.52d), J.A(0d, 2.18d, 2.72d), J.A(0.8d, 2.28d, 2.52d)), J.A(0.06d, 0.09d, 0.06d), 8d, 0d, default(Val)), D_1013);
_ = J.M(s_1009, N.add, ref S[1179], tube_10(J.A(J.A((-0.75d), 1.92d, 2.5d), J.A(0d, 1.82d, 2.68d), J.A(0.75d, 1.92d, 2.5d)), J.A(0.06d, 0.08d, 0.06d), 8d, 0d, default(Val)), D_1013);
_ = J.M(s_1009, N.add, ref S[1180], egg_8(1.2d, 1.25d, 0.85d, Val.Null, 32d, 5d), 6959654d, J.A(0d, 2.75d, (-1.85d)));
_ = J.M(s_1009, N.add, ref S[1181], egg_8(1.4d, 0.16d, 1.1d, J.F1((_240, v_1031) => { _ = J.Set(v_1031, N.y, ref S[1185], (J.Yn(v_1031, ref S[1182]) - ((J.Xn(v_1031, ref S[1183]) * J.Xn(v_1031, ref S[1184])) * 0.09d)));
return default(Val);
}), 30d, 4d), D_1013, J.A(0d, 4.1d, (-1.85d)));
_ = J.M(s_1009, N.pair, ref S[1186], J.F1((_241, e_1032) => { _ = J.M(s_1009, N.add, ref S[1187], egg_8(0.06d, 0.4d, 0.42d, Val.Null, 18d, 4d), 16762992d, J.A((J.N(e_1032) * 1.19d), 3.15d, (-1.85d)));
_ = J.M(s_1009, N.add, ref S[1188], egg_8(0.05d, 0.46d, 0.05d, Val.Null, 8d, default(Val)), D_1013, J.A((J.N(e_1032) * 1.24d), 3.15d, (-1.85d)));
return default(Val);
}));
_ = J.M(s_1009, N.add, ref S[1189], lathe_11(J.A(J.A(0.4d, 0d), J.A(0.44d, 0.35d), J.A(0.3d, 0.62d), J.A(0.01d, 0.7d)), default(Val), 28d), B_1012, J.A(0d, 3.6d, 0.35d));
{ double k_1033 = (-4d);
for (; (k_1033 <= 4d); k_1033++) { { _ = J.M(s_1009, N.add, ref S[1190], tube_10(J.A(J.A((k_1033 * 0.1d), 1.5d, 2.6d), J.A((k_1033 * 0.22d), 0.9d, 3.15d), J.A((k_1033 * 0.31d), 0.32d, (3.5d - (Math.Abs(k_1033) * 0.13d)))), J.A(0.08d, 0.07d, 0.07d), 7d, 0d, default(Val)), B_1012);
} } }
_ = J.M(s_1009, N.add, ref S[1191], tube_10(J.A(J.A((-1.3d), 0.34d, 2.98d), J.A(0d, 0.32d, 3.52d), J.A(1.3d, 0.34d, 2.98d)), J.A(0.09d, 0.1d, 0.09d), 8d, 0d, default(Val)), B_1012);
_ = J.M(s_1009, N.mesh, ref S[1192], skin_7(default(Val)), b_1008);
Val c_1015 = J.New((Val)Sculpt_13);
_ = J.M(c_1015, N.add, ref S[1193], lathe_11(J.A(J.A(0.55d, 0d), J.A(0.4d, 0.2d), J.A(0.33d, 1d), J.A(0.62d, 1.5d), J.A(0.68d, 1.7d), J.A(0.6d, 1.72d), J.A(0.4d, 1.3d)), default(Val), 28d), D_1013);
_ = J.M(c_1015, N.add, ref S[1194], lathe_11(J.A(J.A(0.62d, 1.48d), J.A(0.72d, 1.56d), J.A(0.7d, 1.66d)), default(Val), 28d), B_1012);
Val chim_1016 = J.M(c_1015, N.mesh, ref S[1195], skin_7(default(Val)), b_1008, J.A(0d, 3.55d, 1.6d));
Val wheels_1017 = J.A();
Val wg_1018 = J.C(J.F0((_242) => { Val w_1034 = J.New((Val)Sculpt_13);
_ = J.M(w_1034, N.add, ref S[1196], lathe_11(J.A(J.A(0.55d, (-0.12d)), J.A(0.72d, (-0.12d)), J.A(0.78d, (-0.05d)), J.A(0.72d, 0.12d), J.A(0.55d, 0.12d)), Val.Null, 26d), 3158074d, J.A(0d, 0d, 0d), J.A(0d, 0d, (Math.PI / 2d)));
{ double k_1035 = 0d;
for (; (k_1035 < 8d); k_1035++) { { _ = J.M(w_1034, N.add, ref S[1197], tube_10(J.A(J.A(0d, 0.1d, 0d), J.A(0d, 0.6d, 0d)), J.A(0.06d, 0.045d), 6d, 0d, default(Val)), 11029044d, J.A(0d, 0d, 0d), J.A(((k_1035 / 8d) * TAU_5), 0d, 0d));
} } }
_ = J.M(w_1034, N.add, ref S[1198], egg_8(0.18d, 0.16d, 0.16d, default(Val), default(Val), default(Val)), B_1012, J.A(0d, 0d, 0d));
_ = J.M(w_1034, N.add, ref S[1199], egg_8(0.1d, 0.24d, 0.16d, default(Val), default(Val), default(Val)), 11029044d, J.A(0d, 0.42d, 0d));
return J.M(w_1034, N.geo, ref S[1200]);
}));
Val wm_1019 = skin_7(default(Val));
{ Arr t56 = (kept36 ??= J.It(J.A((-1.7d), 0d, 1.7d))); for (int it56 = 0; it56 < t56.n; it56++) { Val z_1036 = t56.a[it56];
{ { Arr t57 = (kept37 ??= J.It(J.A((-1d), 1d))); for (int it57 = 0; it57 < t57.n; it57++) { Val e_1037 = t57.a[it57];
{ Val w_1038 = (Val)new Three.Mesh(wg_1018, wm_1019);
_ = J.M(J.Get(w_1038, N.position, ref S[1201]), N.set, ref S[1202], (J.N(e_1037) * 1.3d), 0.72d, z_1036);
_ = J.Set(w_1038, N.castShadow, ref S[1203], true);
_ = J.Set(J.Get(w_1038, N.userData, ref S[1205]), N.crisp, ref S[1206], true);
_ = J.M(b_1008, N.add, ref S[1207], w_1038);
_ = J.M(wheels_1017, N.push, ref S[1208], w_1038);
} } }
} } }
return J.O(L22, chim_1016, wheels_1017, J.M(J.A((-1d), 1d), N.map, ref S[1209], J.F1((_243, e_1039) => glowEye_20(b_1008, b_1008, lidded_21(0.25d, e_1039, 0.3d, 0.4d), 16765562d, J.A((J.N(e_1039) * 0.46d), 2.68d, 2.66d), 0d))));
}));
return default(Val);
}
public static Val Sculpt_13_ctor(Val self) { _ = J.Set(self, N.pos, ref S[0], J.A());
_ = J.Set(self, N.nor, ref S[1], J.A());
_ = J.Set(self, N.col, ref S[2], J.A());
_ = J.Set(self, N.idx, ref S[3], J.A());
return default(Val);
}
public static Val Sculpt_13_add(Val self, Val g_115, Val color_116, Val p2_2, Val p2_3, Val p2_4) { Val p_117 = J.Def(p2_2) ? p2_2 : J.A(0d, 0d, 0d);
Val r_118 = J.Def(p2_3) ? p2_3 : J.A(0d, 0d, 0d);
Val s_119 = J.Def(p2_4) ? p2_4 : (Val)(1d);
Val m_120 = J.M((Val)new Three.Matrix4(), N.compose, ref S[4], J.CSN(V_3_v, default(Val), J.A0().AddAll(p_117)), J.M((Val)new Three.Quaternion(), N.setFromEuler, ref S[5], (Val)new Three.Euler(J.A0().AddAll(r_118))), (J.T(Lib.Array_isArray(s_119)) ? J.CSN(V_3_v, default(Val), J.A0().AddAll(s_119)) : V_3(s_119, s_119, s_119)));
return J.M(self, N.put, ref S[6], g_115, color_116, m_120);
}
public static Val Sculpt_13_put(Val self, Val g_121, Val color_122, Val m_123) { return Lib.Quick_put(self, g_121, ((J.TypeOf(color_122) == "function") ? color_122 : C_4(color_122)), m_123);
}
public static Val Sculpt_13_pair(Val self, Val fn_124) { _ = J.C(fn_124, (-1d));
_ = J.C(fn_124, 1d);
return self;
}
public static Val Sculpt_13_shag(Val self, Val[] v5) { Val c_125 = J.Arg(v5, 0);
Val r_126 = J.Arg(v5, 1);
Val n_127 = J.Arg(v5, 2);
Val len_128 = J.Arg(v5, 3);
Val w_129 = J.Arg(v5, 4);
Val color_130 = J.Arg(v5, 5);
Val droop_131 = J.Def(J.Arg(v5, 6)) ? J.Arg(v5, 6) : (Val)(0.6d);
Val keep_132 = J.Arg(v5, 7);
Val seed_133 = J.Def(J.Arg(v5, 8)) ? J.Arg(v5, 8) : (Val)(1d);
Val d_136 = default(Val);
Val side_137 = default(Val);
Val q_138 = default(Val);
Val base_139 = default(Val);
Val k_140 = default(Val);
Val R_134 = rnd_6(seed_133);
Val u_135 = V_3(default(Val), default(Val), default(Val));
d_136 = V_3(default(Val), default(Val), default(Val));
side_137 = V_3(default(Val), default(Val), default(Val));
q_138 = V_3(default(Val), default(Val), default(Val));
base_139 = V_3(default(Val), default(Val), default(Val));
k_140 = V_3(default(Val), default(Val), default(Val));
Val col_141 = ((J.TypeOf(color_130) == "function") ? color_130 : J.C(J.F1((_6, a_142) => J.F0((_7) => a_142)), C_4(color_130)));
{ double i_143 = 0d;
for (; (i_143 < J.N(n_127)); i_143++) { { Val n0_148 = default(Val);
double W_150 = default(double);
Val tint_152 = default(Val);
double y_144 = (1d - ((2d * (i_143 + 0.5d)) / J.N(n_127)));
double a_145 = (i_143 * 2.39996d);
double h_146 = Math.Sqrt((1d - (y_144 * y_144)));
_ = J.M(u_135, N.set, ref S[7], (Lib.Cos(a_145) * h_146), y_144, (Lib.Sin(a_145) * h_146));
Val j_147 = J.C(R_134);
if ((J.T(keep_132) && !J.T(J.C(keep_132, u_135)))) { continue;
}
_ = J.M(base_139, N.set, ref S[8], (J.Xn(u_135, ref S[9]) * J.N(J.At(r_126, 0d))), (J.Yn(u_135, ref S[10]) * J.N(J.At(r_126, 1d))), (J.Zn(u_135, ref S[11]) * J.N(J.At(r_126, 2d))));
n0_148 = J.M(V_3((Val)((J.Xn(u_135, ref S[12]) / J.N(J.At(r_126, 0d)))), (Val)((J.Yn(u_135, ref S[13]) / J.N(J.At(r_126, 1d)))), (Val)((J.Zn(u_135, ref S[14]) / J.N(J.At(r_126, 2d))))), N.normalize, ref S[15]);
_ = J.M(J.M(d_136, N.set, ref S[16], 0d, (-1d), (-0.15d)), N.addScaledVector, ref S[17], n0_148, (-J.N(J.M(d_136, N.dot, ref S[18], n0_148))));
if ((J.N(J.M(d_136, N.lengthSq, ref S[20])) < 0.0001d)) { _ = J.M(d_136, N.set, ref S[21], 0d, 0d, (-1d));
}
_ = J.M(d_136, N.normalize, ref S[22]);
_ = J.M(J.M(side_137, N.crossVectors, ref S[23], d_136, n0_148), N.normalize, ref S[24]);
double L_149 = (J.N(len_128) * (0.7d + (0.6d * J.N(j_147))));
W_150 = (J.N(w_129) * (0.8d + (0.4d * J.N(J.C(R_134)))));
double o_151 = (J.Len(J.Get(self, N.pos, ref S[25])) / 3d);
tint_152 = J.C(col_141, u_135);
double t1_153 = (0.78d + (0.1d * J.N(j_147)));
double t2_154 = (1.02d + (0.22d * J.N(j_147)));
Val pt_155(double al_156, double ac_157, double up_158, double t_159) { _ = J.M(J.M(J.M(J.M(q_138, N.copy, ref S[26], base_139), N.addScaledVector, ref S[27], d_136, al_156), N.addScaledVector, ref S[28], side_137, ac_157), N.addScaledVector, ref S[29], n0_148, up_158);
_ = J.M(J.Get(self, N.pos, ref S[30]), N.push, ref S[31], J.Add(J.X(q_138, ref S[32]), J.At(c_125, 0d)), J.Add(J.Y(q_138, ref S[33]), J.At(c_125, 1d)), J.Add(J.Z(q_138, ref S[34]), J.At(c_125, 2d)));
_ = J.M(J.M(J.M(k_140, N.copy, ref S[35], n0_148), N.addScaledVector, ref S[36], side_137, ((ac_157 / W_150) * 0.9d)), N.normalize, ref S[37]);
_ = J.M(J.Get(self, N.nor, ref S[38]), N.push, ref S[39], J.X(k_140, ref S[40]), J.Y(k_140, ref S[41]), J.Z(k_140, ref S[42]));
_ = J.M(J.Get(self, N.col, ref S[43]), N.push, ref S[44], (J.Gn(tint_152, N.r, ref S[45]) * t_159), (J.N(J.Get(tint_152, N.g, ref S[46])) * t_159), (J.N(J.Get(tint_152, N.b, ref S[47])) * t_159));
return default(Val);
}
_ = pt_155(((-L_149) * 0.25d), 0d, (-0.02d), t1_153);
_ = pt_155(((L_149 * 0.25d) * J.N(droop_131)), (-W_150), (J.N(len_128) * 0.1d), t1_153);
_ = pt_155(((L_149 * 0.25d) * J.N(droop_131)), W_150, (J.N(len_128) * 0.1d), t1_153);
_ = pt_155((L_149 * J.N(droop_131)), ((J.N(J.C(R_134)) - 0.5d) * W_150), ((J.N(len_128) * (1d - J.N(droop_131))) + (J.N(len_128) * 0.22d)), t2_154);
_ = pt_155(((L_149 * 0.3d) * J.N(droop_131)), 0d, (J.N(len_128) * 0.32d), 1d);
_ = J.MN(J.Get(self, N.idx, ref S[48]), N.push, ref S[49], J.L(o_151, (o_151 + 1d), (o_151 + 4d), o_151, (o_151 + 4d), (o_151 + 2d), (o_151 + 1d), (o_151 + 3d), (o_151 + 4d), (o_151 + 4d), (o_151 + 3d), (o_151 + 2d)));
} } }
return self;
}
public static Val Sculpt_13_geo(Val self) { Val g_160 = (Val)new Three.BufferGeometry();
_ = J.M(g_160, N.setAttribute, ref S[50], "position", (Val)new Three.Float32BufferAttribute(J.Get(self, N.pos, ref S[51]), 3d));
_ = J.M(g_160, N.setAttribute, ref S[52], "normal", (Val)new Three.Float32BufferAttribute(J.Get(self, N.nor, ref S[53]), 3d));
_ = J.M(g_160, N.setAttribute, ref S[54], "color", (Val)new Three.Float32BufferAttribute(J.Get(self, N.col, ref S[55]), 3d));
_ = J.M(g_160, N.setIndex, ref S[56], J.Get(self, N.idx, ref S[57]));
return g_160;
}
public static Val Sculpt_13_mesh(Val self, Val mat_161, Val par_162, Val p10_2) { Val p_163 = J.Def(p10_2) ? p10_2 : J.A(0d, 0d, 0d);
Val m_164 = (Val)new Three.Mesh(J.M(self, N.geo, ref S[58]), (J.T(out Val t1, mat_161) ? t1 : skin_7(default(Val))));
_ = J.MN(J.Get(m_164, N.position, ref S[59]), N.set, ref S[60], J.A0().AddAll(p_163));
_ = J.Set(m_164, N.castShadow, ref S[61], true);
_ = J.Set(J.Get(m_164, N.userData, ref S[63]), N.crisp, ref S[64], true);
if (J.NN(out Val t3, par_162)) { _ = J.M(t3, N.add, ref S[65], m_164); }
return m_164;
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
{ double i_44 = 0d;
for (; (i_44 < J.N(J.Get(p_41, N.count, ref S[1215]))); i_44++) { { _ = J.M(u_43, N.fromBufferAttribute, ref S[1216], p_41, i_44);
double k_45 = (J.Eq(sq_39, (Val)(2d)) ? 1d : Math.Pow(((Math.Pow(Math.Abs(J.Xn(u_43, ref S[1217])), J.N(sq_39)) + Math.Pow(Math.Abs(J.Yn(u_43, ref S[1218])), J.N(sq_39))) + Math.Pow(Math.Abs(J.Zn(u_43, ref S[1219])), J.N(sq_39))), ((-1d) / J.N(sq_39))));
_ = J.M(v_42, N.set, ref S[1220], ((J.Xn(u_43, ref S[1221]) * k_45) * rx_34), ((J.Yn(u_43, ref S[1222]) * k_45) * ry_35), ((J.Zn(u_43, ref S[1223]) * k_45) * rz_36));
if (J.T(f_37)) { _ = J.C(f_37, v_42, u_43);
}
_ = J.M(p_41, N.setXYZ, ref S[1224], i_44, J.X(v_42, ref S[1225]), J.Y(v_42, ref S[1226]), J.Z(v_42, ref S[1227]));
} } }
_ = J.M(g_40, N.computeVertexNormals, ref S[1228]);
_ = seam_9(g_40, n_38);
return g_40;
}
public static Val seam_9(Val g_46, Val n_47) { Val N_48 = J.Get(J.Get(g_46, N.attributes, ref S[1229]), N.normal, ref S[1230]);
Val a_49 = V_3(default(Val), default(Val), default(Val));
Val b_50 = V_3(default(Val), default(Val), default(Val));
{ Val i_51 = (Val)(0d);
for (; J.Lt(J.Add(i_51, n_47), J.Get(N_48, N.count, ref S[1232])); _ = (i_51 = J.Add(i_51, J.Add(n_47, (Val)(1d))))) { { _ = J.M(J.M(J.M(a_49, N.fromBufferAttribute, ref S[1233], N_48, i_51), N.add, ref S[1234], J.M(b_50, N.fromBufferAttribute, ref S[1235], N_48, J.Add(i_51, n_47))), N.normalize, ref S[1236]);
_ = J.M(N_48, N.setXYZ, ref S[1237], i_51, J.X(a_49, ref S[1238]), J.Y(a_49, ref S[1239]), J.Z(a_49, ref S[1240]));
_ = J.M(N_48, N.setXYZ, ref S[1241], J.Add(i_51, n_47), J.X(a_49, ref S[1242]), J.Y(a_49, ref S[1243]), J.Z(a_49, ref S[1244]));
} } }
return default(Val);
}
public static Val tube_10(Val pts_52, Val rads_53, double sides_54, double steps_55, Val ring_56) { Val cv_57 = (Val)new Three.CatmullRomCurve3(J.M(pts_52, N.map, ref S[1245], J.F1((_252, q_67) => J.CSN(V_3_v, default(Val), J.A0().AddAll(q_67)))));
double n_58 = (J.T(out double t62, steps_55) ? t62 : (J.Len(pts_52) * 5d));
Val pos_59 = J.A();
Val idx_60 = J.A();
Val T_61 = V_3(default(Val), default(Val), default(Val));
Val N_62 = V_3((Val)(1d), (Val)(0d), (Val)(0d));
Val B_63 = V_3(default(Val), default(Val), default(Val));
Val c_64 = V_3(default(Val), default(Val), default(Val));
double W_65 = (sides_54 + 1d);
{ double i_68 = 0d;
for (; (i_68 <= n_58); i_68++) { { double t_69 = (i_68 / n_58);
double e_70 = Lib.Min(1d, ((Lib.Min(t_69, (1d - t_69)) * n_58) / 2d));
_ = J.M(cv_57, N.getPoint, ref S[1246], t_69, c_64);
_ = J.M(cv_57, N.getTangent, ref S[1247], t_69, T_61);
_ = J.M(N_62, N.addScaledVector, ref S[1248], T_61, (-J.N(J.M(N_62, N.dot, ref S[1249], T_61))));
if ((J.N(J.M(N_62, N.lengthSq, ref S[1251])) < 0.000001d)) { _ = J.M(J.M(N_62, N.set, ref S[1252], 0d, 0d, 1d), N.addScaledVector, ref S[1253], T_61, (-J.Zn(T_61, ref S[1254])));
}
_ = J.M(N_62, N.normalize, ref S[1255]);
_ = J.M(B_63, N.crossVectors, ref S[1256], T_61, N_62);
double q_71 = (t_69 * (J.Len(rads_53) - 1d));
double k_72 = Lib.Min((J.Len(rads_53) - 2d), Math.Floor(q_71));
Val r_73 = J.Add(J.At(rads_53, k_72), (Val)(((J.N(J.At(rads_53, (k_72 + 1d))) - J.N(J.At(rads_53, k_72))) * (q_71 - k_72))));
_ = (r_73 = (J.N(r_73) * ((Math.Sqrt((1d - Math.Pow((1d - e_70), 2d))) * 0.98d) + 0.02d)));
if (J.T(ring_56)) { _ = (r_73 = (J.N(r_73) * J.N(J.C(ring_56, t_69))));
}
{ double s_74 = 0d;
for (; (s_74 <= sides_54); s_74++) { { double a_75 = ((s_74 / sides_54) * TAU_5);
_ = J.M(pos_59, N.push, ref S[1257], (J.Xn(c_64, ref S[1258]) + (((J.Xn(N_62, ref S[1259]) * Lib.Cos(a_75)) + (J.Xn(B_63, ref S[1260]) * Lib.Sin(a_75))) * J.N(r_73))), (J.Yn(c_64, ref S[1261]) + (((J.Yn(N_62, ref S[1262]) * Lib.Cos(a_75)) + (J.Yn(B_63, ref S[1263]) * Lib.Sin(a_75))) * J.N(r_73))), (J.Zn(c_64, ref S[1264]) + (((J.Zn(N_62, ref S[1265]) * Lib.Cos(a_75)) + (J.Zn(B_63, ref S[1266]) * Lib.Sin(a_75))) * J.N(r_73))));
} } }
} } }
{ double i_76 = 0d;
for (; (i_76 < n_58); i_76++) { { { double s_77 = 0d;
for (; (s_77 < sides_54); s_77++) { { double a_78 = ((i_76 * W_65) + s_77);
double b_79 = (a_78 + W_65);
_ = J.M(idx_60, N.push, ref S[1267], a_78, (a_78 + 1d), b_79, (a_78 + 1d), (b_79 + 1d), b_79);
} } }
} } }
Val g_66 = (Val)new Three.BufferGeometry();
_ = J.M(g_66, N.setAttribute, ref S[1268], "position", (Val)new Three.Float32BufferAttribute(pos_59, 3d));
_ = J.M(g_66, N.setIndex, ref S[1269], idx_60);
_ = J.M(g_66, N.computeVertexNormals, ref S[1270]);
_ = seam_9(g_66, (Val)(sides_54));
return g_66;
}
public static Val lathe_11(Val prof_80, Val f_81, double n_82) { Val pos_83 = default(Val);
Val v_85 = default(Val);
pos_83 = J.A();
Val idx_84 = J.A();
v_85 = V_3(default(Val), default(Val), default(Val));
_ = J.M(prof_80, N.forEach, ref S[1271], J.F2((_254, p254_0, j_89) => { Val r_87 = J.At(p254_0, 0d);
Val y_88 = J.At(p254_0, 1d);
{ double i_90 = 0d;
for (; (i_90 <= n_82); i_90++) { { double a_91 = ((i_90 / n_82) * TAU_5);
_ = J.M(v_85, N.set, ref S[1272], (Lib.Sin(a_91) * J.N(r_87)), y_88, (Lib.Cos(a_91) * J.N(r_87)));
if (J.T(f_81)) { _ = J.C(f_81, v_85, a_91, (J.N(j_89) / (J.Len(prof_80) - 1d)));
}
_ = J.M(pos_83, N.push, ref S[1273], J.X(v_85, ref S[1274]), J.Y(v_85, ref S[1275]), J.Z(v_85, ref S[1276]));
} } }
return default(Val);
}));
{ double j_92 = 0d;
for (; ((j_92 + 1d) < J.Len(prof_80)); j_92++) { { { double i_93 = 0d;
for (; (i_93 < n_82); i_93++) { { double a_94 = ((j_92 * (n_82 + 1d)) + i_93);
double b_95 = ((a_94 + n_82) + 1d);
_ = J.M(idx_84, N.push, ref S[1277], a_94, (a_94 + 1d), b_95, (a_94 + 1d), (b_95 + 1d), b_95);
} } }
} } }
Val g_86 = (Val)new Three.BufferGeometry();
_ = J.M(g_86, N.setAttribute, ref S[1278], "position", (Val)new Three.Float32BufferAttribute(pos_83, 3d));
_ = J.M(g_86, N.setIndex, ref S[1279], idx_84);
_ = J.M(g_86, N.computeVertexNormals, ref S[1280]);
_ = seam_9(g_86, (Val)(n_82));
return g_86;
}
public static Val blade_12(Val len_96, double w_97, double bend_98, double tip_99) { Val pos_100 = J.A();
Val nor_101 = J.A();
Val idx_102 = J.A();
double n_103 = 5d;
{ Arr t63 = (kept38 ??= J.It(J.A(1d, (-1d)))); for (int it63 = 0; it63 < t63.n; it63++) { Val s_105 = t63.a[it63];
{ { double i_106 = 0d;
for (; (i_106 <= n_103); i_106++) { { double t_107 = (i_106 / n_103);
double k_108 = ((w_97 * Math.Pow(Lib.Sin((Math.PI * Lib.Min(1d, (0.18d + (t_107 * (1d - (tip_99 * 0.3d))))))), 0.8d)) * ((t_107 > 0.999d) ? 0.06d : 1d));
{ Arr t64 = (kept39 ??= J.It(J.A((-1d), 0d, 1d))); for (int it64 = 0; it64 < t64.n; it64++) { Val e_109 = t64.a[it64];
{ _ = J.M(pos_100, N.push, ref S[1281], ((J.N(e_109) * k_108) * 0.5d), (t_107 * J.N(len_96)), ((((bend_98 * J.N(len_96)) * t_107) * t_107) + (J.T(e_109) ? 0d : (w_97 * 0.1d))));
_ = J.M(nor_101, N.push, ref S[1282], (J.N(e_109) * 0.35d), 0.1d, s_105);
} } }
} } }
} } }
{ double q_110 = 0d;
for (; (q_110 < 2d); q_110++) { { { double i_111 = 0d;
for (; (i_111 < n_103); i_111++) { { { double e_112 = 0d;
for (; (e_112 < 2d); e_112++) { { double a_113 = ((((q_110 * (n_103 + 1d)) * 3d) + (i_111 * 3d)) + e_112);
double b_114 = (a_113 + 3d);
if (J.T(q_110)) { _ = J.M(idx_102, N.push, ref S[1283], a_113, b_114, (a_113 + 1d), (a_113 + 1d), b_114, (b_114 + 1d));
} else { _ = J.M(idx_102, N.push, ref S[1284], a_113, (a_113 + 1d), b_114, (a_113 + 1d), (b_114 + 1d), b_114);
}
} } }
} } }
} } }
Val g_104 = (Val)new Three.BufferGeometry();
_ = J.M(g_104, N.setAttribute, ref S[1285], "position", (Val)new Three.Float32BufferAttribute(pos_100, 3d));
_ = J.M(g_104, N.setAttribute, ref S[1286], "normal", (Val)new Three.Float32BufferAttribute(nor_101, 3d));
_ = J.M(g_104, N.setIndex, ref S[1287], idx_102);
return g_104;
}
public static Val mix_14(double a_165, double b_166) { Val A_167 = default(Val);
Val B_168 = default(Val);
Val o_169 = default(Val);
A_167 = C_4((Val)(a_165));
B_168 = C_4((Val)(b_166));
o_169 = (Val)new Three.Color();
return J.F1((_257, k_170) => J.M(J.M(o_169, N.copy, ref S[1288], A_167), N.lerp, ref S[1289], B_168, Lib.Max(0d, Lib.Min(1d, J.N(k_170)))));
}
public static Val eye_17(Val s_171, double x_172, double y_173, double z_174, double r_175, double turn_176) { _ = J.M(s_171, N.add, ref S[1290], eyeBall_15, 2365986d, J.A(x_172, y_173, z_174), J.A(0d, turn_176, 0d), r_175);
_ = J.M(s_171, N.add, ref S[1291], glint_16, 16777215d, J.A((x_172 + (r_175 * 0.3d)), (y_173 + (r_175 * 0.42d)), (z_174 + (r_175 * 0.46d))), J.A(0d, turn_176, 0d), (r_175 * 0.28d));
return default(Val);
}
public static Val grp_19(Val par_297, Val p259_1) { Val p_298 = J.Def(p259_1) ? p259_1 : J.A(0d, 0d, 0d);
Val g_299 = (Val)new Three.Group();
_ = J.MN(J.Get(g_299, N.position, ref S[1292]), N.set, ref S[1293], J.A0().AddAll(p_298));
if (J.NN(out Val t65, par_297)) { _ = J.M(t65, N.add, ref S[1294], g_299); }
return g_299;
}
public static Val glowEye_20(Val g_300, Val par_301, Val geo_302, double col_303, Val p_304, double ry_305) { Val m_306 = (Val)new Three.Mesh(geo_302, (Val)new Three.MeshBasicMaterial(J.O(L23, col_303)));
_ = J.MN(J.Get(m_306, N.position, ref S[1295]), N.set, ref S[1296], J.A0().AddAll(p_304));
_ = J.Set(J.Get(m_306, N.rotation, ref S[1298]), N.y, ref S[1299], ry_305);
_ = J.Set(J.Get(m_306, N.userData, ref S[1301]), N.crisp, ref S[1302], true);
_ = J.M(par_301, N.add, ref S[1303], m_306);
return m_306;
}
public static Val lidded_21(double r_307, Val e_308, double lid_309, double slant_310) { return egg_8(r_307, (r_307 * 1.1d), (r_307 * 0.45d), J.F1((_262, v_311) => { _ = J.Set(v_311, N.y, ref S[1306], Lib.Min(J.Yn(v_311, ref S[1304]), ((r_307 * lid_309) + ((J.Xn(v_311, ref S[1305]) * J.N(e_308)) * slant_310))));
return default(Val);
}), 16d, default(Val));
}
public static Val spiral_22(Val e_312, Val R_313, Val turns_314, Val rad_315, Val out_316, Val col_317, Val s_318, Val p_319, Val r_320) { Val pts_321 = J.A();
Val rs_322 = J.A();
{ double i_324 = 0d;
for (; (i_324 <= 14d); i_324++) { { double t_325 = (i_324 / 14d);
double a_326 = (1.9d - (t_325 * J.N(turns_314)));
double k_327 = (J.N(R_313) * (1d - (t_325 * 0.5d)));
_ = J.M(pts_321, N.push, ref S[1307], J.A((((J.N(e_312) * J.N(out_316)) * t_325) * t_325), (Lib.Sin(a_326) * k_327), (Lib.Cos(a_326) * (-k_327))));
_ = J.M(rs_322, N.push, ref S[1308], (J.N(rad_315) * (1d - (t_325 * 0.85d))));
} } }
Val o_323 = J.M(J.At(pts_321, 0d), N.slice, ref S[1309]);
{ Arr t68 = J.It(pts_321); for (int it68 = 0; it68 < t68.n; it68++) { Val q_328 = t68.a[it68];
{ { double i_329 = 0d;
for (; (i_329 < 3d); i_329++) { { _ = J.SetK(q_328, i_329, (J.N(J.GetK(q_328, i_329)) - J.N(J.At(o_323, i_329))));
} } }
} } }
_ = J.M(s_318, N.add, ref S[1310], tube_10(pts_321, rs_322, 10d, 76d, J.F1((_264, t_330) => (Val)((1d + (0.06d * Lib.Sin((J.N(t_330) * 80d))))))), col_317, p_319, r_320);
return default(Val);
}
public static Val shard_23(double r_331, double h_332, double tip_333) { Val pos_334 = J.A();
Val q_335(double a_337, double y_338, double k_339) => J.A(((Lib.Sin(a_337) * r_331) * k_339), y_338, ((Lib.Cos(a_337) * r_331) * k_339));
{ double i_340 = 0d;
for (; (i_340 < 6d); i_340++) { { double a_341 = ((i_340 / 6d) * TAU_5);
double b_342 = (((i_340 + 1d) / 6d) * TAU_5);
Val A_343 = q_335(a_341, 0d, 0.72d);
Val B_344 = q_335(b_342, 0d, 0.72d);
Val D_345 = q_335(a_341, (h_332 * (1d - tip_333)), 1d);
Val E_346 = q_335(b_342, (h_332 * (1d - tip_333)), 1d);
Val T_347 = J.A((r_331 * 0.12d), h_332, 0d);
_ = J.MN(pos_334, N.push, ref S[1311], J.A0().AddAll(A_343).AddAll(B_344).AddAll(E_346).AddAll(A_343).AddAll(E_346).AddAll(D_345).AddAll(D_345).AddAll(E_346).AddAll(T_347).AddAll(B_344).AddAll(A_343).Add(0d).Add(0d).Add(0d));
} } }
Val g_336 = (Val)new Three.BufferGeometry();
_ = J.M(g_336, N.setAttribute, ref S[1312], "position", (Val)new Three.Float32BufferAttribute(pos_334, 3d));
_ = J.M(g_336, N.computeVertexNormals, ref S[1313]);
return g_336;
}
}
}
