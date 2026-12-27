// Written by unity/tools/translate from src/world.js. Do not edit: change the browser game and run the tool again.
#pragma warning disable
using System;
using Unity.IL2CPP.CompilerServices;

namespace Wisp.Js {
[Il2CppSetOption(Option.NullChecks, false), Il2CppSetOption(Option.ArrayBoundsChecks, false)]
public static class M_world {
static readonly Site[] S = new Site[2059];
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
static readonly Lit L37 = new Lit(N.x, N.y, N.z, N.R, N.mill, N.bluff, N.square, N.land, N.sty, N.home, N.fields, N.track);
static readonly Lit L38 = new Lit(N.x, N.y, N.z, N.R, N.harbour, N.lamp, N.needle, N.shoals);
static readonly Lit L39 = new Lit(N.x, N.y, N.z, N.R, N.hark, N.horn, N.torn);
static readonly Lit L40 = new Lit(N.x, N.y, N.z, N.R, N.mist, N.street, N.well, N.dry);
static readonly Lit L41 = new Lit(N.x, N.y, N.z, N.R);
static readonly Lit L42 = new Lit(N.id, N.cx, N.cy, N.cz, N.R, N.depth, N.seed, N.wob, N.grass, N.h, N.paths);
static readonly Lit L43 = new Lit(N.id, N.S, N.cx, N.cy, N.cz, N.R, N.depth, N.seed, N.wob, N.grass, N.h, N.paths);
static readonly Lit L44 = new Lit(N.id, N.S, N.cx, N.cy, N.cz, N.R, N.depth, N.seed, N.wob, N.grass, N.pal, N.h, N.paths);
static readonly Lit L45 = new Lit(N.id, N.S, N.cx, N.cy, N.cz, N.R, N.depth, N.seed, N.wob, N.grass, N.turf, N.pal, N.h, N.paths);
static readonly Lit L46 = new Lit(N.id, N.cx, N.cy, N.cz, N.R, N.depth, N.seed, N.wob, N.grass, N.pal, N.h, N.paths);
static readonly Lit L47 = new Lit(N.id, N.S, N.cx, N.cy, N.cz, N.R, N.depth, N.seed, N.wob, N.grass, N.noBlades, N.pal, N.h, N.paths);
static readonly Lit L48 = new Lit(N.id, N.cx, N.cy, N.cz, N.R, N.depth, N.seed, N.wob, N.grass, N.noBlades, N.pal, N.h, N.paths);
static readonly Lit L49 = new Lit(N.length);
static readonly Lit L50 = new Lit(N.id, N.S, N.cx, N.cy, N.cz, N.R, N.depth, N.seed, N.wob, N.grass, N.pal, N.h, N.wet, N.paths);
static readonly Lit L51 = new Lit(N.id, N.cx, N.cy, N.cz, N.R, N.depth, N.seed, N.wob, N.grass, N.pal, N.h, N.wet, N.paths);
static readonly Lit L52 = new Lit(N.id, N.S, N.cx, N.cy, N.cz, N.R, N.depth, N.seed, N.wob, N.grass, N.pal, N.lakeR, N.h, N.paths);
static readonly Lit L53 = new Lit(N.id, N.cx, N.cy, N.cz, N.R, N.depth, N.seed, N.wob, N.grass, N.sparse, N.fine, N.h, N.paths);
static readonly Lit L54 = new Lit(N.id, N.cx, N.cy, N.cz, N.R, N.turf, N.depth, N.seed, N.wob, N.grass, N.sparse, N.fine, N.h, N.paths);
static readonly Lit L55 = new Lit(N.id, N.cx, N.cy, N.cz, N.R, N.depth, N.seed, N.wob, N.grass, N.sparse, N.h, N.paths);
static readonly Lit L56 = new Lit(N.from, N.to, N.islets);
static readonly Lit L57 = new Lit(N.grass, N.pal);
static readonly Lit L58 = new Lit(N.down, N.holl, N.fair, N.reed, N.wick, N.gliss, N.glissW, N.glight, N.mum, N.mumW, N.mplay, N.sspin, N.span, N.spanN, N.spanP, N.spanW, N.shoak, N.sway, N.swayN, N.swayW, N.swayP, N.skiln, N.slip, N.slipN, N.slipS, N.slipW, N.lode, N.lodeN, N.lstar, N.tround, N.trun, N.trunN, N.trunW, N.wool, N.woolW, N.wbarn, N.weir, N.weirN, N.weirW, N.wstair, N.tind, N.tindN, N.tindW, N.tgran, N.year, N.yearW, N.yalm, N.ring, N.ringW, N.rgyre, N.roll, N.rollW, N.rmill, N.tee, N.teeW, N.tscale, N.bbell, N.bub, N.bubW, N.cspore, N.cap, N.capW, N.echo, N.pkal, N.prism, N.prismW, N.stower, N.dpyr, N.bkeep, N.tgrotto, N.rvault, N.cforge, N.ctower, N.storm, N.stormW, N.spire, N.dune, N.moon, N.moonN, N.moonW, N.moonE, N.bloom, N.sun, N.keep, N.tide, N.clock, N.clockisle, N.rime, N.cinder, N.cspout, N.craft, N.chollow, N.home, N.main, N.perch, N.step1, N.step2, N.crown, N.mist, N.ledge, N.hush, N.h1, N.h2, N.h3, N.h4, N.arena, N.gale, N.gc1, N.gc2, N.gc3, N.dusk);
static readonly Lit L59 = new Lit(N.home, N.main, N.mist, N.down, N.holl, N.fair, N.reed, N.wick, N.gale, N.dusk, N.hush);
static readonly Lit L60 = new Lit(N.broad, N.pine, N.every);
static readonly Lit L61 = new Lit(N.dune, N.bub, N.rime, N.gliss, N.cinder, N.prism, N.sun, N.tide, N.moon);
static readonly Lit L62 = new Lit(N.windmill, N.lighthouse, N.water, N.grassMeshes, N.decoClouds);
static readonly Lit L63 = new Lit(N.y, N.r, N.g, N.b, N.grow);
static readonly Lit L64 = new Lit(N.y, N.id, N.region);
static readonly Lit L65 = new Lit(N.color, N.grow);
static readonly Lit L66 = new Lit(N.NR, N.NS, N.y, N.col, N.grow);
static readonly Lit L67 = new Lit(N.vertexColors);
static readonly Lit L68 = new Lit(N.vertexColors, N.flatShading);
static readonly Lit L69 = new Lit(N.x, N.z, N.r, N.top);
static readonly Lit L70 = new Lit(N.x, N.z, N.R, N.isle, N.thin);
static readonly Lit L71 = new Lit(N.isl, N.grp, N.w, N.done);
static readonly Lit L72 = new Lit(N.id, N.cx, N.cy, N.cz, N.R, N.depth, N.seed, N.wob, N.grass, N.paths, N.h);
static readonly Lit L73 = new Lit(N.a, N.b, N.rocks);
static readonly Lit L74 = new Lit(N.x, N.z, N.r, N.top, N.cr);
static readonly Lit L75 = new Lit(N.x, N.z, N.r, N.top, N.cr, N.ctop);
static readonly Lit L76 = new Lit(N.isl, N.S, N.w, N.R, N.n, N.count, N.blades);
static readonly Lit L77 = new Lit(N.p, N.lv, N.c);
static readonly Lit L78 = new Lit(N.emissive, N.vertexColors, N.side);
static readonly Lit L79 = new Lit(N.color);
static readonly Lit L80 = new Lit(N.a, N.b, N.w);
static readonly Lit L81 = new Lit(N.pos, N.@out);
static readonly Lit L82 = new Lit(N.color, N.flatShading);
static readonly Lit L83 = new Lit(N.transparent, N.depthWrite, N.side, N.blending, N.fog, N.uniforms, N.vertexShader, N.fragmentShader);
static readonly Lit L84 = new Lit(N.uTime);
static readonly Lit L85 = new Lit(N.color, N.transparent, N.opacity, N.blending, N.depthWrite, N.side, N.fog);
static readonly Lit L86 = new Lit(N.color, N.emissive);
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
public static Val WICK_116;
public static Val REED_119;
public static Val DOWN_121;
public static Val HOLL_123;
public static Val FAIR_125;
public static Val ISLANDS_127;
public static Val ROADS_128;
public static Val byId_129;
public static Val REGION_130;
public static Val LEVELS_132;
public static double CELL_139;
public static Val NONE_140;
public static Val near_141;
public static Val LANES_150;
public static Val colliders_152;
public static Val ramps_153;
public static Val PAL_156;
public static Val tmpC_158;
public static Val FOREST_160;
public static Val GROUND_OF_161;
public static Val FULL_162;
public static Val world_167;
public static Val FA_168;
static Arr kept312;
static Arr kept313;
static Arr kept314;
static Arr kept315;
static Arr kept316;
static Arr kept317;
static Arr kept318;
static Arr kept319;
static Arr kept320;
static Arr kept321;
static Arr kept322;
static Arr kept323;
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
static Val wickH_118_c; public static Val wickH_118_v { get { if (!J.NN(wickH_118_c)) wickH_118_c = J.F2((_, a0, a1) => wickH_118(a0, a1)); return wickH_118_c; } }
static Val reedH_120_c; public static Val reedH_120_v { get { if (!J.NN(reedH_120_c)) reedH_120_c = J.F2((_, a0, a1) => reedH_120(a0, a1)); return reedH_120_c; } }
static Val downH_122_c; public static Val downH_122_v { get { if (!J.NN(downH_122_c)) downH_122_c = J.F2((_, a0, a1) => downH_122(a0, a1)); return downH_122_c; } }
static Val hollH_124_c; public static Val hollH_124_v { get { if (!J.NN(hollH_124_c)) hollH_124_c = J.F2((_, a0, a1) => hollH_124(a0, a1)); return hollH_124_c; } }
static Val fairH_126_c; public static Val fairH_126_v { get { if (!J.NN(fairH_126_c)) fairH_126_c = J.F2((_, a0, a1) => fairH_126(a0, a1)); return fairH_126_c; } }
static Val regionAt_135_c; public static Val regionAt_135_v { get { if (!J.NN(regionAt_135_c)) regionAt_135_c = J.F3((_, a0, a1, a2) => regionAt_135(J.N(a0), J.N(a1), a2)); return regionAt_135_c; } }
static Val groundAt_143_c; public static Val groundAt_143_v { get { if (!J.NN(groundAt_143_c)) groundAt_143_c = J.F3((_, a0, a1, a2) => groundAt_143(J.N(a0), J.N(a1), (J.Def(a2) ? J.N(a2) : 1000000000d))); return groundAt_143_c; } }
static Val P_145_c; public static Val P_145_v { get { if (!J.NN(P_145_c)) P_145_c = J.F4((_, a0, a1, a2, a3) => P_145(a0, J.N(a1), J.N(a2), (J.Def(a3) ? J.N(a3) : 0d))); return P_145_c; } }
static Val worldKey_170_c; public static Val worldKey_170_v { get { if (!J.NN(worldKey_170_c)) worldKey_170_c = J.F1((_, a0) => worldKey_170(a0)); return worldKey_170_c; } }
internal static bool begun;
// As before the first start: nothing of the last one is held on to.
public static void Again() { begun = false; HX_20 = default(Val); HZ_21 = default(Val); HV_22 = default(Val); SC_28 = default(double); MAIN_29 = default(Val); CINDER_30 = default(Val); CSPOUT_31 = default(Val); CRAFT_32 = default(Val); CHOLLOW_33 = default(Val); CINDER_ISLES_34 = default(Val); RIME_35 = default(Val); CLOCK_36 = default(Val); BLOOM_38 = default(Val); BMESAS_39 = default(Val); MOON_40 = default(Val); MOON_ISLETS_41 = default(Val); SPIRE_42 = default(Val); DUNE_43 = default(Val); DPITS_44 = default(Val); STORM_45 = default(Val); ROLL_46 = default(Val); RING_47 = default(Val); YEAR_48 = default(Val); TIND_49 = default(Val); WOOL_50 = default(Val); TRUN_51 = default(Val); LODE_52 = default(Val); SWAY_53 = default(Val); GLISS_54 = default(Val); MUM_55 = default(Val); SPAN_56 = default(Val); SLIP_57 = default(Val); WEIR_58 = default(Val); TEE_59 = default(Val); BUB_60 = default(Val); CAP_61 = default(Val); ECHO_62 = default(Val); PRISM_63 = default(Val); SOLO_64 = default(Val); SUN_65 = default(Val); SCOURTS_66 = default(Val); TIDE_67 = default(Val); TSHRINES_68 = default(Val); TBARS_69 = default(Val); TSEA_70 = default(Val); CTOWERS_71 = default(Val); CPIVOT_72 = default(Val); RLAKE_73 = default(Val); RMESA_74 = default(Val); RSPIRE_75 = default(Val); MIST_76 = default(Val); HUSH_77 = default(Val); GALE_78 = default(Val); DUSK_79 = default(Val); CRESTS_80 = default(Val); HUSH_TIERS_81 = default(Val); ARENA_R_82 = default(double); ARENA_Y_83 = default(double); POND_84 = default(Val); LAKE_85 = default(Val); WATERS_86 = default(Val); YR_87 = default(Val); TF_90 = default(Val); WF_91 = default(Val); WO_92 = default(Val); TR_94 = default(Val); LD_95 = default(Val); SD_97 = default(Val); MF_99 = default(Val); MUM_BARE_100 = default(Val); GL_103 = default(Val); glissRects_104 = default(Val); SP_109 = default(Val); SW_111 = default(Val); WICK_116 = default(Val); REED_119 = default(Val); DOWN_121 = default(Val); HOLL_123 = default(Val); FAIR_125 = default(Val); ISLANDS_127 = default(Val); ROADS_128 = default(Val); byId_129 = default(Val); REGION_130 = default(Val); LEVELS_132 = default(Val); CELL_139 = default(double); NONE_140 = default(Val); near_141 = default(Val); LANES_150 = default(Val); colliders_152 = default(Val); ramps_153 = default(Val); PAL_156 = default(Val); tmpC_158 = default(Val); FOREST_160 = default(Val); GROUND_OF_161 = default(Val); FULL_162 = default(Val); world_167 = default(Val); FA_168 = default(Val); }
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
HUSH_TIERS_81 = J.M(J.A(200d, 164d, 128d, 92d), N.map, ref S[1], J.F2((_1, deg_208, k_209) => J.O(L8, ("h" + J.S(J.Add(k_209, (Val)(1d)))), (Lib.Cos(((J.N(deg_208) * Math.PI) / 180d)) * 30d), (Lib.Sin(((J.N(deg_208) * Math.PI) / 180d)) * 30d), (6.5d * J.N(J.Add(k_209, (Val)(1d)))), 7.5d)));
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
{ Val L_277 = J.Get(GL_103, N.light, ref S[4]);
Val y_278 = J.Get(GL_103, N.@base, ref S[5]);
_ = Lib.Object_assign(J.Get(GL_103, N.rinks, ref S[6]), J.O(L33, J.O(L34, (J.Xn(L_277, ref S[7]) - 10.5d), (J.Zn(L_277, ref S[8]) + 2d), y_278, J.A("......P", ".......", "ooooooo", ".......", "#...B..", ".......", ".......")), J.O(L34, (J.Xn(L_277, ref S[9]) - 10.5d), (J.Zn(L_277, ref S[10]) - 25d), J.Add(y_278, J.Get(L_277, N.F1, ref S[11])), J.A("..B#...", ".......", "#...#..", "..#....", "...#...", ".......", ".......")), J.O(L34, (J.Xn(L_277, ref S[12]) - 10.5d), (J.Zn(L_277, ref S[13]) + 5d), J.Add(y_278, J.Get(L_277, N.F2, ref S[14])), J.A(".....B.", ".......", "...P...", "..#.#..", "P...#.B", ".......", "......."))));
}
glissRects_104 = (Val)J.O0();
SP_109 = J.O(L35, 1.5d, J.O(L12, 28d, (-2d), 8d, 14d), J.O(L12, (-22d), 4d, 12d, 8d), J.O(L12, (-10d), (-24d), 3.2d, 8d), J.O(L1, 12d, 22d), J.O(L1, (-20d), 24d), J.A(J.A(0d, 36d, 8d), J.A(12d, 22d, 6d), J.A((-10d), (-24d), 19d), J.A((-20d), 24d, 10d), J.A(4d, 6d, 6d), J.A(0d, (-40d), 6d)));
SW_111 = J.O(L36, 1.5d, J.O(L1, 26d, (-4d)), J.O(L1, (-20d), (-16d)), J.O(L1, (-12d), 22d), J.A(J.A(26d, (-4d), 13d), J.A((-20d), (-16d), 11d), J.A(0d, (-36d), 8d), J.A((-36d), 0d, 8d), J.A((-12d), 22d, 6d)));
WICK_116 = J.O(L37, 4d, 12d, (-385d), 104d, J.O(L1, (-52d), (-46d)), J.O(L12, 58d, (-40d), 17d, 17d), J.O(L1, 0d, (-4d)), J.O(L1, 0d, 78d), J.O(L1, 46d, 22d), "main", J.A(J.A((-52d), 26d, 26d, 17d, 0.3d), J.A(30d, 56d, 21d, 12d, (-0.4d)), J.A((-20d), 62d, 13d, 9d, 0.2d)), J.A(J.A(8d, 40d), J.A(44d, 38d), J.A(78d, 16d), J.A(84d, (-18d)), J.A(44d, (-70d)), J.A(8d, (-82d)), J.A((-28d), (-76d)), J.A((-78d), (-34d)), J.A((-86d), 6d), J.A((-76d), 44d), J.A((-34d), 50d)));
REED_119 = J.O(L38, 500d, 0d, 20d, 152d, J.O(L12, (-114d), 0d, 27d, 2.6d), J.O(L12, 74d, (-74d), 13d, 8d), J.O(L12, 56d, 64d, 5.2d, 25d), J.A(J.A((-22d), (-60d), 10d, 2.4d), J.A(8d, 40d, 11d, 2.8d), J.A(106d, 4d, 11d, 4.5d), J.A((-46d), 90d, 10d, 2.2d), J.A((-72d), (-92d), 9d, 3d), J.A(18d, (-116d), 9d, 2.6d), J.A(112d, 74d, 8d, 2.2d), J.A(56d, 64d, 9d, 1.4d), J.A(16d, 116d, 8d, 2d)));
DOWN_121 = J.O(L39, (-474d), 4d, 60d, 160d, J.O(L3, 124d, 0d, 20d), J.O(L1, (-10d), (-6d)), J.O(L3, (-74d), 62d, 40d));
HOLL_123 = J.O(L40, 20d, (-2d), 432d, 112d, 4.4d, J.O(L12, 0d, (-80d), 24d, 7.4d), J.O(L12, 0d, 34d, 11d, 0.9d), J.A(J.A((-44d), (-18d), 8d, 6.2d), J.A(38d, (-10d), 7d, 5.9d), J.A((-36d), 52d, 8d, 6.2d), J.A(46d, 50d, 8d, 6.3d), J.A(4d, (-30d), 6d, 5.7d)));
FAIR_125 = J.O(L41, 300d, 8d, (-430d), 92d);
ISLANDS_127 = (Val)J.A0().Add(J.O(L42, "home", 0d, 0d, 0d, 19d, 16d, 1d, 0.07d, 1d, J.F2((_2, x_389, z_390) => (Val)((((fbm_25(((J.N(x_389) * 0.09d) + 3d), (J.N(z_390) * 0.09d)) - 0.5d) * 0.9d) + (1.5d * g_26(J.N(J.Add(x_389, (Val)(6d))), J.N(J.Add(z_390, (Val)(3d))), 5d))))), J.A(J.A(J.A(4d, 9d), J.A(1d, 2d), J.A(0d, (-8d)), J.A(0d, (-19d))), J.A(J.A(1d, 2d), J.A((-4d), (-1d)))))).Add(J.O(L42, "keep", 5d, 0.1d, 25d, 8.5d, 9d, 5d, 0.06d, 1d, J.F2((_3, x_391, z_392) => (Val)((0.3d * g_26(J.N(x_391), J.N(z_392), 5d)))), J.A(J.A(J.A(0d, (-8.5d)), J.A(0d, 0d))))).Add(J.O(L43, "main", SC_28, J.X(MAIN_29, ref S[15]), J.Y(MAIN_29, ref S[16]), J.Z(MAIN_29, ref S[17]), 52d, 34d, 2d, 0.09d, 1d, J.F2((_4, x_393, z_394) => (Val)((((((((fbm_25(((J.N(x_393) * 0.045d) + 10d), ((J.N(z_394) * 0.045d) + 3d)) - 0.5d) * 2.2d) + (13d * g_26(J.N(J.Add(x_393, (Val)(26d))), J.N(J.Add(z_394, (Val)(8d))), 11d))) + (2.4d * sstep_27(13d, 8d, Lib.Hypot(J.N(x_393), J.N(z_394))))) - (3.2d * g_26((J.N(x_393) - 24d), (J.N(z_394) - 12d), 7d))) + (4d * g_26((J.N(x_393) - 22d), J.N(J.Add(z_394, (Val)(30d))), 9d))) + (3d * g_26(J.N(J.Add(x_393, (Val)(4d))), J.N(J.Add(z_394, (Val)(40d))), 10d))))), J.A(J.A(J.A(0d, 52d), J.A(2d, 40d), J.A(5d, 30d), J.A(2d, 16d), J.A(0d, 8d)), J.A(J.A(2d, 16d), J.A((-10d), 10d), J.A((-18d), 2d), J.A((-24d), (-6d))), J.A(J.A(0d, (-8d)), J.A(2d, (-22d)), J.A((-2d), (-36d))), J.A(J.A(4d, (-6d)), J.A(14d, (-18d)), J.A(20d, (-27d))), J.A(J.A(5d, 30d), J.A(13d, 26d))))).Add(J.O(L42, "perch", ((J.Xn(MAIN_29, ref S[18]) - (26d * SC_28)) - 38d), 9d, ((J.Zn(MAIN_29, ref S[19]) - (8d * SC_28)) - 2d), 8d, 9d, 3d, 0.1d, 1d, J.F2((_5, x_395, z_396) => (Val)((((fbm_25((J.N(x_395) * 0.2d), (J.N(z_396) * 0.2d)) - 0.5d) * 0.6d) + (0.8d * g_26(J.N(x_395), J.N(z_396), 3d))))), J.A())).Add(J.O(L42, "step1", ((J.Xn(MAIN_29, ref S[20]) + (30d * SC_28)) + 3d), 8.4d, ((J.Zn(MAIN_29, ref S[21]) + (24d * SC_28)) - 2d), 2.7d, 3.5d, 4d, 0.12d, 0d, J.F0((_6) => (Val)(0d)), J.A())).Add(J.O(L42, "step2", ((J.Xn(MAIN_29, ref S[22]) + (30d * SC_28)) + 7d), 11.1d, ((J.Zn(MAIN_29, ref S[23]) + (24d * SC_28)) - 9d), 2.7d, 3.5d, 5d, 0.12d, 0d, J.F0((_7) => (Val)(0d)), J.A())).Add(J.O(L42, "crown", ((J.Xn(MAIN_29, ref S[24]) + (30d * SC_28)) + 1d), 13.6d, ((J.Zn(MAIN_29, ref S[25]) + (24d * SC_28)) - 16d), 6d, 7d, 6d, 0.1d, 1d, J.F2((_8, x_397, z_398) => (Val)((0.7d * g_26(J.N(x_397), J.N(z_398), 2.5d)))), J.A())).Add(J.O(L43, "mist", SC_28, J.X(MIST_76, ref S[26]), J.Y(MIST_76, ref S[27]), J.Z(MIST_76, ref S[28]), 44d, 30d, 7d, 0.09d, 1d, J.F2((_9, x_399, z_400) => { double d_401 = Lib.Hypot(J.N(x_399), J.N(z_400));
return (Val)(((((((fbm_25(((J.N(x_399) * 0.05d) + 30d), ((J.N(z_400) * 0.05d) + 8d)) - 0.5d) * 2d) - (7.5d * sstep_27(19d, 12d, d_401))) + (8.3d * sstep_27(6.5d, 3.2d, d_401))) + (5d * g_26((J.N(x_399) - 24d), J.N(J.Add(z_400, (Val)(22d))), 8d))) + (3.5d * g_26(J.N(J.Add(x_399, (Val)(20d))), (J.N(z_400) - 26d), 9d))));
}), J.A(J.A(J.A((-44d), 0d), J.A((-32d), 2d), J.A((-24d), 5d)), J.A(J.A((-24d), 5d), J.A((-20d), 17d), J.A((-6d), 26d), J.A(4d, 28d)), J.A(J.A((-24d), 5d), J.A((-22d), (-10d)), J.A((-12d), (-24d)), J.A(0d, (-30d)), J.A(14d, (-27d)))))).Add(J.O(L43, "hush", SC_28, J.X(HUSH_77, ref S[29]), J.Y(HUSH_77, ref S[30]), J.Z(HUSH_77, ref S[31]), 34d, 26d, 9d, 0.08d, 1d, J.F2((_10, x_402, z_403) => (Val)((((fbm_25(((J.N(x_402) * 0.06d) + 50d), ((J.N(z_403) * 0.06d) + 9d)) - 0.5d) * 1.6d) + (1.4d * sstep_27(10d, 5d, Lib.Hypot(J.N(x_402), J.N(z_403))))))), J.A(J.A(J.A((-34d), 0d), J.A((-24d), 0d), J.A((-15d), (-2d)))))).AddAll(J.M(HUSH_TIERS_81, N.map, ref S[32], J.F2((_11, t_404, k_405) => J.O(L42, J.Get(t_404, N.id, ref S[33]), (J.Xn(HUSH_77, ref S[34]) + J.Gn(t_404, N.lx, ref S[35])), (J.Yn(HUSH_77, ref S[36]) + J.Yn(t_404, ref S[37])), (J.Zn(HUSH_77, ref S[38]) + J.Gn(t_404, N.lz, ref S[39])), J.Get(t_404, N.R, ref S[40]), 6d, J.Add((Val)(30d), k_405), 0.09d, 1d, J.F2((_12, x_406, z_407) => (Val)((0.4d * g_26(J.N(x_406), J.N(z_407), 3d)))), J.A())))).Add(J.O(L43, "arena", SC_28, J.X(HUSH_77, ref S[41]), (J.Yn(HUSH_77, ref S[42]) + ARENA_Y_83), J.Z(HUSH_77, ref S[43]), 15d, 9d, 15d, 0.04d, 1d, J.F2((_13, x_408, z_409) => (Val)(((fbm_25((J.N(x_408) * 0.2d), (J.N(z_409) * 0.2d)) - 0.5d) * 0.3d))), J.A())).Add(J.O(L43, "gale", SC_28, J.X(GALE_78, ref S[44]), J.Y(GALE_78, ref S[45]), J.Z(GALE_78, ref S[46]), 40d, 30d, 16d, 0.09d, 1d, J.F2((_14, x_410, z_411) => (Val)(((((fbm_25(((J.N(x_410) * 0.05d) + 70d), ((J.N(z_411) * 0.05d) + 4d)) - 0.5d) * 2.6d) + (4.5d * g_26(J.N(J.Add(x_410, (Val)(24d))), (J.N(z_411) - 14d), 11d))) + (2d * sstep_27(11d, 7d, Lib.Hypot(J.N(x_410), J.N(z_411))))))), J.A(J.A(J.A(40d, 0d), J.A(26d, 0d), J.A(10d, 0d)), J.A(J.A(10d, 0d), J.A((-4d), (-6d)), J.A((-7d), (-9d))), J.A(J.A(10d, 0d), J.A(14d, 9d), J.A(15d, 15d)), J.A(J.A(14d, 9d), J.A(24d, 8d))))).AddAll(J.M(CRESTS_80, N.map, ref S[47], J.F2((_15, c_412, k_413) => J.O(L42, J.Get(c_412, N.id, ref S[48]), (J.Xn(GALE_78, ref S[49]) + J.Gn(c_412, N.lx, ref S[50])), (J.Yn(GALE_78, ref S[51]) + J.Yn(c_412, ref S[52])), (J.Zn(GALE_78, ref S[53]) + J.Gn(c_412, N.lz, ref S[54])), J.Get(c_412, N.R, ref S[55]), 6d, J.Add((Val)(40d), k_413), 0.09d, 1d, J.F2((_16, x_414, z_415) => (Val)((0.4d * g_26(J.N(x_414), J.N(z_415), 3d)))), J.A())))).Add(J.O(L43, "dusk", SC_28, J.X(DUSK_79, ref S[56]), J.Y(DUSK_79, ref S[57]), J.Z(DUSK_79, ref S[58]), 42d, 28d, 17d, 0.09d, 1d, J.F2((_17, x_416, z_417) => (Val)((((fbm_25(((J.N(x_416) * 0.06d) + 90d), ((J.N(z_417) * 0.06d) + 2d)) - 0.5d) * 1.8d) + (2.6d * g_26(J.N(x_416), (J.N(z_417) - 33d), 8d))))), J.A(J.A(J.A(0d, (-42d)), J.A(0d, (-31d)), J.A(0d, (-19d)), J.A(0d, (-6d))), J.A(J.A(0d, (-19d)), J.A((-10d), (-12d)), J.A((-18d), (-9d)), J.A((-26d), (-6d))), J.A(J.A(0d, (-19d)), J.A(9d, (-10d)), J.A(17d, (-4d)), J.A(26d, 2d)), J.A(J.A(0d, (-6d)), J.A((-4d), 14d), J.A(2d, 24d), J.A(0d, 33d))))).Add(J.O(L44, "cinder", SC_28, J.X(CINDER_30, ref S[59]), J.Y(CINDER_30, ref S[60]), J.Z(CINDER_30, ref S[61]), 44d, 34d, 61d, 0.1d, 0d, "cinder", J.F2((_18, x_418, z_419) => (Val)(((((((fbm_25(((J.N(x_418) * 0.06d) + 11d), ((J.N(z_419) * 0.06d) + 5d)) - 0.5d) * 2.4d) + (3d * sstep_27(13d, 6d, Lib.Hypot(J.N(x_418), J.N(z_419))))) + (9d * g_26(J.N(J.Add(x_418, (Val)(30d))), J.N(J.Add(z_419, (Val)(22d))), 7d))) + (6d * g_26((J.N(x_418) - 33d), J.N(J.Add(z_419, (Val)(18d))), 6d))) + (2.5d * g_26((J.N(x_418) - 18d), (J.N(z_419) - 26d), 8d))))), J.A(J.A(J.A(0d, 44d), J.A(0d, 30d), J.A(2d, 18d), J.A(0d, 8d)), J.A(J.A(0d, 8d), J.A((-14d), (-6d)), J.A((-26d), (-14d))), J.A(J.A(0d, 8d), J.A(14d, (-6d)), J.A(26d, (-14d))), J.A(J.A(0d, 8d), J.A(0d, (-20d)), J.A(0d, (-32d)))))).Add(J.O(L44, "rime", SC_28, J.X(RIME_35, ref S[62]), J.Y(RIME_35, ref S[63]), J.Z(RIME_35, ref S[64]), 46d, 34d, 71d, 0.08d, 0d, "rime", J.F2((_19, x_420, z_421) => { double dl_422 = Lib.Hypot((J.N(x_420) - J.Xn(RLAKE_73, ref S[65])), (J.N(z_421) - J.Zn(RLAKE_73, ref S[66])));
return (Val)(((((((((fbm_25(((J.N(x_420) * 0.06d) + 51d), ((J.N(z_421) * 0.06d) + 3d)) - 0.5d) * 1.8d) + (2d * sstep_27(11d, 5d, Lib.Hypot(J.N(x_420), J.N(z_421))))) - (4.2d * sstep_27((J.Gn(RLAKE_73, N.r, ref S[67]) + 2d), (J.Gn(RLAKE_73, N.r, ref S[68]) - 1d), dl_422))) + (4.2d * sstep_27(J.N(J.Add(J.Get(RLAKE_73, N.isle, ref S[69]), (Val)(1.5d))), (J.N(J.Get(RLAKE_73, N.isle, ref S[70])) - 0.5d), dl_422))) + (4d * g_26(J.N(J.Add(x_420, (Val)(22d))), J.N(J.Add(z_421, (Val)(30d))), 7d))) + (3.5d * g_26((J.N(x_420) - 24d), (J.N(z_421) - 30d), 8d))) + (2.5d * g_26(J.N(J.Add(x_420, (Val)(34d))), (J.N(z_421) - 24d), 6d))));
}), J.A(J.A(J.A(0d, 46d), J.A(0d, 30d), J.A(0d, 8d)), J.A(J.A(0d, (-6d)), J.A(0d, (-24d)), J.A(0d, (-40d))), J.A(J.A((-6d), 2d), J.A((-18d), (-2d))), J.A(J.A(6d, 2d), J.A(12d, 2d)), J.A(J.A(0d, 22d), J.A((-12d), 20d))))).Add(J.O(L45, "clock", SC_28, J.X(CLOCK_36, ref S[71]), J.Y(CLOCK_36, ref S[72]), J.Z(CLOCK_36, ref S[73]), 40d, 34d, 81d, 0.08d, 1d, 0.62d, "clock", J.F2((_20, x_423, z_424) => (Val)((((((fbm_25(((J.N(x_423) * 0.07d) + 61d), ((J.N(z_424) * 0.07d) + 9d)) - 0.5d) * 1.6d) + (1.6d * sstep_27(10d, 5d, Lib.Hypot(J.N(x_423), J.N(z_424))))) + (3d * g_26(J.N(J.Add(x_423, (Val)(20d))), (J.N(z_424) - 26d), 6d))) + (2.5d * g_26((J.N(x_423) - 26d), (J.N(z_424) - 22d), 5d))))), J.A(J.A(J.A(0d, 40d), J.A(0d, 24d), J.A(0d, 7d)), J.A(J.A((-6d), 0d), J.A((-18d), (-2d))), J.A(J.A(6d, 0d), J.A(18d, (-2d))), J.A(J.A(0d, (-7d)), J.A(0d, (-26d)))))).Add(J.O(L44, "tide", SC_28, J.X(TIDE_67, ref S[74]), J.Y(TIDE_67, ref S[75]), J.Z(TIDE_67, ref S[76]), 44d, 30d, 91d, 0.04d, 0d, "tide", J.F2((_21, x_425, z_426) => { double r_427 = Lib.Hypot(J.N(x_425), J.N(z_426));
double bar_428 = 0d;
{ Arr t1 = J.It(TBARS_69); for (int it1 = 0; it1 < t1.n; it1++) { Val b_431 = t1.a[it1];
{ { double k_432 = 1d;
for (; (k_432 < J.Len(b_431)); k_432++) { { _ = (bar_428 = Lib.Max(bar_428, (1d - sstep_27(1.2d, 2.6d, tseg_37(J.N(x_425), J.N(z_426), J.At(b_431, (k_432 - 1d)), J.At(b_431, k_432))))));
} } }
} } }
double cw_429 = (1d - sstep_27(1.4d, 2.6d, tseg_37(J.N(x_425), J.N(z_426), J.A(0d, 40d), J.A(0d, 11d))));
double rock_430 = 0d;
{ Arr t2 = J.It(TSHRINES_68); for (int it2 = 0; it2 < t2.n; it2++) { Val t_433 = t2.a[it2];
{ _ = (rock_430 = Lib.Max(rock_430, sstep_27(5.5d, 3.4d, Lib.Hypot((J.N(x_425) - J.Xn(t_433, ref S[77])), (J.N(z_426) - J.Zn(t_433, ref S[78]))))));
} } }
return (Val)(Lib.Max(Lib.Max(Lib.Max(J.N(J.Add(J.Add(J.Add(J.Get(TSEA_70, N.bed, ref S[79]), (Val)(((fbm_25(((J.N(x_425) * 0.08d) + 7d), ((J.N(z_426) * 0.08d) + 3d)) - 0.5d) * 0.6d))), (Val)((6.2d * sstep_27(13d, 7d, r_427)))), (Val)((6.6d * sstep_27(32d, 36d, r_427))))), J.N(J.Add(J.Add(J.Get(TSEA_70, N.bed, ref S[80]), (Val)((2.4d * bar_428))), (Val)(((fbm_25((J.N(x_425) * 0.3d), (J.N(z_426) * 0.3d)) - 0.5d) * 0.2d))))), J.N(J.Add(J.Get(TSEA_70, N.bed, ref S[81]), (Val)((5.2d * cw_429))))), J.N(J.Add(J.Get(TSEA_70, N.bed, ref S[82]), (Val)((7.4d * rock_430))))));
}), J.A())).Add(J.O(L44, "sun", SC_28, J.X(SUN_65, ref S[83]), J.Y(SUN_65, ref S[84]), J.Z(SUN_65, ref S[85]), 46d, 34d, 131d, 0.03d, 0d, "sun", J.F2((_22, x_434, z_435) => { double r_436 = Lib.Hypot(J.N(x_434), J.N(z_435));
double court_437 = 0d;
{ Arr t3 = J.It(SCOURTS_66); for (int it3 = 0; it3 < t3.n; it3++) { Val c_439 = t3.a[it3];
{ _ = (court_437 = Lib.Max(court_437, (1d - sstep_27(10d, 12.5d, Lib.Hypot((J.N(x_434) - J.Xn(c_439, ref S[86])), (J.N(z_435) - J.Zn(c_439, ref S[87])))))));
} } }
double base_438 = ((((fbm_25(((J.N(x_434) * 0.06d) + 13d), ((J.N(z_435) * 0.06d) + 5d)) - 0.5d) * 2.4d) + (1.2d * sstep_27(30d, 42d, r_436))) + (2.2d * g_26(J.N(x_434), J.N(J.Add(z_435, (Val)(40d))), 5d)));
return (Val)(((base_438 * (1d - court_437)) + (2.6d * sstep_27(15d, 11d, r_436))));
}), J.A(J.A(J.A(0d, 44d), J.A(0d, 12d)), J.A(J.A(0d, (-12d)), J.A(0d, (-17d))), J.A(J.A(10d, 6d), J.A(16d, 9d)), J.A(J.A((-10d), 6d), J.A((-16d), 9d))))).Add(J.O(L42, "spire", J.X(SPIRE_42, ref S[88]), J.Y(SPIRE_42, ref S[89]), J.Z(SPIRE_42, ref S[90]), 11d, 18d, 171d, 0.08d, 1d, J.F2((_23, x_440, z_441) => (Val)((0.5d * g_26(J.N(x_440), J.N(z_441), 5d)))), J.A())).Add(J.O(L45, "storm", SC_28, J.X(STORM_45, ref S[91]), J.Y(STORM_45, ref S[92]), J.Z(STORM_45, ref S[93]), 44d, 34d, 181d, 0.1d, 1d, 0.62d, "storm", J.F2((_24, x_442, z_443) => (Val)(((((fbm_25(((J.N(x_442) * 0.07d) + 3d), ((J.N(z_443) * 0.07d) + 17d)) - 0.5d) * 3d) + (0.9d * sstep_27(30d, 42d, Lib.Hypot(J.N(x_442), J.N(z_443))))) + (1.4d * g_26(J.N(x_442), J.N(z_443), 6d))))), J.A())).Add(J.O(L44, "prism", SC_28, J.X(PRISM_63, ref S[94]), J.Y(PRISM_63, ref S[95]), J.Z(PRISM_63, ref S[96]), 44d, 32d, 191d, 0.08d, 0d, "prism", J.F2((_25, x_444, z_445) => (Val)(((((fbm_25(((J.N(x_444) * 0.06d) + 9d), ((J.N(z_445) * 0.06d) + 4d)) - 0.5d) * 2.4d) + (0.9d * sstep_27(30d, 42d, Lib.Hypot(J.N(x_444), J.N(z_445))))) + (1.2d * g_26(J.N(x_444), J.N(z_445), 6d))))), J.A())).Add(J.O(L45, "echo", SC_28, J.X(ECHO_62, ref S[97]), J.Y(ECHO_62, ref S[98]), J.Z(ECHO_62, ref S[99]), 44d, 30d, 211d, 0.09d, 1d, 0.62d, "echo", J.F2((_26, x_446, z_447) => (Val)(((((fbm_25(((J.N(x_446) * 0.05d) + 3d), ((J.N(z_447) * 0.05d) + 7d)) - 0.5d) * 2.2d) + (1.1d * sstep_27(30d, 42d, Lib.Hypot(J.N(x_446), J.N(z_447))))) + (1.2d * g_26(J.N(x_446), J.N(z_447), 6d))))), J.A())).Add(J.O(L45, "cap", SC_28, J.X(CAP_61, ref S[100]), J.Y(CAP_61, ref S[101]), J.Z(CAP_61, ref S[102]), 44d, 30d, 233d, 0.09d, 1d, 0.62d, "cap", J.F2((_27, x_448, z_449) => (Val)(((((fbm_25(((J.N(x_448) * 0.055d) + 5d), ((J.N(z_449) * 0.055d) + 1d)) - 0.5d) * 2d) + (0.9d * sstep_27(30d, 42d, Lib.Hypot(J.N(x_448), J.N(z_449))))) + (1.2d * g_26(J.N(x_448), J.N(z_449), 6d))))), J.A())).Add(J.O(L46, "capW", (J.Xn(CAP_61, ref S[103]) - 90d), J.Y(CAP_61, ref S[104]), J.Z(CAP_61, ref S[105]), 8d, 14d, 237d, 0.1d, 0d, "cap", J.F2((_28, x_450, z_451) => (Val)((0.4d * g_26(J.N(x_450), J.N(z_451), 4d)))), J.A())).Add(J.O(L44, "bub", SC_28, J.X(BUB_60, ref S[106]), J.Y(BUB_60, ref S[107]), J.Z(BUB_60, ref S[108]), 44d, 30d, 251d, 0.1d, 0d, "bub", J.F2((_29, x_452, z_453) => (Val)(((((fbm_25(((J.N(x_452) * 0.05d) + 9d), ((J.N(z_453) * 0.05d) + 3d)) - 0.5d) * 1.6d) + (0.7d * sstep_27(32d, 42d, Lib.Hypot(J.N(x_452), J.N(z_453))))) + (1d * g_26(J.N(x_452), J.N(z_453), 6d))))), J.A())).Add(J.O(L44, "tee", SC_28, J.X(TEE_59, ref S[109]), J.Y(TEE_59, ref S[110]), J.Z(TEE_59, ref S[111]), 44d, 30d, 271d, 0.08d, 1d, "tee", J.F2((_30, x_454, z_455) => (Val)(((((fbm_25(((J.N(x_454) * 0.04d) + 2d), ((J.N(z_455) * 0.04d) + 7d)) - 0.5d) * 2.2d) + (0.5d * sstep_27(30d, 42d, Lib.Hypot(J.N(x_454), J.N(z_455))))) + (1d * g_26(J.N(x_454), J.N(z_455), 6d))))), J.A())).Add(J.O(L44, "roll", SC_28, J.X(ROLL_46, ref S[112]), J.Y(ROLL_46, ref S[113]), J.Z(ROLL_46, ref S[114]), 44d, 30d, 283d, 0.06d, 1d, "roll", J.F2((_31, x_456, z_457) => { double d_458 = Lib.Hypot(J.N(x_456), J.N(z_457));
return (Val)(((9d * (1d - sstep_27(3d, 27d, d_458))) + (((fbm_25(((J.N(x_456) * 0.05d) + 3d), ((J.N(z_457) * 0.05d) + 9d)) - 0.5d) * 0.25d) * sstep_27(24d, 30d, d_458))));
}), J.A())).Add(J.O(L44, "ring", SC_28, J.X(RING_47, ref S[115]), J.Y(RING_47, ref S[116]), J.Z(RING_47, ref S[117]), 44d, 30d, 293d, 0.07d, 1d, "ring", J.F2((_32, x_459, z_460) => { double d_461 = Lib.Hypot(J.N(x_459), J.N(z_460));
return (Val)(((3.5d * (1d - sstep_27(8d, 36d, d_461))) + ((((fbm_25(((J.N(x_459) * 0.06d) + 7d), ((J.N(z_460) * 0.06d) + 2d)) - 0.5d) * 2.2d) * sstep_27(6d, 14d, d_461)) * (1d - sstep_27(30d, 40d, d_461)))));
}), J.A())).Add(J.O(L46, "ringW", (J.Xn(RING_47, ref S[118]) - 108d), J.Y(RING_47, ref S[119]), J.Z(RING_47, ref S[120]), 10d, 14d, 297d, 0.07d, 1d, "ring", J.F0((_33) => (Val)(0d)), J.A())).Add(J.O(L46, "rollW", (J.Xn(ROLL_46, ref S[121]) - 90d), J.Y(ROLL_46, ref S[122]), J.Z(ROLL_46, ref S[123]), 10d, 14d, 287d, 0.06d, 1d, "roll", J.F0((_34) => (Val)(0d)), J.A())).Add(J.O(L47, "tind", SC_28, J.X(TIND_49, ref S[124]), J.Y(TIND_49, ref S[125]), J.Z(TIND_49, ref S[126]), 44d, 30d, 317d, 0.07d, 1d, true, "tind", tindH_115_v, J.A())).Add(J.O(L48, "tindN", J.X(TIND_49, ref S[127]), (J.Yn(TIND_49, ref S[128]) + 2d), (J.Zn(TIND_49, ref S[129]) - 253d), 8d, 14d, 319d, 0.06d, 1d, true, "tind", J.F0((_35) => (Val)(0d)), J.A())).Add(J.O(L48, "tindW", (J.Xn(TIND_49, ref S[130]) - 108d), (J.Yn(TIND_49, ref S[131]) + 2d), (J.Zn(TIND_49, ref S[132]) + 16d), 9d, 14d, 323d, 0.06d, 1d, true, "tind", J.F0((_36) => (Val)(0d)), J.A())).Add(J.O(L44, "trun", SC_28, J.X(TRUN_51, ref S[133]), J.Y(TRUN_51, ref S[134]), J.Z(TRUN_51, ref S[135]), 44d, 30d, 361d, 0.06d, 1d, "trun", trunH_113_v, J.A(J.A(J.A((-4d), 15.6d), J.A(0d, 13.2d), J.A(3d, 11.5d), J.A(12d, 6d)), J.A(J.A(0d, (-31d)), J.A(0d, (-44d))), J.A(J.A((-6d), (-12d)), J.A((-10d), (-11d)), J.A((-17d), (-8.4d)), J.A((-21d), (-4d)), J.A((-25d), 3d), J.A((-27d), 8.5d)), J.A(J.A((-17d), (-8.4d)), J.A((-22d), (-7.6d)), J.A((-28.5d), (-7d)), J.A((-33d), (-7.2d)), J.A((-44d), (-7d))), J.A(J.A((-28.5d), (-7d)), J.A((-31.5d), (-10.5d)), J.A((-34.5d), (-17d))), J.A(J.A(28d, 13.2d), J.A(28.2d, 15.6d), J.A(28.4d, 18.2d)), Lib.Array_from(J.O(L49, 13d), J.F2((_37, __462, k_463) => J.A((J.Xn(J.Get(TR_94, N.guard, ref S[136]), ref S[137]) + (Lib.Cos(((J.N(k_463) / 12d) * 6.2832d)) * J.Gn(TR_94, N.loopR, ref S[138]))), (J.Zn(J.Get(TR_94, N.guard, ref S[139]), ref S[140]) + (Lib.Sin(((J.N(k_463) / 12d) * 6.2832d)) * J.Gn(TR_94, N.loopR, ref S[141]))))))))).Add(J.O(L46, "trunN", J.X(TRUN_51, ref S[142]), (J.Yn(TRUN_51, ref S[143]) - 6d), (J.Zn(TRUN_51, ref S[144]) - 152d), 12d, 14d, 363d, 0.06d, 1d, "trun", J.F2((_38, x_464, z_465) => (Val)((0.2d * g_26(J.N(x_464), J.N(z_465), 5d)))), J.A())).Add(J.O(L44, "lode", SC_28, J.X(LODE_52, ref S[145]), J.Y(LODE_52, ref S[146]), J.Z(LODE_52, ref S[147]), 44d, 30d, 371d, 0.06d, 1d, "lode", lodeH_96_v, J.A())).Add(J.O(L46, "lodeN", J.X(LODE_52, ref S[148]), J.Y(LODE_52, ref S[149]), (J.Zn(LODE_52, ref S[150]) - 120d), 12d, 14d, 373d, 0.06d, 1d, "lode", J.F2((_39, x_466, z_467) => (Val)((0.3d * g_26(J.N(x_466), J.N(z_467), 5d)))), J.A())).Add(J.O(L44, "slip", SC_28, J.X(SLIP_57, ref S[151]), J.Y(SLIP_57, ref S[152]), J.Z(SLIP_57, ref S[153]), 44d, 30d, 383d, 0.05d, 1d, "slip", slipH_98_v, J.A())).Add(J.O(L46, "slipN", J.X(SLIP_57, ref S[154]), J.Add(J.Y(SLIP_57, ref S[155]), J.Get(SD_97, N.@base, ref S[156])), (J.Zn(SLIP_57, ref S[157]) - 94d), 10d, 14d, 389d, 0.05d, 1d, "slip", J.F2((_40, x_468, z_469) => (Val)((0.25d * g_26(J.N(x_468), J.N(z_469), 5d)))), J.A())).Add(J.O(L46, "slipS", (J.Xn(SLIP_57, ref S[158]) - 94d), J.Add(J.Add(J.Y(SLIP_57, ref S[159]), J.Get(SD_97, N.@base, ref S[160])), (Val)(9d)), J.Z(SLIP_57, ref S[161]), 6d, 24d, 397d, 0.04d, 1d, "slip", J.F0((_41) => (Val)(0d)), J.A())).Add(J.O(L46, "skiln", (J.Xn(SLIP_57, ref S[162]) + 112d), J.Y(SLIP_57, ref S[163]), (J.Zn(SLIP_57, ref S[164]) + 20d), 24d, 18d, 409d, 0.06d, 1d, "slip", J.F2((_42, x_470, z_471) => (Val)((0.3d * g_26(J.N(x_470), J.N(z_471), 7d)))), J.A())).Add(J.O(L46, "shoak", (J.Xn(SWAY_53, ref S[165]) + 112d), J.Y(SWAY_53, ref S[166]), (J.Zn(SWAY_53, ref S[167]) + 20d), 24d, 18d, 439d, 0.06d, 1d, "sway", J.F2((_43, x_472, z_473) => (Val)((0.3d * g_26(J.N(x_472), J.N(z_473), 7d)))), J.A())).Add(J.O(L44, "gliss", SC_28, J.X(GLISS_54, ref S[168]), J.Y(GLISS_54, ref S[169]), J.Z(GLISS_54, ref S[170]), 50d, 30d, 471d, 0.05d, 0d, "gliss", glissH_108_v, J.A(J.A(J.A(0d, 40d), J.A(0d, 26d))))).Add(J.O(L46, "glight", (J.Xn(GLISS_54, ref S[171]) + J.Xn(J.Get(GL_103, N.light, ref S[172]), ref S[173])), J.Add(J.Y(GLISS_54, ref S[174]), J.Get(GL_103, N.@base, ref S[175])), (J.Zn(GLISS_54, ref S[176]) + J.Zn(J.Get(GL_103, N.light, ref S[177]), ref S[178])), J.Get(J.Get(GL_103, N.light, ref S[179]), N.R, ref S[180]), 18d, 477d, 0.06d, 0d, "gliss", J.F0((_44) => (Val)(0d)), J.A())).Add(J.O(L46, "glissW", (J.Xn(GLISS_54, ref S[181]) - 200d), J.Add(J.Y(GLISS_54, ref S[182]), J.Get(GL_103, N.deck, ref S[183])), (J.Zn(GLISS_54, ref S[184]) - 38.5d), 10d, 16d, 473d, 0.05d, 0d, "gliss", J.F0((_45) => (Val)(0d)), J.A())).Add(J.O(L50, "mum", SC_28, J.X(MUM_55, ref S[185]), J.Y(MUM_55, ref S[186]), J.Z(MUM_55, ref S[187]), 44d, 30d, 461d, 0.05d, 1d, "mum", mumH_102_v, mumBare_101_v, J.A(J.A(J.A(0d, 38d), J.A(4d, 24d), J.A(6d, 16d)), J.A(J.A(6d, 16d), J.A(14d, 6d), J.A(21d, (-4d)), J.A(23.5d, (-6d))), J.A(J.A(6d, 16d), J.A((-2d), 0d), J.A((-3d), (-22d))), J.A(J.A(6d, 16d), J.A((-12d), 8d), J.A((-18d), 4d)), J.A(J.A(4d, 24d), J.A((-8d), 27d), J.A((-12d), 27d)), J.A(J.A(6d, 16d), J.A(14d, 24d), J.A(19d, 27d)), J.A(J.A((-12d), 8d), J.A((-18d), (-4d)), J.A((-22d), (-12d)))))).Add(J.O(L46, "mumW", (J.Xn(MUM_55, ref S[188]) - 132d), J.Add(J.Y(MUM_55, ref S[189]), J.Get(MF_99, N.@base, ref S[190])), (J.Zn(MUM_55, ref S[191]) + 4d), 10d, 16d, 463d, 0.05d, 1d, "mum", J.F2((_46, x_474, z_475) => (Val)((0.25d * g_26(J.N(x_474), J.N(z_475), 5d)))), J.A())).Add(J.O(L51, "mplay", (J.Xn(MUM_55, ref S[192]) + 124d), J.Add(J.Y(MUM_55, ref S[193]), J.Get(MF_99, N.@base, ref S[194])), (J.Zn(MUM_55, ref S[195]) + 12d), 24d, 18d, 467d, 0.06d, 1d, "mum", J.F2((_47, x_476, z_477) => (Val)((0.3d * g_26(J.N(x_476), J.N(z_477), 7d)))), J.F2((_48, x_478, z_479) => (Val)((Lib.Hypot(J.N(x_478), J.N(z_479)) < 21d))), J.A())).Add(J.O(L46, "sspin", (J.Xn(SPAN_56, ref S[196]) + 120d), J.Add(J.Y(SPAN_56, ref S[197]), J.Get(SP_109, N.@base, ref S[198])), (J.Zn(SPAN_56, ref S[199]) + 20d), 24d, 18d, 457d, 0.06d, 1d, "span", J.F2((_49, x_480, z_481) => (Val)((0.3d * g_26(J.N(x_480), J.N(z_481), 7d)))), J.A())).Add(J.O(L44, "span", SC_28, J.X(SPAN_56, ref S[200]), J.Y(SPAN_56, ref S[201]), J.Z(SPAN_56, ref S[202]), 44d, 30d, 449d, 0.05d, 1d, "span", spanH_110_v, J.A())).Add(J.O(L46, "spanN", J.X(SPAN_56, ref S[203]), (J.N(J.Add(J.Y(SPAN_56, ref S[204]), J.Get(SP_109, N.@base, ref S[205]))) - 13d), (J.Zn(SPAN_56, ref S[206]) - 150d), 8d, 30d, 451d, 0.04d, 1d, "span", J.F0((_50) => (Val)(0d)), J.A())).Add(J.O(L46, "spanP", (J.Xn(SPAN_56, ref S[207]) - 4d), (J.N(J.Add(J.Y(SPAN_56, ref S[208]), J.Get(SP_109, N.@base, ref S[209]))) - 12d), (J.Zn(SPAN_56, ref S[210]) - 184d), 5d, 36d, 453d, 0.03d, 0d, "span", J.F0((_51) => (Val)(0d)), J.A())).Add(J.O(L46, "spanW", (J.Xn(SPAN_56, ref S[211]) - 132d), J.Add(J.Y(SPAN_56, ref S[212]), J.Get(SP_109, N.@base, ref S[213])), (J.Zn(SPAN_56, ref S[214]) + 4d), 10d, 16d, 457d, 0.05d, 1d, "span", J.F2((_52, x_482, z_483) => (Val)((0.25d * g_26(J.N(x_482), J.N(z_483), 5d)))), J.A())).Add(J.O(L44, "sway", SC_28, J.X(SWAY_53, ref S[215]), J.Y(SWAY_53, ref S[216]), J.Z(SWAY_53, ref S[217]), 44d, 30d, 419d, 0.05d, 1d, "sway", swayH_112_v, J.A())).Add(J.O(L46, "swayN", J.X(SWAY_53, ref S[218]), J.Add(J.Add(J.Y(SWAY_53, ref S[219]), J.Get(SW_111, N.@base, ref S[220])), (Val)(12d)), (J.Zn(SWAY_53, ref S[221]) - 94d), 7d, 34d, 421d, 0.04d, 1d, "sway", J.F0((_53) => (Val)(0d)), J.A())).Add(J.O(L46, "swayW", (J.Xn(SWAY_53, ref S[222]) - 124d), J.Add(J.Y(SWAY_53, ref S[223]), J.Get(SW_111, N.@base, ref S[224])), J.Z(SWAY_53, ref S[225]), 10d, 14d, 431d, 0.05d, 1d, "sway", J.F2((_54, x_484, z_485) => (Val)((0.25d * g_26(J.N(x_484), J.N(z_485), 5d)))), J.A())).Add(J.O(L46, "swayP", (J.Xn(SWAY_53, ref S[226]) - 24d), J.Add(J.Y(SWAY_53, ref S[227]), J.Get(SW_111, N.@base, ref S[228])), (J.Zn(SWAY_53, ref S[229]) + 82d), 6d, 12d, 433d, 0.04d, 1d, "sway", J.F0((_55) => (Val)(0d)), J.A())).Add(J.O(L46, "slipW", (J.Xn(SLIP_57, ref S[230]) - 124d), J.Add(J.Y(SLIP_57, ref S[231]), J.Get(SD_97, N.@base, ref S[232])), J.Z(SLIP_57, ref S[233]), 10d, 14d, 401d, 0.05d, 1d, "slip", J.F2((_56, x_486, z_487) => (Val)((0.25d * g_26(J.N(x_486), J.N(z_487), 5d)))), J.A())).Add(J.O(L46, "lstar", (J.Xn(LODE_52, ref S[234]) + 112d), J.Y(LODE_52, ref S[235]), (J.Zn(LODE_52, ref S[236]) + 20d), 24d, 18d, 379d, 0.06d, 1d, "lode", J.F2((_57, x_488, z_489) => (Val)((0.3d * g_26(J.N(x_488), J.N(z_489), 6d)))), J.A())).Add(J.O(L46, "tround", (J.Xn(TRUN_51, ref S[237]) + 118d), J.Y(TRUN_51, ref S[238]), (J.Zn(TRUN_51, ref S[239]) + 24d), 24d, 18d, 367d, 0.06d, 1d, "trun", J.F2((_58, x_490, z_491) => (Val)((0.3d * g_26(J.N(x_490), J.N(z_491), 6d)))), J.A())).Add(J.O(L46, "trunW", (J.Xn(TRUN_51, ref S[240]) - 142d), (J.Yn(TRUN_51, ref S[241]) - 4d), (J.Zn(TRUN_51, ref S[242]) - 10d), 12d, 14d, 365d, 0.06d, 1d, "trun", J.F2((_59, x_492, z_493) => (Val)((0.2d * g_26(J.N(x_492), J.N(z_493), 5d)))), J.A())).Add(J.O(L44, "wool", SC_28, J.X(WOOL_50, ref S[243]), J.Y(WOOL_50, ref S[244]), J.Z(WOOL_50, ref S[245]), 44d, 30d, 351d, 0.06d, 1d, "wool", woolH_93_v, J.A())).Add(J.O(L46, "woolW", (J.Xn(WOOL_50, ref S[246]) - 150d), (J.Yn(WOOL_50, ref S[247]) + 1.5d), (J.Zn(WOOL_50, ref S[248]) + 8d), 12d, 14d, 353d, 0.06d, 1d, "wool", J.F2((_60, x_494, z_495) => (Val)((0.2d * g_26(J.N(x_494), J.N(z_495), 5d)))), J.A())).Add(J.O(L44, "weir", SC_28, J.X(WEIR_58, ref S[249]), J.Y(WEIR_58, ref S[250]), J.Z(WEIR_58, ref S[251]), 44d, 30d, 337d, 0.06d, 1d, "weir", weirH_114_v, Lib.Object_values(J.Get(WF_91, N.ch, ref S[252])))).Add(J.O(L46, "weirN", (J.Xn(WEIR_58, ref S[253]) + 10d), (J.Yn(WEIR_58, ref S[254]) + 2d), (J.Zn(WEIR_58, ref S[255]) - 104d), 7d, 16d, 339d, 0.05d, 1d, "weir", J.F0((_61) => (Val)(0d)), J.A())).Add(J.O(L46, "weirW", (J.Xn(WEIR_58, ref S[256]) - 128d), (J.Yn(WEIR_58, ref S[257]) + 1d), (J.Zn(WEIR_58, ref S[258]) - 6d), 11d, 14d, 341d, 0.06d, 1d, "weir", J.F2((_62, x_496, z_497) => (Val)((0.3d * g_26(J.N(x_496), J.N(z_497), 5d)))), J.A())).Add(J.O(L46, "wbarn", (J.Xn(WOOL_50, ref S[259]) + 116d), J.Y(WOOL_50, ref S[260]), (J.Zn(WOOL_50, ref S[261]) - 6d), 24d, 18d, 357d, 0.06d, 1d, "wool", J.F2((_63, x_498, z_499) => (Val)((0.3d * g_26(J.N(x_498), J.N(z_499), 6d)))), J.A())).Add(J.O(L46, "wstair", (J.Xn(WEIR_58, ref S[262]) + 116d), J.Y(WEIR_58, ref S[263]), (J.Zn(WEIR_58, ref S[264]) - 6d), 24d, 18d, 343d, 0.06d, 1d, "weir", J.F2((_64, x_500, z_501) => (Val)((0.3d * g_26(J.N(x_500), J.N(z_501), 6d)))), J.A())).Add(J.O(L48, "tgran", (J.Xn(TIND_49, ref S[265]) + 114d), J.Y(TIND_49, ref S[266]), (J.Zn(TIND_49, ref S[267]) - 6d), 26d, 18d, 331d, 0.06d, 1d, true, "tind", J.F2((_65, x_502, z_503) => (Val)((0.3d * g_26(J.N(x_502), J.N(z_503), 6d)))), J.A())).Add(J.O(L50, "year", SC_28, J.X(YEAR_48, ref S[268]), J.Y(YEAR_48, ref S[269]), J.Z(YEAR_48, ref S[270]), 44d, 30d, 307d, 0.07d, 1d, "year", yearH_88_v, yearWet_89_v, J.A())).Add(J.O(L46, "yearW", (J.Xn(YEAR_48, ref S[271]) - 180d), (J.Yn(YEAR_48, ref S[272]) + 5d), J.Z(YEAR_48, ref S[273]), 10d, 14d, 311d, 0.07d, 1d, "year", J.F0((_66) => (Val)(0d)), J.A())).Add(J.O(L46, "yalm", (J.Xn(YEAR_48, ref S[274]) + 122d), J.Y(YEAR_48, ref S[275]), (J.Zn(YEAR_48, ref S[276]) + 14d), 26d, 18d, 313d, 0.06d, 1d, "year", J.F2((_67, x_504, z_505) => (Val)((0.25d * g_26(J.N(x_504), J.N(z_505), 5d)))), J.A())).Add(J.O(L46, "rgyre", (J.Xn(RING_47, ref S[277]) + 112d), J.Y(RING_47, ref S[278]), (J.Zn(RING_47, ref S[279]) + 12d), 22d, 18d, 301d, 0.06d, 1d, "ring", J.F2((_68, x_506, z_507) => (Val)((0.25d * g_26(J.N(x_506), J.N(z_507), 5d)))), J.A())).Add(J.O(L46, "rmill", (J.Xn(ROLL_46, ref S[280]) + 106d), J.Y(ROLL_46, ref S[281]), (J.Zn(ROLL_46, ref S[282]) - 26d), 22d, 18d, 289d, 0.06d, 1d, "roll", J.F2((_69, x_508, z_509) => (Val)((0.25d * g_26(J.N(x_508), J.N(z_509), 5d)))), J.A())).Add(J.O(L46, "tscale", (J.Xn(TEE_59, ref S[283]) + 96d), J.Y(TEE_59, ref S[284]), (J.Zn(TEE_59, ref S[285]) + 8d), 13d, 16d, 281d, 0.08d, 0d, "tee", J.F2((_70, x_510, z_511) => (Val)((0.25d * g_26(J.N(x_510), J.N(z_511), 5d)))), J.A())).Add(J.O(L46, "teeW", (J.Xn(TEE_59, ref S[286]) - 104d), (J.Yn(TEE_59, ref S[287]) + 6d), J.Z(TEE_59, ref S[288]), 10d, 14d, 277d, 0.08d, 1d, "tee", J.F2((_71, x_512, z_513) => (Val)((0.3d * g_26(J.N(x_512), J.N(z_513), 4d)))), J.A())).Add(J.O(L46, "bubW", (J.Xn(BUB_60, ref S[289]) - 98d), (J.Yn(BUB_60, ref S[290]) + 12d), J.Z(BUB_60, ref S[291]), 9d, 14d, 257d, 0.1d, 0d, "bub", J.F2((_72, x_514, z_515) => (Val)((0.4d * g_26(J.N(x_514), J.N(z_515), 4d)))), J.A())).Add(J.O(L46, "bbell", (J.Xn(BUB_60, ref S[292]) + 96d), J.Y(BUB_60, ref S[293]), (J.Zn(BUB_60, ref S[294]) - 8d), 13d, 16d, 263d, 0.08d, 0d, "bub", J.F2((_73, x_516, z_517) => (Val)((0.25d * g_26(J.N(x_516), J.N(z_517), 5d)))), J.A())).Add(J.O(L46, "cspore", (J.Xn(CAP_61, ref S[295]) + 96d), J.Y(CAP_61, ref S[296]), (J.Zn(CAP_61, ref S[297]) + 8d), 13d, 16d, 241d, 0.08d, 0d, "cap", J.F2((_74, x_518, z_519) => (Val)((0.25d * g_26(J.N(x_518), J.N(z_519), 5d)))), J.A())).Add(J.O(L46, "pkal", (J.Xn(PRISM_63, ref S[298]) + 100d), J.Y(PRISM_63, ref S[299]), (J.Zn(PRISM_63, ref S[300]) + 10d), 13d, 16d, 97d, 0.08d, 0d, "prism", J.F2((_75, x_520, z_521) => (Val)((0.25d * g_26(J.N(x_520), J.N(z_521), 5d)))), J.A())).Add(J.O(L46, "prismW", (J.Xn(PRISM_63, ref S[301]) - 126d), (J.Yn(PRISM_63, ref S[302]) + 3d), (J.Zn(PRISM_63, ref S[303]) + 2d), 8d, 14d, 193d, 0.1d, 0d, "prism", J.F2((_76, x_522, z_523) => (Val)((0.5d * g_26(J.N(x_522), J.N(z_523), 4d)))), J.A())).Add(J.O(L46, "stormW", (J.Xn(STORM_45, ref S[304]) - 118d), (J.Yn(STORM_45, ref S[305]) + 8d), (J.Zn(STORM_45, ref S[306]) + 6d), 8d, 14d, 183d, 0.1d, 0d, "storm", J.F2((_77, x_524, z_525) => (Val)((0.6d * g_26(J.N(x_524), J.N(z_525), 4d)))), J.A())).Add(J.O(L44, "dune", SC_28, J.X(DUNE_43, ref S[307]), J.Y(DUNE_43, ref S[308]), J.Z(DUNE_43, ref S[309]), 44d, 28d, 161d, 0.06d, 0d, "dune", J.F2((_78, x_526, z_527) => { double flat_528 = 0d;
{ Arr t4 = J.It(DPITS_44); for (int it4 = 0; it4 < t4.n; it4++) { Val q_530 = t4.a[it4];
{ _ = (flat_528 = Lib.Max(flat_528, (1d - sstep_27(J.Gn(q_530, N.r, ref S[310]), (J.Gn(q_530, N.r, ref S[311]) + 3d), Lib.Hypot((J.N(x_526) - J.Xn(q_530, ref S[312])), (J.N(z_527) - J.Zn(q_530, ref S[313])))))));
} } }
double ridge_529 = ((Lib.Sin(((J.N(x_526) * 0.16d) + (Lib.Sin((J.N(z_527) * 0.09d)) * 1.6d))) * 0.9d) + ((fbm_25(((J.N(x_526) * 0.05d) + 9d), ((J.N(z_527) * 0.05d) + 30d)) - 0.5d) * 2d));
return (Val)(((((ridge_529 + (0.6d * sstep_27(32d, 42d, Lib.Hypot(J.N(x_526), J.N(z_527))))) * (1d - flat_528)) - (0.3d * flat_528)) + (1.2d * g_26(J.N(x_526), J.N(z_527), 5d))));
}), J.A())).Add(J.O(L44, "bloom", SC_28, J.X(BLOOM_38, ref S[314]), J.Y(BLOOM_38, ref S[315]), J.Z(BLOOM_38, ref S[316]), 44d, 30d, 141d, 0.07d, 1d, "bloom", J.F2((_79, x_531, z_532) => { double flat_533 = 0d;
{ Arr t5 = J.It(BMESAS_39); for (int it5 = 0; it5 < t5.n; it5++) { Val m_534 = t5.a[it5];
{ _ = (flat_533 = Lib.Max(flat_533, (1d - sstep_27(7d, 11d, Lib.Hypot((J.N(x_531) - J.Xn(m_534, ref S[317])), (J.N(z_532) - J.Zn(m_534, ref S[318])))))));
} } }
return (Val)((((((fbm_25(((J.N(x_531) * 0.07d) + 3d), ((J.N(z_532) * 0.07d) + 41d)) - 0.5d) * 3.2d) + (1.4d * sstep_27(30d, 40d, Lib.Hypot(J.N(x_531), J.N(z_532))))) * (1d - flat_533)) + (1.6d * g_26(J.N(x_531), J.N(z_532), 5d))));
}), J.A(J.A(J.A(0d, 42d), J.A(0d, 6d)), J.A(J.A(0d, (-6d)), J.A(0d, (-18d))), J.A(J.A((-5d), 2d), J.A((-17d), 4d)), J.A(J.A(5d, 2d), J.A(17d, 4d))))).Add(J.O(L44, "moon", SC_28, J.X(MOON_40, ref S[319]), J.Y(MOON_40, ref S[320]), J.Z(MOON_40, ref S[321]), 26d, 26d, 151d, 0.05d, 0d, "moon", J.F2((_80, x_535, z_536) => (Val)((((((fbm_25(((J.N(x_535) * 0.09d) + 17d), ((J.N(z_536) * 0.09d) + 2d)) - 0.5d) * 1.6d) + (1.2d * g_26(J.N(x_535), J.N(z_536), 4d))) - (0.8d * g_26((J.N(x_535) - 10d), J.N(J.Add(z_536, (Val)(8d))), 3d))) - (0.8d * g_26(J.N(J.Add(x_535, (Val)(12d))), (J.N(z_536) - 6d), 2.6d))))), J.A(J.A(J.A(0d, 24d), J.A(0d, 5d))))).AddAll(J.M(MOON_ISLETS_41, N.map, ref S[322], J.F2((_81, m_537, k_538) => J.O(L46, J.Get(m_537, N.id, ref S[323]), (J.Xn(MOON_40, ref S[324]) + (J.N(J.Get(m_537, N.dx, ref S[325])) * 98d)), ((J.Yn(MOON_40, ref S[326]) + 2d) + (J.N(k_538) * 1.5d)), (J.Zn(MOON_40, ref S[327]) + (J.N(J.Get(m_537, N.dz, ref S[328])) * 98d)), 9d, 14d, J.Add((Val)(152d), k_538), 0.12d, 0d, "moon", J.F2((_82, x_539, z_540) => (Val)((0.6d * g_26(J.N(x_539), J.N(z_540), 4d)))), J.A())))).Add(J.O(L46, "ctower", (J.Xn(CLOCK_36, ref S[329]) + 118d), (J.Yn(CLOCK_36, ref S[330]) + 4d), (J.Zn(CLOCK_36, ref S[331]) + 12d), 11d, 16d, 84d, 0.08d, 0d, "clock", J.F2((_83, x_541, z_542) => (Val)((0.3d * g_26(J.N(x_541), J.N(z_542), 5d)))), J.A())).Add(J.O(L46, "clockisle", J.X(CLOCK_36, ref S[332]), J.Y(CLOCK_36, ref S[333]), (((J.Zn(CLOCK_36, ref S[334]) + (J.Zn(CPIVOT_72, ref S[335]) * SC_28)) - J.N(J.Get(CPIVOT_72, N.arm, ref S[336]))) - 7.6d), 8d, 12d, 82d, 0.1d, 0d, "clock", J.F2((_84, x_543, z_544) => (Val)((0.3d * g_26(J.N(x_543), J.N(z_544), 4d)))), J.A())).Add(J.O(L46, "stower", (J.Xn(STORM_45, ref S[337]) + 8d), J.Y(STORM_45, ref S[338]), (J.Zn(STORM_45, ref S[339]) + 98d), 13d, 16d, 89d, 0.08d, 0d, "storm", J.F2((_85, x_545, z_546) => (Val)((0.25d * g_26(J.N(x_545), J.N(z_546), 5d)))), J.A())).Add(J.O(L46, "dpyr", (J.Xn(DUNE_43, ref S[340]) - 98d), (J.Yn(DUNE_43, ref S[341]) + 2d), (J.Zn(DUNE_43, ref S[342]) + 12d), 14d, 16d, 87d, 0.06d, 0d, "dune", J.F2((_86, x_547, z_548) => (Val)((0.25d * g_26(J.N(x_547), J.N(z_548), 5d)))), J.A())).Add(J.O(L46, "bkeep", (J.Xn(BLOOM_38, ref S[343]) + 10d), (J.Yn(BLOOM_38, ref S[344]) + 2d), (J.Zn(BLOOM_38, ref S[345]) + 96d), 12d, 16d, 81d, 0.08d, 0d, "bloom", J.F2((_87, x_549, z_550) => (Val)((0.3d * g_26(J.N(x_549), J.N(z_550), 5d)))), J.A())).Add(J.O(L46, "tgrotto", (J.Xn(TIDE_67, ref S[346]) + 96d), (J.Yn(TIDE_67, ref S[347]) + 2d), (J.Zn(TIDE_67, ref S[348]) + 30d), 12d, 16d, 77d, 0.08d, 0d, "tide", J.F2((_88, x_551, z_552) => (Val)((0.3d * g_26(J.N(x_551), J.N(z_552), 5d)))), J.A())).Add(J.O(L46, "rvault", (J.Xn(RIME_35, ref S[349]) - 74d), J.Y(RIME_35, ref S[350]), (J.Zn(RIME_35, ref S[351]) - 74d), 12d, 16d, 72d, 0.08d, 0d, "rime", J.F2((_89, x_553, z_554) => (Val)((0.3d * g_26(J.N(x_553), J.N(z_554), 5d)))), J.A())).Add(J.O(L46, "cforge", (J.Xn(CINDER_30, ref S[352]) + 66d), (J.Yn(CINDER_30, ref S[353]) + 2d), (J.Zn(CINDER_30, ref S[354]) + 66d), 12d, 16d, 65d, 0.08d, 0d, "cinder", J.F2((_90, x_555, z_556) => (Val)((0.3d * g_26(J.N(x_555), J.N(z_556), 5d)))), J.A())).Add(J.O(L44, "cspout", SC_28, J.X(CSPOUT_31, ref S[355]), J.Y(CSPOUT_31, ref S[356]), J.Z(CSPOUT_31, ref S[357]), 38d, 30d, 62d, 0.1d, 0d, "cinder", J.F2((_91, x_557, z_558) => (Val)((((((fbm_25(((J.N(x_557) * 0.07d) + 21d), ((J.N(z_558) * 0.07d) + 2d)) - 0.5d) * 2.2d) + (1.6d * sstep_27(9d, 4d, Lib.Hypot(J.N(J.Add(x_557, (Val)(4d))), J.N(z_558))))) + (5d * g_26(J.N(J.Add(x_557, (Val)(30d))), (J.N(z_558) - 18d), 6d))) + (3d * g_26((J.N(x_557) - 4d), J.N(J.Add(z_558, (Val)(32d))), 7d))))), J.A(J.A(J.A(38d, 0d), J.A(26d, 2d), J.A(12d, 0d), J.A((-4d), 0d)), J.A(J.A(12d, 0d), J.A(8d, (-12d))), J.A(J.A((-4d), 0d), J.A((-14d), 8d)), J.A(J.A(12d, 0d), J.A(14d, 12d))))).Add(J.O(L52, "craft", SC_28, J.X(CRAFT_32, ref S[358]), J.Y(CRAFT_32, ref S[359]), J.Z(CRAFT_32, ref S[360]), 42d, 30d, 63d, 0.09d, 0d, "cinder", 22d, J.F2((_92, x_559, z_560) => { double d_561 = Lib.Hypot(J.N(x_559), J.N(z_560));
return (Val)(((((((fbm_25(((J.N(x_559) * 0.06d) + 31d), ((J.N(z_560) * 0.06d) + 7d)) - 0.5d) * 2d) * sstep_27(19d, 25d, d_561)) - (4.5d * sstep_27(24d, 20d, d_561))) + (3d * g_26((J.N(x_559) - 26d), J.N(J.Add(z_560, (Val)(24d))), 7d))) + (2.5d * g_26(J.N(J.Add(x_559, (Val)(4d))), (J.N(z_560) - 33d), 6d))));
}), J.A(J.A(J.A((-42d), 0d), J.A((-32d), 2d), J.A((-26d), 0d)), J.A(J.A((-26d), 0d), J.A((-20d), (-16d)), J.A((-6d), (-27d)), J.A(0d, (-30d))), J.A(J.A((-26d), 0d), J.A((-22d), 14d), J.A((-10d), 26d))))).Add(J.O(L44, "chollow", SC_28, J.X(CHOLLOW_33, ref S[361]), J.Y(CHOLLOW_33, ref S[362]), J.Z(CHOLLOW_33, ref S[363]), 38d, 30d, 64d, 0.1d, 0d, "cinder", J.F2((_93, x_562, z_563) => { double d_564 = Lib.Hypot(J.N(x_562), J.N(z_563));
return (Val)(((((fbm_25(((J.N(x_562) * 0.07d) + 41d), ((J.N(z_563) * 0.07d) + 9d)) - 0.5d) * 2.4d) + ((5d * sstep_27(20d, 32d, d_564)) * (0.6d + (0.4d * Lib.Sin((Lib.Atan2(J.N(z_563), J.N(x_562)) * 3d)))))) + (1.4d * sstep_27(7d, 3d, d_564))));
}), J.A(J.A(J.A(0d, 38d), J.A(2d, 26d), J.A(0d, 12d), J.A(0d, 4d)), J.A(J.A(0d, 12d), J.A((-16d), 6d), J.A((-22d), (-8d))), J.A(J.A(0d, 12d), J.A(16d, 4d), J.A(22d, (-10d))), J.A(J.A(0d, 4d), J.A(0d, (-22d)))))).Add(J.O(L53, "down", J.X(DOWN_121, ref S[364]), J.Y(DOWN_121, ref S[365]), J.Z(DOWN_121, ref S[366]), J.Get(DOWN_121, N.R, ref S[367]), 46d, 63d, 0.02d, 1d, 0.34d, 0.62d, downH_122_v, J.A(J.A(J.A(156d, 0d), J.A(140d, 1d), J.A(124d, 0d), J.A(106d, (-3d))), J.A(J.A(124d, 0d), J.A(128d, (-14d))), J.A(J.A(124d, 0d), J.A(120d, 13d))))).Add(J.O(L53, "holl", J.X(HOLL_123, ref S[368]), J.Y(HOLL_123, ref S[369]), J.Z(HOLL_123, ref S[370]), J.Get(HOLL_123, N.R, ref S[371]), 40d, 71d, 0.05d, 1d, 0.42d, 0.8d, hollH_124_v, J.A(J.A(J.A(0d, (-108d)), J.A(1d, (-94d)), J.A(0d, (-80d)), J.A((-2d), (-64d)), J.A(2d, (-48d))), J.A(J.A((-20d), (-80d)), J.A(0d, (-80d)), J.A(20d, (-79d)))))).Add(J.O(L54, "fair", J.X(FAIR_125, ref S[372]), J.Y(FAIR_125, ref S[373]), J.Z(FAIR_125, ref S[374]), J.Get(FAIR_125, N.R, ref S[375]), 0.5d, 36d, 83d, 0.05d, 1d, 0.5d, 0.9d, fairH_126_v, J.A(J.A(J.A((-46d), 76d), J.A((-30d), 48d), J.A((-10d), 18d), J.A(0d, 0d)), J.A(J.A(0d, 0d), J.A(34d, (-6d)), J.A(52d, (-20d))), J.A(J.A(0d, 0d), J.A((-34d), (-10d)), J.A((-50d), (-24d))), J.A(J.A(0d, 0d), J.A(4d, (-36d)))))).Add(J.O(L53, "reed", J.X(REED_119, ref S[376]), J.Y(REED_119, ref S[377]), J.Z(REED_119, ref S[378]), J.Get(REED_119, N.R, ref S[379]), 40d, 57d, 0.02d, 1d, 0.32d, 0.62d, reedH_120_v, J.A(J.A(J.A((-136d), 0d), J.A((-122d), 1d), J.A((-108d), 0d), J.A((-94d), 0d)), J.A(J.A((-114d), 0d), J.A((-116d), (-14d))), J.A(J.A((-114d), 0d), J.A((-112d), 14d))))).Add(J.O(L55, "wick", J.X(WICK_116, ref S[380]), J.Y(WICK_116, ref S[381]), J.Z(WICK_116, ref S[382]), J.Get(WICK_116, N.R, ref S[383]), 44d, 91d, 0.07d, 1d, 0.45d, wickH_118_v, J.A(J.A(J.A(0d, 84d), J.A(2d, 60d), J.A((-2d), 34d), J.A(0d, 14d), J.A(0d, (-4d))), J.A(J.A(0d, (-4d)), J.A((-18d), (-16d)), J.A((-34d), (-30d)), J.A((-50d), (-42d))), J.A(J.A(0d, (-4d)), J.A(20d, (-14d)), J.A(34d, (-22d)), J.A(40d, (-30d))), J.A(J.A(0d, (-4d)), J.A(16d, 9d), J.A(30d, 18d), J.A(42d, 22d)), (Val)J.A0().AddAll(J.Get(WICK_116, N.track, ref S[384])).Add(J.At(J.Get(WICK_116, N.track, ref S[385]), 0d))))).Add(J.O(L42, "ledge", ((J.Xn(MIST_76, ref S[386]) + (14.6d * SC_28)) + 12.4d), (J.Yn(MIST_76, ref S[387]) + 12.6d), ((J.Zn(MIST_76, ref S[388]) - (24.6d * SC_28)) - 0.4d), 6.5d, 7d, 8d, 0.1d, 1d, J.F2((_94, x_565, z_566) => (Val)((0.5d * g_26(J.N(x_565), J.N(z_566), 3d)))), J.A()));
ROADS_128 = J.A();
{ Arr t6 = (kept312 ??= J.It(J.A(J.A("main", "mist", 1d), J.A("home", "gale", (-1d)), J.A("home", "dusk", 1d), J.A("mist", "hush", 1d), J.A("cinder", "cspout", 1d), J.A("cinder", "craft", (-1d)), J.A("cinder", "chollow", 1d), J.A("main", "wick", 1d), J.A("mist", "reed", 1d), J.A("gale", "down", 1d), J.A("dusk", "holl", 1d), J.A("hush", "fair", (-1d))))); for (int it6 = 0; it6 < t6.n; it6++) { Val from_567 = J.At(t6.a[it6], 0d);
Val to_568 = J.At(t6.a[it6], 1d);
Val side_569 = J.At(t6.a[it6], 2d);
{ Val A_570 = J.M(ISLANDS_127, N.find, ref S[389], J.F1((_95, i_583) => (Val)(J.Eq(J.Get(i_583, N.id, ref S[390]), from_567))));
Val D_571 = J.M(ISLANDS_127, N.find, ref S[391], J.F1((_96, i_584) => (Val)(J.Eq(J.Get(i_584, N.id, ref S[392]), to_568))));
double dx_572 = (J.Gn(D_571, N.cx, ref S[393]) - J.Gn(A_570, N.cx, ref S[394]));
double dz_573 = (J.Gn(D_571, N.cz, ref S[395]) - J.Gn(A_570, N.cz, ref S[396]));
double L0_574 = Lib.Hypot(dx_572, dz_573);
double ux_575 = (dx_572 / L0_574);
double uz_576 = (dz_573 / L0_574);
double vx_577 = ((-uz_576) * J.N(side_569));
double vz_578 = (ux_575 * J.N(side_569));
double a_579 = ((J.N(J.Get(A_570, N.R, ref S[397])) * J.N((J.T(out Val t7, J.Get(A_570, N.S, ref S[398])) ? t7 : (Val)(1d)))) + 2d);
double L_580 = (((L0_574 - (J.N(J.Get(D_571, N.R, ref S[399])) * J.N((J.T(out Val t8, J.Get(D_571, N.S, ref S[400])) ? t8 : (Val)(1d))))) - 2d) - a_579);
double n_581 = Lib.Max(2d, (Math.Ceiling(((L_580 - 44d) / 38d)) + 1d));
Val road_582 = J.O(L56, from_567, to_568, J.A());
{ double k_585 = 0d;
for (; (k_585 < n_581); k_585++) { { double t_586 = ((a_579 + 22d) + (((L_580 - 44d) * k_585) / (n_581 - 1d)));
double off_587 = (12d + ((k_585 % 2d) * 7d));
double y_588 = (((J.Gn(A_570, N.cy, ref S[401]) - 7d) + (((J.Gn(D_571, N.cy, ref S[402]) - J.Gn(A_570, N.cy, ref S[403])) * k_585) / (n_581 - 1d))) + (((k_585 > 0d) && (k_585 < (n_581 - 1d))) ? 2d : 0d));
Val isl_589 = (Val)J.O0().Put(N.id, string.Concat("road-", J.S(to_568), "-", J.S(k_585))).Put(N.cx, ((J.Gn(A_570, N.cx, ref S[404]) + (ux_575 * t_586)) + (vx_577 * off_587))).Put(N.cy, y_588).Put(N.cz, ((J.Gn(A_570, N.cz, ref S[405]) + (uz_576 * t_586)) + (vz_578 * off_587))).Put(N.R, 5.2d).Put(N.depth, 6d).Put(N.seed, ((40d + (J.Len(ROADS_128) * 10d)) + k_585)).Put(N.wob, 0.12d).Put(N.grass, 1d).Put(N.h, J.F2((_97, x_590, z_591) => (Val)((0.35d * g_26(J.N(x_590), J.N(z_591), 3d))))).Put(N.paths, J.A()).Put(N.road, to_568).Spread((J.Eq(from_567, (Val)("cinder")) ? J.O(L57, 0d, "cinder") : (Val)J.O0()));
_ = J.M(ISLANDS_127, N.push, ref S[406], isl_589);
_ = J.M(J.Get(road_582, N.islets, ref S[407]), N.push, ref S[408], isl_589);
} } }
_ = J.M(ROADS_128, N.push, ref S[409], road_582);
} } }
byId_129 = Lib.Object_fromEntries(J.M(ISLANDS_127, N.map, ref S[410], J.F1((_98, i_592) => J.A(J.Get(i_592, N.id, ref S[411]), i_592))));
REGION_130 = J.O(L58, "down", "holl", "fair", "reed", "wick", "gliss", "gliss", "gliss", "mum", "mum", "mum", "span", "span", "span", "span", "span", "sway", "sway", "sway", "sway", "sway", "slip", "slip", "slip", "slip", "slip", "lode", "lode", "lode", "trun", "trun", "trun", "trun", "wool", "wool", "wool", "weir", "weir", "weir", "weir", "tind", "tind", "tind", "tind", "year", "year", "year", "ring", "ring", "ring", "roll", "roll", "roll", "tee", "tee", "tee", "bub", "bub", "bub", "cap", "cap", "cap", "echo", "prism", "prism", "prism", "storm", "dune", "bloom", "tide", "rime", "cinder", "clock", "storm", "storm", "spire", "dune", "moon", "moon", "moon", "moon", "bloom", "sun", "home", "tide", "clock", "clock", "rime", "cinder", "cspout", "craft", "chollow", "home", "main", "main", "main", "main", "main", "mist", "mist", "hush", "hush", "hush", "hush", "hush", "arena", "gale", "gale", "gale", "gale", "dusk");
{ Arr t9 = J.It(ROADS_128); for (int it9 = 0; it9 < t9.n; it9++) { Val r_593 = t9.a[it9];
{ { Arr t10 = J.It(J.Get(r_593, N.islets, ref S[412])); for (int it10 = 0; it10 < t10.n; it10++) { Val i_594 = t10.a[it10];
{ _ = J.SetK(REGION_130, J.Get(i_594, N.id, ref S[413]), ("road-" + J.S(J.Get(r_593, N.to, ref S[414]))));
} } }
} } }
LEVELS_132 = (Val)J.A0().Add("home").Add("wick").Add("reed").Add("down").Add("holl").Add("fair").Add("main").Add("mist").Add("gale").Add("dusk").Add("hush").Add("cinder").Add("cspout").Add("craft").Add("chollow").Add("rime").Add("clock").Add("tide").Add("bloom").Add("moon").Add("dune").Add("storm").Add("prism").Add("echo").Add("cap").Add("bub").Add("tee").Add("roll").Add("ring").Add("year").Add("tind").Add("weir").Add("wool").Add("trun").Add("lode").Add("slip").Add("sway").Add("span").Add("mum").Add("gliss").Add("spire").Add("sun").AddAll(J.M(ROADS_128, N.map, ref S[415], J.F1((_99, r_597) => (Val)(("road-" + J.S(J.Get(r_597, N.to, ref S[416])))))));
CELL_139 = 64d;
NONE_140 = J.A();
near_141 = Val.Null;
LANES_150 = J.A(J.A(MIST_76, J.O(L1, 0d, 0d)), J.A(HUSH_77, J.O(L1, 0d, 0d)), J.A(GALE_78, J.O(L1, 0d, 0d)), J.A(DUSK_79, J.O(L1, 0d, 0d)), J.A(MAIN_29, J.O(L1, 0d, 0d)));
colliders_152 = J.A();
ramps_153 = J.A();
PAL_156 = (Val)J.O0().Put(N.wheat, (Val)new Three.Color(15249980d)).Put(N.autumnGrass, (Val)new Three.Color(12622389d)).Put(N.glissSnow, C_155(14673646d)).Put(N.glissShade, C_155(11451596d)).Put(N.glissIce, C_155(7908560d)).Put(N.glissRock, C_155(6976644d)).Put(N.glissDark, C_155(4081238d)).Put(N.mumGrass, C_155(8298592d)).Put(N.mumClover, C_155(10531946d)).Put(N.mumFlag, C_155(10128504d)).Put(N.mumDark, C_155(4735022d)).Put(N.spanTurf, C_155(9083498d)).Put(N.spanHeather, C_155(9071226d)).Put(N.spanStone, C_155(9077880d)).Put(N.spanDark, C_155(4604476d)).Put(N.swayMoss, C_155(5932100d)).Put(N.swayLoam, C_155(5128240d)).Put(N.swayLeaf, C_155(9072190d)).Put(N.swayDark, C_155(3028518d)).Put(N.slipClay, C_155(11573886d)).Put(N.slipOchre, C_155(12883034d)).Put(N.slipGrey, C_155(9079430d)).Put(N.slipDark, C_155(4865590d)).Put(N.slipGrass, C_155(10135146d)).Put(N.lodeHeath, C_155(8293492d)).Put(N.lodeSlate, C_155(7107202d)).Put(N.lodeRust, C_155(9068108d)).Put(N.lodeDark, C_155(3817034d)).Put(N.trunGrass, C_155(11055204d)).Put(N.trunGravel, C_155(11575434d)).Put(N.trunRust, C_155(10119752d)).Put(N.trunDark, C_155(4867136d)).Put(N.woolGrass, C_155(8830050d)).Put(N.woolHeath, C_155(10783408d)).Put(N.woolStone, C_155(11051670d)).Put(N.woolDark, C_155(5921360d)).Put(N.weirGrass, C_155(6989912d)).Put(N.weirMoss, C_155(4885082d)).Put(N.weirStone, C_155(9080968d)).Put(N.weirDark, C_155(4871248d)).Put(N.tindGrass, C_155(11046986d)).Put(N.tindRust, C_155(9071162d)).Put(N.tindRock, C_155(8022618d)).Put(N.tindDark, C_155(4076074d)).Put(N.yearGrass, C_155(6986328d)).Put(N.yearMoss, C_155(11053160d)).Put(N.yearStone, C_155(10129536d)).Put(N.yearDark, C_155(5918792d)).Put(N.ringGrass, C_155(6982254d)).Put(N.ringMoss, C_155(10135658d)).Put(N.ringStone, C_155(9079456d)).Put(N.ringDark, C_155(4737626d)).Put(N.rollGrass, C_155(8030808d)).Put(N.rollHeath, C_155(9071238d)).Put(N.rollRock, C_155(9341050d)).Put(N.rollDark, C_155(5131332d)).Put(N.teeGrass, C_155(9085000d)).Put(N.teeGold, C_155(14202976d)).Put(N.teeClay, C_155(12089422d)).Put(N.teeDark, C_155(5925428d)).Put(N.bubSand, C_155(14208176d)).Put(N.bubCoral, C_155(14715530d)).Put(N.bubTeal, C_155(4889248d)).Put(N.capMoss, C_155(4876878d)).Put(N.capDark, C_155(3030582d)).Put(N.capLilac, C_155(9071258d)).Put(N.sage, C_155(8034950d)).Put(N.sageD, C_155(5139034d)).Put(N.mistStone, C_155(12108992d)).Put(N.amethyst, C_155(8022682d)).Put(N.amethystD, C_155(5128816d)).Put(N.prismTeal, C_155(5941416d)).Put(N.slate, C_155(6976644d)).Put(N.slateDark, C_155(4870754d)).Put(N.stormMoss, C_155(4880986d)).Put(N.sand, C_155(14201978d)).Put(N.sandDark, C_155(11569752d)).Put(N.moonDust, C_155(8290962d)).Put(N.moonDark, C_155(4869730d)).Put(N.moonPale, C_155(11054268d)).Put(N.jungle, C_155(4168250d)).Put(N.jungleB, C_155(2914880d)).Put(N.earth, C_155(10119738d)).Put(N.sunStone, C_155(12092490d)).Put(N.sunVein, C_155(10115626d)).Put(N.sunPath, C_155(14465152d)).Put(N.grassA, C_155(6270524d)).Put(N.grassB, C_155(9424458d)).Put(N.grassC, C_155(4166992d)).Put(N.path, C_155(14268796d)).Put(N.sand, C_155(15128224d)).Put(N.rock, C_155(9273208d)).Put(N.rockDark, C_155(5984608d)).Put(N.rockWarm, C_155(11569770d)).Put(N.flower, C_155(15911244d)).Put(N.mud, C_155(11048826d)).Put(N.reed, C_155(5216874d)).Put(N.basalt, C_155(4866640d)).Put(N.basaltDark, C_155(3024948d)).Put(N.glass, C_155(6970000d)).Put(N.ash, C_155(10128000d)).Put(N.snow, C_155(15660026d)).Put(N.snowShade, C_155(12899046d)).Put(N.iceRock, C_155(6714252d)).Put(N.frostPath, C_155(11452374d)).Put(N.lakeIce, C_155(9417424d)).Put(N.wetSand, C_155(11049072d)).Put(N.seabed, C_155(5208696d)).Put(N.shoreRock, C_155(8026754d)).Put(N.weed, C_155(4160082d)).Put(N.moss, C_155(7311162d)).Put(N.mossDark, C_155(5007916d)).Put(N.bark, C_155(6965808d)).Put(N.brass, C_155(13146696d));
tmpC_158 = (Val)new Three.Color();
FOREST_160 = J.O(L59, J.O(L60, M_flora.SUMMER_26, M_flora.EVERGREEN_25, 5d), J.O(L60, M_flora.AUTUMN_24, M_flora.EVERGREEN_25, 5d), J.O(L60, J.A(5216882d, 5941380d, 7319690d, 9224346d), J.A(3107418d, 3832422d), 3d), J.O(L60, J.A(8367690d, 10009170d, 6986312d), M_flora.EVERGREEN_25, 9d), J.O(L60, J.A(4155994d, 5208664d, 5921414d), M_flora.EVERGREEN_25, 2d), J.O(L60, J.A(9091152d, 14721208d, 14202960d), M_flora.EVERGREEN_25, 9d), J.O(L60, J.A(7314010d, 9087072d, 5933670d), M_flora.EVERGREEN_25, 3d), J.O(L60, J.A(14190122d, 13130280d, 14723130d, 11028522d), M_flora.EVERGREEN_25, 6d), J.O(L60, J.A(11057226d, 9416784d, 13678672d), J.A(4160080d, 4883800d, 5933648d), 2d), J.O(L60, J.A(12611752d, 14190768d, 10119352d, 14721192d), J.A(4872838d, 5921418d), 5d), J.O(L60, J.A(15778000d, 15257824d, 14201048d), J.A(5925504d, 6977680d), 3d));
GROUND_OF_161 = J.O(L61, "sand", "sand", "snow", "snow", "rock", "rock", "rock", "rock", "dust");
FULL_162 = Lib.New_Set(J.A("home", "keep", "main", "perch", "step1", "step2", "crown"));
world_167 = J.O(L62, Val.Null, Val.Null, Val.Null, J.A(), J.A());
FA_168 = J.O(L63, 0d, 0d, 0d, 0d, 0d);
_ = Lib.Quick_grounds(J.F0((_100) => { { Arr t11 = J.It(ISLANDS_127); for (int it11 = 0; it11 < t11.n; it11++) { Val isl_852 = t11.a[it11];
{ if (J.T(J.Get(isl_852, N.id, ref S[417]))) { _ = buildIsland_163(isl_852, default(Val));
}
} } }
return default(Val);
}));
return default(Val);
}
public static Val rng_19(double seed_177) { return Lib.Quick_dice(seed_177);
}
public static Val hash2_23(double x_178, double z_179) { double k_180 = (double)(J.I((double)((uint)J.I((double)(J.I(Lib.Imul(x_178, 73856093d)) ^ J.I(Lib.Imul(z_179, 19349663d)))) >> (J.I(7d) & 31))) & J.I(16383d));
if ((J.Eq(J.At(HX_20, k_180), (Val)(x_178)) && J.Eq(J.At(HZ_21, k_180), (Val)(z_179)))) { return J.At(HV_22, k_180);
}
double s_181 = (Lib.Sin(((x_178 * 127.1d) + (z_179 * 311.7d))) * 43758.5453d);
_ = J.SetK(HX_20, k_180, x_178);
_ = J.SetK(HZ_21, k_180, z_179);
return J.SetK(HV_22, k_180, (s_181 - Math.Floor(s_181)));
}
public static Val vnoise_24(double x_182, double z_183) { double xi_184 = Math.Floor(x_182);
double zi_185 = Math.Floor(z_183);
double fx_186 = (x_182 - xi_184);
double fz_187 = (z_183 - zi_185);
_ = (fx_186 = ((fx_186 * fx_186) * (3d - (2d * fx_186))));
_ = (fz_187 = ((fz_187 * fz_187) * (3d - (2d * fz_187))));
Val a_188 = hash2_23(xi_184, zi_185);
Val b_189 = hash2_23((xi_184 + 1d), zi_185);
Val c_190 = hash2_23(xi_184, (zi_185 + 1d));
Val d_191 = hash2_23((xi_184 + 1d), (zi_185 + 1d));
return J.Add(J.Add(J.Add(a_188, (Val)(((J.N(b_189) - J.N(a_188)) * fx_186))), (Val)(((J.N(c_190) - J.N(a_188)) * fz_187))), (Val)(((J.N(J.Add((Val)(((J.N(a_188) - J.N(b_189)) - J.N(c_190))), d_191)) * fx_186) * fz_187)));
}
public static double fbm_25(double x_192, double z_193) { return J.N(Lib.Quick_fbm(x_192, z_193));
}
public static double g_26(double dx_194, double dz_195, double s_196) => Math.Exp(((-((dx_194 * dx_194) + (dz_195 * dz_195))) / ((2d * s_196) * s_196)));
public static double sstep_27(double a_197, double b_198, double x_199) { double t_200 = Lib.Min(1d, Lib.Max(0d, ((x_199 - a_197) / (b_198 - a_197))));
return ((t_200 * t_200) * (3d - (2d * t_200)));
}
public static double tseg_37(double x_201, double z_202, Val p_203, Val q_204) { double dx_205 = (J.N(J.At(q_204, 0d)) - J.N(J.At(p_203, 0d)));
double dz_206 = (J.N(J.At(q_204, 1d)) - J.N(J.At(p_203, 1d)));
double t_207 = Lib.Max(0d, Lib.Min(1d, ((((x_201 - J.N(J.At(p_203, 0d))) * dx_205) + ((z_202 - J.N(J.At(p_203, 1d))) * dz_206)) / ((dx_205 * dx_205) + (dz_206 * dz_206)))));
return Lib.Hypot(((x_201 - J.N(J.At(p_203, 0d))) - (dx_205 * t_207)), ((z_202 - J.N(J.At(p_203, 1d))) - (dz_206 * t_207)));
}
public static Val yearH_88(double x_210, double z_211) { double d_212 = Lib.Hypot(x_210, z_211);
double dz_213 = Math.Abs((z_211 - J.Zn(YR_87, ref S[418])));
double dp_214 = Lib.Hypot((x_210 - J.Xn(J.Get(YR_87, N.pond, ref S[419]), ref S[420])), (z_211 - J.Zn(J.Get(YR_87, N.pond, ref S[421]), ref S[422])));
Val y_215 = J.Add(J.Get(YR_87, N.@base, ref S[423]), (Val)(((((((fbm_25(((x_210 * 0.06d) + 3d), ((z_211 * 0.06d) + 9d)) - 0.5d) * 1.6d) * sstep_27(6d, 14d, d_212)) * (1d - sstep_27(30d, 40d, d_212))) * sstep_27(J.N(J.Add(J.Get(YR_87, N.edge, ref S[424]), (Val)(1d))), J.N(J.Add(J.Get(YR_87, N.edge, ref S[425]), (Val)(6d))), dz_213)) * sstep_27((J.Gn(J.Get(YR_87, N.pond, ref S[426]), N.r, ref S[427]) + 2d), (J.Gn(J.Get(YR_87, N.pond, ref S[428]), N.r, ref S[429]) + 6d), dp_214))));
_ = (y_215 = J.Add(y_215, (Val)((J.N(J.Get(J.Get(YR_87, N.mesa, ref S[430]), N.h, ref S[431])) * (1d - sstep_27(J.Gn(J.Get(YR_87, N.mesa, ref S[432]), N.r, ref S[433]), (J.Gn(J.Get(YR_87, N.mesa, ref S[434]), N.r, ref S[435]) + 1.2d), Lib.Hypot((x_210 - J.Xn(J.Get(YR_87, N.mesa, ref S[436]), ref S[437])), (z_211 - J.Zn(J.Get(YR_87, N.mesa, ref S[438]), ref S[439])))))))));
_ = (y_215 = J.Add(y_215, (Val)((J.N(J.Get(J.Get(YR_87, N.wall, ref S[440]), N.h, ref S[441])) * (1d - sstep_27(J.Gn(J.Get(YR_87, N.wall, ref S[442]), N.r, ref S[443]), (J.Gn(J.Get(YR_87, N.wall, ref S[444]), N.r, ref S[445]) + 1.2d), Lib.Hypot((x_210 - J.Xn(J.Get(YR_87, N.wall, ref S[446]), ref S[447])), (z_211 - J.Zn(J.Get(YR_87, N.wall, ref S[448]), ref S[449])))))))));
double pk_216 = (1d - sstep_27(J.Gn(J.Get(YR_87, N.pond, ref S[450]), N.r, ref S[451]), (J.Gn(J.Get(YR_87, N.pond, ref S[452]), N.r, ref S[453]) + 2d), dp_214));
if ((pk_216 > 0d)) { _ = (y_215 = (J.N(y_215) - (J.Gn(J.Get(YR_87, N.pond, ref S[454]), N.deep, ref S[455]) * pk_216)));
if (J.T(J.Get(YR_87, N.pondIce, ref S[456]))) { _ = (y_215 = (Val)(Lib.Max(J.N(y_215), J.Gn(YR_87, N.iceY, ref S[457]))));
}
}
if ((x_210 < (J.Gn(YR_87, N.x1, ref S[459]) + 1.5d))) { double k_217 = ((1d - sstep_27(J.Gn(YR_87, N.half, ref S[460]), J.N(J.Get(YR_87, N.edge, ref S[461])), dz_213)) * (1d - sstep_27(J.Gn(YR_87, N.x1, ref S[462]), (J.Gn(YR_87, N.x1, ref S[463]) + 1.5d), x_210)));
if ((k_217 > 0d)) { _ = (y_215 = (J.N(y_215) - (J.Gn(YR_87, N.deep, ref S[464]) * k_217)));
if ((J.T(J.At(J.Get(YR_87, N.ice, ref S[465]), Lib.Max(0d, Math.Floor(((x_210 - J.Gn(YR_87, N.x0, ref S[466])) / 10d))))) && (dz_213 < J.N(J.Add(J.Get(YR_87, N.edge, ref S[468]), (Val)(0.2d)))))) { _ = (y_215 = (Val)(Lib.Max(J.N(y_215), J.Gn(YR_87, N.iceY, ref S[469]))));
}
}
}
return y_215;
}
public static bool yearWet_89(double x_218, double z_219) { return (((x_218 < (J.Gn(YR_87, N.x1, ref S[471]) + 1d)) && (Math.Abs((z_219 - J.Zn(YR_87, ref S[474]))) < J.N(J.Add(J.Get(YR_87, N.edge, ref S[475]), (Val)(0.4d))))) || (Lib.Hypot((x_218 - J.Xn(J.Get(YR_87, N.pond, ref S[482]), ref S[483])), (z_219 - J.Zn(J.Get(YR_87, N.pond, ref S[484]), ref S[485]))) < (J.Gn(J.Get(YR_87, N.pond, ref S[486]), N.r, ref S[487]) + 1.6d)));
}
public static Val woolH_93(double x_220, double z_221) { Val M_222 = J.Get(WO_92, N.mesa, ref S[488]);
Val C_223 = J.Get(WO_92, N.crag, ref S[489]);
double dm_224 = Lib.Hypot((x_220 - J.Xn(M_222, ref S[490])), (z_221 - J.Zn(M_222, ref S[491])));
double dc_225 = Lib.Hypot((x_220 - J.Xn(C_223, ref S[492])), (z_221 - J.Zn(C_223, ref S[493])));
Val y_226 = J.Add(J.Get(WO_92, N.@base, ref S[494]), (Val)((((((((fbm_25(((x_220 * 0.05d) + 11d), ((z_221 * 0.05d) + 4d)) - 0.5d) * 3.2d) * sstep_27(4d, 10d, Lib.Hypot((x_220 - J.Xn(J.Get(WO_92, N.heart, ref S[495]), ref S[496])), (z_221 - J.Zn(J.Get(WO_92, N.heart, ref S[497]), ref S[498]))))) * (1d - sstep_27(34d, 42d, Lib.Hypot(x_220, z_221)))) * sstep_27(J.N(J.Add(J.Get(M_222, N.tr, ref S[499]), (Val)(0.5d))), J.N(J.Add(J.Get(M_222, N.tr, ref S[500]), (Val)(4d))), dm_224)) * sstep_27((J.Gn(C_223, N.r, ref S[501]) + 1d), (J.Gn(C_223, N.r, ref S[502]) + 4d), dc_225)) * sstep_27(2d, 5d, Lib.Hypot((x_220 - J.Xn(J.Get(WO_92, N.rampA, ref S[503]), ref S[504])), (z_221 - J.Zn(J.Get(WO_92, N.rampA, ref S[505]), ref S[506])))))));
_ = (y_226 = (Val)(Lib.Max(Lib.Max(Lib.Max(J.N(y_226), (J.N(J.Get(M_222, N.th, ref S[507])) * (1d - sstep_27(J.N(J.Get(M_222, N.tr, ref S[508])), J.N(J.Add(J.Get(M_222, N.tr, ref S[509]), (Val)(0.6d))), dm_224)))), (J.N(J.Get(M_222, N.h, ref S[510])) * (1d - sstep_27(J.Gn(M_222, N.r, ref S[511]), (J.Gn(M_222, N.r, ref S[512]) + 0.3d), dm_224)))), (J.N(J.Get(C_223, N.h, ref S[513])) * (1d - sstep_27(J.Gn(C_223, N.r, ref S[514]), (J.Gn(C_223, N.r, ref S[515]) + 0.6d), dc_225))))));
{ Val A_227 = J.Get(WO_92, N.rampA, ref S[516]);
Val B_228 = J.Get(WO_92, N.rampB, ref S[517]);
double dx_229 = (J.Xn(B_228, ref S[518]) - J.Xn(A_227, ref S[519]));
double dz_230 = (J.Zn(B_228, ref S[520]) - J.Zn(A_227, ref S[521]));
double L2_231 = ((dx_229 * dx_229) + (dz_230 * dz_230));
double t_232 = ((((x_220 - J.Xn(A_227, ref S[522])) * dx_229) + ((z_221 - J.Zn(A_227, ref S[523])) * dz_230)) / L2_231);
if (((t_232 > (-0.05d)) && (t_232 < 1.1d))) { double tc_233 = Lib.Max(0d, Lib.Min(1d, t_232));
double lat_234 = Lib.Hypot(((x_220 - J.Xn(A_227, ref S[524])) - (dx_229 * tc_233)), ((z_221 - J.Zn(A_227, ref S[525])) - (dz_230 * tc_233)));
double w_235 = (1d - sstep_27(1.5d, 2.1d, lat_234));
_ = (y_226 = (Val)(Lib.Max(J.N(y_226), J.N(J.Add(y_226, (Val)(((J.N(J.Add(J.Get(WO_92, N.@base, ref S[526]), (Val)(((J.N(J.Get(M_222, N.th, ref S[527])) - J.N(J.Get(WO_92, N.@base, ref S[528]))) * tc_233)))) - J.N(y_226)) * w_235)))))));
}
}
return y_226;
}
public static double lodeH_96(double x_236, double z_237) { Val C_238 = J.Get(LD_95, N.court, ref S[529]);
Val K_239 = J.Get(LD_95, N.crag, ref S[530]);
Val A_240 = J.Get(LD_95, N.arch, ref S[531]);
Val Gd_241 = J.Get(LD_95, N.guard, ref S[532]);
double dc_242 = Lib.Max(Math.Abs((x_236 - J.Xn(C_238, ref S[533]))), Math.Abs((z_237 - J.Zn(C_238, ref S[534]))));
double dg_243 = Lib.Hypot((x_236 - J.Xn(Gd_241, ref S[535])), (z_237 - J.Zn(Gd_241, ref S[536])));
double dk_244 = Lib.Hypot((x_236 - J.Xn(K_239, ref S[537])), (z_237 - J.Zn(K_239, ref S[538])));
Val y_245 = J.Add(J.Get(LD_95, N.@base, ref S[539]), (Val)((((fbm_25(((x_236 * 0.05d) + 11d), ((z_237 * 0.05d) + 41d)) - 0.5d) * 1.4d) * (1d - sstep_27(34d, 42d, Lib.Hypot(x_236, z_237))))));
{ Arr t12 = (kept313 ??= J.It(J.A(J.A((-4d), (-6d), 4d, 1.8d), J.A(6d, (-24d), 3.5d, 1.6d), J.A(34d, 20d, 3d, 1.4d), J.A((-10d), 34d, 3d, 1.2d)))); for (int it12 = 0; it12 < t12.n; it12++) { Val kx_246 = J.At(t12.a[it12], 0d);
Val kz_247 = J.At(t12.a[it12], 1d);
Val kr_248 = J.At(t12.a[it12], 2d);
Val kh_249 = J.At(t12.a[it12], 3d);
{ _ = (y_245 = J.Add(y_245, (Val)((J.N(kh_249) * (1d - sstep_27((J.N(kr_248) * 0.4d), J.N(kr_248), Lib.Hypot((x_236 - J.N(kx_246)), (z_237 - J.N(kz_247)))))))));
} } }
_ = (y_245 = J.Add(y_245, (Val)(((J.N(J.Get(LD_95, N.@base, ref S[540])) - J.N(y_245)) * (1d - sstep_27((J.Gn(C_238, N.half, ref S[541]) + 1d), (J.Gn(C_238, N.half, ref S[542]) + 4d), dc_242))))));
_ = (y_245 = J.Add(y_245, (Val)((((J.N(J.Get(LD_95, N.@base, ref S[543])) - J.N(y_245)) * (1d - sstep_27(8d, 11d, dg_243))) * 0.85d))));
_ = (y_245 = J.Add(y_245, (Val)(((J.N(J.Get(LD_95, N.@base, ref S[544])) - J.N(y_245)) * (1d - sstep_27(5d, 8d, Lib.Hypot((x_236 - J.Xn(A_240, ref S[545])), (z_237 - J.Zn(A_240, ref S[546])))))))));
_ = (y_245 = J.Add(y_245, (Val)(((J.N(J.Get(LD_95, N.@base, ref S[547])) - J.N(y_245)) * (1d - sstep_27((J.Gn(K_239, N.r, ref S[548]) + 1d), (J.Gn(K_239, N.r, ref S[549]) + 5d), dk_244))))));
return Lib.Max(J.N(y_245), J.N(J.Add(J.Get(LD_95, N.@base, ref S[550]), (Val)((J.N(J.Get(K_239, N.h, ref S[551])) * (1d - sstep_27(J.Gn(K_239, N.r, ref S[552]), (J.Gn(K_239, N.r, ref S[553]) + 0.25d), dk_244)))))));
}
public static double slipH_98(double x_250, double z_251) { Val M_252 = J.Get(SD_97, N.mesa, ref S[554]);
double dm_253 = Lib.Hypot((x_250 - J.Xn(M_252, ref S[555])), (z_251 - J.Zn(M_252, ref S[556])));
Val y_254 = J.Add(J.Get(SD_97, N.@base, ref S[557]), (Val)((((fbm_25(((x_250 * 0.06d) + 31d), ((z_251 * 0.06d) + 7d)) - 0.5d) * 1.6d) * (1d - sstep_27(34d, 42d, Lib.Hypot(x_250, z_251))))));
{ Arr t13 = (kept314 ??= J.It(J.A(J.A((-14d), (-6d), 3.4d), J.A(4d, 6d, 2.6d), J.A((-26d), 14d, 3d), J.A(18d, 30d, 2.4d), J.A((-6d), (-22d), 2.8d)))); for (int it13 = 0; it13 < t13.n; it13++) { Val kx_256 = J.At(t13.a[it13], 0d);
Val kz_257 = J.At(t13.a[it13], 1d);
Val kr_258 = J.At(t13.a[it13], 2d);
{ _ = (y_254 = (J.N(y_254) - (0.9d * (1d - sstep_27((J.N(kr_258) * 0.5d), J.N(kr_258), Lib.Hypot((x_250 - J.N(kx_256)), (z_251 - J.N(kz_257))))))));
} } }
{ Arr t14 = J.It(J.Get(SD_97, N.flat, ref S[558])); for (int it14 = 0; it14 < t14.n; it14++) { Val fx_259 = J.At(t14.a[it14], 0d);
Val fz_260 = J.At(t14.a[it14], 1d);
Val fr_261 = J.At(t14.a[it14], 2d);
{ _ = (y_254 = J.Add(y_254, (Val)(((J.N(J.Get(SD_97, N.@base, ref S[559])) - J.N(y_254)) * (1d - sstep_27((J.N(fr_261) * 0.7d), J.N(fr_261), Lib.Hypot((x_250 - J.N(fx_259)), (z_251 - J.N(fz_260)))))))));
} } }
Val Gd_255 = J.Get(SD_97, N.guard, ref S[560]);
_ = (y_254 = J.Add(y_254, (Val)((((J.N(J.Get(SD_97, N.@base, ref S[561])) - J.N(y_254)) * (1d - sstep_27(9d, 12d, Lib.Hypot((x_250 - J.Xn(Gd_255, ref S[562])), (z_251 - J.Zn(Gd_255, ref S[563])))))) * 0.9d))));
return Lib.Max(J.N(y_254), J.N(J.Add(J.Get(SD_97, N.@base, ref S[564]), (Val)((J.N(J.Get(M_252, N.h, ref S[565])) * (1d - sstep_27(J.Gn(M_252, N.r, ref S[566]), (J.Gn(M_252, N.r, ref S[567]) + 0.25d), dm_253)))))));
}
public static bool mumBare_101(double lx_262, double lz_263) { double x_264 = default(double);
double z_265 = default(double);
x_264 = (lx_262 * SC_28);
z_265 = (lz_263 * SC_28);
if (J.T(J.M(MUM_BARE_100, N.some, ref S[568], J.F1((_114, p114_0) => { Val x0_266 = J.At(p114_0, 0d);
Val x1_267 = J.At(p114_0, 1d);
Val z0_268 = J.At(p114_0, 2d);
Val z1_269 = J.At(p114_0, 3d);
return (Val)(((((x_264 > (J.N(x0_266) - 0.6d)) && (x_264 < J.N(J.Add(x1_267, (Val)(0.6d))))) && (z_265 > (J.N(z0_268) - 0.6d))) && (z_265 < J.N(J.Add(z1_269, (Val)(0.6d)))))); })))) { return true;
}
return ((Lib.Hypot((x_264 - 48d), (z_265 + 9.6d)) < 10.6d) || (Lib.Hypot((x_264 + 35.2d), (z_265 + 24d)) < 15d));
}
public static double mumH_102(double x_270, double z_271) { Val T_272 = J.Get(MF_99, N.tor, ref S[569]);
Val y_273 = J.Add(J.Get(MF_99, N.@base, ref S[570]), (Val)((((fbm_25(((x_270 * 0.05d) + 71d), ((z_271 * 0.05d) + 29d)) - 0.5d) * 2d) * (1d - sstep_27(34d, 42d, Lib.Hypot(x_270, z_271))))));
{ Arr t16 = J.It(J.Get(MF_99, N.flat, ref S[571])); for (int it16 = 0; it16 < t16.n; it16++) { Val fx_274 = J.At(t16.a[it16], 0d);
Val fz_275 = J.At(t16.a[it16], 1d);
Val fr_276 = J.At(t16.a[it16], 2d);
{ _ = (y_273 = J.Add(y_273, (Val)(((J.N(J.Get(MF_99, N.@base, ref S[572])) - J.N(y_273)) * (1d - sstep_27((J.N(fr_276) * 0.7d), J.N(fr_276), Lib.Hypot((x_270 - J.N(fx_274)), (z_271 - J.N(fz_275)))))))));
} } }
return Lib.Max(J.N(y_273), J.N(J.Add(J.Get(MF_99, N.@base, ref S[573]), (Val)((J.N(J.Get(T_272, N.h, ref S[574])) * (1d - sstep_27(J.Gn(T_272, N.r, ref S[575]), (J.Gn(T_272, N.r, ref S[576]) + 0.25d), Lib.Hypot((x_270 - J.Xn(T_272, ref S[577])), (z_271 - J.Zn(T_272, ref S[578]))))))))));
}
public static Val glissRect_105(Val R_279) { Val had_280 = J.GetK(glissRects_104, R_279);
if (J.T(had_280)) { return had_280;
}
Val r_281 = J.GetK(J.Get(GL_103, N.rinks, ref S[579]), R_279);
double w_282 = (J.Len(J.At(J.Get(r_281, N.rows, ref S[580]), 0d)) * J.Gn(GL_103, N.CS, ref S[581]));
double h_283 = (J.Len(J.Get(r_281, N.rows, ref S[582])) * J.Gn(GL_103, N.CS, ref S[583]));
return J.SetK(glissRects_104, R_279, J.O(L31, J.Get(r_281, N.x0, ref S[584]), (J.Gn(r_281, N.x0, ref S[585]) + w_282), J.Get(r_281, N.z0, ref S[586]), (J.Gn(r_281, N.z0, ref S[587]) + h_283)));
}
public static double glissMere_106(double x_284, double z_285) { Val M_286 = J.Get(GL_103, N.mere, ref S[588]);
double d_287 = ((Lib.Hypot((x_284 / J.Gn(M_286, N.ax, ref S[589])), ((z_285 - J.Zn(M_286, ref S[590])) / J.Gn(M_286, N.az, ref S[591]))) - 1d) * Lib.Min(J.Gn(M_286, N.ax, ref S[592]), J.Gn(M_286, N.az, ref S[593])));
{ Arr t17 = (kept315 ??= J.It(J.A("east", "north", "lead", "arena"))); for (int it17 = 0; it17 < t17.n; it17++) { Val k_288 = t17.a[it17];
{ Val R_289 = glissRect_105(k_288);
_ = (d_287 = Lib.Min(d_287, Lib.Max(Lib.Max(Lib.Max(((J.Gn(R_289, N.x0, ref S[594]) - 1.5d) - x_284), ((x_284 - J.Gn(R_289, N.x1, ref S[595])) - 1.5d)), ((J.Gn(R_289, N.z0, ref S[596]) - 1.5d) - z_285)), ((z_285 - J.Gn(R_289, N.z1, ref S[597])) - 1.5d))));
} } }
return d_287;
}
public static bool glissOnIce_107(double x_290, double z_291) { return (glissMere_106((x_290 - J.Xn(GLISS_54, ref S[600])), (z_291 - J.Zn(GLISS_54, ref S[601]))) < 0.5d);
}
public static Val glissH_108(double lx_292, double lz_293) { double x_294 = (lx_292 * SC_28);
double z_295 = (lz_293 * SC_28);
double r_296 = Lib.Hypot(x_294, z_295);
Val y_297 = J.Add(J.Get(GL_103, N.@base, ref S[602]), (Val)(((((fbm_25(((lx_292 * 0.06d) + 13d), ((lz_293 * 0.06d) + 41d)) - 0.5d) * 2.6d) * sstep_27(6d, 12d, Lib.Hypot((x_294 - J.Xn(J.Get(GL_103, N.heart, ref S[603]), ref S[604])), (z_295 - J.Zn(J.Get(GL_103, N.heart, ref S[605]), ref S[606]))))) * (1d - sstep_27(64d, 76d, r_296)))));
_ = (y_297 = J.Add(y_297, (Val)((((3.2d * g_26((x_294 + 30d), (z_295 + 66d), 7d)) + (2.6d * g_26((x_294 - 58d), (z_295 + 40d), 6d))) + (2.2d * g_26((x_294 - 64d), (z_295 - 30d), 5d))))));
_ = (y_297 = J.Add(J.Get(GL_103, N.ice, ref S[607]), (Val)(((J.N(y_297) - J.N(J.Get(GL_103, N.ice, ref S[608]))) * sstep_27(0d, 5d, glissMere_106(x_294, z_295))))));
Val H_298 = glissRect_105((Val)("ivo"));
Val D_299 = J.Get(GL_103, N.dock, ref S[609]);
{ Arr t18 = J.It(J.A(J.A(H_298, J.Get(GL_103, N.@base, ref S[610])), J.A(D_299, J.Get(GL_103, N.deck, ref S[611])))); for (int it18 = 0; it18 < t18.n; it18++) { Val Q_300 = J.At(t18.a[it18], 0d);
Val lv_301 = J.At(t18.a[it18], 1d);
{ double d_302 = Lib.Max(Lib.Max(Lib.Max((J.Gn(Q_300, N.x0, ref S[612]) - x_294), (x_294 - J.Gn(Q_300, N.x1, ref S[613]))), (J.Gn(Q_300, N.z0, ref S[614]) - z_295)), (z_295 - J.Gn(Q_300, N.z1, ref S[615])));
_ = (y_297 = J.Add(lv_301, (Val)(((J.N(y_297) - J.N(lv_301)) * sstep_27(1d, 4d, d_302)))));
} } }
return y_297;
}
public static double spanH_110(double x_303, double z_304) { Val M_305 = J.Get(SP_109, N.mesa, ref S[616]);
Val Cg_306 = J.Get(SP_109, N.crag, ref S[617]);
Val Hl_307 = J.Get(SP_109, N.hill, ref S[618]);
Val y_308 = J.Add(J.Get(SP_109, N.@base, ref S[619]), (Val)((((fbm_25(((x_303 * 0.05d) + 51d), ((z_304 * 0.05d) + 17d)) - 0.5d) * 2.2d) * (1d - sstep_27(34d, 42d, Lib.Hypot(x_303, z_304))))));
{ Arr t19 = J.It(J.Get(SP_109, N.flat, ref S[620])); for (int it19 = 0; it19 < t19.n; it19++) { Val fx_310 = J.At(t19.a[it19], 0d);
Val fz_311 = J.At(t19.a[it19], 1d);
Val fr_312 = J.At(t19.a[it19], 2d);
{ _ = (y_308 = J.Add(y_308, (Val)(((J.N(J.Get(SP_109, N.@base, ref S[621])) - J.N(y_308)) * (1d - sstep_27((J.N(fr_312) * 0.7d), J.N(fr_312), Lib.Hypot((x_303 - J.N(fx_310)), (z_304 - J.N(fz_311)))))))));
} } }
double dh_309 = Lib.Hypot((x_303 - J.Xn(Hl_307, ref S[622])), (z_304 - J.Zn(Hl_307, ref S[623])));
if ((dh_309 < J.Gn(Hl_307, N.r, ref S[625]))) { _ = (y_308 = (Val)(Lib.Max(J.N(y_308), J.N(J.Add(J.Get(SP_109, N.@base, ref S[626]), (Val)((J.N(J.Get(Hl_307, N.h, ref S[627])) * (0.5d + (0.5d * Lib.Cos(((Math.PI * dh_309) / J.Gn(Hl_307, N.r, ref S[628]))))))))))));
}
_ = (y_308 = (Val)(Lib.Max(J.N(y_308), J.N(J.Add(J.Get(SP_109, N.@base, ref S[629]), (Val)((J.N(J.Get(M_305, N.h, ref S[630])) * (1d - sstep_27(J.Gn(M_305, N.r, ref S[631]), (J.Gn(M_305, N.r, ref S[632]) + 0.25d), Lib.Hypot((x_303 - J.Xn(M_305, ref S[633])), (z_304 - J.Zn(M_305, ref S[634]))))))))))));
return Lib.Max(J.N(y_308), J.N(J.Add(J.Get(SP_109, N.@base, ref S[635]), (Val)((J.N(J.Get(Cg_306, N.h, ref S[636])) * (1d - sstep_27(J.Gn(Cg_306, N.r, ref S[637]), (J.Gn(Cg_306, N.r, ref S[638]) + 0.25d), Lib.Hypot((x_303 - J.Xn(Cg_306, ref S[639])), (z_304 - J.Zn(Cg_306, ref S[640]))))))))));
}
public static Val swayH_112(double x_313, double z_314) { Val y_315 = J.Add(J.Get(SW_111, N.@base, ref S[641]), (Val)((((fbm_25(((x_313 * 0.05d) + 11d), ((z_314 * 0.05d) + 3d)) - 0.5d) * 2d) * (1d - sstep_27(34d, 42d, Lib.Hypot(x_313, z_314))))));
{ Arr t20 = (kept316 ??= J.It(J.A(J.A((-6d), 8d, 0.6d), J.A(12d, 14d, 2.1d), J.A((-28d), (-4d), 1.2d), J.A(8d, (-26d), 2.6d), J.A(30d, 24d, 0.3d)))); for (int it20 = 0; it20 < t20.n; it20++) { Val rx_316 = J.At(t20.a[it20], 0d);
Val rz_317 = J.At(t20.a[it20], 1d);
Val ra_318 = J.At(t20.a[it20], 2d);
{ double dx_319 = (x_313 - J.N(rx_316));
double dz_320 = (z_314 - J.N(rz_317));
double along_321 = ((dx_319 * Lib.Cos(J.N(ra_318))) + (dz_320 * Lib.Sin(J.N(ra_318))));
double across_322 = (((-dx_319) * Lib.Sin(J.N(ra_318))) + (dz_320 * Lib.Cos(J.N(ra_318))));
_ = (y_315 = J.Add(y_315, (Val)(((0.7d * (1d - sstep_27(0.4d, 1.4d, Math.Abs(across_322)))) * (1d - sstep_27(4d, 9d, Math.Abs(along_321)))))));
} } }
{ Arr t21 = J.It(J.Get(SW_111, N.flat, ref S[642])); for (int it21 = 0; it21 < t21.n; it21++) { Val fx_323 = J.At(t21.a[it21], 0d);
Val fz_324 = J.At(t21.a[it21], 1d);
Val fr_325 = J.At(t21.a[it21], 2d);
{ _ = (y_315 = J.Add(y_315, (Val)(((J.N(J.Get(SW_111, N.@base, ref S[643])) - J.N(y_315)) * (1d - sstep_27((J.N(fr_325) * 0.7d), J.N(fr_325), Lib.Hypot((x_313 - J.N(fx_323)), (z_314 - J.N(fz_324)))))))));
} } }
return y_315;
}
public static double trunH_113(double x_326, double z_327) { Val M_328 = J.Get(TR_94, N.mesa, ref S[644]);
Val D_329 = J.Get(TR_94, N.depot, ref S[645]);
double dm_330 = Lib.Hypot((x_326 - J.Xn(M_328, ref S[646])), (z_327 - J.Zn(M_328, ref S[647])));
double dd_331 = Lib.Hypot((x_326 - J.Xn(D_329, ref S[648])), (z_327 - J.Zn(D_329, ref S[649])));
Val y_332 = J.Add(J.Get(TR_94, N.@base, ref S[650]), (Val)(((((fbm_25(((x_326 * 0.04d) + 31d), ((z_327 * 0.04d) + 7d)) - 0.5d) * 1.1d) * (1d - sstep_27(34d, 42d, Lib.Hypot(x_326, z_327)))) * sstep_27((J.Gn(M_328, N.r, ref S[651]) + 1d), (J.Gn(M_328, N.r, ref S[652]) + 4d), dm_330))));
_ = (y_332 = J.Add(y_332, (Val)((J.N(J.Get(D_329, N.h, ref S[653])) * (1d - sstep_27(J.Gn(D_329, N.r0, ref S[654]), J.N(J.Get(D_329, N.r1, ref S[655])), dd_331))))));
return Lib.Max(J.N(y_332), (J.N(J.Get(M_328, N.h, ref S[656])) * (1d - sstep_27(J.Gn(M_328, N.r, ref S[657]), (J.Gn(M_328, N.r, ref S[658]) + 0.3d), dm_330))));
}
public static Val weirH_114(double x_333, double z_334) { double d_335 = Lib.Hypot((x_333 - J.Xn(J.Get(WF_91, N.c, ref S[659]), ref S[660])), (z_334 - J.Zn(J.Get(WF_91, N.c, ref S[661]), ref S[662])));
Val y_336 = J.Add(J.Get(WF_91, N.@base, ref S[663]), (Val)(((((fbm_25(((x_333 * 0.06d) + 3d), ((z_334 * 0.06d) + 9d)) - 0.5d) * 1.4d) * sstep_27((J.Gn(J.Get(WF_91, N.t1, ref S[664]), N.r, ref S[665]) + 2d), (J.Gn(J.Get(WF_91, N.t1, ref S[666]), N.r, ref S[667]) + 6d), d_335)) * (1d - sstep_27(36d, 42d, Lib.Hypot(x_333, z_334))))));
_ = (y_336 = J.Add(y_336, (Val)(((J.N(J.Get(J.Get(WF_91, N.t1, ref S[668]), N.h, ref S[669])) - J.N(J.Get(WF_91, N.@base, ref S[670]))) * (1d - sstep_27(J.Gn(J.Get(WF_91, N.t1, ref S[671]), N.r, ref S[672]), (J.Gn(J.Get(WF_91, N.t1, ref S[673]), N.r, ref S[674]) + 0.8d), d_335))))));
_ = (y_336 = J.Add(y_336, (Val)(((J.N(J.Get(J.Get(WF_91, N.sum, ref S[675]), N.h, ref S[676])) - J.N(J.Get(J.Get(WF_91, N.t1, ref S[677]), N.h, ref S[678]))) * (1d - sstep_27(J.Gn(J.Get(WF_91, N.sum, ref S[679]), N.r, ref S[680]), (J.Gn(J.Get(WF_91, N.sum, ref S[681]), N.r, ref S[682]) + 0.8d), d_335))))));
return y_336;
}
public static Val tindH_115(double x_337, double z_338) { Val y_339 = J.Add(J.Get(TF_90, N.@base, ref S[683]), (Val)(((((fbm_25(((x_337 * 0.05d) + 7d), ((z_338 * 0.05d) + 2d)) - 0.5d) * 2.4d) * sstep_27(5d, 12d, Lib.Hypot((x_337 - J.Xn(J.Get(TF_90, N.heart, ref S[684]), ref S[685])), (z_338 - J.Zn(J.Get(TF_90, N.heart, ref S[686]), ref S[687]))))) * (1d - sstep_27(34d, 42d, Lib.Hypot(x_337, z_338))))));
_ = (y_339 = J.Add(y_339, (Val)((J.N(J.Get(J.Get(TF_90, N.mesa, ref S[688]), N.h, ref S[689])) * (1d - sstep_27(J.Gn(J.Get(TF_90, N.mesa, ref S[690]), N.r, ref S[691]), (J.Gn(J.Get(TF_90, N.mesa, ref S[692]), N.r, ref S[693]) + 1.2d), Lib.Hypot((x_337 - J.Xn(J.Get(TF_90, N.mesa, ref S[694]), ref S[695])), (z_338 - J.Zn(J.Get(TF_90, N.mesa, ref S[696]), ref S[697])))))))));
return y_339;
}
public static double wickField_117(double x_340, double z_341) { double k_342 = 0d;
{ Arr t22 = J.It(J.Get(WICK_116, N.fields, ref S[698])); for (int it22 = 0; it22 < t22.n; it22++) { Val cx_343 = J.At(t22.a[it22], 0d);
Val cz_344 = J.At(t22.a[it22], 1d);
Val a_345 = J.At(t22.a[it22], 2d);
Val b_346 = J.At(t22.a[it22], 3d);
Val r_347 = J.At(t22.a[it22], 4d);
{ double dx_348 = (x_340 - J.N(cx_343));
double dz_349 = (z_341 - J.N(cz_344));
double u_350 = (((dx_348 * Lib.Cos(J.N(r_347))) + (dz_349 * Lib.Sin(J.N(r_347)))) / J.N(a_345));
double w_351 = (((dz_349 * Lib.Cos(J.N(r_347))) - (dx_348 * Lib.Sin(J.N(r_347)))) / J.N(b_346));
_ = (k_342 = Lib.Max(k_342, (1d - sstep_27(0.86d, 1.02d, Lib.Max(Math.Abs(u_350), Math.Abs(w_351))))));
} } }
return k_342;
}
public static double wickH_118(Val x_352, Val z_353) { double d_354 = Lib.Hypot((J.N(x_352) - J.Xn(J.Get(WICK_116, N.square, ref S[699]), ref S[700])), (J.N(z_353) - J.Zn(J.Get(WICK_116, N.square, ref S[701]), ref S[702])));
Val b_355 = J.Get(WICK_116, N.bluff, ref S[703]);
Val m_356 = J.Get(WICK_116, N.mill, ref S[704]);
double flat_357 = (sstep_27(26d, 46d, d_354) * sstep_27((J.Gn(b_355, N.r, ref S[705]) + 1d), (J.Gn(b_355, N.r, ref S[706]) + 16d), Lib.Hypot((J.N(x_352) - J.Xn(b_355, ref S[707])), (J.N(z_353) - J.Zn(b_355, ref S[708])))));
return ((((((((fbm_25(((J.N(x_352) * 0.035d) + 21d), ((J.N(z_353) * 0.035d) + 9d)) - 0.5d) * 9d) * flat_357) + (15d * g_26((J.N(x_352) - J.Xn(m_356, ref S[709])), (J.N(z_353) - J.Zn(m_356, ref S[710])), 17d))) + (J.N(J.Get(b_355, N.h, ref S[711])) * (1d - sstep_27(J.Gn(b_355, N.r, ref S[712]), (J.Gn(b_355, N.r, ref S[713]) + 5d), (Lib.Hypot((J.N(x_352) - J.Xn(b_355, ref S[714])), (J.N(z_353) - J.Zn(b_355, ref S[715]))) + ((fbm_25((J.N(x_352) * 0.12d), (J.N(z_353) * 0.12d)) - 0.5d) * 5d)))))) + (7d * g_26(J.N(J.Add(x_352, (Val)(66d))), (J.N(z_353) - 58d), 14d))) + (5d * g_26((J.N(x_352) - 66d), (J.N(z_353) - 52d), 12d))) - (4d * g_26((J.N(x_352) - 20d), J.N(J.Add(z_353, (Val)(58d))), 9d)));
}
public static double reedH_120(Val x_358, Val z_359) { double d_360 = Lib.Hypot(J.N(x_358), J.N(z_359));
double n_361 = (fbm_25(((J.N(x_358) * 0.09d) + 3d), ((J.N(z_359) * 0.09d) + 8d)) - 0.5d);
double y_362 = (((-6d) + (n_361 * 2.4d)) + ((8d + (n_361 * 5d)) * sstep_27(133d, 143d, d_360)));
{ Arr t23 = J.It((Val)J.A0().Add(J.A(J.X(J.Get(REED_119, N.harbour, ref S[716]), ref S[717]), J.Z(J.Get(REED_119, N.harbour, ref S[718]), ref S[719]), J.Get(J.Get(REED_119, N.harbour, ref S[720]), N.r, ref S[721]), J.Get(J.Get(REED_119, N.harbour, ref S[722]), N.h, ref S[723]))).Add(J.A(J.X(J.Get(REED_119, N.lamp, ref S[724]), ref S[725]), J.Z(J.Get(REED_119, N.lamp, ref S[726]), ref S[727]), J.Get(J.Get(REED_119, N.lamp, ref S[728]), N.r, ref S[729]), J.Get(J.Get(REED_119, N.lamp, ref S[730]), N.h, ref S[731]))).AddAll(J.Get(REED_119, N.shoals, ref S[732]))); for (int it23 = 0; it23 < t23.n; it23++) { Val cx_363 = J.At(t23.a[it23], 0d);
Val cz_364 = J.At(t23.a[it23], 1d);
Val r_365 = J.At(t23.a[it23], 2d);
Val h_366 = J.At(t23.a[it23], 3d);
{ double e_367 = (Lib.Hypot((J.N(x_358) - J.N(cx_363)), (J.N(z_359) - J.N(cz_364))) + (n_361 * 5d));
if ((e_367 > (J.N(r_365) * 1.4d))) { continue;
}
double k_368 = (1d - sstep_27((J.N(r_365) * 0.62d), (J.N(r_365) * 1.3d), e_367));
_ = (y_362 = Lib.Max(y_362, (y_362 + ((J.N(J.Add(h_366, (Val)((n_361 * ((J.N(r_365) > 20d) ? 0.6d : 1.6d))))) - y_362) * k_368))));
} } }
return y_362;
}
public static double downH_122(Val x_369, Val z_370) { double d_371 = Lib.Hypot(J.N(x_369), J.N(z_370));
double hx_372 = (J.N(x_369) - J.Xn(J.Get(DOWN_121, N.horn, ref S[733]), ref S[734]));
double hz_373 = (J.N(z_370) - J.Zn(J.Get(DOWN_121, N.horn, ref S[735]), ref S[736]));
double y_374 = (((13d + (6.2d * Lib.Sin(((J.N(x_369) * 0.084d) + (0.7d * Lib.Sin((J.N(z_370) * 0.031d))))))) + (4.6d * Lib.Sin((((J.N(z_370) * 0.078d) + 1.2d) + (0.6d * Lib.Sin((J.N(x_369) * 0.027d))))))) + (14d * Math.Exp(((-((hx_372 * hx_372) + (hz_373 * hz_373))) / 1100d))));
_ = (y_374 += ((8d - y_374) * sstep_27(138d, 156d, d_371)));
double k_375 = (1d - sstep_27((J.Gn(J.Get(DOWN_121, N.hark, ref S[737]), N.r, ref S[738]) * 0.8d), (J.Gn(J.Get(DOWN_121, N.hark, ref S[739]), N.r, ref S[740]) * 1.9d), Lib.Hypot((J.N(x_369) - J.Xn(J.Get(DOWN_121, N.hark, ref S[741]), ref S[742])), (J.N(z_370) - J.Zn(J.Get(DOWN_121, N.hark, ref S[743]), ref S[744])))));
return (y_374 + ((9d - y_374) * k_375));
}
public static double hollH_124(Val x_376, Val z_377) { double d_378 = Lib.Hypot(J.N(x_376), J.N(z_377));
double n_379 = (fbm_25(((J.N(x_376) * 0.05d) + 11d), ((J.N(z_377) * 0.05d) + 4d)) - 0.5d);
double y_380 = ((n_379 * 2d) + ((7.4d + (n_379 * 3d)) * sstep_27(66d, 88d, d_378)));
{ Arr t24 = J.It((Val)J.A0().Add(J.A(J.X(J.Get(HOLL_123, N.well, ref S[745]), ref S[746]), J.Z(J.Get(HOLL_123, N.well, ref S[747]), ref S[748]), J.Get(J.Get(HOLL_123, N.well, ref S[749]), N.r, ref S[750]), J.Get(J.Get(HOLL_123, N.well, ref S[751]), N.h, ref S[752]))).Add(J.A(J.X(J.Get(HOLL_123, N.street, ref S[753]), ref S[754]), J.Z(J.Get(HOLL_123, N.street, ref S[755]), ref S[756]), J.Get(J.Get(HOLL_123, N.street, ref S[757]), N.r, ref S[758]), J.Get(J.Get(HOLL_123, N.street, ref S[759]), N.h, ref S[760]))).AddAll(J.Get(HOLL_123, N.dry, ref S[761]))); for (int it24 = 0; it24 < t24.n; it24++) { Val cx_381 = J.At(t24.a[it24], 0d);
Val cz_382 = J.At(t24.a[it24], 1d);
Val r_383 = J.At(t24.a[it24], 2d);
Val h_384 = J.At(t24.a[it24], 3d);
{ double k_385 = (1d - sstep_27((J.N(r_383) * 0.75d), (J.N(r_383) * 1.5d), Lib.Hypot((J.N(x_376) - J.N(cx_381)), (J.N(z_377) - J.N(cz_382)))));
_ = (y_380 += ((J.N(h_384) - y_380) * k_385));
} } }
return y_380;
}
public static double fairH_126(Val x_386, Val z_387) { double d_388 = Lib.Hypot(J.N(x_386), J.N(z_387));
return (2.5d + (((fbm_25(((J.N(x_386) * 0.04d) + 2d), ((J.N(z_387) * 0.04d) + 7d)) - 0.5d) * 3d) * sstep_27(48d, 84d, d_388)));
}
public static Val LEVEL_OF_131(Val id_595) { Val r_596 = J.GetK(REGION_130, id_595);
return (J.Eq(r_596, (Val)("arena")) ? (Val)("hush") : r_596);
}
public static Val levelSees_133(Val level_598) { Val r_599 = J.M(ROADS_128, N.find, ref S[762], J.F1((_133, x_600) => (Val)(J.Eq((Val)(("road-" + J.S(J.Get(x_600, N.to, ref S[763])))), level_598))));
if (J.T(r_599)) { return Lib.New_Set(J.A(level_598, J.Get(r_599, N.from, ref S[764]), J.Get(r_599, N.to, ref S[765])));
}
return Lib.New_Set((Val)J.A0().Add(level_598).AddAll(J.M(J.M(ROADS_128, N.filter, ref S[766], J.F1((_134, x_601) => (Val)((J.Eq(J.Get(x_601, N.from, ref S[767]), level_598) || J.Eq(J.Get(x_601, N.to, ref S[768]), level_598))))), N.map, ref S[769], J.F1((_135, x_602) => (Val)(("road-" + J.S(J.Get(x_602, N.to, ref S[770]))))))));
}
public static Val levelAt_134(double x_603, double z_604, double margin_605) { double best_606 = 1000000000d;
Val id_607 = Val.Null;
{ Arr t26 = J.It(ISLANDS_127); for (int it26 = 0; it26 < t26.n; it26++) { Val isl_608 = t26.a[it26];
{ double d_609 = (Lib.Hypot((x_603 - J.Gn(isl_608, N.cx, ref S[771])), (z_604 - J.Gn(isl_608, N.cz, ref S[772]))) - (J.N(J.Get(isl_608, N.R, ref S[773])) * J.N((J.T(out Val t27, J.Get(isl_608, N.S, ref S[774])) ? t27 : (Val)(1d)))));
if ((d_609 < best_606)) { _ = (best_606 = d_609);
_ = (id_607 = J.Get(isl_608, N.id, ref S[775]));
}
} } }
return ((best_606 < margin_605) ? LEVEL_OF_131(id_607) : Val.Null);
}
public static Val regionAt_135(double x_610, double z_611, Val p137_2) { Val yRef_612 = J.Def(p137_2) ? p137_2 : (Val)(1000000000d);
double best_613 = (-double.PositiveInfinity);
Val id_614 = Val.Null;
{ Arr t28 = J.It(nearIsles_142(x_610, z_611)); for (int it28 = 0; it28 < t28.n; it28++) { Val isl_615 = t28.a[it28];
{ Val S_616 = (J.T(out Val t29, J.Get(isl_615, N.S, ref S[776])) ? t29 : (Val)(1d));
double lx_617 = ((x_610 - J.Gn(isl_615, N.cx, ref S[777])) / J.N(S_616));
double lz_618 = ((z_611 - J.Gn(isl_615, N.cz, ref S[778])) / J.N(S_616));
double r2_619 = ((lx_617 * lx_617) + (lz_618 * lz_618));
if (((r2_619 > ((J.N(J.Get(isl_615, N.R, ref S[781])) * J.N(J.Get(isl_615, N.R, ref S[782]))) * 1.5d)) || (Math.Sqrt(r2_619) > edgeR_137(isl_615, Lib.Atan2(lz_618, lx_617))))) { continue;
}
double y_620 = (J.Gn(isl_615, N.cy, ref S[783]) + localH_138(isl_615, lx_617, lz_618));
if (((y_620 <= J.N(J.Add(J.Add(yRef_612, (Val)(0.7d)), (Val)(((J.N(J.Get(isl_615, N.R, ref S[787])) < 10d) ? 1.2d : 4d))))) && (y_620 > best_613))) { _ = (best_613 = y_620);
_ = (id_614 = J.Get(isl_615, N.id, ref S[788]));
}
} } }
return (J.T(out Val t30, id_614) ? J.GetK(REGION_130, id_614) : t30);
}
public static Val surfaceAt_136(double x_621, double z_622) { double best_623 = (-double.PositiveInfinity);
Val id_624 = Val.Null;
{ Arr t31 = J.It(nearIsles_142(x_621, z_622)); for (int it31 = 0; it31 < t31.n; it31++) { Val isl_625 = t31.a[it31];
{ Val S_626 = (J.T(out Val t32, J.Get(isl_625, N.S, ref S[789])) ? t32 : (Val)(1d));
double lx_627 = ((x_621 - J.Gn(isl_625, N.cx, ref S[790])) / J.N(S_626));
double lz_628 = ((z_622 - J.Gn(isl_625, N.cz, ref S[791])) / J.N(S_626));
double r2_629 = ((lx_627 * lx_627) + (lz_628 * lz_628));
if (((r2_629 > ((J.N(J.Get(isl_625, N.R, ref S[794])) * J.N(J.Get(isl_625, N.R, ref S[795]))) * 1.5d)) || (Math.Sqrt(r2_629) > edgeR_137(isl_625, Lib.Atan2(lz_628, lx_627))))) { continue;
}
double y_630 = (J.Gn(isl_625, N.cy, ref S[796]) + localH_138(isl_625, lx_627, lz_628));
if ((y_630 > best_623)) { _ = (best_623 = y_630);
_ = (id_624 = J.Get(isl_625, N.id, ref S[797]));
}
} } }
return (J.T(out Val t33, id_624) ? J.O(L64, best_623, id_624, J.GetK(REGION_130, id_624)) : t33);
}
public static double edgeR_137(Val isl_631, double ang_632) { double s_633 = (J.N(J.Get(isl_631, N.seed, ref S[798])) * 1.7d);
return (J.N(J.Get(isl_631, N.R, ref S[799])) * (((1d + (J.N(J.Get(isl_631, N.wob, ref S[800])) * Lib.Sin(((3d * ang_632) + s_633)))) + ((J.N(J.Get(isl_631, N.wob, ref S[801])) * 0.6d) * Lib.Sin(((5d * ang_632) + (s_633 * 2.3d))))) + ((J.N(J.Get(isl_631, N.wob, ref S[802])) * 0.4d) * Lib.Sin(((9d * ang_632) + (s_633 * 4.1d))))));
}
public static double localH_138(Val isl_634, double lx_635, double lz_636) { double r_637 = Lib.Hypot(lx_635, lz_636);
double R_638 = edgeR_137(isl_634, Lib.Atan2(lz_636, lx_635));
return (J.N(J.M(isl_634, N.h, ref S[803], lx_635, lz_636)) - (1.1d * sstep_27(0.86d, 1d, (r_637 / R_638))));
}
public static Val nearIsles_142(double x_639, double z_640) { if ((!J.T(near_141) || !J.Eq(J.Get(near_141, N.n, ref S[804]), (Val)(J.Len(ISLANDS_127))))) { _ = (near_141 = Lib.New_Map());
_ = J.Set(near_141, N.n, ref S[805], J.Len(ISLANDS_127));
{ Arr t35 = J.It(ISLANDS_127); for (int it35 = 0; it35 < t35.n; it35++) { Val isl_641 = t35.a[it35];
{ double r_642 = ((J.N(J.Get(isl_641, N.R, ref S[806])) * J.N((J.T(out Val t36, J.Get(isl_641, N.S, ref S[807])) ? t36 : (Val)(1d)))) * 1.23d);
double f_643(double v_644) => Math.Floor((v_644 / CELL_139));
{ double i_645 = f_643((J.Gn(isl_641, N.cx, ref S[808]) - r_642));
for (; (i_645 <= f_643((J.Gn(isl_641, N.cx, ref S[810]) + r_642))); i_645++) { { { double j_646 = f_643((J.Gn(isl_641, N.cz, ref S[811]) - r_642));
for (; (j_646 <= f_643((J.Gn(isl_641, N.cz, ref S[813]) + r_642))); j_646++) { { double k_647 = ((i_645 * 100003d) + j_646);
if (J.T(J.M(near_141, N.has, ref S[814], k_647))) { _ = J.M(J.M(near_141, N.get, ref S[815], k_647), N.push, ref S[816], isl_641);
} else { _ = J.M(near_141, N.set, ref S[817], k_647, J.A(isl_641));
}
} } }
} } }
} } }
}
return (J.T(out Val t37, J.M(near_141, N.get, ref S[818], ((Math.Floor((x_639 / CELL_139)) * 100003d) + Math.Floor((z_640 / CELL_139))))) ? t37 : NONE_140);
}
public static double groundAt_143(double x_648, double z_649, double yRef_650) { double best_651 = (-double.PositiveInfinity);
{ Arr t38 = J.It(nearIsles_142(x_648, z_649)); for (int it38 = 0; it38 < t38.n; it38++) { Val isl_652 = t38.a[it38];
{ Val S_653 = (J.T(out Val t39, J.Get(isl_652, N.S, ref S[819])) ? t39 : (Val)(1d));
double lx_654 = ((x_648 - J.Gn(isl_652, N.cx, ref S[820])) / J.N(S_653));
double lz_655 = ((z_649 - J.Gn(isl_652, N.cz, ref S[821])) / J.N(S_653));
double r2_656 = ((lx_654 * lx_654) + (lz_655 * lz_655));
if ((r2_656 > ((J.N(J.Get(isl_652, N.R, ref S[824])) * J.N(J.Get(isl_652, N.R, ref S[825]))) * 1.5d))) { continue;
}
if ((Math.Sqrt(r2_656) > edgeR_137(isl_652, Lib.Atan2(lz_655, lx_654)))) { continue;
}
double y_657 = (J.Gn(isl_652, N.cy, ref S[826]) + localH_138(isl_652, lx_654, lz_655));
{ Arr t40 = J.It(WATERS_86); for (int it40 = 0; it40 < t40.n; it40++) { Val w_658 = t40.a[it40];
{ if (J.Eq(J.Get(w_658, N.island, ref S[827]), J.Get(isl_652, N.id, ref S[828]))) { double wy_659 = (J.N(J.Add(J.Get(isl_652, N.cy, ref S[829]), J.Get(w_658, N.level, ref S[830]))) - 0.75d);
if ((y_657 < wy_659)) { _ = (y_657 = wy_659);
}
}
} } }
if (((y_657 <= ((yRef_650 + 0.7d) + ((J.N(J.Get(isl_652, N.R, ref S[834])) < 10d) ? 1.2d : 4d))) && (y_657 > best_651))) { _ = (best_651 = y_657);
}
} } }
return best_651;
}
public static bool inWater_144(double x_660, double z_661, double y_662) { { Arr t41 = J.It(WATERS_86); for (int it41 = 0; it41 < t41.n; it41++) { Val w_663 = t41.a[it41];
{ Val m_664 = J.GetK(byId_129, J.Get(w_663, N.island, ref S[835]));
Val S_665 = (J.T(out Val t42, J.Get(m_664, N.S, ref S[836])) ? t42 : (Val)(1d));
double lx_666 = (((x_660 - J.Gn(m_664, N.cx, ref S[837])) / J.N(S_665)) - J.Gn(w_663, N.lx, ref S[838]));
double lz_667 = (((z_661 - J.Gn(m_664, N.cz, ref S[839])) / J.N(S_665)) - J.Gn(w_663, N.lz, ref S[840]));
if ((((((lx_666 * lx_666) + (lz_667 * lz_667)) < (J.Gn(w_663, N.r, ref S[843]) * J.Gn(w_663, N.r, ref S[844]))) && (y_662 < J.N(J.Add(J.Add(J.Get(m_664, N.cy, ref S[847]), J.Get(w_663, N.level, ref S[848])), (Val)(0.1d))))) && ((J.Gn(m_664, N.cy, ref S[854]) + localH_138(m_664, ((x_660 - J.Gn(m_664, N.cx, ref S[855])) / J.N(S_665)), ((z_661 - J.Gn(m_664, N.cz, ref S[856])) / J.N(S_665)))) < J.N(J.Add(J.Get(m_664, N.cy, ref S[857]), J.Get(w_663, N.level, ref S[858])))))) { return true;
}
} } }
return false;
}
public static Val P_145(Val id_668, double lx_669, double lz_670, double up_671) { Val i_672 = J.GetK(byId_129, id_668);
Val S_673 = (J.T(out Val t43, J.Get(i_672, N.S, ref S[859])) ? t43 : (Val)(1d));
return (Val)new Three.Vector3((J.Gn(i_672, N.cx, ref S[860]) + (lx_669 * J.N(S_673))), ((J.Gn(i_672, N.cy, ref S[861]) + localH_138(i_672, lx_669, lz_670)) + up_671), (J.Gn(i_672, N.cz, ref S[862]) + (lz_670 * J.N(S_673))));
}
public static Val PW_146(string id_674, double wx_675, double wz_676, double up_677) { Val S_678 = (J.T(out Val t44, J.Get(J.GetK(byId_129, id_674), N.S, ref S[863])) ? t44 : (Val)(1d));
return P_145((Val)(id_674), (wx_675 / J.N(S_678)), (wz_676 / J.N(S_678)), up_677);
}
public static Val PA_147(string id_679, double ax_680, double az_681, double dx_682, double dz_683, double up_684) { Val S_685 = (J.T(out Val t45, J.Get(J.GetK(byId_129, id_679), N.S, ref S[864])) ? t45 : (Val)(1d));
return P_145((Val)(id_679), (ax_680 + (dx_682 / J.N(S_685))), (az_681 + (dz_683 / J.N(S_685))), up_684);
}
public static Val islandScale_148(string id_686) { return (J.T(out Val t46, J.Get(J.GetK(byId_129, id_686), N.S, ref S[865])) ? t46 : (Val)(1d));
}
public static double distToEdge_149(double x_687, double z_688) { double best_689 = (-1000000000d);
{ Arr t47 = J.It(ISLANDS_127); for (int it47 = 0; it47 < t47.n; it47++) { Val isl_690 = t47.a[it47];
{ Val S_691 = (J.T(out Val t48, J.Get(isl_690, N.S, ref S[866])) ? t48 : (Val)(1d));
double lx_692 = ((x_687 - J.Gn(isl_690, N.cx, ref S[867])) / J.N(S_691));
double lz_693 = ((z_688 - J.Gn(isl_690, N.cz, ref S[868])) / J.N(S_691));
double d_694 = ((edgeR_137(isl_690, Lib.Atan2(lz_693, lx_692)) - Lib.Hypot(lx_692, lz_693)) * J.N(S_691));
if ((d_694 > best_689)) { _ = (best_689 = d_694);
}
} } }
return best_689;
}
public static double segDist_151(double x_695, double z_696, Val p_697, Val q_698) { double dx_699 = (J.Xn(q_698, ref S[869]) - J.Xn(p_697, ref S[870]));
double dz_700 = (J.Zn(q_698, ref S[871]) - J.Zn(p_697, ref S[872]));
double t_701 = Lib.Max(0d, Lib.Min(1d, ((((x_695 - J.Xn(p_697, ref S[873])) * dx_699) + ((z_696 - J.Zn(p_697, ref S[874])) * dz_700)) / ((dx_699 * dx_699) + (dz_700 * dz_700)))));
return Lib.Hypot(((x_695 - J.Xn(p_697, ref S[875])) - (dx_699 * t_701)), ((z_696 - J.Zn(p_697, ref S[876])) - (dz_700 * t_701)));
}
public static double rampAt_154(double x_702, double z_703, double yRef_704) { double best_705 = (-double.PositiveInfinity);
{ Arr t49 = J.It(ramps_153); for (int it49 = 0; it49 < t49.n; it49++) { Val r_706 = t49.a[it49];
{ double dx_707 = (J.Xn(J.Get(r_706, N.b, ref S[877]), ref S[878]) - J.Xn(J.Get(r_706, N.a, ref S[879]), ref S[880]));
double dz_708 = (J.Zn(J.Get(r_706, N.b, ref S[881]), ref S[882]) - J.Zn(J.Get(r_706, N.a, ref S[883]), ref S[884]));
double len2_709 = ((dx_707 * dx_707) + (dz_708 * dz_708));
double t_710 = ((((x_702 - J.Xn(J.Get(r_706, N.a, ref S[885]), ref S[886])) * dx_707) + ((z_703 - J.Zn(J.Get(r_706, N.a, ref S[887]), ref S[888])) * dz_708)) / len2_709);
if (((t_710 < (-0.02d)) || (t_710 > 1.02d))) { continue;
}
double px_711 = (J.Xn(J.Get(r_706, N.a, ref S[889]), ref S[890]) + (dx_707 * t_710));
double pz_712 = (J.Zn(J.Get(r_706, N.a, ref S[891]), ref S[892]) + (dz_708 * t_710));
if ((Lib.Hypot((x_702 - px_711), (z_703 - pz_712)) > J.N(J.Get(r_706, N.w, ref S[894])))) { continue;
}
double y_713 = (J.Yn(J.Get(r_706, N.a, ref S[895]), ref S[896]) + ((J.Yn(J.Get(r_706, N.b, ref S[897]), ref S[898]) - J.Yn(J.Get(r_706, N.a, ref S[899]), ref S[900])) * Lib.Min(1d, Lib.Max(0d, t_710))));
if (((y_713 <= (yRef_704 + 0.7d)) && (y_713 > best_705))) { _ = (best_705 = y_713);
}
} } }
return best_705;
}
public static Val C_155(double h_714) => (Val)new Three.Color(h_714);
public static double distToPaths_157(Val isl_715, double lx_716, double lz_717) { double best_718 = 1000000000d;
{ Arr t50 = J.It(J.Get(isl_715, N.paths, ref S[901])); for (int it50 = 0; it50 < t50.n; it50++) { Val p_719 = t50.a[it50];
{ { double i_720 = 0d;
for (; (i_720 < (J.Len(p_719) - 1d)); i_720++) { { Val ax_721 = J.At(J.At(p_719, i_720), 0d);
Val az_722 = J.At(J.At(p_719, i_720), 1d);
Val bx_723 = J.At(J.At(p_719, (i_720 + 1d)), 0d);
Val bz_724 = J.At(J.At(p_719, (i_720 + 1d)), 1d);
double dx_725 = (J.N(bx_723) - J.N(ax_721));
double dz_726 = (J.N(bz_724) - J.N(az_722));
double t_727 = Lib.Min(1d, Lib.Max(0d, ((((lx_716 - J.N(ax_721)) * dx_725) + ((lz_717 - J.N(az_722)) * dz_726)) / ((dx_725 * dx_725) + (dz_726 * dz_726)))));
double d_728 = Lib.Hypot(((lx_716 - J.N(ax_721)) - (dx_725 * t_727)), ((lz_717 - J.N(az_722)) - (dz_726 * t_727)));
if ((d_728 < best_718)) { _ = (best_718 = d_728);
}
} } }
} } }
return best_718;
}
public static Val surface_159(Val isl_729, double lx_730, double lz_731) { double n_732 = fbm_25(((lx_730 * 0.11d) + (J.N(J.Get(isl_729, N.seed, ref S[902])) * 9d)), (lz_731 * 0.11d));
double n2_733 = fbm_25((lx_730 * 0.5d), J.N(J.Add((Val)((lz_731 * 0.5d)), J.Get(isl_729, N.seed, ref S[903]))));
_ = J.M(J.M(J.M(tmpC_158, N.copy, ref S[904], J.Get(PAL_156, N.grassA, ref S[905])), N.lerp, ref S[906], J.Get(PAL_156, N.grassB, ref S[907]), sstep_27(0.35d, 0.7d, n_732)), N.lerp, ref S[908], J.Get(PAL_156, N.grassC, ref S[909]), (sstep_27(0.55d, 0.8d, n2_733) * 0.5d));
Val grow_734 = J.Get(isl_729, N.grass, ref S[910]);
double e_735 = 0.6d;
double sx_736 = (J.N(J.M(isl_729, N.h, ref S[911], (lx_730 + e_735), lz_731)) - J.N(J.M(isl_729, N.h, ref S[912], (lx_730 - e_735), lz_731)));
double sz_737 = (J.N(J.M(isl_729, N.h, ref S[913], lx_730, (lz_731 + e_735))) - J.N(J.M(isl_729, N.h, ref S[914], lx_730, (lz_731 - e_735))));
double slope_738 = (Lib.Hypot(sx_736, sz_737) / (2d * e_735));
double rocky_739 = sstep_27(0.62d, 0.9d, (slope_738 + ((n2_733 - 0.5d) * 0.3d)));
_ = J.M(tmpC_158, N.lerp, ref S[915], J.Get(PAL_156, N.rock, ref S[916]), rocky_739);
_ = (grow_734 = (J.N(grow_734) * (1d - rocky_739)));
double pd_740 = distToPaths_157(isl_729, lx_730, lz_731);
double pth_741 = (1d - sstep_27(1.1d, 2.3d, (pd_740 + ((n2_733 - 0.5d) * 1.2d))));
_ = J.M(tmpC_158, N.lerp, ref S[917], J.Get(PAL_156, N.path, ref S[918]), (pth_741 * 0.9d));
_ = (grow_734 = (J.N(grow_734) * (1d - sstep_27(0.2d, 0.6d, pth_741))));
if (J.Eq(J.Get(isl_729, N.id, ref S[919]), (Val)("main"))) { if ((!J.T(rocky_739) && (pth_741 < 0.5d))) { _ = J.M(tmpC_158, N.lerp, ref S[920], J.Get(PAL_156, N.autumnGrass, ref S[921]), (0.25d + (0.55d * sstep_27(0.4d, 0.68d, n_732))));
}
double d_742 = Lib.Hypot((lx_730 - J.Gn(POND_84, N.lx, ref S[922])), (lz_731 - J.Gn(POND_84, N.lz, ref S[923])));
double s_743 = (1d - sstep_27((J.Gn(POND_84, N.r, ref S[924]) - 1.5d), (J.Gn(POND_84, N.r, ref S[925]) + 2.2d), d_742));
_ = J.M(tmpC_158, N.lerp, ref S[926], J.Get(PAL_156, N.sand, ref S[927]), s_743);
_ = (grow_734 = (J.N(grow_734) * (1d - sstep_27(0.1d, 0.5d, s_743))));
double dais_744 = (1d - sstep_27(6.5d, 8d, Lib.Hypot(lx_730, lz_731)));
_ = J.M(tmpC_158, N.lerp, ref S[928], J.Get(PAL_156, N.rock, ref S[929]), (dais_744 * 0.85d));
_ = (grow_734 = (J.N(grow_734) * (1d - dais_744)));
}
if (J.Eq(J.Get(isl_729, N.id, ref S[930]), (Val)("wick"))) { if ((!J.T(rocky_739) && (pth_741 < 0.5d))) { _ = J.M(tmpC_158, N.lerp, ref S[931], J.Get(PAL_156, N.autumnGrass, ref S[932]), (0.38d + (0.4d * sstep_27(0.4d, 0.68d, n_732))));
}
double w_745 = ((wickField_117(lx_730, lz_731) * (1d - rocky_739)) * (1d - pth_741));
_ = J.M(tmpC_158, N.lerp, ref S[933], J.Get(PAL_156, N.wheat, ref S[934]), (w_745 * 0.95d));
}
if (J.Eq(J.Get(isl_729, N.id, ref S[935]), (Val)("down"))) { double t_746 = sstep_27(5d, 24d, localH_138(isl_729, lx_730, lz_731));
_ = J.M(tmpC_158, N.lerp, ref S[936], J.Get(PAL_156, N.mumClover, ref S[937]), (0.3d + (0.4d * t_746)));
if ((Lib.Hypot((lx_730 - J.Xn(J.Get(DOWN_121, N.torn, ref S[944]), ref S[945])), (lz_731 - J.Zn(J.Get(DOWN_121, N.torn, ref S[946]), ref S[947]))) < (J.Gn(J.Get(DOWN_121, N.torn, ref S[948]), N.r, ref S[949]) * (0.8d + (n2_733 * 0.3d))))) { _ = J.M(tmpC_158, N.lerp, ref S[950], J.Get(PAL_156, N.mumDark, ref S[951]), 0.55d);
_ = (grow_734 = (J.N(grow_734) * 0.25d));
}
}
if (J.Eq(J.Get(isl_729, N.id, ref S[952]), (Val)("holl"))) { _ = J.M(tmpC_158, N.lerp, ref S[953], J.Get(PAL_156, N.mumDark, ref S[954]), (0.16d + (0.22d * (1d - sstep_27(3d, 6d, localH_138(isl_729, lx_730, lz_731))))));
}
if (J.Eq(J.Get(isl_729, N.id, ref S[955]), (Val)("reed"))) { double wet_747 = (1d - sstep_27(0.5d, 1.7d, (localH_138(isl_729, lx_730, lz_731) + (n2_733 - 0.5d))));
_ = J.M(tmpC_158, N.lerp, ref S[956], J.Get(PAL_156, N.sand, ref S[957]), (wet_747 * (1d - (rocky_739 * 0.6d))));
_ = (grow_734 = (J.N(grow_734) * (1d - sstep_27(0.05d, 0.4d, wet_747))));
_ = J.M(tmpC_158, N.lerp, ref S[958], J.Get(PAL_156, N.reed, ref S[959]), (0.2d * (1d - wet_747)));
}
if (J.Eq(J.Get(isl_729, N.id, ref S[960]), (Val)("mist"))) { _ = J.M(tmpC_158, N.lerp, ref S[961], J.Get(PAL_156, N.reed, ref S[962]), 0.3d);
Val h_748 = J.M(isl_729, N.h, ref S[963], lx_730, lz_731);
double bed_749 = (1d - sstep_27((-1.7d), (-0.3d), J.N(h_748)));
_ = J.M(tmpC_158, N.lerp, ref S[964], J.Get(PAL_156, N.mud, ref S[965]), bed_749);
_ = (grow_734 = (J.N(grow_734) * (1d - sstep_27(0.05d, 0.4d, bed_749))));
double top_750 = (1d - sstep_27(2.4d, 3.6d, Lib.Hypot(lx_730, lz_731)));
_ = J.M(tmpC_158, N.lerp, ref S[966], J.Get(PAL_156, N.rock, ref S[967]), (top_750 * 0.85d));
_ = (grow_734 = (J.N(grow_734) * (1d - top_750)));
}
if (J.Eq(J.Get(isl_729, N.id, ref S[968]), (Val)("arena"))) { double ring_751 = (1d - sstep_27(0.6d, 1.4d, Math.Abs((Lib.Hypot(lx_730, lz_731) - 10.5d))));
_ = J.M(tmpC_158, N.lerp, ref S[969], J.Get(PAL_156, N.rock, ref S[970]), (0.55d + (ring_751 * 0.4d)));
_ = (grow_734 = (J.N(grow_734) * (0.35d * (1d - ring_751))));
}
if (!J.T(J.Get(isl_729, N.grass, ref S[971]))) { _ = J.M(J.M(tmpC_158, N.copy, ref S[972], J.Get(PAL_156, N.rock, ref S[973])), N.lerp, ref S[974], J.Get(PAL_156, N.grassC, ref S[975]), 0.35d);
}
if (J.Eq(J.Get(isl_729, N.pal, ref S[976]), (Val)("cinder"))) { _ = J.M(J.M(J.M(J.M(tmpC_158, N.copy, ref S[977], J.Get(PAL_156, N.basalt, ref S[978])), N.lerp, ref S[979], J.Get(PAL_156, N.glass, ref S[980]), (sstep_27(0.5d, 0.75d, n_732) * 0.8d)), N.lerp, ref S[981], J.Get(PAL_156, N.basaltDark, ref S[982]), (rocky_739 * 0.8d)), N.lerp, ref S[983], J.Get(PAL_156, N.ash, ref S[984]), (pth_741 * 0.85d));
double rise_752 = (1d - sstep_27(5d, 7.5d, Lib.Hypot(lx_730, lz_731)));
_ = J.M(tmpC_158, N.lerp, ref S[985], J.Get(PAL_156, N.glass, ref S[986]), (rise_752 * 0.6d));
_ = (grow_734 = (Val)(0d));
}
if (J.Eq(J.Get(isl_729, N.pal, ref S[987]), (Val)("clock"))) { _ = J.M(J.M(J.M(J.M(J.M(tmpC_158, N.copy, ref S[988], J.Get(PAL_156, N.moss, ref S[989])), N.lerp, ref S[990], J.Get(PAL_156, N.mossDark, ref S[991]), (sstep_27(0.4d, 0.75d, n_732) * 0.8d)), N.lerp, ref S[992], J.Get(PAL_156, N.bark, ref S[993]), (rocky_739 * 0.9d)), N.lerp, ref S[994], J.Get(PAL_156, N.bark, ref S[995]), (pth_741 * 0.6d)), N.lerp, ref S[996], J.Get(PAL_156, N.brass, ref S[997]), ((pth_741 * sstep_27(0.6d, 0.8d, n2_733)) * 0.5d));
_ = (grow_734 = (Val)(((J.N(J.Get(isl_729, N.grass, ref S[998])) * (1d - rocky_739)) * (1d - sstep_27(0.2d, 0.6d, pth_741)))));
}
if (J.Eq(J.Get(isl_729, N.pal, ref S[999]), (Val)("tide"))) { Val hy_753 = J.M(isl_729, N.h, ref S[1000], lx_730, lz_731);
_ = J.M(J.M(J.M(J.M(J.M(tmpC_158, N.copy, ref S[1001], J.Get(PAL_156, N.sand, ref S[1002])), N.lerp, ref S[1003], J.Get(PAL_156, N.wetSand, ref S[1004]), (1d - sstep_27((J.N(J.Get(TSEA_70, N.high, ref S[1005])) - 0.2d), J.N(J.Add(J.Get(TSEA_70, N.high, ref S[1006]), (Val)(0.6d))), J.N(hy_753)))), N.lerp, ref S[1007], J.Get(PAL_156, N.seabed, ref S[1008]), (1d - sstep_27((J.N(J.Get(TSEA_70, N.low, ref S[1009])) - 0.6d), J.N(J.Add(J.Get(TSEA_70, N.low, ref S[1010]), (Val)(0.4d))), J.N(hy_753)))), N.lerp, ref S[1011], J.Get(PAL_156, N.weed, ref S[1012]), (((1d - sstep_27((J.N(J.Get(TSEA_70, N.low, ref S[1013])) - 0.6d), J.N(J.Get(TSEA_70, N.low, ref S[1014])), J.N(hy_753))) * sstep_27(0.55d, 0.75d, n_732)) * 0.7d)), N.lerp, ref S[1015], J.Get(PAL_156, N.shoreRock, ref S[1016]), Lib.Max(Lib.Max((rocky_739 * 0.9d), (sstep_27(2.6d, 3.4d, J.N(hy_753)) * sstep_27(30d, 33d, Lib.Hypot(lx_730, lz_731)))), sstep_27(3.2d, 4d, J.N(hy_753))));
_ = (grow_734 = (Val)(0d));
}
if (J.Eq(J.Get(isl_729, N.pal, ref S[1017]), (Val)("prism"))) { _ = J.M(J.M(J.M(J.M(tmpC_158, N.copy, ref S[1018], J.Get(PAL_156, N.amethyst, ref S[1019])), N.lerp, ref S[1020], J.Get(PAL_156, N.prismTeal, ref S[1021]), ((1d - sstep_27(0.3d, 0.55d, n_732)) * 0.5d)), N.lerp, ref S[1022], J.Get(PAL_156, N.amethystD, ref S[1023]), (rocky_739 * 0.9d)), N.lerp, ref S[1024], J.Get(PAL_156, N.amethyst, ref S[1025]), (pth_741 * 0.7d));
_ = (grow_734 = (Val)(0d));
}
if (J.Eq(J.Get(isl_729, N.pal, ref S[1026]), (Val)("roll"))) { _ = J.M(J.M(J.M(J.M(tmpC_158, N.copy, ref S[1027], J.Get(PAL_156, N.rollGrass, ref S[1028])), N.lerp, ref S[1029], J.Get(PAL_156, N.rollHeath, ref S[1030]), ((1d - sstep_27(0.3d, 0.55d, n_732)) * 0.5d)), N.lerp, ref S[1031], J.Get(PAL_156, N.rollRock, ref S[1032]), (rocky_739 * 0.9d)), N.lerp, ref S[1033], J.Get(PAL_156, N.rollRock, ref S[1034]), (pth_741 * 0.5d));
} else if (J.Eq(J.Get(isl_729, N.pal, ref S[1035]), (Val)("gliss"))) { _ = J.M(J.M(J.M(J.M(tmpC_158, N.copy, ref S[1036], J.Get(PAL_156, N.glissSnow, ref S[1037])), N.lerp, ref S[1038], J.Get(PAL_156, N.glissShade, ref S[1039]), (sstep_27(0.45d, 0.75d, n_732) * 0.6d)), N.lerp, ref S[1040], J.Get(PAL_156, N.glissRock, ref S[1041]), (rocky_739 * 0.9d)), N.lerp, ref S[1042], J.Get(PAL_156, N.glissShade, ref S[1043]), (pth_741 * 0.6d));
if (J.Eq(J.Get(isl_729, N.h, ref S[1044]), glissH_108_v)) { _ = J.M(tmpC_158, N.lerp, ref S[1045], J.Get(PAL_156, N.glissIce, ref S[1046]), (1d - sstep_27((-0.5d), 1.2d, glissMere_106((lx_730 * SC_28), (lz_731 * SC_28)))));
}
_ = (grow_734 = (Val)(0d));
} else if (J.Eq(J.Get(isl_729, N.pal, ref S[1047]), (Val)("mum"))) { _ = J.M(J.M(J.M(J.M(J.M(tmpC_158, N.copy, ref S[1048], J.Get(PAL_156, N.mumGrass, ref S[1049])), N.lerp, ref S[1050], J.Get(PAL_156, N.mumClover, ref S[1051]), ((1d - sstep_27(0.3d, 0.55d, n_732)) * 0.4d)), N.lerp, ref S[1052], J.Get(PAL_156, N.mumFlag, ref S[1053]), (rocky_739 * 0.95d)), N.lerp, ref S[1054], J.Get(PAL_156, N.mumFlag, ref S[1055]), (pth_741 * 0.6d)), N.lerp, ref S[1056], J.Get(PAL_156, N.mumClover, ref S[1057]), (J.T((J.NN(out Val t51, J.Get(isl_729, N.wet, ref S[1058])) ? J.CS(t51, isl_729, lx_730, lz_731) : default(Val))) ? 0.55d : 0d));
} else if (J.Eq(J.Get(isl_729, N.pal, ref S[1059]), (Val)("span"))) { _ = J.M(J.M(J.M(J.M(tmpC_158, N.copy, ref S[1060], J.Get(PAL_156, N.spanTurf, ref S[1061])), N.lerp, ref S[1062], J.Get(PAL_156, N.spanHeather, ref S[1063]), ((1d - sstep_27(0.3d, 0.55d, n_732)) * 0.45d)), N.lerp, ref S[1064], J.Get(PAL_156, N.spanStone, ref S[1065]), (rocky_739 * 0.95d)), N.lerp, ref S[1066], J.Get(PAL_156, N.spanStone, ref S[1067]), (pth_741 * 0.6d));
} else if (J.Eq(J.Get(isl_729, N.pal, ref S[1068]), (Val)("sway"))) { _ = J.M(J.M(J.M(J.M(tmpC_158, N.copy, ref S[1069], J.Get(PAL_156, N.swayMoss, ref S[1070])), N.lerp, ref S[1071], J.Get(PAL_156, N.swayLeaf, ref S[1072]), ((1d - sstep_27(0.3d, 0.55d, n_732)) * 0.4d)), N.lerp, ref S[1073], J.Get(PAL_156, N.swayLoam, ref S[1074]), (rocky_739 * 0.9d)), N.lerp, ref S[1075], J.Get(PAL_156, N.swayLoam, ref S[1076]), (pth_741 * 0.6d));
} else if (J.Eq(J.Get(isl_729, N.pal, ref S[1077]), (Val)("slip"))) { _ = J.M(J.M(J.M(J.M(tmpC_158, N.copy, ref S[1078], J.Get(PAL_156, N.slipGrass, ref S[1079])), N.lerp, ref S[1080], J.Get(PAL_156, N.slipOchre, ref S[1081]), ((1d - sstep_27(0.3d, 0.55d, n_732)) * 0.45d)), N.lerp, ref S[1082], J.Get(PAL_156, N.slipClay, ref S[1083]), (rocky_739 * 0.9d)), N.lerp, ref S[1084], J.Get(PAL_156, N.slipClay, ref S[1085]), (pth_741 * 0.6d));
} else if (J.Eq(J.Get(isl_729, N.pal, ref S[1086]), (Val)("lode"))) { _ = J.M(J.M(J.M(J.M(tmpC_158, N.copy, ref S[1087], J.Get(PAL_156, N.lodeHeath, ref S[1088])), N.lerp, ref S[1089], J.Get(PAL_156, N.lodeRust, ref S[1090]), ((1d - sstep_27(0.3d, 0.5d, n_732)) * 0.3d)), N.lerp, ref S[1091], J.Get(PAL_156, N.lodeSlate, ref S[1092]), (rocky_739 * 0.9d)), N.lerp, ref S[1093], J.Get(PAL_156, N.lodeSlate, ref S[1094]), (pth_741 * 0.5d));
} else if (J.Eq(J.Get(isl_729, N.pal, ref S[1095]), (Val)("trun"))) { _ = J.M(J.M(J.M(J.M(tmpC_158, N.copy, ref S[1096], J.Get(PAL_156, N.trunGrass, ref S[1097])), N.lerp, ref S[1098], J.Get(PAL_156, N.trunGravel, ref S[1099]), ((1d - sstep_27(0.3d, 0.55d, n_732)) * 0.5d)), N.lerp, ref S[1100], J.Get(PAL_156, N.trunRust, ref S[1101]), (rocky_739 * 0.85d)), N.lerp, ref S[1102], J.Get(PAL_156, N.trunGravel, ref S[1103]), (pth_741 * 0.6d));
} else if (J.Eq(J.Get(isl_729, N.pal, ref S[1104]), (Val)("wool"))) { _ = J.M(J.M(J.M(J.M(tmpC_158, N.copy, ref S[1105], J.Get(PAL_156, N.woolGrass, ref S[1106])), N.lerp, ref S[1107], J.Get(PAL_156, N.woolHeath, ref S[1108]), ((1d - sstep_27(0.28d, 0.5d, n_732)) * 0.55d)), N.lerp, ref S[1109], J.Get(PAL_156, N.woolStone, ref S[1110]), (rocky_739 * 0.9d)), N.lerp, ref S[1111], J.Get(PAL_156, N.woolStone, ref S[1112]), (pth_741 * 0.5d));
} else if (J.Eq(J.Get(isl_729, N.pal, ref S[1113]), (Val)("weir"))) { _ = J.M(J.M(J.M(J.M(tmpC_158, N.copy, ref S[1114], J.Get(PAL_156, N.weirGrass, ref S[1115])), N.lerp, ref S[1116], J.Get(PAL_156, N.weirMoss, ref S[1117]), ((1d - sstep_27(0.3d, 0.55d, n_732)) * 0.5d)), N.lerp, ref S[1118], J.Get(PAL_156, N.weirStone, ref S[1119]), (rocky_739 * 0.9d)), N.lerp, ref S[1120], J.Get(PAL_156, N.weirStone, ref S[1121]), (pth_741 * 0.5d));
} else if (J.Eq(J.Get(isl_729, N.pal, ref S[1122]), (Val)("tind"))) { _ = J.M(J.M(J.M(J.M(tmpC_158, N.copy, ref S[1123], J.Get(PAL_156, N.tindGrass, ref S[1124])), N.lerp, ref S[1125], J.Get(PAL_156, N.tindRust, ref S[1126]), ((1d - sstep_27(0.3d, 0.55d, n_732)) * 0.5d)), N.lerp, ref S[1127], J.Get(PAL_156, N.tindRock, ref S[1128]), (rocky_739 * 0.85d)), N.lerp, ref S[1129], J.Get(PAL_156, N.tindRock, ref S[1130]), (pth_741 * 0.5d));
} else if (J.Eq(J.Get(isl_729, N.pal, ref S[1131]), (Val)("year"))) { _ = J.M(J.M(J.M(J.M(tmpC_158, N.copy, ref S[1132], J.Get(PAL_156, N.yearGrass, ref S[1133])), N.lerp, ref S[1134], J.Get(PAL_156, N.yearMoss, ref S[1135]), ((1d - sstep_27(0.3d, 0.55d, n_732)) * 0.4d)), N.lerp, ref S[1136], J.Get(PAL_156, N.yearStone, ref S[1137]), (rocky_739 * 0.85d)), N.lerp, ref S[1138], J.Get(PAL_156, N.yearStone, ref S[1139]), (pth_741 * 0.5d));
} else if (J.Eq(J.Get(isl_729, N.pal, ref S[1140]), (Val)("ring"))) { _ = J.M(J.M(J.M(J.M(tmpC_158, N.copy, ref S[1141], J.Get(PAL_156, N.ringGrass, ref S[1142])), N.lerp, ref S[1143], J.Get(PAL_156, N.ringMoss, ref S[1144]), ((1d - sstep_27(0.3d, 0.55d, n_732)) * 0.45d)), N.lerp, ref S[1145], J.Get(PAL_156, N.ringStone, ref S[1146]), (rocky_739 * 0.85d)), N.lerp, ref S[1147], J.Get(PAL_156, N.ringStone, ref S[1148]), (pth_741 * 0.5d));
} else if (J.Eq(J.Get(isl_729, N.pal, ref S[1149]), (Val)("tee"))) { _ = J.M(J.M(J.M(J.M(tmpC_158, N.copy, ref S[1150], J.Get(PAL_156, N.teeGrass, ref S[1151])), N.lerp, ref S[1152], J.Get(PAL_156, N.teeGold, ref S[1153]), ((1d - sstep_27(0.3d, 0.55d, n_732)) * 0.55d)), N.lerp, ref S[1154], J.Get(PAL_156, N.teeClay, ref S[1155]), (rocky_739 * 0.85d)), N.lerp, ref S[1156], J.Get(PAL_156, N.teeClay, ref S[1157]), (pth_741 * 0.5d));
} else if (J.Eq(J.Get(isl_729, N.pal, ref S[1158]), (Val)("bub"))) { _ = J.M(J.M(J.M(J.M(tmpC_158, N.copy, ref S[1159], J.Get(PAL_156, N.bubSand, ref S[1160])), N.lerp, ref S[1161], J.Get(PAL_156, N.bubCoral, ref S[1162]), ((1d - sstep_27(0.3d, 0.5d, n_732)) * 0.35d)), N.lerp, ref S[1163], J.Get(PAL_156, N.bubTeal, ref S[1164]), (rocky_739 * 0.8d)), N.lerp, ref S[1165], J.Get(PAL_156, N.bubTeal, ref S[1166]), (pth_741 * 0.3d));
_ = (grow_734 = (Val)(0d));
} else if (J.Eq(J.Get(isl_729, N.pal, ref S[1167]), (Val)("cap"))) { _ = J.M(J.M(J.M(J.M(tmpC_158, N.copy, ref S[1168], J.Get(PAL_156, N.capMoss, ref S[1169])), N.lerp, ref S[1170], J.Get(PAL_156, N.capLilac, ref S[1171]), ((1d - sstep_27(0.3d, 0.5d, n_732)) * 0.45d)), N.lerp, ref S[1172], J.Get(PAL_156, N.capDark, ref S[1173]), (rocky_739 * 0.9d)), N.lerp, ref S[1174], J.Get(PAL_156, N.capDark, ref S[1175]), (pth_741 * 0.4d));
_ = (grow_734 = (Val)(((J.N(J.Get(isl_729, N.grass, ref S[1176])) * (1d - rocky_739)) * (1d - sstep_27(0.2d, 0.6d, pth_741)))));
}















if (J.Eq(J.Get(isl_729, N.pal, ref S[1177]), (Val)("echo"))) { _ = J.M(J.M(J.M(J.M(tmpC_158, N.copy, ref S[1178], J.Get(PAL_156, N.sage, ref S[1179])), N.lerp, ref S[1180], J.Get(PAL_156, N.mistStone, ref S[1181]), (sstep_27(0.5d, 0.8d, n_732) * 0.5d)), N.lerp, ref S[1182], J.Get(PAL_156, N.sageD, ref S[1183]), (rocky_739 * 0.9d)), N.lerp, ref S[1184], J.Get(PAL_156, N.mistStone, ref S[1185]), (pth_741 * 0.7d));
_ = (grow_734 = (Val)(((J.N(J.Get(isl_729, N.grass, ref S[1186])) * (1d - rocky_739)) * (1d - sstep_27(0.2d, 0.6d, pth_741)))));
}
if (J.Eq(J.Get(isl_729, N.pal, ref S[1187]), (Val)("storm"))) { _ = J.M(J.M(J.M(J.M(tmpC_158, N.copy, ref S[1188], J.Get(PAL_156, N.stormMoss, ref S[1189])), N.lerp, ref S[1190], J.Get(PAL_156, N.slate, ref S[1191]), (sstep_27(0.45d, 0.75d, n_732) * 0.6d)), N.lerp, ref S[1192], J.Get(PAL_156, N.slateDark, ref S[1193]), (rocky_739 * 0.9d)), N.lerp, ref S[1194], J.Get(PAL_156, N.slate, ref S[1195]), (pth_741 * 0.7d));
_ = (grow_734 = (Val)(((J.N(J.Get(isl_729, N.grass, ref S[1196])) * (1d - rocky_739)) * (1d - sstep_27(0.2d, 0.6d, pth_741)))));
}
if (J.Eq(J.Get(isl_729, N.pal, ref S[1197]), (Val)("dune"))) { _ = J.M(J.M(J.M(tmpC_158, N.copy, ref S[1198], J.Get(PAL_156, N.sand, ref S[1199])), N.lerp, ref S[1200], J.Get(PAL_156, N.sandDark, ref S[1201]), (sstep_27(0.4d, 0.75d, n_732) * 0.5d)), N.lerp, ref S[1202], J.Get(PAL_156, N.sandDark, ref S[1203]), (rocky_739 * 0.6d));
_ = (grow_734 = (Val)(0d));
}
if (J.Eq(J.Get(isl_729, N.pal, ref S[1204]), (Val)("moon"))) { _ = J.M(J.M(J.M(J.M(tmpC_158, N.copy, ref S[1205], J.Get(PAL_156, N.moonDust, ref S[1206])), N.lerp, ref S[1207], J.Get(PAL_156, N.moonDark, ref S[1208]), (sstep_27(0.45d, 0.7d, n_732) * 0.6d)), N.lerp, ref S[1209], J.Get(PAL_156, N.moonDark, ref S[1210]), (rocky_739 * 0.5d)), N.lerp, ref S[1211], J.Get(PAL_156, N.moonPale, ref S[1212]), (pth_741 * 0.6d));
_ = (grow_734 = (Val)(0d));
}
if (J.Eq(J.Get(isl_729, N.pal, ref S[1213]), (Val)("bloom"))) { _ = J.M(J.M(J.M(J.M(tmpC_158, N.copy, ref S[1214], J.Get(PAL_156, N.jungle, ref S[1215])), N.lerp, ref S[1216], J.Get(PAL_156, N.jungleB, ref S[1217]), (sstep_27(0.4d, 0.75d, n_732) * 0.8d)), N.lerp, ref S[1218], J.Get(PAL_156, N.rockWarm, ref S[1219]), (rocky_739 * 0.8d)), N.lerp, ref S[1220], J.Get(PAL_156, N.earth, ref S[1221]), (pth_741 * 0.85d));
}
if (J.Eq(J.Get(isl_729, N.pal, ref S[1222]), (Val)("sun"))) { _ = J.M(J.M(J.M(J.M(tmpC_158, N.copy, ref S[1223], J.Get(PAL_156, N.sunStone, ref S[1224])), N.lerp, ref S[1225], J.Get(PAL_156, N.sunVein, ref S[1226]), (sstep_27(0.55d, 0.8d, n_732) * 0.7d)), N.lerp, ref S[1227], J.Get(PAL_156, N.rockWarm, ref S[1228]), (rocky_739 * 0.7d)), N.lerp, ref S[1229], J.Get(PAL_156, N.sunPath, ref S[1230]), (pth_741 * 0.8d));
_ = J.M(tmpC_158, N.lerp, ref S[1231], J.Get(PAL_156, N.sunPath, ref S[1232]), ((1d - sstep_27(10d, 13d, Lib.Hypot(lx_730, lz_731))) * 0.5d));
{ Arr t52 = J.It(SCOURTS_66); for (int it52 = 0; it52 < t52.n; it52++) { Val c_754 = t52.a[it52];
{ _ = J.M(tmpC_158, N.lerp, ref S[1233], J.Get(PAL_156, N.sunPath, ref S[1234]), ((1d - sstep_27(9.5d, 10.5d, Lib.Hypot((lx_730 - J.Xn(c_754, ref S[1235])), (lz_731 - J.Zn(c_754, ref S[1236]))))) * 0.35d));
} } }
_ = (grow_734 = (Val)(0d));
}
if (J.Eq(J.Get(isl_729, N.pal, ref S[1237]), (Val)("rime"))) { _ = J.M(J.M(J.M(J.M(tmpC_158, N.copy, ref S[1238], J.Get(PAL_156, N.snow, ref S[1239])), N.lerp, ref S[1240], J.Get(PAL_156, N.snowShade, ref S[1241]), (sstep_27(0.45d, 0.75d, n_732) * 0.7d)), N.lerp, ref S[1242], J.Get(PAL_156, N.iceRock, ref S[1243]), (rocky_739 * 0.9d)), N.lerp, ref S[1244], J.Get(PAL_156, N.frostPath, ref S[1245]), (pth_741 * 0.7d));
double dl_755 = Lib.Hypot((lx_730 - J.Xn(RLAKE_73, ref S[1246])), (lz_731 - J.Zn(RLAKE_73, ref S[1247])));
_ = J.M(tmpC_158, N.lerp, ref S[1248], J.Get(PAL_156, N.lakeIce, ref S[1249]), ((1d - sstep_27((J.Gn(RLAKE_73, N.r, ref S[1250]) - 1d), (J.Gn(RLAKE_73, N.r, ref S[1251]) + 1.5d), dl_755)) * (1d - ((1d - sstep_27((J.N(J.Get(RLAKE_73, N.isle, ref S[1252])) - 0.5d), J.N(J.Add(J.Get(RLAKE_73, N.isle, ref S[1253]), (Val)(1d))), dl_755)) * 0.8d))));
_ = (grow_734 = (Val)(0d));
}
return J.O(L65, tmpC_158, grow_734);
}
public static Val buildIsland_163(Val isl_756, Val p155_1) { Val grp_757 = J.Def(p155_1) ? p155_1 : (Val)new Three.Group();
Val S_758 = (J.T(out Val t53, J.Get(isl_756, N.S, ref S[1254])) ? t53 : (Val)(1d));
double fine_759 = (J.T(J.Get(isl_756, N.far, ref S[1255])) ? 0.45d : (J.T(out double t54, J.Gn(isl_756, N.fine, ref S[1256])) ? t54 : 1d));
double NR_760 = Lib.Max(6d, Lib.Round((((J.N(J.Get(isl_756, N.R, ref S[1257])) * J.N(S_758)) * 0.95d) * fine_759)));
double NS_761 = Lib.Max(20d, Lib.Round((((J.N(J.Get(isl_756, N.R, ref S[1258])) * J.N(S_758)) * 2.6d) * fine_759)));
Val grow_762 = J.A();
Val had_763 = Lib.Quick_ground(J.Get(isl_756, N.id, ref S[1259]), NR_760, NS_761);
Val pos_764 = (J.T(had_763) ? J.Get(had_763, N.pos, ref S[1260]) : J.A());
Val col_765 = (J.T(had_763) ? J.Get(had_763, N.col, ref S[1261]) : J.A());
if (!J.T(had_763)) { _ = J.M(pos_764, N.push, ref S[1262], 0d, localH_138(isl_756, 0d, 0d), 0d);
Val s0_776 = surface_159(isl_756, 0d, 0d);
_ = J.M(grow_762, N.push, ref S[1263], J.Get(s0_776, N.grow, ref S[1264]));
_ = J.M(col_765, N.push, ref S[1265], J.Get(J.Get(s0_776, N.color, ref S[1266]), N.r, ref S[1267]), J.Get(J.Get(s0_776, N.color, ref S[1268]), N.g, ref S[1269]), J.Get(J.Get(s0_776, N.color, ref S[1270]), N.b, ref S[1271]));
}
if (!J.T(had_763)) { { double i_777 = 1d;
for (; (i_777 <= NR_760); i_777++) { { { double j_778 = 0d;
for (; (j_778 < NS_761); j_778++) { { double a_779 = (((j_778 / NS_761) * Math.PI) * 2d);
double r_780 = ((i_777 / NR_760) * edgeR_137(isl_756, a_779));
double lx_781 = (Lib.Cos(a_779) * r_780);
double lz_782 = (Lib.Sin(a_779) * r_780);
_ = J.M(pos_764, N.push, ref S[1272], (lx_781 * J.N(S_758)), localH_138(isl_756, lx_781, lz_782), (lz_782 * J.N(S_758)));
Val s_783 = surface_159(isl_756, lx_781, lz_782);
_ = J.M(grow_762, N.push, ref S[1273], J.Get(s_783, N.grow, ref S[1274]));
_ = J.M(col_765, N.push, ref S[1275], J.Get(J.Get(s_783, N.color, ref S[1276]), N.r, ref S[1277]), J.Get(J.Get(s_783, N.color, ref S[1278]), N.g, ref S[1279]), J.Get(J.Get(s_783, N.color, ref S[1280]), N.b, ref S[1281]));
} } }
} } }
}
_ = J.Set(isl_756, N.field, ref S[1284], (J.T(had_763) ? J.O(L66, NR_760, NS_761, Lib.Quick_heights(pos_764), J.Get(had_763, N.col, ref S[1282]), J.Get(had_763, N.grow, ref S[1283])) : J.O(L66, NR_760, NS_761, Lib.Quick_heights(pos_764), Lib.Float32Array_from(col_765), Lib.Float32Array_from(grow_762))));
Val idx_766 = Lib.Quick_rings(NR_760, NS_761);
Val top_767 = (Val)new Three.BufferGeometry();
_ = J.M(top_767, N.setAttribute, ref S[1285], "position", (Val)new Three.Float32BufferAttribute(pos_764, 3d));
_ = J.M(top_767, N.setAttribute, ref S[1286], "color", (Val)new Three.Float32BufferAttribute(col_765, 3d));
_ = J.M(top_767, N.setIndex, ref S[1287], idx_766);
_ = J.M(top_767, N.computeVertexNormals, ref S[1288]);
Val topMesh_768 = (Val)new Three.Mesh(top_767, M_shaders.patchGround_22((J.Eq(J.Get(isl_756, N.pal, ref S[1289]), (Val)("year")) ? M_shaders.patchSeason_7((Val)new Three.MeshLambertMaterial(J.O(L67, true))) : (Val)new Three.MeshLambertMaterial(J.O(L67, true))), J.GetK(GROUND_OF_161, J.Get(isl_756, N.pal, ref S[1290]))));
_ = J.Set(topMesh_768, N.receiveShadow, ref S[1291], true);
double NU_769 = Lib.Max(5d, Lib.Round((J.N(J.Get(isl_756, N.depth, ref S[1292])) / 3d)));
Val up_770 = (J.T(had_763) ? J.Get(had_763, N.up, ref S[1293]) : J.A());
Val uc_771 = (J.T(had_763) ? J.Get(had_763, N.uc, ref S[1294]) : J.A());
Val rnd_772 = rng_19((J.N(J.Get(isl_756, N.seed, ref S[1295])) * 77d));
if (!J.T(had_763)) { { double k_784 = 0d;
for (; (k_784 <= NU_769); k_784++) { { { double j_785 = 0d;
for (; (j_785 < NS_761); j_785++) { { double a_786 = (((j_785 / NS_761) * Math.PI) * 2d);
double t_787 = (k_784 / NU_769);
double R_788 = edgeR_137(isl_756, a_786);
double jit_789 = ((k_784 == 0d) ? 0d : ((fbm_25(J.N(J.Add((Val)(((Lib.Cos(a_786) * 3d) + (k_784 * 1.7d))), J.Get(isl_756, N.seed, ref S[1296]))), ((Lib.Sin(a_786) * 3d) + (k_784 * 0.9d))) - 0.5d) * 0.5d));
double rr_790 = ((R_788 * (1d - (Lib.Pow(t_787, 1.35d) * 0.97d))) * (1d + (jit_789 * (0.4d + t_787))));
double lx_791 = (Lib.Cos(a_786) * rr_790);
double lz_792 = (Lib.Sin(a_786) * rr_790);
double ex_793 = (Lib.Cos(a_786) * R_788);
double ez_794 = (Lib.Sin(a_786) * R_788);
double y_795 = ((localH_138(isl_756, ex_793, ez_794) - (((J.N(J.Get(isl_756, N.depth, ref S[1297])) * ((J.N(S_758) > 1d) ? 1.3d : 1d)) * Lib.Pow(t_787, 0.8d)) * (1d + (jit_789 * 0.5d)))) - ((k_784 == 0d) ? 0d : 0.2d));
_ = J.M(up_770, N.push, ref S[1298], (lx_791 * J.N(S_758)), y_795, (lz_792 * J.N(S_758)));
double band_796 = ((Lib.Sin(((y_795 * 0.9d) + (jit_789 * 4d))) * 0.5d) + 0.5d);
Val c_797 = ((k_784 == 0d) ? J.M(J.Get(surface_159(isl_756, (ex_793 * 0.99d), (ez_794 * 0.99d)), N.color, ref S[1299]), N.clone, ref S[1300]) : J.M(J.M(J.M(J.Get(PAL_156, N.rockWarm, ref S[1301]), N.clone, ref S[1302]), N.lerp, ref S[1303], J.Get(PAL_156, N.rock, ref S[1304]), band_796), N.lerp, ref S[1305], J.Get(PAL_156, N.rockDark, ref S[1306]), (sstep_27(0.15d, 1d, t_787) * 0.85d)));
if ((k_784 == 1d)) { _ = J.M(c_797, N.lerp, ref S[1307], J.Get(PAL_156, N.rockWarm, ref S[1308]), 0.5d);
}
if (J.Eq(J.Get(isl_756, N.pal, ref S[1309]), (Val)("cinder"))) { _ = J.M(J.M(c_797, N.lerp, ref S[1310], J.Get(PAL_156, N.basaltDark, ref S[1311]), 0.7d), N.lerp, ref S[1312], J.Get(PAL_156, N.glass, ref S[1313]), (band_796 * 0.25d));
}
if (J.Eq(J.Get(isl_756, N.pal, ref S[1314]), (Val)("clock"))) { _ = J.M(J.M(c_797, N.lerp, ref S[1315], J.Get(PAL_156, N.bark, ref S[1316]), 0.6d), N.lerp, ref S[1317], J.Get(PAL_156, N.mossDark, ref S[1318]), ((k_784 <= 1d) ? 0.5d : 0d));
}
if (J.Eq(J.Get(isl_756, N.pal, ref S[1319]), (Val)("rime"))) { _ = J.M(J.M(c_797, N.lerp, ref S[1320], J.Get(PAL_156, N.iceRock, ref S[1321]), 0.65d), N.lerp, ref S[1322], J.Get(PAL_156, N.snowShade, ref S[1323]), (band_796 * 0.2d));
if ((k_784 <= 1d)) { _ = J.M(c_797, N.lerp, ref S[1324], J.Get(PAL_156, N.snow, ref S[1325]), 0.6d);
}
}
if (J.Eq(J.Get(isl_756, N.pal, ref S[1326]), (Val)("dune"))) { _ = J.M(c_797, N.lerp, ref S[1327], J.Get(PAL_156, N.sandDark, ref S[1328]), 0.5d);
}
if (J.Eq(J.Get(isl_756, N.pal, ref S[1329]), (Val)("moon"))) { _ = J.M(c_797, N.lerp, ref S[1330], J.Get(PAL_156, N.moonDark, ref S[1331]), 0.6d);
}
if (J.Eq(J.Get(isl_756, N.pal, ref S[1332]), (Val)("storm"))) { _ = J.M(c_797, N.lerp, ref S[1333], J.Get(PAL_156, N.slateDark, ref S[1334]), 0.6d);
}
if (J.Eq(J.Get(isl_756, N.pal, ref S[1335]), (Val)("prism"))) { _ = J.M(c_797, N.lerp, ref S[1336], J.Get(PAL_156, N.amethystD, ref S[1337]), 0.6d);
}
if (J.Eq(J.Get(isl_756, N.pal, ref S[1338]), (Val)("cap"))) { _ = J.M(c_797, N.lerp, ref S[1339], J.Get(PAL_156, N.capDark, ref S[1340]), 0.6d);
}
if (J.Eq(J.Get(isl_756, N.pal, ref S[1341]), (Val)("bub"))) { _ = J.M(c_797, N.lerp, ref S[1342], J.Get(PAL_156, N.bubTeal, ref S[1343]), 0.6d);
}
if (J.Eq(J.Get(isl_756, N.pal, ref S[1344]), (Val)("roll"))) { _ = J.M(J.M(c_797, N.lerp, ref S[1345], J.Get(PAL_156, N.rollRock, ref S[1346]), 0.6d), N.lerp, ref S[1347], J.Get(PAL_156, N.rollDark, ref S[1348]), ((k_784 <= 1d) ? 0.3d : 0d));
}
if (J.Eq(J.Get(isl_756, N.pal, ref S[1349]), (Val)("gliss"))) { _ = J.M(J.M(c_797, N.lerp, ref S[1350], J.Get(PAL_156, N.glissRock, ref S[1351]), 0.6d), N.lerp, ref S[1352], J.Get(PAL_156, N.glissShade, ref S[1353]), ((k_784 <= 1d) ? 0.4d : 0d));
}
if (J.Eq(J.Get(isl_756, N.pal, ref S[1354]), (Val)("mum"))) { _ = J.M(J.M(c_797, N.lerp, ref S[1355], J.Get(PAL_156, N.mumFlag, ref S[1356]), 0.6d), N.lerp, ref S[1357], J.Get(PAL_156, N.mumDark, ref S[1358]), ((k_784 <= 1d) ? 0.3d : 0d));
}
if (J.Eq(J.Get(isl_756, N.pal, ref S[1359]), (Val)("span"))) { _ = J.M(J.M(c_797, N.lerp, ref S[1360], J.Get(PAL_156, N.spanStone, ref S[1361]), 0.6d), N.lerp, ref S[1362], J.Get(PAL_156, N.spanDark, ref S[1363]), ((k_784 <= 1d) ? 0.3d : 0d));
}
if (J.Eq(J.Get(isl_756, N.pal, ref S[1364]), (Val)("sway"))) { _ = J.M(J.M(c_797, N.lerp, ref S[1365], J.Get(PAL_156, N.swayLoam, ref S[1366]), 0.6d), N.lerp, ref S[1367], J.Get(PAL_156, N.swayDark, ref S[1368]), ((k_784 <= 1d) ? 0.3d : 0d));
}
if (J.Eq(J.Get(isl_756, N.pal, ref S[1369]), (Val)("slip"))) { _ = J.M(J.M(c_797, N.lerp, ref S[1370], J.Get(PAL_156, N.slipClay, ref S[1371]), 0.6d), N.lerp, ref S[1372], J.Get(PAL_156, N.slipDark, ref S[1373]), ((k_784 <= 1d) ? 0.3d : 0d));
}
if (J.Eq(J.Get(isl_756, N.pal, ref S[1374]), (Val)("lode"))) { _ = J.M(J.M(c_797, N.lerp, ref S[1375], J.Get(PAL_156, N.lodeSlate, ref S[1376]), 0.6d), N.lerp, ref S[1377], J.Get(PAL_156, N.lodeDark, ref S[1378]), ((k_784 <= 1d) ? 0.3d : 0d));
}
if (J.Eq(J.Get(isl_756, N.pal, ref S[1379]), (Val)("trun"))) { _ = J.M(J.M(c_797, N.lerp, ref S[1380], J.Get(PAL_156, N.trunRust, ref S[1381]), 0.55d), N.lerp, ref S[1382], J.Get(PAL_156, N.trunDark, ref S[1383]), ((k_784 <= 1d) ? 0.3d : 0d));
}
if (J.Eq(J.Get(isl_756, N.pal, ref S[1384]), (Val)("wool"))) { _ = J.M(J.M(c_797, N.lerp, ref S[1385], J.Get(PAL_156, N.woolStone, ref S[1386]), 0.6d), N.lerp, ref S[1387], J.Get(PAL_156, N.woolDark, ref S[1388]), ((k_784 <= 1d) ? 0.3d : 0d));
}
if (J.Eq(J.Get(isl_756, N.pal, ref S[1389]), (Val)("weir"))) { _ = J.M(J.M(c_797, N.lerp, ref S[1390], J.Get(PAL_156, N.weirStone, ref S[1391]), 0.6d), N.lerp, ref S[1392], J.Get(PAL_156, N.weirDark, ref S[1393]), ((k_784 <= 1d) ? 0.3d : 0d));
}
if (J.Eq(J.Get(isl_756, N.pal, ref S[1394]), (Val)("tind"))) { _ = J.M(J.M(c_797, N.lerp, ref S[1395], J.Get(PAL_156, N.tindRock, ref S[1396]), 0.55d), N.lerp, ref S[1397], J.Get(PAL_156, N.tindDark, ref S[1398]), ((k_784 <= 1d) ? 0.35d : 0d));
}
if (J.Eq(J.Get(isl_756, N.pal, ref S[1399]), (Val)("year"))) { _ = J.M(J.M(c_797, N.lerp, ref S[1400], J.Get(PAL_156, N.yearStone, ref S[1401]), 0.55d), N.lerp, ref S[1402], J.Get(PAL_156, N.yearDark, ref S[1403]), ((k_784 <= 1d) ? 0.35d : 0d));
}
if (J.Eq(J.Get(isl_756, N.pal, ref S[1404]), (Val)("ring"))) { _ = J.M(J.M(c_797, N.lerp, ref S[1405], J.Get(PAL_156, N.ringStone, ref S[1406]), 0.55d), N.lerp, ref S[1407], J.Get(PAL_156, N.ringDark, ref S[1408]), ((k_784 <= 1d) ? 0.35d : 0d));
}
if (J.Eq(J.Get(isl_756, N.pal, ref S[1409]), (Val)("tee"))) { _ = J.M(J.M(c_797, N.lerp, ref S[1410], J.Get(PAL_156, N.teeClay, ref S[1411]), 0.5d), N.lerp, ref S[1412], J.Get(PAL_156, N.teeDark, ref S[1413]), ((k_784 <= 1d) ? 0.3d : 0d));
}
if (J.Eq(J.Get(isl_756, N.pal, ref S[1414]), (Val)("echo"))) { _ = J.M(J.M(c_797, N.lerp, ref S[1415], J.Get(PAL_156, N.sageD, ref S[1416]), 0.5d), N.lerp, ref S[1417], J.Get(PAL_156, N.mistStone, ref S[1418]), ((k_784 <= 1d) ? 0.3d : 0d));
}
if (J.Eq(J.Get(isl_756, N.pal, ref S[1419]), (Val)("bloom"))) { _ = J.M(J.M(c_797, N.lerp, ref S[1420], J.Get(PAL_156, N.earth, ref S[1421]), 0.4d), N.lerp, ref S[1422], J.Get(PAL_156, N.jungle, ref S[1423]), ((k_784 <= 1d) ? 0.5d : 0d));
}
if (J.Eq(J.Get(isl_756, N.pal, ref S[1424]), (Val)("sun"))) { _ = J.M(J.M(c_797, N.lerp, ref S[1425], J.Get(PAL_156, N.sunVein, ref S[1426]), 0.45d), N.lerp, ref S[1427], J.Get(PAL_156, N.sunStone, ref S[1428]), ((k_784 <= 1d) ? 0.6d : 0d));
}
if (J.Eq(J.Get(isl_756, N.pal, ref S[1429]), (Val)("tide"))) { _ = J.M(J.M(c_797, N.lerp, ref S[1430], J.Get(PAL_156, N.shoreRock, ref S[1431]), 0.6d), N.lerp, ref S[1432], J.Get(PAL_156, N.sand, ref S[1433]), ((k_784 <= 1d) ? 0.4d : 0d));
}
_ = J.M(uc_771, N.push, ref S[1434], J.Get(c_797, N.r, ref S[1435]), J.Get(c_797, N.g, ref S[1436]), J.Get(c_797, N.b, ref S[1437]));
_ = J.C(rnd_772);
} } }
} } }
}
Val ui_773 = Lib.Quick_skirt(NU_769, NS_761);
if (!J.T(had_763)) { _ = Lib.Quick_keep(J.Get(isl_756, N.id, ref S[1438]), NR_760, NS_761, pos_764, col_765, grow_762, up_770, uc_771);
}
Val under_774 = (Val)new Three.BufferGeometry();
_ = J.M(under_774, N.setAttribute, ref S[1439], "position", (Val)new Three.Float32BufferAttribute(up_770, 3d));
_ = J.M(under_774, N.setAttribute, ref S[1440], "color", (Val)new Three.Float32BufferAttribute(uc_771, 3d));
_ = J.M(under_774, N.setIndex, ref S[1441], ui_773);
if (!J.T(J.Get(isl_756, N.pal, ref S[1442]))) { _ = (under_774 = J.M(under_774, N.toNonIndexed, ref S[1443]));
}
_ = J.M(under_774, N.computeVertexNormals, ref S[1444]);
Val underMesh_775 = (Val)new Three.Mesh(under_774, M_shaders.patchRock_23((Val)new Three.MeshLambertMaterial(J.O(L68, true, !J.T(J.Get(isl_756, N.pal, ref S[1445])))), !!J.T(J.Get(isl_756, N.pal, ref S[1446])), false));
_ = J.Set(underMesh_775, N.castShadow, ref S[1447], false);
_ = J.Set(underMesh_775, N.receiveShadow, ref S[1448], true);
_ = J.M(grp_757, N.add, ref S[1449], topMesh_768, underMesh_775);
_ = J.M(J.Get(grp_757, N.position, ref S[1450]), N.set, ref S[1451], J.Get(isl_756, N.cx, ref S[1452]), J.Get(isl_756, N.cy, ref S[1453]), J.Get(isl_756, N.cz, ref S[1454]));
_ = J.Set(J.Get(grp_757, N.userData, ref S[1457]), N.isle, ref S[1458], J.Get(isl_756, N.id, ref S[1456]));
_ = J.Set(J.Get(topMesh_768, N.userData, ref S[1460]), N.top, ref S[1461], true);
return grp_757;
}
public static Val instanced_164(Val scene_798, Val model_799, Val mats_800, bool shadow_801) { Val out_802 = default(Val);
_ = J.M(model_799, N.updateMatrixWorld, ref S[1462], true);
out_802 = J.A();
_ = J.M(model_799, N.traverse, ref S[1463], J.F1((_157, o_803) => { Val im_804 = default(Val);
Val m_805 = default(Val);
if (!J.T(J.Get(o_803, N.isMesh, ref S[1464]))) { return default(Val);
}
im_804 = (Val)new Three.InstancedMesh(J.Get(o_803, N.geometry, ref S[1465]), M_shaders.patchLit_16(J.Get(o_803, N.material, ref S[1466])), J.Len(mats_800));
m_805 = (Val)new Three.Matrix4();
_ = J.M(mats_800, N.forEach, ref S[1467], J.F2((_158, pm_806, i_807) => { _ = J.M(m_805, N.multiplyMatrices, ref S[1468], pm_806, J.Get(o_803, N.matrixWorld, ref S[1469]));
_ = J.M(im_804, N.setMatrixAt, ref S[1470], i_807, m_805);
return default(Val);
}));
_ = J.Set(im_804, N.castShadow, ref S[1471], shadow_801);
_ = J.Set(im_804, N.receiveShadow, ref S[1472], true);
_ = J.Set(im_804, N.frustumCulled, ref S[1473], false);
_ = J.M(scene_798, N.add, ref S[1474], im_804);
_ = J.M(out_802, N.push, ref S[1475], im_804);
return default(Val);
}));
return out_802;
}
public static Val placeModel_165(Val scene_808, Val model_809, Val pos_810, double scale_811, double rotY_812, bool shadow_813) { Val o_814 = J.M(model_809, N.clone, ref S[1476], true);
_ = M_shaders.patchTree_26(o_814);
_ = J.M(J.Get(o_814, N.position, ref S[1477]), N.copy, ref S[1478], pos_810);
_ = J.M(J.Get(o_814, N.scale, ref S[1479]), N.setScalar, ref S[1480], scale_811);
_ = J.Set(J.Get(o_814, N.rotation, ref S[1482]), N.y, ref S[1483], rotY_812);
_ = J.M(o_814, N.traverse, ref S[1484], J.F1((_160, c_815) => { if (J.T(J.Get(c_815, N.isMesh, ref S[1485]))) { _ = J.Set(c_815, N.castShadow, ref S[1486], shadow_813);
_ = J.Set(c_815, N.receiveShadow, ref S[1487], true);
}
return default(Val);
}));
_ = J.M(scene_808, N.add, ref S[1488], o_814);
return o_814;
}
public static Val placeProp_166(Val scene_816, Val model_817, string id_818, double lx_819, double lz_820, double s_821, double ry_822, double cr_823) { Val p_824 = P_145((Val)(id_818), lx_819, lz_820, (-0.05d));
Val o_825 = placeModel_165(scene_816, model_817, p_824, s_821, ry_822, true);
if (J.T(cr_823)) { _ = J.M(colliders_152, N.push, ref S[1489], J.O(L69, J.X(p_824, ref S[1490]), J.Z(p_824, ref S[1491]), cr_823, (J.Yn(p_824, ref S[1492]) + 6d)));
}
return o_825;
}
public static Val fieldAt_169(Val isl_826, Val k_827, Val ang_828) { Val NS_830 = default(Val);
Val t58 = J.Get(isl_826, N.field, ref S[1493]);
Val NR_829 = J.Get(t58, N.NR, ref S[1494]);
NS_830 = J.Get(t58, N.NS, ref S[1495]);
Val y_831 = J.Get(t58, N.y, ref S[1496]);
Val col_832 = J.Get(t58, N.col, ref S[1497]);
Val grow_833 = J.Get(t58, N.grow, ref S[1498]);
double fi_834 = Lib.Min((J.N(NR_829) - 0.001d), (J.N(k_827) * J.N(NR_829)));
double fj_835 = ((J.N(ang_828) / 6.283185307d) * J.N(NS_830));
double i_836 = Math.Floor(fi_834);
double j_837 = Math.Floor(fj_835);
double u_838 = (fi_834 - i_836);
double v_839 = (fj_835 - j_837);
double at_840(double a_843, double b_844) => ((a_843 == 0d) ? 0d : ((1d + ((a_843 - 1d) * J.N(NS_830))) + (b_844 % J.N(NS_830))));
Val p_841 = J.A(at_840(i_836, j_837), at_840(i_836, (j_837 + 1d)), at_840((i_836 + 1d), j_837), at_840((i_836 + 1d), (j_837 + 1d)));
Val w_842 = J.A(((1d - u_838) * (1d - v_839)), ((1d - u_838) * v_839), (u_838 * (1d - v_839)), (u_838 * v_839));
_ = J.Set(FA_168, N.y, ref S[1503], J.Set(FA_168, N.r, ref S[1502], J.Set(FA_168, N.g, ref S[1501], J.Set(FA_168, N.b, ref S[1500], J.Set(FA_168, N.grow, ref S[1499], 0d)))));
{ double q_845 = 0d;
for (; (q_845 < 4d); q_845++) { { Val n_846 = J.At(p_841, q_845);
Val m_847 = J.At(w_842, q_845);
_ = J.Set(FA_168, N.y, ref S[1505], (J.Yn(FA_168, ref S[1504]) + (J.N(J.GetK(y_831, n_846)) * J.N(m_847))));
_ = J.Set(FA_168, N.grow, ref S[1507], J.Add(J.Get(FA_168, N.grow, ref S[1506]), (Val)((J.N(J.GetK(grow_833, n_846)) * J.N(m_847)))));
_ = J.Set(FA_168, N.r, ref S[1509], (J.Gn(FA_168, N.r, ref S[1508]) + (J.N(J.At(col_832, (J.N(n_846) * 3d))) * J.N(m_847))));
_ = J.Set(FA_168, N.g, ref S[1511], J.Add(J.Get(FA_168, N.g, ref S[1510]), (Val)((J.N(J.At(col_832, ((J.N(n_846) * 3d) + 1d))) * J.N(m_847)))));
_ = J.Set(FA_168, N.b, ref S[1513], J.Add(J.Get(FA_168, N.b, ref S[1512]), (Val)((J.N(J.At(col_832, ((J.N(n_846) * 3d) + 2d))) * J.N(m_847)))));
} } }
return FA_168;
}
public static Val worldKey_170(Val l_848) { if (!J.T(l_848)) { return (Val)("wisp");
}
if (J.Eq(l_848, (Val)("sun"))) { return (Val)("sun");
}
if (J.T(J.M(l_848, N.startsWith, ref S[1514], "road-"))) { _ = (l_848 = J.M(l_848, N.slice, ref S[1515], 5d));
}
return (J.T(J.M(CINDER_ISLES_34, N.includes, ref S[1516], l_848)) ? (Val)("cinder") : (J.T(J.M(SOLO_64, N.includes, ref S[1517], l_848)) ? l_848 : (Val)("wisp")));
}
public static Val groundJobs_171(Val w_849) { return J.M((J.T(out Val t59, J.Get(world_167, N.grounds, ref S[1518])) ? t59 : J.A()), N.filter, ref S[1519], J.F1((_166, q_850) => (Val)((!J.T(J.Get(q_850, N.done, ref S[1520])) && J.Eq(J.Get(q_850, N.w, ref S[1521]), w_849)))));
}
public static Val makeGround_172(Val q_851) { _ = J.Set(q_851, N.done, ref S[1522], true);
_ = buildIsland_163(J.Get(q_851, N.isl, ref S[1523]), J.Get(q_851, N.grp, ref S[1524]));
return default(Val);
}
public static bool growOne_173(Val w_853) { Val jobs_854 = J.Get(world_167, N.grassJobs, ref S[1525]);
double bi_855 = J.N(J.M(jobs_854, N.findIndex, ref S[1526], J.F1((_169, j_862) => (Val)(J.Eq(J.Get(j_862, N.w, ref S[1527]), w_853)))));
if ((bi_855 < 0d)) { return false;
}
Val j_856 = J.At(jobs_854, bi_855);
Val isl_857 = J.Get(j_856, N.isl, ref S[1528]);
Val R_858 = J.Get(j_856, N.R, ref S[1529]);
Val S_859 = J.Get(j_856, N.S, ref S[1530]);
Val squares_860 = Lib.Quick_grow(j_856, isl_857, world_167, 26d);
Val gm_861 = M_shaders.makeGrass_35(squares_860, J.Get(world_167, N.quality, ref S[1531]));
_ = J.Set(gm_861, N.userData, ref S[1537], J.O(L70, J.Get(isl_857, N.cx, ref S[1532]), J.Get(isl_857, N.cz, ref S[1533]), (J.N(J.Get(isl_857, N.R, ref S[1534])) * J.N(S_859)), J.Get(isl_857, N.id, ref S[1535]), J.GetK(J.A(J.A(16d, 62d, 0.22d), J.A(24d, 90d, 0.35d), J.A(40d, 130d, 0.6d)), J.Get(world_167, N.quality, ref S[1536]))));
if (J.Eq(J.Get(isl_857, N.pal, ref S[1538]), (Val)("year"))) { _ = J.Set(J.Get(J.Get(J.Get(gm_861, N.material, ref S[1542]), N.uniforms, ref S[1543]), N.uSeasonOn, ref S[1544]), N.value, ref S[1545], 1d);
}
if (J.Eq(J.Get(isl_857, N.id, ref S[1546]), (Val)("main"))) { _ = J.Set(J.Get(J.Get(J.Get(gm_861, N.material, ref S[1550]), N.uniforms, ref S[1551]), N.uGold, ref S[1552]), N.value, ref S[1553], 1d);
}
_ = J.M(J.Get(world_167, N.scene, ref S[1554]), N.add, ref S[1555], gm_861);
_ = J.M(J.Get(world_167, N.grassMeshes, ref S[1556]), N.push, ref S[1557], gm_861);
if (J.NN(out Val t63, J.Get(world_167, N.onGrass, ref S[1558]))) { _ = J.CS(t63, world_167, gm_861); }
_ = J.M(jobs_854, N.splice, ref S[1559], bi_855, 1d);
_ = J.Set(J.Get(gm_861, N.userData, ref S[1561]), N.job, ref S[1562], j_856);
_ = J.Set(j_856, N.blades, ref S[1563], Val.Null);
return true;
}
public static Val mowFar_174(Val pos_863) { if (J.T(J.Get(world_167, N.hold, ref S[1564]))) { return default(Val);
}
{ double i_864 = (J.Len(J.Get(world_167, N.grassMeshes, ref S[1565])) - 1d);
for (; (i_864 >= 0d); i_864--) { { Val gm_865 = J.At(J.Get(world_167, N.grassMeshes, ref S[1566]), i_864);
Val j_866 = J.Get(J.Get(gm_865, N.userData, ref S[1567]), N.job, ref S[1568]);
if ((Lib.Hypot((J.Xn(pos_863, ref S[1577]) - J.Xn(J.Get(gm_865, N.userData, ref S[1578]), ref S[1579])), (J.Zn(pos_863, ref S[1580]) - J.Zn(J.Get(gm_865, N.userData, ref S[1581]), ref S[1582]))) < J.N(J.Add((Val)(1500d), J.Get(J.Get(gm_865, N.userData, ref S[1583]), N.R, ref S[1584]))))) { continue;
}
_ = J.M(J.Get(world_167, N.scene, ref S[1585]), N.remove, ref S[1586], gm_865);
{ Arr t65 = J.It(J.Get(gm_865, N.children, ref S[1587])); for (int it65 = 0; it65 < t65.n; it65++) { Val c_867 = t65.a[it65];
{ _ = J.M(J.Get(c_867, N.geometry, ref S[1588]), N.dispose, ref S[1589]);
} } }
_ = J.M(J.Get(gm_865, N.material, ref S[1590]), N.dispose, ref S[1591]);
_ = J.M(J.Get(world_167, N.grassMeshes, ref S[1592]), N.splice, ref S[1593], i_864, 1d);
_ = J.Set(j_866, N.n, ref S[1594], 0d);
_ = J.Set(j_866, N.R, ref S[1597], rng_19((555d + (J.N(J.Get(J.Get(j_866, N.isl, ref S[1595]), N.seed, ref S[1596])) * 7919d))));
_ = J.M(J.Get(world_167, N.grassJobs, ref S[1598]), N.push, ref S[1599], j_866);
} } }
return default(Val);
}
public static Val buildWorld_175(Val scene_868, Val assets_869, double quality_870) { Val R_871 = default(Val);
Val spots_873 = default(Val);
Val keepClear_877 = default(Val);
Val lh_904 = default(Val);
Val wm_916 = default(Val);
R_871 = rng_19(1234d);
_ = J.Set(world_167, N.grounds, ref S[1603], J.M(ISLANDS_127, N.map, ref S[1600], J.F1((_172, isl_917) => { Val grp_918 = (Val)new Three.Group();
_ = J.M(scene_868, N.add, ref S[1601], grp_918);
return J.O(L71, isl_917, grp_918, worldKey_170(LEVEL_OF_131(J.Get(isl_917, N.id, ref S[1602]))), false);
})));
Val far_872 = J.A(J.O(L72, "far1", (-190d), 20d, (-780d), 110d, 70d, 11d, 0.1d, 1d, J.A(), J.F2((_173, x_919, z_920) => (Val)((((34d * g_26(J.N(J.Add(x_919, (Val)(20d))), J.N(z_920), 30d)) + (22d * g_26((J.N(x_919) - 40d), J.N(J.Add(z_920, (Val)(20d))), 22d))) + ((fbm_25((J.N(x_919) * 0.03d), (J.N(z_920) * 0.03d)) - 0.5d) * 8d))))), J.O(L72, "far2", 390d, (-8d), (-330d), 60d, 44d, 12d, 0.11d, 1d, J.A(), J.F2((_174, x_921, z_922) => (Val)(((26d * g_26(J.N(x_921), J.N(z_922), 18d)) + ((fbm_25((J.N(x_921) * 0.04d), (J.N(z_922) * 0.04d)) - 0.5d) * 6d))))), J.O(L72, "far3", (-300d), 40d, (-140d), 44d, 36d, 13d, 0.12d, 1d, J.A(), J.F2((_175, x_923, z_924) => (Val)(((15d * g_26(J.N(J.Add(x_923, (Val)(8d))), J.N(z_924), 12d)) + ((fbm_25((J.N(x_923) * 0.05d), (J.N(z_924) * 0.05d)) - 0.5d) * 5d))))), J.O(L72, "far4", 175d, 60d, 300d, 36d, 30d, 14d, 0.12d, 1d, J.A(), J.F2((_176, x_925, z_926) => (Val)((10d * g_26(J.N(x_925), J.N(z_926), 10d))))));
{ Arr t66 = J.It(far_872); for (int it66 = 0; it66 < t66.n; it66++) { Val f_927 = t66.a[it66];
{ _ = J.M(scene_868, N.add, ref S[1604], buildIsland_163((Val)J.O0().Spread(f_927).Put(N.far, true), default(Val)));
} } }
{ double i_928 = 0d;
for (; (i_928 < 14d); i_928++) { { double cxx_931 = default(double);
double czz_932 = default(double);
double a_929 = (J.N(J.C(R_871)) * 6.28d);
double d_930 = (70d + (J.N(J.C(R_871)) * 220d));
cxx_931 = (Lib.Cos(a_929) * d_930);
czz_932 = ((-88d) + (Lib.Sin(a_929) * d_930));
Val near_933 = (J.T(out Val t67, J.M(ISLANDS_127, N.some, ref S[1605], J.F1((_177, isl_934) => (Val)((Lib.Hypot((cxx_931 - J.Gn(isl_934, N.cx, ref S[1610])), (czz_932 - J.Gn(isl_934, N.cz, ref S[1611]))) < (((J.N(J.Get(isl_934, N.R, ref S[1612])) * J.N((J.T(out Val t69, J.Get(isl_934, N.S, ref S[1613])) ? t69 : (Val)(1d)))) * 1.2d) + 14d)))))) ? t67 : J.M(LANES_150, N.some, ref S[1614], J.F1((_178, p178_0) => { Val p_935 = J.At(p178_0, 0d);
Val q_936 = J.At(p178_0, 1d);
return (Val)((segDist_151(cxx_931, czz_932, p_935, q_936) < 30d)); })));
if (J.T(near_933)) { _ = J.C(R_871);
_ = J.C(R_871);
_ = J.C(R_871);
continue;
}
_ = J.M(scene_868, N.add, ref S[1615], buildIsland_163(J.O(L72, ("crumb" + J.S(i_928)), (Lib.Cos(a_929) * d_930), ((-10d) + (J.N(J.C(R_871)) * 50d)), czz_932, (2d + (J.N(J.C(R_871)) * 5d)), (4d + (J.N(J.C(R_871)) * 7d)), (20d + i_928), 0.14d, 1d, J.A(), J.F0((_179) => (Val)(0d))), default(Val)));
} } }
spots_873 = (Val)J.O0();
Val TS_874(Val id_937) => (J.NN(out Val t71, J.GetK(spots_873, J.Tmp(out Val t70, LEVEL_OF_131(id_937)))) ? t71 : (Val)J.SetK(spots_873, t70, J.O(L73, J.A(), J.A(), J.A(J.A(), J.A(), J.A(), J.A(), J.A()))));
Val RS_875(string id_938) => J.Get(TS_874((Val)(id_938)), N.rocks, ref S[1616]);
Val M_876(Val p_939, Val s_940, Val ry_941, double sy_942) => J.M((Val)new Three.Matrix4(), N.compose, ref S[1617], p_939, J.M((Val)new Three.Quaternion(), N.setFromAxisAngle, ref S[1618], (Val)new Three.Vector3(0d, 1d, 0d), ry_941), (Val)new Three.Vector3(s_940, (J.N(s_940) * sy_942), s_940));
keepClear_877 = (Val)J.A0().Add(J.A("home", 0d, 0d, 30d)).Add(J.A("main", 0d, 0d, 12d)).Add(J.A("main", 6d, 34d, 6d)).Add(J.A("main", 22d, (-30d), 9d)).Add(J.A("main", (-26d), (-8d), 13d)).Add(J.A("main", J.Get(POND_84, N.lx, ref S[1619]), J.Get(POND_84, N.lz, ref S[1620]), 12d)).Add(J.A("main", (-4d), (-40d), 9d)).Add(J.A("main", 14d, 26d, 9d)).Add(J.A("main", (-14d), 30d, 7d)).Add(J.A("main", 0d, 46d, 8d)).Add(J.A("perch", 0d, 0d, 4d)).Add(J.A("crown", 0d, 0d, 3.5d)).Add(J.A("mist", 0d, 0d, 22d)).Add(J.A("mist", (-41d), 0d, 8d)).Add(J.A("mist", (-24d), 5d, 6d)).Add(J.A("mist", 4d, 28d, 7d)).Add(J.A("mist", 24d, (-22d), 11d)).Add(J.A("mist", 14d, (-27d), 6d)).Add(J.A("mist", (-20d), 26d, 8d)).Add(J.A("ledge", 0d, 0d, 3.5d)).Add(J.A("gale", 0d, 0d, 11d)).Add(J.A("gale", 36d, 0d, 8d)).Add(J.A("gale", (-7d), (-9d), 5d)).Add(J.A("gale", 15d, 15d, 5d)).Add(J.A("gale", 24d, 8d, 7d)).AddAll(J.M(CRESTS_80, N.map, ref S[1621], J.F1((_183, c_943) => J.A("gale", (J.Gn(c_943, N.lx, ref S[1622]) / SC_28), (J.Gn(c_943, N.lz, ref S[1623]) / SC_28), 8d)))).Add(J.A("dusk", 0d, 4d, 9d)).Add(J.A("dusk", 0d, (-38d), 8d)).Add(J.A("dusk", (-26d), (-6d), 7d)).Add(J.A("dusk", 26d, 2d, 10d)).Add(J.A("dusk", 0d, 33d, 8d)).Add(J.A("main", 35d, (-10d), 11d)).Add(J.A("main", (-36d), 16d, 11d)).Add(J.A("main", (-12d), 6d, 5d)).Add(J.A("main", (-36d), (-6d), 9d)).Add(J.A("main", (-26d), 8d, 6d)).Add(J.A("mist", 31d, 12d, 10d)).Add(J.A("mist", 4d, (-36d), 6d)).Add(J.A("mist", (-33d), (-19d), 10d)).Add(J.A("gale", 16d, (-14d), 5d)).Add(J.A("gale", 4d, (-14d), 5d)).Add(J.A("gale", 26d, (-12d), 4d)).Add(J.A("gale", (-24d), (-4d), 6d)).Add(J.A("gale", (-16d), 6d, 5d)).Add(J.A("gale", (-25d), 15d, 13d)).Add(J.A("dusk", (-25d), 27d, 10d)).Add(J.A("dusk", 22d, (-28d), 6d)).Add(J.A("hush", 20d, 11d, 11d)).Add(J.A("hush", (-24d), 8d, 4d)).Add(J.A("hush", (-18d), 18d, 4d)).Add(J.A("hush", (-4d), 26d, 4d)).Add(J.A("hush", 12d, 24d, 4d)).Add(J.A("hush", 26d, (-6d), 4d)).Add(J.A("hush", 14d, (-22d), 4d)).Add(J.A("hush", (-6d), (-26d), 4d)).Add(J.A("hush", (-22d), (-14d), 4d)).Add(J.A("main", (-14d), (-28d), 8d)).Add(J.A("mist", (-12d), (-24d), 11d)).Add(J.A("gale", (-18d), (-22d), 10d)).Add(J.A("dusk", 14d, 12d, 9d)).Add(J.A("main", 16d, (-14d), 10d)).Add(J.A("mist", 18d, 14d, 5d)).Add(J.A("gale", (-6d), 26d, 7d)).Add(J.A("dusk", (-20d), (-26d), 6d)).Add(J.A("dusk", 26d, 18d, 2d)).Add(J.A("dusk", 20d, (-16d), 2d)).Add(J.A("dusk", (-8d), (-26d), 2d)).Add(J.A("dusk", (-30d), (-16d), 2d)).Add(J.A("dusk", (-14d), 4d, 2d)).Add(J.A("hush", 0d, 0d, 10d)).Add(J.A("hush", (-30d), 0d, 8d)).Add(J.A("hush", (-15d), (-3d), 5d)).AddAll(J.M(HUSH_TIERS_81, N.map, ref S[1624], J.F1((_184, t_944) => J.A("hush", (J.Gn(t_944, N.lx, ref S[1625]) / SC_28), (J.Gn(t_944, N.lz, ref S[1626]) / SC_28), 6d))));
Val clear_878(string id_945, double lx_946, double lz_947) => J.M(keepClear_877, N.some, ref S[1627], J.F1((_186, k_948) => (Val)((J.Eq(J.At(k_948, 0d), (Val)(id_945)) && (Lib.Hypot((lx_946 - J.N(J.At(k_948, 1d))), (lz_947 - J.N(J.At(k_948, 2d)))) < J.N(J.At(k_948, 3d)))))));
Val scatterTrees_879(string id_949, double count_950, double minR_951, double maxR_952) { Val isl_953 = J.GetK(byId_129, id_949);
{ double n_954 = 0d;
double tries_955 = 0d;
for (; ((n_954 < count_950) && (tries_955 < (count_950 * 30d))); tries_955++) { { double a_956 = (J.N(J.C(R_871)) * 6.28d);
double r_957 = ((minR_951 + ((maxR_952 - minR_951) * Math.Sqrt(J.N(J.C(R_871))))) * J.N(J.Get(isl_953, N.R, ref S[1628])));
double lx_958 = (Lib.Cos(a_956) * r_957);
double lz_959 = (Lib.Sin(a_956) * r_957);
if ((((r_957 > (edgeR_137(isl_953, a_956) - 2.5d)) || J.T(clear_878(id_949, lx_958, lz_959))) || (distToPaths_157(isl_953, lx_958, lz_959) < 3d))) { continue;
}
if ((fbm_25(((lx_958 * 0.06d) + 40d), (lz_959 * 0.06d)) < 0.47d)) { continue;
}
Val p_960 = P_145((Val)(id_949), lx_958, lz_959, (-0.15d));
double s_961 = (4.2d + (J.N(J.C(R_871)) * 2.6d));
_ = J.M(J.GetK(TS_874((Val)(id_949)), ((J.N(J.C(R_871)) < 0.5d) ? "a" : "b")), N.push, ref S[1629], M_876(p_960, (Val)(s_961), (Val)((J.N(J.C(R_871)) * 6.28d)), (0.9d + (J.N(J.C(R_871)) * 0.35d))));
_ = J.M(colliders_152, N.push, ref S[1630], J.O(L74, J.X(p_960, ref S[1631]), J.Z(p_960, ref S[1632]), 0.5d, (J.Yn(p_960, ref S[1633]) + s_961), (s_961 * 0.27d)));
n_954++;
} } }
return default(Val);
}
_ = scatterTrees_879("main", 170d, 0.12d, 0.95d);
_ = scatterTrees_879("mist", 100d, 0.48d, 0.95d);
_ = scatterTrees_879("hush", 50d, 0.35d, 0.95d);
_ = scatterTrees_879("gale", 58d, 0.3d, 0.95d);
_ = scatterTrees_879("dusk", 130d, 0.15d, 0.96d);
{ Arr t73 = (kept317 ??= J.It(J.A(J.A("home", 9d, 3d, 5.5d), J.A("home", (-11d), 7d, 6.2d), J.A("home", 10d, (-9d), 5d), J.A("perch", 4d, (-3d), 5d), J.A("crown", (-3d), 2.5d, 4.5d), J.A("main", (-8d), 44d, 5.8d), J.A("main", 9d, 45d, 5.4d), J.A("ledge", 3.2d, 2.5d, 4.4d), J.A("mist", (-38d), 8d, 5.6d), J.A("mist", (-37d), (-9d), 5.2d)))); for (int it73 = 0; it73 < t73.n; it73++) { Val id_962 = J.At(t73.a[it73], 0d);
Val lx_963 = J.At(t73.a[it73], 1d);
Val lz_964 = J.At(t73.a[it73], 2d);
Val s_965 = J.At(t73.a[it73], 3d);
{ Val p_966 = P_145(id_962, J.N(lx_963), J.N(lz_964), (-0.15d));
_ = J.M(J.GetK(TS_874(id_962), ((J.N(lx_963) > 0d) ? "a" : "b")), N.push, ref S[1634], M_876(p_966, s_965, lx_963, 1d));
_ = J.M(colliders_152, N.push, ref S[1635], J.O(L74, J.X(p_966, ref S[1636]), J.Z(p_966, ref S[1637]), 0.5d, J.Add(J.Y(p_966, ref S[1638]), s_965), (J.N(s_965) * 0.27d)));
} } }
Val scatterRocks_880(string id_967, double count_968) { Val isl_969 = J.GetK(byId_129, id_967);
{ double n_970 = 0d;
double tries_971 = 0d;
for (; ((n_970 < count_968) && (tries_971 < (count_968 * 20d))); tries_971++) { { double a_972 = (J.N(J.C(R_871)) * 6.28d);
double r_973 = ((Math.Sqrt(J.N(J.C(R_871))) * J.N(J.Get(isl_969, N.R, ref S[1639]))) * 0.93d);
double lx_974 = (Lib.Cos(a_972) * r_973);
double lz_975 = (Lib.Sin(a_972) * r_973);
if (((((((r_973 > (edgeR_137(isl_969, a_972) - 1.5d)) || (distToPaths_157(isl_969, lx_974, lz_975) < 2d)) || ((id_967 == "main") && (Lib.Hypot(lx_974, lz_975) < 9d))) || ((id_967 == "mist") && (Lib.Hypot(lx_974, lz_975) < 5d))) || ((id_967 == "hush") && (Lib.Hypot(lx_974, lz_975) < 9d))) || (((id_967 == "gale") || (id_967 == "dusk")) && (Lib.Hypot(lx_974, (lz_975 - ((id_967 == "dusk") ? 4d : 0d))) < 7d)))) { continue;
}
bool big_976 = (J.N(J.C(R_871)) < 0.22d);
double s_977 = (big_976 ? (9d + (J.N(J.C(R_871)) * 9d)) : (3d + (J.N(J.C(R_871)) * 4d)));
Val p_978 = P_145((Val)(id_967), lx_974, lz_975, (-0.1d));
double kind_979 = Math.Floor((J.N(J.C(R_871)) * 5d));
Val m_980 = M_876(p_978, (Val)(s_977), (Val)((J.N(J.C(R_871)) * 6.28d)), (big_976 ? 1.6d : 1.2d));
if (((id_967 == "home") && ((Lib.Hypot((lx_974 - 6d), (lz_975 + 4d)) < 7.5d) || (big_976 && (Lib.Hypot(lx_974, lz_975) < 13d))))) { n_970++;
continue;
}
_ = J.M(J.At(RS_875(id_967), kind_979), N.push, ref S[1640], m_980);
if (big_976) { _ = J.M(colliders_152, N.push, ref S[1641], J.O(L75, J.X(p_978, ref S[1642]), J.Z(p_978, ref S[1643]), (s_977 * 0.13d), (J.Yn(p_978, ref S[1644]) + (s_977 * 0.11d)), (s_977 * 0.2d), (J.Yn(p_978, ref S[1645]) + (s_977 * 0.3d))));
}
n_970++;
} } }
return default(Val);
}
_ = scatterRocks_880("main", 140d);
_ = scatterRocks_880("home", 10d);
_ = scatterRocks_880("perch", 5d);
_ = scatterRocks_880("crown", 3d);
_ = scatterRocks_880("mist", 95d);
_ = scatterRocks_880("ledge", 3d);
_ = scatterRocks_880("hush", 60d);
_ = scatterRocks_880("gale", 70d);
_ = scatterRocks_880("dusk", 90d);
{ Val keep_981 = R_871;
_ = (R_871 = rng_19(9107d));
_ = J.MN(keepClear_877, N.push, ref S[1649], J.A0().AddAll(J.M((Val)J.A0().Add(J.A(0d, (-4d), 34d)).Add(J.A(0d, 78d, 12d)).Add(J.A((-52d), (-46d), 15d)).Add(J.A(58d, (-40d), 21d)).Add(J.A(46d, 22d, 13d)).AddAll(J.M(J.Get(WICK_116, N.fields, ref S[1646]), N.map, ref S[1647], J.F1((_189, f_982) => J.A(J.At(f_982, 0d), J.At(f_982, 1d), (Lib.Max(J.N(J.At(f_982, 2d)), J.N(J.At(f_982, 3d))) * 0.9d))))), N.map, ref S[1648], J.F1((_190, q_983) => (Val)J.A0().Add("wick").AddAll(q_983)))));
_ = scatterTrees_879("wick", 120d, 0.2d, 0.96d);
_ = scatterRocks_880("wick", 70d);
_ = (R_871 = keep_981);
}
{ double i_984 = 0d;
for (; (i_984 < 7d); i_984++) { { double a_985 = (((i_984 / 7d) * 6.28d) + 0.4d);
Val p_986 = P_145((Val)("main"), ((-4d) + (Lib.Cos(a_985) * 6.5d)), ((-40d) + (Lib.Sin(a_985) * 6.5d)), (-0.2d));
_ = J.M(J.At(RS_875("main"), (i_984 % 5d)), N.push, ref S[1650], M_876(p_986, (Val)(14d), (Val)(a_985), 2.6d));
_ = J.M(colliders_152, N.push, ref S[1651], J.O(L69, J.X(p_986, ref S[1652]), J.Z(p_986, ref S[1653]), 1.5d, (J.Yn(p_986, ref S[1654]) + 3d)));
} } }
{ Arr t74 = J.Walk(spots_873); for (int it74 = 0; it74 < t74.n; it74++) { string lv_987 = J.S(t74.a[it74]);
{ Val F_990 = default(Val);
Val sp_988 = J.GetK(spots_873, lv_987);
Val tag_989(Val list_997) => J.M(list_997, N.forEach, ref S[1655], J.F1((_192, m_998) => { _ = J.Set(J.Get(m_998, N.userData, ref S[1657]), N.level, ref S[1658], lv_987);
return default(Val);
}));
F_990 = (J.T(out Val t76, J.GetK(FOREST_160, lv_987)) ? t76 : J.Get(FOREST_160, N.home, ref S[1659]));
Val T_991 = rng_19(((lv_987 == "main") ? 4242d : (2424d + (J.Len((Val)(lv_987)) * 77d))));
Val all_992 = (Val)J.A0().AddAll(J.Get(sp_988, N.a, ref S[1660])).AddAll(J.Get(sp_988, N.b, ref S[1661]));
Val ever_993 = J.M(all_992, N.filter, ref S[1662], J.F2((_193, __999, i_1000) => (Val)(((J.N(i_1000) % J.Gn(F_990, N.every, ref S[1663])) == 2d))));
Val broad_994 = J.M(all_992, N.filter, ref S[1664], J.F2((_194, __1001, i_1002) => (Val)(((J.N(i_1002) % J.Gn(F_990, N.every, ref S[1665])) != 2d))));
_ = tag_989(M_flora.plant_22(scene_868, "broad", broad_994, J.Get(F_990, N.broad, ref S[1666]), T_991, quality_870, false));
_ = tag_989(M_flora.plant_22(scene_868, "pine", ever_993, J.Get(F_990, N.pine, ref S[1667]), T_991, quality_870, false));
Val fallen_995 = J.A();
Val v_996 = (Val)new Three.Vector3();
{ Arr t77 = J.It(broad_994); for (int it77 = 0; it77 < t77.n; it77++) { Val m_1003 = t77.a[it77];
{ _ = J.M(v_996, N.setFromMatrixPosition, ref S[1668], m_1003);
Val s_1004 = J.At(J.Get(m_1003, N.elements, ref S[1669]), 5d);
Val n_1005 = ((lv_987 == "main") ? J.At(J.A(6d, 16d, 30d), quality_870) : J.At(J.A(3d, 8d, 14d), quality_870));
{ double i_1006 = 0d;
for (; (i_1006 < J.N(n_1005)); i_1006++) { { double a_1007 = (J.N(J.C(T_991)) * 6.28d);
double r_1008 = ((0.12d + (Math.Sqrt(J.N(J.C(T_991))) * 0.75d)) * J.N(s_1004));
double x_1009 = (J.Xn(v_996, ref S[1670]) + (Lib.Cos(a_1007) * r_1008));
double z_1010 = (J.Zn(v_996, ref S[1671]) + (Lib.Sin(a_1007) * r_1008));
double y_1011 = groundAt_143(x_1009, z_1010, (J.Yn(v_996, ref S[1672]) + 2d));
if ((Math.Abs((y_1011 - J.Yn(v_996, ref S[1674]))) < 2.5d)) { _ = J.M(fallen_995, N.push, ref S[1675], (Val)new Three.Vector3(x_1009, ((y_1011 + 0.05d) + (J.N(J.C(T_991)) * 0.22d)), z_1010));
}
} } }
} } }
if (J.T(J.Len(fallen_995))) { _ = tag_989(J.A(M_flora.litter_28(scene_868, fallen_995, J.Get(F_990, N.broad, ref S[1676]), T_991)));
}
_ = J.M(J.Get(sp_988, N.rocks, ref S[1677]), N.forEach, ref S[1678], J.F2((_195, list_1012, i_1013) => { if (!J.T(J.Len(list_1012))) { return default(Val);
}
Val src_1014 = J.M(J.GetK(assets_869, ("rock_single_" + J.S(J.GetK((Val)("ABCDE"), i_1013)))), N.clone, ref S[1679], true);
_ = J.M(src_1014, N.traverse, ref S[1680], J.F1((_196, o_1015) => { if (J.T(J.Get(o_1015, N.isMesh, ref S[1681]))) { _ = J.Set(o_1015, N.material, ref S[1684], J.M(J.Get(o_1015, N.material, ref S[1682]), N.clone, ref S[1683]));
_ = J.Set(J.Get(o_1015, N.material, ref S[1686]), N.userData, ref S[1687], (Val)J.O0());
_ = J.Set(J.Get(o_1015, N.material, ref S[1689]), N.onBeforeCompile, ref S[1690], J.F0((_197) => { return default(Val);
}));
_ = M_shaders.patchRock_23(J.Get(o_1015, N.material, ref S[1691]), false, false);
}
return default(Val);
}));
_ = tag_989(instanced_164(scene_868, src_1014, list_1012, true));
return default(Val);
}));
} } }
Val density_881 = J.At(J.A(0.5d, 1.5d, 2.3d), quality_870);
Val Rm_882 = R_871;
_ = J.Set(world_167, N.grassMeshes, ref S[1692], J.A());
{ Val keep_1016 = R_871;
_ = (R_871 = rng_19(9211d));
_ = J.M(keepClear_877, N.push, ref S[1693], J.A("down", J.X(J.Get(DOWN_121, N.hark, ref S[1694]), ref S[1695]), J.Z(J.Get(DOWN_121, N.hark, ref S[1696]), ref S[1697]), 24d), J.A("down", J.X(J.Get(DOWN_121, N.horn, ref S[1698]), ref S[1699]), J.Z(J.Get(DOWN_121, N.horn, ref S[1700]), ref S[1701]), 26d), J.A("holl", 0d, (-80d), 27d), J.A("holl", 0d, (-58d), 12d), J.A("fair", 0d, 0d, 70d));
_ = scatterTrees_879("down", 26d, 0.55d, 0.96d);
_ = scatterTrees_879("holl", 95d, 0.76d, 0.97d);
_ = scatterRocks_880("holl", 40d);
_ = scatterTrees_879("fair", 40d, 0.76d, 0.96d);
_ = (R_871 = keep_1016);
}
_ = (R_871 = rng_19(555d));
_ = J.Set(world_167, N.grassJobs, ref S[1702], J.A());
_ = J.Set(world_167, N.scene, ref S[1703], scene_868);
_ = J.Set(world_167, N.quality, ref S[1704], quality_870);
{ Arr t80 = J.It(ISLANDS_127); for (int it80 = 0; it80 < t80.n; it80++) { Val isl_1017 = t80.a[it80];
{ if ((!J.T(J.Get(isl_1017, N.grass, ref S[1705])) || J.T(J.Get(isl_1017, N.noBlades, ref S[1706])))) { continue;
}
Val S_1018 = (J.T(out Val t81, J.Get(isl_1017, N.S, ref S[1707])) ? t81 : (Val)(1d));
_ = J.M(J.Get(world_167, N.grassJobs, ref S[1708]), N.push, ref S[1709], J.O(L76, isl_1017, S_1018, worldKey_170(LEVEL_OF_131(J.Get(isl_1017, N.id, ref S[1710]))), rng_19((555d + (J.N(J.Get(isl_1017, N.seed, ref S[1711])) * 7919d))), 0d, Lib.Round(((((((((J.N(J.Get(isl_1017, N.R, ref S[1712])) * J.N(J.Get(isl_1017, N.R, ref S[1713]))) * J.N(S_1018)) * J.N(S_1018)) * Math.PI) * 7.5d) * J.N(density_881)) * (J.T(J.M(FULL_162, N.has, ref S[1714], J.Get(isl_1017, N.id, ref S[1715]))) ? 1.5d : 1.3d)) * (J.T(out double t82, J.Gn(isl_1017, N.sparse, ref S[1716])) ? t82 : 1d))), J.A()));
} } }
Val fl_883 = J.A();
Val flCols_884 = J.A(16773800d, 16752324d, 16777215d, 12165887d, 16758891d);
{ double n_1019 = 0d;
for (; (n_1019 < (1300d * J.N(density_881))); n_1019++) { { Val isl_1020 = J.At(J.A(J.Get(byId_129, N.main, ref S[1717]), J.Get(byId_129, N.main, ref S[1718]), J.Get(byId_129, N.main, ref S[1719]), J.Get(byId_129, N.main, ref S[1720]), J.Get(byId_129, N.mist, ref S[1721]), J.Get(byId_129, N.mist, ref S[1722]), J.Get(byId_129, N.mist, ref S[1723]), J.Get(byId_129, N.home, ref S[1724]), J.Get(byId_129, N.perch, ref S[1725])), Math.Floor((J.N(J.C(R_871)) * 9d)));
double a_1021 = (J.N(J.C(R_871)) * 6.28d);
double r_1022 = ((Math.Sqrt(J.N(J.C(R_871))) * edgeR_137(isl_1020, a_1021)) * 0.95d);
double lx_1023 = (Lib.Cos(a_1021) * r_1022);
double lz_1024 = (Lib.Sin(a_1021) * r_1022);
if (((J.N(J.Get(surface_159(isl_1020, lx_1023, lz_1024), N.grow, ref S[1727])) < 0.8d) || (fbm_25((lx_1023 * 0.09d), ((lz_1024 * 0.09d) + 20d)) < 0.5d))) { continue;
}
Val S_1025 = (J.T(out Val t83, J.Get(isl_1020, N.S, ref S[1728])) ? t83 : (Val)(1d));
_ = J.M(fl_883, N.push, ref S[1729], J.O(L77, (Val)new Three.Vector3((J.Gn(isl_1020, N.cx, ref S[1730]) + (lx_1023 * J.N(S_1025))), (((J.Gn(isl_1020, N.cy, ref S[1731]) + localH_138(isl_1020, lx_1023, lz_1024)) + 0.55d) + (J.N(J.C(R_871)) * 0.25d)), (J.Gn(isl_1020, N.cz, ref S[1732]) + (lz_1024 * J.N(S_1025)))), LEVEL_OF_131(J.Get(isl_1020, N.id, ref S[1733])), J.At(flCols_884, Math.Floor((J.N(J.C(R_871)) * J.Len(flCols_884))))));
} } }
Val flGeo_885 = M_flora.flowerGeo_27();
Val flMat_886 = M_shaders.patchLit_16((Val)new Three.MeshLambertMaterial(J.O(L78, 1842204d, true, Three.DoubleSide)));
{ Arr t84 = J.It(Lib.New_Set(J.M(fl_883, N.map, ref S[1734], J.F1((_198, f_1026) => J.Get(f_1026, N.lv, ref S[1735]))))); for (int it84 = 0; it84 < t84.n; it84++) { Val lv_1027 = t84.a[it84];
{ Val flower_1029 = default(Val);
Val list_1028 = J.M(fl_883, N.filter, ref S[1736], J.F1((_199, f_1030) => (Val)(J.Eq(J.Get(f_1030, N.lv, ref S[1737]), lv_1027))));
flower_1029 = (Val)new Three.InstancedMesh(flGeo_885, flMat_886, J.Len(list_1028));
_ = J.M(list_1028, N.forEach, ref S[1738], J.F2((_200, f_1031, i_1032) => { _ = J.M(flower_1029, N.setMatrixAt, ref S[1739], i_1032, J.M((Val)new Three.Matrix4(), N.setPosition, ref S[1740], J.Get(f_1031, N.p, ref S[1741])));
_ = J.M(flower_1029, N.setColorAt, ref S[1742], i_1032, (Val)new Three.Color(J.Get(f_1031, N.c, ref S[1743])));
return default(Val);
}));
_ = J.Set(flower_1029, N.frustumCulled, ref S[1744], false);
_ = J.Set(J.Get(flower_1029, N.userData, ref S[1746]), N.level, ref S[1747], lv_1027);
_ = J.M(scene_868, N.add, ref S[1748], flower_1029);
} } }
_ = (R_871 = Rm_882);
Val water_887 = M_shaders.makeWater_36(((J.Gn(POND_84, N.r, ref S[1749]) * SC_28) + 1.5d));
_ = J.M(J.Get(water_887, N.position, ref S[1750]), N.copy, ref S[1751], P_145((Val)("main"), J.Gn(POND_84, N.lx, ref S[1752]), J.Gn(POND_84, N.lz, ref S[1753]), 0d));
_ = J.Set(J.Get(water_887, N.position, ref S[1757]), N.y, ref S[1758], J.Add(J.Y(MAIN_29, ref S[1755]), J.Get(POND_84, N.level, ref S[1756])));
_ = J.M(scene_868, N.add, ref S[1759], water_887);
_ = J.Set(world_167, N.water, ref S[1760], water_887);
{ double i_1033 = 0d;
for (; (i_1033 < 7d); i_1033++) { { double a_1034 = (J.N(J.C(R_871)) * 6.28d);
double r_1035 = ((2d + (J.N(J.C(R_871)) * 5d)) * SC_28);
Val p_1036 = (Val)new Three.Vector3(((J.Xn(MAIN_29, ref S[1761]) + (J.Gn(POND_84, N.lx, ref S[1762]) * SC_28)) + (Lib.Cos(a_1034) * r_1035)), J.Add(J.Add(J.Y(MAIN_29, ref S[1763]), J.Get(POND_84, N.level, ref S[1764])), (Val)(0.02d)), ((J.Zn(MAIN_29, ref S[1765]) + (J.Gn(POND_84, N.lz, ref S[1766]) * SC_28)) + (Lib.Sin(a_1034) * r_1035)));
_ = placeModel_165(scene_868, J.GetK(assets_869, (J.T((i_1033 % 2d)) ? "waterlily_A" : "waterplant_A")), p_1036, 5d, (J.N(J.C(R_871)) * 6d), false);
} } }
Val lake_888 = M_shaders.makeWater_36(((J.Gn(LAKE_85, N.r, ref S[1767]) * SC_28) + 1.5d));
_ = J.M(J.Get(lake_888, N.position, ref S[1768]), N.set, ref S[1769], J.X(MIST_76, ref S[1770]), J.Add(J.Y(MIST_76, ref S[1771]), J.Get(LAKE_85, N.level, ref S[1772])), J.Z(MIST_76, ref S[1773]));
_ = J.Set(lake_888, N.visible, ref S[1774], false);
_ = J.M(scene_868, N.add, ref S[1775], lake_888);
_ = J.Set(world_167, N.lake, ref S[1776], lake_888);
Val jwood_889 = M_shaders.patchLit_16((Val)new Three.MeshLambertMaterial(J.O(L79, 10120002d)));
_ = J.Set(world_167, N.docks, ref S[1777], (Val)J.O0());
{ Arr t87 = (kept318 ??= J.It(J.A(J.A("home", 17.6d, 0.5d, 1d, 0d), J.A("mist", (-42.5d), 0d, (-1d), 0d), J.A("hush", (-32.5d), 0d, (-1d), 0d), J.A("gale", 38.2d, 0d, 1d, 0d), J.A("dusk", 0d, (-40.5d), 0d, (-1d))))); for (int it87 = 0; it87 < t87.n; it87++) { Val id_1037 = J.At(t87.a[it87], 0d);
Val lx_1038 = J.At(t87.a[it87], 1d);
Val lz_1039 = J.At(t87.a[it87], 2d);
Val ox_1040 = J.At(t87.a[it87], 3d);
Val oz_1041 = J.At(t87.a[it87], 4d);
{ Val ja_1042 = P_145(id_1037, J.N(lx_1038), J.N(lz_1039), 0d);
Val out_1043 = (Val)new Three.Vector3(ox_1040, 0d, oz_1041);
Val jb_1044 = J.M(J.M(ja_1042, N.clone, ref S[1778]), N.addScaledVector, ref S[1779], out_1043, 7.5d);
_ = J.M(ramps_153, N.push, ref S[1780], J.O(L80, ja_1042, jb_1044, 1.7d));
double n_1045 = 12d;
Val jm_1046 = (Val)new Three.InstancedMesh((Val)new Three.BoxGeometry((J.T(ox_1040) ? 0.5d : 3.2d), 0.16d, (J.T(ox_1040) ? 3.2d : 0.5d)), jwood_889, n_1045);
{ double i_1047 = 0d;
for (; (i_1047 < n_1045); i_1047++) { { _ = J.M(jm_1046, N.setMatrixAt, ref S[1781], i_1047, J.M((Val)new Three.Matrix4(), N.setPosition, ref S[1782], J.M(J.M(J.M(ja_1042, N.clone, ref S[1783]), N.lerp, ref S[1784], jb_1044, ((i_1047 + 0.5d) / n_1045)), N.setY, ref S[1785], (J.Yn(ja_1042, ref S[1786]) - 0.08d))));
} } }
_ = J.Set(jm_1046, N.castShadow, ref S[1787], true);
_ = J.Set(jm_1046, N.receiveShadow, ref S[1788], true);
_ = J.M(scene_868, N.add, ref S[1789], jm_1046);
{ Arr t88 = (kept319 ??= J.It(J.A(0.5d, 1d))); for (int it88 = 0; it88 < t88.n; it88++) { Val t_1048 = t88.a[it88];
{ { Arr t89 = (kept320 ??= J.It(J.A((-1d), 1d))); for (int it89 = 0; it89 < t89.n; it89++) { Val sg_1049 = t89.a[it89];
{ Val post_1050 = (Val)new Three.Mesh((Val)new Three.CylinderGeometry(0.13d, 0.15d, 2.2d, 6d), jwood_889);
_ = J.M(J.M(J.Get(post_1050, N.position, ref S[1790]), N.copy, ref S[1791], ja_1042), N.lerp, ref S[1792], jb_1044, t_1048);
_ = J.Set(J.Tmp(out Val t90, J.Get(post_1050, N.position, ref S[1793])), N.x, ref S[1795], (J.Xn(t90, ref S[1794]) + ((J.N(oz_1041) * J.N(sg_1049)) * 1.6d)));
_ = J.Set(J.Tmp(out Val t91, J.Get(post_1050, N.position, ref S[1796])), N.z, ref S[1798], (J.Zn(t91, ref S[1797]) + ((J.N(ox_1040) * J.N(sg_1049)) * 1.6d)));
_ = J.Set(J.Tmp(out Val t92, J.Get(post_1050, N.position, ref S[1799])), N.y, ref S[1801], (J.Yn(t92, ref S[1800]) + 0.4d));
_ = J.M(scene_868, N.add, ref S[1802], post_1050);
} } }
} } }
_ = J.SetK(J.Get(world_167, N.docks, ref S[1806]), id_1037, J.O(L81, J.M(J.M(ja_1042, N.clone, ref S[1804]), N.addScaledVector, ref S[1805], out_1043, 6d), out_1043));
} } }
double spH_890 = (ARENA_Y_83 - 2d);
Val spire_891 = (Val)new Three.Mesh((Val)new Three.CylinderGeometry(3.4d, 6.2d, spH_890, 9d, 6d), M_shaders.patchLit_16((Val)new Three.MeshLambertMaterial(J.O(L82, 4866904d, true))));
{ Val pa_1051 = J.Get(J.Get(J.Get(spire_891, N.geometry, ref S[1807]), N.attributes, ref S[1808]), N.position, ref S[1809]);
{ double i_1052 = 0d;
for (; (i_1052 < J.N(J.Get(pa_1051, N.count, ref S[1811]))); i_1052++) { { double y_1053 = J.N(J.M(pa_1051, N.getY, ref S[1812], i_1052));
double k_1054 = (1d + ((fbm_25(((J.N(J.M(pa_1051, N.getX, ref S[1813], i_1052)) * 0.4d) + (y_1053 * 0.3d)), (J.N(J.M(pa_1051, N.getZ, ref S[1814], i_1052)) * 0.4d)) - 0.5d) * 0.5d));
_ = J.M(pa_1051, N.setX, ref S[1815], i_1052, (J.N(J.M(pa_1051, N.getX, ref S[1816], i_1052)) * k_1054));
_ = J.M(pa_1051, N.setZ, ref S[1817], i_1052, (J.N(J.M(pa_1051, N.getZ, ref S[1818], i_1052)) * k_1054));
} } }
_ = J.M(J.Get(spire_891, N.geometry, ref S[1819]), N.computeVertexNormals, ref S[1820]);
}
_ = J.M(J.Get(spire_891, N.position, ref S[1821]), N.set, ref S[1822], J.X(HUSH_77, ref S[1823]), (J.Yn(HUSH_77, ref S[1824]) + (spH_890 / 2d)), J.Z(HUSH_77, ref S[1825]));
_ = J.Set(spire_891, N.castShadow, ref S[1826], true);
_ = J.Set(spire_891, N.receiveShadow, ref S[1827], true);
_ = J.M(scene_868, N.add, ref S[1828], spire_891);
_ = J.M(colliders_152, N.push, ref S[1829], J.O(L69, J.X(HUSH_77, ref S[1830]), J.Z(HUSH_77, ref S[1831]), 6d, (J.Yn(HUSH_77, ref S[1832]) + spH_890)));
Val a_892 = P_145((Val)("home"), 0d, (-18.2d), 0d);
Val b_893 = P_145((Val)("main"), 0d, 50.4d, 0d);
_ = J.M(ramps_153, N.push, ref S[1833], J.O(L80, a_892, b_893, 1.9d));
Val bridge_894 = (Val)new Three.Group();
double len_895 = J.N(J.M(a_892, N.distanceTo, ref S[1834], b_893));
double planks_896 = Math.Floor((len_895 / 0.62d));
Val wood_897 = M_shaders.patchLit_16((Val)new Three.MeshLambertMaterial(J.O(L79, 10120002d)));
Val woodD_898 = M_shaders.patchLit_16((Val)new Three.MeshLambertMaterial(J.O(L79, 7293486d)));
Val plankGeo_899 = (Val)new Three.BoxGeometry(3.4d, 0.16d, 0.5d);
Val pm_900 = (Val)new Three.InstancedMesh(plankGeo_899, wood_897, planks_896);
Val dir_901 = J.M(J.M(J.M(b_893, N.clone, ref S[1835]), N.sub, ref S[1836], a_892), N.normalize, ref S[1837]);
Val q_902 = J.M((Val)new Three.Quaternion(), N.setFromUnitVectors, ref S[1838], (Val)new Three.Vector3(0d, 0d, 1d), dir_901);
{ double i_1055 = 0d;
for (; (i_1055 < planks_896); i_1055++) { { double t_1056 = ((i_1055 + 0.5d) / planks_896);
double sag_1057 = (Lib.Sin((t_1056 * Math.PI)) * 0d);
Val p_1058 = J.M(J.M(a_892, N.clone, ref S[1839]), N.lerp, ref S[1840], b_893, t_1056);
_ = J.Set(p_1058, N.y, ref S[1842], (J.Yn(p_1058, ref S[1841]) + ((-0.08d) - sag_1057)));
_ = J.M(pm_900, N.setMatrixAt, ref S[1843], i_1055, J.M((Val)new Three.Matrix4(), N.compose, ref S[1844], p_1058, J.M(J.M((Val)new Three.Quaternion(), N.copy, ref S[1845], q_902), N.multiply, ref S[1846], J.M((Val)new Three.Quaternion(), N.setFromAxisAngle, ref S[1847], (Val)new Three.Vector3(0d, 1d, 0d), ((J.N(J.C(R_871)) - 0.5d) * 0.08d))), (Val)new Three.Vector3(1d, 1d, 1d)));
} } }
_ = J.Set(pm_900, N.castShadow, ref S[1848], true);
_ = J.Set(pm_900, N.receiveShadow, ref S[1849], true);
_ = J.M(bridge_894, N.add, ref S[1850], pm_900);
Val side_903 = J.M(J.M((Val)new Three.Vector3(), N.crossVectors, ref S[1851], dir_901, (Val)new Three.Vector3(0d, 1d, 0d)), N.normalize, ref S[1852]);
{ Arr t94 = (kept321 ??= J.It(J.A((-1d), 1d))); for (int it94 = 0; it94 < t94.n; it94++) { Val sgn_1059 = t94.a[it94];
{ double posts_1060 = 7d;
{ double i_1062 = 0d;
for (; (i_1062 <= posts_1060); i_1062++) { { Val p_1063 = J.M(J.M(J.M(a_892, N.clone, ref S[1853]), N.lerp, ref S[1854], b_893, (i_1062 / posts_1060)), N.addScaledVector, ref S[1855], side_903, (J.N(sgn_1059) * 1.75d));
Val post_1064 = (Val)new Three.Mesh((Val)new Three.CylinderGeometry(0.11d, 0.13d, 1.5d, 6d), woodD_898);
_ = J.M(J.Get(post_1064, N.position, ref S[1856]), N.copy, ref S[1857], p_1063);
_ = J.Set(J.Tmp(out Val t95, J.Get(post_1064, N.position, ref S[1858])), N.y, ref S[1860], (J.Yn(t95, ref S[1859]) + 0.6d));
_ = J.Set(post_1064, N.castShadow, ref S[1861], true);
_ = J.M(bridge_894, N.add, ref S[1862], post_1064);
if (((i_1062 % 2d) == 0d)) { Val lamp_1065 = (Val)new Three.Mesh((Val)new Three.BoxGeometry(0.26d, 0.32d, 0.26d), (Val)new Three.MeshBasicMaterial(J.O(L79, 16765562d)));
_ = J.M(J.Get(lamp_1065, N.position, ref S[1863]), N.copy, ref S[1864], p_1063);
_ = J.Set(J.Tmp(out Val t96, J.Get(lamp_1065, N.position, ref S[1865])), N.y, ref S[1867], (J.Yn(t96, ref S[1866]) + 1.55d));
_ = J.M(bridge_894, N.add, ref S[1868], lamp_1065);
Val gl_1066 = M_fx.glowSprite_24((Val)(16756816d), 2.2d, 0.85d);
_ = J.M(J.Get(gl_1066, N.position, ref S[1869]), N.copy, ref S[1870], J.Get(lamp_1065, N.position, ref S[1871]));
_ = J.M(bridge_894, N.add, ref S[1872], gl_1066);
}
} } }
Val rope_1061 = (Val)new Three.Mesh((Val)new Three.CylinderGeometry(0.05d, 0.05d, len_895, 5d), woodD_898);
_ = J.M(J.M(J.M(J.Get(rope_1061, N.position, ref S[1873]), N.copy, ref S[1874], a_892), N.lerp, ref S[1875], b_893, 0.5d), N.addScaledVector, ref S[1876], side_903, (J.N(sgn_1059) * 1.75d));
_ = J.Set(J.Tmp(out Val t97, J.Get(rope_1061, N.position, ref S[1877])), N.y, ref S[1879], (J.Yn(t97, ref S[1878]) + 1.2d));
_ = J.M(J.Get(rope_1061, N.quaternion, ref S[1880]), N.setFromUnitVectors, ref S[1881], (Val)new Three.Vector3(0d, 1d, 0d), dir_901);
_ = J.M(bridge_894, N.add, ref S[1882], rope_1061);
} } }
_ = J.M(scene_868, N.add, ref S[1883], bridge_894);
{ Val gate_1067 = (Val)new Three.Group();
Val stoneG_1068 = M_shaders.patchLit_16((Val)new Three.MeshLambertMaterial(J.O(L82, 9078160d, true)));
Val at_1069 = J.M(J.M(b_893, N.clone, ref S[1884]), N.addScaledVector, ref S[1885], dir_901, (-1.2d));
_ = J.M(J.Get(gate_1067, N.position, ref S[1886]), N.copy, ref S[1887], at_1069);
_ = J.M(J.Get(gate_1067, N.quaternion, ref S[1888]), N.copy, ref S[1889], q_902);
{ Arr t98 = (kept322 ??= J.It(J.A((-1d), 1d))); for (int it98 = 0; it98 < t98.n; it98++) { Val sg_1072 = t98.a[it98];
{ Val pil_1073 = (Val)new Three.Mesh((Val)new Three.BoxGeometry(0.9d, 5.6d, 0.9d), stoneG_1068);
_ = J.M(J.Get(pil_1073, N.position, ref S[1890]), N.set, ref S[1891], (J.N(sg_1072) * 2.75d), 2.5d, 0d);
_ = J.Set(pil_1073, N.castShadow, ref S[1892], true);
_ = J.M(gate_1067, N.add, ref S[1893], pil_1073);
Val cap_1074 = (Val)new Three.Mesh((Val)new Three.BoxGeometry(1.2d, 0.4d, 1.2d), stoneG_1068);
_ = J.M(J.Get(cap_1074, N.position, ref S[1894]), N.set, ref S[1895], (J.N(sg_1072) * 2.75d), 5.45d, 0d);
_ = J.M(gate_1067, N.add, ref S[1896], cap_1074);
} } }
Val lintel_1070 = (Val)new Three.Mesh((Val)new Three.BoxGeometry(7d, 0.8d, 1.1d), stoneG_1068);
_ = J.Set(J.Get(lintel_1070, N.position, ref S[1898]), N.y, ref S[1899], 5.9d);
_ = J.Set(lintel_1070, N.castShadow, ref S[1900], true);
_ = J.M(gate_1067, N.add, ref S[1901], lintel_1070);
Val veil_1071 = (Val)new Three.Mesh((Val)new Three.PlaneGeometry(4.7d, 5.6d), (Val)new Three.ShaderMaterial(J.O(L83, true, false, Three.DoubleSide, Three.AdditiveBlending, false, J.O(L84, J.Get(M_shaders.U_3, N.uTime, ref S[1902])), "varying vec2 vUv; void main(){ vUv = uv; gl_Position = projectionMatrix * modelViewMatrix * vec4(position, 1.0); }", "uniform float uTime; varying vec2 vUv;\n        float n(vec2 p){ return sin(p.x * 3.1 + uTime * 0.7) * sin(p.y * 2.3 - uTime * 0.5) + sin((p.x + p.y) * 4.7 + uTime * 0.9) * 0.5; }\n        void main(){ float edge = smoothstep(0.0, 0.18, vUv.x) * smoothstep(1.0, 0.82, vUv.x) * smoothstep(0.0, 0.1, vUv.y) * smoothstep(1.0, 0.75, vUv.y);\n          float m = 0.45 + 0.3 * n(vUv * 3.0) + 0.15 * n(vUv * 7.0 + 3.0); gl_FragColor = vec4(mix(vec3(0.55, 0.65, 0.85), vec3(1.0, 0.92, 0.8), vUv.y) * m * edge * 1.4, 1.0); }")));
_ = J.Set(J.Get(veil_1071, N.position, ref S[1904]), N.y, ref S[1905], 2.75d);
_ = J.Set(veil_1071, N.renderOrder, ref S[1906], 17d);
_ = J.M(gate_1067, N.add, ref S[1907], veil_1071);
_ = J.Set(J.Get(gate_1067, N.userData, ref S[1909]), N.global, ref S[1910], true);
_ = J.M(scene_868, N.add, ref S[1911], gate_1067);
_ = J.Set(world_167, N.veil, ref S[1912], gate_1067);
}
lh_904 = (Val)new Three.Group();
Val lp_905 = P_145((Val)("home"), (-6d), (-3d), (-0.3d));
_ = J.M(J.Get(lh_904, N.position, ref S[1913]), N.copy, ref S[1914], lp_905);
Val white_906 = M_shaders.patchLit_16((Val)new Three.MeshLambertMaterial(J.O(L79, 15985369d)));
Val red_907 = M_shaders.patchLit_16((Val)new Three.MeshLambertMaterial(J.O(L79, 13129021d)));
Val stone_908 = M_shaders.patchLit_16((Val)new Three.MeshLambertMaterial(J.O(L79, 9078160d)));
Val roofM_909 = M_shaders.patchLit_16((Val)new Three.MeshLambertMaterial(J.O(L79, 3360878d)));
Val add_910(Val geo_1075, Val mat_1076, double y_1077, bool sh_1078) { Val m_1079 = (Val)new Three.Mesh(geo_1075, mat_1076);
_ = J.Set(J.Get(m_1079, N.position, ref S[1916]), N.y, ref S[1917], y_1077);
_ = J.Set(m_1079, N.castShadow, ref S[1918], sh_1078);
_ = J.Set(m_1079, N.receiveShadow, ref S[1919], true);
_ = J.M(lh_904, N.add, ref S[1920], m_1079);
return m_1079;
}
_ = add_910((Val)new Three.CylinderGeometry(3.3d, 3.7d, 1.4d, 14d), stone_908, 0.7d, true);
{ double i_1080 = 0d;
for (; (i_1080 < 5d); i_1080++) { { double r0_1081 = (2.9d - (i_1080 * 0.22d));
double r1_1082 = (r0_1081 - 0.22d);
_ = add_910((Val)new Three.CylinderGeometry(r1_1082, r0_1081, 2.6d, 14d), (J.T((i_1080 % 2d)) ? red_907 : white_906), (2.7d + (i_1080 * 2.6d)), true);
} } }
_ = add_910((Val)new Three.CylinderGeometry(2.7d, 2.2d, 0.4d, 14d), stone_908, 14.6d, true);
Val lampMat_911 = (Val)new Three.MeshBasicMaterial(J.O(L79, 3752540d));
_ = J.Set(world_167, N.lampMat, ref S[1921], lampMat_911);
_ = add_910((Val)new Three.CylinderGeometry(1.5d, 1.5d, 2.2d, 10d), lampMat_911, 15.9d, false);
_ = add_910((Val)new Three.ConeGeometry(2.3d, 2.2d, 10d), roofM_909, 18.1d, true);
Val door_912 = add_910((Val)new Three.BoxGeometry(1.3d, 2.3d, 0.3d), M_shaders.patchLit_16((Val)new Three.MeshLambertMaterial(J.O(L79, 5978662d))), 2.2d, true);
_ = J.M(J.Get(door_912, N.position, ref S[1922]), N.set, ref S[1923], (Lib.Sin(0.9d) * 3.05d), 2.2d, (Lib.Cos(0.9d) * 3.05d));
_ = J.Set(J.Get(door_912, N.rotation, ref S[1925]), N.y, ref S[1926], 0.9d);
Val beamMat_913 = (Val)new Three.MeshBasicMaterial(J.O(L85, 16769696d, true, 0.16d, Three.AdditiveBlending, false, Three.DoubleSide, false));
Val beams_914 = (Val)new Three.Group();
_ = J.Set(J.Get(beams_914, N.position, ref S[1928]), N.y, ref S[1929], 15.9d);
_ = J.Set(beams_914, N.visible, ref S[1930], false);
{ Arr t105 = (kept323 ??= J.It(J.A((-1d), 1d))); for (int it105 = 0; it105 < t105.n; it105++) { Val sgn_1083 = t105.a[it105];
{ Val c_1084 = (Val)new Three.Mesh((Val)new Three.ConeGeometry(7d, 90d, 16d, 1d, true), beamMat_913);
_ = J.Set(J.Get(c_1084, N.rotation, ref S[1932]), N.z, ref S[1933], ((J.N(sgn_1083) * Math.PI) / 2d));
_ = J.Set(J.Get(c_1084, N.position, ref S[1935]), N.x, ref S[1936], (J.N(sgn_1083) * 45d));
_ = J.M(beams_914, N.add, ref S[1937], c_1084);
} } }
_ = J.M(lh_904, N.add, ref S[1938], beams_914);
_ = J.Set(world_167, N.beams, ref S[1939], beams_914);
_ = J.Set(world_167, N.lighthouse, ref S[1940], lh_904);
_ = J.M(scene_868, N.add, ref S[1941], lh_904);
_ = J.M(colliders_152, N.push, ref S[1942], J.O(L69, J.X(lp_905, ref S[1943]), J.Z(lp_905, ref S[1944]), 3.9d, 30d));
Val prop_915(string name_1085, string id_1086, double lx_1087, double lz_1088, double s_1089, double ry_1090, double cr_1091) { Val p_1092 = P_145((Val)(id_1086), lx_1087, lz_1088, (-0.05d));
Val o_1093 = placeModel_165(scene_868, J.GetK(assets_869, name_1085), p_1092, s_1089, ry_1090, true);
if (J.T(cr_1091)) { _ = J.M(colliders_152, N.push, ref S[1945], J.O(L69, J.X(p_1092, ref S[1946]), J.Z(p_1092, ref S[1947]), cr_1091, (J.Yn(p_1092, ref S[1948]) + 6d)));
}
return o_1093;
}
_ = prop_915("tent", "home", 7d, (-5d), 5d, (-0.6d), 1.8d);
_ = prop_915("barrel", "home", 2.5d, (-6.5d), 5d, 0d, 0.7d);
_ = prop_915("crate_A_big", "home", 3.6d, (-7.6d), 5d, 0.4d, 0.9d);
_ = prop_915("sack", "home", 4.6d, (-6.2d), 5d, 1d, 0d);
_ = prop_915("flag_blue", "home", (-1.5d), (-16d), 6d, 0d, 0d);
_ = prop_915("building_home_A_blue", "main", 15d, 27d, 7.5d, (-2.2d), 3.4d);
_ = prop_915("building_home_B_blue", "main", 22d, 22d, 7.5d, 2.6d, 3.4d);
_ = prop_915("building_well_blue", "main", 13d, 19d, 6d, 0d, 1.6d);
_ = prop_915("building_destroyed", "main", 23d, 31d, 7d, 1.1d, 3d);
_ = prop_915("wheelbarrow", "main", 10d, 24d, 5d, 2d, 0d);
_ = prop_915("crate_A_big", "main", 18d, 22d, 5d, 0.3d, 0.9d);
_ = prop_915("barrel", "main", 19.5d, 23d, 5d, 0d, 0.7d);
wm_916 = prop_915("building_windmill_blue", "main", (-14d), 30d, 9d, 0.5d, 3.2d);
_ = J.Set(world_167, N.windmill, ref S[1949], wm_916);
_ = J.Set(J.Get(wm_916, N.userData, ref S[1951]), N.blades, ref S[1952], J.A());
_ = J.M(wm_916, N.traverse, ref S[1953], J.F1((_203, o_1094) => { if (J.T(J.M(Lib.Regex("fan", "i"), N.test, ref S[1954], J.Get(o_1094, N.name, ref S[1955])))) { _ = J.M(J.Get(J.Get(wm_916, N.userData, ref S[1956]), N.blades, ref S[1957]), N.push, ref S[1958], o_1094);
}
return default(Val);
}));
{ double i_1095 = 0d;
for (; (i_1095 < 16d); i_1095++) { { Val c_1096 = J.M(J.GetK(assets_869, (J.T((i_1095 % 2d)) ? "cloud_big" : "cloud_small")), N.clone, ref S[1959], true);
_ = J.M(c_1096, N.traverse, ref S[1960], J.F1((_204, o_1099) => { if (J.T(J.Get(o_1099, N.isMesh, ref S[1961]))) { _ = J.Set(o_1099, N.material, ref S[1962], M_shaders.patchLit_16((Val)new Three.MeshLambertMaterial(J.O(L86, 16777215d, 5593702d))));
}
return default(Val);
}));
double a_1097 = (J.N(J.C(R_871)) * 6.28d);
double d_1098 = (180d + (J.N(J.C(R_871)) * 280d));
_ = J.M(J.Get(c_1096, N.position, ref S[1963]), N.set, ref S[1964], (Lib.Cos(a_1097) * d_1098), (8d + (J.N(J.C(R_871)) * 70d)), ((-60d) + (Lib.Sin(a_1097) * d_1098)));
_ = J.M(J.Get(c_1096, N.scale, ref S[1965]), N.setScalar, ref S[1966], (16d + (J.N(J.C(R_871)) * 22d)));
_ = J.Set(J.Get(c_1096, N.rotation, ref S[1968]), N.y, ref S[1969], (J.N(J.C(R_871)) * 6d));
_ = J.Set(J.Get(c_1096, N.userData, ref S[1971]), N.speed, ref S[1972], (0.4d + (J.N(J.C(R_871)) * 0.8d)));
_ = J.M(scene_868, N.add, ref S[1973], c_1096);
_ = J.M(J.Get(world_167, N.decoClouds, ref S[1974]), N.push, ref S[1975], c_1096);
} } }
return default(Val);
}
public static Val updateWorld_176(double dt_1100, double t_1101, Val pos_1102) { { Arr t111 = J.It(J.Get(world_167, N.decoClouds, ref S[1976])); for (int it111 = 0; it111 < t111.n; it111++) { Val c_1103 = t111.a[it111];
{ _ = J.Set(J.Tmp(out Val t112, J.Get(c_1103, N.position, ref S[1977])), N.x, ref S[1981], (J.Xn(t112, ref S[1978]) + (J.Gn(J.Get(c_1103, N.userData, ref S[1979]), N.speed, ref S[1980]) * dt_1100)));
if ((J.Xn(J.Get(c_1103, N.position, ref S[1984]), ref S[1985]) > 400d)) { _ = J.Set(J.Get(c_1103, N.position, ref S[1987]), N.x, ref S[1988], (-400d));
}
if (((double)(J.I(J.N((J.T(out Val t114, J.Get(world_167, N.tick, ref S[1989])) ? t114 : (Val)(0d)))) & J.I(15d)) == 0d)) { _ = J.Set(c_1103, N.visible, ref S[2007], !J.T(J.M(ISLANDS_127, N.some, ref S[1990], J.F1((_206, isl_1104) => (Val)((Lib.Hypot((J.Xn(J.Get(c_1103, N.position, ref S[1999]), ref S[2000]) - J.Gn(isl_1104, N.cx, ref S[2001])), (J.Zn(J.Get(c_1103, N.position, ref S[2002]), ref S[2003]) - J.Gn(isl_1104, N.cz, ref S[2004]))) < ((J.N(J.Get(isl_1104, N.R, ref S[2005])) * J.N((J.T(out Val t116, J.Get(isl_1104, N.S, ref S[2006])) ? t116 : (Val)(1d)))) + 55d)))))));
}
} } }
if (((double)(J.I(J.N(J.Set(world_167, N.tick, ref S[2009], J.Add((J.T(out Val t117, J.Get(world_167, N.tick, ref S[2008])) ? t117 : (Val)(0d)), (Val)(1d))))) & J.I(63d)) == 0d)) { _ = mowFar_174(pos_1102);
}
{ Arr t118 = J.It(J.Get(world_167, N.grassMeshes, ref S[2010])); for (int it118 = 0; it118 < t118.n; it118++) { Val gm_1105 = t118.a[it118];
{ _ = J.Set(gm_1105, N.visible, ref S[2027], (Lib.Hypot((J.Xn(pos_1102, ref S[2019]) - J.Xn(J.Get(gm_1105, N.userData, ref S[2020]), ref S[2021])), (J.Zn(pos_1102, ref S[2022]) - J.Zn(J.Get(gm_1105, N.userData, ref S[2023]), ref S[2024]))) < J.N(J.Add(J.Get(J.Get(gm_1105, N.userData, ref S[2025]), N.R, ref S[2026]), (Val)(120d)))));
if (J.T(J.Get(gm_1105, N.visible, ref S[2028]))) { _ = M_shaders.thinGrass_34(gm_1105, pos_1102);
}
} } }
if (((double)(J.I(J.N(J.Get(world_167, N.tick, ref S[2029]))) & J.I(7d)) == 0d)) { _ = M_flora.thinTrees_23(pos_1102);
}
_ = J.Set(J.Get(world_167, N.lake, ref S[2033]), N.visible, ref S[2034], (J.N(J.Get(LAKE_85, N.level, ref S[2032])) > (-8d)));
_ = J.Set(J.Get(J.Get(world_167, N.lake, ref S[2039]), N.position, ref S[2040]), N.y, ref S[2041], J.Add(J.Y(MIST_76, ref S[2037]), J.Get(LAKE_85, N.level, ref S[2038])));
if (J.T(J.Get(J.Get(world_167, N.beams, ref S[2042]), N.visible, ref S[2043]))) { if (J.T(J.Get(world_167, N.beamLock, ref S[2044]))) { _ = J.Set(J.Tmp(out Val t121, J.Get(J.Get(world_167, N.beams, ref S[2045]), N.rotation, ref S[2046])), N.y, ref S[2054], (J.Yn(t121, ref S[2047]) + (Lib.Atan2(Lib.Sin((-J.Yn(J.Get(J.Get(world_167, N.beams, ref S[2048]), N.rotation, ref S[2049]), ref S[2050]))), Lib.Cos((-J.Yn(J.Get(J.Get(world_167, N.beams, ref S[2051]), N.rotation, ref S[2052]), ref S[2053])))) * Lib.Min(1d, dt_1100))));
} else { _ = J.Set(J.Tmp(out Val t122, J.Get(J.Get(world_167, N.beams, ref S[2055]), N.rotation, ref S[2056])), N.y, ref S[2058], (J.Yn(t122, ref S[2057]) + (dt_1100 * 0.5d)));
}
}
return default(Val);
}
}
}
