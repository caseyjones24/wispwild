// Written by unity/tools/translate from src/main.js. Do not edit: change the browser game and run the tool again.
#pragma warning disable
using System;

namespace Wisp.Js {
public static class M_main {
static readonly Site[] S = new Site[3452];
static readonly Lit L0 = new Lit(N.length);
static readonly Lit L1 = new Lit(N.canvas, N.antialias, N.powerPreference);
static readonly Lit L2 = new Lit(N.left, N.right, N.top, N.bottom, N.near, N.far);
static readonly Lit L3 = new Lit(N.value);
static readonly Lit L4 = new Lit(N.quality, N.scene, N.camera, N.time, N.platforms, N.player, N.MAIN_Y, N.MIST_Y, N.dark, N.darkT, N.region, N.mode, N.cut, N.ferry, N.warm, N.shakeAmt, N.state, N.shake, N.addMotes, N.banner, N.hearts, N.heartsFrom, N.heartsSun, N.heartsAll, N.awakeAt, N.inLight, N.lightPushAt, N.hintOnce, N.onArenaLamp, N.onHushWakes, N.onHushRises, N.onHushDefeated, N.onLamp, N.onSpring, N.onBrazier, N.onSpark, N.spinWindmill);
static readonly Lit L5 = new Lit(N.x, N.z);
static readonly Lit L6 = new Lit(N.n, N.color, N.speed, N.life, N.size);
static readonly Lit L7 = new Lit(N.main, N.mist, N.gale, N.dusk, N.hush, N.cinder, N.cspout, N.craft, N.chollow, N.rime, N.clock, N.tide, N.dune, N.storm, N.prism, N.echo, N.cap, N.bub, N.tee, N.roll, N.ring, N.year, N.tind, N.weir, N.wool, N.trun, N.lode, N.slip, N.sway, N.span, N.mum, N.gliss, N.moon, N.bloom);
static readonly Lit L8 = new Lit(N.name, N.flag, N.lampKey, N.wave, N.one, N.sub, N.goal, N.all, N.wake);
static readonly Lit L9 = new Lit(N.name, N.flag, N.wave);
static readonly Lit L10 = new Lit(N.name, N.flag, N.wave, N.goal);
static readonly Lit L11 = new Lit(N.moveX, N.moveY, N.lookX, N.lookY);
static readonly Lit L12 = new Lit(N.yaw, N.pitch, N.dist, N.target, N.idle, N.distNow);
static readonly Lit L13 = new Lit(N.gliss, N.mum, N.span, N.sway, N.slip, N.lode, N.trun, N.wool, N.weir, N.tind, N.year, N.ring, N.roll, N.tee, N.bub, N.cap, N.echo, N.prism, N.storm, N.spire, N.dune, N.moon, N.bloom, N.sun, N.home, N.main, N.mist, N.hush, N.arena, N.gale, N.dusk, N.cinder, N.cspout, N.craft, N.chollow, N.rime, N.clock, N.tide);
static readonly Lit L14 = new Lit(N.ember, N.gale, N.tide, N.terra);
static readonly Lit L15 = new Lit(N.id, N.name, N.desc, N.cost);
static readonly Lit L16 = new Lit(N.mist, N.gale, N.dusk, N.cspout, N.craft, N.chollow, N.hush);
static readonly Lit L17 = new Lit(N.rate);
static readonly Lit L18 = new Lit(N.sel, N.sure, N.controls, N.items, N.list);
static readonly Lit L19 = new Lit(N.saves, N.@new, N.erase);
static readonly Lit L20 = new Lit(N.at, N.q, N.steps, N.done, N.programs, N.paint, N.sails, N.play);
static readonly Lit L21 = new Lit(N.done);
static readonly Lit L22 = new Lit(N.color, N.flatShading);
static readonly Lit L23 = new Lit(N.wisps, N.slot1, N.slot2, N.braziers, N.springs, N.chimes, N.pyres, N.heart, N.heart2, N.heart3, N.heart4, N.heart5, N.sparks, N.sparkTier, N.blossoms, N.solved, N.runBest, N.wonders, N.caches, N.lighthouse, N.crown, N.motes, N.motesTaken, N.maxHp, N.seen, N.up, N.checkpoint);
static readonly Lit L24 = new Lit(N.s1939_, N.s1940_, N.s1941_, N.s1942_);
static readonly Lit L25 = new Lit(N.label, N.act);
static readonly Lit L26 = new Lit(N.n, N.color, N.speed, N.life, N.size, N.up);
static readonly Lit L27 = new Lit(N.t, N.stage, N.isle, N.h);
static readonly Lit L28 = new Lit(N.html, N.act);
static readonly Lit L29 = new Lit(N.x, N.z, N.r, N.top, N.bottom, N.solid, N.at, N.mesh, N.glow, N.beam, N.vx, N.vz);
static readonly Lit L30 = new Lit(N.t, N.dest, N.moved);
static readonly Lit L31 = new Lit(N.ash, N.embers, N.rain, N.wind, N.fireflies, N.storm, N.pollen, N.leaves, N.spray, N.snow);
static readonly Lit L32 = new Lit(N.color, N.life, N.size, N.drag);
static readonly Lit L33 = new Lit(N.moveX, N.moveY, N.pressed, N.held);
static readonly Lit L34 = new Lit(N.label, N.act, N.page);
static readonly Lit L35 = new Lit(N.t, N.small, N.big, N.sub);
static readonly Lit L36 = new Lit(N.label, N.page);
static readonly Lit L37 = new Lit(N.label, N.page, N.act);
static readonly Lit L38 = new Lit(N.pos, N.at);
static readonly Lit L39 = new Lit(N.label, N.sub, N.dim, N.act);
static readonly Lit L40 = new Lit(N.label, N.sub, N.act);
static readonly Lit L41 = new Lit(N.cspout, N.craft, N.chollow);
static readonly Lit L42 = new Lit(N.traverse, N.traverseVisible);
static readonly Lit L43 = new Lit(N.springs, N.heart2);
static readonly Lit L44 = new Lit(N.chimes, N.heart4);
static readonly Lit L45 = new Lit(N.pyres, N.heart5);
static readonly Lit L46 = new Lit(N.wonders, N.ship);
static readonly Lit L47 = new Lit(N.braziers, N.heart, N.lighthouse);
static readonly Lit L48 = new Lit(N.main, N.mist, N.gale, N.dusk);
static readonly Lit L49 = new Lit(N.color);
static readonly Lit L50 = new Lit(N.scene, N.quiet);
static readonly Lit L51 = new Lit(N.n, N.t, N.worst, N.@long, N.hist);
public static Val params_147;
public static string QUALITY_KEY_148;
public static string SLOT_KEY_149;
public static double SLOTS_150;
public static Val slotNums_153;
public static Val slot_154;
public static string SAVE_KEY_155;
public static string BOOT_KEY_156;
public static Val crashed_157;
public static double quality_158;
public static Val QNAMES_159;
public static Val canvas_160;
public static Val renderer_161;
public static Val scene_162;
public static Val camera_163;
public static Val sunDir_164;
public static Val hemi_165;
public static Val sun_166;
public static Val shR_167;
public static Val shU_168;
public static Val SH_169;
public static Val skyWarm_170;
public static Val skyDim_171;
public static Val sky_172;
public static Val cloudSea_173;
public static Val composer_174;
public static Val bloom_175;
public static double resScale_176;
public static Val renderPass_177;
public static Val finish_178;
public static Val G_181;
public static Val ISLE_182;
public static Val ORDER_183;
public static double saveT_187;
public static Val cam_191;
public static Val camPos_192;
public static double CAM_MIN_193;
public static Val SPAWN_195;
public static Val WISP_BLURB_198;
public static Val UPGRADES_201;
public static Val WORLD_HEARTS_205;
public static Val SPARK_REWARDS_209;
public static Val WAVE_213;
public static Val CACHE_NOTES_217;
public static Val cA_227;
public static Val cB_228;
public static Val PKEYS_229;
public static Val PAL_230;
public static Val SEA_231;
public static Val shA_232;
public static Val shB_233;
public static Val shRA_234;
public static Val shRB_235;
public static bool palInit_236;
public static double fogK_237;
public static Val WX_239;
public static Val wv_240;
public static Val wp_241;
public static double wxAcc_242;
public static double boltT_243;
public static Val HOME_ORRIN_252;
public static Val TITLE_259;
public static Val ASK_263;
public static Val built_273;
public static Val begun_274;
public static Val things_275;
public static Val REPORT_278;
static Arr kept115;
static Arr kept116;
static Arr kept117;
static Val readSlot_152_c; public static Val readSlot_152_v { get { if (!J.NN(readSlot_152_c)) readSlot_152_c = J.F1((_, a0) => readSlot_152(a0)); return readSlot_152_c; } }
static Val resize_180_c; public static Val resize_180_v { get { if (!J.NN(resize_180_c)) resize_180_c = J.F0((_) => resize_180()); return resize_180_c; } }
static Val openShop_203_c; public static Val openShop_203_v { get { if (!J.NN(openShop_203_c)) openShop_203_c = J.F0((_) => openShop_203()); return openShop_203_c; } }
static Val relight_210_c; public static Val relight_210_v { get { if (!J.NN(relight_210_c)) relight_210_c = J.F0((_) => relight_210()); return relight_210_c; } }
static Val roadOpen_216_c; public static Val roadOpen_216_v { get { if (!J.NN(roadOpen_216_c)) roadOpen_216_c = J.F1((_, a0) => roadOpen_216(a0)); return roadOpen_216_c; } }
static Val sunEnding_250_c; public static Val sunEnding_250_v { get { if (!J.NN(sunEnding_250_c)) sunEnding_250_c = J.F0((_) => sunEnding_250()); return sunEnding_250_c; } }
static Val celebrate_251_c; public static Val celebrate_251_v { get { if (!J.NN(celebrate_251_c)) celebrate_251_c = J.F3((_, a0, a1, a2) => celebrate_251(a0, a1, a2)); return celebrate_251_c; } }
static Val journeyPage_256_c; public static Val journeyPage_256_v { get { if (!J.NN(journeyPage_256_c)) journeyPage_256_c = J.F0((_) => journeyPage_256()); return journeyPage_256_c; } }
static Val optionsMenu_257_c; public static Val optionsMenu_257_v { get { if (!J.NN(optionsMenu_257_c)) optionsMenu_257_c = J.F0((_) => optionsMenu_257()); return optionsMenu_257_c; } }
static Val slotItem_265_c; public static Val slotItem_265_v { get { if (!J.NN(slotItem_265_c)) slotItem_265_c = J.F1((_, a0) => slotItem_265(a0)); return slotItem_265_c; } }
static Val titleBack_267_c; public static Val titleBack_267_v { get { if (!J.NN(titleBack_267_c)) titleBack_267_c = J.F0((_) => titleBack_267()); return titleBack_267_c; } }
static Val pickTitle_269_c; public static Val pickTitle_269_v { get { if (!J.NN(pickTitle_269_c)) pickTitle_269_c = J.F2((_, a0, a1) => pickTitle_269(a0, a1)); return pickTitle_269_c; } }
static Val startPlay_271_c; public static Val startPlay_271_v { get { if (!J.NN(startPlay_271_c)) startPlay_271_c = J.F0((_) => startPlay_271()); return startPlay_271_c; } }
static Val needWorld_277_c; public static Val needWorld_277_v { get { if (!J.NN(needWorld_277_c)) needWorld_277_c = J.F1((_, a0) => needWorld_277(a0)); return needWorld_277_c; } }
internal static bool begun;
public static void Init() { if (begun) return; begun = true;
M_shaders.Init();
M_soften.Init();
M_dress.Init();
M_world.Init();
M_fx.Init();
M_audio.Init();
M_input.Init();
M_ui.Init();
M_player.Init();
M_cast.Init();
M_entities.Init();
M_spells.Init();
M_quests.Init();
M_wonders.Init();
M_cinder.Init();
M_rime.Init();
M_clock.Init();
M_tide.Init();
M_guardians.Init();
M_keepsakes.Init();
M_bond.Init();
M_atlas.Init();
M_skyray.Init();
M_charms.Init();
M_missions.Init();
M_sun.Init();
M_folk.Init();
M_bloom.Init();
M_moon.Init();
M_dune.Init();
M_storm.Init();
M_prism.Init();
M_echo.Init();
M_cap.Init();
M_bub.Init();
M_tee.Init();
M_roll.Init();
M_ring.Init();
M_year.Init();
M_tind.Init();
M_weir.Init();
M_wool.Init();
M_waterstair.Init();
M_barn.Init();
M_roundhouse.Init();
M_lodestar.Init();
M_trun.Init();
M_lode.Init();
M_slip.Init();
M_sway.Init();
M_span.Init();
M_mum.Init();
M_gliss.Init();
M_kiln.Init();
M_oak.Init();
M_spin.Init();
M_playhouse.Init();
M_rimelight.Init();
M_backdrop.Init();
M_feats.Init();
M_spire.Init();
M_well.Init();
M_tower.Init();
M_forge.Init();
M_vault.Init();
M_grotto.Init();
M_thornkeep.Init();
M_pyramid.Init();
M_stormtower.Init();
M_kaleido.Init();
M_sporeway.Init();
M_bell.Init();
M_scalehouse.Init();
M_mill.Init();
M_gyre.Init();
M_almanac.Init();
M_granary.Init();
M_cisles.Init();
M_voyage.Init();
M_home.Init();
M_story.Init();
M_levels.Init();
Main();
}
static Val Main() { Val self = default(Val);
params_147 = Lib.New_URLSearchParams(J.Get(Lib.g_location, N.search, ref S[0]));
QUALITY_KEY_148 = "wispwild-quality";
SLOT_KEY_149 = "wispwild-slot";
SLOTS_150 = 3d;
slotNums_153 = Lib.Array_from(J.O(L0, SLOTS_150), J.F2((_1, __287, i_288) => J.Add(i_288, (Val)(1d))));
slot_154 = (Val)(Lib.Min(SLOTS_150, Lib.Max(1d, (J.T(out double t1, Lib.parseInt(J.M(Lib.g_localStorage, N.getItem, ref S[1], SLOT_KEY_149), 10d)) ? t1 : 1d))));
if ((!J.T(J.M(Lib.g_sessionStorage, N.getItem, ref S[2], "wispwild-begin")) && !J.T(readSlot_152(slot_154)))) { _ = (slot_154 = (J.T(out Val t2, J.M(slotNums_153, N.find, ref S[3], readSlot_152_v)) ? t2 : slot_154));
}
SAVE_KEY_155 = slotKey_151(slot_154);
BOOT_KEY_156 = "wispwild-booting";
crashed_157 = (J.T(out Val t3, (J.T(out Val t4, (Val)(!J.T(J.M(params_147, N.get, ref S[4], "q")))) ? J.M(Lib.g_localStorage, N.getItem, ref S[5], BOOT_KEY_156) : t4)) ? (Val)(!J.Eq((J.NN(out Val t5, J.M(Lib.g_localStorage, N.getItem, ref S[6], QUALITY_KEY_148)) ? t5 : (Val)("1")), (Val)("0"))) : t3);
if (J.T(crashed_157)) { _ = J.M(Lib.g_localStorage, N.setItem, ref S[7], QUALITY_KEY_148, "0");
}
try { _ = J.M(Lib.g_localStorage, N.setItem, ref S[8], BOOT_KEY_156, "1");
} catch (System.Exception e6) { Val e_289 = J.Caught(e6);
}
quality_158 = Lib.Min(2d, Lib.Max(0d, Lib.parseInt((J.NN(out Val t7, (J.NN(out Val t8, J.M(params_147, N.get, ref S[9], "q")) ? t8 : J.M(Lib.g_localStorage, N.getItem, ref S[10], QUALITY_KEY_148))) ? t7 : (Val)("1")), 10d)));
_ = J.Set(M_shaders.DETAIL_8, N.on, ref S[11], (quality_158 > 0d));
QNAMES_159 = J.A("Low", "Medium", "High");
canvas_160 = J.M(Lib.g_document, N.getElementById, ref S[12], "game");
renderer_161 = (Val)new Three.WebGLRenderer(J.O(L1, canvas_160, (quality_158 > 0d), "high-performance"));
_ = J.Set(J.Get(renderer_161, N.shadowMap, ref S[14]), N.enabled, ref S[15], true);
_ = J.Set(J.Get(renderer_161, N.shadowMap, ref S[17]), N.type, ref S[18], ((quality_158 > 0d) ? Three.PCFSoftShadowMap : Three.PCFShadowMap));
if ((quality_158 == 0d)) { Val C_290 = Three.ShaderChunk;
double a_291 = J.N(J.M(J.Get(C_290, N.shadowmap_pars_fragment, ref S[19]), N.indexOf, ref S[20], "#if defined( SHADOWMAP_TYPE_PCF )"));
double b_292 = J.N(J.M(J.Get(C_290, N.shadowmap_pars_fragment, ref S[21]), N.indexOf, ref S[22], "#elif defined( SHADOWMAP_TYPE_PCF_SOFT )"));
if (((a_291 > 0d) && (b_292 > a_291))) { _ = J.Set(C_290, N.shadowmap_pars_fragment, ref S[27], ((J.S(J.M(J.Get(C_290, N.shadowmap_pars_fragment, ref S[23]), N.slice, ref S[24], 0d, a_291)) + "#if defined( SHADOWMAP_TYPE_PCF )\n    vec2 tx = shadowRadius * 0.75 / shadowMapSize; vec2 q = shadowCoord.xy; float z = shadowCoord.z;\n    shadow = ( texture2DCompare( shadowMap, q, z ) * 2.0 + texture2DCompare( shadowMap, q + vec2( tx.x, tx.y * 0.4 ), z ) + texture2DCompare( shadowMap, q + vec2( -tx.x * 0.4, tx.y ), z )\n      + texture2DCompare( shadowMap, q - vec2( tx.x, tx.y * 0.4 ), z ) + texture2DCompare( shadowMap, q + vec2( tx.x * 0.4, -tx.y ), z ) ) / 6.0;\n  ") + J.S(J.M(J.Get(C_290, N.shadowmap_pars_fragment, ref S[25]), N.slice, ref S[26], b_292))));
}
}
_ = J.Set(renderer_161, N.toneMapping, ref S[28], Three.ACESFilmicToneMapping);
_ = J.Set(renderer_161, N.toneMappingExposure, ref S[29], 0.98d);
scene_162 = (Val)new Three.Scene();
_ = J.Set(scene_162, N.fog, ref S[30], (Val)new Three.Fog(8227494d, 60d, 430d));
camera_163 = (Val)new Three.PerspectiveCamera(58d, 1d, 0.3d, 1500d);
sunDir_164 = J.M((Val)new Three.Vector3((-0.55d), 0.62d, 0.56d), N.normalize, ref S[31]);
hemi_165 = (Val)new Three.HemisphereLight(9413576d, 3817301d, 2.6d);
_ = J.M(scene_162, N.add, ref S[32], hemi_165);
sun_166 = (Val)new Three.DirectionalLight(13095920d, 1.4d);
_ = J.Set(sun_166, N.castShadow, ref S[33], true);
shR_167 = (Val)new Three.Vector3();
shU_168 = (Val)new Three.Vector3();
SH_169 = J.At(J.A(1024d, 2048d, 2048d), quality_158);
_ = J.M(J.Get(J.Get(sun_166, N.shadow, ref S[34]), N.mapSize, ref S[35]), N.set, ref S[36], SH_169, SH_169);
_ = Lib.Object_assign(J.Get(J.Get(sun_166, N.shadow, ref S[37]), N.camera, ref S[38]), J.O(L2, (-42d), 42d, 42d, (-42d), 1d, 220d));
_ = J.Set(J.Get(sun_166, N.shadow, ref S[40]), N.bias, ref S[41], (-0.0006d));
_ = J.Set(J.Get(sun_166, N.shadow, ref S[43]), N.normalBias, ref S[44], 0.06d);
_ = J.M(scene_162, N.add, ref S[45], sun_166, J.Get(sun_166, N.target, ref S[46]));
skyWarm_170 = J.O(L3, 0d);
skyDim_171 = J.O(L3, 1d);
sky_172 = M_shaders.makeSky_28(sunDir_164);
_ = J.M(J.Get(sky_172, N.scale, ref S[47]), N.setScalar, ref S[48], 1000d);
_ = J.Set(J.Get(J.Get(sky_172, N.material, ref S[51]), N.uniforms, ref S[52]), N.uGlobal, ref S[53], skyWarm_170);
_ = J.Set(J.Get(J.Get(sky_172, N.material, ref S[56]), N.uniforms, ref S[57]), N.uDim, ref S[58], skyDim_171);
_ = J.M(scene_162, N.add, ref S[59], sky_172);
cloudSea_173 = M_shaders.makeCloudSea_29();
_ = J.Set(J.Get(J.Get(cloudSea_173, N.material, ref S[62]), N.uniforms, ref S[63]), N.uGlobal, ref S[64], skyWarm_170);
_ = J.Set(J.Get(J.Get(cloudSea_173, N.material, ref S[67]), N.uniforms, ref S[68]), N.uDim, ref S[69], skyDim_171);
_ = J.M(scene_162, N.add, ref S[70], cloudSea_173);
composer_174 = Val.Null;
bloom_175 = Val.Null;
resScale_176 = 1d;
renderPass_177 = Val.Null;
finish_178 = Val.Null;
_ = Lib.addEventListener("resize", resize_180_v);
G_181 = J.O(L4, quality_158, scene_162, camera_163, 0d, J.A(), Val.Null, 2d, 4d, 0d, 0d, "home", "loading", Val.Null, Val.Null, 0d, 0d, freshState_186(), J.F1((self2, a_297) => { _ = J.Set(self2, N.shakeAmt, ref S[72], Lib.Max(J.Gn(self2, N.shakeAmt, ref S[71]), J.N(a_297)));
return default(Val);
}), J.F1((self3, n_298) => { _ = (n_298 = (Val)(Lib.Round((J.N(n_298) * (J.T(out double t17, J.Gn(self3, N.moteMul, ref S[73])) ? t17 : 1d)))));
_ = J.Set(J.Tmp(out Val t18, J.Get(self3, N.state, ref S[74])), N.motes, ref S[76], J.Add(J.Get(t18, N.motes, ref S[75]), n_298));
{ double i_299 = 0d;
for (; (i_299 < J.N(n_298)); i_299++) { { _ = M_audio.sfx_20((Val)("mote"), 1d);
} } }
_ = J.M(M_ui.ui_15, N.motes, ref S[77], J.Get(J.Get(self3, N.state, ref S[78]), N.motes, ref S[79]));
_ = queueSave_188();
return default(Val);
}), J.F3((self4, a_300, b_301, c_302) => { _ = J.M(M_ui.ui_15, N.banner, ref S[80], a_300, b_301, c_302);
return default(Val);
}), J.F0((self5) => { if ((!J.Eq(J.Get(self5, N.heartsFrom, ref S[81]), J.Get(self5, N.heartOf, ref S[82])) || !J.Eq(J.Get(self5, N.heartsSun, ref S[83]), J.Get(self5, N.sun, ref S[84])))) { _ = J.Set(self5, N.heartsFrom, ref S[86], J.Get(self5, N.heartOf, ref S[85]));
_ = J.Set(self5, N.heartsSun, ref S[88], J.Get(self5, N.sun, ref S[87]));
_ = J.Set(self5, N.heartsAll, ref S[95], J.M(J.M(ORDER_183, N.map, ref S[89], J.F1((_6, id_303) => J.GetK(J.Get(self5, N.heartOf, ref S[90]), id_303))), N.concat, ref S[91], (J.T(J.Get(self5, N.sun, ref S[92])) ? J.A(J.Get(J.Get(self5, N.sun, ref S[93]), N.heart, ref S[94])) : J.A())));
}
return J.Get(self5, N.heartsAll, ref S[96]);
}), Val.Null, Val.Null, Val.Null, J.F2((self7, x_304, z_305) => { Val all_306 = J.M(self7, N.hearts, ref S[97]);
{ double i_307 = 0d;
for (; (i_307 < J.Len(all_306)); i_307++) { { Val h_308 = J.At(all_306, i_307);
if (((J.N(J.Get(h_308, N.wave, ref S[99])) > 0d) && (Lib.Hypot((J.N(x_304) - J.Xn(J.Get(h_308, N.pos, ref S[105]), ref S[106])), (J.N(z_305) - J.Zn(J.Get(h_308, N.pos, ref S[107]), ref S[108]))) < J.N(J.Get(h_308, N.wave, ref S[109]))))) { return (Val)(true);
}
} } }
return (Val)(false);
}), J.F3((self8, x_309, z_310, p8_2) => { Val margin_311 = J.Def(p8_2) ? p8_2 : (Val)(0d);
if (J.T(J.M(self8, N.awakeAt, ref S[110], x_309, z_310))) { return (Val)(true);
}
{ Arr t19 = J.It(J.Get(self8, N.allLamps, ref S[111])); for (int it19 = 0; it19 < t19.n; it19++) { Val b_312 = t19.a[it19];
{ if ((J.T(J.Get(b_312, N.lit, ref S[112])) && (Lib.Hypot((J.N(x_309) - J.Xn(J.Get(b_312, N.pos, ref S[118]), ref S[119])), (J.N(z_310) - J.Zn(J.Get(b_312, N.pos, ref S[120]), ref S[121]))) < ((J.N(J.Get(b_312, N.radius, ref S[122])) - 2d) - J.N(margin_311))))) { return (Val)(true);
}
} } }
return (Val)(false);
}), J.F2((self9, x_313, z_314) => { { Arr t20 = J.It(J.Get(self9, N.allLamps, ref S[123])); for (int it20 = 0; it20 < t20.n; it20++) { Val b_315 = t20.a[it20];
{ if (!J.T(J.Get(b_315, N.lit, ref S[124]))) { continue;
}
double dx_316 = (J.N(x_313) - J.Xn(J.Get(b_315, N.pos, ref S[125]), ref S[126]));
double dz_317 = (J.N(z_314) - J.Zn(J.Get(b_315, N.pos, ref S[127]), ref S[128]));
double d_318 = Lib.Hypot(dx_316, dz_317);
if ((d_318 < (J.N(J.Get(b_315, N.radius, ref S[130])) - 2d))) { return J.O(L5, (dx_316 / (J.T(out double t21, d_318) ? t21 : 1d)), (dz_317 / (J.T(out double t22, d_318) ? t22 : 1d)));
}
} } }
return Val.Null;
}), J.F3((self10, key_319, text_320, p10_2) => { Val secs_321 = J.Def(p10_2) ? p10_2 : (Val)(8d);
if (J.T(J.GetK(J.Get(J.Get(self10, N.state, ref S[131]), N.seen, ref S[132]), key_319))) { return default(Val);
}
_ = J.SetK(J.Get(J.Get(self10, N.state, ref S[135]), N.seen, ref S[136]), key_319, 1d);
_ = J.M(M_ui.ui_15, N.hint, ref S[137], text_320, secs_321);
return default(Val);
}), J.F0((self11) => { _ = M_input.rumble_8(0.5d, 0.5d, 200d);
double n_322 = J.Len(J.M(J.Get(self11, N.arenaLamps, ref S[138]), N.filter, ref S[139], J.F1((_12, l_323) => J.Get(l_323, N.lit, ref S[140]))));
if ((n_322 < 4d)) { _ = J.M(M_ui.ui_15, N.objective, ref S[141], string.Concat("Light the four lamps around the Hush &nbsp; ", J.S(n_322), " / 4"), 6d);
}
return default(Val);
}), J.F0((self13) => { _ = J.M(M_ui.ui_15, N.banner, ref S[142], "the last dark", "The Hush", "Fire for the braziers, water for the springs");
_ = J.M(M_ui.ui_15, N.objective, ref S[143], "Light the four lamps around the Hush &nbsp; 0 / 4", 10d);
_ = M_audio.sfx_20((Val)("terra"), 1d);
_ = J.M(self13, N.shake, ref S[144], 0.6d);
return default(Val);
}), J.F1((self14, h_324) => { _ = J.M(M_ui.ui_15, N.hint, ref S[145], "The Hush rises and snuffs the lamps. Light them again.", 6d);
_ = J.M(self14, N.shake, ref S[146], 0.6d);
_ = M_input.rumble_8(1d, 0.6d, 400d);
Val adds_325 = J.M(J.A(J.A(7d, 6d), J.A((-7d), (-6d))), N.map, ref S[147], J.F1((_15, p15_0) => { Val x_326 = J.At(p15_0, 0d);
Val z_327 = J.At(p15_0, 1d);
return J.New((Val)M_entities.Gloomling_70, M_world.P_134((Val)("arena"), J.N(x_326), J.N(z_327), 0d), scene_162, "hush"); }));
if ((J.Gn(h_324, N.cycle, ref S[149]) >= 2d)) { _ = J.M(adds_325, N.push, ref S[150], J.New((Val)M_entities.Gloomwing_78, M_world.P_134((Val)("arena"), 0d, (-8d), 0d), scene_162, "hush"));
}
{ Arr t24 = J.It(adds_325); for (int it24 = 0; it24 < t24.n; it24++) { Val a_328 = t24.a[it24];
{ _ = J.Set(a_328, N.add, ref S[151], true);
_ = J.Set(a_328, N.reward, ref S[152], 2d);
_ = J.M(J.Get(self14, N.gloomlings, ref S[153]), N.push, ref S[154], a_328);
_ = M_fx.burst_22(J.M(J.M(J.Get(a_328, N.pos, ref S[155]), N.clone, ref S[156]), N.setY, ref S[157], (J.Yn(J.Get(a_328, N.pos, ref S[158]), ref S[159]) + 1d)), J.O(L6, 16d, 6967216d, 4d, 0.6d, 0.5d));
} } }
return default(Val);
}), J.F1((self16, h_329) => { _ = J.M(h_329, N.clear, ref S[160]);
_ = J.Set(J.Get(h_329, N.obj, ref S[162]), N.visible, ref S[163], false);
_ = M_audio.sfx_20((Val)("heart"), 1d);
_ = M_input.rumble_8(1d, 1d, 900d);
_ = J.M(self16, N.shake, ref S[164], 1d);
_ = J.M(M_ui.ui_15, N.flash, ref S[165], 0.9d, "#fff3d0");
_ = M_fx.burst_22(J.Get(h_329, N.pos, ref S[166]), J.O(L6, 200d, 16765562d, 18d, 2d, 0.9d));
_ = M_fx.burst_22(J.Get(h_329, N.pos, ref S[167]), J.O(L6, 80d, 9067760d, 9d, 1.2d, 0.7d));
{ Arr t26 = J.It(J.Get(self16, N.gloomlings, ref S[168])); for (int it26 = 0; it26 < t26.n; it26++) { Val g_330 = t26.a[it26];
{ if ((J.T(J.Get(g_330, N.add, ref S[169])) && !J.T(J.Get(g_330, N.dead, ref S[170])))) { _ = J.M(g_330, N.die, ref S[171], self16, true);
}
} } }
{ Arr t27 = J.It(J.Get(self16, N.arenaLamps, ref S[172])); for (int it27 = 0; it27 < t27.n; it27++) { Val l_331 = t27.a[it27];
{ if (J.T(J.Get(l_331, N.light, ref S[173]))) { _ = J.M(l_331, N.light, ref S[174], self16, true);
} else { _ = J.M(l_331, N.wake, ref S[175], self16, true);
}
} } }
_ = J.M(J.Get(self16, N.heart3, ref S[176]), N.setProgress, ref S[177], 3d);
_ = J.Set(self16, N.dawnT, ref S[178], 1.6d);
return default(Val);
}), J.F1((self17, l_332) => { if (J.T(J.Get(l_332, N.arena, ref S[179]))) { return J.M(self17, N.onArenaLamp, ref S[180]);
}
Val I_333 = J.GetK(ISLE_182, J.Get(l_332, N.isle, ref S[181]));
Val arr_334 = J.GetK(J.Get(self17, N.state, ref S[182]), J.Get(I_333, N.lampKey, ref S[183]));
_ = J.SetK(arr_334, J.Get(l_332, N.id, ref S[184]), 1d);
Val n_335 = J.M(arr_334, N.reduce, ref S[185], J.F2((_18, a_336, c_337) => J.Add(a_336, c_337)), 0d);
_ = J.M(J.GetK(J.Get(self17, N.heartOf, ref S[186]), J.Get(l_332, N.isle, ref S[187])), N.setProgress, ref S[188], n_335);
_ = M_input.rumble_8(0.6d, 0.6d, 300d);
if ((J.N(n_335) < 3d)) { _ = J.M(M_ui.ui_15, N.banner, ref S[189], J.Get(I_333, N.one, ref S[190]), string.Concat(J.S(n_335), " of 3"), J.Get(I_333, N.sub, ref S[191]));
_ = J.M(M_ui.ui_15, N.objective, ref S[192], string.Concat(J.S(J.Get(I_333, N.goal, ref S[193])), " &nbsp; ", J.S(n_335), " / 3"), 9d);
} else { _ = J.M(M_ui.ui_15, N.banner, ref S[194], J.At(J.Get(I_333, N.all, ref S[195]), 0d), J.At(J.Get(I_333, N.all, ref S[196]), 1d), J.At(J.Get(I_333, N.all, ref S[197]), 2d));
_ = J.M(M_ui.ui_15, N.objective, ref S[198], J.Get(I_333, N.wake, ref S[199]), 14d);
if (J.Eq(J.Get(l_332, N.isle, ref S[200]), (Val)("mist"))) { _ = J.Set(M_world.LAKE_85, N.level, ref S[202], Lib.Max(J.N(J.Get(M_world.LAKE_85, N.level, ref S[201])), (-8.6d)));
_ = M_audio.sfx_20((Val)("heart"), 1d);
}
}
if ((J.Eq(J.Get(l_332, N.isle, ref S[203]), (Val)("main")) && J.Eq(n_335, (Val)(1d)))) { _ = J.M(self17, N.hintOnce, ref S[204], "gloom", "Gloomlings cannot stand the light. Step into the colour and they back away.", 9d);
}
_ = save_189();
return default(Val);
}), J.F1((self19, sp_338) => { _ = J.M(self19, N.onLamp, ref S[205], sp_338);
return default(Val);
}), J.F1((self20, b_339) => { _ = J.M(self20, N.onLamp, ref S[206], b_339);
return default(Val);
}), J.F1((self21, sp_340) => { Val s_341 = J.Get(self21, N.state, ref S[207]);
_ = J.SetK(J.Get(s_341, N.sparks, ref S[210]), J.Get(sp_340, N.id, ref S[209]), 1d);
_ = J.M(sp_340, N.take, ref S[211]);
_ = M_audio.sfx_20((Val)("spark"), 1d);
_ = M_input.rumble_8(0.3d, 0.6d, 200d);
_ = M_fx.burst_22(J.Get(sp_340, N.pos, ref S[212]), J.O(L6, 40d, 16763110d, 6d, 1d, 0.45d));
double n_342 = J.Len(Lib.Object_keys(J.Get(s_341, N.sparks, ref S[213])));
_ = J.M(M_ui.ui_15, N.sparks, ref S[214], n_342, J.Len(J.Get(self21, N.sparks, ref S[215])));
_ = J.M(M_ui.ui_15, N.hint, ref S[216], ((n_342 == 1d) ? string.Concat("A lost sparkling! There are ", J.S(J.Len(J.Get(self21, N.sparks, ref S[217]))), " hidden across the isles, in places that take a spell or two to reach. Sable will want to hear about them.") : string.Concat("Sparkling found &nbsp; ", J.S(n_342), " / ", J.S(J.Len(J.Get(self21, N.sparks, ref S[218]))))), ((n_342 == 1d) ? 10d : 4d));
_ = save_189();
return default(Val);
}), J.F0((self22) => { _ = J.Set(self22, N.millSpin, ref S[219], 14d);
if (!J.T(J.Get(J.Get(J.Get(self22, N.state, ref S[220]), N.seen, ref S[221]), N.mill, ref S[222]))) { _ = J.Set(J.Get(J.Get(self22, N.state, ref S[225]), N.seen, ref S[226]), N.mill, ref S[227], 1d);
_ = M_audio.sfx_20((Val)("windmill"), 1d);
Val p_343 = J.Get(J.Get(M_world.world_156, N.windmill, ref S[228]), N.position, ref S[229]);
{ double i_344 = 0d;
for (; (i_344 < 10d); i_344++) { { _ = J.M(J.Get(self22, N.motes, ref S[230]), N.add, ref S[231], (Val)new Three.Vector3((J.Xn(p_343, ref S[232]) + ((Lib.Random() - 0.5d) * 7d)), ((J.Yn(p_343, ref S[233]) + 7d) + (Lib.Random() * 3d)), ((J.Zn(p_343, ref S[234]) + 4d) + ((Lib.Random() - 0.5d) * 5d))), false);
} } }
_ = J.M(M_ui.ui_15, N.hint, ref S[235], "The old mill remembers the wind.", 5d);
_ = save_189();
}
return default(Val);
}));
_ = J.Set(Lib.g_window, N.__G, ref S[236], G_181);
_ = J.Set(Lib.g_window, N.__R, ref S[237], renderer_161);
_ = J.Set(G_181, N.P, ref S[238], M_world.P_134_v);
_ = J.Set(G_181, N.regionAt, ref S[239], M_world.regionAt_124_v);
_ = J.Set(G_181, N.groundAt, ref S[240], M_world.groundAt_132_v);
_ = J.Set(G_181, N.ui, ref S[241], M_ui.ui_15);
_ = J.Set(G_181, N.save, ref S[242], J.F0((_23) => save_189()));
ISLE_182 = J.O(L7, J.O(L8, "Emberfall", "heart", "braziers", 84d, "brazier lit", "Colour returns where the fire reaches", "Light the three braziers of Emberfall", J.A("all three burn", "The heart stirs", "Go to the heartstone at the centre of the isle"), "Wake the heartstone at the centre of the isle"), J.O(L8, "Mistmere", "heart2", "springs", 66d, "a spring wakes", "Water remembers the way", "Wake the three springs of Mistmere", J.A("all three run", "The lake returns", "Wade out to the heartstone in the middle"), "Wake the heartstone on the islet in the lake"), J.O(L8, "Galecrest", "heart4", "chimes", 64d, "a chime rings", "The wind carries it across the isle", "Ring the three chimes of Galecrest", J.A("all three ring", "The heart stirs", "Go to the heartstone at the centre of the isle"), "Wake the heartstone at the centre of Galecrest"), J.O(L8, "Duskmoor", "heart5", "pyres", 68d, "a pyre burns", "The dark draws back", "Light the three pyres of Duskmoor", J.A("all three burn", "The heart stirs", "Go to the heartstone in the middle of the moor"), "Wake the heartstone in the middle of Duskmoor"), J.O(L9, "Hushpeak", "heart3", 60d), J.O(L9, "Cinderglass", "heart6", 75d), J.O(L10, "Spoutfield", "heart7", 64d, "Light the three forges of Spoutfield"), J.O(L10, "Pumice Drift", "heart8", 70d, "Ring the three glass bells of Pumice Drift"), J.O(L10, "Cinder Hollow", "heart9", 64d, "Douse the three ember nests of Cinder Hollow"), J.O(L10, "Rimehollow", "heart10", 82d, "Light the three watchfires of Rimehollow"), J.O(L10, "Clockroot", "heart11", 76d, "Wind the three clocks of Clockroot"), J.O(L10, "Tidewell", "heart12", 80d, "Sound the three conch shrines of Tidewell"), J.O(L10, "Dunereach", "heart15", 86d, "Wake the three sundials of Dunereach"), J.O(L10, "Stormcrest", "heart16", 86d, "Strike the three lightning rods of Stormcrest"), J.O(L10, "Prismhold", "heart17", 86d, "Light the three prism lamps of Prismhold"), J.O(L10, "Echovale", "heart18", 86d, "Light the three echo lamps of Echovale"), J.O(L10, "Capwood", "heart19", 86d, "Light the three glowcaps of Capwood"), J.O(L10, "Bubblemere", "heart20", 86d, "Light the three pearl lamps of Bubblemere"), J.O(L10, "Teeterfall", "heart21", 86d, "Light the three brass lamps of Teeterfall"), J.O(L10, "Tumbledown", "heart22", 90d, "Ring the three gongs of Tumbledown"), J.O(L10, "Ringwold", "heart23", 90d, "Light the three beacons of Ringwold"), J.O(L10, "Yearwood", "heart24", 90d, "Light the three beacons of Yearwood"), J.O(L10, "Tinderfell", "heart25", 90d, "Light the three beacons of Tinderfell"), J.O(L10, "Weirholm", "heart26", 90d, "Light the three beacons of Weirholm"), J.O(L10, "Woolbright", "heart27", 90d, "Light the three beacons of Woolbright"), J.O(L10, "Trundlewick", "heart28", 90d, "Light the three beacons of Trundlewick"), J.O(L10, "Lodemoor", "heart29", 90d, "Light the three beacons of Lodemoor"), J.O(L10, "Slipdale", "heart30", 90d, "Light the three kilns of Slipdale"), J.O(L10, "Swaybough", "heart31", 90d, "Light the three canopy lanterns of Swaybough"), J.O(L10, "Spanfell", "heart32", 90d, "Light the three beacons of Spanfell"), J.O(L10, "Mummerfold", "heart33", 90d, "Light the three stage lanterns of Mummerfold"), J.O(L10, "Glissmere", "heart34", 90d, "Light the three frost lanterns of Glissmere"), J.O(L10, "Hollowmoon", "heart14", 86d, "Light the three moon beacons of Hollowmoon"), J.O(L10, "Bloomreach", "heart13", 84d, "Open the three sunflowers of Bloomreach"));
ORDER_183 = (Val)J.A0().Add("main").Add("mist").Add("gale").Add("dusk").Add("hush").AddAll(M_world.CINDER_ISLES_34).AddAll(M_world.SOLO_64);
_ = J.Set(Lib.g_window, N.__sim, ref S[254], J.F2((_24, n_349, p24_1) => { Val inp_350 = J.Def(p24_1) ? p24_1 : (Val)J.O0();
{ double i_351 = 0d;
for (; (i_351 < J.N(n_349)); i_351++) { { _ = Lib.Object_assign(M_input.input_9, J.O(L11, 0d, 0d, 0d, 0d), (J.T(out Val t33, J.Get(inp_350, N.axes, ref S[243])) ? t33 : (Val)J.O0()));
{ Arr t34 = (kept115 ??= J.It(J.A("jump", "dodge", "spell1", "spell2", "combo", "swap1", "swap2", "pause", "interact", "up", "down", "confirm", "back", "map", "call", "run"))); for (int it34 = 0; it34 < t34.n; it34++) { Val a_352 = t34.a[it34];
{ _ = J.SetK(J.Get(M_input.input_9, N.held, ref S[248]), a_352, !!(J.T(J.Get(inp_350, N.held, ref S[245])) && J.T(J.M(J.Get(inp_350, N.held, ref S[246]), N.includes, ref S[247], a_352))));
_ = J.SetK(J.Get(M_input.input_9, N.pressed, ref S[253]), a_352, ((i_351 == 0d) && !!(J.T(J.Get(inp_350, N.press, ref S[250])) && J.T(J.M(J.Get(inp_350, N.press, ref S[251]), N.includes, ref S[252], a_352)))));
} } }
_ = update_246((1d / 60d));
} } }
return default(Val);
}));
saveT_187 = 0d;
_ = J.Set(G_181, N.snapCamera, ref S[255], J.F0((_25) => updateCamera_194(0d, true)));
cam_191 = J.Set(Lib.g_window, N.__cam, ref S[256], J.O(L12, 0d, 0.29d, 8d, (Val)new Three.Vector3(), 0d, 8d));
camPos_192 = (Val)new Three.Vector3();
CAM_MIN_193 = 5d;
_ = J.Set(G_181, N.cam, ref S[257], cam_191);
SPAWN_195 = J.O(L13, J.F0((_26) => M_world.P_134((Val)("gliss"), 0d, 40d, 0d)), J.F0((_27) => M_world.P_134((Val)("mum"), 0d, 38d, 0d)), J.F0((_28) => M_world.P_134((Val)("span"), 0d, 38d, 0d)), J.F0((_29) => M_world.P_134((Val)("sway"), 0d, 38d, 0d)), J.F0((_30) => M_world.P_134((Val)("slip"), 0d, 38d, 0d)), J.F0((_31) => M_world.P_134((Val)("lode"), 0d, 38d, 0d)), J.F0((_32) => M_world.P_134((Val)("trun"), 0d, 38d, 0d)), J.F0((_33) => M_world.P_134((Val)("wool"), 0d, 38d, 0d)), J.F0((_34) => M_world.P_134((Val)("weir"), 0d, 38d, 0d)), J.F0((_35) => M_world.P_134((Val)("tind"), 0d, 38d, 0d)), J.F0((_36) => M_world.P_134((Val)("year"), 0d, 38d, 0d)), J.F0((_37) => M_world.P_134((Val)("ring"), 0d, 38d, 0d)), J.F0((_38) => M_world.P_134((Val)("roll"), 0d, 38d, 0d)), J.F0((_39) => M_world.P_134((Val)("tee"), 0d, 38d, 0d)), J.F0((_40) => M_world.P_134((Val)("bub"), 0d, 38d, 0d)), J.F0((_41) => M_world.P_134((Val)("cap"), 0d, 38d, 0d)), J.F0((_42) => M_world.P_134((Val)("echo"), 0d, 38d, 0d)), J.F0((_43) => M_world.P_134((Val)("prism"), 0d, 38d, 0d)), J.F0((_44) => M_world.P_134((Val)("storm"), 0d, 38d, 0d)), J.F0((_45) => M_world.P_134((Val)("spire"), 0d, 7d, 0d)), J.F0((_46) => M_world.P_134((Val)("dune"), 0d, 38d, 0d)), J.F0((_47) => M_world.P_134((Val)("moon"), 0d, 22d, 0d)), J.F0((_48) => M_world.P_134((Val)("bloom"), 0d, 38d, 0d)), J.F0((_49) => M_world.P_134((Val)("sun"), 0d, 40d, 0d)), J.F0((_50) => M_world.P_134((Val)("home"), 3d, 8d, 0d)), J.F0((_51) => M_world.P_134((Val)("main"), 0d, 47d, 0d)), J.F0((_52) => M_world.P_134((Val)("mist"), (-38d), 0d, 0d)), J.F0((_53) => M_world.P_134((Val)("hush"), (-28d), 0d, 0d)), J.F0((_54) => M_world.P_134((Val)("arena"), 0d, 13d, 0d)), J.F0((_55) => M_world.P_134((Val)("gale"), 34d, 0d, 0d)), J.F0((_56) => M_world.P_134((Val)("dusk"), 0d, (-35d), 0d)), J.F0((_57) => M_world.P_134((Val)("cinder"), 0d, 36d, 0d)), J.F0((_58) => M_world.P_134((Val)("cspout"), 27d, 0d, 0d)), J.F0((_59) => M_world.P_134((Val)("craft"), (-38d), 0d, 0d)), J.F0((_60) => M_world.P_134((Val)("chollow"), 0d, 34d, 0d)), J.F0((_61) => M_world.P_134((Val)("rime"), 3d, 36d, 0d)), J.F0((_62) => M_world.P_134((Val)("clock"), 3d, 33d, 0d)), J.F0((_63) => M_world.P_134((Val)("tide"), 3d, 38d, 0d)));
WISP_BLURB_198 = J.O(L14, J.A("Ember", "<span class=\"btn x\">X</span> throws fire. It lights, and it burns.", "Ember will light braziers and burn thorns. Cross the bridge to Emberfall."), J.A("Gale", "Hold <span class=\"btn a\">A</span> in the air to glide. Its spell is a gust of wind.", "Hold <span class=\"btn a\">A</span> in the air to glide. A gust in mid-air lifts you once. <span class=\"btn\">RT</span> joins your two wisps into one bigger spell."), J.A("Tide", "Throws water. It wakes springs, grows seeds and puts out fire.", "Water the brown seed pods and see what grows. Tide pairs with every other wisp: try Geyser, Frostpath and Bloom on <span class=\"btn\">RT</span>."), J.A("Terra", "Raises a pillar of stone under your feet, or under your foes.", "Stand still and cast Terra to ride a pillar up. <span class=\"btn\">LB</span> <span class=\"btn\">RB</span> change which wisps are ready. Every pair makes a different <span class=\"btn\">RT</span> spell."));
UPGRADES_201 = J.A(J.O(L15, "magnet", "Mote lure", "motes fly to you from further away", 20d), J.O(L15, "light", "Brighter wisps", "your circle of colour grows", 30d), J.O(L15, "swift", "Quick hands", "spells are ready again sooner", 40d), J.O(L15, "heart", "Stout heart", "one more heart", 50d), J.O(L15, "feather", "Feather step", "jump a second time in mid-air", 60d));
_ = J.Set(G_181, N.applyUpgrades, ref S[258], J.F0((_64) => applyUpgrades_202()));
_ = J.Set(G_181, N.openShop, ref S[259], J.F0((_65) => openShop_203()));
WORLD_HEARTS_205 = J.A("heart", "heart2", "heart4", "heart5", "heart3", "heart6", "heart7", "heart8", "heart9", "heart10", "heart11", "heart12");
SPARK_REWARDS_209 = J.A(J.A(8d, "Eight of the little ones, home safe! Listen to them chatter.", "Stout heart: one more heart", J.F1((_66, s_414) => { _ = J.Set(s_414, N.maxHp, ref S[261], (J.Gn(s_414, N.maxHp, ref S[260]) + 1d));
_ = J.Set(J.Get(G_181, N.player, ref S[264]), N.maxHp, ref S[265], J.Get(s_414, N.maxHp, ref S[263]));
_ = J.Set(J.Get(G_181, N.player, ref S[268]), N.hp, ref S[269], J.Get(s_414, N.maxHp, ref S[267]));
return default(Val);
})), J.A(18d, "Eighteen sparklings. The lantern room is full of them.", "Kindled bond: combined spells are ready much sooner", J.F1((_67, s_415) => { _ = J.Set(J.Get(s_415, N.up, ref S[271]), N.bond, ref S[272], 1d);
return default(Val);
})), J.A(30d, "Thirty! They have started following Pip around.", "Stout heart: one more heart", J.F1((_68, s_416) => { _ = J.Set(s_416, N.maxHp, ref S[274], (J.Gn(s_416, N.maxHp, ref S[273]) + 1d));
_ = J.Set(J.Get(G_181, N.player, ref S[277]), N.maxHp, ref S[278], J.Get(s_416, N.maxHp, ref S[276]));
_ = J.Set(J.Get(G_181, N.player, ref S[281]), N.hp, ref S[282], J.Get(s_416, N.maxHp, ref S[280]));
return default(Val);
})), J.A(46d, "Every one of them. Every single lost sparkling, home.", "Lightbringer: a hundred motes, and their thanks", J.F1((_69, s_417) => { _ = J.Set(s_417, N.motes, ref S[284], J.Add(J.Get(s_417, N.motes, ref S[283]), (Val)(100d)));
_ = J.M(M_ui.ui_15, N.motes, ref S[285], J.Get(s_417, N.motes, ref S[286]));
return default(Val);
})));
WAVE_213 = Lib.Object_fromEntries(J.M(Lib.Object_entries(ISLE_182), N.map, ref S[287], J.F1((_70, p70_0) => { Val k_421 = J.At(p70_0, 0d);
Val v_422 = J.At(p70_0, 1d);
return J.A(k_421, J.Get(v_422, N.wave, ref S[288])); })));
CACHE_NOTES_217 = J.O(L16, J.A("I laid these stones so nobody would need the ferry. The ferry was always late.", "Ride the rising air, then glide. Count the islets, not the clouds. Clouds lie."), J.A("Galecrest wind will carry anyone who asks it nicely. Asking nicely means jumping.", "Leave a mote for the next wayfarer. Or don't. I am not your mother."), J.A("Do not glide toward Duskmoor at night. It is always night toward Duskmoor.", "If the dark starts to bite, find a lantern. If there is no lantern, light one."), J.A("The fountains here keep time like a drummer. Count them, and the stone will wait for you.", "Water stops them mid-leap. I climbed one once. Then I sneezed fire on it. Do not do that."), J.A("Pumice floats on fire, which nobody believes until they are standing on it.", "The current goes round and round. A gust from the raft is a sail. A gust at the raft is a shove."), J.A("The little fire folk in the Hollow eat flame. Do not feed them.", "They hate water more than I hate wet socks. Their nests go out if you soak them thoroughly."), J.A("The last isle is quiet because something there is listening.", "Bring light. Bring friends. I brought neither, which is why I turned back here."));
cA_227 = (Val)new Three.Color();
cB_228 = (Val)new Three.Color();
PKEYS_229 = J.A("top", "hor", "fog", "sun", "hemi", "sea");
PAL_230 = Lib.Object_fromEntries(J.M(PKEYS_229, N.map, ref S[289], J.F1((_71, k_486) => J.A(k_486, J.A((Val)new Three.Color(), (Val)new Three.Color())))));
SEA_231 = J.Get(J.Get(cloudSea_173, N.material, ref S[290]), N.uniforms, ref S[291]);
shA_232 = (Val)new Three.Color(3818851d);
shB_233 = (Val)new Three.Color(15247756d);
shRA_234 = J.A((J.Gn(shA_232, N.r, ref S[292]) / J.Gn(J.Get(J.Get(SEA_231, N.aCol, ref S[293]), N.value, ref S[294]), N.r, ref S[295])), (J.N(J.Get(shA_232, N.g, ref S[296])) / J.N(J.Get(J.Get(J.Get(SEA_231, N.aCol, ref S[297]), N.value, ref S[298]), N.g, ref S[299]))), (J.N(J.Get(shA_232, N.b, ref S[300])) / J.N(J.Get(J.Get(J.Get(SEA_231, N.aCol, ref S[301]), N.value, ref S[302]), N.b, ref S[303]))));
shRB_235 = J.A((J.Gn(shB_233, N.r, ref S[304]) / J.Gn(J.Get(J.Get(SEA_231, N.bCol, ref S[305]), N.value, ref S[306]), N.r, ref S[307])), (J.N(J.Get(shB_233, N.g, ref S[308])) / J.N(J.Get(J.Get(J.Get(SEA_231, N.bCol, ref S[309]), N.value, ref S[310]), N.g, ref S[311]))), (J.N(J.Get(shB_233, N.b, ref S[312])) / J.N(J.Get(J.Get(J.Get(SEA_231, N.bCol, ref S[313]), N.value, ref S[314]), N.b, ref S[315]))));
palInit_236 = false;
fogK_237 = 1d;
WX_239 = J.O(L17, J.At(J.A(0.5d, 1d, 1.4d), quality_158));
wv_240 = (Val)new Three.Vector3();
wp_241 = (Val)new Three.Vector3();
wxAcc_242 = 0d;
boltT_243 = 8d;
HOME_ORRIN_252 = J.A(J.A("Sable had a hat waiting. It had been waiting since I left. It is a terrible hat.", "I am never taking it off."), J.A("I do still think about the hammer. I would do it again. I would write a better letter first."), J.A("There are worlds on the map you have never set foot on, you know. The ship is yours. I only want the window seat."));
TITLE_259 = J.O(L18, 0d, false, false, J.A(), Val.Null);
ASK_263 = J.O(L19, "your saves", "all three saves are used: which should the new journey replace?", "which save should go?");
built_273 = Lib.New_Set();
begun_274 = Lib.New_Set();
things_275 = J.A();
REPORT_278 = J.O(L20, 0d, quality_158, J.A(), 0d, 0d, 0d, J.A(), Val.Null);
_ = J.Set(G_181, N.loadWorld, ref S[329], J.F2((_72, level_710, name_711) => { Val w_712 = default(Val);
Val job_713 = default(Val);
w_712 = M_world.worldKey_159(level_710);
if ((J.T(J.M(params_147, N.get, ref S[316], "sim")) || (J.T(J.M(built_273, N.has, ref S[317], w_712)) && !J.T(J.M(J.Get(M_world.world_156, N.grassJobs, ref S[318]), N.some, ref S[319], J.F1((_73, j_714) => (Val)(J.Eq(J.Get(j_714, N.w, ref S[320]), w_712)))))))) { return Val.Null;
}
job_713 = J.O(L21, false);
_ = J.M(M_ui.ui_15, N.sail, ref S[321], name_711);
_ = J.Set(G_181, N.covered, ref S[323], J.Set(M_world.world_156, N.hold, ref S[322], true));
_ = J.C(J.F0((_74) => Lib.Async(() => { _ = Lib.Await(Lib.New_Promise(J.F1((_75, r_718) => Lib.setTimeout(r_718, 60d))));
Val steps_715 = worldSteps_276(w_712);
double t00_716 = Lib.Now();
double t_717 = t00_716;
{ double i_719 = 0d;
for (; (i_719 < J.Len(steps_715)); i_719++) { { _ = J.CS(J.GetK(J.Tmp(out Val t44, steps_715), i_719), t44);
if (((Lib.Now() - t_717) > 40d)) { _ = J.M(M_ui.ui_15, N.sailProgress, ref S[324], ((0.8d * (i_719 + 1d)) / J.Len(steps_715)));
_ = Lib.Await(breathe_280());
_ = (t_717 = Lib.Now());
}
} } }
_ = J.M(built_273, N.add, ref S[325], w_712);
_ = J.M(J.Get(REPORT_278, N.sails, ref S[326]), N.push, ref S[327], J.A(name_711, Lib.Round((Lib.Now() - t00_716))));
_ = report_279();
_ = J.Set(job_713, N.done, ref S[328], true);
return default(Val);
})));
return job_713;
}));
_ = J.Set(G_181, N.paintWorld, ref S[336], J.F0((_76) => { Val job_720 = default(Val);
if (J.T(J.M(params_147, N.get, ref S[330], "sim"))) { return Val.Null;
}
job_720 = J.O(L21, false);
_ = J.Set(G_181, N.covered, ref S[331], true);
_ = J.C(J.F0((_77) => Lib.Async(() => { try { _ = Lib.Await(prepareShaders_272(J.F1((_78, k_721) => J.M(M_ui.ui_15, N.sailProgress, ref S[332], (0.8d + (0.2d * J.N(k_721)))))));
} finally { _ = J.Set(G_181, N.covered, ref S[334], J.Set(M_world.world_156, N.hold, ref S[333], false));
}
{ double i_722 = 0d;
for (; (i_722 < 3d); i_722++) { { _ = Lib.Await(Lib.New_Promise(J.F1((_79, r_723) => Lib.requestAnimationFrame(r_723))));
} } }
_ = J.Set(job_720, N.done, ref S[335], true);
return default(Val);
})));
return job_720;
}));
_ = Lib.addEventListener("error", J.F1((_80, e_793) => J.M(M_ui.ui_15, N.error, ref S[337], ((((("Something went wrong: " + J.S(J.Get(e_793, N.message, ref S[338]))) + "\n") + J.S((J.T(out Val t45, J.Get(e_793, N.filename, ref S[339])) ? t45 : (Val)("")))) + ":") + J.S(J.Get(e_793, N.lineno, ref S[340]))))));
_ = Lib.addEventListener("unhandledrejection", J.F1((_81, e_794) => J.M(M_ui.ui_15, N.error, ref S[341], ("Something went wrong: " + J.S((J.T(out Val t46, (J.T(out Val t47, J.Get(e_794, N.reason, ref S[342])) ? (J.T(out Val t48, J.Get(J.Get(e_794, N.reason, ref S[343]), N.stack, ref S[344])) ? t48 : J.Get(J.Get(e_794, N.reason, ref S[345]), N.message, ref S[346])) : t47)) ? t46 : J.Get(e_794, N.reason, ref S[347])))))));
_ = J.M(Lib.g_document, N.addEventListener, ref S[348], "visibilitychange", J.F0((_82) => { if ((((J.T(J.Get(Lib.g_document, N.hidden, ref S[349])) && J.Eq(J.Get(G_181, N.mode, ref S[350]), (Val)("play"))) && !J.T(J.Get(J.Get(M_ui.ui_15, N.pause, ref S[351]), N.open, ref S[352]))) && !J.T(J.Get(G_181, N.cut, ref S[353])))) { _ = openPause_258(0d);
}
return default(Val);
}));
_ = boot_281();
return default(Val);
}
public static Val patchLitMat_16(double color_282) => M_shaders.patchLit_16((Val)new Three.MeshLambertMaterial(J.O(L22, color_282, true)));
public static string slotKey_151(Val n_283) => ("wispwild-save-v1" + ((J.N(n_283) > 1d) ? string.Concat("-", J.S(n_283)) : ""));
public static Val readSlot_152(Val n_284) { try { Val s_285 = Lib.JSON_parse(J.M(Lib.g_localStorage, N.getItem, ref S[354], slotKey_151(n_284)));
return ((J.T(s_285) && J.T(J.Get(s_285, N.wisps, ref S[355]))) ? s_285 : Val.Null);
} catch (System.Exception e49) { Val e_286 = J.Caught(e49);
return Val.Null;
}
return default(Val);
}
public static Val setupComposer_179() { if ((quality_158 == 0d)) { return default(Val);
}
_ = (composer_174 = (Val)new Three.EffectComposer(renderer_161, Nat_post.makeTarget(renderer_161, ((quality_158 == 2d) ? 4d : 2d))));
_ = J.M(composer_174, N.addPass, ref S[356], (renderPass_177 = (Val)new Three.RenderPass(scene_162, camera_163)));
_ = J.M(composer_174, N.addPass, ref S[357], (finish_178 = J.New(Nat_post.FinishPass_v, camera_163, ((quality_158 == 2d) ? 14d : 8d))));
_ = (bloom_175 = (Val)new Three.UnrealBloomPass((Val)new Three.Vector2(640d, 360d), 0.42d, 0.6d, 1d));
_ = J.M(composer_174, N.addPass, ref S[358], bloom_175);
_ = J.M(composer_174, N.addPass, ref S[359], (Val)new Three.OutputPass());
return default(Val);
}
public static Val resize_180() { Val w_293 = Lib.g_innerWidth;
Val h_294 = Lib.g_innerHeight;
Val base_295 = J.At(J.A(0.8d, 1d, Lib.Min(J.N((J.T(out Val t50, Lib.g_devicePixelRatio) ? t50 : (Val)(1d))), 1.5d)), quality_158);
double pr_296 = (Lib.Min(J.N(base_295), (1260d / J.N(h_294))) * resScale_176);
_ = J.M(renderer_161, N.setPixelRatio, ref S[360], pr_296);
_ = J.M(renderer_161, N.setSize, ref S[361], w_293, h_294, false);
if (J.T(composer_174)) { _ = J.M(composer_174, N.setPixelRatio, ref S[362], pr_296);
_ = J.M(composer_174, N.setSize, ref S[363], w_293, h_294);
}
_ = J.Set(camera_163, N.aspect, ref S[364], (J.N(w_293) / J.N(h_294)));
_ = J.M(camera_163, N.updateProjectionMatrix, ref S[365]);
_ = M_fx.setFxScale_17((J.N(h_294) * pr_296));
return default(Val);
}
public static bool known_184(Val id_345) => (J.T(J.M(M_world.SOLO_64, N.includes, ref S[366], id_345)) ? !!J.T((J.NN(out Val t51, J.Get(J.Get(G_181, N.state, ref S[367]), N.wonders, ref S[368])) ? J.GetK(t51, id_345) : default(Val))) : (!J.T(J.M(M_world.CINDER_ISLES_34, N.includes, ref S[369], id_345)) || !!J.T((J.NN(out Val t52, J.Get(J.Get(G_181, N.state, ref S[370]), N.wonders, ref S[371])) ? J.Get(t52, N.cinder, ref S[372]) : default(Val)))));
public static Val sum_185(Val a_346) => J.M(a_346, N.reduce, ref S[373], J.F2((_90, x_347, y_348) => J.Add(x_347, y_348)), 0d);
public static Val freshState_186() { return J.O(L23, J.A(), Val.Null, Val.Null, J.A(0d, 0d, 0d), J.A(0d, 0d, 0d), J.A(0d, 0d, 0d), J.A(0d, 0d, 0d), false, false, false, false, false, (Val)J.O0(), 0d, (Val)J.O0(), (Val)J.O0(), (Val)J.O0(), (Val)J.O0(), (Val)J.O0(), false, false, 0d, (Val)J.O0(), 3d, (Val)J.O0(), (Val)J.O0(), "home");
}
public static Val queueSave_188() { _ = (saveT_187 = 1.5d);
return default(Val);
}
public static Val save_189() { try { _ = J.M(Lib.g_localStorage, N.setItem, ref S[374], SAVE_KEY_155, Lib.JSON_stringify(J.Get(G_181, N.state, ref S[375])));
} catch (System.Exception e53) { Val e_353 = J.Caught(e53);
}
return default(Val);
}
public static Val load_190() { try { Val s_354 = Lib.JSON_parse(J.M(Lib.g_localStorage, N.getItem, ref S[376], SAVE_KEY_155));
if ((J.T(s_354) && J.T(J.Get(s_354, N.wisps, ref S[377])))) { _ = Lib.Object_assign(J.Get(G_181, N.state, ref S[378]), s_354);
}
} catch (System.Exception e54) { Val e_355 = J.Caught(e54);
}
return default(Val);
}
public static Val updateCamera_194(double dt_356, bool snap_357) { Val pl_358 = J.Get(G_181, N.player, ref S[379]);
Val t55 = M_input.consumeMouse_7();
Val mdx_359 = J.At(t55, 0d);
Val mdy_360 = J.At(t55, 1d);
if ((!J.T(J.Get(G_181, N.cut, ref S[380])) && J.Eq(J.Get(G_181, N.mode, ref S[381]), (Val)("play")))) { double lx_373 = J.Gn(M_input.input_9, N.lookX, ref S[382]);
double ly_374 = J.Gn(M_input.input_9, N.lookY, ref S[383]);
_ = J.Set(cam_191, N.yaw, ref S[385], (J.Gn(cam_191, N.yaw, ref S[384]) - (((lx_373 * 2.9d) * dt_356) + (J.N(mdx_359) * 0.0026d))));
_ = J.Set(cam_191, N.pitch, ref S[387], (J.Gn(cam_191, N.pitch, ref S[386]) + (((ly_374 * 1.9d) * dt_356) + (J.N(mdy_360) * 0.002d))));
_ = J.Set(cam_191, N.idle, ref S[389], ((((J.T(lx_373) || J.T(ly_374)) || J.T(mdx_359)) || J.T(mdy_360)) ? (Val)(0d) : J.Add(J.Get(cam_191, N.idle, ref S[388]), (Val)(dt_356))));
double sp_375 = Lib.Hypot(J.Xn(J.Get(pl_358, N.vel, ref S[390]), ref S[391]), J.Zn(J.Get(pl_358, N.vel, ref S[392]), ref S[393]));
if ((((J.N(J.Get(cam_191, N.idle, ref S[395])) > 1.1d) && (sp_375 > 2d)) && J.T(J.Get(M_input.input_9, N.usingPad, ref S[396])))) { double d_376 = ((J.Gn(pl_358, N.yaw, ref S[397]) - Math.PI) - J.Gn(cam_191, N.yaw, ref S[398]));
_ = (d_376 = Lib.Atan2(Lib.Sin(d_376), Lib.Cos(d_376)));
if ((Math.Abs(d_376) < 2.3d)) { _ = J.Set(cam_191, N.yaw, ref S[400], (J.Gn(cam_191, N.yaw, ref S[399]) + (d_376 * Lib.Min(1d, (dt_356 * 0.9d)))));
}
}
_ = J.Set(cam_191, N.pitch, ref S[402], Lib.Min(1.15d, Lib.Max((-0.85d), J.Gn(cam_191, N.pitch, ref S[401]))));
}
double wantDist_361 = (J.T(J.Get(G_181, N.cut, ref S[403])) ? 20d : (J.T((J.NN(out Val t56, J.Get(G_181, N.ray, ref S[404])) ? J.Get(t56, N.riding, ref S[405]) : default(Val))) ? 13d : (J.T(J.Get(pl_358, N.gliding, ref S[406])) ? 10.5d : 8d)));
_ = J.Set(cam_191, N.distNow, ref S[409], (J.Gn(cam_191, N.distNow, ref S[407]) + ((wantDist_361 - J.Gn(cam_191, N.distNow, ref S[408])) * Lib.Min(1d, (dt_356 * 2d)))));
double tx_362 = J.Xn(J.Get(pl_358, N.pos, ref S[410]), ref S[411]);
double ty_363 = (J.Yn(J.Get(pl_358, N.pos, ref S[412]), ref S[413]) + 1.7d);
double tz_364 = J.Zn(J.Get(pl_358, N.pos, ref S[414]), ref S[415]);
if (snap_357) { _ = J.M(J.Get(cam_191, N.target, ref S[416]), N.set, ref S[417], tx_362, ty_363, tz_364);
} else { double k_377 = Lib.Min(1d, (dt_356 * 12d));
_ = J.Set(J.Tmp(out Val t57, J.Get(cam_191, N.target, ref S[418])), N.x, ref S[422], (J.Xn(t57, ref S[419]) + ((tx_362 - J.Xn(J.Get(cam_191, N.target, ref S[420]), ref S[421])) * k_377)));
_ = J.Set(J.Tmp(out Val t58, J.Get(cam_191, N.target, ref S[423])), N.z, ref S[427], (J.Zn(t58, ref S[424]) + ((tz_364 - J.Zn(J.Get(cam_191, N.target, ref S[425]), ref S[426])) * k_377)));
_ = J.Set(J.Tmp(out Val t59, J.Get(cam_191, N.target, ref S[428])), N.y, ref S[432], (J.Yn(t59, ref S[429]) + ((ty_363 - J.Yn(J.Get(cam_191, N.target, ref S[430]), ref S[431])) * Lib.Min(1d, (dt_356 * 7d)))));
}
double cp_365 = Lib.Cos(J.Gn(cam_191, N.pitch, ref S[433]));
double up_366 = (Lib.Max(0d, (-J.Gn(cam_191, N.pitch, ref S[434]))) / 0.85d);
double dist_367 = (J.Gn(cam_191, N.distNow, ref S[435]) * (1d - (0.42d * up_366)));
double hx_368 = (Lib.Sin(J.Gn(cam_191, N.yaw, ref S[436])) * cp_365);
double hy_369 = Lib.Sin(J.Gn(cam_191, N.pitch, ref S[437]));
double hz_370 = (Lib.Cos(J.Gn(cam_191, N.yaw, ref S[438])) * cp_365);
double lift_371 = 0d;
{ double d_378 = 2.5d;
for (; (d_378 <= dist_367); _ = (d_378 += 0.75d)) { { double x_379 = (J.Xn(J.Get(cam_191, N.target, ref S[439]), ref S[440]) + (hx_368 * d_378));
double y_380 = (J.Yn(J.Get(cam_191, N.target, ref S[441]), ref S[442]) + (hy_369 * d_378));
double z_381 = (J.Zn(J.Get(cam_191, N.target, ref S[443]), ref S[444]) + (hz_370 * d_378));
Val hit_382 = Val.Null;
{ Arr t60 = J.It(M_world.colliders_141); for (int it60 = 0; it60 < t60.n; it60++) { Val c_383 = t60.a[it60];
{ double r_384 = ((J.NN(out Val t61, J.Get(c_383, N.cr, ref S[445])) ? J.N(t61) : J.Gn(c_383, N.r, ref S[446])) + 0.2d);
if ((((y_380 < J.N((J.NN(out Val t63, J.Get(c_383, N.ctop, ref S[449])) ? t63 : J.Get(c_383, N.top, ref S[450])))) && ((Math.Pow((x_379 - J.Xn(c_383, ref S[453])), 2d) + Math.Pow((z_381 - J.Zn(c_383, ref S[454])), 2d)) < (r_384 * r_384))) && ((Math.Pow((J.Xn(J.Get(pl_358, N.pos, ref S[461]), ref S[462]) - J.Xn(c_383, ref S[463])), 2d) + Math.Pow((J.Zn(J.Get(pl_358, N.pos, ref S[464]), ref S[465]) - J.Zn(c_383, ref S[466])), 2d)) > Math.Pow((r_384 + 1d), 2d)))) { _ = (hit_382 = c_383);
break;
}
} } }
if (J.T(hit_382)) { _ = (dist_367 = Lib.Max(CAM_MIN_193, (d_378 - 0.9d)));
if (((d_378 - 0.9d) < CAM_MIN_193)) { _ = (lift_371 = Lib.Min(5d, Lib.Max(0d, ((J.N((J.NN(out Val t64, J.Get(hit_382, N.ctop, ref S[467])) ? t64 : J.Get(hit_382, N.top, ref S[468]))) - y_380) + 0.6d))));
}
break;
}
} } }
_ = J.Set(cam_191, N.clip, ref S[470], Lib.Min(dist_367, ((J.NN(out Val t65, J.Get(cam_191, N.clip, ref S[469])) ? J.N(t65) : dist_367) + (dt_356 * 5d))));
_ = (dist_367 = J.Gn(cam_191, N.clip, ref S[471]));
_ = J.Set(cam_191, N.lift, ref S[474], J.Add((J.NN(out Val t66, J.Get(cam_191, N.lift, ref S[472])) ? t66 : (Val)(0d)), (Val)(((lift_371 - J.N((J.NN(out Val t67, J.Get(cam_191, N.lift, ref S[473])) ? t67 : (Val)(0d)))) * Lib.Min(1d, (dt_356 * 4d))))));
_ = J.M(camPos_192, N.set, ref S[475], (J.Xn(J.Get(cam_191, N.target, ref S[476]), ref S[477]) + (hx_368 * dist_367)), J.Add((Val)(((J.Yn(J.Get(cam_191, N.target, ref S[478]), ref S[479]) + (hy_369 * dist_367)) + 0.6d)), J.Get(cam_191, N.lift, ref S[480])), (J.Zn(J.Get(cam_191, N.target, ref S[481]), ref S[482]) + (hz_370 * dist_367)));
_ = J.Set(G_181, N.camPos, ref S[483], camPos_192);
_ = J.Set(G_181, N.camDist, ref S[486], J.M(camPos_192, N.distanceTo, ref S[484], J.Get(cam_191, N.target, ref S[485])));
double gy_372 = M_world.groundAt_132(J.Xn(camPos_192, ref S[487]), J.Zn(camPos_192, ref S[488]), (J.Yn(camPos_192, ref S[489]) + 6d));
if (((gy_372 > (-100000000d)) && (J.Yn(camPos_192, ref S[491]) < (gy_372 + 0.7d)))) { _ = J.Set(camPos_192, N.y, ref S[492], (gy_372 + 0.7d));
}
if ((J.Gn(G_181, N.shakeAmt, ref S[494]) > 0d)) { _ = J.Set(camPos_192, N.x, ref S[497], (J.Xn(camPos_192, ref S[495]) + ((Lib.Random() - 0.5d) * J.Gn(G_181, N.shakeAmt, ref S[496]))));
_ = J.Set(camPos_192, N.y, ref S[500], (J.Yn(camPos_192, ref S[498]) + ((Lib.Random() - 0.5d) * J.Gn(G_181, N.shakeAmt, ref S[499]))));
_ = J.Set(G_181, N.shakeAmt, ref S[502], Lib.Max(0d, (J.Gn(G_181, N.shakeAmt, ref S[501]) - (dt_356 * 1.6d))));
}
_ = J.M(J.Get(camera_163, N.position, ref S[503]), N.copy, ref S[504], camPos_192);
_ = J.M(camera_163, N.lookAt, ref S[505], J.X(J.Get(cam_191, N.target, ref S[506]), ref S[507]), (J.Yn(J.Get(cam_191, N.target, ref S[508]), ref S[509]) + ((up_366 * up_366) * 11d)), J.Z(J.Get(cam_191, N.target, ref S[510]), ref S[511]));
_ = J.M(J.Get(sky_172, N.position, ref S[512]), N.copy, ref S[513], J.Get(camera_163, N.position, ref S[514]));
_ = J.Set(J.Get(cloudSea_173, N.position, ref S[518]), N.x, ref S[519], J.X(J.Get(camera_163, N.position, ref S[516]), ref S[517]));
_ = J.Set(J.Get(cloudSea_173, N.position, ref S[523]), N.z, ref S[524], J.Z(J.Get(camera_163, N.position, ref S[521]), ref S[522]));
if (J.NN(out Val t70, J.Get(G_181, N.backdrop, ref S[525]))) { _ = J.M(t70, N.update, ref S[526], dt_356); }
return default(Val);
}
public static Val respawn_196(bool full_385) { Val pl_386 = J.Get(G_181, N.player, ref S[527]);
if (J.NN(out Val t71, J.Get(G_181, N.ray, ref S[528]))) { _ = J.M(t71, N.drop, ref S[529]); }
_ = J.M(M_ui.ui_15, N.flash, ref S[530], 1d, "#0b0f1a");
if (full_385) { _ = J.Set(pl_386, N.hp, ref S[532], J.Get(pl_386, N.maxHp, ref S[531]));
_ = J.M(J.Get(G_181, N.hush, ref S[533]), N.reset, ref S[534], G_181);
{ Arr t72 = J.It(J.Get(J.Get(G_181, N.guardians, ref S[535]), N.all, ref S[536])); for (int it72 = 0; it72 < t72.n; it72++) { Val g_387 = t72.a[it72];
{ if (J.T(J.Get(g_387, N.awake, ref S[537]))) { _ = J.M(g_387, N.reset, ref S[538]);
}
} } }
{ Arr t73 = J.It(J.Get(G_181, N.gloomlings, ref S[539])); for (int it73 = 0; it73 < t73.n; it73++) { Val g_388 = t73.a[it73];
{ if ((J.T(J.Get(g_388, N.add, ref S[540])) && !J.T(J.Get(g_388, N.dead, ref S[541])))) { _ = J.Set(g_388, N.dead, ref S[542], true);
_ = J.Set(J.Get(g_388, N.obj, ref S[544]), N.visible, ref S[545], false);
}
} } }
_ = J.M(pl_386, N.teleport, ref S[546], J.CS(J.GetK(J.Tmp(out Val t75, SPAWN_195), J.Get(J.Get(G_181, N.state, ref S[547]), N.checkpoint, ref S[548])), t75), Math.PI);
_ = J.M(M_ui.ui_15, N.hint, ref S[549], "The wisps carry you back to safe ground.", 4d);
} else { _ = J.M(pl_386, N.teleport, ref S[550], J.M(J.Get(pl_386, N.lastSafe, ref S[551]), N.clone, ref S[552]));
}
_ = J.Set(pl_386, N.iframes, ref S[553], 1.5d);
_ = updateCamera_194(0d, true);
return default(Val);
}
public static Val slotWisps_197() { Val s_389 = default(Val);
s_389 = J.Get(G_181, N.state, ref S[554]);
if ((J.T(J.Get(s_389, N.slot1, ref S[555])) && !J.T(J.M(J.Get(s_389, N.wisps, ref S[556]), N.includes, ref S[557], J.Get(s_389, N.slot1, ref S[558]))))) { _ = J.Set(s_389, N.slot1, ref S[559], Val.Null);
}
if ((J.T(J.Get(s_389, N.slot2, ref S[560])) && !J.T(J.M(J.Get(s_389, N.wisps, ref S[561]), N.includes, ref S[562], J.Get(s_389, N.slot2, ref S[563]))))) { _ = J.Set(s_389, N.slot2, ref S[564], Val.Null);
}
if (!J.T(J.Get(s_389, N.slot1, ref S[565]))) { _ = J.Set(s_389, N.slot1, ref S[569], (J.T(out Val t76, J.M(J.Get(s_389, N.wisps, ref S[566]), N.find, ref S[567], J.F1((_98, w_390) => (Val)(!J.Eq(w_390, J.Get(s_389, N.slot2, ref S[568])))))) ? t76 : Val.Null));
}
if (!J.T(J.Get(s_389, N.slot2, ref S[570]))) { _ = J.Set(s_389, N.slot2, ref S[574], (J.T(out Val t77, J.M(J.Get(s_389, N.wisps, ref S[571]), N.find, ref S[572], J.F1((_99, w_391) => (Val)(!J.Eq(w_391, J.Get(s_389, N.slot1, ref S[573])))))) ? t77 : Val.Null));
}
_ = J.M(J.Get(s_389, N.wisps, ref S[575]), N.forEach, ref S[576], J.F2((_100, k_392, i_393) => { _ = J.Set(J.GetK(J.Get(G_181, N.wisps, ref S[578]), k_392), N.friend, ref S[579], true);
_ = J.Set(J.GetK(J.Get(G_181, N.wisps, ref S[581]), k_392), N.slot, ref S[582], i_393);
return default(Val);
}));
_ = J.Set(G_181, N.friendCount, ref S[584], J.Len(J.Get(s_389, N.wisps, ref S[583])));
_ = J.Set(J.Get(G_181, N.player, ref S[588]), N.canGlide, ref S[589], J.M(J.Get(s_389, N.wisps, ref S[586]), N.includes, ref S[587], "gale"));
return default(Val);
}
public static Val befriend_199(Val kind_394) { Val s_395 = J.Get(G_181, N.state, ref S[590]);
Val w_396 = J.GetK(J.Get(G_181, N.wisps, ref S[591]), kind_394);
if (J.T(J.M(J.Get(s_395, N.wisps, ref S[592]), N.includes, ref S[593], kind_394))) { return default(Val);
}
_ = J.M(J.Get(s_395, N.wisps, ref S[594]), N.push, ref S[595], kind_394);
_ = slotWisps_197();
_ = M_audio.sfx_20((Val)("wisp"), 1d);
_ = M_input.rumble_8(0.5d, 0.8d, 400d);
_ = J.Set(w_396, N.pulse, ref S[596], 2d);
_ = J.M(J.Get(G_181, N.player, ref S[597]), N.oneShot, ref S[598], "Cheer", 1.2d);
_ = M_fx.burst_22(J.Get(J.Get(w_396, N.obj, ref S[599]), N.position, ref S[600]), J.O(L6, 60d, J.Get(w_396, N.color, ref S[601]), 7d, 1.2d, 0.5d));
Val t81 = J.GetK(WISP_BLURB_198, kind_394);
Val name_397 = J.At(t81, 0d);
Val sub_398 = J.At(t81, 1d);
Val hint_399 = J.At(t81, 2d);
_ = J.M(M_ui.ui_15, N.banner, ref S[602], "a wisp joins you", name_397, sub_398);
_ = J.M(M_ui.ui_15, N.hint, ref S[603], hint_399, 12d);
if (J.Eq(kind_394, (Val)("ember"))) { _ = J.M(M_ui.ui_15, N.objective, ref S[604], "Cross the bridge and light the cold braziers of Emberfall", 12d);
}
if (J.Eq(kind_394, (Val)("tide"))) { _ = J.M(M_ui.ui_15, N.objective, ref S[605], "Wake the three springs of Mistmere &nbsp; 0 / 3", 12d);
}
_ = save_189();
return default(Val);
}
public static Val keeperLines_200() { Val s_400 = default(Val);
s_400 = J.Get(G_181, N.state, ref S[606]);
Val n_401 = J.M(J.Get(s_400, N.braziers, ref S[607]), N.reduce, ref S[608], J.F2((_103, a_402, c_403) => J.Add(a_402, c_403)), 0d);
if (!J.T(J.Len(J.Get(s_400, N.wisps, ref S[609])))) { return J.A(J.A("You are awake. After all these years. I had stopped saying good morning to you.", "You came about my roof, the night the light went out. You fell asleep standing up, and nothing would wake you. I kept a blanket on you.", "My lantern burned that whole time. Last night it went out as well. And this morning, here you are.", "Orrin, my oldest friend, had sailed off to ask the sun what was wrong. The ship came home alone. I would like to know why.", "There is one small light left, over by my tent. It lets nobody near it. But it has been watching you."));
}
if (((J.N(J.Get(s_400, N.motes, ref S[611])) >= 25d) && !J.T(J.Get(s_400, N.lighthouse, ref S[612])))) { return J.A(J.A("You are carrying a pocketful of light. Twenty-five motes would be enough to wake my lantern.", "Hold still. This will only tingle a little."), relight_210_v);
}
if (((J.Gn(s_400, N.sparkTier, ref S[614]) < J.Len(SPARK_REWARDS_209)) && (J.Len(Lib.Object_keys(J.Get(s_400, N.sparks, ref S[617]))) >= J.N(J.At(J.GetK(SPARK_REWARDS_209, J.Get(s_400, N.sparkTier, ref S[618])), 0d))))) { Val r_404 = default(Val);
r_404 = J.GetK(SPARK_REWARDS_209, J.Get(s_400, N.sparkTier, ref S[619]));
return J.A(J.A(J.At(r_404, 1d), string.Concat("They brought you something. ", J.S(J.At(r_404, 2d)), ".")), J.F0((_104) => { _ = (J.N(J.Set(s_400, N.sparkTier, ref S[621], J.Gn(s_400, N.sparkTier, ref S[620]) + 1d)) - 1d);
_ = J.CS(J.GetK(J.Tmp(out Val t82, r_404), 3d), t82, s_400);
_ = applyUpgrades_202();
_ = M_audio.sfx_20((Val)("wisp"), 1d);
_ = J.M(M_ui.ui_15, N.banner, ref S[622], "the sparklings thank you", J.At(J.M(J.At(r_404, 2d), N.split, ref S[623], ":"), 0d), (J.T(out Val t83, J.At(J.M(J.At(r_404, 2d), N.split, ref S[624], ":"), 1d)) ? t83 : (Val)("")));
_ = save_189();
return default(Val);
}));
}
if ((J.T((J.NN(out Val t84, J.Get(s_400, N.wonders, ref S[625])) ? J.Get(t84, N.cinder, ref S[626]) : default(Val))) && !J.T(J.Get(s_400, N.ship, ref S[627])))) { return J.A(J.A("You saw it through the old telescope? A world of fire, hanging in our sky. Orrin always swore it was real.", "You had better see something. Off the west cliff, under the tarpaulin. That is Orrin's ship, the Wayfarer.", "It came home by itself, that same night. Nobody at the helm, and the kettle still warm.", "It knows the way Orrin went. I never had the nerve to ask it."), J.F0((_105) => { _ = J.Set(s_400, N.ship, ref S[628], 1d);
_ = J.M(J.Get(G_181, N.voyage, ref S[629]), N.reveal, ref S[630], false);
_ = save_189();
return default(Val);
}));
}
if (J.T(J.M(J.Get(G_181, N.story, ref S[631]), N.ready, ref S[632]))) { return Val.Null;
}
if (J.T(J.Get(s_400, N.sunEnd, ref S[633]))) { return J.A(J.A("Good morning.", "I say it to everybody now. I say it to the lamp.", "The roof still leaks, by the way. Whenever you have a minute. No hurry."));
}
if (J.T(J.M(J.Get(G_181, N.story, ref S[634]), N.gateOpen, ref S[635]))) { return J.A((J.Ge(J.M(J.Get(G_181, N.missions, ref S[640]), N.count, ref S[641]), J.Get(J.Get(G_181, N.missions, ref S[642]), N.gate, ref S[643])) ? J.A("The gate will open for you now. It is the bright one in the middle of the map. You cannot miss it.", "It will ask you for what you are carrying, and it will be polite. Remember what Orrin wrote.") : J.A(string.Concat(new string[] { "The sun's gate wants ", J.S(J.Get(J.Get(G_181, N.missions, ref S[644]), N.gate, ref S[645])), " shards. You have ", J.S(J.M(J.Get(G_181, N.missions, ref S[646]), N.count, ref S[647])), "." }), "Anywhere you have woken will have some lying about. People will hand them over if you help them. They are only waiting for somebody to ask.")));
}
if ((J.T(J.Get(s_400, N.heart3, ref S[648])) && (J.Gn(J.Get(J.Get(G_181, N.story, ref S[652]), N.S, ref S[653]), N.told, ref S[654]) >= 1d))) { return J.A(J.At(J.O(L24, (J.T((J.NN(out Val t85, J.Get(s_400, N.wonders, ref S[655])) ? J.Get(t85, N.cinder, ref S[656]) : default(Val))) ? J.A("Orrin kept a log. If there are pages of it about, they will be near the heartstones. That is where anybody goes to get warm.", "I am not worried. I am only standing out here because I like the air.") : J.A("Orrin used to say the old telescope on Duskmoor could see past our sky, when all five of its star stones burn.", "I never believed it. But then I never believed in dawn either.")), J.A("Three worlds would be enough to go on, I think. Go where you like the look of.", "If you find more pages, bring them home. I know Orrin's hand. Even scorched."), J.A("I keep hearing it. \"Thank you for gathering it.\" As if you had picked up its shopping.", "It has a voice, so it was somebody. Find out who."), J.A("When it is quiet you can hear them hum, those shards of yours. I put my hand on your pack while you were asleep. Sorry.", "I could see how a person might want to keep that.")), Lib.Min(4d, J.Gn(J.Get(J.Get(G_181, N.story, ref S[657]), N.S, ref S[658]), N.told, ref S[659]))));
}
if (J.T(J.Get(s_400, N.heart5, ref S[660]))) { return J.A(J.A("Four isles awake. Even the moor. I can hardly believe it.", "The lantern has found the last isle. Hushpeak. Whatever swallowed the light is sitting at the top of it.", "The ferry stone knows the way now. Take every wisp you have. And visit Pip first."));
}
if (J.T(J.Get(s_400, N.heart4, ref S[661]))) { return J.A(J.A("Listen. You can hear the chimes of Galecrest from here now.", "The lantern has found Duskmoor, to the south. The dark is thickest there. Even your wisps will struggle to push it back.", "There are old lanterns along its paths. They do not burn for long. Move from light to light, and do not linger in the dark."));
}
if (J.T(J.Get(s_400, N.heart2, ref S[662]))) { return J.A(J.A("Two isles awake, and the lake is full again. You can hear it from here.", "The lantern has found another, far to the west. Galecrest. Its chimes used to ring all day.", "They answer to wind, not fire. And the air there rises in great columns: step in, and hold on to your glide."));
}
if ((J.T(J.Get(s_400, N.heart, ref S[663])) && J.T(J.Get(s_400, N.lighthouse, ref S[664])))) { return J.A(J.A("The lantern has found something. Look east: its beam has stopped on another isle.", "Mistmere. It was all water once. Now its lake is dry and its springs are silent.", "The old ferry stone at the east jetty is awake again. It will carry you there."));
}
if (J.T(J.Get(s_400, N.heart, ref S[665]))) { return J.A(J.A((J.T(J.Get(s_400, N.lighthouse, ref S[666])) ? "Look at it. Colour, all the way to the edge. I had forgotten the grass was green." : "You woke Emberfall! Bring me twenty-five motes and I will wake the lantern too."), "There are more isles out there in the dark. When the lantern is strong enough, it will show us the way to the next one."));
}
if (J.Eq(n_401, (Val)(0d))) { return J.A(J.A("It chose you! An ember wisp. Ask it for fire and it will give it.", "Cross the bridge to Emberfall. Three braziers once fed the heartstone of the isle. Light them again.", "Mind the gloomlings. They hate the light. Use that."));
}
return J.A(J.A(string.Concat(J.S(n_401), " of three braziers lit. I can see the glow from here."), ((J.Len(J.Get(s_400, N.wisps, ref S[668])) < 2d) ? "They say a wind wisp nests on the tall hill in the west. You will want it to reach the far perch." : "Two wisps together can do things neither can alone. Try them in pairs."), (J.T(J.Get(s_400, N.lighthouse, ref S[669])) ? "The lantern is with you." : "If you find loose motes of light, bring me twenty-five. My lantern has been dark too long.")));
}
public static Val applyUpgrades_202() { Val u_405 = J.Get(J.Get(G_181, N.state, ref S[670]), N.up, ref S[671]);
_ = J.Set(G_181, N.magnet, ref S[673], (J.T(J.Get(u_405, N.magnet, ref S[672])) ? 9.5d : 4.6d));
_ = J.Set(G_181, N.cdRate, ref S[675], (J.T(J.Get(u_405, N.swift, ref S[674])) ? 1.4d : 1d));
_ = J.Set(G_181, N.comboRate, ref S[677], (J.T(J.Get(u_405, N.bond, ref S[676])) ? 1.7d : 1d));
_ = J.Set(J.Get(G_181, N.player, ref S[680]), N.canDouble, ref S[681], !!J.T(J.Get(u_405, N.feather, ref S[679])));
_ = J.Set(J.Get(G_181, N.player, ref S[684]), N.airJumps, ref S[685], (J.T(J.Get(u_405, N.feather, ref S[683])) ? 1d : 0d));
if (J.T(J.Get(G_181, N.home, ref S[686]))) { _ = J.M(J.Get(G_181, N.home, ref S[687]), N.apply, ref S[688]);
}
if (J.NN(out Val t88, J.Get(G_181, N.charms, ref S[689]))) { _ = J.M(t88, N.apply, ref S[690]); }
return default(Val);
}
public static Val openShop_203() { Val s_406 = default(Val);
s_406 = J.Get(G_181, N.state, ref S[691]);
_ = J.M(M_ui.ui_15, N.openPause, ref S[692], J.M(J.M(UPGRADES_201, N.map, ref S[693], J.F1((_108, u_407) => J.O(L25, J.F0((_109) => (Val)((J.T(J.GetK(J.Get(s_406, N.up, ref S[694]), J.Get(u_407, N.id, ref S[695]))) ? string.Concat(J.S(J.Get(u_407, N.name, ref S[696])), " &nbsp;&middot;&nbsp; yours") : string.Concat(new string[] { J.S(J.Get(u_407, N.name, ref S[697])), ": ", J.S(J.Get(u_407, N.desc, ref S[698])), " &nbsp;&middot;&nbsp; ", J.S(J.Get(u_407, N.cost, ref S[699])), " motes" })))), J.F0((_110) => { if (J.T(J.GetK(J.Get(s_406, N.up, ref S[700]), J.Get(u_407, N.id, ref S[701])))) { return default(Val);
}
if ((J.N(J.Get(s_406, N.motes, ref S[704])) < J.Gn(u_407, N.cost, ref S[705]))) { _ = M_audio.sfx_20((Val)("clang"), 1d);
_ = J.M(M_ui.ui_15, N.hint, ref S[706], string.Concat("You need ", J.S((J.Gn(u_407, N.cost, ref S[707]) - J.N(J.Get(s_406, N.motes, ref S[708])))), " more motes for that."), 4d);
return default(Val);
}
_ = J.Set(s_406, N.motes, ref S[711], (J.N(J.Get(s_406, N.motes, ref S[709])) - J.Gn(u_407, N.cost, ref S[710])));
_ = J.SetK(J.Get(s_406, N.up, ref S[714]), J.Get(u_407, N.id, ref S[713]), 1d);
_ = J.M(M_ui.ui_15, N.motes, ref S[715], J.Get(s_406, N.motes, ref S[716]));
_ = M_audio.sfx_20((Val)("buy"), 1d);
_ = M_input.rumble_8(0.4d, 0.6d, 200d);
if (J.Eq(J.Get(u_407, N.id, ref S[717]), (Val)("heart"))) { _ = J.Set(s_406, N.maxHp, ref S[719], (J.Gn(s_406, N.maxHp, ref S[718]) + 1d));
_ = J.Set(J.Get(G_181, N.player, ref S[722]), N.maxHp, ref S[723], J.Get(s_406, N.maxHp, ref S[721]));
_ = J.Set(J.Get(G_181, N.player, ref S[726]), N.hp, ref S[727], J.Get(s_406, N.maxHp, ref S[725]));
}
_ = applyUpgrades_202();
_ = save_189();
return default(Val);
})))), N.concat, ref S[728], J.A(J.O(L25, J.F0((_111) => (Val)(string.Concat("Leave &nbsp;&middot;&nbsp; you have ", J.S(J.Get(s_406, N.motes, ref S[729])), " motes"))), J.F0((_112) => J.M(M_ui.ui_15, N.closePause, ref S[730]))))), "Pip's workshop", false);
return default(Val);
}
public static Val growHome_204(bool announce_408) { Val s_409 = J.Get(G_181, N.state, ref S[731]);
Val A_410 = J.Get(G_181, N.assets, ref S[732]);
if ((J.T(J.Get(s_409, N.heart, ref S[733])) && !J.T(J.Get(G_181, N.pip, ref S[734])))) { _ = J.Set(G_181, N.pip, ref S[735], J.New((Val)M_entities.Keeper_89, "pip", M_world.P_134((Val)("home"), 8.5d, 11d, 0d), scene_162));
_ = J.Set(J.Get(J.Get(J.Get(G_181, N.pip, ref S[739]), N.model, ref S[740]), N.rotation, ref S[741]), N.y, ref S[742], (-2.4d));
_ = M_world.placeProp_155(scene_162, J.Get(A_410, N.tent, ref S[743]), "home", 11d, 13.2d, 4.6d, 2.3d, 1.7d);
_ = M_world.placeProp_155(scene_162, J.Get(A_410, N.crate_A_big, ref S[744]), "home", 6.6d, 13d, 4.6d, 0.5d, 0.9d);
_ = M_world.placeProp_155(scene_162, J.Get(A_410, N.barrel, ref S[745]), "home", 11.4d, 9.6d, 4.6d, 0d, 0.7d);
if (announce_408) { _ = M_fx.burst_22(J.M(J.M(J.Get(J.Get(G_181, N.pip, ref S[746]), N.pos, ref S[747]), N.clone, ref S[748]), N.setY, ref S[749], (J.Yn(J.Get(J.Get(G_181, N.pip, ref S[750]), N.pos, ref S[751]), ref S[752]) + 1d)), J.O(L6, 40d, 16767370d, 5d, 1d, 0.5d));
}
}
if ((J.T(J.Get(s_409, N.heart2, ref S[753])) && !J.T(J.Get(G_181, N.cottage, ref S[754])))) { _ = J.Set(G_181, N.cottage, ref S[756], M_world.placeProp_155(scene_162, J.Get(A_410, N.building_home_B_blue, ref S[755]), "home", (-9.5d), 12.5d, 6.4d, 0.9d, 3d));
_ = M_world.placeProp_155(scene_162, J.Get(A_410, N.building_well_blue, ref S[757]), "home", (-3d), 14d, 4.6d, 0d, 1.3d);
_ = M_world.placeProp_155(scene_162, J.Get(A_410, N.flag_blue, ref S[758]), "home", (-13d), 8.5d, 5d, 1d, 0d);
}
return default(Val);
}
public static Val solarDone_206() { return J.M(WORLD_HEARTS_205, N.every, ref S[759], J.F1((_115, k_411) => J.GetK(J.Get(G_181, N.state, ref S[760]), k_411)));
}
public static Val solarFinale_207() { Val s_412 = J.Get(G_181, N.state, ref S[761]);
bool first_413 = !J.T(J.Get(s_412, N.solar, ref S[762]));
_ = J.Set(s_412, N.solar, ref S[763], 1d);
if (first_413) { _ = J.Set(s_412, N.maxHp, ref S[765], (J.Gn(s_412, N.maxHp, ref S[764]) + 1d));
_ = J.Set(J.Get(G_181, N.player, ref S[768]), N.maxHp, ref S[769], J.Get(s_412, N.maxHp, ref S[767]));
_ = J.Set(J.Get(G_181, N.player, ref S[772]), N.hp, ref S[773], J.Get(s_412, N.maxHp, ref S[771]));
_ = J.M(G_181, N.addMotes, ref S[774], 100d);
}
_ = J.M(M_ui.ui_15, N.banner, ref S[775], "your shards are humming", "Five worlds awake", (first_413 ? "One more heart, and 100 motes" : ""));
_ = M_audio.sfx_20((Val)("heart"), 1d);
_ = M_audio.sfx_20((Val)("chime"), 1d);
_ = M_input.rumble_8(1d, 1d, 900d);
_ = J.M(G_181, N.shake, ref S[776], 0.6d);
_ = M_fx.burst_22(J.M(J.M(J.Get(J.Get(G_181, N.player, ref S[777]), N.pos, ref S[778]), N.clone, ref S[779]), N.setY, ref S[780], (J.Yn(J.Get(J.Get(G_181, N.player, ref S[781]), N.pos, ref S[782]), ref S[783]) + 2d)), J.O(L26, 160d, 16771232d, 12d, 2.2d, 0.8d, 6d));
_ = J.M(M_ui.ui_15, N.objective, ref S[784], "Sail home and talk to Sable", 14d);
_ = save_189();
return default(Val);
}
public static Val hushGoes_208() { _ = J.M(M_ui.ui_15, N.say, ref S[785], "What is left of the Hush", J.A("I was only told to keep it safe.", "Now it is all over the place. It will get used up.", "I am a hand. It will want to know what happened to its hand."), J.F0((_118) => J.M(M_ui.ui_15, N.objective, ref S[786], "Ride the ferry stone home and tell Sable", 14d)));
return default(Val);
}
public static Val relight_210() { Val s_418 = J.Get(G_181, N.state, ref S[787]);
_ = J.Set(s_418, N.motes, ref S[789], (J.N(J.Get(s_418, N.motes, ref S[788])) - 25d));
_ = J.Set(s_418, N.lighthouse, ref S[790], true);
_ = J.Set(s_418, N.maxHp, ref S[792], (J.Gn(s_418, N.maxHp, ref S[791]) + 1d));
_ = J.Set(J.Get(G_181, N.player, ref S[795]), N.maxHp, ref S[796], J.Get(s_418, N.maxHp, ref S[794]));
_ = J.Set(J.Get(G_181, N.player, ref S[799]), N.hp, ref S[800], J.Get(s_418, N.maxHp, ref S[798]));
_ = J.M(M_ui.ui_15, N.motes, ref S[801], J.Get(s_418, N.motes, ref S[802]));
_ = applyLighthouse_211(false);
_ = M_audio.sfx_20((Val)("brazier"), 1d);
_ = M_audio.sfx_20((Val)("wisp"), 1d);
_ = M_input.rumble_8(0.8d, 0.8d, 500d);
_ = J.M(M_ui.ui_15, N.flash, ref S[803], 0.5d, "#ffe9b0");
_ = J.M(M_ui.ui_15, N.banner, ref S[804], "the lantern burns again", "Lantern Rest", "You feel stronger: one more heart");
_ = save_189();
return default(Val);
}
public static Val applyLighthouse_211(bool instant_419) { _ = J.M(J.Get(J.Get(M_world.world_156, N.lampMat, ref S[805]), N.color, ref S[806]), N.set, ref S[807], 16771496d);
_ = J.Set(J.Get(M_world.world_156, N.beams, ref S[809]), N.visible, ref S[810], true);
_ = J.Set(G_181, N.lhGrow, ref S[811], (instant_419 ? 1d : 0d));
if (!J.T(J.Get(G_181, N.lampGlow, ref S[812]))) { _ = J.Set(G_181, N.lampGlow, ref S[813], M_fx.glowSprite_24((Val)(16767370d), 16d, 0.9d));
_ = J.M(J.Get(J.Get(G_181, N.lampGlow, ref S[814]), N.position, ref S[815]), N.set, ref S[816], 0d, 15.9d, 0d);
_ = J.M(J.Get(M_world.world_156, N.lighthouse, ref S[817]), N.add, ref S[818], J.Get(G_181, N.lampGlow, ref S[819]));
}
return default(Val);
}
public static Val wakeHeart_212(Val p121_0) { Val isle_420 = J.Def(p121_0) ? p121_0 : (Val)("main");
_ = J.Set(G_181, N.cut, ref S[821], J.O(L27, 0d, 0d, isle_420, J.GetK(J.Get(G_181, N.heartOf, ref S[820]), isle_420)));
_ = J.Set(J.Get(G_181, N.player, ref S[823]), N.frozen, ref S[824], true);
_ = J.M(J.Get(J.Get(G_181, N.player, ref S[825]), N.vel, ref S[826]), N.set, ref S[827], 0d, 0d, 0d);
_ = J.M(M_ui.ui_15, N.prompt, ref S[828], Val.Null);
_ = M_audio.sfx_20((Val)("combo"), 1d);
return default(Val);
}
public static Val updateCutscene_214(double dt_423) { Val c_424 = J.Get(G_181, N.cut, ref S[829]);
Val h_425 = J.Get(c_424, N.h, ref S[830]);
bool main_426 = J.Eq(J.Get(c_424, N.isle, ref S[831]), (Val)("main"));
bool dawn_427 = J.Eq(J.Get(c_424, N.isle, ref S[832]), (Val)("hush"));
_ = J.Set(c_424, N.t, ref S[834], J.Add(J.Get(c_424, N.t, ref S[833]), (Val)(dt_423)));
_ = J.Set(cam_191, N.yaw, ref S[836], (J.Gn(cam_191, N.yaw, ref S[835]) + (dt_423 * 0.22d)));
_ = J.Set(cam_191, N.pitch, ref S[839], (J.Gn(cam_191, N.pitch, ref S[837]) + ((0.42d - J.Gn(cam_191, N.pitch, ref S[838])) * dt_423)));
if ((J.Eq(J.Get(c_424, N.stage, ref S[840]), (Val)(0d)) && (J.N(J.Get(c_424, N.t, ref S[842])) > 1.3d))) { _ = J.Set(c_424, N.stage, ref S[843], 1d);
_ = J.Set(h_425, N.awake, ref S[844], true);
_ = J.SetK(J.Get(G_181, N.state, ref S[848]), J.Get(J.GetK(ISLE_182, J.Get(c_424, N.isle, ref S[846])), N.flag, ref S[847]), true);
_ = M_audio.sfx_20((Val)("heart"), 1d);
_ = J.M(M_ui.ui_15, N.flash, ref S[849], 0.9d, "#fff3d0");
_ = M_input.rumble_8(1d, 1d, 900d);
_ = J.M(G_181, N.shake, ref S[850], 0.8d);
_ = M_fx.burst_22(J.M(J.M(J.Get(h_425, N.pos, ref S[851]), N.clone, ref S[852]), N.setY, ref S[853], (J.Yn(J.Get(h_425, N.pos, ref S[854]), ref S[855]) + 5d)), J.O(L6, 140d, 16765562d, 16d, 1.8d, 0.8d));
_ = J.M(J.Get(G_181, N.player, ref S[856]), N.oneShot, ref S[857], "Cheer", 3d);
}
if ((J.N(J.Get(c_424, N.stage, ref S[859])) >= 1d)) { double t_428 = Lib.Min(1d, ((J.N(J.Get(c_424, N.t, ref S[860])) - 1.3d) / 6d));
_ = J.Set(h_425, N.wave, ref S[862], (J.N(J.GetK(WAVE_213, J.Get(c_424, N.isle, ref S[861]))) * (1d - ((1d - t_428) * (1d - t_428)))));
{ Arr t100 = J.It(J.Get(G_181, N.gloomlings, ref S[863])); for (int it100 = 0; it100 < t100.n; it100++) { Val g_429 = t100.a[it100];
{ if ((((!J.T(J.Get(g_429, N.dead, ref S[864])) && !J.T(J.Get(g_429, N.chief, ref S[865]))) && J.Eq(J.Get(g_429, N.isle, ref S[866]), J.Get(c_424, N.isle, ref S[867]))) && (dawn_427 || (J.N(J.M(J.Get(g_429, N.pos, ref S[872]), N.distanceTo, ref S[873], J.Get(h_425, N.pos, ref S[874]))) < J.N(J.Get(h_425, N.wave, ref S[875])))))) { _ = J.M(g_429, N.die, ref S[876], G_181, true);
}
} } }
if (dawn_427) { _ = J.Set(J.Get(M_shaders.U_3, N.uGlobal, ref S[878]), N.value, ref S[879], ((t_428 * t_428) * (3d - (2d * t_428))));
}
}
if ((J.Eq(J.Get(c_424, N.stage, ref S[880]), (Val)(1d)) && (J.N(J.Get(c_424, N.t, ref S[882])) > 2.6d))) { _ = J.Set(c_424, N.stage, ref S[883], 2d);
if (dawn_427) { _ = J.M(M_ui.ui_15, N.banner, ref S[884], "the light is back", "Dawn", "Every isle is awake");
} else { _ = J.M(M_ui.ui_15, N.banner, ref S[885], "the isle of", J.Get(J.GetK(ISLE_182, J.Get(c_424, N.isle, ref S[886])), N.name, ref S[887]), "is awake");
}
}
if ((J.Eq(J.Get(c_424, N.stage, ref S[888]), (Val)(2d)) && (J.N(J.Get(c_424, N.t, ref S[890])) > 8.5d))) { _ = J.Set(G_181, N.cut, ref S[891], Val.Null);
_ = J.Set(J.Get(G_181, N.player, ref S[893]), N.frozen, ref S[894], false);
_ = J.Set(h_425, N.wave, ref S[896], J.GetK(WAVE_213, J.Get(c_424, N.isle, ref S[895])));
if (main_426) { _ = J.M(M_ui.ui_15, N.objective, ref S[897], "Emberfall is awake. Another isle is waiting in the dark.", 14d);
_ = J.M(M_ui.ui_15, N.hint, ref S[898], ((J.T(J.Get(J.Get(G_181, N.state, ref S[899]), N.lighthouse, ref S[900])) ? "The lantern has found another isle. Talk to Sable at Lantern Rest." : "Bring Sable twenty-five motes to wake the lantern. It will show the way to the next isle.") + " A tinker has set up shop there too."), 12d);
}
_ = growHome_204(true);
_ = M_levels.showLevel_12(G_181, J.Get(G_181, N.level, ref S[901]));
if (J.T(J.M(M_world.CINDER_ISLES_34, N.includes, ref S[902], J.Get(c_424, N.isle, ref S[903])))) { Val left_430 = J.M(J.M(M_world.CINDER_ISLES_34, N.filter, ref S[904], J.F1((_123, id_431) => (Val)(!J.T(J.GetK(J.Get(G_181, N.state, ref S[905]), J.Get(J.GetK(ISLE_182, id_431), N.flag, ref S[906])))))), N.map, ref S[907], J.F1((_124, id_432) => J.Get(J.GetK(ISLE_182, id_432), N.name, ref S[908])));
_ = J.M(G_181, N.addMotes, ref S[909], 40d);
if (!J.T(J.Len(left_430))) { _ = J.M(M_ui.ui_15, N.banner, ref S[910], "a whole world", "Cinderglass is awake", "You feel stronger: one more heart");
_ = J.Set(J.Tmp(out Val t103, J.Get(G_181, N.state, ref S[911])), N.maxHp, ref S[913], (J.Gn(t103, N.maxHp, ref S[912]) + 1d));
_ = J.Set(J.Get(G_181, N.player, ref S[917]), N.maxHp, ref S[918], J.Get(J.Get(G_181, N.state, ref S[915]), N.maxHp, ref S[916]));
_ = J.Set(J.Get(G_181, N.player, ref S[922]), N.hp, ref S[923], J.Get(J.Get(G_181, N.state, ref S[920]), N.maxHp, ref S[921]));
_ = J.Set(J.Get(J.Get(G_181, N.state, ref S[926]), N.wonders, ref S[927]), N.rime, ref S[928], 1d);
_ = J.M(M_ui.ui_15, N.objective, ref S[929], "A new world shines on the star map: Rimehollow", 14d);
_ = J.M(M_ui.ui_15, N.hint, ref S[930], "In the Glass Heart's light, a pale world shows far out past the sun. Take the Wayfarer's helm to find it.", 12d);
} else { _ = J.M(M_ui.ui_15, N.objective, ref S[931], string.Concat(J.S(J.Get(J.GetK(ISLE_182, J.Get(c_424, N.isle, ref S[932])), N.name, ref S[933])), " is awake. Still asleep: ", J.S(J.M(left_430, N.join, ref S[934], ", "))), 14d);
_ = J.M(M_ui.ui_15, N.hint, ref S[935], (J.Eq(J.Get(c_424, N.isle, ref S[936]), (Val)("cinder")) ? "The Glass Heart gives you 40 motes. Three roads of hot air leave this isle, to the west, the east and the north. Ride the vents and glide." : "The heart gives you 40 motes. The roads of hot air lead back to the landing isle and the Wayfarer."), 12d);
}
} else if (J.Eq(J.Get(c_424, N.isle, ref S[937]), (Val)("rime"))) { _ = J.M(G_181, N.addMotes, ref S[938], 50d);
_ = J.Set(J.Get(J.Get(G_181, N.state, ref S[941]), N.wonders, ref S[942]), N.clock, ref S[943], 1d);
_ = J.M(M_ui.ui_15, N.objective, ref S[944], "Rimehollow is awake. A new world shines on the star map: Clockroot", 14d);
_ = J.M(M_ui.ui_15, N.hint, ref S[945], "The Rime Heart gives you 50 motes, and its light finds a small world close to the sun. Take the Wayfarer's helm.", 12d);
} else if (J.Eq(J.Get(c_424, N.isle, ref S[946]), (Val)("clock"))) { _ = J.M(G_181, N.addMotes, ref S[947], 50d);
_ = J.Set(J.Get(J.Get(G_181, N.state, ref S[950]), N.wonders, ref S[951]), N.tide, ref S[952], 1d);
_ = J.M(M_ui.ui_15, N.objective, ref S[953], "Clockroot is awake. A new world shines on the star map: Tidewell", 14d);
_ = J.M(M_ui.ui_15, N.hint, ref S[954], "The Root Heart gives you 50 motes. Its clocks all point the same way: to a blue world far from the sun.", 12d);
} else if (J.Eq(J.Get(c_424, N.isle, ref S[955]), (Val)("tide"))) { _ = J.M(G_181, N.addMotes, ref S[956], 50d);
if (!J.T(solarDone_206())) { _ = J.M(M_ui.ui_15, N.objective, ref S[957], "Tidewell is awake. The road goes on to the sun", 14d);
_ = J.M(M_ui.ui_15, N.hint, ref S[958], "A page has come down by the heartstone. But the Hush still sits on Hushpeak, back home, and Sable is alone with it.", 12d);
}
} else if (J.T(J.M(J.Get(G_181, N.story, ref S[959]), N.woke, ref S[960], J.Get(c_424, N.isle, ref S[961])))) { } else if ((!main_426 && !dawn_427)) { _ = J.M(M_ui.ui_15, N.objective, ref S[962], string.Concat(J.S(J.Get(J.GetK(ISLE_182, J.Get(c_424, N.isle, ref S[963])), N.name, ref S[964])), " is awake. The dark is not gone yet."), 14d);
_ = J.M(M_ui.ui_15, N.hint, ref S[965], "The lantern has found another isle. Talk to Sable at Lantern Rest.", 12d);
}





if (dawn_427) { _ = J.Set(J.Get(M_shaders.U_3, N.uGlobal, ref S[967]), N.value, ref S[968], 1d);
_ = J.M(M_ui.ui_15, N.objective, ref S[969], "Every isle is awake", 14d);
if (J.T(solarDone_206())) { _ = solarFinale_207();
}
_ = hushGoes_208();
} else if ((J.Eq(J.Get(c_424, N.isle, ref S[970]), (Val)("tide")) && J.T(solarDone_206()))) { _ = solarFinale_207();
}

_ = save_189();
}
return default(Val);
}
public static Val isleOpen_215(Val id_433) { Val s_434 = J.Get(G_181, N.state, ref S[971]);
return (J.T(out Val t110, (J.T(out Val t111, (J.T(out Val t112, (J.T(out Val t113, (J.T(out Val t114, (J.T(out Val t115, (J.T(out Val t116, J.M(M_world.CINDER_ISLES_34, N.includes, ref S[972], id_433)) ? t116 : J.M(M_world.SOLO_64, N.includes, ref S[973], id_433))) ? t115 : (Val)(J.Eq(id_433, (Val)("home"))))) ? t114 : (Val)(J.Eq(id_433, (Val)("main"))))) ? t113 : (J.T(out Val t117, (J.T(out Val t118, (Val)(J.Eq(id_433, (Val)("mist")))) ? J.Get(s_434, N.heart, ref S[974]) : t118)) ? J.Get(s_434, N.lighthouse, ref S[975]) : t117))) ? t112 : (J.T(out Val t119, (Val)(J.Eq(id_433, (Val)("gale")))) ? J.Get(s_434, N.heart2, ref S[976]) : t119))) ? t111 : (J.T(out Val t120, (Val)(J.Eq(id_433, (Val)("dusk")))) ? J.Get(s_434, N.heart4, ref S[977]) : t120))) ? t110 : (J.T(out Val t121, (Val)(J.Eq(id_433, (Val)("hush")))) ? (J.T(out Val t122, J.Get(s_434, N.heart5, ref S[978])) ? t122 : J.Get(s_434, N.heart3, ref S[979])) : t121));
}
public static Val roadOpen_216(Val r_435) => (J.T(out Val t123, (J.T(out Val t124, J.Get(J.Get(G_181, N.player, ref S[980]), N.canGlide, ref S[981])) ? isleOpen_215(J.Get(r_435, N.from, ref S[982])) : t124)) ? isleOpen_215(J.Get(r_435, N.to, ref S[983])) : t123);
public static Val openCache_218(Val c_436) { Val s_437 = J.Get(G_181, N.state, ref S[984]);
_ = J.SetK(J.Get(s_437, N.caches, ref S[987]), J.Get(c_436, N.to, ref S[986]), 1d);
_ = J.Set(J.Get(J.Get(c_436, N.lid, ref S[990]), N.rotation, ref S[991]), N.x, ref S[992], (-1.2d));
_ = J.Set(J.Get(J.Get(c_436, N.lid, ref S[995]), N.position, ref S[996]), N.z, ref S[997], (-0.3d));
_ = J.Set(J.Get(c_436, N.glow, ref S[999]), N.visible, ref S[1000], false);
_ = M_audio.sfx_20((Val)("spark"), 1d);
_ = M_fx.burst_22(J.M(J.M(J.Get(c_436, N.pos, ref S[1001]), N.clone, ref S[1002]), N.setY, ref S[1003], (J.Yn(J.Get(c_436, N.pos, ref S[1004]), ref S[1005]) + 1d)), J.O(L26, 40d, 16765562d, 6d, 0.9d, 0.45d, 2d));
_ = J.M(G_181, N.addMotes, ref S[1006], 15d);
_ = save_189();
_ = J.M(M_ui.ui_15, N.say, ref S[1007], string.Concat(new string[] { "A wayfarer's note (", J.S(J.Len(Lib.Object_keys(J.Get(s_437, N.caches, ref S[1008])))), " of ", J.S(J.Len(J.Get(G_181, N.caches, ref S[1009]))), ")" }), J.M(J.GetK(CACHE_NOTES_217, J.Get(c_436, N.to, ref S[1010])), N.concat, ref S[1011], J.A("15 motes are tucked under the note. It is signed: Orrin.")));
return default(Val);
}
public static Val updateRoads_219(double dt_438) { Val pl_439 = J.Get(J.Get(G_181, N.player, ref S[1012]), N.pos, ref S[1013]);
if (J.T(J.Get(G_181, N.ferryStone, ref S[1014]))) { _ = J.Set(J.Get(J.Get(G_181, N.ferryStone, ref S[1022]), N.beam, ref S[1023]), N.visible, ref S[1024], (!J.T(J.Get(G_181, N.ferry, ref S[1017])) && !!(J.T(J.Get(J.Get(G_181, N.state, ref S[1018]), N.heart, ref S[1019])) && J.T(J.Get(J.Get(G_181, N.state, ref S[1020]), N.lighthouse, ref S[1021])))));
}
{ Arr t131 = J.It(J.Get(G_181, N.roadVents, ref S[1025])); for (int it131 = 0; it131 < t131.n; it131++) { Val v_440 = t131.a[it131];
{ Val open_441 = roadOpen_216(J.Get(v_440, N.road, ref S[1026]));
if (J.T(open_441)) { _ = J.Set(v_440, N.timer, ref S[1027], 1d);
}
if (J.T(J.Get(v_440, N.beam, ref S[1028]))) { _ = J.Set(J.Get(v_440, N.beam, ref S[1030]), N.visible, ref S[1031], open_441);
}
double d_442 = Lib.Hypot((J.Xn(pl_439, ref S[1032]) - J.Xn(J.Get(v_440, N.pos, ref S[1033]), ref S[1034])), (J.Zn(pl_439, ref S[1035]) - J.Zn(J.Get(v_440, N.pos, ref S[1036]), ref S[1037])));
if (((d_442 < 4d) && (Math.Abs((J.Yn(pl_439, ref S[1041]) - J.Yn(J.Get(v_440, N.pos, ref S[1042]), ref S[1043]))) < 3d))) { _ = J.M(G_181, N.hintOnce, ref S[1044], (J.T(open_441) ? "road" : "road-asleep"), (J.T(open_441) ? "A wind road. Step into the vent, ride the air up, then hold <span class=\"btn a\">A</span> to glide to the next islet." : "This vent is asleep. The wind road wakes once the ferry reaches the isles at both ends, and you can glide."), 9d);
}
} } }
return default(Val);
}
public static Val findInteract_220() { Val pl_443 = default(Val);
Val s_444 = default(Val);
pl_443 = J.Get(J.Get(G_181, N.player, ref S[1045]), N.pos, ref S[1046]);
s_444 = J.Get(G_181, N.state, ref S[1047]);
{ Arr t133 = (kept116 ??= J.It(J.A("ember", "gale", "terra", "tide"))); for (int it133 = 0; it133 < t133.n; it133++) { Val k_446 = t133.a[it133];
{ Val w_447 = J.GetK(J.Get(G_181, N.wisps, ref S[1048]), k_446);
if ((!J.T(J.Get(w_447, N.friend, ref S[1049])) && (J.N(J.M(J.Get(J.Get(w_447, N.obj, ref S[1053]), N.position, ref S[1054]), N.distanceTo, ref S[1055], pl_443)) < 4d))) { return J.O(L28, "<span class=\"btn x\">X</span> Reach out to the little light", J.F0((_130) => befriend_199(k_446)));
}
} } }
if ((J.T(J.Get(G_181, N.pip, ref S[1056])) && (J.N(J.M(J.Get(J.Get(G_181, N.pip, ref S[1060]), N.pos, ref S[1061]), N.distanceTo, ref S[1062], pl_443)) < 3.6d))) { return J.O(L28, "<span class=\"btn x\">X</span> Visit Pip's workshop", J.F0((_131) => { if (J.T(J.Get(J.Get(s_444, N.seen, ref S[1063]), N.pip, ref S[1064]))) { return openShop_203();
}
_ = J.Set(J.Get(s_444, N.seen, ref S[1066]), N.pip, ref S[1067], 1d);
_ = J.M(M_ui.ui_15, N.say, ref S[1068], "Pip, the tinker", J.A("Oh! A customer. I walked here the moment the colour came back to Emberfall.", "I make things out of light. You bring the motes, I do the tinkering. Have a look."), openShop_203_v);
return default(Val);
}));
}
if ((J.N(J.M(J.Get(J.Get(G_181, N.keeper, ref S[1072]), N.pos, ref S[1073]), N.distanceTo, ref S[1074], pl_443)) < 3.6d)) { return J.O(L28, "<span class=\"btn x\">X</span> Talk to Sable", J.F0((_132) => { Val said_448 = keeperLines_200();
if (!J.T(said_448)) { return J.M(J.Get(G_181, N.story, ref S[1075]), N.tell, ref S[1076]);
}
Val t135 = said_448;
Val lines_449 = J.At(t135, 0d);
Val done_450 = J.At(t135, 1d);
_ = J.M(M_ui.ui_15, N.say, ref S[1077], "Sable, keeper of the lantern", lines_449, done_450);
return default(Val);
}));
}
if ((J.T(J.Get(G_181, N.orrin, ref S[1078])) && (J.N(J.M(J.Get(J.Get(G_181, N.orrin, ref S[1082]), N.pos, ref S[1083]), N.distanceTo, ref S[1084], pl_443)) < 3d))) { return J.O(L28, "<span class=\"btn x\">X</span> Talk to Orrin", J.F0((_133) => J.M(M_ui.ui_15, N.say, ref S[1085], "Orrin, the wayfarer", J.At(HOME_ORRIN_252, J.Set(G_181, N.orrinSaid, ref S[1087], (((J.NN(out Val t136, J.Get(G_181, N.orrinSaid, ref S[1086])) ? J.N(t136) : (-1d)) + 1d) % J.Len(HOME_ORRIN_252)))))));
}
{ Arr t137 = J.It(ORDER_183); for (int it137 = 0; it137 < t137.n; it137++) { Val id_451 = t137.a[it137];
{ Val h_452 = J.GetK(J.Get(G_181, N.heartOf, ref S[1088]), id_451);
if ((((!J.Eq(id_451, (Val)("hush")) && J.T(J.Get(h_452, N.ready, ref S[1089]))) && !J.T(J.GetK(s_444, J.Get(J.GetK(ISLE_182, id_451), N.flag, ref S[1090])))) && (J.N(J.M(J.Get(h_452, N.pos, ref S[1093]), N.distanceTo, ref S[1094], pl_443)) < (J.Eq(id_451, (Val)("main")) ? 8d : 6d)))) { return J.O(L28, "<span class=\"btn x\">X</span> Wake the heartstone", J.F0((_134) => wakeHeart_212(id_451)));
}
} } }
{ Val q_453 = (J.T(out Val t138, (J.T(out Val t139, (J.T(out Val t140, (J.T(out Val t141, (J.T(out Val t142, (J.T(out Val t143, (J.T(out Val t144, J.M(J.Get(G_181, N.quests, ref S[1095]), N.interact, ref S[1096], pl_443)) ? t144 : J.M(J.Get(G_181, N.wonders, ref S[1097]), N.interact, ref S[1098], pl_443))) ? t143 : J.M(J.Get(G_181, N.cisles, ref S[1099]), N.interact, ref S[1100], pl_443))) ? t142 : J.M(J.Get(G_181, N.extras, ref S[1101]), N.reduce, ref S[1102], J.F2((_135, q_454, m_455) => (J.T(out Val t145, q_454) ? t145 : J.M(m_455, N.interact, ref S[1103], pl_443))), Val.Null))) ? t141 : J.M(J.Get(G_181, N.voyage, ref S[1104]), N.interact, ref S[1105], pl_443))) ? t140 : J.M(J.Get(G_181, N.ray, ref S[1106]), N.interact, ref S[1107], pl_443))) ? t139 : J.M(J.Get(G_181, N.home, ref S[1108]), N.interact, ref S[1109], pl_443))) ? t138 : J.M(J.Get(G_181, N.guardians, ref S[1110]), N.callOut, ref S[1111]));
if (J.T(q_453)) { return q_453;
}
}
{ Arr t146 = J.It(J.Get(G_181, N.caches, ref S[1112])); for (int it146 = 0; it146 < t146.n; it146++) { Val c_456 = t146.a[it146];
{ if ((!J.T(J.GetK(J.Get(s_444, N.caches, ref S[1113]), J.Get(c_456, N.to, ref S[1114]))) && (J.N(J.M(J.Get(c_456, N.pos, ref S[1117]), N.distanceTo, ref S[1118], pl_443)) < 2.8d))) { return J.O(L28, "<span class=\"btn x\">X</span> Open the wayfarer's cache", J.F0((_136) => openCache_218(c_456)));
}
} } }
Val fs_445 = J.Get(G_181, N.ferryStone, ref S[1119]);
if (((!J.T(J.Get(G_181, N.ferry, ref S[1120])) && (Lib.Hypot((J.Xn(pl_443, ref S[1125]) - J.Xn(fs_445, ref S[1126])), (J.Zn(pl_443, ref S[1127]) - J.Zn(fs_445, ref S[1128]))) < 6.5d)) && (Math.Abs((J.Yn(pl_443, ref S[1131]) - J.N(J.Get(fs_445, N.top, ref S[1132])))) < 3d))) { Val dests_457 = default(Val);
if (!J.Eq(J.Get(fs_445, N.at, ref S[1133]), (Val)("home"))) { return J.O(L28, "<span class=\"btn x\">X</span> Ride the ferry stone home", J.F0((_137) => startFerry_224((Val)("home"))));
}
dests_457 = J.M(J.A(J.A("mist", "Mistmere", (J.T(out Val t147, J.Get(s_444, N.heart, ref S[1134])) ? J.Get(s_444, N.lighthouse, ref S[1135]) : t147)), J.A("gale", "Galecrest", J.Get(s_444, N.heart2, ref S[1136])), J.A("dusk", "Duskmoor", J.Get(s_444, N.heart4, ref S[1137])), J.A("hush", "Hushpeak, the last isle", (J.T(out Val t148, J.Get(s_444, N.heart5, ref S[1138])) ? t148 : J.Get(s_444, N.heart3, ref S[1139])))), N.filter, ref S[1140], J.F1((_138, d_458) => J.At(d_458, 2d)));
if ((J.Len(dests_457) == 1d)) { return J.O(L28, string.Concat("<span class=\"btn x\">X</span> Ride the ferry stone to ", J.S(J.At(J.At(dests_457, 0d), 1d))), J.F0((_139) => startFerry_224(J.At(J.At(dests_457, 0d), 0d))));
}
if (J.T(J.Len(dests_457))) { return J.O(L28, "<span class=\"btn x\">X</span> Ride the ferry stone", J.F0((_140) => J.M(M_ui.ui_15, N.openPause, ref S[1141], J.M(J.M(dests_457, N.map, ref S[1142], J.F1((_141, p141_0) => { Val id_459 = J.At(p141_0, 0d);
Val name_460 = J.At(p141_0, 1d);
return J.O(L25, J.F0((_142) => (Val)((J.S(name_460) + (J.T(J.GetK(s_444, J.Get(J.GetK(ISLE_182, id_459), N.flag, ref S[1143]))) ? " &nbsp;&middot;&nbsp; awake" : "")))), J.F0((_143) => { _ = J.M(M_ui.ui_15, N.closePause, ref S[1144]);
_ = startFerry_224(id_459);
return default(Val);
})); })), N.concat, ref S[1145], J.A(J.O(L25, J.F0((_144) => (Val)("Stay here")), J.F0((_145) => J.M(M_ui.ui_15, N.closePause, ref S[1146]))))), "Where to?", false)));
}
return J.O(L28, "<span class=\"btn x\">X</span> Touch the ferry stone", J.F0((_146) => J.M(M_ui.ui_15, N.hint, ref S[1147], "The ferry stone is asleep. It will wake when Emberfall is awake and the lantern is lit.", 7d)));
}
return Val.Null;
}
public static Val FERRY_POS_221() => Lib.Object_fromEntries(J.M(Lib.Object_entries(J.Get(M_world.world_156, N.docks, ref S[1148])), N.map, ref S[1149], J.F1((_148, p148_0) => { Val k_461 = J.At(p148_0, 0d);
Val d_462 = J.At(p148_0, 1d);
return J.A(k_461, J.M(J.M(J.M(J.Get(d_462, N.pos, ref S[1150]), N.clone, ref S[1151]), N.addScaledVector, ref S[1152], J.Get(d_462, N.@out, ref S[1153]), 3.9d), N.setY, ref S[1154], (J.Yn(J.Get(d_462, N.pos, ref S[1155]), ref S[1156]) - 0.15d))); })));
public static Val makeFerry_222(Val at_463) { Val geo_464 = (Val)new Three.CylinderGeometry(2.6d, 1.3d, 1.1d, 9d);
_ = J.M(geo_464, N.translate, ref S[1157], 0d, (-0.55d), 0d);
Val mesh_465 = (Val)new Three.Mesh(geo_464, patchLitMat_16(9273208d));
_ = J.Set(mesh_465, N.castShadow, ref S[1158], true);
_ = J.Set(mesh_465, N.receiveShadow, ref S[1159], true);
_ = J.M(scene_162, N.add, ref S[1160], mesh_465);
Val glow_466 = M_fx.glowSprite_24((Val)(8382207d), 7d, 0.5d);
_ = J.Set(J.Get(glow_466, N.position, ref S[1162]), N.y, ref S[1163], (-1.3d));
_ = J.M(mesh_465, N.add, ref S[1164], glow_466);
Val beam_467 = M_fx.lightBeam_29((Val)(8382207d), 18d, 1.6d);
_ = J.Set(J.Get(beam_467, N.position, ref S[1166]), N.y, ref S[1167], (-0.2d));
_ = J.M(mesh_465, N.add, ref S[1168], beam_467);
Val p_468 = J.GetK(FERRY_POS_221(), at_463);
_ = J.Set(G_181, N.ferryStone, ref S[1173], J.O(L29, J.X(p_468, ref S[1169]), J.Z(p_468, ref S[1170]), 2.6d, J.Y(p_468, ref S[1171]), (J.Yn(p_468, ref S[1172]) - 1.2d), true, at_463, mesh_465, glow_466, beam_467, 0d, 0d));
_ = J.M(J.Get(mesh_465, N.position, ref S[1174]), N.copy, ref S[1175], p_468);
_ = J.M(J.Get(G_181, N.platforms, ref S[1176]), N.push, ref S[1177], J.Get(G_181, N.ferryStone, ref S[1178]));
return default(Val);
}
public static Val enterLevel_223(Val lv_469) { Val prev_470 = J.Get(G_181, N.level, ref S[1179]);
_ = M_levels.showLevel_12(G_181, lv_469);
Val L_471 = M_levels.lookOf_16(lv_469);
if ((!J.Eq(J.Get(G_181, N.mode, ref S[1180]), (Val)("play")) || !J.T(prev_470))) { return default(Val);
}
_ = J.M(M_ui.ui_15, N.flash, ref S[1181], 0.55d, ("#" + J.S(J.M((Val)new Three.Color(J.At(J.Get(L_471, N.fog, ref S[1182]), (J.T(J.GetK(J.Get(G_181, N.state, ref S[1183]), (J.NN(out Val t151, J.GetK(ISLE_182, lv_469)) ? J.Get(t151, N.flag, ref S[1184]) : default(Val)))) ? 1d : 0d))), N.getHexString, ref S[1185]))));
if ((!J.T(J.M(lv_469, N.startsWith, ref S[1186], "road-")) && !J.T(J.M(prev_470, N.startsWith, ref S[1187], "road-")))) { _ = J.M(M_ui.ui_15, N.banner, ref S[1188], (J.Eq(lv_469, (Val)("home")) ? "home" : "you enter"), J.Get(L_471, N.name, ref S[1189]), J.Get(L_471, N.sub, ref S[1190]));
} else if (!J.T(J.M(lv_469, N.startsWith, ref S[1191], "road-"))) { _ = J.M(M_ui.ui_15, N.banner, ref S[1192], "you reach", J.Get(L_471, N.name, ref S[1193]), J.Get(L_471, N.sub, ref S[1194]));
} else if (!J.T(J.GetK(J.Get(J.Get(G_181, N.state, ref S[1195]), N.seen, ref S[1196]), ("road-" + J.S(lv_469))))) { _ = J.SetK(J.Get(J.Get(G_181, N.state, ref S[1199]), N.seen, ref S[1200]), ("road-" + J.S(lv_469)), 1d);
_ = J.M(M_ui.ui_15, N.banner, ref S[1201], "a wind road", ("To " + J.S(J.Get(M_levels.lookOf_16(J.M(lv_469, N.slice, ref S[1202], 5d)), N.name, ref S[1203]))), "Ride the air from islet to islet");
}


return default(Val);
}
public static Val startFerry_224(Val to_472) { Val fs_473 = J.Get(G_181, N.ferryStone, ref S[1204]);
_ = J.Set(G_181, N.ferry, ref S[1205], J.O(L30, 0d, to_472, false));
_ = J.M(J.Get(G_181, N.player, ref S[1206]), N.teleport, ref S[1207], (Val)new Three.Vector3(J.X(fs_473, ref S[1208]), J.Get(fs_473, N.top, ref S[1209]), J.Z(fs_473, ref S[1210])), J.Get(J.Get(G_181, N.player, ref S[1211]), N.yaw, ref S[1212]));
_ = M_audio.sfx_20((Val)("combo"), 1d);
_ = M_input.rumble_8(0.5d, 0.5d, 300d);
_ = J.M(M_ui.ui_15, N.prompt, ref S[1213], Val.Null);
_ = J.M(M_ui.ui_15, N.fadeTo, ref S[1214], 1d, 0.7d);
return default(Val);
}
public static Val updateFerry_225(double dt_474) { Val f_475 = J.Get(G_181, N.ferry, ref S[1215]);
Val fs_476 = J.Get(G_181, N.ferryStone, ref S[1216]);
Val pl_477 = J.Get(G_181, N.player, ref S[1217]);
_ = J.Set(f_475, N.t, ref S[1219], J.Add(J.Get(f_475, N.t, ref S[1218]), (Val)(dt_474)));
_ = J.M(J.Get(pl_477, N.pos, ref S[1220]), N.set, ref S[1221], J.X(fs_476, ref S[1222]), J.Get(fs_476, N.top, ref S[1223]), J.Z(fs_476, ref S[1224]));
_ = J.M(J.Get(pl_477, N.vel, ref S[1225]), N.set, ref S[1226], 0d, 0d, 0d);
_ = J.Set(pl_477, N.grounded, ref S[1227], true);
_ = J.Set(pl_477, N.standingOn, ref S[1228], fs_476);
if ((Lib.Random() < (dt_474 * 40d))) { _ = M_fx.burst_22((Val)new Three.Vector3(J.X(fs_476, ref S[1229]), (J.N(J.Get(fs_476, N.top, ref S[1230])) - 1d), J.Z(fs_476, ref S[1231])), J.O(L6, 1d, 10481663d, 2d, 0.7d, 0.4d));
}
if ((J.N(J.Get(f_475, N.t, ref S[1233])) < 0.8d)) { _ = J.Set(fs_476, N.top, ref S[1235], J.Add(J.Get(fs_476, N.top, ref S[1234]), (Val)((dt_474 * 3d))));
_ = J.Set(fs_476, N.bottom, ref S[1237], (J.N(J.Get(fs_476, N.top, ref S[1236])) - 1.2d));
_ = J.Set(J.Get(J.Get(fs_476, N.mesh, ref S[1241]), N.position, ref S[1242]), N.y, ref S[1243], J.Get(fs_476, N.top, ref S[1240]));
_ = J.Set(J.Tmp(out Val t154, J.Get(J.Get(fs_476, N.mesh, ref S[1244]), N.rotation, ref S[1245])), N.y, ref S[1247], (J.Yn(t154, ref S[1246]) + (dt_474 * 2d)));
return default(Val);
}
if (!J.T(J.Get(f_475, N.moved, ref S[1248]))) { _ = J.Set(f_475, N.moved, ref S[1249], true);
Val p_478 = J.GetK(FERRY_POS_221(), J.Get(f_475, N.dest, ref S[1250]));
_ = J.Set(fs_476, N.x, ref S[1252], J.X(p_478, ref S[1251]));
_ = J.Set(fs_476, N.z, ref S[1254], J.Z(p_478, ref S[1253]));
_ = J.Set(fs_476, N.top, ref S[1256], (J.Yn(p_478, ref S[1255]) + 2.4d));
_ = J.Set(fs_476, N.bottom, ref S[1258], (J.N(J.Get(fs_476, N.top, ref S[1257])) - 1.2d));
_ = J.M(J.Get(J.Get(fs_476, N.mesh, ref S[1259]), N.position, ref S[1260]), N.set, ref S[1261], J.X(fs_476, ref S[1262]), J.Get(fs_476, N.top, ref S[1263]), J.Z(fs_476, ref S[1264]));
_ = J.M(J.Get(pl_477, N.pos, ref S[1265]), N.set, ref S[1266], J.X(fs_476, ref S[1267]), J.Get(fs_476, N.top, ref S[1268]), J.Z(fs_476, ref S[1269]));
_ = J.M(J.Get(pl_477, N.lastSafe, ref S[1270]), N.copy, ref S[1271], p_478);
_ = J.Set(G_181, N.region, ref S[1273], J.Get(f_475, N.dest, ref S[1272]));
_ = M_levels.showLevel_12(G_181, M_levels.levelFor_14(J.Get(f_475, N.dest, ref S[1274])));
_ = updateCamera_194(0d, true);
_ = J.Set(f_475, N.wait, ref S[1276], (J.T(out Val t155, J.M(G_181, N.paintWorld, ref S[1275])) ? t155 : J.O(L21, true)));
}
if (J.T(J.Get(f_475, N.wait, ref S[1277]))) { if (!J.T(J.Get(J.Get(f_475, N.wait, ref S[1278]), N.done, ref S[1279]))) { _ = J.Set(f_475, N.t, ref S[1280], 0.85d);
return default(Val);
}
_ = J.Set(f_475, N.wait, ref S[1281], Val.Null);
_ = J.M(M_ui.ui_15, N.fadeTo, ref S[1282], 0d, 1.1d);
}
if ((J.N(J.Get(f_475, N.t, ref S[1284])) < 1.6d)) { _ = J.Set(fs_476, N.top, ref S[1288], Lib.Max(J.Yn(J.GetK(FERRY_POS_221(), J.Get(f_475, N.dest, ref S[1285])), ref S[1286]), (J.N(J.Get(fs_476, N.top, ref S[1287])) - (dt_474 * 3d))));
_ = J.Set(fs_476, N.bottom, ref S[1290], (J.N(J.Get(fs_476, N.top, ref S[1289])) - 1.2d));
_ = J.Set(J.Get(J.Get(fs_476, N.mesh, ref S[1294]), N.position, ref S[1295]), N.y, ref S[1296], J.Get(fs_476, N.top, ref S[1293]));
_ = J.Set(J.Tmp(out Val t157, J.Get(J.Get(fs_476, N.mesh, ref S[1297]), N.rotation, ref S[1298])), N.y, ref S[1300], (J.Yn(t157, ref S[1299]) + dt_474));
return default(Val);
}
{ _ = J.Set(G_181, N.ferry, ref S[1301], Val.Null);
_ = J.Set(fs_476, N.at, ref S[1303], J.Get(f_475, N.dest, ref S[1302]));
_ = J.Set(fs_476, N.top, ref S[1306], J.Y(J.GetK(FERRY_POS_221(), J.Get(f_475, N.dest, ref S[1304])), ref S[1305]));
_ = J.Set(fs_476, N.bottom, ref S[1308], (J.N(J.Get(fs_476, N.top, ref S[1307])) - 1.2d));
_ = J.Set(J.Get(J.Get(fs_476, N.mesh, ref S[1312]), N.position, ref S[1313]), N.y, ref S[1314], J.Get(fs_476, N.top, ref S[1311]));
_ = J.Set(J.Get(G_181, N.state, ref S[1317]), N.checkpoint, ref S[1318], J.Get(f_475, N.dest, ref S[1316]));
_ = M_audio.sfx_20((Val)("land"), 1d);
Val L_479 = M_levels.lookOf_16(J.Get(f_475, N.dest, ref S[1319]));
_ = J.M(M_ui.ui_15, N.banner, ref S[1320], (J.Eq(J.Get(f_475, N.dest, ref S[1321]), (Val)("home")) ? "home" : "you arrive at"), J.Get(L_479, N.name, ref S[1322]), J.Get(L_479, N.sub, ref S[1323]));
if ((J.Eq(J.Get(f_475, N.dest, ref S[1324]), (Val)("hush")) && !J.T(J.Get(J.Get(J.Get(G_181, N.state, ref S[1325]), N.seen, ref S[1326]), N.hush, ref S[1327])))) { _ = J.Set(J.Get(J.Get(G_181, N.state, ref S[1330]), N.seen, ref S[1331]), N.hush, ref S[1332], 1d);
_ = J.M(M_ui.ui_15, N.banner, ref S[1333], "the last isle", "Hushpeak", "Something at the top swallowed the light");
_ = J.M(M_ui.ui_15, N.objective, ref S[1334], "Climb the floating tiers to the top", 14d);
_ = J.M(M_ui.ui_15, N.hint, ref S[1335], "Water the seed pods: each one throws you up to the next tier.", 12d);
}
if ((J.Eq(J.Get(f_475, N.dest, ref S[1336]), (Val)("gale")) && !J.T(J.Get(J.Get(J.Get(G_181, N.state, ref S[1337]), N.seen, ref S[1338]), N.gale, ref S[1339])))) { _ = J.Set(J.Get(J.Get(G_181, N.state, ref S[1342]), N.seen, ref S[1343]), N.gale, ref S[1344], 1d);
_ = J.M(M_ui.ui_15, N.banner, ref S[1345], "a windswept isle", "Galecrest", "Its chimes hang silent on the high crests");
_ = J.M(M_ui.ui_15, N.objective, ref S[1346], "Ring the three chimes of Galecrest &nbsp; 0 / 3", 12d);
_ = J.M(M_ui.ui_15, N.hint, ref S[1347], "Step into a column of rising air and it carries you up. Hold <span class=\"btn a\">A</span> to glide off the top. A gust of wind rings a chime.", 14d);
}
if ((J.Eq(J.Get(f_475, N.dest, ref S[1348]), (Val)("dusk")) && !J.T(J.Get(J.Get(J.Get(G_181, N.state, ref S[1349]), N.seen, ref S[1350]), N.dusk, ref S[1351])))) { _ = J.Set(J.Get(J.Get(G_181, N.state, ref S[1354]), N.seen, ref S[1355]), N.dusk, ref S[1356], 1d);
_ = J.M(M_ui.ui_15, N.banner, ref S[1357], "the deep dark", "Duskmoor", "Stay in the light");
_ = J.M(M_ui.ui_15, N.objective, ref S[1358], "Light the three pyres of Duskmoor &nbsp; 0 / 3", 12d);
_ = J.M(M_ui.ui_15, N.hint, ref S[1359], "The dark here wears you down. Light the lanterns with fire and move from one to the next.", 14d);
}
if ((J.Eq(J.Get(f_475, N.dest, ref S[1360]), (Val)("mist")) && !J.T(J.Get(J.Get(J.Get(G_181, N.state, ref S[1361]), N.seen, ref S[1362]), N.mist, ref S[1363])))) { _ = J.Set(J.Get(J.Get(G_181, N.state, ref S[1366]), N.seen, ref S[1367]), N.mist, ref S[1368], 1d);
_ = J.M(M_ui.ui_15, N.banner, ref S[1369], "a silent isle", "Mistmere", "Its lake is dry and its springs are still");
_ = J.M(M_ui.ui_15, N.objective, ref S[1370], "Something blue is glowing up the path", 12d);
}
_ = save_189();
}
return default(Val);
}
public static Val cycleSlot_226(double which_480) { Val s_481 = J.Get(G_181, N.state, ref S[1371]);
if ((J.Len(J.Get(s_481, N.wisps, ref S[1373])) < 3d)) { if ((J.Len(J.Get(s_481, N.wisps, ref S[1374])) == 2d)) { { Val t164 = J.A(J.Get(s_481, N.slot2, ref S[1375]), J.Get(s_481, N.slot1, ref S[1376]));
J.Set(s_481, N.slot1, ref S[1377], J.At(t164, 0d));
J.Set(s_481, N.slot2, ref S[1378], J.At(t164, 1d));
}
_ = M_audio.sfx_20((Val)("ui"), 1d);
}
return default(Val);
}
Val other_482 = ((which_480 == 1d) ? J.Get(s_481, N.slot2, ref S[1379]) : J.Get(s_481, N.slot1, ref S[1380]));
Val cur_483 = ((which_480 == 1d) ? J.Get(s_481, N.slot1, ref S[1381]) : J.Get(s_481, N.slot2, ref S[1382]));
double i_484 = J.N(J.M(J.Get(s_481, N.wisps, ref S[1383]), N.indexOf, ref S[1384], cur_483));
{ double n_485 = 0d;
for (; (n_485 < 4d); n_485++) { { _ = (i_484 = ((i_484 + 1d) % J.Len(J.Get(s_481, N.wisps, ref S[1385]))));
if (!J.Eq(J.At(J.Get(s_481, N.wisps, ref S[1386]), i_484), other_482)) { break;
}
} } }
if ((which_480 == 1d)) { _ = J.Set(s_481, N.slot1, ref S[1388], J.At(J.Get(s_481, N.wisps, ref S[1387]), i_484));
} else { _ = J.Set(s_481, N.slot2, ref S[1390], J.At(J.Get(s_481, N.wisps, ref S[1389]), i_484));
}
_ = M_audio.sfx_20((Val)("ui"), 1d);
_ = J.Set(J.GetK(J.Get(G_181, N.wisps, ref S[1393]), J.At(J.Get(s_481, N.wisps, ref S[1394]), i_484)), N.pulse, ref S[1395], 1d);
return default(Val);
}
public static Val blendLook_238(double dt_487) { Val lk_488 = M_levels.lookOf_16(J.Get(G_181, N.level, ref S[1396]));
double r_489 = (palInit_236 ? Lib.Min(1d, (dt_487 * 0.9d)) : 1d);
_ = (palInit_236 = true);
{ Arr t166 = J.It(PKEYS_229); for (int it166 = 0; it166 < t166.n; it166++) { Val k_492 = t166.a[it166];
{ { double i_493 = 0d;
for (; (i_493 < 2d); i_493++) { { _ = J.M(J.At(J.GetK(PAL_230, k_492), i_493), N.lerp, ref S[1397], J.M(cB_228, N.set, ref S[1398], J.At(J.GetK(lk_488, k_492), i_493)), r_489);
} } }
} } }
_ = (fogK_237 += ((J.Gn(lk_488, N.fogK, ref S[1399]) - fogK_237) * r_489));
_ = M_audio.setMusic_27(J.Get(lk_488, N.music, ref S[1400]));
_ = J.M(J.Get(M_shaders.SKY_27, N.asleepTop, ref S[1401]), N.copy, ref S[1402], J.At(J.Get(PAL_230, N.top, ref S[1403]), 0d));
_ = J.M(J.Get(M_shaders.SKY_27, N.awakeTop, ref S[1404]), N.copy, ref S[1405], J.At(J.Get(PAL_230, N.top, ref S[1406]), 1d));
_ = J.M(J.Get(M_shaders.SKY_27, N.asleepHor, ref S[1407]), N.copy, ref S[1408], J.At(J.Get(PAL_230, N.hor, ref S[1409]), 0d));
_ = J.M(J.Get(M_shaders.SKY_27, N.awakeHor, ref S[1410]), N.copy, ref S[1411], J.At(J.Get(PAL_230, N.hor, ref S[1412]), 1d));
_ = J.M(J.Get(J.Get(SEA_231, N.aCol, ref S[1413]), N.value, ref S[1414]), N.copy, ref S[1415], J.At(J.Get(PAL_230, N.sea, ref S[1416]), 0d));
_ = J.M(J.Get(J.Get(SEA_231, N.bCol, ref S[1417]), N.value, ref S[1418]), N.copy, ref S[1419], J.At(J.Get(PAL_230, N.sea, ref S[1420]), 1d));
Val a_490 = J.At(J.Get(PAL_230, N.sea, ref S[1421]), 0d);
Val b_491 = J.At(J.Get(PAL_230, N.sea, ref S[1422]), 1d);
_ = J.M(J.Get(J.Get(SEA_231, N.aSh, ref S[1423]), N.value, ref S[1424]), N.setRGB, ref S[1425], (J.Gn(a_490, N.r, ref S[1426]) * J.N(J.At(shRA_234, 0d))), (J.N(J.Get(a_490, N.g, ref S[1427])) * J.N(J.At(shRA_234, 1d))), (J.N(J.Get(a_490, N.b, ref S[1428])) * J.N(J.At(shRA_234, 2d))));
_ = J.M(J.Get(J.Get(SEA_231, N.bSh, ref S[1429]), N.value, ref S[1430]), N.setRGB, ref S[1431], (J.Gn(b_491, N.r, ref S[1432]) * J.N(J.At(shRB_235, 0d))), (J.N(J.Get(b_491, N.g, ref S[1433])) * J.N(J.At(shRB_235, 1d))), (J.N(J.Get(b_491, N.b, ref S[1434])) * J.N(J.At(shRB_235, 2d))));
return default(Val);
}
public static Val updateWeather_244(double dt_494) { if (((!J.Eq(J.Get(G_181, N.mode, ref S[1435]), (Val)("play")) || J.T(J.Get(G_181, N.ferry, ref S[1436]))) || J.T(J.Get(J.Get(G_181, N.voyage, ref S[1437]), N.travel, ref S[1438])))) { return default(Val);
}
Val lk_495 = M_levels.lookOf_16(J.Get(G_181, N.level, ref S[1439]));
double k_496 = J.Gn(G_181, N.warm, ref S[1440]);
Val p_497 = J.Get(J.Get(G_181, N.player, ref S[1441]), N.pos, ref S[1442]);
double R_498(double a_500) => (((Lib.Random() * 2d) - 1d) * a_500);
Val per_499 = (J.T(out Val t167, J.GetK(J.O(L31, (26d * (1d - ((0.5d * J.Len(J.M((J.T(out Val t168, (J.NN(out Val t169, J.Get(J.Get(G_181, N.state, ref S[1443]), N.cinder, ref S[1444])) ? J.Get(t169, N.vents, ref S[1445]) : default(Val))) ? t168 : J.A()), N.filter, ref S[1446], Lib.g_Boolean))) / 3d))), 16d, (110d * (1d - (0.75d * k_496))), 34d, 10d, (40d * (1d - k_496)), 12d, 20d, 18d, ((40d * (1d - (0.6d * k_496))) * (J.T((J.NN(out Val t170, J.Get(G_181, N.rime, ref S[1447])) ? J.Get(t170, N.gusting, ref S[1448]) : default(Val))) ? 3d : 1d))), J.Get(lk_495, N.weather, ref S[1449]))) ? t167 : (Val)(0d));
_ = (wxAcc_242 += ((J.N(per_499) * J.N(J.Get(WX_239, N.rate, ref S[1450]))) * dt_494));
{ for (; (wxAcc_242 >= 1d); wxAcc_242--) { { { Val t171 = J.Get(lk_495, N.weather, ref S[1451]);
if (J.Eq(t171, (Val)("embers"))) goto Lt171_0;
if (J.Eq(t171, (Val)("rain"))) goto Lt171_1;
if (J.Eq(t171, (Val)("wind"))) goto Lt171_2;
if (J.Eq(t171, (Val)("fireflies"))) goto Lt171_3;
if (J.Eq(t171, (Val)("storm"))) goto Lt171_4;
if (J.Eq(t171, (Val)("spray"))) goto Lt171_5;
if (J.Eq(t171, (Val)("leaves"))) goto Lt171_6;
if (J.Eq(t171, (Val)("pollen"))) goto Lt171_7;
if (J.Eq(t171, (Val)("snow"))) goto Lt171_8;
if (J.Eq(t171, (Val)("ash"))) goto Lt171_9;
goto Lt171;
Lt171_0: ;
if ((k_496 < 0.5d)) { _ = M_fx.spawn_19(J.M(wp_241, N.set, ref S[1452], (J.Xn(p_497, ref S[1453]) + R_498(18d)), ((J.Yn(p_497, ref S[1454]) - 1d) + (Lib.Random() * 6d)), (J.Zn(p_497, ref S[1455]) + R_498(18d))), J.M(wv_240, N.set, ref S[1456], R_498(0.6d), (0.9d + (Lib.Random() * 0.8d)), R_498(0.6d)), J.O(L32, 16747066d, 3.2d, 0.22d, 0.1d));
} else { _ = M_fx.spawn_19(J.M(wp_241, N.set, ref S[1457], (J.Xn(p_497, ref S[1458]) + R_498(18d)), ((J.Yn(p_497, ref S[1459]) + 6d) + (Lib.Random() * 6d)), (J.Zn(p_497, ref S[1460]) + R_498(18d))), J.M(wv_240, N.set, ref S[1461], (0.8d + R_498(0.5d)), (-1.1d), R_498(0.5d)), J.O(L32, ((Lib.Random() < 0.5d) ? 14712876d : 15905856d), 5d, 0.32d, 0.05d));
}
goto Lt171;
Lt171_1: ;
_ = M_fx.spawn_19(J.M(wp_241, N.set, ref S[1462], (J.Xn(p_497, ref S[1463]) + R_498(16d)), ((J.Yn(p_497, ref S[1464]) + 12d) + (Lib.Random() * 4d)), (J.Zn(p_497, ref S[1465]) + R_498(16d))), J.M(wv_240, N.set, ref S[1466], 1.2d, (-24d), 0.4d), J.O(L32, 10334918d, 0.8d, 0.11d, 0d));
goto Lt171;
Lt171_2: ;
_ = M_fx.spawn_19(J.M(wp_241, N.set, ref S[1467], ((J.Xn(p_497, ref S[1468]) - 16d) + R_498(4d)), (J.Yn(p_497, ref S[1469]) + (Lib.Random() * 9d)), (J.Zn(p_497, ref S[1470]) + R_498(18d))), J.M(wv_240, N.set, ref S[1471], (17d + R_498(3d)), 0.4d, 2.5d), J.O(L32, 15660799d, 1.8d, 0.13d, 0d));
goto Lt171;
Lt171_3: ;
_ = M_fx.spawn_19(J.M(wp_241, N.set, ref S[1472], (J.Xn(p_497, ref S[1473]) + R_498(14d)), ((J.Yn(p_497, ref S[1474]) + 0.3d) + (Lib.Random() * 3.5d)), (J.Zn(p_497, ref S[1475]) + R_498(14d))), J.M(wv_240, N.set, ref S[1476], R_498(0.5d), R_498(0.3d), R_498(0.5d)), J.O(L32, ((k_496 > 0.5d) ? 16754904d : 13959018d), 4.5d, 0.28d, 0d));
goto Lt171;
Lt171_4: ;
_ = M_fx.spawn_19(J.M(wp_241, N.set, ref S[1477], ((J.Xn(p_497, ref S[1478]) - 14d) + R_498(4d)), (J.Yn(p_497, ref S[1479]) + (Lib.Random() * 10d)), (J.Zn(p_497, ref S[1480]) + R_498(16d))), J.M(wv_240, N.set, ref S[1481], (12d + R_498(3d)), (-3d), 1.5d), J.O(L32, 12102872d, 1.6d, 0.12d, 0d));
goto Lt171;
Lt171_5: ;
_ = M_fx.spawn_19(J.M(wp_241, N.set, ref S[1482], (J.Xn(p_497, ref S[1483]) + R_498(18d)), ((J.Yn(p_497, ref S[1484]) - 0.5d) + (Lib.Random() * 3d)), (J.Zn(p_497, ref S[1485]) + R_498(18d))), J.M(wv_240, N.set, ref S[1486], (1.2d + R_498(0.4d)), (0.3d + R_498(0.2d)), (0.4d + R_498(0.3d))), J.O(L32, ((k_496 > 0.5d) ? 16773832d : 14677247d), 3d, 0.18d, 0.05d));
goto Lt171;
Lt171_6: ;
_ = M_fx.spawn_19(J.M(wp_241, N.set, ref S[1487], ((J.Xn(p_497, ref S[1488]) + R_498(18d)) - 6d), ((J.Yn(p_497, ref S[1489]) + 5d) + (Lib.Random() * 7d)), (J.Zn(p_497, ref S[1490]) + R_498(18d))), J.M(wv_240, N.set, ref S[1491], (2.2d + R_498(0.8d)), ((-1.3d) - (Lib.Random() * 0.4d)), (0.6d + R_498(0.6d))), J.O(L32, J.At(J.A(14711338d, 14196784d, 13126186d, 11557416d), Math.Floor((Lib.Random() * 4d))), 5d, 0.28d, 0.04d));
goto Lt171;
Lt171_7: ;
_ = M_fx.spawn_19(J.M(wp_241, N.set, ref S[1492], (J.Xn(p_497, ref S[1493]) + R_498(16d)), (J.Yn(p_497, ref S[1494]) + (Lib.Random() * 6d)), (J.Zn(p_497, ref S[1495]) + R_498(16d))), J.M(wv_240, N.set, ref S[1496], R_498(0.4d), (0.15d + R_498(0.2d)), R_498(0.4d)), J.O(L32, ((k_496 > 0.5d) ? 16769674d : 14209184d), 6d, 0.2d, 0.05d));
goto Lt171;
Lt171_8: ;
{ Val gst_501 = (J.NN(out Val t172, J.Get(G_181, N.rime, ref S[1497])) ? J.Get(t172, N.gusting, ref S[1498]) : default(Val));
_ = M_fx.spawn_19(J.M(wp_241, N.set, ref S[1499], (J.Xn(p_497, ref S[1500]) + R_498(18d)), ((J.Yn(p_497, ref S[1501]) + 2d) + (Lib.Random() * 9d)), ((J.Zn(p_497, ref S[1502]) + R_498(18d)) - (J.T(gst_501) ? 10d : 0d))), J.M(wv_240, N.set, ref S[1503], (0.4d + R_498(0.3d)), (J.T(gst_501) ? (-2d) : ((-1.4d) - (Lib.Random() * 0.4d))), (J.T(gst_501) ? (15d + R_498(3d)) : R_498(0.3d))), J.O(L32, (((k_496 > 0.5d) && (Lib.Random() < 0.3d)) ? 13172712d : 16054527d), (J.T(gst_501) ? 2d : 7d), (J.T(gst_501) ? 0.18d : 0.26d), 0.02d));
goto Lt171;
}
Lt171_9: ;
if ((k_496 < 0.5d)) { _ = M_fx.spawn_19(J.M(wp_241, N.set, ref S[1504], (J.Xn(p_497, ref S[1505]) + R_498(18d)), ((J.Yn(p_497, ref S[1506]) + 4d) + (Lib.Random() * 8d)), (J.Zn(p_497, ref S[1507]) + R_498(18d))), J.M(wv_240, N.set, ref S[1508], (0.6d + R_498(0.4d)), ((-0.7d) - (Lib.Random() * 0.5d)), R_498(0.4d)), J.O(L32, ((Lib.Random() < 0.8d) ? 8023664d : 16747066d), 6d, 0.24d, 0.05d));
} else { _ = M_fx.spawn_19(J.M(wp_241, N.set, ref S[1509], (J.Xn(p_497, ref S[1510]) + R_498(16d)), ((J.Yn(p_497, ref S[1511]) - 0.5d) + (Lib.Random() * 3d)), (J.Zn(p_497, ref S[1512]) + R_498(16d))), J.M(wv_240, N.set, ref S[1513], R_498(0.3d), (0.5d + (Lib.Random() * 0.5d)), R_498(0.3d)), J.O(L32, ((Lib.Random() < 0.5d) ? 13150463d : 16763024d), 4d, 0.2d, 0.1d));
}
goto Lt171;
Lt171: ; }
} } }
if (((J.Eq(J.Get(lk_495, N.weather, ref S[1514]), (Val)("storm")) && (k_496 < 0.5d)) && ((boltT_243 = (boltT_243 - dt_494)) <= 0d))) { _ = (boltT_243 = (7d + (Lib.Random() * 9d)));
_ = J.M(M_ui.ui_15, N.flash, ref S[1515], 0.22d, "#dfe2ff");
_ = M_audio.sfx_20((Val)("thunder"), 0.8d);
}
return default(Val);
}
public static Val updateLook_245(double dt_502) { Val pl_504 = default(Val);
_ = blendLook_238(dt_502);
_ = updateWeather_244(dt_502);
Val s_503 = J.Get(G_181, N.state, ref S[1516]);
pl_504 = J.Get(G_181, N.player, ref S[1517]);
Val L_505 = J.Get(J.Get(M_shaders.U_3, N.uLit, ref S[1518]), N.value, ref S[1519]);
double bubble_506 = (J.N(J.Add(J.At(J.A(0d, 7d, 8.5d, 10d, 11d), J.Len(J.Get(s_503, N.wisps, ref S[1520]))), (Val)(((J.T(J.Get(J.Get(s_503, N.up, ref S[1521]), N.light, ref S[1522])) && J.T(J.Len(J.Get(s_503, N.wisps, ref S[1523])))) ? 3.5d : 0d)))) * (J.T((J.NN(out Val t173, J.Get(G_181, N.charms, ref S[1524])) ? J.M(t173, N.on, ref S[1525], "fleece") : default(Val))) ? 1.6d : 1d));
{ Arr t174 = J.Keys(J.Get(G_181, N.lampsOf, ref S[1526])); for (int it174 = 0; it174 < t174.n; it174++) { string id_514 = J.S(t174.a[it174]);
{ { Arr t175 = J.It(J.GetK(J.Get(G_181, N.lampsOf, ref S[1527]), id_514)); for (int it175 = 0; it175 < t175.n; it175++) { Val b_515 = t175.a[it175];
{ _ = J.Set(J.Get(b_515, N.beacon, ref S[1530]), N.visible, ref S[1531], !J.T(J.GetK(s_503, J.Get(J.GetK(ISLE_182, id_514), N.flag, ref S[1529]))));
} } }
} } }
_ = J.Set(G_181, N.bubble, ref S[1535], J.Add((J.NN(out Val t177, J.Get(G_181, N.bubble, ref S[1532])) ? t177 : (Val)(0d)), (Val)((((bubble_506 * (1d - (0.55d * J.N(J.Get(G_181, N.dark, ref S[1533]))))) - J.N((J.NN(out Val t178, J.Get(G_181, N.bubble, ref S[1534])) ? t178 : (Val)(0d)))) * Lib.Min(1d, (dt_502 * 1.5d))))));
_ = J.M(J.At(L_505, 0d), N.set, ref S[1536], J.X(J.Get(pl_504, N.pos, ref S[1537]), ref S[1538]), (J.Yn(J.Get(pl_504, N.pos, ref S[1539]), ref S[1540]) + 1d), J.Z(J.Get(pl_504, N.pos, ref S[1541]), ref S[1542]), J.Get(G_181, N.bubble, ref S[1543]));
{ double d2_516(Val b_519) => (Math.Pow((J.Xn(J.Get(b_519, N.pos, ref S[1544]), ref S[1545]) - J.Xn(J.Get(pl_504, N.pos, ref S[1546]), ref S[1547])), 2d) + Math.Pow((J.Zn(J.Get(b_519, N.pos, ref S[1548]), ref S[1549]) - J.Zn(J.Get(pl_504, N.pos, ref S[1550]), ref S[1551])), 2d));
Val near_517 = J.M(J.M(J.Get(G_181, N.allLamps, ref S[1552]), N.filter, ref S[1553], J.F1((_159, b_520) => J.Get(b_520, N.lit, ref S[1554]))), N.sort, ref S[1555], J.F2((_160, a_521, b_522) => (Val)((d2_516(a_521) - d2_516(b_522)))));
{ double i_523 = 0d;
for (; (i_523 < 4d); i_523++) { { Val b_524 = J.At(near_517, i_523);
if (J.T(b_524)) { _ = J.M(J.At(L_505, (1d + i_523)), N.set, ref S[1556], J.X(J.Get(b_524, N.pos, ref S[1557]), ref S[1558]), (J.Yn(J.Get(b_524, N.pos, ref S[1559]), ref S[1560]) + 2d), J.Z(J.Get(b_524, N.pos, ref S[1561]), ref S[1562]), (J.T(J.Get(b_524, N.arena, ref S[1563])) ? (Val)((J.N(J.Get(b_524, N.radius, ref S[1564])) * 0.6d)) : J.Get(b_524, N.radius, ref S[1565])));
} else { _ = J.Set(J.At(L_505, (1d + i_523)), N.w, ref S[1566], 0d);
}
} } }
Val awake_518 = J.M(J.M(J.M(G_181, N.hearts, ref S[1567]), N.filter, ref S[1568], J.F1((_161, h_525) => (Val)((J.N(J.Get(h_525, N.wave, ref S[1570])) > 0d)))), N.sort, ref S[1571], J.F2((_162, a_526, b_527) => (Val)((d2_516(a_526) - d2_516(b_527)))));
{ double i_528 = 0d;
for (; (i_528 < 3d); i_528++) { { Val h_529 = J.At(awake_518, i_528);
if (J.T(h_529)) { _ = J.M(J.At(L_505, (7d + i_528)), N.set, ref S[1572], J.X(J.Get(h_529, N.pos, ref S[1573]), ref S[1574]), J.Y(J.Get(h_529, N.pos, ref S[1575]), ref S[1576]), J.Z(J.Get(h_529, N.pos, ref S[1577]), ref S[1578]), J.Get(h_529, N.wave, ref S[1579]));
} else { _ = J.Set(J.At(L_505, (7d + i_528)), N.w, ref S[1580], 0d);
}
} } }
}
if (J.T(J.Get(s_503, N.lighthouse, ref S[1581]))) { _ = J.Set(G_181, N.lhGrow, ref S[1583], Lib.Min(1d, ((J.NN(out Val t181, J.Get(G_181, N.lhGrow, ref S[1582])) ? J.N(t181) : 1d) + (dt_502 * 0.3d))));
Val lp_530 = J.Get(J.Get(M_world.world_156, N.lighthouse, ref S[1584]), N.position, ref S[1585]);
_ = J.M(J.At(L_505, 5d), N.set, ref S[1586], J.X(lp_530, ref S[1587]), J.Y(lp_530, ref S[1588]), J.Z(lp_530, ref S[1589]), (34d * J.Gn(G_181, N.lhGrow, ref S[1590])));
}
Val w_507 = J.At(J.Get(J.Get(G_181, N.spells, ref S[1591]), N.whirls, ref S[1592]), 0d);
if (J.T(w_507)) { _ = J.M(J.At(L_505, 6d), N.set, ref S[1593], J.X(J.Get(w_507, N.pos, ref S[1594]), ref S[1595]), (J.Yn(J.Get(w_507, N.pos, ref S[1596]), ref S[1597]) + 3d), J.Z(J.Get(w_507, N.pos, ref S[1598]), ref S[1599]), (9d * Lib.Min(1d, J.Gn(w_507, N.life, ref S[1600]))));
} else { _ = J.Set(J.At(L_505, 6d), N.w, ref S[1601], 0d);
}
{ Arr t183 = J.It(J.Get(G_181, N.arenaLamps, ref S[1602])); for (int it183 = 0; it183 < t183.n; it183++) { Val b_531 = t183.a[it183];
{ _ = J.Set(J.Get(b_531, N.beacon, ref S[1605]), N.visible, ref S[1606], !J.T(J.Get(s_503, N.heart3, ref S[1604])));
} } }
Val hd_508 = J.Get(J.Get(G_181, N.hush, ref S[1607]), N.dead, ref S[1608]);
_ = J.Set(J.Get(J.Get(G_181, N.heart3, ref S[1611]), N.crystal, ref S[1612]), N.visible, ref S[1613], hd_508);
_ = J.Set(J.Get(J.Get(G_181, N.heart3, ref S[1616]), N.glow, ref S[1617]), N.visible, ref S[1618], hd_508);
{ Arr t187 = J.It(J.Get(J.Get(G_181, N.heart3, ref S[1619]), N.shards, ref S[1620])); for (int it187 = 0; it187 < t187.n; it187++) { Val sh_532 = t187.a[it187];
{ _ = J.Set(sh_532, N.visible, ref S[1621], hd_508);
} } }
if ((((J.Gn(G_181, N.dawnT, ref S[1623]) > 0d) && (J.Set(G_181, N.dawnT, ref S[1627], (J.Gn(G_181, N.dawnT, ref S[1626]) - dt_502)) <= 0d)) && !J.T(J.Get(s_503, N.heart3, ref S[1628])))) { _ = wakeHeart_212("hush");
}
double sm_509(double a_533, Val b_534, double x_535) { double t_536 = Lib.Min(1d, Lib.Max(0d, ((x_535 - a_533) / (J.N(b_534) - a_533))));
return ((t_536 * t_536) * (3d - (2d * t_536)));
}
Val cover_510 = J.F1((_164, h_537) => (Val)(((J.N(J.Get(h_537, N.wave, ref S[1630])) > 1d) ? (1d - sm_509((J.N(J.Get(h_537, N.wave, ref S[1631])) - 14d), J.Add(J.Get(h_537, N.wave, ref S[1632]), (Val)(22d)), Lib.Hypot((J.Xn(J.Get(pl_504, N.pos, ref S[1633]), ref S[1634]) - J.Xn(J.Get(h_537, N.pos, ref S[1635]), ref S[1636])), (J.Zn(J.Get(pl_504, N.pos, ref S[1637]), ref S[1638]) - J.Zn(J.Get(h_537, N.pos, ref S[1639]), ref S[1640]))))) : 0d)));
Val want_511 = Lib.Math_maxN(J.A0().AddAll(J.M(J.M(G_181, N.hearts, ref S[1641]), N.map, ref S[1642], cover_510)).Add(J.Get(J.Get(M_shaders.U_3, N.uGlobal, ref S[1643]), N.value, ref S[1644])));
if (J.T(J.Get(s_503, N.lighthouse, ref S[1645]))) { _ = (want_511 = (Val)(Lib.Max(J.N(want_511), (0.7d * (1d - sm_509(22d, (Val)(48d), Lib.Hypot((J.Xn(J.Get(pl_504, N.pos, ref S[1646]), ref S[1647]) - J.Xn(J.Get(J.Get(M_world.world_156, N.lighthouse, ref S[1648]), N.position, ref S[1649]), ref S[1650])), (J.Zn(J.Get(pl_504, N.pos, ref S[1651]), ref S[1652]) - J.Zn(J.Get(J.Get(M_world.world_156, N.lighthouse, ref S[1653]), N.position, ref S[1654]), ref S[1655])))))))));
}
_ = J.Set(G_181, N.warm, ref S[1658], (J.Gn(G_181, N.warm, ref S[1656]) + ((J.N(want_511) - J.Gn(G_181, N.warm, ref S[1657])) * Lib.Min(1d, (dt_502 * 1.3d)))));
double k_512 = J.Gn(G_181, N.warm, ref S[1659]);
_ = J.Set(skyWarm_170, N.value, ref S[1660], k_512);
_ = M_audio.setAwake_12(((k_512 > 0.5d) ? 1d : 0d));
if ((((J.T(J.At(J.Get(s_503, N.springs, ref S[1661]), 0d)) && J.T(J.At(J.Get(s_503, N.springs, ref S[1662]), 1d))) && J.T(J.At(J.Get(s_503, N.springs, ref S[1663]), 2d))) && J.Lt(J.Get(M_world.LAKE_85, N.level, ref S[1666]), J.Get(M_world.LAKE_85, N.full, ref S[1667])))) { _ = J.Set(M_world.LAKE_85, N.level, ref S[1670], Lib.Min(J.N(J.Get(M_world.LAKE_85, N.full, ref S[1668])), J.N(J.Add(J.Get(M_world.LAKE_85, N.level, ref S[1669]), (Val)((dt_502 * 1.3d))))));
}
_ = J.Set(M_world.world_156, N.beamLock, ref S[1674], (J.T(out Val t188, (J.T(out Val t189, J.Get(s_503, N.heart, ref S[1671])) ? J.Get(s_503, N.lighthouse, ref S[1672]) : t189)) ? (Val)(!J.T(J.Get(s_503, N.heart2, ref S[1673]))) : t188));
_ = J.Set(G_181, N.dark, ref S[1679], J.Add(J.Get(G_181, N.dark, ref S[1675]), (Val)(((((J.Eq(J.Get(G_181, N.region, ref S[1676]), (Val)("dusk")) && !J.T(J.Get(s_503, N.heart5, ref S[1677]))) ? 1d : 0d) - J.N(J.Get(G_181, N.dark, ref S[1678]))) * Lib.Min(1d, (dt_502 * 0.9d))))));
Val dk_513 = J.Get(G_181, N.dark, ref S[1680]);
_ = J.Set(skyDim_171, N.value, ref S[1681], (1d - (0.82d * J.N(dk_513))));
_ = J.M(J.M(J.Get(J.Get(scene_162, N.fog, ref S[1682]), N.color, ref S[1683]), N.copy, ref S[1684], J.At(J.Get(PAL_230, N.fog, ref S[1685]), 0d)), N.lerp, ref S[1686], J.At(J.Get(PAL_230, N.fog, ref S[1687]), 1d), k_512);
_ = J.M(J.Get(J.Get(scene_162, N.fog, ref S[1688]), N.color, ref S[1689]), N.lerp, ref S[1690], J.M(cB_228, N.set, ref S[1691], 724246d), dk_513);
_ = J.Set(J.Get(scene_162, N.fog, ref S[1693]), N.near, ref S[1694], ((((60d + (k_512 * 50d)) * fogK_237) * (1d - J.N(dk_513))) + (7d * J.N(dk_513))));
_ = J.Set(J.Get(scene_162, N.fog, ref S[1696]), N.far, ref S[1697], ((((430d + (k_512 * 170d)) * Lib.Min(1.2d, fogK_237)) * (1d - J.N(dk_513))) + (52d * J.N(dk_513))));
_ = J.M(J.M(J.Get(hemi_165, N.color, ref S[1698]), N.copy, ref S[1699], J.At(J.Get(PAL_230, N.hemi, ref S[1700]), 0d)), N.lerp, ref S[1701], J.At(J.Get(PAL_230, N.hemi, ref S[1702]), 1d), k_512);
_ = J.M(J.M(J.Get(hemi_165, N.groundColor, ref S[1703]), N.set, ref S[1704], 3817301d), N.lerp, ref S[1705], J.M(cB_228, N.set, ref S[1706], 9071176d), k_512);
_ = J.Set(hemi_165, N.intensity, ref S[1707], ((2.6d - (k_512 * 0.5d)) * (1d - (0.7d * J.N(dk_513)))));
_ = J.Set(J.Get(M_shaders.U_3, N.uLight, ref S[1709]), N.value, ref S[1710], ((0.86d + (k_512 * 0.04d)) * (1d - (0.6d * J.N(dk_513)))));
_ = J.M(J.M(J.Get(sun_166, N.color, ref S[1711]), N.copy, ref S[1712], J.At(J.Get(PAL_230, N.sun, ref S[1713]), 0d)), N.lerp, ref S[1714], J.At(J.Get(PAL_230, N.sun, ref S[1715]), 1d), k_512);
_ = J.Set(sun_166, N.intensity, ref S[1716], ((3d + (k_512 * 1.3d)) * (1d - (0.8d * J.N(dk_513)))));
{ Arr t193 = J.It(J.Get(G_181, N.mills, ref S[1717])); for (int it193 = 0; it193 < t193.n; it193++) { Val m_538 = t193.a[it193];
{ if ((J.N(J.Get(m_538, N.spin, ref S[1719])) > 0.05d)) { _ = J.Set(m_538, N.spin, ref S[1721], (J.N(J.Get(m_538, N.spin, ref S[1720])) * Lib.Max(0d, (1d - (dt_502 * 0.11d)))));
{ Arr t194 = J.It(J.Get(m_538, N.blades, ref S[1722])); for (int it194 = 0; it194 < t194.n; it194++) { Val b_539 = t194.a[it194];
{ _ = J.Set(J.Tmp(out Val t195, J.Get(b_539, N.rotation, ref S[1723])), N.z, ref S[1726], (J.Zn(t195, ref S[1724]) + (J.N(J.Get(m_538, N.spin, ref S[1725])) * dt_502)));
} } }
}
} } }
{ double tx_540 = (84d / J.N(SH_169));
Val r_541 = J.M(J.M(shR_167, N.set, ref S[1727], J.Z(sunDir_164, ref S[1728]), 0d, (-J.Xn(sunDir_164, ref S[1729]))), N.normalize, ref S[1730]);
Val u_542 = J.M(shU_168, N.crossVectors, ref S[1731], sunDir_164, r_541);
Val c_543 = J.M(J.Get(J.Get(sun_166, N.target, ref S[1732]), N.position, ref S[1733]), N.copy, ref S[1734], J.Get(pl_504, N.pos, ref S[1735]));
double a_544 = J.N(J.M(c_543, N.dot, ref S[1736], r_541));
double b_545 = J.N(J.M(c_543, N.dot, ref S[1737], u_542));
_ = J.M(J.M(c_543, N.addScaledVector, ref S[1738], r_541, ((Lib.Round((a_544 / tx_540)) * tx_540) - a_544)), N.addScaledVector, ref S[1739], u_542, ((Lib.Round((b_545 / tx_540)) * tx_540) - b_545));
_ = J.M(J.M(J.Get(sun_166, N.position, ref S[1740]), N.copy, ref S[1741], c_543), N.addScaledVector, ref S[1742], sunDir_164, 90d);
}
if ((J.T(J.Get(M_world.world_156, N.windmill, ref S[1743])) && (J.Gn(G_181, N.millSpin, ref S[1745]) > 0.05d))) { _ = J.Set(G_181, N.millSpin, ref S[1747], (J.Gn(G_181, N.millSpin, ref S[1746]) * Lib.Max(0d, (1d - (dt_502 * 0.25d)))));
{ Arr t196 = J.It(J.Get(J.Get(J.Get(M_world.world_156, N.windmill, ref S[1748]), N.userData, ref S[1749]), N.blades, ref S[1750])); for (int it196 = 0; it196 < t196.n; it196++) { Val b_546 = t196.a[it196];
{ _ = J.Set(J.Tmp(out Val t197, J.Get(b_546, N.rotation, ref S[1751])), N.z, ref S[1754], (J.Zn(t197, ref S[1752]) + (J.Gn(G_181, N.millSpin, ref S[1753]) * dt_502)));
} } }
}
return default(Val);
}
public static Val update_246(double dt_547) { _ = J.Set(G_181, N.time, ref S[1756], J.Add(J.Get(G_181, N.time, ref S[1755]), (Val)(dt_547)));
_ = J.Set(J.Get(M_shaders.U_3, N.uTime, ref S[1759]), N.value, ref S[1760], J.Get(G_181, N.time, ref S[1758]));
if ((J.Eq(J.Get(G_181, N.mode, ref S[1761]), (Val)("play")) && !J.T(J.Get(J.Get(M_ui.ui_15, N.pause, ref S[1762]), N.open, ref S[1763])))) { _ = J.Set(J.Get(G_181, N.state, ref S[1767]), N.playSecs, ref S[1768], ((J.T(out double t200, J.Gn(J.Get(G_181, N.state, ref S[1765]), N.playSecs, ref S[1766])) ? t200 : 0d) + dt_547));
}
Val pl_548 = J.Get(G_181, N.player, ref S[1769]);
Val s_549 = J.Get(G_181, N.state, ref S[1770]);
if (J.Eq(J.Get(G_181, N.mode, ref S[1771]), (Val)("title"))) { _ = J.Set(G_181, N.dtLast, ref S[1772], dt_547);
_ = J.Set(cam_191, N.yaw, ref S[1774], (J.Gn(cam_191, N.yaw, ref S[1773]) + (dt_547 * 0.07d)));
_ = J.M(pl_548, N.update, ref S[1775], dt_547, J.O(L33, 0d, 0d, (Val)J.O0(), (Val)J.O0()), J.Get(cam_191, N.yaw, ref S[1776]), G_181);
_ = J.Set(G_181, N.camView, ref S[1778], titleView_261(J.Get(G_181, N.time, ref S[1777])));
if (J.T(J.Get(G_181, N.ready, ref S[1779]))) { _ = updateTitle_270(M_input.input_9);
}
} else if (J.T(J.Get(J.Get(G_181, N.voyage, ref S[1780]), N.map, ref S[1781]))) { _ = J.M(J.Get(G_181, N.voyage, ref S[1782]), N.updateMap, ref S[1783], dt_547);
_ = J.M(M_ui.ui_15, N.prompt, ref S[1784], Val.Null);
_ = M_audio.updateAudio_28();
return default(Val);
} else if (J.T(J.Get(J.Get(G_181, N.atlas, ref S[1785]), N.open, ref S[1786]))) { _ = J.M(J.Get(G_181, N.atlas, ref S[1787]), N.tick, ref S[1788], dt_547, M_input.input_9);
_ = J.M(M_ui.ui_15, N.prompt, ref S[1789], Val.Null);
_ = M_audio.updateAudio_28();
return default(Val);
} else if (J.T(J.Get(J.Get(M_ui.ui_15, N.pause, ref S[1790]), N.open, ref S[1791]))) { _ = J.M(M_ui.ui_15, N.updatePause, ref S[1792], M_input.input_9);
if ((J.T(J.Get(J.Get(M_input.input_9, N.pressed, ref S[1793]), N.back, ref S[1794])) && J.T(J.Get(J.Get(M_ui.ui_15, N.pause, ref S[1795]), N.onBack, ref S[1796])))) { _ = M_audio.sfx_20((Val)("ui"), 1d);
_ = J.M(J.Get(M_ui.ui_15, N.pause, ref S[1797]), N.onBack, ref S[1798]);
} else if ((J.T(J.Get(J.Get(M_input.input_9, N.pressed, ref S[1799]), N.pause, ref S[1800])) || J.T(J.Get(J.Get(M_input.input_9, N.pressed, ref S[1801]), N.back, ref S[1802])))) { _ = J.M(M_ui.ui_15, N.closePause, ref S[1803]);
}

return default(Val);
} else { if ((J.T(J.Get(J.Get(M_input.input_9, N.pressed, ref S[1804]), N.pause, ref S[1805])) && !J.T(J.Get(G_181, N.cut, ref S[1806])))) { _ = openPause_258(0d);
return default(Val);
}
if (((((J.T(J.Get(J.Get(M_input.input_9, N.pressed, ref S[1807]), N.map, ref S[1808])) && !J.T(J.Get(G_181, N.cut, ref S[1809]))) && !J.T(J.Get(G_181, N.ferry, ref S[1810]))) && !J.T(J.Get(J.Get(G_181, N.voyage, ref S[1811]), N.travel, ref S[1812]))) && !J.T(J.M(M_ui.ui_15, N.dialogueActive, ref S[1813])))) { _ = J.M(J.Get(G_181, N.atlas, ref S[1814]), N.show, ref S[1815]);
return default(Val);
}
if (J.T(J.Get(J.Get(M_input.input_9, N.pressed, ref S[1816]), N.call, ref S[1817]))) { _ = J.M(J.Get(G_181, N.ray, ref S[1818]), N.call, ref S[1819]);
}
Val talking_552 = J.M(M_ui.ui_15, N.dialogueActive, ref S[1820]);
_ = J.Set(pl_548, N.frozen, ref S[1830], (J.T(out Val t201, (J.T(out Val t202, (J.T(out Val t203, (J.T(out Val t204, (J.T(out Val t205, talking_552) ? t205 : (Val)(!!J.T(J.Get(G_181, N.cut, ref S[1821]))))) ? t204 : (Val)(!!J.T(J.Get(G_181, N.ferry, ref S[1822]))))) ? t203 : (Val)(!!J.T(J.Get(J.Get(G_181, N.voyage, ref S[1823]), N.travel, ref S[1824]))))) ? t202 : (Val)(!!J.T(J.Get(G_181, N.celeb, ref S[1825]))))) ? t201 : (Val)((J.Gn(J.Get(G_181, N.sun, ref S[1828]), N.giveT, ref S[1829]) > 0d))));
Val it_553 = Val.Null;
if (((((!J.T(talking_552) && !J.T(J.Get(G_181, N.cut, ref S[1831]))) && !J.T(J.Get(G_181, N.ferry, ref S[1832]))) && !J.T(J.Get(G_181, N.camView, ref S[1833]))) && !J.T(J.Get(J.Get(G_181, N.voyage, ref S[1834]), N.travel, ref S[1835])))) { _ = (it_553 = (J.T(J.Get(pl_548, N.grounded, ref S[1836])) ? findInteract_220() : Val.Null));
_ = J.M(M_ui.ui_15, N.prompt, ref S[1837], (J.T(it_553) ? J.Get(it_553, N.html, ref S[1838]) : Val.Null));
if ((J.T(it_553) && J.T(J.Get(J.Get(M_input.input_9, N.pressed, ref S[1839]), N.interact, ref S[1840])))) { _ = J.M(it_553, N.act, ref S[1841]);
_ = J.Set(J.Get(M_input.input_9, N.pressed, ref S[1843]), N.spell1, ref S[1844], false);
_ = J.Set(J.Get(M_input.input_9, N.pressed, ref S[1846]), N.confirm, ref S[1847], false);
_ = J.Set(J.Get(M_input.input_9, N.pressed, ref S[1849]), N.jump, ref S[1850], false);
}
} else { _ = J.M(M_ui.ui_15, N.prompt, ref S[1851], Val.Null);
}
if ((!J.T(J.Get(pl_548, N.frozen, ref S[1852])) && !J.T(J.M(M_ui.ui_15, N.dialogueActive, ref S[1853])))) { if (J.T(J.Get(J.Get(M_input.input_9, N.pressed, ref S[1854]), N.swap1, ref S[1855]))) { _ = cycleSlot_226(1d);
}
if (J.T(J.Get(J.Get(M_input.input_9, N.pressed, ref S[1856]), N.swap2, ref S[1857]))) { _ = cycleSlot_226(2d);
}
if ((!J.T(it_553) || !J.T(J.Get(M_input.input_9, N.usingPad, ref S[1858])))) { if ((J.T(J.Get(J.Get(M_input.input_9, N.pressed, ref S[1859]), N.spell1, ref S[1860])) && J.T(J.Get(s_549, N.slot1, ref S[1861])))) { _ = castSlot_248("X", J.Get(s_549, N.slot1, ref S[1862]));
}
}
if ((J.T(J.Get(J.Get(M_input.input_9, N.pressed, ref S[1863]), N.spell2, ref S[1864])) && J.T(J.Get(s_549, N.slot2, ref S[1865])))) { _ = castSlot_248("Y", J.Get(s_549, N.slot2, ref S[1866]));
}
if (J.T(J.Get(J.Get(M_input.input_9, N.pressed, ref S[1867]), N.combo, ref S[1868]))) { if ((J.T(J.Get(s_549, N.slot1, ref S[1869])) && J.T(J.Get(s_549, N.slot2, ref S[1870])))) { if (J.T(J.M(J.Get(G_181, N.spells, ref S[1871]), N.combo, ref S[1872], J.Get(s_549, N.slot1, ref S[1873]), J.Get(s_549, N.slot2, ref S[1874])))) { _ = popSlot_247("RT");
}
} else if (J.T(J.Get(s_549, N.slot1, ref S[1875]))) { _ = castSlot_248("X", J.Get(s_549, N.slot1, ref S[1876]));
}

}
}
_ = J.M(J.Get(G_181, N.ray, ref S[1877]), N.update, ref S[1878], dt_547);
if (J.T(J.Get(J.Get(G_181, N.ray, ref S[1879]), N.riding, ref S[1880]))) { _ = J.M(J.Get(G_181, N.ray, ref S[1881]), N.ride, ref S[1882], dt_547, ((J.T(J.M(M_ui.ui_15, N.dialogueActive, ref S[1883])) || J.T(J.Get(G_181, N.cut, ref S[1884]))) ? J.O(L33, 0d, 0d, (Val)J.O0(), (Val)J.O0()) : M_input.input_9), cam_191);
} else if (J.T(J.Get(G_181, N.hang, ref S[1885]))) { _ = J.M(J.Get(G_181, N.hang, ref S[1886]), N.swing, ref S[1887], dt_547, ((J.T(J.M(M_ui.ui_15, N.dialogueActive, ref S[1888])) || J.T(J.Get(G_181, N.cut, ref S[1889]))) ? J.O(L33, 0d, 0d, (Val)J.O0(), (Val)J.O0()) : M_input.input_9), cam_191);
} else { _ = J.M(pl_548, N.update, ref S[1890], dt_547, (J.T(J.M(M_ui.ui_15, N.dialogueActive, ref S[1891])) ? J.O(L33, 0d, 0d, (Val)J.O0(), (Val)J.O0()) : M_input.input_9), J.Get(cam_191, N.yaw, ref S[1892]), G_181);
}

if (J.T(J.Get(G_181, N.cut, ref S[1893]))) { _ = updateCutscene_214(dt_547);
}
if (J.T(J.Get(G_181, N.ferry, ref S[1894]))) { _ = updateFerry_225(dt_547);
}
if ((J.Yn(J.Get(pl_548, N.pos, ref S[1901]), ref S[1902]) < (J.Eq(J.Get(G_181, N.level, ref S[1903]), (Val)("moon")) ? (J.Yn(M_world.MOON_40, ref S[1904]) - 75d) : (J.Eq(J.Get(G_181, N.level, ref S[1905]), (Val)("sun")) ? (J.Yn(M_world.SUN_65, ref S[1906]) - 40d) : (-34d))))) { _ = M_audio.sfx_20((Val)("fall"), 1d);
if ((J.T((J.NN(out Val t209, J.Get(J.Get(G_181, N.state, ref S[1907]), N.bell, ref S[1908])) ? J.Get(t209, N.done, ref S[1909]) : default(Val))) && ((J.N(J.Get(G_181, N.time, ref S[1912])) - J.N((J.NN(out Val t211, J.Get(G_181, N.wardT, ref S[1913])) ? t211 : (Val)((-99d))))) > 20d))) { _ = J.Set(G_181, N.wardT, ref S[1915], J.Get(G_181, N.time, ref S[1914]));
_ = J.M(M_ui.ui_15, N.hint, ref S[1916], "The Bubble Ward caught you.", 3d);
} else { _ = J.Set(pl_548, N.hp, ref S[1918], (J.Gn(pl_548, N.hp, ref S[1917]) - 1d));
}
_ = respawn_196((J.Gn(pl_548, N.hp, ref S[1920]) <= 0d));
} else if ((J.Gn(pl_548, N.hp, ref S[1922]) <= 0d)) { _ = respawn_196(true);
}

_ = J.Set(G_181, N.region, ref S[1930], (J.T(out Val t212, M_world.regionAt_124(J.Xn(J.Get(pl_548, N.pos, ref S[1923]), ref S[1924]), J.Zn(J.Get(pl_548, N.pos, ref S[1925]), ref S[1926]), J.Y(J.Get(pl_548, N.pos, ref S[1927]), ref S[1928]))) ? t212 : J.Get(G_181, N.region, ref S[1929])));
if (((!J.T(J.Get(G_181, N.ferry, ref S[1931])) && !J.T(J.Get(J.Get(G_181, N.voyage, ref S[1932]), N.travel, ref S[1933]))) && !J.Eq(M_levels.levelFor_14(J.Get(G_181, N.region, ref S[1934])), J.Get(G_181, N.level, ref S[1935])))) { _ = enterLevel_223(M_levels.levelFor_14(J.Get(G_181, N.region, ref S[1936])));
}
if ((((((J.T(J.Get(pl_548, N.grounded, ref S[1937])) && !J.T(J.Get(pl_548, N.standingOn, ref S[1938]))) && !J.T(J.Get(G_181, N.ferry, ref S[1939]))) && !J.Eq(J.Get(G_181, N.region, ref S[1940]), J.Get(s_549, N.checkpoint, ref S[1941]))) && J.T(J.GetK(SPAWN_195, J.Get(G_181, N.region, ref S[1942])))) && J.T(M_world.regionAt_124(J.Xn(J.Get(pl_548, N.pos, ref S[1943]), ref S[1944]), J.Zn(J.Get(pl_548, N.pos, ref S[1945]), ref S[1946]), J.Y(J.Get(pl_548, N.pos, ref S[1947]), ref S[1948]))))) { _ = J.Set(s_549, N.checkpoint, ref S[1950], J.Get(G_181, N.region, ref S[1949]));
_ = queueSave_188();
}
if (((((J.Eq(J.Get(G_181, N.region, ref S[1951]), (Val)("dusk")) && !J.T(J.Get(s_549, N.heart5, ref S[1952]))) && !J.T(J.Get(G_181, N.cut, ref S[1953]))) && !J.T(J.Get(G_181, N.ferry, ref S[1954]))) && !J.T(J.M(M_ui.ui_15, N.dialogueActive, ref S[1955])))) { Val wh_554 = J.At(J.Get(J.Get(G_181, N.spells, ref S[1956]), N.whirls, ref S[1957]), 0d);
Val safe_555 = (J.T(out Val t213, (J.T(out Val t214, J.M(G_181, N.inLight, ref S[1958], J.X(J.Get(pl_548, N.pos, ref S[1959]), ref S[1960]), J.Z(J.Get(pl_548, N.pos, ref S[1961]), ref S[1962]), (-1.5d))) ? t214 : (J.T(out Val t215, wh_554) ? (Val)((Lib.Hypot((J.Xn(J.Get(wh_554, N.pos, ref S[1971]), ref S[1972]) - J.Xn(J.Get(pl_548, N.pos, ref S[1973]), ref S[1974])), (J.Zn(J.Get(wh_554, N.pos, ref S[1975]), ref S[1976]) - J.Zn(J.Get(pl_548, N.pos, ref S[1977]), ref S[1978]))) < 8d)) : t215))) ? t213 : J.Get(G_181, N.peace, ref S[1979]));
_ = J.Set(G_181, N.darkT, ref S[1983], (J.T(safe_555) ? Lib.Max(0d, (J.Gn(G_181, N.darkT, ref S[1980]) - (dt_547 * 2.5d))) : (J.Gn(G_181, N.darkT, ref S[1981]) + (dt_547 * (J.T(out double t216, J.Gn(G_181, N.darkRate, ref S[1982])) ? t216 : 1d)))));
if ((J.Gn(G_181, N.darkT, ref S[1985]) > 3.4d)) { _ = J.Set(G_181, N.darkT, ref S[1986], 0.9d);
_ = J.Set(pl_548, N.hp, ref S[1988], (J.Gn(pl_548, N.hp, ref S[1987]) - 1d));
_ = M_audio.sfx_20((Val)("hurt"), 1d);
_ = M_input.rumble_8(0.7d, 0.4d, 250d);
_ = J.M(M_ui.ui_15, N.flash, ref S[1989], 0.4d, "#140a26");
_ = J.M(G_181, N.hintOnce, ref S[1990], "dark", "The dark of Duskmoor wears you down. Stay inside the glow of a lantern or a pyre.", 8d);
}
} else { _ = J.Set(G_181, N.darkT, ref S[1991], 0d);
}
_ = J.M(M_ui.ui_15, N.dark, ref S[1992], (J.Gn(G_181, N.darkT, ref S[1993]) / 3.4d));
if (J.Eq(J.Get(s_549, N.checkpoint, ref S[1994]), (Val)("main"))) { if (!J.T(J.Get(J.Get(s_549, N.seen, ref S[1995]), N.arrive, ref S[1996]))) { _ = J.Set(J.Get(s_549, N.seen, ref S[1998]), N.arrive, ref S[1999], 1d);
if (!J.T(J.Get(s_549, N.heart, ref S[2000]))) { _ = J.M(M_ui.ui_15, N.banner, ref S[2001], "a sleeping isle", "Emberfall", "Its colour is gone, but not for good");
}
}
}
if (((!J.T(J.Get(s_549, N.crown, ref S[2002])) && J.T(J.Get(G_181, N.blossom, ref S[2003]))) && (J.N(J.M(J.Get(pl_548, N.pos, ref S[2008]), N.distanceTo, ref S[2009], J.Get(J.Get(G_181, N.blossom, ref S[2010]), N.position, ref S[2011]))) < 2.4d))) { _ = J.Set(s_549, N.crown, ref S[2012], true);
_ = J.Set(s_549, N.maxHp, ref S[2014], (J.Gn(s_549, N.maxHp, ref S[2013]) + 1d));
_ = J.Set(pl_548, N.maxHp, ref S[2016], J.Get(s_549, N.maxHp, ref S[2015]));
_ = J.Set(pl_548, N.hp, ref S[2018], J.Get(s_549, N.maxHp, ref S[2017]));
_ = J.Set(J.Get(G_181, N.blossom, ref S[2020]), N.visible, ref S[2021], false);
_ = M_audio.sfx_20((Val)("wisp"), 1d);
_ = M_fx.burst_22(J.Get(J.Get(G_181, N.blossom, ref S[2022]), N.position, ref S[2023]), J.O(L6, 70d, 16752324d, 8d, 1.2d, 0.6d));
_ = J.M(M_ui.ui_15, N.banner, ref S[2024], "a secret in the sky", "Heart Blossom", "One more heart");
_ = J.M(G_181, N.addMotes, ref S[2025], 15d);
_ = save_189();
}
}



{ Arr t219 = J.Keys(J.Get(G_181, N.wisps, ref S[2026])); for (int it219 = 0; it219 < t219.n; it219++) { string k_556 = J.S(t219.a[it219]);
{ _ = J.M(J.GetK(J.Get(G_181, N.wisps, ref S[2027]), k_556), N.update, ref S[2028], dt_547, G_181);
} } }
_ = J.M(J.Get(G_181, N.motes, ref S[2029]), N.update, ref S[2030], dt_547, G_181);
{ Arr t220 = J.It(J.Get(G_181, N.braziers, ref S[2031])); for (int it220 = 0; it220 < t220.n; it220++) { Val b_557 = t220.a[it220];
{ _ = J.M(b_557, N.update, ref S[2032], dt_547, G_181);
} } }
{ Arr t221 = J.It(J.Get(G_181, N.brambles, ref S[2033])); for (int it221 = 0; it221 < t221.n; it221++) { Val b_558 = t221.a[it221];
{ _ = J.M(b_558, N.update, ref S[2034], dt_547, G_181);
} } }
{ Arr t222 = J.It(J.Get(G_181, N.gloomlings, ref S[2035])); for (int it222 = 0; it222 < t222.n; it222++) { Val g_559 = t222.a[it222];
{ _ = J.M(g_559, N.update, ref S[2036], dt_547, G_181);
} } }
{ Arr t223 = J.It(J.Get(G_181, N.springs, ref S[2037])); for (int it223 = 0; it223 < t223.n; it223++) { Val b_560 = t223.a[it223];
{ _ = J.M(b_560, N.update, ref S[2038], dt_547, G_181);
} } }
{ Arr t224 = J.It(J.Get(G_181, N.seeds, ref S[2039])); for (int it224 = 0; it224 < t224.n; it224++) { Val b_561 = t224.a[it224];
{ _ = J.M(b_561, N.update, ref S[2040], dt_547, G_181);
} } }
{ Arr t225 = J.It(J.Get(G_181, N.chimes, ref S[2041])); for (int it225 = 0; it225 < t225.n; it225++) { Val b_562 = t225.a[it225];
{ _ = J.M(b_562, N.update, ref S[2042], dt_547, G_181);
} } }
{ Arr t226 = J.It(J.Get(G_181, N.vents, ref S[2043])); for (int it226 = 0; it226 < t226.n; it226++) { Val b_563 = t226.a[it226];
{ _ = J.M(b_563, N.update, ref S[2044], dt_547, G_181);
} } }
{ Arr t227 = J.It(J.Get(G_181, N.pyres, ref S[2045])); for (int it227 = 0; it227 < t227.n; it227++) { Val b_564 = t227.a[it227];
{ _ = J.M(b_564, N.update, ref S[2046], dt_547, G_181);
} } }
{ Arr t228 = J.It(J.Get(G_181, N.lanterns, ref S[2047])); for (int it228 = 0; it228 < t228.n; it228++) { Val b_565 = t228.a[it228];
{ _ = J.M(b_565, N.update, ref S[2048], dt_547, G_181);
} } }
{ Arr t229 = J.It(J.Get(G_181, N.sparks, ref S[2049])); for (int it229 = 0; it229 < t229.n; it229++) { Val b_566 = t229.a[it229];
{ _ = J.M(b_566, N.update, ref S[2050], dt_547, G_181);
} } }
_ = J.M(J.Get(G_181, N.heart4, ref S[2051]), N.update, ref S[2052], dt_547, G_181);
_ = J.M(J.Get(G_181, N.heart5, ref S[2053]), N.update, ref S[2054], dt_547, G_181);
{ Arr t230 = J.It(J.Get(G_181, N.arenaLamps, ref S[2055])); for (int it230 = 0; it230 < t230.n; it230++) { Val b_567 = t230.a[it230];
{ _ = J.M(b_567, N.update, ref S[2056], dt_547, G_181);
} } }
_ = J.M(J.Get(G_181, N.heart3, ref S[2057]), N.update, ref S[2058], dt_547, G_181);
_ = J.M(J.Get(G_181, N.heart, ref S[2059]), N.update, ref S[2060], dt_547, G_181);
_ = J.M(J.Get(G_181, N.heart2, ref S[2061]), N.update, ref S[2062], dt_547, G_181);
_ = J.M(J.Get(G_181, N.keeper, ref S[2063]), N.update, ref S[2064], dt_547, G_181);
if (J.T(J.Get(G_181, N.orrin, ref S[2065]))) { _ = J.M(J.Get(G_181, N.orrin, ref S[2066]), N.update, ref S[2067], dt_547, G_181);
} else if ((J.T(J.Get(J.Get(G_181, N.state, ref S[2068]), N.sunEnd, ref S[2069])) && J.Eq(J.Get(G_181, N.level, ref S[2070]), (Val)("home")))) { _ = goHome_253();
}

_ = J.M(J.Get(G_181, N.quests, ref S[2071]), N.update, ref S[2072], dt_547);
_ = J.M(J.Get(G_181, N.missions, ref S[2073]), N.update, ref S[2074], dt_547);
_ = J.M(J.Get(G_181, N.wonders, ref S[2075]), N.update, ref S[2076], dt_547);
_ = J.M(J.Get(G_181, N.cinder, ref S[2077]), N.update, ref S[2078], dt_547);
_ = J.M(J.Get(G_181, N.cisles, ref S[2079]), N.update, ref S[2080], dt_547);
{ Arr t231 = J.It(J.Get(G_181, N.extras, ref S[2081])); for (int it231 = 0; it231 < t231.n; it231++) { Val m_568 = t231.a[it231];
{ _ = J.M(m_568, N.update, ref S[2082], dt_547);
} } }
_ = J.M(J.Get(G_181, N.voyage, ref S[2083]), N.update, ref S[2084], dt_547);
_ = J.M(J.Get(G_181, N.home, ref S[2085]), N.update, ref S[2086], dt_547);
_ = updateRoads_219(dt_547);
if (J.T(J.Get(G_181, N.pip, ref S[2087]))) { _ = J.M(J.Get(G_181, N.pip, ref S[2088]), N.update, ref S[2089], dt_547, G_181);
}
_ = J.M(J.Get(G_181, N.spells, ref S[2090]), N.update, ref S[2091], dt_547);
_ = M_world.updateWorld_165(dt_547, J.N(J.Get(G_181, N.time, ref S[2092])), J.Get(pl_548, N.pos, ref S[2093]));
if (J.T(J.Get(G_181, N.blossom, ref S[2094]))) { _ = J.Set(J.Tmp(out Val t232, J.Get(J.Get(G_181, N.blossom, ref S[2095]), N.rotation, ref S[2096])), N.y, ref S[2098], (J.Yn(t232, ref S[2097]) + dt_547));
_ = J.Set(J.Get(J.Get(G_181, N.blossom, ref S[2103]), N.position, ref S[2104]), N.y, ref S[2105], (J.Gn(G_181, N.blossomY, ref S[2101]) + (Lib.Sin((J.N(J.Get(G_181, N.time, ref S[2102])) * 2d)) * 0.2d)));
}
_ = M_fx.updateFx_23(dt_547);
_ = M_fx.tickBeacons_28(dt_547);
_ = updateLook_245(dt_547);
_ = updateCamera_194(dt_547, false);
{ Val f_569 = (J.T(out Val t234, (J.NN(out Val t235, J.Get(G_181, N.camView, ref S[2106])) ? J.Get(t235, N.fov, ref S[2107]) : default(Val))) ? t234 : (Val)(58d));
if (!J.Eq(J.Get(camera_163, N.fov, ref S[2108]), f_569)) { _ = J.Set(camera_163, N.fov, ref S[2109], f_569);
_ = J.M(camera_163, N.updateProjectionMatrix, ref S[2110]);
}
}
if (J.T(J.Get(G_181, N.camView, ref S[2111]))) { _ = J.M(J.Get(camera_163, N.position, ref S[2112]), N.copy, ref S[2113], J.Get(J.Get(G_181, N.camView, ref S[2114]), N.pos, ref S[2115]));
_ = J.M(camera_163, N.lookAt, ref S[2116], J.Get(J.Get(G_181, N.camView, ref S[2117]), N.at, ref S[2118]));
if (J.NN(out Val t236, J.Get(G_181, N.backdrop, ref S[2119]))) { _ = J.M(t236, N.update, ref S[2120], 0d); }
} else if (J.T(J.Get(G_181, N.celeb, ref S[2121]))) { Val c_570 = J.Get(G_181, N.celeb, ref S[2122]);
_ = J.Set(c_570, N.t, ref S[2124], J.Add(J.Get(c_570, N.t, ref S[2123]), (Val)(dt_547)));
double a_571 = ((J.Gn(pl_548, N.yaw, ref S[2125]) + 0.45d) - (J.N(J.Get(c_570, N.t, ref S[2126])) * 0.12d));
double R_572 = (6.2d - (Lib.Min(1d, J.N(J.Get(c_570, N.t, ref S[2127]))) * 1.2d));
Val p_573 = J.Get(pl_548, N.pos, ref S[2128]);
_ = J.M(J.Get(camera_163, N.position, ref S[2129]), N.set, ref S[2130], (J.Xn(p_573, ref S[2131]) + (Lib.Sin(a_571) * R_572)), (J.Yn(p_573, ref S[2132]) + 1.8d), (J.Zn(p_573, ref S[2133]) + (Lib.Cos(a_571) * R_572)));
_ = J.M(camera_163, N.lookAt, ref S[2134], J.X(p_573, ref S[2135]), (J.Yn(p_573, ref S[2136]) + 1.2d), J.Z(p_573, ref S[2137]));
if (((J.N(J.Get(c_570, N.t, ref S[2139])) > 0.5d) && !J.T(J.Get(c_570, N.shown, ref S[2140])))) { _ = J.Set(c_570, N.shown, ref S[2141], true);
_ = J.M(M_ui.ui_15, N.banner, ref S[2142], string.Concat("<span style=\"font-family:var(--sc);font-weight:700;font-style:normal;font-size:4.4vh;color:#ffd25a\">", J.S(J.Get(c_570, N.small, ref S[2143])), "</span>"), J.Get(c_570, N.big, ref S[2144]), string.Concat("<span style=\"font-family:var(--disp);font-size:3.4vh\">", J.S(J.Get(c_570, N.sub, ref S[2145])), "</span>"));
}
if ((J.N(J.Get(c_570, N.t, ref S[2147])) > 4.2d)) { _ = J.Set(G_181, N.celeb, ref S[2148], Val.Null);
_ = J.Set(cam_191, N.yaw, ref S[2150], (J.Gn(pl_548, N.yaw, ref S[2149]) + Math.PI));
_ = J.M(M_ui.ui_15, N.showHud, ref S[2151], true);
}
} else if (((J.Gn(G_181, N.titleBlend, ref S[2153]) > 0d) && J.T(J.Get(TITLE_259, N.view, ref S[2154])))) { _ = J.Set(G_181, N.titleBlend, ref S[2156], Lib.Max(0d, (J.Gn(G_181, N.titleBlend, ref S[2155]) - (dt_547 / 1.6d))));
double k_574 = ((J.Gn(G_181, N.titleBlend, ref S[2157]) * J.Gn(G_181, N.titleBlend, ref S[2158])) * (3d - (2d * J.Gn(G_181, N.titleBlend, ref S[2159]))));
Val v_575 = J.Get(TITLE_259, N.view, ref S[2160]);
Val at_576 = J.M(J.M(J.M(camera_163, N.getWorldDirection, ref S[2161], (Val)new Three.Vector3()), N.multiplyScalar, ref S[2162], 10d), N.add, ref S[2163], J.Get(camera_163, N.position, ref S[2164]));
_ = J.M(J.Get(camera_163, N.position, ref S[2165]), N.lerp, ref S[2166], J.Get(v_575, N.pos, ref S[2167]), k_574);
_ = J.M(camera_163, N.lookAt, ref S[2168], J.M(at_576, N.lerp, ref S[2169], J.Get(v_575, N.at, ref S[2170]), k_574));
}


_ = J.M(J.Get(J.Get(M_shaders.U_3, N.uPlayer, ref S[2171]), N.value, ref S[2172]), N.copy, ref S[2173], J.Get(pl_548, N.pos, ref S[2174]));
if ((!J.T(J.Get(G_181, N.cut, ref S[2175])) && !J.T(J.Get(G_181, N.paused, ref S[2176])))) { _ = J.M(J.Get(G_181, N.charms, ref S[2177]), N.update, ref S[2178], dt_547);
}
_ = J.M(M_ui.ui_15, N.update, ref S[2179], dt_547, M_input.input_9);
_ = J.M(J.Get(G_181, N.atlas, ref S[2180]), N.update, ref S[2181], dt_547, (((!J.T(J.M(M_ui.ui_15, N.dialogueActive, ref S[2182])) && !J.T(J.Get(G_181, N.cut, ref S[2183]))) && !J.T(J.Get(G_181, N.camView, ref S[2184]))) && !J.T(J.Get(G_181, N.ferry, ref S[2185]))));
_ = J.M(M_ui.ui_15, N.hearts, ref S[2186], J.Get(pl_548, N.hp, ref S[2187]), J.Get(pl_548, N.maxHp, ref S[2188]));
{ Val ga_577 = (J.T(out Val t238, J.Get(J.Get(G_181, N.guardians, ref S[2189]), N.active, ref S[2190])) ? t238 : J.Get(J.Get(G_181, N.sun, ref S[2191]), N.active, ref S[2192]));
Val ch_578 = (J.NN(out Val t239, J.Get(G_181, N.missions, ref S[2193])) ? J.Get(t239, N.active, ref S[2194]) : default(Val));
if (J.T(ga_577)) { _ = J.M(M_ui.ui_15, N.boss, ref S[2195], J.Get(ga_577, N.frac, ref S[2196]), J.M(J.Get(ga_577, N.name, ref S[2197]), N.replace, ref S[2198], Lib.Regex("^the ", ""), "The "));
} else if (J.T(ch_578)) { _ = J.M(M_ui.ui_15, N.boss, ref S[2199], Lib.Max(0d, (J.Gn(ch_578, N.hp, ref S[2200]) / J.Gn(ch_578, N.maxHp, ref S[2201]))), J.Get(ch_578, N.name, ref S[2202]));
} else { _ = J.M(M_ui.ui_15, N.boss, ref S[2203], ((J.T(J.Get(J.Get(G_181, N.hush, ref S[2204]), N.dead, ref S[2205])) || J.Eq(J.Get(J.Get(G_181, N.hush, ref S[2206]), N.state, ref S[2207]), (Val)("sleep"))) ? Val.Null : (Val)((J.Gn(J.Get(G_181, N.hush, ref S[2208]), N.hp, ref S[2209]) / J.Gn(J.Get(G_181, N.hush, ref S[2210]), N.maxHp, ref S[2211])))));
}

}
Val sp_550 = J.Get(G_181, N.spells, ref S[2212]);
Val key_551 = ((J.T(J.Get(s_549, N.slot1, ref S[2213])) && J.T(J.Get(s_549, N.slot2, ref S[2214]))) ? M_spells.comboKey_16(J.Get(s_549, N.slot1, ref S[2215]), J.Get(s_549, N.slot2, ref S[2216])) : Val.Null);
_ = J.M(M_ui.ui_15, N.slots, ref S[2217], J.Get(s_549, N.slot1, ref S[2218]), J.Get(s_549, N.slot2, ref S[2219]), key_551, (J.T(J.Get(s_549, N.slot1, ref S[2220])) ? (J.N(J.GetK(J.Get(sp_550, N.cd, ref S[2221]), J.Get(s_549, N.slot1, ref S[2222]))) / J.N(J.GetK(M_spells.COOLDOWN_15, J.Get(s_549, N.slot1, ref S[2223])))) : 0d), (J.T(J.Get(s_549, N.slot2, ref S[2224])) ? (J.N(J.GetK(J.Get(sp_550, N.cd, ref S[2225]), J.Get(s_549, N.slot2, ref S[2226]))) / J.N(J.GetK(M_spells.COOLDOWN_15, J.Get(s_549, N.slot2, ref S[2227])))) : 0d), (J.N(J.Get(J.Get(sp_550, N.cd, ref S[2228]), N.combo, ref S[2229])) / J.N(J.Get(M_spells.COOLDOWN_15, N.combo, ref S[2230]))));
_ = M_audio.updateAudio_28();
if (((saveT_187 > 0d) && ((saveT_187 = (saveT_187 - dt_547)) <= 0d))) { _ = save_189();
}
return default(Val);
}
public static Val popSlot_247(string id_579) { Val e_580 = J.M(Lib.g_document, N.getElementById, ref S[2231], ("slot-" + id_579));
if (J.T(e_580)) { _ = J.M(J.Get(e_580, N.classList, ref S[2232]), N.remove, ref S[2233], "fire");
_ = J.Void(J.Get(e_580, N.offsetWidth, ref S[2234]));
_ = J.M(J.Get(e_580, N.classList, ref S[2235]), N.add, ref S[2236], "fire");
}
return default(Val);
}
public static Val castSlot_248(string id_581, Val kind_582) { if (J.T(J.M(J.Get(G_181, N.spells, ref S[2237]), N.cast, ref S[2238], kind_582))) { _ = popSlot_247(id_581);
}
return default(Val);
}
public static string endPage_249(Val lines_583, string facts_584) { return (J.S(J.M(J.M(lines_583, N.map, ref S[2239], J.F1((_169, l_585) => (Val)(string.Concat("<p class=\"pg-next\">", J.S(l_585), "</p>")))), N.join, ref S[2240], "")) + string.Concat("<p class=\"pg-foot\">", facts_584, "</p>"));
}
public static Val sunEnding_250() { Val s_586 = J.Get(G_181, N.state, ref S[2241]);
Val page_587 = J.F0((_171) => (Val)(endPage_249(J.A("Fed the sun. Trimmed the lamps. Sent the morning out to every world.", "A good day."), string.Concat(new string[] { J.S(J.M(J.Get(G_181, N.missions, ref S[2242]), N.count, ref S[2243])), " of ", J.S(J.M(J.Get(G_181, N.missions, ref S[2244]), N.total, ref S[2245])), " sun shards &nbsp;&middot;&nbsp; ", J.S(J.M(J.Get(G_181, N.quests, ref S[2246]), N.count, ref S[2247])), " of ", J.S(J.Len(J.Get(J.Get(G_181, N.quests, ref S[2248]), N.all, ref S[2249]))), " heart blossoms &nbsp;&middot;&nbsp; ", playTime_255(), "<br>Orrin is waiting at the ship. Thank you for playing." }))));
_ = J.Set(J.Get(M_shaders.U_3, N.uGlobal, ref S[2251]), N.value, ref S[2252], 1d);
_ = J.Set(s_586, N.sunEnd, ref S[2253], 1d);
_ = J.M(M_ui.ui_15, N.openPause, ref S[2254], J.A(J.O(L34, J.F0((_172) => (Val)("Take Orrin home")), J.F0((_173) => { _ = J.M(M_ui.ui_15, N.closePause, ref S[2255]);
_ = J.M(M_ui.ui_15, N.objective, ref S[2256], "Sail home", 12d);
return default(Val);
}), page_587)), "Morning", false);
_ = J.M(G_181, N.save, ref S[2257]);
return default(Val);
}
public static Val celebrate_251(Val small_588, Val big_589, Val sub_590) { Val pl_591 = J.Get(G_181, N.player, ref S[2258]);
_ = J.Set(G_181, N.celeb, ref S[2259], J.O(L35, 0d, small_588, big_589, sub_590));
_ = J.M(J.Get(pl_591, N.vel, ref S[2260]), N.set, ref S[2261], 0d, 0d, 0d);
_ = J.M(M_ui.ui_15, N.showHud, ref S[2262], false);
_ = J.M(pl_591, N.play, ref S[2263], "Cheer", 0.15d, true, 1d);
_ = J.Set(pl_591, N.lockT, ref S[2264], 4d);
_ = M_audio.sfx_20((Val)("fanfare"), 1d);
_ = M_input.rumble_8(0.6d, 0.4d, 300d);
_ = M_fx.burst_22(J.M(J.M(J.Get(pl_591, N.pos, ref S[2265]), N.clone, ref S[2266]), N.setY, ref S[2267], (J.Yn(J.Get(pl_591, N.pos, ref S[2268]), ref S[2269]) + 1.6d)), J.O(L6, 80d, 16765530d, 6d, 1.4d, 0.5d));
if (J.NN(out Val t241, J.Get(G_181, N.shake, ref S[2270]))) { _ = J.CS(t241, G_181, 0.15d); }
return default(Val);
}
public static Val goHome_253() { if ((!J.T(J.Get(J.Get(G_181, N.state, ref S[2271]), N.sunEnd, ref S[2272])) || J.T(J.Get(G_181, N.orrin, ref S[2273])))) { return default(Val);
}
_ = J.Set(G_181, N.orrin, ref S[2274], J.New((Val)M_entities.Keeper_89, "orrin", M_world.P_134((Val)("home"), (-4.6d), 1.6d, 0d), scene_162));
_ = J.Set(J.Get(J.Get(J.Get(G_181, N.orrin, ref S[2278]), N.model, ref S[2279]), N.userData, ref S[2280]), N.level, ref S[2281], "home");
_ = M_levels.placeNew_13(J.Get(J.Get(G_181, N.orrin, ref S[2282]), N.model, ref S[2283]));
return default(Val);
}
public static Val placeName_254(Val id_592) { return ((J.Eq(id_592, (Val)("home")) || !J.T(J.GetK(ISLE_182, id_592))) ? (Val)("Lantern Rest") : J.Get(J.GetK(ISLE_182, id_592), N.name, ref S[2284]));
}
public static string playTime_255() { double m_593 = Lib.Round(((J.T(out double t243, J.Gn(J.Get(G_181, N.state, ref S[2285]), N.playSecs, ref S[2286])) ? t243 : 0d) / 60d));
return ((m_593 >= 60d) ? string.Concat(J.S(Math.Floor((m_593 / 60d))), " h ", J.S((m_593 % 60d)), " min") : string.Concat(J.S(m_593), " min"));
}
public static string journeyPage_256() { Val s_594 = J.Get(G_181, N.state, ref S[2287]);
Val nx_595 = J.M(J.Get(G_181, N.atlas, ref S[2288]), N.next, ref S[2289]);
Val W_596 = (Val)J.O0().Put(N.wisp, "Wispwild").Put(N.cinder, "Cinderglass").Spread(Lib.Object_fromEntries(J.M(M_world.SOLO_64, N.map, ref S[2290], J.F1((_179, w_599) => J.A(w_599, J.Get(J.GetK(ISLE_182, w_599), N.name, ref S[2291]))))));
string frac_597(Val a_600, Val b_601) => (J.T(b_601) ? string.Concat(new string[] { "<span class=\"", (J.Ge(a_600, b_601) ? "ok" : (J.T(a_600) ? "" : "dim")), "\">", J.S(a_600), " / ", J.S(b_601), "</span>" }) : "<span class=\"dim\">&ndash;</span>");
string html_598 = ((J.T(nx_595) ? string.Concat("<div class=\"pg-next\">", J.S(J.M(J.Get(nx_595, N.t, ref S[2292]), N.replace, ref S[2293], Lib.Regex("&nbsp;", "g"), " ")), "</div>") : "") + string.Concat(new string[] { "<div class=\"pg-h\">Sun shards &nbsp;", J.S(J.M(J.Get(G_181, N.missions, ref S[2294]), N.count, ref S[2295])), " / ", J.S(J.M(J.Get(G_181, N.missions, ref S[2296]), N.total, ref S[2297])), "</div>" }));
{ Arr t244 = J.It(Lib.Object_keys(W_596)); for (int it244 = 0; it244 < t244.n; it244++) { Val w_602 = t244.a[it244];
{ Val ids_603 = J.M((J.Eq(w_602, (Val)("wisp")) ? J.A("home") : J.A()), N.concat, ref S[2298], J.M(ORDER_183, N.filter, ref S[2299], J.F1((_181, id_604) => (Val)((known_184(id_604) && J.Eq(J.C(M_atlas.worldOfLevel_15, id_604), w_602))))));
if ((!J.T(J.Len(ids_603)) || (!J.Eq(w_602, (Val)("wisp")) && !J.T(J.M(ids_603, N.some, ref S[2300], J.F1((_182, id_605) => (Val)(!J.Eq(id_605, (Val)("home"))))))))) { continue;
}
_ = (html_598 += string.Concat("<div class=\"pg-h\">", J.S(J.GetK(W_596, w_602)), "</div><table class=\"pg-t\"><tr><th>Isle</th><th>Heart</th><th class=\"n\">Blossoms</th><th class=\"n\">Sparklings</th></tr>"));
{ Arr t246 = J.It(ids_603); for (int it246 = 0; it246 < t246.n; it246++) { Val id_606 = t246.a[it246];
{ Val t247 = (J.Eq(id_606, (Val)("home")) ? J.A(0d, 0d) : J.M(J.Get(G_181, N.quests, ref S[2301]), N.countOn, ref S[2302], id_606));
Val ba_607 = J.At(t247, 0d);
Val bb_608 = J.At(t247, 1d);
Val sp_609 = J.M(J.Get(G_181, N.sparks, ref S[2303]), N.filter, ref S[2304], J.F1((_183, q_610) => (Val)(J.Eq(J.Get(q_610, N.isle, ref S[2305]), id_606))));
_ = (html_598 += string.Concat(new string[] { "<tr><td>", J.S(placeName_254(id_606)), "</td><td>", (J.Eq(id_606, (Val)("home")) ? "<span class=\"dim\">&ndash;</span>" : (J.T(J.GetK(s_594, J.Get(J.GetK(ISLE_182, id_606), N.flag, ref S[2306]))) ? "<span class=\"ok\">awake</span>" : "<span class=\"dim\">asleep</span>")), "</td><td class=\"n\">", frac_597(ba_607, bb_608), "</td><td class=\"n\">", frac_597((Val)(J.Len(J.M(sp_609, N.filter, ref S[2307], J.F1((_184, q_611) => J.Get(q_611, N.taken, ref S[2308]))))), (Val)(J.Len(sp_609))), "</td></tr>" }));
} } }
_ = (html_598 += "</table>");
} } }
return (html_598 + string.Concat(new string[] { "<div class=\"pg-foot\">", J.S(J.M(J.Get(G_181, N.home, ref S[2309]), N.journal, ref S[2310])), " &nbsp;&middot;&nbsp; Motes ", J.S(J.Get(s_594, N.motes, ref S[2311])), " &nbsp;&middot;&nbsp; ", J.S((M_quests.BLOSSOMS_PER_HEART_16 - (J.N(J.M(J.Get(G_181, N.quests, ref S[2312]), N.count, ref S[2313])) % M_quests.BLOSSOMS_PER_HEART_16))), " more blossoms for a heart</div>" }));
}
public static Val optionsMenu_257() { bool sure_612 = default(bool);
sure_612 = false;
_ = J.M(M_ui.ui_15, N.openPause, ref S[2314], J.A(J.O(L25, J.F0((_186) => (Val)(string.Concat("On-screen checklist: ", (J.Eq((J.NN(out Val t248, J.Get(J.Get(G_181, N.state, ref S[2315]), N.opt, ref S[2316])) ? J.Get(t248, N.track, ref S[2317]) : default(Val)), (Val)(0d)) ? "off" : "on")))), J.F0((_187) => { Val o_613 = J.Set(J.Get(G_181, N.state, ref S[2321]), N.opt, ref S[2322], (J.T(out Val t250, J.Get(J.Get(G_181, N.state, ref S[2319]), N.opt, ref S[2320])) ? t250 : (Val)J.O0()));
_ = J.Set(o_613, N.track, ref S[2324], ((J.Gn(o_613, N.track, ref S[2323]) == 0d) ? 1d : 0d));
_ = save_189();
return default(Val);
})), J.O(L25, J.F0((_188) => (Val)(string.Concat("Picture quality: ", J.S(J.At(QNAMES_159, quality_158)), " &nbsp;<small>(reloads)</small>"))), J.F0((_189) => { _ = J.M(Lib.g_localStorage, N.setItem, ref S[2325], QUALITY_KEY_148, ((quality_158 + 1d) % 3d));
_ = save_189();
_ = J.M(Lib.g_location, N.reload, ref S[2326]);
return default(Val);
})), J.O(L25, J.F0((_190) => (Val)((sure_612 ? string.Concat("Press again to erase Save ", J.S(slot_154)) : string.Concat("Erase Save ", J.S(slot_154), " and start over")))), J.F0((_191) => { if (!sure_612) { _ = (sure_612 = true);
return default(Val);
}
_ = J.M(Lib.g_localStorage, N.removeItem, ref S[2327], SAVE_KEY_155);
_ = openSlot_260(slot_154, false);
return default(Val);
})), J.O(L25, J.F0((_192) => (Val)("Back")), J.F0((_193) => openPause_258(6d)))), "Options");
_ = J.Set(J.Get(M_ui.ui_15, N.pause, ref S[2329]), N.onBack, ref S[2330], J.F0((_194) => openPause_258(6d)));
return default(Val);
}
public static Val openPause_258(double sel_614) { _ = J.M(M_ui.ui_15, N.openPause, ref S[2331], J.A(J.O(L25, J.F0((_196) => (Val)("Resume")), J.F0((_197) => J.M(M_ui.ui_15, N.closePause, ref S[2332]))), J.O(L25, J.F0((_198) => (Val)(string.Concat("Map &nbsp;", M_ui.VIEW_BTN_4, " ", M_ui.DPAD_UP_5))), J.F0((_199) => { _ = J.M(M_ui.ui_15, N.closePause, ref S[2333]);
_ = J.M(J.Get(G_181, N.atlas, ref S[2334]), N.show, ref S[2335]);
return default(Val);
})), J.O(L36, J.F0((_200) => (Val)("Journey")), journeyPage_256_v), J.O(L36, J.F0((_201) => (Val)("Story")), J.F0((_202) => J.M(J.Get(G_181, N.story, ref S[2336]), N.page, ref S[2337]))), J.O(L36, J.F0((_203) => (Val)("Wisps")), J.F0((_204) => J.M(J.Get(G_181, N.bond, ref S[2338]), N.page, ref S[2339]))), J.O(L37, J.F0((_205) => (Val)("Charms")), J.F0((_206) => J.M(J.Get(G_181, N.charms, ref S[2340]), N.page, ref S[2341])), J.F0((_207) => { _ = J.M(J.Get(G_181, N.charms, ref S[2342]), N.menu, ref S[2343], J.F0((_208) => openPause_258(5d)));
if (!J.Eq((J.NN(out Val t252, J.At(J.Get(J.Get(M_ui.ui_15, N.pause, ref S[2344]), N.items, ref S[2345]), 0d)) ? J.M(t252, N.label, ref S[2346]) : default(Val)), (Val)("Resume"))) { _ = J.Set(J.Get(M_ui.ui_15, N.pause, ref S[2348]), N.onBack, ref S[2349], J.F0((_209) => openPause_258(5d)));
}
return default(Val);
})), J.O(L25, J.F0((_210) => (Val)("Options")), optionsMenu_257_v), J.O(L36, J.F0((_211) => (Val)("Controls")), J.F0((_212) => J.M(J.Get(J.M(Lib.g_document, N.getElementById, ref S[2350], "pause-controls"), N.outerHTML, ref S[2351]), N.replace, ref S[2352], "id=\"pause-controls\"", "style=\"display:block\""))), J.O(L25, J.F0((_213) => (Val)("Return to title")), J.F0((_214) => { _ = save_189();
_ = J.M(Lib.g_location, N.reload, ref S[2353]);
return default(Val);
}))), "Paused", false, string.Concat(J.S((J.T((J.NN(out Val t254, J.Get(G_181, N.level, ref S[2354])) ? J.M(t254, N.startsWith, ref S[2355], "road-") : default(Val))) ? (Val)("A wind road") : placeName_254(J.Get(G_181, N.level, ref S[2356])))), " &nbsp;&middot;&nbsp; ", playTime_255()));
_ = J.Set(J.Get(M_ui.ui_15, N.pause, ref S[2358]), N.sel, ref S[2359], sel_614);
_ = J.M(M_ui.ui_15, N.drawPause, ref S[2360]);
return default(Val);
}
public static Val openSlot_260(Val n_615, bool play_616) { _ = J.M(Lib.g_localStorage, N.setItem, ref S[2361], SLOT_KEY_149, n_615);
if (play_616) { _ = J.M(Lib.g_sessionStorage, N.setItem, ref S[2362], "wispwild-begin", "1");
}
_ = J.M(Lib.g_location, N.reload, ref S[2363]);
return default(Val);
}
public static Val titleView_261(Val t_617) { Val p_618 = default(Val);
Val pos_621 = default(Val);
p_618 = J.Get(J.Get(G_181, N.player, ref S[2364]), N.pos, ref S[2365]);
double a_619 = ((J.Gn(J.Get(G_181, N.player, ref S[2366]), N.yaw, ref S[2367]) + 0.25d) + (Lib.Sin((J.N(t_617) * 0.13d)) * 0.55d));
double R_620 = (5.4d + (Lib.Sin((J.N(t_617) * 0.09d)) * 0.5d));
pos_621 = (Val)new Three.Vector3((J.Xn(p_618, ref S[2368]) + (Lib.Sin(a_619) * R_620)), 0d, (J.Zn(p_618, ref S[2369]) + (Lib.Cos(a_619) * R_620)));
bool clear_622(double h_627) { { double i_628 = 1d;
for (; (i_628 <= 14d); i_628++) { { double f_629 = (i_628 / 14d);
double x_630 = (J.Xn(p_618, ref S[2370]) + ((J.Xn(pos_621, ref S[2371]) - J.Xn(p_618, ref S[2372])) * f_629));
double z_631 = (J.Zn(p_618, ref S[2373]) + ((J.Zn(pos_621, ref S[2374]) - J.Zn(p_618, ref S[2375])) * f_629));
double y_632 = ((J.Yn(p_618, ref S[2376]) + 1.4d) + ((h_627 - 1.4d) * f_629));
if ((y_632 < (M_world.groundAt_132(x_630, z_631, (y_632 + 2d)) + 0.4d))) { return false;
}
{ Arr t256 = J.It(M_world.colliders_141); for (int it256 = 0; it256 < t256.n; it256++) { Val c_633 = t256.a[it256];
{ double r_634 = (((J.NN(out Val t257, J.Get(c_633, N.cr, ref S[2377])) ? J.N(t257) : J.Gn(c_633, N.r, ref S[2378])) + 0.9d) + ((f_629 * f_629) * 3.5d));
if (((y_632 < J.N(J.Add((J.NN(out Val t259, J.Get(c_633, N.ctop, ref S[2381])) ? t259 : J.Get(c_633, N.top, ref S[2382])), (Val)(1.5d)))) && ((Math.Pow((x_630 - J.Xn(c_633, ref S[2385])), 2d) + Math.Pow((z_631 - J.Zn(c_633, ref S[2386])), 2d)) < (r_634 * r_634)))) { return false;
}
} } }
} } }
return true;
}
double h_623 = 1.7d;
while (((h_623 < 16d) && !clear_622(h_623))) { _ = (h_623 += ((h_623 < 5d) ? 0.8d : 1.5d));
}
_ = J.Set(TITLE_259, N.h, ref S[2391], (J.Same(J.Get(TITLE_259, N.h, ref S[2387]), Val.Null) ? (Val)(h_623) : J.Add(J.Get(TITLE_259, N.h, ref S[2388]), (Val)(((h_623 - J.N(J.Get(TITLE_259, N.h, ref S[2389]))) * Lib.Min(1d, ((J.T(out double t260, J.Gn(G_181, N.dtLast, ref S[2390])) ? t260 : 0.016d) * 1.2d)))))));
_ = J.Set(pos_621, N.y, ref S[2397], Lib.Max(J.N(J.Add(J.Y(p_618, ref S[2392]), J.Get(TITLE_259, N.h, ref S[2393]))), (M_world.groundAt_132(J.Xn(pos_621, ref S[2394]), J.Zn(pos_621, ref S[2395]), (J.Yn(p_618, ref S[2396]) + 20d)) + 1.1d)));
double fx_624 = (-Lib.Sin(a_619));
double fz_625 = (-Lib.Cos(a_619));
Val at_626 = (Val)new Three.Vector3((J.Xn(p_618, ref S[2398]) + (fz_625 * 1.75d)), (J.Yn(p_618, ref S[2399]) + 1.15d), (J.Zn(p_618, ref S[2400]) - (fx_624 * 1.75d)));
return J.Set(TITLE_259, N.view, ref S[2401], J.O(L38, pos_621, at_626));
}
public static Val saveLine_262(Val p218_0) { Val s_635 = J.Def(p218_0) ? p218_0 : J.Get(G_181, N.state, ref S[2402]);
double hearts_636 = J.Len(J.M(Lib.Object_values(ISLE_182), N.filter, ref S[2403], J.F1((_219, i_641) => J.GetK(s_635, J.Get(i_641, N.flag, ref S[2404])))));
double worlds_637 = (1d + J.Len(J.M((Val)J.A0().Add("cinder").AddAll(M_world.SOLO_64), N.filter, ref S[2405], J.F1((_220, w_642) => (J.NN(out Val t261, J.Get(s_635, N.wonders, ref S[2406])) ? J.GetK(t261, w_642) : default(Val))))));
double m_638 = Lib.Round(((J.T(out double t262, J.Gn(s_635, N.playSecs, ref S[2407])) ? t262 : 0d) / 60d));
string time_639 = ((m_638 >= 60d) ? string.Concat(J.S(Math.Floor((m_638 / 60d))), " h ", J.S((m_638 % 60d)), " min") : string.Concat(J.S(m_638), " min"));
Val at_640 = ((J.Eq(J.Get(s_635, N.checkpoint, ref S[2408]), (Val)("home")) || !J.T(J.GetK(ISLE_182, J.Get(s_635, N.checkpoint, ref S[2409])))) ? (Val)("Lantern Rest") : J.Get(J.GetK(ISLE_182, J.Get(s_635, N.checkpoint, ref S[2410])), N.name, ref S[2411]));
return J.M(J.M(J.A(at_640, (J.T(hearts_636) ? (Val)(string.Concat(J.S(hearts_636), " heart", ((hearts_636 > 1d) ? "s" : ""), " awake")) : Val.Null), ((worlds_637 > 1d) ? (Val)(string.Concat(J.S(worlds_637), " worlds")) : Val.Null), time_639), N.filter, ref S[2412], Lib.g_Boolean), N.join, ref S[2413], " &nbsp;&middot;&nbsp; ");
}
public static Val titleList_264(Val list_643, double sel_644) { _ = J.Set(TITLE_259, N.list, ref S[2414], list_643);
_ = J.Set(TITLE_259, N.sel, ref S[2415], sel_644);
_ = J.Set(TITLE_259, N.sure, ref S[2416], false);
return default(Val);
}
public static Val slotItem_265(Val n_645) { Val sv_646 = default(Val);
Val L_647 = default(Val);
sv_646 = ((J.Eq(n_645, slot_154) && J.T(J.Len(J.Get(J.Get(G_181, N.state, ref S[2417]), N.wisps, ref S[2418])))) ? J.Get(G_181, N.state, ref S[2419]) : readSlot_152(n_645));
L_647 = J.Get(TITLE_259, N.list, ref S[2420]);
Val sure_648 = (J.T(out Val t263, J.Get(TITLE_259, N.sure, ref S[2421])) ? (Val)(J.Eq(J.Get(TITLE_259, N.sel, ref S[2422]), (Val)((J.N(n_645) - 1d)))) : t263);
return J.O(L39, (J.T(sure_648) ? string.Concat((J.Eq(L_647, (Val)("new")) ? "Replace" : "Erase"), " Save ", J.S(n_645), "? Press again") : string.Concat("Save ", J.S(n_645))), (J.T(sure_648) ? (Val)("It will be gone for good") : (J.T(sv_646) ? saveLine_262(sv_646) : (Val)((J.Eq(L_647, (Val)("saves")) ? "Empty. Start a new journey here" : "Empty")))), (!J.T(sv_646) && !J.Eq(L_647, (Val)("saves"))), J.F0((_223) => { if (J.Eq(L_647, (Val)("saves"))) { return ((J.Eq(n_645, slot_154) && J.T(sv_646)) ? startPlay_271() : openSlot_260(n_645, true));
}
if (!J.T(sv_646)) { return default(Val);
}
if (!J.T(J.Get(TITLE_259, N.sure, ref S[2423]))) { _ = J.Set(TITLE_259, N.sure, ref S[2424], true);
return default(Val);
}
_ = J.M(Lib.g_localStorage, N.removeItem, ref S[2425], slotKey_151(n_645));
if (J.Eq(L_647, (Val)("new"))) { _ = openSlot_260(n_645, true);
} else if (J.Eq(n_645, slot_154)) { _ = J.M(Lib.g_location, N.reload, ref S[2426]);
} else { _ = titleList_264((Val)("saves"), (J.N(n_645) - 1d));
}

return default(Val);
}));
}
public static Val titleItems_266() { bool has_649 = default(bool);
has_649 = (J.Len(J.Get(J.Get(G_181, N.state, ref S[2429]), N.wisps, ref S[2430])) > 0d);
double used_650 = J.Len(J.M(slotNums_153, N.filter, ref S[2431], J.F1((_225, n_651) => readSlot_152(n_651))));
if (J.T(J.Get(TITLE_259, N.list, ref S[2432]))) { return J.M((Val)J.A0().AddAll(J.M(slotNums_153, N.map, ref S[2433], slotItem_265_v)).Add((J.T(out Val t265, (J.T(out Val t266, (Val)(J.Eq(J.Get(TITLE_259, N.list, ref S[2434]), (Val)("saves")))) ? (Val)(used_650) : t266)) ? J.O(L25, "Erase a save", J.F0((_226) => titleList_264((Val)("erase"), 0d))) : t265)).Add(J.O(L25, "Back", titleBack_267_v)), N.filter, ref S[2435], Lib.g_Boolean);
}
return J.M(J.A((J.T(out Val t267, (Val)(has_649)) ? J.O(L40, "Continue", string.Concat("Save ", J.S(slot_154), " &nbsp;&middot;&nbsp; ", J.S(saveLine_262(default(Val)))), startPlay_271_v) : t267), J.O(L40, (has_649 ? "New journey" : "Begin"), ((has_649 && (used_650 < SLOTS_150)) ? (Val)("Your other saves are kept") : Val.Null), J.F0((_227) => { if (!has_649) { return startPlay_271();
}
Val free_652 = J.M(slotNums_153, N.find, ref S[2436], J.F1((_228, n_653) => (Val)((!J.T(readSlot_152(n_653)) && !J.Eq(n_653, slot_154)))));
if (J.T(free_652)) { _ = openSlot_260(free_652, true);
} else { _ = titleList_264((Val)("new"), 0d);
}
return default(Val);
})), (J.T(out Val t269, (Val)(used_650)) ? J.O(L25, "Saves", J.F0((_229) => titleList_264((Val)("saves"), (J.N(slot_154) - 1d)))) : t269), J.O(L25, "Controls", J.F0((_230) => { _ = J.Set(TITLE_259, N.controls, ref S[2437], true);
_ = J.M(M_ui.ui_15, N.titleControls, ref S[2438], true);
return default(Val);
})), J.O(L40, string.Concat("Picture quality: ", J.S(J.At(QNAMES_159, quality_158))), "Low is smoothest. Changing it reloads the page.", J.F0((_231) => { _ = J.M(Lib.g_localStorage, N.setItem, ref S[2439], QUALITY_KEY_148, ((quality_158 + 1d) % 3d));
_ = J.M(Lib.g_location, N.reload, ref S[2440]);
return default(Val);
}))), N.filter, ref S[2441], Lib.g_Boolean);
}
public static Val titleBack_267() { if (J.Eq(J.Get(TITLE_259, N.list, ref S[2442]), (Val)("erase"))) { _ = titleList_264((Val)("saves"), SLOTS_150);
} else { _ = titleList_264(Val.Null, 0d);
_ = J.Set(TITLE_259, N.sel, ref S[2445], Lib.Max(0d, J.N(J.M(titleItems_266(), N.findIndex, ref S[2443], J.F1((_233, it_654) => (Val)(J.Eq(J.Get(it_654, N.label, ref S[2444]), (Val)("Saves"))))))));
}
return default(Val);
}
public static Val drawTitle_268() { Val s_655 = J.Get(G_181, N.state, ref S[2446]);
_ = J.Set(J.M(Lib.g_document, N.querySelector, ref S[2458], ".title-over"), N.textContent, ref S[2459], (J.T(J.Get(TITLE_259, N.list, ref S[2448])) ? J.GetK(ASK_263, J.Get(TITLE_259, N.list, ref S[2449])) : (J.T(J.Get(s_655, N.sunEnd, ref S[2450])) ? (Val)("good morning") : ((J.T(J.Get(s_655, N.heart3, ref S[2451])) && J.T(J.Get(G_181, N.story, ref S[2452]))) ? J.M(J.Get(J.GetK(M_story.CHAPTERS_13, J.Get(J.Get(G_181, N.story, ref S[2453]), N.ch, ref S[2454])), N.name, ref S[2455]), N.toLowerCase, ref S[2456]) : (Val)((J.T(J.Get(s_655, N.heart, ref S[2457])) ? "a world finding its light" : "a world waiting for its light"))))));
_ = J.Set(TITLE_259, N.items, ref S[2460], titleItems_266());
_ = J.Set(TITLE_259, N.sel, ref S[2463], Lib.Min(J.N(J.Get(TITLE_259, N.sel, ref S[2461])), (J.Len(J.Get(TITLE_259, N.items, ref S[2462])) - 1d)));
_ = J.M(M_ui.ui_15, N.titleMenu, ref S[2464], J.Get(TITLE_259, N.items, ref S[2465]), J.Get(TITLE_259, N.sel, ref S[2466]), pickTitle_269_v);
return default(Val);
}
public static Val pickTitle_269(Val i_656, Val go_657) { if ((!J.Eq(J.Get(G_181, N.mode, ref S[2467]), (Val)("title")) || J.T(J.Get(TITLE_259, N.controls, ref S[2468])))) { return default(Val);
}
if (!J.Eq(i_656, J.Get(TITLE_259, N.sel, ref S[2469]))) { _ = J.Set(TITLE_259, N.sel, ref S[2470], i_656);
_ = J.Set(TITLE_259, N.sure, ref S[2471], false);
_ = M_audio.sfx_20((Val)("ui"), 1d);
_ = drawTitle_268();
}
if (J.T(go_657)) { _ = M_audio.initAudio_11();
_ = M_audio.sfx_20((Val)("ui"), 1d);
_ = J.M(J.GetK(J.Get(TITLE_259, N.items, ref S[2472]), i_656), N.act, ref S[2473]);
if (J.Eq(J.Get(G_181, N.mode, ref S[2474]), (Val)("title"))) { _ = drawTitle_268();
}
}
return default(Val);
}
public static Val updateTitle_270(Val inp_658) { Val P_659 = J.Get(inp_658, N.pressed, ref S[2475]);
if (J.T(J.Get(TITLE_259, N.controls, ref S[2476]))) { if (((((J.T(J.Get(P_659, N.back, ref S[2477])) || J.T(J.Get(P_659, N.confirm, ref S[2478]))) || J.T(J.Get(P_659, N.jump, ref S[2479]))) || J.T(J.Get(P_659, N.pause, ref S[2480]))) || J.T(J.Get(P_659, N.dodge, ref S[2481])))) { _ = J.Set(TITLE_259, N.controls, ref S[2482], false);
_ = J.M(M_ui.ui_15, N.titleControls, ref S[2483], false);
_ = M_audio.sfx_20((Val)("ui"), 1d);
}
return default(Val);
}
double n_660 = J.Len(J.Get(TITLE_259, N.items, ref S[2484]));
if ((J.T(J.Get(P_659, N.down, ref S[2485])) || J.T(J.Get(P_659, N.up, ref S[2486])))) { _ = J.Set(TITLE_259, N.sel, ref S[2489], (J.N(J.Add(J.Get(TITLE_259, N.sel, ref S[2487]), (Val)((J.T(J.Get(P_659, N.down, ref S[2488])) ? 1d : (n_660 - 1d))))) % n_660));
_ = J.Set(TITLE_259, N.sure, ref S[2490], false);
_ = M_audio.sfx_20((Val)("ui"), 1d);
_ = drawTitle_268();
}
if (((J.T(J.Get(P_659, N.confirm, ref S[2491])) || J.T(J.Get(P_659, N.jump, ref S[2492]))) || J.T(J.Get(P_659, N.pause, ref S[2493])))) { _ = pickTitle_269(J.Get(TITLE_259, N.sel, ref S[2494]), (Val)(true));
}
if ((J.T(J.Get(P_659, N.back, ref S[2495])) && J.T(J.Get(TITLE_259, N.sure, ref S[2496])))) { _ = J.Set(TITLE_259, N.sure, ref S[2497], false);
_ = drawTitle_268();
} else if ((J.T(J.Get(P_659, N.back, ref S[2498])) && J.T(J.Get(TITLE_259, N.list, ref S[2499])))) { _ = M_audio.sfx_20((Val)("ui"), 1d);
_ = titleBack_267();
_ = drawTitle_268();
}

return default(Val);
}
public static Val startPlay_271() { _ = J.Set(G_181, N.camView, ref S[2500], Val.Null);
_ = J.Set(G_181, N.titleBlend, ref S[2502], (J.T(J.Get(TITLE_259, N.view, ref S[2501])) ? 1d : 0d));
_ = J.M(M_ui.ui_15, N.titleControls, ref S[2503], false);
_ = M_audio.initAudio_11();
_ = J.Set(G_181, N.mode, ref S[2504], "play");
_ = J.M(M_ui.ui_15, N.hideTitle, ref S[2505]);
_ = J.M(M_ui.ui_15, N.showHud, ref S[2506], true);
_ = J.Set(cam_191, N.idle, ref S[2507], 0d);
_ = M_audio.sfx_20((Val)("wisp"), 1d);
Val s_661 = J.Get(G_181, N.state, ref S[2508]);
if (J.Eq(J.Get(s_661, N.checkpoint, ref S[2509]), (Val)("cinder"))) { _ = J.M(M_ui.ui_15, N.objective, ref S[2510], (J.T(J.Get(s_661, N.heart6, ref S[2511])) ? "The Glass Heart is awake. Roads of hot air lead west, east and north." : string.Concat("Seal the three ash vents of Cinderglass &nbsp; ", J.S(sum_185(J.Get(J.Get(s_661, N.cinder, ref S[2512]), N.vents, ref S[2513]))), " / 3")), 10d);
} else if (J.Eq(J.Get(s_661, N.checkpoint, ref S[2514]), (Val)("span"))) { _ = J.M(M_ui.ui_15, N.objective, ref S[2515], (J.T(J.Get(s_661, N.heart32, ref S[2516])) ? "Spanfell is awake" : string.Concat("Light the three beacons of Spanfell &nbsp; ", J.S(sum_185(J.Get(J.Get(s_661, N.span, ref S[2517]), N.lamps, ref S[2518]))), " / 3")), 10d);
} else if (J.Eq(J.Get(s_661, N.checkpoint, ref S[2519]), (Val)("gliss"))) { _ = J.M(M_ui.ui_15, N.objective, ref S[2520], (J.T(J.Get(s_661, N.heart34, ref S[2521])) ? "Glissmere is awake" : string.Concat("Light the three frost lanterns of Glissmere &nbsp; ", J.S(sum_185(J.Get(J.Get(s_661, N.gliss, ref S[2522]), N.lamps, ref S[2523]))), " / 3")), 10d);
} else if (J.Eq(J.Get(s_661, N.checkpoint, ref S[2524]), (Val)("mum"))) { _ = J.M(M_ui.ui_15, N.objective, ref S[2525], (J.T(J.Get(s_661, N.heart33, ref S[2526])) ? "Mummerfold is awake" : string.Concat("Light the three stage lanterns of Mummerfold &nbsp; ", J.S(sum_185(J.Get(J.Get(s_661, N.mum, ref S[2527]), N.lamps, ref S[2528]))), " / 3")), 10d);
} else if (J.Eq(J.Get(s_661, N.checkpoint, ref S[2529]), (Val)("sway"))) { _ = J.M(M_ui.ui_15, N.objective, ref S[2530], (J.T(J.Get(s_661, N.heart31, ref S[2531])) ? "Swaybough is awake" : string.Concat("Light the three canopy lanterns of Swaybough &nbsp; ", J.S(sum_185(J.Get(J.Get(s_661, N.sway, ref S[2532]), N.lamps, ref S[2533]))), " / 3")), 10d);
} else if (J.Eq(J.Get(s_661, N.checkpoint, ref S[2534]), (Val)("slip"))) { _ = J.M(M_ui.ui_15, N.objective, ref S[2535], (J.T(J.Get(s_661, N.heart30, ref S[2536])) ? "Slipdale is awake" : string.Concat("Light the three kilns of Slipdale &nbsp; ", J.S(sum_185(J.Get(J.Get(s_661, N.slip, ref S[2537]), N.lamps, ref S[2538]))), " / 3")), 10d);
} else if (J.Eq(J.Get(s_661, N.checkpoint, ref S[2539]), (Val)("lode"))) { _ = J.M(M_ui.ui_15, N.objective, ref S[2540], (J.T(J.Get(s_661, N.heart29, ref S[2541])) ? "Lodemoor is awake" : string.Concat("Light the three beacons of Lodemoor &nbsp; ", J.S(sum_185(J.Get(J.Get(s_661, N.lode, ref S[2542]), N.lamps, ref S[2543]))), " / 3")), 10d);
} else if (J.Eq(J.Get(s_661, N.checkpoint, ref S[2544]), (Val)("trun"))) { _ = J.M(M_ui.ui_15, N.objective, ref S[2545], (J.T(J.Get(s_661, N.heart28, ref S[2546])) ? "Trundlewick is awake" : string.Concat("Light the three beacons of Trundlewick &nbsp; ", J.S(sum_185(J.Get(J.Get(s_661, N.trun, ref S[2547]), N.lamps, ref S[2548]))), " / 3")), 10d);
} else if (J.Eq(J.Get(s_661, N.checkpoint, ref S[2549]), (Val)("wool"))) { _ = J.M(M_ui.ui_15, N.objective, ref S[2550], (J.T(J.Get(s_661, N.heart27, ref S[2551])) ? "Woolbright is awake" : string.Concat("Light the three beacons of Woolbright &nbsp; ", J.S(sum_185(J.Get(J.Get(s_661, N.wool, ref S[2552]), N.lamps, ref S[2553]))), " / 3")), 10d);
} else if (J.Eq(J.Get(s_661, N.checkpoint, ref S[2554]), (Val)("weir"))) { _ = J.M(M_ui.ui_15, N.objective, ref S[2555], (J.T(J.Get(s_661, N.heart26, ref S[2556])) ? "Weirholm is awake" : string.Concat("Light the three beacons of Weirholm &nbsp; ", J.S(sum_185(J.Get(J.Get(s_661, N.weir, ref S[2557]), N.lamps, ref S[2558]))), " / 3")), 10d);
} else if (J.Eq(J.Get(s_661, N.checkpoint, ref S[2559]), (Val)("tind"))) { _ = J.M(M_ui.ui_15, N.objective, ref S[2560], (J.T(J.Get(s_661, N.heart25, ref S[2561])) ? "Tinderfell is awake" : string.Concat("Light the three beacons of Tinderfell &nbsp; ", J.S(sum_185(J.Get(J.Get(s_661, N.tind, ref S[2562]), N.lamps, ref S[2563]))), " / 3")), 10d);
} else if (J.Eq(J.Get(s_661, N.checkpoint, ref S[2564]), (Val)("year"))) { _ = J.M(M_ui.ui_15, N.objective, ref S[2565], (J.T(J.Get(s_661, N.heart24, ref S[2566])) ? "Yearwood is awake" : string.Concat("Light the three beacons of Yearwood &nbsp; ", J.S(sum_185(J.Get(J.Get(s_661, N.year, ref S[2567]), N.lamps, ref S[2568]))), " / 3")), 10d);
} else if (J.Eq(J.Get(s_661, N.checkpoint, ref S[2569]), (Val)("ring"))) { _ = J.M(M_ui.ui_15, N.objective, ref S[2570], (J.T(J.Get(s_661, N.heart23, ref S[2571])) ? "Ringwold is awake" : string.Concat("Light the three beacons of Ringwold &nbsp; ", J.S(sum_185(J.Get(J.Get(s_661, N.ring, ref S[2572]), N.lamps, ref S[2573]))), " / 3")), 10d);
} else if (J.Eq(J.Get(s_661, N.checkpoint, ref S[2574]), (Val)("roll"))) { _ = J.M(M_ui.ui_15, N.objective, ref S[2575], (J.T(J.Get(s_661, N.heart22, ref S[2576])) ? "Tumbledown is awake" : string.Concat("Ring the three gongs of Tumbledown &nbsp; ", J.S(sum_185(J.Get(J.Get(s_661, N.roll, ref S[2577]), N.gongs, ref S[2578]))), " / 3")), 10d);
} else if (J.Eq(J.Get(s_661, N.checkpoint, ref S[2579]), (Val)("tee"))) { _ = J.M(M_ui.ui_15, N.objective, ref S[2580], (J.T(J.Get(s_661, N.heart21, ref S[2581])) ? "Teeterfall is awake" : string.Concat("Light the three brass lamps of Teeterfall &nbsp; ", J.S(sum_185(J.Get(J.Get(s_661, N.tee, ref S[2582]), N.lamps, ref S[2583]))), " / 3")), 10d);
} else if (J.Eq(J.Get(s_661, N.checkpoint, ref S[2584]), (Val)("bub"))) { _ = J.M(M_ui.ui_15, N.objective, ref S[2585], (J.T(J.Get(s_661, N.heart20, ref S[2586])) ? "Bubblemere is awake" : string.Concat("Light the three pearl lamps of Bubblemere &nbsp; ", J.S(sum_185(J.Get(J.Get(s_661, N.bub, ref S[2587]), N.lamps, ref S[2588]))), " / 3")), 10d);
} else if (J.Eq(J.Get(s_661, N.checkpoint, ref S[2589]), (Val)("cap"))) { _ = J.M(M_ui.ui_15, N.objective, ref S[2590], (J.T(J.Get(s_661, N.heart19, ref S[2591])) ? "Capwood is awake" : string.Concat("Light the three glowcaps of Capwood &nbsp; ", J.S(sum_185(J.Get(J.Get(s_661, N.cap, ref S[2592]), N.lamps, ref S[2593]))), " / 3")), 10d);
} else if (J.Eq(J.Get(s_661, N.checkpoint, ref S[2594]), (Val)("echo"))) { _ = J.M(M_ui.ui_15, N.objective, ref S[2595], (J.T(J.Get(s_661, N.heart18, ref S[2596])) ? "Echovale is awake" : string.Concat("Light the three echo lamps of Echovale &nbsp; ", J.S(sum_185(J.Get(J.Get(s_661, N.echo, ref S[2597]), N.lamps, ref S[2598]))), " / 3")), 10d);
} else if (J.Eq(J.Get(s_661, N.checkpoint, ref S[2599]), (Val)("prism"))) { _ = J.M(M_ui.ui_15, N.objective, ref S[2600], (J.T(J.Get(s_661, N.heart17, ref S[2601])) ? "Prismhold is awake" : string.Concat("Light the three prism lamps of Prismhold &nbsp; ", J.S(sum_185(J.Get(J.Get(s_661, N.prism, ref S[2602]), N.lamps, ref S[2603]))), " / 3")), 10d);
} else if (J.Eq(J.Get(s_661, N.checkpoint, ref S[2604]), (Val)("storm"))) { _ = J.M(M_ui.ui_15, N.objective, ref S[2605], (J.T(J.Get(s_661, N.heart16, ref S[2606])) ? "Stormcrest is awake" : string.Concat("Strike the three lightning rods of Stormcrest &nbsp; ", J.S(sum_185(J.Get(J.Get(s_661, N.storm, ref S[2607]), N.rods, ref S[2608]))), " / 3")), 10d);
} else if (J.Eq(J.Get(s_661, N.checkpoint, ref S[2609]), (Val)("dune"))) { _ = J.M(M_ui.ui_15, N.objective, ref S[2610], (J.T(J.Get(s_661, N.heart15, ref S[2611])) ? "Dunereach is awake" : string.Concat("Wake the three sundials of Dunereach &nbsp; ", J.S(sum_185(J.Get(J.Get(s_661, N.dune, ref S[2612]), N.dials, ref S[2613]))), " / 3")), 10d);
} else if (J.Eq(J.Get(s_661, N.checkpoint, ref S[2614]), (Val)("moon"))) { _ = J.M(M_ui.ui_15, N.objective, ref S[2615], (J.T(J.Get(s_661, N.heart14, ref S[2616])) ? "Hollowmoon is awake" : string.Concat("Light the three moon beacons &nbsp; ", J.S(sum_185(J.Get(J.Get(s_661, N.moon, ref S[2617]), N.beacons, ref S[2618]))), " / 3")), 10d);
} else if (J.Eq(J.Get(s_661, N.checkpoint, ref S[2619]), (Val)("bloom"))) { _ = J.M(M_ui.ui_15, N.objective, ref S[2620], (J.T(J.Get(s_661, N.heart13, ref S[2621])) ? "Bloomreach is awake" : string.Concat("Open the three sunflowers of Bloomreach &nbsp; ", J.S(sum_185(J.Get(J.Get(s_661, N.bloom, ref S[2622]), N.flowers, ref S[2623]))), " / 3")), 10d);
} else if (J.Eq(J.Get(s_661, N.checkpoint, ref S[2624]), (Val)("tide"))) { _ = J.M(M_ui.ui_15, N.objective, ref S[2625], (J.T(J.Get(s_661, N.heart12, ref S[2626])) ? "Tidewell is awake" : string.Concat("Sound the three conch shrines of Tidewell &nbsp; ", J.S(sum_185(J.Get(J.Get(s_661, N.tide, ref S[2627]), N.shrines, ref S[2628]))), " / 3")), 10d);
} else if (J.Eq(J.Get(s_661, N.checkpoint, ref S[2629]), (Val)("clock"))) { _ = J.M(M_ui.ui_15, N.objective, ref S[2630], (J.T(J.Get(s_661, N.heart11, ref S[2631])) ? "Clockroot is awake" : string.Concat("Wind the three clocks of Clockroot &nbsp; ", J.S(sum_185(J.Get(J.Get(s_661, N.clock, ref S[2632]), N.clocks, ref S[2633]))), " / 3")), 10d);
} else if (J.Eq(J.Get(s_661, N.checkpoint, ref S[2634]), (Val)("rime"))) { _ = J.M(M_ui.ui_15, N.objective, ref S[2635], (J.T(J.Get(s_661, N.heart10, ref S[2636])) ? "Rimehollow is awake" : string.Concat("Light the three watchfires of Rimehollow &nbsp; ", J.S(sum_185(J.Get(J.Get(s_661, N.rime, ref S[2637]), N.fires, ref S[2638]))), " / 3")), 10d);
} else if (J.T(J.M(M_world.CINDER_ISLES_34, N.includes, ref S[2639], J.Get(s_661, N.checkpoint, ref S[2640])))) { Val id_662 = J.Get(s_661, N.checkpoint, ref S[2641]);
Val key_663 = J.GetK(J.O(L41, "forge", "bells", "nests"), id_662);
_ = J.M(M_ui.ui_15, N.objective, ref S[2642], (J.T(J.GetK(s_661, J.Get(J.GetK(ISLE_182, id_662), N.flag, ref S[2643]))) ? string.Concat(J.S(J.Get(J.GetK(ISLE_182, id_662), N.name, ref S[2644])), " is awake") : string.Concat(J.S(J.Get(J.GetK(ISLE_182, id_662), N.goal, ref S[2645])), " &nbsp; ", J.S(sum_185(J.GetK(J.Get(s_661, N.cisles, ref S[2646]), key_663))), " / 3")), 10d);
} else if (!J.T(J.Len(J.Get(s_661, N.wisps, ref S[2647])))) { _ = J.M(M_ui.ui_15, N.objective, ref S[2648], "Something is glowing near the tent", 12d);
_ = J.M(M_ui.ui_15, N.hint, ref S[2649], "<span class=\"btn\">LS</span> move (click it to sprint) &nbsp; <span class=\"btn\">RS</span> look around &nbsp; <span class=\"btn a\">A</span> jump &nbsp; <span class=\"btn b\">B</span> dodge", 12d);
} else if (!J.T(J.Get(s_661, N.heart, ref S[2650]))) { _ = J.M(M_ui.ui_15, N.objective, ref S[2651], string.Concat("Light the three braziers of Emberfall &nbsp; ", J.S(J.M(J.Get(s_661, N.braziers, ref S[2652]), N.reduce, ref S[2653], J.F2((_238, a_664, c_665) => J.Add(a_664, c_665)), 0d)), " / 3"), 9d);
} else if ((J.T(J.Get(s_661, N.heart5, ref S[2654])) && !J.T(J.Get(s_661, N.heart3, ref S[2655])))) { _ = J.M(M_ui.ui_15, N.objective, ref S[2656], (J.T(J.Get(J.Get(s_661, N.seen, ref S[2657]), N.hush, ref S[2658])) ? "Climb Hushpeak and face what swallowed the light" : "The lantern has found the last isle. Talk to Sable."), 10d);
} else if ((J.T(J.Get(s_661, N.heart2, ref S[2659])) && !J.T(J.Get(s_661, N.heart5, ref S[2660])))) { string id_666 = (J.T(J.Get(s_661, N.heart4, ref S[2661])) ? "dusk" : "gale");
_ = J.M(M_ui.ui_15, N.objective, ref S[2662], (J.T(J.GetK(J.Get(s_661, N.seen, ref S[2663]), id_666)) ? string.Concat(J.S(J.Get(J.GetK(ISLE_182, id_666), N.goal, ref S[2664])), " &nbsp; ", J.S(sum_185(J.GetK(s_661, J.Get(J.GetK(ISLE_182, id_666), N.lampKey, ref S[2665])))), " / 3") : "The lantern has found another isle. Talk to Sable."), 10d);
} else if ((J.T(J.M(J.Get(s_661, N.wisps, ref S[2666]), N.includes, ref S[2667], "tide")) && !J.T(J.Get(s_661, N.heart2, ref S[2668])))) { _ = J.M(M_ui.ui_15, N.objective, ref S[2669], string.Concat("Wake the three springs of Mistmere &nbsp; ", J.S(J.M(J.Get(s_661, N.springs, ref S[2670]), N.reduce, ref S[2671], J.F2((_239, a_667, c_668) => J.Add(a_667, c_668)), 0d)), " / 3"), 9d);
}































return default(Val);
}
public static Val prepareShaders_272(Val tell_669) => Lib.Async(() => { Val seen_670 = default(Val);
Val w_672 = default(Val);
Val list_673 = default(Val);
seen_670 = Lib.New_Map();
Val waiting_671 = Lib.New_Set();
w_672 = M_world.worldKey_159(J.Get(G_181, N.level, ref S[2672]));
{ Arr t271 = J.It(J.Get(scene_162, N.children, ref S[2673])); for (int it271 = 0; it271 < t271.n; it271++) { Val root_677 = t271.a[it271];
{ Val lv_678 = J.Get(J.Get(root_677, N.userData, ref S[2674]), N.levels, ref S[2675]);
if ((J.T((J.NN(out Val t272, lv_678) ? (Val)(J.Len(t272)) : default(Val))) && !J.T(J.M(lv_678, N.some, ref S[2676], J.F1((_241, l_679) => (Val)(J.Eq(M_world.worldKey_159(l_679), w_672))))))) { continue;
}
_ = J.M(root_677, N.traverse, ref S[2677], J.F1((_242, o_680) => { if ((!(((J.T(J.Get(o_680, N.isMesh, ref S[2678])) || J.T(J.Get(o_680, N.isPoints, ref S[2679]))) || J.T(J.Get(o_680, N.isLine, ref S[2680]))) || J.T(J.Get(o_680, N.isSprite, ref S[2681]))) || !J.T(J.Get(o_680, N.material, ref S[2682])))) { return default(Val);
}
{ Arr t273 = J.It(J.M(J.A(), N.concat, ref S[2683], J.Get(o_680, N.material, ref S[2684]))); for (int it273 = 0; it273 < t273.n; it273++) { Val m_681 = t273.a[it273];
{ string k_682 = (((J.S(J.Get(m_681, N.uuid, ref S[2685])) + (J.T(J.Get(o_680, N.isInstancedMesh, ref S[2686])) ? "i" : "")) + (J.T(J.Get(o_680, N.isSkinnedMesh, ref S[2687])) ? "s" : "")) + (J.T(J.Get(o_680, N.receiveShadow, ref S[2688])) ? "r" : ""));
if (!J.T(J.M(seen_670, N.has, ref S[2689], k_682))) { _ = J.M(seen_670, N.set, ref S[2690], k_682, o_680);
}
} } }
return default(Val);
}));
} } }
list_673 = (Val)J.A0().AddAll(Lib.New_Set(J.M(seen_670, N.values, ref S[2691])));
Val part_674 = J.O(L42, J.F1((_243, f_683) => J.M(list_673, N.forEach, ref S[2692], f_683)), J.F0((self244) => { return default(Val);
}));
_ = J.M(renderer_161, N.setRenderTarget, ref S[2693], (J.T(composer_174) ? J.Get(composer_174, N.readBuffer, ref S[2694]) : Val.Null));
{ Arr t274 = J.It(J.M(renderer_161, N.compile, ref S[2695], part_674, camera_163, scene_162)); for (int it274 = 0; it274 < t274.n; it274++) { Val m_684 = t274.a[it274];
{ _ = J.M(waiting_671, N.add, ref S[2696], J.Get(J.M(J.Get(renderer_161, N.properties, ref S[2697]), N.get, ref S[2698], m_684), N.currentProgram, ref S[2699]));
} } }
_ = J.M(renderer_161, N.setRenderTarget, ref S[2700], Val.Null);
Val all_675 = J.Get(waiting_671, N.size, ref S[2701]);
double t0_676 = Lib.Now();
if (!J.T(J.Get(G_181, N.ready, ref S[2702]))) { _ = J.Set(REPORT_278, N.programs, ref S[2703], all_675);
}
if (!J.T(J.M(J.Get(renderer_161, N.extensions, ref S[2704]), N.get, ref S[2705], "KHR_parallel_shader_compile"))) { return default(Val);
}
while ((J.T(J.Get(waiting_671, N.size, ref S[2706])) && ((Lib.Now() - t0_676) < 180000d))) { { Arr t275 = J.It(waiting_671); for (int it275 = 0; it275 < t275.n; it275++) { Val p_685 = t275.a[it275];
{ if ((!J.T(p_685) || J.T(J.M(p_685, N.isReady, ref S[2707])))) { _ = J.M(waiting_671, N.delete, ref S[2708], p_685);
}
} } }
_ = J.C(tell_669, (1d - (J.N(J.Get(waiting_671, N.size, ref S[2709])) / J.N(all_675))), (J.N(all_675) - J.N(J.Get(waiting_671, N.size, ref S[2710]))), all_675);
_ = Lib.Await(Lib.New_Promise(J.F1((_245, r_686) => Lib.setTimeout(r_686, 30d))));
}
return default(Val);
});
public static Val worldSteps_276(Val w_687) { Val steps_688 = J.M(M_world.groundJobs_160(w_687), N.map, ref S[2711], J.F1((_247, q_689) => J.F0((_248) => M_world.makeGround_161(q_689))));
if (!J.T(J.M(begun_274, N.has, ref S[2712], w_687))) { Val take_692 = default(Val);
_ = J.M(begun_274, N.add, ref S[2713], w_687);
Val roots_690 = default(Val);
Val left_691 = J.M(things_275, N.filter, ref S[2714], J.F1((_249, o_693) => { Val lv_694 = J.Get(J.Get(o_693, N.userData, ref S[2715]), N.levels, ref S[2716]);
return (J.T(out Val t276, (Val)(!J.T((J.NN(out Val t277, lv_694) ? (Val)(J.Len(t277)) : default(Val))))) ? t276 : J.M(lv_694, N.some, ref S[2717], J.F1((_250, l_695) => (Val)(J.Eq(M_world.worldKey_159(l_695), w_687)))));
}));
take_692 = Lib.New_Set(left_691);
_ = (things_275 = J.M(things_275, N.filter, ref S[2718], J.F1((_251, o_696) => (Val)(!J.T(J.M(take_692, N.has, ref S[2719], o_696))))));
_ = (roots_690 = J.M(left_691, N.filter, ref S[2720], J.F1((_252, o_697) => (Val)(J.Eq(J.Get(o_697, N.parent, ref S[2721]), scene_162)))));
{ double i_698 = 0d;
for (; (i_698 < J.Len(roots_690)); _ = (i_698 += 60d)) { { Val part_699 = default(Val);
part_699 = J.M(roots_690, N.slice, ref S[2722], i_698, (i_698 + 60d));
_ = J.M(steps_688, N.push, ref S[2723], J.F0((_253) => M_soften.soften_27(part_699, quality_158, J.F1((_254, o_700) => M_world.levelAt_123(J.N(J.At(J.Get(J.Get(o_700, N.matrixWorld, ref S[2724]), N.elements, ref S[2725]), 12d)), J.N(J.At(J.Get(J.Get(o_700, N.matrixWorld, ref S[2726]), N.elements, ref S[2727]), 14d)), 25d)))));
} } }
_ = J.M(steps_688, N.push, ref S[2728], J.F0((_255) => { _ = M_dress.dress_47(G_181, scene_162, quality_158, w_687, J.M(J.Get(scene_162, N.children, ref S[2729]), N.filter, ref S[2730], J.F1((_256, o_701) => { Val lv_702 = J.Get(J.Get(o_701, N.userData, ref S[2731]), N.levels, ref S[2732]);
return (J.T(out Val t278, (Val)(!J.T((J.NN(out Val t279, lv_702) ? (Val)(J.Len(t279)) : default(Val))))) ? t278 : J.M(lv_702, N.some, ref S[2733], J.F1((_257, l_703) => (Val)(J.Eq(M_world.worldKey_159(l_703), w_687)))));
})));
if ((J.T((J.NN(out Val t280, J.GetK(G_181, w_687)) ? J.Get(t280, N.cols, ref S[2734]) : default(Val))) && J.Eq(w_687, (Val)("lode")))) { _ = J.Set(J.Get(G_181, N.lode, ref S[2736]), N.cols, ref S[2737], Val.Null);
}
return default(Val);
}));
}
{ Arr t282 = J.It(J.Get(M_world.world_156, N.grassJobs, ref S[2738])); for (int it282 = 0; it282 < t282.n; it282++) { Val j_704 = t282.a[it282];
{ if (J.Eq(J.Get(j_704, N.w, ref S[2739]), w_687)) { _ = J.M(steps_688, N.push, ref S[2740], J.F0((_258) => (Val)(M_world.growOne_162(w_687))));
}
} } }
return steps_688;
}
public static Val needWorld_277(Val level_705) { Val w_706 = default(Val);
w_706 = M_world.worldKey_159(level_705);
if ((!J.T(J.M(built_273, N.has, ref S[2741], w_706)) || J.T(J.M(J.Get(M_world.world_156, N.grassJobs, ref S[2742]), N.some, ref S[2743], J.F1((_260, j_707) => (Val)(J.Eq(J.Get(j_707, N.w, ref S[2744]), w_706))))))) { { Arr t283 = J.It(worldSteps_276(w_706)); for (int it283 = 0; it283 < t283.n; it283++) { Val s_708 = t283.a[it283];
{ _ = J.C(s_708);
} } }
_ = J.M(built_273, N.add, ref S[2745], w_706);
}
return default(Val);
}
public static Val report_279() { try { _ = J.M(Lib.g_localStorage, N.setItem, ref S[2746], "wispwild-report", Lib.JSON_stringify(REPORT_278));
} catch (System.Exception ) { }
return default(Val);
}
public static Val breathe_280() => Lib.New_Promise(J.F1((_263, r_709) => Lib.setTimeout(r_709, 0d)));
public static Val boot_281() => Lib.Async(() => { Val loader_726 = default(Val);
Val models_730 = default(Val);
Val assets_731 = default(Val);
double last_734 = default(double);
double fpsT_735 = default(double);
double frames_736 = default(double);
double low_737 = default(double);
bool tick_738 = default(bool);
bool steady_739 = default(bool);
double drawn_740 = default(double);
bool skip_741 = default(bool);
_ = resize_180();
_ = setupComposer_179();
_ = resize_180();
Val manager_724 = (Val)new Three.LoadingManager();
_ = J.Set(manager_724, N.onProgress, ref S[2748], J.F3((_265, _u_743, a_744, b_745) => J.M(M_ui.ui_15, N.loadProgress, ref S[2747], ((0.6d * J.N(a_744)) / J.N(b_745)))));
_ = J.Set(REPORT_278, N.at, ref S[2749], Lib.Date_now());
Val step_725(double f_746, string note_747) { _ = J.M(J.Get(REPORT_278, N.steps, ref S[2750]), N.push, ref S[2751], J.A(Lib.Round(Lib.Now()), J.M((Val)(note_747), N.replace, ref S[2752], "…", "")));
_ = report_279();
_ = J.M(M_ui.ui_15, N.loadProgress, ref S[2753], f_746, note_747);
return Lib.New_Promise(J.F1((_267, r_748) => Lib.setTimeout(r_748, 30d)));
}
loader_726 = (Val)new Three.GLTFLoader(manager_724);
Val get_727(string u_749) => J.M(loader_726, N.loadAsync, ref S[2754], u_749);
Val worldNames_728 = J.A("tree_single_A", "tree_single_B", "rock_single_A", "rock_single_B", "rock_single_C", "rock_single_D", "rock_single_E", "cloud_big", "cloud_small", "waterlily_A", "waterplant_A", "building_home_A_blue", "building_home_B_blue", "building_windmill_blue", "building_well_blue", "building_destroyed", "barrel", "crate_A_big", "tent", "flag_blue", "sack", "wheelbarrow");
Val t285 = Lib.Await(Lib.Promise_all((Val)J.A0().Add(get_727("assets/models/chars/Mage.glb")).AddAll(J.M(worldNames_728, N.map, ref S[2755], J.F1((_269, n_750) => get_727(string.Concat("assets/models/world/", J.S(n_750), ".gltf")))))));
Val mage_729 = J.At(t285, 0d);
models_730 = J.From(t285, 1);
assets_731 = J.Set(G_181, N.assets, ref S[2756], (Val)J.O0());
_ = Lib.Await(M_cast.loadCast_15(mage_729, renderer_161, quality_158));
_ = J.M(worldNames_728, N.forEach, ref S[2757], J.F2((_270, n_751, i_752) => { _ = J.SetK(assets_731, n_751, J.Get(J.GetK(models_730, i_752), N.scene, ref S[2758]));
if (!J.T(J.Get(M_shaders.DETAIL_8, N.on, ref S[2759]))) { _ = M_shaders.mattModel_10(J.GetK(assets_731, n_751));
}
return default(Val);
}));
_ = load_190();
if (J.T(J.M(params_147, N.get, ref S[2760], "fresh"))) { _ = J.Set(G_181, N.state, ref S[2761], freshState_186());
}
if (J.T(J.M(params_147, N.get, ref S[2762], "give"))) { _ = J.Set(J.Get(G_181, N.state, ref S[2766]), N.wisps, ref S[2767], ((J.N(J.M(params_147, N.get, ref S[2765], "give")) > 1d) ? J.A("ember", "gale", "terra", "tide") : J.A("ember", "gale", "terra")));
}
if ((J.N(J.M(params_147, N.get, ref S[2769], "awake")) > 1d)) { _ = Lib.Object_assign(J.Get(G_181, N.state, ref S[2770]), J.O(L43, J.A(1d, 1d, 1d), true));
}
if ((J.N(J.M(params_147, N.get, ref S[2772], "awake")) > 2d)) { _ = Lib.Object_assign(J.Get(G_181, N.state, ref S[2773]), J.O(L44, J.A(1d, 1d, 1d), true));
}
if ((J.N(J.M(params_147, N.get, ref S[2775], "awake")) > 3d)) { _ = Lib.Object_assign(J.Get(G_181, N.state, ref S[2776]), J.O(L45, J.A(1d, 1d, 1d), true));
}
if ((J.N(J.M(params_147, N.get, ref S[2778], "awake")) > 4d)) { _ = J.Set(J.Get(G_181, N.state, ref S[2780]), N.heart3, ref S[2781], true);
}
if (J.T(J.M(params_147, N.get, ref S[2782], "ship"))) { _ = Lib.Object_assign(J.Get(G_181, N.state, ref S[2783]), J.O(L46, (Val)J.O0().Spread(J.Get(J.Get(G_181, N.state, ref S[2784]), N.wonders, ref S[2785])).Put(N.cinder, 1d), 1d));
}
if (J.T(J.M(params_147, N.get, ref S[2786], "rime"))) { _ = Lib.Object_assign(J.Get(G_181, N.state, ref S[2787]), J.O(L46, (Val)J.O0().Spread(J.Get(J.Get(G_181, N.state, ref S[2788]), N.wonders, ref S[2789])).Put(N.cinder, 1d).Put(N.rime, 1d), 1d));
}
if (J.T(J.M(params_147, N.get, ref S[2790], "worlds"))) { _ = Lib.Object_assign(J.Get(G_181, N.state, ref S[2791]), J.O(L46, (Val)J.O0().Spread(J.Get(J.Get(G_181, N.state, ref S[2792]), N.wonders, ref S[2793])).Put(N.cinder, 1d).Put(N.rime, 1d).Put(N.clock, 1d).Put(N.tide, 1d).Put(N.bloom, 1d).Put(N.moon, 1d).Put(N.dune, 1d).Put(N.storm, 1d).Put(N.prism, 1d).Put(N.echo, 1d).Put(N.cap, 1d).Put(N.bub, 1d).Put(N.tee, 1d).Put(N.roll, 1d).Put(N.ring, 1d).Put(N.year, 1d).Put(N.tind, 1d).Put(N.weir, 1d).Put(N.wool, 1d).Put(N.trun, 1d).Put(N.lode, 1d).Put(N.slip, 1d).Put(N.sway, 1d).Put(N.span, 1d).Put(N.mum, 1d).Put(N.gliss, 1d), 1d));
}
if (J.T(J.M(params_147, N.get, ref S[2794], "cp"))) { _ = J.Set(J.Get(G_181, N.state, ref S[2797]), N.checkpoint, ref S[2798], J.M(params_147, N.get, ref S[2796], "cp"));
}
if (J.T(J.M(params_147, N.get, ref S[2799], "awake"))) { _ = Lib.Object_assign(J.Get(G_181, N.state, ref S[2800]), J.O(L47, J.A(1d, 1d, 1d), true, true));
}
_ = M_fx.initFx_16(scene_162);
_ = M_fx.setFxScale_17((J.N(Lib.g_innerHeight) * J.N(J.M(renderer_161, N.getPixelRatio, ref S[2801]))));
_ = Lib.Await(step_725(0.62d, "Raising the isles…"));
_ = M_world.buildWorld_164(scene_162, assets_731, quality_158);
_ = Lib.Await(step_725(0.68d, "Waking the creatures…"));
_ = J.Set(G_181, N.player, ref S[2802], J.New((Val)M_player.Player_29, mage_729));
_ = J.M(scene_162, N.add, ref S[2803], J.Get(J.Get(G_181, N.player, ref S[2804]), N.root, ref S[2805]));
_ = J.Set(G_181, N.motes, ref S[2806], J.New((Val)M_entities.Motes_48, scene_162));
_ = J.Set(G_181, N.spells, ref S[2807], J.New((Val)M_spells.Spells_24, G_181));
_ = M_entities.populate_95(G_181, assets_731, M_world.rng_19(99d));
_ = Lib.Await(step_725(0.72d, "Lighting the lamps…"));
{ Arr t289 = (kept117 ??= J.It(J.A("blossoms", "solved", "runBest"))); for (int it289 = 0; it289 < t289.n; it289++) { Val k_753 = t289.a[it289];
{ _ = J.SetK(J.Get(G_181, N.state, ref S[2810]), k_753, (J.T(out Val t291, J.GetK(J.Get(G_181, N.state, ref S[2809]), k_753)) ? t291 : (Val)J.O0()));
} } }
_ = J.Set(G_181, N.quests, ref S[2811], J.New((Val)M_quests.Quests_30, G_181));
_ = J.MN(J.Get(G_181, N.allLamps, ref S[2814]), N.push, ref S[2815], J.A0().AddAll(J.M(J.Get(G_181, N.quests, ref S[2812]), N.lights, ref S[2813])));
_ = J.Set(G_181, N.wonders, ref S[2816], J.New((Val)M_wonders.Wonders_29, G_181));
_ = J.MN(J.Get(G_181, N.allLamps, ref S[2819]), N.push, ref S[2820], J.A0().AddAll(J.M(J.Get(G_181, N.wonders, ref S[2817]), N.lights, ref S[2818])));
_ = J.Set(G_181, N.cinder, ref S[2821], J.New((Val)M_cinder.Cinder_31, G_181));
_ = J.Set(G_181, N.cisles, ref S[2822], J.New((Val)M_cisles.CIsles_46, G_181));
_ = J.MN(J.Get(G_181, N.allLamps, ref S[2825]), N.push, ref S[2826], J.A0().AddAll(J.M(J.Get(G_181, N.cisles, ref S[2823]), N.lights, ref S[2824])));
_ = J.Set(G_181, N.rime, ref S[2827], J.New((Val)M_rime.Rime_35, G_181));
_ = J.Set(G_181, N.clock, ref S[2828], J.New((Val)M_clock.Clock_25, G_181));
_ = J.Set(G_181, N.tide, ref S[2829], J.New((Val)M_tide.Tide_25, G_181));
_ = J.Set(G_181, N.guardians, ref S[2830], J.New((Val)M_guardians.Guardians_88, G_181));
_ = J.MN(J.Get(G_181, N.allLamps, ref S[2835]), N.push, ref S[2836], J.A0().AddAll(J.Get(J.Get(J.Get(J.Get(G_181, N.guardians, ref S[2831]), N.by, ref S[2832]), N.rime, ref S[2833]), N.bowls, ref S[2834])));
_ = J.Set(G_181, N.keepsakes, ref S[2837], J.New((Val)M_keepsakes.Keepsakes_13, G_181));
_ = J.Set(G_181, N.bloom, ref S[2838], J.New((Val)M_bloom.Bloom_24, G_181));
_ = J.Set(G_181, N.moon, ref S[2839], J.New((Val)M_moon.Moon_25, G_181));
_ = J.MN(J.Get(G_181, N.allLamps, ref S[2842]), N.push, ref S[2843], J.A0().AddAll(J.M(J.Get(G_181, N.moon, ref S[2840]), N.lights, ref S[2841])));
_ = J.Set(G_181, N.dune, ref S[2844], J.New((Val)M_dune.Dune_27, G_181));
_ = J.Set(G_181, N.storm, ref S[2845], J.New((Val)M_storm.Storm_32, G_181));
_ = J.Set(G_181, N.prism, ref S[2846], J.New((Val)M_prism.Prism_26, G_181));
_ = J.Set(G_181, N.echo, ref S[2847], J.New((Val)M_echo.Echo_22, G_181));
_ = J.Set(G_181, N.cap, ref S[2848], J.New((Val)M_cap.Cap_26, G_181));
_ = J.Set(G_181, N.bub, ref S[2849], J.New((Val)M_bub.Bub_25, G_181));
_ = J.Set(G_181, N.tee, ref S[2850], J.New((Val)M_tee.Tee_33, G_181));
_ = J.Set(G_181, N.roll, ref S[2851], J.New((Val)M_roll.Roll_32, G_181));
_ = J.Set(G_181, N.ring, ref S[2852], J.New((Val)M_ring.Ring_28, G_181));
_ = J.Set(G_181, N.year, ref S[2853], J.New((Val)M_year.Year_33, G_181));
_ = J.Set(G_181, N.tind, ref S[2854], J.New((Val)M_tind.Tind_40, G_181));
_ = J.Set(G_181, N.weir, ref S[2855], J.New((Val)M_weir.Weir_38, G_181));
_ = J.Set(G_181, N.wool, ref S[2856], J.New((Val)M_wool.Wool_41, G_181));
_ = J.Set(G_181, N.trun, ref S[2857], J.New((Val)M_trun.Trun_41, G_181));
_ = J.Set(G_181, N.lode, ref S[2858], J.New((Val)M_lode.Lode_33, G_181));
_ = J.Set(G_181, N.slip, ref S[2859], J.New((Val)M_slip.Slip_35, G_181));
_ = J.Set(G_181, N.sway, ref S[2860], J.New((Val)M_sway.Sway_42, G_181));
_ = J.Set(G_181, N.span, ref S[2861], J.New((Val)M_span.Span_41, G_181));
_ = J.Set(G_181, N.mum, ref S[2862], J.New((Val)M_mum.Mum_34, G_181));
_ = J.Set(G_181, N.gliss, ref S[2863], J.New((Val)M_gliss.Gliss_46, G_181));
_ = J.MN(J.Get(G_181, N.allLamps, ref S[2904]), N.push, ref S[2905], J.A0().AddAll(J.M(J.Get(G_181, N.gliss, ref S[2864]), N.lights, ref S[2865])).AddAll(J.M(J.Get(G_181, N.slip, ref S[2866]), N.lights, ref S[2867])).AddAll(J.M(J.Get(G_181, N.sway, ref S[2868]), N.lights, ref S[2869])).AddAll(J.M(J.Get(G_181, N.span, ref S[2870]), N.lights, ref S[2871])).AddAll(J.M(J.Get(G_181, N.mum, ref S[2872]), N.lights, ref S[2873])).AddAll(J.M(J.Get(G_181, N.lode, ref S[2874]), N.lights, ref S[2875])).AddAll(J.M(J.Get(G_181, N.trun, ref S[2876]), N.lights, ref S[2877])).AddAll(J.M(J.Get(G_181, N.wool, ref S[2878]), N.lights, ref S[2879])).AddAll(J.M(J.Get(G_181, N.weir, ref S[2880]), N.lights, ref S[2881])).AddAll(J.M(J.Get(G_181, N.tind, ref S[2882]), N.lights, ref S[2883])).AddAll(J.M(J.Get(G_181, N.year, ref S[2884]), N.lights, ref S[2885])).AddAll(J.M(J.Get(G_181, N.ring, ref S[2886]), N.lights, ref S[2887])).AddAll(J.M(J.Get(G_181, N.roll, ref S[2888]), N.lights, ref S[2889])).AddAll(J.M(J.Get(G_181, N.tee, ref S[2890]), N.lights, ref S[2891])).AddAll(J.M(J.Get(G_181, N.dune, ref S[2892]), N.lights, ref S[2893])).AddAll(J.M(J.Get(G_181, N.storm, ref S[2894]), N.lights, ref S[2895])).AddAll(J.M(J.Get(G_181, N.prism, ref S[2896]), N.lights, ref S[2897])).AddAll(J.M(J.Get(G_181, N.echo, ref S[2898]), N.lights, ref S[2899])).AddAll(J.M(J.Get(G_181, N.cap, ref S[2900]), N.lights, ref S[2901])).AddAll(J.M(J.Get(G_181, N.bub, ref S[2902]), N.lights, ref S[2903])));
_ = J.Set(G_181, N.sun, ref S[2906], J.New((Val)M_sun.Sun_32, G_181));
_ = J.MN(J.Get(G_181, N.allLamps, ref S[2909]), N.push, ref S[2910], J.A0().AddAll(J.M(J.Get(G_181, N.sun, ref S[2907]), N.lights, ref S[2908])));
_ = J.Set(G_181, N.extras, ref S[2939], J.A(J.Get(G_181, N.rime, ref S[2911]), J.Get(G_181, N.clock, ref S[2912]), J.Get(G_181, N.tide, ref S[2913]), J.Get(G_181, N.bloom, ref S[2914]), J.Get(G_181, N.moon, ref S[2915]), J.Get(G_181, N.dune, ref S[2916]), J.Get(G_181, N.storm, ref S[2917]), J.Get(G_181, N.prism, ref S[2918]), J.Get(G_181, N.echo, ref S[2919]), J.Get(G_181, N.cap, ref S[2920]), J.Get(G_181, N.bub, ref S[2921]), J.Get(G_181, N.tee, ref S[2922]), J.Get(G_181, N.roll, ref S[2923]), J.Get(G_181, N.ring, ref S[2924]), J.Get(G_181, N.year, ref S[2925]), J.Get(G_181, N.tind, ref S[2926]), J.Get(G_181, N.weir, ref S[2927]), J.Get(G_181, N.wool, ref S[2928]), J.Get(G_181, N.trun, ref S[2929]), J.Get(G_181, N.lode, ref S[2930]), J.Get(G_181, N.slip, ref S[2931]), J.Get(G_181, N.sway, ref S[2932]), J.Get(G_181, N.span, ref S[2933]), J.Get(G_181, N.mum, ref S[2934]), J.Get(G_181, N.gliss, ref S[2935]), J.Get(G_181, N.guardians, ref S[2936]), J.Get(G_181, N.keepsakes, ref S[2937]), J.Get(G_181, N.sun, ref S[2938])));
_ = J.Set(G_181, N.voyage, ref S[2940], J.New((Val)M_voyage.Voyage_21, G_181));
_ = J.Set(G_181, N.backdrop, ref S[2941], J.New((Val)M_backdrop.Backdrop_17, G_181, scene_162, sky_172, sunDir_164));
_ = J.M(J.Get(G_181, N.quests, ref S[2942]), N.restore, ref S[2943]);
_ = J.M(J.Get(G_181, N.wonders, ref S[2944]), N.restore, ref S[2945]);
_ = J.M(J.Get(G_181, N.cinder, ref S[2946]), N.restore, ref S[2947]);
_ = J.M(J.Get(G_181, N.cisles, ref S[2948]), N.restore, ref S[2949]);
{ Arr t292 = J.It(J.Get(G_181, N.extras, ref S[2950])); for (int it292 = 0; it292 < t292.n; it292++) { Val m_754 = t292.a[it292];
{ _ = J.M(m_754, N.restore, ref S[2951]);
} } }
_ = J.M(J.Get(G_181, N.voyage, ref S[2952]), N.restore, ref S[2953]);
{ Arr t293 = J.It(J.Get(G_181, N.caches, ref S[2954])); for (int it293 = 0; it293 < t293.n; it293++) { Val c_755 = t293.a[it293];
{ if (J.T(J.GetK(J.Get(J.Get(G_181, N.state, ref S[2955]), N.caches, ref S[2956]), J.Get(c_755, N.to, ref S[2957])))) { _ = J.Set(J.Get(J.Get(c_755, N.lid, ref S[2960]), N.rotation, ref S[2961]), N.x, ref S[2962], (-1.2d));
_ = J.Set(J.Get(J.Get(c_755, N.lid, ref S[2965]), N.position, ref S[2966]), N.z, ref S[2967], (-0.3d));
_ = J.Set(J.Get(c_755, N.glow, ref S[2969]), N.visible, ref S[2970], false);
}
} } }
_ = Lib.Await(step_725(0.76d, "Setting out the villages…"));
_ = J.Set(G_181, N.home, ref S[2971], J.New((Val)M_home.Home_25, G_181));
Val s_732 = J.Get(G_181, N.state, ref S[2972]);
_ = slotWisps_197();
_ = J.Set(J.Get(G_181, N.player, ref S[2975]), N.maxHp, ref S[2976], J.Get(s_732, N.maxHp, ref S[2974]));
_ = J.Set(J.Get(G_181, N.player, ref S[2979]), N.hp, ref S[2980], J.Get(s_732, N.maxHp, ref S[2978]));
{ Arr t299 = J.Keys(J.Get(s_732, N.motesTaken, ref S[2981])); for (int it299 = 0; it299 < t299.n; it299++) { string i_756 = J.S(t299.a[it299]);
{ _ = J.M(J.Get(G_181, N.motes, ref S[2982]), N.kill, ref S[2983], J.N(i_756));
} } }
_ = J.Set(G_181, N.heartOf, ref S[3043], (Val)J.O0().Put(N.main, J.Get(G_181, N.heart, ref S[2984])).Put(N.mist, J.Get(G_181, N.heart2, ref S[2985])).Put(N.gale, J.Get(G_181, N.heart4, ref S[2986])).Put(N.dusk, J.Get(G_181, N.heart5, ref S[2987])).Put(N.hush, J.Get(G_181, N.heart3, ref S[2988])).Put(N.cinder, J.Get(J.Get(G_181, N.cinder, ref S[2989]), N.heart, ref S[2990])).Spread(J.Get(J.Get(G_181, N.cisles, ref S[2991]), N.hearts, ref S[2992])).Put(N.rime, J.Get(J.Get(G_181, N.rime, ref S[2993]), N.heart, ref S[2994])).Put(N.clock, J.Get(J.Get(G_181, N.clock, ref S[2995]), N.heart, ref S[2996])).Put(N.tide, J.Get(J.Get(G_181, N.tide, ref S[2997]), N.heart, ref S[2998])).Put(N.bloom, J.Get(J.Get(G_181, N.bloom, ref S[2999]), N.heart, ref S[3000])).Put(N.moon, J.Get(J.Get(G_181, N.moon, ref S[3001]), N.heart, ref S[3002])).Put(N.dune, J.Get(J.Get(G_181, N.dune, ref S[3003]), N.heart, ref S[3004])).Put(N.storm, J.Get(J.Get(G_181, N.storm, ref S[3005]), N.heart, ref S[3006])).Put(N.prism, J.Get(J.Get(G_181, N.prism, ref S[3007]), N.heart, ref S[3008])).Put(N.echo, J.Get(J.Get(G_181, N.echo, ref S[3009]), N.heart, ref S[3010])).Put(N.cap, J.Get(J.Get(G_181, N.cap, ref S[3011]), N.heart, ref S[3012])).Put(N.bub, J.Get(J.Get(G_181, N.bub, ref S[3013]), N.heart, ref S[3014])).Put(N.tee, J.Get(J.Get(G_181, N.tee, ref S[3015]), N.heart, ref S[3016])).Put(N.roll, J.Get(J.Get(G_181, N.roll, ref S[3017]), N.heart, ref S[3018])).Put(N.ring, J.Get(J.Get(G_181, N.ring, ref S[3019]), N.heart, ref S[3020])).Put(N.year, J.Get(J.Get(G_181, N.year, ref S[3021]), N.heart, ref S[3022])).Put(N.tind, J.Get(J.Get(G_181, N.tind, ref S[3023]), N.heart, ref S[3024])).Put(N.weir, J.Get(J.Get(G_181, N.weir, ref S[3025]), N.heart, ref S[3026])).Put(N.wool, J.Get(J.Get(G_181, N.wool, ref S[3027]), N.heart, ref S[3028])).Put(N.trun, J.Get(J.Get(G_181, N.trun, ref S[3029]), N.heart, ref S[3030])).Put(N.lode, J.Get(J.Get(G_181, N.lode, ref S[3031]), N.heart, ref S[3032])).Put(N.slip, J.Get(J.Get(G_181, N.slip, ref S[3033]), N.heart, ref S[3034])).Put(N.sway, J.Get(J.Get(G_181, N.sway, ref S[3035]), N.heart, ref S[3036])).Put(N.span, J.Get(J.Get(G_181, N.span, ref S[3037]), N.heart, ref S[3038])).Put(N.mum, J.Get(J.Get(G_181, N.mum, ref S[3039]), N.heart, ref S[3040])).Put(N.gliss, J.Get(J.Get(G_181, N.gliss, ref S[3041]), N.heart, ref S[3042])));
_ = J.Set(G_181, N.lampsOf, ref S[3048], J.O(L48, J.Get(G_181, N.braziers, ref S[3044]), J.Get(G_181, N.springs, ref S[3045]), J.Get(G_181, N.chimes, ref S[3046]), J.Get(G_181, N.pyres, ref S[3047])));
{ Arr t300 = J.Keys(J.Get(G_181, N.lampsOf, ref S[3049])); for (int it300 = 0; it300 < t300.n; it300++) { string id_757 = J.S(t300.a[it300]);
{ Val arr_758 = default(Val);
arr_758 = J.GetK(s_732, J.Get(J.GetK(ISLE_182, id_757), N.lampKey, ref S[3050]));
_ = J.M(J.GetK(J.Get(G_181, N.lampsOf, ref S[3051]), id_757), N.forEach, ref S[3052], J.F2((_271, b_759, i_760) => { if (J.T(J.GetK(arr_758, i_760))) { _ = J.M(b_759, N.kindle, ref S[3053], G_181, true);
}
return default(Val);
}));
_ = J.M(J.GetK(J.Get(G_181, N.heartOf, ref S[3054]), id_757), N.setProgress, ref S[3055], sum_185(arr_758));
} } }
{ Arr t301 = J.It(J.Get(G_181, N.sparks, ref S[3056])); for (int it301 = 0; it301 < t301.n; it301++) { Val sp_761 = t301.a[it301];
{ if (J.T(J.GetK(J.Get(s_732, N.sparks, ref S[3057]), J.Get(sp_761, N.id, ref S[3058])))) { _ = J.M(sp_761, N.take, ref S[3059]);
}
} } }
_ = J.M(M_ui.ui_15, N.sparks, ref S[3060], J.Len(Lib.Object_keys(J.Get(s_732, N.sparks, ref S[3061]))), J.Len(J.Get(G_181, N.sparks, ref S[3062])));
{ Arr t302 = J.It(J.Get(G_181, N.brambles, ref S[3063])); for (int it302 = 0; it302 < t302.n; it302++) { Val b_762 = t302.a[it302];
{ if (J.T(J.GetK(J.A(J.At(J.Get(s_732, N.braziers, ref S[3064]), 1d), J.At(J.Get(s_732, N.springs, ref S[3065]), 2d), J.At(J.Get(s_732, N.pyres, ref S[3066]), 1d)), J.Get(b_762, N.group, ref S[3067])))) { _ = J.Set(b_762, N.state, ref S[3068], 1d);
_ = J.Set(b_762, N.t, ref S[3069], 2d);
}
} } }
if (((J.T(J.At(J.Get(s_732, N.springs, ref S[3070]), 0d)) && J.T(J.At(J.Get(s_732, N.springs, ref S[3071]), 1d))) && J.T(J.At(J.Get(s_732, N.springs, ref S[3072]), 2d)))) { _ = J.Set(M_world.LAKE_85, N.level, ref S[3074], J.Get(M_world.LAKE_85, N.full, ref S[3073]));
}
if (J.T(J.Get(s_732, N.heart3, ref S[3075]))) { _ = J.Set(J.Get(M_shaders.U_3, N.uGlobal, ref S[3077]), N.value, ref S[3078], 1d);
_ = J.Set(J.Get(G_181, N.hush, ref S[3080]), N.dead, ref S[3081], true);
_ = J.Set(J.Get(J.Get(G_181, N.hush, ref S[3084]), N.obj, ref S[3085]), N.visible, ref S[3086], false);
_ = J.M(J.Get(G_181, N.heart3, ref S[3087]), N.setProgress, ref S[3088], 3d);
{ Arr t306 = J.It(J.Get(G_181, N.arenaLamps, ref S[3089])); for (int it306 = 0; it306 < t306.n; it306++) { Val l_763 = t306.a[it306];
{ if (J.T(J.Get(l_763, N.light, ref S[3090]))) { _ = J.M(l_763, N.light, ref S[3091], G_181, true);
} else { _ = J.M(l_763, N.wake, ref S[3092], G_181, true);
}
} } }
}
{ Arr t307 = J.It(ORDER_183); for (int it307 = 0; it307 < t307.n; it307++) { Val id_764 = t307.a[it307];
{ if (J.T(J.GetK(s_732, J.Get(J.GetK(ISLE_182, id_764), N.flag, ref S[3093])))) { Val h_765 = J.GetK(J.Get(G_181, N.heartOf, ref S[3094]), id_764);
_ = J.Set(h_765, N.awake, ref S[3095], true);
_ = J.Set(h_765, N.wave, ref S[3096], J.GetK(WAVE_213, id_764));
{ Arr t308 = J.It(J.Get(G_181, N.gloomlings, ref S[3097])); for (int it308 = 0; it308 < t308.n; it308++) { Val g_766 = t308.a[it308];
{ if (J.Eq(J.Get(g_766, N.isle, ref S[3098]), id_764)) { _ = J.Set(g_766, N.dead, ref S[3099], true);
_ = J.Set(J.Get(g_766, N.obj, ref S[3101]), N.visible, ref S[3102], false);
}
} } }
}
} } }
_ = makeFerry_222((J.T(J.GetK(J.Get(M_world.world_156, N.docks, ref S[3103]), J.Get(s_732, N.checkpoint, ref S[3104]))) ? J.Get(s_732, N.checkpoint, ref S[3105]) : (Val)((J.Eq(J.Get(s_732, N.checkpoint, ref S[3106]), (Val)("arena")) ? "hush" : "home"))));
_ = J.Set(G_181, N.region, ref S[3108], J.Get(s_732, N.checkpoint, ref S[3107]));
_ = J.Set(s_732, N.up, ref S[3110], (J.T(out Val t310, J.Get(s_732, N.up, ref S[3109])) ? t310 : (Val)J.O0()));
if (J.T(J.M(params_147, N.get, ref S[3111], "up"))) { { Arr t311 = J.It(UPGRADES_201); for (int it311 = 0; it311 < t311.n; it311++) { Val u_767 = t311.a[it311];
{ _ = J.SetK(J.Get(s_732, N.up, ref S[3114]), J.Get(u_767, N.id, ref S[3113]), 1d);
} } }
}
_ = J.M(J.Get(G_181, N.home, ref S[3115]), N.restore, ref S[3116]);
_ = applyUpgrades_202();
_ = growHome_204(false);
_ = J.Set(G_181, N.missions, ref S[3117], J.New((Val)M_missions.Missions_16, G_181));
_ = J.M(J.Get(G_181, N.missions, ref S[3118]), N.restore, ref S[3119]);
_ = J.Set(G_181, N.folk, ref S[3120], J.New((Val)M_folk.Folk_20, G_181));
_ = J.M(J.Get(G_181, N.folk, ref S[3121]), N.restore, ref S[3122]);
_ = J.M(J.Get(G_181, N.extras, ref S[3123]), N.push, ref S[3124], J.Get(G_181, N.folk, ref S[3125]));
_ = J.Set(G_181, N.feats, ref S[3126], J.New((Val)M_feats.Feats_2, G_181));
_ = J.M(J.Get(G_181, N.extras, ref S[3127]), N.push, ref S[3128], J.Get(G_181, N.feats, ref S[3129]));
_ = J.Set(G_181, N.story, ref S[3132], J.New((Val)M_story.Story_20, G_181, ISLE_182, J.Get(J.Get(G_181, N.missions, ref S[3130]), N.gate, ref S[3131])));
_ = J.M(J.Get(G_181, N.extras, ref S[3133]), N.push, ref S[3134], J.Get(G_181, N.story, ref S[3135]));
if (J.T(J.M(params_147, N.get, ref S[3136], "told"))) { _ = J.Set(J.Get(J.Get(G_181, N.story, ref S[3140]), N.S, ref S[3141]), N.told, ref S[3142], J.N(J.M(params_147, N.get, ref S[3139], "told")));
}
_ = goHome_253();
_ = J.Set(G_181, N.spire, ref S[3143], J.New((Val)M_spire.Spire_23, G_181));
_ = J.M(J.Get(G_181, N.spire, ref S[3144]), N.restore, ref S[3145]);
_ = J.M(J.Get(G_181, N.extras, ref S[3146]), N.push, ref S[3147], J.Get(G_181, N.spire, ref S[3148]));
_ = J.Set(G_181, N.well, ref S[3149], J.New((Val)M_well.Well_14, G_181));
_ = J.M(J.Get(G_181, N.well, ref S[3150]), N.restore, ref S[3151]);
_ = J.M(J.Get(G_181, N.extras, ref S[3152]), N.push, ref S[3153], J.Get(G_181, N.well, ref S[3154]));
_ = J.Set(G_181, N.tower, ref S[3155], J.New((Val)M_tower.Tower_21, G_181));
_ = J.M(J.Get(G_181, N.tower, ref S[3156]), N.restore, ref S[3157]);
_ = J.M(J.Get(G_181, N.extras, ref S[3158]), N.push, ref S[3159], J.Get(G_181, N.tower, ref S[3160]));
_ = J.Set(G_181, N.forge, ref S[3161], J.New((Val)M_forge.Forge_22, G_181));
_ = J.M(J.Get(G_181, N.forge, ref S[3162]), N.restore, ref S[3163]);
_ = J.M(J.Get(G_181, N.extras, ref S[3164]), N.push, ref S[3165], J.Get(G_181, N.forge, ref S[3166]));
_ = J.Set(G_181, N.vault, ref S[3167], J.New((Val)M_vault.Vault_17, G_181));
_ = J.M(J.Get(G_181, N.vault, ref S[3168]), N.restore, ref S[3169]);
_ = J.M(J.Get(G_181, N.extras, ref S[3170]), N.push, ref S[3171], J.Get(G_181, N.vault, ref S[3172]));
_ = J.Set(G_181, N.grotto, ref S[3173], J.New((Val)M_grotto.Grotto_23, G_181));
_ = J.M(J.Get(G_181, N.grotto, ref S[3174]), N.restore, ref S[3175]);
_ = J.M(J.Get(G_181, N.extras, ref S[3176]), N.push, ref S[3177], J.Get(G_181, N.grotto, ref S[3178]));
_ = J.Set(G_181, N.thornkeep, ref S[3179], J.New((Val)M_thornkeep.Thornkeep_13, G_181));
_ = J.M(J.Get(G_181, N.thornkeep, ref S[3180]), N.restore, ref S[3181]);
_ = J.M(J.Get(G_181, N.extras, ref S[3182]), N.push, ref S[3183], J.Get(G_181, N.thornkeep, ref S[3184]));
_ = J.Set(G_181, N.pyramid, ref S[3185], J.New((Val)M_pyramid.Pyramid_14, G_181));
_ = J.M(J.Get(G_181, N.pyramid, ref S[3186]), N.restore, ref S[3187]);
_ = J.M(J.Get(G_181, N.extras, ref S[3188]), N.push, ref S[3189], J.Get(G_181, N.pyramid, ref S[3190]));
_ = J.Set(G_181, N.stormtower, ref S[3191], J.New((Val)M_stormtower.StormTower_14, G_181));
_ = J.M(J.Get(G_181, N.stormtower, ref S[3192]), N.restore, ref S[3193]);
_ = J.M(J.Get(G_181, N.extras, ref S[3194]), N.push, ref S[3195], J.Get(G_181, N.stormtower, ref S[3196]));
_ = J.Set(G_181, N.kaleido, ref S[3197], J.New((Val)M_kaleido.Kaleido_6, G_181));
_ = J.M(J.Get(G_181, N.kaleido, ref S[3198]), N.restore, ref S[3199]);
_ = J.M(J.Get(G_181, N.extras, ref S[3200]), N.push, ref S[3201], J.Get(G_181, N.kaleido, ref S[3202]));
_ = J.Set(G_181, N.sporeway, ref S[3203], J.New((Val)M_sporeway.Sporeway_6, G_181));
_ = J.M(J.Get(G_181, N.sporeway, ref S[3204]), N.restore, ref S[3205]);
_ = J.M(J.Get(G_181, N.extras, ref S[3206]), N.push, ref S[3207], J.Get(G_181, N.sporeway, ref S[3208]));
_ = J.Set(G_181, N.bell, ref S[3209], J.New((Val)M_bell.Bell_11, G_181));
_ = J.M(J.Get(G_181, N.bell, ref S[3210]), N.restore, ref S[3211]);
_ = J.M(J.Get(G_181, N.extras, ref S[3212]), N.push, ref S[3213], J.Get(G_181, N.bell, ref S[3214]));
_ = J.Set(G_181, N.scalehouse, ref S[3215], J.New((Val)M_scalehouse.Scalehouse_8, G_181));
_ = J.M(J.Get(G_181, N.scalehouse, ref S[3216]), N.restore, ref S[3217]);
_ = J.M(J.Get(G_181, N.extras, ref S[3218]), N.push, ref S[3219], J.Get(G_181, N.scalehouse, ref S[3220]));
_ = J.Set(G_181, N.mill, ref S[3221], J.New((Val)M_mill.Mill_13, G_181));
_ = J.M(J.Get(G_181, N.mill, ref S[3222]), N.restore, ref S[3223]);
_ = J.M(J.Get(G_181, N.extras, ref S[3224]), N.push, ref S[3225], J.Get(G_181, N.mill, ref S[3226]));
_ = J.Set(G_181, N.gyre, ref S[3227], J.New((Val)M_gyre.Gyre_21, G_181));
_ = J.M(J.Get(G_181, N.gyre, ref S[3228]), N.restore, ref S[3229]);
_ = J.M(J.Get(G_181, N.extras, ref S[3230]), N.push, ref S[3231], J.Get(G_181, N.gyre, ref S[3232]));
_ = J.Set(G_181, N.alm, ref S[3233], J.New((Val)M_almanac.Almanac_16, G_181));
_ = J.M(J.Get(G_181, N.alm, ref S[3234]), N.restore, ref S[3235]);
_ = J.M(J.Get(G_181, N.extras, ref S[3236]), N.push, ref S[3237], J.Get(G_181, N.alm, ref S[3238]));
_ = J.Set(G_181, N.gran, ref S[3239], J.New((Val)M_granary.Granary_21, G_181));
_ = J.M(J.Get(G_181, N.gran, ref S[3240]), N.restore, ref S[3241]);
_ = J.M(J.Get(G_181, N.extras, ref S[3242]), N.push, ref S[3243], J.Get(G_181, N.gran, ref S[3244]));
_ = J.Set(G_181, N.wstair, ref S[3245], J.New((Val)M_waterstair.Waterstair_20, G_181));
_ = J.M(J.Get(G_181, N.wstair, ref S[3246]), N.restore, ref S[3247]);
_ = J.M(J.Get(G_181, N.extras, ref S[3248]), N.push, ref S[3249], J.Get(G_181, N.wstair, ref S[3250]));
_ = J.Set(G_181, N.barn, ref S[3251], J.New((Val)M_barn.Barn_19, G_181));
_ = J.M(J.Get(G_181, N.barn, ref S[3252]), N.restore, ref S[3253]);
_ = J.M(J.Get(G_181, N.extras, ref S[3254]), N.push, ref S[3255], J.Get(G_181, N.barn, ref S[3256]));
_ = J.Set(G_181, N.round, ref S[3257], J.New((Val)M_roundhouse.Roundhouse_24, G_181));
_ = J.M(J.Get(G_181, N.round, ref S[3258]), N.restore, ref S[3259]);
_ = J.M(J.Get(G_181, N.extras, ref S[3260]), N.push, ref S[3261], J.Get(G_181, N.round, ref S[3262]));
_ = J.Set(G_181, N.lstar, ref S[3263], J.New((Val)M_lodestar.Lodestar_21, G_181));
_ = J.M(J.Get(G_181, N.lstar, ref S[3264]), N.restore, ref S[3265]);
_ = J.M(J.Get(G_181, N.extras, ref S[3266]), N.push, ref S[3267], J.Get(G_181, N.lstar, ref S[3268]));
_ = J.Set(G_181, N.skiln, ref S[3269], J.New((Val)M_kiln.Kiln_21, G_181));
_ = J.M(J.Get(G_181, N.skiln, ref S[3270]), N.restore, ref S[3271]);
_ = J.M(J.Get(G_181, N.extras, ref S[3272]), N.push, ref S[3273], J.Get(G_181, N.skiln, ref S[3274]));
_ = J.Set(G_181, N.oak, ref S[3275], J.New((Val)M_oak.Oak_20, G_181));
_ = J.M(J.Get(G_181, N.oak, ref S[3276]), N.restore, ref S[3277]);
_ = J.M(J.Get(G_181, N.extras, ref S[3278]), N.push, ref S[3279], J.Get(G_181, N.oak, ref S[3280]));
_ = J.Set(G_181, N.spin, ref S[3281], J.New((Val)M_spin.Spin_12, G_181));
_ = J.M(J.Get(G_181, N.spin, ref S[3282]), N.restore, ref S[3283]);
_ = J.M(J.Get(G_181, N.extras, ref S[3284]), N.push, ref S[3285], J.Get(G_181, N.spin, ref S[3286]));
_ = J.Set(G_181, N.play, ref S[3287], J.New((Val)M_playhouse.Playhouse_17, G_181));
_ = J.M(J.Get(G_181, N.play, ref S[3288]), N.restore, ref S[3289]);
_ = J.M(J.Get(G_181, N.extras, ref S[3290]), N.push, ref S[3291], J.Get(G_181, N.play, ref S[3292]));
_ = J.Set(G_181, N.rlight, ref S[3293], J.New((Val)M_rimelight.Rimelight_19, G_181));
_ = J.M(J.Get(G_181, N.rlight, ref S[3294]), N.restore, ref S[3295]);
_ = J.M(J.Get(G_181, N.extras, ref S[3296]), N.push, ref S[3297], J.Get(G_181, N.rlight, ref S[3298]));
_ = J.Set(G_181, N.isleName, ref S[3300], J.F1((_272, id_768) => (J.T(out Val t314, (J.NN(out Val t315, J.GetK(ISLE_182, id_768)) ? J.Get(t315, N.name, ref S[3299]) : default(Val))) ? t314 : id_768)));
_ = J.Set(G_181, N.celebrate, ref S[3301], celebrate_251_v);
_ = J.Set(G_181, N.onSunRekindled, ref S[3302], sunEnding_250_v);
if (J.T(J.M(params_147, N.get, ref S[3303], "shards"))) { { double k_769 = 0d;
for (; (k_769 < J.N(J.M(params_147, N.get, ref S[3305], "shards"))); k_769++) { { _ = J.SetK(J.Get(s_732, N.shards, ref S[3307]), ("test-" + J.S(k_769)), 1d);
} } }
}
_ = J.Set(G_181, N.bond, ref S[3308], J.New((Val)M_bond.Bond_7, G_181));
_ = J.M(J.Get(G_181, N.bond, ref S[3309]), N.restore, ref S[3310]);
_ = J.Set(G_181, N.atlas, ref S[3311], J.New((Val)M_atlas.Atlas_23, G_181, ISLE_182));
_ = J.Set(G_181, N.ray, ref S[3312], J.New((Val)M_skyray.SkyRay_22, G_181));
_ = J.Set(G_181, N.charms, ref S[3313], J.New((Val)M_charms.Charms_6, G_181));
_ = applyUpgrades_202();
if (J.T(J.M(params_147, N.get, ref S[3314], "ray"))) { _ = J.Set(J.Get(G_181, N.state, ref S[3316]), N.ray, ref S[3317], 1d);
}
_ = J.Set(G_181, N.roadOpen, ref S[3318], roadOpen_216_v);
if (J.T(J.M(params_147, N.get, ref S[3319], "evo"))) { { Arr t318 = J.It(J.Get(J.Get(G_181, N.state, ref S[3320]), N.wisps, ref S[3321])); for (int it318 = 0; it318 < t318.n; it318++) { Val k_770 = t318.a[it318];
{ _ = J.M(J.Get(G_181, N.bond, ref S[3322]), N.evolve, ref S[3323], k_770, true);
} } }
}
if (J.T(J.Get(s_732, N.lighthouse, ref S[3324]))) { _ = applyLighthouse_211(true);
}
if (!J.T(J.Get(s_732, N.crown, ref S[3325]))) { Val b_771 = (Val)new Three.Mesh((Val)new Three.OctahedronGeometry(0.55d, 0d), (Val)new Three.MeshBasicMaterial(J.O(L49, 16752324d)));
_ = J.M(J.Get(b_771, N.position, ref S[3326]), N.copy, ref S[3327], M_world.P_134((Val)("crown"), 0d, 0d, 1.6d));
_ = J.M(b_771, N.add, ref S[3328], M_fx.glowSprite_24((Val)(16743088d), 5d, 0.8d));
_ = J.M(scene_162, N.add, ref S[3329], b_771);
_ = J.Set(G_181, N.blossom, ref S[3330], b_771);
_ = J.Set(G_181, N.blossomY, ref S[3333], J.Y(J.Get(b_771, N.position, ref S[3331]), ref S[3332]));
}
_ = J.M(M_ui.ui_15, N.motes, ref S[3334], J.Get(s_732, N.motes, ref S[3335]));
_ = J.M(J.Get(G_181, N.player, ref S[3336]), N.teleport, ref S[3337], (J.T(J.GetK(SPAWN_195, J.Get(s_732, N.checkpoint, ref S[3338]))) ? J.CS(J.GetK(J.Tmp(out Val t319, SPAWN_195), J.Get(s_732, N.checkpoint, ref S[3339])), t319) : J.M(SPAWN_195, N.home, ref S[3340])), Math.PI);
_ = J.Set(cam_191, N.yaw, ref S[3341], 0.5d);
Val tp_733 = J.M(params_147, N.get, ref S[3342], "tp");
if (J.T(tp_733)) { Val t320 = J.M(J.M(tp_733, N.split, ref S[3343], ","), N.map, ref S[3344], Lib.g_Number);
Val x_772 = J.At(t320, 0d);
Val y_773 = J.At(t320, 1d);
Val z_774 = J.At(t320, 2d);
_ = J.M(J.Get(G_181, N.player, ref S[3345]), N.teleport, ref S[3346], (Val)new Three.Vector3(x_772, y_773, z_774));
}
if (J.T(J.M(params_147, N.get, ref S[3347], "yaw"))) { _ = J.Set(cam_191, N.yaw, ref S[3349], J.N(J.M(params_147, N.get, ref S[3348], "yaw")));
}
if (J.T(J.M(params_147, N.get, ref S[3350], "pitch"))) { _ = J.Set(cam_191, N.pitch, ref S[3352], J.N(J.M(params_147, N.get, ref S[3351], "pitch")));
}
_ = J.Set(J.Get(J.Get(J.Get(G_181, N.player, ref S[3356]), N.root, ref S[3357]), N.userData, ref S[3358]), N.global, ref S[3359], true);
_ = J.Set(J.Get(J.Get(J.Get(G_181, N.ferryStone, ref S[3363]), N.mesh, ref S[3364]), N.userData, ref S[3365]), N.global, ref S[3366], true);
_ = J.Set(J.Get(sky_172, N.userData, ref S[3368]), N.global, ref S[3369], true);
_ = J.Set(J.Get(cloudSea_173, N.userData, ref S[3371]), N.global, ref S[3372], true);
_ = J.Set(M_world.world_156, N.onGrass, ref S[3373], J.F1((_273, gm_775) => M_levels.placeNew_13(gm_775)));
_ = J.Set(G_181, N.needWorld, ref S[3374], needWorld_277_v);
_ = J.Set(G_181, N.region, ref S[3385], (J.T(out Val t325, M_world.regionAt_124(J.Xn(J.Get(J.Get(G_181, N.player, ref S[3375]), N.pos, ref S[3376]), ref S[3377]), J.Zn(J.Get(J.Get(G_181, N.player, ref S[3378]), N.pos, ref S[3379]), ref S[3380]), J.Y(J.Get(J.Get(G_181, N.player, ref S[3381]), N.pos, ref S[3382]), ref S[3383]))) ? t325 : J.Get(G_181, N.region, ref S[3384])));
{ Val lv_776 = M_levels.levelFor_14(J.Get(G_181, N.region, ref S[3386]));
Val w_777 = M_world.worldKey_159(lv_776);
_ = M_levels.showLevel_12(J.O(L50, scene_162, true), lv_776);
_ = (things_275 = (Val)J.A0().AddAll(J.Get(scene_162, N.children, ref S[3387])));
Val steps_778 = worldSteps_276(w_777);
double t_779 = Lib.Now();
{ double i_780 = 0d;
for (; (i_780 < J.Len(steps_778)); i_780++) { { _ = J.CS(J.GetK(J.Tmp(out Val t326, steps_778), i_780), t326);
if (((Lib.Now() - t_779) > 60d)) { _ = Lib.Await(step_725((0.78d + ((0.11d * (i_780 + 1d)) / J.Len(steps_778))), "Growing the grass…"));
_ = (t_779 = Lib.Now());
}
} } }
_ = J.M(built_273, N.add, ref S[3388], w_777);
_ = M_levels.showLevel_12(G_181, lv_776);
}
_ = updateCamera_194(0d, true);
_ = Lib.Await(step_725(0.89d, "Painting the world…"));
_ = Lib.Await(prepareShaders_272(J.F3((_274, k_781, n_782, all_783) => J.M(M_ui.ui_15, N.loadProgress, ref S[3389], (0.89d + (0.1d * J.N(k_781))), string.Concat("Painting the world… ", J.S(n_782), " of ", J.S(all_783))))));
_ = Lib.Await(step_725(1d, "Opening the gate…"));
_ = J.Set(G_181, N.mode, ref S[3390], "title");
_ = J.Set(G_181, N.ready, ref S[3391], true);
_ = J.Set(REPORT_278, N.done, ref S[3392], Lib.Round(Lib.Now()));
_ = report_279();
_ = J.M(M_ui.ui_15, N.titleReady, ref S[3393]);
_ = drawTitle_268();
_ = J.M(Lib.g_localStorage, N.removeItem, ref S[3394], BOOT_KEY_156);
if (J.T(crashed_157)) { _ = J.M(M_ui.ui_15, N.hint, ref S[3395], "The last visit did not finish loading, so picture quality is now Low. You can raise it in the pause menu.", 10d);
}
_ = M_input.initInput_5(canvas_160, J.F0((_275) => { if (J.Eq(J.Get(G_181, N.mode, ref S[3396]), (Val)("play"))) { _ = M_audio.initAudio_11();
}
return default(Val);
}));
if ((J.T(J.M(params_147, N.get, ref S[3397], "autostart")) || J.T(J.M(Lib.g_sessionStorage, N.getItem, ref S[3398], "wispwild-begin")))) { _ = J.M(Lib.g_sessionStorage, N.removeItem, ref S[3399], "wispwild-begin");
_ = startPlay_271();
}
last_734 = Lib.Now();
fpsT_735 = 0d;
frames_736 = 0d;
low_737 = 0d;
tick_738 = false;
steady_739 = false;
drawn_740 = 0d;
skip_741 = false;
if ((quality_158 == 0d)) { _ = J.Set(J.Get(renderer_161, N.shadowMap, ref S[3401]), N.autoUpdate, ref S[3402], false);
}
Val frame_742(Val now_784) { _ = Lib.requestAnimationFrame(J.F1((_, a0) => frame_742(a0)));
if ((steady_739 && ((J.N(now_784) - drawn_740) < 25d))) { return default(Val);
}
_ = (drawn_740 = J.N(now_784));
double raw_785 = ((J.N(now_784) - last_734) / 1000d);
_ = (last_734 = J.N(now_784));
if ((((J.Eq(J.Get(G_181, N.mode, ref S[3403]), (Val)("play")) && !J.T(J.Get(Lib.g_document, N.hidden, ref S[3404]))) && !J.T(J.Get(G_181, N.covered, ref S[3405]))) && !skip_741)) { Val P_789 = (J.NN(out Val t328, J.Get(REPORT_278, N.play, ref S[3406])) ? t328 : (Val)J.Set(REPORT_278, N.play, ref S[3407], J.O(L51, 0d, 0d, 0d, 0d, J.A(0d, 0d, 0d, 0d))));
_ = (J.N(J.Set(P_789, N.n, ref S[3409], J.N(J.Get(P_789, N.n, ref S[3408])) + 1d)) - 1d);
_ = J.Set(P_789, N.t, ref S[3411], J.Add(J.Get(P_789, N.t, ref S[3410]), (Val)(raw_785)));
if ((raw_785 > 0.1d)) { _ = (J.N(J.Set(P_789, N.@long, ref S[3413], J.Gn(P_789, N.@long, ref S[3412]) + 1d)) - 1d);
}
if (((raw_785 > J.Gn(P_789, N.worst, ref S[3415])) && (J.N(J.Get(P_789, N.n, ref S[3417])) > 30d))) { _ = J.Set(P_789, N.worst, ref S[3418], raw_785);
_ = J.Set(P_789, N.where, ref S[3420], J.Get(G_181, N.level, ref S[3419]));
}
_ = (J.N(J.SetK(J.Tmp(out Val t329, J.Get(P_789, N.hist, ref S[3421])), J.Tmp(out double t330, ((raw_785 < 0.02d) ? 0d : ((raw_785 < 0.036d) ? 1d : ((raw_785 < 0.06d) ? 2d : 3d)))), J.N(J.GetK(t329, t330)) + 1d)) - 1d);
if (((J.N(J.Get(P_789, N.n, ref S[3422])) % 300d) == 0d)) { _ = J.Set(P_789, N.sharp, ref S[3423], resScale_176);
_ = J.Set(P_789, N.steady, ref S[3424], steady_739);
_ = J.Set(P_789, N.level, ref S[3426], J.Get(G_181, N.level, ref S[3425]));
_ = report_279();
}
}
double dt_786 = Lib.Min(0.05d, Lib.Max(0.001d, raw_785));
if (!J.T(J.M(params_147, N.get, ref S[3427], "sim"))) { _ = M_input.pollInput_6();
_ = update_246(dt_786);
}
if (J.T(J.Get(G_181, N.covered, ref S[3428]))) { _ = (skip_741 = true);
return default(Val);
}
if (skip_741) { _ = (skip_741 = false);
_ = (fpsT_735 = (frames_736 = 0d));
return default(Val);
}
Val mv_787 = J.Get(G_181, N.mapView, ref S[3429]);
if (J.T(renderPass_177)) { _ = J.Set(renderPass_177, N.scene, ref S[3431], (J.T(mv_787) ? J.Get(mv_787, N.scene, ref S[3430]) : scene_162));
_ = J.Set(renderPass_177, N.camera, ref S[3433], (J.T(mv_787) ? J.Get(mv_787, N.camera, ref S[3432]) : camera_163));
_ = J.Set(finish_178, N.enabled, ref S[3434], !J.T(mv_787));
}
Val all_788 = J.Get(scene_162, N.children, ref S[3435]);
_ = J.Set(scene_162, N.children, ref S[3440], J.M(all_788, N.filter, ref S[3436], J.F1((_277, o_790) => (J.T(out Val t334, J.Get(o_790, N.visible, ref S[3437])) ? (Val)((double)(J.I(J.N(J.Get(J.Get(o_790, N.layers, ref S[3438]), N.mask, ref S[3439]))) & J.I(1d))) : t334))));
if ((quality_158 == 0d)) { _ = J.Set(J.Get(renderer_161, N.shadowMap, ref S[3442]), N.needsUpdate, ref S[3443], (tick_738 = !tick_738));
}
try { if (J.T(composer_174)) { _ = J.M(composer_174, N.render, ref S[3444]);
} else { _ = J.M(renderer_161, N.render, ref S[3445], (J.T(mv_787) ? J.Get(mv_787, N.scene, ref S[3446]) : scene_162), (J.T(mv_787) ? J.Get(mv_787, N.camera, ref S[3447]) : camera_163));
}
} finally { _ = J.Set(scene_162, N.children, ref S[3448], all_788);
}
frames_736++;
_ = (fpsT_735 += raw_785);
if ((fpsT_735 >= 1.5d)) { double fps_791 = (frames_736 / fpsT_735);
_ = J.Set(G_181, N.fps, ref S[3449], fps_791);
_ = (frames_736 = 0d);
_ = (fpsT_735 = 0d);
if ((!J.T(J.Get(Lib.g_document, N.hidden, ref S[3450])) && !J.T(J.M(params_147, N.get, ref S[3451], "nodyn")))) { double floor_792 = ((quality_158 == 0d) ? 0.6d : 0.55d);
if (((fps_791 < (steady_739 ? 27d : 42d)) && (resScale_176 > floor_792))) { if ((++low_737 >= 2d)) { _ = (resScale_176 = Lib.Max(floor_792, (resScale_176 - 0.15d)));
_ = resize_180();
_ = (low_737 = 0d);
}
} else if (((fps_791 < 54d) && !steady_739)) { if ((++low_737 >= 2d)) { _ = (steady_739 = true);
_ = (low_737 = 0d);
}
} else { _ = (low_737 = 0d);
}

}
}
return default(Val);
}
_ = Lib.requestAnimationFrame(J.F1((_, a0) => frame_742(a0)));
return default(Val);
});
}
}
