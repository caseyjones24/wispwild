// Written by unity/tools/translate from src/world.js. Do not edit: change the browser game and run the tool again.
#pragma warning disable
using System;
using Unity.IL2CPP.CompilerServices;

namespace Wisp.Js {
[Il2CppSetOption(Option.NullChecks, false), Il2CppSetOption(Option.ArrayBoundsChecks, false)]
public static class M_world {
static readonly Site[] S = new Site[2078];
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
static readonly Lit L65 = new Lit(N.y, N.depth, N.x, N.z);
static readonly Lit L66 = new Lit(N.color, N.grow);
static readonly Lit L67 = new Lit(N.NR, N.NS, N.y, N.col, N.grow);
static readonly Lit L68 = new Lit(N.vertexColors);
static readonly Lit L69 = new Lit(N.vertexColors, N.flatShading);
static readonly Lit L70 = new Lit(N.x, N.z, N.r, N.top);
static readonly Lit L71 = new Lit(N.x, N.z, N.R, N.isle, N.thin);
static readonly Lit L72 = new Lit(N.isl, N.grp, N.w, N.done);
static readonly Lit L73 = new Lit(N.id, N.cx, N.cy, N.cz, N.R, N.depth, N.seed, N.wob, N.grass, N.paths, N.h);
static readonly Lit L74 = new Lit(N.a, N.b, N.rocks);
static readonly Lit L75 = new Lit(N.x, N.z, N.r, N.top, N.cr);
static readonly Lit L76 = new Lit(N.x, N.z, N.r, N.top, N.cr, N.ctop);
static readonly Lit L77 = new Lit(N.isl, N.S, N.w, N.R, N.n, N.count, N.blades);
static readonly Lit L78 = new Lit(N.p, N.lv, N.c);
static readonly Lit L79 = new Lit(N.emissive, N.vertexColors, N.side);
static readonly Lit L80 = new Lit(N.color);
static readonly Lit L81 = new Lit(N.a, N.b, N.w);
static readonly Lit L82 = new Lit(N.pos, N.@out);
static readonly Lit L83 = new Lit(N.color, N.flatShading);
static readonly Lit L84 = new Lit(N.transparent, N.depthWrite, N.side, N.blending, N.fog, N.uniforms, N.vertexShader, N.fragmentShader);
static readonly Lit L85 = new Lit(N.uTime);
static readonly Lit L86 = new Lit(N.color, N.transparent, N.opacity, N.blending, N.depthWrite, N.side, N.fog);
static readonly Lit L87 = new Lit(N.color, N.emissive);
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
public static Val LANES_151;
public static Val colliders_153;
public static Val ramps_154;
public static Val PAL_157;
public static Val tmpC_159;
public static Val FOREST_161;
public static Val GROUND_OF_162;
public static Val FULL_163;
public static Val world_168;
public static Val FA_169;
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
static Arr kept324;
static Arr kept325;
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
static Val P_146_c; public static Val P_146_v { get { if (!J.NN(P_146_c)) P_146_c = J.F4((_, a0, a1, a2, a3) => P_146(a0, J.N(a1), J.N(a2), (J.Def(a3) ? J.N(a3) : 0d))); return P_146_c; } }
static Val worldKey_171_c; public static Val worldKey_171_v { get { if (!J.NN(worldKey_171_c)) worldKey_171_c = J.F1((_, a0) => worldKey_171(a0)); return worldKey_171_c; } }
internal static bool begun;
// As before the first start: nothing of the last one is held on to.
public static void Again() { begun = false; HX_20 = default(Val); HZ_21 = default(Val); HV_22 = default(Val); SC_28 = default(double); MAIN_29 = default(Val); CINDER_30 = default(Val); CSPOUT_31 = default(Val); CRAFT_32 = default(Val); CHOLLOW_33 = default(Val); CINDER_ISLES_34 = default(Val); RIME_35 = default(Val); CLOCK_36 = default(Val); BLOOM_38 = default(Val); BMESAS_39 = default(Val); MOON_40 = default(Val); MOON_ISLETS_41 = default(Val); SPIRE_42 = default(Val); DUNE_43 = default(Val); DPITS_44 = default(Val); STORM_45 = default(Val); ROLL_46 = default(Val); RING_47 = default(Val); YEAR_48 = default(Val); TIND_49 = default(Val); WOOL_50 = default(Val); TRUN_51 = default(Val); LODE_52 = default(Val); SWAY_53 = default(Val); GLISS_54 = default(Val); MUM_55 = default(Val); SPAN_56 = default(Val); SLIP_57 = default(Val); WEIR_58 = default(Val); TEE_59 = default(Val); BUB_60 = default(Val); CAP_61 = default(Val); ECHO_62 = default(Val); PRISM_63 = default(Val); SOLO_64 = default(Val); SUN_65 = default(Val); SCOURTS_66 = default(Val); TIDE_67 = default(Val); TSHRINES_68 = default(Val); TBARS_69 = default(Val); TSEA_70 = default(Val); CTOWERS_71 = default(Val); CPIVOT_72 = default(Val); RLAKE_73 = default(Val); RMESA_74 = default(Val); RSPIRE_75 = default(Val); MIST_76 = default(Val); HUSH_77 = default(Val); GALE_78 = default(Val); DUSK_79 = default(Val); CRESTS_80 = default(Val); HUSH_TIERS_81 = default(Val); ARENA_R_82 = default(double); ARENA_Y_83 = default(double); POND_84 = default(Val); LAKE_85 = default(Val); WATERS_86 = default(Val); YR_87 = default(Val); TF_90 = default(Val); WF_91 = default(Val); WO_92 = default(Val); TR_94 = default(Val); LD_95 = default(Val); SD_97 = default(Val); MF_99 = default(Val); MUM_BARE_100 = default(Val); GL_103 = default(Val); glissRects_104 = default(Val); SP_109 = default(Val); SW_111 = default(Val); WICK_116 = default(Val); REED_119 = default(Val); DOWN_121 = default(Val); HOLL_123 = default(Val); FAIR_125 = default(Val); ISLANDS_127 = default(Val); ROADS_128 = default(Val); byId_129 = default(Val); REGION_130 = default(Val); LEVELS_132 = default(Val); CELL_139 = default(double); NONE_140 = default(Val); near_141 = default(Val); LANES_151 = default(Val); colliders_153 = default(Val); ramps_154 = default(Val); PAL_157 = default(Val); tmpC_159 = default(Val); FOREST_161 = default(Val); GROUND_OF_162 = default(Val); FULL_163 = default(Val); world_168 = default(Val); FA_169 = default(Val); }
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
HUSH_TIERS_81 = J.M(J.A(200d, 164d, 128d, 92d), N.map, ref S[1], J.F2((_1, deg_209, k_210) => J.O(L8, ("h" + J.S(J.Add(k_210, (Val)(1d)))), (Lib.Cos(((J.N(deg_209) * Math.PI) / 180d)) * 30d), (Lib.Sin(((J.N(deg_209) * Math.PI) / 180d)) * 30d), (6.5d * J.N(J.Add(k_210, (Val)(1d)))), 7.5d)));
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
{ Val L_278 = J.Get(GL_103, N.light, ref S[4]);
Val y_279 = J.Get(GL_103, N.@base, ref S[5]);
_ = Lib.Object_assign(J.Get(GL_103, N.rinks, ref S[6]), J.O(L33, J.O(L34, (J.Xn(L_278, ref S[7]) - 10.5d), (J.Zn(L_278, ref S[8]) + 2d), y_279, J.A("......P", ".......", "ooooooo", ".......", "#...B..", ".......", ".......")), J.O(L34, (J.Xn(L_278, ref S[9]) - 10.5d), (J.Zn(L_278, ref S[10]) - 25d), J.Add(y_279, J.Get(L_278, N.F1, ref S[11])), J.A("..B#...", ".......", "#...#..", "..#....", "...#...", ".......", ".......")), J.O(L34, (J.Xn(L_278, ref S[12]) - 10.5d), (J.Zn(L_278, ref S[13]) + 5d), J.Add(y_279, J.Get(L_278, N.F2, ref S[14])), J.A(".....B.", ".......", "...P...", "..#.#..", "P...#.B", ".......", "......."))));
}
glissRects_104 = (Val)J.O0();
SP_109 = J.O(L35, 1.5d, J.O(L12, 28d, (-2d), 8d, 14d), J.O(L12, (-22d), 4d, 12d, 8d), J.O(L12, (-10d), (-24d), 3.2d, 8d), J.O(L1, 12d, 22d), J.O(L1, (-20d), 24d), J.A(J.A(0d, 36d, 8d), J.A(12d, 22d, 6d), J.A((-10d), (-24d), 19d), J.A((-20d), 24d, 10d), J.A(4d, 6d, 6d), J.A(0d, (-40d), 6d)));
SW_111 = J.O(L36, 1.5d, J.O(L1, 26d, (-4d)), J.O(L1, (-20d), (-16d)), J.O(L1, (-12d), 22d), J.A(J.A(26d, (-4d), 13d), J.A((-20d), (-16d), 11d), J.A(0d, (-36d), 8d), J.A((-36d), 0d, 8d), J.A((-12d), 22d, 6d)));
WICK_116 = J.O(L37, 4d, 12d, (-385d), 104d, J.O(L1, (-52d), (-46d)), J.O(L12, 58d, (-40d), 17d, 17d), J.O(L1, 0d, (-4d)), J.O(L1, 0d, 78d), J.O(L1, 46d, 22d), "main", J.A(J.A((-52d), 26d, 26d, 17d, 0.3d), J.A(30d, 56d, 21d, 12d, (-0.4d)), J.A((-20d), 62d, 13d, 9d, 0.2d)), J.A(J.A(8d, 40d), J.A(44d, 38d), J.A(78d, 16d), J.A(84d, (-18d)), J.A(44d, (-70d)), J.A(8d, (-82d)), J.A((-28d), (-76d)), J.A((-78d), (-34d)), J.A((-86d), 6d), J.A((-76d), 44d), J.A((-34d), 50d)));
REED_119 = J.O(L38, 500d, 0d, 20d, 152d, J.O(L12, (-114d), 0d, 27d, 2.6d), J.O(L12, 74d, (-74d), 13d, 8d), J.O(L12, 56d, 64d, 5.2d, 25d), J.A(J.A((-22d), (-60d), 10d, 2.4d), J.A(8d, 40d, 11d, 2.8d), J.A(106d, 4d, 11d, 4.5d), J.A((-46d), 90d, 10d, 2.2d), J.A((-72d), (-92d), 9d, 3d), J.A(18d, (-116d), 9d, 2.6d), J.A(112d, 74d, 8d, 2.2d), J.A(56d, 64d, 9d, 1.4d), J.A(16d, 116d, 8d, 2d)));
DOWN_121 = J.O(L39, (-474d), 4d, 60d, 160d, J.O(L3, 124d, 0d, 20d), J.O(L1, (-10d), (-6d)), J.O(L3, (-74d), 62d, 40d));
HOLL_123 = J.O(L40, 20d, (-2d), 432d, 112d, 4.4d, J.O(L12, 0d, (-80d), 24d, 7.4d), J.O(L12, 0d, 34d, 11d, 0.9d), J.A(J.A((-44d), (-18d), 8d, 6.2d), J.A(38d, (-10d), 7d, 5.9d), J.A((-36d), 52d, 8d, 6.2d), J.A(46d, 50d, 8d, 6.3d), J.A(4d, (-30d), 6d, 5.7d)));
FAIR_125 = J.O(L41, 300d, 8d, (-430d), 92d);
ISLANDS_127 = (Val)J.A0().Add(J.O(L42, "home", 0d, 0d, 0d, 19d, 16d, 1d, 0.07d, 1d, J.F2((_2, x_390, z_391) => (Val)((((fbm_25(((J.N(x_390) * 0.09d) + 3d), (J.N(z_391) * 0.09d)) - 0.5d) * 0.9d) + (1.5d * g_26(J.N(J.Add(x_390, (Val)(6d))), J.N(J.Add(z_391, (Val)(3d))), 5d))))), J.A(J.A(J.A(4d, 9d), J.A(1d, 2d), J.A(0d, (-8d)), J.A(0d, (-19d))), J.A(J.A(1d, 2d), J.A((-4d), (-1d)))))).Add(J.O(L42, "keep", 5d, 0.1d, 25d, 8.5d, 9d, 5d, 0.06d, 1d, J.F2((_3, x_392, z_393) => (Val)((0.3d * g_26(J.N(x_392), J.N(z_393), 5d)))), J.A(J.A(J.A(0d, (-8.5d)), J.A(0d, 0d))))).Add(J.O(L43, "main", SC_28, J.X(MAIN_29, ref S[15]), J.Y(MAIN_29, ref S[16]), J.Z(MAIN_29, ref S[17]), 52d, 34d, 2d, 0.09d, 1d, J.F2((_4, x_394, z_395) => (Val)((((((((fbm_25(((J.N(x_394) * 0.045d) + 10d), ((J.N(z_395) * 0.045d) + 3d)) - 0.5d) * 2.2d) + (13d * g_26(J.N(J.Add(x_394, (Val)(26d))), J.N(J.Add(z_395, (Val)(8d))), 11d))) + (2.4d * sstep_27(13d, 8d, Lib.Hypot(J.N(x_394), J.N(z_395))))) - (3.2d * g_26((J.N(x_394) - 24d), (J.N(z_395) - 12d), 7d))) + (4d * g_26((J.N(x_394) - 22d), J.N(J.Add(z_395, (Val)(30d))), 9d))) + (3d * g_26(J.N(J.Add(x_394, (Val)(4d))), J.N(J.Add(z_395, (Val)(40d))), 10d))))), J.A(J.A(J.A(0d, 52d), J.A(2d, 40d), J.A(5d, 30d), J.A(2d, 16d), J.A(0d, 8d)), J.A(J.A(2d, 16d), J.A((-10d), 10d), J.A((-18d), 2d), J.A((-24d), (-6d))), J.A(J.A(0d, (-8d)), J.A(2d, (-22d)), J.A((-2d), (-36d))), J.A(J.A(4d, (-6d)), J.A(14d, (-18d)), J.A(20d, (-27d))), J.A(J.A(5d, 30d), J.A(13d, 26d))))).Add(J.O(L42, "perch", ((J.Xn(MAIN_29, ref S[18]) - (26d * SC_28)) - 38d), 9d, ((J.Zn(MAIN_29, ref S[19]) - (8d * SC_28)) - 2d), 8d, 9d, 3d, 0.1d, 1d, J.F2((_5, x_396, z_397) => (Val)((((fbm_25((J.N(x_396) * 0.2d), (J.N(z_397) * 0.2d)) - 0.5d) * 0.6d) + (0.8d * g_26(J.N(x_396), J.N(z_397), 3d))))), J.A())).Add(J.O(L42, "step1", ((J.Xn(MAIN_29, ref S[20]) + (30d * SC_28)) + 3d), 8.4d, ((J.Zn(MAIN_29, ref S[21]) + (24d * SC_28)) - 2d), 2.7d, 3.5d, 4d, 0.12d, 0d, J.F0((_6) => (Val)(0d)), J.A())).Add(J.O(L42, "step2", ((J.Xn(MAIN_29, ref S[22]) + (30d * SC_28)) + 7d), 11.1d, ((J.Zn(MAIN_29, ref S[23]) + (24d * SC_28)) - 9d), 2.7d, 3.5d, 5d, 0.12d, 0d, J.F0((_7) => (Val)(0d)), J.A())).Add(J.O(L42, "crown", ((J.Xn(MAIN_29, ref S[24]) + (30d * SC_28)) + 1d), 13.6d, ((J.Zn(MAIN_29, ref S[25]) + (24d * SC_28)) - 16d), 6d, 7d, 6d, 0.1d, 1d, J.F2((_8, x_398, z_399) => (Val)((0.7d * g_26(J.N(x_398), J.N(z_399), 2.5d)))), J.A())).Add(J.O(L43, "mist", SC_28, J.X(MIST_76, ref S[26]), J.Y(MIST_76, ref S[27]), J.Z(MIST_76, ref S[28]), 44d, 30d, 7d, 0.09d, 1d, J.F2((_9, x_400, z_401) => { double d_402 = Lib.Hypot(J.N(x_400), J.N(z_401));
return (Val)(((((((fbm_25(((J.N(x_400) * 0.05d) + 30d), ((J.N(z_401) * 0.05d) + 8d)) - 0.5d) * 2d) - (7.5d * sstep_27(19d, 12d, d_402))) + (8.3d * sstep_27(6.5d, 3.2d, d_402))) + (5d * g_26((J.N(x_400) - 24d), J.N(J.Add(z_401, (Val)(22d))), 8d))) + (3.5d * g_26(J.N(J.Add(x_400, (Val)(20d))), (J.N(z_401) - 26d), 9d))));
}), J.A(J.A(J.A((-44d), 0d), J.A((-32d), 2d), J.A((-24d), 5d)), J.A(J.A((-24d), 5d), J.A((-20d), 17d), J.A((-6d), 26d), J.A(4d, 28d)), J.A(J.A((-24d), 5d), J.A((-22d), (-10d)), J.A((-12d), (-24d)), J.A(0d, (-30d)), J.A(14d, (-27d)))))).Add(J.O(L43, "hush", SC_28, J.X(HUSH_77, ref S[29]), J.Y(HUSH_77, ref S[30]), J.Z(HUSH_77, ref S[31]), 34d, 26d, 9d, 0.08d, 1d, J.F2((_10, x_403, z_404) => (Val)((((fbm_25(((J.N(x_403) * 0.06d) + 50d), ((J.N(z_404) * 0.06d) + 9d)) - 0.5d) * 1.6d) + (1.4d * sstep_27(10d, 5d, Lib.Hypot(J.N(x_403), J.N(z_404))))))), J.A(J.A(J.A((-34d), 0d), J.A((-24d), 0d), J.A((-15d), (-2d)))))).AddAll(J.M(HUSH_TIERS_81, N.map, ref S[32], J.F2((_11, t_405, k_406) => J.O(L42, J.Get(t_405, N.id, ref S[33]), (J.Xn(HUSH_77, ref S[34]) + J.Gn(t_405, N.lx, ref S[35])), (J.Yn(HUSH_77, ref S[36]) + J.Yn(t_405, ref S[37])), (J.Zn(HUSH_77, ref S[38]) + J.Gn(t_405, N.lz, ref S[39])), J.Get(t_405, N.R, ref S[40]), 6d, J.Add((Val)(30d), k_406), 0.09d, 1d, J.F2((_12, x_407, z_408) => (Val)((0.4d * g_26(J.N(x_407), J.N(z_408), 3d)))), J.A())))).Add(J.O(L43, "arena", SC_28, J.X(HUSH_77, ref S[41]), (J.Yn(HUSH_77, ref S[42]) + ARENA_Y_83), J.Z(HUSH_77, ref S[43]), 15d, 9d, 15d, 0.04d, 1d, J.F2((_13, x_409, z_410) => (Val)(((fbm_25((J.N(x_409) * 0.2d), (J.N(z_410) * 0.2d)) - 0.5d) * 0.3d))), J.A())).Add(J.O(L43, "gale", SC_28, J.X(GALE_78, ref S[44]), J.Y(GALE_78, ref S[45]), J.Z(GALE_78, ref S[46]), 40d, 30d, 16d, 0.09d, 1d, J.F2((_14, x_411, z_412) => (Val)(((((fbm_25(((J.N(x_411) * 0.05d) + 70d), ((J.N(z_412) * 0.05d) + 4d)) - 0.5d) * 2.6d) + (4.5d * g_26(J.N(J.Add(x_411, (Val)(24d))), (J.N(z_412) - 14d), 11d))) + (2d * sstep_27(11d, 7d, Lib.Hypot(J.N(x_411), J.N(z_412))))))), J.A(J.A(J.A(40d, 0d), J.A(26d, 0d), J.A(10d, 0d)), J.A(J.A(10d, 0d), J.A((-4d), (-6d)), J.A((-7d), (-9d))), J.A(J.A(10d, 0d), J.A(14d, 9d), J.A(15d, 15d)), J.A(J.A(14d, 9d), J.A(24d, 8d))))).AddAll(J.M(CRESTS_80, N.map, ref S[47], J.F2((_15, c_413, k_414) => J.O(L42, J.Get(c_413, N.id, ref S[48]), (J.Xn(GALE_78, ref S[49]) + J.Gn(c_413, N.lx, ref S[50])), (J.Yn(GALE_78, ref S[51]) + J.Yn(c_413, ref S[52])), (J.Zn(GALE_78, ref S[53]) + J.Gn(c_413, N.lz, ref S[54])), J.Get(c_413, N.R, ref S[55]), 6d, J.Add((Val)(40d), k_414), 0.09d, 1d, J.F2((_16, x_415, z_416) => (Val)((0.4d * g_26(J.N(x_415), J.N(z_416), 3d)))), J.A())))).Add(J.O(L43, "dusk", SC_28, J.X(DUSK_79, ref S[56]), J.Y(DUSK_79, ref S[57]), J.Z(DUSK_79, ref S[58]), 42d, 28d, 17d, 0.09d, 1d, J.F2((_17, x_417, z_418) => (Val)((((fbm_25(((J.N(x_417) * 0.06d) + 90d), ((J.N(z_418) * 0.06d) + 2d)) - 0.5d) * 1.8d) + (2.6d * g_26(J.N(x_417), (J.N(z_418) - 33d), 8d))))), J.A(J.A(J.A(0d, (-42d)), J.A(0d, (-31d)), J.A(0d, (-19d)), J.A(0d, (-6d))), J.A(J.A(0d, (-19d)), J.A((-10d), (-12d)), J.A((-18d), (-9d)), J.A((-26d), (-6d))), J.A(J.A(0d, (-19d)), J.A(9d, (-10d)), J.A(17d, (-4d)), J.A(26d, 2d)), J.A(J.A(0d, (-6d)), J.A((-4d), 14d), J.A(2d, 24d), J.A(0d, 33d))))).Add(J.O(L44, "cinder", SC_28, J.X(CINDER_30, ref S[59]), J.Y(CINDER_30, ref S[60]), J.Z(CINDER_30, ref S[61]), 44d, 34d, 61d, 0.1d, 0d, "cinder", J.F2((_18, x_419, z_420) => (Val)(((((((fbm_25(((J.N(x_419) * 0.06d) + 11d), ((J.N(z_420) * 0.06d) + 5d)) - 0.5d) * 2.4d) + (3d * sstep_27(13d, 6d, Lib.Hypot(J.N(x_419), J.N(z_420))))) + (9d * g_26(J.N(J.Add(x_419, (Val)(30d))), J.N(J.Add(z_420, (Val)(22d))), 7d))) + (6d * g_26((J.N(x_419) - 33d), J.N(J.Add(z_420, (Val)(18d))), 6d))) + (2.5d * g_26((J.N(x_419) - 18d), (J.N(z_420) - 26d), 8d))))), J.A(J.A(J.A(0d, 44d), J.A(0d, 30d), J.A(2d, 18d), J.A(0d, 8d)), J.A(J.A(0d, 8d), J.A((-14d), (-6d)), J.A((-26d), (-14d))), J.A(J.A(0d, 8d), J.A(14d, (-6d)), J.A(26d, (-14d))), J.A(J.A(0d, 8d), J.A(0d, (-20d)), J.A(0d, (-32d)))))).Add(J.O(L44, "rime", SC_28, J.X(RIME_35, ref S[62]), J.Y(RIME_35, ref S[63]), J.Z(RIME_35, ref S[64]), 46d, 34d, 71d, 0.08d, 0d, "rime", J.F2((_19, x_421, z_422) => { double dl_423 = Lib.Hypot((J.N(x_421) - J.Xn(RLAKE_73, ref S[65])), (J.N(z_422) - J.Zn(RLAKE_73, ref S[66])));
return (Val)(((((((((fbm_25(((J.N(x_421) * 0.06d) + 51d), ((J.N(z_422) * 0.06d) + 3d)) - 0.5d) * 1.8d) + (2d * sstep_27(11d, 5d, Lib.Hypot(J.N(x_421), J.N(z_422))))) - (4.2d * sstep_27((J.Gn(RLAKE_73, N.r, ref S[67]) + 2d), (J.Gn(RLAKE_73, N.r, ref S[68]) - 1d), dl_423))) + (4.2d * sstep_27(J.N(J.Add(J.Get(RLAKE_73, N.isle, ref S[69]), (Val)(1.5d))), (J.N(J.Get(RLAKE_73, N.isle, ref S[70])) - 0.5d), dl_423))) + (4d * g_26(J.N(J.Add(x_421, (Val)(22d))), J.N(J.Add(z_422, (Val)(30d))), 7d))) + (3.5d * g_26((J.N(x_421) - 24d), (J.N(z_422) - 30d), 8d))) + (2.5d * g_26(J.N(J.Add(x_421, (Val)(34d))), (J.N(z_422) - 24d), 6d))));
}), J.A(J.A(J.A(0d, 46d), J.A(0d, 30d), J.A(0d, 8d)), J.A(J.A(0d, (-6d)), J.A(0d, (-24d)), J.A(0d, (-40d))), J.A(J.A((-6d), 2d), J.A((-18d), (-2d))), J.A(J.A(6d, 2d), J.A(12d, 2d)), J.A(J.A(0d, 22d), J.A((-12d), 20d))))).Add(J.O(L45, "clock", SC_28, J.X(CLOCK_36, ref S[71]), J.Y(CLOCK_36, ref S[72]), J.Z(CLOCK_36, ref S[73]), 40d, 34d, 81d, 0.08d, 1d, 0.62d, "clock", J.F2((_20, x_424, z_425) => (Val)((((((fbm_25(((J.N(x_424) * 0.07d) + 61d), ((J.N(z_425) * 0.07d) + 9d)) - 0.5d) * 1.6d) + (1.6d * sstep_27(10d, 5d, Lib.Hypot(J.N(x_424), J.N(z_425))))) + (3d * g_26(J.N(J.Add(x_424, (Val)(20d))), (J.N(z_425) - 26d), 6d))) + (2.5d * g_26((J.N(x_424) - 26d), (J.N(z_425) - 22d), 5d))))), J.A(J.A(J.A(0d, 40d), J.A(0d, 24d), J.A(0d, 7d)), J.A(J.A((-6d), 0d), J.A((-18d), (-2d))), J.A(J.A(6d, 0d), J.A(18d, (-2d))), J.A(J.A(0d, (-7d)), J.A(0d, (-26d)))))).Add(J.O(L44, "tide", SC_28, J.X(TIDE_67, ref S[74]), J.Y(TIDE_67, ref S[75]), J.Z(TIDE_67, ref S[76]), 44d, 30d, 91d, 0.04d, 0d, "tide", J.F2((_21, x_426, z_427) => { double r_428 = Lib.Hypot(J.N(x_426), J.N(z_427));
double bar_429 = 0d;
{ Arr t1 = J.It(TBARS_69); for (int it1 = 0; it1 < t1.n; it1++) { Val b_432 = t1.a[it1];
{ { double k_433 = 1d;
for (; (k_433 < J.Len(b_432)); k_433++) { { _ = (bar_429 = Lib.Max(bar_429, (1d - sstep_27(1.2d, 2.6d, tseg_37(J.N(x_426), J.N(z_427), J.At(b_432, (k_433 - 1d)), J.At(b_432, k_433))))));
} } }
} } }
double cw_430 = (1d - sstep_27(1.4d, 2.6d, tseg_37(J.N(x_426), J.N(z_427), J.A(0d, 40d), J.A(0d, 11d))));
double rock_431 = 0d;
{ Arr t2 = J.It(TSHRINES_68); for (int it2 = 0; it2 < t2.n; it2++) { Val t_434 = t2.a[it2];
{ _ = (rock_431 = Lib.Max(rock_431, sstep_27(5.5d, 3.4d, Lib.Hypot((J.N(x_426) - J.Xn(t_434, ref S[77])), (J.N(z_427) - J.Zn(t_434, ref S[78]))))));
} } }
return (Val)(Lib.Max(Lib.Max(Lib.Max(J.N(J.Add(J.Add(J.Add(J.Get(TSEA_70, N.bed, ref S[79]), (Val)(((fbm_25(((J.N(x_426) * 0.08d) + 7d), ((J.N(z_427) * 0.08d) + 3d)) - 0.5d) * 0.6d))), (Val)((6.2d * sstep_27(13d, 7d, r_428)))), (Val)((6.6d * sstep_27(32d, 36d, r_428))))), J.N(J.Add(J.Add(J.Get(TSEA_70, N.bed, ref S[80]), (Val)((2.4d * bar_429))), (Val)(((fbm_25((J.N(x_426) * 0.3d), (J.N(z_427) * 0.3d)) - 0.5d) * 0.2d))))), J.N(J.Add(J.Get(TSEA_70, N.bed, ref S[81]), (Val)((5.2d * cw_430))))), J.N(J.Add(J.Get(TSEA_70, N.bed, ref S[82]), (Val)((7.4d * rock_431))))));
}), J.A())).Add(J.O(L44, "sun", SC_28, J.X(SUN_65, ref S[83]), J.Y(SUN_65, ref S[84]), J.Z(SUN_65, ref S[85]), 46d, 34d, 131d, 0.03d, 0d, "sun", J.F2((_22, x_435, z_436) => { double r_437 = Lib.Hypot(J.N(x_435), J.N(z_436));
double court_438 = 0d;
{ Arr t3 = J.It(SCOURTS_66); for (int it3 = 0; it3 < t3.n; it3++) { Val c_440 = t3.a[it3];
{ _ = (court_438 = Lib.Max(court_438, (1d - sstep_27(10d, 12.5d, Lib.Hypot((J.N(x_435) - J.Xn(c_440, ref S[86])), (J.N(z_436) - J.Zn(c_440, ref S[87])))))));
} } }
double base_439 = ((((fbm_25(((J.N(x_435) * 0.06d) + 13d), ((J.N(z_436) * 0.06d) + 5d)) - 0.5d) * 2.4d) + (1.2d * sstep_27(30d, 42d, r_437))) + (2.2d * g_26(J.N(x_435), J.N(J.Add(z_436, (Val)(40d))), 5d)));
return (Val)(((base_439 * (1d - court_438)) + (2.6d * sstep_27(15d, 11d, r_437))));
}), J.A(J.A(J.A(0d, 44d), J.A(0d, 12d)), J.A(J.A(0d, (-12d)), J.A(0d, (-17d))), J.A(J.A(10d, 6d), J.A(16d, 9d)), J.A(J.A((-10d), 6d), J.A((-16d), 9d))))).Add(J.O(L42, "spire", J.X(SPIRE_42, ref S[88]), J.Y(SPIRE_42, ref S[89]), J.Z(SPIRE_42, ref S[90]), 11d, 18d, 171d, 0.08d, 1d, J.F2((_23, x_441, z_442) => (Val)((0.5d * g_26(J.N(x_441), J.N(z_442), 5d)))), J.A())).Add(J.O(L45, "storm", SC_28, J.X(STORM_45, ref S[91]), J.Y(STORM_45, ref S[92]), J.Z(STORM_45, ref S[93]), 44d, 34d, 181d, 0.1d, 1d, 0.62d, "storm", J.F2((_24, x_443, z_444) => (Val)(((((fbm_25(((J.N(x_443) * 0.07d) + 3d), ((J.N(z_444) * 0.07d) + 17d)) - 0.5d) * 3d) + (0.9d * sstep_27(30d, 42d, Lib.Hypot(J.N(x_443), J.N(z_444))))) + (1.4d * g_26(J.N(x_443), J.N(z_444), 6d))))), J.A())).Add(J.O(L44, "prism", SC_28, J.X(PRISM_63, ref S[94]), J.Y(PRISM_63, ref S[95]), J.Z(PRISM_63, ref S[96]), 44d, 32d, 191d, 0.08d, 0d, "prism", J.F2((_25, x_445, z_446) => (Val)(((((fbm_25(((J.N(x_445) * 0.06d) + 9d), ((J.N(z_446) * 0.06d) + 4d)) - 0.5d) * 2.4d) + (0.9d * sstep_27(30d, 42d, Lib.Hypot(J.N(x_445), J.N(z_446))))) + (1.2d * g_26(J.N(x_445), J.N(z_446), 6d))))), J.A())).Add(J.O(L45, "echo", SC_28, J.X(ECHO_62, ref S[97]), J.Y(ECHO_62, ref S[98]), J.Z(ECHO_62, ref S[99]), 44d, 30d, 211d, 0.09d, 1d, 0.62d, "echo", J.F2((_26, x_447, z_448) => (Val)(((((fbm_25(((J.N(x_447) * 0.05d) + 3d), ((J.N(z_448) * 0.05d) + 7d)) - 0.5d) * 2.2d) + (1.1d * sstep_27(30d, 42d, Lib.Hypot(J.N(x_447), J.N(z_448))))) + (1.2d * g_26(J.N(x_447), J.N(z_448), 6d))))), J.A())).Add(J.O(L45, "cap", SC_28, J.X(CAP_61, ref S[100]), J.Y(CAP_61, ref S[101]), J.Z(CAP_61, ref S[102]), 44d, 30d, 233d, 0.09d, 1d, 0.62d, "cap", J.F2((_27, x_449, z_450) => (Val)(((((fbm_25(((J.N(x_449) * 0.055d) + 5d), ((J.N(z_450) * 0.055d) + 1d)) - 0.5d) * 2d) + (0.9d * sstep_27(30d, 42d, Lib.Hypot(J.N(x_449), J.N(z_450))))) + (1.2d * g_26(J.N(x_449), J.N(z_450), 6d))))), J.A())).Add(J.O(L46, "capW", (J.Xn(CAP_61, ref S[103]) - 90d), J.Y(CAP_61, ref S[104]), J.Z(CAP_61, ref S[105]), 8d, 14d, 237d, 0.1d, 0d, "cap", J.F2((_28, x_451, z_452) => (Val)((0.4d * g_26(J.N(x_451), J.N(z_452), 4d)))), J.A())).Add(J.O(L44, "bub", SC_28, J.X(BUB_60, ref S[106]), J.Y(BUB_60, ref S[107]), J.Z(BUB_60, ref S[108]), 44d, 30d, 251d, 0.1d, 0d, "bub", J.F2((_29, x_453, z_454) => (Val)(((((fbm_25(((J.N(x_453) * 0.05d) + 9d), ((J.N(z_454) * 0.05d) + 3d)) - 0.5d) * 1.6d) + (0.7d * sstep_27(32d, 42d, Lib.Hypot(J.N(x_453), J.N(z_454))))) + (1d * g_26(J.N(x_453), J.N(z_454), 6d))))), J.A())).Add(J.O(L44, "tee", SC_28, J.X(TEE_59, ref S[109]), J.Y(TEE_59, ref S[110]), J.Z(TEE_59, ref S[111]), 44d, 30d, 271d, 0.08d, 1d, "tee", J.F2((_30, x_455, z_456) => (Val)(((((fbm_25(((J.N(x_455) * 0.04d) + 2d), ((J.N(z_456) * 0.04d) + 7d)) - 0.5d) * 2.2d) + (0.5d * sstep_27(30d, 42d, Lib.Hypot(J.N(x_455), J.N(z_456))))) + (1d * g_26(J.N(x_455), J.N(z_456), 6d))))), J.A())).Add(J.O(L44, "roll", SC_28, J.X(ROLL_46, ref S[112]), J.Y(ROLL_46, ref S[113]), J.Z(ROLL_46, ref S[114]), 44d, 30d, 283d, 0.06d, 1d, "roll", J.F2((_31, x_457, z_458) => { double d_459 = Lib.Hypot(J.N(x_457), J.N(z_458));
return (Val)(((9d * (1d - sstep_27(3d, 27d, d_459))) + (((fbm_25(((J.N(x_457) * 0.05d) + 3d), ((J.N(z_458) * 0.05d) + 9d)) - 0.5d) * 0.25d) * sstep_27(24d, 30d, d_459))));
}), J.A())).Add(J.O(L44, "ring", SC_28, J.X(RING_47, ref S[115]), J.Y(RING_47, ref S[116]), J.Z(RING_47, ref S[117]), 44d, 30d, 293d, 0.07d, 1d, "ring", J.F2((_32, x_460, z_461) => { double d_462 = Lib.Hypot(J.N(x_460), J.N(z_461));
return (Val)(((3.5d * (1d - sstep_27(8d, 36d, d_462))) + ((((fbm_25(((J.N(x_460) * 0.06d) + 7d), ((J.N(z_461) * 0.06d) + 2d)) - 0.5d) * 2.2d) * sstep_27(6d, 14d, d_462)) * (1d - sstep_27(30d, 40d, d_462)))));
}), J.A())).Add(J.O(L46, "ringW", (J.Xn(RING_47, ref S[118]) - 108d), J.Y(RING_47, ref S[119]), J.Z(RING_47, ref S[120]), 10d, 14d, 297d, 0.07d, 1d, "ring", J.F0((_33) => (Val)(0d)), J.A())).Add(J.O(L46, "rollW", (J.Xn(ROLL_46, ref S[121]) - 90d), J.Y(ROLL_46, ref S[122]), J.Z(ROLL_46, ref S[123]), 10d, 14d, 287d, 0.06d, 1d, "roll", J.F0((_34) => (Val)(0d)), J.A())).Add(J.O(L47, "tind", SC_28, J.X(TIND_49, ref S[124]), J.Y(TIND_49, ref S[125]), J.Z(TIND_49, ref S[126]), 44d, 30d, 317d, 0.07d, 1d, true, "tind", tindH_115_v, J.A())).Add(J.O(L48, "tindN", J.X(TIND_49, ref S[127]), (J.Yn(TIND_49, ref S[128]) + 2d), (J.Zn(TIND_49, ref S[129]) - 253d), 8d, 14d, 319d, 0.06d, 1d, true, "tind", J.F0((_35) => (Val)(0d)), J.A())).Add(J.O(L48, "tindW", (J.Xn(TIND_49, ref S[130]) - 108d), (J.Yn(TIND_49, ref S[131]) + 2d), (J.Zn(TIND_49, ref S[132]) + 16d), 9d, 14d, 323d, 0.06d, 1d, true, "tind", J.F0((_36) => (Val)(0d)), J.A())).Add(J.O(L44, "trun", SC_28, J.X(TRUN_51, ref S[133]), J.Y(TRUN_51, ref S[134]), J.Z(TRUN_51, ref S[135]), 44d, 30d, 361d, 0.06d, 1d, "trun", trunH_113_v, J.A(J.A(J.A((-4d), 15.6d), J.A(0d, 13.2d), J.A(3d, 11.5d), J.A(12d, 6d)), J.A(J.A(0d, (-31d)), J.A(0d, (-44d))), J.A(J.A((-6d), (-12d)), J.A((-10d), (-11d)), J.A((-17d), (-8.4d)), J.A((-21d), (-4d)), J.A((-25d), 3d), J.A((-27d), 8.5d)), J.A(J.A((-17d), (-8.4d)), J.A((-22d), (-7.6d)), J.A((-28.5d), (-7d)), J.A((-33d), (-7.2d)), J.A((-44d), (-7d))), J.A(J.A((-28.5d), (-7d)), J.A((-31.5d), (-10.5d)), J.A((-34.5d), (-17d))), J.A(J.A(28d, 13.2d), J.A(28.2d, 15.6d), J.A(28.4d, 18.2d)), Lib.Array_from(J.O(L49, 13d), J.F2((_37, __463, k_464) => J.A((J.Xn(J.Get(TR_94, N.guard, ref S[136]), ref S[137]) + (Lib.Cos(((J.N(k_464) / 12d) * 6.2832d)) * J.Gn(TR_94, N.loopR, ref S[138]))), (J.Zn(J.Get(TR_94, N.guard, ref S[139]), ref S[140]) + (Lib.Sin(((J.N(k_464) / 12d) * 6.2832d)) * J.Gn(TR_94, N.loopR, ref S[141]))))))))).Add(J.O(L46, "trunN", J.X(TRUN_51, ref S[142]), (J.Yn(TRUN_51, ref S[143]) - 6d), (J.Zn(TRUN_51, ref S[144]) - 152d), 12d, 14d, 363d, 0.06d, 1d, "trun", J.F2((_38, x_465, z_466) => (Val)((0.2d * g_26(J.N(x_465), J.N(z_466), 5d)))), J.A())).Add(J.O(L44, "lode", SC_28, J.X(LODE_52, ref S[145]), J.Y(LODE_52, ref S[146]), J.Z(LODE_52, ref S[147]), 44d, 30d, 371d, 0.06d, 1d, "lode", lodeH_96_v, J.A())).Add(J.O(L46, "lodeN", J.X(LODE_52, ref S[148]), J.Y(LODE_52, ref S[149]), (J.Zn(LODE_52, ref S[150]) - 120d), 12d, 14d, 373d, 0.06d, 1d, "lode", J.F2((_39, x_467, z_468) => (Val)((0.3d * g_26(J.N(x_467), J.N(z_468), 5d)))), J.A())).Add(J.O(L44, "slip", SC_28, J.X(SLIP_57, ref S[151]), J.Y(SLIP_57, ref S[152]), J.Z(SLIP_57, ref S[153]), 44d, 30d, 383d, 0.05d, 1d, "slip", slipH_98_v, J.A())).Add(J.O(L46, "slipN", J.X(SLIP_57, ref S[154]), J.Add(J.Y(SLIP_57, ref S[155]), J.Get(SD_97, N.@base, ref S[156])), (J.Zn(SLIP_57, ref S[157]) - 94d), 10d, 14d, 389d, 0.05d, 1d, "slip", J.F2((_40, x_469, z_470) => (Val)((0.25d * g_26(J.N(x_469), J.N(z_470), 5d)))), J.A())).Add(J.O(L46, "slipS", (J.Xn(SLIP_57, ref S[158]) - 94d), J.Add(J.Add(J.Y(SLIP_57, ref S[159]), J.Get(SD_97, N.@base, ref S[160])), (Val)(9d)), J.Z(SLIP_57, ref S[161]), 6d, 24d, 397d, 0.04d, 1d, "slip", J.F0((_41) => (Val)(0d)), J.A())).Add(J.O(L46, "skiln", (J.Xn(SLIP_57, ref S[162]) + 112d), J.Y(SLIP_57, ref S[163]), (J.Zn(SLIP_57, ref S[164]) + 20d), 24d, 18d, 409d, 0.06d, 1d, "slip", J.F2((_42, x_471, z_472) => (Val)((0.3d * g_26(J.N(x_471), J.N(z_472), 7d)))), J.A())).Add(J.O(L46, "shoak", (J.Xn(SWAY_53, ref S[165]) + 112d), J.Y(SWAY_53, ref S[166]), (J.Zn(SWAY_53, ref S[167]) + 20d), 24d, 18d, 439d, 0.06d, 1d, "sway", J.F2((_43, x_473, z_474) => (Val)((0.3d * g_26(J.N(x_473), J.N(z_474), 7d)))), J.A())).Add(J.O(L44, "gliss", SC_28, J.X(GLISS_54, ref S[168]), J.Y(GLISS_54, ref S[169]), J.Z(GLISS_54, ref S[170]), 50d, 30d, 471d, 0.05d, 0d, "gliss", glissH_108_v, J.A(J.A(J.A(0d, 40d), J.A(0d, 26d))))).Add(J.O(L46, "glight", (J.Xn(GLISS_54, ref S[171]) + J.Xn(J.Get(GL_103, N.light, ref S[172]), ref S[173])), J.Add(J.Y(GLISS_54, ref S[174]), J.Get(GL_103, N.@base, ref S[175])), (J.Zn(GLISS_54, ref S[176]) + J.Zn(J.Get(GL_103, N.light, ref S[177]), ref S[178])), J.Get(J.Get(GL_103, N.light, ref S[179]), N.R, ref S[180]), 18d, 477d, 0.06d, 0d, "gliss", J.F0((_44) => (Val)(0d)), J.A())).Add(J.O(L46, "glissW", (J.Xn(GLISS_54, ref S[181]) - 200d), J.Add(J.Y(GLISS_54, ref S[182]), J.Get(GL_103, N.deck, ref S[183])), (J.Zn(GLISS_54, ref S[184]) - 38.5d), 10d, 16d, 473d, 0.05d, 0d, "gliss", J.F0((_45) => (Val)(0d)), J.A())).Add(J.O(L50, "mum", SC_28, J.X(MUM_55, ref S[185]), J.Y(MUM_55, ref S[186]), J.Z(MUM_55, ref S[187]), 44d, 30d, 461d, 0.05d, 1d, "mum", mumH_102_v, mumBare_101_v, J.A(J.A(J.A(0d, 38d), J.A(4d, 24d), J.A(6d, 16d)), J.A(J.A(6d, 16d), J.A(14d, 6d), J.A(21d, (-4d)), J.A(23.5d, (-6d))), J.A(J.A(6d, 16d), J.A((-2d), 0d), J.A((-3d), (-22d))), J.A(J.A(6d, 16d), J.A((-12d), 8d), J.A((-18d), 4d)), J.A(J.A(4d, 24d), J.A((-8d), 27d), J.A((-12d), 27d)), J.A(J.A(6d, 16d), J.A(14d, 24d), J.A(19d, 27d)), J.A(J.A((-12d), 8d), J.A((-18d), (-4d)), J.A((-22d), (-12d)))))).Add(J.O(L46, "mumW", (J.Xn(MUM_55, ref S[188]) - 132d), J.Add(J.Y(MUM_55, ref S[189]), J.Get(MF_99, N.@base, ref S[190])), (J.Zn(MUM_55, ref S[191]) + 4d), 10d, 16d, 463d, 0.05d, 1d, "mum", J.F2((_46, x_475, z_476) => (Val)((0.25d * g_26(J.N(x_475), J.N(z_476), 5d)))), J.A())).Add(J.O(L51, "mplay", (J.Xn(MUM_55, ref S[192]) + 124d), J.Add(J.Y(MUM_55, ref S[193]), J.Get(MF_99, N.@base, ref S[194])), (J.Zn(MUM_55, ref S[195]) + 12d), 24d, 18d, 467d, 0.06d, 1d, "mum", J.F2((_47, x_477, z_478) => (Val)((0.3d * g_26(J.N(x_477), J.N(z_478), 7d)))), J.F2((_48, x_479, z_480) => (Val)((Lib.Hypot(J.N(x_479), J.N(z_480)) < 21d))), J.A())).Add(J.O(L46, "sspin", (J.Xn(SPAN_56, ref S[196]) + 120d), J.Add(J.Y(SPAN_56, ref S[197]), J.Get(SP_109, N.@base, ref S[198])), (J.Zn(SPAN_56, ref S[199]) + 20d), 24d, 18d, 457d, 0.06d, 1d, "span", J.F2((_49, x_481, z_482) => (Val)((0.3d * g_26(J.N(x_481), J.N(z_482), 7d)))), J.A())).Add(J.O(L44, "span", SC_28, J.X(SPAN_56, ref S[200]), J.Y(SPAN_56, ref S[201]), J.Z(SPAN_56, ref S[202]), 44d, 30d, 449d, 0.05d, 1d, "span", spanH_110_v, J.A())).Add(J.O(L46, "spanN", J.X(SPAN_56, ref S[203]), (J.N(J.Add(J.Y(SPAN_56, ref S[204]), J.Get(SP_109, N.@base, ref S[205]))) - 13d), (J.Zn(SPAN_56, ref S[206]) - 150d), 8d, 30d, 451d, 0.04d, 1d, "span", J.F0((_50) => (Val)(0d)), J.A())).Add(J.O(L46, "spanP", (J.Xn(SPAN_56, ref S[207]) - 4d), (J.N(J.Add(J.Y(SPAN_56, ref S[208]), J.Get(SP_109, N.@base, ref S[209]))) - 12d), (J.Zn(SPAN_56, ref S[210]) - 184d), 5d, 36d, 453d, 0.03d, 0d, "span", J.F0((_51) => (Val)(0d)), J.A())).Add(J.O(L46, "spanW", (J.Xn(SPAN_56, ref S[211]) - 132d), J.Add(J.Y(SPAN_56, ref S[212]), J.Get(SP_109, N.@base, ref S[213])), (J.Zn(SPAN_56, ref S[214]) + 4d), 10d, 16d, 457d, 0.05d, 1d, "span", J.F2((_52, x_483, z_484) => (Val)((0.25d * g_26(J.N(x_483), J.N(z_484), 5d)))), J.A())).Add(J.O(L44, "sway", SC_28, J.X(SWAY_53, ref S[215]), J.Y(SWAY_53, ref S[216]), J.Z(SWAY_53, ref S[217]), 44d, 30d, 419d, 0.05d, 1d, "sway", swayH_112_v, J.A())).Add(J.O(L46, "swayN", J.X(SWAY_53, ref S[218]), J.Add(J.Add(J.Y(SWAY_53, ref S[219]), J.Get(SW_111, N.@base, ref S[220])), (Val)(12d)), (J.Zn(SWAY_53, ref S[221]) - 94d), 7d, 34d, 421d, 0.04d, 1d, "sway", J.F0((_53) => (Val)(0d)), J.A())).Add(J.O(L46, "swayW", (J.Xn(SWAY_53, ref S[222]) - 124d), J.Add(J.Y(SWAY_53, ref S[223]), J.Get(SW_111, N.@base, ref S[224])), J.Z(SWAY_53, ref S[225]), 10d, 14d, 431d, 0.05d, 1d, "sway", J.F2((_54, x_485, z_486) => (Val)((0.25d * g_26(J.N(x_485), J.N(z_486), 5d)))), J.A())).Add(J.O(L46, "swayP", (J.Xn(SWAY_53, ref S[226]) - 24d), J.Add(J.Y(SWAY_53, ref S[227]), J.Get(SW_111, N.@base, ref S[228])), (J.Zn(SWAY_53, ref S[229]) + 82d), 6d, 12d, 433d, 0.04d, 1d, "sway", J.F0((_55) => (Val)(0d)), J.A())).Add(J.O(L46, "slipW", (J.Xn(SLIP_57, ref S[230]) - 124d), J.Add(J.Y(SLIP_57, ref S[231]), J.Get(SD_97, N.@base, ref S[232])), J.Z(SLIP_57, ref S[233]), 10d, 14d, 401d, 0.05d, 1d, "slip", J.F2((_56, x_487, z_488) => (Val)((0.25d * g_26(J.N(x_487), J.N(z_488), 5d)))), J.A())).Add(J.O(L46, "lstar", (J.Xn(LODE_52, ref S[234]) + 112d), J.Y(LODE_52, ref S[235]), (J.Zn(LODE_52, ref S[236]) + 20d), 24d, 18d, 379d, 0.06d, 1d, "lode", J.F2((_57, x_489, z_490) => (Val)((0.3d * g_26(J.N(x_489), J.N(z_490), 6d)))), J.A())).Add(J.O(L46, "tround", (J.Xn(TRUN_51, ref S[237]) + 118d), J.Y(TRUN_51, ref S[238]), (J.Zn(TRUN_51, ref S[239]) + 24d), 24d, 18d, 367d, 0.06d, 1d, "trun", J.F2((_58, x_491, z_492) => (Val)((0.3d * g_26(J.N(x_491), J.N(z_492), 6d)))), J.A())).Add(J.O(L46, "trunW", (J.Xn(TRUN_51, ref S[240]) - 142d), (J.Yn(TRUN_51, ref S[241]) - 4d), (J.Zn(TRUN_51, ref S[242]) - 10d), 12d, 14d, 365d, 0.06d, 1d, "trun", J.F2((_59, x_493, z_494) => (Val)((0.2d * g_26(J.N(x_493), J.N(z_494), 5d)))), J.A())).Add(J.O(L44, "wool", SC_28, J.X(WOOL_50, ref S[243]), J.Y(WOOL_50, ref S[244]), J.Z(WOOL_50, ref S[245]), 44d, 30d, 351d, 0.06d, 1d, "wool", woolH_93_v, J.A())).Add(J.O(L46, "woolW", (J.Xn(WOOL_50, ref S[246]) - 150d), (J.Yn(WOOL_50, ref S[247]) + 1.5d), (J.Zn(WOOL_50, ref S[248]) + 8d), 12d, 14d, 353d, 0.06d, 1d, "wool", J.F2((_60, x_495, z_496) => (Val)((0.2d * g_26(J.N(x_495), J.N(z_496), 5d)))), J.A())).Add(J.O(L44, "weir", SC_28, J.X(WEIR_58, ref S[249]), J.Y(WEIR_58, ref S[250]), J.Z(WEIR_58, ref S[251]), 44d, 30d, 337d, 0.06d, 1d, "weir", weirH_114_v, Lib.Object_values(J.Get(WF_91, N.ch, ref S[252])))).Add(J.O(L46, "weirN", (J.Xn(WEIR_58, ref S[253]) + 10d), (J.Yn(WEIR_58, ref S[254]) + 2d), (J.Zn(WEIR_58, ref S[255]) - 104d), 7d, 16d, 339d, 0.05d, 1d, "weir", J.F0((_61) => (Val)(0d)), J.A())).Add(J.O(L46, "weirW", (J.Xn(WEIR_58, ref S[256]) - 128d), (J.Yn(WEIR_58, ref S[257]) + 1d), (J.Zn(WEIR_58, ref S[258]) - 6d), 11d, 14d, 341d, 0.06d, 1d, "weir", J.F2((_62, x_497, z_498) => (Val)((0.3d * g_26(J.N(x_497), J.N(z_498), 5d)))), J.A())).Add(J.O(L46, "wbarn", (J.Xn(WOOL_50, ref S[259]) + 116d), J.Y(WOOL_50, ref S[260]), (J.Zn(WOOL_50, ref S[261]) - 6d), 24d, 18d, 357d, 0.06d, 1d, "wool", J.F2((_63, x_499, z_500) => (Val)((0.3d * g_26(J.N(x_499), J.N(z_500), 6d)))), J.A())).Add(J.O(L46, "wstair", (J.Xn(WEIR_58, ref S[262]) + 116d), J.Y(WEIR_58, ref S[263]), (J.Zn(WEIR_58, ref S[264]) - 6d), 24d, 18d, 343d, 0.06d, 1d, "weir", J.F2((_64, x_501, z_502) => (Val)((0.3d * g_26(J.N(x_501), J.N(z_502), 6d)))), J.A())).Add(J.O(L48, "tgran", (J.Xn(TIND_49, ref S[265]) + 114d), J.Y(TIND_49, ref S[266]), (J.Zn(TIND_49, ref S[267]) - 6d), 26d, 18d, 331d, 0.06d, 1d, true, "tind", J.F2((_65, x_503, z_504) => (Val)((0.3d * g_26(J.N(x_503), J.N(z_504), 6d)))), J.A())).Add(J.O(L50, "year", SC_28, J.X(YEAR_48, ref S[268]), J.Y(YEAR_48, ref S[269]), J.Z(YEAR_48, ref S[270]), 44d, 30d, 307d, 0.07d, 1d, "year", yearH_88_v, yearWet_89_v, J.A())).Add(J.O(L46, "yearW", (J.Xn(YEAR_48, ref S[271]) - 180d), (J.Yn(YEAR_48, ref S[272]) + 5d), J.Z(YEAR_48, ref S[273]), 10d, 14d, 311d, 0.07d, 1d, "year", J.F0((_66) => (Val)(0d)), J.A())).Add(J.O(L46, "yalm", (J.Xn(YEAR_48, ref S[274]) + 122d), J.Y(YEAR_48, ref S[275]), (J.Zn(YEAR_48, ref S[276]) + 14d), 26d, 18d, 313d, 0.06d, 1d, "year", J.F2((_67, x_505, z_506) => (Val)((0.25d * g_26(J.N(x_505), J.N(z_506), 5d)))), J.A())).Add(J.O(L46, "rgyre", (J.Xn(RING_47, ref S[277]) + 112d), J.Y(RING_47, ref S[278]), (J.Zn(RING_47, ref S[279]) + 12d), 22d, 18d, 301d, 0.06d, 1d, "ring", J.F2((_68, x_507, z_508) => (Val)((0.25d * g_26(J.N(x_507), J.N(z_508), 5d)))), J.A())).Add(J.O(L46, "rmill", (J.Xn(ROLL_46, ref S[280]) + 106d), J.Y(ROLL_46, ref S[281]), (J.Zn(ROLL_46, ref S[282]) - 26d), 22d, 18d, 289d, 0.06d, 1d, "roll", J.F2((_69, x_509, z_510) => (Val)((0.25d * g_26(J.N(x_509), J.N(z_510), 5d)))), J.A())).Add(J.O(L46, "tscale", (J.Xn(TEE_59, ref S[283]) + 96d), J.Y(TEE_59, ref S[284]), (J.Zn(TEE_59, ref S[285]) + 8d), 13d, 16d, 281d, 0.08d, 0d, "tee", J.F2((_70, x_511, z_512) => (Val)((0.25d * g_26(J.N(x_511), J.N(z_512), 5d)))), J.A())).Add(J.O(L46, "teeW", (J.Xn(TEE_59, ref S[286]) - 104d), (J.Yn(TEE_59, ref S[287]) + 6d), J.Z(TEE_59, ref S[288]), 10d, 14d, 277d, 0.08d, 1d, "tee", J.F2((_71, x_513, z_514) => (Val)((0.3d * g_26(J.N(x_513), J.N(z_514), 4d)))), J.A())).Add(J.O(L46, "bubW", (J.Xn(BUB_60, ref S[289]) - 98d), (J.Yn(BUB_60, ref S[290]) + 12d), J.Z(BUB_60, ref S[291]), 9d, 14d, 257d, 0.1d, 0d, "bub", J.F2((_72, x_515, z_516) => (Val)((0.4d * g_26(J.N(x_515), J.N(z_516), 4d)))), J.A())).Add(J.O(L46, "bbell", (J.Xn(BUB_60, ref S[292]) + 96d), J.Y(BUB_60, ref S[293]), (J.Zn(BUB_60, ref S[294]) - 8d), 13d, 16d, 263d, 0.08d, 0d, "bub", J.F2((_73, x_517, z_518) => (Val)((0.25d * g_26(J.N(x_517), J.N(z_518), 5d)))), J.A())).Add(J.O(L46, "cspore", (J.Xn(CAP_61, ref S[295]) + 96d), J.Y(CAP_61, ref S[296]), (J.Zn(CAP_61, ref S[297]) + 8d), 13d, 16d, 241d, 0.08d, 0d, "cap", J.F2((_74, x_519, z_520) => (Val)((0.25d * g_26(J.N(x_519), J.N(z_520), 5d)))), J.A())).Add(J.O(L46, "pkal", (J.Xn(PRISM_63, ref S[298]) + 100d), J.Y(PRISM_63, ref S[299]), (J.Zn(PRISM_63, ref S[300]) + 10d), 13d, 16d, 97d, 0.08d, 0d, "prism", J.F2((_75, x_521, z_522) => (Val)((0.25d * g_26(J.N(x_521), J.N(z_522), 5d)))), J.A())).Add(J.O(L46, "prismW", (J.Xn(PRISM_63, ref S[301]) - 126d), (J.Yn(PRISM_63, ref S[302]) + 3d), (J.Zn(PRISM_63, ref S[303]) + 2d), 8d, 14d, 193d, 0.1d, 0d, "prism", J.F2((_76, x_523, z_524) => (Val)((0.5d * g_26(J.N(x_523), J.N(z_524), 4d)))), J.A())).Add(J.O(L46, "stormW", (J.Xn(STORM_45, ref S[304]) - 118d), (J.Yn(STORM_45, ref S[305]) + 8d), (J.Zn(STORM_45, ref S[306]) + 6d), 8d, 14d, 183d, 0.1d, 0d, "storm", J.F2((_77, x_525, z_526) => (Val)((0.6d * g_26(J.N(x_525), J.N(z_526), 4d)))), J.A())).Add(J.O(L44, "dune", SC_28, J.X(DUNE_43, ref S[307]), J.Y(DUNE_43, ref S[308]), J.Z(DUNE_43, ref S[309]), 44d, 28d, 161d, 0.06d, 0d, "dune", J.F2((_78, x_527, z_528) => { double flat_529 = 0d;
{ Arr t4 = J.It(DPITS_44); for (int it4 = 0; it4 < t4.n; it4++) { Val q_531 = t4.a[it4];
{ _ = (flat_529 = Lib.Max(flat_529, (1d - sstep_27(J.Gn(q_531, N.r, ref S[310]), (J.Gn(q_531, N.r, ref S[311]) + 3d), Lib.Hypot((J.N(x_527) - J.Xn(q_531, ref S[312])), (J.N(z_528) - J.Zn(q_531, ref S[313])))))));
} } }
double ridge_530 = ((Lib.Sin(((J.N(x_527) * 0.16d) + (Lib.Sin((J.N(z_528) * 0.09d)) * 1.6d))) * 0.9d) + ((fbm_25(((J.N(x_527) * 0.05d) + 9d), ((J.N(z_528) * 0.05d) + 30d)) - 0.5d) * 2d));
return (Val)(((((ridge_530 + (0.6d * sstep_27(32d, 42d, Lib.Hypot(J.N(x_527), J.N(z_528))))) * (1d - flat_529)) - (0.3d * flat_529)) + (1.2d * g_26(J.N(x_527), J.N(z_528), 5d))));
}), J.A())).Add(J.O(L44, "bloom", SC_28, J.X(BLOOM_38, ref S[314]), J.Y(BLOOM_38, ref S[315]), J.Z(BLOOM_38, ref S[316]), 44d, 30d, 141d, 0.07d, 1d, "bloom", J.F2((_79, x_532, z_533) => { double flat_534 = 0d;
{ Arr t5 = J.It(BMESAS_39); for (int it5 = 0; it5 < t5.n; it5++) { Val m_535 = t5.a[it5];
{ _ = (flat_534 = Lib.Max(flat_534, (1d - sstep_27(7d, 11d, Lib.Hypot((J.N(x_532) - J.Xn(m_535, ref S[317])), (J.N(z_533) - J.Zn(m_535, ref S[318])))))));
} } }
return (Val)((((((fbm_25(((J.N(x_532) * 0.07d) + 3d), ((J.N(z_533) * 0.07d) + 41d)) - 0.5d) * 3.2d) + (1.4d * sstep_27(30d, 40d, Lib.Hypot(J.N(x_532), J.N(z_533))))) * (1d - flat_534)) + (1.6d * g_26(J.N(x_532), J.N(z_533), 5d))));
}), J.A(J.A(J.A(0d, 42d), J.A(0d, 6d)), J.A(J.A(0d, (-6d)), J.A(0d, (-18d))), J.A(J.A((-5d), 2d), J.A((-17d), 4d)), J.A(J.A(5d, 2d), J.A(17d, 4d))))).Add(J.O(L44, "moon", SC_28, J.X(MOON_40, ref S[319]), J.Y(MOON_40, ref S[320]), J.Z(MOON_40, ref S[321]), 26d, 26d, 151d, 0.05d, 0d, "moon", J.F2((_80, x_536, z_537) => (Val)((((((fbm_25(((J.N(x_536) * 0.09d) + 17d), ((J.N(z_537) * 0.09d) + 2d)) - 0.5d) * 1.6d) + (1.2d * g_26(J.N(x_536), J.N(z_537), 4d))) - (0.8d * g_26((J.N(x_536) - 10d), J.N(J.Add(z_537, (Val)(8d))), 3d))) - (0.8d * g_26(J.N(J.Add(x_536, (Val)(12d))), (J.N(z_537) - 6d), 2.6d))))), J.A(J.A(J.A(0d, 24d), J.A(0d, 5d))))).AddAll(J.M(MOON_ISLETS_41, N.map, ref S[322], J.F2((_81, m_538, k_539) => J.O(L46, J.Get(m_538, N.id, ref S[323]), (J.Xn(MOON_40, ref S[324]) + (J.N(J.Get(m_538, N.dx, ref S[325])) * 98d)), ((J.Yn(MOON_40, ref S[326]) + 2d) + (J.N(k_539) * 1.5d)), (J.Zn(MOON_40, ref S[327]) + (J.N(J.Get(m_538, N.dz, ref S[328])) * 98d)), 9d, 14d, J.Add((Val)(152d), k_539), 0.12d, 0d, "moon", J.F2((_82, x_540, z_541) => (Val)((0.6d * g_26(J.N(x_540), J.N(z_541), 4d)))), J.A())))).Add(J.O(L46, "ctower", (J.Xn(CLOCK_36, ref S[329]) + 118d), (J.Yn(CLOCK_36, ref S[330]) + 4d), (J.Zn(CLOCK_36, ref S[331]) + 12d), 11d, 16d, 84d, 0.08d, 0d, "clock", J.F2((_83, x_542, z_543) => (Val)((0.3d * g_26(J.N(x_542), J.N(z_543), 5d)))), J.A())).Add(J.O(L46, "clockisle", J.X(CLOCK_36, ref S[332]), J.Y(CLOCK_36, ref S[333]), (((J.Zn(CLOCK_36, ref S[334]) + (J.Zn(CPIVOT_72, ref S[335]) * SC_28)) - J.N(J.Get(CPIVOT_72, N.arm, ref S[336]))) - 7.6d), 8d, 12d, 82d, 0.1d, 0d, "clock", J.F2((_84, x_544, z_545) => (Val)((0.3d * g_26(J.N(x_544), J.N(z_545), 4d)))), J.A())).Add(J.O(L46, "stower", (J.Xn(STORM_45, ref S[337]) + 8d), J.Y(STORM_45, ref S[338]), (J.Zn(STORM_45, ref S[339]) + 98d), 13d, 16d, 89d, 0.08d, 0d, "storm", J.F2((_85, x_546, z_547) => (Val)((0.25d * g_26(J.N(x_546), J.N(z_547), 5d)))), J.A())).Add(J.O(L46, "dpyr", (J.Xn(DUNE_43, ref S[340]) - 98d), (J.Yn(DUNE_43, ref S[341]) + 2d), (J.Zn(DUNE_43, ref S[342]) + 12d), 14d, 16d, 87d, 0.06d, 0d, "dune", J.F2((_86, x_548, z_549) => (Val)((0.25d * g_26(J.N(x_548), J.N(z_549), 5d)))), J.A())).Add(J.O(L46, "bkeep", (J.Xn(BLOOM_38, ref S[343]) + 10d), (J.Yn(BLOOM_38, ref S[344]) + 2d), (J.Zn(BLOOM_38, ref S[345]) + 96d), 12d, 16d, 81d, 0.08d, 0d, "bloom", J.F2((_87, x_550, z_551) => (Val)((0.3d * g_26(J.N(x_550), J.N(z_551), 5d)))), J.A())).Add(J.O(L46, "tgrotto", (J.Xn(TIDE_67, ref S[346]) + 96d), (J.Yn(TIDE_67, ref S[347]) + 2d), (J.Zn(TIDE_67, ref S[348]) + 30d), 12d, 16d, 77d, 0.08d, 0d, "tide", J.F2((_88, x_552, z_553) => (Val)((0.3d * g_26(J.N(x_552), J.N(z_553), 5d)))), J.A())).Add(J.O(L46, "rvault", (J.Xn(RIME_35, ref S[349]) - 74d), J.Y(RIME_35, ref S[350]), (J.Zn(RIME_35, ref S[351]) - 74d), 12d, 16d, 72d, 0.08d, 0d, "rime", J.F2((_89, x_554, z_555) => (Val)((0.3d * g_26(J.N(x_554), J.N(z_555), 5d)))), J.A())).Add(J.O(L46, "cforge", (J.Xn(CINDER_30, ref S[352]) + 66d), (J.Yn(CINDER_30, ref S[353]) + 2d), (J.Zn(CINDER_30, ref S[354]) + 66d), 12d, 16d, 65d, 0.08d, 0d, "cinder", J.F2((_90, x_556, z_557) => (Val)((0.3d * g_26(J.N(x_556), J.N(z_557), 5d)))), J.A())).Add(J.O(L44, "cspout", SC_28, J.X(CSPOUT_31, ref S[355]), J.Y(CSPOUT_31, ref S[356]), J.Z(CSPOUT_31, ref S[357]), 38d, 30d, 62d, 0.1d, 0d, "cinder", J.F2((_91, x_558, z_559) => (Val)((((((fbm_25(((J.N(x_558) * 0.07d) + 21d), ((J.N(z_559) * 0.07d) + 2d)) - 0.5d) * 2.2d) + (1.6d * sstep_27(9d, 4d, Lib.Hypot(J.N(J.Add(x_558, (Val)(4d))), J.N(z_559))))) + (5d * g_26(J.N(J.Add(x_558, (Val)(30d))), (J.N(z_559) - 18d), 6d))) + (3d * g_26((J.N(x_558) - 4d), J.N(J.Add(z_559, (Val)(32d))), 7d))))), J.A(J.A(J.A(38d, 0d), J.A(26d, 2d), J.A(12d, 0d), J.A((-4d), 0d)), J.A(J.A(12d, 0d), J.A(8d, (-12d))), J.A(J.A((-4d), 0d), J.A((-14d), 8d)), J.A(J.A(12d, 0d), J.A(14d, 12d))))).Add(J.O(L52, "craft", SC_28, J.X(CRAFT_32, ref S[358]), J.Y(CRAFT_32, ref S[359]), J.Z(CRAFT_32, ref S[360]), 42d, 30d, 63d, 0.09d, 0d, "cinder", 22d, J.F2((_92, x_560, z_561) => { double d_562 = Lib.Hypot(J.N(x_560), J.N(z_561));
return (Val)(((((((fbm_25(((J.N(x_560) * 0.06d) + 31d), ((J.N(z_561) * 0.06d) + 7d)) - 0.5d) * 2d) * sstep_27(19d, 25d, d_562)) - (4.5d * sstep_27(24d, 20d, d_562))) + (3d * g_26((J.N(x_560) - 26d), J.N(J.Add(z_561, (Val)(24d))), 7d))) + (2.5d * g_26(J.N(J.Add(x_560, (Val)(4d))), (J.N(z_561) - 33d), 6d))));
}), J.A(J.A(J.A((-42d), 0d), J.A((-32d), 2d), J.A((-26d), 0d)), J.A(J.A((-26d), 0d), J.A((-20d), (-16d)), J.A((-6d), (-27d)), J.A(0d, (-30d))), J.A(J.A((-26d), 0d), J.A((-22d), 14d), J.A((-10d), 26d))))).Add(J.O(L44, "chollow", SC_28, J.X(CHOLLOW_33, ref S[361]), J.Y(CHOLLOW_33, ref S[362]), J.Z(CHOLLOW_33, ref S[363]), 38d, 30d, 64d, 0.1d, 0d, "cinder", J.F2((_93, x_563, z_564) => { double d_565 = Lib.Hypot(J.N(x_563), J.N(z_564));
return (Val)(((((fbm_25(((J.N(x_563) * 0.07d) + 41d), ((J.N(z_564) * 0.07d) + 9d)) - 0.5d) * 2.4d) + ((5d * sstep_27(20d, 32d, d_565)) * (0.6d + (0.4d * Lib.Sin((Lib.Atan2(J.N(z_564), J.N(x_563)) * 3d)))))) + (1.4d * sstep_27(7d, 3d, d_565))));
}), J.A(J.A(J.A(0d, 38d), J.A(2d, 26d), J.A(0d, 12d), J.A(0d, 4d)), J.A(J.A(0d, 12d), J.A((-16d), 6d), J.A((-22d), (-8d))), J.A(J.A(0d, 12d), J.A(16d, 4d), J.A(22d, (-10d))), J.A(J.A(0d, 4d), J.A(0d, (-22d)))))).Add(J.O(L53, "down", J.X(DOWN_121, ref S[364]), J.Y(DOWN_121, ref S[365]), J.Z(DOWN_121, ref S[366]), J.Get(DOWN_121, N.R, ref S[367]), 46d, 63d, 0.02d, 1d, 0.34d, 0.62d, downH_122_v, J.A(J.A(J.A(156d, 0d), J.A(140d, 1d), J.A(124d, 0d), J.A(106d, (-3d))), J.A(J.A(124d, 0d), J.A(128d, (-14d))), J.A(J.A(124d, 0d), J.A(120d, 13d))))).Add(J.O(L53, "holl", J.X(HOLL_123, ref S[368]), J.Y(HOLL_123, ref S[369]), J.Z(HOLL_123, ref S[370]), J.Get(HOLL_123, N.R, ref S[371]), 40d, 71d, 0.05d, 1d, 0.42d, 0.8d, hollH_124_v, J.A(J.A(J.A(0d, (-108d)), J.A(1d, (-94d)), J.A(0d, (-80d)), J.A((-2d), (-64d)), J.A(2d, (-48d))), J.A(J.A((-20d), (-80d)), J.A(0d, (-80d)), J.A(20d, (-79d)))))).Add(J.O(L54, "fair", J.X(FAIR_125, ref S[372]), J.Y(FAIR_125, ref S[373]), J.Z(FAIR_125, ref S[374]), J.Get(FAIR_125, N.R, ref S[375]), 0.5d, 36d, 83d, 0.05d, 1d, 0.5d, 0.9d, fairH_126_v, J.A(J.A(J.A((-46d), 76d), J.A((-30d), 48d), J.A((-10d), 18d), J.A(0d, 0d)), J.A(J.A(0d, 0d), J.A(34d, (-6d)), J.A(52d, (-20d))), J.A(J.A(0d, 0d), J.A((-34d), (-10d)), J.A((-50d), (-24d))), J.A(J.A(0d, 0d), J.A(4d, (-36d)))))).Add(J.O(L53, "reed", J.X(REED_119, ref S[376]), J.Y(REED_119, ref S[377]), J.Z(REED_119, ref S[378]), J.Get(REED_119, N.R, ref S[379]), 40d, 57d, 0.02d, 1d, 0.32d, 0.62d, reedH_120_v, J.A(J.A(J.A((-136d), 0d), J.A((-122d), 1d), J.A((-108d), 0d), J.A((-94d), 0d)), J.A(J.A((-114d), 0d), J.A((-116d), (-14d))), J.A(J.A((-114d), 0d), J.A((-112d), 14d))))).Add(J.O(L55, "wick", J.X(WICK_116, ref S[380]), J.Y(WICK_116, ref S[381]), J.Z(WICK_116, ref S[382]), J.Get(WICK_116, N.R, ref S[383]), 44d, 91d, 0.07d, 1d, 0.45d, wickH_118_v, J.A(J.A(J.A(0d, 84d), J.A(2d, 60d), J.A((-2d), 34d), J.A(0d, 14d), J.A(0d, (-4d))), J.A(J.A(0d, (-4d)), J.A((-18d), (-16d)), J.A((-34d), (-30d)), J.A((-50d), (-42d))), J.A(J.A(0d, (-4d)), J.A(20d, (-14d)), J.A(34d, (-22d)), J.A(40d, (-30d))), J.A(J.A(0d, (-4d)), J.A(16d, 9d), J.A(30d, 18d), J.A(42d, 22d)), (Val)J.A0().AddAll(J.Get(WICK_116, N.track, ref S[384])).Add(J.At(J.Get(WICK_116, N.track, ref S[385]), 0d))))).Add(J.O(L42, "ledge", ((J.Xn(MIST_76, ref S[386]) + (14.6d * SC_28)) + 12.4d), (J.Yn(MIST_76, ref S[387]) + 12.6d), ((J.Zn(MIST_76, ref S[388]) - (24.6d * SC_28)) - 0.4d), 6.5d, 7d, 8d, 0.1d, 1d, J.F2((_94, x_566, z_567) => (Val)((0.5d * g_26(J.N(x_566), J.N(z_567), 3d)))), J.A()));
ROADS_128 = J.A();
{ Arr t6 = (kept314 ??= J.It(J.A(J.A("main", "mist", 1d), J.A("home", "gale", (-1d)), J.A("home", "dusk", 1d), J.A("mist", "hush", 1d), J.A("cinder", "cspout", 1d), J.A("cinder", "craft", (-1d)), J.A("cinder", "chollow", 1d), J.A("main", "wick", 1d), J.A("mist", "reed", 1d), J.A("gale", "down", 1d), J.A("dusk", "holl", 1d), J.A("hush", "fair", (-1d))))); for (int it6 = 0; it6 < t6.n; it6++) { Val from_568 = J.At(t6.a[it6], 0d);
Val to_569 = J.At(t6.a[it6], 1d);
Val side_570 = J.At(t6.a[it6], 2d);
{ Val A_571 = J.M(ISLANDS_127, N.find, ref S[389], J.F1((_95, i_584) => (Val)(J.Eq(J.Get(i_584, N.id, ref S[390]), from_568))));
Val D_572 = J.M(ISLANDS_127, N.find, ref S[391], J.F1((_96, i_585) => (Val)(J.Eq(J.Get(i_585, N.id, ref S[392]), to_569))));
double dx_573 = (J.Gn(D_572, N.cx, ref S[393]) - J.Gn(A_571, N.cx, ref S[394]));
double dz_574 = (J.Gn(D_572, N.cz, ref S[395]) - J.Gn(A_571, N.cz, ref S[396]));
double L0_575 = Lib.Hypot(dx_573, dz_574);
double ux_576 = (dx_573 / L0_575);
double uz_577 = (dz_574 / L0_575);
double vx_578 = ((-uz_577) * J.N(side_570));
double vz_579 = (ux_576 * J.N(side_570));
double a_580 = ((J.N(J.Get(A_571, N.R, ref S[397])) * J.N((J.T(out Val t7, J.Get(A_571, N.S, ref S[398])) ? t7 : (Val)(1d)))) + 2d);
double L_581 = (((L0_575 - (J.N(J.Get(D_572, N.R, ref S[399])) * J.N((J.T(out Val t8, J.Get(D_572, N.S, ref S[400])) ? t8 : (Val)(1d))))) - 2d) - a_580);
double n_582 = Lib.Max(2d, (Math.Ceiling(((L_581 - 44d) / 38d)) + 1d));
Val road_583 = J.O(L56, from_568, to_569, J.A());
{ double k_586 = 0d;
for (; (k_586 < n_582); k_586++) { { double t_587 = ((a_580 + 22d) + (((L_581 - 44d) * k_586) / (n_582 - 1d)));
double off_588 = (12d + ((k_586 % 2d) * 7d));
double y_589 = (((J.Gn(A_571, N.cy, ref S[401]) - 7d) + (((J.Gn(D_572, N.cy, ref S[402]) - J.Gn(A_571, N.cy, ref S[403])) * k_586) / (n_582 - 1d))) + (((k_586 > 0d) && (k_586 < (n_582 - 1d))) ? 2d : 0d));
Val isl_590 = (Val)J.O0().Put(N.id, string.Concat("road-", J.S(to_569), "-", J.S(k_586))).Put(N.cx, ((J.Gn(A_571, N.cx, ref S[404]) + (ux_576 * t_587)) + (vx_578 * off_588))).Put(N.cy, y_589).Put(N.cz, ((J.Gn(A_571, N.cz, ref S[405]) + (uz_577 * t_587)) + (vz_579 * off_588))).Put(N.R, 5.2d).Put(N.depth, 6d).Put(N.seed, ((40d + (J.Len(ROADS_128) * 10d)) + k_586)).Put(N.wob, 0.12d).Put(N.grass, 1d).Put(N.h, J.F2((_97, x_591, z_592) => (Val)((0.35d * g_26(J.N(x_591), J.N(z_592), 3d))))).Put(N.paths, J.A()).Put(N.road, to_569).Spread((J.Eq(from_568, (Val)("cinder")) ? J.O(L57, 0d, "cinder") : (Val)J.O0()));
_ = J.M(ISLANDS_127, N.push, ref S[406], isl_590);
_ = J.M(J.Get(road_583, N.islets, ref S[407]), N.push, ref S[408], isl_590);
} } }
_ = J.M(ROADS_128, N.push, ref S[409], road_583);
} } }
byId_129 = Lib.Object_fromEntries(J.M(ISLANDS_127, N.map, ref S[410], J.F1((_98, i_593) => J.A(J.Get(i_593, N.id, ref S[411]), i_593))));
REGION_130 = J.O(L58, "down", "holl", "fair", "reed", "wick", "gliss", "gliss", "gliss", "mum", "mum", "mum", "span", "span", "span", "span", "span", "sway", "sway", "sway", "sway", "sway", "slip", "slip", "slip", "slip", "slip", "lode", "lode", "lode", "trun", "trun", "trun", "trun", "wool", "wool", "wool", "weir", "weir", "weir", "weir", "tind", "tind", "tind", "tind", "year", "year", "year", "ring", "ring", "ring", "roll", "roll", "roll", "tee", "tee", "tee", "bub", "bub", "bub", "cap", "cap", "cap", "echo", "prism", "prism", "prism", "storm", "dune", "bloom", "tide", "rime", "cinder", "clock", "storm", "storm", "spire", "dune", "moon", "moon", "moon", "moon", "bloom", "sun", "home", "tide", "clock", "clock", "rime", "cinder", "cspout", "craft", "chollow", "home", "main", "main", "main", "main", "main", "mist", "mist", "hush", "hush", "hush", "hush", "hush", "arena", "gale", "gale", "gale", "gale", "dusk");
{ Arr t9 = J.It(ROADS_128); for (int it9 = 0; it9 < t9.n; it9++) { Val r_594 = t9.a[it9];
{ { Arr t10 = J.It(J.Get(r_594, N.islets, ref S[412])); for (int it10 = 0; it10 < t10.n; it10++) { Val i_595 = t10.a[it10];
{ _ = J.SetK(REGION_130, J.Get(i_595, N.id, ref S[413]), ("road-" + J.S(J.Get(r_594, N.to, ref S[414]))));
} } }
} } }
LEVELS_132 = (Val)J.A0().Add("home").Add("wick").Add("reed").Add("down").Add("holl").Add("fair").Add("main").Add("mist").Add("gale").Add("dusk").Add("hush").Add("cinder").Add("cspout").Add("craft").Add("chollow").Add("rime").Add("clock").Add("tide").Add("bloom").Add("moon").Add("dune").Add("storm").Add("prism").Add("echo").Add("cap").Add("bub").Add("tee").Add("roll").Add("ring").Add("year").Add("tind").Add("weir").Add("wool").Add("trun").Add("lode").Add("slip").Add("sway").Add("span").Add("mum").Add("gliss").Add("spire").Add("sun").AddAll(J.M(ROADS_128, N.map, ref S[415], J.F1((_99, r_598) => (Val)(("road-" + J.S(J.Get(r_598, N.to, ref S[416])))))));
CELL_139 = 64d;
NONE_140 = J.A();
near_141 = Val.Null;
LANES_151 = J.A(J.A(MIST_76, J.O(L1, 0d, 0d)), J.A(HUSH_77, J.O(L1, 0d, 0d)), J.A(GALE_78, J.O(L1, 0d, 0d)), J.A(DUSK_79, J.O(L1, 0d, 0d)), J.A(MAIN_29, J.O(L1, 0d, 0d)));
colliders_153 = J.A();
ramps_154 = J.A();
PAL_157 = (Val)J.O0().Put(N.wheat, (Val)new Three.Color(15249980d)).Put(N.autumnGrass, (Val)new Three.Color(12622389d)).Put(N.glissSnow, C_156(14673646d)).Put(N.glissShade, C_156(11451596d)).Put(N.glissIce, C_156(7908560d)).Put(N.glissRock, C_156(6976644d)).Put(N.glissDark, C_156(4081238d)).Put(N.mumGrass, C_156(8298592d)).Put(N.mumClover, C_156(10531946d)).Put(N.mumFlag, C_156(10128504d)).Put(N.mumDark, C_156(4735022d)).Put(N.spanTurf, C_156(9083498d)).Put(N.spanHeather, C_156(9071226d)).Put(N.spanStone, C_156(9077880d)).Put(N.spanDark, C_156(4604476d)).Put(N.swayMoss, C_156(5932100d)).Put(N.swayLoam, C_156(5128240d)).Put(N.swayLeaf, C_156(9072190d)).Put(N.swayDark, C_156(3028518d)).Put(N.slipClay, C_156(11573886d)).Put(N.slipOchre, C_156(12883034d)).Put(N.slipGrey, C_156(9079430d)).Put(N.slipDark, C_156(4865590d)).Put(N.slipGrass, C_156(10135146d)).Put(N.lodeHeath, C_156(8293492d)).Put(N.lodeSlate, C_156(7107202d)).Put(N.lodeRust, C_156(9068108d)).Put(N.lodeDark, C_156(3817034d)).Put(N.trunGrass, C_156(11055204d)).Put(N.trunGravel, C_156(11575434d)).Put(N.trunRust, C_156(10119752d)).Put(N.trunDark, C_156(4867136d)).Put(N.woolGrass, C_156(8830050d)).Put(N.woolHeath, C_156(10783408d)).Put(N.woolStone, C_156(11051670d)).Put(N.woolDark, C_156(5921360d)).Put(N.weirGrass, C_156(6989912d)).Put(N.weirMoss, C_156(4885082d)).Put(N.weirStone, C_156(9080968d)).Put(N.weirDark, C_156(4871248d)).Put(N.tindGrass, C_156(11046986d)).Put(N.tindRust, C_156(9071162d)).Put(N.tindRock, C_156(8022618d)).Put(N.tindDark, C_156(4076074d)).Put(N.yearGrass, C_156(6986328d)).Put(N.yearMoss, C_156(11053160d)).Put(N.yearStone, C_156(10129536d)).Put(N.yearDark, C_156(5918792d)).Put(N.ringGrass, C_156(6982254d)).Put(N.ringMoss, C_156(10135658d)).Put(N.ringStone, C_156(9079456d)).Put(N.ringDark, C_156(4737626d)).Put(N.rollGrass, C_156(8030808d)).Put(N.rollHeath, C_156(9071238d)).Put(N.rollRock, C_156(9341050d)).Put(N.rollDark, C_156(5131332d)).Put(N.teeGrass, C_156(9085000d)).Put(N.teeGold, C_156(14202976d)).Put(N.teeClay, C_156(12089422d)).Put(N.teeDark, C_156(5925428d)).Put(N.bubSand, C_156(14208176d)).Put(N.bubCoral, C_156(14715530d)).Put(N.bubTeal, C_156(4889248d)).Put(N.capMoss, C_156(4876878d)).Put(N.capDark, C_156(3030582d)).Put(N.capLilac, C_156(9071258d)).Put(N.sage, C_156(8034950d)).Put(N.sageD, C_156(5139034d)).Put(N.mistStone, C_156(12108992d)).Put(N.amethyst, C_156(8022682d)).Put(N.amethystD, C_156(5128816d)).Put(N.prismTeal, C_156(5941416d)).Put(N.slate, C_156(6976644d)).Put(N.slateDark, C_156(4870754d)).Put(N.stormMoss, C_156(4880986d)).Put(N.sand, C_156(14201978d)).Put(N.sandDark, C_156(11569752d)).Put(N.moonDust, C_156(8290962d)).Put(N.moonDark, C_156(4869730d)).Put(N.moonPale, C_156(11054268d)).Put(N.jungle, C_156(4168250d)).Put(N.jungleB, C_156(2914880d)).Put(N.earth, C_156(10119738d)).Put(N.sunStone, C_156(12092490d)).Put(N.sunVein, C_156(10115626d)).Put(N.sunPath, C_156(14465152d)).Put(N.grassA, C_156(6270524d)).Put(N.grassB, C_156(9424458d)).Put(N.grassC, C_156(4166992d)).Put(N.path, C_156(14268796d)).Put(N.sand, C_156(15128224d)).Put(N.rock, C_156(9273208d)).Put(N.rockDark, C_156(5984608d)).Put(N.rockWarm, C_156(11569770d)).Put(N.flower, C_156(15911244d)).Put(N.mud, C_156(11048826d)).Put(N.reed, C_156(5216874d)).Put(N.basalt, C_156(4866640d)).Put(N.basaltDark, C_156(3024948d)).Put(N.glass, C_156(6970000d)).Put(N.ash, C_156(10128000d)).Put(N.snow, C_156(15660026d)).Put(N.snowShade, C_156(12899046d)).Put(N.iceRock, C_156(6714252d)).Put(N.frostPath, C_156(11452374d)).Put(N.lakeIce, C_156(9417424d)).Put(N.wetSand, C_156(11049072d)).Put(N.seabed, C_156(5208696d)).Put(N.shoreRock, C_156(8026754d)).Put(N.weed, C_156(4160082d)).Put(N.moss, C_156(7311162d)).Put(N.mossDark, C_156(5007916d)).Put(N.bark, C_156(6965808d)).Put(N.brass, C_156(13146696d));
tmpC_159 = (Val)new Three.Color();
FOREST_161 = J.O(L59, J.O(L60, M_flora.SUMMER_26, M_flora.EVERGREEN_25, 5d), J.O(L60, M_flora.AUTUMN_24, M_flora.EVERGREEN_25, 5d), J.O(L60, J.A(5216882d, 5941380d, 7319690d, 9224346d), J.A(3107418d, 3832422d), 3d), J.O(L60, J.A(8367690d, 10009170d, 6986312d), M_flora.EVERGREEN_25, 9d), J.O(L60, J.A(4155994d, 5208664d, 5921414d), M_flora.EVERGREEN_25, 2d), J.O(L60, J.A(9091152d, 14721208d, 14202960d), M_flora.EVERGREEN_25, 9d), J.O(L60, J.A(7314010d, 9087072d, 5933670d), M_flora.EVERGREEN_25, 3d), J.O(L60, J.A(14190122d, 13130280d, 14723130d, 11028522d), M_flora.EVERGREEN_25, 6d), J.O(L60, J.A(11057226d, 9416784d, 13678672d), J.A(4160080d, 4883800d, 5933648d), 2d), J.O(L60, J.A(12611752d, 14190768d, 10119352d, 14721192d), J.A(4872838d, 5921418d), 5d), J.O(L60, J.A(15778000d, 15257824d, 14201048d), J.A(5925504d, 6977680d), 3d));
GROUND_OF_162 = J.O(L61, "sand", "sand", "snow", "snow", "rock", "rock", "rock", "rock", "dust");
FULL_163 = Lib.New_Set(J.A("home", "keep", "main", "perch", "step1", "step2", "crown"));
world_168 = J.O(L62, Val.Null, Val.Null, Val.Null, J.A(), J.A());
FA_169 = J.O(L63, 0d, 0d, 0d, 0d, 0d);
_ = Lib.Quick_grounds(J.F0((_100) => { { Arr t11 = J.It(ISLANDS_127); for (int it11 = 0; it11 < t11.n; it11++) { Val isl_865 = t11.a[it11];
{ if (J.T(J.Get(isl_865, N.id, ref S[417]))) { _ = buildIsland_164(isl_865, default(Val));
}
} } }
return default(Val);
}));
return default(Val);
}
public static Val rng_19(double seed_178) { return Lib.Quick_dice(seed_178);
}
public static Val hash2_23(double x_179, double z_180) { double k_181 = (double)(J.I((double)((uint)J.I((double)(J.I(Lib.Imul(x_179, 73856093d)) ^ J.I(Lib.Imul(z_180, 19349663d)))) >> (J.I(7d) & 31))) & J.I(16383d));
if ((J.Eq(J.At(HX_20, k_181), (Val)(x_179)) && J.Eq(J.At(HZ_21, k_181), (Val)(z_180)))) { return J.At(HV_22, k_181);
}
double s_182 = (Lib.Sin(((x_179 * 127.1d) + (z_180 * 311.7d))) * 43758.5453d);
_ = J.SetK(HX_20, k_181, x_179);
_ = J.SetK(HZ_21, k_181, z_180);
return J.SetK(HV_22, k_181, (s_182 - Math.Floor(s_182)));
}
public static Val vnoise_24(double x_183, double z_184) { double xi_185 = Math.Floor(x_183);
double zi_186 = Math.Floor(z_184);
double fx_187 = (x_183 - xi_185);
double fz_188 = (z_184 - zi_186);
_ = (fx_187 = ((fx_187 * fx_187) * (3d - (2d * fx_187))));
_ = (fz_188 = ((fz_188 * fz_188) * (3d - (2d * fz_188))));
Val a_189 = hash2_23(xi_185, zi_186);
Val b_190 = hash2_23((xi_185 + 1d), zi_186);
Val c_191 = hash2_23(xi_185, (zi_186 + 1d));
Val d_192 = hash2_23((xi_185 + 1d), (zi_186 + 1d));
return J.Add(J.Add(J.Add(a_189, (Val)(((J.N(b_190) - J.N(a_189)) * fx_187))), (Val)(((J.N(c_191) - J.N(a_189)) * fz_188))), (Val)(((J.N(J.Add((Val)(((J.N(a_189) - J.N(b_190)) - J.N(c_191))), d_192)) * fx_187) * fz_188)));
}
public static double fbm_25(double x_193, double z_194) { return J.N(Lib.Quick_fbm(x_193, z_194));
}
public static double g_26(double dx_195, double dz_196, double s_197) => Math.Exp(((-((dx_195 * dx_195) + (dz_196 * dz_196))) / ((2d * s_197) * s_197)));
public static double sstep_27(double a_198, double b_199, double x_200) { double t_201 = Lib.Min(1d, Lib.Max(0d, ((x_200 - a_198) / (b_199 - a_198))));
return ((t_201 * t_201) * (3d - (2d * t_201)));
}
public static double tseg_37(double x_202, double z_203, Val p_204, Val q_205) { double dx_206 = (J.N(J.At(q_205, 0d)) - J.N(J.At(p_204, 0d)));
double dz_207 = (J.N(J.At(q_205, 1d)) - J.N(J.At(p_204, 1d)));
double t_208 = Lib.Max(0d, Lib.Min(1d, ((((x_202 - J.N(J.At(p_204, 0d))) * dx_206) + ((z_203 - J.N(J.At(p_204, 1d))) * dz_207)) / ((dx_206 * dx_206) + (dz_207 * dz_207)))));
return Lib.Hypot(((x_202 - J.N(J.At(p_204, 0d))) - (dx_206 * t_208)), ((z_203 - J.N(J.At(p_204, 1d))) - (dz_207 * t_208)));
}
public static Val yearH_88(double x_211, double z_212) { double d_213 = Lib.Hypot(x_211, z_212);
double dz_214 = Math.Abs((z_212 - J.Zn(YR_87, ref S[418])));
double dp_215 = Lib.Hypot((x_211 - J.Xn(J.Get(YR_87, N.pond, ref S[419]), ref S[420])), (z_212 - J.Zn(J.Get(YR_87, N.pond, ref S[421]), ref S[422])));
Val y_216 = J.Add(J.Get(YR_87, N.@base, ref S[423]), (Val)(((((((fbm_25(((x_211 * 0.06d) + 3d), ((z_212 * 0.06d) + 9d)) - 0.5d) * 1.6d) * sstep_27(6d, 14d, d_213)) * (1d - sstep_27(30d, 40d, d_213))) * sstep_27(J.N(J.Add(J.Get(YR_87, N.edge, ref S[424]), (Val)(1d))), J.N(J.Add(J.Get(YR_87, N.edge, ref S[425]), (Val)(6d))), dz_214)) * sstep_27((J.Gn(J.Get(YR_87, N.pond, ref S[426]), N.r, ref S[427]) + 2d), (J.Gn(J.Get(YR_87, N.pond, ref S[428]), N.r, ref S[429]) + 6d), dp_215))));
_ = (y_216 = J.Add(y_216, (Val)((J.N(J.Get(J.Get(YR_87, N.mesa, ref S[430]), N.h, ref S[431])) * (1d - sstep_27(J.Gn(J.Get(YR_87, N.mesa, ref S[432]), N.r, ref S[433]), (J.Gn(J.Get(YR_87, N.mesa, ref S[434]), N.r, ref S[435]) + 1.2d), Lib.Hypot((x_211 - J.Xn(J.Get(YR_87, N.mesa, ref S[436]), ref S[437])), (z_212 - J.Zn(J.Get(YR_87, N.mesa, ref S[438]), ref S[439])))))))));
_ = (y_216 = J.Add(y_216, (Val)((J.N(J.Get(J.Get(YR_87, N.wall, ref S[440]), N.h, ref S[441])) * (1d - sstep_27(J.Gn(J.Get(YR_87, N.wall, ref S[442]), N.r, ref S[443]), (J.Gn(J.Get(YR_87, N.wall, ref S[444]), N.r, ref S[445]) + 1.2d), Lib.Hypot((x_211 - J.Xn(J.Get(YR_87, N.wall, ref S[446]), ref S[447])), (z_212 - J.Zn(J.Get(YR_87, N.wall, ref S[448]), ref S[449])))))))));
double pk_217 = (1d - sstep_27(J.Gn(J.Get(YR_87, N.pond, ref S[450]), N.r, ref S[451]), (J.Gn(J.Get(YR_87, N.pond, ref S[452]), N.r, ref S[453]) + 2d), dp_215));
if ((pk_217 > 0d)) { _ = (y_216 = (J.N(y_216) - (J.Gn(J.Get(YR_87, N.pond, ref S[454]), N.deep, ref S[455]) * pk_217)));
if (J.T(J.Get(YR_87, N.pondIce, ref S[456]))) { _ = (y_216 = (Val)(Lib.Max(J.N(y_216), J.Gn(YR_87, N.iceY, ref S[457]))));
}
}
if ((x_211 < (J.Gn(YR_87, N.x1, ref S[459]) + 1.5d))) { double k_218 = ((1d - sstep_27(J.Gn(YR_87, N.half, ref S[460]), J.N(J.Get(YR_87, N.edge, ref S[461])), dz_214)) * (1d - sstep_27(J.Gn(YR_87, N.x1, ref S[462]), (J.Gn(YR_87, N.x1, ref S[463]) + 1.5d), x_211)));
if ((k_218 > 0d)) { _ = (y_216 = (J.N(y_216) - (J.Gn(YR_87, N.deep, ref S[464]) * k_218)));
if ((J.T(J.At(J.Get(YR_87, N.ice, ref S[465]), Lib.Max(0d, Math.Floor(((x_211 - J.Gn(YR_87, N.x0, ref S[466])) / 10d))))) && (dz_214 < J.N(J.Add(J.Get(YR_87, N.edge, ref S[468]), (Val)(0.2d)))))) { _ = (y_216 = (Val)(Lib.Max(J.N(y_216), J.Gn(YR_87, N.iceY, ref S[469]))));
}
}
}
return y_216;
}
public static bool yearWet_89(double x_219, double z_220) { return (((x_219 < (J.Gn(YR_87, N.x1, ref S[471]) + 1d)) && (Math.Abs((z_220 - J.Zn(YR_87, ref S[474]))) < J.N(J.Add(J.Get(YR_87, N.edge, ref S[475]), (Val)(0.4d))))) || (Lib.Hypot((x_219 - J.Xn(J.Get(YR_87, N.pond, ref S[482]), ref S[483])), (z_220 - J.Zn(J.Get(YR_87, N.pond, ref S[484]), ref S[485]))) < (J.Gn(J.Get(YR_87, N.pond, ref S[486]), N.r, ref S[487]) + 1.6d)));
}
public static Val woolH_93(double x_221, double z_222) { Val M_223 = J.Get(WO_92, N.mesa, ref S[488]);
Val C_224 = J.Get(WO_92, N.crag, ref S[489]);
double dm_225 = Lib.Hypot((x_221 - J.Xn(M_223, ref S[490])), (z_222 - J.Zn(M_223, ref S[491])));
double dc_226 = Lib.Hypot((x_221 - J.Xn(C_224, ref S[492])), (z_222 - J.Zn(C_224, ref S[493])));
Val y_227 = J.Add(J.Get(WO_92, N.@base, ref S[494]), (Val)((((((((fbm_25(((x_221 * 0.05d) + 11d), ((z_222 * 0.05d) + 4d)) - 0.5d) * 3.2d) * sstep_27(4d, 10d, Lib.Hypot((x_221 - J.Xn(J.Get(WO_92, N.heart, ref S[495]), ref S[496])), (z_222 - J.Zn(J.Get(WO_92, N.heart, ref S[497]), ref S[498]))))) * (1d - sstep_27(34d, 42d, Lib.Hypot(x_221, z_222)))) * sstep_27(J.N(J.Add(J.Get(M_223, N.tr, ref S[499]), (Val)(0.5d))), J.N(J.Add(J.Get(M_223, N.tr, ref S[500]), (Val)(4d))), dm_225)) * sstep_27((J.Gn(C_224, N.r, ref S[501]) + 1d), (J.Gn(C_224, N.r, ref S[502]) + 4d), dc_226)) * sstep_27(2d, 5d, Lib.Hypot((x_221 - J.Xn(J.Get(WO_92, N.rampA, ref S[503]), ref S[504])), (z_222 - J.Zn(J.Get(WO_92, N.rampA, ref S[505]), ref S[506])))))));
_ = (y_227 = (Val)(Lib.Max(Lib.Max(Lib.Max(J.N(y_227), (J.N(J.Get(M_223, N.th, ref S[507])) * (1d - sstep_27(J.N(J.Get(M_223, N.tr, ref S[508])), J.N(J.Add(J.Get(M_223, N.tr, ref S[509]), (Val)(0.6d))), dm_225)))), (J.N(J.Get(M_223, N.h, ref S[510])) * (1d - sstep_27(J.Gn(M_223, N.r, ref S[511]), (J.Gn(M_223, N.r, ref S[512]) + 0.3d), dm_225)))), (J.N(J.Get(C_224, N.h, ref S[513])) * (1d - sstep_27(J.Gn(C_224, N.r, ref S[514]), (J.Gn(C_224, N.r, ref S[515]) + 0.6d), dc_226))))));
{ Val A_228 = J.Get(WO_92, N.rampA, ref S[516]);
Val B_229 = J.Get(WO_92, N.rampB, ref S[517]);
double dx_230 = (J.Xn(B_229, ref S[518]) - J.Xn(A_228, ref S[519]));
double dz_231 = (J.Zn(B_229, ref S[520]) - J.Zn(A_228, ref S[521]));
double L2_232 = ((dx_230 * dx_230) + (dz_231 * dz_231));
double t_233 = ((((x_221 - J.Xn(A_228, ref S[522])) * dx_230) + ((z_222 - J.Zn(A_228, ref S[523])) * dz_231)) / L2_232);
if (((t_233 > (-0.05d)) && (t_233 < 1.1d))) { double tc_234 = Lib.Max(0d, Lib.Min(1d, t_233));
double lat_235 = Lib.Hypot(((x_221 - J.Xn(A_228, ref S[524])) - (dx_230 * tc_234)), ((z_222 - J.Zn(A_228, ref S[525])) - (dz_231 * tc_234)));
double w_236 = (1d - sstep_27(1.5d, 2.1d, lat_235));
_ = (y_227 = (Val)(Lib.Max(J.N(y_227), J.N(J.Add(y_227, (Val)(((J.N(J.Add(J.Get(WO_92, N.@base, ref S[526]), (Val)(((J.N(J.Get(M_223, N.th, ref S[527])) - J.N(J.Get(WO_92, N.@base, ref S[528]))) * tc_234)))) - J.N(y_227)) * w_236)))))));
}
}
return y_227;
}
public static double lodeH_96(double x_237, double z_238) { Val C_239 = J.Get(LD_95, N.court, ref S[529]);
Val K_240 = J.Get(LD_95, N.crag, ref S[530]);
Val A_241 = J.Get(LD_95, N.arch, ref S[531]);
Val Gd_242 = J.Get(LD_95, N.guard, ref S[532]);
double dc_243 = Lib.Max(Math.Abs((x_237 - J.Xn(C_239, ref S[533]))), Math.Abs((z_238 - J.Zn(C_239, ref S[534]))));
double dg_244 = Lib.Hypot((x_237 - J.Xn(Gd_242, ref S[535])), (z_238 - J.Zn(Gd_242, ref S[536])));
double dk_245 = Lib.Hypot((x_237 - J.Xn(K_240, ref S[537])), (z_238 - J.Zn(K_240, ref S[538])));
Val y_246 = J.Add(J.Get(LD_95, N.@base, ref S[539]), (Val)((((fbm_25(((x_237 * 0.05d) + 11d), ((z_238 * 0.05d) + 41d)) - 0.5d) * 1.4d) * (1d - sstep_27(34d, 42d, Lib.Hypot(x_237, z_238))))));
{ Arr t12 = (kept315 ??= J.It(J.A(J.A((-4d), (-6d), 4d, 1.8d), J.A(6d, (-24d), 3.5d, 1.6d), J.A(34d, 20d, 3d, 1.4d), J.A((-10d), 34d, 3d, 1.2d)))); for (int it12 = 0; it12 < t12.n; it12++) { Val kx_247 = J.At(t12.a[it12], 0d);
Val kz_248 = J.At(t12.a[it12], 1d);
Val kr_249 = J.At(t12.a[it12], 2d);
Val kh_250 = J.At(t12.a[it12], 3d);
{ _ = (y_246 = J.Add(y_246, (Val)((J.N(kh_250) * (1d - sstep_27((J.N(kr_249) * 0.4d), J.N(kr_249), Lib.Hypot((x_237 - J.N(kx_247)), (z_238 - J.N(kz_248)))))))));
} } }
_ = (y_246 = J.Add(y_246, (Val)(((J.N(J.Get(LD_95, N.@base, ref S[540])) - J.N(y_246)) * (1d - sstep_27((J.Gn(C_239, N.half, ref S[541]) + 1d), (J.Gn(C_239, N.half, ref S[542]) + 4d), dc_243))))));
_ = (y_246 = J.Add(y_246, (Val)((((J.N(J.Get(LD_95, N.@base, ref S[543])) - J.N(y_246)) * (1d - sstep_27(8d, 11d, dg_244))) * 0.85d))));
_ = (y_246 = J.Add(y_246, (Val)(((J.N(J.Get(LD_95, N.@base, ref S[544])) - J.N(y_246)) * (1d - sstep_27(5d, 8d, Lib.Hypot((x_237 - J.Xn(A_241, ref S[545])), (z_238 - J.Zn(A_241, ref S[546])))))))));
_ = (y_246 = J.Add(y_246, (Val)(((J.N(J.Get(LD_95, N.@base, ref S[547])) - J.N(y_246)) * (1d - sstep_27((J.Gn(K_240, N.r, ref S[548]) + 1d), (J.Gn(K_240, N.r, ref S[549]) + 5d), dk_245))))));
return Lib.Max(J.N(y_246), J.N(J.Add(J.Get(LD_95, N.@base, ref S[550]), (Val)((J.N(J.Get(K_240, N.h, ref S[551])) * (1d - sstep_27(J.Gn(K_240, N.r, ref S[552]), (J.Gn(K_240, N.r, ref S[553]) + 0.25d), dk_245)))))));
}
public static double slipH_98(double x_251, double z_252) { Val M_253 = J.Get(SD_97, N.mesa, ref S[554]);
double dm_254 = Lib.Hypot((x_251 - J.Xn(M_253, ref S[555])), (z_252 - J.Zn(M_253, ref S[556])));
Val y_255 = J.Add(J.Get(SD_97, N.@base, ref S[557]), (Val)((((fbm_25(((x_251 * 0.06d) + 31d), ((z_252 * 0.06d) + 7d)) - 0.5d) * 1.6d) * (1d - sstep_27(34d, 42d, Lib.Hypot(x_251, z_252))))));
{ Arr t13 = (kept316 ??= J.It(J.A(J.A((-14d), (-6d), 3.4d), J.A(4d, 6d, 2.6d), J.A((-26d), 14d, 3d), J.A(18d, 30d, 2.4d), J.A((-6d), (-22d), 2.8d)))); for (int it13 = 0; it13 < t13.n; it13++) { Val kx_257 = J.At(t13.a[it13], 0d);
Val kz_258 = J.At(t13.a[it13], 1d);
Val kr_259 = J.At(t13.a[it13], 2d);
{ _ = (y_255 = (J.N(y_255) - (0.9d * (1d - sstep_27((J.N(kr_259) * 0.5d), J.N(kr_259), Lib.Hypot((x_251 - J.N(kx_257)), (z_252 - J.N(kz_258))))))));
} } }
{ Arr t14 = J.It(J.Get(SD_97, N.flat, ref S[558])); for (int it14 = 0; it14 < t14.n; it14++) { Val fx_260 = J.At(t14.a[it14], 0d);
Val fz_261 = J.At(t14.a[it14], 1d);
Val fr_262 = J.At(t14.a[it14], 2d);
{ _ = (y_255 = J.Add(y_255, (Val)(((J.N(J.Get(SD_97, N.@base, ref S[559])) - J.N(y_255)) * (1d - sstep_27((J.N(fr_262) * 0.7d), J.N(fr_262), Lib.Hypot((x_251 - J.N(fx_260)), (z_252 - J.N(fz_261)))))))));
} } }
Val Gd_256 = J.Get(SD_97, N.guard, ref S[560]);
_ = (y_255 = J.Add(y_255, (Val)((((J.N(J.Get(SD_97, N.@base, ref S[561])) - J.N(y_255)) * (1d - sstep_27(9d, 12d, Lib.Hypot((x_251 - J.Xn(Gd_256, ref S[562])), (z_252 - J.Zn(Gd_256, ref S[563])))))) * 0.9d))));
return Lib.Max(J.N(y_255), J.N(J.Add(J.Get(SD_97, N.@base, ref S[564]), (Val)((J.N(J.Get(M_253, N.h, ref S[565])) * (1d - sstep_27(J.Gn(M_253, N.r, ref S[566]), (J.Gn(M_253, N.r, ref S[567]) + 0.25d), dm_254)))))));
}
public static bool mumBare_101(double lx_263, double lz_264) { double x_265 = default(double);
double z_266 = default(double);
x_265 = (lx_263 * SC_28);
z_266 = (lz_264 * SC_28);
if (J.T(J.M(MUM_BARE_100, N.some, ref S[568], J.F1((_114, p114_0) => { Val x0_267 = J.At(p114_0, 0d);
Val x1_268 = J.At(p114_0, 1d);
Val z0_269 = J.At(p114_0, 2d);
Val z1_270 = J.At(p114_0, 3d);
return (Val)(((((x_265 > (J.N(x0_267) - 0.6d)) && (x_265 < J.N(J.Add(x1_268, (Val)(0.6d))))) && (z_266 > (J.N(z0_269) - 0.6d))) && (z_266 < J.N(J.Add(z1_270, (Val)(0.6d)))))); })))) { return true;
}
return ((Lib.Hypot((x_265 - 48d), (z_266 + 9.6d)) < 10.6d) || (Lib.Hypot((x_265 + 35.2d), (z_266 + 24d)) < 15d));
}
public static double mumH_102(double x_271, double z_272) { Val T_273 = J.Get(MF_99, N.tor, ref S[569]);
Val y_274 = J.Add(J.Get(MF_99, N.@base, ref S[570]), (Val)((((fbm_25(((x_271 * 0.05d) + 71d), ((z_272 * 0.05d) + 29d)) - 0.5d) * 2d) * (1d - sstep_27(34d, 42d, Lib.Hypot(x_271, z_272))))));
{ Arr t16 = J.It(J.Get(MF_99, N.flat, ref S[571])); for (int it16 = 0; it16 < t16.n; it16++) { Val fx_275 = J.At(t16.a[it16], 0d);
Val fz_276 = J.At(t16.a[it16], 1d);
Val fr_277 = J.At(t16.a[it16], 2d);
{ _ = (y_274 = J.Add(y_274, (Val)(((J.N(J.Get(MF_99, N.@base, ref S[572])) - J.N(y_274)) * (1d - sstep_27((J.N(fr_277) * 0.7d), J.N(fr_277), Lib.Hypot((x_271 - J.N(fx_275)), (z_272 - J.N(fz_276)))))))));
} } }
return Lib.Max(J.N(y_274), J.N(J.Add(J.Get(MF_99, N.@base, ref S[573]), (Val)((J.N(J.Get(T_273, N.h, ref S[574])) * (1d - sstep_27(J.Gn(T_273, N.r, ref S[575]), (J.Gn(T_273, N.r, ref S[576]) + 0.25d), Lib.Hypot((x_271 - J.Xn(T_273, ref S[577])), (z_272 - J.Zn(T_273, ref S[578]))))))))));
}
public static Val glissRect_105(Val R_280) { Val had_281 = J.GetK(glissRects_104, R_280);
if (J.T(had_281)) { return had_281;
}
Val r_282 = J.GetK(J.Get(GL_103, N.rinks, ref S[579]), R_280);
double w_283 = (J.Len(J.At(J.Get(r_282, N.rows, ref S[580]), 0d)) * J.Gn(GL_103, N.CS, ref S[581]));
double h_284 = (J.Len(J.Get(r_282, N.rows, ref S[582])) * J.Gn(GL_103, N.CS, ref S[583]));
return J.SetK(glissRects_104, R_280, J.O(L31, J.Get(r_282, N.x0, ref S[584]), (J.Gn(r_282, N.x0, ref S[585]) + w_283), J.Get(r_282, N.z0, ref S[586]), (J.Gn(r_282, N.z0, ref S[587]) + h_284)));
}
public static double glissMere_106(double x_285, double z_286) { Val M_287 = J.Get(GL_103, N.mere, ref S[588]);
double d_288 = ((Lib.Hypot((x_285 / J.Gn(M_287, N.ax, ref S[589])), ((z_286 - J.Zn(M_287, ref S[590])) / J.Gn(M_287, N.az, ref S[591]))) - 1d) * Lib.Min(J.Gn(M_287, N.ax, ref S[592]), J.Gn(M_287, N.az, ref S[593])));
{ Arr t17 = (kept317 ??= J.It(J.A("east", "north", "lead", "arena"))); for (int it17 = 0; it17 < t17.n; it17++) { Val k_289 = t17.a[it17];
{ Val R_290 = glissRect_105(k_289);
_ = (d_288 = Lib.Min(d_288, Lib.Max(Lib.Max(Lib.Max(((J.Gn(R_290, N.x0, ref S[594]) - 1.5d) - x_285), ((x_285 - J.Gn(R_290, N.x1, ref S[595])) - 1.5d)), ((J.Gn(R_290, N.z0, ref S[596]) - 1.5d) - z_286)), ((z_286 - J.Gn(R_290, N.z1, ref S[597])) - 1.5d))));
} } }
return d_288;
}
public static bool glissOnIce_107(double x_291, double z_292) { return (glissMere_106((x_291 - J.Xn(GLISS_54, ref S[600])), (z_292 - J.Zn(GLISS_54, ref S[601]))) < 0.5d);
}
public static Val glissH_108(double lx_293, double lz_294) { double x_295 = (lx_293 * SC_28);
double z_296 = (lz_294 * SC_28);
double r_297 = Lib.Hypot(x_295, z_296);
Val y_298 = J.Add(J.Get(GL_103, N.@base, ref S[602]), (Val)(((((fbm_25(((lx_293 * 0.06d) + 13d), ((lz_294 * 0.06d) + 41d)) - 0.5d) * 2.6d) * sstep_27(6d, 12d, Lib.Hypot((x_295 - J.Xn(J.Get(GL_103, N.heart, ref S[603]), ref S[604])), (z_296 - J.Zn(J.Get(GL_103, N.heart, ref S[605]), ref S[606]))))) * (1d - sstep_27(64d, 76d, r_297)))));
_ = (y_298 = J.Add(y_298, (Val)((((3.2d * g_26((x_295 + 30d), (z_296 + 66d), 7d)) + (2.6d * g_26((x_295 - 58d), (z_296 + 40d), 6d))) + (2.2d * g_26((x_295 - 64d), (z_296 - 30d), 5d))))));
_ = (y_298 = J.Add(J.Get(GL_103, N.ice, ref S[607]), (Val)(((J.N(y_298) - J.N(J.Get(GL_103, N.ice, ref S[608]))) * sstep_27(0d, 5d, glissMere_106(x_295, z_296))))));
Val H_299 = glissRect_105((Val)("ivo"));
Val D_300 = J.Get(GL_103, N.dock, ref S[609]);
{ Arr t18 = J.It(J.A(J.A(H_299, J.Get(GL_103, N.@base, ref S[610])), J.A(D_300, J.Get(GL_103, N.deck, ref S[611])))); for (int it18 = 0; it18 < t18.n; it18++) { Val Q_301 = J.At(t18.a[it18], 0d);
Val lv_302 = J.At(t18.a[it18], 1d);
{ double d_303 = Lib.Max(Lib.Max(Lib.Max((J.Gn(Q_301, N.x0, ref S[612]) - x_295), (x_295 - J.Gn(Q_301, N.x1, ref S[613]))), (J.Gn(Q_301, N.z0, ref S[614]) - z_296)), (z_296 - J.Gn(Q_301, N.z1, ref S[615])));
_ = (y_298 = J.Add(lv_302, (Val)(((J.N(y_298) - J.N(lv_302)) * sstep_27(1d, 4d, d_303)))));
} } }
return y_298;
}
public static double spanH_110(double x_304, double z_305) { Val M_306 = J.Get(SP_109, N.mesa, ref S[616]);
Val Cg_307 = J.Get(SP_109, N.crag, ref S[617]);
Val Hl_308 = J.Get(SP_109, N.hill, ref S[618]);
Val y_309 = J.Add(J.Get(SP_109, N.@base, ref S[619]), (Val)((((fbm_25(((x_304 * 0.05d) + 51d), ((z_305 * 0.05d) + 17d)) - 0.5d) * 2.2d) * (1d - sstep_27(34d, 42d, Lib.Hypot(x_304, z_305))))));
{ Arr t19 = J.It(J.Get(SP_109, N.flat, ref S[620])); for (int it19 = 0; it19 < t19.n; it19++) { Val fx_311 = J.At(t19.a[it19], 0d);
Val fz_312 = J.At(t19.a[it19], 1d);
Val fr_313 = J.At(t19.a[it19], 2d);
{ _ = (y_309 = J.Add(y_309, (Val)(((J.N(J.Get(SP_109, N.@base, ref S[621])) - J.N(y_309)) * (1d - sstep_27((J.N(fr_313) * 0.7d), J.N(fr_313), Lib.Hypot((x_304 - J.N(fx_311)), (z_305 - J.N(fz_312)))))))));
} } }
double dh_310 = Lib.Hypot((x_304 - J.Xn(Hl_308, ref S[622])), (z_305 - J.Zn(Hl_308, ref S[623])));
if ((dh_310 < J.Gn(Hl_308, N.r, ref S[625]))) { _ = (y_309 = (Val)(Lib.Max(J.N(y_309), J.N(J.Add(J.Get(SP_109, N.@base, ref S[626]), (Val)((J.N(J.Get(Hl_308, N.h, ref S[627])) * (0.5d + (0.5d * Lib.Cos(((Math.PI * dh_310) / J.Gn(Hl_308, N.r, ref S[628]))))))))))));
}
_ = (y_309 = (Val)(Lib.Max(J.N(y_309), J.N(J.Add(J.Get(SP_109, N.@base, ref S[629]), (Val)((J.N(J.Get(M_306, N.h, ref S[630])) * (1d - sstep_27(J.Gn(M_306, N.r, ref S[631]), (J.Gn(M_306, N.r, ref S[632]) + 0.25d), Lib.Hypot((x_304 - J.Xn(M_306, ref S[633])), (z_305 - J.Zn(M_306, ref S[634]))))))))))));
return Lib.Max(J.N(y_309), J.N(J.Add(J.Get(SP_109, N.@base, ref S[635]), (Val)((J.N(J.Get(Cg_307, N.h, ref S[636])) * (1d - sstep_27(J.Gn(Cg_307, N.r, ref S[637]), (J.Gn(Cg_307, N.r, ref S[638]) + 0.25d), Lib.Hypot((x_304 - J.Xn(Cg_307, ref S[639])), (z_305 - J.Zn(Cg_307, ref S[640]))))))))));
}
public static Val swayH_112(double x_314, double z_315) { Val y_316 = J.Add(J.Get(SW_111, N.@base, ref S[641]), (Val)((((fbm_25(((x_314 * 0.05d) + 11d), ((z_315 * 0.05d) + 3d)) - 0.5d) * 2d) * (1d - sstep_27(34d, 42d, Lib.Hypot(x_314, z_315))))));
{ Arr t20 = (kept318 ??= J.It(J.A(J.A((-6d), 8d, 0.6d), J.A(12d, 14d, 2.1d), J.A((-28d), (-4d), 1.2d), J.A(8d, (-26d), 2.6d), J.A(30d, 24d, 0.3d)))); for (int it20 = 0; it20 < t20.n; it20++) { Val rx_317 = J.At(t20.a[it20], 0d);
Val rz_318 = J.At(t20.a[it20], 1d);
Val ra_319 = J.At(t20.a[it20], 2d);
{ double dx_320 = (x_314 - J.N(rx_317));
double dz_321 = (z_315 - J.N(rz_318));
double along_322 = ((dx_320 * Lib.Cos(J.N(ra_319))) + (dz_321 * Lib.Sin(J.N(ra_319))));
double across_323 = (((-dx_320) * Lib.Sin(J.N(ra_319))) + (dz_321 * Lib.Cos(J.N(ra_319))));
_ = (y_316 = J.Add(y_316, (Val)(((0.7d * (1d - sstep_27(0.4d, 1.4d, Math.Abs(across_323)))) * (1d - sstep_27(4d, 9d, Math.Abs(along_322)))))));
} } }
{ Arr t21 = J.It(J.Get(SW_111, N.flat, ref S[642])); for (int it21 = 0; it21 < t21.n; it21++) { Val fx_324 = J.At(t21.a[it21], 0d);
Val fz_325 = J.At(t21.a[it21], 1d);
Val fr_326 = J.At(t21.a[it21], 2d);
{ _ = (y_316 = J.Add(y_316, (Val)(((J.N(J.Get(SW_111, N.@base, ref S[643])) - J.N(y_316)) * (1d - sstep_27((J.N(fr_326) * 0.7d), J.N(fr_326), Lib.Hypot((x_314 - J.N(fx_324)), (z_315 - J.N(fz_325)))))))));
} } }
return y_316;
}
public static double trunH_113(double x_327, double z_328) { Val M_329 = J.Get(TR_94, N.mesa, ref S[644]);
Val D_330 = J.Get(TR_94, N.depot, ref S[645]);
double dm_331 = Lib.Hypot((x_327 - J.Xn(M_329, ref S[646])), (z_328 - J.Zn(M_329, ref S[647])));
double dd_332 = Lib.Hypot((x_327 - J.Xn(D_330, ref S[648])), (z_328 - J.Zn(D_330, ref S[649])));
Val y_333 = J.Add(J.Get(TR_94, N.@base, ref S[650]), (Val)(((((fbm_25(((x_327 * 0.04d) + 31d), ((z_328 * 0.04d) + 7d)) - 0.5d) * 1.1d) * (1d - sstep_27(34d, 42d, Lib.Hypot(x_327, z_328)))) * sstep_27((J.Gn(M_329, N.r, ref S[651]) + 1d), (J.Gn(M_329, N.r, ref S[652]) + 4d), dm_331))));
_ = (y_333 = J.Add(y_333, (Val)((J.N(J.Get(D_330, N.h, ref S[653])) * (1d - sstep_27(J.Gn(D_330, N.r0, ref S[654]), J.N(J.Get(D_330, N.r1, ref S[655])), dd_332))))));
return Lib.Max(J.N(y_333), (J.N(J.Get(M_329, N.h, ref S[656])) * (1d - sstep_27(J.Gn(M_329, N.r, ref S[657]), (J.Gn(M_329, N.r, ref S[658]) + 0.3d), dm_331))));
}
public static Val weirH_114(double x_334, double z_335) { double d_336 = Lib.Hypot((x_334 - J.Xn(J.Get(WF_91, N.c, ref S[659]), ref S[660])), (z_335 - J.Zn(J.Get(WF_91, N.c, ref S[661]), ref S[662])));
Val y_337 = J.Add(J.Get(WF_91, N.@base, ref S[663]), (Val)(((((fbm_25(((x_334 * 0.06d) + 3d), ((z_335 * 0.06d) + 9d)) - 0.5d) * 1.4d) * sstep_27((J.Gn(J.Get(WF_91, N.t1, ref S[664]), N.r, ref S[665]) + 2d), (J.Gn(J.Get(WF_91, N.t1, ref S[666]), N.r, ref S[667]) + 6d), d_336)) * (1d - sstep_27(36d, 42d, Lib.Hypot(x_334, z_335))))));
_ = (y_337 = J.Add(y_337, (Val)(((J.N(J.Get(J.Get(WF_91, N.t1, ref S[668]), N.h, ref S[669])) - J.N(J.Get(WF_91, N.@base, ref S[670]))) * (1d - sstep_27(J.Gn(J.Get(WF_91, N.t1, ref S[671]), N.r, ref S[672]), (J.Gn(J.Get(WF_91, N.t1, ref S[673]), N.r, ref S[674]) + 0.8d), d_336))))));
_ = (y_337 = J.Add(y_337, (Val)(((J.N(J.Get(J.Get(WF_91, N.sum, ref S[675]), N.h, ref S[676])) - J.N(J.Get(J.Get(WF_91, N.t1, ref S[677]), N.h, ref S[678]))) * (1d - sstep_27(J.Gn(J.Get(WF_91, N.sum, ref S[679]), N.r, ref S[680]), (J.Gn(J.Get(WF_91, N.sum, ref S[681]), N.r, ref S[682]) + 0.8d), d_336))))));
return y_337;
}
public static Val tindH_115(double x_338, double z_339) { Val y_340 = J.Add(J.Get(TF_90, N.@base, ref S[683]), (Val)(((((fbm_25(((x_338 * 0.05d) + 7d), ((z_339 * 0.05d) + 2d)) - 0.5d) * 2.4d) * sstep_27(5d, 12d, Lib.Hypot((x_338 - J.Xn(J.Get(TF_90, N.heart, ref S[684]), ref S[685])), (z_339 - J.Zn(J.Get(TF_90, N.heart, ref S[686]), ref S[687]))))) * (1d - sstep_27(34d, 42d, Lib.Hypot(x_338, z_339))))));
_ = (y_340 = J.Add(y_340, (Val)((J.N(J.Get(J.Get(TF_90, N.mesa, ref S[688]), N.h, ref S[689])) * (1d - sstep_27(J.Gn(J.Get(TF_90, N.mesa, ref S[690]), N.r, ref S[691]), (J.Gn(J.Get(TF_90, N.mesa, ref S[692]), N.r, ref S[693]) + 1.2d), Lib.Hypot((x_338 - J.Xn(J.Get(TF_90, N.mesa, ref S[694]), ref S[695])), (z_339 - J.Zn(J.Get(TF_90, N.mesa, ref S[696]), ref S[697])))))))));
return y_340;
}
public static double wickField_117(double x_341, double z_342) { double k_343 = 0d;
{ Arr t22 = J.It(J.Get(WICK_116, N.fields, ref S[698])); for (int it22 = 0; it22 < t22.n; it22++) { Val cx_344 = J.At(t22.a[it22], 0d);
Val cz_345 = J.At(t22.a[it22], 1d);
Val a_346 = J.At(t22.a[it22], 2d);
Val b_347 = J.At(t22.a[it22], 3d);
Val r_348 = J.At(t22.a[it22], 4d);
{ double dx_349 = (x_341 - J.N(cx_344));
double dz_350 = (z_342 - J.N(cz_345));
double u_351 = (((dx_349 * Lib.Cos(J.N(r_348))) + (dz_350 * Lib.Sin(J.N(r_348)))) / J.N(a_346));
double w_352 = (((dz_350 * Lib.Cos(J.N(r_348))) - (dx_349 * Lib.Sin(J.N(r_348)))) / J.N(b_347));
_ = (k_343 = Lib.Max(k_343, (1d - sstep_27(0.86d, 1.02d, Lib.Max(Math.Abs(u_351), Math.Abs(w_352))))));
} } }
return k_343;
}
public static double wickH_118(Val x_353, Val z_354) { double d_355 = Lib.Hypot((J.N(x_353) - J.Xn(J.Get(WICK_116, N.square, ref S[699]), ref S[700])), (J.N(z_354) - J.Zn(J.Get(WICK_116, N.square, ref S[701]), ref S[702])));
Val b_356 = J.Get(WICK_116, N.bluff, ref S[703]);
Val m_357 = J.Get(WICK_116, N.mill, ref S[704]);
double flat_358 = (sstep_27(26d, 46d, d_355) * sstep_27((J.Gn(b_356, N.r, ref S[705]) + 1d), (J.Gn(b_356, N.r, ref S[706]) + 16d), Lib.Hypot((J.N(x_353) - J.Xn(b_356, ref S[707])), (J.N(z_354) - J.Zn(b_356, ref S[708])))));
return ((((((((fbm_25(((J.N(x_353) * 0.035d) + 21d), ((J.N(z_354) * 0.035d) + 9d)) - 0.5d) * 9d) * flat_358) + (15d * g_26((J.N(x_353) - J.Xn(m_357, ref S[709])), (J.N(z_354) - J.Zn(m_357, ref S[710])), 17d))) + (J.N(J.Get(b_356, N.h, ref S[711])) * (1d - sstep_27(J.Gn(b_356, N.r, ref S[712]), (J.Gn(b_356, N.r, ref S[713]) + 5d), (Lib.Hypot((J.N(x_353) - J.Xn(b_356, ref S[714])), (J.N(z_354) - J.Zn(b_356, ref S[715]))) + ((fbm_25((J.N(x_353) * 0.12d), (J.N(z_354) * 0.12d)) - 0.5d) * 5d)))))) + (7d * g_26(J.N(J.Add(x_353, (Val)(66d))), (J.N(z_354) - 58d), 14d))) + (5d * g_26((J.N(x_353) - 66d), (J.N(z_354) - 52d), 12d))) - (4d * g_26((J.N(x_353) - 20d), J.N(J.Add(z_354, (Val)(58d))), 9d)));
}
public static double reedH_120(Val x_359, Val z_360) { double d_361 = Lib.Hypot(J.N(x_359), J.N(z_360));
double n_362 = (fbm_25(((J.N(x_359) * 0.09d) + 3d), ((J.N(z_360) * 0.09d) + 8d)) - 0.5d);
double y_363 = (((-6d) + (n_362 * 2.4d)) + ((8d + (n_362 * 5d)) * sstep_27(133d, 143d, d_361)));
{ Arr t23 = J.It((Val)J.A0().Add(J.A(J.X(J.Get(REED_119, N.harbour, ref S[716]), ref S[717]), J.Z(J.Get(REED_119, N.harbour, ref S[718]), ref S[719]), J.Get(J.Get(REED_119, N.harbour, ref S[720]), N.r, ref S[721]), J.Get(J.Get(REED_119, N.harbour, ref S[722]), N.h, ref S[723]))).Add(J.A(J.X(J.Get(REED_119, N.lamp, ref S[724]), ref S[725]), J.Z(J.Get(REED_119, N.lamp, ref S[726]), ref S[727]), J.Get(J.Get(REED_119, N.lamp, ref S[728]), N.r, ref S[729]), J.Get(J.Get(REED_119, N.lamp, ref S[730]), N.h, ref S[731]))).AddAll(J.Get(REED_119, N.shoals, ref S[732]))); for (int it23 = 0; it23 < t23.n; it23++) { Val cx_364 = J.At(t23.a[it23], 0d);
Val cz_365 = J.At(t23.a[it23], 1d);
Val r_366 = J.At(t23.a[it23], 2d);
Val h_367 = J.At(t23.a[it23], 3d);
{ double e_368 = (Lib.Hypot((J.N(x_359) - J.N(cx_364)), (J.N(z_360) - J.N(cz_365))) + (n_362 * 5d));
if ((e_368 > (J.N(r_366) * 1.4d))) { continue;
}
double k_369 = (1d - sstep_27((J.N(r_366) * 0.62d), (J.N(r_366) * 1.3d), e_368));
_ = (y_363 = Lib.Max(y_363, (y_363 + ((J.N(J.Add(h_367, (Val)((n_362 * ((J.N(r_366) > 20d) ? 0.6d : 1.6d))))) - y_363) * k_369))));
} } }
return y_363;
}
public static double downH_122(Val x_370, Val z_371) { double d_372 = Lib.Hypot(J.N(x_370), J.N(z_371));
double hx_373 = (J.N(x_370) - J.Xn(J.Get(DOWN_121, N.horn, ref S[733]), ref S[734]));
double hz_374 = (J.N(z_371) - J.Zn(J.Get(DOWN_121, N.horn, ref S[735]), ref S[736]));
double y_375 = (((13d + (6.2d * Lib.Sin(((J.N(x_370) * 0.084d) + (0.7d * Lib.Sin((J.N(z_371) * 0.031d))))))) + (4.6d * Lib.Sin((((J.N(z_371) * 0.078d) + 1.2d) + (0.6d * Lib.Sin((J.N(x_370) * 0.027d))))))) + (14d * Math.Exp(((-((hx_373 * hx_373) + (hz_374 * hz_374))) / 1100d))));
_ = (y_375 += ((8d - y_375) * sstep_27(138d, 156d, d_372)));
double k_376 = (1d - sstep_27((J.Gn(J.Get(DOWN_121, N.hark, ref S[737]), N.r, ref S[738]) * 0.8d), (J.Gn(J.Get(DOWN_121, N.hark, ref S[739]), N.r, ref S[740]) * 1.9d), Lib.Hypot((J.N(x_370) - J.Xn(J.Get(DOWN_121, N.hark, ref S[741]), ref S[742])), (J.N(z_371) - J.Zn(J.Get(DOWN_121, N.hark, ref S[743]), ref S[744])))));
return (y_375 + ((9d - y_375) * k_376));
}
public static double hollH_124(Val x_377, Val z_378) { double d_379 = Lib.Hypot(J.N(x_377), J.N(z_378));
double n_380 = (fbm_25(((J.N(x_377) * 0.05d) + 11d), ((J.N(z_378) * 0.05d) + 4d)) - 0.5d);
double y_381 = ((n_380 * 2d) + ((7.4d + (n_380 * 3d)) * sstep_27(66d, 88d, d_379)));
{ Arr t24 = J.It((Val)J.A0().Add(J.A(J.X(J.Get(HOLL_123, N.well, ref S[745]), ref S[746]), J.Z(J.Get(HOLL_123, N.well, ref S[747]), ref S[748]), J.Get(J.Get(HOLL_123, N.well, ref S[749]), N.r, ref S[750]), J.Get(J.Get(HOLL_123, N.well, ref S[751]), N.h, ref S[752]))).Add(J.A(J.X(J.Get(HOLL_123, N.street, ref S[753]), ref S[754]), J.Z(J.Get(HOLL_123, N.street, ref S[755]), ref S[756]), J.Get(J.Get(HOLL_123, N.street, ref S[757]), N.r, ref S[758]), J.Get(J.Get(HOLL_123, N.street, ref S[759]), N.h, ref S[760]))).AddAll(J.Get(HOLL_123, N.dry, ref S[761]))); for (int it24 = 0; it24 < t24.n; it24++) { Val cx_382 = J.At(t24.a[it24], 0d);
Val cz_383 = J.At(t24.a[it24], 1d);
Val r_384 = J.At(t24.a[it24], 2d);
Val h_385 = J.At(t24.a[it24], 3d);
{ double k_386 = (1d - sstep_27((J.N(r_384) * 0.75d), (J.N(r_384) * 1.5d), Lib.Hypot((J.N(x_377) - J.N(cx_382)), (J.N(z_378) - J.N(cz_383)))));
_ = (y_381 += ((J.N(h_385) - y_381) * k_386));
} } }
return y_381;
}
public static double fairH_126(Val x_387, Val z_388) { double d_389 = Lib.Hypot(J.N(x_387), J.N(z_388));
return (2.5d + (((fbm_25(((J.N(x_387) * 0.04d) + 2d), ((J.N(z_388) * 0.04d) + 7d)) - 0.5d) * 3d) * sstep_27(48d, 84d, d_389)));
}
public static Val LEVEL_OF_131(Val id_596) { Val r_597 = J.GetK(REGION_130, id_596);
return (J.Eq(r_597, (Val)("arena")) ? (Val)("hush") : r_597);
}
public static Val levelSees_133(Val level_599) { Val r_600 = J.M(ROADS_128, N.find, ref S[762], J.F1((_133, x_601) => (Val)(J.Eq((Val)(("road-" + J.S(J.Get(x_601, N.to, ref S[763])))), level_599))));
if (J.T(r_600)) { return Lib.New_Set(J.A(level_599, J.Get(r_600, N.from, ref S[764]), J.Get(r_600, N.to, ref S[765])));
}
return Lib.New_Set((Val)J.A0().Add(level_599).AddAll(J.M(J.M(ROADS_128, N.filter, ref S[766], J.F1((_134, x_602) => (Val)((J.Eq(J.Get(x_602, N.from, ref S[767]), level_599) || J.Eq(J.Get(x_602, N.to, ref S[768]), level_599))))), N.map, ref S[769], J.F1((_135, x_603) => (Val)(("road-" + J.S(J.Get(x_603, N.to, ref S[770]))))))));
}
public static Val levelAt_134(double x_604, double z_605, double margin_606) { double best_607 = 1000000000d;
Val id_608 = Val.Null;
{ Arr t26 = J.It(ISLANDS_127); for (int it26 = 0; it26 < t26.n; it26++) { Val isl_609 = t26.a[it26];
{ double d_610 = (Lib.Hypot((x_604 - J.Gn(isl_609, N.cx, ref S[771])), (z_605 - J.Gn(isl_609, N.cz, ref S[772]))) - (J.N(J.Get(isl_609, N.R, ref S[773])) * J.N((J.T(out Val t27, J.Get(isl_609, N.S, ref S[774])) ? t27 : (Val)(1d)))));
if ((d_610 < best_607)) { _ = (best_607 = d_610);
_ = (id_608 = J.Get(isl_609, N.id, ref S[775]));
}
} } }
return ((best_607 < margin_606) ? LEVEL_OF_131(id_608) : Val.Null);
}
public static Val regionAt_135(double x_611, double z_612, Val p137_2) { Val yRef_613 = J.Def(p137_2) ? p137_2 : (Val)(1000000000d);
double best_614 = (-double.PositiveInfinity);
Val id_615 = Val.Null;
{ Arr t28 = J.It(nearIsles_142(x_611, z_612)); for (int it28 = 0; it28 < t28.n; it28++) { Val isl_616 = t28.a[it28];
{ Val S_617 = (J.T(out Val t29, J.Get(isl_616, N.S, ref S[776])) ? t29 : (Val)(1d));
double lx_618 = ((x_611 - J.Gn(isl_616, N.cx, ref S[777])) / J.N(S_617));
double lz_619 = ((z_612 - J.Gn(isl_616, N.cz, ref S[778])) / J.N(S_617));
double r2_620 = ((lx_618 * lx_618) + (lz_619 * lz_619));
if (((r2_620 > ((J.N(J.Get(isl_616, N.R, ref S[781])) * J.N(J.Get(isl_616, N.R, ref S[782]))) * 1.5d)) || (Math.Sqrt(r2_620) > edgeR_137(isl_616, Lib.Atan2(lz_619, lx_618))))) { continue;
}
double y_621 = (J.Gn(isl_616, N.cy, ref S[783]) + localH_138(isl_616, lx_618, lz_619));
if (((y_621 <= J.N(J.Add(J.Add(yRef_613, (Val)(0.7d)), (Val)(((J.N(J.Get(isl_616, N.R, ref S[787])) < 10d) ? 1.2d : 4d))))) && (y_621 > best_614))) { _ = (best_614 = y_621);
_ = (id_615 = J.Get(isl_616, N.id, ref S[788]));
}
} } }
return (J.T(out Val t30, id_615) ? J.GetK(REGION_130, id_615) : t30);
}
public static Val surfaceAt_136(Val x_622, Val z_623) { double best_624 = (-double.PositiveInfinity);
Val id_625 = Val.Null;
{ Arr t31 = J.It(nearIsles_142(J.N(x_622), J.N(z_623))); for (int it31 = 0; it31 < t31.n; it31++) { Val isl_626 = t31.a[it31];
{ Val S_627 = (J.T(out Val t32, J.Get(isl_626, N.S, ref S[789])) ? t32 : (Val)(1d));
double lx_628 = ((J.N(x_622) - J.Gn(isl_626, N.cx, ref S[790])) / J.N(S_627));
double lz_629 = ((J.N(z_623) - J.Gn(isl_626, N.cz, ref S[791])) / J.N(S_627));
double r2_630 = ((lx_628 * lx_628) + (lz_629 * lz_629));
if (((r2_630 > ((J.N(J.Get(isl_626, N.R, ref S[794])) * J.N(J.Get(isl_626, N.R, ref S[795]))) * 1.5d)) || (Math.Sqrt(r2_630) > edgeR_137(isl_626, Lib.Atan2(lz_629, lx_628))))) { continue;
}
double y_631 = (J.Gn(isl_626, N.cy, ref S[796]) + localH_138(isl_626, lx_628, lz_629));
if ((y_631 > best_624)) { _ = (best_624 = y_631);
_ = (id_625 = J.Get(isl_626, N.id, ref S[797]));
}
} } }
return (J.T(out Val t33, id_625) ? J.O(L64, best_624, id_625, J.GetK(REGION_130, id_625)) : t33);
}
public static double edgeR_137(Val isl_632, double ang_633) { double s_634 = (J.N(J.Get(isl_632, N.seed, ref S[798])) * 1.7d);
return (J.N(J.Get(isl_632, N.R, ref S[799])) * (((1d + (J.N(J.Get(isl_632, N.wob, ref S[800])) * Lib.Sin(((3d * ang_633) + s_634)))) + ((J.N(J.Get(isl_632, N.wob, ref S[801])) * 0.6d) * Lib.Sin(((5d * ang_633) + (s_634 * 2.3d))))) + ((J.N(J.Get(isl_632, N.wob, ref S[802])) * 0.4d) * Lib.Sin(((9d * ang_633) + (s_634 * 4.1d))))));
}
public static double localH_138(Val isl_635, double lx_636, double lz_637) { double r_638 = Lib.Hypot(lx_636, lz_637);
double R_639 = edgeR_137(isl_635, Lib.Atan2(lz_637, lx_636));
return (J.N(J.M(isl_635, N.h, ref S[803], lx_636, lz_637)) - (1.1d * sstep_27(0.86d, 1d, (r_638 / R_639))));
}
public static Val nearIsles_142(double x_640, double z_641) { if ((!J.T(near_141) || !J.Eq(J.Get(near_141, N.n, ref S[804]), (Val)(J.Len(ISLANDS_127))))) { _ = (near_141 = Lib.New_Map());
_ = J.Set(near_141, N.n, ref S[805], J.Len(ISLANDS_127));
{ Arr t35 = J.It(ISLANDS_127); for (int it35 = 0; it35 < t35.n; it35++) { Val isl_642 = t35.a[it35];
{ double r_643 = ((J.N(J.Get(isl_642, N.R, ref S[806])) * J.N((J.T(out Val t36, J.Get(isl_642, N.S, ref S[807])) ? t36 : (Val)(1d)))) * 1.23d);
double f_644(double v_645) => Math.Floor((v_645 / CELL_139));
{ double i_646 = f_644((J.Gn(isl_642, N.cx, ref S[808]) - r_643));
for (; (i_646 <= f_644((J.Gn(isl_642, N.cx, ref S[810]) + r_643))); i_646++) { { { double j_647 = f_644((J.Gn(isl_642, N.cz, ref S[811]) - r_643));
for (; (j_647 <= f_644((J.Gn(isl_642, N.cz, ref S[813]) + r_643))); j_647++) { { double k_648 = ((i_646 * 100003d) + j_647);
if (J.T(J.M(near_141, N.has, ref S[814], k_648))) { _ = J.M(J.M(near_141, N.get, ref S[815], k_648), N.push, ref S[816], isl_642);
} else { _ = J.M(near_141, N.set, ref S[817], k_648, J.A(isl_642));
}
} } }
} } }
} } }
}
return (J.T(out Val t37, J.M(near_141, N.get, ref S[818], ((Math.Floor((x_640 / CELL_139)) * 100003d) + Math.Floor((z_641 / CELL_139))))) ? t37 : NONE_140);
}
public static double groundAt_143(double x_649, double z_650, double yRef_651) { double best_652 = (-double.PositiveInfinity);
{ Arr t38 = J.It(nearIsles_142(x_649, z_650)); for (int it38 = 0; it38 < t38.n; it38++) { Val isl_653 = t38.a[it38];
{ Val S_654 = (J.T(out Val t39, J.Get(isl_653, N.S, ref S[819])) ? t39 : (Val)(1d));
double lx_655 = ((x_649 - J.Gn(isl_653, N.cx, ref S[820])) / J.N(S_654));
double lz_656 = ((z_650 - J.Gn(isl_653, N.cz, ref S[821])) / J.N(S_654));
double r2_657 = ((lx_655 * lx_655) + (lz_656 * lz_656));
if ((r2_657 > ((J.N(J.Get(isl_653, N.R, ref S[824])) * J.N(J.Get(isl_653, N.R, ref S[825]))) * 1.5d))) { continue;
}
if ((Math.Sqrt(r2_657) > edgeR_137(isl_653, Lib.Atan2(lz_656, lx_655)))) { continue;
}
double y_658 = (J.Gn(isl_653, N.cy, ref S[826]) + localH_138(isl_653, lx_655, lz_656));
{ Arr t40 = J.It(WATERS_86); for (int it40 = 0; it40 < t40.n; it40++) { Val w_659 = t40.a[it40];
{ if (J.Eq(J.Get(w_659, N.island, ref S[827]), J.Get(isl_653, N.id, ref S[828]))) { double wy_660 = (J.N(J.Add(J.Get(isl_653, N.cy, ref S[829]), J.Get(w_659, N.level, ref S[830]))) - 0.75d);
if ((y_658 < wy_660)) { _ = (y_658 = wy_660);
}
}
} } }
if (((y_658 <= ((yRef_651 + 0.7d) + ((J.N(J.Get(isl_653, N.R, ref S[834])) < 10d) ? 1.2d : 4d))) && (y_658 > best_652))) { _ = (best_652 = y_658);
}
} } }
return best_652;
}
public static Val lakeAt_144(double x_661, double z_662, bool full_663) { { Arr t41 = J.It(WATERS_86); for (int it41 = 0; it41 < t41.n; it41++) { Val w_664 = t41.a[it41];
{ Val m_665 = J.GetK(byId_129, J.Get(w_664, N.island, ref S[835]));
Val S_666 = (J.T(out Val t42, J.Get(m_665, N.S, ref S[836])) ? t42 : (Val)(1d));
double lx_667 = ((x_661 - J.Gn(m_665, N.cx, ref S[837])) / J.N(S_666));
double lz_668 = ((z_662 - J.Gn(m_665, N.cz, ref S[838])) / J.N(S_666));
double dx_669 = (lx_667 - J.Gn(w_664, N.lx, ref S[839]));
double dz_670 = (lz_668 - J.Gn(w_664, N.lz, ref S[840]));
if ((((dx_669 * dx_669) + (dz_670 * dz_670)) >= (J.Gn(w_664, N.r, ref S[843]) * J.Gn(w_664, N.r, ref S[844])))) { continue;
}
Val y_671 = J.Add(J.Get(m_665, N.cy, ref S[845]), (full_663 ? (J.NN(out Val t43, J.Get(w_664, N.full, ref S[846])) ? t43 : J.Get(w_664, N.level, ref S[847])) : J.Get(w_664, N.level, ref S[848])));
double depth_672 = ((J.N(y_671) - J.Gn(m_665, N.cy, ref S[849])) - localH_138(m_665, lx_667, lz_668));
if ((depth_672 > 0d)) { return J.O(L65, y_671, depth_672, (J.Gn(m_665, N.cx, ref S[850]) + (J.Gn(w_664, N.lx, ref S[851]) * J.N(S_666))), (J.Gn(m_665, N.cz, ref S[852]) + (J.Gn(w_664, N.lz, ref S[853]) * J.N(S_666))));
}
} } }
return Val.Null;
}
public static bool inWater_145(double x_673, double z_674, double y_675) { { Arr t44 = J.It(WATERS_86); for (int it44 = 0; it44 < t44.n; it44++) { Val w_676 = t44.a[it44];
{ Val m_677 = J.GetK(byId_129, J.Get(w_676, N.island, ref S[854]));
Val S_678 = (J.T(out Val t45, J.Get(m_677, N.S, ref S[855])) ? t45 : (Val)(1d));
double lx_679 = (((x_673 - J.Gn(m_677, N.cx, ref S[856])) / J.N(S_678)) - J.Gn(w_676, N.lx, ref S[857]));
double lz_680 = (((z_674 - J.Gn(m_677, N.cz, ref S[858])) / J.N(S_678)) - J.Gn(w_676, N.lz, ref S[859]));
if ((((((lx_679 * lx_679) + (lz_680 * lz_680)) < (J.Gn(w_676, N.r, ref S[862]) * J.Gn(w_676, N.r, ref S[863]))) && (y_675 < J.N(J.Add(J.Add(J.Get(m_677, N.cy, ref S[866]), J.Get(w_676, N.level, ref S[867])), (Val)(0.1d))))) && ((J.Gn(m_677, N.cy, ref S[873]) + localH_138(m_677, ((x_673 - J.Gn(m_677, N.cx, ref S[874])) / J.N(S_678)), ((z_674 - J.Gn(m_677, N.cz, ref S[875])) / J.N(S_678)))) < J.N(J.Add(J.Get(m_677, N.cy, ref S[876]), J.Get(w_676, N.level, ref S[877])))))) { return true;
}
} } }
return false;
}
public static Val P_146(Val id_681, double lx_682, double lz_683, double up_684) { Val i_685 = J.GetK(byId_129, id_681);
Val S_686 = (J.T(out Val t46, J.Get(i_685, N.S, ref S[878])) ? t46 : (Val)(1d));
return (Val)new Three.Vector3((J.Gn(i_685, N.cx, ref S[879]) + (lx_682 * J.N(S_686))), ((J.Gn(i_685, N.cy, ref S[880]) + localH_138(i_685, lx_682, lz_683)) + up_684), (J.Gn(i_685, N.cz, ref S[881]) + (lz_683 * J.N(S_686))));
}
public static Val PW_147(string id_687, double wx_688, double wz_689, double up_690) { Val S_691 = (J.T(out Val t47, J.Get(J.GetK(byId_129, id_687), N.S, ref S[882])) ? t47 : (Val)(1d));
return P_146((Val)(id_687), (wx_688 / J.N(S_691)), (wz_689 / J.N(S_691)), up_690);
}
public static Val PA_148(string id_692, double ax_693, double az_694, double dx_695, double dz_696, double up_697) { Val S_698 = (J.T(out Val t48, J.Get(J.GetK(byId_129, id_692), N.S, ref S[883])) ? t48 : (Val)(1d));
return P_146((Val)(id_692), (ax_693 + (dx_695 / J.N(S_698))), (az_694 + (dz_696 / J.N(S_698))), up_697);
}
public static Val islandScale_149(string id_699) { return (J.T(out Val t49, J.Get(J.GetK(byId_129, id_699), N.S, ref S[884])) ? t49 : (Val)(1d));
}
public static double distToEdge_150(double x_700, double z_701) { double best_702 = (-1000000000d);
{ Arr t50 = J.It(ISLANDS_127); for (int it50 = 0; it50 < t50.n; it50++) { Val isl_703 = t50.a[it50];
{ Val S_704 = (J.T(out Val t51, J.Get(isl_703, N.S, ref S[885])) ? t51 : (Val)(1d));
double lx_705 = ((x_700 - J.Gn(isl_703, N.cx, ref S[886])) / J.N(S_704));
double lz_706 = ((z_701 - J.Gn(isl_703, N.cz, ref S[887])) / J.N(S_704));
double d_707 = ((edgeR_137(isl_703, Lib.Atan2(lz_706, lx_705)) - Lib.Hypot(lx_705, lz_706)) * J.N(S_704));
if ((d_707 > best_702)) { _ = (best_702 = d_707);
}
} } }
return best_702;
}
public static double segDist_152(double x_708, double z_709, Val p_710, Val q_711) { double dx_712 = (J.Xn(q_711, ref S[888]) - J.Xn(p_710, ref S[889]));
double dz_713 = (J.Zn(q_711, ref S[890]) - J.Zn(p_710, ref S[891]));
double t_714 = Lib.Max(0d, Lib.Min(1d, ((((x_708 - J.Xn(p_710, ref S[892])) * dx_712) + ((z_709 - J.Zn(p_710, ref S[893])) * dz_713)) / ((dx_712 * dx_712) + (dz_713 * dz_713)))));
return Lib.Hypot(((x_708 - J.Xn(p_710, ref S[894])) - (dx_712 * t_714)), ((z_709 - J.Zn(p_710, ref S[895])) - (dz_713 * t_714)));
}
public static double rampAt_155(double x_715, double z_716, double yRef_717) { double best_718 = (-double.PositiveInfinity);
{ Arr t52 = J.It(ramps_154); for (int it52 = 0; it52 < t52.n; it52++) { Val r_719 = t52.a[it52];
{ double dx_720 = (J.Xn(J.Get(r_719, N.b, ref S[896]), ref S[897]) - J.Xn(J.Get(r_719, N.a, ref S[898]), ref S[899]));
double dz_721 = (J.Zn(J.Get(r_719, N.b, ref S[900]), ref S[901]) - J.Zn(J.Get(r_719, N.a, ref S[902]), ref S[903]));
double len2_722 = ((dx_720 * dx_720) + (dz_721 * dz_721));
double t_723 = ((((x_715 - J.Xn(J.Get(r_719, N.a, ref S[904]), ref S[905])) * dx_720) + ((z_716 - J.Zn(J.Get(r_719, N.a, ref S[906]), ref S[907])) * dz_721)) / len2_722);
if (((t_723 < (-0.02d)) || (t_723 > 1.02d))) { continue;
}
double px_724 = (J.Xn(J.Get(r_719, N.a, ref S[908]), ref S[909]) + (dx_720 * t_723));
double pz_725 = (J.Zn(J.Get(r_719, N.a, ref S[910]), ref S[911]) + (dz_721 * t_723));
if ((Lib.Hypot((x_715 - px_724), (z_716 - pz_725)) > J.N(J.Get(r_719, N.w, ref S[913])))) { continue;
}
double y_726 = (J.Yn(J.Get(r_719, N.a, ref S[914]), ref S[915]) + ((J.Yn(J.Get(r_719, N.b, ref S[916]), ref S[917]) - J.Yn(J.Get(r_719, N.a, ref S[918]), ref S[919])) * Lib.Min(1d, Lib.Max(0d, t_723))));
if (((y_726 <= (yRef_717 + 0.7d)) && (y_726 > best_718))) { _ = (best_718 = y_726);
}
} } }
return best_718;
}
public static Val C_156(double h_727) => (Val)new Three.Color(h_727);
public static double distToPaths_158(Val isl_728, double lx_729, double lz_730) { double best_731 = 1000000000d;
{ Arr t53 = J.It(J.Get(isl_728, N.paths, ref S[920])); for (int it53 = 0; it53 < t53.n; it53++) { Val p_732 = t53.a[it53];
{ { double i_733 = 0d;
for (; (i_733 < (J.Len(p_732) - 1d)); i_733++) { { Val ax_734 = J.At(J.At(p_732, i_733), 0d);
Val az_735 = J.At(J.At(p_732, i_733), 1d);
Val bx_736 = J.At(J.At(p_732, (i_733 + 1d)), 0d);
Val bz_737 = J.At(J.At(p_732, (i_733 + 1d)), 1d);
double dx_738 = (J.N(bx_736) - J.N(ax_734));
double dz_739 = (J.N(bz_737) - J.N(az_735));
double t_740 = Lib.Min(1d, Lib.Max(0d, ((((lx_729 - J.N(ax_734)) * dx_738) + ((lz_730 - J.N(az_735)) * dz_739)) / ((dx_738 * dx_738) + (dz_739 * dz_739)))));
double d_741 = Lib.Hypot(((lx_729 - J.N(ax_734)) - (dx_738 * t_740)), ((lz_730 - J.N(az_735)) - (dz_739 * t_740)));
if ((d_741 < best_731)) { _ = (best_731 = d_741);
}
} } }
} } }
return best_731;
}
public static Val surface_160(Val isl_742, double lx_743, double lz_744) { double n_745 = fbm_25(((lx_743 * 0.11d) + (J.N(J.Get(isl_742, N.seed, ref S[921])) * 9d)), (lz_744 * 0.11d));
double n2_746 = fbm_25((lx_743 * 0.5d), J.N(J.Add((Val)((lz_744 * 0.5d)), J.Get(isl_742, N.seed, ref S[922]))));
_ = J.M(J.M(J.M(tmpC_159, N.copy, ref S[923], J.Get(PAL_157, N.grassA, ref S[924])), N.lerp, ref S[925], J.Get(PAL_157, N.grassB, ref S[926]), sstep_27(0.35d, 0.7d, n_745)), N.lerp, ref S[927], J.Get(PAL_157, N.grassC, ref S[928]), (sstep_27(0.55d, 0.8d, n2_746) * 0.5d));
Val grow_747 = J.Get(isl_742, N.grass, ref S[929]);
double e_748 = 0.6d;
double sx_749 = (J.N(J.M(isl_742, N.h, ref S[930], (lx_743 + e_748), lz_744)) - J.N(J.M(isl_742, N.h, ref S[931], (lx_743 - e_748), lz_744)));
double sz_750 = (J.N(J.M(isl_742, N.h, ref S[932], lx_743, (lz_744 + e_748))) - J.N(J.M(isl_742, N.h, ref S[933], lx_743, (lz_744 - e_748))));
double slope_751 = (Lib.Hypot(sx_749, sz_750) / (2d * e_748));
double rocky_752 = sstep_27(0.62d, 0.9d, (slope_751 + ((n2_746 - 0.5d) * 0.3d)));
_ = J.M(tmpC_159, N.lerp, ref S[934], J.Get(PAL_157, N.rock, ref S[935]), rocky_752);
_ = (grow_747 = (J.N(grow_747) * (1d - rocky_752)));
double pd_753 = distToPaths_158(isl_742, lx_743, lz_744);
double pth_754 = (1d - sstep_27(1.1d, 2.3d, (pd_753 + ((n2_746 - 0.5d) * 1.2d))));
_ = J.M(tmpC_159, N.lerp, ref S[936], J.Get(PAL_157, N.path, ref S[937]), (pth_754 * 0.9d));
_ = (grow_747 = (J.N(grow_747) * (1d - sstep_27(0.2d, 0.6d, pth_754))));
if (J.Eq(J.Get(isl_742, N.id, ref S[938]), (Val)("main"))) { if ((!J.T(rocky_752) && (pth_754 < 0.5d))) { _ = J.M(tmpC_159, N.lerp, ref S[939], J.Get(PAL_157, N.autumnGrass, ref S[940]), (0.25d + (0.55d * sstep_27(0.4d, 0.68d, n_745))));
}
double d_755 = Lib.Hypot((lx_743 - J.Gn(POND_84, N.lx, ref S[941])), (lz_744 - J.Gn(POND_84, N.lz, ref S[942])));
double s_756 = (1d - sstep_27((J.Gn(POND_84, N.r, ref S[943]) - 1.5d), (J.Gn(POND_84, N.r, ref S[944]) + 2.2d), d_755));
_ = J.M(tmpC_159, N.lerp, ref S[945], J.Get(PAL_157, N.sand, ref S[946]), s_756);
_ = (grow_747 = (J.N(grow_747) * (1d - sstep_27(0.1d, 0.5d, s_756))));
double dais_757 = (1d - sstep_27(6.5d, 8d, Lib.Hypot(lx_743, lz_744)));
_ = J.M(tmpC_159, N.lerp, ref S[947], J.Get(PAL_157, N.rock, ref S[948]), (dais_757 * 0.85d));
_ = (grow_747 = (J.N(grow_747) * (1d - dais_757)));
}
if (J.Eq(J.Get(isl_742, N.id, ref S[949]), (Val)("wick"))) { if ((!J.T(rocky_752) && (pth_754 < 0.5d))) { _ = J.M(tmpC_159, N.lerp, ref S[950], J.Get(PAL_157, N.autumnGrass, ref S[951]), (0.38d + (0.4d * sstep_27(0.4d, 0.68d, n_745))));
}
double w_758 = ((wickField_117(lx_743, lz_744) * (1d - rocky_752)) * (1d - pth_754));
_ = J.M(tmpC_159, N.lerp, ref S[952], J.Get(PAL_157, N.wheat, ref S[953]), (w_758 * 0.95d));
}
if (J.Eq(J.Get(isl_742, N.id, ref S[954]), (Val)("down"))) { double t_759 = sstep_27(5d, 24d, localH_138(isl_742, lx_743, lz_744));
_ = J.M(tmpC_159, N.lerp, ref S[955], J.Get(PAL_157, N.mumClover, ref S[956]), (0.3d + (0.4d * t_759)));
if ((Lib.Hypot((lx_743 - J.Xn(J.Get(DOWN_121, N.torn, ref S[963]), ref S[964])), (lz_744 - J.Zn(J.Get(DOWN_121, N.torn, ref S[965]), ref S[966]))) < (J.Gn(J.Get(DOWN_121, N.torn, ref S[967]), N.r, ref S[968]) * (0.8d + (n2_746 * 0.3d))))) { _ = J.M(tmpC_159, N.lerp, ref S[969], J.Get(PAL_157, N.mumDark, ref S[970]), 0.55d);
_ = (grow_747 = (J.N(grow_747) * 0.25d));
}
}
if (J.Eq(J.Get(isl_742, N.id, ref S[971]), (Val)("holl"))) { _ = J.M(tmpC_159, N.lerp, ref S[972], J.Get(PAL_157, N.mumDark, ref S[973]), (0.16d + (0.22d * (1d - sstep_27(3d, 6d, localH_138(isl_742, lx_743, lz_744))))));
}
if (J.Eq(J.Get(isl_742, N.id, ref S[974]), (Val)("reed"))) { double wet_760 = (1d - sstep_27(0.5d, 1.7d, (localH_138(isl_742, lx_743, lz_744) + (n2_746 - 0.5d))));
_ = J.M(tmpC_159, N.lerp, ref S[975], J.Get(PAL_157, N.sand, ref S[976]), (wet_760 * (1d - (rocky_752 * 0.6d))));
_ = (grow_747 = (J.N(grow_747) * (1d - sstep_27(0.05d, 0.4d, wet_760))));
_ = J.M(tmpC_159, N.lerp, ref S[977], J.Get(PAL_157, N.reed, ref S[978]), (0.2d * (1d - wet_760)));
}
if (J.Eq(J.Get(isl_742, N.id, ref S[979]), (Val)("mist"))) { _ = J.M(tmpC_159, N.lerp, ref S[980], J.Get(PAL_157, N.reed, ref S[981]), 0.3d);
Val h_761 = J.M(isl_742, N.h, ref S[982], lx_743, lz_744);
double bed_762 = (1d - sstep_27((-1.7d), (-0.3d), J.N(h_761)));
_ = J.M(tmpC_159, N.lerp, ref S[983], J.Get(PAL_157, N.mud, ref S[984]), bed_762);
_ = (grow_747 = (J.N(grow_747) * (1d - sstep_27(0.05d, 0.4d, bed_762))));
double top_763 = (1d - sstep_27(2.4d, 3.6d, Lib.Hypot(lx_743, lz_744)));
_ = J.M(tmpC_159, N.lerp, ref S[985], J.Get(PAL_157, N.rock, ref S[986]), (top_763 * 0.85d));
_ = (grow_747 = (J.N(grow_747) * (1d - top_763)));
}
if (J.Eq(J.Get(isl_742, N.id, ref S[987]), (Val)("arena"))) { double ring_764 = (1d - sstep_27(0.6d, 1.4d, Math.Abs((Lib.Hypot(lx_743, lz_744) - 10.5d))));
_ = J.M(tmpC_159, N.lerp, ref S[988], J.Get(PAL_157, N.rock, ref S[989]), (0.55d + (ring_764 * 0.4d)));
_ = (grow_747 = (J.N(grow_747) * (0.35d * (1d - ring_764))));
}
if (!J.T(J.Get(isl_742, N.grass, ref S[990]))) { _ = J.M(J.M(tmpC_159, N.copy, ref S[991], J.Get(PAL_157, N.rock, ref S[992])), N.lerp, ref S[993], J.Get(PAL_157, N.grassC, ref S[994]), 0.35d);
}
if (J.Eq(J.Get(isl_742, N.pal, ref S[995]), (Val)("cinder"))) { _ = J.M(J.M(J.M(J.M(tmpC_159, N.copy, ref S[996], J.Get(PAL_157, N.basalt, ref S[997])), N.lerp, ref S[998], J.Get(PAL_157, N.glass, ref S[999]), (sstep_27(0.5d, 0.75d, n_745) * 0.8d)), N.lerp, ref S[1000], J.Get(PAL_157, N.basaltDark, ref S[1001]), (rocky_752 * 0.8d)), N.lerp, ref S[1002], J.Get(PAL_157, N.ash, ref S[1003]), (pth_754 * 0.85d));
double rise_765 = (1d - sstep_27(5d, 7.5d, Lib.Hypot(lx_743, lz_744)));
_ = J.M(tmpC_159, N.lerp, ref S[1004], J.Get(PAL_157, N.glass, ref S[1005]), (rise_765 * 0.6d));
_ = (grow_747 = (Val)(0d));
}
if (J.Eq(J.Get(isl_742, N.pal, ref S[1006]), (Val)("clock"))) { _ = J.M(J.M(J.M(J.M(J.M(tmpC_159, N.copy, ref S[1007], J.Get(PAL_157, N.moss, ref S[1008])), N.lerp, ref S[1009], J.Get(PAL_157, N.mossDark, ref S[1010]), (sstep_27(0.4d, 0.75d, n_745) * 0.8d)), N.lerp, ref S[1011], J.Get(PAL_157, N.bark, ref S[1012]), (rocky_752 * 0.9d)), N.lerp, ref S[1013], J.Get(PAL_157, N.bark, ref S[1014]), (pth_754 * 0.6d)), N.lerp, ref S[1015], J.Get(PAL_157, N.brass, ref S[1016]), ((pth_754 * sstep_27(0.6d, 0.8d, n2_746)) * 0.5d));
_ = (grow_747 = (Val)(((J.N(J.Get(isl_742, N.grass, ref S[1017])) * (1d - rocky_752)) * (1d - sstep_27(0.2d, 0.6d, pth_754)))));
}
if (J.Eq(J.Get(isl_742, N.pal, ref S[1018]), (Val)("tide"))) { Val hy_766 = J.M(isl_742, N.h, ref S[1019], lx_743, lz_744);
_ = J.M(J.M(J.M(J.M(J.M(tmpC_159, N.copy, ref S[1020], J.Get(PAL_157, N.sand, ref S[1021])), N.lerp, ref S[1022], J.Get(PAL_157, N.wetSand, ref S[1023]), (1d - sstep_27((J.N(J.Get(TSEA_70, N.high, ref S[1024])) - 0.2d), J.N(J.Add(J.Get(TSEA_70, N.high, ref S[1025]), (Val)(0.6d))), J.N(hy_766)))), N.lerp, ref S[1026], J.Get(PAL_157, N.seabed, ref S[1027]), (1d - sstep_27((J.N(J.Get(TSEA_70, N.low, ref S[1028])) - 0.6d), J.N(J.Add(J.Get(TSEA_70, N.low, ref S[1029]), (Val)(0.4d))), J.N(hy_766)))), N.lerp, ref S[1030], J.Get(PAL_157, N.weed, ref S[1031]), (((1d - sstep_27((J.N(J.Get(TSEA_70, N.low, ref S[1032])) - 0.6d), J.N(J.Get(TSEA_70, N.low, ref S[1033])), J.N(hy_766))) * sstep_27(0.55d, 0.75d, n_745)) * 0.7d)), N.lerp, ref S[1034], J.Get(PAL_157, N.shoreRock, ref S[1035]), Lib.Max(Lib.Max((rocky_752 * 0.9d), (sstep_27(2.6d, 3.4d, J.N(hy_766)) * sstep_27(30d, 33d, Lib.Hypot(lx_743, lz_744)))), sstep_27(3.2d, 4d, J.N(hy_766))));
_ = (grow_747 = (Val)(0d));
}
if (J.Eq(J.Get(isl_742, N.pal, ref S[1036]), (Val)("prism"))) { _ = J.M(J.M(J.M(J.M(tmpC_159, N.copy, ref S[1037], J.Get(PAL_157, N.amethyst, ref S[1038])), N.lerp, ref S[1039], J.Get(PAL_157, N.prismTeal, ref S[1040]), ((1d - sstep_27(0.3d, 0.55d, n_745)) * 0.5d)), N.lerp, ref S[1041], J.Get(PAL_157, N.amethystD, ref S[1042]), (rocky_752 * 0.9d)), N.lerp, ref S[1043], J.Get(PAL_157, N.amethyst, ref S[1044]), (pth_754 * 0.7d));
_ = (grow_747 = (Val)(0d));
}
if (J.Eq(J.Get(isl_742, N.pal, ref S[1045]), (Val)("roll"))) { _ = J.M(J.M(J.M(J.M(tmpC_159, N.copy, ref S[1046], J.Get(PAL_157, N.rollGrass, ref S[1047])), N.lerp, ref S[1048], J.Get(PAL_157, N.rollHeath, ref S[1049]), ((1d - sstep_27(0.3d, 0.55d, n_745)) * 0.5d)), N.lerp, ref S[1050], J.Get(PAL_157, N.rollRock, ref S[1051]), (rocky_752 * 0.9d)), N.lerp, ref S[1052], J.Get(PAL_157, N.rollRock, ref S[1053]), (pth_754 * 0.5d));
} else if (J.Eq(J.Get(isl_742, N.pal, ref S[1054]), (Val)("gliss"))) { _ = J.M(J.M(J.M(J.M(tmpC_159, N.copy, ref S[1055], J.Get(PAL_157, N.glissSnow, ref S[1056])), N.lerp, ref S[1057], J.Get(PAL_157, N.glissShade, ref S[1058]), (sstep_27(0.45d, 0.75d, n_745) * 0.6d)), N.lerp, ref S[1059], J.Get(PAL_157, N.glissRock, ref S[1060]), (rocky_752 * 0.9d)), N.lerp, ref S[1061], J.Get(PAL_157, N.glissShade, ref S[1062]), (pth_754 * 0.6d));
if (J.Eq(J.Get(isl_742, N.h, ref S[1063]), glissH_108_v)) { _ = J.M(tmpC_159, N.lerp, ref S[1064], J.Get(PAL_157, N.glissIce, ref S[1065]), (1d - sstep_27((-0.5d), 1.2d, glissMere_106((lx_743 * SC_28), (lz_744 * SC_28)))));
}
_ = (grow_747 = (Val)(0d));
} else if (J.Eq(J.Get(isl_742, N.pal, ref S[1066]), (Val)("mum"))) { _ = J.M(J.M(J.M(J.M(J.M(tmpC_159, N.copy, ref S[1067], J.Get(PAL_157, N.mumGrass, ref S[1068])), N.lerp, ref S[1069], J.Get(PAL_157, N.mumClover, ref S[1070]), ((1d - sstep_27(0.3d, 0.55d, n_745)) * 0.4d)), N.lerp, ref S[1071], J.Get(PAL_157, N.mumFlag, ref S[1072]), (rocky_752 * 0.95d)), N.lerp, ref S[1073], J.Get(PAL_157, N.mumFlag, ref S[1074]), (pth_754 * 0.6d)), N.lerp, ref S[1075], J.Get(PAL_157, N.mumClover, ref S[1076]), (J.T((J.NN(out Val t54, J.Get(isl_742, N.wet, ref S[1077])) ? J.CS(t54, isl_742, lx_743, lz_744) : default(Val))) ? 0.55d : 0d));
} else if (J.Eq(J.Get(isl_742, N.pal, ref S[1078]), (Val)("span"))) { _ = J.M(J.M(J.M(J.M(tmpC_159, N.copy, ref S[1079], J.Get(PAL_157, N.spanTurf, ref S[1080])), N.lerp, ref S[1081], J.Get(PAL_157, N.spanHeather, ref S[1082]), ((1d - sstep_27(0.3d, 0.55d, n_745)) * 0.45d)), N.lerp, ref S[1083], J.Get(PAL_157, N.spanStone, ref S[1084]), (rocky_752 * 0.95d)), N.lerp, ref S[1085], J.Get(PAL_157, N.spanStone, ref S[1086]), (pth_754 * 0.6d));
} else if (J.Eq(J.Get(isl_742, N.pal, ref S[1087]), (Val)("sway"))) { _ = J.M(J.M(J.M(J.M(tmpC_159, N.copy, ref S[1088], J.Get(PAL_157, N.swayMoss, ref S[1089])), N.lerp, ref S[1090], J.Get(PAL_157, N.swayLeaf, ref S[1091]), ((1d - sstep_27(0.3d, 0.55d, n_745)) * 0.4d)), N.lerp, ref S[1092], J.Get(PAL_157, N.swayLoam, ref S[1093]), (rocky_752 * 0.9d)), N.lerp, ref S[1094], J.Get(PAL_157, N.swayLoam, ref S[1095]), (pth_754 * 0.6d));
} else if (J.Eq(J.Get(isl_742, N.pal, ref S[1096]), (Val)("slip"))) { _ = J.M(J.M(J.M(J.M(tmpC_159, N.copy, ref S[1097], J.Get(PAL_157, N.slipGrass, ref S[1098])), N.lerp, ref S[1099], J.Get(PAL_157, N.slipOchre, ref S[1100]), ((1d - sstep_27(0.3d, 0.55d, n_745)) * 0.45d)), N.lerp, ref S[1101], J.Get(PAL_157, N.slipClay, ref S[1102]), (rocky_752 * 0.9d)), N.lerp, ref S[1103], J.Get(PAL_157, N.slipClay, ref S[1104]), (pth_754 * 0.6d));
} else if (J.Eq(J.Get(isl_742, N.pal, ref S[1105]), (Val)("lode"))) { _ = J.M(J.M(J.M(J.M(tmpC_159, N.copy, ref S[1106], J.Get(PAL_157, N.lodeHeath, ref S[1107])), N.lerp, ref S[1108], J.Get(PAL_157, N.lodeRust, ref S[1109]), ((1d - sstep_27(0.3d, 0.5d, n_745)) * 0.3d)), N.lerp, ref S[1110], J.Get(PAL_157, N.lodeSlate, ref S[1111]), (rocky_752 * 0.9d)), N.lerp, ref S[1112], J.Get(PAL_157, N.lodeSlate, ref S[1113]), (pth_754 * 0.5d));
} else if (J.Eq(J.Get(isl_742, N.pal, ref S[1114]), (Val)("trun"))) { _ = J.M(J.M(J.M(J.M(tmpC_159, N.copy, ref S[1115], J.Get(PAL_157, N.trunGrass, ref S[1116])), N.lerp, ref S[1117], J.Get(PAL_157, N.trunGravel, ref S[1118]), ((1d - sstep_27(0.3d, 0.55d, n_745)) * 0.5d)), N.lerp, ref S[1119], J.Get(PAL_157, N.trunRust, ref S[1120]), (rocky_752 * 0.85d)), N.lerp, ref S[1121], J.Get(PAL_157, N.trunGravel, ref S[1122]), (pth_754 * 0.6d));
} else if (J.Eq(J.Get(isl_742, N.pal, ref S[1123]), (Val)("wool"))) { _ = J.M(J.M(J.M(J.M(tmpC_159, N.copy, ref S[1124], J.Get(PAL_157, N.woolGrass, ref S[1125])), N.lerp, ref S[1126], J.Get(PAL_157, N.woolHeath, ref S[1127]), ((1d - sstep_27(0.28d, 0.5d, n_745)) * 0.55d)), N.lerp, ref S[1128], J.Get(PAL_157, N.woolStone, ref S[1129]), (rocky_752 * 0.9d)), N.lerp, ref S[1130], J.Get(PAL_157, N.woolStone, ref S[1131]), (pth_754 * 0.5d));
} else if (J.Eq(J.Get(isl_742, N.pal, ref S[1132]), (Val)("weir"))) { _ = J.M(J.M(J.M(J.M(tmpC_159, N.copy, ref S[1133], J.Get(PAL_157, N.weirGrass, ref S[1134])), N.lerp, ref S[1135], J.Get(PAL_157, N.weirMoss, ref S[1136]), ((1d - sstep_27(0.3d, 0.55d, n_745)) * 0.5d)), N.lerp, ref S[1137], J.Get(PAL_157, N.weirStone, ref S[1138]), (rocky_752 * 0.9d)), N.lerp, ref S[1139], J.Get(PAL_157, N.weirStone, ref S[1140]), (pth_754 * 0.5d));
} else if (J.Eq(J.Get(isl_742, N.pal, ref S[1141]), (Val)("tind"))) { _ = J.M(J.M(J.M(J.M(tmpC_159, N.copy, ref S[1142], J.Get(PAL_157, N.tindGrass, ref S[1143])), N.lerp, ref S[1144], J.Get(PAL_157, N.tindRust, ref S[1145]), ((1d - sstep_27(0.3d, 0.55d, n_745)) * 0.5d)), N.lerp, ref S[1146], J.Get(PAL_157, N.tindRock, ref S[1147]), (rocky_752 * 0.85d)), N.lerp, ref S[1148], J.Get(PAL_157, N.tindRock, ref S[1149]), (pth_754 * 0.5d));
} else if (J.Eq(J.Get(isl_742, N.pal, ref S[1150]), (Val)("year"))) { _ = J.M(J.M(J.M(J.M(tmpC_159, N.copy, ref S[1151], J.Get(PAL_157, N.yearGrass, ref S[1152])), N.lerp, ref S[1153], J.Get(PAL_157, N.yearMoss, ref S[1154]), ((1d - sstep_27(0.3d, 0.55d, n_745)) * 0.4d)), N.lerp, ref S[1155], J.Get(PAL_157, N.yearStone, ref S[1156]), (rocky_752 * 0.85d)), N.lerp, ref S[1157], J.Get(PAL_157, N.yearStone, ref S[1158]), (pth_754 * 0.5d));
} else if (J.Eq(J.Get(isl_742, N.pal, ref S[1159]), (Val)("ring"))) { _ = J.M(J.M(J.M(J.M(tmpC_159, N.copy, ref S[1160], J.Get(PAL_157, N.ringGrass, ref S[1161])), N.lerp, ref S[1162], J.Get(PAL_157, N.ringMoss, ref S[1163]), ((1d - sstep_27(0.3d, 0.55d, n_745)) * 0.45d)), N.lerp, ref S[1164], J.Get(PAL_157, N.ringStone, ref S[1165]), (rocky_752 * 0.85d)), N.lerp, ref S[1166], J.Get(PAL_157, N.ringStone, ref S[1167]), (pth_754 * 0.5d));
} else if (J.Eq(J.Get(isl_742, N.pal, ref S[1168]), (Val)("tee"))) { _ = J.M(J.M(J.M(J.M(tmpC_159, N.copy, ref S[1169], J.Get(PAL_157, N.teeGrass, ref S[1170])), N.lerp, ref S[1171], J.Get(PAL_157, N.teeGold, ref S[1172]), ((1d - sstep_27(0.3d, 0.55d, n_745)) * 0.55d)), N.lerp, ref S[1173], J.Get(PAL_157, N.teeClay, ref S[1174]), (rocky_752 * 0.85d)), N.lerp, ref S[1175], J.Get(PAL_157, N.teeClay, ref S[1176]), (pth_754 * 0.5d));
} else if (J.Eq(J.Get(isl_742, N.pal, ref S[1177]), (Val)("bub"))) { _ = J.M(J.M(J.M(J.M(tmpC_159, N.copy, ref S[1178], J.Get(PAL_157, N.bubSand, ref S[1179])), N.lerp, ref S[1180], J.Get(PAL_157, N.bubCoral, ref S[1181]), ((1d - sstep_27(0.3d, 0.5d, n_745)) * 0.35d)), N.lerp, ref S[1182], J.Get(PAL_157, N.bubTeal, ref S[1183]), (rocky_752 * 0.8d)), N.lerp, ref S[1184], J.Get(PAL_157, N.bubTeal, ref S[1185]), (pth_754 * 0.3d));
_ = (grow_747 = (Val)(0d));
} else if (J.Eq(J.Get(isl_742, N.pal, ref S[1186]), (Val)("cap"))) { _ = J.M(J.M(J.M(J.M(tmpC_159, N.copy, ref S[1187], J.Get(PAL_157, N.capMoss, ref S[1188])), N.lerp, ref S[1189], J.Get(PAL_157, N.capLilac, ref S[1190]), ((1d - sstep_27(0.3d, 0.5d, n_745)) * 0.45d)), N.lerp, ref S[1191], J.Get(PAL_157, N.capDark, ref S[1192]), (rocky_752 * 0.9d)), N.lerp, ref S[1193], J.Get(PAL_157, N.capDark, ref S[1194]), (pth_754 * 0.4d));
_ = (grow_747 = (Val)(((J.N(J.Get(isl_742, N.grass, ref S[1195])) * (1d - rocky_752)) * (1d - sstep_27(0.2d, 0.6d, pth_754)))));
}















if (J.Eq(J.Get(isl_742, N.pal, ref S[1196]), (Val)("echo"))) { _ = J.M(J.M(J.M(J.M(tmpC_159, N.copy, ref S[1197], J.Get(PAL_157, N.sage, ref S[1198])), N.lerp, ref S[1199], J.Get(PAL_157, N.mistStone, ref S[1200]), (sstep_27(0.5d, 0.8d, n_745) * 0.5d)), N.lerp, ref S[1201], J.Get(PAL_157, N.sageD, ref S[1202]), (rocky_752 * 0.9d)), N.lerp, ref S[1203], J.Get(PAL_157, N.mistStone, ref S[1204]), (pth_754 * 0.7d));
_ = (grow_747 = (Val)(((J.N(J.Get(isl_742, N.grass, ref S[1205])) * (1d - rocky_752)) * (1d - sstep_27(0.2d, 0.6d, pth_754)))));
}
if (J.Eq(J.Get(isl_742, N.pal, ref S[1206]), (Val)("storm"))) { _ = J.M(J.M(J.M(J.M(tmpC_159, N.copy, ref S[1207], J.Get(PAL_157, N.stormMoss, ref S[1208])), N.lerp, ref S[1209], J.Get(PAL_157, N.slate, ref S[1210]), (sstep_27(0.45d, 0.75d, n_745) * 0.6d)), N.lerp, ref S[1211], J.Get(PAL_157, N.slateDark, ref S[1212]), (rocky_752 * 0.9d)), N.lerp, ref S[1213], J.Get(PAL_157, N.slate, ref S[1214]), (pth_754 * 0.7d));
_ = (grow_747 = (Val)(((J.N(J.Get(isl_742, N.grass, ref S[1215])) * (1d - rocky_752)) * (1d - sstep_27(0.2d, 0.6d, pth_754)))));
}
if (J.Eq(J.Get(isl_742, N.pal, ref S[1216]), (Val)("dune"))) { _ = J.M(J.M(J.M(tmpC_159, N.copy, ref S[1217], J.Get(PAL_157, N.sand, ref S[1218])), N.lerp, ref S[1219], J.Get(PAL_157, N.sandDark, ref S[1220]), (sstep_27(0.4d, 0.75d, n_745) * 0.5d)), N.lerp, ref S[1221], J.Get(PAL_157, N.sandDark, ref S[1222]), (rocky_752 * 0.6d));
_ = (grow_747 = (Val)(0d));
}
if (J.Eq(J.Get(isl_742, N.pal, ref S[1223]), (Val)("moon"))) { _ = J.M(J.M(J.M(J.M(tmpC_159, N.copy, ref S[1224], J.Get(PAL_157, N.moonDust, ref S[1225])), N.lerp, ref S[1226], J.Get(PAL_157, N.moonDark, ref S[1227]), (sstep_27(0.45d, 0.7d, n_745) * 0.6d)), N.lerp, ref S[1228], J.Get(PAL_157, N.moonDark, ref S[1229]), (rocky_752 * 0.5d)), N.lerp, ref S[1230], J.Get(PAL_157, N.moonPale, ref S[1231]), (pth_754 * 0.6d));
_ = (grow_747 = (Val)(0d));
}
if (J.Eq(J.Get(isl_742, N.pal, ref S[1232]), (Val)("bloom"))) { _ = J.M(J.M(J.M(J.M(tmpC_159, N.copy, ref S[1233], J.Get(PAL_157, N.jungle, ref S[1234])), N.lerp, ref S[1235], J.Get(PAL_157, N.jungleB, ref S[1236]), (sstep_27(0.4d, 0.75d, n_745) * 0.8d)), N.lerp, ref S[1237], J.Get(PAL_157, N.rockWarm, ref S[1238]), (rocky_752 * 0.8d)), N.lerp, ref S[1239], J.Get(PAL_157, N.earth, ref S[1240]), (pth_754 * 0.85d));
}
if (J.Eq(J.Get(isl_742, N.pal, ref S[1241]), (Val)("sun"))) { _ = J.M(J.M(J.M(J.M(tmpC_159, N.copy, ref S[1242], J.Get(PAL_157, N.sunStone, ref S[1243])), N.lerp, ref S[1244], J.Get(PAL_157, N.sunVein, ref S[1245]), (sstep_27(0.55d, 0.8d, n_745) * 0.7d)), N.lerp, ref S[1246], J.Get(PAL_157, N.rockWarm, ref S[1247]), (rocky_752 * 0.7d)), N.lerp, ref S[1248], J.Get(PAL_157, N.sunPath, ref S[1249]), (pth_754 * 0.8d));
_ = J.M(tmpC_159, N.lerp, ref S[1250], J.Get(PAL_157, N.sunPath, ref S[1251]), ((1d - sstep_27(10d, 13d, Lib.Hypot(lx_743, lz_744))) * 0.5d));
{ Arr t55 = J.It(SCOURTS_66); for (int it55 = 0; it55 < t55.n; it55++) { Val c_767 = t55.a[it55];
{ _ = J.M(tmpC_159, N.lerp, ref S[1252], J.Get(PAL_157, N.sunPath, ref S[1253]), ((1d - sstep_27(9.5d, 10.5d, Lib.Hypot((lx_743 - J.Xn(c_767, ref S[1254])), (lz_744 - J.Zn(c_767, ref S[1255]))))) * 0.35d));
} } }
_ = (grow_747 = (Val)(0d));
}
if (J.Eq(J.Get(isl_742, N.pal, ref S[1256]), (Val)("rime"))) { _ = J.M(J.M(J.M(J.M(tmpC_159, N.copy, ref S[1257], J.Get(PAL_157, N.snow, ref S[1258])), N.lerp, ref S[1259], J.Get(PAL_157, N.snowShade, ref S[1260]), (sstep_27(0.45d, 0.75d, n_745) * 0.7d)), N.lerp, ref S[1261], J.Get(PAL_157, N.iceRock, ref S[1262]), (rocky_752 * 0.9d)), N.lerp, ref S[1263], J.Get(PAL_157, N.frostPath, ref S[1264]), (pth_754 * 0.7d));
double dl_768 = Lib.Hypot((lx_743 - J.Xn(RLAKE_73, ref S[1265])), (lz_744 - J.Zn(RLAKE_73, ref S[1266])));
_ = J.M(tmpC_159, N.lerp, ref S[1267], J.Get(PAL_157, N.lakeIce, ref S[1268]), ((1d - sstep_27((J.Gn(RLAKE_73, N.r, ref S[1269]) - 1d), (J.Gn(RLAKE_73, N.r, ref S[1270]) + 1.5d), dl_768)) * (1d - ((1d - sstep_27((J.N(J.Get(RLAKE_73, N.isle, ref S[1271])) - 0.5d), J.N(J.Add(J.Get(RLAKE_73, N.isle, ref S[1272]), (Val)(1d))), dl_768)) * 0.8d))));
_ = (grow_747 = (Val)(0d));
}
return J.O(L66, tmpC_159, grow_747);
}
public static Val buildIsland_164(Val isl_769, Val p156_1) { Val grp_770 = J.Def(p156_1) ? p156_1 : (Val)new Three.Group();
Val S_771 = (J.T(out Val t56, J.Get(isl_769, N.S, ref S[1273])) ? t56 : (Val)(1d));
double fine_772 = (J.T(J.Get(isl_769, N.far, ref S[1274])) ? 0.45d : (J.T(out double t57, J.Gn(isl_769, N.fine, ref S[1275])) ? t57 : 1d));
double NR_773 = Lib.Max(6d, Lib.Round((((J.N(J.Get(isl_769, N.R, ref S[1276])) * J.N(S_771)) * 0.95d) * fine_772)));
double NS_774 = Lib.Max(20d, Lib.Round((((J.N(J.Get(isl_769, N.R, ref S[1277])) * J.N(S_771)) * 2.6d) * fine_772)));
Val grow_775 = J.A();
Val had_776 = Lib.Quick_ground(J.Get(isl_769, N.id, ref S[1278]), NR_773, NS_774);
Val pos_777 = (J.T(had_776) ? J.Get(had_776, N.pos, ref S[1279]) : J.A());
Val col_778 = (J.T(had_776) ? J.Get(had_776, N.col, ref S[1280]) : J.A());
if (!J.T(had_776)) { _ = J.M(pos_777, N.push, ref S[1281], 0d, localH_138(isl_769, 0d, 0d), 0d);
Val s0_789 = surface_160(isl_769, 0d, 0d);
_ = J.M(grow_775, N.push, ref S[1282], J.Get(s0_789, N.grow, ref S[1283]));
_ = J.M(col_778, N.push, ref S[1284], J.Get(J.Get(s0_789, N.color, ref S[1285]), N.r, ref S[1286]), J.Get(J.Get(s0_789, N.color, ref S[1287]), N.g, ref S[1288]), J.Get(J.Get(s0_789, N.color, ref S[1289]), N.b, ref S[1290]));
}
if (!J.T(had_776)) { { double i_790 = 1d;
for (; (i_790 <= NR_773); i_790++) { { { double j_791 = 0d;
for (; (j_791 < NS_774); j_791++) { { double a_792 = (((j_791 / NS_774) * Math.PI) * 2d);
double r_793 = ((i_790 / NR_773) * edgeR_137(isl_769, a_792));
double lx_794 = (Lib.Cos(a_792) * r_793);
double lz_795 = (Lib.Sin(a_792) * r_793);
_ = J.M(pos_777, N.push, ref S[1291], (lx_794 * J.N(S_771)), localH_138(isl_769, lx_794, lz_795), (lz_795 * J.N(S_771)));
Val s_796 = surface_160(isl_769, lx_794, lz_795);
_ = J.M(grow_775, N.push, ref S[1292], J.Get(s_796, N.grow, ref S[1293]));
_ = J.M(col_778, N.push, ref S[1294], J.Get(J.Get(s_796, N.color, ref S[1295]), N.r, ref S[1296]), J.Get(J.Get(s_796, N.color, ref S[1297]), N.g, ref S[1298]), J.Get(J.Get(s_796, N.color, ref S[1299]), N.b, ref S[1300]));
} } }
} } }
}
_ = J.Set(isl_769, N.field, ref S[1303], (J.T(had_776) ? J.O(L67, NR_773, NS_774, Lib.Quick_heights(pos_777), J.Get(had_776, N.col, ref S[1301]), J.Get(had_776, N.grow, ref S[1302])) : J.O(L67, NR_773, NS_774, Lib.Quick_heights(pos_777), Lib.Float32Array_from(col_778), Lib.Float32Array_from(grow_775))));
Val idx_779 = Lib.Quick_rings(NR_773, NS_774);
Val top_780 = (Val)new Three.BufferGeometry();
_ = J.M(top_780, N.setAttribute, ref S[1304], "position", (Val)new Three.Float32BufferAttribute(pos_777, 3d));
_ = J.M(top_780, N.setAttribute, ref S[1305], "color", (Val)new Three.Float32BufferAttribute(col_778, 3d));
_ = J.M(top_780, N.setIndex, ref S[1306], idx_779);
_ = J.M(top_780, N.computeVertexNormals, ref S[1307]);
Val topMesh_781 = (Val)new Three.Mesh(top_780, M_shaders.patchGround_22((J.Eq(J.Get(isl_769, N.pal, ref S[1308]), (Val)("year")) ? M_shaders.patchSeason_7((Val)new Three.MeshLambertMaterial(J.O(L68, true))) : (Val)new Three.MeshLambertMaterial(J.O(L68, true))), J.GetK(GROUND_OF_162, J.Get(isl_769, N.pal, ref S[1309]))));
_ = J.Set(topMesh_781, N.receiveShadow, ref S[1310], true);
double NU_782 = Lib.Max(5d, Lib.Round((J.N(J.Get(isl_769, N.depth, ref S[1311])) / 3d)));
Val up_783 = (J.T(had_776) ? J.Get(had_776, N.up, ref S[1312]) : J.A());
Val uc_784 = (J.T(had_776) ? J.Get(had_776, N.uc, ref S[1313]) : J.A());
Val rnd_785 = rng_19((J.N(J.Get(isl_769, N.seed, ref S[1314])) * 77d));
if (!J.T(had_776)) { { double k_797 = 0d;
for (; (k_797 <= NU_782); k_797++) { { { double j_798 = 0d;
for (; (j_798 < NS_774); j_798++) { { double a_799 = (((j_798 / NS_774) * Math.PI) * 2d);
double t_800 = (k_797 / NU_782);
double R_801 = edgeR_137(isl_769, a_799);
double jit_802 = ((k_797 == 0d) ? 0d : ((fbm_25(J.N(J.Add((Val)(((Lib.Cos(a_799) * 3d) + (k_797 * 1.7d))), J.Get(isl_769, N.seed, ref S[1315]))), ((Lib.Sin(a_799) * 3d) + (k_797 * 0.9d))) - 0.5d) * 0.5d));
double rr_803 = ((R_801 * (1d - (Lib.Pow(t_800, 1.35d) * 0.97d))) * (1d + (jit_802 * (0.4d + t_800))));
double lx_804 = (Lib.Cos(a_799) * rr_803);
double lz_805 = (Lib.Sin(a_799) * rr_803);
double ex_806 = (Lib.Cos(a_799) * R_801);
double ez_807 = (Lib.Sin(a_799) * R_801);
double y_808 = ((localH_138(isl_769, ex_806, ez_807) - (((J.N(J.Get(isl_769, N.depth, ref S[1316])) * ((J.N(S_771) > 1d) ? 1.3d : 1d)) * Lib.Pow(t_800, 0.8d)) * (1d + (jit_802 * 0.5d)))) - ((k_797 == 0d) ? 0d : 0.2d));
_ = J.M(up_783, N.push, ref S[1317], (lx_804 * J.N(S_771)), y_808, (lz_805 * J.N(S_771)));
double band_809 = ((Lib.Sin(((y_808 * 0.9d) + (jit_802 * 4d))) * 0.5d) + 0.5d);
Val c_810 = ((k_797 == 0d) ? J.M(J.Get(surface_160(isl_769, (ex_806 * 0.99d), (ez_807 * 0.99d)), N.color, ref S[1318]), N.clone, ref S[1319]) : J.M(J.M(J.M(J.Get(PAL_157, N.rockWarm, ref S[1320]), N.clone, ref S[1321]), N.lerp, ref S[1322], J.Get(PAL_157, N.rock, ref S[1323]), band_809), N.lerp, ref S[1324], J.Get(PAL_157, N.rockDark, ref S[1325]), (sstep_27(0.15d, 1d, t_800) * 0.85d)));
if ((k_797 == 1d)) { _ = J.M(c_810, N.lerp, ref S[1326], J.Get(PAL_157, N.rockWarm, ref S[1327]), 0.5d);
}
if (J.Eq(J.Get(isl_769, N.pal, ref S[1328]), (Val)("cinder"))) { _ = J.M(J.M(c_810, N.lerp, ref S[1329], J.Get(PAL_157, N.basaltDark, ref S[1330]), 0.7d), N.lerp, ref S[1331], J.Get(PAL_157, N.glass, ref S[1332]), (band_809 * 0.25d));
}
if (J.Eq(J.Get(isl_769, N.pal, ref S[1333]), (Val)("clock"))) { _ = J.M(J.M(c_810, N.lerp, ref S[1334], J.Get(PAL_157, N.bark, ref S[1335]), 0.6d), N.lerp, ref S[1336], J.Get(PAL_157, N.mossDark, ref S[1337]), ((k_797 <= 1d) ? 0.5d : 0d));
}
if (J.Eq(J.Get(isl_769, N.pal, ref S[1338]), (Val)("rime"))) { _ = J.M(J.M(c_810, N.lerp, ref S[1339], J.Get(PAL_157, N.iceRock, ref S[1340]), 0.65d), N.lerp, ref S[1341], J.Get(PAL_157, N.snowShade, ref S[1342]), (band_809 * 0.2d));
if ((k_797 <= 1d)) { _ = J.M(c_810, N.lerp, ref S[1343], J.Get(PAL_157, N.snow, ref S[1344]), 0.6d);
}
}
if (J.Eq(J.Get(isl_769, N.pal, ref S[1345]), (Val)("dune"))) { _ = J.M(c_810, N.lerp, ref S[1346], J.Get(PAL_157, N.sandDark, ref S[1347]), 0.5d);
}
if (J.Eq(J.Get(isl_769, N.pal, ref S[1348]), (Val)("moon"))) { _ = J.M(c_810, N.lerp, ref S[1349], J.Get(PAL_157, N.moonDark, ref S[1350]), 0.6d);
}
if (J.Eq(J.Get(isl_769, N.pal, ref S[1351]), (Val)("storm"))) { _ = J.M(c_810, N.lerp, ref S[1352], J.Get(PAL_157, N.slateDark, ref S[1353]), 0.6d);
}
if (J.Eq(J.Get(isl_769, N.pal, ref S[1354]), (Val)("prism"))) { _ = J.M(c_810, N.lerp, ref S[1355], J.Get(PAL_157, N.amethystD, ref S[1356]), 0.6d);
}
if (J.Eq(J.Get(isl_769, N.pal, ref S[1357]), (Val)("cap"))) { _ = J.M(c_810, N.lerp, ref S[1358], J.Get(PAL_157, N.capDark, ref S[1359]), 0.6d);
}
if (J.Eq(J.Get(isl_769, N.pal, ref S[1360]), (Val)("bub"))) { _ = J.M(c_810, N.lerp, ref S[1361], J.Get(PAL_157, N.bubTeal, ref S[1362]), 0.6d);
}
if (J.Eq(J.Get(isl_769, N.pal, ref S[1363]), (Val)("roll"))) { _ = J.M(J.M(c_810, N.lerp, ref S[1364], J.Get(PAL_157, N.rollRock, ref S[1365]), 0.6d), N.lerp, ref S[1366], J.Get(PAL_157, N.rollDark, ref S[1367]), ((k_797 <= 1d) ? 0.3d : 0d));
}
if (J.Eq(J.Get(isl_769, N.pal, ref S[1368]), (Val)("gliss"))) { _ = J.M(J.M(c_810, N.lerp, ref S[1369], J.Get(PAL_157, N.glissRock, ref S[1370]), 0.6d), N.lerp, ref S[1371], J.Get(PAL_157, N.glissShade, ref S[1372]), ((k_797 <= 1d) ? 0.4d : 0d));
}
if (J.Eq(J.Get(isl_769, N.pal, ref S[1373]), (Val)("mum"))) { _ = J.M(J.M(c_810, N.lerp, ref S[1374], J.Get(PAL_157, N.mumFlag, ref S[1375]), 0.6d), N.lerp, ref S[1376], J.Get(PAL_157, N.mumDark, ref S[1377]), ((k_797 <= 1d) ? 0.3d : 0d));
}
if (J.Eq(J.Get(isl_769, N.pal, ref S[1378]), (Val)("span"))) { _ = J.M(J.M(c_810, N.lerp, ref S[1379], J.Get(PAL_157, N.spanStone, ref S[1380]), 0.6d), N.lerp, ref S[1381], J.Get(PAL_157, N.spanDark, ref S[1382]), ((k_797 <= 1d) ? 0.3d : 0d));
}
if (J.Eq(J.Get(isl_769, N.pal, ref S[1383]), (Val)("sway"))) { _ = J.M(J.M(c_810, N.lerp, ref S[1384], J.Get(PAL_157, N.swayLoam, ref S[1385]), 0.6d), N.lerp, ref S[1386], J.Get(PAL_157, N.swayDark, ref S[1387]), ((k_797 <= 1d) ? 0.3d : 0d));
}
if (J.Eq(J.Get(isl_769, N.pal, ref S[1388]), (Val)("slip"))) { _ = J.M(J.M(c_810, N.lerp, ref S[1389], J.Get(PAL_157, N.slipClay, ref S[1390]), 0.6d), N.lerp, ref S[1391], J.Get(PAL_157, N.slipDark, ref S[1392]), ((k_797 <= 1d) ? 0.3d : 0d));
}
if (J.Eq(J.Get(isl_769, N.pal, ref S[1393]), (Val)("lode"))) { _ = J.M(J.M(c_810, N.lerp, ref S[1394], J.Get(PAL_157, N.lodeSlate, ref S[1395]), 0.6d), N.lerp, ref S[1396], J.Get(PAL_157, N.lodeDark, ref S[1397]), ((k_797 <= 1d) ? 0.3d : 0d));
}
if (J.Eq(J.Get(isl_769, N.pal, ref S[1398]), (Val)("trun"))) { _ = J.M(J.M(c_810, N.lerp, ref S[1399], J.Get(PAL_157, N.trunRust, ref S[1400]), 0.55d), N.lerp, ref S[1401], J.Get(PAL_157, N.trunDark, ref S[1402]), ((k_797 <= 1d) ? 0.3d : 0d));
}
if (J.Eq(J.Get(isl_769, N.pal, ref S[1403]), (Val)("wool"))) { _ = J.M(J.M(c_810, N.lerp, ref S[1404], J.Get(PAL_157, N.woolStone, ref S[1405]), 0.6d), N.lerp, ref S[1406], J.Get(PAL_157, N.woolDark, ref S[1407]), ((k_797 <= 1d) ? 0.3d : 0d));
}
if (J.Eq(J.Get(isl_769, N.pal, ref S[1408]), (Val)("weir"))) { _ = J.M(J.M(c_810, N.lerp, ref S[1409], J.Get(PAL_157, N.weirStone, ref S[1410]), 0.6d), N.lerp, ref S[1411], J.Get(PAL_157, N.weirDark, ref S[1412]), ((k_797 <= 1d) ? 0.3d : 0d));
}
if (J.Eq(J.Get(isl_769, N.pal, ref S[1413]), (Val)("tind"))) { _ = J.M(J.M(c_810, N.lerp, ref S[1414], J.Get(PAL_157, N.tindRock, ref S[1415]), 0.55d), N.lerp, ref S[1416], J.Get(PAL_157, N.tindDark, ref S[1417]), ((k_797 <= 1d) ? 0.35d : 0d));
}
if (J.Eq(J.Get(isl_769, N.pal, ref S[1418]), (Val)("year"))) { _ = J.M(J.M(c_810, N.lerp, ref S[1419], J.Get(PAL_157, N.yearStone, ref S[1420]), 0.55d), N.lerp, ref S[1421], J.Get(PAL_157, N.yearDark, ref S[1422]), ((k_797 <= 1d) ? 0.35d : 0d));
}
if (J.Eq(J.Get(isl_769, N.pal, ref S[1423]), (Val)("ring"))) { _ = J.M(J.M(c_810, N.lerp, ref S[1424], J.Get(PAL_157, N.ringStone, ref S[1425]), 0.55d), N.lerp, ref S[1426], J.Get(PAL_157, N.ringDark, ref S[1427]), ((k_797 <= 1d) ? 0.35d : 0d));
}
if (J.Eq(J.Get(isl_769, N.pal, ref S[1428]), (Val)("tee"))) { _ = J.M(J.M(c_810, N.lerp, ref S[1429], J.Get(PAL_157, N.teeClay, ref S[1430]), 0.5d), N.lerp, ref S[1431], J.Get(PAL_157, N.teeDark, ref S[1432]), ((k_797 <= 1d) ? 0.3d : 0d));
}
if (J.Eq(J.Get(isl_769, N.pal, ref S[1433]), (Val)("echo"))) { _ = J.M(J.M(c_810, N.lerp, ref S[1434], J.Get(PAL_157, N.sageD, ref S[1435]), 0.5d), N.lerp, ref S[1436], J.Get(PAL_157, N.mistStone, ref S[1437]), ((k_797 <= 1d) ? 0.3d : 0d));
}
if (J.Eq(J.Get(isl_769, N.pal, ref S[1438]), (Val)("bloom"))) { _ = J.M(J.M(c_810, N.lerp, ref S[1439], J.Get(PAL_157, N.earth, ref S[1440]), 0.4d), N.lerp, ref S[1441], J.Get(PAL_157, N.jungle, ref S[1442]), ((k_797 <= 1d) ? 0.5d : 0d));
}
if (J.Eq(J.Get(isl_769, N.pal, ref S[1443]), (Val)("sun"))) { _ = J.M(J.M(c_810, N.lerp, ref S[1444], J.Get(PAL_157, N.sunVein, ref S[1445]), 0.45d), N.lerp, ref S[1446], J.Get(PAL_157, N.sunStone, ref S[1447]), ((k_797 <= 1d) ? 0.6d : 0d));
}
if (J.Eq(J.Get(isl_769, N.pal, ref S[1448]), (Val)("tide"))) { _ = J.M(J.M(c_810, N.lerp, ref S[1449], J.Get(PAL_157, N.shoreRock, ref S[1450]), 0.6d), N.lerp, ref S[1451], J.Get(PAL_157, N.sand, ref S[1452]), ((k_797 <= 1d) ? 0.4d : 0d));
}
_ = J.M(uc_784, N.push, ref S[1453], J.Get(c_810, N.r, ref S[1454]), J.Get(c_810, N.g, ref S[1455]), J.Get(c_810, N.b, ref S[1456]));
_ = J.C(rnd_785);
} } }
} } }
}
Val ui_786 = Lib.Quick_skirt(NU_782, NS_774);
if (!J.T(had_776)) { _ = Lib.Quick_keep(J.Get(isl_769, N.id, ref S[1457]), NR_773, NS_774, pos_777, col_778, grow_775, up_783, uc_784);
}
Val under_787 = (Val)new Three.BufferGeometry();
_ = J.M(under_787, N.setAttribute, ref S[1458], "position", (Val)new Three.Float32BufferAttribute(up_783, 3d));
_ = J.M(under_787, N.setAttribute, ref S[1459], "color", (Val)new Three.Float32BufferAttribute(uc_784, 3d));
_ = J.M(under_787, N.setIndex, ref S[1460], ui_786);
if (!J.T(J.Get(isl_769, N.pal, ref S[1461]))) { _ = (under_787 = J.M(under_787, N.toNonIndexed, ref S[1462]));
}
_ = J.M(under_787, N.computeVertexNormals, ref S[1463]);
Val underMesh_788 = (Val)new Three.Mesh(under_787, M_shaders.patchRock_23((Val)new Three.MeshLambertMaterial(J.O(L69, true, !J.T(J.Get(isl_769, N.pal, ref S[1464])))), !!J.T(J.Get(isl_769, N.pal, ref S[1465])), false));
_ = J.Set(underMesh_788, N.castShadow, ref S[1466], false);
_ = J.Set(underMesh_788, N.receiveShadow, ref S[1467], true);
_ = J.M(grp_770, N.add, ref S[1468], topMesh_781, underMesh_788);
_ = J.M(J.Get(grp_770, N.position, ref S[1469]), N.set, ref S[1470], J.Get(isl_769, N.cx, ref S[1471]), J.Get(isl_769, N.cy, ref S[1472]), J.Get(isl_769, N.cz, ref S[1473]));
_ = J.Set(J.Get(grp_770, N.userData, ref S[1476]), N.isle, ref S[1477], J.Get(isl_769, N.id, ref S[1475]));
_ = J.Set(J.Get(topMesh_781, N.userData, ref S[1479]), N.top, ref S[1480], true);
return grp_770;
}
public static Val instanced_165(Val scene_811, Val model_812, Val mats_813, bool shadow_814) { Val out_815 = default(Val);
_ = J.M(model_812, N.updateMatrixWorld, ref S[1481], true);
out_815 = J.A();
_ = J.M(model_812, N.traverse, ref S[1482], J.F1((_158, o_816) => { Val im_817 = default(Val);
Val m_818 = default(Val);
if (!J.T(J.Get(o_816, N.isMesh, ref S[1483]))) { return default(Val);
}
im_817 = (Val)new Three.InstancedMesh(J.Get(o_816, N.geometry, ref S[1484]), M_shaders.patchLit_16(J.Get(o_816, N.material, ref S[1485])), J.Len(mats_813));
m_818 = (Val)new Three.Matrix4();
_ = J.M(mats_813, N.forEach, ref S[1486], J.F2((_159, pm_819, i_820) => { _ = J.M(m_818, N.multiplyMatrices, ref S[1487], pm_819, J.Get(o_816, N.matrixWorld, ref S[1488]));
_ = J.M(im_817, N.setMatrixAt, ref S[1489], i_820, m_818);
return default(Val);
}));
_ = J.Set(im_817, N.castShadow, ref S[1490], shadow_814);
_ = J.Set(im_817, N.receiveShadow, ref S[1491], true);
_ = J.Set(im_817, N.frustumCulled, ref S[1492], false);
_ = J.M(scene_811, N.add, ref S[1493], im_817);
_ = J.M(out_815, N.push, ref S[1494], im_817);
return default(Val);
}));
return out_815;
}
public static Val placeModel_166(Val scene_821, Val model_822, Val pos_823, double scale_824, double rotY_825, bool shadow_826) { Val o_827 = J.M(model_822, N.clone, ref S[1495], true);
_ = M_shaders.patchTree_26(o_827);
_ = J.M(J.Get(o_827, N.position, ref S[1496]), N.copy, ref S[1497], pos_823);
_ = J.M(J.Get(o_827, N.scale, ref S[1498]), N.setScalar, ref S[1499], scale_824);
_ = J.Set(J.Get(o_827, N.rotation, ref S[1501]), N.y, ref S[1502], rotY_825);
_ = J.M(o_827, N.traverse, ref S[1503], J.F1((_161, c_828) => { if (J.T(J.Get(c_828, N.isMesh, ref S[1504]))) { _ = J.Set(c_828, N.castShadow, ref S[1505], shadow_826);
_ = J.Set(c_828, N.receiveShadow, ref S[1506], true);
}
return default(Val);
}));
_ = J.M(scene_821, N.add, ref S[1507], o_827);
return o_827;
}
public static Val placeProp_167(Val scene_829, Val model_830, string id_831, double lx_832, double lz_833, double s_834, double ry_835, double cr_836) { Val p_837 = P_146((Val)(id_831), lx_832, lz_833, (-0.05d));
Val o_838 = placeModel_166(scene_829, model_830, p_837, s_834, ry_835, true);
if (J.T(cr_836)) { _ = J.M(colliders_153, N.push, ref S[1508], J.O(L70, J.X(p_837, ref S[1509]), J.Z(p_837, ref S[1510]), cr_836, (J.Yn(p_837, ref S[1511]) + 6d)));
}
return o_838;
}
public static Val fieldAt_170(Val isl_839, Val k_840, Val ang_841) { Val NS_843 = default(Val);
Val t61 = J.Get(isl_839, N.field, ref S[1512]);
Val NR_842 = J.Get(t61, N.NR, ref S[1513]);
NS_843 = J.Get(t61, N.NS, ref S[1514]);
Val y_844 = J.Get(t61, N.y, ref S[1515]);
Val col_845 = J.Get(t61, N.col, ref S[1516]);
Val grow_846 = J.Get(t61, N.grow, ref S[1517]);
double fi_847 = Lib.Min((J.N(NR_842) - 0.001d), (J.N(k_840) * J.N(NR_842)));
double fj_848 = ((J.N(ang_841) / 6.283185307d) * J.N(NS_843));
double i_849 = Math.Floor(fi_847);
double j_850 = Math.Floor(fj_848);
double u_851 = (fi_847 - i_849);
double v_852 = (fj_848 - j_850);
double at_853(double a_856, double b_857) => ((a_856 == 0d) ? 0d : ((1d + ((a_856 - 1d) * J.N(NS_843))) + (b_857 % J.N(NS_843))));
Val p_854 = J.A(at_853(i_849, j_850), at_853(i_849, (j_850 + 1d)), at_853((i_849 + 1d), j_850), at_853((i_849 + 1d), (j_850 + 1d)));
Val w_855 = J.A(((1d - u_851) * (1d - v_852)), ((1d - u_851) * v_852), (u_851 * (1d - v_852)), (u_851 * v_852));
_ = J.Set(FA_169, N.y, ref S[1522], J.Set(FA_169, N.r, ref S[1521], J.Set(FA_169, N.g, ref S[1520], J.Set(FA_169, N.b, ref S[1519], J.Set(FA_169, N.grow, ref S[1518], 0d)))));
{ double q_858 = 0d;
for (; (q_858 < 4d); q_858++) { { Val n_859 = J.At(p_854, q_858);
Val m_860 = J.At(w_855, q_858);
_ = J.Set(FA_169, N.y, ref S[1524], (J.Yn(FA_169, ref S[1523]) + (J.N(J.GetK(y_844, n_859)) * J.N(m_860))));
_ = J.Set(FA_169, N.grow, ref S[1526], J.Add(J.Get(FA_169, N.grow, ref S[1525]), (Val)((J.N(J.GetK(grow_846, n_859)) * J.N(m_860)))));
_ = J.Set(FA_169, N.r, ref S[1528], (J.Gn(FA_169, N.r, ref S[1527]) + (J.N(J.At(col_845, (J.N(n_859) * 3d))) * J.N(m_860))));
_ = J.Set(FA_169, N.g, ref S[1530], J.Add(J.Get(FA_169, N.g, ref S[1529]), (Val)((J.N(J.At(col_845, ((J.N(n_859) * 3d) + 1d))) * J.N(m_860)))));
_ = J.Set(FA_169, N.b, ref S[1532], J.Add(J.Get(FA_169, N.b, ref S[1531]), (Val)((J.N(J.At(col_845, ((J.N(n_859) * 3d) + 2d))) * J.N(m_860)))));
} } }
return FA_169;
}
public static Val worldKey_171(Val l_861) { if (!J.T(l_861)) { return (Val)("wisp");
}
if (J.Eq(l_861, (Val)("sun"))) { return (Val)("sun");
}
if (J.T(J.M(l_861, N.startsWith, ref S[1533], "road-"))) { _ = (l_861 = J.M(l_861, N.slice, ref S[1534], 5d));
}
return (J.T(J.M(CINDER_ISLES_34, N.includes, ref S[1535], l_861)) ? (Val)("cinder") : (J.T(J.M(SOLO_64, N.includes, ref S[1536], l_861)) ? l_861 : (Val)("wisp")));
}
public static Val groundJobs_172(Val w_862) { return J.M((J.T(out Val t62, J.Get(world_168, N.grounds, ref S[1537])) ? t62 : J.A()), N.filter, ref S[1538], J.F1((_167, q_863) => (Val)((!J.T(J.Get(q_863, N.done, ref S[1539])) && J.Eq(J.Get(q_863, N.w, ref S[1540]), w_862)))));
}
public static Val makeGround_173(Val q_864) { _ = J.Set(q_864, N.done, ref S[1541], true);
_ = buildIsland_164(J.Get(q_864, N.isl, ref S[1542]), J.Get(q_864, N.grp, ref S[1543]));
return default(Val);
}
public static bool growOne_174(Val w_866) { Val jobs_867 = J.Get(world_168, N.grassJobs, ref S[1544]);
double bi_868 = J.N(J.M(jobs_867, N.findIndex, ref S[1545], J.F1((_170, j_875) => (Val)(J.Eq(J.Get(j_875, N.w, ref S[1546]), w_866)))));
if ((bi_868 < 0d)) { return false;
}
Val j_869 = J.At(jobs_867, bi_868);
Val isl_870 = J.Get(j_869, N.isl, ref S[1547]);
Val R_871 = J.Get(j_869, N.R, ref S[1548]);
Val S_872 = J.Get(j_869, N.S, ref S[1549]);
Val squares_873 = Lib.Quick_grow(j_869, isl_870, world_168, 26d);
Val gm_874 = M_shaders.makeGrass_35(squares_873, J.Get(world_168, N.quality, ref S[1550]));
_ = J.Set(gm_874, N.userData, ref S[1556], J.O(L71, J.Get(isl_870, N.cx, ref S[1551]), J.Get(isl_870, N.cz, ref S[1552]), (J.N(J.Get(isl_870, N.R, ref S[1553])) * J.N(S_872)), J.Get(isl_870, N.id, ref S[1554]), J.GetK(J.A(J.A(16d, 62d, 0.22d), J.A(24d, 90d, 0.35d), J.A(40d, 130d, 0.6d)), J.Get(world_168, N.quality, ref S[1555]))));
if (J.Eq(J.Get(isl_870, N.pal, ref S[1557]), (Val)("year"))) { _ = J.Set(J.Get(J.Get(J.Get(gm_874, N.material, ref S[1561]), N.uniforms, ref S[1562]), N.uSeasonOn, ref S[1563]), N.value, ref S[1564], 1d);
}
if (J.Eq(J.Get(isl_870, N.id, ref S[1565]), (Val)("main"))) { _ = J.Set(J.Get(J.Get(J.Get(gm_874, N.material, ref S[1569]), N.uniforms, ref S[1570]), N.uGold, ref S[1571]), N.value, ref S[1572], 1d);
}
_ = J.M(J.Get(world_168, N.scene, ref S[1573]), N.add, ref S[1574], gm_874);
_ = J.M(J.Get(world_168, N.grassMeshes, ref S[1575]), N.push, ref S[1576], gm_874);
if (J.NN(out Val t66, J.Get(world_168, N.onGrass, ref S[1577]))) { _ = J.CS(t66, world_168, gm_874); }
_ = J.M(jobs_867, N.splice, ref S[1578], bi_868, 1d);
_ = J.Set(J.Get(gm_874, N.userData, ref S[1580]), N.job, ref S[1581], j_869);
_ = J.Set(j_869, N.blades, ref S[1582], Val.Null);
return true;
}
public static Val mowFar_175(Val pos_876) { if (J.T(J.Get(world_168, N.hold, ref S[1583]))) { return default(Val);
}
{ double i_877 = (J.Len(J.Get(world_168, N.grassMeshes, ref S[1584])) - 1d);
for (; (i_877 >= 0d); i_877--) { { Val gm_878 = J.At(J.Get(world_168, N.grassMeshes, ref S[1585]), i_877);
Val j_879 = J.Get(J.Get(gm_878, N.userData, ref S[1586]), N.job, ref S[1587]);
if ((Lib.Hypot((J.Xn(pos_876, ref S[1596]) - J.Xn(J.Get(gm_878, N.userData, ref S[1597]), ref S[1598])), (J.Zn(pos_876, ref S[1599]) - J.Zn(J.Get(gm_878, N.userData, ref S[1600]), ref S[1601]))) < J.N(J.Add((Val)(1500d), J.Get(J.Get(gm_878, N.userData, ref S[1602]), N.R, ref S[1603]))))) { continue;
}
_ = J.M(J.Get(world_168, N.scene, ref S[1604]), N.remove, ref S[1605], gm_878);
{ Arr t68 = J.It(J.Get(gm_878, N.children, ref S[1606])); for (int it68 = 0; it68 < t68.n; it68++) { Val c_880 = t68.a[it68];
{ _ = J.M(J.Get(c_880, N.geometry, ref S[1607]), N.dispose, ref S[1608]);
} } }
_ = J.M(J.Get(gm_878, N.material, ref S[1609]), N.dispose, ref S[1610]);
_ = J.M(J.Get(world_168, N.grassMeshes, ref S[1611]), N.splice, ref S[1612], i_877, 1d);
_ = J.Set(j_879, N.n, ref S[1613], 0d);
_ = J.Set(j_879, N.R, ref S[1616], rng_19((555d + (J.N(J.Get(J.Get(j_879, N.isl, ref S[1614]), N.seed, ref S[1615])) * 7919d))));
_ = J.M(J.Get(world_168, N.grassJobs, ref S[1617]), N.push, ref S[1618], j_879);
} } }
return default(Val);
}
public static Val buildWorld_176(Val scene_881, Val assets_882, double quality_883) { Val R_884 = default(Val);
Val spots_886 = default(Val);
Val keepClear_890 = default(Val);
Val lh_917 = default(Val);
Val wm_929 = default(Val);
R_884 = rng_19(1234d);
_ = J.Set(world_168, N.grounds, ref S[1622], J.M(ISLANDS_127, N.map, ref S[1619], J.F1((_173, isl_930) => { Val grp_931 = (Val)new Three.Group();
_ = J.M(scene_881, N.add, ref S[1620], grp_931);
return J.O(L72, isl_930, grp_931, worldKey_171(LEVEL_OF_131(J.Get(isl_930, N.id, ref S[1621]))), false);
})));
Val far_885 = J.A(J.O(L73, "far1", (-190d), 20d, (-780d), 110d, 70d, 11d, 0.1d, 1d, J.A(), J.F2((_174, x_932, z_933) => (Val)((((34d * g_26(J.N(J.Add(x_932, (Val)(20d))), J.N(z_933), 30d)) + (22d * g_26((J.N(x_932) - 40d), J.N(J.Add(z_933, (Val)(20d))), 22d))) + ((fbm_25((J.N(x_932) * 0.03d), (J.N(z_933) * 0.03d)) - 0.5d) * 8d))))), J.O(L73, "far2", 390d, (-8d), (-330d), 60d, 44d, 12d, 0.11d, 1d, J.A(), J.F2((_175, x_934, z_935) => (Val)(((26d * g_26(J.N(x_934), J.N(z_935), 18d)) + ((fbm_25((J.N(x_934) * 0.04d), (J.N(z_935) * 0.04d)) - 0.5d) * 6d))))), J.O(L73, "far3", (-300d), 40d, (-140d), 44d, 36d, 13d, 0.12d, 1d, J.A(), J.F2((_176, x_936, z_937) => (Val)(((15d * g_26(J.N(J.Add(x_936, (Val)(8d))), J.N(z_937), 12d)) + ((fbm_25((J.N(x_936) * 0.05d), (J.N(z_937) * 0.05d)) - 0.5d) * 5d))))), J.O(L73, "far4", 175d, 60d, 300d, 36d, 30d, 14d, 0.12d, 1d, J.A(), J.F2((_177, x_938, z_939) => (Val)((10d * g_26(J.N(x_938), J.N(z_939), 10d))))));
{ Arr t69 = J.It(far_885); for (int it69 = 0; it69 < t69.n; it69++) { Val f_940 = t69.a[it69];
{ _ = J.M(scene_881, N.add, ref S[1623], buildIsland_164((Val)J.O0().Spread(f_940).Put(N.far, true), default(Val)));
} } }
{ double i_941 = 0d;
for (; (i_941 < 14d); i_941++) { { double cxx_944 = default(double);
double czz_945 = default(double);
double a_942 = (J.N(J.C(R_884)) * 6.28d);
double d_943 = (70d + (J.N(J.C(R_884)) * 220d));
cxx_944 = (Lib.Cos(a_942) * d_943);
czz_945 = ((-88d) + (Lib.Sin(a_942) * d_943));
Val near_946 = (J.T(out Val t70, J.M(ISLANDS_127, N.some, ref S[1624], J.F1((_178, isl_947) => (Val)((Lib.Hypot((cxx_944 - J.Gn(isl_947, N.cx, ref S[1629])), (czz_945 - J.Gn(isl_947, N.cz, ref S[1630]))) < (((J.N(J.Get(isl_947, N.R, ref S[1631])) * J.N((J.T(out Val t72, J.Get(isl_947, N.S, ref S[1632])) ? t72 : (Val)(1d)))) * 1.2d) + 14d)))))) ? t70 : J.M(LANES_151, N.some, ref S[1633], J.F1((_179, p179_0) => { Val p_948 = J.At(p179_0, 0d);
Val q_949 = J.At(p179_0, 1d);
return (Val)((segDist_152(cxx_944, czz_945, p_948, q_949) < 30d)); })));
if (J.T(near_946)) { _ = J.C(R_884);
_ = J.C(R_884);
_ = J.C(R_884);
continue;
}
_ = J.M(scene_881, N.add, ref S[1634], buildIsland_164(J.O(L73, ("crumb" + J.S(i_941)), (Lib.Cos(a_942) * d_943), ((-10d) + (J.N(J.C(R_884)) * 50d)), czz_945, (2d + (J.N(J.C(R_884)) * 5d)), (4d + (J.N(J.C(R_884)) * 7d)), (20d + i_941), 0.14d, 1d, J.A(), J.F0((_180) => (Val)(0d))), default(Val)));
} } }
spots_886 = (Val)J.O0();
Val TS_887(Val id_950) => (J.NN(out Val t74, J.GetK(spots_886, J.Tmp(out Val t73, LEVEL_OF_131(id_950)))) ? t74 : (Val)J.SetK(spots_886, t73, J.O(L74, J.A(), J.A(), J.A(J.A(), J.A(), J.A(), J.A(), J.A()))));
Val RS_888(string id_951) => J.Get(TS_887((Val)(id_951)), N.rocks, ref S[1635]);
Val M_889(Val p_952, Val s_953, Val ry_954, double sy_955) => J.M((Val)new Three.Matrix4(), N.compose, ref S[1636], p_952, J.M((Val)new Three.Quaternion(), N.setFromAxisAngle, ref S[1637], (Val)new Three.Vector3(0d, 1d, 0d), ry_954), (Val)new Three.Vector3(s_953, (J.N(s_953) * sy_955), s_953));
keepClear_890 = (Val)J.A0().Add(J.A("home", 0d, 0d, 30d)).Add(J.A("main", 0d, 0d, 12d)).Add(J.A("main", 6d, 34d, 6d)).Add(J.A("main", 22d, (-30d), 9d)).Add(J.A("main", (-26d), (-8d), 13d)).Add(J.A("main", J.Get(POND_84, N.lx, ref S[1638]), J.Get(POND_84, N.lz, ref S[1639]), 12d)).Add(J.A("main", (-4d), (-40d), 9d)).Add(J.A("main", 14d, 26d, 9d)).Add(J.A("main", (-14d), 30d, 7d)).Add(J.A("main", 0d, 46d, 8d)).Add(J.A("perch", 0d, 0d, 4d)).Add(J.A("crown", 0d, 0d, 3.5d)).Add(J.A("mist", 0d, 0d, 22d)).Add(J.A("mist", (-41d), 0d, 8d)).Add(J.A("mist", (-24d), 5d, 6d)).Add(J.A("mist", 4d, 28d, 7d)).Add(J.A("mist", 24d, (-22d), 11d)).Add(J.A("mist", 14d, (-27d), 6d)).Add(J.A("mist", (-20d), 26d, 8d)).Add(J.A("ledge", 0d, 0d, 3.5d)).Add(J.A("gale", 0d, 0d, 11d)).Add(J.A("gale", 36d, 0d, 8d)).Add(J.A("gale", (-7d), (-9d), 5d)).Add(J.A("gale", 15d, 15d, 5d)).Add(J.A("gale", 24d, 8d, 7d)).AddAll(J.M(CRESTS_80, N.map, ref S[1640], J.F1((_184, c_956) => J.A("gale", (J.Gn(c_956, N.lx, ref S[1641]) / SC_28), (J.Gn(c_956, N.lz, ref S[1642]) / SC_28), 8d)))).Add(J.A("dusk", 0d, 4d, 9d)).Add(J.A("dusk", 0d, (-38d), 8d)).Add(J.A("dusk", (-26d), (-6d), 7d)).Add(J.A("dusk", 26d, 2d, 10d)).Add(J.A("dusk", 0d, 33d, 8d)).Add(J.A("main", 35d, (-10d), 11d)).Add(J.A("main", (-36d), 16d, 11d)).Add(J.A("main", (-12d), 6d, 5d)).Add(J.A("main", (-36d), (-6d), 9d)).Add(J.A("main", (-26d), 8d, 6d)).Add(J.A("mist", 31d, 12d, 10d)).Add(J.A("mist", 4d, (-36d), 6d)).Add(J.A("mist", (-33d), (-19d), 10d)).Add(J.A("gale", 16d, (-14d), 5d)).Add(J.A("gale", 4d, (-14d), 5d)).Add(J.A("gale", 26d, (-12d), 4d)).Add(J.A("gale", (-24d), (-4d), 6d)).Add(J.A("gale", (-16d), 6d, 5d)).Add(J.A("gale", (-25d), 15d, 13d)).Add(J.A("dusk", (-25d), 27d, 10d)).Add(J.A("dusk", 22d, (-28d), 6d)).Add(J.A("hush", 20d, 11d, 11d)).Add(J.A("hush", (-24d), 8d, 4d)).Add(J.A("hush", (-18d), 18d, 4d)).Add(J.A("hush", (-4d), 26d, 4d)).Add(J.A("hush", 12d, 24d, 4d)).Add(J.A("hush", 26d, (-6d), 4d)).Add(J.A("hush", 14d, (-22d), 4d)).Add(J.A("hush", (-6d), (-26d), 4d)).Add(J.A("hush", (-22d), (-14d), 4d)).Add(J.A("main", (-14d), (-28d), 8d)).Add(J.A("mist", (-12d), (-24d), 11d)).Add(J.A("gale", (-18d), (-22d), 10d)).Add(J.A("dusk", 14d, 12d, 9d)).Add(J.A("main", 16d, (-14d), 10d)).Add(J.A("mist", 18d, 14d, 5d)).Add(J.A("gale", (-6d), 26d, 7d)).Add(J.A("dusk", (-20d), (-26d), 6d)).Add(J.A("dusk", 26d, 18d, 2d)).Add(J.A("dusk", 20d, (-16d), 2d)).Add(J.A("dusk", (-8d), (-26d), 2d)).Add(J.A("dusk", (-30d), (-16d), 2d)).Add(J.A("dusk", (-14d), 4d, 2d)).Add(J.A("hush", 0d, 0d, 10d)).Add(J.A("hush", (-30d), 0d, 8d)).Add(J.A("hush", (-15d), (-3d), 5d)).AddAll(J.M(HUSH_TIERS_81, N.map, ref S[1643], J.F1((_185, t_957) => J.A("hush", (J.Gn(t_957, N.lx, ref S[1644]) / SC_28), (J.Gn(t_957, N.lz, ref S[1645]) / SC_28), 6d))));
Val clear_891(string id_958, double lx_959, double lz_960) => J.M(keepClear_890, N.some, ref S[1646], J.F1((_187, k_961) => (Val)((J.Eq(J.At(k_961, 0d), (Val)(id_958)) && (Lib.Hypot((lx_959 - J.N(J.At(k_961, 1d))), (lz_960 - J.N(J.At(k_961, 2d)))) < J.N(J.At(k_961, 3d)))))));
Val scatterTrees_892(string id_962, double count_963, double minR_964, double maxR_965) { Val isl_966 = J.GetK(byId_129, id_962);
{ double n_967 = 0d;
double tries_968 = 0d;
for (; ((n_967 < count_963) && (tries_968 < (count_963 * 30d))); tries_968++) { { double a_969 = (J.N(J.C(R_884)) * 6.28d);
double r_970 = ((minR_964 + ((maxR_965 - minR_964) * Math.Sqrt(J.N(J.C(R_884))))) * J.N(J.Get(isl_966, N.R, ref S[1647])));
double lx_971 = (Lib.Cos(a_969) * r_970);
double lz_972 = (Lib.Sin(a_969) * r_970);
if ((((r_970 > (edgeR_137(isl_966, a_969) - 2.5d)) || J.T(clear_891(id_962, lx_971, lz_972))) || (distToPaths_158(isl_966, lx_971, lz_972) < 3d))) { continue;
}
if ((fbm_25(((lx_971 * 0.06d) + 40d), (lz_972 * 0.06d)) < 0.47d)) { continue;
}
Val p_973 = P_146((Val)(id_962), lx_971, lz_972, (-0.15d));
double s_974 = (4.2d + (J.N(J.C(R_884)) * 2.6d));
_ = J.M(J.GetK(TS_887((Val)(id_962)), ((J.N(J.C(R_884)) < 0.5d) ? "a" : "b")), N.push, ref S[1648], M_889(p_973, (Val)(s_974), (Val)((J.N(J.C(R_884)) * 6.28d)), (0.9d + (J.N(J.C(R_884)) * 0.35d))));
_ = J.M(colliders_153, N.push, ref S[1649], J.O(L75, J.X(p_973, ref S[1650]), J.Z(p_973, ref S[1651]), 0.5d, (J.Yn(p_973, ref S[1652]) + s_974), (s_974 * 0.27d)));
n_967++;
} } }
return default(Val);
}
_ = scatterTrees_892("main", 170d, 0.12d, 0.95d);
_ = scatterTrees_892("mist", 100d, 0.48d, 0.95d);
_ = scatterTrees_892("hush", 50d, 0.35d, 0.95d);
_ = scatterTrees_892("gale", 58d, 0.3d, 0.95d);
_ = scatterTrees_892("dusk", 130d, 0.15d, 0.96d);
{ Arr t76 = (kept319 ??= J.It(J.A(J.A("home", 9d, 3d, 5.5d), J.A("home", (-11d), 7d, 6.2d), J.A("home", 10d, (-9d), 5d), J.A("perch", 4d, (-3d), 5d), J.A("crown", (-3d), 2.5d, 4.5d), J.A("main", (-8d), 44d, 5.8d), J.A("main", 9d, 45d, 5.4d), J.A("ledge", 3.2d, 2.5d, 4.4d), J.A("mist", (-38d), 8d, 5.6d), J.A("mist", (-37d), (-9d), 5.2d)))); for (int it76 = 0; it76 < t76.n; it76++) { Val id_975 = J.At(t76.a[it76], 0d);
Val lx_976 = J.At(t76.a[it76], 1d);
Val lz_977 = J.At(t76.a[it76], 2d);
Val s_978 = J.At(t76.a[it76], 3d);
{ Val p_979 = P_146(id_975, J.N(lx_976), J.N(lz_977), (-0.15d));
_ = J.M(J.GetK(TS_887(id_975), ((J.N(lx_976) > 0d) ? "a" : "b")), N.push, ref S[1653], M_889(p_979, s_978, lx_976, 1d));
_ = J.M(colliders_153, N.push, ref S[1654], J.O(L75, J.X(p_979, ref S[1655]), J.Z(p_979, ref S[1656]), 0.5d, J.Add(J.Y(p_979, ref S[1657]), s_978), (J.N(s_978) * 0.27d)));
} } }
Val scatterRocks_893(string id_980, double count_981) { Val isl_982 = J.GetK(byId_129, id_980);
{ double n_983 = 0d;
double tries_984 = 0d;
for (; ((n_983 < count_981) && (tries_984 < (count_981 * 20d))); tries_984++) { { double a_985 = (J.N(J.C(R_884)) * 6.28d);
double r_986 = ((Math.Sqrt(J.N(J.C(R_884))) * J.N(J.Get(isl_982, N.R, ref S[1658]))) * 0.93d);
double lx_987 = (Lib.Cos(a_985) * r_986);
double lz_988 = (Lib.Sin(a_985) * r_986);
if (((((((r_986 > (edgeR_137(isl_982, a_985) - 1.5d)) || (distToPaths_158(isl_982, lx_987, lz_988) < 2d)) || ((id_980 == "main") && (Lib.Hypot(lx_987, lz_988) < 9d))) || ((id_980 == "mist") && (Lib.Hypot(lx_987, lz_988) < 5d))) || ((id_980 == "hush") && (Lib.Hypot(lx_987, lz_988) < 9d))) || (((id_980 == "gale") || (id_980 == "dusk")) && (Lib.Hypot(lx_987, (lz_988 - ((id_980 == "dusk") ? 4d : 0d))) < 7d)))) { continue;
}
bool big_989 = (J.N(J.C(R_884)) < 0.22d);
double s_990 = (big_989 ? (9d + (J.N(J.C(R_884)) * 9d)) : (3d + (J.N(J.C(R_884)) * 4d)));
Val p_991 = P_146((Val)(id_980), lx_987, lz_988, (-0.1d));
double kind_992 = Math.Floor((J.N(J.C(R_884)) * 5d));
Val m_993 = M_889(p_991, (Val)(s_990), (Val)((J.N(J.C(R_884)) * 6.28d)), (big_989 ? 1.6d : 1.2d));
if (((id_980 == "home") && ((Lib.Hypot((lx_987 - 6d), (lz_988 + 4d)) < 7.5d) || (big_989 && (Lib.Hypot(lx_987, lz_988) < 13d))))) { n_983++;
continue;
}
_ = J.M(J.At(RS_888(id_980), kind_992), N.push, ref S[1659], m_993);
if (big_989) { _ = J.M(colliders_153, N.push, ref S[1660], J.O(L76, J.X(p_991, ref S[1661]), J.Z(p_991, ref S[1662]), (s_990 * 0.13d), (J.Yn(p_991, ref S[1663]) + (s_990 * 0.11d)), (s_990 * 0.2d), (J.Yn(p_991, ref S[1664]) + (s_990 * 0.3d))));
}
n_983++;
} } }
return default(Val);
}
_ = scatterRocks_893("main", 140d);
_ = scatterRocks_893("home", 10d);
_ = scatterRocks_893("perch", 5d);
_ = scatterRocks_893("crown", 3d);
_ = scatterRocks_893("mist", 95d);
_ = scatterRocks_893("ledge", 3d);
_ = scatterRocks_893("hush", 60d);
_ = scatterRocks_893("gale", 70d);
_ = scatterRocks_893("dusk", 90d);
{ Val keep_994 = R_884;
_ = (R_884 = rng_19(9107d));
_ = J.MN(keepClear_890, N.push, ref S[1668], J.A0().AddAll(J.M((Val)J.A0().Add(J.A(0d, (-4d), 34d)).Add(J.A(0d, 78d, 12d)).Add(J.A((-52d), (-46d), 15d)).Add(J.A(58d, (-40d), 21d)).Add(J.A(46d, 22d, 13d)).AddAll(J.M(J.Get(WICK_116, N.fields, ref S[1665]), N.map, ref S[1666], J.F1((_190, f_995) => J.A(J.At(f_995, 0d), J.At(f_995, 1d), (Lib.Max(J.N(J.At(f_995, 2d)), J.N(J.At(f_995, 3d))) * 0.9d))))), N.map, ref S[1667], J.F1((_191, q_996) => (Val)J.A0().Add("wick").AddAll(q_996)))));
_ = scatterTrees_892("wick", 120d, 0.2d, 0.96d);
_ = scatterRocks_893("wick", 70d);
_ = (R_884 = keep_994);
}
{ double i_997 = 0d;
for (; (i_997 < 7d); i_997++) { { double a_998 = (((i_997 / 7d) * 6.28d) + 0.4d);
Val p_999 = P_146((Val)("main"), ((-4d) + (Lib.Cos(a_998) * 6.5d)), ((-40d) + (Lib.Sin(a_998) * 6.5d)), (-0.2d));
_ = J.M(J.At(RS_888("main"), (i_997 % 5d)), N.push, ref S[1669], M_889(p_999, (Val)(14d), (Val)(a_998), 2.6d));
_ = J.M(colliders_153, N.push, ref S[1670], J.O(L70, J.X(p_999, ref S[1671]), J.Z(p_999, ref S[1672]), 1.5d, (J.Yn(p_999, ref S[1673]) + 3d)));
} } }
{ Arr t77 = J.Walk(spots_886); for (int it77 = 0; it77 < t77.n; it77++) { string lv_1000 = J.S(t77.a[it77]);
{ Val F_1003 = default(Val);
Val sp_1001 = J.GetK(spots_886, lv_1000);
Val tag_1002(Val list_1010) => J.M(list_1010, N.forEach, ref S[1674], J.F1((_193, m_1011) => { _ = J.Set(J.Get(m_1011, N.userData, ref S[1676]), N.level, ref S[1677], lv_1000);
return default(Val);
}));
F_1003 = (J.T(out Val t79, J.GetK(FOREST_161, lv_1000)) ? t79 : J.Get(FOREST_161, N.home, ref S[1678]));
Val T_1004 = rng_19(((lv_1000 == "main") ? 4242d : (2424d + (J.Len((Val)(lv_1000)) * 77d))));
Val all_1005 = (Val)J.A0().AddAll(J.Get(sp_1001, N.a, ref S[1679])).AddAll(J.Get(sp_1001, N.b, ref S[1680]));
Val ever_1006 = J.M(all_1005, N.filter, ref S[1681], J.F2((_194, __1012, i_1013) => (Val)(((J.N(i_1013) % J.Gn(F_1003, N.every, ref S[1682])) == 2d))));
Val broad_1007 = J.M(all_1005, N.filter, ref S[1683], J.F2((_195, __1014, i_1015) => (Val)(((J.N(i_1015) % J.Gn(F_1003, N.every, ref S[1684])) != 2d))));
_ = tag_1002(M_flora.plant_22(scene_881, "broad", broad_1007, J.Get(F_1003, N.broad, ref S[1685]), T_1004, quality_883, false));
_ = tag_1002(M_flora.plant_22(scene_881, "pine", ever_1006, J.Get(F_1003, N.pine, ref S[1686]), T_1004, quality_883, false));
Val fallen_1008 = J.A();
Val v_1009 = (Val)new Three.Vector3();
{ Arr t80 = J.It(broad_1007); for (int it80 = 0; it80 < t80.n; it80++) { Val m_1016 = t80.a[it80];
{ _ = J.M(v_1009, N.setFromMatrixPosition, ref S[1687], m_1016);
Val s_1017 = J.At(J.Get(m_1016, N.elements, ref S[1688]), 5d);
Val n_1018 = ((lv_1000 == "main") ? J.At(J.A(6d, 16d, 30d), quality_883) : J.At(J.A(3d, 8d, 14d), quality_883));
{ double i_1019 = 0d;
for (; (i_1019 < J.N(n_1018)); i_1019++) { { double a_1020 = (J.N(J.C(T_1004)) * 6.28d);
double r_1021 = ((0.12d + (Math.Sqrt(J.N(J.C(T_1004))) * 0.75d)) * J.N(s_1017));
double x_1022 = (J.Xn(v_1009, ref S[1689]) + (Lib.Cos(a_1020) * r_1021));
double z_1023 = (J.Zn(v_1009, ref S[1690]) + (Lib.Sin(a_1020) * r_1021));
double y_1024 = groundAt_143(x_1022, z_1023, (J.Yn(v_1009, ref S[1691]) + 2d));
if ((Math.Abs((y_1024 - J.Yn(v_1009, ref S[1693]))) < 2.5d)) { _ = J.M(fallen_1008, N.push, ref S[1694], (Val)new Three.Vector3(x_1022, ((y_1024 + 0.05d) + (J.N(J.C(T_1004)) * 0.22d)), z_1023));
}
} } }
} } }
if (J.T(J.Len(fallen_1008))) { _ = tag_1002(J.A(M_flora.litter_28(scene_881, fallen_1008, J.Get(F_1003, N.broad, ref S[1695]), T_1004)));
}
_ = J.M(J.Get(sp_1001, N.rocks, ref S[1696]), N.forEach, ref S[1697], J.F2((_196, list_1025, i_1026) => { if (!J.T(J.Len(list_1025))) { return default(Val);
}
Val src_1027 = J.M(J.GetK(assets_882, ("rock_single_" + J.S(J.GetK((Val)("ABCDE"), i_1026)))), N.clone, ref S[1698], true);
_ = J.M(src_1027, N.traverse, ref S[1699], J.F1((_197, o_1028) => { if (J.T(J.Get(o_1028, N.isMesh, ref S[1700]))) { _ = J.Set(o_1028, N.material, ref S[1703], J.M(J.Get(o_1028, N.material, ref S[1701]), N.clone, ref S[1702]));
_ = J.Set(J.Get(o_1028, N.material, ref S[1705]), N.userData, ref S[1706], (Val)J.O0());
_ = J.Set(J.Get(o_1028, N.material, ref S[1708]), N.onBeforeCompile, ref S[1709], J.F0((_198) => { return default(Val);
}));
_ = M_shaders.patchRock_23(J.Get(o_1028, N.material, ref S[1710]), false, false);
}
return default(Val);
}));
_ = tag_1002(instanced_165(scene_881, src_1027, list_1025, true));
return default(Val);
}));
} } }
Val density_894 = J.At(J.A(0.5d, 1.5d, 2.3d), quality_883);
Val Rm_895 = R_884;
_ = J.Set(world_168, N.grassMeshes, ref S[1711], J.A());
{ Val keep_1029 = R_884;
_ = (R_884 = rng_19(9211d));
_ = J.M(keepClear_890, N.push, ref S[1712], J.A("down", J.X(J.Get(DOWN_121, N.hark, ref S[1713]), ref S[1714]), J.Z(J.Get(DOWN_121, N.hark, ref S[1715]), ref S[1716]), 24d), J.A("down", J.X(J.Get(DOWN_121, N.horn, ref S[1717]), ref S[1718]), J.Z(J.Get(DOWN_121, N.horn, ref S[1719]), ref S[1720]), 26d), J.A("holl", 0d, (-80d), 27d), J.A("holl", 0d, (-58d), 12d), J.A("fair", 0d, 0d, 70d));
_ = scatterTrees_892("down", 26d, 0.55d, 0.96d);
_ = scatterTrees_892("holl", 95d, 0.76d, 0.97d);
_ = scatterRocks_893("holl", 40d);
_ = scatterTrees_892("fair", 40d, 0.76d, 0.96d);
_ = (R_884 = keep_1029);
}
_ = (R_884 = rng_19(555d));
_ = J.Set(world_168, N.grassJobs, ref S[1721], J.A());
_ = J.Set(world_168, N.scene, ref S[1722], scene_881);
_ = J.Set(world_168, N.quality, ref S[1723], quality_883);
{ Arr t83 = J.It(ISLANDS_127); for (int it83 = 0; it83 < t83.n; it83++) { Val isl_1030 = t83.a[it83];
{ if ((!J.T(J.Get(isl_1030, N.grass, ref S[1724])) || J.T(J.Get(isl_1030, N.noBlades, ref S[1725])))) { continue;
}
Val S_1031 = (J.T(out Val t84, J.Get(isl_1030, N.S, ref S[1726])) ? t84 : (Val)(1d));
_ = J.M(J.Get(world_168, N.grassJobs, ref S[1727]), N.push, ref S[1728], J.O(L77, isl_1030, S_1031, worldKey_171(LEVEL_OF_131(J.Get(isl_1030, N.id, ref S[1729]))), rng_19((555d + (J.N(J.Get(isl_1030, N.seed, ref S[1730])) * 7919d))), 0d, Lib.Round(((((((((J.N(J.Get(isl_1030, N.R, ref S[1731])) * J.N(J.Get(isl_1030, N.R, ref S[1732]))) * J.N(S_1031)) * J.N(S_1031)) * Math.PI) * 7.5d) * J.N(density_894)) * (J.T(J.M(FULL_163, N.has, ref S[1733], J.Get(isl_1030, N.id, ref S[1734]))) ? 1.5d : 1.3d)) * (J.T(out double t85, J.Gn(isl_1030, N.sparse, ref S[1735])) ? t85 : 1d))), J.A()));
} } }
Val fl_896 = J.A();
Val flCols_897 = J.A(16773800d, 16752324d, 16777215d, 12165887d, 16758891d);
{ double n_1032 = 0d;
for (; (n_1032 < (1300d * J.N(density_894))); n_1032++) { { Val isl_1033 = J.At(J.A(J.Get(byId_129, N.main, ref S[1736]), J.Get(byId_129, N.main, ref S[1737]), J.Get(byId_129, N.main, ref S[1738]), J.Get(byId_129, N.main, ref S[1739]), J.Get(byId_129, N.mist, ref S[1740]), J.Get(byId_129, N.mist, ref S[1741]), J.Get(byId_129, N.mist, ref S[1742]), J.Get(byId_129, N.home, ref S[1743]), J.Get(byId_129, N.perch, ref S[1744])), Math.Floor((J.N(J.C(R_884)) * 9d)));
double a_1034 = (J.N(J.C(R_884)) * 6.28d);
double r_1035 = ((Math.Sqrt(J.N(J.C(R_884))) * edgeR_137(isl_1033, a_1034)) * 0.95d);
double lx_1036 = (Lib.Cos(a_1034) * r_1035);
double lz_1037 = (Lib.Sin(a_1034) * r_1035);
if (((J.N(J.Get(surface_160(isl_1033, lx_1036, lz_1037), N.grow, ref S[1746])) < 0.8d) || (fbm_25((lx_1036 * 0.09d), ((lz_1037 * 0.09d) + 20d)) < 0.5d))) { continue;
}
Val S_1038 = (J.T(out Val t86, J.Get(isl_1033, N.S, ref S[1747])) ? t86 : (Val)(1d));
_ = J.M(fl_896, N.push, ref S[1748], J.O(L78, (Val)new Three.Vector3((J.Gn(isl_1033, N.cx, ref S[1749]) + (lx_1036 * J.N(S_1038))), (((J.Gn(isl_1033, N.cy, ref S[1750]) + localH_138(isl_1033, lx_1036, lz_1037)) + 0.55d) + (J.N(J.C(R_884)) * 0.25d)), (J.Gn(isl_1033, N.cz, ref S[1751]) + (lz_1037 * J.N(S_1038)))), LEVEL_OF_131(J.Get(isl_1033, N.id, ref S[1752])), J.At(flCols_897, Math.Floor((J.N(J.C(R_884)) * J.Len(flCols_897))))));
} } }
Val flGeo_898 = M_flora.flowerGeo_27();
Val flMat_899 = M_shaders.patchLit_16((Val)new Three.MeshLambertMaterial(J.O(L79, 1842204d, true, Three.DoubleSide)));
{ Arr t87 = J.It(Lib.New_Set(J.M(fl_896, N.map, ref S[1753], J.F1((_199, f_1039) => J.Get(f_1039, N.lv, ref S[1754]))))); for (int it87 = 0; it87 < t87.n; it87++) { Val lv_1040 = t87.a[it87];
{ Val flower_1042 = default(Val);
Val list_1041 = J.M(fl_896, N.filter, ref S[1755], J.F1((_200, f_1043) => (Val)(J.Eq(J.Get(f_1043, N.lv, ref S[1756]), lv_1040))));
flower_1042 = (Val)new Three.InstancedMesh(flGeo_898, flMat_899, J.Len(list_1041));
_ = J.M(list_1041, N.forEach, ref S[1757], J.F2((_201, f_1044, i_1045) => { _ = J.M(flower_1042, N.setMatrixAt, ref S[1758], i_1045, J.M((Val)new Three.Matrix4(), N.setPosition, ref S[1759], J.Get(f_1044, N.p, ref S[1760])));
_ = J.M(flower_1042, N.setColorAt, ref S[1761], i_1045, (Val)new Three.Color(J.Get(f_1044, N.c, ref S[1762])));
return default(Val);
}));
_ = J.Set(flower_1042, N.frustumCulled, ref S[1763], false);
_ = J.Set(J.Get(flower_1042, N.userData, ref S[1765]), N.level, ref S[1766], lv_1040);
_ = J.M(scene_881, N.add, ref S[1767], flower_1042);
} } }
_ = (R_884 = Rm_895);
Val water_900 = M_shaders.makeWater_36(((J.Gn(POND_84, N.r, ref S[1768]) * SC_28) + 1.5d));
_ = J.M(J.Get(water_900, N.position, ref S[1769]), N.copy, ref S[1770], P_146((Val)("main"), J.Gn(POND_84, N.lx, ref S[1771]), J.Gn(POND_84, N.lz, ref S[1772]), 0d));
_ = J.Set(J.Get(water_900, N.position, ref S[1776]), N.y, ref S[1777], J.Add(J.Y(MAIN_29, ref S[1774]), J.Get(POND_84, N.level, ref S[1775])));
_ = J.M(scene_881, N.add, ref S[1778], water_900);
_ = J.Set(world_168, N.water, ref S[1779], water_900);
{ double i_1046 = 0d;
for (; (i_1046 < 7d); i_1046++) { { double a_1047 = (J.N(J.C(R_884)) * 6.28d);
double r_1048 = ((2d + (J.N(J.C(R_884)) * 5d)) * SC_28);
Val p_1049 = (Val)new Three.Vector3(((J.Xn(MAIN_29, ref S[1780]) + (J.Gn(POND_84, N.lx, ref S[1781]) * SC_28)) + (Lib.Cos(a_1047) * r_1048)), J.Add(J.Add(J.Y(MAIN_29, ref S[1782]), J.Get(POND_84, N.level, ref S[1783])), (Val)(0.02d)), ((J.Zn(MAIN_29, ref S[1784]) + (J.Gn(POND_84, N.lz, ref S[1785]) * SC_28)) + (Lib.Sin(a_1047) * r_1048)));
_ = placeModel_166(scene_881, J.GetK(assets_882, (J.T((i_1046 % 2d)) ? "waterlily_A" : "waterplant_A")), p_1049, 5d, (J.N(J.C(R_884)) * 6d), false);
} } }
Val lake_901 = M_shaders.makeWater_36(((J.Gn(LAKE_85, N.r, ref S[1786]) * SC_28) + 1.5d));
_ = J.M(J.Get(lake_901, N.position, ref S[1787]), N.set, ref S[1788], J.X(MIST_76, ref S[1789]), J.Add(J.Y(MIST_76, ref S[1790]), J.Get(LAKE_85, N.level, ref S[1791])), J.Z(MIST_76, ref S[1792]));
_ = J.Set(lake_901, N.visible, ref S[1793], false);
_ = J.M(scene_881, N.add, ref S[1794], lake_901);
_ = J.Set(world_168, N.lake, ref S[1795], lake_901);
Val jwood_902 = M_shaders.patchLit_16((Val)new Three.MeshLambertMaterial(J.O(L80, 10120002d)));
_ = J.Set(world_168, N.docks, ref S[1796], (Val)J.O0());
{ Arr t90 = (kept320 ??= J.It(J.A(J.A("home", 17.6d, 0.5d, 1d, 0d), J.A("mist", (-42.5d), 0d, (-1d), 0d), J.A("hush", (-32.5d), 0d, (-1d), 0d), J.A("gale", 38.2d, 0d, 1d, 0d), J.A("dusk", 0d, (-40.5d), 0d, (-1d))))); for (int it90 = 0; it90 < t90.n; it90++) { Val id_1050 = J.At(t90.a[it90], 0d);
Val lx_1051 = J.At(t90.a[it90], 1d);
Val lz_1052 = J.At(t90.a[it90], 2d);
Val ox_1053 = J.At(t90.a[it90], 3d);
Val oz_1054 = J.At(t90.a[it90], 4d);
{ Val ja_1055 = P_146(id_1050, J.N(lx_1051), J.N(lz_1052), 0d);
Val out_1056 = (Val)new Three.Vector3(ox_1053, 0d, oz_1054);
Val jb_1057 = J.M(J.M(ja_1055, N.clone, ref S[1797]), N.addScaledVector, ref S[1798], out_1056, 7.5d);
_ = J.M(ramps_154, N.push, ref S[1799], J.O(L81, ja_1055, jb_1057, 1.7d));
double n_1058 = 12d;
Val jm_1059 = (Val)new Three.InstancedMesh((Val)new Three.BoxGeometry((J.T(ox_1053) ? 0.5d : 3.2d), 0.16d, (J.T(ox_1053) ? 3.2d : 0.5d)), jwood_902, n_1058);
{ double i_1060 = 0d;
for (; (i_1060 < n_1058); i_1060++) { { _ = J.M(jm_1059, N.setMatrixAt, ref S[1800], i_1060, J.M((Val)new Three.Matrix4(), N.setPosition, ref S[1801], J.M(J.M(J.M(ja_1055, N.clone, ref S[1802]), N.lerp, ref S[1803], jb_1057, ((i_1060 + 0.5d) / n_1058)), N.setY, ref S[1804], (J.Yn(ja_1055, ref S[1805]) - 0.08d))));
} } }
_ = J.Set(jm_1059, N.castShadow, ref S[1806], true);
_ = J.Set(jm_1059, N.receiveShadow, ref S[1807], true);
_ = J.M(scene_881, N.add, ref S[1808], jm_1059);
{ Arr t91 = (kept321 ??= J.It(J.A(0.5d, 1d))); for (int it91 = 0; it91 < t91.n; it91++) { Val t_1061 = t91.a[it91];
{ { Arr t92 = (kept322 ??= J.It(J.A((-1d), 1d))); for (int it92 = 0; it92 < t92.n; it92++) { Val sg_1062 = t92.a[it92];
{ Val post_1063 = (Val)new Three.Mesh((Val)new Three.CylinderGeometry(0.13d, 0.15d, 2.2d, 6d), jwood_902);
_ = J.M(J.M(J.Get(post_1063, N.position, ref S[1809]), N.copy, ref S[1810], ja_1055), N.lerp, ref S[1811], jb_1057, t_1061);
_ = J.Set(J.Tmp(out Val t93, J.Get(post_1063, N.position, ref S[1812])), N.x, ref S[1814], (J.Xn(t93, ref S[1813]) + ((J.N(oz_1054) * J.N(sg_1062)) * 1.6d)));
_ = J.Set(J.Tmp(out Val t94, J.Get(post_1063, N.position, ref S[1815])), N.z, ref S[1817], (J.Zn(t94, ref S[1816]) + ((J.N(ox_1053) * J.N(sg_1062)) * 1.6d)));
_ = J.Set(J.Tmp(out Val t95, J.Get(post_1063, N.position, ref S[1818])), N.y, ref S[1820], (J.Yn(t95, ref S[1819]) + 0.4d));
_ = J.M(scene_881, N.add, ref S[1821], post_1063);
} } }
} } }
_ = J.SetK(J.Get(world_168, N.docks, ref S[1825]), id_1050, J.O(L82, J.M(J.M(ja_1055, N.clone, ref S[1823]), N.addScaledVector, ref S[1824], out_1056, 6d), out_1056));
} } }
double spH_903 = (ARENA_Y_83 - 2d);
Val spire_904 = (Val)new Three.Mesh((Val)new Three.CylinderGeometry(3.4d, 6.2d, spH_903, 9d, 6d), M_shaders.patchLit_16((Val)new Three.MeshLambertMaterial(J.O(L83, 4866904d, true))));
{ Val pa_1064 = J.Get(J.Get(J.Get(spire_904, N.geometry, ref S[1826]), N.attributes, ref S[1827]), N.position, ref S[1828]);
{ double i_1065 = 0d;
for (; (i_1065 < J.N(J.Get(pa_1064, N.count, ref S[1830]))); i_1065++) { { double y_1066 = J.N(J.M(pa_1064, N.getY, ref S[1831], i_1065));
double k_1067 = (1d + ((fbm_25(((J.N(J.M(pa_1064, N.getX, ref S[1832], i_1065)) * 0.4d) + (y_1066 * 0.3d)), (J.N(J.M(pa_1064, N.getZ, ref S[1833], i_1065)) * 0.4d)) - 0.5d) * 0.5d));
_ = J.M(pa_1064, N.setX, ref S[1834], i_1065, (J.N(J.M(pa_1064, N.getX, ref S[1835], i_1065)) * k_1067));
_ = J.M(pa_1064, N.setZ, ref S[1836], i_1065, (J.N(J.M(pa_1064, N.getZ, ref S[1837], i_1065)) * k_1067));
} } }
_ = J.M(J.Get(spire_904, N.geometry, ref S[1838]), N.computeVertexNormals, ref S[1839]);
}
_ = J.M(J.Get(spire_904, N.position, ref S[1840]), N.set, ref S[1841], J.X(HUSH_77, ref S[1842]), (J.Yn(HUSH_77, ref S[1843]) + (spH_903 / 2d)), J.Z(HUSH_77, ref S[1844]));
_ = J.Set(spire_904, N.castShadow, ref S[1845], true);
_ = J.Set(spire_904, N.receiveShadow, ref S[1846], true);
_ = J.M(scene_881, N.add, ref S[1847], spire_904);
_ = J.M(colliders_153, N.push, ref S[1848], J.O(L70, J.X(HUSH_77, ref S[1849]), J.Z(HUSH_77, ref S[1850]), 6d, (J.Yn(HUSH_77, ref S[1851]) + spH_903)));
Val a_905 = P_146((Val)("home"), 0d, (-18.2d), 0d);
Val b_906 = P_146((Val)("main"), 0d, 50.4d, 0d);
_ = J.M(ramps_154, N.push, ref S[1852], J.O(L81, a_905, b_906, 1.9d));
Val bridge_907 = (Val)new Three.Group();
double len_908 = J.N(J.M(a_905, N.distanceTo, ref S[1853], b_906));
double planks_909 = Math.Floor((len_908 / 0.62d));
Val wood_910 = M_shaders.patchLit_16((Val)new Three.MeshLambertMaterial(J.O(L80, 10120002d)));
Val woodD_911 = M_shaders.patchLit_16((Val)new Three.MeshLambertMaterial(J.O(L80, 7293486d)));
Val plankGeo_912 = (Val)new Three.BoxGeometry(3.4d, 0.16d, 0.5d);
Val pm_913 = (Val)new Three.InstancedMesh(plankGeo_912, wood_910, planks_909);
Val dir_914 = J.M(J.M(J.M(b_906, N.clone, ref S[1854]), N.sub, ref S[1855], a_905), N.normalize, ref S[1856]);
Val q_915 = J.M((Val)new Three.Quaternion(), N.setFromUnitVectors, ref S[1857], (Val)new Three.Vector3(0d, 0d, 1d), dir_914);
{ double i_1068 = 0d;
for (; (i_1068 < planks_909); i_1068++) { { double t_1069 = ((i_1068 + 0.5d) / planks_909);
double sag_1070 = (Lib.Sin((t_1069 * Math.PI)) * 0d);
Val p_1071 = J.M(J.M(a_905, N.clone, ref S[1858]), N.lerp, ref S[1859], b_906, t_1069);
_ = J.Set(p_1071, N.y, ref S[1861], (J.Yn(p_1071, ref S[1860]) + ((-0.08d) - sag_1070)));
_ = J.M(pm_913, N.setMatrixAt, ref S[1862], i_1068, J.M((Val)new Three.Matrix4(), N.compose, ref S[1863], p_1071, J.M(J.M((Val)new Three.Quaternion(), N.copy, ref S[1864], q_915), N.multiply, ref S[1865], J.M((Val)new Three.Quaternion(), N.setFromAxisAngle, ref S[1866], (Val)new Three.Vector3(0d, 1d, 0d), ((J.N(J.C(R_884)) - 0.5d) * 0.08d))), (Val)new Three.Vector3(1d, 1d, 1d)));
} } }
_ = J.Set(pm_913, N.castShadow, ref S[1867], true);
_ = J.Set(pm_913, N.receiveShadow, ref S[1868], true);
_ = J.M(bridge_907, N.add, ref S[1869], pm_913);
Val side_916 = J.M(J.M((Val)new Three.Vector3(), N.crossVectors, ref S[1870], dir_914, (Val)new Three.Vector3(0d, 1d, 0d)), N.normalize, ref S[1871]);
{ Arr t97 = (kept323 ??= J.It(J.A((-1d), 1d))); for (int it97 = 0; it97 < t97.n; it97++) { Val sgn_1072 = t97.a[it97];
{ double posts_1073 = 7d;
{ double i_1075 = 0d;
for (; (i_1075 <= posts_1073); i_1075++) { { Val p_1076 = J.M(J.M(J.M(a_905, N.clone, ref S[1872]), N.lerp, ref S[1873], b_906, (i_1075 / posts_1073)), N.addScaledVector, ref S[1874], side_916, (J.N(sgn_1072) * 1.75d));
Val post_1077 = (Val)new Three.Mesh((Val)new Three.CylinderGeometry(0.11d, 0.13d, 1.5d, 6d), woodD_911);
_ = J.M(J.Get(post_1077, N.position, ref S[1875]), N.copy, ref S[1876], p_1076);
_ = J.Set(J.Tmp(out Val t98, J.Get(post_1077, N.position, ref S[1877])), N.y, ref S[1879], (J.Yn(t98, ref S[1878]) + 0.6d));
_ = J.Set(post_1077, N.castShadow, ref S[1880], true);
_ = J.M(bridge_907, N.add, ref S[1881], post_1077);
if (((i_1075 % 2d) == 0d)) { Val lamp_1078 = (Val)new Three.Mesh((Val)new Three.BoxGeometry(0.26d, 0.32d, 0.26d), (Val)new Three.MeshBasicMaterial(J.O(L80, 16765562d)));
_ = J.M(J.Get(lamp_1078, N.position, ref S[1882]), N.copy, ref S[1883], p_1076);
_ = J.Set(J.Tmp(out Val t99, J.Get(lamp_1078, N.position, ref S[1884])), N.y, ref S[1886], (J.Yn(t99, ref S[1885]) + 1.55d));
_ = J.M(bridge_907, N.add, ref S[1887], lamp_1078);
Val gl_1079 = M_fx.glowSprite_24((Val)(16756816d), 2.2d, 0.85d);
_ = J.M(J.Get(gl_1079, N.position, ref S[1888]), N.copy, ref S[1889], J.Get(lamp_1078, N.position, ref S[1890]));
_ = J.M(bridge_907, N.add, ref S[1891], gl_1079);
}
} } }
Val rope_1074 = (Val)new Three.Mesh((Val)new Three.CylinderGeometry(0.05d, 0.05d, len_908, 5d), woodD_911);
_ = J.M(J.M(J.M(J.Get(rope_1074, N.position, ref S[1892]), N.copy, ref S[1893], a_905), N.lerp, ref S[1894], b_906, 0.5d), N.addScaledVector, ref S[1895], side_916, (J.N(sgn_1072) * 1.75d));
_ = J.Set(J.Tmp(out Val t100, J.Get(rope_1074, N.position, ref S[1896])), N.y, ref S[1898], (J.Yn(t100, ref S[1897]) + 1.2d));
_ = J.M(J.Get(rope_1074, N.quaternion, ref S[1899]), N.setFromUnitVectors, ref S[1900], (Val)new Three.Vector3(0d, 1d, 0d), dir_914);
_ = J.M(bridge_907, N.add, ref S[1901], rope_1074);
} } }
_ = J.M(scene_881, N.add, ref S[1902], bridge_907);
{ Val gate_1080 = (Val)new Three.Group();
Val stoneG_1081 = M_shaders.patchLit_16((Val)new Three.MeshLambertMaterial(J.O(L83, 9078160d, true)));
Val at_1082 = J.M(J.M(b_906, N.clone, ref S[1903]), N.addScaledVector, ref S[1904], dir_914, (-1.2d));
_ = J.M(J.Get(gate_1080, N.position, ref S[1905]), N.copy, ref S[1906], at_1082);
_ = J.M(J.Get(gate_1080, N.quaternion, ref S[1907]), N.copy, ref S[1908], q_915);
{ Arr t101 = (kept324 ??= J.It(J.A((-1d), 1d))); for (int it101 = 0; it101 < t101.n; it101++) { Val sg_1085 = t101.a[it101];
{ Val pil_1086 = (Val)new Three.Mesh((Val)new Three.BoxGeometry(0.9d, 5.6d, 0.9d), stoneG_1081);
_ = J.M(J.Get(pil_1086, N.position, ref S[1909]), N.set, ref S[1910], (J.N(sg_1085) * 2.75d), 2.5d, 0d);
_ = J.Set(pil_1086, N.castShadow, ref S[1911], true);
_ = J.M(gate_1080, N.add, ref S[1912], pil_1086);
Val cap_1087 = (Val)new Three.Mesh((Val)new Three.BoxGeometry(1.2d, 0.4d, 1.2d), stoneG_1081);
_ = J.M(J.Get(cap_1087, N.position, ref S[1913]), N.set, ref S[1914], (J.N(sg_1085) * 2.75d), 5.45d, 0d);
_ = J.M(gate_1080, N.add, ref S[1915], cap_1087);
} } }
Val lintel_1083 = (Val)new Three.Mesh((Val)new Three.BoxGeometry(7d, 0.8d, 1.1d), stoneG_1081);
_ = J.Set(J.Get(lintel_1083, N.position, ref S[1917]), N.y, ref S[1918], 5.9d);
_ = J.Set(lintel_1083, N.castShadow, ref S[1919], true);
_ = J.M(gate_1080, N.add, ref S[1920], lintel_1083);
Val veil_1084 = (Val)new Three.Mesh((Val)new Three.PlaneGeometry(4.7d, 5.6d), (Val)new Three.ShaderMaterial(J.O(L84, true, false, Three.DoubleSide, Three.AdditiveBlending, false, J.O(L85, J.Get(M_shaders.U_3, N.uTime, ref S[1921])), "varying vec2 vUv; void main(){ vUv = uv; gl_Position = projectionMatrix * modelViewMatrix * vec4(position, 1.0); }", "uniform float uTime; varying vec2 vUv;\n        float n(vec2 p){ return sin(p.x * 3.1 + uTime * 0.7) * sin(p.y * 2.3 - uTime * 0.5) + sin((p.x + p.y) * 4.7 + uTime * 0.9) * 0.5; }\n        void main(){ float edge = smoothstep(0.0, 0.18, vUv.x) * smoothstep(1.0, 0.82, vUv.x) * smoothstep(0.0, 0.1, vUv.y) * smoothstep(1.0, 0.75, vUv.y);\n          float m = 0.45 + 0.3 * n(vUv * 3.0) + 0.15 * n(vUv * 7.0 + 3.0); gl_FragColor = vec4(mix(vec3(0.55, 0.65, 0.85), vec3(1.0, 0.92, 0.8), vUv.y) * m * edge * 1.4, 1.0); }")));
_ = J.Set(J.Get(veil_1084, N.position, ref S[1923]), N.y, ref S[1924], 2.75d);
_ = J.Set(veil_1084, N.renderOrder, ref S[1925], 17d);
_ = J.M(gate_1080, N.add, ref S[1926], veil_1084);
_ = J.Set(J.Get(gate_1080, N.userData, ref S[1928]), N.global, ref S[1929], true);
_ = J.M(scene_881, N.add, ref S[1930], gate_1080);
_ = J.Set(world_168, N.veil, ref S[1931], gate_1080);
}
lh_917 = (Val)new Three.Group();
Val lp_918 = P_146((Val)("home"), (-6d), (-3d), (-0.3d));
_ = J.M(J.Get(lh_917, N.position, ref S[1932]), N.copy, ref S[1933], lp_918);
Val white_919 = M_shaders.patchLit_16((Val)new Three.MeshLambertMaterial(J.O(L80, 15985369d)));
Val red_920 = M_shaders.patchLit_16((Val)new Three.MeshLambertMaterial(J.O(L80, 13129021d)));
Val stone_921 = M_shaders.patchLit_16((Val)new Three.MeshLambertMaterial(J.O(L80, 9078160d)));
Val roofM_922 = M_shaders.patchLit_16((Val)new Three.MeshLambertMaterial(J.O(L80, 3360878d)));
Val add_923(Val geo_1088, Val mat_1089, double y_1090, bool sh_1091) { Val m_1092 = (Val)new Three.Mesh(geo_1088, mat_1089);
_ = J.Set(J.Get(m_1092, N.position, ref S[1935]), N.y, ref S[1936], y_1090);
_ = J.Set(m_1092, N.castShadow, ref S[1937], sh_1091);
_ = J.Set(m_1092, N.receiveShadow, ref S[1938], true);
_ = J.M(lh_917, N.add, ref S[1939], m_1092);
return m_1092;
}
_ = add_923((Val)new Three.CylinderGeometry(3.3d, 3.7d, 1.4d, 14d), stone_921, 0.7d, true);
{ double i_1093 = 0d;
for (; (i_1093 < 5d); i_1093++) { { double r0_1094 = (2.9d - (i_1093 * 0.22d));
double r1_1095 = (r0_1094 - 0.22d);
_ = add_923((Val)new Three.CylinderGeometry(r1_1095, r0_1094, 2.6d, 14d), (J.T((i_1093 % 2d)) ? red_920 : white_919), (2.7d + (i_1093 * 2.6d)), true);
} } }
_ = add_923((Val)new Three.CylinderGeometry(2.7d, 2.2d, 0.4d, 14d), stone_921, 14.6d, true);
Val lampMat_924 = (Val)new Three.MeshBasicMaterial(J.O(L80, 3752540d));
_ = J.Set(world_168, N.lampMat, ref S[1940], lampMat_924);
_ = add_923((Val)new Three.CylinderGeometry(1.5d, 1.5d, 2.2d, 10d), lampMat_924, 15.9d, false);
_ = add_923((Val)new Three.ConeGeometry(2.3d, 2.2d, 10d), roofM_922, 18.1d, true);
Val door_925 = add_923((Val)new Three.BoxGeometry(1.3d, 2.3d, 0.3d), M_shaders.patchLit_16((Val)new Three.MeshLambertMaterial(J.O(L80, 5978662d))), 2.2d, true);
_ = J.M(J.Get(door_925, N.position, ref S[1941]), N.set, ref S[1942], (Lib.Sin(0.9d) * 3.05d), 2.2d, (Lib.Cos(0.9d) * 3.05d));
_ = J.Set(J.Get(door_925, N.rotation, ref S[1944]), N.y, ref S[1945], 0.9d);
Val beamMat_926 = (Val)new Three.MeshBasicMaterial(J.O(L86, 16769696d, true, 0.16d, Three.AdditiveBlending, false, Three.DoubleSide, false));
Val beams_927 = (Val)new Three.Group();
_ = J.Set(J.Get(beams_927, N.position, ref S[1947]), N.y, ref S[1948], 15.9d);
_ = J.Set(beams_927, N.visible, ref S[1949], false);
{ Arr t108 = (kept325 ??= J.It(J.A((-1d), 1d))); for (int it108 = 0; it108 < t108.n; it108++) { Val sgn_1096 = t108.a[it108];
{ Val c_1097 = (Val)new Three.Mesh((Val)new Three.ConeGeometry(7d, 90d, 16d, 1d, true), beamMat_926);
_ = J.Set(J.Get(c_1097, N.rotation, ref S[1951]), N.z, ref S[1952], ((J.N(sgn_1096) * Math.PI) / 2d));
_ = J.Set(J.Get(c_1097, N.position, ref S[1954]), N.x, ref S[1955], (J.N(sgn_1096) * 45d));
_ = J.M(beams_927, N.add, ref S[1956], c_1097);
} } }
_ = J.M(lh_917, N.add, ref S[1957], beams_927);
_ = J.Set(world_168, N.beams, ref S[1958], beams_927);
_ = J.Set(world_168, N.lighthouse, ref S[1959], lh_917);
_ = J.M(scene_881, N.add, ref S[1960], lh_917);
_ = J.M(colliders_153, N.push, ref S[1961], J.O(L70, J.X(lp_918, ref S[1962]), J.Z(lp_918, ref S[1963]), 3.9d, 30d));
Val prop_928(string name_1098, string id_1099, double lx_1100, double lz_1101, double s_1102, double ry_1103, double cr_1104) { Val p_1105 = P_146((Val)(id_1099), lx_1100, lz_1101, (-0.05d));
Val o_1106 = placeModel_166(scene_881, J.GetK(assets_882, name_1098), p_1105, s_1102, ry_1103, true);
if (J.T(cr_1104)) { _ = J.M(colliders_153, N.push, ref S[1964], J.O(L70, J.X(p_1105, ref S[1965]), J.Z(p_1105, ref S[1966]), cr_1104, (J.Yn(p_1105, ref S[1967]) + 6d)));
}
return o_1106;
}
_ = prop_928("tent", "home", 7d, (-5d), 5d, (-0.6d), 1.8d);
_ = prop_928("barrel", "home", 2.5d, (-6.5d), 5d, 0d, 0.7d);
_ = prop_928("crate_A_big", "home", 3.6d, (-7.6d), 5d, 0.4d, 0.9d);
_ = prop_928("sack", "home", 4.6d, (-6.2d), 5d, 1d, 0d);
_ = prop_928("flag_blue", "home", (-1.5d), (-16d), 6d, 0d, 0d);
_ = prop_928("building_home_A_blue", "main", 15d, 27d, 7.5d, (-2.2d), 3.4d);
_ = prop_928("building_home_B_blue", "main", 22d, 22d, 7.5d, 2.6d, 3.4d);
_ = prop_928("building_well_blue", "main", 13d, 19d, 6d, 0d, 1.6d);
_ = prop_928("building_destroyed", "main", 23d, 31d, 7d, 1.1d, 3d);
_ = prop_928("wheelbarrow", "main", 10d, 24d, 5d, 2d, 0d);
_ = prop_928("crate_A_big", "main", 18d, 22d, 5d, 0.3d, 0.9d);
_ = prop_928("barrel", "main", 19.5d, 23d, 5d, 0d, 0.7d);
wm_929 = prop_928("building_windmill_blue", "main", (-14d), 30d, 9d, 0.5d, 3.2d);
_ = J.Set(world_168, N.windmill, ref S[1968], wm_929);
_ = J.Set(J.Get(wm_929, N.userData, ref S[1970]), N.blades, ref S[1971], J.A());
_ = J.M(wm_929, N.traverse, ref S[1972], J.F1((_204, o_1107) => { if (J.T(J.M(Lib.Regex("fan", "i"), N.test, ref S[1973], J.Get(o_1107, N.name, ref S[1974])))) { _ = J.M(J.Get(J.Get(wm_929, N.userData, ref S[1975]), N.blades, ref S[1976]), N.push, ref S[1977], o_1107);
}
return default(Val);
}));
{ double i_1108 = 0d;
for (; (i_1108 < 16d); i_1108++) { { Val c_1109 = J.M(J.GetK(assets_882, (J.T((i_1108 % 2d)) ? "cloud_big" : "cloud_small")), N.clone, ref S[1978], true);
_ = J.M(c_1109, N.traverse, ref S[1979], J.F1((_205, o_1112) => { if (J.T(J.Get(o_1112, N.isMesh, ref S[1980]))) { _ = J.Set(o_1112, N.material, ref S[1981], M_shaders.patchLit_16((Val)new Three.MeshLambertMaterial(J.O(L87, 16777215d, 5593702d))));
}
return default(Val);
}));
double a_1110 = (J.N(J.C(R_884)) * 6.28d);
double d_1111 = (180d + (J.N(J.C(R_884)) * 280d));
_ = J.M(J.Get(c_1109, N.position, ref S[1982]), N.set, ref S[1983], (Lib.Cos(a_1110) * d_1111), (8d + (J.N(J.C(R_884)) * 70d)), ((-60d) + (Lib.Sin(a_1110) * d_1111)));
_ = J.M(J.Get(c_1109, N.scale, ref S[1984]), N.setScalar, ref S[1985], (16d + (J.N(J.C(R_884)) * 22d)));
_ = J.Set(J.Get(c_1109, N.rotation, ref S[1987]), N.y, ref S[1988], (J.N(J.C(R_884)) * 6d));
_ = J.Set(J.Get(c_1109, N.userData, ref S[1990]), N.speed, ref S[1991], (0.4d + (J.N(J.C(R_884)) * 0.8d)));
_ = J.M(scene_881, N.add, ref S[1992], c_1109);
_ = J.M(J.Get(world_168, N.decoClouds, ref S[1993]), N.push, ref S[1994], c_1109);
} } }
return default(Val);
}
public static Val updateWorld_177(double dt_1113, double t_1114, Val pos_1115) { { Arr t114 = J.It(J.Get(world_168, N.decoClouds, ref S[1995])); for (int it114 = 0; it114 < t114.n; it114++) { Val c_1116 = t114.a[it114];
{ _ = J.Set(J.Tmp(out Val t115, J.Get(c_1116, N.position, ref S[1996])), N.x, ref S[2000], (J.Xn(t115, ref S[1997]) + (J.Gn(J.Get(c_1116, N.userData, ref S[1998]), N.speed, ref S[1999]) * dt_1113)));
if ((J.Xn(J.Get(c_1116, N.position, ref S[2003]), ref S[2004]) > 400d)) { _ = J.Set(J.Get(c_1116, N.position, ref S[2006]), N.x, ref S[2007], (-400d));
}
if (((double)(J.I(J.N((J.T(out Val t117, J.Get(world_168, N.tick, ref S[2008])) ? t117 : (Val)(0d)))) & J.I(15d)) == 0d)) { _ = J.Set(c_1116, N.visible, ref S[2026], !J.T(J.M(ISLANDS_127, N.some, ref S[2009], J.F1((_207, isl_1117) => (Val)((Lib.Hypot((J.Xn(J.Get(c_1116, N.position, ref S[2018]), ref S[2019]) - J.Gn(isl_1117, N.cx, ref S[2020])), (J.Zn(J.Get(c_1116, N.position, ref S[2021]), ref S[2022]) - J.Gn(isl_1117, N.cz, ref S[2023]))) < ((J.N(J.Get(isl_1117, N.R, ref S[2024])) * J.N((J.T(out Val t119, J.Get(isl_1117, N.S, ref S[2025])) ? t119 : (Val)(1d)))) + 55d)))))));
}
} } }
if (((double)(J.I(J.N(J.Set(world_168, N.tick, ref S[2028], J.Add((J.T(out Val t120, J.Get(world_168, N.tick, ref S[2027])) ? t120 : (Val)(0d)), (Val)(1d))))) & J.I(63d)) == 0d)) { _ = mowFar_175(pos_1115);
}
{ Arr t121 = J.It(J.Get(world_168, N.grassMeshes, ref S[2029])); for (int it121 = 0; it121 < t121.n; it121++) { Val gm_1118 = t121.a[it121];
{ _ = J.Set(gm_1118, N.visible, ref S[2046], (Lib.Hypot((J.Xn(pos_1115, ref S[2038]) - J.Xn(J.Get(gm_1118, N.userData, ref S[2039]), ref S[2040])), (J.Zn(pos_1115, ref S[2041]) - J.Zn(J.Get(gm_1118, N.userData, ref S[2042]), ref S[2043]))) < J.N(J.Add(J.Get(J.Get(gm_1118, N.userData, ref S[2044]), N.R, ref S[2045]), (Val)(120d)))));
if (J.T(J.Get(gm_1118, N.visible, ref S[2047]))) { _ = M_shaders.thinGrass_34(gm_1118, pos_1115);
}
} } }
if (((double)(J.I(J.N(J.Get(world_168, N.tick, ref S[2048]))) & J.I(7d)) == 0d)) { _ = M_flora.thinTrees_23(pos_1115);
}
_ = J.Set(J.Get(world_168, N.lake, ref S[2052]), N.visible, ref S[2053], (J.N(J.Get(LAKE_85, N.level, ref S[2051])) > (-8d)));
_ = J.Set(J.Get(J.Get(world_168, N.lake, ref S[2058]), N.position, ref S[2059]), N.y, ref S[2060], J.Add(J.Y(MIST_76, ref S[2056]), J.Get(LAKE_85, N.level, ref S[2057])));
if (J.T(J.Get(J.Get(world_168, N.beams, ref S[2061]), N.visible, ref S[2062]))) { if (J.T(J.Get(world_168, N.beamLock, ref S[2063]))) { _ = J.Set(J.Tmp(out Val t124, J.Get(J.Get(world_168, N.beams, ref S[2064]), N.rotation, ref S[2065])), N.y, ref S[2073], (J.Yn(t124, ref S[2066]) + (Lib.Atan2(Lib.Sin((-J.Yn(J.Get(J.Get(world_168, N.beams, ref S[2067]), N.rotation, ref S[2068]), ref S[2069]))), Lib.Cos((-J.Yn(J.Get(J.Get(world_168, N.beams, ref S[2070]), N.rotation, ref S[2071]), ref S[2072])))) * Lib.Min(1d, dt_1113))));
} else { _ = J.Set(J.Tmp(out Val t125, J.Get(J.Get(world_168, N.beams, ref S[2074]), N.rotation, ref S[2075])), N.y, ref S[2077], (J.Yn(t125, ref S[2076]) + (dt_1113 * 0.5d)));
}
}
return default(Val);
}
}
}
