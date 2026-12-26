// Written by unity/tools/translate from src/world.js. Do not edit: change the browser game and run the tool again.
#pragma warning disable
using System;
using Unity.IL2CPP.CompilerServices;

namespace Wisp.Js {
[Il2CppSetOption(Option.NullChecks, false), Il2CppSetOption(Option.ArrayBoundsChecks, false)]
public static class M_world {
static readonly Site[] S = new Site[1947];
static readonly Lit L0 = new Lit(N.x, N.y, N.z);
static readonly Lit L1 = new Lit(N.x, N.z);
static readonly Lit L2 = new Lit(N.id, N.dx, N.dz);
static readonly Lit L3 = new Lit(N.x, N.z, N.r);
static readonly Lit L4 = new Lit(N.x, N.z, N.a);
static readonly Lit L5 = new Lit(N.low, N.high, N.bed);
static readonly Lit L6 = new Lit(N.x, N.z, N.arm);
static readonly Lit L7 = new Lit(N.x, N.z, N.r, N.isle);
static readonly Lit L8 = new Lit(N.id, N.lx, N.lz, N.y, N.R);
static readonly Lit L9 = new Lit(N.island, N.lx, N.lz, N.r, N.level);
static readonly Lit L10 = new Lit(N.island, N.lx, N.lz, N.r, N.level, N.full);
static readonly Lit L11 = new Lit(N.z, N.half, N.edge, N.deep, N.x0, N.x1, N.@base, N.water, N.iceY, N.ice, N.pondIce, N.mesa, N.wall, N.pond);
static readonly Lit L12 = new Lit(N.x, N.z, N.r, N.h);
static readonly Lit L13 = new Lit(N.x, N.z, N.r, N.deep);
static readonly Lit L14 = new Lit(N.@base, N.mesa, N.needle, N.heart);
static readonly Lit L15 = new Lit(N.@base, N.c, N.sum, N.t1, N.guard, N.ch);
static readonly Lit L16 = new Lit(N.r, N.h);
static readonly Lit L17 = new Lit(N.e, N.n, N.w, N.s, N.nw, N.ns, N.t0, N.t1, N.t2);
static readonly Lit L18 = new Lit(N.@base, N.mesa, N.rampA, N.rampB, N.crag, N.bowl, N.tor, N.guard, N.heart);
static readonly Lit L19 = new Lit(N.x, N.z, N.r, N.h, N.tr, N.th);
static readonly Lit L20 = new Lit(N.@base, N.depot, N.mesa, N.heart, N.guard, N.loopR);
static readonly Lit L21 = new Lit(N.x, N.z, N.r0, N.r1, N.h);
static readonly Lit L22 = new Lit(N.@base, N.court, N.crag, N.arch, N.heart, N.guard);
static readonly Lit L23 = new Lit(N.x, N.z, N.half);
static readonly Lit L24 = new Lit(N.@base, N.mesa, N.heart, N.guard, N.pool, N.flat);
static readonly Lit L25 = new Lit(N.@base, N.court, N.tor, N.guard, N.heart, N.stage, N.flat);
static readonly Lit L26 = new Lit(N.@base, N.ice, N.deck, N.CS, N.heart, N.ivo, N.guard, N.mere, N.rinks);
static readonly Lit L27 = new Lit(N.x, N.z, N.ax, N.az);
static readonly Lit L28 = new Lit(N.east, N.north, N.lead, N.arena, N.ivo, N.cause);
static readonly Lit L29 = new Lit(N.x0, N.z0, N.lv, N.rows);
static readonly Lit L30 = new Lit(N.x0, N.z0, N.lv, N.wall, N.rows);
static readonly Lit L31 = new Lit(N.x0, N.x1, N.z0, N.z1);
static readonly Lit L32 = new Lit(N.x, N.z, N.R, N.F1, N.F2, N.TOP);
static readonly Lit L33 = new Lit(N.l0, N.l1, N.l2);
static readonly Lit L34 = new Lit(N.x0, N.z0, N.y, N.rows);
static readonly Lit L35 = new Lit(N.@base, N.mesa, N.hill, N.crag, N.heart, N.post, N.flat);
static readonly Lit L36 = new Lit(N.@base, N.ash, N.guard, N.heart, N.flat);
static readonly Lit L37 = new Lit(N.id, N.cx, N.cy, N.cz, N.R, N.depth, N.seed, N.wob, N.grass, N.h, N.paths);
static readonly Lit L38 = new Lit(N.id, N.S, N.cx, N.cy, N.cz, N.R, N.depth, N.seed, N.wob, N.grass, N.h, N.paths);
static readonly Lit L39 = new Lit(N.id, N.S, N.cx, N.cy, N.cz, N.R, N.depth, N.seed, N.wob, N.grass, N.pal, N.h, N.paths);
static readonly Lit L40 = new Lit(N.id, N.S, N.cx, N.cy, N.cz, N.R, N.depth, N.seed, N.wob, N.grass, N.turf, N.pal, N.h, N.paths);
static readonly Lit L41 = new Lit(N.id, N.cx, N.cy, N.cz, N.R, N.depth, N.seed, N.wob, N.grass, N.pal, N.h, N.paths);
static readonly Lit L42 = new Lit(N.id, N.S, N.cx, N.cy, N.cz, N.R, N.depth, N.seed, N.wob, N.grass, N.noBlades, N.pal, N.h, N.paths);
static readonly Lit L43 = new Lit(N.id, N.cx, N.cy, N.cz, N.R, N.depth, N.seed, N.wob, N.grass, N.noBlades, N.pal, N.h, N.paths);
static readonly Lit L44 = new Lit(N.length);
static readonly Lit L45 = new Lit(N.id, N.S, N.cx, N.cy, N.cz, N.R, N.depth, N.seed, N.wob, N.grass, N.pal, N.h, N.wet, N.paths);
static readonly Lit L46 = new Lit(N.id, N.cx, N.cy, N.cz, N.R, N.depth, N.seed, N.wob, N.grass, N.pal, N.h, N.wet, N.paths);
static readonly Lit L47 = new Lit(N.id, N.S, N.cx, N.cy, N.cz, N.R, N.depth, N.seed, N.wob, N.grass, N.pal, N.lakeR, N.h, N.paths);
static readonly Lit L48 = new Lit(N.from, N.to, N.islets);
static readonly Lit L49 = new Lit(N.grass, N.pal);
static readonly Lit L50 = new Lit(N.gliss, N.glissW, N.glight, N.mum, N.mumW, N.mplay, N.sspin, N.span, N.spanN, N.spanP, N.spanW, N.shoak, N.sway, N.swayN, N.swayW, N.swayP, N.skiln, N.slip, N.slipN, N.slipS, N.slipW, N.lode, N.lodeN, N.lstar, N.tround, N.trun, N.trunN, N.trunW, N.wool, N.woolW, N.wbarn, N.weir, N.weirN, N.weirW, N.wstair, N.tind, N.tindN, N.tindW, N.tgran, N.year, N.yearW, N.yalm, N.ring, N.ringW, N.rgyre, N.roll, N.rollW, N.rmill, N.tee, N.teeW, N.tscale, N.bbell, N.bub, N.bubW, N.cspore, N.cap, N.capW, N.echo, N.pkal, N.prism, N.prismW, N.stower, N.dpyr, N.bkeep, N.tgrotto, N.rvault, N.cforge, N.ctower, N.storm, N.stormW, N.spire, N.dune, N.moon, N.moonN, N.moonW, N.moonE, N.bloom, N.sun, N.keep, N.tide, N.clock, N.clockisle, N.rime, N.cinder, N.cspout, N.craft, N.chollow, N.home, N.main, N.perch, N.step1, N.step2, N.crown, N.mist, N.ledge, N.hush, N.h1, N.h2, N.h3, N.h4, N.arena, N.gale, N.gc1, N.gc2, N.gc3, N.dusk);
static readonly Lit L51 = new Lit(N.home, N.main, N.mist, N.gale, N.dusk, N.hush);
static readonly Lit L52 = new Lit(N.broad, N.pine, N.every);
static readonly Lit L53 = new Lit(N.dune, N.bub, N.rime, N.gliss, N.cinder, N.prism, N.sun, N.tide, N.moon);
static readonly Lit L54 = new Lit(N.windmill, N.lighthouse, N.water, N.grassMeshes, N.decoClouds);
static readonly Lit L55 = new Lit(N.y, N.r, N.g, N.b, N.grow);
static readonly Lit L56 = new Lit(N.y, N.id, N.region);
static readonly Lit L57 = new Lit(N.color, N.grow);
static readonly Lit L58 = new Lit(N.NR, N.NS, N.y, N.col, N.grow);
static readonly Lit L59 = new Lit(N.vertexColors);
static readonly Lit L60 = new Lit(N.vertexColors, N.flatShading);
static readonly Lit L61 = new Lit(N.x, N.z, N.r, N.top);
static readonly Lit L62 = new Lit(N.x, N.y, N.z, N.h, N.ang, N.r, N.g, N.b);
static readonly Lit L63 = new Lit(N.x, N.z, N.R, N.isle, N.thin);
static readonly Lit L64 = new Lit(N.isl, N.grp, N.w, N.done);
static readonly Lit L65 = new Lit(N.id, N.cx, N.cy, N.cz, N.R, N.depth, N.seed, N.wob, N.grass, N.paths, N.h);
static readonly Lit L66 = new Lit(N.a, N.b, N.rocks);
static readonly Lit L67 = new Lit(N.x, N.z, N.r, N.top, N.cr);
static readonly Lit L68 = new Lit(N.x, N.z, N.r, N.top, N.cr, N.ctop);
static readonly Lit L69 = new Lit(N.isl, N.S, N.w, N.R, N.n, N.count, N.blades);
static readonly Lit L70 = new Lit(N.p, N.lv, N.c);
static readonly Lit L71 = new Lit(N.emissive, N.vertexColors, N.side);
static readonly Lit L72 = new Lit(N.color);
static readonly Lit L73 = new Lit(N.a, N.b, N.w);
static readonly Lit L74 = new Lit(N.pos, N.@out);
static readonly Lit L75 = new Lit(N.color, N.flatShading);
static readonly Lit L76 = new Lit(N.transparent, N.depthWrite, N.side, N.blending, N.fog, N.uniforms, N.vertexShader, N.fragmentShader);
static readonly Lit L77 = new Lit(N.uTime);
static readonly Lit L78 = new Lit(N.color, N.transparent, N.opacity, N.blending, N.depthWrite, N.side, N.fog);
static readonly Lit L79 = new Lit(N.color, N.emissive);
public static Val HX_20;
public static Val HZ_21;
public static Val HV_22;
public static double SC_28;
public static Val MAIN_29;
public static Val CINDER_30;
public static Val CSPOUT_31;
public static Val CRAFT_32;
public static Val CHOLLOW_33;
public static Val CINDER_ISLES_34;
public static Val RIME_35;
public static Val CLOCK_36;
public static Val BLOOM_38;
public static Val BMESAS_39;
public static Val MOON_40;
public static Val MOON_ISLETS_41;
public static Val SPIRE_42;
public static Val DUNE_43;
public static Val DPITS_44;
public static Val STORM_45;
public static Val ROLL_46;
public static Val RING_47;
public static Val YEAR_48;
public static Val TIND_49;
public static Val WOOL_50;
public static Val TRUN_51;
public static Val LODE_52;
public static Val SWAY_53;
public static Val GLISS_54;
public static Val MUM_55;
public static Val SPAN_56;
public static Val SLIP_57;
public static Val WEIR_58;
public static Val TEE_59;
public static Val BUB_60;
public static Val CAP_61;
public static Val ECHO_62;
public static Val PRISM_63;
public static Val SOLO_64;
public static Val SUN_65;
public static Val SCOURTS_66;
public static Val TIDE_67;
public static Val TSHRINES_68;
public static Val TBARS_69;
public static Val TSEA_70;
public static Val CTOWERS_71;
public static Val CPIVOT_72;
public static Val RLAKE_73;
public static Val RMESA_74;
public static Val RSPIRE_75;
public static Val MIST_76;
public static Val HUSH_77;
public static Val GALE_78;
public static Val DUSK_79;
public static Val CRESTS_80;
public static Val HUSH_TIERS_81;
public static double ARENA_R_82;
public static double ARENA_Y_83;
public static Val POND_84;
public static Val LAKE_85;
public static Val WATERS_86;
public static Val YR_87;
public static Val TF_90;
public static Val WF_91;
public static Val WO_92;
public static Val TR_94;
public static Val LD_95;
public static Val SD_97;
public static Val MF_99;
public static Val MUM_BARE_100;
public static Val GL_103;
public static Val glissRects_104;
public static Val SP_109;
public static Val SW_111;
public static Val ISLANDS_116;
public static Val ROADS_117;
public static Val byId_118;
public static Val REGION_119;
public static Val LEVELS_121;
public static double CELL_128;
public static Val NONE_129;
public static Val near_130;
public static Val LANES_139;
public static Val colliders_141;
public static Val ramps_142;
public static Val PAL_145;
public static Val tmpC_147;
public static Val FOREST_149;
public static Val GROUND_OF_150;
public static Val FULL_151;
public static Val world_156;
public static Val FA_157;
static Arr kept224;
static Arr kept225;
static Arr kept226;
static Arr kept227;
static Arr kept228;
static Arr kept229;
static Arr kept230;
static Arr kept231;
static Arr kept232;
static Arr kept233;
static Arr kept234;
static Arr kept235;
static Val yearH_88_c; public static Val yearH_88_v { get { if (!J.NN(yearH_88_c)) yearH_88_c = J.F2((_, a0, a1) => yearH_88(J.N(a0), J.N(a1))); return yearH_88_c; } }
static Val yearWet_89_c; public static Val yearWet_89_v { get { if (!J.NN(yearWet_89_c)) yearWet_89_c = J.F2((_, a0, a1) => yearWet_89(J.N(a0), J.N(a1))); return yearWet_89_c; } }
static Val woolH_93_c; public static Val woolH_93_v { get { if (!J.NN(woolH_93_c)) woolH_93_c = J.F2((_, a0, a1) => woolH_93(J.N(a0), J.N(a1))); return woolH_93_c; } }
static Val lodeH_96_c; public static Val lodeH_96_v { get { if (!J.NN(lodeH_96_c)) lodeH_96_c = J.F2((_, a0, a1) => lodeH_96(J.N(a0), J.N(a1))); return lodeH_96_c; } }
static Val slipH_98_c; public static Val slipH_98_v { get { if (!J.NN(slipH_98_c)) slipH_98_c = J.F2((_, a0, a1) => slipH_98(J.N(a0), J.N(a1))); return slipH_98_c; } }
static Val mumBare_101_c; public static Val mumBare_101_v { get { if (!J.NN(mumBare_101_c)) mumBare_101_c = J.F2((_, a0, a1) => mumBare_101(J.N(a0), J.N(a1))); return mumBare_101_c; } }
static Val mumH_102_c; public static Val mumH_102_v { get { if (!J.NN(mumH_102_c)) mumH_102_c = J.F2((_, a0, a1) => mumH_102(J.N(a0), J.N(a1))); return mumH_102_c; } }
static Val glissH_108_c; public static Val glissH_108_v { get { if (!J.NN(glissH_108_c)) glissH_108_c = J.F2((_, a0, a1) => glissH_108(J.N(a0), J.N(a1))); return glissH_108_c; } }
static Val spanH_110_c; public static Val spanH_110_v { get { if (!J.NN(spanH_110_c)) spanH_110_c = J.F2((_, a0, a1) => spanH_110(J.N(a0), J.N(a1))); return spanH_110_c; } }
static Val swayH_112_c; public static Val swayH_112_v { get { if (!J.NN(swayH_112_c)) swayH_112_c = J.F2((_, a0, a1) => swayH_112(J.N(a0), J.N(a1))); return swayH_112_c; } }
static Val trunH_113_c; public static Val trunH_113_v { get { if (!J.NN(trunH_113_c)) trunH_113_c = J.F2((_, a0, a1) => trunH_113(J.N(a0), J.N(a1))); return trunH_113_c; } }
static Val weirH_114_c; public static Val weirH_114_v { get { if (!J.NN(weirH_114_c)) weirH_114_c = J.F2((_, a0, a1) => weirH_114(J.N(a0), J.N(a1))); return weirH_114_c; } }
static Val tindH_115_c; public static Val tindH_115_v { get { if (!J.NN(tindH_115_c)) tindH_115_c = J.F2((_, a0, a1) => tindH_115(J.N(a0), J.N(a1))); return tindH_115_c; } }
static Val regionAt_124_c; public static Val regionAt_124_v { get { if (!J.NN(regionAt_124_c)) regionAt_124_c = J.F3((_, a0, a1, a2) => regionAt_124(J.N(a0), J.N(a1), a2)); return regionAt_124_c; } }
static Val groundAt_132_c; public static Val groundAt_132_v { get { if (!J.NN(groundAt_132_c)) groundAt_132_c = J.F3((_, a0, a1, a2) => groundAt_132(J.N(a0), J.N(a1), (J.Def(a2) ? J.N(a2) : 1000000000d))); return groundAt_132_c; } }
static Val P_134_c; public static Val P_134_v { get { if (!J.NN(P_134_c)) P_134_c = J.F4((_, a0, a1, a2, a3) => P_134(a0, J.N(a1), J.N(a2), (J.Def(a3) ? J.N(a3) : 0d))); return P_134_c; } }
static Val worldKey_159_c; public static Val worldKey_159_v { get { if (!J.NN(worldKey_159_c)) worldKey_159_c = J.F1((_, a0) => worldKey_159(a0)); return worldKey_159_c; } }
internal static bool begun;
public static void Init() { if (begun) return; begun = true;
M_shaders.Init();
M_fx.Init();
M_flora.Init();
Main();
}
static Val Main() { Val self = default(Val);
HX_20 = J.M(Lib.New_Float64Array(16384d), N.fill, ref S[0], double.NaN);
HZ_21 = Lib.New_Float64Array(16384d);
HV_22 = Lib.New_Float64Array(16384d);
SC_28 = 1.6d;
MAIN_29 = J.O(L0, 0d, 2d, (-((18.2d + 19.4d) + (50.4d * SC_28))));
CINDER_30 = J.O(L0, 3200d, 6d, 0d);
CSPOUT_31 = J.O(L0, 2965d, 10d, (-30d));
CRAFT_32 = J.O(L0, 3440d, 4d, (-40d));
CHOLLOW_33 = J.O(L0, 3215d, 16d, (-262d));
CINDER_ISLES_34 = J.A("cinder", "cspout", "craft", "chollow");
RIME_35 = J.O(L0, (-3200d), 8d, 0d);
CLOCK_36 = J.O(L0, 0d, 6d, 3200d);
BLOOM_38 = J.O(L0, (-2300d), 8d, 2300d);
BMESAS_39 = J.A(J.O(L1, 0d, (-26d)), J.O(L1, (-25d), 4d), J.O(L1, 25d, 4d));
MOON_40 = J.O(L0, (-2300d), 60d, (-2300d));
MOON_ISLETS_41 = J.A(J.O(L2, "moonN", 0d, (-1d)), J.O(L2, "moonW", (-1d), 0d), J.O(L2, "moonE", 1d, 0d));
SPIRE_42 = J.O(L0, (-300d), 44d, (-60d));
DUNE_43 = J.O(L0, 2300d, 6d, 2300d);
DPITS_44 = J.A(J.O(L3, 24d, (-8d), 10d), J.O(L3, (-27d), 8d, 6d), J.O(L3, 0d, 19d, 3.6d));
STORM_45 = J.O(L0, 0d, 20d, (3200d + 900d));
ROLL_46 = J.O(L0, 4400d, 8d, 0d);
RING_47 = J.O(L0, 0d, 8d, (-4400d));
YEAR_48 = J.O(L0, 2200d, 8d, 4400d);
TIND_49 = J.O(L0, (-2200d), 8d, 4400d);
WOOL_50 = J.O(L0, (-2200d), 8d, (-4400d));
TRUN_51 = J.O(L0, 4400d, 8d, 2200d);
LODE_52 = J.O(L0, 4400d, 8d, (-2200d));
SWAY_53 = J.O(L0, (-4400d), 8d, (-2200d));
GLISS_54 = J.O(L0, 4400d, 8d, (-4400d));
MUM_55 = J.O(L0, (-4400d), 8d, 4400d);
SPAN_56 = J.O(L0, 4400d, 10d, 4400d);
SLIP_57 = J.O(L0, (-4400d), 8d, 2200d);
WEIR_58 = J.O(L0, 2200d, 10d, (-4400d));
TEE_59 = J.O(L0, (-4300d), 6d, 0d);
BUB_60 = J.O(L0, (-3300d), 6d, (-3300d));
CAP_61 = J.O(L0, 3300d, 6d, 3300d);
ECHO_62 = J.O(L0, (-3300d), 10d, 3300d);
PRISM_63 = J.O(L0, 3300d, 8d, (-3300d));
SOLO_64 = J.A("rime", "clock", "tide", "bloom", "moon", "dune", "storm", "prism", "echo", "cap", "bub", "tee", "roll", "ring", "year", "tind", "weir", "wool", "trun", "lode", "slip", "sway", "span", "mum", "gliss");
SUN_65 = J.O(L0, 2300d, 30d, (-2300d));
SCOURTS_66 = J.A(J.O(L4, 0d, (-27d), 0d), J.O(L4, 23.4d, 13.5d, 2.094d), J.O(L4, (-23.4d), 13.5d, 4.189d));
TIDE_67 = J.O(L0, 0d, 4d, (-3200d));
TSHRINES_68 = J.A(J.O(L1, 27d, (-2d)), J.O(L1, (-21d), (-9d)), J.O(L1, 0d, (-27d)));
TBARS_69 = J.A(J.A(J.A(9d, 4d), J.A(15d, 10d), J.A(22d, 8d), J.A(27d, 1d)), J.A(J.A((-8d), 8d), J.A((-15d), 15d), J.A((-24d), 14d)));
TSEA_70 = J.O(L5, (-1.7d), 1.3d, (-3d));
CTOWERS_71 = J.A(J.O(L1, (-24d), (-4d)), J.O(L1, 24d, (-4d)));
CPIVOT_72 = J.O(L6, 0d, (-36d), 14d);
RLAKE_73 = J.O(L7, 26d, 2d, 13d, 3d);
RMESA_74 = J.O(L1, (-28d), (-4d));
RSPIRE_75 = J.O(L1, (-16d), 20d);
MIST_76 = J.O(L0, 210d, 4d, 10d);
HUSH_77 = J.O(L0, 205d, 0d, (-255d));
GALE_78 = J.O(L0, (-195d), 8d, 40d);
DUSK_79 = J.O(L0, 10d, (-4d), 215d);
CRESTS_80 = J.A(J.O(L8, "gc1", (((-7d) * SC_28) - 7d), (((-9d) * SC_28) - 9d), 10d, 6.5d), J.O(L8, "gc2", (((-7d) * SC_28) + 23d), (((-9d) * SC_28) - 11d), 18d, 6d), J.O(L8, "gc3", ((15d * SC_28) - 7d), ((15d * SC_28) + 9d), 27d, 6d));
HUSH_TIERS_81 = J.M(J.A(200d, 164d, 128d, 92d), N.map, ref S[1], J.F2((_1, deg_202, k_203) => J.O(L8, ("h" + J.S(J.Add(k_203, (Val)(1d)))), (Lib.Cos(((J.N(deg_202) * Math.PI) / 180d)) * 30d), (Lib.Sin(((J.N(deg_202) * Math.PI) / 180d)) * 30d), (6.5d * J.N(J.Add(k_203, (Val)(1d)))), 7.5d)));
ARENA_R_82 = (15d * SC_28);
ARENA_Y_83 = 32d;
POND_84 = J.O(L9, "main", 24d, 12d, 9.5d, (-1.55d));
LAKE_85 = J.O(L10, "mist", 0d, 0d, 19d, (-12d), (-0.85d));
WATERS_86 = J.A(POND_84, LAKE_85);
YR_87 = J.O(L11, (-10d), 3d, 4.2d, 3.2d, (-50d), 17.8d, 2d, 1.5d, 1.75d, J.A(), false, J.O(L12, 26d, (-10d), 6.5d, 13d), J.O(L12, (-26d), 12d, 5.5d, 11d), J.O(L13, 0d, (-27d), 8d, 6d));
TF_90 = J.O(L14, 2d, J.O(L12, 28d, (-8d), 6d, 13d), J.O(L12, (-22d), (-16d), 2.2d, 22d), J.O(L1, 0d, 4d));
WF_91 = J.O(L15, 1.5d, J.O(L1, 0d, (-4d)), J.O(L16, 8d, 17.5d), J.O(L16, 20d, 9.5d), J.O(L1, (-24d), 13d), J.O(L17, J.A(J.A(1.4d, (-4d)), J.A(14.4d, (-4d))), J.A(J.A(0d, (-5.4d)), J.A(0d, (-17.5d))), J.A(J.A((-1.4d), (-4d)), J.A((-7.6d), (-4d))), J.A(J.A(0d, (-2.6d)), J.A(0d, 7d), J.A(3d, 9d), J.A(3d, 22d), J.A(4.4d, 28.5d)), J.A(J.A(0.8d, (-17.5d)), J.A(6d, (-17.5d)), J.A(6d, (-38.6d))), J.A(J.A((-0.6d), (-18.3d)), J.A((-0.9d), (-25.1d))), J.A(J.A(3.6d, 29.2d), J.A(0.4d, 32.6d)), J.A(J.A(4.4d, 29.6d), J.A(4.4d, 33.4d)), J.A(J.A(5.2d, 29.2d), J.A(8.4d, 32.6d))));
WO_92 = J.O(L18, 1.5d, J.O(L19, 27d, 4d, 7d, 10.5d, 11.5d, 6d), J.O(L1, 13d, 19.5d), J.O(L1, 22.2d, 13.2d), J.O(L12, 0d, (-31d), 6.5d, 13d), J.O(L1, 0d, (-21.6d)), J.O(L12, 31d, 20d, 1.8d, 8.5d), J.O(L1, (-22d), 20d), J.O(L1, (-4d), 6d));
TR_94 = J.O(L20, 1.5d, J.O(L21, (-3d), (-16d), 3d, 15d, 3d), J.O(L12, 26d, (-2d), 8d, 12d), J.O(L1, 9d, 24d), J.O(L1, (-24d), 24d), 6d);
LD_95 = J.O(L22, 1.5d, J.O(L23, 24d, (-4d), 7d), J.O(L12, (-26d), 6d, 6d, 8d), J.O(L1, 20d, 22d), J.O(L1, (-8d), 20d), J.O(L1, (-20d), (-20d)));
SD_97 = J.O(L24, 1.5d, J.O(L12, 26d, (-4d), 8d, 10d), J.O(L1, (-10d), 20d), J.O(L1, (-22d), (-20d)), J.O(L3, (-30d), (-26d), 3.2d), J.A(J.A(12d, 16d, 9d), J.A(0d, (-30d), 8d), J.A((-30d), 0d, 7d), J.A(26d, (-4d), 18d)));
MF_99 = J.O(L25, 1.5d, J.O(L3, 30d, (-6d), 6d), J.O(L12, 22d, 28d, 2.2d, 11d), J.O(L1, (-22d), (-15d)), J.O(L1, 6d, 16d), J.O(L1, (-18d), 26d), J.A(J.A(0d, 38d, 6d), J.A(30d, (-6d), 9d), J.A(19d, 8d, 9d), J.A(6d, 16d, 4d), J.A(5d, (-27d), 17d), J.A((-22d), (-15d), 11d), J.A((-27.5d), 2.5d, 10.5d), J.A((-18d), 26d, 8d), J.A(22d, 28d, 5d)));
MUM_BARE_100 = J.A(J.A(22d, 38d, 6d, 20d), J.A((-56d), (-32d), (-6d), 14d), J.A((-9.8d), 7.8d, (-57.8d), (-44.2d)), J.A((-12d), 32d, (-39.6d), (-36.4d)), J.A((-38d), (-19.6d), 36.4d, 47d));
GL_103 = J.O(L26, 1.5d, 0.2d, 1.5d, 3d, J.O(L1, 0d, 42d), J.O(L1, (-36.5d), 50d), J.O(L1, (-45d), 0d), J.O(L27, 0d, (-12d), 50d, 32d), J.O(L28, J.O(L29, 24d, (-18d), "ice", J.A("...........", "........B..", "...........", "...........", "......N....", "...........", "....B......", ".#.........", "...........", ".........#.")), J.O(L29, (-13.5d), (-60d), "ice", J.A("~~~~~~~~~", "~~~~L~~~~", "~~~~P~~~~", "~~~~~~~~~", "~~~~~~~~~", "....s....", "....B....", ".........")), J.O(L29, (-21d), (-30d), "ice", J.A("~~~~~~~~~~~~~~", "~~~~~~~~~~~~~~", "~~~~~~~~~~~~~~", "~~~~~~~~~~~~~~", "~~~~~~~~~~~~~~", "~~~~~~~~~~~~~~", "~~~~~~RR~~~~~~", "~~~~~~RR~~~~~~", "~~~~~~~~~~~~~~", "~~~~~~~~~~~~~~", "~~~~~~~~~~~~~~", "~~~~~~~~~~~~~~", "~~~~~~~~~~~~~~", "~~~~~~~~~~~~~~")), J.O(L29, (-60d), (-15d), "ice", J.A("cccccccccc", "cccccccccc", "cc#ccccccc", "cccccccccc", "cccccc#ccc", "cccccccccc", "cccccccccc", "ccc#cccccc", "cccccccccc", "cccccccccc")), J.O(L30, (-50d), 22d, "base", true, J.A("##s#s#s##", "#....#.##", "#..B....#", "#.....B.#", "#.......#", "#.B.....#", "#.......#", "#.......#")), J.O(L29, (-196d), (-40d), "deck", J.A("sP....~.....~~....~.....~~....~....~~...~.....B."))));
_ = J.Set(GL_103, N.dock, ref S[2], J.O(L31, (-67d), (-50d), (-41.5d), (-35.5d)));
_ = J.Set(GL_103, N.light, ref S[3], J.O(L32, 150d, (-6d), 32d, 9d, 15.9d, 23.9d));
{ Val L_271 = J.Get(GL_103, N.light, ref S[4]);
Val y_272 = J.Get(GL_103, N.@base, ref S[5]);
_ = Lib.Object_assign(J.Get(GL_103, N.rinks, ref S[6]), J.O(L33, J.O(L34, (J.Xn(L_271, ref S[7]) - 10.5d), (J.Zn(L_271, ref S[8]) + 2d), y_272, J.A("......P", ".......", "ooooooo", ".......", "#...B..", ".......", ".......")), J.O(L34, (J.Xn(L_271, ref S[9]) - 10.5d), (J.Zn(L_271, ref S[10]) - 25d), J.Add(y_272, J.Get(L_271, N.F1, ref S[11])), J.A("..B#...", ".......", "#...#..", "..#....", "...#...", ".......", ".......")), J.O(L34, (J.Xn(L_271, ref S[12]) - 10.5d), (J.Zn(L_271, ref S[13]) + 5d), J.Add(y_272, J.Get(L_271, N.F2, ref S[14])), J.A(".....B.", ".......", "...P...", "..#.#..", "P...#.B", ".......", "......."))));
}
glissRects_104 = (Val)J.O0();
SP_109 = J.O(L35, 1.5d, J.O(L12, 28d, (-2d), 8d, 14d), J.O(L12, (-22d), 4d, 12d, 8d), J.O(L12, (-10d), (-24d), 3.2d, 8d), J.O(L1, 12d, 22d), J.O(L1, (-20d), 24d), J.A(J.A(0d, 36d, 8d), J.A(12d, 22d, 6d), J.A((-10d), (-24d), 19d), J.A((-20d), 24d, 10d), J.A(4d, 6d, 6d), J.A(0d, (-40d), 6d)));
SW_111 = J.O(L36, 1.5d, J.O(L1, 26d, (-4d)), J.O(L1, (-20d), (-16d)), J.O(L1, (-12d), 22d), J.A(J.A(26d, (-4d), 13d), J.A((-20d), (-16d), 11d), J.A(0d, (-36d), 8d), J.A((-36d), 0d, 8d), J.A((-12d), 22d, 6d)));
ISLANDS_116 = (Val)J.A0().Add(J.O(L37, "home", 0d, 0d, 0d, 19d, 16d, 1d, 0.07d, 1d, J.F2((_2, x_334, z_335) => (Val)((((fbm_25(((J.N(x_334) * 0.09d) + 3d), (J.N(z_335) * 0.09d)) - 0.5d) * 0.9d) + (1.5d * g_26(J.N(J.Add(x_334, (Val)(6d))), J.N(J.Add(z_335, (Val)(3d))), 5d))))), J.A(J.A(J.A(4d, 9d), J.A(1d, 2d), J.A(0d, (-8d)), J.A(0d, (-19d))), J.A(J.A(1d, 2d), J.A((-4d), (-1d)))))).Add(J.O(L37, "keep", 5d, 0.1d, 25d, 8.5d, 9d, 5d, 0.06d, 1d, J.F2((_3, x_336, z_337) => (Val)((0.3d * g_26(J.N(x_336), J.N(z_337), 5d)))), J.A(J.A(J.A(0d, (-8.5d)), J.A(0d, 0d))))).Add(J.O(L38, "main", SC_28, J.X(MAIN_29, ref S[15]), J.Y(MAIN_29, ref S[16]), J.Z(MAIN_29, ref S[17]), 52d, 34d, 2d, 0.09d, 1d, J.F2((_4, x_338, z_339) => (Val)((((((((fbm_25(((J.N(x_338) * 0.045d) + 10d), ((J.N(z_339) * 0.045d) + 3d)) - 0.5d) * 2.2d) + (13d * g_26(J.N(J.Add(x_338, (Val)(26d))), J.N(J.Add(z_339, (Val)(8d))), 11d))) + (2.4d * sstep_27(13d, 8d, Lib.Hypot(J.N(x_338), J.N(z_339))))) - (3.2d * g_26((J.N(x_338) - 24d), (J.N(z_339) - 12d), 7d))) + (4d * g_26((J.N(x_338) - 22d), J.N(J.Add(z_339, (Val)(30d))), 9d))) + (3d * g_26(J.N(J.Add(x_338, (Val)(4d))), J.N(J.Add(z_339, (Val)(40d))), 10d))))), J.A(J.A(J.A(0d, 52d), J.A(2d, 40d), J.A(5d, 30d), J.A(2d, 16d), J.A(0d, 8d)), J.A(J.A(2d, 16d), J.A((-10d), 10d), J.A((-18d), 2d), J.A((-24d), (-6d))), J.A(J.A(0d, (-8d)), J.A(2d, (-22d)), J.A((-2d), (-36d))), J.A(J.A(4d, (-6d)), J.A(14d, (-18d)), J.A(20d, (-27d))), J.A(J.A(5d, 30d), J.A(13d, 26d))))).Add(J.O(L37, "perch", ((J.Xn(MAIN_29, ref S[18]) - (26d * SC_28)) - 38d), 9d, ((J.Zn(MAIN_29, ref S[19]) - (8d * SC_28)) - 2d), 8d, 9d, 3d, 0.1d, 1d, J.F2((_5, x_340, z_341) => (Val)((((fbm_25((J.N(x_340) * 0.2d), (J.N(z_341) * 0.2d)) - 0.5d) * 0.6d) + (0.8d * g_26(J.N(x_340), J.N(z_341), 3d))))), J.A())).Add(J.O(L37, "step1", ((J.Xn(MAIN_29, ref S[20]) + (30d * SC_28)) + 3d), 8.4d, ((J.Zn(MAIN_29, ref S[21]) + (24d * SC_28)) - 2d), 2.7d, 3.5d, 4d, 0.12d, 0d, J.F0((_6) => (Val)(0d)), J.A())).Add(J.O(L37, "step2", ((J.Xn(MAIN_29, ref S[22]) + (30d * SC_28)) + 7d), 11.1d, ((J.Zn(MAIN_29, ref S[23]) + (24d * SC_28)) - 9d), 2.7d, 3.5d, 5d, 0.12d, 0d, J.F0((_7) => (Val)(0d)), J.A())).Add(J.O(L37, "crown", ((J.Xn(MAIN_29, ref S[24]) + (30d * SC_28)) + 1d), 13.6d, ((J.Zn(MAIN_29, ref S[25]) + (24d * SC_28)) - 16d), 6d, 7d, 6d, 0.1d, 1d, J.F2((_8, x_342, z_343) => (Val)((0.7d * g_26(J.N(x_342), J.N(z_343), 2.5d)))), J.A())).Add(J.O(L38, "mist", SC_28, J.X(MIST_76, ref S[26]), J.Y(MIST_76, ref S[27]), J.Z(MIST_76, ref S[28]), 44d, 30d, 7d, 0.09d, 1d, J.F2((_9, x_344, z_345) => { double d_346 = Lib.Hypot(J.N(x_344), J.N(z_345));
return (Val)(((((((fbm_25(((J.N(x_344) * 0.05d) + 30d), ((J.N(z_345) * 0.05d) + 8d)) - 0.5d) * 2d) - (7.5d * sstep_27(19d, 12d, d_346))) + (8.3d * sstep_27(6.5d, 3.2d, d_346))) + (5d * g_26((J.N(x_344) - 24d), J.N(J.Add(z_345, (Val)(22d))), 8d))) + (3.5d * g_26(J.N(J.Add(x_344, (Val)(20d))), (J.N(z_345) - 26d), 9d))));
}), J.A(J.A(J.A((-44d), 0d), J.A((-32d), 2d), J.A((-24d), 5d)), J.A(J.A((-24d), 5d), J.A((-20d), 17d), J.A((-6d), 26d), J.A(4d, 28d)), J.A(J.A((-24d), 5d), J.A((-22d), (-10d)), J.A((-12d), (-24d)), J.A(0d, (-30d)), J.A(14d, (-27d)))))).Add(J.O(L38, "hush", SC_28, J.X(HUSH_77, ref S[29]), J.Y(HUSH_77, ref S[30]), J.Z(HUSH_77, ref S[31]), 34d, 26d, 9d, 0.08d, 1d, J.F2((_10, x_347, z_348) => (Val)((((fbm_25(((J.N(x_347) * 0.06d) + 50d), ((J.N(z_348) * 0.06d) + 9d)) - 0.5d) * 1.6d) + (1.4d * sstep_27(10d, 5d, Lib.Hypot(J.N(x_347), J.N(z_348))))))), J.A(J.A(J.A((-34d), 0d), J.A((-24d), 0d), J.A((-15d), (-2d)))))).AddAll(J.M(HUSH_TIERS_81, N.map, ref S[32], J.F2((_11, t_349, k_350) => J.O(L37, J.Get(t_349, N.id, ref S[33]), (J.Xn(HUSH_77, ref S[34]) + J.Gn(t_349, N.lx, ref S[35])), (J.Yn(HUSH_77, ref S[36]) + J.Yn(t_349, ref S[37])), (J.Zn(HUSH_77, ref S[38]) + J.Gn(t_349, N.lz, ref S[39])), J.Get(t_349, N.R, ref S[40]), 6d, J.Add((Val)(30d), k_350), 0.09d, 1d, J.F2((_12, x_351, z_352) => (Val)((0.4d * g_26(J.N(x_351), J.N(z_352), 3d)))), J.A())))).Add(J.O(L38, "arena", SC_28, J.X(HUSH_77, ref S[41]), (J.Yn(HUSH_77, ref S[42]) + ARENA_Y_83), J.Z(HUSH_77, ref S[43]), 15d, 9d, 15d, 0.04d, 1d, J.F2((_13, x_353, z_354) => (Val)(((fbm_25((J.N(x_353) * 0.2d), (J.N(z_354) * 0.2d)) - 0.5d) * 0.3d))), J.A())).Add(J.O(L38, "gale", SC_28, J.X(GALE_78, ref S[44]), J.Y(GALE_78, ref S[45]), J.Z(GALE_78, ref S[46]), 40d, 30d, 16d, 0.09d, 1d, J.F2((_14, x_355, z_356) => (Val)(((((fbm_25(((J.N(x_355) * 0.05d) + 70d), ((J.N(z_356) * 0.05d) + 4d)) - 0.5d) * 2.6d) + (4.5d * g_26(J.N(J.Add(x_355, (Val)(24d))), (J.N(z_356) - 14d), 11d))) + (2d * sstep_27(11d, 7d, Lib.Hypot(J.N(x_355), J.N(z_356))))))), J.A(J.A(J.A(40d, 0d), J.A(26d, 0d), J.A(10d, 0d)), J.A(J.A(10d, 0d), J.A((-4d), (-6d)), J.A((-7d), (-9d))), J.A(J.A(10d, 0d), J.A(14d, 9d), J.A(15d, 15d)), J.A(J.A(14d, 9d), J.A(24d, 8d))))).AddAll(J.M(CRESTS_80, N.map, ref S[47], J.F2((_15, c_357, k_358) => J.O(L37, J.Get(c_357, N.id, ref S[48]), (J.Xn(GALE_78, ref S[49]) + J.Gn(c_357, N.lx, ref S[50])), (J.Yn(GALE_78, ref S[51]) + J.Yn(c_357, ref S[52])), (J.Zn(GALE_78, ref S[53]) + J.Gn(c_357, N.lz, ref S[54])), J.Get(c_357, N.R, ref S[55]), 6d, J.Add((Val)(40d), k_358), 0.09d, 1d, J.F2((_16, x_359, z_360) => (Val)((0.4d * g_26(J.N(x_359), J.N(z_360), 3d)))), J.A())))).Add(J.O(L38, "dusk", SC_28, J.X(DUSK_79, ref S[56]), J.Y(DUSK_79, ref S[57]), J.Z(DUSK_79, ref S[58]), 42d, 28d, 17d, 0.09d, 1d, J.F2((_17, x_361, z_362) => (Val)((((fbm_25(((J.N(x_361) * 0.06d) + 90d), ((J.N(z_362) * 0.06d) + 2d)) - 0.5d) * 1.8d) + (2.6d * g_26(J.N(x_361), (J.N(z_362) - 33d), 8d))))), J.A(J.A(J.A(0d, (-42d)), J.A(0d, (-31d)), J.A(0d, (-19d)), J.A(0d, (-6d))), J.A(J.A(0d, (-19d)), J.A((-10d), (-12d)), J.A((-18d), (-9d)), J.A((-26d), (-6d))), J.A(J.A(0d, (-19d)), J.A(9d, (-10d)), J.A(17d, (-4d)), J.A(26d, 2d)), J.A(J.A(0d, (-6d)), J.A((-4d), 14d), J.A(2d, 24d), J.A(0d, 33d))))).Add(J.O(L39, "cinder", SC_28, J.X(CINDER_30, ref S[59]), J.Y(CINDER_30, ref S[60]), J.Z(CINDER_30, ref S[61]), 44d, 34d, 61d, 0.1d, 0d, "cinder", J.F2((_18, x_363, z_364) => (Val)(((((((fbm_25(((J.N(x_363) * 0.06d) + 11d), ((J.N(z_364) * 0.06d) + 5d)) - 0.5d) * 2.4d) + (3d * sstep_27(13d, 6d, Lib.Hypot(J.N(x_363), J.N(z_364))))) + (9d * g_26(J.N(J.Add(x_363, (Val)(30d))), J.N(J.Add(z_364, (Val)(22d))), 7d))) + (6d * g_26((J.N(x_363) - 33d), J.N(J.Add(z_364, (Val)(18d))), 6d))) + (2.5d * g_26((J.N(x_363) - 18d), (J.N(z_364) - 26d), 8d))))), J.A(J.A(J.A(0d, 44d), J.A(0d, 30d), J.A(2d, 18d), J.A(0d, 8d)), J.A(J.A(0d, 8d), J.A((-14d), (-6d)), J.A((-26d), (-14d))), J.A(J.A(0d, 8d), J.A(14d, (-6d)), J.A(26d, (-14d))), J.A(J.A(0d, 8d), J.A(0d, (-20d)), J.A(0d, (-32d)))))).Add(J.O(L39, "rime", SC_28, J.X(RIME_35, ref S[62]), J.Y(RIME_35, ref S[63]), J.Z(RIME_35, ref S[64]), 46d, 34d, 71d, 0.08d, 0d, "rime", J.F2((_19, x_365, z_366) => { double dl_367 = Lib.Hypot((J.N(x_365) - J.Xn(RLAKE_73, ref S[65])), (J.N(z_366) - J.Zn(RLAKE_73, ref S[66])));
return (Val)(((((((((fbm_25(((J.N(x_365) * 0.06d) + 51d), ((J.N(z_366) * 0.06d) + 3d)) - 0.5d) * 1.8d) + (2d * sstep_27(11d, 5d, Lib.Hypot(J.N(x_365), J.N(z_366))))) - (4.2d * sstep_27((J.Gn(RLAKE_73, N.r, ref S[67]) + 2d), (J.Gn(RLAKE_73, N.r, ref S[68]) - 1d), dl_367))) + (4.2d * sstep_27(J.N(J.Add(J.Get(RLAKE_73, N.isle, ref S[69]), (Val)(1.5d))), (J.N(J.Get(RLAKE_73, N.isle, ref S[70])) - 0.5d), dl_367))) + (4d * g_26(J.N(J.Add(x_365, (Val)(22d))), J.N(J.Add(z_366, (Val)(30d))), 7d))) + (3.5d * g_26((J.N(x_365) - 24d), (J.N(z_366) - 30d), 8d))) + (2.5d * g_26(J.N(J.Add(x_365, (Val)(34d))), (J.N(z_366) - 24d), 6d))));
}), J.A(J.A(J.A(0d, 46d), J.A(0d, 30d), J.A(0d, 8d)), J.A(J.A(0d, (-6d)), J.A(0d, (-24d)), J.A(0d, (-40d))), J.A(J.A((-6d), 2d), J.A((-18d), (-2d))), J.A(J.A(6d, 2d), J.A(12d, 2d)), J.A(J.A(0d, 22d), J.A((-12d), 20d))))).Add(J.O(L40, "clock", SC_28, J.X(CLOCK_36, ref S[71]), J.Y(CLOCK_36, ref S[72]), J.Z(CLOCK_36, ref S[73]), 40d, 34d, 81d, 0.08d, 1d, 0.62d, "clock", J.F2((_20, x_368, z_369) => (Val)((((((fbm_25(((J.N(x_368) * 0.07d) + 61d), ((J.N(z_369) * 0.07d) + 9d)) - 0.5d) * 1.6d) + (1.6d * sstep_27(10d, 5d, Lib.Hypot(J.N(x_368), J.N(z_369))))) + (3d * g_26(J.N(J.Add(x_368, (Val)(20d))), (J.N(z_369) - 26d), 6d))) + (2.5d * g_26((J.N(x_368) - 26d), (J.N(z_369) - 22d), 5d))))), J.A(J.A(J.A(0d, 40d), J.A(0d, 24d), J.A(0d, 7d)), J.A(J.A((-6d), 0d), J.A((-18d), (-2d))), J.A(J.A(6d, 0d), J.A(18d, (-2d))), J.A(J.A(0d, (-7d)), J.A(0d, (-26d)))))).Add(J.O(L39, "tide", SC_28, J.X(TIDE_67, ref S[74]), J.Y(TIDE_67, ref S[75]), J.Z(TIDE_67, ref S[76]), 44d, 30d, 91d, 0.04d, 0d, "tide", J.F2((_21, x_370, z_371) => { double r_372 = Lib.Hypot(J.N(x_370), J.N(z_371));
double bar_373 = 0d;
{ Arr t1 = J.It(TBARS_69); for (int it1 = 0; it1 < t1.n; it1++) { Val b_376 = t1.a[it1];
{ { double k_377 = 1d;
for (; (k_377 < J.Len(b_376)); k_377++) { { _ = (bar_373 = Lib.Max(bar_373, (1d - sstep_27(1.2d, 2.6d, tseg_37(J.N(x_370), J.N(z_371), J.At(b_376, (k_377 - 1d)), J.At(b_376, k_377))))));
} } }
} } }
double cw_374 = (1d - sstep_27(1.4d, 2.6d, tseg_37(J.N(x_370), J.N(z_371), J.A(0d, 40d), J.A(0d, 11d))));
double rock_375 = 0d;
{ Arr t2 = J.It(TSHRINES_68); for (int it2 = 0; it2 < t2.n; it2++) { Val t_378 = t2.a[it2];
{ _ = (rock_375 = Lib.Max(rock_375, sstep_27(5.5d, 3.4d, Lib.Hypot((J.N(x_370) - J.Xn(t_378, ref S[77])), (J.N(z_371) - J.Zn(t_378, ref S[78]))))));
} } }
return (Val)(Lib.Max(Lib.Max(Lib.Max(J.N(J.Add(J.Add(J.Add(J.Get(TSEA_70, N.bed, ref S[79]), (Val)(((fbm_25(((J.N(x_370) * 0.08d) + 7d), ((J.N(z_371) * 0.08d) + 3d)) - 0.5d) * 0.6d))), (Val)((6.2d * sstep_27(13d, 7d, r_372)))), (Val)((6.6d * sstep_27(32d, 36d, r_372))))), J.N(J.Add(J.Add(J.Get(TSEA_70, N.bed, ref S[80]), (Val)((2.4d * bar_373))), (Val)(((fbm_25((J.N(x_370) * 0.3d), (J.N(z_371) * 0.3d)) - 0.5d) * 0.2d))))), J.N(J.Add(J.Get(TSEA_70, N.bed, ref S[81]), (Val)((5.2d * cw_374))))), J.N(J.Add(J.Get(TSEA_70, N.bed, ref S[82]), (Val)((7.4d * rock_375))))));
}), J.A())).Add(J.O(L39, "sun", SC_28, J.X(SUN_65, ref S[83]), J.Y(SUN_65, ref S[84]), J.Z(SUN_65, ref S[85]), 46d, 34d, 131d, 0.03d, 0d, "sun", J.F2((_22, x_379, z_380) => { double r_381 = Lib.Hypot(J.N(x_379), J.N(z_380));
double court_382 = 0d;
{ Arr t3 = J.It(SCOURTS_66); for (int it3 = 0; it3 < t3.n; it3++) { Val c_384 = t3.a[it3];
{ _ = (court_382 = Lib.Max(court_382, (1d - sstep_27(10d, 12.5d, Lib.Hypot((J.N(x_379) - J.Xn(c_384, ref S[86])), (J.N(z_380) - J.Zn(c_384, ref S[87])))))));
} } }
double base_383 = ((((fbm_25(((J.N(x_379) * 0.06d) + 13d), ((J.N(z_380) * 0.06d) + 5d)) - 0.5d) * 2.4d) + (1.2d * sstep_27(30d, 42d, r_381))) + (2.2d * g_26(J.N(x_379), J.N(J.Add(z_380, (Val)(40d))), 5d)));
return (Val)(((base_383 * (1d - court_382)) + (2.6d * sstep_27(15d, 11d, r_381))));
}), J.A(J.A(J.A(0d, 44d), J.A(0d, 12d)), J.A(J.A(0d, (-12d)), J.A(0d, (-17d))), J.A(J.A(10d, 6d), J.A(16d, 9d)), J.A(J.A((-10d), 6d), J.A((-16d), 9d))))).Add(J.O(L37, "spire", J.X(SPIRE_42, ref S[88]), J.Y(SPIRE_42, ref S[89]), J.Z(SPIRE_42, ref S[90]), 11d, 18d, 171d, 0.08d, 1d, J.F2((_23, x_385, z_386) => (Val)((0.5d * g_26(J.N(x_385), J.N(z_386), 5d)))), J.A())).Add(J.O(L40, "storm", SC_28, J.X(STORM_45, ref S[91]), J.Y(STORM_45, ref S[92]), J.Z(STORM_45, ref S[93]), 44d, 34d, 181d, 0.1d, 1d, 0.62d, "storm", J.F2((_24, x_387, z_388) => (Val)(((((fbm_25(((J.N(x_387) * 0.07d) + 3d), ((J.N(z_388) * 0.07d) + 17d)) - 0.5d) * 3d) + (0.9d * sstep_27(30d, 42d, Lib.Hypot(J.N(x_387), J.N(z_388))))) + (1.4d * g_26(J.N(x_387), J.N(z_388), 6d))))), J.A())).Add(J.O(L39, "prism", SC_28, J.X(PRISM_63, ref S[94]), J.Y(PRISM_63, ref S[95]), J.Z(PRISM_63, ref S[96]), 44d, 32d, 191d, 0.08d, 0d, "prism", J.F2((_25, x_389, z_390) => (Val)(((((fbm_25(((J.N(x_389) * 0.06d) + 9d), ((J.N(z_390) * 0.06d) + 4d)) - 0.5d) * 2.4d) + (0.9d * sstep_27(30d, 42d, Lib.Hypot(J.N(x_389), J.N(z_390))))) + (1.2d * g_26(J.N(x_389), J.N(z_390), 6d))))), J.A())).Add(J.O(L40, "echo", SC_28, J.X(ECHO_62, ref S[97]), J.Y(ECHO_62, ref S[98]), J.Z(ECHO_62, ref S[99]), 44d, 30d, 211d, 0.09d, 1d, 0.62d, "echo", J.F2((_26, x_391, z_392) => (Val)(((((fbm_25(((J.N(x_391) * 0.05d) + 3d), ((J.N(z_392) * 0.05d) + 7d)) - 0.5d) * 2.2d) + (1.1d * sstep_27(30d, 42d, Lib.Hypot(J.N(x_391), J.N(z_392))))) + (1.2d * g_26(J.N(x_391), J.N(z_392), 6d))))), J.A())).Add(J.O(L40, "cap", SC_28, J.X(CAP_61, ref S[100]), J.Y(CAP_61, ref S[101]), J.Z(CAP_61, ref S[102]), 44d, 30d, 233d, 0.09d, 1d, 0.62d, "cap", J.F2((_27, x_393, z_394) => (Val)(((((fbm_25(((J.N(x_393) * 0.055d) + 5d), ((J.N(z_394) * 0.055d) + 1d)) - 0.5d) * 2d) + (0.9d * sstep_27(30d, 42d, Lib.Hypot(J.N(x_393), J.N(z_394))))) + (1.2d * g_26(J.N(x_393), J.N(z_394), 6d))))), J.A())).Add(J.O(L41, "capW", (J.Xn(CAP_61, ref S[103]) - 90d), J.Y(CAP_61, ref S[104]), J.Z(CAP_61, ref S[105]), 8d, 14d, 237d, 0.1d, 0d, "cap", J.F2((_28, x_395, z_396) => (Val)((0.4d * g_26(J.N(x_395), J.N(z_396), 4d)))), J.A())).Add(J.O(L39, "bub", SC_28, J.X(BUB_60, ref S[106]), J.Y(BUB_60, ref S[107]), J.Z(BUB_60, ref S[108]), 44d, 30d, 251d, 0.1d, 0d, "bub", J.F2((_29, x_397, z_398) => (Val)(((((fbm_25(((J.N(x_397) * 0.05d) + 9d), ((J.N(z_398) * 0.05d) + 3d)) - 0.5d) * 1.6d) + (0.7d * sstep_27(32d, 42d, Lib.Hypot(J.N(x_397), J.N(z_398))))) + (1d * g_26(J.N(x_397), J.N(z_398), 6d))))), J.A())).Add(J.O(L39, "tee", SC_28, J.X(TEE_59, ref S[109]), J.Y(TEE_59, ref S[110]), J.Z(TEE_59, ref S[111]), 44d, 30d, 271d, 0.08d, 1d, "tee", J.F2((_30, x_399, z_400) => (Val)(((((fbm_25(((J.N(x_399) * 0.04d) + 2d), ((J.N(z_400) * 0.04d) + 7d)) - 0.5d) * 2.2d) + (0.5d * sstep_27(30d, 42d, Lib.Hypot(J.N(x_399), J.N(z_400))))) + (1d * g_26(J.N(x_399), J.N(z_400), 6d))))), J.A())).Add(J.O(L39, "roll", SC_28, J.X(ROLL_46, ref S[112]), J.Y(ROLL_46, ref S[113]), J.Z(ROLL_46, ref S[114]), 44d, 30d, 283d, 0.06d, 1d, "roll", J.F2((_31, x_401, z_402) => { double d_403 = Lib.Hypot(J.N(x_401), J.N(z_402));
return (Val)(((9d * (1d - sstep_27(3d, 27d, d_403))) + (((fbm_25(((J.N(x_401) * 0.05d) + 3d), ((J.N(z_402) * 0.05d) + 9d)) - 0.5d) * 0.25d) * sstep_27(24d, 30d, d_403))));
}), J.A())).Add(J.O(L39, "ring", SC_28, J.X(RING_47, ref S[115]), J.Y(RING_47, ref S[116]), J.Z(RING_47, ref S[117]), 44d, 30d, 293d, 0.07d, 1d, "ring", J.F2((_32, x_404, z_405) => { double d_406 = Lib.Hypot(J.N(x_404), J.N(z_405));
return (Val)(((3.5d * (1d - sstep_27(8d, 36d, d_406))) + ((((fbm_25(((J.N(x_404) * 0.06d) + 7d), ((J.N(z_405) * 0.06d) + 2d)) - 0.5d) * 2.2d) * sstep_27(6d, 14d, d_406)) * (1d - sstep_27(30d, 40d, d_406)))));
}), J.A())).Add(J.O(L41, "ringW", (J.Xn(RING_47, ref S[118]) - 108d), J.Y(RING_47, ref S[119]), J.Z(RING_47, ref S[120]), 10d, 14d, 297d, 0.07d, 1d, "ring", J.F0((_33) => (Val)(0d)), J.A())).Add(J.O(L41, "rollW", (J.Xn(ROLL_46, ref S[121]) - 90d), J.Y(ROLL_46, ref S[122]), J.Z(ROLL_46, ref S[123]), 10d, 14d, 287d, 0.06d, 1d, "roll", J.F0((_34) => (Val)(0d)), J.A())).Add(J.O(L42, "tind", SC_28, J.X(TIND_49, ref S[124]), J.Y(TIND_49, ref S[125]), J.Z(TIND_49, ref S[126]), 44d, 30d, 317d, 0.07d, 1d, true, "tind", tindH_115_v, J.A())).Add(J.O(L43, "tindN", J.X(TIND_49, ref S[127]), (J.Yn(TIND_49, ref S[128]) + 2d), (J.Zn(TIND_49, ref S[129]) - 253d), 8d, 14d, 319d, 0.06d, 1d, true, "tind", J.F0((_35) => (Val)(0d)), J.A())).Add(J.O(L43, "tindW", (J.Xn(TIND_49, ref S[130]) - 108d), (J.Yn(TIND_49, ref S[131]) + 2d), (J.Zn(TIND_49, ref S[132]) + 16d), 9d, 14d, 323d, 0.06d, 1d, true, "tind", J.F0((_36) => (Val)(0d)), J.A())).Add(J.O(L39, "trun", SC_28, J.X(TRUN_51, ref S[133]), J.Y(TRUN_51, ref S[134]), J.Z(TRUN_51, ref S[135]), 44d, 30d, 361d, 0.06d, 1d, "trun", trunH_113_v, J.A(J.A(J.A((-4d), 15.6d), J.A(0d, 13.2d), J.A(3d, 11.5d), J.A(12d, 6d)), J.A(J.A(0d, (-31d)), J.A(0d, (-44d))), J.A(J.A((-6d), (-12d)), J.A((-10d), (-11d)), J.A((-17d), (-8.4d)), J.A((-21d), (-4d)), J.A((-25d), 3d), J.A((-27d), 8.5d)), J.A(J.A((-17d), (-8.4d)), J.A((-22d), (-7.6d)), J.A((-28.5d), (-7d)), J.A((-33d), (-7.2d)), J.A((-44d), (-7d))), J.A(J.A((-28.5d), (-7d)), J.A((-31.5d), (-10.5d)), J.A((-34.5d), (-17d))), J.A(J.A(28d, 13.2d), J.A(28.2d, 15.6d), J.A(28.4d, 18.2d)), Lib.Array_from(J.O(L44, 13d), J.F2((_37, __407, k_408) => J.A((J.Xn(J.Get(TR_94, N.guard, ref S[136]), ref S[137]) + (Lib.Cos(((J.N(k_408) / 12d) * 6.2832d)) * J.Gn(TR_94, N.loopR, ref S[138]))), (J.Zn(J.Get(TR_94, N.guard, ref S[139]), ref S[140]) + (Lib.Sin(((J.N(k_408) / 12d) * 6.2832d)) * J.Gn(TR_94, N.loopR, ref S[141]))))))))).Add(J.O(L41, "trunN", J.X(TRUN_51, ref S[142]), (J.Yn(TRUN_51, ref S[143]) - 6d), (J.Zn(TRUN_51, ref S[144]) - 152d), 12d, 14d, 363d, 0.06d, 1d, "trun", J.F2((_38, x_409, z_410) => (Val)((0.2d * g_26(J.N(x_409), J.N(z_410), 5d)))), J.A())).Add(J.O(L39, "lode", SC_28, J.X(LODE_52, ref S[145]), J.Y(LODE_52, ref S[146]), J.Z(LODE_52, ref S[147]), 44d, 30d, 371d, 0.06d, 1d, "lode", lodeH_96_v, J.A())).Add(J.O(L41, "lodeN", J.X(LODE_52, ref S[148]), J.Y(LODE_52, ref S[149]), (J.Zn(LODE_52, ref S[150]) - 120d), 12d, 14d, 373d, 0.06d, 1d, "lode", J.F2((_39, x_411, z_412) => (Val)((0.3d * g_26(J.N(x_411), J.N(z_412), 5d)))), J.A())).Add(J.O(L39, "slip", SC_28, J.X(SLIP_57, ref S[151]), J.Y(SLIP_57, ref S[152]), J.Z(SLIP_57, ref S[153]), 44d, 30d, 383d, 0.05d, 1d, "slip", slipH_98_v, J.A())).Add(J.O(L41, "slipN", J.X(SLIP_57, ref S[154]), J.Add(J.Y(SLIP_57, ref S[155]), J.Get(SD_97, N.@base, ref S[156])), (J.Zn(SLIP_57, ref S[157]) - 94d), 10d, 14d, 389d, 0.05d, 1d, "slip", J.F2((_40, x_413, z_414) => (Val)((0.25d * g_26(J.N(x_413), J.N(z_414), 5d)))), J.A())).Add(J.O(L41, "slipS", (J.Xn(SLIP_57, ref S[158]) - 94d), J.Add(J.Add(J.Y(SLIP_57, ref S[159]), J.Get(SD_97, N.@base, ref S[160])), (Val)(9d)), J.Z(SLIP_57, ref S[161]), 6d, 24d, 397d, 0.04d, 1d, "slip", J.F0((_41) => (Val)(0d)), J.A())).Add(J.O(L41, "skiln", (J.Xn(SLIP_57, ref S[162]) + 112d), J.Y(SLIP_57, ref S[163]), (J.Zn(SLIP_57, ref S[164]) + 20d), 24d, 18d, 409d, 0.06d, 1d, "slip", J.F2((_42, x_415, z_416) => (Val)((0.3d * g_26(J.N(x_415), J.N(z_416), 7d)))), J.A())).Add(J.O(L41, "shoak", (J.Xn(SWAY_53, ref S[165]) + 112d), J.Y(SWAY_53, ref S[166]), (J.Zn(SWAY_53, ref S[167]) + 20d), 24d, 18d, 439d, 0.06d, 1d, "sway", J.F2((_43, x_417, z_418) => (Val)((0.3d * g_26(J.N(x_417), J.N(z_418), 7d)))), J.A())).Add(J.O(L39, "gliss", SC_28, J.X(GLISS_54, ref S[168]), J.Y(GLISS_54, ref S[169]), J.Z(GLISS_54, ref S[170]), 50d, 30d, 471d, 0.05d, 0d, "gliss", glissH_108_v, J.A(J.A(J.A(0d, 40d), J.A(0d, 26d))))).Add(J.O(L41, "glight", (J.Xn(GLISS_54, ref S[171]) + J.Xn(J.Get(GL_103, N.light, ref S[172]), ref S[173])), J.Add(J.Y(GLISS_54, ref S[174]), J.Get(GL_103, N.@base, ref S[175])), (J.Zn(GLISS_54, ref S[176]) + J.Zn(J.Get(GL_103, N.light, ref S[177]), ref S[178])), J.Get(J.Get(GL_103, N.light, ref S[179]), N.R, ref S[180]), 18d, 477d, 0.06d, 0d, "gliss", J.F0((_44) => (Val)(0d)), J.A())).Add(J.O(L41, "glissW", (J.Xn(GLISS_54, ref S[181]) - 200d), J.Add(J.Y(GLISS_54, ref S[182]), J.Get(GL_103, N.deck, ref S[183])), (J.Zn(GLISS_54, ref S[184]) - 38.5d), 10d, 16d, 473d, 0.05d, 0d, "gliss", J.F0((_45) => (Val)(0d)), J.A())).Add(J.O(L45, "mum", SC_28, J.X(MUM_55, ref S[185]), J.Y(MUM_55, ref S[186]), J.Z(MUM_55, ref S[187]), 44d, 30d, 461d, 0.05d, 1d, "mum", mumH_102_v, mumBare_101_v, J.A(J.A(J.A(0d, 38d), J.A(4d, 24d), J.A(6d, 16d)), J.A(J.A(6d, 16d), J.A(14d, 6d), J.A(21d, (-4d)), J.A(23.5d, (-6d))), J.A(J.A(6d, 16d), J.A((-2d), 0d), J.A((-3d), (-22d))), J.A(J.A(6d, 16d), J.A((-12d), 8d), J.A((-18d), 4d)), J.A(J.A(4d, 24d), J.A((-8d), 27d), J.A((-12d), 27d)), J.A(J.A(6d, 16d), J.A(14d, 24d), J.A(19d, 27d)), J.A(J.A((-12d), 8d), J.A((-18d), (-4d)), J.A((-22d), (-12d)))))).Add(J.O(L41, "mumW", (J.Xn(MUM_55, ref S[188]) - 132d), J.Add(J.Y(MUM_55, ref S[189]), J.Get(MF_99, N.@base, ref S[190])), (J.Zn(MUM_55, ref S[191]) + 4d), 10d, 16d, 463d, 0.05d, 1d, "mum", J.F2((_46, x_419, z_420) => (Val)((0.25d * g_26(J.N(x_419), J.N(z_420), 5d)))), J.A())).Add(J.O(L46, "mplay", (J.Xn(MUM_55, ref S[192]) + 124d), J.Add(J.Y(MUM_55, ref S[193]), J.Get(MF_99, N.@base, ref S[194])), (J.Zn(MUM_55, ref S[195]) + 12d), 24d, 18d, 467d, 0.06d, 1d, "mum", J.F2((_47, x_421, z_422) => (Val)((0.3d * g_26(J.N(x_421), J.N(z_422), 7d)))), J.F2((_48, x_423, z_424) => (Val)((Lib.Hypot(J.N(x_423), J.N(z_424)) < 21d))), J.A())).Add(J.O(L41, "sspin", (J.Xn(SPAN_56, ref S[196]) + 120d), J.Add(J.Y(SPAN_56, ref S[197]), J.Get(SP_109, N.@base, ref S[198])), (J.Zn(SPAN_56, ref S[199]) + 20d), 24d, 18d, 457d, 0.06d, 1d, "span", J.F2((_49, x_425, z_426) => (Val)((0.3d * g_26(J.N(x_425), J.N(z_426), 7d)))), J.A())).Add(J.O(L39, "span", SC_28, J.X(SPAN_56, ref S[200]), J.Y(SPAN_56, ref S[201]), J.Z(SPAN_56, ref S[202]), 44d, 30d, 449d, 0.05d, 1d, "span", spanH_110_v, J.A())).Add(J.O(L41, "spanN", J.X(SPAN_56, ref S[203]), (J.N(J.Add(J.Y(SPAN_56, ref S[204]), J.Get(SP_109, N.@base, ref S[205]))) - 13d), (J.Zn(SPAN_56, ref S[206]) - 150d), 8d, 30d, 451d, 0.04d, 1d, "span", J.F0((_50) => (Val)(0d)), J.A())).Add(J.O(L41, "spanP", (J.Xn(SPAN_56, ref S[207]) - 4d), (J.N(J.Add(J.Y(SPAN_56, ref S[208]), J.Get(SP_109, N.@base, ref S[209]))) - 12d), (J.Zn(SPAN_56, ref S[210]) - 184d), 5d, 36d, 453d, 0.03d, 0d, "span", J.F0((_51) => (Val)(0d)), J.A())).Add(J.O(L41, "spanW", (J.Xn(SPAN_56, ref S[211]) - 132d), J.Add(J.Y(SPAN_56, ref S[212]), J.Get(SP_109, N.@base, ref S[213])), (J.Zn(SPAN_56, ref S[214]) + 4d), 10d, 16d, 457d, 0.05d, 1d, "span", J.F2((_52, x_427, z_428) => (Val)((0.25d * g_26(J.N(x_427), J.N(z_428), 5d)))), J.A())).Add(J.O(L39, "sway", SC_28, J.X(SWAY_53, ref S[215]), J.Y(SWAY_53, ref S[216]), J.Z(SWAY_53, ref S[217]), 44d, 30d, 419d, 0.05d, 1d, "sway", swayH_112_v, J.A())).Add(J.O(L41, "swayN", J.X(SWAY_53, ref S[218]), J.Add(J.Add(J.Y(SWAY_53, ref S[219]), J.Get(SW_111, N.@base, ref S[220])), (Val)(12d)), (J.Zn(SWAY_53, ref S[221]) - 94d), 7d, 34d, 421d, 0.04d, 1d, "sway", J.F0((_53) => (Val)(0d)), J.A())).Add(J.O(L41, "swayW", (J.Xn(SWAY_53, ref S[222]) - 124d), J.Add(J.Y(SWAY_53, ref S[223]), J.Get(SW_111, N.@base, ref S[224])), J.Z(SWAY_53, ref S[225]), 10d, 14d, 431d, 0.05d, 1d, "sway", J.F2((_54, x_429, z_430) => (Val)((0.25d * g_26(J.N(x_429), J.N(z_430), 5d)))), J.A())).Add(J.O(L41, "swayP", (J.Xn(SWAY_53, ref S[226]) - 24d), J.Add(J.Y(SWAY_53, ref S[227]), J.Get(SW_111, N.@base, ref S[228])), (J.Zn(SWAY_53, ref S[229]) + 82d), 6d, 12d, 433d, 0.04d, 1d, "sway", J.F0((_55) => (Val)(0d)), J.A())).Add(J.O(L41, "slipW", (J.Xn(SLIP_57, ref S[230]) - 124d), J.Add(J.Y(SLIP_57, ref S[231]), J.Get(SD_97, N.@base, ref S[232])), J.Z(SLIP_57, ref S[233]), 10d, 14d, 401d, 0.05d, 1d, "slip", J.F2((_56, x_431, z_432) => (Val)((0.25d * g_26(J.N(x_431), J.N(z_432), 5d)))), J.A())).Add(J.O(L41, "lstar", (J.Xn(LODE_52, ref S[234]) + 112d), J.Y(LODE_52, ref S[235]), (J.Zn(LODE_52, ref S[236]) + 20d), 24d, 18d, 379d, 0.06d, 1d, "lode", J.F2((_57, x_433, z_434) => (Val)((0.3d * g_26(J.N(x_433), J.N(z_434), 6d)))), J.A())).Add(J.O(L41, "tround", (J.Xn(TRUN_51, ref S[237]) + 118d), J.Y(TRUN_51, ref S[238]), (J.Zn(TRUN_51, ref S[239]) + 24d), 24d, 18d, 367d, 0.06d, 1d, "trun", J.F2((_58, x_435, z_436) => (Val)((0.3d * g_26(J.N(x_435), J.N(z_436), 6d)))), J.A())).Add(J.O(L41, "trunW", (J.Xn(TRUN_51, ref S[240]) - 142d), (J.Yn(TRUN_51, ref S[241]) - 4d), (J.Zn(TRUN_51, ref S[242]) - 10d), 12d, 14d, 365d, 0.06d, 1d, "trun", J.F2((_59, x_437, z_438) => (Val)((0.2d * g_26(J.N(x_437), J.N(z_438), 5d)))), J.A())).Add(J.O(L39, "wool", SC_28, J.X(WOOL_50, ref S[243]), J.Y(WOOL_50, ref S[244]), J.Z(WOOL_50, ref S[245]), 44d, 30d, 351d, 0.06d, 1d, "wool", woolH_93_v, J.A())).Add(J.O(L41, "woolW", (J.Xn(WOOL_50, ref S[246]) - 150d), (J.Yn(WOOL_50, ref S[247]) + 1.5d), (J.Zn(WOOL_50, ref S[248]) + 8d), 12d, 14d, 353d, 0.06d, 1d, "wool", J.F2((_60, x_439, z_440) => (Val)((0.2d * g_26(J.N(x_439), J.N(z_440), 5d)))), J.A())).Add(J.O(L39, "weir", SC_28, J.X(WEIR_58, ref S[249]), J.Y(WEIR_58, ref S[250]), J.Z(WEIR_58, ref S[251]), 44d, 30d, 337d, 0.06d, 1d, "weir", weirH_114_v, Lib.Object_values(J.Get(WF_91, N.ch, ref S[252])))).Add(J.O(L41, "weirN", (J.Xn(WEIR_58, ref S[253]) + 10d), (J.Yn(WEIR_58, ref S[254]) + 2d), (J.Zn(WEIR_58, ref S[255]) - 104d), 7d, 16d, 339d, 0.05d, 1d, "weir", J.F0((_61) => (Val)(0d)), J.A())).Add(J.O(L41, "weirW", (J.Xn(WEIR_58, ref S[256]) - 128d), (J.Yn(WEIR_58, ref S[257]) + 1d), (J.Zn(WEIR_58, ref S[258]) - 6d), 11d, 14d, 341d, 0.06d, 1d, "weir", J.F2((_62, x_441, z_442) => (Val)((0.3d * g_26(J.N(x_441), J.N(z_442), 5d)))), J.A())).Add(J.O(L41, "wbarn", (J.Xn(WOOL_50, ref S[259]) + 116d), J.Y(WOOL_50, ref S[260]), (J.Zn(WOOL_50, ref S[261]) - 6d), 24d, 18d, 357d, 0.06d, 1d, "wool", J.F2((_63, x_443, z_444) => (Val)((0.3d * g_26(J.N(x_443), J.N(z_444), 6d)))), J.A())).Add(J.O(L41, "wstair", (J.Xn(WEIR_58, ref S[262]) + 116d), J.Y(WEIR_58, ref S[263]), (J.Zn(WEIR_58, ref S[264]) - 6d), 24d, 18d, 343d, 0.06d, 1d, "weir", J.F2((_64, x_445, z_446) => (Val)((0.3d * g_26(J.N(x_445), J.N(z_446), 6d)))), J.A())).Add(J.O(L43, "tgran", (J.Xn(TIND_49, ref S[265]) + 114d), J.Y(TIND_49, ref S[266]), (J.Zn(TIND_49, ref S[267]) - 6d), 26d, 18d, 331d, 0.06d, 1d, true, "tind", J.F2((_65, x_447, z_448) => (Val)((0.3d * g_26(J.N(x_447), J.N(z_448), 6d)))), J.A())).Add(J.O(L45, "year", SC_28, J.X(YEAR_48, ref S[268]), J.Y(YEAR_48, ref S[269]), J.Z(YEAR_48, ref S[270]), 44d, 30d, 307d, 0.07d, 1d, "year", yearH_88_v, yearWet_89_v, J.A())).Add(J.O(L41, "yearW", (J.Xn(YEAR_48, ref S[271]) - 180d), (J.Yn(YEAR_48, ref S[272]) + 5d), J.Z(YEAR_48, ref S[273]), 10d, 14d, 311d, 0.07d, 1d, "year", J.F0((_66) => (Val)(0d)), J.A())).Add(J.O(L41, "yalm", (J.Xn(YEAR_48, ref S[274]) + 122d), J.Y(YEAR_48, ref S[275]), (J.Zn(YEAR_48, ref S[276]) + 14d), 26d, 18d, 313d, 0.06d, 1d, "year", J.F2((_67, x_449, z_450) => (Val)((0.25d * g_26(J.N(x_449), J.N(z_450), 5d)))), J.A())).Add(J.O(L41, "rgyre", (J.Xn(RING_47, ref S[277]) + 112d), J.Y(RING_47, ref S[278]), (J.Zn(RING_47, ref S[279]) + 12d), 22d, 18d, 301d, 0.06d, 1d, "ring", J.F2((_68, x_451, z_452) => (Val)((0.25d * g_26(J.N(x_451), J.N(z_452), 5d)))), J.A())).Add(J.O(L41, "rmill", (J.Xn(ROLL_46, ref S[280]) + 106d), J.Y(ROLL_46, ref S[281]), (J.Zn(ROLL_46, ref S[282]) - 26d), 22d, 18d, 289d, 0.06d, 1d, "roll", J.F2((_69, x_453, z_454) => (Val)((0.25d * g_26(J.N(x_453), J.N(z_454), 5d)))), J.A())).Add(J.O(L41, "tscale", (J.Xn(TEE_59, ref S[283]) + 96d), J.Y(TEE_59, ref S[284]), (J.Zn(TEE_59, ref S[285]) + 8d), 13d, 16d, 281d, 0.08d, 0d, "tee", J.F2((_70, x_455, z_456) => (Val)((0.25d * g_26(J.N(x_455), J.N(z_456), 5d)))), J.A())).Add(J.O(L41, "teeW", (J.Xn(TEE_59, ref S[286]) - 104d), (J.Yn(TEE_59, ref S[287]) + 6d), J.Z(TEE_59, ref S[288]), 10d, 14d, 277d, 0.08d, 1d, "tee", J.F2((_71, x_457, z_458) => (Val)((0.3d * g_26(J.N(x_457), J.N(z_458), 4d)))), J.A())).Add(J.O(L41, "bubW", (J.Xn(BUB_60, ref S[289]) - 98d), (J.Yn(BUB_60, ref S[290]) + 12d), J.Z(BUB_60, ref S[291]), 9d, 14d, 257d, 0.1d, 0d, "bub", J.F2((_72, x_459, z_460) => (Val)((0.4d * g_26(J.N(x_459), J.N(z_460), 4d)))), J.A())).Add(J.O(L41, "bbell", (J.Xn(BUB_60, ref S[292]) + 96d), J.Y(BUB_60, ref S[293]), (J.Zn(BUB_60, ref S[294]) - 8d), 13d, 16d, 263d, 0.08d, 0d, "bub", J.F2((_73, x_461, z_462) => (Val)((0.25d * g_26(J.N(x_461), J.N(z_462), 5d)))), J.A())).Add(J.O(L41, "cspore", (J.Xn(CAP_61, ref S[295]) + 96d), J.Y(CAP_61, ref S[296]), (J.Zn(CAP_61, ref S[297]) + 8d), 13d, 16d, 241d, 0.08d, 0d, "cap", J.F2((_74, x_463, z_464) => (Val)((0.25d * g_26(J.N(x_463), J.N(z_464), 5d)))), J.A())).Add(J.O(L41, "pkal", (J.Xn(PRISM_63, ref S[298]) + 100d), J.Y(PRISM_63, ref S[299]), (J.Zn(PRISM_63, ref S[300]) + 10d), 13d, 16d, 97d, 0.08d, 0d, "prism", J.F2((_75, x_465, z_466) => (Val)((0.25d * g_26(J.N(x_465), J.N(z_466), 5d)))), J.A())).Add(J.O(L41, "prismW", (J.Xn(PRISM_63, ref S[301]) - 126d), (J.Yn(PRISM_63, ref S[302]) + 3d), (J.Zn(PRISM_63, ref S[303]) + 2d), 8d, 14d, 193d, 0.1d, 0d, "prism", J.F2((_76, x_467, z_468) => (Val)((0.5d * g_26(J.N(x_467), J.N(z_468), 4d)))), J.A())).Add(J.O(L41, "stormW", (J.Xn(STORM_45, ref S[304]) - 118d), (J.Yn(STORM_45, ref S[305]) + 8d), (J.Zn(STORM_45, ref S[306]) + 6d), 8d, 14d, 183d, 0.1d, 0d, "storm", J.F2((_77, x_469, z_470) => (Val)((0.6d * g_26(J.N(x_469), J.N(z_470), 4d)))), J.A())).Add(J.O(L39, "dune", SC_28, J.X(DUNE_43, ref S[307]), J.Y(DUNE_43, ref S[308]), J.Z(DUNE_43, ref S[309]), 44d, 28d, 161d, 0.06d, 0d, "dune", J.F2((_78, x_471, z_472) => { double flat_473 = 0d;
{ Arr t4 = J.It(DPITS_44); for (int it4 = 0; it4 < t4.n; it4++) { Val q_475 = t4.a[it4];
{ _ = (flat_473 = Lib.Max(flat_473, (1d - sstep_27(J.Gn(q_475, N.r, ref S[310]), (J.Gn(q_475, N.r, ref S[311]) + 3d), Lib.Hypot((J.N(x_471) - J.Xn(q_475, ref S[312])), (J.N(z_472) - J.Zn(q_475, ref S[313])))))));
} } }
double ridge_474 = ((Lib.Sin(((J.N(x_471) * 0.16d) + (Lib.Sin((J.N(z_472) * 0.09d)) * 1.6d))) * 0.9d) + ((fbm_25(((J.N(x_471) * 0.05d) + 9d), ((J.N(z_472) * 0.05d) + 30d)) - 0.5d) * 2d));
return (Val)(((((ridge_474 + (0.6d * sstep_27(32d, 42d, Lib.Hypot(J.N(x_471), J.N(z_472))))) * (1d - flat_473)) - (0.3d * flat_473)) + (1.2d * g_26(J.N(x_471), J.N(z_472), 5d))));
}), J.A())).Add(J.O(L39, "bloom", SC_28, J.X(BLOOM_38, ref S[314]), J.Y(BLOOM_38, ref S[315]), J.Z(BLOOM_38, ref S[316]), 44d, 30d, 141d, 0.07d, 1d, "bloom", J.F2((_79, x_476, z_477) => { double flat_478 = 0d;
{ Arr t5 = J.It(BMESAS_39); for (int it5 = 0; it5 < t5.n; it5++) { Val m_479 = t5.a[it5];
{ _ = (flat_478 = Lib.Max(flat_478, (1d - sstep_27(7d, 11d, Lib.Hypot((J.N(x_476) - J.Xn(m_479, ref S[317])), (J.N(z_477) - J.Zn(m_479, ref S[318])))))));
} } }
return (Val)((((((fbm_25(((J.N(x_476) * 0.07d) + 3d), ((J.N(z_477) * 0.07d) + 41d)) - 0.5d) * 3.2d) + (1.4d * sstep_27(30d, 40d, Lib.Hypot(J.N(x_476), J.N(z_477))))) * (1d - flat_478)) + (1.6d * g_26(J.N(x_476), J.N(z_477), 5d))));
}), J.A(J.A(J.A(0d, 42d), J.A(0d, 6d)), J.A(J.A(0d, (-6d)), J.A(0d, (-18d))), J.A(J.A((-5d), 2d), J.A((-17d), 4d)), J.A(J.A(5d, 2d), J.A(17d, 4d))))).Add(J.O(L39, "moon", SC_28, J.X(MOON_40, ref S[319]), J.Y(MOON_40, ref S[320]), J.Z(MOON_40, ref S[321]), 26d, 26d, 151d, 0.05d, 0d, "moon", J.F2((_80, x_480, z_481) => (Val)((((((fbm_25(((J.N(x_480) * 0.09d) + 17d), ((J.N(z_481) * 0.09d) + 2d)) - 0.5d) * 1.6d) + (1.2d * g_26(J.N(x_480), J.N(z_481), 4d))) - (0.8d * g_26((J.N(x_480) - 10d), J.N(J.Add(z_481, (Val)(8d))), 3d))) - (0.8d * g_26(J.N(J.Add(x_480, (Val)(12d))), (J.N(z_481) - 6d), 2.6d))))), J.A(J.A(J.A(0d, 24d), J.A(0d, 5d))))).AddAll(J.M(MOON_ISLETS_41, N.map, ref S[322], J.F2((_81, m_482, k_483) => J.O(L41, J.Get(m_482, N.id, ref S[323]), (J.Xn(MOON_40, ref S[324]) + (J.Gn(m_482, N.dx, ref S[325]) * 98d)), ((J.Yn(MOON_40, ref S[326]) + 2d) + (J.N(k_483) * 1.5d)), (J.Zn(MOON_40, ref S[327]) + (J.Gn(m_482, N.dz, ref S[328]) * 98d)), 9d, 14d, J.Add((Val)(152d), k_483), 0.12d, 0d, "moon", J.F2((_82, x_484, z_485) => (Val)((0.6d * g_26(J.N(x_484), J.N(z_485), 4d)))), J.A())))).Add(J.O(L41, "ctower", (J.Xn(CLOCK_36, ref S[329]) + 118d), (J.Yn(CLOCK_36, ref S[330]) + 4d), (J.Zn(CLOCK_36, ref S[331]) + 12d), 11d, 16d, 84d, 0.08d, 0d, "clock", J.F2((_83, x_486, z_487) => (Val)((0.3d * g_26(J.N(x_486), J.N(z_487), 5d)))), J.A())).Add(J.O(L41, "clockisle", J.X(CLOCK_36, ref S[332]), J.Y(CLOCK_36, ref S[333]), (((J.Zn(CLOCK_36, ref S[334]) + (J.Zn(CPIVOT_72, ref S[335]) * SC_28)) - J.N(J.Get(CPIVOT_72, N.arm, ref S[336]))) - 7.6d), 8d, 12d, 82d, 0.1d, 0d, "clock", J.F2((_84, x_488, z_489) => (Val)((0.3d * g_26(J.N(x_488), J.N(z_489), 4d)))), J.A())).Add(J.O(L41, "stower", (J.Xn(STORM_45, ref S[337]) + 8d), J.Y(STORM_45, ref S[338]), (J.Zn(STORM_45, ref S[339]) + 98d), 13d, 16d, 89d, 0.08d, 0d, "storm", J.F2((_85, x_490, z_491) => (Val)((0.25d * g_26(J.N(x_490), J.N(z_491), 5d)))), J.A())).Add(J.O(L41, "dpyr", (J.Xn(DUNE_43, ref S[340]) - 98d), (J.Yn(DUNE_43, ref S[341]) + 2d), (J.Zn(DUNE_43, ref S[342]) + 12d), 14d, 16d, 87d, 0.06d, 0d, "dune", J.F2((_86, x_492, z_493) => (Val)((0.25d * g_26(J.N(x_492), J.N(z_493), 5d)))), J.A())).Add(J.O(L41, "bkeep", (J.Xn(BLOOM_38, ref S[343]) + 10d), (J.Yn(BLOOM_38, ref S[344]) + 2d), (J.Zn(BLOOM_38, ref S[345]) + 96d), 12d, 16d, 81d, 0.08d, 0d, "bloom", J.F2((_87, x_494, z_495) => (Val)((0.3d * g_26(J.N(x_494), J.N(z_495), 5d)))), J.A())).Add(J.O(L41, "tgrotto", (J.Xn(TIDE_67, ref S[346]) + 96d), (J.Yn(TIDE_67, ref S[347]) + 2d), (J.Zn(TIDE_67, ref S[348]) + 30d), 12d, 16d, 77d, 0.08d, 0d, "tide", J.F2((_88, x_496, z_497) => (Val)((0.3d * g_26(J.N(x_496), J.N(z_497), 5d)))), J.A())).Add(J.O(L41, "rvault", (J.Xn(RIME_35, ref S[349]) - 74d), J.Y(RIME_35, ref S[350]), (J.Zn(RIME_35, ref S[351]) - 74d), 12d, 16d, 72d, 0.08d, 0d, "rime", J.F2((_89, x_498, z_499) => (Val)((0.3d * g_26(J.N(x_498), J.N(z_499), 5d)))), J.A())).Add(J.O(L41, "cforge", (J.Xn(CINDER_30, ref S[352]) + 66d), (J.Yn(CINDER_30, ref S[353]) + 2d), (J.Zn(CINDER_30, ref S[354]) + 66d), 12d, 16d, 65d, 0.08d, 0d, "cinder", J.F2((_90, x_500, z_501) => (Val)((0.3d * g_26(J.N(x_500), J.N(z_501), 5d)))), J.A())).Add(J.O(L39, "cspout", SC_28, J.X(CSPOUT_31, ref S[355]), J.Y(CSPOUT_31, ref S[356]), J.Z(CSPOUT_31, ref S[357]), 38d, 30d, 62d, 0.1d, 0d, "cinder", J.F2((_91, x_502, z_503) => (Val)((((((fbm_25(((J.N(x_502) * 0.07d) + 21d), ((J.N(z_503) * 0.07d) + 2d)) - 0.5d) * 2.2d) + (1.6d * sstep_27(9d, 4d, Lib.Hypot(J.N(J.Add(x_502, (Val)(4d))), J.N(z_503))))) + (5d * g_26(J.N(J.Add(x_502, (Val)(30d))), (J.N(z_503) - 18d), 6d))) + (3d * g_26((J.N(x_502) - 4d), J.N(J.Add(z_503, (Val)(32d))), 7d))))), J.A(J.A(J.A(38d, 0d), J.A(26d, 2d), J.A(12d, 0d), J.A((-4d), 0d)), J.A(J.A(12d, 0d), J.A(8d, (-12d))), J.A(J.A((-4d), 0d), J.A((-14d), 8d)), J.A(J.A(12d, 0d), J.A(14d, 12d))))).Add(J.O(L47, "craft", SC_28, J.X(CRAFT_32, ref S[358]), J.Y(CRAFT_32, ref S[359]), J.Z(CRAFT_32, ref S[360]), 42d, 30d, 63d, 0.09d, 0d, "cinder", 22d, J.F2((_92, x_504, z_505) => { double d_506 = Lib.Hypot(J.N(x_504), J.N(z_505));
return (Val)(((((((fbm_25(((J.N(x_504) * 0.06d) + 31d), ((J.N(z_505) * 0.06d) + 7d)) - 0.5d) * 2d) * sstep_27(19d, 25d, d_506)) - (4.5d * sstep_27(24d, 20d, d_506))) + (3d * g_26((J.N(x_504) - 26d), J.N(J.Add(z_505, (Val)(24d))), 7d))) + (2.5d * g_26(J.N(J.Add(x_504, (Val)(4d))), (J.N(z_505) - 33d), 6d))));
}), J.A(J.A(J.A((-42d), 0d), J.A((-32d), 2d), J.A((-26d), 0d)), J.A(J.A((-26d), 0d), J.A((-20d), (-16d)), J.A((-6d), (-27d)), J.A(0d, (-30d))), J.A(J.A((-26d), 0d), J.A((-22d), 14d), J.A((-10d), 26d))))).Add(J.O(L39, "chollow", SC_28, J.X(CHOLLOW_33, ref S[361]), J.Y(CHOLLOW_33, ref S[362]), J.Z(CHOLLOW_33, ref S[363]), 38d, 30d, 64d, 0.1d, 0d, "cinder", J.F2((_93, x_507, z_508) => { double d_509 = Lib.Hypot(J.N(x_507), J.N(z_508));
return (Val)(((((fbm_25(((J.N(x_507) * 0.07d) + 41d), ((J.N(z_508) * 0.07d) + 9d)) - 0.5d) * 2.4d) + ((5d * sstep_27(20d, 32d, d_509)) * (0.6d + (0.4d * Lib.Sin((Lib.Atan2(J.N(z_508), J.N(x_507)) * 3d)))))) + (1.4d * sstep_27(7d, 3d, d_509))));
}), J.A(J.A(J.A(0d, 38d), J.A(2d, 26d), J.A(0d, 12d), J.A(0d, 4d)), J.A(J.A(0d, 12d), J.A((-16d), 6d), J.A((-22d), (-8d))), J.A(J.A(0d, 12d), J.A(16d, 4d), J.A(22d, (-10d))), J.A(J.A(0d, 4d), J.A(0d, (-22d)))))).Add(J.O(L37, "ledge", ((J.Xn(MIST_76, ref S[364]) + (14.6d * SC_28)) + 12.4d), (J.Yn(MIST_76, ref S[365]) + 12.6d), ((J.Zn(MIST_76, ref S[366]) - (24.6d * SC_28)) - 0.4d), 6.5d, 7d, 8d, 0.1d, 1d, J.F2((_94, x_510, z_511) => (Val)((0.5d * g_26(J.N(x_510), J.N(z_511), 3d)))), J.A()));
ROADS_117 = J.A();
{ Arr t6 = (kept224 ??= J.It(J.A(J.A("main", "mist", 1d), J.A("home", "gale", (-1d)), J.A("home", "dusk", 1d), J.A("mist", "hush", 1d), J.A("cinder", "cspout", 1d), J.A("cinder", "craft", (-1d)), J.A("cinder", "chollow", 1d)))); for (int it6 = 0; it6 < t6.n; it6++) { Val from_512 = J.At(t6.a[it6], 0d);
Val to_513 = J.At(t6.a[it6], 1d);
Val side_514 = J.At(t6.a[it6], 2d);
{ Val A_515 = J.M(ISLANDS_116, N.find, ref S[367], J.F1((_95, i_528) => (Val)(J.Eq(J.Get(i_528, N.id, ref S[368]), from_512))));
Val D_516 = J.M(ISLANDS_116, N.find, ref S[369], J.F1((_96, i_529) => (Val)(J.Eq(J.Get(i_529, N.id, ref S[370]), to_513))));
double dx_517 = (J.Gn(D_516, N.cx, ref S[371]) - J.Gn(A_515, N.cx, ref S[372]));
double dz_518 = (J.Gn(D_516, N.cz, ref S[373]) - J.Gn(A_515, N.cz, ref S[374]));
double L0_519 = Lib.Hypot(dx_517, dz_518);
double ux_520 = (dx_517 / L0_519);
double uz_521 = (dz_518 / L0_519);
double vx_522 = ((-uz_521) * J.N(side_514));
double vz_523 = (ux_520 * J.N(side_514));
double a_524 = ((J.N(J.Get(A_515, N.R, ref S[375])) * J.N((J.T(out Val t7, J.Get(A_515, N.S, ref S[376])) ? t7 : (Val)(1d)))) + 2d);
double L_525 = (((L0_519 - (J.N(J.Get(D_516, N.R, ref S[377])) * J.N((J.T(out Val t8, J.Get(D_516, N.S, ref S[378])) ? t8 : (Val)(1d))))) - 2d) - a_524);
double n_526 = Lib.Max(2d, (Math.Ceiling(((L_525 - 44d) / 38d)) + 1d));
Val road_527 = J.O(L48, from_512, to_513, J.A());
{ double k_530 = 0d;
for (; (k_530 < n_526); k_530++) { { double t_531 = ((a_524 + 22d) + (((L_525 - 44d) * k_530) / (n_526 - 1d)));
double off_532 = (12d + ((k_530 % 2d) * 7d));
double y_533 = (((J.Gn(A_515, N.cy, ref S[379]) - 7d) + (((J.Gn(D_516, N.cy, ref S[380]) - J.Gn(A_515, N.cy, ref S[381])) * k_530) / (n_526 - 1d))) + (((k_530 > 0d) && (k_530 < (n_526 - 1d))) ? 2d : 0d));
Val isl_534 = (Val)J.O0().Put(N.id, string.Concat("road-", J.S(to_513), "-", J.S(k_530))).Put(N.cx, ((J.Gn(A_515, N.cx, ref S[382]) + (ux_520 * t_531)) + (vx_522 * off_532))).Put(N.cy, y_533).Put(N.cz, ((J.Gn(A_515, N.cz, ref S[383]) + (uz_521 * t_531)) + (vz_523 * off_532))).Put(N.R, 5.2d).Put(N.depth, 6d).Put(N.seed, ((40d + (J.Len(ROADS_117) * 10d)) + k_530)).Put(N.wob, 0.12d).Put(N.grass, 1d).Put(N.h, J.F2((_97, x_535, z_536) => (Val)((0.35d * g_26(J.N(x_535), J.N(z_536), 3d))))).Put(N.paths, J.A()).Put(N.road, to_513).Spread((J.Eq(from_512, (Val)("cinder")) ? J.O(L49, 0d, "cinder") : (Val)J.O0()));
_ = J.M(ISLANDS_116, N.push, ref S[384], isl_534);
_ = J.M(J.Get(road_527, N.islets, ref S[385]), N.push, ref S[386], isl_534);
} } }
_ = J.M(ROADS_117, N.push, ref S[387], road_527);
} } }
byId_118 = Lib.Object_fromEntries(J.M(ISLANDS_116, N.map, ref S[388], J.F1((_98, i_537) => J.A(J.Get(i_537, N.id, ref S[389]), i_537))));
REGION_119 = J.O(L50, "gliss", "gliss", "gliss", "mum", "mum", "mum", "span", "span", "span", "span", "span", "sway", "sway", "sway", "sway", "sway", "slip", "slip", "slip", "slip", "slip", "lode", "lode", "lode", "trun", "trun", "trun", "trun", "wool", "wool", "wool", "weir", "weir", "weir", "weir", "tind", "tind", "tind", "tind", "year", "year", "year", "ring", "ring", "ring", "roll", "roll", "roll", "tee", "tee", "tee", "bub", "bub", "bub", "cap", "cap", "cap", "echo", "prism", "prism", "prism", "storm", "dune", "bloom", "tide", "rime", "cinder", "clock", "storm", "storm", "spire", "dune", "moon", "moon", "moon", "moon", "bloom", "sun", "home", "tide", "clock", "clock", "rime", "cinder", "cspout", "craft", "chollow", "home", "main", "main", "main", "main", "main", "mist", "mist", "hush", "hush", "hush", "hush", "hush", "arena", "gale", "gale", "gale", "gale", "dusk");
{ Arr t9 = J.It(ROADS_117); for (int it9 = 0; it9 < t9.n; it9++) { Val r_538 = t9.a[it9];
{ { Arr t10 = J.It(J.Get(r_538, N.islets, ref S[390])); for (int it10 = 0; it10 < t10.n; it10++) { Val i_539 = t10.a[it10];
{ _ = J.SetK(REGION_119, J.Get(i_539, N.id, ref S[391]), ("road-" + J.S(J.Get(r_538, N.to, ref S[392]))));
} } }
} } }
LEVELS_121 = (Val)J.A0().Add("home").Add("main").Add("mist").Add("gale").Add("dusk").Add("hush").Add("cinder").Add("cspout").Add("craft").Add("chollow").Add("rime").Add("clock").Add("tide").Add("bloom").Add("moon").Add("dune").Add("storm").Add("prism").Add("echo").Add("cap").Add("bub").Add("tee").Add("roll").Add("ring").Add("year").Add("tind").Add("weir").Add("wool").Add("trun").Add("lode").Add("slip").Add("sway").Add("span").Add("mum").Add("gliss").Add("spire").Add("sun").AddAll(J.M(ROADS_117, N.map, ref S[393], J.F1((_99, r_542) => (Val)(("road-" + J.S(J.Get(r_542, N.to, ref S[394])))))));
CELL_128 = 64d;
NONE_129 = J.A();
near_130 = Val.Null;
LANES_139 = J.A(J.A(MIST_76, J.O(L1, 0d, 0d)), J.A(HUSH_77, J.O(L1, 0d, 0d)), J.A(GALE_78, J.O(L1, 0d, 0d)), J.A(DUSK_79, J.O(L1, 0d, 0d)), J.A(MAIN_29, J.O(L1, 0d, 0d)));
colliders_141 = J.A();
ramps_142 = J.A();
PAL_145 = (Val)J.O0().Put(N.autumnGrass, (Val)new Three.Color(12622389d)).Put(N.glissSnow, C_144(14673646d)).Put(N.glissShade, C_144(11451596d)).Put(N.glissIce, C_144(7908560d)).Put(N.glissRock, C_144(6976644d)).Put(N.glissDark, C_144(4081238d)).Put(N.mumGrass, C_144(8298592d)).Put(N.mumClover, C_144(10531946d)).Put(N.mumFlag, C_144(10128504d)).Put(N.mumDark, C_144(4735022d)).Put(N.spanTurf, C_144(9083498d)).Put(N.spanHeather, C_144(9071226d)).Put(N.spanStone, C_144(9077880d)).Put(N.spanDark, C_144(4604476d)).Put(N.swayMoss, C_144(5932100d)).Put(N.swayLoam, C_144(5128240d)).Put(N.swayLeaf, C_144(9072190d)).Put(N.swayDark, C_144(3028518d)).Put(N.slipClay, C_144(11573886d)).Put(N.slipOchre, C_144(12883034d)).Put(N.slipGrey, C_144(9079430d)).Put(N.slipDark, C_144(4865590d)).Put(N.slipGrass, C_144(10135146d)).Put(N.lodeHeath, C_144(8293492d)).Put(N.lodeSlate, C_144(7107202d)).Put(N.lodeRust, C_144(9068108d)).Put(N.lodeDark, C_144(3817034d)).Put(N.trunGrass, C_144(11055204d)).Put(N.trunGravel, C_144(11575434d)).Put(N.trunRust, C_144(10119752d)).Put(N.trunDark, C_144(4867136d)).Put(N.woolGrass, C_144(8830050d)).Put(N.woolHeath, C_144(10783408d)).Put(N.woolStone, C_144(11051670d)).Put(N.woolDark, C_144(5921360d)).Put(N.weirGrass, C_144(6989912d)).Put(N.weirMoss, C_144(4885082d)).Put(N.weirStone, C_144(9080968d)).Put(N.weirDark, C_144(4871248d)).Put(N.tindGrass, C_144(11046986d)).Put(N.tindRust, C_144(9071162d)).Put(N.tindRock, C_144(8022618d)).Put(N.tindDark, C_144(4076074d)).Put(N.yearGrass, C_144(6986328d)).Put(N.yearMoss, C_144(11053160d)).Put(N.yearStone, C_144(10129536d)).Put(N.yearDark, C_144(5918792d)).Put(N.ringGrass, C_144(6982254d)).Put(N.ringMoss, C_144(10135658d)).Put(N.ringStone, C_144(9079456d)).Put(N.ringDark, C_144(4737626d)).Put(N.rollGrass, C_144(8030808d)).Put(N.rollHeath, C_144(9071238d)).Put(N.rollRock, C_144(9341050d)).Put(N.rollDark, C_144(5131332d)).Put(N.teeGrass, C_144(9085000d)).Put(N.teeGold, C_144(14202976d)).Put(N.teeClay, C_144(12089422d)).Put(N.teeDark, C_144(5925428d)).Put(N.bubSand, C_144(14208176d)).Put(N.bubCoral, C_144(14715530d)).Put(N.bubTeal, C_144(4889248d)).Put(N.capMoss, C_144(4876878d)).Put(N.capDark, C_144(3030582d)).Put(N.capLilac, C_144(9071258d)).Put(N.sage, C_144(8034950d)).Put(N.sageD, C_144(5139034d)).Put(N.mistStone, C_144(12108992d)).Put(N.amethyst, C_144(8022682d)).Put(N.amethystD, C_144(5128816d)).Put(N.prismTeal, C_144(5941416d)).Put(N.slate, C_144(6976644d)).Put(N.slateDark, C_144(4870754d)).Put(N.stormMoss, C_144(4880986d)).Put(N.sand, C_144(14201978d)).Put(N.sandDark, C_144(11569752d)).Put(N.moonDust, C_144(8290962d)).Put(N.moonDark, C_144(4869730d)).Put(N.moonPale, C_144(11054268d)).Put(N.jungle, C_144(4168250d)).Put(N.jungleB, C_144(2914880d)).Put(N.earth, C_144(10119738d)).Put(N.sunStone, C_144(12092490d)).Put(N.sunVein, C_144(10115626d)).Put(N.sunPath, C_144(14465152d)).Put(N.grassA, C_144(6270524d)).Put(N.grassB, C_144(9424458d)).Put(N.grassC, C_144(4166992d)).Put(N.path, C_144(14268796d)).Put(N.sand, C_144(15128224d)).Put(N.rock, C_144(9273208d)).Put(N.rockDark, C_144(5984608d)).Put(N.rockWarm, C_144(11569770d)).Put(N.flower, C_144(15911244d)).Put(N.mud, C_144(11048826d)).Put(N.reed, C_144(5216874d)).Put(N.basalt, C_144(4866640d)).Put(N.basaltDark, C_144(3024948d)).Put(N.glass, C_144(6970000d)).Put(N.ash, C_144(10128000d)).Put(N.snow, C_144(15660026d)).Put(N.snowShade, C_144(12899046d)).Put(N.iceRock, C_144(6714252d)).Put(N.frostPath, C_144(11452374d)).Put(N.lakeIce, C_144(9417424d)).Put(N.wetSand, C_144(11049072d)).Put(N.seabed, C_144(5208696d)).Put(N.shoreRock, C_144(8026754d)).Put(N.weed, C_144(4160082d)).Put(N.moss, C_144(7311162d)).Put(N.mossDark, C_144(5007916d)).Put(N.bark, C_144(6965808d)).Put(N.brass, C_144(13146696d));
tmpC_147 = (Val)new Three.Color();
FOREST_149 = J.O(L51, J.O(L52, M_flora.SUMMER_26, M_flora.EVERGREEN_25, 5d), J.O(L52, M_flora.AUTUMN_24, M_flora.EVERGREEN_25, 5d), J.O(L52, J.A(5216882d, 5941380d, 7319690d, 9224346d), J.A(3107418d, 3832422d), 3d), J.O(L52, J.A(11057226d, 9416784d, 13678672d), J.A(4160080d, 4883800d, 5933648d), 2d), J.O(L52, J.A(12611752d, 14190768d, 10119352d, 14721192d), J.A(4872838d, 5921418d), 5d), J.O(L52, J.A(15778000d, 15257824d, 14201048d), J.A(5925504d, 6977680d), 3d));
GROUND_OF_150 = J.O(L53, "sand", "sand", "snow", "snow", "rock", "rock", "rock", "rock", "dust");
FULL_151 = Lib.New_Set(J.A("home", "keep", "main", "perch", "step1", "step2", "crown"));
world_156 = J.O(L54, Val.Null, Val.Null, Val.Null, J.A(), J.A());
FA_157 = J.O(L55, 0d, 0d, 0d, 0d, 0d);
return default(Val);
}
public static Val rng_19(double seed_166) { double a_167 = default(double);
a_167 = (double)((uint)J.I(seed_166) >> (J.I(0d) & 31));
return J.F0((_101) => { _ = (a_167 = (double)(J.I(a_167) | J.I(0d)));
_ = (a_167 = (double)(J.I((a_167 + 1831565813d)) | J.I(0d)));
double t_168 = Lib.Imul((double)(J.I(a_167) ^ J.I((double)((uint)J.I(a_167) >> (J.I(15d) & 31)))), (double)(J.I(1d) | J.I(a_167)));
_ = (t_168 = (double)(J.I((t_168 + Lib.Imul((double)(J.I(t_168) ^ J.I((double)((uint)J.I(t_168) >> (J.I(7d) & 31)))), (double)(J.I(61d) | J.I(t_168))))) ^ J.I(t_168)));
return (Val)(((double)((uint)J.I((double)(J.I(t_168) ^ J.I((double)((uint)J.I(t_168) >> (J.I(14d) & 31))))) >> (J.I(0d) & 31)) / 4294967296d));
});
}
public static Val hash2_23(double x_169, double z_170) { double k_171 = (double)(J.I((double)((uint)J.I((double)(J.I(Lib.Imul(x_169, 73856093d)) ^ J.I(Lib.Imul(z_170, 19349663d)))) >> (J.I(7d) & 31))) & J.I(16383d));
if ((J.Eq(J.At(HX_20, k_171), (Val)(x_169)) && J.Eq(J.At(HZ_21, k_171), (Val)(z_170)))) { return J.At(HV_22, k_171);
}
double s_172 = (Lib.Sin(((x_169 * 127.1d) + (z_170 * 311.7d))) * 43758.5453d);
_ = J.SetK(HX_20, k_171, x_169);
_ = J.SetK(HZ_21, k_171, z_170);
return J.SetK(HV_22, k_171, (s_172 - Math.Floor(s_172)));
}
public static Val vnoise_24(double x_173, double z_174) { double xi_175 = Math.Floor(x_173);
double zi_176 = Math.Floor(z_174);
double fx_177 = (x_173 - xi_175);
double fz_178 = (z_174 - zi_176);
_ = (fx_177 = ((fx_177 * fx_177) * (3d - (2d * fx_177))));
_ = (fz_178 = ((fz_178 * fz_178) * (3d - (2d * fz_178))));
Val a_179 = hash2_23(xi_175, zi_176);
Val b_180 = hash2_23((xi_175 + 1d), zi_176);
Val c_181 = hash2_23(xi_175, (zi_176 + 1d));
Val d_182 = hash2_23((xi_175 + 1d), (zi_176 + 1d));
return J.Add(J.Add(J.Add(a_179, (Val)(((J.N(b_180) - J.N(a_179)) * fx_177))), (Val)(((J.N(c_181) - J.N(a_179)) * fz_178))), (Val)(((J.N(J.Add((Val)(((J.N(a_179) - J.N(b_180)) - J.N(c_181))), d_182)) * fx_177) * fz_178)));
}
public static double fbm_25(double x_183, double z_184) { double v_185 = 0d;
double a_186 = 0.5d;
{ double i_187 = 0d;
for (; (i_187 < 4d); i_187++) { { _ = (v_185 += (a_186 * J.N(vnoise_24(x_183, z_184))));
_ = (x_183 = ((x_183 * 2.03d) + 7.1d));
_ = (z_184 = ((z_184 * 2.03d) + 3.7d));
_ = (a_186 = (a_186 * 0.5d));
} } }
return v_185;
}
public static double g_26(double dx_188, double dz_189, double s_190) => Math.Exp(((-((dx_188 * dx_188) + (dz_189 * dz_189))) / ((2d * s_190) * s_190)));
public static double sstep_27(double a_191, double b_192, double x_193) { double t_194 = Lib.Min(1d, Lib.Max(0d, ((x_193 - a_191) / (b_192 - a_191))));
return ((t_194 * t_194) * (3d - (2d * t_194)));
}
public static double tseg_37(double x_195, double z_196, Val p_197, Val q_198) { double dx_199 = (J.N(J.At(q_198, 0d)) - J.N(J.At(p_197, 0d)));
double dz_200 = (J.N(J.At(q_198, 1d)) - J.N(J.At(p_197, 1d)));
double t_201 = Lib.Max(0d, Lib.Min(1d, ((((x_195 - J.N(J.At(p_197, 0d))) * dx_199) + ((z_196 - J.N(J.At(p_197, 1d))) * dz_200)) / ((dx_199 * dx_199) + (dz_200 * dz_200)))));
return Lib.Hypot(((x_195 - J.N(J.At(p_197, 0d))) - (dx_199 * t_201)), ((z_196 - J.N(J.At(p_197, 1d))) - (dz_200 * t_201)));
}
public static Val yearH_88(double x_204, double z_205) { double d_206 = Lib.Hypot(x_204, z_205);
double dz_207 = Math.Abs((z_205 - J.Zn(YR_87, ref S[395])));
double dp_208 = Lib.Hypot((x_204 - J.Xn(J.Get(YR_87, N.pond, ref S[396]), ref S[397])), (z_205 - J.Zn(J.Get(YR_87, N.pond, ref S[398]), ref S[399])));
Val y_209 = J.Add(J.Get(YR_87, N.@base, ref S[400]), (Val)(((((((fbm_25(((x_204 * 0.06d) + 3d), ((z_205 * 0.06d) + 9d)) - 0.5d) * 1.6d) * sstep_27(6d, 14d, d_206)) * (1d - sstep_27(30d, 40d, d_206))) * sstep_27(J.N(J.Add(J.Get(YR_87, N.edge, ref S[401]), (Val)(1d))), J.N(J.Add(J.Get(YR_87, N.edge, ref S[402]), (Val)(6d))), dz_207)) * sstep_27((J.Gn(J.Get(YR_87, N.pond, ref S[403]), N.r, ref S[404]) + 2d), (J.Gn(J.Get(YR_87, N.pond, ref S[405]), N.r, ref S[406]) + 6d), dp_208))));
_ = (y_209 = J.Add(y_209, (Val)((J.N(J.Get(J.Get(YR_87, N.mesa, ref S[407]), N.h, ref S[408])) * (1d - sstep_27(J.Gn(J.Get(YR_87, N.mesa, ref S[409]), N.r, ref S[410]), (J.Gn(J.Get(YR_87, N.mesa, ref S[411]), N.r, ref S[412]) + 1.2d), Lib.Hypot((x_204 - J.Xn(J.Get(YR_87, N.mesa, ref S[413]), ref S[414])), (z_205 - J.Zn(J.Get(YR_87, N.mesa, ref S[415]), ref S[416])))))))));
_ = (y_209 = J.Add(y_209, (Val)((J.N(J.Get(J.Get(YR_87, N.wall, ref S[417]), N.h, ref S[418])) * (1d - sstep_27(J.Gn(J.Get(YR_87, N.wall, ref S[419]), N.r, ref S[420]), (J.Gn(J.Get(YR_87, N.wall, ref S[421]), N.r, ref S[422]) + 1.2d), Lib.Hypot((x_204 - J.Xn(J.Get(YR_87, N.wall, ref S[423]), ref S[424])), (z_205 - J.Zn(J.Get(YR_87, N.wall, ref S[425]), ref S[426])))))))));
double pk_210 = (1d - sstep_27(J.Gn(J.Get(YR_87, N.pond, ref S[427]), N.r, ref S[428]), (J.Gn(J.Get(YR_87, N.pond, ref S[429]), N.r, ref S[430]) + 2d), dp_208));
if ((pk_210 > 0d)) { _ = (y_209 = (J.N(y_209) - (J.Gn(J.Get(YR_87, N.pond, ref S[431]), N.deep, ref S[432]) * pk_210)));
if (J.T(J.Get(YR_87, N.pondIce, ref S[433]))) { _ = (y_209 = (Val)(Lib.Max(J.N(y_209), J.Gn(YR_87, N.iceY, ref S[434]))));
}
}
if ((x_204 < (J.Gn(YR_87, N.x1, ref S[436]) + 1.5d))) { double k_211 = ((1d - sstep_27(J.Gn(YR_87, N.half, ref S[437]), J.N(J.Get(YR_87, N.edge, ref S[438])), dz_207)) * (1d - sstep_27(J.Gn(YR_87, N.x1, ref S[439]), (J.Gn(YR_87, N.x1, ref S[440]) + 1.5d), x_204)));
if ((k_211 > 0d)) { _ = (y_209 = (J.N(y_209) - (J.Gn(YR_87, N.deep, ref S[441]) * k_211)));
if ((J.T(J.At(J.Get(YR_87, N.ice, ref S[442]), Lib.Max(0d, Math.Floor(((x_204 - J.Gn(YR_87, N.x0, ref S[443])) / 10d))))) && (dz_207 < J.N(J.Add(J.Get(YR_87, N.edge, ref S[445]), (Val)(0.2d)))))) { _ = (y_209 = (Val)(Lib.Max(J.N(y_209), J.Gn(YR_87, N.iceY, ref S[446]))));
}
}
}
return y_209;
}
public static bool yearWet_89(double x_212, double z_213) { return (((x_212 < (J.Gn(YR_87, N.x1, ref S[448]) + 1d)) && (Math.Abs((z_213 - J.Zn(YR_87, ref S[451]))) < J.N(J.Add(J.Get(YR_87, N.edge, ref S[452]), (Val)(0.4d))))) || (Lib.Hypot((x_212 - J.Xn(J.Get(YR_87, N.pond, ref S[459]), ref S[460])), (z_213 - J.Zn(J.Get(YR_87, N.pond, ref S[461]), ref S[462]))) < (J.Gn(J.Get(YR_87, N.pond, ref S[463]), N.r, ref S[464]) + 1.6d)));
}
public static Val woolH_93(double x_214, double z_215) { Val M_216 = J.Get(WO_92, N.mesa, ref S[465]);
Val C_217 = J.Get(WO_92, N.crag, ref S[466]);
double dm_218 = Lib.Hypot((x_214 - J.Xn(M_216, ref S[467])), (z_215 - J.Zn(M_216, ref S[468])));
double dc_219 = Lib.Hypot((x_214 - J.Xn(C_217, ref S[469])), (z_215 - J.Zn(C_217, ref S[470])));
Val y_220 = J.Add(J.Get(WO_92, N.@base, ref S[471]), (Val)((((((((fbm_25(((x_214 * 0.05d) + 11d), ((z_215 * 0.05d) + 4d)) - 0.5d) * 3.2d) * sstep_27(4d, 10d, Lib.Hypot((x_214 - J.Xn(J.Get(WO_92, N.heart, ref S[472]), ref S[473])), (z_215 - J.Zn(J.Get(WO_92, N.heart, ref S[474]), ref S[475]))))) * (1d - sstep_27(34d, 42d, Lib.Hypot(x_214, z_215)))) * sstep_27(J.N(J.Add(J.Get(M_216, N.tr, ref S[476]), (Val)(0.5d))), J.N(J.Add(J.Get(M_216, N.tr, ref S[477]), (Val)(4d))), dm_218)) * sstep_27((J.Gn(C_217, N.r, ref S[478]) + 1d), (J.Gn(C_217, N.r, ref S[479]) + 4d), dc_219)) * sstep_27(2d, 5d, Lib.Hypot((x_214 - J.Xn(J.Get(WO_92, N.rampA, ref S[480]), ref S[481])), (z_215 - J.Zn(J.Get(WO_92, N.rampA, ref S[482]), ref S[483])))))));
_ = (y_220 = (Val)(Lib.Max(Lib.Max(Lib.Max(J.N(y_220), (J.Gn(M_216, N.th, ref S[484]) * (1d - sstep_27(J.N(J.Get(M_216, N.tr, ref S[485])), J.N(J.Add(J.Get(M_216, N.tr, ref S[486]), (Val)(0.6d))), dm_218)))), (J.N(J.Get(M_216, N.h, ref S[487])) * (1d - sstep_27(J.Gn(M_216, N.r, ref S[488]), (J.Gn(M_216, N.r, ref S[489]) + 0.3d), dm_218)))), (J.N(J.Get(C_217, N.h, ref S[490])) * (1d - sstep_27(J.Gn(C_217, N.r, ref S[491]), (J.Gn(C_217, N.r, ref S[492]) + 0.6d), dc_219))))));
{ Val A_221 = J.Get(WO_92, N.rampA, ref S[493]);
Val B_222 = J.Get(WO_92, N.rampB, ref S[494]);
double dx_223 = (J.Xn(B_222, ref S[495]) - J.Xn(A_221, ref S[496]));
double dz_224 = (J.Zn(B_222, ref S[497]) - J.Zn(A_221, ref S[498]));
double L2_225 = ((dx_223 * dx_223) + (dz_224 * dz_224));
double t_226 = ((((x_214 - J.Xn(A_221, ref S[499])) * dx_223) + ((z_215 - J.Zn(A_221, ref S[500])) * dz_224)) / L2_225);
if (((t_226 > (-0.05d)) && (t_226 < 1.1d))) { double tc_227 = Lib.Max(0d, Lib.Min(1d, t_226));
double lat_228 = Lib.Hypot(((x_214 - J.Xn(A_221, ref S[501])) - (dx_223 * tc_227)), ((z_215 - J.Zn(A_221, ref S[502])) - (dz_224 * tc_227)));
double w_229 = (1d - sstep_27(1.5d, 2.1d, lat_228));
_ = (y_220 = (Val)(Lib.Max(J.N(y_220), J.N(J.Add(y_220, (Val)(((J.N(J.Add(J.Get(WO_92, N.@base, ref S[503]), (Val)(((J.Gn(M_216, N.th, ref S[504]) - J.N(J.Get(WO_92, N.@base, ref S[505]))) * tc_227)))) - J.N(y_220)) * w_229)))))));
}
}
return y_220;
}
public static double lodeH_96(double x_230, double z_231) { Val C_232 = J.Get(LD_95, N.court, ref S[506]);
Val K_233 = J.Get(LD_95, N.crag, ref S[507]);
Val A_234 = J.Get(LD_95, N.arch, ref S[508]);
Val Gd_235 = J.Get(LD_95, N.guard, ref S[509]);
double dc_236 = Lib.Max(Math.Abs((x_230 - J.Xn(C_232, ref S[510]))), Math.Abs((z_231 - J.Zn(C_232, ref S[511]))));
double dg_237 = Lib.Hypot((x_230 - J.Xn(Gd_235, ref S[512])), (z_231 - J.Zn(Gd_235, ref S[513])));
double dk_238 = Lib.Hypot((x_230 - J.Xn(K_233, ref S[514])), (z_231 - J.Zn(K_233, ref S[515])));
Val y_239 = J.Add(J.Get(LD_95, N.@base, ref S[516]), (Val)((((fbm_25(((x_230 * 0.05d) + 11d), ((z_231 * 0.05d) + 41d)) - 0.5d) * 1.4d) * (1d - sstep_27(34d, 42d, Lib.Hypot(x_230, z_231))))));
{ Arr t11 = (kept225 ??= J.It(J.A(J.A((-4d), (-6d), 4d, 1.8d), J.A(6d, (-24d), 3.5d, 1.6d), J.A(34d, 20d, 3d, 1.4d), J.A((-10d), 34d, 3d, 1.2d)))); for (int it11 = 0; it11 < t11.n; it11++) { Val kx_240 = J.At(t11.a[it11], 0d);
Val kz_241 = J.At(t11.a[it11], 1d);
Val kr_242 = J.At(t11.a[it11], 2d);
Val kh_243 = J.At(t11.a[it11], 3d);
{ _ = (y_239 = J.Add(y_239, (Val)((J.N(kh_243) * (1d - sstep_27((J.N(kr_242) * 0.4d), J.N(kr_242), Lib.Hypot((x_230 - J.N(kx_240)), (z_231 - J.N(kz_241)))))))));
} } }
_ = (y_239 = J.Add(y_239, (Val)(((J.N(J.Get(LD_95, N.@base, ref S[517])) - J.N(y_239)) * (1d - sstep_27((J.Gn(C_232, N.half, ref S[518]) + 1d), (J.Gn(C_232, N.half, ref S[519]) + 4d), dc_236))))));
_ = (y_239 = J.Add(y_239, (Val)((((J.N(J.Get(LD_95, N.@base, ref S[520])) - J.N(y_239)) * (1d - sstep_27(8d, 11d, dg_237))) * 0.85d))));
_ = (y_239 = J.Add(y_239, (Val)(((J.N(J.Get(LD_95, N.@base, ref S[521])) - J.N(y_239)) * (1d - sstep_27(5d, 8d, Lib.Hypot((x_230 - J.Xn(A_234, ref S[522])), (z_231 - J.Zn(A_234, ref S[523])))))))));
_ = (y_239 = J.Add(y_239, (Val)(((J.N(J.Get(LD_95, N.@base, ref S[524])) - J.N(y_239)) * (1d - sstep_27((J.Gn(K_233, N.r, ref S[525]) + 1d), (J.Gn(K_233, N.r, ref S[526]) + 5d), dk_238))))));
return Lib.Max(J.N(y_239), J.N(J.Add(J.Get(LD_95, N.@base, ref S[527]), (Val)((J.N(J.Get(K_233, N.h, ref S[528])) * (1d - sstep_27(J.Gn(K_233, N.r, ref S[529]), (J.Gn(K_233, N.r, ref S[530]) + 0.25d), dk_238)))))));
}
public static double slipH_98(double x_244, double z_245) { Val M_246 = J.Get(SD_97, N.mesa, ref S[531]);
double dm_247 = Lib.Hypot((x_244 - J.Xn(M_246, ref S[532])), (z_245 - J.Zn(M_246, ref S[533])));
Val y_248 = J.Add(J.Get(SD_97, N.@base, ref S[534]), (Val)((((fbm_25(((x_244 * 0.06d) + 31d), ((z_245 * 0.06d) + 7d)) - 0.5d) * 1.6d) * (1d - sstep_27(34d, 42d, Lib.Hypot(x_244, z_245))))));
{ Arr t12 = (kept226 ??= J.It(J.A(J.A((-14d), (-6d), 3.4d), J.A(4d, 6d, 2.6d), J.A((-26d), 14d, 3d), J.A(18d, 30d, 2.4d), J.A((-6d), (-22d), 2.8d)))); for (int it12 = 0; it12 < t12.n; it12++) { Val kx_250 = J.At(t12.a[it12], 0d);
Val kz_251 = J.At(t12.a[it12], 1d);
Val kr_252 = J.At(t12.a[it12], 2d);
{ _ = (y_248 = (J.N(y_248) - (0.9d * (1d - sstep_27((J.N(kr_252) * 0.5d), J.N(kr_252), Lib.Hypot((x_244 - J.N(kx_250)), (z_245 - J.N(kz_251))))))));
} } }
{ Arr t13 = J.It(J.Get(SD_97, N.flat, ref S[535])); for (int it13 = 0; it13 < t13.n; it13++) { Val fx_253 = J.At(t13.a[it13], 0d);
Val fz_254 = J.At(t13.a[it13], 1d);
Val fr_255 = J.At(t13.a[it13], 2d);
{ _ = (y_248 = J.Add(y_248, (Val)(((J.N(J.Get(SD_97, N.@base, ref S[536])) - J.N(y_248)) * (1d - sstep_27((J.N(fr_255) * 0.7d), J.N(fr_255), Lib.Hypot((x_244 - J.N(fx_253)), (z_245 - J.N(fz_254)))))))));
} } }
Val Gd_249 = J.Get(SD_97, N.guard, ref S[537]);
_ = (y_248 = J.Add(y_248, (Val)((((J.N(J.Get(SD_97, N.@base, ref S[538])) - J.N(y_248)) * (1d - sstep_27(9d, 12d, Lib.Hypot((x_244 - J.Xn(Gd_249, ref S[539])), (z_245 - J.Zn(Gd_249, ref S[540])))))) * 0.9d))));
return Lib.Max(J.N(y_248), J.N(J.Add(J.Get(SD_97, N.@base, ref S[541]), (Val)((J.N(J.Get(M_246, N.h, ref S[542])) * (1d - sstep_27(J.Gn(M_246, N.r, ref S[543]), (J.Gn(M_246, N.r, ref S[544]) + 0.25d), dm_247)))))));
}
public static bool mumBare_101(double lx_256, double lz_257) { double x_258 = default(double);
double z_259 = default(double);
x_258 = (lx_256 * SC_28);
z_259 = (lz_257 * SC_28);
if (J.T(J.M(MUM_BARE_100, N.some, ref S[545], J.F1((_114, p114_0) => { Val x0_260 = J.At(p114_0, 0d);
Val x1_261 = J.At(p114_0, 1d);
Val z0_262 = J.At(p114_0, 2d);
Val z1_263 = J.At(p114_0, 3d);
return (Val)(((((x_258 > (J.N(x0_260) - 0.6d)) && (x_258 < J.N(J.Add(x1_261, (Val)(0.6d))))) && (z_259 > (J.N(z0_262) - 0.6d))) && (z_259 < J.N(J.Add(z1_263, (Val)(0.6d)))))); })))) { return true;
}
return ((Lib.Hypot((x_258 - 48d), (z_259 + 9.6d)) < 10.6d) || (Lib.Hypot((x_258 + 35.2d), (z_259 + 24d)) < 15d));
}
public static double mumH_102(double x_264, double z_265) { Val T_266 = J.Get(MF_99, N.tor, ref S[546]);
Val y_267 = J.Add(J.Get(MF_99, N.@base, ref S[547]), (Val)((((fbm_25(((x_264 * 0.05d) + 71d), ((z_265 * 0.05d) + 29d)) - 0.5d) * 2d) * (1d - sstep_27(34d, 42d, Lib.Hypot(x_264, z_265))))));
{ Arr t15 = J.It(J.Get(MF_99, N.flat, ref S[548])); for (int it15 = 0; it15 < t15.n; it15++) { Val fx_268 = J.At(t15.a[it15], 0d);
Val fz_269 = J.At(t15.a[it15], 1d);
Val fr_270 = J.At(t15.a[it15], 2d);
{ _ = (y_267 = J.Add(y_267, (Val)(((J.N(J.Get(MF_99, N.@base, ref S[549])) - J.N(y_267)) * (1d - sstep_27((J.N(fr_270) * 0.7d), J.N(fr_270), Lib.Hypot((x_264 - J.N(fx_268)), (z_265 - J.N(fz_269)))))))));
} } }
return Lib.Max(J.N(y_267), J.N(J.Add(J.Get(MF_99, N.@base, ref S[550]), (Val)((J.N(J.Get(T_266, N.h, ref S[551])) * (1d - sstep_27(J.Gn(T_266, N.r, ref S[552]), (J.Gn(T_266, N.r, ref S[553]) + 0.25d), Lib.Hypot((x_264 - J.Xn(T_266, ref S[554])), (z_265 - J.Zn(T_266, ref S[555]))))))))));
}
public static Val glissRect_105(Val R_273) { Val had_274 = J.GetK(glissRects_104, R_273);
if (J.T(had_274)) { return had_274;
}
Val r_275 = J.GetK(J.Get(GL_103, N.rinks, ref S[556]), R_273);
double w_276 = (J.Len(J.At(J.Get(r_275, N.rows, ref S[557]), 0d)) * J.Gn(GL_103, N.CS, ref S[558]));
double h_277 = (J.Len(J.Get(r_275, N.rows, ref S[559])) * J.Gn(GL_103, N.CS, ref S[560]));
return J.SetK(glissRects_104, R_273, J.O(L31, J.Get(r_275, N.x0, ref S[561]), (J.Gn(r_275, N.x0, ref S[562]) + w_276), J.Get(r_275, N.z0, ref S[563]), (J.Gn(r_275, N.z0, ref S[564]) + h_277)));
}
public static double glissMere_106(double x_278, double z_279) { Val M_280 = J.Get(GL_103, N.mere, ref S[565]);
double d_281 = ((Lib.Hypot((x_278 / J.Gn(M_280, N.ax, ref S[566])), ((z_279 - J.Zn(M_280, ref S[567])) / J.Gn(M_280, N.az, ref S[568]))) - 1d) * Lib.Min(J.Gn(M_280, N.ax, ref S[569]), J.Gn(M_280, N.az, ref S[570])));
{ Arr t16 = (kept227 ??= J.It(J.A("east", "north", "lead", "arena"))); for (int it16 = 0; it16 < t16.n; it16++) { Val k_282 = t16.a[it16];
{ Val R_283 = glissRect_105(k_282);
_ = (d_281 = Lib.Min(d_281, Lib.Max(Lib.Max(Lib.Max(((J.Gn(R_283, N.x0, ref S[571]) - 1.5d) - x_278), ((x_278 - J.Gn(R_283, N.x1, ref S[572])) - 1.5d)), ((J.Gn(R_283, N.z0, ref S[573]) - 1.5d) - z_279)), ((z_279 - J.Gn(R_283, N.z1, ref S[574])) - 1.5d))));
} } }
return d_281;
}
public static bool glissOnIce_107(double x_284, double z_285) { return (glissMere_106((x_284 - J.Xn(GLISS_54, ref S[577])), (z_285 - J.Zn(GLISS_54, ref S[578]))) < 0.5d);
}
public static Val glissH_108(double lx_286, double lz_287) { double x_288 = (lx_286 * SC_28);
double z_289 = (lz_287 * SC_28);
double r_290 = Lib.Hypot(x_288, z_289);
Val y_291 = J.Add(J.Get(GL_103, N.@base, ref S[579]), (Val)(((((fbm_25(((lx_286 * 0.06d) + 13d), ((lz_287 * 0.06d) + 41d)) - 0.5d) * 2.6d) * sstep_27(6d, 12d, Lib.Hypot((x_288 - J.Xn(J.Get(GL_103, N.heart, ref S[580]), ref S[581])), (z_289 - J.Zn(J.Get(GL_103, N.heart, ref S[582]), ref S[583]))))) * (1d - sstep_27(64d, 76d, r_290)))));
_ = (y_291 = J.Add(y_291, (Val)((((3.2d * g_26((x_288 + 30d), (z_289 + 66d), 7d)) + (2.6d * g_26((x_288 - 58d), (z_289 + 40d), 6d))) + (2.2d * g_26((x_288 - 64d), (z_289 - 30d), 5d))))));
_ = (y_291 = J.Add(J.Get(GL_103, N.ice, ref S[584]), (Val)(((J.N(y_291) - J.N(J.Get(GL_103, N.ice, ref S[585]))) * sstep_27(0d, 5d, glissMere_106(x_288, z_289))))));
Val H_292 = glissRect_105((Val)("ivo"));
Val D_293 = J.Get(GL_103, N.dock, ref S[586]);
{ Arr t17 = J.It(J.A(J.A(H_292, J.Get(GL_103, N.@base, ref S[587])), J.A(D_293, J.Get(GL_103, N.deck, ref S[588])))); for (int it17 = 0; it17 < t17.n; it17++) { Val Q_294 = J.At(t17.a[it17], 0d);
Val lv_295 = J.At(t17.a[it17], 1d);
{ double d_296 = Lib.Max(Lib.Max(Lib.Max((J.Gn(Q_294, N.x0, ref S[589]) - x_288), (x_288 - J.Gn(Q_294, N.x1, ref S[590]))), (J.Gn(Q_294, N.z0, ref S[591]) - z_289)), (z_289 - J.Gn(Q_294, N.z1, ref S[592])));
_ = (y_291 = J.Add(lv_295, (Val)(((J.N(y_291) - J.N(lv_295)) * sstep_27(1d, 4d, d_296)))));
} } }
return y_291;
}
public static double spanH_110(double x_297, double z_298) { Val M_299 = J.Get(SP_109, N.mesa, ref S[593]);
Val Cg_300 = J.Get(SP_109, N.crag, ref S[594]);
Val Hl_301 = J.Get(SP_109, N.hill, ref S[595]);
Val y_302 = J.Add(J.Get(SP_109, N.@base, ref S[596]), (Val)((((fbm_25(((x_297 * 0.05d) + 51d), ((z_298 * 0.05d) + 17d)) - 0.5d) * 2.2d) * (1d - sstep_27(34d, 42d, Lib.Hypot(x_297, z_298))))));
{ Arr t18 = J.It(J.Get(SP_109, N.flat, ref S[597])); for (int it18 = 0; it18 < t18.n; it18++) { Val fx_304 = J.At(t18.a[it18], 0d);
Val fz_305 = J.At(t18.a[it18], 1d);
Val fr_306 = J.At(t18.a[it18], 2d);
{ _ = (y_302 = J.Add(y_302, (Val)(((J.N(J.Get(SP_109, N.@base, ref S[598])) - J.N(y_302)) * (1d - sstep_27((J.N(fr_306) * 0.7d), J.N(fr_306), Lib.Hypot((x_297 - J.N(fx_304)), (z_298 - J.N(fz_305)))))))));
} } }
double dh_303 = Lib.Hypot((x_297 - J.Xn(Hl_301, ref S[599])), (z_298 - J.Zn(Hl_301, ref S[600])));
if ((dh_303 < J.Gn(Hl_301, N.r, ref S[602]))) { _ = (y_302 = (Val)(Lib.Max(J.N(y_302), J.N(J.Add(J.Get(SP_109, N.@base, ref S[603]), (Val)((J.N(J.Get(Hl_301, N.h, ref S[604])) * (0.5d + (0.5d * Lib.Cos(((Math.PI * dh_303) / J.Gn(Hl_301, N.r, ref S[605]))))))))))));
}
_ = (y_302 = (Val)(Lib.Max(J.N(y_302), J.N(J.Add(J.Get(SP_109, N.@base, ref S[606]), (Val)((J.N(J.Get(M_299, N.h, ref S[607])) * (1d - sstep_27(J.Gn(M_299, N.r, ref S[608]), (J.Gn(M_299, N.r, ref S[609]) + 0.25d), Lib.Hypot((x_297 - J.Xn(M_299, ref S[610])), (z_298 - J.Zn(M_299, ref S[611]))))))))))));
return Lib.Max(J.N(y_302), J.N(J.Add(J.Get(SP_109, N.@base, ref S[612]), (Val)((J.N(J.Get(Cg_300, N.h, ref S[613])) * (1d - sstep_27(J.Gn(Cg_300, N.r, ref S[614]), (J.Gn(Cg_300, N.r, ref S[615]) + 0.25d), Lib.Hypot((x_297 - J.Xn(Cg_300, ref S[616])), (z_298 - J.Zn(Cg_300, ref S[617]))))))))));
}
public static Val swayH_112(double x_307, double z_308) { Val y_309 = J.Add(J.Get(SW_111, N.@base, ref S[618]), (Val)((((fbm_25(((x_307 * 0.05d) + 11d), ((z_308 * 0.05d) + 3d)) - 0.5d) * 2d) * (1d - sstep_27(34d, 42d, Lib.Hypot(x_307, z_308))))));
{ Arr t19 = (kept228 ??= J.It(J.A(J.A((-6d), 8d, 0.6d), J.A(12d, 14d, 2.1d), J.A((-28d), (-4d), 1.2d), J.A(8d, (-26d), 2.6d), J.A(30d, 24d, 0.3d)))); for (int it19 = 0; it19 < t19.n; it19++) { Val rx_310 = J.At(t19.a[it19], 0d);
Val rz_311 = J.At(t19.a[it19], 1d);
Val ra_312 = J.At(t19.a[it19], 2d);
{ double dx_313 = (x_307 - J.N(rx_310));
double dz_314 = (z_308 - J.N(rz_311));
double along_315 = ((dx_313 * Lib.Cos(J.N(ra_312))) + (dz_314 * Lib.Sin(J.N(ra_312))));
double across_316 = (((-dx_313) * Lib.Sin(J.N(ra_312))) + (dz_314 * Lib.Cos(J.N(ra_312))));
_ = (y_309 = J.Add(y_309, (Val)(((0.7d * (1d - sstep_27(0.4d, 1.4d, Math.Abs(across_316)))) * (1d - sstep_27(4d, 9d, Math.Abs(along_315)))))));
} } }
{ Arr t20 = J.It(J.Get(SW_111, N.flat, ref S[619])); for (int it20 = 0; it20 < t20.n; it20++) { Val fx_317 = J.At(t20.a[it20], 0d);
Val fz_318 = J.At(t20.a[it20], 1d);
Val fr_319 = J.At(t20.a[it20], 2d);
{ _ = (y_309 = J.Add(y_309, (Val)(((J.N(J.Get(SW_111, N.@base, ref S[620])) - J.N(y_309)) * (1d - sstep_27((J.N(fr_319) * 0.7d), J.N(fr_319), Lib.Hypot((x_307 - J.N(fx_317)), (z_308 - J.N(fz_318)))))))));
} } }
return y_309;
}
public static double trunH_113(double x_320, double z_321) { Val M_322 = J.Get(TR_94, N.mesa, ref S[621]);
Val D_323 = J.Get(TR_94, N.depot, ref S[622]);
double dm_324 = Lib.Hypot((x_320 - J.Xn(M_322, ref S[623])), (z_321 - J.Zn(M_322, ref S[624])));
double dd_325 = Lib.Hypot((x_320 - J.Xn(D_323, ref S[625])), (z_321 - J.Zn(D_323, ref S[626])));
Val y_326 = J.Add(J.Get(TR_94, N.@base, ref S[627]), (Val)(((((fbm_25(((x_320 * 0.04d) + 31d), ((z_321 * 0.04d) + 7d)) - 0.5d) * 1.1d) * (1d - sstep_27(34d, 42d, Lib.Hypot(x_320, z_321)))) * sstep_27((J.Gn(M_322, N.r, ref S[628]) + 1d), (J.Gn(M_322, N.r, ref S[629]) + 4d), dm_324))));
_ = (y_326 = J.Add(y_326, (Val)((J.N(J.Get(D_323, N.h, ref S[630])) * (1d - sstep_27(J.Gn(D_323, N.r0, ref S[631]), J.N(J.Get(D_323, N.r1, ref S[632])), dd_325))))));
return Lib.Max(J.N(y_326), (J.N(J.Get(M_322, N.h, ref S[633])) * (1d - sstep_27(J.Gn(M_322, N.r, ref S[634]), (J.Gn(M_322, N.r, ref S[635]) + 0.3d), dm_324))));
}
public static Val weirH_114(double x_327, double z_328) { double d_329 = Lib.Hypot((x_327 - J.Xn(J.Get(WF_91, N.c, ref S[636]), ref S[637])), (z_328 - J.Zn(J.Get(WF_91, N.c, ref S[638]), ref S[639])));
Val y_330 = J.Add(J.Get(WF_91, N.@base, ref S[640]), (Val)(((((fbm_25(((x_327 * 0.06d) + 3d), ((z_328 * 0.06d) + 9d)) - 0.5d) * 1.4d) * sstep_27((J.Gn(J.Get(WF_91, N.t1, ref S[641]), N.r, ref S[642]) + 2d), (J.Gn(J.Get(WF_91, N.t1, ref S[643]), N.r, ref S[644]) + 6d), d_329)) * (1d - sstep_27(36d, 42d, Lib.Hypot(x_327, z_328))))));
_ = (y_330 = J.Add(y_330, (Val)(((J.N(J.Get(J.Get(WF_91, N.t1, ref S[645]), N.h, ref S[646])) - J.N(J.Get(WF_91, N.@base, ref S[647]))) * (1d - sstep_27(J.Gn(J.Get(WF_91, N.t1, ref S[648]), N.r, ref S[649]), (J.Gn(J.Get(WF_91, N.t1, ref S[650]), N.r, ref S[651]) + 0.8d), d_329))))));
_ = (y_330 = J.Add(y_330, (Val)(((J.N(J.Get(J.Get(WF_91, N.sum, ref S[652]), N.h, ref S[653])) - J.N(J.Get(J.Get(WF_91, N.t1, ref S[654]), N.h, ref S[655]))) * (1d - sstep_27(J.Gn(J.Get(WF_91, N.sum, ref S[656]), N.r, ref S[657]), (J.Gn(J.Get(WF_91, N.sum, ref S[658]), N.r, ref S[659]) + 0.8d), d_329))))));
return y_330;
}
public static Val tindH_115(double x_331, double z_332) { Val y_333 = J.Add(J.Get(TF_90, N.@base, ref S[660]), (Val)(((((fbm_25(((x_331 * 0.05d) + 7d), ((z_332 * 0.05d) + 2d)) - 0.5d) * 2.4d) * sstep_27(5d, 12d, Lib.Hypot((x_331 - J.Xn(J.Get(TF_90, N.heart, ref S[661]), ref S[662])), (z_332 - J.Zn(J.Get(TF_90, N.heart, ref S[663]), ref S[664]))))) * (1d - sstep_27(34d, 42d, Lib.Hypot(x_331, z_332))))));
_ = (y_333 = J.Add(y_333, (Val)((J.N(J.Get(J.Get(TF_90, N.mesa, ref S[665]), N.h, ref S[666])) * (1d - sstep_27(J.Gn(J.Get(TF_90, N.mesa, ref S[667]), N.r, ref S[668]), (J.Gn(J.Get(TF_90, N.mesa, ref S[669]), N.r, ref S[670]) + 1.2d), Lib.Hypot((x_331 - J.Xn(J.Get(TF_90, N.mesa, ref S[671]), ref S[672])), (z_332 - J.Zn(J.Get(TF_90, N.mesa, ref S[673]), ref S[674])))))))));
return y_333;
}
public static Val LEVEL_OF_120(Val id_540) { Val r_541 = J.GetK(REGION_119, id_540);
return (J.Eq(r_541, (Val)("arena")) ? (Val)("hush") : r_541);
}
public static Val levelSees_122(Val level_543) { Val r_544 = J.M(ROADS_117, N.find, ref S[675], J.F1((_127, x_545) => (Val)(J.Eq((Val)(("road-" + J.S(J.Get(x_545, N.to, ref S[676])))), level_543))));
if (J.T(r_544)) { return Lib.New_Set(J.A(level_543, J.Get(r_544, N.from, ref S[677]), J.Get(r_544, N.to, ref S[678])));
}
return Lib.New_Set((Val)J.A0().Add(level_543).AddAll(J.M(J.M(ROADS_117, N.filter, ref S[679], J.F1((_128, x_546) => (Val)((J.Eq(J.Get(x_546, N.from, ref S[680]), level_543) || J.Eq(J.Get(x_546, N.to, ref S[681]), level_543))))), N.map, ref S[682], J.F1((_129, x_547) => (Val)(("road-" + J.S(J.Get(x_547, N.to, ref S[683]))))))));
}
public static Val levelAt_123(double x_548, double z_549, double margin_550) { double best_551 = 1000000000d;
Val id_552 = Val.Null;
{ Arr t22 = J.It(ISLANDS_116); for (int it22 = 0; it22 < t22.n; it22++) { Val isl_553 = t22.a[it22];
{ double d_554 = (Lib.Hypot((x_548 - J.Gn(isl_553, N.cx, ref S[684])), (z_549 - J.Gn(isl_553, N.cz, ref S[685]))) - (J.N(J.Get(isl_553, N.R, ref S[686])) * J.N((J.T(out Val t23, J.Get(isl_553, N.S, ref S[687])) ? t23 : (Val)(1d)))));
if ((d_554 < best_551)) { _ = (best_551 = d_554);
_ = (id_552 = J.Get(isl_553, N.id, ref S[688]));
}
} } }
return ((best_551 < margin_550) ? LEVEL_OF_120(id_552) : Val.Null);
}
public static Val regionAt_124(double x_555, double z_556, Val p131_2) { Val yRef_557 = J.Def(p131_2) ? p131_2 : (Val)(1000000000d);
double best_558 = (-double.PositiveInfinity);
Val id_559 = Val.Null;
{ Arr t24 = J.It(nearIsles_131(x_555, z_556)); for (int it24 = 0; it24 < t24.n; it24++) { Val isl_560 = t24.a[it24];
{ Val S_561 = (J.T(out Val t25, J.Get(isl_560, N.S, ref S[689])) ? t25 : (Val)(1d));
double lx_562 = ((x_555 - J.Gn(isl_560, N.cx, ref S[690])) / J.N(S_561));
double lz_563 = ((z_556 - J.Gn(isl_560, N.cz, ref S[691])) / J.N(S_561));
double r2_564 = ((lx_562 * lx_562) + (lz_563 * lz_563));
if (((r2_564 > ((J.N(J.Get(isl_560, N.R, ref S[694])) * J.N(J.Get(isl_560, N.R, ref S[695]))) * 1.5d)) || (Math.Sqrt(r2_564) > edgeR_126(isl_560, Lib.Atan2(lz_563, lx_562))))) { continue;
}
double y_565 = (J.Gn(isl_560, N.cy, ref S[696]) + localH_127(isl_560, lx_562, lz_563));
if (((y_565 <= J.N(J.Add(J.Add(yRef_557, (Val)(0.7d)), (Val)(((J.N(J.Get(isl_560, N.R, ref S[700])) < 10d) ? 1.2d : 4d))))) && (y_565 > best_558))) { _ = (best_558 = y_565);
_ = (id_559 = J.Get(isl_560, N.id, ref S[701]));
}
} } }
return (J.T(out Val t26, id_559) ? J.GetK(REGION_119, id_559) : t26);
}
public static Val surfaceAt_125(double x_566, double z_567) { double best_568 = (-double.PositiveInfinity);
Val id_569 = Val.Null;
{ Arr t27 = J.It(nearIsles_131(x_566, z_567)); for (int it27 = 0; it27 < t27.n; it27++) { Val isl_570 = t27.a[it27];
{ Val S_571 = (J.T(out Val t28, J.Get(isl_570, N.S, ref S[702])) ? t28 : (Val)(1d));
double lx_572 = ((x_566 - J.Gn(isl_570, N.cx, ref S[703])) / J.N(S_571));
double lz_573 = ((z_567 - J.Gn(isl_570, N.cz, ref S[704])) / J.N(S_571));
double r2_574 = ((lx_572 * lx_572) + (lz_573 * lz_573));
if (((r2_574 > ((J.N(J.Get(isl_570, N.R, ref S[707])) * J.N(J.Get(isl_570, N.R, ref S[708]))) * 1.5d)) || (Math.Sqrt(r2_574) > edgeR_126(isl_570, Lib.Atan2(lz_573, lx_572))))) { continue;
}
double y_575 = (J.Gn(isl_570, N.cy, ref S[709]) + localH_127(isl_570, lx_572, lz_573));
if ((y_575 > best_568)) { _ = (best_568 = y_575);
_ = (id_569 = J.Get(isl_570, N.id, ref S[710]));
}
} } }
return (J.T(out Val t29, id_569) ? J.O(L56, best_568, id_569, J.GetK(REGION_119, id_569)) : t29);
}
public static double edgeR_126(Val isl_576, double ang_577) { double s_578 = (J.N(J.Get(isl_576, N.seed, ref S[711])) * 1.7d);
return (J.N(J.Get(isl_576, N.R, ref S[712])) * (((1d + (J.N(J.Get(isl_576, N.wob, ref S[713])) * Lib.Sin(((3d * ang_577) + s_578)))) + ((J.N(J.Get(isl_576, N.wob, ref S[714])) * 0.6d) * Lib.Sin(((5d * ang_577) + (s_578 * 2.3d))))) + ((J.N(J.Get(isl_576, N.wob, ref S[715])) * 0.4d) * Lib.Sin(((9d * ang_577) + (s_578 * 4.1d))))));
}
public static double localH_127(Val isl_579, double lx_580, double lz_581) { double r_582 = Lib.Hypot(lx_580, lz_581);
double R_583 = edgeR_126(isl_579, Lib.Atan2(lz_581, lx_580));
return (J.N(J.M(isl_579, N.h, ref S[716], lx_580, lz_581)) - (1.1d * sstep_27(0.86d, 1d, (r_582 / R_583))));
}
public static Val nearIsles_131(double x_584, double z_585) { if ((!J.T(near_130) || !J.Eq(J.Get(near_130, N.n, ref S[717]), (Val)(J.Len(ISLANDS_116))))) { _ = (near_130 = Lib.New_Map());
_ = J.Set(near_130, N.n, ref S[718], J.Len(ISLANDS_116));
{ Arr t31 = J.It(ISLANDS_116); for (int it31 = 0; it31 < t31.n; it31++) { Val isl_586 = t31.a[it31];
{ double r_587 = ((J.N(J.Get(isl_586, N.R, ref S[719])) * J.N((J.T(out Val t32, J.Get(isl_586, N.S, ref S[720])) ? t32 : (Val)(1d)))) * 1.23d);
double f_588(double v_589) => Math.Floor((v_589 / CELL_128));
{ double i_590 = f_588((J.Gn(isl_586, N.cx, ref S[721]) - r_587));
for (; (i_590 <= f_588((J.Gn(isl_586, N.cx, ref S[723]) + r_587))); i_590++) { { { double j_591 = f_588((J.Gn(isl_586, N.cz, ref S[724]) - r_587));
for (; (j_591 <= f_588((J.Gn(isl_586, N.cz, ref S[726]) + r_587))); j_591++) { { double k_592 = ((i_590 * 100003d) + j_591);
if (J.T(J.M(near_130, N.has, ref S[727], k_592))) { _ = J.M(J.M(near_130, N.get, ref S[728], k_592), N.push, ref S[729], isl_586);
} else { _ = J.M(near_130, N.set, ref S[730], k_592, J.A(isl_586));
}
} } }
} } }
} } }
}
return (J.T(out Val t33, J.M(near_130, N.get, ref S[731], ((Math.Floor((x_584 / CELL_128)) * 100003d) + Math.Floor((z_585 / CELL_128))))) ? t33 : NONE_129);
}
public static double groundAt_132(double x_593, double z_594, double yRef_595) { double best_596 = (-double.PositiveInfinity);
{ Arr t34 = J.It(nearIsles_131(x_593, z_594)); for (int it34 = 0; it34 < t34.n; it34++) { Val isl_597 = t34.a[it34];
{ Val S_598 = (J.T(out Val t35, J.Get(isl_597, N.S, ref S[732])) ? t35 : (Val)(1d));
double lx_599 = ((x_593 - J.Gn(isl_597, N.cx, ref S[733])) / J.N(S_598));
double lz_600 = ((z_594 - J.Gn(isl_597, N.cz, ref S[734])) / J.N(S_598));
double r2_601 = ((lx_599 * lx_599) + (lz_600 * lz_600));
if ((r2_601 > ((J.N(J.Get(isl_597, N.R, ref S[737])) * J.N(J.Get(isl_597, N.R, ref S[738]))) * 1.5d))) { continue;
}
if ((Math.Sqrt(r2_601) > edgeR_126(isl_597, Lib.Atan2(lz_600, lx_599)))) { continue;
}
double y_602 = (J.Gn(isl_597, N.cy, ref S[739]) + localH_127(isl_597, lx_599, lz_600));
{ Arr t36 = J.It(WATERS_86); for (int it36 = 0; it36 < t36.n; it36++) { Val w_603 = t36.a[it36];
{ if (J.Eq(J.Get(w_603, N.island, ref S[740]), J.Get(isl_597, N.id, ref S[741]))) { double wy_604 = (J.N(J.Add(J.Get(isl_597, N.cy, ref S[742]), J.Get(w_603, N.level, ref S[743]))) - 0.75d);
if ((y_602 < wy_604)) { _ = (y_602 = wy_604);
}
}
} } }
if (((y_602 <= ((yRef_595 + 0.7d) + ((J.N(J.Get(isl_597, N.R, ref S[747])) < 10d) ? 1.2d : 4d))) && (y_602 > best_596))) { _ = (best_596 = y_602);
}
} } }
return best_596;
}
public static bool inWater_133(double x_605, double z_606, double y_607) { { Arr t37 = J.It(WATERS_86); for (int it37 = 0; it37 < t37.n; it37++) { Val w_608 = t37.a[it37];
{ Val m_609 = J.GetK(byId_118, J.Get(w_608, N.island, ref S[748]));
Val S_610 = (J.T(out Val t38, J.Get(m_609, N.S, ref S[749])) ? t38 : (Val)(1d));
double lx_611 = (((x_605 - J.Gn(m_609, N.cx, ref S[750])) / J.N(S_610)) - J.Gn(w_608, N.lx, ref S[751]));
double lz_612 = (((z_606 - J.Gn(m_609, N.cz, ref S[752])) / J.N(S_610)) - J.Gn(w_608, N.lz, ref S[753]));
if ((((((lx_611 * lx_611) + (lz_612 * lz_612)) < (J.Gn(w_608, N.r, ref S[756]) * J.Gn(w_608, N.r, ref S[757]))) && (y_607 < J.N(J.Add(J.Add(J.Get(m_609, N.cy, ref S[760]), J.Get(w_608, N.level, ref S[761])), (Val)(0.1d))))) && ((J.Gn(m_609, N.cy, ref S[767]) + localH_127(m_609, ((x_605 - J.Gn(m_609, N.cx, ref S[768])) / J.N(S_610)), ((z_606 - J.Gn(m_609, N.cz, ref S[769])) / J.N(S_610)))) < J.N(J.Add(J.Get(m_609, N.cy, ref S[770]), J.Get(w_608, N.level, ref S[771])))))) { return true;
}
} } }
return false;
}
public static Val P_134(Val id_613, double lx_614, double lz_615, double up_616) { Val i_617 = J.GetK(byId_118, id_613);
Val S_618 = (J.T(out Val t39, J.Get(i_617, N.S, ref S[772])) ? t39 : (Val)(1d));
return (Val)new Three.Vector3((J.Gn(i_617, N.cx, ref S[773]) + (lx_614 * J.N(S_618))), ((J.Gn(i_617, N.cy, ref S[774]) + localH_127(i_617, lx_614, lz_615)) + up_616), (J.Gn(i_617, N.cz, ref S[775]) + (lz_615 * J.N(S_618))));
}
public static Val PW_135(string id_619, double wx_620, double wz_621, double up_622) { Val S_623 = (J.T(out Val t40, J.Get(J.GetK(byId_118, id_619), N.S, ref S[776])) ? t40 : (Val)(1d));
return P_134((Val)(id_619), (wx_620 / J.N(S_623)), (wz_621 / J.N(S_623)), up_622);
}
public static Val PA_136(Val id_624, double ax_625, double az_626, double dx_627, double dz_628, double up_629) { Val S_630 = (J.T(out Val t41, J.Get(J.GetK(byId_118, id_624), N.S, ref S[777])) ? t41 : (Val)(1d));
return P_134(id_624, (ax_625 + (dx_627 / J.N(S_630))), (az_626 + (dz_628 / J.N(S_630))), up_629);
}
public static Val islandScale_137(string id_631) { return (J.T(out Val t42, J.Get(J.GetK(byId_118, id_631), N.S, ref S[778])) ? t42 : (Val)(1d));
}
public static double distToEdge_138(double x_632, double z_633) { double best_634 = (-1000000000d);
{ Arr t43 = J.It(ISLANDS_116); for (int it43 = 0; it43 < t43.n; it43++) { Val isl_635 = t43.a[it43];
{ Val S_636 = (J.T(out Val t44, J.Get(isl_635, N.S, ref S[779])) ? t44 : (Val)(1d));
double lx_637 = ((x_632 - J.Gn(isl_635, N.cx, ref S[780])) / J.N(S_636));
double lz_638 = ((z_633 - J.Gn(isl_635, N.cz, ref S[781])) / J.N(S_636));
double d_639 = ((edgeR_126(isl_635, Lib.Atan2(lz_638, lx_637)) - Lib.Hypot(lx_637, lz_638)) * J.N(S_636));
if ((d_639 > best_634)) { _ = (best_634 = d_639);
}
} } }
return best_634;
}
public static double segDist_140(double x_640, double z_641, Val p_642, Val q_643) { double dx_644 = (J.Xn(q_643, ref S[782]) - J.Xn(p_642, ref S[783]));
double dz_645 = (J.Zn(q_643, ref S[784]) - J.Zn(p_642, ref S[785]));
double t_646 = Lib.Max(0d, Lib.Min(1d, ((((x_640 - J.Xn(p_642, ref S[786])) * dx_644) + ((z_641 - J.Zn(p_642, ref S[787])) * dz_645)) / ((dx_644 * dx_644) + (dz_645 * dz_645)))));
return Lib.Hypot(((x_640 - J.Xn(p_642, ref S[788])) - (dx_644 * t_646)), ((z_641 - J.Zn(p_642, ref S[789])) - (dz_645 * t_646)));
}
public static double rampAt_143(double x_647, double z_648, double yRef_649) { double best_650 = (-double.PositiveInfinity);
{ Arr t45 = J.It(ramps_142); for (int it45 = 0; it45 < t45.n; it45++) { Val r_651 = t45.a[it45];
{ double dx_652 = (J.Xn(J.Get(r_651, N.b, ref S[790]), ref S[791]) - J.Xn(J.Get(r_651, N.a, ref S[792]), ref S[793]));
double dz_653 = (J.Zn(J.Get(r_651, N.b, ref S[794]), ref S[795]) - J.Zn(J.Get(r_651, N.a, ref S[796]), ref S[797]));
double len2_654 = ((dx_652 * dx_652) + (dz_653 * dz_653));
double t_655 = ((((x_647 - J.Xn(J.Get(r_651, N.a, ref S[798]), ref S[799])) * dx_652) + ((z_648 - J.Zn(J.Get(r_651, N.a, ref S[800]), ref S[801])) * dz_653)) / len2_654);
if (((t_655 < (-0.02d)) || (t_655 > 1.02d))) { continue;
}
double px_656 = (J.Xn(J.Get(r_651, N.a, ref S[802]), ref S[803]) + (dx_652 * t_655));
double pz_657 = (J.Zn(J.Get(r_651, N.a, ref S[804]), ref S[805]) + (dz_653 * t_655));
if ((Lib.Hypot((x_647 - px_656), (z_648 - pz_657)) > J.N(J.Get(r_651, N.w, ref S[807])))) { continue;
}
double y_658 = (J.Yn(J.Get(r_651, N.a, ref S[808]), ref S[809]) + ((J.Yn(J.Get(r_651, N.b, ref S[810]), ref S[811]) - J.Yn(J.Get(r_651, N.a, ref S[812]), ref S[813])) * Lib.Min(1d, Lib.Max(0d, t_655))));
if (((y_658 <= (yRef_649 + 0.7d)) && (y_658 > best_650))) { _ = (best_650 = y_658);
}
} } }
return best_650;
}
public static Val C_144(double h_659) => (Val)new Three.Color(h_659);
public static double distToPaths_146(Val isl_660, double lx_661, double lz_662) { double best_663 = 1000000000d;
{ Arr t46 = J.It(J.Get(isl_660, N.paths, ref S[814])); for (int it46 = 0; it46 < t46.n; it46++) { Val p_664 = t46.a[it46];
{ { double i_665 = 0d;
for (; (i_665 < (J.Len(p_664) - 1d)); i_665++) { { Val ax_666 = J.At(J.At(p_664, i_665), 0d);
Val az_667 = J.At(J.At(p_664, i_665), 1d);
Val bx_668 = J.At(J.At(p_664, (i_665 + 1d)), 0d);
Val bz_669 = J.At(J.At(p_664, (i_665 + 1d)), 1d);
double dx_670 = (J.N(bx_668) - J.N(ax_666));
double dz_671 = (J.N(bz_669) - J.N(az_667));
double t_672 = Lib.Min(1d, Lib.Max(0d, ((((lx_661 - J.N(ax_666)) * dx_670) + ((lz_662 - J.N(az_667)) * dz_671)) / ((dx_670 * dx_670) + (dz_671 * dz_671)))));
double d_673 = Lib.Hypot(((lx_661 - J.N(ax_666)) - (dx_670 * t_672)), ((lz_662 - J.N(az_667)) - (dz_671 * t_672)));
if ((d_673 < best_663)) { _ = (best_663 = d_673);
}
} } }
} } }
return best_663;
}
public static Val surface_148(Val isl_674, double lx_675, double lz_676) { double n_677 = fbm_25(((lx_675 * 0.11d) + (J.N(J.Get(isl_674, N.seed, ref S[815])) * 9d)), (lz_676 * 0.11d));
double n2_678 = fbm_25((lx_675 * 0.5d), J.N(J.Add((Val)((lz_676 * 0.5d)), J.Get(isl_674, N.seed, ref S[816]))));
_ = J.M(J.M(J.M(tmpC_147, N.copy, ref S[817], J.Get(PAL_145, N.grassA, ref S[818])), N.lerp, ref S[819], J.Get(PAL_145, N.grassB, ref S[820]), sstep_27(0.35d, 0.7d, n_677)), N.lerp, ref S[821], J.Get(PAL_145, N.grassC, ref S[822]), (sstep_27(0.55d, 0.8d, n2_678) * 0.5d));
Val grow_679 = J.Get(isl_674, N.grass, ref S[823]);
double e_680 = 0.6d;
double sx_681 = (J.N(J.M(isl_674, N.h, ref S[824], (lx_675 + e_680), lz_676)) - J.N(J.M(isl_674, N.h, ref S[825], (lx_675 - e_680), lz_676)));
double sz_682 = (J.N(J.M(isl_674, N.h, ref S[826], lx_675, (lz_676 + e_680))) - J.N(J.M(isl_674, N.h, ref S[827], lx_675, (lz_676 - e_680))));
double slope_683 = (Lib.Hypot(sx_681, sz_682) / (2d * e_680));
double rocky_684 = sstep_27(0.62d, 0.9d, (slope_683 + ((n2_678 - 0.5d) * 0.3d)));
_ = J.M(tmpC_147, N.lerp, ref S[828], J.Get(PAL_145, N.rock, ref S[829]), rocky_684);
_ = (grow_679 = (J.N(grow_679) * (1d - rocky_684)));
double pd_685 = distToPaths_146(isl_674, lx_675, lz_676);
double pth_686 = (1d - sstep_27(1.1d, 2.3d, (pd_685 + ((n2_678 - 0.5d) * 1.2d))));
_ = J.M(tmpC_147, N.lerp, ref S[830], J.Get(PAL_145, N.path, ref S[831]), (pth_686 * 0.9d));
_ = (grow_679 = (J.N(grow_679) * (1d - sstep_27(0.2d, 0.6d, pth_686))));
if (J.Eq(J.Get(isl_674, N.id, ref S[832]), (Val)("main"))) { if ((!J.T(rocky_684) && (pth_686 < 0.5d))) { _ = J.M(tmpC_147, N.lerp, ref S[833], J.Get(PAL_145, N.autumnGrass, ref S[834]), (0.25d + (0.55d * sstep_27(0.4d, 0.68d, n_677))));
}
double d_687 = Lib.Hypot((lx_675 - J.Gn(POND_84, N.lx, ref S[835])), (lz_676 - J.Gn(POND_84, N.lz, ref S[836])));
double s_688 = (1d - sstep_27((J.Gn(POND_84, N.r, ref S[837]) - 1.5d), (J.Gn(POND_84, N.r, ref S[838]) + 2.2d), d_687));
_ = J.M(tmpC_147, N.lerp, ref S[839], J.Get(PAL_145, N.sand, ref S[840]), s_688);
_ = (grow_679 = (J.N(grow_679) * (1d - sstep_27(0.1d, 0.5d, s_688))));
double dais_689 = (1d - sstep_27(6.5d, 8d, Lib.Hypot(lx_675, lz_676)));
_ = J.M(tmpC_147, N.lerp, ref S[841], J.Get(PAL_145, N.rock, ref S[842]), (dais_689 * 0.85d));
_ = (grow_679 = (J.N(grow_679) * (1d - dais_689)));
}
if (J.Eq(J.Get(isl_674, N.id, ref S[843]), (Val)("mist"))) { _ = J.M(tmpC_147, N.lerp, ref S[844], J.Get(PAL_145, N.reed, ref S[845]), 0.3d);
Val h_690 = J.M(isl_674, N.h, ref S[846], lx_675, lz_676);
double bed_691 = (1d - sstep_27((-1.7d), (-0.3d), J.N(h_690)));
_ = J.M(tmpC_147, N.lerp, ref S[847], J.Get(PAL_145, N.mud, ref S[848]), bed_691);
_ = (grow_679 = (J.N(grow_679) * (1d - sstep_27(0.05d, 0.4d, bed_691))));
double top_692 = (1d - sstep_27(2.4d, 3.6d, Lib.Hypot(lx_675, lz_676)));
_ = J.M(tmpC_147, N.lerp, ref S[849], J.Get(PAL_145, N.rock, ref S[850]), (top_692 * 0.85d));
_ = (grow_679 = (J.N(grow_679) * (1d - top_692)));
}
if (J.Eq(J.Get(isl_674, N.id, ref S[851]), (Val)("arena"))) { double ring_693 = (1d - sstep_27(0.6d, 1.4d, Math.Abs((Lib.Hypot(lx_675, lz_676) - 10.5d))));
_ = J.M(tmpC_147, N.lerp, ref S[852], J.Get(PAL_145, N.rock, ref S[853]), (0.55d + (ring_693 * 0.4d)));
_ = (grow_679 = (J.N(grow_679) * (0.35d * (1d - ring_693))));
}
if (!J.T(J.Get(isl_674, N.grass, ref S[854]))) { _ = J.M(J.M(tmpC_147, N.copy, ref S[855], J.Get(PAL_145, N.rock, ref S[856])), N.lerp, ref S[857], J.Get(PAL_145, N.grassC, ref S[858]), 0.35d);
}
if (J.Eq(J.Get(isl_674, N.pal, ref S[859]), (Val)("cinder"))) { _ = J.M(J.M(J.M(J.M(tmpC_147, N.copy, ref S[860], J.Get(PAL_145, N.basalt, ref S[861])), N.lerp, ref S[862], J.Get(PAL_145, N.glass, ref S[863]), (sstep_27(0.5d, 0.75d, n_677) * 0.8d)), N.lerp, ref S[864], J.Get(PAL_145, N.basaltDark, ref S[865]), (rocky_684 * 0.8d)), N.lerp, ref S[866], J.Get(PAL_145, N.ash, ref S[867]), (pth_686 * 0.85d));
double rise_694 = (1d - sstep_27(5d, 7.5d, Lib.Hypot(lx_675, lz_676)));
_ = J.M(tmpC_147, N.lerp, ref S[868], J.Get(PAL_145, N.glass, ref S[869]), (rise_694 * 0.6d));
_ = (grow_679 = (Val)(0d));
}
if (J.Eq(J.Get(isl_674, N.pal, ref S[870]), (Val)("clock"))) { _ = J.M(J.M(J.M(J.M(J.M(tmpC_147, N.copy, ref S[871], J.Get(PAL_145, N.moss, ref S[872])), N.lerp, ref S[873], J.Get(PAL_145, N.mossDark, ref S[874]), (sstep_27(0.4d, 0.75d, n_677) * 0.8d)), N.lerp, ref S[875], J.Get(PAL_145, N.bark, ref S[876]), (rocky_684 * 0.9d)), N.lerp, ref S[877], J.Get(PAL_145, N.bark, ref S[878]), (pth_686 * 0.6d)), N.lerp, ref S[879], J.Get(PAL_145, N.brass, ref S[880]), ((pth_686 * sstep_27(0.6d, 0.8d, n2_678)) * 0.5d));
_ = (grow_679 = (Val)(((J.N(J.Get(isl_674, N.grass, ref S[881])) * (1d - rocky_684)) * (1d - sstep_27(0.2d, 0.6d, pth_686)))));
}
if (J.Eq(J.Get(isl_674, N.pal, ref S[882]), (Val)("tide"))) { Val hy_695 = J.M(isl_674, N.h, ref S[883], lx_675, lz_676);
_ = J.M(J.M(J.M(J.M(J.M(tmpC_147, N.copy, ref S[884], J.Get(PAL_145, N.sand, ref S[885])), N.lerp, ref S[886], J.Get(PAL_145, N.wetSand, ref S[887]), (1d - sstep_27((J.N(J.Get(TSEA_70, N.high, ref S[888])) - 0.2d), J.N(J.Add(J.Get(TSEA_70, N.high, ref S[889]), (Val)(0.6d))), J.N(hy_695)))), N.lerp, ref S[890], J.Get(PAL_145, N.seabed, ref S[891]), (1d - sstep_27((J.N(J.Get(TSEA_70, N.low, ref S[892])) - 0.6d), J.N(J.Add(J.Get(TSEA_70, N.low, ref S[893]), (Val)(0.4d))), J.N(hy_695)))), N.lerp, ref S[894], J.Get(PAL_145, N.weed, ref S[895]), (((1d - sstep_27((J.N(J.Get(TSEA_70, N.low, ref S[896])) - 0.6d), J.N(J.Get(TSEA_70, N.low, ref S[897])), J.N(hy_695))) * sstep_27(0.55d, 0.75d, n_677)) * 0.7d)), N.lerp, ref S[898], J.Get(PAL_145, N.shoreRock, ref S[899]), Lib.Max(Lib.Max((rocky_684 * 0.9d), (sstep_27(2.6d, 3.4d, J.N(hy_695)) * sstep_27(30d, 33d, Lib.Hypot(lx_675, lz_676)))), sstep_27(3.2d, 4d, J.N(hy_695))));
_ = (grow_679 = (Val)(0d));
}
if (J.Eq(J.Get(isl_674, N.pal, ref S[900]), (Val)("prism"))) { _ = J.M(J.M(J.M(J.M(tmpC_147, N.copy, ref S[901], J.Get(PAL_145, N.amethyst, ref S[902])), N.lerp, ref S[903], J.Get(PAL_145, N.prismTeal, ref S[904]), ((1d - sstep_27(0.3d, 0.55d, n_677)) * 0.5d)), N.lerp, ref S[905], J.Get(PAL_145, N.amethystD, ref S[906]), (rocky_684 * 0.9d)), N.lerp, ref S[907], J.Get(PAL_145, N.amethyst, ref S[908]), (pth_686 * 0.7d));
_ = (grow_679 = (Val)(0d));
}
if (J.Eq(J.Get(isl_674, N.pal, ref S[909]), (Val)("roll"))) { _ = J.M(J.M(J.M(J.M(tmpC_147, N.copy, ref S[910], J.Get(PAL_145, N.rollGrass, ref S[911])), N.lerp, ref S[912], J.Get(PAL_145, N.rollHeath, ref S[913]), ((1d - sstep_27(0.3d, 0.55d, n_677)) * 0.5d)), N.lerp, ref S[914], J.Get(PAL_145, N.rollRock, ref S[915]), (rocky_684 * 0.9d)), N.lerp, ref S[916], J.Get(PAL_145, N.rollRock, ref S[917]), (pth_686 * 0.5d));
} else if (J.Eq(J.Get(isl_674, N.pal, ref S[918]), (Val)("gliss"))) { _ = J.M(J.M(J.M(J.M(tmpC_147, N.copy, ref S[919], J.Get(PAL_145, N.glissSnow, ref S[920])), N.lerp, ref S[921], J.Get(PAL_145, N.glissShade, ref S[922]), (sstep_27(0.45d, 0.75d, n_677) * 0.6d)), N.lerp, ref S[923], J.Get(PAL_145, N.glissRock, ref S[924]), (rocky_684 * 0.9d)), N.lerp, ref S[925], J.Get(PAL_145, N.glissShade, ref S[926]), (pth_686 * 0.6d));
if (J.Eq(J.Get(isl_674, N.h, ref S[927]), glissH_108_v)) { _ = J.M(tmpC_147, N.lerp, ref S[928], J.Get(PAL_145, N.glissIce, ref S[929]), (1d - sstep_27((-0.5d), 1.2d, glissMere_106((lx_675 * SC_28), (lz_676 * SC_28)))));
}
_ = (grow_679 = (Val)(0d));
} else if (J.Eq(J.Get(isl_674, N.pal, ref S[930]), (Val)("mum"))) { _ = J.M(J.M(J.M(J.M(J.M(tmpC_147, N.copy, ref S[931], J.Get(PAL_145, N.mumGrass, ref S[932])), N.lerp, ref S[933], J.Get(PAL_145, N.mumClover, ref S[934]), ((1d - sstep_27(0.3d, 0.55d, n_677)) * 0.4d)), N.lerp, ref S[935], J.Get(PAL_145, N.mumFlag, ref S[936]), (rocky_684 * 0.95d)), N.lerp, ref S[937], J.Get(PAL_145, N.mumFlag, ref S[938]), (pth_686 * 0.6d)), N.lerp, ref S[939], J.Get(PAL_145, N.mumClover, ref S[940]), (J.T((J.NN(out Val t47, J.Get(isl_674, N.wet, ref S[941])) ? J.CS(t47, isl_674, lx_675, lz_676) : default(Val))) ? 0.55d : 0d));
} else if (J.Eq(J.Get(isl_674, N.pal, ref S[942]), (Val)("span"))) { _ = J.M(J.M(J.M(J.M(tmpC_147, N.copy, ref S[943], J.Get(PAL_145, N.spanTurf, ref S[944])), N.lerp, ref S[945], J.Get(PAL_145, N.spanHeather, ref S[946]), ((1d - sstep_27(0.3d, 0.55d, n_677)) * 0.45d)), N.lerp, ref S[947], J.Get(PAL_145, N.spanStone, ref S[948]), (rocky_684 * 0.95d)), N.lerp, ref S[949], J.Get(PAL_145, N.spanStone, ref S[950]), (pth_686 * 0.6d));
} else if (J.Eq(J.Get(isl_674, N.pal, ref S[951]), (Val)("sway"))) { _ = J.M(J.M(J.M(J.M(tmpC_147, N.copy, ref S[952], J.Get(PAL_145, N.swayMoss, ref S[953])), N.lerp, ref S[954], J.Get(PAL_145, N.swayLeaf, ref S[955]), ((1d - sstep_27(0.3d, 0.55d, n_677)) * 0.4d)), N.lerp, ref S[956], J.Get(PAL_145, N.swayLoam, ref S[957]), (rocky_684 * 0.9d)), N.lerp, ref S[958], J.Get(PAL_145, N.swayLoam, ref S[959]), (pth_686 * 0.6d));
} else if (J.Eq(J.Get(isl_674, N.pal, ref S[960]), (Val)("slip"))) { _ = J.M(J.M(J.M(J.M(tmpC_147, N.copy, ref S[961], J.Get(PAL_145, N.slipGrass, ref S[962])), N.lerp, ref S[963], J.Get(PAL_145, N.slipOchre, ref S[964]), ((1d - sstep_27(0.3d, 0.55d, n_677)) * 0.45d)), N.lerp, ref S[965], J.Get(PAL_145, N.slipClay, ref S[966]), (rocky_684 * 0.9d)), N.lerp, ref S[967], J.Get(PAL_145, N.slipClay, ref S[968]), (pth_686 * 0.6d));
} else if (J.Eq(J.Get(isl_674, N.pal, ref S[969]), (Val)("lode"))) { _ = J.M(J.M(J.M(J.M(tmpC_147, N.copy, ref S[970], J.Get(PAL_145, N.lodeHeath, ref S[971])), N.lerp, ref S[972], J.Get(PAL_145, N.lodeRust, ref S[973]), ((1d - sstep_27(0.3d, 0.5d, n_677)) * 0.3d)), N.lerp, ref S[974], J.Get(PAL_145, N.lodeSlate, ref S[975]), (rocky_684 * 0.9d)), N.lerp, ref S[976], J.Get(PAL_145, N.lodeSlate, ref S[977]), (pth_686 * 0.5d));
} else if (J.Eq(J.Get(isl_674, N.pal, ref S[978]), (Val)("trun"))) { _ = J.M(J.M(J.M(J.M(tmpC_147, N.copy, ref S[979], J.Get(PAL_145, N.trunGrass, ref S[980])), N.lerp, ref S[981], J.Get(PAL_145, N.trunGravel, ref S[982]), ((1d - sstep_27(0.3d, 0.55d, n_677)) * 0.5d)), N.lerp, ref S[983], J.Get(PAL_145, N.trunRust, ref S[984]), (rocky_684 * 0.85d)), N.lerp, ref S[985], J.Get(PAL_145, N.trunGravel, ref S[986]), (pth_686 * 0.6d));
} else if (J.Eq(J.Get(isl_674, N.pal, ref S[987]), (Val)("wool"))) { _ = J.M(J.M(J.M(J.M(tmpC_147, N.copy, ref S[988], J.Get(PAL_145, N.woolGrass, ref S[989])), N.lerp, ref S[990], J.Get(PAL_145, N.woolHeath, ref S[991]), ((1d - sstep_27(0.28d, 0.5d, n_677)) * 0.55d)), N.lerp, ref S[992], J.Get(PAL_145, N.woolStone, ref S[993]), (rocky_684 * 0.9d)), N.lerp, ref S[994], J.Get(PAL_145, N.woolStone, ref S[995]), (pth_686 * 0.5d));
} else if (J.Eq(J.Get(isl_674, N.pal, ref S[996]), (Val)("weir"))) { _ = J.M(J.M(J.M(J.M(tmpC_147, N.copy, ref S[997], J.Get(PAL_145, N.weirGrass, ref S[998])), N.lerp, ref S[999], J.Get(PAL_145, N.weirMoss, ref S[1000]), ((1d - sstep_27(0.3d, 0.55d, n_677)) * 0.5d)), N.lerp, ref S[1001], J.Get(PAL_145, N.weirStone, ref S[1002]), (rocky_684 * 0.9d)), N.lerp, ref S[1003], J.Get(PAL_145, N.weirStone, ref S[1004]), (pth_686 * 0.5d));
} else if (J.Eq(J.Get(isl_674, N.pal, ref S[1005]), (Val)("tind"))) { _ = J.M(J.M(J.M(J.M(tmpC_147, N.copy, ref S[1006], J.Get(PAL_145, N.tindGrass, ref S[1007])), N.lerp, ref S[1008], J.Get(PAL_145, N.tindRust, ref S[1009]), ((1d - sstep_27(0.3d, 0.55d, n_677)) * 0.5d)), N.lerp, ref S[1010], J.Get(PAL_145, N.tindRock, ref S[1011]), (rocky_684 * 0.85d)), N.lerp, ref S[1012], J.Get(PAL_145, N.tindRock, ref S[1013]), (pth_686 * 0.5d));
} else if (J.Eq(J.Get(isl_674, N.pal, ref S[1014]), (Val)("year"))) { _ = J.M(J.M(J.M(J.M(tmpC_147, N.copy, ref S[1015], J.Get(PAL_145, N.yearGrass, ref S[1016])), N.lerp, ref S[1017], J.Get(PAL_145, N.yearMoss, ref S[1018]), ((1d - sstep_27(0.3d, 0.55d, n_677)) * 0.4d)), N.lerp, ref S[1019], J.Get(PAL_145, N.yearStone, ref S[1020]), (rocky_684 * 0.85d)), N.lerp, ref S[1021], J.Get(PAL_145, N.yearStone, ref S[1022]), (pth_686 * 0.5d));
} else if (J.Eq(J.Get(isl_674, N.pal, ref S[1023]), (Val)("ring"))) { _ = J.M(J.M(J.M(J.M(tmpC_147, N.copy, ref S[1024], J.Get(PAL_145, N.ringGrass, ref S[1025])), N.lerp, ref S[1026], J.Get(PAL_145, N.ringMoss, ref S[1027]), ((1d - sstep_27(0.3d, 0.55d, n_677)) * 0.45d)), N.lerp, ref S[1028], J.Get(PAL_145, N.ringStone, ref S[1029]), (rocky_684 * 0.85d)), N.lerp, ref S[1030], J.Get(PAL_145, N.ringStone, ref S[1031]), (pth_686 * 0.5d));
} else if (J.Eq(J.Get(isl_674, N.pal, ref S[1032]), (Val)("tee"))) { _ = J.M(J.M(J.M(J.M(tmpC_147, N.copy, ref S[1033], J.Get(PAL_145, N.teeGrass, ref S[1034])), N.lerp, ref S[1035], J.Get(PAL_145, N.teeGold, ref S[1036]), ((1d - sstep_27(0.3d, 0.55d, n_677)) * 0.55d)), N.lerp, ref S[1037], J.Get(PAL_145, N.teeClay, ref S[1038]), (rocky_684 * 0.85d)), N.lerp, ref S[1039], J.Get(PAL_145, N.teeClay, ref S[1040]), (pth_686 * 0.5d));
} else if (J.Eq(J.Get(isl_674, N.pal, ref S[1041]), (Val)("bub"))) { _ = J.M(J.M(J.M(J.M(tmpC_147, N.copy, ref S[1042], J.Get(PAL_145, N.bubSand, ref S[1043])), N.lerp, ref S[1044], J.Get(PAL_145, N.bubCoral, ref S[1045]), ((1d - sstep_27(0.3d, 0.5d, n_677)) * 0.35d)), N.lerp, ref S[1046], J.Get(PAL_145, N.bubTeal, ref S[1047]), (rocky_684 * 0.8d)), N.lerp, ref S[1048], J.Get(PAL_145, N.bubTeal, ref S[1049]), (pth_686 * 0.3d));
_ = (grow_679 = (Val)(0d));
} else if (J.Eq(J.Get(isl_674, N.pal, ref S[1050]), (Val)("cap"))) { _ = J.M(J.M(J.M(J.M(tmpC_147, N.copy, ref S[1051], J.Get(PAL_145, N.capMoss, ref S[1052])), N.lerp, ref S[1053], J.Get(PAL_145, N.capLilac, ref S[1054]), ((1d - sstep_27(0.3d, 0.5d, n_677)) * 0.45d)), N.lerp, ref S[1055], J.Get(PAL_145, N.capDark, ref S[1056]), (rocky_684 * 0.9d)), N.lerp, ref S[1057], J.Get(PAL_145, N.capDark, ref S[1058]), (pth_686 * 0.4d));
_ = (grow_679 = (Val)(((J.N(J.Get(isl_674, N.grass, ref S[1059])) * (1d - rocky_684)) * (1d - sstep_27(0.2d, 0.6d, pth_686)))));
}















if (J.Eq(J.Get(isl_674, N.pal, ref S[1060]), (Val)("echo"))) { _ = J.M(J.M(J.M(J.M(tmpC_147, N.copy, ref S[1061], J.Get(PAL_145, N.sage, ref S[1062])), N.lerp, ref S[1063], J.Get(PAL_145, N.mistStone, ref S[1064]), (sstep_27(0.5d, 0.8d, n_677) * 0.5d)), N.lerp, ref S[1065], J.Get(PAL_145, N.sageD, ref S[1066]), (rocky_684 * 0.9d)), N.lerp, ref S[1067], J.Get(PAL_145, N.mistStone, ref S[1068]), (pth_686 * 0.7d));
_ = (grow_679 = (Val)(((J.N(J.Get(isl_674, N.grass, ref S[1069])) * (1d - rocky_684)) * (1d - sstep_27(0.2d, 0.6d, pth_686)))));
}
if (J.Eq(J.Get(isl_674, N.pal, ref S[1070]), (Val)("storm"))) { _ = J.M(J.M(J.M(J.M(tmpC_147, N.copy, ref S[1071], J.Get(PAL_145, N.stormMoss, ref S[1072])), N.lerp, ref S[1073], J.Get(PAL_145, N.slate, ref S[1074]), (sstep_27(0.45d, 0.75d, n_677) * 0.6d)), N.lerp, ref S[1075], J.Get(PAL_145, N.slateDark, ref S[1076]), (rocky_684 * 0.9d)), N.lerp, ref S[1077], J.Get(PAL_145, N.slate, ref S[1078]), (pth_686 * 0.7d));
_ = (grow_679 = (Val)(((J.N(J.Get(isl_674, N.grass, ref S[1079])) * (1d - rocky_684)) * (1d - sstep_27(0.2d, 0.6d, pth_686)))));
}
if (J.Eq(J.Get(isl_674, N.pal, ref S[1080]), (Val)("dune"))) { _ = J.M(J.M(J.M(tmpC_147, N.copy, ref S[1081], J.Get(PAL_145, N.sand, ref S[1082])), N.lerp, ref S[1083], J.Get(PAL_145, N.sandDark, ref S[1084]), (sstep_27(0.4d, 0.75d, n_677) * 0.5d)), N.lerp, ref S[1085], J.Get(PAL_145, N.sandDark, ref S[1086]), (rocky_684 * 0.6d));
_ = (grow_679 = (Val)(0d));
}
if (J.Eq(J.Get(isl_674, N.pal, ref S[1087]), (Val)("moon"))) { _ = J.M(J.M(J.M(J.M(tmpC_147, N.copy, ref S[1088], J.Get(PAL_145, N.moonDust, ref S[1089])), N.lerp, ref S[1090], J.Get(PAL_145, N.moonDark, ref S[1091]), (sstep_27(0.45d, 0.7d, n_677) * 0.6d)), N.lerp, ref S[1092], J.Get(PAL_145, N.moonDark, ref S[1093]), (rocky_684 * 0.5d)), N.lerp, ref S[1094], J.Get(PAL_145, N.moonPale, ref S[1095]), (pth_686 * 0.6d));
_ = (grow_679 = (Val)(0d));
}
if (J.Eq(J.Get(isl_674, N.pal, ref S[1096]), (Val)("bloom"))) { _ = J.M(J.M(J.M(J.M(tmpC_147, N.copy, ref S[1097], J.Get(PAL_145, N.jungle, ref S[1098])), N.lerp, ref S[1099], J.Get(PAL_145, N.jungleB, ref S[1100]), (sstep_27(0.4d, 0.75d, n_677) * 0.8d)), N.lerp, ref S[1101], J.Get(PAL_145, N.rockWarm, ref S[1102]), (rocky_684 * 0.8d)), N.lerp, ref S[1103], J.Get(PAL_145, N.earth, ref S[1104]), (pth_686 * 0.85d));
}
if (J.Eq(J.Get(isl_674, N.pal, ref S[1105]), (Val)("sun"))) { _ = J.M(J.M(J.M(J.M(tmpC_147, N.copy, ref S[1106], J.Get(PAL_145, N.sunStone, ref S[1107])), N.lerp, ref S[1108], J.Get(PAL_145, N.sunVein, ref S[1109]), (sstep_27(0.55d, 0.8d, n_677) * 0.7d)), N.lerp, ref S[1110], J.Get(PAL_145, N.rockWarm, ref S[1111]), (rocky_684 * 0.7d)), N.lerp, ref S[1112], J.Get(PAL_145, N.sunPath, ref S[1113]), (pth_686 * 0.8d));
_ = J.M(tmpC_147, N.lerp, ref S[1114], J.Get(PAL_145, N.sunPath, ref S[1115]), ((1d - sstep_27(10d, 13d, Lib.Hypot(lx_675, lz_676))) * 0.5d));
{ Arr t48 = J.It(SCOURTS_66); for (int it48 = 0; it48 < t48.n; it48++) { Val c_696 = t48.a[it48];
{ _ = J.M(tmpC_147, N.lerp, ref S[1116], J.Get(PAL_145, N.sunPath, ref S[1117]), ((1d - sstep_27(9.5d, 10.5d, Lib.Hypot((lx_675 - J.Xn(c_696, ref S[1118])), (lz_676 - J.Zn(c_696, ref S[1119]))))) * 0.35d));
} } }
_ = (grow_679 = (Val)(0d));
}
if (J.Eq(J.Get(isl_674, N.pal, ref S[1120]), (Val)("rime"))) { _ = J.M(J.M(J.M(J.M(tmpC_147, N.copy, ref S[1121], J.Get(PAL_145, N.snow, ref S[1122])), N.lerp, ref S[1123], J.Get(PAL_145, N.snowShade, ref S[1124]), (sstep_27(0.45d, 0.75d, n_677) * 0.7d)), N.lerp, ref S[1125], J.Get(PAL_145, N.iceRock, ref S[1126]), (rocky_684 * 0.9d)), N.lerp, ref S[1127], J.Get(PAL_145, N.frostPath, ref S[1128]), (pth_686 * 0.7d));
double dl_697 = Lib.Hypot((lx_675 - J.Xn(RLAKE_73, ref S[1129])), (lz_676 - J.Zn(RLAKE_73, ref S[1130])));
_ = J.M(tmpC_147, N.lerp, ref S[1131], J.Get(PAL_145, N.lakeIce, ref S[1132]), ((1d - sstep_27((J.Gn(RLAKE_73, N.r, ref S[1133]) - 1d), (J.Gn(RLAKE_73, N.r, ref S[1134]) + 1.5d), dl_697)) * (1d - ((1d - sstep_27((J.N(J.Get(RLAKE_73, N.isle, ref S[1135])) - 0.5d), J.N(J.Add(J.Get(RLAKE_73, N.isle, ref S[1136]), (Val)(1d))), dl_697)) * 0.8d))));
_ = (grow_679 = (Val)(0d));
}
return J.O(L57, tmpC_147, grow_679);
}
public static Val buildIsland_152(Val isl_698, Val p149_1) { Val grp_699 = J.Def(p149_1) ? p149_1 : (Val)new Three.Group();
double NS_703 = default(double);
Val pos_705 = default(Val);
Val S_700 = (J.T(out Val t49, J.Get(isl_698, N.S, ref S[1137])) ? t49 : (Val)(1d));
double fine_701 = (J.T(J.Get(isl_698, N.far, ref S[1138])) ? 0.45d : 1d);
double NR_702 = Lib.Max(6d, Lib.Round((((J.N(J.Get(isl_698, N.R, ref S[1139])) * J.N(S_700)) * 0.95d) * fine_701)));
NS_703 = Lib.Max(20d, Lib.Round((((J.N(J.Get(isl_698, N.R, ref S[1140])) * J.N(S_700)) * 2.6d) * fine_701)));
Val grow_704 = J.A();
pos_705 = J.A();
Val col_706 = J.A();
Val idx_707 = J.A();
_ = J.M(pos_705, N.push, ref S[1141], 0d, localH_127(isl_698, 0d, 0d), 0d);
Val s0_708 = surface_148(isl_698, 0d, 0d);
_ = J.M(grow_704, N.push, ref S[1142], J.Get(s0_708, N.grow, ref S[1143]));
_ = J.M(col_706, N.push, ref S[1144], J.Get(J.Get(s0_708, N.color, ref S[1145]), N.r, ref S[1146]), J.Get(J.Get(s0_708, N.color, ref S[1147]), N.g, ref S[1148]), J.Get(J.Get(s0_708, N.color, ref S[1149]), N.b, ref S[1150]));
{ double i_720 = 1d;
for (; (i_720 <= NR_702); i_720++) { { { double j_721 = 0d;
for (; (j_721 < NS_703); j_721++) { { double a_722 = (((j_721 / NS_703) * Math.PI) * 2d);
double r_723 = ((i_720 / NR_702) * edgeR_126(isl_698, a_722));
double lx_724 = (Lib.Cos(a_722) * r_723);
double lz_725 = (Lib.Sin(a_722) * r_723);
_ = J.M(pos_705, N.push, ref S[1151], (lx_724 * J.N(S_700)), localH_127(isl_698, lx_724, lz_725), (lz_725 * J.N(S_700)));
Val s_726 = surface_148(isl_698, lx_724, lz_725);
_ = J.M(grow_704, N.push, ref S[1152], J.Get(s_726, N.grow, ref S[1153]));
_ = J.M(col_706, N.push, ref S[1154], J.Get(J.Get(s_726, N.color, ref S[1155]), N.r, ref S[1156]), J.Get(J.Get(s_726, N.color, ref S[1157]), N.g, ref S[1158]), J.Get(J.Get(s_726, N.color, ref S[1159]), N.b, ref S[1160]));
} } }
} } }
_ = J.Set(isl_698, N.field, ref S[1161], J.O(L58, NR_702, NS_703, Lib.Float32Array_from(J.O(L44, J.Len(grow_704)), J.F2((_150, __727, i_728) => J.At(pos_705, ((J.N(i_728) * 3d) + 1d)))), Lib.Float32Array_from(col_706), Lib.Float32Array_from(grow_704)));
double vi_709(double i_729, double j_730) => ((1d + ((i_729 - 1d) * NS_703)) + (j_730 % NS_703));
{ double j_731 = 0d;
for (; (j_731 < NS_703); j_731++) { { _ = J.M(idx_707, N.push, ref S[1162], 0d, vi_709(1d, (j_731 + 1d)), vi_709(1d, j_731));
} } }
{ double i_732 = 1d;
for (; (i_732 < NR_702); i_732++) { { { double j_733 = 0d;
for (; (j_733 < NS_703); j_733++) { { _ = J.M(idx_707, N.push, ref S[1163], vi_709(i_732, j_733), vi_709(i_732, (j_733 + 1d)), vi_709((i_732 + 1d), j_733), vi_709(i_732, (j_733 + 1d)), vi_709((i_732 + 1d), (j_733 + 1d)), vi_709((i_732 + 1d), j_733));
} } }
} } }
Val top_710 = (Val)new Three.BufferGeometry();
_ = J.M(top_710, N.setAttribute, ref S[1164], "position", (Val)new Three.Float32BufferAttribute(pos_705, 3d));
_ = J.M(top_710, N.setAttribute, ref S[1165], "color", (Val)new Three.Float32BufferAttribute(col_706, 3d));
_ = J.M(top_710, N.setIndex, ref S[1166], idx_707);
_ = J.M(top_710, N.computeVertexNormals, ref S[1167]);
Val topMesh_711 = (Val)new Three.Mesh(top_710, M_shaders.patchGround_22((J.Eq(J.Get(isl_698, N.pal, ref S[1168]), (Val)("year")) ? M_shaders.patchSeason_7((Val)new Three.MeshLambertMaterial(J.O(L59, true))) : (Val)new Three.MeshLambertMaterial(J.O(L59, true))), J.GetK(GROUND_OF_150, J.Get(isl_698, N.pal, ref S[1169]))));
_ = J.Set(topMesh_711, N.receiveShadow, ref S[1170], true);
double NU_712 = Lib.Max(5d, Lib.Round((J.Gn(isl_698, N.depth, ref S[1171]) / 3d)));
Val up_713 = J.A();
Val uc_714 = J.A();
Val ui_715 = J.A();
Val rnd_716 = rng_19((J.N(J.Get(isl_698, N.seed, ref S[1172])) * 77d));
{ double k_734 = 0d;
for (; (k_734 <= NU_712); k_734++) { { { double j_735 = 0d;
for (; (j_735 < NS_703); j_735++) { { double a_736 = (((j_735 / NS_703) * Math.PI) * 2d);
double t_737 = (k_734 / NU_712);
double R_738 = edgeR_126(isl_698, a_736);
double jit_739 = ((k_734 == 0d) ? 0d : ((fbm_25(J.N(J.Add((Val)(((Lib.Cos(a_736) * 3d) + (k_734 * 1.7d))), J.Get(isl_698, N.seed, ref S[1173]))), ((Lib.Sin(a_736) * 3d) + (k_734 * 0.9d))) - 0.5d) * 0.5d));
double rr_740 = ((R_738 * (1d - (Lib.Pow(t_737, 1.35d) * 0.97d))) * (1d + (jit_739 * (0.4d + t_737))));
double lx_741 = (Lib.Cos(a_736) * rr_740);
double lz_742 = (Lib.Sin(a_736) * rr_740);
double ex_743 = (Lib.Cos(a_736) * R_738);
double ez_744 = (Lib.Sin(a_736) * R_738);
double y_745 = ((localH_127(isl_698, ex_743, ez_744) - (((J.Gn(isl_698, N.depth, ref S[1174]) * ((J.N(S_700) > 1d) ? 1.3d : 1d)) * Lib.Pow(t_737, 0.8d)) * (1d + (jit_739 * 0.5d)))) - ((k_734 == 0d) ? 0d : 0.2d));
_ = J.M(up_713, N.push, ref S[1175], (lx_741 * J.N(S_700)), y_745, (lz_742 * J.N(S_700)));
double band_746 = ((Lib.Sin(((y_745 * 0.9d) + (jit_739 * 4d))) * 0.5d) + 0.5d);
Val c_747 = ((k_734 == 0d) ? J.M(J.Get(surface_148(isl_698, (ex_743 * 0.99d), (ez_744 * 0.99d)), N.color, ref S[1176]), N.clone, ref S[1177]) : J.M(J.M(J.M(J.Get(PAL_145, N.rockWarm, ref S[1178]), N.clone, ref S[1179]), N.lerp, ref S[1180], J.Get(PAL_145, N.rock, ref S[1181]), band_746), N.lerp, ref S[1182], J.Get(PAL_145, N.rockDark, ref S[1183]), (sstep_27(0.15d, 1d, t_737) * 0.85d)));
if ((k_734 == 1d)) { _ = J.M(c_747, N.lerp, ref S[1184], J.Get(PAL_145, N.rockWarm, ref S[1185]), 0.5d);
}
if (J.Eq(J.Get(isl_698, N.pal, ref S[1186]), (Val)("cinder"))) { _ = J.M(J.M(c_747, N.lerp, ref S[1187], J.Get(PAL_145, N.basaltDark, ref S[1188]), 0.7d), N.lerp, ref S[1189], J.Get(PAL_145, N.glass, ref S[1190]), (band_746 * 0.25d));
}
if (J.Eq(J.Get(isl_698, N.pal, ref S[1191]), (Val)("clock"))) { _ = J.M(J.M(c_747, N.lerp, ref S[1192], J.Get(PAL_145, N.bark, ref S[1193]), 0.6d), N.lerp, ref S[1194], J.Get(PAL_145, N.mossDark, ref S[1195]), ((k_734 <= 1d) ? 0.5d : 0d));
}
if (J.Eq(J.Get(isl_698, N.pal, ref S[1196]), (Val)("rime"))) { _ = J.M(J.M(c_747, N.lerp, ref S[1197], J.Get(PAL_145, N.iceRock, ref S[1198]), 0.65d), N.lerp, ref S[1199], J.Get(PAL_145, N.snowShade, ref S[1200]), (band_746 * 0.2d));
if ((k_734 <= 1d)) { _ = J.M(c_747, N.lerp, ref S[1201], J.Get(PAL_145, N.snow, ref S[1202]), 0.6d);
}
}
if (J.Eq(J.Get(isl_698, N.pal, ref S[1203]), (Val)("dune"))) { _ = J.M(c_747, N.lerp, ref S[1204], J.Get(PAL_145, N.sandDark, ref S[1205]), 0.5d);
}
if (J.Eq(J.Get(isl_698, N.pal, ref S[1206]), (Val)("moon"))) { _ = J.M(c_747, N.lerp, ref S[1207], J.Get(PAL_145, N.moonDark, ref S[1208]), 0.6d);
}
if (J.Eq(J.Get(isl_698, N.pal, ref S[1209]), (Val)("storm"))) { _ = J.M(c_747, N.lerp, ref S[1210], J.Get(PAL_145, N.slateDark, ref S[1211]), 0.6d);
}
if (J.Eq(J.Get(isl_698, N.pal, ref S[1212]), (Val)("prism"))) { _ = J.M(c_747, N.lerp, ref S[1213], J.Get(PAL_145, N.amethystD, ref S[1214]), 0.6d);
}
if (J.Eq(J.Get(isl_698, N.pal, ref S[1215]), (Val)("cap"))) { _ = J.M(c_747, N.lerp, ref S[1216], J.Get(PAL_145, N.capDark, ref S[1217]), 0.6d);
}
if (J.Eq(J.Get(isl_698, N.pal, ref S[1218]), (Val)("bub"))) { _ = J.M(c_747, N.lerp, ref S[1219], J.Get(PAL_145, N.bubTeal, ref S[1220]), 0.6d);
}
if (J.Eq(J.Get(isl_698, N.pal, ref S[1221]), (Val)("roll"))) { _ = J.M(J.M(c_747, N.lerp, ref S[1222], J.Get(PAL_145, N.rollRock, ref S[1223]), 0.6d), N.lerp, ref S[1224], J.Get(PAL_145, N.rollDark, ref S[1225]), ((k_734 <= 1d) ? 0.3d : 0d));
}
if (J.Eq(J.Get(isl_698, N.pal, ref S[1226]), (Val)("gliss"))) { _ = J.M(J.M(c_747, N.lerp, ref S[1227], J.Get(PAL_145, N.glissRock, ref S[1228]), 0.6d), N.lerp, ref S[1229], J.Get(PAL_145, N.glissShade, ref S[1230]), ((k_734 <= 1d) ? 0.4d : 0d));
}
if (J.Eq(J.Get(isl_698, N.pal, ref S[1231]), (Val)("mum"))) { _ = J.M(J.M(c_747, N.lerp, ref S[1232], J.Get(PAL_145, N.mumFlag, ref S[1233]), 0.6d), N.lerp, ref S[1234], J.Get(PAL_145, N.mumDark, ref S[1235]), ((k_734 <= 1d) ? 0.3d : 0d));
}
if (J.Eq(J.Get(isl_698, N.pal, ref S[1236]), (Val)("span"))) { _ = J.M(J.M(c_747, N.lerp, ref S[1237], J.Get(PAL_145, N.spanStone, ref S[1238]), 0.6d), N.lerp, ref S[1239], J.Get(PAL_145, N.spanDark, ref S[1240]), ((k_734 <= 1d) ? 0.3d : 0d));
}
if (J.Eq(J.Get(isl_698, N.pal, ref S[1241]), (Val)("sway"))) { _ = J.M(J.M(c_747, N.lerp, ref S[1242], J.Get(PAL_145, N.swayLoam, ref S[1243]), 0.6d), N.lerp, ref S[1244], J.Get(PAL_145, N.swayDark, ref S[1245]), ((k_734 <= 1d) ? 0.3d : 0d));
}
if (J.Eq(J.Get(isl_698, N.pal, ref S[1246]), (Val)("slip"))) { _ = J.M(J.M(c_747, N.lerp, ref S[1247], J.Get(PAL_145, N.slipClay, ref S[1248]), 0.6d), N.lerp, ref S[1249], J.Get(PAL_145, N.slipDark, ref S[1250]), ((k_734 <= 1d) ? 0.3d : 0d));
}
if (J.Eq(J.Get(isl_698, N.pal, ref S[1251]), (Val)("lode"))) { _ = J.M(J.M(c_747, N.lerp, ref S[1252], J.Get(PAL_145, N.lodeSlate, ref S[1253]), 0.6d), N.lerp, ref S[1254], J.Get(PAL_145, N.lodeDark, ref S[1255]), ((k_734 <= 1d) ? 0.3d : 0d));
}
if (J.Eq(J.Get(isl_698, N.pal, ref S[1256]), (Val)("trun"))) { _ = J.M(J.M(c_747, N.lerp, ref S[1257], J.Get(PAL_145, N.trunRust, ref S[1258]), 0.55d), N.lerp, ref S[1259], J.Get(PAL_145, N.trunDark, ref S[1260]), ((k_734 <= 1d) ? 0.3d : 0d));
}
if (J.Eq(J.Get(isl_698, N.pal, ref S[1261]), (Val)("wool"))) { _ = J.M(J.M(c_747, N.lerp, ref S[1262], J.Get(PAL_145, N.woolStone, ref S[1263]), 0.6d), N.lerp, ref S[1264], J.Get(PAL_145, N.woolDark, ref S[1265]), ((k_734 <= 1d) ? 0.3d : 0d));
}
if (J.Eq(J.Get(isl_698, N.pal, ref S[1266]), (Val)("weir"))) { _ = J.M(J.M(c_747, N.lerp, ref S[1267], J.Get(PAL_145, N.weirStone, ref S[1268]), 0.6d), N.lerp, ref S[1269], J.Get(PAL_145, N.weirDark, ref S[1270]), ((k_734 <= 1d) ? 0.3d : 0d));
}
if (J.Eq(J.Get(isl_698, N.pal, ref S[1271]), (Val)("tind"))) { _ = J.M(J.M(c_747, N.lerp, ref S[1272], J.Get(PAL_145, N.tindRock, ref S[1273]), 0.55d), N.lerp, ref S[1274], J.Get(PAL_145, N.tindDark, ref S[1275]), ((k_734 <= 1d) ? 0.35d : 0d));
}
if (J.Eq(J.Get(isl_698, N.pal, ref S[1276]), (Val)("year"))) { _ = J.M(J.M(c_747, N.lerp, ref S[1277], J.Get(PAL_145, N.yearStone, ref S[1278]), 0.55d), N.lerp, ref S[1279], J.Get(PAL_145, N.yearDark, ref S[1280]), ((k_734 <= 1d) ? 0.35d : 0d));
}
if (J.Eq(J.Get(isl_698, N.pal, ref S[1281]), (Val)("ring"))) { _ = J.M(J.M(c_747, N.lerp, ref S[1282], J.Get(PAL_145, N.ringStone, ref S[1283]), 0.55d), N.lerp, ref S[1284], J.Get(PAL_145, N.ringDark, ref S[1285]), ((k_734 <= 1d) ? 0.35d : 0d));
}
if (J.Eq(J.Get(isl_698, N.pal, ref S[1286]), (Val)("tee"))) { _ = J.M(J.M(c_747, N.lerp, ref S[1287], J.Get(PAL_145, N.teeClay, ref S[1288]), 0.5d), N.lerp, ref S[1289], J.Get(PAL_145, N.teeDark, ref S[1290]), ((k_734 <= 1d) ? 0.3d : 0d));
}
if (J.Eq(J.Get(isl_698, N.pal, ref S[1291]), (Val)("echo"))) { _ = J.M(J.M(c_747, N.lerp, ref S[1292], J.Get(PAL_145, N.sageD, ref S[1293]), 0.5d), N.lerp, ref S[1294], J.Get(PAL_145, N.mistStone, ref S[1295]), ((k_734 <= 1d) ? 0.3d : 0d));
}
if (J.Eq(J.Get(isl_698, N.pal, ref S[1296]), (Val)("bloom"))) { _ = J.M(J.M(c_747, N.lerp, ref S[1297], J.Get(PAL_145, N.earth, ref S[1298]), 0.4d), N.lerp, ref S[1299], J.Get(PAL_145, N.jungle, ref S[1300]), ((k_734 <= 1d) ? 0.5d : 0d));
}
if (J.Eq(J.Get(isl_698, N.pal, ref S[1301]), (Val)("sun"))) { _ = J.M(J.M(c_747, N.lerp, ref S[1302], J.Get(PAL_145, N.sunVein, ref S[1303]), 0.45d), N.lerp, ref S[1304], J.Get(PAL_145, N.sunStone, ref S[1305]), ((k_734 <= 1d) ? 0.6d : 0d));
}
if (J.Eq(J.Get(isl_698, N.pal, ref S[1306]), (Val)("tide"))) { _ = J.M(J.M(c_747, N.lerp, ref S[1307], J.Get(PAL_145, N.shoreRock, ref S[1308]), 0.6d), N.lerp, ref S[1309], J.Get(PAL_145, N.sand, ref S[1310]), ((k_734 <= 1d) ? 0.4d : 0d));
}
_ = J.M(uc_714, N.push, ref S[1311], J.Get(c_747, N.r, ref S[1312]), J.Get(c_747, N.g, ref S[1313]), J.Get(c_747, N.b, ref S[1314]));
_ = J.C(rnd_716);
} } }
} } }
double uv_717(double k_748, double j_749) => ((k_748 * NS_703) + (j_749 % NS_703));
{ double k_750 = 0d;
for (; (k_750 < NU_712); k_750++) { { { double j_751 = 0d;
for (; (j_751 < NS_703); j_751++) { { _ = J.M(ui_715, N.push, ref S[1315], uv_717(k_750, j_751), uv_717((k_750 + 1d), j_751), uv_717(k_750, (j_751 + 1d)), uv_717(k_750, (j_751 + 1d)), uv_717((k_750 + 1d), j_751), uv_717((k_750 + 1d), (j_751 + 1d)));
} } }
} } }
Val under_718 = (Val)new Three.BufferGeometry();
_ = J.M(under_718, N.setAttribute, ref S[1316], "position", (Val)new Three.Float32BufferAttribute(up_713, 3d));
_ = J.M(under_718, N.setAttribute, ref S[1317], "color", (Val)new Three.Float32BufferAttribute(uc_714, 3d));
_ = J.M(under_718, N.setIndex, ref S[1318], ui_715);
if (!J.T(J.Get(isl_698, N.pal, ref S[1319]))) { _ = (under_718 = J.M(under_718, N.toNonIndexed, ref S[1320]));
}
_ = J.M(under_718, N.computeVertexNormals, ref S[1321]);
Val underMesh_719 = (Val)new Three.Mesh(under_718, M_shaders.patchRock_23((Val)new Three.MeshLambertMaterial(J.O(L60, true, !J.T(J.Get(isl_698, N.pal, ref S[1322])))), !!J.T(J.Get(isl_698, N.pal, ref S[1323])), false));
_ = J.Set(underMesh_719, N.castShadow, ref S[1324], false);
_ = J.Set(underMesh_719, N.receiveShadow, ref S[1325], true);
_ = J.M(grp_699, N.add, ref S[1326], topMesh_711, underMesh_719);
_ = J.M(J.Get(grp_699, N.position, ref S[1327]), N.set, ref S[1328], J.Get(isl_698, N.cx, ref S[1329]), J.Get(isl_698, N.cy, ref S[1330]), J.Get(isl_698, N.cz, ref S[1331]));
_ = J.Set(J.Get(grp_699, N.userData, ref S[1334]), N.isle, ref S[1335], J.Get(isl_698, N.id, ref S[1333]));
_ = J.Set(J.Get(topMesh_711, N.userData, ref S[1337]), N.top, ref S[1338], true);
return grp_699;
}
public static Val instanced_153(Val scene_752, Val model_753, Val mats_754, bool shadow_755) { Val out_756 = default(Val);
_ = J.M(model_753, N.updateMatrixWorld, ref S[1339], true);
out_756 = J.A();
_ = J.M(model_753, N.traverse, ref S[1340], J.F1((_154, o_757) => { Val im_758 = default(Val);
Val m_759 = default(Val);
if (!J.T(J.Get(o_757, N.isMesh, ref S[1341]))) { return default(Val);
}
im_758 = (Val)new Three.InstancedMesh(J.Get(o_757, N.geometry, ref S[1342]), M_shaders.patchLit_16(J.Get(o_757, N.material, ref S[1343])), J.Len(mats_754));
m_759 = (Val)new Three.Matrix4();
_ = J.M(mats_754, N.forEach, ref S[1344], J.F2((_155, pm_760, i_761) => { _ = J.M(m_759, N.multiplyMatrices, ref S[1345], pm_760, J.Get(o_757, N.matrixWorld, ref S[1346]));
_ = J.M(im_758, N.setMatrixAt, ref S[1347], i_761, m_759);
return default(Val);
}));
_ = J.Set(im_758, N.castShadow, ref S[1348], shadow_755);
_ = J.Set(im_758, N.receiveShadow, ref S[1349], true);
_ = J.Set(im_758, N.frustumCulled, ref S[1350], false);
_ = J.M(scene_752, N.add, ref S[1351], im_758);
_ = J.M(out_756, N.push, ref S[1352], im_758);
return default(Val);
}));
return out_756;
}
public static Val placeModel_154(Val scene_762, Val model_763, Val pos_764, double scale_765, double rotY_766, bool shadow_767) { Val o_768 = J.M(model_763, N.clone, ref S[1353], true);
_ = M_shaders.patchTree_26(o_768);
_ = J.M(J.Get(o_768, N.position, ref S[1354]), N.copy, ref S[1355], pos_764);
_ = J.M(J.Get(o_768, N.scale, ref S[1356]), N.setScalar, ref S[1357], scale_765);
_ = J.Set(J.Get(o_768, N.rotation, ref S[1359]), N.y, ref S[1360], rotY_766);
_ = J.M(o_768, N.traverse, ref S[1361], J.F1((_157, c_769) => { if (J.T(J.Get(c_769, N.isMesh, ref S[1362]))) { _ = J.Set(c_769, N.castShadow, ref S[1363], shadow_767);
_ = J.Set(c_769, N.receiveShadow, ref S[1364], true);
}
return default(Val);
}));
_ = J.M(scene_762, N.add, ref S[1365], o_768);
return o_768;
}
public static Val placeProp_155(Val scene_770, Val model_771, string id_772, double lx_773, double lz_774, double s_775, double ry_776, double cr_777) { Val p_778 = P_134((Val)(id_772), lx_773, lz_774, (-0.05d));
Val o_779 = placeModel_154(scene_770, model_771, p_778, s_775, ry_776, true);
if (J.T(cr_777)) { _ = J.M(colliders_141, N.push, ref S[1366], J.O(L61, J.X(p_778, ref S[1367]), J.Z(p_778, ref S[1368]), cr_777, (J.Yn(p_778, ref S[1369]) + 6d)));
}
return o_779;
}
public static Val fieldAt_158(Val isl_780, double k_781, double ang_782) { Val NS_784 = default(Val);
Val t53 = J.Get(isl_780, N.field, ref S[1370]);
Val NR_783 = J.Get(t53, N.NR, ref S[1371]);
NS_784 = J.Get(t53, N.NS, ref S[1372]);
Val y_785 = J.Get(t53, N.y, ref S[1373]);
Val col_786 = J.Get(t53, N.col, ref S[1374]);
Val grow_787 = J.Get(t53, N.grow, ref S[1375]);
double fi_788 = Lib.Min((J.N(NR_783) - 0.001d), (k_781 * J.N(NR_783)));
double fj_789 = ((ang_782 / 6.283185307d) * J.N(NS_784));
double i_790 = Math.Floor(fi_788);
double j_791 = Math.Floor(fj_789);
double u_792 = (fi_788 - i_790);
double v_793 = (fj_789 - j_791);
double at_794(double a_797, double b_798) => ((a_797 == 0d) ? 0d : ((1d + ((a_797 - 1d) * J.N(NS_784))) + (b_798 % J.N(NS_784))));
Val p_795 = J.A(at_794(i_790, j_791), at_794(i_790, (j_791 + 1d)), at_794((i_790 + 1d), j_791), at_794((i_790 + 1d), (j_791 + 1d)));
Val w_796 = J.A(((1d - u_792) * (1d - v_793)), ((1d - u_792) * v_793), (u_792 * (1d - v_793)), (u_792 * v_793));
_ = J.Set(FA_157, N.y, ref S[1380], J.Set(FA_157, N.r, ref S[1379], J.Set(FA_157, N.g, ref S[1378], J.Set(FA_157, N.b, ref S[1377], J.Set(FA_157, N.grow, ref S[1376], 0d)))));
{ double q_799 = 0d;
for (; (q_799 < 4d); q_799++) { { Val n_800 = J.At(p_795, q_799);
Val m_801 = J.At(w_796, q_799);
_ = J.Set(FA_157, N.y, ref S[1382], (J.Yn(FA_157, ref S[1381]) + (J.N(J.GetK(y_785, n_800)) * J.N(m_801))));
_ = J.Set(FA_157, N.grow, ref S[1384], J.Add(J.Get(FA_157, N.grow, ref S[1383]), (Val)((J.N(J.GetK(grow_787, n_800)) * J.N(m_801)))));
_ = J.Set(FA_157, N.r, ref S[1386], (J.Gn(FA_157, N.r, ref S[1385]) + (J.N(J.At(col_786, (J.N(n_800) * 3d))) * J.N(m_801))));
_ = J.Set(FA_157, N.g, ref S[1388], J.Add(J.Get(FA_157, N.g, ref S[1387]), (Val)((J.N(J.At(col_786, ((J.N(n_800) * 3d) + 1d))) * J.N(m_801)))));
_ = J.Set(FA_157, N.b, ref S[1390], J.Add(J.Get(FA_157, N.b, ref S[1389]), (Val)((J.N(J.At(col_786, ((J.N(n_800) * 3d) + 2d))) * J.N(m_801)))));
} } }
return FA_157;
}
public static Val worldKey_159(Val l_802) { if (!J.T(l_802)) { return (Val)("wisp");
}
if (J.Eq(l_802, (Val)("sun"))) { return (Val)("sun");
}
if (J.T(J.M(l_802, N.startsWith, ref S[1391], "road-"))) { _ = (l_802 = J.M(l_802, N.slice, ref S[1392], 5d));
}
return (J.T(J.M(CINDER_ISLES_34, N.includes, ref S[1393], l_802)) ? (Val)("cinder") : (J.T(J.M(SOLO_64, N.includes, ref S[1394], l_802)) ? l_802 : (Val)("wisp")));
}
public static Val groundJobs_160(Val w_803) { return J.M((J.T(out Val t54, J.Get(world_156, N.grounds, ref S[1395])) ? t54 : J.A()), N.filter, ref S[1396], J.F1((_163, q_804) => (Val)((!J.T(J.Get(q_804, N.done, ref S[1397])) && J.Eq(J.Get(q_804, N.w, ref S[1398]), w_803)))));
}
public static Val makeGround_161(Val q_805) { _ = J.Set(q_805, N.done, ref S[1399], true);
_ = buildIsland_152(J.Get(q_805, N.isl, ref S[1400]), J.Get(q_805, N.grp, ref S[1401]));
return default(Val);
}
public static bool growOne_162(Val w_806) { Val jobs_807 = J.Get(world_156, N.grassJobs, ref S[1402]);
double bi_808 = J.N(J.M(jobs_807, N.findIndex, ref S[1403], J.F1((_166, j_814) => (Val)(J.Eq(J.Get(j_814, N.w, ref S[1404]), w_806)))));
if ((bi_808 < 0d)) { return false;
}
Val j_809 = J.At(jobs_807, bi_808);
Val isl_810 = J.Get(j_809, N.isl, ref S[1405]);
Val R_811 = J.Get(j_809, N.R, ref S[1406]);
Val S_812 = J.Get(j_809, N.S, ref S[1407]);
while (J.Lt(J.Get(j_809, N.n, ref S[1410]), J.Get(j_809, N.count, ref S[1411]))) { _ = (J.N(J.Set(j_809, N.n, ref S[1413], J.N(J.Get(j_809, N.n, ref S[1412])) + 1d)) - 1d);
double a_815 = (J.N(J.C(R_811)) * 6.28d);
double r_816 = ((Math.Sqrt(J.N(J.C(R_811))) * edgeR_126(isl_810, a_815)) * 0.985d);
double lx_817 = (Lib.Cos(a_815) * r_816);
double lz_818 = (Lib.Sin(a_815) * r_816);
Val s_819 = fieldAt_158(isl_810, (r_816 / edgeR_126(isl_810, a_815)), a_815);
if (((J.Gt(J.C(R_811), J.Get(s_819, N.grow, ref S[1415])) || J.T((J.NN(out Val t56, J.Get(isl_810, N.wet, ref S[1416])) ? J.CS(t56, isl_810, lx_817, lz_818) : default(Val)))) || J.T((J.NN(out Val t57, J.Get(world_156, N.taken, ref S[1417])) ? J.CS(t57, world_156, (J.Gn(isl_810, N.cx, ref S[1418]) + (lx_817 * J.N(S_812))), (J.Gn(isl_810, N.cz, ref S[1419]) + (lz_818 * J.N(S_812)))) : default(Val))))) { continue;
}
double tall_820 = fbm_25(((lx_817 * 0.15d) + 5d), J.N(J.Add((Val)((lz_818 * 0.15d)), J.Get(isl_810, N.seed, ref S[1420]))));
_ = J.M((J.NN(out Val t58, J.Get(j_809, N.blades, ref S[1421])) ? t58 : (Val)J.Set(j_809, N.blades, ref S[1422], J.A())), N.push, ref S[1423], J.O(L62, (J.Gn(isl_810, N.cx, ref S[1424]) + (lx_817 * J.N(S_812))), ((J.Gn(isl_810, N.cy, ref S[1425]) + J.Yn(s_819, ref S[1426])) - 0.03d), (J.Gn(isl_810, N.cz, ref S[1427]) + (lz_818 * J.N(S_812))), ((((0.24d + (tall_820 * 0.5d)) + (J.N(J.C(R_811)) * 0.16d)) * 1.1d) * J.N((J.T(out Val t59, J.Get(isl_810, N.turf, ref S[1428])) ? t59 : (Val)(1d)))), (J.N(J.C(R_811)) * 6.28d), J.Get(s_819, N.r, ref S[1429]), J.Get(s_819, N.g, ref S[1430]), J.Get(s_819, N.b, ref S[1431])));
}
Val gm_813 = M_shaders.makeGrass_35((J.T(out Val t60, J.Get(j_809, N.blades, ref S[1432])) ? t60 : J.A()), J.Get(world_156, N.quality, ref S[1433]));
_ = J.Set(gm_813, N.userData, ref S[1439], J.O(L63, J.Get(isl_810, N.cx, ref S[1434]), J.Get(isl_810, N.cz, ref S[1435]), (J.N(J.Get(isl_810, N.R, ref S[1436])) * J.N(S_812)), J.Get(isl_810, N.id, ref S[1437]), J.GetK(J.A(J.A(16d, 62d, 0.22d), J.A(24d, 90d, 0.35d), J.A(40d, 130d, 0.6d)), J.Get(world_156, N.quality, ref S[1438]))));
if (J.Eq(J.Get(isl_810, N.pal, ref S[1440]), (Val)("year"))) { _ = J.Set(J.Get(J.Get(J.Get(gm_813, N.material, ref S[1444]), N.uniforms, ref S[1445]), N.uSeasonOn, ref S[1446]), N.value, ref S[1447], 1d);
}
if (J.Eq(J.Get(isl_810, N.id, ref S[1448]), (Val)("main"))) { _ = J.Set(J.Get(J.Get(J.Get(gm_813, N.material, ref S[1452]), N.uniforms, ref S[1453]), N.uGold, ref S[1454]), N.value, ref S[1455], 1d);
}
_ = J.M(J.Get(world_156, N.scene, ref S[1456]), N.add, ref S[1457], gm_813);
_ = J.M(J.Get(world_156, N.grassMeshes, ref S[1458]), N.push, ref S[1459], gm_813);
if (J.NN(out Val t63, J.Get(world_156, N.onGrass, ref S[1460]))) { _ = J.CS(t63, world_156, gm_813); }
_ = J.M(jobs_807, N.splice, ref S[1461], bi_808, 1d);
_ = J.Set(J.Get(gm_813, N.userData, ref S[1463]), N.job, ref S[1464], j_809);
_ = J.Set(j_809, N.blades, ref S[1465], Val.Null);
return true;
}
public static Val mowFar_163(Val pos_821) { if (J.T(J.Get(world_156, N.hold, ref S[1466]))) { return default(Val);
}
{ double i_822 = (J.Len(J.Get(world_156, N.grassMeshes, ref S[1467])) - 1d);
for (; (i_822 >= 0d); i_822--) { { Val gm_823 = J.At(J.Get(world_156, N.grassMeshes, ref S[1468]), i_822);
Val j_824 = J.Get(J.Get(gm_823, N.userData, ref S[1469]), N.job, ref S[1470]);
if ((Lib.Hypot((J.Xn(pos_821, ref S[1479]) - J.Xn(J.Get(gm_823, N.userData, ref S[1480]), ref S[1481])), (J.Zn(pos_821, ref S[1482]) - J.Zn(J.Get(gm_823, N.userData, ref S[1483]), ref S[1484]))) < J.N(J.Add((Val)(1500d), J.Get(J.Get(gm_823, N.userData, ref S[1485]), N.R, ref S[1486]))))) { continue;
}
_ = J.M(J.Get(world_156, N.scene, ref S[1487]), N.remove, ref S[1488], gm_823);
{ Arr t65 = J.It(J.Get(gm_823, N.children, ref S[1489])); for (int it65 = 0; it65 < t65.n; it65++) { Val c_825 = t65.a[it65];
{ _ = J.M(J.Get(c_825, N.geometry, ref S[1490]), N.dispose, ref S[1491]);
} } }
_ = J.M(J.Get(gm_823, N.material, ref S[1492]), N.dispose, ref S[1493]);
_ = J.M(J.Get(world_156, N.grassMeshes, ref S[1494]), N.splice, ref S[1495], i_822, 1d);
_ = J.Set(j_824, N.n, ref S[1496], 0d);
_ = J.Set(j_824, N.R, ref S[1499], rng_19((555d + (J.N(J.Get(J.Get(j_824, N.isl, ref S[1497]), N.seed, ref S[1498])) * 7919d))));
_ = J.M(J.Get(world_156, N.grassJobs, ref S[1500]), N.push, ref S[1501], j_824);
} } }
return default(Val);
}
public static Val buildWorld_164(Val scene_826, Val assets_827, double quality_828) { Val R_829 = default(Val);
Val spots_831 = default(Val);
Val keepClear_835 = default(Val);
Val lh_862 = default(Val);
Val wm_874 = default(Val);
R_829 = rng_19(1234d);
_ = J.Set(world_156, N.grounds, ref S[1505], J.M(ISLANDS_116, N.map, ref S[1502], J.F1((_169, isl_875) => { Val grp_876 = (Val)new Three.Group();
_ = J.M(scene_826, N.add, ref S[1503], grp_876);
return J.O(L64, isl_875, grp_876, worldKey_159(LEVEL_OF_120(J.Get(isl_875, N.id, ref S[1504]))), false);
})));
Val far_830 = J.A(J.O(L65, "far1", (-60d), 26d, (-470d), 110d, 70d, 11d, 0.1d, 1d, J.A(), J.F2((_170, x_877, z_878) => (Val)((((34d * g_26(J.N(J.Add(x_877, (Val)(20d))), J.N(z_878), 30d)) + (22d * g_26((J.N(x_877) - 40d), J.N(J.Add(z_878, (Val)(20d))), 22d))) + ((fbm_25((J.N(x_877) * 0.03d), (J.N(z_878) * 0.03d)) - 0.5d) * 8d))))), J.O(L65, "far2", 390d, (-8d), (-330d), 60d, 44d, 12d, 0.11d, 1d, J.A(), J.F2((_171, x_879, z_880) => (Val)(((26d * g_26(J.N(x_879), J.N(z_880), 18d)) + ((fbm_25((J.N(x_879) * 0.04d), (J.N(z_880) * 0.04d)) - 0.5d) * 6d))))), J.O(L65, "far3", (-300d), 40d, (-140d), 44d, 36d, 13d, 0.12d, 1d, J.A(), J.F2((_172, x_881, z_882) => (Val)(((15d * g_26(J.N(J.Add(x_881, (Val)(8d))), J.N(z_882), 12d)) + ((fbm_25((J.N(x_881) * 0.05d), (J.N(z_882) * 0.05d)) - 0.5d) * 5d))))), J.O(L65, "far4", 175d, 60d, 300d, 36d, 30d, 14d, 0.12d, 1d, J.A(), J.F2((_173, x_883, z_884) => (Val)((10d * g_26(J.N(x_883), J.N(z_884), 10d))))));
{ Arr t66 = J.It(far_830); for (int it66 = 0; it66 < t66.n; it66++) { Val f_885 = t66.a[it66];
{ _ = J.M(scene_826, N.add, ref S[1506], buildIsland_152((Val)J.O0().Spread(f_885).Put(N.far, true), default(Val)));
} } }
{ double i_886 = 0d;
for (; (i_886 < 14d); i_886++) { { double cxx_889 = default(double);
double czz_890 = default(double);
double a_887 = (J.N(J.C(R_829)) * 6.28d);
double d_888 = (70d + (J.N(J.C(R_829)) * 220d));
cxx_889 = (Lib.Cos(a_887) * d_888);
czz_890 = ((-88d) + (Lib.Sin(a_887) * d_888));
Val near_891 = (J.T(out Val t67, J.M(ISLANDS_116, N.some, ref S[1507], J.F1((_174, isl_892) => (Val)((Lib.Hypot((cxx_889 - J.Gn(isl_892, N.cx, ref S[1512])), (czz_890 - J.Gn(isl_892, N.cz, ref S[1513]))) < (((J.N(J.Get(isl_892, N.R, ref S[1514])) * J.N((J.T(out Val t69, J.Get(isl_892, N.S, ref S[1515])) ? t69 : (Val)(1d)))) * 1.2d) + 14d)))))) ? t67 : J.M(LANES_139, N.some, ref S[1516], J.F1((_175, p175_0) => { Val p_893 = J.At(p175_0, 0d);
Val q_894 = J.At(p175_0, 1d);
return (Val)((segDist_140(cxx_889, czz_890, p_893, q_894) < 30d)); })));
if (J.T(near_891)) { _ = J.C(R_829);
_ = J.C(R_829);
_ = J.C(R_829);
continue;
}
_ = J.M(scene_826, N.add, ref S[1517], buildIsland_152(J.O(L65, ("crumb" + J.S(i_886)), (Lib.Cos(a_887) * d_888), ((-10d) + (J.N(J.C(R_829)) * 50d)), czz_890, (2d + (J.N(J.C(R_829)) * 5d)), (4d + (J.N(J.C(R_829)) * 7d)), (20d + i_886), 0.14d, 1d, J.A(), J.F0((_176) => (Val)(0d))), default(Val)));
} } }
spots_831 = (Val)J.O0();
Val TS_832(Val id_895) => (J.NN(out Val t71, J.GetK(spots_831, J.Tmp(out Val t70, LEVEL_OF_120(id_895)))) ? t71 : (Val)J.SetK(spots_831, t70, J.O(L66, J.A(), J.A(), J.A(J.A(), J.A(), J.A(), J.A(), J.A()))));
Val RS_833(string id_896) => J.Get(TS_832((Val)(id_896)), N.rocks, ref S[1518]);
Val M_834(Val p_897, Val s_898, Val ry_899, double sy_900) => J.M((Val)new Three.Matrix4(), N.compose, ref S[1519], p_897, J.M((Val)new Three.Quaternion(), N.setFromAxisAngle, ref S[1520], (Val)new Three.Vector3(0d, 1d, 0d), ry_899), (Val)new Three.Vector3(s_898, (J.N(s_898) * sy_900), s_898));
keepClear_835 = (Val)J.A0().Add(J.A("home", 0d, 0d, 30d)).Add(J.A("main", 0d, 0d, 12d)).Add(J.A("main", 6d, 34d, 6d)).Add(J.A("main", 22d, (-30d), 9d)).Add(J.A("main", (-26d), (-8d), 13d)).Add(J.A("main", J.Get(POND_84, N.lx, ref S[1521]), J.Get(POND_84, N.lz, ref S[1522]), 12d)).Add(J.A("main", (-4d), (-40d), 9d)).Add(J.A("main", 14d, 26d, 9d)).Add(J.A("main", (-14d), 30d, 7d)).Add(J.A("main", 0d, 46d, 8d)).Add(J.A("perch", 0d, 0d, 4d)).Add(J.A("crown", 0d, 0d, 3.5d)).Add(J.A("mist", 0d, 0d, 22d)).Add(J.A("mist", (-41d), 0d, 8d)).Add(J.A("mist", (-24d), 5d, 6d)).Add(J.A("mist", 4d, 28d, 7d)).Add(J.A("mist", 24d, (-22d), 11d)).Add(J.A("mist", 14d, (-27d), 6d)).Add(J.A("mist", (-20d), 26d, 8d)).Add(J.A("ledge", 0d, 0d, 3.5d)).Add(J.A("gale", 0d, 0d, 11d)).Add(J.A("gale", 36d, 0d, 8d)).Add(J.A("gale", (-7d), (-9d), 5d)).Add(J.A("gale", 15d, 15d, 5d)).Add(J.A("gale", 24d, 8d, 7d)).AddAll(J.M(CRESTS_80, N.map, ref S[1523], J.F1((_180, c_901) => J.A("gale", (J.Gn(c_901, N.lx, ref S[1524]) / SC_28), (J.Gn(c_901, N.lz, ref S[1525]) / SC_28), 8d)))).Add(J.A("dusk", 0d, 4d, 9d)).Add(J.A("dusk", 0d, (-38d), 8d)).Add(J.A("dusk", (-26d), (-6d), 7d)).Add(J.A("dusk", 26d, 2d, 10d)).Add(J.A("dusk", 0d, 33d, 8d)).Add(J.A("main", 35d, (-10d), 11d)).Add(J.A("main", (-36d), 16d, 11d)).Add(J.A("main", (-12d), 6d, 5d)).Add(J.A("main", (-36d), (-6d), 9d)).Add(J.A("main", (-26d), 8d, 6d)).Add(J.A("mist", 31d, 12d, 10d)).Add(J.A("mist", 4d, (-36d), 6d)).Add(J.A("mist", (-33d), (-19d), 10d)).Add(J.A("gale", 16d, (-14d), 5d)).Add(J.A("gale", 4d, (-14d), 5d)).Add(J.A("gale", 26d, (-12d), 4d)).Add(J.A("gale", (-24d), (-4d), 6d)).Add(J.A("gale", (-16d), 6d, 5d)).Add(J.A("gale", (-25d), 15d, 13d)).Add(J.A("dusk", (-25d), 27d, 10d)).Add(J.A("dusk", 22d, (-28d), 6d)).Add(J.A("hush", 20d, 11d, 11d)).Add(J.A("hush", (-24d), 8d, 4d)).Add(J.A("hush", (-18d), 18d, 4d)).Add(J.A("hush", (-4d), 26d, 4d)).Add(J.A("hush", 12d, 24d, 4d)).Add(J.A("hush", 26d, (-6d), 4d)).Add(J.A("hush", 14d, (-22d), 4d)).Add(J.A("hush", (-6d), (-26d), 4d)).Add(J.A("hush", (-22d), (-14d), 4d)).Add(J.A("main", (-14d), (-28d), 8d)).Add(J.A("mist", (-12d), (-24d), 11d)).Add(J.A("gale", (-18d), (-22d), 10d)).Add(J.A("dusk", 14d, 12d, 9d)).Add(J.A("main", 16d, (-14d), 10d)).Add(J.A("mist", 18d, 14d, 5d)).Add(J.A("gale", (-6d), 26d, 7d)).Add(J.A("dusk", (-20d), (-26d), 6d)).Add(J.A("dusk", 26d, 18d, 2d)).Add(J.A("dusk", 20d, (-16d), 2d)).Add(J.A("dusk", (-8d), (-26d), 2d)).Add(J.A("dusk", (-30d), (-16d), 2d)).Add(J.A("dusk", (-14d), 4d, 2d)).Add(J.A("hush", 0d, 0d, 10d)).Add(J.A("hush", (-30d), 0d, 8d)).Add(J.A("hush", (-15d), (-3d), 5d)).AddAll(J.M(HUSH_TIERS_81, N.map, ref S[1526], J.F1((_181, t_902) => J.A("hush", (J.Gn(t_902, N.lx, ref S[1527]) / SC_28), (J.Gn(t_902, N.lz, ref S[1528]) / SC_28), 6d))));
Val clear_836(string id_903, double lx_904, double lz_905) => J.M(keepClear_835, N.some, ref S[1529], J.F1((_183, k_906) => (Val)((J.Eq(J.At(k_906, 0d), (Val)(id_903)) && (Lib.Hypot((lx_904 - J.N(J.At(k_906, 1d))), (lz_905 - J.N(J.At(k_906, 2d)))) < J.N(J.At(k_906, 3d)))))));
Val scatterTrees_837(string id_907, double count_908, double minR_909, double maxR_910) { Val isl_911 = J.GetK(byId_118, id_907);
{ double n_912 = 0d;
double tries_913 = 0d;
for (; ((n_912 < count_908) && (tries_913 < (count_908 * 30d))); tries_913++) { { double a_914 = (J.N(J.C(R_829)) * 6.28d);
double r_915 = ((minR_909 + ((maxR_910 - minR_909) * Math.Sqrt(J.N(J.C(R_829))))) * J.N(J.Get(isl_911, N.R, ref S[1530])));
double lx_916 = (Lib.Cos(a_914) * r_915);
double lz_917 = (Lib.Sin(a_914) * r_915);
if ((((r_915 > (edgeR_126(isl_911, a_914) - 2.5d)) || J.T(clear_836(id_907, lx_916, lz_917))) || (distToPaths_146(isl_911, lx_916, lz_917) < 3d))) { continue;
}
if ((fbm_25(((lx_916 * 0.06d) + 40d), (lz_917 * 0.06d)) < 0.47d)) { continue;
}
Val p_918 = P_134((Val)(id_907), lx_916, lz_917, (-0.15d));
double s_919 = (4.2d + (J.N(J.C(R_829)) * 2.6d));
_ = J.M(J.GetK(TS_832((Val)(id_907)), ((J.N(J.C(R_829)) < 0.5d) ? "a" : "b")), N.push, ref S[1531], M_834(p_918, (Val)(s_919), (Val)((J.N(J.C(R_829)) * 6.28d)), (0.9d + (J.N(J.C(R_829)) * 0.35d))));
_ = J.M(colliders_141, N.push, ref S[1532], J.O(L67, J.X(p_918, ref S[1533]), J.Z(p_918, ref S[1534]), 0.5d, (J.Yn(p_918, ref S[1535]) + s_919), (s_919 * 0.27d)));
n_912++;
} } }
return default(Val);
}
_ = scatterTrees_837("main", 170d, 0.12d, 0.95d);
_ = scatterTrees_837("mist", 100d, 0.48d, 0.95d);
_ = scatterTrees_837("hush", 50d, 0.35d, 0.95d);
_ = scatterTrees_837("gale", 58d, 0.3d, 0.95d);
_ = scatterTrees_837("dusk", 130d, 0.15d, 0.96d);
{ Arr t73 = (kept229 ??= J.It(J.A(J.A("home", 9d, 3d, 5.5d), J.A("home", (-11d), 7d, 6.2d), J.A("home", 10d, (-9d), 5d), J.A("perch", 4d, (-3d), 5d), J.A("crown", (-3d), 2.5d, 4.5d), J.A("main", (-8d), 44d, 5.8d), J.A("main", 9d, 45d, 5.4d), J.A("ledge", 3.2d, 2.5d, 4.4d), J.A("mist", (-38d), 8d, 5.6d), J.A("mist", (-37d), (-9d), 5.2d)))); for (int it73 = 0; it73 < t73.n; it73++) { Val id_920 = J.At(t73.a[it73], 0d);
Val lx_921 = J.At(t73.a[it73], 1d);
Val lz_922 = J.At(t73.a[it73], 2d);
Val s_923 = J.At(t73.a[it73], 3d);
{ Val p_924 = P_134(id_920, J.N(lx_921), J.N(lz_922), (-0.15d));
_ = J.M(J.GetK(TS_832(id_920), ((J.N(lx_921) > 0d) ? "a" : "b")), N.push, ref S[1536], M_834(p_924, s_923, lx_921, 1d));
_ = J.M(colliders_141, N.push, ref S[1537], J.O(L67, J.X(p_924, ref S[1538]), J.Z(p_924, ref S[1539]), 0.5d, J.Add(J.Y(p_924, ref S[1540]), s_923), (J.N(s_923) * 0.27d)));
} } }
Val scatterRocks_838(string id_925, double count_926) { Val isl_927 = J.GetK(byId_118, id_925);
{ double n_928 = 0d;
double tries_929 = 0d;
for (; ((n_928 < count_926) && (tries_929 < (count_926 * 20d))); tries_929++) { { double a_930 = (J.N(J.C(R_829)) * 6.28d);
double r_931 = ((Math.Sqrt(J.N(J.C(R_829))) * J.N(J.Get(isl_927, N.R, ref S[1541]))) * 0.93d);
double lx_932 = (Lib.Cos(a_930) * r_931);
double lz_933 = (Lib.Sin(a_930) * r_931);
if (((((((r_931 > (edgeR_126(isl_927, a_930) - 1.5d)) || (distToPaths_146(isl_927, lx_932, lz_933) < 2d)) || ((id_925 == "main") && (Lib.Hypot(lx_932, lz_933) < 9d))) || ((id_925 == "mist") && (Lib.Hypot(lx_932, lz_933) < 5d))) || ((id_925 == "hush") && (Lib.Hypot(lx_932, lz_933) < 9d))) || (((id_925 == "gale") || (id_925 == "dusk")) && (Lib.Hypot(lx_932, (lz_933 - ((id_925 == "dusk") ? 4d : 0d))) < 7d)))) { continue;
}
bool big_934 = (J.N(J.C(R_829)) < 0.22d);
double s_935 = (big_934 ? (9d + (J.N(J.C(R_829)) * 9d)) : (3d + (J.N(J.C(R_829)) * 4d)));
Val p_936 = P_134((Val)(id_925), lx_932, lz_933, (-0.1d));
double kind_937 = Math.Floor((J.N(J.C(R_829)) * 5d));
Val m_938 = M_834(p_936, (Val)(s_935), (Val)((J.N(J.C(R_829)) * 6.28d)), (big_934 ? 1.6d : 1.2d));
if (((id_925 == "home") && ((Lib.Hypot((lx_932 - 6d), (lz_933 + 4d)) < 7.5d) || (big_934 && (Lib.Hypot(lx_932, lz_933) < 13d))))) { n_928++;
continue;
}
_ = J.M(J.At(RS_833(id_925), kind_937), N.push, ref S[1542], m_938);
if (big_934) { _ = J.M(colliders_141, N.push, ref S[1543], J.O(L68, J.X(p_936, ref S[1544]), J.Z(p_936, ref S[1545]), (s_935 * 0.13d), (J.Yn(p_936, ref S[1546]) + (s_935 * 0.11d)), (s_935 * 0.2d), (J.Yn(p_936, ref S[1547]) + (s_935 * 0.3d))));
}
n_928++;
} } }
return default(Val);
}
_ = scatterRocks_838("main", 140d);
_ = scatterRocks_838("home", 10d);
_ = scatterRocks_838("perch", 5d);
_ = scatterRocks_838("crown", 3d);
_ = scatterRocks_838("mist", 95d);
_ = scatterRocks_838("ledge", 3d);
_ = scatterRocks_838("hush", 60d);
_ = scatterRocks_838("gale", 70d);
_ = scatterRocks_838("dusk", 90d);
{ double i_939 = 0d;
for (; (i_939 < 7d); i_939++) { { double a_940 = (((i_939 / 7d) * 6.28d) + 0.4d);
Val p_941 = P_134((Val)("main"), ((-4d) + (Lib.Cos(a_940) * 6.5d)), ((-40d) + (Lib.Sin(a_940) * 6.5d)), (-0.2d));
_ = J.M(J.At(RS_833("main"), (i_939 % 5d)), N.push, ref S[1548], M_834(p_941, (Val)(14d), (Val)(a_940), 2.6d));
_ = J.M(colliders_141, N.push, ref S[1549], J.O(L61, J.X(p_941, ref S[1550]), J.Z(p_941, ref S[1551]), 1.5d, (J.Yn(p_941, ref S[1552]) + 3d)));
} } }
{ Arr t74 = J.Walk(spots_831); for (int it74 = 0; it74 < t74.n; it74++) { string lv_942 = J.S(t74.a[it74]);
{ Val F_945 = default(Val);
Val sp_943 = J.GetK(spots_831, lv_942);
Val tag_944(Val list_952) => J.M(list_952, N.forEach, ref S[1553], J.F1((_187, m_953) => { _ = J.Set(J.Get(m_953, N.userData, ref S[1555]), N.level, ref S[1556], lv_942);
return default(Val);
}));
F_945 = (J.T(out Val t76, J.GetK(FOREST_149, lv_942)) ? t76 : J.Get(FOREST_149, N.home, ref S[1557]));
Val T_946 = rng_19(((lv_942 == "main") ? 4242d : (2424d + (J.Len((Val)(lv_942)) * 77d))));
Val all_947 = (Val)J.A0().AddAll(J.Get(sp_943, N.a, ref S[1558])).AddAll(J.Get(sp_943, N.b, ref S[1559]));
Val ever_948 = J.M(all_947, N.filter, ref S[1560], J.F2((_188, __954, i_955) => (Val)(((J.N(i_955) % J.Gn(F_945, N.every, ref S[1561])) == 2d))));
Val broad_949 = J.M(all_947, N.filter, ref S[1562], J.F2((_189, __956, i_957) => (Val)(((J.N(i_957) % J.Gn(F_945, N.every, ref S[1563])) != 2d))));
_ = tag_944(M_flora.plant_22(scene_826, "broad", broad_949, J.Get(F_945, N.broad, ref S[1564]), T_946, quality_828, false));
_ = tag_944(M_flora.plant_22(scene_826, "pine", ever_948, J.Get(F_945, N.pine, ref S[1565]), T_946, quality_828, false));
Val fallen_950 = J.A();
Val v_951 = (Val)new Three.Vector3();
{ Arr t77 = J.It(broad_949); for (int it77 = 0; it77 < t77.n; it77++) { Val m_958 = t77.a[it77];
{ _ = J.M(v_951, N.setFromMatrixPosition, ref S[1566], m_958);
Val s_959 = J.At(J.Get(m_958, N.elements, ref S[1567]), 5d);
Val n_960 = ((lv_942 == "main") ? J.At(J.A(6d, 16d, 30d), quality_828) : J.At(J.A(3d, 8d, 14d), quality_828));
{ double i_961 = 0d;
for (; (i_961 < J.N(n_960)); i_961++) { { double a_962 = (J.N(J.C(T_946)) * 6.28d);
double r_963 = ((0.12d + (Math.Sqrt(J.N(J.C(T_946))) * 0.75d)) * J.N(s_959));
double x_964 = (J.Xn(v_951, ref S[1568]) + (Lib.Cos(a_962) * r_963));
double z_965 = (J.Zn(v_951, ref S[1569]) + (Lib.Sin(a_962) * r_963));
double y_966 = groundAt_132(x_964, z_965, (J.Yn(v_951, ref S[1570]) + 2d));
if ((Math.Abs((y_966 - J.Yn(v_951, ref S[1572]))) < 2.5d)) { _ = J.M(fallen_950, N.push, ref S[1573], (Val)new Three.Vector3(x_964, ((y_966 + 0.05d) + (J.N(J.C(T_946)) * 0.22d)), z_965));
}
} } }
} } }
if (J.T(J.Len(fallen_950))) { _ = tag_944(J.A(M_flora.litter_28(scene_826, fallen_950, J.Get(F_945, N.broad, ref S[1574]), T_946)));
}
_ = J.M(J.Get(sp_943, N.rocks, ref S[1575]), N.forEach, ref S[1576], J.F2((_190, list_967, i_968) => { if (!J.T(J.Len(list_967))) { return default(Val);
}
Val src_969 = J.M(J.GetK(assets_827, ("rock_single_" + J.S(J.GetK((Val)("ABCDE"), i_968)))), N.clone, ref S[1577], true);
_ = J.M(src_969, N.traverse, ref S[1578], J.F1((_191, o_970) => { if (J.T(J.Get(o_970, N.isMesh, ref S[1579]))) { _ = J.Set(o_970, N.material, ref S[1582], J.M(J.Get(o_970, N.material, ref S[1580]), N.clone, ref S[1581]));
_ = J.Set(J.Get(o_970, N.material, ref S[1584]), N.userData, ref S[1585], (Val)J.O0());
_ = J.Set(J.Get(o_970, N.material, ref S[1587]), N.onBeforeCompile, ref S[1588], J.F0((_192) => { return default(Val);
}));
_ = M_shaders.patchRock_23(J.Get(o_970, N.material, ref S[1589]), false, false);
}
return default(Val);
}));
_ = tag_944(instanced_153(scene_826, src_969, list_967, true));
return default(Val);
}));
} } }
Val density_839 = J.At(J.A(0.5d, 1.5d, 2.3d), quality_828);
Val Rm_840 = R_829;
_ = J.Set(world_156, N.grassMeshes, ref S[1590], J.A());
_ = (R_829 = rng_19(555d));
_ = J.Set(world_156, N.grassJobs, ref S[1591], J.A());
_ = J.Set(world_156, N.scene, ref S[1592], scene_826);
_ = J.Set(world_156, N.quality, ref S[1593], quality_828);
{ Arr t80 = J.It(ISLANDS_116); for (int it80 = 0; it80 < t80.n; it80++) { Val isl_971 = t80.a[it80];
{ if ((!J.T(J.Get(isl_971, N.grass, ref S[1594])) || J.T(J.Get(isl_971, N.noBlades, ref S[1595])))) { continue;
}
Val S_972 = (J.T(out Val t81, J.Get(isl_971, N.S, ref S[1596])) ? t81 : (Val)(1d));
_ = J.M(J.Get(world_156, N.grassJobs, ref S[1597]), N.push, ref S[1598], J.O(L69, isl_971, S_972, worldKey_159(LEVEL_OF_120(J.Get(isl_971, N.id, ref S[1599]))), rng_19((555d + (J.N(J.Get(isl_971, N.seed, ref S[1600])) * 7919d))), 0d, Lib.Round(((((((((J.N(J.Get(isl_971, N.R, ref S[1601])) * J.N(J.Get(isl_971, N.R, ref S[1602]))) * J.N(S_972)) * J.N(S_972)) * Math.PI) * 7.5d) * J.N(density_839)) * (J.T(J.M(FULL_151, N.has, ref S[1603], J.Get(isl_971, N.id, ref S[1604]))) ? 1.5d : 1.3d)) * J.N((J.T(out Val t82, J.Get(isl_971, N.sparse, ref S[1605])) ? t82 : (Val)(1d))))), J.A()));
} } }
Val fl_841 = J.A();
Val flCols_842 = J.A(16773800d, 16752324d, 16777215d, 12165887d, 16758891d);
{ double n_973 = 0d;
for (; (n_973 < (1300d * J.N(density_839))); n_973++) { { Val isl_974 = J.At(J.A(J.Get(byId_118, N.main, ref S[1606]), J.Get(byId_118, N.main, ref S[1607]), J.Get(byId_118, N.main, ref S[1608]), J.Get(byId_118, N.main, ref S[1609]), J.Get(byId_118, N.mist, ref S[1610]), J.Get(byId_118, N.mist, ref S[1611]), J.Get(byId_118, N.mist, ref S[1612]), J.Get(byId_118, N.home, ref S[1613]), J.Get(byId_118, N.perch, ref S[1614])), Math.Floor((J.N(J.C(R_829)) * 9d)));
double a_975 = (J.N(J.C(R_829)) * 6.28d);
double r_976 = ((Math.Sqrt(J.N(J.C(R_829))) * edgeR_126(isl_974, a_975)) * 0.95d);
double lx_977 = (Lib.Cos(a_975) * r_976);
double lz_978 = (Lib.Sin(a_975) * r_976);
if (((J.N(J.Get(surface_148(isl_974, lx_977, lz_978), N.grow, ref S[1616])) < 0.8d) || (fbm_25((lx_977 * 0.09d), ((lz_978 * 0.09d) + 20d)) < 0.5d))) { continue;
}
Val S_979 = (J.T(out Val t83, J.Get(isl_974, N.S, ref S[1617])) ? t83 : (Val)(1d));
_ = J.M(fl_841, N.push, ref S[1618], J.O(L70, (Val)new Three.Vector3((J.Gn(isl_974, N.cx, ref S[1619]) + (lx_977 * J.N(S_979))), (((J.Gn(isl_974, N.cy, ref S[1620]) + localH_127(isl_974, lx_977, lz_978)) + 0.55d) + (J.N(J.C(R_829)) * 0.25d)), (J.Gn(isl_974, N.cz, ref S[1621]) + (lz_978 * J.N(S_979)))), LEVEL_OF_120(J.Get(isl_974, N.id, ref S[1622])), J.At(flCols_842, Math.Floor((J.N(J.C(R_829)) * J.Len(flCols_842))))));
} } }
Val flGeo_843 = M_flora.flowerGeo_27();
Val flMat_844 = M_shaders.patchLit_16((Val)new Three.MeshLambertMaterial(J.O(L71, 1842204d, true, Three.DoubleSide)));
{ Arr t84 = J.It(Lib.New_Set(J.M(fl_841, N.map, ref S[1623], J.F1((_193, f_980) => J.Get(f_980, N.lv, ref S[1624]))))); for (int it84 = 0; it84 < t84.n; it84++) { Val lv_981 = t84.a[it84];
{ Val flower_983 = default(Val);
Val list_982 = J.M(fl_841, N.filter, ref S[1625], J.F1((_194, f_984) => (Val)(J.Eq(J.Get(f_984, N.lv, ref S[1626]), lv_981))));
flower_983 = (Val)new Three.InstancedMesh(flGeo_843, flMat_844, J.Len(list_982));
_ = J.M(list_982, N.forEach, ref S[1627], J.F2((_195, f_985, i_986) => { _ = J.M(flower_983, N.setMatrixAt, ref S[1628], i_986, J.M((Val)new Three.Matrix4(), N.setPosition, ref S[1629], J.Get(f_985, N.p, ref S[1630])));
_ = J.M(flower_983, N.setColorAt, ref S[1631], i_986, (Val)new Three.Color(J.Get(f_985, N.c, ref S[1632])));
return default(Val);
}));
_ = J.Set(flower_983, N.frustumCulled, ref S[1633], false);
_ = J.Set(J.Get(flower_983, N.userData, ref S[1635]), N.level, ref S[1636], lv_981);
_ = J.M(scene_826, N.add, ref S[1637], flower_983);
} } }
_ = (R_829 = Rm_840);
Val water_845 = M_shaders.makeWater_36(((J.Gn(POND_84, N.r, ref S[1638]) * SC_28) + 1.5d));
_ = J.M(J.Get(water_845, N.position, ref S[1639]), N.copy, ref S[1640], P_134((Val)("main"), J.Gn(POND_84, N.lx, ref S[1641]), J.Gn(POND_84, N.lz, ref S[1642]), 0d));
_ = J.Set(J.Get(water_845, N.position, ref S[1646]), N.y, ref S[1647], J.Add(J.Y(MAIN_29, ref S[1644]), J.Get(POND_84, N.level, ref S[1645])));
_ = J.M(scene_826, N.add, ref S[1648], water_845);
_ = J.Set(world_156, N.water, ref S[1649], water_845);
{ double i_987 = 0d;
for (; (i_987 < 7d); i_987++) { { double a_988 = (J.N(J.C(R_829)) * 6.28d);
double r_989 = ((2d + (J.N(J.C(R_829)) * 5d)) * SC_28);
Val p_990 = (Val)new Three.Vector3(((J.Xn(MAIN_29, ref S[1650]) + (J.Gn(POND_84, N.lx, ref S[1651]) * SC_28)) + (Lib.Cos(a_988) * r_989)), J.Add(J.Add(J.Y(MAIN_29, ref S[1652]), J.Get(POND_84, N.level, ref S[1653])), (Val)(0.02d)), ((J.Zn(MAIN_29, ref S[1654]) + (J.Gn(POND_84, N.lz, ref S[1655]) * SC_28)) + (Lib.Sin(a_988) * r_989)));
_ = placeModel_154(scene_826, J.GetK(assets_827, (J.T((i_987 % 2d)) ? "waterlily_A" : "waterplant_A")), p_990, 5d, (J.N(J.C(R_829)) * 6d), false);
} } }
Val lake_846 = M_shaders.makeWater_36(((J.Gn(LAKE_85, N.r, ref S[1656]) * SC_28) + 1.5d));
_ = J.M(J.Get(lake_846, N.position, ref S[1657]), N.set, ref S[1658], J.X(MIST_76, ref S[1659]), J.Add(J.Y(MIST_76, ref S[1660]), J.Get(LAKE_85, N.level, ref S[1661])), J.Z(MIST_76, ref S[1662]));
_ = J.Set(lake_846, N.visible, ref S[1663], false);
_ = J.M(scene_826, N.add, ref S[1664], lake_846);
_ = J.Set(world_156, N.lake, ref S[1665], lake_846);
Val jwood_847 = M_shaders.patchLit_16((Val)new Three.MeshLambertMaterial(J.O(L72, 10120002d)));
_ = J.Set(world_156, N.docks, ref S[1666], (Val)J.O0());
{ Arr t87 = (kept230 ??= J.It(J.A(J.A("home", 17.6d, 0.5d, 1d, 0d), J.A("mist", (-42.5d), 0d, (-1d), 0d), J.A("hush", (-32.5d), 0d, (-1d), 0d), J.A("gale", 38.2d, 0d, 1d, 0d), J.A("dusk", 0d, (-40.5d), 0d, (-1d))))); for (int it87 = 0; it87 < t87.n; it87++) { Val id_991 = J.At(t87.a[it87], 0d);
Val lx_992 = J.At(t87.a[it87], 1d);
Val lz_993 = J.At(t87.a[it87], 2d);
Val ox_994 = J.At(t87.a[it87], 3d);
Val oz_995 = J.At(t87.a[it87], 4d);
{ Val ja_996 = P_134(id_991, J.N(lx_992), J.N(lz_993), 0d);
Val out_997 = (Val)new Three.Vector3(ox_994, 0d, oz_995);
Val jb_998 = J.M(J.M(ja_996, N.clone, ref S[1667]), N.addScaledVector, ref S[1668], out_997, 7.5d);
_ = J.M(ramps_142, N.push, ref S[1669], J.O(L73, ja_996, jb_998, 1.7d));
double n_999 = 12d;
Val jm_1000 = (Val)new Three.InstancedMesh((Val)new Three.BoxGeometry((J.T(ox_994) ? 0.5d : 3.2d), 0.16d, (J.T(ox_994) ? 3.2d : 0.5d)), jwood_847, n_999);
{ double i_1001 = 0d;
for (; (i_1001 < n_999); i_1001++) { { _ = J.M(jm_1000, N.setMatrixAt, ref S[1670], i_1001, J.M((Val)new Three.Matrix4(), N.setPosition, ref S[1671], J.M(J.M(J.M(ja_996, N.clone, ref S[1672]), N.lerp, ref S[1673], jb_998, ((i_1001 + 0.5d) / n_999)), N.setY, ref S[1674], (J.Yn(ja_996, ref S[1675]) - 0.08d))));
} } }
_ = J.Set(jm_1000, N.castShadow, ref S[1676], true);
_ = J.Set(jm_1000, N.receiveShadow, ref S[1677], true);
_ = J.M(scene_826, N.add, ref S[1678], jm_1000);
{ Arr t88 = (kept231 ??= J.It(J.A(0.5d, 1d))); for (int it88 = 0; it88 < t88.n; it88++) { Val t_1002 = t88.a[it88];
{ { Arr t89 = (kept232 ??= J.It(J.A((-1d), 1d))); for (int it89 = 0; it89 < t89.n; it89++) { Val sg_1003 = t89.a[it89];
{ Val post_1004 = (Val)new Three.Mesh((Val)new Three.CylinderGeometry(0.13d, 0.15d, 2.2d, 6d), jwood_847);
_ = J.M(J.M(J.Get(post_1004, N.position, ref S[1679]), N.copy, ref S[1680], ja_996), N.lerp, ref S[1681], jb_998, t_1002);
_ = J.Set(J.Tmp(out Val t90, J.Get(post_1004, N.position, ref S[1682])), N.x, ref S[1684], (J.Xn(t90, ref S[1683]) + ((J.N(oz_995) * J.N(sg_1003)) * 1.6d)));
_ = J.Set(J.Tmp(out Val t91, J.Get(post_1004, N.position, ref S[1685])), N.z, ref S[1687], (J.Zn(t91, ref S[1686]) + ((J.N(ox_994) * J.N(sg_1003)) * 1.6d)));
_ = J.Set(J.Tmp(out Val t92, J.Get(post_1004, N.position, ref S[1688])), N.y, ref S[1690], (J.Yn(t92, ref S[1689]) + 0.4d));
_ = J.M(scene_826, N.add, ref S[1691], post_1004);
} } }
} } }
_ = J.SetK(J.Get(world_156, N.docks, ref S[1695]), id_991, J.O(L74, J.M(J.M(ja_996, N.clone, ref S[1693]), N.addScaledVector, ref S[1694], out_997, 6d), out_997));
} } }
double spH_848 = (ARENA_Y_83 - 2d);
Val spire_849 = (Val)new Three.Mesh((Val)new Three.CylinderGeometry(3.4d, 6.2d, spH_848, 9d, 6d), M_shaders.patchLit_16((Val)new Three.MeshLambertMaterial(J.O(L75, 4866904d, true))));
{ Val pa_1005 = J.Get(J.Get(J.Get(spire_849, N.geometry, ref S[1696]), N.attributes, ref S[1697]), N.position, ref S[1698]);
{ double i_1006 = 0d;
for (; (i_1006 < J.N(J.Get(pa_1005, N.count, ref S[1700]))); i_1006++) { { double y_1007 = J.N(J.M(pa_1005, N.getY, ref S[1701], i_1006));
double k_1008 = (1d + ((fbm_25(((J.N(J.M(pa_1005, N.getX, ref S[1702], i_1006)) * 0.4d) + (y_1007 * 0.3d)), (J.N(J.M(pa_1005, N.getZ, ref S[1703], i_1006)) * 0.4d)) - 0.5d) * 0.5d));
_ = J.M(pa_1005, N.setX, ref S[1704], i_1006, (J.N(J.M(pa_1005, N.getX, ref S[1705], i_1006)) * k_1008));
_ = J.M(pa_1005, N.setZ, ref S[1706], i_1006, (J.N(J.M(pa_1005, N.getZ, ref S[1707], i_1006)) * k_1008));
} } }
_ = J.M(J.Get(spire_849, N.geometry, ref S[1708]), N.computeVertexNormals, ref S[1709]);
}
_ = J.M(J.Get(spire_849, N.position, ref S[1710]), N.set, ref S[1711], J.X(HUSH_77, ref S[1712]), (J.Yn(HUSH_77, ref S[1713]) + (spH_848 / 2d)), J.Z(HUSH_77, ref S[1714]));
_ = J.Set(spire_849, N.castShadow, ref S[1715], true);
_ = J.Set(spire_849, N.receiveShadow, ref S[1716], true);
_ = J.M(scene_826, N.add, ref S[1717], spire_849);
_ = J.M(colliders_141, N.push, ref S[1718], J.O(L61, J.X(HUSH_77, ref S[1719]), J.Z(HUSH_77, ref S[1720]), 6d, (J.Yn(HUSH_77, ref S[1721]) + spH_848)));
Val a_850 = P_134((Val)("home"), 0d, (-18.2d), 0d);
Val b_851 = P_134((Val)("main"), 0d, 50.4d, 0d);
_ = J.M(ramps_142, N.push, ref S[1722], J.O(L73, a_850, b_851, 1.9d));
Val bridge_852 = (Val)new Three.Group();
double len_853 = J.N(J.M(a_850, N.distanceTo, ref S[1723], b_851));
double planks_854 = Math.Floor((len_853 / 0.62d));
Val wood_855 = M_shaders.patchLit_16((Val)new Three.MeshLambertMaterial(J.O(L72, 10120002d)));
Val woodD_856 = M_shaders.patchLit_16((Val)new Three.MeshLambertMaterial(J.O(L72, 7293486d)));
Val plankGeo_857 = (Val)new Three.BoxGeometry(3.4d, 0.16d, 0.5d);
Val pm_858 = (Val)new Three.InstancedMesh(plankGeo_857, wood_855, planks_854);
Val dir_859 = J.M(J.M(J.M(b_851, N.clone, ref S[1724]), N.sub, ref S[1725], a_850), N.normalize, ref S[1726]);
Val q_860 = J.M((Val)new Three.Quaternion(), N.setFromUnitVectors, ref S[1727], (Val)new Three.Vector3(0d, 0d, 1d), dir_859);
{ double i_1009 = 0d;
for (; (i_1009 < planks_854); i_1009++) { { double t_1010 = ((i_1009 + 0.5d) / planks_854);
double sag_1011 = (Lib.Sin((t_1010 * Math.PI)) * 0d);
Val p_1012 = J.M(J.M(a_850, N.clone, ref S[1728]), N.lerp, ref S[1729], b_851, t_1010);
_ = J.Set(p_1012, N.y, ref S[1731], (J.Yn(p_1012, ref S[1730]) + ((-0.08d) - sag_1011)));
_ = J.M(pm_858, N.setMatrixAt, ref S[1732], i_1009, J.M((Val)new Three.Matrix4(), N.compose, ref S[1733], p_1012, J.M(J.M((Val)new Three.Quaternion(), N.copy, ref S[1734], q_860), N.multiply, ref S[1735], J.M((Val)new Three.Quaternion(), N.setFromAxisAngle, ref S[1736], (Val)new Three.Vector3(0d, 1d, 0d), ((J.N(J.C(R_829)) - 0.5d) * 0.08d))), (Val)new Three.Vector3(1d, 1d, 1d)));
} } }
_ = J.Set(pm_858, N.castShadow, ref S[1737], true);
_ = J.Set(pm_858, N.receiveShadow, ref S[1738], true);
_ = J.M(bridge_852, N.add, ref S[1739], pm_858);
Val side_861 = J.M(J.M((Val)new Three.Vector3(), N.crossVectors, ref S[1740], dir_859, (Val)new Three.Vector3(0d, 1d, 0d)), N.normalize, ref S[1741]);
{ Arr t94 = (kept233 ??= J.It(J.A((-1d), 1d))); for (int it94 = 0; it94 < t94.n; it94++) { Val sgn_1013 = t94.a[it94];
{ double posts_1014 = 7d;
{ double i_1016 = 0d;
for (; (i_1016 <= posts_1014); i_1016++) { { Val p_1017 = J.M(J.M(J.M(a_850, N.clone, ref S[1742]), N.lerp, ref S[1743], b_851, (i_1016 / posts_1014)), N.addScaledVector, ref S[1744], side_861, (J.N(sgn_1013) * 1.75d));
Val post_1018 = (Val)new Three.Mesh((Val)new Three.CylinderGeometry(0.11d, 0.13d, 1.5d, 6d), woodD_856);
_ = J.M(J.Get(post_1018, N.position, ref S[1745]), N.copy, ref S[1746], p_1017);
_ = J.Set(J.Tmp(out Val t95, J.Get(post_1018, N.position, ref S[1747])), N.y, ref S[1749], (J.Yn(t95, ref S[1748]) + 0.6d));
_ = J.Set(post_1018, N.castShadow, ref S[1750], true);
_ = J.M(bridge_852, N.add, ref S[1751], post_1018);
if (((i_1016 % 2d) == 0d)) { Val lamp_1019 = (Val)new Three.Mesh((Val)new Three.BoxGeometry(0.26d, 0.32d, 0.26d), (Val)new Three.MeshBasicMaterial(J.O(L72, 16765562d)));
_ = J.M(J.Get(lamp_1019, N.position, ref S[1752]), N.copy, ref S[1753], p_1017);
_ = J.Set(J.Tmp(out Val t96, J.Get(lamp_1019, N.position, ref S[1754])), N.y, ref S[1756], (J.Yn(t96, ref S[1755]) + 1.55d));
_ = J.M(bridge_852, N.add, ref S[1757], lamp_1019);
Val gl_1020 = M_fx.glowSprite_24((Val)(16756816d), 2.2d, 0.85d);
_ = J.M(J.Get(gl_1020, N.position, ref S[1758]), N.copy, ref S[1759], J.Get(lamp_1019, N.position, ref S[1760]));
_ = J.M(bridge_852, N.add, ref S[1761], gl_1020);
}
} } }
Val rope_1015 = (Val)new Three.Mesh((Val)new Three.CylinderGeometry(0.05d, 0.05d, len_853, 5d), woodD_856);
_ = J.M(J.M(J.M(J.Get(rope_1015, N.position, ref S[1762]), N.copy, ref S[1763], a_850), N.lerp, ref S[1764], b_851, 0.5d), N.addScaledVector, ref S[1765], side_861, (J.N(sgn_1013) * 1.75d));
_ = J.Set(J.Tmp(out Val t97, J.Get(rope_1015, N.position, ref S[1766])), N.y, ref S[1768], (J.Yn(t97, ref S[1767]) + 1.2d));
_ = J.M(J.Get(rope_1015, N.quaternion, ref S[1769]), N.setFromUnitVectors, ref S[1770], (Val)new Three.Vector3(0d, 1d, 0d), dir_859);
_ = J.M(bridge_852, N.add, ref S[1771], rope_1015);
} } }
_ = J.M(scene_826, N.add, ref S[1772], bridge_852);
{ Val gate_1021 = (Val)new Three.Group();
Val stoneG_1022 = M_shaders.patchLit_16((Val)new Three.MeshLambertMaterial(J.O(L75, 9078160d, true)));
Val at_1023 = J.M(J.M(b_851, N.clone, ref S[1773]), N.addScaledVector, ref S[1774], dir_859, (-1.2d));
_ = J.M(J.Get(gate_1021, N.position, ref S[1775]), N.copy, ref S[1776], at_1023);
_ = J.M(J.Get(gate_1021, N.quaternion, ref S[1777]), N.copy, ref S[1778], q_860);
{ Arr t98 = (kept234 ??= J.It(J.A((-1d), 1d))); for (int it98 = 0; it98 < t98.n; it98++) { Val sg_1026 = t98.a[it98];
{ Val pil_1027 = (Val)new Three.Mesh((Val)new Three.BoxGeometry(0.9d, 5.6d, 0.9d), stoneG_1022);
_ = J.M(J.Get(pil_1027, N.position, ref S[1779]), N.set, ref S[1780], (J.N(sg_1026) * 2.75d), 2.5d, 0d);
_ = J.Set(pil_1027, N.castShadow, ref S[1781], true);
_ = J.M(gate_1021, N.add, ref S[1782], pil_1027);
Val cap_1028 = (Val)new Three.Mesh((Val)new Three.BoxGeometry(1.2d, 0.4d, 1.2d), stoneG_1022);
_ = J.M(J.Get(cap_1028, N.position, ref S[1783]), N.set, ref S[1784], (J.N(sg_1026) * 2.75d), 5.45d, 0d);
_ = J.M(gate_1021, N.add, ref S[1785], cap_1028);
} } }
Val lintel_1024 = (Val)new Three.Mesh((Val)new Three.BoxGeometry(7d, 0.8d, 1.1d), stoneG_1022);
_ = J.Set(J.Get(lintel_1024, N.position, ref S[1787]), N.y, ref S[1788], 5.9d);
_ = J.Set(lintel_1024, N.castShadow, ref S[1789], true);
_ = J.M(gate_1021, N.add, ref S[1790], lintel_1024);
Val veil_1025 = (Val)new Three.Mesh((Val)new Three.PlaneGeometry(4.7d, 5.6d), (Val)new Three.ShaderMaterial(J.O(L76, true, false, Three.DoubleSide, Three.AdditiveBlending, false, J.O(L77, J.Get(M_shaders.U_3, N.uTime, ref S[1791])), "varying vec2 vUv; void main(){ vUv = uv; gl_Position = projectionMatrix * modelViewMatrix * vec4(position, 1.0); }", "uniform float uTime; varying vec2 vUv;\n        float n(vec2 p){ return sin(p.x * 3.1 + uTime * 0.7) * sin(p.y * 2.3 - uTime * 0.5) + sin((p.x + p.y) * 4.7 + uTime * 0.9) * 0.5; }\n        void main(){ float edge = smoothstep(0.0, 0.18, vUv.x) * smoothstep(1.0, 0.82, vUv.x) * smoothstep(0.0, 0.1, vUv.y) * smoothstep(1.0, 0.75, vUv.y);\n          float m = 0.45 + 0.3 * n(vUv * 3.0) + 0.15 * n(vUv * 7.0 + 3.0); gl_FragColor = vec4(mix(vec3(0.55, 0.65, 0.85), vec3(1.0, 0.92, 0.8), vUv.y) * m * edge * 1.4, 1.0); }")));
_ = J.Set(J.Get(veil_1025, N.position, ref S[1793]), N.y, ref S[1794], 2.75d);
_ = J.Set(veil_1025, N.renderOrder, ref S[1795], 17d);
_ = J.M(gate_1021, N.add, ref S[1796], veil_1025);
_ = J.Set(J.Get(gate_1021, N.userData, ref S[1798]), N.global, ref S[1799], true);
_ = J.M(scene_826, N.add, ref S[1800], gate_1021);
_ = J.Set(world_156, N.veil, ref S[1801], gate_1021);
}
lh_862 = (Val)new Three.Group();
Val lp_863 = P_134((Val)("home"), (-6d), (-3d), (-0.3d));
_ = J.M(J.Get(lh_862, N.position, ref S[1802]), N.copy, ref S[1803], lp_863);
Val white_864 = M_shaders.patchLit_16((Val)new Three.MeshLambertMaterial(J.O(L72, 15985369d)));
Val red_865 = M_shaders.patchLit_16((Val)new Three.MeshLambertMaterial(J.O(L72, 13129021d)));
Val stone_866 = M_shaders.patchLit_16((Val)new Three.MeshLambertMaterial(J.O(L72, 9078160d)));
Val roofM_867 = M_shaders.patchLit_16((Val)new Three.MeshLambertMaterial(J.O(L72, 3360878d)));
Val add_868(Val geo_1029, Val mat_1030, double y_1031, bool sh_1032) { Val m_1033 = (Val)new Three.Mesh(geo_1029, mat_1030);
_ = J.Set(J.Get(m_1033, N.position, ref S[1805]), N.y, ref S[1806], y_1031);
_ = J.Set(m_1033, N.castShadow, ref S[1807], sh_1032);
_ = J.Set(m_1033, N.receiveShadow, ref S[1808], true);
_ = J.M(lh_862, N.add, ref S[1809], m_1033);
return m_1033;
}
_ = add_868((Val)new Three.CylinderGeometry(3.3d, 3.7d, 1.4d, 14d), stone_866, 0.7d, true);
{ double i_1034 = 0d;
for (; (i_1034 < 5d); i_1034++) { { double r0_1035 = (2.9d - (i_1034 * 0.22d));
double r1_1036 = (r0_1035 - 0.22d);
_ = add_868((Val)new Three.CylinderGeometry(r1_1036, r0_1035, 2.6d, 14d), (J.T((i_1034 % 2d)) ? red_865 : white_864), (2.7d + (i_1034 * 2.6d)), true);
} } }
_ = add_868((Val)new Three.CylinderGeometry(2.7d, 2.2d, 0.4d, 14d), stone_866, 14.6d, true);
Val lampMat_869 = (Val)new Three.MeshBasicMaterial(J.O(L72, 3752540d));
_ = J.Set(world_156, N.lampMat, ref S[1810], lampMat_869);
_ = add_868((Val)new Three.CylinderGeometry(1.5d, 1.5d, 2.2d, 10d), lampMat_869, 15.9d, false);
_ = add_868((Val)new Three.ConeGeometry(2.3d, 2.2d, 10d), roofM_867, 18.1d, true);
Val door_870 = add_868((Val)new Three.BoxGeometry(1.3d, 2.3d, 0.3d), M_shaders.patchLit_16((Val)new Three.MeshLambertMaterial(J.O(L72, 5978662d))), 2.2d, true);
_ = J.M(J.Get(door_870, N.position, ref S[1811]), N.set, ref S[1812], (Lib.Sin(0.9d) * 3.05d), 2.2d, (Lib.Cos(0.9d) * 3.05d));
_ = J.Set(J.Get(door_870, N.rotation, ref S[1814]), N.y, ref S[1815], 0.9d);
Val beamMat_871 = (Val)new Three.MeshBasicMaterial(J.O(L78, 16769696d, true, 0.16d, Three.AdditiveBlending, false, Three.DoubleSide, false));
Val beams_872 = (Val)new Three.Group();
_ = J.Set(J.Get(beams_872, N.position, ref S[1817]), N.y, ref S[1818], 15.9d);
_ = J.Set(beams_872, N.visible, ref S[1819], false);
{ Arr t105 = (kept235 ??= J.It(J.A((-1d), 1d))); for (int it105 = 0; it105 < t105.n; it105++) { Val sgn_1037 = t105.a[it105];
{ Val c_1038 = (Val)new Three.Mesh((Val)new Three.ConeGeometry(7d, 90d, 16d, 1d, true), beamMat_871);
_ = J.Set(J.Get(c_1038, N.rotation, ref S[1821]), N.z, ref S[1822], ((J.N(sgn_1037) * Math.PI) / 2d));
_ = J.Set(J.Get(c_1038, N.position, ref S[1824]), N.x, ref S[1825], (J.N(sgn_1037) * 45d));
_ = J.M(beams_872, N.add, ref S[1826], c_1038);
} } }
_ = J.M(lh_862, N.add, ref S[1827], beams_872);
_ = J.Set(world_156, N.beams, ref S[1828], beams_872);
_ = J.Set(world_156, N.lighthouse, ref S[1829], lh_862);
_ = J.M(scene_826, N.add, ref S[1830], lh_862);
_ = J.M(colliders_141, N.push, ref S[1831], J.O(L61, J.X(lp_863, ref S[1832]), J.Z(lp_863, ref S[1833]), 3.9d, 30d));
Val prop_873(string name_1039, string id_1040, double lx_1041, double lz_1042, double s_1043, double ry_1044, double cr_1045) { Val p_1046 = P_134((Val)(id_1040), lx_1041, lz_1042, (-0.05d));
Val o_1047 = placeModel_154(scene_826, J.GetK(assets_827, name_1039), p_1046, s_1043, ry_1044, true);
if (J.T(cr_1045)) { _ = J.M(colliders_141, N.push, ref S[1834], J.O(L61, J.X(p_1046, ref S[1835]), J.Z(p_1046, ref S[1836]), cr_1045, (J.Yn(p_1046, ref S[1837]) + 6d)));
}
return o_1047;
}
_ = prop_873("tent", "home", 7d, (-5d), 5d, (-0.6d), 1.8d);
_ = prop_873("barrel", "home", 2.5d, (-6.5d), 5d, 0d, 0.7d);
_ = prop_873("crate_A_big", "home", 3.6d, (-7.6d), 5d, 0.4d, 0.9d);
_ = prop_873("sack", "home", 4.6d, (-6.2d), 5d, 1d, 0d);
_ = prop_873("flag_blue", "home", (-1.5d), (-16d), 6d, 0d, 0d);
_ = prop_873("building_home_A_blue", "main", 15d, 27d, 7.5d, (-2.2d), 3.4d);
_ = prop_873("building_home_B_blue", "main", 22d, 22d, 7.5d, 2.6d, 3.4d);
_ = prop_873("building_well_blue", "main", 13d, 19d, 6d, 0d, 1.6d);
_ = prop_873("building_destroyed", "main", 23d, 31d, 7d, 1.1d, 3d);
_ = prop_873("wheelbarrow", "main", 10d, 24d, 5d, 2d, 0d);
_ = prop_873("crate_A_big", "main", 18d, 22d, 5d, 0.3d, 0.9d);
_ = prop_873("barrel", "main", 19.5d, 23d, 5d, 0d, 0.7d);
wm_874 = prop_873("building_windmill_blue", "main", (-14d), 30d, 9d, 0.5d, 3.2d);
_ = J.Set(world_156, N.windmill, ref S[1838], wm_874);
_ = J.Set(J.Get(wm_874, N.userData, ref S[1840]), N.blades, ref S[1841], J.A());
_ = J.M(wm_874, N.traverse, ref S[1842], J.F1((_198, o_1048) => { if (J.T(J.M(Lib.Regex("fan", "i"), N.test, ref S[1843], J.Get(o_1048, N.name, ref S[1844])))) { _ = J.M(J.Get(J.Get(wm_874, N.userData, ref S[1845]), N.blades, ref S[1846]), N.push, ref S[1847], o_1048);
}
return default(Val);
}));
{ double i_1049 = 0d;
for (; (i_1049 < 16d); i_1049++) { { Val c_1050 = J.M(J.GetK(assets_827, (J.T((i_1049 % 2d)) ? "cloud_big" : "cloud_small")), N.clone, ref S[1848], true);
_ = J.M(c_1050, N.traverse, ref S[1849], J.F1((_199, o_1053) => { if (J.T(J.Get(o_1053, N.isMesh, ref S[1850]))) { _ = J.Set(o_1053, N.material, ref S[1851], M_shaders.patchLit_16((Val)new Three.MeshLambertMaterial(J.O(L79, 16777215d, 5593702d))));
}
return default(Val);
}));
double a_1051 = (J.N(J.C(R_829)) * 6.28d);
double d_1052 = (180d + (J.N(J.C(R_829)) * 280d));
_ = J.M(J.Get(c_1050, N.position, ref S[1852]), N.set, ref S[1853], (Lib.Cos(a_1051) * d_1052), (8d + (J.N(J.C(R_829)) * 70d)), ((-60d) + (Lib.Sin(a_1051) * d_1052)));
_ = J.M(J.Get(c_1050, N.scale, ref S[1854]), N.setScalar, ref S[1855], (16d + (J.N(J.C(R_829)) * 22d)));
_ = J.Set(J.Get(c_1050, N.rotation, ref S[1857]), N.y, ref S[1858], (J.N(J.C(R_829)) * 6d));
_ = J.Set(J.Get(c_1050, N.userData, ref S[1860]), N.speed, ref S[1861], (0.4d + (J.N(J.C(R_829)) * 0.8d)));
_ = J.M(scene_826, N.add, ref S[1862], c_1050);
_ = J.M(J.Get(world_156, N.decoClouds, ref S[1863]), N.push, ref S[1864], c_1050);
} } }
return default(Val);
}
public static Val updateWorld_165(double dt_1054, double t_1055, Val pos_1056) { { Arr t111 = J.It(J.Get(world_156, N.decoClouds, ref S[1865])); for (int it111 = 0; it111 < t111.n; it111++) { Val c_1057 = t111.a[it111];
{ _ = J.Set(J.Tmp(out Val t112, J.Get(c_1057, N.position, ref S[1866])), N.x, ref S[1870], (J.Xn(t112, ref S[1867]) + (J.Gn(J.Get(c_1057, N.userData, ref S[1868]), N.speed, ref S[1869]) * dt_1054)));
if ((J.Xn(J.Get(c_1057, N.position, ref S[1873]), ref S[1874]) > 400d)) { _ = J.Set(J.Get(c_1057, N.position, ref S[1876]), N.x, ref S[1877], (-400d));
}
_ = J.Set(c_1057, N.visible, ref S[1895], !J.T(J.M(ISLANDS_116, N.some, ref S[1878], J.F1((_201, isl_1058) => (Val)((Lib.Hypot((J.Xn(J.Get(c_1057, N.position, ref S[1887]), ref S[1888]) - J.Gn(isl_1058, N.cx, ref S[1889])), (J.Zn(J.Get(c_1057, N.position, ref S[1890]), ref S[1891]) - J.Gn(isl_1058, N.cz, ref S[1892]))) < ((J.N(J.Get(isl_1058, N.R, ref S[1893])) * J.N((J.T(out Val t115, J.Get(isl_1058, N.S, ref S[1894])) ? t115 : (Val)(1d)))) + 55d)))))));
} } }
if (((double)(J.I(J.N(J.Set(world_156, N.tick, ref S[1897], J.Add((J.T(out Val t116, J.Get(world_156, N.tick, ref S[1896])) ? t116 : (Val)(0d)), (Val)(1d))))) & J.I(63d)) == 0d)) { _ = mowFar_163(pos_1056);
}
{ Arr t117 = J.It(J.Get(world_156, N.grassMeshes, ref S[1898])); for (int it117 = 0; it117 < t117.n; it117++) { Val gm_1059 = t117.a[it117];
{ _ = J.Set(gm_1059, N.visible, ref S[1915], (Lib.Hypot((J.Xn(pos_1056, ref S[1907]) - J.Xn(J.Get(gm_1059, N.userData, ref S[1908]), ref S[1909])), (J.Zn(pos_1056, ref S[1910]) - J.Zn(J.Get(gm_1059, N.userData, ref S[1911]), ref S[1912]))) < J.N(J.Add(J.Get(J.Get(gm_1059, N.userData, ref S[1913]), N.R, ref S[1914]), (Val)(120d)))));
if (J.T(J.Get(gm_1059, N.visible, ref S[1916]))) { _ = M_shaders.thinGrass_34(gm_1059, pos_1056);
}
} } }
if (((double)(J.I(J.N(J.Get(world_156, N.tick, ref S[1917]))) & J.I(7d)) == 0d)) { _ = M_flora.thinTrees_23(pos_1056);
}
_ = J.Set(J.Get(world_156, N.lake, ref S[1921]), N.visible, ref S[1922], (J.N(J.Get(LAKE_85, N.level, ref S[1920])) > (-8d)));
_ = J.Set(J.Get(J.Get(world_156, N.lake, ref S[1927]), N.position, ref S[1928]), N.y, ref S[1929], J.Add(J.Y(MIST_76, ref S[1925]), J.Get(LAKE_85, N.level, ref S[1926])));
if (J.T(J.Get(J.Get(world_156, N.beams, ref S[1930]), N.visible, ref S[1931]))) { if (J.T(J.Get(world_156, N.beamLock, ref S[1932]))) { _ = J.Set(J.Tmp(out Val t120, J.Get(J.Get(world_156, N.beams, ref S[1933]), N.rotation, ref S[1934])), N.y, ref S[1942], (J.Yn(t120, ref S[1935]) + (Lib.Atan2(Lib.Sin((-J.Yn(J.Get(J.Get(world_156, N.beams, ref S[1936]), N.rotation, ref S[1937]), ref S[1938]))), Lib.Cos((-J.Yn(J.Get(J.Get(world_156, N.beams, ref S[1939]), N.rotation, ref S[1940]), ref S[1941])))) * Lib.Min(1d, dt_1054))));
} else { _ = J.Set(J.Tmp(out Val t121, J.Get(J.Get(world_156, N.beams, ref S[1943]), N.rotation, ref S[1944])), N.y, ref S[1946], (J.Yn(t121, ref S[1945]) + (dt_1054 * 0.5d)));
}
}
return default(Val);
}
}
}
