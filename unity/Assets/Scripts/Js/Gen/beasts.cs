// Written by unity/tools/translate from src/beasts.js. Do not edit: change the browser game and run the tool again.
#pragma warning disable
using System;
using Unity.IL2CPP.CompilerServices;

namespace Wisp.Js {
[Il2CppSetOption(Option.NullChecks, false), Il2CppSetOption(Option.ArrayBoundsChecks, false)]
public static class M_beasts {
static readonly Site[] S = new Site[1353];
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
static Arr kept9;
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
static Val V_3_c; public static Val V_3_v { get { if (!J.NN(V_3_c)) V_3_c = J.F3((_, a0, a1, a2) => V_3(a0, a1, a2)); return V_3_c; } }
static Val egg_8_c; public static Val egg_8_v { get { if (!J.NN(egg_8_c)) egg_8_c = J.F6((_, a0, a1, a2, a3, a4, a5) => egg_8(J.N(a0), J.N(a1), J.N(a2), a3, a4, a5)); return egg_8_c; } }
internal static bool begun;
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
FRIENDS_18 = J.O(L0, J.F0((self12) => { Val m_191 = default(Val);
Val s_192 = default(Val);
double O_193 = default(double);
double K_194 = default(double);
double D_195 = default(double);
Val bel_196 = default(Val);
Val tm_198 = default(Val);
Val hd_199 = default(Val);
Val h_200 = default(Val);
Val ears_201 = default(Val);
Val g_190 = (Val)new Three.Group();
m_191 = skin_7(J.O(L1, 3d, 1838084d));
s_192 = J.New((Val)Sculpt_13);
O_193 = 15764036d;
K_194 = 16769716d;
D_195 = 12079658d;
bel_196 = mix_14(K_194, O_193);
_ = J.M(s_192, N.add, ref S[105], egg_8(0.27d, 0.26d, 0.36d, default(Val), default(Val), default(Val)), J.F1((_13, v_202) => J.C(bel_196, ((J.Yn(v_202, ref S[106]) + 0.12d) * 5d))), J.A(0d, 0.36d, (-0.08d)));
_ = J.M(s_192, N.pair, ref S[107], J.F1((_14, e_203) => { { Arr t5 = (kept9 ??= J.It(J.A(0.14d, (-0.28d)))); for (int it5 = 0; it5 < t5.n; it5++) { Val z_204 = t5.a[it5];
{ _ = J.M(s_192, N.add, ref S[108], tube_10(J.A(J.A(0d, 0.12d, 0d), J.A(0d, (-0.06d), 0.01d), J.A(0d, (-0.17d), 0.05d)), J.A(0.1d, 0.085d, 0.1d), 10d, 0d, default(Val)), J.F1((_15, v_205) => ((J.Yn(v_205, ref S[110]) < (-0.1d)) ? C_4((Val)(D_195)) : C_4((Val)(O_193)))), J.A((J.N(e_203) * 0.15d), 0.2d, z_204));
} } }
return default(Val);
}));
_ = J.MN(s_192, N.shag, ref S[111], J.L(J.A(0d, 0.5d, 0.12d), J.A(0.24d, 0.2d, 0.22d), 46d, 0.16d, 0.05d, K_194, 0.7d, J.F1((_16, u_206) => (Val)((J.Zn(u_206, ref S[113]) > (-0.3d))))));
Val tail_197 = J.New((Val)Sculpt_13);
_ = J.M(tail_197, N.add, ref S[114], tube_10(J.A(J.A(0d, 0d, 0d), J.A(0d, 0.14d, (-0.14d)), J.A(0d, 0.34d, (-0.12d)), J.A(0.02d, 0.52d, (-0.2d))), J.A(0.05d, 0.11d, 0.09d, 0.01d), 10d, 0d, default(Val)), J.F1((_17, v_207) => J.C(mix_14(O_193, 16770698d), ((J.Yn(v_207, ref S[115]) - 0.05d) * 2.6d))));
tm_198 = J.M(tail_197, N.mesh, ref S[116], (Val)new Three.MeshBasicMaterial(J.O(L2, true)), g_190, J.A(0d, 0.45d, (-0.4d)));
_ = J.M(s_192, N.mesh, ref S[117], m_191, g_190);
hd_199 = J.New((Val)Sculpt_13);
_ = J.M(hd_199, N.add, ref S[118], egg_8(0.31d, 0.27d, 0.27d, J.F1((_18, v_208) => { if ((J.Yn(v_208, ref S[120]) < 0d)) { _ = J.Set(v_208, N.x, ref S[123], (J.Xn(v_208, ref S[121]) * (1d + (J.Yn(v_208, ref S[122]) * (-0.35d)))));
}
return default(Val);
}), default(Val), default(Val)), O_193);
_ = J.M(hd_199, N.add, ref S[124], egg_8(0.15d, 0.115d, 0.15d, default(Val), default(Val), default(Val)), K_194, J.A(0d, (-0.08d), 0.23d));
_ = J.M(hd_199, N.add, ref S[125], egg_8(0.05d, 0.038d, 0.035d, Val.Null, 10d, default(Val)), 3810336d, J.A(0d, (-0.02d), 0.375d));
_ = J.M(hd_199, N.add, ref S[126], tube_10(J.A(J.A((-0.075d), (-0.09d), 0.345d), J.A((-0.035d), (-0.12d), 0.365d), J.A(0d, (-0.095d), 0.38d), J.A(0.035d, (-0.12d), 0.365d), J.A(0.075d, (-0.09d), 0.345d)), J.A(0.01d, 0.01d, 0.01d), 6d, 0d, default(Val)), 5910564d);
_ = J.M(hd_199, N.add, ref S[127], egg_8(0.07d, 0.09d, 0.03d, Val.Null, 10d, default(Val)), K_194, J.A(0d, 0.13d, 0.235d), J.A((-0.45d), 0d, 0d));
_ = J.M(hd_199, N.pair, ref S[128], J.F1((_19, e_209) => { _ = eye_17(hd_199, (J.N(e_209) * 0.135d), 0.035d, 0.235d, 0.052d, (J.N(e_209) * 0.35d));
_ = J.M(hd_199, N.add, ref S[129], egg_8(0.045d, 0.02d, 0.02d, Val.Null, 8d, default(Val)), K_194, J.A((J.N(e_209) * 0.13d), 0.135d, 0.225d));
return default(Val);
}));
h_200 = J.M(hd_199, N.mesh, ref S[130], m_191, g_190, J.A(0d, 0.68d, 0.24d));
ears_201 = J.M(J.A((-1d), 1d), N.map, ref S[131], J.F1((_20, e_210) => { Val q_211 = J.New((Val)Sculpt_13);
_ = J.M(q_211, N.add, ref S[132], tube_10(J.A(J.A(0d, 0d, 0d), J.A((J.N(e_210) * 0.1d), 0.05d, 0d), J.A((J.N(e_210) * 0.19d), (-0.08d), 0.02d), J.A((J.N(e_210) * 0.2d), (-0.24d), 0.05d)), J.A(0.05d, 0.09d, 0.1d, 0.05d), 10d, 0d, default(Val)), D_195, J.A(0d, 0d, 0d), J.A(0d, 0d, 0d), J.A(1d, 1d, 0.6d));
return J.M(q_211, N.mesh, ref S[133], m_191, h_200, J.A((J.N(e_210) * 0.19d), 0.18d, 0d));
}));
return J.O(L3, g_190, J.F2((self21, t_212, go_213) => { _ = J.Set(J.Get(tm_198, N.rotation, ref S[135]), N.z, ref S[136], (Lib.Sin((J.N(t_212) * 9d)) * (J.T(go_213) ? 0.5d : 0.35d)));
_ = J.Set(J.Get(h_200, N.rotation, ref S[138]), N.z, ref S[139], (Lib.Sin((J.N(t_212) * 0.9d)) * 0.12d));
_ = J.Set(J.Get(h_200, N.position, ref S[141]), N.y, ref S[142], (0.68d + (Lib.Sin((J.N(t_212) * 2.4d)) * 0.012d)));
_ = J.M(ears_201, N.forEach, ref S[143], J.F2((_22, q_214, i_215) => (Val)(J.Set(J.Get(q_214, N.rotation, ref S[145]), N.z, ref S[146], (((J.T(i_215) ? 1d : (-1d)) * Lib.Sin((J.N(t_212) * (J.T(go_213) ? 12d : 2.4d)))) * (J.T(go_213) ? 0.3d : 0.05d))))));
return default(Val);
}));
}), J.F0((self23) => { Val g_216 = default(Val);
Val s_218 = default(Val);
Val M_219 = default(Val);
Val q_221 = default(Val);
g_216 = (Val)new Three.Group();
Val m_217 = skin_7(J.O(L1, 3d, 788486d));
s_218 = J.New((Val)Sculpt_13);
M_219 = mix_14(5914156d, 10122320d);
_ = J.M(s_218, N.add, ref S[147], egg_8(0.44d, 0.4d, 0.42d, J.F2((_24, v_222, u_223) => { double d_224 = ((J.Yn(u_223, ref S[149]) < 0d) ? (1d - ((0.2d * J.Yn(u_223, ref S[150])) * J.Yn(u_223, ref S[151]))) : 1d);
_ = J.Set(v_222, N.x, ref S[153], (J.Xn(v_222, ref S[152]) * d_224));
_ = J.Set(v_222, N.z, ref S[155], (J.Zn(v_222, ref S[154]) * d_224));
if ((J.Yn(u_223, ref S[157]) < (-0.5d))) { _ = J.Set(v_222, N.y, ref S[159], (J.Yn(v_222, ref S[158]) * 0.82d));
}
double a_225 = Lib.Atan2(J.Xn(u_223, ref S[160]), J.Zn(u_223, ref S[161]));
double k_226 = Lib.Max(0d, (1d - (Math.Abs((J.Yn(u_223, ref S[162]) - 0.25d)) * 2.6d)));
_ = J.M(v_222, N.multiplyScalar, ref S[163], (1d + ((k_226 * 0.05d) * Lib.Sin((a_225 * 6d)))));
return default(Val);
}), default(Val), default(Val)), J.F1((_25, v_227) => J.C(M_219, ((J.Yn(v_227, ref S[164]) + 0.35d) * 1.5d))), J.A(0d, 0.42d, 0d));
_ = J.M(s_218, N.add, ref S[165], egg_8(0.3d, 0.19d, 0.1d, default(Val), default(Val), default(Val)), 13148280d, J.A(0d, 0.4d, 0.35d), J.A((-0.1d), 0d, 0d));
_ = J.M(s_218, N.pair, ref S[166], J.F1((_26, e_228) => { _ = J.M(s_218, N.add, ref S[167], egg_8(0.14d, 0.08d, 0.18d, default(Val), default(Val), default(Val)), 4862500d, J.A((J.N(e_228) * 0.2d), 0.07d, 0.12d));
_ = J.M(s_218, N.add, ref S[168], egg_8(0.09d, 0.14d, 0.09d, default(Val), default(Val), default(Val)), 8017984d, J.A((J.N(e_228) * 0.42d), 0.36d, 0.1d), J.A(0d, 0d, (J.N(e_228) * 0.5d)));
_ = eye_17(s_218, (J.N(e_228) * 0.12d), 0.46d, 0.42d, 0.055d, (J.N(e_228) * 0.25d));
_ = J.M(s_218, N.add, ref S[169], egg_8(0.045d, 0.028d, 0.02d, Val.Null, 8d, default(Val)), 14719610d, J.A((J.N(e_228) * 0.2d), 0.385d, 0.42d), J.A(0d, (J.N(e_228) * 0.4d), 0d));
return default(Val);
}));
_ = J.M(s_218, N.add, ref S[170], tube_10(J.A(J.A((-0.06d), 0.36d, 0.452d), J.A(0d, 0.33d, 0.456d), J.A(0.06d, 0.36d, 0.452d)), J.A(0.011d, 0.011d, 0.011d), 6d, 0d, default(Val)), 4860444d);
_ = J.M(s_218, N.mesh, ref S[171], m_217, g_216);
Val sp_220 = J.New((Val)Sculpt_13);
_ = J.M(sp_220, N.add, ref S[172], tube_10(J.A(J.A(0d, 0d, 0d), J.A(0.02d, 0.12d, 0d), J.A(0d, 0.22d, 0.01d)), J.A(0.028d, 0.022d, 0.018d), 8d, 0d, default(Val)), 6987850d);
{ Arr t10 = (kept10 ??= J.It(J.A(J.A((-1.05d), 0.26d), J.A(0.95d, 0.3d)))); for (int it10 = 0; it10 < t10.n; it10++) { Val a_229 = J.At(t10.a[it10], 0d);
Val l_230 = J.At(t10.a[it10], 1d);
{ _ = J.M(sp_220, N.add, ref S[173], blade_12(l_230, 0.17d, 0.35d, 0.35d), 9227352d, J.A(0d, 0.2d, 0d), J.A(0d, 0d, a_229));
} } }
_ = J.M(sp_220, N.add, ref S[174], egg_8(0.05d, 0.07d, 0.05d, Val.Null, 10d, default(Val)), 6990079d, J.A(0d, 0.27d, 0d));
q_221 = J.M(sp_220, N.mesh, ref S[175], m_217, g_216, J.A(0d, 0.78d, 0d));
return J.O(L3, g_216, J.F2((self27, t_231, go_232) => { _ = J.Set(J.Get(q_221, N.rotation, ref S[177]), N.z, ref S[178], (Lib.Sin((J.N(t_231) * 2.1d)) * 0.16d));
_ = J.Set(J.Get(q_221, N.rotation, ref S[180]), N.x, ref S[181], (Lib.Sin((J.N(t_231) * 1.5d)) * 0.1d));
double k_233 = (Lib.Sin((J.N(t_231) * (J.T(go_232) ? 14d : 2.6d))) * (J.T(go_232) ? 0.05d : 0.02d));
_ = J.M(J.Get(J.At(J.Get(g_216, N.children, ref S[182]), 0d), N.scale, ref S[183]), N.set, ref S[184], (1d - k_233), (1d + k_233), (1d - k_233));
_ = J.Set(J.Get(q_221, N.position, ref S[186]), N.y, ref S[187], (0.78d * (1d + k_233)));
return default(Val);
}));
}), J.F0((self28) => { Val s_236 = default(Val);
Val B_238 = default(Val);
Val q_240 = default(Val);
Val g_234 = (Val)new Three.Group();
Val m_235 = skin_7(J.O(L1, 3d, 1713200d));
s_236 = J.New((Val)Sculpt_13);
double W_237 = 16055295d;
B_238 = mix_14(11065588d, 16777215d);
_ = J.M(s_236, N.add, ref S[188], egg_8(0.27d, 0.29d, 0.26d, default(Val), default(Val), default(Val)), J.F1((_29, v_241) => J.C(B_238, ((J.Yn(v_241, ref S[189]) * 2d) + 0.6d))), J.A(0d, 0.42d, 0d));
_ = J.MN(s_236, N.shag, ref S[190], J.L(J.A(0d, 0.44d, (-0.03d)), J.A(0.27d, 0.29d, 0.26d), 150d, 0.26d, 0.035d, J.F1((_30, u_242) => J.C(B_238, ((J.Yn(u_242, ref S[191]) * 0.5d) + 0.7d))), 0.25d, J.F1((_31, u_243) => (Val)(!(((J.Zn(u_243, ref S[193]) > 0.45d) && (J.Yn(u_243, ref S[195]) > (-0.65d))) && (J.Yn(u_243, ref S[197]) < 0.5d))))));
_ = J.M(s_236, N.add, ref S[198], egg_8(0.19d, 0.17d, 0.06d, default(Val), default(Val), default(Val)), 16773852d, J.A(0d, 0.42d, 0.225d));
_ = J.M(s_236, N.pair, ref S[199], J.F1((_32, e_244) => { _ = eye_17(s_236, (J.N(e_244) * 0.085d), 0.45d, 0.285d, 0.042d, (J.N(e_244) * 0.2d));
_ = J.M(s_236, N.add, ref S[200], egg_8(0.035d, 0.022d, 0.015d, Val.Null, 8d, default(Val)), 16758960d, J.A((J.N(e_244) * 0.135d), 0.385d, 0.268d));
_ = J.M(s_236, N.add, ref S[201], tube_10(J.A(J.A((J.N(e_244) * 0.1d), 0.2d, 0d), J.A((J.N(e_244) * 0.11d), 0.1d, 0.02d), J.A((J.N(e_244) * 0.11d), 0.04d, 0.03d)), J.A(0.028d, 0.024d, 0.03d), 8d, 0d, default(Val)), 14723168d);
_ = J.M(s_236, N.add, ref S[202], egg_8(0.065d, 0.032d, 0.11d, default(Val), default(Val), default(Val)), 14723168d, J.A((J.N(e_244) * 0.11d), 0.035d, 0.07d));
return default(Val);
}));
_ = J.M(s_236, N.add, ref S[203], egg_8(0.03d, 0.022d, 0.03d, Val.Null, 8d, default(Val)), 15769680d, J.A(0d, 0.4d, 0.292d));
_ = J.M(s_236, N.mesh, ref S[204], m_235, g_234);
Val p_239 = J.New((Val)Sculpt_13);
_ = J.M(p_239, N.add, ref S[205], tube_10(J.A(J.A(0d, 0d, 0d), J.A(0.01d, 0.2d, 0d), J.A(0d, 0.34d, 0d)), J.A(0.018d, 0.012d, 0.012d), 6d, 0d, default(Val)), 10139770d);
{ double k_245 = 0d;
for (; (k_245 < 16d); k_245++) { { double a_246 = (k_245 * 2.4d);
double o_247 = (0.45d + ((k_245 % 3d) * 0.32d));
_ = J.M(p_239, N.add, ref S[206], blade_12((Val)(0.26d), 0.05d, 0.3d, 0.35d), W_237, J.A(0d, 0.33d, 0d), J.A((Lib.Cos(a_246) * o_247), a_246, (Lib.Sin(a_246) * o_247)));
} } }
q_240 = J.M(p_239, N.mesh, ref S[207], m_235, g_234, J.A(0d, 0.68d, 0d));
return J.O(L3, g_234, J.F2((self33, t_248, go_249) => { _ = J.Set(J.Get(q_240, N.rotation, ref S[209]), N.z, ref S[210], (Lib.Sin((J.N(t_248) * 1.7d)) * 0.14d));
_ = J.Set(J.Get(q_240, N.rotation, ref S[212]), N.y, ref S[213], (J.N(t_248) * (J.T(go_249) ? 3d : 0.4d)));
return default(Val);
}));
}), J.F0((self34) => { Val g_250 = default(Val);
Val s_252 = default(Val);
Val P_254 = default(Val);
Val wm_255 = default(Val);
Val wings_256 = default(Val);
g_250 = (Val)new Three.Group();
Val m_251 = skin_7(J.O(L1, 3d, 3813400d));
s_252 = J.New((Val)Sculpt_13);
double F_253 = 16773836d;
P_254 = mix_14(16770186d, 16751296d);
_ = J.M(s_252, N.add, ref S[214], egg_8(0.15d, 0.15d, 0.28d, default(Val), default(Val), default(Val)), F_253, J.A(0d, 0.5d, (-0.12d)), J.A(0.5d, 0d, 0d));
_ = J.MN(s_252, N.shag, ref S[215], J.L(J.A(0d, 0.62d, 0.05d), J.A(0.2d, 0.17d, 0.18d), 110d, 0.13d, 0.04d, F_253, 0.6d));
_ = J.M(s_252, N.add, ref S[216], egg_8(0.18d, 0.165d, 0.16d, default(Val), default(Val), default(Val)), F_253, J.A(0d, 0.76d, 0.16d));
_ = J.M(s_252, N.pair, ref S[217], J.F1((_35, e_257) => { _ = eye_17(s_252, (J.N(e_257) * 0.085d), 0.775d, 0.285d, 0.056d, (J.N(e_257) * 0.35d));
_ = J.M(s_252, N.add, ref S[218], tube_10(J.A(J.A((J.N(e_257) * 0.06d), 0.9d, 0.2d), J.A((J.N(e_257) * 0.16d), 1.05d, 0.24d), J.A((J.N(e_257) * 0.28d), 1.1d, 0.2d)), J.A(0.014d, 0.012d, 0.008d), 6d, 0d, default(Val)), 13145194d);
{ double k_258 = 0d;
for (; (k_258 < 6d); k_258++) { { { Arr t16 = (kept11 ??= J.It(J.A((-1d), 1d))); for (int it16 = 0; it16 < t16.n; it16++) { Val u_259 = t16.a[it16];
{ _ = J.M(s_252, N.add, ref S[219], blade_12((Val)((0.1d - (k_258 * 0.008d))), 0.025d, 0.1d, 0.35d), 14725248d, J.A((J.N(e_257) * (0.1d + (k_258 * 0.034d))), (0.965d + (k_258 * 0.024d)), 0.225d), J.A(0d, 0d, (((-J.N(e_257)) * 1d) + (J.N(u_259) * 1.1d))));
} } }
} } }
return default(Val);
}));
_ = J.M(s_252, N.mesh, ref S[220], m_251, g_250);
wm_255 = (Val)new Three.MeshBasicMaterial(J.O(L4, true, Three.DoubleSide, true, 0.94d));
wings_256 = J.M(J.A((-1d), 1d), N.map, ref S[221], J.F1((_36, e_260) => { Val w_261 = J.New((Val)Sculpt_13);
{ Arr t17 = (kept12 ??= J.It(J.A(J.A(0.36d, 0.25d, 0.36d, 0.2d, 0.55d, 0d), J.A(0.25d, 0.2d, 0.27d, (-0.13d), (-0.5d), (-0.03d))))); for (int it17 = 0; it17 < t17.n; it17++) { Val rx_262 = J.At(t17.a[it17], 0d);
Val ry_263 = J.At(t17.a[it17], 1d);
Val x_264 = J.At(t17.a[it17], 2d);
Val y_265 = J.At(t17.a[it17], 3d);
Val a_266 = J.At(t17.a[it17], 4d);
Val z_267 = J.At(t17.a[it17], 5d);
{ _ = J.M(w_261, N.add, ref S[222], egg_8(J.N(rx_262), J.N(ry_263), 0.012d, J.F2((_37, v_268, u_269) => { _ = J.Set(v_268, N.y, ref S[225], (J.Yn(v_268, ref S[223]) * (0.72d + ((J.Xn(u_269, ref S[224]) * J.N(e_260)) * 0.3d))));
_ = J.Set(v_268, N.x, ref S[228], (J.Xn(v_268, ref S[226]) + (Lib.Sin((J.Yn(u_269, ref S[227]) * 9d)) * 0.012d)));
return default(Val);
}), 24d, default(Val)), J.F1((_38, v_270) => J.C(P_254, (((J.N(J.Add((Val)((J.Xn(v_270, ref S[229]) * J.N(e_260))), rx_262)) / (2d * J.N(rx_262))) * 1.1d) - 0.05d))), J.A((J.N(e_260) * J.N(x_264)), y_265, z_267), J.A(0d, 0d, (J.N(e_260) * J.N(a_266))));
{ Arr t18 = (kept13 ??= J.It(J.A(J.A(0.075d, 16776168d, 0.014d), J.A(0.04d, 8018586d, 0.022d)))); for (int it18 = 0; it18 < t18.n; it18++) { Val q_271 = J.At(t18.a[it18], 0d);
Val c_272 = J.At(t18.a[it18], 1d);
Val dz_273 = J.At(t18.a[it18], 2d);
{ { Arr t19 = (kept14 ??= J.It(J.A(1d, (-1d)))); for (int it19 = 0; it19 < t19.n; it19++) { Val f_274 = t19.a[it19];
{ _ = J.M(w_261, N.add, ref S[230], egg_8(J.N(q_271), J.N(q_271), 0.008d, Val.Null, 12d, default(Val)), c_272, J.A((J.N(e_260) * J.N(J.Add(x_264, (Val)(((J.N(rx_262) * 0.35d) * Lib.Cos(J.N(a_266))))))), J.Add(y_265, (Val)(((J.N(rx_262) * 0.35d) * Lib.Sin(J.N(a_266))))), J.Add(z_267, (Val)((J.N(f_274) * J.N(dz_273))))));
} } }
} } }
} } }
return J.M(w_261, N.mesh, ref S[231], wm_255, g_250, J.A((J.N(e_260) * 0.1d), 0.64d, (-0.02d)));
}));
return J.O(L3, g_250, J.F1((self39, t_275) => { double f_276 = default(double);
f_276 = (Lib.Sin((J.N(t_275) * 13d)) * 0.6d);
_ = J.M(wings_256, N.forEach, ref S[232], J.F2((_40, w_277, i_278) => (Val)(J.Set(J.Get(w_277, N.rotation, ref S[234]), N.y, ref S[235], ((J.T(i_278) ? (-1d) : 1d) * (0.35d + (f_276 * 0.8d)))))));
return default(Val);
}));
}), J.F0((self41) => { Val m_280 = default(Val);
Val s_281 = default(Val);
double O_282 = default(double);
double Y_284 = default(double);
Val bel_285 = default(Val);
Val tm_287 = default(Val);
Val hd_288 = default(Val);
Val h_289 = default(Val);
Val ears_290 = default(Val);
Val g_279 = (Val)new Three.Group();
m_280 = skin_7(J.O(L1, 3d, 1051680d));
s_281 = J.New((Val)Sculpt_13);
O_282 = 9404400d;
double K_283 = 15261951d;
Y_284 = 16765562d;
bel_285 = mix_14(K_283, O_282);
_ = J.M(s_281, N.add, ref S[236], egg_8(0.17d, 0.19d, 0.27d, default(Val), default(Val), default(Val)), J.F1((_42, v_291) => J.C(bel_285, ((J.Yn(v_291, ref S[237]) + 0.09d) * 7d))), J.A(0d, 0.32d, (-0.04d)), J.A((-0.35d), 0d, 0d));
_ = J.M(s_281, N.pair, ref S[238], J.F1((_43, e_292) => { _ = J.M(s_281, N.add, ref S[239], egg_8(0.075d, 0.12d, 0.13d, default(Val), default(Val), default(Val)), O_282, J.A((J.N(e_292) * 0.14d), 0.2d, (-0.16d)));
_ = J.M(s_281, N.add, ref S[240], egg_8(0.05d, 0.035d, 0.12d, default(Val), default(Val), default(Val)), Y_284, J.A((J.N(e_292) * 0.14d), 0.04d, (-0.06d)));
_ = J.M(s_281, N.add, ref S[241], tube_10(J.A(J.A((J.N(e_292) * 0.09d), 0.34d, 0.12d), J.A((J.N(e_292) * 0.1d), 0.18d, 0.2d), J.A((J.N(e_292) * 0.09d), 0.05d, 0.2d)), J.A(0.05d, 0.038d, 0.045d), 8d, 0d, default(Val)), J.F1((_44, v_293) => ((J.Yn(v_293, ref S[243]) < 0.1d) ? C_4((Val)(Y_284)) : C_4((Val)(O_282)))));
return default(Val);
}));
_ = J.M(s_281, N.mesh, ref S[244], m_280, g_279);
Val tl_286 = J.New((Val)Sculpt_13);
_ = J.M(tl_286, N.add, ref S[245], tube_10(J.A(J.A(0d, 0d, 0d), J.A(0d, 0.02d, (-0.2d)), J.A(0d, 0.26d, (-0.36d)), J.A(0d, 0.52d, (-0.26d)), J.A(0d, 0.6d, (-0.06d)), J.A(0d, 0.48d, 0.02d)), J.A(0.05d, 0.09d, 0.13d, 0.14d, 0.11d, 0.03d), 12d, 26d, default(Val)), J.F1((_45, v_294) => ((Lib.Sin(((J.Yn(v_294, ref S[248]) * 26d) - (J.Zn(v_294, ref S[249]) * 8d))) > 0.35d) ? C_4((Val)(Y_284)) : C_4((Val)(O_282)))));
tm_287 = J.M(tl_286, N.mesh, ref S[250], m_280, g_279, J.A(0d, 0.28d, (-0.24d)));
hd_288 = J.New((Val)Sculpt_13);
_ = J.M(hd_288, N.add, ref S[251], egg_8(0.2d, 0.17d, 0.19d, J.F1((_46, v_295) => { if ((J.Zn(v_295, ref S[253]) > 0d)) { double k_296 = (1d - (J.Zn(v_295, ref S[254]) * 1.5d));
_ = J.Set(v_295, N.x, ref S[256], (J.Xn(v_295, ref S[255]) * k_296));
_ = J.Set(v_295, N.y, ref S[258], (J.Yn(v_295, ref S[257]) * (k_296 * 1.05d)));
}
return default(Val);
}), default(Val), default(Val)), O_282);
_ = J.M(hd_288, N.add, ref S[259], egg_8(0.085d, 0.06d, 0.07d, default(Val), default(Val), default(Val)), K_283, J.A(0d, (-0.05d), 0.145d));
_ = J.M(hd_288, N.add, ref S[260], egg_8(0.028d, 0.022d, 0.02d, Val.Null, 8d, default(Val)), 3811408d, J.A(0d, (-0.02d), 0.212d));
_ = J.M(hd_288, N.pair, ref S[261], J.F1((_47, e_297) => { _ = eye_17(hd_288, (J.N(e_297) * 0.1d), 0.025d, 0.125d, 0.05d, (J.N(e_297) * 0.6d));
_ = J.M(hd_288, N.add, ref S[262], egg_8(0.03d, 0.018d, 0.012d, Val.Null, 8d, default(Val)), Y_284, J.A((J.N(e_297) * 0.09d), 0.105d, 0.115d), J.A(0d, (J.N(e_297) * 0.6d), (J.N(e_297) * (-0.3d))));
return default(Val);
}));
h_289 = J.M(hd_288, N.mesh, ref S[263], m_280, g_279, J.A(0d, 0.56d, 0.14d));
ears_290 = J.M(J.A((-1d), 1d), N.map, ref S[264], J.F1((_48, e_298) => { Val q_299 = J.New((Val)Sculpt_13);
_ = J.M(q_299, N.add, ref S[265], egg_8(0.095d, 0.24d, 0.035d, J.F2((_49, v_301, u_302) => { _ = J.Set(v_301, N.x, ref S[270], (J.Xn(v_301, ref S[266]) * ((J.Yn(u_302, ref S[268]) > 0d) ? (1d - (J.Yn(u_302, ref S[269]) * 0.45d)) : 1d)));
return default(Val);
}), default(Val), default(Val)), O_282, J.A(0d, 0.2d, 0d));
_ = J.M(q_299, N.add, ref S[271], egg_8(0.06d, 0.18d, 0.03d, J.F2((_50, v_303, u_304) => { _ = J.Set(v_303, N.x, ref S[276], (J.Xn(v_303, ref S[272]) * ((J.Yn(u_304, ref S[274]) > 0d) ? (1d - (J.Yn(u_304, ref S[275]) * 0.45d)) : 1d)));
return default(Val);
}), default(Val), default(Val)), 16758984d, J.A(0d, 0.19d, 0.014d));
Val o_300 = J.M(q_299, N.mesh, ref S[277], m_280, h_289, J.A((J.N(e_298) * 0.1d), 0.11d, (-0.03d)));
_ = J.Set(J.Get(o_300, N.rotation, ref S[279]), N.z, ref S[280], ((-J.N(e_298)) * 0.45d));
return o_300;
}));
return J.O(L3, g_279, J.F2((self51, t_305, go_306) => { double tw_307 = default(double);
_ = J.Set(J.Get(tm_287, N.rotation, ref S[282]), N.z, ref S[283], (Lib.Sin((J.N(t_305) * (J.T(go_306) ? 11d : 2d))) * 0.22d));
tw_307 = (Lib.Max(0d, (Lib.Sin((J.N(t_305) * 2.3d)) - 0.85d)) * 2.4d);
_ = J.M(ears_290, N.forEach, ref S[284], J.F2((_52, q_308, i_309) => { _ = J.Set(J.Get(q_308, N.rotation, ref S[286]), N.x, ref S[287], (J.T(go_306) ? (-0.7d) : ((-tw_307) * (J.T(i_309) ? 1d : 0.2d))));
return default(Val);
}));
_ = J.Set(J.Get(h_289, N.rotation, ref S[289]), N.y, ref S[290], (J.T(go_306) ? 0d : (Lib.Sin((J.N(t_305) * 0.8d)) * 0.4d)));
return default(Val);
}));
}));
BEASTS_24 = J.O(L5, J.F1((self53, g_361) => { double B_362 = default(double);
double D_363 = default(double);
double I_364 = default(double);
Val iron_366 = default(Val);
Val t_369 = default(Val);
Val a_372 = default(Val);
B_362 = 13672528d;
D_363 = 9069104d;
I_364 = 5657696d;
Val brass_365 = skin_7(J.O(L6, 2759174d, 4d));
iron_366 = skin_7(J.O(L7, 4d));
Val rivets_367(Val s_375, double n_376, double R_377, double y_378, double z_379, double c_380) { { double k_381 = 0d;
for (; (k_381 < n_376); k_381++) { { double a_382 = ((k_381 / n_376) * TAU_5);
_ = J.M(s_375, N.add, ref S[291], egg_8(0.07d, 0.07d, 0.05d, Val.Null, 8d, default(Val)), c_380, J.A((Lib.Sin(a_382) * R_377), (y_378 + (Lib.Cos(a_382) * R_377)), z_379));
} } }
return default(Val);
}
Val legs_368 = J.M(J.A((-1d), 1d), N.map, ref S[292], J.F1((_55, e_383) => { Val h_384 = grp_19(g_361, J.A((J.N(e_383) * 0.95d), 3d, 0d));
Val s_385 = J.New((Val)Sculpt_13);
_ = J.M(s_385, N.add, ref S[293], egg_8(0.5d, 0.45d, 0.5d, default(Val), default(Val), default(Val)), I_364, J.A(0d, (-0.1d), 0d));
_ = J.M(s_385, N.add, ref S[294], tube_10(J.A(J.A(0d, (-0.2d), 0d), J.A(0d, (-1.3d), 0.05d)), J.A(0.34d, 0.3d), 14d, 0d, default(Val)), I_364);
_ = J.M(s_385, N.add, ref S[295], egg_8(0.44d, 0.42d, 0.46d, default(Val), default(Val), default(Val)), B_362, J.A(0d, (-1.4d), 0.1d));
_ = J.M(s_385, N.add, ref S[296], lathe_11(J.M(J.A(J.A(0.32d, (-1.6d)), J.A(0.55d, (-2.3d)), J.A(0.68d, (-2.75d)), J.A(0.7d, (-2.95d)), J.A(0.01d, (-2.97d))), N.reverse, ref S[297]), default(Val), 28d), B_362);
_ = J.M(s_385, N.add, ref S[298], egg_8(0.62d, 0.3d, 0.95d, J.F1((_56, v_386) => { _ = J.Set(v_386, N.y, ref S[300], Lib.Max(J.Yn(v_386, ref S[299]), (-0.12d)));
return default(Val);
}), 22d, 2.6d), D_363, J.A(0d, (-2.86d), 0.3d));
_ = J.M(s_385, N.mesh, ref S[301], iron_366, h_384);
return h_384;
}));
t_369 = J.New((Val)Sculpt_13);
_ = J.M(t_369, N.add, ref S[302], egg_8(1.65d, 1.5d, 1.15d, J.F2((_57, v_387, u_388) => { double k_389 = (1d + (J.Yn(u_388, ref S[303]) * 0.12d));
_ = J.Set(v_387, N.x, ref S[305], (J.Xn(v_387, ref S[304]) * k_389));
return default(Val);
}), 40d, 3.4d), B_362, J.A(0d, 4.5d, 0d));
{ Arr t25 = (kept15 ??= J.It(J.A(3.45d, 5.6d))); for (int it25 = 0; it25 < t25.n; it25++) { Val y_390 = t25.a[it25];
{ _ = J.M(t_369, N.add, ref S[306], egg_8(1.68d, 0.12d, 1.2d, Val.Null, 36d, 3d), D_363, J.A(0d, y_390, 0d));
} } }
_ = J.M(t_369, N.add, ref S[307], lathe_11(J.A(J.A(0.6d, 0d), J.A(0.75d, 0.12d), J.A(0.62d, 0.3d), J.A(0.5d, 0.32d)), default(Val), 28d), D_363, J.A(0d, 5.85d, 0d));
_ = J.M(t_369, N.pair, ref S[308], J.F1((_58, e_391) => { _ = J.M(t_369, N.add, ref S[309], egg_8(0.72d, 0.62d, 0.72d, J.F1((_59, v_392) => { _ = J.Set(v_392, N.y, ref S[311], Lib.Max(J.Yn(v_392, ref S[310]), (-0.2d)));
return default(Val);
}), default(Val), default(Val)), B_362, J.A((J.N(e_391) * 1.85d), 5.35d, 0d), J.A(0d, 0d, (J.N(e_391) * (-0.35d))));
_ = J.M(t_369, N.add, ref S[312], tube_10(J.A(J.A((J.N(e_391) * 0.95d), 5.9d, 0.75d), J.A((J.N(e_391) * 1.25d), 4.6d, 1.12d), J.A((J.N(e_391) * 0.95d), 3.35d, 0.95d)), J.A(0.07d, 0.09d, 0.07d), 8d, 0d, default(Val)), D_363);
return default(Val);
}));
_ = J.M(t_369, N.add, ref S[313], lathe_11(J.A(J.A(0.86d, (-0.06d)), J.A(1d, 0.02d), J.A(1d, 0.12d), J.A(0.84d, 0.16d)), default(Val), 28d), D_363, J.A(0d, 4.4d, 1.02d), J.A((Math.PI / 2d), 0d, 0d));
_ = rivets_367(t_369, 10d, 0.93d, 4.4d, 1.2d, 15782026d);
_ = J.M(t_369, N.add, ref S[314], egg_8(0.82d, 0.8d, 0.82d, J.F1((_60, v_393) => { _ = J.Set(v_393, N.y, ref S[316], Lib.Max(J.Yn(v_393, ref S[315]), (-0.45d)));
return default(Val);
}), default(Val), default(Val)), B_362, J.A(0d, 6.62d, 0.05d));
_ = J.M(t_369, N.add, ref S[317], egg_8(0.88d, 0.12d, 0.9d, default(Val), default(Val), default(Val)), D_363, J.A(0d, 6.25d, 0.05d));
_ = J.M(t_369, N.add, ref S[318], blade_12((Val)(1.5d), 0.5d, 0d, 0.3d), 12077114d, J.A(0d, 7.05d, 0.75d), J.A((-1.45d), 0d, 0d), J.A(0.4d, 1d, 1d));
_ = J.M(t_369, N.add, ref S[319], egg_8(0.09d, 0.42d, 0.85d, default(Val), default(Val), default(Val)), 12077114d, J.A(0d, 7.3d, (-0.05d)));
_ = J.M(t_369, N.add, ref S[320], lathe_11(J.A(J.A(0.36d, (-0.06d)), J.A(0.46d, 0.02d), J.A(0.44d, 0.14d), J.A(0.32d, 0.14d)), default(Val), 28d), D_363, J.A(0d, 6.62d, 0.78d), J.A((Math.PI / 2d), 0d, 0d));
{ double k_394 = (-2d);
for (; (k_394 <= 2d); k_394++) { { _ = J.M(t_369, N.add, ref S[321], egg_8(0.05d, 0.16d, 0.05d, Val.Null, 8d, default(Val)), D_363, J.A((k_394 * 0.14d), 6.08d, (0.86d - (Math.Abs(k_394) * 0.04d))));
} } }
Val torso_370 = J.M(t_369, N.mesh, ref S[322], brass_365, g_361);
Val eye_371 = glowEye_20(g_361, g_361, egg_8(0.3d, 0.3d, 0.16d, default(Val), default(Val), default(Val)), 10152191d, J.A(0d, 6.62d, 0.86d), 0d);
a_372 = J.New((Val)Sculpt_13);
_ = J.M(a_372, N.pair, ref S[323], J.F1((_61, e_395) => { _ = J.M(a_372, N.add, ref S[324], tube_10(J.A(J.A((J.N(e_395) * 1.95d), 5.2d, 0d), J.A((J.N(e_395) * 2.2d), 4.3d, 0d), J.A((J.N(e_395) * 2.1d), 3.5d, 0.3d)), J.A(0.3d, 0.26d, 0.28d), 12d, 0d, default(Val)), I_364);
_ = J.M(a_372, N.add, ref S[325], egg_8(0.36d, 0.34d, 0.36d, default(Val), default(Val), default(Val)), B_362, J.A((J.N(e_395) * 2.2d), 4.25d, 0d));
_ = J.M(a_372, N.add, ref S[326], lathe_11(J.A(J.A(0.36d, (-0.5d)), J.A(0.46d, 0d), J.A(0.34d, 0.5d)), default(Val), 28d), B_362, J.A((J.N(e_395) * 2.12d), 3.4d, 0.28d), J.A((-0.3d), 0d, 0d));
_ = J.M(a_372, N.add, ref S[327], egg_8(0.44d, 0.42d, 0.46d, Val.Null, 20d, 2.8d), D_363, J.A((J.N(e_395) * 2.08d), 2.72d, 0.5d));
{ double k_396 = 0d;
for (; (k_396 < 3d); k_396++) { { _ = J.M(a_372, N.add, ref S[328], egg_8(0.12d, 0.26d, 0.16d, default(Val), default(Val), default(Val)), D_363, J.A(((J.N(e_395) * 2.08d) + ((k_396 - 1d) * 0.26d)), 2.4d, 0.66d));
} } }
return default(Val);
}));
_ = J.M(a_372, N.add, ref S[329], egg_8(1d, 0.45d, 0.8d, default(Val), default(Val), default(Val)), I_364, J.A(0d, 3d, 0d));
_ = J.M(a_372, N.mesh, ref S[330], iron_366, g_361);
Val d_373 = J.New((Val)Sculpt_13);
_ = J.M(d_373, N.add, ref S[331], egg_8(0.84d, 0.84d, 0.14d, default(Val), default(Val), default(Val)), I_364, J.A(0d, 0d, 0d));
{ Arr t26 = (kept16 ??= J.It(J.A((-0.35d), 0d, 0.35d))); for (int it26 = 0; it26 < t26.n; it26++) { Val q_397 = t26.a[it26];
{ _ = J.M(d_373, N.add, ref S[332], egg_8((0.55d - (Math.Abs(J.N(q_397)) * 0.4d)), 0.06d, 0.07d, Val.Null, 12d, default(Val)), 3025974d, J.A(0d, q_397, 0.14d));
} } }
_ = rivets_367(d_373, 8d, 0.66d, 0d, 0.09d, 9078932d);
Val door_374 = J.M(d_373, N.mesh, ref S[333], iron_366, g_361, J.A(0d, 4.4d, 1.12d));
return J.O(L8, legs_368, torso_370, eye_371, door_374, brass_365);
}), J.F2((self62, g_398, mat_399) => { Val s_400 = default(Val);
Val D_401 = default(Val);
s_400 = J.New((Val)Sculpt_13);
D_401 = mix_14(9079472d, 16777215d);
_ = J.M(s_400, N.add, ref S[334], lathe_11(J.A(J.A(0.25d, (-0.6d)), J.A(0.75d, 0.4d), J.A(1.05d, 1.6d), J.A(1.15d, 2.8d), J.A(1.35d, 3.9d), J.A(1.2d, 4.5d), J.A(0.6d, 4.95d), J.A(0.3d, 5d)), J.F3((_63, v_405, a_406, k_407) => { double f_408 = (1d - J.N(k_407));
_ = J.M(v_405, N.multiplyScalar, ref S[335], 1d);
double w_409 = ((1d + ((f_408 * 0.24d) * Lib.Sin((J.N(a_406) * 7d)))) + ((f_408 * 0.1d) * Lib.Sin(((J.N(a_406) * 13d) + 1d))));
_ = J.Set(v_405, N.x, ref S[337], (J.Xn(v_405, ref S[336]) * w_409));
_ = J.Set(v_405, N.z, ref S[339], (J.Zn(v_405, ref S[338]) * (w_409 * 0.9d)));
_ = J.Set(v_405, N.z, ref S[341], (J.Zn(v_405, ref S[340]) - ((f_408 * f_408) * 0.8d)));
_ = J.Set(v_405, N.y, ref S[343], (J.Yn(v_405, ref S[342]) + (Math.Pow(f_408, 3d) * ((Lib.Sin((J.N(a_406) * 5d)) * 0.8d) + (Lib.Sin(((J.N(a_406) * 9d) + 2d)) * 0.45d)))));
return default(Val);
}), 56d), J.F1((_64, v_410) => J.C(D_401, (J.Yn(v_410, ref S[344]) / 5d))));
_ = J.M(s_400, N.pair, ref S[345], J.F1((_65, e_411) => { _ = J.M(s_400, N.add, ref S[346], tube_10(J.A(J.A((J.N(e_411) * 0.95d), 4.25d, 0d), J.A((J.N(e_411) * 1.75d), 3.5d, 0.4d), J.A((J.N(e_411) * 2d), 2.7d, 1.2d)), J.A(0.36d, 0.42d, 0.62d), 14d, 0d, default(Val)), J.F1((_66, v_412) => J.C(D_401, (J.Yn(v_412, ref S[347]) / 5d))));
{ double k_413 = 0d;
for (; (k_413 < 4d); k_413++) { { _ = J.M(s_400, N.add, ref S[348], tube_10(J.A(J.A(0d, 0d, 0d), J.A((J.N(e_411) * 0.05d), (-0.3d), 0.3d), J.A(0d, (-0.75d), 0.42d)), J.A(0.075d, 0.06d, 0.01d), 7d, 0d, default(Val)), 14673151d, J.A(((J.N(e_411) * 2d) + ((k_413 - 1.5d) * 0.2d)), 2.75d, 1.35d));
} } }
{ double k_414 = 0d;
for (; (k_414 < 5d); k_414++) { { _ = J.M(s_400, N.add, ref S[349], blade_12((Val)((1.1d - ((k_414 % 2d) * 0.4d))), 0.34d, 0.25d, 0.35d), 11053260d, J.A((J.N(e_411) * (1.8d + ((k_414 % 3d) * 0.14d))), 2.75d, (0.75d + (k_414 * 0.1d))), J.A(Math.PI, k_414, 0d));
} } }
return default(Val);
}));
Val body_402 = J.M(s_400, N.mesh, ref S[350], mat_399, g_398);
Val h_403 = J.New((Val)Sculpt_13);
_ = J.M(h_403, N.add, ref S[351], egg_8(0.98d, 1.05d, 1d, J.F2((_67, v_415, u_416) => { if ((J.Zn(u_416, ref S[353]) > 0.25d)) { double k_417 = Lib.Hypot(J.Xn(u_416, ref S[354]), ((J.Yn(u_416, ref S[355]) * 0.85d) + 0.12d));
if ((k_417 < 0.72d)) { _ = J.Set(v_415, N.z, ref S[357], (J.Zn(v_415, ref S[356]) - ((0.72d - k_417) * 1.5d)));
}
}
if ((J.Yn(u_416, ref S[359]) > 0.4d)) { _ = J.Set(v_415, N.z, ref S[362], (J.Zn(v_415, ref S[360]) - ((J.Yn(u_416, ref S[361]) - 0.4d) * 1.5d)));
_ = J.Set(v_415, N.y, ref S[365], (J.Yn(v_415, ref S[363]) + ((J.Yn(u_416, ref S[364]) - 0.4d) * 0.45d)));
}
return default(Val);
}), 40d, default(Val)), J.F1((_68, v_418) => ((((J.Zn(v_418, ref S[367]) > 0d) && (J.Zn(v_418, ref S[369]) < 0.62d)) && (Lib.Hypot(J.Xn(v_418, ref S[372]), ((J.Yn(v_418, ref S[373]) * 0.85d) + 0.12d)) < 0.68d)) ? C_4((Val)(2368572d)) : C_4((Val)(15790335d)))));
Val headM_404 = J.M(h_403, N.mesh, ref S[374], mat_399, g_398, J.A(0d, 5.35d, 0.1d));
_ = J.Set(body_402, N.castShadow, ref S[376], J.Set(headM_404, N.castShadow, ref S[375], false));
return J.O(L9, body_402, headM_404, J.M(J.A((-1d), 1d), N.map, ref S[377], J.F1((_69, e_419) => glowEye_20(g_398, g_398, lidded_21(0.19d, e_419, 0.35d, 0.5d), 14214399d, J.A((J.N(e_419) * 0.3d), 5.33d, 0.72d), 0d))));
}), J.F2((self70, b_420, hide_421) => { Val h_427 = default(Val);
Val s_422 = J.New((Val)Sculpt_13);
Val back_423 = mix_14(16045728d, 16777215d);
double A_424 = 15255690d;
Val pts_425 = J.A(J.A(0d, (-2d), 0d), J.A(0d, 0.4d, (-0.2d)), J.A(0d, 2.4d, (-1d)), J.A(0d, 4.4d, (-1.6d)), J.A(0d, 6.1d, (-1.3d)), J.A(0d, 6.75d, (-0.2d)));
_ = J.M(s_422, N.add, ref S[378], tube_10(pts_425, J.A(1.5d, 1.45d, 1.3d, 1.15d, 1d, 0.95d), 26d, 90d, J.F1((_71, t_428) => (Val)((1d + (0.07d * Math.Pow(Math.Abs(Lib.Sin((J.N(t_428) * 34d))), 0.5d)))))), J.F1((_72, v_429) => ((J.Zn(v_429, ref S[383]) > (((-0.75d) - (Lib.Max(0d, (J.Yn(v_429, ref S[384]) - 5d)) * (-0.9d))) + ((J.Yn(v_429, ref S[386]) < 1d) ? 1.2d : 0d))) ? C_4((Val)(16773328d)) : C_4((Val)(13146722d)))));
{ double k_430 = 0d;
for (; (k_430 < 9d); k_430++) { { double t_431 = (0.12d + (k_430 * 0.095d));
Val c_432 = J.M((Val)new Three.CatmullRomCurve3(J.M(pts_425, N.map, ref S[387], J.F1((_73, q_433) => J.CSN(V_3_v, default(Val), J.A0().AddAll(q_433))))), N.getPoint, ref S[388], t_431);
_ = J.M(s_422, N.add, ref S[389], egg_8((0.75d - (k_430 * 0.045d)), 0.34d, 0.6d, J.F2((_74, v_434, u_435) => { if ((J.Zn(u_435, ref S[391]) < 0d)) { _ = J.Set(v_434, N.y, ref S[395], (J.Yn(v_434, ref S[392]) + ((J.Zn(u_435, ref S[393]) * J.Zn(u_435, ref S[394])) * 0.35d)));
}
return default(Val);
}), default(Val), default(Val)), 9067060d, J.A(J.X(c_432, ref S[396]), (J.Yn(c_432, ref S[397]) + 0.1d), ((J.Zn(c_432, ref S[398]) - 1.12d) + (k_430 * 0.045d))), J.A(0.5d, 0d, 0d));
} } }
_ = J.M(s_422, N.mesh, ref S[399], hide_421, b_420);
Val head_426 = grp_19(b_420, J.A(0d, 6.75d, (-0.1d)));
h_427 = J.New((Val)Sculpt_13);
_ = J.M(h_427, N.add, ref S[400], egg_8(1.05d, 0.95d, 0.9d, default(Val), default(Val), default(Val)), 12092750d, J.A(0d, 0d, 0.15d));
{ double k_436 = 0d;
for (; (k_436 < 4d); k_436++) { { double a_437 = ((Math.PI / 4d) + ((k_436 * Math.PI) / 2d));
double sx_438 = Lib.Sin(a_437);
double cy_439 = Lib.Cos(a_437);
Val pt_440 = J.New((Val)Sculpt_13);
_ = J.M(pt_440, N.add, ref S[401], egg_8(0.5d, 0.17d, 0.85d, J.F2((_75, v_442, u_443) => { _ = J.Set(v_442, N.x, ref S[404], (J.Xn(v_442, ref S[402]) * (1d - (Lib.Max(0d, J.Zn(u_443, ref S[403])) * 0.55d))));
_ = J.Set(v_442, N.y, ref S[410], (J.Yn(v_442, ref S[405]) + ((J.Zn(u_443, ref S[406]) * J.Zn(u_443, ref S[407])) * ((J.Zn(u_443, ref S[409]) > 0d) ? (-0.18d) : 0d))));
return default(Val);
}), default(Val), default(Val)), J.F1((_76, v_444) => ((J.Yn(v_444, ref S[412]) < (-0.02d)) ? C_4((Val)(13656154d)) : C_4((Val)(13144666d)))), J.A(0d, 0.52d, 1.15d), J.A((-0.42d), 0d, 0d));
{ double j_445 = 0d;
for (; (j_445 < 4d); j_445++) { { { Arr t27 = (kept17 ??= J.It(J.A((-1d), 1d))); for (int it27 = 0; it27 < t27.n; it27++) { Val e_446 = t27.a[it27];
{ _ = J.M(pt_440, N.add, ref S[413], tube_10(J.A(J.A(0d, 0d, 0d), J.A(0d, (-0.2d), 0.02d)), J.A(0.07d, 0.01d), 6d, 0d, default(Val)), 16774364d, J.A((J.N(e_446) * (0.36d - (j_445 * 0.07d))), (0.42d + (j_445 * 0.09d)), (0.85d + (j_445 * 0.28d))));
} } }
} } }
_ = J.M(h_427, N.put, ref S[414], J.M(pt_440, N.geo, ref S[415]), 16777215d, J.M((Val)new Three.Matrix4(), N.makeRotationZ, ref S[416], (-a_437)));
double n_441 = J.Len(J.Get(pt_440, N.col, ref S[417]));
{ double i_447 = 0d;
for (; (i_447 < n_441); i_447++) { { _ = J.SetK(J.Get(h_427, N.col, ref S[421]), ((J.Len(J.Get(h_427, N.col, ref S[419])) - n_441) + i_447), J.At(J.Get(pt_440, N.col, ref S[420]), i_447));
} } }
} } }
_ = J.M(h_427, N.add, ref S[422], egg_8(0.55d, 0.55d, 0.2d, default(Val), default(Val), default(Val)), 4856348d, J.A(0d, 0d, 0.92d));
_ = J.M(h_427, N.pair, ref S[423], J.F1((_77, e_448) => { { double k_449 = 0d;
for (; (k_449 < 2d); k_449++) { { _ = J.M(h_427, N.add, ref S[424], tube_10(J.A(J.A((J.N(e_448) * 0.6d), (0.6d - (k_449 * 0.25d)), (-0.2d)), J.A((J.N(e_448) * 1.05d), (1.05d - (k_449 * 0.4d)), (-0.7d)), J.A((J.N(e_448) * 1.2d), (1.2d - (k_449 * 0.6d)), (-1.4d))), J.A(0.16d, 0.1d, 0.01d), 8d, 0d, default(Val)), 8014380d);
} } }
return default(Val);
}));
_ = J.M(h_427, N.mesh, ref S[425], hide_421, head_426);
{ Arr t29 = (kept18 ??= J.It(J.A((-1d), 1d))); for (int it29 = 0; it29 < t29.n; it29++) { Val e_450 = t29.a[it29];
{ _ = glowEye_20(b_420, head_426, lidded_21(0.2d, e_450, 0.35d, 0.4d), 16742954d, J.A((J.N(e_450) * 0.72d), 0.62d, 0.72d), (J.N(e_450) * 0.7d));
} } }
return J.O(L10, head_426);
}), J.F2((self78, g_451, body_452) => { Val s_453 = default(Val);
double N_454 = default(double);
double D_455 = default(double);
double P_456 = default(double);
Val belly_457 = default(Val);
s_453 = J.New((Val)Sculpt_13);
N_454 = 9084624d;
D_455 = 5925530d;
P_456 = 16777215d;
belly_457 = mix_14(P_456, N_454);
Val pale_458 = body_452;
_ = J.M(s_453, N.add, ref S[426], egg_8(0.85d, 0.82d, 1.6d, J.F2((_79, v_460, u_461) => { if ((J.Zn(u_461, ref S[428]) < 0d)) { _ = J.Set(v_460, N.x, ref S[431], (J.Xn(v_460, ref S[429]) * (1d + (J.Zn(u_461, ref S[430]) * 0.4d))));
_ = J.Set(v_460, N.y, ref S[434], (J.Yn(v_460, ref S[432]) * (1d + (J.Zn(u_461, ref S[433]) * 0.35d))));
}
return default(Val);
}), default(Val), default(Val)), J.F1((_80, v_462) => J.C(belly_457, ((J.Yn(v_462, ref S[435]) * 1.6d) + 1d))));
_ = J.MN(s_453, N.shag, ref S[436], J.L(J.A(0d, 0.02d, 0.1d), J.A(0.86d, 0.8d, 1.45d), 190d, 0.42d, 0.14d, J.F1((_81, u_463) => J.C(belly_457, ((J.Yn(u_463, ref S[437]) * 1.4d) + 1d))), 0.8d));
_ = J.M(s_453, N.add, ref S[438], tube_10(J.A(J.A(0d, 0.2d, 1d), J.A(0d, 0.55d, 1.5d), J.A(0d, 0.75d, 1.85d)), J.A(0.6d, 0.55d, 0.5d), 16d, 0d, default(Val)), N_454);
_ = J.M(s_453, N.add, ref S[439], egg_8(0.54d, 0.5d, 0.56d, default(Val), default(Val), default(Val)), N_454, J.A(0d, 0.8d, 1.85d));
_ = J.M(s_453, N.add, ref S[440], egg_8(0.4d, 0.3d, 0.3d, default(Val), default(Val), default(Val)), P_456, J.A(0d, 0.62d, 2.08d));
_ = J.M(s_453, N.add, ref S[441], tube_10(J.A(J.A(0d, 0.72d, 2.25d), J.A(0d, 0.72d, 2.62d), J.A(0d, 0.42d, 2.84d)), J.A(0.21d, 0.17d, 0.015d), 12d, 0d, default(Val)), 15775804d);
_ = J.M(s_453, N.pair, ref S[442], J.F1((_82, e_464) => { _ = J.M(s_453, N.add, ref S[443], egg_8(0.12d, 0.05d, 0.3d, default(Val), default(Val), default(Val)), D_455, J.A((J.N(e_464) * 0.3d), 1.02d, 2.12d), J.A(0.35d, (J.N(e_464) * 0.35d), (J.N(e_464) * (-0.35d))));
{ double k_465 = 0d;
for (; (k_465 < 3d); k_465++) { { _ = J.M(s_453, N.add, ref S[444], blade_12((Val)((0.95d - (k_465 * 0.15d))), 0.2d, (-0.25d), 0.35d), (J.T(k_465) ? N_454 : 16769162d), J.A((J.N(e_464) * (0.12d + (k_465 * 0.1d))), 1.15d, (1.75d - (k_465 * 0.1d))), J.A(((-1.15d) - (k_465 * 0.18d)), 0d, ((-J.N(e_464)) * 0.3d)));
} } }
_ = J.M(s_453, N.add, ref S[445], tube_10(J.A(J.A((J.N(e_464) * 0.35d), (-0.6d), 0.1d), J.A((J.N(e_464) * 0.38d), (-0.95d), 0.15d)), J.A(0.2d, 0.1d), 10d, 0d, default(Val)), D_455);
{ double k_466 = (-1d);
for (; (k_466 <= 1d); k_466++) { { _ = J.M(s_453, N.add, ref S[446], tube_10(J.A(J.A((J.N(e_464) * 0.38d), (-0.95d), 0.15d), J.A(((J.N(e_464) * 0.38d) + (k_466 * 0.14d)), (-1.05d), 0.42d), J.A(((J.N(e_464) * 0.38d) + (k_466 * 0.17d)), (-1.22d), 0.5d)), J.A(0.07d, 0.06d, 0.01d), 7d, 0d, default(Val)), 14723136d);
} } }
return default(Val);
}));
{ double k_467 = (-3d);
for (; (k_467 <= 3d); k_467++) { { _ = J.M(s_453, N.add, ref S[447], blade_12((Val)((1.7d - (Math.Abs(k_467) * 0.12d))), 0.42d, 0.06d, 0.35d), J.F1((_83, v_468) => ((J.Yn(v_468, ref S[449]) > 1.15d) ? C_4((Val)(P_456)) : C_4((Val)(D_455)))), J.A((k_467 * 0.1d), (0.1d + (Math.Abs(k_467) * (-0.02d))), (-1.2d)), J.A((((-Math.PI) / 2d) - 0.08d), 0d, (k_467 * 0.17d)));
} } }
_ = J.M(s_453, N.mesh, ref S[450], body_452, g_451);
Val wings_459 = J.M(J.A((-1d), 1d), N.map, ref S[451], J.F1((_84, e_469) => { Val w_470 = grp_19(g_451, J.A((J.N(e_469) * 0.7d), 0.3d, 0.2d));
Val q_471 = J.New((Val)Sculpt_13);
_ = J.Set(w_470, N.sd, ref S[452], e_469);
_ = J.M(q_471, N.add, ref S[453], tube_10(J.A(J.A(0d, 0d, 0.2d), J.A((J.N(e_469) * 1.3d), 0.12d, 0.5d), J.A((J.N(e_469) * 2.7d), 0.08d, 0.25d)), J.A(0.34d, 0.24d, 0.13d), 12d, 0d, default(Val)), N_454);
{ double k_472 = 0d;
for (; (k_472 < 13d); k_472++) { { double L_476 = default(double);
double t_473 = (k_472 / 12d);
double x_474 = (0.15d + (t_473 * 2.7d));
double a_475 = (0.1d + ((t_473 * t_473) * 1.25d));
L_476 = ((1.5d + (t_473 * 0.95d)) - ((t_473 > 0.9d) ? 0.25d : 0d));
_ = J.M(q_471, N.add, ref S[454], blade_12((Val)(L_476), 0.46d, 0.05d, 0.35d), J.F1((_85, v_477) => ((J.Yn(v_477, ref S[456]) > (L_476 * 0.72d)) ? C_4((Val)(P_456)) : C_4((Val)(D_455)))), J.A((J.N(e_469) * x_474), (0.02d + ((k_472 % 2d) * 0.02d)), (0.35d - (t_473 * 0.15d))), J.A(((-Math.PI) / 2d), 0d, ((-J.N(e_469)) * a_475)));
if ((k_472 < 11d)) { _ = J.M(q_471, N.add, ref S[457], blade_12((Val)((L_476 * 0.52d)), 0.42d, 0.1d, 0.35d), N_454, J.A((J.N(e_469) * x_474), 0.12d, (0.42d - (t_473 * 0.12d))), J.A((((-Math.PI) / 2d) + 0.06d), 0d, (((-J.N(e_469)) * a_475) * 0.9d)));
}
if ((k_472 < 10d)) { _ = J.M(q_471, N.add, ref S[458], blade_12((Val)((L_476 * 0.28d)), 0.36d, 0.12d, 0.35d), 12110058d, J.A((J.N(e_469) * x_474), 0.2d, (0.46d - (t_473 * 0.1d))), J.A((((-Math.PI) / 2d) + 0.1d), 0d, (((-J.N(e_469)) * a_475) * 0.8d)));
}
} } }
_ = J.M(q_471, N.mesh, ref S[459], body_452, w_470);
return w_470;
}));
{ Arr t30 = (kept19 ??= J.It(J.A((-1d), 1d))); for (int it30 = 0; it30 < t30.n; it30++) { Val e_478 = t30.a[it30];
{ _ = glowEye_20(g_451, g_451, lidded_21(0.13d, e_478, 0.3d, 0.5d), 14217471d, J.A((J.N(e_478) * 0.36d), 0.92d, 2.2d), (J.N(e_478) * 0.7d));
} } }
return J.O(L11, wings_459);
}), J.F3((self86, par_479, mat_480, k_481) => { Val s_483 = default(Val);
Val P_484 = default(Val);
double G_485 = default(double);
Val wide_486 = default(Val);
Val tall_487 = default(Val);
Val g_482 = grp_19(par_479, default(Val));
s_483 = J.New((Val)Sculpt_13);
P_484 = mix_14(12111044d, 16777215d);
G_485 = 14200928d;
wide_486 = J.GetK(J.A(1d, 0.84d, 1.14d), k_481);
tall_487 = J.GetK(J.A(1.08d, 1.3d, 0.95d), k_481);
_ = J.M(s_483, N.add, ref S[460], egg_8((0.82d * J.N(wide_486)), (1d * J.N(tall_487)), 0.55d, J.F2((_87, v_490, u_491) => { if ((J.Zn(u_491, ref S[462]) < (-0.1d))) { _ = J.Set(v_490, N.z, ref S[463], (-0.05d));
}
if ((J.Yn(u_491, ref S[465]) < 0d)) { _ = J.Set(v_490, N.x, ref S[468], (J.Xn(v_490, ref S[466]) * (1d + (J.Yn(u_491, ref S[467]) * 0.28d))));
}
double n_492 = (Math.Exp((-Math.Pow((J.Xn(u_491, ref S[469]) * 6d), 2d))) * Math.Exp((-Math.Pow(((J.Yn(u_491, ref S[470]) - 0.05d) * 3.2d), 2d))));
_ = J.Set(v_490, N.z, ref S[473], (J.Zn(v_490, ref S[471]) + ((Lib.Max(0d, J.Zn(u_491, ref S[472])) * n_492) * 0.24d)));
{ Arr t31 = (kept20 ??= J.It(J.A((-1d), 1d))); for (int it31 = 0; it31 < t31.n; it31++) { Val e_493 = t31.a[it31];
{ double d_494 = Lib.Hypot(((J.Xn(u_491, ref S[474]) - (J.N(e_493) * 0.4d)) * 3.6d), ((J.Yn(u_491, ref S[475]) - 0.2d) * 5d));
if (((d_494 < 1d) && (J.Zn(u_491, ref S[477]) > 0d))) { _ = J.Set(v_490, N.z, ref S[479], (J.Zn(v_490, ref S[478]) - ((1d - d_494) * 0.22d)));
}
} } }
return default(Val);
}), 40d, default(Val)), J.F1((_88, v_495) => J.C(P_484, ((J.Yn(v_495, ref S[480]) * 0.5d) + 0.7d))));
_ = J.M(s_483, N.pair, ref S[481], J.F1((_89, e_496) => { _ = J.M(s_483, N.add, ref S[482], egg_8(0.2d, (0.1d + (J.Eq(k_481, (Val)(1d)) ? 0.05d : 0d)), 0.07d, J.F1((_90, v_497) => { _ = J.Set(v_497, N.y, ref S[486], (J.Yn(v_497, ref S[483]) + ((J.Xn(v_497, ref S[484]) * J.Xn(v_497, ref S[485])) * (-2.2d))));
return default(Val);
}), default(Val), default(Val)), 792084d, J.A(((J.N(e_496) * 0.33d) * J.N(wide_486)), (0.2d * J.N(tall_487)), 0.46d), J.A(0d, (J.N(e_496) * 0.3d), 0d));
_ = J.M(s_483, N.add, ref S[487], tube_10(J.A(J.A((J.N(e_496) * 0.12d), (0.42d * J.N(tall_487)), 0.52d), J.A(((J.N(e_496) * 0.36d) * J.N(wide_486)), (0.52d * J.N(tall_487)), 0.46d), J.A(((J.N(e_496) * 0.6d) * J.N(wide_486)), (0.36d * J.N(tall_487)), 0.3d)), J.A(0.035d, 0.06d, 0.02d), 8d, 0d, default(Val)), G_485);
_ = J.M(s_483, N.add, ref S[488], tube_10(J.A(J.A(((J.N(e_496) * 0.34d) * J.N(wide_486)), 0.02d, 0.48d), J.A(((J.N(e_496) * 0.33d) * J.N(wide_486)), (-0.28d), 0.46d)), J.A(0.045d, 0.012d), 7d, 0d, default(Val)), G_485);
return default(Val);
}));
Val mw_488 = J.GetK(J.A(0.2d, 0.14d, 0.27d), k_481);
Val mh_489 = J.GetK(J.A(0.22d, 0.3d, 0.15d), k_481);
_ = J.M(s_483, N.add, ref S[489], egg_8(J.N(J.Add(mw_488, (Val)(0.06d))), J.N(J.Add(mh_489, (Val)(0.06d))), 0.08d, default(Val), default(Val), default(Val)), G_485, J.A(0d, ((-0.46d) * J.N(tall_487)), 0.41d));
_ = J.M(s_483, N.add, ref S[490], egg_8(J.N(mw_488), J.N(mh_489), 0.1d, default(Val), default(Val), default(Val)), 792084d, J.A(0d, ((-0.46d) * J.N(tall_487)), 0.42d));
_ = J.M(s_483, N.add, ref S[491], egg_8(0.1d, 0.13d, 0.06d, default(Val), default(Val), default(Val)), G_485, J.A(0d, (0.66d * J.N(tall_487)), 0.42d));
_ = J.M(s_483, N.add, ref S[492], egg_8(0.055d, 0.075d, 0.05d, default(Val), default(Val), default(Val)), 10154200d, J.A(0d, (0.66d * J.N(tall_487)), 0.46d));
_ = J.M(s_483, N.add, ref S[493], tube_10(J.M((Val)J.A0().AddAll(Lib.Array(13d)), N.map, ref S[494], J.F2((_91, __498, i_499) => { double a_500 = ((-2.1d) + ((J.N(i_499) / 12d) * 4.2d));
return J.A(((Lib.Sin(a_500) * 0.86d) * J.N(wide_486)), ((Lib.Cos(a_500) * 1.02d) * J.N(tall_487)), 0d);
})), J.A(0.05d, 0.1d, 0.12d, 0.1d, 0.05d), 10d, 40d, default(Val)), G_485);
{ double i_501 = 0d;
for (; (i_501 < 9d); i_501++) { { double a_502 = ((-1.5d) + (i_501 * 0.375d));
_ = J.M(s_483, N.add, ref S[495], blade_12((Val)((0.55d + ((i_501 == 4d) ? 0.35d : ((i_501 % 2d) * 0.16d)))), 0.24d, (-0.25d), 0.35d), (J.T((i_501 % 2d)) ? 8046776d : 15267054d), J.A(((Lib.Sin(a_502) * 0.82d) * J.N(wide_486)), ((Lib.Cos(a_502) * 0.98d) * J.N(tall_487)), (-0.06d)), J.A(0d, 0d, (-a_502)));
} } }
{ double i_503 = 0d;
for (; (i_503 < 9d); i_503++) { { double x_504 = (((i_503 - 4d) * 0.17d) * J.N(wide_486));
_ = J.M(s_483, N.add, ref S[496], blade_12((Val)(((1.9d - (Math.Abs((i_503 - 4d)) * 0.13d)) + ((i_503 % 2d) * 0.3d))), 0.3d, (-0.35d), 0.35d), (J.T((i_503 % 2d)) ? 9097408d : 13625568d), J.A(x_504, (-0.3d), ((-0.12d) - ((i_503 % 2d) * 0.06d))), J.A(Math.PI, 0d, (x_504 * 0.25d)));
} } }
_ = J.M(s_483, N.mesh, ref S[497], mat_480, g_482);
return g_482;
}), J.F3((self92, g_505, stalkM_506, capM_507) => { Val s_508 = default(Val);
Val T_509 = default(Val);
double D_510 = default(double);
Val R_513 = default(Val);
s_508 = J.New((Val)Sculpt_13);
T_509 = mix_14(14206112d, 16774368d);
D_510 = 11045480d;
_ = J.M(s_508, N.add, ref S[498], lathe_11(J.A(J.A(0.9d, 0.02d), J.A(1.5d, 0.05d), J.A(1.55d, 0.4d), J.A(1.2d, 1.1d), J.A(1.02d, 2d), J.A(1.08d, 2.8d), J.A(1.05d, 3.3d), J.A(0.7d, 3.85d), J.A(0.02d, 4d)), J.F3((_93, v_515, a_516, k_517) => { double w_518 = (1d + ((0.03d * Lib.Sin((J.N(a_516) * 9d))) * (1d - J.N(k_517))));
_ = J.Set(v_515, N.x, ref S[500], (J.Xn(v_515, ref S[499]) * w_518));
_ = J.Set(v_515, N.z, ref S[502], (J.Zn(v_515, ref S[501]) * w_518));
return default(Val);
}), 36d), J.F1((_94, v_519) => J.C(T_509, (J.Yn(v_519, ref S[503]) / 3d))));
_ = J.M(s_508, N.add, ref S[504], lathe_11(J.A(J.A(1d, 0.25d), J.A(1.35d, 0.08d), J.A(1.62d, (-0.28d)), J.A(1.5d, (-0.22d)), J.A(1.05d, 0.1d)), J.F2((_95, v_520, a_521) => { _ = J.Set(v_520, N.y, ref S[508], (J.Yn(v_520, ref S[505]) + ((Lib.Sin((J.N(a_521) * 11d)) * 0.09d) * (Lib.Hypot(J.Xn(v_520, ref S[506]), J.Zn(v_520, ref S[507])) - 1d))));
return default(Val);
}), 60d), 16771272d, J.A(0d, 1.55d, 0d));
_ = J.M(s_508, N.pair, ref S[509], J.F1((_96, e_522) => { _ = J.M(s_508, N.add, ref S[510], tube_10(J.A(J.A((J.N(e_522) * 0.85d), 1.75d, 0.25d), J.A((J.N(e_522) * 1.45d), 1.35d, 0.5d), J.A((J.N(e_522) * 1.35d), 1d, 0.95d)), J.A(0.24d, 0.24d, 0.2d), 12d, 0d, default(Val)), J.M(J.C(T_509, 0.8d), N.getHex, ref S[511]));
_ = J.M(s_508, N.add, ref S[512], egg_8(0.3d, 0.27d, 0.3d, default(Val), default(Val), default(Val)), 16773336d, J.A((J.N(e_522) * 1.33d), 0.98d, 1d));
_ = J.M(s_508, N.add, ref S[513], egg_8(0.5d, 0.26d, 0.68d, default(Val), default(Val), default(Val)), D_510, J.A((J.N(e_522) * 0.62d), 0.18d, 0.95d));
_ = J.M(s_508, N.add, ref S[514], tube_10(J.A(J.A((J.N(e_522) * 0.12d), 2.42d, 1.02d), J.A((J.N(e_522) * 0.42d), 2.72d, 1d), J.A((J.N(e_522) * 0.78d), 2.68d, 0.78d)), J.A(0.07d, 0.1d, 0.03d), 8d, 0d, default(Val)), 8018498d);
_ = J.M(s_508, N.add, ref S[515], egg_8(0.24d, 0.13d, 0.08d, default(Val), default(Val), default(Val)), 15243904d, J.A((J.N(e_522) * 0.66d), 1.98d, 0.8d), J.A(0d, (J.N(e_522) * 0.6d), 0d));
return default(Val);
}));
_ = J.M(s_508, N.add, ref S[516], tube_10(J.A(J.A((-0.34d), 1.86d, 0.98d), J.A(0d, 1.98d, 1.05d), J.A(0.34d, 1.86d, 0.98d)), J.A(0.03d, 0.05d, 0.03d), 8d, 0d, default(Val)), 5913136d);
_ = J.M(s_508, N.add, ref S[517], egg_8(0.17d, 0.14d, 0.16d, default(Val), default(Val), default(Val)), 15781800d, J.A(0d, 2.2d, 1.06d));
Val stalk_511 = J.M(s_508, N.mesh, ref S[518], stalkM_506, g_505);
{ Arr t32 = (kept21 ??= J.It(J.A((-1d), 1d))); for (int it32 = 0; it32 < t32.n; it32++) { Val e_523 = t32.a[it32];
{ Val w_524 = glowEye_20(g_505, g_505, lidded_21(0.27d, e_523, 0.3d, 0.45d), 16774880d, J.A((J.N(e_523) * 0.42d), 2.4d, 0.93d), (J.N(e_523) * 0.3d));
Val pu_525 = glowEye_20(g_505, w_524, egg_8(0.1d, 0.13d, 0.05d, default(Val), default(Val), default(Val)), 2757664d, J.A(((-J.N(e_523)) * 0.04d), (-0.06d), 0.1d), 0d);
_ = J.Set(J.Get(pu_525, N.scale, ref S[520]), N.y, ref S[521], 0.9d);
} } }
Val c_512 = J.New((Val)Sculpt_13);
R_513 = mix_14(13118032d, 16738930d);
_ = J.M(c_512, N.add, ref S[522], lathe_11(J.A(J.A(0.35d, 0.02d), J.A(0.7d, (-0.06d)), J.A(0.95d, (-0.12d)), J.A(1.02d, (-0.02d)), J.A(0.98d, 0.2d), J.A(0.84d, 0.5d), J.A(0.58d, 0.8d), J.A(0.28d, 0.96d), J.A(0.01d, 1d)), J.F2((_97, v_526, a_527) => { if ((J.Yn(v_526, ref S[524]) < 0.1d)) { _ = J.Set(v_526, N.y, ref S[526], (J.Yn(v_526, ref S[525]) + (Lib.Sin((J.N(a_527) * 8d)) * 0.02d)));
}
return default(Val);
}), 44d), J.F1((_98, v_528) => (((J.Yn(v_528, ref S[528]) < (-0.03d)) && (Lib.Hypot(J.Xn(v_528, ref S[531]), J.Zn(v_528, ref S[532])) < 0.97d)) ? C_4((Val)(16770244d)) : J.C(R_513, J.Y(v_528, ref S[533])))));
{ double k_529 = 0d;
for (; (k_529 < 13d); k_529++) { { double a_530 = (k_529 * 2.4d);
double t_531 = (0.2d + (Math.Sqrt((k_529 / 13d)) * 0.68d));
double y_532 = (Math.Sqrt((1d - (t_531 * t_531))) * 0.98d);
double r_533 = (0.06d + (((k_529 * 7d) % 4d) * 0.024d));
Val o_534 = (Val)new Three.Object3D();
_ = J.M(J.Get(o_534, N.position, ref S[534]), N.set, ref S[535], (Lib.Cos(a_530) * t_531), y_532, (Lib.Sin(a_530) * t_531));
_ = J.M(o_534, N.lookAt, ref S[536], ((Lib.Cos(a_530) * t_531) * 2d), (y_532 * 2d), ((Lib.Sin(a_530) * t_531) * 2d));
_ = J.M(J.Get(o_534, N.scale, ref S[537]), N.set, ref S[538], r_533, r_533, 0.04d);
_ = J.M(o_534, N.updateMatrix, ref S[539]);
_ = J.M(c_512, N.put, ref S[540], egg_8(1d, 1d, 1d, Val.Null, 10d, default(Val)), 16774372d, J.Get(o_534, N.matrix, ref S[541]));
} } }
{ double k_535 = 0d;
for (; (k_535 < 7d); k_535++) { { double a_536 = ((k_535 / 7d) * TAU_5);
_ = J.M(c_512, N.add, ref S[542], tube_10(J.A(J.A(0d, 0d, 0d), J.A(0d, 0.2d, 0d), J.A(0d, (0.36d + (J.T((k_535 % 2d)) ? 0d : 0.1d)), 0d)), J.A(0.07d, 0.06d, 0.005d), 7d, 0d, default(Val)), 15777872d, J.A((Lib.Sin(a_536) * 0.3d), 0.92d, (Lib.Cos(a_536) * 0.3d)), J.A((Lib.Cos(a_536) * 0.3d), 0d, ((-Lib.Sin(a_536)) * 0.3d)));
_ = J.M(c_512, N.add, ref S[543], egg_8(0.05d, 0.05d, 0.05d, Val.Null, 8d, default(Val)), (J.T((k_535 % 2d)) ? 10119935d : 7000319d), J.A((Lib.Sin(a_536) * 0.36d), 0.98d, (Lib.Cos(a_536) * 0.36d)));
} } }
Val capMesh_514 = J.M(c_512, N.mesh, ref S[544], capM_507, g_505, J.A(0d, 3.2d, 0d));
return J.O(L12, stalk_511, capMesh_514);
}), J.F2((self99, g_537, shellM_538) => { Val up_545 = default(Val);
double rib_539(double x_546, double z_547) => Lib.Cos((Lib.Atan2(x_546, (z_547 + 3.4d)) * 26d));
Val shell_540(bool up_548) => egg_8(3.05d, (up_548 ? 1.75d : 1.3d), 3d, J.F2((_102, v_549, u_550) => { double k_551 = rib_539(J.Xn(v_549, ref S[545]), J.Zn(v_549, ref S[546]));
double r_552 = Lib.Hypot(J.Xn(u_550, ref S[547]), J.Zn(u_550, ref S[548]));
double away_553 = Lib.Min(1d, ((J.Zn(v_549, ref S[549]) + 3.1d) / 1.6d));
if ((up_548 ? (J.Yn(u_550, ref S[551]) < 0d) : (J.Yn(u_550, ref S[553]) > 0d))) { _ = J.Set(v_549, N.y, ref S[554], ((-0.02d) * (up_548 ? 1d : (-1d))));
} else { _ = J.Set(v_549, N.y, ref S[556], (J.Yn(v_549, ref S[555]) + (((((up_548 ? 1d : (-1d)) * k_551) * 0.11d) * r_552) * away_553)));
}
if ((r_552 > 0.86d)) { _ = J.Set(v_549, N.y, ref S[558], (J.Yn(v_549, ref S[557]) + ((((k_551 * 0.16d) * away_553) * (r_552 - 0.86d)) / 0.14d)));
}
_ = J.Set(v_549, N.x, ref S[560], (J.Xn(v_549, ref S[559]) * (1d + ((r_552 > 0.9d) ? (k_551 * 0.02d) : 0d))));
return default(Val);
}), 84d, default(Val));
Val band_541(Val v_554) { double d_555 = Lib.Hypot(J.Xn(v_554, ref S[561]), (J.Zn(v_554, ref S[562]) + 2.8d));
Val a_556 = J.C(mix_14(10139864d, 15785192d), (0.5d + (0.5d * Lib.Sin((d_555 * 3.1d)))));
return J.M(a_556, N.lerp, ref S[563], C_4((Val)(5929626d)), (Lib.Max(0d, (-rib_539(J.Xn(v_554, ref S[564]), J.Zn(v_554, ref S[565])))) * 0.35d));
}
Val lo_542 = J.New((Val)Sculpt_13);
_ = J.M(lo_542, N.add, ref S[566], shell_540(false), J.F1((_104, v_557) => (((J.Yn(v_557, ref S[568]) > (-0.05d)) && (Lib.Hypot(J.Xn(v_557, ref S[571]), J.Zn(v_557, ref S[572])) < 2.75d)) ? C_4((Val)(15239840d)) : band_541(v_557))));
_ = J.M(lo_542, N.add, ref S[573], egg_8(2.3d, 0.35d, 2.1d, J.F2((_105, v_558, u_559) => { _ = J.Set(v_558, N.y, ref S[577], (J.Yn(v_558, ref S[574]) + ((Lib.Sin((J.Xn(u_559, ref S[575]) * 9d)) * 0.06d) + (Lib.Sin((J.Zn(u_559, ref S[576]) * 8d)) * 0.06d))));
return default(Val);
}), default(Val), default(Val)), 15769776d, J.A(0d, 0.02d, 0.1d));
Val lower_543 = J.M(lo_542, N.mesh, ref S[578], shellM_538, g_537, J.A(0d, 1.35d, 0d));
Val lid_544 = grp_19(g_537, J.A(0d, 1.4d, (-2.6d)));
up_545 = J.New((Val)Sculpt_13);
_ = J.M(up_545, N.add, ref S[579], shell_540(true), J.F1((_106, v_560) => (((J.Yn(v_560, ref S[581]) < 0.01d) && (Lib.Hypot(J.Xn(v_560, ref S[584]), J.Zn(v_560, ref S[585])) < 2.75d)) ? C_4((Val)(13660296d)) : band_541(v_560))), J.A(0d, 0.02d, 2.6d));
_ = J.M(up_545, N.pair, ref S[586], J.F1((_107, e_561) => J.M(up_545, N.add, ref S[587], egg_8(0.8d, 0.16d, 0.55d, default(Val), default(Val), default(Val)), 9086148d, J.A((J.N(e_561) * 0.75d), 0.05d, (-0.1d)), J.A(0d, (J.N(e_561) * 0.3d), 0d))));
{ Arr t34 = (kept22 ??= J.It(J.A(J.A((-1.2d), 1.4d, 0.34d), J.A((-0.85d), 1.15d, 0.24d), J.A(1.5d, 2.6d, 0.3d), J.A(0.5d, 0.7d, 0.22d)))); for (int it34 = 0; it34 < t34.n; it34++) { Val x_562 = J.At(t34.a[it34], 0d);
Val z_563 = J.At(t34.a[it34], 1d);
Val r_564 = J.At(t34.a[it34], 2d);
{ double y_565 = (Math.Sqrt(Lib.Max(0d, ((1d - Math.Pow((J.N(x_562) / 3.05d), 2d)) - Math.Pow(((J.N(z_563) - 2.6d) / 3d), 2d)))) * 1.75d);
_ = J.M(up_545, N.add, ref S[588], lathe_11(J.A(J.A((J.N(r_564) * 1.15d), (-0.2d)), J.A((J.N(r_564) * 0.75d), (J.N(r_564) * 0.9d)), J.A((J.N(r_564) * 0.45d), (J.N(r_564) * 0.95d)), J.A((J.N(r_564) * 0.4d), (J.N(r_564) * 0.4d)), J.A(0.01d, (J.N(r_564) * 0.35d))), Val.Null, 12d), 14210244d, J.A(x_562, y_565, z_563), J.A(((J.N(z_563) - 2.6d) * 0.2d), 0d, ((-J.N(x_562)) * 0.25d)));
} } }
{ double k_566 = (-2d);
for (; (k_566 <= 2d); k_566++) { { _ = J.M(up_545, N.add, ref S[589], blade_12((Val)((1.5d + ((double)(J.I(k_566) & J.I(1d)) * 0.5d))), 0.22d, 0.5d, 0.35d), (J.T((double)(J.I(k_566) & J.I(1d))) ? 3836522d : 4892794d), J.A(((k_566 * 0.35d) - 0.6d), 1d, 0.5d), J.A((-0.5d), (k_566 * 0.5d), (k_566 * 0.2d)));
} } }
_ = J.M(up_545, N.mesh, ref S[590], shellM_538, lid_544);
{ double k_567 = (-3d);
for (; (k_567 <= 3d); k_567++) { { double a_568 = (k_567 * 0.36d);
Val q_569 = grp_19(lid_544, J.A((Lib.Sin(a_568) * 2.95d), (-0.02d), (2.6d + (Lib.Cos(a_568) * 2.9d))));
_ = J.Set(J.Get(q_569, N.rotation, ref S[592]), N.y, ref S[593], a_568);
_ = glowEye_20(g_537, q_569, egg_8(0.15d, 0.15d, 0.12d, Val.Null, 12d, default(Val)), 12580095d, J.A(0d, 0.02d, 0.05d), 0d);
_ = glowEye_20(g_537, q_569, egg_8(0.07d, 0.085d, 0.05d, Val.Null, 10d, default(Val)), 1192008d, J.A(0d, 0.02d, 0.15d), 0d);
} } }
return J.O(L13, lower_543, lid_544);
}), J.F2((self108, b_570, mat_571) => { Val N_572 = default(Val);
Val s_574 = default(Val);
double T_576 = default(double);
N_572 = mix_14(12102296d, 16777215d);
Val dent_573(double n_579, Val sd_580) { Val R_581 = default(Val);
Val d_582 = default(Val);
R_581 = rnd_6(sd_580);
d_582 = J.M((Val)J.A0().AddAll(Lib.Array(n_579)), N.map, ref S[594], J.F0((_110) => { double y_583 = ((J.N(J.C(R_581)) * 1.6d) - 0.8d);
double a_584 = (J.N(J.C(R_581)) * TAU_5);
double h_585 = Math.Sqrt((1d - (y_583 * y_583)));
return J.A(V_3((Val)((Lib.Sin(a_584) * h_585)), (Val)(y_583), (Val)((Lib.Cos(a_584) * h_585))), (0.22d + (J.N(J.C(R_581)) * 0.14d)));
}));
return J.F2((_111, v_586, u_587) => { { Arr t36 = J.It(d_582); for (int it36 = 0; it36 < t36.n; it36++) { Val q_588 = J.At(t36.a[it36], 0d);
Val w_589 = J.At(t36.a[it36], 1d);
{ double k_590 = (1d - (J.N(J.M(u_587, N.distanceTo, ref S[595], q_588)) / J.N(w_589)));
if ((k_590 > 0d)) { _ = J.M(v_586, N.multiplyScalar, ref S[596], (1d - (((0.09d * k_590) * k_590) * (3d - (2d * k_590)))));
}
} } }
_ = J.M(v_586, N.multiplyScalar, ref S[597], (1d + (0.02d * Lib.Sin(((J.Yn(u_587, ref S[598]) * 17d) + (J.Xn(u_587, ref S[599]) * 3d))))));
return default(Val);
});
}
s_574 = J.New((Val)Sculpt_13);
_ = J.M(s_574, N.add, ref S[600], egg_8(1.75d, 1.95d, 1.45d, J.F2((_112, v_591, u_592) => { _ = J.C(dent_573(26d, (Val)(3d)), v_591, u_592);
if ((J.Yn(u_592, ref S[602]) < 0d)) { _ = J.Set(v_591, N.z, ref S[605], (J.Zn(v_591, ref S[603]) * (1d - (J.Yn(u_592, ref S[604]) * 0.16d))));
}
return default(Val);
}), 44d, default(Val)), J.F1((_113, v_593) => J.C(N_572, ((J.Yn(v_593, ref S[606]) * 0.25d) + 0.6d))), J.A(0d, 2.65d, 0d));
_ = J.M(s_574, N.add, ref S[607], tube_10(J.A(J.A(0d, 3.9d, 0d), J.A(0d, 4.4d, 0.1d)), J.A(0.95d, 0.8d), 18d, 0d, default(Val)), J.M(J.C(N_572, 0.4d), N.getHex, ref S[608]));
_ = J.M(s_574, N.add, ref S[609], egg_8(1.05d, 0.9d, 0.95d, dent_573(9d, (Val)(8d)), 34d, default(Val)), J.M(J.C(N_572, 0.8d), N.getHex, ref S[610]), J.A(0d, 4.75d, 0.12d));
_ = J.M(s_574, N.pair, ref S[611], J.F1((_114, e_594) => { _ = J.M(s_574, N.add, ref S[612], tube_10(J.A(J.A((J.N(e_594) * 0.1d), 5.02d, 0.98d), J.A((J.N(e_594) * 0.4d), 5.12d, 1d), J.A((J.N(e_594) * 0.76d), 4.98d, 0.72d)), J.A(0.1d, 0.17d, 0.1d), 10d, 0d, default(Val)), J.M(J.C(N_572, 0.6d), N.getHex, ref S[613]));
_ = J.M(s_574, N.add, ref S[614], egg_8(0.62d, 0.5d, 0.6d, dent_573(5d, J.Add((Val)(5d), e_594)), default(Val), default(Val)), J.M(J.C(N_572, 0.7d), N.getHex, ref S[615]), J.A((J.N(e_594) * 1.5d), 3.85d, 0d));
return default(Val);
}));
_ = J.M(s_574, N.add, ref S[616], egg_8(0.24d, 0.2d, 0.22d, default(Val), default(Val), default(Val)), J.M(J.C(N_572, 0.9d), N.getHex, ref S[617]), J.A(0d, 4.72d, 1.06d));
_ = J.M(s_574, N.add, ref S[618], egg_8(0.42d, 0.09d, 0.08d, J.F1((_115, v_595) => { _ = J.Set(v_595, N.y, ref S[622], (J.Yn(v_595, ref S[619]) - ((J.Xn(v_595, ref S[620]) * J.Xn(v_595, ref S[621])) * 0.7d)));
return default(Val);
}), default(Val), default(Val)), 3813418d, J.A(0d, 4.36d, 0.95d));
{ double k_596 = 0d;
for (; (k_596 < 9d); k_596++) { { double a_597 = (k_596 * 2.4d);
double y_598 = (1.5d + ((k_596 % 4d) * 0.4d));
_ = J.M(s_574, N.add, ref S[623], tube_10(J.A(J.A((Lib.Sin(a_597) * 1.55d), (y_598 + 0.5d), (Lib.Cos(a_597) * 1.3d)), J.A((Lib.Sin(a_597) * 1.66d), y_598, (Lib.Cos(a_597) * 1.42d)), J.A((Lib.Sin(a_597) * 1.6d), (y_598 - 0.35d), (Lib.Cos(a_597) * 1.38d))), J.A(0.08d, 0.13d, 0.17d), 8d, 0d, default(Val)), J.M(J.C(N_572, 0.35d), N.getHex, ref S[624]));
} } }
_ = J.M(s_574, N.mesh, ref S[625], mat_571, b_570);
Val h_575 = J.New((Val)Sculpt_13);
T_576 = 12083770d;
_ = J.M(h_575, N.add, ref S[626], lathe_11(J.M(J.A(J.A(0.02d, 1.35d), J.A(0.62d, 1.3d), J.A(0.95d, 0.95d), J.A(0.98d, 0.45d), J.A(0.8d, 0.08d), J.A(0.95d, (-0.08d)), J.A(1.02d, (-0.12d))), N.reverse, ref S[627]), J.F2((_116, v_599, a_600) => { if ((J.Yn(v_599, ref S[629]) < 0d)) { _ = J.Set(v_599, N.y, ref S[631], (J.Yn(v_599, ref S[630]) + (Lib.Max(0d, Lib.Sin(((J.N(a_600) * 3d) + 1d))) * 0.2d)));
}
return default(Val);
}), 32d), J.F1((_117, v_601) => ((Math.Abs((J.Yn(v_601, ref S[633]) - 0.62d)) < 0.14d) ? C_4((Val)(15257760d)) : C_4((Val)(T_576)))));
_ = J.M(h_575, N.add, ref S[634], tube_10(J.A(J.A(0.92d, 0.95d, 0d), J.A(1.4d, 0.95d, 0d), J.A(1.4d, 0.4d, 0d), J.A(0.96d, 0.3d, 0d)), J.A(0.09d, 0.1d, 0.1d, 0.09d), 9d, 0d, default(Val)), T_576);
_ = J.M(h_575, N.add, ref S[635], blade_12((Val)(0.7d), 0.3d, 0.4d, 0.35d), 8040522d, J.A(0.1d, 1.3d, 0d), J.A(0.2d, 0d, (-0.3d)));
_ = J.M(h_575, N.add, ref S[636], blade_12((Val)(0.5d), 0.24d, 0.4d, 0.35d), 9225306d, J.A(0d, 1.3d, 0d), J.A((-0.2d), 2d, 0.4d));
_ = J.Set(J.Get(J.M(h_575, N.mesh, ref S[639], skin_7(default(Val)), b_570, J.A(0d, 5.25d, 0d)), N.rotation, ref S[640]), N.z, ref S[641], 0.14d);
Val arms_577 = J.M(J.A((-1d), 1d), N.map, ref S[642], J.F1((_118, e_602) => { Val g_603 = grp_19(b_570, J.A((J.N(e_602) * 1.8d), 3.4d, 0d));
Val q_604 = J.New((Val)Sculpt_13);
_ = J.M(q_604, N.add, ref S[643], tube_10(J.A(J.A(0d, 0.3d, 0d), J.A((J.N(e_602) * 0.15d), (-0.9d), 0.05d), J.A((J.N(e_602) * 0.05d), (-2.1d), 0.15d)), J.A(0.45d, 0.5d, 0.66d), 18d, 0d, default(Val)), J.M(J.C(N_572, 0.6d), N.getHex, ref S[644]));
_ = J.M(q_604, N.add, ref S[645], egg_8(0.76d, 0.66d, 0.6d, dent_573(6d, (Val)(11d)), default(Val), default(Val)), J.M(J.C(N_572, 0.8d), N.getHex, ref S[646]), J.A((J.N(e_602) * 0.05d), (-2.5d), 0.2d));
{ double k_605 = 0d;
for (; (k_605 < 3d); k_605++) { { _ = J.M(q_604, N.add, ref S[647], tube_10(J.A(J.A(0d, 0d, 0d), J.A(0d, (-0.35d), 0.1d), J.A(0d, (-0.55d), 0.3d)), J.A(0.24d, 0.23d, 0.2d), 10d, 0d, default(Val)), J.M(J.C(N_572, 0.7d), N.getHex, ref S[648]), J.A(((J.N(e_602) * 0.05d) + ((k_605 - 1d) * 0.42d)), (-2.75d), 0.32d));
} } }
_ = J.M(q_604, N.add, ref S[649], tube_10(J.A(J.A(((-J.N(e_602)) * 0.5d), (-2.35d), 0.3d), J.A(((-J.N(e_602)) * 0.8d), (-2.6d), 0.55d)), J.A(0.2d, 0.2d), 10d, 0d, default(Val)), J.M(J.C(N_572, 0.7d), N.getHex, ref S[650]));
_ = J.M(q_604, N.mesh, ref S[651], mat_571, g_603);
return g_603;
}));
Val legs_578 = J.M(J.A((-1d), 1d), N.map, ref S[652], J.F1((_119, e_606) => { Val g_607 = grp_19(b_570, J.A((J.N(e_606) * 0.8d), 1.4d, 0d));
Val q_608 = J.New((Val)Sculpt_13);
_ = J.M(q_608, N.add, ref S[653], tube_10(J.A(J.A(0d, 0.3d, 0d), J.A((J.N(e_606) * 0.05d), (-0.6d), 0d), J.A((J.N(e_606) * 0.08d), (-1.2d), 0.05d)), J.A(0.6d, 0.62d, 0.78d), 18d, 0d, default(Val)), J.M(J.C(N_572, 0.5d), N.getHex, ref S[654]));
_ = J.M(q_608, N.add, ref S[655], egg_8(0.85d, 0.36d, 1d, J.F1((_120, v_609) => { _ = J.Set(v_609, N.y, ref S[657], Lib.Max(J.Yn(v_609, ref S[656]), (-0.14d)));
return default(Val);
}), default(Val), default(Val)), J.M(J.C(N_572, 0.4d), N.getHex, ref S[658]), J.A((J.N(e_606) * 0.08d), (-1.2d), 0.22d));
_ = J.M(q_608, N.mesh, ref S[659], mat_571, g_607);
return g_607;
}));
return J.O(L14, arms_577, legs_578, J.M(J.A((-1d), 1d), N.map, ref S[660], J.F1((_121, e_610) => glowEye_20(b_570, b_570, lidded_21(0.19d, e_610, 0.3d, 0.25d), 16760944d, J.A((J.N(e_610) * 0.4d), 4.8d, 0.93d), (J.N(e_610) * 0.4d)))));
}), J.F2((self122, b_611, mat_612) => { Val M_613 = default(Val);
Val s_614 = default(Val);
double F_615 = default(double);
Val col_616 = default(Val);
M_613 = mix_14(4086316d, 8824912d);
s_614 = J.New((Val)Sculpt_13);
F_615 = 11043422d;
col_616 = J.F1((_123, u_619) => J.C(M_613, ((J.Yn(u_619, ref S[661]) * 0.5d) + 0.5d)));
_ = J.M(s_614, N.add, ref S[662], egg_8(1.5d, 1.6d, 1.2d, default(Val), default(Val), default(Val)), 4216878d, J.A(0d, 2.4d, 0d));
_ = J.MN(s_614, N.shag, ref S[663], J.L(J.A(0d, 2.4d, 0d), J.A(1.5d, 1.6d, 1.2d), 420d, 0.72d, 0.2d, col_616, 0.85d));
_ = J.M(s_614, N.add, ref S[664], egg_8(0.95d, 1.05d, 0.3d, default(Val), default(Val), default(Val)), 9662542d, J.A(0d, 2.35d, 1.02d), J.A(0.1d, 0d, 0d));
_ = J.M(s_614, N.add, ref S[665], egg_8(0.98d, 0.95d, 0.9d, default(Val), default(Val), default(Val)), 4216878d, J.A(0d, 4.15d, 0.1d));
_ = J.MN(s_614, N.shag, ref S[666], J.L(J.A(0d, 4.15d, 0.1d), J.A(0.98d, 0.95d, 0.9d), 240d, 0.6d, 0.17d, col_616, 0.8d, J.F1((_124, u_620) => (Val)(!((((J.Zn(u_620, ref S[668]) > 0.5d) && (Math.Abs(J.Xn(u_620, ref S[670])) < 0.72d)) && (J.Yn(u_620, ref S[672]) < 0.55d)) && (J.Yn(u_620, ref S[674]) > (-0.7d)))))));
_ = J.M(s_614, N.add, ref S[675], egg_8(0.7d, 0.66d, 0.36d, J.F2((_125, v_621, u_622) => { _ = J.Set(v_621, N.x, ref S[680], (J.Xn(v_621, ref S[676]) * ((J.Yn(u_622, ref S[678]) < 0d) ? (1d + (J.Yn(u_622, ref S[679]) * (-0.12d))) : 1d)));
return default(Val);
}), default(Val), default(Val)), F_615, J.A(0d, 4.1d, 0.74d));
_ = J.M(s_614, N.add, ref S[681], egg_8(0.52d, 0.36d, 0.36d, default(Val), default(Val), default(Val)), 12622450d, J.A(0d, 3.76d, 0.98d));
_ = J.M(s_614, N.pair, ref S[682], J.F1((_126, e_623) => { _ = J.M(s_614, N.add, ref S[683], tube_10(J.A(J.A((J.N(e_623) * 0.05d), 4.4d, 1.08d), J.A((J.N(e_623) * 0.34d), 4.47d, 1.08d), J.A((J.N(e_623) * 0.64d), 4.32d, 0.88d)), J.A(0.1d, 0.14d, 0.07d), 9d, 0d, default(Val)), 5137972d);
_ = J.M(s_614, N.add, ref S[684], egg_8(0.06d, 0.05d, 0.05d, Val.Null, 9d, default(Val)), 4863012d, J.A((J.N(e_623) * 0.11d), 3.96d, 1.3d));
_ = J.M(s_614, N.add, ref S[685], egg_8(0.28d, 0.42d, 0.14d, default(Val), default(Val), default(Val)), F_615, J.A((J.N(e_623) * 0.86d), 4.12d, 0.5d), J.A(0d, (J.N(e_623) * 0.5d), 0d));
_ = J.M(s_614, N.add, ref S[686], egg_8(0.2d, 0.24d, 0.1d, default(Val), default(Val), default(Val)), F_615, J.A((J.N(e_623) * 1.08d), 4.25d, 0.05d));
return default(Val);
}));
_ = J.M(s_614, N.add, ref S[687], tube_10(J.A(J.A((-0.36d), 3.66d, 1.24d), J.A(0d, 3.74d, 1.34d), J.A(0.36d, 3.66d, 1.24d)), J.A(0.025d, 0.045d, 0.025d), 8d, 0d, default(Val)), 5913130d);
_ = J.MN(s_614, N.shag, ref S[688], J.L(J.A(0d, 3.5d, 0.75d), J.A(0.42d, 0.3d, 0.45d), 60d, 0.85d, 0.13d, 12634256d, 0.95d, J.F1((_127, u_624) => (Val)(((J.Yn(u_624, ref S[690]) < 0.1d) && (J.Zn(u_624, ref S[692]) > (-0.2d)))))));
Val leaf_617 = J.A(5941308d, 9227336d, 14202940d, 15239738d);
{ double k_625 = 0d;
for (; (k_625 < 22d); k_625++) { { double a_626 = (k_625 * 2.4d);
double r_627 = ((k_625 < 11d) ? 0.72d : 0.5d);
_ = J.M(s_614, N.add, ref S[693], blade_12((Val)(((k_625 < 11d) ? 0.95d : 1.25d)), 0.42d, 0.3d, 0.35d), J.At(leaf_617, (k_625 % 4d)), J.A((Lib.Sin(a_626) * r_627), (4.82d + ((k_625 < 11d) ? 0d : 0.12d)), ((Lib.Cos(a_626) * r_627) + 0.05d)), J.A(((k_625 < 11d) ? 0.85d : 0.35d), a_626, 0d));
} } }
{ double k_628 = 0d;
for (; (k_628 < 5d); k_628++) { { double a_629 = ((-0.8d) + (k_628 * 0.4d));
_ = J.M(s_614, N.add, ref S[694], egg_8(0.13d, 0.13d, 0.13d, Val.Null, 12d, default(Val)), (J.T((k_628 % 2d)) ? 16738906d : 16766042d), J.A((Lib.Sin(a_629) * 0.86d), 4.92d, ((Lib.Cos(a_629) * 0.8d) + 0.1d)));
} } }
_ = J.M(s_614, N.mesh, ref S[695], mat_612, b_611);
Val limb_618(Val p_630, double L_631, double r_632, double hand_633) => J.F1((_129, e_634) => { Val g_635 = grp_19(b_611, J.A((J.N(e_634) * J.N(J.At(p_630, 0d))), J.At(p_630, 1d), J.At(p_630, 2d)));
Val q_636 = J.New((Val)Sculpt_13);
_ = J.M(q_636, N.add, ref S[696], tube_10(J.A(J.A(0d, 0.15d, 0d), J.A((J.N(e_634) * 0.12d), ((-L_631) * 0.5d), 0.05d), J.A(0d, (-L_631), 0.1d)), J.A(r_632, (r_632 * 0.9d), (r_632 * 0.75d)), 14d, 0d, default(Val)), 4216878d);
{ double k_637 = 0d;
for (; (k_637 < 3d); k_637++) { { _ = J.MN(q_636, N.shag, ref S[697], J.L(J.A((J.N(e_634) * 0.08d), ((-L_631) * (0.12d + (k_637 * 0.32d))), 0.05d), J.A((r_632 * 1.02d), (L_631 * 0.24d), (r_632 * 1.02d)), 62d, 0.62d, 0.16d, col_616, 0.92d, Val.Null, (k_637 + 2d)));
} } }
_ = J.M(q_636, N.add, ref S[698], egg_8(hand_633, (hand_633 * 0.8d), hand_633, default(Val), default(Val), default(Val)), F_615, J.A(0d, ((-L_631) - 0.12d), 0.14d));
{ double k_638 = 0d;
for (; (k_638 < 4d); k_638++) { { _ = J.M(q_636, N.add, ref S[699], tube_10(J.A(J.A(0d, 0d, 0d), J.A(0d, (-0.28d), 0.12d), J.A(0d, (-0.42d), 0.36d)), J.A(0.14d, 0.13d, 0.11d), 8d, 0d, default(Val)), F_615, J.A((((k_638 - 1.5d) * hand_633) * 0.52d), ((-L_631) - 0.25d), 0.24d));
} } }
_ = J.M(q_636, N.mesh, ref S[700], mat_612, g_635);
return g_635;
});
return J.O(L14, J.M(J.A((-1d), 1d), N.map, ref S[701], limb_618(J.A(1.45d, 3.2d, 0d), 2.6d, 0.42d, 0.48d)), J.M(J.A((-1d), 1d), N.map, ref S[702], limb_618(J.A(0.75d, 1.2d, 0d), 1.05d, 0.5d, 0.46d)), J.M(J.A((-1d), 1d), N.map, ref S[703], J.F1((_130, e_639) => glowEye_20(b_611, b_611, lidded_21(0.15d, e_639, 0.3d, 0.35d), 14221194d, J.A((J.N(e_639) * 0.3d), 4.24d, 1.04d), (J.N(e_639) * 0.25d)))));
}), J.F2((self131, b_640, mat_641) => { Val s_642 = default(Val);
Val W_643 = default(Val);
double D_644 = default(double);
s_642 = J.New((Val)Sculpt_13);
W_643 = mix_14(11577496d, 16183524d);
D_644 = 5918282d;
Val R_645 = rnd_6((Val)(4d));
Val curl_646 = tube_10(J.M((Val)J.A0().AddAll(Lib.Array(9d)), N.map, ref S[704], J.F2((_132, __649, i_650) => { double a_651 = (J.N(i_650) * 0.95d);
double r_652 = (0.27d * (1d - (J.N(i_650) / 12d)));
return J.A((Lib.Cos(a_651) * r_652), (Lib.Sin(a_651) * r_652), (J.N(i_650) * 0.02d));
})), J.A(0.13d, 0.15d, 0.14d, 0.09d), 5d, 12d, default(Val));
_ = J.M(s_642, N.add, ref S[705], egg_8(1.5d, 1.35d, 2.05d, default(Val), default(Val), default(Val)), 11577496d, J.A(0d, 2.45d, 0d));
{ double i_653 = 0d;
for (; (i_653 < 150d); i_653++) { { double y_654 = (1d - ((2d * (i_653 + 0.5d)) / 150d));
double a_655 = (i_653 * 2.39996d);
double h_656 = Math.Sqrt((1d - (y_654 * y_654)));
Val o_657 = (Val)new Three.Object3D();
double x_658 = (Lib.Cos(a_655) * h_656);
double z_659 = (Lib.Sin(a_655) * h_656);
if ((z_659 > 0.86d)) { continue;
}
_ = J.M(J.Get(o_657, N.position, ref S[706]), N.set, ref S[707], (x_658 * 1.52d), (2.45d + (y_654 * 1.37d)), (z_659 * 2.07d));
_ = J.M(o_657, N.lookAt, ref S[708], (x_658 * 4d), (2.45d + (y_654 * 4d)), (z_659 * 4d));
_ = J.M(o_657, N.rotateZ, ref S[709], (J.N(J.C(R_645)) * 6d));
_ = J.M(J.Get(o_657, N.scale, ref S[710]), N.setScalar, ref S[711], (0.95d + (J.N(J.C(R_645)) * 0.45d)));
_ = J.M(o_657, N.updateMatrix, ref S[712]);
_ = J.M(s_642, N.put, ref S[713], curl_646, J.M(J.C(W_643, (((y_654 * 0.5d) + 0.35d) + (J.N(J.C(R_645)) * 0.3d))), N.getHex, ref S[714]), J.Get(o_657, N.matrix, ref S[715]));
} } }
_ = J.M(s_642, N.add, ref S[716], tube_10(J.A(J.A(0d, 2.9d, 1.4d), J.A(0d, 3.15d, 1.95d)), J.A(0.75d, 0.62d), 16d, 0d, default(Val)), D_644);
_ = J.M(s_642, N.add, ref S[717], egg_8(0.62d, 0.66d, 0.72d, default(Val), default(Val), default(Val)), D_644, J.A(0d, 3.25d, 2.15d));
_ = J.M(s_642, N.add, ref S[718], tube_10(J.A(J.A(0d, 3.2d, 2.3d), J.A(0d, 2.95d, 2.85d), J.A(0d, 2.78d, 3.15d)), J.A(0.55d, 0.42d, 0.34d), 16d, 0d, default(Val)), D_644);
_ = J.M(s_642, N.add, ref S[719], egg_8(0.3d, 0.2d, 0.16d, default(Val), default(Val), default(Val)), 3024420d, J.A(0d, 2.88d, 3.36d));
_ = J.MN(s_642, N.shag, ref S[720], J.L(J.A(0d, 3.72d, 2d), J.A(0.5d, 0.25d, 0.42d), 46d, 0.42d, 0.12d, J.M(J.C(W_643, 0.8d), N.getHex, ref S[721]), 0.8d));
_ = J.MN(s_642, N.shag, ref S[722], J.L(J.A(0d, 2.55d, 2.95d), J.A(0.2d, 0.12d, 0.2d), 26d, 0.75d, 0.08d, J.M(J.C(W_643, 0.6d), N.getHex, ref S[723]), 0.95d, J.F1((_133, u_660) => (Val)((J.Yn(u_660, ref S[725]) < 0.3d)))));
_ = J.M(s_642, N.pair, ref S[726], J.F1((_134, e_661) => { _ = J.M(s_642, N.add, ref S[727], egg_8(0.36d, 0.1d, 0.17d, default(Val), default(Val), default(Val)), D_644, J.A((J.N(e_661) * 0.9d), 3.2d, 2d), J.A(0d, 0d, (J.N(e_661) * (-0.35d))));
_ = J.M(s_642, N.add, ref S[728], tube_10(J.A(J.A((J.N(e_661) * 0.12d), 3.58d, 2.68d), J.A((J.N(e_661) * 0.36d), 3.56d, 2.62d), J.A((J.N(e_661) * 0.58d), 3.42d, 2.42d)), J.A(0.07d, 0.1d, 0.05d), 8d, 0d, default(Val)), 4471352d);
return default(Val);
}));
_ = J.MN(s_642, N.shag, ref S[729], J.L(J.A(0d, 2.4d, (-2.05d)), J.A(0.3d, 0.3d, 0.25d), 34d, 0.5d, 0.12d, J.M(J.C(W_643, 0.7d), N.getHex, ref S[730]), 0.8d));
_ = J.M(s_642, N.mesh, ref S[731], mat_641, b_640);
Val horns_647 = J.M(J.A((-1d), 1d), N.map, ref S[732], J.F1((_135, e_662) => { Val h_663 = J.New((Val)Sculpt_13);
_ = spiral_22(e_662, 0.95d, 5.6d, 0.36d, 0.75d, 14732442d, h_663, J.A(0d, 0d, 0d), J.A(0d, 0d, 0d));
return J.M(h_663, N.mesh, ref S[733], mat_641, b_640, J.A((J.N(e_662) * 0.4d), 3.72d, 1.95d));
}));
Val legs_648 = J.M(J.A(J.A((-0.8d), 1.2d), J.A(0.8d, 1.2d), J.A((-0.8d), (-1.2d)), J.A(0.8d, (-1.2d))), N.map, ref S[734], J.F1((_136, p136_0) => { Val x_664 = J.At(p136_0, 0d);
Val z_665 = J.At(p136_0, 1d);
Val g_666 = grp_19(b_640, J.A(x_664, 1.4d, z_665));
Val q_667 = J.New((Val)Sculpt_13);
_ = J.M(q_667, N.add, ref S[735], tube_10(J.A(J.A(0d, 0.2d, 0d), J.A(0d, (-0.6d), ((J.N(z_665) > 0d) ? 0.06d : (-0.1d))), J.A(0d, (-1.2d), 0d)), J.A(0.4d, 0.24d, 0.2d), 12d, 0d, default(Val)), D_644);
_ = J.MN(q_667, N.shag, ref S[736], J.L(J.A(0d, (-0.05d), 0d), J.A(0.42d, 0.42d, 0.42d), 44d, 0.5d, 0.14d, J.M(J.C(W_643, 0.45d), N.getHex, ref S[737]), 0.85d));
_ = J.M(q_667, N.add, ref S[738], egg_8(0.28d, 0.22d, 0.34d, J.F1((_137, v_668) => { _ = J.Set(v_668, N.y, ref S[740], Lib.Max(J.Yn(v_668, ref S[739]), (-0.13d)));
return default(Val);
}), 16d, default(Val)), 2761762d, J.A(0d, (-1.27d), 0.06d));
_ = J.M(q_667, N.mesh, ref S[741], mat_641, g_666);
return g_666;
}));
return J.O(L15, horns_647, legs_648, J.M(J.A((-1d), 1d), N.map, ref S[742], J.F1((_138, e_669) => glowEye_20(b_640, b_640, lidded_21(0.13d, e_669, 0.25d, 0.4d), 16765066d, J.A((J.N(e_669) * 0.42d), 3.36d, 2.66d), (J.N(e_669) * 0.7d)))));
}), J.F2((self139, b_670, robeM_671) => { Val R_673 = default(Val);
double G_674 = default(double);
double Z_675 = default(double);
Val m_677 = default(Val);
Val Y_678 = default(Val);
Val s_672 = J.New((Val)Sculpt_13);
R_673 = mix_14(4856884d, 10107466d);
G_674 = 14725708d;
Z_675 = 10121272d;
_ = J.M(s_672, N.add, ref S[743], lathe_11(J.A(J.A(1.9d, 0.02d), J.A(2.05d, 0.12d), J.A(1.75d, 1d), J.A(1.35d, 2.1d), J.A(1.05d, 3d), J.A(1.05d, 3.6d), J.A(0.55d, 4d), J.A(0.4d, 4.1d)), J.F3((_140, v_680, a_681, k_682) => { double f_683 = (1d - J.N(k_682));
double w_684 = (1d + ((0.09d * f_683) * Lib.Sin((J.N(a_681) * 11d))));
_ = J.Set(v_680, N.x, ref S[745], (J.Xn(v_680, ref S[744]) * w_684));
_ = J.Set(v_680, N.z, ref S[747], (J.Zn(v_680, ref S[746]) * w_684));
return default(Val);
}), 88d), J.F1((_141, v_685) => J.C(R_673, ((J.Yn(v_685, ref S[748]) / 4d) + (0.12d * Lib.Sin((Lib.Atan2(J.Xn(v_685, ref S[749]), J.Zn(v_685, ref S[750])) * 11d)))))));
_ = J.M(s_672, N.add, ref S[751], lathe_11(J.A(J.A(1.94d, 0.04d), J.A(2.1d, 0.16d), J.A(2d, 0.42d)), J.F2((_142, v_686, a_687) => { double w_688 = (1d + (0.09d * Lib.Sin((J.N(a_687) * 11d))));
_ = J.Set(v_686, N.x, ref S[753], (J.Xn(v_686, ref S[752]) * w_688));
_ = J.Set(v_686, N.z, ref S[755], (J.Zn(v_686, ref S[754]) * w_688));
return default(Val);
}), 88d), G_674);
_ = J.M(s_672, N.add, ref S[756], egg_8(0.36d, 1.7d, 0.1d, Val.Null, 20d, default(Val)), G_674, J.A(0d, 2.1d, 1.28d), J.A((-0.32d), 0d, 0d));
{ double k_689 = 0d;
for (; (k_689 < 4d); k_689++) { { _ = J.M(s_672, N.add, ref S[757], egg_8(0.12d, 0.12d, 0.08d, Val.Null, 12d, default(Val)), 16773312d, J.A(0d, (3.2d - (k_689 * 0.6d)), (1.1d + (k_689 * 0.2d))));
} } }
_ = J.M(s_672, N.add, ref S[758], lathe_11(J.A(J.A(0.45d, 0.3d), J.A(1.1d, 0.12d), J.A(1.5d, (-0.12d)), J.A(1.42d, (-0.16d)), J.A(0.95d, 0d)), J.F2((_143, v_690, a_691) => { double r_692 = Lib.Hypot(J.Xn(v_690, ref S[759]), J.Zn(v_690, ref S[760]));
_ = J.Set(v_690, N.y, ref S[762], (J.Yn(v_690, ref S[761]) + ((Lib.Sin((J.N(a_691) * 17d)) * 0.13d) * (r_692 - 0.45d))));
return default(Val);
}), 100d), 16050904d, J.A(0d, 4d, 0d));
_ = J.M(s_672, N.add, ref S[763], egg_8(0.92d, 1d, 0.85d, default(Val), default(Val), default(Val)), Z_675, J.A(0d, 4.75d, (-0.08d)));
_ = J.M(s_672, N.add, ref S[764], lathe_11(J.A(J.A(0.5d, 0.2d), J.A(0.85d, 0.05d), J.A(1.9d, 0d), J.A(2.05d, 0.06d), J.A(2d, 0.14d), J.A(0.9d, 0.2d), J.A(0.8d, 0.4d), J.A(0.86d, 1d), J.A(0.7d, 1.12d), J.A(0.01d, 1.05d)), J.F2((_144, v_693, a_694) => { double r_695 = Lib.Hypot(J.Xn(v_693, ref S[765]), J.Zn(v_693, ref S[766]));
if ((r_695 > 1d)) { _ = J.Set(v_693, N.y, ref S[768], (J.Yn(v_693, ref S[767]) + ((Lib.Sin(((J.N(a_694) * 2d) + 1.2d)) * 0.22d) * (r_695 - 1d))));
}
return default(Val);
}), 60d), J.F1((_145, v_696) => ((((J.Yn(v_696, ref S[770]) > 0.22d) && (J.Yn(v_696, ref S[772]) < 0.46d)) && (Lib.Hypot(J.Xn(v_696, ref S[775]), J.Zn(v_696, ref S[776])) > 0.7d)) ? C_4((Val)(G_674)) : C_4((Val)(4857912d)))), J.A(0d, 5.5d, (-0.05d)), J.A((-0.1d), 0d, 0.08d));
{ double k_697 = 0d;
for (; (k_697 < 5d); k_697++) { { _ = J.M(s_672, N.add, ref S[777], blade_12((Val)((2.1d - (k_697 * 0.22d))), 0.5d, 0.45d, 0.35d), J.At(J.A(16050904d, 15231578d, 15777872d, 6994096d, 16050904d), k_697), J.A(0.75d, 5.95d, ((-0.1d) - (k_697 * 0.08d))), J.A(((-0.75d) - (k_697 * 0.16d)), 0.5d, ((-0.45d) + (k_697 * 0.1d))));
} } }
_ = J.M(s_672, N.mesh, ref S[778], robeM_671, b_670);
Val arms_676 = J.M(J.A((-1d), 1d), N.map, ref S[779], J.F1((_146, e_698) => { Val g_699 = grp_19(b_670, J.A((J.N(e_698) * 1.1d), 3.55d, 0d));
Val q_700 = J.New((Val)Sculpt_13);
_ = J.M(q_700, N.add, ref S[780], tube_10(J.A(J.A(((-J.N(e_698)) * 0.2d), 0.1d, 0d), J.A((J.N(e_698) * 0.35d), (-0.7d), 0.2d), J.A((J.N(e_698) * 0.4d), (-1.5d), 0.65d)), J.A(0.42d, 0.46d, 0.68d), 18d, 0d, default(Val)), J.F1((_147, v_701) => J.C(R_673, (0.5d + (J.Yn(v_701, ref S[781]) * 0.2d)))));
_ = J.M(q_700, N.add, ref S[782], lathe_11(J.A(J.A(0.7d, (-0.08d)), J.A(0.78d, 0d), J.A(0.7d, 0.1d)), default(Val), 28d), G_674, J.A((J.N(e_698) * 0.41d), (-1.52d), 0.68d), J.A(0.6d, 0d, 0d));
_ = J.M(q_700, N.add, ref S[783], egg_8(0.32d, 0.34d, 0.24d, default(Val), default(Val), default(Val)), Z_675, J.A((J.N(e_698) * 0.42d), (-1.85d), 0.85d));
{ double k_702 = 0d;
for (; (k_702 < 4d); k_702++) { { _ = J.M(q_700, N.add, ref S[784], tube_10(J.A(J.A(0d, 0d, 0d), J.A(0d, (-0.22d), 0.06d), J.A(0d, (-0.4d), 0.2d)), J.A(0.09d, 0.085d, 0.06d), 8d, 0d, default(Val)), Z_675, J.A(((J.N(e_698) * 0.42d) + ((k_702 - 1.5d) * 0.15d)), (-2.02d), 0.9d));
} } }
_ = J.M(q_700, N.mesh, ref S[785], robeM_671, g_699);
return g_699;
}));
m_677 = J.New((Val)Sculpt_13);
Y_678 = mix_14(13144108d, 16769162d);
_ = J.M(m_677, N.add, ref S[786], egg_8(0.82d, 0.92d, 0.42d, J.F2((_148, v_703, u_704) => { if ((J.Zn(u_704, ref S[788]) < 0d)) { _ = J.Set(v_703, N.z, ref S[790], (J.Zn(v_703, ref S[789]) * 0.2d));
}
double n_705 = Math.Exp(((-Math.Pow((J.Xn(u_704, ref S[791]) * 6d), 2d)) - Math.Pow((J.Yn(u_704, ref S[792]) * 3.4d), 2d)));
_ = J.Set(v_703, N.z, ref S[795], (J.Zn(v_703, ref S[793]) + ((Lib.Max(0d, J.Zn(u_704, ref S[794])) * n_705) * 0.2d)));
return default(Val);
}), 36d, default(Val)), J.F1((_149, v_706) => J.C(Y_678, ((J.Yn(v_706, ref S[796]) * 0.5d) + 0.55d))));
{ double k_707 = 0d;
for (; (k_707 < 16d); k_707++) { { double a_708 = ((k_707 / 16d) * TAU_5);
if ((Math.Abs((a_708 - Math.PI)) < 0.3d)) { continue;
}
_ = J.M(m_677, N.add, ref S[797], (J.T((k_707 % 2d)) ? tube_10(J.A(J.A(0d, 0d, 0d), J.A(0.05d, 0.22d, 0d), J.A((-0.04d), 0.44d, 0d)), J.A(0.09d, 0.07d, 0.01d), 8d, 0d, default(Val)) : blade_12((Val)(0.5d), 0.26d, 0d, 0.35d)), (J.T((k_707 % 2d)) ? 15247416d : 16767088d), J.A((Lib.Sin(a_708) * 0.78d), (Lib.Cos(a_708) * 0.88d), 0.04d), J.A(0d, 0d, (-a_708)));
} } }
_ = J.M(m_677, N.pair, ref S[798], J.F1((_150, e_709) => { _ = J.M(m_677, N.add, ref S[799], egg_8(0.21d, 0.13d, 0.06d, J.F1((_151, v_710) => { _ = J.Set(v_710, N.y, ref S[802], (J.Yn(v_710, ref S[800]) + ((J.Xn(v_710, ref S[801]) * J.N(e_709)) * 0.35d)));
return default(Val);
}), default(Val), default(Val)), 2364424d, J.A((J.N(e_709) * 0.32d), 0.16d, 0.36d), J.A(0d, (J.N(e_709) * 0.35d), 0d));
_ = J.M(m_677, N.add, ref S[803], egg_8(0.15d, 0.09d, 0.05d, default(Val), default(Val), default(Val)), 14182986d, J.A((J.N(e_709) * 0.46d), (-0.2d), 0.31d), J.A(0d, (J.N(e_709) * 0.6d), 0d));
_ = J.M(m_677, N.add, ref S[804], tube_10(J.A(J.A((J.N(e_709) * 0.12d), 0.38d, 0.43d), J.A((J.N(e_709) * 0.36d), 0.5d, 0.37d), J.A((J.N(e_709) * 0.6d), 0.36d, 0.24d)), J.A(0.035d, 0.05d, 0.02d), 8d, 0d, default(Val)), 10512928d);
return default(Val);
}));
_ = J.M(m_677, N.add, ref S[805], tube_10(J.A(J.A((-0.42d), (-0.36d), 0.3d), J.A((-0.2d), (-0.52d), 0.36d), J.A(0d, (-0.55d), 0.38d), J.A(0.2d, (-0.52d), 0.36d), J.A(0.42d, (-0.36d), 0.3d)), J.A(0.03d, 0.06d, 0.07d, 0.06d, 0.03d), 8d, 18d, default(Val)), 5909528d);
Val mask_679 = J.M(m_677, N.mesh, ref S[806], robeM_671, b_670, J.A(0d, 4.72d, 0.72d));
return J.O(L16, arms_676, mask_679, J.M(J.A((-1d), 1d), N.map, ref S[807], J.F1((_152, e_711) => glowEye_20(b_670, b_670, egg_8(0.085d, 0.075d, 0.05d, Val.Null, 12d, default(Val)), 16765040d, J.A((J.N(e_711) * 0.32d), 4.88d, 1.12d), 0d))));
}), J.F2((self153, b_712, mat_713) => { Val s_714 = default(Val);
Val H_715 = default(Val);
double D_716 = default(double);
double I_717 = default(double);
s_714 = J.New((Val)Sculpt_13);
H_715 = mix_14(10137792d, 6057602d);
D_716 = 9082016d;
I_717 = 16183004d;
Val fold_718 = J.F1((_154, t_720) => (Val)((1d + ((0.035d * Lib.Sin((J.N(t_720) * 60d))) * ((J.N(t_720) > 0.55d) ? 1d : 0.25d)))));
_ = J.M(s_714, N.add, ref S[808], tube_10(J.A(J.A(0d, 0.45d, (-3.6d)), J.A(0d, 0.6d, (-2.7d)), J.A(0d, 1.15d, (-1.2d)), J.A(0d, 1.65d, 0.4d), J.A(0d, 2d, 1.5d), J.A(0d, 2.25d, 2.2d)), J.A(0.3d, 0.65d, 1.45d, 1.75d, 1.45d, 1.05d), 34d, 80d, fold_718), J.F1((_155, v_721) => J.C(H_715, ((J.Yn(v_721, ref S[809]) - 0.3d) * 0.36d))));
_ = J.M(s_714, N.add, ref S[810], egg_8(1.05d, 0.98d, 1d, default(Val), default(Val), default(Val)), J.M(J.C(H_715, 0.75d), N.getHex, ref S[811]), J.A(0d, 2.3d, 2.15d));
_ = J.M(s_714, N.pair, ref S[812], J.F1((_156, e_722) => { _ = J.M(s_714, N.add, ref S[813], egg_8(0.46d, 0.4d, 0.42d, default(Val), default(Val), default(Val)), 12107972d, J.A((J.N(e_722) * 0.34d), 1.9d, 3d));
{ double k_723 = 0d;
for (; (k_723 < 7d); k_723++) { { _ = J.M(s_714, N.add, ref S[814], tube_10(J.A(J.A(0d, 0d, 0d), J.A((J.N(e_722) * 0.25d), (-0.12d), 0.2d), J.A((J.N(e_722) * 0.42d), (-0.42d), 0.24d)), J.A(0.022d, 0.016d, 0.004d), 5d, 6d, default(Val)), 16052456d, J.A((J.N(e_722) * (0.3d + ((k_723 % 3d) * 0.13d))), (1.86d - ((double)(J.I(k_723) >> (J.I(1d) & 31)) * 0.08d)), (3.34d - ((k_723 % 3d) * 0.06d))));
} } }
_ = J.M(s_714, N.add, ref S[815], tube_10(J.A(J.A((J.N(e_722) * 0.14d), 2.8d, 2.92d), J.A((J.N(e_722) * 0.42d), 2.86d, 2.86d), J.A((J.N(e_722) * 0.72d), 2.7d, 2.6d)), J.A(0.09d, 0.14d, 0.06d), 9d, 0d, default(Val)), J.M(J.C(H_715, 1d), N.getHex, ref S[816]));
_ = J.M(s_714, N.add, ref S[817], egg_8(0.95d, 0.16d, 0.5d, J.F2((_157, v_724, u_725) => { _ = J.Set(v_724, N.y, ref S[820], (J.Yn(v_724, ref S[818]) - ((J.Xn(u_725, ref S[819]) * J.N(e_722)) * 0.1d)));
return default(Val);
}), default(Val), default(Val)), D_716, J.A((J.N(e_722) * 1.75d), 0.32d, 1d), J.A(0d, (J.N(e_722) * (-0.5d)), (J.N(e_722) * (-0.18d))));
{ double k_726 = 0d;
for (; (k_726 < 3d); k_726++) { { _ = J.M(s_714, N.add, ref S[821], egg_8(0.12d, 0.08d, 0.2d, Val.Null, 10d, default(Val)), 4870750d, J.A((J.N(e_722) * (2.25d - (k_726 * 0.12d))), 0.2d, ((1.35d + (k_726 * 0.22d)) - 0.2d)));
} } }
_ = J.M(s_714, N.add, ref S[822], egg_8(0.38d, 0.1d, 0.9d, default(Val), default(Val), default(Val)), D_716, J.A((J.N(e_722) * 0.42d), 0.35d, (-4.05d)), J.A(0d, (J.N(e_722) * (-0.4d)), 0d));
return default(Val);
}));
_ = J.M(s_714, N.add, ref S[823], egg_8(0.24d, 0.17d, 0.18d, default(Val), default(Val), default(Val)), 3817032d, J.A(0d, 2.2d, 3.22d));
_ = J.M(s_714, N.add, ref S[824], egg_8(0.5d, 0.28d, 0.4d, default(Val), default(Val), default(Val)), 9068648d, J.A(0d, 1.6d, 2.85d));
_ = J.M(s_714, N.add, ref S[825], tube_10(J.A(J.A((-0.95d), 2.5d, 1.35d), J.A((-0.6d), 3.05d, 1.2d), J.A((-0.2d), 3.3d, 1.35d)), J.A(0.02d, 0.06d, 0.02d), 7d, 0d, default(Val)), 13148320d);
{ double k_727 = 0d;
for (; (k_727 < 17d); k_727++) { { double z_728 = (1.3d - (k_727 * 0.21d));
double t_729 = Lib.Sin((k_727 * 5.1d));
_ = J.M(s_714, N.add, ref S[826], tube_10(J.A(J.A(0d, (-0.2d), 0d), J.A(0d, 0.35d, (-0.08d)), J.A((t_729 * 0.05d), (0.62d + ((k_727 % 3d) * 0.22d)), (-0.25d))), J.A(0.17d, 0.12d, 0.01d), 6d, 0d, default(Val)), (J.T((k_727 % 3d)) ? 14217468d : 16777215d), J.A((t_729 * 0.5d), ((3.15d - (Math.Abs((z_728 - 0.5d)) * 0.36d)) - (Math.Abs(t_729) * 0.1d)), z_728), J.A(0d, 0d, ((-t_729) * 0.4d)));
} } }
_ = J.M(s_714, N.mesh, ref S[827], mat_713, b_712);
Val tusks_719 = J.M(J.A((-1d), 1d), N.map, ref S[828], J.F1((_158, e_730) => { Val q_731 = J.New((Val)Sculpt_13);
_ = J.M(q_731, N.add, ref S[829], tube_10(J.A(J.A(0d, 0.2d, 0d), J.A((J.N(e_730) * 0.08d), (-0.6d), 0.16d), J.A((J.N(e_730) * 0.12d), (-1.35d), 0.1d), J.A((J.N(e_730) * 0.05d), (-1.85d), (-0.12d))), J.A(0.2d, 0.19d, 0.13d, 0.015d), 12d, 24d, default(Val)), J.F1((_159, v_732) => J.C(mix_14(I_717, 14203016d), (J.Yn(v_732, ref S[830]) + 0.4d))));
return J.M(q_731, N.mesh, ref S[831], mat_713, b_712, J.A((J.N(e_730) * 0.42d), 1.72d, 3.05d));
}));
return J.O(L17, tusks_719, J.M(J.A((-1d), 1d), N.map, ref S[832], J.F1((_160, e_733) => glowEye_20(b_712, b_712, lidded_21(0.13d, e_733, 0.25d, 0.4d), 10149887d, J.A((J.N(e_733) * 0.46d), 2.6d, 2.95d), (J.N(e_733) * 0.5d)))));
}), J.F2((self161, b_734, mat_735) => { double I_737 = default(double);
double D_738 = default(double);
double R_739 = default(double);
Val head_740 = default(Val);
Val h_741 = default(Val);
Val s_736 = J.New((Val)Sculpt_13);
I_737 = 8160402d;
D_738 = 4080462d;
R_739 = 11036746d;
_ = J.M(s_736, N.add, ref S[833], egg_8(1.15d, 1d, 1.85d, Val.Null, 40d, 3d), I_737, J.A(0d, 2.1d, (-0.1d)));
{ double k_743 = 0d;
for (; (k_743 < 5d); k_743++) { { double z_744 = (1.25d - (k_743 * 0.68d));
_ = J.M(s_736, N.add, ref S[834], egg_8((1.24d - (Math.Abs((k_743 - 2d)) * 0.03d)), 0.62d, 0.42d, J.F2((_162, v_745, u_746) => { if ((J.Zn(u_746, ref S[836]) < 0d)) { _ = J.Set(v_745, N.y, ref S[840], (J.Yn(v_745, ref S[837]) + ((J.Zn(u_746, ref S[838]) * J.Zn(u_746, ref S[839])) * 0.16d)));
}
_ = J.Set(v_745, N.y, ref S[842], Lib.Max(J.Yn(v_745, ref S[841]), (-0.35d)));
return default(Val);
}), 30d, 2.6d), (J.T((k_743 % 2d)) ? D_738 : 5923182d), J.A(0d, 2.68d, z_744), J.A(0.12d, 0d, 0d));
{ double j_747 = (-3d);
for (; (j_747 <= 3d); j_747++) { { _ = J.M(s_736, N.add, ref S[843], egg_8(0.065d, 0.065d, 0.065d, Val.Null, 8d, default(Val)), 13159636d, J.A((Lib.Sin((j_747 * 0.38d)) * 1.2d), (2.72d + (Lib.Cos((j_747 * 0.38d)) * 0.5d)), (z_744 + 0.33d)));
} } }
} } }
_ = J.M(s_736, N.add, ref S[844], egg_8(1d, 0.5d, 1.6d, default(Val), default(Val), default(Val)), D_738, J.A(0d, 1.45d, (-0.1d)));
{ Arr t39 = (kept23 ??= J.It(J.A((-1d), 1d))); for (int it39 = 0; it39 < t39.n; it39++) { Val e_748 = t39.a[it39];
{ { double k_749 = 0d;
for (; (k_749 < 4d); k_749++) { { _ = J.M(s_736, N.add, ref S[845], egg_8(0.05d, 0.3d, 0.1d, Val.Null, 10d, default(Val)), 16747066d, J.A((J.N(e_748) * 1.14d), 1.95d, (0.55d - (k_749 * 0.42d))));
} } }
} } }
_ = J.M(s_736, N.add, ref S[846], tube_10(J.A(J.A(0d, 2.5d, (-1.8d)), J.A(0d, 2.9d, (-2.2d)), J.A(0d, 2.6d, (-2.5d))), J.A(0.14d, 0.12d, 0.06d), 10d, 0d, default(Val)), R_739);
_ = J.M(s_736, N.mesh, ref S[847], mat_735, b_734);
head_740 = grp_19(b_734, J.A(0d, 2.5d, 1.9d));
h_741 = J.New((Val)Sculpt_13);
_ = J.M(h_741, N.add, ref S[848], tube_10(J.A(J.A(0d, 0d, (-0.5d)), J.A(0d, 0.05d, 0.1d)), J.A(0.75d, 0.62d), 18d, 14d, J.F1((_163, t_750) => (Val)((1d + (0.05d * Lib.Sin((J.N(t_750) * 40d))))))), D_738);
_ = J.M(h_741, N.add, ref S[849], egg_8(0.7d, 0.72d, 0.78d, Val.Null, 30d, 2.7d), I_737, J.A(0d, 0.05d, 0.4d));
_ = J.M(h_741, N.add, ref S[850], egg_8(0.5d, 0.4d, 0.52d, Val.Null, 26d, 2.7d), D_738, J.A(0d, (-0.3d), 1.1d));
_ = J.M(h_741, N.add, ref S[851], egg_8(0.78d, 0.16d, 0.6d, Val.Null, 26d, 2.6d), D_738, J.A(0d, 0.62d, 0.45d), J.A(0.22d, 0d, 0d));
_ = J.M(h_741, N.add, ref S[852], egg_8(0.2d, 0.9d, 0.12d, Val.Null, 18d, 2.6d), R_739, J.A(0d, 0.28d, 1.14d), J.A((-0.35d), 0d, 0d));
_ = J.M(h_741, N.pair, ref S[853], J.F1((_164, e_751) => { _ = spiral_22(e_751, 0.98d, 5.2d, 0.4d, 0.8d, R_739, h_741, J.A((J.N(e_751) * 0.5d), 0.6d, 0.15d), J.A(0d, 0d, 0d));
_ = J.M(h_741, N.add, ref S[854], egg_8(0.07d, 0.07d, 0.07d, Val.Null, 8d, default(Val)), 16747066d, J.A((J.N(e_751) * 0.2d), (-0.32d), 1.6d));
{ Arr t40 = (kept24 ??= J.It(J.A(0.2d, (-0.15d)))); for (int it40 = 0; it40 < t40.n; it40++) { Val y_752 = t40.a[it40];
{ _ = J.M(h_741, N.add, ref S[855], egg_8(0.07d, 0.07d, 0.07d, Val.Null, 8d, default(Val)), 13159636d, J.A((J.N(e_751) * 0.7d), (J.N(y_752) - 0.1d), 0.6d));
} } }
return default(Val);
}));
_ = J.M(h_741, N.add, ref S[856], lathe_11(J.A(J.A(0.2d, (-0.03d)), J.A(0.26d, 0d), J.A(0.2d, 0.03d)), default(Val), 28d), 14729328d, J.A(0d, (-0.62d), 1.58d), J.A((Math.PI / 2d), 0d, 0d));
_ = J.M(h_741, N.mesh, ref S[857], mat_735, head_740);
Val legs_742 = J.M(J.A(J.A((-0.75d), (-1.2d)), J.A(0.75d, (-1.2d)), J.A((-0.75d), 1.2d), J.A(0.75d, 1.2d)), N.map, ref S[858], J.F1((_165, p165_0) => { Val x_753 = J.At(p165_0, 0d);
Val z_754 = J.At(p165_0, 1d);
Val g_755 = grp_19(b_734, J.A(x_753, 1.2d, z_754));
Val q_756 = J.New((Val)Sculpt_13);
_ = J.M(q_756, N.add, ref S[859], egg_8(0.42d, 0.45d, 0.45d, default(Val), default(Val), default(Val)), I_737, J.A(0d, 0.05d, 0d));
_ = J.M(q_756, N.add, ref S[860], tube_10(J.A(J.A(0d, 0d, 0d), J.A(0d, (-0.9d), 0d)), J.A(0.25d, 0.22d), 12d, 0d, default(Val)), D_738);
_ = J.M(q_756, N.add, ref S[861], egg_8(0.3d, 0.24d, 0.3d, default(Val), default(Val), default(Val)), R_739, J.A(0d, (-0.5d), 0d));
_ = J.M(q_756, N.add, ref S[862], lathe_11(J.A(J.A(0.01d, (-1.2d)), J.A(0.42d, (-1.18d)), J.A(0.42d, (-1.02d)), J.A(0.26d, (-0.75d))), default(Val), 28d), D_738);
_ = J.M(q_756, N.mesh, ref S[863], mat_735, g_755);
return g_755;
}));
return J.O(L18, head_740, legs_742, J.M(J.A((-1d), 1d), N.map, ref S[864], J.F1((_166, e_757) => glowEye_20(b_734, head_740, lidded_21(0.16d, e_757, 0.3d, 0.4d), 16756816d, J.A((J.N(e_757) * 0.42d), 0.2d, 1.05d), (J.N(e_757) * 0.35d)))));
}), J.F4((self167, mat_758, k_759, n_760, r_761) => { Val s_763 = default(Val);
Val T_764 = default(Val);
double F_765 = default(double);
Val g_762 = (Val)new Three.Group();
s_763 = J.New((Val)Sculpt_13);
T_764 = mix_14(15789256d, 5943488d);
F_765 = 15764074d;
_ = J.M(s_763, N.add, ref S[865], egg_8(J.N(r_761), (J.N(r_761) * 0.88d), (J.N(r_761) * 1.25d), Val.Null, 32d, default(Val)), J.F1((_168, v_766) => { double q_767 = (Lib.Sin((J.Xn(v_766, ref S[866]) * 7d)) * Lib.Sin(((J.Zn(v_766, ref S[867]) * 7d) + (J.Yn(v_766, ref S[868]) * 5d))));
return J.M(J.C(T_764, ((J.Yn(v_766, ref S[869]) / J.N(r_761)) + 0.75d)), N.lerp, ref S[870], C_4((Val)(2779784d)), ((J.Yn(v_766, ref S[872]) > 0d) ? (Lib.Max(0d, q_767) * 0.45d) : 0d));
}));
{ double i_768 = 0d;
for (; (i_768 < (J.T(k_759) ? 3d : 0d)); i_768++) { { _ = J.M(s_763, N.add, ref S[873], blade_12((Val)(((1.5d * (1d - ((J.N(k_759) / J.N(n_760)) * 0.45d))) - (i_768 * 0.2d))), 0.75d, (-0.35d), 0.35d), (J.T(i_768) ? 16035978d : F_765), J.A(0d, (J.N(r_761) * 0.72d), ((1d - i_768) * 0.55d)), J.A((-0.45d), ((Math.PI / 2d) * 0d), 0d), J.A(0.35d, 1d, 1.6d));
} } }
if (J.Eq(k_759, (Val)(2d))) { _ = J.M(s_763, N.pair, ref S[874], J.F1((_169, e_769) => { { double i_770 = 0d;
for (; (i_770 < 5d); i_770++) { { _ = J.M(s_763, N.add, ref S[875], blade_12((Val)((1.9d - (i_770 * 0.24d))), 0.55d, 0.15d, 0.35d), (J.T((i_770 % 2d)) ? 16035978d : F_765), J.A(((J.N(e_769) * J.N(r_761)) * 0.75d), (-0.1d), (0.2d - (i_770 * 0.16d))), J.A(((-0.35d) - (i_770 * 0.24d)), 0d, ((-J.N(e_769)) * 1.65d)));
} } }
return default(Val);
}));
}
if (J.Eq(k_759, (Val)((J.N(n_760) - 1d)))) { _ = J.M(s_763, N.pair, ref S[876], J.F1((_170, e_771) => { { double i_772 = 0d;
for (; (i_772 < 4d); i_772++) { { _ = J.M(s_763, N.add, ref S[877], blade_12((Val)((2.2d - (i_772 * 0.3d))), 0.6d, 0.1d, 0.35d), (J.T((i_772 % 2d)) ? 16035978d : F_765), J.A((J.N(e_771) * 0.1d), 0d, (-J.N(r_761))), J.A(((-Math.PI) / 2d), 0d, (J.N(e_771) * (0.25d + (i_772 * 0.3d)))));
} } }
return default(Val);
}));
}
if (J.Eq(k_759, (Val)(0d))) { _ = J.M(s_763, N.add, ref S[878], egg_8(1.05d, 0.62d, 1.35d, Val.Null, 30d, 2.4d), J.M(J.C(T_764, 0.95d), N.getHex, ref S[879]), J.A(0d, 0.12d, 1.35d));
_ = J.M(s_763, N.add, ref S[880], egg_8(0.95d, 0.3d, 1.2d, Val.Null, 28d, 2.4d), 15262908d, J.A(0d, (-0.62d), 1.2d), J.A(0.16d, 0d, 0d));
_ = J.M(s_763, N.add, ref S[881], egg_8(0.85d, 0.16d, 1.1d, default(Val), default(Val), default(Val)), 11029072d, J.A(0d, (-0.36d), 1.25d), J.A(0.08d, 0d, 0d));
_ = J.M(s_763, N.pair, ref S[882], J.F1((_171, e_773) => { { double i_774 = 0d;
for (; (i_774 < 6d); i_774++) { { _ = J.M(s_763, N.add, ref S[883], tube_10(J.A(J.A(0d, 0d, 0d), J.A(0d, (-0.3d), 0.03d)), J.A(0.085d, 0.01d), 6d, 0d, default(Val)), 16775920d, J.A((J.N(e_773) * (0.92d - ((i_774 * i_774) * 0.022d))), (-0.24d), (1.1d + (i_774 * 0.27d))));
} } }
_ = J.M(s_763, N.add, ref S[884], egg_8(0.14d, 0.1d, 0.12d, default(Val), default(Val), default(Val)), 2775664d, J.A((J.N(e_773) * 0.3d), 0.48d, 2.5d));
_ = J.M(s_763, N.add, ref S[885], tube_10(J.A(J.A((J.N(e_773) * 0.3d), 0.85d, 1.6d), J.A((J.N(e_773) * 0.72d), 0.98d, 1.3d), J.A((J.N(e_773) * 0.98d), 0.75d, 0.75d)), J.A(0.1d, 0.18d, 0.08d), 10d, 0d, default(Val)), 2779784d);
_ = J.M(s_763, N.add, ref S[886], tube_10(J.A(J.A((J.N(e_773) * 0.6d), 0.95d, 0.4d), J.A((J.N(e_773) * 0.95d), 1.7d, (-0.3d)), J.A((J.N(e_773) * 0.85d), 2.1d, (-1.3d))), J.A(0.24d, 0.16d, 0.01d), 12d, 0d, default(Val)), 16050372d);
{ double i_775 = 0d;
for (; (i_775 < 5d); i_775++) { { _ = J.M(s_763, N.add, ref S[887], blade_12((Val)((1.35d - (i_775 * 0.12d))), 0.5d, 0.2d, 0.35d), (J.T((i_775 % 2d)) ? 16035978d : F_765), J.A((J.N(e_773) * 1.2d), (0.35d - (i_775 * 0.24d)), 0.1d), J.A((-0.7d), 0d, ((-J.N(e_773)) * (0.9d + (i_775 * 0.35d)))));
} } }
_ = J.M(s_763, N.add, ref S[888], tube_10(J.A(J.A((J.N(e_773) * 0.75d), (-0.1d), 2.3d), J.A((J.N(e_773) * 1.4d), (-0.3d), 2.6d), J.A((J.N(e_773) * 1.8d), (-0.9d), 2d)), J.A(0.07d, 0.05d, 0.01d), 7d, 0d, default(Val)), F_765);
return default(Val);
}));
{ double i_776 = 0d;
for (; (i_776 < 4d); i_776++) { { _ = J.M(s_763, N.add, ref S[889], blade_12((Val)(1d), 0.5d, (-0.3d), 0.35d), F_765, J.A(0d, 1.05d, (0.5d - (i_776 * 0.4d))), J.A((-0.7d), 0d, 0d), J.A(0.35d, 1d, 1.4d));
} } }
}
_ = J.M(s_763, N.mesh, ref S[890], mat_758, g_762);
if (J.Eq(k_759, (Val)(0d))) { { Arr t41 = (kept25 ??= J.It(J.A((-1d), 1d))); for (int it41 = 0; it41 < t41.n; it41++) { Val e_777 = t41.a[it41];
{ _ = glowEye_20(g_762, g_762, lidded_21(0.24d, e_777, 0.3d, 0.35d), 16773792d, J.A((J.N(e_777) * 0.82d), 0.62d, 1.42d), (J.N(e_777) * 0.75d));
} } }
}
return g_762;
}), J.F3((self172, b_778, strawM_779, sackM_780) => { double wood_781 = default(double);
Val w_783 = default(Val);
Val Y_784 = default(Val);
Val st_785 = default(Val);
Val k_786 = default(Val);
Val J_787 = default(Val);
wood_781 = 9069122d;
Val woodM_782 = skin_7(default(Val));
w_783 = J.New((Val)Sculpt_13);
Y_784 = J.F1((_173, u_788) => J.C(mix_14(12101752d, 16777215d), ((J.Yn(u_788, ref S[891]) * 0.4d) + 0.65d)));
_ = J.M(w_783, N.add, ref S[892], tube_10(J.A(J.A(0d, 0d, 0d), J.A(0.06d, 1.6d, 0d), J.A(0d, 3.2d, 0d)), J.A(0.3d, 0.24d, 0.24d), 9d, 0d, default(Val)), wood_781);
_ = J.M(w_783, N.add, ref S[893], tube_10(J.A(J.A((-2.7d), 4.95d, 0d), J.A(0d, 5.1d, 0d), J.A(2.7d, 4.95d, 0d)), J.A(0.15d, 0.17d, 0.15d), 9d, 0d, default(Val)), wood_781);
_ = J.M(w_783, N.pair, ref S[894], J.F1((_174, e_789) => { { double k_790 = 0d;
for (; (k_790 < 4d); k_790++) { { _ = J.M(w_783, N.add, ref S[895], tube_10(J.A(J.A(0d, 0d, 0d), J.A((J.N(e_789) * 0.45d), ((k_790 - 1.5d) * 0.28d), 0.1d), J.A((J.N(e_789) * 0.9d), (((k_790 - 1.5d) * 0.42d) - 0.12d), 0.25d)), J.A(0.075d, 0.06d, 0.02d), 6d, 0d, default(Val)), wood_781, J.A((J.N(e_789) * 2.7d), 4.95d, 0d));
} } }
return default(Val);
}));
_ = J.M(w_783, N.add, ref S[896], lathe_11(J.A(J.A(0.75d, 0.1d), J.A(2.1d, (-0.08d)), J.A(2.2d, 0d), J.A(2.1d, 0.08d), J.A(1d, 0.22d), J.A(0.85d, 0.8d), J.A(0.55d, 1.45d), J.A(0.12d, 1.9d), J.A(0.01d, 1.9d)), J.F2((_175, v_791, a_792) => { double r_793 = Lib.Hypot(J.Xn(v_791, ref S[897]), J.Zn(v_791, ref S[898]));
if ((r_793 > 1d)) { _ = J.Set(v_791, N.y, ref S[900], (J.Yn(v_791, ref S[899]) + ((Lib.Sin(((J.N(a_792) * 3d) + 1d)) * 0.2d) * (r_793 - 1d))));
}
if ((J.Yn(v_791, ref S[902]) > 0.8d)) { _ = J.Set(v_791, N.x, ref S[905], (J.Xn(v_791, ref S[903]) + ((J.Yn(v_791, ref S[904]) - 0.8d) * 0.4d)));
}
return default(Val);
}), 48d), J.F1((_176, v_794) => ((((J.Yn(v_794, ref S[907]) > 0.2d) && (J.Yn(v_794, ref S[909]) < 0.52d)) && (Lib.Hypot(J.Xn(v_794, ref S[912]), J.Zn(v_794, ref S[913])) > 0.8d)) ? C_4((Val)(12077114d)) : C_4((Val)(6179382d)))), J.A(0d, 6.7d, 0d), J.A((-0.08d), 0d, 0.1d));
_ = J.M(w_783, N.add, ref S[914], blade_12((Val)(0.9d), 0.3d, 0.3d, 0.35d), 15790320d, J.A(0.85d, 7d, 0.3d), J.A(0d, 0d, (-0.5d)));
_ = J.M(w_783, N.mesh, ref S[915], woodM_782, b_778);
st_785 = J.New((Val)Sculpt_13);
_ = J.M(st_785, N.add, ref S[916], egg_8(1.1d, 1.5d, 1d, default(Val), default(Val), default(Val)), 11049064d, J.A(0d, 2.3d, 0d));
{ double k_795 = 0d;
for (; (k_795 < 4d); k_795++) { { _ = J.MN(st_785, N.shag, ref S[917], J.L(J.A(0d, (3.2d - (k_795 * 0.5d)), 0d), J.A((0.95d + (k_795 * 0.15d)), 0.5d, (0.9d + (k_795 * 0.14d))), 110d, 1.5d, 0.1d, Y_784, 0.92d, J.F1((_177, u_796) => (Val)((J.Yn(u_796, ref S[919]) < 0.5d))), (k_795 + 1d)));
} } }
_ = J.MN(st_785, N.shag, ref S[920], J.L(J.A(0d, 5.25d, 0d), J.A(0.75d, 0.25d, 0.7d), 80d, 0.6d, 0.07d, Y_784, 0.6d));
_ = J.M(st_785, N.pair, ref S[921], J.F1((_178, e_797) => J.MN(st_785, N.shag, ref S[922], J.L(J.A((J.N(e_797) * 2.45d), 4.95d, 0d), J.A(0.34d, 0.34d, 0.34d), 60d, 0.85d, 0.07d, Y_784, 0.5d))));
_ = J.MN(st_785, N.shag, ref S[923], J.L(J.A(0d, 6.55d, 0d), J.A(0.92d, 0.3d, 0.9d), 70d, 0.8d, 0.07d, Y_784, 0.85d, J.F1((_179, u_798) => (Val)((J.Zn(u_798, ref S[925]) < 0.55d)))));
_ = J.M(st_785, N.mesh, ref S[926], strawM_779, b_778);
k_786 = J.New((Val)Sculpt_13);
J_787 = mix_14(10126440d, 15785144d);
_ = J.M(k_786, N.add, ref S[927], lathe_11(J.A(J.A(1.25d, 3d), J.A(1.35d, 3.2d), J.A(1.2d, 4.2d), J.A(1.15d, 4.9d), J.A(0.7d, 5.25d), J.A(0.4d, 5.35d)), J.F3((_180, v_799, a_800, t_801) => { double q_802 = (1d + ((0.04d * Lib.Sin((J.N(a_800) * 8d))) * (1d - J.N(t_801))));
_ = J.Set(v_799, N.x, ref S[929], (J.Xn(v_799, ref S[928]) * q_802));
_ = J.Set(v_799, N.z, ref S[931], (J.Zn(v_799, ref S[930]) * q_802));
_ = J.Set(v_799, N.y, ref S[933], (J.Yn(v_799, ref S[932]) + ((Math.Pow((1d - J.N(t_801)), 4d) * Lib.Sin((J.N(a_800) * 9d))) * 0.16d)));
return default(Val);
}), 54d), J.F1((_181, v_803) => J.C(J_787, ((J.Yn(v_803, ref S[934]) - 3d) * 0.4d))));
_ = J.M(k_786, N.pair, ref S[935], J.F1((_182, e_804) => { _ = J.M(k_786, N.add, ref S[936], tube_10(J.A(J.A((J.N(e_804) * 0.9d), 5d, 0d), J.A((J.N(e_804) * 1.7d), 4.98d, 0d), J.A((J.N(e_804) * 2.4d), 4.9d, 0d)), J.A(0.48d, 0.46d, 0.5d), 16d, 0d, default(Val)), J.M(J.C(J_787, 0.75d), N.getHex, ref S[937]));
_ = J.M(k_786, N.add, ref S[938], egg_8(0.3d, 0.34d, 0.06d, Val.Null, 12d, 4d), ((J.N(e_804) > 0d) ? 12081738d : 5929626d), J.A((J.N(e_804) * 0.5d), 3.7d, 1.2d), J.A(0d, (J.N(e_804) * 0.35d), (J.N(e_804) * 0.2d)));
return default(Val);
}));
_ = J.M(k_786, N.add, ref S[939], egg_8(0.98d, 0.95d, 0.92d, J.F2((_183, v_805, u_806) => { double a_807 = Lib.Atan2(J.Xn(u_806, ref S[940]), J.Zn(u_806, ref S[941]));
if ((J.Yn(u_806, ref S[943]) < (-0.4d))) { double q_808 = (1d + (0.08d * Lib.Sin((a_807 * 10d))));
_ = J.Set(v_805, N.x, ref S[945], (J.Xn(v_805, ref S[944]) * q_808));
_ = J.Set(v_805, N.z, ref S[947], (J.Zn(v_805, ref S[946]) * q_808));
}
return default(Val);
}), 40d, default(Val)), J.M(J.C(J_787, 0.85d), N.getHex, ref S[948]), J.A(0d, 6.05d, 0d));
_ = J.M(k_786, N.add, ref S[949], tube_10(J.M((Val)J.A0().AddAll(Lib.Array(9d)), N.map, ref S[950], J.F2((_184, __809, i_810) => J.A(((J.N(i_810) - 4d) * 0.14d), ((5.66d - (Math.Abs((J.N(i_810) % 2d)) * 0.09d)) - ((1d - Math.Pow(((J.N(i_810) - 4d) / 4d), 2d)) * 0.1d)), (0.82d + ((1d - Math.Pow(((J.N(i_810) - 4d) / 4d), 2d)) * 0.12d))))), J.A(0.03d, 0.03d), 6d, 30d, default(Val)), 3811872d);
_ = J.M(k_786, N.add, ref S[951], tube_10(J.A(J.A(0d, 6.02d, 0.85d), J.A(0.04d, 5.98d, 1.2d), J.A((-0.02d), 6.05d, 1.5d)), J.A(0.13d, 0.09d, 0.02d), 9d, 0d, default(Val)), 15237690d);
_ = J.M(k_786, N.pair, ref S[952], J.F1((_185, e_811) => J.M(k_786, N.add, ref S[953], egg_8(0.27d, 0.27d, 0.07d, Val.Null, 16d, default(Val)), 3811872d, J.A((J.N(e_811) * 0.37d), 6.25d, 0.82d), J.A((-0.1d), (J.N(e_811) * 0.35d), 0d))));
_ = J.M(k_786, N.mesh, ref S[954], sackM_780, b_778);
{ Arr t42 = (kept26 ??= J.It(J.A((-1d), 1d))); for (int it42 = 0; it42 < t42.n; it42++) { Val e_812 = t42.a[it42];
{ _ = glowEye_20(b_778, b_778, lidded_21(0.19d, e_812, 0.3d, 0.35d), 16752704d, J.A((J.N(e_812) * 0.38d), 6.24d, 0.88d), (J.N(e_812) * 0.35d));
} } }
return default(Val);
}), J.F3((self186, w_813, ball_814, bellyM_815) => { Val A_816 = default(Val);
double K_817 = default(double);
Val s_820 = default(Val);
A_816 = mix_14(7236194d, 13156524d);
K_817 = 13146742d;
double M_818 = 8034890d;
Val mat_819 = skin_7(J.O(L7, 3d));
s_820 = J.New((Val)Sculpt_13);
_ = J.M(s_820, N.add, ref S[955], egg_8(1.75d, 1.7d, 2.3d, J.F1((_187, v_823) => { if ((J.Yn(v_823, ref S[957]) < 0d)) { _ = J.Set(v_823, N.y, ref S[959], (J.Yn(v_823, ref S[958]) * 0.25d));
}
return default(Val);
}), 36d, default(Val)), J.M(J.C(A_816, 0.2d), N.getHex, ref S[960]), J.A(0d, 0.6d, 0d));
{ double k_824 = 0d;
for (; (k_824 < 7d); k_824++) { { double r_826 = default(double);
double t_825 = ((k_824 - 3d) / 3d);
r_826 = (1.92d * Math.Sqrt((1d - ((t_825 * t_825) * 0.62d))));
_ = J.M(s_820, N.add, ref S[961], egg_8(r_826, r_826, 0.52d, J.F1((_188, v_827) => { if ((J.Yn(v_827, ref S[963]) < (-0.05d))) { _ = J.Set(v_827, N.y, ref S[964], (-0.05d));
}
double a_828 = Lib.Atan2(J.Xn(v_827, ref S[965]), J.Yn(v_827, ref S[966]));
_ = J.Set(v_827, N.x, ref S[968], (J.Xn(v_827, ref S[967]) * (1d + (0.025d * Lib.Cos((a_828 * 14d))))));
_ = J.Set(v_827, N.y, ref S[970], (J.Yn(v_827, ref S[969]) * (1d + (0.025d * Lib.Cos((a_828 * 14d))))));
return default(Val);
}), 40d, default(Val)), J.F1((_189, v_829) => J.C(A_816, ((0.3d + ((J.Yn(v_829, ref S[971]) / r_826) * 0.45d)) + (0.14d * Lib.Cos((Lib.Atan2(J.Xn(v_829, ref S[972]), J.Yn(v_829, ref S[973])) * 14d)))))), J.A(0d, 0.6d, (t_825 * 1.95d)), J.A((t_825 * 0.45d), 0d, 0d));
} } }
{ double k_830 = 0d;
for (; (k_830 < 5d); k_830++) { { _ = J.M(s_820, N.add, ref S[974], egg_8((0.34d + ((k_830 % 2d) * 0.16d)), 0.12d, 0.3d, default(Val), default(Val), default(Val)), M_818, J.A((Lib.Sin((k_830 * 2.2d)) * 0.8d), (2.25d - ((k_830 % 3d) * 0.12d)), ((k_830 - 2d) * 0.55d)), J.A(((k_830 - 2d) * 0.15d), 0d, ((-Lib.Sin((k_830 * 2.2d))) * 0.45d)));
} } }
_ = J.M(s_820, N.add, ref S[975], tube_10(J.A(J.A(0d, 0.85d, 1.7d), J.A(0d, 0.95d, 2.3d), J.A(0d, 0.78d, 2.9d), J.A(0d, 0.66d, 3.35d)), J.A(0.75d, 0.6d, 0.38d, 0.2d), 18d, 0d, default(Val)), K_817);
_ = J.M(s_820, N.add, ref S[976], egg_8(0.17d, 0.14d, 0.13d, default(Val), default(Val), default(Val)), 3810848d, J.A(0d, 0.72d, 3.42d));
_ = J.M(s_820, N.add, ref S[977], egg_8(0.52d, 0.16d, 0.62d, default(Val), default(Val), default(Val)), J.M(J.C(A_816, 0.7d), N.getHex, ref S[978]), J.A(0d, 1.42d, 2.3d), J.A(0.28d, 0d, 0d));
_ = J.M(s_820, N.pair, ref S[979], J.F1((_190, e_831) => { _ = J.M(s_820, N.add, ref S[980], egg_8(0.17d, 0.42d, 0.09d, default(Val), default(Val), default(Val)), K_817, J.A((J.N(e_831) * 0.46d), 1.72d, 2d), J.A((-0.35d), 0d, (J.N(e_831) * (-0.35d))));
_ = J.M(s_820, N.add, ref S[981], egg_8(0.1d, 0.3d, 0.06d, default(Val), default(Val), default(Val)), 15251616d, J.A((J.N(e_831) * 0.46d), 1.71d, 2.08d), J.A((-0.35d), 0d, (J.N(e_831) * (-0.35d))));
_ = J.M(s_820, N.add, ref S[982], egg_8(0.16d, 0.05d, 0.12d, default(Val), default(Val), default(Val)), 9070672d, J.A((J.N(e_831) * 0.36d), 1.27d, 2.68d), J.A(0.3d, (J.N(e_831) * 0.5d), (J.N(e_831) * (-0.35d))));
{ Arr t43 = (kept27 ??= J.It(J.A((-1.1d), 1.15d))); for (int it43 = 0; it43 < t43.n; it43++) { Val z_832 = t43.a[it43];
{ _ = J.M(s_820, N.add, ref S[983], tube_10(J.A(J.A((J.N(e_831) * 1.15d), 0.75d, z_832), J.A((J.N(e_831) * 1.42d), 0.4d, J.Add(z_832, (Val)(0.05d))), J.A((J.N(e_831) * 1.42d), 0.12d, J.Add(z_832, (Val)(0.12d)))), J.A(0.42d, 0.34d, 0.34d), 12d, 0d, default(Val)), K_817);
{ double k_833 = (-1d);
for (; (k_833 <= 1d); k_833++) { { _ = J.M(s_820, N.add, ref S[984], tube_10(J.A(J.A(0d, 0.05d, 0d), J.A(0d, 0.04d, 0.24d), J.A(0d, (-0.06d), 0.42d)), J.A(0.1d, 0.09d, 0.01d), 7d, 0d, default(Val)), 15787212d, J.A(((J.N(e_831) * 1.42d) + (k_833 * 0.18d)), 0.12d, J.Add(z_832, (Val)(0.3d))));
} } }
} } }
return default(Val);
}));
_ = J.M(s_820, N.add, ref S[985], tube_10(J.A(J.A(0d, 0.75d, (-1.9d)), J.A(0d, 0.6d, (-2.6d)), J.A(0.15d, 0.45d, (-3.3d)), J.A(0.45d, 0.5d, (-3.8d))), J.A(0.5d, 0.36d, 0.22d, 0.03d), 14d, 40d, J.F1((_191, t_834) => (Val)((1d + (0.1d * Lib.Sin((J.N(t_834) * 50d))))))), J.M(J.C(A_816, 0.6d), N.getHex, ref S[986]));
_ = J.M(s_820, N.mesh, ref S[987], mat_819, w_813);
Val be_821 = (Val)new Three.Mesh(egg_8(1.6d, 0.5d, 2d, default(Val), default(Val), default(Val)), bellyM_815);
_ = J.Set(J.Get(be_821, N.position, ref S[989]), N.y, ref S[990], 0.48d);
_ = J.Set(J.Get(be_821, N.userData, ref S[992]), N.crisp, ref S[993], true);
_ = J.M(w_813, N.add, ref S[994], be_821);
{ Arr t46 = (kept28 ??= J.It(J.A((-1d), 1d))); for (int it46 = 0; it46 < t46.n; it46++) { Val e_835 = t46.a[it46];
{ _ = glowEye_20(w_813, w_813, lidded_21(0.13d, e_835, 0.3d, 0.35d), 16760928d, J.A((J.N(e_835) * 0.38d), 1.12d, 2.76d), (J.N(e_835) * 0.6d));
} } }
Val b_822 = J.New((Val)Sculpt_13);
{ double k_836 = 0d;
for (; (k_836 < 9d); k_836++) { { double a_837 = ((k_836 / 9d) * Math.PI);
_ = J.M(b_822, N.add, ref S[995], egg_8(1.93d, 1.93d, 0.42d, J.F1((_192, v_838) => { double q_839 = Lib.Atan2(J.Xn(v_838, ref S[996]), J.Yn(v_838, ref S[997]));
_ = J.Set(v_838, N.x, ref S[999], (J.Xn(v_838, ref S[998]) * (1d + (0.02d * Lib.Cos((q_839 * 14d))))));
_ = J.Set(v_838, N.y, ref S[1001], (J.Yn(v_838, ref S[1000]) * (1d + (0.02d * Lib.Cos((q_839 * 14d))))));
return default(Val);
}), 34d, default(Val)), J.F1((_193, v_840) => J.C(A_816, ((0.5d + (0.2d * Lib.Cos((Lib.Atan2(J.Xn(v_840, ref S[1002]), J.Yn(v_840, ref S[1003])) * 14d)))) + (J.Zn(v_840, ref S[1004]) * 0.3d)))), J.A(0d, 0d, 0d), J.A(0d, a_837, 0d));
} } }
{ double k_841 = 0d;
for (; (k_841 < 5d); k_841++) { { double y_842 = (0.5d - (k_841 * 0.2d));
double a_843 = (k_841 * 2.4d);
double h_844 = Math.Sqrt((1d - (y_842 * y_842)));
Val o_845 = (Val)new Three.Object3D();
_ = J.M(J.Get(o_845, N.position, ref S[1005]), N.set, ref S[1006], ((Lib.Cos(a_843) * h_844) * 1.9d), (y_842 * 1.9d), ((Lib.Sin(a_843) * h_844) * 1.9d));
_ = J.M(o_845, N.lookAt, ref S[1007], 0d, 0d, 0d);
_ = J.M(o_845, N.updateMatrix, ref S[1008]);
_ = J.M(b_822, N.put, ref S[1009], egg_8(0.4d, 0.34d, 0.12d, default(Val), default(Val), default(Val)), M_818, J.Get(o_845, N.matrix, ref S[1010]));
} } }
_ = J.M(b_822, N.mesh, ref S[1011], mat_819, ball_814);
return default(Val);
}), J.F2((self194, g_846, iceMat_847) => { Val s_848 = default(Val);
Val R_849 = default(Val);
Val q_854 = default(Val);
Val Q_855 = default(Val);
s_848 = J.New((Val)Sculpt_13);
R_849 = mix_14(5004404d, 11058384d);
Val lump_850(Val k_857) => J.F2((_196, v_858, u_859) => { _ = J.M(v_858, N.multiplyScalar, ref S[1012], ((1d + ((0.05d * Lib.Sin(J.N(J.Add((Val)((J.Xn(u_859, ref S[1013]) * 5d)), k_857)))) * Lib.Sin(((J.Yn(u_859, ref S[1014]) * 6d) + (J.N(k_857) * 2d))))) + (0.03d * Lib.Sin(J.N(J.Add((Val)((J.Zn(u_859, ref S[1015]) * 9d)), k_857))))));
return default(Val);
});
Val add_851(Val r_860, Val p_861, Val k_862, Val c_863, Val rot_864) => J.M(s_848, N.add, ref S[1016], J.CSN(egg_8_v, default(Val), J.A0().AddAll(r_860).Add(lump_850(k_862)).Add(26d).Add(2.6d)), (J.NN(out Val t47, c_863) ? t47 : J.F1((_198, v_865) => J.C(R_849, (((J.Yn(v_865, ref S[1017]) / J.N(J.At(r_860, 1d))) * 0.4d) + 0.45d)))), p_861, rot_864);
_ = add_851(J.A(1.55d, 1.45d, 1.15d), J.A(0d, 3.35d, 0d), (Val)(1d), default(Val), default(Val));
_ = add_851(J.A(1.05d, 0.6d, 0.9d), J.A(0d, 2.1d, 0d), (Val)(4d), default(Val), default(Val));
_ = add_851(J.A(0.72d, 0.74d, 0.7d), J.A(0d, 5.05d, 0.25d), (Val)(2d), default(Val), default(Val));
_ = add_851(J.A(0.8d, 0.2d, 0.42d), J.A(0d, 5.42d, 0.6d), (Val)(3d), (Val)(6320780d), J.A(0.25d, 0d, 0d));
_ = J.M(s_848, N.add, ref S[1018], egg_8(0.17d, 0.2d, 0.2d, default(Val), default(Val), default(Val)), 10137798d, J.A(0d, 4.98d, 0.96d));
_ = J.M(s_848, N.pair, ref S[1019], J.F1((_199, e_866) => { _ = add_851(J.A(0.8d, 0.62d, 0.72d), J.A((J.N(e_866) * 1.62d), 4.25d, 0d), J.Add((Val)(5d), e_866), Val.Null, J.A(0d, 0d, (J.N(e_866) * (-0.3d))));
_ = add_851(J.A(0.48d, 0.85d, 0.5d), J.A((J.N(e_866) * 2.05d), 3.2d, 0.1d), J.Add((Val)(7d), e_866), default(Val), default(Val));
_ = add_851(J.A(0.66d, 0.72d, 0.62d), J.A((J.N(e_866) * 2.1d), 2.2d, 0.35d), J.Add((Val)(9d), e_866), default(Val), default(Val));
{ double k_867 = 0d;
for (; (k_867 < 3d); k_867++) { { _ = J.M(s_848, N.add, ref S[1020], egg_8(0.2d, 0.32d, 0.22d, Val.Null, 14d, 2.6d), 8558254d, J.A(((J.N(e_866) * 2.1d) + ((k_867 - 1d) * 0.36d)), 1.62d, 0.6d), J.A(0.3d, 0d, 0d));
} } }
_ = add_851(J.A(0.62d, 0.95d, 0.62d), J.A((J.N(e_866) * 0.85d), 1.15d, 0d), J.Add((Val)(11d), e_866), default(Val), default(Val));
_ = add_851(J.A(0.78d, 0.34d, 0.95d), J.A((J.N(e_866) * 0.88d), 0.28d, 0.2d), J.Add((Val)(13d), e_866), default(Val), default(Val));
return default(Val);
}));
_ = J.MN(s_848, N.shag, ref S[1021], J.L(J.A(0d, 4.72d, 0.55d), J.A(0.55d, 0.3d, 0.42d), 90d, 1.5d, 0.12d, 15792895d, 0.95d, J.F1((_200, u_868) => (Val)(((J.Yn(u_868, ref S[1023]) < 0.2d) && (J.Zn(u_868, ref S[1025]) > (-0.1d)))))));
_ = J.M(s_848, N.add, ref S[1026], egg_8(0.4d, 0.05d, 0.05d, default(Val), default(Val), default(Val)), 2765896d, J.A(0d, 4.72d, 0.96d));
Val inner_852 = J.M(s_848, N.mesh, ref S[1027], skin_7(default(Val)), g_846);
Val shell_853 = grp_19(g_846, default(Val));
q_854 = J.New((Val)Sculpt_13);
Q_855 = J.A(12577023d, 15005951d, 10147064d);
Val put_856(double r_869, double h_870, Val p_871, Val rot_872, double k_873) => J.M(q_854, N.add, ref S[1028], shard_23(r_869, h_870, 0.32d), J.At(Q_855, (k_873 % 3d)), p_871, rot_872);
{ double k_874 = 0d;
for (; (k_874 < 13d); k_874++) { { double a_875 = ((k_874 / 13d) * TAU_5);
double y_876 = (2.9d + (((k_874 * 5d) % 4d) * 0.42d));
_ = put_856((0.34d + ((k_874 % 3d) * 0.1d)), (1.5d + (((k_874 * 3d) % 4d) * 0.34d)), J.A((Lib.Sin(a_875) * 1.15d), y_876, (Lib.Cos(a_875) * 0.85d)), J.A((Lib.Cos(a_875) * 1d), 0d, ((-Lib.Sin(a_875)) * 1d)), k_874);
} } }
_ = J.M(q_854, N.pair, ref S[1029], J.F1((_202, e_877) => { { double k_878 = 0d;
for (; (k_878 < 4d); k_878++) { { _ = put_856(0.3d, (1.9d - (k_878 * 0.3d)), J.A((J.N(e_877) * (1.5d + (k_878 * 0.16d))), (4.5d - (k_878 * 0.1d)), (0.25d - (k_878 * 0.22d))), J.A(((-0.3d) + (k_878 * 0.05d)), 0d, (J.N(e_877) * ((-0.35d) - (k_878 * 0.26d)))), k_878);
} } }
{ double k_879 = 0d;
for (; (k_879 < 3d); k_879++) { { _ = put_856(0.22d, 1d, J.A((J.N(e_877) * 2.3d), (2.3d + (k_879 * 0.45d)), 0.1d), J.A(0d, 0d, (J.N(e_877) * ((-1.1d) + (k_879 * 0.1d)))), k_879);
} } }
_ = put_856(0.26d, 0.9d, J.A((J.N(e_877) * 0.95d), 1.5d, 0.45d), J.A(1.1d, 0d, 0d), 1d);
return default(Val);
}));
{ double k_880 = (-2d);
for (; (k_880 <= 2d); k_880++) { { _ = put_856(0.2d, (1.5d - (Math.Abs(k_880) * 0.32d)), J.A((k_880 * 0.27d), 5.5d, 0.25d), J.A((-0.12d), 0d, ((-k_880) * 0.22d)), (k_880 + 2d));
} } }
_ = J.M(q_854, N.mesh, ref S[1030], iceMat_847, shell_853);
return J.O(L19, inner_852, shell_853, J.M(J.A((-1d), 1d), N.map, ref S[1031], J.F1((_203, e_881) => glowEye_20(g_846, g_846, lidded_21(0.17d, e_881, 0.25d, 0.4d), 10158056d, J.A((J.N(e_881) * 0.32d), 5.14d, 0.86d), (J.N(e_881) * 0.3d)))));
}), J.F2((self204, g_882, mat_883) => { Val T_885 = default(Val);
Val st_887 = default(Val);
Val P_890 = default(Val);
Val s_884 = J.New((Val)Sculpt_13);
T_885 = mix_14(2902562d, 5933624d);
Val R_886 = rnd_6((Val)(9d));
_ = J.M(s_884, N.add, ref S[1032], egg_8(2.7d, 2.1d, 2.7d, J.F2((_205, v_893, u_894) => { if ((J.Yn(v_893, ref S[1034]) < 0d)) { _ = J.Set(v_893, N.y, ref S[1036], (J.Yn(v_893, ref S[1035]) * 0.1d));
}
_ = J.M(v_893, N.multiplyScalar, ref S[1037], (1d + ((0.05d * Lib.Sin((J.Xn(u_894, ref S[1038]) * 7d))) * Lib.Sin((J.Zn(u_894, ref S[1039]) * 6d)))));
return default(Val);
}), 30d, default(Val)), J.F1((_206, v_895) => J.C(T_885, (J.Yn(v_895, ref S[1040]) * 0.35d))));
{ double k_896 = 0d;
for (; (k_896 < 15d); k_896++) { { double a_897 = ((k_896 / 15d) * TAU_5);
double b_898 = ((a_897 + 0.9d) + (J.N(J.C(R_886)) * 0.8d));
double h_899 = (1.5d + (J.N(J.C(R_886)) * 1.5d));
Val pts_900 = J.A(J.A((Lib.Sin(a_897) * 3.1d), 0d, (Lib.Cos(a_897) * 3.1d)), J.A((Lib.Sin(((a_897 + b_898) / 2d)) * 2.95d), (h_899 * 0.85d), (Lib.Cos(((a_897 + b_898) / 2d)) * 2.95d)), J.A((Lib.Sin(b_898) * 2.1d), (h_899 + 0.35d), (Lib.Cos(b_898) * 2.1d)), J.A((Lib.Sin((b_898 + 0.6d)) * 1d), (h_899 + 0.5d), (Lib.Cos((b_898 + 0.6d)) * 1d)));
Val cv_901 = (Val)new Three.CatmullRomCurve3(J.M(pts_900, N.map, ref S[1041], J.F1((_207, q_902) => J.CSN(V_3_v, default(Val), J.A0().AddAll(q_902)))));
_ = J.M(s_884, N.add, ref S[1042], tube_10(pts_900, J.A(0.24d, 0.22d, 0.17d, 0.08d), 9d, 22d, default(Val)), (J.T((k_896 % 3d)) ? 5913156d : 4872752d));
{ double j_903 = 0d;
for (; (j_903 < 6d); j_903++) { { Val c_904 = J.M(cv_901, N.getPoint, ref S[1043], (0.08d + (j_903 * 0.15d)));
Val n_905 = J.M(V_3(J.X(c_904, ref S[1044]), (Val)(1.2d), J.Z(c_904, ref S[1045])), N.normalize, ref S[1046]);
Val o_906 = (Val)new Three.Object3D();
_ = J.M(J.Get(o_906, N.position, ref S[1047]), N.copy, ref S[1048], c_904);
_ = J.M(J.Get(o_906, N.quaternion, ref S[1049]), N.setFromUnitVectors, ref S[1050], V_3((Val)(0d), (Val)(1d), (Val)(0d)), n_905);
_ = J.M(o_906, N.updateMatrix, ref S[1051]);
_ = J.M(s_884, N.put, ref S[1052], tube_10(J.A(J.A(0d, 0d, 0d), J.A(0.02d, 0.4d, 0d), J.A(0.14d, 0.72d, 0d)), J.A(0.13d, 0.08d, 0.005d), 6d, 6d, default(Val)), 13148304d, J.Get(o_906, N.matrix, ref S[1053]));
} } }
if (J.T((k_896 % 2d))) { _ = J.M(s_884, N.add, ref S[1054], blade_12((Val)(0.9d), 0.55d, 0.3d, 0.35d), 6986300d, J.At(pts_900, 1d), J.A(0.9d, a_897, 0d));
}
} } }
_ = J.M(s_884, N.mesh, ref S[1055], mat_883, g_882);
st_887 = J.New((Val)Sculpt_13);
_ = J.M(st_887, N.add, ref S[1056], tube_10(J.A(J.A(0d, 1.6d, 0d), J.A(0.3d, 3.2d, 0.1d), J.A((-0.12d), 5d, 0d), J.A(0d, 6.9d, 0d)), J.A(0.85d, 0.6d, 0.46d, 0.55d), 16d, 34d, default(Val)), J.F1((_208, v_907) => J.C(T_885, (J.Yn(v_907, ref S[1057]) * 0.13d))));
{ double k_908 = 0d;
for (; (k_908 < 9d); k_908++) { { double y_909 = (2.6d + (k_908 * 0.45d));
double a_910 = (k_908 * 2.4d);
_ = J.M(st_887, N.add, ref S[1058], tube_10(J.A(J.A(0d, 0d, 0d), J.A(0d, 0.12d, 0.34d), J.A(0d, 0.02d, 0.62d)), J.A(0.13d, 0.08d, 0.005d), 6d, 6d, default(Val)), 13148304d, J.A(((Lib.Sin(a_910) * 0.4d) + 0.08d), y_909, (Lib.Cos(a_910) * 0.4d)), J.A(0d, a_910, 0d));
} } }
_ = J.M(st_887, N.pair, ref S[1059], J.F1((_209, e_911) => { _ = J.M(st_887, N.add, ref S[1060], blade_12((Val)(2.6d), 1.1d, 0.35d, 0.35d), 5937722d, J.A((J.N(e_911) * 0.2d), 4.2d, 0d), J.A(0.2d, 0d, ((-J.N(e_911)) * 1.15d)));
_ = J.M(st_887, N.add, ref S[1061], blade_12((Val)(1.8d), 0.8d, 0.3d, 0.35d), 6990914d, J.A((J.N(e_911) * 0.1d), 5.2d, 0.1d), J.A(0.7d, 0d, ((-J.N(e_911)) * 0.9d)));
return default(Val);
}));
{ double k_912 = 0d;
for (; (k_912 < 6d); k_912++) { { _ = J.M(st_887, N.add, ref S[1062], blade_12((Val)(1.35d), 0.7d, 0.5d, 0.35d), 5937722d, J.A(0d, 6.75d, 0d), J.A(1.15d, ((k_912 / 6d) * TAU_5), 0d));
} } }
Val stem_888 = J.M(st_887, N.mesh, ref S[1063], skin_7(default(Val)), g_882);
Val head_889 = grp_19(g_882, J.A(0d, 7d, 0d));
P_890 = mix_14(9049152d, 16738962d);
Val pet_891(double len_913, double w_914, double curl_915) { Val G_916 = (Val)new Three.SphereGeometry(1d, 16d, 12d);
Val p_917 = J.Get(J.Get(G_916, N.attributes, ref S[1064]), N.position, ref S[1065]);
{ double i_918 = 0d;
for (; (i_918 < J.N(J.Get(p_917, N.count, ref S[1067]))); i_918++) { { double x_919 = J.N(J.M(p_917, N.getX, ref S[1068], i_918));
double y_920 = J.N(J.M(p_917, N.getY, ref S[1069], i_918));
double z_921 = J.N(J.M(p_917, N.getZ, ref S[1070], i_918));
double t_922 = ((y_920 + 1d) / 2d);
_ = J.M(p_917, N.setXYZ, ref S[1071], i_918, ((x_919 * w_914) * (0.55d + (0.6d * Lib.Sin((t_922 * 2.4d))))), (t_922 * len_913), (((z_921 * 0.09d) - (((x_919 * x_919) * w_914) * 0.55d)) + ((t_922 > 0.72d) ? ((Math.Pow((t_922 - 0.72d), 2d) * curl_915) * 9d) : 0d)));
} } }
_ = J.M(G_916, N.computeVertexNormals, ref S[1072]);
return G_916;
}
Val petals_892 = J.A();
{ double i_923 = 0d;
for (; (i_923 < 6d); i_923++) { { Val piv_924 = grp_19(head_889, default(Val));
_ = J.Set(J.Get(piv_924, N.rotation, ref S[1074]), N.y, ref S[1075], ((i_923 / 6d) * TAU_5));
Val hold_925 = grp_19(piv_924, default(Val));
Val q_926 = J.New((Val)Sculpt_13);
_ = J.M(q_926, N.add, ref S[1076], pet_891(3d, 1.15d, 0.8d), J.F1((_211, v_927) => J.C(P_890, (J.Yn(v_927, ref S[1077]) / 3d))), J.A(0d, 0d, 0.72d), J.A((-0.22d), 0d, 0d));
_ = J.M(q_926, N.add, ref S[1078], pet_891(2.6d, 0.95d, 0.5d), J.F1((_212, v_928) => J.C(P_890, ((J.Yn(v_928, ref S[1079]) / 3d) - 0.1d))), J.A(0d, 0d, 0.45d), J.A((-0.14d), 0.5d, 0d));
_ = J.M(q_926, N.mesh, ref S[1080], mat_883, hold_925);
_ = J.M(petals_892, N.push, ref S[1081], hold_925);
} } }
return J.O(L20, stem_888, head_889, petals_892);
}), J.F2((self213, g_929, mat_930) => { Val s_931 = default(Val);
double rock_932 = default(double);
Val w_935 = default(Val);
Val cr_937 = default(Val);
s_931 = J.New((Val)Sculpt_13);
rock_932 = 6969996d;
Val legs_933 = J.M(J.A((-1d), 1d), N.map, ref S[1082], J.F1((_214, e_939) => { Val h_940 = grp_19(g_929, J.A((J.N(e_939) * 1d), 2.4d, 0d));
Val q_941 = J.New((Val)Sculpt_13);
_ = J.M(q_941, N.add, ref S[1083], egg_8(0.58d, 0.6d, 0.58d, Val.Null, 20d, 2.7d), rock_932, J.A(0d, (-0.35d), 0d));
_ = J.M(q_941, N.add, ref S[1084], egg_8(0.66d, 0.75d, 0.68d, J.F1((_215, v_943) => { _ = J.Set(v_943, N.x, ref S[1087], (J.Xn(v_943, ref S[1085]) * (1d - (J.Yn(v_943, ref S[1086]) * 0.25d))));
_ = J.Set(v_943, N.z, ref S[1090], (J.Zn(v_943, ref S[1088]) * (1d - (J.Yn(v_943, ref S[1089]) * 0.25d))));
return default(Val);
}), 22d, 3d), 5917818d, J.A(0d, (-1.45d), 0.05d));
_ = J.M(q_941, N.add, ref S[1091], egg_8(0.74d, 0.28d, 0.92d, Val.Null, 22d, 3d), 8022684d, J.A(0d, (-2.12d), 0.16d));
_ = J.M(q_941, N.mesh, ref S[1092], skin_7(default(Val)), h_940);
Val c_942 = J.New((Val)Sculpt_13);
_ = J.M(c_942, N.add, ref S[1093], shard_23(0.2d, 0.8d, 0.32d), 16777215d, J.A((J.N(e_939) * 0.35d), (-1d), 0.25d), J.A(0.2d, 0d, (J.N(e_939) * (-0.9d))));
_ = J.M(c_942, N.add, ref S[1094], shard_23(0.15d, 0.6d, 0.32d), 14737663d, J.A((J.N(e_939) * 0.4d), (-1.35d), 0d), J.A((-0.2d), 0d, (J.N(e_939) * (-1.1d))));
_ = J.M(c_942, N.mesh, ref S[1095], mat_930, h_940);
return h_940;
}));
Val body_934 = J.New((Val)Sculpt_13);
w_935 = J.A(16777215d, 15132415d, 16182015d);
{ double k_944 = 0d;
for (; (k_944 < 16d); k_944++) { { double y_945 = (1d - ((2d * (k_944 + 0.5d)) / 16d));
double a_946 = (k_944 * 2.4d);
double h_947 = Math.Sqrt((1d - (y_945 * y_945)));
Val o_948 = (Val)new Three.Object3D();
_ = J.M(J.Get(o_948, N.position, ref S[1096]), N.set, ref S[1097], ((Lib.Cos(a_946) * h_947) * 0.5d), (y_945 * 0.6d), ((Lib.Sin(a_946) * h_947) * 0.5d));
_ = J.M(J.Get(o_948, N.quaternion, ref S[1098]), N.setFromUnitVectors, ref S[1099], V_3((Val)(0d), (Val)(1d), (Val)(0d)), J.M(V_3((Val)((Lib.Cos(a_946) * h_947)), (Val)((y_945 * 1.25d)), (Val)((Lib.Sin(a_946) * h_947))), N.normalize, ref S[1100]));
_ = J.M(o_948, N.updateMatrix, ref S[1101]);
_ = J.M(body_934, N.put, ref S[1102], shard_23(0.62d, (1.5d + ((k_944 % 3d) * 0.32d)), 0.32d), J.At(w_935, (k_944 % 3d)), J.Get(o_948, N.matrix, ref S[1103]));
} } }
Val bm_936 = J.M(body_934, N.mesh, ref S[1104], mat_930, g_929, J.A(0d, 4.35d, 0d));
_ = J.M(s_931, N.add, ref S[1105], egg_8(1.05d, 0.5d, 0.85d, Val.Null, 24d, 3d), rock_932, J.A(0d, 2.65d, 0d));
_ = J.M(s_931, N.pair, ref S[1106], J.F1((_216, e_949) => J.M(s_931, N.add, ref S[1107], egg_8(0.7d, 0.55d, 0.65d, Val.Null, 22d, 2.8d), rock_932, J.A((J.N(e_949) * 1.95d), 5.45d, 0d), J.A(0d, 0d, (J.N(e_949) * (-0.3d))))));
_ = J.M(s_931, N.add, ref S[1108], egg_8(0.82d, 0.75d, 0.75d, J.F1((_217, v_950) => { _ = J.Set(v_950, N.x, ref S[1111], (J.Xn(v_950, ref S[1109]) * (1d + (J.Yn(v_950, ref S[1110]) * 0.16d))));
return default(Val);
}), 26d, 3d), rock_932, J.A(0d, 6.85d, 0.1d));
_ = J.M(s_931, N.add, ref S[1112], egg_8(0.9d, 0.2d, 0.55d, Val.Null, 22d, 3d), 5917818d, J.A(0d, 7.28d, 0.42d), J.A(0.2d, 0d, 0d));
_ = J.M(s_931, N.add, ref S[1113], egg_8(0.62d, 0.22d, 0.5d, Val.Null, 22d, 3d), 8022684d, J.A(0d, 6.3d, 0.42d));
_ = J.M(s_931, N.mesh, ref S[1114], skin_7(default(Val)), g_929);
cr_937 = J.New((Val)Sculpt_13);
{ double k_951 = (-2d);
for (; (k_951 <= 2d); k_951++) { { _ = J.M(cr_937, N.add, ref S[1115], shard_23(0.24d, (1.35d - (Math.Abs(k_951) * 0.3d)), 0.32d), J.At(w_935, ((k_951 + 2d) % 3d)), J.A((k_951 * 0.33d), 7.35d, (-0.05d)), J.A((-0.15d), 0d, ((-k_951) * 0.2d)));
} } }
_ = J.M(cr_937, N.pair, ref S[1116], J.F1((_218, e_952) => { { double k_953 = 0d;
for (; (k_953 < 3d); k_953++) { { _ = J.M(cr_937, N.add, ref S[1117], shard_23(0.24d, (1.1d - (k_953 * 0.2d)), 0.32d), J.At(w_935, k_953), J.A((J.N(e_952) * (1.75d + (k_953 * 0.28d))), (5.75d - (k_953 * 0.12d)), ((-0.1d) + (k_953 * 0.1d))), J.A(0d, 0d, (J.N(e_952) * ((-0.25d) - (k_953 * 0.32d)))));
} } }
return default(Val);
}));
_ = J.M(cr_937, N.mesh, ref S[1118], mat_930, g_929);
Val arms_938 = J.M(J.A((-1d), 1d), N.map, ref S[1119], J.F1((_219, e_954) => { Val h_955 = grp_19(g_929, J.A((J.N(e_954) * 2.1d), 5.2d, 0d));
Val q_956 = J.New((Val)Sculpt_13);
_ = J.M(q_956, N.add, ref S[1120], tube_10(J.A(J.A(0d, 0d, 0d), J.A((J.N(e_954) * 0.15d), (-0.9d), 0d)), J.A(0.36d, 0.32d), 10d, 0d, default(Val)), 5917818d);
_ = J.M(q_956, N.add, ref S[1121], egg_8(0.55d, 0.8d, 0.55d, Val.Null, 22d, 2.8d), rock_932, J.A((J.N(e_954) * 0.16d), (-1.55d), 0.05d));
_ = J.M(q_956, N.add, ref S[1122], egg_8(0.6d, 0.45d, 0.6d, Val.Null, 22d, 3d), 8022684d, J.A((J.N(e_954) * 0.16d), (-2.4d), 0.15d));
_ = J.M(q_956, N.mesh, ref S[1123], skin_7(default(Val)), h_955);
Val c_957 = J.New((Val)Sculpt_13);
{ double k_958 = 0d;
for (; (k_958 < 3d); k_958++) { { _ = J.M(c_957, N.add, ref S[1124], shard_23(0.17d, 0.85d, 0.32d), J.At(w_935, k_958), J.A(((J.N(e_954) * 0.16d) + ((k_958 - 1d) * 0.34d)), (-2.6d), 0.3d), J.A(2.5d, 0d, 0d));
} } }
_ = J.M(c_957, N.add, ref S[1125], shard_23(0.22d, 0.9d, 0.32d), J.At(w_935, 0d), J.A((J.N(e_954) * 0.55d), (-1.5d), 0d), J.A(0d, 0d, (J.N(e_954) * (-0.9d))));
_ = J.M(c_957, N.mesh, ref S[1126], mat_930, h_955);
return h_955;
}));
return J.O(L21, legs_933, arms_938, bm_936);
}), J.F2((self220, b_959, bellyM_960) => { Val s_961 = default(Val);
Val S_962 = default(Val);
double W_963 = default(double);
s_961 = J.New((Val)Sculpt_13);
S_962 = mix_14(5136934d, 10137674d);
W_963 = 12630106d;
Val R_964 = rnd_6((Val)(6d));
_ = J.M(s_961, N.add, ref S[1127], egg_8(1.9d, 1.3d, 1.7d, J.F2((_221, v_969, u_970) => { if ((J.Yn(u_970, ref S[1129]) < 0d)) { _ = J.Set(v_969, N.y, ref S[1131], (J.Yn(v_969, ref S[1130]) * 0.8d));
}
_ = J.M(v_969, N.multiplyScalar, ref S[1132], (1d + ((0.012d * Lib.Sin((J.Xn(u_970, ref S[1133]) * 21d))) * Lib.Sin((J.Zn(u_970, ref S[1134]) * 19d)))));
return default(Val);
}), 40d, default(Val)), J.F1((_222, v_971) => J.C(S_962, ((J.Yn(v_971, ref S[1135]) * 0.4d) + 0.45d))), J.A(0d, 1.2d, 0d));
{ double k_972 = 0d;
for (; (k_972 < 34d); k_972++) { { double a_973 = (J.N(J.C(R_964)) * TAU_5);
double y_974 = (0.1d + (J.N(J.C(R_964)) * 0.75d));
double h_975 = Math.Sqrt((1d - (y_974 * y_974)));
double r_976 = (0.07d + (J.N(J.C(R_964)) * 0.13d));
if (((Lib.Cos(a_973) * h_975) > 0.62d)) { continue;
}
_ = J.M(s_961, N.add, ref S[1136], egg_8(r_976, r_976, r_976, Val.Null, 10d, default(Val)), (J.T((k_972 % 3d)) ? W_963 : 6979120d), J.A(((Lib.Sin(a_973) * h_975) * 1.86d), (1.2d + (y_974 * 1.27d)), ((Lib.Cos(a_973) * h_975) * 1.66d)));
} } }
_ = J.M(s_961, N.add, ref S[1137], tube_10(J.A(J.A((-1.55d), 1.42d, 0.95d), J.A((-0.8d), 1.2d, 1.56d), J.A(0d, 1.26d, 1.72d), J.A(0.8d, 1.2d, 1.56d), J.A(1.55d, 1.42d, 0.95d)), J.A(0.03d, 0.075d, 0.07d, 0.075d, 0.03d), 8d, 30d, default(Val)), 3818520d);
_ = J.M(s_961, N.pair, ref S[1138], J.F1((_223, e_977) => { _ = J.M(s_961, N.add, ref S[1139], egg_8(0.5d, 0.5d, 0.48d, default(Val), default(Val), default(Val)), J.F1((_224, v_978) => J.C(S_962, (J.Yn(v_978, ref S[1140]) + 0.6d))), J.A((J.N(e_977) * 0.78d), 2.22d, 0.9d));
_ = J.M(s_961, N.add, ref S[1141], egg_8(0.06d, 0.045d, 0.04d, Val.Null, 8d, default(Val)), 2764816d, J.A((J.N(e_977) * 0.17d), 1.72d, 1.62d));
_ = J.M(s_961, N.add, ref S[1142], egg_8(0.72d, 0.62d, 0.95d, default(Val), default(Val), default(Val)), J.M(J.C(S_962, 0.45d), N.getHex, ref S[1143]), J.A((J.N(e_977) * 1.55d), 0.62d, (-0.55d)), J.A(0d, (J.N(e_977) * 0.3d), 0d));
_ = J.M(s_961, N.add, ref S[1144], tube_10(J.A(J.A((J.N(e_977) * 1.2d), 1d, 0.9d), J.A((J.N(e_977) * 1.62d), 0.7d, 1.15d), J.A((J.N(e_977) * 1.55d), 0.2d, 1.35d)), J.A(0.36d, 0.32d, 0.26d), 12d, 0d, default(Val)), J.M(J.C(S_962, 0.5d), N.getHex, ref S[1145]));
{ Arr t50 = (kept29 ??= J.It(J.A(J.A(1.55d, 1.5d, 0d), J.A(1.85d, (-0.2d), 0.5d)))); for (int it50 = 0; it50 < t50.n; it50++) { Val x_979 = J.At(t50.a[it50], 0d);
Val z_980 = J.At(t50.a[it50], 1d);
Val a_981 = J.At(t50.a[it50], 2d);
{ { double k_982 = (-1d);
for (; (k_982 <= 1d); k_982++) { { _ = J.M(s_961, N.add, ref S[1146], tube_10(J.A(J.A((J.N(e_977) * J.N(x_979)), 0.14d, z_980), J.A(((J.N(e_977) * J.N(x_979)) + (Lib.Sin(((J.N(e_977) * J.N(a_981)) + (k_982 * 0.5d))) * 0.4d)), 0.12d, J.Add(z_980, (Val)((Lib.Cos((k_982 * 0.5d)) * 0.45d))))), J.A(0.14d, 0.09d), 8d, 0d, default(Val)), J.M(J.C(S_962, 0.6d), N.getHex, ref S[1147]));
_ = J.M(s_961, N.add, ref S[1148], egg_8(0.14d, 0.09d, 0.14d, Val.Null, 10d, default(Val)), W_963, J.A(((J.N(e_977) * J.N(x_979)) + (Lib.Sin(((J.N(e_977) * J.N(a_981)) + (k_982 * 0.5d))) * 0.48d)), 0.1d, J.Add(z_980, (Val)((Lib.Cos((k_982 * 0.5d)) * 0.52d)))));
} } }
} } }
return default(Val);
}));
_ = J.M(s_961, N.mesh, ref S[1149], skin_7(default(Val)), b_959);
Val be_965 = (Val)new Three.Mesh(egg_8(1.55d, 0.8d, 1.45d, default(Val), default(Val), default(Val)), bellyM_960);
_ = J.M(J.Get(be_965, N.position, ref S[1150]), N.set, ref S[1151], 0d, 0.82d, 0.22d);
_ = J.Set(J.Get(be_965, N.userData, ref S[1153]), N.crisp, ref S[1154], true);
_ = J.M(b_959, N.add, ref S[1155], be_965);
Val a_966 = J.New((Val)Sculpt_13);
double I_967 = 6974584d;
double D_968 = 4474447d;
_ = J.M(a_966, N.add, ref S[1156], egg_8(0.95d, 0.26d, 0.5d, Val.Null, 28d, 5d), I_967, J.A(0d, 2.95d, (-0.35d)));
_ = J.M(a_966, N.add, ref S[1157], egg_8(0.5d, 0.3d, 0.36d, Val.Null, 22d, 4d), D_968, J.A(0d, 2.58d, (-0.35d)));
_ = J.M(a_966, N.add, ref S[1158], egg_8(0.78d, 0.14d, 0.52d, Val.Null, 24d, 4d), D_968, J.A(0d, 2.36d, (-0.35d)));
_ = J.M(a_966, N.add, ref S[1159], tube_10(J.A(J.A(0.8d, 2.98d, (-0.35d)), J.A(1.35d, 3d, (-0.35d)), J.A(1.75d, 3.08d, (-0.35d))), J.A(0.24d, 0.16d, 0.02d), 12d, 0d, default(Val)), I_967);
_ = J.M(a_966, N.add, ref S[1160], tube_10(J.A(J.A((-1.2d), 1.9d, (-0.6d)), J.A((-0.6d), 2.42d, (-0.35d)), J.A(0d, 2.52d, (-0.3d)), J.A(0.6d, 2.42d, (-0.35d)), J.A(1.2d, 1.9d, (-0.6d))), J.A(0.09d, 0.09d, 0.09d), 8d, 24d, J.F1((_225, t_983) => (Val)((1d + (0.25d * Lib.Sin((J.N(t_983) * 90d))))))), 9075296d);
_ = J.M(a_966, N.mesh, ref S[1161], skin_7(default(Val)), b_959);
{ Arr t52 = (kept30 ??= J.It(J.A((-1d), 1d))); for (int it52 = 0; it52 < t52.n; it52++) { Val e_984 = t52.a[it52];
{ Val q_985 = glowEye_20(b_959, b_959, lidded_21(0.3d, e_984, 0.35d, 0.2d), 16765024d, J.A((J.N(e_984) * 0.86d), 2.3d, 1.26d), (J.N(e_984) * 0.35d));
_ = glowEye_20(b_959, q_985, egg_8(0.2d, 0.065d, 0.05d, Val.Null, 12d, default(Val)), 2759688d, J.A(0d, (-0.02d), 0.13d), 0d);
} } }
return default(Val);
}), J.F2((self226, g_986, nk_987) => { Val s_988 = default(Val);
Val L_989 = default(Val);
double D_990 = default(double);
Val n_992 = default(Val);
s_988 = J.New((Val)Sculpt_13);
L_989 = mix_14(7630988d, 13157594d);
D_990 = 5920366d;
double M_991 = 6982226d;
_ = J.M(s_988, N.add, ref S[1162], egg_8(1.1d, 1d, 2d, J.F2((_227, v_994, u_995) => { if ((J.Zn(u_995, ref S[1164]) > 0.2d)) { _ = J.Set(v_994, N.y, ref S[1167], (J.Yn(v_994, ref S[1165]) * (1d + ((J.Zn(u_995, ref S[1166]) - 0.2d) * 0.22d))));
_ = J.Set(v_994, N.x, ref S[1169], (J.Xn(v_994, ref S[1168]) * 1.06d));
}
if ((J.Yn(u_995, ref S[1171]) < 0d)) { _ = J.Set(v_994, N.y, ref S[1173], (J.Yn(v_994, ref S[1172]) * 0.86d));
}
return default(Val);
}), 34d, 2.3d), J.F1((_228, v_996) => J.C(L_989, ((J.Yn(v_996, ref S[1174]) * 0.5d) + 0.45d))), J.A(0d, 2.4d, 0d));
_ = J.M(s_988, N.pair, ref S[1175], J.F1((_229, e_997) => { { Arr t53 = (kept31 ??= J.It(J.A(J.A(0.75d, 0.5d), J.A((-0.95d), 0.42d)))); for (int it53 = 0; it53 < t53.n; it53++) { Val z_998 = J.At(t53.a[it53], 0d);
Val r_999 = J.At(t53.a[it53], 1d);
{ _ = J.M(s_988, N.add, ref S[1176], tube_10(J.M((Val)J.A0().AddAll(Lib.Array(16d)), N.map, ref S[1177], J.F2((_230, __1000, i_1001) => { double a_1002 = (J.N(i_1001) * 0.72d);
double q_1003 = (J.N(r_999) * (1d - (J.N(i_1001) / 17d)));
double y_1004 = (Lib.Sin(a_1002) * q_1003);
Val zz_1005 = J.Add(z_998, (Val)((Lib.Cos(a_1002) * q_1003)));
return J.A((J.N(e_997) * ((1.07d * Math.Sqrt(Lib.Max(0.05d, ((1d - Math.Pow((y_1004 / 1.02d), 2d)) - (Math.Pow((J.N(zz_1005) / 2.1d), 2d) * 0.75d))))) + 0.02d)), (2.45d + y_1004), zz_1005);
})), J.A(0.05d, 0.045d, 0.03d), 6d, 60d, default(Val)), 5130872d);
} } }
return default(Val);
}));
{ Arr t54 = (kept32 ??= J.It(J.A(J.A((-0.62d), (-1.25d)), J.A(0.62d, (-1.25d)), J.A((-0.62d), 1.15d), J.A(0.62d, 1.15d)))); for (int it54 = 0; it54 < t54.n; it54++) { Val x_1006 = J.At(t54.a[it54], 0d);
Val z_1007 = J.At(t54.a[it54], 1d);
{ _ = J.M(s_988, N.add, ref S[1178], tube_10(J.A(J.A(x_1006, 2.3d, z_1007), J.A((J.N(x_1006) * 1.08d), 1.25d, J.Add(z_1007, (Val)(((J.N(z_1007) < 0d) ? (-0.14d) : 0.08d)))), J.A((J.N(x_1006) * 1.05d), 0.3d, z_1007)), J.A(0.46d, 0.22d, 0.19d), 12d, 0d, default(Val)), J.M(J.C(L_989, 0.35d), N.getHex, ref S[1179]));
_ = J.M(s_988, N.add, ref S[1180], egg_8(0.26d, 0.2d, 0.32d, J.F1((_231, v_1008) => { _ = J.Set(v_1008, N.y, ref S[1182], Lib.Max(J.Yn(v_1008, ref S[1181]), (-0.13d)));
return default(Val);
}), 16d, default(Val)), 4078162d, J.A((J.N(x_1006) * 1.05d), 0.14d, J.Add(z_1007, (Val)(0.06d))));
} } }
{ double k_1009 = 0d;
for (; (k_1009 < 3d); k_1009++) { { _ = J.M(s_988, N.add, ref S[1183], egg_8(0.36d, 0.09d, 0.42d, default(Val), default(Val), default(Val)), M_991, J.A((Lib.Sin((k_1009 * 2.2d)) * 0.4d), (3.3d - ((k_1009 % 2d) * 0.05d)), ((1.2d - (k_1009 * 0.5d)) - ((k_1009 > 2d) ? 0.3d : 0d))), J.A(0d, 0d, ((-Lib.Sin((k_1009 * 2.2d))) * 0.4d)));
} } }
_ = J.M(s_988, N.add, ref S[1184], tube_10(J.A(J.A(0d, 2.75d, (-1.85d)), J.A(0d, 2.85d, (-2.25d)), J.A(0d, 2.5d, (-2.45d))), J.A(0.22d, 0.2d, 0.04d), 10d, 0d, default(Val)), J.M(J.C(L_989, 0.7d), N.getHex, ref S[1185]));
_ = J.M(s_988, N.mesh, ref S[1186], skin_7(default(Val)), g_986);
n_992 = J.New((Val)Sculpt_13);
_ = J.M(n_992, N.add, ref S[1187], tube_10(J.A(J.A(0d, (-0.4d), (-0.25d)), J.A(0d, 0.5d, 0.1d), J.A(0d, 1.3d, 0.4d)), J.A(0.72d, 0.5d, 0.42d), 18d, 0d, default(Val)), J.F1((_232, v_1010) => J.C(L_989, ((J.Yn(v_1010, ref S[1188]) * 0.3d) + 0.5d))));
_ = J.MN(n_992, N.shag, ref S[1189], J.L(J.A(0d, 0.1d, 0.35d), J.A(0.5d, 0.65d, 0.4d), 60d, 0.7d, 0.14d, 14210278d, 0.9d, J.F1((_233, u_1011) => (Val)((J.Zn(u_1011, ref S[1191]) > 0.1d)))));
_ = J.M(n_992, N.add, ref S[1192], egg_8(0.42d, 0.42d, 0.55d, default(Val), default(Val), default(Val)), J.M(J.C(L_989, 0.7d), N.getHex, ref S[1193]), J.A(0d, 1.45d, 0.6d));
_ = J.M(n_992, N.add, ref S[1194], tube_10(J.A(J.A(0d, 1.42d, 0.8d), J.A(0d, 1.26d, 1.3d), J.A(0d, 1.18d, 1.55d)), J.A(0.36d, 0.25d, 0.2d), 14d, 0d, default(Val)), J.M(J.C(L_989, 0.75d), N.getHex, ref S[1195]));
_ = J.M(n_992, N.add, ref S[1196], egg_8(0.17d, 0.12d, 0.12d, default(Val), default(Val), default(Val)), 4078162d, J.A(0d, 1.24d, 1.68d));
_ = J.M(n_992, N.pair, ref S[1197], J.F1((_234, e_1012) => { _ = J.M(n_992, N.add, ref S[1198], egg_8(0.34d, 0.1d, 0.16d, default(Val), default(Val), default(Val)), J.M(J.C(L_989, 0.6d), N.getHex, ref S[1199]), J.A((J.N(e_1012) * 0.62d), 1.6d, 0.35d), J.A(0d, (J.N(e_1012) * 0.4d), (J.N(e_1012) * 0.35d)));
_ = J.M(n_992, N.add, ref S[1200], tube_10(J.A(J.A((J.N(e_1012) * 0.22d), 1.75d, 0.45d), J.A((J.N(e_1012) * 0.4d), 2d, 0.45d), J.A((J.N(e_1012) * 0.55d), 1.85d, 0.5d)), J.A(0.13d, 0.12d, 0.1d), 9d, 0d, default(Val)), D_990);
return default(Val);
}));
Val ring_993 = J.A();
{ double i_1013 = 0d;
for (; (i_1013 <= 24d); i_1013++) { { double a_1014 = (((-Math.PI) / 2d) + ((i_1013 / 24d) * TAU_5));
_ = J.M(ring_993, N.push, ref S[1201], J.A((Lib.Cos(a_1014) * 1.45d), (3d + (Lib.Sin(a_1014) * 1.45d)), 0.5d));
} } }
_ = J.M(n_992, N.add, ref S[1202], tube_10(ring_993, J.A(0.15d, 0.17d, 0.14d, 0.17d, 0.15d), 10d, 90d, J.F1((_235, t_1015) => (Val)((1d + (0.09d * Lib.Sin((J.N(t_1015) * 150d))))))), J.F1((_236, v_1016) => J.C(mix_14(5920366d, 10130612d), ((J.Yn(v_1016, ref S[1203]) - 1.5d) / 3d))));
{ double k_1017 = 0d;
for (; (k_1017 < 9d); k_1017++) { { double a_1018 = (Math.PI * (0.08d + ((k_1017 / 8d) * 0.84d)));
double l_1019 = (0.62d + ((k_1017 % 2d) * 0.4d));
_ = J.M(n_992, N.add, ref S[1204], tube_10(J.A(J.A(0d, 0d, 0d), J.A(0d, (l_1019 * 0.5d), 0.05d), J.A((0.08d * ((k_1017 < 4d) ? 1d : (-1d))), l_1019, 0d)), J.A(0.12d, 0.08d, 0.01d), 8d, 0d, default(Val)), 11578056d, J.A((Lib.Cos(a_1018) * 1.52d), (3d + (Lib.Sin(a_1018) * 1.52d)), 0.5d), J.A(0d, 0d, (a_1018 - (Math.PI / 2d))));
} } }
_ = J.M(n_992, N.mesh, ref S[1205], skin_7(default(Val)), nk_987);
{ Arr t55 = (kept33 ??= J.It(J.A((-1d), 1d))); for (int it55 = 0; it55 < t55.n; it55++) { Val e_1020 = t55.a[it55];
{ _ = glowEye_20(nk_987, nk_987, lidded_21(0.1d, e_1020, 0.3d, 0.3d), 14734591d, J.A((J.N(e_1020) * 0.36d), 1.55d, 0.88d), (J.N(e_1020) * 0.9d));
} } }
return default(Val);
}), J.F1((self237, b_1021) => { Val s_1022 = default(Val);
Val R_1024 = default(Val);
double B_1025 = default(double);
double D_1026 = default(double);
s_1022 = J.New((Val)Sculpt_13);
double I_1023 = 5658726d;
R_1024 = mix_14(8010278d, 12610116d);
B_1025 = 14199888d;
D_1026 = 3158074d;
Val along_1027(Val o_1033, Val prof_1034, Val c_1035, Val p_1036, double n_1037) => J.M(o_1033, N.add, ref S[1206], lathe_11(prof_1034, Val.Null, n_1037), c_1035, p_1036, J.A((Math.PI / 2d), 0d, 0d));
_ = J.M(s_1022, N.add, ref S[1207], egg_8(1.25d, 0.42d, 2.6d, Val.Null, 34d, 5d), I_1023, J.A(0d, 1.15d, 0d));
_ = J.M(s_1022, N.add, ref S[1208], egg_8(1.38d, 0.1d, 2.75d, Val.Null, 34d, 6d), D_1026, J.A(0d, 1.6d, 0d));
_ = along_1027(s_1022, J.A(J.A(1.1d, (-1.7d)), J.A(1.18d, (-1.65d)), J.A(1.18d, 1.75d), J.A(1.05d, 1.9d)), J.F1((_239, v_1038) => J.C(R_1024, (0.55d + (0.25d * Lib.Sin((J.Xn(v_1038, ref S[1209]) * 3d)))))), J.A(0d, 2.55d, 0.5d), 30d);
{ Arr t56 = (kept34 ??= J.It(J.A((-0.7d), 0.35d, 1.4d))); for (int it56 = 0; it56 < t56.n; it56++) { Val z_1039 = t56.a[it56];
{ _ = along_1027(s_1022, J.A(J.A(1.16d, (-0.09d)), J.A(1.27d, (-0.05d)), J.A(1.27d, 0.05d), J.A(1.16d, 0.09d)), (Val)(B_1025), J.A(0d, 2.55d, z_1039), 30d);
{ double k_1040 = 0d;
for (; (k_1040 < 12d); k_1040++) { { double a_1041 = ((k_1040 / 12d) * TAU_5);
_ = J.M(s_1022, N.add, ref S[1210], egg_8(0.05d, 0.05d, 0.05d, Val.Null, 6d, default(Val)), 16047256d, J.A((Lib.Sin(a_1041) * 1.3d), (2.55d + (Lib.Cos(a_1041) * 1.3d)), z_1039));
} } }
} } }
_ = along_1027(s_1022, J.M(J.A(J.A(0.01d, 0.34d), J.A(0.55d, 0.28d), J.A(0.95d, 0.12d), J.A(1.08d, 0d)), N.reverse, ref S[1211]), (Val)(6974586d), J.A(0d, 2.55d, 2.35d), 30d);
_ = along_1027(s_1022, J.A(J.A(1.05d, (-0.1d)), J.A(1.22d, 0d), J.A(1.05d, 0.1d)), (Val)(B_1025), J.A(0d, 2.55d, 2.38d), 30d);
_ = J.M(s_1022, N.pair, ref S[1212], J.F1((_240, e_1042) => { _ = J.M(s_1022, N.add, ref S[1213], tube_10(J.A(J.A((J.N(e_1042) * 0.18d), 3.02d, 2.68d), J.A((J.N(e_1042) * 0.52d), 3.12d, 2.6d), J.A((J.N(e_1042) * 0.88d), 2.92d, 2.5d)), J.A(0.09d, 0.14d, 0.07d), 9d, 0d, default(Val)), D_1026);
_ = J.M(s_1022, N.add, ref S[1214], lathe_11(J.A(J.A(0.26d, (-0.04d)), J.A(0.34d, 0d), J.A(0.26d, 0.06d)), default(Val), 28d), B_1025, J.A((J.N(e_1042) * 0.46d), 2.68d, 2.62d), J.A((Math.PI / 2d), 0d, 0d));
_ = J.M(s_1022, N.add, ref S[1215], tube_10(J.A(J.A((J.N(e_1042) * 1d), 3.35d, 1.9d), J.A((J.N(e_1042) * 1.05d), 3.4d, 0d), J.A((J.N(e_1042) * 1.05d), 3.4d, (-1.1d))), J.A(0.05d, 0.05d), 7d, 0d, default(Val)), B_1025);
return default(Val);
}));
{ double k_1043 = (-3d);
for (; (k_1043 <= 3d); k_1043++) { { _ = J.M(s_1022, N.add, ref S[1216], egg_8(0.1d, 0.17d, 0.07d, Val.Null, 10d, 3d), 15787204d, J.A((k_1043 * 0.2d), (2.02d + ((k_1043 * k_1043) * 0.018d)), (2.62d - ((k_1043 * k_1043) * 0.012d))));
} } }
_ = J.M(s_1022, N.add, ref S[1217], tube_10(J.A(J.A((-0.8d), 2.28d, 2.52d), J.A(0d, 2.18d, 2.72d), J.A(0.8d, 2.28d, 2.52d)), J.A(0.06d, 0.09d, 0.06d), 8d, 0d, default(Val)), D_1026);
_ = J.M(s_1022, N.add, ref S[1218], tube_10(J.A(J.A((-0.75d), 1.92d, 2.5d), J.A(0d, 1.82d, 2.68d), J.A(0.75d, 1.92d, 2.5d)), J.A(0.06d, 0.08d, 0.06d), 8d, 0d, default(Val)), D_1026);
_ = J.M(s_1022, N.add, ref S[1219], egg_8(1.2d, 1.25d, 0.85d, Val.Null, 32d, 5d), 6959654d, J.A(0d, 2.75d, (-1.85d)));
_ = J.M(s_1022, N.add, ref S[1220], egg_8(1.4d, 0.16d, 1.1d, J.F1((_241, v_1044) => { _ = J.Set(v_1044, N.y, ref S[1224], (J.Yn(v_1044, ref S[1221]) - ((J.Xn(v_1044, ref S[1222]) * J.Xn(v_1044, ref S[1223])) * 0.09d)));
return default(Val);
}), 30d, 4d), D_1026, J.A(0d, 4.1d, (-1.85d)));
_ = J.M(s_1022, N.pair, ref S[1225], J.F1((_242, e_1045) => { _ = J.M(s_1022, N.add, ref S[1226], egg_8(0.06d, 0.4d, 0.42d, Val.Null, 18d, 4d), 16762992d, J.A((J.N(e_1045) * 1.19d), 3.15d, (-1.85d)));
_ = J.M(s_1022, N.add, ref S[1227], egg_8(0.05d, 0.46d, 0.05d, Val.Null, 8d, default(Val)), D_1026, J.A((J.N(e_1045) * 1.24d), 3.15d, (-1.85d)));
return default(Val);
}));
_ = J.M(s_1022, N.add, ref S[1228], lathe_11(J.A(J.A(0.4d, 0d), J.A(0.44d, 0.35d), J.A(0.3d, 0.62d), J.A(0.01d, 0.7d)), default(Val), 28d), B_1025, J.A(0d, 3.6d, 0.35d));
{ double k_1046 = (-4d);
for (; (k_1046 <= 4d); k_1046++) { { _ = J.M(s_1022, N.add, ref S[1229], tube_10(J.A(J.A((k_1046 * 0.1d), 1.5d, 2.6d), J.A((k_1046 * 0.22d), 0.9d, 3.15d), J.A((k_1046 * 0.31d), 0.32d, (3.5d - (Math.Abs(k_1046) * 0.13d)))), J.A(0.08d, 0.07d, 0.07d), 7d, 0d, default(Val)), B_1025);
} } }
_ = J.M(s_1022, N.add, ref S[1230], tube_10(J.A(J.A((-1.3d), 0.34d, 2.98d), J.A(0d, 0.32d, 3.52d), J.A(1.3d, 0.34d, 2.98d)), J.A(0.09d, 0.1d, 0.09d), 8d, 0d, default(Val)), B_1025);
_ = J.M(s_1022, N.mesh, ref S[1231], skin_7(default(Val)), b_1021);
Val c_1028 = J.New((Val)Sculpt_13);
_ = J.M(c_1028, N.add, ref S[1232], lathe_11(J.A(J.A(0.55d, 0d), J.A(0.4d, 0.2d), J.A(0.33d, 1d), J.A(0.62d, 1.5d), J.A(0.68d, 1.7d), J.A(0.6d, 1.72d), J.A(0.4d, 1.3d)), default(Val), 28d), D_1026);
_ = J.M(c_1028, N.add, ref S[1233], lathe_11(J.A(J.A(0.62d, 1.48d), J.A(0.72d, 1.56d), J.A(0.7d, 1.66d)), default(Val), 28d), B_1025);
Val chim_1029 = J.M(c_1028, N.mesh, ref S[1234], skin_7(default(Val)), b_1021, J.A(0d, 3.55d, 1.6d));
Val wheels_1030 = J.A();
Val wg_1031 = J.C(J.F0((_243) => { Val w_1047 = J.New((Val)Sculpt_13);
_ = J.M(w_1047, N.add, ref S[1235], lathe_11(J.A(J.A(0.55d, (-0.12d)), J.A(0.72d, (-0.12d)), J.A(0.78d, (-0.05d)), J.A(0.72d, 0.12d), J.A(0.55d, 0.12d)), Val.Null, 26d), 3158074d, J.A(0d, 0d, 0d), J.A(0d, 0d, (Math.PI / 2d)));
{ double k_1048 = 0d;
for (; (k_1048 < 8d); k_1048++) { { _ = J.M(w_1047, N.add, ref S[1236], tube_10(J.A(J.A(0d, 0.1d, 0d), J.A(0d, 0.6d, 0d)), J.A(0.06d, 0.045d), 6d, 0d, default(Val)), 11029044d, J.A(0d, 0d, 0d), J.A(((k_1048 / 8d) * TAU_5), 0d, 0d));
} } }
_ = J.M(w_1047, N.add, ref S[1237], egg_8(0.18d, 0.16d, 0.16d, default(Val), default(Val), default(Val)), B_1025, J.A(0d, 0d, 0d));
_ = J.M(w_1047, N.add, ref S[1238], egg_8(0.1d, 0.24d, 0.16d, default(Val), default(Val), default(Val)), 11029044d, J.A(0d, 0.42d, 0d));
return J.M(w_1047, N.geo, ref S[1239]);
}));
Val wm_1032 = skin_7(default(Val));
{ Arr t57 = (kept35 ??= J.It(J.A((-1.7d), 0d, 1.7d))); for (int it57 = 0; it57 < t57.n; it57++) { Val z_1049 = t57.a[it57];
{ { Arr t58 = (kept36 ??= J.It(J.A((-1d), 1d))); for (int it58 = 0; it58 < t58.n; it58++) { Val e_1050 = t58.a[it58];
{ Val w_1051 = (Val)new Three.Mesh(wg_1031, wm_1032);
_ = J.M(J.Get(w_1051, N.position, ref S[1240]), N.set, ref S[1241], (J.N(e_1050) * 1.3d), 0.72d, z_1049);
_ = J.Set(w_1051, N.castShadow, ref S[1242], true);
_ = J.Set(J.Get(w_1051, N.userData, ref S[1244]), N.crisp, ref S[1245], true);
_ = J.M(b_1021, N.add, ref S[1246], w_1051);
_ = J.M(wheels_1030, N.push, ref S[1247], w_1051);
} } }
} } }
return J.O(L22, chim_1029, wheels_1030, J.M(J.A((-1d), 1d), N.map, ref S[1248], J.F1((_244, e_1052) => glowEye_20(b_1021, b_1021, lidded_21(0.25d, e_1052, 0.3d, 0.4d), 16765562d, J.A((J.N(e_1052) * 0.46d), 2.68d, 2.66d), 0d))));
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
public static Val Sculpt_13_put(Val self, Val g_121, Val color_122, Val m_123) { Val P_124 = J.Get(J.Get(g_121, N.attributes, ref S[7]), N.position, ref S[8]);
Val N_125 = J.Get(J.Get(g_121, N.attributes, ref S[9]), N.normal, ref S[10]);
Val nm_126 = J.M((Val)new Three.Matrix3(), N.getNormalMatrix, ref S[11], m_123);
double o_127 = (J.Len(J.Get(self, N.pos, ref S[12])) / 3d);
Val v_128 = V_3(default(Val), default(Val), default(Val));
Val c_129 = ((J.TypeOf(color_122) == "function") ? Val.Null : C_4(color_122));
bool flip_130 = (J.N(J.M(m_123, N.determinant, ref S[14])) < 0d);
{ double i_132 = 0d;
for (; (i_132 < J.N(J.Get(P_124, N.count, ref S[16]))); i_132++) { { _ = J.M(v_128, N.fromBufferAttribute, ref S[17], P_124, i_132);
Val q_133 = (J.T(out Val t1, c_129) ? t1 : J.C(color_122, v_128));
_ = J.M(J.Get(self, N.col, ref S[18]), N.push, ref S[19], J.Get(q_133, N.r, ref S[20]), J.Get(q_133, N.g, ref S[21]), J.Get(q_133, N.b, ref S[22]));
_ = J.M(v_128, N.applyMatrix4, ref S[23], m_123);
_ = J.M(J.Get(self, N.pos, ref S[24]), N.push, ref S[25], J.X(v_128, ref S[26]), J.Y(v_128, ref S[27]), J.Z(v_128, ref S[28]));
_ = J.M(J.M(J.M(v_128, N.fromBufferAttribute, ref S[29], N_125, i_132), N.applyMatrix3, ref S[30], nm_126), N.normalize, ref S[31]);
_ = J.M(J.Get(self, N.nor, ref S[32]), N.push, ref S[33], J.X(v_128, ref S[34]), J.Y(v_128, ref S[35]), J.Z(v_128, ref S[36]));
} } }
Val I_131 = (J.T(J.Get(g_121, N.index, ref S[37])) ? J.Get(J.Get(g_121, N.index, ref S[38]), N.array, ref S[39]) : J.M(J.M(J.Get(P_124, N.array, ref S[40]), N.map, ref S[41], J.F2((_4, __134, i_135) => i_135)), N.slice, ref S[42], 0d, J.Get(P_124, N.count, ref S[43])));
{ double i_136 = 0d;
for (; (i_136 < J.Len(I_131)); _ = (i_136 += 3d)) { { _ = J.M(J.Get(self, N.idx, ref S[44]), N.push, ref S[45], J.Add((Val)(o_127), J.At(I_131, i_136)), J.Add((Val)(o_127), J.At(I_131, (i_136 + (flip_130 ? 2d : 1d)))), J.Add((Val)(o_127), J.At(I_131, (i_136 + (flip_130 ? 1d : 2d)))));
} } }
return self;
}
public static Val Sculpt_13_pair(Val self, Val fn_137) { _ = J.C(fn_137, (-1d));
_ = J.C(fn_137, 1d);
return self;
}
public static Val Sculpt_13_shag(Val self, Val[] v6) { Val c_138 = J.Arg(v6, 0);
Val r_139 = J.Arg(v6, 1);
Val n_140 = J.Arg(v6, 2);
Val len_141 = J.Arg(v6, 3);
Val w_142 = J.Arg(v6, 4);
Val color_143 = J.Arg(v6, 5);
Val droop_144 = J.Def(J.Arg(v6, 6)) ? J.Arg(v6, 6) : (Val)(0.6d);
Val keep_145 = J.Arg(v6, 7);
Val seed_146 = J.Def(J.Arg(v6, 8)) ? J.Arg(v6, 8) : (Val)(1d);
Val d_149 = default(Val);
Val side_150 = default(Val);
Val q_151 = default(Val);
Val base_152 = default(Val);
Val k_153 = default(Val);
Val R_147 = rnd_6(seed_146);
Val u_148 = V_3(default(Val), default(Val), default(Val));
d_149 = V_3(default(Val), default(Val), default(Val));
side_150 = V_3(default(Val), default(Val), default(Val));
q_151 = V_3(default(Val), default(Val), default(Val));
base_152 = V_3(default(Val), default(Val), default(Val));
k_153 = V_3(default(Val), default(Val), default(Val));
Val col_154 = ((J.TypeOf(color_143) == "function") ? color_143 : J.C(J.F1((_7, a_155) => J.F0((_8) => a_155)), C_4(color_143)));
{ double i_156 = 0d;
for (; (i_156 < J.N(n_140)); i_156++) { { Val n0_161 = default(Val);
double W_163 = default(double);
Val tint_165 = default(Val);
double y_157 = (1d - ((2d * (i_156 + 0.5d)) / J.N(n_140)));
double a_158 = (i_156 * 2.39996d);
double h_159 = Math.Sqrt((1d - (y_157 * y_157)));
_ = J.M(u_148, N.set, ref S[46], (Lib.Cos(a_158) * h_159), y_157, (Lib.Sin(a_158) * h_159));
Val j_160 = J.C(R_147);
if ((J.T(keep_145) && !J.T(J.C(keep_145, u_148)))) { continue;
}
_ = J.M(base_152, N.set, ref S[47], (J.Xn(u_148, ref S[48]) * J.N(J.At(r_139, 0d))), (J.Yn(u_148, ref S[49]) * J.N(J.At(r_139, 1d))), (J.Zn(u_148, ref S[50]) * J.N(J.At(r_139, 2d))));
n0_161 = J.M(V_3((Val)((J.Xn(u_148, ref S[51]) / J.N(J.At(r_139, 0d)))), (Val)((J.Yn(u_148, ref S[52]) / J.N(J.At(r_139, 1d)))), (Val)((J.Zn(u_148, ref S[53]) / J.N(J.At(r_139, 2d))))), N.normalize, ref S[54]);
_ = J.M(J.M(d_149, N.set, ref S[55], 0d, (-1d), (-0.15d)), N.addScaledVector, ref S[56], n0_161, (-J.N(J.M(d_149, N.dot, ref S[57], n0_161))));
if ((J.N(J.M(d_149, N.lengthSq, ref S[59])) < 0.0001d)) { _ = J.M(d_149, N.set, ref S[60], 0d, 0d, (-1d));
}
_ = J.M(d_149, N.normalize, ref S[61]);
_ = J.M(J.M(side_150, N.crossVectors, ref S[62], d_149, n0_161), N.normalize, ref S[63]);
double L_162 = (J.N(len_141) * (0.7d + (0.6d * J.N(j_160))));
W_163 = (J.N(w_142) * (0.8d + (0.4d * J.N(J.C(R_147)))));
double o_164 = (J.Len(J.Get(self, N.pos, ref S[64])) / 3d);
tint_165 = J.C(col_154, u_148);
double t1_166 = (0.78d + (0.1d * J.N(j_160)));
double t2_167 = (1.02d + (0.22d * J.N(j_160)));
Val pt_168(double al_169, double ac_170, double up_171, double t_172) { _ = J.M(J.M(J.M(J.M(q_151, N.copy, ref S[65], base_152), N.addScaledVector, ref S[66], d_149, al_169), N.addScaledVector, ref S[67], side_150, ac_170), N.addScaledVector, ref S[68], n0_161, up_171);
_ = J.M(J.Get(self, N.pos, ref S[69]), N.push, ref S[70], J.Add(J.X(q_151, ref S[71]), J.At(c_138, 0d)), J.Add(J.Y(q_151, ref S[72]), J.At(c_138, 1d)), J.Add(J.Z(q_151, ref S[73]), J.At(c_138, 2d)));
_ = J.M(J.M(J.M(k_153, N.copy, ref S[74], n0_161), N.addScaledVector, ref S[75], side_150, ((ac_170 / W_163) * 0.9d)), N.normalize, ref S[76]);
_ = J.M(J.Get(self, N.nor, ref S[77]), N.push, ref S[78], J.X(k_153, ref S[79]), J.Y(k_153, ref S[80]), J.Z(k_153, ref S[81]));
_ = J.M(J.Get(self, N.col, ref S[82]), N.push, ref S[83], (J.Gn(tint_165, N.r, ref S[84]) * t_172), (J.N(J.Get(tint_165, N.g, ref S[85])) * t_172), (J.N(J.Get(tint_165, N.b, ref S[86])) * t_172));
return default(Val);
}
_ = pt_168(((-L_162) * 0.25d), 0d, (-0.02d), t1_166);
_ = pt_168(((L_162 * 0.25d) * J.N(droop_144)), (-W_163), (J.N(len_141) * 0.1d), t1_166);
_ = pt_168(((L_162 * 0.25d) * J.N(droop_144)), W_163, (J.N(len_141) * 0.1d), t1_166);
_ = pt_168((L_162 * J.N(droop_144)), ((J.N(J.C(R_147)) - 0.5d) * W_163), ((J.N(len_141) * (1d - J.N(droop_144))) + (J.N(len_141) * 0.22d)), t2_167);
_ = pt_168(((L_162 * 0.3d) * J.N(droop_144)), 0d, (J.N(len_141) * 0.32d), 1d);
_ = J.MN(J.Get(self, N.idx, ref S[87]), N.push, ref S[88], J.L(o_164, (o_164 + 1d), (o_164 + 4d), o_164, (o_164 + 4d), (o_164 + 2d), (o_164 + 1d), (o_164 + 3d), (o_164 + 4d), (o_164 + 4d), (o_164 + 3d), (o_164 + 2d)));
} } }
return self;
}
public static Val Sculpt_13_geo(Val self) { Val g_173 = (Val)new Three.BufferGeometry();
_ = J.M(g_173, N.setAttribute, ref S[89], "position", (Val)new Three.Float32BufferAttribute(J.Get(self, N.pos, ref S[90]), 3d));
_ = J.M(g_173, N.setAttribute, ref S[91], "normal", (Val)new Three.Float32BufferAttribute(J.Get(self, N.nor, ref S[92]), 3d));
_ = J.M(g_173, N.setAttribute, ref S[93], "color", (Val)new Three.Float32BufferAttribute(J.Get(self, N.col, ref S[94]), 3d));
_ = J.M(g_173, N.setIndex, ref S[95], J.Get(self, N.idx, ref S[96]));
return g_173;
}
public static Val Sculpt_13_mesh(Val self, Val mat_174, Val par_175, Val p11_2) { Val p_176 = J.Def(p11_2) ? p11_2 : J.A(0d, 0d, 0d);
Val m_177 = (Val)new Three.Mesh(J.M(self, N.geo, ref S[97]), (J.T(out Val t2, mat_174) ? t2 : skin_7(default(Val))));
_ = J.MN(J.Get(m_177, N.position, ref S[98]), N.set, ref S[99], J.A0().AddAll(p_176));
_ = J.Set(m_177, N.castShadow, ref S[100], true);
_ = J.Set(J.Get(m_177, N.userData, ref S[102]), N.crisp, ref S[103], true);
if (J.NN(out Val t4, par_175)) { _ = J.M(t4, N.add, ref S[104], m_177); }
return m_177;
}
public static Val V_3(Val x_25, Val y_26, Val z_27) => (Val)new Three.Vector3(x_25, y_26, z_27);
public static Val C_4(Val c_28) => (Val)new Three.Color(c_28);
public static Val rnd_6(Val seed_29) { double s_30 = default(double);
s_30 = ((J.N(seed_29) * 7919d) + 13d);
return J.F0((_248) => (Val)(((s_30 = ((s_30 * 16807d) % 2147483647d)) / 2147483647d)));
}
public static Val skin_7(Val p249_0) { Val t60 = J.Def(p249_0) ? p249_0 : (Val)J.O0();
Val t61 = J.Get(t60, N.tex, ref S[1249]);
if (!J.Def(t61)) t61 = (Val)(0d);
Val tex_31 = t61;
Val t62 = J.Get(t60, N.grain, ref S[1250]);
if (!J.Def(t62)) t62 = (Val)(1d);
Val grain_32 = t62;
Val o_33 = J.Without(t60, N.tex, N.grain);
return M_shaders.patchHide_25((Val)new Three.MeshLambertMaterial((Val)J.O0().Put(N.vertexColors, true).Spread(o_33)), tex_31, grain_32); }
public static Val egg_8(double rx_34, double ry_35, double rz_36, Val f_37, Val p250_4, Val p250_5) { Val n_38 = J.Def(p250_4) ? p250_4 : (Val)(26d);
Val sq_39 = J.Def(p250_5) ? p250_5 : (Val)(2d);
Val g_40 = (Val)new Three.SphereGeometry(1d, n_38, Lib.Round((J.N(n_38) * 0.7d)));
Val p_41 = J.Get(J.Get(g_40, N.attributes, ref S[1251]), N.position, ref S[1252]);
Val v_42 = V_3(default(Val), default(Val), default(Val));
Val u_43 = V_3(default(Val), default(Val), default(Val));
{ double i_44 = 0d;
for (; (i_44 < J.N(J.Get(p_41, N.count, ref S[1254]))); i_44++) { { _ = J.M(u_43, N.fromBufferAttribute, ref S[1255], p_41, i_44);
double k_45 = (J.Eq(sq_39, (Val)(2d)) ? 1d : Math.Pow(((Math.Pow(Math.Abs(J.Xn(u_43, ref S[1256])), J.N(sq_39)) + Math.Pow(Math.Abs(J.Yn(u_43, ref S[1257])), J.N(sq_39))) + Math.Pow(Math.Abs(J.Zn(u_43, ref S[1258])), J.N(sq_39))), ((-1d) / J.N(sq_39))));
_ = J.M(v_42, N.set, ref S[1259], ((J.Xn(u_43, ref S[1260]) * k_45) * rx_34), ((J.Yn(u_43, ref S[1261]) * k_45) * ry_35), ((J.Zn(u_43, ref S[1262]) * k_45) * rz_36));
if (J.T(f_37)) { _ = J.C(f_37, v_42, u_43);
}
_ = J.M(p_41, N.setXYZ, ref S[1263], i_44, J.X(v_42, ref S[1264]), J.Y(v_42, ref S[1265]), J.Z(v_42, ref S[1266]));
} } }
_ = J.M(g_40, N.computeVertexNormals, ref S[1267]);
_ = seam_9(g_40, n_38);
return g_40;
}
public static Val seam_9(Val g_46, Val n_47) { Val N_48 = J.Get(J.Get(g_46, N.attributes, ref S[1268]), N.normal, ref S[1269]);
Val a_49 = V_3(default(Val), default(Val), default(Val));
Val b_50 = V_3(default(Val), default(Val), default(Val));
{ Val i_51 = (Val)(0d);
for (; J.Lt(J.Add(i_51, n_47), J.Get(N_48, N.count, ref S[1271])); _ = (i_51 = J.Add(i_51, J.Add(n_47, (Val)(1d))))) { { _ = J.M(J.M(J.M(a_49, N.fromBufferAttribute, ref S[1272], N_48, i_51), N.add, ref S[1273], J.M(b_50, N.fromBufferAttribute, ref S[1274], N_48, J.Add(i_51, n_47))), N.normalize, ref S[1275]);
_ = J.M(N_48, N.setXYZ, ref S[1276], i_51, J.X(a_49, ref S[1277]), J.Y(a_49, ref S[1278]), J.Z(a_49, ref S[1279]));
_ = J.M(N_48, N.setXYZ, ref S[1280], J.Add(i_51, n_47), J.X(a_49, ref S[1281]), J.Y(a_49, ref S[1282]), J.Z(a_49, ref S[1283]));
} } }
return default(Val);
}
public static Val tube_10(Val pts_52, Val rads_53, double sides_54, double steps_55, Val ring_56) { Val cv_57 = (Val)new Three.CatmullRomCurve3(J.M(pts_52, N.map, ref S[1284], J.F1((_253, q_67) => J.CSN(V_3_v, default(Val), J.A0().AddAll(q_67)))));
double n_58 = (J.T(out double t63, steps_55) ? t63 : (J.Len(pts_52) * 5d));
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
_ = J.M(cv_57, N.getPoint, ref S[1285], t_69, c_64);
_ = J.M(cv_57, N.getTangent, ref S[1286], t_69, T_61);
_ = J.M(N_62, N.addScaledVector, ref S[1287], T_61, (-J.N(J.M(N_62, N.dot, ref S[1288], T_61))));
if ((J.N(J.M(N_62, N.lengthSq, ref S[1290])) < 0.000001d)) { _ = J.M(J.M(N_62, N.set, ref S[1291], 0d, 0d, 1d), N.addScaledVector, ref S[1292], T_61, (-J.Zn(T_61, ref S[1293])));
}
_ = J.M(N_62, N.normalize, ref S[1294]);
_ = J.M(B_63, N.crossVectors, ref S[1295], T_61, N_62);
double q_71 = (t_69 * (J.Len(rads_53) - 1d));
double k_72 = Lib.Min((J.Len(rads_53) - 2d), Math.Floor(q_71));
Val r_73 = J.Add(J.At(rads_53, k_72), (Val)(((J.N(J.At(rads_53, (k_72 + 1d))) - J.N(J.At(rads_53, k_72))) * (q_71 - k_72))));
_ = (r_73 = (J.N(r_73) * ((Math.Sqrt((1d - Math.Pow((1d - e_70), 2d))) * 0.98d) + 0.02d)));
if (J.T(ring_56)) { _ = (r_73 = (J.N(r_73) * J.N(J.C(ring_56, t_69))));
}
{ double s_74 = 0d;
for (; (s_74 <= sides_54); s_74++) { { double a_75 = ((s_74 / sides_54) * TAU_5);
_ = J.M(pos_59, N.push, ref S[1296], (J.Xn(c_64, ref S[1297]) + (((J.Xn(N_62, ref S[1298]) * Lib.Cos(a_75)) + (J.Xn(B_63, ref S[1299]) * Lib.Sin(a_75))) * J.N(r_73))), (J.Yn(c_64, ref S[1300]) + (((J.Yn(N_62, ref S[1301]) * Lib.Cos(a_75)) + (J.Yn(B_63, ref S[1302]) * Lib.Sin(a_75))) * J.N(r_73))), (J.Zn(c_64, ref S[1303]) + (((J.Zn(N_62, ref S[1304]) * Lib.Cos(a_75)) + (J.Zn(B_63, ref S[1305]) * Lib.Sin(a_75))) * J.N(r_73))));
} } }
} } }
{ double i_76 = 0d;
for (; (i_76 < n_58); i_76++) { { { double s_77 = 0d;
for (; (s_77 < sides_54); s_77++) { { double a_78 = ((i_76 * W_65) + s_77);
double b_79 = (a_78 + W_65);
_ = J.M(idx_60, N.push, ref S[1306], a_78, (a_78 + 1d), b_79, (a_78 + 1d), (b_79 + 1d), b_79);
} } }
} } }
Val g_66 = (Val)new Three.BufferGeometry();
_ = J.M(g_66, N.setAttribute, ref S[1307], "position", (Val)new Three.Float32BufferAttribute(pos_59, 3d));
_ = J.M(g_66, N.setIndex, ref S[1308], idx_60);
_ = J.M(g_66, N.computeVertexNormals, ref S[1309]);
_ = seam_9(g_66, (Val)(sides_54));
return g_66;
}
public static Val lathe_11(Val prof_80, Val f_81, double n_82) { Val pos_83 = default(Val);
Val v_85 = default(Val);
pos_83 = J.A();
Val idx_84 = J.A();
v_85 = V_3(default(Val), default(Val), default(Val));
_ = J.M(prof_80, N.forEach, ref S[1310], J.F2((_255, p255_0, j_89) => { Val r_87 = J.At(p255_0, 0d);
Val y_88 = J.At(p255_0, 1d);
{ double i_90 = 0d;
for (; (i_90 <= n_82); i_90++) { { double a_91 = ((i_90 / n_82) * TAU_5);
_ = J.M(v_85, N.set, ref S[1311], (Lib.Sin(a_91) * J.N(r_87)), y_88, (Lib.Cos(a_91) * J.N(r_87)));
if (J.T(f_81)) { _ = J.C(f_81, v_85, a_91, (J.N(j_89) / (J.Len(prof_80) - 1d)));
}
_ = J.M(pos_83, N.push, ref S[1312], J.X(v_85, ref S[1313]), J.Y(v_85, ref S[1314]), J.Z(v_85, ref S[1315]));
} } }
return default(Val);
}));
{ double j_92 = 0d;
for (; ((j_92 + 1d) < J.Len(prof_80)); j_92++) { { { double i_93 = 0d;
for (; (i_93 < n_82); i_93++) { { double a_94 = ((j_92 * (n_82 + 1d)) + i_93);
double b_95 = ((a_94 + n_82) + 1d);
_ = J.M(idx_84, N.push, ref S[1316], a_94, (a_94 + 1d), b_95, (a_94 + 1d), (b_95 + 1d), b_95);
} } }
} } }
Val g_86 = (Val)new Three.BufferGeometry();
_ = J.M(g_86, N.setAttribute, ref S[1317], "position", (Val)new Three.Float32BufferAttribute(pos_83, 3d));
_ = J.M(g_86, N.setIndex, ref S[1318], idx_84);
_ = J.M(g_86, N.computeVertexNormals, ref S[1319]);
_ = seam_9(g_86, (Val)(n_82));
return g_86;
}
public static Val blade_12(Val len_96, double w_97, double bend_98, double tip_99) { Val pos_100 = J.A();
Val nor_101 = J.A();
Val idx_102 = J.A();
double n_103 = 5d;
{ Arr t64 = (kept37 ??= J.It(J.A(1d, (-1d)))); for (int it64 = 0; it64 < t64.n; it64++) { Val s_105 = t64.a[it64];
{ { double i_106 = 0d;
for (; (i_106 <= n_103); i_106++) { { double t_107 = (i_106 / n_103);
double k_108 = ((w_97 * Math.Pow(Lib.Sin((Math.PI * Lib.Min(1d, (0.18d + (t_107 * (1d - (tip_99 * 0.3d))))))), 0.8d)) * ((t_107 > 0.999d) ? 0.06d : 1d));
{ Arr t65 = (kept38 ??= J.It(J.A((-1d), 0d, 1d))); for (int it65 = 0; it65 < t65.n; it65++) { Val e_109 = t65.a[it65];
{ _ = J.M(pos_100, N.push, ref S[1320], ((J.N(e_109) * k_108) * 0.5d), (t_107 * J.N(len_96)), ((((bend_98 * J.N(len_96)) * t_107) * t_107) + (J.T(e_109) ? 0d : (w_97 * 0.1d))));
_ = J.M(nor_101, N.push, ref S[1321], (J.N(e_109) * 0.35d), 0.1d, s_105);
} } }
} } }
} } }
{ double q_110 = 0d;
for (; (q_110 < 2d); q_110++) { { { double i_111 = 0d;
for (; (i_111 < n_103); i_111++) { { { double e_112 = 0d;
for (; (e_112 < 2d); e_112++) { { double a_113 = ((((q_110 * (n_103 + 1d)) * 3d) + (i_111 * 3d)) + e_112);
double b_114 = (a_113 + 3d);
if (J.T(q_110)) { _ = J.M(idx_102, N.push, ref S[1322], a_113, b_114, (a_113 + 1d), (a_113 + 1d), b_114, (b_114 + 1d));
} else { _ = J.M(idx_102, N.push, ref S[1323], a_113, (a_113 + 1d), b_114, (a_113 + 1d), (b_114 + 1d), b_114);
}
} } }
} } }
} } }
Val g_104 = (Val)new Three.BufferGeometry();
_ = J.M(g_104, N.setAttribute, ref S[1324], "position", (Val)new Three.Float32BufferAttribute(pos_100, 3d));
_ = J.M(g_104, N.setAttribute, ref S[1325], "normal", (Val)new Three.Float32BufferAttribute(nor_101, 3d));
_ = J.M(g_104, N.setIndex, ref S[1326], idx_102);
return g_104;
}
public static Val mix_14(double a_178, double b_179) { Val A_180 = default(Val);
Val B_181 = default(Val);
Val o_182 = default(Val);
A_180 = C_4((Val)(a_178));
B_181 = C_4((Val)(b_179));
o_182 = (Val)new Three.Color();
return J.F1((_258, k_183) => J.M(J.M(o_182, N.copy, ref S[1327], A_180), N.lerp, ref S[1328], B_181, Lib.Max(0d, Lib.Min(1d, J.N(k_183)))));
}
public static Val eye_17(Val s_184, double x_185, double y_186, double z_187, double r_188, double turn_189) { _ = J.M(s_184, N.add, ref S[1329], eyeBall_15, 2365986d, J.A(x_185, y_186, z_187), J.A(0d, turn_189, 0d), r_188);
_ = J.M(s_184, N.add, ref S[1330], glint_16, 16777215d, J.A((x_185 + (r_188 * 0.3d)), (y_186 + (r_188 * 0.42d)), (z_187 + (r_188 * 0.46d))), J.A(0d, turn_189, 0d), (r_188 * 0.28d));
return default(Val);
}
public static Val grp_19(Val par_310, Val p260_1) { Val p_311 = J.Def(p260_1) ? p260_1 : J.A(0d, 0d, 0d);
Val g_312 = (Val)new Three.Group();
_ = J.MN(J.Get(g_312, N.position, ref S[1331]), N.set, ref S[1332], J.A0().AddAll(p_311));
if (J.NN(out Val t66, par_310)) { _ = J.M(t66, N.add, ref S[1333], g_312); }
return g_312;
}
public static Val glowEye_20(Val g_313, Val par_314, Val geo_315, double col_316, Val p_317, double ry_318) { Val m_319 = (Val)new Three.Mesh(geo_315, (Val)new Three.MeshBasicMaterial(J.O(L23, col_316)));
_ = J.MN(J.Get(m_319, N.position, ref S[1334]), N.set, ref S[1335], J.A0().AddAll(p_317));
_ = J.Set(J.Get(m_319, N.rotation, ref S[1337]), N.y, ref S[1338], ry_318);
_ = J.Set(J.Get(m_319, N.userData, ref S[1340]), N.crisp, ref S[1341], true);
_ = J.M(par_314, N.add, ref S[1342], m_319);
return m_319;
}
public static Val lidded_21(double r_320, Val e_321, double lid_322, double slant_323) { return egg_8(r_320, (r_320 * 1.1d), (r_320 * 0.45d), J.F1((_263, v_324) => { _ = J.Set(v_324, N.y, ref S[1345], Lib.Min(J.Yn(v_324, ref S[1343]), ((r_320 * lid_322) + ((J.Xn(v_324, ref S[1344]) * J.N(e_321)) * slant_323))));
return default(Val);
}), 16d, default(Val));
}
public static Val spiral_22(Val e_325, Val R_326, Val turns_327, Val rad_328, Val out_329, Val col_330, Val s_331, Val p_332, Val r_333) { Val pts_334 = J.A();
Val rs_335 = J.A();
{ double i_337 = 0d;
for (; (i_337 <= 14d); i_337++) { { double t_338 = (i_337 / 14d);
double a_339 = (1.9d - (t_338 * J.N(turns_327)));
double k_340 = (J.N(R_326) * (1d - (t_338 * 0.5d)));
_ = J.M(pts_334, N.push, ref S[1346], J.A((((J.N(e_325) * J.N(out_329)) * t_338) * t_338), (Lib.Sin(a_339) * k_340), (Lib.Cos(a_339) * (-k_340))));
_ = J.M(rs_335, N.push, ref S[1347], (J.N(rad_328) * (1d - (t_338 * 0.85d))));
} } }
Val o_336 = J.M(J.At(pts_334, 0d), N.slice, ref S[1348]);
{ Arr t69 = J.It(pts_334); for (int it69 = 0; it69 < t69.n; it69++) { Val q_341 = t69.a[it69];
{ { double i_342 = 0d;
for (; (i_342 < 3d); i_342++) { { _ = J.SetK(q_341, i_342, (J.N(J.GetK(q_341, i_342)) - J.N(J.At(o_336, i_342))));
} } }
} } }
_ = J.M(s_331, N.add, ref S[1349], tube_10(pts_334, rs_335, 10d, 76d, J.F1((_265, t_343) => (Val)((1d + (0.06d * Lib.Sin((J.N(t_343) * 80d))))))), col_330, p_332, r_333);
return default(Val);
}
public static Val shard_23(double r_344, double h_345, double tip_346) { Val pos_347 = J.A();
Val q_348(double a_350, double y_351, double k_352) => J.A(((Lib.Sin(a_350) * r_344) * k_352), y_351, ((Lib.Cos(a_350) * r_344) * k_352));
{ double i_353 = 0d;
for (; (i_353 < 6d); i_353++) { { double a_354 = ((i_353 / 6d) * TAU_5);
double b_355 = (((i_353 + 1d) / 6d) * TAU_5);
Val A_356 = q_348(a_354, 0d, 0.72d);
Val B_357 = q_348(b_355, 0d, 0.72d);
Val D_358 = q_348(a_354, (h_345 * (1d - tip_346)), 1d);
Val E_359 = q_348(b_355, (h_345 * (1d - tip_346)), 1d);
Val T_360 = J.A((r_344 * 0.12d), h_345, 0d);
_ = J.MN(pos_347, N.push, ref S[1350], J.A0().AddAll(A_356).AddAll(B_357).AddAll(E_359).AddAll(A_356).AddAll(E_359).AddAll(D_358).AddAll(D_358).AddAll(E_359).AddAll(T_360).AddAll(B_357).AddAll(A_356).Add(0d).Add(0d).Add(0d));
} } }
Val g_349 = (Val)new Three.BufferGeometry();
_ = J.M(g_349, N.setAttribute, ref S[1351], "position", (Val)new Three.Float32BufferAttribute(pos_347, 3d));
_ = J.M(g_349, N.computeVertexNormals, ref S[1352]);
return g_349;
}
}
}
