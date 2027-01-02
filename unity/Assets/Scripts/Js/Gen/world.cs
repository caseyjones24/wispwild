// Written by unity/tools/translate from src/world.js. Do not edit: change the browser game and run the tool again.
#pragma warning disable
using System;
using Unity.IL2CPP.CompilerServices;

namespace Wisp.Js {
[Il2CppSetOption(Option.NullChecks, false), Il2CppSetOption(Option.ArrayBoundsChecks, false)]
public static class M_world {
static readonly Site[] S = new Site[2110];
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
static readonly Lit L58 = new Lit(N.id, N.cx, N.cy, N.cz, N.R, N.depth, N.seed, N.fine, N.wob, N.grass, N.paths, N.h);
static readonly Lit L59 = new Lit(N.down, N.holl, N.fair, N.reed, N.wick, N.gliss, N.glissW, N.glight, N.mum, N.mumW, N.mplay, N.sspin, N.span, N.spanN, N.spanP, N.spanW, N.shoak, N.sway, N.swayN, N.swayW, N.swayP, N.skiln, N.slip, N.slipN, N.slipS, N.slipW, N.lode, N.lodeN, N.lstar, N.tround, N.trun, N.trunN, N.trunW, N.wool, N.woolW, N.wbarn, N.weir, N.weirN, N.weirW, N.wstair, N.tind, N.tindN, N.tindW, N.tgran, N.year, N.yearW, N.yalm, N.ring, N.ringW, N.rgyre, N.roll, N.rollW, N.rmill, N.tee, N.teeW, N.tscale, N.bbell, N.bub, N.bubW, N.cspore, N.cap, N.capW, N.echo, N.pkal, N.prism, N.prismW, N.stower, N.dpyr, N.bkeep, N.tgrotto, N.rvault, N.cforge, N.ctower, N.storm, N.stormW, N.spire, N.dune, N.moon, N.moonN, N.moonW, N.moonE, N.bloom, N.sun, N.shell, N.keep, N.tide, N.clock, N.clockisle, N.rime, N.cinder, N.cspout, N.craft, N.chollow, N.home, N.main, N.perch, N.step1, N.step2, N.crown, N.mist, N.ledge, N.hush, N.h1, N.h2, N.h3, N.h4, N.arena, N.gale, N.gc1, N.gc2, N.gc3, N.dusk);
static readonly Lit L60 = new Lit(N.home, N.main, N.mist, N.down, N.holl, N.fair, N.reed, N.wick, N.gale, N.dusk, N.hush);
static readonly Lit L61 = new Lit(N.broad, N.pine, N.every);
static readonly Lit L62 = new Lit(N.dune, N.bub, N.rime, N.gliss, N.cinder, N.prism, N.sun, N.shell, N.tide, N.moon);
static readonly Lit L63 = new Lit(N.windmill, N.lighthouse, N.water, N.grassMeshes, N.decoClouds);
static readonly Lit L64 = new Lit(N.y, N.r, N.g, N.b, N.grow);
static readonly Lit L65 = new Lit(N.y, N.id, N.region);
static readonly Lit L66 = new Lit(N.y, N.depth, N.x, N.z);
static readonly Lit L67 = new Lit(N.color, N.grow);
static readonly Lit L68 = new Lit(N.NR, N.NS, N.y, N.col, N.grow);
static readonly Lit L69 = new Lit(N.vertexColors);
static readonly Lit L70 = new Lit(N.vertexColors, N.flatShading);
static readonly Lit L71 = new Lit(N.x, N.z, N.r, N.top);
static readonly Lit L72 = new Lit(N.x, N.z, N.R, N.isle, N.thin);
static readonly Lit L73 = new Lit(N.isl, N.grp, N.w, N.done);
static readonly Lit L74 = new Lit(N.id, N.cx, N.cy, N.cz, N.R, N.depth, N.seed, N.wob, N.grass, N.paths, N.h);
static readonly Lit L75 = new Lit(N.a, N.b, N.rocks);
static readonly Lit L76 = new Lit(N.x, N.z, N.r, N.top, N.cr);
static readonly Lit L77 = new Lit(N.x, N.z, N.r, N.top, N.cr, N.ctop);
static readonly Lit L78 = new Lit(N.isl, N.S, N.w, N.R, N.n, N.count, N.blades);
static readonly Lit L79 = new Lit(N.p, N.lv, N.c);
static readonly Lit L80 = new Lit(N.emissive, N.vertexColors, N.side);
static readonly Lit L81 = new Lit(N.color);
static readonly Lit L82 = new Lit(N.a, N.b, N.w);
static readonly Lit L83 = new Lit(N.pos, N.@out);
static readonly Lit L84 = new Lit(N.color, N.flatShading);
static readonly Lit L85 = new Lit(N.transparent, N.depthWrite, N.side, N.blending, N.fog, N.uniforms, N.vertexShader, N.fragmentShader);
static readonly Lit L86 = new Lit(N.uTime);
static readonly Lit L87 = new Lit(N.color, N.transparent, N.opacity, N.blending, N.depthWrite, N.side, N.fog);
static readonly Lit L88 = new Lit(N.color, N.emissive);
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
public static Val SHELL_65;
public static Val SUN_66;
public static Val SCOURTS_67;
public static Val TIDE_68;
public static Val TSHRINES_69;
public static Val TBARS_70;
public static Val TSEA_71;
public static Val CTOWERS_72;
public static Val CPIVOT_73;
public static Val RLAKE_74;
public static Val RMESA_75;
public static Val RSPIRE_76;
public static Val MIST_77;
public static Val HUSH_78;
public static Val GALE_79;
public static Val DUSK_80;
public static Val CRESTS_81;
public static Val HUSH_TIERS_82;
public static double ARENA_R_83;
public static double ARENA_Y_84;
public static Val POND_85;
public static Val LAKE_86;
public static Val WATERS_87;
public static Val YR_88;
public static Val TF_91;
public static Val WF_92;
public static Val WO_93;
public static Val TR_95;
public static Val LD_96;
public static Val SD_98;
public static Val MF_100;
public static Val MUM_BARE_101;
public static Val GL_104;
public static Val glissRects_105;
public static Val SP_110;
public static Val SW_112;
public static Val WICK_117;
public static Val REED_120;
public static Val DOWN_122;
public static Val HOLL_124;
public static Val FAIR_126;
public static Val ISLANDS_128;
public static Val ROADS_129;
public static Val SCENERY_130;
public static Val byId_131;
public static Val REGION_132;
public static Val LEVELS_134;
public static double CELL_141;
public static Val NONE_142;
public static Val near_143;
public static Val LANES_153;
public static Val colliders_155;
public static Val ramps_156;
public static Val PAL_159;
public static Val tmpC_161;
public static Val FOREST_163;
public static Val GROUND_OF_164;
public static Val FULL_165;
public static Val world_170;
public static Val FA_171;
static Arr kept348;
static Arr kept349;
static Arr kept350;
static Arr kept351;
static Arr kept352;
static Arr kept353;
static Arr kept354;
static Arr kept355;
static Arr kept356;
static Arr kept357;
static Arr kept358;
static Arr kept359;
static Val yearH_89_c; public static Val yearH_89_v { get { if (!J.NN(yearH_89_c)) yearH_89_c = J.F2((_, a0, a1) => yearH_89(J.N(a0), J.N(a1))); return yearH_89_c; } }
static Val yearWet_90_c; public static Val yearWet_90_v { get { if (!J.NN(yearWet_90_c)) yearWet_90_c = J.F2((_, a0, a1) => yearWet_90(J.N(a0), J.N(a1))); return yearWet_90_c; } }
static Val woolH_94_c; public static Val woolH_94_v { get { if (!J.NN(woolH_94_c)) woolH_94_c = J.F2((_, a0, a1) => woolH_94(J.N(a0), J.N(a1))); return woolH_94_c; } }
static Val lodeH_97_c; public static Val lodeH_97_v { get { if (!J.NN(lodeH_97_c)) lodeH_97_c = J.F2((_, a0, a1) => lodeH_97(J.N(a0), J.N(a1))); return lodeH_97_c; } }
static Val slipH_99_c; public static Val slipH_99_v { get { if (!J.NN(slipH_99_c)) slipH_99_c = J.F2((_, a0, a1) => slipH_99(J.N(a0), J.N(a1))); return slipH_99_c; } }
static Val mumBare_102_c; public static Val mumBare_102_v { get { if (!J.NN(mumBare_102_c)) mumBare_102_c = J.F2((_, a0, a1) => mumBare_102(J.N(a0), J.N(a1))); return mumBare_102_c; } }
static Val mumH_103_c; public static Val mumH_103_v { get { if (!J.NN(mumH_103_c)) mumH_103_c = J.F2((_, a0, a1) => mumH_103(J.N(a0), J.N(a1))); return mumH_103_c; } }
static Val glissH_109_c; public static Val glissH_109_v { get { if (!J.NN(glissH_109_c)) glissH_109_c = J.F2((_, a0, a1) => glissH_109(J.N(a0), J.N(a1))); return glissH_109_c; } }
static Val spanH_111_c; public static Val spanH_111_v { get { if (!J.NN(spanH_111_c)) spanH_111_c = J.F2((_, a0, a1) => spanH_111(J.N(a0), J.N(a1))); return spanH_111_c; } }
static Val swayH_113_c; public static Val swayH_113_v { get { if (!J.NN(swayH_113_c)) swayH_113_c = J.F2((_, a0, a1) => swayH_113(J.N(a0), J.N(a1))); return swayH_113_c; } }
static Val trunH_114_c; public static Val trunH_114_v { get { if (!J.NN(trunH_114_c)) trunH_114_c = J.F2((_, a0, a1) => trunH_114(J.N(a0), J.N(a1))); return trunH_114_c; } }
static Val weirH_115_c; public static Val weirH_115_v { get { if (!J.NN(weirH_115_c)) weirH_115_c = J.F2((_, a0, a1) => weirH_115(J.N(a0), J.N(a1))); return weirH_115_c; } }
static Val tindH_116_c; public static Val tindH_116_v { get { if (!J.NN(tindH_116_c)) tindH_116_c = J.F2((_, a0, a1) => tindH_116(J.N(a0), J.N(a1))); return tindH_116_c; } }
static Val wickH_119_c; public static Val wickH_119_v { get { if (!J.NN(wickH_119_c)) wickH_119_c = J.F2((_, a0, a1) => wickH_119(a0, a1)); return wickH_119_c; } }
static Val reedH_121_c; public static Val reedH_121_v { get { if (!J.NN(reedH_121_c)) reedH_121_c = J.F2((_, a0, a1) => reedH_121(a0, a1)); return reedH_121_c; } }
static Val downH_123_c; public static Val downH_123_v { get { if (!J.NN(downH_123_c)) downH_123_c = J.F2((_, a0, a1) => downH_123(a0, a1)); return downH_123_c; } }
static Val hollH_125_c; public static Val hollH_125_v { get { if (!J.NN(hollH_125_c)) hollH_125_c = J.F2((_, a0, a1) => hollH_125(a0, a1)); return hollH_125_c; } }
static Val fairH_127_c; public static Val fairH_127_v { get { if (!J.NN(fairH_127_c)) fairH_127_c = J.F2((_, a0, a1) => fairH_127(a0, a1)); return fairH_127_c; } }
static Val regionAt_137_c; public static Val regionAt_137_v { get { if (!J.NN(regionAt_137_c)) regionAt_137_c = J.F3((_, a0, a1, a2) => regionAt_137(J.N(a0), J.N(a1), a2)); return regionAt_137_c; } }
static Val groundAt_145_c; public static Val groundAt_145_v { get { if (!J.NN(groundAt_145_c)) groundAt_145_c = J.F3((_, a0, a1, a2) => groundAt_145(J.N(a0), J.N(a1), (J.Def(a2) ? J.N(a2) : 1000000000d))); return groundAt_145_c; } }
static Val P_148_c; public static Val P_148_v { get { if (!J.NN(P_148_c)) P_148_c = J.F4((_, a0, a1, a2, a3) => P_148(a0, J.N(a1), J.N(a2), (J.Def(a3) ? J.N(a3) : 0d))); return P_148_c; } }
static Val worldKey_173_c; public static Val worldKey_173_v { get { if (!J.NN(worldKey_173_c)) worldKey_173_c = J.F1((_, a0) => worldKey_173(a0)); return worldKey_173_c; } }
internal static bool begun;
// As before the first start: nothing of the last one is held on to.
public static void Again() { begun = false; HX_20 = default(Val); HZ_21 = default(Val); HV_22 = default(Val); SC_28 = default(double); MAIN_29 = default(Val); CINDER_30 = default(Val); CSPOUT_31 = default(Val); CRAFT_32 = default(Val); CHOLLOW_33 = default(Val); CINDER_ISLES_34 = default(Val); RIME_35 = default(Val); CLOCK_36 = default(Val); BLOOM_38 = default(Val); BMESAS_39 = default(Val); MOON_40 = default(Val); MOON_ISLETS_41 = default(Val); SPIRE_42 = default(Val); DUNE_43 = default(Val); DPITS_44 = default(Val); STORM_45 = default(Val); ROLL_46 = default(Val); RING_47 = default(Val); YEAR_48 = default(Val); TIND_49 = default(Val); WOOL_50 = default(Val); TRUN_51 = default(Val); LODE_52 = default(Val); SWAY_53 = default(Val); GLISS_54 = default(Val); MUM_55 = default(Val); SPAN_56 = default(Val); SLIP_57 = default(Val); WEIR_58 = default(Val); TEE_59 = default(Val); BUB_60 = default(Val); CAP_61 = default(Val); ECHO_62 = default(Val); PRISM_63 = default(Val); SOLO_64 = default(Val); SHELL_65 = default(Val); SUN_66 = default(Val); SCOURTS_67 = default(Val); TIDE_68 = default(Val); TSHRINES_69 = default(Val); TBARS_70 = default(Val); TSEA_71 = default(Val); CTOWERS_72 = default(Val); CPIVOT_73 = default(Val); RLAKE_74 = default(Val); RMESA_75 = default(Val); RSPIRE_76 = default(Val); MIST_77 = default(Val); HUSH_78 = default(Val); GALE_79 = default(Val); DUSK_80 = default(Val); CRESTS_81 = default(Val); HUSH_TIERS_82 = default(Val); ARENA_R_83 = default(double); ARENA_Y_84 = default(double); POND_85 = default(Val); LAKE_86 = default(Val); WATERS_87 = default(Val); YR_88 = default(Val); TF_91 = default(Val); WF_92 = default(Val); WO_93 = default(Val); TR_95 = default(Val); LD_96 = default(Val); SD_98 = default(Val); MF_100 = default(Val); MUM_BARE_101 = default(Val); GL_104 = default(Val); glissRects_105 = default(Val); SP_110 = default(Val); SW_112 = default(Val); WICK_117 = default(Val); REED_120 = default(Val); DOWN_122 = default(Val); HOLL_124 = default(Val); FAIR_126 = default(Val); ISLANDS_128 = default(Val); ROADS_129 = default(Val); SCENERY_130 = default(Val); byId_131 = default(Val); REGION_132 = default(Val); LEVELS_134 = default(Val); CELL_141 = default(double); NONE_142 = default(Val); near_143 = default(Val); LANES_153 = default(Val); colliders_155 = default(Val); ramps_156 = default(Val); PAL_159 = default(Val); tmpC_161 = default(Val); FOREST_163 = default(Val); GROUND_OF_164 = default(Val); FULL_165 = default(Val); world_170 = default(Val); FA_171 = default(Val); }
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
SHELL_65 = J.O(L0, 3300d, 40d, (-2300d));
SUN_66 = J.O(L0, 2300d, 30d, (-2300d));
SCOURTS_67 = J.A(J.O(L4, 0d, (-27d), 0d), J.O(L4, 23.4d, 13.5d, 2.094d), J.O(L4, (-23.4d), 13.5d, 4.189d));
TIDE_68 = J.O(L0, 0d, 4d, (-3200d));
TSHRINES_69 = J.A(J.O(L1, 27d, (-2d)), J.O(L1, (-21d), (-9d)), J.O(L1, 0d, (-27d)));
TBARS_70 = J.A(J.A(J.A(9d, 4d), J.A(15d, 10d), J.A(22d, 8d), J.A(27d, 1d)), J.A(J.A((-8d), 8d), J.A((-15d), 15d), J.A((-24d), 14d)));
TSEA_71 = J.O(L5, (-1.7d), 1.3d, (-3d));
CTOWERS_72 = J.A(J.O(L1, (-24d), (-4d)), J.O(L1, 24d, (-4d)));
CPIVOT_73 = J.O(L6, 0d, (-36d), 14d);
RLAKE_74 = J.O(L7, 26d, 2d, 13d, 3d);
RMESA_75 = J.O(L1, (-28d), (-4d));
RSPIRE_76 = J.O(L1, (-16d), 20d);
MIST_77 = J.O(L0, 210d, 4d, 10d);
HUSH_78 = J.O(L0, 205d, 0d, (-255d));
GALE_79 = J.O(L0, (-195d), 8d, 40d);
DUSK_80 = J.O(L0, 10d, (-4d), 215d);
CRESTS_81 = J.A(J.O(L8, "gc1", (((-7d) * SC_28) - 7d), (((-9d) * SC_28) - 9d), 10d, 6.5d), J.O(L8, "gc2", (((-7d) * SC_28) + 23d), (((-9d) * SC_28) - 11d), 18d, 6d), J.O(L8, "gc3", ((15d * SC_28) - 7d), ((15d * SC_28) + 9d), 27d, 6d));
HUSH_TIERS_82 = J.M(J.A(200d, 164d, 128d, 92d), N.map, ref S[1], J.F2((_1, deg_211, k_212) => J.O(L8, ("h" + J.S(J.Add(k_212, (Val)(1d)))), (Lib.Cos(((J.N(deg_211) * Math.PI) / 180d)) * 30d), (Lib.Sin(((J.N(deg_211) * Math.PI) / 180d)) * 30d), (6.5d * J.N(J.Add(k_212, (Val)(1d)))), 7.5d)));
ARENA_R_83 = (15d * SC_28);
ARENA_Y_84 = 32d;
POND_85 = J.O(L9, "main", 24d, 12d, 9.5d, (-1.55d));
LAKE_86 = J.O(L10, "mist", 0d, 0d, 19d, (-12d), (-0.85d));
WATERS_87 = J.A(POND_85, LAKE_86);
YR_88 = J.O(L11, (-10d), 3d, 4.2d, 3.2d, (-50d), 17.8d, 2d, 1.5d, 1.75d, J.A(), false, J.O(L12, 26d, (-10d), 6.5d, 13d), J.O(L12, (-26d), 12d, 5.5d, 11d), J.O(L13, 0d, (-27d), 8d, 6d));
TF_91 = J.O(L14, 2d, J.O(L12, 28d, (-8d), 6d, 13d), J.O(L12, (-22d), (-16d), 2.2d, 22d), J.O(L1, 0d, 4d));
WF_92 = J.O(L15, 1.5d, J.O(L1, 0d, (-4d)), J.O(L16, 8d, 17.5d), J.O(L16, 20d, 9.5d), J.O(L1, (-24d), 13d), J.O(L17, J.A(J.A(1.4d, (-4d)), J.A(14.4d, (-4d))), J.A(J.A(0d, (-5.4d)), J.A(0d, (-17.5d))), J.A(J.A((-1.4d), (-4d)), J.A((-7.6d), (-4d))), J.A(J.A(0d, (-2.6d)), J.A(0d, 7d), J.A(3d, 9d), J.A(3d, 22d), J.A(4.4d, 28.5d)), J.A(J.A(0.8d, (-17.5d)), J.A(6d, (-17.5d)), J.A(6d, (-38.6d))), J.A(J.A((-0.6d), (-18.3d)), J.A((-0.9d), (-25.1d))), J.A(J.A(3.6d, 29.2d), J.A(0.4d, 32.6d)), J.A(J.A(4.4d, 29.6d), J.A(4.4d, 33.4d)), J.A(J.A(5.2d, 29.2d), J.A(8.4d, 32.6d))));
WO_93 = J.O(L18, 1.5d, J.O(L19, 27d, 4d, 7d, 10.5d, 11.5d, 6d), J.O(L1, 13d, 19.5d), J.O(L1, 22.2d, 13.2d), J.O(L12, 0d, (-31d), 6.5d, 13d), J.O(L1, 0d, (-21.6d)), J.O(L12, 31d, 20d, 1.8d, 8.5d), J.O(L1, (-22d), 20d), J.O(L1, (-4d), 6d));
TR_95 = J.O(L20, 1.5d, J.O(L21, (-3d), (-16d), 3d, 15d, 3d), J.O(L12, 26d, (-2d), 8d, 12d), J.O(L1, 9d, 24d), J.O(L1, (-24d), 24d), 6d);
LD_96 = J.O(L22, 1.5d, J.O(L23, 24d, (-4d), 7d), J.O(L12, (-26d), 6d, 6d, 8d), J.O(L1, 20d, 22d), J.O(L1, (-8d), 20d), J.O(L1, (-20d), (-20d)));
SD_98 = J.O(L24, 1.5d, J.O(L12, 26d, (-4d), 8d, 10d), J.O(L1, (-10d), 20d), J.O(L1, (-22d), (-20d)), J.O(L3, (-30d), (-26d), 3.2d), J.A(J.A(12d, 16d, 9d), J.A(0d, (-30d), 8d), J.A((-30d), 0d, 7d), J.A(26d, (-4d), 18d)));
MF_100 = J.O(L25, 1.5d, J.O(L3, 30d, (-6d), 6d), J.O(L12, 22d, 28d, 2.2d, 11d), J.O(L1, (-22d), (-15d)), J.O(L1, 6d, 16d), J.O(L1, (-18d), 26d), J.A(J.A(0d, 38d, 6d), J.A(30d, (-6d), 9d), J.A(19d, 8d, 9d), J.A(6d, 16d, 4d), J.A(5d, (-27d), 17d), J.A((-22d), (-15d), 11d), J.A((-27.5d), 2.5d, 10.5d), J.A((-18d), 26d, 8d), J.A(22d, 28d, 5d)));
MUM_BARE_101 = J.A(J.A(22d, 38d, 6d, 20d), J.A((-56d), (-32d), (-6d), 14d), J.A((-9.8d), 7.8d, (-57.8d), (-44.2d)), J.A((-12d), 32d, (-39.6d), (-36.4d)), J.A((-38d), (-19.6d), 36.4d, 47d));
GL_104 = J.O(L26, 1.5d, 0.2d, 1.5d, 3d, J.O(L1, 0d, 42d), J.O(L1, (-36.5d), 50d), J.O(L1, (-45d), 0d), J.O(L27, 0d, (-12d), 50d, 32d), J.O(L28, J.O(L29, 24d, (-18d), "ice", J.A("...........", "........B..", "...........", "...........", "......N....", "...........", "....B......", ".#.........", "...........", ".........#.")), J.O(L29, (-13.5d), (-60d), "ice", J.A("~~~~~~~~~", "~~~~L~~~~", "~~~~P~~~~", "~~~~~~~~~", "~~~~~~~~~", "....s....", "....B....", ".........")), J.O(L29, (-21d), (-30d), "ice", J.A("~~~~~~~~~~~~~~", "~~~~~~~~~~~~~~", "~~~~~~~~~~~~~~", "~~~~~~~~~~~~~~", "~~~~~~~~~~~~~~", "~~~~~~~~~~~~~~", "~~~~~~RR~~~~~~", "~~~~~~RR~~~~~~", "~~~~~~~~~~~~~~", "~~~~~~~~~~~~~~", "~~~~~~~~~~~~~~", "~~~~~~~~~~~~~~", "~~~~~~~~~~~~~~", "~~~~~~~~~~~~~~")), J.O(L29, (-60d), (-15d), "ice", J.A("cccccccccc", "cccccccccc", "cc#ccccccc", "cccccccccc", "cccccc#ccc", "cccccccccc", "cccccccccc", "ccc#cccccc", "cccccccccc", "cccccccccc")), J.O(L30, (-50d), 22d, "base", true, J.A("##s#s#s##", "#....#.##", "#..B....#", "#.....B.#", "#.......#", "#.B.....#", "#.......#", "#.......#")), J.O(L29, (-196d), (-40d), "deck", J.A("sP....~.....~~....~.....~~....~....~~...~.....B."))));
_ = J.Set(GL_104, N.dock, ref S[2], J.O(L31, (-67d), (-50d), (-41.5d), (-35.5d)));
_ = J.Set(GL_104, N.light, ref S[3], J.O(L32, 150d, (-6d), 32d, 9d, 15.9d, 23.9d));
{ Val L_280 = J.Get(GL_104, N.light, ref S[4]);
Val y_281 = J.Get(GL_104, N.@base, ref S[5]);
_ = Lib.Object_assign(J.Get(GL_104, N.rinks, ref S[6]), J.O(L33, J.O(L34, (J.Xn(L_280, ref S[7]) - 10.5d), (J.Zn(L_280, ref S[8]) + 2d), y_281, J.A("......P", ".......", "ooooooo", ".......", "#...B..", ".......", ".......")), J.O(L34, (J.Xn(L_280, ref S[9]) - 10.5d), (J.Zn(L_280, ref S[10]) - 25d), J.Add(y_281, J.Get(L_280, N.F1, ref S[11])), J.A("..B#...", ".......", "#...#..", "..#....", "...#...", ".......", ".......")), J.O(L34, (J.Xn(L_280, ref S[12]) - 10.5d), (J.Zn(L_280, ref S[13]) + 5d), J.Add(y_281, J.Get(L_280, N.F2, ref S[14])), J.A(".....B.", ".......", "...P...", "..#.#..", "P...#.B", ".......", "......."))));
}
glissRects_105 = (Val)J.O0();
SP_110 = J.O(L35, 1.5d, J.O(L12, 28d, (-2d), 8d, 14d), J.O(L12, (-22d), 4d, 12d, 8d), J.O(L12, (-10d), (-24d), 3.2d, 8d), J.O(L1, 12d, 22d), J.O(L1, (-20d), 24d), J.A(J.A(0d, 36d, 8d), J.A(12d, 22d, 6d), J.A((-10d), (-24d), 19d), J.A((-20d), 24d, 10d), J.A(4d, 6d, 6d), J.A(0d, (-40d), 6d)));
SW_112 = J.O(L36, 1.5d, J.O(L1, 26d, (-4d)), J.O(L1, (-20d), (-16d)), J.O(L1, (-12d), 22d), J.A(J.A(26d, (-4d), 13d), J.A((-20d), (-16d), 11d), J.A(0d, (-36d), 8d), J.A((-36d), 0d, 8d), J.A((-12d), 22d, 6d)));
WICK_117 = J.O(L37, 4d, 12d, (-385d), 104d, J.O(L1, (-52d), (-46d)), J.O(L12, 58d, (-40d), 17d, 17d), J.O(L1, 0d, (-4d)), J.O(L1, 0d, 78d), J.O(L1, 46d, 22d), "main", J.A(J.A((-52d), 26d, 26d, 17d, 0.3d), J.A(30d, 56d, 21d, 12d, (-0.4d)), J.A((-20d), 62d, 13d, 9d, 0.2d)), J.A(J.A(8d, 40d), J.A(44d, 38d), J.A(78d, 16d), J.A(84d, (-18d)), J.A(44d, (-70d)), J.A(8d, (-82d)), J.A((-28d), (-76d)), J.A((-78d), (-34d)), J.A((-86d), 6d), J.A((-76d), 44d), J.A((-34d), 50d)));
REED_120 = J.O(L38, 500d, 0d, 20d, 152d, J.O(L12, (-114d), 0d, 27d, 2.6d), J.O(L12, 74d, (-74d), 13d, 8d), J.O(L12, 56d, 64d, 5.2d, 25d), J.A(J.A((-22d), (-60d), 10d, 2.4d), J.A(8d, 40d, 11d, 2.8d), J.A(106d, 4d, 11d, 4.5d), J.A((-46d), 90d, 10d, 2.2d), J.A((-72d), (-92d), 9d, 3d), J.A(18d, (-116d), 9d, 2.6d), J.A(112d, 74d, 8d, 2.2d), J.A(56d, 64d, 9d, 1.4d), J.A(16d, 116d, 8d, 2d)));
DOWN_122 = J.O(L39, (-474d), 4d, 60d, 160d, J.O(L3, 124d, 0d, 20d), J.O(L1, (-10d), (-6d)), J.O(L3, (-74d), 62d, 40d));
HOLL_124 = J.O(L40, 20d, (-2d), 432d, 112d, 4.4d, J.O(L12, 0d, (-80d), 24d, 7.4d), J.O(L12, 0d, 34d, 11d, 0.9d), J.A(J.A((-44d), (-18d), 8d, 6.2d), J.A(38d, (-10d), 7d, 5.9d), J.A((-36d), 52d, 8d, 6.2d), J.A(46d, 50d, 8d, 6.3d), J.A(4d, (-30d), 6d, 5.7d)));
FAIR_126 = J.O(L41, 300d, 8d, (-430d), 92d);
ISLANDS_128 = (Val)J.A0().Add(J.O(L42, "home", 0d, 0d, 0d, 19d, 16d, 1d, 0.07d, 1d, J.F2((_2, x_392, z_393) => (Val)((((fbm_25(((J.N(x_392) * 0.09d) + 3d), (J.N(z_393) * 0.09d)) - 0.5d) * 0.9d) + (1.5d * g_26(J.N(J.Add(x_392, (Val)(6d))), J.N(J.Add(z_393, (Val)(3d))), 5d))))), J.A(J.A(J.A(4d, 9d), J.A(1d, 2d), J.A(0d, (-8d)), J.A(0d, (-19d))), J.A(J.A(1d, 2d), J.A((-4d), (-1d)))))).Add(J.O(L42, "keep", 5d, 0.1d, 25d, 8.5d, 9d, 5d, 0.06d, 1d, J.F2((_3, x_394, z_395) => (Val)((0.3d * g_26(J.N(x_394), J.N(z_395), 5d)))), J.A(J.A(J.A(0d, (-8.5d)), J.A(0d, 0d))))).Add(J.O(L43, "main", SC_28, J.X(MAIN_29, ref S[15]), J.Y(MAIN_29, ref S[16]), J.Z(MAIN_29, ref S[17]), 52d, 34d, 2d, 0.09d, 1d, J.F2((_4, x_396, z_397) => (Val)((((((((fbm_25(((J.N(x_396) * 0.045d) + 10d), ((J.N(z_397) * 0.045d) + 3d)) - 0.5d) * 2.2d) + (13d * g_26(J.N(J.Add(x_396, (Val)(26d))), J.N(J.Add(z_397, (Val)(8d))), 11d))) + (2.4d * sstep_27(13d, 8d, Lib.Hypot(J.N(x_396), J.N(z_397))))) - (3.2d * g_26((J.N(x_396) - 24d), (J.N(z_397) - 12d), 7d))) + (4d * g_26((J.N(x_396) - 22d), J.N(J.Add(z_397, (Val)(30d))), 9d))) + (3d * g_26(J.N(J.Add(x_396, (Val)(4d))), J.N(J.Add(z_397, (Val)(40d))), 10d))))), J.A(J.A(J.A(0d, 52d), J.A(2d, 40d), J.A(5d, 30d), J.A(2d, 16d), J.A(0d, 8d)), J.A(J.A(2d, 16d), J.A((-10d), 10d), J.A((-18d), 2d), J.A((-24d), (-6d))), J.A(J.A(0d, (-8d)), J.A(2d, (-22d)), J.A((-2d), (-36d))), J.A(J.A(4d, (-6d)), J.A(14d, (-18d)), J.A(20d, (-27d))), J.A(J.A(5d, 30d), J.A(13d, 26d))))).Add(J.O(L42, "perch", ((J.Xn(MAIN_29, ref S[18]) - (26d * SC_28)) - 38d), 9d, ((J.Zn(MAIN_29, ref S[19]) - (8d * SC_28)) - 2d), 8d, 9d, 3d, 0.1d, 1d, J.F2((_5, x_398, z_399) => (Val)((((fbm_25((J.N(x_398) * 0.2d), (J.N(z_399) * 0.2d)) - 0.5d) * 0.6d) + (0.8d * g_26(J.N(x_398), J.N(z_399), 3d))))), J.A())).Add(J.O(L42, "step1", ((J.Xn(MAIN_29, ref S[20]) + (30d * SC_28)) + 3d), 8.4d, ((J.Zn(MAIN_29, ref S[21]) + (24d * SC_28)) - 2d), 2.7d, 3.5d, 4d, 0.12d, 0d, J.F0((_6) => (Val)(0d)), J.A())).Add(J.O(L42, "step2", ((J.Xn(MAIN_29, ref S[22]) + (30d * SC_28)) + 7d), 11.1d, ((J.Zn(MAIN_29, ref S[23]) + (24d * SC_28)) - 9d), 2.7d, 3.5d, 5d, 0.12d, 0d, J.F0((_7) => (Val)(0d)), J.A())).Add(J.O(L42, "crown", ((J.Xn(MAIN_29, ref S[24]) + (30d * SC_28)) + 1d), 13.6d, ((J.Zn(MAIN_29, ref S[25]) + (24d * SC_28)) - 16d), 6d, 7d, 6d, 0.1d, 1d, J.F2((_8, x_400, z_401) => (Val)((0.7d * g_26(J.N(x_400), J.N(z_401), 2.5d)))), J.A())).Add(J.O(L43, "mist", SC_28, J.X(MIST_77, ref S[26]), J.Y(MIST_77, ref S[27]), J.Z(MIST_77, ref S[28]), 44d, 30d, 7d, 0.09d, 1d, J.F2((_9, x_402, z_403) => { double d_404 = Lib.Hypot(J.N(x_402), J.N(z_403));
return (Val)(((((((fbm_25(((J.N(x_402) * 0.05d) + 30d), ((J.N(z_403) * 0.05d) + 8d)) - 0.5d) * 2d) - (7.5d * sstep_27(19d, 12d, d_404))) + (8.3d * sstep_27(6.5d, 3.2d, d_404))) + (5d * g_26((J.N(x_402) - 24d), J.N(J.Add(z_403, (Val)(22d))), 8d))) + (3.5d * g_26(J.N(J.Add(x_402, (Val)(20d))), (J.N(z_403) - 26d), 9d))));
}), J.A(J.A(J.A((-44d), 0d), J.A((-32d), 2d), J.A((-24d), 5d)), J.A(J.A((-24d), 5d), J.A((-20d), 17d), J.A((-6d), 26d), J.A(4d, 28d)), J.A(J.A((-24d), 5d), J.A((-22d), (-10d)), J.A((-12d), (-24d)), J.A(0d, (-30d)), J.A(14d, (-27d)))))).Add(J.O(L43, "hush", SC_28, J.X(HUSH_78, ref S[29]), J.Y(HUSH_78, ref S[30]), J.Z(HUSH_78, ref S[31]), 34d, 26d, 9d, 0.08d, 1d, J.F2((_10, x_405, z_406) => (Val)((((fbm_25(((J.N(x_405) * 0.06d) + 50d), ((J.N(z_406) * 0.06d) + 9d)) - 0.5d) * 1.6d) + (1.4d * sstep_27(10d, 5d, Lib.Hypot(J.N(x_405), J.N(z_406))))))), J.A(J.A(J.A((-34d), 0d), J.A((-24d), 0d), J.A((-15d), (-2d)))))).AddAll(J.M(HUSH_TIERS_82, N.map, ref S[32], J.F2((_11, t_407, k_408) => J.O(L42, J.Get(t_407, N.id, ref S[33]), (J.Xn(HUSH_78, ref S[34]) + J.Gn(t_407, N.lx, ref S[35])), (J.Yn(HUSH_78, ref S[36]) + J.Yn(t_407, ref S[37])), J.Add(J.Z(HUSH_78, ref S[38]), J.Get(t_407, N.lz, ref S[39])), J.Get(t_407, N.R, ref S[40]), 6d, J.Add((Val)(30d), k_408), 0.09d, 1d, J.F2((_12, x_409, z_410) => (Val)((0.4d * g_26(J.N(x_409), J.N(z_410), 3d)))), J.A())))).Add(J.O(L43, "arena", SC_28, J.X(HUSH_78, ref S[41]), (J.Yn(HUSH_78, ref S[42]) + ARENA_Y_84), J.Z(HUSH_78, ref S[43]), 15d, 9d, 15d, 0.04d, 1d, J.F2((_13, x_411, z_412) => (Val)(((fbm_25((J.N(x_411) * 0.2d), (J.N(z_412) * 0.2d)) - 0.5d) * 0.3d))), J.A())).Add(J.O(L43, "gale", SC_28, J.X(GALE_79, ref S[44]), J.Y(GALE_79, ref S[45]), J.Z(GALE_79, ref S[46]), 40d, 30d, 16d, 0.09d, 1d, J.F2((_14, x_413, z_414) => (Val)(((((fbm_25(((J.N(x_413) * 0.05d) + 70d), ((J.N(z_414) * 0.05d) + 4d)) - 0.5d) * 2.6d) + (4.5d * g_26(J.N(J.Add(x_413, (Val)(24d))), (J.N(z_414) - 14d), 11d))) + (2d * sstep_27(11d, 7d, Lib.Hypot(J.N(x_413), J.N(z_414))))))), J.A(J.A(J.A(40d, 0d), J.A(26d, 0d), J.A(10d, 0d)), J.A(J.A(10d, 0d), J.A((-4d), (-6d)), J.A((-7d), (-9d))), J.A(J.A(10d, 0d), J.A(14d, 9d), J.A(15d, 15d)), J.A(J.A(14d, 9d), J.A(24d, 8d))))).AddAll(J.M(CRESTS_81, N.map, ref S[47], J.F2((_15, c_415, k_416) => J.O(L42, J.Get(c_415, N.id, ref S[48]), (J.Xn(GALE_79, ref S[49]) + J.Gn(c_415, N.lx, ref S[50])), (J.Yn(GALE_79, ref S[51]) + J.Yn(c_415, ref S[52])), J.Add(J.Z(GALE_79, ref S[53]), J.Get(c_415, N.lz, ref S[54])), J.Get(c_415, N.R, ref S[55]), 6d, J.Add((Val)(40d), k_416), 0.09d, 1d, J.F2((_16, x_417, z_418) => (Val)((0.4d * g_26(J.N(x_417), J.N(z_418), 3d)))), J.A())))).Add(J.O(L43, "dusk", SC_28, J.X(DUSK_80, ref S[56]), J.Y(DUSK_80, ref S[57]), J.Z(DUSK_80, ref S[58]), 42d, 28d, 17d, 0.09d, 1d, J.F2((_17, x_419, z_420) => (Val)((((fbm_25(((J.N(x_419) * 0.06d) + 90d), ((J.N(z_420) * 0.06d) + 2d)) - 0.5d) * 1.8d) + (2.6d * g_26(J.N(x_419), (J.N(z_420) - 33d), 8d))))), J.A(J.A(J.A(0d, (-42d)), J.A(0d, (-31d)), J.A(0d, (-19d)), J.A(0d, (-6d))), J.A(J.A(0d, (-19d)), J.A((-10d), (-12d)), J.A((-18d), (-9d)), J.A((-26d), (-6d))), J.A(J.A(0d, (-19d)), J.A(9d, (-10d)), J.A(17d, (-4d)), J.A(26d, 2d)), J.A(J.A(0d, (-6d)), J.A((-4d), 14d), J.A(2d, 24d), J.A(0d, 33d))))).Add(J.O(L44, "cinder", SC_28, J.X(CINDER_30, ref S[59]), J.Y(CINDER_30, ref S[60]), J.Z(CINDER_30, ref S[61]), 44d, 34d, 61d, 0.1d, 0d, "cinder", J.F2((_18, x_421, z_422) => (Val)(((((((fbm_25(((J.N(x_421) * 0.06d) + 11d), ((J.N(z_422) * 0.06d) + 5d)) - 0.5d) * 2.4d) + (3d * sstep_27(13d, 6d, Lib.Hypot(J.N(x_421), J.N(z_422))))) + (9d * g_26(J.N(J.Add(x_421, (Val)(30d))), J.N(J.Add(z_422, (Val)(22d))), 7d))) + (6d * g_26((J.N(x_421) - 33d), J.N(J.Add(z_422, (Val)(18d))), 6d))) + (2.5d * g_26((J.N(x_421) - 18d), (J.N(z_422) - 26d), 8d))))), J.A(J.A(J.A(0d, 44d), J.A(0d, 30d), J.A(2d, 18d), J.A(0d, 8d)), J.A(J.A(0d, 8d), J.A((-14d), (-6d)), J.A((-26d), (-14d))), J.A(J.A(0d, 8d), J.A(14d, (-6d)), J.A(26d, (-14d))), J.A(J.A(0d, 8d), J.A(0d, (-20d)), J.A(0d, (-32d)))))).Add(J.O(L44, "rime", SC_28, J.X(RIME_35, ref S[62]), J.Y(RIME_35, ref S[63]), J.Z(RIME_35, ref S[64]), 46d, 34d, 71d, 0.08d, 0d, "rime", J.F2((_19, x_423, z_424) => { double dl_425 = Lib.Hypot((J.N(x_423) - J.Xn(RLAKE_74, ref S[65])), (J.N(z_424) - J.Zn(RLAKE_74, ref S[66])));
return (Val)(((((((((fbm_25(((J.N(x_423) * 0.06d) + 51d), ((J.N(z_424) * 0.06d) + 3d)) - 0.5d) * 1.8d) + (2d * sstep_27(11d, 5d, Lib.Hypot(J.N(x_423), J.N(z_424))))) - (4.2d * sstep_27((J.Gn(RLAKE_74, N.r, ref S[67]) + 2d), (J.Gn(RLAKE_74, N.r, ref S[68]) - 1d), dl_425))) + (4.2d * sstep_27(J.N(J.Add(J.Get(RLAKE_74, N.isle, ref S[69]), (Val)(1.5d))), (J.N(J.Get(RLAKE_74, N.isle, ref S[70])) - 0.5d), dl_425))) + (4d * g_26(J.N(J.Add(x_423, (Val)(22d))), J.N(J.Add(z_424, (Val)(30d))), 7d))) + (3.5d * g_26((J.N(x_423) - 24d), (J.N(z_424) - 30d), 8d))) + (2.5d * g_26(J.N(J.Add(x_423, (Val)(34d))), (J.N(z_424) - 24d), 6d))));
}), J.A(J.A(J.A(0d, 46d), J.A(0d, 30d), J.A(0d, 8d)), J.A(J.A(0d, (-6d)), J.A(0d, (-24d)), J.A(0d, (-40d))), J.A(J.A((-6d), 2d), J.A((-18d), (-2d))), J.A(J.A(6d, 2d), J.A(12d, 2d)), J.A(J.A(0d, 22d), J.A((-12d), 20d))))).Add(J.O(L45, "clock", SC_28, J.X(CLOCK_36, ref S[71]), J.Y(CLOCK_36, ref S[72]), J.Z(CLOCK_36, ref S[73]), 40d, 34d, 81d, 0.08d, 1d, 0.62d, "clock", J.F2((_20, x_426, z_427) => (Val)((((((fbm_25(((J.N(x_426) * 0.07d) + 61d), ((J.N(z_427) * 0.07d) + 9d)) - 0.5d) * 1.6d) + (1.6d * sstep_27(10d, 5d, Lib.Hypot(J.N(x_426), J.N(z_427))))) + (3d * g_26(J.N(J.Add(x_426, (Val)(20d))), (J.N(z_427) - 26d), 6d))) + (2.5d * g_26((J.N(x_426) - 26d), (J.N(z_427) - 22d), 5d))))), J.A(J.A(J.A(0d, 40d), J.A(0d, 24d), J.A(0d, 7d)), J.A(J.A((-6d), 0d), J.A((-18d), (-2d))), J.A(J.A(6d, 0d), J.A(18d, (-2d))), J.A(J.A(0d, (-7d)), J.A(0d, (-26d)))))).Add(J.O(L44, "tide", SC_28, J.X(TIDE_68, ref S[74]), J.Y(TIDE_68, ref S[75]), J.Z(TIDE_68, ref S[76]), 44d, 30d, 91d, 0.04d, 0d, "tide", J.F2((_21, x_428, z_429) => { double r_430 = Lib.Hypot(J.N(x_428), J.N(z_429));
double bar_431 = 0d;
{ Arr t1 = J.It(TBARS_70); for (int it1 = 0; it1 < t1.n; it1++) { Val b_434 = t1.a[it1];
{ { double k_435 = 1d;
for (; (k_435 < J.Len(b_434)); k_435++) { { _ = (bar_431 = Lib.Max(bar_431, (1d - sstep_27(1.2d, 2.6d, tseg_37(J.N(x_428), J.N(z_429), J.At(b_434, (k_435 - 1d)), J.At(b_434, k_435))))));
} } }
} } }
double cw_432 = (1d - sstep_27(1.4d, 2.6d, tseg_37(J.N(x_428), J.N(z_429), J.A(0d, 40d), J.A(0d, 11d))));
double rock_433 = 0d;
{ Arr t2 = J.It(TSHRINES_69); for (int it2 = 0; it2 < t2.n; it2++) { Val t_436 = t2.a[it2];
{ _ = (rock_433 = Lib.Max(rock_433, sstep_27(5.5d, 3.4d, Lib.Hypot((J.N(x_428) - J.Xn(t_436, ref S[77])), (J.N(z_429) - J.Zn(t_436, ref S[78]))))));
} } }
return (Val)(Lib.Max(Lib.Max(Lib.Max(J.N(J.Add(J.Add(J.Add(J.Get(TSEA_71, N.bed, ref S[79]), (Val)(((fbm_25(((J.N(x_428) * 0.08d) + 7d), ((J.N(z_429) * 0.08d) + 3d)) - 0.5d) * 0.6d))), (Val)((6.2d * sstep_27(13d, 7d, r_430)))), (Val)((6.6d * sstep_27(32d, 36d, r_430))))), J.N(J.Add(J.Add(J.Get(TSEA_71, N.bed, ref S[80]), (Val)((2.4d * bar_431))), (Val)(((fbm_25((J.N(x_428) * 0.3d), (J.N(z_429) * 0.3d)) - 0.5d) * 0.2d))))), J.N(J.Add(J.Get(TSEA_71, N.bed, ref S[81]), (Val)((5.2d * cw_432))))), J.N(J.Add(J.Get(TSEA_71, N.bed, ref S[82]), (Val)((7.4d * rock_433))))));
}), J.A())).Add(J.O(L46, "shell", J.X(SHELL_65, ref S[83]), J.Y(SHELL_65, ref S[84]), J.Z(SHELL_65, ref S[85]), 46d, 40d, 137d, 0.05d, 0d, "shell", J.F2((_22, x_437, z_438) => (Val)((((fbm_25(((J.N(x_437) * 0.07d) + 3d), ((J.N(z_438) * 0.07d) + 8d)) - 0.5d) * 0.9d) + (1.4d * sstep_27(38d, 45d, Lib.Hypot(J.N(x_437), J.N(z_438))))))), J.A())).Add(J.O(L44, "sun", SC_28, J.X(SUN_66, ref S[86]), J.Y(SUN_66, ref S[87]), J.Z(SUN_66, ref S[88]), 46d, 34d, 131d, 0.03d, 0d, "sun", J.F2((_23, x_439, z_440) => { double r_441 = Lib.Hypot(J.N(x_439), J.N(z_440));
double court_442 = 0d;
{ Arr t3 = J.It(SCOURTS_67); for (int it3 = 0; it3 < t3.n; it3++) { Val c_444 = t3.a[it3];
{ _ = (court_442 = Lib.Max(court_442, (1d - sstep_27(10d, 12.5d, Lib.Hypot((J.N(x_439) - J.Xn(c_444, ref S[89])), (J.N(z_440) - J.Zn(c_444, ref S[90])))))));
} } }
double base_443 = ((((fbm_25(((J.N(x_439) * 0.06d) + 13d), ((J.N(z_440) * 0.06d) + 5d)) - 0.5d) * 2.4d) + (1.2d * sstep_27(30d, 42d, r_441))) + (2.2d * g_26(J.N(x_439), J.N(J.Add(z_440, (Val)(40d))), 5d)));
return (Val)(((base_443 * (1d - court_442)) + (2.6d * sstep_27(15d, 11d, r_441))));
}), J.A(J.A(J.A(0d, 44d), J.A(0d, 12d)), J.A(J.A(0d, (-12d)), J.A(0d, (-17d))), J.A(J.A(10d, 6d), J.A(16d, 9d)), J.A(J.A((-10d), 6d), J.A((-16d), 9d))))).Add(J.O(L42, "spire", J.X(SPIRE_42, ref S[91]), J.Y(SPIRE_42, ref S[92]), J.Z(SPIRE_42, ref S[93]), 11d, 18d, 171d, 0.08d, 1d, J.F2((_24, x_445, z_446) => (Val)((0.5d * g_26(J.N(x_445), J.N(z_446), 5d)))), J.A())).Add(J.O(L45, "storm", SC_28, J.X(STORM_45, ref S[94]), J.Y(STORM_45, ref S[95]), J.Z(STORM_45, ref S[96]), 44d, 34d, 181d, 0.1d, 1d, 0.62d, "storm", J.F2((_25, x_447, z_448) => (Val)(((((fbm_25(((J.N(x_447) * 0.07d) + 3d), ((J.N(z_448) * 0.07d) + 17d)) - 0.5d) * 3d) + (0.9d * sstep_27(30d, 42d, Lib.Hypot(J.N(x_447), J.N(z_448))))) + (1.4d * g_26(J.N(x_447), J.N(z_448), 6d))))), J.A())).Add(J.O(L44, "prism", SC_28, J.X(PRISM_63, ref S[97]), J.Y(PRISM_63, ref S[98]), J.Z(PRISM_63, ref S[99]), 44d, 32d, 191d, 0.08d, 0d, "prism", J.F2((_26, x_449, z_450) => (Val)(((((fbm_25(((J.N(x_449) * 0.06d) + 9d), ((J.N(z_450) * 0.06d) + 4d)) - 0.5d) * 2.4d) + (0.9d * sstep_27(30d, 42d, Lib.Hypot(J.N(x_449), J.N(z_450))))) + (1.2d * g_26(J.N(x_449), J.N(z_450), 6d))))), J.A())).Add(J.O(L45, "echo", SC_28, J.X(ECHO_62, ref S[100]), J.Y(ECHO_62, ref S[101]), J.Z(ECHO_62, ref S[102]), 44d, 30d, 211d, 0.09d, 1d, 0.62d, "echo", J.F2((_27, x_451, z_452) => (Val)(((((fbm_25(((J.N(x_451) * 0.05d) + 3d), ((J.N(z_452) * 0.05d) + 7d)) - 0.5d) * 2.2d) + (1.1d * sstep_27(30d, 42d, Lib.Hypot(J.N(x_451), J.N(z_452))))) + (1.2d * g_26(J.N(x_451), J.N(z_452), 6d))))), J.A())).Add(J.O(L45, "cap", SC_28, J.X(CAP_61, ref S[103]), J.Y(CAP_61, ref S[104]), J.Z(CAP_61, ref S[105]), 44d, 30d, 233d, 0.09d, 1d, 0.62d, "cap", J.F2((_28, x_453, z_454) => (Val)(((((fbm_25(((J.N(x_453) * 0.055d) + 5d), ((J.N(z_454) * 0.055d) + 1d)) - 0.5d) * 2d) + (0.9d * sstep_27(30d, 42d, Lib.Hypot(J.N(x_453), J.N(z_454))))) + (1.2d * g_26(J.N(x_453), J.N(z_454), 6d))))), J.A())).Add(J.O(L46, "capW", (J.Xn(CAP_61, ref S[106]) - 90d), J.Y(CAP_61, ref S[107]), J.Z(CAP_61, ref S[108]), 8d, 14d, 237d, 0.1d, 0d, "cap", J.F2((_29, x_455, z_456) => (Val)((0.4d * g_26(J.N(x_455), J.N(z_456), 4d)))), J.A())).Add(J.O(L44, "bub", SC_28, J.X(BUB_60, ref S[109]), J.Y(BUB_60, ref S[110]), J.Z(BUB_60, ref S[111]), 44d, 30d, 251d, 0.1d, 0d, "bub", J.F2((_30, x_457, z_458) => (Val)(((((fbm_25(((J.N(x_457) * 0.05d) + 9d), ((J.N(z_458) * 0.05d) + 3d)) - 0.5d) * 1.6d) + (0.7d * sstep_27(32d, 42d, Lib.Hypot(J.N(x_457), J.N(z_458))))) + (1d * g_26(J.N(x_457), J.N(z_458), 6d))))), J.A())).Add(J.O(L44, "tee", SC_28, J.X(TEE_59, ref S[112]), J.Y(TEE_59, ref S[113]), J.Z(TEE_59, ref S[114]), 44d, 30d, 271d, 0.08d, 1d, "tee", J.F2((_31, x_459, z_460) => (Val)(((((fbm_25(((J.N(x_459) * 0.04d) + 2d), ((J.N(z_460) * 0.04d) + 7d)) - 0.5d) * 2.2d) + (0.5d * sstep_27(30d, 42d, Lib.Hypot(J.N(x_459), J.N(z_460))))) + (1d * g_26(J.N(x_459), J.N(z_460), 6d))))), J.A())).Add(J.O(L44, "roll", SC_28, J.X(ROLL_46, ref S[115]), J.Y(ROLL_46, ref S[116]), J.Z(ROLL_46, ref S[117]), 44d, 30d, 283d, 0.06d, 1d, "roll", J.F2((_32, x_461, z_462) => { double d_463 = Lib.Hypot(J.N(x_461), J.N(z_462));
return (Val)(((9d * (1d - sstep_27(3d, 27d, d_463))) + (((fbm_25(((J.N(x_461) * 0.05d) + 3d), ((J.N(z_462) * 0.05d) + 9d)) - 0.5d) * 0.25d) * sstep_27(24d, 30d, d_463))));
}), J.A())).Add(J.O(L44, "ring", SC_28, J.X(RING_47, ref S[118]), J.Y(RING_47, ref S[119]), J.Z(RING_47, ref S[120]), 44d, 30d, 293d, 0.07d, 1d, "ring", J.F2((_33, x_464, z_465) => { double d_466 = Lib.Hypot(J.N(x_464), J.N(z_465));
return (Val)(((3.5d * (1d - sstep_27(8d, 36d, d_466))) + ((((fbm_25(((J.N(x_464) * 0.06d) + 7d), ((J.N(z_465) * 0.06d) + 2d)) - 0.5d) * 2.2d) * sstep_27(6d, 14d, d_466)) * (1d - sstep_27(30d, 40d, d_466)))));
}), J.A())).Add(J.O(L46, "ringW", (J.Xn(RING_47, ref S[121]) - 108d), J.Y(RING_47, ref S[122]), J.Z(RING_47, ref S[123]), 10d, 14d, 297d, 0.07d, 1d, "ring", J.F0((_34) => (Val)(0d)), J.A())).Add(J.O(L46, "rollW", (J.Xn(ROLL_46, ref S[124]) - 90d), J.Y(ROLL_46, ref S[125]), J.Z(ROLL_46, ref S[126]), 10d, 14d, 287d, 0.06d, 1d, "roll", J.F0((_35) => (Val)(0d)), J.A())).Add(J.O(L47, "tind", SC_28, J.X(TIND_49, ref S[127]), J.Y(TIND_49, ref S[128]), J.Z(TIND_49, ref S[129]), 44d, 30d, 317d, 0.07d, 1d, true, "tind", tindH_116_v, J.A())).Add(J.O(L48, "tindN", J.X(TIND_49, ref S[130]), (J.Yn(TIND_49, ref S[131]) + 2d), (J.Zn(TIND_49, ref S[132]) - 253d), 8d, 14d, 319d, 0.06d, 1d, true, "tind", J.F0((_36) => (Val)(0d)), J.A())).Add(J.O(L48, "tindW", (J.Xn(TIND_49, ref S[133]) - 108d), (J.Yn(TIND_49, ref S[134]) + 2d), (J.Zn(TIND_49, ref S[135]) + 16d), 9d, 14d, 323d, 0.06d, 1d, true, "tind", J.F0((_37) => (Val)(0d)), J.A())).Add(J.O(L44, "trun", SC_28, J.X(TRUN_51, ref S[136]), J.Y(TRUN_51, ref S[137]), J.Z(TRUN_51, ref S[138]), 44d, 30d, 361d, 0.06d, 1d, "trun", trunH_114_v, J.A(J.A(J.A((-4d), 15.6d), J.A(0d, 13.2d), J.A(3d, 11.5d), J.A(12d, 6d)), J.A(J.A(0d, (-31d)), J.A(0d, (-44d))), J.A(J.A((-6d), (-12d)), J.A((-10d), (-11d)), J.A((-17d), (-8.4d)), J.A((-21d), (-4d)), J.A((-25d), 3d), J.A((-27d), 8.5d)), J.A(J.A((-17d), (-8.4d)), J.A((-22d), (-7.6d)), J.A((-28.5d), (-7d)), J.A((-33d), (-7.2d)), J.A((-44d), (-7d))), J.A(J.A((-28.5d), (-7d)), J.A((-31.5d), (-10.5d)), J.A((-34.5d), (-17d))), J.A(J.A(28d, 13.2d), J.A(28.2d, 15.6d), J.A(28.4d, 18.2d)), Lib.Array_from(J.O(L49, 13d), J.F2((_38, __467, k_468) => J.A((J.Xn(J.Get(TR_95, N.guard, ref S[139]), ref S[140]) + (Lib.Cos(((J.N(k_468) / 12d) * 6.2832d)) * J.Gn(TR_95, N.loopR, ref S[141]))), (J.Zn(J.Get(TR_95, N.guard, ref S[142]), ref S[143]) + (Lib.Sin(((J.N(k_468) / 12d) * 6.2832d)) * J.Gn(TR_95, N.loopR, ref S[144]))))))))).Add(J.O(L46, "trunN", J.X(TRUN_51, ref S[145]), (J.Yn(TRUN_51, ref S[146]) - 6d), (J.Zn(TRUN_51, ref S[147]) - 152d), 12d, 14d, 363d, 0.06d, 1d, "trun", J.F2((_39, x_469, z_470) => (Val)((0.2d * g_26(J.N(x_469), J.N(z_470), 5d)))), J.A())).Add(J.O(L44, "lode", SC_28, J.X(LODE_52, ref S[148]), J.Y(LODE_52, ref S[149]), J.Z(LODE_52, ref S[150]), 44d, 30d, 371d, 0.06d, 1d, "lode", lodeH_97_v, J.A())).Add(J.O(L46, "lodeN", J.X(LODE_52, ref S[151]), J.Y(LODE_52, ref S[152]), (J.Zn(LODE_52, ref S[153]) - 120d), 12d, 14d, 373d, 0.06d, 1d, "lode", J.F2((_40, x_471, z_472) => (Val)((0.3d * g_26(J.N(x_471), J.N(z_472), 5d)))), J.A())).Add(J.O(L44, "slip", SC_28, J.X(SLIP_57, ref S[154]), J.Y(SLIP_57, ref S[155]), J.Z(SLIP_57, ref S[156]), 44d, 30d, 383d, 0.05d, 1d, "slip", slipH_99_v, J.A())).Add(J.O(L46, "slipN", J.X(SLIP_57, ref S[157]), J.Add(J.Y(SLIP_57, ref S[158]), J.Get(SD_98, N.@base, ref S[159])), (J.Zn(SLIP_57, ref S[160]) - 94d), 10d, 14d, 389d, 0.05d, 1d, "slip", J.F2((_41, x_473, z_474) => (Val)((0.25d * g_26(J.N(x_473), J.N(z_474), 5d)))), J.A())).Add(J.O(L46, "slipS", (J.Xn(SLIP_57, ref S[161]) - 94d), J.Add(J.Add(J.Y(SLIP_57, ref S[162]), J.Get(SD_98, N.@base, ref S[163])), (Val)(9d)), J.Z(SLIP_57, ref S[164]), 6d, 24d, 397d, 0.04d, 1d, "slip", J.F0((_42) => (Val)(0d)), J.A())).Add(J.O(L46, "skiln", (J.Xn(SLIP_57, ref S[165]) + 112d), J.Y(SLIP_57, ref S[166]), (J.Zn(SLIP_57, ref S[167]) + 20d), 24d, 18d, 409d, 0.06d, 1d, "slip", J.F2((_43, x_475, z_476) => (Val)((0.3d * g_26(J.N(x_475), J.N(z_476), 7d)))), J.A())).Add(J.O(L46, "shoak", (J.Xn(SWAY_53, ref S[168]) + 112d), J.Y(SWAY_53, ref S[169]), (J.Zn(SWAY_53, ref S[170]) + 20d), 24d, 18d, 439d, 0.06d, 1d, "sway", J.F2((_44, x_477, z_478) => (Val)((0.3d * g_26(J.N(x_477), J.N(z_478), 7d)))), J.A())).Add(J.O(L44, "gliss", SC_28, J.X(GLISS_54, ref S[171]), J.Y(GLISS_54, ref S[172]), J.Z(GLISS_54, ref S[173]), 50d, 30d, 471d, 0.05d, 0d, "gliss", glissH_109_v, J.A(J.A(J.A(0d, 40d), J.A(0d, 26d))))).Add(J.O(L46, "glight", (J.Xn(GLISS_54, ref S[174]) + J.Xn(J.Get(GL_104, N.light, ref S[175]), ref S[176])), J.Add(J.Y(GLISS_54, ref S[177]), J.Get(GL_104, N.@base, ref S[178])), (J.Zn(GLISS_54, ref S[179]) + J.Zn(J.Get(GL_104, N.light, ref S[180]), ref S[181])), J.Get(J.Get(GL_104, N.light, ref S[182]), N.R, ref S[183]), 18d, 477d, 0.06d, 0d, "gliss", J.F0((_45) => (Val)(0d)), J.A())).Add(J.O(L46, "glissW", (J.Xn(GLISS_54, ref S[184]) - 200d), J.Add(J.Y(GLISS_54, ref S[185]), J.Get(GL_104, N.deck, ref S[186])), (J.Zn(GLISS_54, ref S[187]) - 38.5d), 10d, 16d, 473d, 0.05d, 0d, "gliss", J.F0((_46) => (Val)(0d)), J.A())).Add(J.O(L50, "mum", SC_28, J.X(MUM_55, ref S[188]), J.Y(MUM_55, ref S[189]), J.Z(MUM_55, ref S[190]), 44d, 30d, 461d, 0.05d, 1d, "mum", mumH_103_v, mumBare_102_v, J.A(J.A(J.A(0d, 38d), J.A(4d, 24d), J.A(6d, 16d)), J.A(J.A(6d, 16d), J.A(14d, 6d), J.A(21d, (-4d)), J.A(23.5d, (-6d))), J.A(J.A(6d, 16d), J.A((-2d), 0d), J.A((-3d), (-22d))), J.A(J.A(6d, 16d), J.A((-12d), 8d), J.A((-18d), 4d)), J.A(J.A(4d, 24d), J.A((-8d), 27d), J.A((-12d), 27d)), J.A(J.A(6d, 16d), J.A(14d, 24d), J.A(19d, 27d)), J.A(J.A((-12d), 8d), J.A((-18d), (-4d)), J.A((-22d), (-12d)))))).Add(J.O(L46, "mumW", (J.Xn(MUM_55, ref S[191]) - 132d), J.Add(J.Y(MUM_55, ref S[192]), J.Get(MF_100, N.@base, ref S[193])), (J.Zn(MUM_55, ref S[194]) + 4d), 10d, 16d, 463d, 0.05d, 1d, "mum", J.F2((_47, x_479, z_480) => (Val)((0.25d * g_26(J.N(x_479), J.N(z_480), 5d)))), J.A())).Add(J.O(L51, "mplay", (J.Xn(MUM_55, ref S[195]) + 124d), J.Add(J.Y(MUM_55, ref S[196]), J.Get(MF_100, N.@base, ref S[197])), (J.Zn(MUM_55, ref S[198]) + 12d), 24d, 18d, 467d, 0.06d, 1d, "mum", J.F2((_48, x_481, z_482) => (Val)((0.3d * g_26(J.N(x_481), J.N(z_482), 7d)))), J.F2((_49, x_483, z_484) => (Val)((Lib.Hypot(J.N(x_483), J.N(z_484)) < 21d))), J.A())).Add(J.O(L46, "sspin", (J.Xn(SPAN_56, ref S[199]) + 120d), J.Add(J.Y(SPAN_56, ref S[200]), J.Get(SP_110, N.@base, ref S[201])), (J.Zn(SPAN_56, ref S[202]) + 20d), 24d, 18d, 457d, 0.06d, 1d, "span", J.F2((_50, x_485, z_486) => (Val)((0.3d * g_26(J.N(x_485), J.N(z_486), 7d)))), J.A())).Add(J.O(L44, "span", SC_28, J.X(SPAN_56, ref S[203]), J.Y(SPAN_56, ref S[204]), J.Z(SPAN_56, ref S[205]), 44d, 30d, 449d, 0.05d, 1d, "span", spanH_111_v, J.A())).Add(J.O(L46, "spanN", J.X(SPAN_56, ref S[206]), (J.N(J.Add(J.Y(SPAN_56, ref S[207]), J.Get(SP_110, N.@base, ref S[208]))) - 13d), (J.Zn(SPAN_56, ref S[209]) - 150d), 8d, 30d, 451d, 0.04d, 1d, "span", J.F0((_51) => (Val)(0d)), J.A())).Add(J.O(L46, "spanP", (J.Xn(SPAN_56, ref S[210]) - 4d), (J.N(J.Add(J.Y(SPAN_56, ref S[211]), J.Get(SP_110, N.@base, ref S[212]))) - 12d), (J.Zn(SPAN_56, ref S[213]) - 184d), 5d, 36d, 453d, 0.03d, 0d, "span", J.F0((_52) => (Val)(0d)), J.A())).Add(J.O(L46, "spanW", (J.Xn(SPAN_56, ref S[214]) - 132d), J.Add(J.Y(SPAN_56, ref S[215]), J.Get(SP_110, N.@base, ref S[216])), (J.Zn(SPAN_56, ref S[217]) + 4d), 10d, 16d, 457d, 0.05d, 1d, "span", J.F2((_53, x_487, z_488) => (Val)((0.25d * g_26(J.N(x_487), J.N(z_488), 5d)))), J.A())).Add(J.O(L44, "sway", SC_28, J.X(SWAY_53, ref S[218]), J.Y(SWAY_53, ref S[219]), J.Z(SWAY_53, ref S[220]), 44d, 30d, 419d, 0.05d, 1d, "sway", swayH_113_v, J.A())).Add(J.O(L46, "swayN", J.X(SWAY_53, ref S[221]), J.Add(J.Add(J.Y(SWAY_53, ref S[222]), J.Get(SW_112, N.@base, ref S[223])), (Val)(12d)), (J.Zn(SWAY_53, ref S[224]) - 94d), 7d, 34d, 421d, 0.04d, 1d, "sway", J.F0((_54) => (Val)(0d)), J.A())).Add(J.O(L46, "swayW", (J.Xn(SWAY_53, ref S[225]) - 124d), J.Add(J.Y(SWAY_53, ref S[226]), J.Get(SW_112, N.@base, ref S[227])), J.Z(SWAY_53, ref S[228]), 10d, 14d, 431d, 0.05d, 1d, "sway", J.F2((_55, x_489, z_490) => (Val)((0.25d * g_26(J.N(x_489), J.N(z_490), 5d)))), J.A())).Add(J.O(L46, "swayP", (J.Xn(SWAY_53, ref S[229]) - 24d), J.Add(J.Y(SWAY_53, ref S[230]), J.Get(SW_112, N.@base, ref S[231])), (J.Zn(SWAY_53, ref S[232]) + 82d), 6d, 12d, 433d, 0.04d, 1d, "sway", J.F0((_56) => (Val)(0d)), J.A())).Add(J.O(L46, "slipW", (J.Xn(SLIP_57, ref S[233]) - 124d), J.Add(J.Y(SLIP_57, ref S[234]), J.Get(SD_98, N.@base, ref S[235])), J.Z(SLIP_57, ref S[236]), 10d, 14d, 401d, 0.05d, 1d, "slip", J.F2((_57, x_491, z_492) => (Val)((0.25d * g_26(J.N(x_491), J.N(z_492), 5d)))), J.A())).Add(J.O(L46, "lstar", (J.Xn(LODE_52, ref S[237]) + 112d), J.Y(LODE_52, ref S[238]), (J.Zn(LODE_52, ref S[239]) + 20d), 24d, 18d, 379d, 0.06d, 1d, "lode", J.F2((_58, x_493, z_494) => (Val)((0.3d * g_26(J.N(x_493), J.N(z_494), 6d)))), J.A())).Add(J.O(L46, "tround", (J.Xn(TRUN_51, ref S[240]) + 118d), J.Y(TRUN_51, ref S[241]), (J.Zn(TRUN_51, ref S[242]) + 24d), 24d, 18d, 367d, 0.06d, 1d, "trun", J.F2((_59, x_495, z_496) => (Val)((0.3d * g_26(J.N(x_495), J.N(z_496), 6d)))), J.A())).Add(J.O(L46, "trunW", (J.Xn(TRUN_51, ref S[243]) - 142d), (J.Yn(TRUN_51, ref S[244]) - 4d), (J.Zn(TRUN_51, ref S[245]) - 10d), 12d, 14d, 365d, 0.06d, 1d, "trun", J.F2((_60, x_497, z_498) => (Val)((0.2d * g_26(J.N(x_497), J.N(z_498), 5d)))), J.A())).Add(J.O(L44, "wool", SC_28, J.X(WOOL_50, ref S[246]), J.Y(WOOL_50, ref S[247]), J.Z(WOOL_50, ref S[248]), 44d, 30d, 351d, 0.06d, 1d, "wool", woolH_94_v, J.A())).Add(J.O(L46, "woolW", (J.Xn(WOOL_50, ref S[249]) - 150d), (J.Yn(WOOL_50, ref S[250]) + 1.5d), (J.Zn(WOOL_50, ref S[251]) + 8d), 12d, 14d, 353d, 0.06d, 1d, "wool", J.F2((_61, x_499, z_500) => (Val)((0.2d * g_26(J.N(x_499), J.N(z_500), 5d)))), J.A())).Add(J.O(L44, "weir", SC_28, J.X(WEIR_58, ref S[252]), J.Y(WEIR_58, ref S[253]), J.Z(WEIR_58, ref S[254]), 44d, 30d, 337d, 0.06d, 1d, "weir", weirH_115_v, Lib.Object_values(J.Get(WF_92, N.ch, ref S[255])))).Add(J.O(L46, "weirN", (J.Xn(WEIR_58, ref S[256]) + 10d), (J.Yn(WEIR_58, ref S[257]) + 2d), (J.Zn(WEIR_58, ref S[258]) - 104d), 7d, 16d, 339d, 0.05d, 1d, "weir", J.F0((_62) => (Val)(0d)), J.A())).Add(J.O(L46, "weirW", (J.Xn(WEIR_58, ref S[259]) - 128d), (J.Yn(WEIR_58, ref S[260]) + 1d), (J.Zn(WEIR_58, ref S[261]) - 6d), 11d, 14d, 341d, 0.06d, 1d, "weir", J.F2((_63, x_501, z_502) => (Val)((0.3d * g_26(J.N(x_501), J.N(z_502), 5d)))), J.A())).Add(J.O(L46, "wbarn", (J.Xn(WOOL_50, ref S[262]) + 116d), J.Y(WOOL_50, ref S[263]), (J.Zn(WOOL_50, ref S[264]) - 6d), 24d, 18d, 357d, 0.06d, 1d, "wool", J.F2((_64, x_503, z_504) => (Val)((0.3d * g_26(J.N(x_503), J.N(z_504), 6d)))), J.A())).Add(J.O(L46, "wstair", (J.Xn(WEIR_58, ref S[265]) + 116d), J.Y(WEIR_58, ref S[266]), (J.Zn(WEIR_58, ref S[267]) - 6d), 24d, 18d, 343d, 0.06d, 1d, "weir", J.F2((_65, x_505, z_506) => (Val)((0.3d * g_26(J.N(x_505), J.N(z_506), 6d)))), J.A())).Add(J.O(L48, "tgran", (J.Xn(TIND_49, ref S[268]) + 114d), J.Y(TIND_49, ref S[269]), (J.Zn(TIND_49, ref S[270]) - 6d), 26d, 18d, 331d, 0.06d, 1d, true, "tind", J.F2((_66, x_507, z_508) => (Val)((0.3d * g_26(J.N(x_507), J.N(z_508), 6d)))), J.A())).Add(J.O(L50, "year", SC_28, J.X(YEAR_48, ref S[271]), J.Y(YEAR_48, ref S[272]), J.Z(YEAR_48, ref S[273]), 44d, 30d, 307d, 0.07d, 1d, "year", yearH_89_v, yearWet_90_v, J.A())).Add(J.O(L46, "yearW", (J.Xn(YEAR_48, ref S[274]) - 180d), (J.Yn(YEAR_48, ref S[275]) + 5d), J.Z(YEAR_48, ref S[276]), 10d, 14d, 311d, 0.07d, 1d, "year", J.F0((_67) => (Val)(0d)), J.A())).Add(J.O(L46, "yalm", (J.Xn(YEAR_48, ref S[277]) + 122d), J.Y(YEAR_48, ref S[278]), (J.Zn(YEAR_48, ref S[279]) + 14d), 26d, 18d, 313d, 0.06d, 1d, "year", J.F2((_68, x_509, z_510) => (Val)((0.25d * g_26(J.N(x_509), J.N(z_510), 5d)))), J.A())).Add(J.O(L46, "rgyre", (J.Xn(RING_47, ref S[280]) + 112d), J.Y(RING_47, ref S[281]), (J.Zn(RING_47, ref S[282]) + 12d), 22d, 18d, 301d, 0.06d, 1d, "ring", J.F2((_69, x_511, z_512) => (Val)((0.25d * g_26(J.N(x_511), J.N(z_512), 5d)))), J.A())).Add(J.O(L46, "rmill", (J.Xn(ROLL_46, ref S[283]) + 106d), J.Y(ROLL_46, ref S[284]), (J.Zn(ROLL_46, ref S[285]) - 26d), 22d, 18d, 289d, 0.06d, 1d, "roll", J.F2((_70, x_513, z_514) => (Val)((0.25d * g_26(J.N(x_513), J.N(z_514), 5d)))), J.A())).Add(J.O(L46, "tscale", (J.Xn(TEE_59, ref S[286]) + 96d), J.Y(TEE_59, ref S[287]), (J.Zn(TEE_59, ref S[288]) + 8d), 13d, 16d, 281d, 0.08d, 0d, "tee", J.F2((_71, x_515, z_516) => (Val)((0.25d * g_26(J.N(x_515), J.N(z_516), 5d)))), J.A())).Add(J.O(L46, "teeW", (J.Xn(TEE_59, ref S[289]) - 104d), (J.Yn(TEE_59, ref S[290]) + 6d), J.Z(TEE_59, ref S[291]), 10d, 14d, 277d, 0.08d, 1d, "tee", J.F2((_72, x_517, z_518) => (Val)((0.3d * g_26(J.N(x_517), J.N(z_518), 4d)))), J.A())).Add(J.O(L46, "bubW", (J.Xn(BUB_60, ref S[292]) - 98d), (J.Yn(BUB_60, ref S[293]) + 12d), J.Z(BUB_60, ref S[294]), 9d, 14d, 257d, 0.1d, 0d, "bub", J.F2((_73, x_519, z_520) => (Val)((0.4d * g_26(J.N(x_519), J.N(z_520), 4d)))), J.A())).Add(J.O(L46, "bbell", (J.Xn(BUB_60, ref S[295]) + 96d), J.Y(BUB_60, ref S[296]), (J.Zn(BUB_60, ref S[297]) - 8d), 13d, 16d, 263d, 0.08d, 0d, "bub", J.F2((_74, x_521, z_522) => (Val)((0.25d * g_26(J.N(x_521), J.N(z_522), 5d)))), J.A())).Add(J.O(L46, "cspore", (J.Xn(CAP_61, ref S[298]) + 96d), J.Y(CAP_61, ref S[299]), (J.Zn(CAP_61, ref S[300]) + 8d), 13d, 16d, 241d, 0.08d, 0d, "cap", J.F2((_75, x_523, z_524) => (Val)((0.25d * g_26(J.N(x_523), J.N(z_524), 5d)))), J.A())).Add(J.O(L46, "pkal", (J.Xn(PRISM_63, ref S[301]) + 100d), J.Y(PRISM_63, ref S[302]), (J.Zn(PRISM_63, ref S[303]) + 10d), 13d, 16d, 97d, 0.08d, 0d, "prism", J.F2((_76, x_525, z_526) => (Val)((0.25d * g_26(J.N(x_525), J.N(z_526), 5d)))), J.A())).Add(J.O(L46, "prismW", (J.Xn(PRISM_63, ref S[304]) - 126d), (J.Yn(PRISM_63, ref S[305]) + 3d), (J.Zn(PRISM_63, ref S[306]) + 2d), 8d, 14d, 193d, 0.1d, 0d, "prism", J.F2((_77, x_527, z_528) => (Val)((0.5d * g_26(J.N(x_527), J.N(z_528), 4d)))), J.A())).Add(J.O(L46, "stormW", (J.Xn(STORM_45, ref S[307]) - 118d), (J.Yn(STORM_45, ref S[308]) + 8d), (J.Zn(STORM_45, ref S[309]) + 6d), 8d, 14d, 183d, 0.1d, 0d, "storm", J.F2((_78, x_529, z_530) => (Val)((0.6d * g_26(J.N(x_529), J.N(z_530), 4d)))), J.A())).Add(J.O(L44, "dune", SC_28, J.X(DUNE_43, ref S[310]), J.Y(DUNE_43, ref S[311]), J.Z(DUNE_43, ref S[312]), 44d, 28d, 161d, 0.06d, 0d, "dune", J.F2((_79, x_531, z_532) => { double flat_533 = 0d;
{ Arr t4 = J.It(DPITS_44); for (int it4 = 0; it4 < t4.n; it4++) { Val q_535 = t4.a[it4];
{ _ = (flat_533 = Lib.Max(flat_533, (1d - sstep_27(J.Gn(q_535, N.r, ref S[313]), (J.Gn(q_535, N.r, ref S[314]) + 3d), Lib.Hypot((J.N(x_531) - J.Xn(q_535, ref S[315])), (J.N(z_532) - J.Zn(q_535, ref S[316])))))));
} } }
double ridge_534 = ((Lib.Sin(((J.N(x_531) * 0.16d) + (Lib.Sin((J.N(z_532) * 0.09d)) * 1.6d))) * 0.9d) + ((fbm_25(((J.N(x_531) * 0.05d) + 9d), ((J.N(z_532) * 0.05d) + 30d)) - 0.5d) * 2d));
return (Val)(((((ridge_534 + (0.6d * sstep_27(32d, 42d, Lib.Hypot(J.N(x_531), J.N(z_532))))) * (1d - flat_533)) - (0.3d * flat_533)) + (1.2d * g_26(J.N(x_531), J.N(z_532), 5d))));
}), J.A())).Add(J.O(L44, "bloom", SC_28, J.X(BLOOM_38, ref S[317]), J.Y(BLOOM_38, ref S[318]), J.Z(BLOOM_38, ref S[319]), 44d, 30d, 141d, 0.07d, 1d, "bloom", J.F2((_80, x_536, z_537) => { double flat_538 = 0d;
{ Arr t5 = J.It(BMESAS_39); for (int it5 = 0; it5 < t5.n; it5++) { Val m_539 = t5.a[it5];
{ _ = (flat_538 = Lib.Max(flat_538, (1d - sstep_27(7d, 11d, Lib.Hypot((J.N(x_536) - J.Xn(m_539, ref S[320])), (J.N(z_537) - J.Zn(m_539, ref S[321])))))));
} } }
return (Val)((((((fbm_25(((J.N(x_536) * 0.07d) + 3d), ((J.N(z_537) * 0.07d) + 41d)) - 0.5d) * 3.2d) + (1.4d * sstep_27(30d, 40d, Lib.Hypot(J.N(x_536), J.N(z_537))))) * (1d - flat_538)) + (1.6d * g_26(J.N(x_536), J.N(z_537), 5d))));
}), J.A(J.A(J.A(0d, 42d), J.A(0d, 6d)), J.A(J.A(0d, (-6d)), J.A(0d, (-18d))), J.A(J.A((-5d), 2d), J.A((-17d), 4d)), J.A(J.A(5d, 2d), J.A(17d, 4d))))).Add(J.O(L44, "moon", SC_28, J.X(MOON_40, ref S[322]), J.Y(MOON_40, ref S[323]), J.Z(MOON_40, ref S[324]), 26d, 26d, 151d, 0.05d, 0d, "moon", J.F2((_81, x_540, z_541) => (Val)((((((fbm_25(((J.N(x_540) * 0.09d) + 17d), ((J.N(z_541) * 0.09d) + 2d)) - 0.5d) * 1.6d) + (1.2d * g_26(J.N(x_540), J.N(z_541), 4d))) - (0.8d * g_26((J.N(x_540) - 10d), J.N(J.Add(z_541, (Val)(8d))), 3d))) - (0.8d * g_26(J.N(J.Add(x_540, (Val)(12d))), (J.N(z_541) - 6d), 2.6d))))), J.A(J.A(J.A(0d, 24d), J.A(0d, 5d))))).AddAll(J.M(MOON_ISLETS_41, N.map, ref S[325], J.F2((_82, m_542, k_543) => J.O(L46, J.Get(m_542, N.id, ref S[326]), (J.Xn(MOON_40, ref S[327]) + (J.N(J.Get(m_542, N.dx, ref S[328])) * 98d)), ((J.Yn(MOON_40, ref S[329]) + 2d) + (J.N(k_543) * 1.5d)), (J.Zn(MOON_40, ref S[330]) + (J.N(J.Get(m_542, N.dz, ref S[331])) * 98d)), 9d, 14d, J.Add((Val)(152d), k_543), 0.12d, 0d, "moon", J.F2((_83, x_544, z_545) => (Val)((0.6d * g_26(J.N(x_544), J.N(z_545), 4d)))), J.A())))).Add(J.O(L46, "ctower", (J.Xn(CLOCK_36, ref S[332]) + 118d), (J.Yn(CLOCK_36, ref S[333]) + 4d), (J.Zn(CLOCK_36, ref S[334]) + 12d), 11d, 16d, 84d, 0.08d, 0d, "clock", J.F2((_84, x_546, z_547) => (Val)((0.3d * g_26(J.N(x_546), J.N(z_547), 5d)))), J.A())).Add(J.O(L46, "clockisle", J.X(CLOCK_36, ref S[335]), J.Y(CLOCK_36, ref S[336]), (((J.Zn(CLOCK_36, ref S[337]) + (J.Zn(CPIVOT_73, ref S[338]) * SC_28)) - J.N(J.Get(CPIVOT_73, N.arm, ref S[339]))) - 7.6d), 8d, 12d, 82d, 0.1d, 0d, "clock", J.F2((_85, x_548, z_549) => (Val)((0.3d * g_26(J.N(x_548), J.N(z_549), 4d)))), J.A())).Add(J.O(L46, "stower", (J.Xn(STORM_45, ref S[340]) + 8d), J.Y(STORM_45, ref S[341]), (J.Zn(STORM_45, ref S[342]) + 98d), 13d, 16d, 89d, 0.08d, 0d, "storm", J.F2((_86, x_550, z_551) => (Val)((0.25d * g_26(J.N(x_550), J.N(z_551), 5d)))), J.A())).Add(J.O(L46, "dpyr", (J.Xn(DUNE_43, ref S[343]) - 98d), (J.Yn(DUNE_43, ref S[344]) + 2d), (J.Zn(DUNE_43, ref S[345]) + 12d), 14d, 16d, 87d, 0.06d, 0d, "dune", J.F2((_87, x_552, z_553) => (Val)((0.25d * g_26(J.N(x_552), J.N(z_553), 5d)))), J.A())).Add(J.O(L46, "bkeep", (J.Xn(BLOOM_38, ref S[346]) + 10d), (J.Yn(BLOOM_38, ref S[347]) + 2d), (J.Zn(BLOOM_38, ref S[348]) + 96d), 12d, 16d, 81d, 0.08d, 0d, "bloom", J.F2((_88, x_554, z_555) => (Val)((0.3d * g_26(J.N(x_554), J.N(z_555), 5d)))), J.A())).Add(J.O(L46, "tgrotto", (J.Xn(TIDE_68, ref S[349]) + 96d), (J.Yn(TIDE_68, ref S[350]) + 2d), (J.Zn(TIDE_68, ref S[351]) + 30d), 12d, 16d, 77d, 0.08d, 0d, "tide", J.F2((_89, x_556, z_557) => (Val)((0.3d * g_26(J.N(x_556), J.N(z_557), 5d)))), J.A())).Add(J.O(L46, "rvault", (J.Xn(RIME_35, ref S[352]) - 74d), J.Y(RIME_35, ref S[353]), (J.Zn(RIME_35, ref S[354]) - 74d), 12d, 16d, 72d, 0.08d, 0d, "rime", J.F2((_90, x_558, z_559) => (Val)((0.3d * g_26(J.N(x_558), J.N(z_559), 5d)))), J.A())).Add(J.O(L46, "cforge", (J.Xn(CINDER_30, ref S[355]) + 66d), (J.Yn(CINDER_30, ref S[356]) + 2d), (J.Zn(CINDER_30, ref S[357]) + 66d), 12d, 16d, 65d, 0.08d, 0d, "cinder", J.F2((_91, x_560, z_561) => (Val)((0.3d * g_26(J.N(x_560), J.N(z_561), 5d)))), J.A())).Add(J.O(L44, "cspout", SC_28, J.X(CSPOUT_31, ref S[358]), J.Y(CSPOUT_31, ref S[359]), J.Z(CSPOUT_31, ref S[360]), 38d, 30d, 62d, 0.1d, 0d, "cinder", J.F2((_92, x_562, z_563) => (Val)((((((fbm_25(((J.N(x_562) * 0.07d) + 21d), ((J.N(z_563) * 0.07d) + 2d)) - 0.5d) * 2.2d) + (1.6d * sstep_27(9d, 4d, Lib.Hypot(J.N(J.Add(x_562, (Val)(4d))), J.N(z_563))))) + (5d * g_26(J.N(J.Add(x_562, (Val)(30d))), (J.N(z_563) - 18d), 6d))) + (3d * g_26((J.N(x_562) - 4d), J.N(J.Add(z_563, (Val)(32d))), 7d))))), J.A(J.A(J.A(38d, 0d), J.A(26d, 2d), J.A(12d, 0d), J.A((-4d), 0d)), J.A(J.A(12d, 0d), J.A(8d, (-12d))), J.A(J.A((-4d), 0d), J.A((-14d), 8d)), J.A(J.A(12d, 0d), J.A(14d, 12d))))).Add(J.O(L52, "craft", SC_28, J.X(CRAFT_32, ref S[361]), J.Y(CRAFT_32, ref S[362]), J.Z(CRAFT_32, ref S[363]), 42d, 30d, 63d, 0.09d, 0d, "cinder", 22d, J.F2((_93, x_564, z_565) => { double d_566 = Lib.Hypot(J.N(x_564), J.N(z_565));
return (Val)(((((((fbm_25(((J.N(x_564) * 0.06d) + 31d), ((J.N(z_565) * 0.06d) + 7d)) - 0.5d) * 2d) * sstep_27(19d, 25d, d_566)) - (4.5d * sstep_27(24d, 20d, d_566))) + (3d * g_26((J.N(x_564) - 26d), J.N(J.Add(z_565, (Val)(24d))), 7d))) + (2.5d * g_26(J.N(J.Add(x_564, (Val)(4d))), (J.N(z_565) - 33d), 6d))));
}), J.A(J.A(J.A((-42d), 0d), J.A((-32d), 2d), J.A((-26d), 0d)), J.A(J.A((-26d), 0d), J.A((-20d), (-16d)), J.A((-6d), (-27d)), J.A(0d, (-30d))), J.A(J.A((-26d), 0d), J.A((-22d), 14d), J.A((-10d), 26d))))).Add(J.O(L44, "chollow", SC_28, J.X(CHOLLOW_33, ref S[364]), J.Y(CHOLLOW_33, ref S[365]), J.Z(CHOLLOW_33, ref S[366]), 38d, 30d, 64d, 0.1d, 0d, "cinder", J.F2((_94, x_567, z_568) => { double d_569 = Lib.Hypot(J.N(x_567), J.N(z_568));
return (Val)(((((fbm_25(((J.N(x_567) * 0.07d) + 41d), ((J.N(z_568) * 0.07d) + 9d)) - 0.5d) * 2.4d) + ((5d * sstep_27(20d, 32d, d_569)) * (0.6d + (0.4d * Lib.Sin((Lib.Atan2(J.N(z_568), J.N(x_567)) * 3d)))))) + (1.4d * sstep_27(7d, 3d, d_569))));
}), J.A(J.A(J.A(0d, 38d), J.A(2d, 26d), J.A(0d, 12d), J.A(0d, 4d)), J.A(J.A(0d, 12d), J.A((-16d), 6d), J.A((-22d), (-8d))), J.A(J.A(0d, 12d), J.A(16d, 4d), J.A(22d, (-10d))), J.A(J.A(0d, 4d), J.A(0d, (-22d)))))).Add(J.O(L53, "down", J.X(DOWN_122, ref S[367]), J.Y(DOWN_122, ref S[368]), J.Z(DOWN_122, ref S[369]), J.Get(DOWN_122, N.R, ref S[370]), 46d, 63d, 0.02d, 1d, 0.34d, 0.62d, downH_123_v, J.A(J.A(J.A(156d, 0d), J.A(140d, 1d), J.A(124d, 0d), J.A(106d, (-3d))), J.A(J.A(124d, 0d), J.A(128d, (-14d))), J.A(J.A(124d, 0d), J.A(120d, 13d))))).Add(J.O(L53, "holl", J.X(HOLL_124, ref S[371]), J.Y(HOLL_124, ref S[372]), J.Z(HOLL_124, ref S[373]), J.Get(HOLL_124, N.R, ref S[374]), 40d, 71d, 0.05d, 1d, 0.42d, 0.8d, hollH_125_v, J.A(J.A(J.A(0d, (-108d)), J.A(1d, (-94d)), J.A(0d, (-80d)), J.A((-2d), (-64d)), J.A(2d, (-48d))), J.A(J.A((-20d), (-80d)), J.A(0d, (-80d)), J.A(20d, (-79d)))))).Add(J.O(L54, "fair", J.X(FAIR_126, ref S[375]), J.Y(FAIR_126, ref S[376]), J.Z(FAIR_126, ref S[377]), J.Get(FAIR_126, N.R, ref S[378]), 0.5d, 36d, 83d, 0.05d, 1d, 0.5d, 0.9d, fairH_127_v, J.A(J.A(J.A((-46d), 76d), J.A((-30d), 48d), J.A((-10d), 18d), J.A(0d, 0d)), J.A(J.A(0d, 0d), J.A(34d, (-6d)), J.A(52d, (-20d))), J.A(J.A(0d, 0d), J.A((-34d), (-10d)), J.A((-50d), (-24d))), J.A(J.A(0d, 0d), J.A(4d, (-36d)))))).Add(J.O(L53, "reed", J.X(REED_120, ref S[379]), J.Y(REED_120, ref S[380]), J.Z(REED_120, ref S[381]), J.Get(REED_120, N.R, ref S[382]), 40d, 57d, 0.02d, 1d, 0.32d, 0.62d, reedH_121_v, J.A(J.A(J.A((-136d), 0d), J.A((-122d), 1d), J.A((-108d), 0d), J.A((-94d), 0d)), J.A(J.A((-114d), 0d), J.A((-116d), (-14d))), J.A(J.A((-114d), 0d), J.A((-112d), 14d))))).Add(J.O(L55, "wick", J.X(WICK_117, ref S[383]), J.Y(WICK_117, ref S[384]), J.Z(WICK_117, ref S[385]), J.Get(WICK_117, N.R, ref S[386]), 44d, 91d, 0.07d, 1d, 0.45d, wickH_119_v, J.A(J.A(J.A(0d, 84d), J.A(2d, 60d), J.A((-2d), 34d), J.A(0d, 14d), J.A(0d, (-4d))), J.A(J.A(0d, (-4d)), J.A((-18d), (-16d)), J.A((-34d), (-30d)), J.A((-50d), (-42d))), J.A(J.A(0d, (-4d)), J.A(20d, (-14d)), J.A(34d, (-22d)), J.A(40d, (-30d))), J.A(J.A(0d, (-4d)), J.A(16d, 9d), J.A(30d, 18d), J.A(42d, 22d)), (Val)J.A0().AddAll(J.Get(WICK_117, N.track, ref S[387])).Add(J.At(J.Get(WICK_117, N.track, ref S[388]), 0d))))).Add(J.O(L42, "ledge", ((J.Xn(MIST_77, ref S[389]) + (14.6d * SC_28)) + 12.4d), (J.Yn(MIST_77, ref S[390]) + 12.6d), ((J.Zn(MIST_77, ref S[391]) - (24.6d * SC_28)) - 0.4d), 6.5d, 7d, 8d, 0.1d, 1d, J.F2((_95, x_570, z_571) => (Val)((0.5d * g_26(J.N(x_570), J.N(z_571), 3d)))), J.A()));
ROADS_129 = J.A();
{ Arr t6 = (kept348 ??= J.It(J.A(J.A("main", "mist", 1d), J.A("home", "gale", (-1d)), J.A("home", "dusk", 1d), J.A("mist", "hush", 1d), J.A("cinder", "cspout", 1d), J.A("cinder", "craft", (-1d)), J.A("cinder", "chollow", 1d), J.A("main", "wick", 1d), J.A("mist", "reed", 1d), J.A("gale", "down", 1d), J.A("dusk", "holl", 1d), J.A("hush", "fair", (-1d))))); for (int it6 = 0; it6 < t6.n; it6++) { Val from_572 = J.At(t6.a[it6], 0d);
Val to_573 = J.At(t6.a[it6], 1d);
Val side_574 = J.At(t6.a[it6], 2d);
{ Val A_575 = J.M(ISLANDS_128, N.find, ref S[392], J.F1((_96, i_588) => (Val)(J.Eq(J.Get(i_588, N.id, ref S[393]), from_572))));
Val D_576 = J.M(ISLANDS_128, N.find, ref S[394], J.F1((_97, i_589) => (Val)(J.Eq(J.Get(i_589, N.id, ref S[395]), to_573))));
double dx_577 = (J.Gn(D_576, N.cx, ref S[396]) - J.Gn(A_575, N.cx, ref S[397]));
double dz_578 = (J.N(J.Get(D_576, N.cz, ref S[398])) - J.N(J.Get(A_575, N.cz, ref S[399])));
double L0_579 = Lib.Hypot(dx_577, dz_578);
double ux_580 = (dx_577 / L0_579);
double uz_581 = (dz_578 / L0_579);
double vx_582 = ((-uz_581) * J.N(side_574));
double vz_583 = (ux_580 * J.N(side_574));
double a_584 = ((J.N(J.Get(A_575, N.R, ref S[400])) * J.N((J.T(out Val t7, J.Get(A_575, N.S, ref S[401])) ? t7 : (Val)(1d)))) + 2d);
double L_585 = (((L0_579 - (J.N(J.Get(D_576, N.R, ref S[402])) * J.N((J.T(out Val t8, J.Get(D_576, N.S, ref S[403])) ? t8 : (Val)(1d))))) - 2d) - a_584);
double n_586 = Lib.Max(2d, (Math.Ceiling(((L_585 - 44d) / 38d)) + 1d));
Val road_587 = J.O(L56, from_572, to_573, J.A());
{ double k_590 = 0d;
for (; (k_590 < n_586); k_590++) { { double t_591 = ((a_584 + 22d) + (((L_585 - 44d) * k_590) / (n_586 - 1d)));
double off_592 = (12d + ((k_590 % 2d) * 7d));
double y_593 = (((J.Gn(A_575, N.cy, ref S[404]) - 7d) + (((J.Gn(D_576, N.cy, ref S[405]) - J.Gn(A_575, N.cy, ref S[406])) * k_590) / (n_586 - 1d))) + (((k_590 > 0d) && (k_590 < (n_586 - 1d))) ? 2d : 0d));
Val isl_594 = (Val)J.O0().Put(N.id, string.Concat("road-", J.S(to_573), "-", J.S(k_590))).Put(N.cx, ((J.Gn(A_575, N.cx, ref S[407]) + (ux_580 * t_591)) + (vx_582 * off_592))).Put(N.cy, y_593).Put(N.cz, J.Add(J.Add(J.Get(A_575, N.cz, ref S[408]), (Val)((uz_581 * t_591))), (Val)((vz_583 * off_592)))).Put(N.R, 5.2d).Put(N.depth, 6d).Put(N.seed, ((40d + (J.Len(ROADS_129) * 10d)) + k_590)).Put(N.wob, 0.12d).Put(N.grass, 1d).Put(N.h, J.F2((_98, x_595, z_596) => (Val)((0.35d * g_26(J.N(x_595), J.N(z_596), 3d))))).Put(N.paths, J.A()).Put(N.road, to_573).Spread((J.Eq(from_572, (Val)("cinder")) ? J.O(L57, 0d, "cinder") : (Val)J.O0()));
_ = J.M(ISLANDS_128, N.push, ref S[409], isl_594);
_ = J.M(J.Get(road_587, N.islets, ref S[410]), N.push, ref S[411], isl_594);
} } }
_ = J.M(ROADS_129, N.push, ref S[412], road_587);
} } }
SCENERY_130 = J.A(J.O(L58, "far1", (-190d), 20d, (-780d), 110d, 70d, 11d, 0.6d, 0.1d, 1d, J.A(), J.F2((_99, x_597, z_598) => (Val)((((34d * g_26(J.N(J.Add(x_597, (Val)(20d))), J.N(z_598), 30d)) + (22d * g_26((J.N(x_597) - 40d), J.N(J.Add(z_598, (Val)(20d))), 22d))) + ((fbm_25((J.N(x_597) * 0.03d), (J.N(z_598) * 0.03d)) - 0.5d) * 8d))))), J.O(L58, "far2", 390d, (-8d), (-330d), 60d, 44d, 12d, 1d, 0.11d, 1d, J.A(), J.F2((_100, x_599, z_600) => (Val)(((26d * g_26(J.N(x_599), J.N(z_600), 18d)) + ((fbm_25((J.N(x_599) * 0.04d), (J.N(z_600) * 0.04d)) - 0.5d) * 6d))))), J.O(L58, "far3", (-300d), 40d, (-140d), 44d, 36d, 13d, 1d, 0.12d, 1d, J.A(), J.F2((_101, x_601, z_602) => (Val)(((15d * g_26(J.N(J.Add(x_601, (Val)(8d))), J.N(z_602), 12d)) + ((fbm_25((J.N(x_601) * 0.05d), (J.N(z_602) * 0.05d)) - 0.5d) * 5d))))), J.O(L58, "far4", 175d, 60d, 300d, 36d, 30d, 14d, 1d, 0.12d, 1d, J.A(), J.F2((_102, x_603, z_604) => (Val)((10d * g_26(J.N(x_603), J.N(z_604), 10d))))));
byId_131 = Lib.Object_fromEntries(J.M(ISLANDS_128, N.map, ref S[413], J.F1((_103, i_605) => J.A(J.Get(i_605, N.id, ref S[414]), i_605))));
REGION_132 = J.O(L59, "down", "holl", "fair", "reed", "wick", "gliss", "gliss", "gliss", "mum", "mum", "mum", "span", "span", "span", "span", "span", "sway", "sway", "sway", "sway", "sway", "slip", "slip", "slip", "slip", "slip", "lode", "lode", "lode", "trun", "trun", "trun", "trun", "wool", "wool", "wool", "weir", "weir", "weir", "weir", "tind", "tind", "tind", "tind", "year", "year", "year", "ring", "ring", "ring", "roll", "roll", "roll", "tee", "tee", "tee", "bub", "bub", "bub", "cap", "cap", "cap", "echo", "prism", "prism", "prism", "storm", "dune", "bloom", "tide", "rime", "cinder", "clock", "storm", "storm", "spire", "dune", "moon", "moon", "moon", "moon", "bloom", "sun", "shell", "home", "tide", "clock", "clock", "rime", "cinder", "cspout", "craft", "chollow", "home", "main", "main", "main", "main", "main", "mist", "mist", "hush", "hush", "hush", "hush", "hush", "arena", "gale", "gale", "gale", "gale", "dusk");
{ Arr t9 = J.It(ROADS_129); for (int it9 = 0; it9 < t9.n; it9++) { Val r_606 = t9.a[it9];
{ { Arr t10 = J.It(J.Get(r_606, N.islets, ref S[415])); for (int it10 = 0; it10 < t10.n; it10++) { Val i_607 = t10.a[it10];
{ _ = J.SetK(REGION_132, J.Get(i_607, N.id, ref S[416]), ("road-" + J.S(J.Get(r_606, N.to, ref S[417]))));
} } }
} } }
LEVELS_134 = (Val)J.A0().Add("home").Add("wick").Add("reed").Add("down").Add("holl").Add("fair").Add("main").Add("mist").Add("gale").Add("dusk").Add("hush").Add("cinder").Add("cspout").Add("craft").Add("chollow").Add("rime").Add("clock").Add("tide").Add("bloom").Add("moon").Add("dune").Add("storm").Add("prism").Add("echo").Add("cap").Add("bub").Add("tee").Add("roll").Add("ring").Add("year").Add("tind").Add("weir").Add("wool").Add("trun").Add("lode").Add("slip").Add("sway").Add("span").Add("mum").Add("gliss").Add("spire").Add("sun").Add("shell").AddAll(J.M(ROADS_129, N.map, ref S[418], J.F1((_104, r_610) => (Val)(("road-" + J.S(J.Get(r_610, N.to, ref S[419])))))));
CELL_141 = 64d;
NONE_142 = J.A();
near_143 = Val.Null;
LANES_153 = J.A(J.A(MIST_77, J.O(L1, 0d, 0d)), J.A(HUSH_78, J.O(L1, 0d, 0d)), J.A(GALE_79, J.O(L1, 0d, 0d)), J.A(DUSK_80, J.O(L1, 0d, 0d)), J.A(MAIN_29, J.O(L1, 0d, 0d)));
colliders_155 = J.A();
ramps_156 = J.A();
PAL_159 = (Val)J.O0().Put(N.shellDark, (Val)new Three.Color(2761768d)).Put(N.shellBrown, (Val)new Three.Color(4863536d)).Put(N.shellEdge, (Val)new Three.Color(6965816d)).Put(N.wheat, (Val)new Three.Color(15249980d)).Put(N.autumnGrass, (Val)new Three.Color(12622389d)).Put(N.glissSnow, C_158(14673646d)).Put(N.glissShade, C_158(11451596d)).Put(N.glissIce, C_158(7908560d)).Put(N.glissRock, C_158(6976644d)).Put(N.glissDark, C_158(4081238d)).Put(N.mumGrass, C_158(8298592d)).Put(N.mumClover, C_158(10531946d)).Put(N.mumFlag, C_158(10128504d)).Put(N.mumDark, C_158(4735022d)).Put(N.spanTurf, C_158(9083498d)).Put(N.spanHeather, C_158(9071226d)).Put(N.spanStone, C_158(9077880d)).Put(N.spanDark, C_158(4604476d)).Put(N.swayMoss, C_158(5932100d)).Put(N.swayLoam, C_158(5128240d)).Put(N.swayLeaf, C_158(9072190d)).Put(N.swayDark, C_158(3028518d)).Put(N.slipClay, C_158(11573886d)).Put(N.slipOchre, C_158(12883034d)).Put(N.slipGrey, C_158(9079430d)).Put(N.slipDark, C_158(4865590d)).Put(N.slipGrass, C_158(10135146d)).Put(N.lodeHeath, C_158(8293492d)).Put(N.lodeSlate, C_158(7107202d)).Put(N.lodeRust, C_158(9068108d)).Put(N.lodeDark, C_158(3817034d)).Put(N.trunGrass, C_158(11055204d)).Put(N.trunGravel, C_158(11575434d)).Put(N.trunRust, C_158(10119752d)).Put(N.trunDark, C_158(4867136d)).Put(N.woolGrass, C_158(8830050d)).Put(N.woolHeath, C_158(10783408d)).Put(N.woolStone, C_158(11051670d)).Put(N.woolDark, C_158(5921360d)).Put(N.weirGrass, C_158(6989912d)).Put(N.weirMoss, C_158(4885082d)).Put(N.weirStone, C_158(9080968d)).Put(N.weirDark, C_158(4871248d)).Put(N.tindGrass, C_158(11046986d)).Put(N.tindRust, C_158(9071162d)).Put(N.tindRock, C_158(8022618d)).Put(N.tindDark, C_158(4076074d)).Put(N.yearGrass, C_158(6986328d)).Put(N.yearMoss, C_158(11053160d)).Put(N.yearStone, C_158(10129536d)).Put(N.yearDark, C_158(5918792d)).Put(N.ringGrass, C_158(6982254d)).Put(N.ringMoss, C_158(10135658d)).Put(N.ringStone, C_158(9079456d)).Put(N.ringDark, C_158(4737626d)).Put(N.rollGrass, C_158(8030808d)).Put(N.rollHeath, C_158(9071238d)).Put(N.rollRock, C_158(9341050d)).Put(N.rollDark, C_158(5131332d)).Put(N.teeGrass, C_158(9085000d)).Put(N.teeGold, C_158(14202976d)).Put(N.teeClay, C_158(12089422d)).Put(N.teeDark, C_158(5925428d)).Put(N.bubSand, C_158(14208176d)).Put(N.bubCoral, C_158(14715530d)).Put(N.bubTeal, C_158(4889248d)).Put(N.capMoss, C_158(4876878d)).Put(N.capDark, C_158(3030582d)).Put(N.capLilac, C_158(9071258d)).Put(N.sage, C_158(8034950d)).Put(N.sageD, C_158(5139034d)).Put(N.mistStone, C_158(12108992d)).Put(N.amethyst, C_158(8022682d)).Put(N.amethystD, C_158(5128816d)).Put(N.prismTeal, C_158(5941416d)).Put(N.slate, C_158(6976644d)).Put(N.slateDark, C_158(4870754d)).Put(N.stormMoss, C_158(4880986d)).Put(N.sand, C_158(14201978d)).Put(N.sandDark, C_158(11569752d)).Put(N.moonDust, C_158(8290962d)).Put(N.moonDark, C_158(4869730d)).Put(N.moonPale, C_158(11054268d)).Put(N.jungle, C_158(4168250d)).Put(N.jungleB, C_158(2914880d)).Put(N.earth, C_158(10119738d)).Put(N.sunStone, C_158(12092490d)).Put(N.sunVein, C_158(10115626d)).Put(N.sunPath, C_158(14465152d)).Put(N.grassA, C_158(6270524d)).Put(N.grassB, C_158(9424458d)).Put(N.grassC, C_158(4166992d)).Put(N.path, C_158(14268796d)).Put(N.sand, C_158(15128224d)).Put(N.rock, C_158(9273208d)).Put(N.rockDark, C_158(5984608d)).Put(N.rockWarm, C_158(11569770d)).Put(N.flower, C_158(15911244d)).Put(N.mud, C_158(11048826d)).Put(N.reed, C_158(5216874d)).Put(N.basalt, C_158(4866640d)).Put(N.basaltDark, C_158(3024948d)).Put(N.glass, C_158(6970000d)).Put(N.ash, C_158(10128000d)).Put(N.snow, C_158(15660026d)).Put(N.snowShade, C_158(12899046d)).Put(N.iceRock, C_158(6714252d)).Put(N.frostPath, C_158(11452374d)).Put(N.lakeIce, C_158(9417424d)).Put(N.wetSand, C_158(11049072d)).Put(N.seabed, C_158(5208696d)).Put(N.shoreRock, C_158(8026754d)).Put(N.weed, C_158(4160082d)).Put(N.moss, C_158(7311162d)).Put(N.mossDark, C_158(5007916d)).Put(N.bark, C_158(6965808d)).Put(N.brass, C_158(13146696d));
tmpC_161 = (Val)new Three.Color();
FOREST_163 = J.O(L60, J.O(L61, M_flora.SUMMER_26, M_flora.EVERGREEN_25, 5d), J.O(L61, M_flora.AUTUMN_24, M_flora.EVERGREEN_25, 5d), J.O(L61, J.A(5216882d, 5941380d, 7319690d, 9224346d), J.A(3107418d, 3832422d), 3d), J.O(L61, J.A(8367690d, 10009170d, 6986312d), M_flora.EVERGREEN_25, 9d), J.O(L61, J.A(4155994d, 5208664d, 5921414d), M_flora.EVERGREEN_25, 2d), J.O(L61, J.A(9091152d, 14721208d, 14202960d), M_flora.EVERGREEN_25, 9d), J.O(L61, J.A(7314010d, 9087072d, 5933670d), M_flora.EVERGREEN_25, 3d), J.O(L61, J.A(14190122d, 13130280d, 14723130d, 11028522d), M_flora.EVERGREEN_25, 6d), J.O(L61, J.A(11057226d, 9416784d, 13678672d), J.A(4160080d, 4883800d, 5933648d), 2d), J.O(L61, J.A(12611752d, 14190768d, 10119352d, 14721192d), J.A(4872838d, 5921418d), 5d), J.O(L61, J.A(15778000d, 15257824d, 14201048d), J.A(5925504d, 6977680d), 3d));
GROUND_OF_164 = J.O(L62, "sand", "sand", "snow", "snow", "rock", "rock", "rock", "rock", "rock", "dust");
FULL_165 = Lib.New_Set(J.A("home", "keep", "main", "perch", "step1", "step2", "crown"));
world_170 = J.O(L63, Val.Null, Val.Null, Val.Null, J.A(), J.A());
FA_171 = J.O(L64, 0d, 0d, 0d, 0d, 0d);
_ = Lib.Quick_grounds(J.F0((_105) => { { Arr t11 = J.It((Val)J.A0().AddAll(ISLANDS_128).AddAll(SCENERY_130)); for (int it11 = 0; it11 < t11.n; it11++) { Val isl_877 = t11.a[it11];
{ if (J.T(J.Get(isl_877, N.id, ref S[420]))) { _ = buildIsland_166(isl_877, default(Val));
}
} } }
return default(Val);
}));
return default(Val);
}
public static Val rng_19(double seed_180) { return Lib.Quick_dice(seed_180);
}
public static Val hash2_23(double x_181, double z_182) { double k_183 = (double)(J.I((double)((uint)J.I((double)(J.I(Lib.Imul(x_181, 73856093d)) ^ J.I(Lib.Imul(z_182, 19349663d)))) >> (J.I(7d) & 31))) & J.I(16383d));
if ((J.Eq(J.At(HX_20, k_183), (Val)(x_181)) && J.Eq(J.At(HZ_21, k_183), (Val)(z_182)))) { return J.At(HV_22, k_183);
}
double s_184 = (Lib.Sin(((x_181 * 127.1d) + (z_182 * 311.7d))) * 43758.5453d);
_ = J.SetK(HX_20, k_183, x_181);
_ = J.SetK(HZ_21, k_183, z_182);
return J.SetK(HV_22, k_183, (s_184 - Math.Floor(s_184)));
}
public static Val vnoise_24(double x_185, double z_186) { double xi_187 = Math.Floor(x_185);
double zi_188 = Math.Floor(z_186);
double fx_189 = (x_185 - xi_187);
double fz_190 = (z_186 - zi_188);
_ = (fx_189 = ((fx_189 * fx_189) * (3d - (2d * fx_189))));
_ = (fz_190 = ((fz_190 * fz_190) * (3d - (2d * fz_190))));
Val a_191 = hash2_23(xi_187, zi_188);
Val b_192 = hash2_23((xi_187 + 1d), zi_188);
Val c_193 = hash2_23(xi_187, (zi_188 + 1d));
Val d_194 = hash2_23((xi_187 + 1d), (zi_188 + 1d));
return J.Add(J.Add(J.Add(a_191, (Val)(((J.N(b_192) - J.N(a_191)) * fx_189))), (Val)(((J.N(c_193) - J.N(a_191)) * fz_190))), (Val)(((J.N(J.Add((Val)(((J.N(a_191) - J.N(b_192)) - J.N(c_193))), d_194)) * fx_189) * fz_190)));
}
public static double fbm_25(double x_195, double z_196) { return J.N(Lib.Quick_fbm(x_195, z_196));
}
public static double g_26(double dx_197, double dz_198, double s_199) => Math.Exp(((-((dx_197 * dx_197) + (dz_198 * dz_198))) / ((2d * s_199) * s_199)));
public static double sstep_27(double a_200, double b_201, double x_202) { double t_203 = Lib.Min(1d, Lib.Max(0d, ((x_202 - a_200) / (b_201 - a_200))));
return ((t_203 * t_203) * (3d - (2d * t_203)));
}
public static double tseg_37(double x_204, double z_205, Val p_206, Val q_207) { double dx_208 = (J.N(J.At(q_207, 0d)) - J.N(J.At(p_206, 0d)));
double dz_209 = (J.N(J.At(q_207, 1d)) - J.N(J.At(p_206, 1d)));
double t_210 = Lib.Max(0d, Lib.Min(1d, ((((x_204 - J.N(J.At(p_206, 0d))) * dx_208) + ((z_205 - J.N(J.At(p_206, 1d))) * dz_209)) / ((dx_208 * dx_208) + (dz_209 * dz_209)))));
return Lib.Hypot(((x_204 - J.N(J.At(p_206, 0d))) - (dx_208 * t_210)), ((z_205 - J.N(J.At(p_206, 1d))) - (dz_209 * t_210)));
}
public static Val yearH_89(double x_213, double z_214) { double d_215 = Lib.Hypot(x_213, z_214);
double dz_216 = Math.Abs((z_214 - J.Zn(YR_88, ref S[421])));
double dp_217 = Lib.Hypot((x_213 - J.Xn(J.Get(YR_88, N.pond, ref S[422]), ref S[423])), (z_214 - J.Zn(J.Get(YR_88, N.pond, ref S[424]), ref S[425])));
Val y_218 = J.Add(J.Get(YR_88, N.@base, ref S[426]), (Val)(((((((fbm_25(((x_213 * 0.06d) + 3d), ((z_214 * 0.06d) + 9d)) - 0.5d) * 1.6d) * sstep_27(6d, 14d, d_215)) * (1d - sstep_27(30d, 40d, d_215))) * sstep_27(J.N(J.Add(J.Get(YR_88, N.edge, ref S[427]), (Val)(1d))), J.N(J.Add(J.Get(YR_88, N.edge, ref S[428]), (Val)(6d))), dz_216)) * sstep_27((J.Gn(J.Get(YR_88, N.pond, ref S[429]), N.r, ref S[430]) + 2d), (J.Gn(J.Get(YR_88, N.pond, ref S[431]), N.r, ref S[432]) + 6d), dp_217))));
_ = (y_218 = J.Add(y_218, (Val)((J.N(J.Get(J.Get(YR_88, N.mesa, ref S[433]), N.h, ref S[434])) * (1d - sstep_27(J.Gn(J.Get(YR_88, N.mesa, ref S[435]), N.r, ref S[436]), (J.Gn(J.Get(YR_88, N.mesa, ref S[437]), N.r, ref S[438]) + 1.2d), Lib.Hypot((x_213 - J.Xn(J.Get(YR_88, N.mesa, ref S[439]), ref S[440])), (z_214 - J.Zn(J.Get(YR_88, N.mesa, ref S[441]), ref S[442])))))))));
_ = (y_218 = J.Add(y_218, (Val)((J.N(J.Get(J.Get(YR_88, N.wall, ref S[443]), N.h, ref S[444])) * (1d - sstep_27(J.Gn(J.Get(YR_88, N.wall, ref S[445]), N.r, ref S[446]), (J.Gn(J.Get(YR_88, N.wall, ref S[447]), N.r, ref S[448]) + 1.2d), Lib.Hypot((x_213 - J.Xn(J.Get(YR_88, N.wall, ref S[449]), ref S[450])), (z_214 - J.Zn(J.Get(YR_88, N.wall, ref S[451]), ref S[452])))))))));
double pk_219 = (1d - sstep_27(J.Gn(J.Get(YR_88, N.pond, ref S[453]), N.r, ref S[454]), (J.Gn(J.Get(YR_88, N.pond, ref S[455]), N.r, ref S[456]) + 2d), dp_217));
if ((pk_219 > 0d)) { _ = (y_218 = (J.N(y_218) - (J.N(J.Get(J.Get(YR_88, N.pond, ref S[457]), N.deep, ref S[458])) * pk_219)));
if (J.T(J.Get(YR_88, N.pondIce, ref S[459]))) { _ = (y_218 = (Val)(Lib.Max(J.N(y_218), J.Gn(YR_88, N.iceY, ref S[460]))));
}
}
if ((x_213 < (J.Gn(YR_88, N.x1, ref S[462]) + 1.5d))) { double k_220 = ((1d - sstep_27(J.Gn(YR_88, N.half, ref S[463]), J.N(J.Get(YR_88, N.edge, ref S[464])), dz_216)) * (1d - sstep_27(J.Gn(YR_88, N.x1, ref S[465]), (J.Gn(YR_88, N.x1, ref S[466]) + 1.5d), x_213)));
if ((k_220 > 0d)) { _ = (y_218 = (J.N(y_218) - (J.N(J.Get(YR_88, N.deep, ref S[467])) * k_220)));
if ((J.T(J.At(J.Get(YR_88, N.ice, ref S[468]), Lib.Max(0d, Math.Floor(((x_213 - J.Gn(YR_88, N.x0, ref S[469])) / 10d))))) && (dz_216 < J.N(J.Add(J.Get(YR_88, N.edge, ref S[471]), (Val)(0.2d)))))) { _ = (y_218 = (Val)(Lib.Max(J.N(y_218), J.Gn(YR_88, N.iceY, ref S[472]))));
}
}
}
return y_218;
}
public static bool yearWet_90(double x_221, double z_222) { return (((x_221 < (J.Gn(YR_88, N.x1, ref S[474]) + 1d)) && (Math.Abs((z_222 - J.Zn(YR_88, ref S[477]))) < J.N(J.Add(J.Get(YR_88, N.edge, ref S[478]), (Val)(0.4d))))) || (Lib.Hypot((x_221 - J.Xn(J.Get(YR_88, N.pond, ref S[485]), ref S[486])), (z_222 - J.Zn(J.Get(YR_88, N.pond, ref S[487]), ref S[488]))) < (J.Gn(J.Get(YR_88, N.pond, ref S[489]), N.r, ref S[490]) + 1.6d)));
}
public static Val woolH_94(double x_223, double z_224) { Val M_225 = J.Get(WO_93, N.mesa, ref S[491]);
Val C_226 = J.Get(WO_93, N.crag, ref S[492]);
double dm_227 = Lib.Hypot((x_223 - J.Xn(M_225, ref S[493])), (z_224 - J.Zn(M_225, ref S[494])));
double dc_228 = Lib.Hypot((x_223 - J.Xn(C_226, ref S[495])), (z_224 - J.Zn(C_226, ref S[496])));
Val y_229 = J.Add(J.Get(WO_93, N.@base, ref S[497]), (Val)((((((((fbm_25(((x_223 * 0.05d) + 11d), ((z_224 * 0.05d) + 4d)) - 0.5d) * 3.2d) * sstep_27(4d, 10d, Lib.Hypot((x_223 - J.Xn(J.Get(WO_93, N.heart, ref S[498]), ref S[499])), (z_224 - J.Zn(J.Get(WO_93, N.heart, ref S[500]), ref S[501]))))) * (1d - sstep_27(34d, 42d, Lib.Hypot(x_223, z_224)))) * sstep_27(J.N(J.Add(J.Get(M_225, N.tr, ref S[502]), (Val)(0.5d))), J.N(J.Add(J.Get(M_225, N.tr, ref S[503]), (Val)(4d))), dm_227)) * sstep_27((J.Gn(C_226, N.r, ref S[504]) + 1d), (J.Gn(C_226, N.r, ref S[505]) + 4d), dc_228)) * sstep_27(2d, 5d, Lib.Hypot((x_223 - J.Xn(J.Get(WO_93, N.rampA, ref S[506]), ref S[507])), (z_224 - J.Zn(J.Get(WO_93, N.rampA, ref S[508]), ref S[509])))))));
_ = (y_229 = (Val)(Lib.Max(Lib.Max(Lib.Max(J.N(y_229), (J.N(J.Get(M_225, N.th, ref S[510])) * (1d - sstep_27(J.N(J.Get(M_225, N.tr, ref S[511])), J.N(J.Add(J.Get(M_225, N.tr, ref S[512]), (Val)(0.6d))), dm_227)))), (J.N(J.Get(M_225, N.h, ref S[513])) * (1d - sstep_27(J.Gn(M_225, N.r, ref S[514]), (J.Gn(M_225, N.r, ref S[515]) + 0.3d), dm_227)))), (J.N(J.Get(C_226, N.h, ref S[516])) * (1d - sstep_27(J.Gn(C_226, N.r, ref S[517]), (J.Gn(C_226, N.r, ref S[518]) + 0.6d), dc_228))))));
{ Val A_230 = J.Get(WO_93, N.rampA, ref S[519]);
Val B_231 = J.Get(WO_93, N.rampB, ref S[520]);
double dx_232 = (J.Xn(B_231, ref S[521]) - J.Xn(A_230, ref S[522]));
double dz_233 = (J.Zn(B_231, ref S[523]) - J.Zn(A_230, ref S[524]));
double L2_234 = ((dx_232 * dx_232) + (dz_233 * dz_233));
double t_235 = ((((x_223 - J.Xn(A_230, ref S[525])) * dx_232) + ((z_224 - J.Zn(A_230, ref S[526])) * dz_233)) / L2_234);
if (((t_235 > (-0.05d)) && (t_235 < 1.1d))) { double tc_236 = Lib.Max(0d, Lib.Min(1d, t_235));
double lat_237 = Lib.Hypot(((x_223 - J.Xn(A_230, ref S[527])) - (dx_232 * tc_236)), ((z_224 - J.Zn(A_230, ref S[528])) - (dz_233 * tc_236)));
double w_238 = (1d - sstep_27(1.5d, 2.1d, lat_237));
_ = (y_229 = (Val)(Lib.Max(J.N(y_229), J.N(J.Add(y_229, (Val)(((J.N(J.Add(J.Get(WO_93, N.@base, ref S[529]), (Val)(((J.N(J.Get(M_225, N.th, ref S[530])) - J.N(J.Get(WO_93, N.@base, ref S[531]))) * tc_236)))) - J.N(y_229)) * w_238)))))));
}
}
return y_229;
}
public static double lodeH_97(double x_239, double z_240) { Val C_241 = J.Get(LD_96, N.court, ref S[532]);
Val K_242 = J.Get(LD_96, N.crag, ref S[533]);
Val A_243 = J.Get(LD_96, N.arch, ref S[534]);
Val Gd_244 = J.Get(LD_96, N.guard, ref S[535]);
double dc_245 = Lib.Max(Math.Abs((x_239 - J.Xn(C_241, ref S[536]))), Math.Abs((z_240 - J.Zn(C_241, ref S[537]))));
double dg_246 = Lib.Hypot((x_239 - J.Xn(Gd_244, ref S[538])), (z_240 - J.Zn(Gd_244, ref S[539])));
double dk_247 = Lib.Hypot((x_239 - J.Xn(K_242, ref S[540])), (z_240 - J.Zn(K_242, ref S[541])));
Val y_248 = J.Add(J.Get(LD_96, N.@base, ref S[542]), (Val)((((fbm_25(((x_239 * 0.05d) + 11d), ((z_240 * 0.05d) + 41d)) - 0.5d) * 1.4d) * (1d - sstep_27(34d, 42d, Lib.Hypot(x_239, z_240))))));
{ Arr t12 = (kept349 ??= J.It(J.A(J.A((-4d), (-6d), 4d, 1.8d), J.A(6d, (-24d), 3.5d, 1.6d), J.A(34d, 20d, 3d, 1.4d), J.A((-10d), 34d, 3d, 1.2d)))); for (int it12 = 0; it12 < t12.n; it12++) { Val kx_249 = J.At(t12.a[it12], 0d);
Val kz_250 = J.At(t12.a[it12], 1d);
Val kr_251 = J.At(t12.a[it12], 2d);
Val kh_252 = J.At(t12.a[it12], 3d);
{ _ = (y_248 = J.Add(y_248, (Val)((J.N(kh_252) * (1d - sstep_27((J.N(kr_251) * 0.4d), J.N(kr_251), Lib.Hypot((x_239 - J.N(kx_249)), (z_240 - J.N(kz_250)))))))));
} } }
_ = (y_248 = J.Add(y_248, (Val)(((J.N(J.Get(LD_96, N.@base, ref S[543])) - J.N(y_248)) * (1d - sstep_27((J.Gn(C_241, N.half, ref S[544]) + 1d), (J.Gn(C_241, N.half, ref S[545]) + 4d), dc_245))))));
_ = (y_248 = J.Add(y_248, (Val)((((J.N(J.Get(LD_96, N.@base, ref S[546])) - J.N(y_248)) * (1d - sstep_27(8d, 11d, dg_246))) * 0.85d))));
_ = (y_248 = J.Add(y_248, (Val)(((J.N(J.Get(LD_96, N.@base, ref S[547])) - J.N(y_248)) * (1d - sstep_27(5d, 8d, Lib.Hypot((x_239 - J.Xn(A_243, ref S[548])), (z_240 - J.Zn(A_243, ref S[549])))))))));
_ = (y_248 = J.Add(y_248, (Val)(((J.N(J.Get(LD_96, N.@base, ref S[550])) - J.N(y_248)) * (1d - sstep_27((J.Gn(K_242, N.r, ref S[551]) + 1d), (J.Gn(K_242, N.r, ref S[552]) + 5d), dk_247))))));
return Lib.Max(J.N(y_248), J.N(J.Add(J.Get(LD_96, N.@base, ref S[553]), (Val)((J.N(J.Get(K_242, N.h, ref S[554])) * (1d - sstep_27(J.Gn(K_242, N.r, ref S[555]), (J.Gn(K_242, N.r, ref S[556]) + 0.25d), dk_247)))))));
}
public static double slipH_99(double x_253, double z_254) { Val M_255 = J.Get(SD_98, N.mesa, ref S[557]);
double dm_256 = Lib.Hypot((x_253 - J.Xn(M_255, ref S[558])), (z_254 - J.Zn(M_255, ref S[559])));
Val y_257 = J.Add(J.Get(SD_98, N.@base, ref S[560]), (Val)((((fbm_25(((x_253 * 0.06d) + 31d), ((z_254 * 0.06d) + 7d)) - 0.5d) * 1.6d) * (1d - sstep_27(34d, 42d, Lib.Hypot(x_253, z_254))))));
{ Arr t13 = (kept350 ??= J.It(J.A(J.A((-14d), (-6d), 3.4d), J.A(4d, 6d, 2.6d), J.A((-26d), 14d, 3d), J.A(18d, 30d, 2.4d), J.A((-6d), (-22d), 2.8d)))); for (int it13 = 0; it13 < t13.n; it13++) { Val kx_259 = J.At(t13.a[it13], 0d);
Val kz_260 = J.At(t13.a[it13], 1d);
Val kr_261 = J.At(t13.a[it13], 2d);
{ _ = (y_257 = (J.N(y_257) - (0.9d * (1d - sstep_27((J.N(kr_261) * 0.5d), J.N(kr_261), Lib.Hypot((x_253 - J.N(kx_259)), (z_254 - J.N(kz_260))))))));
} } }
{ Arr t14 = J.It(J.Get(SD_98, N.flat, ref S[561])); for (int it14 = 0; it14 < t14.n; it14++) { Val fx_262 = J.At(t14.a[it14], 0d);
Val fz_263 = J.At(t14.a[it14], 1d);
Val fr_264 = J.At(t14.a[it14], 2d);
{ _ = (y_257 = J.Add(y_257, (Val)(((J.N(J.Get(SD_98, N.@base, ref S[562])) - J.N(y_257)) * (1d - sstep_27((J.N(fr_264) * 0.7d), J.N(fr_264), Lib.Hypot((x_253 - J.N(fx_262)), (z_254 - J.N(fz_263)))))))));
} } }
Val Gd_258 = J.Get(SD_98, N.guard, ref S[563]);
_ = (y_257 = J.Add(y_257, (Val)((((J.N(J.Get(SD_98, N.@base, ref S[564])) - J.N(y_257)) * (1d - sstep_27(9d, 12d, Lib.Hypot((x_253 - J.Xn(Gd_258, ref S[565])), (z_254 - J.Zn(Gd_258, ref S[566])))))) * 0.9d))));
return Lib.Max(J.N(y_257), J.N(J.Add(J.Get(SD_98, N.@base, ref S[567]), (Val)((J.N(J.Get(M_255, N.h, ref S[568])) * (1d - sstep_27(J.Gn(M_255, N.r, ref S[569]), (J.Gn(M_255, N.r, ref S[570]) + 0.25d), dm_256)))))));
}
public static bool mumBare_102(double lx_265, double lz_266) { double x_267 = default(double);
double z_268 = default(double);
x_267 = (lx_265 * SC_28);
z_268 = (lz_266 * SC_28);
if (J.T(J.M(MUM_BARE_101, N.some, ref S[571], J.F1((_119, p119_0) => { Val x0_269 = J.At(p119_0, 0d);
Val x1_270 = J.At(p119_0, 1d);
Val z0_271 = J.At(p119_0, 2d);
Val z1_272 = J.At(p119_0, 3d);
return (Val)(((((x_267 > (J.N(x0_269) - 0.6d)) && (x_267 < J.N(J.Add(x1_270, (Val)(0.6d))))) && (z_268 > (J.N(z0_271) - 0.6d))) && (z_268 < J.N(J.Add(z1_272, (Val)(0.6d)))))); })))) { return true;
}
return ((Lib.Hypot((x_267 - 48d), (z_268 + 9.6d)) < 10.6d) || (Lib.Hypot((x_267 + 35.2d), (z_268 + 24d)) < 15d));
}
public static double mumH_103(double x_273, double z_274) { Val T_275 = J.Get(MF_100, N.tor, ref S[572]);
Val y_276 = J.Add(J.Get(MF_100, N.@base, ref S[573]), (Val)((((fbm_25(((x_273 * 0.05d) + 71d), ((z_274 * 0.05d) + 29d)) - 0.5d) * 2d) * (1d - sstep_27(34d, 42d, Lib.Hypot(x_273, z_274))))));
{ Arr t16 = J.It(J.Get(MF_100, N.flat, ref S[574])); for (int it16 = 0; it16 < t16.n; it16++) { Val fx_277 = J.At(t16.a[it16], 0d);
Val fz_278 = J.At(t16.a[it16], 1d);
Val fr_279 = J.At(t16.a[it16], 2d);
{ _ = (y_276 = J.Add(y_276, (Val)(((J.N(J.Get(MF_100, N.@base, ref S[575])) - J.N(y_276)) * (1d - sstep_27((J.N(fr_279) * 0.7d), J.N(fr_279), Lib.Hypot((x_273 - J.N(fx_277)), (z_274 - J.N(fz_278)))))))));
} } }
return Lib.Max(J.N(y_276), J.N(J.Add(J.Get(MF_100, N.@base, ref S[576]), (Val)((J.N(J.Get(T_275, N.h, ref S[577])) * (1d - sstep_27(J.Gn(T_275, N.r, ref S[578]), (J.Gn(T_275, N.r, ref S[579]) + 0.25d), Lib.Hypot((x_273 - J.Xn(T_275, ref S[580])), (z_274 - J.Zn(T_275, ref S[581]))))))))));
}
public static Val glissRect_106(Val R_282) { Val had_283 = J.GetK(glissRects_105, R_282);
if (J.T(had_283)) { return had_283;
}
Val r_284 = J.GetK(J.Get(GL_104, N.rinks, ref S[582]), R_282);
double w_285 = (J.Len(J.At(J.Get(r_284, N.rows, ref S[583]), 0d)) * J.Gn(GL_104, N.CS, ref S[584]));
double h_286 = (J.Len(J.Get(r_284, N.rows, ref S[585])) * J.Gn(GL_104, N.CS, ref S[586]));
return J.SetK(glissRects_105, R_282, J.O(L31, J.Get(r_284, N.x0, ref S[587]), (J.Gn(r_284, N.x0, ref S[588]) + w_285), J.Get(r_284, N.z0, ref S[589]), (J.Gn(r_284, N.z0, ref S[590]) + h_286)));
}
public static double glissMere_107(double x_287, double z_288) { Val M_289 = J.Get(GL_104, N.mere, ref S[591]);
double d_290 = ((Lib.Hypot((x_287 / J.Gn(M_289, N.ax, ref S[592])), ((z_288 - J.Zn(M_289, ref S[593])) / J.Gn(M_289, N.az, ref S[594]))) - 1d) * Lib.Min(J.Gn(M_289, N.ax, ref S[595]), J.Gn(M_289, N.az, ref S[596])));
{ Arr t17 = (kept351 ??= J.It(J.A("east", "north", "lead", "arena"))); for (int it17 = 0; it17 < t17.n; it17++) { Val k_291 = t17.a[it17];
{ Val R_292 = glissRect_106(k_291);
_ = (d_290 = Lib.Min(d_290, Lib.Max(Lib.Max(Lib.Max(((J.Gn(R_292, N.x0, ref S[597]) - 1.5d) - x_287), ((x_287 - J.Gn(R_292, N.x1, ref S[598])) - 1.5d)), ((J.Gn(R_292, N.z0, ref S[599]) - 1.5d) - z_288)), ((z_288 - J.Gn(R_292, N.z1, ref S[600])) - 1.5d))));
} } }
return d_290;
}
public static bool glissOnIce_108(double x_293, double z_294) { return (glissMere_107((x_293 - J.Xn(GLISS_54, ref S[603])), (z_294 - J.Zn(GLISS_54, ref S[604]))) < 0.5d);
}
public static Val glissH_109(double lx_295, double lz_296) { double x_297 = (lx_295 * SC_28);
double z_298 = (lz_296 * SC_28);
double r_299 = Lib.Hypot(x_297, z_298);
Val y_300 = J.Add(J.Get(GL_104, N.@base, ref S[605]), (Val)(((((fbm_25(((lx_295 * 0.06d) + 13d), ((lz_296 * 0.06d) + 41d)) - 0.5d) * 2.6d) * sstep_27(6d, 12d, Lib.Hypot((x_297 - J.Xn(J.Get(GL_104, N.heart, ref S[606]), ref S[607])), (z_298 - J.Zn(J.Get(GL_104, N.heart, ref S[608]), ref S[609]))))) * (1d - sstep_27(64d, 76d, r_299)))));
_ = (y_300 = J.Add(y_300, (Val)((((3.2d * g_26((x_297 + 30d), (z_298 + 66d), 7d)) + (2.6d * g_26((x_297 - 58d), (z_298 + 40d), 6d))) + (2.2d * g_26((x_297 - 64d), (z_298 - 30d), 5d))))));
_ = (y_300 = J.Add(J.Get(GL_104, N.ice, ref S[610]), (Val)(((J.N(y_300) - J.N(J.Get(GL_104, N.ice, ref S[611]))) * sstep_27(0d, 5d, glissMere_107(x_297, z_298))))));
Val H_301 = glissRect_106((Val)("ivo"));
Val D_302 = J.Get(GL_104, N.dock, ref S[612]);
{ Arr t18 = J.It(J.A(J.A(H_301, J.Get(GL_104, N.@base, ref S[613])), J.A(D_302, J.Get(GL_104, N.deck, ref S[614])))); for (int it18 = 0; it18 < t18.n; it18++) { Val Q_303 = J.At(t18.a[it18], 0d);
Val lv_304 = J.At(t18.a[it18], 1d);
{ double d_305 = Lib.Max(Lib.Max(Lib.Max((J.Gn(Q_303, N.x0, ref S[615]) - x_297), (x_297 - J.Gn(Q_303, N.x1, ref S[616]))), (J.Gn(Q_303, N.z0, ref S[617]) - z_298)), (z_298 - J.Gn(Q_303, N.z1, ref S[618])));
_ = (y_300 = J.Add(lv_304, (Val)(((J.N(y_300) - J.N(lv_304)) * sstep_27(1d, 4d, d_305)))));
} } }
return y_300;
}
public static double spanH_111(double x_306, double z_307) { Val M_308 = J.Get(SP_110, N.mesa, ref S[619]);
Val Cg_309 = J.Get(SP_110, N.crag, ref S[620]);
Val Hl_310 = J.Get(SP_110, N.hill, ref S[621]);
Val y_311 = J.Add(J.Get(SP_110, N.@base, ref S[622]), (Val)((((fbm_25(((x_306 * 0.05d) + 51d), ((z_307 * 0.05d) + 17d)) - 0.5d) * 2.2d) * (1d - sstep_27(34d, 42d, Lib.Hypot(x_306, z_307))))));
{ Arr t19 = J.It(J.Get(SP_110, N.flat, ref S[623])); for (int it19 = 0; it19 < t19.n; it19++) { Val fx_313 = J.At(t19.a[it19], 0d);
Val fz_314 = J.At(t19.a[it19], 1d);
Val fr_315 = J.At(t19.a[it19], 2d);
{ _ = (y_311 = J.Add(y_311, (Val)(((J.N(J.Get(SP_110, N.@base, ref S[624])) - J.N(y_311)) * (1d - sstep_27((J.N(fr_315) * 0.7d), J.N(fr_315), Lib.Hypot((x_306 - J.N(fx_313)), (z_307 - J.N(fz_314)))))))));
} } }
double dh_312 = Lib.Hypot((x_306 - J.Xn(Hl_310, ref S[625])), (z_307 - J.Zn(Hl_310, ref S[626])));
if ((dh_312 < J.Gn(Hl_310, N.r, ref S[628]))) { _ = (y_311 = (Val)(Lib.Max(J.N(y_311), J.N(J.Add(J.Get(SP_110, N.@base, ref S[629]), (Val)((J.N(J.Get(Hl_310, N.h, ref S[630])) * (0.5d + (0.5d * Lib.Cos(((Math.PI * dh_312) / J.Gn(Hl_310, N.r, ref S[631]))))))))))));
}
_ = (y_311 = (Val)(Lib.Max(J.N(y_311), J.N(J.Add(J.Get(SP_110, N.@base, ref S[632]), (Val)((J.N(J.Get(M_308, N.h, ref S[633])) * (1d - sstep_27(J.Gn(M_308, N.r, ref S[634]), (J.Gn(M_308, N.r, ref S[635]) + 0.25d), Lib.Hypot((x_306 - J.Xn(M_308, ref S[636])), (z_307 - J.Zn(M_308, ref S[637]))))))))))));
return Lib.Max(J.N(y_311), J.N(J.Add(J.Get(SP_110, N.@base, ref S[638]), (Val)((J.N(J.Get(Cg_309, N.h, ref S[639])) * (1d - sstep_27(J.Gn(Cg_309, N.r, ref S[640]), (J.Gn(Cg_309, N.r, ref S[641]) + 0.25d), Lib.Hypot((x_306 - J.Xn(Cg_309, ref S[642])), (z_307 - J.Zn(Cg_309, ref S[643]))))))))));
}
public static Val swayH_113(double x_316, double z_317) { Val y_318 = J.Add(J.Get(SW_112, N.@base, ref S[644]), (Val)((((fbm_25(((x_316 * 0.05d) + 11d), ((z_317 * 0.05d) + 3d)) - 0.5d) * 2d) * (1d - sstep_27(34d, 42d, Lib.Hypot(x_316, z_317))))));
{ Arr t20 = (kept352 ??= J.It(J.A(J.A((-6d), 8d, 0.6d), J.A(12d, 14d, 2.1d), J.A((-28d), (-4d), 1.2d), J.A(8d, (-26d), 2.6d), J.A(30d, 24d, 0.3d)))); for (int it20 = 0; it20 < t20.n; it20++) { Val rx_319 = J.At(t20.a[it20], 0d);
Val rz_320 = J.At(t20.a[it20], 1d);
Val ra_321 = J.At(t20.a[it20], 2d);
{ double dx_322 = (x_316 - J.N(rx_319));
double dz_323 = (z_317 - J.N(rz_320));
double along_324 = ((dx_322 * Lib.Cos(J.N(ra_321))) + (dz_323 * Lib.Sin(J.N(ra_321))));
double across_325 = (((-dx_322) * Lib.Sin(J.N(ra_321))) + (dz_323 * Lib.Cos(J.N(ra_321))));
_ = (y_318 = J.Add(y_318, (Val)(((0.7d * (1d - sstep_27(0.4d, 1.4d, Math.Abs(across_325)))) * (1d - sstep_27(4d, 9d, Math.Abs(along_324)))))));
} } }
{ Arr t21 = J.It(J.Get(SW_112, N.flat, ref S[645])); for (int it21 = 0; it21 < t21.n; it21++) { Val fx_326 = J.At(t21.a[it21], 0d);
Val fz_327 = J.At(t21.a[it21], 1d);
Val fr_328 = J.At(t21.a[it21], 2d);
{ _ = (y_318 = J.Add(y_318, (Val)(((J.N(J.Get(SW_112, N.@base, ref S[646])) - J.N(y_318)) * (1d - sstep_27((J.N(fr_328) * 0.7d), J.N(fr_328), Lib.Hypot((x_316 - J.N(fx_326)), (z_317 - J.N(fz_327)))))))));
} } }
return y_318;
}
public static double trunH_114(double x_329, double z_330) { Val M_331 = J.Get(TR_95, N.mesa, ref S[647]);
Val D_332 = J.Get(TR_95, N.depot, ref S[648]);
double dm_333 = Lib.Hypot((x_329 - J.Xn(M_331, ref S[649])), (z_330 - J.Zn(M_331, ref S[650])));
double dd_334 = Lib.Hypot((x_329 - J.Xn(D_332, ref S[651])), (z_330 - J.Zn(D_332, ref S[652])));
Val y_335 = J.Add(J.Get(TR_95, N.@base, ref S[653]), (Val)(((((fbm_25(((x_329 * 0.04d) + 31d), ((z_330 * 0.04d) + 7d)) - 0.5d) * 1.1d) * (1d - sstep_27(34d, 42d, Lib.Hypot(x_329, z_330)))) * sstep_27((J.Gn(M_331, N.r, ref S[654]) + 1d), (J.Gn(M_331, N.r, ref S[655]) + 4d), dm_333))));
_ = (y_335 = J.Add(y_335, (Val)((J.N(J.Get(D_332, N.h, ref S[656])) * (1d - sstep_27(J.Gn(D_332, N.r0, ref S[657]), J.N(J.Get(D_332, N.r1, ref S[658])), dd_334))))));
return Lib.Max(J.N(y_335), (J.N(J.Get(M_331, N.h, ref S[659])) * (1d - sstep_27(J.Gn(M_331, N.r, ref S[660]), (J.Gn(M_331, N.r, ref S[661]) + 0.3d), dm_333))));
}
public static Val weirH_115(double x_336, double z_337) { double d_338 = Lib.Hypot((x_336 - J.Xn(J.Get(WF_92, N.c, ref S[662]), ref S[663])), (z_337 - J.Zn(J.Get(WF_92, N.c, ref S[664]), ref S[665])));
Val y_339 = J.Add(J.Get(WF_92, N.@base, ref S[666]), (Val)(((((fbm_25(((x_336 * 0.06d) + 3d), ((z_337 * 0.06d) + 9d)) - 0.5d) * 1.4d) * sstep_27((J.Gn(J.Get(WF_92, N.t1, ref S[667]), N.r, ref S[668]) + 2d), (J.Gn(J.Get(WF_92, N.t1, ref S[669]), N.r, ref S[670]) + 6d), d_338)) * (1d - sstep_27(36d, 42d, Lib.Hypot(x_336, z_337))))));
_ = (y_339 = J.Add(y_339, (Val)(((J.N(J.Get(J.Get(WF_92, N.t1, ref S[671]), N.h, ref S[672])) - J.N(J.Get(WF_92, N.@base, ref S[673]))) * (1d - sstep_27(J.Gn(J.Get(WF_92, N.t1, ref S[674]), N.r, ref S[675]), (J.Gn(J.Get(WF_92, N.t1, ref S[676]), N.r, ref S[677]) + 0.8d), d_338))))));
_ = (y_339 = J.Add(y_339, (Val)(((J.N(J.Get(J.Get(WF_92, N.sum, ref S[678]), N.h, ref S[679])) - J.N(J.Get(J.Get(WF_92, N.t1, ref S[680]), N.h, ref S[681]))) * (1d - sstep_27(J.Gn(J.Get(WF_92, N.sum, ref S[682]), N.r, ref S[683]), (J.Gn(J.Get(WF_92, N.sum, ref S[684]), N.r, ref S[685]) + 0.8d), d_338))))));
return y_339;
}
public static Val tindH_116(double x_340, double z_341) { Val y_342 = J.Add(J.Get(TF_91, N.@base, ref S[686]), (Val)(((((fbm_25(((x_340 * 0.05d) + 7d), ((z_341 * 0.05d) + 2d)) - 0.5d) * 2.4d) * sstep_27(5d, 12d, Lib.Hypot((x_340 - J.Xn(J.Get(TF_91, N.heart, ref S[687]), ref S[688])), (z_341 - J.Zn(J.Get(TF_91, N.heart, ref S[689]), ref S[690]))))) * (1d - sstep_27(34d, 42d, Lib.Hypot(x_340, z_341))))));
_ = (y_342 = J.Add(y_342, (Val)((J.N(J.Get(J.Get(TF_91, N.mesa, ref S[691]), N.h, ref S[692])) * (1d - sstep_27(J.Gn(J.Get(TF_91, N.mesa, ref S[693]), N.r, ref S[694]), (J.Gn(J.Get(TF_91, N.mesa, ref S[695]), N.r, ref S[696]) + 1.2d), Lib.Hypot((x_340 - J.Xn(J.Get(TF_91, N.mesa, ref S[697]), ref S[698])), (z_341 - J.Zn(J.Get(TF_91, N.mesa, ref S[699]), ref S[700])))))))));
return y_342;
}
public static double wickField_118(double x_343, double z_344) { double k_345 = 0d;
{ Arr t22 = J.It(J.Get(WICK_117, N.fields, ref S[701])); for (int it22 = 0; it22 < t22.n; it22++) { Val cx_346 = J.At(t22.a[it22], 0d);
Val cz_347 = J.At(t22.a[it22], 1d);
Val a_348 = J.At(t22.a[it22], 2d);
Val b_349 = J.At(t22.a[it22], 3d);
Val r_350 = J.At(t22.a[it22], 4d);
{ double dx_351 = (x_343 - J.N(cx_346));
double dz_352 = (z_344 - J.N(cz_347));
double u_353 = (((dx_351 * Lib.Cos(J.N(r_350))) + (dz_352 * Lib.Sin(J.N(r_350)))) / J.N(a_348));
double w_354 = (((dz_352 * Lib.Cos(J.N(r_350))) - (dx_351 * Lib.Sin(J.N(r_350)))) / J.N(b_349));
_ = (k_345 = Lib.Max(k_345, (1d - sstep_27(0.86d, 1.02d, Lib.Max(Math.Abs(u_353), Math.Abs(w_354))))));
} } }
return k_345;
}
public static double wickH_119(Val x_355, Val z_356) { double d_357 = Lib.Hypot((J.N(x_355) - J.Xn(J.Get(WICK_117, N.square, ref S[702]), ref S[703])), (J.N(z_356) - J.Zn(J.Get(WICK_117, N.square, ref S[704]), ref S[705])));
Val b_358 = J.Get(WICK_117, N.bluff, ref S[706]);
Val m_359 = J.Get(WICK_117, N.mill, ref S[707]);
double flat_360 = (sstep_27(26d, 46d, d_357) * sstep_27((J.Gn(b_358, N.r, ref S[708]) + 1d), (J.Gn(b_358, N.r, ref S[709]) + 16d), Lib.Hypot((J.N(x_355) - J.Xn(b_358, ref S[710])), (J.N(z_356) - J.Zn(b_358, ref S[711])))));
return ((((((((fbm_25(((J.N(x_355) * 0.035d) + 21d), ((J.N(z_356) * 0.035d) + 9d)) - 0.5d) * 9d) * flat_360) + (15d * g_26((J.N(x_355) - J.Xn(m_359, ref S[712])), (J.N(z_356) - J.Zn(m_359, ref S[713])), 17d))) + (J.N(J.Get(b_358, N.h, ref S[714])) * (1d - sstep_27(J.Gn(b_358, N.r, ref S[715]), (J.Gn(b_358, N.r, ref S[716]) + 5d), (Lib.Hypot((J.N(x_355) - J.Xn(b_358, ref S[717])), (J.N(z_356) - J.Zn(b_358, ref S[718]))) + ((fbm_25((J.N(x_355) * 0.12d), (J.N(z_356) * 0.12d)) - 0.5d) * 5d)))))) + (7d * g_26(J.N(J.Add(x_355, (Val)(66d))), (J.N(z_356) - 58d), 14d))) + (5d * g_26((J.N(x_355) - 66d), (J.N(z_356) - 52d), 12d))) - (4d * g_26((J.N(x_355) - 20d), J.N(J.Add(z_356, (Val)(58d))), 9d)));
}
public static double reedH_121(Val x_361, Val z_362) { double d_363 = Lib.Hypot(J.N(x_361), J.N(z_362));
double n_364 = (fbm_25(((J.N(x_361) * 0.09d) + 3d), ((J.N(z_362) * 0.09d) + 8d)) - 0.5d);
double y_365 = (((-6d) + (n_364 * 2.4d)) + ((8d + (n_364 * 5d)) * sstep_27(133d, 143d, d_363)));
{ Arr t23 = J.It((Val)J.A0().Add(J.A(J.X(J.Get(REED_120, N.harbour, ref S[719]), ref S[720]), J.Z(J.Get(REED_120, N.harbour, ref S[721]), ref S[722]), J.Get(J.Get(REED_120, N.harbour, ref S[723]), N.r, ref S[724]), J.Get(J.Get(REED_120, N.harbour, ref S[725]), N.h, ref S[726]))).Add(J.A(J.X(J.Get(REED_120, N.lamp, ref S[727]), ref S[728]), J.Z(J.Get(REED_120, N.lamp, ref S[729]), ref S[730]), J.Get(J.Get(REED_120, N.lamp, ref S[731]), N.r, ref S[732]), J.Get(J.Get(REED_120, N.lamp, ref S[733]), N.h, ref S[734]))).AddAll(J.Get(REED_120, N.shoals, ref S[735]))); for (int it23 = 0; it23 < t23.n; it23++) { Val cx_366 = J.At(t23.a[it23], 0d);
Val cz_367 = J.At(t23.a[it23], 1d);
Val r_368 = J.At(t23.a[it23], 2d);
Val h_369 = J.At(t23.a[it23], 3d);
{ double e_370 = (Lib.Hypot((J.N(x_361) - J.N(cx_366)), (J.N(z_362) - J.N(cz_367))) + (n_364 * 5d));
if ((e_370 > (J.N(r_368) * 1.4d))) { continue;
}
double k_371 = (1d - sstep_27((J.N(r_368) * 0.62d), (J.N(r_368) * 1.3d), e_370));
_ = (y_365 = Lib.Max(y_365, (y_365 + ((J.N(J.Add(h_369, (Val)((n_364 * ((J.N(r_368) > 20d) ? 0.6d : 1.6d))))) - y_365) * k_371))));
} } }
return y_365;
}
public static double downH_123(Val x_372, Val z_373) { double d_374 = Lib.Hypot(J.N(x_372), J.N(z_373));
double hx_375 = (J.N(x_372) - J.Xn(J.Get(DOWN_122, N.horn, ref S[736]), ref S[737]));
double hz_376 = (J.N(z_373) - J.Zn(J.Get(DOWN_122, N.horn, ref S[738]), ref S[739]));
double y_377 = (((13d + (6.2d * Lib.Sin(((J.N(x_372) * 0.084d) + (0.7d * Lib.Sin((J.N(z_373) * 0.031d))))))) + (4.6d * Lib.Sin((((J.N(z_373) * 0.078d) + 1.2d) + (0.6d * Lib.Sin((J.N(x_372) * 0.027d))))))) + (14d * Math.Exp(((-((hx_375 * hx_375) + (hz_376 * hz_376))) / 1100d))));
_ = (y_377 += ((8d - y_377) * sstep_27(138d, 156d, d_374)));
double k_378 = (1d - sstep_27((J.Gn(J.Get(DOWN_122, N.hark, ref S[740]), N.r, ref S[741]) * 0.8d), (J.Gn(J.Get(DOWN_122, N.hark, ref S[742]), N.r, ref S[743]) * 1.9d), Lib.Hypot((J.N(x_372) - J.Xn(J.Get(DOWN_122, N.hark, ref S[744]), ref S[745])), (J.N(z_373) - J.Zn(J.Get(DOWN_122, N.hark, ref S[746]), ref S[747])))));
return (y_377 + ((9d - y_377) * k_378));
}
public static double hollH_125(Val x_379, Val z_380) { double d_381 = Lib.Hypot(J.N(x_379), J.N(z_380));
double n_382 = (fbm_25(((J.N(x_379) * 0.05d) + 11d), ((J.N(z_380) * 0.05d) + 4d)) - 0.5d);
double y_383 = ((n_382 * 2d) + ((7.4d + (n_382 * 3d)) * sstep_27(66d, 88d, d_381)));
{ Arr t24 = J.It((Val)J.A0().Add(J.A(J.X(J.Get(HOLL_124, N.well, ref S[748]), ref S[749]), J.Z(J.Get(HOLL_124, N.well, ref S[750]), ref S[751]), J.Get(J.Get(HOLL_124, N.well, ref S[752]), N.r, ref S[753]), J.Get(J.Get(HOLL_124, N.well, ref S[754]), N.h, ref S[755]))).Add(J.A(J.X(J.Get(HOLL_124, N.street, ref S[756]), ref S[757]), J.Z(J.Get(HOLL_124, N.street, ref S[758]), ref S[759]), J.Get(J.Get(HOLL_124, N.street, ref S[760]), N.r, ref S[761]), J.Get(J.Get(HOLL_124, N.street, ref S[762]), N.h, ref S[763]))).AddAll(J.Get(HOLL_124, N.dry, ref S[764]))); for (int it24 = 0; it24 < t24.n; it24++) { Val cx_384 = J.At(t24.a[it24], 0d);
Val cz_385 = J.At(t24.a[it24], 1d);
Val r_386 = J.At(t24.a[it24], 2d);
Val h_387 = J.At(t24.a[it24], 3d);
{ double k_388 = (1d - sstep_27((J.N(r_386) * 0.75d), (J.N(r_386) * 1.5d), Lib.Hypot((J.N(x_379) - J.N(cx_384)), (J.N(z_380) - J.N(cz_385)))));
_ = (y_383 += ((J.N(h_387) - y_383) * k_388));
} } }
return y_383;
}
public static double fairH_127(Val x_389, Val z_390) { double d_391 = Lib.Hypot(J.N(x_389), J.N(z_390));
return (2.5d + (((fbm_25(((J.N(x_389) * 0.04d) + 2d), ((J.N(z_390) * 0.04d) + 7d)) - 0.5d) * 3d) * sstep_27(48d, 84d, d_391)));
}
public static Val LEVEL_OF_133(Val id_608) { Val r_609 = J.GetK(REGION_132, id_608);
return (J.Eq(r_609, (Val)("arena")) ? (Val)("hush") : r_609);
}
public static Val levelSees_135(Val level_611) { Val r_612 = J.M(ROADS_129, N.find, ref S[765], J.F1((_138, x_613) => (Val)(J.Eq((Val)(("road-" + J.S(J.Get(x_613, N.to, ref S[766])))), level_611))));
if (J.T(r_612)) { return Lib.New_Set(J.A(level_611, J.Get(r_612, N.from, ref S[767]), J.Get(r_612, N.to, ref S[768])));
}
return Lib.New_Set((Val)J.A0().Add(level_611).AddAll(J.M(J.M(ROADS_129, N.filter, ref S[769], J.F1((_139, x_614) => (Val)((J.Eq(J.Get(x_614, N.from, ref S[770]), level_611) || J.Eq(J.Get(x_614, N.to, ref S[771]), level_611))))), N.map, ref S[772], J.F1((_140, x_615) => (Val)(("road-" + J.S(J.Get(x_615, N.to, ref S[773]))))))));
}
public static Val levelAt_136(double x_616, double z_617, double margin_618) { double best_619 = 1000000000d;
Val id_620 = Val.Null;
{ Arr t26 = J.It(ISLANDS_128); for (int it26 = 0; it26 < t26.n; it26++) { Val isl_621 = t26.a[it26];
{ double d_622 = (Lib.Hypot((x_616 - J.Gn(isl_621, N.cx, ref S[774])), (z_617 - J.N(J.Get(isl_621, N.cz, ref S[775])))) - (J.N(J.Get(isl_621, N.R, ref S[776])) * J.N((J.T(out Val t27, J.Get(isl_621, N.S, ref S[777])) ? t27 : (Val)(1d)))));
if ((d_622 < best_619)) { _ = (best_619 = d_622);
_ = (id_620 = J.Get(isl_621, N.id, ref S[778]));
}
} } }
return ((best_619 < margin_618) ? LEVEL_OF_133(id_620) : Val.Null);
}
public static Val regionAt_137(double x_623, double z_624, Val p142_2) { Val yRef_625 = J.Def(p142_2) ? p142_2 : (Val)(1000000000d);
double best_626 = (-double.PositiveInfinity);
Val id_627 = Val.Null;
{ Arr t28 = J.It(nearIsles_144(x_623, z_624)); for (int it28 = 0; it28 < t28.n; it28++) { Val isl_628 = t28.a[it28];
{ Val S_629 = (J.T(out Val t29, J.Get(isl_628, N.S, ref S[779])) ? t29 : (Val)(1d));
double lx_630 = ((x_623 - J.Gn(isl_628, N.cx, ref S[780])) / J.N(S_629));
double lz_631 = ((z_624 - J.N(J.Get(isl_628, N.cz, ref S[781]))) / J.N(S_629));
double r2_632 = ((lx_630 * lx_630) + (lz_631 * lz_631));
if (((r2_632 > ((J.N(J.Get(isl_628, N.R, ref S[784])) * J.N(J.Get(isl_628, N.R, ref S[785]))) * 1.5d)) || (Math.Sqrt(r2_632) > edgeR_139(isl_628, Lib.Atan2(lz_631, lx_630))))) { continue;
}
double y_633 = (J.Gn(isl_628, N.cy, ref S[786]) + localH_140(isl_628, lx_630, lz_631));
if (((y_633 <= J.N(J.Add(J.Add(yRef_625, (Val)(0.7d)), (Val)(((J.N(J.Get(isl_628, N.R, ref S[790])) < 10d) ? 1.2d : 4d))))) && (y_633 > best_626))) { _ = (best_626 = y_633);
_ = (id_627 = J.Get(isl_628, N.id, ref S[791]));
}
} } }
return (J.T(out Val t30, id_627) ? J.GetK(REGION_132, id_627) : t30);
}
public static Val surfaceAt_138(Val x_634, Val z_635) { double best_636 = (-double.PositiveInfinity);
Val id_637 = Val.Null;
{ Arr t31 = J.It(nearIsles_144(J.N(x_634), J.N(z_635))); for (int it31 = 0; it31 < t31.n; it31++) { Val isl_638 = t31.a[it31];
{ if (!J.T(J.GetK(REGION_132, J.Get(isl_638, N.id, ref S[792])))) { continue;
}
Val S_639 = (J.T(out Val t32, J.Get(isl_638, N.S, ref S[793])) ? t32 : (Val)(1d));
double lx_640 = ((J.N(x_634) - J.Gn(isl_638, N.cx, ref S[794])) / J.N(S_639));
double lz_641 = ((J.N(z_635) - J.N(J.Get(isl_638, N.cz, ref S[795]))) / J.N(S_639));
double r2_642 = ((lx_640 * lx_640) + (lz_641 * lz_641));
if (((r2_642 > ((J.N(J.Get(isl_638, N.R, ref S[798])) * J.N(J.Get(isl_638, N.R, ref S[799]))) * 1.5d)) || (Math.Sqrt(r2_642) > edgeR_139(isl_638, Lib.Atan2(lz_641, lx_640))))) { continue;
}
double y_643 = (J.Gn(isl_638, N.cy, ref S[800]) + localH_140(isl_638, lx_640, lz_641));
if ((y_643 > best_636)) { _ = (best_636 = y_643);
_ = (id_637 = J.Get(isl_638, N.id, ref S[801]));
}
} } }
return (J.T(out Val t33, id_637) ? J.O(L65, best_636, id_637, J.GetK(REGION_132, id_637)) : t33);
}
public static double edgeR_139(Val isl_644, double ang_645) { double s_646 = (J.N(J.Get(isl_644, N.seed, ref S[802])) * 1.7d);
return (J.N(J.Get(isl_644, N.R, ref S[803])) * (((1d + (J.N(J.Get(isl_644, N.wob, ref S[804])) * Lib.Sin(((3d * ang_645) + s_646)))) + ((J.N(J.Get(isl_644, N.wob, ref S[805])) * 0.6d) * Lib.Sin(((5d * ang_645) + (s_646 * 2.3d))))) + ((J.N(J.Get(isl_644, N.wob, ref S[806])) * 0.4d) * Lib.Sin(((9d * ang_645) + (s_646 * 4.1d))))));
}
public static double localH_140(Val isl_647, double lx_648, double lz_649) { double r_650 = Lib.Hypot(lx_648, lz_649);
double R_651 = edgeR_139(isl_647, Lib.Atan2(lz_649, lx_648));
return (J.N(J.M(isl_647, N.h, ref S[807], lx_648, lz_649)) - (1.1d * sstep_27(0.86d, 1d, (r_650 / R_651))));
}
public static Val nearIsles_144(double x_652, double z_653) { if ((!J.T(near_143) || !J.Eq(J.Get(near_143, N.n, ref S[808]), (Val)(J.Len(ISLANDS_128))))) { _ = (near_143 = Lib.New_Map());
_ = J.Set(near_143, N.n, ref S[809], J.Len(ISLANDS_128));
{ Arr t35 = J.It((Val)J.A0().AddAll(ISLANDS_128).AddAll(SCENERY_130)); for (int it35 = 0; it35 < t35.n; it35++) { Val isl_654 = t35.a[it35];
{ double r_655 = ((J.N(J.Get(isl_654, N.R, ref S[810])) * J.N((J.T(out Val t36, J.Get(isl_654, N.S, ref S[811])) ? t36 : (Val)(1d)))) * 1.23d);
double f_656(Val v_657) => Math.Floor((J.N(v_657) / CELL_141));
{ double i_658 = f_656((Val)((J.Gn(isl_654, N.cx, ref S[812]) - r_655)));
for (; (i_658 <= f_656((Val)((J.Gn(isl_654, N.cx, ref S[814]) + r_655)))); i_658++) { { { double j_659 = f_656((Val)((J.N(J.Get(isl_654, N.cz, ref S[815])) - r_655)));
for (; (j_659 <= f_656(J.Add(J.Get(isl_654, N.cz, ref S[817]), (Val)(r_655)))); j_659++) { { double k_660 = ((i_658 * 100003d) + j_659);
if (J.T(J.M(near_143, N.has, ref S[818], k_660))) { _ = J.M(J.M(near_143, N.get, ref S[819], k_660), N.push, ref S[820], isl_654);
} else { _ = J.M(near_143, N.set, ref S[821], k_660, J.A(isl_654));
}
} } }
} } }
} } }
}
return (J.T(out Val t37, J.M(near_143, N.get, ref S[822], ((Math.Floor((x_652 / CELL_141)) * 100003d) + Math.Floor((z_653 / CELL_141))))) ? t37 : NONE_142);
}
public static double groundAt_145(double x_661, double z_662, double yRef_663) { double best_664 = (-double.PositiveInfinity);
{ Arr t38 = J.It(nearIsles_144(x_661, z_662)); for (int it38 = 0; it38 < t38.n; it38++) { Val isl_665 = t38.a[it38];
{ Val S_666 = (J.T(out Val t39, J.Get(isl_665, N.S, ref S[823])) ? t39 : (Val)(1d));
double lx_667 = ((x_661 - J.Gn(isl_665, N.cx, ref S[824])) / J.N(S_666));
double lz_668 = ((z_662 - J.N(J.Get(isl_665, N.cz, ref S[825]))) / J.N(S_666));
double r2_669 = ((lx_667 * lx_667) + (lz_668 * lz_668));
if ((r2_669 > ((J.N(J.Get(isl_665, N.R, ref S[828])) * J.N(J.Get(isl_665, N.R, ref S[829]))) * 1.5d))) { continue;
}
if ((Math.Sqrt(r2_669) > edgeR_139(isl_665, Lib.Atan2(lz_668, lx_667)))) { continue;
}
double y_670 = (J.Gn(isl_665, N.cy, ref S[830]) + localH_140(isl_665, lx_667, lz_668));
{ Arr t40 = J.It(WATERS_87); for (int it40 = 0; it40 < t40.n; it40++) { Val w_671 = t40.a[it40];
{ if (J.Eq(J.Get(w_671, N.island, ref S[831]), J.Get(isl_665, N.id, ref S[832]))) { double wy_672 = (J.N(J.Add(J.Get(isl_665, N.cy, ref S[833]), J.Get(w_671, N.level, ref S[834]))) - 0.75d);
if ((y_670 < wy_672)) { _ = (y_670 = wy_672);
}
}
} } }
if (((y_670 <= ((yRef_663 + 0.7d) + ((J.N(J.Get(isl_665, N.R, ref S[838])) < 10d) ? 1.2d : 4d))) && (y_670 > best_664))) { _ = (best_664 = y_670);
}
} } }
return best_664;
}
public static Val lakeAt_146(double x_673, double z_674, bool full_675) { { Arr t41 = J.It(WATERS_87); for (int it41 = 0; it41 < t41.n; it41++) { Val w_676 = t41.a[it41];
{ Val m_677 = J.GetK(byId_131, J.Get(w_676, N.island, ref S[839]));
Val S_678 = (J.T(out Val t42, J.Get(m_677, N.S, ref S[840])) ? t42 : (Val)(1d));
double lx_679 = ((x_673 - J.Gn(m_677, N.cx, ref S[841])) / J.N(S_678));
double lz_680 = ((z_674 - J.N(J.Get(m_677, N.cz, ref S[842]))) / J.N(S_678));
double dx_681 = (lx_679 - J.Gn(w_676, N.lx, ref S[843]));
double dz_682 = (lz_680 - J.N(J.Get(w_676, N.lz, ref S[844])));
if ((((dx_681 * dx_681) + (dz_682 * dz_682)) >= (J.Gn(w_676, N.r, ref S[847]) * J.Gn(w_676, N.r, ref S[848])))) { continue;
}
Val y_683 = J.Add(J.Get(m_677, N.cy, ref S[849]), (full_675 ? (J.NN(out Val t43, J.Get(w_676, N.full, ref S[850])) ? t43 : J.Get(w_676, N.level, ref S[851])) : J.Get(w_676, N.level, ref S[852])));
double depth_684 = ((J.N(y_683) - J.Gn(m_677, N.cy, ref S[853])) - localH_140(m_677, lx_679, lz_680));
if ((depth_684 > 0d)) { return J.O(L66, y_683, depth_684, (J.Gn(m_677, N.cx, ref S[854]) + (J.Gn(w_676, N.lx, ref S[855]) * J.N(S_678))), J.Add(J.Get(m_677, N.cz, ref S[856]), (Val)((J.N(J.Get(w_676, N.lz, ref S[857])) * J.N(S_678)))));
}
} } }
return Val.Null;
}
public static bool inWater_147(double x_685, double z_686, double y_687) { { Arr t44 = J.It(WATERS_87); for (int it44 = 0; it44 < t44.n; it44++) { Val w_688 = t44.a[it44];
{ Val m_689 = J.GetK(byId_131, J.Get(w_688, N.island, ref S[858]));
Val S_690 = (J.T(out Val t45, J.Get(m_689, N.S, ref S[859])) ? t45 : (Val)(1d));
double lx_691 = (((x_685 - J.Gn(m_689, N.cx, ref S[860])) / J.N(S_690)) - J.Gn(w_688, N.lx, ref S[861]));
double lz_692 = (((z_686 - J.N(J.Get(m_689, N.cz, ref S[862]))) / J.N(S_690)) - J.N(J.Get(w_688, N.lz, ref S[863])));
if ((((((lx_691 * lx_691) + (lz_692 * lz_692)) < (J.Gn(w_688, N.r, ref S[866]) * J.Gn(w_688, N.r, ref S[867]))) && (y_687 < J.N(J.Add(J.Add(J.Get(m_689, N.cy, ref S[870]), J.Get(w_688, N.level, ref S[871])), (Val)(0.1d))))) && ((J.Gn(m_689, N.cy, ref S[877]) + localH_140(m_689, ((x_685 - J.Gn(m_689, N.cx, ref S[878])) / J.N(S_690)), ((z_686 - J.N(J.Get(m_689, N.cz, ref S[879]))) / J.N(S_690)))) < J.N(J.Add(J.Get(m_689, N.cy, ref S[880]), J.Get(w_688, N.level, ref S[881])))))) { return true;
}
} } }
return false;
}
public static Val P_148(Val id_693, double lx_694, double lz_695, double up_696) { Val i_697 = J.GetK(byId_131, id_693);
Val S_698 = (J.T(out Val t46, J.Get(i_697, N.S, ref S[882])) ? t46 : (Val)(1d));
return (Val)new Three.Vector3((J.Gn(i_697, N.cx, ref S[883]) + (lx_694 * J.N(S_698))), ((J.Gn(i_697, N.cy, ref S[884]) + localH_140(i_697, lx_694, lz_695)) + up_696), J.Add(J.Get(i_697, N.cz, ref S[885]), (Val)((lz_695 * J.N(S_698)))));
}
public static Val PW_149(string id_699, double wx_700, double wz_701, double up_702) { Val S_703 = (J.T(out Val t47, J.Get(J.GetK(byId_131, id_699), N.S, ref S[886])) ? t47 : (Val)(1d));
return P_148((Val)(id_699), (wx_700 / J.N(S_703)), (wz_701 / J.N(S_703)), up_702);
}
public static Val PA_150(string id_704, double ax_705, double az_706, double dx_707, double dz_708, double up_709) { Val S_710 = (J.T(out Val t48, J.Get(J.GetK(byId_131, id_704), N.S, ref S[887])) ? t48 : (Val)(1d));
return P_148((Val)(id_704), (ax_705 + (dx_707 / J.N(S_710))), (az_706 + (dz_708 / J.N(S_710))), up_709);
}
public static Val islandScale_151(string id_711) { return (J.T(out Val t49, J.Get(J.GetK(byId_131, id_711), N.S, ref S[888])) ? t49 : (Val)(1d));
}
public static double distToEdge_152(double x_712, double z_713) { double best_714 = (-1000000000d);
{ Arr t50 = J.It(ISLANDS_128); for (int it50 = 0; it50 < t50.n; it50++) { Val isl_715 = t50.a[it50];
{ Val S_716 = (J.T(out Val t51, J.Get(isl_715, N.S, ref S[889])) ? t51 : (Val)(1d));
double lx_717 = ((x_712 - J.Gn(isl_715, N.cx, ref S[890])) / J.N(S_716));
double lz_718 = ((z_713 - J.N(J.Get(isl_715, N.cz, ref S[891]))) / J.N(S_716));
double d_719 = ((edgeR_139(isl_715, Lib.Atan2(lz_718, lx_717)) - Lib.Hypot(lx_717, lz_718)) * J.N(S_716));
if ((d_719 > best_714)) { _ = (best_714 = d_719);
}
} } }
return best_714;
}
public static double segDist_154(double x_720, double z_721, Val p_722, Val q_723) { double dx_724 = (J.Xn(q_723, ref S[892]) - J.Xn(p_722, ref S[893]));
double dz_725 = (J.Zn(q_723, ref S[894]) - J.Zn(p_722, ref S[895]));
double t_726 = Lib.Max(0d, Lib.Min(1d, ((((x_720 - J.Xn(p_722, ref S[896])) * dx_724) + ((z_721 - J.Zn(p_722, ref S[897])) * dz_725)) / ((dx_724 * dx_724) + (dz_725 * dz_725)))));
return Lib.Hypot(((x_720 - J.Xn(p_722, ref S[898])) - (dx_724 * t_726)), ((z_721 - J.Zn(p_722, ref S[899])) - (dz_725 * t_726)));
}
public static double rampAt_157(double x_727, double z_728, double yRef_729) { double best_730 = (-double.PositiveInfinity);
{ Arr t52 = J.It(ramps_156); for (int it52 = 0; it52 < t52.n; it52++) { Val r_731 = t52.a[it52];
{ double dx_732 = (J.Xn(J.Get(r_731, N.b, ref S[900]), ref S[901]) - J.Xn(J.Get(r_731, N.a, ref S[902]), ref S[903]));
double dz_733 = (J.Zn(J.Get(r_731, N.b, ref S[904]), ref S[905]) - J.Zn(J.Get(r_731, N.a, ref S[906]), ref S[907]));
double len2_734 = ((dx_732 * dx_732) + (dz_733 * dz_733));
double t_735 = ((((x_727 - J.Xn(J.Get(r_731, N.a, ref S[908]), ref S[909])) * dx_732) + ((z_728 - J.Zn(J.Get(r_731, N.a, ref S[910]), ref S[911])) * dz_733)) / len2_734);
if (((t_735 < (-0.02d)) || (t_735 > 1.02d))) { continue;
}
double px_736 = (J.Xn(J.Get(r_731, N.a, ref S[912]), ref S[913]) + (dx_732 * t_735));
double pz_737 = (J.Zn(J.Get(r_731, N.a, ref S[914]), ref S[915]) + (dz_733 * t_735));
if ((Lib.Hypot((x_727 - px_736), (z_728 - pz_737)) > J.N(J.Get(r_731, N.w, ref S[917])))) { continue;
}
double y_738 = (J.Yn(J.Get(r_731, N.a, ref S[918]), ref S[919]) + ((J.Yn(J.Get(r_731, N.b, ref S[920]), ref S[921]) - J.Yn(J.Get(r_731, N.a, ref S[922]), ref S[923])) * Lib.Min(1d, Lib.Max(0d, t_735))));
if (((y_738 <= (yRef_729 + 0.7d)) && (y_738 > best_730))) { _ = (best_730 = y_738);
}
} } }
return best_730;
}
public static Val C_158(double h_739) => (Val)new Three.Color(h_739);
public static double distToPaths_160(Val isl_740, double lx_741, double lz_742) { double best_743 = 1000000000d;
{ Arr t53 = J.It(J.Get(isl_740, N.paths, ref S[924])); for (int it53 = 0; it53 < t53.n; it53++) { Val p_744 = t53.a[it53];
{ { double i_745 = 0d;
for (; (i_745 < (J.Len(p_744) - 1d)); i_745++) { { Val ax_746 = J.At(J.At(p_744, i_745), 0d);
Val az_747 = J.At(J.At(p_744, i_745), 1d);
Val bx_748 = J.At(J.At(p_744, (i_745 + 1d)), 0d);
Val bz_749 = J.At(J.At(p_744, (i_745 + 1d)), 1d);
double dx_750 = (J.N(bx_748) - J.N(ax_746));
double dz_751 = (J.N(bz_749) - J.N(az_747));
double t_752 = Lib.Min(1d, Lib.Max(0d, ((((lx_741 - J.N(ax_746)) * dx_750) + ((lz_742 - J.N(az_747)) * dz_751)) / ((dx_750 * dx_750) + (dz_751 * dz_751)))));
double d_753 = Lib.Hypot(((lx_741 - J.N(ax_746)) - (dx_750 * t_752)), ((lz_742 - J.N(az_747)) - (dz_751 * t_752)));
if ((d_753 < best_743)) { _ = (best_743 = d_753);
}
} } }
} } }
return best_743;
}
public static Val surface_162(Val isl_754, double lx_755, double lz_756) { double n_757 = fbm_25(((lx_755 * 0.11d) + (J.N(J.Get(isl_754, N.seed, ref S[925])) * 9d)), (lz_756 * 0.11d));
double n2_758 = fbm_25((lx_755 * 0.5d), J.N(J.Add((Val)((lz_756 * 0.5d)), J.Get(isl_754, N.seed, ref S[926]))));
_ = J.M(J.M(J.M(tmpC_161, N.copy, ref S[927], J.Get(PAL_159, N.grassA, ref S[928])), N.lerp, ref S[929], J.Get(PAL_159, N.grassB, ref S[930]), sstep_27(0.35d, 0.7d, n_757)), N.lerp, ref S[931], J.Get(PAL_159, N.grassC, ref S[932]), (sstep_27(0.55d, 0.8d, n2_758) * 0.5d));
Val grow_759 = J.Get(isl_754, N.grass, ref S[933]);
double e_760 = 0.6d;
double sx_761 = (J.N(J.M(isl_754, N.h, ref S[934], (lx_755 + e_760), lz_756)) - J.N(J.M(isl_754, N.h, ref S[935], (lx_755 - e_760), lz_756)));
double sz_762 = (J.N(J.M(isl_754, N.h, ref S[936], lx_755, (lz_756 + e_760))) - J.N(J.M(isl_754, N.h, ref S[937], lx_755, (lz_756 - e_760))));
double slope_763 = (Lib.Hypot(sx_761, sz_762) / (2d * e_760));
double rocky_764 = sstep_27(0.62d, 0.9d, (slope_763 + ((n2_758 - 0.5d) * 0.3d)));
_ = J.M(tmpC_161, N.lerp, ref S[938], J.Get(PAL_159, N.rock, ref S[939]), rocky_764);
_ = (grow_759 = (J.N(grow_759) * (1d - rocky_764)));
double pd_765 = distToPaths_160(isl_754, lx_755, lz_756);
double pth_766 = (1d - sstep_27(1.1d, 2.3d, (pd_765 + ((n2_758 - 0.5d) * 1.2d))));
_ = J.M(tmpC_161, N.lerp, ref S[940], J.Get(PAL_159, N.path, ref S[941]), (pth_766 * 0.9d));
_ = (grow_759 = (J.N(grow_759) * (1d - sstep_27(0.2d, 0.6d, pth_766))));
if (J.Eq(J.Get(isl_754, N.id, ref S[942]), (Val)("main"))) { if ((!J.T(rocky_764) && (pth_766 < 0.5d))) { _ = J.M(tmpC_161, N.lerp, ref S[943], J.Get(PAL_159, N.autumnGrass, ref S[944]), (0.25d + (0.55d * sstep_27(0.4d, 0.68d, n_757))));
}
double d_767 = Lib.Hypot((lx_755 - J.Gn(POND_85, N.lx, ref S[945])), (lz_756 - J.N(J.Get(POND_85, N.lz, ref S[946]))));
double s_768 = (1d - sstep_27((J.Gn(POND_85, N.r, ref S[947]) - 1.5d), (J.Gn(POND_85, N.r, ref S[948]) + 2.2d), d_767));
_ = J.M(tmpC_161, N.lerp, ref S[949], J.Get(PAL_159, N.sand, ref S[950]), s_768);
_ = (grow_759 = (J.N(grow_759) * (1d - sstep_27(0.1d, 0.5d, s_768))));
double dais_769 = (1d - sstep_27(6.5d, 8d, Lib.Hypot(lx_755, lz_756)));
_ = J.M(tmpC_161, N.lerp, ref S[951], J.Get(PAL_159, N.rock, ref S[952]), (dais_769 * 0.85d));
_ = (grow_759 = (J.N(grow_759) * (1d - dais_769)));
}
if (J.Eq(J.Get(isl_754, N.id, ref S[953]), (Val)("wick"))) { if ((!J.T(rocky_764) && (pth_766 < 0.5d))) { _ = J.M(tmpC_161, N.lerp, ref S[954], J.Get(PAL_159, N.autumnGrass, ref S[955]), (0.38d + (0.4d * sstep_27(0.4d, 0.68d, n_757))));
}
double w_770 = ((wickField_118(lx_755, lz_756) * (1d - rocky_764)) * (1d - pth_766));
_ = J.M(tmpC_161, N.lerp, ref S[956], J.Get(PAL_159, N.wheat, ref S[957]), (w_770 * 0.95d));
}
if (J.Eq(J.Get(isl_754, N.id, ref S[958]), (Val)("down"))) { double t_771 = sstep_27(5d, 24d, localH_140(isl_754, lx_755, lz_756));
_ = J.M(tmpC_161, N.lerp, ref S[959], J.Get(PAL_159, N.mumClover, ref S[960]), (0.3d + (0.4d * t_771)));
if ((Lib.Hypot((lx_755 - J.Xn(J.Get(DOWN_122, N.torn, ref S[967]), ref S[968])), (lz_756 - J.Zn(J.Get(DOWN_122, N.torn, ref S[969]), ref S[970]))) < (J.Gn(J.Get(DOWN_122, N.torn, ref S[971]), N.r, ref S[972]) * (0.8d + (n2_758 * 0.3d))))) { _ = J.M(tmpC_161, N.lerp, ref S[973], J.Get(PAL_159, N.mumDark, ref S[974]), 0.55d);
_ = (grow_759 = (J.N(grow_759) * 0.25d));
}
}
if (J.Eq(J.Get(isl_754, N.id, ref S[975]), (Val)("holl"))) { _ = J.M(tmpC_161, N.lerp, ref S[976], J.Get(PAL_159, N.mumDark, ref S[977]), (0.16d + (0.22d * (1d - sstep_27(3d, 6d, localH_140(isl_754, lx_755, lz_756))))));
}
if (J.Eq(J.Get(isl_754, N.id, ref S[978]), (Val)("reed"))) { double wet_772 = (1d - sstep_27(0.5d, 1.7d, (localH_140(isl_754, lx_755, lz_756) + (n2_758 - 0.5d))));
_ = J.M(tmpC_161, N.lerp, ref S[979], J.Get(PAL_159, N.sand, ref S[980]), (wet_772 * (1d - (rocky_764 * 0.6d))));
_ = (grow_759 = (J.N(grow_759) * (1d - sstep_27(0.05d, 0.4d, wet_772))));
_ = J.M(tmpC_161, N.lerp, ref S[981], J.Get(PAL_159, N.reed, ref S[982]), (0.2d * (1d - wet_772)));
}
if (J.Eq(J.Get(isl_754, N.id, ref S[983]), (Val)("mist"))) { _ = J.M(tmpC_161, N.lerp, ref S[984], J.Get(PAL_159, N.reed, ref S[985]), 0.3d);
Val h_773 = J.M(isl_754, N.h, ref S[986], lx_755, lz_756);
double bed_774 = (1d - sstep_27((-1.7d), (-0.3d), J.N(h_773)));
_ = J.M(tmpC_161, N.lerp, ref S[987], J.Get(PAL_159, N.mud, ref S[988]), bed_774);
_ = (grow_759 = (J.N(grow_759) * (1d - sstep_27(0.05d, 0.4d, bed_774))));
double top_775 = (1d - sstep_27(2.4d, 3.6d, Lib.Hypot(lx_755, lz_756)));
_ = J.M(tmpC_161, N.lerp, ref S[989], J.Get(PAL_159, N.rock, ref S[990]), (top_775 * 0.85d));
_ = (grow_759 = (J.N(grow_759) * (1d - top_775)));
}
if (J.Eq(J.Get(isl_754, N.id, ref S[991]), (Val)("arena"))) { double ring_776 = (1d - sstep_27(0.6d, 1.4d, Math.Abs((Lib.Hypot(lx_755, lz_756) - 10.5d))));
_ = J.M(tmpC_161, N.lerp, ref S[992], J.Get(PAL_159, N.rock, ref S[993]), (0.55d + (ring_776 * 0.4d)));
_ = (grow_759 = (J.N(grow_759) * (0.35d * (1d - ring_776))));
}
if (!J.T(J.Get(isl_754, N.grass, ref S[994]))) { _ = J.M(J.M(tmpC_161, N.copy, ref S[995], J.Get(PAL_159, N.rock, ref S[996])), N.lerp, ref S[997], J.Get(PAL_159, N.grassC, ref S[998]), 0.35d);
}
if (J.Eq(J.Get(isl_754, N.pal, ref S[999]), (Val)("cinder"))) { _ = J.M(J.M(J.M(J.M(tmpC_161, N.copy, ref S[1000], J.Get(PAL_159, N.basalt, ref S[1001])), N.lerp, ref S[1002], J.Get(PAL_159, N.glass, ref S[1003]), (sstep_27(0.5d, 0.75d, n_757) * 0.8d)), N.lerp, ref S[1004], J.Get(PAL_159, N.basaltDark, ref S[1005]), (rocky_764 * 0.8d)), N.lerp, ref S[1006], J.Get(PAL_159, N.ash, ref S[1007]), (pth_766 * 0.85d));
double rise_777 = (1d - sstep_27(5d, 7.5d, Lib.Hypot(lx_755, lz_756)));
_ = J.M(tmpC_161, N.lerp, ref S[1008], J.Get(PAL_159, N.glass, ref S[1009]), (rise_777 * 0.6d));
_ = (grow_759 = (Val)(0d));
}
if (J.Eq(J.Get(isl_754, N.pal, ref S[1010]), (Val)("clock"))) { _ = J.M(J.M(J.M(J.M(J.M(tmpC_161, N.copy, ref S[1011], J.Get(PAL_159, N.moss, ref S[1012])), N.lerp, ref S[1013], J.Get(PAL_159, N.mossDark, ref S[1014]), (sstep_27(0.4d, 0.75d, n_757) * 0.8d)), N.lerp, ref S[1015], J.Get(PAL_159, N.bark, ref S[1016]), (rocky_764 * 0.9d)), N.lerp, ref S[1017], J.Get(PAL_159, N.bark, ref S[1018]), (pth_766 * 0.6d)), N.lerp, ref S[1019], J.Get(PAL_159, N.brass, ref S[1020]), ((pth_766 * sstep_27(0.6d, 0.8d, n2_758)) * 0.5d));
_ = (grow_759 = (Val)(((J.N(J.Get(isl_754, N.grass, ref S[1021])) * (1d - rocky_764)) * (1d - sstep_27(0.2d, 0.6d, pth_766)))));
}
if (J.Eq(J.Get(isl_754, N.pal, ref S[1022]), (Val)("tide"))) { Val hy_778 = J.M(isl_754, N.h, ref S[1023], lx_755, lz_756);
_ = J.M(J.M(J.M(J.M(J.M(tmpC_161, N.copy, ref S[1024], J.Get(PAL_159, N.sand, ref S[1025])), N.lerp, ref S[1026], J.Get(PAL_159, N.wetSand, ref S[1027]), (1d - sstep_27((J.N(J.Get(TSEA_71, N.high, ref S[1028])) - 0.2d), J.N(J.Add(J.Get(TSEA_71, N.high, ref S[1029]), (Val)(0.6d))), J.N(hy_778)))), N.lerp, ref S[1030], J.Get(PAL_159, N.seabed, ref S[1031]), (1d - sstep_27((J.N(J.Get(TSEA_71, N.low, ref S[1032])) - 0.6d), J.N(J.Add(J.Get(TSEA_71, N.low, ref S[1033]), (Val)(0.4d))), J.N(hy_778)))), N.lerp, ref S[1034], J.Get(PAL_159, N.weed, ref S[1035]), (((1d - sstep_27((J.N(J.Get(TSEA_71, N.low, ref S[1036])) - 0.6d), J.N(J.Get(TSEA_71, N.low, ref S[1037])), J.N(hy_778))) * sstep_27(0.55d, 0.75d, n_757)) * 0.7d)), N.lerp, ref S[1038], J.Get(PAL_159, N.shoreRock, ref S[1039]), Lib.Max(Lib.Max((rocky_764 * 0.9d), (sstep_27(2.6d, 3.4d, J.N(hy_778)) * sstep_27(30d, 33d, Lib.Hypot(lx_755, lz_756)))), sstep_27(3.2d, 4d, J.N(hy_778))));
_ = (grow_759 = (Val)(0d));
}
if (J.Eq(J.Get(isl_754, N.pal, ref S[1040]), (Val)("prism"))) { _ = J.M(J.M(J.M(J.M(tmpC_161, N.copy, ref S[1041], J.Get(PAL_159, N.amethyst, ref S[1042])), N.lerp, ref S[1043], J.Get(PAL_159, N.prismTeal, ref S[1044]), ((1d - sstep_27(0.3d, 0.55d, n_757)) * 0.5d)), N.lerp, ref S[1045], J.Get(PAL_159, N.amethystD, ref S[1046]), (rocky_764 * 0.9d)), N.lerp, ref S[1047], J.Get(PAL_159, N.amethyst, ref S[1048]), (pth_766 * 0.7d));
_ = (grow_759 = (Val)(0d));
}
if (J.Eq(J.Get(isl_754, N.pal, ref S[1049]), (Val)("roll"))) { _ = J.M(J.M(J.M(J.M(tmpC_161, N.copy, ref S[1050], J.Get(PAL_159, N.rollGrass, ref S[1051])), N.lerp, ref S[1052], J.Get(PAL_159, N.rollHeath, ref S[1053]), ((1d - sstep_27(0.3d, 0.55d, n_757)) * 0.5d)), N.lerp, ref S[1054], J.Get(PAL_159, N.rollRock, ref S[1055]), (rocky_764 * 0.9d)), N.lerp, ref S[1056], J.Get(PAL_159, N.rollRock, ref S[1057]), (pth_766 * 0.5d));
} else if (J.Eq(J.Get(isl_754, N.pal, ref S[1058]), (Val)("gliss"))) { _ = J.M(J.M(J.M(J.M(tmpC_161, N.copy, ref S[1059], J.Get(PAL_159, N.glissSnow, ref S[1060])), N.lerp, ref S[1061], J.Get(PAL_159, N.glissShade, ref S[1062]), (sstep_27(0.45d, 0.75d, n_757) * 0.6d)), N.lerp, ref S[1063], J.Get(PAL_159, N.glissRock, ref S[1064]), (rocky_764 * 0.9d)), N.lerp, ref S[1065], J.Get(PAL_159, N.glissShade, ref S[1066]), (pth_766 * 0.6d));
if (J.Eq(J.Get(isl_754, N.h, ref S[1067]), glissH_109_v)) { _ = J.M(tmpC_161, N.lerp, ref S[1068], J.Get(PAL_159, N.glissIce, ref S[1069]), (1d - sstep_27((-0.5d), 1.2d, glissMere_107((lx_755 * SC_28), (lz_756 * SC_28)))));
}
_ = (grow_759 = (Val)(0d));
} else if (J.Eq(J.Get(isl_754, N.pal, ref S[1070]), (Val)("mum"))) { _ = J.M(J.M(J.M(J.M(J.M(tmpC_161, N.copy, ref S[1071], J.Get(PAL_159, N.mumGrass, ref S[1072])), N.lerp, ref S[1073], J.Get(PAL_159, N.mumClover, ref S[1074]), ((1d - sstep_27(0.3d, 0.55d, n_757)) * 0.4d)), N.lerp, ref S[1075], J.Get(PAL_159, N.mumFlag, ref S[1076]), (rocky_764 * 0.95d)), N.lerp, ref S[1077], J.Get(PAL_159, N.mumFlag, ref S[1078]), (pth_766 * 0.6d)), N.lerp, ref S[1079], J.Get(PAL_159, N.mumClover, ref S[1080]), (J.T((J.NN(out Val t54, J.Get(isl_754, N.wet, ref S[1081])) ? J.CS(t54, isl_754, lx_755, lz_756) : default(Val))) ? 0.55d : 0d));
} else if (J.Eq(J.Get(isl_754, N.pal, ref S[1082]), (Val)("span"))) { _ = J.M(J.M(J.M(J.M(tmpC_161, N.copy, ref S[1083], J.Get(PAL_159, N.spanTurf, ref S[1084])), N.lerp, ref S[1085], J.Get(PAL_159, N.spanHeather, ref S[1086]), ((1d - sstep_27(0.3d, 0.55d, n_757)) * 0.45d)), N.lerp, ref S[1087], J.Get(PAL_159, N.spanStone, ref S[1088]), (rocky_764 * 0.95d)), N.lerp, ref S[1089], J.Get(PAL_159, N.spanStone, ref S[1090]), (pth_766 * 0.6d));
} else if (J.Eq(J.Get(isl_754, N.pal, ref S[1091]), (Val)("sway"))) { _ = J.M(J.M(J.M(J.M(tmpC_161, N.copy, ref S[1092], J.Get(PAL_159, N.swayMoss, ref S[1093])), N.lerp, ref S[1094], J.Get(PAL_159, N.swayLeaf, ref S[1095]), ((1d - sstep_27(0.3d, 0.55d, n_757)) * 0.4d)), N.lerp, ref S[1096], J.Get(PAL_159, N.swayLoam, ref S[1097]), (rocky_764 * 0.9d)), N.lerp, ref S[1098], J.Get(PAL_159, N.swayLoam, ref S[1099]), (pth_766 * 0.6d));
} else if (J.Eq(J.Get(isl_754, N.pal, ref S[1100]), (Val)("slip"))) { _ = J.M(J.M(J.M(J.M(tmpC_161, N.copy, ref S[1101], J.Get(PAL_159, N.slipGrass, ref S[1102])), N.lerp, ref S[1103], J.Get(PAL_159, N.slipOchre, ref S[1104]), ((1d - sstep_27(0.3d, 0.55d, n_757)) * 0.45d)), N.lerp, ref S[1105], J.Get(PAL_159, N.slipClay, ref S[1106]), (rocky_764 * 0.9d)), N.lerp, ref S[1107], J.Get(PAL_159, N.slipClay, ref S[1108]), (pth_766 * 0.6d));
} else if (J.Eq(J.Get(isl_754, N.pal, ref S[1109]), (Val)("lode"))) { _ = J.M(J.M(J.M(J.M(tmpC_161, N.copy, ref S[1110], J.Get(PAL_159, N.lodeHeath, ref S[1111])), N.lerp, ref S[1112], J.Get(PAL_159, N.lodeRust, ref S[1113]), ((1d - sstep_27(0.3d, 0.5d, n_757)) * 0.3d)), N.lerp, ref S[1114], J.Get(PAL_159, N.lodeSlate, ref S[1115]), (rocky_764 * 0.9d)), N.lerp, ref S[1116], J.Get(PAL_159, N.lodeSlate, ref S[1117]), (pth_766 * 0.5d));
} else if (J.Eq(J.Get(isl_754, N.pal, ref S[1118]), (Val)("trun"))) { _ = J.M(J.M(J.M(J.M(tmpC_161, N.copy, ref S[1119], J.Get(PAL_159, N.trunGrass, ref S[1120])), N.lerp, ref S[1121], J.Get(PAL_159, N.trunGravel, ref S[1122]), ((1d - sstep_27(0.3d, 0.55d, n_757)) * 0.5d)), N.lerp, ref S[1123], J.Get(PAL_159, N.trunRust, ref S[1124]), (rocky_764 * 0.85d)), N.lerp, ref S[1125], J.Get(PAL_159, N.trunGravel, ref S[1126]), (pth_766 * 0.6d));
} else if (J.Eq(J.Get(isl_754, N.pal, ref S[1127]), (Val)("wool"))) { _ = J.M(J.M(J.M(J.M(tmpC_161, N.copy, ref S[1128], J.Get(PAL_159, N.woolGrass, ref S[1129])), N.lerp, ref S[1130], J.Get(PAL_159, N.woolHeath, ref S[1131]), ((1d - sstep_27(0.28d, 0.5d, n_757)) * 0.55d)), N.lerp, ref S[1132], J.Get(PAL_159, N.woolStone, ref S[1133]), (rocky_764 * 0.9d)), N.lerp, ref S[1134], J.Get(PAL_159, N.woolStone, ref S[1135]), (pth_766 * 0.5d));
} else if (J.Eq(J.Get(isl_754, N.pal, ref S[1136]), (Val)("weir"))) { _ = J.M(J.M(J.M(J.M(tmpC_161, N.copy, ref S[1137], J.Get(PAL_159, N.weirGrass, ref S[1138])), N.lerp, ref S[1139], J.Get(PAL_159, N.weirMoss, ref S[1140]), ((1d - sstep_27(0.3d, 0.55d, n_757)) * 0.5d)), N.lerp, ref S[1141], J.Get(PAL_159, N.weirStone, ref S[1142]), (rocky_764 * 0.9d)), N.lerp, ref S[1143], J.Get(PAL_159, N.weirStone, ref S[1144]), (pth_766 * 0.5d));
} else if (J.Eq(J.Get(isl_754, N.pal, ref S[1145]), (Val)("tind"))) { _ = J.M(J.M(J.M(J.M(tmpC_161, N.copy, ref S[1146], J.Get(PAL_159, N.tindGrass, ref S[1147])), N.lerp, ref S[1148], J.Get(PAL_159, N.tindRust, ref S[1149]), ((1d - sstep_27(0.3d, 0.55d, n_757)) * 0.5d)), N.lerp, ref S[1150], J.Get(PAL_159, N.tindRock, ref S[1151]), (rocky_764 * 0.85d)), N.lerp, ref S[1152], J.Get(PAL_159, N.tindRock, ref S[1153]), (pth_766 * 0.5d));
} else if (J.Eq(J.Get(isl_754, N.pal, ref S[1154]), (Val)("year"))) { _ = J.M(J.M(J.M(J.M(tmpC_161, N.copy, ref S[1155], J.Get(PAL_159, N.yearGrass, ref S[1156])), N.lerp, ref S[1157], J.Get(PAL_159, N.yearMoss, ref S[1158]), ((1d - sstep_27(0.3d, 0.55d, n_757)) * 0.4d)), N.lerp, ref S[1159], J.Get(PAL_159, N.yearStone, ref S[1160]), (rocky_764 * 0.85d)), N.lerp, ref S[1161], J.Get(PAL_159, N.yearStone, ref S[1162]), (pth_766 * 0.5d));
} else if (J.Eq(J.Get(isl_754, N.pal, ref S[1163]), (Val)("ring"))) { _ = J.M(J.M(J.M(J.M(tmpC_161, N.copy, ref S[1164], J.Get(PAL_159, N.ringGrass, ref S[1165])), N.lerp, ref S[1166], J.Get(PAL_159, N.ringMoss, ref S[1167]), ((1d - sstep_27(0.3d, 0.55d, n_757)) * 0.45d)), N.lerp, ref S[1168], J.Get(PAL_159, N.ringStone, ref S[1169]), (rocky_764 * 0.85d)), N.lerp, ref S[1170], J.Get(PAL_159, N.ringStone, ref S[1171]), (pth_766 * 0.5d));
} else if (J.Eq(J.Get(isl_754, N.pal, ref S[1172]), (Val)("tee"))) { _ = J.M(J.M(J.M(J.M(tmpC_161, N.copy, ref S[1173], J.Get(PAL_159, N.teeGrass, ref S[1174])), N.lerp, ref S[1175], J.Get(PAL_159, N.teeGold, ref S[1176]), ((1d - sstep_27(0.3d, 0.55d, n_757)) * 0.55d)), N.lerp, ref S[1177], J.Get(PAL_159, N.teeClay, ref S[1178]), (rocky_764 * 0.85d)), N.lerp, ref S[1179], J.Get(PAL_159, N.teeClay, ref S[1180]), (pth_766 * 0.5d));
} else if (J.Eq(J.Get(isl_754, N.pal, ref S[1181]), (Val)("bub"))) { _ = J.M(J.M(J.M(J.M(tmpC_161, N.copy, ref S[1182], J.Get(PAL_159, N.bubSand, ref S[1183])), N.lerp, ref S[1184], J.Get(PAL_159, N.bubCoral, ref S[1185]), ((1d - sstep_27(0.3d, 0.5d, n_757)) * 0.35d)), N.lerp, ref S[1186], J.Get(PAL_159, N.bubTeal, ref S[1187]), (rocky_764 * 0.8d)), N.lerp, ref S[1188], J.Get(PAL_159, N.bubTeal, ref S[1189]), (pth_766 * 0.3d));
_ = (grow_759 = (Val)(0d));
} else if (J.Eq(J.Get(isl_754, N.pal, ref S[1190]), (Val)("cap"))) { _ = J.M(J.M(J.M(J.M(tmpC_161, N.copy, ref S[1191], J.Get(PAL_159, N.capMoss, ref S[1192])), N.lerp, ref S[1193], J.Get(PAL_159, N.capLilac, ref S[1194]), ((1d - sstep_27(0.3d, 0.5d, n_757)) * 0.45d)), N.lerp, ref S[1195], J.Get(PAL_159, N.capDark, ref S[1196]), (rocky_764 * 0.9d)), N.lerp, ref S[1197], J.Get(PAL_159, N.capDark, ref S[1198]), (pth_766 * 0.4d));
_ = (grow_759 = (Val)(((J.N(J.Get(isl_754, N.grass, ref S[1199])) * (1d - rocky_764)) * (1d - sstep_27(0.2d, 0.6d, pth_766)))));
}















if (J.Eq(J.Get(isl_754, N.pal, ref S[1200]), (Val)("echo"))) { _ = J.M(J.M(J.M(J.M(tmpC_161, N.copy, ref S[1201], J.Get(PAL_159, N.sage, ref S[1202])), N.lerp, ref S[1203], J.Get(PAL_159, N.mistStone, ref S[1204]), (sstep_27(0.5d, 0.8d, n_757) * 0.5d)), N.lerp, ref S[1205], J.Get(PAL_159, N.sageD, ref S[1206]), (rocky_764 * 0.9d)), N.lerp, ref S[1207], J.Get(PAL_159, N.mistStone, ref S[1208]), (pth_766 * 0.7d));
_ = (grow_759 = (Val)(((J.N(J.Get(isl_754, N.grass, ref S[1209])) * (1d - rocky_764)) * (1d - sstep_27(0.2d, 0.6d, pth_766)))));
}
if (J.Eq(J.Get(isl_754, N.pal, ref S[1210]), (Val)("storm"))) { _ = J.M(J.M(J.M(J.M(tmpC_161, N.copy, ref S[1211], J.Get(PAL_159, N.stormMoss, ref S[1212])), N.lerp, ref S[1213], J.Get(PAL_159, N.slate, ref S[1214]), (sstep_27(0.45d, 0.75d, n_757) * 0.6d)), N.lerp, ref S[1215], J.Get(PAL_159, N.slateDark, ref S[1216]), (rocky_764 * 0.9d)), N.lerp, ref S[1217], J.Get(PAL_159, N.slate, ref S[1218]), (pth_766 * 0.7d));
_ = (grow_759 = (Val)(((J.N(J.Get(isl_754, N.grass, ref S[1219])) * (1d - rocky_764)) * (1d - sstep_27(0.2d, 0.6d, pth_766)))));
}
if (J.Eq(J.Get(isl_754, N.pal, ref S[1220]), (Val)("dune"))) { _ = J.M(J.M(J.M(tmpC_161, N.copy, ref S[1221], J.Get(PAL_159, N.sand, ref S[1222])), N.lerp, ref S[1223], J.Get(PAL_159, N.sandDark, ref S[1224]), (sstep_27(0.4d, 0.75d, n_757) * 0.5d)), N.lerp, ref S[1225], J.Get(PAL_159, N.sandDark, ref S[1226]), (rocky_764 * 0.6d));
_ = (grow_759 = (Val)(0d));
}
if (J.Eq(J.Get(isl_754, N.pal, ref S[1227]), (Val)("moon"))) { _ = J.M(J.M(J.M(J.M(tmpC_161, N.copy, ref S[1228], J.Get(PAL_159, N.moonDust, ref S[1229])), N.lerp, ref S[1230], J.Get(PAL_159, N.moonDark, ref S[1231]), (sstep_27(0.45d, 0.7d, n_757) * 0.6d)), N.lerp, ref S[1232], J.Get(PAL_159, N.moonDark, ref S[1233]), (rocky_764 * 0.5d)), N.lerp, ref S[1234], J.Get(PAL_159, N.moonPale, ref S[1235]), (pth_766 * 0.6d));
_ = (grow_759 = (Val)(0d));
}
if (J.Eq(J.Get(isl_754, N.pal, ref S[1236]), (Val)("bloom"))) { _ = J.M(J.M(J.M(J.M(tmpC_161, N.copy, ref S[1237], J.Get(PAL_159, N.jungle, ref S[1238])), N.lerp, ref S[1239], J.Get(PAL_159, N.jungleB, ref S[1240]), (sstep_27(0.4d, 0.75d, n_757) * 0.8d)), N.lerp, ref S[1241], J.Get(PAL_159, N.rockWarm, ref S[1242]), (rocky_764 * 0.8d)), N.lerp, ref S[1243], J.Get(PAL_159, N.earth, ref S[1244]), (pth_766 * 0.85d));
}
if (J.Eq(J.Get(isl_754, N.pal, ref S[1245]), (Val)("shell"))) { _ = J.M(J.M(J.M(tmpC_161, N.copy, ref S[1246], J.Get(PAL_159, N.shellDark, ref S[1247])), N.lerp, ref S[1248], J.Get(PAL_159, N.shellBrown, ref S[1249]), (sstep_27(0.4d, 0.75d, n_757) * 0.8d)), N.lerp, ref S[1250], J.Get(PAL_159, N.shellEdge, ref S[1251]), (rocky_764 * 0.6d));
_ = (grow_759 = (Val)(0d));
}
if (J.Eq(J.Get(isl_754, N.pal, ref S[1252]), (Val)("sun"))) { _ = J.M(J.M(J.M(J.M(tmpC_161, N.copy, ref S[1253], J.Get(PAL_159, N.sunStone, ref S[1254])), N.lerp, ref S[1255], J.Get(PAL_159, N.sunVein, ref S[1256]), (sstep_27(0.55d, 0.8d, n_757) * 0.7d)), N.lerp, ref S[1257], J.Get(PAL_159, N.rockWarm, ref S[1258]), (rocky_764 * 0.7d)), N.lerp, ref S[1259], J.Get(PAL_159, N.sunPath, ref S[1260]), (pth_766 * 0.8d));
_ = J.M(tmpC_161, N.lerp, ref S[1261], J.Get(PAL_159, N.sunPath, ref S[1262]), ((1d - sstep_27(10d, 13d, Lib.Hypot(lx_755, lz_756))) * 0.5d));
{ Arr t55 = J.It(SCOURTS_67); for (int it55 = 0; it55 < t55.n; it55++) { Val c_779 = t55.a[it55];
{ _ = J.M(tmpC_161, N.lerp, ref S[1263], J.Get(PAL_159, N.sunPath, ref S[1264]), ((1d - sstep_27(9.5d, 10.5d, Lib.Hypot((lx_755 - J.Xn(c_779, ref S[1265])), (lz_756 - J.Zn(c_779, ref S[1266]))))) * 0.35d));
} } }
_ = (grow_759 = (Val)(0d));
}
if (J.Eq(J.Get(isl_754, N.pal, ref S[1267]), (Val)("rime"))) { _ = J.M(J.M(J.M(J.M(tmpC_161, N.copy, ref S[1268], J.Get(PAL_159, N.snow, ref S[1269])), N.lerp, ref S[1270], J.Get(PAL_159, N.snowShade, ref S[1271]), (sstep_27(0.45d, 0.75d, n_757) * 0.7d)), N.lerp, ref S[1272], J.Get(PAL_159, N.iceRock, ref S[1273]), (rocky_764 * 0.9d)), N.lerp, ref S[1274], J.Get(PAL_159, N.frostPath, ref S[1275]), (pth_766 * 0.7d));
double dl_780 = Lib.Hypot((lx_755 - J.Xn(RLAKE_74, ref S[1276])), (lz_756 - J.Zn(RLAKE_74, ref S[1277])));
_ = J.M(tmpC_161, N.lerp, ref S[1278], J.Get(PAL_159, N.lakeIce, ref S[1279]), ((1d - sstep_27((J.Gn(RLAKE_74, N.r, ref S[1280]) - 1d), (J.Gn(RLAKE_74, N.r, ref S[1281]) + 1.5d), dl_780)) * (1d - ((1d - sstep_27((J.N(J.Get(RLAKE_74, N.isle, ref S[1282])) - 0.5d), J.N(J.Add(J.Get(RLAKE_74, N.isle, ref S[1283]), (Val)(1d))), dl_780)) * 0.8d))));
_ = (grow_759 = (Val)(0d));
}
return J.O(L67, tmpC_161, grow_759);
}
public static Val buildIsland_166(Val isl_781, Val p161_1) { Val grp_782 = J.Def(p161_1) ? p161_1 : (Val)new Three.Group();
Val S_783 = (J.T(out Val t56, J.Get(isl_781, N.S, ref S[1284])) ? t56 : (Val)(1d));
double fine_784 = (J.T(out double t57, J.Gn(isl_781, N.fine, ref S[1285])) ? t57 : 1d);
double NR_785 = Lib.Max(6d, Lib.Round((((J.N(J.Get(isl_781, N.R, ref S[1286])) * J.N(S_783)) * 0.95d) * fine_784)));
double NS_786 = Lib.Max(20d, Lib.Round((((J.N(J.Get(isl_781, N.R, ref S[1287])) * J.N(S_783)) * 2.6d) * fine_784)));
Val grow_787 = J.A();
Val had_788 = Lib.Quick_ground(J.Get(isl_781, N.id, ref S[1288]), NR_785, NS_786);
Val pos_789 = (J.T(had_788) ? J.Get(had_788, N.pos, ref S[1289]) : J.A());
Val col_790 = (J.T(had_788) ? J.Get(had_788, N.col, ref S[1290]) : J.A());
if (!J.T(had_788)) { _ = J.M(pos_789, N.push, ref S[1291], 0d, localH_140(isl_781, 0d, 0d), 0d);
Val s0_801 = surface_162(isl_781, 0d, 0d);
_ = J.M(grow_787, N.push, ref S[1292], J.Get(s0_801, N.grow, ref S[1293]));
_ = J.M(col_790, N.push, ref S[1294], J.Get(J.Get(s0_801, N.color, ref S[1295]), N.r, ref S[1296]), J.Get(J.Get(s0_801, N.color, ref S[1297]), N.g, ref S[1298]), J.Get(J.Get(s0_801, N.color, ref S[1299]), N.b, ref S[1300]));
}
if (!J.T(had_788)) { { double i_802 = 1d;
for (; (i_802 <= NR_785); i_802++) { { { double j_803 = 0d;
for (; (j_803 < NS_786); j_803++) { { double a_804 = (((j_803 / NS_786) * Math.PI) * 2d);
double r_805 = ((i_802 / NR_785) * edgeR_139(isl_781, a_804));
double lx_806 = (Lib.Cos(a_804) * r_805);
double lz_807 = (Lib.Sin(a_804) * r_805);
_ = J.M(pos_789, N.push, ref S[1301], (lx_806 * J.N(S_783)), localH_140(isl_781, lx_806, lz_807), (lz_807 * J.N(S_783)));
Val s_808 = surface_162(isl_781, lx_806, lz_807);
_ = J.M(grow_787, N.push, ref S[1302], J.Get(s_808, N.grow, ref S[1303]));
_ = J.M(col_790, N.push, ref S[1304], J.Get(J.Get(s_808, N.color, ref S[1305]), N.r, ref S[1306]), J.Get(J.Get(s_808, N.color, ref S[1307]), N.g, ref S[1308]), J.Get(J.Get(s_808, N.color, ref S[1309]), N.b, ref S[1310]));
} } }
} } }
}
_ = J.Set(isl_781, N.field, ref S[1313], (J.T(had_788) ? J.O(L68, NR_785, NS_786, Lib.Quick_heights(pos_789), J.Get(had_788, N.col, ref S[1311]), J.Get(had_788, N.grow, ref S[1312])) : J.O(L68, NR_785, NS_786, Lib.Quick_heights(pos_789), Lib.Float32Array_from(col_790), Lib.Float32Array_from(grow_787))));
Val idx_791 = Lib.Quick_rings(NR_785, NS_786);
Val top_792 = (Val)new Three.BufferGeometry();
_ = J.M(top_792, N.setAttribute, ref S[1314], "position", (Val)new Three.Float32BufferAttribute(pos_789, 3d));
_ = J.M(top_792, N.setAttribute, ref S[1315], "color", (Val)new Three.Float32BufferAttribute(col_790, 3d));
_ = J.M(top_792, N.setIndex, ref S[1316], idx_791);
_ = J.M(top_792, N.computeVertexNormals, ref S[1317]);
Val topMesh_793 = (Val)new Three.Mesh(top_792, M_shaders.patchGround_22((J.Eq(J.Get(isl_781, N.pal, ref S[1318]), (Val)("year")) ? M_shaders.patchSeason_7((Val)new Three.MeshLambertMaterial(J.O(L69, true))) : (Val)new Three.MeshLambertMaterial(J.O(L69, true))), J.GetK(GROUND_OF_164, J.Get(isl_781, N.pal, ref S[1319]))));
_ = J.Set(topMesh_793, N.receiveShadow, ref S[1320], true);
double NU_794 = Lib.Max(5d, Lib.Round((J.N(J.Get(isl_781, N.depth, ref S[1321])) / 3d)));
Val up_795 = (J.T(had_788) ? J.Get(had_788, N.up, ref S[1322]) : J.A());
Val uc_796 = (J.T(had_788) ? J.Get(had_788, N.uc, ref S[1323]) : J.A());
Val rnd_797 = rng_19((J.N(J.Get(isl_781, N.seed, ref S[1324])) * 77d));
if (!J.T(had_788)) { { double k_809 = 0d;
for (; (k_809 <= NU_794); k_809++) { { { double j_810 = 0d;
for (; (j_810 < NS_786); j_810++) { { double a_811 = (((j_810 / NS_786) * Math.PI) * 2d);
double t_812 = (k_809 / NU_794);
double R_813 = edgeR_139(isl_781, a_811);
double jit_814 = ((k_809 == 0d) ? 0d : ((fbm_25(J.N(J.Add((Val)(((Lib.Cos(a_811) * 3d) + (k_809 * 1.7d))), J.Get(isl_781, N.seed, ref S[1325]))), ((Lib.Sin(a_811) * 3d) + (k_809 * 0.9d))) - 0.5d) * 0.5d));
double rr_815 = ((R_813 * (1d - (Lib.Pow(t_812, 1.35d) * 0.97d))) * (1d + (jit_814 * (0.4d + t_812))));
double lx_816 = (Lib.Cos(a_811) * rr_815);
double lz_817 = (Lib.Sin(a_811) * rr_815);
double ex_818 = (Lib.Cos(a_811) * R_813);
double ez_819 = (Lib.Sin(a_811) * R_813);
double y_820 = ((localH_140(isl_781, ex_818, ez_819) - (((J.N(J.Get(isl_781, N.depth, ref S[1326])) * ((J.N(S_783) > 1d) ? 1.3d : 1d)) * Lib.Pow(t_812, 0.8d)) * (1d + (jit_814 * 0.5d)))) - ((k_809 == 0d) ? 0d : 0.2d));
_ = J.M(up_795, N.push, ref S[1327], (lx_816 * J.N(S_783)), y_820, (lz_817 * J.N(S_783)));
double band_821 = ((Lib.Sin(((y_820 * 0.9d) + (jit_814 * 4d))) * 0.5d) + 0.5d);
Val c_822 = ((k_809 == 0d) ? J.M(J.Get(surface_162(isl_781, (ex_818 * 0.99d), (ez_819 * 0.99d)), N.color, ref S[1328]), N.clone, ref S[1329]) : J.M(J.M(J.M(J.Get(PAL_159, N.rockWarm, ref S[1330]), N.clone, ref S[1331]), N.lerp, ref S[1332], J.Get(PAL_159, N.rock, ref S[1333]), band_821), N.lerp, ref S[1334], J.Get(PAL_159, N.rockDark, ref S[1335]), (sstep_27(0.15d, 1d, t_812) * 0.85d)));
if ((k_809 == 1d)) { _ = J.M(c_822, N.lerp, ref S[1336], J.Get(PAL_159, N.rockWarm, ref S[1337]), 0.5d);
}
if (J.Eq(J.Get(isl_781, N.pal, ref S[1338]), (Val)("cinder"))) { _ = J.M(J.M(c_822, N.lerp, ref S[1339], J.Get(PAL_159, N.basaltDark, ref S[1340]), 0.7d), N.lerp, ref S[1341], J.Get(PAL_159, N.glass, ref S[1342]), (band_821 * 0.25d));
}
if (J.Eq(J.Get(isl_781, N.pal, ref S[1343]), (Val)("clock"))) { _ = J.M(J.M(c_822, N.lerp, ref S[1344], J.Get(PAL_159, N.bark, ref S[1345]), 0.6d), N.lerp, ref S[1346], J.Get(PAL_159, N.mossDark, ref S[1347]), ((k_809 <= 1d) ? 0.5d : 0d));
}
if (J.Eq(J.Get(isl_781, N.pal, ref S[1348]), (Val)("rime"))) { _ = J.M(J.M(c_822, N.lerp, ref S[1349], J.Get(PAL_159, N.iceRock, ref S[1350]), 0.65d), N.lerp, ref S[1351], J.Get(PAL_159, N.snowShade, ref S[1352]), (band_821 * 0.2d));
if ((k_809 <= 1d)) { _ = J.M(c_822, N.lerp, ref S[1353], J.Get(PAL_159, N.snow, ref S[1354]), 0.6d);
}
}
if (J.Eq(J.Get(isl_781, N.pal, ref S[1355]), (Val)("dune"))) { _ = J.M(c_822, N.lerp, ref S[1356], J.Get(PAL_159, N.sandDark, ref S[1357]), 0.5d);
}
if (J.Eq(J.Get(isl_781, N.pal, ref S[1358]), (Val)("moon"))) { _ = J.M(c_822, N.lerp, ref S[1359], J.Get(PAL_159, N.moonDark, ref S[1360]), 0.6d);
}
if (J.Eq(J.Get(isl_781, N.pal, ref S[1361]), (Val)("storm"))) { _ = J.M(c_822, N.lerp, ref S[1362], J.Get(PAL_159, N.slateDark, ref S[1363]), 0.6d);
}
if (J.Eq(J.Get(isl_781, N.pal, ref S[1364]), (Val)("prism"))) { _ = J.M(c_822, N.lerp, ref S[1365], J.Get(PAL_159, N.amethystD, ref S[1366]), 0.6d);
}
if (J.Eq(J.Get(isl_781, N.pal, ref S[1367]), (Val)("cap"))) { _ = J.M(c_822, N.lerp, ref S[1368], J.Get(PAL_159, N.capDark, ref S[1369]), 0.6d);
}
if (J.Eq(J.Get(isl_781, N.pal, ref S[1370]), (Val)("bub"))) { _ = J.M(c_822, N.lerp, ref S[1371], J.Get(PAL_159, N.bubTeal, ref S[1372]), 0.6d);
}
if (J.Eq(J.Get(isl_781, N.pal, ref S[1373]), (Val)("roll"))) { _ = J.M(J.M(c_822, N.lerp, ref S[1374], J.Get(PAL_159, N.rollRock, ref S[1375]), 0.6d), N.lerp, ref S[1376], J.Get(PAL_159, N.rollDark, ref S[1377]), ((k_809 <= 1d) ? 0.3d : 0d));
}
if (J.Eq(J.Get(isl_781, N.pal, ref S[1378]), (Val)("gliss"))) { _ = J.M(J.M(c_822, N.lerp, ref S[1379], J.Get(PAL_159, N.glissRock, ref S[1380]), 0.6d), N.lerp, ref S[1381], J.Get(PAL_159, N.glissShade, ref S[1382]), ((k_809 <= 1d) ? 0.4d : 0d));
}
if (J.Eq(J.Get(isl_781, N.pal, ref S[1383]), (Val)("mum"))) { _ = J.M(J.M(c_822, N.lerp, ref S[1384], J.Get(PAL_159, N.mumFlag, ref S[1385]), 0.6d), N.lerp, ref S[1386], J.Get(PAL_159, N.mumDark, ref S[1387]), ((k_809 <= 1d) ? 0.3d : 0d));
}
if (J.Eq(J.Get(isl_781, N.pal, ref S[1388]), (Val)("span"))) { _ = J.M(J.M(c_822, N.lerp, ref S[1389], J.Get(PAL_159, N.spanStone, ref S[1390]), 0.6d), N.lerp, ref S[1391], J.Get(PAL_159, N.spanDark, ref S[1392]), ((k_809 <= 1d) ? 0.3d : 0d));
}
if (J.Eq(J.Get(isl_781, N.pal, ref S[1393]), (Val)("sway"))) { _ = J.M(J.M(c_822, N.lerp, ref S[1394], J.Get(PAL_159, N.swayLoam, ref S[1395]), 0.6d), N.lerp, ref S[1396], J.Get(PAL_159, N.swayDark, ref S[1397]), ((k_809 <= 1d) ? 0.3d : 0d));
}
if (J.Eq(J.Get(isl_781, N.pal, ref S[1398]), (Val)("slip"))) { _ = J.M(J.M(c_822, N.lerp, ref S[1399], J.Get(PAL_159, N.slipClay, ref S[1400]), 0.6d), N.lerp, ref S[1401], J.Get(PAL_159, N.slipDark, ref S[1402]), ((k_809 <= 1d) ? 0.3d : 0d));
}
if (J.Eq(J.Get(isl_781, N.pal, ref S[1403]), (Val)("lode"))) { _ = J.M(J.M(c_822, N.lerp, ref S[1404], J.Get(PAL_159, N.lodeSlate, ref S[1405]), 0.6d), N.lerp, ref S[1406], J.Get(PAL_159, N.lodeDark, ref S[1407]), ((k_809 <= 1d) ? 0.3d : 0d));
}
if (J.Eq(J.Get(isl_781, N.pal, ref S[1408]), (Val)("trun"))) { _ = J.M(J.M(c_822, N.lerp, ref S[1409], J.Get(PAL_159, N.trunRust, ref S[1410]), 0.55d), N.lerp, ref S[1411], J.Get(PAL_159, N.trunDark, ref S[1412]), ((k_809 <= 1d) ? 0.3d : 0d));
}
if (J.Eq(J.Get(isl_781, N.pal, ref S[1413]), (Val)("wool"))) { _ = J.M(J.M(c_822, N.lerp, ref S[1414], J.Get(PAL_159, N.woolStone, ref S[1415]), 0.6d), N.lerp, ref S[1416], J.Get(PAL_159, N.woolDark, ref S[1417]), ((k_809 <= 1d) ? 0.3d : 0d));
}
if (J.Eq(J.Get(isl_781, N.pal, ref S[1418]), (Val)("weir"))) { _ = J.M(J.M(c_822, N.lerp, ref S[1419], J.Get(PAL_159, N.weirStone, ref S[1420]), 0.6d), N.lerp, ref S[1421], J.Get(PAL_159, N.weirDark, ref S[1422]), ((k_809 <= 1d) ? 0.3d : 0d));
}
if (J.Eq(J.Get(isl_781, N.pal, ref S[1423]), (Val)("tind"))) { _ = J.M(J.M(c_822, N.lerp, ref S[1424], J.Get(PAL_159, N.tindRock, ref S[1425]), 0.55d), N.lerp, ref S[1426], J.Get(PAL_159, N.tindDark, ref S[1427]), ((k_809 <= 1d) ? 0.35d : 0d));
}
if (J.Eq(J.Get(isl_781, N.pal, ref S[1428]), (Val)("year"))) { _ = J.M(J.M(c_822, N.lerp, ref S[1429], J.Get(PAL_159, N.yearStone, ref S[1430]), 0.55d), N.lerp, ref S[1431], J.Get(PAL_159, N.yearDark, ref S[1432]), ((k_809 <= 1d) ? 0.35d : 0d));
}
if (J.Eq(J.Get(isl_781, N.pal, ref S[1433]), (Val)("ring"))) { _ = J.M(J.M(c_822, N.lerp, ref S[1434], J.Get(PAL_159, N.ringStone, ref S[1435]), 0.55d), N.lerp, ref S[1436], J.Get(PAL_159, N.ringDark, ref S[1437]), ((k_809 <= 1d) ? 0.35d : 0d));
}
if (J.Eq(J.Get(isl_781, N.pal, ref S[1438]), (Val)("tee"))) { _ = J.M(J.M(c_822, N.lerp, ref S[1439], J.Get(PAL_159, N.teeClay, ref S[1440]), 0.5d), N.lerp, ref S[1441], J.Get(PAL_159, N.teeDark, ref S[1442]), ((k_809 <= 1d) ? 0.3d : 0d));
}
if (J.Eq(J.Get(isl_781, N.pal, ref S[1443]), (Val)("echo"))) { _ = J.M(J.M(c_822, N.lerp, ref S[1444], J.Get(PAL_159, N.sageD, ref S[1445]), 0.5d), N.lerp, ref S[1446], J.Get(PAL_159, N.mistStone, ref S[1447]), ((k_809 <= 1d) ? 0.3d : 0d));
}
if (J.Eq(J.Get(isl_781, N.pal, ref S[1448]), (Val)("bloom"))) { _ = J.M(J.M(c_822, N.lerp, ref S[1449], J.Get(PAL_159, N.earth, ref S[1450]), 0.4d), N.lerp, ref S[1451], J.Get(PAL_159, N.jungle, ref S[1452]), ((k_809 <= 1d) ? 0.5d : 0d));
}
if (J.Eq(J.Get(isl_781, N.pal, ref S[1453]), (Val)("sun"))) { _ = J.M(J.M(c_822, N.lerp, ref S[1454], J.Get(PAL_159, N.sunVein, ref S[1455]), 0.45d), N.lerp, ref S[1456], J.Get(PAL_159, N.sunStone, ref S[1457]), ((k_809 <= 1d) ? 0.6d : 0d));
}
if (J.Eq(J.Get(isl_781, N.pal, ref S[1458]), (Val)("tide"))) { _ = J.M(J.M(c_822, N.lerp, ref S[1459], J.Get(PAL_159, N.shoreRock, ref S[1460]), 0.6d), N.lerp, ref S[1461], J.Get(PAL_159, N.sand, ref S[1462]), ((k_809 <= 1d) ? 0.4d : 0d));
}
_ = J.M(uc_796, N.push, ref S[1463], J.Get(c_822, N.r, ref S[1464]), J.Get(c_822, N.g, ref S[1465]), J.Get(c_822, N.b, ref S[1466]));
_ = J.C(rnd_797);
} } }
} } }
}
Val ui_798 = Lib.Quick_skirt(NU_794, NS_786);
if (!J.T(had_788)) { _ = Lib.Quick_keep(J.Get(isl_781, N.id, ref S[1467]), NR_785, NS_786, pos_789, col_790, grow_787, up_795, uc_796);
}
Val under_799 = (Val)new Three.BufferGeometry();
_ = J.M(under_799, N.setAttribute, ref S[1468], "position", (Val)new Three.Float32BufferAttribute(up_795, 3d));
_ = J.M(under_799, N.setAttribute, ref S[1469], "color", (Val)new Three.Float32BufferAttribute(uc_796, 3d));
_ = J.M(under_799, N.setIndex, ref S[1470], ui_798);
if (!J.T(J.Get(isl_781, N.pal, ref S[1471]))) { _ = (under_799 = J.M(under_799, N.toNonIndexed, ref S[1472]));
}
_ = J.M(under_799, N.computeVertexNormals, ref S[1473]);
Val underMesh_800 = (Val)new Three.Mesh(under_799, M_shaders.patchRock_23((Val)new Three.MeshLambertMaterial(J.O(L70, true, !J.T(J.Get(isl_781, N.pal, ref S[1474])))), !!J.T(J.Get(isl_781, N.pal, ref S[1475])), false));
_ = J.Set(underMesh_800, N.castShadow, ref S[1476], false);
_ = J.Set(underMesh_800, N.receiveShadow, ref S[1477], true);
_ = J.M(grp_782, N.add, ref S[1478], topMesh_793, underMesh_800);
_ = J.M(J.Get(grp_782, N.position, ref S[1479]), N.set, ref S[1480], J.Get(isl_781, N.cx, ref S[1481]), J.Get(isl_781, N.cy, ref S[1482]), J.Get(isl_781, N.cz, ref S[1483]));
_ = J.Set(J.Get(grp_782, N.userData, ref S[1486]), N.isle, ref S[1487], J.Get(isl_781, N.id, ref S[1485]));
_ = J.Set(J.Get(topMesh_793, N.userData, ref S[1489]), N.top, ref S[1490], true);
return grp_782;
}
public static Val instanced_167(Val scene_823, Val model_824, Val mats_825, bool shadow_826) { Val out_827 = default(Val);
_ = J.M(model_824, N.updateMatrixWorld, ref S[1491], true);
out_827 = J.A();
_ = J.M(model_824, N.traverse, ref S[1492], J.F1((_163, o_828) => { Val im_829 = default(Val);
Val m_830 = default(Val);
if (!J.T(J.Get(o_828, N.isMesh, ref S[1493]))) { return default(Val);
}
im_829 = (Val)new Three.InstancedMesh(J.Get(o_828, N.geometry, ref S[1494]), M_shaders.patchLit_16(J.Get(o_828, N.material, ref S[1495])), J.Len(mats_825));
m_830 = (Val)new Three.Matrix4();
_ = J.M(mats_825, N.forEach, ref S[1496], J.F2((_164, pm_831, i_832) => { _ = J.M(m_830, N.multiplyMatrices, ref S[1497], pm_831, J.Get(o_828, N.matrixWorld, ref S[1498]));
_ = J.M(im_829, N.setMatrixAt, ref S[1499], i_832, m_830);
return default(Val);
}));
_ = J.Set(im_829, N.castShadow, ref S[1500], shadow_826);
_ = J.Set(im_829, N.receiveShadow, ref S[1501], true);
_ = J.Set(im_829, N.frustumCulled, ref S[1502], false);
_ = J.M(scene_823, N.add, ref S[1503], im_829);
_ = J.M(out_827, N.push, ref S[1504], im_829);
return default(Val);
}));
return out_827;
}
public static Val placeModel_168(Val scene_833, Val model_834, Val pos_835, double scale_836, double rotY_837, bool shadow_838) { Val o_839 = J.M(model_834, N.clone, ref S[1505], true);
_ = M_shaders.patchTree_26(o_839);
_ = J.M(J.Get(o_839, N.position, ref S[1506]), N.copy, ref S[1507], pos_835);
_ = J.M(J.Get(o_839, N.scale, ref S[1508]), N.setScalar, ref S[1509], scale_836);
_ = J.Set(J.Get(o_839, N.rotation, ref S[1511]), N.y, ref S[1512], rotY_837);
_ = J.M(o_839, N.traverse, ref S[1513], J.F1((_166, c_840) => { if (J.T(J.Get(c_840, N.isMesh, ref S[1514]))) { _ = J.Set(c_840, N.castShadow, ref S[1515], shadow_838);
_ = J.Set(c_840, N.receiveShadow, ref S[1516], true);
}
return default(Val);
}));
_ = J.M(scene_833, N.add, ref S[1517], o_839);
return o_839;
}
public static Val placeProp_169(Val scene_841, Val model_842, string id_843, double lx_844, double lz_845, double s_846, double ry_847, double cr_848) { Val p_849 = P_148((Val)(id_843), lx_844, lz_845, (-0.05d));
Val o_850 = placeModel_168(scene_841, model_842, p_849, s_846, ry_847, true);
if (J.T(cr_848)) { _ = J.M(colliders_155, N.push, ref S[1518], J.O(L71, J.X(p_849, ref S[1519]), J.Z(p_849, ref S[1520]), cr_848, (J.Yn(p_849, ref S[1521]) + 6d)));
}
return o_850;
}
public static Val fieldAt_172(Val isl_851, Val k_852, Val ang_853) { Val NS_855 = default(Val);
Val t61 = J.Get(isl_851, N.field, ref S[1522]);
Val NR_854 = J.Get(t61, N.NR, ref S[1523]);
NS_855 = J.Get(t61, N.NS, ref S[1524]);
Val y_856 = J.Get(t61, N.y, ref S[1525]);
Val col_857 = J.Get(t61, N.col, ref S[1526]);
Val grow_858 = J.Get(t61, N.grow, ref S[1527]);
double fi_859 = Lib.Min((J.N(NR_854) - 0.001d), (J.N(k_852) * J.N(NR_854)));
double fj_860 = ((J.N(ang_853) / 6.283185307d) * J.N(NS_855));
double i_861 = Math.Floor(fi_859);
double j_862 = Math.Floor(fj_860);
double u_863 = (fi_859 - i_861);
double v_864 = (fj_860 - j_862);
double at_865(double a_868, double b_869) => ((a_868 == 0d) ? 0d : ((1d + ((a_868 - 1d) * J.N(NS_855))) + (b_869 % J.N(NS_855))));
Val p_866 = J.A(at_865(i_861, j_862), at_865(i_861, (j_862 + 1d)), at_865((i_861 + 1d), j_862), at_865((i_861 + 1d), (j_862 + 1d)));
Val w_867 = J.A(((1d - u_863) * (1d - v_864)), ((1d - u_863) * v_864), (u_863 * (1d - v_864)), (u_863 * v_864));
_ = J.Set(FA_171, N.y, ref S[1532], J.Set(FA_171, N.r, ref S[1531], J.Set(FA_171, N.g, ref S[1530], J.Set(FA_171, N.b, ref S[1529], J.Set(FA_171, N.grow, ref S[1528], 0d)))));
{ double q_870 = 0d;
for (; (q_870 < 4d); q_870++) { { Val n_871 = J.At(p_866, q_870);
Val m_872 = J.At(w_867, q_870);
_ = J.Set(FA_171, N.y, ref S[1534], (J.Yn(FA_171, ref S[1533]) + (J.N(J.GetK(y_856, n_871)) * J.N(m_872))));
_ = J.Set(FA_171, N.grow, ref S[1536], J.Add(J.Get(FA_171, N.grow, ref S[1535]), (Val)((J.N(J.GetK(grow_858, n_871)) * J.N(m_872)))));
_ = J.Set(FA_171, N.r, ref S[1538], (J.Gn(FA_171, N.r, ref S[1537]) + (J.N(J.At(col_857, (J.N(n_871) * 3d))) * J.N(m_872))));
_ = J.Set(FA_171, N.g, ref S[1540], J.Add(J.Get(FA_171, N.g, ref S[1539]), (Val)((J.N(J.At(col_857, ((J.N(n_871) * 3d) + 1d))) * J.N(m_872)))));
_ = J.Set(FA_171, N.b, ref S[1542], J.Add(J.Get(FA_171, N.b, ref S[1541]), (Val)((J.N(J.At(col_857, ((J.N(n_871) * 3d) + 2d))) * J.N(m_872)))));
} } }
return FA_171;
}
public static Val worldKey_173(Val l_873) { if (!J.T(l_873)) { return (Val)("wisp");
}
if ((J.Eq(l_873, (Val)("sun")) || J.Eq(l_873, (Val)("shell")))) { return (Val)("sun");
}
if (J.T(J.M(l_873, N.startsWith, ref S[1543], "road-"))) { _ = (l_873 = J.M(l_873, N.slice, ref S[1544], 5d));
}
return (J.T(J.M(CINDER_ISLES_34, N.includes, ref S[1545], l_873)) ? (Val)("cinder") : (J.T(J.M(SOLO_64, N.includes, ref S[1546], l_873)) ? l_873 : (Val)("wisp")));
}
public static Val groundJobs_174(Val w_874) { return J.M((J.T(out Val t62, J.Get(world_170, N.grounds, ref S[1547])) ? t62 : J.A()), N.filter, ref S[1548], J.F1((_172, q_875) => (Val)((!J.T(J.Get(q_875, N.done, ref S[1549])) && J.Eq(J.Get(q_875, N.w, ref S[1550]), w_874)))));
}
public static Val makeGround_175(Val q_876) { _ = J.Set(q_876, N.done, ref S[1551], true);
_ = buildIsland_166(J.Get(q_876, N.isl, ref S[1552]), J.Get(q_876, N.grp, ref S[1553]));
return default(Val);
}
public static bool growOne_176(Val w_878) { Val jobs_879 = J.Get(world_170, N.grassJobs, ref S[1554]);
double bi_880 = J.N(J.M(jobs_879, N.findIndex, ref S[1555], J.F1((_175, j_887) => (Val)(J.Eq(J.Get(j_887, N.w, ref S[1556]), w_878)))));
if ((bi_880 < 0d)) { return false;
}
Val j_881 = J.At(jobs_879, bi_880);
Val isl_882 = J.Get(j_881, N.isl, ref S[1557]);
Val R_883 = J.Get(j_881, N.R, ref S[1558]);
Val S_884 = J.Get(j_881, N.S, ref S[1559]);
Val squares_885 = Lib.Quick_grow(j_881, isl_882, world_170, 26d);
Val gm_886 = M_shaders.makeGrass_35(squares_885, J.Get(world_170, N.quality, ref S[1560]));
_ = J.Set(gm_886, N.userData, ref S[1566], J.O(L72, J.Get(isl_882, N.cx, ref S[1561]), J.Get(isl_882, N.cz, ref S[1562]), (J.N(J.Get(isl_882, N.R, ref S[1563])) * J.N(S_884)), J.Get(isl_882, N.id, ref S[1564]), J.GetK(J.A(J.A(16d, 62d, 0.22d), J.A(24d, 90d, 0.35d), J.A(40d, 130d, 0.6d)), J.Get(world_170, N.quality, ref S[1565]))));
if (J.Eq(J.Get(isl_882, N.pal, ref S[1567]), (Val)("year"))) { _ = J.Set(J.Get(J.Get(J.Get(gm_886, N.material, ref S[1571]), N.uniforms, ref S[1572]), N.uSeasonOn, ref S[1573]), N.value, ref S[1574], 1d);
}
if (J.Eq(J.Get(isl_882, N.id, ref S[1575]), (Val)("main"))) { _ = J.Set(J.Get(J.Get(J.Get(gm_886, N.material, ref S[1579]), N.uniforms, ref S[1580]), N.uGold, ref S[1581]), N.value, ref S[1582], 1d);
}
_ = J.M(J.Get(world_170, N.scene, ref S[1583]), N.add, ref S[1584], gm_886);
_ = J.M(J.Get(world_170, N.grassMeshes, ref S[1585]), N.push, ref S[1586], gm_886);
if (J.NN(out Val t66, J.Get(world_170, N.onGrass, ref S[1587]))) { _ = J.CS(t66, world_170, gm_886); }
_ = J.M(jobs_879, N.splice, ref S[1588], bi_880, 1d);
_ = J.Set(J.Get(gm_886, N.userData, ref S[1590]), N.job, ref S[1591], j_881);
_ = J.Set(j_881, N.blades, ref S[1592], Val.Null);
return true;
}
public static Val mowFar_177(Val pos_888) { if (J.T(J.Get(world_170, N.hold, ref S[1593]))) { return default(Val);
}
{ double i_889 = (J.Len(J.Get(world_170, N.grassMeshes, ref S[1594])) - 1d);
for (; (i_889 >= 0d); i_889--) { { Val gm_890 = J.At(J.Get(world_170, N.grassMeshes, ref S[1595]), i_889);
Val j_891 = J.Get(J.Get(gm_890, N.userData, ref S[1596]), N.job, ref S[1597]);
if ((Lib.Hypot((J.Xn(pos_888, ref S[1606]) - J.Xn(J.Get(gm_890, N.userData, ref S[1607]), ref S[1608])), (J.Zn(pos_888, ref S[1609]) - J.Zn(J.Get(gm_890, N.userData, ref S[1610]), ref S[1611]))) < J.N(J.Add((Val)(1500d), J.Get(J.Get(gm_890, N.userData, ref S[1612]), N.R, ref S[1613]))))) { continue;
}
_ = J.M(J.Get(world_170, N.scene, ref S[1614]), N.remove, ref S[1615], gm_890);
{ Arr t68 = J.It(J.Get(gm_890, N.children, ref S[1616])); for (int it68 = 0; it68 < t68.n; it68++) { Val c_892 = t68.a[it68];
{ _ = J.M(J.Get(c_892, N.geometry, ref S[1617]), N.dispose, ref S[1618]);
} } }
_ = J.M(J.Get(gm_890, N.material, ref S[1619]), N.dispose, ref S[1620]);
_ = J.M(J.Get(world_170, N.grassMeshes, ref S[1621]), N.splice, ref S[1622], i_889, 1d);
_ = J.Set(j_891, N.n, ref S[1623], 0d);
_ = J.Set(j_891, N.R, ref S[1626], rng_19((555d + (J.N(J.Get(J.Get(j_891, N.isl, ref S[1624]), N.seed, ref S[1625])) * 7919d))));
_ = J.M(J.Get(world_170, N.grassJobs, ref S[1627]), N.push, ref S[1628], j_891);
} } }
return default(Val);
}
public static Val buildWorld_178(Val scene_893, Val assets_894, double quality_895) { Val R_896 = default(Val);
Val spots_897 = default(Val);
Val keepClear_901 = default(Val);
Val lh_929 = default(Val);
Val wm_941 = default(Val);
R_896 = rng_19(1234d);
_ = J.Set(world_170, N.grounds, ref S[1632], J.M(ISLANDS_128, N.map, ref S[1629], J.F1((_178, isl_942) => { Val grp_943 = (Val)new Three.Group();
_ = J.M(scene_893, N.add, ref S[1630], grp_943);
return J.O(L73, isl_942, grp_943, worldKey_173(LEVEL_OF_133(J.Get(isl_942, N.id, ref S[1631]))), false);
})));
_ = J.Set(world_170, N.scenery, ref S[1641], J.M(SCENERY_130, N.map, ref S[1633], J.F1((_179, f_944) => { Val o_945 = buildIsland_166(f_944, default(Val));
_ = J.Set(J.Get(o_945, N.userData, ref S[1635]), N.global, ref S[1636], true);
_ = J.Set(J.Get(o_945, N.userData, ref S[1638]), N.at, ref S[1639], f_944);
_ = J.M(scene_893, N.add, ref S[1640], o_945);
return o_945;
})));
{ double i_946 = 0d;
for (; (i_946 < 14d); i_946++) { { double cxx_949 = default(double);
double czz_950 = default(double);
double a_947 = (J.N(J.C(R_896)) * 6.28d);
double d_948 = (70d + (J.N(J.C(R_896)) * 220d));
cxx_949 = (Lib.Cos(a_947) * d_948);
czz_950 = ((-88d) + (Lib.Sin(a_947) * d_948));
Val near_951 = (J.T(out Val t71, J.M(ISLANDS_128, N.some, ref S[1642], J.F1((_180, isl_952) => (Val)((Lib.Hypot((cxx_949 - J.Gn(isl_952, N.cx, ref S[1647])), (czz_950 - J.N(J.Get(isl_952, N.cz, ref S[1648])))) < (((J.N(J.Get(isl_952, N.R, ref S[1649])) * J.N((J.T(out Val t73, J.Get(isl_952, N.S, ref S[1650])) ? t73 : (Val)(1d)))) * 1.2d) + 14d)))))) ? t71 : J.M(LANES_153, N.some, ref S[1651], J.F1((_181, p181_0) => { Val p_953 = J.At(p181_0, 0d);
Val q_954 = J.At(p181_0, 1d);
return (Val)((segDist_154(cxx_949, czz_950, p_953, q_954) < 30d)); })));
if (J.T(near_951)) { _ = J.C(R_896);
_ = J.C(R_896);
_ = J.C(R_896);
continue;
}
_ = J.M(scene_893, N.add, ref S[1652], buildIsland_166(J.O(L74, ("crumb" + J.S(i_946)), (Lib.Cos(a_947) * d_948), ((-10d) + (J.N(J.C(R_896)) * 50d)), czz_950, (2d + (J.N(J.C(R_896)) * 5d)), (4d + (J.N(J.C(R_896)) * 7d)), (20d + i_946), 0.14d, 1d, J.A(), J.F0((_182) => (Val)(0d))), default(Val)));
} } }
spots_897 = (Val)J.O0();
Val TS_898(Val id_955) => (J.NN(out Val t75, J.GetK(spots_897, J.Tmp(out Val t74, LEVEL_OF_133(id_955)))) ? t75 : (Val)J.SetK(spots_897, t74, J.O(L75, J.A(), J.A(), J.A(J.A(), J.A(), J.A(), J.A(), J.A()))));
Val RS_899(string id_956) => J.Get(TS_898((Val)(id_956)), N.rocks, ref S[1653]);
Val M_900(Val p_957, Val s_958, Val ry_959, double sy_960) => J.M((Val)new Three.Matrix4(), N.compose, ref S[1654], p_957, J.M((Val)new Three.Quaternion(), N.setFromAxisAngle, ref S[1655], (Val)new Three.Vector3(0d, 1d, 0d), ry_959), (Val)new Three.Vector3(s_958, (J.N(s_958) * sy_960), s_958));
keepClear_901 = (Val)J.A0().Add(J.A("home", 0d, 0d, 30d)).Add(J.A("main", 0d, 0d, 12d)).Add(J.A("main", 6d, 34d, 6d)).Add(J.A("main", 22d, (-30d), 9d)).Add(J.A("main", (-26d), (-8d), 13d)).Add(J.A("main", J.Get(POND_85, N.lx, ref S[1656]), J.Get(POND_85, N.lz, ref S[1657]), 12d)).Add(J.A("main", (-4d), (-40d), 9d)).Add(J.A("main", 14d, 26d, 9d)).Add(J.A("main", (-14d), 30d, 7d)).Add(J.A("main", 0d, 46d, 8d)).Add(J.A("perch", 0d, 0d, 4d)).Add(J.A("crown", 0d, 0d, 3.5d)).Add(J.A("mist", 0d, 0d, 22d)).Add(J.A("mist", (-41d), 0d, 8d)).Add(J.A("mist", (-24d), 5d, 6d)).Add(J.A("mist", 4d, 28d, 7d)).Add(J.A("mist", 24d, (-22d), 11d)).Add(J.A("mist", 14d, (-27d), 6d)).Add(J.A("mist", (-20d), 26d, 8d)).Add(J.A("ledge", 0d, 0d, 3.5d)).Add(J.A("gale", 0d, 0d, 11d)).Add(J.A("gale", 36d, 0d, 8d)).Add(J.A("gale", (-7d), (-9d), 5d)).Add(J.A("gale", 15d, 15d, 5d)).Add(J.A("gale", 24d, 8d, 7d)).AddAll(J.M(CRESTS_81, N.map, ref S[1658], J.F1((_186, c_961) => J.A("gale", (J.Gn(c_961, N.lx, ref S[1659]) / SC_28), (J.N(J.Get(c_961, N.lz, ref S[1660])) / SC_28), 8d)))).Add(J.A("dusk", 0d, 4d, 9d)).Add(J.A("dusk", 0d, (-38d), 8d)).Add(J.A("dusk", (-26d), (-6d), 7d)).Add(J.A("dusk", 26d, 2d, 10d)).Add(J.A("dusk", 0d, 33d, 8d)).Add(J.A("main", 35d, (-10d), 11d)).Add(J.A("main", (-36d), 16d, 11d)).Add(J.A("main", (-12d), 6d, 5d)).Add(J.A("main", (-36d), (-6d), 9d)).Add(J.A("main", (-26d), 8d, 6d)).Add(J.A("mist", 31d, 12d, 10d)).Add(J.A("mist", 4d, (-36d), 6d)).Add(J.A("mist", (-33d), (-19d), 10d)).Add(J.A("gale", 16d, (-14d), 5d)).Add(J.A("gale", 4d, (-14d), 5d)).Add(J.A("gale", 26d, (-12d), 4d)).Add(J.A("gale", (-24d), (-4d), 6d)).Add(J.A("gale", (-16d), 6d, 5d)).Add(J.A("gale", (-25d), 15d, 13d)).Add(J.A("dusk", (-25d), 27d, 10d)).Add(J.A("dusk", 22d, (-28d), 6d)).Add(J.A("hush", 20d, 11d, 11d)).Add(J.A("hush", (-24d), 8d, 4d)).Add(J.A("hush", (-18d), 18d, 4d)).Add(J.A("hush", (-4d), 26d, 4d)).Add(J.A("hush", 12d, 24d, 4d)).Add(J.A("hush", 26d, (-6d), 4d)).Add(J.A("hush", 14d, (-22d), 4d)).Add(J.A("hush", (-6d), (-26d), 4d)).Add(J.A("hush", (-22d), (-14d), 4d)).Add(J.A("main", (-14d), (-28d), 8d)).Add(J.A("mist", (-12d), (-24d), 11d)).Add(J.A("gale", (-18d), (-22d), 10d)).Add(J.A("dusk", 14d, 12d, 9d)).Add(J.A("main", 16d, (-14d), 10d)).Add(J.A("mist", 18d, 14d, 5d)).Add(J.A("gale", (-6d), 26d, 7d)).Add(J.A("dusk", (-20d), (-26d), 6d)).Add(J.A("dusk", 26d, 18d, 2d)).Add(J.A("dusk", 20d, (-16d), 2d)).Add(J.A("dusk", (-8d), (-26d), 2d)).Add(J.A("dusk", (-30d), (-16d), 2d)).Add(J.A("dusk", (-14d), 4d, 2d)).Add(J.A("hush", 0d, 0d, 10d)).Add(J.A("hush", (-30d), 0d, 8d)).Add(J.A("hush", (-15d), (-3d), 5d)).AddAll(J.M(HUSH_TIERS_82, N.map, ref S[1661], J.F1((_187, t_962) => J.A("hush", (J.Gn(t_962, N.lx, ref S[1662]) / SC_28), (J.N(J.Get(t_962, N.lz, ref S[1663])) / SC_28), 6d))));
Val clear_902(string id_963, double lx_964, double lz_965) => J.M(keepClear_901, N.some, ref S[1664], J.F1((_189, k_966) => (Val)((J.Eq(J.At(k_966, 0d), (Val)(id_963)) && (Lib.Hypot((lx_964 - J.N(J.At(k_966, 1d))), (lz_965 - J.N(J.At(k_966, 2d)))) < J.N(J.At(k_966, 3d)))))));
bool arena_903(string id_967, double lx_968, double lz_969, double r_970) => ((id_967 == "main") && (Lib.Hypot((lx_968 - 42.5d), (lz_969 + 11.25d)) < r_970));
Val scatterTrees_904(string id_971, double count_972, double minR_973, double maxR_974) { Val isl_975 = J.GetK(byId_131, id_971);
{ double n_976 = 0d;
double tries_977 = 0d;
for (; ((n_976 < count_972) && (tries_977 < (count_972 * 30d))); tries_977++) { { double a_978 = (J.N(J.C(R_896)) * 6.28d);
double r_979 = ((minR_973 + ((maxR_974 - minR_973) * Math.Sqrt(J.N(J.C(R_896))))) * J.N(J.Get(isl_975, N.R, ref S[1665])));
double lx_980 = (Lib.Cos(a_978) * r_979);
double lz_981 = (Lib.Sin(a_978) * r_979);
if ((((r_979 > (edgeR_139(isl_975, a_978) - 2.5d)) || J.T(clear_902(id_971, lx_980, lz_981))) || (distToPaths_160(isl_975, lx_980, lz_981) < 3d))) { continue;
}
if ((fbm_25(((lx_980 * 0.06d) + 40d), (lz_981 * 0.06d)) < 0.47d)) { continue;
}
Val p_982 = P_148((Val)(id_971), lx_980, lz_981, (-0.15d));
double s_983 = (4.2d + (J.N(J.C(R_896)) * 2.6d));
string tree_984 = ((J.N(J.C(R_896)) < 0.5d) ? "a" : "b");
Val tm_985 = M_900(p_982, (Val)(s_983), (Val)((J.N(J.C(R_896)) * 6.28d)), (0.9d + (J.N(J.C(R_896)) * 0.35d)));
if (arena_903(id_971, lx_980, lz_981, 15d)) { n_976++;
continue;
}
_ = J.M(J.GetK(TS_898((Val)(id_971)), tree_984), N.push, ref S[1666], tm_985);
_ = J.M(colliders_155, N.push, ref S[1667], J.O(L76, J.X(p_982, ref S[1668]), J.Z(p_982, ref S[1669]), 0.5d, (J.Yn(p_982, ref S[1670]) + s_983), (s_983 * 0.27d)));
n_976++;
} } }
return default(Val);
}
_ = scatterTrees_904("main", 170d, 0.12d, 0.95d);
_ = scatterTrees_904("mist", 100d, 0.48d, 0.95d);
_ = scatterTrees_904("hush", 50d, 0.35d, 0.95d);
_ = scatterTrees_904("gale", 58d, 0.3d, 0.95d);
_ = scatterTrees_904("dusk", 130d, 0.15d, 0.96d);
{ Arr t77 = (kept353 ??= J.It(J.A(J.A("home", 9d, 3d, 5.5d), J.A("home", (-11d), 7d, 6.2d), J.A("home", 10d, (-9d), 5d), J.A("perch", 4d, (-3d), 5d), J.A("crown", (-3d), 2.5d, 4.5d), J.A("main", (-8d), 44d, 5.8d), J.A("main", 9d, 45d, 5.4d), J.A("ledge", 3.2d, 2.5d, 4.4d), J.A("mist", (-38d), 8d, 5.6d), J.A("mist", (-37d), (-9d), 5.2d)))); for (int it77 = 0; it77 < t77.n; it77++) { Val id_986 = J.At(t77.a[it77], 0d);
Val lx_987 = J.At(t77.a[it77], 1d);
Val lz_988 = J.At(t77.a[it77], 2d);
Val s_989 = J.At(t77.a[it77], 3d);
{ Val p_990 = P_148(id_986, J.N(lx_987), J.N(lz_988), (-0.15d));
_ = J.M(J.GetK(TS_898(id_986), ((J.N(lx_987) > 0d) ? "a" : "b")), N.push, ref S[1671], M_900(p_990, s_989, lx_987, 1d));
_ = J.M(colliders_155, N.push, ref S[1672], J.O(L76, J.X(p_990, ref S[1673]), J.Z(p_990, ref S[1674]), 0.5d, J.Add(J.Y(p_990, ref S[1675]), s_989), (J.N(s_989) * 0.27d)));
} } }
Val scatterRocks_905(string id_991, double count_992) { Val isl_993 = J.GetK(byId_131, id_991);
{ double n_994 = 0d;
double tries_995 = 0d;
for (; ((n_994 < count_992) && (tries_995 < (count_992 * 20d))); tries_995++) { { double a_996 = (J.N(J.C(R_896)) * 6.28d);
double r_997 = ((Math.Sqrt(J.N(J.C(R_896))) * J.N(J.Get(isl_993, N.R, ref S[1676]))) * 0.93d);
double lx_998 = (Lib.Cos(a_996) * r_997);
double lz_999 = (Lib.Sin(a_996) * r_997);
if (((((((r_997 > (edgeR_139(isl_993, a_996) - 1.5d)) || (distToPaths_160(isl_993, lx_998, lz_999) < 2d)) || ((id_991 == "main") && (Lib.Hypot(lx_998, lz_999) < 9d))) || ((id_991 == "mist") && (Lib.Hypot(lx_998, lz_999) < 5d))) || ((id_991 == "hush") && (Lib.Hypot(lx_998, lz_999) < 9d))) || (((id_991 == "gale") || (id_991 == "dusk")) && (Lib.Hypot(lx_998, (lz_999 - ((id_991 == "dusk") ? 4d : 0d))) < 7d)))) { continue;
}
bool big_1000 = (J.N(J.C(R_896)) < 0.22d);
double s_1001 = (big_1000 ? (9d + (J.N(J.C(R_896)) * 9d)) : (3d + (J.N(J.C(R_896)) * 4d)));
Val p_1002 = P_148((Val)(id_991), lx_998, lz_999, (-0.1d));
double kind_1003 = Math.Floor((J.N(J.C(R_896)) * 5d));
Val m_1004 = M_900(p_1002, (Val)(s_1001), (Val)((J.N(J.C(R_896)) * 6.28d)), (big_1000 ? 1.6d : 1.2d));
if (((id_991 == "home") && ((Lib.Hypot((lx_998 - 6.6d), (lz_999 + 5.6d)) < 8.8d) || (big_1000 && (Lib.Hypot(lx_998, lz_999) < 13d))))) { n_994++;
continue;
}
if (arena_903(id_991, lx_998, lz_999, 8.2d)) { n_994++;
continue;
}
_ = J.M(J.At(RS_899(id_991), kind_1003), N.push, ref S[1677], m_1004);
if (big_1000) { _ = J.M(colliders_155, N.push, ref S[1678], J.O(L77, J.X(p_1002, ref S[1679]), J.Z(p_1002, ref S[1680]), (s_1001 * 0.13d), (J.Yn(p_1002, ref S[1681]) + (s_1001 * 0.11d)), (s_1001 * 0.2d), (J.Yn(p_1002, ref S[1682]) + (s_1001 * 0.3d))));
}
n_994++;
} } }
return default(Val);
}
_ = scatterRocks_905("main", 140d);
_ = scatterRocks_905("home", 10d);
_ = scatterRocks_905("perch", 5d);
_ = scatterRocks_905("crown", 3d);
_ = scatterRocks_905("mist", 95d);
_ = scatterRocks_905("ledge", 3d);
_ = scatterRocks_905("hush", 60d);
_ = scatterRocks_905("gale", 70d);
_ = scatterRocks_905("dusk", 90d);
{ Val keep_1005 = R_896;
_ = (R_896 = rng_19(9107d));
_ = J.MN(keepClear_901, N.push, ref S[1686], J.A0().AddAll(J.M((Val)J.A0().Add(J.A(0d, (-4d), 34d)).Add(J.A(0d, 78d, 12d)).Add(J.A((-52d), (-46d), 15d)).Add(J.A(58d, (-40d), 21d)).Add(J.A(46d, 22d, 13d)).AddAll(J.M(J.Get(WICK_117, N.fields, ref S[1683]), N.map, ref S[1684], J.F1((_193, f_1006) => J.A(J.At(f_1006, 0d), J.At(f_1006, 1d), (Lib.Max(J.N(J.At(f_1006, 2d)), J.N(J.At(f_1006, 3d))) * 0.9d))))), N.map, ref S[1685], J.F1((_194, q_1007) => (Val)J.A0().Add("wick").AddAll(q_1007)))));
_ = scatterTrees_904("wick", 120d, 0.2d, 0.96d);
_ = scatterRocks_905("wick", 70d);
_ = (R_896 = keep_1005);
}
{ double i_1008 = 0d;
for (; (i_1008 < 7d); i_1008++) { { double a_1009 = (((i_1008 / 7d) * 6.28d) + 0.4d);
Val p_1010 = P_148((Val)("main"), ((-4d) + (Lib.Cos(a_1009) * 6.5d)), ((-40d) + (Lib.Sin(a_1009) * 6.5d)), (-0.2d));
_ = J.M(J.At(RS_899("main"), (i_1008 % 5d)), N.push, ref S[1687], M_900(p_1010, (Val)(14d), (Val)(a_1009), 2.6d));
_ = J.M(colliders_155, N.push, ref S[1688], J.O(L71, J.X(p_1010, ref S[1689]), J.Z(p_1010, ref S[1690]), 1.5d, (J.Yn(p_1010, ref S[1691]) + 3d)));
} } }
{ Arr t78 = J.Walk(spots_897); for (int it78 = 0; it78 < t78.n; it78++) { string lv_1011 = J.S(t78.a[it78]);
{ Val F_1014 = default(Val);
Val sp_1012 = J.GetK(spots_897, lv_1011);
Val tag_1013(Val list_1021) => J.M(list_1021, N.forEach, ref S[1692], J.F1((_196, m_1022) => { _ = J.Set(J.Get(m_1022, N.userData, ref S[1694]), N.level, ref S[1695], lv_1011);
return default(Val);
}));
F_1014 = (J.T(out Val t80, J.GetK(FOREST_163, lv_1011)) ? t80 : J.Get(FOREST_163, N.home, ref S[1696]));
Val T_1015 = rng_19(((lv_1011 == "main") ? 4242d : (2424d + (J.Len((Val)(lv_1011)) * 77d))));
Val all_1016 = (Val)J.A0().AddAll(J.Get(sp_1012, N.a, ref S[1697])).AddAll(J.Get(sp_1012, N.b, ref S[1698]));
Val ever_1017 = J.M(all_1016, N.filter, ref S[1699], J.F2((_197, __1023, i_1024) => (Val)(((J.N(i_1024) % J.Gn(F_1014, N.every, ref S[1700])) == 2d))));
Val broad_1018 = J.M(all_1016, N.filter, ref S[1701], J.F2((_198, __1025, i_1026) => (Val)(((J.N(i_1026) % J.Gn(F_1014, N.every, ref S[1702])) != 2d))));
_ = tag_1013(M_flora.plant_22(scene_893, "broad", broad_1018, J.Get(F_1014, N.broad, ref S[1703]), T_1015, quality_895, false));
_ = tag_1013(M_flora.plant_22(scene_893, "pine", ever_1017, J.Get(F_1014, N.pine, ref S[1704]), T_1015, quality_895, false));
Val fallen_1019 = J.A();
Val v_1020 = (Val)new Three.Vector3();
{ Arr t81 = J.It(broad_1018); for (int it81 = 0; it81 < t81.n; it81++) { Val m_1027 = t81.a[it81];
{ _ = J.M(v_1020, N.setFromMatrixPosition, ref S[1705], m_1027);
Val s_1028 = J.At(J.Get(m_1027, N.elements, ref S[1706]), 5d);
Val n_1029 = ((lv_1011 == "main") ? J.At(J.A(6d, 16d, 30d), quality_895) : J.At(J.A(3d, 8d, 14d), quality_895));
{ double i_1030 = 0d;
for (; (i_1030 < J.N(n_1029)); i_1030++) { { double a_1031 = (J.N(J.C(T_1015)) * 6.28d);
double r_1032 = ((0.12d + (Math.Sqrt(J.N(J.C(T_1015))) * 0.75d)) * J.N(s_1028));
double x_1033 = (J.Xn(v_1020, ref S[1707]) + (Lib.Cos(a_1031) * r_1032));
double z_1034 = (J.Zn(v_1020, ref S[1708]) + (Lib.Sin(a_1031) * r_1032));
double y_1035 = groundAt_145(x_1033, z_1034, (J.Yn(v_1020, ref S[1709]) + 2d));
if ((Math.Abs((y_1035 - J.Yn(v_1020, ref S[1711]))) < 2.5d)) { _ = J.M(fallen_1019, N.push, ref S[1712], (Val)new Three.Vector3(x_1033, ((y_1035 + 0.05d) + (J.N(J.C(T_1015)) * 0.22d)), z_1034));
}
} } }
} } }
if (J.T(J.Len(fallen_1019))) { _ = tag_1013(J.A(M_flora.litter_28(scene_893, fallen_1019, J.Get(F_1014, N.broad, ref S[1713]), T_1015)));
}
_ = J.M(J.Get(sp_1012, N.rocks, ref S[1714]), N.forEach, ref S[1715], J.F2((_199, list_1036, i_1037) => { if (!J.T(J.Len(list_1036))) { return default(Val);
}
Val src_1038 = J.M(J.GetK(assets_894, ("rock_single_" + J.S(J.GetK((Val)("ABCDE"), i_1037)))), N.clone, ref S[1716], true);
_ = J.M(src_1038, N.traverse, ref S[1717], J.F1((_200, o_1039) => { if (J.T(J.Get(o_1039, N.isMesh, ref S[1718]))) { _ = J.Set(o_1039, N.material, ref S[1721], J.M(J.Get(o_1039, N.material, ref S[1719]), N.clone, ref S[1720]));
_ = J.Set(J.Get(o_1039, N.material, ref S[1723]), N.userData, ref S[1724], (Val)J.O0());
_ = J.Set(J.Get(o_1039, N.material, ref S[1726]), N.onBeforeCompile, ref S[1727], J.F0((_201) => { return default(Val);
}));
_ = M_shaders.patchRock_23(J.Get(o_1039, N.material, ref S[1728]), false, false);
}
return default(Val);
}));
_ = tag_1013(instanced_167(scene_893, src_1038, list_1036, true));
return default(Val);
}));
} } }
Val density_906 = J.At(J.A(0.5d, 1.5d, 2.3d), quality_895);
Val Rm_907 = R_896;
_ = J.Set(world_170, N.grassMeshes, ref S[1729], J.A());
{ Val keep_1040 = R_896;
_ = (R_896 = rng_19(9211d));
_ = J.M(keepClear_901, N.push, ref S[1730], J.A("down", J.X(J.Get(DOWN_122, N.hark, ref S[1731]), ref S[1732]), J.Z(J.Get(DOWN_122, N.hark, ref S[1733]), ref S[1734]), 24d), J.A("down", J.X(J.Get(DOWN_122, N.horn, ref S[1735]), ref S[1736]), J.Z(J.Get(DOWN_122, N.horn, ref S[1737]), ref S[1738]), 26d), J.A("holl", 0d, (-80d), 27d), J.A("holl", 0d, (-58d), 12d), J.A("fair", 0d, 0d, 70d));
_ = scatterTrees_904("down", 26d, 0.55d, 0.96d);
_ = scatterTrees_904("holl", 95d, 0.76d, 0.97d);
_ = scatterRocks_905("holl", 40d);
_ = scatterTrees_904("fair", 40d, 0.76d, 0.96d);
_ = (R_896 = keep_1040);
}
_ = (R_896 = rng_19(555d));
_ = J.Set(world_170, N.grassJobs, ref S[1739], J.A());
_ = J.Set(world_170, N.scene, ref S[1740], scene_893);
_ = J.Set(world_170, N.quality, ref S[1741], quality_895);
{ Arr t84 = J.It(ISLANDS_128); for (int it84 = 0; it84 < t84.n; it84++) { Val isl_1041 = t84.a[it84];
{ if ((!J.T(J.Get(isl_1041, N.grass, ref S[1742])) || J.T(J.Get(isl_1041, N.noBlades, ref S[1743])))) { continue;
}
Val S_1042 = (J.T(out Val t85, J.Get(isl_1041, N.S, ref S[1744])) ? t85 : (Val)(1d));
_ = J.M(J.Get(world_170, N.grassJobs, ref S[1745]), N.push, ref S[1746], J.O(L78, isl_1041, S_1042, worldKey_173(LEVEL_OF_133(J.Get(isl_1041, N.id, ref S[1747]))), rng_19((555d + (J.N(J.Get(isl_1041, N.seed, ref S[1748])) * 7919d))), 0d, Lib.Round(((((((((J.N(J.Get(isl_1041, N.R, ref S[1749])) * J.N(J.Get(isl_1041, N.R, ref S[1750]))) * J.N(S_1042)) * J.N(S_1042)) * Math.PI) * 7.5d) * J.N(density_906)) * (J.T(J.M(FULL_165, N.has, ref S[1751], J.Get(isl_1041, N.id, ref S[1752]))) ? 1.5d : 1.3d)) * (J.T(out double t86, J.Gn(isl_1041, N.sparse, ref S[1753])) ? t86 : 1d))), J.A()));
} } }
Val fl_908 = J.A();
Val flCols_909 = J.A(16773800d, 16752324d, 16777215d, 12165887d, 16758891d);
{ double n_1043 = 0d;
for (; (n_1043 < (1300d * J.N(density_906))); n_1043++) { { Val isl_1044 = J.At(J.A(J.Get(byId_131, N.main, ref S[1754]), J.Get(byId_131, N.main, ref S[1755]), J.Get(byId_131, N.main, ref S[1756]), J.Get(byId_131, N.main, ref S[1757]), J.Get(byId_131, N.mist, ref S[1758]), J.Get(byId_131, N.mist, ref S[1759]), J.Get(byId_131, N.mist, ref S[1760]), J.Get(byId_131, N.home, ref S[1761]), J.Get(byId_131, N.perch, ref S[1762])), Math.Floor((J.N(J.C(R_896)) * 9d)));
double a_1045 = (J.N(J.C(R_896)) * 6.28d);
double r_1046 = ((Math.Sqrt(J.N(J.C(R_896))) * edgeR_139(isl_1044, a_1045)) * 0.95d);
double lx_1047 = (Lib.Cos(a_1045) * r_1046);
double lz_1048 = (Lib.Sin(a_1045) * r_1046);
if (((J.N(J.Get(surface_162(isl_1044, lx_1047, lz_1048), N.grow, ref S[1764])) < 0.8d) || (fbm_25((lx_1047 * 0.09d), ((lz_1048 * 0.09d) + 20d)) < 0.5d))) { continue;
}
Val S_1049 = (J.T(out Val t87, J.Get(isl_1044, N.S, ref S[1765])) ? t87 : (Val)(1d));
_ = J.M(fl_908, N.push, ref S[1766], J.O(L79, (Val)new Three.Vector3((J.Gn(isl_1044, N.cx, ref S[1767]) + (lx_1047 * J.N(S_1049))), (((J.Gn(isl_1044, N.cy, ref S[1768]) + localH_140(isl_1044, lx_1047, lz_1048)) + 0.55d) + (J.N(J.C(R_896)) * 0.25d)), J.Add(J.Get(isl_1044, N.cz, ref S[1769]), (Val)((lz_1048 * J.N(S_1049))))), LEVEL_OF_133(J.Get(isl_1044, N.id, ref S[1770])), J.At(flCols_909, Math.Floor((J.N(J.C(R_896)) * J.Len(flCols_909))))));
} } }
Val flGeo_910 = M_flora.flowerGeo_27();
Val flMat_911 = M_shaders.patchLit_16((Val)new Three.MeshLambertMaterial(J.O(L80, 1842204d, true, Three.DoubleSide)));
{ Arr t88 = J.It(Lib.New_Set(J.M(fl_908, N.map, ref S[1771], J.F1((_202, f_1050) => J.Get(f_1050, N.lv, ref S[1772]))))); for (int it88 = 0; it88 < t88.n; it88++) { Val lv_1051 = t88.a[it88];
{ Val flower_1053 = default(Val);
Val list_1052 = J.M(fl_908, N.filter, ref S[1773], J.F1((_203, f_1054) => (Val)(J.Eq(J.Get(f_1054, N.lv, ref S[1774]), lv_1051))));
flower_1053 = (Val)new Three.InstancedMesh(flGeo_910, flMat_911, J.Len(list_1052));
_ = J.M(list_1052, N.forEach, ref S[1775], J.F2((_204, f_1055, i_1056) => { _ = J.M(flower_1053, N.setMatrixAt, ref S[1776], i_1056, J.M((Val)new Three.Matrix4(), N.setPosition, ref S[1777], J.Get(f_1055, N.p, ref S[1778])));
_ = J.M(flower_1053, N.setColorAt, ref S[1779], i_1056, (Val)new Three.Color(J.Get(f_1055, N.c, ref S[1780])));
return default(Val);
}));
_ = J.Set(flower_1053, N.frustumCulled, ref S[1781], false);
_ = J.Set(J.Get(flower_1053, N.userData, ref S[1783]), N.level, ref S[1784], lv_1051);
_ = J.M(scene_893, N.add, ref S[1785], flower_1053);
} } }
_ = (R_896 = Rm_907);
Val water_912 = M_shaders.makeWater_36(((J.Gn(POND_85, N.r, ref S[1786]) * SC_28) + 1.5d));
_ = J.M(J.Get(water_912, N.position, ref S[1787]), N.copy, ref S[1788], P_148((Val)("main"), J.Gn(POND_85, N.lx, ref S[1789]), J.N(J.Get(POND_85, N.lz, ref S[1790])), 0d));
_ = J.Set(J.Get(water_912, N.position, ref S[1794]), N.y, ref S[1795], J.Add(J.Y(MAIN_29, ref S[1792]), J.Get(POND_85, N.level, ref S[1793])));
_ = J.M(scene_893, N.add, ref S[1796], water_912);
_ = J.Set(world_170, N.water, ref S[1797], water_912);
{ double i_1057 = 0d;
for (; (i_1057 < 7d); i_1057++) { { double a_1058 = (J.N(J.C(R_896)) * 6.28d);
double r_1059 = ((2d + (J.N(J.C(R_896)) * 5d)) * SC_28);
Val p_1060 = (Val)new Three.Vector3(((J.Xn(MAIN_29, ref S[1798]) + (J.Gn(POND_85, N.lx, ref S[1799]) * SC_28)) + (Lib.Cos(a_1058) * r_1059)), J.Add(J.Add(J.Y(MAIN_29, ref S[1800]), J.Get(POND_85, N.level, ref S[1801])), (Val)(0.02d)), ((J.Zn(MAIN_29, ref S[1802]) + (J.N(J.Get(POND_85, N.lz, ref S[1803])) * SC_28)) + (Lib.Sin(a_1058) * r_1059)));
_ = placeModel_168(scene_893, J.GetK(assets_894, (J.T((i_1057 % 2d)) ? "waterlily_A" : "waterplant_A")), p_1060, 5d, (J.N(J.C(R_896)) * 6d), false);
} } }
Val lake_913 = M_shaders.makeWater_36(((J.Gn(LAKE_86, N.r, ref S[1804]) * SC_28) + 1.5d));
_ = J.M(J.Get(lake_913, N.position, ref S[1805]), N.set, ref S[1806], J.X(MIST_77, ref S[1807]), J.Add(J.Y(MIST_77, ref S[1808]), J.Get(LAKE_86, N.level, ref S[1809])), J.Z(MIST_77, ref S[1810]));
_ = J.Set(lake_913, N.visible, ref S[1811], false);
_ = J.M(scene_893, N.add, ref S[1812], lake_913);
_ = J.Set(world_170, N.lake, ref S[1813], lake_913);
Val jwood_914 = M_shaders.patchLit_16((Val)new Three.MeshLambertMaterial(J.O(L81, 10120002d)));
_ = J.Set(world_170, N.docks, ref S[1814], (Val)J.O0());
{ Arr t91 = (kept354 ??= J.It(J.A(J.A("home", 17.6d, 0.5d, 1d, 0d), J.A("mist", (-42.5d), 0d, (-1d), 0d), J.A("hush", (-32.5d), 0d, (-1d), 0d), J.A("gale", 38.2d, 0d, 1d, 0d), J.A("dusk", 0d, (-40.5d), 0d, (-1d))))); for (int it91 = 0; it91 < t91.n; it91++) { Val id_1061 = J.At(t91.a[it91], 0d);
Val lx_1062 = J.At(t91.a[it91], 1d);
Val lz_1063 = J.At(t91.a[it91], 2d);
Val ox_1064 = J.At(t91.a[it91], 3d);
Val oz_1065 = J.At(t91.a[it91], 4d);
{ Val ja_1066 = P_148(id_1061, J.N(lx_1062), J.N(lz_1063), 0d);
Val out_1067 = (Val)new Three.Vector3(ox_1064, 0d, oz_1065);
Val jb_1068 = J.M(J.M(ja_1066, N.clone, ref S[1815]), N.addScaledVector, ref S[1816], out_1067, 7.5d);
_ = J.M(ramps_156, N.push, ref S[1817], J.O(L82, ja_1066, jb_1068, 1.7d));
double n_1069 = 12d;
Val jm_1070 = (Val)new Three.InstancedMesh((Val)new Three.BoxGeometry((J.T(ox_1064) ? 0.5d : 3.2d), 0.16d, (J.T(ox_1064) ? 3.2d : 0.5d)), jwood_914, n_1069);
{ double i_1071 = 0d;
for (; (i_1071 < n_1069); i_1071++) { { _ = J.M(jm_1070, N.setMatrixAt, ref S[1818], i_1071, J.M((Val)new Three.Matrix4(), N.setPosition, ref S[1819], J.M(J.M(J.M(ja_1066, N.clone, ref S[1820]), N.lerp, ref S[1821], jb_1068, ((i_1071 + 0.5d) / n_1069)), N.setY, ref S[1822], (J.Yn(ja_1066, ref S[1823]) - 0.08d))));
} } }
_ = J.Set(jm_1070, N.castShadow, ref S[1824], true);
_ = J.Set(jm_1070, N.receiveShadow, ref S[1825], true);
_ = J.M(scene_893, N.add, ref S[1826], jm_1070);
{ Arr t92 = (kept355 ??= J.It(J.A(0.5d, 1d))); for (int it92 = 0; it92 < t92.n; it92++) { Val t_1072 = t92.a[it92];
{ { Arr t93 = (kept356 ??= J.It(J.A((-1d), 1d))); for (int it93 = 0; it93 < t93.n; it93++) { Val sg_1073 = t93.a[it93];
{ Val post_1074 = (Val)new Three.Mesh((Val)new Three.CylinderGeometry(0.13d, 0.15d, 2.2d, 6d), jwood_914);
_ = J.M(J.M(J.Get(post_1074, N.position, ref S[1827]), N.copy, ref S[1828], ja_1066), N.lerp, ref S[1829], jb_1068, t_1072);
_ = J.Set(J.Tmp(out Val t94, J.Get(post_1074, N.position, ref S[1830])), N.x, ref S[1832], (J.Xn(t94, ref S[1831]) + ((J.N(oz_1065) * J.N(sg_1073)) * 1.6d)));
_ = J.Set(J.Tmp(out Val t95, J.Get(post_1074, N.position, ref S[1833])), N.z, ref S[1835], (J.Zn(t95, ref S[1834]) + ((J.N(ox_1064) * J.N(sg_1073)) * 1.6d)));
_ = J.Set(J.Tmp(out Val t96, J.Get(post_1074, N.position, ref S[1836])), N.y, ref S[1838], (J.Yn(t96, ref S[1837]) + 0.4d));
_ = J.M(scene_893, N.add, ref S[1839], post_1074);
} } }
} } }
_ = J.SetK(J.Get(world_170, N.docks, ref S[1843]), id_1061, J.O(L83, J.M(J.M(ja_1066, N.clone, ref S[1841]), N.addScaledVector, ref S[1842], out_1067, 6d), out_1067));
} } }
double spH_915 = (ARENA_Y_84 - 2d);
Val spire_916 = (Val)new Three.Mesh((Val)new Three.CylinderGeometry(3.4d, 6.2d, spH_915, 9d, 6d), M_shaders.patchLit_16((Val)new Three.MeshLambertMaterial(J.O(L84, 4866904d, true))));
{ Val pa_1075 = J.Get(J.Get(J.Get(spire_916, N.geometry, ref S[1844]), N.attributes, ref S[1845]), N.position, ref S[1846]);
{ double i_1076 = 0d;
for (; (i_1076 < J.N(J.Get(pa_1075, N.count, ref S[1848]))); i_1076++) { { double y_1077 = J.N(J.M(pa_1075, N.getY, ref S[1849], i_1076));
double k_1078 = (1d + ((fbm_25(((J.N(J.M(pa_1075, N.getX, ref S[1850], i_1076)) * 0.4d) + (y_1077 * 0.3d)), (J.N(J.M(pa_1075, N.getZ, ref S[1851], i_1076)) * 0.4d)) - 0.5d) * 0.5d));
_ = J.M(pa_1075, N.setX, ref S[1852], i_1076, (J.N(J.M(pa_1075, N.getX, ref S[1853], i_1076)) * k_1078));
_ = J.M(pa_1075, N.setZ, ref S[1854], i_1076, (J.N(J.M(pa_1075, N.getZ, ref S[1855], i_1076)) * k_1078));
} } }
_ = J.M(J.Get(spire_916, N.geometry, ref S[1856]), N.computeVertexNormals, ref S[1857]);
}
_ = J.M(J.Get(spire_916, N.position, ref S[1858]), N.set, ref S[1859], J.X(HUSH_78, ref S[1860]), (J.Yn(HUSH_78, ref S[1861]) + (spH_915 / 2d)), J.Z(HUSH_78, ref S[1862]));
_ = J.Set(spire_916, N.castShadow, ref S[1863], true);
_ = J.Set(spire_916, N.receiveShadow, ref S[1864], true);
_ = J.M(scene_893, N.add, ref S[1865], spire_916);
_ = J.M(colliders_155, N.push, ref S[1866], J.O(L71, J.X(HUSH_78, ref S[1867]), J.Z(HUSH_78, ref S[1868]), 6d, (J.Yn(HUSH_78, ref S[1869]) + spH_915)));
Val a_917 = P_148((Val)("home"), 0d, (-18.2d), 0d);
Val b_918 = P_148((Val)("main"), 0d, 50.4d, 0d);
_ = J.M(ramps_156, N.push, ref S[1870], J.O(L82, a_917, b_918, 1.9d));
Val bridge_919 = (Val)new Three.Group();
double len_920 = J.N(J.M(a_917, N.distanceTo, ref S[1871], b_918));
double planks_921 = Math.Floor((len_920 / 0.62d));
Val wood_922 = M_shaders.patchLit_16((Val)new Three.MeshLambertMaterial(J.O(L81, 10120002d)));
Val woodD_923 = M_shaders.patchLit_16((Val)new Three.MeshLambertMaterial(J.O(L81, 7293486d)));
Val plankGeo_924 = (Val)new Three.BoxGeometry(3.4d, 0.16d, 0.5d);
Val pm_925 = (Val)new Three.InstancedMesh(plankGeo_924, wood_922, planks_921);
Val dir_926 = J.M(J.M(J.M(b_918, N.clone, ref S[1872]), N.sub, ref S[1873], a_917), N.normalize, ref S[1874]);
Val q_927 = J.M((Val)new Three.Quaternion(), N.setFromUnitVectors, ref S[1875], (Val)new Three.Vector3(0d, 0d, 1d), dir_926);
{ double i_1079 = 0d;
for (; (i_1079 < planks_921); i_1079++) { { double t_1080 = ((i_1079 + 0.5d) / planks_921);
double sag_1081 = (Lib.Sin((t_1080 * Math.PI)) * 0d);
Val p_1082 = J.M(J.M(a_917, N.clone, ref S[1876]), N.lerp, ref S[1877], b_918, t_1080);
_ = J.Set(p_1082, N.y, ref S[1879], (J.Yn(p_1082, ref S[1878]) + ((-0.08d) - sag_1081)));
_ = J.M(pm_925, N.setMatrixAt, ref S[1880], i_1079, J.M((Val)new Three.Matrix4(), N.compose, ref S[1881], p_1082, J.M(J.M((Val)new Three.Quaternion(), N.copy, ref S[1882], q_927), N.multiply, ref S[1883], J.M((Val)new Three.Quaternion(), N.setFromAxisAngle, ref S[1884], (Val)new Three.Vector3(0d, 1d, 0d), ((J.N(J.C(R_896)) - 0.5d) * 0.08d))), (Val)new Three.Vector3(1d, 1d, 1d)));
} } }
_ = J.Set(pm_925, N.castShadow, ref S[1885], true);
_ = J.Set(pm_925, N.receiveShadow, ref S[1886], true);
_ = J.M(bridge_919, N.add, ref S[1887], pm_925);
Val side_928 = J.M(J.M((Val)new Three.Vector3(), N.crossVectors, ref S[1888], dir_926, (Val)new Three.Vector3(0d, 1d, 0d)), N.normalize, ref S[1889]);
{ Arr t98 = (kept357 ??= J.It(J.A((-1d), 1d))); for (int it98 = 0; it98 < t98.n; it98++) { Val sgn_1083 = t98.a[it98];
{ double posts_1084 = 7d;
{ double i_1086 = 0d;
for (; (i_1086 <= posts_1084); i_1086++) { { Val p_1087 = J.M(J.M(J.M(a_917, N.clone, ref S[1890]), N.lerp, ref S[1891], b_918, (i_1086 / posts_1084)), N.addScaledVector, ref S[1892], side_928, (J.N(sgn_1083) * 1.75d));
Val post_1088 = (Val)new Three.Mesh((Val)new Three.CylinderGeometry(0.11d, 0.13d, 1.5d, 6d), woodD_923);
_ = J.M(J.Get(post_1088, N.position, ref S[1893]), N.copy, ref S[1894], p_1087);
_ = J.Set(J.Tmp(out Val t99, J.Get(post_1088, N.position, ref S[1895])), N.y, ref S[1897], (J.Yn(t99, ref S[1896]) + 0.6d));
_ = J.Set(post_1088, N.castShadow, ref S[1898], true);
_ = J.M(bridge_919, N.add, ref S[1899], post_1088);
if (((i_1086 % 2d) == 0d)) { Val lamp_1089 = (Val)new Three.Mesh((Val)new Three.BoxGeometry(0.26d, 0.32d, 0.26d), (Val)new Three.MeshBasicMaterial(J.O(L81, 16765562d)));
_ = J.M(J.Get(lamp_1089, N.position, ref S[1900]), N.copy, ref S[1901], p_1087);
_ = J.Set(J.Tmp(out Val t100, J.Get(lamp_1089, N.position, ref S[1902])), N.y, ref S[1904], (J.Yn(t100, ref S[1903]) + 1.55d));
_ = J.M(bridge_919, N.add, ref S[1905], lamp_1089);
Val gl_1090 = M_fx.glowSprite_24((Val)(16756816d), 2.2d, 0.85d);
_ = J.M(J.Get(gl_1090, N.position, ref S[1906]), N.copy, ref S[1907], J.Get(lamp_1089, N.position, ref S[1908]));
_ = J.M(bridge_919, N.add, ref S[1909], gl_1090);
}
} } }
Val rope_1085 = (Val)new Three.Mesh((Val)new Three.CylinderGeometry(0.05d, 0.05d, len_920, 5d), woodD_923);
_ = J.M(J.M(J.M(J.Get(rope_1085, N.position, ref S[1910]), N.copy, ref S[1911], a_917), N.lerp, ref S[1912], b_918, 0.5d), N.addScaledVector, ref S[1913], side_928, (J.N(sgn_1083) * 1.75d));
_ = J.Set(J.Tmp(out Val t101, J.Get(rope_1085, N.position, ref S[1914])), N.y, ref S[1916], (J.Yn(t101, ref S[1915]) + 1.2d));
_ = J.M(J.Get(rope_1085, N.quaternion, ref S[1917]), N.setFromUnitVectors, ref S[1918], (Val)new Three.Vector3(0d, 1d, 0d), dir_926);
_ = J.M(bridge_919, N.add, ref S[1919], rope_1085);
} } }
_ = J.M(scene_893, N.add, ref S[1920], bridge_919);
{ Val gate_1091 = (Val)new Three.Group();
Val stoneG_1092 = M_shaders.patchLit_16((Val)new Three.MeshLambertMaterial(J.O(L84, 9078160d, true)));
Val at_1093 = J.M(J.M(b_918, N.clone, ref S[1921]), N.addScaledVector, ref S[1922], dir_926, (-1.2d));
_ = J.M(J.Get(gate_1091, N.position, ref S[1923]), N.copy, ref S[1924], at_1093);
_ = J.M(J.Get(gate_1091, N.quaternion, ref S[1925]), N.copy, ref S[1926], q_927);
{ Arr t102 = (kept358 ??= J.It(J.A((-1d), 1d))); for (int it102 = 0; it102 < t102.n; it102++) { Val sg_1096 = t102.a[it102];
{ Val pil_1097 = (Val)new Three.Mesh((Val)new Three.BoxGeometry(0.9d, 5.6d, 0.9d), stoneG_1092);
_ = J.M(J.Get(pil_1097, N.position, ref S[1927]), N.set, ref S[1928], (J.N(sg_1096) * 2.75d), 2.5d, 0d);
_ = J.Set(pil_1097, N.castShadow, ref S[1929], true);
_ = J.M(gate_1091, N.add, ref S[1930], pil_1097);
Val cap_1098 = (Val)new Three.Mesh((Val)new Three.BoxGeometry(1.2d, 0.4d, 1.2d), stoneG_1092);
_ = J.M(J.Get(cap_1098, N.position, ref S[1931]), N.set, ref S[1932], (J.N(sg_1096) * 2.75d), 5.45d, 0d);
_ = J.M(gate_1091, N.add, ref S[1933], cap_1098);
} } }
Val lintel_1094 = (Val)new Three.Mesh((Val)new Three.BoxGeometry(7d, 0.8d, 1.1d), stoneG_1092);
_ = J.Set(J.Get(lintel_1094, N.position, ref S[1935]), N.y, ref S[1936], 5.9d);
_ = J.Set(lintel_1094, N.castShadow, ref S[1937], true);
_ = J.M(gate_1091, N.add, ref S[1938], lintel_1094);
Val veil_1095 = (Val)new Three.Mesh((Val)new Three.PlaneGeometry(4.7d, 5.6d), (Val)new Three.ShaderMaterial(J.O(L85, true, false, Three.DoubleSide, Three.AdditiveBlending, false, J.O(L86, J.Get(M_shaders.U_3, N.uTime, ref S[1939])), "varying vec2 vUv; void main(){ vUv = uv; gl_Position = projectionMatrix * modelViewMatrix * vec4(position, 1.0); }", "uniform float uTime; varying vec2 vUv;\n        float n(vec2 p){ return sin(p.x * 3.1 + uTime * 0.7) * sin(p.y * 2.3 - uTime * 0.5) + sin((p.x + p.y) * 4.7 + uTime * 0.9) * 0.5; }\n        void main(){ float edge = smoothstep(0.0, 0.18, vUv.x) * smoothstep(1.0, 0.82, vUv.x) * smoothstep(0.0, 0.1, vUv.y) * smoothstep(1.0, 0.75, vUv.y);\n          float m = 0.45 + 0.3 * n(vUv * 3.0) + 0.15 * n(vUv * 7.0 + 3.0); gl_FragColor = vec4(mix(vec3(0.55, 0.65, 0.85), vec3(1.0, 0.92, 0.8), vUv.y) * m * edge * 1.4, 1.0); }")));
_ = J.Set(J.Get(veil_1095, N.position, ref S[1941]), N.y, ref S[1942], 2.75d);
_ = J.Set(veil_1095, N.renderOrder, ref S[1943], 17d);
_ = J.M(gate_1091, N.add, ref S[1944], veil_1095);
_ = J.Set(J.Get(gate_1091, N.userData, ref S[1946]), N.global, ref S[1947], true);
_ = J.M(scene_893, N.add, ref S[1948], gate_1091);
_ = J.Set(world_170, N.veil, ref S[1949], gate_1091);
}
lh_929 = (Val)new Three.Group();
Val lp_930 = P_148((Val)("home"), (-6d), (-3d), (-0.3d));
_ = J.M(J.Get(lh_929, N.position, ref S[1950]), N.copy, ref S[1951], lp_930);
Val white_931 = M_shaders.patchLit_16((Val)new Three.MeshLambertMaterial(J.O(L81, 15985369d)));
Val red_932 = M_shaders.patchLit_16((Val)new Three.MeshLambertMaterial(J.O(L81, 13129021d)));
Val stone_933 = M_shaders.patchLit_16((Val)new Three.MeshLambertMaterial(J.O(L81, 9078160d)));
Val roofM_934 = M_shaders.patchLit_16((Val)new Three.MeshLambertMaterial(J.O(L81, 3360878d)));
Val add_935(Val geo_1099, Val mat_1100, double y_1101, bool sh_1102) { Val m_1103 = (Val)new Three.Mesh(geo_1099, mat_1100);
_ = J.Set(J.Get(m_1103, N.position, ref S[1953]), N.y, ref S[1954], y_1101);
_ = J.Set(m_1103, N.castShadow, ref S[1955], sh_1102);
_ = J.Set(m_1103, N.receiveShadow, ref S[1956], true);
_ = J.M(lh_929, N.add, ref S[1957], m_1103);
return m_1103;
}
_ = add_935((Val)new Three.CylinderGeometry(3.3d, 3.7d, 1.4d, 14d), stone_933, 0.7d, true);
{ double i_1104 = 0d;
for (; (i_1104 < 5d); i_1104++) { { double r0_1105 = (2.9d - (i_1104 * 0.22d));
double r1_1106 = (r0_1105 - 0.22d);
_ = add_935((Val)new Three.CylinderGeometry(r1_1106, r0_1105, 2.6d, 14d), (J.T((i_1104 % 2d)) ? red_932 : white_931), (2.7d + (i_1104 * 2.6d)), true);
} } }
_ = add_935((Val)new Three.CylinderGeometry(2.7d, 2.2d, 0.4d, 14d), stone_933, 14.6d, true);
Val lampMat_936 = (Val)new Three.MeshBasicMaterial(J.O(L81, 3752540d));
_ = J.Set(world_170, N.lampMat, ref S[1958], lampMat_936);
_ = add_935((Val)new Three.CylinderGeometry(1.5d, 1.5d, 2.2d, 10d), lampMat_936, 15.9d, false);
_ = add_935((Val)new Three.ConeGeometry(2.3d, 2.2d, 10d), roofM_934, 18.1d, true);
Val door_937 = add_935((Val)new Three.BoxGeometry(1.3d, 2.3d, 0.3d), M_shaders.patchLit_16((Val)new Three.MeshLambertMaterial(J.O(L81, 5978662d))), 2.2d, true);
_ = J.M(J.Get(door_937, N.position, ref S[1959]), N.set, ref S[1960], (Lib.Sin(0.9d) * 3.05d), 2.2d, (Lib.Cos(0.9d) * 3.05d));
_ = J.Set(J.Get(door_937, N.rotation, ref S[1962]), N.y, ref S[1963], 0.9d);
Val beamMat_938 = (Val)new Three.MeshBasicMaterial(J.O(L87, 16769696d, true, 0.16d, Three.AdditiveBlending, false, Three.DoubleSide, false));
Val beams_939 = (Val)new Three.Group();
_ = J.Set(J.Get(beams_939, N.position, ref S[1965]), N.y, ref S[1966], 15.9d);
_ = J.Set(beams_939, N.visible, ref S[1967], false);
{ Arr t109 = (kept359 ??= J.It(J.A((-1d), 1d))); for (int it109 = 0; it109 < t109.n; it109++) { Val sgn_1107 = t109.a[it109];
{ Val c_1108 = (Val)new Three.Mesh((Val)new Three.ConeGeometry(7d, 90d, 16d, 1d, true), beamMat_938);
_ = J.Set(J.Get(c_1108, N.rotation, ref S[1969]), N.z, ref S[1970], ((J.N(sgn_1107) * Math.PI) / 2d));
_ = J.Set(J.Get(c_1108, N.position, ref S[1972]), N.x, ref S[1973], (J.N(sgn_1107) * 45d));
_ = J.M(beams_939, N.add, ref S[1974], c_1108);
} } }
_ = J.M(lh_929, N.add, ref S[1975], beams_939);
_ = J.Set(world_170, N.beams, ref S[1976], beams_939);
_ = J.Set(world_170, N.lighthouse, ref S[1977], lh_929);
_ = J.M(scene_893, N.add, ref S[1978], lh_929);
_ = J.M(colliders_155, N.push, ref S[1979], J.O(L71, J.X(lp_930, ref S[1980]), J.Z(lp_930, ref S[1981]), 3.9d, 30d));
Val prop_940(string name_1109, string id_1110, double lx_1111, double lz_1112, double s_1113, double ry_1114, double cr_1115) { Val p_1116 = P_148((Val)(id_1110), lx_1111, lz_1112, (-0.05d));
Val o_1117 = placeModel_168(scene_893, J.GetK(assets_894, name_1109), p_1116, s_1113, ry_1114, true);
if (J.T(cr_1115)) { _ = J.M(colliders_155, N.push, ref S[1982], J.O(L71, J.X(p_1116, ref S[1983]), J.Z(p_1116, ref S[1984]), cr_1115, (J.Yn(p_1116, ref S[1985]) + 6d)));
}
return o_1117;
}
_ = prop_940("barrel", "home", 0.9d, (-8.4d), 5d, 0d, 0.7d);
_ = prop_940("crate_A_big", "home", 2.2d, (-9.2d), 5d, 0.4d, 0.9d);
_ = prop_940("sack", "home", 1.2d, (-9.9d), 5d, 1d, 0d);
_ = prop_940("flag_blue", "home", (-1.5d), (-16d), 6d, 0d, 0d);
_ = prop_940("building_home_A_blue", "main", 15d, 27d, 7.5d, (-2.2d), 3.4d);
_ = prop_940("building_home_B_blue", "main", 22d, 22d, 7.5d, 2.6d, 3.4d);
_ = prop_940("building_well_blue", "main", 13d, 19d, 6d, 0d, 1.6d);
_ = prop_940("building_destroyed", "main", 23d, 31d, 7d, 1.1d, 3d);
_ = prop_940("wheelbarrow", "main", 10d, 24d, 5d, 2d, 0d);
_ = prop_940("crate_A_big", "main", 18d, 22d, 5d, 0.3d, 0.9d);
_ = prop_940("barrel", "main", 19.5d, 23d, 5d, 0d, 0.7d);
wm_941 = prop_940("building_windmill_blue", "main", (-14d), 30d, 9d, 0.5d, 3.2d);
_ = J.Set(world_170, N.windmill, ref S[1986], wm_941);
_ = J.Set(J.Get(wm_941, N.userData, ref S[1988]), N.blades, ref S[1989], J.A());
_ = J.M(wm_941, N.traverse, ref S[1990], J.F1((_207, o_1118) => { if (J.T(J.M(Lib.Regex("fan", "i"), N.test, ref S[1991], J.Get(o_1118, N.name, ref S[1992])))) { _ = J.M(J.Get(J.Get(wm_941, N.userData, ref S[1993]), N.blades, ref S[1994]), N.push, ref S[1995], o_1118);
}
return default(Val);
}));
{ double i_1119 = 0d;
for (; (i_1119 < 16d); i_1119++) { { Val c_1120 = J.M(J.GetK(assets_894, (J.T((i_1119 % 2d)) ? "cloud_big" : "cloud_small")), N.clone, ref S[1996], true);
_ = J.M(c_1120, N.traverse, ref S[1997], J.F1((_208, o_1123) => { if (J.T(J.Get(o_1123, N.isMesh, ref S[1998]))) { _ = J.Set(o_1123, N.material, ref S[1999], M_shaders.patchLit_16((Val)new Three.MeshLambertMaterial(J.O(L88, 16777215d, 5593702d))));
}
return default(Val);
}));
double a_1121 = (J.N(J.C(R_896)) * 6.28d);
double d_1122 = (180d + (J.N(J.C(R_896)) * 280d));
_ = J.M(J.Get(c_1120, N.position, ref S[2000]), N.set, ref S[2001], (Lib.Cos(a_1121) * d_1122), (8d + (J.N(J.C(R_896)) * 70d)), ((-60d) + (Lib.Sin(a_1121) * d_1122)));
_ = J.M(J.Get(c_1120, N.scale, ref S[2002]), N.setScalar, ref S[2003], (16d + (J.N(J.C(R_896)) * 22d)));
_ = J.Set(J.Get(c_1120, N.rotation, ref S[2005]), N.y, ref S[2006], (J.N(J.C(R_896)) * 6d));
_ = J.Set(J.Get(c_1120, N.userData, ref S[2008]), N.speed, ref S[2009], (0.4d + (J.N(J.C(R_896)) * 0.8d)));
_ = J.M(scene_893, N.add, ref S[2010], c_1120);
_ = J.M(J.Get(world_170, N.decoClouds, ref S[2011]), N.push, ref S[2012], c_1120);
} } }
return default(Val);
}
public static Val updateWorld_179(double dt_1124, double t_1125, Val pos_1126) { { Arr t115 = J.It(J.Get(world_170, N.scenery, ref S[2013])); for (int it115 = 0; it115 < t115.n; it115++) { Val o_1127 = t115.a[it115];
{ Val f_1128 = J.Get(J.Get(o_1127, N.userData, ref S[2014]), N.at, ref S[2015]);
_ = J.Set(o_1127, N.visible, ref S[2026], (Lib.Hypot((J.Xn(pos_1126, ref S[2021]) - J.Gn(f_1128, N.cx, ref S[2022])), (J.Zn(pos_1126, ref S[2023]) - J.N(J.Get(f_1128, N.cz, ref S[2024])))) < J.N(J.Add((Val)(620d), J.Get(f_1128, N.R, ref S[2025])))));
} } }
{ Arr t116 = J.It(J.Get(world_170, N.decoClouds, ref S[2027])); for (int it116 = 0; it116 < t116.n; it116++) { Val c_1129 = t116.a[it116];
{ _ = J.Set(J.Tmp(out Val t117, J.Get(c_1129, N.position, ref S[2028])), N.x, ref S[2032], (J.Xn(t117, ref S[2029]) + (J.Gn(J.Get(c_1129, N.userData, ref S[2030]), N.speed, ref S[2031]) * dt_1124)));
if ((J.Xn(J.Get(c_1129, N.position, ref S[2035]), ref S[2036]) > 400d)) { _ = J.Set(J.Get(c_1129, N.position, ref S[2038]), N.x, ref S[2039], (-400d));
}
if (((double)(J.I(J.N((J.T(out Val t119, J.Get(world_170, N.tick, ref S[2040])) ? t119 : (Val)(0d)))) & J.I(15d)) == 0d)) { _ = J.Set(c_1129, N.visible, ref S[2058], !J.T(J.M((Val)J.A0().AddAll(ISLANDS_128).AddAll(SCENERY_130), N.some, ref S[2041], J.F1((_210, isl_1130) => (Val)((Lib.Hypot((J.Xn(J.Get(c_1129, N.position, ref S[2050]), ref S[2051]) - J.Gn(isl_1130, N.cx, ref S[2052])), (J.Zn(J.Get(c_1129, N.position, ref S[2053]), ref S[2054]) - J.N(J.Get(isl_1130, N.cz, ref S[2055])))) < ((J.N(J.Get(isl_1130, N.R, ref S[2056])) * J.N((J.T(out Val t121, J.Get(isl_1130, N.S, ref S[2057])) ? t121 : (Val)(1d)))) + 55d)))))));
}
} } }
if (((double)(J.I(J.N(J.Set(world_170, N.tick, ref S[2060], J.Add((J.T(out Val t122, J.Get(world_170, N.tick, ref S[2059])) ? t122 : (Val)(0d)), (Val)(1d))))) & J.I(63d)) == 0d)) { _ = mowFar_177(pos_1126);
}
{ Arr t123 = J.It(J.Get(world_170, N.grassMeshes, ref S[2061])); for (int it123 = 0; it123 < t123.n; it123++) { Val gm_1131 = t123.a[it123];
{ _ = J.Set(gm_1131, N.visible, ref S[2078], (Lib.Hypot((J.Xn(pos_1126, ref S[2070]) - J.Xn(J.Get(gm_1131, N.userData, ref S[2071]), ref S[2072])), (J.Zn(pos_1126, ref S[2073]) - J.Zn(J.Get(gm_1131, N.userData, ref S[2074]), ref S[2075]))) < J.N(J.Add(J.Get(J.Get(gm_1131, N.userData, ref S[2076]), N.R, ref S[2077]), (Val)(120d)))));
if (J.T(J.Get(gm_1131, N.visible, ref S[2079]))) { _ = M_shaders.thinGrass_34(gm_1131, pos_1126);
}
} } }
if (((double)(J.I(J.N(J.Get(world_170, N.tick, ref S[2080]))) & J.I(7d)) == 0d)) { _ = M_flora.thinTrees_23(pos_1126);
}
_ = J.Set(J.Get(world_170, N.lake, ref S[2084]), N.visible, ref S[2085], (J.N(J.Get(LAKE_86, N.level, ref S[2083])) > (-8d)));
_ = J.Set(J.Get(J.Get(world_170, N.lake, ref S[2090]), N.position, ref S[2091]), N.y, ref S[2092], J.Add(J.Y(MIST_77, ref S[2088]), J.Get(LAKE_86, N.level, ref S[2089])));
if (J.T(J.Get(J.Get(world_170, N.beams, ref S[2093]), N.visible, ref S[2094]))) { if (J.T(J.Get(world_170, N.beamLock, ref S[2095]))) { _ = J.Set(J.Tmp(out Val t126, J.Get(J.Get(world_170, N.beams, ref S[2096]), N.rotation, ref S[2097])), N.y, ref S[2105], (J.Yn(t126, ref S[2098]) + (Lib.Atan2(Lib.Sin((-J.Yn(J.Get(J.Get(world_170, N.beams, ref S[2099]), N.rotation, ref S[2100]), ref S[2101]))), Lib.Cos((-J.Yn(J.Get(J.Get(world_170, N.beams, ref S[2102]), N.rotation, ref S[2103]), ref S[2104])))) * Lib.Min(1d, dt_1124))));
} else { _ = J.Set(J.Tmp(out Val t127, J.Get(J.Get(world_170, N.beams, ref S[2106]), N.rotation, ref S[2107])), N.y, ref S[2109], (J.Yn(t127, ref S[2108]) + (dt_1124 * 0.5d)));
}
}
return default(Val);
}
}
}
