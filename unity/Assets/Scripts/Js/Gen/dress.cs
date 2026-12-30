// Written by unity/tools/translate from src/dress.js. Do not edit: change the browser game and run the tool again.
#pragma warning disable
using System;
using Unity.IL2CPP.CompilerServices;

namespace Wisp.Js {
[Il2CppSetOption(Option.NullChecks, false), Il2CppSetOption(Option.ArrayBoundsChecks, false)]
public static class M_dress {
static readonly Site[] S = new Site[315];
static readonly Lit L0 = new Lit(N.boulders, N.cairn, N.basalt, N.crystals, N.coral, N.cactus, N.snag, N.log, N.bank);
static readonly Lit L1 = new Lit(N.cap, N.bub, N.tide, N.dune, N.prism, N.moon, N.rime, N.gliss, N.cinder, N.year, N.tind, N.sway, N.hush, N.wool, N.mum, N.weir, N.lode, N.storm, N.bloom, N.ring, N.echo, N.slip, N.span, N.roll, N.tee, N.trun, N.clock);
static readonly Lit L2 = new Lit(N.pebble, N.fern, N.tuft, N.bush, N.flower, N.shroom, N.coral, N.star, N.lump);
static readonly Lit L3 = new Lit(N.fern, N.tuft, N.bush, N.flower);
static readonly Lit L4 = new Lit(N.home, N.main, N.mist, N.gale, N.dusk, N.hush, N.cinder, N.rime, N.gliss, N.clock, N.tide, N.bub, N.dune, N.moon, N.prism, N.bloom, N.storm, N.echo, N.cap, N.tee, N.roll, N.ring, N.year, N.tind, N.weir, N.wool, N.trun, N.lode, N.slip, N.sway, N.span, N.mum);
static readonly Lit L5 = new Lit(N.tee, N.roll, N.ring, N.wool, N.trun, N.lode, N.slip, N.span, N.mum, N.echo, N.clock, N.bloom, N.weir, N.storm);
static readonly Lit L6 = new Lit(N.pos, N.nor, N.col, N.idx);
static readonly Lit L7 = new Lit(N.lv, N.kind, N.at);
static readonly Lit L8 = new Lit(N.x, N.z, N.r, N.top, N.cr);
static readonly Lit L9 = new Lit(N.rock, N.soft, N.glass);
static readonly Lit L10 = new Lit(N.vertexColors);
static readonly Lit L11 = new Lit(N.vertexColors, N.emissive);
static readonly Lit L12 = new Lit(N.x, N.z, N.r, N.top);
static readonly Lit L13 = new Lit(N.snag, N.cactus, N.coral, N.bank);
static readonly Lit L14 = new Lit(N.emissive, N.vertexColors, N.side);
public static double CELL_21;
public static Val taken_22;
public static Val W_32;
public static Val PIECES_36;
public static Val CORNERS_37;
public static Val KINDS_38;
public static Val LEAFY_39;
public static Val GREEN_40;
public static Val PET_41;
public static Val GROWS_42;
public static Val GROVES_43;
public static Val geos_44;
public static Val mats_45;
public static Val stuff_46;
static Arr kept77;
static Arr kept78;
static Arr kept79;
static Val join_30_c; public static Val join_30_v { get { if (!J.NN(join_30_c)) join_30_c = J.FN((_, v_) => join_30(v_)); return join_30_c; } }
internal static bool begun;
// As before the first start: nothing of the last one is held on to.
public static void Again() { begun = false; CELL_21 = default(double); taken_22 = default(Val); W_32 = default(Val); PIECES_36 = default(Val); CORNERS_37 = default(Val); KINDS_38 = default(Val); LEAFY_39 = default(Val); GREEN_40 = default(Val); PET_41 = default(Val); GROWS_42 = default(Val); GROVES_43 = default(Val); geos_44 = default(Val); mats_45 = default(Val); stuff_46 = default(Val); }
public static void Init() { if (begun) return; begun = true;
M_world.Init();
M_shaders.Init();
M_flora.Init();
M_soften.Init();
Main();
}
static Val Main() { Val self = default(Val);
CELL_21 = 0.5d;
taken_22 = Lib.New_Set();
W_32 = J.A(1d, 1d, 1d);
PIECES_36 = J.O(L0, J.A(J.F0((_1) => { Val slab_126(double seed_127, Val c_128, Val m_129) { Val g_130 = M_soften.softRock_19((Val)(1d), 3d, (Val)(seed_127), default(Val));
Val p_131 = J.Get(J.Get(g_130, N.attributes, ref S[0]), N.position, ref S[1]);
{ double i_132 = 0d;
for (; (i_132 < J.N(J.Get(p_131, N.count, ref S[3]))); i_132++) { { double x_133 = J.N(J.M(p_131, N.getX, ref S[4], i_132));
double y_134 = J.N(J.M(p_131, N.getY, ref S[5], i_132));
double z_135 = J.N(J.M(p_131, N.getZ, ref S[6], i_132));
double k_136 = (0.68d / Lib.Max(Lib.Max(Lib.Max(Lib.Max((Math.Abs(x_133) * 0.95d), Math.Abs(y_134)), Math.Abs(z_135)), (Math.Abs((x_133 + y_134)) * 0.72d)), (Math.Abs((z_135 - y_134)) * 0.74d)));
double t_137 = Lib.Min(1d, k_136);
_ = J.M(p_131, N.setXYZ, ref S[7], i_132, (x_133 * t_137), (y_134 * t_137), (z_135 * t_137));
} } }
_ = J.M(g_130, N.computeVertexNormals, ref S[8]);
return J.A(g_130, c_128, m_129);
}
return join_30(new Val[] { slab_126(2d, W_32, M_31(0d, 0.36d, 0d, 0.5d, 0.56d, 0.42d, 0.1d, 0.4d, 0.22d)), slab_126(4d, J.A(0.86d, 0.86d, 0.88d), M_31(0.46d, 0.2d, 0.12d, 0.34d, 0.36d, 0.32d, (-0.15d), 1.4d, (-0.3d))), slab_126(6d, J.A(1.1d, 1.08d, 1.05d), M_31((-0.42d), 0.12d, 0.28d, 0.27d, 0.24d, 0.24d, 0.2d, 2.2d, 0.1d)), slab_126(1d, J.A(0.94d, 0.94d, 0.94d), M_31(0.2d, 0.06d, 0.5d, 0.15d, 0.13d, 0.15d, 0d, 0.7d, 0d)) });
}), "rock"), J.A(J.F0((_3) => J.CSN(join_30_v, default(Val), J.A0().AddAll(J.M(J.A(J.A(0d, 0.1d, 0.44d, 0.16d), J.A(0.03d, 0.31d, 0.34d, 0.12d), J.A((-0.03d), 0.48d, 0.28d, 0.1d), J.A(0.02d, 0.63d, 0.2d, 0.09d), J.A(0d, 0.77d, 0.13d, 0.08d)), N.map, ref S[9], J.F2((_4, p4_0, i_142) => { Val x_138 = J.At(p4_0, 0d);
Val y_139 = J.At(p4_0, 1d);
Val r_140 = J.At(p4_0, 2d);
Val h_141 = J.At(p4_0, 3d);
return J.A(M_soften.softRock_19((Val)(1d), 2d, J.Add(i_142, (Val)(1d)), default(Val)), J.A((0.9d + ((J.N(i_142) % 2d) * 0.15d)), (0.9d + ((J.N(i_142) % 2d) * 0.15d)), (0.9d + ((J.N(i_142) % 2d) * 0.13d))), M_31(x_138, y_139, 0d, r_140, h_141, (J.N(r_140) * 0.86d), 0d, (J.N(i_142) * 1.3d), ((J.T((J.N(i_142) % 2d)) ? 1d : (-1d)) * 0.05d))); }))))), "rock"), J.A(J.F0((_5) => J.CSN(join_30_v, default(Val), J.A0().AddAll(J.M(J.A(J.A(0d, 0d, 1d), J.A(0.27d, 0.1d, 0.72d), J.A((-0.2d), 0.2d, 0.82d), J.A(0.1d, (-0.27d), 0.6d), J.A((-0.27d), (-0.12d), 0.44d), J.A(0.32d, (-0.18d), 0.34d), J.A(0.05d, 0.36d, 0.3d)), N.map, ref S[10], J.F2((_6, p6_0, i_146) => { Val x_143 = J.At(p6_0, 0d);
Val z_144 = J.At(p6_0, 1d);
Val h_145 = J.At(p6_0, 2d);
return J.A(flat_33((Val)new Three.CylinderGeometry(0.148d, 0.16d, h_145, 6d)), J.A((0.85d + ((J.N(i_146) % 3d) * 0.12d)), (0.85d + ((J.N(i_146) % 3d) * 0.12d)), (0.85d + ((J.N(i_146) % 3d) * 0.12d))), M_31(x_143, ((J.N(h_145) / 2d) - 0.04d), z_144, 1d, 1d, 1d, 0d, 0.3d, 0d)); }))))), "rock"), J.A(J.F0((_7) => J.CSN(join_30_v, default(Val), J.A0().AddAll(J.M(J.A(J.A(0d, 0d, 0.17d, 0.5d, 0d, 0d), J.A(0.2d, 0.06d, 0.11d, 0.34d, 0.1d, (-0.42d)), J.A((-0.18d), 0.1d, 0.1d, 0.3d, 0.25d, 0.4d), J.A(0.05d, (-0.2d), 0.09d, 0.26d, (-0.5d), (-0.1d)), J.A((-0.1d), 0.24d, 0.07d, 0.18d, 0.6d, 0.15d)), N.map, ref S[11], J.F2((_8, p8_0, i_153) => { Val x_147 = J.At(p8_0, 0d);
Val z_148 = J.At(p8_0, 1d);
Val r_149 = J.At(p8_0, 2d);
Val h_150 = J.At(p8_0, 3d);
Val rx_151 = J.At(p8_0, 4d);
Val rz_152 = J.At(p8_0, 5d);
return J.A(gem_34(6d), J.A((0.8d + (J.N(i_153) * 0.07d)), (0.8d + (J.N(i_153) * 0.07d)), (0.85d + (J.N(i_153) * 0.06d))), M_31(x_147, (J.N(h_150) * 0.62d), z_148, r_149, h_150, r_149, rx_151, i_153, rz_152)); }))).Add(J.A(M_soften.softRock_19((Val)(1d), 2d, (Val)(3d), default(Val)), J.A(0.42d, 0.4d, 0.46d), M_31(0d, 0.02d, 0d, 0.42d, 0.13d, 0.38d, default(Val), default(Val), default(Val)))))), "glass"), J.A(J.F0((_9) => J.CSN(join_30_v, default(Val), J.A0().AddAll(limbs_35(J.A(J.A(J.A(0d, 0d, 0d), J.A(0d, 0.35d, 0d), 0.1d, 0.075d), J.A(J.A(0d, 0.3d, 0d), J.A((-0.24d), 0.66d, 0.05d), 0.07d, 0.05d), J.A(J.A(0d, 0.3d, 0d), J.A(0.2d, 0.62d, 0.1d), 0.07d, 0.05d), J.A(J.A(0d, 0.32d, 0d), J.A(0.02d, 0.8d, (-0.14d)), 0.07d, 0.05d), J.A(J.A((-0.24d), 0.64d, 0.05d), J.A((-0.36d), 0.92d, 0.12d), 0.05d, 0.035d), J.A(J.A((-0.24d), 0.64d, 0.05d), J.A((-0.14d), 0.96d, 0d), 0.05d, 0.035d), J.A(J.A(0.2d, 0.6d, 0.1d), J.A(0.36d, 0.84d, 0.04d), 0.05d, 0.035d), J.A(J.A(0.2d, 0.6d, 0.1d), J.A(0.17d, 0.92d, 0.22d), 0.05d, 0.035d), J.A(J.A(0.02d, 0.78d, (-0.14d)), J.A(0.12d, 1d, (-0.24d)), 0.05d, 0.035d), J.A(J.A(0.02d, 0.78d, (-0.14d)), J.A((-0.08d), 1d, (-0.2d)), 0.05d, 0.035d)), W_32, 9d)).AddAll(J.M(J.A(J.A((-0.24d), 0.66d, 0.05d, 0.05d), J.A(0.2d, 0.62d, 0.1d, 0.05d), J.A((-0.36d), 0.92d, 0.12d, 0.05d), J.A((-0.14d), 0.96d, 0d, 0.05d), J.A(0.36d, 0.84d, 0.04d, 0.05d), J.A(0.17d, 0.92d, 0.22d, 0.05d), J.A(0.12d, 1d, (-0.24d), 0.05d), J.A((-0.08d), 1d, (-0.2d), 0.05d)), N.map, ref S[12], J.F2((_10, p10_0, i_158) => { Val x_154 = J.At(p10_0, 0d);
Val y_155 = J.At(p10_0, 1d);
Val z_156 = J.At(p10_0, 2d);
Val r_157 = J.At(p10_0, 3d);
return J.A((Val)new Three.SphereGeometry(r_157, 8d, 6d), ((J.N(i_158) < 2d) ? W_32 : J.A(1.4d, 1.35d, 1.35d)), M_31(x_154, y_155, z_156, 1d, default(Val), default(Val), default(Val), default(Val), default(Val))); }))).Add(J.A(M_soften.softRock_19((Val)(1d), 2d, (Val)(5d), default(Val)), J.A(0.55d, 0.55d, 0.6d), M_31(0d, 0d, 0d, 0.24d, 0.1d, 0.22d, default(Val), default(Val), default(Val)))))), "soft"), J.A(J.F0((_11) => { Val rib_159(double r_160, double h_161) { Val g_162 = (Val)new Three.CapsuleGeometry(r_160, h_161, 3d, 20d);
Val p_163 = J.Get(J.Get(g_162, N.attributes, ref S[13]), N.position, ref S[14]);
{ double i_164 = 0d;
for (; (i_164 < J.N(J.Get(p_163, N.count, ref S[16]))); i_164++) { { double x_165 = J.N(J.M(p_163, N.getX, ref S[17], i_164));
double z_166 = J.N(J.M(p_163, N.getZ, ref S[18], i_164));
double k_167 = (1d + (0.09d * Lib.Cos((Lib.Atan2(z_166, x_165) * 10d))));
_ = J.M(p_163, N.setX, ref S[19], i_164, (x_165 * k_167));
_ = J.M(p_163, N.setZ, ref S[20], i_164, (z_166 * k_167));
} } }
_ = J.M(g_162, N.computeVertexNormals, ref S[21]);
return g_162;
}
return J.CSN(join_30_v, default(Val), J.A0().Add(J.A(rib_159(0.115d, 0.76d), W_32, M_31(0d, 0.48d, 0d, 1d, default(Val), default(Val), default(Val), default(Val), default(Val)))).Add(J.A(rib_159(0.07d, 0.14d), W_32, M_31(0.16d, 0.42d, 0d, 1d, 1d, 1d, 0d, 0d, 1.35d))).Add(J.A(rib_159(0.072d, 0.24d), W_32, M_31(0.26d, 0.58d, 0d, 1d, default(Val), default(Val), default(Val), default(Val), default(Val)))).Add(J.A(rib_159(0.062d, 0.1d), W_32, M_31((-0.15d), 0.56d, 0d, 1d, 1d, 1d, 0d, 0d, (-1.3d)))).Add(J.A(rib_159(0.064d, 0.16d), W_32, M_31((-0.23d), 0.68d, 0d, 1d, default(Val), default(Val), default(Val), default(Val), default(Val)))).AddAll(J.M(J.A(J.A(0d, 0.98d, 0d), J.A(0.26d, 0.78d, 0d), J.A((-0.23d), 0.84d, 0d)), N.map, ref S[22], J.F1((_13, p13_0) => { Val x_168 = J.At(p13_0, 0d);
Val y_169 = J.At(p13_0, 1d);
Val z_170 = J.At(p13_0, 2d);
return J.A((Val)new Three.SphereGeometry(0.05d, 8d, 5d), J.A(3.4d, 0.9d, 2.2d), M_31(x_168, y_169, z_170, 1d, 0.7d, 1d, default(Val), default(Val), default(Val))); }))));
}), "soft"), J.A(J.F0((_14) => J.CSN(join_30_v, default(Val), J.A0().AddAll(limbs_35(J.A(J.A(J.A(0d, 0d, 0d), J.A(0.04d, 0.5d, 0.02d), 0.1d, 0.07d), J.A(J.A(0.04d, 0.48d, 0.02d), J.A((-0.02d), 0.98d, 0.06d), 0.07d, 0.025d), J.A(J.A(0.03d, 0.4d, 0.02d), J.A(0.3d, 0.68d, 0.04d), 0.045d, 0.02d), J.A(J.A(0.3d, 0.68d, 0.04d), J.A(0.36d, 0.88d, (-0.02d)), 0.02d, 0.008d), J.A(J.A(0.03d, 0.55d, 0.02d), J.A((-0.24d), 0.8d, (-0.05d)), 0.045d, 0.015d), J.A(J.A(0.2d, 0.58d, 0.03d), J.A(0.36d, 0.62d, 0.14d), 0.02d, 0.008d), J.A(J.A(0d, 0.68d, 0.04d), J.A(0.14d, 0.88d, 0.14d), 0.03d, 0.01d), J.A(J.A(0d, 0.06d, 0d), J.A(0.24d, (-0.02d), 0.12d), 0.06d, 0.02d), J.A(J.A(0d, 0.06d, 0d), J.A((-0.2d), (-0.02d), 0.16d), 0.06d, 0.02d), J.A(J.A(0d, 0.06d, 0d), J.A((-0.04d), (-0.02d), (-0.25d)), 0.06d, 0.02d)), W_32, 8d)))), "soft"), J.A(J.F0((_15) => J.CSN(join_30_v, default(Val), J.A0().Add(J.A((Val)new Three.CylinderGeometry(0.2d, 0.24d, 1.7d, 14d), W_32, M_31(0d, 0.2d, 0d, 1d, 1d, 1d, 0d, 0d, (Math.PI / 2d)))).Add(J.A((Val)new Three.CylinderGeometry(0.17d, 0.17d, 1.72d, 14d), J.A(1.9d, 1.75d, 1.5d), M_31(0d, 0.2d, 0d, 1d, 1d, 1d, 0d, 0d, (Math.PI / 2d)))).AddAll(limbs_35(J.A(J.A(J.A(0.3d, 0.32d, 0d), J.A(0.42d, 0.62d, 0.1d), 0.07d, 0.05d)), W_32, 7d)).AddAll(J.M(J.A(J.A((-0.45d), 0.4d, 0.05d, 0.13d), J.A((-0.25d), 0.43d, (-0.03d), 0.09d), J.A(0.05d, 0.42d, 0.06d, 0.07d)), N.map, ref S[23], J.F1((_16, p16_0) => { Val x_171 = J.At(p16_0, 0d);
Val y_172 = J.At(p16_0, 1d);
Val z_173 = J.At(p16_0, 2d);
Val r_174 = J.At(p16_0, 3d);
return J.A(J.C(M_flora.capGeo_35), J.A(2.2d, 1.1d, 0.7d), M_31(x_171, y_172, z_173, r_174, (J.N(r_174) * 0.8d), r_174, default(Val), default(Val), default(Val))); }))))), "soft"), J.A(J.F0((_17) => join_30(new Val[] { J.A((Val)new Three.SphereGeometry(1d, 20d, 10d, 0d, 6.2832d, 0d, 1.7d), W_32, M_31(0d, 0d, 0d, 0.9d, 0.5d, 0.62d, default(Val), default(Val), default(Val))), J.A((Val)new Three.SphereGeometry(1d, 16d, 8d, 0d, 6.2832d, 0d, 1.7d), J.A(0.96d, 0.97d, 1d), M_31(0.62d, (-0.02d), 0.3d, 0.5d, 0.3d, 0.42d, default(Val), default(Val), default(Val))), J.A(M_soften.softRock_19((Val)(1d), 2d, (Val)(2d), default(Val)), J.A(0.5d, 0.55d, 0.66d), M_31((-0.4d), 0.3d, (-0.16d), 0.3d, 0.34d, 0.26d, default(Val), default(Val), default(Val))) })), "soft"));
CORNERS_37 = J.O(L1, J.A(J.A("boulders", 4d, J.A(5918824d, 5130848d), 1.6d, 3.2d), J.A("log", 4d, J.A(6965818d, 5915712d), 1.5d, 2.4d), J.A("snag", 2d, J.A(6179924d), 3d, 4.6d)), J.A(J.A("coral", 7d, J.A(16747168d, 16754808d, 13144288d, 8048840d), 2d, 4d), J.A("boulders", 3d, J.A(8036516d, 9089192d), 1.4d, 2.8d)), J.A(J.A("boulders", 5d, J.A(9082008d, 11052186d), 1.5d, 3d), J.A("log", 3d, J.A(11575432d, 10522752d), 1.6d, 2.6d), J.A("coral", 2d, J.A(15239786d, 14187162d), 1.6d, 2.6d)), J.A(J.A("cactus", 6d, J.A(5933642d, 6986320d, 5209680d), 2.6d, 4.6d), J.A("boulders", 3d, J.A(13674616d, 13146736d), 1.5d, 3.2d), J.A("snag", 1d, J.A(13152400d), 2.6d, 3.6d)), J.A(J.A("crystals", 8d, J.A(11569392d, 8048872d, 15769824d, 11071696d), 2d, 4.6d), J.A("boulders", 2d, J.A(5917320d), 1.4d, 2.6d)), J.A(J.A("crystals", 4d, J.A(11059455d, 13154559d), 1.6d, 3.4d), J.A("boulders", 4d, J.A(9081008d, 7765148d), 1.5d, 3.4d), J.A("cairn", 2d, J.A(10133696d), 1.6d, 2.6d)), J.A(J.A("bank", 5d, J.A(15791868d, 15003384d), 1.3d, 2.6d), J.A("crystals", 3d, J.A(11066616d, 13167871d), 1.6d, 3.2d), J.A("boulders", 2d, J.A(8688812d), 1.5d, 2.8d)), J.A(J.A("bank", 5d, J.A(16054524d, 15134968d), 1.3d, 2.6d), J.A("crystals", 3d, J.A(11591924d, 13693183d), 1.6d, 3d), J.A("snag", 2d, J.A(9076344d), 2.8d, 4d)), J.A(J.A("basalt", 6d, J.A(5918296d, 6969950d), 1.8d, 4d), J.A("snag", 3d, J.A(3813428d, 4865084d), 2.8d, 4.4d), J.A("boulders", 2d, J.A(6968920d), 1.4d, 2.8d)), J.A(J.A("boulders", 4d, J.A(11052184d, 9999500d), 1.5d, 3d), J.A("log", 3d, J.A(8018496d, 6967872d), 1.6d, 2.6d), J.A("cairn", 3d, J.A(11578012d), 1.6d, 2.6d)), J.A(J.A("boulders", 6d, J.A(11838600d, 10523256d), 1.5d, 3d), J.A("cairn", 4d, J.A(11573880d), 1.6d, 2.8d)), J.A(J.A("log", 5d, J.A(6966836d, 5915696d), 1.8d, 3d), J.A("boulders", 5d, J.A(8028776d, 7239262d), 1.6d, 3.2d)), J.A(J.A("boulders", 5d, J.A(9077908d, 8025224d), 1.5d, 3d), J.A("snag", 3d, J.A(6971504d), 3d, 4.6d), J.A("cairn", 2d, J.A(10130596d), 1.6d, 2.6d)), J.A(J.A("boulders", 6d, J.A(12630184d, 11577496d), 1.4d, 2.8d), J.A("cairn", 4d, J.A(13156528d), 1.5d, 2.4d)), J.A(J.A("boulders", 6d, J.A(11575432d, 10522744d), 1.3d, 2.6d), J.A("log", 4d, J.A(8018492d), 1.5d, 2.4d)), J.A(J.A("boulders", 6d, J.A(10527900d, 9344140d), 1.4d, 2.8d), J.A("log", 4d, J.A(7230008d), 1.6d, 2.6d)), J.A(J.A("basalt", 5d, J.A(6186100d, 6975616d), 1.8d, 3.6d), J.A("boulders", 3d, J.A(8018512d), 1.4d, 2.6d)), J.A(J.A("basalt", 4d, J.A(5923960d, 6976648d), 1.6d, 3.2d), J.A("boulders", 5d, J.A(6318716d), 1.4d, 2.8d)), J.A(J.A("log", 5d, J.A(6966324d), 1.8d, 3d), J.A("boulders", 4d, J.A(9079400d, 8027744d), 1.5d, 2.8d)), J.A(J.A("cairn", 4d, J.A(10130604d), 1.6d, 2.6d), J.A("boulders", 4d, J.A(9077916d), 1.4d, 2.8d)), J.A(J.A("boulders", 5d, J.A(12635328d, 11583156d), 1.4d, 2.8d), J.A("cairn", 3d, J.A(13161160d), 1.5d, 2.5d)), J.A(J.A("boulders", 6d, J.A(12888720d, 11573894d), 1.4d, 2.6d)), J.A(J.A("boulders", 6d, J.A(10525328d, 9472642d), 1.5d, 3d)), J.A(J.A("boulders", 5d, J.A(10131084d, 8815226d), 1.4d, 2.6d)), J.A(J.A("boulders", 5d, J.A(11573880d, 10521194d), 1.4d, 2.6d)), J.A(J.A("boulders", 6d, J.A(12098180d, 10521724d), 1.5d, 3d)), J.A(J.A("log", 5d, J.A(6965808d), 1.7d, 2.8d), J.A("boulders", 4d, J.A(10129530d), 1.4d, 2.6d)));
KINDS_38 = J.O(L2, J.F0((_18) => join_30(new Val[] { J.A(M_soften.softRock_19((Val)(1d), 1d, (Val)(3d), default(Val)), W_32, M_31(0d, 0.1d, 0d, 0.34d, 0.22d, 0.28d, default(Val), default(Val), default(Val))), J.A(M_soften.softRock_19((Val)(1d), 1d, (Val)(5d), default(Val)), J.A(0.85d, 0.85d, 0.85d), M_31(0.42d, 0.05d, 0.18d, 0.17d, 0.12d, 0.15d, default(Val), default(Val), default(Val))) })), J.F0((_19) => strips_29(9d, 0.95d, 0.16d, 1.05d, 0.72d, 6d, true, 1d)), J.F0((_20) => strips_29(11d, 0.62d, 0.045d, 1.7d, 0.42d, 3d, false, 2d)), J.F0((_21) => M_flora.clump_31(90d, 0.3d)), J.F0((_22) => J.M(J.M(J.M(M_flora.flowerGeo_27(), N.clone, ref S[24]), N.scale, ref S[25], 1.35d, 1.05d, 1.35d), N.translate, ref S[26], 0d, 0.66d, 0d)), J.F0((_23) => join_30(new Val[] { J.A((Val)new Three.CylinderGeometry(0.05d, 0.08d, 0.3d, 7d), J.A(1.5d, 1.4d, 1.3d), M_31(0d, 0.13d, 0d, 1d, default(Val), default(Val), default(Val), default(Val), default(Val))), J.A(J.C(M_flora.capGeo_35, 12d), W_32, M_31(0d, 0.27d, 0d, 0.19d, 0.15d, default(Val), default(Val), default(Val), default(Val))), J.A((Val)new Three.CylinderGeometry(0.03d, 0.05d, 0.18d, 6d), J.A(1.5d, 1.4d, 1.3d), M_31(0.2d, 0.07d, 0.08d, 1d, default(Val), default(Val), default(Val), default(Val), default(Val))), J.A(J.C(M_flora.capGeo_35, 12d), W_32, M_31(0.2d, 0.15d, 0.08d, 0.11d, 0.1d, default(Val), default(Val), default(Val), default(Val))) })), J.F0((_24) => J.CSN(join_30_v, default(Val), J.A0().AddAll(J.M(J.A(0d, 1d, 2d, 3d, 4d), N.flatMap, ref S[27], J.F1((_25, i_175) => { double a_176 = (J.N(i_175) * 1.256d);
double h_177 = (0.5d + ((J.N(i_175) % 3d) * 0.18d));
return J.A(J.A((Val)new Three.CylinderGeometry(0.045d, 0.08d, h_177, 7d), W_32, M_31((Lib.Cos(a_176) * 0.13d), (h_177 * 0.45d), (Lib.Sin(a_176) * 0.13d), 1d, 1d, 1d, (Lib.Sin(a_176) * 0.45d), 0d, ((-Lib.Cos(a_176)) * 0.45d))), J.A((Val)new Three.SphereGeometry(0.075d, 8d, 6d), J.A(1.35d, 1.3d, 1.3d), M_31((Lib.Cos(a_176) * (0.13d + (h_177 * 0.22d))), (h_177 * 0.9d), (Lib.Sin(a_176) * (0.13d + (h_177 * 0.22d))), 1d, default(Val), default(Val), default(Val), default(Val), default(Val))));
}))))), J.F0((_26) => J.CSN(join_30_v, default(Val), J.A0().AddAll(J.M(J.A(0d, 1d, 2d, 3d, 4d), N.map, ref S[28], J.F1((_27, i_178) => J.A((Val)new Three.ConeGeometry(0.1d, 0.36d, 6d), W_32, M_31((Lib.Cos((J.N(i_178) * 1.2566d)) * 0.15d), 0.05d, (Lib.Sin((J.N(i_178) * 1.2566d)) * 0.15d), 1d, 1d, 0.5d, (Math.PI / 2d), (((-J.N(i_178)) * 1.2566d) + (Math.PI / 2d)), 0d))))).Add(J.A((Val)new Three.SphereGeometry(0.12d, 8d, 5d), W_32, M_31(0d, 0.05d, 0d, 1d, 0.5d, 1d, default(Val), default(Val), default(Val)))))), J.F0((_28) => J.M(J.M((Val)new Three.SphereGeometry(1d, 14d, 7d, 0d, 6.2832d, 0d, 1.7d), N.translate, ref S[29], 0d, (-0.25d), 0d), N.scale, ref S[30], 0.8d, 0.42d, 0.65d)));
_ = J.Set(KINDS_38, N.shard, ref S[31], J.F0((_29) => join_30(new Val[] { J.A(gem_34(5d), W_32, M_31(0d, 0.3d, 0d, 0.13d, 0.42d, 0.13d, 0.1d, 0d, 0.12d)), J.A(gem_34(5d), J.A(0.8d, 0.8d, 0.85d), M_31(0.17d, 0.16d, 0.05d, 0.08d, 0.26d, 0.08d, 0.1d, 1d, (-0.5d))), J.A(gem_34(5d), J.A(0.9d, 0.9d, 0.9d), M_31((-0.13d), 0.13d, 0.1d, 0.07d, 0.2d, 0.07d, 0.5d, 2d, 0.4d)) })));
LEAFY_39 = J.O(L3, 1d, 1d, 1d, 1d);
GREEN_40 = J.A(7313982d, 8562760d, 6064700d);
PET_41 = J.A(16773800d, 16752324d, 16777215d, 12165887d, 16758891d);
GROWS_42 = J.O(L4, J.A(J.A("fern", 30d, GREEN_40, 0.7d, 1.2d), J.A("bush", 16d, GREEN_40, 0.5d, 0.9d)), J.A(J.A("fern", 90d, J.A(11045428d, 12088364d, 9083450d), 0.7d, 1.3d), J.A("bush", 60d, J.A(13137706d, 12098100d, 9083450d), 0.5d, 1d), J.A("shroom", 60d, J.A(13127724d, 14195274d), 0.8d, 1.5d)), J.A(J.A("fern", 150d, J.A(5215336d, 6268536d, 4161632d), 0.8d, 1.6d), J.A("bush", 50d, J.A(5215336d, 7319690d), 0.5d, 1.1d), J.A("pebble", 60d, J.A(9081496d), 0.7d, 1.5d)), J.A(J.A("tuft", 160d, J.A(13154400d, 11057232d), 0.9d, 1.7d), J.A("flower", 120d, J.A(16777215d, 16773800d, 11063551d), 0.9d, 1.2d), J.A("pebble", 60d, J.A(10131086d), 0.7d, 1.6d)), J.A(J.A("flower", 170d, J.A(13146879d, 16752324d, 16765160d), 0.9d, 1.3d), J.A("bush", 60d, J.A(11036840d, 13140136d, 8022192d), 0.5d, 1.1d), J.A("fern", 60d, J.A(8030810d, 9075338d), 0.8d, 1.3d)), J.A(J.A("flower", 140d, J.A(16777215d, 15782128d), 0.9d, 1.2d), J.A("tuft", 100d, J.A(11581584d, 12628160d), 0.9d, 1.5d), J.A("pebble", 60d, J.A(9077908d), 0.7d, 1.6d)), J.A(J.A("shard", 60d, J.A(4866136d, 6961722d), 0.9d, 1.8d), J.A("pebble", 170d, J.A(8021094d, 9072232d, 6180436d), 0.7d, 2.2d), J.A("tuft", 40d, J.A(12081712d, 9062970d), 0.7d, 1.2d)), J.A(J.A("shard", 40d, J.A(11591928d, 14217471d), 0.8d, 1.6d), J.A("lump", 90d, J.A(15791868d, 14477556d), 0.6d, 1.7d), J.A("tuft", 90d, J.A(12101768d, 10135720d), 0.8d, 1.3d), J.A("pebble", 70d, J.A(8688812d), 0.7d, 1.7d)), J.A(J.A("shard", 40d, J.A(11591928d, 14217471d), 0.8d, 1.6d), J.A("lump", 90d, J.A(16054524d, 14477554d), 0.6d, 1.7d), J.A("tuft", 90d, J.A(11576456d, 10135728d), 0.8d, 1.3d), J.A("pebble", 60d, J.A(9082536d), 0.7d, 1.6d)), J.A(J.A("fern", 170d, J.A(8034868d, 6064688d, 9084992d), 0.8d, 1.8d), J.A("shroom", 70d, J.A(13653306d, 14721088d), 0.9d, 1.8d), J.A("bush", 40d, J.A(6983728d, 8953916d), 0.5d, 1d)), J.A(J.A("pebble", 150d, J.A(11052186d, 9082008d, 14207144d), 0.6d, 1.8d), J.A("star", 60d, J.A(15235658d, 15245402d, 14180490d), 0.8d, 1.5d), J.A("tuft", 70d, J.A(6987872d, 10137712d), 0.9d, 1.5d)), J.A(J.A("coral", 130d, J.A(16747168d, 16754808d, 13144288d, 8048840d), 0.8d, 1.9d), J.A("star", 60d, J.A(15765594d, 15233184d), 0.9d, 1.6d), J.A("pebble", 90d, J.A(14208192d, 10141888d), 0.6d, 1.4d), J.A("tuft", 70d, J.A(4892816d, 6338696d), 1d, 1.8d)), J.A(J.A("tuft", 130d, J.A(12099664d, 10132042d, 13150312d), 0.9d, 1.7d), J.A("pebble", 130d, J.A(13146720d, 11041360d), 0.6d, 1.9d), J.A("flower", 40d, J.A(16747114d, 16769162d), 0.9d, 1.2d)), J.A(J.A("pebble", 190d, J.A(9081008d, 6975120d), 0.6d, 2d), J.A("shard", 90d, J.A(10138879d, 12628223d, 11067632d), 0.8d, 1.9d), J.A("lump", 60d, J.A(10133696d, 9081012d), 0.7d, 1.8d)), J.A(J.A("shard", 90d, J.A(11571455d, 8444144d, 15771880d), 0.8d, 1.8d), J.A("tuft", 150d, J.A(9071320d, 5945544d, 12618464d), 0.9d, 1.7d), J.A("pebble", 90d, J.A(8018600d, 5917320d), 0.7d, 1.7d), J.A("flower", 60d, J.A(11071728d, 16761087d), 0.9d, 1.3d)), J.A(J.A("fern", 150d, J.A(4164148d, 5742650d, 3111482d), 1d, 2d), J.A("flower", 150d, J.A(16738954d, 16760906d, 16751320d, 16777215d), 1d, 1.6d), J.A("bush", 60d, J.A(4164148d, 6858808d), 0.6d, 1.3d)), J.A(J.A("tuft", 150d, J.A(8032384d, 9083504d), 0.9d, 1.7d), J.A("bush", 50d, J.A(4876890d, 6969984d), 0.4d, 0.9d), J.A("pebble", 100d, J.A(5923960d, 7371402d), 0.7d, 1.9d), J.A("flower", 60d, J.A(12110079d, 16777215d), 0.9d, 1.1d)), J.A(J.A("flower", 160d, J.A(16777215d, 14217471d, 15788224d), 0.9d, 1.2d), J.A("fern", 70d, J.A(8036488d, 9482388d), 0.8d, 1.4d), J.A("pebble", 80d, J.A(12635328d, 10530984d), 0.6d, 1.6d)), J.A(J.A("shroom", 170d, J.A(14183066d, 10119904d, 15245386d, 7000264d), 1d, 2.4d), J.A("fern", 130d, J.A(4880984d, 6970000d, 4157536d), 0.8d, 1.7d), J.A("pebble", 40d, J.A(5918824d), 0.7d, 1.4d)), J.A(J.A("flower", 304d, PET_41, 0.9d, 1.3d), J.A("bush", 60d, J.A(9084992d, 11575360d), 0.4d, 1.35d), J.A("pebble", 50d, J.A(11573880d), 0.6d, 1.4d)), J.A(J.A("tuft", 90d, J.A(11051120d, 9083482d), 0.9d, 1.5d), J.A("bush", 75d, J.A(9071248d, 8030800d), 0.35d, 1.05d), J.A("pebble", 120d, J.A(10131084d, 8026224d), 0.7d, 2d)), J.A(J.A("flower", 247d, J.A(13150463d, 16777215d, 10148064d), 0.9d, 1.3d), J.A("fern", 60d, J.A(4881000d, 6982240d), 0.8d, 1.3d), J.A("pebble", 70d, J.A(9472160d), 0.7d, 1.7d)), J.A(J.A("pebble", 150d, J.A(11051152d, 9341052d), 0.6d, 1.8d), J.A("shroom", 50d, J.A(13138506d, 14733488d), 0.8d, 1.5d)), J.A(J.A("pebble", 150d, J.A(11044442d, 9072720d), 0.7d, 1.8d)), J.A(J.A("fern", 110d, J.A(4889162d, 6269524d), 0.8d, 1.5d), J.A("flower", 247d, J.A(16777215d, 16769136d, 10143999d), 0.9d, 1.3d), J.A("pebble", 70d, J.A(10527900d), 0.7d, 1.6d)), J.A(J.A("flower", 361d, PET_41, 0.9d, 1.3d), J.A("tuft", 70d, J.A(12107888d, 10520752d), 0.9d, 1.4d), J.A("pebble", 50d, J.A(13156528d), 0.7d, 1.7d)), J.A(J.A("tuft", 140d, J.A(12626008d, 11049552d), 0.9d, 1.5d), J.A("pebble", 130d, J.A(12089936d, 10125424d), 0.7d, 2d), J.A("bush", 45d, J.A(10129472d, 11041344d), 0.4d, 1.2d)), J.A(J.A("tuft", 110d, J.A(8030856d, 9079402d), 0.9d, 1.5d), J.A("pebble", 130d, J.A(5922928d, 8018512d), 0.7d, 2d), J.A("flower", 114d, J.A(11057407d, 16756872d), 0.9d, 1.1d)), J.A(J.A("tuft", 130d, J.A(13148240d, 11571272d), 0.9d, 1.5d), J.A("pebble", 110d, J.A(13142618d, 11037256d), 0.7d, 1.8d), J.A("flower", 95d, J.A(16765056d, 16751226d), 0.9d, 1.1d)), J.A(J.A("fern", 220d, J.A(4160052d, 5673024d, 6986298d), 1d, 2.2d), J.A("shroom", 60d, J.A(14725216d, 13134410d), 0.9d, 2d), J.A("bush", 75d, J.A(4160052d, 5933626d), 0.5d, 1.8d)), J.A(J.A("bush", 105d, J.A(9071242d, 8030808d), 0.35d, 1.2d), J.A("tuft", 120d, J.A(11053184d, 10002536d), 0.9d, 1.5d), J.A("pebble", 110d, J.A(10525328d, 8419956d), 0.7d, 2d)), J.A(J.A("flower", 323d, J.A(16747114d, 16767088d, 16777215d), 0.9d, 1.3d), J.A("fern", 40d, J.A(8034896d, 9087064d), 0.7d, 1.2d), J.A("pebble", 60d, J.A(11575432d), 0.6d, 1.5d)));
GROVES_43 = J.O(L5, J.A(J.A(11055168d, 13150272d, 9414724d)), J.A(J.A(9083472d, 11045464d), J.A(5927512d, 6715994d)), J.A(J.A(6986376d, 9076912d, 8038544d)), J.A(J.A(9091160d, 10535008d, 15778000d)), J.A(J.A(13146684d, 12091450d, 11051080d)), J.A(J.A(8030872d, 8949928d), J.A(4872806d, 5662324d)), J.A(J.A(13670984d, 13138492d, 12099664d)), J.A(J.A(9083488d, 10521208d), J.A(5927000d, 6584928d)), J.A(J.A(9482328d, 14196816d, 11057248d)), J.A(J.A(10141864d, 12112064d, 14214352d)), J.A(J.A(9087036d, 11051068d, 7312436d)), J.A(J.A(4889148d, 6991940d, 3836480d)), J.A(J.A(6266960d, 7646292d)), J.A(Val.Null, J.A(4155996d, 4879462d)));
geos_44 = (Val)J.O0();
mats_45 = (Val)J.O0();
stuff_46 = (Val)J.O0();
return default(Val);
}
public static double key_23(Val x_48, Val z_49) => ((Lib.Round((J.N(x_48) / CELL_21)) * 100003d) + Lib.Round((J.N(z_49) / CELL_21)));
public static Val mark_24(double x0_50, double x1_51, double z0_52, Val z1_53) { { double x_54 = x0_50;
for (; (x_54 <= (x1_51 + (CELL_21 * 0.5d))); _ = (x_54 += CELL_21)) { { { double z_55 = z0_52;
for (; (z_55 <= J.N(J.Add(z1_53, (Val)((CELL_21 * 0.5d))))); _ = (z_55 += CELL_21)) { { _ = J.M(taken_22, N.add, ref S[32], key_23((Val)(x_54), (Val)(z_55)));
} } }
} } }
return default(Val);
}
public static bool near_25(double x_56, Val z_57, double r_58) { { double i_59 = (-r_58);
for (; (i_59 <= r_58); _ = (i_59 += CELL_21)) { { { double j_60 = (-r_58);
for (; (j_60 <= r_58); _ = (j_60 += CELL_21)) { { if (J.T(J.M(taken_22, N.has, ref S[33], key_23((Val)((x_56 + i_59)), J.Add(z_57, (Val)(j_60)))))) { return true;
}
} } }
} } }
return false;
}
public static Val build_26() => J.O(L6, J.A(), J.A(), J.A(), J.A());
public static Val geo_27(Val o_61) { Val g_62 = (Val)new Three.BufferGeometry();
{ Arr t1 = J.It(J.A(J.A("position", J.Get(o_61, N.pos, ref S[34])), J.A("normal", J.Get(o_61, N.nor, ref S[35])), J.A("color", J.Get(o_61, N.col, ref S[36])))); for (int it1 = 0; it1 < t1.n; it1++) { Val n_63 = J.At(t1.a[it1], 0d);
Val a_64 = J.At(t1.a[it1], 1d);
{ _ = J.M(g_62, N.setAttribute, ref S[37], n_63, (Val)new Three.Float32BufferAttribute(a_64, 3d));
} } }
_ = J.M(g_62, N.setIndex, ref S[38], J.Get(o_61, N.idx, ref S[39]));
return g_62;
}
public static double put_28(Val o_65, Val p_66, Val n_67, Val c_68) { _ = J.MN(J.Get(o_65, N.pos, ref S[40]), N.push, ref S[41], J.A0().AddAll(p_66));
_ = J.MN(J.Get(o_65, N.nor, ref S[42]), N.push, ref S[43], J.A0().AddAll(n_67));
_ = J.MN(J.Get(o_65, N.col, ref S[44]), N.push, ref S[45], J.A0().AddAll((J.T(J.Len(c_68)) ? c_68 : J.A(c_68, c_68, c_68))));
return ((J.Len(J.Get(o_65, N.pos, ref S[46])) / 3d) - 1d);
}
public static Val strips_29(double n_69, double len_70, double w_71, double rise_72, double droop_73, double seg_74, bool leafy_75, double seed_76) { Val o_77 = build_26();
{ double i_78 = 0d;
for (; (i_78 < n_69); i_78++) { { double a_79 = (((i_78 / n_69) * 6.283d) + (Lib.Sin(((i_78 * 7d) + seed_76)) * 0.4d));
double l_80 = (len_70 * (0.75d + (0.35d * Math.Abs(Lib.Sin(((i_78 * 3.3d) + seed_76))))));
double c_81 = Lib.Cos(a_79);
double s_82 = Lib.Sin(a_79);
{ double k_83 = 0d;
for (; (k_83 <= seg_74); k_83++) { { double t_84 = (k_83 / seg_74);
double r_85 = (l_80 * t_84);
double y_86 = ((rise_72 * l_80) * (t_84 - ((droop_73 * t_84) * t_84)));
double ww_87 = (w_71 * (leafy_75 ? (Lib.Sin((Math.PI * Lib.Min(0.96d, (0.12d + (t_84 * 0.88d))))) * (J.T((k_83 % 2d)) ? 1d : 0.55d)) : (1d - (t_84 * 0.92d))));
double q_88 = (0.45d + (0.65d * t_84));
double b_89 = (J.Len(J.Get(o_77, N.pos, ref S[47])) / 3d);
{ Arr t2 = (kept77 ??= J.It(J.A((-1d), 1d))); for (int it2 = 0; it2 < t2.n; it2++) { Val sd_90 = t2.a[it2];
{ _ = put_28(o_77, J.A(((c_81 * r_85) - ((s_82 * ww_87) * J.N(sd_90))), (y_86 + 0.02d), ((s_82 * r_85) + ((c_81 * ww_87) * J.N(sd_90)))), J.A((c_81 * 0.25d), 0.95d, (s_82 * 0.25d)), (Val)(q_88));
} } }
if (J.T(k_83)) { _ = J.M(J.Get(o_77, N.idx, ref S[48]), N.push, ref S[49], (b_89 - 2d), (b_89 - 1d), b_89, (b_89 - 1d), (b_89 + 1d), b_89);
}
} } }
} } }
return geo_27(o_77);
}
public static Val join_30(Val[] v37) { Val list_91 = J.Rest(v37, 0);
Val o_92 = build_26();
{ Arr t3 = J.It(list_91); for (int it3 = 0; it3 < t3.n; it3++) { Val g_93 = J.At(t3.a[it3], 0d);
Val c_94 = J.At(t3.a[it3], 1d);
Val m_95 = J.At(t3.a[it3], 2d);
{ Val k_99 = default(Val);
Val h_96 = J.M(g_93, N.clone, ref S[50]);
if (J.T(m_95)) { _ = J.M(h_96, N.applyMatrix4, ref S[51], m_95);
}
Val p_97 = J.Get(J.Get(h_96, N.attributes, ref S[52]), N.position, ref S[53]);
Val n_98 = J.Get(J.Get(h_96, N.attributes, ref S[54]), N.normal, ref S[55]);
k_99 = J.Get(J.Get(h_96, N.attributes, ref S[56]), N.color, ref S[57]);
double b_100 = (J.Len(J.Get(o_92, N.pos, ref S[58])) / 3d);
{ double i_101_o = 0d;
for (; (i_101_o < J.N(J.Get(p_97, N.count, ref S[60]))); i_101_o++) { double i_101 = i_101_o;
{ _ = put_28(o_92, J.A(J.M(p_97, N.getX, ref S[61], i_101), J.M(p_97, N.getY, ref S[62], i_101), J.M(p_97, N.getZ, ref S[63], i_101)), J.A(J.M(n_98, N.getX, ref S[64], i_101), J.M(n_98, N.getY, ref S[65], i_101), J.M(n_98, N.getZ, ref S[66], i_101)), J.M(J.A(0d, 1d, 2d), N.map, ref S[67], J.F1((_38, j_102) => (Val)((J.N(J.GetK(c_94, j_102)) * (J.T(k_99) ? J.N(J.M(k_99, N.getX, ref S[68], i_101)) : 1d))))));
} } }
{ double i_103 = 0d;
for (; (i_103 < J.N((J.T(J.Get(h_96, N.index, ref S[73])) ? J.Get(J.Get(h_96, N.index, ref S[74]), N.count, ref S[75]) : J.Get(p_97, N.count, ref S[76])))); i_103++) { { _ = J.M(J.Get(o_92, N.idx, ref S[77]), N.push, ref S[78], (b_100 + (J.T(J.Get(h_96, N.index, ref S[79])) ? J.N(J.M(J.Get(h_96, N.index, ref S[80]), N.getX, ref S[81], i_103)) : i_103)));
} } }
} } }
return geo_27(o_92);
}
public static Val M_31(Val x_104, Val y_105, Val z_106, Val sx_107, Val p39_4, Val p39_5, Val p39_6, Val p39_7, Val p39_8) { Val sy_108 = J.Def(p39_4) ? p39_4 : sx_107;
Val sz_109 = J.Def(p39_5) ? p39_5 : sx_107;
Val rx_110 = J.Def(p39_6) ? p39_6 : (Val)(0d);
Val ry_111 = J.Def(p39_7) ? p39_7 : (Val)(0d);
Val rz_112 = J.Def(p39_8) ? p39_8 : (Val)(0d);
return J.M((Val)new Three.Matrix4(), N.compose, ref S[82], (Val)new Three.Vector3(x_104, y_105, z_106), J.M((Val)new Three.Quaternion(), N.setFromEuler, ref S[83], (Val)new Three.Euler(rx_110, ry_111, rz_112)), (Val)new Three.Vector3(sx_107, sy_108, sz_109)); }
public static Val flat_33(Val g_113) { Val f_114 = (J.T(J.Get(g_113, N.index, ref S[84])) ? J.M(g_113, N.toNonIndexed, ref S[85]) : g_113);
_ = J.M(f_114, N.computeVertexNormals, ref S[86]);
return f_114;
}
public static Val gem_34(double n_115) => flat_33(join_30(new Val[] { J.A(flat_33((Val)new Three.CylinderGeometry(0.85d, 1d, 1.4d, n_115)), W_32, M_31(0d, 0d, 0d, 1d, default(Val), default(Val), default(Val), default(Val), default(Val))), J.A(flat_33((Val)new Three.ConeGeometry(0.85d, 0.7d, n_115)), J.A(1.25d, 1.25d, 1.25d), M_31(0d, 1.05d, 0d, 1d, default(Val), default(Val), default(Val), default(Val), default(Val))) }));
public static Val limbs_35(Val list_116, Val col_117, double sides_118) => J.M(list_116, N.map, ref S[87], J.F1((_43, p43_0) => { Val a_119 = J.At(p43_0, 0d);
Val b_120 = J.At(p43_0, 1d);
Val r0_121 = J.At(p43_0, 2d);
Val r1_122 = J.At(p43_0, 3d);
Val A_123 = (Val)new Three.Vector3(J.A0().AddAll(a_119));
Val d_124 = J.M((Val)new Three.Vector3(J.A0().AddAll(b_120)), N.sub, ref S[88], A_123);
double l_125 = J.N(J.M(d_124, N.length, ref S[89]));
return J.A(J.M((Val)new Three.CylinderGeometry(r1_122, r0_121, l_125, sides_118), N.translate, ref S[90], 0d, (l_125 / 2d), 0d), col_117, J.M((Val)new Three.Matrix4(), N.compose, ref S[91], A_123, J.M((Val)new Three.Quaternion(), N.setFromUnitVectors, ref S[92], (Val)new Three.Vector3(0d, 1d, 0d), J.M(d_124, N.normalize, ref S[93])), (Val)new Three.Vector3(1d, 1d, 1d)));
}));
public static Val dress_47(Val G_179, Val scene_180, double quality_181, Val w_182, Val roots_183) { Val box_185 = default(Val);
Val b2_186 = default(Val);
Val im_187 = default(Val);
Val m_189 = default(Val);
Val q_190 = default(Val);
Val e_191 = default(Val);
Val s_192 = default(Val);
Val p_193 = default(Val);
Val c_194 = default(Val);
Val ISLES_184 = J.M(M_world.ISLANDS_128, N.filter, ref S[94], J.F1((_45, i_197) => (Val)(J.Eq(M_world.worldKey_172(M_world.LEVEL_OF_132(J.Get(i_197, N.id, ref S[95]))), w_182))));
box_185 = (Val)new Three.Box3();
b2_186 = (Val)new Three.Box3();
im_187 = (Val)new Three.Matrix4();
Val spot_188(Val b_198) { double w_199 = (J.Xn(J.Get(b_198, N.max, ref S[96]), ref S[97]) - J.Xn(J.Get(b_198, N.min, ref S[98]), ref S[99]));
double d_200 = (J.Zn(J.Get(b_198, N.max, ref S[100]), ref S[101]) - J.Zn(J.Get(b_198, N.min, ref S[102]), ref S[103]));
if (!((w_199 < 44d) && (d_200 < 44d))) { return default(Val);
}
double x_201 = ((J.Xn(J.Get(b_198, N.min, ref S[104]), ref S[105]) + J.Xn(J.Get(b_198, N.max, ref S[106]), ref S[107])) / 2d);
double z_202 = ((J.Zn(J.Get(b_198, N.min, ref S[108]), ref S[109]) + J.Zn(J.Get(b_198, N.max, ref S[110]), ref S[111])) / 2d);
double y_203 = M_world.groundAt_144(x_201, z_202, (J.Yn(J.Get(b_198, N.max, ref S[112]), ref S[113]) + 3d));
if ((((y_203 == (-double.PositiveInfinity)) || (J.Yn(J.Get(b_198, N.min, ref S[116]), ref S[117]) > (y_203 + 1.4d))) || (J.Yn(J.Get(b_198, N.max, ref S[120]), ref S[121]) < (y_203 - 0.5d)))) { return default(Val);
}
_ = mark_24(J.Xn(J.Get(b_198, N.min, ref S[122]), ref S[123]), J.Xn(J.Get(b_198, N.max, ref S[124]), ref S[125]), J.Zn(J.Get(b_198, N.min, ref S[126]), ref S[127]), J.Z(J.Get(b_198, N.max, ref S[128]), ref S[129]));
return default(Val);
}
_ = J.M(scene_180, N.updateMatrixWorld, ref S[130]);
{ Arr t4 = J.It(roots_183); for (int it4 = 0; it4 < t4.n; it4++) { Val root_204 = t4.a[it4];
{ _ = J.M(root_204, N.traverse, ref S[131], J.F1((_47, o_205) => { if ((((((!J.T(J.Get(o_205, N.isMesh, ref S[132])) || J.T(J.Get(o_205, N.isSkinnedMesh, ref S[133]))) || !J.T((J.NN(out Val t5, J.Get(o_205, N.geometry, ref S[134])) ? J.Get(J.Get(t5, N.attributes, ref S[135]), N.position, ref S[136]) : default(Val)))) || J.T(J.Get(J.Get(o_205, N.userData, ref S[137]), N.top, ref S[138]))) || J.T((J.NN(out Val t6, J.Get(o_205, N.parent, ref S[139])) ? J.Get(J.Get(t6, N.userData, ref S[140]), N.isle, ref S[141]) : default(Val)))) || J.Eq((J.NN(out Val t7, J.Get(o_205, N.material, ref S[142])) ? J.Get(t7, N.blending, ref S[143]) : default(Val)), Three.AdditiveBlending))) { return default(Val);
}
if (!J.T(J.Get(J.Get(o_205, N.geometry, ref S[144]), N.boundingBox, ref S[145]))) { _ = J.M(J.Get(o_205, N.geometry, ref S[146]), N.computeBoundingBox, ref S[147]);
}
_ = J.M(box_185, N.copy, ref S[148], J.Get(J.Get(o_205, N.geometry, ref S[149]), N.boundingBox, ref S[150]));
if (J.T(J.M(box_185, N.isEmpty, ref S[151]))) { return default(Val);
}
if (J.T(J.Get(o_205, N.isInstancedMesh, ref S[152]))) { { double i_206 = 0d;
for (; (i_206 < J.N(J.Get(o_205, N.count, ref S[154]))); i_206++) { { _ = J.M(o_205, N.getMatrixAt, ref S[155], i_206, im_187);
_ = J.M(im_187, N.premultiply, ref S[156], J.Get(o_205, N.matrixWorld, ref S[157]));
_ = spot_188(J.M(J.M(b2_186, N.copy, ref S[158], box_185), N.applyMatrix4, ref S[159], im_187));
} } }
} else { _ = spot_188(J.M(J.M(b2_186, N.copy, ref S[160], box_185), N.applyMatrix4, ref S[161], J.Get(o_205, N.matrixWorld, ref S[162])));
}
return default(Val);
}));
} } }
_ = J.Set(M_world.world_169, N.taken, ref S[164], J.F2((_48, x_207, z_208) => J.M(taken_22, N.has, ref S[163], key_23(x_207, z_208))));
m_189 = (Val)new Three.Matrix4();
q_190 = (Val)new Three.Quaternion();
e_191 = (Val)new Three.Euler();
s_192 = (Val)new Three.Vector3();
p_193 = (Val)new Three.Vector3();
c_194 = (Val)new Three.Color();
Val by_195 = (Val)J.O0();
Val keepOut_196 = (J.T(out Val t8, (J.NN(out Val t9, J.Get(G_179, N.gliss, ref S[165])) ? J.Get(t9, N.clear, ref S[166]) : default(Val))) ? J.F2((_49, x_209, z_210) => J.M(J.Get(G_179, N.gliss, ref S[167]), N.clear, ref S[168], J.M(p_193, N.set, ref S[169], x_209, 0d, z_210), 0.5d)) : t8);
{ Arr t10 = J.It(ISLES_184); for (int it10 = 0; it10 < t10.n; it10++) { Val isl_211 = t10.a[it10];
{ Val pal_212 = (J.T(out Val t11, J.Get(isl_211, N.pal, ref S[170])) ? t11 : (J.T(J.GetK(GROWS_42, J.Get(isl_211, N.id, ref S[171]))) ? J.Get(isl_211, N.id, ref S[172]) : Val.Null));
Val list_213 = J.GetK(GROWS_42, pal_212);
if ((!J.T(list_213) || (J.N(J.Get(isl_211, N.R, ref S[174])) < 7d))) { continue;
}
Val S_214 = (J.T(out Val t12, J.Get(isl_211, N.S, ref S[175])) ? t12 : (Val)(1d));
Val lv_215 = M_world.LEVEL_OF_132(J.Get(isl_211, N.id, ref S[176]));
Val R_216 = M_world.rng_19(((J.N(J.Get(isl_211, N.seed, ref S[177])) * 131d) + 9d));
double area_217 = Math.Pow(((J.N(J.Get(isl_211, N.R, ref S[178])) * J.N(S_214)) / 70d), 2d);
{ Arr t13 = J.It(list_213); for (int it13 = 0; it13 < t13.n; it13++) { Val kind_218 = J.At(t13.a[it13], 0d);
Val count_219 = J.At(t13.a[it13], 1d);
Val cols_220 = J.At(t13.a[it13], 2d);
Val lo_221 = J.At(t13.a[it13], 3d);
Val hi_222 = J.At(t13.a[it13], 4d);
{ double want_223 = Lib.Round(((J.N(count_219) * J.N(J.At(J.A(0.4d, 1d, 1.5d), quality_181))) * Lib.Max(area_217, 0.04d)));
double n_224 = 0d;
{ double t_225 = 0d;
for (; ((t_225 < (want_223 * 5d)) && (n_224 < want_223)); ) { { double a_226 = (J.N(J.C(R_216)) * 6.283d);
double r_227 = ((Math.Sqrt(J.N(J.C(R_216))) * M_world.edgeR_138(isl_211, a_226)) * 0.95d);
double gx_228 = (Lib.Cos(a_226) * r_227);
double gz_229 = (Lib.Sin(a_226) * r_227);
double crowd_230 = (1d + Math.Floor(((J.N(J.C(R_216)) * J.N(J.C(R_216))) * 7d)));
{ double k_231 = 0d;
for (; (k_231 < crowd_230); k_231++) { { t_225++;
double lx_232 = (gx_228 + ((((J.N(J.C(R_216)) - 0.5d) * 3.4d) * Math.Sqrt(crowd_230)) / J.N(S_214)));
double lz_233 = (gz_229 + ((((J.N(J.C(R_216)) - 0.5d) * 3.4d) * Math.Sqrt(crowd_230)) / J.N(S_214)));
Val z0_234 = J.Add(lo_221, (Val)(((J.N(J.C(R_216)) * J.N(J.C(R_216))) * (J.N(hi_222) - J.N(lo_221)))));
double ry_235 = (J.N(J.C(R_216)) * 6.283d);
double pick_236 = Math.Floor((J.N(J.C(R_216)) * J.Len(cols_220)));
Val tone_237 = J.C(R_216);
if ((((Lib.Hypot(lx_232, lz_233) > (M_world.edgeR_138(isl_211, Lib.Atan2(lz_233, lx_232)) * 0.96d)) || J.T((J.NN(out Val t14, J.Get(isl_211, N.wet, ref S[179])) ? J.CS(t14, isl_211, lx_232, lz_233) : default(Val)))) || (J.T(J.Len(J.Get(isl_211, N.paths, ref S[180]))) && (M_world.distToPaths_159(isl_211, lx_232, lz_233) < 1.5d)))) { continue;
}
double x_238 = (J.Gn(isl_211, N.cx, ref S[181]) + (lx_232 * J.N(S_214)));
Val z_239 = J.Add(J.Get(isl_211, N.cz, ref S[182]), (Val)((lz_233 * J.N(S_214))));
double h_240 = M_world.localH_139(isl_211, lx_232, lz_233);
double slope_241 = (Lib.Max(Math.Abs((M_world.localH_139(isl_211, (lx_232 + 0.5d), lz_233) - h_240)), Math.Abs((M_world.localH_139(isl_211, lx_232, (lz_233 + 0.5d)) - h_240))) * 2d);
if (((slope_241 > 0.75d) || near_25(x_238, z_239, 0.5d))) { continue;
}
if ((J.T(J.Get(isl_211, N.lakeR, ref S[183])) && (Lib.Hypot(lx_232, lz_233) < (J.Gn(isl_211, N.lakeR, ref S[185]) + 1d)))) { continue;
}
if ((((J.Eq(pal_212, (Val)("tide")) && !J.Eq(kind_218, (Val)("star"))) && !J.Eq(kind_218, (Val)("pebble"))) && (h_240 < 1.4d))) { continue;
}
if ((((J.Eq(pal_212, (Val)("gliss")) && J.Eq(J.Get(isl_211, N.id, ref S[186]), (Val)("gliss"))) && J.T(keepOut_196)) && ((h_240 < 0.4d) || J.T(J.C(keepOut_196, x_238, z_239))))) { continue;
}
if (((J.T(J.GetK(LEAFY_39, kind_218)) && J.T(J.Get(isl_211, N.grass, ref S[187]))) && (J.N(J.Get(M_world.surface_161(isl_211, lx_232, lz_233), N.grow, ref S[189])) < 0.45d))) { continue;
}
string id_242 = ((J.S(lv_215) + "|") + J.S(kind_218));
_ = J.M(J.Get((J.NN(out Val t15, J.GetK(by_195, id_242)) ? t15 : (Val)J.SetK(by_195, id_242, J.O(L7, lv_215, kind_218, J.A()))), N.at, ref S[190]), N.push, ref S[191], J.A(x_238, (J.Gn(isl_211, N.cy, ref S[192]) + h_240), z_239, z0_234, ry_235, J.At(cols_220, pick_236), tone_237));
n_224++;
} } }
} } }
} } }
} } }
{ Arr t16 = J.It(ISLES_184); for (int it16 = 0; it16 < t16.n; it16++) { Val isl_243 = t16.a[it16];
{ Val g_244 = (J.T(out Val t17, (Val)(J.Eq(J.Get(isl_243, N.id, ref S[193]), J.Get(isl_243, N.pal, ref S[194])))) ? J.GetK(GROVES_43, J.Get(isl_243, N.pal, ref S[195])) : t17);
if (!J.T(g_244)) { continue;
}
Val S_245 = (J.T(out Val t18, J.Get(isl_243, N.S, ref S[196])) ? t18 : (Val)(1d));
Val R_246 = M_world.rng_19(((J.N(J.Get(isl_243, N.seed, ref S[197])) * 57d) + 3d));
Val sets_247 = J.A(J.A(), J.A());
{ double q4_248 = 0d;
for (; (q4_248 < 8d); q4_248++) { { double a0_249 = ((0.7854d + ((double)(J.I(q4_248) >> (J.I(1d) & 31)) * 1.5708d)) + ((J.N(J.C(R_246)) - 0.5d) * 0.6d));
double r0_250 = (0.66d + (J.N(J.C(R_246)) * 0.24d));
double n_251 = (3d + Math.Floor((J.N(J.C(R_246)) * 3d)));
{ double k_252 = 0d;
double t_253 = 0d;
for (; ((k_252 < n_251) && (t_253 < 14d)); t_253++) { { double x_261 = default(double);
Val z_262 = default(Val);
double h_263 = default(double);
double a_254 = (a0_249 + ((J.N(J.C(R_246)) - 0.5d) * 0.3d));
double r_255 = ((r0_250 * M_world.edgeR_138(isl_243, a_254)) + ((J.N(J.C(R_246)) - 0.5d) * 7d));
double lx_256 = (Lib.Cos(a_254) * r_255);
double lz_257 = (Lib.Sin(a_254) * r_255);
double z0_258 = (4.6d + (J.N(J.C(R_246)) * 2.6d));
double ry_259 = (J.N(J.C(R_246)) * 6.283d);
double w_260 = ((J.T(J.At(g_244, 0d)) && (!J.T(J.At(g_244, 1d)) || (J.N(J.C(R_246)) < 0.55d))) ? 0d : 1d);
x_261 = (J.Gn(isl_243, N.cx, ref S[198]) + (lx_256 * J.N(S_245)));
z_262 = J.Add(J.Get(isl_243, N.cz, ref S[199]), (Val)((lz_257 * J.N(S_245))));
h_263 = M_world.localH_139(isl_243, lx_256, lz_257);
if (((((((r_255 > (M_world.edgeR_138(isl_243, a_254) * 0.93d)) || near_25(x_261, z_262, 3.5d)) || (J.T(J.Len(J.Get(isl_243, N.paths, ref S[200]))) && (M_world.distToPaths_159(isl_243, lx_256, lz_257) < 3d))) || ((Math.Abs((M_world.localH_139(isl_243, (lx_256 + 1d), lz_257) - h_263)) + Math.Abs((M_world.localH_139(isl_243, lx_256, (lz_257 + 1d)) - h_263))) > 0.9d)) || J.T(J.M(M_world.colliders_154, N.some, ref S[201], J.F1((_50, c_264) => (Val)(((J.N(J.Get(c_264, N.top, ref S[204])) > (J.Gn(isl_243, N.cy, ref S[205]) + h_263)) && (Lib.Hypot((J.Xn(c_264, ref S[209]) - x_261), (J.Zn(c_264, ref S[210]) - J.N(z_262))) < (J.Gn(c_264, N.r, ref S[211]) + 3.5d)))))))) || J.T(J.M(J.Get(G_179, N.platforms, ref S[212]), N.some, ref S[213], J.F1((_51, c_265) => (Val)((Lib.Hypot((J.Xn(c_265, ref S[217]) - x_261), (J.Zn(c_265, ref S[218]) - J.N(z_262))) < (J.Gn(c_265, N.r, ref S[219]) + 4d)))))))) { continue;
}
_ = J.M(J.At(sets_247, w_260), N.push, ref S[220], J.M(J.M((Val)new Three.Matrix4(), N.compose, ref S[221], J.M(p_193, N.set, ref S[222], x_261, ((J.Gn(isl_243, N.cy, ref S[223]) + h_263) - 0.15d), z_262), J.M(q_190, N.setFromEuler, ref S[224], J.M(e_191, N.set, ref S[225], 0d, ry_259, 0d)), J.M(s_192, N.set, ref S[226], z0_258, z0_258, z0_258)), N.clone, ref S[227]));
_ = J.M(M_world.colliders_154, N.push, ref S[228], J.O(L8, x_261, z_262, 0.5d, ((J.Gn(isl_243, N.cy, ref S[229]) + h_263) + z0_258), (z0_258 * 0.27d)));
_ = mark_24((x_261 - 0.5d), (x_261 + 0.5d), (J.N(z_262) - 0.5d), J.Add(z_262, (Val)(0.5d)));
k_252++;
} } }
} } }
{ Arr t20 = (kept78 ??= J.It(J.A(0d, 1d))); for (int it20 = 0; it20 < t20.n; it20++) { Val w_266 = t20.a[it20];
{ if (J.T(J.Len(J.GetK(sets_247, w_266)))) { { Arr t21 = J.It(M_flora.plant_22(scene_180, (J.T(w_266) ? "pine" : "broad"), J.GetK(sets_247, w_266), J.GetK(g_244, w_266), R_246, quality_181, false)); for (int it21 = 0; it21 < t21.n; it21++) { Val o_267 = t21.a[it21];
{ _ = J.Set(J.Get(o_267, N.userData, ref S[232]), N.level, ref S[233], M_world.LEVEL_OF_132(J.Get(isl_243, N.id, ref S[231])));
} } }
}
} } }
} } }
if (!J.T(J.Get(stuff_46, N.rock, ref S[234]))) { _ = Lib.Object_assign(stuff_46, J.O(L9, M_shaders.patchRock_23((Val)new Three.MeshLambertMaterial(J.O(L10, true)), true, false), M_shaders.patchLit_16((Val)new Three.MeshLambertMaterial(J.O(L10, true))), M_shaders.patchLit_16((Val)new Three.MeshLambertMaterial(J.O(L11, true, 1580072d)))));
}
{ Arr t23 = J.It(ISLES_184); for (int it23 = 0; it23 < t23.n; it23++) { Val isl_268 = t23.a[it23];
{ Val list_269 = (J.T(out Val t24, (Val)(J.Eq(J.Get(isl_268, N.id, ref S[235]), J.Get(isl_268, N.pal, ref S[236])))) ? J.GetK(CORNERS_37, J.Get(isl_268, N.pal, ref S[237])) : t24);
if (!J.T(list_269)) { continue;
}
Val S_270 = (J.T(out Val t25, J.Get(isl_268, N.S, ref S[238])) ? t25 : (Val)(1d));
Val R_271 = M_world.rng_19(((J.N(J.Get(isl_268, N.seed, ref S[239])) * 71d) + 5d));
Val lots_272 = (Val)J.O0();
double n_273 = Lib.Round((J.N(J.At(J.A(12d, 20d, 26d), quality_181)) * Lib.Min(1.4d, (Math.Pow(((J.N(J.Get(isl_268, N.R, ref S[240])) * J.N(S_270)) / 70d), 2d) + 0.25d))));
Val sum_274 = (Val)(0d);
{ Arr t26 = J.It(list_269); for (int it26 = 0; it26 < t26.n; it26++) { Val l_275 = t26.a[it26];
{ _ = (sum_274 = J.Add(sum_274, J.At(l_275, 1d)));
} } }
{ double k_276 = 0d;
double t_277 = 0d;
for (; ((k_276 < n_273) && (t_277 < (n_273 * 14d))); t_277++) { { double x_292 = default(double);
Val z_293 = default(Val);
double h_294 = default(double);
double wide_295 = default(double);
double w_278 = (J.N(J.C(R_271)) * J.N(sum_274));
double i_279 = 0d;
while (((i_279 < (J.Len(list_269) - 1d)) && ((w_278 = (w_278 - J.N(J.At(J.At(list_269, i_279), 1d)))) > 0d))) { i_279++;
}
Val t27 = J.At(list_269, i_279);
Val kind_280 = J.At(t27, 0d);
Val cols_281 = J.At(t27, 2d);
Val lo_282 = J.At(t27, 3d);
Val hi_283 = J.At(t27, 4d);
Val z0_284 = J.Add(lo_282, (Val)((Math.Pow(J.N(J.C(R_271)), 1.7d) * (J.N(hi_283) - J.N(lo_282)))));
double a_285 = ((0.7854d + (Math.Floor((J.N(J.C(R_271)) * 4d)) * 1.5708d)) + ((J.N(J.C(R_271)) - 0.5d) * 1.05d));
double r_286 = (Math.Sqrt((0.2d + (J.N(J.C(R_271)) * 0.68d))) * M_world.edgeR_138(isl_268, a_285));
double lx_287 = (Lib.Cos(a_285) * r_286);
double lz_288 = (Lib.Sin(a_285) * r_286);
double ry_289 = (J.N(J.C(R_271)) * 6.283d);
Val col_290 = J.At(cols_281, Math.Floor((J.N(J.C(R_271)) * J.Len(cols_281))));
Val tone_291 = J.C(R_271);
x_292 = (J.Gn(isl_268, N.cx, ref S[241]) + (lx_287 * J.N(S_270)));
z_293 = J.Add(J.Get(isl_268, N.cz, ref S[242]), (Val)((lz_288 * J.N(S_270))));
h_294 = M_world.localH_139(isl_268, lx_287, lz_288);
wide_295 = (J.N(z0_284) * (J.Eq(kind_280, (Val)("log")) ? 0.85d : 0.5d));
if (((((((J.T((J.NN(out Val t28, J.Get(isl_268, N.wet, ref S[243])) ? J.CS(t28, isl_268, lx_287, lz_288) : default(Val))) || (J.T(J.Get(isl_268, N.lakeR, ref S[244])) && (Lib.Hypot(lx_287, lz_288) < (J.Gn(isl_268, N.lakeR, ref S[246]) + 3d)))) || near_25(x_292, z_293, (Math.Ceiling(((wide_295 + 1.4d) * 2d)) / 2d))) || (J.T(J.Len(J.Get(isl_268, N.paths, ref S[247]))) && (M_world.distToPaths_159(isl_268, lx_287, lz_288) < 3d))) || ((Math.Abs((M_world.localH_139(isl_268, (lx_287 + 1d), lz_288) - h_294)) + Math.Abs((M_world.localH_139(isl_268, lx_287, (lz_288 + 1d)) - h_294))) > 0.8d)) || (J.Eq(J.Get(isl_268, N.pal, ref S[248]), (Val)("tide")) && (h_294 < 1.6d))) || ((J.Eq(J.Get(isl_268, N.id, ref S[249]), (Val)("gliss")) && J.T(keepOut_196)) && ((h_294 < 0.4d) || J.T(J.C(keepOut_196, x_292, z_293)))))) { continue;
}
if ((J.T(J.M(M_world.colliders_154, N.some, ref S[250], J.F1((_52, c_297) => (Val)(((J.N(J.Get(c_297, N.top, ref S[253])) > ((J.Gn(isl_268, N.cy, ref S[254]) + h_294) - 1d)) && (Lib.Hypot((J.Xn(c_297, ref S[258]) - x_292), (J.Zn(c_297, ref S[259]) - J.N(z_293))) < ((J.Gn(c_297, N.r, ref S[260]) + wide_295) + 2.6d))))))) || J.T(J.M(J.Get(G_179, N.platforms, ref S[261]), N.some, ref S[262], J.F1((_53, c_298) => (Val)((Lib.Hypot((J.Xn(c_298, ref S[266]) - x_292), (J.Zn(c_298, ref S[267]) - J.N(z_293))) < ((J.Gn(c_298, N.r, ref S[268]) + wide_295) + 3d)))))))) { continue;
}
_ = J.M((J.NN(out Val t30, J.GetK(lots_272, kind_280)) ? t30 : (Val)J.SetK(lots_272, kind_280, J.A())), N.push, ref S[269], J.A(x_292, ((J.Gn(isl_268, N.cy, ref S[270]) + h_294) - (0.06d * J.N(z0_284))), z_293, z0_284, ry_289, col_290, tone_291));
k_276++;
double top_296 = ((J.Gn(isl_268, N.cy, ref S[271]) + h_294) + (J.N(z0_284) * (J.Eq(kind_280, (Val)("log")) ? 0.42d : 0.9d)));
if (J.Eq(kind_280, (Val)("log"))) { { Arr t31 = (kept79 ??= J.It(J.A((-0.55d), 0d, 0.55d))); for (int it31 = 0; it31 < t31.n; it31++) { Val e1_299 = t31.a[it31];
{ _ = J.M(M_world.colliders_154, N.push, ref S[272], J.O(L12, (x_292 + ((Lib.Cos(ry_289) * J.N(e1_299)) * J.N(z0_284))), (J.N(z_293) - ((Lib.Sin(ry_289) * J.N(e1_299)) * J.N(z0_284))), (J.N(z0_284) * 0.26d), top_296));
} } }
} else { _ = J.M(M_world.colliders_154, N.push, ref S[273], J.O(L12, x_292, z_293, (J.N(z0_284) * J.N((J.T(out Val t32, J.GetK(J.O(L13, 0.12d, 0.2d, 0.2d, 0.62d), kind_280)) ? t32 : (Val)(0.42d)))), (J.Eq(kind_280, (Val)("bank")) ? ((J.Gn(isl_268, N.cy, ref S[274]) + h_294) + (J.N(z0_284) * 0.45d)) : top_296)));
}
_ = mark_24((x_292 - wide_295), (x_292 + wide_295), (J.N(z_293) - wide_295), J.Add(z_293, (Val)(wide_295)));
} } }
{ Arr t33 = J.It(Lib.Object_entries(lots_272)); for (int it33 = 0; it33 < t33.n; it33++) { Val kind_300 = J.At(t33.a[it33], 0d);
Val at_301 = J.At(t33.a[it33], 1d);
{ Val o_303 = default(Val);
Val g_302 = (J.NN(out Val t35, J.GetK(geos_44, J.Tmp(out string t34, ("*" + J.S(kind_300))))) ? t35 : (Val)J.SetK(geos_44, t34, J.CS(J.GetK(J.Tmp(out Val t36, J.GetK(PIECES_36, kind_300)), 0d), t36)));
o_303 = (Val)new Three.InstancedMesh(g_302, J.GetK(stuff_46, J.At(J.GetK(PIECES_36, kind_300), 1d)), J.Len(at_301));
_ = J.M(at_301, N.forEach, ref S[275], J.F2((_54, p54_0, i_311) => { Val x_304 = J.At(p54_0, 0d);
Val y_305 = J.At(p54_0, 1d);
Val z_306 = J.At(p54_0, 2d);
Val k_307 = J.At(p54_0, 3d);
Val ry_308 = J.At(p54_0, 4d);
Val col_309 = J.At(p54_0, 5d);
Val tone_310 = J.At(p54_0, 6d);
_ = J.M(o_303, N.setMatrixAt, ref S[276], i_311, J.M(m_189, N.compose, ref S[277], J.M(p_193, N.set, ref S[278], x_304, y_305, z_306), J.M(q_190, N.setFromEuler, ref S[279], J.M(e_191, N.set, ref S[280], 0d, ry_308, 0d)), J.M(s_192, N.set, ref S[281], k_307, (J.N(k_307) * (0.92d + (J.N(tone_310) * 0.16d))), k_307)));
_ = J.M(o_303, N.setColorAt, ref S[282], i_311, J.M(J.M(c_194, N.set, ref S[283], col_309), N.offsetHSL, ref S[284], 0d, 0d, ((J.N(tone_310) - 0.5d) * 0.06d)));
return default(Val);
}));
_ = J.Set(o_303, N.castShadow, ref S[286], J.Set(o_303, N.receiveShadow, ref S[285], true));
_ = J.Set(o_303, N.frustumCulled, ref S[287], false);
_ = J.Set(J.Get(o_303, N.userData, ref S[290]), N.level, ref S[291], M_world.LEVEL_OF_132(J.Get(isl_268, N.id, ref S[289])));
_ = J.M(scene_180, N.add, ref S[292], o_303);
} } }
} } }
{ Arr t38 = J.It(Lib.Object_values(by_195)); for (int it38 = 0; it38 < t38.n; it38++) { Val lv_312 = J.Get(t38.a[it38], N.lv, ref S[293]);
Val kind_313 = J.Get(t38.a[it38], N.kind, ref S[294]);
Val at_314 = J.Get(t38.a[it38], N.at, ref S[295]);
{ Val o_317 = default(Val);
Val g_315 = (J.NN(out Val t39, J.GetK(geos_44, kind_313)) ? t39 : (Val)J.SetK(geos_44, kind_313, J.CS(J.GetK(J.Tmp(out Val t40, KINDS_38), kind_313), t40)));
Val mt_316 = (J.NN(out Val t41, J.GetK(mats_45, kind_313)) ? t41 : (Val)J.SetK(mats_45, kind_313, (J.Eq(kind_313, (Val)("flower")) ? M_shaders.patchLit_16((Val)new Three.MeshLambertMaterial(J.O(L14, 1842204d, true, Three.DoubleSide))) : (J.T(J.GetK(LEAFY_39, kind_313)) ? M_flora.leafMat_17(default(Val)) : M_shaders.patchLit_16((Val)new Three.MeshLambertMaterial(J.O(L10, !!J.T(J.Get(J.Get(g_315, N.attributes, ref S[296]), N.color, ref S[297])))))))));
o_317 = (Val)new Three.InstancedMesh(g_315, mt_316, J.Len(at_314));
_ = J.M(at_314, N.forEach, ref S[298], J.F2((_55, p55_0, i_325) => { Val x_318 = J.At(p55_0, 0d);
Val y_319 = J.At(p55_0, 1d);
Val z_320 = J.At(p55_0, 2d);
Val k_321 = J.At(p55_0, 3d);
Val ry_322 = J.At(p55_0, 4d);
Val col_323 = J.At(p55_0, 5d);
Val tone_324 = J.At(p55_0, 6d);
_ = J.M(o_317, N.setMatrixAt, ref S[299], i_325, J.M(m_189, N.compose, ref S[300], J.M(p_193, N.set, ref S[301], x_318, J.Add(y_319, (Val)((J.Eq(kind_313, (Val)("bush")) ? (J.N(k_321) * 0.35d) : (-0.03d)))), z_320), J.M(q_190, N.setFromEuler, ref S[302], J.M(e_191, N.set, ref S[303], ((J.N(tone_324) - 0.5d) * 0.3d), ry_322, (((J.N(ry_322) % 1d) - 0.5d) * 0.3d))), J.M(s_192, N.set, ref S[304], k_321, (J.Eq(kind_313, (Val)("bush")) ? (Val)((J.N(k_321) * 0.8d)) : k_321), k_321)));
_ = J.M(o_317, N.setColorAt, ref S[305], i_325, J.M(J.M(c_194, N.set, ref S[306], col_323), N.offsetHSL, ref S[307], ((J.N(tone_324) - 0.5d) * 0.03d), 0d, ((J.N(tone_324) - 0.5d) * 0.08d)));
return default(Val);
}));
_ = J.Set(o_317, N.receiveShadow, ref S[308], true);
_ = J.Set(o_317, N.castShadow, ref S[309], (J.Eq(kind_313, (Val)("bush")) || J.Eq(kind_313, (Val)("coral"))));
_ = J.Set(o_317, N.frustumCulled, ref S[310], false);
_ = J.Set(J.Get(o_317, N.userData, ref S[312]), N.level, ref S[313], lv_312);
_ = J.M(scene_180, N.add, ref S[314], o_317);
} } }
return default(Val);
}
}
}
