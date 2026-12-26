// Written by unity/tools/translate from src/world.js. Do not edit: change the browser game and run the tool again.
#pragma warning disable
using System;
using Unity.IL2CPP.CompilerServices;

namespace Wisp.Js {
[Il2CppSetOption(Option.NullChecks, false), Il2CppSetOption(Option.ArrayBoundsChecks, false)]
public static class M_world {
static readonly Site[] S = new Site[1982];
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
static readonly Lit L39 = new Lit(N.id, N.cx, N.cy, N.cz, N.R, N.depth, N.seed, N.wob, N.grass, N.h, N.paths);
static readonly Lit L40 = new Lit(N.id, N.S, N.cx, N.cy, N.cz, N.R, N.depth, N.seed, N.wob, N.grass, N.h, N.paths);
static readonly Lit L41 = new Lit(N.id, N.S, N.cx, N.cy, N.cz, N.R, N.depth, N.seed, N.wob, N.grass, N.pal, N.h, N.paths);
static readonly Lit L42 = new Lit(N.id, N.S, N.cx, N.cy, N.cz, N.R, N.depth, N.seed, N.wob, N.grass, N.turf, N.pal, N.h, N.paths);
static readonly Lit L43 = new Lit(N.id, N.cx, N.cy, N.cz, N.R, N.depth, N.seed, N.wob, N.grass, N.pal, N.h, N.paths);
static readonly Lit L44 = new Lit(N.id, N.S, N.cx, N.cy, N.cz, N.R, N.depth, N.seed, N.wob, N.grass, N.noBlades, N.pal, N.h, N.paths);
static readonly Lit L45 = new Lit(N.id, N.cx, N.cy, N.cz, N.R, N.depth, N.seed, N.wob, N.grass, N.noBlades, N.pal, N.h, N.paths);
static readonly Lit L46 = new Lit(N.length);
static readonly Lit L47 = new Lit(N.id, N.S, N.cx, N.cy, N.cz, N.R, N.depth, N.seed, N.wob, N.grass, N.pal, N.h, N.wet, N.paths);
static readonly Lit L48 = new Lit(N.id, N.cx, N.cy, N.cz, N.R, N.depth, N.seed, N.wob, N.grass, N.pal, N.h, N.wet, N.paths);
static readonly Lit L49 = new Lit(N.id, N.S, N.cx, N.cy, N.cz, N.R, N.depth, N.seed, N.wob, N.grass, N.pal, N.lakeR, N.h, N.paths);
static readonly Lit L50 = new Lit(N.id, N.cx, N.cy, N.cz, N.R, N.depth, N.seed, N.wob, N.grass, N.sparse, N.fine, N.h, N.paths);
static readonly Lit L51 = new Lit(N.id, N.cx, N.cy, N.cz, N.R, N.depth, N.seed, N.wob, N.grass, N.sparse, N.h, N.paths);
static readonly Lit L52 = new Lit(N.from, N.to, N.islets);
static readonly Lit L53 = new Lit(N.grass, N.pal);
static readonly Lit L54 = new Lit(N.reed, N.wick, N.gliss, N.glissW, N.glight, N.mum, N.mumW, N.mplay, N.sspin, N.span, N.spanN, N.spanP, N.spanW, N.shoak, N.sway, N.swayN, N.swayW, N.swayP, N.skiln, N.slip, N.slipN, N.slipS, N.slipW, N.lode, N.lodeN, N.lstar, N.tround, N.trun, N.trunN, N.trunW, N.wool, N.woolW, N.wbarn, N.weir, N.weirN, N.weirW, N.wstair, N.tind, N.tindN, N.tindW, N.tgran, N.year, N.yearW, N.yalm, N.ring, N.ringW, N.rgyre, N.roll, N.rollW, N.rmill, N.tee, N.teeW, N.tscale, N.bbell, N.bub, N.bubW, N.cspore, N.cap, N.capW, N.echo, N.pkal, N.prism, N.prismW, N.stower, N.dpyr, N.bkeep, N.tgrotto, N.rvault, N.cforge, N.ctower, N.storm, N.stormW, N.spire, N.dune, N.moon, N.moonN, N.moonW, N.moonE, N.bloom, N.sun, N.keep, N.tide, N.clock, N.clockisle, N.rime, N.cinder, N.cspout, N.craft, N.chollow, N.home, N.main, N.perch, N.step1, N.step2, N.crown, N.mist, N.ledge, N.hush, N.h1, N.h2, N.h3, N.h4, N.arena, N.gale, N.gc1, N.gc2, N.gc3, N.dusk);
static readonly Lit L55 = new Lit(N.home, N.main, N.mist, N.reed, N.wick, N.gale, N.dusk, N.hush);
static readonly Lit L56 = new Lit(N.broad, N.pine, N.every);
static readonly Lit L57 = new Lit(N.dune, N.bub, N.rime, N.gliss, N.cinder, N.prism, N.sun, N.tide, N.moon);
static readonly Lit L58 = new Lit(N.windmill, N.lighthouse, N.water, N.grassMeshes, N.decoClouds);
static readonly Lit L59 = new Lit(N.y, N.r, N.g, N.b, N.grow);
static readonly Lit L60 = new Lit(N.y, N.id, N.region);
static readonly Lit L61 = new Lit(N.color, N.grow);
static readonly Lit L62 = new Lit(N.NR, N.NS, N.y, N.col, N.grow);
static readonly Lit L63 = new Lit(N.vertexColors);
static readonly Lit L64 = new Lit(N.vertexColors, N.flatShading);
static readonly Lit L65 = new Lit(N.x, N.z, N.r, N.top);
static readonly Lit L66 = new Lit(N.x, N.z, N.R, N.isle, N.thin);
static readonly Lit L67 = new Lit(N.isl, N.grp, N.w, N.done);
static readonly Lit L68 = new Lit(N.id, N.cx, N.cy, N.cz, N.R, N.depth, N.seed, N.wob, N.grass, N.paths, N.h);
static readonly Lit L69 = new Lit(N.a, N.b, N.rocks);
static readonly Lit L70 = new Lit(N.x, N.z, N.r, N.top, N.cr);
static readonly Lit L71 = new Lit(N.x, N.z, N.r, N.top, N.cr, N.ctop);
static readonly Lit L72 = new Lit(N.isl, N.S, N.w, N.R, N.n, N.count, N.blades);
static readonly Lit L73 = new Lit(N.p, N.lv, N.c);
static readonly Lit L74 = new Lit(N.emissive, N.vertexColors, N.side);
static readonly Lit L75 = new Lit(N.color);
static readonly Lit L76 = new Lit(N.a, N.b, N.w);
static readonly Lit L77 = new Lit(N.pos, N.@out);
static readonly Lit L78 = new Lit(N.color, N.flatShading);
static readonly Lit L79 = new Lit(N.transparent, N.depthWrite, N.side, N.blending, N.fog, N.uniforms, N.vertexShader, N.fragmentShader);
static readonly Lit L80 = new Lit(N.uTime);
static readonly Lit L81 = new Lit(N.color, N.transparent, N.opacity, N.blending, N.depthWrite, N.side, N.fog);
static readonly Lit L82 = new Lit(N.color, N.emissive);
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
public static Val ISLANDS_121;
public static Val ROADS_122;
public static Val byId_123;
public static Val REGION_124;
public static Val LEVELS_126;
public static double CELL_133;
public static Val NONE_134;
public static Val near_135;
public static Val LANES_144;
public static Val colliders_146;
public static Val ramps_147;
public static Val PAL_150;
public static Val tmpC_152;
public static Val FOREST_154;
public static Val GROUND_OF_155;
public static Val FULL_156;
public static Val world_161;
public static Val FA_162;
static Arr kept274;
static Arr kept275;
static Arr kept276;
static Arr kept277;
static Arr kept278;
static Arr kept279;
static Arr kept280;
static Arr kept281;
static Arr kept282;
static Arr kept283;
static Arr kept284;
static Arr kept285;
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
static Val regionAt_129_c; public static Val regionAt_129_v { get { if (!J.NN(regionAt_129_c)) regionAt_129_c = J.F3((_, a0, a1, a2) => regionAt_129(J.N(a0), J.N(a1), a2)); return regionAt_129_c; } }
static Val groundAt_137_c; public static Val groundAt_137_v { get { if (!J.NN(groundAt_137_c)) groundAt_137_c = J.F3((_, a0, a1, a2) => groundAt_137(J.N(a0), J.N(a1), (J.Def(a2) ? J.N(a2) : 1000000000d))); return groundAt_137_c; } }
static Val P_139_c; public static Val P_139_v { get { if (!J.NN(P_139_c)) P_139_c = J.F4((_, a0, a1, a2, a3) => P_139(a0, J.N(a1), J.N(a2), (J.Def(a3) ? J.N(a3) : 0d))); return P_139_c; } }
static Val worldKey_164_c; public static Val worldKey_164_v { get { if (!J.NN(worldKey_164_c)) worldKey_164_c = J.F1((_, a0) => worldKey_164(a0)); return worldKey_164_c; } }
internal static bool begun;
// As before the first start: nothing of the last one is held on to.
public static void Again() { begun = false; HX_20 = default(Val); HZ_21 = default(Val); HV_22 = default(Val); SC_28 = default(double); MAIN_29 = default(Val); CINDER_30 = default(Val); CSPOUT_31 = default(Val); CRAFT_32 = default(Val); CHOLLOW_33 = default(Val); CINDER_ISLES_34 = default(Val); RIME_35 = default(Val); CLOCK_36 = default(Val); BLOOM_38 = default(Val); BMESAS_39 = default(Val); MOON_40 = default(Val); MOON_ISLETS_41 = default(Val); SPIRE_42 = default(Val); DUNE_43 = default(Val); DPITS_44 = default(Val); STORM_45 = default(Val); ROLL_46 = default(Val); RING_47 = default(Val); YEAR_48 = default(Val); TIND_49 = default(Val); WOOL_50 = default(Val); TRUN_51 = default(Val); LODE_52 = default(Val); SWAY_53 = default(Val); GLISS_54 = default(Val); MUM_55 = default(Val); SPAN_56 = default(Val); SLIP_57 = default(Val); WEIR_58 = default(Val); TEE_59 = default(Val); BUB_60 = default(Val); CAP_61 = default(Val); ECHO_62 = default(Val); PRISM_63 = default(Val); SOLO_64 = default(Val); SUN_65 = default(Val); SCOURTS_66 = default(Val); TIDE_67 = default(Val); TSHRINES_68 = default(Val); TBARS_69 = default(Val); TSEA_70 = default(Val); CTOWERS_71 = default(Val); CPIVOT_72 = default(Val); RLAKE_73 = default(Val); RMESA_74 = default(Val); RSPIRE_75 = default(Val); MIST_76 = default(Val); HUSH_77 = default(Val); GALE_78 = default(Val); DUSK_79 = default(Val); CRESTS_80 = default(Val); HUSH_TIERS_81 = default(Val); ARENA_R_82 = default(double); ARENA_Y_83 = default(double); POND_84 = default(Val); LAKE_85 = default(Val); WATERS_86 = default(Val); YR_87 = default(Val); TF_90 = default(Val); WF_91 = default(Val); WO_92 = default(Val); TR_94 = default(Val); LD_95 = default(Val); SD_97 = default(Val); MF_99 = default(Val); MUM_BARE_100 = default(Val); GL_103 = default(Val); glissRects_104 = default(Val); SP_109 = default(Val); SW_111 = default(Val); WICK_116 = default(Val); REED_119 = default(Val); ISLANDS_121 = default(Val); ROADS_122 = default(Val); byId_123 = default(Val); REGION_124 = default(Val); LEVELS_126 = default(Val); CELL_133 = default(double); NONE_134 = default(Val); near_135 = default(Val); LANES_144 = default(Val); colliders_146 = default(Val); ramps_147 = default(Val); PAL_150 = default(Val); tmpC_152 = default(Val); FOREST_154 = default(Val); GROUND_OF_155 = default(Val); FULL_156 = default(Val); world_161 = default(Val); FA_162 = default(Val); }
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
WICK_116 = J.O(L37, 4d, 12d, (-385d), 104d, J.O(L1, (-52d), (-46d)), J.O(L12, 58d, (-40d), 17d, 17d), J.O(L1, 0d, (-4d)), J.O(L1, 0d, 78d), J.O(L1, 46d, 22d), "main", J.A(J.A((-52d), 26d, 26d, 17d, 0.3d), J.A(30d, 56d, 21d, 12d, (-0.4d)), J.A((-20d), 62d, 13d, 9d, 0.2d)), J.A(J.A(8d, 40d), J.A(44d, 38d), J.A(78d, 16d), J.A(84d, (-18d)), J.A(44d, (-70d)), J.A(8d, (-82d)), J.A((-28d), (-76d)), J.A((-78d), (-34d)), J.A((-86d), 6d), J.A((-76d), 44d), J.A((-34d), 50d)));
REED_119 = J.O(L38, 500d, 0d, 20d, 152d, J.O(L12, (-114d), 0d, 27d, 2.6d), J.O(L12, 74d, (-74d), 13d, 8d), J.O(L12, 56d, 64d, 5.2d, 25d), J.A(J.A((-22d), (-60d), 10d, 2.4d), J.A(8d, 40d, 11d, 2.8d), J.A(106d, 4d, 11d, 4.5d), J.A((-46d), 90d, 10d, 2.2d), J.A((-72d), (-92d), 9d, 3d), J.A(18d, (-116d), 9d, 2.6d), J.A(112d, 74d, 8d, 2.2d), J.A(56d, 64d, 9d, 1.4d), J.A(16d, 116d, 8d, 2d)));
ISLANDS_121 = (Val)J.A0().Add(J.O(L39, "home", 0d, 0d, 0d, 19d, 16d, 1d, 0.07d, 1d, J.F2((_2, x_363, z_364) => (Val)((((fbm_25(((J.N(x_363) * 0.09d) + 3d), (J.N(z_364) * 0.09d)) - 0.5d) * 0.9d) + (1.5d * g_26(J.N(J.Add(x_363, (Val)(6d))), J.N(J.Add(z_364, (Val)(3d))), 5d))))), J.A(J.A(J.A(4d, 9d), J.A(1d, 2d), J.A(0d, (-8d)), J.A(0d, (-19d))), J.A(J.A(1d, 2d), J.A((-4d), (-1d)))))).Add(J.O(L39, "keep", 5d, 0.1d, 25d, 8.5d, 9d, 5d, 0.06d, 1d, J.F2((_3, x_365, z_366) => (Val)((0.3d * g_26(J.N(x_365), J.N(z_366), 5d)))), J.A(J.A(J.A(0d, (-8.5d)), J.A(0d, 0d))))).Add(J.O(L40, "main", SC_28, J.X(MAIN_29, ref S[15]), J.Y(MAIN_29, ref S[16]), J.Z(MAIN_29, ref S[17]), 52d, 34d, 2d, 0.09d, 1d, J.F2((_4, x_367, z_368) => (Val)((((((((fbm_25(((J.N(x_367) * 0.045d) + 10d), ((J.N(z_368) * 0.045d) + 3d)) - 0.5d) * 2.2d) + (13d * g_26(J.N(J.Add(x_367, (Val)(26d))), J.N(J.Add(z_368, (Val)(8d))), 11d))) + (2.4d * sstep_27(13d, 8d, Lib.Hypot(J.N(x_367), J.N(z_368))))) - (3.2d * g_26((J.N(x_367) - 24d), (J.N(z_368) - 12d), 7d))) + (4d * g_26((J.N(x_367) - 22d), J.N(J.Add(z_368, (Val)(30d))), 9d))) + (3d * g_26(J.N(J.Add(x_367, (Val)(4d))), J.N(J.Add(z_368, (Val)(40d))), 10d))))), J.A(J.A(J.A(0d, 52d), J.A(2d, 40d), J.A(5d, 30d), J.A(2d, 16d), J.A(0d, 8d)), J.A(J.A(2d, 16d), J.A((-10d), 10d), J.A((-18d), 2d), J.A((-24d), (-6d))), J.A(J.A(0d, (-8d)), J.A(2d, (-22d)), J.A((-2d), (-36d))), J.A(J.A(4d, (-6d)), J.A(14d, (-18d)), J.A(20d, (-27d))), J.A(J.A(5d, 30d), J.A(13d, 26d))))).Add(J.O(L39, "perch", ((J.Xn(MAIN_29, ref S[18]) - (26d * SC_28)) - 38d), 9d, ((J.Zn(MAIN_29, ref S[19]) - (8d * SC_28)) - 2d), 8d, 9d, 3d, 0.1d, 1d, J.F2((_5, x_369, z_370) => (Val)((((fbm_25((J.N(x_369) * 0.2d), (J.N(z_370) * 0.2d)) - 0.5d) * 0.6d) + (0.8d * g_26(J.N(x_369), J.N(z_370), 3d))))), J.A())).Add(J.O(L39, "step1", ((J.Xn(MAIN_29, ref S[20]) + (30d * SC_28)) + 3d), 8.4d, ((J.Zn(MAIN_29, ref S[21]) + (24d * SC_28)) - 2d), 2.7d, 3.5d, 4d, 0.12d, 0d, J.F0((_6) => (Val)(0d)), J.A())).Add(J.O(L39, "step2", ((J.Xn(MAIN_29, ref S[22]) + (30d * SC_28)) + 7d), 11.1d, ((J.Zn(MAIN_29, ref S[23]) + (24d * SC_28)) - 9d), 2.7d, 3.5d, 5d, 0.12d, 0d, J.F0((_7) => (Val)(0d)), J.A())).Add(J.O(L39, "crown", ((J.Xn(MAIN_29, ref S[24]) + (30d * SC_28)) + 1d), 13.6d, ((J.Zn(MAIN_29, ref S[25]) + (24d * SC_28)) - 16d), 6d, 7d, 6d, 0.1d, 1d, J.F2((_8, x_371, z_372) => (Val)((0.7d * g_26(J.N(x_371), J.N(z_372), 2.5d)))), J.A())).Add(J.O(L40, "mist", SC_28, J.X(MIST_76, ref S[26]), J.Y(MIST_76, ref S[27]), J.Z(MIST_76, ref S[28]), 44d, 30d, 7d, 0.09d, 1d, J.F2((_9, x_373, z_374) => { double d_375 = Lib.Hypot(J.N(x_373), J.N(z_374));
return (Val)(((((((fbm_25(((J.N(x_373) * 0.05d) + 30d), ((J.N(z_374) * 0.05d) + 8d)) - 0.5d) * 2d) - (7.5d * sstep_27(19d, 12d, d_375))) + (8.3d * sstep_27(6.5d, 3.2d, d_375))) + (5d * g_26((J.N(x_373) - 24d), J.N(J.Add(z_374, (Val)(22d))), 8d))) + (3.5d * g_26(J.N(J.Add(x_373, (Val)(20d))), (J.N(z_374) - 26d), 9d))));
}), J.A(J.A(J.A((-44d), 0d), J.A((-32d), 2d), J.A((-24d), 5d)), J.A(J.A((-24d), 5d), J.A((-20d), 17d), J.A((-6d), 26d), J.A(4d, 28d)), J.A(J.A((-24d), 5d), J.A((-22d), (-10d)), J.A((-12d), (-24d)), J.A(0d, (-30d)), J.A(14d, (-27d)))))).Add(J.O(L40, "hush", SC_28, J.X(HUSH_77, ref S[29]), J.Y(HUSH_77, ref S[30]), J.Z(HUSH_77, ref S[31]), 34d, 26d, 9d, 0.08d, 1d, J.F2((_10, x_376, z_377) => (Val)((((fbm_25(((J.N(x_376) * 0.06d) + 50d), ((J.N(z_377) * 0.06d) + 9d)) - 0.5d) * 1.6d) + (1.4d * sstep_27(10d, 5d, Lib.Hypot(J.N(x_376), J.N(z_377))))))), J.A(J.A(J.A((-34d), 0d), J.A((-24d), 0d), J.A((-15d), (-2d)))))).AddAll(J.M(HUSH_TIERS_81, N.map, ref S[32], J.F2((_11, t_378, k_379) => J.O(L39, J.Get(t_378, N.id, ref S[33]), (J.Xn(HUSH_77, ref S[34]) + J.Gn(t_378, N.lx, ref S[35])), (J.Yn(HUSH_77, ref S[36]) + J.Yn(t_378, ref S[37])), (J.Zn(HUSH_77, ref S[38]) + J.Gn(t_378, N.lz, ref S[39])), J.Get(t_378, N.R, ref S[40]), 6d, J.Add((Val)(30d), k_379), 0.09d, 1d, J.F2((_12, x_380, z_381) => (Val)((0.4d * g_26(J.N(x_380), J.N(z_381), 3d)))), J.A())))).Add(J.O(L40, "arena", SC_28, J.X(HUSH_77, ref S[41]), (J.Yn(HUSH_77, ref S[42]) + ARENA_Y_83), J.Z(HUSH_77, ref S[43]), 15d, 9d, 15d, 0.04d, 1d, J.F2((_13, x_382, z_383) => (Val)(((fbm_25((J.N(x_382) * 0.2d), (J.N(z_383) * 0.2d)) - 0.5d) * 0.3d))), J.A())).Add(J.O(L40, "gale", SC_28, J.X(GALE_78, ref S[44]), J.Y(GALE_78, ref S[45]), J.Z(GALE_78, ref S[46]), 40d, 30d, 16d, 0.09d, 1d, J.F2((_14, x_384, z_385) => (Val)(((((fbm_25(((J.N(x_384) * 0.05d) + 70d), ((J.N(z_385) * 0.05d) + 4d)) - 0.5d) * 2.6d) + (4.5d * g_26(J.N(J.Add(x_384, (Val)(24d))), (J.N(z_385) - 14d), 11d))) + (2d * sstep_27(11d, 7d, Lib.Hypot(J.N(x_384), J.N(z_385))))))), J.A(J.A(J.A(40d, 0d), J.A(26d, 0d), J.A(10d, 0d)), J.A(J.A(10d, 0d), J.A((-4d), (-6d)), J.A((-7d), (-9d))), J.A(J.A(10d, 0d), J.A(14d, 9d), J.A(15d, 15d)), J.A(J.A(14d, 9d), J.A(24d, 8d))))).AddAll(J.M(CRESTS_80, N.map, ref S[47], J.F2((_15, c_386, k_387) => J.O(L39, J.Get(c_386, N.id, ref S[48]), (J.Xn(GALE_78, ref S[49]) + J.Gn(c_386, N.lx, ref S[50])), (J.Yn(GALE_78, ref S[51]) + J.Yn(c_386, ref S[52])), (J.Zn(GALE_78, ref S[53]) + J.Gn(c_386, N.lz, ref S[54])), J.Get(c_386, N.R, ref S[55]), 6d, J.Add((Val)(40d), k_387), 0.09d, 1d, J.F2((_16, x_388, z_389) => (Val)((0.4d * g_26(J.N(x_388), J.N(z_389), 3d)))), J.A())))).Add(J.O(L40, "dusk", SC_28, J.X(DUSK_79, ref S[56]), J.Y(DUSK_79, ref S[57]), J.Z(DUSK_79, ref S[58]), 42d, 28d, 17d, 0.09d, 1d, J.F2((_17, x_390, z_391) => (Val)((((fbm_25(((J.N(x_390) * 0.06d) + 90d), ((J.N(z_391) * 0.06d) + 2d)) - 0.5d) * 1.8d) + (2.6d * g_26(J.N(x_390), (J.N(z_391) - 33d), 8d))))), J.A(J.A(J.A(0d, (-42d)), J.A(0d, (-31d)), J.A(0d, (-19d)), J.A(0d, (-6d))), J.A(J.A(0d, (-19d)), J.A((-10d), (-12d)), J.A((-18d), (-9d)), J.A((-26d), (-6d))), J.A(J.A(0d, (-19d)), J.A(9d, (-10d)), J.A(17d, (-4d)), J.A(26d, 2d)), J.A(J.A(0d, (-6d)), J.A((-4d), 14d), J.A(2d, 24d), J.A(0d, 33d))))).Add(J.O(L41, "cinder", SC_28, J.X(CINDER_30, ref S[59]), J.Y(CINDER_30, ref S[60]), J.Z(CINDER_30, ref S[61]), 44d, 34d, 61d, 0.1d, 0d, "cinder", J.F2((_18, x_392, z_393) => (Val)(((((((fbm_25(((J.N(x_392) * 0.06d) + 11d), ((J.N(z_393) * 0.06d) + 5d)) - 0.5d) * 2.4d) + (3d * sstep_27(13d, 6d, Lib.Hypot(J.N(x_392), J.N(z_393))))) + (9d * g_26(J.N(J.Add(x_392, (Val)(30d))), J.N(J.Add(z_393, (Val)(22d))), 7d))) + (6d * g_26((J.N(x_392) - 33d), J.N(J.Add(z_393, (Val)(18d))), 6d))) + (2.5d * g_26((J.N(x_392) - 18d), (J.N(z_393) - 26d), 8d))))), J.A(J.A(J.A(0d, 44d), J.A(0d, 30d), J.A(2d, 18d), J.A(0d, 8d)), J.A(J.A(0d, 8d), J.A((-14d), (-6d)), J.A((-26d), (-14d))), J.A(J.A(0d, 8d), J.A(14d, (-6d)), J.A(26d, (-14d))), J.A(J.A(0d, 8d), J.A(0d, (-20d)), J.A(0d, (-32d)))))).Add(J.O(L41, "rime", SC_28, J.X(RIME_35, ref S[62]), J.Y(RIME_35, ref S[63]), J.Z(RIME_35, ref S[64]), 46d, 34d, 71d, 0.08d, 0d, "rime", J.F2((_19, x_394, z_395) => { double dl_396 = Lib.Hypot((J.N(x_394) - J.Xn(RLAKE_73, ref S[65])), (J.N(z_395) - J.Zn(RLAKE_73, ref S[66])));
return (Val)(((((((((fbm_25(((J.N(x_394) * 0.06d) + 51d), ((J.N(z_395) * 0.06d) + 3d)) - 0.5d) * 1.8d) + (2d * sstep_27(11d, 5d, Lib.Hypot(J.N(x_394), J.N(z_395))))) - (4.2d * sstep_27((J.Gn(RLAKE_73, N.r, ref S[67]) + 2d), (J.Gn(RLAKE_73, N.r, ref S[68]) - 1d), dl_396))) + (4.2d * sstep_27(J.N(J.Add(J.Get(RLAKE_73, N.isle, ref S[69]), (Val)(1.5d))), (J.N(J.Get(RLAKE_73, N.isle, ref S[70])) - 0.5d), dl_396))) + (4d * g_26(J.N(J.Add(x_394, (Val)(22d))), J.N(J.Add(z_395, (Val)(30d))), 7d))) + (3.5d * g_26((J.N(x_394) - 24d), (J.N(z_395) - 30d), 8d))) + (2.5d * g_26(J.N(J.Add(x_394, (Val)(34d))), (J.N(z_395) - 24d), 6d))));
}), J.A(J.A(J.A(0d, 46d), J.A(0d, 30d), J.A(0d, 8d)), J.A(J.A(0d, (-6d)), J.A(0d, (-24d)), J.A(0d, (-40d))), J.A(J.A((-6d), 2d), J.A((-18d), (-2d))), J.A(J.A(6d, 2d), J.A(12d, 2d)), J.A(J.A(0d, 22d), J.A((-12d), 20d))))).Add(J.O(L42, "clock", SC_28, J.X(CLOCK_36, ref S[71]), J.Y(CLOCK_36, ref S[72]), J.Z(CLOCK_36, ref S[73]), 40d, 34d, 81d, 0.08d, 1d, 0.62d, "clock", J.F2((_20, x_397, z_398) => (Val)((((((fbm_25(((J.N(x_397) * 0.07d) + 61d), ((J.N(z_398) * 0.07d) + 9d)) - 0.5d) * 1.6d) + (1.6d * sstep_27(10d, 5d, Lib.Hypot(J.N(x_397), J.N(z_398))))) + (3d * g_26(J.N(J.Add(x_397, (Val)(20d))), (J.N(z_398) - 26d), 6d))) + (2.5d * g_26((J.N(x_397) - 26d), (J.N(z_398) - 22d), 5d))))), J.A(J.A(J.A(0d, 40d), J.A(0d, 24d), J.A(0d, 7d)), J.A(J.A((-6d), 0d), J.A((-18d), (-2d))), J.A(J.A(6d, 0d), J.A(18d, (-2d))), J.A(J.A(0d, (-7d)), J.A(0d, (-26d)))))).Add(J.O(L41, "tide", SC_28, J.X(TIDE_67, ref S[74]), J.Y(TIDE_67, ref S[75]), J.Z(TIDE_67, ref S[76]), 44d, 30d, 91d, 0.04d, 0d, "tide", J.F2((_21, x_399, z_400) => { double r_401 = Lib.Hypot(J.N(x_399), J.N(z_400));
double bar_402 = 0d;
{ Arr t1 = J.It(TBARS_69); for (int it1 = 0; it1 < t1.n; it1++) { Val b_405 = t1.a[it1];
{ { double k_406 = 1d;
for (; (k_406 < J.Len(b_405)); k_406++) { { _ = (bar_402 = Lib.Max(bar_402, (1d - sstep_27(1.2d, 2.6d, tseg_37(J.N(x_399), J.N(z_400), J.At(b_405, (k_406 - 1d)), J.At(b_405, k_406))))));
} } }
} } }
double cw_403 = (1d - sstep_27(1.4d, 2.6d, tseg_37(J.N(x_399), J.N(z_400), J.A(0d, 40d), J.A(0d, 11d))));
double rock_404 = 0d;
{ Arr t2 = J.It(TSHRINES_68); for (int it2 = 0; it2 < t2.n; it2++) { Val t_407 = t2.a[it2];
{ _ = (rock_404 = Lib.Max(rock_404, sstep_27(5.5d, 3.4d, Lib.Hypot((J.N(x_399) - J.Xn(t_407, ref S[77])), (J.N(z_400) - J.Zn(t_407, ref S[78]))))));
} } }
return (Val)(Lib.Max(Lib.Max(Lib.Max(J.N(J.Add(J.Add(J.Add(J.Get(TSEA_70, N.bed, ref S[79]), (Val)(((fbm_25(((J.N(x_399) * 0.08d) + 7d), ((J.N(z_400) * 0.08d) + 3d)) - 0.5d) * 0.6d))), (Val)((6.2d * sstep_27(13d, 7d, r_401)))), (Val)((6.6d * sstep_27(32d, 36d, r_401))))), J.N(J.Add(J.Add(J.Get(TSEA_70, N.bed, ref S[80]), (Val)((2.4d * bar_402))), (Val)(((fbm_25((J.N(x_399) * 0.3d), (J.N(z_400) * 0.3d)) - 0.5d) * 0.2d))))), J.N(J.Add(J.Get(TSEA_70, N.bed, ref S[81]), (Val)((5.2d * cw_403))))), J.N(J.Add(J.Get(TSEA_70, N.bed, ref S[82]), (Val)((7.4d * rock_404))))));
}), J.A())).Add(J.O(L41, "sun", SC_28, J.X(SUN_65, ref S[83]), J.Y(SUN_65, ref S[84]), J.Z(SUN_65, ref S[85]), 46d, 34d, 131d, 0.03d, 0d, "sun", J.F2((_22, x_408, z_409) => { double r_410 = Lib.Hypot(J.N(x_408), J.N(z_409));
double court_411 = 0d;
{ Arr t3 = J.It(SCOURTS_66); for (int it3 = 0; it3 < t3.n; it3++) { Val c_413 = t3.a[it3];
{ _ = (court_411 = Lib.Max(court_411, (1d - sstep_27(10d, 12.5d, Lib.Hypot((J.N(x_408) - J.Xn(c_413, ref S[86])), (J.N(z_409) - J.Zn(c_413, ref S[87])))))));
} } }
double base_412 = ((((fbm_25(((J.N(x_408) * 0.06d) + 13d), ((J.N(z_409) * 0.06d) + 5d)) - 0.5d) * 2.4d) + (1.2d * sstep_27(30d, 42d, r_410))) + (2.2d * g_26(J.N(x_408), J.N(J.Add(z_409, (Val)(40d))), 5d)));
return (Val)(((base_412 * (1d - court_411)) + (2.6d * sstep_27(15d, 11d, r_410))));
}), J.A(J.A(J.A(0d, 44d), J.A(0d, 12d)), J.A(J.A(0d, (-12d)), J.A(0d, (-17d))), J.A(J.A(10d, 6d), J.A(16d, 9d)), J.A(J.A((-10d), 6d), J.A((-16d), 9d))))).Add(J.O(L39, "spire", J.X(SPIRE_42, ref S[88]), J.Y(SPIRE_42, ref S[89]), J.Z(SPIRE_42, ref S[90]), 11d, 18d, 171d, 0.08d, 1d, J.F2((_23, x_414, z_415) => (Val)((0.5d * g_26(J.N(x_414), J.N(z_415), 5d)))), J.A())).Add(J.O(L42, "storm", SC_28, J.X(STORM_45, ref S[91]), J.Y(STORM_45, ref S[92]), J.Z(STORM_45, ref S[93]), 44d, 34d, 181d, 0.1d, 1d, 0.62d, "storm", J.F2((_24, x_416, z_417) => (Val)(((((fbm_25(((J.N(x_416) * 0.07d) + 3d), ((J.N(z_417) * 0.07d) + 17d)) - 0.5d) * 3d) + (0.9d * sstep_27(30d, 42d, Lib.Hypot(J.N(x_416), J.N(z_417))))) + (1.4d * g_26(J.N(x_416), J.N(z_417), 6d))))), J.A())).Add(J.O(L41, "prism", SC_28, J.X(PRISM_63, ref S[94]), J.Y(PRISM_63, ref S[95]), J.Z(PRISM_63, ref S[96]), 44d, 32d, 191d, 0.08d, 0d, "prism", J.F2((_25, x_418, z_419) => (Val)(((((fbm_25(((J.N(x_418) * 0.06d) + 9d), ((J.N(z_419) * 0.06d) + 4d)) - 0.5d) * 2.4d) + (0.9d * sstep_27(30d, 42d, Lib.Hypot(J.N(x_418), J.N(z_419))))) + (1.2d * g_26(J.N(x_418), J.N(z_419), 6d))))), J.A())).Add(J.O(L42, "echo", SC_28, J.X(ECHO_62, ref S[97]), J.Y(ECHO_62, ref S[98]), J.Z(ECHO_62, ref S[99]), 44d, 30d, 211d, 0.09d, 1d, 0.62d, "echo", J.F2((_26, x_420, z_421) => (Val)(((((fbm_25(((J.N(x_420) * 0.05d) + 3d), ((J.N(z_421) * 0.05d) + 7d)) - 0.5d) * 2.2d) + (1.1d * sstep_27(30d, 42d, Lib.Hypot(J.N(x_420), J.N(z_421))))) + (1.2d * g_26(J.N(x_420), J.N(z_421), 6d))))), J.A())).Add(J.O(L42, "cap", SC_28, J.X(CAP_61, ref S[100]), J.Y(CAP_61, ref S[101]), J.Z(CAP_61, ref S[102]), 44d, 30d, 233d, 0.09d, 1d, 0.62d, "cap", J.F2((_27, x_422, z_423) => (Val)(((((fbm_25(((J.N(x_422) * 0.055d) + 5d), ((J.N(z_423) * 0.055d) + 1d)) - 0.5d) * 2d) + (0.9d * sstep_27(30d, 42d, Lib.Hypot(J.N(x_422), J.N(z_423))))) + (1.2d * g_26(J.N(x_422), J.N(z_423), 6d))))), J.A())).Add(J.O(L43, "capW", (J.Xn(CAP_61, ref S[103]) - 90d), J.Y(CAP_61, ref S[104]), J.Z(CAP_61, ref S[105]), 8d, 14d, 237d, 0.1d, 0d, "cap", J.F2((_28, x_424, z_425) => (Val)((0.4d * g_26(J.N(x_424), J.N(z_425), 4d)))), J.A())).Add(J.O(L41, "bub", SC_28, J.X(BUB_60, ref S[106]), J.Y(BUB_60, ref S[107]), J.Z(BUB_60, ref S[108]), 44d, 30d, 251d, 0.1d, 0d, "bub", J.F2((_29, x_426, z_427) => (Val)(((((fbm_25(((J.N(x_426) * 0.05d) + 9d), ((J.N(z_427) * 0.05d) + 3d)) - 0.5d) * 1.6d) + (0.7d * sstep_27(32d, 42d, Lib.Hypot(J.N(x_426), J.N(z_427))))) + (1d * g_26(J.N(x_426), J.N(z_427), 6d))))), J.A())).Add(J.O(L41, "tee", SC_28, J.X(TEE_59, ref S[109]), J.Y(TEE_59, ref S[110]), J.Z(TEE_59, ref S[111]), 44d, 30d, 271d, 0.08d, 1d, "tee", J.F2((_30, x_428, z_429) => (Val)(((((fbm_25(((J.N(x_428) * 0.04d) + 2d), ((J.N(z_429) * 0.04d) + 7d)) - 0.5d) * 2.2d) + (0.5d * sstep_27(30d, 42d, Lib.Hypot(J.N(x_428), J.N(z_429))))) + (1d * g_26(J.N(x_428), J.N(z_429), 6d))))), J.A())).Add(J.O(L41, "roll", SC_28, J.X(ROLL_46, ref S[112]), J.Y(ROLL_46, ref S[113]), J.Z(ROLL_46, ref S[114]), 44d, 30d, 283d, 0.06d, 1d, "roll", J.F2((_31, x_430, z_431) => { double d_432 = Lib.Hypot(J.N(x_430), J.N(z_431));
return (Val)(((9d * (1d - sstep_27(3d, 27d, d_432))) + (((fbm_25(((J.N(x_430) * 0.05d) + 3d), ((J.N(z_431) * 0.05d) + 9d)) - 0.5d) * 0.25d) * sstep_27(24d, 30d, d_432))));
}), J.A())).Add(J.O(L41, "ring", SC_28, J.X(RING_47, ref S[115]), J.Y(RING_47, ref S[116]), J.Z(RING_47, ref S[117]), 44d, 30d, 293d, 0.07d, 1d, "ring", J.F2((_32, x_433, z_434) => { double d_435 = Lib.Hypot(J.N(x_433), J.N(z_434));
return (Val)(((3.5d * (1d - sstep_27(8d, 36d, d_435))) + ((((fbm_25(((J.N(x_433) * 0.06d) + 7d), ((J.N(z_434) * 0.06d) + 2d)) - 0.5d) * 2.2d) * sstep_27(6d, 14d, d_435)) * (1d - sstep_27(30d, 40d, d_435)))));
}), J.A())).Add(J.O(L43, "ringW", (J.Xn(RING_47, ref S[118]) - 108d), J.Y(RING_47, ref S[119]), J.Z(RING_47, ref S[120]), 10d, 14d, 297d, 0.07d, 1d, "ring", J.F0((_33) => (Val)(0d)), J.A())).Add(J.O(L43, "rollW", (J.Xn(ROLL_46, ref S[121]) - 90d), J.Y(ROLL_46, ref S[122]), J.Z(ROLL_46, ref S[123]), 10d, 14d, 287d, 0.06d, 1d, "roll", J.F0((_34) => (Val)(0d)), J.A())).Add(J.O(L44, "tind", SC_28, J.X(TIND_49, ref S[124]), J.Y(TIND_49, ref S[125]), J.Z(TIND_49, ref S[126]), 44d, 30d, 317d, 0.07d, 1d, true, "tind", tindH_115_v, J.A())).Add(J.O(L45, "tindN", J.X(TIND_49, ref S[127]), (J.Yn(TIND_49, ref S[128]) + 2d), (J.Zn(TIND_49, ref S[129]) - 253d), 8d, 14d, 319d, 0.06d, 1d, true, "tind", J.F0((_35) => (Val)(0d)), J.A())).Add(J.O(L45, "tindW", (J.Xn(TIND_49, ref S[130]) - 108d), (J.Yn(TIND_49, ref S[131]) + 2d), (J.Zn(TIND_49, ref S[132]) + 16d), 9d, 14d, 323d, 0.06d, 1d, true, "tind", J.F0((_36) => (Val)(0d)), J.A())).Add(J.O(L41, "trun", SC_28, J.X(TRUN_51, ref S[133]), J.Y(TRUN_51, ref S[134]), J.Z(TRUN_51, ref S[135]), 44d, 30d, 361d, 0.06d, 1d, "trun", trunH_113_v, J.A(J.A(J.A((-4d), 15.6d), J.A(0d, 13.2d), J.A(3d, 11.5d), J.A(12d, 6d)), J.A(J.A(0d, (-31d)), J.A(0d, (-44d))), J.A(J.A((-6d), (-12d)), J.A((-10d), (-11d)), J.A((-17d), (-8.4d)), J.A((-21d), (-4d)), J.A((-25d), 3d), J.A((-27d), 8.5d)), J.A(J.A((-17d), (-8.4d)), J.A((-22d), (-7.6d)), J.A((-28.5d), (-7d)), J.A((-33d), (-7.2d)), J.A((-44d), (-7d))), J.A(J.A((-28.5d), (-7d)), J.A((-31.5d), (-10.5d)), J.A((-34.5d), (-17d))), J.A(J.A(28d, 13.2d), J.A(28.2d, 15.6d), J.A(28.4d, 18.2d)), Lib.Array_from(J.O(L46, 13d), J.F2((_37, __436, k_437) => J.A((J.Xn(J.Get(TR_94, N.guard, ref S[136]), ref S[137]) + (Lib.Cos(((J.N(k_437) / 12d) * 6.2832d)) * J.Gn(TR_94, N.loopR, ref S[138]))), (J.Zn(J.Get(TR_94, N.guard, ref S[139]), ref S[140]) + (Lib.Sin(((J.N(k_437) / 12d) * 6.2832d)) * J.Gn(TR_94, N.loopR, ref S[141]))))))))).Add(J.O(L43, "trunN", J.X(TRUN_51, ref S[142]), (J.Yn(TRUN_51, ref S[143]) - 6d), (J.Zn(TRUN_51, ref S[144]) - 152d), 12d, 14d, 363d, 0.06d, 1d, "trun", J.F2((_38, x_438, z_439) => (Val)((0.2d * g_26(J.N(x_438), J.N(z_439), 5d)))), J.A())).Add(J.O(L41, "lode", SC_28, J.X(LODE_52, ref S[145]), J.Y(LODE_52, ref S[146]), J.Z(LODE_52, ref S[147]), 44d, 30d, 371d, 0.06d, 1d, "lode", lodeH_96_v, J.A())).Add(J.O(L43, "lodeN", J.X(LODE_52, ref S[148]), J.Y(LODE_52, ref S[149]), (J.Zn(LODE_52, ref S[150]) - 120d), 12d, 14d, 373d, 0.06d, 1d, "lode", J.F2((_39, x_440, z_441) => (Val)((0.3d * g_26(J.N(x_440), J.N(z_441), 5d)))), J.A())).Add(J.O(L41, "slip", SC_28, J.X(SLIP_57, ref S[151]), J.Y(SLIP_57, ref S[152]), J.Z(SLIP_57, ref S[153]), 44d, 30d, 383d, 0.05d, 1d, "slip", slipH_98_v, J.A())).Add(J.O(L43, "slipN", J.X(SLIP_57, ref S[154]), J.Add(J.Y(SLIP_57, ref S[155]), J.Get(SD_97, N.@base, ref S[156])), (J.Zn(SLIP_57, ref S[157]) - 94d), 10d, 14d, 389d, 0.05d, 1d, "slip", J.F2((_40, x_442, z_443) => (Val)((0.25d * g_26(J.N(x_442), J.N(z_443), 5d)))), J.A())).Add(J.O(L43, "slipS", (J.Xn(SLIP_57, ref S[158]) - 94d), J.Add(J.Add(J.Y(SLIP_57, ref S[159]), J.Get(SD_97, N.@base, ref S[160])), (Val)(9d)), J.Z(SLIP_57, ref S[161]), 6d, 24d, 397d, 0.04d, 1d, "slip", J.F0((_41) => (Val)(0d)), J.A())).Add(J.O(L43, "skiln", (J.Xn(SLIP_57, ref S[162]) + 112d), J.Y(SLIP_57, ref S[163]), (J.Zn(SLIP_57, ref S[164]) + 20d), 24d, 18d, 409d, 0.06d, 1d, "slip", J.F2((_42, x_444, z_445) => (Val)((0.3d * g_26(J.N(x_444), J.N(z_445), 7d)))), J.A())).Add(J.O(L43, "shoak", (J.Xn(SWAY_53, ref S[165]) + 112d), J.Y(SWAY_53, ref S[166]), (J.Zn(SWAY_53, ref S[167]) + 20d), 24d, 18d, 439d, 0.06d, 1d, "sway", J.F2((_43, x_446, z_447) => (Val)((0.3d * g_26(J.N(x_446), J.N(z_447), 7d)))), J.A())).Add(J.O(L41, "gliss", SC_28, J.X(GLISS_54, ref S[168]), J.Y(GLISS_54, ref S[169]), J.Z(GLISS_54, ref S[170]), 50d, 30d, 471d, 0.05d, 0d, "gliss", glissH_108_v, J.A(J.A(J.A(0d, 40d), J.A(0d, 26d))))).Add(J.O(L43, "glight", (J.Xn(GLISS_54, ref S[171]) + J.Xn(J.Get(GL_103, N.light, ref S[172]), ref S[173])), J.Add(J.Y(GLISS_54, ref S[174]), J.Get(GL_103, N.@base, ref S[175])), (J.Zn(GLISS_54, ref S[176]) + J.Zn(J.Get(GL_103, N.light, ref S[177]), ref S[178])), J.Get(J.Get(GL_103, N.light, ref S[179]), N.R, ref S[180]), 18d, 477d, 0.06d, 0d, "gliss", J.F0((_44) => (Val)(0d)), J.A())).Add(J.O(L43, "glissW", (J.Xn(GLISS_54, ref S[181]) - 200d), J.Add(J.Y(GLISS_54, ref S[182]), J.Get(GL_103, N.deck, ref S[183])), (J.Zn(GLISS_54, ref S[184]) - 38.5d), 10d, 16d, 473d, 0.05d, 0d, "gliss", J.F0((_45) => (Val)(0d)), J.A())).Add(J.O(L47, "mum", SC_28, J.X(MUM_55, ref S[185]), J.Y(MUM_55, ref S[186]), J.Z(MUM_55, ref S[187]), 44d, 30d, 461d, 0.05d, 1d, "mum", mumH_102_v, mumBare_101_v, J.A(J.A(J.A(0d, 38d), J.A(4d, 24d), J.A(6d, 16d)), J.A(J.A(6d, 16d), J.A(14d, 6d), J.A(21d, (-4d)), J.A(23.5d, (-6d))), J.A(J.A(6d, 16d), J.A((-2d), 0d), J.A((-3d), (-22d))), J.A(J.A(6d, 16d), J.A((-12d), 8d), J.A((-18d), 4d)), J.A(J.A(4d, 24d), J.A((-8d), 27d), J.A((-12d), 27d)), J.A(J.A(6d, 16d), J.A(14d, 24d), J.A(19d, 27d)), J.A(J.A((-12d), 8d), J.A((-18d), (-4d)), J.A((-22d), (-12d)))))).Add(J.O(L43, "mumW", (J.Xn(MUM_55, ref S[188]) - 132d), J.Add(J.Y(MUM_55, ref S[189]), J.Get(MF_99, N.@base, ref S[190])), (J.Zn(MUM_55, ref S[191]) + 4d), 10d, 16d, 463d, 0.05d, 1d, "mum", J.F2((_46, x_448, z_449) => (Val)((0.25d * g_26(J.N(x_448), J.N(z_449), 5d)))), J.A())).Add(J.O(L48, "mplay", (J.Xn(MUM_55, ref S[192]) + 124d), J.Add(J.Y(MUM_55, ref S[193]), J.Get(MF_99, N.@base, ref S[194])), (J.Zn(MUM_55, ref S[195]) + 12d), 24d, 18d, 467d, 0.06d, 1d, "mum", J.F2((_47, x_450, z_451) => (Val)((0.3d * g_26(J.N(x_450), J.N(z_451), 7d)))), J.F2((_48, x_452, z_453) => (Val)((Lib.Hypot(J.N(x_452), J.N(z_453)) < 21d))), J.A())).Add(J.O(L43, "sspin", (J.Xn(SPAN_56, ref S[196]) + 120d), J.Add(J.Y(SPAN_56, ref S[197]), J.Get(SP_109, N.@base, ref S[198])), (J.Zn(SPAN_56, ref S[199]) + 20d), 24d, 18d, 457d, 0.06d, 1d, "span", J.F2((_49, x_454, z_455) => (Val)((0.3d * g_26(J.N(x_454), J.N(z_455), 7d)))), J.A())).Add(J.O(L41, "span", SC_28, J.X(SPAN_56, ref S[200]), J.Y(SPAN_56, ref S[201]), J.Z(SPAN_56, ref S[202]), 44d, 30d, 449d, 0.05d, 1d, "span", spanH_110_v, J.A())).Add(J.O(L43, "spanN", J.X(SPAN_56, ref S[203]), (J.N(J.Add(J.Y(SPAN_56, ref S[204]), J.Get(SP_109, N.@base, ref S[205]))) - 13d), (J.Zn(SPAN_56, ref S[206]) - 150d), 8d, 30d, 451d, 0.04d, 1d, "span", J.F0((_50) => (Val)(0d)), J.A())).Add(J.O(L43, "spanP", (J.Xn(SPAN_56, ref S[207]) - 4d), (J.N(J.Add(J.Y(SPAN_56, ref S[208]), J.Get(SP_109, N.@base, ref S[209]))) - 12d), (J.Zn(SPAN_56, ref S[210]) - 184d), 5d, 36d, 453d, 0.03d, 0d, "span", J.F0((_51) => (Val)(0d)), J.A())).Add(J.O(L43, "spanW", (J.Xn(SPAN_56, ref S[211]) - 132d), J.Add(J.Y(SPAN_56, ref S[212]), J.Get(SP_109, N.@base, ref S[213])), (J.Zn(SPAN_56, ref S[214]) + 4d), 10d, 16d, 457d, 0.05d, 1d, "span", J.F2((_52, x_456, z_457) => (Val)((0.25d * g_26(J.N(x_456), J.N(z_457), 5d)))), J.A())).Add(J.O(L41, "sway", SC_28, J.X(SWAY_53, ref S[215]), J.Y(SWAY_53, ref S[216]), J.Z(SWAY_53, ref S[217]), 44d, 30d, 419d, 0.05d, 1d, "sway", swayH_112_v, J.A())).Add(J.O(L43, "swayN", J.X(SWAY_53, ref S[218]), J.Add(J.Add(J.Y(SWAY_53, ref S[219]), J.Get(SW_111, N.@base, ref S[220])), (Val)(12d)), (J.Zn(SWAY_53, ref S[221]) - 94d), 7d, 34d, 421d, 0.04d, 1d, "sway", J.F0((_53) => (Val)(0d)), J.A())).Add(J.O(L43, "swayW", (J.Xn(SWAY_53, ref S[222]) - 124d), J.Add(J.Y(SWAY_53, ref S[223]), J.Get(SW_111, N.@base, ref S[224])), J.Z(SWAY_53, ref S[225]), 10d, 14d, 431d, 0.05d, 1d, "sway", J.F2((_54, x_458, z_459) => (Val)((0.25d * g_26(J.N(x_458), J.N(z_459), 5d)))), J.A())).Add(J.O(L43, "swayP", (J.Xn(SWAY_53, ref S[226]) - 24d), J.Add(J.Y(SWAY_53, ref S[227]), J.Get(SW_111, N.@base, ref S[228])), (J.Zn(SWAY_53, ref S[229]) + 82d), 6d, 12d, 433d, 0.04d, 1d, "sway", J.F0((_55) => (Val)(0d)), J.A())).Add(J.O(L43, "slipW", (J.Xn(SLIP_57, ref S[230]) - 124d), J.Add(J.Y(SLIP_57, ref S[231]), J.Get(SD_97, N.@base, ref S[232])), J.Z(SLIP_57, ref S[233]), 10d, 14d, 401d, 0.05d, 1d, "slip", J.F2((_56, x_460, z_461) => (Val)((0.25d * g_26(J.N(x_460), J.N(z_461), 5d)))), J.A())).Add(J.O(L43, "lstar", (J.Xn(LODE_52, ref S[234]) + 112d), J.Y(LODE_52, ref S[235]), (J.Zn(LODE_52, ref S[236]) + 20d), 24d, 18d, 379d, 0.06d, 1d, "lode", J.F2((_57, x_462, z_463) => (Val)((0.3d * g_26(J.N(x_462), J.N(z_463), 6d)))), J.A())).Add(J.O(L43, "tround", (J.Xn(TRUN_51, ref S[237]) + 118d), J.Y(TRUN_51, ref S[238]), (J.Zn(TRUN_51, ref S[239]) + 24d), 24d, 18d, 367d, 0.06d, 1d, "trun", J.F2((_58, x_464, z_465) => (Val)((0.3d * g_26(J.N(x_464), J.N(z_465), 6d)))), J.A())).Add(J.O(L43, "trunW", (J.Xn(TRUN_51, ref S[240]) - 142d), (J.Yn(TRUN_51, ref S[241]) - 4d), (J.Zn(TRUN_51, ref S[242]) - 10d), 12d, 14d, 365d, 0.06d, 1d, "trun", J.F2((_59, x_466, z_467) => (Val)((0.2d * g_26(J.N(x_466), J.N(z_467), 5d)))), J.A())).Add(J.O(L41, "wool", SC_28, J.X(WOOL_50, ref S[243]), J.Y(WOOL_50, ref S[244]), J.Z(WOOL_50, ref S[245]), 44d, 30d, 351d, 0.06d, 1d, "wool", woolH_93_v, J.A())).Add(J.O(L43, "woolW", (J.Xn(WOOL_50, ref S[246]) - 150d), (J.Yn(WOOL_50, ref S[247]) + 1.5d), (J.Zn(WOOL_50, ref S[248]) + 8d), 12d, 14d, 353d, 0.06d, 1d, "wool", J.F2((_60, x_468, z_469) => (Val)((0.2d * g_26(J.N(x_468), J.N(z_469), 5d)))), J.A())).Add(J.O(L41, "weir", SC_28, J.X(WEIR_58, ref S[249]), J.Y(WEIR_58, ref S[250]), J.Z(WEIR_58, ref S[251]), 44d, 30d, 337d, 0.06d, 1d, "weir", weirH_114_v, Lib.Object_values(J.Get(WF_91, N.ch, ref S[252])))).Add(J.O(L43, "weirN", (J.Xn(WEIR_58, ref S[253]) + 10d), (J.Yn(WEIR_58, ref S[254]) + 2d), (J.Zn(WEIR_58, ref S[255]) - 104d), 7d, 16d, 339d, 0.05d, 1d, "weir", J.F0((_61) => (Val)(0d)), J.A())).Add(J.O(L43, "weirW", (J.Xn(WEIR_58, ref S[256]) - 128d), (J.Yn(WEIR_58, ref S[257]) + 1d), (J.Zn(WEIR_58, ref S[258]) - 6d), 11d, 14d, 341d, 0.06d, 1d, "weir", J.F2((_62, x_470, z_471) => (Val)((0.3d * g_26(J.N(x_470), J.N(z_471), 5d)))), J.A())).Add(J.O(L43, "wbarn", (J.Xn(WOOL_50, ref S[259]) + 116d), J.Y(WOOL_50, ref S[260]), (J.Zn(WOOL_50, ref S[261]) - 6d), 24d, 18d, 357d, 0.06d, 1d, "wool", J.F2((_63, x_472, z_473) => (Val)((0.3d * g_26(J.N(x_472), J.N(z_473), 6d)))), J.A())).Add(J.O(L43, "wstair", (J.Xn(WEIR_58, ref S[262]) + 116d), J.Y(WEIR_58, ref S[263]), (J.Zn(WEIR_58, ref S[264]) - 6d), 24d, 18d, 343d, 0.06d, 1d, "weir", J.F2((_64, x_474, z_475) => (Val)((0.3d * g_26(J.N(x_474), J.N(z_475), 6d)))), J.A())).Add(J.O(L45, "tgran", (J.Xn(TIND_49, ref S[265]) + 114d), J.Y(TIND_49, ref S[266]), (J.Zn(TIND_49, ref S[267]) - 6d), 26d, 18d, 331d, 0.06d, 1d, true, "tind", J.F2((_65, x_476, z_477) => (Val)((0.3d * g_26(J.N(x_476), J.N(z_477), 6d)))), J.A())).Add(J.O(L47, "year", SC_28, J.X(YEAR_48, ref S[268]), J.Y(YEAR_48, ref S[269]), J.Z(YEAR_48, ref S[270]), 44d, 30d, 307d, 0.07d, 1d, "year", yearH_88_v, yearWet_89_v, J.A())).Add(J.O(L43, "yearW", (J.Xn(YEAR_48, ref S[271]) - 180d), (J.Yn(YEAR_48, ref S[272]) + 5d), J.Z(YEAR_48, ref S[273]), 10d, 14d, 311d, 0.07d, 1d, "year", J.F0((_66) => (Val)(0d)), J.A())).Add(J.O(L43, "yalm", (J.Xn(YEAR_48, ref S[274]) + 122d), J.Y(YEAR_48, ref S[275]), (J.Zn(YEAR_48, ref S[276]) + 14d), 26d, 18d, 313d, 0.06d, 1d, "year", J.F2((_67, x_478, z_479) => (Val)((0.25d * g_26(J.N(x_478), J.N(z_479), 5d)))), J.A())).Add(J.O(L43, "rgyre", (J.Xn(RING_47, ref S[277]) + 112d), J.Y(RING_47, ref S[278]), (J.Zn(RING_47, ref S[279]) + 12d), 22d, 18d, 301d, 0.06d, 1d, "ring", J.F2((_68, x_480, z_481) => (Val)((0.25d * g_26(J.N(x_480), J.N(z_481), 5d)))), J.A())).Add(J.O(L43, "rmill", (J.Xn(ROLL_46, ref S[280]) + 106d), J.Y(ROLL_46, ref S[281]), (J.Zn(ROLL_46, ref S[282]) - 26d), 22d, 18d, 289d, 0.06d, 1d, "roll", J.F2((_69, x_482, z_483) => (Val)((0.25d * g_26(J.N(x_482), J.N(z_483), 5d)))), J.A())).Add(J.O(L43, "tscale", (J.Xn(TEE_59, ref S[283]) + 96d), J.Y(TEE_59, ref S[284]), (J.Zn(TEE_59, ref S[285]) + 8d), 13d, 16d, 281d, 0.08d, 0d, "tee", J.F2((_70, x_484, z_485) => (Val)((0.25d * g_26(J.N(x_484), J.N(z_485), 5d)))), J.A())).Add(J.O(L43, "teeW", (J.Xn(TEE_59, ref S[286]) - 104d), (J.Yn(TEE_59, ref S[287]) + 6d), J.Z(TEE_59, ref S[288]), 10d, 14d, 277d, 0.08d, 1d, "tee", J.F2((_71, x_486, z_487) => (Val)((0.3d * g_26(J.N(x_486), J.N(z_487), 4d)))), J.A())).Add(J.O(L43, "bubW", (J.Xn(BUB_60, ref S[289]) - 98d), (J.Yn(BUB_60, ref S[290]) + 12d), J.Z(BUB_60, ref S[291]), 9d, 14d, 257d, 0.1d, 0d, "bub", J.F2((_72, x_488, z_489) => (Val)((0.4d * g_26(J.N(x_488), J.N(z_489), 4d)))), J.A())).Add(J.O(L43, "bbell", (J.Xn(BUB_60, ref S[292]) + 96d), J.Y(BUB_60, ref S[293]), (J.Zn(BUB_60, ref S[294]) - 8d), 13d, 16d, 263d, 0.08d, 0d, "bub", J.F2((_73, x_490, z_491) => (Val)((0.25d * g_26(J.N(x_490), J.N(z_491), 5d)))), J.A())).Add(J.O(L43, "cspore", (J.Xn(CAP_61, ref S[295]) + 96d), J.Y(CAP_61, ref S[296]), (J.Zn(CAP_61, ref S[297]) + 8d), 13d, 16d, 241d, 0.08d, 0d, "cap", J.F2((_74, x_492, z_493) => (Val)((0.25d * g_26(J.N(x_492), J.N(z_493), 5d)))), J.A())).Add(J.O(L43, "pkal", (J.Xn(PRISM_63, ref S[298]) + 100d), J.Y(PRISM_63, ref S[299]), (J.Zn(PRISM_63, ref S[300]) + 10d), 13d, 16d, 97d, 0.08d, 0d, "prism", J.F2((_75, x_494, z_495) => (Val)((0.25d * g_26(J.N(x_494), J.N(z_495), 5d)))), J.A())).Add(J.O(L43, "prismW", (J.Xn(PRISM_63, ref S[301]) - 126d), (J.Yn(PRISM_63, ref S[302]) + 3d), (J.Zn(PRISM_63, ref S[303]) + 2d), 8d, 14d, 193d, 0.1d, 0d, "prism", J.F2((_76, x_496, z_497) => (Val)((0.5d * g_26(J.N(x_496), J.N(z_497), 4d)))), J.A())).Add(J.O(L43, "stormW", (J.Xn(STORM_45, ref S[304]) - 118d), (J.Yn(STORM_45, ref S[305]) + 8d), (J.Zn(STORM_45, ref S[306]) + 6d), 8d, 14d, 183d, 0.1d, 0d, "storm", J.F2((_77, x_498, z_499) => (Val)((0.6d * g_26(J.N(x_498), J.N(z_499), 4d)))), J.A())).Add(J.O(L41, "dune", SC_28, J.X(DUNE_43, ref S[307]), J.Y(DUNE_43, ref S[308]), J.Z(DUNE_43, ref S[309]), 44d, 28d, 161d, 0.06d, 0d, "dune", J.F2((_78, x_500, z_501) => { double flat_502 = 0d;
{ Arr t4 = J.It(DPITS_44); for (int it4 = 0; it4 < t4.n; it4++) { Val q_504 = t4.a[it4];
{ _ = (flat_502 = Lib.Max(flat_502, (1d - sstep_27(J.Gn(q_504, N.r, ref S[310]), (J.Gn(q_504, N.r, ref S[311]) + 3d), Lib.Hypot((J.N(x_500) - J.Xn(q_504, ref S[312])), (J.N(z_501) - J.Zn(q_504, ref S[313])))))));
} } }
double ridge_503 = ((Lib.Sin(((J.N(x_500) * 0.16d) + (Lib.Sin((J.N(z_501) * 0.09d)) * 1.6d))) * 0.9d) + ((fbm_25(((J.N(x_500) * 0.05d) + 9d), ((J.N(z_501) * 0.05d) + 30d)) - 0.5d) * 2d));
return (Val)(((((ridge_503 + (0.6d * sstep_27(32d, 42d, Lib.Hypot(J.N(x_500), J.N(z_501))))) * (1d - flat_502)) - (0.3d * flat_502)) + (1.2d * g_26(J.N(x_500), J.N(z_501), 5d))));
}), J.A())).Add(J.O(L41, "bloom", SC_28, J.X(BLOOM_38, ref S[314]), J.Y(BLOOM_38, ref S[315]), J.Z(BLOOM_38, ref S[316]), 44d, 30d, 141d, 0.07d, 1d, "bloom", J.F2((_79, x_505, z_506) => { double flat_507 = 0d;
{ Arr t5 = J.It(BMESAS_39); for (int it5 = 0; it5 < t5.n; it5++) { Val m_508 = t5.a[it5];
{ _ = (flat_507 = Lib.Max(flat_507, (1d - sstep_27(7d, 11d, Lib.Hypot((J.N(x_505) - J.Xn(m_508, ref S[317])), (J.N(z_506) - J.Zn(m_508, ref S[318])))))));
} } }
return (Val)((((((fbm_25(((J.N(x_505) * 0.07d) + 3d), ((J.N(z_506) * 0.07d) + 41d)) - 0.5d) * 3.2d) + (1.4d * sstep_27(30d, 40d, Lib.Hypot(J.N(x_505), J.N(z_506))))) * (1d - flat_507)) + (1.6d * g_26(J.N(x_505), J.N(z_506), 5d))));
}), J.A(J.A(J.A(0d, 42d), J.A(0d, 6d)), J.A(J.A(0d, (-6d)), J.A(0d, (-18d))), J.A(J.A((-5d), 2d), J.A((-17d), 4d)), J.A(J.A(5d, 2d), J.A(17d, 4d))))).Add(J.O(L41, "moon", SC_28, J.X(MOON_40, ref S[319]), J.Y(MOON_40, ref S[320]), J.Z(MOON_40, ref S[321]), 26d, 26d, 151d, 0.05d, 0d, "moon", J.F2((_80, x_509, z_510) => (Val)((((((fbm_25(((J.N(x_509) * 0.09d) + 17d), ((J.N(z_510) * 0.09d) + 2d)) - 0.5d) * 1.6d) + (1.2d * g_26(J.N(x_509), J.N(z_510), 4d))) - (0.8d * g_26((J.N(x_509) - 10d), J.N(J.Add(z_510, (Val)(8d))), 3d))) - (0.8d * g_26(J.N(J.Add(x_509, (Val)(12d))), (J.N(z_510) - 6d), 2.6d))))), J.A(J.A(J.A(0d, 24d), J.A(0d, 5d))))).AddAll(J.M(MOON_ISLETS_41, N.map, ref S[322], J.F2((_81, m_511, k_512) => J.O(L43, J.Get(m_511, N.id, ref S[323]), (J.Xn(MOON_40, ref S[324]) + (J.N(J.Get(m_511, N.dx, ref S[325])) * 98d)), ((J.Yn(MOON_40, ref S[326]) + 2d) + (J.N(k_512) * 1.5d)), (J.Zn(MOON_40, ref S[327]) + (J.N(J.Get(m_511, N.dz, ref S[328])) * 98d)), 9d, 14d, J.Add((Val)(152d), k_512), 0.12d, 0d, "moon", J.F2((_82, x_513, z_514) => (Val)((0.6d * g_26(J.N(x_513), J.N(z_514), 4d)))), J.A())))).Add(J.O(L43, "ctower", (J.Xn(CLOCK_36, ref S[329]) + 118d), (J.Yn(CLOCK_36, ref S[330]) + 4d), (J.Zn(CLOCK_36, ref S[331]) + 12d), 11d, 16d, 84d, 0.08d, 0d, "clock", J.F2((_83, x_515, z_516) => (Val)((0.3d * g_26(J.N(x_515), J.N(z_516), 5d)))), J.A())).Add(J.O(L43, "clockisle", J.X(CLOCK_36, ref S[332]), J.Y(CLOCK_36, ref S[333]), (((J.Zn(CLOCK_36, ref S[334]) + (J.Zn(CPIVOT_72, ref S[335]) * SC_28)) - J.N(J.Get(CPIVOT_72, N.arm, ref S[336]))) - 7.6d), 8d, 12d, 82d, 0.1d, 0d, "clock", J.F2((_84, x_517, z_518) => (Val)((0.3d * g_26(J.N(x_517), J.N(z_518), 4d)))), J.A())).Add(J.O(L43, "stower", (J.Xn(STORM_45, ref S[337]) + 8d), J.Y(STORM_45, ref S[338]), (J.Zn(STORM_45, ref S[339]) + 98d), 13d, 16d, 89d, 0.08d, 0d, "storm", J.F2((_85, x_519, z_520) => (Val)((0.25d * g_26(J.N(x_519), J.N(z_520), 5d)))), J.A())).Add(J.O(L43, "dpyr", (J.Xn(DUNE_43, ref S[340]) - 98d), (J.Yn(DUNE_43, ref S[341]) + 2d), (J.Zn(DUNE_43, ref S[342]) + 12d), 14d, 16d, 87d, 0.06d, 0d, "dune", J.F2((_86, x_521, z_522) => (Val)((0.25d * g_26(J.N(x_521), J.N(z_522), 5d)))), J.A())).Add(J.O(L43, "bkeep", (J.Xn(BLOOM_38, ref S[343]) + 10d), (J.Yn(BLOOM_38, ref S[344]) + 2d), (J.Zn(BLOOM_38, ref S[345]) + 96d), 12d, 16d, 81d, 0.08d, 0d, "bloom", J.F2((_87, x_523, z_524) => (Val)((0.3d * g_26(J.N(x_523), J.N(z_524), 5d)))), J.A())).Add(J.O(L43, "tgrotto", (J.Xn(TIDE_67, ref S[346]) + 96d), (J.Yn(TIDE_67, ref S[347]) + 2d), (J.Zn(TIDE_67, ref S[348]) + 30d), 12d, 16d, 77d, 0.08d, 0d, "tide", J.F2((_88, x_525, z_526) => (Val)((0.3d * g_26(J.N(x_525), J.N(z_526), 5d)))), J.A())).Add(J.O(L43, "rvault", (J.Xn(RIME_35, ref S[349]) - 74d), J.Y(RIME_35, ref S[350]), (J.Zn(RIME_35, ref S[351]) - 74d), 12d, 16d, 72d, 0.08d, 0d, "rime", J.F2((_89, x_527, z_528) => (Val)((0.3d * g_26(J.N(x_527), J.N(z_528), 5d)))), J.A())).Add(J.O(L43, "cforge", (J.Xn(CINDER_30, ref S[352]) + 66d), (J.Yn(CINDER_30, ref S[353]) + 2d), (J.Zn(CINDER_30, ref S[354]) + 66d), 12d, 16d, 65d, 0.08d, 0d, "cinder", J.F2((_90, x_529, z_530) => (Val)((0.3d * g_26(J.N(x_529), J.N(z_530), 5d)))), J.A())).Add(J.O(L41, "cspout", SC_28, J.X(CSPOUT_31, ref S[355]), J.Y(CSPOUT_31, ref S[356]), J.Z(CSPOUT_31, ref S[357]), 38d, 30d, 62d, 0.1d, 0d, "cinder", J.F2((_91, x_531, z_532) => (Val)((((((fbm_25(((J.N(x_531) * 0.07d) + 21d), ((J.N(z_532) * 0.07d) + 2d)) - 0.5d) * 2.2d) + (1.6d * sstep_27(9d, 4d, Lib.Hypot(J.N(J.Add(x_531, (Val)(4d))), J.N(z_532))))) + (5d * g_26(J.N(J.Add(x_531, (Val)(30d))), (J.N(z_532) - 18d), 6d))) + (3d * g_26((J.N(x_531) - 4d), J.N(J.Add(z_532, (Val)(32d))), 7d))))), J.A(J.A(J.A(38d, 0d), J.A(26d, 2d), J.A(12d, 0d), J.A((-4d), 0d)), J.A(J.A(12d, 0d), J.A(8d, (-12d))), J.A(J.A((-4d), 0d), J.A((-14d), 8d)), J.A(J.A(12d, 0d), J.A(14d, 12d))))).Add(J.O(L49, "craft", SC_28, J.X(CRAFT_32, ref S[358]), J.Y(CRAFT_32, ref S[359]), J.Z(CRAFT_32, ref S[360]), 42d, 30d, 63d, 0.09d, 0d, "cinder", 22d, J.F2((_92, x_533, z_534) => { double d_535 = Lib.Hypot(J.N(x_533), J.N(z_534));
return (Val)(((((((fbm_25(((J.N(x_533) * 0.06d) + 31d), ((J.N(z_534) * 0.06d) + 7d)) - 0.5d) * 2d) * sstep_27(19d, 25d, d_535)) - (4.5d * sstep_27(24d, 20d, d_535))) + (3d * g_26((J.N(x_533) - 26d), J.N(J.Add(z_534, (Val)(24d))), 7d))) + (2.5d * g_26(J.N(J.Add(x_533, (Val)(4d))), (J.N(z_534) - 33d), 6d))));
}), J.A(J.A(J.A((-42d), 0d), J.A((-32d), 2d), J.A((-26d), 0d)), J.A(J.A((-26d), 0d), J.A((-20d), (-16d)), J.A((-6d), (-27d)), J.A(0d, (-30d))), J.A(J.A((-26d), 0d), J.A((-22d), 14d), J.A((-10d), 26d))))).Add(J.O(L41, "chollow", SC_28, J.X(CHOLLOW_33, ref S[361]), J.Y(CHOLLOW_33, ref S[362]), J.Z(CHOLLOW_33, ref S[363]), 38d, 30d, 64d, 0.1d, 0d, "cinder", J.F2((_93, x_536, z_537) => { double d_538 = Lib.Hypot(J.N(x_536), J.N(z_537));
return (Val)(((((fbm_25(((J.N(x_536) * 0.07d) + 41d), ((J.N(z_537) * 0.07d) + 9d)) - 0.5d) * 2.4d) + ((5d * sstep_27(20d, 32d, d_538)) * (0.6d + (0.4d * Lib.Sin((Lib.Atan2(J.N(z_537), J.N(x_536)) * 3d)))))) + (1.4d * sstep_27(7d, 3d, d_538))));
}), J.A(J.A(J.A(0d, 38d), J.A(2d, 26d), J.A(0d, 12d), J.A(0d, 4d)), J.A(J.A(0d, 12d), J.A((-16d), 6d), J.A((-22d), (-8d))), J.A(J.A(0d, 12d), J.A(16d, 4d), J.A(22d, (-10d))), J.A(J.A(0d, 4d), J.A(0d, (-22d)))))).Add(J.O(L50, "reed", J.X(REED_119, ref S[364]), J.Y(REED_119, ref S[365]), J.Z(REED_119, ref S[366]), J.Get(REED_119, N.R, ref S[367]), 40d, 57d, 0.02d, 1d, 0.32d, 0.62d, reedH_120_v, J.A(J.A(J.A((-136d), 0d), J.A((-122d), 1d), J.A((-108d), 0d), J.A((-94d), 0d)), J.A(J.A((-114d), 0d), J.A((-116d), (-14d))), J.A(J.A((-114d), 0d), J.A((-112d), 14d))))).Add(J.O(L51, "wick", J.X(WICK_116, ref S[368]), J.Y(WICK_116, ref S[369]), J.Z(WICK_116, ref S[370]), J.Get(WICK_116, N.R, ref S[371]), 44d, 91d, 0.07d, 1d, 0.45d, wickH_118_v, J.A(J.A(J.A(0d, 84d), J.A(2d, 60d), J.A((-2d), 34d), J.A(0d, 14d), J.A(0d, (-4d))), J.A(J.A(0d, (-4d)), J.A((-18d), (-16d)), J.A((-34d), (-30d)), J.A((-50d), (-42d))), J.A(J.A(0d, (-4d)), J.A(20d, (-14d)), J.A(34d, (-22d)), J.A(40d, (-30d))), J.A(J.A(0d, (-4d)), J.A(16d, 9d), J.A(30d, 18d), J.A(42d, 22d)), (Val)J.A0().AddAll(J.Get(WICK_116, N.track, ref S[372])).Add(J.At(J.Get(WICK_116, N.track, ref S[373]), 0d))))).Add(J.O(L39, "ledge", ((J.Xn(MIST_76, ref S[374]) + (14.6d * SC_28)) + 12.4d), (J.Yn(MIST_76, ref S[375]) + 12.6d), ((J.Zn(MIST_76, ref S[376]) - (24.6d * SC_28)) - 0.4d), 6.5d, 7d, 8d, 0.1d, 1d, J.F2((_94, x_539, z_540) => (Val)((0.5d * g_26(J.N(x_539), J.N(z_540), 3d)))), J.A()));
ROADS_122 = J.A();
{ Arr t6 = (kept274 ??= J.It(J.A(J.A("main", "mist", 1d), J.A("home", "gale", (-1d)), J.A("home", "dusk", 1d), J.A("mist", "hush", 1d), J.A("cinder", "cspout", 1d), J.A("cinder", "craft", (-1d)), J.A("cinder", "chollow", 1d), J.A("main", "wick", 1d), J.A("mist", "reed", 1d)))); for (int it6 = 0; it6 < t6.n; it6++) { Val from_541 = J.At(t6.a[it6], 0d);
Val to_542 = J.At(t6.a[it6], 1d);
Val side_543 = J.At(t6.a[it6], 2d);
{ Val A_544 = J.M(ISLANDS_121, N.find, ref S[377], J.F1((_95, i_557) => (Val)(J.Eq(J.Get(i_557, N.id, ref S[378]), from_541))));
Val D_545 = J.M(ISLANDS_121, N.find, ref S[379], J.F1((_96, i_558) => (Val)(J.Eq(J.Get(i_558, N.id, ref S[380]), to_542))));
double dx_546 = (J.Gn(D_545, N.cx, ref S[381]) - J.Gn(A_544, N.cx, ref S[382]));
double dz_547 = (J.Gn(D_545, N.cz, ref S[383]) - J.Gn(A_544, N.cz, ref S[384]));
double L0_548 = Lib.Hypot(dx_546, dz_547);
double ux_549 = (dx_546 / L0_548);
double uz_550 = (dz_547 / L0_548);
double vx_551 = ((-uz_550) * J.N(side_543));
double vz_552 = (ux_549 * J.N(side_543));
double a_553 = ((J.N(J.Get(A_544, N.R, ref S[385])) * J.N((J.T(out Val t7, J.Get(A_544, N.S, ref S[386])) ? t7 : (Val)(1d)))) + 2d);
double L_554 = (((L0_548 - (J.N(J.Get(D_545, N.R, ref S[387])) * J.N((J.T(out Val t8, J.Get(D_545, N.S, ref S[388])) ? t8 : (Val)(1d))))) - 2d) - a_553);
double n_555 = Lib.Max(2d, (Math.Ceiling(((L_554 - 44d) / 38d)) + 1d));
Val road_556 = J.O(L52, from_541, to_542, J.A());
{ double k_559 = 0d;
for (; (k_559 < n_555); k_559++) { { double t_560 = ((a_553 + 22d) + (((L_554 - 44d) * k_559) / (n_555 - 1d)));
double off_561 = (12d + ((k_559 % 2d) * 7d));
double y_562 = (((J.Gn(A_544, N.cy, ref S[389]) - 7d) + (((J.Gn(D_545, N.cy, ref S[390]) - J.Gn(A_544, N.cy, ref S[391])) * k_559) / (n_555 - 1d))) + (((k_559 > 0d) && (k_559 < (n_555 - 1d))) ? 2d : 0d));
Val isl_563 = (Val)J.O0().Put(N.id, string.Concat("road-", J.S(to_542), "-", J.S(k_559))).Put(N.cx, ((J.Gn(A_544, N.cx, ref S[392]) + (ux_549 * t_560)) + (vx_551 * off_561))).Put(N.cy, y_562).Put(N.cz, ((J.Gn(A_544, N.cz, ref S[393]) + (uz_550 * t_560)) + (vz_552 * off_561))).Put(N.R, 5.2d).Put(N.depth, 6d).Put(N.seed, ((40d + (J.Len(ROADS_122) * 10d)) + k_559)).Put(N.wob, 0.12d).Put(N.grass, 1d).Put(N.h, J.F2((_97, x_564, z_565) => (Val)((0.35d * g_26(J.N(x_564), J.N(z_565), 3d))))).Put(N.paths, J.A()).Put(N.road, to_542).Spread((J.Eq(from_541, (Val)("cinder")) ? J.O(L53, 0d, "cinder") : (Val)J.O0()));
_ = J.M(ISLANDS_121, N.push, ref S[394], isl_563);
_ = J.M(J.Get(road_556, N.islets, ref S[395]), N.push, ref S[396], isl_563);
} } }
_ = J.M(ROADS_122, N.push, ref S[397], road_556);
} } }
byId_123 = Lib.Object_fromEntries(J.M(ISLANDS_121, N.map, ref S[398], J.F1((_98, i_566) => J.A(J.Get(i_566, N.id, ref S[399]), i_566))));
REGION_124 = J.O(L54, "reed", "wick", "gliss", "gliss", "gliss", "mum", "mum", "mum", "span", "span", "span", "span", "span", "sway", "sway", "sway", "sway", "sway", "slip", "slip", "slip", "slip", "slip", "lode", "lode", "lode", "trun", "trun", "trun", "trun", "wool", "wool", "wool", "weir", "weir", "weir", "weir", "tind", "tind", "tind", "tind", "year", "year", "year", "ring", "ring", "ring", "roll", "roll", "roll", "tee", "tee", "tee", "bub", "bub", "bub", "cap", "cap", "cap", "echo", "prism", "prism", "prism", "storm", "dune", "bloom", "tide", "rime", "cinder", "clock", "storm", "storm", "spire", "dune", "moon", "moon", "moon", "moon", "bloom", "sun", "home", "tide", "clock", "clock", "rime", "cinder", "cspout", "craft", "chollow", "home", "main", "main", "main", "main", "main", "mist", "mist", "hush", "hush", "hush", "hush", "hush", "arena", "gale", "gale", "gale", "gale", "dusk");
{ Arr t9 = J.It(ROADS_122); for (int it9 = 0; it9 < t9.n; it9++) { Val r_567 = t9.a[it9];
{ { Arr t10 = J.It(J.Get(r_567, N.islets, ref S[400])); for (int it10 = 0; it10 < t10.n; it10++) { Val i_568 = t10.a[it10];
{ _ = J.SetK(REGION_124, J.Get(i_568, N.id, ref S[401]), ("road-" + J.S(J.Get(r_567, N.to, ref S[402]))));
} } }
} } }
LEVELS_126 = (Val)J.A0().Add("home").Add("wick").Add("reed").Add("main").Add("mist").Add("gale").Add("dusk").Add("hush").Add("cinder").Add("cspout").Add("craft").Add("chollow").Add("rime").Add("clock").Add("tide").Add("bloom").Add("moon").Add("dune").Add("storm").Add("prism").Add("echo").Add("cap").Add("bub").Add("tee").Add("roll").Add("ring").Add("year").Add("tind").Add("weir").Add("wool").Add("trun").Add("lode").Add("slip").Add("sway").Add("span").Add("mum").Add("gliss").Add("spire").Add("sun").AddAll(J.M(ROADS_122, N.map, ref S[403], J.F1((_99, r_571) => (Val)(("road-" + J.S(J.Get(r_571, N.to, ref S[404])))))));
CELL_133 = 64d;
NONE_134 = J.A();
near_135 = Val.Null;
LANES_144 = J.A(J.A(MIST_76, J.O(L1, 0d, 0d)), J.A(HUSH_77, J.O(L1, 0d, 0d)), J.A(GALE_78, J.O(L1, 0d, 0d)), J.A(DUSK_79, J.O(L1, 0d, 0d)), J.A(MAIN_29, J.O(L1, 0d, 0d)));
colliders_146 = J.A();
ramps_147 = J.A();
PAL_150 = (Val)J.O0().Put(N.wheat, (Val)new Three.Color(15249980d)).Put(N.autumnGrass, (Val)new Three.Color(12622389d)).Put(N.glissSnow, C_149(14673646d)).Put(N.glissShade, C_149(11451596d)).Put(N.glissIce, C_149(7908560d)).Put(N.glissRock, C_149(6976644d)).Put(N.glissDark, C_149(4081238d)).Put(N.mumGrass, C_149(8298592d)).Put(N.mumClover, C_149(10531946d)).Put(N.mumFlag, C_149(10128504d)).Put(N.mumDark, C_149(4735022d)).Put(N.spanTurf, C_149(9083498d)).Put(N.spanHeather, C_149(9071226d)).Put(N.spanStone, C_149(9077880d)).Put(N.spanDark, C_149(4604476d)).Put(N.swayMoss, C_149(5932100d)).Put(N.swayLoam, C_149(5128240d)).Put(N.swayLeaf, C_149(9072190d)).Put(N.swayDark, C_149(3028518d)).Put(N.slipClay, C_149(11573886d)).Put(N.slipOchre, C_149(12883034d)).Put(N.slipGrey, C_149(9079430d)).Put(N.slipDark, C_149(4865590d)).Put(N.slipGrass, C_149(10135146d)).Put(N.lodeHeath, C_149(8293492d)).Put(N.lodeSlate, C_149(7107202d)).Put(N.lodeRust, C_149(9068108d)).Put(N.lodeDark, C_149(3817034d)).Put(N.trunGrass, C_149(11055204d)).Put(N.trunGravel, C_149(11575434d)).Put(N.trunRust, C_149(10119752d)).Put(N.trunDark, C_149(4867136d)).Put(N.woolGrass, C_149(8830050d)).Put(N.woolHeath, C_149(10783408d)).Put(N.woolStone, C_149(11051670d)).Put(N.woolDark, C_149(5921360d)).Put(N.weirGrass, C_149(6989912d)).Put(N.weirMoss, C_149(4885082d)).Put(N.weirStone, C_149(9080968d)).Put(N.weirDark, C_149(4871248d)).Put(N.tindGrass, C_149(11046986d)).Put(N.tindRust, C_149(9071162d)).Put(N.tindRock, C_149(8022618d)).Put(N.tindDark, C_149(4076074d)).Put(N.yearGrass, C_149(6986328d)).Put(N.yearMoss, C_149(11053160d)).Put(N.yearStone, C_149(10129536d)).Put(N.yearDark, C_149(5918792d)).Put(N.ringGrass, C_149(6982254d)).Put(N.ringMoss, C_149(10135658d)).Put(N.ringStone, C_149(9079456d)).Put(N.ringDark, C_149(4737626d)).Put(N.rollGrass, C_149(8030808d)).Put(N.rollHeath, C_149(9071238d)).Put(N.rollRock, C_149(9341050d)).Put(N.rollDark, C_149(5131332d)).Put(N.teeGrass, C_149(9085000d)).Put(N.teeGold, C_149(14202976d)).Put(N.teeClay, C_149(12089422d)).Put(N.teeDark, C_149(5925428d)).Put(N.bubSand, C_149(14208176d)).Put(N.bubCoral, C_149(14715530d)).Put(N.bubTeal, C_149(4889248d)).Put(N.capMoss, C_149(4876878d)).Put(N.capDark, C_149(3030582d)).Put(N.capLilac, C_149(9071258d)).Put(N.sage, C_149(8034950d)).Put(N.sageD, C_149(5139034d)).Put(N.mistStone, C_149(12108992d)).Put(N.amethyst, C_149(8022682d)).Put(N.amethystD, C_149(5128816d)).Put(N.prismTeal, C_149(5941416d)).Put(N.slate, C_149(6976644d)).Put(N.slateDark, C_149(4870754d)).Put(N.stormMoss, C_149(4880986d)).Put(N.sand, C_149(14201978d)).Put(N.sandDark, C_149(11569752d)).Put(N.moonDust, C_149(8290962d)).Put(N.moonDark, C_149(4869730d)).Put(N.moonPale, C_149(11054268d)).Put(N.jungle, C_149(4168250d)).Put(N.jungleB, C_149(2914880d)).Put(N.earth, C_149(10119738d)).Put(N.sunStone, C_149(12092490d)).Put(N.sunVein, C_149(10115626d)).Put(N.sunPath, C_149(14465152d)).Put(N.grassA, C_149(6270524d)).Put(N.grassB, C_149(9424458d)).Put(N.grassC, C_149(4166992d)).Put(N.path, C_149(14268796d)).Put(N.sand, C_149(15128224d)).Put(N.rock, C_149(9273208d)).Put(N.rockDark, C_149(5984608d)).Put(N.rockWarm, C_149(11569770d)).Put(N.flower, C_149(15911244d)).Put(N.mud, C_149(11048826d)).Put(N.reed, C_149(5216874d)).Put(N.basalt, C_149(4866640d)).Put(N.basaltDark, C_149(3024948d)).Put(N.glass, C_149(6970000d)).Put(N.ash, C_149(10128000d)).Put(N.snow, C_149(15660026d)).Put(N.snowShade, C_149(12899046d)).Put(N.iceRock, C_149(6714252d)).Put(N.frostPath, C_149(11452374d)).Put(N.lakeIce, C_149(9417424d)).Put(N.wetSand, C_149(11049072d)).Put(N.seabed, C_149(5208696d)).Put(N.shoreRock, C_149(8026754d)).Put(N.weed, C_149(4160082d)).Put(N.moss, C_149(7311162d)).Put(N.mossDark, C_149(5007916d)).Put(N.bark, C_149(6965808d)).Put(N.brass, C_149(13146696d));
tmpC_152 = (Val)new Three.Color();
FOREST_154 = J.O(L55, J.O(L56, M_flora.SUMMER_26, M_flora.EVERGREEN_25, 5d), J.O(L56, M_flora.AUTUMN_24, M_flora.EVERGREEN_25, 5d), J.O(L56, J.A(5216882d, 5941380d, 7319690d, 9224346d), J.A(3107418d, 3832422d), 3d), J.O(L56, J.A(7314010d, 9087072d, 5933670d), M_flora.EVERGREEN_25, 3d), J.O(L56, J.A(14190122d, 13130280d, 14723130d, 11028522d), M_flora.EVERGREEN_25, 6d), J.O(L56, J.A(11057226d, 9416784d, 13678672d), J.A(4160080d, 4883800d, 5933648d), 2d), J.O(L56, J.A(12611752d, 14190768d, 10119352d, 14721192d), J.A(4872838d, 5921418d), 5d), J.O(L56, J.A(15778000d, 15257824d, 14201048d), J.A(5925504d, 6977680d), 3d));
GROUND_OF_155 = J.O(L57, "sand", "sand", "snow", "snow", "rock", "rock", "rock", "rock", "dust");
FULL_156 = Lib.New_Set(J.A("home", "keep", "main", "perch", "step1", "step2", "crown"));
world_161 = J.O(L58, Val.Null, Val.Null, Val.Null, J.A(), J.A());
FA_162 = J.O(L59, 0d, 0d, 0d, 0d, 0d);
return default(Val);
}
public static Val rng_19(double seed_171) { return Lib.Quick_dice(seed_171);
}
public static Val hash2_23(double x_172, double z_173) { double k_174 = (double)(J.I((double)((uint)J.I((double)(J.I(Lib.Imul(x_172, 73856093d)) ^ J.I(Lib.Imul(z_173, 19349663d)))) >> (J.I(7d) & 31))) & J.I(16383d));
if ((J.Eq(J.At(HX_20, k_174), (Val)(x_172)) && J.Eq(J.At(HZ_21, k_174), (Val)(z_173)))) { return J.At(HV_22, k_174);
}
double s_175 = (Lib.Sin(((x_172 * 127.1d) + (z_173 * 311.7d))) * 43758.5453d);
_ = J.SetK(HX_20, k_174, x_172);
_ = J.SetK(HZ_21, k_174, z_173);
return J.SetK(HV_22, k_174, (s_175 - Math.Floor(s_175)));
}
public static Val vnoise_24(double x_176, double z_177) { double xi_178 = Math.Floor(x_176);
double zi_179 = Math.Floor(z_177);
double fx_180 = (x_176 - xi_178);
double fz_181 = (z_177 - zi_179);
_ = (fx_180 = ((fx_180 * fx_180) * (3d - (2d * fx_180))));
_ = (fz_181 = ((fz_181 * fz_181) * (3d - (2d * fz_181))));
Val a_182 = hash2_23(xi_178, zi_179);
Val b_183 = hash2_23((xi_178 + 1d), zi_179);
Val c_184 = hash2_23(xi_178, (zi_179 + 1d));
Val d_185 = hash2_23((xi_178 + 1d), (zi_179 + 1d));
return J.Add(J.Add(J.Add(a_182, (Val)(((J.N(b_183) - J.N(a_182)) * fx_180))), (Val)(((J.N(c_184) - J.N(a_182)) * fz_181))), (Val)(((J.N(J.Add((Val)(((J.N(a_182) - J.N(b_183)) - J.N(c_184))), d_185)) * fx_180) * fz_181)));
}
public static double fbm_25(double x_186, double z_187) { return J.N(Lib.Quick_fbm(x_186, z_187));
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
double dz_207 = Math.Abs((z_205 - J.Zn(YR_87, ref S[405])));
double dp_208 = Lib.Hypot((x_204 - J.Xn(J.Get(YR_87, N.pond, ref S[406]), ref S[407])), (z_205 - J.Zn(J.Get(YR_87, N.pond, ref S[408]), ref S[409])));
Val y_209 = J.Add(J.Get(YR_87, N.@base, ref S[410]), (Val)(((((((fbm_25(((x_204 * 0.06d) + 3d), ((z_205 * 0.06d) + 9d)) - 0.5d) * 1.6d) * sstep_27(6d, 14d, d_206)) * (1d - sstep_27(30d, 40d, d_206))) * sstep_27(J.N(J.Add(J.Get(YR_87, N.edge, ref S[411]), (Val)(1d))), J.N(J.Add(J.Get(YR_87, N.edge, ref S[412]), (Val)(6d))), dz_207)) * sstep_27((J.Gn(J.Get(YR_87, N.pond, ref S[413]), N.r, ref S[414]) + 2d), (J.Gn(J.Get(YR_87, N.pond, ref S[415]), N.r, ref S[416]) + 6d), dp_208))));
_ = (y_209 = J.Add(y_209, (Val)((J.N(J.Get(J.Get(YR_87, N.mesa, ref S[417]), N.h, ref S[418])) * (1d - sstep_27(J.Gn(J.Get(YR_87, N.mesa, ref S[419]), N.r, ref S[420]), (J.Gn(J.Get(YR_87, N.mesa, ref S[421]), N.r, ref S[422]) + 1.2d), Lib.Hypot((x_204 - J.Xn(J.Get(YR_87, N.mesa, ref S[423]), ref S[424])), (z_205 - J.Zn(J.Get(YR_87, N.mesa, ref S[425]), ref S[426])))))))));
_ = (y_209 = J.Add(y_209, (Val)((J.N(J.Get(J.Get(YR_87, N.wall, ref S[427]), N.h, ref S[428])) * (1d - sstep_27(J.Gn(J.Get(YR_87, N.wall, ref S[429]), N.r, ref S[430]), (J.Gn(J.Get(YR_87, N.wall, ref S[431]), N.r, ref S[432]) + 1.2d), Lib.Hypot((x_204 - J.Xn(J.Get(YR_87, N.wall, ref S[433]), ref S[434])), (z_205 - J.Zn(J.Get(YR_87, N.wall, ref S[435]), ref S[436])))))))));
double pk_210 = (1d - sstep_27(J.Gn(J.Get(YR_87, N.pond, ref S[437]), N.r, ref S[438]), (J.Gn(J.Get(YR_87, N.pond, ref S[439]), N.r, ref S[440]) + 2d), dp_208));
if ((pk_210 > 0d)) { _ = (y_209 = (J.N(y_209) - (J.Gn(J.Get(YR_87, N.pond, ref S[441]), N.deep, ref S[442]) * pk_210)));
if (J.T(J.Get(YR_87, N.pondIce, ref S[443]))) { _ = (y_209 = (Val)(Lib.Max(J.N(y_209), J.Gn(YR_87, N.iceY, ref S[444]))));
}
}
if ((x_204 < (J.Gn(YR_87, N.x1, ref S[446]) + 1.5d))) { double k_211 = ((1d - sstep_27(J.Gn(YR_87, N.half, ref S[447]), J.N(J.Get(YR_87, N.edge, ref S[448])), dz_207)) * (1d - sstep_27(J.Gn(YR_87, N.x1, ref S[449]), (J.Gn(YR_87, N.x1, ref S[450]) + 1.5d), x_204)));
if ((k_211 > 0d)) { _ = (y_209 = (J.N(y_209) - (J.Gn(YR_87, N.deep, ref S[451]) * k_211)));
if ((J.T(J.At(J.Get(YR_87, N.ice, ref S[452]), Lib.Max(0d, Math.Floor(((x_204 - J.Gn(YR_87, N.x0, ref S[453])) / 10d))))) && (dz_207 < J.N(J.Add(J.Get(YR_87, N.edge, ref S[455]), (Val)(0.2d)))))) { _ = (y_209 = (Val)(Lib.Max(J.N(y_209), J.Gn(YR_87, N.iceY, ref S[456]))));
}
}
}
return y_209;
}
public static bool yearWet_89(double x_212, double z_213) { return (((x_212 < (J.Gn(YR_87, N.x1, ref S[458]) + 1d)) && (Math.Abs((z_213 - J.Zn(YR_87, ref S[461]))) < J.N(J.Add(J.Get(YR_87, N.edge, ref S[462]), (Val)(0.4d))))) || (Lib.Hypot((x_212 - J.Xn(J.Get(YR_87, N.pond, ref S[469]), ref S[470])), (z_213 - J.Zn(J.Get(YR_87, N.pond, ref S[471]), ref S[472]))) < (J.Gn(J.Get(YR_87, N.pond, ref S[473]), N.r, ref S[474]) + 1.6d)));
}
public static Val woolH_93(double x_214, double z_215) { Val M_216 = J.Get(WO_92, N.mesa, ref S[475]);
Val C_217 = J.Get(WO_92, N.crag, ref S[476]);
double dm_218 = Lib.Hypot((x_214 - J.Xn(M_216, ref S[477])), (z_215 - J.Zn(M_216, ref S[478])));
double dc_219 = Lib.Hypot((x_214 - J.Xn(C_217, ref S[479])), (z_215 - J.Zn(C_217, ref S[480])));
Val y_220 = J.Add(J.Get(WO_92, N.@base, ref S[481]), (Val)((((((((fbm_25(((x_214 * 0.05d) + 11d), ((z_215 * 0.05d) + 4d)) - 0.5d) * 3.2d) * sstep_27(4d, 10d, Lib.Hypot((x_214 - J.Xn(J.Get(WO_92, N.heart, ref S[482]), ref S[483])), (z_215 - J.Zn(J.Get(WO_92, N.heart, ref S[484]), ref S[485]))))) * (1d - sstep_27(34d, 42d, Lib.Hypot(x_214, z_215)))) * sstep_27(J.N(J.Add(J.Get(M_216, N.tr, ref S[486]), (Val)(0.5d))), J.N(J.Add(J.Get(M_216, N.tr, ref S[487]), (Val)(4d))), dm_218)) * sstep_27((J.Gn(C_217, N.r, ref S[488]) + 1d), (J.Gn(C_217, N.r, ref S[489]) + 4d), dc_219)) * sstep_27(2d, 5d, Lib.Hypot((x_214 - J.Xn(J.Get(WO_92, N.rampA, ref S[490]), ref S[491])), (z_215 - J.Zn(J.Get(WO_92, N.rampA, ref S[492]), ref S[493])))))));
_ = (y_220 = (Val)(Lib.Max(Lib.Max(Lib.Max(J.N(y_220), (J.Gn(M_216, N.th, ref S[494]) * (1d - sstep_27(J.N(J.Get(M_216, N.tr, ref S[495])), J.N(J.Add(J.Get(M_216, N.tr, ref S[496]), (Val)(0.6d))), dm_218)))), (J.N(J.Get(M_216, N.h, ref S[497])) * (1d - sstep_27(J.Gn(M_216, N.r, ref S[498]), (J.Gn(M_216, N.r, ref S[499]) + 0.3d), dm_218)))), (J.N(J.Get(C_217, N.h, ref S[500])) * (1d - sstep_27(J.Gn(C_217, N.r, ref S[501]), (J.Gn(C_217, N.r, ref S[502]) + 0.6d), dc_219))))));
{ Val A_221 = J.Get(WO_92, N.rampA, ref S[503]);
Val B_222 = J.Get(WO_92, N.rampB, ref S[504]);
double dx_223 = (J.Xn(B_222, ref S[505]) - J.Xn(A_221, ref S[506]));
double dz_224 = (J.Zn(B_222, ref S[507]) - J.Zn(A_221, ref S[508]));
double L2_225 = ((dx_223 * dx_223) + (dz_224 * dz_224));
double t_226 = ((((x_214 - J.Xn(A_221, ref S[509])) * dx_223) + ((z_215 - J.Zn(A_221, ref S[510])) * dz_224)) / L2_225);
if (((t_226 > (-0.05d)) && (t_226 < 1.1d))) { double tc_227 = Lib.Max(0d, Lib.Min(1d, t_226));
double lat_228 = Lib.Hypot(((x_214 - J.Xn(A_221, ref S[511])) - (dx_223 * tc_227)), ((z_215 - J.Zn(A_221, ref S[512])) - (dz_224 * tc_227)));
double w_229 = (1d - sstep_27(1.5d, 2.1d, lat_228));
_ = (y_220 = (Val)(Lib.Max(J.N(y_220), J.N(J.Add(y_220, (Val)(((J.N(J.Add(J.Get(WO_92, N.@base, ref S[513]), (Val)(((J.Gn(M_216, N.th, ref S[514]) - J.N(J.Get(WO_92, N.@base, ref S[515]))) * tc_227)))) - J.N(y_220)) * w_229)))))));
}
}
return y_220;
}
public static double lodeH_96(double x_230, double z_231) { Val C_232 = J.Get(LD_95, N.court, ref S[516]);
Val K_233 = J.Get(LD_95, N.crag, ref S[517]);
Val A_234 = J.Get(LD_95, N.arch, ref S[518]);
Val Gd_235 = J.Get(LD_95, N.guard, ref S[519]);
double dc_236 = Lib.Max(Math.Abs((x_230 - J.Xn(C_232, ref S[520]))), Math.Abs((z_231 - J.Zn(C_232, ref S[521]))));
double dg_237 = Lib.Hypot((x_230 - J.Xn(Gd_235, ref S[522])), (z_231 - J.Zn(Gd_235, ref S[523])));
double dk_238 = Lib.Hypot((x_230 - J.Xn(K_233, ref S[524])), (z_231 - J.Zn(K_233, ref S[525])));
Val y_239 = J.Add(J.Get(LD_95, N.@base, ref S[526]), (Val)((((fbm_25(((x_230 * 0.05d) + 11d), ((z_231 * 0.05d) + 41d)) - 0.5d) * 1.4d) * (1d - sstep_27(34d, 42d, Lib.Hypot(x_230, z_231))))));
{ Arr t11 = (kept275 ??= J.It(J.A(J.A((-4d), (-6d), 4d, 1.8d), J.A(6d, (-24d), 3.5d, 1.6d), J.A(34d, 20d, 3d, 1.4d), J.A((-10d), 34d, 3d, 1.2d)))); for (int it11 = 0; it11 < t11.n; it11++) { Val kx_240 = J.At(t11.a[it11], 0d);
Val kz_241 = J.At(t11.a[it11], 1d);
Val kr_242 = J.At(t11.a[it11], 2d);
Val kh_243 = J.At(t11.a[it11], 3d);
{ _ = (y_239 = J.Add(y_239, (Val)((J.N(kh_243) * (1d - sstep_27((J.N(kr_242) * 0.4d), J.N(kr_242), Lib.Hypot((x_230 - J.N(kx_240)), (z_231 - J.N(kz_241)))))))));
} } }
_ = (y_239 = J.Add(y_239, (Val)(((J.N(J.Get(LD_95, N.@base, ref S[527])) - J.N(y_239)) * (1d - sstep_27((J.Gn(C_232, N.half, ref S[528]) + 1d), (J.Gn(C_232, N.half, ref S[529]) + 4d), dc_236))))));
_ = (y_239 = J.Add(y_239, (Val)((((J.N(J.Get(LD_95, N.@base, ref S[530])) - J.N(y_239)) * (1d - sstep_27(8d, 11d, dg_237))) * 0.85d))));
_ = (y_239 = J.Add(y_239, (Val)(((J.N(J.Get(LD_95, N.@base, ref S[531])) - J.N(y_239)) * (1d - sstep_27(5d, 8d, Lib.Hypot((x_230 - J.Xn(A_234, ref S[532])), (z_231 - J.Zn(A_234, ref S[533])))))))));
_ = (y_239 = J.Add(y_239, (Val)(((J.N(J.Get(LD_95, N.@base, ref S[534])) - J.N(y_239)) * (1d - sstep_27((J.Gn(K_233, N.r, ref S[535]) + 1d), (J.Gn(K_233, N.r, ref S[536]) + 5d), dk_238))))));
return Lib.Max(J.N(y_239), J.N(J.Add(J.Get(LD_95, N.@base, ref S[537]), (Val)((J.N(J.Get(K_233, N.h, ref S[538])) * (1d - sstep_27(J.Gn(K_233, N.r, ref S[539]), (J.Gn(K_233, N.r, ref S[540]) + 0.25d), dk_238)))))));
}
public static double slipH_98(double x_244, double z_245) { Val M_246 = J.Get(SD_97, N.mesa, ref S[541]);
double dm_247 = Lib.Hypot((x_244 - J.Xn(M_246, ref S[542])), (z_245 - J.Zn(M_246, ref S[543])));
Val y_248 = J.Add(J.Get(SD_97, N.@base, ref S[544]), (Val)((((fbm_25(((x_244 * 0.06d) + 31d), ((z_245 * 0.06d) + 7d)) - 0.5d) * 1.6d) * (1d - sstep_27(34d, 42d, Lib.Hypot(x_244, z_245))))));
{ Arr t12 = (kept276 ??= J.It(J.A(J.A((-14d), (-6d), 3.4d), J.A(4d, 6d, 2.6d), J.A((-26d), 14d, 3d), J.A(18d, 30d, 2.4d), J.A((-6d), (-22d), 2.8d)))); for (int it12 = 0; it12 < t12.n; it12++) { Val kx_250 = J.At(t12.a[it12], 0d);
Val kz_251 = J.At(t12.a[it12], 1d);
Val kr_252 = J.At(t12.a[it12], 2d);
{ _ = (y_248 = (J.N(y_248) - (0.9d * (1d - sstep_27((J.N(kr_252) * 0.5d), J.N(kr_252), Lib.Hypot((x_244 - J.N(kx_250)), (z_245 - J.N(kz_251))))))));
} } }
{ Arr t13 = J.It(J.Get(SD_97, N.flat, ref S[545])); for (int it13 = 0; it13 < t13.n; it13++) { Val fx_253 = J.At(t13.a[it13], 0d);
Val fz_254 = J.At(t13.a[it13], 1d);
Val fr_255 = J.At(t13.a[it13], 2d);
{ _ = (y_248 = J.Add(y_248, (Val)(((J.N(J.Get(SD_97, N.@base, ref S[546])) - J.N(y_248)) * (1d - sstep_27((J.N(fr_255) * 0.7d), J.N(fr_255), Lib.Hypot((x_244 - J.N(fx_253)), (z_245 - J.N(fz_254)))))))));
} } }
Val Gd_249 = J.Get(SD_97, N.guard, ref S[547]);
_ = (y_248 = J.Add(y_248, (Val)((((J.N(J.Get(SD_97, N.@base, ref S[548])) - J.N(y_248)) * (1d - sstep_27(9d, 12d, Lib.Hypot((x_244 - J.Xn(Gd_249, ref S[549])), (z_245 - J.Zn(Gd_249, ref S[550])))))) * 0.9d))));
return Lib.Max(J.N(y_248), J.N(J.Add(J.Get(SD_97, N.@base, ref S[551]), (Val)((J.N(J.Get(M_246, N.h, ref S[552])) * (1d - sstep_27(J.Gn(M_246, N.r, ref S[553]), (J.Gn(M_246, N.r, ref S[554]) + 0.25d), dm_247)))))));
}
public static bool mumBare_101(double lx_256, double lz_257) { double x_258 = default(double);
double z_259 = default(double);
x_258 = (lx_256 * SC_28);
z_259 = (lz_257 * SC_28);
if (J.T(J.M(MUM_BARE_100, N.some, ref S[555], J.F1((_113, p113_0) => { Val x0_260 = J.At(p113_0, 0d);
Val x1_261 = J.At(p113_0, 1d);
Val z0_262 = J.At(p113_0, 2d);
Val z1_263 = J.At(p113_0, 3d);
return (Val)(((((x_258 > (J.N(x0_260) - 0.6d)) && (x_258 < J.N(J.Add(x1_261, (Val)(0.6d))))) && (z_259 > (J.N(z0_262) - 0.6d))) && (z_259 < J.N(J.Add(z1_263, (Val)(0.6d)))))); })))) { return true;
}
return ((Lib.Hypot((x_258 - 48d), (z_259 + 9.6d)) < 10.6d) || (Lib.Hypot((x_258 + 35.2d), (z_259 + 24d)) < 15d));
}
public static double mumH_102(double x_264, double z_265) { Val T_266 = J.Get(MF_99, N.tor, ref S[556]);
Val y_267 = J.Add(J.Get(MF_99, N.@base, ref S[557]), (Val)((((fbm_25(((x_264 * 0.05d) + 71d), ((z_265 * 0.05d) + 29d)) - 0.5d) * 2d) * (1d - sstep_27(34d, 42d, Lib.Hypot(x_264, z_265))))));
{ Arr t15 = J.It(J.Get(MF_99, N.flat, ref S[558])); for (int it15 = 0; it15 < t15.n; it15++) { Val fx_268 = J.At(t15.a[it15], 0d);
Val fz_269 = J.At(t15.a[it15], 1d);
Val fr_270 = J.At(t15.a[it15], 2d);
{ _ = (y_267 = J.Add(y_267, (Val)(((J.N(J.Get(MF_99, N.@base, ref S[559])) - J.N(y_267)) * (1d - sstep_27((J.N(fr_270) * 0.7d), J.N(fr_270), Lib.Hypot((x_264 - J.N(fx_268)), (z_265 - J.N(fz_269)))))))));
} } }
return Lib.Max(J.N(y_267), J.N(J.Add(J.Get(MF_99, N.@base, ref S[560]), (Val)((J.N(J.Get(T_266, N.h, ref S[561])) * (1d - sstep_27(J.Gn(T_266, N.r, ref S[562]), (J.Gn(T_266, N.r, ref S[563]) + 0.25d), Lib.Hypot((x_264 - J.Xn(T_266, ref S[564])), (z_265 - J.Zn(T_266, ref S[565]))))))))));
}
public static Val glissRect_105(Val R_273) { Val had_274 = J.GetK(glissRects_104, R_273);
if (J.T(had_274)) { return had_274;
}
Val r_275 = J.GetK(J.Get(GL_103, N.rinks, ref S[566]), R_273);
double w_276 = (J.Len(J.At(J.Get(r_275, N.rows, ref S[567]), 0d)) * J.Gn(GL_103, N.CS, ref S[568]));
double h_277 = (J.Len(J.Get(r_275, N.rows, ref S[569])) * J.Gn(GL_103, N.CS, ref S[570]));
return J.SetK(glissRects_104, R_273, J.O(L31, J.Get(r_275, N.x0, ref S[571]), (J.Gn(r_275, N.x0, ref S[572]) + w_276), J.Get(r_275, N.z0, ref S[573]), (J.Gn(r_275, N.z0, ref S[574]) + h_277)));
}
public static double glissMere_106(double x_278, double z_279) { Val M_280 = J.Get(GL_103, N.mere, ref S[575]);
double d_281 = ((Lib.Hypot((x_278 / J.Gn(M_280, N.ax, ref S[576])), ((z_279 - J.Zn(M_280, ref S[577])) / J.Gn(M_280, N.az, ref S[578]))) - 1d) * Lib.Min(J.Gn(M_280, N.ax, ref S[579]), J.Gn(M_280, N.az, ref S[580])));
{ Arr t16 = (kept277 ??= J.It(J.A("east", "north", "lead", "arena"))); for (int it16 = 0; it16 < t16.n; it16++) { Val k_282 = t16.a[it16];
{ Val R_283 = glissRect_105(k_282);
_ = (d_281 = Lib.Min(d_281, Lib.Max(Lib.Max(Lib.Max(((J.Gn(R_283, N.x0, ref S[581]) - 1.5d) - x_278), ((x_278 - J.Gn(R_283, N.x1, ref S[582])) - 1.5d)), ((J.Gn(R_283, N.z0, ref S[583]) - 1.5d) - z_279)), ((z_279 - J.Gn(R_283, N.z1, ref S[584])) - 1.5d))));
} } }
return d_281;
}
public static bool glissOnIce_107(double x_284, double z_285) { return (glissMere_106((x_284 - J.Xn(GLISS_54, ref S[587])), (z_285 - J.Zn(GLISS_54, ref S[588]))) < 0.5d);
}
public static Val glissH_108(double lx_286, double lz_287) { double x_288 = (lx_286 * SC_28);
double z_289 = (lz_287 * SC_28);
double r_290 = Lib.Hypot(x_288, z_289);
Val y_291 = J.Add(J.Get(GL_103, N.@base, ref S[589]), (Val)(((((fbm_25(((lx_286 * 0.06d) + 13d), ((lz_287 * 0.06d) + 41d)) - 0.5d) * 2.6d) * sstep_27(6d, 12d, Lib.Hypot((x_288 - J.Xn(J.Get(GL_103, N.heart, ref S[590]), ref S[591])), (z_289 - J.Zn(J.Get(GL_103, N.heart, ref S[592]), ref S[593]))))) * (1d - sstep_27(64d, 76d, r_290)))));
_ = (y_291 = J.Add(y_291, (Val)((((3.2d * g_26((x_288 + 30d), (z_289 + 66d), 7d)) + (2.6d * g_26((x_288 - 58d), (z_289 + 40d), 6d))) + (2.2d * g_26((x_288 - 64d), (z_289 - 30d), 5d))))));
_ = (y_291 = J.Add(J.Get(GL_103, N.ice, ref S[594]), (Val)(((J.N(y_291) - J.N(J.Get(GL_103, N.ice, ref S[595]))) * sstep_27(0d, 5d, glissMere_106(x_288, z_289))))));
Val H_292 = glissRect_105((Val)("ivo"));
Val D_293 = J.Get(GL_103, N.dock, ref S[596]);
{ Arr t17 = J.It(J.A(J.A(H_292, J.Get(GL_103, N.@base, ref S[597])), J.A(D_293, J.Get(GL_103, N.deck, ref S[598])))); for (int it17 = 0; it17 < t17.n; it17++) { Val Q_294 = J.At(t17.a[it17], 0d);
Val lv_295 = J.At(t17.a[it17], 1d);
{ double d_296 = Lib.Max(Lib.Max(Lib.Max((J.Gn(Q_294, N.x0, ref S[599]) - x_288), (x_288 - J.Gn(Q_294, N.x1, ref S[600]))), (J.Gn(Q_294, N.z0, ref S[601]) - z_289)), (z_289 - J.Gn(Q_294, N.z1, ref S[602])));
_ = (y_291 = J.Add(lv_295, (Val)(((J.N(y_291) - J.N(lv_295)) * sstep_27(1d, 4d, d_296)))));
} } }
return y_291;
}
public static double spanH_110(double x_297, double z_298) { Val M_299 = J.Get(SP_109, N.mesa, ref S[603]);
Val Cg_300 = J.Get(SP_109, N.crag, ref S[604]);
Val Hl_301 = J.Get(SP_109, N.hill, ref S[605]);
Val y_302 = J.Add(J.Get(SP_109, N.@base, ref S[606]), (Val)((((fbm_25(((x_297 * 0.05d) + 51d), ((z_298 * 0.05d) + 17d)) - 0.5d) * 2.2d) * (1d - sstep_27(34d, 42d, Lib.Hypot(x_297, z_298))))));
{ Arr t18 = J.It(J.Get(SP_109, N.flat, ref S[607])); for (int it18 = 0; it18 < t18.n; it18++) { Val fx_304 = J.At(t18.a[it18], 0d);
Val fz_305 = J.At(t18.a[it18], 1d);
Val fr_306 = J.At(t18.a[it18], 2d);
{ _ = (y_302 = J.Add(y_302, (Val)(((J.N(J.Get(SP_109, N.@base, ref S[608])) - J.N(y_302)) * (1d - sstep_27((J.N(fr_306) * 0.7d), J.N(fr_306), Lib.Hypot((x_297 - J.N(fx_304)), (z_298 - J.N(fz_305)))))))));
} } }
double dh_303 = Lib.Hypot((x_297 - J.Xn(Hl_301, ref S[609])), (z_298 - J.Zn(Hl_301, ref S[610])));
if ((dh_303 < J.Gn(Hl_301, N.r, ref S[612]))) { _ = (y_302 = (Val)(Lib.Max(J.N(y_302), J.N(J.Add(J.Get(SP_109, N.@base, ref S[613]), (Val)((J.N(J.Get(Hl_301, N.h, ref S[614])) * (0.5d + (0.5d * Lib.Cos(((Math.PI * dh_303) / J.Gn(Hl_301, N.r, ref S[615]))))))))))));
}
_ = (y_302 = (Val)(Lib.Max(J.N(y_302), J.N(J.Add(J.Get(SP_109, N.@base, ref S[616]), (Val)((J.N(J.Get(M_299, N.h, ref S[617])) * (1d - sstep_27(J.Gn(M_299, N.r, ref S[618]), (J.Gn(M_299, N.r, ref S[619]) + 0.25d), Lib.Hypot((x_297 - J.Xn(M_299, ref S[620])), (z_298 - J.Zn(M_299, ref S[621]))))))))))));
return Lib.Max(J.N(y_302), J.N(J.Add(J.Get(SP_109, N.@base, ref S[622]), (Val)((J.N(J.Get(Cg_300, N.h, ref S[623])) * (1d - sstep_27(J.Gn(Cg_300, N.r, ref S[624]), (J.Gn(Cg_300, N.r, ref S[625]) + 0.25d), Lib.Hypot((x_297 - J.Xn(Cg_300, ref S[626])), (z_298 - J.Zn(Cg_300, ref S[627]))))))))));
}
public static Val swayH_112(double x_307, double z_308) { Val y_309 = J.Add(J.Get(SW_111, N.@base, ref S[628]), (Val)((((fbm_25(((x_307 * 0.05d) + 11d), ((z_308 * 0.05d) + 3d)) - 0.5d) * 2d) * (1d - sstep_27(34d, 42d, Lib.Hypot(x_307, z_308))))));
{ Arr t19 = (kept278 ??= J.It(J.A(J.A((-6d), 8d, 0.6d), J.A(12d, 14d, 2.1d), J.A((-28d), (-4d), 1.2d), J.A(8d, (-26d), 2.6d), J.A(30d, 24d, 0.3d)))); for (int it19 = 0; it19 < t19.n; it19++) { Val rx_310 = J.At(t19.a[it19], 0d);
Val rz_311 = J.At(t19.a[it19], 1d);
Val ra_312 = J.At(t19.a[it19], 2d);
{ double dx_313 = (x_307 - J.N(rx_310));
double dz_314 = (z_308 - J.N(rz_311));
double along_315 = ((dx_313 * Lib.Cos(J.N(ra_312))) + (dz_314 * Lib.Sin(J.N(ra_312))));
double across_316 = (((-dx_313) * Lib.Sin(J.N(ra_312))) + (dz_314 * Lib.Cos(J.N(ra_312))));
_ = (y_309 = J.Add(y_309, (Val)(((0.7d * (1d - sstep_27(0.4d, 1.4d, Math.Abs(across_316)))) * (1d - sstep_27(4d, 9d, Math.Abs(along_315)))))));
} } }
{ Arr t20 = J.It(J.Get(SW_111, N.flat, ref S[629])); for (int it20 = 0; it20 < t20.n; it20++) { Val fx_317 = J.At(t20.a[it20], 0d);
Val fz_318 = J.At(t20.a[it20], 1d);
Val fr_319 = J.At(t20.a[it20], 2d);
{ _ = (y_309 = J.Add(y_309, (Val)(((J.N(J.Get(SW_111, N.@base, ref S[630])) - J.N(y_309)) * (1d - sstep_27((J.N(fr_319) * 0.7d), J.N(fr_319), Lib.Hypot((x_307 - J.N(fx_317)), (z_308 - J.N(fz_318)))))))));
} } }
return y_309;
}
public static double trunH_113(double x_320, double z_321) { Val M_322 = J.Get(TR_94, N.mesa, ref S[631]);
Val D_323 = J.Get(TR_94, N.depot, ref S[632]);
double dm_324 = Lib.Hypot((x_320 - J.Xn(M_322, ref S[633])), (z_321 - J.Zn(M_322, ref S[634])));
double dd_325 = Lib.Hypot((x_320 - J.Xn(D_323, ref S[635])), (z_321 - J.Zn(D_323, ref S[636])));
Val y_326 = J.Add(J.Get(TR_94, N.@base, ref S[637]), (Val)(((((fbm_25(((x_320 * 0.04d) + 31d), ((z_321 * 0.04d) + 7d)) - 0.5d) * 1.1d) * (1d - sstep_27(34d, 42d, Lib.Hypot(x_320, z_321)))) * sstep_27((J.Gn(M_322, N.r, ref S[638]) + 1d), (J.Gn(M_322, N.r, ref S[639]) + 4d), dm_324))));
_ = (y_326 = J.Add(y_326, (Val)((J.N(J.Get(D_323, N.h, ref S[640])) * (1d - sstep_27(J.Gn(D_323, N.r0, ref S[641]), J.N(J.Get(D_323, N.r1, ref S[642])), dd_325))))));
return Lib.Max(J.N(y_326), (J.N(J.Get(M_322, N.h, ref S[643])) * (1d - sstep_27(J.Gn(M_322, N.r, ref S[644]), (J.Gn(M_322, N.r, ref S[645]) + 0.3d), dm_324))));
}
public static Val weirH_114(double x_327, double z_328) { double d_329 = Lib.Hypot((x_327 - J.Xn(J.Get(WF_91, N.c, ref S[646]), ref S[647])), (z_328 - J.Zn(J.Get(WF_91, N.c, ref S[648]), ref S[649])));
Val y_330 = J.Add(J.Get(WF_91, N.@base, ref S[650]), (Val)(((((fbm_25(((x_327 * 0.06d) + 3d), ((z_328 * 0.06d) + 9d)) - 0.5d) * 1.4d) * sstep_27((J.Gn(J.Get(WF_91, N.t1, ref S[651]), N.r, ref S[652]) + 2d), (J.Gn(J.Get(WF_91, N.t1, ref S[653]), N.r, ref S[654]) + 6d), d_329)) * (1d - sstep_27(36d, 42d, Lib.Hypot(x_327, z_328))))));
_ = (y_330 = J.Add(y_330, (Val)(((J.N(J.Get(J.Get(WF_91, N.t1, ref S[655]), N.h, ref S[656])) - J.N(J.Get(WF_91, N.@base, ref S[657]))) * (1d - sstep_27(J.Gn(J.Get(WF_91, N.t1, ref S[658]), N.r, ref S[659]), (J.Gn(J.Get(WF_91, N.t1, ref S[660]), N.r, ref S[661]) + 0.8d), d_329))))));
_ = (y_330 = J.Add(y_330, (Val)(((J.N(J.Get(J.Get(WF_91, N.sum, ref S[662]), N.h, ref S[663])) - J.N(J.Get(J.Get(WF_91, N.t1, ref S[664]), N.h, ref S[665]))) * (1d - sstep_27(J.Gn(J.Get(WF_91, N.sum, ref S[666]), N.r, ref S[667]), (J.Gn(J.Get(WF_91, N.sum, ref S[668]), N.r, ref S[669]) + 0.8d), d_329))))));
return y_330;
}
public static Val tindH_115(double x_331, double z_332) { Val y_333 = J.Add(J.Get(TF_90, N.@base, ref S[670]), (Val)(((((fbm_25(((x_331 * 0.05d) + 7d), ((z_332 * 0.05d) + 2d)) - 0.5d) * 2.4d) * sstep_27(5d, 12d, Lib.Hypot((x_331 - J.Xn(J.Get(TF_90, N.heart, ref S[671]), ref S[672])), (z_332 - J.Zn(J.Get(TF_90, N.heart, ref S[673]), ref S[674]))))) * (1d - sstep_27(34d, 42d, Lib.Hypot(x_331, z_332))))));
_ = (y_333 = J.Add(y_333, (Val)((J.N(J.Get(J.Get(TF_90, N.mesa, ref S[675]), N.h, ref S[676])) * (1d - sstep_27(J.Gn(J.Get(TF_90, N.mesa, ref S[677]), N.r, ref S[678]), (J.Gn(J.Get(TF_90, N.mesa, ref S[679]), N.r, ref S[680]) + 1.2d), Lib.Hypot((x_331 - J.Xn(J.Get(TF_90, N.mesa, ref S[681]), ref S[682])), (z_332 - J.Zn(J.Get(TF_90, N.mesa, ref S[683]), ref S[684])))))))));
return y_333;
}
public static double wickField_117(double x_334, double z_335) { double k_336 = 0d;
{ Arr t21 = J.It(J.Get(WICK_116, N.fields, ref S[685])); for (int it21 = 0; it21 < t21.n; it21++) { Val cx_337 = J.At(t21.a[it21], 0d);
Val cz_338 = J.At(t21.a[it21], 1d);
Val a_339 = J.At(t21.a[it21], 2d);
Val b_340 = J.At(t21.a[it21], 3d);
Val r_341 = J.At(t21.a[it21], 4d);
{ double dx_342 = (x_334 - J.N(cx_337));
double dz_343 = (z_335 - J.N(cz_338));
double u_344 = (((dx_342 * Lib.Cos(J.N(r_341))) + (dz_343 * Lib.Sin(J.N(r_341)))) / J.N(a_339));
double w_345 = (((dz_343 * Lib.Cos(J.N(r_341))) - (dx_342 * Lib.Sin(J.N(r_341)))) / J.N(b_340));
_ = (k_336 = Lib.Max(k_336, (1d - sstep_27(0.86d, 1.02d, Lib.Max(Math.Abs(u_344), Math.Abs(w_345))))));
} } }
return k_336;
}
public static double wickH_118(Val x_346, Val z_347) { double d_348 = Lib.Hypot((J.N(x_346) - J.Xn(J.Get(WICK_116, N.square, ref S[686]), ref S[687])), (J.N(z_347) - J.Zn(J.Get(WICK_116, N.square, ref S[688]), ref S[689])));
Val b_349 = J.Get(WICK_116, N.bluff, ref S[690]);
Val m_350 = J.Get(WICK_116, N.mill, ref S[691]);
double flat_351 = (sstep_27(26d, 46d, d_348) * sstep_27((J.Gn(b_349, N.r, ref S[692]) + 1d), (J.Gn(b_349, N.r, ref S[693]) + 16d), Lib.Hypot((J.N(x_346) - J.Xn(b_349, ref S[694])), (J.N(z_347) - J.Zn(b_349, ref S[695])))));
return ((((((((fbm_25(((J.N(x_346) * 0.035d) + 21d), ((J.N(z_347) * 0.035d) + 9d)) - 0.5d) * 9d) * flat_351) + (15d * g_26((J.N(x_346) - J.Xn(m_350, ref S[696])), (J.N(z_347) - J.Zn(m_350, ref S[697])), 17d))) + (J.N(J.Get(b_349, N.h, ref S[698])) * (1d - sstep_27(J.Gn(b_349, N.r, ref S[699]), (J.Gn(b_349, N.r, ref S[700]) + 5d), (Lib.Hypot((J.N(x_346) - J.Xn(b_349, ref S[701])), (J.N(z_347) - J.Zn(b_349, ref S[702]))) + ((fbm_25((J.N(x_346) * 0.12d), (J.N(z_347) * 0.12d)) - 0.5d) * 5d)))))) + (7d * g_26(J.N(J.Add(x_346, (Val)(66d))), (J.N(z_347) - 58d), 14d))) + (5d * g_26((J.N(x_346) - 66d), (J.N(z_347) - 52d), 12d))) - (4d * g_26((J.N(x_346) - 20d), J.N(J.Add(z_347, (Val)(58d))), 9d)));
}
public static double reedH_120(Val x_352, Val z_353) { double d_354 = Lib.Hypot(J.N(x_352), J.N(z_353));
double n_355 = (fbm_25(((J.N(x_352) * 0.09d) + 3d), ((J.N(z_353) * 0.09d) + 8d)) - 0.5d);
double y_356 = (((-6d) + (n_355 * 2.4d)) + ((8d + (n_355 * 5d)) * sstep_27(133d, 143d, d_354)));
{ Arr t22 = J.It((Val)J.A0().Add(J.A(J.X(J.Get(REED_119, N.harbour, ref S[703]), ref S[704]), J.Z(J.Get(REED_119, N.harbour, ref S[705]), ref S[706]), J.Get(J.Get(REED_119, N.harbour, ref S[707]), N.r, ref S[708]), J.Get(J.Get(REED_119, N.harbour, ref S[709]), N.h, ref S[710]))).Add(J.A(J.X(J.Get(REED_119, N.lamp, ref S[711]), ref S[712]), J.Z(J.Get(REED_119, N.lamp, ref S[713]), ref S[714]), J.Get(J.Get(REED_119, N.lamp, ref S[715]), N.r, ref S[716]), J.Get(J.Get(REED_119, N.lamp, ref S[717]), N.h, ref S[718]))).AddAll(J.Get(REED_119, N.shoals, ref S[719]))); for (int it22 = 0; it22 < t22.n; it22++) { Val cx_357 = J.At(t22.a[it22], 0d);
Val cz_358 = J.At(t22.a[it22], 1d);
Val r_359 = J.At(t22.a[it22], 2d);
Val h_360 = J.At(t22.a[it22], 3d);
{ double e_361 = (Lib.Hypot((J.N(x_352) - J.N(cx_357)), (J.N(z_353) - J.N(cz_358))) + (n_355 * 5d));
if ((e_361 > (J.N(r_359) * 1.4d))) { continue;
}
double k_362 = (1d - sstep_27((J.N(r_359) * 0.62d), (J.N(r_359) * 1.3d), e_361));
_ = (y_356 = Lib.Max(y_356, (y_356 + ((J.N(J.Add(h_360, (Val)((n_355 * ((J.N(r_359) > 20d) ? 0.6d : 1.6d))))) - y_356) * k_362))));
} } }
return y_356;
}
public static Val LEVEL_OF_125(Val id_569) { Val r_570 = J.GetK(REGION_124, id_569);
return (J.Eq(r_570, (Val)("arena")) ? (Val)("hush") : r_570);
}
public static Val levelSees_127(Val level_572) { Val r_573 = J.M(ROADS_122, N.find, ref S[720], J.F1((_129, x_574) => (Val)(J.Eq((Val)(("road-" + J.S(J.Get(x_574, N.to, ref S[721])))), level_572))));
if (J.T(r_573)) { return Lib.New_Set(J.A(level_572, J.Get(r_573, N.from, ref S[722]), J.Get(r_573, N.to, ref S[723])));
}
return Lib.New_Set((Val)J.A0().Add(level_572).AddAll(J.M(J.M(ROADS_122, N.filter, ref S[724], J.F1((_130, x_575) => (Val)((J.Eq(J.Get(x_575, N.from, ref S[725]), level_572) || J.Eq(J.Get(x_575, N.to, ref S[726]), level_572))))), N.map, ref S[727], J.F1((_131, x_576) => (Val)(("road-" + J.S(J.Get(x_576, N.to, ref S[728]))))))));
}
public static Val levelAt_128(double x_577, double z_578, double margin_579) { double best_580 = 1000000000d;
Val id_581 = Val.Null;
{ Arr t24 = J.It(ISLANDS_121); for (int it24 = 0; it24 < t24.n; it24++) { Val isl_582 = t24.a[it24];
{ double d_583 = (Lib.Hypot((x_577 - J.Gn(isl_582, N.cx, ref S[729])), (z_578 - J.Gn(isl_582, N.cz, ref S[730]))) - (J.N(J.Get(isl_582, N.R, ref S[731])) * J.N((J.T(out Val t25, J.Get(isl_582, N.S, ref S[732])) ? t25 : (Val)(1d)))));
if ((d_583 < best_580)) { _ = (best_580 = d_583);
_ = (id_581 = J.Get(isl_582, N.id, ref S[733]));
}
} } }
return ((best_580 < margin_579) ? LEVEL_OF_125(id_581) : Val.Null);
}
public static Val regionAt_129(double x_584, double z_585, Val p133_2) { Val yRef_586 = J.Def(p133_2) ? p133_2 : (Val)(1000000000d);
double best_587 = (-double.PositiveInfinity);
Val id_588 = Val.Null;
{ Arr t26 = J.It(nearIsles_136(x_584, z_585)); for (int it26 = 0; it26 < t26.n; it26++) { Val isl_589 = t26.a[it26];
{ Val S_590 = (J.T(out Val t27, J.Get(isl_589, N.S, ref S[734])) ? t27 : (Val)(1d));
double lx_591 = ((x_584 - J.Gn(isl_589, N.cx, ref S[735])) / J.N(S_590));
double lz_592 = ((z_585 - J.Gn(isl_589, N.cz, ref S[736])) / J.N(S_590));
double r2_593 = ((lx_591 * lx_591) + (lz_592 * lz_592));
if (((r2_593 > ((J.N(J.Get(isl_589, N.R, ref S[739])) * J.N(J.Get(isl_589, N.R, ref S[740]))) * 1.5d)) || (Math.Sqrt(r2_593) > edgeR_131(isl_589, Lib.Atan2(lz_592, lx_591))))) { continue;
}
double y_594 = (J.Gn(isl_589, N.cy, ref S[741]) + localH_132(isl_589, lx_591, lz_592));
if (((y_594 <= J.N(J.Add(J.Add(yRef_586, (Val)(0.7d)), (Val)(((J.N(J.Get(isl_589, N.R, ref S[745])) < 10d) ? 1.2d : 4d))))) && (y_594 > best_587))) { _ = (best_587 = y_594);
_ = (id_588 = J.Get(isl_589, N.id, ref S[746]));
}
} } }
return (J.T(out Val t28, id_588) ? J.GetK(REGION_124, id_588) : t28);
}
public static Val surfaceAt_130(double x_595, double z_596) { double best_597 = (-double.PositiveInfinity);
Val id_598 = Val.Null;
{ Arr t29 = J.It(nearIsles_136(x_595, z_596)); for (int it29 = 0; it29 < t29.n; it29++) { Val isl_599 = t29.a[it29];
{ Val S_600 = (J.T(out Val t30, J.Get(isl_599, N.S, ref S[747])) ? t30 : (Val)(1d));
double lx_601 = ((x_595 - J.Gn(isl_599, N.cx, ref S[748])) / J.N(S_600));
double lz_602 = ((z_596 - J.Gn(isl_599, N.cz, ref S[749])) / J.N(S_600));
double r2_603 = ((lx_601 * lx_601) + (lz_602 * lz_602));
if (((r2_603 > ((J.N(J.Get(isl_599, N.R, ref S[752])) * J.N(J.Get(isl_599, N.R, ref S[753]))) * 1.5d)) || (Math.Sqrt(r2_603) > edgeR_131(isl_599, Lib.Atan2(lz_602, lx_601))))) { continue;
}
double y_604 = (J.Gn(isl_599, N.cy, ref S[754]) + localH_132(isl_599, lx_601, lz_602));
if ((y_604 > best_597)) { _ = (best_597 = y_604);
_ = (id_598 = J.Get(isl_599, N.id, ref S[755]));
}
} } }
return (J.T(out Val t31, id_598) ? J.O(L60, best_597, id_598, J.GetK(REGION_124, id_598)) : t31);
}
public static double edgeR_131(Val isl_605, double ang_606) { double s_607 = (J.N(J.Get(isl_605, N.seed, ref S[756])) * 1.7d);
return (J.N(J.Get(isl_605, N.R, ref S[757])) * (((1d + (J.N(J.Get(isl_605, N.wob, ref S[758])) * Lib.Sin(((3d * ang_606) + s_607)))) + ((J.N(J.Get(isl_605, N.wob, ref S[759])) * 0.6d) * Lib.Sin(((5d * ang_606) + (s_607 * 2.3d))))) + ((J.N(J.Get(isl_605, N.wob, ref S[760])) * 0.4d) * Lib.Sin(((9d * ang_606) + (s_607 * 4.1d))))));
}
public static double localH_132(Val isl_608, double lx_609, double lz_610) { double r_611 = Lib.Hypot(lx_609, lz_610);
double R_612 = edgeR_131(isl_608, Lib.Atan2(lz_610, lx_609));
return (J.N(J.M(isl_608, N.h, ref S[761], lx_609, lz_610)) - (1.1d * sstep_27(0.86d, 1d, (r_611 / R_612))));
}
public static Val nearIsles_136(double x_613, double z_614) { if ((!J.T(near_135) || !J.Eq(J.Get(near_135, N.n, ref S[762]), (Val)(J.Len(ISLANDS_121))))) { _ = (near_135 = Lib.New_Map());
_ = J.Set(near_135, N.n, ref S[763], J.Len(ISLANDS_121));
{ Arr t33 = J.It(ISLANDS_121); for (int it33 = 0; it33 < t33.n; it33++) { Val isl_615 = t33.a[it33];
{ double r_616 = ((J.N(J.Get(isl_615, N.R, ref S[764])) * J.N((J.T(out Val t34, J.Get(isl_615, N.S, ref S[765])) ? t34 : (Val)(1d)))) * 1.23d);
double f_617(double v_618) => Math.Floor((v_618 / CELL_133));
{ double i_619 = f_617((J.Gn(isl_615, N.cx, ref S[766]) - r_616));
for (; (i_619 <= f_617((J.Gn(isl_615, N.cx, ref S[768]) + r_616))); i_619++) { { { double j_620 = f_617((J.Gn(isl_615, N.cz, ref S[769]) - r_616));
for (; (j_620 <= f_617((J.Gn(isl_615, N.cz, ref S[771]) + r_616))); j_620++) { { double k_621 = ((i_619 * 100003d) + j_620);
if (J.T(J.M(near_135, N.has, ref S[772], k_621))) { _ = J.M(J.M(near_135, N.get, ref S[773], k_621), N.push, ref S[774], isl_615);
} else { _ = J.M(near_135, N.set, ref S[775], k_621, J.A(isl_615));
}
} } }
} } }
} } }
}
return (J.T(out Val t35, J.M(near_135, N.get, ref S[776], ((Math.Floor((x_613 / CELL_133)) * 100003d) + Math.Floor((z_614 / CELL_133))))) ? t35 : NONE_134);
}
public static double groundAt_137(double x_622, double z_623, double yRef_624) { double best_625 = (-double.PositiveInfinity);
{ Arr t36 = J.It(nearIsles_136(x_622, z_623)); for (int it36 = 0; it36 < t36.n; it36++) { Val isl_626 = t36.a[it36];
{ Val S_627 = (J.T(out Val t37, J.Get(isl_626, N.S, ref S[777])) ? t37 : (Val)(1d));
double lx_628 = ((x_622 - J.Gn(isl_626, N.cx, ref S[778])) / J.N(S_627));
double lz_629 = ((z_623 - J.Gn(isl_626, N.cz, ref S[779])) / J.N(S_627));
double r2_630 = ((lx_628 * lx_628) + (lz_629 * lz_629));
if ((r2_630 > ((J.N(J.Get(isl_626, N.R, ref S[782])) * J.N(J.Get(isl_626, N.R, ref S[783]))) * 1.5d))) { continue;
}
if ((Math.Sqrt(r2_630) > edgeR_131(isl_626, Lib.Atan2(lz_629, lx_628)))) { continue;
}
double y_631 = (J.Gn(isl_626, N.cy, ref S[784]) + localH_132(isl_626, lx_628, lz_629));
{ Arr t38 = J.It(WATERS_86); for (int it38 = 0; it38 < t38.n; it38++) { Val w_632 = t38.a[it38];
{ if (J.Eq(J.Get(w_632, N.island, ref S[785]), J.Get(isl_626, N.id, ref S[786]))) { double wy_633 = (J.N(J.Add(J.Get(isl_626, N.cy, ref S[787]), J.Get(w_632, N.level, ref S[788]))) - 0.75d);
if ((y_631 < wy_633)) { _ = (y_631 = wy_633);
}
}
} } }
if (((y_631 <= ((yRef_624 + 0.7d) + ((J.N(J.Get(isl_626, N.R, ref S[792])) < 10d) ? 1.2d : 4d))) && (y_631 > best_625))) { _ = (best_625 = y_631);
}
} } }
return best_625;
}
public static bool inWater_138(double x_634, double z_635, double y_636) { { Arr t39 = J.It(WATERS_86); for (int it39 = 0; it39 < t39.n; it39++) { Val w_637 = t39.a[it39];
{ Val m_638 = J.GetK(byId_123, J.Get(w_637, N.island, ref S[793]));
Val S_639 = (J.T(out Val t40, J.Get(m_638, N.S, ref S[794])) ? t40 : (Val)(1d));
double lx_640 = (((x_634 - J.Gn(m_638, N.cx, ref S[795])) / J.N(S_639)) - J.Gn(w_637, N.lx, ref S[796]));
double lz_641 = (((z_635 - J.Gn(m_638, N.cz, ref S[797])) / J.N(S_639)) - J.Gn(w_637, N.lz, ref S[798]));
if ((((((lx_640 * lx_640) + (lz_641 * lz_641)) < (J.Gn(w_637, N.r, ref S[801]) * J.Gn(w_637, N.r, ref S[802]))) && (y_636 < J.N(J.Add(J.Add(J.Get(m_638, N.cy, ref S[805]), J.Get(w_637, N.level, ref S[806])), (Val)(0.1d))))) && ((J.Gn(m_638, N.cy, ref S[812]) + localH_132(m_638, ((x_634 - J.Gn(m_638, N.cx, ref S[813])) / J.N(S_639)), ((z_635 - J.Gn(m_638, N.cz, ref S[814])) / J.N(S_639)))) < J.N(J.Add(J.Get(m_638, N.cy, ref S[815]), J.Get(w_637, N.level, ref S[816])))))) { return true;
}
} } }
return false;
}
public static Val P_139(Val id_642, double lx_643, double lz_644, double up_645) { Val i_646 = J.GetK(byId_123, id_642);
Val S_647 = (J.T(out Val t41, J.Get(i_646, N.S, ref S[817])) ? t41 : (Val)(1d));
return (Val)new Three.Vector3((J.Gn(i_646, N.cx, ref S[818]) + (lx_643 * J.N(S_647))), ((J.Gn(i_646, N.cy, ref S[819]) + localH_132(i_646, lx_643, lz_644)) + up_645), (J.Gn(i_646, N.cz, ref S[820]) + (lz_644 * J.N(S_647))));
}
public static Val PW_140(string id_648, double wx_649, double wz_650, double up_651) { Val S_652 = (J.T(out Val t42, J.Get(J.GetK(byId_123, id_648), N.S, ref S[821])) ? t42 : (Val)(1d));
return P_139((Val)(id_648), (wx_649 / J.N(S_652)), (wz_650 / J.N(S_652)), up_651);
}
public static Val PA_141(string id_653, double ax_654, double az_655, double dx_656, double dz_657, double up_658) { Val S_659 = (J.T(out Val t43, J.Get(J.GetK(byId_123, id_653), N.S, ref S[822])) ? t43 : (Val)(1d));
return P_139((Val)(id_653), (ax_654 + (dx_656 / J.N(S_659))), (az_655 + (dz_657 / J.N(S_659))), up_658);
}
public static Val islandScale_142(string id_660) { return (J.T(out Val t44, J.Get(J.GetK(byId_123, id_660), N.S, ref S[823])) ? t44 : (Val)(1d));
}
public static double distToEdge_143(double x_661, double z_662) { double best_663 = (-1000000000d);
{ Arr t45 = J.It(ISLANDS_121); for (int it45 = 0; it45 < t45.n; it45++) { Val isl_664 = t45.a[it45];
{ Val S_665 = (J.T(out Val t46, J.Get(isl_664, N.S, ref S[824])) ? t46 : (Val)(1d));
double lx_666 = ((x_661 - J.Gn(isl_664, N.cx, ref S[825])) / J.N(S_665));
double lz_667 = ((z_662 - J.Gn(isl_664, N.cz, ref S[826])) / J.N(S_665));
double d_668 = ((edgeR_131(isl_664, Lib.Atan2(lz_667, lx_666)) - Lib.Hypot(lx_666, lz_667)) * J.N(S_665));
if ((d_668 > best_663)) { _ = (best_663 = d_668);
}
} } }
return best_663;
}
public static double segDist_145(double x_669, double z_670, Val p_671, Val q_672) { double dx_673 = (J.Xn(q_672, ref S[827]) - J.Xn(p_671, ref S[828]));
double dz_674 = (J.Zn(q_672, ref S[829]) - J.Zn(p_671, ref S[830]));
double t_675 = Lib.Max(0d, Lib.Min(1d, ((((x_669 - J.Xn(p_671, ref S[831])) * dx_673) + ((z_670 - J.Zn(p_671, ref S[832])) * dz_674)) / ((dx_673 * dx_673) + (dz_674 * dz_674)))));
return Lib.Hypot(((x_669 - J.Xn(p_671, ref S[833])) - (dx_673 * t_675)), ((z_670 - J.Zn(p_671, ref S[834])) - (dz_674 * t_675)));
}
public static double rampAt_148(double x_676, double z_677, double yRef_678) { double best_679 = (-double.PositiveInfinity);
{ Arr t47 = J.It(ramps_147); for (int it47 = 0; it47 < t47.n; it47++) { Val r_680 = t47.a[it47];
{ double dx_681 = (J.Xn(J.Get(r_680, N.b, ref S[835]), ref S[836]) - J.Xn(J.Get(r_680, N.a, ref S[837]), ref S[838]));
double dz_682 = (J.Zn(J.Get(r_680, N.b, ref S[839]), ref S[840]) - J.Zn(J.Get(r_680, N.a, ref S[841]), ref S[842]));
double len2_683 = ((dx_681 * dx_681) + (dz_682 * dz_682));
double t_684 = ((((x_676 - J.Xn(J.Get(r_680, N.a, ref S[843]), ref S[844])) * dx_681) + ((z_677 - J.Zn(J.Get(r_680, N.a, ref S[845]), ref S[846])) * dz_682)) / len2_683);
if (((t_684 < (-0.02d)) || (t_684 > 1.02d))) { continue;
}
double px_685 = (J.Xn(J.Get(r_680, N.a, ref S[847]), ref S[848]) + (dx_681 * t_684));
double pz_686 = (J.Zn(J.Get(r_680, N.a, ref S[849]), ref S[850]) + (dz_682 * t_684));
if ((Lib.Hypot((x_676 - px_685), (z_677 - pz_686)) > J.N(J.Get(r_680, N.w, ref S[852])))) { continue;
}
double y_687 = (J.Yn(J.Get(r_680, N.a, ref S[853]), ref S[854]) + ((J.Yn(J.Get(r_680, N.b, ref S[855]), ref S[856]) - J.Yn(J.Get(r_680, N.a, ref S[857]), ref S[858])) * Lib.Min(1d, Lib.Max(0d, t_684))));
if (((y_687 <= (yRef_678 + 0.7d)) && (y_687 > best_679))) { _ = (best_679 = y_687);
}
} } }
return best_679;
}
public static Val C_149(double h_688) => (Val)new Three.Color(h_688);
public static double distToPaths_151(Val isl_689, double lx_690, double lz_691) { double best_692 = 1000000000d;
{ Arr t48 = J.It(J.Get(isl_689, N.paths, ref S[859])); for (int it48 = 0; it48 < t48.n; it48++) { Val p_693 = t48.a[it48];
{ { double i_694 = 0d;
for (; (i_694 < (J.Len(p_693) - 1d)); i_694++) { { Val ax_695 = J.At(J.At(p_693, i_694), 0d);
Val az_696 = J.At(J.At(p_693, i_694), 1d);
Val bx_697 = J.At(J.At(p_693, (i_694 + 1d)), 0d);
Val bz_698 = J.At(J.At(p_693, (i_694 + 1d)), 1d);
double dx_699 = (J.N(bx_697) - J.N(ax_695));
double dz_700 = (J.N(bz_698) - J.N(az_696));
double t_701 = Lib.Min(1d, Lib.Max(0d, ((((lx_690 - J.N(ax_695)) * dx_699) + ((lz_691 - J.N(az_696)) * dz_700)) / ((dx_699 * dx_699) + (dz_700 * dz_700)))));
double d_702 = Lib.Hypot(((lx_690 - J.N(ax_695)) - (dx_699 * t_701)), ((lz_691 - J.N(az_696)) - (dz_700 * t_701)));
if ((d_702 < best_692)) { _ = (best_692 = d_702);
}
} } }
} } }
return best_692;
}
public static Val surface_153(Val isl_703, double lx_704, double lz_705) { double n_706 = fbm_25(((lx_704 * 0.11d) + (J.N(J.Get(isl_703, N.seed, ref S[860])) * 9d)), (lz_705 * 0.11d));
double n2_707 = fbm_25((lx_704 * 0.5d), J.N(J.Add((Val)((lz_705 * 0.5d)), J.Get(isl_703, N.seed, ref S[861]))));
_ = J.M(J.M(J.M(tmpC_152, N.copy, ref S[862], J.Get(PAL_150, N.grassA, ref S[863])), N.lerp, ref S[864], J.Get(PAL_150, N.grassB, ref S[865]), sstep_27(0.35d, 0.7d, n_706)), N.lerp, ref S[866], J.Get(PAL_150, N.grassC, ref S[867]), (sstep_27(0.55d, 0.8d, n2_707) * 0.5d));
Val grow_708 = J.Get(isl_703, N.grass, ref S[868]);
double e_709 = 0.6d;
double sx_710 = (J.N(J.M(isl_703, N.h, ref S[869], (lx_704 + e_709), lz_705)) - J.N(J.M(isl_703, N.h, ref S[870], (lx_704 - e_709), lz_705)));
double sz_711 = (J.N(J.M(isl_703, N.h, ref S[871], lx_704, (lz_705 + e_709))) - J.N(J.M(isl_703, N.h, ref S[872], lx_704, (lz_705 - e_709))));
double slope_712 = (Lib.Hypot(sx_710, sz_711) / (2d * e_709));
double rocky_713 = sstep_27(0.62d, 0.9d, (slope_712 + ((n2_707 - 0.5d) * 0.3d)));
_ = J.M(tmpC_152, N.lerp, ref S[873], J.Get(PAL_150, N.rock, ref S[874]), rocky_713);
_ = (grow_708 = (J.N(grow_708) * (1d - rocky_713)));
double pd_714 = distToPaths_151(isl_703, lx_704, lz_705);
double pth_715 = (1d - sstep_27(1.1d, 2.3d, (pd_714 + ((n2_707 - 0.5d) * 1.2d))));
_ = J.M(tmpC_152, N.lerp, ref S[875], J.Get(PAL_150, N.path, ref S[876]), (pth_715 * 0.9d));
_ = (grow_708 = (J.N(grow_708) * (1d - sstep_27(0.2d, 0.6d, pth_715))));
if (J.Eq(J.Get(isl_703, N.id, ref S[877]), (Val)("main"))) { if ((!J.T(rocky_713) && (pth_715 < 0.5d))) { _ = J.M(tmpC_152, N.lerp, ref S[878], J.Get(PAL_150, N.autumnGrass, ref S[879]), (0.25d + (0.55d * sstep_27(0.4d, 0.68d, n_706))));
}
double d_716 = Lib.Hypot((lx_704 - J.Gn(POND_84, N.lx, ref S[880])), (lz_705 - J.Gn(POND_84, N.lz, ref S[881])));
double s_717 = (1d - sstep_27((J.Gn(POND_84, N.r, ref S[882]) - 1.5d), (J.Gn(POND_84, N.r, ref S[883]) + 2.2d), d_716));
_ = J.M(tmpC_152, N.lerp, ref S[884], J.Get(PAL_150, N.sand, ref S[885]), s_717);
_ = (grow_708 = (J.N(grow_708) * (1d - sstep_27(0.1d, 0.5d, s_717))));
double dais_718 = (1d - sstep_27(6.5d, 8d, Lib.Hypot(lx_704, lz_705)));
_ = J.M(tmpC_152, N.lerp, ref S[886], J.Get(PAL_150, N.rock, ref S[887]), (dais_718 * 0.85d));
_ = (grow_708 = (J.N(grow_708) * (1d - dais_718)));
}
if (J.Eq(J.Get(isl_703, N.id, ref S[888]), (Val)("wick"))) { if ((!J.T(rocky_713) && (pth_715 < 0.5d))) { _ = J.M(tmpC_152, N.lerp, ref S[889], J.Get(PAL_150, N.autumnGrass, ref S[890]), (0.38d + (0.4d * sstep_27(0.4d, 0.68d, n_706))));
}
double w_719 = ((wickField_117(lx_704, lz_705) * (1d - rocky_713)) * (1d - pth_715));
_ = J.M(tmpC_152, N.lerp, ref S[891], J.Get(PAL_150, N.wheat, ref S[892]), (w_719 * 0.95d));
}
if (J.Eq(J.Get(isl_703, N.id, ref S[893]), (Val)("reed"))) { double wet_720 = (1d - sstep_27(0.5d, 1.7d, (localH_132(isl_703, lx_704, lz_705) + (n2_707 - 0.5d))));
_ = J.M(tmpC_152, N.lerp, ref S[894], J.Get(PAL_150, N.sand, ref S[895]), (wet_720 * (1d - (rocky_713 * 0.6d))));
_ = (grow_708 = (J.N(grow_708) * (1d - sstep_27(0.05d, 0.4d, wet_720))));
_ = J.M(tmpC_152, N.lerp, ref S[896], J.Get(PAL_150, N.reed, ref S[897]), (0.2d * (1d - wet_720)));
}
if (J.Eq(J.Get(isl_703, N.id, ref S[898]), (Val)("mist"))) { _ = J.M(tmpC_152, N.lerp, ref S[899], J.Get(PAL_150, N.reed, ref S[900]), 0.3d);
Val h_721 = J.M(isl_703, N.h, ref S[901], lx_704, lz_705);
double bed_722 = (1d - sstep_27((-1.7d), (-0.3d), J.N(h_721)));
_ = J.M(tmpC_152, N.lerp, ref S[902], J.Get(PAL_150, N.mud, ref S[903]), bed_722);
_ = (grow_708 = (J.N(grow_708) * (1d - sstep_27(0.05d, 0.4d, bed_722))));
double top_723 = (1d - sstep_27(2.4d, 3.6d, Lib.Hypot(lx_704, lz_705)));
_ = J.M(tmpC_152, N.lerp, ref S[904], J.Get(PAL_150, N.rock, ref S[905]), (top_723 * 0.85d));
_ = (grow_708 = (J.N(grow_708) * (1d - top_723)));
}
if (J.Eq(J.Get(isl_703, N.id, ref S[906]), (Val)("arena"))) { double ring_724 = (1d - sstep_27(0.6d, 1.4d, Math.Abs((Lib.Hypot(lx_704, lz_705) - 10.5d))));
_ = J.M(tmpC_152, N.lerp, ref S[907], J.Get(PAL_150, N.rock, ref S[908]), (0.55d + (ring_724 * 0.4d)));
_ = (grow_708 = (J.N(grow_708) * (0.35d * (1d - ring_724))));
}
if (!J.T(J.Get(isl_703, N.grass, ref S[909]))) { _ = J.M(J.M(tmpC_152, N.copy, ref S[910], J.Get(PAL_150, N.rock, ref S[911])), N.lerp, ref S[912], J.Get(PAL_150, N.grassC, ref S[913]), 0.35d);
}
if (J.Eq(J.Get(isl_703, N.pal, ref S[914]), (Val)("cinder"))) { _ = J.M(J.M(J.M(J.M(tmpC_152, N.copy, ref S[915], J.Get(PAL_150, N.basalt, ref S[916])), N.lerp, ref S[917], J.Get(PAL_150, N.glass, ref S[918]), (sstep_27(0.5d, 0.75d, n_706) * 0.8d)), N.lerp, ref S[919], J.Get(PAL_150, N.basaltDark, ref S[920]), (rocky_713 * 0.8d)), N.lerp, ref S[921], J.Get(PAL_150, N.ash, ref S[922]), (pth_715 * 0.85d));
double rise_725 = (1d - sstep_27(5d, 7.5d, Lib.Hypot(lx_704, lz_705)));
_ = J.M(tmpC_152, N.lerp, ref S[923], J.Get(PAL_150, N.glass, ref S[924]), (rise_725 * 0.6d));
_ = (grow_708 = (Val)(0d));
}
if (J.Eq(J.Get(isl_703, N.pal, ref S[925]), (Val)("clock"))) { _ = J.M(J.M(J.M(J.M(J.M(tmpC_152, N.copy, ref S[926], J.Get(PAL_150, N.moss, ref S[927])), N.lerp, ref S[928], J.Get(PAL_150, N.mossDark, ref S[929]), (sstep_27(0.4d, 0.75d, n_706) * 0.8d)), N.lerp, ref S[930], J.Get(PAL_150, N.bark, ref S[931]), (rocky_713 * 0.9d)), N.lerp, ref S[932], J.Get(PAL_150, N.bark, ref S[933]), (pth_715 * 0.6d)), N.lerp, ref S[934], J.Get(PAL_150, N.brass, ref S[935]), ((pth_715 * sstep_27(0.6d, 0.8d, n2_707)) * 0.5d));
_ = (grow_708 = (Val)(((J.N(J.Get(isl_703, N.grass, ref S[936])) * (1d - rocky_713)) * (1d - sstep_27(0.2d, 0.6d, pth_715)))));
}
if (J.Eq(J.Get(isl_703, N.pal, ref S[937]), (Val)("tide"))) { Val hy_726 = J.M(isl_703, N.h, ref S[938], lx_704, lz_705);
_ = J.M(J.M(J.M(J.M(J.M(tmpC_152, N.copy, ref S[939], J.Get(PAL_150, N.sand, ref S[940])), N.lerp, ref S[941], J.Get(PAL_150, N.wetSand, ref S[942]), (1d - sstep_27((J.N(J.Get(TSEA_70, N.high, ref S[943])) - 0.2d), J.N(J.Add(J.Get(TSEA_70, N.high, ref S[944]), (Val)(0.6d))), J.N(hy_726)))), N.lerp, ref S[945], J.Get(PAL_150, N.seabed, ref S[946]), (1d - sstep_27((J.N(J.Get(TSEA_70, N.low, ref S[947])) - 0.6d), J.N(J.Add(J.Get(TSEA_70, N.low, ref S[948]), (Val)(0.4d))), J.N(hy_726)))), N.lerp, ref S[949], J.Get(PAL_150, N.weed, ref S[950]), (((1d - sstep_27((J.N(J.Get(TSEA_70, N.low, ref S[951])) - 0.6d), J.N(J.Get(TSEA_70, N.low, ref S[952])), J.N(hy_726))) * sstep_27(0.55d, 0.75d, n_706)) * 0.7d)), N.lerp, ref S[953], J.Get(PAL_150, N.shoreRock, ref S[954]), Lib.Max(Lib.Max((rocky_713 * 0.9d), (sstep_27(2.6d, 3.4d, J.N(hy_726)) * sstep_27(30d, 33d, Lib.Hypot(lx_704, lz_705)))), sstep_27(3.2d, 4d, J.N(hy_726))));
_ = (grow_708 = (Val)(0d));
}
if (J.Eq(J.Get(isl_703, N.pal, ref S[955]), (Val)("prism"))) { _ = J.M(J.M(J.M(J.M(tmpC_152, N.copy, ref S[956], J.Get(PAL_150, N.amethyst, ref S[957])), N.lerp, ref S[958], J.Get(PAL_150, N.prismTeal, ref S[959]), ((1d - sstep_27(0.3d, 0.55d, n_706)) * 0.5d)), N.lerp, ref S[960], J.Get(PAL_150, N.amethystD, ref S[961]), (rocky_713 * 0.9d)), N.lerp, ref S[962], J.Get(PAL_150, N.amethyst, ref S[963]), (pth_715 * 0.7d));
_ = (grow_708 = (Val)(0d));
}
if (J.Eq(J.Get(isl_703, N.pal, ref S[964]), (Val)("roll"))) { _ = J.M(J.M(J.M(J.M(tmpC_152, N.copy, ref S[965], J.Get(PAL_150, N.rollGrass, ref S[966])), N.lerp, ref S[967], J.Get(PAL_150, N.rollHeath, ref S[968]), ((1d - sstep_27(0.3d, 0.55d, n_706)) * 0.5d)), N.lerp, ref S[969], J.Get(PAL_150, N.rollRock, ref S[970]), (rocky_713 * 0.9d)), N.lerp, ref S[971], J.Get(PAL_150, N.rollRock, ref S[972]), (pth_715 * 0.5d));
} else if (J.Eq(J.Get(isl_703, N.pal, ref S[973]), (Val)("gliss"))) { _ = J.M(J.M(J.M(J.M(tmpC_152, N.copy, ref S[974], J.Get(PAL_150, N.glissSnow, ref S[975])), N.lerp, ref S[976], J.Get(PAL_150, N.glissShade, ref S[977]), (sstep_27(0.45d, 0.75d, n_706) * 0.6d)), N.lerp, ref S[978], J.Get(PAL_150, N.glissRock, ref S[979]), (rocky_713 * 0.9d)), N.lerp, ref S[980], J.Get(PAL_150, N.glissShade, ref S[981]), (pth_715 * 0.6d));
if (J.Eq(J.Get(isl_703, N.h, ref S[982]), glissH_108_v)) { _ = J.M(tmpC_152, N.lerp, ref S[983], J.Get(PAL_150, N.glissIce, ref S[984]), (1d - sstep_27((-0.5d), 1.2d, glissMere_106((lx_704 * SC_28), (lz_705 * SC_28)))));
}
_ = (grow_708 = (Val)(0d));
} else if (J.Eq(J.Get(isl_703, N.pal, ref S[985]), (Val)("mum"))) { _ = J.M(J.M(J.M(J.M(J.M(tmpC_152, N.copy, ref S[986], J.Get(PAL_150, N.mumGrass, ref S[987])), N.lerp, ref S[988], J.Get(PAL_150, N.mumClover, ref S[989]), ((1d - sstep_27(0.3d, 0.55d, n_706)) * 0.4d)), N.lerp, ref S[990], J.Get(PAL_150, N.mumFlag, ref S[991]), (rocky_713 * 0.95d)), N.lerp, ref S[992], J.Get(PAL_150, N.mumFlag, ref S[993]), (pth_715 * 0.6d)), N.lerp, ref S[994], J.Get(PAL_150, N.mumClover, ref S[995]), (J.T((J.NN(out Val t49, J.Get(isl_703, N.wet, ref S[996])) ? J.CS(t49, isl_703, lx_704, lz_705) : default(Val))) ? 0.55d : 0d));
} else if (J.Eq(J.Get(isl_703, N.pal, ref S[997]), (Val)("span"))) { _ = J.M(J.M(J.M(J.M(tmpC_152, N.copy, ref S[998], J.Get(PAL_150, N.spanTurf, ref S[999])), N.lerp, ref S[1000], J.Get(PAL_150, N.spanHeather, ref S[1001]), ((1d - sstep_27(0.3d, 0.55d, n_706)) * 0.45d)), N.lerp, ref S[1002], J.Get(PAL_150, N.spanStone, ref S[1003]), (rocky_713 * 0.95d)), N.lerp, ref S[1004], J.Get(PAL_150, N.spanStone, ref S[1005]), (pth_715 * 0.6d));
} else if (J.Eq(J.Get(isl_703, N.pal, ref S[1006]), (Val)("sway"))) { _ = J.M(J.M(J.M(J.M(tmpC_152, N.copy, ref S[1007], J.Get(PAL_150, N.swayMoss, ref S[1008])), N.lerp, ref S[1009], J.Get(PAL_150, N.swayLeaf, ref S[1010]), ((1d - sstep_27(0.3d, 0.55d, n_706)) * 0.4d)), N.lerp, ref S[1011], J.Get(PAL_150, N.swayLoam, ref S[1012]), (rocky_713 * 0.9d)), N.lerp, ref S[1013], J.Get(PAL_150, N.swayLoam, ref S[1014]), (pth_715 * 0.6d));
} else if (J.Eq(J.Get(isl_703, N.pal, ref S[1015]), (Val)("slip"))) { _ = J.M(J.M(J.M(J.M(tmpC_152, N.copy, ref S[1016], J.Get(PAL_150, N.slipGrass, ref S[1017])), N.lerp, ref S[1018], J.Get(PAL_150, N.slipOchre, ref S[1019]), ((1d - sstep_27(0.3d, 0.55d, n_706)) * 0.45d)), N.lerp, ref S[1020], J.Get(PAL_150, N.slipClay, ref S[1021]), (rocky_713 * 0.9d)), N.lerp, ref S[1022], J.Get(PAL_150, N.slipClay, ref S[1023]), (pth_715 * 0.6d));
} else if (J.Eq(J.Get(isl_703, N.pal, ref S[1024]), (Val)("lode"))) { _ = J.M(J.M(J.M(J.M(tmpC_152, N.copy, ref S[1025], J.Get(PAL_150, N.lodeHeath, ref S[1026])), N.lerp, ref S[1027], J.Get(PAL_150, N.lodeRust, ref S[1028]), ((1d - sstep_27(0.3d, 0.5d, n_706)) * 0.3d)), N.lerp, ref S[1029], J.Get(PAL_150, N.lodeSlate, ref S[1030]), (rocky_713 * 0.9d)), N.lerp, ref S[1031], J.Get(PAL_150, N.lodeSlate, ref S[1032]), (pth_715 * 0.5d));
} else if (J.Eq(J.Get(isl_703, N.pal, ref S[1033]), (Val)("trun"))) { _ = J.M(J.M(J.M(J.M(tmpC_152, N.copy, ref S[1034], J.Get(PAL_150, N.trunGrass, ref S[1035])), N.lerp, ref S[1036], J.Get(PAL_150, N.trunGravel, ref S[1037]), ((1d - sstep_27(0.3d, 0.55d, n_706)) * 0.5d)), N.lerp, ref S[1038], J.Get(PAL_150, N.trunRust, ref S[1039]), (rocky_713 * 0.85d)), N.lerp, ref S[1040], J.Get(PAL_150, N.trunGravel, ref S[1041]), (pth_715 * 0.6d));
} else if (J.Eq(J.Get(isl_703, N.pal, ref S[1042]), (Val)("wool"))) { _ = J.M(J.M(J.M(J.M(tmpC_152, N.copy, ref S[1043], J.Get(PAL_150, N.woolGrass, ref S[1044])), N.lerp, ref S[1045], J.Get(PAL_150, N.woolHeath, ref S[1046]), ((1d - sstep_27(0.28d, 0.5d, n_706)) * 0.55d)), N.lerp, ref S[1047], J.Get(PAL_150, N.woolStone, ref S[1048]), (rocky_713 * 0.9d)), N.lerp, ref S[1049], J.Get(PAL_150, N.woolStone, ref S[1050]), (pth_715 * 0.5d));
} else if (J.Eq(J.Get(isl_703, N.pal, ref S[1051]), (Val)("weir"))) { _ = J.M(J.M(J.M(J.M(tmpC_152, N.copy, ref S[1052], J.Get(PAL_150, N.weirGrass, ref S[1053])), N.lerp, ref S[1054], J.Get(PAL_150, N.weirMoss, ref S[1055]), ((1d - sstep_27(0.3d, 0.55d, n_706)) * 0.5d)), N.lerp, ref S[1056], J.Get(PAL_150, N.weirStone, ref S[1057]), (rocky_713 * 0.9d)), N.lerp, ref S[1058], J.Get(PAL_150, N.weirStone, ref S[1059]), (pth_715 * 0.5d));
} else if (J.Eq(J.Get(isl_703, N.pal, ref S[1060]), (Val)("tind"))) { _ = J.M(J.M(J.M(J.M(tmpC_152, N.copy, ref S[1061], J.Get(PAL_150, N.tindGrass, ref S[1062])), N.lerp, ref S[1063], J.Get(PAL_150, N.tindRust, ref S[1064]), ((1d - sstep_27(0.3d, 0.55d, n_706)) * 0.5d)), N.lerp, ref S[1065], J.Get(PAL_150, N.tindRock, ref S[1066]), (rocky_713 * 0.85d)), N.lerp, ref S[1067], J.Get(PAL_150, N.tindRock, ref S[1068]), (pth_715 * 0.5d));
} else if (J.Eq(J.Get(isl_703, N.pal, ref S[1069]), (Val)("year"))) { _ = J.M(J.M(J.M(J.M(tmpC_152, N.copy, ref S[1070], J.Get(PAL_150, N.yearGrass, ref S[1071])), N.lerp, ref S[1072], J.Get(PAL_150, N.yearMoss, ref S[1073]), ((1d - sstep_27(0.3d, 0.55d, n_706)) * 0.4d)), N.lerp, ref S[1074], J.Get(PAL_150, N.yearStone, ref S[1075]), (rocky_713 * 0.85d)), N.lerp, ref S[1076], J.Get(PAL_150, N.yearStone, ref S[1077]), (pth_715 * 0.5d));
} else if (J.Eq(J.Get(isl_703, N.pal, ref S[1078]), (Val)("ring"))) { _ = J.M(J.M(J.M(J.M(tmpC_152, N.copy, ref S[1079], J.Get(PAL_150, N.ringGrass, ref S[1080])), N.lerp, ref S[1081], J.Get(PAL_150, N.ringMoss, ref S[1082]), ((1d - sstep_27(0.3d, 0.55d, n_706)) * 0.45d)), N.lerp, ref S[1083], J.Get(PAL_150, N.ringStone, ref S[1084]), (rocky_713 * 0.85d)), N.lerp, ref S[1085], J.Get(PAL_150, N.ringStone, ref S[1086]), (pth_715 * 0.5d));
} else if (J.Eq(J.Get(isl_703, N.pal, ref S[1087]), (Val)("tee"))) { _ = J.M(J.M(J.M(J.M(tmpC_152, N.copy, ref S[1088], J.Get(PAL_150, N.teeGrass, ref S[1089])), N.lerp, ref S[1090], J.Get(PAL_150, N.teeGold, ref S[1091]), ((1d - sstep_27(0.3d, 0.55d, n_706)) * 0.55d)), N.lerp, ref S[1092], J.Get(PAL_150, N.teeClay, ref S[1093]), (rocky_713 * 0.85d)), N.lerp, ref S[1094], J.Get(PAL_150, N.teeClay, ref S[1095]), (pth_715 * 0.5d));
} else if (J.Eq(J.Get(isl_703, N.pal, ref S[1096]), (Val)("bub"))) { _ = J.M(J.M(J.M(J.M(tmpC_152, N.copy, ref S[1097], J.Get(PAL_150, N.bubSand, ref S[1098])), N.lerp, ref S[1099], J.Get(PAL_150, N.bubCoral, ref S[1100]), ((1d - sstep_27(0.3d, 0.5d, n_706)) * 0.35d)), N.lerp, ref S[1101], J.Get(PAL_150, N.bubTeal, ref S[1102]), (rocky_713 * 0.8d)), N.lerp, ref S[1103], J.Get(PAL_150, N.bubTeal, ref S[1104]), (pth_715 * 0.3d));
_ = (grow_708 = (Val)(0d));
} else if (J.Eq(J.Get(isl_703, N.pal, ref S[1105]), (Val)("cap"))) { _ = J.M(J.M(J.M(J.M(tmpC_152, N.copy, ref S[1106], J.Get(PAL_150, N.capMoss, ref S[1107])), N.lerp, ref S[1108], J.Get(PAL_150, N.capLilac, ref S[1109]), ((1d - sstep_27(0.3d, 0.5d, n_706)) * 0.45d)), N.lerp, ref S[1110], J.Get(PAL_150, N.capDark, ref S[1111]), (rocky_713 * 0.9d)), N.lerp, ref S[1112], J.Get(PAL_150, N.capDark, ref S[1113]), (pth_715 * 0.4d));
_ = (grow_708 = (Val)(((J.N(J.Get(isl_703, N.grass, ref S[1114])) * (1d - rocky_713)) * (1d - sstep_27(0.2d, 0.6d, pth_715)))));
}















if (J.Eq(J.Get(isl_703, N.pal, ref S[1115]), (Val)("echo"))) { _ = J.M(J.M(J.M(J.M(tmpC_152, N.copy, ref S[1116], J.Get(PAL_150, N.sage, ref S[1117])), N.lerp, ref S[1118], J.Get(PAL_150, N.mistStone, ref S[1119]), (sstep_27(0.5d, 0.8d, n_706) * 0.5d)), N.lerp, ref S[1120], J.Get(PAL_150, N.sageD, ref S[1121]), (rocky_713 * 0.9d)), N.lerp, ref S[1122], J.Get(PAL_150, N.mistStone, ref S[1123]), (pth_715 * 0.7d));
_ = (grow_708 = (Val)(((J.N(J.Get(isl_703, N.grass, ref S[1124])) * (1d - rocky_713)) * (1d - sstep_27(0.2d, 0.6d, pth_715)))));
}
if (J.Eq(J.Get(isl_703, N.pal, ref S[1125]), (Val)("storm"))) { _ = J.M(J.M(J.M(J.M(tmpC_152, N.copy, ref S[1126], J.Get(PAL_150, N.stormMoss, ref S[1127])), N.lerp, ref S[1128], J.Get(PAL_150, N.slate, ref S[1129]), (sstep_27(0.45d, 0.75d, n_706) * 0.6d)), N.lerp, ref S[1130], J.Get(PAL_150, N.slateDark, ref S[1131]), (rocky_713 * 0.9d)), N.lerp, ref S[1132], J.Get(PAL_150, N.slate, ref S[1133]), (pth_715 * 0.7d));
_ = (grow_708 = (Val)(((J.N(J.Get(isl_703, N.grass, ref S[1134])) * (1d - rocky_713)) * (1d - sstep_27(0.2d, 0.6d, pth_715)))));
}
if (J.Eq(J.Get(isl_703, N.pal, ref S[1135]), (Val)("dune"))) { _ = J.M(J.M(J.M(tmpC_152, N.copy, ref S[1136], J.Get(PAL_150, N.sand, ref S[1137])), N.lerp, ref S[1138], J.Get(PAL_150, N.sandDark, ref S[1139]), (sstep_27(0.4d, 0.75d, n_706) * 0.5d)), N.lerp, ref S[1140], J.Get(PAL_150, N.sandDark, ref S[1141]), (rocky_713 * 0.6d));
_ = (grow_708 = (Val)(0d));
}
if (J.Eq(J.Get(isl_703, N.pal, ref S[1142]), (Val)("moon"))) { _ = J.M(J.M(J.M(J.M(tmpC_152, N.copy, ref S[1143], J.Get(PAL_150, N.moonDust, ref S[1144])), N.lerp, ref S[1145], J.Get(PAL_150, N.moonDark, ref S[1146]), (sstep_27(0.45d, 0.7d, n_706) * 0.6d)), N.lerp, ref S[1147], J.Get(PAL_150, N.moonDark, ref S[1148]), (rocky_713 * 0.5d)), N.lerp, ref S[1149], J.Get(PAL_150, N.moonPale, ref S[1150]), (pth_715 * 0.6d));
_ = (grow_708 = (Val)(0d));
}
if (J.Eq(J.Get(isl_703, N.pal, ref S[1151]), (Val)("bloom"))) { _ = J.M(J.M(J.M(J.M(tmpC_152, N.copy, ref S[1152], J.Get(PAL_150, N.jungle, ref S[1153])), N.lerp, ref S[1154], J.Get(PAL_150, N.jungleB, ref S[1155]), (sstep_27(0.4d, 0.75d, n_706) * 0.8d)), N.lerp, ref S[1156], J.Get(PAL_150, N.rockWarm, ref S[1157]), (rocky_713 * 0.8d)), N.lerp, ref S[1158], J.Get(PAL_150, N.earth, ref S[1159]), (pth_715 * 0.85d));
}
if (J.Eq(J.Get(isl_703, N.pal, ref S[1160]), (Val)("sun"))) { _ = J.M(J.M(J.M(J.M(tmpC_152, N.copy, ref S[1161], J.Get(PAL_150, N.sunStone, ref S[1162])), N.lerp, ref S[1163], J.Get(PAL_150, N.sunVein, ref S[1164]), (sstep_27(0.55d, 0.8d, n_706) * 0.7d)), N.lerp, ref S[1165], J.Get(PAL_150, N.rockWarm, ref S[1166]), (rocky_713 * 0.7d)), N.lerp, ref S[1167], J.Get(PAL_150, N.sunPath, ref S[1168]), (pth_715 * 0.8d));
_ = J.M(tmpC_152, N.lerp, ref S[1169], J.Get(PAL_150, N.sunPath, ref S[1170]), ((1d - sstep_27(10d, 13d, Lib.Hypot(lx_704, lz_705))) * 0.5d));
{ Arr t50 = J.It(SCOURTS_66); for (int it50 = 0; it50 < t50.n; it50++) { Val c_727 = t50.a[it50];
{ _ = J.M(tmpC_152, N.lerp, ref S[1171], J.Get(PAL_150, N.sunPath, ref S[1172]), ((1d - sstep_27(9.5d, 10.5d, Lib.Hypot((lx_704 - J.Xn(c_727, ref S[1173])), (lz_705 - J.Zn(c_727, ref S[1174]))))) * 0.35d));
} } }
_ = (grow_708 = (Val)(0d));
}
if (J.Eq(J.Get(isl_703, N.pal, ref S[1175]), (Val)("rime"))) { _ = J.M(J.M(J.M(J.M(tmpC_152, N.copy, ref S[1176], J.Get(PAL_150, N.snow, ref S[1177])), N.lerp, ref S[1178], J.Get(PAL_150, N.snowShade, ref S[1179]), (sstep_27(0.45d, 0.75d, n_706) * 0.7d)), N.lerp, ref S[1180], J.Get(PAL_150, N.iceRock, ref S[1181]), (rocky_713 * 0.9d)), N.lerp, ref S[1182], J.Get(PAL_150, N.frostPath, ref S[1183]), (pth_715 * 0.7d));
double dl_728 = Lib.Hypot((lx_704 - J.Xn(RLAKE_73, ref S[1184])), (lz_705 - J.Zn(RLAKE_73, ref S[1185])));
_ = J.M(tmpC_152, N.lerp, ref S[1186], J.Get(PAL_150, N.lakeIce, ref S[1187]), ((1d - sstep_27((J.Gn(RLAKE_73, N.r, ref S[1188]) - 1d), (J.Gn(RLAKE_73, N.r, ref S[1189]) + 1.5d), dl_728)) * (1d - ((1d - sstep_27((J.N(J.Get(RLAKE_73, N.isle, ref S[1190])) - 0.5d), J.N(J.Add(J.Get(RLAKE_73, N.isle, ref S[1191]), (Val)(1d))), dl_728)) * 0.8d))));
_ = (grow_708 = (Val)(0d));
}
return J.O(L61, tmpC_152, grow_708);
}
public static Val buildIsland_157(Val isl_729, Val p151_1) { Val grp_730 = J.Def(p151_1) ? p151_1 : (Val)new Three.Group();
double NS_734 = default(double);
Val pos_736 = default(Val);
Val S_731 = (J.T(out Val t51, J.Get(isl_729, N.S, ref S[1192])) ? t51 : (Val)(1d));
double fine_732 = (J.T(J.Get(isl_729, N.far, ref S[1193])) ? 0.45d : (J.T(out double t52, J.Gn(isl_729, N.fine, ref S[1194])) ? t52 : 1d));
double NR_733 = Lib.Max(6d, Lib.Round((((J.N(J.Get(isl_729, N.R, ref S[1195])) * J.N(S_731)) * 0.95d) * fine_732)));
NS_734 = Lib.Max(20d, Lib.Round((((J.N(J.Get(isl_729, N.R, ref S[1196])) * J.N(S_731)) * 2.6d) * fine_732)));
Val grow_735 = J.A();
pos_736 = J.A();
Val col_737 = J.A();
Val idx_738 = J.A();
_ = J.M(pos_736, N.push, ref S[1197], 0d, localH_132(isl_729, 0d, 0d), 0d);
Val s0_739 = surface_153(isl_729, 0d, 0d);
_ = J.M(grow_735, N.push, ref S[1198], J.Get(s0_739, N.grow, ref S[1199]));
_ = J.M(col_737, N.push, ref S[1200], J.Get(J.Get(s0_739, N.color, ref S[1201]), N.r, ref S[1202]), J.Get(J.Get(s0_739, N.color, ref S[1203]), N.g, ref S[1204]), J.Get(J.Get(s0_739, N.color, ref S[1205]), N.b, ref S[1206]));
{ double i_751 = 1d;
for (; (i_751 <= NR_733); i_751++) { { { double j_752 = 0d;
for (; (j_752 < NS_734); j_752++) { { double a_753 = (((j_752 / NS_734) * Math.PI) * 2d);
double r_754 = ((i_751 / NR_733) * edgeR_131(isl_729, a_753));
double lx_755 = (Lib.Cos(a_753) * r_754);
double lz_756 = (Lib.Sin(a_753) * r_754);
_ = J.M(pos_736, N.push, ref S[1207], (lx_755 * J.N(S_731)), localH_132(isl_729, lx_755, lz_756), (lz_756 * J.N(S_731)));
Val s_757 = surface_153(isl_729, lx_755, lz_756);
_ = J.M(grow_735, N.push, ref S[1208], J.Get(s_757, N.grow, ref S[1209]));
_ = J.M(col_737, N.push, ref S[1210], J.Get(J.Get(s_757, N.color, ref S[1211]), N.r, ref S[1212]), J.Get(J.Get(s_757, N.color, ref S[1213]), N.g, ref S[1214]), J.Get(J.Get(s_757, N.color, ref S[1215]), N.b, ref S[1216]));
} } }
} } }
_ = J.Set(isl_729, N.field, ref S[1217], J.O(L62, NR_733, NS_734, Lib.Float32Array_from(J.O(L46, J.Len(grow_735)), J.F2((_152, __758, i_759) => J.At(pos_736, ((J.N(i_759) * 3d) + 1d)))), Lib.Float32Array_from(col_737), Lib.Float32Array_from(grow_735)));
double vi_740(double i_760, double j_761) => ((1d + ((i_760 - 1d) * NS_734)) + (j_761 % NS_734));
{ double j_762 = 0d;
for (; (j_762 < NS_734); j_762++) { { _ = J.M(idx_738, N.push, ref S[1218], 0d, vi_740(1d, (j_762 + 1d)), vi_740(1d, j_762));
} } }
{ double i_763 = 1d;
for (; (i_763 < NR_733); i_763++) { { { double j_764 = 0d;
for (; (j_764 < NS_734); j_764++) { { _ = J.M(idx_738, N.push, ref S[1219], vi_740(i_763, j_764), vi_740(i_763, (j_764 + 1d)), vi_740((i_763 + 1d), j_764), vi_740(i_763, (j_764 + 1d)), vi_740((i_763 + 1d), (j_764 + 1d)), vi_740((i_763 + 1d), j_764));
} } }
} } }
Val top_741 = (Val)new Three.BufferGeometry();
_ = J.M(top_741, N.setAttribute, ref S[1220], "position", (Val)new Three.Float32BufferAttribute(pos_736, 3d));
_ = J.M(top_741, N.setAttribute, ref S[1221], "color", (Val)new Three.Float32BufferAttribute(col_737, 3d));
_ = J.M(top_741, N.setIndex, ref S[1222], idx_738);
_ = J.M(top_741, N.computeVertexNormals, ref S[1223]);
Val topMesh_742 = (Val)new Three.Mesh(top_741, M_shaders.patchGround_22((J.Eq(J.Get(isl_729, N.pal, ref S[1224]), (Val)("year")) ? M_shaders.patchSeason_7((Val)new Three.MeshLambertMaterial(J.O(L63, true))) : (Val)new Three.MeshLambertMaterial(J.O(L63, true))), J.GetK(GROUND_OF_155, J.Get(isl_729, N.pal, ref S[1225]))));
_ = J.Set(topMesh_742, N.receiveShadow, ref S[1226], true);
double NU_743 = Lib.Max(5d, Lib.Round((J.N(J.Get(isl_729, N.depth, ref S[1227])) / 3d)));
Val up_744 = J.A();
Val uc_745 = J.A();
Val ui_746 = J.A();
Val rnd_747 = rng_19((J.N(J.Get(isl_729, N.seed, ref S[1228])) * 77d));
{ double k_765 = 0d;
for (; (k_765 <= NU_743); k_765++) { { { double j_766 = 0d;
for (; (j_766 < NS_734); j_766++) { { double a_767 = (((j_766 / NS_734) * Math.PI) * 2d);
double t_768 = (k_765 / NU_743);
double R_769 = edgeR_131(isl_729, a_767);
double jit_770 = ((k_765 == 0d) ? 0d : ((fbm_25(J.N(J.Add((Val)(((Lib.Cos(a_767) * 3d) + (k_765 * 1.7d))), J.Get(isl_729, N.seed, ref S[1229]))), ((Lib.Sin(a_767) * 3d) + (k_765 * 0.9d))) - 0.5d) * 0.5d));
double rr_771 = ((R_769 * (1d - (Lib.Pow(t_768, 1.35d) * 0.97d))) * (1d + (jit_770 * (0.4d + t_768))));
double lx_772 = (Lib.Cos(a_767) * rr_771);
double lz_773 = (Lib.Sin(a_767) * rr_771);
double ex_774 = (Lib.Cos(a_767) * R_769);
double ez_775 = (Lib.Sin(a_767) * R_769);
double y_776 = ((localH_132(isl_729, ex_774, ez_775) - (((J.N(J.Get(isl_729, N.depth, ref S[1230])) * ((J.N(S_731) > 1d) ? 1.3d : 1d)) * Lib.Pow(t_768, 0.8d)) * (1d + (jit_770 * 0.5d)))) - ((k_765 == 0d) ? 0d : 0.2d));
_ = J.M(up_744, N.push, ref S[1231], (lx_772 * J.N(S_731)), y_776, (lz_773 * J.N(S_731)));
double band_777 = ((Lib.Sin(((y_776 * 0.9d) + (jit_770 * 4d))) * 0.5d) + 0.5d);
Val c_778 = ((k_765 == 0d) ? J.M(J.Get(surface_153(isl_729, (ex_774 * 0.99d), (ez_775 * 0.99d)), N.color, ref S[1232]), N.clone, ref S[1233]) : J.M(J.M(J.M(J.Get(PAL_150, N.rockWarm, ref S[1234]), N.clone, ref S[1235]), N.lerp, ref S[1236], J.Get(PAL_150, N.rock, ref S[1237]), band_777), N.lerp, ref S[1238], J.Get(PAL_150, N.rockDark, ref S[1239]), (sstep_27(0.15d, 1d, t_768) * 0.85d)));
if ((k_765 == 1d)) { _ = J.M(c_778, N.lerp, ref S[1240], J.Get(PAL_150, N.rockWarm, ref S[1241]), 0.5d);
}
if (J.Eq(J.Get(isl_729, N.pal, ref S[1242]), (Val)("cinder"))) { _ = J.M(J.M(c_778, N.lerp, ref S[1243], J.Get(PAL_150, N.basaltDark, ref S[1244]), 0.7d), N.lerp, ref S[1245], J.Get(PAL_150, N.glass, ref S[1246]), (band_777 * 0.25d));
}
if (J.Eq(J.Get(isl_729, N.pal, ref S[1247]), (Val)("clock"))) { _ = J.M(J.M(c_778, N.lerp, ref S[1248], J.Get(PAL_150, N.bark, ref S[1249]), 0.6d), N.lerp, ref S[1250], J.Get(PAL_150, N.mossDark, ref S[1251]), ((k_765 <= 1d) ? 0.5d : 0d));
}
if (J.Eq(J.Get(isl_729, N.pal, ref S[1252]), (Val)("rime"))) { _ = J.M(J.M(c_778, N.lerp, ref S[1253], J.Get(PAL_150, N.iceRock, ref S[1254]), 0.65d), N.lerp, ref S[1255], J.Get(PAL_150, N.snowShade, ref S[1256]), (band_777 * 0.2d));
if ((k_765 <= 1d)) { _ = J.M(c_778, N.lerp, ref S[1257], J.Get(PAL_150, N.snow, ref S[1258]), 0.6d);
}
}
if (J.Eq(J.Get(isl_729, N.pal, ref S[1259]), (Val)("dune"))) { _ = J.M(c_778, N.lerp, ref S[1260], J.Get(PAL_150, N.sandDark, ref S[1261]), 0.5d);
}
if (J.Eq(J.Get(isl_729, N.pal, ref S[1262]), (Val)("moon"))) { _ = J.M(c_778, N.lerp, ref S[1263], J.Get(PAL_150, N.moonDark, ref S[1264]), 0.6d);
}
if (J.Eq(J.Get(isl_729, N.pal, ref S[1265]), (Val)("storm"))) { _ = J.M(c_778, N.lerp, ref S[1266], J.Get(PAL_150, N.slateDark, ref S[1267]), 0.6d);
}
if (J.Eq(J.Get(isl_729, N.pal, ref S[1268]), (Val)("prism"))) { _ = J.M(c_778, N.lerp, ref S[1269], J.Get(PAL_150, N.amethystD, ref S[1270]), 0.6d);
}
if (J.Eq(J.Get(isl_729, N.pal, ref S[1271]), (Val)("cap"))) { _ = J.M(c_778, N.lerp, ref S[1272], J.Get(PAL_150, N.capDark, ref S[1273]), 0.6d);
}
if (J.Eq(J.Get(isl_729, N.pal, ref S[1274]), (Val)("bub"))) { _ = J.M(c_778, N.lerp, ref S[1275], J.Get(PAL_150, N.bubTeal, ref S[1276]), 0.6d);
}
if (J.Eq(J.Get(isl_729, N.pal, ref S[1277]), (Val)("roll"))) { _ = J.M(J.M(c_778, N.lerp, ref S[1278], J.Get(PAL_150, N.rollRock, ref S[1279]), 0.6d), N.lerp, ref S[1280], J.Get(PAL_150, N.rollDark, ref S[1281]), ((k_765 <= 1d) ? 0.3d : 0d));
}
if (J.Eq(J.Get(isl_729, N.pal, ref S[1282]), (Val)("gliss"))) { _ = J.M(J.M(c_778, N.lerp, ref S[1283], J.Get(PAL_150, N.glissRock, ref S[1284]), 0.6d), N.lerp, ref S[1285], J.Get(PAL_150, N.glissShade, ref S[1286]), ((k_765 <= 1d) ? 0.4d : 0d));
}
if (J.Eq(J.Get(isl_729, N.pal, ref S[1287]), (Val)("mum"))) { _ = J.M(J.M(c_778, N.lerp, ref S[1288], J.Get(PAL_150, N.mumFlag, ref S[1289]), 0.6d), N.lerp, ref S[1290], J.Get(PAL_150, N.mumDark, ref S[1291]), ((k_765 <= 1d) ? 0.3d : 0d));
}
if (J.Eq(J.Get(isl_729, N.pal, ref S[1292]), (Val)("span"))) { _ = J.M(J.M(c_778, N.lerp, ref S[1293], J.Get(PAL_150, N.spanStone, ref S[1294]), 0.6d), N.lerp, ref S[1295], J.Get(PAL_150, N.spanDark, ref S[1296]), ((k_765 <= 1d) ? 0.3d : 0d));
}
if (J.Eq(J.Get(isl_729, N.pal, ref S[1297]), (Val)("sway"))) { _ = J.M(J.M(c_778, N.lerp, ref S[1298], J.Get(PAL_150, N.swayLoam, ref S[1299]), 0.6d), N.lerp, ref S[1300], J.Get(PAL_150, N.swayDark, ref S[1301]), ((k_765 <= 1d) ? 0.3d : 0d));
}
if (J.Eq(J.Get(isl_729, N.pal, ref S[1302]), (Val)("slip"))) { _ = J.M(J.M(c_778, N.lerp, ref S[1303], J.Get(PAL_150, N.slipClay, ref S[1304]), 0.6d), N.lerp, ref S[1305], J.Get(PAL_150, N.slipDark, ref S[1306]), ((k_765 <= 1d) ? 0.3d : 0d));
}
if (J.Eq(J.Get(isl_729, N.pal, ref S[1307]), (Val)("lode"))) { _ = J.M(J.M(c_778, N.lerp, ref S[1308], J.Get(PAL_150, N.lodeSlate, ref S[1309]), 0.6d), N.lerp, ref S[1310], J.Get(PAL_150, N.lodeDark, ref S[1311]), ((k_765 <= 1d) ? 0.3d : 0d));
}
if (J.Eq(J.Get(isl_729, N.pal, ref S[1312]), (Val)("trun"))) { _ = J.M(J.M(c_778, N.lerp, ref S[1313], J.Get(PAL_150, N.trunRust, ref S[1314]), 0.55d), N.lerp, ref S[1315], J.Get(PAL_150, N.trunDark, ref S[1316]), ((k_765 <= 1d) ? 0.3d : 0d));
}
if (J.Eq(J.Get(isl_729, N.pal, ref S[1317]), (Val)("wool"))) { _ = J.M(J.M(c_778, N.lerp, ref S[1318], J.Get(PAL_150, N.woolStone, ref S[1319]), 0.6d), N.lerp, ref S[1320], J.Get(PAL_150, N.woolDark, ref S[1321]), ((k_765 <= 1d) ? 0.3d : 0d));
}
if (J.Eq(J.Get(isl_729, N.pal, ref S[1322]), (Val)("weir"))) { _ = J.M(J.M(c_778, N.lerp, ref S[1323], J.Get(PAL_150, N.weirStone, ref S[1324]), 0.6d), N.lerp, ref S[1325], J.Get(PAL_150, N.weirDark, ref S[1326]), ((k_765 <= 1d) ? 0.3d : 0d));
}
if (J.Eq(J.Get(isl_729, N.pal, ref S[1327]), (Val)("tind"))) { _ = J.M(J.M(c_778, N.lerp, ref S[1328], J.Get(PAL_150, N.tindRock, ref S[1329]), 0.55d), N.lerp, ref S[1330], J.Get(PAL_150, N.tindDark, ref S[1331]), ((k_765 <= 1d) ? 0.35d : 0d));
}
if (J.Eq(J.Get(isl_729, N.pal, ref S[1332]), (Val)("year"))) { _ = J.M(J.M(c_778, N.lerp, ref S[1333], J.Get(PAL_150, N.yearStone, ref S[1334]), 0.55d), N.lerp, ref S[1335], J.Get(PAL_150, N.yearDark, ref S[1336]), ((k_765 <= 1d) ? 0.35d : 0d));
}
if (J.Eq(J.Get(isl_729, N.pal, ref S[1337]), (Val)("ring"))) { _ = J.M(J.M(c_778, N.lerp, ref S[1338], J.Get(PAL_150, N.ringStone, ref S[1339]), 0.55d), N.lerp, ref S[1340], J.Get(PAL_150, N.ringDark, ref S[1341]), ((k_765 <= 1d) ? 0.35d : 0d));
}
if (J.Eq(J.Get(isl_729, N.pal, ref S[1342]), (Val)("tee"))) { _ = J.M(J.M(c_778, N.lerp, ref S[1343], J.Get(PAL_150, N.teeClay, ref S[1344]), 0.5d), N.lerp, ref S[1345], J.Get(PAL_150, N.teeDark, ref S[1346]), ((k_765 <= 1d) ? 0.3d : 0d));
}
if (J.Eq(J.Get(isl_729, N.pal, ref S[1347]), (Val)("echo"))) { _ = J.M(J.M(c_778, N.lerp, ref S[1348], J.Get(PAL_150, N.sageD, ref S[1349]), 0.5d), N.lerp, ref S[1350], J.Get(PAL_150, N.mistStone, ref S[1351]), ((k_765 <= 1d) ? 0.3d : 0d));
}
if (J.Eq(J.Get(isl_729, N.pal, ref S[1352]), (Val)("bloom"))) { _ = J.M(J.M(c_778, N.lerp, ref S[1353], J.Get(PAL_150, N.earth, ref S[1354]), 0.4d), N.lerp, ref S[1355], J.Get(PAL_150, N.jungle, ref S[1356]), ((k_765 <= 1d) ? 0.5d : 0d));
}
if (J.Eq(J.Get(isl_729, N.pal, ref S[1357]), (Val)("sun"))) { _ = J.M(J.M(c_778, N.lerp, ref S[1358], J.Get(PAL_150, N.sunVein, ref S[1359]), 0.45d), N.lerp, ref S[1360], J.Get(PAL_150, N.sunStone, ref S[1361]), ((k_765 <= 1d) ? 0.6d : 0d));
}
if (J.Eq(J.Get(isl_729, N.pal, ref S[1362]), (Val)("tide"))) { _ = J.M(J.M(c_778, N.lerp, ref S[1363], J.Get(PAL_150, N.shoreRock, ref S[1364]), 0.6d), N.lerp, ref S[1365], J.Get(PAL_150, N.sand, ref S[1366]), ((k_765 <= 1d) ? 0.4d : 0d));
}
_ = J.M(uc_745, N.push, ref S[1367], J.Get(c_778, N.r, ref S[1368]), J.Get(c_778, N.g, ref S[1369]), J.Get(c_778, N.b, ref S[1370]));
_ = J.C(rnd_747);
} } }
} } }
double uv_748(double k_779, double j_780) => ((k_779 * NS_734) + (j_780 % NS_734));
{ double k_781 = 0d;
for (; (k_781 < NU_743); k_781++) { { { double j_782 = 0d;
for (; (j_782 < NS_734); j_782++) { { _ = J.M(ui_746, N.push, ref S[1371], uv_748(k_781, j_782), uv_748((k_781 + 1d), j_782), uv_748(k_781, (j_782 + 1d)), uv_748(k_781, (j_782 + 1d)), uv_748((k_781 + 1d), j_782), uv_748((k_781 + 1d), (j_782 + 1d)));
} } }
} } }
Val under_749 = (Val)new Three.BufferGeometry();
_ = J.M(under_749, N.setAttribute, ref S[1372], "position", (Val)new Three.Float32BufferAttribute(up_744, 3d));
_ = J.M(under_749, N.setAttribute, ref S[1373], "color", (Val)new Three.Float32BufferAttribute(uc_745, 3d));
_ = J.M(under_749, N.setIndex, ref S[1374], ui_746);
if (!J.T(J.Get(isl_729, N.pal, ref S[1375]))) { _ = (under_749 = J.M(under_749, N.toNonIndexed, ref S[1376]));
}
_ = J.M(under_749, N.computeVertexNormals, ref S[1377]);
Val underMesh_750 = (Val)new Three.Mesh(under_749, M_shaders.patchRock_23((Val)new Three.MeshLambertMaterial(J.O(L64, true, !J.T(J.Get(isl_729, N.pal, ref S[1378])))), !!J.T(J.Get(isl_729, N.pal, ref S[1379])), false));
_ = J.Set(underMesh_750, N.castShadow, ref S[1380], false);
_ = J.Set(underMesh_750, N.receiveShadow, ref S[1381], true);
_ = J.M(grp_730, N.add, ref S[1382], topMesh_742, underMesh_750);
_ = J.M(J.Get(grp_730, N.position, ref S[1383]), N.set, ref S[1384], J.Get(isl_729, N.cx, ref S[1385]), J.Get(isl_729, N.cy, ref S[1386]), J.Get(isl_729, N.cz, ref S[1387]));
_ = J.Set(J.Get(grp_730, N.userData, ref S[1390]), N.isle, ref S[1391], J.Get(isl_729, N.id, ref S[1389]));
_ = J.Set(J.Get(topMesh_742, N.userData, ref S[1393]), N.top, ref S[1394], true);
return grp_730;
}
public static Val instanced_158(Val scene_783, Val model_784, Val mats_785, bool shadow_786) { Val out_787 = default(Val);
_ = J.M(model_784, N.updateMatrixWorld, ref S[1395], true);
out_787 = J.A();
_ = J.M(model_784, N.traverse, ref S[1396], J.F1((_156, o_788) => { Val im_789 = default(Val);
Val m_790 = default(Val);
if (!J.T(J.Get(o_788, N.isMesh, ref S[1397]))) { return default(Val);
}
im_789 = (Val)new Three.InstancedMesh(J.Get(o_788, N.geometry, ref S[1398]), M_shaders.patchLit_16(J.Get(o_788, N.material, ref S[1399])), J.Len(mats_785));
m_790 = (Val)new Three.Matrix4();
_ = J.M(mats_785, N.forEach, ref S[1400], J.F2((_157, pm_791, i_792) => { _ = J.M(m_790, N.multiplyMatrices, ref S[1401], pm_791, J.Get(o_788, N.matrixWorld, ref S[1402]));
_ = J.M(im_789, N.setMatrixAt, ref S[1403], i_792, m_790);
return default(Val);
}));
_ = J.Set(im_789, N.castShadow, ref S[1404], shadow_786);
_ = J.Set(im_789, N.receiveShadow, ref S[1405], true);
_ = J.Set(im_789, N.frustumCulled, ref S[1406], false);
_ = J.M(scene_783, N.add, ref S[1407], im_789);
_ = J.M(out_787, N.push, ref S[1408], im_789);
return default(Val);
}));
return out_787;
}
public static Val placeModel_159(Val scene_793, Val model_794, Val pos_795, double scale_796, double rotY_797, bool shadow_798) { Val o_799 = J.M(model_794, N.clone, ref S[1409], true);
_ = M_shaders.patchTree_26(o_799);
_ = J.M(J.Get(o_799, N.position, ref S[1410]), N.copy, ref S[1411], pos_795);
_ = J.M(J.Get(o_799, N.scale, ref S[1412]), N.setScalar, ref S[1413], scale_796);
_ = J.Set(J.Get(o_799, N.rotation, ref S[1415]), N.y, ref S[1416], rotY_797);
_ = J.M(o_799, N.traverse, ref S[1417], J.F1((_159, c_800) => { if (J.T(J.Get(c_800, N.isMesh, ref S[1418]))) { _ = J.Set(c_800, N.castShadow, ref S[1419], shadow_798);
_ = J.Set(c_800, N.receiveShadow, ref S[1420], true);
}
return default(Val);
}));
_ = J.M(scene_793, N.add, ref S[1421], o_799);
return o_799;
}
public static Val placeProp_160(Val scene_801, Val model_802, string id_803, double lx_804, double lz_805, double s_806, double ry_807, double cr_808) { Val p_809 = P_139((Val)(id_803), lx_804, lz_805, (-0.05d));
Val o_810 = placeModel_159(scene_801, model_802, p_809, s_806, ry_807, true);
if (J.T(cr_808)) { _ = J.M(colliders_146, N.push, ref S[1422], J.O(L65, J.X(p_809, ref S[1423]), J.Z(p_809, ref S[1424]), cr_808, (J.Yn(p_809, ref S[1425]) + 6d)));
}
return o_810;
}
public static Val fieldAt_163(Val isl_811, Val k_812, Val ang_813) { Val NS_815 = default(Val);
Val t56 = J.Get(isl_811, N.field, ref S[1426]);
Val NR_814 = J.Get(t56, N.NR, ref S[1427]);
NS_815 = J.Get(t56, N.NS, ref S[1428]);
Val y_816 = J.Get(t56, N.y, ref S[1429]);
Val col_817 = J.Get(t56, N.col, ref S[1430]);
Val grow_818 = J.Get(t56, N.grow, ref S[1431]);
double fi_819 = Lib.Min((J.N(NR_814) - 0.001d), (J.N(k_812) * J.N(NR_814)));
double fj_820 = ((J.N(ang_813) / 6.283185307d) * J.N(NS_815));
double i_821 = Math.Floor(fi_819);
double j_822 = Math.Floor(fj_820);
double u_823 = (fi_819 - i_821);
double v_824 = (fj_820 - j_822);
double at_825(double a_828, double b_829) => ((a_828 == 0d) ? 0d : ((1d + ((a_828 - 1d) * J.N(NS_815))) + (b_829 % J.N(NS_815))));
Val p_826 = J.A(at_825(i_821, j_822), at_825(i_821, (j_822 + 1d)), at_825((i_821 + 1d), j_822), at_825((i_821 + 1d), (j_822 + 1d)));
Val w_827 = J.A(((1d - u_823) * (1d - v_824)), ((1d - u_823) * v_824), (u_823 * (1d - v_824)), (u_823 * v_824));
_ = J.Set(FA_162, N.y, ref S[1436], J.Set(FA_162, N.r, ref S[1435], J.Set(FA_162, N.g, ref S[1434], J.Set(FA_162, N.b, ref S[1433], J.Set(FA_162, N.grow, ref S[1432], 0d)))));
{ double q_830 = 0d;
for (; (q_830 < 4d); q_830++) { { Val n_831 = J.At(p_826, q_830);
Val m_832 = J.At(w_827, q_830);
_ = J.Set(FA_162, N.y, ref S[1438], (J.Yn(FA_162, ref S[1437]) + (J.N(J.GetK(y_816, n_831)) * J.N(m_832))));
_ = J.Set(FA_162, N.grow, ref S[1440], J.Add(J.Get(FA_162, N.grow, ref S[1439]), (Val)((J.N(J.GetK(grow_818, n_831)) * J.N(m_832)))));
_ = J.Set(FA_162, N.r, ref S[1442], (J.Gn(FA_162, N.r, ref S[1441]) + (J.N(J.At(col_817, (J.N(n_831) * 3d))) * J.N(m_832))));
_ = J.Set(FA_162, N.g, ref S[1444], J.Add(J.Get(FA_162, N.g, ref S[1443]), (Val)((J.N(J.At(col_817, ((J.N(n_831) * 3d) + 1d))) * J.N(m_832)))));
_ = J.Set(FA_162, N.b, ref S[1446], J.Add(J.Get(FA_162, N.b, ref S[1445]), (Val)((J.N(J.At(col_817, ((J.N(n_831) * 3d) + 2d))) * J.N(m_832)))));
} } }
return FA_162;
}
public static Val worldKey_164(Val l_833) { if (!J.T(l_833)) { return (Val)("wisp");
}
if (J.Eq(l_833, (Val)("sun"))) { return (Val)("sun");
}
if (J.T(J.M(l_833, N.startsWith, ref S[1447], "road-"))) { _ = (l_833 = J.M(l_833, N.slice, ref S[1448], 5d));
}
return (J.T(J.M(CINDER_ISLES_34, N.includes, ref S[1449], l_833)) ? (Val)("cinder") : (J.T(J.M(SOLO_64, N.includes, ref S[1450], l_833)) ? l_833 : (Val)("wisp")));
}
public static Val groundJobs_165(Val w_834) { return J.M((J.T(out Val t57, J.Get(world_161, N.grounds, ref S[1451])) ? t57 : J.A()), N.filter, ref S[1452], J.F1((_165, q_835) => (Val)((!J.T(J.Get(q_835, N.done, ref S[1453])) && J.Eq(J.Get(q_835, N.w, ref S[1454]), w_834)))));
}
public static Val makeGround_166(Val q_836) { _ = J.Set(q_836, N.done, ref S[1455], true);
_ = buildIsland_157(J.Get(q_836, N.isl, ref S[1456]), J.Get(q_836, N.grp, ref S[1457]));
return default(Val);
}
public static bool growOne_167(Val w_837) { Val jobs_838 = J.Get(world_161, N.grassJobs, ref S[1458]);
double bi_839 = J.N(J.M(jobs_838, N.findIndex, ref S[1459], J.F1((_168, j_846) => (Val)(J.Eq(J.Get(j_846, N.w, ref S[1460]), w_837)))));
if ((bi_839 < 0d)) { return false;
}
Val j_840 = J.At(jobs_838, bi_839);
Val isl_841 = J.Get(j_840, N.isl, ref S[1461]);
Val R_842 = J.Get(j_840, N.R, ref S[1462]);
Val S_843 = J.Get(j_840, N.S, ref S[1463]);
Val squares_844 = Lib.Quick_grow(j_840, isl_841, world_161, 26d);
Val gm_845 = M_shaders.makeGrass_35(squares_844, J.Get(world_161, N.quality, ref S[1464]));
_ = J.Set(gm_845, N.userData, ref S[1470], J.O(L66, J.Get(isl_841, N.cx, ref S[1465]), J.Get(isl_841, N.cz, ref S[1466]), (J.N(J.Get(isl_841, N.R, ref S[1467])) * J.N(S_843)), J.Get(isl_841, N.id, ref S[1468]), J.GetK(J.A(J.A(16d, 62d, 0.22d), J.A(24d, 90d, 0.35d), J.A(40d, 130d, 0.6d)), J.Get(world_161, N.quality, ref S[1469]))));
if (J.Eq(J.Get(isl_841, N.pal, ref S[1471]), (Val)("year"))) { _ = J.Set(J.Get(J.Get(J.Get(gm_845, N.material, ref S[1475]), N.uniforms, ref S[1476]), N.uSeasonOn, ref S[1477]), N.value, ref S[1478], 1d);
}
if (J.Eq(J.Get(isl_841, N.id, ref S[1479]), (Val)("main"))) { _ = J.Set(J.Get(J.Get(J.Get(gm_845, N.material, ref S[1483]), N.uniforms, ref S[1484]), N.uGold, ref S[1485]), N.value, ref S[1486], 1d);
}
_ = J.M(J.Get(world_161, N.scene, ref S[1487]), N.add, ref S[1488], gm_845);
_ = J.M(J.Get(world_161, N.grassMeshes, ref S[1489]), N.push, ref S[1490], gm_845);
if (J.NN(out Val t61, J.Get(world_161, N.onGrass, ref S[1491]))) { _ = J.CS(t61, world_161, gm_845); }
_ = J.M(jobs_838, N.splice, ref S[1492], bi_839, 1d);
_ = J.Set(J.Get(gm_845, N.userData, ref S[1494]), N.job, ref S[1495], j_840);
_ = J.Set(j_840, N.blades, ref S[1496], Val.Null);
return true;
}
public static Val mowFar_168(Val pos_847) { if (J.T(J.Get(world_161, N.hold, ref S[1497]))) { return default(Val);
}
{ double i_848 = (J.Len(J.Get(world_161, N.grassMeshes, ref S[1498])) - 1d);
for (; (i_848 >= 0d); i_848--) { { Val gm_849 = J.At(J.Get(world_161, N.grassMeshes, ref S[1499]), i_848);
Val j_850 = J.Get(J.Get(gm_849, N.userData, ref S[1500]), N.job, ref S[1501]);
if ((Lib.Hypot((J.Xn(pos_847, ref S[1510]) - J.Xn(J.Get(gm_849, N.userData, ref S[1511]), ref S[1512])), (J.Zn(pos_847, ref S[1513]) - J.Zn(J.Get(gm_849, N.userData, ref S[1514]), ref S[1515]))) < J.N(J.Add((Val)(1500d), J.Get(J.Get(gm_849, N.userData, ref S[1516]), N.R, ref S[1517]))))) { continue;
}
_ = J.M(J.Get(world_161, N.scene, ref S[1518]), N.remove, ref S[1519], gm_849);
{ Arr t63 = J.It(J.Get(gm_849, N.children, ref S[1520])); for (int it63 = 0; it63 < t63.n; it63++) { Val c_851 = t63.a[it63];
{ _ = J.M(J.Get(c_851, N.geometry, ref S[1521]), N.dispose, ref S[1522]);
} } }
_ = J.M(J.Get(gm_849, N.material, ref S[1523]), N.dispose, ref S[1524]);
_ = J.M(J.Get(world_161, N.grassMeshes, ref S[1525]), N.splice, ref S[1526], i_848, 1d);
_ = J.Set(j_850, N.n, ref S[1527], 0d);
_ = J.Set(j_850, N.R, ref S[1530], rng_19((555d + (J.N(J.Get(J.Get(j_850, N.isl, ref S[1528]), N.seed, ref S[1529])) * 7919d))));
_ = J.M(J.Get(world_161, N.grassJobs, ref S[1531]), N.push, ref S[1532], j_850);
} } }
return default(Val);
}
public static Val buildWorld_169(Val scene_852, Val assets_853, double quality_854) { Val R_855 = default(Val);
Val spots_857 = default(Val);
Val keepClear_861 = default(Val);
Val lh_888 = default(Val);
Val wm_900 = default(Val);
R_855 = rng_19(1234d);
_ = J.Set(world_161, N.grounds, ref S[1536], J.M(ISLANDS_121, N.map, ref S[1533], J.F1((_171, isl_901) => { Val grp_902 = (Val)new Three.Group();
_ = J.M(scene_852, N.add, ref S[1534], grp_902);
return J.O(L67, isl_901, grp_902, worldKey_164(LEVEL_OF_125(J.Get(isl_901, N.id, ref S[1535]))), false);
})));
Val far_856 = J.A(J.O(L68, "far1", (-190d), 20d, (-780d), 110d, 70d, 11d, 0.1d, 1d, J.A(), J.F2((_172, x_903, z_904) => (Val)((((34d * g_26(J.N(J.Add(x_903, (Val)(20d))), J.N(z_904), 30d)) + (22d * g_26((J.N(x_903) - 40d), J.N(J.Add(z_904, (Val)(20d))), 22d))) + ((fbm_25((J.N(x_903) * 0.03d), (J.N(z_904) * 0.03d)) - 0.5d) * 8d))))), J.O(L68, "far2", 390d, (-8d), (-330d), 60d, 44d, 12d, 0.11d, 1d, J.A(), J.F2((_173, x_905, z_906) => (Val)(((26d * g_26(J.N(x_905), J.N(z_906), 18d)) + ((fbm_25((J.N(x_905) * 0.04d), (J.N(z_906) * 0.04d)) - 0.5d) * 6d))))), J.O(L68, "far3", (-300d), 40d, (-140d), 44d, 36d, 13d, 0.12d, 1d, J.A(), J.F2((_174, x_907, z_908) => (Val)(((15d * g_26(J.N(J.Add(x_907, (Val)(8d))), J.N(z_908), 12d)) + ((fbm_25((J.N(x_907) * 0.05d), (J.N(z_908) * 0.05d)) - 0.5d) * 5d))))), J.O(L68, "far4", 175d, 60d, 300d, 36d, 30d, 14d, 0.12d, 1d, J.A(), J.F2((_175, x_909, z_910) => (Val)((10d * g_26(J.N(x_909), J.N(z_910), 10d))))));
{ Arr t64 = J.It(far_856); for (int it64 = 0; it64 < t64.n; it64++) { Val f_911 = t64.a[it64];
{ _ = J.M(scene_852, N.add, ref S[1537], buildIsland_157((Val)J.O0().Spread(f_911).Put(N.far, true), default(Val)));
} } }
{ double i_912 = 0d;
for (; (i_912 < 14d); i_912++) { { double cxx_915 = default(double);
double czz_916 = default(double);
double a_913 = (J.N(J.C(R_855)) * 6.28d);
double d_914 = (70d + (J.N(J.C(R_855)) * 220d));
cxx_915 = (Lib.Cos(a_913) * d_914);
czz_916 = ((-88d) + (Lib.Sin(a_913) * d_914));
Val near_917 = (J.T(out Val t65, J.M(ISLANDS_121, N.some, ref S[1538], J.F1((_176, isl_918) => (Val)((Lib.Hypot((cxx_915 - J.Gn(isl_918, N.cx, ref S[1543])), (czz_916 - J.Gn(isl_918, N.cz, ref S[1544]))) < (((J.N(J.Get(isl_918, N.R, ref S[1545])) * J.N((J.T(out Val t67, J.Get(isl_918, N.S, ref S[1546])) ? t67 : (Val)(1d)))) * 1.2d) + 14d)))))) ? t65 : J.M(LANES_144, N.some, ref S[1547], J.F1((_177, p177_0) => { Val p_919 = J.At(p177_0, 0d);
Val q_920 = J.At(p177_0, 1d);
return (Val)((segDist_145(cxx_915, czz_916, p_919, q_920) < 30d)); })));
if (J.T(near_917)) { _ = J.C(R_855);
_ = J.C(R_855);
_ = J.C(R_855);
continue;
}
_ = J.M(scene_852, N.add, ref S[1548], buildIsland_157(J.O(L68, ("crumb" + J.S(i_912)), (Lib.Cos(a_913) * d_914), ((-10d) + (J.N(J.C(R_855)) * 50d)), czz_916, (2d + (J.N(J.C(R_855)) * 5d)), (4d + (J.N(J.C(R_855)) * 7d)), (20d + i_912), 0.14d, 1d, J.A(), J.F0((_178) => (Val)(0d))), default(Val)));
} } }
spots_857 = (Val)J.O0();
Val TS_858(Val id_921) => (J.NN(out Val t69, J.GetK(spots_857, J.Tmp(out Val t68, LEVEL_OF_125(id_921)))) ? t69 : (Val)J.SetK(spots_857, t68, J.O(L69, J.A(), J.A(), J.A(J.A(), J.A(), J.A(), J.A(), J.A()))));
Val RS_859(string id_922) => J.Get(TS_858((Val)(id_922)), N.rocks, ref S[1549]);
Val M_860(Val p_923, Val s_924, Val ry_925, double sy_926) => J.M((Val)new Three.Matrix4(), N.compose, ref S[1550], p_923, J.M((Val)new Three.Quaternion(), N.setFromAxisAngle, ref S[1551], (Val)new Three.Vector3(0d, 1d, 0d), ry_925), (Val)new Three.Vector3(s_924, (J.N(s_924) * sy_926), s_924));
keepClear_861 = (Val)J.A0().Add(J.A("home", 0d, 0d, 30d)).Add(J.A("main", 0d, 0d, 12d)).Add(J.A("main", 6d, 34d, 6d)).Add(J.A("main", 22d, (-30d), 9d)).Add(J.A("main", (-26d), (-8d), 13d)).Add(J.A("main", J.Get(POND_84, N.lx, ref S[1552]), J.Get(POND_84, N.lz, ref S[1553]), 12d)).Add(J.A("main", (-4d), (-40d), 9d)).Add(J.A("main", 14d, 26d, 9d)).Add(J.A("main", (-14d), 30d, 7d)).Add(J.A("main", 0d, 46d, 8d)).Add(J.A("perch", 0d, 0d, 4d)).Add(J.A("crown", 0d, 0d, 3.5d)).Add(J.A("mist", 0d, 0d, 22d)).Add(J.A("mist", (-41d), 0d, 8d)).Add(J.A("mist", (-24d), 5d, 6d)).Add(J.A("mist", 4d, 28d, 7d)).Add(J.A("mist", 24d, (-22d), 11d)).Add(J.A("mist", 14d, (-27d), 6d)).Add(J.A("mist", (-20d), 26d, 8d)).Add(J.A("ledge", 0d, 0d, 3.5d)).Add(J.A("gale", 0d, 0d, 11d)).Add(J.A("gale", 36d, 0d, 8d)).Add(J.A("gale", (-7d), (-9d), 5d)).Add(J.A("gale", 15d, 15d, 5d)).Add(J.A("gale", 24d, 8d, 7d)).AddAll(J.M(CRESTS_80, N.map, ref S[1554], J.F1((_182, c_927) => J.A("gale", (J.Gn(c_927, N.lx, ref S[1555]) / SC_28), (J.Gn(c_927, N.lz, ref S[1556]) / SC_28), 8d)))).Add(J.A("dusk", 0d, 4d, 9d)).Add(J.A("dusk", 0d, (-38d), 8d)).Add(J.A("dusk", (-26d), (-6d), 7d)).Add(J.A("dusk", 26d, 2d, 10d)).Add(J.A("dusk", 0d, 33d, 8d)).Add(J.A("main", 35d, (-10d), 11d)).Add(J.A("main", (-36d), 16d, 11d)).Add(J.A("main", (-12d), 6d, 5d)).Add(J.A("main", (-36d), (-6d), 9d)).Add(J.A("main", (-26d), 8d, 6d)).Add(J.A("mist", 31d, 12d, 10d)).Add(J.A("mist", 4d, (-36d), 6d)).Add(J.A("mist", (-33d), (-19d), 10d)).Add(J.A("gale", 16d, (-14d), 5d)).Add(J.A("gale", 4d, (-14d), 5d)).Add(J.A("gale", 26d, (-12d), 4d)).Add(J.A("gale", (-24d), (-4d), 6d)).Add(J.A("gale", (-16d), 6d, 5d)).Add(J.A("gale", (-25d), 15d, 13d)).Add(J.A("dusk", (-25d), 27d, 10d)).Add(J.A("dusk", 22d, (-28d), 6d)).Add(J.A("hush", 20d, 11d, 11d)).Add(J.A("hush", (-24d), 8d, 4d)).Add(J.A("hush", (-18d), 18d, 4d)).Add(J.A("hush", (-4d), 26d, 4d)).Add(J.A("hush", 12d, 24d, 4d)).Add(J.A("hush", 26d, (-6d), 4d)).Add(J.A("hush", 14d, (-22d), 4d)).Add(J.A("hush", (-6d), (-26d), 4d)).Add(J.A("hush", (-22d), (-14d), 4d)).Add(J.A("main", (-14d), (-28d), 8d)).Add(J.A("mist", (-12d), (-24d), 11d)).Add(J.A("gale", (-18d), (-22d), 10d)).Add(J.A("dusk", 14d, 12d, 9d)).Add(J.A("main", 16d, (-14d), 10d)).Add(J.A("mist", 18d, 14d, 5d)).Add(J.A("gale", (-6d), 26d, 7d)).Add(J.A("dusk", (-20d), (-26d), 6d)).Add(J.A("dusk", 26d, 18d, 2d)).Add(J.A("dusk", 20d, (-16d), 2d)).Add(J.A("dusk", (-8d), (-26d), 2d)).Add(J.A("dusk", (-30d), (-16d), 2d)).Add(J.A("dusk", (-14d), 4d, 2d)).Add(J.A("hush", 0d, 0d, 10d)).Add(J.A("hush", (-30d), 0d, 8d)).Add(J.A("hush", (-15d), (-3d), 5d)).AddAll(J.M(HUSH_TIERS_81, N.map, ref S[1557], J.F1((_183, t_928) => J.A("hush", (J.Gn(t_928, N.lx, ref S[1558]) / SC_28), (J.Gn(t_928, N.lz, ref S[1559]) / SC_28), 6d))));
Val clear_862(string id_929, double lx_930, double lz_931) => J.M(keepClear_861, N.some, ref S[1560], J.F1((_185, k_932) => (Val)((J.Eq(J.At(k_932, 0d), (Val)(id_929)) && (Lib.Hypot((lx_930 - J.N(J.At(k_932, 1d))), (lz_931 - J.N(J.At(k_932, 2d)))) < J.N(J.At(k_932, 3d)))))));
Val scatterTrees_863(string id_933, double count_934, double minR_935, double maxR_936) { Val isl_937 = J.GetK(byId_123, id_933);
{ double n_938 = 0d;
double tries_939 = 0d;
for (; ((n_938 < count_934) && (tries_939 < (count_934 * 30d))); tries_939++) { { double a_940 = (J.N(J.C(R_855)) * 6.28d);
double r_941 = ((minR_935 + ((maxR_936 - minR_935) * Math.Sqrt(J.N(J.C(R_855))))) * J.N(J.Get(isl_937, N.R, ref S[1561])));
double lx_942 = (Lib.Cos(a_940) * r_941);
double lz_943 = (Lib.Sin(a_940) * r_941);
if ((((r_941 > (edgeR_131(isl_937, a_940) - 2.5d)) || J.T(clear_862(id_933, lx_942, lz_943))) || (distToPaths_151(isl_937, lx_942, lz_943) < 3d))) { continue;
}
if ((fbm_25(((lx_942 * 0.06d) + 40d), (lz_943 * 0.06d)) < 0.47d)) { continue;
}
Val p_944 = P_139((Val)(id_933), lx_942, lz_943, (-0.15d));
double s_945 = (4.2d + (J.N(J.C(R_855)) * 2.6d));
_ = J.M(J.GetK(TS_858((Val)(id_933)), ((J.N(J.C(R_855)) < 0.5d) ? "a" : "b")), N.push, ref S[1562], M_860(p_944, (Val)(s_945), (Val)((J.N(J.C(R_855)) * 6.28d)), (0.9d + (J.N(J.C(R_855)) * 0.35d))));
_ = J.M(colliders_146, N.push, ref S[1563], J.O(L70, J.X(p_944, ref S[1564]), J.Z(p_944, ref S[1565]), 0.5d, (J.Yn(p_944, ref S[1566]) + s_945), (s_945 * 0.27d)));
n_938++;
} } }
return default(Val);
}
_ = scatterTrees_863("main", 170d, 0.12d, 0.95d);
_ = scatterTrees_863("mist", 100d, 0.48d, 0.95d);
_ = scatterTrees_863("hush", 50d, 0.35d, 0.95d);
_ = scatterTrees_863("gale", 58d, 0.3d, 0.95d);
_ = scatterTrees_863("dusk", 130d, 0.15d, 0.96d);
{ Arr t71 = (kept279 ??= J.It(J.A(J.A("home", 9d, 3d, 5.5d), J.A("home", (-11d), 7d, 6.2d), J.A("home", 10d, (-9d), 5d), J.A("perch", 4d, (-3d), 5d), J.A("crown", (-3d), 2.5d, 4.5d), J.A("main", (-8d), 44d, 5.8d), J.A("main", 9d, 45d, 5.4d), J.A("ledge", 3.2d, 2.5d, 4.4d), J.A("mist", (-38d), 8d, 5.6d), J.A("mist", (-37d), (-9d), 5.2d)))); for (int it71 = 0; it71 < t71.n; it71++) { Val id_946 = J.At(t71.a[it71], 0d);
Val lx_947 = J.At(t71.a[it71], 1d);
Val lz_948 = J.At(t71.a[it71], 2d);
Val s_949 = J.At(t71.a[it71], 3d);
{ Val p_950 = P_139(id_946, J.N(lx_947), J.N(lz_948), (-0.15d));
_ = J.M(J.GetK(TS_858(id_946), ((J.N(lx_947) > 0d) ? "a" : "b")), N.push, ref S[1567], M_860(p_950, s_949, lx_947, 1d));
_ = J.M(colliders_146, N.push, ref S[1568], J.O(L70, J.X(p_950, ref S[1569]), J.Z(p_950, ref S[1570]), 0.5d, J.Add(J.Y(p_950, ref S[1571]), s_949), (J.N(s_949) * 0.27d)));
} } }
Val scatterRocks_864(string id_951, double count_952) { Val isl_953 = J.GetK(byId_123, id_951);
{ double n_954 = 0d;
double tries_955 = 0d;
for (; ((n_954 < count_952) && (tries_955 < (count_952 * 20d))); tries_955++) { { double a_956 = (J.N(J.C(R_855)) * 6.28d);
double r_957 = ((Math.Sqrt(J.N(J.C(R_855))) * J.N(J.Get(isl_953, N.R, ref S[1572]))) * 0.93d);
double lx_958 = (Lib.Cos(a_956) * r_957);
double lz_959 = (Lib.Sin(a_956) * r_957);
if (((((((r_957 > (edgeR_131(isl_953, a_956) - 1.5d)) || (distToPaths_151(isl_953, lx_958, lz_959) < 2d)) || ((id_951 == "main") && (Lib.Hypot(lx_958, lz_959) < 9d))) || ((id_951 == "mist") && (Lib.Hypot(lx_958, lz_959) < 5d))) || ((id_951 == "hush") && (Lib.Hypot(lx_958, lz_959) < 9d))) || (((id_951 == "gale") || (id_951 == "dusk")) && (Lib.Hypot(lx_958, (lz_959 - ((id_951 == "dusk") ? 4d : 0d))) < 7d)))) { continue;
}
bool big_960 = (J.N(J.C(R_855)) < 0.22d);
double s_961 = (big_960 ? (9d + (J.N(J.C(R_855)) * 9d)) : (3d + (J.N(J.C(R_855)) * 4d)));
Val p_962 = P_139((Val)(id_951), lx_958, lz_959, (-0.1d));
double kind_963 = Math.Floor((J.N(J.C(R_855)) * 5d));
Val m_964 = M_860(p_962, (Val)(s_961), (Val)((J.N(J.C(R_855)) * 6.28d)), (big_960 ? 1.6d : 1.2d));
if (((id_951 == "home") && ((Lib.Hypot((lx_958 - 6d), (lz_959 + 4d)) < 7.5d) || (big_960 && (Lib.Hypot(lx_958, lz_959) < 13d))))) { n_954++;
continue;
}
_ = J.M(J.At(RS_859(id_951), kind_963), N.push, ref S[1573], m_964);
if (big_960) { _ = J.M(colliders_146, N.push, ref S[1574], J.O(L71, J.X(p_962, ref S[1575]), J.Z(p_962, ref S[1576]), (s_961 * 0.13d), (J.Yn(p_962, ref S[1577]) + (s_961 * 0.11d)), (s_961 * 0.2d), (J.Yn(p_962, ref S[1578]) + (s_961 * 0.3d))));
}
n_954++;
} } }
return default(Val);
}
_ = scatterRocks_864("main", 140d);
_ = scatterRocks_864("home", 10d);
_ = scatterRocks_864("perch", 5d);
_ = scatterRocks_864("crown", 3d);
_ = scatterRocks_864("mist", 95d);
_ = scatterRocks_864("ledge", 3d);
_ = scatterRocks_864("hush", 60d);
_ = scatterRocks_864("gale", 70d);
_ = scatterRocks_864("dusk", 90d);
{ Val keep_965 = R_855;
_ = (R_855 = rng_19(9107d));
_ = J.MN(keepClear_861, N.push, ref S[1582], J.A0().AddAll(J.M((Val)J.A0().Add(J.A(0d, (-4d), 34d)).Add(J.A(0d, 78d, 12d)).Add(J.A((-52d), (-46d), 15d)).Add(J.A(58d, (-40d), 21d)).Add(J.A(46d, 22d, 13d)).AddAll(J.M(J.Get(WICK_116, N.fields, ref S[1579]), N.map, ref S[1580], J.F1((_188, f_966) => J.A(J.At(f_966, 0d), J.At(f_966, 1d), (Lib.Max(J.N(J.At(f_966, 2d)), J.N(J.At(f_966, 3d))) * 0.9d))))), N.map, ref S[1581], J.F1((_189, q_967) => (Val)J.A0().Add("wick").AddAll(q_967)))));
_ = scatterTrees_863("wick", 120d, 0.2d, 0.96d);
_ = scatterRocks_864("wick", 70d);
_ = (R_855 = keep_965);
}
{ double i_968 = 0d;
for (; (i_968 < 7d); i_968++) { { double a_969 = (((i_968 / 7d) * 6.28d) + 0.4d);
Val p_970 = P_139((Val)("main"), ((-4d) + (Lib.Cos(a_969) * 6.5d)), ((-40d) + (Lib.Sin(a_969) * 6.5d)), (-0.2d));
_ = J.M(J.At(RS_859("main"), (i_968 % 5d)), N.push, ref S[1583], M_860(p_970, (Val)(14d), (Val)(a_969), 2.6d));
_ = J.M(colliders_146, N.push, ref S[1584], J.O(L65, J.X(p_970, ref S[1585]), J.Z(p_970, ref S[1586]), 1.5d, (J.Yn(p_970, ref S[1587]) + 3d)));
} } }
{ Arr t72 = J.Walk(spots_857); for (int it72 = 0; it72 < t72.n; it72++) { string lv_971 = J.S(t72.a[it72]);
{ Val F_974 = default(Val);
Val sp_972 = J.GetK(spots_857, lv_971);
Val tag_973(Val list_981) => J.M(list_981, N.forEach, ref S[1588], J.F1((_191, m_982) => { _ = J.Set(J.Get(m_982, N.userData, ref S[1590]), N.level, ref S[1591], lv_971);
return default(Val);
}));
F_974 = (J.T(out Val t74, J.GetK(FOREST_154, lv_971)) ? t74 : J.Get(FOREST_154, N.home, ref S[1592]));
Val T_975 = rng_19(((lv_971 == "main") ? 4242d : (2424d + (J.Len((Val)(lv_971)) * 77d))));
Val all_976 = (Val)J.A0().AddAll(J.Get(sp_972, N.a, ref S[1593])).AddAll(J.Get(sp_972, N.b, ref S[1594]));
Val ever_977 = J.M(all_976, N.filter, ref S[1595], J.F2((_192, __983, i_984) => (Val)(((J.N(i_984) % J.Gn(F_974, N.every, ref S[1596])) == 2d))));
Val broad_978 = J.M(all_976, N.filter, ref S[1597], J.F2((_193, __985, i_986) => (Val)(((J.N(i_986) % J.Gn(F_974, N.every, ref S[1598])) != 2d))));
_ = tag_973(M_flora.plant_22(scene_852, "broad", broad_978, J.Get(F_974, N.broad, ref S[1599]), T_975, quality_854, false));
_ = tag_973(M_flora.plant_22(scene_852, "pine", ever_977, J.Get(F_974, N.pine, ref S[1600]), T_975, quality_854, false));
Val fallen_979 = J.A();
Val v_980 = (Val)new Three.Vector3();
{ Arr t75 = J.It(broad_978); for (int it75 = 0; it75 < t75.n; it75++) { Val m_987 = t75.a[it75];
{ _ = J.M(v_980, N.setFromMatrixPosition, ref S[1601], m_987);
Val s_988 = J.At(J.Get(m_987, N.elements, ref S[1602]), 5d);
Val n_989 = ((lv_971 == "main") ? J.At(J.A(6d, 16d, 30d), quality_854) : J.At(J.A(3d, 8d, 14d), quality_854));
{ double i_990 = 0d;
for (; (i_990 < J.N(n_989)); i_990++) { { double a_991 = (J.N(J.C(T_975)) * 6.28d);
double r_992 = ((0.12d + (Math.Sqrt(J.N(J.C(T_975))) * 0.75d)) * J.N(s_988));
double x_993 = (J.Xn(v_980, ref S[1603]) + (Lib.Cos(a_991) * r_992));
double z_994 = (J.Zn(v_980, ref S[1604]) + (Lib.Sin(a_991) * r_992));
double y_995 = groundAt_137(x_993, z_994, (J.Yn(v_980, ref S[1605]) + 2d));
if ((Math.Abs((y_995 - J.Yn(v_980, ref S[1607]))) < 2.5d)) { _ = J.M(fallen_979, N.push, ref S[1608], (Val)new Three.Vector3(x_993, ((y_995 + 0.05d) + (J.N(J.C(T_975)) * 0.22d)), z_994));
}
} } }
} } }
if (J.T(J.Len(fallen_979))) { _ = tag_973(J.A(M_flora.litter_28(scene_852, fallen_979, J.Get(F_974, N.broad, ref S[1609]), T_975)));
}
_ = J.M(J.Get(sp_972, N.rocks, ref S[1610]), N.forEach, ref S[1611], J.F2((_194, list_996, i_997) => { if (!J.T(J.Len(list_996))) { return default(Val);
}
Val src_998 = J.M(J.GetK(assets_853, ("rock_single_" + J.S(J.GetK((Val)("ABCDE"), i_997)))), N.clone, ref S[1612], true);
_ = J.M(src_998, N.traverse, ref S[1613], J.F1((_195, o_999) => { if (J.T(J.Get(o_999, N.isMesh, ref S[1614]))) { _ = J.Set(o_999, N.material, ref S[1617], J.M(J.Get(o_999, N.material, ref S[1615]), N.clone, ref S[1616]));
_ = J.Set(J.Get(o_999, N.material, ref S[1619]), N.userData, ref S[1620], (Val)J.O0());
_ = J.Set(J.Get(o_999, N.material, ref S[1622]), N.onBeforeCompile, ref S[1623], J.F0((_196) => { return default(Val);
}));
_ = M_shaders.patchRock_23(J.Get(o_999, N.material, ref S[1624]), false, false);
}
return default(Val);
}));
_ = tag_973(instanced_158(scene_852, src_998, list_996, true));
return default(Val);
}));
} } }
Val density_865 = J.At(J.A(0.5d, 1.5d, 2.3d), quality_854);
Val Rm_866 = R_855;
_ = J.Set(world_161, N.grassMeshes, ref S[1625], J.A());
_ = (R_855 = rng_19(555d));
_ = J.Set(world_161, N.grassJobs, ref S[1626], J.A());
_ = J.Set(world_161, N.scene, ref S[1627], scene_852);
_ = J.Set(world_161, N.quality, ref S[1628], quality_854);
{ Arr t78 = J.It(ISLANDS_121); for (int it78 = 0; it78 < t78.n; it78++) { Val isl_1000 = t78.a[it78];
{ if ((!J.T(J.Get(isl_1000, N.grass, ref S[1629])) || J.T(J.Get(isl_1000, N.noBlades, ref S[1630])))) { continue;
}
Val S_1001 = (J.T(out Val t79, J.Get(isl_1000, N.S, ref S[1631])) ? t79 : (Val)(1d));
_ = J.M(J.Get(world_161, N.grassJobs, ref S[1632]), N.push, ref S[1633], J.O(L72, isl_1000, S_1001, worldKey_164(LEVEL_OF_125(J.Get(isl_1000, N.id, ref S[1634]))), rng_19((555d + (J.N(J.Get(isl_1000, N.seed, ref S[1635])) * 7919d))), 0d, Lib.Round(((((((((J.N(J.Get(isl_1000, N.R, ref S[1636])) * J.N(J.Get(isl_1000, N.R, ref S[1637]))) * J.N(S_1001)) * J.N(S_1001)) * Math.PI) * 7.5d) * J.N(density_865)) * (J.T(J.M(FULL_156, N.has, ref S[1638], J.Get(isl_1000, N.id, ref S[1639]))) ? 1.5d : 1.3d)) * (J.T(out double t80, J.Gn(isl_1000, N.sparse, ref S[1640])) ? t80 : 1d))), J.A()));
} } }
Val fl_867 = J.A();
Val flCols_868 = J.A(16773800d, 16752324d, 16777215d, 12165887d, 16758891d);
{ double n_1002 = 0d;
for (; (n_1002 < (1300d * J.N(density_865))); n_1002++) { { Val isl_1003 = J.At(J.A(J.Get(byId_123, N.main, ref S[1641]), J.Get(byId_123, N.main, ref S[1642]), J.Get(byId_123, N.main, ref S[1643]), J.Get(byId_123, N.main, ref S[1644]), J.Get(byId_123, N.mist, ref S[1645]), J.Get(byId_123, N.mist, ref S[1646]), J.Get(byId_123, N.mist, ref S[1647]), J.Get(byId_123, N.home, ref S[1648]), J.Get(byId_123, N.perch, ref S[1649])), Math.Floor((J.N(J.C(R_855)) * 9d)));
double a_1004 = (J.N(J.C(R_855)) * 6.28d);
double r_1005 = ((Math.Sqrt(J.N(J.C(R_855))) * edgeR_131(isl_1003, a_1004)) * 0.95d);
double lx_1006 = (Lib.Cos(a_1004) * r_1005);
double lz_1007 = (Lib.Sin(a_1004) * r_1005);
if (((J.N(J.Get(surface_153(isl_1003, lx_1006, lz_1007), N.grow, ref S[1651])) < 0.8d) || (fbm_25((lx_1006 * 0.09d), ((lz_1007 * 0.09d) + 20d)) < 0.5d))) { continue;
}
Val S_1008 = (J.T(out Val t81, J.Get(isl_1003, N.S, ref S[1652])) ? t81 : (Val)(1d));
_ = J.M(fl_867, N.push, ref S[1653], J.O(L73, (Val)new Three.Vector3((J.Gn(isl_1003, N.cx, ref S[1654]) + (lx_1006 * J.N(S_1008))), (((J.Gn(isl_1003, N.cy, ref S[1655]) + localH_132(isl_1003, lx_1006, lz_1007)) + 0.55d) + (J.N(J.C(R_855)) * 0.25d)), (J.Gn(isl_1003, N.cz, ref S[1656]) + (lz_1007 * J.N(S_1008)))), LEVEL_OF_125(J.Get(isl_1003, N.id, ref S[1657])), J.At(flCols_868, Math.Floor((J.N(J.C(R_855)) * J.Len(flCols_868))))));
} } }
Val flGeo_869 = M_flora.flowerGeo_27();
Val flMat_870 = M_shaders.patchLit_16((Val)new Three.MeshLambertMaterial(J.O(L74, 1842204d, true, Three.DoubleSide)));
{ Arr t82 = J.It(Lib.New_Set(J.M(fl_867, N.map, ref S[1658], J.F1((_197, f_1009) => J.Get(f_1009, N.lv, ref S[1659]))))); for (int it82 = 0; it82 < t82.n; it82++) { Val lv_1010 = t82.a[it82];
{ Val flower_1012 = default(Val);
Val list_1011 = J.M(fl_867, N.filter, ref S[1660], J.F1((_198, f_1013) => (Val)(J.Eq(J.Get(f_1013, N.lv, ref S[1661]), lv_1010))));
flower_1012 = (Val)new Three.InstancedMesh(flGeo_869, flMat_870, J.Len(list_1011));
_ = J.M(list_1011, N.forEach, ref S[1662], J.F2((_199, f_1014, i_1015) => { _ = J.M(flower_1012, N.setMatrixAt, ref S[1663], i_1015, J.M((Val)new Three.Matrix4(), N.setPosition, ref S[1664], J.Get(f_1014, N.p, ref S[1665])));
_ = J.M(flower_1012, N.setColorAt, ref S[1666], i_1015, (Val)new Three.Color(J.Get(f_1014, N.c, ref S[1667])));
return default(Val);
}));
_ = J.Set(flower_1012, N.frustumCulled, ref S[1668], false);
_ = J.Set(J.Get(flower_1012, N.userData, ref S[1670]), N.level, ref S[1671], lv_1010);
_ = J.M(scene_852, N.add, ref S[1672], flower_1012);
} } }
_ = (R_855 = Rm_866);
Val water_871 = M_shaders.makeWater_36(((J.Gn(POND_84, N.r, ref S[1673]) * SC_28) + 1.5d));
_ = J.M(J.Get(water_871, N.position, ref S[1674]), N.copy, ref S[1675], P_139((Val)("main"), J.Gn(POND_84, N.lx, ref S[1676]), J.Gn(POND_84, N.lz, ref S[1677]), 0d));
_ = J.Set(J.Get(water_871, N.position, ref S[1681]), N.y, ref S[1682], J.Add(J.Y(MAIN_29, ref S[1679]), J.Get(POND_84, N.level, ref S[1680])));
_ = J.M(scene_852, N.add, ref S[1683], water_871);
_ = J.Set(world_161, N.water, ref S[1684], water_871);
{ double i_1016 = 0d;
for (; (i_1016 < 7d); i_1016++) { { double a_1017 = (J.N(J.C(R_855)) * 6.28d);
double r_1018 = ((2d + (J.N(J.C(R_855)) * 5d)) * SC_28);
Val p_1019 = (Val)new Three.Vector3(((J.Xn(MAIN_29, ref S[1685]) + (J.Gn(POND_84, N.lx, ref S[1686]) * SC_28)) + (Lib.Cos(a_1017) * r_1018)), J.Add(J.Add(J.Y(MAIN_29, ref S[1687]), J.Get(POND_84, N.level, ref S[1688])), (Val)(0.02d)), ((J.Zn(MAIN_29, ref S[1689]) + (J.Gn(POND_84, N.lz, ref S[1690]) * SC_28)) + (Lib.Sin(a_1017) * r_1018)));
_ = placeModel_159(scene_852, J.GetK(assets_853, (J.T((i_1016 % 2d)) ? "waterlily_A" : "waterplant_A")), p_1019, 5d, (J.N(J.C(R_855)) * 6d), false);
} } }
Val lake_872 = M_shaders.makeWater_36(((J.Gn(LAKE_85, N.r, ref S[1691]) * SC_28) + 1.5d));
_ = J.M(J.Get(lake_872, N.position, ref S[1692]), N.set, ref S[1693], J.X(MIST_76, ref S[1694]), J.Add(J.Y(MIST_76, ref S[1695]), J.Get(LAKE_85, N.level, ref S[1696])), J.Z(MIST_76, ref S[1697]));
_ = J.Set(lake_872, N.visible, ref S[1698], false);
_ = J.M(scene_852, N.add, ref S[1699], lake_872);
_ = J.Set(world_161, N.lake, ref S[1700], lake_872);
Val jwood_873 = M_shaders.patchLit_16((Val)new Three.MeshLambertMaterial(J.O(L75, 10120002d)));
_ = J.Set(world_161, N.docks, ref S[1701], (Val)J.O0());
{ Arr t85 = (kept280 ??= J.It(J.A(J.A("home", 17.6d, 0.5d, 1d, 0d), J.A("mist", (-42.5d), 0d, (-1d), 0d), J.A("hush", (-32.5d), 0d, (-1d), 0d), J.A("gale", 38.2d, 0d, 1d, 0d), J.A("dusk", 0d, (-40.5d), 0d, (-1d))))); for (int it85 = 0; it85 < t85.n; it85++) { Val id_1020 = J.At(t85.a[it85], 0d);
Val lx_1021 = J.At(t85.a[it85], 1d);
Val lz_1022 = J.At(t85.a[it85], 2d);
Val ox_1023 = J.At(t85.a[it85], 3d);
Val oz_1024 = J.At(t85.a[it85], 4d);
{ Val ja_1025 = P_139(id_1020, J.N(lx_1021), J.N(lz_1022), 0d);
Val out_1026 = (Val)new Three.Vector3(ox_1023, 0d, oz_1024);
Val jb_1027 = J.M(J.M(ja_1025, N.clone, ref S[1702]), N.addScaledVector, ref S[1703], out_1026, 7.5d);
_ = J.M(ramps_147, N.push, ref S[1704], J.O(L76, ja_1025, jb_1027, 1.7d));
double n_1028 = 12d;
Val jm_1029 = (Val)new Three.InstancedMesh((Val)new Three.BoxGeometry((J.T(ox_1023) ? 0.5d : 3.2d), 0.16d, (J.T(ox_1023) ? 3.2d : 0.5d)), jwood_873, n_1028);
{ double i_1030 = 0d;
for (; (i_1030 < n_1028); i_1030++) { { _ = J.M(jm_1029, N.setMatrixAt, ref S[1705], i_1030, J.M((Val)new Three.Matrix4(), N.setPosition, ref S[1706], J.M(J.M(J.M(ja_1025, N.clone, ref S[1707]), N.lerp, ref S[1708], jb_1027, ((i_1030 + 0.5d) / n_1028)), N.setY, ref S[1709], (J.Yn(ja_1025, ref S[1710]) - 0.08d))));
} } }
_ = J.Set(jm_1029, N.castShadow, ref S[1711], true);
_ = J.Set(jm_1029, N.receiveShadow, ref S[1712], true);
_ = J.M(scene_852, N.add, ref S[1713], jm_1029);
{ Arr t86 = (kept281 ??= J.It(J.A(0.5d, 1d))); for (int it86 = 0; it86 < t86.n; it86++) { Val t_1031 = t86.a[it86];
{ { Arr t87 = (kept282 ??= J.It(J.A((-1d), 1d))); for (int it87 = 0; it87 < t87.n; it87++) { Val sg_1032 = t87.a[it87];
{ Val post_1033 = (Val)new Three.Mesh((Val)new Three.CylinderGeometry(0.13d, 0.15d, 2.2d, 6d), jwood_873);
_ = J.M(J.M(J.Get(post_1033, N.position, ref S[1714]), N.copy, ref S[1715], ja_1025), N.lerp, ref S[1716], jb_1027, t_1031);
_ = J.Set(J.Tmp(out Val t88, J.Get(post_1033, N.position, ref S[1717])), N.x, ref S[1719], (J.Xn(t88, ref S[1718]) + ((J.N(oz_1024) * J.N(sg_1032)) * 1.6d)));
_ = J.Set(J.Tmp(out Val t89, J.Get(post_1033, N.position, ref S[1720])), N.z, ref S[1722], (J.Zn(t89, ref S[1721]) + ((J.N(ox_1023) * J.N(sg_1032)) * 1.6d)));
_ = J.Set(J.Tmp(out Val t90, J.Get(post_1033, N.position, ref S[1723])), N.y, ref S[1725], (J.Yn(t90, ref S[1724]) + 0.4d));
_ = J.M(scene_852, N.add, ref S[1726], post_1033);
} } }
} } }
_ = J.SetK(J.Get(world_161, N.docks, ref S[1730]), id_1020, J.O(L77, J.M(J.M(ja_1025, N.clone, ref S[1728]), N.addScaledVector, ref S[1729], out_1026, 6d), out_1026));
} } }
double spH_874 = (ARENA_Y_83 - 2d);
Val spire_875 = (Val)new Three.Mesh((Val)new Three.CylinderGeometry(3.4d, 6.2d, spH_874, 9d, 6d), M_shaders.patchLit_16((Val)new Three.MeshLambertMaterial(J.O(L78, 4866904d, true))));
{ Val pa_1034 = J.Get(J.Get(J.Get(spire_875, N.geometry, ref S[1731]), N.attributes, ref S[1732]), N.position, ref S[1733]);
{ double i_1035 = 0d;
for (; (i_1035 < J.N(J.Get(pa_1034, N.count, ref S[1735]))); i_1035++) { { double y_1036 = J.N(J.M(pa_1034, N.getY, ref S[1736], i_1035));
double k_1037 = (1d + ((fbm_25(((J.N(J.M(pa_1034, N.getX, ref S[1737], i_1035)) * 0.4d) + (y_1036 * 0.3d)), (J.N(J.M(pa_1034, N.getZ, ref S[1738], i_1035)) * 0.4d)) - 0.5d) * 0.5d));
_ = J.M(pa_1034, N.setX, ref S[1739], i_1035, (J.N(J.M(pa_1034, N.getX, ref S[1740], i_1035)) * k_1037));
_ = J.M(pa_1034, N.setZ, ref S[1741], i_1035, (J.N(J.M(pa_1034, N.getZ, ref S[1742], i_1035)) * k_1037));
} } }
_ = J.M(J.Get(spire_875, N.geometry, ref S[1743]), N.computeVertexNormals, ref S[1744]);
}
_ = J.M(J.Get(spire_875, N.position, ref S[1745]), N.set, ref S[1746], J.X(HUSH_77, ref S[1747]), (J.Yn(HUSH_77, ref S[1748]) + (spH_874 / 2d)), J.Z(HUSH_77, ref S[1749]));
_ = J.Set(spire_875, N.castShadow, ref S[1750], true);
_ = J.Set(spire_875, N.receiveShadow, ref S[1751], true);
_ = J.M(scene_852, N.add, ref S[1752], spire_875);
_ = J.M(colliders_146, N.push, ref S[1753], J.O(L65, J.X(HUSH_77, ref S[1754]), J.Z(HUSH_77, ref S[1755]), 6d, (J.Yn(HUSH_77, ref S[1756]) + spH_874)));
Val a_876 = P_139((Val)("home"), 0d, (-18.2d), 0d);
Val b_877 = P_139((Val)("main"), 0d, 50.4d, 0d);
_ = J.M(ramps_147, N.push, ref S[1757], J.O(L76, a_876, b_877, 1.9d));
Val bridge_878 = (Val)new Three.Group();
double len_879 = J.N(J.M(a_876, N.distanceTo, ref S[1758], b_877));
double planks_880 = Math.Floor((len_879 / 0.62d));
Val wood_881 = M_shaders.patchLit_16((Val)new Three.MeshLambertMaterial(J.O(L75, 10120002d)));
Val woodD_882 = M_shaders.patchLit_16((Val)new Three.MeshLambertMaterial(J.O(L75, 7293486d)));
Val plankGeo_883 = (Val)new Three.BoxGeometry(3.4d, 0.16d, 0.5d);
Val pm_884 = (Val)new Three.InstancedMesh(plankGeo_883, wood_881, planks_880);
Val dir_885 = J.M(J.M(J.M(b_877, N.clone, ref S[1759]), N.sub, ref S[1760], a_876), N.normalize, ref S[1761]);
Val q_886 = J.M((Val)new Three.Quaternion(), N.setFromUnitVectors, ref S[1762], (Val)new Three.Vector3(0d, 0d, 1d), dir_885);
{ double i_1038 = 0d;
for (; (i_1038 < planks_880); i_1038++) { { double t_1039 = ((i_1038 + 0.5d) / planks_880);
double sag_1040 = (Lib.Sin((t_1039 * Math.PI)) * 0d);
Val p_1041 = J.M(J.M(a_876, N.clone, ref S[1763]), N.lerp, ref S[1764], b_877, t_1039);
_ = J.Set(p_1041, N.y, ref S[1766], (J.Yn(p_1041, ref S[1765]) + ((-0.08d) - sag_1040)));
_ = J.M(pm_884, N.setMatrixAt, ref S[1767], i_1038, J.M((Val)new Three.Matrix4(), N.compose, ref S[1768], p_1041, J.M(J.M((Val)new Three.Quaternion(), N.copy, ref S[1769], q_886), N.multiply, ref S[1770], J.M((Val)new Three.Quaternion(), N.setFromAxisAngle, ref S[1771], (Val)new Three.Vector3(0d, 1d, 0d), ((J.N(J.C(R_855)) - 0.5d) * 0.08d))), (Val)new Three.Vector3(1d, 1d, 1d)));
} } }
_ = J.Set(pm_884, N.castShadow, ref S[1772], true);
_ = J.Set(pm_884, N.receiveShadow, ref S[1773], true);
_ = J.M(bridge_878, N.add, ref S[1774], pm_884);
Val side_887 = J.M(J.M((Val)new Three.Vector3(), N.crossVectors, ref S[1775], dir_885, (Val)new Three.Vector3(0d, 1d, 0d)), N.normalize, ref S[1776]);
{ Arr t92 = (kept283 ??= J.It(J.A((-1d), 1d))); for (int it92 = 0; it92 < t92.n; it92++) { Val sgn_1042 = t92.a[it92];
{ double posts_1043 = 7d;
{ double i_1045 = 0d;
for (; (i_1045 <= posts_1043); i_1045++) { { Val p_1046 = J.M(J.M(J.M(a_876, N.clone, ref S[1777]), N.lerp, ref S[1778], b_877, (i_1045 / posts_1043)), N.addScaledVector, ref S[1779], side_887, (J.N(sgn_1042) * 1.75d));
Val post_1047 = (Val)new Three.Mesh((Val)new Three.CylinderGeometry(0.11d, 0.13d, 1.5d, 6d), woodD_882);
_ = J.M(J.Get(post_1047, N.position, ref S[1780]), N.copy, ref S[1781], p_1046);
_ = J.Set(J.Tmp(out Val t93, J.Get(post_1047, N.position, ref S[1782])), N.y, ref S[1784], (J.Yn(t93, ref S[1783]) + 0.6d));
_ = J.Set(post_1047, N.castShadow, ref S[1785], true);
_ = J.M(bridge_878, N.add, ref S[1786], post_1047);
if (((i_1045 % 2d) == 0d)) { Val lamp_1048 = (Val)new Three.Mesh((Val)new Three.BoxGeometry(0.26d, 0.32d, 0.26d), (Val)new Three.MeshBasicMaterial(J.O(L75, 16765562d)));
_ = J.M(J.Get(lamp_1048, N.position, ref S[1787]), N.copy, ref S[1788], p_1046);
_ = J.Set(J.Tmp(out Val t94, J.Get(lamp_1048, N.position, ref S[1789])), N.y, ref S[1791], (J.Yn(t94, ref S[1790]) + 1.55d));
_ = J.M(bridge_878, N.add, ref S[1792], lamp_1048);
Val gl_1049 = M_fx.glowSprite_24((Val)(16756816d), 2.2d, 0.85d);
_ = J.M(J.Get(gl_1049, N.position, ref S[1793]), N.copy, ref S[1794], J.Get(lamp_1048, N.position, ref S[1795]));
_ = J.M(bridge_878, N.add, ref S[1796], gl_1049);
}
} } }
Val rope_1044 = (Val)new Three.Mesh((Val)new Three.CylinderGeometry(0.05d, 0.05d, len_879, 5d), woodD_882);
_ = J.M(J.M(J.M(J.Get(rope_1044, N.position, ref S[1797]), N.copy, ref S[1798], a_876), N.lerp, ref S[1799], b_877, 0.5d), N.addScaledVector, ref S[1800], side_887, (J.N(sgn_1042) * 1.75d));
_ = J.Set(J.Tmp(out Val t95, J.Get(rope_1044, N.position, ref S[1801])), N.y, ref S[1803], (J.Yn(t95, ref S[1802]) + 1.2d));
_ = J.M(J.Get(rope_1044, N.quaternion, ref S[1804]), N.setFromUnitVectors, ref S[1805], (Val)new Three.Vector3(0d, 1d, 0d), dir_885);
_ = J.M(bridge_878, N.add, ref S[1806], rope_1044);
} } }
_ = J.M(scene_852, N.add, ref S[1807], bridge_878);
{ Val gate_1050 = (Val)new Three.Group();
Val stoneG_1051 = M_shaders.patchLit_16((Val)new Three.MeshLambertMaterial(J.O(L78, 9078160d, true)));
Val at_1052 = J.M(J.M(b_877, N.clone, ref S[1808]), N.addScaledVector, ref S[1809], dir_885, (-1.2d));
_ = J.M(J.Get(gate_1050, N.position, ref S[1810]), N.copy, ref S[1811], at_1052);
_ = J.M(J.Get(gate_1050, N.quaternion, ref S[1812]), N.copy, ref S[1813], q_886);
{ Arr t96 = (kept284 ??= J.It(J.A((-1d), 1d))); for (int it96 = 0; it96 < t96.n; it96++) { Val sg_1055 = t96.a[it96];
{ Val pil_1056 = (Val)new Three.Mesh((Val)new Three.BoxGeometry(0.9d, 5.6d, 0.9d), stoneG_1051);
_ = J.M(J.Get(pil_1056, N.position, ref S[1814]), N.set, ref S[1815], (J.N(sg_1055) * 2.75d), 2.5d, 0d);
_ = J.Set(pil_1056, N.castShadow, ref S[1816], true);
_ = J.M(gate_1050, N.add, ref S[1817], pil_1056);
Val cap_1057 = (Val)new Three.Mesh((Val)new Three.BoxGeometry(1.2d, 0.4d, 1.2d), stoneG_1051);
_ = J.M(J.Get(cap_1057, N.position, ref S[1818]), N.set, ref S[1819], (J.N(sg_1055) * 2.75d), 5.45d, 0d);
_ = J.M(gate_1050, N.add, ref S[1820], cap_1057);
} } }
Val lintel_1053 = (Val)new Three.Mesh((Val)new Three.BoxGeometry(7d, 0.8d, 1.1d), stoneG_1051);
_ = J.Set(J.Get(lintel_1053, N.position, ref S[1822]), N.y, ref S[1823], 5.9d);
_ = J.Set(lintel_1053, N.castShadow, ref S[1824], true);
_ = J.M(gate_1050, N.add, ref S[1825], lintel_1053);
Val veil_1054 = (Val)new Three.Mesh((Val)new Three.PlaneGeometry(4.7d, 5.6d), (Val)new Three.ShaderMaterial(J.O(L79, true, false, Three.DoubleSide, Three.AdditiveBlending, false, J.O(L80, J.Get(M_shaders.U_3, N.uTime, ref S[1826])), "varying vec2 vUv; void main(){ vUv = uv; gl_Position = projectionMatrix * modelViewMatrix * vec4(position, 1.0); }", "uniform float uTime; varying vec2 vUv;\n        float n(vec2 p){ return sin(p.x * 3.1 + uTime * 0.7) * sin(p.y * 2.3 - uTime * 0.5) + sin((p.x + p.y) * 4.7 + uTime * 0.9) * 0.5; }\n        void main(){ float edge = smoothstep(0.0, 0.18, vUv.x) * smoothstep(1.0, 0.82, vUv.x) * smoothstep(0.0, 0.1, vUv.y) * smoothstep(1.0, 0.75, vUv.y);\n          float m = 0.45 + 0.3 * n(vUv * 3.0) + 0.15 * n(vUv * 7.0 + 3.0); gl_FragColor = vec4(mix(vec3(0.55, 0.65, 0.85), vec3(1.0, 0.92, 0.8), vUv.y) * m * edge * 1.4, 1.0); }")));
_ = J.Set(J.Get(veil_1054, N.position, ref S[1828]), N.y, ref S[1829], 2.75d);
_ = J.Set(veil_1054, N.renderOrder, ref S[1830], 17d);
_ = J.M(gate_1050, N.add, ref S[1831], veil_1054);
_ = J.Set(J.Get(gate_1050, N.userData, ref S[1833]), N.global, ref S[1834], true);
_ = J.M(scene_852, N.add, ref S[1835], gate_1050);
_ = J.Set(world_161, N.veil, ref S[1836], gate_1050);
}
lh_888 = (Val)new Three.Group();
Val lp_889 = P_139((Val)("home"), (-6d), (-3d), (-0.3d));
_ = J.M(J.Get(lh_888, N.position, ref S[1837]), N.copy, ref S[1838], lp_889);
Val white_890 = M_shaders.patchLit_16((Val)new Three.MeshLambertMaterial(J.O(L75, 15985369d)));
Val red_891 = M_shaders.patchLit_16((Val)new Three.MeshLambertMaterial(J.O(L75, 13129021d)));
Val stone_892 = M_shaders.patchLit_16((Val)new Three.MeshLambertMaterial(J.O(L75, 9078160d)));
Val roofM_893 = M_shaders.patchLit_16((Val)new Three.MeshLambertMaterial(J.O(L75, 3360878d)));
Val add_894(Val geo_1058, Val mat_1059, double y_1060, bool sh_1061) { Val m_1062 = (Val)new Three.Mesh(geo_1058, mat_1059);
_ = J.Set(J.Get(m_1062, N.position, ref S[1840]), N.y, ref S[1841], y_1060);
_ = J.Set(m_1062, N.castShadow, ref S[1842], sh_1061);
_ = J.Set(m_1062, N.receiveShadow, ref S[1843], true);
_ = J.M(lh_888, N.add, ref S[1844], m_1062);
return m_1062;
}
_ = add_894((Val)new Three.CylinderGeometry(3.3d, 3.7d, 1.4d, 14d), stone_892, 0.7d, true);
{ double i_1063 = 0d;
for (; (i_1063 < 5d); i_1063++) { { double r0_1064 = (2.9d - (i_1063 * 0.22d));
double r1_1065 = (r0_1064 - 0.22d);
_ = add_894((Val)new Three.CylinderGeometry(r1_1065, r0_1064, 2.6d, 14d), (J.T((i_1063 % 2d)) ? red_891 : white_890), (2.7d + (i_1063 * 2.6d)), true);
} } }
_ = add_894((Val)new Three.CylinderGeometry(2.7d, 2.2d, 0.4d, 14d), stone_892, 14.6d, true);
Val lampMat_895 = (Val)new Three.MeshBasicMaterial(J.O(L75, 3752540d));
_ = J.Set(world_161, N.lampMat, ref S[1845], lampMat_895);
_ = add_894((Val)new Three.CylinderGeometry(1.5d, 1.5d, 2.2d, 10d), lampMat_895, 15.9d, false);
_ = add_894((Val)new Three.ConeGeometry(2.3d, 2.2d, 10d), roofM_893, 18.1d, true);
Val door_896 = add_894((Val)new Three.BoxGeometry(1.3d, 2.3d, 0.3d), M_shaders.patchLit_16((Val)new Three.MeshLambertMaterial(J.O(L75, 5978662d))), 2.2d, true);
_ = J.M(J.Get(door_896, N.position, ref S[1846]), N.set, ref S[1847], (Lib.Sin(0.9d) * 3.05d), 2.2d, (Lib.Cos(0.9d) * 3.05d));
_ = J.Set(J.Get(door_896, N.rotation, ref S[1849]), N.y, ref S[1850], 0.9d);
Val beamMat_897 = (Val)new Three.MeshBasicMaterial(J.O(L81, 16769696d, true, 0.16d, Three.AdditiveBlending, false, Three.DoubleSide, false));
Val beams_898 = (Val)new Three.Group();
_ = J.Set(J.Get(beams_898, N.position, ref S[1852]), N.y, ref S[1853], 15.9d);
_ = J.Set(beams_898, N.visible, ref S[1854], false);
{ Arr t103 = (kept285 ??= J.It(J.A((-1d), 1d))); for (int it103 = 0; it103 < t103.n; it103++) { Val sgn_1066 = t103.a[it103];
{ Val c_1067 = (Val)new Three.Mesh((Val)new Three.ConeGeometry(7d, 90d, 16d, 1d, true), beamMat_897);
_ = J.Set(J.Get(c_1067, N.rotation, ref S[1856]), N.z, ref S[1857], ((J.N(sgn_1066) * Math.PI) / 2d));
_ = J.Set(J.Get(c_1067, N.position, ref S[1859]), N.x, ref S[1860], (J.N(sgn_1066) * 45d));
_ = J.M(beams_898, N.add, ref S[1861], c_1067);
} } }
_ = J.M(lh_888, N.add, ref S[1862], beams_898);
_ = J.Set(world_161, N.beams, ref S[1863], beams_898);
_ = J.Set(world_161, N.lighthouse, ref S[1864], lh_888);
_ = J.M(scene_852, N.add, ref S[1865], lh_888);
_ = J.M(colliders_146, N.push, ref S[1866], J.O(L65, J.X(lp_889, ref S[1867]), J.Z(lp_889, ref S[1868]), 3.9d, 30d));
Val prop_899(string name_1068, string id_1069, double lx_1070, double lz_1071, double s_1072, double ry_1073, double cr_1074) { Val p_1075 = P_139((Val)(id_1069), lx_1070, lz_1071, (-0.05d));
Val o_1076 = placeModel_159(scene_852, J.GetK(assets_853, name_1068), p_1075, s_1072, ry_1073, true);
if (J.T(cr_1074)) { _ = J.M(colliders_146, N.push, ref S[1869], J.O(L65, J.X(p_1075, ref S[1870]), J.Z(p_1075, ref S[1871]), cr_1074, (J.Yn(p_1075, ref S[1872]) + 6d)));
}
return o_1076;
}
_ = prop_899("tent", "home", 7d, (-5d), 5d, (-0.6d), 1.8d);
_ = prop_899("barrel", "home", 2.5d, (-6.5d), 5d, 0d, 0.7d);
_ = prop_899("crate_A_big", "home", 3.6d, (-7.6d), 5d, 0.4d, 0.9d);
_ = prop_899("sack", "home", 4.6d, (-6.2d), 5d, 1d, 0d);
_ = prop_899("flag_blue", "home", (-1.5d), (-16d), 6d, 0d, 0d);
_ = prop_899("building_home_A_blue", "main", 15d, 27d, 7.5d, (-2.2d), 3.4d);
_ = prop_899("building_home_B_blue", "main", 22d, 22d, 7.5d, 2.6d, 3.4d);
_ = prop_899("building_well_blue", "main", 13d, 19d, 6d, 0d, 1.6d);
_ = prop_899("building_destroyed", "main", 23d, 31d, 7d, 1.1d, 3d);
_ = prop_899("wheelbarrow", "main", 10d, 24d, 5d, 2d, 0d);
_ = prop_899("crate_A_big", "main", 18d, 22d, 5d, 0.3d, 0.9d);
_ = prop_899("barrel", "main", 19.5d, 23d, 5d, 0d, 0.7d);
wm_900 = prop_899("building_windmill_blue", "main", (-14d), 30d, 9d, 0.5d, 3.2d);
_ = J.Set(world_161, N.windmill, ref S[1873], wm_900);
_ = J.Set(J.Get(wm_900, N.userData, ref S[1875]), N.blades, ref S[1876], J.A());
_ = J.M(wm_900, N.traverse, ref S[1877], J.F1((_202, o_1077) => { if (J.T(J.M(Lib.Regex("fan", "i"), N.test, ref S[1878], J.Get(o_1077, N.name, ref S[1879])))) { _ = J.M(J.Get(J.Get(wm_900, N.userData, ref S[1880]), N.blades, ref S[1881]), N.push, ref S[1882], o_1077);
}
return default(Val);
}));
{ double i_1078 = 0d;
for (; (i_1078 < 16d); i_1078++) { { Val c_1079 = J.M(J.GetK(assets_853, (J.T((i_1078 % 2d)) ? "cloud_big" : "cloud_small")), N.clone, ref S[1883], true);
_ = J.M(c_1079, N.traverse, ref S[1884], J.F1((_203, o_1082) => { if (J.T(J.Get(o_1082, N.isMesh, ref S[1885]))) { _ = J.Set(o_1082, N.material, ref S[1886], M_shaders.patchLit_16((Val)new Three.MeshLambertMaterial(J.O(L82, 16777215d, 5593702d))));
}
return default(Val);
}));
double a_1080 = (J.N(J.C(R_855)) * 6.28d);
double d_1081 = (180d + (J.N(J.C(R_855)) * 280d));
_ = J.M(J.Get(c_1079, N.position, ref S[1887]), N.set, ref S[1888], (Lib.Cos(a_1080) * d_1081), (8d + (J.N(J.C(R_855)) * 70d)), ((-60d) + (Lib.Sin(a_1080) * d_1081)));
_ = J.M(J.Get(c_1079, N.scale, ref S[1889]), N.setScalar, ref S[1890], (16d + (J.N(J.C(R_855)) * 22d)));
_ = J.Set(J.Get(c_1079, N.rotation, ref S[1892]), N.y, ref S[1893], (J.N(J.C(R_855)) * 6d));
_ = J.Set(J.Get(c_1079, N.userData, ref S[1895]), N.speed, ref S[1896], (0.4d + (J.N(J.C(R_855)) * 0.8d)));
_ = J.M(scene_852, N.add, ref S[1897], c_1079);
_ = J.M(J.Get(world_161, N.decoClouds, ref S[1898]), N.push, ref S[1899], c_1079);
} } }
return default(Val);
}
public static Val updateWorld_170(double dt_1083, double t_1084, Val pos_1085) { { Arr t109 = J.It(J.Get(world_161, N.decoClouds, ref S[1900])); for (int it109 = 0; it109 < t109.n; it109++) { Val c_1086 = t109.a[it109];
{ _ = J.Set(J.Tmp(out Val t110, J.Get(c_1086, N.position, ref S[1901])), N.x, ref S[1905], (J.Xn(t110, ref S[1902]) + (J.Gn(J.Get(c_1086, N.userData, ref S[1903]), N.speed, ref S[1904]) * dt_1083)));
if ((J.Xn(J.Get(c_1086, N.position, ref S[1908]), ref S[1909]) > 400d)) { _ = J.Set(J.Get(c_1086, N.position, ref S[1911]), N.x, ref S[1912], (-400d));
}
_ = J.Set(c_1086, N.visible, ref S[1930], !J.T(J.M(ISLANDS_121, N.some, ref S[1913], J.F1((_205, isl_1087) => (Val)((Lib.Hypot((J.Xn(J.Get(c_1086, N.position, ref S[1922]), ref S[1923]) - J.Gn(isl_1087, N.cx, ref S[1924])), (J.Zn(J.Get(c_1086, N.position, ref S[1925]), ref S[1926]) - J.Gn(isl_1087, N.cz, ref S[1927]))) < ((J.N(J.Get(isl_1087, N.R, ref S[1928])) * J.N((J.T(out Val t113, J.Get(isl_1087, N.S, ref S[1929])) ? t113 : (Val)(1d)))) + 55d)))))));
} } }
if (((double)(J.I(J.N(J.Set(world_161, N.tick, ref S[1932], J.Add((J.T(out Val t114, J.Get(world_161, N.tick, ref S[1931])) ? t114 : (Val)(0d)), (Val)(1d))))) & J.I(63d)) == 0d)) { _ = mowFar_168(pos_1085);
}
{ Arr t115 = J.It(J.Get(world_161, N.grassMeshes, ref S[1933])); for (int it115 = 0; it115 < t115.n; it115++) { Val gm_1088 = t115.a[it115];
{ _ = J.Set(gm_1088, N.visible, ref S[1950], (Lib.Hypot((J.Xn(pos_1085, ref S[1942]) - J.Xn(J.Get(gm_1088, N.userData, ref S[1943]), ref S[1944])), (J.Zn(pos_1085, ref S[1945]) - J.Zn(J.Get(gm_1088, N.userData, ref S[1946]), ref S[1947]))) < J.N(J.Add(J.Get(J.Get(gm_1088, N.userData, ref S[1948]), N.R, ref S[1949]), (Val)(120d)))));
if (J.T(J.Get(gm_1088, N.visible, ref S[1951]))) { _ = M_shaders.thinGrass_34(gm_1088, pos_1085);
}
} } }
if (((double)(J.I(J.N(J.Get(world_161, N.tick, ref S[1952]))) & J.I(7d)) == 0d)) { _ = M_flora.thinTrees_23(pos_1085);
}
_ = J.Set(J.Get(world_161, N.lake, ref S[1956]), N.visible, ref S[1957], (J.N(J.Get(LAKE_85, N.level, ref S[1955])) > (-8d)));
_ = J.Set(J.Get(J.Get(world_161, N.lake, ref S[1962]), N.position, ref S[1963]), N.y, ref S[1964], J.Add(J.Y(MIST_76, ref S[1960]), J.Get(LAKE_85, N.level, ref S[1961])));
if (J.T(J.Get(J.Get(world_161, N.beams, ref S[1965]), N.visible, ref S[1966]))) { if (J.T(J.Get(world_161, N.beamLock, ref S[1967]))) { _ = J.Set(J.Tmp(out Val t118, J.Get(J.Get(world_161, N.beams, ref S[1968]), N.rotation, ref S[1969])), N.y, ref S[1977], (J.Yn(t118, ref S[1970]) + (Lib.Atan2(Lib.Sin((-J.Yn(J.Get(J.Get(world_161, N.beams, ref S[1971]), N.rotation, ref S[1972]), ref S[1973]))), Lib.Cos((-J.Yn(J.Get(J.Get(world_161, N.beams, ref S[1974]), N.rotation, ref S[1975]), ref S[1976])))) * Lib.Min(1d, dt_1083))));
} else { _ = J.Set(J.Tmp(out Val t119, J.Get(J.Get(world_161, N.beams, ref S[1978]), N.rotation, ref S[1979])), N.y, ref S[1981], (J.Yn(t119, ref S[1980]) + (dt_1083 * 0.5d)));
}
}
return default(Val);
}
}
}
