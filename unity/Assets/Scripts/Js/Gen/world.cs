// Written by unity/tools/translate from src/world.js. Do not edit: change the browser game and run the tool again.
#pragma warning disable
using System;
using Unity.IL2CPP.CompilerServices;

namespace Wisp.Js {
[Il2CppSetOption(Option.NullChecks, false), Il2CppSetOption(Option.ArrayBoundsChecks, false)]
public static class M_world {
static readonly Site[] S = new Site[2088];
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
static readonly Lit L58 = new Lit(N.down, N.holl, N.fair, N.reed, N.wick, N.gliss, N.glissW, N.glight, N.mum, N.mumW, N.mplay, N.sspin, N.span, N.spanN, N.spanP, N.spanW, N.shoak, N.sway, N.swayN, N.swayW, N.swayP, N.skiln, N.slip, N.slipN, N.slipS, N.slipW, N.lode, N.lodeN, N.lstar, N.tround, N.trun, N.trunN, N.trunW, N.wool, N.woolW, N.wbarn, N.weir, N.weirN, N.weirW, N.wstair, N.tind, N.tindN, N.tindW, N.tgran, N.year, N.yearW, N.yalm, N.ring, N.ringW, N.rgyre, N.roll, N.rollW, N.rmill, N.tee, N.teeW, N.tscale, N.bbell, N.bub, N.bubW, N.cspore, N.cap, N.capW, N.echo, N.pkal, N.prism, N.prismW, N.stower, N.dpyr, N.bkeep, N.tgrotto, N.rvault, N.cforge, N.ctower, N.storm, N.stormW, N.spire, N.dune, N.moon, N.moonN, N.moonW, N.moonE, N.bloom, N.sun, N.shell, N.keep, N.tide, N.clock, N.clockisle, N.rime, N.cinder, N.cspout, N.craft, N.chollow, N.home, N.main, N.perch, N.step1, N.step2, N.crown, N.mist, N.ledge, N.hush, N.h1, N.h2, N.h3, N.h4, N.arena, N.gale, N.gc1, N.gc2, N.gc3, N.dusk);
static readonly Lit L59 = new Lit(N.home, N.main, N.mist, N.down, N.holl, N.fair, N.reed, N.wick, N.gale, N.dusk, N.hush);
static readonly Lit L60 = new Lit(N.broad, N.pine, N.every);
static readonly Lit L61 = new Lit(N.dune, N.bub, N.rime, N.gliss, N.cinder, N.prism, N.sun, N.shell, N.tide, N.moon);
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
public static Val byId_130;
public static Val REGION_131;
public static Val LEVELS_133;
public static double CELL_140;
public static Val NONE_141;
public static Val near_142;
public static Val LANES_152;
public static Val colliders_154;
public static Val ramps_155;
public static Val PAL_158;
public static Val tmpC_160;
public static Val FOREST_162;
public static Val GROUND_OF_163;
public static Val FULL_164;
public static Val world_169;
public static Val FA_170;
static Arr kept339;
static Arr kept340;
static Arr kept341;
static Arr kept342;
static Arr kept343;
static Arr kept344;
static Arr kept345;
static Arr kept346;
static Arr kept347;
static Arr kept348;
static Arr kept349;
static Arr kept350;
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
static Val regionAt_136_c; public static Val regionAt_136_v { get { if (!J.NN(regionAt_136_c)) regionAt_136_c = J.F3((_, a0, a1, a2) => regionAt_136(J.N(a0), J.N(a1), a2)); return regionAt_136_c; } }
static Val groundAt_144_c; public static Val groundAt_144_v { get { if (!J.NN(groundAt_144_c)) groundAt_144_c = J.F3((_, a0, a1, a2) => groundAt_144(J.N(a0), J.N(a1), (J.Def(a2) ? J.N(a2) : 1000000000d))); return groundAt_144_c; } }
static Val P_147_c; public static Val P_147_v { get { if (!J.NN(P_147_c)) P_147_c = J.F4((_, a0, a1, a2, a3) => P_147(a0, J.N(a1), J.N(a2), (J.Def(a3) ? J.N(a3) : 0d))); return P_147_c; } }
static Val worldKey_172_c; public static Val worldKey_172_v { get { if (!J.NN(worldKey_172_c)) worldKey_172_c = J.F1((_, a0) => worldKey_172(a0)); return worldKey_172_c; } }
internal static bool begun;
// As before the first start: nothing of the last one is held on to.
public static void Again() { begun = false; HX_20 = default(Val); HZ_21 = default(Val); HV_22 = default(Val); SC_28 = default(double); MAIN_29 = default(Val); CINDER_30 = default(Val); CSPOUT_31 = default(Val); CRAFT_32 = default(Val); CHOLLOW_33 = default(Val); CINDER_ISLES_34 = default(Val); RIME_35 = default(Val); CLOCK_36 = default(Val); BLOOM_38 = default(Val); BMESAS_39 = default(Val); MOON_40 = default(Val); MOON_ISLETS_41 = default(Val); SPIRE_42 = default(Val); DUNE_43 = default(Val); DPITS_44 = default(Val); STORM_45 = default(Val); ROLL_46 = default(Val); RING_47 = default(Val); YEAR_48 = default(Val); TIND_49 = default(Val); WOOL_50 = default(Val); TRUN_51 = default(Val); LODE_52 = default(Val); SWAY_53 = default(Val); GLISS_54 = default(Val); MUM_55 = default(Val); SPAN_56 = default(Val); SLIP_57 = default(Val); WEIR_58 = default(Val); TEE_59 = default(Val); BUB_60 = default(Val); CAP_61 = default(Val); ECHO_62 = default(Val); PRISM_63 = default(Val); SOLO_64 = default(Val); SHELL_65 = default(Val); SUN_66 = default(Val); SCOURTS_67 = default(Val); TIDE_68 = default(Val); TSHRINES_69 = default(Val); TBARS_70 = default(Val); TSEA_71 = default(Val); CTOWERS_72 = default(Val); CPIVOT_73 = default(Val); RLAKE_74 = default(Val); RMESA_75 = default(Val); RSPIRE_76 = default(Val); MIST_77 = default(Val); HUSH_78 = default(Val); GALE_79 = default(Val); DUSK_80 = default(Val); CRESTS_81 = default(Val); HUSH_TIERS_82 = default(Val); ARENA_R_83 = default(double); ARENA_Y_84 = default(double); POND_85 = default(Val); LAKE_86 = default(Val); WATERS_87 = default(Val); YR_88 = default(Val); TF_91 = default(Val); WF_92 = default(Val); WO_93 = default(Val); TR_95 = default(Val); LD_96 = default(Val); SD_98 = default(Val); MF_100 = default(Val); MUM_BARE_101 = default(Val); GL_104 = default(Val); glissRects_105 = default(Val); SP_110 = default(Val); SW_112 = default(Val); WICK_117 = default(Val); REED_120 = default(Val); DOWN_122 = default(Val); HOLL_124 = default(Val); FAIR_126 = default(Val); ISLANDS_128 = default(Val); ROADS_129 = default(Val); byId_130 = default(Val); REGION_131 = default(Val); LEVELS_133 = default(Val); CELL_140 = default(double); NONE_141 = default(Val); near_142 = default(Val); LANES_152 = default(Val); colliders_154 = default(Val); ramps_155 = default(Val); PAL_158 = default(Val); tmpC_160 = default(Val); FOREST_162 = default(Val); GROUND_OF_163 = default(Val); FULL_164 = default(Val); world_169 = default(Val); FA_170 = default(Val); }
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
HUSH_TIERS_82 = J.M(J.A(200d, 164d, 128d, 92d), N.map, ref S[1], J.F2((_1, deg_210, k_211) => J.O(L8, ("h" + J.S(J.Add(k_211, (Val)(1d)))), (Lib.Cos(((J.N(deg_210) * Math.PI) / 180d)) * 30d), (Lib.Sin(((J.N(deg_210) * Math.PI) / 180d)) * 30d), (6.5d * J.N(J.Add(k_211, (Val)(1d)))), 7.5d)));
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
{ Val L_279 = J.Get(GL_104, N.light, ref S[4]);
Val y_280 = J.Get(GL_104, N.@base, ref S[5]);
_ = Lib.Object_assign(J.Get(GL_104, N.rinks, ref S[6]), J.O(L33, J.O(L34, (J.Xn(L_279, ref S[7]) - 10.5d), (J.Zn(L_279, ref S[8]) + 2d), y_280, J.A("......P", ".......", "ooooooo", ".......", "#...B..", ".......", ".......")), J.O(L34, (J.Xn(L_279, ref S[9]) - 10.5d), (J.Zn(L_279, ref S[10]) - 25d), J.Add(y_280, J.Get(L_279, N.F1, ref S[11])), J.A("..B#...", ".......", "#...#..", "..#....", "...#...", ".......", ".......")), J.O(L34, (J.Xn(L_279, ref S[12]) - 10.5d), (J.Zn(L_279, ref S[13]) + 5d), J.Add(y_280, J.Get(L_279, N.F2, ref S[14])), J.A(".....B.", ".......", "...P...", "..#.#..", "P...#.B", ".......", "......."))));
}
glissRects_105 = (Val)J.O0();
SP_110 = J.O(L35, 1.5d, J.O(L12, 28d, (-2d), 8d, 14d), J.O(L12, (-22d), 4d, 12d, 8d), J.O(L12, (-10d), (-24d), 3.2d, 8d), J.O(L1, 12d, 22d), J.O(L1, (-20d), 24d), J.A(J.A(0d, 36d, 8d), J.A(12d, 22d, 6d), J.A((-10d), (-24d), 19d), J.A((-20d), 24d, 10d), J.A(4d, 6d, 6d), J.A(0d, (-40d), 6d)));
SW_112 = J.O(L36, 1.5d, J.O(L1, 26d, (-4d)), J.O(L1, (-20d), (-16d)), J.O(L1, (-12d), 22d), J.A(J.A(26d, (-4d), 13d), J.A((-20d), (-16d), 11d), J.A(0d, (-36d), 8d), J.A((-36d), 0d, 8d), J.A((-12d), 22d, 6d)));
WICK_117 = J.O(L37, 4d, 12d, (-385d), 104d, J.O(L1, (-52d), (-46d)), J.O(L12, 58d, (-40d), 17d, 17d), J.O(L1, 0d, (-4d)), J.O(L1, 0d, 78d), J.O(L1, 46d, 22d), "main", J.A(J.A((-52d), 26d, 26d, 17d, 0.3d), J.A(30d, 56d, 21d, 12d, (-0.4d)), J.A((-20d), 62d, 13d, 9d, 0.2d)), J.A(J.A(8d, 40d), J.A(44d, 38d), J.A(78d, 16d), J.A(84d, (-18d)), J.A(44d, (-70d)), J.A(8d, (-82d)), J.A((-28d), (-76d)), J.A((-78d), (-34d)), J.A((-86d), 6d), J.A((-76d), 44d), J.A((-34d), 50d)));
REED_120 = J.O(L38, 500d, 0d, 20d, 152d, J.O(L12, (-114d), 0d, 27d, 2.6d), J.O(L12, 74d, (-74d), 13d, 8d), J.O(L12, 56d, 64d, 5.2d, 25d), J.A(J.A((-22d), (-60d), 10d, 2.4d), J.A(8d, 40d, 11d, 2.8d), J.A(106d, 4d, 11d, 4.5d), J.A((-46d), 90d, 10d, 2.2d), J.A((-72d), (-92d), 9d, 3d), J.A(18d, (-116d), 9d, 2.6d), J.A(112d, 74d, 8d, 2.2d), J.A(56d, 64d, 9d, 1.4d), J.A(16d, 116d, 8d, 2d)));
DOWN_122 = J.O(L39, (-474d), 4d, 60d, 160d, J.O(L3, 124d, 0d, 20d), J.O(L1, (-10d), (-6d)), J.O(L3, (-74d), 62d, 40d));
HOLL_124 = J.O(L40, 20d, (-2d), 432d, 112d, 4.4d, J.O(L12, 0d, (-80d), 24d, 7.4d), J.O(L12, 0d, 34d, 11d, 0.9d), J.A(J.A((-44d), (-18d), 8d, 6.2d), J.A(38d, (-10d), 7d, 5.9d), J.A((-36d), 52d, 8d, 6.2d), J.A(46d, 50d, 8d, 6.3d), J.A(4d, (-30d), 6d, 5.7d)));
FAIR_126 = J.O(L41, 300d, 8d, (-430d), 92d);
ISLANDS_128 = (Val)J.A0().Add(J.O(L42, "home", 0d, 0d, 0d, 19d, 16d, 1d, 0.07d, 1d, J.F2((_2, x_391, z_392) => (Val)((((fbm_25(((J.N(x_391) * 0.09d) + 3d), (J.N(z_392) * 0.09d)) - 0.5d) * 0.9d) + (1.5d * g_26(J.N(J.Add(x_391, (Val)(6d))), J.N(J.Add(z_392, (Val)(3d))), 5d))))), J.A(J.A(J.A(4d, 9d), J.A(1d, 2d), J.A(0d, (-8d)), J.A(0d, (-19d))), J.A(J.A(1d, 2d), J.A((-4d), (-1d)))))).Add(J.O(L42, "keep", 5d, 0.1d, 25d, 8.5d, 9d, 5d, 0.06d, 1d, J.F2((_3, x_393, z_394) => (Val)((0.3d * g_26(J.N(x_393), J.N(z_394), 5d)))), J.A(J.A(J.A(0d, (-8.5d)), J.A(0d, 0d))))).Add(J.O(L43, "main", SC_28, J.X(MAIN_29, ref S[15]), J.Y(MAIN_29, ref S[16]), J.Z(MAIN_29, ref S[17]), 52d, 34d, 2d, 0.09d, 1d, J.F2((_4, x_395, z_396) => (Val)((((((((fbm_25(((J.N(x_395) * 0.045d) + 10d), ((J.N(z_396) * 0.045d) + 3d)) - 0.5d) * 2.2d) + (13d * g_26(J.N(J.Add(x_395, (Val)(26d))), J.N(J.Add(z_396, (Val)(8d))), 11d))) + (2.4d * sstep_27(13d, 8d, Lib.Hypot(J.N(x_395), J.N(z_396))))) - (3.2d * g_26((J.N(x_395) - 24d), (J.N(z_396) - 12d), 7d))) + (4d * g_26((J.N(x_395) - 22d), J.N(J.Add(z_396, (Val)(30d))), 9d))) + (3d * g_26(J.N(J.Add(x_395, (Val)(4d))), J.N(J.Add(z_396, (Val)(40d))), 10d))))), J.A(J.A(J.A(0d, 52d), J.A(2d, 40d), J.A(5d, 30d), J.A(2d, 16d), J.A(0d, 8d)), J.A(J.A(2d, 16d), J.A((-10d), 10d), J.A((-18d), 2d), J.A((-24d), (-6d))), J.A(J.A(0d, (-8d)), J.A(2d, (-22d)), J.A((-2d), (-36d))), J.A(J.A(4d, (-6d)), J.A(14d, (-18d)), J.A(20d, (-27d))), J.A(J.A(5d, 30d), J.A(13d, 26d))))).Add(J.O(L42, "perch", ((J.Xn(MAIN_29, ref S[18]) - (26d * SC_28)) - 38d), 9d, ((J.Zn(MAIN_29, ref S[19]) - (8d * SC_28)) - 2d), 8d, 9d, 3d, 0.1d, 1d, J.F2((_5, x_397, z_398) => (Val)((((fbm_25((J.N(x_397) * 0.2d), (J.N(z_398) * 0.2d)) - 0.5d) * 0.6d) + (0.8d * g_26(J.N(x_397), J.N(z_398), 3d))))), J.A())).Add(J.O(L42, "step1", ((J.Xn(MAIN_29, ref S[20]) + (30d * SC_28)) + 3d), 8.4d, ((J.Zn(MAIN_29, ref S[21]) + (24d * SC_28)) - 2d), 2.7d, 3.5d, 4d, 0.12d, 0d, J.F0((_6) => (Val)(0d)), J.A())).Add(J.O(L42, "step2", ((J.Xn(MAIN_29, ref S[22]) + (30d * SC_28)) + 7d), 11.1d, ((J.Zn(MAIN_29, ref S[23]) + (24d * SC_28)) - 9d), 2.7d, 3.5d, 5d, 0.12d, 0d, J.F0((_7) => (Val)(0d)), J.A())).Add(J.O(L42, "crown", ((J.Xn(MAIN_29, ref S[24]) + (30d * SC_28)) + 1d), 13.6d, ((J.Zn(MAIN_29, ref S[25]) + (24d * SC_28)) - 16d), 6d, 7d, 6d, 0.1d, 1d, J.F2((_8, x_399, z_400) => (Val)((0.7d * g_26(J.N(x_399), J.N(z_400), 2.5d)))), J.A())).Add(J.O(L43, "mist", SC_28, J.X(MIST_77, ref S[26]), J.Y(MIST_77, ref S[27]), J.Z(MIST_77, ref S[28]), 44d, 30d, 7d, 0.09d, 1d, J.F2((_9, x_401, z_402) => { double d_403 = Lib.Hypot(J.N(x_401), J.N(z_402));
return (Val)(((((((fbm_25(((J.N(x_401) * 0.05d) + 30d), ((J.N(z_402) * 0.05d) + 8d)) - 0.5d) * 2d) - (7.5d * sstep_27(19d, 12d, d_403))) + (8.3d * sstep_27(6.5d, 3.2d, d_403))) + (5d * g_26((J.N(x_401) - 24d), J.N(J.Add(z_402, (Val)(22d))), 8d))) + (3.5d * g_26(J.N(J.Add(x_401, (Val)(20d))), (J.N(z_402) - 26d), 9d))));
}), J.A(J.A(J.A((-44d), 0d), J.A((-32d), 2d), J.A((-24d), 5d)), J.A(J.A((-24d), 5d), J.A((-20d), 17d), J.A((-6d), 26d), J.A(4d, 28d)), J.A(J.A((-24d), 5d), J.A((-22d), (-10d)), J.A((-12d), (-24d)), J.A(0d, (-30d)), J.A(14d, (-27d)))))).Add(J.O(L43, "hush", SC_28, J.X(HUSH_78, ref S[29]), J.Y(HUSH_78, ref S[30]), J.Z(HUSH_78, ref S[31]), 34d, 26d, 9d, 0.08d, 1d, J.F2((_10, x_404, z_405) => (Val)((((fbm_25(((J.N(x_404) * 0.06d) + 50d), ((J.N(z_405) * 0.06d) + 9d)) - 0.5d) * 1.6d) + (1.4d * sstep_27(10d, 5d, Lib.Hypot(J.N(x_404), J.N(z_405))))))), J.A(J.A(J.A((-34d), 0d), J.A((-24d), 0d), J.A((-15d), (-2d)))))).AddAll(J.M(HUSH_TIERS_82, N.map, ref S[32], J.F2((_11, t_406, k_407) => J.O(L42, J.Get(t_406, N.id, ref S[33]), (J.Xn(HUSH_78, ref S[34]) + J.Gn(t_406, N.lx, ref S[35])), (J.Yn(HUSH_78, ref S[36]) + J.Yn(t_406, ref S[37])), J.Add(J.Z(HUSH_78, ref S[38]), J.Get(t_406, N.lz, ref S[39])), J.Get(t_406, N.R, ref S[40]), 6d, J.Add((Val)(30d), k_407), 0.09d, 1d, J.F2((_12, x_408, z_409) => (Val)((0.4d * g_26(J.N(x_408), J.N(z_409), 3d)))), J.A())))).Add(J.O(L43, "arena", SC_28, J.X(HUSH_78, ref S[41]), (J.Yn(HUSH_78, ref S[42]) + ARENA_Y_84), J.Z(HUSH_78, ref S[43]), 15d, 9d, 15d, 0.04d, 1d, J.F2((_13, x_410, z_411) => (Val)(((fbm_25((J.N(x_410) * 0.2d), (J.N(z_411) * 0.2d)) - 0.5d) * 0.3d))), J.A())).Add(J.O(L43, "gale", SC_28, J.X(GALE_79, ref S[44]), J.Y(GALE_79, ref S[45]), J.Z(GALE_79, ref S[46]), 40d, 30d, 16d, 0.09d, 1d, J.F2((_14, x_412, z_413) => (Val)(((((fbm_25(((J.N(x_412) * 0.05d) + 70d), ((J.N(z_413) * 0.05d) + 4d)) - 0.5d) * 2.6d) + (4.5d * g_26(J.N(J.Add(x_412, (Val)(24d))), (J.N(z_413) - 14d), 11d))) + (2d * sstep_27(11d, 7d, Lib.Hypot(J.N(x_412), J.N(z_413))))))), J.A(J.A(J.A(40d, 0d), J.A(26d, 0d), J.A(10d, 0d)), J.A(J.A(10d, 0d), J.A((-4d), (-6d)), J.A((-7d), (-9d))), J.A(J.A(10d, 0d), J.A(14d, 9d), J.A(15d, 15d)), J.A(J.A(14d, 9d), J.A(24d, 8d))))).AddAll(J.M(CRESTS_81, N.map, ref S[47], J.F2((_15, c_414, k_415) => J.O(L42, J.Get(c_414, N.id, ref S[48]), (J.Xn(GALE_79, ref S[49]) + J.Gn(c_414, N.lx, ref S[50])), (J.Yn(GALE_79, ref S[51]) + J.Yn(c_414, ref S[52])), J.Add(J.Z(GALE_79, ref S[53]), J.Get(c_414, N.lz, ref S[54])), J.Get(c_414, N.R, ref S[55]), 6d, J.Add((Val)(40d), k_415), 0.09d, 1d, J.F2((_16, x_416, z_417) => (Val)((0.4d * g_26(J.N(x_416), J.N(z_417), 3d)))), J.A())))).Add(J.O(L43, "dusk", SC_28, J.X(DUSK_80, ref S[56]), J.Y(DUSK_80, ref S[57]), J.Z(DUSK_80, ref S[58]), 42d, 28d, 17d, 0.09d, 1d, J.F2((_17, x_418, z_419) => (Val)((((fbm_25(((J.N(x_418) * 0.06d) + 90d), ((J.N(z_419) * 0.06d) + 2d)) - 0.5d) * 1.8d) + (2.6d * g_26(J.N(x_418), (J.N(z_419) - 33d), 8d))))), J.A(J.A(J.A(0d, (-42d)), J.A(0d, (-31d)), J.A(0d, (-19d)), J.A(0d, (-6d))), J.A(J.A(0d, (-19d)), J.A((-10d), (-12d)), J.A((-18d), (-9d)), J.A((-26d), (-6d))), J.A(J.A(0d, (-19d)), J.A(9d, (-10d)), J.A(17d, (-4d)), J.A(26d, 2d)), J.A(J.A(0d, (-6d)), J.A((-4d), 14d), J.A(2d, 24d), J.A(0d, 33d))))).Add(J.O(L44, "cinder", SC_28, J.X(CINDER_30, ref S[59]), J.Y(CINDER_30, ref S[60]), J.Z(CINDER_30, ref S[61]), 44d, 34d, 61d, 0.1d, 0d, "cinder", J.F2((_18, x_420, z_421) => (Val)(((((((fbm_25(((J.N(x_420) * 0.06d) + 11d), ((J.N(z_421) * 0.06d) + 5d)) - 0.5d) * 2.4d) + (3d * sstep_27(13d, 6d, Lib.Hypot(J.N(x_420), J.N(z_421))))) + (9d * g_26(J.N(J.Add(x_420, (Val)(30d))), J.N(J.Add(z_421, (Val)(22d))), 7d))) + (6d * g_26((J.N(x_420) - 33d), J.N(J.Add(z_421, (Val)(18d))), 6d))) + (2.5d * g_26((J.N(x_420) - 18d), (J.N(z_421) - 26d), 8d))))), J.A(J.A(J.A(0d, 44d), J.A(0d, 30d), J.A(2d, 18d), J.A(0d, 8d)), J.A(J.A(0d, 8d), J.A((-14d), (-6d)), J.A((-26d), (-14d))), J.A(J.A(0d, 8d), J.A(14d, (-6d)), J.A(26d, (-14d))), J.A(J.A(0d, 8d), J.A(0d, (-20d)), J.A(0d, (-32d)))))).Add(J.O(L44, "rime", SC_28, J.X(RIME_35, ref S[62]), J.Y(RIME_35, ref S[63]), J.Z(RIME_35, ref S[64]), 46d, 34d, 71d, 0.08d, 0d, "rime", J.F2((_19, x_422, z_423) => { double dl_424 = Lib.Hypot((J.N(x_422) - J.Xn(RLAKE_74, ref S[65])), (J.N(z_423) - J.Zn(RLAKE_74, ref S[66])));
return (Val)(((((((((fbm_25(((J.N(x_422) * 0.06d) + 51d), ((J.N(z_423) * 0.06d) + 3d)) - 0.5d) * 1.8d) + (2d * sstep_27(11d, 5d, Lib.Hypot(J.N(x_422), J.N(z_423))))) - (4.2d * sstep_27((J.Gn(RLAKE_74, N.r, ref S[67]) + 2d), (J.Gn(RLAKE_74, N.r, ref S[68]) - 1d), dl_424))) + (4.2d * sstep_27(J.N(J.Add(J.Get(RLAKE_74, N.isle, ref S[69]), (Val)(1.5d))), (J.N(J.Get(RLAKE_74, N.isle, ref S[70])) - 0.5d), dl_424))) + (4d * g_26(J.N(J.Add(x_422, (Val)(22d))), J.N(J.Add(z_423, (Val)(30d))), 7d))) + (3.5d * g_26((J.N(x_422) - 24d), (J.N(z_423) - 30d), 8d))) + (2.5d * g_26(J.N(J.Add(x_422, (Val)(34d))), (J.N(z_423) - 24d), 6d))));
}), J.A(J.A(J.A(0d, 46d), J.A(0d, 30d), J.A(0d, 8d)), J.A(J.A(0d, (-6d)), J.A(0d, (-24d)), J.A(0d, (-40d))), J.A(J.A((-6d), 2d), J.A((-18d), (-2d))), J.A(J.A(6d, 2d), J.A(12d, 2d)), J.A(J.A(0d, 22d), J.A((-12d), 20d))))).Add(J.O(L45, "clock", SC_28, J.X(CLOCK_36, ref S[71]), J.Y(CLOCK_36, ref S[72]), J.Z(CLOCK_36, ref S[73]), 40d, 34d, 81d, 0.08d, 1d, 0.62d, "clock", J.F2((_20, x_425, z_426) => (Val)((((((fbm_25(((J.N(x_425) * 0.07d) + 61d), ((J.N(z_426) * 0.07d) + 9d)) - 0.5d) * 1.6d) + (1.6d * sstep_27(10d, 5d, Lib.Hypot(J.N(x_425), J.N(z_426))))) + (3d * g_26(J.N(J.Add(x_425, (Val)(20d))), (J.N(z_426) - 26d), 6d))) + (2.5d * g_26((J.N(x_425) - 26d), (J.N(z_426) - 22d), 5d))))), J.A(J.A(J.A(0d, 40d), J.A(0d, 24d), J.A(0d, 7d)), J.A(J.A((-6d), 0d), J.A((-18d), (-2d))), J.A(J.A(6d, 0d), J.A(18d, (-2d))), J.A(J.A(0d, (-7d)), J.A(0d, (-26d)))))).Add(J.O(L44, "tide", SC_28, J.X(TIDE_68, ref S[74]), J.Y(TIDE_68, ref S[75]), J.Z(TIDE_68, ref S[76]), 44d, 30d, 91d, 0.04d, 0d, "tide", J.F2((_21, x_427, z_428) => { double r_429 = Lib.Hypot(J.N(x_427), J.N(z_428));
double bar_430 = 0d;
{ Arr t1 = J.It(TBARS_70); for (int it1 = 0; it1 < t1.n; it1++) { Val b_433 = t1.a[it1];
{ { double k_434 = 1d;
for (; (k_434 < J.Len(b_433)); k_434++) { { _ = (bar_430 = Lib.Max(bar_430, (1d - sstep_27(1.2d, 2.6d, tseg_37(J.N(x_427), J.N(z_428), J.At(b_433, (k_434 - 1d)), J.At(b_433, k_434))))));
} } }
} } }
double cw_431 = (1d - sstep_27(1.4d, 2.6d, tseg_37(J.N(x_427), J.N(z_428), J.A(0d, 40d), J.A(0d, 11d))));
double rock_432 = 0d;
{ Arr t2 = J.It(TSHRINES_69); for (int it2 = 0; it2 < t2.n; it2++) { Val t_435 = t2.a[it2];
{ _ = (rock_432 = Lib.Max(rock_432, sstep_27(5.5d, 3.4d, Lib.Hypot((J.N(x_427) - J.Xn(t_435, ref S[77])), (J.N(z_428) - J.Zn(t_435, ref S[78]))))));
} } }
return (Val)(Lib.Max(Lib.Max(Lib.Max(J.N(J.Add(J.Add(J.Add(J.Get(TSEA_71, N.bed, ref S[79]), (Val)(((fbm_25(((J.N(x_427) * 0.08d) + 7d), ((J.N(z_428) * 0.08d) + 3d)) - 0.5d) * 0.6d))), (Val)((6.2d * sstep_27(13d, 7d, r_429)))), (Val)((6.6d * sstep_27(32d, 36d, r_429))))), J.N(J.Add(J.Add(J.Get(TSEA_71, N.bed, ref S[80]), (Val)((2.4d * bar_430))), (Val)(((fbm_25((J.N(x_427) * 0.3d), (J.N(z_428) * 0.3d)) - 0.5d) * 0.2d))))), J.N(J.Add(J.Get(TSEA_71, N.bed, ref S[81]), (Val)((5.2d * cw_431))))), J.N(J.Add(J.Get(TSEA_71, N.bed, ref S[82]), (Val)((7.4d * rock_432))))));
}), J.A())).Add(J.O(L46, "shell", J.X(SHELL_65, ref S[83]), J.Y(SHELL_65, ref S[84]), J.Z(SHELL_65, ref S[85]), 46d, 40d, 137d, 0.05d, 0d, "shell", J.F2((_22, x_436, z_437) => (Val)((((fbm_25(((J.N(x_436) * 0.07d) + 3d), ((J.N(z_437) * 0.07d) + 8d)) - 0.5d) * 0.9d) + (1.4d * sstep_27(38d, 45d, Lib.Hypot(J.N(x_436), J.N(z_437))))))), J.A())).Add(J.O(L44, "sun", SC_28, J.X(SUN_66, ref S[86]), J.Y(SUN_66, ref S[87]), J.Z(SUN_66, ref S[88]), 46d, 34d, 131d, 0.03d, 0d, "sun", J.F2((_23, x_438, z_439) => { double r_440 = Lib.Hypot(J.N(x_438), J.N(z_439));
double court_441 = 0d;
{ Arr t3 = J.It(SCOURTS_67); for (int it3 = 0; it3 < t3.n; it3++) { Val c_443 = t3.a[it3];
{ _ = (court_441 = Lib.Max(court_441, (1d - sstep_27(10d, 12.5d, Lib.Hypot((J.N(x_438) - J.Xn(c_443, ref S[89])), (J.N(z_439) - J.Zn(c_443, ref S[90])))))));
} } }
double base_442 = ((((fbm_25(((J.N(x_438) * 0.06d) + 13d), ((J.N(z_439) * 0.06d) + 5d)) - 0.5d) * 2.4d) + (1.2d * sstep_27(30d, 42d, r_440))) + (2.2d * g_26(J.N(x_438), J.N(J.Add(z_439, (Val)(40d))), 5d)));
return (Val)(((base_442 * (1d - court_441)) + (2.6d * sstep_27(15d, 11d, r_440))));
}), J.A(J.A(J.A(0d, 44d), J.A(0d, 12d)), J.A(J.A(0d, (-12d)), J.A(0d, (-17d))), J.A(J.A(10d, 6d), J.A(16d, 9d)), J.A(J.A((-10d), 6d), J.A((-16d), 9d))))).Add(J.O(L42, "spire", J.X(SPIRE_42, ref S[91]), J.Y(SPIRE_42, ref S[92]), J.Z(SPIRE_42, ref S[93]), 11d, 18d, 171d, 0.08d, 1d, J.F2((_24, x_444, z_445) => (Val)((0.5d * g_26(J.N(x_444), J.N(z_445), 5d)))), J.A())).Add(J.O(L45, "storm", SC_28, J.X(STORM_45, ref S[94]), J.Y(STORM_45, ref S[95]), J.Z(STORM_45, ref S[96]), 44d, 34d, 181d, 0.1d, 1d, 0.62d, "storm", J.F2((_25, x_446, z_447) => (Val)(((((fbm_25(((J.N(x_446) * 0.07d) + 3d), ((J.N(z_447) * 0.07d) + 17d)) - 0.5d) * 3d) + (0.9d * sstep_27(30d, 42d, Lib.Hypot(J.N(x_446), J.N(z_447))))) + (1.4d * g_26(J.N(x_446), J.N(z_447), 6d))))), J.A())).Add(J.O(L44, "prism", SC_28, J.X(PRISM_63, ref S[97]), J.Y(PRISM_63, ref S[98]), J.Z(PRISM_63, ref S[99]), 44d, 32d, 191d, 0.08d, 0d, "prism", J.F2((_26, x_448, z_449) => (Val)(((((fbm_25(((J.N(x_448) * 0.06d) + 9d), ((J.N(z_449) * 0.06d) + 4d)) - 0.5d) * 2.4d) + (0.9d * sstep_27(30d, 42d, Lib.Hypot(J.N(x_448), J.N(z_449))))) + (1.2d * g_26(J.N(x_448), J.N(z_449), 6d))))), J.A())).Add(J.O(L45, "echo", SC_28, J.X(ECHO_62, ref S[100]), J.Y(ECHO_62, ref S[101]), J.Z(ECHO_62, ref S[102]), 44d, 30d, 211d, 0.09d, 1d, 0.62d, "echo", J.F2((_27, x_450, z_451) => (Val)(((((fbm_25(((J.N(x_450) * 0.05d) + 3d), ((J.N(z_451) * 0.05d) + 7d)) - 0.5d) * 2.2d) + (1.1d * sstep_27(30d, 42d, Lib.Hypot(J.N(x_450), J.N(z_451))))) + (1.2d * g_26(J.N(x_450), J.N(z_451), 6d))))), J.A())).Add(J.O(L45, "cap", SC_28, J.X(CAP_61, ref S[103]), J.Y(CAP_61, ref S[104]), J.Z(CAP_61, ref S[105]), 44d, 30d, 233d, 0.09d, 1d, 0.62d, "cap", J.F2((_28, x_452, z_453) => (Val)(((((fbm_25(((J.N(x_452) * 0.055d) + 5d), ((J.N(z_453) * 0.055d) + 1d)) - 0.5d) * 2d) + (0.9d * sstep_27(30d, 42d, Lib.Hypot(J.N(x_452), J.N(z_453))))) + (1.2d * g_26(J.N(x_452), J.N(z_453), 6d))))), J.A())).Add(J.O(L46, "capW", (J.Xn(CAP_61, ref S[106]) - 90d), J.Y(CAP_61, ref S[107]), J.Z(CAP_61, ref S[108]), 8d, 14d, 237d, 0.1d, 0d, "cap", J.F2((_29, x_454, z_455) => (Val)((0.4d * g_26(J.N(x_454), J.N(z_455), 4d)))), J.A())).Add(J.O(L44, "bub", SC_28, J.X(BUB_60, ref S[109]), J.Y(BUB_60, ref S[110]), J.Z(BUB_60, ref S[111]), 44d, 30d, 251d, 0.1d, 0d, "bub", J.F2((_30, x_456, z_457) => (Val)(((((fbm_25(((J.N(x_456) * 0.05d) + 9d), ((J.N(z_457) * 0.05d) + 3d)) - 0.5d) * 1.6d) + (0.7d * sstep_27(32d, 42d, Lib.Hypot(J.N(x_456), J.N(z_457))))) + (1d * g_26(J.N(x_456), J.N(z_457), 6d))))), J.A())).Add(J.O(L44, "tee", SC_28, J.X(TEE_59, ref S[112]), J.Y(TEE_59, ref S[113]), J.Z(TEE_59, ref S[114]), 44d, 30d, 271d, 0.08d, 1d, "tee", J.F2((_31, x_458, z_459) => (Val)(((((fbm_25(((J.N(x_458) * 0.04d) + 2d), ((J.N(z_459) * 0.04d) + 7d)) - 0.5d) * 2.2d) + (0.5d * sstep_27(30d, 42d, Lib.Hypot(J.N(x_458), J.N(z_459))))) + (1d * g_26(J.N(x_458), J.N(z_459), 6d))))), J.A())).Add(J.O(L44, "roll", SC_28, J.X(ROLL_46, ref S[115]), J.Y(ROLL_46, ref S[116]), J.Z(ROLL_46, ref S[117]), 44d, 30d, 283d, 0.06d, 1d, "roll", J.F2((_32, x_460, z_461) => { double d_462 = Lib.Hypot(J.N(x_460), J.N(z_461));
return (Val)(((9d * (1d - sstep_27(3d, 27d, d_462))) + (((fbm_25(((J.N(x_460) * 0.05d) + 3d), ((J.N(z_461) * 0.05d) + 9d)) - 0.5d) * 0.25d) * sstep_27(24d, 30d, d_462))));
}), J.A())).Add(J.O(L44, "ring", SC_28, J.X(RING_47, ref S[118]), J.Y(RING_47, ref S[119]), J.Z(RING_47, ref S[120]), 44d, 30d, 293d, 0.07d, 1d, "ring", J.F2((_33, x_463, z_464) => { double d_465 = Lib.Hypot(J.N(x_463), J.N(z_464));
return (Val)(((3.5d * (1d - sstep_27(8d, 36d, d_465))) + ((((fbm_25(((J.N(x_463) * 0.06d) + 7d), ((J.N(z_464) * 0.06d) + 2d)) - 0.5d) * 2.2d) * sstep_27(6d, 14d, d_465)) * (1d - sstep_27(30d, 40d, d_465)))));
}), J.A())).Add(J.O(L46, "ringW", (J.Xn(RING_47, ref S[121]) - 108d), J.Y(RING_47, ref S[122]), J.Z(RING_47, ref S[123]), 10d, 14d, 297d, 0.07d, 1d, "ring", J.F0((_34) => (Val)(0d)), J.A())).Add(J.O(L46, "rollW", (J.Xn(ROLL_46, ref S[124]) - 90d), J.Y(ROLL_46, ref S[125]), J.Z(ROLL_46, ref S[126]), 10d, 14d, 287d, 0.06d, 1d, "roll", J.F0((_35) => (Val)(0d)), J.A())).Add(J.O(L47, "tind", SC_28, J.X(TIND_49, ref S[127]), J.Y(TIND_49, ref S[128]), J.Z(TIND_49, ref S[129]), 44d, 30d, 317d, 0.07d, 1d, true, "tind", tindH_116_v, J.A())).Add(J.O(L48, "tindN", J.X(TIND_49, ref S[130]), (J.Yn(TIND_49, ref S[131]) + 2d), (J.Zn(TIND_49, ref S[132]) - 253d), 8d, 14d, 319d, 0.06d, 1d, true, "tind", J.F0((_36) => (Val)(0d)), J.A())).Add(J.O(L48, "tindW", (J.Xn(TIND_49, ref S[133]) - 108d), (J.Yn(TIND_49, ref S[134]) + 2d), (J.Zn(TIND_49, ref S[135]) + 16d), 9d, 14d, 323d, 0.06d, 1d, true, "tind", J.F0((_37) => (Val)(0d)), J.A())).Add(J.O(L44, "trun", SC_28, J.X(TRUN_51, ref S[136]), J.Y(TRUN_51, ref S[137]), J.Z(TRUN_51, ref S[138]), 44d, 30d, 361d, 0.06d, 1d, "trun", trunH_114_v, J.A(J.A(J.A((-4d), 15.6d), J.A(0d, 13.2d), J.A(3d, 11.5d), J.A(12d, 6d)), J.A(J.A(0d, (-31d)), J.A(0d, (-44d))), J.A(J.A((-6d), (-12d)), J.A((-10d), (-11d)), J.A((-17d), (-8.4d)), J.A((-21d), (-4d)), J.A((-25d), 3d), J.A((-27d), 8.5d)), J.A(J.A((-17d), (-8.4d)), J.A((-22d), (-7.6d)), J.A((-28.5d), (-7d)), J.A((-33d), (-7.2d)), J.A((-44d), (-7d))), J.A(J.A((-28.5d), (-7d)), J.A((-31.5d), (-10.5d)), J.A((-34.5d), (-17d))), J.A(J.A(28d, 13.2d), J.A(28.2d, 15.6d), J.A(28.4d, 18.2d)), Lib.Array_from(J.O(L49, 13d), J.F2((_38, __466, k_467) => J.A((J.Xn(J.Get(TR_95, N.guard, ref S[139]), ref S[140]) + (Lib.Cos(((J.N(k_467) / 12d) * 6.2832d)) * J.Gn(TR_95, N.loopR, ref S[141]))), (J.Zn(J.Get(TR_95, N.guard, ref S[142]), ref S[143]) + (Lib.Sin(((J.N(k_467) / 12d) * 6.2832d)) * J.Gn(TR_95, N.loopR, ref S[144]))))))))).Add(J.O(L46, "trunN", J.X(TRUN_51, ref S[145]), (J.Yn(TRUN_51, ref S[146]) - 6d), (J.Zn(TRUN_51, ref S[147]) - 152d), 12d, 14d, 363d, 0.06d, 1d, "trun", J.F2((_39, x_468, z_469) => (Val)((0.2d * g_26(J.N(x_468), J.N(z_469), 5d)))), J.A())).Add(J.O(L44, "lode", SC_28, J.X(LODE_52, ref S[148]), J.Y(LODE_52, ref S[149]), J.Z(LODE_52, ref S[150]), 44d, 30d, 371d, 0.06d, 1d, "lode", lodeH_97_v, J.A())).Add(J.O(L46, "lodeN", J.X(LODE_52, ref S[151]), J.Y(LODE_52, ref S[152]), (J.Zn(LODE_52, ref S[153]) - 120d), 12d, 14d, 373d, 0.06d, 1d, "lode", J.F2((_40, x_470, z_471) => (Val)((0.3d * g_26(J.N(x_470), J.N(z_471), 5d)))), J.A())).Add(J.O(L44, "slip", SC_28, J.X(SLIP_57, ref S[154]), J.Y(SLIP_57, ref S[155]), J.Z(SLIP_57, ref S[156]), 44d, 30d, 383d, 0.05d, 1d, "slip", slipH_99_v, J.A())).Add(J.O(L46, "slipN", J.X(SLIP_57, ref S[157]), J.Add(J.Y(SLIP_57, ref S[158]), J.Get(SD_98, N.@base, ref S[159])), (J.Zn(SLIP_57, ref S[160]) - 94d), 10d, 14d, 389d, 0.05d, 1d, "slip", J.F2((_41, x_472, z_473) => (Val)((0.25d * g_26(J.N(x_472), J.N(z_473), 5d)))), J.A())).Add(J.O(L46, "slipS", (J.Xn(SLIP_57, ref S[161]) - 94d), J.Add(J.Add(J.Y(SLIP_57, ref S[162]), J.Get(SD_98, N.@base, ref S[163])), (Val)(9d)), J.Z(SLIP_57, ref S[164]), 6d, 24d, 397d, 0.04d, 1d, "slip", J.F0((_42) => (Val)(0d)), J.A())).Add(J.O(L46, "skiln", (J.Xn(SLIP_57, ref S[165]) + 112d), J.Y(SLIP_57, ref S[166]), (J.Zn(SLIP_57, ref S[167]) + 20d), 24d, 18d, 409d, 0.06d, 1d, "slip", J.F2((_43, x_474, z_475) => (Val)((0.3d * g_26(J.N(x_474), J.N(z_475), 7d)))), J.A())).Add(J.O(L46, "shoak", (J.Xn(SWAY_53, ref S[168]) + 112d), J.Y(SWAY_53, ref S[169]), (J.Zn(SWAY_53, ref S[170]) + 20d), 24d, 18d, 439d, 0.06d, 1d, "sway", J.F2((_44, x_476, z_477) => (Val)((0.3d * g_26(J.N(x_476), J.N(z_477), 7d)))), J.A())).Add(J.O(L44, "gliss", SC_28, J.X(GLISS_54, ref S[171]), J.Y(GLISS_54, ref S[172]), J.Z(GLISS_54, ref S[173]), 50d, 30d, 471d, 0.05d, 0d, "gliss", glissH_109_v, J.A(J.A(J.A(0d, 40d), J.A(0d, 26d))))).Add(J.O(L46, "glight", (J.Xn(GLISS_54, ref S[174]) + J.Xn(J.Get(GL_104, N.light, ref S[175]), ref S[176])), J.Add(J.Y(GLISS_54, ref S[177]), J.Get(GL_104, N.@base, ref S[178])), (J.Zn(GLISS_54, ref S[179]) + J.Zn(J.Get(GL_104, N.light, ref S[180]), ref S[181])), J.Get(J.Get(GL_104, N.light, ref S[182]), N.R, ref S[183]), 18d, 477d, 0.06d, 0d, "gliss", J.F0((_45) => (Val)(0d)), J.A())).Add(J.O(L46, "glissW", (J.Xn(GLISS_54, ref S[184]) - 200d), J.Add(J.Y(GLISS_54, ref S[185]), J.Get(GL_104, N.deck, ref S[186])), (J.Zn(GLISS_54, ref S[187]) - 38.5d), 10d, 16d, 473d, 0.05d, 0d, "gliss", J.F0((_46) => (Val)(0d)), J.A())).Add(J.O(L50, "mum", SC_28, J.X(MUM_55, ref S[188]), J.Y(MUM_55, ref S[189]), J.Z(MUM_55, ref S[190]), 44d, 30d, 461d, 0.05d, 1d, "mum", mumH_103_v, mumBare_102_v, J.A(J.A(J.A(0d, 38d), J.A(4d, 24d), J.A(6d, 16d)), J.A(J.A(6d, 16d), J.A(14d, 6d), J.A(21d, (-4d)), J.A(23.5d, (-6d))), J.A(J.A(6d, 16d), J.A((-2d), 0d), J.A((-3d), (-22d))), J.A(J.A(6d, 16d), J.A((-12d), 8d), J.A((-18d), 4d)), J.A(J.A(4d, 24d), J.A((-8d), 27d), J.A((-12d), 27d)), J.A(J.A(6d, 16d), J.A(14d, 24d), J.A(19d, 27d)), J.A(J.A((-12d), 8d), J.A((-18d), (-4d)), J.A((-22d), (-12d)))))).Add(J.O(L46, "mumW", (J.Xn(MUM_55, ref S[191]) - 132d), J.Add(J.Y(MUM_55, ref S[192]), J.Get(MF_100, N.@base, ref S[193])), (J.Zn(MUM_55, ref S[194]) + 4d), 10d, 16d, 463d, 0.05d, 1d, "mum", J.F2((_47, x_478, z_479) => (Val)((0.25d * g_26(J.N(x_478), J.N(z_479), 5d)))), J.A())).Add(J.O(L51, "mplay", (J.Xn(MUM_55, ref S[195]) + 124d), J.Add(J.Y(MUM_55, ref S[196]), J.Get(MF_100, N.@base, ref S[197])), (J.Zn(MUM_55, ref S[198]) + 12d), 24d, 18d, 467d, 0.06d, 1d, "mum", J.F2((_48, x_480, z_481) => (Val)((0.3d * g_26(J.N(x_480), J.N(z_481), 7d)))), J.F2((_49, x_482, z_483) => (Val)((Lib.Hypot(J.N(x_482), J.N(z_483)) < 21d))), J.A())).Add(J.O(L46, "sspin", (J.Xn(SPAN_56, ref S[199]) + 120d), J.Add(J.Y(SPAN_56, ref S[200]), J.Get(SP_110, N.@base, ref S[201])), (J.Zn(SPAN_56, ref S[202]) + 20d), 24d, 18d, 457d, 0.06d, 1d, "span", J.F2((_50, x_484, z_485) => (Val)((0.3d * g_26(J.N(x_484), J.N(z_485), 7d)))), J.A())).Add(J.O(L44, "span", SC_28, J.X(SPAN_56, ref S[203]), J.Y(SPAN_56, ref S[204]), J.Z(SPAN_56, ref S[205]), 44d, 30d, 449d, 0.05d, 1d, "span", spanH_111_v, J.A())).Add(J.O(L46, "spanN", J.X(SPAN_56, ref S[206]), (J.N(J.Add(J.Y(SPAN_56, ref S[207]), J.Get(SP_110, N.@base, ref S[208]))) - 13d), (J.Zn(SPAN_56, ref S[209]) - 150d), 8d, 30d, 451d, 0.04d, 1d, "span", J.F0((_51) => (Val)(0d)), J.A())).Add(J.O(L46, "spanP", (J.Xn(SPAN_56, ref S[210]) - 4d), (J.N(J.Add(J.Y(SPAN_56, ref S[211]), J.Get(SP_110, N.@base, ref S[212]))) - 12d), (J.Zn(SPAN_56, ref S[213]) - 184d), 5d, 36d, 453d, 0.03d, 0d, "span", J.F0((_52) => (Val)(0d)), J.A())).Add(J.O(L46, "spanW", (J.Xn(SPAN_56, ref S[214]) - 132d), J.Add(J.Y(SPAN_56, ref S[215]), J.Get(SP_110, N.@base, ref S[216])), (J.Zn(SPAN_56, ref S[217]) + 4d), 10d, 16d, 457d, 0.05d, 1d, "span", J.F2((_53, x_486, z_487) => (Val)((0.25d * g_26(J.N(x_486), J.N(z_487), 5d)))), J.A())).Add(J.O(L44, "sway", SC_28, J.X(SWAY_53, ref S[218]), J.Y(SWAY_53, ref S[219]), J.Z(SWAY_53, ref S[220]), 44d, 30d, 419d, 0.05d, 1d, "sway", swayH_113_v, J.A())).Add(J.O(L46, "swayN", J.X(SWAY_53, ref S[221]), J.Add(J.Add(J.Y(SWAY_53, ref S[222]), J.Get(SW_112, N.@base, ref S[223])), (Val)(12d)), (J.Zn(SWAY_53, ref S[224]) - 94d), 7d, 34d, 421d, 0.04d, 1d, "sway", J.F0((_54) => (Val)(0d)), J.A())).Add(J.O(L46, "swayW", (J.Xn(SWAY_53, ref S[225]) - 124d), J.Add(J.Y(SWAY_53, ref S[226]), J.Get(SW_112, N.@base, ref S[227])), J.Z(SWAY_53, ref S[228]), 10d, 14d, 431d, 0.05d, 1d, "sway", J.F2((_55, x_488, z_489) => (Val)((0.25d * g_26(J.N(x_488), J.N(z_489), 5d)))), J.A())).Add(J.O(L46, "swayP", (J.Xn(SWAY_53, ref S[229]) - 24d), J.Add(J.Y(SWAY_53, ref S[230]), J.Get(SW_112, N.@base, ref S[231])), (J.Zn(SWAY_53, ref S[232]) + 82d), 6d, 12d, 433d, 0.04d, 1d, "sway", J.F0((_56) => (Val)(0d)), J.A())).Add(J.O(L46, "slipW", (J.Xn(SLIP_57, ref S[233]) - 124d), J.Add(J.Y(SLIP_57, ref S[234]), J.Get(SD_98, N.@base, ref S[235])), J.Z(SLIP_57, ref S[236]), 10d, 14d, 401d, 0.05d, 1d, "slip", J.F2((_57, x_490, z_491) => (Val)((0.25d * g_26(J.N(x_490), J.N(z_491), 5d)))), J.A())).Add(J.O(L46, "lstar", (J.Xn(LODE_52, ref S[237]) + 112d), J.Y(LODE_52, ref S[238]), (J.Zn(LODE_52, ref S[239]) + 20d), 24d, 18d, 379d, 0.06d, 1d, "lode", J.F2((_58, x_492, z_493) => (Val)((0.3d * g_26(J.N(x_492), J.N(z_493), 6d)))), J.A())).Add(J.O(L46, "tround", (J.Xn(TRUN_51, ref S[240]) + 118d), J.Y(TRUN_51, ref S[241]), (J.Zn(TRUN_51, ref S[242]) + 24d), 24d, 18d, 367d, 0.06d, 1d, "trun", J.F2((_59, x_494, z_495) => (Val)((0.3d * g_26(J.N(x_494), J.N(z_495), 6d)))), J.A())).Add(J.O(L46, "trunW", (J.Xn(TRUN_51, ref S[243]) - 142d), (J.Yn(TRUN_51, ref S[244]) - 4d), (J.Zn(TRUN_51, ref S[245]) - 10d), 12d, 14d, 365d, 0.06d, 1d, "trun", J.F2((_60, x_496, z_497) => (Val)((0.2d * g_26(J.N(x_496), J.N(z_497), 5d)))), J.A())).Add(J.O(L44, "wool", SC_28, J.X(WOOL_50, ref S[246]), J.Y(WOOL_50, ref S[247]), J.Z(WOOL_50, ref S[248]), 44d, 30d, 351d, 0.06d, 1d, "wool", woolH_94_v, J.A())).Add(J.O(L46, "woolW", (J.Xn(WOOL_50, ref S[249]) - 150d), (J.Yn(WOOL_50, ref S[250]) + 1.5d), (J.Zn(WOOL_50, ref S[251]) + 8d), 12d, 14d, 353d, 0.06d, 1d, "wool", J.F2((_61, x_498, z_499) => (Val)((0.2d * g_26(J.N(x_498), J.N(z_499), 5d)))), J.A())).Add(J.O(L44, "weir", SC_28, J.X(WEIR_58, ref S[252]), J.Y(WEIR_58, ref S[253]), J.Z(WEIR_58, ref S[254]), 44d, 30d, 337d, 0.06d, 1d, "weir", weirH_115_v, Lib.Object_values(J.Get(WF_92, N.ch, ref S[255])))).Add(J.O(L46, "weirN", (J.Xn(WEIR_58, ref S[256]) + 10d), (J.Yn(WEIR_58, ref S[257]) + 2d), (J.Zn(WEIR_58, ref S[258]) - 104d), 7d, 16d, 339d, 0.05d, 1d, "weir", J.F0((_62) => (Val)(0d)), J.A())).Add(J.O(L46, "weirW", (J.Xn(WEIR_58, ref S[259]) - 128d), (J.Yn(WEIR_58, ref S[260]) + 1d), (J.Zn(WEIR_58, ref S[261]) - 6d), 11d, 14d, 341d, 0.06d, 1d, "weir", J.F2((_63, x_500, z_501) => (Val)((0.3d * g_26(J.N(x_500), J.N(z_501), 5d)))), J.A())).Add(J.O(L46, "wbarn", (J.Xn(WOOL_50, ref S[262]) + 116d), J.Y(WOOL_50, ref S[263]), (J.Zn(WOOL_50, ref S[264]) - 6d), 24d, 18d, 357d, 0.06d, 1d, "wool", J.F2((_64, x_502, z_503) => (Val)((0.3d * g_26(J.N(x_502), J.N(z_503), 6d)))), J.A())).Add(J.O(L46, "wstair", (J.Xn(WEIR_58, ref S[265]) + 116d), J.Y(WEIR_58, ref S[266]), (J.Zn(WEIR_58, ref S[267]) - 6d), 24d, 18d, 343d, 0.06d, 1d, "weir", J.F2((_65, x_504, z_505) => (Val)((0.3d * g_26(J.N(x_504), J.N(z_505), 6d)))), J.A())).Add(J.O(L48, "tgran", (J.Xn(TIND_49, ref S[268]) + 114d), J.Y(TIND_49, ref S[269]), (J.Zn(TIND_49, ref S[270]) - 6d), 26d, 18d, 331d, 0.06d, 1d, true, "tind", J.F2((_66, x_506, z_507) => (Val)((0.3d * g_26(J.N(x_506), J.N(z_507), 6d)))), J.A())).Add(J.O(L50, "year", SC_28, J.X(YEAR_48, ref S[271]), J.Y(YEAR_48, ref S[272]), J.Z(YEAR_48, ref S[273]), 44d, 30d, 307d, 0.07d, 1d, "year", yearH_89_v, yearWet_90_v, J.A())).Add(J.O(L46, "yearW", (J.Xn(YEAR_48, ref S[274]) - 180d), (J.Yn(YEAR_48, ref S[275]) + 5d), J.Z(YEAR_48, ref S[276]), 10d, 14d, 311d, 0.07d, 1d, "year", J.F0((_67) => (Val)(0d)), J.A())).Add(J.O(L46, "yalm", (J.Xn(YEAR_48, ref S[277]) + 122d), J.Y(YEAR_48, ref S[278]), (J.Zn(YEAR_48, ref S[279]) + 14d), 26d, 18d, 313d, 0.06d, 1d, "year", J.F2((_68, x_508, z_509) => (Val)((0.25d * g_26(J.N(x_508), J.N(z_509), 5d)))), J.A())).Add(J.O(L46, "rgyre", (J.Xn(RING_47, ref S[280]) + 112d), J.Y(RING_47, ref S[281]), (J.Zn(RING_47, ref S[282]) + 12d), 22d, 18d, 301d, 0.06d, 1d, "ring", J.F2((_69, x_510, z_511) => (Val)((0.25d * g_26(J.N(x_510), J.N(z_511), 5d)))), J.A())).Add(J.O(L46, "rmill", (J.Xn(ROLL_46, ref S[283]) + 106d), J.Y(ROLL_46, ref S[284]), (J.Zn(ROLL_46, ref S[285]) - 26d), 22d, 18d, 289d, 0.06d, 1d, "roll", J.F2((_70, x_512, z_513) => (Val)((0.25d * g_26(J.N(x_512), J.N(z_513), 5d)))), J.A())).Add(J.O(L46, "tscale", (J.Xn(TEE_59, ref S[286]) + 96d), J.Y(TEE_59, ref S[287]), (J.Zn(TEE_59, ref S[288]) + 8d), 13d, 16d, 281d, 0.08d, 0d, "tee", J.F2((_71, x_514, z_515) => (Val)((0.25d * g_26(J.N(x_514), J.N(z_515), 5d)))), J.A())).Add(J.O(L46, "teeW", (J.Xn(TEE_59, ref S[289]) - 104d), (J.Yn(TEE_59, ref S[290]) + 6d), J.Z(TEE_59, ref S[291]), 10d, 14d, 277d, 0.08d, 1d, "tee", J.F2((_72, x_516, z_517) => (Val)((0.3d * g_26(J.N(x_516), J.N(z_517), 4d)))), J.A())).Add(J.O(L46, "bubW", (J.Xn(BUB_60, ref S[292]) - 98d), (J.Yn(BUB_60, ref S[293]) + 12d), J.Z(BUB_60, ref S[294]), 9d, 14d, 257d, 0.1d, 0d, "bub", J.F2((_73, x_518, z_519) => (Val)((0.4d * g_26(J.N(x_518), J.N(z_519), 4d)))), J.A())).Add(J.O(L46, "bbell", (J.Xn(BUB_60, ref S[295]) + 96d), J.Y(BUB_60, ref S[296]), (J.Zn(BUB_60, ref S[297]) - 8d), 13d, 16d, 263d, 0.08d, 0d, "bub", J.F2((_74, x_520, z_521) => (Val)((0.25d * g_26(J.N(x_520), J.N(z_521), 5d)))), J.A())).Add(J.O(L46, "cspore", (J.Xn(CAP_61, ref S[298]) + 96d), J.Y(CAP_61, ref S[299]), (J.Zn(CAP_61, ref S[300]) + 8d), 13d, 16d, 241d, 0.08d, 0d, "cap", J.F2((_75, x_522, z_523) => (Val)((0.25d * g_26(J.N(x_522), J.N(z_523), 5d)))), J.A())).Add(J.O(L46, "pkal", (J.Xn(PRISM_63, ref S[301]) + 100d), J.Y(PRISM_63, ref S[302]), (J.Zn(PRISM_63, ref S[303]) + 10d), 13d, 16d, 97d, 0.08d, 0d, "prism", J.F2((_76, x_524, z_525) => (Val)((0.25d * g_26(J.N(x_524), J.N(z_525), 5d)))), J.A())).Add(J.O(L46, "prismW", (J.Xn(PRISM_63, ref S[304]) - 126d), (J.Yn(PRISM_63, ref S[305]) + 3d), (J.Zn(PRISM_63, ref S[306]) + 2d), 8d, 14d, 193d, 0.1d, 0d, "prism", J.F2((_77, x_526, z_527) => (Val)((0.5d * g_26(J.N(x_526), J.N(z_527), 4d)))), J.A())).Add(J.O(L46, "stormW", (J.Xn(STORM_45, ref S[307]) - 118d), (J.Yn(STORM_45, ref S[308]) + 8d), (J.Zn(STORM_45, ref S[309]) + 6d), 8d, 14d, 183d, 0.1d, 0d, "storm", J.F2((_78, x_528, z_529) => (Val)((0.6d * g_26(J.N(x_528), J.N(z_529), 4d)))), J.A())).Add(J.O(L44, "dune", SC_28, J.X(DUNE_43, ref S[310]), J.Y(DUNE_43, ref S[311]), J.Z(DUNE_43, ref S[312]), 44d, 28d, 161d, 0.06d, 0d, "dune", J.F2((_79, x_530, z_531) => { double flat_532 = 0d;
{ Arr t4 = J.It(DPITS_44); for (int it4 = 0; it4 < t4.n; it4++) { Val q_534 = t4.a[it4];
{ _ = (flat_532 = Lib.Max(flat_532, (1d - sstep_27(J.Gn(q_534, N.r, ref S[313]), (J.Gn(q_534, N.r, ref S[314]) + 3d), Lib.Hypot((J.N(x_530) - J.Xn(q_534, ref S[315])), (J.N(z_531) - J.Zn(q_534, ref S[316])))))));
} } }
double ridge_533 = ((Lib.Sin(((J.N(x_530) * 0.16d) + (Lib.Sin((J.N(z_531) * 0.09d)) * 1.6d))) * 0.9d) + ((fbm_25(((J.N(x_530) * 0.05d) + 9d), ((J.N(z_531) * 0.05d) + 30d)) - 0.5d) * 2d));
return (Val)(((((ridge_533 + (0.6d * sstep_27(32d, 42d, Lib.Hypot(J.N(x_530), J.N(z_531))))) * (1d - flat_532)) - (0.3d * flat_532)) + (1.2d * g_26(J.N(x_530), J.N(z_531), 5d))));
}), J.A())).Add(J.O(L44, "bloom", SC_28, J.X(BLOOM_38, ref S[317]), J.Y(BLOOM_38, ref S[318]), J.Z(BLOOM_38, ref S[319]), 44d, 30d, 141d, 0.07d, 1d, "bloom", J.F2((_80, x_535, z_536) => { double flat_537 = 0d;
{ Arr t5 = J.It(BMESAS_39); for (int it5 = 0; it5 < t5.n; it5++) { Val m_538 = t5.a[it5];
{ _ = (flat_537 = Lib.Max(flat_537, (1d - sstep_27(7d, 11d, Lib.Hypot((J.N(x_535) - J.Xn(m_538, ref S[320])), (J.N(z_536) - J.Zn(m_538, ref S[321])))))));
} } }
return (Val)((((((fbm_25(((J.N(x_535) * 0.07d) + 3d), ((J.N(z_536) * 0.07d) + 41d)) - 0.5d) * 3.2d) + (1.4d * sstep_27(30d, 40d, Lib.Hypot(J.N(x_535), J.N(z_536))))) * (1d - flat_537)) + (1.6d * g_26(J.N(x_535), J.N(z_536), 5d))));
}), J.A(J.A(J.A(0d, 42d), J.A(0d, 6d)), J.A(J.A(0d, (-6d)), J.A(0d, (-18d))), J.A(J.A((-5d), 2d), J.A((-17d), 4d)), J.A(J.A(5d, 2d), J.A(17d, 4d))))).Add(J.O(L44, "moon", SC_28, J.X(MOON_40, ref S[322]), J.Y(MOON_40, ref S[323]), J.Z(MOON_40, ref S[324]), 26d, 26d, 151d, 0.05d, 0d, "moon", J.F2((_81, x_539, z_540) => (Val)((((((fbm_25(((J.N(x_539) * 0.09d) + 17d), ((J.N(z_540) * 0.09d) + 2d)) - 0.5d) * 1.6d) + (1.2d * g_26(J.N(x_539), J.N(z_540), 4d))) - (0.8d * g_26((J.N(x_539) - 10d), J.N(J.Add(z_540, (Val)(8d))), 3d))) - (0.8d * g_26(J.N(J.Add(x_539, (Val)(12d))), (J.N(z_540) - 6d), 2.6d))))), J.A(J.A(J.A(0d, 24d), J.A(0d, 5d))))).AddAll(J.M(MOON_ISLETS_41, N.map, ref S[325], J.F2((_82, m_541, k_542) => J.O(L46, J.Get(m_541, N.id, ref S[326]), (J.Xn(MOON_40, ref S[327]) + (J.N(J.Get(m_541, N.dx, ref S[328])) * 98d)), ((J.Yn(MOON_40, ref S[329]) + 2d) + (J.N(k_542) * 1.5d)), (J.Zn(MOON_40, ref S[330]) + (J.N(J.Get(m_541, N.dz, ref S[331])) * 98d)), 9d, 14d, J.Add((Val)(152d), k_542), 0.12d, 0d, "moon", J.F2((_83, x_543, z_544) => (Val)((0.6d * g_26(J.N(x_543), J.N(z_544), 4d)))), J.A())))).Add(J.O(L46, "ctower", (J.Xn(CLOCK_36, ref S[332]) + 118d), (J.Yn(CLOCK_36, ref S[333]) + 4d), (J.Zn(CLOCK_36, ref S[334]) + 12d), 11d, 16d, 84d, 0.08d, 0d, "clock", J.F2((_84, x_545, z_546) => (Val)((0.3d * g_26(J.N(x_545), J.N(z_546), 5d)))), J.A())).Add(J.O(L46, "clockisle", J.X(CLOCK_36, ref S[335]), J.Y(CLOCK_36, ref S[336]), (((J.Zn(CLOCK_36, ref S[337]) + (J.Zn(CPIVOT_73, ref S[338]) * SC_28)) - J.N(J.Get(CPIVOT_73, N.arm, ref S[339]))) - 7.6d), 8d, 12d, 82d, 0.1d, 0d, "clock", J.F2((_85, x_547, z_548) => (Val)((0.3d * g_26(J.N(x_547), J.N(z_548), 4d)))), J.A())).Add(J.O(L46, "stower", (J.Xn(STORM_45, ref S[340]) + 8d), J.Y(STORM_45, ref S[341]), (J.Zn(STORM_45, ref S[342]) + 98d), 13d, 16d, 89d, 0.08d, 0d, "storm", J.F2((_86, x_549, z_550) => (Val)((0.25d * g_26(J.N(x_549), J.N(z_550), 5d)))), J.A())).Add(J.O(L46, "dpyr", (J.Xn(DUNE_43, ref S[343]) - 98d), (J.Yn(DUNE_43, ref S[344]) + 2d), (J.Zn(DUNE_43, ref S[345]) + 12d), 14d, 16d, 87d, 0.06d, 0d, "dune", J.F2((_87, x_551, z_552) => (Val)((0.25d * g_26(J.N(x_551), J.N(z_552), 5d)))), J.A())).Add(J.O(L46, "bkeep", (J.Xn(BLOOM_38, ref S[346]) + 10d), (J.Yn(BLOOM_38, ref S[347]) + 2d), (J.Zn(BLOOM_38, ref S[348]) + 96d), 12d, 16d, 81d, 0.08d, 0d, "bloom", J.F2((_88, x_553, z_554) => (Val)((0.3d * g_26(J.N(x_553), J.N(z_554), 5d)))), J.A())).Add(J.O(L46, "tgrotto", (J.Xn(TIDE_68, ref S[349]) + 96d), (J.Yn(TIDE_68, ref S[350]) + 2d), (J.Zn(TIDE_68, ref S[351]) + 30d), 12d, 16d, 77d, 0.08d, 0d, "tide", J.F2((_89, x_555, z_556) => (Val)((0.3d * g_26(J.N(x_555), J.N(z_556), 5d)))), J.A())).Add(J.O(L46, "rvault", (J.Xn(RIME_35, ref S[352]) - 74d), J.Y(RIME_35, ref S[353]), (J.Zn(RIME_35, ref S[354]) - 74d), 12d, 16d, 72d, 0.08d, 0d, "rime", J.F2((_90, x_557, z_558) => (Val)((0.3d * g_26(J.N(x_557), J.N(z_558), 5d)))), J.A())).Add(J.O(L46, "cforge", (J.Xn(CINDER_30, ref S[355]) + 66d), (J.Yn(CINDER_30, ref S[356]) + 2d), (J.Zn(CINDER_30, ref S[357]) + 66d), 12d, 16d, 65d, 0.08d, 0d, "cinder", J.F2((_91, x_559, z_560) => (Val)((0.3d * g_26(J.N(x_559), J.N(z_560), 5d)))), J.A())).Add(J.O(L44, "cspout", SC_28, J.X(CSPOUT_31, ref S[358]), J.Y(CSPOUT_31, ref S[359]), J.Z(CSPOUT_31, ref S[360]), 38d, 30d, 62d, 0.1d, 0d, "cinder", J.F2((_92, x_561, z_562) => (Val)((((((fbm_25(((J.N(x_561) * 0.07d) + 21d), ((J.N(z_562) * 0.07d) + 2d)) - 0.5d) * 2.2d) + (1.6d * sstep_27(9d, 4d, Lib.Hypot(J.N(J.Add(x_561, (Val)(4d))), J.N(z_562))))) + (5d * g_26(J.N(J.Add(x_561, (Val)(30d))), (J.N(z_562) - 18d), 6d))) + (3d * g_26((J.N(x_561) - 4d), J.N(J.Add(z_562, (Val)(32d))), 7d))))), J.A(J.A(J.A(38d, 0d), J.A(26d, 2d), J.A(12d, 0d), J.A((-4d), 0d)), J.A(J.A(12d, 0d), J.A(8d, (-12d))), J.A(J.A((-4d), 0d), J.A((-14d), 8d)), J.A(J.A(12d, 0d), J.A(14d, 12d))))).Add(J.O(L52, "craft", SC_28, J.X(CRAFT_32, ref S[361]), J.Y(CRAFT_32, ref S[362]), J.Z(CRAFT_32, ref S[363]), 42d, 30d, 63d, 0.09d, 0d, "cinder", 22d, J.F2((_93, x_563, z_564) => { double d_565 = Lib.Hypot(J.N(x_563), J.N(z_564));
return (Val)(((((((fbm_25(((J.N(x_563) * 0.06d) + 31d), ((J.N(z_564) * 0.06d) + 7d)) - 0.5d) * 2d) * sstep_27(19d, 25d, d_565)) - (4.5d * sstep_27(24d, 20d, d_565))) + (3d * g_26((J.N(x_563) - 26d), J.N(J.Add(z_564, (Val)(24d))), 7d))) + (2.5d * g_26(J.N(J.Add(x_563, (Val)(4d))), (J.N(z_564) - 33d), 6d))));
}), J.A(J.A(J.A((-42d), 0d), J.A((-32d), 2d), J.A((-26d), 0d)), J.A(J.A((-26d), 0d), J.A((-20d), (-16d)), J.A((-6d), (-27d)), J.A(0d, (-30d))), J.A(J.A((-26d), 0d), J.A((-22d), 14d), J.A((-10d), 26d))))).Add(J.O(L44, "chollow", SC_28, J.X(CHOLLOW_33, ref S[364]), J.Y(CHOLLOW_33, ref S[365]), J.Z(CHOLLOW_33, ref S[366]), 38d, 30d, 64d, 0.1d, 0d, "cinder", J.F2((_94, x_566, z_567) => { double d_568 = Lib.Hypot(J.N(x_566), J.N(z_567));
return (Val)(((((fbm_25(((J.N(x_566) * 0.07d) + 41d), ((J.N(z_567) * 0.07d) + 9d)) - 0.5d) * 2.4d) + ((5d * sstep_27(20d, 32d, d_568)) * (0.6d + (0.4d * Lib.Sin((Lib.Atan2(J.N(z_567), J.N(x_566)) * 3d)))))) + (1.4d * sstep_27(7d, 3d, d_568))));
}), J.A(J.A(J.A(0d, 38d), J.A(2d, 26d), J.A(0d, 12d), J.A(0d, 4d)), J.A(J.A(0d, 12d), J.A((-16d), 6d), J.A((-22d), (-8d))), J.A(J.A(0d, 12d), J.A(16d, 4d), J.A(22d, (-10d))), J.A(J.A(0d, 4d), J.A(0d, (-22d)))))).Add(J.O(L53, "down", J.X(DOWN_122, ref S[367]), J.Y(DOWN_122, ref S[368]), J.Z(DOWN_122, ref S[369]), J.Get(DOWN_122, N.R, ref S[370]), 46d, 63d, 0.02d, 1d, 0.34d, 0.62d, downH_123_v, J.A(J.A(J.A(156d, 0d), J.A(140d, 1d), J.A(124d, 0d), J.A(106d, (-3d))), J.A(J.A(124d, 0d), J.A(128d, (-14d))), J.A(J.A(124d, 0d), J.A(120d, 13d))))).Add(J.O(L53, "holl", J.X(HOLL_124, ref S[371]), J.Y(HOLL_124, ref S[372]), J.Z(HOLL_124, ref S[373]), J.Get(HOLL_124, N.R, ref S[374]), 40d, 71d, 0.05d, 1d, 0.42d, 0.8d, hollH_125_v, J.A(J.A(J.A(0d, (-108d)), J.A(1d, (-94d)), J.A(0d, (-80d)), J.A((-2d), (-64d)), J.A(2d, (-48d))), J.A(J.A((-20d), (-80d)), J.A(0d, (-80d)), J.A(20d, (-79d)))))).Add(J.O(L54, "fair", J.X(FAIR_126, ref S[375]), J.Y(FAIR_126, ref S[376]), J.Z(FAIR_126, ref S[377]), J.Get(FAIR_126, N.R, ref S[378]), 0.5d, 36d, 83d, 0.05d, 1d, 0.5d, 0.9d, fairH_127_v, J.A(J.A(J.A((-46d), 76d), J.A((-30d), 48d), J.A((-10d), 18d), J.A(0d, 0d)), J.A(J.A(0d, 0d), J.A(34d, (-6d)), J.A(52d, (-20d))), J.A(J.A(0d, 0d), J.A((-34d), (-10d)), J.A((-50d), (-24d))), J.A(J.A(0d, 0d), J.A(4d, (-36d)))))).Add(J.O(L53, "reed", J.X(REED_120, ref S[379]), J.Y(REED_120, ref S[380]), J.Z(REED_120, ref S[381]), J.Get(REED_120, N.R, ref S[382]), 40d, 57d, 0.02d, 1d, 0.32d, 0.62d, reedH_121_v, J.A(J.A(J.A((-136d), 0d), J.A((-122d), 1d), J.A((-108d), 0d), J.A((-94d), 0d)), J.A(J.A((-114d), 0d), J.A((-116d), (-14d))), J.A(J.A((-114d), 0d), J.A((-112d), 14d))))).Add(J.O(L55, "wick", J.X(WICK_117, ref S[383]), J.Y(WICK_117, ref S[384]), J.Z(WICK_117, ref S[385]), J.Get(WICK_117, N.R, ref S[386]), 44d, 91d, 0.07d, 1d, 0.45d, wickH_119_v, J.A(J.A(J.A(0d, 84d), J.A(2d, 60d), J.A((-2d), 34d), J.A(0d, 14d), J.A(0d, (-4d))), J.A(J.A(0d, (-4d)), J.A((-18d), (-16d)), J.A((-34d), (-30d)), J.A((-50d), (-42d))), J.A(J.A(0d, (-4d)), J.A(20d, (-14d)), J.A(34d, (-22d)), J.A(40d, (-30d))), J.A(J.A(0d, (-4d)), J.A(16d, 9d), J.A(30d, 18d), J.A(42d, 22d)), (Val)J.A0().AddAll(J.Get(WICK_117, N.track, ref S[387])).Add(J.At(J.Get(WICK_117, N.track, ref S[388]), 0d))))).Add(J.O(L42, "ledge", ((J.Xn(MIST_77, ref S[389]) + (14.6d * SC_28)) + 12.4d), (J.Yn(MIST_77, ref S[390]) + 12.6d), ((J.Zn(MIST_77, ref S[391]) - (24.6d * SC_28)) - 0.4d), 6.5d, 7d, 8d, 0.1d, 1d, J.F2((_95, x_569, z_570) => (Val)((0.5d * g_26(J.N(x_569), J.N(z_570), 3d)))), J.A()));
ROADS_129 = J.A();
{ Arr t6 = (kept339 ??= J.It(J.A(J.A("main", "mist", 1d), J.A("home", "gale", (-1d)), J.A("home", "dusk", 1d), J.A("mist", "hush", 1d), J.A("cinder", "cspout", 1d), J.A("cinder", "craft", (-1d)), J.A("cinder", "chollow", 1d), J.A("main", "wick", 1d), J.A("mist", "reed", 1d), J.A("gale", "down", 1d), J.A("dusk", "holl", 1d), J.A("hush", "fair", (-1d))))); for (int it6 = 0; it6 < t6.n; it6++) { Val from_571 = J.At(t6.a[it6], 0d);
Val to_572 = J.At(t6.a[it6], 1d);
Val side_573 = J.At(t6.a[it6], 2d);
{ Val A_574 = J.M(ISLANDS_128, N.find, ref S[392], J.F1((_96, i_587) => (Val)(J.Eq(J.Get(i_587, N.id, ref S[393]), from_571))));
Val D_575 = J.M(ISLANDS_128, N.find, ref S[394], J.F1((_97, i_588) => (Val)(J.Eq(J.Get(i_588, N.id, ref S[395]), to_572))));
double dx_576 = (J.Gn(D_575, N.cx, ref S[396]) - J.Gn(A_574, N.cx, ref S[397]));
double dz_577 = (J.N(J.Get(D_575, N.cz, ref S[398])) - J.N(J.Get(A_574, N.cz, ref S[399])));
double L0_578 = Lib.Hypot(dx_576, dz_577);
double ux_579 = (dx_576 / L0_578);
double uz_580 = (dz_577 / L0_578);
double vx_581 = ((-uz_580) * J.N(side_573));
double vz_582 = (ux_579 * J.N(side_573));
double a_583 = ((J.N(J.Get(A_574, N.R, ref S[400])) * J.N((J.T(out Val t7, J.Get(A_574, N.S, ref S[401])) ? t7 : (Val)(1d)))) + 2d);
double L_584 = (((L0_578 - (J.N(J.Get(D_575, N.R, ref S[402])) * J.N((J.T(out Val t8, J.Get(D_575, N.S, ref S[403])) ? t8 : (Val)(1d))))) - 2d) - a_583);
double n_585 = Lib.Max(2d, (Math.Ceiling(((L_584 - 44d) / 38d)) + 1d));
Val road_586 = J.O(L56, from_571, to_572, J.A());
{ double k_589 = 0d;
for (; (k_589 < n_585); k_589++) { { double t_590 = ((a_583 + 22d) + (((L_584 - 44d) * k_589) / (n_585 - 1d)));
double off_591 = (12d + ((k_589 % 2d) * 7d));
double y_592 = (((J.Gn(A_574, N.cy, ref S[404]) - 7d) + (((J.Gn(D_575, N.cy, ref S[405]) - J.Gn(A_574, N.cy, ref S[406])) * k_589) / (n_585 - 1d))) + (((k_589 > 0d) && (k_589 < (n_585 - 1d))) ? 2d : 0d));
Val isl_593 = (Val)J.O0().Put(N.id, string.Concat("road-", J.S(to_572), "-", J.S(k_589))).Put(N.cx, ((J.Gn(A_574, N.cx, ref S[407]) + (ux_579 * t_590)) + (vx_581 * off_591))).Put(N.cy, y_592).Put(N.cz, J.Add(J.Add(J.Get(A_574, N.cz, ref S[408]), (Val)((uz_580 * t_590))), (Val)((vz_582 * off_591)))).Put(N.R, 5.2d).Put(N.depth, 6d).Put(N.seed, ((40d + (J.Len(ROADS_129) * 10d)) + k_589)).Put(N.wob, 0.12d).Put(N.grass, 1d).Put(N.h, J.F2((_98, x_594, z_595) => (Val)((0.35d * g_26(J.N(x_594), J.N(z_595), 3d))))).Put(N.paths, J.A()).Put(N.road, to_572).Spread((J.Eq(from_571, (Val)("cinder")) ? J.O(L57, 0d, "cinder") : (Val)J.O0()));
_ = J.M(ISLANDS_128, N.push, ref S[409], isl_593);
_ = J.M(J.Get(road_586, N.islets, ref S[410]), N.push, ref S[411], isl_593);
} } }
_ = J.M(ROADS_129, N.push, ref S[412], road_586);
} } }
byId_130 = Lib.Object_fromEntries(J.M(ISLANDS_128, N.map, ref S[413], J.F1((_99, i_596) => J.A(J.Get(i_596, N.id, ref S[414]), i_596))));
REGION_131 = J.O(L58, "down", "holl", "fair", "reed", "wick", "gliss", "gliss", "gliss", "mum", "mum", "mum", "span", "span", "span", "span", "span", "sway", "sway", "sway", "sway", "sway", "slip", "slip", "slip", "slip", "slip", "lode", "lode", "lode", "trun", "trun", "trun", "trun", "wool", "wool", "wool", "weir", "weir", "weir", "weir", "tind", "tind", "tind", "tind", "year", "year", "year", "ring", "ring", "ring", "roll", "roll", "roll", "tee", "tee", "tee", "bub", "bub", "bub", "cap", "cap", "cap", "echo", "prism", "prism", "prism", "storm", "dune", "bloom", "tide", "rime", "cinder", "clock", "storm", "storm", "spire", "dune", "moon", "moon", "moon", "moon", "bloom", "sun", "shell", "home", "tide", "clock", "clock", "rime", "cinder", "cspout", "craft", "chollow", "home", "main", "main", "main", "main", "main", "mist", "mist", "hush", "hush", "hush", "hush", "hush", "arena", "gale", "gale", "gale", "gale", "dusk");
{ Arr t9 = J.It(ROADS_129); for (int it9 = 0; it9 < t9.n; it9++) { Val r_597 = t9.a[it9];
{ { Arr t10 = J.It(J.Get(r_597, N.islets, ref S[415])); for (int it10 = 0; it10 < t10.n; it10++) { Val i_598 = t10.a[it10];
{ _ = J.SetK(REGION_131, J.Get(i_598, N.id, ref S[416]), ("road-" + J.S(J.Get(r_597, N.to, ref S[417]))));
} } }
} } }
LEVELS_133 = (Val)J.A0().Add("home").Add("wick").Add("reed").Add("down").Add("holl").Add("fair").Add("main").Add("mist").Add("gale").Add("dusk").Add("hush").Add("cinder").Add("cspout").Add("craft").Add("chollow").Add("rime").Add("clock").Add("tide").Add("bloom").Add("moon").Add("dune").Add("storm").Add("prism").Add("echo").Add("cap").Add("bub").Add("tee").Add("roll").Add("ring").Add("year").Add("tind").Add("weir").Add("wool").Add("trun").Add("lode").Add("slip").Add("sway").Add("span").Add("mum").Add("gliss").Add("spire").Add("sun").Add("shell").AddAll(J.M(ROADS_129, N.map, ref S[418], J.F1((_100, r_601) => (Val)(("road-" + J.S(J.Get(r_601, N.to, ref S[419])))))));
CELL_140 = 64d;
NONE_141 = J.A();
near_142 = Val.Null;
LANES_152 = J.A(J.A(MIST_77, J.O(L1, 0d, 0d)), J.A(HUSH_78, J.O(L1, 0d, 0d)), J.A(GALE_79, J.O(L1, 0d, 0d)), J.A(DUSK_80, J.O(L1, 0d, 0d)), J.A(MAIN_29, J.O(L1, 0d, 0d)));
colliders_154 = J.A();
ramps_155 = J.A();
PAL_158 = (Val)J.O0().Put(N.shellDark, (Val)new Three.Color(2761768d)).Put(N.shellBrown, (Val)new Three.Color(4863536d)).Put(N.shellEdge, (Val)new Three.Color(6965816d)).Put(N.wheat, (Val)new Three.Color(15249980d)).Put(N.autumnGrass, (Val)new Three.Color(12622389d)).Put(N.glissSnow, C_157(14673646d)).Put(N.glissShade, C_157(11451596d)).Put(N.glissIce, C_157(7908560d)).Put(N.glissRock, C_157(6976644d)).Put(N.glissDark, C_157(4081238d)).Put(N.mumGrass, C_157(8298592d)).Put(N.mumClover, C_157(10531946d)).Put(N.mumFlag, C_157(10128504d)).Put(N.mumDark, C_157(4735022d)).Put(N.spanTurf, C_157(9083498d)).Put(N.spanHeather, C_157(9071226d)).Put(N.spanStone, C_157(9077880d)).Put(N.spanDark, C_157(4604476d)).Put(N.swayMoss, C_157(5932100d)).Put(N.swayLoam, C_157(5128240d)).Put(N.swayLeaf, C_157(9072190d)).Put(N.swayDark, C_157(3028518d)).Put(N.slipClay, C_157(11573886d)).Put(N.slipOchre, C_157(12883034d)).Put(N.slipGrey, C_157(9079430d)).Put(N.slipDark, C_157(4865590d)).Put(N.slipGrass, C_157(10135146d)).Put(N.lodeHeath, C_157(8293492d)).Put(N.lodeSlate, C_157(7107202d)).Put(N.lodeRust, C_157(9068108d)).Put(N.lodeDark, C_157(3817034d)).Put(N.trunGrass, C_157(11055204d)).Put(N.trunGravel, C_157(11575434d)).Put(N.trunRust, C_157(10119752d)).Put(N.trunDark, C_157(4867136d)).Put(N.woolGrass, C_157(8830050d)).Put(N.woolHeath, C_157(10783408d)).Put(N.woolStone, C_157(11051670d)).Put(N.woolDark, C_157(5921360d)).Put(N.weirGrass, C_157(6989912d)).Put(N.weirMoss, C_157(4885082d)).Put(N.weirStone, C_157(9080968d)).Put(N.weirDark, C_157(4871248d)).Put(N.tindGrass, C_157(11046986d)).Put(N.tindRust, C_157(9071162d)).Put(N.tindRock, C_157(8022618d)).Put(N.tindDark, C_157(4076074d)).Put(N.yearGrass, C_157(6986328d)).Put(N.yearMoss, C_157(11053160d)).Put(N.yearStone, C_157(10129536d)).Put(N.yearDark, C_157(5918792d)).Put(N.ringGrass, C_157(6982254d)).Put(N.ringMoss, C_157(10135658d)).Put(N.ringStone, C_157(9079456d)).Put(N.ringDark, C_157(4737626d)).Put(N.rollGrass, C_157(8030808d)).Put(N.rollHeath, C_157(9071238d)).Put(N.rollRock, C_157(9341050d)).Put(N.rollDark, C_157(5131332d)).Put(N.teeGrass, C_157(9085000d)).Put(N.teeGold, C_157(14202976d)).Put(N.teeClay, C_157(12089422d)).Put(N.teeDark, C_157(5925428d)).Put(N.bubSand, C_157(14208176d)).Put(N.bubCoral, C_157(14715530d)).Put(N.bubTeal, C_157(4889248d)).Put(N.capMoss, C_157(4876878d)).Put(N.capDark, C_157(3030582d)).Put(N.capLilac, C_157(9071258d)).Put(N.sage, C_157(8034950d)).Put(N.sageD, C_157(5139034d)).Put(N.mistStone, C_157(12108992d)).Put(N.amethyst, C_157(8022682d)).Put(N.amethystD, C_157(5128816d)).Put(N.prismTeal, C_157(5941416d)).Put(N.slate, C_157(6976644d)).Put(N.slateDark, C_157(4870754d)).Put(N.stormMoss, C_157(4880986d)).Put(N.sand, C_157(14201978d)).Put(N.sandDark, C_157(11569752d)).Put(N.moonDust, C_157(8290962d)).Put(N.moonDark, C_157(4869730d)).Put(N.moonPale, C_157(11054268d)).Put(N.jungle, C_157(4168250d)).Put(N.jungleB, C_157(2914880d)).Put(N.earth, C_157(10119738d)).Put(N.sunStone, C_157(12092490d)).Put(N.sunVein, C_157(10115626d)).Put(N.sunPath, C_157(14465152d)).Put(N.grassA, C_157(6270524d)).Put(N.grassB, C_157(9424458d)).Put(N.grassC, C_157(4166992d)).Put(N.path, C_157(14268796d)).Put(N.sand, C_157(15128224d)).Put(N.rock, C_157(9273208d)).Put(N.rockDark, C_157(5984608d)).Put(N.rockWarm, C_157(11569770d)).Put(N.flower, C_157(15911244d)).Put(N.mud, C_157(11048826d)).Put(N.reed, C_157(5216874d)).Put(N.basalt, C_157(4866640d)).Put(N.basaltDark, C_157(3024948d)).Put(N.glass, C_157(6970000d)).Put(N.ash, C_157(10128000d)).Put(N.snow, C_157(15660026d)).Put(N.snowShade, C_157(12899046d)).Put(N.iceRock, C_157(6714252d)).Put(N.frostPath, C_157(11452374d)).Put(N.lakeIce, C_157(9417424d)).Put(N.wetSand, C_157(11049072d)).Put(N.seabed, C_157(5208696d)).Put(N.shoreRock, C_157(8026754d)).Put(N.weed, C_157(4160082d)).Put(N.moss, C_157(7311162d)).Put(N.mossDark, C_157(5007916d)).Put(N.bark, C_157(6965808d)).Put(N.brass, C_157(13146696d));
tmpC_160 = (Val)new Three.Color();
FOREST_162 = J.O(L59, J.O(L60, M_flora.SUMMER_26, M_flora.EVERGREEN_25, 5d), J.O(L60, M_flora.AUTUMN_24, M_flora.EVERGREEN_25, 5d), J.O(L60, J.A(5216882d, 5941380d, 7319690d, 9224346d), J.A(3107418d, 3832422d), 3d), J.O(L60, J.A(8367690d, 10009170d, 6986312d), M_flora.EVERGREEN_25, 9d), J.O(L60, J.A(4155994d, 5208664d, 5921414d), M_flora.EVERGREEN_25, 2d), J.O(L60, J.A(9091152d, 14721208d, 14202960d), M_flora.EVERGREEN_25, 9d), J.O(L60, J.A(7314010d, 9087072d, 5933670d), M_flora.EVERGREEN_25, 3d), J.O(L60, J.A(14190122d, 13130280d, 14723130d, 11028522d), M_flora.EVERGREEN_25, 6d), J.O(L60, J.A(11057226d, 9416784d, 13678672d), J.A(4160080d, 4883800d, 5933648d), 2d), J.O(L60, J.A(12611752d, 14190768d, 10119352d, 14721192d), J.A(4872838d, 5921418d), 5d), J.O(L60, J.A(15778000d, 15257824d, 14201048d), J.A(5925504d, 6977680d), 3d));
GROUND_OF_163 = J.O(L61, "sand", "sand", "snow", "snow", "rock", "rock", "rock", "rock", "rock", "dust");
FULL_164 = Lib.New_Set(J.A("home", "keep", "main", "perch", "step1", "step2", "crown"));
world_169 = J.O(L62, Val.Null, Val.Null, Val.Null, J.A(), J.A());
FA_170 = J.O(L63, 0d, 0d, 0d, 0d, 0d);
_ = Lib.Quick_grounds(J.F0((_101) => { { Arr t11 = J.It(ISLANDS_128); for (int it11 = 0; it11 < t11.n; it11++) { Val isl_868 = t11.a[it11];
{ if (J.T(J.Get(isl_868, N.id, ref S[420]))) { _ = buildIsland_165(isl_868, default(Val));
}
} } }
return default(Val);
}));
return default(Val);
}
public static Val rng_19(double seed_179) { return Lib.Quick_dice(seed_179);
}
public static Val hash2_23(double x_180, double z_181) { double k_182 = (double)(J.I((double)((uint)J.I((double)(J.I(Lib.Imul(x_180, 73856093d)) ^ J.I(Lib.Imul(z_181, 19349663d)))) >> (J.I(7d) & 31))) & J.I(16383d));
if ((J.Eq(J.At(HX_20, k_182), (Val)(x_180)) && J.Eq(J.At(HZ_21, k_182), (Val)(z_181)))) { return J.At(HV_22, k_182);
}
double s_183 = (Lib.Sin(((x_180 * 127.1d) + (z_181 * 311.7d))) * 43758.5453d);
_ = J.SetK(HX_20, k_182, x_180);
_ = J.SetK(HZ_21, k_182, z_181);
return J.SetK(HV_22, k_182, (s_183 - Math.Floor(s_183)));
}
public static Val vnoise_24(double x_184, double z_185) { double xi_186 = Math.Floor(x_184);
double zi_187 = Math.Floor(z_185);
double fx_188 = (x_184 - xi_186);
double fz_189 = (z_185 - zi_187);
_ = (fx_188 = ((fx_188 * fx_188) * (3d - (2d * fx_188))));
_ = (fz_189 = ((fz_189 * fz_189) * (3d - (2d * fz_189))));
Val a_190 = hash2_23(xi_186, zi_187);
Val b_191 = hash2_23((xi_186 + 1d), zi_187);
Val c_192 = hash2_23(xi_186, (zi_187 + 1d));
Val d_193 = hash2_23((xi_186 + 1d), (zi_187 + 1d));
return J.Add(J.Add(J.Add(a_190, (Val)(((J.N(b_191) - J.N(a_190)) * fx_188))), (Val)(((J.N(c_192) - J.N(a_190)) * fz_189))), (Val)(((J.N(J.Add((Val)(((J.N(a_190) - J.N(b_191)) - J.N(c_192))), d_193)) * fx_188) * fz_189)));
}
public static double fbm_25(double x_194, double z_195) { return J.N(Lib.Quick_fbm(x_194, z_195));
}
public static double g_26(double dx_196, double dz_197, double s_198) => Math.Exp(((-((dx_196 * dx_196) + (dz_197 * dz_197))) / ((2d * s_198) * s_198)));
public static double sstep_27(double a_199, double b_200, double x_201) { double t_202 = Lib.Min(1d, Lib.Max(0d, ((x_201 - a_199) / (b_200 - a_199))));
return ((t_202 * t_202) * (3d - (2d * t_202)));
}
public static double tseg_37(double x_203, double z_204, Val p_205, Val q_206) { double dx_207 = (J.N(J.At(q_206, 0d)) - J.N(J.At(p_205, 0d)));
double dz_208 = (J.N(J.At(q_206, 1d)) - J.N(J.At(p_205, 1d)));
double t_209 = Lib.Max(0d, Lib.Min(1d, ((((x_203 - J.N(J.At(p_205, 0d))) * dx_207) + ((z_204 - J.N(J.At(p_205, 1d))) * dz_208)) / ((dx_207 * dx_207) + (dz_208 * dz_208)))));
return Lib.Hypot(((x_203 - J.N(J.At(p_205, 0d))) - (dx_207 * t_209)), ((z_204 - J.N(J.At(p_205, 1d))) - (dz_208 * t_209)));
}
public static Val yearH_89(double x_212, double z_213) { double d_214 = Lib.Hypot(x_212, z_213);
double dz_215 = Math.Abs((z_213 - J.Zn(YR_88, ref S[421])));
double dp_216 = Lib.Hypot((x_212 - J.Xn(J.Get(YR_88, N.pond, ref S[422]), ref S[423])), (z_213 - J.Zn(J.Get(YR_88, N.pond, ref S[424]), ref S[425])));
Val y_217 = J.Add(J.Get(YR_88, N.@base, ref S[426]), (Val)(((((((fbm_25(((x_212 * 0.06d) + 3d), ((z_213 * 0.06d) + 9d)) - 0.5d) * 1.6d) * sstep_27(6d, 14d, d_214)) * (1d - sstep_27(30d, 40d, d_214))) * sstep_27(J.N(J.Add(J.Get(YR_88, N.edge, ref S[427]), (Val)(1d))), J.N(J.Add(J.Get(YR_88, N.edge, ref S[428]), (Val)(6d))), dz_215)) * sstep_27((J.Gn(J.Get(YR_88, N.pond, ref S[429]), N.r, ref S[430]) + 2d), (J.Gn(J.Get(YR_88, N.pond, ref S[431]), N.r, ref S[432]) + 6d), dp_216))));
_ = (y_217 = J.Add(y_217, (Val)((J.N(J.Get(J.Get(YR_88, N.mesa, ref S[433]), N.h, ref S[434])) * (1d - sstep_27(J.Gn(J.Get(YR_88, N.mesa, ref S[435]), N.r, ref S[436]), (J.Gn(J.Get(YR_88, N.mesa, ref S[437]), N.r, ref S[438]) + 1.2d), Lib.Hypot((x_212 - J.Xn(J.Get(YR_88, N.mesa, ref S[439]), ref S[440])), (z_213 - J.Zn(J.Get(YR_88, N.mesa, ref S[441]), ref S[442])))))))));
_ = (y_217 = J.Add(y_217, (Val)((J.N(J.Get(J.Get(YR_88, N.wall, ref S[443]), N.h, ref S[444])) * (1d - sstep_27(J.Gn(J.Get(YR_88, N.wall, ref S[445]), N.r, ref S[446]), (J.Gn(J.Get(YR_88, N.wall, ref S[447]), N.r, ref S[448]) + 1.2d), Lib.Hypot((x_212 - J.Xn(J.Get(YR_88, N.wall, ref S[449]), ref S[450])), (z_213 - J.Zn(J.Get(YR_88, N.wall, ref S[451]), ref S[452])))))))));
double pk_218 = (1d - sstep_27(J.Gn(J.Get(YR_88, N.pond, ref S[453]), N.r, ref S[454]), (J.Gn(J.Get(YR_88, N.pond, ref S[455]), N.r, ref S[456]) + 2d), dp_216));
if ((pk_218 > 0d)) { _ = (y_217 = (J.N(y_217) - (J.N(J.Get(J.Get(YR_88, N.pond, ref S[457]), N.deep, ref S[458])) * pk_218)));
if (J.T(J.Get(YR_88, N.pondIce, ref S[459]))) { _ = (y_217 = (Val)(Lib.Max(J.N(y_217), J.Gn(YR_88, N.iceY, ref S[460]))));
}
}
if ((x_212 < (J.Gn(YR_88, N.x1, ref S[462]) + 1.5d))) { double k_219 = ((1d - sstep_27(J.Gn(YR_88, N.half, ref S[463]), J.N(J.Get(YR_88, N.edge, ref S[464])), dz_215)) * (1d - sstep_27(J.Gn(YR_88, N.x1, ref S[465]), (J.Gn(YR_88, N.x1, ref S[466]) + 1.5d), x_212)));
if ((k_219 > 0d)) { _ = (y_217 = (J.N(y_217) - (J.N(J.Get(YR_88, N.deep, ref S[467])) * k_219)));
if ((J.T(J.At(J.Get(YR_88, N.ice, ref S[468]), Lib.Max(0d, Math.Floor(((x_212 - J.Gn(YR_88, N.x0, ref S[469])) / 10d))))) && (dz_215 < J.N(J.Add(J.Get(YR_88, N.edge, ref S[471]), (Val)(0.2d)))))) { _ = (y_217 = (Val)(Lib.Max(J.N(y_217), J.Gn(YR_88, N.iceY, ref S[472]))));
}
}
}
return y_217;
}
public static bool yearWet_90(double x_220, double z_221) { return (((x_220 < (J.Gn(YR_88, N.x1, ref S[474]) + 1d)) && (Math.Abs((z_221 - J.Zn(YR_88, ref S[477]))) < J.N(J.Add(J.Get(YR_88, N.edge, ref S[478]), (Val)(0.4d))))) || (Lib.Hypot((x_220 - J.Xn(J.Get(YR_88, N.pond, ref S[485]), ref S[486])), (z_221 - J.Zn(J.Get(YR_88, N.pond, ref S[487]), ref S[488]))) < (J.Gn(J.Get(YR_88, N.pond, ref S[489]), N.r, ref S[490]) + 1.6d)));
}
public static Val woolH_94(double x_222, double z_223) { Val M_224 = J.Get(WO_93, N.mesa, ref S[491]);
Val C_225 = J.Get(WO_93, N.crag, ref S[492]);
double dm_226 = Lib.Hypot((x_222 - J.Xn(M_224, ref S[493])), (z_223 - J.Zn(M_224, ref S[494])));
double dc_227 = Lib.Hypot((x_222 - J.Xn(C_225, ref S[495])), (z_223 - J.Zn(C_225, ref S[496])));
Val y_228 = J.Add(J.Get(WO_93, N.@base, ref S[497]), (Val)((((((((fbm_25(((x_222 * 0.05d) + 11d), ((z_223 * 0.05d) + 4d)) - 0.5d) * 3.2d) * sstep_27(4d, 10d, Lib.Hypot((x_222 - J.Xn(J.Get(WO_93, N.heart, ref S[498]), ref S[499])), (z_223 - J.Zn(J.Get(WO_93, N.heart, ref S[500]), ref S[501]))))) * (1d - sstep_27(34d, 42d, Lib.Hypot(x_222, z_223)))) * sstep_27(J.N(J.Add(J.Get(M_224, N.tr, ref S[502]), (Val)(0.5d))), J.N(J.Add(J.Get(M_224, N.tr, ref S[503]), (Val)(4d))), dm_226)) * sstep_27((J.Gn(C_225, N.r, ref S[504]) + 1d), (J.Gn(C_225, N.r, ref S[505]) + 4d), dc_227)) * sstep_27(2d, 5d, Lib.Hypot((x_222 - J.Xn(J.Get(WO_93, N.rampA, ref S[506]), ref S[507])), (z_223 - J.Zn(J.Get(WO_93, N.rampA, ref S[508]), ref S[509])))))));
_ = (y_228 = (Val)(Lib.Max(Lib.Max(Lib.Max(J.N(y_228), (J.N(J.Get(M_224, N.th, ref S[510])) * (1d - sstep_27(J.N(J.Get(M_224, N.tr, ref S[511])), J.N(J.Add(J.Get(M_224, N.tr, ref S[512]), (Val)(0.6d))), dm_226)))), (J.N(J.Get(M_224, N.h, ref S[513])) * (1d - sstep_27(J.Gn(M_224, N.r, ref S[514]), (J.Gn(M_224, N.r, ref S[515]) + 0.3d), dm_226)))), (J.N(J.Get(C_225, N.h, ref S[516])) * (1d - sstep_27(J.Gn(C_225, N.r, ref S[517]), (J.Gn(C_225, N.r, ref S[518]) + 0.6d), dc_227))))));
{ Val A_229 = J.Get(WO_93, N.rampA, ref S[519]);
Val B_230 = J.Get(WO_93, N.rampB, ref S[520]);
double dx_231 = (J.Xn(B_230, ref S[521]) - J.Xn(A_229, ref S[522]));
double dz_232 = (J.Zn(B_230, ref S[523]) - J.Zn(A_229, ref S[524]));
double L2_233 = ((dx_231 * dx_231) + (dz_232 * dz_232));
double t_234 = ((((x_222 - J.Xn(A_229, ref S[525])) * dx_231) + ((z_223 - J.Zn(A_229, ref S[526])) * dz_232)) / L2_233);
if (((t_234 > (-0.05d)) && (t_234 < 1.1d))) { double tc_235 = Lib.Max(0d, Lib.Min(1d, t_234));
double lat_236 = Lib.Hypot(((x_222 - J.Xn(A_229, ref S[527])) - (dx_231 * tc_235)), ((z_223 - J.Zn(A_229, ref S[528])) - (dz_232 * tc_235)));
double w_237 = (1d - sstep_27(1.5d, 2.1d, lat_236));
_ = (y_228 = (Val)(Lib.Max(J.N(y_228), J.N(J.Add(y_228, (Val)(((J.N(J.Add(J.Get(WO_93, N.@base, ref S[529]), (Val)(((J.N(J.Get(M_224, N.th, ref S[530])) - J.N(J.Get(WO_93, N.@base, ref S[531]))) * tc_235)))) - J.N(y_228)) * w_237)))))));
}
}
return y_228;
}
public static double lodeH_97(double x_238, double z_239) { Val C_240 = J.Get(LD_96, N.court, ref S[532]);
Val K_241 = J.Get(LD_96, N.crag, ref S[533]);
Val A_242 = J.Get(LD_96, N.arch, ref S[534]);
Val Gd_243 = J.Get(LD_96, N.guard, ref S[535]);
double dc_244 = Lib.Max(Math.Abs((x_238 - J.Xn(C_240, ref S[536]))), Math.Abs((z_239 - J.Zn(C_240, ref S[537]))));
double dg_245 = Lib.Hypot((x_238 - J.Xn(Gd_243, ref S[538])), (z_239 - J.Zn(Gd_243, ref S[539])));
double dk_246 = Lib.Hypot((x_238 - J.Xn(K_241, ref S[540])), (z_239 - J.Zn(K_241, ref S[541])));
Val y_247 = J.Add(J.Get(LD_96, N.@base, ref S[542]), (Val)((((fbm_25(((x_238 * 0.05d) + 11d), ((z_239 * 0.05d) + 41d)) - 0.5d) * 1.4d) * (1d - sstep_27(34d, 42d, Lib.Hypot(x_238, z_239))))));
{ Arr t12 = (kept340 ??= J.It(J.A(J.A((-4d), (-6d), 4d, 1.8d), J.A(6d, (-24d), 3.5d, 1.6d), J.A(34d, 20d, 3d, 1.4d), J.A((-10d), 34d, 3d, 1.2d)))); for (int it12 = 0; it12 < t12.n; it12++) { Val kx_248 = J.At(t12.a[it12], 0d);
Val kz_249 = J.At(t12.a[it12], 1d);
Val kr_250 = J.At(t12.a[it12], 2d);
Val kh_251 = J.At(t12.a[it12], 3d);
{ _ = (y_247 = J.Add(y_247, (Val)((J.N(kh_251) * (1d - sstep_27((J.N(kr_250) * 0.4d), J.N(kr_250), Lib.Hypot((x_238 - J.N(kx_248)), (z_239 - J.N(kz_249)))))))));
} } }
_ = (y_247 = J.Add(y_247, (Val)(((J.N(J.Get(LD_96, N.@base, ref S[543])) - J.N(y_247)) * (1d - sstep_27((J.Gn(C_240, N.half, ref S[544]) + 1d), (J.Gn(C_240, N.half, ref S[545]) + 4d), dc_244))))));
_ = (y_247 = J.Add(y_247, (Val)((((J.N(J.Get(LD_96, N.@base, ref S[546])) - J.N(y_247)) * (1d - sstep_27(8d, 11d, dg_245))) * 0.85d))));
_ = (y_247 = J.Add(y_247, (Val)(((J.N(J.Get(LD_96, N.@base, ref S[547])) - J.N(y_247)) * (1d - sstep_27(5d, 8d, Lib.Hypot((x_238 - J.Xn(A_242, ref S[548])), (z_239 - J.Zn(A_242, ref S[549])))))))));
_ = (y_247 = J.Add(y_247, (Val)(((J.N(J.Get(LD_96, N.@base, ref S[550])) - J.N(y_247)) * (1d - sstep_27((J.Gn(K_241, N.r, ref S[551]) + 1d), (J.Gn(K_241, N.r, ref S[552]) + 5d), dk_246))))));
return Lib.Max(J.N(y_247), J.N(J.Add(J.Get(LD_96, N.@base, ref S[553]), (Val)((J.N(J.Get(K_241, N.h, ref S[554])) * (1d - sstep_27(J.Gn(K_241, N.r, ref S[555]), (J.Gn(K_241, N.r, ref S[556]) + 0.25d), dk_246)))))));
}
public static double slipH_99(double x_252, double z_253) { Val M_254 = J.Get(SD_98, N.mesa, ref S[557]);
double dm_255 = Lib.Hypot((x_252 - J.Xn(M_254, ref S[558])), (z_253 - J.Zn(M_254, ref S[559])));
Val y_256 = J.Add(J.Get(SD_98, N.@base, ref S[560]), (Val)((((fbm_25(((x_252 * 0.06d) + 31d), ((z_253 * 0.06d) + 7d)) - 0.5d) * 1.6d) * (1d - sstep_27(34d, 42d, Lib.Hypot(x_252, z_253))))));
{ Arr t13 = (kept341 ??= J.It(J.A(J.A((-14d), (-6d), 3.4d), J.A(4d, 6d, 2.6d), J.A((-26d), 14d, 3d), J.A(18d, 30d, 2.4d), J.A((-6d), (-22d), 2.8d)))); for (int it13 = 0; it13 < t13.n; it13++) { Val kx_258 = J.At(t13.a[it13], 0d);
Val kz_259 = J.At(t13.a[it13], 1d);
Val kr_260 = J.At(t13.a[it13], 2d);
{ _ = (y_256 = (J.N(y_256) - (0.9d * (1d - sstep_27((J.N(kr_260) * 0.5d), J.N(kr_260), Lib.Hypot((x_252 - J.N(kx_258)), (z_253 - J.N(kz_259))))))));
} } }
{ Arr t14 = J.It(J.Get(SD_98, N.flat, ref S[561])); for (int it14 = 0; it14 < t14.n; it14++) { Val fx_261 = J.At(t14.a[it14], 0d);
Val fz_262 = J.At(t14.a[it14], 1d);
Val fr_263 = J.At(t14.a[it14], 2d);
{ _ = (y_256 = J.Add(y_256, (Val)(((J.N(J.Get(SD_98, N.@base, ref S[562])) - J.N(y_256)) * (1d - sstep_27((J.N(fr_263) * 0.7d), J.N(fr_263), Lib.Hypot((x_252 - J.N(fx_261)), (z_253 - J.N(fz_262)))))))));
} } }
Val Gd_257 = J.Get(SD_98, N.guard, ref S[563]);
_ = (y_256 = J.Add(y_256, (Val)((((J.N(J.Get(SD_98, N.@base, ref S[564])) - J.N(y_256)) * (1d - sstep_27(9d, 12d, Lib.Hypot((x_252 - J.Xn(Gd_257, ref S[565])), (z_253 - J.Zn(Gd_257, ref S[566])))))) * 0.9d))));
return Lib.Max(J.N(y_256), J.N(J.Add(J.Get(SD_98, N.@base, ref S[567]), (Val)((J.N(J.Get(M_254, N.h, ref S[568])) * (1d - sstep_27(J.Gn(M_254, N.r, ref S[569]), (J.Gn(M_254, N.r, ref S[570]) + 0.25d), dm_255)))))));
}
public static bool mumBare_102(double lx_264, double lz_265) { double x_266 = default(double);
double z_267 = default(double);
x_266 = (lx_264 * SC_28);
z_267 = (lz_265 * SC_28);
if (J.T(J.M(MUM_BARE_101, N.some, ref S[571], J.F1((_115, p115_0) => { Val x0_268 = J.At(p115_0, 0d);
Val x1_269 = J.At(p115_0, 1d);
Val z0_270 = J.At(p115_0, 2d);
Val z1_271 = J.At(p115_0, 3d);
return (Val)(((((x_266 > (J.N(x0_268) - 0.6d)) && (x_266 < J.N(J.Add(x1_269, (Val)(0.6d))))) && (z_267 > (J.N(z0_270) - 0.6d))) && (z_267 < J.N(J.Add(z1_271, (Val)(0.6d)))))); })))) { return true;
}
return ((Lib.Hypot((x_266 - 48d), (z_267 + 9.6d)) < 10.6d) || (Lib.Hypot((x_266 + 35.2d), (z_267 + 24d)) < 15d));
}
public static double mumH_103(double x_272, double z_273) { Val T_274 = J.Get(MF_100, N.tor, ref S[572]);
Val y_275 = J.Add(J.Get(MF_100, N.@base, ref S[573]), (Val)((((fbm_25(((x_272 * 0.05d) + 71d), ((z_273 * 0.05d) + 29d)) - 0.5d) * 2d) * (1d - sstep_27(34d, 42d, Lib.Hypot(x_272, z_273))))));
{ Arr t16 = J.It(J.Get(MF_100, N.flat, ref S[574])); for (int it16 = 0; it16 < t16.n; it16++) { Val fx_276 = J.At(t16.a[it16], 0d);
Val fz_277 = J.At(t16.a[it16], 1d);
Val fr_278 = J.At(t16.a[it16], 2d);
{ _ = (y_275 = J.Add(y_275, (Val)(((J.N(J.Get(MF_100, N.@base, ref S[575])) - J.N(y_275)) * (1d - sstep_27((J.N(fr_278) * 0.7d), J.N(fr_278), Lib.Hypot((x_272 - J.N(fx_276)), (z_273 - J.N(fz_277)))))))));
} } }
return Lib.Max(J.N(y_275), J.N(J.Add(J.Get(MF_100, N.@base, ref S[576]), (Val)((J.N(J.Get(T_274, N.h, ref S[577])) * (1d - sstep_27(J.Gn(T_274, N.r, ref S[578]), (J.Gn(T_274, N.r, ref S[579]) + 0.25d), Lib.Hypot((x_272 - J.Xn(T_274, ref S[580])), (z_273 - J.Zn(T_274, ref S[581]))))))))));
}
public static Val glissRect_106(Val R_281) { Val had_282 = J.GetK(glissRects_105, R_281);
if (J.T(had_282)) { return had_282;
}
Val r_283 = J.GetK(J.Get(GL_104, N.rinks, ref S[582]), R_281);
double w_284 = (J.Len(J.At(J.Get(r_283, N.rows, ref S[583]), 0d)) * J.Gn(GL_104, N.CS, ref S[584]));
double h_285 = (J.Len(J.Get(r_283, N.rows, ref S[585])) * J.Gn(GL_104, N.CS, ref S[586]));
return J.SetK(glissRects_105, R_281, J.O(L31, J.Get(r_283, N.x0, ref S[587]), (J.Gn(r_283, N.x0, ref S[588]) + w_284), J.Get(r_283, N.z0, ref S[589]), (J.Gn(r_283, N.z0, ref S[590]) + h_285)));
}
public static double glissMere_107(double x_286, double z_287) { Val M_288 = J.Get(GL_104, N.mere, ref S[591]);
double d_289 = ((Lib.Hypot((x_286 / J.Gn(M_288, N.ax, ref S[592])), ((z_287 - J.Zn(M_288, ref S[593])) / J.Gn(M_288, N.az, ref S[594]))) - 1d) * Lib.Min(J.Gn(M_288, N.ax, ref S[595]), J.Gn(M_288, N.az, ref S[596])));
{ Arr t17 = (kept342 ??= J.It(J.A("east", "north", "lead", "arena"))); for (int it17 = 0; it17 < t17.n; it17++) { Val k_290 = t17.a[it17];
{ Val R_291 = glissRect_106(k_290);
_ = (d_289 = Lib.Min(d_289, Lib.Max(Lib.Max(Lib.Max(((J.Gn(R_291, N.x0, ref S[597]) - 1.5d) - x_286), ((x_286 - J.Gn(R_291, N.x1, ref S[598])) - 1.5d)), ((J.Gn(R_291, N.z0, ref S[599]) - 1.5d) - z_287)), ((z_287 - J.Gn(R_291, N.z1, ref S[600])) - 1.5d))));
} } }
return d_289;
}
public static bool glissOnIce_108(double x_292, double z_293) { return (glissMere_107((x_292 - J.Xn(GLISS_54, ref S[603])), (z_293 - J.Zn(GLISS_54, ref S[604]))) < 0.5d);
}
public static Val glissH_109(double lx_294, double lz_295) { double x_296 = (lx_294 * SC_28);
double z_297 = (lz_295 * SC_28);
double r_298 = Lib.Hypot(x_296, z_297);
Val y_299 = J.Add(J.Get(GL_104, N.@base, ref S[605]), (Val)(((((fbm_25(((lx_294 * 0.06d) + 13d), ((lz_295 * 0.06d) + 41d)) - 0.5d) * 2.6d) * sstep_27(6d, 12d, Lib.Hypot((x_296 - J.Xn(J.Get(GL_104, N.heart, ref S[606]), ref S[607])), (z_297 - J.Zn(J.Get(GL_104, N.heart, ref S[608]), ref S[609]))))) * (1d - sstep_27(64d, 76d, r_298)))));
_ = (y_299 = J.Add(y_299, (Val)((((3.2d * g_26((x_296 + 30d), (z_297 + 66d), 7d)) + (2.6d * g_26((x_296 - 58d), (z_297 + 40d), 6d))) + (2.2d * g_26((x_296 - 64d), (z_297 - 30d), 5d))))));
_ = (y_299 = J.Add(J.Get(GL_104, N.ice, ref S[610]), (Val)(((J.N(y_299) - J.N(J.Get(GL_104, N.ice, ref S[611]))) * sstep_27(0d, 5d, glissMere_107(x_296, z_297))))));
Val H_300 = glissRect_106((Val)("ivo"));
Val D_301 = J.Get(GL_104, N.dock, ref S[612]);
{ Arr t18 = J.It(J.A(J.A(H_300, J.Get(GL_104, N.@base, ref S[613])), J.A(D_301, J.Get(GL_104, N.deck, ref S[614])))); for (int it18 = 0; it18 < t18.n; it18++) { Val Q_302 = J.At(t18.a[it18], 0d);
Val lv_303 = J.At(t18.a[it18], 1d);
{ double d_304 = Lib.Max(Lib.Max(Lib.Max((J.Gn(Q_302, N.x0, ref S[615]) - x_296), (x_296 - J.Gn(Q_302, N.x1, ref S[616]))), (J.Gn(Q_302, N.z0, ref S[617]) - z_297)), (z_297 - J.Gn(Q_302, N.z1, ref S[618])));
_ = (y_299 = J.Add(lv_303, (Val)(((J.N(y_299) - J.N(lv_303)) * sstep_27(1d, 4d, d_304)))));
} } }
return y_299;
}
public static double spanH_111(double x_305, double z_306) { Val M_307 = J.Get(SP_110, N.mesa, ref S[619]);
Val Cg_308 = J.Get(SP_110, N.crag, ref S[620]);
Val Hl_309 = J.Get(SP_110, N.hill, ref S[621]);
Val y_310 = J.Add(J.Get(SP_110, N.@base, ref S[622]), (Val)((((fbm_25(((x_305 * 0.05d) + 51d), ((z_306 * 0.05d) + 17d)) - 0.5d) * 2.2d) * (1d - sstep_27(34d, 42d, Lib.Hypot(x_305, z_306))))));
{ Arr t19 = J.It(J.Get(SP_110, N.flat, ref S[623])); for (int it19 = 0; it19 < t19.n; it19++) { Val fx_312 = J.At(t19.a[it19], 0d);
Val fz_313 = J.At(t19.a[it19], 1d);
Val fr_314 = J.At(t19.a[it19], 2d);
{ _ = (y_310 = J.Add(y_310, (Val)(((J.N(J.Get(SP_110, N.@base, ref S[624])) - J.N(y_310)) * (1d - sstep_27((J.N(fr_314) * 0.7d), J.N(fr_314), Lib.Hypot((x_305 - J.N(fx_312)), (z_306 - J.N(fz_313)))))))));
} } }
double dh_311 = Lib.Hypot((x_305 - J.Xn(Hl_309, ref S[625])), (z_306 - J.Zn(Hl_309, ref S[626])));
if ((dh_311 < J.Gn(Hl_309, N.r, ref S[628]))) { _ = (y_310 = (Val)(Lib.Max(J.N(y_310), J.N(J.Add(J.Get(SP_110, N.@base, ref S[629]), (Val)((J.N(J.Get(Hl_309, N.h, ref S[630])) * (0.5d + (0.5d * Lib.Cos(((Math.PI * dh_311) / J.Gn(Hl_309, N.r, ref S[631]))))))))))));
}
_ = (y_310 = (Val)(Lib.Max(J.N(y_310), J.N(J.Add(J.Get(SP_110, N.@base, ref S[632]), (Val)((J.N(J.Get(M_307, N.h, ref S[633])) * (1d - sstep_27(J.Gn(M_307, N.r, ref S[634]), (J.Gn(M_307, N.r, ref S[635]) + 0.25d), Lib.Hypot((x_305 - J.Xn(M_307, ref S[636])), (z_306 - J.Zn(M_307, ref S[637]))))))))))));
return Lib.Max(J.N(y_310), J.N(J.Add(J.Get(SP_110, N.@base, ref S[638]), (Val)((J.N(J.Get(Cg_308, N.h, ref S[639])) * (1d - sstep_27(J.Gn(Cg_308, N.r, ref S[640]), (J.Gn(Cg_308, N.r, ref S[641]) + 0.25d), Lib.Hypot((x_305 - J.Xn(Cg_308, ref S[642])), (z_306 - J.Zn(Cg_308, ref S[643]))))))))));
}
public static Val swayH_113(double x_315, double z_316) { Val y_317 = J.Add(J.Get(SW_112, N.@base, ref S[644]), (Val)((((fbm_25(((x_315 * 0.05d) + 11d), ((z_316 * 0.05d) + 3d)) - 0.5d) * 2d) * (1d - sstep_27(34d, 42d, Lib.Hypot(x_315, z_316))))));
{ Arr t20 = (kept343 ??= J.It(J.A(J.A((-6d), 8d, 0.6d), J.A(12d, 14d, 2.1d), J.A((-28d), (-4d), 1.2d), J.A(8d, (-26d), 2.6d), J.A(30d, 24d, 0.3d)))); for (int it20 = 0; it20 < t20.n; it20++) { Val rx_318 = J.At(t20.a[it20], 0d);
Val rz_319 = J.At(t20.a[it20], 1d);
Val ra_320 = J.At(t20.a[it20], 2d);
{ double dx_321 = (x_315 - J.N(rx_318));
double dz_322 = (z_316 - J.N(rz_319));
double along_323 = ((dx_321 * Lib.Cos(J.N(ra_320))) + (dz_322 * Lib.Sin(J.N(ra_320))));
double across_324 = (((-dx_321) * Lib.Sin(J.N(ra_320))) + (dz_322 * Lib.Cos(J.N(ra_320))));
_ = (y_317 = J.Add(y_317, (Val)(((0.7d * (1d - sstep_27(0.4d, 1.4d, Math.Abs(across_324)))) * (1d - sstep_27(4d, 9d, Math.Abs(along_323)))))));
} } }
{ Arr t21 = J.It(J.Get(SW_112, N.flat, ref S[645])); for (int it21 = 0; it21 < t21.n; it21++) { Val fx_325 = J.At(t21.a[it21], 0d);
Val fz_326 = J.At(t21.a[it21], 1d);
Val fr_327 = J.At(t21.a[it21], 2d);
{ _ = (y_317 = J.Add(y_317, (Val)(((J.N(J.Get(SW_112, N.@base, ref S[646])) - J.N(y_317)) * (1d - sstep_27((J.N(fr_327) * 0.7d), J.N(fr_327), Lib.Hypot((x_315 - J.N(fx_325)), (z_316 - J.N(fz_326)))))))));
} } }
return y_317;
}
public static double trunH_114(double x_328, double z_329) { Val M_330 = J.Get(TR_95, N.mesa, ref S[647]);
Val D_331 = J.Get(TR_95, N.depot, ref S[648]);
double dm_332 = Lib.Hypot((x_328 - J.Xn(M_330, ref S[649])), (z_329 - J.Zn(M_330, ref S[650])));
double dd_333 = Lib.Hypot((x_328 - J.Xn(D_331, ref S[651])), (z_329 - J.Zn(D_331, ref S[652])));
Val y_334 = J.Add(J.Get(TR_95, N.@base, ref S[653]), (Val)(((((fbm_25(((x_328 * 0.04d) + 31d), ((z_329 * 0.04d) + 7d)) - 0.5d) * 1.1d) * (1d - sstep_27(34d, 42d, Lib.Hypot(x_328, z_329)))) * sstep_27((J.Gn(M_330, N.r, ref S[654]) + 1d), (J.Gn(M_330, N.r, ref S[655]) + 4d), dm_332))));
_ = (y_334 = J.Add(y_334, (Val)((J.N(J.Get(D_331, N.h, ref S[656])) * (1d - sstep_27(J.Gn(D_331, N.r0, ref S[657]), J.N(J.Get(D_331, N.r1, ref S[658])), dd_333))))));
return Lib.Max(J.N(y_334), (J.N(J.Get(M_330, N.h, ref S[659])) * (1d - sstep_27(J.Gn(M_330, N.r, ref S[660]), (J.Gn(M_330, N.r, ref S[661]) + 0.3d), dm_332))));
}
public static Val weirH_115(double x_335, double z_336) { double d_337 = Lib.Hypot((x_335 - J.Xn(J.Get(WF_92, N.c, ref S[662]), ref S[663])), (z_336 - J.Zn(J.Get(WF_92, N.c, ref S[664]), ref S[665])));
Val y_338 = J.Add(J.Get(WF_92, N.@base, ref S[666]), (Val)(((((fbm_25(((x_335 * 0.06d) + 3d), ((z_336 * 0.06d) + 9d)) - 0.5d) * 1.4d) * sstep_27((J.Gn(J.Get(WF_92, N.t1, ref S[667]), N.r, ref S[668]) + 2d), (J.Gn(J.Get(WF_92, N.t1, ref S[669]), N.r, ref S[670]) + 6d), d_337)) * (1d - sstep_27(36d, 42d, Lib.Hypot(x_335, z_336))))));
_ = (y_338 = J.Add(y_338, (Val)(((J.N(J.Get(J.Get(WF_92, N.t1, ref S[671]), N.h, ref S[672])) - J.N(J.Get(WF_92, N.@base, ref S[673]))) * (1d - sstep_27(J.Gn(J.Get(WF_92, N.t1, ref S[674]), N.r, ref S[675]), (J.Gn(J.Get(WF_92, N.t1, ref S[676]), N.r, ref S[677]) + 0.8d), d_337))))));
_ = (y_338 = J.Add(y_338, (Val)(((J.N(J.Get(J.Get(WF_92, N.sum, ref S[678]), N.h, ref S[679])) - J.N(J.Get(J.Get(WF_92, N.t1, ref S[680]), N.h, ref S[681]))) * (1d - sstep_27(J.Gn(J.Get(WF_92, N.sum, ref S[682]), N.r, ref S[683]), (J.Gn(J.Get(WF_92, N.sum, ref S[684]), N.r, ref S[685]) + 0.8d), d_337))))));
return y_338;
}
public static Val tindH_116(double x_339, double z_340) { Val y_341 = J.Add(J.Get(TF_91, N.@base, ref S[686]), (Val)(((((fbm_25(((x_339 * 0.05d) + 7d), ((z_340 * 0.05d) + 2d)) - 0.5d) * 2.4d) * sstep_27(5d, 12d, Lib.Hypot((x_339 - J.Xn(J.Get(TF_91, N.heart, ref S[687]), ref S[688])), (z_340 - J.Zn(J.Get(TF_91, N.heart, ref S[689]), ref S[690]))))) * (1d - sstep_27(34d, 42d, Lib.Hypot(x_339, z_340))))));
_ = (y_341 = J.Add(y_341, (Val)((J.N(J.Get(J.Get(TF_91, N.mesa, ref S[691]), N.h, ref S[692])) * (1d - sstep_27(J.Gn(J.Get(TF_91, N.mesa, ref S[693]), N.r, ref S[694]), (J.Gn(J.Get(TF_91, N.mesa, ref S[695]), N.r, ref S[696]) + 1.2d), Lib.Hypot((x_339 - J.Xn(J.Get(TF_91, N.mesa, ref S[697]), ref S[698])), (z_340 - J.Zn(J.Get(TF_91, N.mesa, ref S[699]), ref S[700])))))))));
return y_341;
}
public static double wickField_118(double x_342, double z_343) { double k_344 = 0d;
{ Arr t22 = J.It(J.Get(WICK_117, N.fields, ref S[701])); for (int it22 = 0; it22 < t22.n; it22++) { Val cx_345 = J.At(t22.a[it22], 0d);
Val cz_346 = J.At(t22.a[it22], 1d);
Val a_347 = J.At(t22.a[it22], 2d);
Val b_348 = J.At(t22.a[it22], 3d);
Val r_349 = J.At(t22.a[it22], 4d);
{ double dx_350 = (x_342 - J.N(cx_345));
double dz_351 = (z_343 - J.N(cz_346));
double u_352 = (((dx_350 * Lib.Cos(J.N(r_349))) + (dz_351 * Lib.Sin(J.N(r_349)))) / J.N(a_347));
double w_353 = (((dz_351 * Lib.Cos(J.N(r_349))) - (dx_350 * Lib.Sin(J.N(r_349)))) / J.N(b_348));
_ = (k_344 = Lib.Max(k_344, (1d - sstep_27(0.86d, 1.02d, Lib.Max(Math.Abs(u_352), Math.Abs(w_353))))));
} } }
return k_344;
}
public static double wickH_119(Val x_354, Val z_355) { double d_356 = Lib.Hypot((J.N(x_354) - J.Xn(J.Get(WICK_117, N.square, ref S[702]), ref S[703])), (J.N(z_355) - J.Zn(J.Get(WICK_117, N.square, ref S[704]), ref S[705])));
Val b_357 = J.Get(WICK_117, N.bluff, ref S[706]);
Val m_358 = J.Get(WICK_117, N.mill, ref S[707]);
double flat_359 = (sstep_27(26d, 46d, d_356) * sstep_27((J.Gn(b_357, N.r, ref S[708]) + 1d), (J.Gn(b_357, N.r, ref S[709]) + 16d), Lib.Hypot((J.N(x_354) - J.Xn(b_357, ref S[710])), (J.N(z_355) - J.Zn(b_357, ref S[711])))));
return ((((((((fbm_25(((J.N(x_354) * 0.035d) + 21d), ((J.N(z_355) * 0.035d) + 9d)) - 0.5d) * 9d) * flat_359) + (15d * g_26((J.N(x_354) - J.Xn(m_358, ref S[712])), (J.N(z_355) - J.Zn(m_358, ref S[713])), 17d))) + (J.N(J.Get(b_357, N.h, ref S[714])) * (1d - sstep_27(J.Gn(b_357, N.r, ref S[715]), (J.Gn(b_357, N.r, ref S[716]) + 5d), (Lib.Hypot((J.N(x_354) - J.Xn(b_357, ref S[717])), (J.N(z_355) - J.Zn(b_357, ref S[718]))) + ((fbm_25((J.N(x_354) * 0.12d), (J.N(z_355) * 0.12d)) - 0.5d) * 5d)))))) + (7d * g_26(J.N(J.Add(x_354, (Val)(66d))), (J.N(z_355) - 58d), 14d))) + (5d * g_26((J.N(x_354) - 66d), (J.N(z_355) - 52d), 12d))) - (4d * g_26((J.N(x_354) - 20d), J.N(J.Add(z_355, (Val)(58d))), 9d)));
}
public static double reedH_121(Val x_360, Val z_361) { double d_362 = Lib.Hypot(J.N(x_360), J.N(z_361));
double n_363 = (fbm_25(((J.N(x_360) * 0.09d) + 3d), ((J.N(z_361) * 0.09d) + 8d)) - 0.5d);
double y_364 = (((-6d) + (n_363 * 2.4d)) + ((8d + (n_363 * 5d)) * sstep_27(133d, 143d, d_362)));
{ Arr t23 = J.It((Val)J.A0().Add(J.A(J.X(J.Get(REED_120, N.harbour, ref S[719]), ref S[720]), J.Z(J.Get(REED_120, N.harbour, ref S[721]), ref S[722]), J.Get(J.Get(REED_120, N.harbour, ref S[723]), N.r, ref S[724]), J.Get(J.Get(REED_120, N.harbour, ref S[725]), N.h, ref S[726]))).Add(J.A(J.X(J.Get(REED_120, N.lamp, ref S[727]), ref S[728]), J.Z(J.Get(REED_120, N.lamp, ref S[729]), ref S[730]), J.Get(J.Get(REED_120, N.lamp, ref S[731]), N.r, ref S[732]), J.Get(J.Get(REED_120, N.lamp, ref S[733]), N.h, ref S[734]))).AddAll(J.Get(REED_120, N.shoals, ref S[735]))); for (int it23 = 0; it23 < t23.n; it23++) { Val cx_365 = J.At(t23.a[it23], 0d);
Val cz_366 = J.At(t23.a[it23], 1d);
Val r_367 = J.At(t23.a[it23], 2d);
Val h_368 = J.At(t23.a[it23], 3d);
{ double e_369 = (Lib.Hypot((J.N(x_360) - J.N(cx_365)), (J.N(z_361) - J.N(cz_366))) + (n_363 * 5d));
if ((e_369 > (J.N(r_367) * 1.4d))) { continue;
}
double k_370 = (1d - sstep_27((J.N(r_367) * 0.62d), (J.N(r_367) * 1.3d), e_369));
_ = (y_364 = Lib.Max(y_364, (y_364 + ((J.N(J.Add(h_368, (Val)((n_363 * ((J.N(r_367) > 20d) ? 0.6d : 1.6d))))) - y_364) * k_370))));
} } }
return y_364;
}
public static double downH_123(Val x_371, Val z_372) { double d_373 = Lib.Hypot(J.N(x_371), J.N(z_372));
double hx_374 = (J.N(x_371) - J.Xn(J.Get(DOWN_122, N.horn, ref S[736]), ref S[737]));
double hz_375 = (J.N(z_372) - J.Zn(J.Get(DOWN_122, N.horn, ref S[738]), ref S[739]));
double y_376 = (((13d + (6.2d * Lib.Sin(((J.N(x_371) * 0.084d) + (0.7d * Lib.Sin((J.N(z_372) * 0.031d))))))) + (4.6d * Lib.Sin((((J.N(z_372) * 0.078d) + 1.2d) + (0.6d * Lib.Sin((J.N(x_371) * 0.027d))))))) + (14d * Math.Exp(((-((hx_374 * hx_374) + (hz_375 * hz_375))) / 1100d))));
_ = (y_376 += ((8d - y_376) * sstep_27(138d, 156d, d_373)));
double k_377 = (1d - sstep_27((J.Gn(J.Get(DOWN_122, N.hark, ref S[740]), N.r, ref S[741]) * 0.8d), (J.Gn(J.Get(DOWN_122, N.hark, ref S[742]), N.r, ref S[743]) * 1.9d), Lib.Hypot((J.N(x_371) - J.Xn(J.Get(DOWN_122, N.hark, ref S[744]), ref S[745])), (J.N(z_372) - J.Zn(J.Get(DOWN_122, N.hark, ref S[746]), ref S[747])))));
return (y_376 + ((9d - y_376) * k_377));
}
public static double hollH_125(Val x_378, Val z_379) { double d_380 = Lib.Hypot(J.N(x_378), J.N(z_379));
double n_381 = (fbm_25(((J.N(x_378) * 0.05d) + 11d), ((J.N(z_379) * 0.05d) + 4d)) - 0.5d);
double y_382 = ((n_381 * 2d) + ((7.4d + (n_381 * 3d)) * sstep_27(66d, 88d, d_380)));
{ Arr t24 = J.It((Val)J.A0().Add(J.A(J.X(J.Get(HOLL_124, N.well, ref S[748]), ref S[749]), J.Z(J.Get(HOLL_124, N.well, ref S[750]), ref S[751]), J.Get(J.Get(HOLL_124, N.well, ref S[752]), N.r, ref S[753]), J.Get(J.Get(HOLL_124, N.well, ref S[754]), N.h, ref S[755]))).Add(J.A(J.X(J.Get(HOLL_124, N.street, ref S[756]), ref S[757]), J.Z(J.Get(HOLL_124, N.street, ref S[758]), ref S[759]), J.Get(J.Get(HOLL_124, N.street, ref S[760]), N.r, ref S[761]), J.Get(J.Get(HOLL_124, N.street, ref S[762]), N.h, ref S[763]))).AddAll(J.Get(HOLL_124, N.dry, ref S[764]))); for (int it24 = 0; it24 < t24.n; it24++) { Val cx_383 = J.At(t24.a[it24], 0d);
Val cz_384 = J.At(t24.a[it24], 1d);
Val r_385 = J.At(t24.a[it24], 2d);
Val h_386 = J.At(t24.a[it24], 3d);
{ double k_387 = (1d - sstep_27((J.N(r_385) * 0.75d), (J.N(r_385) * 1.5d), Lib.Hypot((J.N(x_378) - J.N(cx_383)), (J.N(z_379) - J.N(cz_384)))));
_ = (y_382 += ((J.N(h_386) - y_382) * k_387));
} } }
return y_382;
}
public static double fairH_127(Val x_388, Val z_389) { double d_390 = Lib.Hypot(J.N(x_388), J.N(z_389));
return (2.5d + (((fbm_25(((J.N(x_388) * 0.04d) + 2d), ((J.N(z_389) * 0.04d) + 7d)) - 0.5d) * 3d) * sstep_27(48d, 84d, d_390)));
}
public static Val LEVEL_OF_132(Val id_599) { Val r_600 = J.GetK(REGION_131, id_599);
return (J.Eq(r_600, (Val)("arena")) ? (Val)("hush") : r_600);
}
public static Val levelSees_134(Val level_602) { Val r_603 = J.M(ROADS_129, N.find, ref S[765], J.F1((_134, x_604) => (Val)(J.Eq((Val)(("road-" + J.S(J.Get(x_604, N.to, ref S[766])))), level_602))));
if (J.T(r_603)) { return Lib.New_Set(J.A(level_602, J.Get(r_603, N.from, ref S[767]), J.Get(r_603, N.to, ref S[768])));
}
return Lib.New_Set((Val)J.A0().Add(level_602).AddAll(J.M(J.M(ROADS_129, N.filter, ref S[769], J.F1((_135, x_605) => (Val)((J.Eq(J.Get(x_605, N.from, ref S[770]), level_602) || J.Eq(J.Get(x_605, N.to, ref S[771]), level_602))))), N.map, ref S[772], J.F1((_136, x_606) => (Val)(("road-" + J.S(J.Get(x_606, N.to, ref S[773]))))))));
}
public static Val levelAt_135(double x_607, double z_608, double margin_609) { double best_610 = 1000000000d;
Val id_611 = Val.Null;
{ Arr t26 = J.It(ISLANDS_128); for (int it26 = 0; it26 < t26.n; it26++) { Val isl_612 = t26.a[it26];
{ double d_613 = (Lib.Hypot((x_607 - J.Gn(isl_612, N.cx, ref S[774])), (z_608 - J.N(J.Get(isl_612, N.cz, ref S[775])))) - (J.N(J.Get(isl_612, N.R, ref S[776])) * J.N((J.T(out Val t27, J.Get(isl_612, N.S, ref S[777])) ? t27 : (Val)(1d)))));
if ((d_613 < best_610)) { _ = (best_610 = d_613);
_ = (id_611 = J.Get(isl_612, N.id, ref S[778]));
}
} } }
return ((best_610 < margin_609) ? LEVEL_OF_132(id_611) : Val.Null);
}
public static Val regionAt_136(double x_614, double z_615, Val p138_2) { Val yRef_616 = J.Def(p138_2) ? p138_2 : (Val)(1000000000d);
double best_617 = (-double.PositiveInfinity);
Val id_618 = Val.Null;
{ Arr t28 = J.It(nearIsles_143(x_614, z_615)); for (int it28 = 0; it28 < t28.n; it28++) { Val isl_619 = t28.a[it28];
{ Val S_620 = (J.T(out Val t29, J.Get(isl_619, N.S, ref S[779])) ? t29 : (Val)(1d));
double lx_621 = ((x_614 - J.Gn(isl_619, N.cx, ref S[780])) / J.N(S_620));
double lz_622 = ((z_615 - J.N(J.Get(isl_619, N.cz, ref S[781]))) / J.N(S_620));
double r2_623 = ((lx_621 * lx_621) + (lz_622 * lz_622));
if (((r2_623 > ((J.N(J.Get(isl_619, N.R, ref S[784])) * J.N(J.Get(isl_619, N.R, ref S[785]))) * 1.5d)) || (Math.Sqrt(r2_623) > edgeR_138(isl_619, Lib.Atan2(lz_622, lx_621))))) { continue;
}
double y_624 = (J.Gn(isl_619, N.cy, ref S[786]) + localH_139(isl_619, lx_621, lz_622));
if (((y_624 <= J.N(J.Add(J.Add(yRef_616, (Val)(0.7d)), (Val)(((J.N(J.Get(isl_619, N.R, ref S[790])) < 10d) ? 1.2d : 4d))))) && (y_624 > best_617))) { _ = (best_617 = y_624);
_ = (id_618 = J.Get(isl_619, N.id, ref S[791]));
}
} } }
return (J.T(out Val t30, id_618) ? J.GetK(REGION_131, id_618) : t30);
}
public static Val surfaceAt_137(Val x_625, Val z_626) { double best_627 = (-double.PositiveInfinity);
Val id_628 = Val.Null;
{ Arr t31 = J.It(nearIsles_143(J.N(x_625), J.N(z_626))); for (int it31 = 0; it31 < t31.n; it31++) { Val isl_629 = t31.a[it31];
{ Val S_630 = (J.T(out Val t32, J.Get(isl_629, N.S, ref S[792])) ? t32 : (Val)(1d));
double lx_631 = ((J.N(x_625) - J.Gn(isl_629, N.cx, ref S[793])) / J.N(S_630));
double lz_632 = ((J.N(z_626) - J.N(J.Get(isl_629, N.cz, ref S[794]))) / J.N(S_630));
double r2_633 = ((lx_631 * lx_631) + (lz_632 * lz_632));
if (((r2_633 > ((J.N(J.Get(isl_629, N.R, ref S[797])) * J.N(J.Get(isl_629, N.R, ref S[798]))) * 1.5d)) || (Math.Sqrt(r2_633) > edgeR_138(isl_629, Lib.Atan2(lz_632, lx_631))))) { continue;
}
double y_634 = (J.Gn(isl_629, N.cy, ref S[799]) + localH_139(isl_629, lx_631, lz_632));
if ((y_634 > best_627)) { _ = (best_627 = y_634);
_ = (id_628 = J.Get(isl_629, N.id, ref S[800]));
}
} } }
return (J.T(out Val t33, id_628) ? J.O(L64, best_627, id_628, J.GetK(REGION_131, id_628)) : t33);
}
public static double edgeR_138(Val isl_635, double ang_636) { double s_637 = (J.N(J.Get(isl_635, N.seed, ref S[801])) * 1.7d);
return (J.N(J.Get(isl_635, N.R, ref S[802])) * (((1d + (J.N(J.Get(isl_635, N.wob, ref S[803])) * Lib.Sin(((3d * ang_636) + s_637)))) + ((J.N(J.Get(isl_635, N.wob, ref S[804])) * 0.6d) * Lib.Sin(((5d * ang_636) + (s_637 * 2.3d))))) + ((J.N(J.Get(isl_635, N.wob, ref S[805])) * 0.4d) * Lib.Sin(((9d * ang_636) + (s_637 * 4.1d))))));
}
public static double localH_139(Val isl_638, double lx_639, double lz_640) { double r_641 = Lib.Hypot(lx_639, lz_640);
double R_642 = edgeR_138(isl_638, Lib.Atan2(lz_640, lx_639));
return (J.N(J.M(isl_638, N.h, ref S[806], lx_639, lz_640)) - (1.1d * sstep_27(0.86d, 1d, (r_641 / R_642))));
}
public static Val nearIsles_143(double x_643, double z_644) { if ((!J.T(near_142) || !J.Eq(J.Get(near_142, N.n, ref S[807]), (Val)(J.Len(ISLANDS_128))))) { _ = (near_142 = Lib.New_Map());
_ = J.Set(near_142, N.n, ref S[808], J.Len(ISLANDS_128));
{ Arr t35 = J.It(ISLANDS_128); for (int it35 = 0; it35 < t35.n; it35++) { Val isl_645 = t35.a[it35];
{ double r_646 = ((J.N(J.Get(isl_645, N.R, ref S[809])) * J.N((J.T(out Val t36, J.Get(isl_645, N.S, ref S[810])) ? t36 : (Val)(1d)))) * 1.23d);
double f_647(Val v_648) => Math.Floor((J.N(v_648) / CELL_140));
{ double i_649 = f_647((Val)((J.Gn(isl_645, N.cx, ref S[811]) - r_646)));
for (; (i_649 <= f_647((Val)((J.Gn(isl_645, N.cx, ref S[813]) + r_646)))); i_649++) { { { double j_650 = f_647((Val)((J.N(J.Get(isl_645, N.cz, ref S[814])) - r_646)));
for (; (j_650 <= f_647(J.Add(J.Get(isl_645, N.cz, ref S[816]), (Val)(r_646)))); j_650++) { { double k_651 = ((i_649 * 100003d) + j_650);
if (J.T(J.M(near_142, N.has, ref S[817], k_651))) { _ = J.M(J.M(near_142, N.get, ref S[818], k_651), N.push, ref S[819], isl_645);
} else { _ = J.M(near_142, N.set, ref S[820], k_651, J.A(isl_645));
}
} } }
} } }
} } }
}
return (J.T(out Val t37, J.M(near_142, N.get, ref S[821], ((Math.Floor((x_643 / CELL_140)) * 100003d) + Math.Floor((z_644 / CELL_140))))) ? t37 : NONE_141);
}
public static double groundAt_144(double x_652, double z_653, double yRef_654) { double best_655 = (-double.PositiveInfinity);
{ Arr t38 = J.It(nearIsles_143(x_652, z_653)); for (int it38 = 0; it38 < t38.n; it38++) { Val isl_656 = t38.a[it38];
{ Val S_657 = (J.T(out Val t39, J.Get(isl_656, N.S, ref S[822])) ? t39 : (Val)(1d));
double lx_658 = ((x_652 - J.Gn(isl_656, N.cx, ref S[823])) / J.N(S_657));
double lz_659 = ((z_653 - J.N(J.Get(isl_656, N.cz, ref S[824]))) / J.N(S_657));
double r2_660 = ((lx_658 * lx_658) + (lz_659 * lz_659));
if ((r2_660 > ((J.N(J.Get(isl_656, N.R, ref S[827])) * J.N(J.Get(isl_656, N.R, ref S[828]))) * 1.5d))) { continue;
}
if ((Math.Sqrt(r2_660) > edgeR_138(isl_656, Lib.Atan2(lz_659, lx_658)))) { continue;
}
double y_661 = (J.Gn(isl_656, N.cy, ref S[829]) + localH_139(isl_656, lx_658, lz_659));
{ Arr t40 = J.It(WATERS_87); for (int it40 = 0; it40 < t40.n; it40++) { Val w_662 = t40.a[it40];
{ if (J.Eq(J.Get(w_662, N.island, ref S[830]), J.Get(isl_656, N.id, ref S[831]))) { double wy_663 = (J.N(J.Add(J.Get(isl_656, N.cy, ref S[832]), J.Get(w_662, N.level, ref S[833]))) - 0.75d);
if ((y_661 < wy_663)) { _ = (y_661 = wy_663);
}
}
} } }
if (((y_661 <= ((yRef_654 + 0.7d) + ((J.N(J.Get(isl_656, N.R, ref S[837])) < 10d) ? 1.2d : 4d))) && (y_661 > best_655))) { _ = (best_655 = y_661);
}
} } }
return best_655;
}
public static Val lakeAt_145(double x_664, double z_665, bool full_666) { { Arr t41 = J.It(WATERS_87); for (int it41 = 0; it41 < t41.n; it41++) { Val w_667 = t41.a[it41];
{ Val m_668 = J.GetK(byId_130, J.Get(w_667, N.island, ref S[838]));
Val S_669 = (J.T(out Val t42, J.Get(m_668, N.S, ref S[839])) ? t42 : (Val)(1d));
double lx_670 = ((x_664 - J.Gn(m_668, N.cx, ref S[840])) / J.N(S_669));
double lz_671 = ((z_665 - J.N(J.Get(m_668, N.cz, ref S[841]))) / J.N(S_669));
double dx_672 = (lx_670 - J.Gn(w_667, N.lx, ref S[842]));
double dz_673 = (lz_671 - J.N(J.Get(w_667, N.lz, ref S[843])));
if ((((dx_672 * dx_672) + (dz_673 * dz_673)) >= (J.Gn(w_667, N.r, ref S[846]) * J.Gn(w_667, N.r, ref S[847])))) { continue;
}
Val y_674 = J.Add(J.Get(m_668, N.cy, ref S[848]), (full_666 ? (J.NN(out Val t43, J.Get(w_667, N.full, ref S[849])) ? t43 : J.Get(w_667, N.level, ref S[850])) : J.Get(w_667, N.level, ref S[851])));
double depth_675 = ((J.N(y_674) - J.Gn(m_668, N.cy, ref S[852])) - localH_139(m_668, lx_670, lz_671));
if ((depth_675 > 0d)) { return J.O(L65, y_674, depth_675, (J.Gn(m_668, N.cx, ref S[853]) + (J.Gn(w_667, N.lx, ref S[854]) * J.N(S_669))), J.Add(J.Get(m_668, N.cz, ref S[855]), (Val)((J.N(J.Get(w_667, N.lz, ref S[856])) * J.N(S_669)))));
}
} } }
return Val.Null;
}
public static bool inWater_146(double x_676, double z_677, double y_678) { { Arr t44 = J.It(WATERS_87); for (int it44 = 0; it44 < t44.n; it44++) { Val w_679 = t44.a[it44];
{ Val m_680 = J.GetK(byId_130, J.Get(w_679, N.island, ref S[857]));
Val S_681 = (J.T(out Val t45, J.Get(m_680, N.S, ref S[858])) ? t45 : (Val)(1d));
double lx_682 = (((x_676 - J.Gn(m_680, N.cx, ref S[859])) / J.N(S_681)) - J.Gn(w_679, N.lx, ref S[860]));
double lz_683 = (((z_677 - J.N(J.Get(m_680, N.cz, ref S[861]))) / J.N(S_681)) - J.N(J.Get(w_679, N.lz, ref S[862])));
if ((((((lx_682 * lx_682) + (lz_683 * lz_683)) < (J.Gn(w_679, N.r, ref S[865]) * J.Gn(w_679, N.r, ref S[866]))) && (y_678 < J.N(J.Add(J.Add(J.Get(m_680, N.cy, ref S[869]), J.Get(w_679, N.level, ref S[870])), (Val)(0.1d))))) && ((J.Gn(m_680, N.cy, ref S[876]) + localH_139(m_680, ((x_676 - J.Gn(m_680, N.cx, ref S[877])) / J.N(S_681)), ((z_677 - J.N(J.Get(m_680, N.cz, ref S[878]))) / J.N(S_681)))) < J.N(J.Add(J.Get(m_680, N.cy, ref S[879]), J.Get(w_679, N.level, ref S[880])))))) { return true;
}
} } }
return false;
}
public static Val P_147(Val id_684, double lx_685, double lz_686, double up_687) { Val i_688 = J.GetK(byId_130, id_684);
Val S_689 = (J.T(out Val t46, J.Get(i_688, N.S, ref S[881])) ? t46 : (Val)(1d));
return (Val)new Three.Vector3((J.Gn(i_688, N.cx, ref S[882]) + (lx_685 * J.N(S_689))), ((J.Gn(i_688, N.cy, ref S[883]) + localH_139(i_688, lx_685, lz_686)) + up_687), J.Add(J.Get(i_688, N.cz, ref S[884]), (Val)((lz_686 * J.N(S_689)))));
}
public static Val PW_148(string id_690, double wx_691, double wz_692, double up_693) { Val S_694 = (J.T(out Val t47, J.Get(J.GetK(byId_130, id_690), N.S, ref S[885])) ? t47 : (Val)(1d));
return P_147((Val)(id_690), (wx_691 / J.N(S_694)), (wz_692 / J.N(S_694)), up_693);
}
public static Val PA_149(string id_695, double ax_696, double az_697, double dx_698, double dz_699, double up_700) { Val S_701 = (J.T(out Val t48, J.Get(J.GetK(byId_130, id_695), N.S, ref S[886])) ? t48 : (Val)(1d));
return P_147((Val)(id_695), (ax_696 + (dx_698 / J.N(S_701))), (az_697 + (dz_699 / J.N(S_701))), up_700);
}
public static Val islandScale_150(string id_702) { return (J.T(out Val t49, J.Get(J.GetK(byId_130, id_702), N.S, ref S[887])) ? t49 : (Val)(1d));
}
public static double distToEdge_151(double x_703, double z_704) { double best_705 = (-1000000000d);
{ Arr t50 = J.It(ISLANDS_128); for (int it50 = 0; it50 < t50.n; it50++) { Val isl_706 = t50.a[it50];
{ Val S_707 = (J.T(out Val t51, J.Get(isl_706, N.S, ref S[888])) ? t51 : (Val)(1d));
double lx_708 = ((x_703 - J.Gn(isl_706, N.cx, ref S[889])) / J.N(S_707));
double lz_709 = ((z_704 - J.N(J.Get(isl_706, N.cz, ref S[890]))) / J.N(S_707));
double d_710 = ((edgeR_138(isl_706, Lib.Atan2(lz_709, lx_708)) - Lib.Hypot(lx_708, lz_709)) * J.N(S_707));
if ((d_710 > best_705)) { _ = (best_705 = d_710);
}
} } }
return best_705;
}
public static double segDist_153(double x_711, double z_712, Val p_713, Val q_714) { double dx_715 = (J.Xn(q_714, ref S[891]) - J.Xn(p_713, ref S[892]));
double dz_716 = (J.Zn(q_714, ref S[893]) - J.Zn(p_713, ref S[894]));
double t_717 = Lib.Max(0d, Lib.Min(1d, ((((x_711 - J.Xn(p_713, ref S[895])) * dx_715) + ((z_712 - J.Zn(p_713, ref S[896])) * dz_716)) / ((dx_715 * dx_715) + (dz_716 * dz_716)))));
return Lib.Hypot(((x_711 - J.Xn(p_713, ref S[897])) - (dx_715 * t_717)), ((z_712 - J.Zn(p_713, ref S[898])) - (dz_716 * t_717)));
}
public static double rampAt_156(double x_718, double z_719, double yRef_720) { double best_721 = (-double.PositiveInfinity);
{ Arr t52 = J.It(ramps_155); for (int it52 = 0; it52 < t52.n; it52++) { Val r_722 = t52.a[it52];
{ double dx_723 = (J.Xn(J.Get(r_722, N.b, ref S[899]), ref S[900]) - J.Xn(J.Get(r_722, N.a, ref S[901]), ref S[902]));
double dz_724 = (J.Zn(J.Get(r_722, N.b, ref S[903]), ref S[904]) - J.Zn(J.Get(r_722, N.a, ref S[905]), ref S[906]));
double len2_725 = ((dx_723 * dx_723) + (dz_724 * dz_724));
double t_726 = ((((x_718 - J.Xn(J.Get(r_722, N.a, ref S[907]), ref S[908])) * dx_723) + ((z_719 - J.Zn(J.Get(r_722, N.a, ref S[909]), ref S[910])) * dz_724)) / len2_725);
if (((t_726 < (-0.02d)) || (t_726 > 1.02d))) { continue;
}
double px_727 = (J.Xn(J.Get(r_722, N.a, ref S[911]), ref S[912]) + (dx_723 * t_726));
double pz_728 = (J.Zn(J.Get(r_722, N.a, ref S[913]), ref S[914]) + (dz_724 * t_726));
if ((Lib.Hypot((x_718 - px_727), (z_719 - pz_728)) > J.N(J.Get(r_722, N.w, ref S[916])))) { continue;
}
double y_729 = (J.Yn(J.Get(r_722, N.a, ref S[917]), ref S[918]) + ((J.Yn(J.Get(r_722, N.b, ref S[919]), ref S[920]) - J.Yn(J.Get(r_722, N.a, ref S[921]), ref S[922])) * Lib.Min(1d, Lib.Max(0d, t_726))));
if (((y_729 <= (yRef_720 + 0.7d)) && (y_729 > best_721))) { _ = (best_721 = y_729);
}
} } }
return best_721;
}
public static Val C_157(double h_730) => (Val)new Three.Color(h_730);
public static double distToPaths_159(Val isl_731, double lx_732, double lz_733) { double best_734 = 1000000000d;
{ Arr t53 = J.It(J.Get(isl_731, N.paths, ref S[923])); for (int it53 = 0; it53 < t53.n; it53++) { Val p_735 = t53.a[it53];
{ { double i_736 = 0d;
for (; (i_736 < (J.Len(p_735) - 1d)); i_736++) { { Val ax_737 = J.At(J.At(p_735, i_736), 0d);
Val az_738 = J.At(J.At(p_735, i_736), 1d);
Val bx_739 = J.At(J.At(p_735, (i_736 + 1d)), 0d);
Val bz_740 = J.At(J.At(p_735, (i_736 + 1d)), 1d);
double dx_741 = (J.N(bx_739) - J.N(ax_737));
double dz_742 = (J.N(bz_740) - J.N(az_738));
double t_743 = Lib.Min(1d, Lib.Max(0d, ((((lx_732 - J.N(ax_737)) * dx_741) + ((lz_733 - J.N(az_738)) * dz_742)) / ((dx_741 * dx_741) + (dz_742 * dz_742)))));
double d_744 = Lib.Hypot(((lx_732 - J.N(ax_737)) - (dx_741 * t_743)), ((lz_733 - J.N(az_738)) - (dz_742 * t_743)));
if ((d_744 < best_734)) { _ = (best_734 = d_744);
}
} } }
} } }
return best_734;
}
public static Val surface_161(Val isl_745, double lx_746, double lz_747) { double n_748 = fbm_25(((lx_746 * 0.11d) + (J.N(J.Get(isl_745, N.seed, ref S[924])) * 9d)), (lz_747 * 0.11d));
double n2_749 = fbm_25((lx_746 * 0.5d), J.N(J.Add((Val)((lz_747 * 0.5d)), J.Get(isl_745, N.seed, ref S[925]))));
_ = J.M(J.M(J.M(tmpC_160, N.copy, ref S[926], J.Get(PAL_158, N.grassA, ref S[927])), N.lerp, ref S[928], J.Get(PAL_158, N.grassB, ref S[929]), sstep_27(0.35d, 0.7d, n_748)), N.lerp, ref S[930], J.Get(PAL_158, N.grassC, ref S[931]), (sstep_27(0.55d, 0.8d, n2_749) * 0.5d));
Val grow_750 = J.Get(isl_745, N.grass, ref S[932]);
double e_751 = 0.6d;
double sx_752 = (J.N(J.M(isl_745, N.h, ref S[933], (lx_746 + e_751), lz_747)) - J.N(J.M(isl_745, N.h, ref S[934], (lx_746 - e_751), lz_747)));
double sz_753 = (J.N(J.M(isl_745, N.h, ref S[935], lx_746, (lz_747 + e_751))) - J.N(J.M(isl_745, N.h, ref S[936], lx_746, (lz_747 - e_751))));
double slope_754 = (Lib.Hypot(sx_752, sz_753) / (2d * e_751));
double rocky_755 = sstep_27(0.62d, 0.9d, (slope_754 + ((n2_749 - 0.5d) * 0.3d)));
_ = J.M(tmpC_160, N.lerp, ref S[937], J.Get(PAL_158, N.rock, ref S[938]), rocky_755);
_ = (grow_750 = (J.N(grow_750) * (1d - rocky_755)));
double pd_756 = distToPaths_159(isl_745, lx_746, lz_747);
double pth_757 = (1d - sstep_27(1.1d, 2.3d, (pd_756 + ((n2_749 - 0.5d) * 1.2d))));
_ = J.M(tmpC_160, N.lerp, ref S[939], J.Get(PAL_158, N.path, ref S[940]), (pth_757 * 0.9d));
_ = (grow_750 = (J.N(grow_750) * (1d - sstep_27(0.2d, 0.6d, pth_757))));
if (J.Eq(J.Get(isl_745, N.id, ref S[941]), (Val)("main"))) { if ((!J.T(rocky_755) && (pth_757 < 0.5d))) { _ = J.M(tmpC_160, N.lerp, ref S[942], J.Get(PAL_158, N.autumnGrass, ref S[943]), (0.25d + (0.55d * sstep_27(0.4d, 0.68d, n_748))));
}
double d_758 = Lib.Hypot((lx_746 - J.Gn(POND_85, N.lx, ref S[944])), (lz_747 - J.N(J.Get(POND_85, N.lz, ref S[945]))));
double s_759 = (1d - sstep_27((J.Gn(POND_85, N.r, ref S[946]) - 1.5d), (J.Gn(POND_85, N.r, ref S[947]) + 2.2d), d_758));
_ = J.M(tmpC_160, N.lerp, ref S[948], J.Get(PAL_158, N.sand, ref S[949]), s_759);
_ = (grow_750 = (J.N(grow_750) * (1d - sstep_27(0.1d, 0.5d, s_759))));
double dais_760 = (1d - sstep_27(6.5d, 8d, Lib.Hypot(lx_746, lz_747)));
_ = J.M(tmpC_160, N.lerp, ref S[950], J.Get(PAL_158, N.rock, ref S[951]), (dais_760 * 0.85d));
_ = (grow_750 = (J.N(grow_750) * (1d - dais_760)));
}
if (J.Eq(J.Get(isl_745, N.id, ref S[952]), (Val)("wick"))) { if ((!J.T(rocky_755) && (pth_757 < 0.5d))) { _ = J.M(tmpC_160, N.lerp, ref S[953], J.Get(PAL_158, N.autumnGrass, ref S[954]), (0.38d + (0.4d * sstep_27(0.4d, 0.68d, n_748))));
}
double w_761 = ((wickField_118(lx_746, lz_747) * (1d - rocky_755)) * (1d - pth_757));
_ = J.M(tmpC_160, N.lerp, ref S[955], J.Get(PAL_158, N.wheat, ref S[956]), (w_761 * 0.95d));
}
if (J.Eq(J.Get(isl_745, N.id, ref S[957]), (Val)("down"))) { double t_762 = sstep_27(5d, 24d, localH_139(isl_745, lx_746, lz_747));
_ = J.M(tmpC_160, N.lerp, ref S[958], J.Get(PAL_158, N.mumClover, ref S[959]), (0.3d + (0.4d * t_762)));
if ((Lib.Hypot((lx_746 - J.Xn(J.Get(DOWN_122, N.torn, ref S[966]), ref S[967])), (lz_747 - J.Zn(J.Get(DOWN_122, N.torn, ref S[968]), ref S[969]))) < (J.Gn(J.Get(DOWN_122, N.torn, ref S[970]), N.r, ref S[971]) * (0.8d + (n2_749 * 0.3d))))) { _ = J.M(tmpC_160, N.lerp, ref S[972], J.Get(PAL_158, N.mumDark, ref S[973]), 0.55d);
_ = (grow_750 = (J.N(grow_750) * 0.25d));
}
}
if (J.Eq(J.Get(isl_745, N.id, ref S[974]), (Val)("holl"))) { _ = J.M(tmpC_160, N.lerp, ref S[975], J.Get(PAL_158, N.mumDark, ref S[976]), (0.16d + (0.22d * (1d - sstep_27(3d, 6d, localH_139(isl_745, lx_746, lz_747))))));
}
if (J.Eq(J.Get(isl_745, N.id, ref S[977]), (Val)("reed"))) { double wet_763 = (1d - sstep_27(0.5d, 1.7d, (localH_139(isl_745, lx_746, lz_747) + (n2_749 - 0.5d))));
_ = J.M(tmpC_160, N.lerp, ref S[978], J.Get(PAL_158, N.sand, ref S[979]), (wet_763 * (1d - (rocky_755 * 0.6d))));
_ = (grow_750 = (J.N(grow_750) * (1d - sstep_27(0.05d, 0.4d, wet_763))));
_ = J.M(tmpC_160, N.lerp, ref S[980], J.Get(PAL_158, N.reed, ref S[981]), (0.2d * (1d - wet_763)));
}
if (J.Eq(J.Get(isl_745, N.id, ref S[982]), (Val)("mist"))) { _ = J.M(tmpC_160, N.lerp, ref S[983], J.Get(PAL_158, N.reed, ref S[984]), 0.3d);
Val h_764 = J.M(isl_745, N.h, ref S[985], lx_746, lz_747);
double bed_765 = (1d - sstep_27((-1.7d), (-0.3d), J.N(h_764)));
_ = J.M(tmpC_160, N.lerp, ref S[986], J.Get(PAL_158, N.mud, ref S[987]), bed_765);
_ = (grow_750 = (J.N(grow_750) * (1d - sstep_27(0.05d, 0.4d, bed_765))));
double top_766 = (1d - sstep_27(2.4d, 3.6d, Lib.Hypot(lx_746, lz_747)));
_ = J.M(tmpC_160, N.lerp, ref S[988], J.Get(PAL_158, N.rock, ref S[989]), (top_766 * 0.85d));
_ = (grow_750 = (J.N(grow_750) * (1d - top_766)));
}
if (J.Eq(J.Get(isl_745, N.id, ref S[990]), (Val)("arena"))) { double ring_767 = (1d - sstep_27(0.6d, 1.4d, Math.Abs((Lib.Hypot(lx_746, lz_747) - 10.5d))));
_ = J.M(tmpC_160, N.lerp, ref S[991], J.Get(PAL_158, N.rock, ref S[992]), (0.55d + (ring_767 * 0.4d)));
_ = (grow_750 = (J.N(grow_750) * (0.35d * (1d - ring_767))));
}
if (!J.T(J.Get(isl_745, N.grass, ref S[993]))) { _ = J.M(J.M(tmpC_160, N.copy, ref S[994], J.Get(PAL_158, N.rock, ref S[995])), N.lerp, ref S[996], J.Get(PAL_158, N.grassC, ref S[997]), 0.35d);
}
if (J.Eq(J.Get(isl_745, N.pal, ref S[998]), (Val)("cinder"))) { _ = J.M(J.M(J.M(J.M(tmpC_160, N.copy, ref S[999], J.Get(PAL_158, N.basalt, ref S[1000])), N.lerp, ref S[1001], J.Get(PAL_158, N.glass, ref S[1002]), (sstep_27(0.5d, 0.75d, n_748) * 0.8d)), N.lerp, ref S[1003], J.Get(PAL_158, N.basaltDark, ref S[1004]), (rocky_755 * 0.8d)), N.lerp, ref S[1005], J.Get(PAL_158, N.ash, ref S[1006]), (pth_757 * 0.85d));
double rise_768 = (1d - sstep_27(5d, 7.5d, Lib.Hypot(lx_746, lz_747)));
_ = J.M(tmpC_160, N.lerp, ref S[1007], J.Get(PAL_158, N.glass, ref S[1008]), (rise_768 * 0.6d));
_ = (grow_750 = (Val)(0d));
}
if (J.Eq(J.Get(isl_745, N.pal, ref S[1009]), (Val)("clock"))) { _ = J.M(J.M(J.M(J.M(J.M(tmpC_160, N.copy, ref S[1010], J.Get(PAL_158, N.moss, ref S[1011])), N.lerp, ref S[1012], J.Get(PAL_158, N.mossDark, ref S[1013]), (sstep_27(0.4d, 0.75d, n_748) * 0.8d)), N.lerp, ref S[1014], J.Get(PAL_158, N.bark, ref S[1015]), (rocky_755 * 0.9d)), N.lerp, ref S[1016], J.Get(PAL_158, N.bark, ref S[1017]), (pth_757 * 0.6d)), N.lerp, ref S[1018], J.Get(PAL_158, N.brass, ref S[1019]), ((pth_757 * sstep_27(0.6d, 0.8d, n2_749)) * 0.5d));
_ = (grow_750 = (Val)(((J.N(J.Get(isl_745, N.grass, ref S[1020])) * (1d - rocky_755)) * (1d - sstep_27(0.2d, 0.6d, pth_757)))));
}
if (J.Eq(J.Get(isl_745, N.pal, ref S[1021]), (Val)("tide"))) { Val hy_769 = J.M(isl_745, N.h, ref S[1022], lx_746, lz_747);
_ = J.M(J.M(J.M(J.M(J.M(tmpC_160, N.copy, ref S[1023], J.Get(PAL_158, N.sand, ref S[1024])), N.lerp, ref S[1025], J.Get(PAL_158, N.wetSand, ref S[1026]), (1d - sstep_27((J.N(J.Get(TSEA_71, N.high, ref S[1027])) - 0.2d), J.N(J.Add(J.Get(TSEA_71, N.high, ref S[1028]), (Val)(0.6d))), J.N(hy_769)))), N.lerp, ref S[1029], J.Get(PAL_158, N.seabed, ref S[1030]), (1d - sstep_27((J.N(J.Get(TSEA_71, N.low, ref S[1031])) - 0.6d), J.N(J.Add(J.Get(TSEA_71, N.low, ref S[1032]), (Val)(0.4d))), J.N(hy_769)))), N.lerp, ref S[1033], J.Get(PAL_158, N.weed, ref S[1034]), (((1d - sstep_27((J.N(J.Get(TSEA_71, N.low, ref S[1035])) - 0.6d), J.N(J.Get(TSEA_71, N.low, ref S[1036])), J.N(hy_769))) * sstep_27(0.55d, 0.75d, n_748)) * 0.7d)), N.lerp, ref S[1037], J.Get(PAL_158, N.shoreRock, ref S[1038]), Lib.Max(Lib.Max((rocky_755 * 0.9d), (sstep_27(2.6d, 3.4d, J.N(hy_769)) * sstep_27(30d, 33d, Lib.Hypot(lx_746, lz_747)))), sstep_27(3.2d, 4d, J.N(hy_769))));
_ = (grow_750 = (Val)(0d));
}
if (J.Eq(J.Get(isl_745, N.pal, ref S[1039]), (Val)("prism"))) { _ = J.M(J.M(J.M(J.M(tmpC_160, N.copy, ref S[1040], J.Get(PAL_158, N.amethyst, ref S[1041])), N.lerp, ref S[1042], J.Get(PAL_158, N.prismTeal, ref S[1043]), ((1d - sstep_27(0.3d, 0.55d, n_748)) * 0.5d)), N.lerp, ref S[1044], J.Get(PAL_158, N.amethystD, ref S[1045]), (rocky_755 * 0.9d)), N.lerp, ref S[1046], J.Get(PAL_158, N.amethyst, ref S[1047]), (pth_757 * 0.7d));
_ = (grow_750 = (Val)(0d));
}
if (J.Eq(J.Get(isl_745, N.pal, ref S[1048]), (Val)("roll"))) { _ = J.M(J.M(J.M(J.M(tmpC_160, N.copy, ref S[1049], J.Get(PAL_158, N.rollGrass, ref S[1050])), N.lerp, ref S[1051], J.Get(PAL_158, N.rollHeath, ref S[1052]), ((1d - sstep_27(0.3d, 0.55d, n_748)) * 0.5d)), N.lerp, ref S[1053], J.Get(PAL_158, N.rollRock, ref S[1054]), (rocky_755 * 0.9d)), N.lerp, ref S[1055], J.Get(PAL_158, N.rollRock, ref S[1056]), (pth_757 * 0.5d));
} else if (J.Eq(J.Get(isl_745, N.pal, ref S[1057]), (Val)("gliss"))) { _ = J.M(J.M(J.M(J.M(tmpC_160, N.copy, ref S[1058], J.Get(PAL_158, N.glissSnow, ref S[1059])), N.lerp, ref S[1060], J.Get(PAL_158, N.glissShade, ref S[1061]), (sstep_27(0.45d, 0.75d, n_748) * 0.6d)), N.lerp, ref S[1062], J.Get(PAL_158, N.glissRock, ref S[1063]), (rocky_755 * 0.9d)), N.lerp, ref S[1064], J.Get(PAL_158, N.glissShade, ref S[1065]), (pth_757 * 0.6d));
if (J.Eq(J.Get(isl_745, N.h, ref S[1066]), glissH_109_v)) { _ = J.M(tmpC_160, N.lerp, ref S[1067], J.Get(PAL_158, N.glissIce, ref S[1068]), (1d - sstep_27((-0.5d), 1.2d, glissMere_107((lx_746 * SC_28), (lz_747 * SC_28)))));
}
_ = (grow_750 = (Val)(0d));
} else if (J.Eq(J.Get(isl_745, N.pal, ref S[1069]), (Val)("mum"))) { _ = J.M(J.M(J.M(J.M(J.M(tmpC_160, N.copy, ref S[1070], J.Get(PAL_158, N.mumGrass, ref S[1071])), N.lerp, ref S[1072], J.Get(PAL_158, N.mumClover, ref S[1073]), ((1d - sstep_27(0.3d, 0.55d, n_748)) * 0.4d)), N.lerp, ref S[1074], J.Get(PAL_158, N.mumFlag, ref S[1075]), (rocky_755 * 0.95d)), N.lerp, ref S[1076], J.Get(PAL_158, N.mumFlag, ref S[1077]), (pth_757 * 0.6d)), N.lerp, ref S[1078], J.Get(PAL_158, N.mumClover, ref S[1079]), (J.T((J.NN(out Val t54, J.Get(isl_745, N.wet, ref S[1080])) ? J.CS(t54, isl_745, lx_746, lz_747) : default(Val))) ? 0.55d : 0d));
} else if (J.Eq(J.Get(isl_745, N.pal, ref S[1081]), (Val)("span"))) { _ = J.M(J.M(J.M(J.M(tmpC_160, N.copy, ref S[1082], J.Get(PAL_158, N.spanTurf, ref S[1083])), N.lerp, ref S[1084], J.Get(PAL_158, N.spanHeather, ref S[1085]), ((1d - sstep_27(0.3d, 0.55d, n_748)) * 0.45d)), N.lerp, ref S[1086], J.Get(PAL_158, N.spanStone, ref S[1087]), (rocky_755 * 0.95d)), N.lerp, ref S[1088], J.Get(PAL_158, N.spanStone, ref S[1089]), (pth_757 * 0.6d));
} else if (J.Eq(J.Get(isl_745, N.pal, ref S[1090]), (Val)("sway"))) { _ = J.M(J.M(J.M(J.M(tmpC_160, N.copy, ref S[1091], J.Get(PAL_158, N.swayMoss, ref S[1092])), N.lerp, ref S[1093], J.Get(PAL_158, N.swayLeaf, ref S[1094]), ((1d - sstep_27(0.3d, 0.55d, n_748)) * 0.4d)), N.lerp, ref S[1095], J.Get(PAL_158, N.swayLoam, ref S[1096]), (rocky_755 * 0.9d)), N.lerp, ref S[1097], J.Get(PAL_158, N.swayLoam, ref S[1098]), (pth_757 * 0.6d));
} else if (J.Eq(J.Get(isl_745, N.pal, ref S[1099]), (Val)("slip"))) { _ = J.M(J.M(J.M(J.M(tmpC_160, N.copy, ref S[1100], J.Get(PAL_158, N.slipGrass, ref S[1101])), N.lerp, ref S[1102], J.Get(PAL_158, N.slipOchre, ref S[1103]), ((1d - sstep_27(0.3d, 0.55d, n_748)) * 0.45d)), N.lerp, ref S[1104], J.Get(PAL_158, N.slipClay, ref S[1105]), (rocky_755 * 0.9d)), N.lerp, ref S[1106], J.Get(PAL_158, N.slipClay, ref S[1107]), (pth_757 * 0.6d));
} else if (J.Eq(J.Get(isl_745, N.pal, ref S[1108]), (Val)("lode"))) { _ = J.M(J.M(J.M(J.M(tmpC_160, N.copy, ref S[1109], J.Get(PAL_158, N.lodeHeath, ref S[1110])), N.lerp, ref S[1111], J.Get(PAL_158, N.lodeRust, ref S[1112]), ((1d - sstep_27(0.3d, 0.5d, n_748)) * 0.3d)), N.lerp, ref S[1113], J.Get(PAL_158, N.lodeSlate, ref S[1114]), (rocky_755 * 0.9d)), N.lerp, ref S[1115], J.Get(PAL_158, N.lodeSlate, ref S[1116]), (pth_757 * 0.5d));
} else if (J.Eq(J.Get(isl_745, N.pal, ref S[1117]), (Val)("trun"))) { _ = J.M(J.M(J.M(J.M(tmpC_160, N.copy, ref S[1118], J.Get(PAL_158, N.trunGrass, ref S[1119])), N.lerp, ref S[1120], J.Get(PAL_158, N.trunGravel, ref S[1121]), ((1d - sstep_27(0.3d, 0.55d, n_748)) * 0.5d)), N.lerp, ref S[1122], J.Get(PAL_158, N.trunRust, ref S[1123]), (rocky_755 * 0.85d)), N.lerp, ref S[1124], J.Get(PAL_158, N.trunGravel, ref S[1125]), (pth_757 * 0.6d));
} else if (J.Eq(J.Get(isl_745, N.pal, ref S[1126]), (Val)("wool"))) { _ = J.M(J.M(J.M(J.M(tmpC_160, N.copy, ref S[1127], J.Get(PAL_158, N.woolGrass, ref S[1128])), N.lerp, ref S[1129], J.Get(PAL_158, N.woolHeath, ref S[1130]), ((1d - sstep_27(0.28d, 0.5d, n_748)) * 0.55d)), N.lerp, ref S[1131], J.Get(PAL_158, N.woolStone, ref S[1132]), (rocky_755 * 0.9d)), N.lerp, ref S[1133], J.Get(PAL_158, N.woolStone, ref S[1134]), (pth_757 * 0.5d));
} else if (J.Eq(J.Get(isl_745, N.pal, ref S[1135]), (Val)("weir"))) { _ = J.M(J.M(J.M(J.M(tmpC_160, N.copy, ref S[1136], J.Get(PAL_158, N.weirGrass, ref S[1137])), N.lerp, ref S[1138], J.Get(PAL_158, N.weirMoss, ref S[1139]), ((1d - sstep_27(0.3d, 0.55d, n_748)) * 0.5d)), N.lerp, ref S[1140], J.Get(PAL_158, N.weirStone, ref S[1141]), (rocky_755 * 0.9d)), N.lerp, ref S[1142], J.Get(PAL_158, N.weirStone, ref S[1143]), (pth_757 * 0.5d));
} else if (J.Eq(J.Get(isl_745, N.pal, ref S[1144]), (Val)("tind"))) { _ = J.M(J.M(J.M(J.M(tmpC_160, N.copy, ref S[1145], J.Get(PAL_158, N.tindGrass, ref S[1146])), N.lerp, ref S[1147], J.Get(PAL_158, N.tindRust, ref S[1148]), ((1d - sstep_27(0.3d, 0.55d, n_748)) * 0.5d)), N.lerp, ref S[1149], J.Get(PAL_158, N.tindRock, ref S[1150]), (rocky_755 * 0.85d)), N.lerp, ref S[1151], J.Get(PAL_158, N.tindRock, ref S[1152]), (pth_757 * 0.5d));
} else if (J.Eq(J.Get(isl_745, N.pal, ref S[1153]), (Val)("year"))) { _ = J.M(J.M(J.M(J.M(tmpC_160, N.copy, ref S[1154], J.Get(PAL_158, N.yearGrass, ref S[1155])), N.lerp, ref S[1156], J.Get(PAL_158, N.yearMoss, ref S[1157]), ((1d - sstep_27(0.3d, 0.55d, n_748)) * 0.4d)), N.lerp, ref S[1158], J.Get(PAL_158, N.yearStone, ref S[1159]), (rocky_755 * 0.85d)), N.lerp, ref S[1160], J.Get(PAL_158, N.yearStone, ref S[1161]), (pth_757 * 0.5d));
} else if (J.Eq(J.Get(isl_745, N.pal, ref S[1162]), (Val)("ring"))) { _ = J.M(J.M(J.M(J.M(tmpC_160, N.copy, ref S[1163], J.Get(PAL_158, N.ringGrass, ref S[1164])), N.lerp, ref S[1165], J.Get(PAL_158, N.ringMoss, ref S[1166]), ((1d - sstep_27(0.3d, 0.55d, n_748)) * 0.45d)), N.lerp, ref S[1167], J.Get(PAL_158, N.ringStone, ref S[1168]), (rocky_755 * 0.85d)), N.lerp, ref S[1169], J.Get(PAL_158, N.ringStone, ref S[1170]), (pth_757 * 0.5d));
} else if (J.Eq(J.Get(isl_745, N.pal, ref S[1171]), (Val)("tee"))) { _ = J.M(J.M(J.M(J.M(tmpC_160, N.copy, ref S[1172], J.Get(PAL_158, N.teeGrass, ref S[1173])), N.lerp, ref S[1174], J.Get(PAL_158, N.teeGold, ref S[1175]), ((1d - sstep_27(0.3d, 0.55d, n_748)) * 0.55d)), N.lerp, ref S[1176], J.Get(PAL_158, N.teeClay, ref S[1177]), (rocky_755 * 0.85d)), N.lerp, ref S[1178], J.Get(PAL_158, N.teeClay, ref S[1179]), (pth_757 * 0.5d));
} else if (J.Eq(J.Get(isl_745, N.pal, ref S[1180]), (Val)("bub"))) { _ = J.M(J.M(J.M(J.M(tmpC_160, N.copy, ref S[1181], J.Get(PAL_158, N.bubSand, ref S[1182])), N.lerp, ref S[1183], J.Get(PAL_158, N.bubCoral, ref S[1184]), ((1d - sstep_27(0.3d, 0.5d, n_748)) * 0.35d)), N.lerp, ref S[1185], J.Get(PAL_158, N.bubTeal, ref S[1186]), (rocky_755 * 0.8d)), N.lerp, ref S[1187], J.Get(PAL_158, N.bubTeal, ref S[1188]), (pth_757 * 0.3d));
_ = (grow_750 = (Val)(0d));
} else if (J.Eq(J.Get(isl_745, N.pal, ref S[1189]), (Val)("cap"))) { _ = J.M(J.M(J.M(J.M(tmpC_160, N.copy, ref S[1190], J.Get(PAL_158, N.capMoss, ref S[1191])), N.lerp, ref S[1192], J.Get(PAL_158, N.capLilac, ref S[1193]), ((1d - sstep_27(0.3d, 0.5d, n_748)) * 0.45d)), N.lerp, ref S[1194], J.Get(PAL_158, N.capDark, ref S[1195]), (rocky_755 * 0.9d)), N.lerp, ref S[1196], J.Get(PAL_158, N.capDark, ref S[1197]), (pth_757 * 0.4d));
_ = (grow_750 = (Val)(((J.N(J.Get(isl_745, N.grass, ref S[1198])) * (1d - rocky_755)) * (1d - sstep_27(0.2d, 0.6d, pth_757)))));
}















if (J.Eq(J.Get(isl_745, N.pal, ref S[1199]), (Val)("echo"))) { _ = J.M(J.M(J.M(J.M(tmpC_160, N.copy, ref S[1200], J.Get(PAL_158, N.sage, ref S[1201])), N.lerp, ref S[1202], J.Get(PAL_158, N.mistStone, ref S[1203]), (sstep_27(0.5d, 0.8d, n_748) * 0.5d)), N.lerp, ref S[1204], J.Get(PAL_158, N.sageD, ref S[1205]), (rocky_755 * 0.9d)), N.lerp, ref S[1206], J.Get(PAL_158, N.mistStone, ref S[1207]), (pth_757 * 0.7d));
_ = (grow_750 = (Val)(((J.N(J.Get(isl_745, N.grass, ref S[1208])) * (1d - rocky_755)) * (1d - sstep_27(0.2d, 0.6d, pth_757)))));
}
if (J.Eq(J.Get(isl_745, N.pal, ref S[1209]), (Val)("storm"))) { _ = J.M(J.M(J.M(J.M(tmpC_160, N.copy, ref S[1210], J.Get(PAL_158, N.stormMoss, ref S[1211])), N.lerp, ref S[1212], J.Get(PAL_158, N.slate, ref S[1213]), (sstep_27(0.45d, 0.75d, n_748) * 0.6d)), N.lerp, ref S[1214], J.Get(PAL_158, N.slateDark, ref S[1215]), (rocky_755 * 0.9d)), N.lerp, ref S[1216], J.Get(PAL_158, N.slate, ref S[1217]), (pth_757 * 0.7d));
_ = (grow_750 = (Val)(((J.N(J.Get(isl_745, N.grass, ref S[1218])) * (1d - rocky_755)) * (1d - sstep_27(0.2d, 0.6d, pth_757)))));
}
if (J.Eq(J.Get(isl_745, N.pal, ref S[1219]), (Val)("dune"))) { _ = J.M(J.M(J.M(tmpC_160, N.copy, ref S[1220], J.Get(PAL_158, N.sand, ref S[1221])), N.lerp, ref S[1222], J.Get(PAL_158, N.sandDark, ref S[1223]), (sstep_27(0.4d, 0.75d, n_748) * 0.5d)), N.lerp, ref S[1224], J.Get(PAL_158, N.sandDark, ref S[1225]), (rocky_755 * 0.6d));
_ = (grow_750 = (Val)(0d));
}
if (J.Eq(J.Get(isl_745, N.pal, ref S[1226]), (Val)("moon"))) { _ = J.M(J.M(J.M(J.M(tmpC_160, N.copy, ref S[1227], J.Get(PAL_158, N.moonDust, ref S[1228])), N.lerp, ref S[1229], J.Get(PAL_158, N.moonDark, ref S[1230]), (sstep_27(0.45d, 0.7d, n_748) * 0.6d)), N.lerp, ref S[1231], J.Get(PAL_158, N.moonDark, ref S[1232]), (rocky_755 * 0.5d)), N.lerp, ref S[1233], J.Get(PAL_158, N.moonPale, ref S[1234]), (pth_757 * 0.6d));
_ = (grow_750 = (Val)(0d));
}
if (J.Eq(J.Get(isl_745, N.pal, ref S[1235]), (Val)("bloom"))) { _ = J.M(J.M(J.M(J.M(tmpC_160, N.copy, ref S[1236], J.Get(PAL_158, N.jungle, ref S[1237])), N.lerp, ref S[1238], J.Get(PAL_158, N.jungleB, ref S[1239]), (sstep_27(0.4d, 0.75d, n_748) * 0.8d)), N.lerp, ref S[1240], J.Get(PAL_158, N.rockWarm, ref S[1241]), (rocky_755 * 0.8d)), N.lerp, ref S[1242], J.Get(PAL_158, N.earth, ref S[1243]), (pth_757 * 0.85d));
}
if (J.Eq(J.Get(isl_745, N.pal, ref S[1244]), (Val)("shell"))) { _ = J.M(J.M(J.M(tmpC_160, N.copy, ref S[1245], J.Get(PAL_158, N.shellDark, ref S[1246])), N.lerp, ref S[1247], J.Get(PAL_158, N.shellBrown, ref S[1248]), (sstep_27(0.4d, 0.75d, n_748) * 0.8d)), N.lerp, ref S[1249], J.Get(PAL_158, N.shellEdge, ref S[1250]), (rocky_755 * 0.6d));
_ = (grow_750 = (Val)(0d));
}
if (J.Eq(J.Get(isl_745, N.pal, ref S[1251]), (Val)("sun"))) { _ = J.M(J.M(J.M(J.M(tmpC_160, N.copy, ref S[1252], J.Get(PAL_158, N.sunStone, ref S[1253])), N.lerp, ref S[1254], J.Get(PAL_158, N.sunVein, ref S[1255]), (sstep_27(0.55d, 0.8d, n_748) * 0.7d)), N.lerp, ref S[1256], J.Get(PAL_158, N.rockWarm, ref S[1257]), (rocky_755 * 0.7d)), N.lerp, ref S[1258], J.Get(PAL_158, N.sunPath, ref S[1259]), (pth_757 * 0.8d));
_ = J.M(tmpC_160, N.lerp, ref S[1260], J.Get(PAL_158, N.sunPath, ref S[1261]), ((1d - sstep_27(10d, 13d, Lib.Hypot(lx_746, lz_747))) * 0.5d));
{ Arr t55 = J.It(SCOURTS_67); for (int it55 = 0; it55 < t55.n; it55++) { Val c_770 = t55.a[it55];
{ _ = J.M(tmpC_160, N.lerp, ref S[1262], J.Get(PAL_158, N.sunPath, ref S[1263]), ((1d - sstep_27(9.5d, 10.5d, Lib.Hypot((lx_746 - J.Xn(c_770, ref S[1264])), (lz_747 - J.Zn(c_770, ref S[1265]))))) * 0.35d));
} } }
_ = (grow_750 = (Val)(0d));
}
if (J.Eq(J.Get(isl_745, N.pal, ref S[1266]), (Val)("rime"))) { _ = J.M(J.M(J.M(J.M(tmpC_160, N.copy, ref S[1267], J.Get(PAL_158, N.snow, ref S[1268])), N.lerp, ref S[1269], J.Get(PAL_158, N.snowShade, ref S[1270]), (sstep_27(0.45d, 0.75d, n_748) * 0.7d)), N.lerp, ref S[1271], J.Get(PAL_158, N.iceRock, ref S[1272]), (rocky_755 * 0.9d)), N.lerp, ref S[1273], J.Get(PAL_158, N.frostPath, ref S[1274]), (pth_757 * 0.7d));
double dl_771 = Lib.Hypot((lx_746 - J.Xn(RLAKE_74, ref S[1275])), (lz_747 - J.Zn(RLAKE_74, ref S[1276])));
_ = J.M(tmpC_160, N.lerp, ref S[1277], J.Get(PAL_158, N.lakeIce, ref S[1278]), ((1d - sstep_27((J.Gn(RLAKE_74, N.r, ref S[1279]) - 1d), (J.Gn(RLAKE_74, N.r, ref S[1280]) + 1.5d), dl_771)) * (1d - ((1d - sstep_27((J.N(J.Get(RLAKE_74, N.isle, ref S[1281])) - 0.5d), J.N(J.Add(J.Get(RLAKE_74, N.isle, ref S[1282]), (Val)(1d))), dl_771)) * 0.8d))));
_ = (grow_750 = (Val)(0d));
}
return J.O(L66, tmpC_160, grow_750);
}
public static Val buildIsland_165(Val isl_772, Val p157_1) { Val grp_773 = J.Def(p157_1) ? p157_1 : (Val)new Three.Group();
Val S_774 = (J.T(out Val t56, J.Get(isl_772, N.S, ref S[1283])) ? t56 : (Val)(1d));
double fine_775 = (J.T(J.Get(isl_772, N.far, ref S[1284])) ? 0.45d : (J.T(out double t57, J.Gn(isl_772, N.fine, ref S[1285])) ? t57 : 1d));
double NR_776 = Lib.Max(6d, Lib.Round((((J.N(J.Get(isl_772, N.R, ref S[1286])) * J.N(S_774)) * 0.95d) * fine_775)));
double NS_777 = Lib.Max(20d, Lib.Round((((J.N(J.Get(isl_772, N.R, ref S[1287])) * J.N(S_774)) * 2.6d) * fine_775)));
Val grow_778 = J.A();
Val had_779 = Lib.Quick_ground(J.Get(isl_772, N.id, ref S[1288]), NR_776, NS_777);
Val pos_780 = (J.T(had_779) ? J.Get(had_779, N.pos, ref S[1289]) : J.A());
Val col_781 = (J.T(had_779) ? J.Get(had_779, N.col, ref S[1290]) : J.A());
if (!J.T(had_779)) { _ = J.M(pos_780, N.push, ref S[1291], 0d, localH_139(isl_772, 0d, 0d), 0d);
Val s0_792 = surface_161(isl_772, 0d, 0d);
_ = J.M(grow_778, N.push, ref S[1292], J.Get(s0_792, N.grow, ref S[1293]));
_ = J.M(col_781, N.push, ref S[1294], J.Get(J.Get(s0_792, N.color, ref S[1295]), N.r, ref S[1296]), J.Get(J.Get(s0_792, N.color, ref S[1297]), N.g, ref S[1298]), J.Get(J.Get(s0_792, N.color, ref S[1299]), N.b, ref S[1300]));
}
if (!J.T(had_779)) { { double i_793 = 1d;
for (; (i_793 <= NR_776); i_793++) { { { double j_794 = 0d;
for (; (j_794 < NS_777); j_794++) { { double a_795 = (((j_794 / NS_777) * Math.PI) * 2d);
double r_796 = ((i_793 / NR_776) * edgeR_138(isl_772, a_795));
double lx_797 = (Lib.Cos(a_795) * r_796);
double lz_798 = (Lib.Sin(a_795) * r_796);
_ = J.M(pos_780, N.push, ref S[1301], (lx_797 * J.N(S_774)), localH_139(isl_772, lx_797, lz_798), (lz_798 * J.N(S_774)));
Val s_799 = surface_161(isl_772, lx_797, lz_798);
_ = J.M(grow_778, N.push, ref S[1302], J.Get(s_799, N.grow, ref S[1303]));
_ = J.M(col_781, N.push, ref S[1304], J.Get(J.Get(s_799, N.color, ref S[1305]), N.r, ref S[1306]), J.Get(J.Get(s_799, N.color, ref S[1307]), N.g, ref S[1308]), J.Get(J.Get(s_799, N.color, ref S[1309]), N.b, ref S[1310]));
} } }
} } }
}
_ = J.Set(isl_772, N.field, ref S[1313], (J.T(had_779) ? J.O(L67, NR_776, NS_777, Lib.Quick_heights(pos_780), J.Get(had_779, N.col, ref S[1311]), J.Get(had_779, N.grow, ref S[1312])) : J.O(L67, NR_776, NS_777, Lib.Quick_heights(pos_780), Lib.Float32Array_from(col_781), Lib.Float32Array_from(grow_778))));
Val idx_782 = Lib.Quick_rings(NR_776, NS_777);
Val top_783 = (Val)new Three.BufferGeometry();
_ = J.M(top_783, N.setAttribute, ref S[1314], "position", (Val)new Three.Float32BufferAttribute(pos_780, 3d));
_ = J.M(top_783, N.setAttribute, ref S[1315], "color", (Val)new Three.Float32BufferAttribute(col_781, 3d));
_ = J.M(top_783, N.setIndex, ref S[1316], idx_782);
_ = J.M(top_783, N.computeVertexNormals, ref S[1317]);
Val topMesh_784 = (Val)new Three.Mesh(top_783, M_shaders.patchGround_22((J.Eq(J.Get(isl_772, N.pal, ref S[1318]), (Val)("year")) ? M_shaders.patchSeason_7((Val)new Three.MeshLambertMaterial(J.O(L68, true))) : (Val)new Three.MeshLambertMaterial(J.O(L68, true))), J.GetK(GROUND_OF_163, J.Get(isl_772, N.pal, ref S[1319]))));
_ = J.Set(topMesh_784, N.receiveShadow, ref S[1320], true);
double NU_785 = Lib.Max(5d, Lib.Round((J.N(J.Get(isl_772, N.depth, ref S[1321])) / 3d)));
Val up_786 = (J.T(had_779) ? J.Get(had_779, N.up, ref S[1322]) : J.A());
Val uc_787 = (J.T(had_779) ? J.Get(had_779, N.uc, ref S[1323]) : J.A());
Val rnd_788 = rng_19((J.N(J.Get(isl_772, N.seed, ref S[1324])) * 77d));
if (!J.T(had_779)) { { double k_800 = 0d;
for (; (k_800 <= NU_785); k_800++) { { { double j_801 = 0d;
for (; (j_801 < NS_777); j_801++) { { double a_802 = (((j_801 / NS_777) * Math.PI) * 2d);
double t_803 = (k_800 / NU_785);
double R_804 = edgeR_138(isl_772, a_802);
double jit_805 = ((k_800 == 0d) ? 0d : ((fbm_25(J.N(J.Add((Val)(((Lib.Cos(a_802) * 3d) + (k_800 * 1.7d))), J.Get(isl_772, N.seed, ref S[1325]))), ((Lib.Sin(a_802) * 3d) + (k_800 * 0.9d))) - 0.5d) * 0.5d));
double rr_806 = ((R_804 * (1d - (Lib.Pow(t_803, 1.35d) * 0.97d))) * (1d + (jit_805 * (0.4d + t_803))));
double lx_807 = (Lib.Cos(a_802) * rr_806);
double lz_808 = (Lib.Sin(a_802) * rr_806);
double ex_809 = (Lib.Cos(a_802) * R_804);
double ez_810 = (Lib.Sin(a_802) * R_804);
double y_811 = ((localH_139(isl_772, ex_809, ez_810) - (((J.N(J.Get(isl_772, N.depth, ref S[1326])) * ((J.N(S_774) > 1d) ? 1.3d : 1d)) * Lib.Pow(t_803, 0.8d)) * (1d + (jit_805 * 0.5d)))) - ((k_800 == 0d) ? 0d : 0.2d));
_ = J.M(up_786, N.push, ref S[1327], (lx_807 * J.N(S_774)), y_811, (lz_808 * J.N(S_774)));
double band_812 = ((Lib.Sin(((y_811 * 0.9d) + (jit_805 * 4d))) * 0.5d) + 0.5d);
Val c_813 = ((k_800 == 0d) ? J.M(J.Get(surface_161(isl_772, (ex_809 * 0.99d), (ez_810 * 0.99d)), N.color, ref S[1328]), N.clone, ref S[1329]) : J.M(J.M(J.M(J.Get(PAL_158, N.rockWarm, ref S[1330]), N.clone, ref S[1331]), N.lerp, ref S[1332], J.Get(PAL_158, N.rock, ref S[1333]), band_812), N.lerp, ref S[1334], J.Get(PAL_158, N.rockDark, ref S[1335]), (sstep_27(0.15d, 1d, t_803) * 0.85d)));
if ((k_800 == 1d)) { _ = J.M(c_813, N.lerp, ref S[1336], J.Get(PAL_158, N.rockWarm, ref S[1337]), 0.5d);
}
if (J.Eq(J.Get(isl_772, N.pal, ref S[1338]), (Val)("cinder"))) { _ = J.M(J.M(c_813, N.lerp, ref S[1339], J.Get(PAL_158, N.basaltDark, ref S[1340]), 0.7d), N.lerp, ref S[1341], J.Get(PAL_158, N.glass, ref S[1342]), (band_812 * 0.25d));
}
if (J.Eq(J.Get(isl_772, N.pal, ref S[1343]), (Val)("clock"))) { _ = J.M(J.M(c_813, N.lerp, ref S[1344], J.Get(PAL_158, N.bark, ref S[1345]), 0.6d), N.lerp, ref S[1346], J.Get(PAL_158, N.mossDark, ref S[1347]), ((k_800 <= 1d) ? 0.5d : 0d));
}
if (J.Eq(J.Get(isl_772, N.pal, ref S[1348]), (Val)("rime"))) { _ = J.M(J.M(c_813, N.lerp, ref S[1349], J.Get(PAL_158, N.iceRock, ref S[1350]), 0.65d), N.lerp, ref S[1351], J.Get(PAL_158, N.snowShade, ref S[1352]), (band_812 * 0.2d));
if ((k_800 <= 1d)) { _ = J.M(c_813, N.lerp, ref S[1353], J.Get(PAL_158, N.snow, ref S[1354]), 0.6d);
}
}
if (J.Eq(J.Get(isl_772, N.pal, ref S[1355]), (Val)("dune"))) { _ = J.M(c_813, N.lerp, ref S[1356], J.Get(PAL_158, N.sandDark, ref S[1357]), 0.5d);
}
if (J.Eq(J.Get(isl_772, N.pal, ref S[1358]), (Val)("moon"))) { _ = J.M(c_813, N.lerp, ref S[1359], J.Get(PAL_158, N.moonDark, ref S[1360]), 0.6d);
}
if (J.Eq(J.Get(isl_772, N.pal, ref S[1361]), (Val)("storm"))) { _ = J.M(c_813, N.lerp, ref S[1362], J.Get(PAL_158, N.slateDark, ref S[1363]), 0.6d);
}
if (J.Eq(J.Get(isl_772, N.pal, ref S[1364]), (Val)("prism"))) { _ = J.M(c_813, N.lerp, ref S[1365], J.Get(PAL_158, N.amethystD, ref S[1366]), 0.6d);
}
if (J.Eq(J.Get(isl_772, N.pal, ref S[1367]), (Val)("cap"))) { _ = J.M(c_813, N.lerp, ref S[1368], J.Get(PAL_158, N.capDark, ref S[1369]), 0.6d);
}
if (J.Eq(J.Get(isl_772, N.pal, ref S[1370]), (Val)("bub"))) { _ = J.M(c_813, N.lerp, ref S[1371], J.Get(PAL_158, N.bubTeal, ref S[1372]), 0.6d);
}
if (J.Eq(J.Get(isl_772, N.pal, ref S[1373]), (Val)("roll"))) { _ = J.M(J.M(c_813, N.lerp, ref S[1374], J.Get(PAL_158, N.rollRock, ref S[1375]), 0.6d), N.lerp, ref S[1376], J.Get(PAL_158, N.rollDark, ref S[1377]), ((k_800 <= 1d) ? 0.3d : 0d));
}
if (J.Eq(J.Get(isl_772, N.pal, ref S[1378]), (Val)("gliss"))) { _ = J.M(J.M(c_813, N.lerp, ref S[1379], J.Get(PAL_158, N.glissRock, ref S[1380]), 0.6d), N.lerp, ref S[1381], J.Get(PAL_158, N.glissShade, ref S[1382]), ((k_800 <= 1d) ? 0.4d : 0d));
}
if (J.Eq(J.Get(isl_772, N.pal, ref S[1383]), (Val)("mum"))) { _ = J.M(J.M(c_813, N.lerp, ref S[1384], J.Get(PAL_158, N.mumFlag, ref S[1385]), 0.6d), N.lerp, ref S[1386], J.Get(PAL_158, N.mumDark, ref S[1387]), ((k_800 <= 1d) ? 0.3d : 0d));
}
if (J.Eq(J.Get(isl_772, N.pal, ref S[1388]), (Val)("span"))) { _ = J.M(J.M(c_813, N.lerp, ref S[1389], J.Get(PAL_158, N.spanStone, ref S[1390]), 0.6d), N.lerp, ref S[1391], J.Get(PAL_158, N.spanDark, ref S[1392]), ((k_800 <= 1d) ? 0.3d : 0d));
}
if (J.Eq(J.Get(isl_772, N.pal, ref S[1393]), (Val)("sway"))) { _ = J.M(J.M(c_813, N.lerp, ref S[1394], J.Get(PAL_158, N.swayLoam, ref S[1395]), 0.6d), N.lerp, ref S[1396], J.Get(PAL_158, N.swayDark, ref S[1397]), ((k_800 <= 1d) ? 0.3d : 0d));
}
if (J.Eq(J.Get(isl_772, N.pal, ref S[1398]), (Val)("slip"))) { _ = J.M(J.M(c_813, N.lerp, ref S[1399], J.Get(PAL_158, N.slipClay, ref S[1400]), 0.6d), N.lerp, ref S[1401], J.Get(PAL_158, N.slipDark, ref S[1402]), ((k_800 <= 1d) ? 0.3d : 0d));
}
if (J.Eq(J.Get(isl_772, N.pal, ref S[1403]), (Val)("lode"))) { _ = J.M(J.M(c_813, N.lerp, ref S[1404], J.Get(PAL_158, N.lodeSlate, ref S[1405]), 0.6d), N.lerp, ref S[1406], J.Get(PAL_158, N.lodeDark, ref S[1407]), ((k_800 <= 1d) ? 0.3d : 0d));
}
if (J.Eq(J.Get(isl_772, N.pal, ref S[1408]), (Val)("trun"))) { _ = J.M(J.M(c_813, N.lerp, ref S[1409], J.Get(PAL_158, N.trunRust, ref S[1410]), 0.55d), N.lerp, ref S[1411], J.Get(PAL_158, N.trunDark, ref S[1412]), ((k_800 <= 1d) ? 0.3d : 0d));
}
if (J.Eq(J.Get(isl_772, N.pal, ref S[1413]), (Val)("wool"))) { _ = J.M(J.M(c_813, N.lerp, ref S[1414], J.Get(PAL_158, N.woolStone, ref S[1415]), 0.6d), N.lerp, ref S[1416], J.Get(PAL_158, N.woolDark, ref S[1417]), ((k_800 <= 1d) ? 0.3d : 0d));
}
if (J.Eq(J.Get(isl_772, N.pal, ref S[1418]), (Val)("weir"))) { _ = J.M(J.M(c_813, N.lerp, ref S[1419], J.Get(PAL_158, N.weirStone, ref S[1420]), 0.6d), N.lerp, ref S[1421], J.Get(PAL_158, N.weirDark, ref S[1422]), ((k_800 <= 1d) ? 0.3d : 0d));
}
if (J.Eq(J.Get(isl_772, N.pal, ref S[1423]), (Val)("tind"))) { _ = J.M(J.M(c_813, N.lerp, ref S[1424], J.Get(PAL_158, N.tindRock, ref S[1425]), 0.55d), N.lerp, ref S[1426], J.Get(PAL_158, N.tindDark, ref S[1427]), ((k_800 <= 1d) ? 0.35d : 0d));
}
if (J.Eq(J.Get(isl_772, N.pal, ref S[1428]), (Val)("year"))) { _ = J.M(J.M(c_813, N.lerp, ref S[1429], J.Get(PAL_158, N.yearStone, ref S[1430]), 0.55d), N.lerp, ref S[1431], J.Get(PAL_158, N.yearDark, ref S[1432]), ((k_800 <= 1d) ? 0.35d : 0d));
}
if (J.Eq(J.Get(isl_772, N.pal, ref S[1433]), (Val)("ring"))) { _ = J.M(J.M(c_813, N.lerp, ref S[1434], J.Get(PAL_158, N.ringStone, ref S[1435]), 0.55d), N.lerp, ref S[1436], J.Get(PAL_158, N.ringDark, ref S[1437]), ((k_800 <= 1d) ? 0.35d : 0d));
}
if (J.Eq(J.Get(isl_772, N.pal, ref S[1438]), (Val)("tee"))) { _ = J.M(J.M(c_813, N.lerp, ref S[1439], J.Get(PAL_158, N.teeClay, ref S[1440]), 0.5d), N.lerp, ref S[1441], J.Get(PAL_158, N.teeDark, ref S[1442]), ((k_800 <= 1d) ? 0.3d : 0d));
}
if (J.Eq(J.Get(isl_772, N.pal, ref S[1443]), (Val)("echo"))) { _ = J.M(J.M(c_813, N.lerp, ref S[1444], J.Get(PAL_158, N.sageD, ref S[1445]), 0.5d), N.lerp, ref S[1446], J.Get(PAL_158, N.mistStone, ref S[1447]), ((k_800 <= 1d) ? 0.3d : 0d));
}
if (J.Eq(J.Get(isl_772, N.pal, ref S[1448]), (Val)("bloom"))) { _ = J.M(J.M(c_813, N.lerp, ref S[1449], J.Get(PAL_158, N.earth, ref S[1450]), 0.4d), N.lerp, ref S[1451], J.Get(PAL_158, N.jungle, ref S[1452]), ((k_800 <= 1d) ? 0.5d : 0d));
}
if (J.Eq(J.Get(isl_772, N.pal, ref S[1453]), (Val)("sun"))) { _ = J.M(J.M(c_813, N.lerp, ref S[1454], J.Get(PAL_158, N.sunVein, ref S[1455]), 0.45d), N.lerp, ref S[1456], J.Get(PAL_158, N.sunStone, ref S[1457]), ((k_800 <= 1d) ? 0.6d : 0d));
}
if (J.Eq(J.Get(isl_772, N.pal, ref S[1458]), (Val)("tide"))) { _ = J.M(J.M(c_813, N.lerp, ref S[1459], J.Get(PAL_158, N.shoreRock, ref S[1460]), 0.6d), N.lerp, ref S[1461], J.Get(PAL_158, N.sand, ref S[1462]), ((k_800 <= 1d) ? 0.4d : 0d));
}
_ = J.M(uc_787, N.push, ref S[1463], J.Get(c_813, N.r, ref S[1464]), J.Get(c_813, N.g, ref S[1465]), J.Get(c_813, N.b, ref S[1466]));
_ = J.C(rnd_788);
} } }
} } }
}
Val ui_789 = Lib.Quick_skirt(NU_785, NS_777);
if (!J.T(had_779)) { _ = Lib.Quick_keep(J.Get(isl_772, N.id, ref S[1467]), NR_776, NS_777, pos_780, col_781, grow_778, up_786, uc_787);
}
Val under_790 = (Val)new Three.BufferGeometry();
_ = J.M(under_790, N.setAttribute, ref S[1468], "position", (Val)new Three.Float32BufferAttribute(up_786, 3d));
_ = J.M(under_790, N.setAttribute, ref S[1469], "color", (Val)new Three.Float32BufferAttribute(uc_787, 3d));
_ = J.M(under_790, N.setIndex, ref S[1470], ui_789);
if (!J.T(J.Get(isl_772, N.pal, ref S[1471]))) { _ = (under_790 = J.M(under_790, N.toNonIndexed, ref S[1472]));
}
_ = J.M(under_790, N.computeVertexNormals, ref S[1473]);
Val underMesh_791 = (Val)new Three.Mesh(under_790, M_shaders.patchRock_23((Val)new Three.MeshLambertMaterial(J.O(L69, true, !J.T(J.Get(isl_772, N.pal, ref S[1474])))), !!J.T(J.Get(isl_772, N.pal, ref S[1475])), false));
_ = J.Set(underMesh_791, N.castShadow, ref S[1476], false);
_ = J.Set(underMesh_791, N.receiveShadow, ref S[1477], true);
_ = J.M(grp_773, N.add, ref S[1478], topMesh_784, underMesh_791);
_ = J.M(J.Get(grp_773, N.position, ref S[1479]), N.set, ref S[1480], J.Get(isl_772, N.cx, ref S[1481]), J.Get(isl_772, N.cy, ref S[1482]), J.Get(isl_772, N.cz, ref S[1483]));
_ = J.Set(J.Get(grp_773, N.userData, ref S[1486]), N.isle, ref S[1487], J.Get(isl_772, N.id, ref S[1485]));
_ = J.Set(J.Get(topMesh_784, N.userData, ref S[1489]), N.top, ref S[1490], true);
return grp_773;
}
public static Val instanced_166(Val scene_814, Val model_815, Val mats_816, bool shadow_817) { Val out_818 = default(Val);
_ = J.M(model_815, N.updateMatrixWorld, ref S[1491], true);
out_818 = J.A();
_ = J.M(model_815, N.traverse, ref S[1492], J.F1((_159, o_819) => { Val im_820 = default(Val);
Val m_821 = default(Val);
if (!J.T(J.Get(o_819, N.isMesh, ref S[1493]))) { return default(Val);
}
im_820 = (Val)new Three.InstancedMesh(J.Get(o_819, N.geometry, ref S[1494]), M_shaders.patchLit_16(J.Get(o_819, N.material, ref S[1495])), J.Len(mats_816));
m_821 = (Val)new Three.Matrix4();
_ = J.M(mats_816, N.forEach, ref S[1496], J.F2((_160, pm_822, i_823) => { _ = J.M(m_821, N.multiplyMatrices, ref S[1497], pm_822, J.Get(o_819, N.matrixWorld, ref S[1498]));
_ = J.M(im_820, N.setMatrixAt, ref S[1499], i_823, m_821);
return default(Val);
}));
_ = J.Set(im_820, N.castShadow, ref S[1500], shadow_817);
_ = J.Set(im_820, N.receiveShadow, ref S[1501], true);
_ = J.Set(im_820, N.frustumCulled, ref S[1502], false);
_ = J.M(scene_814, N.add, ref S[1503], im_820);
_ = J.M(out_818, N.push, ref S[1504], im_820);
return default(Val);
}));
return out_818;
}
public static Val placeModel_167(Val scene_824, Val model_825, Val pos_826, double scale_827, double rotY_828, bool shadow_829) { Val o_830 = J.M(model_825, N.clone, ref S[1505], true);
_ = M_shaders.patchTree_26(o_830);
_ = J.M(J.Get(o_830, N.position, ref S[1506]), N.copy, ref S[1507], pos_826);
_ = J.M(J.Get(o_830, N.scale, ref S[1508]), N.setScalar, ref S[1509], scale_827);
_ = J.Set(J.Get(o_830, N.rotation, ref S[1511]), N.y, ref S[1512], rotY_828);
_ = J.M(o_830, N.traverse, ref S[1513], J.F1((_162, c_831) => { if (J.T(J.Get(c_831, N.isMesh, ref S[1514]))) { _ = J.Set(c_831, N.castShadow, ref S[1515], shadow_829);
_ = J.Set(c_831, N.receiveShadow, ref S[1516], true);
}
return default(Val);
}));
_ = J.M(scene_824, N.add, ref S[1517], o_830);
return o_830;
}
public static Val placeProp_168(Val scene_832, Val model_833, string id_834, double lx_835, double lz_836, double s_837, double ry_838, double cr_839) { Val p_840 = P_147((Val)(id_834), lx_835, lz_836, (-0.05d));
Val o_841 = placeModel_167(scene_832, model_833, p_840, s_837, ry_838, true);
if (J.T(cr_839)) { _ = J.M(colliders_154, N.push, ref S[1518], J.O(L70, J.X(p_840, ref S[1519]), J.Z(p_840, ref S[1520]), cr_839, (J.Yn(p_840, ref S[1521]) + 6d)));
}
return o_841;
}
public static Val fieldAt_171(Val isl_842, Val k_843, Val ang_844) { Val NS_846 = default(Val);
Val t61 = J.Get(isl_842, N.field, ref S[1522]);
Val NR_845 = J.Get(t61, N.NR, ref S[1523]);
NS_846 = J.Get(t61, N.NS, ref S[1524]);
Val y_847 = J.Get(t61, N.y, ref S[1525]);
Val col_848 = J.Get(t61, N.col, ref S[1526]);
Val grow_849 = J.Get(t61, N.grow, ref S[1527]);
double fi_850 = Lib.Min((J.N(NR_845) - 0.001d), (J.N(k_843) * J.N(NR_845)));
double fj_851 = ((J.N(ang_844) / 6.283185307d) * J.N(NS_846));
double i_852 = Math.Floor(fi_850);
double j_853 = Math.Floor(fj_851);
double u_854 = (fi_850 - i_852);
double v_855 = (fj_851 - j_853);
double at_856(double a_859, double b_860) => ((a_859 == 0d) ? 0d : ((1d + ((a_859 - 1d) * J.N(NS_846))) + (b_860 % J.N(NS_846))));
Val p_857 = J.A(at_856(i_852, j_853), at_856(i_852, (j_853 + 1d)), at_856((i_852 + 1d), j_853), at_856((i_852 + 1d), (j_853 + 1d)));
Val w_858 = J.A(((1d - u_854) * (1d - v_855)), ((1d - u_854) * v_855), (u_854 * (1d - v_855)), (u_854 * v_855));
_ = J.Set(FA_170, N.y, ref S[1532], J.Set(FA_170, N.r, ref S[1531], J.Set(FA_170, N.g, ref S[1530], J.Set(FA_170, N.b, ref S[1529], J.Set(FA_170, N.grow, ref S[1528], 0d)))));
{ double q_861 = 0d;
for (; (q_861 < 4d); q_861++) { { Val n_862 = J.At(p_857, q_861);
Val m_863 = J.At(w_858, q_861);
_ = J.Set(FA_170, N.y, ref S[1534], (J.Yn(FA_170, ref S[1533]) + (J.N(J.GetK(y_847, n_862)) * J.N(m_863))));
_ = J.Set(FA_170, N.grow, ref S[1536], J.Add(J.Get(FA_170, N.grow, ref S[1535]), (Val)((J.N(J.GetK(grow_849, n_862)) * J.N(m_863)))));
_ = J.Set(FA_170, N.r, ref S[1538], (J.Gn(FA_170, N.r, ref S[1537]) + (J.N(J.At(col_848, (J.N(n_862) * 3d))) * J.N(m_863))));
_ = J.Set(FA_170, N.g, ref S[1540], J.Add(J.Get(FA_170, N.g, ref S[1539]), (Val)((J.N(J.At(col_848, ((J.N(n_862) * 3d) + 1d))) * J.N(m_863)))));
_ = J.Set(FA_170, N.b, ref S[1542], J.Add(J.Get(FA_170, N.b, ref S[1541]), (Val)((J.N(J.At(col_848, ((J.N(n_862) * 3d) + 2d))) * J.N(m_863)))));
} } }
return FA_170;
}
public static Val worldKey_172(Val l_864) { if (!J.T(l_864)) { return (Val)("wisp");
}
if ((J.Eq(l_864, (Val)("sun")) || J.Eq(l_864, (Val)("shell")))) { return (Val)("sun");
}
if (J.T(J.M(l_864, N.startsWith, ref S[1543], "road-"))) { _ = (l_864 = J.M(l_864, N.slice, ref S[1544], 5d));
}
return (J.T(J.M(CINDER_ISLES_34, N.includes, ref S[1545], l_864)) ? (Val)("cinder") : (J.T(J.M(SOLO_64, N.includes, ref S[1546], l_864)) ? l_864 : (Val)("wisp")));
}
public static Val groundJobs_173(Val w_865) { return J.M((J.T(out Val t62, J.Get(world_169, N.grounds, ref S[1547])) ? t62 : J.A()), N.filter, ref S[1548], J.F1((_168, q_866) => (Val)((!J.T(J.Get(q_866, N.done, ref S[1549])) && J.Eq(J.Get(q_866, N.w, ref S[1550]), w_865)))));
}
public static Val makeGround_174(Val q_867) { _ = J.Set(q_867, N.done, ref S[1551], true);
_ = buildIsland_165(J.Get(q_867, N.isl, ref S[1552]), J.Get(q_867, N.grp, ref S[1553]));
return default(Val);
}
public static bool growOne_175(Val w_869) { Val jobs_870 = J.Get(world_169, N.grassJobs, ref S[1554]);
double bi_871 = J.N(J.M(jobs_870, N.findIndex, ref S[1555], J.F1((_171, j_878) => (Val)(J.Eq(J.Get(j_878, N.w, ref S[1556]), w_869)))));
if ((bi_871 < 0d)) { return false;
}
Val j_872 = J.At(jobs_870, bi_871);
Val isl_873 = J.Get(j_872, N.isl, ref S[1557]);
Val R_874 = J.Get(j_872, N.R, ref S[1558]);
Val S_875 = J.Get(j_872, N.S, ref S[1559]);
Val squares_876 = Lib.Quick_grow(j_872, isl_873, world_169, 26d);
Val gm_877 = M_shaders.makeGrass_35(squares_876, J.Get(world_169, N.quality, ref S[1560]));
_ = J.Set(gm_877, N.userData, ref S[1566], J.O(L71, J.Get(isl_873, N.cx, ref S[1561]), J.Get(isl_873, N.cz, ref S[1562]), (J.N(J.Get(isl_873, N.R, ref S[1563])) * J.N(S_875)), J.Get(isl_873, N.id, ref S[1564]), J.GetK(J.A(J.A(16d, 62d, 0.22d), J.A(24d, 90d, 0.35d), J.A(40d, 130d, 0.6d)), J.Get(world_169, N.quality, ref S[1565]))));
if (J.Eq(J.Get(isl_873, N.pal, ref S[1567]), (Val)("year"))) { _ = J.Set(J.Get(J.Get(J.Get(gm_877, N.material, ref S[1571]), N.uniforms, ref S[1572]), N.uSeasonOn, ref S[1573]), N.value, ref S[1574], 1d);
}
if (J.Eq(J.Get(isl_873, N.id, ref S[1575]), (Val)("main"))) { _ = J.Set(J.Get(J.Get(J.Get(gm_877, N.material, ref S[1579]), N.uniforms, ref S[1580]), N.uGold, ref S[1581]), N.value, ref S[1582], 1d);
}
_ = J.M(J.Get(world_169, N.scene, ref S[1583]), N.add, ref S[1584], gm_877);
_ = J.M(J.Get(world_169, N.grassMeshes, ref S[1585]), N.push, ref S[1586], gm_877);
if (J.NN(out Val t66, J.Get(world_169, N.onGrass, ref S[1587]))) { _ = J.CS(t66, world_169, gm_877); }
_ = J.M(jobs_870, N.splice, ref S[1588], bi_871, 1d);
_ = J.Set(J.Get(gm_877, N.userData, ref S[1590]), N.job, ref S[1591], j_872);
_ = J.Set(j_872, N.blades, ref S[1592], Val.Null);
return true;
}
public static Val mowFar_176(Val pos_879) { if (J.T(J.Get(world_169, N.hold, ref S[1593]))) { return default(Val);
}
{ double i_880 = (J.Len(J.Get(world_169, N.grassMeshes, ref S[1594])) - 1d);
for (; (i_880 >= 0d); i_880--) { { Val gm_881 = J.At(J.Get(world_169, N.grassMeshes, ref S[1595]), i_880);
Val j_882 = J.Get(J.Get(gm_881, N.userData, ref S[1596]), N.job, ref S[1597]);
if ((Lib.Hypot((J.Xn(pos_879, ref S[1606]) - J.Xn(J.Get(gm_881, N.userData, ref S[1607]), ref S[1608])), (J.Zn(pos_879, ref S[1609]) - J.Zn(J.Get(gm_881, N.userData, ref S[1610]), ref S[1611]))) < J.N(J.Add((Val)(1500d), J.Get(J.Get(gm_881, N.userData, ref S[1612]), N.R, ref S[1613]))))) { continue;
}
_ = J.M(J.Get(world_169, N.scene, ref S[1614]), N.remove, ref S[1615], gm_881);
{ Arr t68 = J.It(J.Get(gm_881, N.children, ref S[1616])); for (int it68 = 0; it68 < t68.n; it68++) { Val c_883 = t68.a[it68];
{ _ = J.M(J.Get(c_883, N.geometry, ref S[1617]), N.dispose, ref S[1618]);
} } }
_ = J.M(J.Get(gm_881, N.material, ref S[1619]), N.dispose, ref S[1620]);
_ = J.M(J.Get(world_169, N.grassMeshes, ref S[1621]), N.splice, ref S[1622], i_880, 1d);
_ = J.Set(j_882, N.n, ref S[1623], 0d);
_ = J.Set(j_882, N.R, ref S[1626], rng_19((555d + (J.N(J.Get(J.Get(j_882, N.isl, ref S[1624]), N.seed, ref S[1625])) * 7919d))));
_ = J.M(J.Get(world_169, N.grassJobs, ref S[1627]), N.push, ref S[1628], j_882);
} } }
return default(Val);
}
public static Val buildWorld_177(Val scene_884, Val assets_885, double quality_886) { Val R_887 = default(Val);
Val spots_889 = default(Val);
Val keepClear_893 = default(Val);
Val lh_920 = default(Val);
Val wm_932 = default(Val);
R_887 = rng_19(1234d);
_ = J.Set(world_169, N.grounds, ref S[1632], J.M(ISLANDS_128, N.map, ref S[1629], J.F1((_174, isl_933) => { Val grp_934 = (Val)new Three.Group();
_ = J.M(scene_884, N.add, ref S[1630], grp_934);
return J.O(L72, isl_933, grp_934, worldKey_172(LEVEL_OF_132(J.Get(isl_933, N.id, ref S[1631]))), false);
})));
Val far_888 = J.A(J.O(L73, "far1", (-190d), 20d, (-780d), 110d, 70d, 11d, 0.1d, 1d, J.A(), J.F2((_175, x_935, z_936) => (Val)((((34d * g_26(J.N(J.Add(x_935, (Val)(20d))), J.N(z_936), 30d)) + (22d * g_26((J.N(x_935) - 40d), J.N(J.Add(z_936, (Val)(20d))), 22d))) + ((fbm_25((J.N(x_935) * 0.03d), (J.N(z_936) * 0.03d)) - 0.5d) * 8d))))), J.O(L73, "far2", 390d, (-8d), (-330d), 60d, 44d, 12d, 0.11d, 1d, J.A(), J.F2((_176, x_937, z_938) => (Val)(((26d * g_26(J.N(x_937), J.N(z_938), 18d)) + ((fbm_25((J.N(x_937) * 0.04d), (J.N(z_938) * 0.04d)) - 0.5d) * 6d))))), J.O(L73, "far3", (-300d), 40d, (-140d), 44d, 36d, 13d, 0.12d, 1d, J.A(), J.F2((_177, x_939, z_940) => (Val)(((15d * g_26(J.N(J.Add(x_939, (Val)(8d))), J.N(z_940), 12d)) + ((fbm_25((J.N(x_939) * 0.05d), (J.N(z_940) * 0.05d)) - 0.5d) * 5d))))), J.O(L73, "far4", 175d, 60d, 300d, 36d, 30d, 14d, 0.12d, 1d, J.A(), J.F2((_178, x_941, z_942) => (Val)((10d * g_26(J.N(x_941), J.N(z_942), 10d))))));
{ Arr t69 = J.It(far_888); for (int it69 = 0; it69 < t69.n; it69++) { Val f_943 = t69.a[it69];
{ _ = J.M(scene_884, N.add, ref S[1633], buildIsland_165((Val)J.O0().Spread(f_943).Put(N.far, true), default(Val)));
} } }
{ double i_944 = 0d;
for (; (i_944 < 14d); i_944++) { { double cxx_947 = default(double);
double czz_948 = default(double);
double a_945 = (J.N(J.C(R_887)) * 6.28d);
double d_946 = (70d + (J.N(J.C(R_887)) * 220d));
cxx_947 = (Lib.Cos(a_945) * d_946);
czz_948 = ((-88d) + (Lib.Sin(a_945) * d_946));
Val near_949 = (J.T(out Val t70, J.M(ISLANDS_128, N.some, ref S[1634], J.F1((_179, isl_950) => (Val)((Lib.Hypot((cxx_947 - J.Gn(isl_950, N.cx, ref S[1639])), (czz_948 - J.N(J.Get(isl_950, N.cz, ref S[1640])))) < (((J.N(J.Get(isl_950, N.R, ref S[1641])) * J.N((J.T(out Val t72, J.Get(isl_950, N.S, ref S[1642])) ? t72 : (Val)(1d)))) * 1.2d) + 14d)))))) ? t70 : J.M(LANES_152, N.some, ref S[1643], J.F1((_180, p180_0) => { Val p_951 = J.At(p180_0, 0d);
Val q_952 = J.At(p180_0, 1d);
return (Val)((segDist_153(cxx_947, czz_948, p_951, q_952) < 30d)); })));
if (J.T(near_949)) { _ = J.C(R_887);
_ = J.C(R_887);
_ = J.C(R_887);
continue;
}
_ = J.M(scene_884, N.add, ref S[1644], buildIsland_165(J.O(L73, ("crumb" + J.S(i_944)), (Lib.Cos(a_945) * d_946), ((-10d) + (J.N(J.C(R_887)) * 50d)), czz_948, (2d + (J.N(J.C(R_887)) * 5d)), (4d + (J.N(J.C(R_887)) * 7d)), (20d + i_944), 0.14d, 1d, J.A(), J.F0((_181) => (Val)(0d))), default(Val)));
} } }
spots_889 = (Val)J.O0();
Val TS_890(Val id_953) => (J.NN(out Val t74, J.GetK(spots_889, J.Tmp(out Val t73, LEVEL_OF_132(id_953)))) ? t74 : (Val)J.SetK(spots_889, t73, J.O(L74, J.A(), J.A(), J.A(J.A(), J.A(), J.A(), J.A(), J.A()))));
Val RS_891(string id_954) => J.Get(TS_890((Val)(id_954)), N.rocks, ref S[1645]);
Val M_892(Val p_955, Val s_956, Val ry_957, double sy_958) => J.M((Val)new Three.Matrix4(), N.compose, ref S[1646], p_955, J.M((Val)new Three.Quaternion(), N.setFromAxisAngle, ref S[1647], (Val)new Three.Vector3(0d, 1d, 0d), ry_957), (Val)new Three.Vector3(s_956, (J.N(s_956) * sy_958), s_956));
keepClear_893 = (Val)J.A0().Add(J.A("home", 0d, 0d, 30d)).Add(J.A("main", 0d, 0d, 12d)).Add(J.A("main", 6d, 34d, 6d)).Add(J.A("main", 22d, (-30d), 9d)).Add(J.A("main", (-26d), (-8d), 13d)).Add(J.A("main", J.Get(POND_85, N.lx, ref S[1648]), J.Get(POND_85, N.lz, ref S[1649]), 12d)).Add(J.A("main", (-4d), (-40d), 9d)).Add(J.A("main", 14d, 26d, 9d)).Add(J.A("main", (-14d), 30d, 7d)).Add(J.A("main", 0d, 46d, 8d)).Add(J.A("perch", 0d, 0d, 4d)).Add(J.A("crown", 0d, 0d, 3.5d)).Add(J.A("mist", 0d, 0d, 22d)).Add(J.A("mist", (-41d), 0d, 8d)).Add(J.A("mist", (-24d), 5d, 6d)).Add(J.A("mist", 4d, 28d, 7d)).Add(J.A("mist", 24d, (-22d), 11d)).Add(J.A("mist", 14d, (-27d), 6d)).Add(J.A("mist", (-20d), 26d, 8d)).Add(J.A("ledge", 0d, 0d, 3.5d)).Add(J.A("gale", 0d, 0d, 11d)).Add(J.A("gale", 36d, 0d, 8d)).Add(J.A("gale", (-7d), (-9d), 5d)).Add(J.A("gale", 15d, 15d, 5d)).Add(J.A("gale", 24d, 8d, 7d)).AddAll(J.M(CRESTS_81, N.map, ref S[1650], J.F1((_185, c_959) => J.A("gale", (J.Gn(c_959, N.lx, ref S[1651]) / SC_28), (J.N(J.Get(c_959, N.lz, ref S[1652])) / SC_28), 8d)))).Add(J.A("dusk", 0d, 4d, 9d)).Add(J.A("dusk", 0d, (-38d), 8d)).Add(J.A("dusk", (-26d), (-6d), 7d)).Add(J.A("dusk", 26d, 2d, 10d)).Add(J.A("dusk", 0d, 33d, 8d)).Add(J.A("main", 35d, (-10d), 11d)).Add(J.A("main", (-36d), 16d, 11d)).Add(J.A("main", (-12d), 6d, 5d)).Add(J.A("main", (-36d), (-6d), 9d)).Add(J.A("main", (-26d), 8d, 6d)).Add(J.A("mist", 31d, 12d, 10d)).Add(J.A("mist", 4d, (-36d), 6d)).Add(J.A("mist", (-33d), (-19d), 10d)).Add(J.A("gale", 16d, (-14d), 5d)).Add(J.A("gale", 4d, (-14d), 5d)).Add(J.A("gale", 26d, (-12d), 4d)).Add(J.A("gale", (-24d), (-4d), 6d)).Add(J.A("gale", (-16d), 6d, 5d)).Add(J.A("gale", (-25d), 15d, 13d)).Add(J.A("dusk", (-25d), 27d, 10d)).Add(J.A("dusk", 22d, (-28d), 6d)).Add(J.A("hush", 20d, 11d, 11d)).Add(J.A("hush", (-24d), 8d, 4d)).Add(J.A("hush", (-18d), 18d, 4d)).Add(J.A("hush", (-4d), 26d, 4d)).Add(J.A("hush", 12d, 24d, 4d)).Add(J.A("hush", 26d, (-6d), 4d)).Add(J.A("hush", 14d, (-22d), 4d)).Add(J.A("hush", (-6d), (-26d), 4d)).Add(J.A("hush", (-22d), (-14d), 4d)).Add(J.A("main", (-14d), (-28d), 8d)).Add(J.A("mist", (-12d), (-24d), 11d)).Add(J.A("gale", (-18d), (-22d), 10d)).Add(J.A("dusk", 14d, 12d, 9d)).Add(J.A("main", 16d, (-14d), 10d)).Add(J.A("mist", 18d, 14d, 5d)).Add(J.A("gale", (-6d), 26d, 7d)).Add(J.A("dusk", (-20d), (-26d), 6d)).Add(J.A("dusk", 26d, 18d, 2d)).Add(J.A("dusk", 20d, (-16d), 2d)).Add(J.A("dusk", (-8d), (-26d), 2d)).Add(J.A("dusk", (-30d), (-16d), 2d)).Add(J.A("dusk", (-14d), 4d, 2d)).Add(J.A("hush", 0d, 0d, 10d)).Add(J.A("hush", (-30d), 0d, 8d)).Add(J.A("hush", (-15d), (-3d), 5d)).AddAll(J.M(HUSH_TIERS_82, N.map, ref S[1653], J.F1((_186, t_960) => J.A("hush", (J.Gn(t_960, N.lx, ref S[1654]) / SC_28), (J.N(J.Get(t_960, N.lz, ref S[1655])) / SC_28), 6d))));
Val clear_894(string id_961, double lx_962, double lz_963) => J.M(keepClear_893, N.some, ref S[1656], J.F1((_188, k_964) => (Val)((J.Eq(J.At(k_964, 0d), (Val)(id_961)) && (Lib.Hypot((lx_962 - J.N(J.At(k_964, 1d))), (lz_963 - J.N(J.At(k_964, 2d)))) < J.N(J.At(k_964, 3d)))))));
Val scatterTrees_895(string id_965, double count_966, double minR_967, double maxR_968) { Val isl_969 = J.GetK(byId_130, id_965);
{ double n_970 = 0d;
double tries_971 = 0d;
for (; ((n_970 < count_966) && (tries_971 < (count_966 * 30d))); tries_971++) { { double a_972 = (J.N(J.C(R_887)) * 6.28d);
double r_973 = ((minR_967 + ((maxR_968 - minR_967) * Math.Sqrt(J.N(J.C(R_887))))) * J.N(J.Get(isl_969, N.R, ref S[1657])));
double lx_974 = (Lib.Cos(a_972) * r_973);
double lz_975 = (Lib.Sin(a_972) * r_973);
if ((((r_973 > (edgeR_138(isl_969, a_972) - 2.5d)) || J.T(clear_894(id_965, lx_974, lz_975))) || (distToPaths_159(isl_969, lx_974, lz_975) < 3d))) { continue;
}
if ((fbm_25(((lx_974 * 0.06d) + 40d), (lz_975 * 0.06d)) < 0.47d)) { continue;
}
Val p_976 = P_147((Val)(id_965), lx_974, lz_975, (-0.15d));
double s_977 = (4.2d + (J.N(J.C(R_887)) * 2.6d));
_ = J.M(J.GetK(TS_890((Val)(id_965)), ((J.N(J.C(R_887)) < 0.5d) ? "a" : "b")), N.push, ref S[1658], M_892(p_976, (Val)(s_977), (Val)((J.N(J.C(R_887)) * 6.28d)), (0.9d + (J.N(J.C(R_887)) * 0.35d))));
_ = J.M(colliders_154, N.push, ref S[1659], J.O(L75, J.X(p_976, ref S[1660]), J.Z(p_976, ref S[1661]), 0.5d, (J.Yn(p_976, ref S[1662]) + s_977), (s_977 * 0.27d)));
n_970++;
} } }
return default(Val);
}
_ = scatterTrees_895("main", 170d, 0.12d, 0.95d);
_ = scatterTrees_895("mist", 100d, 0.48d, 0.95d);
_ = scatterTrees_895("hush", 50d, 0.35d, 0.95d);
_ = scatterTrees_895("gale", 58d, 0.3d, 0.95d);
_ = scatterTrees_895("dusk", 130d, 0.15d, 0.96d);
{ Arr t76 = (kept344 ??= J.It(J.A(J.A("home", 9d, 3d, 5.5d), J.A("home", (-11d), 7d, 6.2d), J.A("home", 10d, (-9d), 5d), J.A("perch", 4d, (-3d), 5d), J.A("crown", (-3d), 2.5d, 4.5d), J.A("main", (-8d), 44d, 5.8d), J.A("main", 9d, 45d, 5.4d), J.A("ledge", 3.2d, 2.5d, 4.4d), J.A("mist", (-38d), 8d, 5.6d), J.A("mist", (-37d), (-9d), 5.2d)))); for (int it76 = 0; it76 < t76.n; it76++) { Val id_978 = J.At(t76.a[it76], 0d);
Val lx_979 = J.At(t76.a[it76], 1d);
Val lz_980 = J.At(t76.a[it76], 2d);
Val s_981 = J.At(t76.a[it76], 3d);
{ Val p_982 = P_147(id_978, J.N(lx_979), J.N(lz_980), (-0.15d));
_ = J.M(J.GetK(TS_890(id_978), ((J.N(lx_979) > 0d) ? "a" : "b")), N.push, ref S[1663], M_892(p_982, s_981, lx_979, 1d));
_ = J.M(colliders_154, N.push, ref S[1664], J.O(L75, J.X(p_982, ref S[1665]), J.Z(p_982, ref S[1666]), 0.5d, J.Add(J.Y(p_982, ref S[1667]), s_981), (J.N(s_981) * 0.27d)));
} } }
Val scatterRocks_896(string id_983, double count_984) { Val isl_985 = J.GetK(byId_130, id_983);
{ double n_986 = 0d;
double tries_987 = 0d;
for (; ((n_986 < count_984) && (tries_987 < (count_984 * 20d))); tries_987++) { { double a_988 = (J.N(J.C(R_887)) * 6.28d);
double r_989 = ((Math.Sqrt(J.N(J.C(R_887))) * J.N(J.Get(isl_985, N.R, ref S[1668]))) * 0.93d);
double lx_990 = (Lib.Cos(a_988) * r_989);
double lz_991 = (Lib.Sin(a_988) * r_989);
if (((((((r_989 > (edgeR_138(isl_985, a_988) - 1.5d)) || (distToPaths_159(isl_985, lx_990, lz_991) < 2d)) || ((id_983 == "main") && (Lib.Hypot(lx_990, lz_991) < 9d))) || ((id_983 == "mist") && (Lib.Hypot(lx_990, lz_991) < 5d))) || ((id_983 == "hush") && (Lib.Hypot(lx_990, lz_991) < 9d))) || (((id_983 == "gale") || (id_983 == "dusk")) && (Lib.Hypot(lx_990, (lz_991 - ((id_983 == "dusk") ? 4d : 0d))) < 7d)))) { continue;
}
bool big_992 = (J.N(J.C(R_887)) < 0.22d);
double s_993 = (big_992 ? (9d + (J.N(J.C(R_887)) * 9d)) : (3d + (J.N(J.C(R_887)) * 4d)));
Val p_994 = P_147((Val)(id_983), lx_990, lz_991, (-0.1d));
double kind_995 = Math.Floor((J.N(J.C(R_887)) * 5d));
Val m_996 = M_892(p_994, (Val)(s_993), (Val)((J.N(J.C(R_887)) * 6.28d)), (big_992 ? 1.6d : 1.2d));
if (((id_983 == "home") && ((Lib.Hypot((lx_990 - 6.6d), (lz_991 + 5.6d)) < 8.8d) || (big_992 && (Lib.Hypot(lx_990, lz_991) < 13d))))) { n_986++;
continue;
}
_ = J.M(J.At(RS_891(id_983), kind_995), N.push, ref S[1669], m_996);
if (big_992) { _ = J.M(colliders_154, N.push, ref S[1670], J.O(L76, J.X(p_994, ref S[1671]), J.Z(p_994, ref S[1672]), (s_993 * 0.13d), (J.Yn(p_994, ref S[1673]) + (s_993 * 0.11d)), (s_993 * 0.2d), (J.Yn(p_994, ref S[1674]) + (s_993 * 0.3d))));
}
n_986++;
} } }
return default(Val);
}
_ = scatterRocks_896("main", 140d);
_ = scatterRocks_896("home", 10d);
_ = scatterRocks_896("perch", 5d);
_ = scatterRocks_896("crown", 3d);
_ = scatterRocks_896("mist", 95d);
_ = scatterRocks_896("ledge", 3d);
_ = scatterRocks_896("hush", 60d);
_ = scatterRocks_896("gale", 70d);
_ = scatterRocks_896("dusk", 90d);
{ Val keep_997 = R_887;
_ = (R_887 = rng_19(9107d));
_ = J.MN(keepClear_893, N.push, ref S[1678], J.A0().AddAll(J.M((Val)J.A0().Add(J.A(0d, (-4d), 34d)).Add(J.A(0d, 78d, 12d)).Add(J.A((-52d), (-46d), 15d)).Add(J.A(58d, (-40d), 21d)).Add(J.A(46d, 22d, 13d)).AddAll(J.M(J.Get(WICK_117, N.fields, ref S[1675]), N.map, ref S[1676], J.F1((_191, f_998) => J.A(J.At(f_998, 0d), J.At(f_998, 1d), (Lib.Max(J.N(J.At(f_998, 2d)), J.N(J.At(f_998, 3d))) * 0.9d))))), N.map, ref S[1677], J.F1((_192, q_999) => (Val)J.A0().Add("wick").AddAll(q_999)))));
_ = scatterTrees_895("wick", 120d, 0.2d, 0.96d);
_ = scatterRocks_896("wick", 70d);
_ = (R_887 = keep_997);
}
{ double i_1000 = 0d;
for (; (i_1000 < 7d); i_1000++) { { double a_1001 = (((i_1000 / 7d) * 6.28d) + 0.4d);
Val p_1002 = P_147((Val)("main"), ((-4d) + (Lib.Cos(a_1001) * 6.5d)), ((-40d) + (Lib.Sin(a_1001) * 6.5d)), (-0.2d));
_ = J.M(J.At(RS_891("main"), (i_1000 % 5d)), N.push, ref S[1679], M_892(p_1002, (Val)(14d), (Val)(a_1001), 2.6d));
_ = J.M(colliders_154, N.push, ref S[1680], J.O(L70, J.X(p_1002, ref S[1681]), J.Z(p_1002, ref S[1682]), 1.5d, (J.Yn(p_1002, ref S[1683]) + 3d)));
} } }
{ Arr t77 = J.Walk(spots_889); for (int it77 = 0; it77 < t77.n; it77++) { string lv_1003 = J.S(t77.a[it77]);
{ Val F_1006 = default(Val);
Val sp_1004 = J.GetK(spots_889, lv_1003);
Val tag_1005(Val list_1013) => J.M(list_1013, N.forEach, ref S[1684], J.F1((_194, m_1014) => { _ = J.Set(J.Get(m_1014, N.userData, ref S[1686]), N.level, ref S[1687], lv_1003);
return default(Val);
}));
F_1006 = (J.T(out Val t79, J.GetK(FOREST_162, lv_1003)) ? t79 : J.Get(FOREST_162, N.home, ref S[1688]));
Val T_1007 = rng_19(((lv_1003 == "main") ? 4242d : (2424d + (J.Len((Val)(lv_1003)) * 77d))));
Val all_1008 = (Val)J.A0().AddAll(J.Get(sp_1004, N.a, ref S[1689])).AddAll(J.Get(sp_1004, N.b, ref S[1690]));
Val ever_1009 = J.M(all_1008, N.filter, ref S[1691], J.F2((_195, __1015, i_1016) => (Val)(((J.N(i_1016) % J.Gn(F_1006, N.every, ref S[1692])) == 2d))));
Val broad_1010 = J.M(all_1008, N.filter, ref S[1693], J.F2((_196, __1017, i_1018) => (Val)(((J.N(i_1018) % J.Gn(F_1006, N.every, ref S[1694])) != 2d))));
_ = tag_1005(M_flora.plant_22(scene_884, "broad", broad_1010, J.Get(F_1006, N.broad, ref S[1695]), T_1007, quality_886, false));
_ = tag_1005(M_flora.plant_22(scene_884, "pine", ever_1009, J.Get(F_1006, N.pine, ref S[1696]), T_1007, quality_886, false));
Val fallen_1011 = J.A();
Val v_1012 = (Val)new Three.Vector3();
{ Arr t80 = J.It(broad_1010); for (int it80 = 0; it80 < t80.n; it80++) { Val m_1019 = t80.a[it80];
{ _ = J.M(v_1012, N.setFromMatrixPosition, ref S[1697], m_1019);
Val s_1020 = J.At(J.Get(m_1019, N.elements, ref S[1698]), 5d);
Val n_1021 = ((lv_1003 == "main") ? J.At(J.A(6d, 16d, 30d), quality_886) : J.At(J.A(3d, 8d, 14d), quality_886));
{ double i_1022 = 0d;
for (; (i_1022 < J.N(n_1021)); i_1022++) { { double a_1023 = (J.N(J.C(T_1007)) * 6.28d);
double r_1024 = ((0.12d + (Math.Sqrt(J.N(J.C(T_1007))) * 0.75d)) * J.N(s_1020));
double x_1025 = (J.Xn(v_1012, ref S[1699]) + (Lib.Cos(a_1023) * r_1024));
double z_1026 = (J.Zn(v_1012, ref S[1700]) + (Lib.Sin(a_1023) * r_1024));
double y_1027 = groundAt_144(x_1025, z_1026, (J.Yn(v_1012, ref S[1701]) + 2d));
if ((Math.Abs((y_1027 - J.Yn(v_1012, ref S[1703]))) < 2.5d)) { _ = J.M(fallen_1011, N.push, ref S[1704], (Val)new Three.Vector3(x_1025, ((y_1027 + 0.05d) + (J.N(J.C(T_1007)) * 0.22d)), z_1026));
}
} } }
} } }
if (J.T(J.Len(fallen_1011))) { _ = tag_1005(J.A(M_flora.litter_28(scene_884, fallen_1011, J.Get(F_1006, N.broad, ref S[1705]), T_1007)));
}
_ = J.M(J.Get(sp_1004, N.rocks, ref S[1706]), N.forEach, ref S[1707], J.F2((_197, list_1028, i_1029) => { if (!J.T(J.Len(list_1028))) { return default(Val);
}
Val src_1030 = J.M(J.GetK(assets_885, ("rock_single_" + J.S(J.GetK((Val)("ABCDE"), i_1029)))), N.clone, ref S[1708], true);
_ = J.M(src_1030, N.traverse, ref S[1709], J.F1((_198, o_1031) => { if (J.T(J.Get(o_1031, N.isMesh, ref S[1710]))) { _ = J.Set(o_1031, N.material, ref S[1713], J.M(J.Get(o_1031, N.material, ref S[1711]), N.clone, ref S[1712]));
_ = J.Set(J.Get(o_1031, N.material, ref S[1715]), N.userData, ref S[1716], (Val)J.O0());
_ = J.Set(J.Get(o_1031, N.material, ref S[1718]), N.onBeforeCompile, ref S[1719], J.F0((_199) => { return default(Val);
}));
_ = M_shaders.patchRock_23(J.Get(o_1031, N.material, ref S[1720]), false, false);
}
return default(Val);
}));
_ = tag_1005(instanced_166(scene_884, src_1030, list_1028, true));
return default(Val);
}));
} } }
Val density_897 = J.At(J.A(0.5d, 1.5d, 2.3d), quality_886);
Val Rm_898 = R_887;
_ = J.Set(world_169, N.grassMeshes, ref S[1721], J.A());
{ Val keep_1032 = R_887;
_ = (R_887 = rng_19(9211d));
_ = J.M(keepClear_893, N.push, ref S[1722], J.A("down", J.X(J.Get(DOWN_122, N.hark, ref S[1723]), ref S[1724]), J.Z(J.Get(DOWN_122, N.hark, ref S[1725]), ref S[1726]), 24d), J.A("down", J.X(J.Get(DOWN_122, N.horn, ref S[1727]), ref S[1728]), J.Z(J.Get(DOWN_122, N.horn, ref S[1729]), ref S[1730]), 26d), J.A("holl", 0d, (-80d), 27d), J.A("holl", 0d, (-58d), 12d), J.A("fair", 0d, 0d, 70d));
_ = scatterTrees_895("down", 26d, 0.55d, 0.96d);
_ = scatterTrees_895("holl", 95d, 0.76d, 0.97d);
_ = scatterRocks_896("holl", 40d);
_ = scatterTrees_895("fair", 40d, 0.76d, 0.96d);
_ = (R_887 = keep_1032);
}
_ = (R_887 = rng_19(555d));
_ = J.Set(world_169, N.grassJobs, ref S[1731], J.A());
_ = J.Set(world_169, N.scene, ref S[1732], scene_884);
_ = J.Set(world_169, N.quality, ref S[1733], quality_886);
{ Arr t83 = J.It(ISLANDS_128); for (int it83 = 0; it83 < t83.n; it83++) { Val isl_1033 = t83.a[it83];
{ if ((!J.T(J.Get(isl_1033, N.grass, ref S[1734])) || J.T(J.Get(isl_1033, N.noBlades, ref S[1735])))) { continue;
}
Val S_1034 = (J.T(out Val t84, J.Get(isl_1033, N.S, ref S[1736])) ? t84 : (Val)(1d));
_ = J.M(J.Get(world_169, N.grassJobs, ref S[1737]), N.push, ref S[1738], J.O(L77, isl_1033, S_1034, worldKey_172(LEVEL_OF_132(J.Get(isl_1033, N.id, ref S[1739]))), rng_19((555d + (J.N(J.Get(isl_1033, N.seed, ref S[1740])) * 7919d))), 0d, Lib.Round(((((((((J.N(J.Get(isl_1033, N.R, ref S[1741])) * J.N(J.Get(isl_1033, N.R, ref S[1742]))) * J.N(S_1034)) * J.N(S_1034)) * Math.PI) * 7.5d) * J.N(density_897)) * (J.T(J.M(FULL_164, N.has, ref S[1743], J.Get(isl_1033, N.id, ref S[1744]))) ? 1.5d : 1.3d)) * (J.T(out double t85, J.Gn(isl_1033, N.sparse, ref S[1745])) ? t85 : 1d))), J.A()));
} } }
Val fl_899 = J.A();
Val flCols_900 = J.A(16773800d, 16752324d, 16777215d, 12165887d, 16758891d);
{ double n_1035 = 0d;
for (; (n_1035 < (1300d * J.N(density_897))); n_1035++) { { Val isl_1036 = J.At(J.A(J.Get(byId_130, N.main, ref S[1746]), J.Get(byId_130, N.main, ref S[1747]), J.Get(byId_130, N.main, ref S[1748]), J.Get(byId_130, N.main, ref S[1749]), J.Get(byId_130, N.mist, ref S[1750]), J.Get(byId_130, N.mist, ref S[1751]), J.Get(byId_130, N.mist, ref S[1752]), J.Get(byId_130, N.home, ref S[1753]), J.Get(byId_130, N.perch, ref S[1754])), Math.Floor((J.N(J.C(R_887)) * 9d)));
double a_1037 = (J.N(J.C(R_887)) * 6.28d);
double r_1038 = ((Math.Sqrt(J.N(J.C(R_887))) * edgeR_138(isl_1036, a_1037)) * 0.95d);
double lx_1039 = (Lib.Cos(a_1037) * r_1038);
double lz_1040 = (Lib.Sin(a_1037) * r_1038);
if (((J.N(J.Get(surface_161(isl_1036, lx_1039, lz_1040), N.grow, ref S[1756])) < 0.8d) || (fbm_25((lx_1039 * 0.09d), ((lz_1040 * 0.09d) + 20d)) < 0.5d))) { continue;
}
Val S_1041 = (J.T(out Val t86, J.Get(isl_1036, N.S, ref S[1757])) ? t86 : (Val)(1d));
_ = J.M(fl_899, N.push, ref S[1758], J.O(L78, (Val)new Three.Vector3((J.Gn(isl_1036, N.cx, ref S[1759]) + (lx_1039 * J.N(S_1041))), (((J.Gn(isl_1036, N.cy, ref S[1760]) + localH_139(isl_1036, lx_1039, lz_1040)) + 0.55d) + (J.N(J.C(R_887)) * 0.25d)), J.Add(J.Get(isl_1036, N.cz, ref S[1761]), (Val)((lz_1040 * J.N(S_1041))))), LEVEL_OF_132(J.Get(isl_1036, N.id, ref S[1762])), J.At(flCols_900, Math.Floor((J.N(J.C(R_887)) * J.Len(flCols_900))))));
} } }
Val flGeo_901 = M_flora.flowerGeo_27();
Val flMat_902 = M_shaders.patchLit_16((Val)new Three.MeshLambertMaterial(J.O(L79, 1842204d, true, Three.DoubleSide)));
{ Arr t87 = J.It(Lib.New_Set(J.M(fl_899, N.map, ref S[1763], J.F1((_200, f_1042) => J.Get(f_1042, N.lv, ref S[1764]))))); for (int it87 = 0; it87 < t87.n; it87++) { Val lv_1043 = t87.a[it87];
{ Val flower_1045 = default(Val);
Val list_1044 = J.M(fl_899, N.filter, ref S[1765], J.F1((_201, f_1046) => (Val)(J.Eq(J.Get(f_1046, N.lv, ref S[1766]), lv_1043))));
flower_1045 = (Val)new Three.InstancedMesh(flGeo_901, flMat_902, J.Len(list_1044));
_ = J.M(list_1044, N.forEach, ref S[1767], J.F2((_202, f_1047, i_1048) => { _ = J.M(flower_1045, N.setMatrixAt, ref S[1768], i_1048, J.M((Val)new Three.Matrix4(), N.setPosition, ref S[1769], J.Get(f_1047, N.p, ref S[1770])));
_ = J.M(flower_1045, N.setColorAt, ref S[1771], i_1048, (Val)new Three.Color(J.Get(f_1047, N.c, ref S[1772])));
return default(Val);
}));
_ = J.Set(flower_1045, N.frustumCulled, ref S[1773], false);
_ = J.Set(J.Get(flower_1045, N.userData, ref S[1775]), N.level, ref S[1776], lv_1043);
_ = J.M(scene_884, N.add, ref S[1777], flower_1045);
} } }
_ = (R_887 = Rm_898);
Val water_903 = M_shaders.makeWater_36(((J.Gn(POND_85, N.r, ref S[1778]) * SC_28) + 1.5d));
_ = J.M(J.Get(water_903, N.position, ref S[1779]), N.copy, ref S[1780], P_147((Val)("main"), J.Gn(POND_85, N.lx, ref S[1781]), J.N(J.Get(POND_85, N.lz, ref S[1782])), 0d));
_ = J.Set(J.Get(water_903, N.position, ref S[1786]), N.y, ref S[1787], J.Add(J.Y(MAIN_29, ref S[1784]), J.Get(POND_85, N.level, ref S[1785])));
_ = J.M(scene_884, N.add, ref S[1788], water_903);
_ = J.Set(world_169, N.water, ref S[1789], water_903);
{ double i_1049 = 0d;
for (; (i_1049 < 7d); i_1049++) { { double a_1050 = (J.N(J.C(R_887)) * 6.28d);
double r_1051 = ((2d + (J.N(J.C(R_887)) * 5d)) * SC_28);
Val p_1052 = (Val)new Three.Vector3(((J.Xn(MAIN_29, ref S[1790]) + (J.Gn(POND_85, N.lx, ref S[1791]) * SC_28)) + (Lib.Cos(a_1050) * r_1051)), J.Add(J.Add(J.Y(MAIN_29, ref S[1792]), J.Get(POND_85, N.level, ref S[1793])), (Val)(0.02d)), ((J.Zn(MAIN_29, ref S[1794]) + (J.N(J.Get(POND_85, N.lz, ref S[1795])) * SC_28)) + (Lib.Sin(a_1050) * r_1051)));
_ = placeModel_167(scene_884, J.GetK(assets_885, (J.T((i_1049 % 2d)) ? "waterlily_A" : "waterplant_A")), p_1052, 5d, (J.N(J.C(R_887)) * 6d), false);
} } }
Val lake_904 = M_shaders.makeWater_36(((J.Gn(LAKE_86, N.r, ref S[1796]) * SC_28) + 1.5d));
_ = J.M(J.Get(lake_904, N.position, ref S[1797]), N.set, ref S[1798], J.X(MIST_77, ref S[1799]), J.Add(J.Y(MIST_77, ref S[1800]), J.Get(LAKE_86, N.level, ref S[1801])), J.Z(MIST_77, ref S[1802]));
_ = J.Set(lake_904, N.visible, ref S[1803], false);
_ = J.M(scene_884, N.add, ref S[1804], lake_904);
_ = J.Set(world_169, N.lake, ref S[1805], lake_904);
Val jwood_905 = M_shaders.patchLit_16((Val)new Three.MeshLambertMaterial(J.O(L80, 10120002d)));
_ = J.Set(world_169, N.docks, ref S[1806], (Val)J.O0());
{ Arr t90 = (kept345 ??= J.It(J.A(J.A("home", 17.6d, 0.5d, 1d, 0d), J.A("mist", (-42.5d), 0d, (-1d), 0d), J.A("hush", (-32.5d), 0d, (-1d), 0d), J.A("gale", 38.2d, 0d, 1d, 0d), J.A("dusk", 0d, (-40.5d), 0d, (-1d))))); for (int it90 = 0; it90 < t90.n; it90++) { Val id_1053 = J.At(t90.a[it90], 0d);
Val lx_1054 = J.At(t90.a[it90], 1d);
Val lz_1055 = J.At(t90.a[it90], 2d);
Val ox_1056 = J.At(t90.a[it90], 3d);
Val oz_1057 = J.At(t90.a[it90], 4d);
{ Val ja_1058 = P_147(id_1053, J.N(lx_1054), J.N(lz_1055), 0d);
Val out_1059 = (Val)new Three.Vector3(ox_1056, 0d, oz_1057);
Val jb_1060 = J.M(J.M(ja_1058, N.clone, ref S[1807]), N.addScaledVector, ref S[1808], out_1059, 7.5d);
_ = J.M(ramps_155, N.push, ref S[1809], J.O(L81, ja_1058, jb_1060, 1.7d));
double n_1061 = 12d;
Val jm_1062 = (Val)new Three.InstancedMesh((Val)new Three.BoxGeometry((J.T(ox_1056) ? 0.5d : 3.2d), 0.16d, (J.T(ox_1056) ? 3.2d : 0.5d)), jwood_905, n_1061);
{ double i_1063 = 0d;
for (; (i_1063 < n_1061); i_1063++) { { _ = J.M(jm_1062, N.setMatrixAt, ref S[1810], i_1063, J.M((Val)new Three.Matrix4(), N.setPosition, ref S[1811], J.M(J.M(J.M(ja_1058, N.clone, ref S[1812]), N.lerp, ref S[1813], jb_1060, ((i_1063 + 0.5d) / n_1061)), N.setY, ref S[1814], (J.Yn(ja_1058, ref S[1815]) - 0.08d))));
} } }
_ = J.Set(jm_1062, N.castShadow, ref S[1816], true);
_ = J.Set(jm_1062, N.receiveShadow, ref S[1817], true);
_ = J.M(scene_884, N.add, ref S[1818], jm_1062);
{ Arr t91 = (kept346 ??= J.It(J.A(0.5d, 1d))); for (int it91 = 0; it91 < t91.n; it91++) { Val t_1064 = t91.a[it91];
{ { Arr t92 = (kept347 ??= J.It(J.A((-1d), 1d))); for (int it92 = 0; it92 < t92.n; it92++) { Val sg_1065 = t92.a[it92];
{ Val post_1066 = (Val)new Three.Mesh((Val)new Three.CylinderGeometry(0.13d, 0.15d, 2.2d, 6d), jwood_905);
_ = J.M(J.M(J.Get(post_1066, N.position, ref S[1819]), N.copy, ref S[1820], ja_1058), N.lerp, ref S[1821], jb_1060, t_1064);
_ = J.Set(J.Tmp(out Val t93, J.Get(post_1066, N.position, ref S[1822])), N.x, ref S[1824], (J.Xn(t93, ref S[1823]) + ((J.N(oz_1057) * J.N(sg_1065)) * 1.6d)));
_ = J.Set(J.Tmp(out Val t94, J.Get(post_1066, N.position, ref S[1825])), N.z, ref S[1827], (J.Zn(t94, ref S[1826]) + ((J.N(ox_1056) * J.N(sg_1065)) * 1.6d)));
_ = J.Set(J.Tmp(out Val t95, J.Get(post_1066, N.position, ref S[1828])), N.y, ref S[1830], (J.Yn(t95, ref S[1829]) + 0.4d));
_ = J.M(scene_884, N.add, ref S[1831], post_1066);
} } }
} } }
_ = J.SetK(J.Get(world_169, N.docks, ref S[1835]), id_1053, J.O(L82, J.M(J.M(ja_1058, N.clone, ref S[1833]), N.addScaledVector, ref S[1834], out_1059, 6d), out_1059));
} } }
double spH_906 = (ARENA_Y_84 - 2d);
Val spire_907 = (Val)new Three.Mesh((Val)new Three.CylinderGeometry(3.4d, 6.2d, spH_906, 9d, 6d), M_shaders.patchLit_16((Val)new Three.MeshLambertMaterial(J.O(L83, 4866904d, true))));
{ Val pa_1067 = J.Get(J.Get(J.Get(spire_907, N.geometry, ref S[1836]), N.attributes, ref S[1837]), N.position, ref S[1838]);
{ double i_1068 = 0d;
for (; (i_1068 < J.N(J.Get(pa_1067, N.count, ref S[1840]))); i_1068++) { { double y_1069 = J.N(J.M(pa_1067, N.getY, ref S[1841], i_1068));
double k_1070 = (1d + ((fbm_25(((J.N(J.M(pa_1067, N.getX, ref S[1842], i_1068)) * 0.4d) + (y_1069 * 0.3d)), (J.N(J.M(pa_1067, N.getZ, ref S[1843], i_1068)) * 0.4d)) - 0.5d) * 0.5d));
_ = J.M(pa_1067, N.setX, ref S[1844], i_1068, (J.N(J.M(pa_1067, N.getX, ref S[1845], i_1068)) * k_1070));
_ = J.M(pa_1067, N.setZ, ref S[1846], i_1068, (J.N(J.M(pa_1067, N.getZ, ref S[1847], i_1068)) * k_1070));
} } }
_ = J.M(J.Get(spire_907, N.geometry, ref S[1848]), N.computeVertexNormals, ref S[1849]);
}
_ = J.M(J.Get(spire_907, N.position, ref S[1850]), N.set, ref S[1851], J.X(HUSH_78, ref S[1852]), (J.Yn(HUSH_78, ref S[1853]) + (spH_906 / 2d)), J.Z(HUSH_78, ref S[1854]));
_ = J.Set(spire_907, N.castShadow, ref S[1855], true);
_ = J.Set(spire_907, N.receiveShadow, ref S[1856], true);
_ = J.M(scene_884, N.add, ref S[1857], spire_907);
_ = J.M(colliders_154, N.push, ref S[1858], J.O(L70, J.X(HUSH_78, ref S[1859]), J.Z(HUSH_78, ref S[1860]), 6d, (J.Yn(HUSH_78, ref S[1861]) + spH_906)));
Val a_908 = P_147((Val)("home"), 0d, (-18.2d), 0d);
Val b_909 = P_147((Val)("main"), 0d, 50.4d, 0d);
_ = J.M(ramps_155, N.push, ref S[1862], J.O(L81, a_908, b_909, 1.9d));
Val bridge_910 = (Val)new Three.Group();
double len_911 = J.N(J.M(a_908, N.distanceTo, ref S[1863], b_909));
double planks_912 = Math.Floor((len_911 / 0.62d));
Val wood_913 = M_shaders.patchLit_16((Val)new Three.MeshLambertMaterial(J.O(L80, 10120002d)));
Val woodD_914 = M_shaders.patchLit_16((Val)new Three.MeshLambertMaterial(J.O(L80, 7293486d)));
Val plankGeo_915 = (Val)new Three.BoxGeometry(3.4d, 0.16d, 0.5d);
Val pm_916 = (Val)new Three.InstancedMesh(plankGeo_915, wood_913, planks_912);
Val dir_917 = J.M(J.M(J.M(b_909, N.clone, ref S[1864]), N.sub, ref S[1865], a_908), N.normalize, ref S[1866]);
Val q_918 = J.M((Val)new Three.Quaternion(), N.setFromUnitVectors, ref S[1867], (Val)new Three.Vector3(0d, 0d, 1d), dir_917);
{ double i_1071 = 0d;
for (; (i_1071 < planks_912); i_1071++) { { double t_1072 = ((i_1071 + 0.5d) / planks_912);
double sag_1073 = (Lib.Sin((t_1072 * Math.PI)) * 0d);
Val p_1074 = J.M(J.M(a_908, N.clone, ref S[1868]), N.lerp, ref S[1869], b_909, t_1072);
_ = J.Set(p_1074, N.y, ref S[1871], (J.Yn(p_1074, ref S[1870]) + ((-0.08d) - sag_1073)));
_ = J.M(pm_916, N.setMatrixAt, ref S[1872], i_1071, J.M((Val)new Three.Matrix4(), N.compose, ref S[1873], p_1074, J.M(J.M((Val)new Three.Quaternion(), N.copy, ref S[1874], q_918), N.multiply, ref S[1875], J.M((Val)new Three.Quaternion(), N.setFromAxisAngle, ref S[1876], (Val)new Three.Vector3(0d, 1d, 0d), ((J.N(J.C(R_887)) - 0.5d) * 0.08d))), (Val)new Three.Vector3(1d, 1d, 1d)));
} } }
_ = J.Set(pm_916, N.castShadow, ref S[1877], true);
_ = J.Set(pm_916, N.receiveShadow, ref S[1878], true);
_ = J.M(bridge_910, N.add, ref S[1879], pm_916);
Val side_919 = J.M(J.M((Val)new Three.Vector3(), N.crossVectors, ref S[1880], dir_917, (Val)new Three.Vector3(0d, 1d, 0d)), N.normalize, ref S[1881]);
{ Arr t97 = (kept348 ??= J.It(J.A((-1d), 1d))); for (int it97 = 0; it97 < t97.n; it97++) { Val sgn_1075 = t97.a[it97];
{ double posts_1076 = 7d;
{ double i_1078 = 0d;
for (; (i_1078 <= posts_1076); i_1078++) { { Val p_1079 = J.M(J.M(J.M(a_908, N.clone, ref S[1882]), N.lerp, ref S[1883], b_909, (i_1078 / posts_1076)), N.addScaledVector, ref S[1884], side_919, (J.N(sgn_1075) * 1.75d));
Val post_1080 = (Val)new Three.Mesh((Val)new Three.CylinderGeometry(0.11d, 0.13d, 1.5d, 6d), woodD_914);
_ = J.M(J.Get(post_1080, N.position, ref S[1885]), N.copy, ref S[1886], p_1079);
_ = J.Set(J.Tmp(out Val t98, J.Get(post_1080, N.position, ref S[1887])), N.y, ref S[1889], (J.Yn(t98, ref S[1888]) + 0.6d));
_ = J.Set(post_1080, N.castShadow, ref S[1890], true);
_ = J.M(bridge_910, N.add, ref S[1891], post_1080);
if (((i_1078 % 2d) == 0d)) { Val lamp_1081 = (Val)new Three.Mesh((Val)new Three.BoxGeometry(0.26d, 0.32d, 0.26d), (Val)new Three.MeshBasicMaterial(J.O(L80, 16765562d)));
_ = J.M(J.Get(lamp_1081, N.position, ref S[1892]), N.copy, ref S[1893], p_1079);
_ = J.Set(J.Tmp(out Val t99, J.Get(lamp_1081, N.position, ref S[1894])), N.y, ref S[1896], (J.Yn(t99, ref S[1895]) + 1.55d));
_ = J.M(bridge_910, N.add, ref S[1897], lamp_1081);
Val gl_1082 = M_fx.glowSprite_24((Val)(16756816d), 2.2d, 0.85d);
_ = J.M(J.Get(gl_1082, N.position, ref S[1898]), N.copy, ref S[1899], J.Get(lamp_1081, N.position, ref S[1900]));
_ = J.M(bridge_910, N.add, ref S[1901], gl_1082);
}
} } }
Val rope_1077 = (Val)new Three.Mesh((Val)new Three.CylinderGeometry(0.05d, 0.05d, len_911, 5d), woodD_914);
_ = J.M(J.M(J.M(J.Get(rope_1077, N.position, ref S[1902]), N.copy, ref S[1903], a_908), N.lerp, ref S[1904], b_909, 0.5d), N.addScaledVector, ref S[1905], side_919, (J.N(sgn_1075) * 1.75d));
_ = J.Set(J.Tmp(out Val t100, J.Get(rope_1077, N.position, ref S[1906])), N.y, ref S[1908], (J.Yn(t100, ref S[1907]) + 1.2d));
_ = J.M(J.Get(rope_1077, N.quaternion, ref S[1909]), N.setFromUnitVectors, ref S[1910], (Val)new Three.Vector3(0d, 1d, 0d), dir_917);
_ = J.M(bridge_910, N.add, ref S[1911], rope_1077);
} } }
_ = J.M(scene_884, N.add, ref S[1912], bridge_910);
{ Val gate_1083 = (Val)new Three.Group();
Val stoneG_1084 = M_shaders.patchLit_16((Val)new Three.MeshLambertMaterial(J.O(L83, 9078160d, true)));
Val at_1085 = J.M(J.M(b_909, N.clone, ref S[1913]), N.addScaledVector, ref S[1914], dir_917, (-1.2d));
_ = J.M(J.Get(gate_1083, N.position, ref S[1915]), N.copy, ref S[1916], at_1085);
_ = J.M(J.Get(gate_1083, N.quaternion, ref S[1917]), N.copy, ref S[1918], q_918);
{ Arr t101 = (kept349 ??= J.It(J.A((-1d), 1d))); for (int it101 = 0; it101 < t101.n; it101++) { Val sg_1088 = t101.a[it101];
{ Val pil_1089 = (Val)new Three.Mesh((Val)new Three.BoxGeometry(0.9d, 5.6d, 0.9d), stoneG_1084);
_ = J.M(J.Get(pil_1089, N.position, ref S[1919]), N.set, ref S[1920], (J.N(sg_1088) * 2.75d), 2.5d, 0d);
_ = J.Set(pil_1089, N.castShadow, ref S[1921], true);
_ = J.M(gate_1083, N.add, ref S[1922], pil_1089);
Val cap_1090 = (Val)new Three.Mesh((Val)new Three.BoxGeometry(1.2d, 0.4d, 1.2d), stoneG_1084);
_ = J.M(J.Get(cap_1090, N.position, ref S[1923]), N.set, ref S[1924], (J.N(sg_1088) * 2.75d), 5.45d, 0d);
_ = J.M(gate_1083, N.add, ref S[1925], cap_1090);
} } }
Val lintel_1086 = (Val)new Three.Mesh((Val)new Three.BoxGeometry(7d, 0.8d, 1.1d), stoneG_1084);
_ = J.Set(J.Get(lintel_1086, N.position, ref S[1927]), N.y, ref S[1928], 5.9d);
_ = J.Set(lintel_1086, N.castShadow, ref S[1929], true);
_ = J.M(gate_1083, N.add, ref S[1930], lintel_1086);
Val veil_1087 = (Val)new Three.Mesh((Val)new Three.PlaneGeometry(4.7d, 5.6d), (Val)new Three.ShaderMaterial(J.O(L84, true, false, Three.DoubleSide, Three.AdditiveBlending, false, J.O(L85, J.Get(M_shaders.U_3, N.uTime, ref S[1931])), "varying vec2 vUv; void main(){ vUv = uv; gl_Position = projectionMatrix * modelViewMatrix * vec4(position, 1.0); }", "uniform float uTime; varying vec2 vUv;\n        float n(vec2 p){ return sin(p.x * 3.1 + uTime * 0.7) * sin(p.y * 2.3 - uTime * 0.5) + sin((p.x + p.y) * 4.7 + uTime * 0.9) * 0.5; }\n        void main(){ float edge = smoothstep(0.0, 0.18, vUv.x) * smoothstep(1.0, 0.82, vUv.x) * smoothstep(0.0, 0.1, vUv.y) * smoothstep(1.0, 0.75, vUv.y);\n          float m = 0.45 + 0.3 * n(vUv * 3.0) + 0.15 * n(vUv * 7.0 + 3.0); gl_FragColor = vec4(mix(vec3(0.55, 0.65, 0.85), vec3(1.0, 0.92, 0.8), vUv.y) * m * edge * 1.4, 1.0); }")));
_ = J.Set(J.Get(veil_1087, N.position, ref S[1933]), N.y, ref S[1934], 2.75d);
_ = J.Set(veil_1087, N.renderOrder, ref S[1935], 17d);
_ = J.M(gate_1083, N.add, ref S[1936], veil_1087);
_ = J.Set(J.Get(gate_1083, N.userData, ref S[1938]), N.global, ref S[1939], true);
_ = J.M(scene_884, N.add, ref S[1940], gate_1083);
_ = J.Set(world_169, N.veil, ref S[1941], gate_1083);
}
lh_920 = (Val)new Three.Group();
Val lp_921 = P_147((Val)("home"), (-6d), (-3d), (-0.3d));
_ = J.M(J.Get(lh_920, N.position, ref S[1942]), N.copy, ref S[1943], lp_921);
Val white_922 = M_shaders.patchLit_16((Val)new Three.MeshLambertMaterial(J.O(L80, 15985369d)));
Val red_923 = M_shaders.patchLit_16((Val)new Three.MeshLambertMaterial(J.O(L80, 13129021d)));
Val stone_924 = M_shaders.patchLit_16((Val)new Three.MeshLambertMaterial(J.O(L80, 9078160d)));
Val roofM_925 = M_shaders.patchLit_16((Val)new Three.MeshLambertMaterial(J.O(L80, 3360878d)));
Val add_926(Val geo_1091, Val mat_1092, double y_1093, bool sh_1094) { Val m_1095 = (Val)new Three.Mesh(geo_1091, mat_1092);
_ = J.Set(J.Get(m_1095, N.position, ref S[1945]), N.y, ref S[1946], y_1093);
_ = J.Set(m_1095, N.castShadow, ref S[1947], sh_1094);
_ = J.Set(m_1095, N.receiveShadow, ref S[1948], true);
_ = J.M(lh_920, N.add, ref S[1949], m_1095);
return m_1095;
}
_ = add_926((Val)new Three.CylinderGeometry(3.3d, 3.7d, 1.4d, 14d), stone_924, 0.7d, true);
{ double i_1096 = 0d;
for (; (i_1096 < 5d); i_1096++) { { double r0_1097 = (2.9d - (i_1096 * 0.22d));
double r1_1098 = (r0_1097 - 0.22d);
_ = add_926((Val)new Three.CylinderGeometry(r1_1098, r0_1097, 2.6d, 14d), (J.T((i_1096 % 2d)) ? red_923 : white_922), (2.7d + (i_1096 * 2.6d)), true);
} } }
_ = add_926((Val)new Three.CylinderGeometry(2.7d, 2.2d, 0.4d, 14d), stone_924, 14.6d, true);
Val lampMat_927 = (Val)new Three.MeshBasicMaterial(J.O(L80, 3752540d));
_ = J.Set(world_169, N.lampMat, ref S[1950], lampMat_927);
_ = add_926((Val)new Three.CylinderGeometry(1.5d, 1.5d, 2.2d, 10d), lampMat_927, 15.9d, false);
_ = add_926((Val)new Three.ConeGeometry(2.3d, 2.2d, 10d), roofM_925, 18.1d, true);
Val door_928 = add_926((Val)new Three.BoxGeometry(1.3d, 2.3d, 0.3d), M_shaders.patchLit_16((Val)new Three.MeshLambertMaterial(J.O(L80, 5978662d))), 2.2d, true);
_ = J.M(J.Get(door_928, N.position, ref S[1951]), N.set, ref S[1952], (Lib.Sin(0.9d) * 3.05d), 2.2d, (Lib.Cos(0.9d) * 3.05d));
_ = J.Set(J.Get(door_928, N.rotation, ref S[1954]), N.y, ref S[1955], 0.9d);
Val beamMat_929 = (Val)new Three.MeshBasicMaterial(J.O(L86, 16769696d, true, 0.16d, Three.AdditiveBlending, false, Three.DoubleSide, false));
Val beams_930 = (Val)new Three.Group();
_ = J.Set(J.Get(beams_930, N.position, ref S[1957]), N.y, ref S[1958], 15.9d);
_ = J.Set(beams_930, N.visible, ref S[1959], false);
{ Arr t108 = (kept350 ??= J.It(J.A((-1d), 1d))); for (int it108 = 0; it108 < t108.n; it108++) { Val sgn_1099 = t108.a[it108];
{ Val c_1100 = (Val)new Three.Mesh((Val)new Three.ConeGeometry(7d, 90d, 16d, 1d, true), beamMat_929);
_ = J.Set(J.Get(c_1100, N.rotation, ref S[1961]), N.z, ref S[1962], ((J.N(sgn_1099) * Math.PI) / 2d));
_ = J.Set(J.Get(c_1100, N.position, ref S[1964]), N.x, ref S[1965], (J.N(sgn_1099) * 45d));
_ = J.M(beams_930, N.add, ref S[1966], c_1100);
} } }
_ = J.M(lh_920, N.add, ref S[1967], beams_930);
_ = J.Set(world_169, N.beams, ref S[1968], beams_930);
_ = J.Set(world_169, N.lighthouse, ref S[1969], lh_920);
_ = J.M(scene_884, N.add, ref S[1970], lh_920);
_ = J.M(colliders_154, N.push, ref S[1971], J.O(L70, J.X(lp_921, ref S[1972]), J.Z(lp_921, ref S[1973]), 3.9d, 30d));
Val prop_931(string name_1101, string id_1102, double lx_1103, double lz_1104, double s_1105, double ry_1106, double cr_1107) { Val p_1108 = P_147((Val)(id_1102), lx_1103, lz_1104, (-0.05d));
Val o_1109 = placeModel_167(scene_884, J.GetK(assets_885, name_1101), p_1108, s_1105, ry_1106, true);
if (J.T(cr_1107)) { _ = J.M(colliders_154, N.push, ref S[1974], J.O(L70, J.X(p_1108, ref S[1975]), J.Z(p_1108, ref S[1976]), cr_1107, (J.Yn(p_1108, ref S[1977]) + 6d)));
}
return o_1109;
}
_ = prop_931("barrel", "home", 0.9d, (-8.4d), 5d, 0d, 0.7d);
_ = prop_931("crate_A_big", "home", 2.2d, (-9.2d), 5d, 0.4d, 0.9d);
_ = prop_931("sack", "home", 1.2d, (-9.9d), 5d, 1d, 0d);
_ = prop_931("flag_blue", "home", (-1.5d), (-16d), 6d, 0d, 0d);
_ = prop_931("building_home_A_blue", "main", 15d, 27d, 7.5d, (-2.2d), 3.4d);
_ = prop_931("building_home_B_blue", "main", 22d, 22d, 7.5d, 2.6d, 3.4d);
_ = prop_931("building_well_blue", "main", 13d, 19d, 6d, 0d, 1.6d);
_ = prop_931("building_destroyed", "main", 23d, 31d, 7d, 1.1d, 3d);
_ = prop_931("wheelbarrow", "main", 10d, 24d, 5d, 2d, 0d);
_ = prop_931("crate_A_big", "main", 18d, 22d, 5d, 0.3d, 0.9d);
_ = prop_931("barrel", "main", 19.5d, 23d, 5d, 0d, 0.7d);
wm_932 = prop_931("building_windmill_blue", "main", (-14d), 30d, 9d, 0.5d, 3.2d);
_ = J.Set(world_169, N.windmill, ref S[1978], wm_932);
_ = J.Set(J.Get(wm_932, N.userData, ref S[1980]), N.blades, ref S[1981], J.A());
_ = J.M(wm_932, N.traverse, ref S[1982], J.F1((_205, o_1110) => { if (J.T(J.M(Lib.Regex("fan", "i"), N.test, ref S[1983], J.Get(o_1110, N.name, ref S[1984])))) { _ = J.M(J.Get(J.Get(wm_932, N.userData, ref S[1985]), N.blades, ref S[1986]), N.push, ref S[1987], o_1110);
}
return default(Val);
}));
{ double i_1111 = 0d;
for (; (i_1111 < 16d); i_1111++) { { Val c_1112 = J.M(J.GetK(assets_885, (J.T((i_1111 % 2d)) ? "cloud_big" : "cloud_small")), N.clone, ref S[1988], true);
_ = J.M(c_1112, N.traverse, ref S[1989], J.F1((_206, o_1115) => { if (J.T(J.Get(o_1115, N.isMesh, ref S[1990]))) { _ = J.Set(o_1115, N.material, ref S[1991], M_shaders.patchLit_16((Val)new Three.MeshLambertMaterial(J.O(L87, 16777215d, 5593702d))));
}
return default(Val);
}));
double a_1113 = (J.N(J.C(R_887)) * 6.28d);
double d_1114 = (180d + (J.N(J.C(R_887)) * 280d));
_ = J.M(J.Get(c_1112, N.position, ref S[1992]), N.set, ref S[1993], (Lib.Cos(a_1113) * d_1114), (8d + (J.N(J.C(R_887)) * 70d)), ((-60d) + (Lib.Sin(a_1113) * d_1114)));
_ = J.M(J.Get(c_1112, N.scale, ref S[1994]), N.setScalar, ref S[1995], (16d + (J.N(J.C(R_887)) * 22d)));
_ = J.Set(J.Get(c_1112, N.rotation, ref S[1997]), N.y, ref S[1998], (J.N(J.C(R_887)) * 6d));
_ = J.Set(J.Get(c_1112, N.userData, ref S[2000]), N.speed, ref S[2001], (0.4d + (J.N(J.C(R_887)) * 0.8d)));
_ = J.M(scene_884, N.add, ref S[2002], c_1112);
_ = J.M(J.Get(world_169, N.decoClouds, ref S[2003]), N.push, ref S[2004], c_1112);
} } }
return default(Val);
}
public static Val updateWorld_178(double dt_1116, double t_1117, Val pos_1118) { { Arr t114 = J.It(J.Get(world_169, N.decoClouds, ref S[2005])); for (int it114 = 0; it114 < t114.n; it114++) { Val c_1119 = t114.a[it114];
{ _ = J.Set(J.Tmp(out Val t115, J.Get(c_1119, N.position, ref S[2006])), N.x, ref S[2010], (J.Xn(t115, ref S[2007]) + (J.Gn(J.Get(c_1119, N.userData, ref S[2008]), N.speed, ref S[2009]) * dt_1116)));
if ((J.Xn(J.Get(c_1119, N.position, ref S[2013]), ref S[2014]) > 400d)) { _ = J.Set(J.Get(c_1119, N.position, ref S[2016]), N.x, ref S[2017], (-400d));
}
if (((double)(J.I(J.N((J.T(out Val t117, J.Get(world_169, N.tick, ref S[2018])) ? t117 : (Val)(0d)))) & J.I(15d)) == 0d)) { _ = J.Set(c_1119, N.visible, ref S[2036], !J.T(J.M(ISLANDS_128, N.some, ref S[2019], J.F1((_208, isl_1120) => (Val)((Lib.Hypot((J.Xn(J.Get(c_1119, N.position, ref S[2028]), ref S[2029]) - J.Gn(isl_1120, N.cx, ref S[2030])), (J.Zn(J.Get(c_1119, N.position, ref S[2031]), ref S[2032]) - J.N(J.Get(isl_1120, N.cz, ref S[2033])))) < ((J.N(J.Get(isl_1120, N.R, ref S[2034])) * J.N((J.T(out Val t119, J.Get(isl_1120, N.S, ref S[2035])) ? t119 : (Val)(1d)))) + 55d)))))));
}
} } }
if (((double)(J.I(J.N(J.Set(world_169, N.tick, ref S[2038], J.Add((J.T(out Val t120, J.Get(world_169, N.tick, ref S[2037])) ? t120 : (Val)(0d)), (Val)(1d))))) & J.I(63d)) == 0d)) { _ = mowFar_176(pos_1118);
}
{ Arr t121 = J.It(J.Get(world_169, N.grassMeshes, ref S[2039])); for (int it121 = 0; it121 < t121.n; it121++) { Val gm_1121 = t121.a[it121];
{ _ = J.Set(gm_1121, N.visible, ref S[2056], (Lib.Hypot((J.Xn(pos_1118, ref S[2048]) - J.Xn(J.Get(gm_1121, N.userData, ref S[2049]), ref S[2050])), (J.Zn(pos_1118, ref S[2051]) - J.Zn(J.Get(gm_1121, N.userData, ref S[2052]), ref S[2053]))) < J.N(J.Add(J.Get(J.Get(gm_1121, N.userData, ref S[2054]), N.R, ref S[2055]), (Val)(120d)))));
if (J.T(J.Get(gm_1121, N.visible, ref S[2057]))) { _ = M_shaders.thinGrass_34(gm_1121, pos_1118);
}
} } }
if (((double)(J.I(J.N(J.Get(world_169, N.tick, ref S[2058]))) & J.I(7d)) == 0d)) { _ = M_flora.thinTrees_23(pos_1118);
}
_ = J.Set(J.Get(world_169, N.lake, ref S[2062]), N.visible, ref S[2063], (J.N(J.Get(LAKE_86, N.level, ref S[2061])) > (-8d)));
_ = J.Set(J.Get(J.Get(world_169, N.lake, ref S[2068]), N.position, ref S[2069]), N.y, ref S[2070], J.Add(J.Y(MIST_77, ref S[2066]), J.Get(LAKE_86, N.level, ref S[2067])));
if (J.T(J.Get(J.Get(world_169, N.beams, ref S[2071]), N.visible, ref S[2072]))) { if (J.T(J.Get(world_169, N.beamLock, ref S[2073]))) { _ = J.Set(J.Tmp(out Val t124, J.Get(J.Get(world_169, N.beams, ref S[2074]), N.rotation, ref S[2075])), N.y, ref S[2083], (J.Yn(t124, ref S[2076]) + (Lib.Atan2(Lib.Sin((-J.Yn(J.Get(J.Get(world_169, N.beams, ref S[2077]), N.rotation, ref S[2078]), ref S[2079]))), Lib.Cos((-J.Yn(J.Get(J.Get(world_169, N.beams, ref S[2080]), N.rotation, ref S[2081]), ref S[2082])))) * Lib.Min(1d, dt_1116))));
} else { _ = J.Set(J.Tmp(out Val t125, J.Get(J.Get(world_169, N.beams, ref S[2084]), N.rotation, ref S[2085])), N.y, ref S[2087], (J.Yn(t125, ref S[2086]) + (dt_1116 * 0.5d)));
}
}
return default(Val);
}
}
}
