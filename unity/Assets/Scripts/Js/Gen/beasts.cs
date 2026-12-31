// Written by unity/tools/translate from src/beasts.js. Do not edit: change the browser game and run the tool again.
#pragma warning disable
using System;
using Unity.IL2CPP.CompilerServices;

namespace Wisp.Js {
[Il2CppSetOption(Option.NullChecks, false), Il2CppSetOption(Option.ArrayBoundsChecks, false)]
public static class M_beasts {
static readonly Site[] S = new Site[1219];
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
FRIENDS_18 = J.O(L0, J.F0((self8) => { Val m_137 = default(Val);
Val s_138 = default(Val);
double O_139 = default(double);
double K_140 = default(double);
double D_141 = default(double);
Val bel_142 = default(Val);
Val tm_144 = default(Val);
Val hd_145 = default(Val);
Val h_146 = default(Val);
Val ears_147 = default(Val);
Val g_136 = (Val)new Three.Group();
m_137 = skin_7(J.O(L1, 3d, 1838084d));
s_138 = J.New((Val)Sculpt_13);
O_139 = 15764036d;
K_140 = 16769716d;
D_141 = 12079658d;
bel_142 = mix_14(K_140, O_139);
_ = J.M(s_138, N.add, ref S[12], egg_8(0.27d, 0.26d, 0.36d, default(Val), default(Val), default(Val)), J.F1((_9, v_148) => J.C(bel_142, ((J.Yn(v_148, ref S[13]) + 0.12d) * 5d))), J.A(0d, 0.36d, (-0.08d)));
_ = J.M(s_138, N.pair, ref S[14], J.F1((_10, e_149) => { { Arr t4 = (kept10 ??= J.It(J.A(0.14d, (-0.28d)))); for (int it4 = 0; it4 < t4.n; it4++) { Val z_150 = t4.a[it4];
{ _ = J.M(s_138, N.add, ref S[15], tube_10(J.A(J.A(0d, 0.12d, 0d), J.A(0d, (-0.06d), 0.01d), J.A(0d, (-0.17d), 0.05d)), J.A(0.1d, 0.085d, 0.1d), 10d, 0d, default(Val)), J.F1((_11, v_151) => ((J.Yn(v_151, ref S[17]) < (-0.1d)) ? C_4((Val)(D_141)) : C_4((Val)(O_139)))), J.A((J.N(e_149) * 0.15d), 0.2d, z_150));
} } }
return default(Val);
}));
_ = J.MN(s_138, N.shag, ref S[18], J.L(J.A(0d, 0.5d, 0.12d), J.A(0.24d, 0.2d, 0.22d), 46d, 0.16d, 0.05d, K_140, 0.7d, J.F1((_12, u_152) => (Val)((J.Zn(u_152, ref S[20]) > (-0.3d))))));
Val tail_143 = J.New((Val)Sculpt_13);
_ = J.M(tail_143, N.add, ref S[21], tube_10(J.A(J.A(0d, 0d, 0d), J.A(0d, 0.14d, (-0.14d)), J.A(0d, 0.34d, (-0.12d)), J.A(0.02d, 0.52d, (-0.2d))), J.A(0.05d, 0.11d, 0.09d, 0.01d), 10d, 0d, default(Val)), J.F1((_13, v_153) => J.C(mix_14(O_139, 16770698d), ((J.Yn(v_153, ref S[22]) - 0.05d) * 2.6d))));
tm_144 = J.M(tail_143, N.mesh, ref S[23], (Val)new Three.MeshBasicMaterial(J.O(L2, true)), g_136, J.A(0d, 0.45d, (-0.4d)));
_ = J.M(s_138, N.mesh, ref S[24], m_137, g_136);
hd_145 = J.New((Val)Sculpt_13);
_ = J.M(hd_145, N.add, ref S[25], egg_8(0.31d, 0.27d, 0.27d, J.F1((_14, v_154) => { if ((J.Yn(v_154, ref S[27]) < 0d)) { _ = J.Set(v_154, N.x, ref S[30], (J.Xn(v_154, ref S[28]) * (1d + (J.Yn(v_154, ref S[29]) * (-0.35d)))));
}
return default(Val);
}), default(Val), default(Val)), O_139);
_ = J.M(hd_145, N.add, ref S[31], egg_8(0.15d, 0.115d, 0.15d, default(Val), default(Val), default(Val)), K_140, J.A(0d, (-0.08d), 0.23d));
_ = J.M(hd_145, N.add, ref S[32], egg_8(0.05d, 0.038d, 0.035d, Val.Null, 10d, default(Val)), 3810336d, J.A(0d, (-0.02d), 0.375d));
_ = J.M(hd_145, N.add, ref S[33], tube_10(J.A(J.A((-0.075d), (-0.09d), 0.345d), J.A((-0.035d), (-0.12d), 0.365d), J.A(0d, (-0.095d), 0.38d), J.A(0.035d, (-0.12d), 0.365d), J.A(0.075d, (-0.09d), 0.345d)), J.A(0.01d, 0.01d, 0.01d), 6d, 0d, default(Val)), 5910564d);
_ = J.M(hd_145, N.add, ref S[34], egg_8(0.07d, 0.09d, 0.03d, Val.Null, 10d, default(Val)), K_140, J.A(0d, 0.13d, 0.235d), J.A((-0.45d), 0d, 0d));
_ = J.M(hd_145, N.pair, ref S[35], J.F1((_15, e_155) => { _ = eye_17(hd_145, (J.N(e_155) * 0.135d), 0.035d, 0.235d, 0.052d, (J.N(e_155) * 0.35d));
_ = J.M(hd_145, N.add, ref S[36], egg_8(0.045d, 0.02d, 0.02d, Val.Null, 8d, default(Val)), K_140, J.A((J.N(e_155) * 0.13d), 0.135d, 0.225d));
return default(Val);
}));
h_146 = J.M(hd_145, N.mesh, ref S[37], m_137, g_136, J.A(0d, 0.68d, 0.24d));
ears_147 = J.M(J.A((-1d), 1d), N.map, ref S[38], J.F1((_16, e_156) => { Val q_157 = J.New((Val)Sculpt_13);
_ = J.M(q_157, N.add, ref S[39], tube_10(J.A(J.A(0d, 0d, 0d), J.A((J.N(e_156) * 0.1d), 0.05d, 0d), J.A((J.N(e_156) * 0.19d), (-0.08d), 0.02d), J.A((J.N(e_156) * 0.2d), (-0.24d), 0.05d)), J.A(0.05d, 0.09d, 0.1d, 0.05d), 10d, 0d, default(Val)), D_141, J.A(0d, 0d, 0d), J.A(0d, 0d, 0d), J.A(1d, 1d, 0.6d));
return J.M(q_157, N.mesh, ref S[40], m_137, h_146, J.A((J.N(e_156) * 0.19d), 0.18d, 0d));
}));
return J.O(L3, g_136, J.F2((self17, t_158, go_159) => { _ = J.Set(J.Get(tm_144, N.rotation, ref S[42]), N.z, ref S[43], (Lib.Sin((J.N(t_158) * 9d)) * (J.T(go_159) ? 0.5d : 0.35d)));
_ = J.Set(J.Get(h_146, N.rotation, ref S[45]), N.z, ref S[46], (Lib.Sin((J.N(t_158) * 0.9d)) * 0.12d));
_ = J.Set(J.Get(h_146, N.position, ref S[48]), N.y, ref S[49], (0.68d + (Lib.Sin((J.N(t_158) * 2.4d)) * 0.012d)));
_ = J.M(ears_147, N.forEach, ref S[50], J.F2((_18, q_160, i_161) => (Val)(J.Set(J.Get(q_160, N.rotation, ref S[52]), N.z, ref S[53], (((J.T(i_161) ? 1d : (-1d)) * Lib.Sin((J.N(t_158) * (J.T(go_159) ? 12d : 2.4d)))) * (J.T(go_159) ? 0.3d : 0.05d))))));
return default(Val);
}));
}), J.F0((self19) => { Val g_162 = default(Val);
Val s_164 = default(Val);
Val M_165 = default(Val);
Val q_167 = default(Val);
g_162 = (Val)new Three.Group();
Val m_163 = skin_7(J.O(L1, 3d, 788486d));
s_164 = J.New((Val)Sculpt_13);
M_165 = mix_14(5914156d, 10122320d);
_ = J.M(s_164, N.add, ref S[54], egg_8(0.44d, 0.4d, 0.42d, J.F2((_20, v_168, u_169) => { double d_170 = ((J.Yn(u_169, ref S[56]) < 0d) ? (1d - ((0.2d * J.Yn(u_169, ref S[57])) * J.Yn(u_169, ref S[58]))) : 1d);
_ = J.Set(v_168, N.x, ref S[60], (J.Xn(v_168, ref S[59]) * d_170));
_ = J.Set(v_168, N.z, ref S[62], (J.Zn(v_168, ref S[61]) * d_170));
if ((J.Yn(u_169, ref S[64]) < (-0.5d))) { _ = J.Set(v_168, N.y, ref S[66], (J.Yn(v_168, ref S[65]) * 0.82d));
}
double a_171 = Lib.Atan2(J.Xn(u_169, ref S[67]), J.Zn(u_169, ref S[68]));
double k_172 = Lib.Max(0d, (1d - (Math.Abs((J.Yn(u_169, ref S[69]) - 0.25d)) * 2.6d)));
_ = J.M(v_168, N.multiplyScalar, ref S[70], (1d + ((k_172 * 0.05d) * Lib.Sin((a_171 * 6d)))));
return default(Val);
}), default(Val), default(Val)), J.F1((_21, v_173) => J.C(M_165, ((J.Yn(v_173, ref S[71]) + 0.35d) * 1.5d))), J.A(0d, 0.42d, 0d));
_ = J.M(s_164, N.add, ref S[72], egg_8(0.3d, 0.19d, 0.1d, default(Val), default(Val), default(Val)), 13148280d, J.A(0d, 0.4d, 0.35d), J.A((-0.1d), 0d, 0d));
_ = J.M(s_164, N.pair, ref S[73], J.F1((_22, e_174) => { _ = J.M(s_164, N.add, ref S[74], egg_8(0.14d, 0.08d, 0.18d, default(Val), default(Val), default(Val)), 4862500d, J.A((J.N(e_174) * 0.2d), 0.07d, 0.12d));
_ = J.M(s_164, N.add, ref S[75], egg_8(0.09d, 0.14d, 0.09d, default(Val), default(Val), default(Val)), 8017984d, J.A((J.N(e_174) * 0.42d), 0.36d, 0.1d), J.A(0d, 0d, (J.N(e_174) * 0.5d)));
_ = eye_17(s_164, (J.N(e_174) * 0.12d), 0.46d, 0.42d, 0.055d, (J.N(e_174) * 0.25d));
_ = J.M(s_164, N.add, ref S[76], egg_8(0.045d, 0.028d, 0.02d, Val.Null, 8d, default(Val)), 14719610d, J.A((J.N(e_174) * 0.2d), 0.385d, 0.42d), J.A(0d, (J.N(e_174) * 0.4d), 0d));
return default(Val);
}));
_ = J.M(s_164, N.add, ref S[77], tube_10(J.A(J.A((-0.06d), 0.36d, 0.452d), J.A(0d, 0.33d, 0.456d), J.A(0.06d, 0.36d, 0.452d)), J.A(0.011d, 0.011d, 0.011d), 6d, 0d, default(Val)), 4860444d);
_ = J.M(s_164, N.mesh, ref S[78], m_163, g_162);
Val sp_166 = J.New((Val)Sculpt_13);
_ = J.M(sp_166, N.add, ref S[79], tube_10(J.A(J.A(0d, 0d, 0d), J.A(0.02d, 0.12d, 0d), J.A(0d, 0.22d, 0.01d)), J.A(0.028d, 0.022d, 0.018d), 8d, 0d, default(Val)), 6987850d);
{ Arr t9 = (kept11 ??= J.It(J.A(J.A((-1.05d), 0.26d), J.A(0.95d, 0.3d)))); for (int it9 = 0; it9 < t9.n; it9++) { Val a_175 = J.At(t9.a[it9], 0d);
Val l_176 = J.At(t9.a[it9], 1d);
{ _ = J.M(sp_166, N.add, ref S[80], blade_12(l_176, 0.17d, 0.35d, 0.35d), 9227352d, J.A(0d, 0.2d, 0d), J.A(0d, 0d, a_175));
} } }
_ = J.M(sp_166, N.add, ref S[81], egg_8(0.05d, 0.07d, 0.05d, Val.Null, 10d, default(Val)), 6990079d, J.A(0d, 0.27d, 0d));
q_167 = J.M(sp_166, N.mesh, ref S[82], m_163, g_162, J.A(0d, 0.78d, 0d));
return J.O(L3, g_162, J.F2((self23, t_177, go_178) => { _ = J.Set(J.Get(q_167, N.rotation, ref S[84]), N.z, ref S[85], (Lib.Sin((J.N(t_177) * 2.1d)) * 0.16d));
_ = J.Set(J.Get(q_167, N.rotation, ref S[87]), N.x, ref S[88], (Lib.Sin((J.N(t_177) * 1.5d)) * 0.1d));
double k_179 = (Lib.Sin((J.N(t_177) * (J.T(go_178) ? 14d : 2.6d))) * (J.T(go_178) ? 0.05d : 0.02d));
_ = J.M(J.Get(J.At(J.Get(g_162, N.children, ref S[89]), 0d), N.scale, ref S[90]), N.set, ref S[91], (1d - k_179), (1d + k_179), (1d - k_179));
_ = J.Set(J.Get(q_167, N.position, ref S[93]), N.y, ref S[94], (0.78d * (1d + k_179)));
return default(Val);
}));
}), J.F0((self24) => { Val s_182 = default(Val);
Val B_184 = default(Val);
Val q_186 = default(Val);
Val g_180 = (Val)new Three.Group();
Val m_181 = skin_7(J.O(L1, 3d, 1713200d));
s_182 = J.New((Val)Sculpt_13);
double W_183 = 16055295d;
B_184 = mix_14(11065588d, 16777215d);
_ = J.M(s_182, N.add, ref S[95], egg_8(0.27d, 0.29d, 0.26d, default(Val), default(Val), default(Val)), J.F1((_25, v_187) => J.C(B_184, ((J.Yn(v_187, ref S[96]) * 2d) + 0.6d))), J.A(0d, 0.42d, 0d));
_ = J.MN(s_182, N.shag, ref S[97], J.L(J.A(0d, 0.44d, (-0.03d)), J.A(0.27d, 0.29d, 0.26d), 150d, 0.26d, 0.035d, J.F1((_26, u_188) => J.C(B_184, ((J.Yn(u_188, ref S[98]) * 0.5d) + 0.7d))), 0.25d, J.F1((_27, u_189) => (Val)(!(((J.Zn(u_189, ref S[100]) > 0.45d) && (J.Yn(u_189, ref S[102]) > (-0.65d))) && (J.Yn(u_189, ref S[104]) < 0.5d))))));
_ = J.M(s_182, N.add, ref S[105], egg_8(0.19d, 0.17d, 0.06d, default(Val), default(Val), default(Val)), 16773852d, J.A(0d, 0.42d, 0.225d));
_ = J.M(s_182, N.pair, ref S[106], J.F1((_28, e_190) => { _ = eye_17(s_182, (J.N(e_190) * 0.085d), 0.45d, 0.285d, 0.042d, (J.N(e_190) * 0.2d));
_ = J.M(s_182, N.add, ref S[107], egg_8(0.035d, 0.022d, 0.015d, Val.Null, 8d, default(Val)), 16758960d, J.A((J.N(e_190) * 0.135d), 0.385d, 0.268d));
_ = J.M(s_182, N.add, ref S[108], tube_10(J.A(J.A((J.N(e_190) * 0.1d), 0.2d, 0d), J.A((J.N(e_190) * 0.11d), 0.1d, 0.02d), J.A((J.N(e_190) * 0.11d), 0.04d, 0.03d)), J.A(0.028d, 0.024d, 0.03d), 8d, 0d, default(Val)), 14723168d);
_ = J.M(s_182, N.add, ref S[109], egg_8(0.065d, 0.032d, 0.11d, default(Val), default(Val), default(Val)), 14723168d, J.A((J.N(e_190) * 0.11d), 0.035d, 0.07d));
return default(Val);
}));
_ = J.M(s_182, N.add, ref S[110], egg_8(0.03d, 0.022d, 0.03d, Val.Null, 8d, default(Val)), 15769680d, J.A(0d, 0.4d, 0.292d));
_ = J.M(s_182, N.mesh, ref S[111], m_181, g_180);
Val p_185 = J.New((Val)Sculpt_13);
_ = J.M(p_185, N.add, ref S[112], tube_10(J.A(J.A(0d, 0d, 0d), J.A(0.01d, 0.2d, 0d), J.A(0d, 0.34d, 0d)), J.A(0.018d, 0.012d, 0.012d), 6d, 0d, default(Val)), 10139770d);
{ double k_191 = 0d;
for (; (k_191 < 16d); k_191++) { { double a_192 = (k_191 * 2.4d);
double o_193 = (0.45d + ((k_191 % 3d) * 0.32d));
_ = J.M(p_185, N.add, ref S[113], blade_12((Val)(0.26d), 0.05d, 0.3d, 0.35d), W_183, J.A(0d, 0.33d, 0d), J.A((Lib.Cos(a_192) * o_193), a_192, (Lib.Sin(a_192) * o_193)));
} } }
q_186 = J.M(p_185, N.mesh, ref S[114], m_181, g_180, J.A(0d, 0.68d, 0d));
return J.O(L3, g_180, J.F2((self29, t_194, go_195) => { _ = J.Set(J.Get(q_186, N.rotation, ref S[116]), N.z, ref S[117], (Lib.Sin((J.N(t_194) * 1.7d)) * 0.14d));
_ = J.Set(J.Get(q_186, N.rotation, ref S[119]), N.y, ref S[120], (J.N(t_194) * (J.T(go_195) ? 3d : 0.4d)));
return default(Val);
}));
}), J.F0((self30) => { Val g_196 = default(Val);
Val s_198 = default(Val);
Val P_200 = default(Val);
Val wm_201 = default(Val);
Val wings_202 = default(Val);
g_196 = (Val)new Three.Group();
Val m_197 = skin_7(J.O(L1, 3d, 3813400d));
s_198 = J.New((Val)Sculpt_13);
double F_199 = 16773836d;
P_200 = mix_14(16770186d, 16751296d);
_ = J.M(s_198, N.add, ref S[121], egg_8(0.15d, 0.15d, 0.28d, default(Val), default(Val), default(Val)), F_199, J.A(0d, 0.5d, (-0.12d)), J.A(0.5d, 0d, 0d));
_ = J.MN(s_198, N.shag, ref S[122], J.L(J.A(0d, 0.62d, 0.05d), J.A(0.2d, 0.17d, 0.18d), 110d, 0.13d, 0.04d, F_199, 0.6d));
_ = J.M(s_198, N.add, ref S[123], egg_8(0.18d, 0.165d, 0.16d, default(Val), default(Val), default(Val)), F_199, J.A(0d, 0.76d, 0.16d));
_ = J.M(s_198, N.pair, ref S[124], J.F1((_31, e_203) => { _ = eye_17(s_198, (J.N(e_203) * 0.085d), 0.775d, 0.285d, 0.056d, (J.N(e_203) * 0.35d));
_ = J.M(s_198, N.add, ref S[125], tube_10(J.A(J.A((J.N(e_203) * 0.06d), 0.9d, 0.2d), J.A((J.N(e_203) * 0.16d), 1.05d, 0.24d), J.A((J.N(e_203) * 0.28d), 1.1d, 0.2d)), J.A(0.014d, 0.012d, 0.008d), 6d, 0d, default(Val)), 13145194d);
{ double k_204 = 0d;
for (; (k_204 < 6d); k_204++) { { { Arr t15 = (kept12 ??= J.It(J.A((-1d), 1d))); for (int it15 = 0; it15 < t15.n; it15++) { Val u_205 = t15.a[it15];
{ _ = J.M(s_198, N.add, ref S[126], blade_12((Val)((0.1d - (k_204 * 0.008d))), 0.025d, 0.1d, 0.35d), 14725248d, J.A((J.N(e_203) * (0.1d + (k_204 * 0.034d))), (0.965d + (k_204 * 0.024d)), 0.225d), J.A(0d, 0d, (((-J.N(e_203)) * 1d) + (J.N(u_205) * 1.1d))));
} } }
} } }
return default(Val);
}));
_ = J.M(s_198, N.mesh, ref S[127], m_197, g_196);
wm_201 = (Val)new Three.MeshBasicMaterial(J.O(L4, true, Three.DoubleSide, true, 0.94d));
wings_202 = J.M(J.A((-1d), 1d), N.map, ref S[128], J.F1((_32, e_206) => { Val w_207 = J.New((Val)Sculpt_13);
{ Arr t16 = (kept13 ??= J.It(J.A(J.A(0.36d, 0.25d, 0.36d, 0.2d, 0.55d, 0d), J.A(0.25d, 0.2d, 0.27d, (-0.13d), (-0.5d), (-0.03d))))); for (int it16 = 0; it16 < t16.n; it16++) { Val rx_208 = J.At(t16.a[it16], 0d);
Val ry_209 = J.At(t16.a[it16], 1d);
Val x_210 = J.At(t16.a[it16], 2d);
Val y_211 = J.At(t16.a[it16], 3d);
Val a_212 = J.At(t16.a[it16], 4d);
Val z_213 = J.At(t16.a[it16], 5d);
{ _ = J.M(w_207, N.add, ref S[129], egg_8(J.N(rx_208), J.N(ry_209), 0.012d, J.F2((_33, v_214, u_215) => { _ = J.Set(v_214, N.y, ref S[132], (J.Yn(v_214, ref S[130]) * (0.72d + ((J.Xn(u_215, ref S[131]) * J.N(e_206)) * 0.3d))));
_ = J.Set(v_214, N.x, ref S[135], (J.Xn(v_214, ref S[133]) + (Lib.Sin((J.Yn(u_215, ref S[134]) * 9d)) * 0.012d)));
return default(Val);
}), 24d, default(Val)), J.F1((_34, v_216) => J.C(P_200, (((J.N(J.Add((Val)((J.Xn(v_216, ref S[136]) * J.N(e_206))), rx_208)) / (2d * J.N(rx_208))) * 1.1d) - 0.05d))), J.A((J.N(e_206) * J.N(x_210)), y_211, z_213), J.A(0d, 0d, (J.N(e_206) * J.N(a_212))));
{ Arr t17 = (kept14 ??= J.It(J.A(J.A(0.075d, 16776168d, 0.014d), J.A(0.04d, 8018586d, 0.022d)))); for (int it17 = 0; it17 < t17.n; it17++) { Val q_217 = J.At(t17.a[it17], 0d);
Val c_218 = J.At(t17.a[it17], 1d);
Val dz_219 = J.At(t17.a[it17], 2d);
{ { Arr t18 = (kept15 ??= J.It(J.A(1d, (-1d)))); for (int it18 = 0; it18 < t18.n; it18++) { Val f_220 = t18.a[it18];
{ _ = J.M(w_207, N.add, ref S[137], egg_8(J.N(q_217), J.N(q_217), 0.008d, Val.Null, 12d, default(Val)), c_218, J.A((J.N(e_206) * J.N(J.Add(x_210, (Val)(((J.N(rx_208) * 0.35d) * Lib.Cos(J.N(a_212))))))), J.Add(y_211, (Val)(((J.N(rx_208) * 0.35d) * Lib.Sin(J.N(a_212))))), J.Add(z_213, (Val)((J.N(f_220) * J.N(dz_219))))));
} } }
} } }
} } }
return J.M(w_207, N.mesh, ref S[138], wm_201, g_196, J.A((J.N(e_206) * 0.1d), 0.64d, (-0.02d)));
}));
return J.O(L3, g_196, J.F1((self35, t_221) => { double f_222 = default(double);
f_222 = (Lib.Sin((J.N(t_221) * 13d)) * 0.6d);
_ = J.M(wings_202, N.forEach, ref S[139], J.F2((_36, w_223, i_224) => (Val)(J.Set(J.Get(w_223, N.rotation, ref S[141]), N.y, ref S[142], ((J.T(i_224) ? (-1d) : 1d) * (0.35d + (f_222 * 0.8d)))))));
return default(Val);
}));
}), J.F0((self37) => { Val m_226 = default(Val);
Val s_227 = default(Val);
double O_228 = default(double);
double Y_230 = default(double);
Val bel_231 = default(Val);
Val tm_233 = default(Val);
Val hd_234 = default(Val);
Val h_235 = default(Val);
Val ears_236 = default(Val);
Val g_225 = (Val)new Three.Group();
m_226 = skin_7(J.O(L1, 3d, 1051680d));
s_227 = J.New((Val)Sculpt_13);
O_228 = 9404400d;
double K_229 = 15261951d;
Y_230 = 16765562d;
bel_231 = mix_14(K_229, O_228);
_ = J.M(s_227, N.add, ref S[143], egg_8(0.17d, 0.19d, 0.27d, default(Val), default(Val), default(Val)), J.F1((_38, v_237) => J.C(bel_231, ((J.Yn(v_237, ref S[144]) + 0.09d) * 7d))), J.A(0d, 0.32d, (-0.04d)), J.A((-0.35d), 0d, 0d));
_ = J.M(s_227, N.pair, ref S[145], J.F1((_39, e_238) => { _ = J.M(s_227, N.add, ref S[146], egg_8(0.075d, 0.12d, 0.13d, default(Val), default(Val), default(Val)), O_228, J.A((J.N(e_238) * 0.14d), 0.2d, (-0.16d)));
_ = J.M(s_227, N.add, ref S[147], egg_8(0.05d, 0.035d, 0.12d, default(Val), default(Val), default(Val)), Y_230, J.A((J.N(e_238) * 0.14d), 0.04d, (-0.06d)));
_ = J.M(s_227, N.add, ref S[148], tube_10(J.A(J.A((J.N(e_238) * 0.09d), 0.34d, 0.12d), J.A((J.N(e_238) * 0.1d), 0.18d, 0.2d), J.A((J.N(e_238) * 0.09d), 0.05d, 0.2d)), J.A(0.05d, 0.038d, 0.045d), 8d, 0d, default(Val)), J.F1((_40, v_239) => ((J.Yn(v_239, ref S[150]) < 0.1d) ? C_4((Val)(Y_230)) : C_4((Val)(O_228)))));
return default(Val);
}));
_ = J.M(s_227, N.mesh, ref S[151], m_226, g_225);
Val tl_232 = J.New((Val)Sculpt_13);
_ = J.M(tl_232, N.add, ref S[152], tube_10(J.A(J.A(0d, 0d, 0d), J.A(0d, 0.02d, (-0.2d)), J.A(0d, 0.26d, (-0.36d)), J.A(0d, 0.52d, (-0.26d)), J.A(0d, 0.6d, (-0.06d)), J.A(0d, 0.48d, 0.02d)), J.A(0.05d, 0.09d, 0.13d, 0.14d, 0.11d, 0.03d), 12d, 26d, default(Val)), J.F1((_41, v_240) => ((Lib.Sin(((J.Yn(v_240, ref S[155]) * 26d) - (J.Zn(v_240, ref S[156]) * 8d))) > 0.35d) ? C_4((Val)(Y_230)) : C_4((Val)(O_228)))));
tm_233 = J.M(tl_232, N.mesh, ref S[157], m_226, g_225, J.A(0d, 0.28d, (-0.24d)));
hd_234 = J.New((Val)Sculpt_13);
_ = J.M(hd_234, N.add, ref S[158], egg_8(0.2d, 0.17d, 0.19d, J.F1((_42, v_241) => { if ((J.Zn(v_241, ref S[160]) > 0d)) { double k_242 = (1d - (J.Zn(v_241, ref S[161]) * 1.5d));
_ = J.Set(v_241, N.x, ref S[163], (J.Xn(v_241, ref S[162]) * k_242));
_ = J.Set(v_241, N.y, ref S[165], (J.Yn(v_241, ref S[164]) * (k_242 * 1.05d)));
}
return default(Val);
}), default(Val), default(Val)), O_228);
_ = J.M(hd_234, N.add, ref S[166], egg_8(0.085d, 0.06d, 0.07d, default(Val), default(Val), default(Val)), K_229, J.A(0d, (-0.05d), 0.145d));
_ = J.M(hd_234, N.add, ref S[167], egg_8(0.028d, 0.022d, 0.02d, Val.Null, 8d, default(Val)), 3811408d, J.A(0d, (-0.02d), 0.212d));
_ = J.M(hd_234, N.pair, ref S[168], J.F1((_43, e_243) => { _ = eye_17(hd_234, (J.N(e_243) * 0.1d), 0.025d, 0.125d, 0.05d, (J.N(e_243) * 0.6d));
_ = J.M(hd_234, N.add, ref S[169], egg_8(0.03d, 0.018d, 0.012d, Val.Null, 8d, default(Val)), Y_230, J.A((J.N(e_243) * 0.09d), 0.105d, 0.115d), J.A(0d, (J.N(e_243) * 0.6d), (J.N(e_243) * (-0.3d))));
return default(Val);
}));
h_235 = J.M(hd_234, N.mesh, ref S[170], m_226, g_225, J.A(0d, 0.56d, 0.14d));
ears_236 = J.M(J.A((-1d), 1d), N.map, ref S[171], J.F1((_44, e_244) => { Val q_245 = J.New((Val)Sculpt_13);
_ = J.M(q_245, N.add, ref S[172], egg_8(0.095d, 0.24d, 0.035d, J.F2((_45, v_247, u_248) => { _ = J.Set(v_247, N.x, ref S[177], (J.Xn(v_247, ref S[173]) * ((J.Yn(u_248, ref S[175]) > 0d) ? (1d - (J.Yn(u_248, ref S[176]) * 0.45d)) : 1d)));
return default(Val);
}), default(Val), default(Val)), O_228, J.A(0d, 0.2d, 0d));
_ = J.M(q_245, N.add, ref S[178], egg_8(0.06d, 0.18d, 0.03d, J.F2((_46, v_249, u_250) => { _ = J.Set(v_249, N.x, ref S[183], (J.Xn(v_249, ref S[179]) * ((J.Yn(u_250, ref S[181]) > 0d) ? (1d - (J.Yn(u_250, ref S[182]) * 0.45d)) : 1d)));
return default(Val);
}), default(Val), default(Val)), 16758984d, J.A(0d, 0.19d, 0.014d));
Val o_246 = J.M(q_245, N.mesh, ref S[184], m_226, h_235, J.A((J.N(e_244) * 0.1d), 0.11d, (-0.03d)));
_ = J.Set(J.Get(o_246, N.rotation, ref S[186]), N.z, ref S[187], ((-J.N(e_244)) * 0.45d));
return o_246;
}));
return J.O(L3, g_225, J.F2((self47, t_251, go_252) => { double tw_253 = default(double);
_ = J.Set(J.Get(tm_233, N.rotation, ref S[189]), N.z, ref S[190], (Lib.Sin((J.N(t_251) * (J.T(go_252) ? 11d : 2d))) * 0.22d));
tw_253 = (Lib.Max(0d, (Lib.Sin((J.N(t_251) * 2.3d)) - 0.85d)) * 2.4d);
_ = J.M(ears_236, N.forEach, ref S[191], J.F2((_48, q_254, i_255) => { _ = J.Set(J.Get(q_254, N.rotation, ref S[193]), N.x, ref S[194], (J.T(go_252) ? (-0.7d) : ((-tw_253) * (J.T(i_255) ? 1d : 0.2d))));
return default(Val);
}));
_ = J.Set(J.Get(h_235, N.rotation, ref S[196]), N.y, ref S[197], (J.T(go_252) ? 0d : (Lib.Sin((J.N(t_251) * 0.8d)) * 0.4d)));
return default(Val);
}));
}));
BEASTS_24 = J.O(L5, J.F1((self49, g_307) => { double B_308 = default(double);
double D_309 = default(double);
double I_310 = default(double);
Val iron_312 = default(Val);
Val t_315 = default(Val);
Val a_318 = default(Val);
B_308 = 13672528d;
D_309 = 9069104d;
I_310 = 5657696d;
Val brass_311 = skin_7(J.O(L6, 2759174d, 4d));
iron_312 = skin_7(J.O(L7, 4d));
Val rivets_313(Val s_321, double n_322, double R_323, double y_324, double z_325, double c_326) { { double k_327 = 0d;
for (; (k_327 < n_322); k_327++) { { double a_328 = ((k_327 / n_322) * TAU_5);
_ = J.M(s_321, N.add, ref S[198], egg_8(0.07d, 0.07d, 0.05d, Val.Null, 8d, default(Val)), c_326, J.A((Lib.Sin(a_328) * R_323), (y_324 + (Lib.Cos(a_328) * R_323)), z_325));
} } }
return default(Val);
}
Val legs_314 = J.M(J.A((-1d), 1d), N.map, ref S[199], J.F1((_51, e_329) => { Val h_330 = grp_19(g_307, J.A((J.N(e_329) * 0.95d), 3d, 0d));
Val s_331 = J.New((Val)Sculpt_13);
_ = J.M(s_331, N.add, ref S[200], egg_8(0.5d, 0.45d, 0.5d, default(Val), default(Val), default(Val)), I_310, J.A(0d, (-0.1d), 0d));
_ = J.M(s_331, N.add, ref S[201], tube_10(J.A(J.A(0d, (-0.2d), 0d), J.A(0d, (-1.3d), 0.05d)), J.A(0.34d, 0.3d), 14d, 0d, default(Val)), I_310);
_ = J.M(s_331, N.add, ref S[202], egg_8(0.44d, 0.42d, 0.46d, default(Val), default(Val), default(Val)), B_308, J.A(0d, (-1.4d), 0.1d));
_ = J.M(s_331, N.add, ref S[203], lathe_11(J.M(J.A(J.A(0.32d, (-1.6d)), J.A(0.55d, (-2.3d)), J.A(0.68d, (-2.75d)), J.A(0.7d, (-2.95d)), J.A(0.01d, (-2.97d))), N.reverse, ref S[204]), default(Val), 28d), B_308);
_ = J.M(s_331, N.add, ref S[205], egg_8(0.62d, 0.3d, 0.95d, J.F1((_52, v_332) => { _ = J.Set(v_332, N.y, ref S[207], Lib.Max(J.Yn(v_332, ref S[206]), (-0.12d)));
return default(Val);
}), 22d, 2.6d), D_309, J.A(0d, (-2.86d), 0.3d));
_ = J.M(s_331, N.mesh, ref S[208], iron_312, h_330);
return h_330;
}));
t_315 = J.New((Val)Sculpt_13);
_ = J.M(t_315, N.add, ref S[209], egg_8(1.65d, 1.5d, 1.15d, J.F2((_53, v_333, u_334) => { double k_335 = (1d + (J.Yn(u_334, ref S[210]) * 0.12d));
_ = J.Set(v_333, N.x, ref S[212], (J.Xn(v_333, ref S[211]) * k_335));
return default(Val);
}), 40d, 3.4d), B_308, J.A(0d, 4.5d, 0d));
{ Arr t24 = (kept16 ??= J.It(J.A(3.45d, 5.6d))); for (int it24 = 0; it24 < t24.n; it24++) { Val y_336 = t24.a[it24];
{ _ = J.M(t_315, N.add, ref S[213], egg_8(1.68d, 0.12d, 1.2d, Val.Null, 36d, 3d), D_309, J.A(0d, y_336, 0d));
} } }
_ = J.M(t_315, N.add, ref S[214], lathe_11(J.A(J.A(0.6d, 0d), J.A(0.75d, 0.12d), J.A(0.62d, 0.3d), J.A(0.5d, 0.32d)), default(Val), 28d), D_309, J.A(0d, 5.85d, 0d));
_ = J.M(t_315, N.pair, ref S[215], J.F1((_54, e_337) => { _ = J.M(t_315, N.add, ref S[216], egg_8(0.72d, 0.62d, 0.72d, J.F1((_55, v_338) => { _ = J.Set(v_338, N.y, ref S[218], Lib.Max(J.Yn(v_338, ref S[217]), (-0.2d)));
return default(Val);
}), default(Val), default(Val)), B_308, J.A((J.N(e_337) * 1.85d), 5.35d, 0d), J.A(0d, 0d, (J.N(e_337) * (-0.35d))));
_ = J.M(t_315, N.add, ref S[219], tube_10(J.A(J.A((J.N(e_337) * 0.95d), 5.9d, 0.75d), J.A((J.N(e_337) * 1.25d), 4.6d, 1.12d), J.A((J.N(e_337) * 0.95d), 3.35d, 0.95d)), J.A(0.07d, 0.09d, 0.07d), 8d, 0d, default(Val)), D_309);
return default(Val);
}));
_ = J.M(t_315, N.add, ref S[220], lathe_11(J.A(J.A(0.86d, (-0.06d)), J.A(1d, 0.02d), J.A(1d, 0.12d), J.A(0.84d, 0.16d)), default(Val), 28d), D_309, J.A(0d, 4.4d, 1.02d), J.A((Math.PI / 2d), 0d, 0d));
_ = rivets_313(t_315, 10d, 0.93d, 4.4d, 1.2d, 15782026d);
_ = J.M(t_315, N.add, ref S[221], egg_8(0.82d, 0.8d, 0.82d, J.F1((_56, v_339) => { _ = J.Set(v_339, N.y, ref S[223], Lib.Max(J.Yn(v_339, ref S[222]), (-0.45d)));
return default(Val);
}), default(Val), default(Val)), B_308, J.A(0d, 6.62d, 0.05d));
_ = J.M(t_315, N.add, ref S[224], egg_8(0.88d, 0.12d, 0.9d, default(Val), default(Val), default(Val)), D_309, J.A(0d, 6.25d, 0.05d));
_ = J.M(t_315, N.add, ref S[225], blade_12((Val)(1.5d), 0.5d, 0d, 0.3d), 12077114d, J.A(0d, 7.05d, 0.75d), J.A((-1.45d), 0d, 0d), J.A(0.4d, 1d, 1d));
_ = J.M(t_315, N.add, ref S[226], egg_8(0.09d, 0.42d, 0.85d, default(Val), default(Val), default(Val)), 12077114d, J.A(0d, 7.3d, (-0.05d)));
_ = J.M(t_315, N.add, ref S[227], lathe_11(J.A(J.A(0.36d, (-0.06d)), J.A(0.46d, 0.02d), J.A(0.44d, 0.14d), J.A(0.32d, 0.14d)), default(Val), 28d), D_309, J.A(0d, 6.62d, 0.78d), J.A((Math.PI / 2d), 0d, 0d));
{ double k_340 = (-2d);
for (; (k_340 <= 2d); k_340++) { { _ = J.M(t_315, N.add, ref S[228], egg_8(0.05d, 0.16d, 0.05d, Val.Null, 8d, default(Val)), D_309, J.A((k_340 * 0.14d), 6.08d, (0.86d - (Math.Abs(k_340) * 0.04d))));
} } }
Val torso_316 = J.M(t_315, N.mesh, ref S[229], brass_311, g_307);
Val eye_317 = glowEye_20(g_307, g_307, egg_8(0.3d, 0.3d, 0.16d, default(Val), default(Val), default(Val)), 10152191d, J.A(0d, 6.62d, 0.86d), 0d);
a_318 = J.New((Val)Sculpt_13);
_ = J.M(a_318, N.pair, ref S[230], J.F1((_57, e_341) => { _ = J.M(a_318, N.add, ref S[231], tube_10(J.A(J.A((J.N(e_341) * 1.95d), 5.2d, 0d), J.A((J.N(e_341) * 2.2d), 4.3d, 0d), J.A((J.N(e_341) * 2.1d), 3.5d, 0.3d)), J.A(0.3d, 0.26d, 0.28d), 12d, 0d, default(Val)), I_310);
_ = J.M(a_318, N.add, ref S[232], egg_8(0.36d, 0.34d, 0.36d, default(Val), default(Val), default(Val)), B_308, J.A((J.N(e_341) * 2.2d), 4.25d, 0d));
_ = J.M(a_318, N.add, ref S[233], lathe_11(J.A(J.A(0.36d, (-0.5d)), J.A(0.46d, 0d), J.A(0.34d, 0.5d)), default(Val), 28d), B_308, J.A((J.N(e_341) * 2.12d), 3.4d, 0.28d), J.A((-0.3d), 0d, 0d));
_ = J.M(a_318, N.add, ref S[234], egg_8(0.44d, 0.42d, 0.46d, Val.Null, 20d, 2.8d), D_309, J.A((J.N(e_341) * 2.08d), 2.72d, 0.5d));
{ double k_342 = 0d;
for (; (k_342 < 3d); k_342++) { { _ = J.M(a_318, N.add, ref S[235], egg_8(0.12d, 0.26d, 0.16d, default(Val), default(Val), default(Val)), D_309, J.A(((J.N(e_341) * 2.08d) + ((k_342 - 1d) * 0.26d)), 2.4d, 0.66d));
} } }
return default(Val);
}));
_ = J.M(a_318, N.add, ref S[236], egg_8(1d, 0.45d, 0.8d, default(Val), default(Val), default(Val)), I_310, J.A(0d, 3d, 0d));
_ = J.M(a_318, N.mesh, ref S[237], iron_312, g_307);
Val d_319 = J.New((Val)Sculpt_13);
_ = J.M(d_319, N.add, ref S[238], egg_8(0.84d, 0.84d, 0.14d, default(Val), default(Val), default(Val)), I_310, J.A(0d, 0d, 0d));
{ Arr t25 = (kept17 ??= J.It(J.A((-0.35d), 0d, 0.35d))); for (int it25 = 0; it25 < t25.n; it25++) { Val q_343 = t25.a[it25];
{ _ = J.M(d_319, N.add, ref S[239], egg_8((0.55d - (Math.Abs(J.N(q_343)) * 0.4d)), 0.06d, 0.07d, Val.Null, 12d, default(Val)), 3025974d, J.A(0d, q_343, 0.14d));
} } }
_ = rivets_313(d_319, 8d, 0.66d, 0d, 0.09d, 9078932d);
Val door_320 = J.M(d_319, N.mesh, ref S[240], iron_312, g_307, J.A(0d, 4.4d, 1.12d));
return J.O(L8, legs_314, torso_316, eye_317, door_320, brass_311);
}), J.F2((self58, g_344, mat_345) => { Val s_346 = default(Val);
Val D_347 = default(Val);
s_346 = J.New((Val)Sculpt_13);
D_347 = mix_14(9079472d, 16777215d);
_ = J.M(s_346, N.add, ref S[241], lathe_11(J.A(J.A(0.25d, (-0.6d)), J.A(0.75d, 0.4d), J.A(1.05d, 1.6d), J.A(1.15d, 2.8d), J.A(1.35d, 3.9d), J.A(1.2d, 4.5d), J.A(0.6d, 4.95d), J.A(0.3d, 5d)), J.F3((_59, v_351, a_352, k_353) => { double f_354 = (1d - J.N(k_353));
_ = J.M(v_351, N.multiplyScalar, ref S[242], 1d);
double w_355 = ((1d + ((f_354 * 0.24d) * Lib.Sin((J.N(a_352) * 7d)))) + ((f_354 * 0.1d) * Lib.Sin(((J.N(a_352) * 13d) + 1d))));
_ = J.Set(v_351, N.x, ref S[244], (J.Xn(v_351, ref S[243]) * w_355));
_ = J.Set(v_351, N.z, ref S[246], (J.Zn(v_351, ref S[245]) * (w_355 * 0.9d)));
_ = J.Set(v_351, N.z, ref S[248], (J.Zn(v_351, ref S[247]) - ((f_354 * f_354) * 0.8d)));
_ = J.Set(v_351, N.y, ref S[250], (J.Yn(v_351, ref S[249]) + (Math.Pow(f_354, 3d) * ((Lib.Sin((J.N(a_352) * 5d)) * 0.8d) + (Lib.Sin(((J.N(a_352) * 9d) + 2d)) * 0.45d)))));
return default(Val);
}), 56d), J.F1((_60, v_356) => J.C(D_347, (J.Yn(v_356, ref S[251]) / 5d))));
_ = J.M(s_346, N.pair, ref S[252], J.F1((_61, e_357) => { _ = J.M(s_346, N.add, ref S[253], tube_10(J.A(J.A((J.N(e_357) * 0.95d), 4.25d, 0d), J.A((J.N(e_357) * 1.75d), 3.5d, 0.4d), J.A((J.N(e_357) * 2d), 2.7d, 1.2d)), J.A(0.36d, 0.42d, 0.62d), 14d, 0d, default(Val)), J.F1((_62, v_358) => J.C(D_347, (J.Yn(v_358, ref S[254]) / 5d))));
{ double k_359 = 0d;
for (; (k_359 < 4d); k_359++) { { _ = J.M(s_346, N.add, ref S[255], tube_10(J.A(J.A(0d, 0d, 0d), J.A((J.N(e_357) * 0.05d), (-0.3d), 0.3d), J.A(0d, (-0.75d), 0.42d)), J.A(0.075d, 0.06d, 0.01d), 7d, 0d, default(Val)), 14673151d, J.A(((J.N(e_357) * 2d) + ((k_359 - 1.5d) * 0.2d)), 2.75d, 1.35d));
} } }
{ double k_360 = 0d;
for (; (k_360 < 5d); k_360++) { { _ = J.M(s_346, N.add, ref S[256], blade_12((Val)((1.1d - ((k_360 % 2d) * 0.4d))), 0.34d, 0.25d, 0.35d), 11053260d, J.A((J.N(e_357) * (1.8d + ((k_360 % 3d) * 0.14d))), 2.75d, (0.75d + (k_360 * 0.1d))), J.A(Math.PI, k_360, 0d));
} } }
return default(Val);
}));
Val body_348 = J.M(s_346, N.mesh, ref S[257], mat_345, g_344);
Val h_349 = J.New((Val)Sculpt_13);
_ = J.M(h_349, N.add, ref S[258], egg_8(0.98d, 1.05d, 1d, J.F2((_63, v_361, u_362) => { if ((J.Zn(u_362, ref S[260]) > 0.25d)) { double k_363 = Lib.Hypot(J.Xn(u_362, ref S[261]), ((J.Yn(u_362, ref S[262]) * 0.85d) + 0.12d));
if ((k_363 < 0.72d)) { _ = J.Set(v_361, N.z, ref S[264], (J.Zn(v_361, ref S[263]) - ((0.72d - k_363) * 1.5d)));
}
}
if ((J.Yn(u_362, ref S[266]) > 0.4d)) { _ = J.Set(v_361, N.z, ref S[269], (J.Zn(v_361, ref S[267]) - ((J.Yn(u_362, ref S[268]) - 0.4d) * 1.5d)));
_ = J.Set(v_361, N.y, ref S[272], (J.Yn(v_361, ref S[270]) + ((J.Yn(u_362, ref S[271]) - 0.4d) * 0.45d)));
}
return default(Val);
}), 40d, default(Val)), J.F1((_64, v_364) => ((((J.Zn(v_364, ref S[274]) > 0d) && (J.Zn(v_364, ref S[276]) < 0.62d)) && (Lib.Hypot(J.Xn(v_364, ref S[279]), ((J.Yn(v_364, ref S[280]) * 0.85d) + 0.12d)) < 0.68d)) ? C_4((Val)(2368572d)) : C_4((Val)(15790335d)))));
Val headM_350 = J.M(h_349, N.mesh, ref S[281], mat_345, g_344, J.A(0d, 5.35d, 0.1d));
_ = J.Set(body_348, N.castShadow, ref S[283], J.Set(headM_350, N.castShadow, ref S[282], false));
return J.O(L9, body_348, headM_350, J.M(J.A((-1d), 1d), N.map, ref S[284], J.F1((_65, e_365) => glowEye_20(g_344, g_344, lidded_21(0.19d, e_365, 0.35d, 0.5d), 14214399d, J.A((J.N(e_365) * 0.3d), 5.33d, 0.72d), 0d))));
}), J.F2((self66, b_366, hide_367) => { Val h_373 = default(Val);
Val s_368 = J.New((Val)Sculpt_13);
Val back_369 = mix_14(16045728d, 16777215d);
double A_370 = 15255690d;
Val pts_371 = J.A(J.A(0d, (-2d), 0d), J.A(0d, 0.4d, (-0.2d)), J.A(0d, 2.4d, (-1d)), J.A(0d, 4.4d, (-1.6d)), J.A(0d, 6.1d, (-1.3d)), J.A(0d, 6.75d, (-0.2d)));
_ = J.M(s_368, N.add, ref S[285], tube_10(pts_371, J.A(1.5d, 1.45d, 1.3d, 1.15d, 1d, 0.95d), 26d, 90d, J.F1((_67, t_374) => (Val)((1d + (0.07d * Math.Pow(Math.Abs(Lib.Sin((J.N(t_374) * 34d))), 0.5d)))))), J.F1((_68, v_375) => ((J.Zn(v_375, ref S[290]) > (((-0.75d) - (Lib.Max(0d, (J.Yn(v_375, ref S[291]) - 5d)) * (-0.9d))) + ((J.Yn(v_375, ref S[293]) < 1d) ? 1.2d : 0d))) ? C_4((Val)(16773328d)) : C_4((Val)(13146722d)))));
{ double k_376 = 0d;
for (; (k_376 < 9d); k_376++) { { double t_377 = (0.12d + (k_376 * 0.095d));
Val c_378 = J.M((Val)new Three.CatmullRomCurve3(J.M(pts_371, N.map, ref S[294], J.F1((_69, q_379) => J.CSN(V_3_v, default(Val), J.A0().AddAll(q_379))))), N.getPoint, ref S[295], t_377);
_ = J.M(s_368, N.add, ref S[296], egg_8((0.75d - (k_376 * 0.045d)), 0.34d, 0.6d, J.F2((_70, v_380, u_381) => { if ((J.Zn(u_381, ref S[298]) < 0d)) { _ = J.Set(v_380, N.y, ref S[302], (J.Yn(v_380, ref S[299]) + ((J.Zn(u_381, ref S[300]) * J.Zn(u_381, ref S[301])) * 0.35d)));
}
return default(Val);
}), default(Val), default(Val)), 9067060d, J.A(J.X(c_378, ref S[303]), (J.Yn(c_378, ref S[304]) + 0.1d), ((J.Zn(c_378, ref S[305]) - 1.12d) + (k_376 * 0.045d))), J.A(0.5d, 0d, 0d));
} } }
_ = J.M(s_368, N.mesh, ref S[306], hide_367, b_366);
Val head_372 = grp_19(b_366, J.A(0d, 6.75d, (-0.1d)));
h_373 = J.New((Val)Sculpt_13);
_ = J.M(h_373, N.add, ref S[307], egg_8(1.05d, 0.95d, 0.9d, default(Val), default(Val), default(Val)), 12092750d, J.A(0d, 0d, 0.15d));
{ double k_382 = 0d;
for (; (k_382 < 4d); k_382++) { { double a_383 = ((Math.PI / 4d) + ((k_382 * Math.PI) / 2d));
double sx_384 = Lib.Sin(a_383);
double cy_385 = Lib.Cos(a_383);
Val pt_386 = J.New((Val)Sculpt_13);
_ = J.M(pt_386, N.add, ref S[308], egg_8(0.5d, 0.17d, 0.85d, J.F2((_71, v_387, u_388) => { _ = J.Set(v_387, N.x, ref S[311], (J.Xn(v_387, ref S[309]) * (1d - (Lib.Max(0d, J.Zn(u_388, ref S[310])) * 0.55d))));
_ = J.Set(v_387, N.y, ref S[317], (J.Yn(v_387, ref S[312]) + ((J.Zn(u_388, ref S[313]) * J.Zn(u_388, ref S[314])) * ((J.Zn(u_388, ref S[316]) > 0d) ? (-0.18d) : 0d))));
return default(Val);
}), default(Val), default(Val)), J.F1((_72, v_389) => ((J.Yn(v_389, ref S[319]) < (-0.02d)) ? C_4((Val)(13656154d)) : C_4((Val)(13144666d)))), J.A(0d, 0.52d, 1.15d), J.A((-0.42d), 0d, 0d));
{ double j_390 = 0d;
for (; (j_390 < 4d); j_390++) { { { Arr t26 = (kept18 ??= J.It(J.A((-1d), 1d))); for (int it26 = 0; it26 < t26.n; it26++) { Val e_391 = t26.a[it26];
{ _ = J.M(pt_386, N.add, ref S[320], tube_10(J.A(J.A(0d, 0d, 0d), J.A(0d, (-0.2d), 0.02d)), J.A(0.07d, 0.01d), 6d, 0d, default(Val)), 16774364d, J.A((J.N(e_391) * (0.36d - (j_390 * 0.07d))), (0.42d + (j_390 * 0.09d)), (0.85d + (j_390 * 0.28d))));
} } }
} } }
_ = J.M(h_373, N.put, ref S[321], J.M(pt_386, N.geo, ref S[322]), 16777215d, J.M((Val)new Three.Matrix4(), N.makeRotationZ, ref S[323], (-a_383)));
_ = Lib.Quick_tail(h_373, pt_386);
} } }
_ = J.M(h_373, N.add, ref S[324], egg_8(0.55d, 0.55d, 0.2d, default(Val), default(Val), default(Val)), 4856348d, J.A(0d, 0d, 0.92d));
_ = J.M(h_373, N.pair, ref S[325], J.F1((_73, e_392) => { { double k_393 = 0d;
for (; (k_393 < 2d); k_393++) { { _ = J.M(h_373, N.add, ref S[326], tube_10(J.A(J.A((J.N(e_392) * 0.6d), (0.6d - (k_393 * 0.25d)), (-0.2d)), J.A((J.N(e_392) * 1.05d), (1.05d - (k_393 * 0.4d)), (-0.7d)), J.A((J.N(e_392) * 1.2d), (1.2d - (k_393 * 0.6d)), (-1.4d))), J.A(0.16d, 0.1d, 0.01d), 8d, 0d, default(Val)), 8014380d);
} } }
return default(Val);
}));
_ = J.M(h_373, N.mesh, ref S[327], hide_367, head_372);
{ Arr t27 = (kept19 ??= J.It(J.A((-1d), 1d))); for (int it27 = 0; it27 < t27.n; it27++) { Val e_394 = t27.a[it27];
{ _ = glowEye_20(b_366, head_372, lidded_21(0.2d, e_394, 0.35d, 0.4d), 16742954d, J.A((J.N(e_394) * 0.72d), 0.62d, 0.72d), (J.N(e_394) * 0.7d));
} } }
return J.O(L10, head_372);
}), J.F2((self74, g_395, body_396) => { Val s_397 = default(Val);
double N_398 = default(double);
double D_399 = default(double);
double P_400 = default(double);
Val belly_401 = default(Val);
s_397 = J.New((Val)Sculpt_13);
N_398 = 9084624d;
D_399 = 5925530d;
P_400 = 16777215d;
belly_401 = mix_14(P_400, N_398);
Val pale_402 = body_396;
_ = J.M(s_397, N.add, ref S[328], egg_8(0.85d, 0.82d, 1.6d, J.F2((_75, v_404, u_405) => { if ((J.Zn(u_405, ref S[330]) < 0d)) { _ = J.Set(v_404, N.x, ref S[333], (J.Xn(v_404, ref S[331]) * (1d + (J.Zn(u_405, ref S[332]) * 0.4d))));
_ = J.Set(v_404, N.y, ref S[336], (J.Yn(v_404, ref S[334]) * (1d + (J.Zn(u_405, ref S[335]) * 0.35d))));
}
return default(Val);
}), default(Val), default(Val)), J.F1((_76, v_406) => J.C(belly_401, ((J.Yn(v_406, ref S[337]) * 1.6d) + 1d))));
_ = J.MN(s_397, N.shag, ref S[338], J.L(J.A(0d, 0.02d, 0.1d), J.A(0.86d, 0.8d, 1.45d), 190d, 0.42d, 0.14d, J.F1((_77, u_407) => J.C(belly_401, ((J.Yn(u_407, ref S[339]) * 1.4d) + 1d))), 0.8d));
_ = J.M(s_397, N.add, ref S[340], tube_10(J.A(J.A(0d, 0.2d, 1d), J.A(0d, 0.55d, 1.5d), J.A(0d, 0.75d, 1.85d)), J.A(0.6d, 0.55d, 0.5d), 16d, 0d, default(Val)), N_398);
_ = J.M(s_397, N.add, ref S[341], egg_8(0.54d, 0.5d, 0.56d, default(Val), default(Val), default(Val)), N_398, J.A(0d, 0.8d, 1.85d));
_ = J.M(s_397, N.add, ref S[342], egg_8(0.4d, 0.3d, 0.3d, default(Val), default(Val), default(Val)), P_400, J.A(0d, 0.62d, 2.08d));
_ = J.M(s_397, N.add, ref S[343], tube_10(J.A(J.A(0d, 0.72d, 2.25d), J.A(0d, 0.72d, 2.62d), J.A(0d, 0.42d, 2.84d)), J.A(0.21d, 0.17d, 0.015d), 12d, 0d, default(Val)), 15775804d);
_ = J.M(s_397, N.pair, ref S[344], J.F1((_78, e_408) => { _ = J.M(s_397, N.add, ref S[345], egg_8(0.12d, 0.05d, 0.3d, default(Val), default(Val), default(Val)), D_399, J.A((J.N(e_408) * 0.3d), 1.02d, 2.12d), J.A(0.35d, (J.N(e_408) * 0.35d), (J.N(e_408) * (-0.35d))));
{ double k_409 = 0d;
for (; (k_409 < 3d); k_409++) { { _ = J.M(s_397, N.add, ref S[346], blade_12((Val)((0.95d - (k_409 * 0.15d))), 0.2d, (-0.25d), 0.35d), (J.T(k_409) ? N_398 : 16769162d), J.A((J.N(e_408) * (0.12d + (k_409 * 0.1d))), 1.15d, (1.75d - (k_409 * 0.1d))), J.A(((-1.15d) - (k_409 * 0.18d)), 0d, ((-J.N(e_408)) * 0.3d)));
} } }
_ = J.M(s_397, N.add, ref S[347], tube_10(J.A(J.A((J.N(e_408) * 0.35d), (-0.6d), 0.1d), J.A((J.N(e_408) * 0.38d), (-0.95d), 0.15d)), J.A(0.2d, 0.1d), 10d, 0d, default(Val)), D_399);
{ double k_410 = (-1d);
for (; (k_410 <= 1d); k_410++) { { _ = J.M(s_397, N.add, ref S[348], tube_10(J.A(J.A((J.N(e_408) * 0.38d), (-0.95d), 0.15d), J.A(((J.N(e_408) * 0.38d) + (k_410 * 0.14d)), (-1.05d), 0.42d), J.A(((J.N(e_408) * 0.38d) + (k_410 * 0.17d)), (-1.22d), 0.5d)), J.A(0.07d, 0.06d, 0.01d), 7d, 0d, default(Val)), 14723136d);
} } }
return default(Val);
}));
{ double k_411 = (-3d);
for (; (k_411 <= 3d); k_411++) { { _ = J.M(s_397, N.add, ref S[349], blade_12((Val)((1.7d - (Math.Abs(k_411) * 0.12d))), 0.42d, 0.06d, 0.35d), J.F1((_79, v_412) => ((J.Yn(v_412, ref S[351]) > 1.15d) ? C_4((Val)(P_400)) : C_4((Val)(D_399)))), J.A((k_411 * 0.1d), (0.1d + (Math.Abs(k_411) * (-0.02d))), (-1.2d)), J.A((((-Math.PI) / 2d) - 0.08d), 0d, (k_411 * 0.17d)));
} } }
_ = J.M(s_397, N.mesh, ref S[352], body_396, g_395);
Val wings_403 = J.M(J.A((-1d), 1d), N.map, ref S[353], J.F1((_80, e_413) => { Val w_414 = grp_19(g_395, J.A((J.N(e_413) * 0.7d), 0.3d, 0.2d));
Val q_415 = J.New((Val)Sculpt_13);
_ = J.Set(w_414, N.sd, ref S[354], e_413);
_ = J.M(q_415, N.add, ref S[355], tube_10(J.A(J.A(0d, 0d, 0.2d), J.A((J.N(e_413) * 1.3d), 0.12d, 0.5d), J.A((J.N(e_413) * 2.7d), 0.08d, 0.25d)), J.A(0.34d, 0.24d, 0.13d), 12d, 0d, default(Val)), N_398);
{ double k_416 = 0d;
for (; (k_416 < 13d); k_416++) { { double L_420 = default(double);
double t_417 = (k_416 / 12d);
double x_418 = (0.15d + (t_417 * 2.7d));
double a_419 = (0.1d + ((t_417 * t_417) * 1.25d));
L_420 = ((1.5d + (t_417 * 0.95d)) - ((t_417 > 0.9d) ? 0.25d : 0d));
_ = J.M(q_415, N.add, ref S[356], blade_12((Val)(L_420), 0.46d, 0.05d, 0.35d), J.F1((_81, v_421) => ((J.Yn(v_421, ref S[358]) > (L_420 * 0.72d)) ? C_4((Val)(P_400)) : C_4((Val)(D_399)))), J.A((J.N(e_413) * x_418), (0.02d + ((k_416 % 2d) * 0.02d)), (0.35d - (t_417 * 0.15d))), J.A(((-Math.PI) / 2d), 0d, ((-J.N(e_413)) * a_419)));
if ((k_416 < 11d)) { _ = J.M(q_415, N.add, ref S[359], blade_12((Val)((L_420 * 0.52d)), 0.42d, 0.1d, 0.35d), N_398, J.A((J.N(e_413) * x_418), 0.12d, (0.42d - (t_417 * 0.12d))), J.A((((-Math.PI) / 2d) + 0.06d), 0d, (((-J.N(e_413)) * a_419) * 0.9d)));
}
if ((k_416 < 10d)) { _ = J.M(q_415, N.add, ref S[360], blade_12((Val)((L_420 * 0.28d)), 0.36d, 0.12d, 0.35d), 12110058d, J.A((J.N(e_413) * x_418), 0.2d, (0.46d - (t_417 * 0.1d))), J.A((((-Math.PI) / 2d) + 0.1d), 0d, (((-J.N(e_413)) * a_419) * 0.8d)));
}
} } }
_ = J.M(q_415, N.mesh, ref S[361], body_396, w_414);
return w_414;
}));
{ Arr t28 = (kept20 ??= J.It(J.A((-1d), 1d))); for (int it28 = 0; it28 < t28.n; it28++) { Val e_422 = t28.a[it28];
{ _ = glowEye_20(g_395, g_395, lidded_21(0.13d, e_422, 0.3d, 0.5d), 14217471d, J.A((J.N(e_422) * 0.36d), 0.92d, 2.2d), (J.N(e_422) * 0.7d));
} } }
return J.O(L11, wings_403);
}), J.F3((self82, par_423, mat_424, k_425) => { Val s_427 = default(Val);
Val P_428 = default(Val);
double G_429 = default(double);
Val wide_430 = default(Val);
Val tall_431 = default(Val);
Val g_426 = grp_19(par_423, default(Val));
s_427 = J.New((Val)Sculpt_13);
P_428 = mix_14(12111044d, 16777215d);
G_429 = 14200928d;
wide_430 = J.GetK(J.A(1d, 0.84d, 1.14d), k_425);
tall_431 = J.GetK(J.A(1.08d, 1.3d, 0.95d), k_425);
_ = J.M(s_427, N.add, ref S[362], egg_8((0.82d * J.N(wide_430)), (1d * J.N(tall_431)), 0.55d, J.F2((_83, v_434, u_435) => { if ((J.Zn(u_435, ref S[364]) < (-0.1d))) { _ = J.Set(v_434, N.z, ref S[365], (-0.05d));
}
if ((J.Yn(u_435, ref S[367]) < 0d)) { _ = J.Set(v_434, N.x, ref S[370], (J.Xn(v_434, ref S[368]) * (1d + (J.Yn(u_435, ref S[369]) * 0.28d))));
}
double n_436 = (Math.Exp((-Math.Pow((J.Xn(u_435, ref S[371]) * 6d), 2d))) * Math.Exp((-Math.Pow(((J.Yn(u_435, ref S[372]) - 0.05d) * 3.2d), 2d))));
_ = J.Set(v_434, N.z, ref S[375], (J.Zn(v_434, ref S[373]) + ((Lib.Max(0d, J.Zn(u_435, ref S[374])) * n_436) * 0.24d)));
{ Arr t29 = (kept21 ??= J.It(J.A((-1d), 1d))); for (int it29 = 0; it29 < t29.n; it29++) { Val e_437 = t29.a[it29];
{ double d_438 = Lib.Hypot(((J.Xn(u_435, ref S[376]) - (J.N(e_437) * 0.4d)) * 3.6d), ((J.Yn(u_435, ref S[377]) - 0.2d) * 5d));
if (((d_438 < 1d) && (J.Zn(u_435, ref S[379]) > 0d))) { _ = J.Set(v_434, N.z, ref S[381], (J.Zn(v_434, ref S[380]) - ((1d - d_438) * 0.22d)));
}
} } }
return default(Val);
}), 40d, default(Val)), J.F1((_84, v_439) => J.C(P_428, ((J.Yn(v_439, ref S[382]) * 0.5d) + 0.7d))));
_ = J.M(s_427, N.pair, ref S[383], J.F1((_85, e_440) => { _ = J.M(s_427, N.add, ref S[384], egg_8(0.2d, (0.1d + (J.Eq(k_425, (Val)(1d)) ? 0.05d : 0d)), 0.07d, J.F1((_86, v_441) => { _ = J.Set(v_441, N.y, ref S[388], (J.Yn(v_441, ref S[385]) + ((J.Xn(v_441, ref S[386]) * J.Xn(v_441, ref S[387])) * (-2.2d))));
return default(Val);
}), default(Val), default(Val)), 792084d, J.A(((J.N(e_440) * 0.33d) * J.N(wide_430)), (0.2d * J.N(tall_431)), 0.46d), J.A(0d, (J.N(e_440) * 0.3d), 0d));
_ = J.M(s_427, N.add, ref S[389], tube_10(J.A(J.A((J.N(e_440) * 0.12d), (0.42d * J.N(tall_431)), 0.52d), J.A(((J.N(e_440) * 0.36d) * J.N(wide_430)), (0.52d * J.N(tall_431)), 0.46d), J.A(((J.N(e_440) * 0.6d) * J.N(wide_430)), (0.36d * J.N(tall_431)), 0.3d)), J.A(0.035d, 0.06d, 0.02d), 8d, 0d, default(Val)), G_429);
_ = J.M(s_427, N.add, ref S[390], tube_10(J.A(J.A(((J.N(e_440) * 0.34d) * J.N(wide_430)), 0.02d, 0.48d), J.A(((J.N(e_440) * 0.33d) * J.N(wide_430)), (-0.28d), 0.46d)), J.A(0.045d, 0.012d), 7d, 0d, default(Val)), G_429);
return default(Val);
}));
Val mw_432 = J.GetK(J.A(0.2d, 0.14d, 0.27d), k_425);
Val mh_433 = J.GetK(J.A(0.22d, 0.3d, 0.15d), k_425);
_ = J.M(s_427, N.add, ref S[391], egg_8(J.N(J.Add(mw_432, (Val)(0.06d))), J.N(J.Add(mh_433, (Val)(0.06d))), 0.08d, default(Val), default(Val), default(Val)), G_429, J.A(0d, ((-0.46d) * J.N(tall_431)), 0.41d));
_ = J.M(s_427, N.add, ref S[392], egg_8(J.N(mw_432), J.N(mh_433), 0.1d, default(Val), default(Val), default(Val)), 792084d, J.A(0d, ((-0.46d) * J.N(tall_431)), 0.42d));
_ = J.M(s_427, N.add, ref S[393], egg_8(0.1d, 0.13d, 0.06d, default(Val), default(Val), default(Val)), G_429, J.A(0d, (0.66d * J.N(tall_431)), 0.42d));
_ = J.M(s_427, N.add, ref S[394], egg_8(0.055d, 0.075d, 0.05d, default(Val), default(Val), default(Val)), 10154200d, J.A(0d, (0.66d * J.N(tall_431)), 0.46d));
_ = J.M(s_427, N.add, ref S[395], tube_10(J.M((Val)J.A0().AddAll(Lib.Array(13d)), N.map, ref S[396], J.F2((_87, __442, i_443) => { double a_444 = ((-2.1d) + ((J.N(i_443) / 12d) * 4.2d));
return J.A(((Lib.Sin(a_444) * 0.86d) * J.N(wide_430)), ((Lib.Cos(a_444) * 1.02d) * J.N(tall_431)), 0d);
})), J.A(0.05d, 0.1d, 0.12d, 0.1d, 0.05d), 10d, 40d, default(Val)), G_429);
{ double i_445 = 0d;
for (; (i_445 < 9d); i_445++) { { double a_446 = ((-1.5d) + (i_445 * 0.375d));
_ = J.M(s_427, N.add, ref S[397], blade_12((Val)((0.55d + ((i_445 == 4d) ? 0.35d : ((i_445 % 2d) * 0.16d)))), 0.24d, (-0.25d), 0.35d), (J.T((i_445 % 2d)) ? 8046776d : 15267054d), J.A(((Lib.Sin(a_446) * 0.82d) * J.N(wide_430)), ((Lib.Cos(a_446) * 0.98d) * J.N(tall_431)), (-0.06d)), J.A(0d, 0d, (-a_446)));
} } }
{ double i_447 = 0d;
for (; (i_447 < 9d); i_447++) { { double x_448 = (((i_447 - 4d) * 0.17d) * J.N(wide_430));
_ = J.M(s_427, N.add, ref S[398], blade_12((Val)(((1.9d - (Math.Abs((i_447 - 4d)) * 0.13d)) + ((i_447 % 2d) * 0.3d))), 0.3d, (-0.35d), 0.35d), (J.T((i_447 % 2d)) ? 9097408d : 13625568d), J.A(x_448, (-0.3d), ((-0.12d) - ((i_447 % 2d) * 0.06d))), J.A(Math.PI, 0d, (x_448 * 0.25d)));
} } }
_ = J.M(s_427, N.mesh, ref S[399], mat_424, g_426);
return g_426;
}), J.F3((self88, g_449, stalkM_450, capM_451) => { Val s_452 = default(Val);
Val T_453 = default(Val);
double D_454 = default(double);
Val R_457 = default(Val);
s_452 = J.New((Val)Sculpt_13);
T_453 = mix_14(14206112d, 16774368d);
D_454 = 11045480d;
_ = J.M(s_452, N.add, ref S[400], lathe_11(J.A(J.A(0.9d, 0.02d), J.A(1.5d, 0.05d), J.A(1.55d, 0.4d), J.A(1.2d, 1.1d), J.A(1.02d, 2d), J.A(1.08d, 2.8d), J.A(1.05d, 3.3d), J.A(0.7d, 3.85d), J.A(0.02d, 4d)), J.F3((_89, v_459, a_460, k_461) => { double w_462 = (1d + ((0.03d * Lib.Sin((J.N(a_460) * 9d))) * (1d - J.N(k_461))));
_ = J.Set(v_459, N.x, ref S[402], (J.Xn(v_459, ref S[401]) * w_462));
_ = J.Set(v_459, N.z, ref S[404], (J.Zn(v_459, ref S[403]) * w_462));
return default(Val);
}), 36d), J.F1((_90, v_463) => J.C(T_453, (J.Yn(v_463, ref S[405]) / 3d))));
_ = J.M(s_452, N.add, ref S[406], lathe_11(J.A(J.A(1d, 0.25d), J.A(1.35d, 0.08d), J.A(1.62d, (-0.28d)), J.A(1.5d, (-0.22d)), J.A(1.05d, 0.1d)), J.F2((_91, v_464, a_465) => { _ = J.Set(v_464, N.y, ref S[410], (J.Yn(v_464, ref S[407]) + ((Lib.Sin((J.N(a_465) * 11d)) * 0.09d) * (Lib.Hypot(J.Xn(v_464, ref S[408]), J.Zn(v_464, ref S[409])) - 1d))));
return default(Val);
}), 60d), 16771272d, J.A(0d, 1.55d, 0d));
_ = J.M(s_452, N.pair, ref S[411], J.F1((_92, e_466) => { _ = J.M(s_452, N.add, ref S[412], tube_10(J.A(J.A((J.N(e_466) * 0.85d), 1.75d, 0.25d), J.A((J.N(e_466) * 1.45d), 1.35d, 0.5d), J.A((J.N(e_466) * 1.35d), 1d, 0.95d)), J.A(0.24d, 0.24d, 0.2d), 12d, 0d, default(Val)), J.M(J.C(T_453, 0.8d), N.getHex, ref S[413]));
_ = J.M(s_452, N.add, ref S[414], egg_8(0.3d, 0.27d, 0.3d, default(Val), default(Val), default(Val)), 16773336d, J.A((J.N(e_466) * 1.33d), 0.98d, 1d));
_ = J.M(s_452, N.add, ref S[415], egg_8(0.5d, 0.26d, 0.68d, default(Val), default(Val), default(Val)), D_454, J.A((J.N(e_466) * 0.62d), 0.18d, 0.95d));
_ = J.M(s_452, N.add, ref S[416], tube_10(J.A(J.A((J.N(e_466) * 0.12d), 2.42d, 1.02d), J.A((J.N(e_466) * 0.42d), 2.72d, 1d), J.A((J.N(e_466) * 0.78d), 2.68d, 0.78d)), J.A(0.07d, 0.1d, 0.03d), 8d, 0d, default(Val)), 8018498d);
_ = J.M(s_452, N.add, ref S[417], egg_8(0.24d, 0.13d, 0.08d, default(Val), default(Val), default(Val)), 15243904d, J.A((J.N(e_466) * 0.66d), 1.98d, 0.8d), J.A(0d, (J.N(e_466) * 0.6d), 0d));
return default(Val);
}));
_ = J.M(s_452, N.add, ref S[418], tube_10(J.A(J.A((-0.34d), 1.86d, 0.98d), J.A(0d, 1.98d, 1.05d), J.A(0.34d, 1.86d, 0.98d)), J.A(0.03d, 0.05d, 0.03d), 8d, 0d, default(Val)), 5913136d);
_ = J.M(s_452, N.add, ref S[419], egg_8(0.17d, 0.14d, 0.16d, default(Val), default(Val), default(Val)), 15781800d, J.A(0d, 2.2d, 1.06d));
Val stalk_455 = J.M(s_452, N.mesh, ref S[420], stalkM_450, g_449);
{ Arr t30 = (kept22 ??= J.It(J.A((-1d), 1d))); for (int it30 = 0; it30 < t30.n; it30++) { Val e_467 = t30.a[it30];
{ Val w_468 = glowEye_20(g_449, g_449, lidded_21(0.27d, e_467, 0.3d, 0.45d), 16774880d, J.A((J.N(e_467) * 0.42d), 2.4d, 0.93d), (J.N(e_467) * 0.3d));
Val pu_469 = glowEye_20(g_449, w_468, egg_8(0.1d, 0.13d, 0.05d, default(Val), default(Val), default(Val)), 2757664d, J.A(((-J.N(e_467)) * 0.04d), (-0.06d), 0.1d), 0d);
_ = J.Set(J.Get(pu_469, N.scale, ref S[422]), N.y, ref S[423], 0.9d);
} } }
Val c_456 = J.New((Val)Sculpt_13);
R_457 = mix_14(13118032d, 16738930d);
_ = J.M(c_456, N.add, ref S[424], lathe_11(J.A(J.A(0.35d, 0.02d), J.A(0.7d, (-0.06d)), J.A(0.95d, (-0.12d)), J.A(1.02d, (-0.02d)), J.A(0.98d, 0.2d), J.A(0.84d, 0.5d), J.A(0.58d, 0.8d), J.A(0.28d, 0.96d), J.A(0.01d, 1d)), J.F2((_93, v_470, a_471) => { if ((J.Yn(v_470, ref S[426]) < 0.1d)) { _ = J.Set(v_470, N.y, ref S[428], (J.Yn(v_470, ref S[427]) + (Lib.Sin((J.N(a_471) * 8d)) * 0.02d)));
}
return default(Val);
}), 44d), J.F1((_94, v_472) => (((J.Yn(v_472, ref S[430]) < (-0.03d)) && (Lib.Hypot(J.Xn(v_472, ref S[433]), J.Zn(v_472, ref S[434])) < 0.97d)) ? C_4((Val)(16770244d)) : J.C(R_457, J.Y(v_472, ref S[435])))));
{ double k_473 = 0d;
for (; (k_473 < 13d); k_473++) { { double a_474 = (k_473 * 2.4d);
double t_475 = (0.2d + (Math.Sqrt((k_473 / 13d)) * 0.68d));
double y_476 = (Math.Sqrt((1d - (t_475 * t_475))) * 0.98d);
double r_477 = (0.06d + (((k_473 * 7d) % 4d) * 0.024d));
Val o_478 = (Val)new Three.Object3D();
_ = J.M(J.Get(o_478, N.position, ref S[436]), N.set, ref S[437], (Lib.Cos(a_474) * t_475), y_476, (Lib.Sin(a_474) * t_475));
_ = J.M(o_478, N.lookAt, ref S[438], ((Lib.Cos(a_474) * t_475) * 2d), (y_476 * 2d), ((Lib.Sin(a_474) * t_475) * 2d));
_ = J.M(J.Get(o_478, N.scale, ref S[439]), N.set, ref S[440], r_477, r_477, 0.04d);
_ = J.M(o_478, N.updateMatrix, ref S[441]);
_ = J.M(c_456, N.put, ref S[442], egg_8(1d, 1d, 1d, Val.Null, 10d, default(Val)), 16774372d, J.Get(o_478, N.matrix, ref S[443]));
} } }
{ double k_479 = 0d;
for (; (k_479 < 7d); k_479++) { { double a_480 = ((k_479 / 7d) * TAU_5);
_ = J.M(c_456, N.add, ref S[444], tube_10(J.A(J.A(0d, 0d, 0d), J.A(0d, 0.2d, 0d), J.A(0d, (0.36d + (J.T((k_479 % 2d)) ? 0d : 0.1d)), 0d)), J.A(0.07d, 0.06d, 0.005d), 7d, 0d, default(Val)), 15777872d, J.A((Lib.Sin(a_480) * 0.3d), 0.92d, (Lib.Cos(a_480) * 0.3d)), J.A((Lib.Cos(a_480) * 0.3d), 0d, ((-Lib.Sin(a_480)) * 0.3d)));
_ = J.M(c_456, N.add, ref S[445], egg_8(0.05d, 0.05d, 0.05d, Val.Null, 8d, default(Val)), (J.T((k_479 % 2d)) ? 10119935d : 7000319d), J.A((Lib.Sin(a_480) * 0.36d), 0.98d, (Lib.Cos(a_480) * 0.36d)));
} } }
Val capMesh_458 = J.M(c_456, N.mesh, ref S[446], capM_451, g_449, J.A(0d, 3.2d, 0d));
return J.O(L12, stalk_455, capMesh_458);
}), J.F2((self95, g_481, shellM_482) => { Val up_489 = default(Val);
double rib_483(double x_490, double z_491) => Lib.Cos((Lib.Atan2(x_490, (z_491 + 3.4d)) * 26d));
Val shell_484(bool up_492) => egg_8(3.05d, (up_492 ? 1.75d : 1.3d), 3d, J.F2((_98, v_493, u_494) => { double k_495 = rib_483(J.Xn(v_493, ref S[447]), J.Zn(v_493, ref S[448]));
double r_496 = Lib.Hypot(J.Xn(u_494, ref S[449]), J.Zn(u_494, ref S[450]));
double away_497 = Lib.Min(1d, ((J.Zn(v_493, ref S[451]) + 3.1d) / 1.6d));
if ((up_492 ? (J.Yn(u_494, ref S[453]) < 0d) : (J.Yn(u_494, ref S[455]) > 0d))) { _ = J.Set(v_493, N.y, ref S[456], ((-0.02d) * (up_492 ? 1d : (-1d))));
} else { _ = J.Set(v_493, N.y, ref S[458], (J.Yn(v_493, ref S[457]) + (((((up_492 ? 1d : (-1d)) * k_495) * 0.11d) * r_496) * away_497)));
}
if ((r_496 > 0.86d)) { _ = J.Set(v_493, N.y, ref S[460], (J.Yn(v_493, ref S[459]) + ((((k_495 * 0.16d) * away_497) * (r_496 - 0.86d)) / 0.14d)));
}
_ = J.Set(v_493, N.x, ref S[462], (J.Xn(v_493, ref S[461]) * (1d + ((r_496 > 0.9d) ? (k_495 * 0.02d) : 0d))));
return default(Val);
}), 84d, default(Val));
Val band_485(Val v_498) { double d_499 = Lib.Hypot(J.Xn(v_498, ref S[463]), (J.Zn(v_498, ref S[464]) + 2.8d));
Val a_500 = J.C(mix_14(10139864d, 15785192d), (0.5d + (0.5d * Lib.Sin((d_499 * 3.1d)))));
return J.M(a_500, N.lerp, ref S[465], C_4((Val)(5929626d)), (Lib.Max(0d, (-rib_483(J.Xn(v_498, ref S[466]), J.Zn(v_498, ref S[467])))) * 0.35d));
}
Val lo_486 = J.New((Val)Sculpt_13);
_ = J.M(lo_486, N.add, ref S[468], shell_484(false), J.F1((_100, v_501) => (((J.Yn(v_501, ref S[470]) > (-0.05d)) && (Lib.Hypot(J.Xn(v_501, ref S[473]), J.Zn(v_501, ref S[474])) < 2.75d)) ? C_4((Val)(15239840d)) : band_485(v_501))));
_ = J.M(lo_486, N.add, ref S[475], egg_8(2.3d, 0.35d, 2.1d, J.F2((_101, v_502, u_503) => { _ = J.Set(v_502, N.y, ref S[479], (J.Yn(v_502, ref S[476]) + ((Lib.Sin((J.Xn(u_503, ref S[477]) * 9d)) * 0.06d) + (Lib.Sin((J.Zn(u_503, ref S[478]) * 8d)) * 0.06d))));
return default(Val);
}), default(Val), default(Val)), 15769776d, J.A(0d, 0.02d, 0.1d));
Val lower_487 = J.M(lo_486, N.mesh, ref S[480], shellM_482, g_481, J.A(0d, 1.35d, 0d));
Val lid_488 = grp_19(g_481, J.A(0d, 1.4d, (-2.6d)));
up_489 = J.New((Val)Sculpt_13);
_ = J.M(up_489, N.add, ref S[481], shell_484(true), J.F1((_102, v_504) => (((J.Yn(v_504, ref S[483]) < 0.01d) && (Lib.Hypot(J.Xn(v_504, ref S[486]), J.Zn(v_504, ref S[487])) < 2.75d)) ? C_4((Val)(13660296d)) : band_485(v_504))), J.A(0d, 0.02d, 2.6d));
_ = J.M(up_489, N.pair, ref S[488], J.F1((_103, e_505) => J.M(up_489, N.add, ref S[489], egg_8(0.8d, 0.16d, 0.55d, default(Val), default(Val), default(Val)), 9086148d, J.A((J.N(e_505) * 0.75d), 0.05d, (-0.1d)), J.A(0d, (J.N(e_505) * 0.3d), 0d))));
{ Arr t32 = (kept23 ??= J.It(J.A(J.A((-1.2d), 1.4d, 0.34d), J.A((-0.85d), 1.15d, 0.24d), J.A(1.5d, 2.6d, 0.3d), J.A(0.5d, 0.7d, 0.22d)))); for (int it32 = 0; it32 < t32.n; it32++) { Val x_506 = J.At(t32.a[it32], 0d);
Val z_507 = J.At(t32.a[it32], 1d);
Val r_508 = J.At(t32.a[it32], 2d);
{ double y_509 = (Math.Sqrt(Lib.Max(0d, ((1d - Math.Pow((J.N(x_506) / 3.05d), 2d)) - Math.Pow(((J.N(z_507) - 2.6d) / 3d), 2d)))) * 1.75d);
_ = J.M(up_489, N.add, ref S[490], lathe_11(J.A(J.A((J.N(r_508) * 1.15d), (-0.2d)), J.A((J.N(r_508) * 0.75d), (J.N(r_508) * 0.9d)), J.A((J.N(r_508) * 0.45d), (J.N(r_508) * 0.95d)), J.A((J.N(r_508) * 0.4d), (J.N(r_508) * 0.4d)), J.A(0.01d, (J.N(r_508) * 0.35d))), Val.Null, 12d), 14210244d, J.A(x_506, y_509, z_507), J.A(((J.N(z_507) - 2.6d) * 0.2d), 0d, ((-J.N(x_506)) * 0.25d)));
} } }
{ double k_510 = (-2d);
for (; (k_510 <= 2d); k_510++) { { _ = J.M(up_489, N.add, ref S[491], blade_12((Val)((1.5d + ((double)(J.I(k_510) & J.I(1d)) * 0.5d))), 0.22d, 0.5d, 0.35d), (J.T((double)(J.I(k_510) & J.I(1d))) ? 3836522d : 4892794d), J.A(((k_510 * 0.35d) - 0.6d), 1d, 0.5d), J.A((-0.5d), (k_510 * 0.5d), (k_510 * 0.2d)));
} } }
_ = J.M(up_489, N.mesh, ref S[492], shellM_482, lid_488);
{ double k_511 = (-3d);
for (; (k_511 <= 3d); k_511++) { { double a_512 = (k_511 * 0.36d);
Val q_513 = grp_19(lid_488, J.A((Lib.Sin(a_512) * 2.95d), (-0.02d), (2.6d + (Lib.Cos(a_512) * 2.9d))));
_ = J.Set(J.Get(q_513, N.rotation, ref S[494]), N.y, ref S[495], a_512);
_ = glowEye_20(g_481, q_513, egg_8(0.15d, 0.15d, 0.12d, Val.Null, 12d, default(Val)), 12580095d, J.A(0d, 0.02d, 0.05d), 0d);
_ = glowEye_20(g_481, q_513, egg_8(0.07d, 0.085d, 0.05d, Val.Null, 10d, default(Val)), 1192008d, J.A(0d, 0.02d, 0.15d), 0d);
} } }
return J.O(L13, lower_487, lid_488);
}), J.F2((self104, b_514, mat_515) => { Val N_516 = default(Val);
Val s_518 = default(Val);
double T_520 = default(double);
N_516 = mix_14(12102296d, 16777215d);
Val dent_517(double n_523, Val sd_524) { Val R_525 = default(Val);
Val d_526 = default(Val);
R_525 = rnd_6(sd_524);
d_526 = J.M((Val)J.A0().AddAll(Lib.Array(n_523)), N.map, ref S[496], J.F0((_106) => { double y_527 = ((J.N(J.C(R_525)) * 1.6d) - 0.8d);
double a_528 = (J.N(J.C(R_525)) * TAU_5);
double h_529 = Math.Sqrt((1d - (y_527 * y_527)));
return J.A(V_3((Val)((Lib.Sin(a_528) * h_529)), (Val)(y_527), (Val)((Lib.Cos(a_528) * h_529))), (0.22d + (J.N(J.C(R_525)) * 0.14d)));
}));
return J.F2((_107, v_530, u_531) => { { Arr t34 = J.It(d_526); for (int it34 = 0; it34 < t34.n; it34++) { Val q_532 = J.At(t34.a[it34], 0d);
Val w_533 = J.At(t34.a[it34], 1d);
{ double k_534 = (1d - (J.N(J.M(u_531, N.distanceTo, ref S[497], q_532)) / J.N(w_533)));
if ((k_534 > 0d)) { _ = J.M(v_530, N.multiplyScalar, ref S[498], (1d - (((0.09d * k_534) * k_534) * (3d - (2d * k_534)))));
}
} } }
_ = J.M(v_530, N.multiplyScalar, ref S[499], (1d + (0.02d * Lib.Sin(((J.Yn(u_531, ref S[500]) * 17d) + (J.Xn(u_531, ref S[501]) * 3d))))));
return default(Val);
});
}
s_518 = J.New((Val)Sculpt_13);
_ = J.M(s_518, N.add, ref S[502], egg_8(1.75d, 1.95d, 1.45d, J.F2((_108, v_535, u_536) => { _ = J.C(dent_517(26d, (Val)(3d)), v_535, u_536);
if ((J.Yn(u_536, ref S[504]) < 0d)) { _ = J.Set(v_535, N.z, ref S[507], (J.Zn(v_535, ref S[505]) * (1d - (J.Yn(u_536, ref S[506]) * 0.16d))));
}
return default(Val);
}), 44d, default(Val)), J.F1((_109, v_537) => J.C(N_516, ((J.Yn(v_537, ref S[508]) * 0.25d) + 0.6d))), J.A(0d, 2.65d, 0d));
_ = J.M(s_518, N.add, ref S[509], tube_10(J.A(J.A(0d, 3.9d, 0d), J.A(0d, 4.4d, 0.1d)), J.A(0.95d, 0.8d), 18d, 0d, default(Val)), J.M(J.C(N_516, 0.4d), N.getHex, ref S[510]));
_ = J.M(s_518, N.add, ref S[511], egg_8(1.05d, 0.9d, 0.95d, dent_517(9d, (Val)(8d)), 34d, default(Val)), J.M(J.C(N_516, 0.8d), N.getHex, ref S[512]), J.A(0d, 4.75d, 0.12d));
_ = J.M(s_518, N.pair, ref S[513], J.F1((_110, e_538) => { _ = J.M(s_518, N.add, ref S[514], tube_10(J.A(J.A((J.N(e_538) * 0.1d), 5.02d, 0.98d), J.A((J.N(e_538) * 0.4d), 5.12d, 1d), J.A((J.N(e_538) * 0.76d), 4.98d, 0.72d)), J.A(0.1d, 0.17d, 0.1d), 10d, 0d, default(Val)), J.M(J.C(N_516, 0.6d), N.getHex, ref S[515]));
_ = J.M(s_518, N.add, ref S[516], egg_8(0.62d, 0.5d, 0.6d, dent_517(5d, J.Add((Val)(5d), e_538)), default(Val), default(Val)), J.M(J.C(N_516, 0.7d), N.getHex, ref S[517]), J.A((J.N(e_538) * 1.5d), 3.85d, 0d));
return default(Val);
}));
_ = J.M(s_518, N.add, ref S[518], egg_8(0.24d, 0.2d, 0.22d, default(Val), default(Val), default(Val)), J.M(J.C(N_516, 0.9d), N.getHex, ref S[519]), J.A(0d, 4.72d, 1.06d));
_ = J.M(s_518, N.add, ref S[520], egg_8(0.42d, 0.09d, 0.08d, J.F1((_111, v_539) => { _ = J.Set(v_539, N.y, ref S[524], (J.Yn(v_539, ref S[521]) - ((J.Xn(v_539, ref S[522]) * J.Xn(v_539, ref S[523])) * 0.7d)));
return default(Val);
}), default(Val), default(Val)), 3813418d, J.A(0d, 4.36d, 0.95d));
{ double k_540 = 0d;
for (; (k_540 < 9d); k_540++) { { double a_541 = (k_540 * 2.4d);
double y_542 = (1.5d + ((k_540 % 4d) * 0.4d));
_ = J.M(s_518, N.add, ref S[525], tube_10(J.A(J.A((Lib.Sin(a_541) * 1.55d), (y_542 + 0.5d), (Lib.Cos(a_541) * 1.3d)), J.A((Lib.Sin(a_541) * 1.66d), y_542, (Lib.Cos(a_541) * 1.42d)), J.A((Lib.Sin(a_541) * 1.6d), (y_542 - 0.35d), (Lib.Cos(a_541) * 1.38d))), J.A(0.08d, 0.13d, 0.17d), 8d, 0d, default(Val)), J.M(J.C(N_516, 0.35d), N.getHex, ref S[526]));
} } }
_ = J.M(s_518, N.mesh, ref S[527], mat_515, b_514);
Val h_519 = J.New((Val)Sculpt_13);
T_520 = 12083770d;
_ = J.M(h_519, N.add, ref S[528], lathe_11(J.M(J.A(J.A(0.02d, 1.35d), J.A(0.62d, 1.3d), J.A(0.95d, 0.95d), J.A(0.98d, 0.45d), J.A(0.8d, 0.08d), J.A(0.95d, (-0.08d)), J.A(1.02d, (-0.12d))), N.reverse, ref S[529]), J.F2((_112, v_543, a_544) => { if ((J.Yn(v_543, ref S[531]) < 0d)) { _ = J.Set(v_543, N.y, ref S[533], (J.Yn(v_543, ref S[532]) + (Lib.Max(0d, Lib.Sin(((J.N(a_544) * 3d) + 1d))) * 0.2d)));
}
return default(Val);
}), 32d), J.F1((_113, v_545) => ((Math.Abs((J.Yn(v_545, ref S[535]) - 0.62d)) < 0.14d) ? C_4((Val)(15257760d)) : C_4((Val)(T_520)))));
_ = J.M(h_519, N.add, ref S[536], tube_10(J.A(J.A(0.92d, 0.95d, 0d), J.A(1.4d, 0.95d, 0d), J.A(1.4d, 0.4d, 0d), J.A(0.96d, 0.3d, 0d)), J.A(0.09d, 0.1d, 0.1d, 0.09d), 9d, 0d, default(Val)), T_520);
_ = J.M(h_519, N.add, ref S[537], blade_12((Val)(0.7d), 0.3d, 0.4d, 0.35d), 8040522d, J.A(0.1d, 1.3d, 0d), J.A(0.2d, 0d, (-0.3d)));
_ = J.M(h_519, N.add, ref S[538], blade_12((Val)(0.5d), 0.24d, 0.4d, 0.35d), 9225306d, J.A(0d, 1.3d, 0d), J.A((-0.2d), 2d, 0.4d));
_ = J.Set(J.Get(J.M(h_519, N.mesh, ref S[541], skin_7(default(Val)), b_514, J.A(0d, 5.25d, 0d)), N.rotation, ref S[542]), N.z, ref S[543], 0.14d);
Val arms_521 = J.M(J.A((-1d), 1d), N.map, ref S[544], J.F1((_114, e_546) => { Val g_547 = grp_19(b_514, J.A((J.N(e_546) * 1.8d), 3.4d, 0d));
Val q_548 = J.New((Val)Sculpt_13);
_ = J.M(q_548, N.add, ref S[545], tube_10(J.A(J.A(0d, 0.3d, 0d), J.A((J.N(e_546) * 0.15d), (-0.9d), 0.05d), J.A((J.N(e_546) * 0.05d), (-2.1d), 0.15d)), J.A(0.45d, 0.5d, 0.66d), 18d, 0d, default(Val)), J.M(J.C(N_516, 0.6d), N.getHex, ref S[546]));
_ = J.M(q_548, N.add, ref S[547], egg_8(0.76d, 0.66d, 0.6d, dent_517(6d, (Val)(11d)), default(Val), default(Val)), J.M(J.C(N_516, 0.8d), N.getHex, ref S[548]), J.A((J.N(e_546) * 0.05d), (-2.5d), 0.2d));
{ double k_549 = 0d;
for (; (k_549 < 3d); k_549++) { { _ = J.M(q_548, N.add, ref S[549], tube_10(J.A(J.A(0d, 0d, 0d), J.A(0d, (-0.35d), 0.1d), J.A(0d, (-0.55d), 0.3d)), J.A(0.24d, 0.23d, 0.2d), 10d, 0d, default(Val)), J.M(J.C(N_516, 0.7d), N.getHex, ref S[550]), J.A(((J.N(e_546) * 0.05d) + ((k_549 - 1d) * 0.42d)), (-2.75d), 0.32d));
} } }
_ = J.M(q_548, N.add, ref S[551], tube_10(J.A(J.A(((-J.N(e_546)) * 0.5d), (-2.35d), 0.3d), J.A(((-J.N(e_546)) * 0.8d), (-2.6d), 0.55d)), J.A(0.2d, 0.2d), 10d, 0d, default(Val)), J.M(J.C(N_516, 0.7d), N.getHex, ref S[552]));
_ = J.M(q_548, N.mesh, ref S[553], mat_515, g_547);
return g_547;
}));
Val legs_522 = J.M(J.A((-1d), 1d), N.map, ref S[554], J.F1((_115, e_550) => { Val g_551 = grp_19(b_514, J.A((J.N(e_550) * 0.8d), 1.4d, 0d));
Val q_552 = J.New((Val)Sculpt_13);
_ = J.M(q_552, N.add, ref S[555], tube_10(J.A(J.A(0d, 0.3d, 0d), J.A((J.N(e_550) * 0.05d), (-0.6d), 0d), J.A((J.N(e_550) * 0.08d), (-1.2d), 0.05d)), J.A(0.6d, 0.62d, 0.78d), 18d, 0d, default(Val)), J.M(J.C(N_516, 0.5d), N.getHex, ref S[556]));
_ = J.M(q_552, N.add, ref S[557], egg_8(0.85d, 0.36d, 1d, J.F1((_116, v_553) => { _ = J.Set(v_553, N.y, ref S[559], Lib.Max(J.Yn(v_553, ref S[558]), (-0.14d)));
return default(Val);
}), default(Val), default(Val)), J.M(J.C(N_516, 0.4d), N.getHex, ref S[560]), J.A((J.N(e_550) * 0.08d), (-1.2d), 0.22d));
_ = J.M(q_552, N.mesh, ref S[561], mat_515, g_551);
return g_551;
}));
return J.O(L14, arms_521, legs_522, J.M(J.A((-1d), 1d), N.map, ref S[562], J.F1((_117, e_554) => glowEye_20(b_514, b_514, lidded_21(0.19d, e_554, 0.3d, 0.25d), 16760944d, J.A((J.N(e_554) * 0.4d), 4.8d, 0.93d), (J.N(e_554) * 0.4d)))));
}), J.F2((self118, b_555, mat_556) => { Val M_557 = default(Val);
Val s_558 = default(Val);
double F_559 = default(double);
Val col_560 = default(Val);
M_557 = mix_14(4086316d, 8824912d);
s_558 = J.New((Val)Sculpt_13);
F_559 = 11043422d;
col_560 = J.F1((_119, u_563) => J.C(M_557, ((J.Yn(u_563, ref S[563]) * 0.5d) + 0.5d)));
_ = J.M(s_558, N.add, ref S[564], egg_8(1.5d, 1.6d, 1.2d, default(Val), default(Val), default(Val)), 4216878d, J.A(0d, 2.4d, 0d));
_ = J.MN(s_558, N.shag, ref S[565], J.L(J.A(0d, 2.4d, 0d), J.A(1.5d, 1.6d, 1.2d), 420d, 0.72d, 0.2d, col_560, 0.85d));
_ = J.M(s_558, N.add, ref S[566], egg_8(0.95d, 1.05d, 0.3d, default(Val), default(Val), default(Val)), 9662542d, J.A(0d, 2.35d, 1.02d), J.A(0.1d, 0d, 0d));
_ = J.M(s_558, N.add, ref S[567], egg_8(0.98d, 0.95d, 0.9d, default(Val), default(Val), default(Val)), 4216878d, J.A(0d, 4.15d, 0.1d));
_ = J.MN(s_558, N.shag, ref S[568], J.L(J.A(0d, 4.15d, 0.1d), J.A(0.98d, 0.95d, 0.9d), 240d, 0.6d, 0.17d, col_560, 0.8d, J.F1((_120, u_564) => (Val)(!((((J.Zn(u_564, ref S[570]) > 0.5d) && (Math.Abs(J.Xn(u_564, ref S[572])) < 0.72d)) && (J.Yn(u_564, ref S[574]) < 0.55d)) && (J.Yn(u_564, ref S[576]) > (-0.7d)))))));
_ = J.M(s_558, N.add, ref S[577], egg_8(0.7d, 0.66d, 0.36d, J.F2((_121, v_565, u_566) => { _ = J.Set(v_565, N.x, ref S[582], (J.Xn(v_565, ref S[578]) * ((J.Yn(u_566, ref S[580]) < 0d) ? (1d + (J.Yn(u_566, ref S[581]) * (-0.12d))) : 1d)));
return default(Val);
}), default(Val), default(Val)), F_559, J.A(0d, 4.1d, 0.74d));
_ = J.M(s_558, N.add, ref S[583], egg_8(0.52d, 0.36d, 0.36d, default(Val), default(Val), default(Val)), 12622450d, J.A(0d, 3.76d, 0.98d));
_ = J.M(s_558, N.pair, ref S[584], J.F1((_122, e_567) => { _ = J.M(s_558, N.add, ref S[585], tube_10(J.A(J.A((J.N(e_567) * 0.05d), 4.4d, 1.08d), J.A((J.N(e_567) * 0.34d), 4.47d, 1.08d), J.A((J.N(e_567) * 0.64d), 4.32d, 0.88d)), J.A(0.1d, 0.14d, 0.07d), 9d, 0d, default(Val)), 5137972d);
_ = J.M(s_558, N.add, ref S[586], egg_8(0.06d, 0.05d, 0.05d, Val.Null, 9d, default(Val)), 4863012d, J.A((J.N(e_567) * 0.11d), 3.96d, 1.3d));
_ = J.M(s_558, N.add, ref S[587], egg_8(0.28d, 0.42d, 0.14d, default(Val), default(Val), default(Val)), F_559, J.A((J.N(e_567) * 0.86d), 4.12d, 0.5d), J.A(0d, (J.N(e_567) * 0.5d), 0d));
_ = J.M(s_558, N.add, ref S[588], egg_8(0.2d, 0.24d, 0.1d, default(Val), default(Val), default(Val)), F_559, J.A((J.N(e_567) * 1.08d), 4.25d, 0.05d));
return default(Val);
}));
_ = J.M(s_558, N.add, ref S[589], tube_10(J.A(J.A((-0.36d), 3.66d, 1.24d), J.A(0d, 3.74d, 1.34d), J.A(0.36d, 3.66d, 1.24d)), J.A(0.025d, 0.045d, 0.025d), 8d, 0d, default(Val)), 5913130d);
_ = J.MN(s_558, N.shag, ref S[590], J.L(J.A(0d, 3.5d, 0.75d), J.A(0.42d, 0.3d, 0.45d), 60d, 0.85d, 0.13d, 12634256d, 0.95d, J.F1((_123, u_568) => (Val)(((J.Yn(u_568, ref S[592]) < 0.1d) && (J.Zn(u_568, ref S[594]) > (-0.2d)))))));
Val leaf_561 = J.A(5941308d, 9227336d, 14202940d, 15239738d);
{ double k_569 = 0d;
for (; (k_569 < 22d); k_569++) { { double a_570 = (k_569 * 2.4d);
double r_571 = ((k_569 < 11d) ? 0.72d : 0.5d);
_ = J.M(s_558, N.add, ref S[595], blade_12((Val)(((k_569 < 11d) ? 0.95d : 1.25d)), 0.42d, 0.3d, 0.35d), J.At(leaf_561, (k_569 % 4d)), J.A((Lib.Sin(a_570) * r_571), (4.82d + ((k_569 < 11d) ? 0d : 0.12d)), ((Lib.Cos(a_570) * r_571) + 0.05d)), J.A(((k_569 < 11d) ? 0.85d : 0.35d), a_570, 0d));
} } }
{ double k_572 = 0d;
for (; (k_572 < 5d); k_572++) { { double a_573 = ((-0.8d) + (k_572 * 0.4d));
_ = J.M(s_558, N.add, ref S[596], egg_8(0.13d, 0.13d, 0.13d, Val.Null, 12d, default(Val)), (J.T((k_572 % 2d)) ? 16738906d : 16766042d), J.A((Lib.Sin(a_573) * 0.86d), 4.92d, ((Lib.Cos(a_573) * 0.8d) + 0.1d)));
} } }
_ = J.M(s_558, N.mesh, ref S[597], mat_556, b_555);
Val limb_562(Val p_574, double L_575, double r_576, double hand_577) => J.F1((_125, e_578) => { Val g_579 = grp_19(b_555, J.A((J.N(e_578) * J.N(J.At(p_574, 0d))), J.At(p_574, 1d), J.At(p_574, 2d)));
Val q_580 = J.New((Val)Sculpt_13);
_ = J.M(q_580, N.add, ref S[598], tube_10(J.A(J.A(0d, 0.15d, 0d), J.A((J.N(e_578) * 0.12d), ((-L_575) * 0.5d), 0.05d), J.A(0d, (-L_575), 0.1d)), J.A(r_576, (r_576 * 0.9d), (r_576 * 0.75d)), 14d, 0d, default(Val)), 4216878d);
{ double k_581 = 0d;
for (; (k_581 < 3d); k_581++) { { _ = J.MN(q_580, N.shag, ref S[599], J.L(J.A((J.N(e_578) * 0.08d), ((-L_575) * (0.12d + (k_581 * 0.32d))), 0.05d), J.A((r_576 * 1.02d), (L_575 * 0.24d), (r_576 * 1.02d)), 62d, 0.62d, 0.16d, col_560, 0.92d, Val.Null, (k_581 + 2d)));
} } }
_ = J.M(q_580, N.add, ref S[600], egg_8(hand_577, (hand_577 * 0.8d), hand_577, default(Val), default(Val), default(Val)), F_559, J.A(0d, ((-L_575) - 0.12d), 0.14d));
{ double k_582 = 0d;
for (; (k_582 < 4d); k_582++) { { _ = J.M(q_580, N.add, ref S[601], tube_10(J.A(J.A(0d, 0d, 0d), J.A(0d, (-0.28d), 0.12d), J.A(0d, (-0.42d), 0.36d)), J.A(0.14d, 0.13d, 0.11d), 8d, 0d, default(Val)), F_559, J.A((((k_582 - 1.5d) * hand_577) * 0.52d), ((-L_575) - 0.25d), 0.24d));
} } }
_ = J.M(q_580, N.mesh, ref S[602], mat_556, g_579);
return g_579;
});
return J.O(L14, J.M(J.A((-1d), 1d), N.map, ref S[603], limb_562(J.A(1.45d, 3.2d, 0d), 2.6d, 0.42d, 0.48d)), J.M(J.A((-1d), 1d), N.map, ref S[604], limb_562(J.A(0.75d, 1.2d, 0d), 1.05d, 0.5d, 0.46d)), J.M(J.A((-1d), 1d), N.map, ref S[605], J.F1((_126, e_583) => glowEye_20(b_555, b_555, lidded_21(0.15d, e_583, 0.3d, 0.35d), 14221194d, J.A((J.N(e_583) * 0.3d), 4.24d, 1.04d), (J.N(e_583) * 0.25d)))));
}), J.F2((self127, b_584, mat_585) => { Val s_586 = default(Val);
Val W_587 = default(Val);
double D_588 = default(double);
s_586 = J.New((Val)Sculpt_13);
W_587 = mix_14(11577496d, 16183524d);
D_588 = 5918282d;
Val R_589 = rnd_6((Val)(4d));
Val curl_590 = tube_10(J.M((Val)J.A0().AddAll(Lib.Array(9d)), N.map, ref S[606], J.F2((_128, __593, i_594) => { double a_595 = (J.N(i_594) * 0.95d);
double r_596 = (0.27d * (1d - (J.N(i_594) / 12d)));
return J.A((Lib.Cos(a_595) * r_596), (Lib.Sin(a_595) * r_596), (J.N(i_594) * 0.02d));
})), J.A(0.13d, 0.15d, 0.14d, 0.09d), 5d, 12d, default(Val));
_ = J.M(s_586, N.add, ref S[607], egg_8(1.5d, 1.35d, 2.05d, default(Val), default(Val), default(Val)), 11577496d, J.A(0d, 2.45d, 0d));
{ double i_597 = 0d;
for (; (i_597 < 150d); i_597++) { { double y_598 = (1d - ((2d * (i_597 + 0.5d)) / 150d));
double a_599 = (i_597 * 2.39996d);
double h_600 = Math.Sqrt((1d - (y_598 * y_598)));
Val o_601 = (Val)new Three.Object3D();
double x_602 = (Lib.Cos(a_599) * h_600);
double z_603 = (Lib.Sin(a_599) * h_600);
if ((z_603 > 0.86d)) { continue;
}
_ = J.M(J.Get(o_601, N.position, ref S[608]), N.set, ref S[609], (x_602 * 1.52d), (2.45d + (y_598 * 1.37d)), (z_603 * 2.07d));
_ = J.M(o_601, N.lookAt, ref S[610], (x_602 * 4d), (2.45d + (y_598 * 4d)), (z_603 * 4d));
_ = J.M(o_601, N.rotateZ, ref S[611], (J.N(J.C(R_589)) * 6d));
_ = J.M(J.Get(o_601, N.scale, ref S[612]), N.setScalar, ref S[613], (0.95d + (J.N(J.C(R_589)) * 0.45d)));
_ = J.M(o_601, N.updateMatrix, ref S[614]);
_ = J.M(s_586, N.put, ref S[615], curl_590, J.M(J.C(W_587, (((y_598 * 0.5d) + 0.35d) + (J.N(J.C(R_589)) * 0.3d))), N.getHex, ref S[616]), J.Get(o_601, N.matrix, ref S[617]));
} } }
_ = J.M(s_586, N.add, ref S[618], tube_10(J.A(J.A(0d, 2.9d, 1.4d), J.A(0d, 3.15d, 1.95d)), J.A(0.75d, 0.62d), 16d, 0d, default(Val)), D_588);
_ = J.M(s_586, N.add, ref S[619], egg_8(0.62d, 0.66d, 0.72d, default(Val), default(Val), default(Val)), D_588, J.A(0d, 3.25d, 2.15d));
_ = J.M(s_586, N.add, ref S[620], tube_10(J.A(J.A(0d, 3.2d, 2.3d), J.A(0d, 2.95d, 2.85d), J.A(0d, 2.78d, 3.15d)), J.A(0.55d, 0.42d, 0.34d), 16d, 0d, default(Val)), D_588);
_ = J.M(s_586, N.add, ref S[621], egg_8(0.3d, 0.2d, 0.16d, default(Val), default(Val), default(Val)), 3024420d, J.A(0d, 2.88d, 3.36d));
_ = J.MN(s_586, N.shag, ref S[622], J.L(J.A(0d, 3.72d, 2d), J.A(0.5d, 0.25d, 0.42d), 46d, 0.42d, 0.12d, J.M(J.C(W_587, 0.8d), N.getHex, ref S[623]), 0.8d));
_ = J.MN(s_586, N.shag, ref S[624], J.L(J.A(0d, 2.55d, 2.95d), J.A(0.2d, 0.12d, 0.2d), 26d, 0.75d, 0.08d, J.M(J.C(W_587, 0.6d), N.getHex, ref S[625]), 0.95d, J.F1((_129, u_604) => (Val)((J.Yn(u_604, ref S[627]) < 0.3d)))));
_ = J.M(s_586, N.pair, ref S[628], J.F1((_130, e_605) => { _ = J.M(s_586, N.add, ref S[629], egg_8(0.36d, 0.1d, 0.17d, default(Val), default(Val), default(Val)), D_588, J.A((J.N(e_605) * 0.9d), 3.2d, 2d), J.A(0d, 0d, (J.N(e_605) * (-0.35d))));
_ = J.M(s_586, N.add, ref S[630], tube_10(J.A(J.A((J.N(e_605) * 0.12d), 3.58d, 2.68d), J.A((J.N(e_605) * 0.36d), 3.56d, 2.62d), J.A((J.N(e_605) * 0.58d), 3.42d, 2.42d)), J.A(0.07d, 0.1d, 0.05d), 8d, 0d, default(Val)), 4471352d);
return default(Val);
}));
_ = J.MN(s_586, N.shag, ref S[631], J.L(J.A(0d, 2.4d, (-2.05d)), J.A(0.3d, 0.3d, 0.25d), 34d, 0.5d, 0.12d, J.M(J.C(W_587, 0.7d), N.getHex, ref S[632]), 0.8d));
_ = J.M(s_586, N.mesh, ref S[633], mat_585, b_584);
Val horns_591 = J.M(J.A((-1d), 1d), N.map, ref S[634], J.F1((_131, e_606) => { Val h_607 = J.New((Val)Sculpt_13);
_ = spiral_22(e_606, 0.95d, 5.6d, 0.36d, 0.75d, 14732442d, h_607, J.A(0d, 0d, 0d), J.A(0d, 0d, 0d));
return J.M(h_607, N.mesh, ref S[635], mat_585, b_584, J.A((J.N(e_606) * 0.4d), 3.72d, 1.95d));
}));
Val legs_592 = J.M(J.A(J.A((-0.8d), 1.2d), J.A(0.8d, 1.2d), J.A((-0.8d), (-1.2d)), J.A(0.8d, (-1.2d))), N.map, ref S[636], J.F1((_132, p132_0) => { Val x_608 = J.At(p132_0, 0d);
Val z_609 = J.At(p132_0, 1d);
Val g_610 = grp_19(b_584, J.A(x_608, 1.4d, z_609));
Val q_611 = J.New((Val)Sculpt_13);
_ = J.M(q_611, N.add, ref S[637], tube_10(J.A(J.A(0d, 0.2d, 0d), J.A(0d, (-0.6d), ((J.N(z_609) > 0d) ? 0.06d : (-0.1d))), J.A(0d, (-1.2d), 0d)), J.A(0.4d, 0.24d, 0.2d), 12d, 0d, default(Val)), D_588);
_ = J.MN(q_611, N.shag, ref S[638], J.L(J.A(0d, (-0.05d), 0d), J.A(0.42d, 0.42d, 0.42d), 44d, 0.5d, 0.14d, J.M(J.C(W_587, 0.45d), N.getHex, ref S[639]), 0.85d));
_ = J.M(q_611, N.add, ref S[640], egg_8(0.28d, 0.22d, 0.34d, J.F1((_133, v_612) => { _ = J.Set(v_612, N.y, ref S[642], Lib.Max(J.Yn(v_612, ref S[641]), (-0.13d)));
return default(Val);
}), 16d, default(Val)), 2761762d, J.A(0d, (-1.27d), 0.06d));
_ = J.M(q_611, N.mesh, ref S[643], mat_585, g_610);
return g_610;
}));
return J.O(L15, horns_591, legs_592, J.M(J.A((-1d), 1d), N.map, ref S[644], J.F1((_134, e_613) => glowEye_20(b_584, b_584, lidded_21(0.13d, e_613, 0.25d, 0.4d), 16765066d, J.A((J.N(e_613) * 0.42d), 3.36d, 2.66d), (J.N(e_613) * 0.7d)))));
}), J.F2((self135, b_614, robeM_615) => { Val R_617 = default(Val);
double G_618 = default(double);
double Z_619 = default(double);
Val m_621 = default(Val);
Val Y_622 = default(Val);
Val s_616 = J.New((Val)Sculpt_13);
R_617 = mix_14(4856884d, 10107466d);
G_618 = 14725708d;
Z_619 = 10121272d;
_ = J.M(s_616, N.add, ref S[645], lathe_11(J.A(J.A(1.9d, 0.02d), J.A(2.05d, 0.12d), J.A(1.75d, 1d), J.A(1.35d, 2.1d), J.A(1.05d, 3d), J.A(1.05d, 3.6d), J.A(0.55d, 4d), J.A(0.4d, 4.1d)), J.F3((_136, v_624, a_625, k_626) => { double f_627 = (1d - J.N(k_626));
double w_628 = (1d + ((0.09d * f_627) * Lib.Sin((J.N(a_625) * 11d))));
_ = J.Set(v_624, N.x, ref S[647], (J.Xn(v_624, ref S[646]) * w_628));
_ = J.Set(v_624, N.z, ref S[649], (J.Zn(v_624, ref S[648]) * w_628));
return default(Val);
}), 88d), J.F1((_137, v_629) => J.C(R_617, ((J.Yn(v_629, ref S[650]) / 4d) + (0.12d * Lib.Sin((Lib.Atan2(J.Xn(v_629, ref S[651]), J.Zn(v_629, ref S[652])) * 11d)))))));
_ = J.M(s_616, N.add, ref S[653], lathe_11(J.A(J.A(1.94d, 0.04d), J.A(2.1d, 0.16d), J.A(2d, 0.42d)), J.F2((_138, v_630, a_631) => { double w_632 = (1d + (0.09d * Lib.Sin((J.N(a_631) * 11d))));
_ = J.Set(v_630, N.x, ref S[655], (J.Xn(v_630, ref S[654]) * w_632));
_ = J.Set(v_630, N.z, ref S[657], (J.Zn(v_630, ref S[656]) * w_632));
return default(Val);
}), 88d), G_618);
_ = J.M(s_616, N.add, ref S[658], egg_8(0.36d, 1.7d, 0.1d, Val.Null, 20d, default(Val)), G_618, J.A(0d, 2.1d, 1.28d), J.A((-0.32d), 0d, 0d));
{ double k_633 = 0d;
for (; (k_633 < 4d); k_633++) { { _ = J.M(s_616, N.add, ref S[659], egg_8(0.12d, 0.12d, 0.08d, Val.Null, 12d, default(Val)), 16773312d, J.A(0d, (3.2d - (k_633 * 0.6d)), (1.1d + (k_633 * 0.2d))));
} } }
_ = J.M(s_616, N.add, ref S[660], lathe_11(J.A(J.A(0.45d, 0.3d), J.A(1.1d, 0.12d), J.A(1.5d, (-0.12d)), J.A(1.42d, (-0.16d)), J.A(0.95d, 0d)), J.F2((_139, v_634, a_635) => { double r_636 = Lib.Hypot(J.Xn(v_634, ref S[661]), J.Zn(v_634, ref S[662]));
_ = J.Set(v_634, N.y, ref S[664], (J.Yn(v_634, ref S[663]) + ((Lib.Sin((J.N(a_635) * 17d)) * 0.13d) * (r_636 - 0.45d))));
return default(Val);
}), 100d), 16050904d, J.A(0d, 4d, 0d));
_ = J.M(s_616, N.add, ref S[665], egg_8(0.92d, 1d, 0.85d, default(Val), default(Val), default(Val)), Z_619, J.A(0d, 4.75d, (-0.08d)));
_ = J.M(s_616, N.add, ref S[666], lathe_11(J.A(J.A(0.5d, 0.2d), J.A(0.85d, 0.05d), J.A(1.9d, 0d), J.A(2.05d, 0.06d), J.A(2d, 0.14d), J.A(0.9d, 0.2d), J.A(0.8d, 0.4d), J.A(0.86d, 1d), J.A(0.7d, 1.12d), J.A(0.01d, 1.05d)), J.F2((_140, v_637, a_638) => { double r_639 = Lib.Hypot(J.Xn(v_637, ref S[667]), J.Zn(v_637, ref S[668]));
if ((r_639 > 1d)) { _ = J.Set(v_637, N.y, ref S[670], (J.Yn(v_637, ref S[669]) + ((Lib.Sin(((J.N(a_638) * 2d) + 1.2d)) * 0.22d) * (r_639 - 1d))));
}
return default(Val);
}), 60d), J.F1((_141, v_640) => ((((J.Yn(v_640, ref S[672]) > 0.22d) && (J.Yn(v_640, ref S[674]) < 0.46d)) && (Lib.Hypot(J.Xn(v_640, ref S[677]), J.Zn(v_640, ref S[678])) > 0.7d)) ? C_4((Val)(G_618)) : C_4((Val)(4857912d)))), J.A(0d, 5.5d, (-0.05d)), J.A((-0.1d), 0d, 0.08d));
{ double k_641 = 0d;
for (; (k_641 < 5d); k_641++) { { _ = J.M(s_616, N.add, ref S[679], blade_12((Val)((2.1d - (k_641 * 0.22d))), 0.5d, 0.45d, 0.35d), J.At(J.A(16050904d, 15231578d, 15777872d, 6994096d, 16050904d), k_641), J.A(0.75d, 5.95d, ((-0.1d) - (k_641 * 0.08d))), J.A(((-0.75d) - (k_641 * 0.16d)), 0.5d, ((-0.45d) + (k_641 * 0.1d))));
} } }
_ = J.M(s_616, N.mesh, ref S[680], robeM_615, b_614);
Val arms_620 = J.M(J.A((-1d), 1d), N.map, ref S[681], J.F1((_142, e_642) => { Val g_643 = grp_19(b_614, J.A((J.N(e_642) * 1.1d), 3.55d, 0d));
Val q_644 = J.New((Val)Sculpt_13);
_ = J.M(q_644, N.add, ref S[682], tube_10(J.A(J.A(((-J.N(e_642)) * 0.2d), 0.1d, 0d), J.A((J.N(e_642) * 0.35d), (-0.7d), 0.2d), J.A((J.N(e_642) * 0.4d), (-1.5d), 0.65d)), J.A(0.42d, 0.46d, 0.68d), 18d, 0d, default(Val)), J.F1((_143, v_645) => J.C(R_617, (0.5d + (J.Yn(v_645, ref S[683]) * 0.2d)))));
_ = J.M(q_644, N.add, ref S[684], lathe_11(J.A(J.A(0.7d, (-0.08d)), J.A(0.78d, 0d), J.A(0.7d, 0.1d)), default(Val), 28d), G_618, J.A((J.N(e_642) * 0.41d), (-1.52d), 0.68d), J.A(0.6d, 0d, 0d));
_ = J.M(q_644, N.add, ref S[685], egg_8(0.32d, 0.34d, 0.24d, default(Val), default(Val), default(Val)), Z_619, J.A((J.N(e_642) * 0.42d), (-1.85d), 0.85d));
{ double k_646 = 0d;
for (; (k_646 < 4d); k_646++) { { _ = J.M(q_644, N.add, ref S[686], tube_10(J.A(J.A(0d, 0d, 0d), J.A(0d, (-0.22d), 0.06d), J.A(0d, (-0.4d), 0.2d)), J.A(0.09d, 0.085d, 0.06d), 8d, 0d, default(Val)), Z_619, J.A(((J.N(e_642) * 0.42d) + ((k_646 - 1.5d) * 0.15d)), (-2.02d), 0.9d));
} } }
_ = J.M(q_644, N.mesh, ref S[687], robeM_615, g_643);
return g_643;
}));
m_621 = J.New((Val)Sculpt_13);
Y_622 = mix_14(13144108d, 16769162d);
_ = J.M(m_621, N.add, ref S[688], egg_8(0.82d, 0.92d, 0.42d, J.F2((_144, v_647, u_648) => { if ((J.Zn(u_648, ref S[690]) < 0d)) { _ = J.Set(v_647, N.z, ref S[692], (J.Zn(v_647, ref S[691]) * 0.2d));
}
double n_649 = Math.Exp(((-Math.Pow((J.Xn(u_648, ref S[693]) * 6d), 2d)) - Math.Pow((J.Yn(u_648, ref S[694]) * 3.4d), 2d)));
_ = J.Set(v_647, N.z, ref S[697], (J.Zn(v_647, ref S[695]) + ((Lib.Max(0d, J.Zn(u_648, ref S[696])) * n_649) * 0.2d)));
return default(Val);
}), 36d, default(Val)), J.F1((_145, v_650) => J.C(Y_622, ((J.Yn(v_650, ref S[698]) * 0.5d) + 0.55d))));
{ double k_651 = 0d;
for (; (k_651 < 16d); k_651++) { { double a_652 = ((k_651 / 16d) * TAU_5);
if ((Math.Abs((a_652 - Math.PI)) < 0.3d)) { continue;
}
_ = J.M(m_621, N.add, ref S[699], (J.T((k_651 % 2d)) ? tube_10(J.A(J.A(0d, 0d, 0d), J.A(0.05d, 0.22d, 0d), J.A((-0.04d), 0.44d, 0d)), J.A(0.09d, 0.07d, 0.01d), 8d, 0d, default(Val)) : blade_12((Val)(0.5d), 0.26d, 0d, 0.35d)), (J.T((k_651 % 2d)) ? 15247416d : 16767088d), J.A((Lib.Sin(a_652) * 0.78d), (Lib.Cos(a_652) * 0.88d), 0.04d), J.A(0d, 0d, (-a_652)));
} } }
_ = J.M(m_621, N.pair, ref S[700], J.F1((_146, e_653) => { _ = J.M(m_621, N.add, ref S[701], egg_8(0.21d, 0.13d, 0.06d, J.F1((_147, v_654) => { _ = J.Set(v_654, N.y, ref S[704], (J.Yn(v_654, ref S[702]) + ((J.Xn(v_654, ref S[703]) * J.N(e_653)) * 0.35d)));
return default(Val);
}), default(Val), default(Val)), 2364424d, J.A((J.N(e_653) * 0.32d), 0.16d, 0.36d), J.A(0d, (J.N(e_653) * 0.35d), 0d));
_ = J.M(m_621, N.add, ref S[705], egg_8(0.15d, 0.09d, 0.05d, default(Val), default(Val), default(Val)), 14182986d, J.A((J.N(e_653) * 0.46d), (-0.2d), 0.31d), J.A(0d, (J.N(e_653) * 0.6d), 0d));
_ = J.M(m_621, N.add, ref S[706], tube_10(J.A(J.A((J.N(e_653) * 0.12d), 0.38d, 0.43d), J.A((J.N(e_653) * 0.36d), 0.5d, 0.37d), J.A((J.N(e_653) * 0.6d), 0.36d, 0.24d)), J.A(0.035d, 0.05d, 0.02d), 8d, 0d, default(Val)), 10512928d);
return default(Val);
}));
_ = J.M(m_621, N.add, ref S[707], tube_10(J.A(J.A((-0.42d), (-0.36d), 0.3d), J.A((-0.2d), (-0.52d), 0.36d), J.A(0d, (-0.55d), 0.38d), J.A(0.2d, (-0.52d), 0.36d), J.A(0.42d, (-0.36d), 0.3d)), J.A(0.03d, 0.06d, 0.07d, 0.06d, 0.03d), 8d, 18d, default(Val)), 5909528d);
Val mask_623 = J.M(m_621, N.mesh, ref S[708], robeM_615, b_614, J.A(0d, 4.72d, 0.72d));
return J.O(L16, arms_620, mask_623, J.M(J.A((-1d), 1d), N.map, ref S[709], J.F1((_148, e_655) => glowEye_20(b_614, b_614, egg_8(0.085d, 0.075d, 0.05d, Val.Null, 12d, default(Val)), 16765040d, J.A((J.N(e_655) * 0.32d), 4.88d, 1.12d), 0d))));
}), J.F2((self149, b_656, mat_657) => { Val s_658 = default(Val);
Val H_659 = default(Val);
double D_660 = default(double);
double I_661 = default(double);
s_658 = J.New((Val)Sculpt_13);
H_659 = mix_14(10137792d, 6057602d);
D_660 = 9082016d;
I_661 = 16183004d;
Val fold_662 = J.F1((_150, t_664) => (Val)((1d + ((0.035d * Lib.Sin((J.N(t_664) * 60d))) * ((J.N(t_664) > 0.55d) ? 1d : 0.25d)))));
_ = J.M(s_658, N.add, ref S[710], tube_10(J.A(J.A(0d, 0.45d, (-3.6d)), J.A(0d, 0.6d, (-2.7d)), J.A(0d, 1.15d, (-1.2d)), J.A(0d, 1.65d, 0.4d), J.A(0d, 2d, 1.5d), J.A(0d, 2.25d, 2.2d)), J.A(0.3d, 0.65d, 1.45d, 1.75d, 1.45d, 1.05d), 34d, 80d, fold_662), J.F1((_151, v_665) => J.C(H_659, ((J.Yn(v_665, ref S[711]) - 0.3d) * 0.36d))));
_ = J.M(s_658, N.add, ref S[712], egg_8(1.05d, 0.98d, 1d, default(Val), default(Val), default(Val)), J.M(J.C(H_659, 0.75d), N.getHex, ref S[713]), J.A(0d, 2.3d, 2.15d));
_ = J.M(s_658, N.pair, ref S[714], J.F1((_152, e_666) => { _ = J.M(s_658, N.add, ref S[715], egg_8(0.46d, 0.4d, 0.42d, default(Val), default(Val), default(Val)), 12107972d, J.A((J.N(e_666) * 0.34d), 1.9d, 3d));
{ double k_667 = 0d;
for (; (k_667 < 7d); k_667++) { { _ = J.M(s_658, N.add, ref S[716], tube_10(J.A(J.A(0d, 0d, 0d), J.A((J.N(e_666) * 0.25d), (-0.12d), 0.2d), J.A((J.N(e_666) * 0.42d), (-0.42d), 0.24d)), J.A(0.022d, 0.016d, 0.004d), 5d, 6d, default(Val)), 16052456d, J.A((J.N(e_666) * (0.3d + ((k_667 % 3d) * 0.13d))), (1.86d - ((double)(J.I(k_667) >> (J.I(1d) & 31)) * 0.08d)), (3.34d - ((k_667 % 3d) * 0.06d))));
} } }
_ = J.M(s_658, N.add, ref S[717], tube_10(J.A(J.A((J.N(e_666) * 0.14d), 2.8d, 2.92d), J.A((J.N(e_666) * 0.42d), 2.86d, 2.86d), J.A((J.N(e_666) * 0.72d), 2.7d, 2.6d)), J.A(0.09d, 0.14d, 0.06d), 9d, 0d, default(Val)), J.M(J.C(H_659, 1d), N.getHex, ref S[718]));
_ = J.M(s_658, N.add, ref S[719], egg_8(0.95d, 0.16d, 0.5d, J.F2((_153, v_668, u_669) => { _ = J.Set(v_668, N.y, ref S[722], (J.Yn(v_668, ref S[720]) - ((J.Xn(u_669, ref S[721]) * J.N(e_666)) * 0.1d)));
return default(Val);
}), default(Val), default(Val)), D_660, J.A((J.N(e_666) * 1.75d), 0.32d, 1d), J.A(0d, (J.N(e_666) * (-0.5d)), (J.N(e_666) * (-0.18d))));
{ double k_670 = 0d;
for (; (k_670 < 3d); k_670++) { { _ = J.M(s_658, N.add, ref S[723], egg_8(0.12d, 0.08d, 0.2d, Val.Null, 10d, default(Val)), 4870750d, J.A((J.N(e_666) * (2.25d - (k_670 * 0.12d))), 0.2d, ((1.35d + (k_670 * 0.22d)) - 0.2d)));
} } }
_ = J.M(s_658, N.add, ref S[724], egg_8(0.38d, 0.1d, 0.9d, default(Val), default(Val), default(Val)), D_660, J.A((J.N(e_666) * 0.42d), 0.35d, (-4.05d)), J.A(0d, (J.N(e_666) * (-0.4d)), 0d));
return default(Val);
}));
_ = J.M(s_658, N.add, ref S[725], egg_8(0.24d, 0.17d, 0.18d, default(Val), default(Val), default(Val)), 3817032d, J.A(0d, 2.2d, 3.22d));
_ = J.M(s_658, N.add, ref S[726], egg_8(0.5d, 0.28d, 0.4d, default(Val), default(Val), default(Val)), 9068648d, J.A(0d, 1.6d, 2.85d));
_ = J.M(s_658, N.add, ref S[727], tube_10(J.A(J.A((-0.95d), 2.5d, 1.35d), J.A((-0.6d), 3.05d, 1.2d), J.A((-0.2d), 3.3d, 1.35d)), J.A(0.02d, 0.06d, 0.02d), 7d, 0d, default(Val)), 13148320d);
{ double k_671 = 0d;
for (; (k_671 < 17d); k_671++) { { double z_672 = (1.3d - (k_671 * 0.21d));
double t_673 = Lib.Sin((k_671 * 5.1d));
_ = J.M(s_658, N.add, ref S[728], tube_10(J.A(J.A(0d, (-0.2d), 0d), J.A(0d, 0.35d, (-0.08d)), J.A((t_673 * 0.05d), (0.62d + ((k_671 % 3d) * 0.22d)), (-0.25d))), J.A(0.17d, 0.12d, 0.01d), 6d, 0d, default(Val)), (J.T((k_671 % 3d)) ? 14217468d : 16777215d), J.A((t_673 * 0.5d), ((3.15d - (Math.Abs((z_672 - 0.5d)) * 0.36d)) - (Math.Abs(t_673) * 0.1d)), z_672), J.A(0d, 0d, ((-t_673) * 0.4d)));
} } }
_ = J.M(s_658, N.mesh, ref S[729], mat_657, b_656);
Val tusks_663 = J.M(J.A((-1d), 1d), N.map, ref S[730], J.F1((_154, e_674) => { Val q_675 = J.New((Val)Sculpt_13);
_ = J.M(q_675, N.add, ref S[731], tube_10(J.A(J.A(0d, 0.2d, 0d), J.A((J.N(e_674) * 0.08d), (-0.6d), 0.16d), J.A((J.N(e_674) * 0.12d), (-1.35d), 0.1d), J.A((J.N(e_674) * 0.05d), (-1.85d), (-0.12d))), J.A(0.2d, 0.19d, 0.13d, 0.015d), 12d, 24d, default(Val)), J.F1((_155, v_676) => J.C(mix_14(I_661, 14203016d), (J.Yn(v_676, ref S[732]) + 0.4d))));
return J.M(q_675, N.mesh, ref S[733], mat_657, b_656, J.A((J.N(e_674) * 0.42d), 1.72d, 3.05d));
}));
return J.O(L17, tusks_663, J.M(J.A((-1d), 1d), N.map, ref S[734], J.F1((_156, e_677) => glowEye_20(b_656, b_656, lidded_21(0.13d, e_677, 0.25d, 0.4d), 10149887d, J.A((J.N(e_677) * 0.46d), 2.6d, 2.95d), (J.N(e_677) * 0.5d)))));
}), J.F2((self157, b_678, mat_679) => { double I_681 = default(double);
double D_682 = default(double);
double R_683 = default(double);
Val head_684 = default(Val);
Val h_685 = default(Val);
Val s_680 = J.New((Val)Sculpt_13);
I_681 = 8160402d;
D_682 = 4080462d;
R_683 = 11036746d;
_ = J.M(s_680, N.add, ref S[735], egg_8(1.15d, 1d, 1.85d, Val.Null, 40d, 3d), I_681, J.A(0d, 2.1d, (-0.1d)));
{ double k_687 = 0d;
for (; (k_687 < 5d); k_687++) { { double z_688 = (1.25d - (k_687 * 0.68d));
_ = J.M(s_680, N.add, ref S[736], egg_8((1.24d - (Math.Abs((k_687 - 2d)) * 0.03d)), 0.62d, 0.42d, J.F2((_158, v_689, u_690) => { if ((J.Zn(u_690, ref S[738]) < 0d)) { _ = J.Set(v_689, N.y, ref S[742], (J.Yn(v_689, ref S[739]) + ((J.Zn(u_690, ref S[740]) * J.Zn(u_690, ref S[741])) * 0.16d)));
}
_ = J.Set(v_689, N.y, ref S[744], Lib.Max(J.Yn(v_689, ref S[743]), (-0.35d)));
return default(Val);
}), 30d, 2.6d), (J.T((k_687 % 2d)) ? D_682 : 5923182d), J.A(0d, 2.68d, z_688), J.A(0.12d, 0d, 0d));
{ double j_691 = (-3d);
for (; (j_691 <= 3d); j_691++) { { _ = J.M(s_680, N.add, ref S[745], egg_8(0.065d, 0.065d, 0.065d, Val.Null, 8d, default(Val)), 13159636d, J.A((Lib.Sin((j_691 * 0.38d)) * 1.2d), (2.72d + (Lib.Cos((j_691 * 0.38d)) * 0.5d)), (z_688 + 0.33d)));
} } }
} } }
_ = J.M(s_680, N.add, ref S[746], egg_8(1d, 0.5d, 1.6d, default(Val), default(Val), default(Val)), D_682, J.A(0d, 1.45d, (-0.1d)));
{ Arr t37 = (kept24 ??= J.It(J.A((-1d), 1d))); for (int it37 = 0; it37 < t37.n; it37++) { Val e_692 = t37.a[it37];
{ { double k_693 = 0d;
for (; (k_693 < 4d); k_693++) { { _ = J.M(s_680, N.add, ref S[747], egg_8(0.05d, 0.3d, 0.1d, Val.Null, 10d, default(Val)), 16747066d, J.A((J.N(e_692) * 1.14d), 1.95d, (0.55d - (k_693 * 0.42d))));
} } }
} } }
_ = J.M(s_680, N.add, ref S[748], tube_10(J.A(J.A(0d, 2.5d, (-1.8d)), J.A(0d, 2.9d, (-2.2d)), J.A(0d, 2.6d, (-2.5d))), J.A(0.14d, 0.12d, 0.06d), 10d, 0d, default(Val)), R_683);
_ = J.M(s_680, N.mesh, ref S[749], mat_679, b_678);
head_684 = grp_19(b_678, J.A(0d, 2.5d, 1.9d));
h_685 = J.New((Val)Sculpt_13);
_ = J.M(h_685, N.add, ref S[750], tube_10(J.A(J.A(0d, 0d, (-0.5d)), J.A(0d, 0.05d, 0.1d)), J.A(0.75d, 0.62d), 18d, 14d, J.F1((_159, t_694) => (Val)((1d + (0.05d * Lib.Sin((J.N(t_694) * 40d))))))), D_682);
_ = J.M(h_685, N.add, ref S[751], egg_8(0.7d, 0.72d, 0.78d, Val.Null, 30d, 2.7d), I_681, J.A(0d, 0.05d, 0.4d));
_ = J.M(h_685, N.add, ref S[752], egg_8(0.5d, 0.4d, 0.52d, Val.Null, 26d, 2.7d), D_682, J.A(0d, (-0.3d), 1.1d));
_ = J.M(h_685, N.add, ref S[753], egg_8(0.78d, 0.16d, 0.6d, Val.Null, 26d, 2.6d), D_682, J.A(0d, 0.62d, 0.45d), J.A(0.22d, 0d, 0d));
_ = J.M(h_685, N.add, ref S[754], egg_8(0.2d, 0.9d, 0.12d, Val.Null, 18d, 2.6d), R_683, J.A(0d, 0.28d, 1.14d), J.A((-0.35d), 0d, 0d));
_ = J.M(h_685, N.pair, ref S[755], J.F1((_160, e_695) => { _ = spiral_22(e_695, 0.98d, 5.2d, 0.4d, 0.8d, R_683, h_685, J.A((J.N(e_695) * 0.5d), 0.6d, 0.15d), J.A(0d, 0d, 0d));
_ = J.M(h_685, N.add, ref S[756], egg_8(0.07d, 0.07d, 0.07d, Val.Null, 8d, default(Val)), 16747066d, J.A((J.N(e_695) * 0.2d), (-0.32d), 1.6d));
{ Arr t38 = (kept25 ??= J.It(J.A(0.2d, (-0.15d)))); for (int it38 = 0; it38 < t38.n; it38++) { Val y_696 = t38.a[it38];
{ _ = J.M(h_685, N.add, ref S[757], egg_8(0.07d, 0.07d, 0.07d, Val.Null, 8d, default(Val)), 13159636d, J.A((J.N(e_695) * 0.7d), (J.N(y_696) - 0.1d), 0.6d));
} } }
return default(Val);
}));
_ = J.M(h_685, N.add, ref S[758], lathe_11(J.A(J.A(0.2d, (-0.03d)), J.A(0.26d, 0d), J.A(0.2d, 0.03d)), default(Val), 28d), 14729328d, J.A(0d, (-0.62d), 1.58d), J.A((Math.PI / 2d), 0d, 0d));
_ = J.M(h_685, N.mesh, ref S[759], mat_679, head_684);
Val legs_686 = J.M(J.A(J.A((-0.75d), (-1.2d)), J.A(0.75d, (-1.2d)), J.A((-0.75d), 1.2d), J.A(0.75d, 1.2d)), N.map, ref S[760], J.F1((_161, p161_0) => { Val x_697 = J.At(p161_0, 0d);
Val z_698 = J.At(p161_0, 1d);
Val g_699 = grp_19(b_678, J.A(x_697, 1.2d, z_698));
Val q_700 = J.New((Val)Sculpt_13);
_ = J.M(q_700, N.add, ref S[761], egg_8(0.42d, 0.45d, 0.45d, default(Val), default(Val), default(Val)), I_681, J.A(0d, 0.05d, 0d));
_ = J.M(q_700, N.add, ref S[762], tube_10(J.A(J.A(0d, 0d, 0d), J.A(0d, (-0.9d), 0d)), J.A(0.25d, 0.22d), 12d, 0d, default(Val)), D_682);
_ = J.M(q_700, N.add, ref S[763], egg_8(0.3d, 0.24d, 0.3d, default(Val), default(Val), default(Val)), R_683, J.A(0d, (-0.5d), 0d));
_ = J.M(q_700, N.add, ref S[764], lathe_11(J.A(J.A(0.01d, (-1.2d)), J.A(0.42d, (-1.18d)), J.A(0.42d, (-1.02d)), J.A(0.26d, (-0.75d))), default(Val), 28d), D_682);
_ = J.M(q_700, N.mesh, ref S[765], mat_679, g_699);
return g_699;
}));
return J.O(L18, head_684, legs_686, J.M(J.A((-1d), 1d), N.map, ref S[766], J.F1((_162, e_701) => glowEye_20(b_678, head_684, lidded_21(0.16d, e_701, 0.3d, 0.4d), 16756816d, J.A((J.N(e_701) * 0.42d), 0.2d, 1.05d), (J.N(e_701) * 0.35d)))));
}), J.F4((self163, mat_702, k_703, n_704, r_705) => { Val s_707 = default(Val);
Val T_708 = default(Val);
double F_709 = default(double);
Val g_706 = (Val)new Three.Group();
s_707 = J.New((Val)Sculpt_13);
T_708 = mix_14(15789256d, 5943488d);
F_709 = 15764074d;
_ = J.M(s_707, N.add, ref S[767], egg_8(J.N(r_705), (J.N(r_705) * 0.88d), (J.N(r_705) * 1.25d), Val.Null, 32d, default(Val)), J.F1((_164, v_710) => { double q_711 = (Lib.Sin((J.Xn(v_710, ref S[768]) * 7d)) * Lib.Sin(((J.Zn(v_710, ref S[769]) * 7d) + (J.Yn(v_710, ref S[770]) * 5d))));
return J.M(J.C(T_708, ((J.Yn(v_710, ref S[771]) / J.N(r_705)) + 0.75d)), N.lerp, ref S[772], C_4((Val)(2779784d)), ((J.Yn(v_710, ref S[774]) > 0d) ? (Lib.Max(0d, q_711) * 0.45d) : 0d));
}));
{ double i_712 = 0d;
for (; (i_712 < (J.T(k_703) ? 3d : 0d)); i_712++) { { _ = J.M(s_707, N.add, ref S[775], blade_12((Val)(((1.5d * (1d - ((J.N(k_703) / J.N(n_704)) * 0.45d))) - (i_712 * 0.2d))), 0.75d, (-0.35d), 0.35d), (J.T(i_712) ? 16035978d : F_709), J.A(0d, (J.N(r_705) * 0.72d), ((1d - i_712) * 0.55d)), J.A((-0.45d), ((Math.PI / 2d) * 0d), 0d), J.A(0.35d, 1d, 1.6d));
} } }
if (J.Eq(k_703, (Val)(2d))) { _ = J.M(s_707, N.pair, ref S[776], J.F1((_165, e_713) => { { double i_714 = 0d;
for (; (i_714 < 5d); i_714++) { { _ = J.M(s_707, N.add, ref S[777], blade_12((Val)((1.9d - (i_714 * 0.24d))), 0.55d, 0.15d, 0.35d), (J.T((i_714 % 2d)) ? 16035978d : F_709), J.A(((J.N(e_713) * J.N(r_705)) * 0.75d), (-0.1d), (0.2d - (i_714 * 0.16d))), J.A(((-0.35d) - (i_714 * 0.24d)), 0d, ((-J.N(e_713)) * 1.65d)));
} } }
return default(Val);
}));
}
if (J.Eq(k_703, (Val)((J.N(n_704) - 1d)))) { _ = J.M(s_707, N.pair, ref S[778], J.F1((_166, e_715) => { { double i_716 = 0d;
for (; (i_716 < 4d); i_716++) { { _ = J.M(s_707, N.add, ref S[779], blade_12((Val)((2.2d - (i_716 * 0.3d))), 0.6d, 0.1d, 0.35d), (J.T((i_716 % 2d)) ? 16035978d : F_709), J.A((J.N(e_715) * 0.1d), 0d, (-J.N(r_705))), J.A(((-Math.PI) / 2d), 0d, (J.N(e_715) * (0.25d + (i_716 * 0.3d)))));
} } }
return default(Val);
}));
}
if (J.Eq(k_703, (Val)(0d))) { _ = J.M(s_707, N.add, ref S[780], egg_8(1.05d, 0.62d, 1.35d, Val.Null, 30d, 2.4d), J.M(J.C(T_708, 0.95d), N.getHex, ref S[781]), J.A(0d, 0.12d, 1.35d));
_ = J.M(s_707, N.add, ref S[782], egg_8(0.95d, 0.3d, 1.2d, Val.Null, 28d, 2.4d), 15262908d, J.A(0d, (-0.62d), 1.2d), J.A(0.16d, 0d, 0d));
_ = J.M(s_707, N.add, ref S[783], egg_8(0.85d, 0.16d, 1.1d, default(Val), default(Val), default(Val)), 11029072d, J.A(0d, (-0.36d), 1.25d), J.A(0.08d, 0d, 0d));
_ = J.M(s_707, N.pair, ref S[784], J.F1((_167, e_717) => { { double i_718 = 0d;
for (; (i_718 < 6d); i_718++) { { _ = J.M(s_707, N.add, ref S[785], tube_10(J.A(J.A(0d, 0d, 0d), J.A(0d, (-0.3d), 0.03d)), J.A(0.085d, 0.01d), 6d, 0d, default(Val)), 16775920d, J.A((J.N(e_717) * (0.92d - ((i_718 * i_718) * 0.022d))), (-0.24d), (1.1d + (i_718 * 0.27d))));
} } }
_ = J.M(s_707, N.add, ref S[786], egg_8(0.14d, 0.1d, 0.12d, default(Val), default(Val), default(Val)), 2775664d, J.A((J.N(e_717) * 0.3d), 0.48d, 2.5d));
_ = J.M(s_707, N.add, ref S[787], tube_10(J.A(J.A((J.N(e_717) * 0.3d), 0.85d, 1.6d), J.A((J.N(e_717) * 0.72d), 0.98d, 1.3d), J.A((J.N(e_717) * 0.98d), 0.75d, 0.75d)), J.A(0.1d, 0.18d, 0.08d), 10d, 0d, default(Val)), 2779784d);
_ = J.M(s_707, N.add, ref S[788], tube_10(J.A(J.A((J.N(e_717) * 0.6d), 0.95d, 0.4d), J.A((J.N(e_717) * 0.95d), 1.7d, (-0.3d)), J.A((J.N(e_717) * 0.85d), 2.1d, (-1.3d))), J.A(0.24d, 0.16d, 0.01d), 12d, 0d, default(Val)), 16050372d);
{ double i_719 = 0d;
for (; (i_719 < 5d); i_719++) { { _ = J.M(s_707, N.add, ref S[789], blade_12((Val)((1.35d - (i_719 * 0.12d))), 0.5d, 0.2d, 0.35d), (J.T((i_719 % 2d)) ? 16035978d : F_709), J.A((J.N(e_717) * 1.2d), (0.35d - (i_719 * 0.24d)), 0.1d), J.A((-0.7d), 0d, ((-J.N(e_717)) * (0.9d + (i_719 * 0.35d)))));
} } }
_ = J.M(s_707, N.add, ref S[790], tube_10(J.A(J.A((J.N(e_717) * 0.75d), (-0.1d), 2.3d), J.A((J.N(e_717) * 1.4d), (-0.3d), 2.6d), J.A((J.N(e_717) * 1.8d), (-0.9d), 2d)), J.A(0.07d, 0.05d, 0.01d), 7d, 0d, default(Val)), F_709);
return default(Val);
}));
{ double i_720 = 0d;
for (; (i_720 < 4d); i_720++) { { _ = J.M(s_707, N.add, ref S[791], blade_12((Val)(1d), 0.5d, (-0.3d), 0.35d), F_709, J.A(0d, 1.05d, (0.5d - (i_720 * 0.4d))), J.A((-0.7d), 0d, 0d), J.A(0.35d, 1d, 1.4d));
} } }
}
_ = J.M(s_707, N.mesh, ref S[792], mat_702, g_706);
if (J.Eq(k_703, (Val)(0d))) { { Arr t39 = (kept26 ??= J.It(J.A((-1d), 1d))); for (int it39 = 0; it39 < t39.n; it39++) { Val e_721 = t39.a[it39];
{ _ = glowEye_20(g_706, g_706, lidded_21(0.24d, e_721, 0.3d, 0.35d), 16773792d, J.A((J.N(e_721) * 0.82d), 0.62d, 1.42d), (J.N(e_721) * 0.75d));
} } }
}
return g_706;
}), J.F3((self168, b_722, strawM_723, sackM_724) => { double wood_725 = default(double);
Val w_727 = default(Val);
Val Y_728 = default(Val);
Val st_729 = default(Val);
Val k_730 = default(Val);
Val J_731 = default(Val);
wood_725 = 9069122d;
Val woodM_726 = skin_7(default(Val));
w_727 = J.New((Val)Sculpt_13);
Y_728 = J.F1((_169, u_732) => J.C(mix_14(12101752d, 16777215d), ((J.Yn(u_732, ref S[793]) * 0.4d) + 0.65d)));
_ = J.M(w_727, N.add, ref S[794], tube_10(J.A(J.A(0d, 0d, 0d), J.A(0.06d, 1.6d, 0d), J.A(0d, 3.2d, 0d)), J.A(0.3d, 0.24d, 0.24d), 9d, 0d, default(Val)), wood_725);
_ = J.M(w_727, N.add, ref S[795], tube_10(J.A(J.A((-2.7d), 4.95d, 0d), J.A(0d, 5.1d, 0d), J.A(2.7d, 4.95d, 0d)), J.A(0.15d, 0.17d, 0.15d), 9d, 0d, default(Val)), wood_725);
_ = J.M(w_727, N.pair, ref S[796], J.F1((_170, e_733) => { { double k_734 = 0d;
for (; (k_734 < 4d); k_734++) { { _ = J.M(w_727, N.add, ref S[797], tube_10(J.A(J.A(0d, 0d, 0d), J.A((J.N(e_733) * 0.45d), ((k_734 - 1.5d) * 0.28d), 0.1d), J.A((J.N(e_733) * 0.9d), (((k_734 - 1.5d) * 0.42d) - 0.12d), 0.25d)), J.A(0.075d, 0.06d, 0.02d), 6d, 0d, default(Val)), wood_725, J.A((J.N(e_733) * 2.7d), 4.95d, 0d));
} } }
return default(Val);
}));
_ = J.M(w_727, N.add, ref S[798], lathe_11(J.A(J.A(0.75d, 0.1d), J.A(2.1d, (-0.08d)), J.A(2.2d, 0d), J.A(2.1d, 0.08d), J.A(1d, 0.22d), J.A(0.85d, 0.8d), J.A(0.55d, 1.45d), J.A(0.12d, 1.9d), J.A(0.01d, 1.9d)), J.F2((_171, v_735, a_736) => { double r_737 = Lib.Hypot(J.Xn(v_735, ref S[799]), J.Zn(v_735, ref S[800]));
if ((r_737 > 1d)) { _ = J.Set(v_735, N.y, ref S[802], (J.Yn(v_735, ref S[801]) + ((Lib.Sin(((J.N(a_736) * 3d) + 1d)) * 0.2d) * (r_737 - 1d))));
}
if ((J.Yn(v_735, ref S[804]) > 0.8d)) { _ = J.Set(v_735, N.x, ref S[807], (J.Xn(v_735, ref S[805]) + ((J.Yn(v_735, ref S[806]) - 0.8d) * 0.4d)));
}
return default(Val);
}), 48d), J.F1((_172, v_738) => ((((J.Yn(v_738, ref S[809]) > 0.2d) && (J.Yn(v_738, ref S[811]) < 0.52d)) && (Lib.Hypot(J.Xn(v_738, ref S[814]), J.Zn(v_738, ref S[815])) > 0.8d)) ? C_4((Val)(12077114d)) : C_4((Val)(6179382d)))), J.A(0d, 6.7d, 0d), J.A((-0.08d), 0d, 0.1d));
_ = J.M(w_727, N.add, ref S[816], blade_12((Val)(0.9d), 0.3d, 0.3d, 0.35d), 15790320d, J.A(0.85d, 7d, 0.3d), J.A(0d, 0d, (-0.5d)));
_ = J.M(w_727, N.mesh, ref S[817], woodM_726, b_722);
st_729 = J.New((Val)Sculpt_13);
_ = J.M(st_729, N.add, ref S[818], egg_8(1.1d, 1.5d, 1d, default(Val), default(Val), default(Val)), 11049064d, J.A(0d, 2.3d, 0d));
{ double k_739 = 0d;
for (; (k_739 < 4d); k_739++) { { _ = J.MN(st_729, N.shag, ref S[819], J.L(J.A(0d, (3.2d - (k_739 * 0.5d)), 0d), J.A((0.95d + (k_739 * 0.15d)), 0.5d, (0.9d + (k_739 * 0.14d))), 110d, 1.5d, 0.1d, Y_728, 0.92d, J.F1((_173, u_740) => (Val)((J.Yn(u_740, ref S[821]) < 0.5d))), (k_739 + 1d)));
} } }
_ = J.MN(st_729, N.shag, ref S[822], J.L(J.A(0d, 5.25d, 0d), J.A(0.75d, 0.25d, 0.7d), 80d, 0.6d, 0.07d, Y_728, 0.6d));
_ = J.M(st_729, N.pair, ref S[823], J.F1((_174, e_741) => J.MN(st_729, N.shag, ref S[824], J.L(J.A((J.N(e_741) * 2.45d), 4.95d, 0d), J.A(0.34d, 0.34d, 0.34d), 60d, 0.85d, 0.07d, Y_728, 0.5d))));
_ = J.MN(st_729, N.shag, ref S[825], J.L(J.A(0d, 6.55d, 0d), J.A(0.92d, 0.3d, 0.9d), 70d, 0.8d, 0.07d, Y_728, 0.85d, J.F1((_175, u_742) => (Val)((J.Zn(u_742, ref S[827]) < 0.55d)))));
_ = J.M(st_729, N.mesh, ref S[828], strawM_723, b_722);
k_730 = J.New((Val)Sculpt_13);
J_731 = mix_14(10126440d, 15785144d);
_ = J.M(k_730, N.add, ref S[829], lathe_11(J.A(J.A(1.25d, 3d), J.A(1.35d, 3.2d), J.A(1.2d, 4.2d), J.A(1.15d, 4.9d), J.A(0.7d, 5.25d), J.A(0.4d, 5.35d)), J.F3((_176, v_743, a_744, t_745) => { double q_746 = (1d + ((0.04d * Lib.Sin((J.N(a_744) * 8d))) * (1d - J.N(t_745))));
_ = J.Set(v_743, N.x, ref S[831], (J.Xn(v_743, ref S[830]) * q_746));
_ = J.Set(v_743, N.z, ref S[833], (J.Zn(v_743, ref S[832]) * q_746));
_ = J.Set(v_743, N.y, ref S[835], (J.Yn(v_743, ref S[834]) + ((Math.Pow((1d - J.N(t_745)), 4d) * Lib.Sin((J.N(a_744) * 9d))) * 0.16d)));
return default(Val);
}), 54d), J.F1((_177, v_747) => J.C(J_731, ((J.Yn(v_747, ref S[836]) - 3d) * 0.4d))));
_ = J.M(k_730, N.pair, ref S[837], J.F1((_178, e_748) => { _ = J.M(k_730, N.add, ref S[838], tube_10(J.A(J.A((J.N(e_748) * 0.9d), 5d, 0d), J.A((J.N(e_748) * 1.7d), 4.98d, 0d), J.A((J.N(e_748) * 2.4d), 4.9d, 0d)), J.A(0.48d, 0.46d, 0.5d), 16d, 0d, default(Val)), J.M(J.C(J_731, 0.75d), N.getHex, ref S[839]));
_ = J.M(k_730, N.add, ref S[840], egg_8(0.3d, 0.34d, 0.06d, Val.Null, 12d, 4d), ((J.N(e_748) > 0d) ? 12081738d : 5929626d), J.A((J.N(e_748) * 0.5d), 3.7d, 1.2d), J.A(0d, (J.N(e_748) * 0.35d), (J.N(e_748) * 0.2d)));
return default(Val);
}));
_ = J.M(k_730, N.add, ref S[841], egg_8(0.98d, 0.95d, 0.92d, J.F2((_179, v_749, u_750) => { double a_751 = Lib.Atan2(J.Xn(u_750, ref S[842]), J.Zn(u_750, ref S[843]));
if ((J.Yn(u_750, ref S[845]) < (-0.4d))) { double q_752 = (1d + (0.08d * Lib.Sin((a_751 * 10d))));
_ = J.Set(v_749, N.x, ref S[847], (J.Xn(v_749, ref S[846]) * q_752));
_ = J.Set(v_749, N.z, ref S[849], (J.Zn(v_749, ref S[848]) * q_752));
}
return default(Val);
}), 40d, default(Val)), J.M(J.C(J_731, 0.85d), N.getHex, ref S[850]), J.A(0d, 6.05d, 0d));
_ = J.M(k_730, N.add, ref S[851], tube_10(J.M((Val)J.A0().AddAll(Lib.Array(9d)), N.map, ref S[852], J.F2((_180, __753, i_754) => J.A(((J.N(i_754) - 4d) * 0.14d), ((5.66d - (Math.Abs((J.N(i_754) % 2d)) * 0.09d)) - ((1d - Math.Pow(((J.N(i_754) - 4d) / 4d), 2d)) * 0.1d)), (0.82d + ((1d - Math.Pow(((J.N(i_754) - 4d) / 4d), 2d)) * 0.12d))))), J.A(0.03d, 0.03d), 6d, 30d, default(Val)), 3811872d);
_ = J.M(k_730, N.add, ref S[853], tube_10(J.A(J.A(0d, 6.02d, 0.85d), J.A(0.04d, 5.98d, 1.2d), J.A((-0.02d), 6.05d, 1.5d)), J.A(0.13d, 0.09d, 0.02d), 9d, 0d, default(Val)), 15237690d);
_ = J.M(k_730, N.pair, ref S[854], J.F1((_181, e_755) => J.M(k_730, N.add, ref S[855], egg_8(0.27d, 0.27d, 0.07d, Val.Null, 16d, default(Val)), 3811872d, J.A((J.N(e_755) * 0.37d), 6.25d, 0.82d), J.A((-0.1d), (J.N(e_755) * 0.35d), 0d))));
_ = J.M(k_730, N.mesh, ref S[856], sackM_724, b_722);
{ Arr t40 = (kept27 ??= J.It(J.A((-1d), 1d))); for (int it40 = 0; it40 < t40.n; it40++) { Val e_756 = t40.a[it40];
{ _ = glowEye_20(b_722, b_722, lidded_21(0.19d, e_756, 0.3d, 0.35d), 16752704d, J.A((J.N(e_756) * 0.38d), 6.24d, 0.88d), (J.N(e_756) * 0.35d));
} } }
return default(Val);
}), J.F3((self182, w_757, ball_758, bellyM_759) => { Val A_760 = default(Val);
double K_761 = default(double);
Val s_764 = default(Val);
A_760 = mix_14(7236194d, 13156524d);
K_761 = 13146742d;
double M_762 = 8034890d;
Val mat_763 = skin_7(J.O(L7, 3d));
s_764 = J.New((Val)Sculpt_13);
_ = J.M(s_764, N.add, ref S[857], egg_8(1.75d, 1.7d, 2.3d, J.F1((_183, v_767) => { if ((J.Yn(v_767, ref S[859]) < 0d)) { _ = J.Set(v_767, N.y, ref S[861], (J.Yn(v_767, ref S[860]) * 0.25d));
}
return default(Val);
}), 36d, default(Val)), J.M(J.C(A_760, 0.2d), N.getHex, ref S[862]), J.A(0d, 0.6d, 0d));
{ double k_768 = 0d;
for (; (k_768 < 7d); k_768++) { { double r_770 = default(double);
double t_769 = ((k_768 - 3d) / 3d);
r_770 = (1.92d * Math.Sqrt((1d - ((t_769 * t_769) * 0.62d))));
_ = J.M(s_764, N.add, ref S[863], egg_8(r_770, r_770, 0.52d, J.F1((_184, v_771) => { if ((J.Yn(v_771, ref S[865]) < (-0.05d))) { _ = J.Set(v_771, N.y, ref S[866], (-0.05d));
}
double a_772 = Lib.Atan2(J.Xn(v_771, ref S[867]), J.Yn(v_771, ref S[868]));
_ = J.Set(v_771, N.x, ref S[870], (J.Xn(v_771, ref S[869]) * (1d + (0.025d * Lib.Cos((a_772 * 14d))))));
_ = J.Set(v_771, N.y, ref S[872], (J.Yn(v_771, ref S[871]) * (1d + (0.025d * Lib.Cos((a_772 * 14d))))));
return default(Val);
}), 40d, default(Val)), J.F1((_185, v_773) => J.C(A_760, ((0.3d + ((J.Yn(v_773, ref S[873]) / r_770) * 0.45d)) + (0.14d * Lib.Cos((Lib.Atan2(J.Xn(v_773, ref S[874]), J.Yn(v_773, ref S[875])) * 14d)))))), J.A(0d, 0.6d, (t_769 * 1.95d)), J.A((t_769 * 0.45d), 0d, 0d));
} } }
{ double k_774 = 0d;
for (; (k_774 < 5d); k_774++) { { _ = J.M(s_764, N.add, ref S[876], egg_8((0.34d + ((k_774 % 2d) * 0.16d)), 0.12d, 0.3d, default(Val), default(Val), default(Val)), M_762, J.A((Lib.Sin((k_774 * 2.2d)) * 0.8d), (2.25d - ((k_774 % 3d) * 0.12d)), ((k_774 - 2d) * 0.55d)), J.A(((k_774 - 2d) * 0.15d), 0d, ((-Lib.Sin((k_774 * 2.2d))) * 0.45d)));
} } }
_ = J.M(s_764, N.add, ref S[877], tube_10(J.A(J.A(0d, 0.85d, 1.7d), J.A(0d, 0.95d, 2.3d), J.A(0d, 0.78d, 2.9d), J.A(0d, 0.66d, 3.35d)), J.A(0.75d, 0.6d, 0.38d, 0.2d), 18d, 0d, default(Val)), K_761);
_ = J.M(s_764, N.add, ref S[878], egg_8(0.17d, 0.14d, 0.13d, default(Val), default(Val), default(Val)), 3810848d, J.A(0d, 0.72d, 3.42d));
_ = J.M(s_764, N.add, ref S[879], egg_8(0.52d, 0.16d, 0.62d, default(Val), default(Val), default(Val)), J.M(J.C(A_760, 0.7d), N.getHex, ref S[880]), J.A(0d, 1.42d, 2.3d), J.A(0.28d, 0d, 0d));
_ = J.M(s_764, N.pair, ref S[881], J.F1((_186, e_775) => { _ = J.M(s_764, N.add, ref S[882], egg_8(0.17d, 0.42d, 0.09d, default(Val), default(Val), default(Val)), K_761, J.A((J.N(e_775) * 0.46d), 1.72d, 2d), J.A((-0.35d), 0d, (J.N(e_775) * (-0.35d))));
_ = J.M(s_764, N.add, ref S[883], egg_8(0.1d, 0.3d, 0.06d, default(Val), default(Val), default(Val)), 15251616d, J.A((J.N(e_775) * 0.46d), 1.71d, 2.08d), J.A((-0.35d), 0d, (J.N(e_775) * (-0.35d))));
_ = J.M(s_764, N.add, ref S[884], egg_8(0.16d, 0.05d, 0.12d, default(Val), default(Val), default(Val)), 9070672d, J.A((J.N(e_775) * 0.36d), 1.27d, 2.68d), J.A(0.3d, (J.N(e_775) * 0.5d), (J.N(e_775) * (-0.35d))));
{ Arr t41 = (kept28 ??= J.It(J.A((-1.1d), 1.15d))); for (int it41 = 0; it41 < t41.n; it41++) { Val z_776 = t41.a[it41];
{ _ = J.M(s_764, N.add, ref S[885], tube_10(J.A(J.A((J.N(e_775) * 1.15d), 0.75d, z_776), J.A((J.N(e_775) * 1.42d), 0.4d, J.Add(z_776, (Val)(0.05d))), J.A((J.N(e_775) * 1.42d), 0.12d, J.Add(z_776, (Val)(0.12d)))), J.A(0.42d, 0.34d, 0.34d), 12d, 0d, default(Val)), K_761);
{ double k_777 = (-1d);
for (; (k_777 <= 1d); k_777++) { { _ = J.M(s_764, N.add, ref S[886], tube_10(J.A(J.A(0d, 0.05d, 0d), J.A(0d, 0.04d, 0.24d), J.A(0d, (-0.06d), 0.42d)), J.A(0.1d, 0.09d, 0.01d), 7d, 0d, default(Val)), 15787212d, J.A(((J.N(e_775) * 1.42d) + (k_777 * 0.18d)), 0.12d, J.Add(z_776, (Val)(0.3d))));
} } }
} } }
return default(Val);
}));
_ = J.M(s_764, N.add, ref S[887], tube_10(J.A(J.A(0d, 0.75d, (-1.9d)), J.A(0d, 0.6d, (-2.6d)), J.A(0.15d, 0.45d, (-3.3d)), J.A(0.45d, 0.5d, (-3.8d))), J.A(0.5d, 0.36d, 0.22d, 0.03d), 14d, 40d, J.F1((_187, t_778) => (Val)((1d + (0.1d * Lib.Sin((J.N(t_778) * 50d))))))), J.M(J.C(A_760, 0.6d), N.getHex, ref S[888]));
_ = J.M(s_764, N.mesh, ref S[889], mat_763, w_757);
Val be_765 = (Val)new Three.Mesh(egg_8(1.6d, 0.5d, 2d, default(Val), default(Val), default(Val)), bellyM_759);
_ = J.Set(J.Get(be_765, N.position, ref S[891]), N.y, ref S[892], 0.48d);
_ = J.Set(J.Get(be_765, N.userData, ref S[894]), N.crisp, ref S[895], true);
_ = J.M(w_757, N.add, ref S[896], be_765);
{ Arr t44 = (kept29 ??= J.It(J.A((-1d), 1d))); for (int it44 = 0; it44 < t44.n; it44++) { Val e_779 = t44.a[it44];
{ _ = glowEye_20(w_757, w_757, lidded_21(0.13d, e_779, 0.3d, 0.35d), 16760928d, J.A((J.N(e_779) * 0.38d), 1.12d, 2.76d), (J.N(e_779) * 0.6d));
} } }
Val b_766 = J.New((Val)Sculpt_13);
{ double k_780 = 0d;
for (; (k_780 < 9d); k_780++) { { double a_781 = ((k_780 / 9d) * Math.PI);
_ = J.M(b_766, N.add, ref S[897], egg_8(1.93d, 1.93d, 0.42d, J.F1((_188, v_782) => { double q_783 = Lib.Atan2(J.Xn(v_782, ref S[898]), J.Yn(v_782, ref S[899]));
_ = J.Set(v_782, N.x, ref S[901], (J.Xn(v_782, ref S[900]) * (1d + (0.02d * Lib.Cos((q_783 * 14d))))));
_ = J.Set(v_782, N.y, ref S[903], (J.Yn(v_782, ref S[902]) * (1d + (0.02d * Lib.Cos((q_783 * 14d))))));
return default(Val);
}), 34d, default(Val)), J.F1((_189, v_784) => J.C(A_760, ((0.5d + (0.2d * Lib.Cos((Lib.Atan2(J.Xn(v_784, ref S[904]), J.Yn(v_784, ref S[905])) * 14d)))) + (J.Zn(v_784, ref S[906]) * 0.3d)))), J.A(0d, 0d, 0d), J.A(0d, a_781, 0d));
} } }
{ double k_785 = 0d;
for (; (k_785 < 5d); k_785++) { { double y_786 = (0.5d - (k_785 * 0.2d));
double a_787 = (k_785 * 2.4d);
double h_788 = Math.Sqrt((1d - (y_786 * y_786)));
Val o_789 = (Val)new Three.Object3D();
_ = J.M(J.Get(o_789, N.position, ref S[907]), N.set, ref S[908], ((Lib.Cos(a_787) * h_788) * 1.9d), (y_786 * 1.9d), ((Lib.Sin(a_787) * h_788) * 1.9d));
_ = J.M(o_789, N.lookAt, ref S[909], 0d, 0d, 0d);
_ = J.M(o_789, N.updateMatrix, ref S[910]);
_ = J.M(b_766, N.put, ref S[911], egg_8(0.4d, 0.34d, 0.12d, default(Val), default(Val), default(Val)), M_762, J.Get(o_789, N.matrix, ref S[912]));
} } }
_ = J.M(b_766, N.mesh, ref S[913], mat_763, ball_758);
return default(Val);
}), J.F2((self190, g_790, iceMat_791) => { Val s_792 = default(Val);
Val R_793 = default(Val);
Val q_798 = default(Val);
Val Q_799 = default(Val);
s_792 = J.New((Val)Sculpt_13);
R_793 = mix_14(5004404d, 11058384d);
Val lump_794(Val k_801) => J.F2((_192, v_802, u_803) => { _ = J.M(v_802, N.multiplyScalar, ref S[914], ((1d + ((0.05d * Lib.Sin(J.N(J.Add((Val)((J.Xn(u_803, ref S[915]) * 5d)), k_801)))) * Lib.Sin(((J.Yn(u_803, ref S[916]) * 6d) + (J.N(k_801) * 2d))))) + (0.03d * Lib.Sin(J.N(J.Add((Val)((J.Zn(u_803, ref S[917]) * 9d)), k_801))))));
return default(Val);
});
Val add_795(Val r_804, Val p_805, Val k_806, Val c_807, Val rot_808) => J.M(s_792, N.add, ref S[918], J.CSN(egg_8_v, default(Val), J.A0().AddAll(r_804).Add(lump_794(k_806)).Add(26d).Add(2.6d)), (J.NN(out Val t45, c_807) ? t45 : J.F1((_194, v_809) => J.C(R_793, (((J.Yn(v_809, ref S[919]) / J.N(J.At(r_804, 1d))) * 0.4d) + 0.45d)))), p_805, rot_808);
_ = add_795(J.A(1.55d, 1.45d, 1.15d), J.A(0d, 3.35d, 0d), (Val)(1d), default(Val), default(Val));
_ = add_795(J.A(1.05d, 0.6d, 0.9d), J.A(0d, 2.1d, 0d), (Val)(4d), default(Val), default(Val));
_ = add_795(J.A(0.72d, 0.74d, 0.7d), J.A(0d, 5.05d, 0.25d), (Val)(2d), default(Val), default(Val));
_ = add_795(J.A(0.8d, 0.2d, 0.42d), J.A(0d, 5.42d, 0.6d), (Val)(3d), (Val)(6320780d), J.A(0.25d, 0d, 0d));
_ = J.M(s_792, N.add, ref S[920], egg_8(0.17d, 0.2d, 0.2d, default(Val), default(Val), default(Val)), 10137798d, J.A(0d, 4.98d, 0.96d));
_ = J.M(s_792, N.pair, ref S[921], J.F1((_195, e_810) => { _ = add_795(J.A(0.8d, 0.62d, 0.72d), J.A((J.N(e_810) * 1.62d), 4.25d, 0d), J.Add((Val)(5d), e_810), Val.Null, J.A(0d, 0d, (J.N(e_810) * (-0.3d))));
_ = add_795(J.A(0.48d, 0.85d, 0.5d), J.A((J.N(e_810) * 2.05d), 3.2d, 0.1d), J.Add((Val)(7d), e_810), default(Val), default(Val));
_ = add_795(J.A(0.66d, 0.72d, 0.62d), J.A((J.N(e_810) * 2.1d), 2.2d, 0.35d), J.Add((Val)(9d), e_810), default(Val), default(Val));
{ double k_811 = 0d;
for (; (k_811 < 3d); k_811++) { { _ = J.M(s_792, N.add, ref S[922], egg_8(0.2d, 0.32d, 0.22d, Val.Null, 14d, 2.6d), 8558254d, J.A(((J.N(e_810) * 2.1d) + ((k_811 - 1d) * 0.36d)), 1.62d, 0.6d), J.A(0.3d, 0d, 0d));
} } }
_ = add_795(J.A(0.62d, 0.95d, 0.62d), J.A((J.N(e_810) * 0.85d), 1.15d, 0d), J.Add((Val)(11d), e_810), default(Val), default(Val));
_ = add_795(J.A(0.78d, 0.34d, 0.95d), J.A((J.N(e_810) * 0.88d), 0.28d, 0.2d), J.Add((Val)(13d), e_810), default(Val), default(Val));
return default(Val);
}));
_ = J.MN(s_792, N.shag, ref S[923], J.L(J.A(0d, 4.72d, 0.55d), J.A(0.55d, 0.3d, 0.42d), 90d, 1.5d, 0.12d, 15792895d, 0.95d, J.F1((_196, u_812) => (Val)(((J.Yn(u_812, ref S[925]) < 0.2d) && (J.Zn(u_812, ref S[927]) > (-0.1d)))))));
_ = J.M(s_792, N.add, ref S[928], egg_8(0.4d, 0.05d, 0.05d, default(Val), default(Val), default(Val)), 2765896d, J.A(0d, 4.72d, 0.96d));
Val inner_796 = J.M(s_792, N.mesh, ref S[929], skin_7(default(Val)), g_790);
Val shell_797 = grp_19(g_790, default(Val));
q_798 = J.New((Val)Sculpt_13);
Q_799 = J.A(12577023d, 15005951d, 10147064d);
Val put_800(double r_813, double h_814, Val p_815, Val rot_816, double k_817) => J.M(q_798, N.add, ref S[930], shard_23(r_813, h_814, 0.32d), J.At(Q_799, (k_817 % 3d)), p_815, rot_816);
{ double k_818 = 0d;
for (; (k_818 < 13d); k_818++) { { double a_819 = ((k_818 / 13d) * TAU_5);
double y_820 = (2.9d + (((k_818 * 5d) % 4d) * 0.42d));
_ = put_800((0.34d + ((k_818 % 3d) * 0.1d)), (1.5d + (((k_818 * 3d) % 4d) * 0.34d)), J.A((Lib.Sin(a_819) * 1.15d), y_820, (Lib.Cos(a_819) * 0.85d)), J.A((Lib.Cos(a_819) * 1d), 0d, ((-Lib.Sin(a_819)) * 1d)), k_818);
} } }
_ = J.M(q_798, N.pair, ref S[931], J.F1((_198, e_821) => { { double k_822 = 0d;
for (; (k_822 < 4d); k_822++) { { _ = put_800(0.3d, (1.9d - (k_822 * 0.3d)), J.A((J.N(e_821) * (1.5d + (k_822 * 0.16d))), (4.5d - (k_822 * 0.1d)), (0.25d - (k_822 * 0.22d))), J.A(((-0.3d) + (k_822 * 0.05d)), 0d, (J.N(e_821) * ((-0.35d) - (k_822 * 0.26d)))), k_822);
} } }
{ double k_823 = 0d;
for (; (k_823 < 3d); k_823++) { { _ = put_800(0.22d, 1d, J.A((J.N(e_821) * 2.3d), (2.3d + (k_823 * 0.45d)), 0.1d), J.A(0d, 0d, (J.N(e_821) * ((-1.1d) + (k_823 * 0.1d)))), k_823);
} } }
_ = put_800(0.26d, 0.9d, J.A((J.N(e_821) * 0.95d), 1.5d, 0.45d), J.A(1.1d, 0d, 0d), 1d);
return default(Val);
}));
{ double k_824 = (-2d);
for (; (k_824 <= 2d); k_824++) { { _ = put_800(0.2d, (1.5d - (Math.Abs(k_824) * 0.32d)), J.A((k_824 * 0.27d), 5.5d, 0.25d), J.A((-0.12d), 0d, ((-k_824) * 0.22d)), (k_824 + 2d));
} } }
_ = J.M(q_798, N.mesh, ref S[932], iceMat_791, shell_797);
return J.O(L19, inner_796, shell_797, J.M(J.A((-1d), 1d), N.map, ref S[933], J.F1((_199, e_825) => glowEye_20(g_790, g_790, lidded_21(0.17d, e_825, 0.25d, 0.4d), 10158056d, J.A((J.N(e_825) * 0.32d), 5.14d, 0.86d), (J.N(e_825) * 0.3d)))));
}), J.F2((self200, g_826, mat_827) => { Val T_829 = default(Val);
Val st_831 = default(Val);
Val P_834 = default(Val);
Val s_828 = J.New((Val)Sculpt_13);
T_829 = mix_14(2902562d, 5933624d);
Val R_830 = rnd_6((Val)(9d));
_ = J.M(s_828, N.add, ref S[934], egg_8(2.7d, 2.1d, 2.7d, J.F2((_201, v_837, u_838) => { if ((J.Yn(v_837, ref S[936]) < 0d)) { _ = J.Set(v_837, N.y, ref S[938], (J.Yn(v_837, ref S[937]) * 0.1d));
}
_ = J.M(v_837, N.multiplyScalar, ref S[939], (1d + ((0.05d * Lib.Sin((J.Xn(u_838, ref S[940]) * 7d))) * Lib.Sin((J.Zn(u_838, ref S[941]) * 6d)))));
return default(Val);
}), 30d, default(Val)), J.F1((_202, v_839) => J.C(T_829, (J.Yn(v_839, ref S[942]) * 0.35d))));
{ double k_840 = 0d;
for (; (k_840 < 15d); k_840++) { { double a_841 = ((k_840 / 15d) * TAU_5);
double b_842 = ((a_841 + 0.9d) + (J.N(J.C(R_830)) * 0.8d));
double h_843 = (1.5d + (J.N(J.C(R_830)) * 1.5d));
Val pts_844 = J.A(J.A((Lib.Sin(a_841) * 3.1d), 0d, (Lib.Cos(a_841) * 3.1d)), J.A((Lib.Sin(((a_841 + b_842) / 2d)) * 2.95d), (h_843 * 0.85d), (Lib.Cos(((a_841 + b_842) / 2d)) * 2.95d)), J.A((Lib.Sin(b_842) * 2.1d), (h_843 + 0.35d), (Lib.Cos(b_842) * 2.1d)), J.A((Lib.Sin((b_842 + 0.6d)) * 1d), (h_843 + 0.5d), (Lib.Cos((b_842 + 0.6d)) * 1d)));
Val cv_845 = (Val)new Three.CatmullRomCurve3(J.M(pts_844, N.map, ref S[943], J.F1((_203, q_846) => J.CSN(V_3_v, default(Val), J.A0().AddAll(q_846)))));
_ = J.M(s_828, N.add, ref S[944], tube_10(pts_844, J.A(0.24d, 0.22d, 0.17d, 0.08d), 9d, 22d, default(Val)), (J.T((k_840 % 3d)) ? 5913156d : 4872752d));
{ double j_847 = 0d;
for (; (j_847 < 6d); j_847++) { { Val c_848 = J.M(cv_845, N.getPoint, ref S[945], (0.08d + (j_847 * 0.15d)));
Val n_849 = J.M(V_3(J.X(c_848, ref S[946]), (Val)(1.2d), J.Z(c_848, ref S[947])), N.normalize, ref S[948]);
Val o_850 = (Val)new Three.Object3D();
_ = J.M(J.Get(o_850, N.position, ref S[949]), N.copy, ref S[950], c_848);
_ = J.M(J.Get(o_850, N.quaternion, ref S[951]), N.setFromUnitVectors, ref S[952], V_3((Val)(0d), (Val)(1d), (Val)(0d)), n_849);
_ = J.M(o_850, N.updateMatrix, ref S[953]);
_ = J.M(s_828, N.put, ref S[954], tube_10(J.A(J.A(0d, 0d, 0d), J.A(0.02d, 0.4d, 0d), J.A(0.14d, 0.72d, 0d)), J.A(0.13d, 0.08d, 0.005d), 6d, 6d, default(Val)), 13148304d, J.Get(o_850, N.matrix, ref S[955]));
} } }
if (J.T((k_840 % 2d))) { _ = J.M(s_828, N.add, ref S[956], blade_12((Val)(0.9d), 0.55d, 0.3d, 0.35d), 6986300d, J.At(pts_844, 1d), J.A(0.9d, a_841, 0d));
}
} } }
_ = J.M(s_828, N.mesh, ref S[957], mat_827, g_826);
st_831 = J.New((Val)Sculpt_13);
_ = J.M(st_831, N.add, ref S[958], tube_10(J.A(J.A(0d, 1.6d, 0d), J.A(0.3d, 3.2d, 0.1d), J.A((-0.12d), 5d, 0d), J.A(0d, 6.9d, 0d)), J.A(0.85d, 0.6d, 0.46d, 0.55d), 16d, 34d, default(Val)), J.F1((_204, v_851) => J.C(T_829, (J.Yn(v_851, ref S[959]) * 0.13d))));
{ double k_852 = 0d;
for (; (k_852 < 9d); k_852++) { { double y_853 = (2.6d + (k_852 * 0.45d));
double a_854 = (k_852 * 2.4d);
_ = J.M(st_831, N.add, ref S[960], tube_10(J.A(J.A(0d, 0d, 0d), J.A(0d, 0.12d, 0.34d), J.A(0d, 0.02d, 0.62d)), J.A(0.13d, 0.08d, 0.005d), 6d, 6d, default(Val)), 13148304d, J.A(((Lib.Sin(a_854) * 0.4d) + 0.08d), y_853, (Lib.Cos(a_854) * 0.4d)), J.A(0d, a_854, 0d));
} } }
_ = J.M(st_831, N.pair, ref S[961], J.F1((_205, e_855) => { _ = J.M(st_831, N.add, ref S[962], blade_12((Val)(2.6d), 1.1d, 0.35d, 0.35d), 5937722d, J.A((J.N(e_855) * 0.2d), 4.2d, 0d), J.A(0.2d, 0d, ((-J.N(e_855)) * 1.15d)));
_ = J.M(st_831, N.add, ref S[963], blade_12((Val)(1.8d), 0.8d, 0.3d, 0.35d), 6990914d, J.A((J.N(e_855) * 0.1d), 5.2d, 0.1d), J.A(0.7d, 0d, ((-J.N(e_855)) * 0.9d)));
return default(Val);
}));
{ double k_856 = 0d;
for (; (k_856 < 6d); k_856++) { { _ = J.M(st_831, N.add, ref S[964], blade_12((Val)(1.35d), 0.7d, 0.5d, 0.35d), 5937722d, J.A(0d, 6.75d, 0d), J.A(1.15d, ((k_856 / 6d) * TAU_5), 0d));
} } }
Val stem_832 = J.M(st_831, N.mesh, ref S[965], skin_7(default(Val)), g_826);
Val head_833 = grp_19(g_826, J.A(0d, 7d, 0d));
P_834 = mix_14(9049152d, 16738962d);
Val pet_835(double len_857, double w_858, double curl_859) { Val G_860 = (Val)new Three.SphereGeometry(1d, 16d, 12d);
Val p_861 = J.Get(J.Get(G_860, N.attributes, ref S[966]), N.position, ref S[967]);
{ double i_862 = 0d;
for (; (i_862 < J.N(J.Get(p_861, N.count, ref S[969]))); i_862++) { { double x_863 = J.N(J.M(p_861, N.getX, ref S[970], i_862));
double y_864 = J.N(J.M(p_861, N.getY, ref S[971], i_862));
double z_865 = J.N(J.M(p_861, N.getZ, ref S[972], i_862));
double t_866 = ((y_864 + 1d) / 2d);
_ = J.M(p_861, N.setXYZ, ref S[973], i_862, ((x_863 * w_858) * (0.55d + (0.6d * Lib.Sin((t_866 * 2.4d))))), (t_866 * len_857), (((z_865 * 0.09d) - (((x_863 * x_863) * w_858) * 0.55d)) + ((t_866 > 0.72d) ? ((Math.Pow((t_866 - 0.72d), 2d) * curl_859) * 9d) : 0d)));
} } }
_ = J.M(G_860, N.computeVertexNormals, ref S[974]);
return G_860;
}
Val petals_836 = J.A();
{ double i_867 = 0d;
for (; (i_867 < 6d); i_867++) { { Val piv_868 = grp_19(head_833, default(Val));
_ = J.Set(J.Get(piv_868, N.rotation, ref S[976]), N.y, ref S[977], ((i_867 / 6d) * TAU_5));
Val hold_869 = grp_19(piv_868, default(Val));
Val q_870 = J.New((Val)Sculpt_13);
_ = J.M(q_870, N.add, ref S[978], pet_835(3d, 1.15d, 0.8d), J.F1((_207, v_871) => J.C(P_834, (J.Yn(v_871, ref S[979]) / 3d))), J.A(0d, 0d, 0.72d), J.A((-0.22d), 0d, 0d));
_ = J.M(q_870, N.add, ref S[980], pet_835(2.6d, 0.95d, 0.5d), J.F1((_208, v_872) => J.C(P_834, ((J.Yn(v_872, ref S[981]) / 3d) - 0.1d))), J.A(0d, 0d, 0.45d), J.A((-0.14d), 0.5d, 0d));
_ = J.M(q_870, N.mesh, ref S[982], mat_827, hold_869);
_ = J.M(petals_836, N.push, ref S[983], hold_869);
} } }
return J.O(L20, stem_832, head_833, petals_836);
}), J.F2((self209, g_873, mat_874) => { Val s_875 = default(Val);
double rock_876 = default(double);
Val w_879 = default(Val);
Val cr_881 = default(Val);
s_875 = J.New((Val)Sculpt_13);
rock_876 = 6969996d;
Val legs_877 = J.M(J.A((-1d), 1d), N.map, ref S[984], J.F1((_210, e_883) => { Val h_884 = grp_19(g_873, J.A((J.N(e_883) * 1d), 2.4d, 0d));
Val q_885 = J.New((Val)Sculpt_13);
_ = J.M(q_885, N.add, ref S[985], egg_8(0.58d, 0.6d, 0.58d, Val.Null, 20d, 2.7d), rock_876, J.A(0d, (-0.35d), 0d));
_ = J.M(q_885, N.add, ref S[986], egg_8(0.66d, 0.75d, 0.68d, J.F1((_211, v_887) => { _ = J.Set(v_887, N.x, ref S[989], (J.Xn(v_887, ref S[987]) * (1d - (J.Yn(v_887, ref S[988]) * 0.25d))));
_ = J.Set(v_887, N.z, ref S[992], (J.Zn(v_887, ref S[990]) * (1d - (J.Yn(v_887, ref S[991]) * 0.25d))));
return default(Val);
}), 22d, 3d), 5917818d, J.A(0d, (-1.45d), 0.05d));
_ = J.M(q_885, N.add, ref S[993], egg_8(0.74d, 0.28d, 0.92d, Val.Null, 22d, 3d), 8022684d, J.A(0d, (-2.12d), 0.16d));
_ = J.M(q_885, N.mesh, ref S[994], skin_7(default(Val)), h_884);
Val c_886 = J.New((Val)Sculpt_13);
_ = J.M(c_886, N.add, ref S[995], shard_23(0.2d, 0.8d, 0.32d), 16777215d, J.A((J.N(e_883) * 0.35d), (-1d), 0.25d), J.A(0.2d, 0d, (J.N(e_883) * (-0.9d))));
_ = J.M(c_886, N.add, ref S[996], shard_23(0.15d, 0.6d, 0.32d), 14737663d, J.A((J.N(e_883) * 0.4d), (-1.35d), 0d), J.A((-0.2d), 0d, (J.N(e_883) * (-1.1d))));
_ = J.M(c_886, N.mesh, ref S[997], mat_874, h_884);
return h_884;
}));
Val body_878 = J.New((Val)Sculpt_13);
w_879 = J.A(16777215d, 15132415d, 16182015d);
{ double k_888 = 0d;
for (; (k_888 < 16d); k_888++) { { double y_889 = (1d - ((2d * (k_888 + 0.5d)) / 16d));
double a_890 = (k_888 * 2.4d);
double h_891 = Math.Sqrt((1d - (y_889 * y_889)));
Val o_892 = (Val)new Three.Object3D();
_ = J.M(J.Get(o_892, N.position, ref S[998]), N.set, ref S[999], ((Lib.Cos(a_890) * h_891) * 0.5d), (y_889 * 0.6d), ((Lib.Sin(a_890) * h_891) * 0.5d));
_ = J.M(J.Get(o_892, N.quaternion, ref S[1000]), N.setFromUnitVectors, ref S[1001], V_3((Val)(0d), (Val)(1d), (Val)(0d)), J.M(V_3((Val)((Lib.Cos(a_890) * h_891)), (Val)((y_889 * 1.25d)), (Val)((Lib.Sin(a_890) * h_891))), N.normalize, ref S[1002]));
_ = J.M(o_892, N.updateMatrix, ref S[1003]);
_ = J.M(body_878, N.put, ref S[1004], shard_23(0.62d, (1.5d + ((k_888 % 3d) * 0.32d)), 0.32d), J.At(w_879, (k_888 % 3d)), J.Get(o_892, N.matrix, ref S[1005]));
} } }
Val bm_880 = J.M(body_878, N.mesh, ref S[1006], mat_874, g_873, J.A(0d, 4.35d, 0d));
_ = J.M(s_875, N.add, ref S[1007], egg_8(1.05d, 0.5d, 0.85d, Val.Null, 24d, 3d), rock_876, J.A(0d, 2.65d, 0d));
_ = J.M(s_875, N.pair, ref S[1008], J.F1((_212, e_893) => J.M(s_875, N.add, ref S[1009], egg_8(0.7d, 0.55d, 0.65d, Val.Null, 22d, 2.8d), rock_876, J.A((J.N(e_893) * 1.95d), 5.45d, 0d), J.A(0d, 0d, (J.N(e_893) * (-0.3d))))));
_ = J.M(s_875, N.add, ref S[1010], egg_8(0.82d, 0.75d, 0.75d, J.F1((_213, v_894) => { _ = J.Set(v_894, N.x, ref S[1013], (J.Xn(v_894, ref S[1011]) * (1d + (J.Yn(v_894, ref S[1012]) * 0.16d))));
return default(Val);
}), 26d, 3d), rock_876, J.A(0d, 6.85d, 0.1d));
_ = J.M(s_875, N.add, ref S[1014], egg_8(0.9d, 0.2d, 0.55d, Val.Null, 22d, 3d), 5917818d, J.A(0d, 7.28d, 0.42d), J.A(0.2d, 0d, 0d));
_ = J.M(s_875, N.add, ref S[1015], egg_8(0.62d, 0.22d, 0.5d, Val.Null, 22d, 3d), 8022684d, J.A(0d, 6.3d, 0.42d));
_ = J.M(s_875, N.mesh, ref S[1016], skin_7(default(Val)), g_873);
cr_881 = J.New((Val)Sculpt_13);
{ double k_895 = (-2d);
for (; (k_895 <= 2d); k_895++) { { _ = J.M(cr_881, N.add, ref S[1017], shard_23(0.24d, (1.35d - (Math.Abs(k_895) * 0.3d)), 0.32d), J.At(w_879, ((k_895 + 2d) % 3d)), J.A((k_895 * 0.33d), 7.35d, (-0.05d)), J.A((-0.15d), 0d, ((-k_895) * 0.2d)));
} } }
_ = J.M(cr_881, N.pair, ref S[1018], J.F1((_214, e_896) => { { double k_897 = 0d;
for (; (k_897 < 3d); k_897++) { { _ = J.M(cr_881, N.add, ref S[1019], shard_23(0.24d, (1.1d - (k_897 * 0.2d)), 0.32d), J.At(w_879, k_897), J.A((J.N(e_896) * (1.75d + (k_897 * 0.28d))), (5.75d - (k_897 * 0.12d)), ((-0.1d) + (k_897 * 0.1d))), J.A(0d, 0d, (J.N(e_896) * ((-0.25d) - (k_897 * 0.32d)))));
} } }
return default(Val);
}));
_ = J.M(cr_881, N.mesh, ref S[1020], mat_874, g_873);
Val arms_882 = J.M(J.A((-1d), 1d), N.map, ref S[1021], J.F1((_215, e_898) => { Val h_899 = grp_19(g_873, J.A((J.N(e_898) * 2.1d), 5.2d, 0d));
Val q_900 = J.New((Val)Sculpt_13);
_ = J.M(q_900, N.add, ref S[1022], tube_10(J.A(J.A(0d, 0d, 0d), J.A((J.N(e_898) * 0.15d), (-0.9d), 0d)), J.A(0.36d, 0.32d), 10d, 0d, default(Val)), 5917818d);
_ = J.M(q_900, N.add, ref S[1023], egg_8(0.55d, 0.8d, 0.55d, Val.Null, 22d, 2.8d), rock_876, J.A((J.N(e_898) * 0.16d), (-1.55d), 0.05d));
_ = J.M(q_900, N.add, ref S[1024], egg_8(0.6d, 0.45d, 0.6d, Val.Null, 22d, 3d), 8022684d, J.A((J.N(e_898) * 0.16d), (-2.4d), 0.15d));
_ = J.M(q_900, N.mesh, ref S[1025], skin_7(default(Val)), h_899);
Val c_901 = J.New((Val)Sculpt_13);
{ double k_902 = 0d;
for (; (k_902 < 3d); k_902++) { { _ = J.M(c_901, N.add, ref S[1026], shard_23(0.17d, 0.85d, 0.32d), J.At(w_879, k_902), J.A(((J.N(e_898) * 0.16d) + ((k_902 - 1d) * 0.34d)), (-2.6d), 0.3d), J.A(2.5d, 0d, 0d));
} } }
_ = J.M(c_901, N.add, ref S[1027], shard_23(0.22d, 0.9d, 0.32d), J.At(w_879, 0d), J.A((J.N(e_898) * 0.55d), (-1.5d), 0d), J.A(0d, 0d, (J.N(e_898) * (-0.9d))));
_ = J.M(c_901, N.mesh, ref S[1028], mat_874, h_899);
return h_899;
}));
return J.O(L21, legs_877, arms_882, bm_880);
}), J.F2((self216, b_903, bellyM_904) => { Val s_905 = default(Val);
Val S_906 = default(Val);
double W_907 = default(double);
s_905 = J.New((Val)Sculpt_13);
S_906 = mix_14(5136934d, 10137674d);
W_907 = 12630106d;
Val R_908 = rnd_6((Val)(6d));
_ = J.M(s_905, N.add, ref S[1029], egg_8(1.9d, 1.3d, 1.7d, J.F2((_217, v_913, u_914) => { if ((J.Yn(u_914, ref S[1031]) < 0d)) { _ = J.Set(v_913, N.y, ref S[1033], (J.Yn(v_913, ref S[1032]) * 0.8d));
}
_ = J.M(v_913, N.multiplyScalar, ref S[1034], (1d + ((0.012d * Lib.Sin((J.Xn(u_914, ref S[1035]) * 21d))) * Lib.Sin((J.Zn(u_914, ref S[1036]) * 19d)))));
return default(Val);
}), 40d, default(Val)), J.F1((_218, v_915) => J.C(S_906, ((J.Yn(v_915, ref S[1037]) * 0.4d) + 0.45d))), J.A(0d, 1.2d, 0d));
{ double k_916 = 0d;
for (; (k_916 < 34d); k_916++) { { double a_917 = (J.N(J.C(R_908)) * TAU_5);
double y_918 = (0.1d + (J.N(J.C(R_908)) * 0.75d));
double h_919 = Math.Sqrt((1d - (y_918 * y_918)));
double r_920 = (0.07d + (J.N(J.C(R_908)) * 0.13d));
if (((Lib.Cos(a_917) * h_919) > 0.62d)) { continue;
}
_ = J.M(s_905, N.add, ref S[1038], egg_8(r_920, r_920, r_920, Val.Null, 10d, default(Val)), (J.T((k_916 % 3d)) ? W_907 : 6979120d), J.A(((Lib.Sin(a_917) * h_919) * 1.86d), (1.2d + (y_918 * 1.27d)), ((Lib.Cos(a_917) * h_919) * 1.66d)));
} } }
_ = J.M(s_905, N.add, ref S[1039], tube_10(J.A(J.A((-1.55d), 1.42d, 0.95d), J.A((-0.8d), 1.2d, 1.56d), J.A(0d, 1.26d, 1.72d), J.A(0.8d, 1.2d, 1.56d), J.A(1.55d, 1.42d, 0.95d)), J.A(0.03d, 0.075d, 0.07d, 0.075d, 0.03d), 8d, 30d, default(Val)), 3818520d);
_ = J.M(s_905, N.pair, ref S[1040], J.F1((_219, e_921) => { _ = J.M(s_905, N.add, ref S[1041], egg_8(0.5d, 0.5d, 0.48d, default(Val), default(Val), default(Val)), J.F1((_220, v_922) => J.C(S_906, (J.Yn(v_922, ref S[1042]) + 0.6d))), J.A((J.N(e_921) * 0.78d), 2.22d, 0.9d));
_ = J.M(s_905, N.add, ref S[1043], egg_8(0.06d, 0.045d, 0.04d, Val.Null, 8d, default(Val)), 2764816d, J.A((J.N(e_921) * 0.17d), 1.72d, 1.62d));
_ = J.M(s_905, N.add, ref S[1044], egg_8(0.72d, 0.62d, 0.95d, default(Val), default(Val), default(Val)), J.M(J.C(S_906, 0.45d), N.getHex, ref S[1045]), J.A((J.N(e_921) * 1.55d), 0.62d, (-0.55d)), J.A(0d, (J.N(e_921) * 0.3d), 0d));
_ = J.M(s_905, N.add, ref S[1046], tube_10(J.A(J.A((J.N(e_921) * 1.2d), 1d, 0.9d), J.A((J.N(e_921) * 1.62d), 0.7d, 1.15d), J.A((J.N(e_921) * 1.55d), 0.2d, 1.35d)), J.A(0.36d, 0.32d, 0.26d), 12d, 0d, default(Val)), J.M(J.C(S_906, 0.5d), N.getHex, ref S[1047]));
{ Arr t48 = (kept30 ??= J.It(J.A(J.A(1.55d, 1.5d, 0d), J.A(1.85d, (-0.2d), 0.5d)))); for (int it48 = 0; it48 < t48.n; it48++) { Val x_923 = J.At(t48.a[it48], 0d);
Val z_924 = J.At(t48.a[it48], 1d);
Val a_925 = J.At(t48.a[it48], 2d);
{ { double k_926 = (-1d);
for (; (k_926 <= 1d); k_926++) { { _ = J.M(s_905, N.add, ref S[1048], tube_10(J.A(J.A((J.N(e_921) * J.N(x_923)), 0.14d, z_924), J.A(((J.N(e_921) * J.N(x_923)) + (Lib.Sin(((J.N(e_921) * J.N(a_925)) + (k_926 * 0.5d))) * 0.4d)), 0.12d, J.Add(z_924, (Val)((Lib.Cos((k_926 * 0.5d)) * 0.45d))))), J.A(0.14d, 0.09d), 8d, 0d, default(Val)), J.M(J.C(S_906, 0.6d), N.getHex, ref S[1049]));
_ = J.M(s_905, N.add, ref S[1050], egg_8(0.14d, 0.09d, 0.14d, Val.Null, 10d, default(Val)), W_907, J.A(((J.N(e_921) * J.N(x_923)) + (Lib.Sin(((J.N(e_921) * J.N(a_925)) + (k_926 * 0.5d))) * 0.48d)), 0.1d, J.Add(z_924, (Val)((Lib.Cos((k_926 * 0.5d)) * 0.52d)))));
} } }
} } }
return default(Val);
}));
_ = J.M(s_905, N.mesh, ref S[1051], skin_7(default(Val)), b_903);
Val be_909 = (Val)new Three.Mesh(egg_8(1.55d, 0.8d, 1.45d, default(Val), default(Val), default(Val)), bellyM_904);
_ = J.M(J.Get(be_909, N.position, ref S[1052]), N.set, ref S[1053], 0d, 0.82d, 0.22d);
_ = J.Set(J.Get(be_909, N.userData, ref S[1055]), N.crisp, ref S[1056], true);
_ = J.M(b_903, N.add, ref S[1057], be_909);
Val a_910 = J.New((Val)Sculpt_13);
double I_911 = 6974584d;
double D_912 = 4474447d;
_ = J.M(a_910, N.add, ref S[1058], egg_8(0.95d, 0.26d, 0.5d, Val.Null, 28d, 5d), I_911, J.A(0d, 2.95d, (-0.35d)));
_ = J.M(a_910, N.add, ref S[1059], egg_8(0.5d, 0.3d, 0.36d, Val.Null, 22d, 4d), D_912, J.A(0d, 2.58d, (-0.35d)));
_ = J.M(a_910, N.add, ref S[1060], egg_8(0.78d, 0.14d, 0.52d, Val.Null, 24d, 4d), D_912, J.A(0d, 2.36d, (-0.35d)));
_ = J.M(a_910, N.add, ref S[1061], tube_10(J.A(J.A(0.8d, 2.98d, (-0.35d)), J.A(1.35d, 3d, (-0.35d)), J.A(1.75d, 3.08d, (-0.35d))), J.A(0.24d, 0.16d, 0.02d), 12d, 0d, default(Val)), I_911);
_ = J.M(a_910, N.add, ref S[1062], tube_10(J.A(J.A((-1.2d), 1.9d, (-0.6d)), J.A((-0.6d), 2.42d, (-0.35d)), J.A(0d, 2.52d, (-0.3d)), J.A(0.6d, 2.42d, (-0.35d)), J.A(1.2d, 1.9d, (-0.6d))), J.A(0.09d, 0.09d, 0.09d), 8d, 24d, J.F1((_221, t_927) => (Val)((1d + (0.25d * Lib.Sin((J.N(t_927) * 90d))))))), 9075296d);
_ = J.M(a_910, N.mesh, ref S[1063], skin_7(default(Val)), b_903);
{ Arr t50 = (kept31 ??= J.It(J.A((-1d), 1d))); for (int it50 = 0; it50 < t50.n; it50++) { Val e_928 = t50.a[it50];
{ Val q_929 = glowEye_20(b_903, b_903, lidded_21(0.3d, e_928, 0.35d, 0.2d), 16765024d, J.A((J.N(e_928) * 0.86d), 2.3d, 1.26d), (J.N(e_928) * 0.35d));
_ = glowEye_20(b_903, q_929, egg_8(0.2d, 0.065d, 0.05d, Val.Null, 12d, default(Val)), 2759688d, J.A(0d, (-0.02d), 0.13d), 0d);
} } }
return default(Val);
}), J.F2((self222, g_930, nk_931) => { Val s_932 = default(Val);
Val L_933 = default(Val);
double D_934 = default(double);
Val n_936 = default(Val);
s_932 = J.New((Val)Sculpt_13);
L_933 = mix_14(7630988d, 13157594d);
D_934 = 5920366d;
double M_935 = 6982226d;
_ = J.M(s_932, N.add, ref S[1064], egg_8(1.1d, 1d, 2d, J.F2((_223, v_938, u_939) => { if ((J.Zn(u_939, ref S[1066]) > 0.2d)) { _ = J.Set(v_938, N.y, ref S[1069], (J.Yn(v_938, ref S[1067]) * (1d + ((J.Zn(u_939, ref S[1068]) - 0.2d) * 0.22d))));
_ = J.Set(v_938, N.x, ref S[1071], (J.Xn(v_938, ref S[1070]) * 1.06d));
}
if ((J.Yn(u_939, ref S[1073]) < 0d)) { _ = J.Set(v_938, N.y, ref S[1075], (J.Yn(v_938, ref S[1074]) * 0.86d));
}
return default(Val);
}), 34d, 2.3d), J.F1((_224, v_940) => J.C(L_933, ((J.Yn(v_940, ref S[1076]) * 0.5d) + 0.45d))), J.A(0d, 2.4d, 0d));
_ = J.M(s_932, N.pair, ref S[1077], J.F1((_225, e_941) => { { Arr t51 = (kept32 ??= J.It(J.A(J.A(0.75d, 0.5d), J.A((-0.95d), 0.42d)))); for (int it51 = 0; it51 < t51.n; it51++) { Val z_942 = J.At(t51.a[it51], 0d);
Val r_943 = J.At(t51.a[it51], 1d);
{ _ = J.M(s_932, N.add, ref S[1078], tube_10(J.M((Val)J.A0().AddAll(Lib.Array(16d)), N.map, ref S[1079], J.F2((_226, __944, i_945) => { double a_946 = (J.N(i_945) * 0.72d);
double q_947 = (J.N(r_943) * (1d - (J.N(i_945) / 17d)));
double y_948 = (Lib.Sin(a_946) * q_947);
Val zz_949 = J.Add(z_942, (Val)((Lib.Cos(a_946) * q_947)));
return J.A((J.N(e_941) * ((1.07d * Math.Sqrt(Lib.Max(0.05d, ((1d - Math.Pow((y_948 / 1.02d), 2d)) - (Math.Pow((J.N(zz_949) / 2.1d), 2d) * 0.75d))))) + 0.02d)), (2.45d + y_948), zz_949);
})), J.A(0.05d, 0.045d, 0.03d), 6d, 60d, default(Val)), 5130872d);
} } }
return default(Val);
}));
{ Arr t52 = (kept33 ??= J.It(J.A(J.A((-0.62d), (-1.25d)), J.A(0.62d, (-1.25d)), J.A((-0.62d), 1.15d), J.A(0.62d, 1.15d)))); for (int it52 = 0; it52 < t52.n; it52++) { Val x_950 = J.At(t52.a[it52], 0d);
Val z_951 = J.At(t52.a[it52], 1d);
{ _ = J.M(s_932, N.add, ref S[1080], tube_10(J.A(J.A(x_950, 2.3d, z_951), J.A((J.N(x_950) * 1.08d), 1.25d, J.Add(z_951, (Val)(((J.N(z_951) < 0d) ? (-0.14d) : 0.08d)))), J.A((J.N(x_950) * 1.05d), 0.3d, z_951)), J.A(0.46d, 0.22d, 0.19d), 12d, 0d, default(Val)), J.M(J.C(L_933, 0.35d), N.getHex, ref S[1081]));
_ = J.M(s_932, N.add, ref S[1082], egg_8(0.26d, 0.2d, 0.32d, J.F1((_227, v_952) => { _ = J.Set(v_952, N.y, ref S[1084], Lib.Max(J.Yn(v_952, ref S[1083]), (-0.13d)));
return default(Val);
}), 16d, default(Val)), 4078162d, J.A((J.N(x_950) * 1.05d), 0.14d, J.Add(z_951, (Val)(0.06d))));
} } }
{ double k_953 = 0d;
for (; (k_953 < 3d); k_953++) { { _ = J.M(s_932, N.add, ref S[1085], egg_8(0.36d, 0.09d, 0.42d, default(Val), default(Val), default(Val)), M_935, J.A((Lib.Sin((k_953 * 2.2d)) * 0.4d), (3.3d - ((k_953 % 2d) * 0.05d)), ((1.2d - (k_953 * 0.5d)) - ((k_953 > 2d) ? 0.3d : 0d))), J.A(0d, 0d, ((-Lib.Sin((k_953 * 2.2d))) * 0.4d)));
} } }
_ = J.M(s_932, N.add, ref S[1086], tube_10(J.A(J.A(0d, 2.75d, (-1.85d)), J.A(0d, 2.85d, (-2.25d)), J.A(0d, 2.5d, (-2.45d))), J.A(0.22d, 0.2d, 0.04d), 10d, 0d, default(Val)), J.M(J.C(L_933, 0.7d), N.getHex, ref S[1087]));
_ = J.M(s_932, N.mesh, ref S[1088], skin_7(default(Val)), g_930);
n_936 = J.New((Val)Sculpt_13);
_ = J.M(n_936, N.add, ref S[1089], tube_10(J.A(J.A(0d, (-0.4d), (-0.25d)), J.A(0d, 0.5d, 0.1d), J.A(0d, 1.3d, 0.4d)), J.A(0.72d, 0.5d, 0.42d), 18d, 0d, default(Val)), J.F1((_228, v_954) => J.C(L_933, ((J.Yn(v_954, ref S[1090]) * 0.3d) + 0.5d))));
_ = J.MN(n_936, N.shag, ref S[1091], J.L(J.A(0d, 0.1d, 0.35d), J.A(0.5d, 0.65d, 0.4d), 60d, 0.7d, 0.14d, 14210278d, 0.9d, J.F1((_229, u_955) => (Val)((J.Zn(u_955, ref S[1093]) > 0.1d)))));
_ = J.M(n_936, N.add, ref S[1094], egg_8(0.42d, 0.42d, 0.55d, default(Val), default(Val), default(Val)), J.M(J.C(L_933, 0.7d), N.getHex, ref S[1095]), J.A(0d, 1.45d, 0.6d));
_ = J.M(n_936, N.add, ref S[1096], tube_10(J.A(J.A(0d, 1.42d, 0.8d), J.A(0d, 1.26d, 1.3d), J.A(0d, 1.18d, 1.55d)), J.A(0.36d, 0.25d, 0.2d), 14d, 0d, default(Val)), J.M(J.C(L_933, 0.75d), N.getHex, ref S[1097]));
_ = J.M(n_936, N.add, ref S[1098], egg_8(0.17d, 0.12d, 0.12d, default(Val), default(Val), default(Val)), 4078162d, J.A(0d, 1.24d, 1.68d));
_ = J.M(n_936, N.pair, ref S[1099], J.F1((_230, e_956) => { _ = J.M(n_936, N.add, ref S[1100], egg_8(0.34d, 0.1d, 0.16d, default(Val), default(Val), default(Val)), J.M(J.C(L_933, 0.6d), N.getHex, ref S[1101]), J.A((J.N(e_956) * 0.62d), 1.6d, 0.35d), J.A(0d, (J.N(e_956) * 0.4d), (J.N(e_956) * 0.35d)));
_ = J.M(n_936, N.add, ref S[1102], tube_10(J.A(J.A((J.N(e_956) * 0.22d), 1.75d, 0.45d), J.A((J.N(e_956) * 0.4d), 2d, 0.45d), J.A((J.N(e_956) * 0.55d), 1.85d, 0.5d)), J.A(0.13d, 0.12d, 0.1d), 9d, 0d, default(Val)), D_934);
return default(Val);
}));
Val ring_937 = J.A();
{ double i_957 = 0d;
for (; (i_957 <= 24d); i_957++) { { double a_958 = (((-Math.PI) / 2d) + ((i_957 / 24d) * TAU_5));
_ = J.M(ring_937, N.push, ref S[1103], J.A((Lib.Cos(a_958) * 1.45d), (3d + (Lib.Sin(a_958) * 1.45d)), 0.5d));
} } }
_ = J.M(n_936, N.add, ref S[1104], tube_10(ring_937, J.A(0.15d, 0.17d, 0.14d, 0.17d, 0.15d), 10d, 90d, J.F1((_231, t_959) => (Val)((1d + (0.09d * Lib.Sin((J.N(t_959) * 150d))))))), J.F1((_232, v_960) => J.C(mix_14(5920366d, 10130612d), ((J.Yn(v_960, ref S[1105]) - 1.5d) / 3d))));
{ double k_961 = 0d;
for (; (k_961 < 9d); k_961++) { { double a_962 = (Math.PI * (0.08d + ((k_961 / 8d) * 0.84d)));
double l_963 = (0.62d + ((k_961 % 2d) * 0.4d));
_ = J.M(n_936, N.add, ref S[1106], tube_10(J.A(J.A(0d, 0d, 0d), J.A(0d, (l_963 * 0.5d), 0.05d), J.A((0.08d * ((k_961 < 4d) ? 1d : (-1d))), l_963, 0d)), J.A(0.12d, 0.08d, 0.01d), 8d, 0d, default(Val)), 11578056d, J.A((Lib.Cos(a_962) * 1.52d), (3d + (Lib.Sin(a_962) * 1.52d)), 0.5d), J.A(0d, 0d, (a_962 - (Math.PI / 2d))));
} } }
_ = J.M(n_936, N.mesh, ref S[1107], skin_7(default(Val)), nk_931);
{ Arr t53 = (kept34 ??= J.It(J.A((-1d), 1d))); for (int it53 = 0; it53 < t53.n; it53++) { Val e_964 = t53.a[it53];
{ _ = glowEye_20(nk_931, nk_931, lidded_21(0.1d, e_964, 0.3d, 0.3d), 14734591d, J.A((J.N(e_964) * 0.36d), 1.55d, 0.88d), (J.N(e_964) * 0.9d));
} } }
return default(Val);
}), J.F1((self233, b_965) => { Val s_966 = default(Val);
Val R_968 = default(Val);
double B_969 = default(double);
double D_970 = default(double);
s_966 = J.New((Val)Sculpt_13);
double I_967 = 5658726d;
R_968 = mix_14(8010278d, 12610116d);
B_969 = 14199888d;
D_970 = 3158074d;
Val along_971(Val o_977, Val prof_978, Val c_979, Val p_980, double n_981) => J.M(o_977, N.add, ref S[1108], lathe_11(prof_978, Val.Null, n_981), c_979, p_980, J.A((Math.PI / 2d), 0d, 0d));
_ = J.M(s_966, N.add, ref S[1109], egg_8(1.25d, 0.42d, 2.6d, Val.Null, 34d, 5d), I_967, J.A(0d, 1.15d, 0d));
_ = J.M(s_966, N.add, ref S[1110], egg_8(1.38d, 0.1d, 2.75d, Val.Null, 34d, 6d), D_970, J.A(0d, 1.6d, 0d));
_ = along_971(s_966, J.A(J.A(1.1d, (-1.7d)), J.A(1.18d, (-1.65d)), J.A(1.18d, 1.75d), J.A(1.05d, 1.9d)), J.F1((_235, v_982) => J.C(R_968, (0.55d + (0.25d * Lib.Sin((J.Xn(v_982, ref S[1111]) * 3d)))))), J.A(0d, 2.55d, 0.5d), 30d);
{ Arr t54 = (kept35 ??= J.It(J.A((-0.7d), 0.35d, 1.4d))); for (int it54 = 0; it54 < t54.n; it54++) { Val z_983 = t54.a[it54];
{ _ = along_971(s_966, J.A(J.A(1.16d, (-0.09d)), J.A(1.27d, (-0.05d)), J.A(1.27d, 0.05d), J.A(1.16d, 0.09d)), (Val)(B_969), J.A(0d, 2.55d, z_983), 30d);
{ double k_984 = 0d;
for (; (k_984 < 12d); k_984++) { { double a_985 = ((k_984 / 12d) * TAU_5);
_ = J.M(s_966, N.add, ref S[1112], egg_8(0.05d, 0.05d, 0.05d, Val.Null, 6d, default(Val)), 16047256d, J.A((Lib.Sin(a_985) * 1.3d), (2.55d + (Lib.Cos(a_985) * 1.3d)), z_983));
} } }
} } }
_ = along_971(s_966, J.M(J.A(J.A(0.01d, 0.34d), J.A(0.55d, 0.28d), J.A(0.95d, 0.12d), J.A(1.08d, 0d)), N.reverse, ref S[1113]), (Val)(6974586d), J.A(0d, 2.55d, 2.35d), 30d);
_ = along_971(s_966, J.A(J.A(1.05d, (-0.1d)), J.A(1.22d, 0d), J.A(1.05d, 0.1d)), (Val)(B_969), J.A(0d, 2.55d, 2.38d), 30d);
_ = J.M(s_966, N.pair, ref S[1114], J.F1((_236, e_986) => { _ = J.M(s_966, N.add, ref S[1115], tube_10(J.A(J.A((J.N(e_986) * 0.18d), 3.02d, 2.68d), J.A((J.N(e_986) * 0.52d), 3.12d, 2.6d), J.A((J.N(e_986) * 0.88d), 2.92d, 2.5d)), J.A(0.09d, 0.14d, 0.07d), 9d, 0d, default(Val)), D_970);
_ = J.M(s_966, N.add, ref S[1116], lathe_11(J.A(J.A(0.26d, (-0.04d)), J.A(0.34d, 0d), J.A(0.26d, 0.06d)), default(Val), 28d), B_969, J.A((J.N(e_986) * 0.46d), 2.68d, 2.62d), J.A((Math.PI / 2d), 0d, 0d));
_ = J.M(s_966, N.add, ref S[1117], tube_10(J.A(J.A((J.N(e_986) * 1d), 3.35d, 1.9d), J.A((J.N(e_986) * 1.05d), 3.4d, 0d), J.A((J.N(e_986) * 1.05d), 3.4d, (-1.1d))), J.A(0.05d, 0.05d), 7d, 0d, default(Val)), B_969);
return default(Val);
}));
{ double k_987 = (-3d);
for (; (k_987 <= 3d); k_987++) { { _ = J.M(s_966, N.add, ref S[1118], egg_8(0.1d, 0.17d, 0.07d, Val.Null, 10d, 3d), 15787204d, J.A((k_987 * 0.2d), (2.02d + ((k_987 * k_987) * 0.018d)), (2.62d - ((k_987 * k_987) * 0.012d))));
} } }
_ = J.M(s_966, N.add, ref S[1119], tube_10(J.A(J.A((-0.8d), 2.28d, 2.52d), J.A(0d, 2.18d, 2.72d), J.A(0.8d, 2.28d, 2.52d)), J.A(0.06d, 0.09d, 0.06d), 8d, 0d, default(Val)), D_970);
_ = J.M(s_966, N.add, ref S[1120], tube_10(J.A(J.A((-0.75d), 1.92d, 2.5d), J.A(0d, 1.82d, 2.68d), J.A(0.75d, 1.92d, 2.5d)), J.A(0.06d, 0.08d, 0.06d), 8d, 0d, default(Val)), D_970);
_ = J.M(s_966, N.add, ref S[1121], egg_8(1.2d, 1.25d, 0.85d, Val.Null, 32d, 5d), 6959654d, J.A(0d, 2.75d, (-1.85d)));
_ = J.M(s_966, N.add, ref S[1122], egg_8(1.4d, 0.16d, 1.1d, J.F1((_237, v_988) => { _ = J.Set(v_988, N.y, ref S[1126], (J.Yn(v_988, ref S[1123]) - ((J.Xn(v_988, ref S[1124]) * J.Xn(v_988, ref S[1125])) * 0.09d)));
return default(Val);
}), 30d, 4d), D_970, J.A(0d, 4.1d, (-1.85d)));
_ = J.M(s_966, N.pair, ref S[1127], J.F1((_238, e_989) => { _ = J.M(s_966, N.add, ref S[1128], egg_8(0.06d, 0.4d, 0.42d, Val.Null, 18d, 4d), 16762992d, J.A((J.N(e_989) * 1.19d), 3.15d, (-1.85d)));
_ = J.M(s_966, N.add, ref S[1129], egg_8(0.05d, 0.46d, 0.05d, Val.Null, 8d, default(Val)), D_970, J.A((J.N(e_989) * 1.24d), 3.15d, (-1.85d)));
return default(Val);
}));
_ = J.M(s_966, N.add, ref S[1130], lathe_11(J.A(J.A(0.4d, 0d), J.A(0.44d, 0.35d), J.A(0.3d, 0.62d), J.A(0.01d, 0.7d)), default(Val), 28d), B_969, J.A(0d, 3.6d, 0.35d));
{ double k_990 = (-4d);
for (; (k_990 <= 4d); k_990++) { { _ = J.M(s_966, N.add, ref S[1131], tube_10(J.A(J.A((k_990 * 0.1d), 1.5d, 2.6d), J.A((k_990 * 0.22d), 0.9d, 3.15d), J.A((k_990 * 0.31d), 0.32d, (3.5d - (Math.Abs(k_990) * 0.13d)))), J.A(0.08d, 0.07d, 0.07d), 7d, 0d, default(Val)), B_969);
} } }
_ = J.M(s_966, N.add, ref S[1132], tube_10(J.A(J.A((-1.3d), 0.34d, 2.98d), J.A(0d, 0.32d, 3.52d), J.A(1.3d, 0.34d, 2.98d)), J.A(0.09d, 0.1d, 0.09d), 8d, 0d, default(Val)), B_969);
_ = J.M(s_966, N.mesh, ref S[1133], skin_7(default(Val)), b_965);
Val c_972 = J.New((Val)Sculpt_13);
_ = J.M(c_972, N.add, ref S[1134], lathe_11(J.A(J.A(0.55d, 0d), J.A(0.4d, 0.2d), J.A(0.33d, 1d), J.A(0.62d, 1.5d), J.A(0.68d, 1.7d), J.A(0.6d, 1.72d), J.A(0.4d, 1.3d)), default(Val), 28d), D_970);
_ = J.M(c_972, N.add, ref S[1135], lathe_11(J.A(J.A(0.62d, 1.48d), J.A(0.72d, 1.56d), J.A(0.7d, 1.66d)), default(Val), 28d), B_969);
Val chim_973 = J.M(c_972, N.mesh, ref S[1136], skin_7(default(Val)), b_965, J.A(0d, 3.55d, 1.6d));
Val wheels_974 = J.A();
Val wg_975 = J.C(J.F0((_239) => { Val w_991 = J.New((Val)Sculpt_13);
_ = J.M(w_991, N.add, ref S[1137], lathe_11(J.A(J.A(0.55d, (-0.12d)), J.A(0.72d, (-0.12d)), J.A(0.78d, (-0.05d)), J.A(0.72d, 0.12d), J.A(0.55d, 0.12d)), Val.Null, 26d), 3158074d, J.A(0d, 0d, 0d), J.A(0d, 0d, (Math.PI / 2d)));
{ double k_992 = 0d;
for (; (k_992 < 8d); k_992++) { { _ = J.M(w_991, N.add, ref S[1138], tube_10(J.A(J.A(0d, 0.1d, 0d), J.A(0d, 0.6d, 0d)), J.A(0.06d, 0.045d), 6d, 0d, default(Val)), 11029044d, J.A(0d, 0d, 0d), J.A(((k_992 / 8d) * TAU_5), 0d, 0d));
} } }
_ = J.M(w_991, N.add, ref S[1139], egg_8(0.18d, 0.16d, 0.16d, default(Val), default(Val), default(Val)), B_969, J.A(0d, 0d, 0d));
_ = J.M(w_991, N.add, ref S[1140], egg_8(0.1d, 0.24d, 0.16d, default(Val), default(Val), default(Val)), 11029044d, J.A(0d, 0.42d, 0d));
return J.M(w_991, N.geo, ref S[1141]);
}));
Val wm_976 = skin_7(default(Val));
{ Arr t55 = (kept36 ??= J.It(J.A((-1.7d), 0d, 1.7d))); for (int it55 = 0; it55 < t55.n; it55++) { Val z_993 = t55.a[it55];
{ { Arr t56 = (kept37 ??= J.It(J.A((-1d), 1d))); for (int it56 = 0; it56 < t56.n; it56++) { Val e_994 = t56.a[it56];
{ Val w_995 = (Val)new Three.Mesh(wg_975, wm_976);
_ = J.M(J.Get(w_995, N.position, ref S[1142]), N.set, ref S[1143], (J.N(e_994) * 1.3d), 0.72d, z_993);
_ = J.Set(w_995, N.castShadow, ref S[1144], true);
_ = J.Set(J.Get(w_995, N.userData, ref S[1146]), N.crisp, ref S[1147], true);
_ = J.M(b_965, N.add, ref S[1148], w_995);
_ = J.M(wheels_974, N.push, ref S[1149], w_995);
} } }
} } }
return J.O(L22, chim_973, wheels_974, J.M(J.A((-1d), 1d), N.map, ref S[1150], J.F1((_240, e_996) => glowEye_20(b_965, b_965, lidded_21(0.25d, e_996, 0.3d, 0.4d), 16765562d, J.A((J.N(e_996) * 0.46d), 2.68d, 2.66d), 0d))));
}));
return default(Val);
}
public static Val Sculpt_13_ctor(Val self) { _ = J.Set(self, N.raw, ref S[0], Lib.Quick_body());
return default(Val);
}
public static Val Sculpt_13_add(Val self, Val g_101, Val color_102, Val p2_2, Val p2_3, Val p2_4) { Val p_103 = J.Def(p2_2) ? p2_2 : J.A(0d, 0d, 0d);
Val r_104 = J.Def(p2_3) ? p2_3 : J.A(0d, 0d, 0d);
Val s_105 = J.Def(p2_4) ? p2_4 : (Val)(1d);
Val m_106 = J.M((Val)new Three.Matrix4(), N.compose, ref S[1], J.CSN(V_3_v, default(Val), J.A0().AddAll(p_103)), J.M((Val)new Three.Quaternion(), N.setFromEuler, ref S[2], (Val)new Three.Euler(J.A0().AddAll(r_104))), (J.T(Lib.Array_isArray(s_105)) ? J.CSN(V_3_v, default(Val), J.A0().AddAll(s_105)) : V_3(s_105, s_105, s_105)));
return J.M(self, N.put, ref S[3], g_101, color_102, m_106);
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
return Lib.Quick_shag(self, c_111, r_112, n_113, len_114, w_115, color_116, droop_117, keep_118, seed_119);
}
public static Val Sculpt_13_geo(Val self) { return Lib.Quick_geo(self);
}
public static Val Sculpt_13_mesh(Val self, Val mat_120, Val par_121, Val p7_2) { Val p_122 = J.Def(p7_2) ? p7_2 : J.A(0d, 0d, 0d);
Val m_123 = (Val)new Three.Mesh(J.M(self, N.geo, ref S[4]), (J.T(out Val t1, mat_120) ? t1 : skin_7(default(Val))));
_ = J.MN(J.Get(m_123, N.position, ref S[5]), N.set, ref S[6], J.A0().AddAll(p_122));
_ = J.Set(m_123, N.castShadow, ref S[7], true);
_ = J.Set(J.Get(m_123, N.userData, ref S[9]), N.crisp, ref S[10], true);
if (J.NN(out Val t3, par_121)) { _ = J.M(t3, N.add, ref S[11], m_123); }
return m_123;
}
public static Val V_3(Val x_25, Val y_26, Val z_27) => (Val)new Three.Vector3(x_25, y_26, z_27);
public static Val C_4(Val c_28) => (Val)new Three.Color(c_28);
public static Val rnd_6(Val seed_29) { double s_30 = default(double);
s_30 = ((J.N(seed_29) * 7919d) + 13d);
return J.F0((_244) => (Val)(((s_30 = ((s_30 * 16807d) % 2147483647d)) / 2147483647d)));
}
public static Val skin_7(Val p245_0) { Val t58 = J.Def(p245_0) ? p245_0 : (Val)J.O0();
Val t59 = J.Get(t58, N.tex, ref S[1151]);
if (!J.Def(t59)) t59 = (Val)(0d);
Val tex_31 = t59;
Val t60 = J.Get(t58, N.grain, ref S[1152]);
if (!J.Def(t60)) t60 = (Val)(1d);
Val grain_32 = t60;
Val o_33 = J.Without(t58, N.tex, N.grain);
return M_shaders.patchHide_25((Val)new Three.MeshLambertMaterial((Val)J.O0().Put(N.vertexColors, true).Spread(o_33)), tex_31, grain_32); }
public static Val egg_8(double rx_34, double ry_35, double rz_36, Val f_37, Val p246_4, Val p246_5) { Val n_38 = J.Def(p246_4) ? p246_4 : (Val)(26d);
Val sq_39 = J.Def(p246_5) ? p246_5 : (Val)(2d);
Val g_40 = (Val)new Three.SphereGeometry(1d, n_38, Lib.Round((J.N(n_38) * 0.7d)));
Val p_41 = J.Get(J.Get(g_40, N.attributes, ref S[1153]), N.position, ref S[1154]);
Val v_42 = V_3(default(Val), default(Val), default(Val));
Val u_43 = V_3(default(Val), default(Val), default(Val));
_ = Lib.Quick_egg(p_41, rx_34, ry_35, rz_36, f_37, sq_39);
_ = J.M(g_40, N.computeVertexNormals, ref S[1155]);
_ = seam_9(g_40, n_38);
return g_40;
}
public static Val seam_9(Val g_44, Val n_45) { Val N_46 = J.Get(J.Get(g_44, N.attributes, ref S[1156]), N.normal, ref S[1157]);
Val a_47 = V_3(default(Val), default(Val), default(Val));
Val b_48 = V_3(default(Val), default(Val), default(Val));
{ Val i_49 = (Val)(0d);
for (; J.Lt(J.Add(i_49, n_45), J.Get(N_46, N.count, ref S[1159])); _ = (i_49 = J.Add(i_49, J.Add(n_45, (Val)(1d))))) { { _ = J.M(J.M(J.M(a_47, N.fromBufferAttribute, ref S[1160], N_46, i_49), N.add, ref S[1161], J.M(b_48, N.fromBufferAttribute, ref S[1162], N_46, J.Add(i_49, n_45))), N.normalize, ref S[1163]);
_ = J.M(N_46, N.setXYZ, ref S[1164], i_49, J.X(a_47, ref S[1165]), J.Y(a_47, ref S[1166]), J.Z(a_47, ref S[1167]));
_ = J.M(N_46, N.setXYZ, ref S[1168], J.Add(i_49, n_45), J.X(a_47, ref S[1169]), J.Y(a_47, ref S[1170]), J.Z(a_47, ref S[1171]));
} } }
return default(Val);
}
public static Val tube_10(Val pts_50, Val rads_51, double sides_52, double steps_53, Val ring_54) { Val cv_55 = (Val)new Three.CatmullRomCurve3(J.M(pts_50, N.map, ref S[1172], J.F1((_249, q_65) => J.CSN(V_3_v, default(Val), J.A0().AddAll(q_65)))));
double n_56 = (J.T(out double t61, steps_53) ? t61 : (J.Len(pts_50) * 5d));
Val pos_57 = J.A();
Val idx_58 = J.A();
Val T_59 = V_3(default(Val), default(Val), default(Val));
Val N_60 = V_3((Val)(1d), (Val)(0d), (Val)(0d));
Val B_61 = V_3(default(Val), default(Val), default(Val));
Val c_62 = V_3(default(Val), default(Val), default(Val));
double W_63 = (sides_52 + 1d);
_ = Lib.Quick_tube(cv_55, n_56, sides_52, rads_51, ring_54, pos_57, idx_58);
Val g_64 = (Val)new Three.BufferGeometry();
_ = J.M(g_64, N.setAttribute, ref S[1173], "position", (Val)new Three.Float32BufferAttribute(pos_57, 3d));
_ = J.M(g_64, N.setIndex, ref S[1174], idx_58);
_ = J.M(g_64, N.computeVertexNormals, ref S[1175]);
_ = seam_9(g_64, (Val)(sides_52));
return g_64;
}
public static Val lathe_11(Val prof_66, Val f_67, double n_68) { Val pos_69 = default(Val);
Val v_71 = default(Val);
pos_69 = J.A();
Val idx_70 = J.A();
v_71 = V_3(default(Val), default(Val), default(Val));
_ = J.M(prof_66, N.forEach, ref S[1176], J.F2((_251, p251_0, j_75) => { Val r_73 = J.At(p251_0, 0d);
Val y_74 = J.At(p251_0, 1d);
{ double i_76 = 0d;
for (; (i_76 <= n_68); i_76++) { { double a_77 = ((i_76 / n_68) * TAU_5);
_ = J.M(v_71, N.set, ref S[1177], (Lib.Sin(a_77) * J.N(r_73)), y_74, (Lib.Cos(a_77) * J.N(r_73)));
if (J.T(f_67)) { _ = J.C(f_67, v_71, a_77, (J.N(j_75) / (J.Len(prof_66) - 1d)));
}
_ = J.M(pos_69, N.push, ref S[1178], J.X(v_71, ref S[1179]), J.Y(v_71, ref S[1180]), J.Z(v_71, ref S[1181]));
} } }
return default(Val);
}));
{ double j_78 = 0d;
for (; ((j_78 + 1d) < J.Len(prof_66)); j_78++) { { { double i_79 = 0d;
for (; (i_79 < n_68); i_79++) { { double a_80 = ((j_78 * (n_68 + 1d)) + i_79);
double b_81 = ((a_80 + n_68) + 1d);
_ = J.M(idx_70, N.push, ref S[1182], a_80, (a_80 + 1d), b_81, (a_80 + 1d), (b_81 + 1d), b_81);
} } }
} } }
Val g_72 = (Val)new Three.BufferGeometry();
_ = J.M(g_72, N.setAttribute, ref S[1183], "position", (Val)new Three.Float32BufferAttribute(pos_69, 3d));
_ = J.M(g_72, N.setIndex, ref S[1184], idx_70);
_ = J.M(g_72, N.computeVertexNormals, ref S[1185]);
_ = seam_9(g_72, (Val)(n_68));
return g_72;
}
public static Val blade_12(Val len_82, double w_83, double bend_84, double tip_85) { Val pos_86 = J.A();
Val nor_87 = J.A();
Val idx_88 = J.A();
double n_89 = 5d;
{ Arr t62 = (kept38 ??= J.It(J.A(1d, (-1d)))); for (int it62 = 0; it62 < t62.n; it62++) { Val s_91 = t62.a[it62];
{ { double i_92 = 0d;
for (; (i_92 <= n_89); i_92++) { { double t_93 = (i_92 / n_89);
double k_94 = ((w_83 * Math.Pow(Lib.Sin((Math.PI * Lib.Min(1d, (0.18d + (t_93 * (1d - (tip_85 * 0.3d))))))), 0.8d)) * ((t_93 > 0.999d) ? 0.06d : 1d));
{ Arr t63 = (kept39 ??= J.It(J.A((-1d), 0d, 1d))); for (int it63 = 0; it63 < t63.n; it63++) { Val e_95 = t63.a[it63];
{ _ = J.M(pos_86, N.push, ref S[1186], ((J.N(e_95) * k_94) * 0.5d), (t_93 * J.N(len_82)), ((((bend_84 * J.N(len_82)) * t_93) * t_93) + (J.T(e_95) ? 0d : (w_83 * 0.1d))));
_ = J.M(nor_87, N.push, ref S[1187], (J.N(e_95) * 0.35d), 0.1d, s_91);
} } }
} } }
} } }
{ double q_96 = 0d;
for (; (q_96 < 2d); q_96++) { { { double i_97 = 0d;
for (; (i_97 < n_89); i_97++) { { { double e_98 = 0d;
for (; (e_98 < 2d); e_98++) { { double a_99 = ((((q_96 * (n_89 + 1d)) * 3d) + (i_97 * 3d)) + e_98);
double b_100 = (a_99 + 3d);
if (J.T(q_96)) { _ = J.M(idx_88, N.push, ref S[1188], a_99, b_100, (a_99 + 1d), (a_99 + 1d), b_100, (b_100 + 1d));
} else { _ = J.M(idx_88, N.push, ref S[1189], a_99, (a_99 + 1d), b_100, (a_99 + 1d), (b_100 + 1d), b_100);
}
} } }
} } }
} } }
Val g_90 = (Val)new Three.BufferGeometry();
_ = J.M(g_90, N.setAttribute, ref S[1190], "position", (Val)new Three.Float32BufferAttribute(pos_86, 3d));
_ = J.M(g_90, N.setAttribute, ref S[1191], "normal", (Val)new Three.Float32BufferAttribute(nor_87, 3d));
_ = J.M(g_90, N.setIndex, ref S[1192], idx_88);
return g_90;
}
public static Val mix_14(double a_124, double b_125) { Val A_126 = default(Val);
Val B_127 = default(Val);
Val o_128 = default(Val);
A_126 = C_4((Val)(a_124));
B_127 = C_4((Val)(b_125));
o_128 = (Val)new Three.Color();
return J.F1((_254, k_129) => J.M(J.M(o_128, N.copy, ref S[1193], A_126), N.lerp, ref S[1194], B_127, Lib.Max(0d, Lib.Min(1d, J.N(k_129)))));
}
public static Val eye_17(Val s_130, double x_131, double y_132, double z_133, double r_134, double turn_135) { _ = J.M(s_130, N.add, ref S[1195], eyeBall_15, 2365986d, J.A(x_131, y_132, z_133), J.A(0d, turn_135, 0d), r_134);
_ = J.M(s_130, N.add, ref S[1196], glint_16, 16777215d, J.A((x_131 + (r_134 * 0.3d)), (y_132 + (r_134 * 0.42d)), (z_133 + (r_134 * 0.46d))), J.A(0d, turn_135, 0d), (r_134 * 0.28d));
return default(Val);
}
public static Val grp_19(Val par_256, Val p256_1) { Val p_257 = J.Def(p256_1) ? p256_1 : J.A(0d, 0d, 0d);
Val g_258 = (Val)new Three.Group();
_ = J.MN(J.Get(g_258, N.position, ref S[1197]), N.set, ref S[1198], J.A0().AddAll(p_257));
if (J.NN(out Val t64, par_256)) { _ = J.M(t64, N.add, ref S[1199], g_258); }
return g_258;
}
public static Val glowEye_20(Val g_259, Val par_260, Val geo_261, double col_262, Val p_263, double ry_264) { Val m_265 = (Val)new Three.Mesh(geo_261, (Val)new Three.MeshBasicMaterial(J.O(L23, col_262)));
_ = J.MN(J.Get(m_265, N.position, ref S[1200]), N.set, ref S[1201], J.A0().AddAll(p_263));
_ = J.Set(J.Get(m_265, N.rotation, ref S[1203]), N.y, ref S[1204], ry_264);
_ = J.Set(J.Get(m_265, N.userData, ref S[1206]), N.crisp, ref S[1207], true);
_ = J.M(par_260, N.add, ref S[1208], m_265);
return m_265;
}
public static Val lidded_21(double r_266, Val e_267, double lid_268, double slant_269) { return egg_8(r_266, (r_266 * 1.1d), (r_266 * 0.45d), J.F1((_259, v_270) => { _ = J.Set(v_270, N.y, ref S[1211], Lib.Min(J.Yn(v_270, ref S[1209]), ((r_266 * lid_268) + ((J.Xn(v_270, ref S[1210]) * J.N(e_267)) * slant_269))));
return default(Val);
}), 16d, default(Val));
}
public static Val spiral_22(Val e_271, Val R_272, Val turns_273, Val rad_274, Val out_275, Val col_276, Val s_277, Val p_278, Val r_279) { Val pts_280 = J.A();
Val rs_281 = J.A();
{ double i_283 = 0d;
for (; (i_283 <= 14d); i_283++) { { double t_284 = (i_283 / 14d);
double a_285 = (1.9d - (t_284 * J.N(turns_273)));
double k_286 = (J.N(R_272) * (1d - (t_284 * 0.5d)));
_ = J.M(pts_280, N.push, ref S[1212], J.A((((J.N(e_271) * J.N(out_275)) * t_284) * t_284), (Lib.Sin(a_285) * k_286), (Lib.Cos(a_285) * (-k_286))));
_ = J.M(rs_281, N.push, ref S[1213], (J.N(rad_274) * (1d - (t_284 * 0.85d))));
} } }
Val o_282 = J.M(J.At(pts_280, 0d), N.slice, ref S[1214]);
{ Arr t67 = J.It(pts_280); for (int it67 = 0; it67 < t67.n; it67++) { Val q_287 = t67.a[it67];
{ { double i_288 = 0d;
for (; (i_288 < 3d); i_288++) { { _ = J.SetK(q_287, i_288, (J.N(J.GetK(q_287, i_288)) - J.N(J.At(o_282, i_288))));
} } }
} } }
_ = J.M(s_277, N.add, ref S[1215], tube_10(pts_280, rs_281, 10d, 76d, J.F1((_261, t_289) => (Val)((1d + (0.06d * Lib.Sin((J.N(t_289) * 80d))))))), col_276, p_278, r_279);
return default(Val);
}
public static Val shard_23(double r_290, double h_291, double tip_292) { Val pos_293 = J.A();
Val q_294(double a_296, double y_297, double k_298) => J.A(((Lib.Sin(a_296) * r_290) * k_298), y_297, ((Lib.Cos(a_296) * r_290) * k_298));
{ double i_299 = 0d;
for (; (i_299 < 6d); i_299++) { { double a_300 = ((i_299 / 6d) * TAU_5);
double b_301 = (((i_299 + 1d) / 6d) * TAU_5);
Val A_302 = q_294(a_300, 0d, 0.72d);
Val B_303 = q_294(b_301, 0d, 0.72d);
Val D_304 = q_294(a_300, (h_291 * (1d - tip_292)), 1d);
Val E_305 = q_294(b_301, (h_291 * (1d - tip_292)), 1d);
Val T_306 = J.A((r_290 * 0.12d), h_291, 0d);
_ = J.MN(pos_293, N.push, ref S[1216], J.A0().AddAll(A_302).AddAll(B_303).AddAll(E_305).AddAll(A_302).AddAll(E_305).AddAll(D_304).AddAll(D_304).AddAll(E_305).AddAll(T_306).AddAll(B_303).AddAll(A_302).Add(0d).Add(0d).Add(0d));
} } }
Val g_295 = (Val)new Three.BufferGeometry();
_ = J.M(g_295, N.setAttribute, ref S[1217], "position", (Val)new Three.Float32BufferAttribute(pos_293, 3d));
_ = J.M(g_295, N.computeVertexNormals, ref S[1218]);
return g_295;
}
}
}
