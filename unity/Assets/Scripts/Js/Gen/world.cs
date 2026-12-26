// Written by unity/tools/translate from src/world.js. Do not edit: change the browser game and run the tool again.
#pragma warning disable
using System;
using Unity.IL2CPP.CompilerServices;

namespace Wisp.Js {
[Il2CppSetOption(Option.NullChecks, false), Il2CppSetOption(Option.ArrayBoundsChecks, false)]
public static class M_world {
static readonly Site[] S = new Site[1922];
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
static readonly Lit L62 = new Lit(N.x, N.z, N.R, N.isle, N.thin);
static readonly Lit L63 = new Lit(N.isl, N.grp, N.w, N.done);
static readonly Lit L64 = new Lit(N.id, N.cx, N.cy, N.cz, N.R, N.depth, N.seed, N.wob, N.grass, N.paths, N.h);
static readonly Lit L65 = new Lit(N.a, N.b, N.rocks);
static readonly Lit L66 = new Lit(N.x, N.z, N.r, N.top, N.cr);
static readonly Lit L67 = new Lit(N.x, N.z, N.r, N.top, N.cr, N.ctop);
static readonly Lit L68 = new Lit(N.isl, N.S, N.w, N.R, N.n, N.count, N.blades);
static readonly Lit L69 = new Lit(N.p, N.lv, N.c);
static readonly Lit L70 = new Lit(N.emissive, N.vertexColors, N.side);
static readonly Lit L71 = new Lit(N.color);
static readonly Lit L72 = new Lit(N.a, N.b, N.w);
static readonly Lit L73 = new Lit(N.pos, N.@out);
static readonly Lit L74 = new Lit(N.color, N.flatShading);
static readonly Lit L75 = new Lit(N.transparent, N.depthWrite, N.side, N.blending, N.fog, N.uniforms, N.vertexShader, N.fragmentShader);
static readonly Lit L76 = new Lit(N.uTime);
static readonly Lit L77 = new Lit(N.color, N.transparent, N.opacity, N.blending, N.depthWrite, N.side, N.fog);
static readonly Lit L78 = new Lit(N.color, N.emissive);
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
static Arr kept236;
static Arr kept237;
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
// As before the first start: nothing of the last one is held on to.
public static void Again() { begun = false; HX_20 = default(Val); HZ_21 = default(Val); HV_22 = default(Val); SC_28 = default(double); MAIN_29 = default(Val); CINDER_30 = default(Val); CSPOUT_31 = default(Val); CRAFT_32 = default(Val); CHOLLOW_33 = default(Val); CINDER_ISLES_34 = default(Val); RIME_35 = default(Val); CLOCK_36 = default(Val); BLOOM_38 = default(Val); BMESAS_39 = default(Val); MOON_40 = default(Val); MOON_ISLETS_41 = default(Val); SPIRE_42 = default(Val); DUNE_43 = default(Val); DPITS_44 = default(Val); STORM_45 = default(Val); ROLL_46 = default(Val); RING_47 = default(Val); YEAR_48 = default(Val); TIND_49 = default(Val); WOOL_50 = default(Val); TRUN_51 = default(Val); LODE_52 = default(Val); SWAY_53 = default(Val); GLISS_54 = default(Val); MUM_55 = default(Val); SPAN_56 = default(Val); SLIP_57 = default(Val); WEIR_58 = default(Val); TEE_59 = default(Val); BUB_60 = default(Val); CAP_61 = default(Val); ECHO_62 = default(Val); PRISM_63 = default(Val); SOLO_64 = default(Val); SUN_65 = default(Val); SCOURTS_66 = default(Val); TIDE_67 = default(Val); TSHRINES_68 = default(Val); TBARS_69 = default(Val); TSEA_70 = default(Val); CTOWERS_71 = default(Val); CPIVOT_72 = default(Val); RLAKE_73 = default(Val); RMESA_74 = default(Val); RSPIRE_75 = default(Val); MIST_76 = default(Val); HUSH_77 = default(Val); GALE_78 = default(Val); DUSK_79 = default(Val); CRESTS_80 = default(Val); HUSH_TIERS_81 = default(Val); ARENA_R_82 = default(double); ARENA_Y_83 = default(double); POND_84 = default(Val); LAKE_85 = default(Val); WATERS_86 = default(Val); YR_87 = default(Val); TF_90 = default(Val); WF_91 = default(Val); WO_92 = default(Val); TR_94 = default(Val); LD_95 = default(Val); SD_97 = default(Val); MF_99 = default(Val); MUM_BARE_100 = default(Val); GL_103 = default(Val); glissRects_104 = default(Val); SP_109 = default(Val); SW_111 = default(Val); ISLANDS_116 = default(Val); ROADS_117 = default(Val); byId_118 = default(Val); REGION_119 = default(Val); LEVELS_121 = default(Val); CELL_128 = default(double); NONE_129 = default(Val); near_130 = default(Val); LANES_139 = default(Val); colliders_141 = default(Val); ramps_142 = default(Val); PAL_145 = default(Val); tmpC_147 = default(Val); FOREST_149 = default(Val); GROUND_OF_150 = default(Val); FULL_151 = default(Val); world_156 = default(Val); FA_157 = default(Val); }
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
HUSH_TIERS_81 = J.M(J.A(200d, 164d, 128d, 92d), N.map, ref S[1], J.F2((_1, deg_197, k_198) => J.O(L8, ("h" + J.S(J.Add(k_198, (Val)(1d)))), (Lib.Cos(((J.N(deg_197) * Math.PI) / 180d)) * 30d), (Lib.Sin(((J.N(deg_197) * Math.PI) / 180d)) * 30d), (6.5d * J.N(J.Add(k_198, (Val)(1d)))), 7.5d)));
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
{ Val L_266 = J.Get(GL_103, N.light, ref S[4]);
Val y_267 = J.Get(GL_103, N.@base, ref S[5]);
_ = Lib.Object_assign(J.Get(GL_103, N.rinks, ref S[6]), J.O(L33, J.O(L34, (J.Xn(L_266, ref S[7]) - 10.5d), (J.Zn(L_266, ref S[8]) + 2d), y_267, J.A("......P", ".......", "ooooooo", ".......", "#...B..", ".......", ".......")), J.O(L34, (J.Xn(L_266, ref S[9]) - 10.5d), (J.Zn(L_266, ref S[10]) - 25d), J.Add(y_267, J.Get(L_266, N.F1, ref S[11])), J.A("..B#...", ".......", "#...#..", "..#....", "...#...", ".......", ".......")), J.O(L34, (J.Xn(L_266, ref S[12]) - 10.5d), (J.Zn(L_266, ref S[13]) + 5d), J.Add(y_267, J.Get(L_266, N.F2, ref S[14])), J.A(".....B.", ".......", "...P...", "..#.#..", "P...#.B", ".......", "......."))));
}
glissRects_104 = (Val)J.O0();
SP_109 = J.O(L35, 1.5d, J.O(L12, 28d, (-2d), 8d, 14d), J.O(L12, (-22d), 4d, 12d, 8d), J.O(L12, (-10d), (-24d), 3.2d, 8d), J.O(L1, 12d, 22d), J.O(L1, (-20d), 24d), J.A(J.A(0d, 36d, 8d), J.A(12d, 22d, 6d), J.A((-10d), (-24d), 19d), J.A((-20d), 24d, 10d), J.A(4d, 6d, 6d), J.A(0d, (-40d), 6d)));
SW_111 = J.O(L36, 1.5d, J.O(L1, 26d, (-4d)), J.O(L1, (-20d), (-16d)), J.O(L1, (-12d), 22d), J.A(J.A(26d, (-4d), 13d), J.A((-20d), (-16d), 11d), J.A(0d, (-36d), 8d), J.A((-36d), 0d, 8d), J.A((-12d), 22d, 6d)));
ISLANDS_116 = (Val)J.A0().Add(J.O(L37, "home", 0d, 0d, 0d, 19d, 16d, 1d, 0.07d, 1d, J.F2((_2, x_329, z_330) => (Val)((((fbm_25(((J.N(x_329) * 0.09d) + 3d), (J.N(z_330) * 0.09d)) - 0.5d) * 0.9d) + (1.5d * g_26(J.N(J.Add(x_329, (Val)(6d))), J.N(J.Add(z_330, (Val)(3d))), 5d))))), J.A(J.A(J.A(4d, 9d), J.A(1d, 2d), J.A(0d, (-8d)), J.A(0d, (-19d))), J.A(J.A(1d, 2d), J.A((-4d), (-1d)))))).Add(J.O(L37, "keep", 5d, 0.1d, 25d, 8.5d, 9d, 5d, 0.06d, 1d, J.F2((_3, x_331, z_332) => (Val)((0.3d * g_26(J.N(x_331), J.N(z_332), 5d)))), J.A(J.A(J.A(0d, (-8.5d)), J.A(0d, 0d))))).Add(J.O(L38, "main", SC_28, J.X(MAIN_29, ref S[15]), J.Y(MAIN_29, ref S[16]), J.Z(MAIN_29, ref S[17]), 52d, 34d, 2d, 0.09d, 1d, J.F2((_4, x_333, z_334) => (Val)((((((((fbm_25(((J.N(x_333) * 0.045d) + 10d), ((J.N(z_334) * 0.045d) + 3d)) - 0.5d) * 2.2d) + (13d * g_26(J.N(J.Add(x_333, (Val)(26d))), J.N(J.Add(z_334, (Val)(8d))), 11d))) + (2.4d * sstep_27(13d, 8d, Lib.Hypot(J.N(x_333), J.N(z_334))))) - (3.2d * g_26((J.N(x_333) - 24d), (J.N(z_334) - 12d), 7d))) + (4d * g_26((J.N(x_333) - 22d), J.N(J.Add(z_334, (Val)(30d))), 9d))) + (3d * g_26(J.N(J.Add(x_333, (Val)(4d))), J.N(J.Add(z_334, (Val)(40d))), 10d))))), J.A(J.A(J.A(0d, 52d), J.A(2d, 40d), J.A(5d, 30d), J.A(2d, 16d), J.A(0d, 8d)), J.A(J.A(2d, 16d), J.A((-10d), 10d), J.A((-18d), 2d), J.A((-24d), (-6d))), J.A(J.A(0d, (-8d)), J.A(2d, (-22d)), J.A((-2d), (-36d))), J.A(J.A(4d, (-6d)), J.A(14d, (-18d)), J.A(20d, (-27d))), J.A(J.A(5d, 30d), J.A(13d, 26d))))).Add(J.O(L37, "perch", ((J.Xn(MAIN_29, ref S[18]) - (26d * SC_28)) - 38d), 9d, ((J.Zn(MAIN_29, ref S[19]) - (8d * SC_28)) - 2d), 8d, 9d, 3d, 0.1d, 1d, J.F2((_5, x_335, z_336) => (Val)((((fbm_25((J.N(x_335) * 0.2d), (J.N(z_336) * 0.2d)) - 0.5d) * 0.6d) + (0.8d * g_26(J.N(x_335), J.N(z_336), 3d))))), J.A())).Add(J.O(L37, "step1", ((J.Xn(MAIN_29, ref S[20]) + (30d * SC_28)) + 3d), 8.4d, ((J.Zn(MAIN_29, ref S[21]) + (24d * SC_28)) - 2d), 2.7d, 3.5d, 4d, 0.12d, 0d, J.F0((_6) => (Val)(0d)), J.A())).Add(J.O(L37, "step2", ((J.Xn(MAIN_29, ref S[22]) + (30d * SC_28)) + 7d), 11.1d, ((J.Zn(MAIN_29, ref S[23]) + (24d * SC_28)) - 9d), 2.7d, 3.5d, 5d, 0.12d, 0d, J.F0((_7) => (Val)(0d)), J.A())).Add(J.O(L37, "crown", ((J.Xn(MAIN_29, ref S[24]) + (30d * SC_28)) + 1d), 13.6d, ((J.Zn(MAIN_29, ref S[25]) + (24d * SC_28)) - 16d), 6d, 7d, 6d, 0.1d, 1d, J.F2((_8, x_337, z_338) => (Val)((0.7d * g_26(J.N(x_337), J.N(z_338), 2.5d)))), J.A())).Add(J.O(L38, "mist", SC_28, J.X(MIST_76, ref S[26]), J.Y(MIST_76, ref S[27]), J.Z(MIST_76, ref S[28]), 44d, 30d, 7d, 0.09d, 1d, J.F2((_9, x_339, z_340) => { double d_341 = Lib.Hypot(J.N(x_339), J.N(z_340));
return (Val)(((((((fbm_25(((J.N(x_339) * 0.05d) + 30d), ((J.N(z_340) * 0.05d) + 8d)) - 0.5d) * 2d) - (7.5d * sstep_27(19d, 12d, d_341))) + (8.3d * sstep_27(6.5d, 3.2d, d_341))) + (5d * g_26((J.N(x_339) - 24d), J.N(J.Add(z_340, (Val)(22d))), 8d))) + (3.5d * g_26(J.N(J.Add(x_339, (Val)(20d))), (J.N(z_340) - 26d), 9d))));
}), J.A(J.A(J.A((-44d), 0d), J.A((-32d), 2d), J.A((-24d), 5d)), J.A(J.A((-24d), 5d), J.A((-20d), 17d), J.A((-6d), 26d), J.A(4d, 28d)), J.A(J.A((-24d), 5d), J.A((-22d), (-10d)), J.A((-12d), (-24d)), J.A(0d, (-30d)), J.A(14d, (-27d)))))).Add(J.O(L38, "hush", SC_28, J.X(HUSH_77, ref S[29]), J.Y(HUSH_77, ref S[30]), J.Z(HUSH_77, ref S[31]), 34d, 26d, 9d, 0.08d, 1d, J.F2((_10, x_342, z_343) => (Val)((((fbm_25(((J.N(x_342) * 0.06d) + 50d), ((J.N(z_343) * 0.06d) + 9d)) - 0.5d) * 1.6d) + (1.4d * sstep_27(10d, 5d, Lib.Hypot(J.N(x_342), J.N(z_343))))))), J.A(J.A(J.A((-34d), 0d), J.A((-24d), 0d), J.A((-15d), (-2d)))))).AddAll(J.M(HUSH_TIERS_81, N.map, ref S[32], J.F2((_11, t_344, k_345) => J.O(L37, J.Get(t_344, N.id, ref S[33]), (J.Xn(HUSH_77, ref S[34]) + J.Gn(t_344, N.lx, ref S[35])), (J.Yn(HUSH_77, ref S[36]) + J.Yn(t_344, ref S[37])), (J.Zn(HUSH_77, ref S[38]) + J.Gn(t_344, N.lz, ref S[39])), J.Get(t_344, N.R, ref S[40]), 6d, J.Add((Val)(30d), k_345), 0.09d, 1d, J.F2((_12, x_346, z_347) => (Val)((0.4d * g_26(J.N(x_346), J.N(z_347), 3d)))), J.A())))).Add(J.O(L38, "arena", SC_28, J.X(HUSH_77, ref S[41]), (J.Yn(HUSH_77, ref S[42]) + ARENA_Y_83), J.Z(HUSH_77, ref S[43]), 15d, 9d, 15d, 0.04d, 1d, J.F2((_13, x_348, z_349) => (Val)(((fbm_25((J.N(x_348) * 0.2d), (J.N(z_349) * 0.2d)) - 0.5d) * 0.3d))), J.A())).Add(J.O(L38, "gale", SC_28, J.X(GALE_78, ref S[44]), J.Y(GALE_78, ref S[45]), J.Z(GALE_78, ref S[46]), 40d, 30d, 16d, 0.09d, 1d, J.F2((_14, x_350, z_351) => (Val)(((((fbm_25(((J.N(x_350) * 0.05d) + 70d), ((J.N(z_351) * 0.05d) + 4d)) - 0.5d) * 2.6d) + (4.5d * g_26(J.N(J.Add(x_350, (Val)(24d))), (J.N(z_351) - 14d), 11d))) + (2d * sstep_27(11d, 7d, Lib.Hypot(J.N(x_350), J.N(z_351))))))), J.A(J.A(J.A(40d, 0d), J.A(26d, 0d), J.A(10d, 0d)), J.A(J.A(10d, 0d), J.A((-4d), (-6d)), J.A((-7d), (-9d))), J.A(J.A(10d, 0d), J.A(14d, 9d), J.A(15d, 15d)), J.A(J.A(14d, 9d), J.A(24d, 8d))))).AddAll(J.M(CRESTS_80, N.map, ref S[47], J.F2((_15, c_352, k_353) => J.O(L37, J.Get(c_352, N.id, ref S[48]), (J.Xn(GALE_78, ref S[49]) + J.Gn(c_352, N.lx, ref S[50])), (J.Yn(GALE_78, ref S[51]) + J.Yn(c_352, ref S[52])), (J.Zn(GALE_78, ref S[53]) + J.Gn(c_352, N.lz, ref S[54])), J.Get(c_352, N.R, ref S[55]), 6d, J.Add((Val)(40d), k_353), 0.09d, 1d, J.F2((_16, x_354, z_355) => (Val)((0.4d * g_26(J.N(x_354), J.N(z_355), 3d)))), J.A())))).Add(J.O(L38, "dusk", SC_28, J.X(DUSK_79, ref S[56]), J.Y(DUSK_79, ref S[57]), J.Z(DUSK_79, ref S[58]), 42d, 28d, 17d, 0.09d, 1d, J.F2((_17, x_356, z_357) => (Val)((((fbm_25(((J.N(x_356) * 0.06d) + 90d), ((J.N(z_357) * 0.06d) + 2d)) - 0.5d) * 1.8d) + (2.6d * g_26(J.N(x_356), (J.N(z_357) - 33d), 8d))))), J.A(J.A(J.A(0d, (-42d)), J.A(0d, (-31d)), J.A(0d, (-19d)), J.A(0d, (-6d))), J.A(J.A(0d, (-19d)), J.A((-10d), (-12d)), J.A((-18d), (-9d)), J.A((-26d), (-6d))), J.A(J.A(0d, (-19d)), J.A(9d, (-10d)), J.A(17d, (-4d)), J.A(26d, 2d)), J.A(J.A(0d, (-6d)), J.A((-4d), 14d), J.A(2d, 24d), J.A(0d, 33d))))).Add(J.O(L39, "cinder", SC_28, J.X(CINDER_30, ref S[59]), J.Y(CINDER_30, ref S[60]), J.Z(CINDER_30, ref S[61]), 44d, 34d, 61d, 0.1d, 0d, "cinder", J.F2((_18, x_358, z_359) => (Val)(((((((fbm_25(((J.N(x_358) * 0.06d) + 11d), ((J.N(z_359) * 0.06d) + 5d)) - 0.5d) * 2.4d) + (3d * sstep_27(13d, 6d, Lib.Hypot(J.N(x_358), J.N(z_359))))) + (9d * g_26(J.N(J.Add(x_358, (Val)(30d))), J.N(J.Add(z_359, (Val)(22d))), 7d))) + (6d * g_26((J.N(x_358) - 33d), J.N(J.Add(z_359, (Val)(18d))), 6d))) + (2.5d * g_26((J.N(x_358) - 18d), (J.N(z_359) - 26d), 8d))))), J.A(J.A(J.A(0d, 44d), J.A(0d, 30d), J.A(2d, 18d), J.A(0d, 8d)), J.A(J.A(0d, 8d), J.A((-14d), (-6d)), J.A((-26d), (-14d))), J.A(J.A(0d, 8d), J.A(14d, (-6d)), J.A(26d, (-14d))), J.A(J.A(0d, 8d), J.A(0d, (-20d)), J.A(0d, (-32d)))))).Add(J.O(L39, "rime", SC_28, J.X(RIME_35, ref S[62]), J.Y(RIME_35, ref S[63]), J.Z(RIME_35, ref S[64]), 46d, 34d, 71d, 0.08d, 0d, "rime", J.F2((_19, x_360, z_361) => { double dl_362 = Lib.Hypot((J.N(x_360) - J.Xn(RLAKE_73, ref S[65])), (J.N(z_361) - J.Zn(RLAKE_73, ref S[66])));
return (Val)(((((((((fbm_25(((J.N(x_360) * 0.06d) + 51d), ((J.N(z_361) * 0.06d) + 3d)) - 0.5d) * 1.8d) + (2d * sstep_27(11d, 5d, Lib.Hypot(J.N(x_360), J.N(z_361))))) - (4.2d * sstep_27((J.Gn(RLAKE_73, N.r, ref S[67]) + 2d), (J.Gn(RLAKE_73, N.r, ref S[68]) - 1d), dl_362))) + (4.2d * sstep_27(J.N(J.Add(J.Get(RLAKE_73, N.isle, ref S[69]), (Val)(1.5d))), (J.N(J.Get(RLAKE_73, N.isle, ref S[70])) - 0.5d), dl_362))) + (4d * g_26(J.N(J.Add(x_360, (Val)(22d))), J.N(J.Add(z_361, (Val)(30d))), 7d))) + (3.5d * g_26((J.N(x_360) - 24d), (J.N(z_361) - 30d), 8d))) + (2.5d * g_26(J.N(J.Add(x_360, (Val)(34d))), (J.N(z_361) - 24d), 6d))));
}), J.A(J.A(J.A(0d, 46d), J.A(0d, 30d), J.A(0d, 8d)), J.A(J.A(0d, (-6d)), J.A(0d, (-24d)), J.A(0d, (-40d))), J.A(J.A((-6d), 2d), J.A((-18d), (-2d))), J.A(J.A(6d, 2d), J.A(12d, 2d)), J.A(J.A(0d, 22d), J.A((-12d), 20d))))).Add(J.O(L40, "clock", SC_28, J.X(CLOCK_36, ref S[71]), J.Y(CLOCK_36, ref S[72]), J.Z(CLOCK_36, ref S[73]), 40d, 34d, 81d, 0.08d, 1d, 0.62d, "clock", J.F2((_20, x_363, z_364) => (Val)((((((fbm_25(((J.N(x_363) * 0.07d) + 61d), ((J.N(z_364) * 0.07d) + 9d)) - 0.5d) * 1.6d) + (1.6d * sstep_27(10d, 5d, Lib.Hypot(J.N(x_363), J.N(z_364))))) + (3d * g_26(J.N(J.Add(x_363, (Val)(20d))), (J.N(z_364) - 26d), 6d))) + (2.5d * g_26((J.N(x_363) - 26d), (J.N(z_364) - 22d), 5d))))), J.A(J.A(J.A(0d, 40d), J.A(0d, 24d), J.A(0d, 7d)), J.A(J.A((-6d), 0d), J.A((-18d), (-2d))), J.A(J.A(6d, 0d), J.A(18d, (-2d))), J.A(J.A(0d, (-7d)), J.A(0d, (-26d)))))).Add(J.O(L39, "tide", SC_28, J.X(TIDE_67, ref S[74]), J.Y(TIDE_67, ref S[75]), J.Z(TIDE_67, ref S[76]), 44d, 30d, 91d, 0.04d, 0d, "tide", J.F2((_21, x_365, z_366) => { double r_367 = Lib.Hypot(J.N(x_365), J.N(z_366));
double bar_368 = 0d;
{ Arr t1 = J.It(TBARS_69); for (int it1 = 0; it1 < t1.n; it1++) { Val b_371 = t1.a[it1];
{ { double k_372 = 1d;
for (; (k_372 < J.Len(b_371)); k_372++) { { _ = (bar_368 = Lib.Max(bar_368, (1d - sstep_27(1.2d, 2.6d, tseg_37(J.N(x_365), J.N(z_366), J.At(b_371, (k_372 - 1d)), J.At(b_371, k_372))))));
} } }
} } }
double cw_369 = (1d - sstep_27(1.4d, 2.6d, tseg_37(J.N(x_365), J.N(z_366), J.A(0d, 40d), J.A(0d, 11d))));
double rock_370 = 0d;
{ Arr t2 = J.It(TSHRINES_68); for (int it2 = 0; it2 < t2.n; it2++) { Val t_373 = t2.a[it2];
{ _ = (rock_370 = Lib.Max(rock_370, sstep_27(5.5d, 3.4d, Lib.Hypot((J.N(x_365) - J.Xn(t_373, ref S[77])), (J.N(z_366) - J.Zn(t_373, ref S[78]))))));
} } }
return (Val)(Lib.Max(Lib.Max(Lib.Max(J.N(J.Add(J.Add(J.Add(J.Get(TSEA_70, N.bed, ref S[79]), (Val)(((fbm_25(((J.N(x_365) * 0.08d) + 7d), ((J.N(z_366) * 0.08d) + 3d)) - 0.5d) * 0.6d))), (Val)((6.2d * sstep_27(13d, 7d, r_367)))), (Val)((6.6d * sstep_27(32d, 36d, r_367))))), J.N(J.Add(J.Add(J.Get(TSEA_70, N.bed, ref S[80]), (Val)((2.4d * bar_368))), (Val)(((fbm_25((J.N(x_365) * 0.3d), (J.N(z_366) * 0.3d)) - 0.5d) * 0.2d))))), J.N(J.Add(J.Get(TSEA_70, N.bed, ref S[81]), (Val)((5.2d * cw_369))))), J.N(J.Add(J.Get(TSEA_70, N.bed, ref S[82]), (Val)((7.4d * rock_370))))));
}), J.A())).Add(J.O(L39, "sun", SC_28, J.X(SUN_65, ref S[83]), J.Y(SUN_65, ref S[84]), J.Z(SUN_65, ref S[85]), 46d, 34d, 131d, 0.03d, 0d, "sun", J.F2((_22, x_374, z_375) => { double r_376 = Lib.Hypot(J.N(x_374), J.N(z_375));
double court_377 = 0d;
{ Arr t3 = J.It(SCOURTS_66); for (int it3 = 0; it3 < t3.n; it3++) { Val c_379 = t3.a[it3];
{ _ = (court_377 = Lib.Max(court_377, (1d - sstep_27(10d, 12.5d, Lib.Hypot((J.N(x_374) - J.Xn(c_379, ref S[86])), (J.N(z_375) - J.Zn(c_379, ref S[87])))))));
} } }
double base_378 = ((((fbm_25(((J.N(x_374) * 0.06d) + 13d), ((J.N(z_375) * 0.06d) + 5d)) - 0.5d) * 2.4d) + (1.2d * sstep_27(30d, 42d, r_376))) + (2.2d * g_26(J.N(x_374), J.N(J.Add(z_375, (Val)(40d))), 5d)));
return (Val)(((base_378 * (1d - court_377)) + (2.6d * sstep_27(15d, 11d, r_376))));
}), J.A(J.A(J.A(0d, 44d), J.A(0d, 12d)), J.A(J.A(0d, (-12d)), J.A(0d, (-17d))), J.A(J.A(10d, 6d), J.A(16d, 9d)), J.A(J.A((-10d), 6d), J.A((-16d), 9d))))).Add(J.O(L37, "spire", J.X(SPIRE_42, ref S[88]), J.Y(SPIRE_42, ref S[89]), J.Z(SPIRE_42, ref S[90]), 11d, 18d, 171d, 0.08d, 1d, J.F2((_23, x_380, z_381) => (Val)((0.5d * g_26(J.N(x_380), J.N(z_381), 5d)))), J.A())).Add(J.O(L40, "storm", SC_28, J.X(STORM_45, ref S[91]), J.Y(STORM_45, ref S[92]), J.Z(STORM_45, ref S[93]), 44d, 34d, 181d, 0.1d, 1d, 0.62d, "storm", J.F2((_24, x_382, z_383) => (Val)(((((fbm_25(((J.N(x_382) * 0.07d) + 3d), ((J.N(z_383) * 0.07d) + 17d)) - 0.5d) * 3d) + (0.9d * sstep_27(30d, 42d, Lib.Hypot(J.N(x_382), J.N(z_383))))) + (1.4d * g_26(J.N(x_382), J.N(z_383), 6d))))), J.A())).Add(J.O(L39, "prism", SC_28, J.X(PRISM_63, ref S[94]), J.Y(PRISM_63, ref S[95]), J.Z(PRISM_63, ref S[96]), 44d, 32d, 191d, 0.08d, 0d, "prism", J.F2((_25, x_384, z_385) => (Val)(((((fbm_25(((J.N(x_384) * 0.06d) + 9d), ((J.N(z_385) * 0.06d) + 4d)) - 0.5d) * 2.4d) + (0.9d * sstep_27(30d, 42d, Lib.Hypot(J.N(x_384), J.N(z_385))))) + (1.2d * g_26(J.N(x_384), J.N(z_385), 6d))))), J.A())).Add(J.O(L40, "echo", SC_28, J.X(ECHO_62, ref S[97]), J.Y(ECHO_62, ref S[98]), J.Z(ECHO_62, ref S[99]), 44d, 30d, 211d, 0.09d, 1d, 0.62d, "echo", J.F2((_26, x_386, z_387) => (Val)(((((fbm_25(((J.N(x_386) * 0.05d) + 3d), ((J.N(z_387) * 0.05d) + 7d)) - 0.5d) * 2.2d) + (1.1d * sstep_27(30d, 42d, Lib.Hypot(J.N(x_386), J.N(z_387))))) + (1.2d * g_26(J.N(x_386), J.N(z_387), 6d))))), J.A())).Add(J.O(L40, "cap", SC_28, J.X(CAP_61, ref S[100]), J.Y(CAP_61, ref S[101]), J.Z(CAP_61, ref S[102]), 44d, 30d, 233d, 0.09d, 1d, 0.62d, "cap", J.F2((_27, x_388, z_389) => (Val)(((((fbm_25(((J.N(x_388) * 0.055d) + 5d), ((J.N(z_389) * 0.055d) + 1d)) - 0.5d) * 2d) + (0.9d * sstep_27(30d, 42d, Lib.Hypot(J.N(x_388), J.N(z_389))))) + (1.2d * g_26(J.N(x_388), J.N(z_389), 6d))))), J.A())).Add(J.O(L41, "capW", (J.Xn(CAP_61, ref S[103]) - 90d), J.Y(CAP_61, ref S[104]), J.Z(CAP_61, ref S[105]), 8d, 14d, 237d, 0.1d, 0d, "cap", J.F2((_28, x_390, z_391) => (Val)((0.4d * g_26(J.N(x_390), J.N(z_391), 4d)))), J.A())).Add(J.O(L39, "bub", SC_28, J.X(BUB_60, ref S[106]), J.Y(BUB_60, ref S[107]), J.Z(BUB_60, ref S[108]), 44d, 30d, 251d, 0.1d, 0d, "bub", J.F2((_29, x_392, z_393) => (Val)(((((fbm_25(((J.N(x_392) * 0.05d) + 9d), ((J.N(z_393) * 0.05d) + 3d)) - 0.5d) * 1.6d) + (0.7d * sstep_27(32d, 42d, Lib.Hypot(J.N(x_392), J.N(z_393))))) + (1d * g_26(J.N(x_392), J.N(z_393), 6d))))), J.A())).Add(J.O(L39, "tee", SC_28, J.X(TEE_59, ref S[109]), J.Y(TEE_59, ref S[110]), J.Z(TEE_59, ref S[111]), 44d, 30d, 271d, 0.08d, 1d, "tee", J.F2((_30, x_394, z_395) => (Val)(((((fbm_25(((J.N(x_394) * 0.04d) + 2d), ((J.N(z_395) * 0.04d) + 7d)) - 0.5d) * 2.2d) + (0.5d * sstep_27(30d, 42d, Lib.Hypot(J.N(x_394), J.N(z_395))))) + (1d * g_26(J.N(x_394), J.N(z_395), 6d))))), J.A())).Add(J.O(L39, "roll", SC_28, J.X(ROLL_46, ref S[112]), J.Y(ROLL_46, ref S[113]), J.Z(ROLL_46, ref S[114]), 44d, 30d, 283d, 0.06d, 1d, "roll", J.F2((_31, x_396, z_397) => { double d_398 = Lib.Hypot(J.N(x_396), J.N(z_397));
return (Val)(((9d * (1d - sstep_27(3d, 27d, d_398))) + (((fbm_25(((J.N(x_396) * 0.05d) + 3d), ((J.N(z_397) * 0.05d) + 9d)) - 0.5d) * 0.25d) * sstep_27(24d, 30d, d_398))));
}), J.A())).Add(J.O(L39, "ring", SC_28, J.X(RING_47, ref S[115]), J.Y(RING_47, ref S[116]), J.Z(RING_47, ref S[117]), 44d, 30d, 293d, 0.07d, 1d, "ring", J.F2((_32, x_399, z_400) => { double d_401 = Lib.Hypot(J.N(x_399), J.N(z_400));
return (Val)(((3.5d * (1d - sstep_27(8d, 36d, d_401))) + ((((fbm_25(((J.N(x_399) * 0.06d) + 7d), ((J.N(z_400) * 0.06d) + 2d)) - 0.5d) * 2.2d) * sstep_27(6d, 14d, d_401)) * (1d - sstep_27(30d, 40d, d_401)))));
}), J.A())).Add(J.O(L41, "ringW", (J.Xn(RING_47, ref S[118]) - 108d), J.Y(RING_47, ref S[119]), J.Z(RING_47, ref S[120]), 10d, 14d, 297d, 0.07d, 1d, "ring", J.F0((_33) => (Val)(0d)), J.A())).Add(J.O(L41, "rollW", (J.Xn(ROLL_46, ref S[121]) - 90d), J.Y(ROLL_46, ref S[122]), J.Z(ROLL_46, ref S[123]), 10d, 14d, 287d, 0.06d, 1d, "roll", J.F0((_34) => (Val)(0d)), J.A())).Add(J.O(L42, "tind", SC_28, J.X(TIND_49, ref S[124]), J.Y(TIND_49, ref S[125]), J.Z(TIND_49, ref S[126]), 44d, 30d, 317d, 0.07d, 1d, true, "tind", tindH_115_v, J.A())).Add(J.O(L43, "tindN", J.X(TIND_49, ref S[127]), (J.Yn(TIND_49, ref S[128]) + 2d), (J.Zn(TIND_49, ref S[129]) - 253d), 8d, 14d, 319d, 0.06d, 1d, true, "tind", J.F0((_35) => (Val)(0d)), J.A())).Add(J.O(L43, "tindW", (J.Xn(TIND_49, ref S[130]) - 108d), (J.Yn(TIND_49, ref S[131]) + 2d), (J.Zn(TIND_49, ref S[132]) + 16d), 9d, 14d, 323d, 0.06d, 1d, true, "tind", J.F0((_36) => (Val)(0d)), J.A())).Add(J.O(L39, "trun", SC_28, J.X(TRUN_51, ref S[133]), J.Y(TRUN_51, ref S[134]), J.Z(TRUN_51, ref S[135]), 44d, 30d, 361d, 0.06d, 1d, "trun", trunH_113_v, J.A(J.A(J.A((-4d), 15.6d), J.A(0d, 13.2d), J.A(3d, 11.5d), J.A(12d, 6d)), J.A(J.A(0d, (-31d)), J.A(0d, (-44d))), J.A(J.A((-6d), (-12d)), J.A((-10d), (-11d)), J.A((-17d), (-8.4d)), J.A((-21d), (-4d)), J.A((-25d), 3d), J.A((-27d), 8.5d)), J.A(J.A((-17d), (-8.4d)), J.A((-22d), (-7.6d)), J.A((-28.5d), (-7d)), J.A((-33d), (-7.2d)), J.A((-44d), (-7d))), J.A(J.A((-28.5d), (-7d)), J.A((-31.5d), (-10.5d)), J.A((-34.5d), (-17d))), J.A(J.A(28d, 13.2d), J.A(28.2d, 15.6d), J.A(28.4d, 18.2d)), Lib.Array_from(J.O(L44, 13d), J.F2((_37, __402, k_403) => J.A((J.Xn(J.Get(TR_94, N.guard, ref S[136]), ref S[137]) + (Lib.Cos(((J.N(k_403) / 12d) * 6.2832d)) * J.Gn(TR_94, N.loopR, ref S[138]))), (J.Zn(J.Get(TR_94, N.guard, ref S[139]), ref S[140]) + (Lib.Sin(((J.N(k_403) / 12d) * 6.2832d)) * J.Gn(TR_94, N.loopR, ref S[141]))))))))).Add(J.O(L41, "trunN", J.X(TRUN_51, ref S[142]), (J.Yn(TRUN_51, ref S[143]) - 6d), (J.Zn(TRUN_51, ref S[144]) - 152d), 12d, 14d, 363d, 0.06d, 1d, "trun", J.F2((_38, x_404, z_405) => (Val)((0.2d * g_26(J.N(x_404), J.N(z_405), 5d)))), J.A())).Add(J.O(L39, "lode", SC_28, J.X(LODE_52, ref S[145]), J.Y(LODE_52, ref S[146]), J.Z(LODE_52, ref S[147]), 44d, 30d, 371d, 0.06d, 1d, "lode", lodeH_96_v, J.A())).Add(J.O(L41, "lodeN", J.X(LODE_52, ref S[148]), J.Y(LODE_52, ref S[149]), (J.Zn(LODE_52, ref S[150]) - 120d), 12d, 14d, 373d, 0.06d, 1d, "lode", J.F2((_39, x_406, z_407) => (Val)((0.3d * g_26(J.N(x_406), J.N(z_407), 5d)))), J.A())).Add(J.O(L39, "slip", SC_28, J.X(SLIP_57, ref S[151]), J.Y(SLIP_57, ref S[152]), J.Z(SLIP_57, ref S[153]), 44d, 30d, 383d, 0.05d, 1d, "slip", slipH_98_v, J.A())).Add(J.O(L41, "slipN", J.X(SLIP_57, ref S[154]), J.Add(J.Y(SLIP_57, ref S[155]), J.Get(SD_97, N.@base, ref S[156])), (J.Zn(SLIP_57, ref S[157]) - 94d), 10d, 14d, 389d, 0.05d, 1d, "slip", J.F2((_40, x_408, z_409) => (Val)((0.25d * g_26(J.N(x_408), J.N(z_409), 5d)))), J.A())).Add(J.O(L41, "slipS", (J.Xn(SLIP_57, ref S[158]) - 94d), J.Add(J.Add(J.Y(SLIP_57, ref S[159]), J.Get(SD_97, N.@base, ref S[160])), (Val)(9d)), J.Z(SLIP_57, ref S[161]), 6d, 24d, 397d, 0.04d, 1d, "slip", J.F0((_41) => (Val)(0d)), J.A())).Add(J.O(L41, "skiln", (J.Xn(SLIP_57, ref S[162]) + 112d), J.Y(SLIP_57, ref S[163]), (J.Zn(SLIP_57, ref S[164]) + 20d), 24d, 18d, 409d, 0.06d, 1d, "slip", J.F2((_42, x_410, z_411) => (Val)((0.3d * g_26(J.N(x_410), J.N(z_411), 7d)))), J.A())).Add(J.O(L41, "shoak", (J.Xn(SWAY_53, ref S[165]) + 112d), J.Y(SWAY_53, ref S[166]), (J.Zn(SWAY_53, ref S[167]) + 20d), 24d, 18d, 439d, 0.06d, 1d, "sway", J.F2((_43, x_412, z_413) => (Val)((0.3d * g_26(J.N(x_412), J.N(z_413), 7d)))), J.A())).Add(J.O(L39, "gliss", SC_28, J.X(GLISS_54, ref S[168]), J.Y(GLISS_54, ref S[169]), J.Z(GLISS_54, ref S[170]), 50d, 30d, 471d, 0.05d, 0d, "gliss", glissH_108_v, J.A(J.A(J.A(0d, 40d), J.A(0d, 26d))))).Add(J.O(L41, "glight", (J.Xn(GLISS_54, ref S[171]) + J.Xn(J.Get(GL_103, N.light, ref S[172]), ref S[173])), J.Add(J.Y(GLISS_54, ref S[174]), J.Get(GL_103, N.@base, ref S[175])), (J.Zn(GLISS_54, ref S[176]) + J.Zn(J.Get(GL_103, N.light, ref S[177]), ref S[178])), J.Get(J.Get(GL_103, N.light, ref S[179]), N.R, ref S[180]), 18d, 477d, 0.06d, 0d, "gliss", J.F0((_44) => (Val)(0d)), J.A())).Add(J.O(L41, "glissW", (J.Xn(GLISS_54, ref S[181]) - 200d), J.Add(J.Y(GLISS_54, ref S[182]), J.Get(GL_103, N.deck, ref S[183])), (J.Zn(GLISS_54, ref S[184]) - 38.5d), 10d, 16d, 473d, 0.05d, 0d, "gliss", J.F0((_45) => (Val)(0d)), J.A())).Add(J.O(L45, "mum", SC_28, J.X(MUM_55, ref S[185]), J.Y(MUM_55, ref S[186]), J.Z(MUM_55, ref S[187]), 44d, 30d, 461d, 0.05d, 1d, "mum", mumH_102_v, mumBare_101_v, J.A(J.A(J.A(0d, 38d), J.A(4d, 24d), J.A(6d, 16d)), J.A(J.A(6d, 16d), J.A(14d, 6d), J.A(21d, (-4d)), J.A(23.5d, (-6d))), J.A(J.A(6d, 16d), J.A((-2d), 0d), J.A((-3d), (-22d))), J.A(J.A(6d, 16d), J.A((-12d), 8d), J.A((-18d), 4d)), J.A(J.A(4d, 24d), J.A((-8d), 27d), J.A((-12d), 27d)), J.A(J.A(6d, 16d), J.A(14d, 24d), J.A(19d, 27d)), J.A(J.A((-12d), 8d), J.A((-18d), (-4d)), J.A((-22d), (-12d)))))).Add(J.O(L41, "mumW", (J.Xn(MUM_55, ref S[188]) - 132d), J.Add(J.Y(MUM_55, ref S[189]), J.Get(MF_99, N.@base, ref S[190])), (J.Zn(MUM_55, ref S[191]) + 4d), 10d, 16d, 463d, 0.05d, 1d, "mum", J.F2((_46, x_414, z_415) => (Val)((0.25d * g_26(J.N(x_414), J.N(z_415), 5d)))), J.A())).Add(J.O(L46, "mplay", (J.Xn(MUM_55, ref S[192]) + 124d), J.Add(J.Y(MUM_55, ref S[193]), J.Get(MF_99, N.@base, ref S[194])), (J.Zn(MUM_55, ref S[195]) + 12d), 24d, 18d, 467d, 0.06d, 1d, "mum", J.F2((_47, x_416, z_417) => (Val)((0.3d * g_26(J.N(x_416), J.N(z_417), 7d)))), J.F2((_48, x_418, z_419) => (Val)((Lib.Hypot(J.N(x_418), J.N(z_419)) < 21d))), J.A())).Add(J.O(L41, "sspin", (J.Xn(SPAN_56, ref S[196]) + 120d), J.Add(J.Y(SPAN_56, ref S[197]), J.Get(SP_109, N.@base, ref S[198])), (J.Zn(SPAN_56, ref S[199]) + 20d), 24d, 18d, 457d, 0.06d, 1d, "span", J.F2((_49, x_420, z_421) => (Val)((0.3d * g_26(J.N(x_420), J.N(z_421), 7d)))), J.A())).Add(J.O(L39, "span", SC_28, J.X(SPAN_56, ref S[200]), J.Y(SPAN_56, ref S[201]), J.Z(SPAN_56, ref S[202]), 44d, 30d, 449d, 0.05d, 1d, "span", spanH_110_v, J.A())).Add(J.O(L41, "spanN", J.X(SPAN_56, ref S[203]), (J.N(J.Add(J.Y(SPAN_56, ref S[204]), J.Get(SP_109, N.@base, ref S[205]))) - 13d), (J.Zn(SPAN_56, ref S[206]) - 150d), 8d, 30d, 451d, 0.04d, 1d, "span", J.F0((_50) => (Val)(0d)), J.A())).Add(J.O(L41, "spanP", (J.Xn(SPAN_56, ref S[207]) - 4d), (J.N(J.Add(J.Y(SPAN_56, ref S[208]), J.Get(SP_109, N.@base, ref S[209]))) - 12d), (J.Zn(SPAN_56, ref S[210]) - 184d), 5d, 36d, 453d, 0.03d, 0d, "span", J.F0((_51) => (Val)(0d)), J.A())).Add(J.O(L41, "spanW", (J.Xn(SPAN_56, ref S[211]) - 132d), J.Add(J.Y(SPAN_56, ref S[212]), J.Get(SP_109, N.@base, ref S[213])), (J.Zn(SPAN_56, ref S[214]) + 4d), 10d, 16d, 457d, 0.05d, 1d, "span", J.F2((_52, x_422, z_423) => (Val)((0.25d * g_26(J.N(x_422), J.N(z_423), 5d)))), J.A())).Add(J.O(L39, "sway", SC_28, J.X(SWAY_53, ref S[215]), J.Y(SWAY_53, ref S[216]), J.Z(SWAY_53, ref S[217]), 44d, 30d, 419d, 0.05d, 1d, "sway", swayH_112_v, J.A())).Add(J.O(L41, "swayN", J.X(SWAY_53, ref S[218]), J.Add(J.Add(J.Y(SWAY_53, ref S[219]), J.Get(SW_111, N.@base, ref S[220])), (Val)(12d)), (J.Zn(SWAY_53, ref S[221]) - 94d), 7d, 34d, 421d, 0.04d, 1d, "sway", J.F0((_53) => (Val)(0d)), J.A())).Add(J.O(L41, "swayW", (J.Xn(SWAY_53, ref S[222]) - 124d), J.Add(J.Y(SWAY_53, ref S[223]), J.Get(SW_111, N.@base, ref S[224])), J.Z(SWAY_53, ref S[225]), 10d, 14d, 431d, 0.05d, 1d, "sway", J.F2((_54, x_424, z_425) => (Val)((0.25d * g_26(J.N(x_424), J.N(z_425), 5d)))), J.A())).Add(J.O(L41, "swayP", (J.Xn(SWAY_53, ref S[226]) - 24d), J.Add(J.Y(SWAY_53, ref S[227]), J.Get(SW_111, N.@base, ref S[228])), (J.Zn(SWAY_53, ref S[229]) + 82d), 6d, 12d, 433d, 0.04d, 1d, "sway", J.F0((_55) => (Val)(0d)), J.A())).Add(J.O(L41, "slipW", (J.Xn(SLIP_57, ref S[230]) - 124d), J.Add(J.Y(SLIP_57, ref S[231]), J.Get(SD_97, N.@base, ref S[232])), J.Z(SLIP_57, ref S[233]), 10d, 14d, 401d, 0.05d, 1d, "slip", J.F2((_56, x_426, z_427) => (Val)((0.25d * g_26(J.N(x_426), J.N(z_427), 5d)))), J.A())).Add(J.O(L41, "lstar", (J.Xn(LODE_52, ref S[234]) + 112d), J.Y(LODE_52, ref S[235]), (J.Zn(LODE_52, ref S[236]) + 20d), 24d, 18d, 379d, 0.06d, 1d, "lode", J.F2((_57, x_428, z_429) => (Val)((0.3d * g_26(J.N(x_428), J.N(z_429), 6d)))), J.A())).Add(J.O(L41, "tround", (J.Xn(TRUN_51, ref S[237]) + 118d), J.Y(TRUN_51, ref S[238]), (J.Zn(TRUN_51, ref S[239]) + 24d), 24d, 18d, 367d, 0.06d, 1d, "trun", J.F2((_58, x_430, z_431) => (Val)((0.3d * g_26(J.N(x_430), J.N(z_431), 6d)))), J.A())).Add(J.O(L41, "trunW", (J.Xn(TRUN_51, ref S[240]) - 142d), (J.Yn(TRUN_51, ref S[241]) - 4d), (J.Zn(TRUN_51, ref S[242]) - 10d), 12d, 14d, 365d, 0.06d, 1d, "trun", J.F2((_59, x_432, z_433) => (Val)((0.2d * g_26(J.N(x_432), J.N(z_433), 5d)))), J.A())).Add(J.O(L39, "wool", SC_28, J.X(WOOL_50, ref S[243]), J.Y(WOOL_50, ref S[244]), J.Z(WOOL_50, ref S[245]), 44d, 30d, 351d, 0.06d, 1d, "wool", woolH_93_v, J.A())).Add(J.O(L41, "woolW", (J.Xn(WOOL_50, ref S[246]) - 150d), (J.Yn(WOOL_50, ref S[247]) + 1.5d), (J.Zn(WOOL_50, ref S[248]) + 8d), 12d, 14d, 353d, 0.06d, 1d, "wool", J.F2((_60, x_434, z_435) => (Val)((0.2d * g_26(J.N(x_434), J.N(z_435), 5d)))), J.A())).Add(J.O(L39, "weir", SC_28, J.X(WEIR_58, ref S[249]), J.Y(WEIR_58, ref S[250]), J.Z(WEIR_58, ref S[251]), 44d, 30d, 337d, 0.06d, 1d, "weir", weirH_114_v, Lib.Object_values(J.Get(WF_91, N.ch, ref S[252])))).Add(J.O(L41, "weirN", (J.Xn(WEIR_58, ref S[253]) + 10d), (J.Yn(WEIR_58, ref S[254]) + 2d), (J.Zn(WEIR_58, ref S[255]) - 104d), 7d, 16d, 339d, 0.05d, 1d, "weir", J.F0((_61) => (Val)(0d)), J.A())).Add(J.O(L41, "weirW", (J.Xn(WEIR_58, ref S[256]) - 128d), (J.Yn(WEIR_58, ref S[257]) + 1d), (J.Zn(WEIR_58, ref S[258]) - 6d), 11d, 14d, 341d, 0.06d, 1d, "weir", J.F2((_62, x_436, z_437) => (Val)((0.3d * g_26(J.N(x_436), J.N(z_437), 5d)))), J.A())).Add(J.O(L41, "wbarn", (J.Xn(WOOL_50, ref S[259]) + 116d), J.Y(WOOL_50, ref S[260]), (J.Zn(WOOL_50, ref S[261]) - 6d), 24d, 18d, 357d, 0.06d, 1d, "wool", J.F2((_63, x_438, z_439) => (Val)((0.3d * g_26(J.N(x_438), J.N(z_439), 6d)))), J.A())).Add(J.O(L41, "wstair", (J.Xn(WEIR_58, ref S[262]) + 116d), J.Y(WEIR_58, ref S[263]), (J.Zn(WEIR_58, ref S[264]) - 6d), 24d, 18d, 343d, 0.06d, 1d, "weir", J.F2((_64, x_440, z_441) => (Val)((0.3d * g_26(J.N(x_440), J.N(z_441), 6d)))), J.A())).Add(J.O(L43, "tgran", (J.Xn(TIND_49, ref S[265]) + 114d), J.Y(TIND_49, ref S[266]), (J.Zn(TIND_49, ref S[267]) - 6d), 26d, 18d, 331d, 0.06d, 1d, true, "tind", J.F2((_65, x_442, z_443) => (Val)((0.3d * g_26(J.N(x_442), J.N(z_443), 6d)))), J.A())).Add(J.O(L45, "year", SC_28, J.X(YEAR_48, ref S[268]), J.Y(YEAR_48, ref S[269]), J.Z(YEAR_48, ref S[270]), 44d, 30d, 307d, 0.07d, 1d, "year", yearH_88_v, yearWet_89_v, J.A())).Add(J.O(L41, "yearW", (J.Xn(YEAR_48, ref S[271]) - 180d), (J.Yn(YEAR_48, ref S[272]) + 5d), J.Z(YEAR_48, ref S[273]), 10d, 14d, 311d, 0.07d, 1d, "year", J.F0((_66) => (Val)(0d)), J.A())).Add(J.O(L41, "yalm", (J.Xn(YEAR_48, ref S[274]) + 122d), J.Y(YEAR_48, ref S[275]), (J.Zn(YEAR_48, ref S[276]) + 14d), 26d, 18d, 313d, 0.06d, 1d, "year", J.F2((_67, x_444, z_445) => (Val)((0.25d * g_26(J.N(x_444), J.N(z_445), 5d)))), J.A())).Add(J.O(L41, "rgyre", (J.Xn(RING_47, ref S[277]) + 112d), J.Y(RING_47, ref S[278]), (J.Zn(RING_47, ref S[279]) + 12d), 22d, 18d, 301d, 0.06d, 1d, "ring", J.F2((_68, x_446, z_447) => (Val)((0.25d * g_26(J.N(x_446), J.N(z_447), 5d)))), J.A())).Add(J.O(L41, "rmill", (J.Xn(ROLL_46, ref S[280]) + 106d), J.Y(ROLL_46, ref S[281]), (J.Zn(ROLL_46, ref S[282]) - 26d), 22d, 18d, 289d, 0.06d, 1d, "roll", J.F2((_69, x_448, z_449) => (Val)((0.25d * g_26(J.N(x_448), J.N(z_449), 5d)))), J.A())).Add(J.O(L41, "tscale", (J.Xn(TEE_59, ref S[283]) + 96d), J.Y(TEE_59, ref S[284]), (J.Zn(TEE_59, ref S[285]) + 8d), 13d, 16d, 281d, 0.08d, 0d, "tee", J.F2((_70, x_450, z_451) => (Val)((0.25d * g_26(J.N(x_450), J.N(z_451), 5d)))), J.A())).Add(J.O(L41, "teeW", (J.Xn(TEE_59, ref S[286]) - 104d), (J.Yn(TEE_59, ref S[287]) + 6d), J.Z(TEE_59, ref S[288]), 10d, 14d, 277d, 0.08d, 1d, "tee", J.F2((_71, x_452, z_453) => (Val)((0.3d * g_26(J.N(x_452), J.N(z_453), 4d)))), J.A())).Add(J.O(L41, "bubW", (J.Xn(BUB_60, ref S[289]) - 98d), (J.Yn(BUB_60, ref S[290]) + 12d), J.Z(BUB_60, ref S[291]), 9d, 14d, 257d, 0.1d, 0d, "bub", J.F2((_72, x_454, z_455) => (Val)((0.4d * g_26(J.N(x_454), J.N(z_455), 4d)))), J.A())).Add(J.O(L41, "bbell", (J.Xn(BUB_60, ref S[292]) + 96d), J.Y(BUB_60, ref S[293]), (J.Zn(BUB_60, ref S[294]) - 8d), 13d, 16d, 263d, 0.08d, 0d, "bub", J.F2((_73, x_456, z_457) => (Val)((0.25d * g_26(J.N(x_456), J.N(z_457), 5d)))), J.A())).Add(J.O(L41, "cspore", (J.Xn(CAP_61, ref S[295]) + 96d), J.Y(CAP_61, ref S[296]), (J.Zn(CAP_61, ref S[297]) + 8d), 13d, 16d, 241d, 0.08d, 0d, "cap", J.F2((_74, x_458, z_459) => (Val)((0.25d * g_26(J.N(x_458), J.N(z_459), 5d)))), J.A())).Add(J.O(L41, "pkal", (J.Xn(PRISM_63, ref S[298]) + 100d), J.Y(PRISM_63, ref S[299]), (J.Zn(PRISM_63, ref S[300]) + 10d), 13d, 16d, 97d, 0.08d, 0d, "prism", J.F2((_75, x_460, z_461) => (Val)((0.25d * g_26(J.N(x_460), J.N(z_461), 5d)))), J.A())).Add(J.O(L41, "prismW", (J.Xn(PRISM_63, ref S[301]) - 126d), (J.Yn(PRISM_63, ref S[302]) + 3d), (J.Zn(PRISM_63, ref S[303]) + 2d), 8d, 14d, 193d, 0.1d, 0d, "prism", J.F2((_76, x_462, z_463) => (Val)((0.5d * g_26(J.N(x_462), J.N(z_463), 4d)))), J.A())).Add(J.O(L41, "stormW", (J.Xn(STORM_45, ref S[304]) - 118d), (J.Yn(STORM_45, ref S[305]) + 8d), (J.Zn(STORM_45, ref S[306]) + 6d), 8d, 14d, 183d, 0.1d, 0d, "storm", J.F2((_77, x_464, z_465) => (Val)((0.6d * g_26(J.N(x_464), J.N(z_465), 4d)))), J.A())).Add(J.O(L39, "dune", SC_28, J.X(DUNE_43, ref S[307]), J.Y(DUNE_43, ref S[308]), J.Z(DUNE_43, ref S[309]), 44d, 28d, 161d, 0.06d, 0d, "dune", J.F2((_78, x_466, z_467) => { double flat_468 = 0d;
{ Arr t4 = J.It(DPITS_44); for (int it4 = 0; it4 < t4.n; it4++) { Val q_470 = t4.a[it4];
{ _ = (flat_468 = Lib.Max(flat_468, (1d - sstep_27(J.Gn(q_470, N.r, ref S[310]), (J.Gn(q_470, N.r, ref S[311]) + 3d), Lib.Hypot((J.N(x_466) - J.Xn(q_470, ref S[312])), (J.N(z_467) - J.Zn(q_470, ref S[313])))))));
} } }
double ridge_469 = ((Lib.Sin(((J.N(x_466) * 0.16d) + (Lib.Sin((J.N(z_467) * 0.09d)) * 1.6d))) * 0.9d) + ((fbm_25(((J.N(x_466) * 0.05d) + 9d), ((J.N(z_467) * 0.05d) + 30d)) - 0.5d) * 2d));
return (Val)(((((ridge_469 + (0.6d * sstep_27(32d, 42d, Lib.Hypot(J.N(x_466), J.N(z_467))))) * (1d - flat_468)) - (0.3d * flat_468)) + (1.2d * g_26(J.N(x_466), J.N(z_467), 5d))));
}), J.A())).Add(J.O(L39, "bloom", SC_28, J.X(BLOOM_38, ref S[314]), J.Y(BLOOM_38, ref S[315]), J.Z(BLOOM_38, ref S[316]), 44d, 30d, 141d, 0.07d, 1d, "bloom", J.F2((_79, x_471, z_472) => { double flat_473 = 0d;
{ Arr t5 = J.It(BMESAS_39); for (int it5 = 0; it5 < t5.n; it5++) { Val m_474 = t5.a[it5];
{ _ = (flat_473 = Lib.Max(flat_473, (1d - sstep_27(7d, 11d, Lib.Hypot((J.N(x_471) - J.Xn(m_474, ref S[317])), (J.N(z_472) - J.Zn(m_474, ref S[318])))))));
} } }
return (Val)((((((fbm_25(((J.N(x_471) * 0.07d) + 3d), ((J.N(z_472) * 0.07d) + 41d)) - 0.5d) * 3.2d) + (1.4d * sstep_27(30d, 40d, Lib.Hypot(J.N(x_471), J.N(z_472))))) * (1d - flat_473)) + (1.6d * g_26(J.N(x_471), J.N(z_472), 5d))));
}), J.A(J.A(J.A(0d, 42d), J.A(0d, 6d)), J.A(J.A(0d, (-6d)), J.A(0d, (-18d))), J.A(J.A((-5d), 2d), J.A((-17d), 4d)), J.A(J.A(5d, 2d), J.A(17d, 4d))))).Add(J.O(L39, "moon", SC_28, J.X(MOON_40, ref S[319]), J.Y(MOON_40, ref S[320]), J.Z(MOON_40, ref S[321]), 26d, 26d, 151d, 0.05d, 0d, "moon", J.F2((_80, x_475, z_476) => (Val)((((((fbm_25(((J.N(x_475) * 0.09d) + 17d), ((J.N(z_476) * 0.09d) + 2d)) - 0.5d) * 1.6d) + (1.2d * g_26(J.N(x_475), J.N(z_476), 4d))) - (0.8d * g_26((J.N(x_475) - 10d), J.N(J.Add(z_476, (Val)(8d))), 3d))) - (0.8d * g_26(J.N(J.Add(x_475, (Val)(12d))), (J.N(z_476) - 6d), 2.6d))))), J.A(J.A(J.A(0d, 24d), J.A(0d, 5d))))).AddAll(J.M(MOON_ISLETS_41, N.map, ref S[322], J.F2((_81, m_477, k_478) => J.O(L41, J.Get(m_477, N.id, ref S[323]), (J.Xn(MOON_40, ref S[324]) + (J.Gn(m_477, N.dx, ref S[325]) * 98d)), ((J.Yn(MOON_40, ref S[326]) + 2d) + (J.N(k_478) * 1.5d)), (J.Zn(MOON_40, ref S[327]) + (J.Gn(m_477, N.dz, ref S[328]) * 98d)), 9d, 14d, J.Add((Val)(152d), k_478), 0.12d, 0d, "moon", J.F2((_82, x_479, z_480) => (Val)((0.6d * g_26(J.N(x_479), J.N(z_480), 4d)))), J.A())))).Add(J.O(L41, "ctower", (J.Xn(CLOCK_36, ref S[329]) + 118d), (J.Yn(CLOCK_36, ref S[330]) + 4d), (J.Zn(CLOCK_36, ref S[331]) + 12d), 11d, 16d, 84d, 0.08d, 0d, "clock", J.F2((_83, x_481, z_482) => (Val)((0.3d * g_26(J.N(x_481), J.N(z_482), 5d)))), J.A())).Add(J.O(L41, "clockisle", J.X(CLOCK_36, ref S[332]), J.Y(CLOCK_36, ref S[333]), (((J.Zn(CLOCK_36, ref S[334]) + (J.Zn(CPIVOT_72, ref S[335]) * SC_28)) - J.N(J.Get(CPIVOT_72, N.arm, ref S[336]))) - 7.6d), 8d, 12d, 82d, 0.1d, 0d, "clock", J.F2((_84, x_483, z_484) => (Val)((0.3d * g_26(J.N(x_483), J.N(z_484), 4d)))), J.A())).Add(J.O(L41, "stower", (J.Xn(STORM_45, ref S[337]) + 8d), J.Y(STORM_45, ref S[338]), (J.Zn(STORM_45, ref S[339]) + 98d), 13d, 16d, 89d, 0.08d, 0d, "storm", J.F2((_85, x_485, z_486) => (Val)((0.25d * g_26(J.N(x_485), J.N(z_486), 5d)))), J.A())).Add(J.O(L41, "dpyr", (J.Xn(DUNE_43, ref S[340]) - 98d), (J.Yn(DUNE_43, ref S[341]) + 2d), (J.Zn(DUNE_43, ref S[342]) + 12d), 14d, 16d, 87d, 0.06d, 0d, "dune", J.F2((_86, x_487, z_488) => (Val)((0.25d * g_26(J.N(x_487), J.N(z_488), 5d)))), J.A())).Add(J.O(L41, "bkeep", (J.Xn(BLOOM_38, ref S[343]) + 10d), (J.Yn(BLOOM_38, ref S[344]) + 2d), (J.Zn(BLOOM_38, ref S[345]) + 96d), 12d, 16d, 81d, 0.08d, 0d, "bloom", J.F2((_87, x_489, z_490) => (Val)((0.3d * g_26(J.N(x_489), J.N(z_490), 5d)))), J.A())).Add(J.O(L41, "tgrotto", (J.Xn(TIDE_67, ref S[346]) + 96d), (J.Yn(TIDE_67, ref S[347]) + 2d), (J.Zn(TIDE_67, ref S[348]) + 30d), 12d, 16d, 77d, 0.08d, 0d, "tide", J.F2((_88, x_491, z_492) => (Val)((0.3d * g_26(J.N(x_491), J.N(z_492), 5d)))), J.A())).Add(J.O(L41, "rvault", (J.Xn(RIME_35, ref S[349]) - 74d), J.Y(RIME_35, ref S[350]), (J.Zn(RIME_35, ref S[351]) - 74d), 12d, 16d, 72d, 0.08d, 0d, "rime", J.F2((_89, x_493, z_494) => (Val)((0.3d * g_26(J.N(x_493), J.N(z_494), 5d)))), J.A())).Add(J.O(L41, "cforge", (J.Xn(CINDER_30, ref S[352]) + 66d), (J.Yn(CINDER_30, ref S[353]) + 2d), (J.Zn(CINDER_30, ref S[354]) + 66d), 12d, 16d, 65d, 0.08d, 0d, "cinder", J.F2((_90, x_495, z_496) => (Val)((0.3d * g_26(J.N(x_495), J.N(z_496), 5d)))), J.A())).Add(J.O(L39, "cspout", SC_28, J.X(CSPOUT_31, ref S[355]), J.Y(CSPOUT_31, ref S[356]), J.Z(CSPOUT_31, ref S[357]), 38d, 30d, 62d, 0.1d, 0d, "cinder", J.F2((_91, x_497, z_498) => (Val)((((((fbm_25(((J.N(x_497) * 0.07d) + 21d), ((J.N(z_498) * 0.07d) + 2d)) - 0.5d) * 2.2d) + (1.6d * sstep_27(9d, 4d, Lib.Hypot(J.N(J.Add(x_497, (Val)(4d))), J.N(z_498))))) + (5d * g_26(J.N(J.Add(x_497, (Val)(30d))), (J.N(z_498) - 18d), 6d))) + (3d * g_26((J.N(x_497) - 4d), J.N(J.Add(z_498, (Val)(32d))), 7d))))), J.A(J.A(J.A(38d, 0d), J.A(26d, 2d), J.A(12d, 0d), J.A((-4d), 0d)), J.A(J.A(12d, 0d), J.A(8d, (-12d))), J.A(J.A((-4d), 0d), J.A((-14d), 8d)), J.A(J.A(12d, 0d), J.A(14d, 12d))))).Add(J.O(L47, "craft", SC_28, J.X(CRAFT_32, ref S[358]), J.Y(CRAFT_32, ref S[359]), J.Z(CRAFT_32, ref S[360]), 42d, 30d, 63d, 0.09d, 0d, "cinder", 22d, J.F2((_92, x_499, z_500) => { double d_501 = Lib.Hypot(J.N(x_499), J.N(z_500));
return (Val)(((((((fbm_25(((J.N(x_499) * 0.06d) + 31d), ((J.N(z_500) * 0.06d) + 7d)) - 0.5d) * 2d) * sstep_27(19d, 25d, d_501)) - (4.5d * sstep_27(24d, 20d, d_501))) + (3d * g_26((J.N(x_499) - 26d), J.N(J.Add(z_500, (Val)(24d))), 7d))) + (2.5d * g_26(J.N(J.Add(x_499, (Val)(4d))), (J.N(z_500) - 33d), 6d))));
}), J.A(J.A(J.A((-42d), 0d), J.A((-32d), 2d), J.A((-26d), 0d)), J.A(J.A((-26d), 0d), J.A((-20d), (-16d)), J.A((-6d), (-27d)), J.A(0d, (-30d))), J.A(J.A((-26d), 0d), J.A((-22d), 14d), J.A((-10d), 26d))))).Add(J.O(L39, "chollow", SC_28, J.X(CHOLLOW_33, ref S[361]), J.Y(CHOLLOW_33, ref S[362]), J.Z(CHOLLOW_33, ref S[363]), 38d, 30d, 64d, 0.1d, 0d, "cinder", J.F2((_93, x_502, z_503) => { double d_504 = Lib.Hypot(J.N(x_502), J.N(z_503));
return (Val)(((((fbm_25(((J.N(x_502) * 0.07d) + 41d), ((J.N(z_503) * 0.07d) + 9d)) - 0.5d) * 2.4d) + ((5d * sstep_27(20d, 32d, d_504)) * (0.6d + (0.4d * Lib.Sin((Lib.Atan2(J.N(z_503), J.N(x_502)) * 3d)))))) + (1.4d * sstep_27(7d, 3d, d_504))));
}), J.A(J.A(J.A(0d, 38d), J.A(2d, 26d), J.A(0d, 12d), J.A(0d, 4d)), J.A(J.A(0d, 12d), J.A((-16d), 6d), J.A((-22d), (-8d))), J.A(J.A(0d, 12d), J.A(16d, 4d), J.A(22d, (-10d))), J.A(J.A(0d, 4d), J.A(0d, (-22d)))))).Add(J.O(L37, "ledge", ((J.Xn(MIST_76, ref S[364]) + (14.6d * SC_28)) + 12.4d), (J.Yn(MIST_76, ref S[365]) + 12.6d), ((J.Zn(MIST_76, ref S[366]) - (24.6d * SC_28)) - 0.4d), 6.5d, 7d, 8d, 0.1d, 1d, J.F2((_94, x_505, z_506) => (Val)((0.5d * g_26(J.N(x_505), J.N(z_506), 3d)))), J.A()));
ROADS_117 = J.A();
{ Arr t6 = (kept226 ??= J.It(J.A(J.A("main", "mist", 1d), J.A("home", "gale", (-1d)), J.A("home", "dusk", 1d), J.A("mist", "hush", 1d), J.A("cinder", "cspout", 1d), J.A("cinder", "craft", (-1d)), J.A("cinder", "chollow", 1d)))); for (int it6 = 0; it6 < t6.n; it6++) { Val from_507 = J.At(t6.a[it6], 0d);
Val to_508 = J.At(t6.a[it6], 1d);
Val side_509 = J.At(t6.a[it6], 2d);
{ Val A_510 = J.M(ISLANDS_116, N.find, ref S[367], J.F1((_95, i_523) => (Val)(J.Eq(J.Get(i_523, N.id, ref S[368]), from_507))));
Val D_511 = J.M(ISLANDS_116, N.find, ref S[369], J.F1((_96, i_524) => (Val)(J.Eq(J.Get(i_524, N.id, ref S[370]), to_508))));
double dx_512 = (J.Gn(D_511, N.cx, ref S[371]) - J.Gn(A_510, N.cx, ref S[372]));
double dz_513 = (J.Gn(D_511, N.cz, ref S[373]) - J.Gn(A_510, N.cz, ref S[374]));
double L0_514 = Lib.Hypot(dx_512, dz_513);
double ux_515 = (dx_512 / L0_514);
double uz_516 = (dz_513 / L0_514);
double vx_517 = ((-uz_516) * J.N(side_509));
double vz_518 = (ux_515 * J.N(side_509));
double a_519 = ((J.N(J.Get(A_510, N.R, ref S[375])) * J.N((J.T(out Val t7, J.Get(A_510, N.S, ref S[376])) ? t7 : (Val)(1d)))) + 2d);
double L_520 = (((L0_514 - (J.N(J.Get(D_511, N.R, ref S[377])) * J.N((J.T(out Val t8, J.Get(D_511, N.S, ref S[378])) ? t8 : (Val)(1d))))) - 2d) - a_519);
double n_521 = Lib.Max(2d, (Math.Ceiling(((L_520 - 44d) / 38d)) + 1d));
Val road_522 = J.O(L48, from_507, to_508, J.A());
{ double k_525 = 0d;
for (; (k_525 < n_521); k_525++) { { double t_526 = ((a_519 + 22d) + (((L_520 - 44d) * k_525) / (n_521 - 1d)));
double off_527 = (12d + ((k_525 % 2d) * 7d));
double y_528 = (((J.Gn(A_510, N.cy, ref S[379]) - 7d) + (((J.Gn(D_511, N.cy, ref S[380]) - J.Gn(A_510, N.cy, ref S[381])) * k_525) / (n_521 - 1d))) + (((k_525 > 0d) && (k_525 < (n_521 - 1d))) ? 2d : 0d));
Val isl_529 = (Val)J.O0().Put(N.id, string.Concat("road-", J.S(to_508), "-", J.S(k_525))).Put(N.cx, ((J.Gn(A_510, N.cx, ref S[382]) + (ux_515 * t_526)) + (vx_517 * off_527))).Put(N.cy, y_528).Put(N.cz, ((J.Gn(A_510, N.cz, ref S[383]) + (uz_516 * t_526)) + (vz_518 * off_527))).Put(N.R, 5.2d).Put(N.depth, 6d).Put(N.seed, ((40d + (J.Len(ROADS_117) * 10d)) + k_525)).Put(N.wob, 0.12d).Put(N.grass, 1d).Put(N.h, J.F2((_97, x_530, z_531) => (Val)((0.35d * g_26(J.N(x_530), J.N(z_531), 3d))))).Put(N.paths, J.A()).Put(N.road, to_508).Spread((J.Eq(from_507, (Val)("cinder")) ? J.O(L49, 0d, "cinder") : (Val)J.O0()));
_ = J.M(ISLANDS_116, N.push, ref S[384], isl_529);
_ = J.M(J.Get(road_522, N.islets, ref S[385]), N.push, ref S[386], isl_529);
} } }
_ = J.M(ROADS_117, N.push, ref S[387], road_522);
} } }
byId_118 = Lib.Object_fromEntries(J.M(ISLANDS_116, N.map, ref S[388], J.F1((_98, i_532) => J.A(J.Get(i_532, N.id, ref S[389]), i_532))));
REGION_119 = J.O(L50, "gliss", "gliss", "gliss", "mum", "mum", "mum", "span", "span", "span", "span", "span", "sway", "sway", "sway", "sway", "sway", "slip", "slip", "slip", "slip", "slip", "lode", "lode", "lode", "trun", "trun", "trun", "trun", "wool", "wool", "wool", "weir", "weir", "weir", "weir", "tind", "tind", "tind", "tind", "year", "year", "year", "ring", "ring", "ring", "roll", "roll", "roll", "tee", "tee", "tee", "bub", "bub", "bub", "cap", "cap", "cap", "echo", "prism", "prism", "prism", "storm", "dune", "bloom", "tide", "rime", "cinder", "clock", "storm", "storm", "spire", "dune", "moon", "moon", "moon", "moon", "bloom", "sun", "home", "tide", "clock", "clock", "rime", "cinder", "cspout", "craft", "chollow", "home", "main", "main", "main", "main", "main", "mist", "mist", "hush", "hush", "hush", "hush", "hush", "arena", "gale", "gale", "gale", "gale", "dusk");
{ Arr t9 = J.It(ROADS_117); for (int it9 = 0; it9 < t9.n; it9++) { Val r_533 = t9.a[it9];
{ { Arr t10 = J.It(J.Get(r_533, N.islets, ref S[390])); for (int it10 = 0; it10 < t10.n; it10++) { Val i_534 = t10.a[it10];
{ _ = J.SetK(REGION_119, J.Get(i_534, N.id, ref S[391]), ("road-" + J.S(J.Get(r_533, N.to, ref S[392]))));
} } }
} } }
LEVELS_121 = (Val)J.A0().Add("home").Add("main").Add("mist").Add("gale").Add("dusk").Add("hush").Add("cinder").Add("cspout").Add("craft").Add("chollow").Add("rime").Add("clock").Add("tide").Add("bloom").Add("moon").Add("dune").Add("storm").Add("prism").Add("echo").Add("cap").Add("bub").Add("tee").Add("roll").Add("ring").Add("year").Add("tind").Add("weir").Add("wool").Add("trun").Add("lode").Add("slip").Add("sway").Add("span").Add("mum").Add("gliss").Add("spire").Add("sun").AddAll(J.M(ROADS_117, N.map, ref S[393], J.F1((_99, r_537) => (Val)(("road-" + J.S(J.Get(r_537, N.to, ref S[394])))))));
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
public static Val rng_19(double seed_166) { return Lib.Quick_dice(seed_166);
}
public static Val hash2_23(double x_167, double z_168) { double k_169 = (double)(J.I((double)((uint)J.I((double)(J.I(Lib.Imul(x_167, 73856093d)) ^ J.I(Lib.Imul(z_168, 19349663d)))) >> (J.I(7d) & 31))) & J.I(16383d));
if ((J.Eq(J.At(HX_20, k_169), (Val)(x_167)) && J.Eq(J.At(HZ_21, k_169), (Val)(z_168)))) { return J.At(HV_22, k_169);
}
double s_170 = (Lib.Sin(((x_167 * 127.1d) + (z_168 * 311.7d))) * 43758.5453d);
_ = J.SetK(HX_20, k_169, x_167);
_ = J.SetK(HZ_21, k_169, z_168);
return J.SetK(HV_22, k_169, (s_170 - Math.Floor(s_170)));
}
public static Val vnoise_24(double x_171, double z_172) { double xi_173 = Math.Floor(x_171);
double zi_174 = Math.Floor(z_172);
double fx_175 = (x_171 - xi_173);
double fz_176 = (z_172 - zi_174);
_ = (fx_175 = ((fx_175 * fx_175) * (3d - (2d * fx_175))));
_ = (fz_176 = ((fz_176 * fz_176) * (3d - (2d * fz_176))));
Val a_177 = hash2_23(xi_173, zi_174);
Val b_178 = hash2_23((xi_173 + 1d), zi_174);
Val c_179 = hash2_23(xi_173, (zi_174 + 1d));
Val d_180 = hash2_23((xi_173 + 1d), (zi_174 + 1d));
return J.Add(J.Add(J.Add(a_177, (Val)(((J.N(b_178) - J.N(a_177)) * fx_175))), (Val)(((J.N(c_179) - J.N(a_177)) * fz_176))), (Val)(((J.N(J.Add((Val)(((J.N(a_177) - J.N(b_178)) - J.N(c_179))), d_180)) * fx_175) * fz_176)));
}
public static double fbm_25(double x_181, double z_182) { return J.N(Lib.Quick_fbm(x_181, z_182));
}
public static double g_26(double dx_183, double dz_184, double s_185) => Math.Exp(((-((dx_183 * dx_183) + (dz_184 * dz_184))) / ((2d * s_185) * s_185)));
public static double sstep_27(double a_186, double b_187, double x_188) { double t_189 = Lib.Min(1d, Lib.Max(0d, ((x_188 - a_186) / (b_187 - a_186))));
return ((t_189 * t_189) * (3d - (2d * t_189)));
}
public static double tseg_37(double x_190, double z_191, Val p_192, Val q_193) { double dx_194 = (J.N(J.At(q_193, 0d)) - J.N(J.At(p_192, 0d)));
double dz_195 = (J.N(J.At(q_193, 1d)) - J.N(J.At(p_192, 1d)));
double t_196 = Lib.Max(0d, Lib.Min(1d, ((((x_190 - J.N(J.At(p_192, 0d))) * dx_194) + ((z_191 - J.N(J.At(p_192, 1d))) * dz_195)) / ((dx_194 * dx_194) + (dz_195 * dz_195)))));
return Lib.Hypot(((x_190 - J.N(J.At(p_192, 0d))) - (dx_194 * t_196)), ((z_191 - J.N(J.At(p_192, 1d))) - (dz_195 * t_196)));
}
public static Val yearH_88(double x_199, double z_200) { double d_201 = Lib.Hypot(x_199, z_200);
double dz_202 = Math.Abs((z_200 - J.Zn(YR_87, ref S[395])));
double dp_203 = Lib.Hypot((x_199 - J.Xn(J.Get(YR_87, N.pond, ref S[396]), ref S[397])), (z_200 - J.Zn(J.Get(YR_87, N.pond, ref S[398]), ref S[399])));
Val y_204 = J.Add(J.Get(YR_87, N.@base, ref S[400]), (Val)(((((((fbm_25(((x_199 * 0.06d) + 3d), ((z_200 * 0.06d) + 9d)) - 0.5d) * 1.6d) * sstep_27(6d, 14d, d_201)) * (1d - sstep_27(30d, 40d, d_201))) * sstep_27(J.N(J.Add(J.Get(YR_87, N.edge, ref S[401]), (Val)(1d))), J.N(J.Add(J.Get(YR_87, N.edge, ref S[402]), (Val)(6d))), dz_202)) * sstep_27((J.Gn(J.Get(YR_87, N.pond, ref S[403]), N.r, ref S[404]) + 2d), (J.Gn(J.Get(YR_87, N.pond, ref S[405]), N.r, ref S[406]) + 6d), dp_203))));
_ = (y_204 = J.Add(y_204, (Val)((J.N(J.Get(J.Get(YR_87, N.mesa, ref S[407]), N.h, ref S[408])) * (1d - sstep_27(J.Gn(J.Get(YR_87, N.mesa, ref S[409]), N.r, ref S[410]), (J.Gn(J.Get(YR_87, N.mesa, ref S[411]), N.r, ref S[412]) + 1.2d), Lib.Hypot((x_199 - J.Xn(J.Get(YR_87, N.mesa, ref S[413]), ref S[414])), (z_200 - J.Zn(J.Get(YR_87, N.mesa, ref S[415]), ref S[416])))))))));
_ = (y_204 = J.Add(y_204, (Val)((J.N(J.Get(J.Get(YR_87, N.wall, ref S[417]), N.h, ref S[418])) * (1d - sstep_27(J.Gn(J.Get(YR_87, N.wall, ref S[419]), N.r, ref S[420]), (J.Gn(J.Get(YR_87, N.wall, ref S[421]), N.r, ref S[422]) + 1.2d), Lib.Hypot((x_199 - J.Xn(J.Get(YR_87, N.wall, ref S[423]), ref S[424])), (z_200 - J.Zn(J.Get(YR_87, N.wall, ref S[425]), ref S[426])))))))));
double pk_205 = (1d - sstep_27(J.Gn(J.Get(YR_87, N.pond, ref S[427]), N.r, ref S[428]), (J.Gn(J.Get(YR_87, N.pond, ref S[429]), N.r, ref S[430]) + 2d), dp_203));
if ((pk_205 > 0d)) { _ = (y_204 = (J.N(y_204) - (J.Gn(J.Get(YR_87, N.pond, ref S[431]), N.deep, ref S[432]) * pk_205)));
if (J.T(J.Get(YR_87, N.pondIce, ref S[433]))) { _ = (y_204 = (Val)(Lib.Max(J.N(y_204), J.Gn(YR_87, N.iceY, ref S[434]))));
}
}
if ((x_199 < (J.Gn(YR_87, N.x1, ref S[436]) + 1.5d))) { double k_206 = ((1d - sstep_27(J.Gn(YR_87, N.half, ref S[437]), J.N(J.Get(YR_87, N.edge, ref S[438])), dz_202)) * (1d - sstep_27(J.Gn(YR_87, N.x1, ref S[439]), (J.Gn(YR_87, N.x1, ref S[440]) + 1.5d), x_199)));
if ((k_206 > 0d)) { _ = (y_204 = (J.N(y_204) - (J.Gn(YR_87, N.deep, ref S[441]) * k_206)));
if ((J.T(J.At(J.Get(YR_87, N.ice, ref S[442]), Lib.Max(0d, Math.Floor(((x_199 - J.Gn(YR_87, N.x0, ref S[443])) / 10d))))) && (dz_202 < J.N(J.Add(J.Get(YR_87, N.edge, ref S[445]), (Val)(0.2d)))))) { _ = (y_204 = (Val)(Lib.Max(J.N(y_204), J.Gn(YR_87, N.iceY, ref S[446]))));
}
}
}
return y_204;
}
public static bool yearWet_89(double x_207, double z_208) { return (((x_207 < (J.Gn(YR_87, N.x1, ref S[448]) + 1d)) && (Math.Abs((z_208 - J.Zn(YR_87, ref S[451]))) < J.N(J.Add(J.Get(YR_87, N.edge, ref S[452]), (Val)(0.4d))))) || (Lib.Hypot((x_207 - J.Xn(J.Get(YR_87, N.pond, ref S[459]), ref S[460])), (z_208 - J.Zn(J.Get(YR_87, N.pond, ref S[461]), ref S[462]))) < (J.Gn(J.Get(YR_87, N.pond, ref S[463]), N.r, ref S[464]) + 1.6d)));
}
public static Val woolH_93(double x_209, double z_210) { Val M_211 = J.Get(WO_92, N.mesa, ref S[465]);
Val C_212 = J.Get(WO_92, N.crag, ref S[466]);
double dm_213 = Lib.Hypot((x_209 - J.Xn(M_211, ref S[467])), (z_210 - J.Zn(M_211, ref S[468])));
double dc_214 = Lib.Hypot((x_209 - J.Xn(C_212, ref S[469])), (z_210 - J.Zn(C_212, ref S[470])));
Val y_215 = J.Add(J.Get(WO_92, N.@base, ref S[471]), (Val)((((((((fbm_25(((x_209 * 0.05d) + 11d), ((z_210 * 0.05d) + 4d)) - 0.5d) * 3.2d) * sstep_27(4d, 10d, Lib.Hypot((x_209 - J.Xn(J.Get(WO_92, N.heart, ref S[472]), ref S[473])), (z_210 - J.Zn(J.Get(WO_92, N.heart, ref S[474]), ref S[475]))))) * (1d - sstep_27(34d, 42d, Lib.Hypot(x_209, z_210)))) * sstep_27(J.N(J.Add(J.Get(M_211, N.tr, ref S[476]), (Val)(0.5d))), J.N(J.Add(J.Get(M_211, N.tr, ref S[477]), (Val)(4d))), dm_213)) * sstep_27((J.Gn(C_212, N.r, ref S[478]) + 1d), (J.Gn(C_212, N.r, ref S[479]) + 4d), dc_214)) * sstep_27(2d, 5d, Lib.Hypot((x_209 - J.Xn(J.Get(WO_92, N.rampA, ref S[480]), ref S[481])), (z_210 - J.Zn(J.Get(WO_92, N.rampA, ref S[482]), ref S[483])))))));
_ = (y_215 = (Val)(Lib.Max(Lib.Max(Lib.Max(J.N(y_215), (J.Gn(M_211, N.th, ref S[484]) * (1d - sstep_27(J.N(J.Get(M_211, N.tr, ref S[485])), J.N(J.Add(J.Get(M_211, N.tr, ref S[486]), (Val)(0.6d))), dm_213)))), (J.N(J.Get(M_211, N.h, ref S[487])) * (1d - sstep_27(J.Gn(M_211, N.r, ref S[488]), (J.Gn(M_211, N.r, ref S[489]) + 0.3d), dm_213)))), (J.N(J.Get(C_212, N.h, ref S[490])) * (1d - sstep_27(J.Gn(C_212, N.r, ref S[491]), (J.Gn(C_212, N.r, ref S[492]) + 0.6d), dc_214))))));
{ Val A_216 = J.Get(WO_92, N.rampA, ref S[493]);
Val B_217 = J.Get(WO_92, N.rampB, ref S[494]);
double dx_218 = (J.Xn(B_217, ref S[495]) - J.Xn(A_216, ref S[496]));
double dz_219 = (J.Zn(B_217, ref S[497]) - J.Zn(A_216, ref S[498]));
double L2_220 = ((dx_218 * dx_218) + (dz_219 * dz_219));
double t_221 = ((((x_209 - J.Xn(A_216, ref S[499])) * dx_218) + ((z_210 - J.Zn(A_216, ref S[500])) * dz_219)) / L2_220);
if (((t_221 > (-0.05d)) && (t_221 < 1.1d))) { double tc_222 = Lib.Max(0d, Lib.Min(1d, t_221));
double lat_223 = Lib.Hypot(((x_209 - J.Xn(A_216, ref S[501])) - (dx_218 * tc_222)), ((z_210 - J.Zn(A_216, ref S[502])) - (dz_219 * tc_222)));
double w_224 = (1d - sstep_27(1.5d, 2.1d, lat_223));
_ = (y_215 = (Val)(Lib.Max(J.N(y_215), J.N(J.Add(y_215, (Val)(((J.N(J.Add(J.Get(WO_92, N.@base, ref S[503]), (Val)(((J.Gn(M_211, N.th, ref S[504]) - J.N(J.Get(WO_92, N.@base, ref S[505]))) * tc_222)))) - J.N(y_215)) * w_224)))))));
}
}
return y_215;
}
public static double lodeH_96(double x_225, double z_226) { Val C_227 = J.Get(LD_95, N.court, ref S[506]);
Val K_228 = J.Get(LD_95, N.crag, ref S[507]);
Val A_229 = J.Get(LD_95, N.arch, ref S[508]);
Val Gd_230 = J.Get(LD_95, N.guard, ref S[509]);
double dc_231 = Lib.Max(Math.Abs((x_225 - J.Xn(C_227, ref S[510]))), Math.Abs((z_226 - J.Zn(C_227, ref S[511]))));
double dg_232 = Lib.Hypot((x_225 - J.Xn(Gd_230, ref S[512])), (z_226 - J.Zn(Gd_230, ref S[513])));
double dk_233 = Lib.Hypot((x_225 - J.Xn(K_228, ref S[514])), (z_226 - J.Zn(K_228, ref S[515])));
Val y_234 = J.Add(J.Get(LD_95, N.@base, ref S[516]), (Val)((((fbm_25(((x_225 * 0.05d) + 11d), ((z_226 * 0.05d) + 41d)) - 0.5d) * 1.4d) * (1d - sstep_27(34d, 42d, Lib.Hypot(x_225, z_226))))));
{ Arr t11 = (kept227 ??= J.It(J.A(J.A((-4d), (-6d), 4d, 1.8d), J.A(6d, (-24d), 3.5d, 1.6d), J.A(34d, 20d, 3d, 1.4d), J.A((-10d), 34d, 3d, 1.2d)))); for (int it11 = 0; it11 < t11.n; it11++) { Val kx_235 = J.At(t11.a[it11], 0d);
Val kz_236 = J.At(t11.a[it11], 1d);
Val kr_237 = J.At(t11.a[it11], 2d);
Val kh_238 = J.At(t11.a[it11], 3d);
{ _ = (y_234 = J.Add(y_234, (Val)((J.N(kh_238) * (1d - sstep_27((J.N(kr_237) * 0.4d), J.N(kr_237), Lib.Hypot((x_225 - J.N(kx_235)), (z_226 - J.N(kz_236)))))))));
} } }
_ = (y_234 = J.Add(y_234, (Val)(((J.N(J.Get(LD_95, N.@base, ref S[517])) - J.N(y_234)) * (1d - sstep_27((J.Gn(C_227, N.half, ref S[518]) + 1d), (J.Gn(C_227, N.half, ref S[519]) + 4d), dc_231))))));
_ = (y_234 = J.Add(y_234, (Val)((((J.N(J.Get(LD_95, N.@base, ref S[520])) - J.N(y_234)) * (1d - sstep_27(8d, 11d, dg_232))) * 0.85d))));
_ = (y_234 = J.Add(y_234, (Val)(((J.N(J.Get(LD_95, N.@base, ref S[521])) - J.N(y_234)) * (1d - sstep_27(5d, 8d, Lib.Hypot((x_225 - J.Xn(A_229, ref S[522])), (z_226 - J.Zn(A_229, ref S[523])))))))));
_ = (y_234 = J.Add(y_234, (Val)(((J.N(J.Get(LD_95, N.@base, ref S[524])) - J.N(y_234)) * (1d - sstep_27((J.Gn(K_228, N.r, ref S[525]) + 1d), (J.Gn(K_228, N.r, ref S[526]) + 5d), dk_233))))));
return Lib.Max(J.N(y_234), J.N(J.Add(J.Get(LD_95, N.@base, ref S[527]), (Val)((J.N(J.Get(K_228, N.h, ref S[528])) * (1d - sstep_27(J.Gn(K_228, N.r, ref S[529]), (J.Gn(K_228, N.r, ref S[530]) + 0.25d), dk_233)))))));
}
public static double slipH_98(double x_239, double z_240) { Val M_241 = J.Get(SD_97, N.mesa, ref S[531]);
double dm_242 = Lib.Hypot((x_239 - J.Xn(M_241, ref S[532])), (z_240 - J.Zn(M_241, ref S[533])));
Val y_243 = J.Add(J.Get(SD_97, N.@base, ref S[534]), (Val)((((fbm_25(((x_239 * 0.06d) + 31d), ((z_240 * 0.06d) + 7d)) - 0.5d) * 1.6d) * (1d - sstep_27(34d, 42d, Lib.Hypot(x_239, z_240))))));
{ Arr t12 = (kept228 ??= J.It(J.A(J.A((-14d), (-6d), 3.4d), J.A(4d, 6d, 2.6d), J.A((-26d), 14d, 3d), J.A(18d, 30d, 2.4d), J.A((-6d), (-22d), 2.8d)))); for (int it12 = 0; it12 < t12.n; it12++) { Val kx_245 = J.At(t12.a[it12], 0d);
Val kz_246 = J.At(t12.a[it12], 1d);
Val kr_247 = J.At(t12.a[it12], 2d);
{ _ = (y_243 = (J.N(y_243) - (0.9d * (1d - sstep_27((J.N(kr_247) * 0.5d), J.N(kr_247), Lib.Hypot((x_239 - J.N(kx_245)), (z_240 - J.N(kz_246))))))));
} } }
{ Arr t13 = J.It(J.Get(SD_97, N.flat, ref S[535])); for (int it13 = 0; it13 < t13.n; it13++) { Val fx_248 = J.At(t13.a[it13], 0d);
Val fz_249 = J.At(t13.a[it13], 1d);
Val fr_250 = J.At(t13.a[it13], 2d);
{ _ = (y_243 = J.Add(y_243, (Val)(((J.N(J.Get(SD_97, N.@base, ref S[536])) - J.N(y_243)) * (1d - sstep_27((J.N(fr_250) * 0.7d), J.N(fr_250), Lib.Hypot((x_239 - J.N(fx_248)), (z_240 - J.N(fz_249)))))))));
} } }
Val Gd_244 = J.Get(SD_97, N.guard, ref S[537]);
_ = (y_243 = J.Add(y_243, (Val)((((J.N(J.Get(SD_97, N.@base, ref S[538])) - J.N(y_243)) * (1d - sstep_27(9d, 12d, Lib.Hypot((x_239 - J.Xn(Gd_244, ref S[539])), (z_240 - J.Zn(Gd_244, ref S[540])))))) * 0.9d))));
return Lib.Max(J.N(y_243), J.N(J.Add(J.Get(SD_97, N.@base, ref S[541]), (Val)((J.N(J.Get(M_241, N.h, ref S[542])) * (1d - sstep_27(J.Gn(M_241, N.r, ref S[543]), (J.Gn(M_241, N.r, ref S[544]) + 0.25d), dm_242)))))));
}
public static bool mumBare_101(double lx_251, double lz_252) { double x_253 = default(double);
double z_254 = default(double);
x_253 = (lx_251 * SC_28);
z_254 = (lz_252 * SC_28);
if (J.T(J.M(MUM_BARE_100, N.some, ref S[545], J.F1((_113, p113_0) => { Val x0_255 = J.At(p113_0, 0d);
Val x1_256 = J.At(p113_0, 1d);
Val z0_257 = J.At(p113_0, 2d);
Val z1_258 = J.At(p113_0, 3d);
return (Val)(((((x_253 > (J.N(x0_255) - 0.6d)) && (x_253 < J.N(J.Add(x1_256, (Val)(0.6d))))) && (z_254 > (J.N(z0_257) - 0.6d))) && (z_254 < J.N(J.Add(z1_258, (Val)(0.6d)))))); })))) { return true;
}
return ((Lib.Hypot((x_253 - 48d), (z_254 + 9.6d)) < 10.6d) || (Lib.Hypot((x_253 + 35.2d), (z_254 + 24d)) < 15d));
}
public static double mumH_102(double x_259, double z_260) { Val T_261 = J.Get(MF_99, N.tor, ref S[546]);
Val y_262 = J.Add(J.Get(MF_99, N.@base, ref S[547]), (Val)((((fbm_25(((x_259 * 0.05d) + 71d), ((z_260 * 0.05d) + 29d)) - 0.5d) * 2d) * (1d - sstep_27(34d, 42d, Lib.Hypot(x_259, z_260))))));
{ Arr t15 = J.It(J.Get(MF_99, N.flat, ref S[548])); for (int it15 = 0; it15 < t15.n; it15++) { Val fx_263 = J.At(t15.a[it15], 0d);
Val fz_264 = J.At(t15.a[it15], 1d);
Val fr_265 = J.At(t15.a[it15], 2d);
{ _ = (y_262 = J.Add(y_262, (Val)(((J.N(J.Get(MF_99, N.@base, ref S[549])) - J.N(y_262)) * (1d - sstep_27((J.N(fr_265) * 0.7d), J.N(fr_265), Lib.Hypot((x_259 - J.N(fx_263)), (z_260 - J.N(fz_264)))))))));
} } }
return Lib.Max(J.N(y_262), J.N(J.Add(J.Get(MF_99, N.@base, ref S[550]), (Val)((J.N(J.Get(T_261, N.h, ref S[551])) * (1d - sstep_27(J.Gn(T_261, N.r, ref S[552]), (J.Gn(T_261, N.r, ref S[553]) + 0.25d), Lib.Hypot((x_259 - J.Xn(T_261, ref S[554])), (z_260 - J.Zn(T_261, ref S[555]))))))))));
}
public static Val glissRect_105(Val R_268) { Val had_269 = J.GetK(glissRects_104, R_268);
if (J.T(had_269)) { return had_269;
}
Val r_270 = J.GetK(J.Get(GL_103, N.rinks, ref S[556]), R_268);
double w_271 = (J.Len(J.At(J.Get(r_270, N.rows, ref S[557]), 0d)) * J.Gn(GL_103, N.CS, ref S[558]));
double h_272 = (J.Len(J.Get(r_270, N.rows, ref S[559])) * J.Gn(GL_103, N.CS, ref S[560]));
return J.SetK(glissRects_104, R_268, J.O(L31, J.Get(r_270, N.x0, ref S[561]), (J.Gn(r_270, N.x0, ref S[562]) + w_271), J.Get(r_270, N.z0, ref S[563]), (J.Gn(r_270, N.z0, ref S[564]) + h_272)));
}
public static double glissMere_106(double x_273, double z_274) { Val M_275 = J.Get(GL_103, N.mere, ref S[565]);
double d_276 = ((Lib.Hypot((x_273 / J.Gn(M_275, N.ax, ref S[566])), ((z_274 - J.Zn(M_275, ref S[567])) / J.Gn(M_275, N.az, ref S[568]))) - 1d) * Lib.Min(J.Gn(M_275, N.ax, ref S[569]), J.Gn(M_275, N.az, ref S[570])));
{ Arr t16 = (kept229 ??= J.It(J.A("east", "north", "lead", "arena"))); for (int it16 = 0; it16 < t16.n; it16++) { Val k_277 = t16.a[it16];
{ Val R_278 = glissRect_105(k_277);
_ = (d_276 = Lib.Min(d_276, Lib.Max(Lib.Max(Lib.Max(((J.Gn(R_278, N.x0, ref S[571]) - 1.5d) - x_273), ((x_273 - J.Gn(R_278, N.x1, ref S[572])) - 1.5d)), ((J.Gn(R_278, N.z0, ref S[573]) - 1.5d) - z_274)), ((z_274 - J.Gn(R_278, N.z1, ref S[574])) - 1.5d))));
} } }
return d_276;
}
public static bool glissOnIce_107(double x_279, double z_280) { return (glissMere_106((x_279 - J.Xn(GLISS_54, ref S[577])), (z_280 - J.Zn(GLISS_54, ref S[578]))) < 0.5d);
}
public static Val glissH_108(double lx_281, double lz_282) { double x_283 = (lx_281 * SC_28);
double z_284 = (lz_282 * SC_28);
double r_285 = Lib.Hypot(x_283, z_284);
Val y_286 = J.Add(J.Get(GL_103, N.@base, ref S[579]), (Val)(((((fbm_25(((lx_281 * 0.06d) + 13d), ((lz_282 * 0.06d) + 41d)) - 0.5d) * 2.6d) * sstep_27(6d, 12d, Lib.Hypot((x_283 - J.Xn(J.Get(GL_103, N.heart, ref S[580]), ref S[581])), (z_284 - J.Zn(J.Get(GL_103, N.heart, ref S[582]), ref S[583]))))) * (1d - sstep_27(64d, 76d, r_285)))));
_ = (y_286 = J.Add(y_286, (Val)((((3.2d * g_26((x_283 + 30d), (z_284 + 66d), 7d)) + (2.6d * g_26((x_283 - 58d), (z_284 + 40d), 6d))) + (2.2d * g_26((x_283 - 64d), (z_284 - 30d), 5d))))));
_ = (y_286 = J.Add(J.Get(GL_103, N.ice, ref S[584]), (Val)(((J.N(y_286) - J.N(J.Get(GL_103, N.ice, ref S[585]))) * sstep_27(0d, 5d, glissMere_106(x_283, z_284))))));
Val H_287 = glissRect_105((Val)("ivo"));
Val D_288 = J.Get(GL_103, N.dock, ref S[586]);
{ Arr t17 = J.It(J.A(J.A(H_287, J.Get(GL_103, N.@base, ref S[587])), J.A(D_288, J.Get(GL_103, N.deck, ref S[588])))); for (int it17 = 0; it17 < t17.n; it17++) { Val Q_289 = J.At(t17.a[it17], 0d);
Val lv_290 = J.At(t17.a[it17], 1d);
{ double d_291 = Lib.Max(Lib.Max(Lib.Max((J.Gn(Q_289, N.x0, ref S[589]) - x_283), (x_283 - J.Gn(Q_289, N.x1, ref S[590]))), (J.Gn(Q_289, N.z0, ref S[591]) - z_284)), (z_284 - J.Gn(Q_289, N.z1, ref S[592])));
_ = (y_286 = J.Add(lv_290, (Val)(((J.N(y_286) - J.N(lv_290)) * sstep_27(1d, 4d, d_291)))));
} } }
return y_286;
}
public static double spanH_110(double x_292, double z_293) { Val M_294 = J.Get(SP_109, N.mesa, ref S[593]);
Val Cg_295 = J.Get(SP_109, N.crag, ref S[594]);
Val Hl_296 = J.Get(SP_109, N.hill, ref S[595]);
Val y_297 = J.Add(J.Get(SP_109, N.@base, ref S[596]), (Val)((((fbm_25(((x_292 * 0.05d) + 51d), ((z_293 * 0.05d) + 17d)) - 0.5d) * 2.2d) * (1d - sstep_27(34d, 42d, Lib.Hypot(x_292, z_293))))));
{ Arr t18 = J.It(J.Get(SP_109, N.flat, ref S[597])); for (int it18 = 0; it18 < t18.n; it18++) { Val fx_299 = J.At(t18.a[it18], 0d);
Val fz_300 = J.At(t18.a[it18], 1d);
Val fr_301 = J.At(t18.a[it18], 2d);
{ _ = (y_297 = J.Add(y_297, (Val)(((J.N(J.Get(SP_109, N.@base, ref S[598])) - J.N(y_297)) * (1d - sstep_27((J.N(fr_301) * 0.7d), J.N(fr_301), Lib.Hypot((x_292 - J.N(fx_299)), (z_293 - J.N(fz_300)))))))));
} } }
double dh_298 = Lib.Hypot((x_292 - J.Xn(Hl_296, ref S[599])), (z_293 - J.Zn(Hl_296, ref S[600])));
if ((dh_298 < J.Gn(Hl_296, N.r, ref S[602]))) { _ = (y_297 = (Val)(Lib.Max(J.N(y_297), J.N(J.Add(J.Get(SP_109, N.@base, ref S[603]), (Val)((J.N(J.Get(Hl_296, N.h, ref S[604])) * (0.5d + (0.5d * Lib.Cos(((Math.PI * dh_298) / J.Gn(Hl_296, N.r, ref S[605]))))))))))));
}
_ = (y_297 = (Val)(Lib.Max(J.N(y_297), J.N(J.Add(J.Get(SP_109, N.@base, ref S[606]), (Val)((J.N(J.Get(M_294, N.h, ref S[607])) * (1d - sstep_27(J.Gn(M_294, N.r, ref S[608]), (J.Gn(M_294, N.r, ref S[609]) + 0.25d), Lib.Hypot((x_292 - J.Xn(M_294, ref S[610])), (z_293 - J.Zn(M_294, ref S[611]))))))))))));
return Lib.Max(J.N(y_297), J.N(J.Add(J.Get(SP_109, N.@base, ref S[612]), (Val)((J.N(J.Get(Cg_295, N.h, ref S[613])) * (1d - sstep_27(J.Gn(Cg_295, N.r, ref S[614]), (J.Gn(Cg_295, N.r, ref S[615]) + 0.25d), Lib.Hypot((x_292 - J.Xn(Cg_295, ref S[616])), (z_293 - J.Zn(Cg_295, ref S[617]))))))))));
}
public static Val swayH_112(double x_302, double z_303) { Val y_304 = J.Add(J.Get(SW_111, N.@base, ref S[618]), (Val)((((fbm_25(((x_302 * 0.05d) + 11d), ((z_303 * 0.05d) + 3d)) - 0.5d) * 2d) * (1d - sstep_27(34d, 42d, Lib.Hypot(x_302, z_303))))));
{ Arr t19 = (kept230 ??= J.It(J.A(J.A((-6d), 8d, 0.6d), J.A(12d, 14d, 2.1d), J.A((-28d), (-4d), 1.2d), J.A(8d, (-26d), 2.6d), J.A(30d, 24d, 0.3d)))); for (int it19 = 0; it19 < t19.n; it19++) { Val rx_305 = J.At(t19.a[it19], 0d);
Val rz_306 = J.At(t19.a[it19], 1d);
Val ra_307 = J.At(t19.a[it19], 2d);
{ double dx_308 = (x_302 - J.N(rx_305));
double dz_309 = (z_303 - J.N(rz_306));
double along_310 = ((dx_308 * Lib.Cos(J.N(ra_307))) + (dz_309 * Lib.Sin(J.N(ra_307))));
double across_311 = (((-dx_308) * Lib.Sin(J.N(ra_307))) + (dz_309 * Lib.Cos(J.N(ra_307))));
_ = (y_304 = J.Add(y_304, (Val)(((0.7d * (1d - sstep_27(0.4d, 1.4d, Math.Abs(across_311)))) * (1d - sstep_27(4d, 9d, Math.Abs(along_310)))))));
} } }
{ Arr t20 = J.It(J.Get(SW_111, N.flat, ref S[619])); for (int it20 = 0; it20 < t20.n; it20++) { Val fx_312 = J.At(t20.a[it20], 0d);
Val fz_313 = J.At(t20.a[it20], 1d);
Val fr_314 = J.At(t20.a[it20], 2d);
{ _ = (y_304 = J.Add(y_304, (Val)(((J.N(J.Get(SW_111, N.@base, ref S[620])) - J.N(y_304)) * (1d - sstep_27((J.N(fr_314) * 0.7d), J.N(fr_314), Lib.Hypot((x_302 - J.N(fx_312)), (z_303 - J.N(fz_313)))))))));
} } }
return y_304;
}
public static double trunH_113(double x_315, double z_316) { Val M_317 = J.Get(TR_94, N.mesa, ref S[621]);
Val D_318 = J.Get(TR_94, N.depot, ref S[622]);
double dm_319 = Lib.Hypot((x_315 - J.Xn(M_317, ref S[623])), (z_316 - J.Zn(M_317, ref S[624])));
double dd_320 = Lib.Hypot((x_315 - J.Xn(D_318, ref S[625])), (z_316 - J.Zn(D_318, ref S[626])));
Val y_321 = J.Add(J.Get(TR_94, N.@base, ref S[627]), (Val)(((((fbm_25(((x_315 * 0.04d) + 31d), ((z_316 * 0.04d) + 7d)) - 0.5d) * 1.1d) * (1d - sstep_27(34d, 42d, Lib.Hypot(x_315, z_316)))) * sstep_27((J.Gn(M_317, N.r, ref S[628]) + 1d), (J.Gn(M_317, N.r, ref S[629]) + 4d), dm_319))));
_ = (y_321 = J.Add(y_321, (Val)((J.N(J.Get(D_318, N.h, ref S[630])) * (1d - sstep_27(J.Gn(D_318, N.r0, ref S[631]), J.N(J.Get(D_318, N.r1, ref S[632])), dd_320))))));
return Lib.Max(J.N(y_321), (J.N(J.Get(M_317, N.h, ref S[633])) * (1d - sstep_27(J.Gn(M_317, N.r, ref S[634]), (J.Gn(M_317, N.r, ref S[635]) + 0.3d), dm_319))));
}
public static Val weirH_114(double x_322, double z_323) { double d_324 = Lib.Hypot((x_322 - J.Xn(J.Get(WF_91, N.c, ref S[636]), ref S[637])), (z_323 - J.Zn(J.Get(WF_91, N.c, ref S[638]), ref S[639])));
Val y_325 = J.Add(J.Get(WF_91, N.@base, ref S[640]), (Val)(((((fbm_25(((x_322 * 0.06d) + 3d), ((z_323 * 0.06d) + 9d)) - 0.5d) * 1.4d) * sstep_27((J.Gn(J.Get(WF_91, N.t1, ref S[641]), N.r, ref S[642]) + 2d), (J.Gn(J.Get(WF_91, N.t1, ref S[643]), N.r, ref S[644]) + 6d), d_324)) * (1d - sstep_27(36d, 42d, Lib.Hypot(x_322, z_323))))));
_ = (y_325 = J.Add(y_325, (Val)(((J.N(J.Get(J.Get(WF_91, N.t1, ref S[645]), N.h, ref S[646])) - J.N(J.Get(WF_91, N.@base, ref S[647]))) * (1d - sstep_27(J.Gn(J.Get(WF_91, N.t1, ref S[648]), N.r, ref S[649]), (J.Gn(J.Get(WF_91, N.t1, ref S[650]), N.r, ref S[651]) + 0.8d), d_324))))));
_ = (y_325 = J.Add(y_325, (Val)(((J.N(J.Get(J.Get(WF_91, N.sum, ref S[652]), N.h, ref S[653])) - J.N(J.Get(J.Get(WF_91, N.t1, ref S[654]), N.h, ref S[655]))) * (1d - sstep_27(J.Gn(J.Get(WF_91, N.sum, ref S[656]), N.r, ref S[657]), (J.Gn(J.Get(WF_91, N.sum, ref S[658]), N.r, ref S[659]) + 0.8d), d_324))))));
return y_325;
}
public static Val tindH_115(double x_326, double z_327) { Val y_328 = J.Add(J.Get(TF_90, N.@base, ref S[660]), (Val)(((((fbm_25(((x_326 * 0.05d) + 7d), ((z_327 * 0.05d) + 2d)) - 0.5d) * 2.4d) * sstep_27(5d, 12d, Lib.Hypot((x_326 - J.Xn(J.Get(TF_90, N.heart, ref S[661]), ref S[662])), (z_327 - J.Zn(J.Get(TF_90, N.heart, ref S[663]), ref S[664]))))) * (1d - sstep_27(34d, 42d, Lib.Hypot(x_326, z_327))))));
_ = (y_328 = J.Add(y_328, (Val)((J.N(J.Get(J.Get(TF_90, N.mesa, ref S[665]), N.h, ref S[666])) * (1d - sstep_27(J.Gn(J.Get(TF_90, N.mesa, ref S[667]), N.r, ref S[668]), (J.Gn(J.Get(TF_90, N.mesa, ref S[669]), N.r, ref S[670]) + 1.2d), Lib.Hypot((x_326 - J.Xn(J.Get(TF_90, N.mesa, ref S[671]), ref S[672])), (z_327 - J.Zn(J.Get(TF_90, N.mesa, ref S[673]), ref S[674])))))))));
return y_328;
}
public static Val LEVEL_OF_120(Val id_535) { Val r_536 = J.GetK(REGION_119, id_535);
return (J.Eq(r_536, (Val)("arena")) ? (Val)("hush") : r_536);
}
public static Val levelSees_122(Val level_538) { Val r_539 = J.M(ROADS_117, N.find, ref S[675], J.F1((_126, x_540) => (Val)(J.Eq((Val)(("road-" + J.S(J.Get(x_540, N.to, ref S[676])))), level_538))));
if (J.T(r_539)) { return Lib.New_Set(J.A(level_538, J.Get(r_539, N.from, ref S[677]), J.Get(r_539, N.to, ref S[678])));
}
return Lib.New_Set((Val)J.A0().Add(level_538).AddAll(J.M(J.M(ROADS_117, N.filter, ref S[679], J.F1((_127, x_541) => (Val)((J.Eq(J.Get(x_541, N.from, ref S[680]), level_538) || J.Eq(J.Get(x_541, N.to, ref S[681]), level_538))))), N.map, ref S[682], J.F1((_128, x_542) => (Val)(("road-" + J.S(J.Get(x_542, N.to, ref S[683]))))))));
}
public static Val levelAt_123(double x_543, double z_544, double margin_545) { double best_546 = 1000000000d;
Val id_547 = Val.Null;
{ Arr t22 = J.It(ISLANDS_116); for (int it22 = 0; it22 < t22.n; it22++) { Val isl_548 = t22.a[it22];
{ double d_549 = (Lib.Hypot((x_543 - J.Gn(isl_548, N.cx, ref S[684])), (z_544 - J.Gn(isl_548, N.cz, ref S[685]))) - (J.N(J.Get(isl_548, N.R, ref S[686])) * J.N((J.T(out Val t23, J.Get(isl_548, N.S, ref S[687])) ? t23 : (Val)(1d)))));
if ((d_549 < best_546)) { _ = (best_546 = d_549);
_ = (id_547 = J.Get(isl_548, N.id, ref S[688]));
}
} } }
return ((best_546 < margin_545) ? LEVEL_OF_120(id_547) : Val.Null);
}
public static Val regionAt_124(double x_550, double z_551, Val p130_2) { Val yRef_552 = J.Def(p130_2) ? p130_2 : (Val)(1000000000d);
double best_553 = (-double.PositiveInfinity);
Val id_554 = Val.Null;
{ Arr t24 = J.It(nearIsles_131(x_550, z_551)); for (int it24 = 0; it24 < t24.n; it24++) { Val isl_555 = t24.a[it24];
{ Val S_556 = (J.T(out Val t25, J.Get(isl_555, N.S, ref S[689])) ? t25 : (Val)(1d));
double lx_557 = ((x_550 - J.Gn(isl_555, N.cx, ref S[690])) / J.N(S_556));
double lz_558 = ((z_551 - J.Gn(isl_555, N.cz, ref S[691])) / J.N(S_556));
double r2_559 = ((lx_557 * lx_557) + (lz_558 * lz_558));
if (((r2_559 > ((J.N(J.Get(isl_555, N.R, ref S[694])) * J.N(J.Get(isl_555, N.R, ref S[695]))) * 1.5d)) || (Math.Sqrt(r2_559) > edgeR_126(isl_555, Lib.Atan2(lz_558, lx_557))))) { continue;
}
double y_560 = (J.Gn(isl_555, N.cy, ref S[696]) + localH_127(isl_555, lx_557, lz_558));
if (((y_560 <= J.N(J.Add(J.Add(yRef_552, (Val)(0.7d)), (Val)(((J.N(J.Get(isl_555, N.R, ref S[700])) < 10d) ? 1.2d : 4d))))) && (y_560 > best_553))) { _ = (best_553 = y_560);
_ = (id_554 = J.Get(isl_555, N.id, ref S[701]));
}
} } }
return (J.T(out Val t26, id_554) ? J.GetK(REGION_119, id_554) : t26);
}
public static Val surfaceAt_125(double x_561, double z_562) { double best_563 = (-double.PositiveInfinity);
Val id_564 = Val.Null;
{ Arr t27 = J.It(nearIsles_131(x_561, z_562)); for (int it27 = 0; it27 < t27.n; it27++) { Val isl_565 = t27.a[it27];
{ Val S_566 = (J.T(out Val t28, J.Get(isl_565, N.S, ref S[702])) ? t28 : (Val)(1d));
double lx_567 = ((x_561 - J.Gn(isl_565, N.cx, ref S[703])) / J.N(S_566));
double lz_568 = ((z_562 - J.Gn(isl_565, N.cz, ref S[704])) / J.N(S_566));
double r2_569 = ((lx_567 * lx_567) + (lz_568 * lz_568));
if (((r2_569 > ((J.N(J.Get(isl_565, N.R, ref S[707])) * J.N(J.Get(isl_565, N.R, ref S[708]))) * 1.5d)) || (Math.Sqrt(r2_569) > edgeR_126(isl_565, Lib.Atan2(lz_568, lx_567))))) { continue;
}
double y_570 = (J.Gn(isl_565, N.cy, ref S[709]) + localH_127(isl_565, lx_567, lz_568));
if ((y_570 > best_563)) { _ = (best_563 = y_570);
_ = (id_564 = J.Get(isl_565, N.id, ref S[710]));
}
} } }
return (J.T(out Val t29, id_564) ? J.O(L56, best_563, id_564, J.GetK(REGION_119, id_564)) : t29);
}
public static double edgeR_126(Val isl_571, double ang_572) { double s_573 = (J.N(J.Get(isl_571, N.seed, ref S[711])) * 1.7d);
return (J.N(J.Get(isl_571, N.R, ref S[712])) * (((1d + (J.N(J.Get(isl_571, N.wob, ref S[713])) * Lib.Sin(((3d * ang_572) + s_573)))) + ((J.N(J.Get(isl_571, N.wob, ref S[714])) * 0.6d) * Lib.Sin(((5d * ang_572) + (s_573 * 2.3d))))) + ((J.N(J.Get(isl_571, N.wob, ref S[715])) * 0.4d) * Lib.Sin(((9d * ang_572) + (s_573 * 4.1d))))));
}
public static double localH_127(Val isl_574, double lx_575, double lz_576) { double r_577 = Lib.Hypot(lx_575, lz_576);
double R_578 = edgeR_126(isl_574, Lib.Atan2(lz_576, lx_575));
return (J.N(J.M(isl_574, N.h, ref S[716], lx_575, lz_576)) - (1.1d * sstep_27(0.86d, 1d, (r_577 / R_578))));
}
public static Val nearIsles_131(double x_579, double z_580) { if ((!J.T(near_130) || !J.Eq(J.Get(near_130, N.n, ref S[717]), (Val)(J.Len(ISLANDS_116))))) { _ = (near_130 = Lib.New_Map());
_ = J.Set(near_130, N.n, ref S[718], J.Len(ISLANDS_116));
{ Arr t31 = J.It(ISLANDS_116); for (int it31 = 0; it31 < t31.n; it31++) { Val isl_581 = t31.a[it31];
{ double r_582 = ((J.N(J.Get(isl_581, N.R, ref S[719])) * J.N((J.T(out Val t32, J.Get(isl_581, N.S, ref S[720])) ? t32 : (Val)(1d)))) * 1.23d);
double f_583(double v_584) => Math.Floor((v_584 / CELL_128));
{ double i_585 = f_583((J.Gn(isl_581, N.cx, ref S[721]) - r_582));
for (; (i_585 <= f_583((J.Gn(isl_581, N.cx, ref S[723]) + r_582))); i_585++) { { { double j_586 = f_583((J.Gn(isl_581, N.cz, ref S[724]) - r_582));
for (; (j_586 <= f_583((J.Gn(isl_581, N.cz, ref S[726]) + r_582))); j_586++) { { double k_587 = ((i_585 * 100003d) + j_586);
if (J.T(J.M(near_130, N.has, ref S[727], k_587))) { _ = J.M(J.M(near_130, N.get, ref S[728], k_587), N.push, ref S[729], isl_581);
} else { _ = J.M(near_130, N.set, ref S[730], k_587, J.A(isl_581));
}
} } }
} } }
} } }
}
return (J.T(out Val t33, J.M(near_130, N.get, ref S[731], ((Math.Floor((x_579 / CELL_128)) * 100003d) + Math.Floor((z_580 / CELL_128))))) ? t33 : NONE_129);
}
public static double groundAt_132(double x_588, double z_589, double yRef_590) { double best_591 = (-double.PositiveInfinity);
{ Arr t34 = J.It(nearIsles_131(x_588, z_589)); for (int it34 = 0; it34 < t34.n; it34++) { Val isl_592 = t34.a[it34];
{ Val S_593 = (J.T(out Val t35, J.Get(isl_592, N.S, ref S[732])) ? t35 : (Val)(1d));
double lx_594 = ((x_588 - J.Gn(isl_592, N.cx, ref S[733])) / J.N(S_593));
double lz_595 = ((z_589 - J.Gn(isl_592, N.cz, ref S[734])) / J.N(S_593));
double r2_596 = ((lx_594 * lx_594) + (lz_595 * lz_595));
if ((r2_596 > ((J.N(J.Get(isl_592, N.R, ref S[737])) * J.N(J.Get(isl_592, N.R, ref S[738]))) * 1.5d))) { continue;
}
if ((Math.Sqrt(r2_596) > edgeR_126(isl_592, Lib.Atan2(lz_595, lx_594)))) { continue;
}
double y_597 = (J.Gn(isl_592, N.cy, ref S[739]) + localH_127(isl_592, lx_594, lz_595));
{ Arr t36 = J.It(WATERS_86); for (int it36 = 0; it36 < t36.n; it36++) { Val w_598 = t36.a[it36];
{ if (J.Eq(J.Get(w_598, N.island, ref S[740]), J.Get(isl_592, N.id, ref S[741]))) { double wy_599 = (J.N(J.Add(J.Get(isl_592, N.cy, ref S[742]), J.Get(w_598, N.level, ref S[743]))) - 0.75d);
if ((y_597 < wy_599)) { _ = (y_597 = wy_599);
}
}
} } }
if (((y_597 <= ((yRef_590 + 0.7d) + ((J.N(J.Get(isl_592, N.R, ref S[747])) < 10d) ? 1.2d : 4d))) && (y_597 > best_591))) { _ = (best_591 = y_597);
}
} } }
return best_591;
}
public static bool inWater_133(double x_600, double z_601, double y_602) { { Arr t37 = J.It(WATERS_86); for (int it37 = 0; it37 < t37.n; it37++) { Val w_603 = t37.a[it37];
{ Val m_604 = J.GetK(byId_118, J.Get(w_603, N.island, ref S[748]));
Val S_605 = (J.T(out Val t38, J.Get(m_604, N.S, ref S[749])) ? t38 : (Val)(1d));
double lx_606 = (((x_600 - J.Gn(m_604, N.cx, ref S[750])) / J.N(S_605)) - J.Gn(w_603, N.lx, ref S[751]));
double lz_607 = (((z_601 - J.Gn(m_604, N.cz, ref S[752])) / J.N(S_605)) - J.Gn(w_603, N.lz, ref S[753]));
if ((((((lx_606 * lx_606) + (lz_607 * lz_607)) < (J.Gn(w_603, N.r, ref S[756]) * J.Gn(w_603, N.r, ref S[757]))) && (y_602 < J.N(J.Add(J.Add(J.Get(m_604, N.cy, ref S[760]), J.Get(w_603, N.level, ref S[761])), (Val)(0.1d))))) && ((J.Gn(m_604, N.cy, ref S[767]) + localH_127(m_604, ((x_600 - J.Gn(m_604, N.cx, ref S[768])) / J.N(S_605)), ((z_601 - J.Gn(m_604, N.cz, ref S[769])) / J.N(S_605)))) < J.N(J.Add(J.Get(m_604, N.cy, ref S[770]), J.Get(w_603, N.level, ref S[771])))))) { return true;
}
} } }
return false;
}
public static Val P_134(Val id_608, double lx_609, double lz_610, double up_611) { Val i_612 = J.GetK(byId_118, id_608);
Val S_613 = (J.T(out Val t39, J.Get(i_612, N.S, ref S[772])) ? t39 : (Val)(1d));
return (Val)new Three.Vector3((J.Gn(i_612, N.cx, ref S[773]) + (lx_609 * J.N(S_613))), ((J.Gn(i_612, N.cy, ref S[774]) + localH_127(i_612, lx_609, lz_610)) + up_611), (J.Gn(i_612, N.cz, ref S[775]) + (lz_610 * J.N(S_613))));
}
public static Val PW_135(string id_614, double wx_615, double wz_616, double up_617) { Val S_618 = (J.T(out Val t40, J.Get(J.GetK(byId_118, id_614), N.S, ref S[776])) ? t40 : (Val)(1d));
return P_134((Val)(id_614), (wx_615 / J.N(S_618)), (wz_616 / J.N(S_618)), up_617);
}
public static Val PA_136(Val id_619, double ax_620, double az_621, double dx_622, double dz_623, double up_624) { Val S_625 = (J.T(out Val t41, J.Get(J.GetK(byId_118, id_619), N.S, ref S[777])) ? t41 : (Val)(1d));
return P_134(id_619, (ax_620 + (dx_622 / J.N(S_625))), (az_621 + (dz_623 / J.N(S_625))), up_624);
}
public static Val islandScale_137(string id_626) { return (J.T(out Val t42, J.Get(J.GetK(byId_118, id_626), N.S, ref S[778])) ? t42 : (Val)(1d));
}
public static double distToEdge_138(double x_627, double z_628) { double best_629 = (-1000000000d);
{ Arr t43 = J.It(ISLANDS_116); for (int it43 = 0; it43 < t43.n; it43++) { Val isl_630 = t43.a[it43];
{ Val S_631 = (J.T(out Val t44, J.Get(isl_630, N.S, ref S[779])) ? t44 : (Val)(1d));
double lx_632 = ((x_627 - J.Gn(isl_630, N.cx, ref S[780])) / J.N(S_631));
double lz_633 = ((z_628 - J.Gn(isl_630, N.cz, ref S[781])) / J.N(S_631));
double d_634 = ((edgeR_126(isl_630, Lib.Atan2(lz_633, lx_632)) - Lib.Hypot(lx_632, lz_633)) * J.N(S_631));
if ((d_634 > best_629)) { _ = (best_629 = d_634);
}
} } }
return best_629;
}
public static double segDist_140(double x_635, double z_636, Val p_637, Val q_638) { double dx_639 = (J.Xn(q_638, ref S[782]) - J.Xn(p_637, ref S[783]));
double dz_640 = (J.Zn(q_638, ref S[784]) - J.Zn(p_637, ref S[785]));
double t_641 = Lib.Max(0d, Lib.Min(1d, ((((x_635 - J.Xn(p_637, ref S[786])) * dx_639) + ((z_636 - J.Zn(p_637, ref S[787])) * dz_640)) / ((dx_639 * dx_639) + (dz_640 * dz_640)))));
return Lib.Hypot(((x_635 - J.Xn(p_637, ref S[788])) - (dx_639 * t_641)), ((z_636 - J.Zn(p_637, ref S[789])) - (dz_640 * t_641)));
}
public static double rampAt_143(double x_642, double z_643, double yRef_644) { double best_645 = (-double.PositiveInfinity);
{ Arr t45 = J.It(ramps_142); for (int it45 = 0; it45 < t45.n; it45++) { Val r_646 = t45.a[it45];
{ double dx_647 = (J.Xn(J.Get(r_646, N.b, ref S[790]), ref S[791]) - J.Xn(J.Get(r_646, N.a, ref S[792]), ref S[793]));
double dz_648 = (J.Zn(J.Get(r_646, N.b, ref S[794]), ref S[795]) - J.Zn(J.Get(r_646, N.a, ref S[796]), ref S[797]));
double len2_649 = ((dx_647 * dx_647) + (dz_648 * dz_648));
double t_650 = ((((x_642 - J.Xn(J.Get(r_646, N.a, ref S[798]), ref S[799])) * dx_647) + ((z_643 - J.Zn(J.Get(r_646, N.a, ref S[800]), ref S[801])) * dz_648)) / len2_649);
if (((t_650 < (-0.02d)) || (t_650 > 1.02d))) { continue;
}
double px_651 = (J.Xn(J.Get(r_646, N.a, ref S[802]), ref S[803]) + (dx_647 * t_650));
double pz_652 = (J.Zn(J.Get(r_646, N.a, ref S[804]), ref S[805]) + (dz_648 * t_650));
if ((Lib.Hypot((x_642 - px_651), (z_643 - pz_652)) > J.N(J.Get(r_646, N.w, ref S[807])))) { continue;
}
double y_653 = (J.Yn(J.Get(r_646, N.a, ref S[808]), ref S[809]) + ((J.Yn(J.Get(r_646, N.b, ref S[810]), ref S[811]) - J.Yn(J.Get(r_646, N.a, ref S[812]), ref S[813])) * Lib.Min(1d, Lib.Max(0d, t_650))));
if (((y_653 <= (yRef_644 + 0.7d)) && (y_653 > best_645))) { _ = (best_645 = y_653);
}
} } }
return best_645;
}
public static Val C_144(double h_654) => (Val)new Three.Color(h_654);
public static double distToPaths_146(Val isl_655, double lx_656, double lz_657) { double best_658 = 1000000000d;
{ Arr t46 = J.It(J.Get(isl_655, N.paths, ref S[814])); for (int it46 = 0; it46 < t46.n; it46++) { Val p_659 = t46.a[it46];
{ { double i_660 = 0d;
for (; (i_660 < (J.Len(p_659) - 1d)); i_660++) { { Val ax_661 = J.At(J.At(p_659, i_660), 0d);
Val az_662 = J.At(J.At(p_659, i_660), 1d);
Val bx_663 = J.At(J.At(p_659, (i_660 + 1d)), 0d);
Val bz_664 = J.At(J.At(p_659, (i_660 + 1d)), 1d);
double dx_665 = (J.N(bx_663) - J.N(ax_661));
double dz_666 = (J.N(bz_664) - J.N(az_662));
double t_667 = Lib.Min(1d, Lib.Max(0d, ((((lx_656 - J.N(ax_661)) * dx_665) + ((lz_657 - J.N(az_662)) * dz_666)) / ((dx_665 * dx_665) + (dz_666 * dz_666)))));
double d_668 = Lib.Hypot(((lx_656 - J.N(ax_661)) - (dx_665 * t_667)), ((lz_657 - J.N(az_662)) - (dz_666 * t_667)));
if ((d_668 < best_658)) { _ = (best_658 = d_668);
}
} } }
} } }
return best_658;
}
public static Val surface_148(Val isl_669, double lx_670, double lz_671) { double n_672 = fbm_25(((lx_670 * 0.11d) + (J.N(J.Get(isl_669, N.seed, ref S[815])) * 9d)), (lz_671 * 0.11d));
double n2_673 = fbm_25((lx_670 * 0.5d), J.N(J.Add((Val)((lz_671 * 0.5d)), J.Get(isl_669, N.seed, ref S[816]))));
_ = J.M(J.M(J.M(tmpC_147, N.copy, ref S[817], J.Get(PAL_145, N.grassA, ref S[818])), N.lerp, ref S[819], J.Get(PAL_145, N.grassB, ref S[820]), sstep_27(0.35d, 0.7d, n_672)), N.lerp, ref S[821], J.Get(PAL_145, N.grassC, ref S[822]), (sstep_27(0.55d, 0.8d, n2_673) * 0.5d));
Val grow_674 = J.Get(isl_669, N.grass, ref S[823]);
double e_675 = 0.6d;
double sx_676 = (J.N(J.M(isl_669, N.h, ref S[824], (lx_670 + e_675), lz_671)) - J.N(J.M(isl_669, N.h, ref S[825], (lx_670 - e_675), lz_671)));
double sz_677 = (J.N(J.M(isl_669, N.h, ref S[826], lx_670, (lz_671 + e_675))) - J.N(J.M(isl_669, N.h, ref S[827], lx_670, (lz_671 - e_675))));
double slope_678 = (Lib.Hypot(sx_676, sz_677) / (2d * e_675));
double rocky_679 = sstep_27(0.62d, 0.9d, (slope_678 + ((n2_673 - 0.5d) * 0.3d)));
_ = J.M(tmpC_147, N.lerp, ref S[828], J.Get(PAL_145, N.rock, ref S[829]), rocky_679);
_ = (grow_674 = (J.N(grow_674) * (1d - rocky_679)));
double pd_680 = distToPaths_146(isl_669, lx_670, lz_671);
double pth_681 = (1d - sstep_27(1.1d, 2.3d, (pd_680 + ((n2_673 - 0.5d) * 1.2d))));
_ = J.M(tmpC_147, N.lerp, ref S[830], J.Get(PAL_145, N.path, ref S[831]), (pth_681 * 0.9d));
_ = (grow_674 = (J.N(grow_674) * (1d - sstep_27(0.2d, 0.6d, pth_681))));
if (J.Eq(J.Get(isl_669, N.id, ref S[832]), (Val)("main"))) { if ((!J.T(rocky_679) && (pth_681 < 0.5d))) { _ = J.M(tmpC_147, N.lerp, ref S[833], J.Get(PAL_145, N.autumnGrass, ref S[834]), (0.25d + (0.55d * sstep_27(0.4d, 0.68d, n_672))));
}
double d_682 = Lib.Hypot((lx_670 - J.Gn(POND_84, N.lx, ref S[835])), (lz_671 - J.Gn(POND_84, N.lz, ref S[836])));
double s_683 = (1d - sstep_27((J.Gn(POND_84, N.r, ref S[837]) - 1.5d), (J.Gn(POND_84, N.r, ref S[838]) + 2.2d), d_682));
_ = J.M(tmpC_147, N.lerp, ref S[839], J.Get(PAL_145, N.sand, ref S[840]), s_683);
_ = (grow_674 = (J.N(grow_674) * (1d - sstep_27(0.1d, 0.5d, s_683))));
double dais_684 = (1d - sstep_27(6.5d, 8d, Lib.Hypot(lx_670, lz_671)));
_ = J.M(tmpC_147, N.lerp, ref S[841], J.Get(PAL_145, N.rock, ref S[842]), (dais_684 * 0.85d));
_ = (grow_674 = (J.N(grow_674) * (1d - dais_684)));
}
if (J.Eq(J.Get(isl_669, N.id, ref S[843]), (Val)("mist"))) { _ = J.M(tmpC_147, N.lerp, ref S[844], J.Get(PAL_145, N.reed, ref S[845]), 0.3d);
Val h_685 = J.M(isl_669, N.h, ref S[846], lx_670, lz_671);
double bed_686 = (1d - sstep_27((-1.7d), (-0.3d), J.N(h_685)));
_ = J.M(tmpC_147, N.lerp, ref S[847], J.Get(PAL_145, N.mud, ref S[848]), bed_686);
_ = (grow_674 = (J.N(grow_674) * (1d - sstep_27(0.05d, 0.4d, bed_686))));
double top_687 = (1d - sstep_27(2.4d, 3.6d, Lib.Hypot(lx_670, lz_671)));
_ = J.M(tmpC_147, N.lerp, ref S[849], J.Get(PAL_145, N.rock, ref S[850]), (top_687 * 0.85d));
_ = (grow_674 = (J.N(grow_674) * (1d - top_687)));
}
if (J.Eq(J.Get(isl_669, N.id, ref S[851]), (Val)("arena"))) { double ring_688 = (1d - sstep_27(0.6d, 1.4d, Math.Abs((Lib.Hypot(lx_670, lz_671) - 10.5d))));
_ = J.M(tmpC_147, N.lerp, ref S[852], J.Get(PAL_145, N.rock, ref S[853]), (0.55d + (ring_688 * 0.4d)));
_ = (grow_674 = (J.N(grow_674) * (0.35d * (1d - ring_688))));
}
if (!J.T(J.Get(isl_669, N.grass, ref S[854]))) { _ = J.M(J.M(tmpC_147, N.copy, ref S[855], J.Get(PAL_145, N.rock, ref S[856])), N.lerp, ref S[857], J.Get(PAL_145, N.grassC, ref S[858]), 0.35d);
}
if (J.Eq(J.Get(isl_669, N.pal, ref S[859]), (Val)("cinder"))) { _ = J.M(J.M(J.M(J.M(tmpC_147, N.copy, ref S[860], J.Get(PAL_145, N.basalt, ref S[861])), N.lerp, ref S[862], J.Get(PAL_145, N.glass, ref S[863]), (sstep_27(0.5d, 0.75d, n_672) * 0.8d)), N.lerp, ref S[864], J.Get(PAL_145, N.basaltDark, ref S[865]), (rocky_679 * 0.8d)), N.lerp, ref S[866], J.Get(PAL_145, N.ash, ref S[867]), (pth_681 * 0.85d));
double rise_689 = (1d - sstep_27(5d, 7.5d, Lib.Hypot(lx_670, lz_671)));
_ = J.M(tmpC_147, N.lerp, ref S[868], J.Get(PAL_145, N.glass, ref S[869]), (rise_689 * 0.6d));
_ = (grow_674 = (Val)(0d));
}
if (J.Eq(J.Get(isl_669, N.pal, ref S[870]), (Val)("clock"))) { _ = J.M(J.M(J.M(J.M(J.M(tmpC_147, N.copy, ref S[871], J.Get(PAL_145, N.moss, ref S[872])), N.lerp, ref S[873], J.Get(PAL_145, N.mossDark, ref S[874]), (sstep_27(0.4d, 0.75d, n_672) * 0.8d)), N.lerp, ref S[875], J.Get(PAL_145, N.bark, ref S[876]), (rocky_679 * 0.9d)), N.lerp, ref S[877], J.Get(PAL_145, N.bark, ref S[878]), (pth_681 * 0.6d)), N.lerp, ref S[879], J.Get(PAL_145, N.brass, ref S[880]), ((pth_681 * sstep_27(0.6d, 0.8d, n2_673)) * 0.5d));
_ = (grow_674 = (Val)(((J.N(J.Get(isl_669, N.grass, ref S[881])) * (1d - rocky_679)) * (1d - sstep_27(0.2d, 0.6d, pth_681)))));
}
if (J.Eq(J.Get(isl_669, N.pal, ref S[882]), (Val)("tide"))) { Val hy_690 = J.M(isl_669, N.h, ref S[883], lx_670, lz_671);
_ = J.M(J.M(J.M(J.M(J.M(tmpC_147, N.copy, ref S[884], J.Get(PAL_145, N.sand, ref S[885])), N.lerp, ref S[886], J.Get(PAL_145, N.wetSand, ref S[887]), (1d - sstep_27((J.N(J.Get(TSEA_70, N.high, ref S[888])) - 0.2d), J.N(J.Add(J.Get(TSEA_70, N.high, ref S[889]), (Val)(0.6d))), J.N(hy_690)))), N.lerp, ref S[890], J.Get(PAL_145, N.seabed, ref S[891]), (1d - sstep_27((J.N(J.Get(TSEA_70, N.low, ref S[892])) - 0.6d), J.N(J.Add(J.Get(TSEA_70, N.low, ref S[893]), (Val)(0.4d))), J.N(hy_690)))), N.lerp, ref S[894], J.Get(PAL_145, N.weed, ref S[895]), (((1d - sstep_27((J.N(J.Get(TSEA_70, N.low, ref S[896])) - 0.6d), J.N(J.Get(TSEA_70, N.low, ref S[897])), J.N(hy_690))) * sstep_27(0.55d, 0.75d, n_672)) * 0.7d)), N.lerp, ref S[898], J.Get(PAL_145, N.shoreRock, ref S[899]), Lib.Max(Lib.Max((rocky_679 * 0.9d), (sstep_27(2.6d, 3.4d, J.N(hy_690)) * sstep_27(30d, 33d, Lib.Hypot(lx_670, lz_671)))), sstep_27(3.2d, 4d, J.N(hy_690))));
_ = (grow_674 = (Val)(0d));
}
if (J.Eq(J.Get(isl_669, N.pal, ref S[900]), (Val)("prism"))) { _ = J.M(J.M(J.M(J.M(tmpC_147, N.copy, ref S[901], J.Get(PAL_145, N.amethyst, ref S[902])), N.lerp, ref S[903], J.Get(PAL_145, N.prismTeal, ref S[904]), ((1d - sstep_27(0.3d, 0.55d, n_672)) * 0.5d)), N.lerp, ref S[905], J.Get(PAL_145, N.amethystD, ref S[906]), (rocky_679 * 0.9d)), N.lerp, ref S[907], J.Get(PAL_145, N.amethyst, ref S[908]), (pth_681 * 0.7d));
_ = (grow_674 = (Val)(0d));
}
if (J.Eq(J.Get(isl_669, N.pal, ref S[909]), (Val)("roll"))) { _ = J.M(J.M(J.M(J.M(tmpC_147, N.copy, ref S[910], J.Get(PAL_145, N.rollGrass, ref S[911])), N.lerp, ref S[912], J.Get(PAL_145, N.rollHeath, ref S[913]), ((1d - sstep_27(0.3d, 0.55d, n_672)) * 0.5d)), N.lerp, ref S[914], J.Get(PAL_145, N.rollRock, ref S[915]), (rocky_679 * 0.9d)), N.lerp, ref S[916], J.Get(PAL_145, N.rollRock, ref S[917]), (pth_681 * 0.5d));
} else if (J.Eq(J.Get(isl_669, N.pal, ref S[918]), (Val)("gliss"))) { _ = J.M(J.M(J.M(J.M(tmpC_147, N.copy, ref S[919], J.Get(PAL_145, N.glissSnow, ref S[920])), N.lerp, ref S[921], J.Get(PAL_145, N.glissShade, ref S[922]), (sstep_27(0.45d, 0.75d, n_672) * 0.6d)), N.lerp, ref S[923], J.Get(PAL_145, N.glissRock, ref S[924]), (rocky_679 * 0.9d)), N.lerp, ref S[925], J.Get(PAL_145, N.glissShade, ref S[926]), (pth_681 * 0.6d));
if (J.Eq(J.Get(isl_669, N.h, ref S[927]), glissH_108_v)) { _ = J.M(tmpC_147, N.lerp, ref S[928], J.Get(PAL_145, N.glissIce, ref S[929]), (1d - sstep_27((-0.5d), 1.2d, glissMere_106((lx_670 * SC_28), (lz_671 * SC_28)))));
}
_ = (grow_674 = (Val)(0d));
} else if (J.Eq(J.Get(isl_669, N.pal, ref S[930]), (Val)("mum"))) { _ = J.M(J.M(J.M(J.M(J.M(tmpC_147, N.copy, ref S[931], J.Get(PAL_145, N.mumGrass, ref S[932])), N.lerp, ref S[933], J.Get(PAL_145, N.mumClover, ref S[934]), ((1d - sstep_27(0.3d, 0.55d, n_672)) * 0.4d)), N.lerp, ref S[935], J.Get(PAL_145, N.mumFlag, ref S[936]), (rocky_679 * 0.95d)), N.lerp, ref S[937], J.Get(PAL_145, N.mumFlag, ref S[938]), (pth_681 * 0.6d)), N.lerp, ref S[939], J.Get(PAL_145, N.mumClover, ref S[940]), (J.T((J.NN(out Val t47, J.Get(isl_669, N.wet, ref S[941])) ? J.CS(t47, isl_669, lx_670, lz_671) : default(Val))) ? 0.55d : 0d));
} else if (J.Eq(J.Get(isl_669, N.pal, ref S[942]), (Val)("span"))) { _ = J.M(J.M(J.M(J.M(tmpC_147, N.copy, ref S[943], J.Get(PAL_145, N.spanTurf, ref S[944])), N.lerp, ref S[945], J.Get(PAL_145, N.spanHeather, ref S[946]), ((1d - sstep_27(0.3d, 0.55d, n_672)) * 0.45d)), N.lerp, ref S[947], J.Get(PAL_145, N.spanStone, ref S[948]), (rocky_679 * 0.95d)), N.lerp, ref S[949], J.Get(PAL_145, N.spanStone, ref S[950]), (pth_681 * 0.6d));
} else if (J.Eq(J.Get(isl_669, N.pal, ref S[951]), (Val)("sway"))) { _ = J.M(J.M(J.M(J.M(tmpC_147, N.copy, ref S[952], J.Get(PAL_145, N.swayMoss, ref S[953])), N.lerp, ref S[954], J.Get(PAL_145, N.swayLeaf, ref S[955]), ((1d - sstep_27(0.3d, 0.55d, n_672)) * 0.4d)), N.lerp, ref S[956], J.Get(PAL_145, N.swayLoam, ref S[957]), (rocky_679 * 0.9d)), N.lerp, ref S[958], J.Get(PAL_145, N.swayLoam, ref S[959]), (pth_681 * 0.6d));
} else if (J.Eq(J.Get(isl_669, N.pal, ref S[960]), (Val)("slip"))) { _ = J.M(J.M(J.M(J.M(tmpC_147, N.copy, ref S[961], J.Get(PAL_145, N.slipGrass, ref S[962])), N.lerp, ref S[963], J.Get(PAL_145, N.slipOchre, ref S[964]), ((1d - sstep_27(0.3d, 0.55d, n_672)) * 0.45d)), N.lerp, ref S[965], J.Get(PAL_145, N.slipClay, ref S[966]), (rocky_679 * 0.9d)), N.lerp, ref S[967], J.Get(PAL_145, N.slipClay, ref S[968]), (pth_681 * 0.6d));
} else if (J.Eq(J.Get(isl_669, N.pal, ref S[969]), (Val)("lode"))) { _ = J.M(J.M(J.M(J.M(tmpC_147, N.copy, ref S[970], J.Get(PAL_145, N.lodeHeath, ref S[971])), N.lerp, ref S[972], J.Get(PAL_145, N.lodeRust, ref S[973]), ((1d - sstep_27(0.3d, 0.5d, n_672)) * 0.3d)), N.lerp, ref S[974], J.Get(PAL_145, N.lodeSlate, ref S[975]), (rocky_679 * 0.9d)), N.lerp, ref S[976], J.Get(PAL_145, N.lodeSlate, ref S[977]), (pth_681 * 0.5d));
} else if (J.Eq(J.Get(isl_669, N.pal, ref S[978]), (Val)("trun"))) { _ = J.M(J.M(J.M(J.M(tmpC_147, N.copy, ref S[979], J.Get(PAL_145, N.trunGrass, ref S[980])), N.lerp, ref S[981], J.Get(PAL_145, N.trunGravel, ref S[982]), ((1d - sstep_27(0.3d, 0.55d, n_672)) * 0.5d)), N.lerp, ref S[983], J.Get(PAL_145, N.trunRust, ref S[984]), (rocky_679 * 0.85d)), N.lerp, ref S[985], J.Get(PAL_145, N.trunGravel, ref S[986]), (pth_681 * 0.6d));
} else if (J.Eq(J.Get(isl_669, N.pal, ref S[987]), (Val)("wool"))) { _ = J.M(J.M(J.M(J.M(tmpC_147, N.copy, ref S[988], J.Get(PAL_145, N.woolGrass, ref S[989])), N.lerp, ref S[990], J.Get(PAL_145, N.woolHeath, ref S[991]), ((1d - sstep_27(0.28d, 0.5d, n_672)) * 0.55d)), N.lerp, ref S[992], J.Get(PAL_145, N.woolStone, ref S[993]), (rocky_679 * 0.9d)), N.lerp, ref S[994], J.Get(PAL_145, N.woolStone, ref S[995]), (pth_681 * 0.5d));
} else if (J.Eq(J.Get(isl_669, N.pal, ref S[996]), (Val)("weir"))) { _ = J.M(J.M(J.M(J.M(tmpC_147, N.copy, ref S[997], J.Get(PAL_145, N.weirGrass, ref S[998])), N.lerp, ref S[999], J.Get(PAL_145, N.weirMoss, ref S[1000]), ((1d - sstep_27(0.3d, 0.55d, n_672)) * 0.5d)), N.lerp, ref S[1001], J.Get(PAL_145, N.weirStone, ref S[1002]), (rocky_679 * 0.9d)), N.lerp, ref S[1003], J.Get(PAL_145, N.weirStone, ref S[1004]), (pth_681 * 0.5d));
} else if (J.Eq(J.Get(isl_669, N.pal, ref S[1005]), (Val)("tind"))) { _ = J.M(J.M(J.M(J.M(tmpC_147, N.copy, ref S[1006], J.Get(PAL_145, N.tindGrass, ref S[1007])), N.lerp, ref S[1008], J.Get(PAL_145, N.tindRust, ref S[1009]), ((1d - sstep_27(0.3d, 0.55d, n_672)) * 0.5d)), N.lerp, ref S[1010], J.Get(PAL_145, N.tindRock, ref S[1011]), (rocky_679 * 0.85d)), N.lerp, ref S[1012], J.Get(PAL_145, N.tindRock, ref S[1013]), (pth_681 * 0.5d));
} else if (J.Eq(J.Get(isl_669, N.pal, ref S[1014]), (Val)("year"))) { _ = J.M(J.M(J.M(J.M(tmpC_147, N.copy, ref S[1015], J.Get(PAL_145, N.yearGrass, ref S[1016])), N.lerp, ref S[1017], J.Get(PAL_145, N.yearMoss, ref S[1018]), ((1d - sstep_27(0.3d, 0.55d, n_672)) * 0.4d)), N.lerp, ref S[1019], J.Get(PAL_145, N.yearStone, ref S[1020]), (rocky_679 * 0.85d)), N.lerp, ref S[1021], J.Get(PAL_145, N.yearStone, ref S[1022]), (pth_681 * 0.5d));
} else if (J.Eq(J.Get(isl_669, N.pal, ref S[1023]), (Val)("ring"))) { _ = J.M(J.M(J.M(J.M(tmpC_147, N.copy, ref S[1024], J.Get(PAL_145, N.ringGrass, ref S[1025])), N.lerp, ref S[1026], J.Get(PAL_145, N.ringMoss, ref S[1027]), ((1d - sstep_27(0.3d, 0.55d, n_672)) * 0.45d)), N.lerp, ref S[1028], J.Get(PAL_145, N.ringStone, ref S[1029]), (rocky_679 * 0.85d)), N.lerp, ref S[1030], J.Get(PAL_145, N.ringStone, ref S[1031]), (pth_681 * 0.5d));
} else if (J.Eq(J.Get(isl_669, N.pal, ref S[1032]), (Val)("tee"))) { _ = J.M(J.M(J.M(J.M(tmpC_147, N.copy, ref S[1033], J.Get(PAL_145, N.teeGrass, ref S[1034])), N.lerp, ref S[1035], J.Get(PAL_145, N.teeGold, ref S[1036]), ((1d - sstep_27(0.3d, 0.55d, n_672)) * 0.55d)), N.lerp, ref S[1037], J.Get(PAL_145, N.teeClay, ref S[1038]), (rocky_679 * 0.85d)), N.lerp, ref S[1039], J.Get(PAL_145, N.teeClay, ref S[1040]), (pth_681 * 0.5d));
} else if (J.Eq(J.Get(isl_669, N.pal, ref S[1041]), (Val)("bub"))) { _ = J.M(J.M(J.M(J.M(tmpC_147, N.copy, ref S[1042], J.Get(PAL_145, N.bubSand, ref S[1043])), N.lerp, ref S[1044], J.Get(PAL_145, N.bubCoral, ref S[1045]), ((1d - sstep_27(0.3d, 0.5d, n_672)) * 0.35d)), N.lerp, ref S[1046], J.Get(PAL_145, N.bubTeal, ref S[1047]), (rocky_679 * 0.8d)), N.lerp, ref S[1048], J.Get(PAL_145, N.bubTeal, ref S[1049]), (pth_681 * 0.3d));
_ = (grow_674 = (Val)(0d));
} else if (J.Eq(J.Get(isl_669, N.pal, ref S[1050]), (Val)("cap"))) { _ = J.M(J.M(J.M(J.M(tmpC_147, N.copy, ref S[1051], J.Get(PAL_145, N.capMoss, ref S[1052])), N.lerp, ref S[1053], J.Get(PAL_145, N.capLilac, ref S[1054]), ((1d - sstep_27(0.3d, 0.5d, n_672)) * 0.45d)), N.lerp, ref S[1055], J.Get(PAL_145, N.capDark, ref S[1056]), (rocky_679 * 0.9d)), N.lerp, ref S[1057], J.Get(PAL_145, N.capDark, ref S[1058]), (pth_681 * 0.4d));
_ = (grow_674 = (Val)(((J.N(J.Get(isl_669, N.grass, ref S[1059])) * (1d - rocky_679)) * (1d - sstep_27(0.2d, 0.6d, pth_681)))));
}















if (J.Eq(J.Get(isl_669, N.pal, ref S[1060]), (Val)("echo"))) { _ = J.M(J.M(J.M(J.M(tmpC_147, N.copy, ref S[1061], J.Get(PAL_145, N.sage, ref S[1062])), N.lerp, ref S[1063], J.Get(PAL_145, N.mistStone, ref S[1064]), (sstep_27(0.5d, 0.8d, n_672) * 0.5d)), N.lerp, ref S[1065], J.Get(PAL_145, N.sageD, ref S[1066]), (rocky_679 * 0.9d)), N.lerp, ref S[1067], J.Get(PAL_145, N.mistStone, ref S[1068]), (pth_681 * 0.7d));
_ = (grow_674 = (Val)(((J.N(J.Get(isl_669, N.grass, ref S[1069])) * (1d - rocky_679)) * (1d - sstep_27(0.2d, 0.6d, pth_681)))));
}
if (J.Eq(J.Get(isl_669, N.pal, ref S[1070]), (Val)("storm"))) { _ = J.M(J.M(J.M(J.M(tmpC_147, N.copy, ref S[1071], J.Get(PAL_145, N.stormMoss, ref S[1072])), N.lerp, ref S[1073], J.Get(PAL_145, N.slate, ref S[1074]), (sstep_27(0.45d, 0.75d, n_672) * 0.6d)), N.lerp, ref S[1075], J.Get(PAL_145, N.slateDark, ref S[1076]), (rocky_679 * 0.9d)), N.lerp, ref S[1077], J.Get(PAL_145, N.slate, ref S[1078]), (pth_681 * 0.7d));
_ = (grow_674 = (Val)(((J.N(J.Get(isl_669, N.grass, ref S[1079])) * (1d - rocky_679)) * (1d - sstep_27(0.2d, 0.6d, pth_681)))));
}
if (J.Eq(J.Get(isl_669, N.pal, ref S[1080]), (Val)("dune"))) { _ = J.M(J.M(J.M(tmpC_147, N.copy, ref S[1081], J.Get(PAL_145, N.sand, ref S[1082])), N.lerp, ref S[1083], J.Get(PAL_145, N.sandDark, ref S[1084]), (sstep_27(0.4d, 0.75d, n_672) * 0.5d)), N.lerp, ref S[1085], J.Get(PAL_145, N.sandDark, ref S[1086]), (rocky_679 * 0.6d));
_ = (grow_674 = (Val)(0d));
}
if (J.Eq(J.Get(isl_669, N.pal, ref S[1087]), (Val)("moon"))) { _ = J.M(J.M(J.M(J.M(tmpC_147, N.copy, ref S[1088], J.Get(PAL_145, N.moonDust, ref S[1089])), N.lerp, ref S[1090], J.Get(PAL_145, N.moonDark, ref S[1091]), (sstep_27(0.45d, 0.7d, n_672) * 0.6d)), N.lerp, ref S[1092], J.Get(PAL_145, N.moonDark, ref S[1093]), (rocky_679 * 0.5d)), N.lerp, ref S[1094], J.Get(PAL_145, N.moonPale, ref S[1095]), (pth_681 * 0.6d));
_ = (grow_674 = (Val)(0d));
}
if (J.Eq(J.Get(isl_669, N.pal, ref S[1096]), (Val)("bloom"))) { _ = J.M(J.M(J.M(J.M(tmpC_147, N.copy, ref S[1097], J.Get(PAL_145, N.jungle, ref S[1098])), N.lerp, ref S[1099], J.Get(PAL_145, N.jungleB, ref S[1100]), (sstep_27(0.4d, 0.75d, n_672) * 0.8d)), N.lerp, ref S[1101], J.Get(PAL_145, N.rockWarm, ref S[1102]), (rocky_679 * 0.8d)), N.lerp, ref S[1103], J.Get(PAL_145, N.earth, ref S[1104]), (pth_681 * 0.85d));
}
if (J.Eq(J.Get(isl_669, N.pal, ref S[1105]), (Val)("sun"))) { _ = J.M(J.M(J.M(J.M(tmpC_147, N.copy, ref S[1106], J.Get(PAL_145, N.sunStone, ref S[1107])), N.lerp, ref S[1108], J.Get(PAL_145, N.sunVein, ref S[1109]), (sstep_27(0.55d, 0.8d, n_672) * 0.7d)), N.lerp, ref S[1110], J.Get(PAL_145, N.rockWarm, ref S[1111]), (rocky_679 * 0.7d)), N.lerp, ref S[1112], J.Get(PAL_145, N.sunPath, ref S[1113]), (pth_681 * 0.8d));
_ = J.M(tmpC_147, N.lerp, ref S[1114], J.Get(PAL_145, N.sunPath, ref S[1115]), ((1d - sstep_27(10d, 13d, Lib.Hypot(lx_670, lz_671))) * 0.5d));
{ Arr t48 = J.It(SCOURTS_66); for (int it48 = 0; it48 < t48.n; it48++) { Val c_691 = t48.a[it48];
{ _ = J.M(tmpC_147, N.lerp, ref S[1116], J.Get(PAL_145, N.sunPath, ref S[1117]), ((1d - sstep_27(9.5d, 10.5d, Lib.Hypot((lx_670 - J.Xn(c_691, ref S[1118])), (lz_671 - J.Zn(c_691, ref S[1119]))))) * 0.35d));
} } }
_ = (grow_674 = (Val)(0d));
}
if (J.Eq(J.Get(isl_669, N.pal, ref S[1120]), (Val)("rime"))) { _ = J.M(J.M(J.M(J.M(tmpC_147, N.copy, ref S[1121], J.Get(PAL_145, N.snow, ref S[1122])), N.lerp, ref S[1123], J.Get(PAL_145, N.snowShade, ref S[1124]), (sstep_27(0.45d, 0.75d, n_672) * 0.7d)), N.lerp, ref S[1125], J.Get(PAL_145, N.iceRock, ref S[1126]), (rocky_679 * 0.9d)), N.lerp, ref S[1127], J.Get(PAL_145, N.frostPath, ref S[1128]), (pth_681 * 0.7d));
double dl_692 = Lib.Hypot((lx_670 - J.Xn(RLAKE_73, ref S[1129])), (lz_671 - J.Zn(RLAKE_73, ref S[1130])));
_ = J.M(tmpC_147, N.lerp, ref S[1131], J.Get(PAL_145, N.lakeIce, ref S[1132]), ((1d - sstep_27((J.Gn(RLAKE_73, N.r, ref S[1133]) - 1d), (J.Gn(RLAKE_73, N.r, ref S[1134]) + 1.5d), dl_692)) * (1d - ((1d - sstep_27((J.N(J.Get(RLAKE_73, N.isle, ref S[1135])) - 0.5d), J.N(J.Add(J.Get(RLAKE_73, N.isle, ref S[1136]), (Val)(1d))), dl_692)) * 0.8d))));
_ = (grow_674 = (Val)(0d));
}
return J.O(L57, tmpC_147, grow_674);
}
public static Val buildIsland_152(Val isl_693, Val p148_1) { Val grp_694 = J.Def(p148_1) ? p148_1 : (Val)new Three.Group();
double NS_698 = default(double);
Val pos_700 = default(Val);
Val S_695 = (J.T(out Val t49, J.Get(isl_693, N.S, ref S[1137])) ? t49 : (Val)(1d));
double fine_696 = (J.T(J.Get(isl_693, N.far, ref S[1138])) ? 0.45d : 1d);
double NR_697 = Lib.Max(6d, Lib.Round((((J.N(J.Get(isl_693, N.R, ref S[1139])) * J.N(S_695)) * 0.95d) * fine_696)));
NS_698 = Lib.Max(20d, Lib.Round((((J.N(J.Get(isl_693, N.R, ref S[1140])) * J.N(S_695)) * 2.6d) * fine_696)));
Val grow_699 = J.A();
pos_700 = J.A();
Val col_701 = J.A();
Val idx_702 = J.A();
_ = J.M(pos_700, N.push, ref S[1141], 0d, localH_127(isl_693, 0d, 0d), 0d);
Val s0_703 = surface_148(isl_693, 0d, 0d);
_ = J.M(grow_699, N.push, ref S[1142], J.Get(s0_703, N.grow, ref S[1143]));
_ = J.M(col_701, N.push, ref S[1144], J.Get(J.Get(s0_703, N.color, ref S[1145]), N.r, ref S[1146]), J.Get(J.Get(s0_703, N.color, ref S[1147]), N.g, ref S[1148]), J.Get(J.Get(s0_703, N.color, ref S[1149]), N.b, ref S[1150]));
{ double i_715 = 1d;
for (; (i_715 <= NR_697); i_715++) { { { double j_716 = 0d;
for (; (j_716 < NS_698); j_716++) { { double a_717 = (((j_716 / NS_698) * Math.PI) * 2d);
double r_718 = ((i_715 / NR_697) * edgeR_126(isl_693, a_717));
double lx_719 = (Lib.Cos(a_717) * r_718);
double lz_720 = (Lib.Sin(a_717) * r_718);
_ = J.M(pos_700, N.push, ref S[1151], (lx_719 * J.N(S_695)), localH_127(isl_693, lx_719, lz_720), (lz_720 * J.N(S_695)));
Val s_721 = surface_148(isl_693, lx_719, lz_720);
_ = J.M(grow_699, N.push, ref S[1152], J.Get(s_721, N.grow, ref S[1153]));
_ = J.M(col_701, N.push, ref S[1154], J.Get(J.Get(s_721, N.color, ref S[1155]), N.r, ref S[1156]), J.Get(J.Get(s_721, N.color, ref S[1157]), N.g, ref S[1158]), J.Get(J.Get(s_721, N.color, ref S[1159]), N.b, ref S[1160]));
} } }
} } }
_ = J.Set(isl_693, N.field, ref S[1161], J.O(L58, NR_697, NS_698, Lib.Float32Array_from(J.O(L44, J.Len(grow_699)), J.F2((_149, __722, i_723) => J.At(pos_700, ((J.N(i_723) * 3d) + 1d)))), Lib.Float32Array_from(col_701), Lib.Float32Array_from(grow_699)));
double vi_704(double i_724, double j_725) => ((1d + ((i_724 - 1d) * NS_698)) + (j_725 % NS_698));
{ double j_726 = 0d;
for (; (j_726 < NS_698); j_726++) { { _ = J.M(idx_702, N.push, ref S[1162], 0d, vi_704(1d, (j_726 + 1d)), vi_704(1d, j_726));
} } }
{ double i_727 = 1d;
for (; (i_727 < NR_697); i_727++) { { { double j_728 = 0d;
for (; (j_728 < NS_698); j_728++) { { _ = J.M(idx_702, N.push, ref S[1163], vi_704(i_727, j_728), vi_704(i_727, (j_728 + 1d)), vi_704((i_727 + 1d), j_728), vi_704(i_727, (j_728 + 1d)), vi_704((i_727 + 1d), (j_728 + 1d)), vi_704((i_727 + 1d), j_728));
} } }
} } }
Val top_705 = (Val)new Three.BufferGeometry();
_ = J.M(top_705, N.setAttribute, ref S[1164], "position", (Val)new Three.Float32BufferAttribute(pos_700, 3d));
_ = J.M(top_705, N.setAttribute, ref S[1165], "color", (Val)new Three.Float32BufferAttribute(col_701, 3d));
_ = J.M(top_705, N.setIndex, ref S[1166], idx_702);
_ = J.M(top_705, N.computeVertexNormals, ref S[1167]);
Val topMesh_706 = (Val)new Three.Mesh(top_705, M_shaders.patchGround_22((J.Eq(J.Get(isl_693, N.pal, ref S[1168]), (Val)("year")) ? M_shaders.patchSeason_7((Val)new Three.MeshLambertMaterial(J.O(L59, true))) : (Val)new Three.MeshLambertMaterial(J.O(L59, true))), J.GetK(GROUND_OF_150, J.Get(isl_693, N.pal, ref S[1169]))));
_ = J.Set(topMesh_706, N.receiveShadow, ref S[1170], true);
double NU_707 = Lib.Max(5d, Lib.Round((J.Gn(isl_693, N.depth, ref S[1171]) / 3d)));
Val up_708 = J.A();
Val uc_709 = J.A();
Val ui_710 = J.A();
Val rnd_711 = rng_19((J.N(J.Get(isl_693, N.seed, ref S[1172])) * 77d));
{ double k_729 = 0d;
for (; (k_729 <= NU_707); k_729++) { { { double j_730 = 0d;
for (; (j_730 < NS_698); j_730++) { { double a_731 = (((j_730 / NS_698) * Math.PI) * 2d);
double t_732 = (k_729 / NU_707);
double R_733 = edgeR_126(isl_693, a_731);
double jit_734 = ((k_729 == 0d) ? 0d : ((fbm_25(J.N(J.Add((Val)(((Lib.Cos(a_731) * 3d) + (k_729 * 1.7d))), J.Get(isl_693, N.seed, ref S[1173]))), ((Lib.Sin(a_731) * 3d) + (k_729 * 0.9d))) - 0.5d) * 0.5d));
double rr_735 = ((R_733 * (1d - (Lib.Pow(t_732, 1.35d) * 0.97d))) * (1d + (jit_734 * (0.4d + t_732))));
double lx_736 = (Lib.Cos(a_731) * rr_735);
double lz_737 = (Lib.Sin(a_731) * rr_735);
double ex_738 = (Lib.Cos(a_731) * R_733);
double ez_739 = (Lib.Sin(a_731) * R_733);
double y_740 = ((localH_127(isl_693, ex_738, ez_739) - (((J.Gn(isl_693, N.depth, ref S[1174]) * ((J.N(S_695) > 1d) ? 1.3d : 1d)) * Lib.Pow(t_732, 0.8d)) * (1d + (jit_734 * 0.5d)))) - ((k_729 == 0d) ? 0d : 0.2d));
_ = J.M(up_708, N.push, ref S[1175], (lx_736 * J.N(S_695)), y_740, (lz_737 * J.N(S_695)));
double band_741 = ((Lib.Sin(((y_740 * 0.9d) + (jit_734 * 4d))) * 0.5d) + 0.5d);
Val c_742 = ((k_729 == 0d) ? J.M(J.Get(surface_148(isl_693, (ex_738 * 0.99d), (ez_739 * 0.99d)), N.color, ref S[1176]), N.clone, ref S[1177]) : J.M(J.M(J.M(J.Get(PAL_145, N.rockWarm, ref S[1178]), N.clone, ref S[1179]), N.lerp, ref S[1180], J.Get(PAL_145, N.rock, ref S[1181]), band_741), N.lerp, ref S[1182], J.Get(PAL_145, N.rockDark, ref S[1183]), (sstep_27(0.15d, 1d, t_732) * 0.85d)));
if ((k_729 == 1d)) { _ = J.M(c_742, N.lerp, ref S[1184], J.Get(PAL_145, N.rockWarm, ref S[1185]), 0.5d);
}
if (J.Eq(J.Get(isl_693, N.pal, ref S[1186]), (Val)("cinder"))) { _ = J.M(J.M(c_742, N.lerp, ref S[1187], J.Get(PAL_145, N.basaltDark, ref S[1188]), 0.7d), N.lerp, ref S[1189], J.Get(PAL_145, N.glass, ref S[1190]), (band_741 * 0.25d));
}
if (J.Eq(J.Get(isl_693, N.pal, ref S[1191]), (Val)("clock"))) { _ = J.M(J.M(c_742, N.lerp, ref S[1192], J.Get(PAL_145, N.bark, ref S[1193]), 0.6d), N.lerp, ref S[1194], J.Get(PAL_145, N.mossDark, ref S[1195]), ((k_729 <= 1d) ? 0.5d : 0d));
}
if (J.Eq(J.Get(isl_693, N.pal, ref S[1196]), (Val)("rime"))) { _ = J.M(J.M(c_742, N.lerp, ref S[1197], J.Get(PAL_145, N.iceRock, ref S[1198]), 0.65d), N.lerp, ref S[1199], J.Get(PAL_145, N.snowShade, ref S[1200]), (band_741 * 0.2d));
if ((k_729 <= 1d)) { _ = J.M(c_742, N.lerp, ref S[1201], J.Get(PAL_145, N.snow, ref S[1202]), 0.6d);
}
}
if (J.Eq(J.Get(isl_693, N.pal, ref S[1203]), (Val)("dune"))) { _ = J.M(c_742, N.lerp, ref S[1204], J.Get(PAL_145, N.sandDark, ref S[1205]), 0.5d);
}
if (J.Eq(J.Get(isl_693, N.pal, ref S[1206]), (Val)("moon"))) { _ = J.M(c_742, N.lerp, ref S[1207], J.Get(PAL_145, N.moonDark, ref S[1208]), 0.6d);
}
if (J.Eq(J.Get(isl_693, N.pal, ref S[1209]), (Val)("storm"))) { _ = J.M(c_742, N.lerp, ref S[1210], J.Get(PAL_145, N.slateDark, ref S[1211]), 0.6d);
}
if (J.Eq(J.Get(isl_693, N.pal, ref S[1212]), (Val)("prism"))) { _ = J.M(c_742, N.lerp, ref S[1213], J.Get(PAL_145, N.amethystD, ref S[1214]), 0.6d);
}
if (J.Eq(J.Get(isl_693, N.pal, ref S[1215]), (Val)("cap"))) { _ = J.M(c_742, N.lerp, ref S[1216], J.Get(PAL_145, N.capDark, ref S[1217]), 0.6d);
}
if (J.Eq(J.Get(isl_693, N.pal, ref S[1218]), (Val)("bub"))) { _ = J.M(c_742, N.lerp, ref S[1219], J.Get(PAL_145, N.bubTeal, ref S[1220]), 0.6d);
}
if (J.Eq(J.Get(isl_693, N.pal, ref S[1221]), (Val)("roll"))) { _ = J.M(J.M(c_742, N.lerp, ref S[1222], J.Get(PAL_145, N.rollRock, ref S[1223]), 0.6d), N.lerp, ref S[1224], J.Get(PAL_145, N.rollDark, ref S[1225]), ((k_729 <= 1d) ? 0.3d : 0d));
}
if (J.Eq(J.Get(isl_693, N.pal, ref S[1226]), (Val)("gliss"))) { _ = J.M(J.M(c_742, N.lerp, ref S[1227], J.Get(PAL_145, N.glissRock, ref S[1228]), 0.6d), N.lerp, ref S[1229], J.Get(PAL_145, N.glissShade, ref S[1230]), ((k_729 <= 1d) ? 0.4d : 0d));
}
if (J.Eq(J.Get(isl_693, N.pal, ref S[1231]), (Val)("mum"))) { _ = J.M(J.M(c_742, N.lerp, ref S[1232], J.Get(PAL_145, N.mumFlag, ref S[1233]), 0.6d), N.lerp, ref S[1234], J.Get(PAL_145, N.mumDark, ref S[1235]), ((k_729 <= 1d) ? 0.3d : 0d));
}
if (J.Eq(J.Get(isl_693, N.pal, ref S[1236]), (Val)("span"))) { _ = J.M(J.M(c_742, N.lerp, ref S[1237], J.Get(PAL_145, N.spanStone, ref S[1238]), 0.6d), N.lerp, ref S[1239], J.Get(PAL_145, N.spanDark, ref S[1240]), ((k_729 <= 1d) ? 0.3d : 0d));
}
if (J.Eq(J.Get(isl_693, N.pal, ref S[1241]), (Val)("sway"))) { _ = J.M(J.M(c_742, N.lerp, ref S[1242], J.Get(PAL_145, N.swayLoam, ref S[1243]), 0.6d), N.lerp, ref S[1244], J.Get(PAL_145, N.swayDark, ref S[1245]), ((k_729 <= 1d) ? 0.3d : 0d));
}
if (J.Eq(J.Get(isl_693, N.pal, ref S[1246]), (Val)("slip"))) { _ = J.M(J.M(c_742, N.lerp, ref S[1247], J.Get(PAL_145, N.slipClay, ref S[1248]), 0.6d), N.lerp, ref S[1249], J.Get(PAL_145, N.slipDark, ref S[1250]), ((k_729 <= 1d) ? 0.3d : 0d));
}
if (J.Eq(J.Get(isl_693, N.pal, ref S[1251]), (Val)("lode"))) { _ = J.M(J.M(c_742, N.lerp, ref S[1252], J.Get(PAL_145, N.lodeSlate, ref S[1253]), 0.6d), N.lerp, ref S[1254], J.Get(PAL_145, N.lodeDark, ref S[1255]), ((k_729 <= 1d) ? 0.3d : 0d));
}
if (J.Eq(J.Get(isl_693, N.pal, ref S[1256]), (Val)("trun"))) { _ = J.M(J.M(c_742, N.lerp, ref S[1257], J.Get(PAL_145, N.trunRust, ref S[1258]), 0.55d), N.lerp, ref S[1259], J.Get(PAL_145, N.trunDark, ref S[1260]), ((k_729 <= 1d) ? 0.3d : 0d));
}
if (J.Eq(J.Get(isl_693, N.pal, ref S[1261]), (Val)("wool"))) { _ = J.M(J.M(c_742, N.lerp, ref S[1262], J.Get(PAL_145, N.woolStone, ref S[1263]), 0.6d), N.lerp, ref S[1264], J.Get(PAL_145, N.woolDark, ref S[1265]), ((k_729 <= 1d) ? 0.3d : 0d));
}
if (J.Eq(J.Get(isl_693, N.pal, ref S[1266]), (Val)("weir"))) { _ = J.M(J.M(c_742, N.lerp, ref S[1267], J.Get(PAL_145, N.weirStone, ref S[1268]), 0.6d), N.lerp, ref S[1269], J.Get(PAL_145, N.weirDark, ref S[1270]), ((k_729 <= 1d) ? 0.3d : 0d));
}
if (J.Eq(J.Get(isl_693, N.pal, ref S[1271]), (Val)("tind"))) { _ = J.M(J.M(c_742, N.lerp, ref S[1272], J.Get(PAL_145, N.tindRock, ref S[1273]), 0.55d), N.lerp, ref S[1274], J.Get(PAL_145, N.tindDark, ref S[1275]), ((k_729 <= 1d) ? 0.35d : 0d));
}
if (J.Eq(J.Get(isl_693, N.pal, ref S[1276]), (Val)("year"))) { _ = J.M(J.M(c_742, N.lerp, ref S[1277], J.Get(PAL_145, N.yearStone, ref S[1278]), 0.55d), N.lerp, ref S[1279], J.Get(PAL_145, N.yearDark, ref S[1280]), ((k_729 <= 1d) ? 0.35d : 0d));
}
if (J.Eq(J.Get(isl_693, N.pal, ref S[1281]), (Val)("ring"))) { _ = J.M(J.M(c_742, N.lerp, ref S[1282], J.Get(PAL_145, N.ringStone, ref S[1283]), 0.55d), N.lerp, ref S[1284], J.Get(PAL_145, N.ringDark, ref S[1285]), ((k_729 <= 1d) ? 0.35d : 0d));
}
if (J.Eq(J.Get(isl_693, N.pal, ref S[1286]), (Val)("tee"))) { _ = J.M(J.M(c_742, N.lerp, ref S[1287], J.Get(PAL_145, N.teeClay, ref S[1288]), 0.5d), N.lerp, ref S[1289], J.Get(PAL_145, N.teeDark, ref S[1290]), ((k_729 <= 1d) ? 0.3d : 0d));
}
if (J.Eq(J.Get(isl_693, N.pal, ref S[1291]), (Val)("echo"))) { _ = J.M(J.M(c_742, N.lerp, ref S[1292], J.Get(PAL_145, N.sageD, ref S[1293]), 0.5d), N.lerp, ref S[1294], J.Get(PAL_145, N.mistStone, ref S[1295]), ((k_729 <= 1d) ? 0.3d : 0d));
}
if (J.Eq(J.Get(isl_693, N.pal, ref S[1296]), (Val)("bloom"))) { _ = J.M(J.M(c_742, N.lerp, ref S[1297], J.Get(PAL_145, N.earth, ref S[1298]), 0.4d), N.lerp, ref S[1299], J.Get(PAL_145, N.jungle, ref S[1300]), ((k_729 <= 1d) ? 0.5d : 0d));
}
if (J.Eq(J.Get(isl_693, N.pal, ref S[1301]), (Val)("sun"))) { _ = J.M(J.M(c_742, N.lerp, ref S[1302], J.Get(PAL_145, N.sunVein, ref S[1303]), 0.45d), N.lerp, ref S[1304], J.Get(PAL_145, N.sunStone, ref S[1305]), ((k_729 <= 1d) ? 0.6d : 0d));
}
if (J.Eq(J.Get(isl_693, N.pal, ref S[1306]), (Val)("tide"))) { _ = J.M(J.M(c_742, N.lerp, ref S[1307], J.Get(PAL_145, N.shoreRock, ref S[1308]), 0.6d), N.lerp, ref S[1309], J.Get(PAL_145, N.sand, ref S[1310]), ((k_729 <= 1d) ? 0.4d : 0d));
}
_ = J.M(uc_709, N.push, ref S[1311], J.Get(c_742, N.r, ref S[1312]), J.Get(c_742, N.g, ref S[1313]), J.Get(c_742, N.b, ref S[1314]));
_ = J.C(rnd_711);
} } }
} } }
double uv_712(double k_743, double j_744) => ((k_743 * NS_698) + (j_744 % NS_698));
{ double k_745 = 0d;
for (; (k_745 < NU_707); k_745++) { { { double j_746 = 0d;
for (; (j_746 < NS_698); j_746++) { { _ = J.M(ui_710, N.push, ref S[1315], uv_712(k_745, j_746), uv_712((k_745 + 1d), j_746), uv_712(k_745, (j_746 + 1d)), uv_712(k_745, (j_746 + 1d)), uv_712((k_745 + 1d), j_746), uv_712((k_745 + 1d), (j_746 + 1d)));
} } }
} } }
Val under_713 = (Val)new Three.BufferGeometry();
_ = J.M(under_713, N.setAttribute, ref S[1316], "position", (Val)new Three.Float32BufferAttribute(up_708, 3d));
_ = J.M(under_713, N.setAttribute, ref S[1317], "color", (Val)new Three.Float32BufferAttribute(uc_709, 3d));
_ = J.M(under_713, N.setIndex, ref S[1318], ui_710);
if (!J.T(J.Get(isl_693, N.pal, ref S[1319]))) { _ = (under_713 = J.M(under_713, N.toNonIndexed, ref S[1320]));
}
_ = J.M(under_713, N.computeVertexNormals, ref S[1321]);
Val underMesh_714 = (Val)new Three.Mesh(under_713, M_shaders.patchRock_23((Val)new Three.MeshLambertMaterial(J.O(L60, true, !J.T(J.Get(isl_693, N.pal, ref S[1322])))), !!J.T(J.Get(isl_693, N.pal, ref S[1323])), false));
_ = J.Set(underMesh_714, N.castShadow, ref S[1324], false);
_ = J.Set(underMesh_714, N.receiveShadow, ref S[1325], true);
_ = J.M(grp_694, N.add, ref S[1326], topMesh_706, underMesh_714);
_ = J.M(J.Get(grp_694, N.position, ref S[1327]), N.set, ref S[1328], J.Get(isl_693, N.cx, ref S[1329]), J.Get(isl_693, N.cy, ref S[1330]), J.Get(isl_693, N.cz, ref S[1331]));
_ = J.Set(J.Get(grp_694, N.userData, ref S[1334]), N.isle, ref S[1335], J.Get(isl_693, N.id, ref S[1333]));
_ = J.Set(J.Get(topMesh_706, N.userData, ref S[1337]), N.top, ref S[1338], true);
return grp_694;
}
public static Val instanced_153(Val scene_747, Val model_748, Val mats_749, bool shadow_750) { Val out_751 = default(Val);
_ = J.M(model_748, N.updateMatrixWorld, ref S[1339], true);
out_751 = J.A();
_ = J.M(model_748, N.traverse, ref S[1340], J.F1((_153, o_752) => { Val im_753 = default(Val);
Val m_754 = default(Val);
if (!J.T(J.Get(o_752, N.isMesh, ref S[1341]))) { return default(Val);
}
im_753 = (Val)new Three.InstancedMesh(J.Get(o_752, N.geometry, ref S[1342]), M_shaders.patchLit_16(J.Get(o_752, N.material, ref S[1343])), J.Len(mats_749));
m_754 = (Val)new Three.Matrix4();
_ = J.M(mats_749, N.forEach, ref S[1344], J.F2((_154, pm_755, i_756) => { _ = J.M(m_754, N.multiplyMatrices, ref S[1345], pm_755, J.Get(o_752, N.matrixWorld, ref S[1346]));
_ = J.M(im_753, N.setMatrixAt, ref S[1347], i_756, m_754);
return default(Val);
}));
_ = J.Set(im_753, N.castShadow, ref S[1348], shadow_750);
_ = J.Set(im_753, N.receiveShadow, ref S[1349], true);
_ = J.Set(im_753, N.frustumCulled, ref S[1350], false);
_ = J.M(scene_747, N.add, ref S[1351], im_753);
_ = J.M(out_751, N.push, ref S[1352], im_753);
return default(Val);
}));
return out_751;
}
public static Val placeModel_154(Val scene_757, Val model_758, Val pos_759, double scale_760, double rotY_761, bool shadow_762) { Val o_763 = J.M(model_758, N.clone, ref S[1353], true);
_ = M_shaders.patchTree_26(o_763);
_ = J.M(J.Get(o_763, N.position, ref S[1354]), N.copy, ref S[1355], pos_759);
_ = J.M(J.Get(o_763, N.scale, ref S[1356]), N.setScalar, ref S[1357], scale_760);
_ = J.Set(J.Get(o_763, N.rotation, ref S[1359]), N.y, ref S[1360], rotY_761);
_ = J.M(o_763, N.traverse, ref S[1361], J.F1((_156, c_764) => { if (J.T(J.Get(c_764, N.isMesh, ref S[1362]))) { _ = J.Set(c_764, N.castShadow, ref S[1363], shadow_762);
_ = J.Set(c_764, N.receiveShadow, ref S[1364], true);
}
return default(Val);
}));
_ = J.M(scene_757, N.add, ref S[1365], o_763);
return o_763;
}
public static Val placeProp_155(Val scene_765, Val model_766, string id_767, double lx_768, double lz_769, double s_770, double ry_771, double cr_772) { Val p_773 = P_134((Val)(id_767), lx_768, lz_769, (-0.05d));
Val o_774 = placeModel_154(scene_765, model_766, p_773, s_770, ry_771, true);
if (J.T(cr_772)) { _ = J.M(colliders_141, N.push, ref S[1366], J.O(L61, J.X(p_773, ref S[1367]), J.Z(p_773, ref S[1368]), cr_772, (J.Yn(p_773, ref S[1369]) + 6d)));
}
return o_774;
}
public static Val fieldAt_158(Val isl_775, Val k_776, Val ang_777) { Val NS_779 = default(Val);
Val t53 = J.Get(isl_775, N.field, ref S[1370]);
Val NR_778 = J.Get(t53, N.NR, ref S[1371]);
NS_779 = J.Get(t53, N.NS, ref S[1372]);
Val y_780 = J.Get(t53, N.y, ref S[1373]);
Val col_781 = J.Get(t53, N.col, ref S[1374]);
Val grow_782 = J.Get(t53, N.grow, ref S[1375]);
double fi_783 = Lib.Min((J.N(NR_778) - 0.001d), (J.N(k_776) * J.N(NR_778)));
double fj_784 = ((J.N(ang_777) / 6.283185307d) * J.N(NS_779));
double i_785 = Math.Floor(fi_783);
double j_786 = Math.Floor(fj_784);
double u_787 = (fi_783 - i_785);
double v_788 = (fj_784 - j_786);
double at_789(double a_792, double b_793) => ((a_792 == 0d) ? 0d : ((1d + ((a_792 - 1d) * J.N(NS_779))) + (b_793 % J.N(NS_779))));
Val p_790 = J.A(at_789(i_785, j_786), at_789(i_785, (j_786 + 1d)), at_789((i_785 + 1d), j_786), at_789((i_785 + 1d), (j_786 + 1d)));
Val w_791 = J.A(((1d - u_787) * (1d - v_788)), ((1d - u_787) * v_788), (u_787 * (1d - v_788)), (u_787 * v_788));
_ = J.Set(FA_157, N.y, ref S[1380], J.Set(FA_157, N.r, ref S[1379], J.Set(FA_157, N.g, ref S[1378], J.Set(FA_157, N.b, ref S[1377], J.Set(FA_157, N.grow, ref S[1376], 0d)))));
{ double q_794 = 0d;
for (; (q_794 < 4d); q_794++) { { Val n_795 = J.At(p_790, q_794);
Val m_796 = J.At(w_791, q_794);
_ = J.Set(FA_157, N.y, ref S[1382], (J.Yn(FA_157, ref S[1381]) + (J.N(J.GetK(y_780, n_795)) * J.N(m_796))));
_ = J.Set(FA_157, N.grow, ref S[1384], J.Add(J.Get(FA_157, N.grow, ref S[1383]), (Val)((J.N(J.GetK(grow_782, n_795)) * J.N(m_796)))));
_ = J.Set(FA_157, N.r, ref S[1386], (J.Gn(FA_157, N.r, ref S[1385]) + (J.N(J.At(col_781, (J.N(n_795) * 3d))) * J.N(m_796))));
_ = J.Set(FA_157, N.g, ref S[1388], J.Add(J.Get(FA_157, N.g, ref S[1387]), (Val)((J.N(J.At(col_781, ((J.N(n_795) * 3d) + 1d))) * J.N(m_796)))));
_ = J.Set(FA_157, N.b, ref S[1390], J.Add(J.Get(FA_157, N.b, ref S[1389]), (Val)((J.N(J.At(col_781, ((J.N(n_795) * 3d) + 2d))) * J.N(m_796)))));
} } }
return FA_157;
}
public static Val worldKey_159(Val l_797) { if (!J.T(l_797)) { return (Val)("wisp");
}
if (J.Eq(l_797, (Val)("sun"))) { return (Val)("sun");
}
if (J.T(J.M(l_797, N.startsWith, ref S[1391], "road-"))) { _ = (l_797 = J.M(l_797, N.slice, ref S[1392], 5d));
}
return (J.T(J.M(CINDER_ISLES_34, N.includes, ref S[1393], l_797)) ? (Val)("cinder") : (J.T(J.M(SOLO_64, N.includes, ref S[1394], l_797)) ? l_797 : (Val)("wisp")));
}
public static Val groundJobs_160(Val w_798) { return J.M((J.T(out Val t54, J.Get(world_156, N.grounds, ref S[1395])) ? t54 : J.A()), N.filter, ref S[1396], J.F1((_162, q_799) => (Val)((!J.T(J.Get(q_799, N.done, ref S[1397])) && J.Eq(J.Get(q_799, N.w, ref S[1398]), w_798)))));
}
public static Val makeGround_161(Val q_800) { _ = J.Set(q_800, N.done, ref S[1399], true);
_ = buildIsland_152(J.Get(q_800, N.isl, ref S[1400]), J.Get(q_800, N.grp, ref S[1401]));
return default(Val);
}
public static bool growOne_162(Val w_801) { Val jobs_802 = J.Get(world_156, N.grassJobs, ref S[1402]);
double bi_803 = J.N(J.M(jobs_802, N.findIndex, ref S[1403], J.F1((_165, j_810) => (Val)(J.Eq(J.Get(j_810, N.w, ref S[1404]), w_801)))));
if ((bi_803 < 0d)) { return false;
}
Val j_804 = J.At(jobs_802, bi_803);
Val isl_805 = J.Get(j_804, N.isl, ref S[1405]);
Val R_806 = J.Get(j_804, N.R, ref S[1406]);
Val S_807 = J.Get(j_804, N.S, ref S[1407]);
Val squares_808 = Lib.Quick_grow(j_804, isl_805, world_156, 26d);
Val gm_809 = M_shaders.makeGrass_35(squares_808, J.Get(world_156, N.quality, ref S[1408]));
_ = J.Set(gm_809, N.userData, ref S[1414], J.O(L62, J.Get(isl_805, N.cx, ref S[1409]), J.Get(isl_805, N.cz, ref S[1410]), (J.N(J.Get(isl_805, N.R, ref S[1411])) * J.N(S_807)), J.Get(isl_805, N.id, ref S[1412]), J.GetK(J.A(J.A(16d, 62d, 0.22d), J.A(24d, 90d, 0.35d), J.A(40d, 130d, 0.6d)), J.Get(world_156, N.quality, ref S[1413]))));
if (J.Eq(J.Get(isl_805, N.pal, ref S[1415]), (Val)("year"))) { _ = J.Set(J.Get(J.Get(J.Get(gm_809, N.material, ref S[1419]), N.uniforms, ref S[1420]), N.uSeasonOn, ref S[1421]), N.value, ref S[1422], 1d);
}
if (J.Eq(J.Get(isl_805, N.id, ref S[1423]), (Val)("main"))) { _ = J.Set(J.Get(J.Get(J.Get(gm_809, N.material, ref S[1427]), N.uniforms, ref S[1428]), N.uGold, ref S[1429]), N.value, ref S[1430], 1d);
}
_ = J.M(J.Get(world_156, N.scene, ref S[1431]), N.add, ref S[1432], gm_809);
_ = J.M(J.Get(world_156, N.grassMeshes, ref S[1433]), N.push, ref S[1434], gm_809);
if (J.NN(out Val t58, J.Get(world_156, N.onGrass, ref S[1435]))) { _ = J.CS(t58, world_156, gm_809); }
_ = J.M(jobs_802, N.splice, ref S[1436], bi_803, 1d);
_ = J.Set(J.Get(gm_809, N.userData, ref S[1438]), N.job, ref S[1439], j_804);
_ = J.Set(j_804, N.blades, ref S[1440], Val.Null);
return true;
}
public static Val mowFar_163(Val pos_811) { if (J.T(J.Get(world_156, N.hold, ref S[1441]))) { return default(Val);
}
{ double i_812 = (J.Len(J.Get(world_156, N.grassMeshes, ref S[1442])) - 1d);
for (; (i_812 >= 0d); i_812--) { { Val gm_813 = J.At(J.Get(world_156, N.grassMeshes, ref S[1443]), i_812);
Val j_814 = J.Get(J.Get(gm_813, N.userData, ref S[1444]), N.job, ref S[1445]);
if ((Lib.Hypot((J.Xn(pos_811, ref S[1454]) - J.Xn(J.Get(gm_813, N.userData, ref S[1455]), ref S[1456])), (J.Zn(pos_811, ref S[1457]) - J.Zn(J.Get(gm_813, N.userData, ref S[1458]), ref S[1459]))) < J.N(J.Add((Val)(1500d), J.Get(J.Get(gm_813, N.userData, ref S[1460]), N.R, ref S[1461]))))) { continue;
}
_ = J.M(J.Get(world_156, N.scene, ref S[1462]), N.remove, ref S[1463], gm_813);
{ Arr t60 = J.It(J.Get(gm_813, N.children, ref S[1464])); for (int it60 = 0; it60 < t60.n; it60++) { Val c_815 = t60.a[it60];
{ _ = J.M(J.Get(c_815, N.geometry, ref S[1465]), N.dispose, ref S[1466]);
} } }
_ = J.M(J.Get(gm_813, N.material, ref S[1467]), N.dispose, ref S[1468]);
_ = J.M(J.Get(world_156, N.grassMeshes, ref S[1469]), N.splice, ref S[1470], i_812, 1d);
_ = J.Set(j_814, N.n, ref S[1471], 0d);
_ = J.Set(j_814, N.R, ref S[1474], rng_19((555d + (J.N(J.Get(J.Get(j_814, N.isl, ref S[1472]), N.seed, ref S[1473])) * 7919d))));
_ = J.M(J.Get(world_156, N.grassJobs, ref S[1475]), N.push, ref S[1476], j_814);
} } }
return default(Val);
}
public static Val buildWorld_164(Val scene_816, Val assets_817, double quality_818) { Val R_819 = default(Val);
Val spots_821 = default(Val);
Val keepClear_825 = default(Val);
Val lh_852 = default(Val);
Val wm_864 = default(Val);
R_819 = rng_19(1234d);
_ = J.Set(world_156, N.grounds, ref S[1480], J.M(ISLANDS_116, N.map, ref S[1477], J.F1((_168, isl_865) => { Val grp_866 = (Val)new Three.Group();
_ = J.M(scene_816, N.add, ref S[1478], grp_866);
return J.O(L63, isl_865, grp_866, worldKey_159(LEVEL_OF_120(J.Get(isl_865, N.id, ref S[1479]))), false);
})));
Val far_820 = J.A(J.O(L64, "far1", (-60d), 26d, (-470d), 110d, 70d, 11d, 0.1d, 1d, J.A(), J.F2((_169, x_867, z_868) => (Val)((((34d * g_26(J.N(J.Add(x_867, (Val)(20d))), J.N(z_868), 30d)) + (22d * g_26((J.N(x_867) - 40d), J.N(J.Add(z_868, (Val)(20d))), 22d))) + ((fbm_25((J.N(x_867) * 0.03d), (J.N(z_868) * 0.03d)) - 0.5d) * 8d))))), J.O(L64, "far2", 390d, (-8d), (-330d), 60d, 44d, 12d, 0.11d, 1d, J.A(), J.F2((_170, x_869, z_870) => (Val)(((26d * g_26(J.N(x_869), J.N(z_870), 18d)) + ((fbm_25((J.N(x_869) * 0.04d), (J.N(z_870) * 0.04d)) - 0.5d) * 6d))))), J.O(L64, "far3", (-300d), 40d, (-140d), 44d, 36d, 13d, 0.12d, 1d, J.A(), J.F2((_171, x_871, z_872) => (Val)(((15d * g_26(J.N(J.Add(x_871, (Val)(8d))), J.N(z_872), 12d)) + ((fbm_25((J.N(x_871) * 0.05d), (J.N(z_872) * 0.05d)) - 0.5d) * 5d))))), J.O(L64, "far4", 175d, 60d, 300d, 36d, 30d, 14d, 0.12d, 1d, J.A(), J.F2((_172, x_873, z_874) => (Val)((10d * g_26(J.N(x_873), J.N(z_874), 10d))))));
{ Arr t61 = J.It(far_820); for (int it61 = 0; it61 < t61.n; it61++) { Val f_875 = t61.a[it61];
{ _ = J.M(scene_816, N.add, ref S[1481], buildIsland_152((Val)J.O0().Spread(f_875).Put(N.far, true), default(Val)));
} } }
{ double i_876 = 0d;
for (; (i_876 < 14d); i_876++) { { double cxx_879 = default(double);
double czz_880 = default(double);
double a_877 = (J.N(J.C(R_819)) * 6.28d);
double d_878 = (70d + (J.N(J.C(R_819)) * 220d));
cxx_879 = (Lib.Cos(a_877) * d_878);
czz_880 = ((-88d) + (Lib.Sin(a_877) * d_878));
Val near_881 = (J.T(out Val t62, J.M(ISLANDS_116, N.some, ref S[1482], J.F1((_173, isl_882) => (Val)((Lib.Hypot((cxx_879 - J.Gn(isl_882, N.cx, ref S[1487])), (czz_880 - J.Gn(isl_882, N.cz, ref S[1488]))) < (((J.N(J.Get(isl_882, N.R, ref S[1489])) * J.N((J.T(out Val t64, J.Get(isl_882, N.S, ref S[1490])) ? t64 : (Val)(1d)))) * 1.2d) + 14d)))))) ? t62 : J.M(LANES_139, N.some, ref S[1491], J.F1((_174, p174_0) => { Val p_883 = J.At(p174_0, 0d);
Val q_884 = J.At(p174_0, 1d);
return (Val)((segDist_140(cxx_879, czz_880, p_883, q_884) < 30d)); })));
if (J.T(near_881)) { _ = J.C(R_819);
_ = J.C(R_819);
_ = J.C(R_819);
continue;
}
_ = J.M(scene_816, N.add, ref S[1492], buildIsland_152(J.O(L64, ("crumb" + J.S(i_876)), (Lib.Cos(a_877) * d_878), ((-10d) + (J.N(J.C(R_819)) * 50d)), czz_880, (2d + (J.N(J.C(R_819)) * 5d)), (4d + (J.N(J.C(R_819)) * 7d)), (20d + i_876), 0.14d, 1d, J.A(), J.F0((_175) => (Val)(0d))), default(Val)));
} } }
spots_821 = (Val)J.O0();
Val TS_822(Val id_885) => (J.NN(out Val t66, J.GetK(spots_821, J.Tmp(out Val t65, LEVEL_OF_120(id_885)))) ? t66 : (Val)J.SetK(spots_821, t65, J.O(L65, J.A(), J.A(), J.A(J.A(), J.A(), J.A(), J.A(), J.A()))));
Val RS_823(string id_886) => J.Get(TS_822((Val)(id_886)), N.rocks, ref S[1493]);
Val M_824(Val p_887, Val s_888, Val ry_889, double sy_890) => J.M((Val)new Three.Matrix4(), N.compose, ref S[1494], p_887, J.M((Val)new Three.Quaternion(), N.setFromAxisAngle, ref S[1495], (Val)new Three.Vector3(0d, 1d, 0d), ry_889), (Val)new Three.Vector3(s_888, (J.N(s_888) * sy_890), s_888));
keepClear_825 = (Val)J.A0().Add(J.A("home", 0d, 0d, 30d)).Add(J.A("main", 0d, 0d, 12d)).Add(J.A("main", 6d, 34d, 6d)).Add(J.A("main", 22d, (-30d), 9d)).Add(J.A("main", (-26d), (-8d), 13d)).Add(J.A("main", J.Get(POND_84, N.lx, ref S[1496]), J.Get(POND_84, N.lz, ref S[1497]), 12d)).Add(J.A("main", (-4d), (-40d), 9d)).Add(J.A("main", 14d, 26d, 9d)).Add(J.A("main", (-14d), 30d, 7d)).Add(J.A("main", 0d, 46d, 8d)).Add(J.A("perch", 0d, 0d, 4d)).Add(J.A("crown", 0d, 0d, 3.5d)).Add(J.A("mist", 0d, 0d, 22d)).Add(J.A("mist", (-41d), 0d, 8d)).Add(J.A("mist", (-24d), 5d, 6d)).Add(J.A("mist", 4d, 28d, 7d)).Add(J.A("mist", 24d, (-22d), 11d)).Add(J.A("mist", 14d, (-27d), 6d)).Add(J.A("mist", (-20d), 26d, 8d)).Add(J.A("ledge", 0d, 0d, 3.5d)).Add(J.A("gale", 0d, 0d, 11d)).Add(J.A("gale", 36d, 0d, 8d)).Add(J.A("gale", (-7d), (-9d), 5d)).Add(J.A("gale", 15d, 15d, 5d)).Add(J.A("gale", 24d, 8d, 7d)).AddAll(J.M(CRESTS_80, N.map, ref S[1498], J.F1((_179, c_891) => J.A("gale", (J.Gn(c_891, N.lx, ref S[1499]) / SC_28), (J.Gn(c_891, N.lz, ref S[1500]) / SC_28), 8d)))).Add(J.A("dusk", 0d, 4d, 9d)).Add(J.A("dusk", 0d, (-38d), 8d)).Add(J.A("dusk", (-26d), (-6d), 7d)).Add(J.A("dusk", 26d, 2d, 10d)).Add(J.A("dusk", 0d, 33d, 8d)).Add(J.A("main", 35d, (-10d), 11d)).Add(J.A("main", (-36d), 16d, 11d)).Add(J.A("main", (-12d), 6d, 5d)).Add(J.A("main", (-36d), (-6d), 9d)).Add(J.A("main", (-26d), 8d, 6d)).Add(J.A("mist", 31d, 12d, 10d)).Add(J.A("mist", 4d, (-36d), 6d)).Add(J.A("mist", (-33d), (-19d), 10d)).Add(J.A("gale", 16d, (-14d), 5d)).Add(J.A("gale", 4d, (-14d), 5d)).Add(J.A("gale", 26d, (-12d), 4d)).Add(J.A("gale", (-24d), (-4d), 6d)).Add(J.A("gale", (-16d), 6d, 5d)).Add(J.A("gale", (-25d), 15d, 13d)).Add(J.A("dusk", (-25d), 27d, 10d)).Add(J.A("dusk", 22d, (-28d), 6d)).Add(J.A("hush", 20d, 11d, 11d)).Add(J.A("hush", (-24d), 8d, 4d)).Add(J.A("hush", (-18d), 18d, 4d)).Add(J.A("hush", (-4d), 26d, 4d)).Add(J.A("hush", 12d, 24d, 4d)).Add(J.A("hush", 26d, (-6d), 4d)).Add(J.A("hush", 14d, (-22d), 4d)).Add(J.A("hush", (-6d), (-26d), 4d)).Add(J.A("hush", (-22d), (-14d), 4d)).Add(J.A("main", (-14d), (-28d), 8d)).Add(J.A("mist", (-12d), (-24d), 11d)).Add(J.A("gale", (-18d), (-22d), 10d)).Add(J.A("dusk", 14d, 12d, 9d)).Add(J.A("main", 16d, (-14d), 10d)).Add(J.A("mist", 18d, 14d, 5d)).Add(J.A("gale", (-6d), 26d, 7d)).Add(J.A("dusk", (-20d), (-26d), 6d)).Add(J.A("dusk", 26d, 18d, 2d)).Add(J.A("dusk", 20d, (-16d), 2d)).Add(J.A("dusk", (-8d), (-26d), 2d)).Add(J.A("dusk", (-30d), (-16d), 2d)).Add(J.A("dusk", (-14d), 4d, 2d)).Add(J.A("hush", 0d, 0d, 10d)).Add(J.A("hush", (-30d), 0d, 8d)).Add(J.A("hush", (-15d), (-3d), 5d)).AddAll(J.M(HUSH_TIERS_81, N.map, ref S[1501], J.F1((_180, t_892) => J.A("hush", (J.Gn(t_892, N.lx, ref S[1502]) / SC_28), (J.Gn(t_892, N.lz, ref S[1503]) / SC_28), 6d))));
Val clear_826(string id_893, double lx_894, double lz_895) => J.M(keepClear_825, N.some, ref S[1504], J.F1((_182, k_896) => (Val)((J.Eq(J.At(k_896, 0d), (Val)(id_893)) && (Lib.Hypot((lx_894 - J.N(J.At(k_896, 1d))), (lz_895 - J.N(J.At(k_896, 2d)))) < J.N(J.At(k_896, 3d)))))));
Val scatterTrees_827(string id_897, double count_898, double minR_899, double maxR_900) { Val isl_901 = J.GetK(byId_118, id_897);
{ double n_902 = 0d;
double tries_903 = 0d;
for (; ((n_902 < count_898) && (tries_903 < (count_898 * 30d))); tries_903++) { { double a_904 = (J.N(J.C(R_819)) * 6.28d);
double r_905 = ((minR_899 + ((maxR_900 - minR_899) * Math.Sqrt(J.N(J.C(R_819))))) * J.N(J.Get(isl_901, N.R, ref S[1505])));
double lx_906 = (Lib.Cos(a_904) * r_905);
double lz_907 = (Lib.Sin(a_904) * r_905);
if ((((r_905 > (edgeR_126(isl_901, a_904) - 2.5d)) || J.T(clear_826(id_897, lx_906, lz_907))) || (distToPaths_146(isl_901, lx_906, lz_907) < 3d))) { continue;
}
if ((fbm_25(((lx_906 * 0.06d) + 40d), (lz_907 * 0.06d)) < 0.47d)) { continue;
}
Val p_908 = P_134((Val)(id_897), lx_906, lz_907, (-0.15d));
double s_909 = (4.2d + (J.N(J.C(R_819)) * 2.6d));
_ = J.M(J.GetK(TS_822((Val)(id_897)), ((J.N(J.C(R_819)) < 0.5d) ? "a" : "b")), N.push, ref S[1506], M_824(p_908, (Val)(s_909), (Val)((J.N(J.C(R_819)) * 6.28d)), (0.9d + (J.N(J.C(R_819)) * 0.35d))));
_ = J.M(colliders_141, N.push, ref S[1507], J.O(L66, J.X(p_908, ref S[1508]), J.Z(p_908, ref S[1509]), 0.5d, (J.Yn(p_908, ref S[1510]) + s_909), (s_909 * 0.27d)));
n_902++;
} } }
return default(Val);
}
_ = scatterTrees_827("main", 170d, 0.12d, 0.95d);
_ = scatterTrees_827("mist", 100d, 0.48d, 0.95d);
_ = scatterTrees_827("hush", 50d, 0.35d, 0.95d);
_ = scatterTrees_827("gale", 58d, 0.3d, 0.95d);
_ = scatterTrees_827("dusk", 130d, 0.15d, 0.96d);
{ Arr t68 = (kept231 ??= J.It(J.A(J.A("home", 9d, 3d, 5.5d), J.A("home", (-11d), 7d, 6.2d), J.A("home", 10d, (-9d), 5d), J.A("perch", 4d, (-3d), 5d), J.A("crown", (-3d), 2.5d, 4.5d), J.A("main", (-8d), 44d, 5.8d), J.A("main", 9d, 45d, 5.4d), J.A("ledge", 3.2d, 2.5d, 4.4d), J.A("mist", (-38d), 8d, 5.6d), J.A("mist", (-37d), (-9d), 5.2d)))); for (int it68 = 0; it68 < t68.n; it68++) { Val id_910 = J.At(t68.a[it68], 0d);
Val lx_911 = J.At(t68.a[it68], 1d);
Val lz_912 = J.At(t68.a[it68], 2d);
Val s_913 = J.At(t68.a[it68], 3d);
{ Val p_914 = P_134(id_910, J.N(lx_911), J.N(lz_912), (-0.15d));
_ = J.M(J.GetK(TS_822(id_910), ((J.N(lx_911) > 0d) ? "a" : "b")), N.push, ref S[1511], M_824(p_914, s_913, lx_911, 1d));
_ = J.M(colliders_141, N.push, ref S[1512], J.O(L66, J.X(p_914, ref S[1513]), J.Z(p_914, ref S[1514]), 0.5d, J.Add(J.Y(p_914, ref S[1515]), s_913), (J.N(s_913) * 0.27d)));
} } }
Val scatterRocks_828(string id_915, double count_916) { Val isl_917 = J.GetK(byId_118, id_915);
{ double n_918 = 0d;
double tries_919 = 0d;
for (; ((n_918 < count_916) && (tries_919 < (count_916 * 20d))); tries_919++) { { double a_920 = (J.N(J.C(R_819)) * 6.28d);
double r_921 = ((Math.Sqrt(J.N(J.C(R_819))) * J.N(J.Get(isl_917, N.R, ref S[1516]))) * 0.93d);
double lx_922 = (Lib.Cos(a_920) * r_921);
double lz_923 = (Lib.Sin(a_920) * r_921);
if (((((((r_921 > (edgeR_126(isl_917, a_920) - 1.5d)) || (distToPaths_146(isl_917, lx_922, lz_923) < 2d)) || ((id_915 == "main") && (Lib.Hypot(lx_922, lz_923) < 9d))) || ((id_915 == "mist") && (Lib.Hypot(lx_922, lz_923) < 5d))) || ((id_915 == "hush") && (Lib.Hypot(lx_922, lz_923) < 9d))) || (((id_915 == "gale") || (id_915 == "dusk")) && (Lib.Hypot(lx_922, (lz_923 - ((id_915 == "dusk") ? 4d : 0d))) < 7d)))) { continue;
}
bool big_924 = (J.N(J.C(R_819)) < 0.22d);
double s_925 = (big_924 ? (9d + (J.N(J.C(R_819)) * 9d)) : (3d + (J.N(J.C(R_819)) * 4d)));
Val p_926 = P_134((Val)(id_915), lx_922, lz_923, (-0.1d));
double kind_927 = Math.Floor((J.N(J.C(R_819)) * 5d));
Val m_928 = M_824(p_926, (Val)(s_925), (Val)((J.N(J.C(R_819)) * 6.28d)), (big_924 ? 1.6d : 1.2d));
if (((id_915 == "home") && ((Lib.Hypot((lx_922 - 6d), (lz_923 + 4d)) < 7.5d) || (big_924 && (Lib.Hypot(lx_922, lz_923) < 13d))))) { n_918++;
continue;
}
_ = J.M(J.At(RS_823(id_915), kind_927), N.push, ref S[1517], m_928);
if (big_924) { _ = J.M(colliders_141, N.push, ref S[1518], J.O(L67, J.X(p_926, ref S[1519]), J.Z(p_926, ref S[1520]), (s_925 * 0.13d), (J.Yn(p_926, ref S[1521]) + (s_925 * 0.11d)), (s_925 * 0.2d), (J.Yn(p_926, ref S[1522]) + (s_925 * 0.3d))));
}
n_918++;
} } }
return default(Val);
}
_ = scatterRocks_828("main", 140d);
_ = scatterRocks_828("home", 10d);
_ = scatterRocks_828("perch", 5d);
_ = scatterRocks_828("crown", 3d);
_ = scatterRocks_828("mist", 95d);
_ = scatterRocks_828("ledge", 3d);
_ = scatterRocks_828("hush", 60d);
_ = scatterRocks_828("gale", 70d);
_ = scatterRocks_828("dusk", 90d);
{ double i_929 = 0d;
for (; (i_929 < 7d); i_929++) { { double a_930 = (((i_929 / 7d) * 6.28d) + 0.4d);
Val p_931 = P_134((Val)("main"), ((-4d) + (Lib.Cos(a_930) * 6.5d)), ((-40d) + (Lib.Sin(a_930) * 6.5d)), (-0.2d));
_ = J.M(J.At(RS_823("main"), (i_929 % 5d)), N.push, ref S[1523], M_824(p_931, (Val)(14d), (Val)(a_930), 2.6d));
_ = J.M(colliders_141, N.push, ref S[1524], J.O(L61, J.X(p_931, ref S[1525]), J.Z(p_931, ref S[1526]), 1.5d, (J.Yn(p_931, ref S[1527]) + 3d)));
} } }
{ Arr t69 = J.Walk(spots_821); for (int it69 = 0; it69 < t69.n; it69++) { string lv_932 = J.S(t69.a[it69]);
{ Val F_935 = default(Val);
Val sp_933 = J.GetK(spots_821, lv_932);
Val tag_934(Val list_942) => J.M(list_942, N.forEach, ref S[1528], J.F1((_186, m_943) => { _ = J.Set(J.Get(m_943, N.userData, ref S[1530]), N.level, ref S[1531], lv_932);
return default(Val);
}));
F_935 = (J.T(out Val t71, J.GetK(FOREST_149, lv_932)) ? t71 : J.Get(FOREST_149, N.home, ref S[1532]));
Val T_936 = rng_19(((lv_932 == "main") ? 4242d : (2424d + (J.Len((Val)(lv_932)) * 77d))));
Val all_937 = (Val)J.A0().AddAll(J.Get(sp_933, N.a, ref S[1533])).AddAll(J.Get(sp_933, N.b, ref S[1534]));
Val ever_938 = J.M(all_937, N.filter, ref S[1535], J.F2((_187, __944, i_945) => (Val)(((J.N(i_945) % J.Gn(F_935, N.every, ref S[1536])) == 2d))));
Val broad_939 = J.M(all_937, N.filter, ref S[1537], J.F2((_188, __946, i_947) => (Val)(((J.N(i_947) % J.Gn(F_935, N.every, ref S[1538])) != 2d))));
_ = tag_934(M_flora.plant_22(scene_816, "broad", broad_939, J.Get(F_935, N.broad, ref S[1539]), T_936, quality_818, false));
_ = tag_934(M_flora.plant_22(scene_816, "pine", ever_938, J.Get(F_935, N.pine, ref S[1540]), T_936, quality_818, false));
Val fallen_940 = J.A();
Val v_941 = (Val)new Three.Vector3();
{ Arr t72 = J.It(broad_939); for (int it72 = 0; it72 < t72.n; it72++) { Val m_948 = t72.a[it72];
{ _ = J.M(v_941, N.setFromMatrixPosition, ref S[1541], m_948);
Val s_949 = J.At(J.Get(m_948, N.elements, ref S[1542]), 5d);
Val n_950 = ((lv_932 == "main") ? J.At(J.A(6d, 16d, 30d), quality_818) : J.At(J.A(3d, 8d, 14d), quality_818));
{ double i_951 = 0d;
for (; (i_951 < J.N(n_950)); i_951++) { { double a_952 = (J.N(J.C(T_936)) * 6.28d);
double r_953 = ((0.12d + (Math.Sqrt(J.N(J.C(T_936))) * 0.75d)) * J.N(s_949));
double x_954 = (J.Xn(v_941, ref S[1543]) + (Lib.Cos(a_952) * r_953));
double z_955 = (J.Zn(v_941, ref S[1544]) + (Lib.Sin(a_952) * r_953));
double y_956 = groundAt_132(x_954, z_955, (J.Yn(v_941, ref S[1545]) + 2d));
if ((Math.Abs((y_956 - J.Yn(v_941, ref S[1547]))) < 2.5d)) { _ = J.M(fallen_940, N.push, ref S[1548], (Val)new Three.Vector3(x_954, ((y_956 + 0.05d) + (J.N(J.C(T_936)) * 0.22d)), z_955));
}
} } }
} } }
if (J.T(J.Len(fallen_940))) { _ = tag_934(J.A(M_flora.litter_28(scene_816, fallen_940, J.Get(F_935, N.broad, ref S[1549]), T_936)));
}
_ = J.M(J.Get(sp_933, N.rocks, ref S[1550]), N.forEach, ref S[1551], J.F2((_189, list_957, i_958) => { if (!J.T(J.Len(list_957))) { return default(Val);
}
Val src_959 = J.M(J.GetK(assets_817, ("rock_single_" + J.S(J.GetK((Val)("ABCDE"), i_958)))), N.clone, ref S[1552], true);
_ = J.M(src_959, N.traverse, ref S[1553], J.F1((_190, o_960) => { if (J.T(J.Get(o_960, N.isMesh, ref S[1554]))) { _ = J.Set(o_960, N.material, ref S[1557], J.M(J.Get(o_960, N.material, ref S[1555]), N.clone, ref S[1556]));
_ = J.Set(J.Get(o_960, N.material, ref S[1559]), N.userData, ref S[1560], (Val)J.O0());
_ = J.Set(J.Get(o_960, N.material, ref S[1562]), N.onBeforeCompile, ref S[1563], J.F0((_191) => { return default(Val);
}));
_ = M_shaders.patchRock_23(J.Get(o_960, N.material, ref S[1564]), false, false);
}
return default(Val);
}));
_ = tag_934(instanced_153(scene_816, src_959, list_957, true));
return default(Val);
}));
} } }
Val density_829 = J.At(J.A(0.5d, 1.5d, 2.3d), quality_818);
Val Rm_830 = R_819;
_ = J.Set(world_156, N.grassMeshes, ref S[1565], J.A());
_ = (R_819 = rng_19(555d));
_ = J.Set(world_156, N.grassJobs, ref S[1566], J.A());
_ = J.Set(world_156, N.scene, ref S[1567], scene_816);
_ = J.Set(world_156, N.quality, ref S[1568], quality_818);
{ Arr t75 = J.It(ISLANDS_116); for (int it75 = 0; it75 < t75.n; it75++) { Val isl_961 = t75.a[it75];
{ if ((!J.T(J.Get(isl_961, N.grass, ref S[1569])) || J.T(J.Get(isl_961, N.noBlades, ref S[1570])))) { continue;
}
Val S_962 = (J.T(out Val t76, J.Get(isl_961, N.S, ref S[1571])) ? t76 : (Val)(1d));
_ = J.M(J.Get(world_156, N.grassJobs, ref S[1572]), N.push, ref S[1573], J.O(L68, isl_961, S_962, worldKey_159(LEVEL_OF_120(J.Get(isl_961, N.id, ref S[1574]))), rng_19((555d + (J.N(J.Get(isl_961, N.seed, ref S[1575])) * 7919d))), 0d, Lib.Round(((((((((J.N(J.Get(isl_961, N.R, ref S[1576])) * J.N(J.Get(isl_961, N.R, ref S[1577]))) * J.N(S_962)) * J.N(S_962)) * Math.PI) * 7.5d) * J.N(density_829)) * (J.T(J.M(FULL_151, N.has, ref S[1578], J.Get(isl_961, N.id, ref S[1579]))) ? 1.5d : 1.3d)) * J.N((J.T(out Val t77, J.Get(isl_961, N.sparse, ref S[1580])) ? t77 : (Val)(1d))))), J.A()));
} } }
Val fl_831 = J.A();
Val flCols_832 = J.A(16773800d, 16752324d, 16777215d, 12165887d, 16758891d);
{ double n_963 = 0d;
for (; (n_963 < (1300d * J.N(density_829))); n_963++) { { Val isl_964 = J.At(J.A(J.Get(byId_118, N.main, ref S[1581]), J.Get(byId_118, N.main, ref S[1582]), J.Get(byId_118, N.main, ref S[1583]), J.Get(byId_118, N.main, ref S[1584]), J.Get(byId_118, N.mist, ref S[1585]), J.Get(byId_118, N.mist, ref S[1586]), J.Get(byId_118, N.mist, ref S[1587]), J.Get(byId_118, N.home, ref S[1588]), J.Get(byId_118, N.perch, ref S[1589])), Math.Floor((J.N(J.C(R_819)) * 9d)));
double a_965 = (J.N(J.C(R_819)) * 6.28d);
double r_966 = ((Math.Sqrt(J.N(J.C(R_819))) * edgeR_126(isl_964, a_965)) * 0.95d);
double lx_967 = (Lib.Cos(a_965) * r_966);
double lz_968 = (Lib.Sin(a_965) * r_966);
if (((J.N(J.Get(surface_148(isl_964, lx_967, lz_968), N.grow, ref S[1591])) < 0.8d) || (fbm_25((lx_967 * 0.09d), ((lz_968 * 0.09d) + 20d)) < 0.5d))) { continue;
}
Val S_969 = (J.T(out Val t78, J.Get(isl_964, N.S, ref S[1592])) ? t78 : (Val)(1d));
_ = J.M(fl_831, N.push, ref S[1593], J.O(L69, (Val)new Three.Vector3((J.Gn(isl_964, N.cx, ref S[1594]) + (lx_967 * J.N(S_969))), (((J.Gn(isl_964, N.cy, ref S[1595]) + localH_127(isl_964, lx_967, lz_968)) + 0.55d) + (J.N(J.C(R_819)) * 0.25d)), (J.Gn(isl_964, N.cz, ref S[1596]) + (lz_968 * J.N(S_969)))), LEVEL_OF_120(J.Get(isl_964, N.id, ref S[1597])), J.At(flCols_832, Math.Floor((J.N(J.C(R_819)) * J.Len(flCols_832))))));
} } }
Val flGeo_833 = M_flora.flowerGeo_27();
Val flMat_834 = M_shaders.patchLit_16((Val)new Three.MeshLambertMaterial(J.O(L70, 1842204d, true, Three.DoubleSide)));
{ Arr t79 = J.It(Lib.New_Set(J.M(fl_831, N.map, ref S[1598], J.F1((_192, f_970) => J.Get(f_970, N.lv, ref S[1599]))))); for (int it79 = 0; it79 < t79.n; it79++) { Val lv_971 = t79.a[it79];
{ Val flower_973 = default(Val);
Val list_972 = J.M(fl_831, N.filter, ref S[1600], J.F1((_193, f_974) => (Val)(J.Eq(J.Get(f_974, N.lv, ref S[1601]), lv_971))));
flower_973 = (Val)new Three.InstancedMesh(flGeo_833, flMat_834, J.Len(list_972));
_ = J.M(list_972, N.forEach, ref S[1602], J.F2((_194, f_975, i_976) => { _ = J.M(flower_973, N.setMatrixAt, ref S[1603], i_976, J.M((Val)new Three.Matrix4(), N.setPosition, ref S[1604], J.Get(f_975, N.p, ref S[1605])));
_ = J.M(flower_973, N.setColorAt, ref S[1606], i_976, (Val)new Three.Color(J.Get(f_975, N.c, ref S[1607])));
return default(Val);
}));
_ = J.Set(flower_973, N.frustumCulled, ref S[1608], false);
_ = J.Set(J.Get(flower_973, N.userData, ref S[1610]), N.level, ref S[1611], lv_971);
_ = J.M(scene_816, N.add, ref S[1612], flower_973);
} } }
_ = (R_819 = Rm_830);
Val water_835 = M_shaders.makeWater_36(((J.Gn(POND_84, N.r, ref S[1613]) * SC_28) + 1.5d));
_ = J.M(J.Get(water_835, N.position, ref S[1614]), N.copy, ref S[1615], P_134((Val)("main"), J.Gn(POND_84, N.lx, ref S[1616]), J.Gn(POND_84, N.lz, ref S[1617]), 0d));
_ = J.Set(J.Get(water_835, N.position, ref S[1621]), N.y, ref S[1622], J.Add(J.Y(MAIN_29, ref S[1619]), J.Get(POND_84, N.level, ref S[1620])));
_ = J.M(scene_816, N.add, ref S[1623], water_835);
_ = J.Set(world_156, N.water, ref S[1624], water_835);
{ double i_977 = 0d;
for (; (i_977 < 7d); i_977++) { { double a_978 = (J.N(J.C(R_819)) * 6.28d);
double r_979 = ((2d + (J.N(J.C(R_819)) * 5d)) * SC_28);
Val p_980 = (Val)new Three.Vector3(((J.Xn(MAIN_29, ref S[1625]) + (J.Gn(POND_84, N.lx, ref S[1626]) * SC_28)) + (Lib.Cos(a_978) * r_979)), J.Add(J.Add(J.Y(MAIN_29, ref S[1627]), J.Get(POND_84, N.level, ref S[1628])), (Val)(0.02d)), ((J.Zn(MAIN_29, ref S[1629]) + (J.Gn(POND_84, N.lz, ref S[1630]) * SC_28)) + (Lib.Sin(a_978) * r_979)));
_ = placeModel_154(scene_816, J.GetK(assets_817, (J.T((i_977 % 2d)) ? "waterlily_A" : "waterplant_A")), p_980, 5d, (J.N(J.C(R_819)) * 6d), false);
} } }
Val lake_836 = M_shaders.makeWater_36(((J.Gn(LAKE_85, N.r, ref S[1631]) * SC_28) + 1.5d));
_ = J.M(J.Get(lake_836, N.position, ref S[1632]), N.set, ref S[1633], J.X(MIST_76, ref S[1634]), J.Add(J.Y(MIST_76, ref S[1635]), J.Get(LAKE_85, N.level, ref S[1636])), J.Z(MIST_76, ref S[1637]));
_ = J.Set(lake_836, N.visible, ref S[1638], false);
_ = J.M(scene_816, N.add, ref S[1639], lake_836);
_ = J.Set(world_156, N.lake, ref S[1640], lake_836);
Val jwood_837 = M_shaders.patchLit_16((Val)new Three.MeshLambertMaterial(J.O(L71, 10120002d)));
_ = J.Set(world_156, N.docks, ref S[1641], (Val)J.O0());
{ Arr t82 = (kept232 ??= J.It(J.A(J.A("home", 17.6d, 0.5d, 1d, 0d), J.A("mist", (-42.5d), 0d, (-1d), 0d), J.A("hush", (-32.5d), 0d, (-1d), 0d), J.A("gale", 38.2d, 0d, 1d, 0d), J.A("dusk", 0d, (-40.5d), 0d, (-1d))))); for (int it82 = 0; it82 < t82.n; it82++) { Val id_981 = J.At(t82.a[it82], 0d);
Val lx_982 = J.At(t82.a[it82], 1d);
Val lz_983 = J.At(t82.a[it82], 2d);
Val ox_984 = J.At(t82.a[it82], 3d);
Val oz_985 = J.At(t82.a[it82], 4d);
{ Val ja_986 = P_134(id_981, J.N(lx_982), J.N(lz_983), 0d);
Val out_987 = (Val)new Three.Vector3(ox_984, 0d, oz_985);
Val jb_988 = J.M(J.M(ja_986, N.clone, ref S[1642]), N.addScaledVector, ref S[1643], out_987, 7.5d);
_ = J.M(ramps_142, N.push, ref S[1644], J.O(L72, ja_986, jb_988, 1.7d));
double n_989 = 12d;
Val jm_990 = (Val)new Three.InstancedMesh((Val)new Three.BoxGeometry((J.T(ox_984) ? 0.5d : 3.2d), 0.16d, (J.T(ox_984) ? 3.2d : 0.5d)), jwood_837, n_989);
{ double i_991 = 0d;
for (; (i_991 < n_989); i_991++) { { _ = J.M(jm_990, N.setMatrixAt, ref S[1645], i_991, J.M((Val)new Three.Matrix4(), N.setPosition, ref S[1646], J.M(J.M(J.M(ja_986, N.clone, ref S[1647]), N.lerp, ref S[1648], jb_988, ((i_991 + 0.5d) / n_989)), N.setY, ref S[1649], (J.Yn(ja_986, ref S[1650]) - 0.08d))));
} } }
_ = J.Set(jm_990, N.castShadow, ref S[1651], true);
_ = J.Set(jm_990, N.receiveShadow, ref S[1652], true);
_ = J.M(scene_816, N.add, ref S[1653], jm_990);
{ Arr t83 = (kept233 ??= J.It(J.A(0.5d, 1d))); for (int it83 = 0; it83 < t83.n; it83++) { Val t_992 = t83.a[it83];
{ { Arr t84 = (kept234 ??= J.It(J.A((-1d), 1d))); for (int it84 = 0; it84 < t84.n; it84++) { Val sg_993 = t84.a[it84];
{ Val post_994 = (Val)new Three.Mesh((Val)new Three.CylinderGeometry(0.13d, 0.15d, 2.2d, 6d), jwood_837);
_ = J.M(J.M(J.Get(post_994, N.position, ref S[1654]), N.copy, ref S[1655], ja_986), N.lerp, ref S[1656], jb_988, t_992);
_ = J.Set(J.Tmp(out Val t85, J.Get(post_994, N.position, ref S[1657])), N.x, ref S[1659], (J.Xn(t85, ref S[1658]) + ((J.N(oz_985) * J.N(sg_993)) * 1.6d)));
_ = J.Set(J.Tmp(out Val t86, J.Get(post_994, N.position, ref S[1660])), N.z, ref S[1662], (J.Zn(t86, ref S[1661]) + ((J.N(ox_984) * J.N(sg_993)) * 1.6d)));
_ = J.Set(J.Tmp(out Val t87, J.Get(post_994, N.position, ref S[1663])), N.y, ref S[1665], (J.Yn(t87, ref S[1664]) + 0.4d));
_ = J.M(scene_816, N.add, ref S[1666], post_994);
} } }
} } }
_ = J.SetK(J.Get(world_156, N.docks, ref S[1670]), id_981, J.O(L73, J.M(J.M(ja_986, N.clone, ref S[1668]), N.addScaledVector, ref S[1669], out_987, 6d), out_987));
} } }
double spH_838 = (ARENA_Y_83 - 2d);
Val spire_839 = (Val)new Three.Mesh((Val)new Three.CylinderGeometry(3.4d, 6.2d, spH_838, 9d, 6d), M_shaders.patchLit_16((Val)new Three.MeshLambertMaterial(J.O(L74, 4866904d, true))));
{ Val pa_995 = J.Get(J.Get(J.Get(spire_839, N.geometry, ref S[1671]), N.attributes, ref S[1672]), N.position, ref S[1673]);
{ double i_996 = 0d;
for (; (i_996 < J.N(J.Get(pa_995, N.count, ref S[1675]))); i_996++) { { double y_997 = J.N(J.M(pa_995, N.getY, ref S[1676], i_996));
double k_998 = (1d + ((fbm_25(((J.N(J.M(pa_995, N.getX, ref S[1677], i_996)) * 0.4d) + (y_997 * 0.3d)), (J.N(J.M(pa_995, N.getZ, ref S[1678], i_996)) * 0.4d)) - 0.5d) * 0.5d));
_ = J.M(pa_995, N.setX, ref S[1679], i_996, (J.N(J.M(pa_995, N.getX, ref S[1680], i_996)) * k_998));
_ = J.M(pa_995, N.setZ, ref S[1681], i_996, (J.N(J.M(pa_995, N.getZ, ref S[1682], i_996)) * k_998));
} } }
_ = J.M(J.Get(spire_839, N.geometry, ref S[1683]), N.computeVertexNormals, ref S[1684]);
}
_ = J.M(J.Get(spire_839, N.position, ref S[1685]), N.set, ref S[1686], J.X(HUSH_77, ref S[1687]), (J.Yn(HUSH_77, ref S[1688]) + (spH_838 / 2d)), J.Z(HUSH_77, ref S[1689]));
_ = J.Set(spire_839, N.castShadow, ref S[1690], true);
_ = J.Set(spire_839, N.receiveShadow, ref S[1691], true);
_ = J.M(scene_816, N.add, ref S[1692], spire_839);
_ = J.M(colliders_141, N.push, ref S[1693], J.O(L61, J.X(HUSH_77, ref S[1694]), J.Z(HUSH_77, ref S[1695]), 6d, (J.Yn(HUSH_77, ref S[1696]) + spH_838)));
Val a_840 = P_134((Val)("home"), 0d, (-18.2d), 0d);
Val b_841 = P_134((Val)("main"), 0d, 50.4d, 0d);
_ = J.M(ramps_142, N.push, ref S[1697], J.O(L72, a_840, b_841, 1.9d));
Val bridge_842 = (Val)new Three.Group();
double len_843 = J.N(J.M(a_840, N.distanceTo, ref S[1698], b_841));
double planks_844 = Math.Floor((len_843 / 0.62d));
Val wood_845 = M_shaders.patchLit_16((Val)new Three.MeshLambertMaterial(J.O(L71, 10120002d)));
Val woodD_846 = M_shaders.patchLit_16((Val)new Three.MeshLambertMaterial(J.O(L71, 7293486d)));
Val plankGeo_847 = (Val)new Three.BoxGeometry(3.4d, 0.16d, 0.5d);
Val pm_848 = (Val)new Three.InstancedMesh(plankGeo_847, wood_845, planks_844);
Val dir_849 = J.M(J.M(J.M(b_841, N.clone, ref S[1699]), N.sub, ref S[1700], a_840), N.normalize, ref S[1701]);
Val q_850 = J.M((Val)new Three.Quaternion(), N.setFromUnitVectors, ref S[1702], (Val)new Three.Vector3(0d, 0d, 1d), dir_849);
{ double i_999 = 0d;
for (; (i_999 < planks_844); i_999++) { { double t_1000 = ((i_999 + 0.5d) / planks_844);
double sag_1001 = (Lib.Sin((t_1000 * Math.PI)) * 0d);
Val p_1002 = J.M(J.M(a_840, N.clone, ref S[1703]), N.lerp, ref S[1704], b_841, t_1000);
_ = J.Set(p_1002, N.y, ref S[1706], (J.Yn(p_1002, ref S[1705]) + ((-0.08d) - sag_1001)));
_ = J.M(pm_848, N.setMatrixAt, ref S[1707], i_999, J.M((Val)new Three.Matrix4(), N.compose, ref S[1708], p_1002, J.M(J.M((Val)new Three.Quaternion(), N.copy, ref S[1709], q_850), N.multiply, ref S[1710], J.M((Val)new Three.Quaternion(), N.setFromAxisAngle, ref S[1711], (Val)new Three.Vector3(0d, 1d, 0d), ((J.N(J.C(R_819)) - 0.5d) * 0.08d))), (Val)new Three.Vector3(1d, 1d, 1d)));
} } }
_ = J.Set(pm_848, N.castShadow, ref S[1712], true);
_ = J.Set(pm_848, N.receiveShadow, ref S[1713], true);
_ = J.M(bridge_842, N.add, ref S[1714], pm_848);
Val side_851 = J.M(J.M((Val)new Three.Vector3(), N.crossVectors, ref S[1715], dir_849, (Val)new Three.Vector3(0d, 1d, 0d)), N.normalize, ref S[1716]);
{ Arr t89 = (kept235 ??= J.It(J.A((-1d), 1d))); for (int it89 = 0; it89 < t89.n; it89++) { Val sgn_1003 = t89.a[it89];
{ double posts_1004 = 7d;
{ double i_1006 = 0d;
for (; (i_1006 <= posts_1004); i_1006++) { { Val p_1007 = J.M(J.M(J.M(a_840, N.clone, ref S[1717]), N.lerp, ref S[1718], b_841, (i_1006 / posts_1004)), N.addScaledVector, ref S[1719], side_851, (J.N(sgn_1003) * 1.75d));
Val post_1008 = (Val)new Three.Mesh((Val)new Three.CylinderGeometry(0.11d, 0.13d, 1.5d, 6d), woodD_846);
_ = J.M(J.Get(post_1008, N.position, ref S[1720]), N.copy, ref S[1721], p_1007);
_ = J.Set(J.Tmp(out Val t90, J.Get(post_1008, N.position, ref S[1722])), N.y, ref S[1724], (J.Yn(t90, ref S[1723]) + 0.6d));
_ = J.Set(post_1008, N.castShadow, ref S[1725], true);
_ = J.M(bridge_842, N.add, ref S[1726], post_1008);
if (((i_1006 % 2d) == 0d)) { Val lamp_1009 = (Val)new Three.Mesh((Val)new Three.BoxGeometry(0.26d, 0.32d, 0.26d), (Val)new Three.MeshBasicMaterial(J.O(L71, 16765562d)));
_ = J.M(J.Get(lamp_1009, N.position, ref S[1727]), N.copy, ref S[1728], p_1007);
_ = J.Set(J.Tmp(out Val t91, J.Get(lamp_1009, N.position, ref S[1729])), N.y, ref S[1731], (J.Yn(t91, ref S[1730]) + 1.55d));
_ = J.M(bridge_842, N.add, ref S[1732], lamp_1009);
Val gl_1010 = M_fx.glowSprite_24((Val)(16756816d), 2.2d, 0.85d);
_ = J.M(J.Get(gl_1010, N.position, ref S[1733]), N.copy, ref S[1734], J.Get(lamp_1009, N.position, ref S[1735]));
_ = J.M(bridge_842, N.add, ref S[1736], gl_1010);
}
} } }
Val rope_1005 = (Val)new Three.Mesh((Val)new Three.CylinderGeometry(0.05d, 0.05d, len_843, 5d), woodD_846);
_ = J.M(J.M(J.M(J.Get(rope_1005, N.position, ref S[1737]), N.copy, ref S[1738], a_840), N.lerp, ref S[1739], b_841, 0.5d), N.addScaledVector, ref S[1740], side_851, (J.N(sgn_1003) * 1.75d));
_ = J.Set(J.Tmp(out Val t92, J.Get(rope_1005, N.position, ref S[1741])), N.y, ref S[1743], (J.Yn(t92, ref S[1742]) + 1.2d));
_ = J.M(J.Get(rope_1005, N.quaternion, ref S[1744]), N.setFromUnitVectors, ref S[1745], (Val)new Three.Vector3(0d, 1d, 0d), dir_849);
_ = J.M(bridge_842, N.add, ref S[1746], rope_1005);
} } }
_ = J.M(scene_816, N.add, ref S[1747], bridge_842);
{ Val gate_1011 = (Val)new Three.Group();
Val stoneG_1012 = M_shaders.patchLit_16((Val)new Three.MeshLambertMaterial(J.O(L74, 9078160d, true)));
Val at_1013 = J.M(J.M(b_841, N.clone, ref S[1748]), N.addScaledVector, ref S[1749], dir_849, (-1.2d));
_ = J.M(J.Get(gate_1011, N.position, ref S[1750]), N.copy, ref S[1751], at_1013);
_ = J.M(J.Get(gate_1011, N.quaternion, ref S[1752]), N.copy, ref S[1753], q_850);
{ Arr t93 = (kept236 ??= J.It(J.A((-1d), 1d))); for (int it93 = 0; it93 < t93.n; it93++) { Val sg_1016 = t93.a[it93];
{ Val pil_1017 = (Val)new Three.Mesh((Val)new Three.BoxGeometry(0.9d, 5.6d, 0.9d), stoneG_1012);
_ = J.M(J.Get(pil_1017, N.position, ref S[1754]), N.set, ref S[1755], (J.N(sg_1016) * 2.75d), 2.5d, 0d);
_ = J.Set(pil_1017, N.castShadow, ref S[1756], true);
_ = J.M(gate_1011, N.add, ref S[1757], pil_1017);
Val cap_1018 = (Val)new Three.Mesh((Val)new Three.BoxGeometry(1.2d, 0.4d, 1.2d), stoneG_1012);
_ = J.M(J.Get(cap_1018, N.position, ref S[1758]), N.set, ref S[1759], (J.N(sg_1016) * 2.75d), 5.45d, 0d);
_ = J.M(gate_1011, N.add, ref S[1760], cap_1018);
} } }
Val lintel_1014 = (Val)new Three.Mesh((Val)new Three.BoxGeometry(7d, 0.8d, 1.1d), stoneG_1012);
_ = J.Set(J.Get(lintel_1014, N.position, ref S[1762]), N.y, ref S[1763], 5.9d);
_ = J.Set(lintel_1014, N.castShadow, ref S[1764], true);
_ = J.M(gate_1011, N.add, ref S[1765], lintel_1014);
Val veil_1015 = (Val)new Three.Mesh((Val)new Three.PlaneGeometry(4.7d, 5.6d), (Val)new Three.ShaderMaterial(J.O(L75, true, false, Three.DoubleSide, Three.AdditiveBlending, false, J.O(L76, J.Get(M_shaders.U_3, N.uTime, ref S[1766])), "varying vec2 vUv; void main(){ vUv = uv; gl_Position = projectionMatrix * modelViewMatrix * vec4(position, 1.0); }", "uniform float uTime; varying vec2 vUv;\n        float n(vec2 p){ return sin(p.x * 3.1 + uTime * 0.7) * sin(p.y * 2.3 - uTime * 0.5) + sin((p.x + p.y) * 4.7 + uTime * 0.9) * 0.5; }\n        void main(){ float edge = smoothstep(0.0, 0.18, vUv.x) * smoothstep(1.0, 0.82, vUv.x) * smoothstep(0.0, 0.1, vUv.y) * smoothstep(1.0, 0.75, vUv.y);\n          float m = 0.45 + 0.3 * n(vUv * 3.0) + 0.15 * n(vUv * 7.0 + 3.0); gl_FragColor = vec4(mix(vec3(0.55, 0.65, 0.85), vec3(1.0, 0.92, 0.8), vUv.y) * m * edge * 1.4, 1.0); }")));
_ = J.Set(J.Get(veil_1015, N.position, ref S[1768]), N.y, ref S[1769], 2.75d);
_ = J.Set(veil_1015, N.renderOrder, ref S[1770], 17d);
_ = J.M(gate_1011, N.add, ref S[1771], veil_1015);
_ = J.Set(J.Get(gate_1011, N.userData, ref S[1773]), N.global, ref S[1774], true);
_ = J.M(scene_816, N.add, ref S[1775], gate_1011);
_ = J.Set(world_156, N.veil, ref S[1776], gate_1011);
}
lh_852 = (Val)new Three.Group();
Val lp_853 = P_134((Val)("home"), (-6d), (-3d), (-0.3d));
_ = J.M(J.Get(lh_852, N.position, ref S[1777]), N.copy, ref S[1778], lp_853);
Val white_854 = M_shaders.patchLit_16((Val)new Three.MeshLambertMaterial(J.O(L71, 15985369d)));
Val red_855 = M_shaders.patchLit_16((Val)new Three.MeshLambertMaterial(J.O(L71, 13129021d)));
Val stone_856 = M_shaders.patchLit_16((Val)new Three.MeshLambertMaterial(J.O(L71, 9078160d)));
Val roofM_857 = M_shaders.patchLit_16((Val)new Three.MeshLambertMaterial(J.O(L71, 3360878d)));
Val add_858(Val geo_1019, Val mat_1020, double y_1021, bool sh_1022) { Val m_1023 = (Val)new Three.Mesh(geo_1019, mat_1020);
_ = J.Set(J.Get(m_1023, N.position, ref S[1780]), N.y, ref S[1781], y_1021);
_ = J.Set(m_1023, N.castShadow, ref S[1782], sh_1022);
_ = J.Set(m_1023, N.receiveShadow, ref S[1783], true);
_ = J.M(lh_852, N.add, ref S[1784], m_1023);
return m_1023;
}
_ = add_858((Val)new Three.CylinderGeometry(3.3d, 3.7d, 1.4d, 14d), stone_856, 0.7d, true);
{ double i_1024 = 0d;
for (; (i_1024 < 5d); i_1024++) { { double r0_1025 = (2.9d - (i_1024 * 0.22d));
double r1_1026 = (r0_1025 - 0.22d);
_ = add_858((Val)new Three.CylinderGeometry(r1_1026, r0_1025, 2.6d, 14d), (J.T((i_1024 % 2d)) ? red_855 : white_854), (2.7d + (i_1024 * 2.6d)), true);
} } }
_ = add_858((Val)new Three.CylinderGeometry(2.7d, 2.2d, 0.4d, 14d), stone_856, 14.6d, true);
Val lampMat_859 = (Val)new Three.MeshBasicMaterial(J.O(L71, 3752540d));
_ = J.Set(world_156, N.lampMat, ref S[1785], lampMat_859);
_ = add_858((Val)new Three.CylinderGeometry(1.5d, 1.5d, 2.2d, 10d), lampMat_859, 15.9d, false);
_ = add_858((Val)new Three.ConeGeometry(2.3d, 2.2d, 10d), roofM_857, 18.1d, true);
Val door_860 = add_858((Val)new Three.BoxGeometry(1.3d, 2.3d, 0.3d), M_shaders.patchLit_16((Val)new Three.MeshLambertMaterial(J.O(L71, 5978662d))), 2.2d, true);
_ = J.M(J.Get(door_860, N.position, ref S[1786]), N.set, ref S[1787], (Lib.Sin(0.9d) * 3.05d), 2.2d, (Lib.Cos(0.9d) * 3.05d));
_ = J.Set(J.Get(door_860, N.rotation, ref S[1789]), N.y, ref S[1790], 0.9d);
Val beamMat_861 = (Val)new Three.MeshBasicMaterial(J.O(L77, 16769696d, true, 0.16d, Three.AdditiveBlending, false, Three.DoubleSide, false));
Val beams_862 = (Val)new Three.Group();
_ = J.Set(J.Get(beams_862, N.position, ref S[1792]), N.y, ref S[1793], 15.9d);
_ = J.Set(beams_862, N.visible, ref S[1794], false);
{ Arr t100 = (kept237 ??= J.It(J.A((-1d), 1d))); for (int it100 = 0; it100 < t100.n; it100++) { Val sgn_1027 = t100.a[it100];
{ Val c_1028 = (Val)new Three.Mesh((Val)new Three.ConeGeometry(7d, 90d, 16d, 1d, true), beamMat_861);
_ = J.Set(J.Get(c_1028, N.rotation, ref S[1796]), N.z, ref S[1797], ((J.N(sgn_1027) * Math.PI) / 2d));
_ = J.Set(J.Get(c_1028, N.position, ref S[1799]), N.x, ref S[1800], (J.N(sgn_1027) * 45d));
_ = J.M(beams_862, N.add, ref S[1801], c_1028);
} } }
_ = J.M(lh_852, N.add, ref S[1802], beams_862);
_ = J.Set(world_156, N.beams, ref S[1803], beams_862);
_ = J.Set(world_156, N.lighthouse, ref S[1804], lh_852);
_ = J.M(scene_816, N.add, ref S[1805], lh_852);
_ = J.M(colliders_141, N.push, ref S[1806], J.O(L61, J.X(lp_853, ref S[1807]), J.Z(lp_853, ref S[1808]), 3.9d, 30d));
Val prop_863(string name_1029, string id_1030, double lx_1031, double lz_1032, double s_1033, double ry_1034, double cr_1035) { Val p_1036 = P_134((Val)(id_1030), lx_1031, lz_1032, (-0.05d));
Val o_1037 = placeModel_154(scene_816, J.GetK(assets_817, name_1029), p_1036, s_1033, ry_1034, true);
if (J.T(cr_1035)) { _ = J.M(colliders_141, N.push, ref S[1809], J.O(L61, J.X(p_1036, ref S[1810]), J.Z(p_1036, ref S[1811]), cr_1035, (J.Yn(p_1036, ref S[1812]) + 6d)));
}
return o_1037;
}
_ = prop_863("tent", "home", 7d, (-5d), 5d, (-0.6d), 1.8d);
_ = prop_863("barrel", "home", 2.5d, (-6.5d), 5d, 0d, 0.7d);
_ = prop_863("crate_A_big", "home", 3.6d, (-7.6d), 5d, 0.4d, 0.9d);
_ = prop_863("sack", "home", 4.6d, (-6.2d), 5d, 1d, 0d);
_ = prop_863("flag_blue", "home", (-1.5d), (-16d), 6d, 0d, 0d);
_ = prop_863("building_home_A_blue", "main", 15d, 27d, 7.5d, (-2.2d), 3.4d);
_ = prop_863("building_home_B_blue", "main", 22d, 22d, 7.5d, 2.6d, 3.4d);
_ = prop_863("building_well_blue", "main", 13d, 19d, 6d, 0d, 1.6d);
_ = prop_863("building_destroyed", "main", 23d, 31d, 7d, 1.1d, 3d);
_ = prop_863("wheelbarrow", "main", 10d, 24d, 5d, 2d, 0d);
_ = prop_863("crate_A_big", "main", 18d, 22d, 5d, 0.3d, 0.9d);
_ = prop_863("barrel", "main", 19.5d, 23d, 5d, 0d, 0.7d);
wm_864 = prop_863("building_windmill_blue", "main", (-14d), 30d, 9d, 0.5d, 3.2d);
_ = J.Set(world_156, N.windmill, ref S[1813], wm_864);
_ = J.Set(J.Get(wm_864, N.userData, ref S[1815]), N.blades, ref S[1816], J.A());
_ = J.M(wm_864, N.traverse, ref S[1817], J.F1((_197, o_1038) => { if (J.T(J.M(Lib.Regex("fan", "i"), N.test, ref S[1818], J.Get(o_1038, N.name, ref S[1819])))) { _ = J.M(J.Get(J.Get(wm_864, N.userData, ref S[1820]), N.blades, ref S[1821]), N.push, ref S[1822], o_1038);
}
return default(Val);
}));
{ double i_1039 = 0d;
for (; (i_1039 < 16d); i_1039++) { { Val c_1040 = J.M(J.GetK(assets_817, (J.T((i_1039 % 2d)) ? "cloud_big" : "cloud_small")), N.clone, ref S[1823], true);
_ = J.M(c_1040, N.traverse, ref S[1824], J.F1((_198, o_1043) => { if (J.T(J.Get(o_1043, N.isMesh, ref S[1825]))) { _ = J.Set(o_1043, N.material, ref S[1826], M_shaders.patchLit_16((Val)new Three.MeshLambertMaterial(J.O(L78, 16777215d, 5593702d))));
}
return default(Val);
}));
double a_1041 = (J.N(J.C(R_819)) * 6.28d);
double d_1042 = (180d + (J.N(J.C(R_819)) * 280d));
_ = J.M(J.Get(c_1040, N.position, ref S[1827]), N.set, ref S[1828], (Lib.Cos(a_1041) * d_1042), (8d + (J.N(J.C(R_819)) * 70d)), ((-60d) + (Lib.Sin(a_1041) * d_1042)));
_ = J.M(J.Get(c_1040, N.scale, ref S[1829]), N.setScalar, ref S[1830], (16d + (J.N(J.C(R_819)) * 22d)));
_ = J.Set(J.Get(c_1040, N.rotation, ref S[1832]), N.y, ref S[1833], (J.N(J.C(R_819)) * 6d));
_ = J.Set(J.Get(c_1040, N.userData, ref S[1835]), N.speed, ref S[1836], (0.4d + (J.N(J.C(R_819)) * 0.8d)));
_ = J.M(scene_816, N.add, ref S[1837], c_1040);
_ = J.M(J.Get(world_156, N.decoClouds, ref S[1838]), N.push, ref S[1839], c_1040);
} } }
return default(Val);
}
public static Val updateWorld_165(double dt_1044, double t_1045, Val pos_1046) { { Arr t106 = J.It(J.Get(world_156, N.decoClouds, ref S[1840])); for (int it106 = 0; it106 < t106.n; it106++) { Val c_1047 = t106.a[it106];
{ _ = J.Set(J.Tmp(out Val t107, J.Get(c_1047, N.position, ref S[1841])), N.x, ref S[1845], (J.Xn(t107, ref S[1842]) + (J.Gn(J.Get(c_1047, N.userData, ref S[1843]), N.speed, ref S[1844]) * dt_1044)));
if ((J.Xn(J.Get(c_1047, N.position, ref S[1848]), ref S[1849]) > 400d)) { _ = J.Set(J.Get(c_1047, N.position, ref S[1851]), N.x, ref S[1852], (-400d));
}
_ = J.Set(c_1047, N.visible, ref S[1870], !J.T(J.M(ISLANDS_116, N.some, ref S[1853], J.F1((_200, isl_1048) => (Val)((Lib.Hypot((J.Xn(J.Get(c_1047, N.position, ref S[1862]), ref S[1863]) - J.Gn(isl_1048, N.cx, ref S[1864])), (J.Zn(J.Get(c_1047, N.position, ref S[1865]), ref S[1866]) - J.Gn(isl_1048, N.cz, ref S[1867]))) < ((J.N(J.Get(isl_1048, N.R, ref S[1868])) * J.N((J.T(out Val t110, J.Get(isl_1048, N.S, ref S[1869])) ? t110 : (Val)(1d)))) + 55d)))))));
} } }
if (((double)(J.I(J.N(J.Set(world_156, N.tick, ref S[1872], J.Add((J.T(out Val t111, J.Get(world_156, N.tick, ref S[1871])) ? t111 : (Val)(0d)), (Val)(1d))))) & J.I(63d)) == 0d)) { _ = mowFar_163(pos_1046);
}
{ Arr t112 = J.It(J.Get(world_156, N.grassMeshes, ref S[1873])); for (int it112 = 0; it112 < t112.n; it112++) { Val gm_1049 = t112.a[it112];
{ _ = J.Set(gm_1049, N.visible, ref S[1890], (Lib.Hypot((J.Xn(pos_1046, ref S[1882]) - J.Xn(J.Get(gm_1049, N.userData, ref S[1883]), ref S[1884])), (J.Zn(pos_1046, ref S[1885]) - J.Zn(J.Get(gm_1049, N.userData, ref S[1886]), ref S[1887]))) < J.N(J.Add(J.Get(J.Get(gm_1049, N.userData, ref S[1888]), N.R, ref S[1889]), (Val)(120d)))));
if (J.T(J.Get(gm_1049, N.visible, ref S[1891]))) { _ = M_shaders.thinGrass_34(gm_1049, pos_1046);
}
} } }
if (((double)(J.I(J.N(J.Get(world_156, N.tick, ref S[1892]))) & J.I(7d)) == 0d)) { _ = M_flora.thinTrees_23(pos_1046);
}
_ = J.Set(J.Get(world_156, N.lake, ref S[1896]), N.visible, ref S[1897], (J.N(J.Get(LAKE_85, N.level, ref S[1895])) > (-8d)));
_ = J.Set(J.Get(J.Get(world_156, N.lake, ref S[1902]), N.position, ref S[1903]), N.y, ref S[1904], J.Add(J.Y(MIST_76, ref S[1900]), J.Get(LAKE_85, N.level, ref S[1901])));
if (J.T(J.Get(J.Get(world_156, N.beams, ref S[1905]), N.visible, ref S[1906]))) { if (J.T(J.Get(world_156, N.beamLock, ref S[1907]))) { _ = J.Set(J.Tmp(out Val t115, J.Get(J.Get(world_156, N.beams, ref S[1908]), N.rotation, ref S[1909])), N.y, ref S[1917], (J.Yn(t115, ref S[1910]) + (Lib.Atan2(Lib.Sin((-J.Yn(J.Get(J.Get(world_156, N.beams, ref S[1911]), N.rotation, ref S[1912]), ref S[1913]))), Lib.Cos((-J.Yn(J.Get(J.Get(world_156, N.beams, ref S[1914]), N.rotation, ref S[1915]), ref S[1916])))) * Lib.Min(1d, dt_1044))));
} else { _ = J.Set(J.Tmp(out Val t116, J.Get(J.Get(world_156, N.beams, ref S[1918]), N.rotation, ref S[1919])), N.y, ref S[1921], (J.Yn(t116, ref S[1920]) + (dt_1044 * 0.5d)));
}
}
return default(Val);
}
}
}
