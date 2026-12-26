// Written by unity/tools/translate from src/main.js. Do not edit: change the browser game and run the tool again.
#pragma warning disable
using System;
using Unity.IL2CPP.CompilerServices;

namespace Wisp.Js {
[Il2CppSetOption(Option.NullChecks, false), Il2CppSetOption(Option.ArrayBoundsChecks, false)]
public static class M_main {
static readonly Site[] S = new Site[3505];
static readonly Lit L0 = new Lit(N.length);
static readonly Lit L1 = new Lit(N.canvas, N.antialias, N.powerPreference);
static readonly Lit L2 = new Lit(N.left, N.right, N.top, N.bottom, N.near, N.far);
static readonly Lit L3 = new Lit(N.value);
static readonly Lit L4 = new Lit(N.quality, N.farTurn, N.scene, N.camera, N.time, N.platforms, N.player, N.MAIN_Y, N.MIST_Y, N.dark, N.darkT, N.region, N.mode, N.cut, N.ferry, N.warm, N.shakeAmt, N.state, N.shake, N.addMotes, N.banner, N.hearts, N.heartsFrom, N.heartsSun, N.heartsAll, N.awakeAt, N.inLight, N.lightPushAt, N.hintOnce, N.onArenaLamp, N.onHushWakes, N.onHushRises, N.onHushDefeated, N.onLamp, N.onSpring, N.onBrazier, N.onSpark, N.spinWindmill);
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
static readonly Lit L24 = new Lit(N.s1937_, N.s1938_, N.s1939_, N.s1940_);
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
public static Val camNear_194;
public static Val SPAWN_196;
public static Val WISP_BLURB_199;
public static Val UPGRADES_202;
public static Val WORLD_HEARTS_206;
public static Val SPARK_REWARDS_210;
public static Val WAVE_214;
public static Val CACHE_NOTES_218;
public static Val cA_228;
public static Val cB_229;
public static Val PKEYS_230;
public static Val PAL_231;
public static Val SEA_232;
public static Val shA_233;
public static Val shB_234;
public static Val shRA_235;
public static Val shRB_236;
public static bool palInit_237;
public static double fogK_238;
public static Val WX_240;
public static Val wv_241;
public static Val wp_242;
public static double wxAcc_243;
public static double boltT_244;
public static Val HOME_ORRIN_253;
public static Val TITLE_260;
public static Val ASK_265;
public static Val built_275;
public static Val begun_276;
public static Val things_277;
public static Val REPORT_280;
static Arr kept115;
static Arr kept116;
static Arr kept117;
static Arr kept118;
static Arr kept119;
static Val readSlot_152_c; public static Val readSlot_152_v { get { if (!J.NN(readSlot_152_c)) readSlot_152_c = J.F1((_, a0) => readSlot_152(a0)); return readSlot_152_c; } }
static Val resize_180_c; public static Val resize_180_v { get { if (!J.NN(resize_180_c)) resize_180_c = J.F0((_) => resize_180()); return resize_180_c; } }
static Val openShop_204_c; public static Val openShop_204_v { get { if (!J.NN(openShop_204_c)) openShop_204_c = J.F0((_) => openShop_204()); return openShop_204_c; } }
static Val relight_211_c; public static Val relight_211_v { get { if (!J.NN(relight_211_c)) relight_211_c = J.F0((_) => relight_211()); return relight_211_c; } }
static Val roadOpen_217_c; public static Val roadOpen_217_v { get { if (!J.NN(roadOpen_217_c)) roadOpen_217_c = J.F1((_, a0) => roadOpen_217(a0)); return roadOpen_217_c; } }
static Val sunEnding_251_c; public static Val sunEnding_251_v { get { if (!J.NN(sunEnding_251_c)) sunEnding_251_c = J.F0((_) => sunEnding_251()); return sunEnding_251_c; } }
static Val celebrate_252_c; public static Val celebrate_252_v { get { if (!J.NN(celebrate_252_c)) celebrate_252_c = J.F3((_, a0, a1, a2) => celebrate_252(a0, a1, a2)); return celebrate_252_c; } }
static Val journeyPage_257_c; public static Val journeyPage_257_v { get { if (!J.NN(journeyPage_257_c)) journeyPage_257_c = J.F0((_) => journeyPage_257()); return journeyPage_257_c; } }
static Val optionsMenu_258_c; public static Val optionsMenu_258_v { get { if (!J.NN(optionsMenu_258_c)) optionsMenu_258_c = J.F0((_) => optionsMenu_258()); return optionsMenu_258_c; } }
static Val slotItem_267_c; public static Val slotItem_267_v { get { if (!J.NN(slotItem_267_c)) slotItem_267_c = J.F1((_, a0) => slotItem_267(a0)); return slotItem_267_c; } }
static Val titleBack_269_c; public static Val titleBack_269_v { get { if (!J.NN(titleBack_269_c)) titleBack_269_c = J.F0((_) => titleBack_269()); return titleBack_269_c; } }
static Val pickTitle_271_c; public static Val pickTitle_271_v { get { if (!J.NN(pickTitle_271_c)) pickTitle_271_c = J.F2((_, a0, a1) => pickTitle_271(a0, a1)); return pickTitle_271_c; } }
static Val startPlay_273_c; public static Val startPlay_273_v { get { if (!J.NN(startPlay_273_c)) startPlay_273_c = J.F0((_) => startPlay_273()); return startPlay_273_c; } }
static Val needWorld_279_c; public static Val needWorld_279_v { get { if (!J.NN(needWorld_279_c)) needWorld_279_c = J.F1((_, a0) => needWorld_279(a0)); return needWorld_279_c; } }
internal static bool begun;
// As before the first start: nothing of the last one is held on to.
public static void Again() { begun = false; params_147 = default(Val); QUALITY_KEY_148 = default(string); SLOT_KEY_149 = default(string); SLOTS_150 = default(double); slotNums_153 = default(Val); slot_154 = default(Val); SAVE_KEY_155 = default(string); BOOT_KEY_156 = default(string); crashed_157 = default(Val); quality_158 = default(double); QNAMES_159 = default(Val); canvas_160 = default(Val); renderer_161 = default(Val); scene_162 = default(Val); camera_163 = default(Val); sunDir_164 = default(Val); hemi_165 = default(Val); sun_166 = default(Val); shR_167 = default(Val); shU_168 = default(Val); SH_169 = default(Val); skyWarm_170 = default(Val); skyDim_171 = default(Val); sky_172 = default(Val); cloudSea_173 = default(Val); composer_174 = default(Val); bloom_175 = default(Val); resScale_176 = default(double); renderPass_177 = default(Val); finish_178 = default(Val); G_181 = default(Val); ISLE_182 = default(Val); ORDER_183 = default(Val); saveT_187 = default(double); cam_191 = default(Val); camPos_192 = default(Val); CAM_MIN_193 = default(double); camNear_194 = default(Val); SPAWN_196 = default(Val); WISP_BLURB_199 = default(Val); UPGRADES_202 = default(Val); WORLD_HEARTS_206 = default(Val); SPARK_REWARDS_210 = default(Val); WAVE_214 = default(Val); CACHE_NOTES_218 = default(Val); cA_228 = default(Val); cB_229 = default(Val); PKEYS_230 = default(Val); PAL_231 = default(Val); SEA_232 = default(Val); shA_233 = default(Val); shB_234 = default(Val); shRA_235 = default(Val); shRB_236 = default(Val); palInit_237 = default(bool); fogK_238 = default(double); WX_240 = default(Val); wv_241 = default(Val); wp_242 = default(Val); wxAcc_243 = default(double); boltT_244 = default(double); HOME_ORRIN_253 = default(Val); TITLE_260 = default(Val); ASK_265 = default(Val); built_275 = default(Val); begun_276 = default(Val); things_277 = default(Val); REPORT_280 = default(Val); }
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
slotNums_153 = Lib.Array_from(J.O(L0, SLOTS_150), J.F2((_1, __289, i_290) => J.Add(i_290, (Val)(1d))));
slot_154 = (Val)(Lib.Min(SLOTS_150, Lib.Max(1d, (J.T(out double t1, Lib.parseInt(J.M(Lib.g_localStorage, N.getItem, ref S[1], SLOT_KEY_149), 10d)) ? t1 : 1d))));
if ((!J.T(J.M(Lib.g_sessionStorage, N.getItem, ref S[2], "wispwild-begin")) && !J.T(readSlot_152(slot_154)))) { _ = (slot_154 = (J.T(out Val t2, J.M(slotNums_153, N.find, ref S[3], readSlot_152_v)) ? t2 : slot_154));
}
SAVE_KEY_155 = slotKey_151(slot_154);
BOOT_KEY_156 = "wispwild-booting";
crashed_157 = (J.T(out Val t3, (J.T(out Val t4, (Val)(!J.T(J.M(params_147, N.get, ref S[4], "q")))) ? J.M(Lib.g_localStorage, N.getItem, ref S[5], BOOT_KEY_156) : t4)) ? (Val)(!J.Eq((J.NN(out Val t5, J.M(Lib.g_localStorage, N.getItem, ref S[6], QUALITY_KEY_148)) ? t5 : (Val)("1")), (Val)("0"))) : t3);
if (J.T(crashed_157)) { _ = J.M(Lib.g_localStorage, N.setItem, ref S[7], QUALITY_KEY_148, "0");
}
try { _ = J.M(Lib.g_localStorage, N.setItem, ref S[8], BOOT_KEY_156, "1");
} catch (System.Exception e6) { Val e_291 = J.Caught(e6);
}
quality_158 = Lib.Min(2d, Lib.Max(0d, Lib.parseInt((J.NN(out Val t7, (J.NN(out Val t8, J.M(params_147, N.get, ref S[9], "q")) ? t8 : J.M(Lib.g_localStorage, N.getItem, ref S[10], QUALITY_KEY_148))) ? t7 : (Val)("1")), 10d)));
_ = J.Set(M_shaders.DETAIL_8, N.on, ref S[11], (quality_158 > 0d));
QNAMES_159 = J.A("Low", "Medium", "High");
canvas_160 = J.M(Lib.g_document, N.getElementById, ref S[12], "game");
renderer_161 = (Val)new Three.WebGLRenderer(J.O(L1, canvas_160, (quality_158 > 0d), "high-performance"));
_ = J.Set(J.Get(renderer_161, N.shadowMap, ref S[14]), N.enabled, ref S[15], true);
_ = J.Set(J.Get(renderer_161, N.shadowMap, ref S[17]), N.type, ref S[18], ((quality_158 > 0d) ? Three.PCFSoftShadowMap : Three.PCFShadowMap));
if ((quality_158 == 0d)) { Val C_292 = Three.ShaderChunk;
double a_293 = J.N(J.M(J.Get(C_292, N.shadowmap_pars_fragment, ref S[19]), N.indexOf, ref S[20], "#if defined( SHADOWMAP_TYPE_PCF )"));
double b_294 = J.N(J.M(J.Get(C_292, N.shadowmap_pars_fragment, ref S[21]), N.indexOf, ref S[22], "#elif defined( SHADOWMAP_TYPE_PCF_SOFT )"));
if (((a_293 > 0d) && (b_294 > a_293))) { _ = J.Set(C_292, N.shadowmap_pars_fragment, ref S[27], ((J.S(J.M(J.Get(C_292, N.shadowmap_pars_fragment, ref S[23]), N.slice, ref S[24], 0d, a_293)) + "#if defined( SHADOWMAP_TYPE_PCF )\n    vec2 tx = shadowRadius * 0.75 / shadowMapSize; vec2 q = shadowCoord.xy; float z = shadowCoord.z;\n    shadow = ( texture2DCompare( shadowMap, q, z ) * 2.0 + texture2DCompare( shadowMap, q + vec2( tx.x, tx.y * 0.4 ), z ) + texture2DCompare( shadowMap, q + vec2( -tx.x * 0.4, tx.y ), z )\n      + texture2DCompare( shadowMap, q - vec2( tx.x, tx.y * 0.4 ), z ) + texture2DCompare( shadowMap, q + vec2( tx.x * 0.4, -tx.y ), z ) ) / 6.0;\n  ") + J.S(J.M(J.Get(C_292, N.shadowmap_pars_fragment, ref S[25]), N.slice, ref S[26], b_294))));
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
G_181 = J.O(L4, quality_158, 0d, scene_162, camera_163, 0d, J.A(), Val.Null, 2d, 4d, 0d, 0d, "home", "loading", Val.Null, Val.Null, 0d, 0d, freshState_186(), J.F1((self2, a_299) => { _ = J.Set(self2, N.shakeAmt, ref S[72], Lib.Max(J.Gn(self2, N.shakeAmt, ref S[71]), J.N(a_299)));
return default(Val);
}), J.F1((self3, n_300) => { _ = (n_300 = (Val)(Lib.Round((J.N(n_300) * (J.T(out double t17, J.Gn(self3, N.moteMul, ref S[73])) ? t17 : 1d)))));
_ = J.Set(J.Tmp(out Val t18, J.Get(self3, N.state, ref S[74])), N.motes, ref S[76], J.Add(J.Get(t18, N.motes, ref S[75]), n_300));
{ double i_301 = 0d;
for (; (i_301 < J.N(n_300)); i_301++) { { _ = M_audio.sfx_20((Val)("mote"), 1d);
} } }
_ = J.M(M_ui.ui_15, N.motes, ref S[77], J.Get(J.Get(self3, N.state, ref S[78]), N.motes, ref S[79]));
_ = queueSave_188();
return default(Val);
}), J.F3((self4, a_302, b_303, c_304) => { _ = J.M(M_ui.ui_15, N.banner, ref S[80], a_302, b_303, c_304);
return default(Val);
}), J.F0((self5) => { if ((!J.Eq(J.Get(self5, N.heartsFrom, ref S[81]), J.Get(self5, N.heartOf, ref S[82])) || !J.Eq(J.Get(self5, N.heartsSun, ref S[83]), J.Get(self5, N.sun, ref S[84])))) { _ = J.Set(self5, N.heartsFrom, ref S[86], J.Get(self5, N.heartOf, ref S[85]));
_ = J.Set(self5, N.heartsSun, ref S[88], J.Get(self5, N.sun, ref S[87]));
_ = J.Set(self5, N.heartsAll, ref S[95], J.M(J.M(ORDER_183, N.map, ref S[89], J.F1((_6, id_305) => J.GetK(J.Get(self5, N.heartOf, ref S[90]), id_305))), N.concat, ref S[91], (J.T(J.Get(self5, N.sun, ref S[92])) ? J.A(J.Get(J.Get(self5, N.sun, ref S[93]), N.heart, ref S[94])) : J.A())));
}
return J.Get(self5, N.heartsAll, ref S[96]);
}), Val.Null, Val.Null, Val.Null, J.F2((self7, x_306, z_307) => { Val all_308 = J.M(self7, N.hearts, ref S[97]);
{ double i_309 = 0d;
for (; (i_309 < J.Len(all_308)); i_309++) { { Val h_310 = J.At(all_308, i_309);
if (((J.N(J.Get(h_310, N.wave, ref S[99])) > 0d) && (Lib.Hypot((J.N(x_306) - J.Xn(J.Get(h_310, N.pos, ref S[105]), ref S[106])), (J.N(z_307) - J.Zn(J.Get(h_310, N.pos, ref S[107]), ref S[108]))) < J.N(J.Get(h_310, N.wave, ref S[109]))))) { return (Val)(true);
}
} } }
return (Val)(false);
}), J.F3((self8, x_311, z_312, p8_2) => { Val margin_313 = J.Def(p8_2) ? p8_2 : (Val)(0d);
if (J.T(J.M(self8, N.awakeAt, ref S[110], x_311, z_312))) { return (Val)(true);
}
{ Arr t19 = J.It(J.Get(self8, N.allLamps, ref S[111])); for (int it19 = 0; it19 < t19.n; it19++) { Val b_314 = t19.a[it19];
{ if ((J.T(J.Get(b_314, N.lit, ref S[112])) && (Lib.Hypot((J.N(x_311) - J.Xn(J.Get(b_314, N.pos, ref S[118]), ref S[119])), (J.N(z_312) - J.Zn(J.Get(b_314, N.pos, ref S[120]), ref S[121]))) < ((J.N(J.Get(b_314, N.radius, ref S[122])) - 2d) - J.N(margin_313))))) { return (Val)(true);
}
} } }
return (Val)(false);
}), J.F2((self9, x_315, z_316) => { { Arr t20 = J.It(J.Get(self9, N.allLamps, ref S[123])); for (int it20 = 0; it20 < t20.n; it20++) { Val b_317 = t20.a[it20];
{ if (!J.T(J.Get(b_317, N.lit, ref S[124]))) { continue;
}
double dx_318 = (J.N(x_315) - J.Xn(J.Get(b_317, N.pos, ref S[125]), ref S[126]));
double dz_319 = (J.N(z_316) - J.Zn(J.Get(b_317, N.pos, ref S[127]), ref S[128]));
double d_320 = Lib.Hypot(dx_318, dz_319);
if ((d_320 < (J.N(J.Get(b_317, N.radius, ref S[130])) - 2d))) { return J.O(L5, (dx_318 / (J.T(out double t21, d_320) ? t21 : 1d)), (dz_319 / (J.T(out double t22, d_320) ? t22 : 1d)));
}
} } }
return Val.Null;
}), J.F3((self10, key_321, text_322, p10_2) => { Val secs_323 = J.Def(p10_2) ? p10_2 : (Val)(8d);
if (J.T(J.GetK(J.Get(J.Get(self10, N.state, ref S[131]), N.seen, ref S[132]), key_321))) { return default(Val);
}
_ = J.SetK(J.Get(J.Get(self10, N.state, ref S[135]), N.seen, ref S[136]), key_321, 1d);
_ = J.M(M_ui.ui_15, N.hint, ref S[137], text_322, secs_323);
return default(Val);
}), J.F0((self11) => { _ = M_input.rumble_8(0.5d, 0.5d, 200d);
double n_324 = J.Len(J.M(J.Get(self11, N.arenaLamps, ref S[138]), N.filter, ref S[139], J.F1((_12, l_325) => J.Get(l_325, N.lit, ref S[140]))));
if ((n_324 < 4d)) { _ = J.M(M_ui.ui_15, N.objective, ref S[141], string.Concat("Light the four lamps around the Hush &nbsp; ", J.S(n_324), " / 4"), 6d);
}
return default(Val);
}), J.F0((self13) => { _ = J.M(M_ui.ui_15, N.banner, ref S[142], "the last dark", "The Hush", "Fire for the braziers, water for the springs");
_ = J.M(M_ui.ui_15, N.objective, ref S[143], "Light the four lamps around the Hush &nbsp; 0 / 4", 10d);
_ = M_audio.sfx_20((Val)("terra"), 1d);
_ = J.M(self13, N.shake, ref S[144], 0.6d);
return default(Val);
}), J.F1((self14, h_326) => { _ = J.M(M_ui.ui_15, N.hint, ref S[145], "The Hush rises and snuffs the lamps. Light them again.", 6d);
_ = J.M(self14, N.shake, ref S[146], 0.6d);
_ = M_input.rumble_8(1d, 0.6d, 400d);
Val adds_327 = J.M(J.A(J.A(7d, 6d), J.A((-7d), (-6d))), N.map, ref S[147], J.F1((_15, p15_0) => { Val x_328 = J.At(p15_0, 0d);
Val z_329 = J.At(p15_0, 1d);
return J.New((Val)M_entities.Gloomling_70, M_world.P_134((Val)("arena"), J.N(x_328), J.N(z_329), 0d), scene_162, "hush"); }));
if ((J.Gn(h_326, N.cycle, ref S[149]) >= 2d)) { _ = J.M(adds_327, N.push, ref S[150], J.New((Val)M_entities.Gloomwing_78, M_world.P_134((Val)("arena"), 0d, (-8d), 0d), scene_162, "hush"));
}
{ Arr t24 = J.It(adds_327); for (int it24 = 0; it24 < t24.n; it24++) { Val a_330 = t24.a[it24];
{ _ = J.Set(a_330, N.add, ref S[151], true);
_ = J.Set(a_330, N.reward, ref S[152], 2d);
_ = J.M(J.Get(self14, N.gloomlings, ref S[153]), N.push, ref S[154], a_330);
_ = M_fx.burst_22(J.M(J.M(J.Get(a_330, N.pos, ref S[155]), N.clone, ref S[156]), N.setY, ref S[157], (J.Yn(J.Get(a_330, N.pos, ref S[158]), ref S[159]) + 1d)), J.O(L6, 16d, 6967216d, 4d, 0.6d, 0.5d));
} } }
return default(Val);
}), J.F1((self16, h_331) => { _ = J.M(h_331, N.clear, ref S[160]);
_ = J.Set(J.Get(h_331, N.obj, ref S[162]), N.visible, ref S[163], false);
_ = M_audio.sfx_20((Val)("heart"), 1d);
_ = M_input.rumble_8(1d, 1d, 900d);
_ = J.M(self16, N.shake, ref S[164], 1d);
_ = J.M(M_ui.ui_15, N.flash, ref S[165], 0.9d, "#fff3d0");
_ = M_fx.burst_22(J.Get(h_331, N.pos, ref S[166]), J.O(L6, 200d, 16765562d, 18d, 2d, 0.9d));
_ = M_fx.burst_22(J.Get(h_331, N.pos, ref S[167]), J.O(L6, 80d, 9067760d, 9d, 1.2d, 0.7d));
{ Arr t26 = J.It(J.Get(self16, N.gloomlings, ref S[168])); for (int it26 = 0; it26 < t26.n; it26++) { Val g_332 = t26.a[it26];
{ if ((J.T(J.Get(g_332, N.add, ref S[169])) && !J.T(J.Get(g_332, N.dead, ref S[170])))) { _ = J.M(g_332, N.die, ref S[171], self16, true);
}
} } }
{ Arr t27 = J.It(J.Get(self16, N.arenaLamps, ref S[172])); for (int it27 = 0; it27 < t27.n; it27++) { Val l_333 = t27.a[it27];
{ if (J.T(J.Get(l_333, N.light, ref S[173]))) { _ = J.M(l_333, N.light, ref S[174], self16, true);
} else { _ = J.M(l_333, N.wake, ref S[175], self16, true);
}
} } }
_ = J.M(J.Get(self16, N.heart3, ref S[176]), N.setProgress, ref S[177], 3d);
_ = J.Set(self16, N.dawnT, ref S[178], 1.6d);
return default(Val);
}), J.F1((self17, l_334) => { if (J.T(J.Get(l_334, N.arena, ref S[179]))) { return J.M(self17, N.onArenaLamp, ref S[180]);
}
Val I_335 = J.GetK(ISLE_182, J.Get(l_334, N.isle, ref S[181]));
Val arr_336 = J.GetK(J.Get(self17, N.state, ref S[182]), J.Get(I_335, N.lampKey, ref S[183]));
_ = J.SetK(arr_336, J.Get(l_334, N.id, ref S[184]), 1d);
Val n_337 = J.M(arr_336, N.reduce, ref S[185], J.F2((_18, a_338, c_339) => J.Add(a_338, c_339)), 0d);
_ = J.M(J.GetK(J.Get(self17, N.heartOf, ref S[186]), J.Get(l_334, N.isle, ref S[187])), N.setProgress, ref S[188], n_337);
_ = M_input.rumble_8(0.6d, 0.6d, 300d);
if ((J.N(n_337) < 3d)) { _ = J.M(M_ui.ui_15, N.banner, ref S[189], J.Get(I_335, N.one, ref S[190]), string.Concat(J.S(n_337), " of 3"), J.Get(I_335, N.sub, ref S[191]));
_ = J.M(M_ui.ui_15, N.objective, ref S[192], string.Concat(J.S(J.Get(I_335, N.goal, ref S[193])), " &nbsp; ", J.S(n_337), " / 3"), 9d);
} else { _ = J.M(M_ui.ui_15, N.banner, ref S[194], J.At(J.Get(I_335, N.all, ref S[195]), 0d), J.At(J.Get(I_335, N.all, ref S[196]), 1d), J.At(J.Get(I_335, N.all, ref S[197]), 2d));
_ = J.M(M_ui.ui_15, N.objective, ref S[198], J.Get(I_335, N.wake, ref S[199]), 14d);
if (J.Eq(J.Get(l_334, N.isle, ref S[200]), (Val)("mist"))) { _ = J.Set(M_world.LAKE_85, N.level, ref S[202], Lib.Max(J.N(J.Get(M_world.LAKE_85, N.level, ref S[201])), (-8.6d)));
_ = M_audio.sfx_20((Val)("heart"), 1d);
}
}
if ((J.Eq(J.Get(l_334, N.isle, ref S[203]), (Val)("main")) && J.Eq(n_337, (Val)(1d)))) { _ = J.M(self17, N.hintOnce, ref S[204], "gloom", "Gloomlings cannot stand the light. Step into the colour and they back away.", 9d);
}
_ = save_189();
return default(Val);
}), J.F1((self19, sp_340) => { _ = J.M(self19, N.onLamp, ref S[205], sp_340);
return default(Val);
}), J.F1((self20, b_341) => { _ = J.M(self20, N.onLamp, ref S[206], b_341);
return default(Val);
}), J.F1((self21, sp_342) => { Val s_343 = J.Get(self21, N.state, ref S[207]);
_ = J.SetK(J.Get(s_343, N.sparks, ref S[210]), J.Get(sp_342, N.id, ref S[209]), 1d);
_ = J.M(sp_342, N.take, ref S[211]);
_ = M_audio.sfx_20((Val)("spark"), 1d);
_ = M_input.rumble_8(0.3d, 0.6d, 200d);
_ = M_fx.burst_22(J.Get(sp_342, N.pos, ref S[212]), J.O(L6, 40d, 16763110d, 6d, 1d, 0.45d));
double n_344 = J.KeyN(J.Get(s_343, N.sparks, ref S[213]));
_ = J.M(M_ui.ui_15, N.sparks, ref S[214], n_344, J.Len(J.Get(self21, N.sparks, ref S[215])));
_ = J.M(M_ui.ui_15, N.hint, ref S[216], ((n_344 == 1d) ? string.Concat("A lost sparkling! There are ", J.S(J.Len(J.Get(self21, N.sparks, ref S[217]))), " hidden across the isles, in places that take a spell or two to reach. Sable will want to hear about them.") : string.Concat("Sparkling found &nbsp; ", J.S(n_344), " / ", J.S(J.Len(J.Get(self21, N.sparks, ref S[218]))))), ((n_344 == 1d) ? 10d : 4d));
_ = save_189();
return default(Val);
}), J.F0((self22) => { _ = J.Set(self22, N.millSpin, ref S[219], 14d);
if (!J.T(J.Get(J.Get(J.Get(self22, N.state, ref S[220]), N.seen, ref S[221]), N.mill, ref S[222]))) { _ = J.Set(J.Get(J.Get(self22, N.state, ref S[225]), N.seen, ref S[226]), N.mill, ref S[227], 1d);
_ = M_audio.sfx_20((Val)("windmill"), 1d);
Val p_345 = J.Get(J.Get(M_world.world_156, N.windmill, ref S[228]), N.position, ref S[229]);
{ double i_346 = 0d;
for (; (i_346 < 10d); i_346++) { { _ = J.M(J.Get(self22, N.motes, ref S[230]), N.add, ref S[231], (Val)new Three.Vector3((J.Xn(p_345, ref S[232]) + ((Lib.Random() - 0.5d) * 7d)), ((J.Yn(p_345, ref S[233]) + 7d) + (Lib.Random() * 3d)), ((J.Zn(p_345, ref S[234]) + 4d) + ((Lib.Random() - 0.5d) * 5d))), false);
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
_ = J.Set(Lib.g_window, N.__sim, ref S[254], J.F2((_24, n_351, p24_1) => { Val inp_352 = J.Def(p24_1) ? p24_1 : (Val)J.O0();
{ double i_353 = 0d;
for (; (i_353 < J.N(n_351)); i_353++) { { _ = Lib.Object_assign(M_input.input_9, J.O(L11, 0d, 0d, 0d, 0d), (J.T(out Val t33, J.Get(inp_352, N.axes, ref S[243])) ? t33 : (Val)J.O0()));
{ Arr t34 = (kept115 ??= J.It(J.A("jump", "dodge", "spell1", "spell2", "combo", "swap1", "swap2", "pause", "interact", "up", "down", "confirm", "back", "map", "call", "run"))); for (int it34 = 0; it34 < t34.n; it34++) { Val a_354 = t34.a[it34];
{ _ = J.SetK(J.Get(M_input.input_9, N.held, ref S[248]), a_354, !!(J.T(J.Get(inp_352, N.held, ref S[245])) && J.T(J.M(J.Get(inp_352, N.held, ref S[246]), N.includes, ref S[247], a_354))));
_ = J.SetK(J.Get(M_input.input_9, N.pressed, ref S[253]), a_354, ((i_353 == 0d) && !!(J.T(J.Get(inp_352, N.press, ref S[250])) && J.T(J.M(J.Get(inp_352, N.press, ref S[251]), N.includes, ref S[252], a_354)))));
} } }
_ = update_247((1d / 60d));
} } }
return default(Val);
}));
saveT_187 = 0d;
_ = J.Set(G_181, N.snapCamera, ref S[255], J.F0((_25) => updateCamera_195(0d, true)));
cam_191 = J.Set(Lib.g_window, N.__cam, ref S[256], J.O(L12, 0d, 0.29d, 8d, (Val)new Three.Vector3(), 0d, 8d));
camPos_192 = (Val)new Three.Vector3();
CAM_MIN_193 = 5d;
_ = J.Set(G_181, N.cam, ref S[257], cam_191);
camNear_194 = J.A();
SPAWN_196 = J.O(L13, J.F0((_26) => M_world.P_134((Val)("gliss"), 0d, 40d, 0d)), J.F0((_27) => M_world.P_134((Val)("mum"), 0d, 38d, 0d)), J.F0((_28) => M_world.P_134((Val)("span"), 0d, 38d, 0d)), J.F0((_29) => M_world.P_134((Val)("sway"), 0d, 38d, 0d)), J.F0((_30) => M_world.P_134((Val)("slip"), 0d, 38d, 0d)), J.F0((_31) => M_world.P_134((Val)("lode"), 0d, 38d, 0d)), J.F0((_32) => M_world.P_134((Val)("trun"), 0d, 38d, 0d)), J.F0((_33) => M_world.P_134((Val)("wool"), 0d, 38d, 0d)), J.F0((_34) => M_world.P_134((Val)("weir"), 0d, 38d, 0d)), J.F0((_35) => M_world.P_134((Val)("tind"), 0d, 38d, 0d)), J.F0((_36) => M_world.P_134((Val)("year"), 0d, 38d, 0d)), J.F0((_37) => M_world.P_134((Val)("ring"), 0d, 38d, 0d)), J.F0((_38) => M_world.P_134((Val)("roll"), 0d, 38d, 0d)), J.F0((_39) => M_world.P_134((Val)("tee"), 0d, 38d, 0d)), J.F0((_40) => M_world.P_134((Val)("bub"), 0d, 38d, 0d)), J.F0((_41) => M_world.P_134((Val)("cap"), 0d, 38d, 0d)), J.F0((_42) => M_world.P_134((Val)("echo"), 0d, 38d, 0d)), J.F0((_43) => M_world.P_134((Val)("prism"), 0d, 38d, 0d)), J.F0((_44) => M_world.P_134((Val)("storm"), 0d, 38d, 0d)), J.F0((_45) => M_world.P_134((Val)("spire"), 0d, 7d, 0d)), J.F0((_46) => M_world.P_134((Val)("dune"), 0d, 38d, 0d)), J.F0((_47) => M_world.P_134((Val)("moon"), 0d, 22d, 0d)), J.F0((_48) => M_world.P_134((Val)("bloom"), 0d, 38d, 0d)), J.F0((_49) => M_world.P_134((Val)("sun"), 0d, 40d, 0d)), J.F0((_50) => M_world.P_134((Val)("home"), 3d, 8d, 0d)), J.F0((_51) => M_world.P_134((Val)("main"), 0d, 47d, 0d)), J.F0((_52) => M_world.P_134((Val)("mist"), (-38d), 0d, 0d)), J.F0((_53) => M_world.P_134((Val)("hush"), (-28d), 0d, 0d)), J.F0((_54) => M_world.P_134((Val)("arena"), 0d, 13d, 0d)), J.F0((_55) => M_world.P_134((Val)("gale"), 34d, 0d, 0d)), J.F0((_56) => M_world.P_134((Val)("dusk"), 0d, (-35d), 0d)), J.F0((_57) => M_world.P_134((Val)("cinder"), 0d, 36d, 0d)), J.F0((_58) => M_world.P_134((Val)("cspout"), 27d, 0d, 0d)), J.F0((_59) => M_world.P_134((Val)("craft"), (-38d), 0d, 0d)), J.F0((_60) => M_world.P_134((Val)("chollow"), 0d, 34d, 0d)), J.F0((_61) => M_world.P_134((Val)("rime"), 3d, 36d, 0d)), J.F0((_62) => M_world.P_134((Val)("clock"), 3d, 33d, 0d)), J.F0((_63) => M_world.P_134((Val)("tide"), 3d, 38d, 0d)));
WISP_BLURB_199 = J.O(L14, J.A("Ember", "<span class=\"btn x\">X</span> throws fire. It lights, and it burns.", "Ember will light braziers and burn thorns. Cross the bridge to Emberfall."), J.A("Gale", "Hold <span class=\"btn a\">A</span> in the air to glide. Its spell is a gust of wind.", "Hold <span class=\"btn a\">A</span> in the air to glide. A gust in mid-air lifts you once. <span class=\"btn\">RT</span> joins your two wisps into one bigger spell."), J.A("Tide", "Throws water. It wakes springs, grows seeds and puts out fire.", "Water the brown seed pods and see what grows. Tide pairs with every other wisp: try Geyser, Frostpath and Bloom on <span class=\"btn\">RT</span>."), J.A("Terra", "Raises a pillar of stone under your feet, or under your foes.", "Stand still and cast Terra to ride a pillar up. <span class=\"btn\">LB</span> <span class=\"btn\">RB</span> change which wisps are ready. Every pair makes a different <span class=\"btn\">RT</span> spell."));
UPGRADES_202 = J.A(J.O(L15, "magnet", "Mote lure", "motes fly to you from further away", 20d), J.O(L15, "light", "Brighter wisps", "your circle of colour grows", 30d), J.O(L15, "swift", "Quick hands", "spells are ready again sooner", 40d), J.O(L15, "heart", "Stout heart", "one more heart", 50d), J.O(L15, "feather", "Feather step", "jump a second time in mid-air", 60d));
_ = J.Set(G_181, N.applyUpgrades, ref S[258], J.F0((_64) => applyUpgrades_203()));
_ = J.Set(G_181, N.openShop, ref S[259], J.F0((_65) => openShop_204()));
WORLD_HEARTS_206 = J.A("heart", "heart2", "heart4", "heart5", "heart3", "heart6", "heart7", "heart8", "heart9", "heart10", "heart11", "heart12");
SPARK_REWARDS_210 = J.A(J.A(8d, "Eight of the little ones, home safe! Listen to them chatter.", "Stout heart: one more heart", J.F1((_66, s_421) => { _ = J.Set(s_421, N.maxHp, ref S[261], (J.Gn(s_421, N.maxHp, ref S[260]) + 1d));
_ = J.Set(J.Get(G_181, N.player, ref S[264]), N.maxHp, ref S[265], J.Get(s_421, N.maxHp, ref S[263]));
_ = J.Set(J.Get(G_181, N.player, ref S[268]), N.hp, ref S[269], J.Get(s_421, N.maxHp, ref S[267]));
return default(Val);
})), J.A(18d, "Eighteen sparklings. The lantern room is full of them.", "Kindled bond: combined spells are ready much sooner", J.F1((_67, s_422) => { _ = J.Set(J.Get(s_422, N.up, ref S[271]), N.bond, ref S[272], 1d);
return default(Val);
})), J.A(30d, "Thirty! They have started following Pip around.", "Stout heart: one more heart", J.F1((_68, s_423) => { _ = J.Set(s_423, N.maxHp, ref S[274], (J.Gn(s_423, N.maxHp, ref S[273]) + 1d));
_ = J.Set(J.Get(G_181, N.player, ref S[277]), N.maxHp, ref S[278], J.Get(s_423, N.maxHp, ref S[276]));
_ = J.Set(J.Get(G_181, N.player, ref S[281]), N.hp, ref S[282], J.Get(s_423, N.maxHp, ref S[280]));
return default(Val);
})), J.A(46d, "Every one of them. Every single lost sparkling, home.", "Lightbringer: a hundred motes, and their thanks", J.F1((_69, s_424) => { _ = J.Set(s_424, N.motes, ref S[284], J.Add(J.Get(s_424, N.motes, ref S[283]), (Val)(100d)));
_ = J.M(M_ui.ui_15, N.motes, ref S[285], J.Get(s_424, N.motes, ref S[286]));
return default(Val);
})));
WAVE_214 = Lib.Object_fromEntries(J.M(Lib.Object_entries(ISLE_182), N.map, ref S[287], J.F1((_70, p70_0) => { Val k_428 = J.At(p70_0, 0d);
Val v_429 = J.At(p70_0, 1d);
return J.A(k_428, J.Get(v_429, N.wave, ref S[288])); })));
CACHE_NOTES_218 = J.O(L16, J.A("I laid these stones so nobody would need the ferry. The ferry was always late.", "Ride the rising air, then glide. Count the islets, not the clouds. Clouds lie."), J.A("Galecrest wind will carry anyone who asks it nicely. Asking nicely means jumping.", "Leave a mote for the next wayfarer. Or don't. I am not your mother."), J.A("Do not glide toward Duskmoor at night. It is always night toward Duskmoor.", "If the dark starts to bite, find a lantern. If there is no lantern, light one."), J.A("The fountains here keep time like a drummer. Count them, and the stone will wait for you.", "Water stops them mid-leap. I climbed one once. Then I sneezed fire on it. Do not do that."), J.A("Pumice floats on fire, which nobody believes until they are standing on it.", "The current goes round and round. A gust from the raft is a sail. A gust at the raft is a shove."), J.A("The little fire folk in the Hollow eat flame. Do not feed them.", "They hate water more than I hate wet socks. Their nests go out if you soak them thoroughly."), J.A("The last isle is quiet because something there is listening.", "Bring light. Bring friends. I brought neither, which is why I turned back here."));
cA_228 = (Val)new Three.Color();
cB_229 = (Val)new Three.Color();
PKEYS_230 = J.A("top", "hor", "fog", "sun", "hemi", "sea");
PAL_231 = Lib.Object_fromEntries(J.M(PKEYS_230, N.map, ref S[289], J.F1((_71, k_493) => J.A(k_493, J.A((Val)new Three.Color(), (Val)new Three.Color())))));
SEA_232 = J.Get(J.Get(cloudSea_173, N.material, ref S[290]), N.uniforms, ref S[291]);
shA_233 = (Val)new Three.Color(3818851d);
shB_234 = (Val)new Three.Color(15247756d);
shRA_235 = J.A((J.Gn(shA_233, N.r, ref S[292]) / J.Gn(J.Get(J.Get(SEA_232, N.aCol, ref S[293]), N.value, ref S[294]), N.r, ref S[295])), (J.N(J.Get(shA_233, N.g, ref S[296])) / J.N(J.Get(J.Get(J.Get(SEA_232, N.aCol, ref S[297]), N.value, ref S[298]), N.g, ref S[299]))), (J.N(J.Get(shA_233, N.b, ref S[300])) / J.N(J.Get(J.Get(J.Get(SEA_232, N.aCol, ref S[301]), N.value, ref S[302]), N.b, ref S[303]))));
shRB_236 = J.A((J.Gn(shB_234, N.r, ref S[304]) / J.Gn(J.Get(J.Get(SEA_232, N.bCol, ref S[305]), N.value, ref S[306]), N.r, ref S[307])), (J.N(J.Get(shB_234, N.g, ref S[308])) / J.N(J.Get(J.Get(J.Get(SEA_232, N.bCol, ref S[309]), N.value, ref S[310]), N.g, ref S[311]))), (J.N(J.Get(shB_234, N.b, ref S[312])) / J.N(J.Get(J.Get(J.Get(SEA_232, N.bCol, ref S[313]), N.value, ref S[314]), N.b, ref S[315]))));
palInit_237 = false;
fogK_238 = 1d;
WX_240 = J.O(L17, J.At(J.A(0.5d, 1d, 1.4d), quality_158));
wv_241 = (Val)new Three.Vector3();
wp_242 = (Val)new Three.Vector3();
wxAcc_243 = 0d;
boltT_244 = 8d;
HOME_ORRIN_253 = J.A(J.A("Sable had a hat waiting. It had been waiting since I left. It is a terrible hat.", "I am never taking it off."), J.A("I do still think about the hammer. I would do it again. I would write a better letter first."), J.A("There are worlds on the map you have never set foot on, you know. The ship is yours. I only want the window seat."));
TITLE_260 = J.O(L18, 0d, false, false, J.A(), Val.Null);
ASK_265 = J.O(L19, "your saves", "all three saves are used: which should the new journey replace?", "which save should go?");
built_275 = Lib.New_Set();
begun_276 = Lib.New_Set();
things_277 = J.A();
REPORT_280 = J.O(L20, 0d, quality_158, J.A(), 0d, 0d, 0d, J.A(), Val.Null);
_ = J.Set(G_181, N.loadWorld, ref S[329], J.F2((_72, level_732, name_733) => { Val w_734 = default(Val);
Val job_735 = default(Val);
w_734 = M_world.worldKey_159(level_732);
if ((J.T(J.M(params_147, N.get, ref S[316], "sim")) || (J.T(J.M(built_275, N.has, ref S[317], w_734)) && !J.T(J.M(J.Get(M_world.world_156, N.grassJobs, ref S[318]), N.some, ref S[319], J.F1((_73, j_736) => (Val)(J.Eq(J.Get(j_736, N.w, ref S[320]), w_734)))))))) { return Val.Null;
}
job_735 = J.O(L21, false);
_ = J.M(M_ui.ui_15, N.sail, ref S[321], name_733);
_ = J.Set(G_181, N.covered, ref S[323], J.Set(M_world.world_156, N.hold, ref S[322], true));
_ = J.C(J.F0((_74) => Lib.Async(() => { _ = Lib.Await(Lib.New_Promise(J.F1((_75, r_740) => Lib.setTimeout(r_740, 60d))));
Val steps_737 = worldSteps_278(w_734);
double t00_738 = Lib.Now();
double t_739 = t00_738;
{ double i_741 = 0d;
for (; (i_741 < J.Len(steps_737)); i_741++) { { _ = J.CS(J.GetK(J.Tmp(out Val t44, steps_737), i_741), t44);
if (((Lib.Now() - t_739) > 40d)) { _ = J.M(M_ui.ui_15, N.sailProgress, ref S[324], ((0.8d * (i_741 + 1d)) / J.Len(steps_737)));
_ = Lib.Await(breathe_282());
_ = (t_739 = Lib.Now());
}
} } }
_ = J.M(built_275, N.add, ref S[325], w_734);
_ = J.M(J.Get(REPORT_280, N.sails, ref S[326]), N.push, ref S[327], J.A(name_733, Lib.Round((Lib.Now() - t00_738))));
_ = report_281();
_ = J.Set(job_735, N.done, ref S[328], true);
return default(Val);
})));
return job_735;
}));
_ = J.Set(G_181, N.paintWorld, ref S[336], J.F0((_76) => { Val job_742 = default(Val);
if (J.T(J.M(params_147, N.get, ref S[330], "sim"))) { return Val.Null;
}
job_742 = J.O(L21, false);
_ = J.Set(G_181, N.covered, ref S[331], true);
_ = J.C(J.F0((_77) => Lib.Async(() => { try { _ = Lib.Await(prepareShaders_274(J.F1((_78, k_743) => J.M(M_ui.ui_15, N.sailProgress, ref S[332], (0.8d + (0.2d * J.N(k_743)))))));
} finally { _ = J.Set(G_181, N.covered, ref S[334], J.Set(M_world.world_156, N.hold, ref S[333], false));
}
{ double i_744 = 0d;
for (; (i_744 < 3d); i_744++) { { _ = Lib.Await(Lib.New_Promise(J.F1((_79, r_745) => Lib.requestAnimationFrame(r_745))));
} } }
_ = J.Set(job_742, N.done, ref S[335], true);
return default(Val);
})));
return job_742;
}));
_ = Lib.addEventListener("error", J.F1((_80, e_815) => J.M(M_ui.ui_15, N.error, ref S[337], ((((("Something went wrong: " + J.S(J.Get(e_815, N.message, ref S[338]))) + "\n") + J.S((J.T(out Val t45, J.Get(e_815, N.filename, ref S[339])) ? t45 : (Val)("")))) + ":") + J.S(J.Get(e_815, N.lineno, ref S[340]))))));
_ = Lib.addEventListener("unhandledrejection", J.F1((_81, e_816) => J.M(M_ui.ui_15, N.error, ref S[341], ("Something went wrong: " + J.S((J.T(out Val t46, (J.T(out Val t47, J.Get(e_816, N.reason, ref S[342])) ? (J.T(out Val t48, J.Get(J.Get(e_816, N.reason, ref S[343]), N.stack, ref S[344])) ? t48 : J.Get(J.Get(e_816, N.reason, ref S[345]), N.message, ref S[346])) : t47)) ? t46 : J.Get(e_816, N.reason, ref S[347])))))));
_ = J.M(Lib.g_document, N.addEventListener, ref S[348], "visibilitychange", J.F0((_82) => { if ((((J.T(J.Get(Lib.g_document, N.hidden, ref S[349])) && J.Eq(J.Get(G_181, N.mode, ref S[350]), (Val)("play"))) && !J.T(J.Get(J.Get(M_ui.ui_15, N.pause, ref S[351]), N.open, ref S[352]))) && !J.T(J.Get(G_181, N.cut, ref S[353])))) { _ = openPause_259(0d);
}
return default(Val);
}));
_ = boot_283();
return default(Val);
}
public static Val patchLitMat_16(double color_284) => M_shaders.patchLit_16((Val)new Three.MeshLambertMaterial(J.O(L22, color_284, true)));
public static string slotKey_151(Val n_285) => ("wispwild-save-v1" + ((J.N(n_285) > 1d) ? string.Concat("-", J.S(n_285)) : ""));
public static Val readSlot_152(Val n_286) { try { Val s_287 = Lib.JSON_parse(J.M(Lib.g_localStorage, N.getItem, ref S[354], slotKey_151(n_286)));
return ((J.T(s_287) && J.T(J.Get(s_287, N.wisps, ref S[355]))) ? s_287 : Val.Null);
} catch (System.Exception e49) { Val e_288 = J.Caught(e49);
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
public static Val resize_180() { Val w_295 = Lib.g_innerWidth;
Val h_296 = Lib.g_innerHeight;
Val base_297 = J.At(J.A(0.8d, 1d, Lib.Min(J.N((J.T(out Val t50, Lib.g_devicePixelRatio) ? t50 : (Val)(1d))), 1.5d)), quality_158);
double pr_298 = (Lib.Min(J.N(base_297), (1260d / J.N(h_296))) * resScale_176);
_ = J.M(renderer_161, N.setPixelRatio, ref S[360], pr_298);
_ = J.M(renderer_161, N.setSize, ref S[361], w_295, h_296, false);
if (J.T(composer_174)) { _ = J.M(composer_174, N.setPixelRatio, ref S[362], pr_298);
_ = J.M(composer_174, N.setSize, ref S[363], w_295, h_296);
}
_ = J.Set(camera_163, N.aspect, ref S[364], (J.N(w_295) / J.N(h_296)));
_ = J.M(camera_163, N.updateProjectionMatrix, ref S[365]);
_ = M_fx.setFxScale_17((J.N(h_296) * pr_298));
return default(Val);
}
public static bool known_184(Val id_347) => (J.T(J.M(M_world.SOLO_64, N.includes, ref S[366], id_347)) ? !!J.T((J.NN(out Val t51, J.Get(J.Get(G_181, N.state, ref S[367]), N.wonders, ref S[368])) ? J.GetK(t51, id_347) : default(Val))) : (!J.T(J.M(M_world.CINDER_ISLES_34, N.includes, ref S[369], id_347)) || !!J.T((J.NN(out Val t52, J.Get(J.Get(G_181, N.state, ref S[370]), N.wonders, ref S[371])) ? J.Get(t52, N.cinder, ref S[372]) : default(Val)))));
public static Val sum_185(Val a_348) => J.M(a_348, N.reduce, ref S[373], J.F2((_90, x_349, y_350) => J.Add(x_349, y_350)), 0d);
public static Val freshState_186() { return J.O(L23, J.A(), Val.Null, Val.Null, J.A(0d, 0d, 0d), J.A(0d, 0d, 0d), J.A(0d, 0d, 0d), J.A(0d, 0d, 0d), false, false, false, false, false, (Val)J.O0(), 0d, (Val)J.O0(), (Val)J.O0(), (Val)J.O0(), (Val)J.O0(), (Val)J.O0(), false, false, 0d, (Val)J.O0(), 3d, (Val)J.O0(), (Val)J.O0(), "home");
}
public static Val queueSave_188() { _ = (saveT_187 = 1.5d);
return default(Val);
}
public static Val save_189() { try { _ = J.M(Lib.g_localStorage, N.setItem, ref S[374], SAVE_KEY_155, Lib.JSON_stringify(J.Get(G_181, N.state, ref S[375])));
} catch (System.Exception e53) { Val e_355 = J.Caught(e53);
}
return default(Val);
}
public static Val load_190() { try { Val s_356 = Lib.JSON_parse(J.M(Lib.g_localStorage, N.getItem, ref S[376], SAVE_KEY_155));
if ((J.T(s_356) && J.T(J.Get(s_356, N.wisps, ref S[377])))) { _ = Lib.Object_assign(J.Get(G_181, N.state, ref S[378]), s_356);
}
} catch (System.Exception e54) { Val e_357 = J.Caught(e54);
}
return default(Val);
}
public static Val updateCamera_195(double dt_358, bool snap_359) { Val pl_360 = J.Get(G_181, N.player, ref S[379]);
Val t55 = M_input.consumeMouse_7();
Val mdx_361 = J.At(t55, 0d);
Val mdy_362 = J.At(t55, 1d);
if ((!J.T(J.Get(G_181, N.cut, ref S[380])) && J.Eq(J.Get(G_181, N.mode, ref S[381]), (Val)("play")))) { double lx_375 = J.Gn(M_input.input_9, N.lookX, ref S[382]);
double ly_376 = J.Gn(M_input.input_9, N.lookY, ref S[383]);
_ = J.Set(cam_191, N.yaw, ref S[385], (J.Gn(cam_191, N.yaw, ref S[384]) - (((lx_375 * 2.9d) * dt_358) + (J.N(mdx_361) * 0.0026d))));
_ = J.Set(cam_191, N.pitch, ref S[387], (J.Gn(cam_191, N.pitch, ref S[386]) + (((ly_376 * 1.9d) * dt_358) + (J.N(mdy_362) * 0.002d))));
_ = J.Set(cam_191, N.idle, ref S[389], ((((J.T(lx_375) || J.T(ly_376)) || J.T(mdx_361)) || J.T(mdy_362)) ? (Val)(0d) : J.Add(J.Get(cam_191, N.idle, ref S[388]), (Val)(dt_358))));
double sp_377 = Lib.Hypot(J.Xn(J.Get(pl_360, N.vel, ref S[390]), ref S[391]), J.Zn(J.Get(pl_360, N.vel, ref S[392]), ref S[393]));
if ((((J.N(J.Get(cam_191, N.idle, ref S[395])) > 1.1d) && (sp_377 > 2d)) && J.T(J.Get(M_input.input_9, N.usingPad, ref S[396])))) { double d_378 = ((J.Gn(pl_360, N.yaw, ref S[397]) - Math.PI) - J.Gn(cam_191, N.yaw, ref S[398]));
_ = (d_378 = Lib.Atan2(Lib.Sin(d_378), Lib.Cos(d_378)));
if ((Math.Abs(d_378) < 2.3d)) { _ = J.Set(cam_191, N.yaw, ref S[400], (J.Gn(cam_191, N.yaw, ref S[399]) + (d_378 * Lib.Min(1d, (dt_358 * 0.9d)))));
}
}
_ = J.Set(cam_191, N.pitch, ref S[402], Lib.Min(1.15d, Lib.Max((-0.85d), J.Gn(cam_191, N.pitch, ref S[401]))));
}
double wantDist_363 = (J.T(J.Get(G_181, N.cut, ref S[403])) ? 20d : (J.T((J.NN(out Val t56, J.Get(G_181, N.ray, ref S[404])) ? J.Get(t56, N.riding, ref S[405]) : default(Val))) ? 13d : (J.T(J.Get(pl_360, N.gliding, ref S[406])) ? 10.5d : 8d)));
_ = J.Set(cam_191, N.distNow, ref S[409], (J.Gn(cam_191, N.distNow, ref S[407]) + ((wantDist_363 - J.Gn(cam_191, N.distNow, ref S[408])) * Lib.Min(1d, (dt_358 * 2d)))));
double tx_364 = J.Xn(J.Get(pl_360, N.pos, ref S[410]), ref S[411]);
double ty_365 = (J.Yn(J.Get(pl_360, N.pos, ref S[412]), ref S[413]) + 1.7d);
double tz_366 = J.Zn(J.Get(pl_360, N.pos, ref S[414]), ref S[415]);
if (snap_359) { _ = J.M(J.Get(cam_191, N.target, ref S[416]), N.set, ref S[417], tx_364, ty_365, tz_366);
} else { double k_379 = Lib.Min(1d, (dt_358 * 12d));
_ = J.Set(J.Tmp(out Val t57, J.Get(cam_191, N.target, ref S[418])), N.x, ref S[422], (J.Xn(t57, ref S[419]) + ((tx_364 - J.Xn(J.Get(cam_191, N.target, ref S[420]), ref S[421])) * k_379)));
_ = J.Set(J.Tmp(out Val t58, J.Get(cam_191, N.target, ref S[423])), N.z, ref S[427], (J.Zn(t58, ref S[424]) + ((tz_366 - J.Zn(J.Get(cam_191, N.target, ref S[425]), ref S[426])) * k_379)));
_ = J.Set(J.Tmp(out Val t59, J.Get(cam_191, N.target, ref S[428])), N.y, ref S[432], (J.Yn(t59, ref S[429]) + ((ty_365 - J.Yn(J.Get(cam_191, N.target, ref S[430]), ref S[431])) * Lib.Min(1d, (dt_358 * 7d)))));
}
double cp_367 = Lib.Cos(J.Gn(cam_191, N.pitch, ref S[433]));
double up_368 = (Lib.Max(0d, (-J.Gn(cam_191, N.pitch, ref S[434]))) / 0.85d);
double dist_369 = (J.Gn(cam_191, N.distNow, ref S[435]) * (1d - (0.42d * up_368)));
double hx_370 = (Lib.Sin(J.Gn(cam_191, N.yaw, ref S[436])) * cp_367);
double hy_371 = Lib.Sin(J.Gn(cam_191, N.pitch, ref S[437]));
double hz_372 = (Lib.Cos(J.Gn(cam_191, N.yaw, ref S[438])) * cp_367);
double lift_373 = 0d;
_ = J.Set(camNear_194, N.length, ref S[439], 0d);
{ double i_380 = 0d;
for (; (i_380 < J.Len(M_world.colliders_141)); i_380++) { { Val c_381 = J.At(M_world.colliders_141, i_380);
double r_382 = (((J.NN(out Val t60, J.Get(c_381, N.cr, ref S[440])) ? J.N(t60) : J.Gn(c_381, N.r, ref S[441])) + 0.2d) + dist_369);
double ax_383 = (J.Xn(J.Get(cam_191, N.target, ref S[442]), ref S[443]) - J.Xn(c_381, ref S[444]));
if (((ax_383 < r_382) && (ax_383 > (-r_382)))) { double az_384 = (J.Zn(J.Get(cam_191, N.target, ref S[445]), ref S[446]) - J.Zn(c_381, ref S[447]));
if (((az_384 < r_382) && (az_384 > (-r_382)))) { _ = J.M(camNear_194, N.push, ref S[448], c_381);
}
}
} } }
{ double d_385 = 2.5d;
for (; (d_385 <= dist_369); _ = (d_385 += 0.75d)) { { double x_386 = (J.Xn(J.Get(cam_191, N.target, ref S[449]), ref S[450]) + (hx_370 * d_385));
double y_387 = (J.Yn(J.Get(cam_191, N.target, ref S[451]), ref S[452]) + (hy_371 * d_385));
double z_388 = (J.Zn(J.Get(cam_191, N.target, ref S[453]), ref S[454]) + (hz_372 * d_385));
Val hit_389 = Val.Null;
{ Arr t61 = J.It(camNear_194); for (int it61 = 0; it61 < t61.n; it61++) { Val c_390 = t61.a[it61];
{ double r_391 = ((J.NN(out Val t62, J.Get(c_390, N.cr, ref S[455])) ? J.N(t62) : J.Gn(c_390, N.r, ref S[456])) + 0.2d);
if ((((y_387 < J.N((J.NN(out Val t64, J.Get(c_390, N.ctop, ref S[459])) ? t64 : J.Get(c_390, N.top, ref S[460])))) && ((Math.Pow((x_386 - J.Xn(c_390, ref S[463])), 2d) + Math.Pow((z_388 - J.Zn(c_390, ref S[464])), 2d)) < (r_391 * r_391))) && ((Math.Pow((J.Xn(J.Get(pl_360, N.pos, ref S[471]), ref S[472]) - J.Xn(c_390, ref S[473])), 2d) + Math.Pow((J.Zn(J.Get(pl_360, N.pos, ref S[474]), ref S[475]) - J.Zn(c_390, ref S[476])), 2d)) > Math.Pow((r_391 + 1d), 2d)))) { _ = (hit_389 = c_390);
break;
}
} } }
if (J.T(hit_389)) { _ = (dist_369 = Lib.Max(CAM_MIN_193, (d_385 - 0.9d)));
if (((d_385 - 0.9d) < CAM_MIN_193)) { _ = (lift_373 = Lib.Min(5d, Lib.Max(0d, ((J.N((J.NN(out Val t65, J.Get(hit_389, N.ctop, ref S[477])) ? t65 : J.Get(hit_389, N.top, ref S[478]))) - y_387) + 0.6d))));
}
break;
}
} } }
_ = J.Set(cam_191, N.clip, ref S[480], Lib.Min(dist_369, ((J.NN(out Val t66, J.Get(cam_191, N.clip, ref S[479])) ? J.N(t66) : dist_369) + (dt_358 * 5d))));
_ = (dist_369 = J.Gn(cam_191, N.clip, ref S[481]));
_ = J.Set(cam_191, N.lift, ref S[484], J.Add((J.NN(out Val t67, J.Get(cam_191, N.lift, ref S[482])) ? t67 : (Val)(0d)), (Val)(((lift_373 - J.N((J.NN(out Val t68, J.Get(cam_191, N.lift, ref S[483])) ? t68 : (Val)(0d)))) * Lib.Min(1d, (dt_358 * 4d))))));
_ = J.M(camPos_192, N.set, ref S[485], (J.Xn(J.Get(cam_191, N.target, ref S[486]), ref S[487]) + (hx_370 * dist_369)), J.Add((Val)(((J.Yn(J.Get(cam_191, N.target, ref S[488]), ref S[489]) + (hy_371 * dist_369)) + 0.6d)), J.Get(cam_191, N.lift, ref S[490])), (J.Zn(J.Get(cam_191, N.target, ref S[491]), ref S[492]) + (hz_372 * dist_369)));
_ = J.Set(G_181, N.camPos, ref S[493], camPos_192);
_ = J.Set(G_181, N.camDist, ref S[496], J.M(camPos_192, N.distanceTo, ref S[494], J.Get(cam_191, N.target, ref S[495])));
double gy_374 = M_world.groundAt_132(J.Xn(camPos_192, ref S[497]), J.Zn(camPos_192, ref S[498]), (J.Yn(camPos_192, ref S[499]) + 6d));
if (((gy_374 > (-100000000d)) && (J.Yn(camPos_192, ref S[501]) < (gy_374 + 0.7d)))) { _ = J.Set(camPos_192, N.y, ref S[502], (gy_374 + 0.7d));
}
if ((J.Gn(G_181, N.shakeAmt, ref S[504]) > 0d)) { _ = J.Set(camPos_192, N.x, ref S[507], (J.Xn(camPos_192, ref S[505]) + ((Lib.Random() - 0.5d) * J.Gn(G_181, N.shakeAmt, ref S[506]))));
_ = J.Set(camPos_192, N.y, ref S[510], (J.Yn(camPos_192, ref S[508]) + ((Lib.Random() - 0.5d) * J.Gn(G_181, N.shakeAmt, ref S[509]))));
_ = J.Set(G_181, N.shakeAmt, ref S[512], Lib.Max(0d, (J.Gn(G_181, N.shakeAmt, ref S[511]) - (dt_358 * 1.6d))));
}
_ = J.M(J.Get(camera_163, N.position, ref S[513]), N.copy, ref S[514], camPos_192);
_ = J.M(camera_163, N.lookAt, ref S[515], J.X(J.Get(cam_191, N.target, ref S[516]), ref S[517]), (J.Yn(J.Get(cam_191, N.target, ref S[518]), ref S[519]) + ((up_368 * up_368) * 11d)), J.Z(J.Get(cam_191, N.target, ref S[520]), ref S[521]));
_ = J.M(J.Get(sky_172, N.position, ref S[522]), N.copy, ref S[523], J.Get(camera_163, N.position, ref S[524]));
_ = J.Set(J.Get(cloudSea_173, N.position, ref S[528]), N.x, ref S[529], J.X(J.Get(camera_163, N.position, ref S[526]), ref S[527]));
_ = J.Set(J.Get(cloudSea_173, N.position, ref S[533]), N.z, ref S[534], J.Z(J.Get(camera_163, N.position, ref S[531]), ref S[532]));
if (J.NN(out Val t71, J.Get(G_181, N.backdrop, ref S[535]))) { _ = J.M(t71, N.update, ref S[536], dt_358); }
return default(Val);
}
public static Val respawn_197(bool full_392) { Val pl_393 = J.Get(G_181, N.player, ref S[537]);
if (J.NN(out Val t72, J.Get(G_181, N.ray, ref S[538]))) { _ = J.M(t72, N.drop, ref S[539]); }
_ = J.M(M_ui.ui_15, N.flash, ref S[540], 1d, "#0b0f1a");
if (full_392) { _ = J.Set(pl_393, N.hp, ref S[542], J.Get(pl_393, N.maxHp, ref S[541]));
_ = J.M(J.Get(G_181, N.hush, ref S[543]), N.reset, ref S[544], G_181);
{ Arr t73 = J.It(J.Get(J.Get(G_181, N.guardians, ref S[545]), N.all, ref S[546])); for (int it73 = 0; it73 < t73.n; it73++) { Val g_394 = t73.a[it73];
{ if (J.T(J.Get(g_394, N.awake, ref S[547]))) { _ = J.M(g_394, N.reset, ref S[548]);
}
} } }
{ Arr t74 = J.It(J.Get(G_181, N.gloomlings, ref S[549])); for (int it74 = 0; it74 < t74.n; it74++) { Val g_395 = t74.a[it74];
{ if ((J.T(J.Get(g_395, N.add, ref S[550])) && !J.T(J.Get(g_395, N.dead, ref S[551])))) { _ = J.Set(g_395, N.dead, ref S[552], true);
_ = J.Set(J.Get(g_395, N.obj, ref S[554]), N.visible, ref S[555], false);
}
} } }
_ = J.M(pl_393, N.teleport, ref S[556], J.CS(J.GetK(J.Tmp(out Val t76, SPAWN_196), J.Get(J.Get(G_181, N.state, ref S[557]), N.checkpoint, ref S[558])), t76), Math.PI);
_ = J.M(M_ui.ui_15, N.hint, ref S[559], "The wisps carry you back to safe ground.", 4d);
} else { _ = J.M(pl_393, N.teleport, ref S[560], J.M(J.Get(pl_393, N.lastSafe, ref S[561]), N.clone, ref S[562]));
}
_ = J.Set(pl_393, N.iframes, ref S[563], 1.5d);
_ = updateCamera_195(0d, true);
return default(Val);
}
public static Val slotWisps_198() { Val s_396 = default(Val);
s_396 = J.Get(G_181, N.state, ref S[564]);
if ((J.T(J.Get(s_396, N.slot1, ref S[565])) && !J.T(J.M(J.Get(s_396, N.wisps, ref S[566]), N.includes, ref S[567], J.Get(s_396, N.slot1, ref S[568]))))) { _ = J.Set(s_396, N.slot1, ref S[569], Val.Null);
}
if ((J.T(J.Get(s_396, N.slot2, ref S[570])) && !J.T(J.M(J.Get(s_396, N.wisps, ref S[571]), N.includes, ref S[572], J.Get(s_396, N.slot2, ref S[573]))))) { _ = J.Set(s_396, N.slot2, ref S[574], Val.Null);
}
if (!J.T(J.Get(s_396, N.slot1, ref S[575]))) { _ = J.Set(s_396, N.slot1, ref S[579], (J.T(out Val t77, J.M(J.Get(s_396, N.wisps, ref S[576]), N.find, ref S[577], J.F1((_98, w_397) => (Val)(!J.Eq(w_397, J.Get(s_396, N.slot2, ref S[578])))))) ? t77 : Val.Null));
}
if (!J.T(J.Get(s_396, N.slot2, ref S[580]))) { _ = J.Set(s_396, N.slot2, ref S[584], (J.T(out Val t78, J.M(J.Get(s_396, N.wisps, ref S[581]), N.find, ref S[582], J.F1((_99, w_398) => (Val)(!J.Eq(w_398, J.Get(s_396, N.slot1, ref S[583])))))) ? t78 : Val.Null));
}
_ = J.M(J.Get(s_396, N.wisps, ref S[585]), N.forEach, ref S[586], J.F2((_100, k_399, i_400) => { _ = J.Set(J.GetK(J.Get(G_181, N.wisps, ref S[588]), k_399), N.friend, ref S[589], true);
_ = J.Set(J.GetK(J.Get(G_181, N.wisps, ref S[591]), k_399), N.slot, ref S[592], i_400);
return default(Val);
}));
_ = J.Set(G_181, N.friendCount, ref S[594], J.Len(J.Get(s_396, N.wisps, ref S[593])));
_ = J.Set(J.Get(G_181, N.player, ref S[598]), N.canGlide, ref S[599], J.M(J.Get(s_396, N.wisps, ref S[596]), N.includes, ref S[597], "gale"));
return default(Val);
}
public static Val befriend_200(Val kind_401) { Val s_402 = J.Get(G_181, N.state, ref S[600]);
Val w_403 = J.GetK(J.Get(G_181, N.wisps, ref S[601]), kind_401);
if (J.T(J.M(J.Get(s_402, N.wisps, ref S[602]), N.includes, ref S[603], kind_401))) { return default(Val);
}
_ = J.M(J.Get(s_402, N.wisps, ref S[604]), N.push, ref S[605], kind_401);
_ = slotWisps_198();
_ = M_audio.sfx_20((Val)("wisp"), 1d);
_ = M_input.rumble_8(0.5d, 0.8d, 400d);
_ = J.Set(w_403, N.pulse, ref S[606], 2d);
_ = J.M(J.Get(G_181, N.player, ref S[607]), N.oneShot, ref S[608], "Cheer", 1.2d);
_ = M_fx.burst_22(J.Get(J.Get(w_403, N.obj, ref S[609]), N.position, ref S[610]), J.O(L6, 60d, J.Get(w_403, N.color, ref S[611]), 7d, 1.2d, 0.5d));
Val t82 = J.GetK(WISP_BLURB_199, kind_401);
Val name_404 = J.At(t82, 0d);
Val sub_405 = J.At(t82, 1d);
Val hint_406 = J.At(t82, 2d);
_ = J.M(M_ui.ui_15, N.banner, ref S[612], "a wisp joins you", name_404, sub_405);
_ = J.M(M_ui.ui_15, N.hint, ref S[613], hint_406, 12d);
if (J.Eq(kind_401, (Val)("ember"))) { _ = J.M(M_ui.ui_15, N.objective, ref S[614], "Cross the bridge and light the cold braziers of Emberfall", 12d);
}
if (J.Eq(kind_401, (Val)("tide"))) { _ = J.M(M_ui.ui_15, N.objective, ref S[615], "Wake the three springs of Mistmere &nbsp; 0 / 3", 12d);
}
_ = save_189();
return default(Val);
}
public static Val keeperLines_201() { Val s_407 = default(Val);
s_407 = J.Get(G_181, N.state, ref S[616]);
Val n_408 = J.M(J.Get(s_407, N.braziers, ref S[617]), N.reduce, ref S[618], J.F2((_103, a_409, c_410) => J.Add(a_409, c_410)), 0d);
if (!J.T(J.Len(J.Get(s_407, N.wisps, ref S[619])))) { return J.A(J.A("You are awake. After all these years. I had stopped saying good morning to you.", "You came about my roof, the night the light went out. You fell asleep standing up, and nothing would wake you. I kept a blanket on you.", "My lantern burned that whole time. Last night it went out as well. And this morning, here you are.", "Orrin, my oldest friend, had sailed off to ask the sun what was wrong. The ship came home alone. I would like to know why.", "There is one small light left, over by my tent. It lets nobody near it. But it has been watching you."));
}
if (((J.N(J.Get(s_407, N.motes, ref S[621])) >= 25d) && !J.T(J.Get(s_407, N.lighthouse, ref S[622])))) { return J.A(J.A("You are carrying a pocketful of light. Twenty-five motes would be enough to wake my lantern.", "Hold still. This will only tingle a little."), relight_211_v);
}
if (((J.Gn(s_407, N.sparkTier, ref S[624]) < J.Len(SPARK_REWARDS_210)) && (J.KeyN(J.Get(s_407, N.sparks, ref S[627])) >= J.N(J.At(J.GetK(SPARK_REWARDS_210, J.Get(s_407, N.sparkTier, ref S[628])), 0d))))) { Val r_411 = default(Val);
r_411 = J.GetK(SPARK_REWARDS_210, J.Get(s_407, N.sparkTier, ref S[629]));
return J.A(J.A(J.At(r_411, 1d), string.Concat("They brought you something. ", J.S(J.At(r_411, 2d)), ".")), J.F0((_104) => { _ = (J.N(J.Set(s_407, N.sparkTier, ref S[631], J.Gn(s_407, N.sparkTier, ref S[630]) + 1d)) - 1d);
_ = J.CS(J.GetK(J.Tmp(out Val t83, r_411), 3d), t83, s_407);
_ = applyUpgrades_203();
_ = M_audio.sfx_20((Val)("wisp"), 1d);
_ = J.M(M_ui.ui_15, N.banner, ref S[632], "the sparklings thank you", J.At(J.M(J.At(r_411, 2d), N.split, ref S[633], ":"), 0d), (J.T(out Val t84, J.At(J.M(J.At(r_411, 2d), N.split, ref S[634], ":"), 1d)) ? t84 : (Val)("")));
_ = save_189();
return default(Val);
}));
}
if ((J.T((J.NN(out Val t85, J.Get(s_407, N.wonders, ref S[635])) ? J.Get(t85, N.cinder, ref S[636]) : default(Val))) && !J.T(J.Get(s_407, N.ship, ref S[637])))) { return J.A(J.A("You saw it through the old telescope? A world of fire, hanging in our sky. Orrin always swore it was real.", "You had better see something. Off the west cliff, under the tarpaulin. That is Orrin's ship, the Wayfarer.", "It came home by itself, that same night. Nobody at the helm, and the kettle still warm.", "It knows the way Orrin went. I never had the nerve to ask it."), J.F0((_105) => { _ = J.Set(s_407, N.ship, ref S[638], 1d);
_ = J.M(J.Get(G_181, N.voyage, ref S[639]), N.reveal, ref S[640], false);
_ = save_189();
return default(Val);
}));
}
if (J.T(J.M(J.Get(G_181, N.story, ref S[641]), N.ready, ref S[642]))) { return Val.Null;
}
if (J.T(J.Get(s_407, N.sunEnd, ref S[643]))) { return J.A(J.A("Good morning.", "I say it to everybody now. I say it to the lamp.", "The roof still leaks, by the way. Whenever you have a minute. No hurry."));
}
if (J.T(J.M(J.Get(G_181, N.story, ref S[644]), N.gateOpen, ref S[645]))) { return J.A((J.Ge(J.M(J.Get(G_181, N.missions, ref S[650]), N.count, ref S[651]), J.Get(J.Get(G_181, N.missions, ref S[652]), N.gate, ref S[653])) ? J.A("The gate will open for you now. It is the bright one in the middle of the map. You cannot miss it.", "It will ask you for what you are carrying, and it will be polite. Remember what Orrin wrote.") : J.A(string.Concat(new string[] { "The sun's gate wants ", J.S(J.Get(J.Get(G_181, N.missions, ref S[654]), N.gate, ref S[655])), " shards. You have ", J.S(J.M(J.Get(G_181, N.missions, ref S[656]), N.count, ref S[657])), "." }), "Anywhere you have woken will have some lying about. People will hand them over if you help them. They are only waiting for somebody to ask.")));
}
if ((J.T(J.Get(s_407, N.heart3, ref S[658])) && (J.Gn(J.Get(J.Get(G_181, N.story, ref S[662]), N.S, ref S[663]), N.told, ref S[664]) >= 1d))) { return J.A(J.At(J.O(L24, (J.T((J.NN(out Val t86, J.Get(s_407, N.wonders, ref S[665])) ? J.Get(t86, N.cinder, ref S[666]) : default(Val))) ? J.A("Orrin kept a log. If there are pages of it about, they will be near the heartstones. That is where anybody goes to get warm.", "I am not worried. I am only standing out here because I like the air.") : J.A("Orrin used to say the old telescope on Duskmoor could see past our sky, when all five of its star stones burn.", "I never believed it. But then I never believed in dawn either.")), J.A("Three worlds would be enough to go on, I think. Go where you like the look of.", "If you find more pages, bring them home. I know Orrin's hand. Even scorched."), J.A("I keep hearing it. \"Thank you for gathering it.\" As if you had picked up its shopping.", "It has a voice, so it was somebody. Find out who."), J.A("When it is quiet you can hear them hum, those shards of yours. I put my hand on your pack while you were asleep. Sorry.", "I could see how a person might want to keep that.")), Lib.Min(4d, J.Gn(J.Get(J.Get(G_181, N.story, ref S[667]), N.S, ref S[668]), N.told, ref S[669]))));
}
if (J.T(J.Get(s_407, N.heart5, ref S[670]))) { return J.A(J.A("Four isles awake. Even the moor. I can hardly believe it.", "The lantern has found the last isle. Hushpeak. Whatever swallowed the light is sitting at the top of it.", "The ferry stone knows the way now. Take every wisp you have. And visit Pip first."));
}
if (J.T(J.Get(s_407, N.heart4, ref S[671]))) { return J.A(J.A("Listen. You can hear the chimes of Galecrest from here now.", "The lantern has found Duskmoor, to the south. The dark is thickest there. Even your wisps will struggle to push it back.", "There are old lanterns along its paths. They do not burn for long. Move from light to light, and do not linger in the dark."));
}
if (J.T(J.Get(s_407, N.heart2, ref S[672]))) { return J.A(J.A("Two isles awake, and the lake is full again. You can hear it from here.", "The lantern has found another, far to the west. Galecrest. Its chimes used to ring all day.", "They answer to wind, not fire. And the air there rises in great columns: step in, and hold on to your glide."));
}
if ((J.T(J.Get(s_407, N.heart, ref S[673])) && J.T(J.Get(s_407, N.lighthouse, ref S[674])))) { return J.A(J.A("The lantern has found something. Look east: its beam has stopped on another isle.", "Mistmere. It was all water once. Now its lake is dry and its springs are silent.", "The old ferry stone at the east jetty is awake again. It will carry you there."));
}
if (J.T(J.Get(s_407, N.heart, ref S[675]))) { return J.A(J.A((J.T(J.Get(s_407, N.lighthouse, ref S[676])) ? "Look at it. Colour, all the way to the edge. I had forgotten the grass was green." : "You woke Emberfall! Bring me twenty-five motes and I will wake the lantern too."), "There are more isles out there in the dark. When the lantern is strong enough, it will show us the way to the next one."));
}
if (J.Eq(n_408, (Val)(0d))) { return J.A(J.A("It chose you! An ember wisp. Ask it for fire and it will give it.", "Cross the bridge to Emberfall. Three braziers once fed the heartstone of the isle. Light them again.", "Mind the gloomlings. They hate the light. Use that."));
}
return J.A(J.A(string.Concat(J.S(n_408), " of three braziers lit. I can see the glow from here."), ((J.Len(J.Get(s_407, N.wisps, ref S[678])) < 2d) ? "They say a wind wisp nests on the tall hill in the west. You will want it to reach the far perch." : "Two wisps together can do things neither can alone. Try them in pairs."), (J.T(J.Get(s_407, N.lighthouse, ref S[679])) ? "The lantern is with you." : "If you find loose motes of light, bring me twenty-five. My lantern has been dark too long.")));
}
public static Val applyUpgrades_203() { Val u_412 = J.Get(J.Get(G_181, N.state, ref S[680]), N.up, ref S[681]);
_ = J.Set(G_181, N.magnet, ref S[683], (J.T(J.Get(u_412, N.magnet, ref S[682])) ? 9.5d : 4.6d));
_ = J.Set(G_181, N.cdRate, ref S[685], (J.T(J.Get(u_412, N.swift, ref S[684])) ? 1.4d : 1d));
_ = J.Set(G_181, N.comboRate, ref S[687], (J.T(J.Get(u_412, N.bond, ref S[686])) ? 1.7d : 1d));
_ = J.Set(J.Get(G_181, N.player, ref S[690]), N.canDouble, ref S[691], !!J.T(J.Get(u_412, N.feather, ref S[689])));
_ = J.Set(J.Get(G_181, N.player, ref S[694]), N.airJumps, ref S[695], (J.T(J.Get(u_412, N.feather, ref S[693])) ? 1d : 0d));
if (J.T(J.Get(G_181, N.home, ref S[696]))) { _ = J.M(J.Get(G_181, N.home, ref S[697]), N.apply, ref S[698]);
}
if (J.NN(out Val t89, J.Get(G_181, N.charms, ref S[699]))) { _ = J.M(t89, N.apply, ref S[700]); }
return default(Val);
}
public static Val openShop_204() { Val s_413 = default(Val);
s_413 = J.Get(G_181, N.state, ref S[701]);
_ = J.M(M_ui.ui_15, N.openPause, ref S[702], J.M(J.M(UPGRADES_202, N.map, ref S[703], J.F1((_108, u_414) => J.O(L25, J.F0((_109) => (Val)((J.T(J.GetK(J.Get(s_413, N.up, ref S[704]), J.Get(u_414, N.id, ref S[705]))) ? string.Concat(J.S(J.Get(u_414, N.name, ref S[706])), " &nbsp;&middot;&nbsp; yours") : string.Concat(new string[] { J.S(J.Get(u_414, N.name, ref S[707])), ": ", J.S(J.Get(u_414, N.desc, ref S[708])), " &nbsp;&middot;&nbsp; ", J.S(J.Get(u_414, N.cost, ref S[709])), " motes" })))), J.F0((_110) => { if (J.T(J.GetK(J.Get(s_413, N.up, ref S[710]), J.Get(u_414, N.id, ref S[711])))) { return default(Val);
}
if ((J.N(J.Get(s_413, N.motes, ref S[714])) < J.Gn(u_414, N.cost, ref S[715]))) { _ = M_audio.sfx_20((Val)("clang"), 1d);
_ = J.M(M_ui.ui_15, N.hint, ref S[716], string.Concat("You need ", J.S((J.Gn(u_414, N.cost, ref S[717]) - J.N(J.Get(s_413, N.motes, ref S[718])))), " more motes for that."), 4d);
return default(Val);
}
_ = J.Set(s_413, N.motes, ref S[721], (J.N(J.Get(s_413, N.motes, ref S[719])) - J.Gn(u_414, N.cost, ref S[720])));
_ = J.SetK(J.Get(s_413, N.up, ref S[724]), J.Get(u_414, N.id, ref S[723]), 1d);
_ = J.M(M_ui.ui_15, N.motes, ref S[725], J.Get(s_413, N.motes, ref S[726]));
_ = M_audio.sfx_20((Val)("buy"), 1d);
_ = M_input.rumble_8(0.4d, 0.6d, 200d);
if (J.Eq(J.Get(u_414, N.id, ref S[727]), (Val)("heart"))) { _ = J.Set(s_413, N.maxHp, ref S[729], (J.Gn(s_413, N.maxHp, ref S[728]) + 1d));
_ = J.Set(J.Get(G_181, N.player, ref S[732]), N.maxHp, ref S[733], J.Get(s_413, N.maxHp, ref S[731]));
_ = J.Set(J.Get(G_181, N.player, ref S[736]), N.hp, ref S[737], J.Get(s_413, N.maxHp, ref S[735]));
}
_ = applyUpgrades_203();
_ = save_189();
return default(Val);
})))), N.concat, ref S[738], J.A(J.O(L25, J.F0((_111) => (Val)(string.Concat("Leave &nbsp;&middot;&nbsp; you have ", J.S(J.Get(s_413, N.motes, ref S[739])), " motes"))), J.F0((_112) => J.M(M_ui.ui_15, N.closePause, ref S[740]))))), "Pip's workshop", false);
return default(Val);
}
public static Val growHome_205(bool announce_415) { Val s_416 = J.Get(G_181, N.state, ref S[741]);
Val A_417 = J.Get(G_181, N.assets, ref S[742]);
if ((J.T(J.Get(s_416, N.heart, ref S[743])) && !J.T(J.Get(G_181, N.pip, ref S[744])))) { _ = J.Set(G_181, N.pip, ref S[745], J.New((Val)M_entities.Keeper_89, "pip", M_world.P_134((Val)("home"), 8.5d, 11d, 0d), scene_162));
_ = J.Set(J.Get(J.Get(J.Get(G_181, N.pip, ref S[749]), N.model, ref S[750]), N.rotation, ref S[751]), N.y, ref S[752], (-2.4d));
_ = M_world.placeProp_155(scene_162, J.Get(A_417, N.tent, ref S[753]), "home", 11d, 13.2d, 4.6d, 2.3d, 1.7d);
_ = M_world.placeProp_155(scene_162, J.Get(A_417, N.crate_A_big, ref S[754]), "home", 6.6d, 13d, 4.6d, 0.5d, 0.9d);
_ = M_world.placeProp_155(scene_162, J.Get(A_417, N.barrel, ref S[755]), "home", 11.4d, 9.6d, 4.6d, 0d, 0.7d);
if (announce_415) { _ = M_fx.burst_22(J.M(J.M(J.Get(J.Get(G_181, N.pip, ref S[756]), N.pos, ref S[757]), N.clone, ref S[758]), N.setY, ref S[759], (J.Yn(J.Get(J.Get(G_181, N.pip, ref S[760]), N.pos, ref S[761]), ref S[762]) + 1d)), J.O(L6, 40d, 16767370d, 5d, 1d, 0.5d));
}
}
if ((J.T(J.Get(s_416, N.heart2, ref S[763])) && !J.T(J.Get(G_181, N.cottage, ref S[764])))) { _ = J.Set(G_181, N.cottage, ref S[766], M_world.placeProp_155(scene_162, J.Get(A_417, N.building_home_B_blue, ref S[765]), "home", (-9.5d), 12.5d, 6.4d, 0.9d, 3d));
_ = M_world.placeProp_155(scene_162, J.Get(A_417, N.building_well_blue, ref S[767]), "home", (-3d), 14d, 4.6d, 0d, 1.3d);
_ = M_world.placeProp_155(scene_162, J.Get(A_417, N.flag_blue, ref S[768]), "home", (-13d), 8.5d, 5d, 1d, 0d);
}
return default(Val);
}
public static Val solarDone_207() { return J.M(WORLD_HEARTS_206, N.every, ref S[769], J.F1((_115, k_418) => J.GetK(J.Get(G_181, N.state, ref S[770]), k_418)));
}
public static Val solarFinale_208() { Val s_419 = J.Get(G_181, N.state, ref S[771]);
bool first_420 = !J.T(J.Get(s_419, N.solar, ref S[772]));
_ = J.Set(s_419, N.solar, ref S[773], 1d);
if (first_420) { _ = J.Set(s_419, N.maxHp, ref S[775], (J.Gn(s_419, N.maxHp, ref S[774]) + 1d));
_ = J.Set(J.Get(G_181, N.player, ref S[778]), N.maxHp, ref S[779], J.Get(s_419, N.maxHp, ref S[777]));
_ = J.Set(J.Get(G_181, N.player, ref S[782]), N.hp, ref S[783], J.Get(s_419, N.maxHp, ref S[781]));
_ = J.M(G_181, N.addMotes, ref S[784], 100d);
}
_ = J.M(M_ui.ui_15, N.banner, ref S[785], "your shards are humming", "Five worlds awake", (first_420 ? "One more heart, and 100 motes" : ""));
_ = M_audio.sfx_20((Val)("heart"), 1d);
_ = M_audio.sfx_20((Val)("chime"), 1d);
_ = M_input.rumble_8(1d, 1d, 900d);
_ = J.M(G_181, N.shake, ref S[786], 0.6d);
_ = M_fx.burst_22(J.M(J.M(J.Get(J.Get(G_181, N.player, ref S[787]), N.pos, ref S[788]), N.clone, ref S[789]), N.setY, ref S[790], (J.Yn(J.Get(J.Get(G_181, N.player, ref S[791]), N.pos, ref S[792]), ref S[793]) + 2d)), J.O(L26, 160d, 16771232d, 12d, 2.2d, 0.8d, 6d));
_ = J.M(M_ui.ui_15, N.objective, ref S[794], "Sail home and talk to Sable", 14d);
_ = save_189();
return default(Val);
}
public static Val hushGoes_209() { _ = J.M(M_ui.ui_15, N.say, ref S[795], "What is left of the Hush", J.A("I was only told to keep it safe.", "Now it is all over the place. It will get used up.", "I am a hand. It will want to know what happened to its hand."), J.F0((_118) => J.M(M_ui.ui_15, N.objective, ref S[796], "Ride the ferry stone home and tell Sable", 14d)));
return default(Val);
}
public static Val relight_211() { Val s_425 = J.Get(G_181, N.state, ref S[797]);
_ = J.Set(s_425, N.motes, ref S[799], (J.N(J.Get(s_425, N.motes, ref S[798])) - 25d));
_ = J.Set(s_425, N.lighthouse, ref S[800], true);
_ = J.Set(s_425, N.maxHp, ref S[802], (J.Gn(s_425, N.maxHp, ref S[801]) + 1d));
_ = J.Set(J.Get(G_181, N.player, ref S[805]), N.maxHp, ref S[806], J.Get(s_425, N.maxHp, ref S[804]));
_ = J.Set(J.Get(G_181, N.player, ref S[809]), N.hp, ref S[810], J.Get(s_425, N.maxHp, ref S[808]));
_ = J.M(M_ui.ui_15, N.motes, ref S[811], J.Get(s_425, N.motes, ref S[812]));
_ = applyLighthouse_212(false);
_ = M_audio.sfx_20((Val)("brazier"), 1d);
_ = M_audio.sfx_20((Val)("wisp"), 1d);
_ = M_input.rumble_8(0.8d, 0.8d, 500d);
_ = J.M(M_ui.ui_15, N.flash, ref S[813], 0.5d, "#ffe9b0");
_ = J.M(M_ui.ui_15, N.banner, ref S[814], "the lantern burns again", "Lantern Rest", "You feel stronger: one more heart");
_ = save_189();
return default(Val);
}
public static Val applyLighthouse_212(bool instant_426) { _ = J.M(J.Get(J.Get(M_world.world_156, N.lampMat, ref S[815]), N.color, ref S[816]), N.set, ref S[817], 16771496d);
_ = J.Set(J.Get(M_world.world_156, N.beams, ref S[819]), N.visible, ref S[820], true);
_ = J.Set(G_181, N.lhGrow, ref S[821], (instant_426 ? 1d : 0d));
if (!J.T(J.Get(G_181, N.lampGlow, ref S[822]))) { _ = J.Set(G_181, N.lampGlow, ref S[823], M_fx.glowSprite_24((Val)(16767370d), 16d, 0.9d));
_ = J.M(J.Get(J.Get(G_181, N.lampGlow, ref S[824]), N.position, ref S[825]), N.set, ref S[826], 0d, 15.9d, 0d);
_ = J.M(J.Get(M_world.world_156, N.lighthouse, ref S[827]), N.add, ref S[828], J.Get(G_181, N.lampGlow, ref S[829]));
}
return default(Val);
}
public static Val wakeHeart_213(Val p121_0) { Val isle_427 = J.Def(p121_0) ? p121_0 : (Val)("main");
_ = J.Set(G_181, N.cut, ref S[831], J.O(L27, 0d, 0d, isle_427, J.GetK(J.Get(G_181, N.heartOf, ref S[830]), isle_427)));
_ = J.Set(J.Get(G_181, N.player, ref S[833]), N.frozen, ref S[834], true);
_ = J.M(J.Get(J.Get(G_181, N.player, ref S[835]), N.vel, ref S[836]), N.set, ref S[837], 0d, 0d, 0d);
_ = J.M(M_ui.ui_15, N.prompt, ref S[838], Val.Null);
_ = M_audio.sfx_20((Val)("combo"), 1d);
return default(Val);
}
public static Val updateCutscene_215(double dt_430) { Val c_431 = J.Get(G_181, N.cut, ref S[839]);
Val h_432 = J.Get(c_431, N.h, ref S[840]);
bool main_433 = J.Eq(J.Get(c_431, N.isle, ref S[841]), (Val)("main"));
bool dawn_434 = J.Eq(J.Get(c_431, N.isle, ref S[842]), (Val)("hush"));
_ = J.Set(c_431, N.t, ref S[844], J.Add(J.Get(c_431, N.t, ref S[843]), (Val)(dt_430)));
_ = J.Set(cam_191, N.yaw, ref S[846], (J.Gn(cam_191, N.yaw, ref S[845]) + (dt_430 * 0.22d)));
_ = J.Set(cam_191, N.pitch, ref S[849], (J.Gn(cam_191, N.pitch, ref S[847]) + ((0.42d - J.Gn(cam_191, N.pitch, ref S[848])) * dt_430)));
if ((J.Eq(J.Get(c_431, N.stage, ref S[850]), (Val)(0d)) && (J.N(J.Get(c_431, N.t, ref S[852])) > 1.3d))) { _ = J.Set(c_431, N.stage, ref S[853], 1d);
_ = J.Set(h_432, N.awake, ref S[854], true);
_ = J.SetK(J.Get(G_181, N.state, ref S[858]), J.Get(J.GetK(ISLE_182, J.Get(c_431, N.isle, ref S[856])), N.flag, ref S[857]), true);
_ = M_audio.sfx_20((Val)("heart"), 1d);
_ = J.M(M_ui.ui_15, N.flash, ref S[859], 0.9d, "#fff3d0");
_ = M_input.rumble_8(1d, 1d, 900d);
_ = J.M(G_181, N.shake, ref S[860], 0.8d);
_ = M_fx.burst_22(J.M(J.M(J.Get(h_432, N.pos, ref S[861]), N.clone, ref S[862]), N.setY, ref S[863], (J.Yn(J.Get(h_432, N.pos, ref S[864]), ref S[865]) + 5d)), J.O(L6, 140d, 16765562d, 16d, 1.8d, 0.8d));
_ = J.M(J.Get(G_181, N.player, ref S[866]), N.oneShot, ref S[867], "Cheer", 3d);
}
if ((J.N(J.Get(c_431, N.stage, ref S[869])) >= 1d)) { double t_435 = Lib.Min(1d, ((J.N(J.Get(c_431, N.t, ref S[870])) - 1.3d) / 6d));
_ = J.Set(h_432, N.wave, ref S[872], (J.N(J.GetK(WAVE_214, J.Get(c_431, N.isle, ref S[871]))) * (1d - ((1d - t_435) * (1d - t_435)))));
{ Arr t101 = J.It(J.Get(G_181, N.gloomlings, ref S[873])); for (int it101 = 0; it101 < t101.n; it101++) { Val g_436 = t101.a[it101];
{ if ((((!J.T(J.Get(g_436, N.dead, ref S[874])) && !J.T(J.Get(g_436, N.chief, ref S[875]))) && J.Eq(J.Get(g_436, N.isle, ref S[876]), J.Get(c_431, N.isle, ref S[877]))) && (dawn_434 || (J.N(J.M(J.Get(g_436, N.pos, ref S[882]), N.distanceTo, ref S[883], J.Get(h_432, N.pos, ref S[884]))) < J.N(J.Get(h_432, N.wave, ref S[885])))))) { _ = J.M(g_436, N.die, ref S[886], G_181, true);
}
} } }
if (dawn_434) { _ = J.Set(J.Get(M_shaders.U_3, N.uGlobal, ref S[888]), N.value, ref S[889], ((t_435 * t_435) * (3d - (2d * t_435))));
}
}
if ((J.Eq(J.Get(c_431, N.stage, ref S[890]), (Val)(1d)) && (J.N(J.Get(c_431, N.t, ref S[892])) > 2.6d))) { _ = J.Set(c_431, N.stage, ref S[893], 2d);
if (dawn_434) { _ = J.M(M_ui.ui_15, N.banner, ref S[894], "the light is back", "Dawn", "Every isle is awake");
} else { _ = J.M(M_ui.ui_15, N.banner, ref S[895], "the isle of", J.Get(J.GetK(ISLE_182, J.Get(c_431, N.isle, ref S[896])), N.name, ref S[897]), "is awake");
}
}
if ((J.Eq(J.Get(c_431, N.stage, ref S[898]), (Val)(2d)) && (J.N(J.Get(c_431, N.t, ref S[900])) > 8.5d))) { _ = J.Set(G_181, N.cut, ref S[901], Val.Null);
_ = J.Set(J.Get(G_181, N.player, ref S[903]), N.frozen, ref S[904], false);
_ = J.Set(h_432, N.wave, ref S[906], J.GetK(WAVE_214, J.Get(c_431, N.isle, ref S[905])));
if (main_433) { _ = J.M(M_ui.ui_15, N.objective, ref S[907], "Emberfall is awake. Another isle is waiting in the dark.", 14d);
_ = J.M(M_ui.ui_15, N.hint, ref S[908], ((J.T(J.Get(J.Get(G_181, N.state, ref S[909]), N.lighthouse, ref S[910])) ? "The lantern has found another isle. Talk to Sable at Lantern Rest." : "Bring Sable twenty-five motes to wake the lantern. It will show the way to the next isle.") + " A tinker has set up shop there too."), 12d);
}
_ = growHome_205(true);
_ = M_levels.showLevel_12(G_181, J.Get(G_181, N.level, ref S[911]));
if (J.T(J.M(M_world.CINDER_ISLES_34, N.includes, ref S[912], J.Get(c_431, N.isle, ref S[913])))) { Val left_437 = J.M(J.M(M_world.CINDER_ISLES_34, N.filter, ref S[914], J.F1((_123, id_438) => (Val)(!J.T(J.GetK(J.Get(G_181, N.state, ref S[915]), J.Get(J.GetK(ISLE_182, id_438), N.flag, ref S[916])))))), N.map, ref S[917], J.F1((_124, id_439) => J.Get(J.GetK(ISLE_182, id_439), N.name, ref S[918])));
_ = J.M(G_181, N.addMotes, ref S[919], 40d);
if (!J.T(J.Len(left_437))) { _ = J.M(M_ui.ui_15, N.banner, ref S[920], "a whole world", "Cinderglass is awake", "You feel stronger: one more heart");
_ = J.Set(J.Tmp(out Val t104, J.Get(G_181, N.state, ref S[921])), N.maxHp, ref S[923], (J.Gn(t104, N.maxHp, ref S[922]) + 1d));
_ = J.Set(J.Get(G_181, N.player, ref S[927]), N.maxHp, ref S[928], J.Get(J.Get(G_181, N.state, ref S[925]), N.maxHp, ref S[926]));
_ = J.Set(J.Get(G_181, N.player, ref S[932]), N.hp, ref S[933], J.Get(J.Get(G_181, N.state, ref S[930]), N.maxHp, ref S[931]));
_ = J.Set(J.Get(J.Get(G_181, N.state, ref S[936]), N.wonders, ref S[937]), N.rime, ref S[938], 1d);
_ = J.M(M_ui.ui_15, N.objective, ref S[939], "A new world shines on the star map: Rimehollow", 14d);
_ = J.M(M_ui.ui_15, N.hint, ref S[940], "In the Glass Heart's light, a pale world shows far out past the sun. Take the Wayfarer's helm to find it.", 12d);
} else { _ = J.M(M_ui.ui_15, N.objective, ref S[941], string.Concat(J.S(J.Get(J.GetK(ISLE_182, J.Get(c_431, N.isle, ref S[942])), N.name, ref S[943])), " is awake. Still asleep: ", J.S(J.M(left_437, N.join, ref S[944], ", "))), 14d);
_ = J.M(M_ui.ui_15, N.hint, ref S[945], (J.Eq(J.Get(c_431, N.isle, ref S[946]), (Val)("cinder")) ? "The Glass Heart gives you 40 motes. Three roads of hot air leave this isle, to the west, the east and the north. Ride the vents and glide." : "The heart gives you 40 motes. The roads of hot air lead back to the landing isle and the Wayfarer."), 12d);
}
} else if (J.Eq(J.Get(c_431, N.isle, ref S[947]), (Val)("rime"))) { _ = J.M(G_181, N.addMotes, ref S[948], 50d);
_ = J.Set(J.Get(J.Get(G_181, N.state, ref S[951]), N.wonders, ref S[952]), N.clock, ref S[953], 1d);
_ = J.M(M_ui.ui_15, N.objective, ref S[954], "Rimehollow is awake. A new world shines on the star map: Clockroot", 14d);
_ = J.M(M_ui.ui_15, N.hint, ref S[955], "The Rime Heart gives you 50 motes, and its light finds a small world close to the sun. Take the Wayfarer's helm.", 12d);
} else if (J.Eq(J.Get(c_431, N.isle, ref S[956]), (Val)("clock"))) { _ = J.M(G_181, N.addMotes, ref S[957], 50d);
_ = J.Set(J.Get(J.Get(G_181, N.state, ref S[960]), N.wonders, ref S[961]), N.tide, ref S[962], 1d);
_ = J.M(M_ui.ui_15, N.objective, ref S[963], "Clockroot is awake. A new world shines on the star map: Tidewell", 14d);
_ = J.M(M_ui.ui_15, N.hint, ref S[964], "The Root Heart gives you 50 motes. Its clocks all point the same way: to a blue world far from the sun.", 12d);
} else if (J.Eq(J.Get(c_431, N.isle, ref S[965]), (Val)("tide"))) { _ = J.M(G_181, N.addMotes, ref S[966], 50d);
if (!J.T(solarDone_207())) { _ = J.M(M_ui.ui_15, N.objective, ref S[967], "Tidewell is awake. The road goes on to the sun", 14d);
_ = J.M(M_ui.ui_15, N.hint, ref S[968], "A page has come down by the heartstone. But the Hush still sits on Hushpeak, back home, and Sable is alone with it.", 12d);
}
} else if (J.T(J.M(J.Get(G_181, N.story, ref S[969]), N.woke, ref S[970], J.Get(c_431, N.isle, ref S[971])))) { } else if ((!main_433 && !dawn_434)) { _ = J.M(M_ui.ui_15, N.objective, ref S[972], string.Concat(J.S(J.Get(J.GetK(ISLE_182, J.Get(c_431, N.isle, ref S[973])), N.name, ref S[974])), " is awake. The dark is not gone yet."), 14d);
_ = J.M(M_ui.ui_15, N.hint, ref S[975], "The lantern has found another isle. Talk to Sable at Lantern Rest.", 12d);
}





if (dawn_434) { _ = J.Set(J.Get(M_shaders.U_3, N.uGlobal, ref S[977]), N.value, ref S[978], 1d);
_ = J.M(M_ui.ui_15, N.objective, ref S[979], "Every isle is awake", 14d);
if (J.T(solarDone_207())) { _ = solarFinale_208();
}
_ = hushGoes_209();
} else if ((J.Eq(J.Get(c_431, N.isle, ref S[980]), (Val)("tide")) && J.T(solarDone_207()))) { _ = solarFinale_208();
}

_ = save_189();
}
return default(Val);
}
public static Val isleOpen_216(Val id_440) { Val s_441 = J.Get(G_181, N.state, ref S[981]);
return (J.T(out Val t111, (J.T(out Val t112, (J.T(out Val t113, (J.T(out Val t114, (J.T(out Val t115, (J.T(out Val t116, (J.T(out Val t117, J.M(M_world.CINDER_ISLES_34, N.includes, ref S[982], id_440)) ? t117 : J.M(M_world.SOLO_64, N.includes, ref S[983], id_440))) ? t116 : (Val)(J.Eq(id_440, (Val)("home"))))) ? t115 : (Val)(J.Eq(id_440, (Val)("main"))))) ? t114 : (J.T(out Val t118, (J.T(out Val t119, (Val)(J.Eq(id_440, (Val)("mist")))) ? J.Get(s_441, N.heart, ref S[984]) : t119)) ? J.Get(s_441, N.lighthouse, ref S[985]) : t118))) ? t113 : (J.T(out Val t120, (Val)(J.Eq(id_440, (Val)("gale")))) ? J.Get(s_441, N.heart2, ref S[986]) : t120))) ? t112 : (J.T(out Val t121, (Val)(J.Eq(id_440, (Val)("dusk")))) ? J.Get(s_441, N.heart4, ref S[987]) : t121))) ? t111 : (J.T(out Val t122, (Val)(J.Eq(id_440, (Val)("hush")))) ? (J.T(out Val t123, J.Get(s_441, N.heart5, ref S[988])) ? t123 : J.Get(s_441, N.heart3, ref S[989])) : t122));
}
public static Val roadOpen_217(Val r_442) => (J.T(out Val t124, (J.T(out Val t125, J.Get(J.Get(G_181, N.player, ref S[990]), N.canGlide, ref S[991])) ? isleOpen_216(J.Get(r_442, N.from, ref S[992])) : t125)) ? isleOpen_216(J.Get(r_442, N.to, ref S[993])) : t124);
public static Val openCache_219(Val c_443) { Val s_444 = J.Get(G_181, N.state, ref S[994]);
_ = J.SetK(J.Get(s_444, N.caches, ref S[997]), J.Get(c_443, N.to, ref S[996]), 1d);
_ = J.Set(J.Get(J.Get(c_443, N.lid, ref S[1000]), N.rotation, ref S[1001]), N.x, ref S[1002], (-1.2d));
_ = J.Set(J.Get(J.Get(c_443, N.lid, ref S[1005]), N.position, ref S[1006]), N.z, ref S[1007], (-0.3d));
_ = J.Set(J.Get(c_443, N.glow, ref S[1009]), N.visible, ref S[1010], false);
_ = M_audio.sfx_20((Val)("spark"), 1d);
_ = M_fx.burst_22(J.M(J.M(J.Get(c_443, N.pos, ref S[1011]), N.clone, ref S[1012]), N.setY, ref S[1013], (J.Yn(J.Get(c_443, N.pos, ref S[1014]), ref S[1015]) + 1d)), J.O(L26, 40d, 16765562d, 6d, 0.9d, 0.45d, 2d));
_ = J.M(G_181, N.addMotes, ref S[1016], 15d);
_ = save_189();
_ = J.M(M_ui.ui_15, N.say, ref S[1017], string.Concat(new string[] { "A wayfarer's note (", J.S(J.KeyN(J.Get(s_444, N.caches, ref S[1018]))), " of ", J.S(J.Len(J.Get(G_181, N.caches, ref S[1019]))), ")" }), J.M(J.GetK(CACHE_NOTES_218, J.Get(c_443, N.to, ref S[1020])), N.concat, ref S[1021], J.A("15 motes are tucked under the note. It is signed: Orrin.")));
return default(Val);
}
public static Val updateRoads_220(double dt_445) { Val pl_446 = J.Get(J.Get(G_181, N.player, ref S[1022]), N.pos, ref S[1023]);
if (J.T(J.Get(G_181, N.ferryStone, ref S[1024]))) { _ = J.Set(J.Get(J.Get(G_181, N.ferryStone, ref S[1032]), N.beam, ref S[1033]), N.visible, ref S[1034], (!J.T(J.Get(G_181, N.ferry, ref S[1027])) && !!(J.T(J.Get(J.Get(G_181, N.state, ref S[1028]), N.heart, ref S[1029])) && J.T(J.Get(J.Get(G_181, N.state, ref S[1030]), N.lighthouse, ref S[1031])))));
}
{ Arr t132 = J.It(J.Get(G_181, N.roadVents, ref S[1035])); for (int it132 = 0; it132 < t132.n; it132++) { Val v_447 = t132.a[it132];
{ Val open_448 = roadOpen_217(J.Get(v_447, N.road, ref S[1036]));
if (J.T(open_448)) { _ = J.Set(v_447, N.timer, ref S[1037], 1d);
}
if (J.T(J.Get(v_447, N.beam, ref S[1038]))) { _ = J.Set(J.Get(v_447, N.beam, ref S[1040]), N.visible, ref S[1041], open_448);
}
double d_449 = Lib.Hypot((J.Xn(pl_446, ref S[1042]) - J.Xn(J.Get(v_447, N.pos, ref S[1043]), ref S[1044])), (J.Zn(pl_446, ref S[1045]) - J.Zn(J.Get(v_447, N.pos, ref S[1046]), ref S[1047])));
if (((d_449 < 4d) && (Math.Abs((J.Yn(pl_446, ref S[1051]) - J.Yn(J.Get(v_447, N.pos, ref S[1052]), ref S[1053]))) < 3d))) { _ = J.M(G_181, N.hintOnce, ref S[1054], (J.T(open_448) ? "road" : "road-asleep"), (J.T(open_448) ? "A wind road. Step into the vent, ride the air up, then hold <span class=\"btn a\">A</span> to glide to the next islet." : "This vent is asleep. The wind road wakes once the ferry reaches the isles at both ends, and you can glide."), 9d);
}
} } }
return default(Val);
}
public static Val findInteract_221() { Val pl_450 = default(Val);
Val s_451 = default(Val);
pl_450 = J.Get(J.Get(G_181, N.player, ref S[1055]), N.pos, ref S[1056]);
s_451 = J.Get(G_181, N.state, ref S[1057]);
{ Arr t134 = (kept116 ??= J.It(J.A("ember", "gale", "terra", "tide"))); for (int it134 = 0; it134 < t134.n; it134++) { Val k_453 = t134.a[it134];
{ Val w_454 = J.GetK(J.Get(G_181, N.wisps, ref S[1058]), k_453);
if ((!J.T(J.Get(w_454, N.friend, ref S[1059])) && (J.N(J.M(J.Get(J.Get(w_454, N.obj, ref S[1063]), N.position, ref S[1064]), N.distanceTo, ref S[1065], pl_450)) < 4d))) { return J.O(L28, "<span class=\"btn x\">X</span> Reach out to the little light", J.F0((_130) => befriend_200(k_453)));
}
} } }
if ((J.T(J.Get(G_181, N.pip, ref S[1066])) && (J.N(J.M(J.Get(J.Get(G_181, N.pip, ref S[1070]), N.pos, ref S[1071]), N.distanceTo, ref S[1072], pl_450)) < 3.6d))) { return J.O(L28, "<span class=\"btn x\">X</span> Visit Pip's workshop", J.F0((_131) => { if (J.T(J.Get(J.Get(s_451, N.seen, ref S[1073]), N.pip, ref S[1074]))) { return openShop_204();
}
_ = J.Set(J.Get(s_451, N.seen, ref S[1076]), N.pip, ref S[1077], 1d);
_ = J.M(M_ui.ui_15, N.say, ref S[1078], "Pip, the tinker", J.A("Oh! A customer. I walked here the moment the colour came back to Emberfall.", "I make things out of light. You bring the motes, I do the tinkering. Have a look."), openShop_204_v);
return default(Val);
}));
}
if ((J.N(J.M(J.Get(J.Get(G_181, N.keeper, ref S[1082]), N.pos, ref S[1083]), N.distanceTo, ref S[1084], pl_450)) < 3.6d)) { return J.O(L28, "<span class=\"btn x\">X</span> Talk to Sable", J.F0((_132) => { Val said_455 = keeperLines_201();
if (!J.T(said_455)) { return J.M(J.Get(G_181, N.story, ref S[1085]), N.tell, ref S[1086]);
}
Val t136 = said_455;
Val lines_456 = J.At(t136, 0d);
Val done_457 = J.At(t136, 1d);
_ = J.M(M_ui.ui_15, N.say, ref S[1087], "Sable, keeper of the lantern", lines_456, done_457);
return default(Val);
}));
}
if ((J.T(J.Get(G_181, N.orrin, ref S[1088])) && (J.N(J.M(J.Get(J.Get(G_181, N.orrin, ref S[1092]), N.pos, ref S[1093]), N.distanceTo, ref S[1094], pl_450)) < 3d))) { return J.O(L28, "<span class=\"btn x\">X</span> Talk to Orrin", J.F0((_133) => J.M(M_ui.ui_15, N.say, ref S[1095], "Orrin, the wayfarer", J.At(HOME_ORRIN_253, J.Set(G_181, N.orrinSaid, ref S[1097], (((J.NN(out Val t137, J.Get(G_181, N.orrinSaid, ref S[1096])) ? J.N(t137) : (-1d)) + 1d) % J.Len(HOME_ORRIN_253)))))));
}
{ Arr t138 = J.It(ORDER_183); for (int it138 = 0; it138 < t138.n; it138++) { Val id_458 = t138.a[it138];
{ Val h_459 = J.GetK(J.Get(G_181, N.heartOf, ref S[1098]), id_458);
if ((((!J.Eq(id_458, (Val)("hush")) && J.T(J.Get(h_459, N.ready, ref S[1099]))) && !J.T(J.GetK(s_451, J.Get(J.GetK(ISLE_182, id_458), N.flag, ref S[1100])))) && (J.N(J.M(J.Get(h_459, N.pos, ref S[1103]), N.distanceTo, ref S[1104], pl_450)) < (J.Eq(id_458, (Val)("main")) ? 8d : 6d)))) { return J.O(L28, "<span class=\"btn x\">X</span> Wake the heartstone", J.F0((_134) => wakeHeart_213(id_458)));
}
} } }
{ Val q_460 = (J.T(out Val t139, (J.T(out Val t140, (J.T(out Val t141, (J.T(out Val t142, (J.T(out Val t143, (J.T(out Val t144, (J.T(out Val t145, J.M(J.Get(G_181, N.quests, ref S[1105]), N.interact, ref S[1106], pl_450)) ? t145 : J.M(J.Get(G_181, N.wonders, ref S[1107]), N.interact, ref S[1108], pl_450))) ? t144 : J.M(J.Get(G_181, N.cisles, ref S[1109]), N.interact, ref S[1110], pl_450))) ? t143 : J.M(J.Get(G_181, N.extras, ref S[1111]), N.reduce, ref S[1112], J.F2((_135, q_461, m_462) => (J.T(out Val t146, q_461) ? t146 : J.M(m_462, N.interact, ref S[1113], pl_450))), Val.Null))) ? t142 : J.M(J.Get(G_181, N.voyage, ref S[1114]), N.interact, ref S[1115], pl_450))) ? t141 : J.M(J.Get(G_181, N.ray, ref S[1116]), N.interact, ref S[1117], pl_450))) ? t140 : J.M(J.Get(G_181, N.home, ref S[1118]), N.interact, ref S[1119], pl_450))) ? t139 : J.M(J.Get(G_181, N.guardians, ref S[1120]), N.callOut, ref S[1121]));
if (J.T(q_460)) { return q_460;
}
}
{ Arr t147 = J.It(J.Get(G_181, N.caches, ref S[1122])); for (int it147 = 0; it147 < t147.n; it147++) { Val c_463 = t147.a[it147];
{ if ((!J.T(J.GetK(J.Get(s_451, N.caches, ref S[1123]), J.Get(c_463, N.to, ref S[1124]))) && (J.N(J.M(J.Get(c_463, N.pos, ref S[1127]), N.distanceTo, ref S[1128], pl_450)) < 2.8d))) { return J.O(L28, "<span class=\"btn x\">X</span> Open the wayfarer's cache", J.F0((_136) => openCache_219(c_463)));
}
} } }
Val fs_452 = J.Get(G_181, N.ferryStone, ref S[1129]);
if (((!J.T(J.Get(G_181, N.ferry, ref S[1130])) && (Lib.Hypot((J.Xn(pl_450, ref S[1135]) - J.Xn(fs_452, ref S[1136])), (J.Zn(pl_450, ref S[1137]) - J.Zn(fs_452, ref S[1138]))) < 6.5d)) && (Math.Abs((J.Yn(pl_450, ref S[1141]) - J.N(J.Get(fs_452, N.top, ref S[1142])))) < 3d))) { Val dests_464 = default(Val);
if (!J.Eq(J.Get(fs_452, N.at, ref S[1143]), (Val)("home"))) { return J.O(L28, "<span class=\"btn x\">X</span> Ride the ferry stone home", J.F0((_137) => startFerry_225((Val)("home"))));
}
dests_464 = J.M(J.A(J.A("mist", "Mistmere", (J.T(out Val t148, J.Get(s_451, N.heart, ref S[1144])) ? J.Get(s_451, N.lighthouse, ref S[1145]) : t148)), J.A("gale", "Galecrest", J.Get(s_451, N.heart2, ref S[1146])), J.A("dusk", "Duskmoor", J.Get(s_451, N.heart4, ref S[1147])), J.A("hush", "Hushpeak, the last isle", (J.T(out Val t149, J.Get(s_451, N.heart5, ref S[1148])) ? t149 : J.Get(s_451, N.heart3, ref S[1149])))), N.filter, ref S[1150], J.F1((_138, d_465) => J.At(d_465, 2d)));
if ((J.Len(dests_464) == 1d)) { return J.O(L28, string.Concat("<span class=\"btn x\">X</span> Ride the ferry stone to ", J.S(J.At(J.At(dests_464, 0d), 1d))), J.F0((_139) => startFerry_225(J.At(J.At(dests_464, 0d), 0d))));
}
if (J.T(J.Len(dests_464))) { return J.O(L28, "<span class=\"btn x\">X</span> Ride the ferry stone", J.F0((_140) => J.M(M_ui.ui_15, N.openPause, ref S[1151], J.M(J.M(dests_464, N.map, ref S[1152], J.F1((_141, p141_0) => { Val id_466 = J.At(p141_0, 0d);
Val name_467 = J.At(p141_0, 1d);
return J.O(L25, J.F0((_142) => (Val)((J.S(name_467) + (J.T(J.GetK(s_451, J.Get(J.GetK(ISLE_182, id_466), N.flag, ref S[1153]))) ? " &nbsp;&middot;&nbsp; awake" : "")))), J.F0((_143) => { _ = J.M(M_ui.ui_15, N.closePause, ref S[1154]);
_ = startFerry_225(id_466);
return default(Val);
})); })), N.concat, ref S[1155], J.A(J.O(L25, J.F0((_144) => (Val)("Stay here")), J.F0((_145) => J.M(M_ui.ui_15, N.closePause, ref S[1156]))))), "Where to?", false)));
}
return J.O(L28, "<span class=\"btn x\">X</span> Touch the ferry stone", J.F0((_146) => J.M(M_ui.ui_15, N.hint, ref S[1157], "The ferry stone is asleep. It will wake when Emberfall is awake and the lantern is lit.", 7d)));
}
return Val.Null;
}
public static Val FERRY_POS_222() => Lib.Object_fromEntries(J.M(Lib.Object_entries(J.Get(M_world.world_156, N.docks, ref S[1158])), N.map, ref S[1159], J.F1((_148, p148_0) => { Val k_468 = J.At(p148_0, 0d);
Val d_469 = J.At(p148_0, 1d);
return J.A(k_468, J.M(J.M(J.M(J.Get(d_469, N.pos, ref S[1160]), N.clone, ref S[1161]), N.addScaledVector, ref S[1162], J.Get(d_469, N.@out, ref S[1163]), 3.9d), N.setY, ref S[1164], (J.Yn(J.Get(d_469, N.pos, ref S[1165]), ref S[1166]) - 0.15d))); })));
public static Val makeFerry_223(Val at_470) { Val geo_471 = (Val)new Three.CylinderGeometry(2.6d, 1.3d, 1.1d, 9d);
_ = J.M(geo_471, N.translate, ref S[1167], 0d, (-0.55d), 0d);
Val mesh_472 = (Val)new Three.Mesh(geo_471, patchLitMat_16(9273208d));
_ = J.Set(mesh_472, N.castShadow, ref S[1168], true);
_ = J.Set(mesh_472, N.receiveShadow, ref S[1169], true);
_ = J.M(scene_162, N.add, ref S[1170], mesh_472);
Val glow_473 = M_fx.glowSprite_24((Val)(8382207d), 7d, 0.5d);
_ = J.Set(J.Get(glow_473, N.position, ref S[1172]), N.y, ref S[1173], (-1.3d));
_ = J.M(mesh_472, N.add, ref S[1174], glow_473);
Val beam_474 = M_fx.lightBeam_29((Val)(8382207d), 18d, 1.6d);
_ = J.Set(J.Get(beam_474, N.position, ref S[1176]), N.y, ref S[1177], (-0.2d));
_ = J.M(mesh_472, N.add, ref S[1178], beam_474);
Val p_475 = J.GetK(FERRY_POS_222(), at_470);
_ = J.Set(G_181, N.ferryStone, ref S[1183], J.O(L29, J.X(p_475, ref S[1179]), J.Z(p_475, ref S[1180]), 2.6d, J.Y(p_475, ref S[1181]), (J.Yn(p_475, ref S[1182]) - 1.2d), true, at_470, mesh_472, glow_473, beam_474, 0d, 0d));
_ = J.M(J.Get(mesh_472, N.position, ref S[1184]), N.copy, ref S[1185], p_475);
_ = J.M(J.Get(G_181, N.platforms, ref S[1186]), N.push, ref S[1187], J.Get(G_181, N.ferryStone, ref S[1188]));
return default(Val);
}
public static Val enterLevel_224(Val lv_476) { Val prev_477 = J.Get(G_181, N.level, ref S[1189]);
_ = M_levels.showLevel_12(G_181, lv_476);
Val L_478 = M_levels.lookOf_16(lv_476);
if ((!J.Eq(J.Get(G_181, N.mode, ref S[1190]), (Val)("play")) || !J.T(prev_477))) { return default(Val);
}
_ = J.M(M_ui.ui_15, N.flash, ref S[1191], 0.55d, ("#" + J.S(J.M((Val)new Three.Color(J.At(J.Get(L_478, N.fog, ref S[1192]), (J.T(J.GetK(J.Get(G_181, N.state, ref S[1193]), (J.NN(out Val t152, J.GetK(ISLE_182, lv_476)) ? J.Get(t152, N.flag, ref S[1194]) : default(Val)))) ? 1d : 0d))), N.getHexString, ref S[1195]))));
if ((!J.T(J.M(lv_476, N.startsWith, ref S[1196], "road-")) && !J.T(J.M(prev_477, N.startsWith, ref S[1197], "road-")))) { _ = J.M(M_ui.ui_15, N.banner, ref S[1198], (J.Eq(lv_476, (Val)("home")) ? "home" : "you enter"), J.Get(L_478, N.name, ref S[1199]), J.Get(L_478, N.sub, ref S[1200]));
} else if (!J.T(J.M(lv_476, N.startsWith, ref S[1201], "road-"))) { _ = J.M(M_ui.ui_15, N.banner, ref S[1202], "you reach", J.Get(L_478, N.name, ref S[1203]), J.Get(L_478, N.sub, ref S[1204]));
} else if (!J.T(J.GetK(J.Get(J.Get(G_181, N.state, ref S[1205]), N.seen, ref S[1206]), ("road-" + J.S(lv_476))))) { _ = J.SetK(J.Get(J.Get(G_181, N.state, ref S[1209]), N.seen, ref S[1210]), ("road-" + J.S(lv_476)), 1d);
_ = J.M(M_ui.ui_15, N.banner, ref S[1211], "a wind road", ("To " + J.S(J.Get(M_levels.lookOf_16(J.M(lv_476, N.slice, ref S[1212], 5d)), N.name, ref S[1213]))), "Ride the air from islet to islet");
}


return default(Val);
}
public static Val startFerry_225(Val to_479) { Val fs_480 = J.Get(G_181, N.ferryStone, ref S[1214]);
_ = J.Set(G_181, N.ferry, ref S[1215], J.O(L30, 0d, to_479, false));
_ = J.M(J.Get(G_181, N.player, ref S[1216]), N.teleport, ref S[1217], (Val)new Three.Vector3(J.X(fs_480, ref S[1218]), J.Get(fs_480, N.top, ref S[1219]), J.Z(fs_480, ref S[1220])), J.Get(J.Get(G_181, N.player, ref S[1221]), N.yaw, ref S[1222]));
_ = M_audio.sfx_20((Val)("combo"), 1d);
_ = M_input.rumble_8(0.5d, 0.5d, 300d);
_ = J.M(M_ui.ui_15, N.prompt, ref S[1223], Val.Null);
_ = J.M(M_ui.ui_15, N.fadeTo, ref S[1224], 1d, 0.7d);
return default(Val);
}
public static Val updateFerry_226(double dt_481) { Val f_482 = J.Get(G_181, N.ferry, ref S[1225]);
Val fs_483 = J.Get(G_181, N.ferryStone, ref S[1226]);
Val pl_484 = J.Get(G_181, N.player, ref S[1227]);
_ = J.Set(f_482, N.t, ref S[1229], J.Add(J.Get(f_482, N.t, ref S[1228]), (Val)(dt_481)));
_ = J.M(J.Get(pl_484, N.pos, ref S[1230]), N.set, ref S[1231], J.X(fs_483, ref S[1232]), J.Get(fs_483, N.top, ref S[1233]), J.Z(fs_483, ref S[1234]));
_ = J.M(J.Get(pl_484, N.vel, ref S[1235]), N.set, ref S[1236], 0d, 0d, 0d);
_ = J.Set(pl_484, N.grounded, ref S[1237], true);
_ = J.Set(pl_484, N.standingOn, ref S[1238], fs_483);
if ((Lib.Random() < (dt_481 * 40d))) { _ = M_fx.burst_22((Val)new Three.Vector3(J.X(fs_483, ref S[1239]), (J.N(J.Get(fs_483, N.top, ref S[1240])) - 1d), J.Z(fs_483, ref S[1241])), J.O(L6, 1d, 10481663d, 2d, 0.7d, 0.4d));
}
if ((J.N(J.Get(f_482, N.t, ref S[1243])) < 0.8d)) { _ = J.Set(fs_483, N.top, ref S[1245], J.Add(J.Get(fs_483, N.top, ref S[1244]), (Val)((dt_481 * 3d))));
_ = J.Set(fs_483, N.bottom, ref S[1247], (J.N(J.Get(fs_483, N.top, ref S[1246])) - 1.2d));
_ = J.Set(J.Get(J.Get(fs_483, N.mesh, ref S[1251]), N.position, ref S[1252]), N.y, ref S[1253], J.Get(fs_483, N.top, ref S[1250]));
_ = J.Set(J.Tmp(out Val t155, J.Get(J.Get(fs_483, N.mesh, ref S[1254]), N.rotation, ref S[1255])), N.y, ref S[1257], (J.Yn(t155, ref S[1256]) + (dt_481 * 2d)));
return default(Val);
}
if (!J.T(J.Get(f_482, N.moved, ref S[1258]))) { _ = J.Set(f_482, N.moved, ref S[1259], true);
Val p_485 = J.GetK(FERRY_POS_222(), J.Get(f_482, N.dest, ref S[1260]));
_ = J.Set(fs_483, N.x, ref S[1262], J.X(p_485, ref S[1261]));
_ = J.Set(fs_483, N.z, ref S[1264], J.Z(p_485, ref S[1263]));
_ = J.Set(fs_483, N.top, ref S[1266], (J.Yn(p_485, ref S[1265]) + 2.4d));
_ = J.Set(fs_483, N.bottom, ref S[1268], (J.N(J.Get(fs_483, N.top, ref S[1267])) - 1.2d));
_ = J.M(J.Get(J.Get(fs_483, N.mesh, ref S[1269]), N.position, ref S[1270]), N.set, ref S[1271], J.X(fs_483, ref S[1272]), J.Get(fs_483, N.top, ref S[1273]), J.Z(fs_483, ref S[1274]));
_ = J.M(J.Get(pl_484, N.pos, ref S[1275]), N.set, ref S[1276], J.X(fs_483, ref S[1277]), J.Get(fs_483, N.top, ref S[1278]), J.Z(fs_483, ref S[1279]));
_ = J.M(J.Get(pl_484, N.lastSafe, ref S[1280]), N.copy, ref S[1281], p_485);
_ = J.Set(G_181, N.region, ref S[1283], J.Get(f_482, N.dest, ref S[1282]));
_ = M_levels.showLevel_12(G_181, M_levels.levelFor_14(J.Get(f_482, N.dest, ref S[1284])));
_ = updateCamera_195(0d, true);
_ = J.Set(f_482, N.wait, ref S[1286], (J.T(out Val t156, J.M(G_181, N.paintWorld, ref S[1285])) ? t156 : J.O(L21, true)));
}
if (J.T(J.Get(f_482, N.wait, ref S[1287]))) { if (!J.T(J.Get(J.Get(f_482, N.wait, ref S[1288]), N.done, ref S[1289]))) { _ = J.Set(f_482, N.t, ref S[1290], 0.85d);
return default(Val);
}
_ = J.Set(f_482, N.wait, ref S[1291], Val.Null);
_ = J.M(M_ui.ui_15, N.fadeTo, ref S[1292], 0d, 1.1d);
}
if ((J.N(J.Get(f_482, N.t, ref S[1294])) < 1.6d)) { _ = J.Set(fs_483, N.top, ref S[1298], Lib.Max(J.Yn(J.GetK(FERRY_POS_222(), J.Get(f_482, N.dest, ref S[1295])), ref S[1296]), (J.N(J.Get(fs_483, N.top, ref S[1297])) - (dt_481 * 3d))));
_ = J.Set(fs_483, N.bottom, ref S[1300], (J.N(J.Get(fs_483, N.top, ref S[1299])) - 1.2d));
_ = J.Set(J.Get(J.Get(fs_483, N.mesh, ref S[1304]), N.position, ref S[1305]), N.y, ref S[1306], J.Get(fs_483, N.top, ref S[1303]));
_ = J.Set(J.Tmp(out Val t158, J.Get(J.Get(fs_483, N.mesh, ref S[1307]), N.rotation, ref S[1308])), N.y, ref S[1310], (J.Yn(t158, ref S[1309]) + dt_481));
return default(Val);
}
{ _ = J.Set(G_181, N.ferry, ref S[1311], Val.Null);
_ = J.Set(fs_483, N.at, ref S[1313], J.Get(f_482, N.dest, ref S[1312]));
_ = J.Set(fs_483, N.top, ref S[1316], J.Y(J.GetK(FERRY_POS_222(), J.Get(f_482, N.dest, ref S[1314])), ref S[1315]));
_ = J.Set(fs_483, N.bottom, ref S[1318], (J.N(J.Get(fs_483, N.top, ref S[1317])) - 1.2d));
_ = J.Set(J.Get(J.Get(fs_483, N.mesh, ref S[1322]), N.position, ref S[1323]), N.y, ref S[1324], J.Get(fs_483, N.top, ref S[1321]));
_ = J.Set(J.Get(G_181, N.state, ref S[1327]), N.checkpoint, ref S[1328], J.Get(f_482, N.dest, ref S[1326]));
_ = M_audio.sfx_20((Val)("land"), 1d);
Val L_486 = M_levels.lookOf_16(J.Get(f_482, N.dest, ref S[1329]));
_ = J.M(M_ui.ui_15, N.banner, ref S[1330], (J.Eq(J.Get(f_482, N.dest, ref S[1331]), (Val)("home")) ? "home" : "you arrive at"), J.Get(L_486, N.name, ref S[1332]), J.Get(L_486, N.sub, ref S[1333]));
if ((J.Eq(J.Get(f_482, N.dest, ref S[1334]), (Val)("hush")) && !J.T(J.Get(J.Get(J.Get(G_181, N.state, ref S[1335]), N.seen, ref S[1336]), N.hush, ref S[1337])))) { _ = J.Set(J.Get(J.Get(G_181, N.state, ref S[1340]), N.seen, ref S[1341]), N.hush, ref S[1342], 1d);
_ = J.M(M_ui.ui_15, N.banner, ref S[1343], "the last isle", "Hushpeak", "Something at the top swallowed the light");
_ = J.M(M_ui.ui_15, N.objective, ref S[1344], "Climb the floating tiers to the top", 14d);
_ = J.M(M_ui.ui_15, N.hint, ref S[1345], "Water the seed pods: each one throws you up to the next tier.", 12d);
}
if ((J.Eq(J.Get(f_482, N.dest, ref S[1346]), (Val)("gale")) && !J.T(J.Get(J.Get(J.Get(G_181, N.state, ref S[1347]), N.seen, ref S[1348]), N.gale, ref S[1349])))) { _ = J.Set(J.Get(J.Get(G_181, N.state, ref S[1352]), N.seen, ref S[1353]), N.gale, ref S[1354], 1d);
_ = J.M(M_ui.ui_15, N.banner, ref S[1355], "a windswept isle", "Galecrest", "Its chimes hang silent on the high crests");
_ = J.M(M_ui.ui_15, N.objective, ref S[1356], "Ring the three chimes of Galecrest &nbsp; 0 / 3", 12d);
_ = J.M(M_ui.ui_15, N.hint, ref S[1357], "Step into a column of rising air and it carries you up. Hold <span class=\"btn a\">A</span> to glide off the top. A gust of wind rings a chime.", 14d);
}
if ((J.Eq(J.Get(f_482, N.dest, ref S[1358]), (Val)("dusk")) && !J.T(J.Get(J.Get(J.Get(G_181, N.state, ref S[1359]), N.seen, ref S[1360]), N.dusk, ref S[1361])))) { _ = J.Set(J.Get(J.Get(G_181, N.state, ref S[1364]), N.seen, ref S[1365]), N.dusk, ref S[1366], 1d);
_ = J.M(M_ui.ui_15, N.banner, ref S[1367], "the deep dark", "Duskmoor", "Stay in the light");
_ = J.M(M_ui.ui_15, N.objective, ref S[1368], "Light the three pyres of Duskmoor &nbsp; 0 / 3", 12d);
_ = J.M(M_ui.ui_15, N.hint, ref S[1369], "The dark here wears you down. Light the lanterns with fire and move from one to the next.", 14d);
}
if ((J.Eq(J.Get(f_482, N.dest, ref S[1370]), (Val)("mist")) && !J.T(J.Get(J.Get(J.Get(G_181, N.state, ref S[1371]), N.seen, ref S[1372]), N.mist, ref S[1373])))) { _ = J.Set(J.Get(J.Get(G_181, N.state, ref S[1376]), N.seen, ref S[1377]), N.mist, ref S[1378], 1d);
_ = J.M(M_ui.ui_15, N.banner, ref S[1379], "a silent isle", "Mistmere", "Its lake is dry and its springs are still");
_ = J.M(M_ui.ui_15, N.objective, ref S[1380], "Something blue is glowing up the path", 12d);
}
_ = save_189();
}
return default(Val);
}
public static Val cycleSlot_227(double which_487) { Val s_488 = J.Get(G_181, N.state, ref S[1381]);
if ((J.Len(J.Get(s_488, N.wisps, ref S[1383])) < 3d)) { if ((J.Len(J.Get(s_488, N.wisps, ref S[1384])) == 2d)) { { Val t165 = J.A(J.Get(s_488, N.slot2, ref S[1385]), J.Get(s_488, N.slot1, ref S[1386]));
J.Set(s_488, N.slot1, ref S[1387], J.At(t165, 0d));
J.Set(s_488, N.slot2, ref S[1388], J.At(t165, 1d));
}
_ = M_audio.sfx_20((Val)("ui"), 1d);
}
return default(Val);
}
Val other_489 = ((which_487 == 1d) ? J.Get(s_488, N.slot2, ref S[1389]) : J.Get(s_488, N.slot1, ref S[1390]));
Val cur_490 = ((which_487 == 1d) ? J.Get(s_488, N.slot1, ref S[1391]) : J.Get(s_488, N.slot2, ref S[1392]));
double i_491 = J.N(J.M(J.Get(s_488, N.wisps, ref S[1393]), N.indexOf, ref S[1394], cur_490));
{ double n_492 = 0d;
for (; (n_492 < 4d); n_492++) { { _ = (i_491 = ((i_491 + 1d) % J.Len(J.Get(s_488, N.wisps, ref S[1395]))));
if (!J.Eq(J.At(J.Get(s_488, N.wisps, ref S[1396]), i_491), other_489)) { break;
}
} } }
if ((which_487 == 1d)) { _ = J.Set(s_488, N.slot1, ref S[1398], J.At(J.Get(s_488, N.wisps, ref S[1397]), i_491));
} else { _ = J.Set(s_488, N.slot2, ref S[1400], J.At(J.Get(s_488, N.wisps, ref S[1399]), i_491));
}
_ = M_audio.sfx_20((Val)("ui"), 1d);
_ = J.Set(J.GetK(J.Get(G_181, N.wisps, ref S[1403]), J.At(J.Get(s_488, N.wisps, ref S[1404]), i_491)), N.pulse, ref S[1405], 1d);
return default(Val);
}
public static Val blendLook_239(double dt_494) { Val lk_495 = M_levels.lookOf_16(J.Get(G_181, N.level, ref S[1406]));
double r_496 = (palInit_237 ? Lib.Min(1d, (dt_494 * 0.9d)) : 1d);
_ = (palInit_237 = true);
{ Arr t167 = J.It(PKEYS_230); for (int it167 = 0; it167 < t167.n; it167++) { Val k_499 = t167.a[it167];
{ { double i_500 = 0d;
for (; (i_500 < 2d); i_500++) { { _ = J.M(J.At(J.GetK(PAL_231, k_499), i_500), N.lerp, ref S[1407], J.M(cB_229, N.set, ref S[1408], J.At(J.GetK(lk_495, k_499), i_500)), r_496);
} } }
} } }
_ = (fogK_238 += ((J.Gn(lk_495, N.fogK, ref S[1409]) - fogK_238) * r_496));
_ = M_audio.setMusic_27(J.Get(lk_495, N.music, ref S[1410]));
_ = J.M(J.Get(M_shaders.SKY_27, N.asleepTop, ref S[1411]), N.copy, ref S[1412], J.At(J.Get(PAL_231, N.top, ref S[1413]), 0d));
_ = J.M(J.Get(M_shaders.SKY_27, N.awakeTop, ref S[1414]), N.copy, ref S[1415], J.At(J.Get(PAL_231, N.top, ref S[1416]), 1d));
_ = J.M(J.Get(M_shaders.SKY_27, N.asleepHor, ref S[1417]), N.copy, ref S[1418], J.At(J.Get(PAL_231, N.hor, ref S[1419]), 0d));
_ = J.M(J.Get(M_shaders.SKY_27, N.awakeHor, ref S[1420]), N.copy, ref S[1421], J.At(J.Get(PAL_231, N.hor, ref S[1422]), 1d));
_ = J.M(J.Get(J.Get(SEA_232, N.aCol, ref S[1423]), N.value, ref S[1424]), N.copy, ref S[1425], J.At(J.Get(PAL_231, N.sea, ref S[1426]), 0d));
_ = J.M(J.Get(J.Get(SEA_232, N.bCol, ref S[1427]), N.value, ref S[1428]), N.copy, ref S[1429], J.At(J.Get(PAL_231, N.sea, ref S[1430]), 1d));
Val a_497 = J.At(J.Get(PAL_231, N.sea, ref S[1431]), 0d);
Val b_498 = J.At(J.Get(PAL_231, N.sea, ref S[1432]), 1d);
_ = J.M(J.Get(J.Get(SEA_232, N.aSh, ref S[1433]), N.value, ref S[1434]), N.setRGB, ref S[1435], (J.Gn(a_497, N.r, ref S[1436]) * J.N(J.At(shRA_235, 0d))), (J.N(J.Get(a_497, N.g, ref S[1437])) * J.N(J.At(shRA_235, 1d))), (J.N(J.Get(a_497, N.b, ref S[1438])) * J.N(J.At(shRA_235, 2d))));
_ = J.M(J.Get(J.Get(SEA_232, N.bSh, ref S[1439]), N.value, ref S[1440]), N.setRGB, ref S[1441], (J.Gn(b_498, N.r, ref S[1442]) * J.N(J.At(shRB_236, 0d))), (J.N(J.Get(b_498, N.g, ref S[1443])) * J.N(J.At(shRB_236, 1d))), (J.N(J.Get(b_498, N.b, ref S[1444])) * J.N(J.At(shRB_236, 2d))));
return default(Val);
}
public static Val updateWeather_245(double dt_501) { if (((!J.Eq(J.Get(G_181, N.mode, ref S[1445]), (Val)("play")) || J.T(J.Get(G_181, N.ferry, ref S[1446]))) || J.T(J.Get(J.Get(G_181, N.voyage, ref S[1447]), N.travel, ref S[1448])))) { return default(Val);
}
Val lk_502 = M_levels.lookOf_16(J.Get(G_181, N.level, ref S[1449]));
double k_503 = J.Gn(G_181, N.warm, ref S[1450]);
Val p_504 = J.Get(J.Get(G_181, N.player, ref S[1451]), N.pos, ref S[1452]);
double R_505(double a_507) => (((Lib.Random() * 2d) - 1d) * a_507);
Val per_506 = (J.T(out Val t168, J.GetK(J.O(L31, (26d * (1d - ((0.5d * J.Len(J.M((J.T(out Val t169, (J.NN(out Val t170, J.Get(J.Get(G_181, N.state, ref S[1453]), N.cinder, ref S[1454])) ? J.Get(t170, N.vents, ref S[1455]) : default(Val))) ? t169 : J.A()), N.filter, ref S[1456], Lib.g_Boolean))) / 3d))), 16d, (110d * (1d - (0.75d * k_503))), 34d, 10d, (40d * (1d - k_503)), 12d, 20d, 18d, ((40d * (1d - (0.6d * k_503))) * (J.T((J.NN(out Val t171, J.Get(G_181, N.rime, ref S[1457])) ? J.Get(t171, N.gusting, ref S[1458]) : default(Val))) ? 3d : 1d))), J.Get(lk_502, N.weather, ref S[1459]))) ? t168 : (Val)(0d));
_ = (wxAcc_243 += ((J.N(per_506) * J.N(J.Get(WX_240, N.rate, ref S[1460]))) * dt_501));
{ for (; (wxAcc_243 >= 1d); wxAcc_243--) { { { Val t172 = J.Get(lk_502, N.weather, ref S[1461]);
if (J.Eq(t172, (Val)("embers"))) goto Lt172_0;
if (J.Eq(t172, (Val)("rain"))) goto Lt172_1;
if (J.Eq(t172, (Val)("wind"))) goto Lt172_2;
if (J.Eq(t172, (Val)("fireflies"))) goto Lt172_3;
if (J.Eq(t172, (Val)("storm"))) goto Lt172_4;
if (J.Eq(t172, (Val)("spray"))) goto Lt172_5;
if (J.Eq(t172, (Val)("leaves"))) goto Lt172_6;
if (J.Eq(t172, (Val)("pollen"))) goto Lt172_7;
if (J.Eq(t172, (Val)("snow"))) goto Lt172_8;
if (J.Eq(t172, (Val)("ash"))) goto Lt172_9;
goto Lt172;
Lt172_0: ;
if ((k_503 < 0.5d)) { _ = M_fx.spawn_19(J.M(wp_242, N.set, ref S[1462], (J.Xn(p_504, ref S[1463]) + R_505(18d)), ((J.Yn(p_504, ref S[1464]) - 1d) + (Lib.Random() * 6d)), (J.Zn(p_504, ref S[1465]) + R_505(18d))), J.M(wv_241, N.set, ref S[1466], R_505(0.6d), (0.9d + (Lib.Random() * 0.8d)), R_505(0.6d)), J.O(L32, 16747066d, 3.2d, 0.22d, 0.1d));
} else { _ = M_fx.spawn_19(J.M(wp_242, N.set, ref S[1467], (J.Xn(p_504, ref S[1468]) + R_505(18d)), ((J.Yn(p_504, ref S[1469]) + 6d) + (Lib.Random() * 6d)), (J.Zn(p_504, ref S[1470]) + R_505(18d))), J.M(wv_241, N.set, ref S[1471], (0.8d + R_505(0.5d)), (-1.1d), R_505(0.5d)), J.O(L32, ((Lib.Random() < 0.5d) ? 14712876d : 15905856d), 5d, 0.32d, 0.05d));
}
goto Lt172;
Lt172_1: ;
_ = M_fx.spawn_19(J.M(wp_242, N.set, ref S[1472], (J.Xn(p_504, ref S[1473]) + R_505(16d)), ((J.Yn(p_504, ref S[1474]) + 12d) + (Lib.Random() * 4d)), (J.Zn(p_504, ref S[1475]) + R_505(16d))), J.M(wv_241, N.set, ref S[1476], 1.2d, (-24d), 0.4d), J.O(L32, 10334918d, 0.8d, 0.11d, 0d));
goto Lt172;
Lt172_2: ;
_ = M_fx.spawn_19(J.M(wp_242, N.set, ref S[1477], ((J.Xn(p_504, ref S[1478]) - 16d) + R_505(4d)), (J.Yn(p_504, ref S[1479]) + (Lib.Random() * 9d)), (J.Zn(p_504, ref S[1480]) + R_505(18d))), J.M(wv_241, N.set, ref S[1481], (17d + R_505(3d)), 0.4d, 2.5d), J.O(L32, 15660799d, 1.8d, 0.13d, 0d));
goto Lt172;
Lt172_3: ;
_ = M_fx.spawn_19(J.M(wp_242, N.set, ref S[1482], (J.Xn(p_504, ref S[1483]) + R_505(14d)), ((J.Yn(p_504, ref S[1484]) + 0.3d) + (Lib.Random() * 3.5d)), (J.Zn(p_504, ref S[1485]) + R_505(14d))), J.M(wv_241, N.set, ref S[1486], R_505(0.5d), R_505(0.3d), R_505(0.5d)), J.O(L32, ((k_503 > 0.5d) ? 16754904d : 13959018d), 4.5d, 0.28d, 0d));
goto Lt172;
Lt172_4: ;
_ = M_fx.spawn_19(J.M(wp_242, N.set, ref S[1487], ((J.Xn(p_504, ref S[1488]) - 14d) + R_505(4d)), (J.Yn(p_504, ref S[1489]) + (Lib.Random() * 10d)), (J.Zn(p_504, ref S[1490]) + R_505(16d))), J.M(wv_241, N.set, ref S[1491], (12d + R_505(3d)), (-3d), 1.5d), J.O(L32, 12102872d, 1.6d, 0.12d, 0d));
goto Lt172;
Lt172_5: ;
_ = M_fx.spawn_19(J.M(wp_242, N.set, ref S[1492], (J.Xn(p_504, ref S[1493]) + R_505(18d)), ((J.Yn(p_504, ref S[1494]) - 0.5d) + (Lib.Random() * 3d)), (J.Zn(p_504, ref S[1495]) + R_505(18d))), J.M(wv_241, N.set, ref S[1496], (1.2d + R_505(0.4d)), (0.3d + R_505(0.2d)), (0.4d + R_505(0.3d))), J.O(L32, ((k_503 > 0.5d) ? 16773832d : 14677247d), 3d, 0.18d, 0.05d));
goto Lt172;
Lt172_6: ;
_ = M_fx.spawn_19(J.M(wp_242, N.set, ref S[1497], ((J.Xn(p_504, ref S[1498]) + R_505(18d)) - 6d), ((J.Yn(p_504, ref S[1499]) + 5d) + (Lib.Random() * 7d)), (J.Zn(p_504, ref S[1500]) + R_505(18d))), J.M(wv_241, N.set, ref S[1501], (2.2d + R_505(0.8d)), ((-1.3d) - (Lib.Random() * 0.4d)), (0.6d + R_505(0.6d))), J.O(L32, J.At(J.A(14711338d, 14196784d, 13126186d, 11557416d), Math.Floor((Lib.Random() * 4d))), 5d, 0.28d, 0.04d));
goto Lt172;
Lt172_7: ;
_ = M_fx.spawn_19(J.M(wp_242, N.set, ref S[1502], (J.Xn(p_504, ref S[1503]) + R_505(16d)), (J.Yn(p_504, ref S[1504]) + (Lib.Random() * 6d)), (J.Zn(p_504, ref S[1505]) + R_505(16d))), J.M(wv_241, N.set, ref S[1506], R_505(0.4d), (0.15d + R_505(0.2d)), R_505(0.4d)), J.O(L32, ((k_503 > 0.5d) ? 16769674d : 14209184d), 6d, 0.2d, 0.05d));
goto Lt172;
Lt172_8: ;
{ Val gst_508 = (J.NN(out Val t173, J.Get(G_181, N.rime, ref S[1507])) ? J.Get(t173, N.gusting, ref S[1508]) : default(Val));
_ = M_fx.spawn_19(J.M(wp_242, N.set, ref S[1509], (J.Xn(p_504, ref S[1510]) + R_505(18d)), ((J.Yn(p_504, ref S[1511]) + 2d) + (Lib.Random() * 9d)), ((J.Zn(p_504, ref S[1512]) + R_505(18d)) - (J.T(gst_508) ? 10d : 0d))), J.M(wv_241, N.set, ref S[1513], (0.4d + R_505(0.3d)), (J.T(gst_508) ? (-2d) : ((-1.4d) - (Lib.Random() * 0.4d))), (J.T(gst_508) ? (15d + R_505(3d)) : R_505(0.3d))), J.O(L32, (((k_503 > 0.5d) && (Lib.Random() < 0.3d)) ? 13172712d : 16054527d), (J.T(gst_508) ? 2d : 7d), (J.T(gst_508) ? 0.18d : 0.26d), 0.02d));
goto Lt172;
}
Lt172_9: ;
if ((k_503 < 0.5d)) { _ = M_fx.spawn_19(J.M(wp_242, N.set, ref S[1514], (J.Xn(p_504, ref S[1515]) + R_505(18d)), ((J.Yn(p_504, ref S[1516]) + 4d) + (Lib.Random() * 8d)), (J.Zn(p_504, ref S[1517]) + R_505(18d))), J.M(wv_241, N.set, ref S[1518], (0.6d + R_505(0.4d)), ((-0.7d) - (Lib.Random() * 0.5d)), R_505(0.4d)), J.O(L32, ((Lib.Random() < 0.8d) ? 8023664d : 16747066d), 6d, 0.24d, 0.05d));
} else { _ = M_fx.spawn_19(J.M(wp_242, N.set, ref S[1519], (J.Xn(p_504, ref S[1520]) + R_505(16d)), ((J.Yn(p_504, ref S[1521]) - 0.5d) + (Lib.Random() * 3d)), (J.Zn(p_504, ref S[1522]) + R_505(16d))), J.M(wv_241, N.set, ref S[1523], R_505(0.3d), (0.5d + (Lib.Random() * 0.5d)), R_505(0.3d)), J.O(L32, ((Lib.Random() < 0.5d) ? 13150463d : 16763024d), 4d, 0.2d, 0.1d));
}
goto Lt172;
Lt172: ; }
} } }
if (((J.Eq(J.Get(lk_502, N.weather, ref S[1524]), (Val)("storm")) && (k_503 < 0.5d)) && ((boltT_244 = (boltT_244 - dt_501)) <= 0d))) { _ = (boltT_244 = (7d + (Lib.Random() * 9d)));
_ = J.M(M_ui.ui_15, N.flash, ref S[1525], 0.22d, "#dfe2ff");
_ = M_audio.sfx_20((Val)("thunder"), 0.8d);
}
return default(Val);
}
public static Val updateLook_246(double dt_509) { Val pl_511 = default(Val);
_ = blendLook_239(dt_509);
_ = updateWeather_245(dt_509);
Val s_510 = J.Get(G_181, N.state, ref S[1526]);
pl_511 = J.Get(G_181, N.player, ref S[1527]);
Val L_512 = J.Get(J.Get(M_shaders.U_3, N.uLit, ref S[1528]), N.value, ref S[1529]);
double bubble_513 = (J.N(J.Add(J.At(J.A(0d, 7d, 8.5d, 10d, 11d), J.Len(J.Get(s_510, N.wisps, ref S[1530]))), (Val)(((J.T(J.Get(J.Get(s_510, N.up, ref S[1531]), N.light, ref S[1532])) && J.T(J.Len(J.Get(s_510, N.wisps, ref S[1533])))) ? 3.5d : 0d)))) * (J.T((J.NN(out Val t174, J.Get(G_181, N.charms, ref S[1534])) ? J.M(t174, N.on, ref S[1535], "fleece") : default(Val))) ? 1.6d : 1d));
{ Arr t175 = J.Walk(J.Get(G_181, N.lampsOf, ref S[1536])); for (int it175 = 0; it175 < t175.n; it175++) { string id_521 = J.S(t175.a[it175]);
{ { Arr t176 = J.It(J.GetK(J.Get(G_181, N.lampsOf, ref S[1537]), id_521)); for (int it176 = 0; it176 < t176.n; it176++) { Val b_522 = t176.a[it176];
{ _ = J.Set(J.Get(b_522, N.beacon, ref S[1540]), N.visible, ref S[1541], !J.T(J.GetK(s_510, J.Get(J.GetK(ISLE_182, id_521), N.flag, ref S[1539]))));
} } }
} } }
_ = J.Set(G_181, N.bubble, ref S[1545], J.Add((J.NN(out Val t178, J.Get(G_181, N.bubble, ref S[1542])) ? t178 : (Val)(0d)), (Val)((((bubble_513 * (1d - (0.55d * J.N(J.Get(G_181, N.dark, ref S[1543]))))) - J.N((J.NN(out Val t179, J.Get(G_181, N.bubble, ref S[1544])) ? t179 : (Val)(0d)))) * Lib.Min(1d, (dt_509 * 1.5d))))));
_ = J.M(J.At(L_512, 0d), N.set, ref S[1546], J.X(J.Get(pl_511, N.pos, ref S[1547]), ref S[1548]), (J.Yn(J.Get(pl_511, N.pos, ref S[1549]), ref S[1550]) + 1d), J.Z(J.Get(pl_511, N.pos, ref S[1551]), ref S[1552]), J.Get(G_181, N.bubble, ref S[1553]));
{ double d2_523(Val b_526) => (Math.Pow((J.Xn(J.Get(b_526, N.pos, ref S[1554]), ref S[1555]) - J.Xn(J.Get(pl_511, N.pos, ref S[1556]), ref S[1557])), 2d) + Math.Pow((J.Zn(J.Get(b_526, N.pos, ref S[1558]), ref S[1559]) - J.Zn(J.Get(pl_511, N.pos, ref S[1560]), ref S[1561])), 2d));
Val near_524 = J.M(J.M(J.Get(G_181, N.allLamps, ref S[1562]), N.filter, ref S[1563], J.F1((_159, b_527) => J.Get(b_527, N.lit, ref S[1564]))), N.sort, ref S[1565], J.F2((_160, a_528, b_529) => (Val)((d2_523(a_528) - d2_523(b_529)))));
{ double i_530 = 0d;
for (; (i_530 < 4d); i_530++) { { Val b_531 = J.At(near_524, i_530);
if (J.T(b_531)) { _ = J.M(J.At(L_512, (1d + i_530)), N.set, ref S[1566], J.X(J.Get(b_531, N.pos, ref S[1567]), ref S[1568]), (J.Yn(J.Get(b_531, N.pos, ref S[1569]), ref S[1570]) + 2d), J.Z(J.Get(b_531, N.pos, ref S[1571]), ref S[1572]), (J.T(J.Get(b_531, N.arena, ref S[1573])) ? (Val)((J.N(J.Get(b_531, N.radius, ref S[1574])) * 0.6d)) : J.Get(b_531, N.radius, ref S[1575])));
} else { _ = J.Set(J.At(L_512, (1d + i_530)), N.w, ref S[1576], 0d);
}
} } }
Val awake_525 = J.M(J.M(J.M(G_181, N.hearts, ref S[1577]), N.filter, ref S[1578], J.F1((_161, h_532) => (Val)((J.N(J.Get(h_532, N.wave, ref S[1580])) > 0d)))), N.sort, ref S[1581], J.F2((_162, a_533, b_534) => (Val)((d2_523(a_533) - d2_523(b_534)))));
{ double i_535 = 0d;
for (; (i_535 < 3d); i_535++) { { Val h_536 = J.At(awake_525, i_535);
if (J.T(h_536)) { _ = J.M(J.At(L_512, (7d + i_535)), N.set, ref S[1582], J.X(J.Get(h_536, N.pos, ref S[1583]), ref S[1584]), J.Y(J.Get(h_536, N.pos, ref S[1585]), ref S[1586]), J.Z(J.Get(h_536, N.pos, ref S[1587]), ref S[1588]), J.Get(h_536, N.wave, ref S[1589]));
} else { _ = J.Set(J.At(L_512, (7d + i_535)), N.w, ref S[1590], 0d);
}
} } }
}
if (J.T(J.Get(s_510, N.lighthouse, ref S[1591]))) { _ = J.Set(G_181, N.lhGrow, ref S[1593], Lib.Min(1d, ((J.NN(out Val t182, J.Get(G_181, N.lhGrow, ref S[1592])) ? J.N(t182) : 1d) + (dt_509 * 0.3d))));
Val lp_537 = J.Get(J.Get(M_world.world_156, N.lighthouse, ref S[1594]), N.position, ref S[1595]);
_ = J.M(J.At(L_512, 5d), N.set, ref S[1596], J.X(lp_537, ref S[1597]), J.Y(lp_537, ref S[1598]), J.Z(lp_537, ref S[1599]), (34d * J.Gn(G_181, N.lhGrow, ref S[1600])));
}
Val w_514 = J.At(J.Get(J.Get(G_181, N.spells, ref S[1601]), N.whirls, ref S[1602]), 0d);
if (J.T(w_514)) { _ = J.M(J.At(L_512, 6d), N.set, ref S[1603], J.X(J.Get(w_514, N.pos, ref S[1604]), ref S[1605]), (J.Yn(J.Get(w_514, N.pos, ref S[1606]), ref S[1607]) + 3d), J.Z(J.Get(w_514, N.pos, ref S[1608]), ref S[1609]), (9d * Lib.Min(1d, J.Gn(w_514, N.life, ref S[1610]))));
} else { _ = J.Set(J.At(L_512, 6d), N.w, ref S[1611], 0d);
}
{ Arr t184 = J.It(J.Get(G_181, N.arenaLamps, ref S[1612])); for (int it184 = 0; it184 < t184.n; it184++) { Val b_538 = t184.a[it184];
{ _ = J.Set(J.Get(b_538, N.beacon, ref S[1615]), N.visible, ref S[1616], !J.T(J.Get(s_510, N.heart3, ref S[1614])));
} } }
Val hd_515 = J.Get(J.Get(G_181, N.hush, ref S[1617]), N.dead, ref S[1618]);
_ = J.Set(J.Get(J.Get(G_181, N.heart3, ref S[1621]), N.crystal, ref S[1622]), N.visible, ref S[1623], hd_515);
_ = J.Set(J.Get(J.Get(G_181, N.heart3, ref S[1626]), N.glow, ref S[1627]), N.visible, ref S[1628], hd_515);
{ Arr t188 = J.It(J.Get(J.Get(G_181, N.heart3, ref S[1629]), N.shards, ref S[1630])); for (int it188 = 0; it188 < t188.n; it188++) { Val sh_539 = t188.a[it188];
{ _ = J.Set(sh_539, N.visible, ref S[1631], hd_515);
} } }
if ((((J.Gn(G_181, N.dawnT, ref S[1633]) > 0d) && (J.Set(G_181, N.dawnT, ref S[1637], (J.Gn(G_181, N.dawnT, ref S[1636]) - dt_509)) <= 0d)) && !J.T(J.Get(s_510, N.heart3, ref S[1638])))) { _ = wakeHeart_213("hush");
}
double sm_516(double a_540, Val b_541, double x_542) { double t_543 = Lib.Min(1d, Lib.Max(0d, ((x_542 - a_540) / (J.N(b_541) - a_540))));
return ((t_543 * t_543) * (3d - (2d * t_543)));
}
Val cover_517 = J.F1((_164, h_544) => (Val)(((J.N(J.Get(h_544, N.wave, ref S[1640])) > 1d) ? (1d - sm_516((J.N(J.Get(h_544, N.wave, ref S[1641])) - 14d), J.Add(J.Get(h_544, N.wave, ref S[1642]), (Val)(22d)), Lib.Hypot((J.Xn(J.Get(pl_511, N.pos, ref S[1643]), ref S[1644]) - J.Xn(J.Get(h_544, N.pos, ref S[1645]), ref S[1646])), (J.Zn(J.Get(pl_511, N.pos, ref S[1647]), ref S[1648]) - J.Zn(J.Get(h_544, N.pos, ref S[1649]), ref S[1650]))))) : 0d)));
Val want_518 = Lib.Math_maxN(J.A0().AddAll(J.M(J.M(G_181, N.hearts, ref S[1651]), N.map, ref S[1652], cover_517)).Add(J.Get(J.Get(M_shaders.U_3, N.uGlobal, ref S[1653]), N.value, ref S[1654])));
if (J.T(J.Get(s_510, N.lighthouse, ref S[1655]))) { _ = (want_518 = (Val)(Lib.Max(J.N(want_518), (0.7d * (1d - sm_516(22d, (Val)(48d), Lib.Hypot((J.Xn(J.Get(pl_511, N.pos, ref S[1656]), ref S[1657]) - J.Xn(J.Get(J.Get(M_world.world_156, N.lighthouse, ref S[1658]), N.position, ref S[1659]), ref S[1660])), (J.Zn(J.Get(pl_511, N.pos, ref S[1661]), ref S[1662]) - J.Zn(J.Get(J.Get(M_world.world_156, N.lighthouse, ref S[1663]), N.position, ref S[1664]), ref S[1665])))))))));
}
_ = J.Set(G_181, N.warm, ref S[1668], (J.Gn(G_181, N.warm, ref S[1666]) + ((J.N(want_518) - J.Gn(G_181, N.warm, ref S[1667])) * Lib.Min(1d, (dt_509 * 1.3d)))));
double k_519 = J.Gn(G_181, N.warm, ref S[1669]);
_ = J.Set(skyWarm_170, N.value, ref S[1670], k_519);
_ = M_audio.setAwake_12(((k_519 > 0.5d) ? 1d : 0d));
if ((((J.T(J.At(J.Get(s_510, N.springs, ref S[1671]), 0d)) && J.T(J.At(J.Get(s_510, N.springs, ref S[1672]), 1d))) && J.T(J.At(J.Get(s_510, N.springs, ref S[1673]), 2d))) && J.Lt(J.Get(M_world.LAKE_85, N.level, ref S[1676]), J.Get(M_world.LAKE_85, N.full, ref S[1677])))) { _ = J.Set(M_world.LAKE_85, N.level, ref S[1680], Lib.Min(J.N(J.Get(M_world.LAKE_85, N.full, ref S[1678])), J.N(J.Add(J.Get(M_world.LAKE_85, N.level, ref S[1679]), (Val)((dt_509 * 1.3d))))));
}
_ = J.Set(M_world.world_156, N.beamLock, ref S[1684], (J.T(out Val t189, (J.T(out Val t190, J.Get(s_510, N.heart, ref S[1681])) ? J.Get(s_510, N.lighthouse, ref S[1682]) : t190)) ? (Val)(!J.T(J.Get(s_510, N.heart2, ref S[1683]))) : t189));
_ = J.Set(G_181, N.dark, ref S[1689], J.Add(J.Get(G_181, N.dark, ref S[1685]), (Val)(((((J.Eq(J.Get(G_181, N.region, ref S[1686]), (Val)("dusk")) && !J.T(J.Get(s_510, N.heart5, ref S[1687]))) ? 1d : 0d) - J.N(J.Get(G_181, N.dark, ref S[1688]))) * Lib.Min(1d, (dt_509 * 0.9d))))));
Val dk_520 = J.Get(G_181, N.dark, ref S[1690]);
_ = J.Set(skyDim_171, N.value, ref S[1691], (1d - (0.82d * J.N(dk_520))));
_ = J.M(J.M(J.Get(J.Get(scene_162, N.fog, ref S[1692]), N.color, ref S[1693]), N.copy, ref S[1694], J.At(J.Get(PAL_231, N.fog, ref S[1695]), 0d)), N.lerp, ref S[1696], J.At(J.Get(PAL_231, N.fog, ref S[1697]), 1d), k_519);
_ = J.M(J.Get(J.Get(scene_162, N.fog, ref S[1698]), N.color, ref S[1699]), N.lerp, ref S[1700], J.M(cB_229, N.set, ref S[1701], 724246d), dk_520);
_ = J.Set(J.Get(scene_162, N.fog, ref S[1703]), N.near, ref S[1704], ((((60d + (k_519 * 50d)) * fogK_238) * (1d - J.N(dk_520))) + (7d * J.N(dk_520))));
_ = J.Set(J.Get(scene_162, N.fog, ref S[1706]), N.far, ref S[1707], ((((430d + (k_519 * 170d)) * Lib.Min(1.2d, fogK_238)) * (1d - J.N(dk_520))) + (52d * J.N(dk_520))));
_ = J.M(J.M(J.Get(hemi_165, N.color, ref S[1708]), N.copy, ref S[1709], J.At(J.Get(PAL_231, N.hemi, ref S[1710]), 0d)), N.lerp, ref S[1711], J.At(J.Get(PAL_231, N.hemi, ref S[1712]), 1d), k_519);
_ = J.M(J.M(J.Get(hemi_165, N.groundColor, ref S[1713]), N.set, ref S[1714], 3817301d), N.lerp, ref S[1715], J.M(cB_229, N.set, ref S[1716], 9071176d), k_519);
_ = J.Set(hemi_165, N.intensity, ref S[1717], ((2.6d - (k_519 * 0.5d)) * (1d - (0.7d * J.N(dk_520)))));
_ = J.Set(J.Get(M_shaders.U_3, N.uLight, ref S[1719]), N.value, ref S[1720], ((0.86d + (k_519 * 0.04d)) * (1d - (0.6d * J.N(dk_520)))));
_ = J.M(J.M(J.Get(sun_166, N.color, ref S[1721]), N.copy, ref S[1722], J.At(J.Get(PAL_231, N.sun, ref S[1723]), 0d)), N.lerp, ref S[1724], J.At(J.Get(PAL_231, N.sun, ref S[1725]), 1d), k_519);
_ = J.Set(sun_166, N.intensity, ref S[1726], ((3d + (k_519 * 1.3d)) * (1d - (0.8d * J.N(dk_520)))));
{ Arr t194 = J.It(J.Get(G_181, N.mills, ref S[1727])); for (int it194 = 0; it194 < t194.n; it194++) { Val m_545 = t194.a[it194];
{ if ((J.N(J.Get(m_545, N.spin, ref S[1729])) > 0.05d)) { _ = J.Set(m_545, N.spin, ref S[1731], (J.N(J.Get(m_545, N.spin, ref S[1730])) * Lib.Max(0d, (1d - (dt_509 * 0.11d)))));
{ Arr t195 = J.It(J.Get(m_545, N.blades, ref S[1732])); for (int it195 = 0; it195 < t195.n; it195++) { Val b_546 = t195.a[it195];
{ _ = J.Set(J.Tmp(out Val t196, J.Get(b_546, N.rotation, ref S[1733])), N.z, ref S[1736], (J.Zn(t196, ref S[1734]) + (J.N(J.Get(m_545, N.spin, ref S[1735])) * dt_509)));
} } }
}
} } }
{ double tx_547 = (84d / J.N(SH_169));
Val r_548 = J.M(J.M(shR_167, N.set, ref S[1737], J.Z(sunDir_164, ref S[1738]), 0d, (-J.Xn(sunDir_164, ref S[1739]))), N.normalize, ref S[1740]);
Val u_549 = J.M(shU_168, N.crossVectors, ref S[1741], sunDir_164, r_548);
Val c_550 = J.M(J.Get(J.Get(sun_166, N.target, ref S[1742]), N.position, ref S[1743]), N.copy, ref S[1744], J.Get(pl_511, N.pos, ref S[1745]));
double a_551 = J.N(J.M(c_550, N.dot, ref S[1746], r_548));
double b_552 = J.N(J.M(c_550, N.dot, ref S[1747], u_549));
_ = J.M(J.M(c_550, N.addScaledVector, ref S[1748], r_548, ((Lib.Round((a_551 / tx_547)) * tx_547) - a_551)), N.addScaledVector, ref S[1749], u_549, ((Lib.Round((b_552 / tx_547)) * tx_547) - b_552));
_ = J.M(J.M(J.Get(sun_166, N.position, ref S[1750]), N.copy, ref S[1751], c_550), N.addScaledVector, ref S[1752], sunDir_164, 90d);
}
if ((J.T(J.Get(M_world.world_156, N.windmill, ref S[1753])) && (J.Gn(G_181, N.millSpin, ref S[1755]) > 0.05d))) { _ = J.Set(G_181, N.millSpin, ref S[1757], (J.Gn(G_181, N.millSpin, ref S[1756]) * Lib.Max(0d, (1d - (dt_509 * 0.25d)))));
{ Arr t197 = J.It(J.Get(J.Get(J.Get(M_world.world_156, N.windmill, ref S[1758]), N.userData, ref S[1759]), N.blades, ref S[1760])); for (int it197 = 0; it197 < t197.n; it197++) { Val b_553 = t197.a[it197];
{ _ = J.Set(J.Tmp(out Val t198, J.Get(b_553, N.rotation, ref S[1761])), N.z, ref S[1764], (J.Zn(t198, ref S[1762]) + (J.Gn(G_181, N.millSpin, ref S[1763]) * dt_509)));
} } }
}
return default(Val);
}
public static Val update_247(double dt_554) { _ = J.Set(G_181, N.time, ref S[1766], J.Add(J.Get(G_181, N.time, ref S[1765]), (Val)(dt_554)));
_ = J.Set(J.Get(M_shaders.U_3, N.uTime, ref S[1769]), N.value, ref S[1770], J.Get(G_181, N.time, ref S[1768]));
if ((J.Eq(J.Get(G_181, N.mode, ref S[1771]), (Val)("play")) && !J.T(J.Get(J.Get(M_ui.ui_15, N.pause, ref S[1772]), N.open, ref S[1773])))) { _ = J.Set(J.Get(G_181, N.state, ref S[1777]), N.playSecs, ref S[1778], ((J.T(out double t201, J.Gn(J.Get(G_181, N.state, ref S[1775]), N.playSecs, ref S[1776])) ? t201 : 0d) + dt_554));
}
Val pl_555 = J.Get(G_181, N.player, ref S[1779]);
Val s_556 = J.Get(G_181, N.state, ref S[1780]);
if (J.Eq(J.Get(G_181, N.mode, ref S[1781]), (Val)("title"))) { _ = J.Set(G_181, N.dtLast, ref S[1782], dt_554);
_ = J.Set(cam_191, N.yaw, ref S[1784], (J.Gn(cam_191, N.yaw, ref S[1783]) + (dt_554 * 0.07d)));
_ = J.M(pl_555, N.update, ref S[1785], dt_554, J.O(L33, 0d, 0d, (Val)J.O0(), (Val)J.O0()), J.Get(cam_191, N.yaw, ref S[1786]), G_181);
_ = J.Set(G_181, N.camView, ref S[1788], titleView_263(J.Get(G_181, N.time, ref S[1787])));
if (J.T(J.Get(G_181, N.ready, ref S[1789]))) { _ = updateTitle_272(M_input.input_9);
}
} else if (J.T(J.Get(J.Get(G_181, N.voyage, ref S[1790]), N.map, ref S[1791]))) { _ = J.M(J.Get(G_181, N.voyage, ref S[1792]), N.updateMap, ref S[1793], dt_554);
_ = J.M(M_ui.ui_15, N.prompt, ref S[1794], Val.Null);
_ = M_audio.updateAudio_28();
return default(Val);
} else if (J.T(J.Get(J.Get(G_181, N.atlas, ref S[1795]), N.open, ref S[1796]))) { _ = J.M(J.Get(G_181, N.atlas, ref S[1797]), N.tick, ref S[1798], dt_554, M_input.input_9);
_ = J.M(M_ui.ui_15, N.prompt, ref S[1799], Val.Null);
_ = M_audio.updateAudio_28();
return default(Val);
} else if (J.T(J.Get(J.Get(M_ui.ui_15, N.pause, ref S[1800]), N.open, ref S[1801]))) { _ = J.M(M_ui.ui_15, N.updatePause, ref S[1802], M_input.input_9);
if ((J.T(J.Get(J.Get(M_input.input_9, N.pressed, ref S[1803]), N.back, ref S[1804])) && J.T(J.Get(J.Get(M_ui.ui_15, N.pause, ref S[1805]), N.onBack, ref S[1806])))) { _ = M_audio.sfx_20((Val)("ui"), 1d);
_ = J.M(J.Get(M_ui.ui_15, N.pause, ref S[1807]), N.onBack, ref S[1808]);
} else if ((J.T(J.Get(J.Get(M_input.input_9, N.pressed, ref S[1809]), N.pause, ref S[1810])) || J.T(J.Get(J.Get(M_input.input_9, N.pressed, ref S[1811]), N.back, ref S[1812])))) { _ = J.M(M_ui.ui_15, N.closePause, ref S[1813]);
}

return default(Val);
} else { if ((J.T(J.Get(J.Get(M_input.input_9, N.pressed, ref S[1814]), N.pause, ref S[1815])) && !J.T(J.Get(G_181, N.cut, ref S[1816])))) { _ = openPause_259(0d);
return default(Val);
}
if (((((J.T(J.Get(J.Get(M_input.input_9, N.pressed, ref S[1817]), N.map, ref S[1818])) && !J.T(J.Get(G_181, N.cut, ref S[1819]))) && !J.T(J.Get(G_181, N.ferry, ref S[1820]))) && !J.T(J.Get(J.Get(G_181, N.voyage, ref S[1821]), N.travel, ref S[1822]))) && !J.T(J.M(M_ui.ui_15, N.dialogueActive, ref S[1823])))) { _ = J.M(J.Get(G_181, N.atlas, ref S[1824]), N.show, ref S[1825]);
return default(Val);
}
if (J.T(J.Get(J.Get(M_input.input_9, N.pressed, ref S[1826]), N.call, ref S[1827]))) { _ = J.M(J.Get(G_181, N.ray, ref S[1828]), N.call, ref S[1829]);
}
Val talking_559 = J.M(M_ui.ui_15, N.dialogueActive, ref S[1830]);
_ = J.Set(pl_555, N.frozen, ref S[1840], (J.T(out Val t202, (J.T(out Val t203, (J.T(out Val t204, (J.T(out Val t205, (J.T(out Val t206, talking_559) ? t206 : (Val)(!!J.T(J.Get(G_181, N.cut, ref S[1831]))))) ? t205 : (Val)(!!J.T(J.Get(G_181, N.ferry, ref S[1832]))))) ? t204 : (Val)(!!J.T(J.Get(J.Get(G_181, N.voyage, ref S[1833]), N.travel, ref S[1834]))))) ? t203 : (Val)(!!J.T(J.Get(G_181, N.celeb, ref S[1835]))))) ? t202 : (Val)((J.Gn(J.Get(G_181, N.sun, ref S[1838]), N.giveT, ref S[1839]) > 0d))));
Val it_560 = Val.Null;
if (((((!J.T(talking_559) && !J.T(J.Get(G_181, N.cut, ref S[1841]))) && !J.T(J.Get(G_181, N.ferry, ref S[1842]))) && !J.T(J.Get(G_181, N.camView, ref S[1843]))) && !J.T(J.Get(J.Get(G_181, N.voyage, ref S[1844]), N.travel, ref S[1845])))) { _ = (it_560 = (J.T(J.Get(pl_555, N.grounded, ref S[1846])) ? findInteract_221() : Val.Null));
_ = J.M(M_ui.ui_15, N.prompt, ref S[1847], (J.T(it_560) ? J.Get(it_560, N.html, ref S[1848]) : Val.Null));
if ((J.T(it_560) && J.T(J.Get(J.Get(M_input.input_9, N.pressed, ref S[1849]), N.interact, ref S[1850])))) { _ = J.M(it_560, N.act, ref S[1851]);
_ = J.Set(J.Get(M_input.input_9, N.pressed, ref S[1853]), N.spell1, ref S[1854], false);
_ = J.Set(J.Get(M_input.input_9, N.pressed, ref S[1856]), N.confirm, ref S[1857], false);
_ = J.Set(J.Get(M_input.input_9, N.pressed, ref S[1859]), N.jump, ref S[1860], false);
}
} else { _ = J.M(M_ui.ui_15, N.prompt, ref S[1861], Val.Null);
}
if ((!J.T(J.Get(pl_555, N.frozen, ref S[1862])) && !J.T(J.M(M_ui.ui_15, N.dialogueActive, ref S[1863])))) { if (J.T(J.Get(J.Get(M_input.input_9, N.pressed, ref S[1864]), N.swap1, ref S[1865]))) { _ = cycleSlot_227(1d);
}
if (J.T(J.Get(J.Get(M_input.input_9, N.pressed, ref S[1866]), N.swap2, ref S[1867]))) { _ = cycleSlot_227(2d);
}
if ((!J.T(it_560) || !J.T(J.Get(M_input.input_9, N.usingPad, ref S[1868])))) { if ((J.T(J.Get(J.Get(M_input.input_9, N.pressed, ref S[1869]), N.spell1, ref S[1870])) && J.T(J.Get(s_556, N.slot1, ref S[1871])))) { _ = castSlot_249("X", J.Get(s_556, N.slot1, ref S[1872]));
}
}
if ((J.T(J.Get(J.Get(M_input.input_9, N.pressed, ref S[1873]), N.spell2, ref S[1874])) && J.T(J.Get(s_556, N.slot2, ref S[1875])))) { _ = castSlot_249("Y", J.Get(s_556, N.slot2, ref S[1876]));
}
if (J.T(J.Get(J.Get(M_input.input_9, N.pressed, ref S[1877]), N.combo, ref S[1878]))) { if ((J.T(J.Get(s_556, N.slot1, ref S[1879])) && J.T(J.Get(s_556, N.slot2, ref S[1880])))) { if (J.T(J.M(J.Get(G_181, N.spells, ref S[1881]), N.combo, ref S[1882], J.Get(s_556, N.slot1, ref S[1883]), J.Get(s_556, N.slot2, ref S[1884])))) { _ = popSlot_248("RT");
}
} else if (J.T(J.Get(s_556, N.slot1, ref S[1885]))) { _ = castSlot_249("X", J.Get(s_556, N.slot1, ref S[1886]));
}

}
}
_ = J.M(J.Get(G_181, N.ray, ref S[1887]), N.update, ref S[1888], dt_554);
if (J.T(J.Get(J.Get(G_181, N.ray, ref S[1889]), N.riding, ref S[1890]))) { _ = J.M(J.Get(G_181, N.ray, ref S[1891]), N.ride, ref S[1892], dt_554, ((J.T(J.M(M_ui.ui_15, N.dialogueActive, ref S[1893])) || J.T(J.Get(G_181, N.cut, ref S[1894]))) ? J.O(L33, 0d, 0d, (Val)J.O0(), (Val)J.O0()) : M_input.input_9), cam_191);
} else if (J.T(J.Get(G_181, N.hang, ref S[1895]))) { _ = J.M(J.Get(G_181, N.hang, ref S[1896]), N.swing, ref S[1897], dt_554, ((J.T(J.M(M_ui.ui_15, N.dialogueActive, ref S[1898])) || J.T(J.Get(G_181, N.cut, ref S[1899]))) ? J.O(L33, 0d, 0d, (Val)J.O0(), (Val)J.O0()) : M_input.input_9), cam_191);
} else { _ = J.M(pl_555, N.update, ref S[1900], dt_554, (J.T(J.M(M_ui.ui_15, N.dialogueActive, ref S[1901])) ? J.O(L33, 0d, 0d, (Val)J.O0(), (Val)J.O0()) : M_input.input_9), J.Get(cam_191, N.yaw, ref S[1902]), G_181);
}

if (J.T(J.Get(G_181, N.cut, ref S[1903]))) { _ = updateCutscene_215(dt_554);
}
if (J.T(J.Get(G_181, N.ferry, ref S[1904]))) { _ = updateFerry_226(dt_554);
}
if ((J.Yn(J.Get(pl_555, N.pos, ref S[1911]), ref S[1912]) < (J.Eq(J.Get(G_181, N.level, ref S[1913]), (Val)("moon")) ? (J.Yn(M_world.MOON_40, ref S[1914]) - 75d) : (J.Eq(J.Get(G_181, N.level, ref S[1915]), (Val)("sun")) ? (J.Yn(M_world.SUN_65, ref S[1916]) - 40d) : (-34d))))) { _ = M_audio.sfx_20((Val)("fall"), 1d);
if ((J.T((J.NN(out Val t210, J.Get(J.Get(G_181, N.state, ref S[1917]), N.bell, ref S[1918])) ? J.Get(t210, N.done, ref S[1919]) : default(Val))) && ((J.N(J.Get(G_181, N.time, ref S[1922])) - J.N((J.NN(out Val t212, J.Get(G_181, N.wardT, ref S[1923])) ? t212 : (Val)((-99d))))) > 20d))) { _ = J.Set(G_181, N.wardT, ref S[1925], J.Get(G_181, N.time, ref S[1924]));
_ = J.M(M_ui.ui_15, N.hint, ref S[1926], "The Bubble Ward caught you.", 3d);
} else { _ = J.Set(pl_555, N.hp, ref S[1928], (J.Gn(pl_555, N.hp, ref S[1927]) - 1d));
}
_ = respawn_197((J.Gn(pl_555, N.hp, ref S[1930]) <= 0d));
} else if ((J.Gn(pl_555, N.hp, ref S[1932]) <= 0d)) { _ = respawn_197(true);
}

_ = J.Set(G_181, N.region, ref S[1940], (J.T(out Val t213, M_world.regionAt_124(J.Xn(J.Get(pl_555, N.pos, ref S[1933]), ref S[1934]), J.Zn(J.Get(pl_555, N.pos, ref S[1935]), ref S[1936]), J.Y(J.Get(pl_555, N.pos, ref S[1937]), ref S[1938]))) ? t213 : J.Get(G_181, N.region, ref S[1939])));
if (((!J.T(J.Get(G_181, N.ferry, ref S[1941])) && !J.T(J.Get(J.Get(G_181, N.voyage, ref S[1942]), N.travel, ref S[1943]))) && !J.Eq(M_levels.levelFor_14(J.Get(G_181, N.region, ref S[1944])), J.Get(G_181, N.level, ref S[1945])))) { _ = enterLevel_224(M_levels.levelFor_14(J.Get(G_181, N.region, ref S[1946])));
}
if ((((((J.T(J.Get(pl_555, N.grounded, ref S[1947])) && !J.T(J.Get(pl_555, N.standingOn, ref S[1948]))) && !J.T(J.Get(G_181, N.ferry, ref S[1949]))) && !J.Eq(J.Get(G_181, N.region, ref S[1950]), J.Get(s_556, N.checkpoint, ref S[1951]))) && J.T(J.GetK(SPAWN_196, J.Get(G_181, N.region, ref S[1952])))) && J.T(M_world.regionAt_124(J.Xn(J.Get(pl_555, N.pos, ref S[1953]), ref S[1954]), J.Zn(J.Get(pl_555, N.pos, ref S[1955]), ref S[1956]), J.Y(J.Get(pl_555, N.pos, ref S[1957]), ref S[1958]))))) { _ = J.Set(s_556, N.checkpoint, ref S[1960], J.Get(G_181, N.region, ref S[1959]));
_ = queueSave_188();
}
if (((((J.Eq(J.Get(G_181, N.region, ref S[1961]), (Val)("dusk")) && !J.T(J.Get(s_556, N.heart5, ref S[1962]))) && !J.T(J.Get(G_181, N.cut, ref S[1963]))) && !J.T(J.Get(G_181, N.ferry, ref S[1964]))) && !J.T(J.M(M_ui.ui_15, N.dialogueActive, ref S[1965])))) { Val wh_561 = J.At(J.Get(J.Get(G_181, N.spells, ref S[1966]), N.whirls, ref S[1967]), 0d);
Val safe_562 = (J.T(out Val t214, (J.T(out Val t215, J.M(G_181, N.inLight, ref S[1968], J.X(J.Get(pl_555, N.pos, ref S[1969]), ref S[1970]), J.Z(J.Get(pl_555, N.pos, ref S[1971]), ref S[1972]), (-1.5d))) ? t215 : (J.T(out Val t216, wh_561) ? (Val)((Lib.Hypot((J.Xn(J.Get(wh_561, N.pos, ref S[1981]), ref S[1982]) - J.Xn(J.Get(pl_555, N.pos, ref S[1983]), ref S[1984])), (J.Zn(J.Get(wh_561, N.pos, ref S[1985]), ref S[1986]) - J.Zn(J.Get(pl_555, N.pos, ref S[1987]), ref S[1988]))) < 8d)) : t216))) ? t214 : J.Get(G_181, N.peace, ref S[1989]));
_ = J.Set(G_181, N.darkT, ref S[1993], (J.T(safe_562) ? Lib.Max(0d, (J.Gn(G_181, N.darkT, ref S[1990]) - (dt_554 * 2.5d))) : (J.Gn(G_181, N.darkT, ref S[1991]) + (dt_554 * (J.T(out double t217, J.Gn(G_181, N.darkRate, ref S[1992])) ? t217 : 1d)))));
if ((J.Gn(G_181, N.darkT, ref S[1995]) > 3.4d)) { _ = J.Set(G_181, N.darkT, ref S[1996], 0.9d);
_ = J.Set(pl_555, N.hp, ref S[1998], (J.Gn(pl_555, N.hp, ref S[1997]) - 1d));
_ = M_audio.sfx_20((Val)("hurt"), 1d);
_ = M_input.rumble_8(0.7d, 0.4d, 250d);
_ = J.M(M_ui.ui_15, N.flash, ref S[1999], 0.4d, "#140a26");
_ = J.M(G_181, N.hintOnce, ref S[2000], "dark", "The dark of Duskmoor wears you down. Stay inside the glow of a lantern or a pyre.", 8d);
}
} else { _ = J.Set(G_181, N.darkT, ref S[2001], 0d);
}
_ = J.M(M_ui.ui_15, N.dark, ref S[2002], (J.Gn(G_181, N.darkT, ref S[2003]) / 3.4d));
if (J.Eq(J.Get(s_556, N.checkpoint, ref S[2004]), (Val)("main"))) { if (!J.T(J.Get(J.Get(s_556, N.seen, ref S[2005]), N.arrive, ref S[2006]))) { _ = J.Set(J.Get(s_556, N.seen, ref S[2008]), N.arrive, ref S[2009], 1d);
if (!J.T(J.Get(s_556, N.heart, ref S[2010]))) { _ = J.M(M_ui.ui_15, N.banner, ref S[2011], "a sleeping isle", "Emberfall", "Its colour is gone, but not for good");
}
}
}
if (((!J.T(J.Get(s_556, N.crown, ref S[2012])) && J.T(J.Get(G_181, N.blossom, ref S[2013]))) && (J.N(J.M(J.Get(pl_555, N.pos, ref S[2018]), N.distanceTo, ref S[2019], J.Get(J.Get(G_181, N.blossom, ref S[2020]), N.position, ref S[2021]))) < 2.4d))) { _ = J.Set(s_556, N.crown, ref S[2022], true);
_ = J.Set(s_556, N.maxHp, ref S[2024], (J.Gn(s_556, N.maxHp, ref S[2023]) + 1d));
_ = J.Set(pl_555, N.maxHp, ref S[2026], J.Get(s_556, N.maxHp, ref S[2025]));
_ = J.Set(pl_555, N.hp, ref S[2028], J.Get(s_556, N.maxHp, ref S[2027]));
_ = J.Set(J.Get(G_181, N.blossom, ref S[2030]), N.visible, ref S[2031], false);
_ = M_audio.sfx_20((Val)("wisp"), 1d);
_ = M_fx.burst_22(J.Get(J.Get(G_181, N.blossom, ref S[2032]), N.position, ref S[2033]), J.O(L6, 70d, 16752324d, 8d, 1.2d, 0.6d));
_ = J.M(M_ui.ui_15, N.banner, ref S[2034], "a secret in the sky", "Heart Blossom", "One more heart");
_ = J.M(G_181, N.addMotes, ref S[2035], 15d);
_ = save_189();
}
}



{ Arr t220 = J.Walk(J.Get(G_181, N.wisps, ref S[2036])); for (int it220 = 0; it220 < t220.n; it220++) { string k_563 = J.S(t220.a[it220]);
{ _ = J.M(J.GetK(J.Get(G_181, N.wisps, ref S[2037]), k_563), N.update, ref S[2038], dt_554, G_181);
} } }
_ = J.M(J.Get(G_181, N.motes, ref S[2039]), N.update, ref S[2040], dt_554, G_181);
{ Arr t221 = J.It(J.Get(G_181, N.braziers, ref S[2041])); for (int it221 = 0; it221 < t221.n; it221++) { Val b_564 = t221.a[it221];
{ _ = J.M(b_564, N.update, ref S[2042], dt_554, G_181);
} } }
{ Arr t222 = J.It(J.Get(G_181, N.brambles, ref S[2043])); for (int it222 = 0; it222 < t222.n; it222++) { Val b_565 = t222.a[it222];
{ _ = J.M(b_565, N.update, ref S[2044], dt_554, G_181);
} } }
{ Val all_566 = J.Get(G_181, N.gloomlings, ref S[2045]);
double turn_567 = J.Set(G_181, N.farTurn, ref S[2047], (double)(J.I((J.Gn(G_181, N.farTurn, ref S[2046]) + 1d)) & J.I(7d)));
{ double i_568 = 0d;
for (; (i_568 < J.Len(all_566)); i_568++) { { Val g_569 = J.At(all_566, i_568);
Val p_570 = J.Get(g_569, N.pos, ref S[2048]);
if (((!J.T(J.Get(g_569, N.dead, ref S[2049])) && !J.T(J.Get(g_569, N.air, ref S[2050]))) && ((Math.Abs((J.Xn(p_570, ref S[2057]) - J.Xn(J.Get(pl_555, N.pos, ref S[2058]), ref S[2059]))) + Math.Abs((J.Zn(p_570, ref S[2060]) - J.Zn(J.Get(pl_555, N.pos, ref S[2061]), ref S[2062])))) > 130d))) { if (((double)(J.I(i_568) & J.I(7d)) == turn_567)) { _ = J.M(g_569, N.update, ref S[2063], (dt_554 * 8d), G_181);
}
} else { _ = J.M(g_569, N.update, ref S[2064], dt_554, G_181);
}
} } }
}
{ Arr t223 = J.It(J.Get(G_181, N.springs, ref S[2065])); for (int it223 = 0; it223 < t223.n; it223++) { Val b_571 = t223.a[it223];
{ _ = J.M(b_571, N.update, ref S[2066], dt_554, G_181);
} } }
{ Arr t224 = J.It(J.Get(G_181, N.seeds, ref S[2067])); for (int it224 = 0; it224 < t224.n; it224++) { Val b_572 = t224.a[it224];
{ _ = J.M(b_572, N.update, ref S[2068], dt_554, G_181);
} } }
{ Arr t225 = J.It(J.Get(G_181, N.chimes, ref S[2069])); for (int it225 = 0; it225 < t225.n; it225++) { Val b_573 = t225.a[it225];
{ _ = J.M(b_573, N.update, ref S[2070], dt_554, G_181);
} } }
{ Arr t226 = J.It(J.Get(G_181, N.vents, ref S[2071])); for (int it226 = 0; it226 < t226.n; it226++) { Val b_574 = t226.a[it226];
{ _ = J.M(b_574, N.update, ref S[2072], dt_554, G_181);
} } }
{ Arr t227 = J.It(J.Get(G_181, N.pyres, ref S[2073])); for (int it227 = 0; it227 < t227.n; it227++) { Val b_575 = t227.a[it227];
{ _ = J.M(b_575, N.update, ref S[2074], dt_554, G_181);
} } }
{ Arr t228 = J.It(J.Get(G_181, N.lanterns, ref S[2075])); for (int it228 = 0; it228 < t228.n; it228++) { Val b_576 = t228.a[it228];
{ _ = J.M(b_576, N.update, ref S[2076], dt_554, G_181);
} } }
{ Arr t229 = J.It(J.Get(G_181, N.sparks, ref S[2077])); for (int it229 = 0; it229 < t229.n; it229++) { Val b_577 = t229.a[it229];
{ _ = J.M(b_577, N.update, ref S[2078], dt_554, G_181);
} } }
_ = J.M(J.Get(G_181, N.heart4, ref S[2079]), N.update, ref S[2080], dt_554, G_181);
_ = J.M(J.Get(G_181, N.heart5, ref S[2081]), N.update, ref S[2082], dt_554, G_181);
{ Arr t230 = J.It(J.Get(G_181, N.arenaLamps, ref S[2083])); for (int it230 = 0; it230 < t230.n; it230++) { Val b_578 = t230.a[it230];
{ _ = J.M(b_578, N.update, ref S[2084], dt_554, G_181);
} } }
_ = J.M(J.Get(G_181, N.heart3, ref S[2085]), N.update, ref S[2086], dt_554, G_181);
_ = J.M(J.Get(G_181, N.heart, ref S[2087]), N.update, ref S[2088], dt_554, G_181);
_ = J.M(J.Get(G_181, N.heart2, ref S[2089]), N.update, ref S[2090], dt_554, G_181);
_ = J.M(J.Get(G_181, N.keeper, ref S[2091]), N.update, ref S[2092], dt_554, G_181);
if (J.T(J.Get(G_181, N.orrin, ref S[2093]))) { _ = J.M(J.Get(G_181, N.orrin, ref S[2094]), N.update, ref S[2095], dt_554, G_181);
} else if ((J.T(J.Get(J.Get(G_181, N.state, ref S[2096]), N.sunEnd, ref S[2097])) && J.Eq(J.Get(G_181, N.level, ref S[2098]), (Val)("home")))) { _ = goHome_254();
}

_ = J.M(J.Get(G_181, N.quests, ref S[2099]), N.update, ref S[2100], dt_554);
_ = J.M(J.Get(G_181, N.missions, ref S[2101]), N.update, ref S[2102], dt_554);
_ = J.M(J.Get(G_181, N.wonders, ref S[2103]), N.update, ref S[2104], dt_554);
_ = J.M(J.Get(G_181, N.cinder, ref S[2105]), N.update, ref S[2106], dt_554);
_ = J.M(J.Get(G_181, N.cisles, ref S[2107]), N.update, ref S[2108], dt_554);
{ Arr t231 = J.It(J.Get(G_181, N.extras, ref S[2109])); for (int it231 = 0; it231 < t231.n; it231++) { Val m_579 = t231.a[it231];
{ _ = J.M(m_579, N.update, ref S[2110], dt_554);
} } }
_ = J.M(J.Get(G_181, N.voyage, ref S[2111]), N.update, ref S[2112], dt_554);
_ = J.M(J.Get(G_181, N.home, ref S[2113]), N.update, ref S[2114], dt_554);
_ = updateRoads_220(dt_554);
if (J.T(J.Get(G_181, N.pip, ref S[2115]))) { _ = J.M(J.Get(G_181, N.pip, ref S[2116]), N.update, ref S[2117], dt_554, G_181);
}
_ = J.M(J.Get(G_181, N.spells, ref S[2118]), N.update, ref S[2119], dt_554);
_ = M_world.updateWorld_165(dt_554, J.N(J.Get(G_181, N.time, ref S[2120])), J.Get(pl_555, N.pos, ref S[2121]));
if (J.T(J.Get(G_181, N.blossom, ref S[2122]))) { _ = J.Set(J.Tmp(out Val t232, J.Get(J.Get(G_181, N.blossom, ref S[2123]), N.rotation, ref S[2124])), N.y, ref S[2126], (J.Yn(t232, ref S[2125]) + dt_554));
_ = J.Set(J.Get(J.Get(G_181, N.blossom, ref S[2131]), N.position, ref S[2132]), N.y, ref S[2133], (J.Gn(G_181, N.blossomY, ref S[2129]) + (Lib.Sin((J.N(J.Get(G_181, N.time, ref S[2130])) * 2d)) * 0.2d)));
}
_ = M_fx.updateFx_23(dt_554);
_ = M_fx.tickBeacons_28(dt_554);
_ = updateLook_246(dt_554);
_ = updateCamera_195(dt_554, false);
{ Val f_580 = (J.T(out Val t234, (J.NN(out Val t235, J.Get(G_181, N.camView, ref S[2134])) ? J.Get(t235, N.fov, ref S[2135]) : default(Val))) ? t234 : (Val)(58d));
if (!J.Eq(J.Get(camera_163, N.fov, ref S[2136]), f_580)) { _ = J.Set(camera_163, N.fov, ref S[2137], f_580);
_ = J.M(camera_163, N.updateProjectionMatrix, ref S[2138]);
}
}
if (J.T(J.Get(G_181, N.camView, ref S[2139]))) { _ = J.M(J.Get(camera_163, N.position, ref S[2140]), N.copy, ref S[2141], J.Get(J.Get(G_181, N.camView, ref S[2142]), N.pos, ref S[2143]));
_ = J.M(camera_163, N.lookAt, ref S[2144], J.Get(J.Get(G_181, N.camView, ref S[2145]), N.at, ref S[2146]));
if (J.NN(out Val t236, J.Get(G_181, N.backdrop, ref S[2147]))) { _ = J.M(t236, N.update, ref S[2148], 0d); }
} else if (J.T(J.Get(G_181, N.celeb, ref S[2149]))) { Val c_581 = J.Get(G_181, N.celeb, ref S[2150]);
_ = J.Set(c_581, N.t, ref S[2152], J.Add(J.Get(c_581, N.t, ref S[2151]), (Val)(dt_554)));
double a_582 = ((J.Gn(pl_555, N.yaw, ref S[2153]) + 0.45d) - (J.N(J.Get(c_581, N.t, ref S[2154])) * 0.12d));
double R_583 = (6.2d - (Lib.Min(1d, J.N(J.Get(c_581, N.t, ref S[2155]))) * 1.2d));
Val p_584 = J.Get(pl_555, N.pos, ref S[2156]);
_ = J.M(J.Get(camera_163, N.position, ref S[2157]), N.set, ref S[2158], (J.Xn(p_584, ref S[2159]) + (Lib.Sin(a_582) * R_583)), (J.Yn(p_584, ref S[2160]) + 1.8d), (J.Zn(p_584, ref S[2161]) + (Lib.Cos(a_582) * R_583)));
_ = J.M(camera_163, N.lookAt, ref S[2162], J.X(p_584, ref S[2163]), (J.Yn(p_584, ref S[2164]) + 1.2d), J.Z(p_584, ref S[2165]));
if (((J.N(J.Get(c_581, N.t, ref S[2167])) > 0.5d) && !J.T(J.Get(c_581, N.shown, ref S[2168])))) { _ = J.Set(c_581, N.shown, ref S[2169], true);
_ = J.M(M_ui.ui_15, N.banner, ref S[2170], string.Concat("<span style=\"font-family:var(--sc);font-weight:700;font-style:normal;font-size:4.4vh;color:#ffd25a\">", J.S(J.Get(c_581, N.small, ref S[2171])), "</span>"), J.Get(c_581, N.big, ref S[2172]), string.Concat("<span style=\"font-family:var(--disp);font-size:3.4vh\">", J.S(J.Get(c_581, N.sub, ref S[2173])), "</span>"));
}
if ((J.N(J.Get(c_581, N.t, ref S[2175])) > 4.2d)) { _ = J.Set(G_181, N.celeb, ref S[2176], Val.Null);
_ = J.Set(cam_191, N.yaw, ref S[2178], (J.Gn(pl_555, N.yaw, ref S[2177]) + Math.PI));
_ = J.M(M_ui.ui_15, N.showHud, ref S[2179], true);
}
} else if (((J.Gn(G_181, N.titleBlend, ref S[2181]) > 0d) && J.T(J.Get(TITLE_260, N.view, ref S[2182])))) { _ = J.Set(G_181, N.titleBlend, ref S[2184], Lib.Max(0d, (J.Gn(G_181, N.titleBlend, ref S[2183]) - (dt_554 / 1.6d))));
double k_585 = ((J.Gn(G_181, N.titleBlend, ref S[2185]) * J.Gn(G_181, N.titleBlend, ref S[2186])) * (3d - (2d * J.Gn(G_181, N.titleBlend, ref S[2187]))));
Val v_586 = J.Get(TITLE_260, N.view, ref S[2188]);
Val at_587 = J.M(J.M(J.M(camera_163, N.getWorldDirection, ref S[2189], (Val)new Three.Vector3()), N.multiplyScalar, ref S[2190], 10d), N.add, ref S[2191], J.Get(camera_163, N.position, ref S[2192]));
_ = J.M(J.Get(camera_163, N.position, ref S[2193]), N.lerp, ref S[2194], J.Get(v_586, N.pos, ref S[2195]), k_585);
_ = J.M(camera_163, N.lookAt, ref S[2196], J.M(at_587, N.lerp, ref S[2197], J.Get(v_586, N.at, ref S[2198]), k_585));
}


_ = J.M(J.Get(J.Get(M_shaders.U_3, N.uPlayer, ref S[2199]), N.value, ref S[2200]), N.copy, ref S[2201], J.Get(pl_555, N.pos, ref S[2202]));
if ((!J.T(J.Get(G_181, N.cut, ref S[2203])) && !J.T(J.Get(G_181, N.paused, ref S[2204])))) { _ = J.M(J.Get(G_181, N.charms, ref S[2205]), N.update, ref S[2206], dt_554);
}
_ = J.M(M_ui.ui_15, N.update, ref S[2207], dt_554, M_input.input_9);
_ = J.M(J.Get(G_181, N.atlas, ref S[2208]), N.update, ref S[2209], dt_554, (((!J.T(J.M(M_ui.ui_15, N.dialogueActive, ref S[2210])) && !J.T(J.Get(G_181, N.cut, ref S[2211]))) && !J.T(J.Get(G_181, N.camView, ref S[2212]))) && !J.T(J.Get(G_181, N.ferry, ref S[2213]))));
_ = J.M(M_ui.ui_15, N.hearts, ref S[2214], J.Get(pl_555, N.hp, ref S[2215]), J.Get(pl_555, N.maxHp, ref S[2216]));
{ Val ga_588 = (J.T(out Val t238, J.Get(J.Get(G_181, N.guardians, ref S[2217]), N.active, ref S[2218])) ? t238 : J.Get(J.Get(G_181, N.sun, ref S[2219]), N.active, ref S[2220]));
Val ch_589 = (J.NN(out Val t239, J.Get(G_181, N.missions, ref S[2221])) ? J.Get(t239, N.active, ref S[2222]) : default(Val));
if (J.T(ga_588)) { _ = J.M(M_ui.ui_15, N.boss, ref S[2223], J.Get(ga_588, N.frac, ref S[2224]), J.M(J.Get(ga_588, N.name, ref S[2225]), N.replace, ref S[2226], Lib.Regex("^the ", ""), "The "));
} else if (J.T(ch_589)) { _ = J.M(M_ui.ui_15, N.boss, ref S[2227], Lib.Max(0d, (J.Gn(ch_589, N.hp, ref S[2228]) / J.Gn(ch_589, N.maxHp, ref S[2229]))), J.Get(ch_589, N.name, ref S[2230]));
} else { _ = J.M(M_ui.ui_15, N.boss, ref S[2231], ((J.T(J.Get(J.Get(G_181, N.hush, ref S[2232]), N.dead, ref S[2233])) || J.Eq(J.Get(J.Get(G_181, N.hush, ref S[2234]), N.state, ref S[2235]), (Val)("sleep"))) ? Val.Null : (Val)((J.Gn(J.Get(G_181, N.hush, ref S[2236]), N.hp, ref S[2237]) / J.Gn(J.Get(G_181, N.hush, ref S[2238]), N.maxHp, ref S[2239])))));
}

}
Val sp_557 = J.Get(G_181, N.spells, ref S[2240]);
Val key_558 = ((J.T(J.Get(s_556, N.slot1, ref S[2241])) && J.T(J.Get(s_556, N.slot2, ref S[2242]))) ? M_spells.comboKey_16(J.Get(s_556, N.slot1, ref S[2243]), J.Get(s_556, N.slot2, ref S[2244])) : Val.Null);
_ = J.M(M_ui.ui_15, N.slots, ref S[2245], J.Get(s_556, N.slot1, ref S[2246]), J.Get(s_556, N.slot2, ref S[2247]), key_558, (J.T(J.Get(s_556, N.slot1, ref S[2248])) ? (J.N(J.GetK(J.Get(sp_557, N.cd, ref S[2249]), J.Get(s_556, N.slot1, ref S[2250]))) / J.N(J.GetK(M_spells.COOLDOWN_15, J.Get(s_556, N.slot1, ref S[2251])))) : 0d), (J.T(J.Get(s_556, N.slot2, ref S[2252])) ? (J.N(J.GetK(J.Get(sp_557, N.cd, ref S[2253]), J.Get(s_556, N.slot2, ref S[2254]))) / J.N(J.GetK(M_spells.COOLDOWN_15, J.Get(s_556, N.slot2, ref S[2255])))) : 0d), (J.N(J.Get(J.Get(sp_557, N.cd, ref S[2256]), N.combo, ref S[2257])) / J.N(J.Get(M_spells.COOLDOWN_15, N.combo, ref S[2258]))));
_ = M_audio.updateAudio_28();
if (((saveT_187 > 0d) && ((saveT_187 = (saveT_187 - dt_554)) <= 0d))) { _ = save_189();
}
return default(Val);
}
public static Val popSlot_248(string id_590) { Val e_591 = J.M(Lib.g_document, N.getElementById, ref S[2259], ("slot-" + id_590));
if (J.T(e_591)) { _ = J.M(J.Get(e_591, N.classList, ref S[2260]), N.remove, ref S[2261], "fire");
_ = J.Void(J.Get(e_591, N.offsetWidth, ref S[2262]));
_ = J.M(J.Get(e_591, N.classList, ref S[2263]), N.add, ref S[2264], "fire");
}
return default(Val);
}
public static Val castSlot_249(string id_592, Val kind_593) { if (J.T(J.M(J.Get(G_181, N.spells, ref S[2265]), N.cast, ref S[2266], kind_593))) { _ = popSlot_248(id_592);
}
return default(Val);
}
public static string endPage_250(Val lines_594, string facts_595) { return (J.S(J.M(J.M(lines_594, N.map, ref S[2267], J.F1((_169, l_596) => (Val)(string.Concat("<p class=\"pg-next\">", J.S(l_596), "</p>")))), N.join, ref S[2268], "")) + string.Concat("<p class=\"pg-foot\">", facts_595, "</p>"));
}
public static Val sunEnding_251() { Val s_597 = J.Get(G_181, N.state, ref S[2269]);
Val page_598 = J.F0((_171) => (Val)(endPage_250(J.A("Fed the sun. Trimmed the lamps. Sent the morning out to every world.", "A good day."), string.Concat(new string[] { J.S(J.M(J.Get(G_181, N.missions, ref S[2270]), N.count, ref S[2271])), " of ", J.S(J.M(J.Get(G_181, N.missions, ref S[2272]), N.total, ref S[2273])), " sun shards &nbsp;&middot;&nbsp; ", J.S(J.M(J.Get(G_181, N.quests, ref S[2274]), N.count, ref S[2275])), " of ", J.S(J.Len(J.Get(J.Get(G_181, N.quests, ref S[2276]), N.all, ref S[2277]))), " heart blossoms &nbsp;&middot;&nbsp; ", playTime_256(), "<br>Orrin is waiting at the ship. Thank you for playing." }))));
_ = J.Set(J.Get(M_shaders.U_3, N.uGlobal, ref S[2279]), N.value, ref S[2280], 1d);
_ = J.Set(s_597, N.sunEnd, ref S[2281], 1d);
_ = J.M(M_ui.ui_15, N.openPause, ref S[2282], J.A(J.O(L34, J.F0((_172) => (Val)("Take Orrin home")), J.F0((_173) => { _ = J.M(M_ui.ui_15, N.closePause, ref S[2283]);
_ = J.M(M_ui.ui_15, N.objective, ref S[2284], "Sail home", 12d);
return default(Val);
}), page_598)), "Morning", false);
_ = J.M(G_181, N.save, ref S[2285]);
return default(Val);
}
public static Val celebrate_252(Val small_599, Val big_600, Val sub_601) { Val pl_602 = J.Get(G_181, N.player, ref S[2286]);
_ = J.Set(G_181, N.celeb, ref S[2287], J.O(L35, 0d, small_599, big_600, sub_601));
_ = J.M(J.Get(pl_602, N.vel, ref S[2288]), N.set, ref S[2289], 0d, 0d, 0d);
_ = J.M(M_ui.ui_15, N.showHud, ref S[2290], false);
_ = J.M(pl_602, N.play, ref S[2291], "Cheer", 0.15d, true, 1d);
_ = J.Set(pl_602, N.lockT, ref S[2292], 4d);
_ = M_audio.sfx_20((Val)("fanfare"), 1d);
_ = M_input.rumble_8(0.6d, 0.4d, 300d);
_ = M_fx.burst_22(J.M(J.M(J.Get(pl_602, N.pos, ref S[2293]), N.clone, ref S[2294]), N.setY, ref S[2295], (J.Yn(J.Get(pl_602, N.pos, ref S[2296]), ref S[2297]) + 1.6d)), J.O(L6, 80d, 16765530d, 6d, 1.4d, 0.5d));
if (J.NN(out Val t241, J.Get(G_181, N.shake, ref S[2298]))) { _ = J.CS(t241, G_181, 0.15d); }
return default(Val);
}
public static Val goHome_254() { if ((!J.T(J.Get(J.Get(G_181, N.state, ref S[2299]), N.sunEnd, ref S[2300])) || J.T(J.Get(G_181, N.orrin, ref S[2301])))) { return default(Val);
}
_ = J.Set(G_181, N.orrin, ref S[2302], J.New((Val)M_entities.Keeper_89, "orrin", M_world.P_134((Val)("home"), (-4.6d), 1.6d, 0d), scene_162));
_ = J.Set(J.Get(J.Get(J.Get(G_181, N.orrin, ref S[2306]), N.model, ref S[2307]), N.userData, ref S[2308]), N.level, ref S[2309], "home");
_ = M_levels.placeNew_13(J.Get(J.Get(G_181, N.orrin, ref S[2310]), N.model, ref S[2311]));
return default(Val);
}
public static Val placeName_255(Val id_603) { return ((J.Eq(id_603, (Val)("home")) || !J.T(J.GetK(ISLE_182, id_603))) ? (Val)("Lantern Rest") : J.Get(J.GetK(ISLE_182, id_603), N.name, ref S[2312]));
}
public static string playTime_256() { double m_604 = Lib.Round(((J.T(out double t243, J.Gn(J.Get(G_181, N.state, ref S[2313]), N.playSecs, ref S[2314])) ? t243 : 0d) / 60d));
return ((m_604 >= 60d) ? string.Concat(J.S(Math.Floor((m_604 / 60d))), " h ", J.S((m_604 % 60d)), " min") : string.Concat(J.S(m_604), " min"));
}
public static string journeyPage_257() { Val s_605 = J.Get(G_181, N.state, ref S[2315]);
Val nx_606 = J.M(J.Get(G_181, N.atlas, ref S[2316]), N.next, ref S[2317]);
Val W_607 = (Val)J.O0().Put(N.wisp, "Wispwild").Put(N.cinder, "Cinderglass").Spread(Lib.Object_fromEntries(J.M(M_world.SOLO_64, N.map, ref S[2318], J.F1((_179, w_610) => J.A(w_610, J.Get(J.GetK(ISLE_182, w_610), N.name, ref S[2319]))))));
string frac_608(Val a_611, Val b_612) => (J.T(b_612) ? string.Concat(new string[] { "<span class=\"", (J.Ge(a_611, b_612) ? "ok" : (J.T(a_611) ? "" : "dim")), "\">", J.S(a_611), " / ", J.S(b_612), "</span>" }) : "<span class=\"dim\">&ndash;</span>");
string html_609 = ((J.T(nx_606) ? string.Concat("<div class=\"pg-next\">", J.S(J.M(J.Get(nx_606, N.t, ref S[2320]), N.replace, ref S[2321], Lib.Regex("&nbsp;", "g"), " ")), "</div>") : "") + string.Concat(new string[] { "<div class=\"pg-h\">Sun shards &nbsp;", J.S(J.M(J.Get(G_181, N.missions, ref S[2322]), N.count, ref S[2323])), " / ", J.S(J.M(J.Get(G_181, N.missions, ref S[2324]), N.total, ref S[2325])), "</div>" }));
{ Arr t244 = J.It(Lib.Object_keys(W_607)); for (int it244 = 0; it244 < t244.n; it244++) { Val w_613 = t244.a[it244];
{ Val ids_614 = J.M((J.Eq(w_613, (Val)("wisp")) ? J.A("home") : J.A()), N.concat, ref S[2326], J.M(ORDER_183, N.filter, ref S[2327], J.F1((_181, id_615) => (Val)((known_184(id_615) && J.Eq(J.C(M_atlas.worldOfLevel_15, id_615), w_613))))));
if ((!J.T(J.Len(ids_614)) || (!J.Eq(w_613, (Val)("wisp")) && !J.T(J.M(ids_614, N.some, ref S[2328], J.F1((_182, id_616) => (Val)(!J.Eq(id_616, (Val)("home"))))))))) { continue;
}
_ = (html_609 += string.Concat("<div class=\"pg-h\">", J.S(J.GetK(W_607, w_613)), "</div><table class=\"pg-t\"><tr><th>Isle</th><th>Heart</th><th class=\"n\">Blossoms</th><th class=\"n\">Sparklings</th></tr>"));
{ Arr t246 = J.It(ids_614); for (int it246 = 0; it246 < t246.n; it246++) { Val id_617 = t246.a[it246];
{ Val t247 = (J.Eq(id_617, (Val)("home")) ? J.A(0d, 0d) : J.M(J.Get(G_181, N.quests, ref S[2329]), N.countOn, ref S[2330], id_617));
Val ba_618 = J.At(t247, 0d);
Val bb_619 = J.At(t247, 1d);
Val sp_620 = J.M(J.Get(G_181, N.sparks, ref S[2331]), N.filter, ref S[2332], J.F1((_183, q_621) => (Val)(J.Eq(J.Get(q_621, N.isle, ref S[2333]), id_617))));
_ = (html_609 += string.Concat(new string[] { "<tr><td>", J.S(placeName_255(id_617)), "</td><td>", (J.Eq(id_617, (Val)("home")) ? "<span class=\"dim\">&ndash;</span>" : (J.T(J.GetK(s_605, J.Get(J.GetK(ISLE_182, id_617), N.flag, ref S[2334]))) ? "<span class=\"ok\">awake</span>" : "<span class=\"dim\">asleep</span>")), "</td><td class=\"n\">", frac_608(ba_618, bb_619), "</td><td class=\"n\">", frac_608((Val)(J.Len(J.M(sp_620, N.filter, ref S[2335], J.F1((_184, q_622) => J.Get(q_622, N.taken, ref S[2336]))))), (Val)(J.Len(sp_620))), "</td></tr>" }));
} } }
_ = (html_609 += "</table>");
} } }
return (html_609 + string.Concat(new string[] { "<div class=\"pg-foot\">", J.S(J.M(J.Get(G_181, N.home, ref S[2337]), N.journal, ref S[2338])), " &nbsp;&middot;&nbsp; Motes ", J.S(J.Get(s_605, N.motes, ref S[2339])), " &nbsp;&middot;&nbsp; ", J.S((M_quests.BLOSSOMS_PER_HEART_16 - (J.N(J.M(J.Get(G_181, N.quests, ref S[2340]), N.count, ref S[2341])) % M_quests.BLOSSOMS_PER_HEART_16))), " more blossoms for a heart</div>" }));
}
public static Val optionsMenu_258() { bool sure_623 = default(bool);
sure_623 = false;
_ = J.M(M_ui.ui_15, N.openPause, ref S[2342], J.A(J.O(L25, J.F0((_186) => (Val)(string.Concat("On-screen checklist: ", (J.Eq((J.NN(out Val t248, J.Get(J.Get(G_181, N.state, ref S[2343]), N.opt, ref S[2344])) ? J.Get(t248, N.track, ref S[2345]) : default(Val)), (Val)(0d)) ? "off" : "on")))), J.F0((_187) => { Val o_624 = J.Set(J.Get(G_181, N.state, ref S[2349]), N.opt, ref S[2350], (J.T(out Val t250, J.Get(J.Get(G_181, N.state, ref S[2347]), N.opt, ref S[2348])) ? t250 : (Val)J.O0()));
_ = J.Set(o_624, N.track, ref S[2352], ((J.Gn(o_624, N.track, ref S[2351]) == 0d) ? 1d : 0d));
_ = save_189();
return default(Val);
})), J.O(L25, J.F0((_188) => (Val)(string.Concat("Picture quality: ", J.S(J.At(QNAMES_159, quality_158)), " &nbsp;<small>(starts again)</small>"))), J.F0((_189) => { _ = J.M(Lib.g_localStorage, N.setItem, ref S[2353], QUALITY_KEY_148, ((quality_158 + 1d) % 3d));
_ = save_189();
_ = J.M(Lib.g_location, N.reload, ref S[2354]);
return default(Val);
})), J.O(L25, J.F0((_190) => (Val)((sure_623 ? string.Concat("Press again to erase Save ", J.S(slot_154)) : string.Concat("Erase Save ", J.S(slot_154), " and start over")))), J.F0((_191) => { if (!sure_623) { _ = (sure_623 = true);
return default(Val);
}
_ = J.M(Lib.g_localStorage, N.removeItem, ref S[2355], SAVE_KEY_155);
_ = openSlot_261(slot_154, false);
return default(Val);
})), J.O(L25, J.F0((_192) => (Val)("Back")), J.F0((_193) => openPause_259(6d)))), "Options");
_ = J.Set(J.Get(M_ui.ui_15, N.pause, ref S[2357]), N.onBack, ref S[2358], J.F0((_194) => openPause_259(6d)));
return default(Val);
}
public static Val openPause_259(double sel_625) { _ = J.M(M_ui.ui_15, N.openPause, ref S[2359], J.A(J.O(L25, J.F0((_196) => (Val)("Resume")), J.F0((_197) => J.M(M_ui.ui_15, N.closePause, ref S[2360]))), J.O(L25, J.F0((_198) => (Val)(string.Concat("Map &nbsp;", M_ui.VIEW_BTN_4, " ", M_ui.DPAD_UP_5))), J.F0((_199) => { _ = J.M(M_ui.ui_15, N.closePause, ref S[2361]);
_ = J.M(J.Get(G_181, N.atlas, ref S[2362]), N.show, ref S[2363]);
return default(Val);
})), J.O(L36, J.F0((_200) => (Val)("Journey")), journeyPage_257_v), J.O(L36, J.F0((_201) => (Val)("Story")), J.F0((_202) => J.M(J.Get(G_181, N.story, ref S[2364]), N.page, ref S[2365]))), J.O(L36, J.F0((_203) => (Val)("Wisps")), J.F0((_204) => J.M(J.Get(G_181, N.bond, ref S[2366]), N.page, ref S[2367]))), J.O(L37, J.F0((_205) => (Val)("Charms")), J.F0((_206) => J.M(J.Get(G_181, N.charms, ref S[2368]), N.page, ref S[2369])), J.F0((_207) => { _ = J.M(J.Get(G_181, N.charms, ref S[2370]), N.menu, ref S[2371], J.F0((_208) => openPause_259(5d)));
if (!J.Eq((J.NN(out Val t252, J.At(J.Get(J.Get(M_ui.ui_15, N.pause, ref S[2372]), N.items, ref S[2373]), 0d)) ? J.M(t252, N.label, ref S[2374]) : default(Val)), (Val)("Resume"))) { _ = J.Set(J.Get(M_ui.ui_15, N.pause, ref S[2376]), N.onBack, ref S[2377], J.F0((_209) => openPause_259(5d)));
}
return default(Val);
})), J.O(L25, J.F0((_210) => (Val)("Options")), optionsMenu_258_v), J.O(L36, J.F0((_211) => (Val)("Controls")), J.F0((_212) => J.M(J.Get(J.M(Lib.g_document, N.getElementById, ref S[2378], "pause-controls"), N.outerHTML, ref S[2379]), N.replace, ref S[2380], "id=\"pause-controls\"", "style=\"display:block\""))), J.O(L25, J.F0((_213) => (Val)("Return to title")), J.F0((_214) => { _ = save_189();
_ = J.M(Lib.g_location, N.reload, ref S[2381]);
return default(Val);
}))), "Paused", false, string.Concat(J.S((J.T((J.NN(out Val t254, J.Get(G_181, N.level, ref S[2382])) ? J.M(t254, N.startsWith, ref S[2383], "road-") : default(Val))) ? (Val)("A wind road") : placeName_255(J.Get(G_181, N.level, ref S[2384])))), " &nbsp;&middot;&nbsp; ", playTime_256()));
_ = J.Set(J.Get(M_ui.ui_15, N.pause, ref S[2386]), N.sel, ref S[2387], sel_625);
_ = J.M(M_ui.ui_15, N.drawPause, ref S[2388]);
return default(Val);
}
public static Val openSlot_261(Val n_626, bool play_627) { _ = J.M(Lib.g_localStorage, N.setItem, ref S[2389], SLOT_KEY_149, n_626);
if (play_627) { _ = J.M(Lib.g_sessionStorage, N.setItem, ref S[2390], "wispwild-begin", "1");
}
_ = J.M(Lib.g_location, N.reload, ref S[2391]);
return default(Val);
}
public static Val titleFace_262() { Val pl_628 = default(Val);
pl_628 = J.Get(G_181, N.player, ref S[2392]);
double y0_629 = J.Gn(pl_628, N.yaw, ref S[2393]);
double high_630(Val y_633) { _ = J.Set(pl_628, N.yaw, ref S[2394], y_633);
double m_634 = 0d;
{ Arr t256 = (kept117 ??= J.It(J.A(0d, 12d, 36d))); for (int it256 = 0; it256 < t256.n; it256++) { Val t_635 = t256.a[it256];
{ _ = J.Set(TITLE_260, N.h, ref S[2395], Val.Null);
_ = titleView_263(t_635);
_ = (m_634 = Lib.Max(m_634, J.N(J.Get(TITLE_260, N.h, ref S[2396]))));
} } }
return m_634;
}
Val best_631 = (Val)(y0_629);
double b_632 = high_630((Val)(y0_629));
if ((b_632 > 6d)) { { Arr t257 = (kept118 ??= J.It(J.A(0.7d, (-0.7d), 1.4d, (-1.4d), 2.1d, (-2.1d), 2.8d))); for (int it257 = 0; it257 < t257.n; it257++) { Val d_636 = t257.a[it257];
{ double h_637 = high_630(J.Add((Val)(y0_629), d_636));
if ((h_637 < (b_632 - 0.3d))) { _ = (b_632 = h_637);
_ = (best_631 = J.Add((Val)(y0_629), d_636));
}
} } }
}
_ = J.Set(pl_628, N.yaw, ref S[2397], best_631);
_ = J.Set(TITLE_260, N.h, ref S[2398], Val.Null);
return default(Val);
}
public static Val titleView_263(Val t_638) { Val p_639 = default(Val);
Val pos_642 = default(Val);
if (!J.T(J.Get(TITLE_260, N.faced, ref S[2399]))) { _ = J.Set(TITLE_260, N.faced, ref S[2400], true);
_ = titleFace_262();
}
p_639 = J.Get(J.Get(G_181, N.player, ref S[2401]), N.pos, ref S[2402]);
double a_640 = ((J.Gn(J.Get(G_181, N.player, ref S[2403]), N.yaw, ref S[2404]) + 0.25d) + (Lib.Sin((J.N(t_638) * 0.13d)) * 0.55d));
double R_641 = (5.4d + (Lib.Sin((J.N(t_638) * 0.09d)) * 0.5d));
pos_642 = (Val)new Three.Vector3((J.Xn(p_639, ref S[2405]) + (Lib.Sin(a_640) * R_641)), 0d, (J.Zn(p_639, ref S[2406]) + (Lib.Cos(a_640) * R_641)));
bool clear_643(double h_648) { { double i_649 = 1d;
for (; (i_649 <= 14d); i_649++) { { double f_650 = (i_649 / 14d);
double x_651 = (J.Xn(p_639, ref S[2407]) + ((J.Xn(pos_642, ref S[2408]) - J.Xn(p_639, ref S[2409])) * f_650));
double z_652 = (J.Zn(p_639, ref S[2410]) + ((J.Zn(pos_642, ref S[2411]) - J.Zn(p_639, ref S[2412])) * f_650));
double y_653 = ((J.Yn(p_639, ref S[2413]) + 1.4d) + ((h_648 - 1.4d) * f_650));
if ((y_653 < (M_world.groundAt_132(x_651, z_652, (y_653 + 2d)) + 0.4d))) { return false;
}
{ Arr t258 = J.It(J.Get(G_181, N.platforms, ref S[2414])); for (int it258 = 0; it258 < t258.n; it258++) { Val q_654 = t258.a[it258];
{ if ((((J.T(J.Get(q_654, N.solid, ref S[2415])) && (J.N(J.Get(q_654, N.bottom, ref S[2418])) > (J.Yn(p_639, ref S[2419]) + 1.6d))) && (y_653 > (J.N(J.Get(q_654, N.bottom, ref S[2421])) - 0.7d))) && ((Math.Pow((x_651 - J.Xn(q_654, ref S[2425])), 2d) + Math.Pow((z_652 - J.Zn(q_654, ref S[2426])), 2d)) < Math.Pow((J.Gn(q_654, N.r, ref S[2427]) + 0.7d), 2d)))) { return false;
}
} } }
{ Arr t259 = J.It(M_world.colliders_141); for (int it259 = 0; it259 < t259.n; it259++) { Val c_655 = t259.a[it259];
{ double r_656 = (((J.NN(out Val t260, J.Get(c_655, N.cr, ref S[2428])) ? J.N(t260) : J.Gn(c_655, N.r, ref S[2429])) + 0.9d) + ((f_650 * f_650) * 3.5d));
if (((y_653 < J.N(J.Add((J.NN(out Val t262, J.Get(c_655, N.ctop, ref S[2432])) ? t262 : J.Get(c_655, N.top, ref S[2433])), (Val)(1.5d)))) && ((Math.Pow((x_651 - J.Xn(c_655, ref S[2436])), 2d) + Math.Pow((z_652 - J.Zn(c_655, ref S[2437])), 2d)) < (r_656 * r_656)))) { return false;
}
} } }
} } }
return true;
}
double h_644 = 1.7d;
while (((h_644 < 16d) && !clear_643(h_644))) { _ = (h_644 += ((h_644 < 5d) ? 0.8d : 1.5d));
}
_ = J.Set(TITLE_260, N.h, ref S[2442], (J.Same(J.Get(TITLE_260, N.h, ref S[2438]), Val.Null) ? (Val)(h_644) : J.Add(J.Get(TITLE_260, N.h, ref S[2439]), (Val)(((h_644 - J.N(J.Get(TITLE_260, N.h, ref S[2440]))) * Lib.Min(1d, ((J.T(out double t263, J.Gn(G_181, N.dtLast, ref S[2441])) ? t263 : 0.016d) * 1.2d)))))));
_ = J.Set(pos_642, N.y, ref S[2448], Lib.Max(J.N(J.Add(J.Y(p_639, ref S[2443]), J.Get(TITLE_260, N.h, ref S[2444]))), (M_world.groundAt_132(J.Xn(pos_642, ref S[2445]), J.Zn(pos_642, ref S[2446]), (J.Yn(p_639, ref S[2447]) + 20d)) + 1.1d)));
double fx_645 = (-Lib.Sin(a_640));
double fz_646 = (-Lib.Cos(a_640));
Val at_647 = (Val)new Three.Vector3((J.Xn(p_639, ref S[2449]) + (fz_646 * 1.75d)), (J.Yn(p_639, ref S[2450]) + 1.15d), (J.Zn(p_639, ref S[2451]) - (fx_645 * 1.75d)));
return J.Set(TITLE_260, N.view, ref S[2452], J.O(L38, pos_642, at_647));
}
public static Val saveLine_264(Val p220_0) { Val s_657 = J.Def(p220_0) ? p220_0 : J.Get(G_181, N.state, ref S[2453]);
double hearts_658 = J.Len(J.M(Lib.Object_values(ISLE_182), N.filter, ref S[2454], J.F1((_221, i_663) => J.GetK(s_657, J.Get(i_663, N.flag, ref S[2455])))));
double worlds_659 = (1d + J.Len(J.M((Val)J.A0().Add("cinder").AddAll(M_world.SOLO_64), N.filter, ref S[2456], J.F1((_222, w_664) => (J.NN(out Val t264, J.Get(s_657, N.wonders, ref S[2457])) ? J.GetK(t264, w_664) : default(Val))))));
double m_660 = Lib.Round(((J.T(out double t265, J.Gn(s_657, N.playSecs, ref S[2458])) ? t265 : 0d) / 60d));
string time_661 = ((m_660 >= 60d) ? string.Concat(J.S(Math.Floor((m_660 / 60d))), " h ", J.S((m_660 % 60d)), " min") : string.Concat(J.S(m_660), " min"));
Val at_662 = (J.T(J.GetK(ISLE_182, J.Get(s_657, N.checkpoint, ref S[2459]))) ? J.Get(J.GetK(ISLE_182, J.Get(s_657, N.checkpoint, ref S[2460])), N.name, ref S[2461]) : (Val)((J.Eq(J.Get(s_657, N.checkpoint, ref S[2462]), (Val)("arena")) ? "Hushpeak" : (J.Eq(J.Get(s_657, N.checkpoint, ref S[2463]), (Val)("spire")) ? "The Windward Spire" : (J.Eq(J.Get(s_657, N.checkpoint, ref S[2464]), (Val)("sun")) ? "The Sun" : "Lantern Rest")))));
return J.M(J.M(J.A(at_662, (J.T(hearts_658) ? (Val)(string.Concat(J.S(hearts_658), " heart", ((hearts_658 > 1d) ? "s" : ""), " awake")) : Val.Null), ((worlds_659 > 1d) ? (Val)(string.Concat(J.S(worlds_659), " worlds")) : Val.Null), time_661), N.filter, ref S[2465], Lib.g_Boolean), N.join, ref S[2466], " &nbsp;&middot;&nbsp; ");
}
public static Val titleList_266(Val list_665, double sel_666) { _ = J.Set(TITLE_260, N.list, ref S[2467], list_665);
_ = J.Set(TITLE_260, N.sel, ref S[2468], sel_666);
_ = J.Set(TITLE_260, N.sure, ref S[2469], false);
return default(Val);
}
public static Val slotItem_267(Val n_667) { Val sv_668 = default(Val);
Val L_669 = default(Val);
sv_668 = ((J.Eq(n_667, slot_154) && J.T(J.Len(J.Get(J.Get(G_181, N.state, ref S[2470]), N.wisps, ref S[2471])))) ? J.Get(G_181, N.state, ref S[2472]) : readSlot_152(n_667));
L_669 = J.Get(TITLE_260, N.list, ref S[2473]);
Val sure_670 = (J.T(out Val t266, J.Get(TITLE_260, N.sure, ref S[2474])) ? (Val)(J.Eq(J.Get(TITLE_260, N.sel, ref S[2475]), (Val)((J.N(n_667) - 1d)))) : t266);
return J.O(L39, (J.T(sure_670) ? string.Concat((J.Eq(L_669, (Val)("new")) ? "Replace" : "Erase"), " Save ", J.S(n_667), "? Press again") : string.Concat("Save ", J.S(n_667))), (J.T(sure_670) ? (Val)("It will be gone for good") : (J.T(sv_668) ? saveLine_264(sv_668) : (Val)((J.Eq(L_669, (Val)("saves")) ? "Empty. Start a new journey here" : "Empty")))), (!J.T(sv_668) && !J.Eq(L_669, (Val)("saves"))), J.F0((_225) => { if (J.Eq(L_669, (Val)("saves"))) { return ((J.Eq(n_667, slot_154) && J.T(sv_668)) ? startPlay_273() : openSlot_261(n_667, true));
}
if (!J.T(sv_668)) { return default(Val);
}
if (!J.T(J.Get(TITLE_260, N.sure, ref S[2476]))) { _ = J.Set(TITLE_260, N.sure, ref S[2477], true);
return default(Val);
}
_ = J.M(Lib.g_localStorage, N.removeItem, ref S[2478], slotKey_151(n_667));
if (J.Eq(L_669, (Val)("new"))) { _ = openSlot_261(n_667, true);
} else if (J.Eq(n_667, slot_154)) { _ = J.M(Lib.g_location, N.reload, ref S[2479]);
} else { _ = titleList_266((Val)("saves"), (J.N(n_667) - 1d));
}

return default(Val);
}));
}
public static Val titleItems_268() { bool has_671 = default(bool);
has_671 = (J.Len(J.Get(J.Get(G_181, N.state, ref S[2482]), N.wisps, ref S[2483])) > 0d);
double used_672 = J.Len(J.M(slotNums_153, N.filter, ref S[2484], J.F1((_227, n_673) => readSlot_152(n_673))));
if (J.T(J.Get(TITLE_260, N.list, ref S[2485]))) { return J.M((Val)J.A0().AddAll(J.M(slotNums_153, N.map, ref S[2486], slotItem_267_v)).Add((J.T(out Val t268, (J.T(out Val t269, (Val)(J.Eq(J.Get(TITLE_260, N.list, ref S[2487]), (Val)("saves")))) ? (Val)(used_672) : t269)) ? J.O(L25, "Erase a save", J.F0((_228) => titleList_266((Val)("erase"), 0d))) : t268)).Add(J.O(L25, "Back", titleBack_269_v)), N.filter, ref S[2488], Lib.g_Boolean);
}
return J.M(J.A((J.T(out Val t270, (Val)(has_671)) ? J.O(L40, "Continue", string.Concat("Save ", J.S(slot_154), " &nbsp;&middot;&nbsp; ", J.S(saveLine_264(default(Val)))), startPlay_273_v) : t270), J.O(L40, (has_671 ? "New journey" : "Begin"), ((has_671 && (used_672 < SLOTS_150)) ? (Val)("Your other saves are kept") : Val.Null), J.F0((_229) => { if (!has_671) { return startPlay_273();
}
Val free_674 = J.M(slotNums_153, N.find, ref S[2489], J.F1((_230, n_675) => (Val)((!J.T(readSlot_152(n_675)) && !J.Eq(n_675, slot_154)))));
if (J.T(free_674)) { _ = openSlot_261(free_674, true);
} else { _ = titleList_266((Val)("new"), 0d);
}
return default(Val);
})), (J.T(out Val t272, (Val)(used_672)) ? J.O(L25, "Saves", J.F0((_231) => titleList_266((Val)("saves"), (J.N(slot_154) - 1d)))) : t272), J.O(L25, "Controls", J.F0((_232) => { _ = J.Set(TITLE_260, N.controls, ref S[2490], true);
_ = J.M(M_ui.ui_15, N.titleControls, ref S[2491], true);
return default(Val);
})), J.O(L40, string.Concat("Picture quality: ", J.S(J.At(QNAMES_159, quality_158))), "Low is smoothest. Changing it starts the game again.", J.F0((_233) => { _ = J.M(Lib.g_localStorage, N.setItem, ref S[2492], QUALITY_KEY_148, ((quality_158 + 1d) % 3d));
_ = J.M(Lib.g_location, N.reload, ref S[2493]);
return default(Val);
}))), N.filter, ref S[2494], Lib.g_Boolean);
}
public static Val titleBack_269() { if (J.Eq(J.Get(TITLE_260, N.list, ref S[2495]), (Val)("erase"))) { _ = titleList_266((Val)("saves"), SLOTS_150);
} else { _ = titleList_266(Val.Null, 0d);
_ = J.Set(TITLE_260, N.sel, ref S[2498], Lib.Max(0d, J.N(J.M(titleItems_268(), N.findIndex, ref S[2496], J.F1((_235, it_676) => (Val)(J.Eq(J.Get(it_676, N.label, ref S[2497]), (Val)("Saves"))))))));
}
return default(Val);
}
public static Val drawTitle_270() { Val s_677 = J.Get(G_181, N.state, ref S[2499]);
_ = J.Set(J.M(Lib.g_document, N.querySelector, ref S[2511], ".title-over"), N.textContent, ref S[2512], (J.T(J.Get(TITLE_260, N.list, ref S[2501])) ? J.GetK(ASK_265, J.Get(TITLE_260, N.list, ref S[2502])) : (J.T(J.Get(s_677, N.sunEnd, ref S[2503])) ? (Val)("good morning") : ((J.T(J.Get(s_677, N.heart3, ref S[2504])) && J.T(J.Get(G_181, N.story, ref S[2505]))) ? J.M(J.Get(J.GetK(M_story.CHAPTERS_13, J.Get(J.Get(G_181, N.story, ref S[2506]), N.ch, ref S[2507])), N.name, ref S[2508]), N.toLowerCase, ref S[2509]) : (Val)((J.T(J.Get(s_677, N.heart, ref S[2510])) ? "a world finding its light" : "a world waiting for its light"))))));
_ = J.Set(TITLE_260, N.items, ref S[2513], titleItems_268());
_ = J.Set(TITLE_260, N.sel, ref S[2516], Lib.Min(J.N(J.Get(TITLE_260, N.sel, ref S[2514])), (J.Len(J.Get(TITLE_260, N.items, ref S[2515])) - 1d)));
_ = J.M(M_ui.ui_15, N.titleMenu, ref S[2517], J.Get(TITLE_260, N.items, ref S[2518]), J.Get(TITLE_260, N.sel, ref S[2519]), pickTitle_271_v);
return default(Val);
}
public static Val pickTitle_271(Val i_678, Val go_679) { if ((!J.Eq(J.Get(G_181, N.mode, ref S[2520]), (Val)("title")) || J.T(J.Get(TITLE_260, N.controls, ref S[2521])))) { return default(Val);
}
if (!J.Eq(i_678, J.Get(TITLE_260, N.sel, ref S[2522]))) { _ = J.Set(TITLE_260, N.sel, ref S[2523], i_678);
_ = J.Set(TITLE_260, N.sure, ref S[2524], false);
_ = M_audio.sfx_20((Val)("ui"), 1d);
_ = drawTitle_270();
}
if (J.T(go_679)) { _ = M_audio.initAudio_11();
_ = M_audio.sfx_20((Val)("ui"), 1d);
_ = J.M(J.GetK(J.Get(TITLE_260, N.items, ref S[2525]), i_678), N.act, ref S[2526]);
if (J.Eq(J.Get(G_181, N.mode, ref S[2527]), (Val)("title"))) { _ = drawTitle_270();
}
}
return default(Val);
}
public static Val updateTitle_272(Val inp_680) { Val P_681 = J.Get(inp_680, N.pressed, ref S[2528]);
if (J.T(J.Get(TITLE_260, N.controls, ref S[2529]))) { if (((((J.T(J.Get(P_681, N.back, ref S[2530])) || J.T(J.Get(P_681, N.confirm, ref S[2531]))) || J.T(J.Get(P_681, N.jump, ref S[2532]))) || J.T(J.Get(P_681, N.pause, ref S[2533]))) || J.T(J.Get(P_681, N.dodge, ref S[2534])))) { _ = J.Set(TITLE_260, N.controls, ref S[2535], false);
_ = J.M(M_ui.ui_15, N.titleControls, ref S[2536], false);
_ = M_audio.sfx_20((Val)("ui"), 1d);
}
return default(Val);
}
double n_682 = J.Len(J.Get(TITLE_260, N.items, ref S[2537]));
if ((J.T(J.Get(P_681, N.down, ref S[2538])) || J.T(J.Get(P_681, N.up, ref S[2539])))) { _ = J.Set(TITLE_260, N.sel, ref S[2542], (J.N(J.Add(J.Get(TITLE_260, N.sel, ref S[2540]), (Val)((J.T(J.Get(P_681, N.down, ref S[2541])) ? 1d : (n_682 - 1d))))) % n_682));
_ = J.Set(TITLE_260, N.sure, ref S[2543], false);
_ = M_audio.sfx_20((Val)("ui"), 1d);
_ = drawTitle_270();
}
if (((J.T(J.Get(P_681, N.confirm, ref S[2544])) || J.T(J.Get(P_681, N.jump, ref S[2545]))) || J.T(J.Get(P_681, N.pause, ref S[2546])))) { _ = pickTitle_271(J.Get(TITLE_260, N.sel, ref S[2547]), (Val)(true));
}
if ((J.T(J.Get(P_681, N.back, ref S[2548])) && J.T(J.Get(TITLE_260, N.sure, ref S[2549])))) { _ = J.Set(TITLE_260, N.sure, ref S[2550], false);
_ = drawTitle_270();
} else if ((J.T(J.Get(P_681, N.back, ref S[2551])) && J.T(J.Get(TITLE_260, N.list, ref S[2552])))) { _ = M_audio.sfx_20((Val)("ui"), 1d);
_ = titleBack_269();
_ = drawTitle_270();
}

return default(Val);
}
public static Val startPlay_273() { _ = J.Set(G_181, N.camView, ref S[2553], Val.Null);
_ = J.Set(G_181, N.titleBlend, ref S[2555], (J.T(J.Get(TITLE_260, N.view, ref S[2554])) ? 1d : 0d));
_ = J.M(M_ui.ui_15, N.titleControls, ref S[2556], false);
_ = M_audio.initAudio_11();
_ = J.Set(G_181, N.mode, ref S[2557], "play");
_ = J.M(M_ui.ui_15, N.hideTitle, ref S[2558]);
_ = J.M(M_ui.ui_15, N.showHud, ref S[2559], true);
_ = J.Set(cam_191, N.idle, ref S[2560], 0d);
_ = M_audio.sfx_20((Val)("wisp"), 1d);
Val s_683 = J.Get(G_181, N.state, ref S[2561]);
if (J.Eq(J.Get(s_683, N.checkpoint, ref S[2562]), (Val)("cinder"))) { _ = J.M(M_ui.ui_15, N.objective, ref S[2563], (J.T(J.Get(s_683, N.heart6, ref S[2564])) ? "The Glass Heart is awake. Roads of hot air lead west, east and north." : string.Concat("Seal the three ash vents of Cinderglass &nbsp; ", J.S(sum_185(J.Get(J.Get(s_683, N.cinder, ref S[2565]), N.vents, ref S[2566]))), " / 3")), 10d);
} else if (J.Eq(J.Get(s_683, N.checkpoint, ref S[2567]), (Val)("span"))) { _ = J.M(M_ui.ui_15, N.objective, ref S[2568], (J.T(J.Get(s_683, N.heart32, ref S[2569])) ? "Spanfell is awake" : string.Concat("Light the three beacons of Spanfell &nbsp; ", J.S(sum_185(J.Get(J.Get(s_683, N.span, ref S[2570]), N.lamps, ref S[2571]))), " / 3")), 10d);
} else if (J.Eq(J.Get(s_683, N.checkpoint, ref S[2572]), (Val)("gliss"))) { _ = J.M(M_ui.ui_15, N.objective, ref S[2573], (J.T(J.Get(s_683, N.heart34, ref S[2574])) ? "Glissmere is awake" : string.Concat("Light the three frost lanterns of Glissmere &nbsp; ", J.S(sum_185(J.Get(J.Get(s_683, N.gliss, ref S[2575]), N.lamps, ref S[2576]))), " / 3")), 10d);
} else if (J.Eq(J.Get(s_683, N.checkpoint, ref S[2577]), (Val)("mum"))) { _ = J.M(M_ui.ui_15, N.objective, ref S[2578], (J.T(J.Get(s_683, N.heart33, ref S[2579])) ? "Mummerfold is awake" : string.Concat("Light the three stage lanterns of Mummerfold &nbsp; ", J.S(sum_185(J.Get(J.Get(s_683, N.mum, ref S[2580]), N.lamps, ref S[2581]))), " / 3")), 10d);
} else if (J.Eq(J.Get(s_683, N.checkpoint, ref S[2582]), (Val)("sway"))) { _ = J.M(M_ui.ui_15, N.objective, ref S[2583], (J.T(J.Get(s_683, N.heart31, ref S[2584])) ? "Swaybough is awake" : string.Concat("Light the three canopy lanterns of Swaybough &nbsp; ", J.S(sum_185(J.Get(J.Get(s_683, N.sway, ref S[2585]), N.lamps, ref S[2586]))), " / 3")), 10d);
} else if (J.Eq(J.Get(s_683, N.checkpoint, ref S[2587]), (Val)("slip"))) { _ = J.M(M_ui.ui_15, N.objective, ref S[2588], (J.T(J.Get(s_683, N.heart30, ref S[2589])) ? "Slipdale is awake" : string.Concat("Light the three kilns of Slipdale &nbsp; ", J.S(sum_185(J.Get(J.Get(s_683, N.slip, ref S[2590]), N.lamps, ref S[2591]))), " / 3")), 10d);
} else if (J.Eq(J.Get(s_683, N.checkpoint, ref S[2592]), (Val)("lode"))) { _ = J.M(M_ui.ui_15, N.objective, ref S[2593], (J.T(J.Get(s_683, N.heart29, ref S[2594])) ? "Lodemoor is awake" : string.Concat("Light the three beacons of Lodemoor &nbsp; ", J.S(sum_185(J.Get(J.Get(s_683, N.lode, ref S[2595]), N.lamps, ref S[2596]))), " / 3")), 10d);
} else if (J.Eq(J.Get(s_683, N.checkpoint, ref S[2597]), (Val)("trun"))) { _ = J.M(M_ui.ui_15, N.objective, ref S[2598], (J.T(J.Get(s_683, N.heart28, ref S[2599])) ? "Trundlewick is awake" : string.Concat("Light the three beacons of Trundlewick &nbsp; ", J.S(sum_185(J.Get(J.Get(s_683, N.trun, ref S[2600]), N.lamps, ref S[2601]))), " / 3")), 10d);
} else if (J.Eq(J.Get(s_683, N.checkpoint, ref S[2602]), (Val)("wool"))) { _ = J.M(M_ui.ui_15, N.objective, ref S[2603], (J.T(J.Get(s_683, N.heart27, ref S[2604])) ? "Woolbright is awake" : string.Concat("Light the three beacons of Woolbright &nbsp; ", J.S(sum_185(J.Get(J.Get(s_683, N.wool, ref S[2605]), N.lamps, ref S[2606]))), " / 3")), 10d);
} else if (J.Eq(J.Get(s_683, N.checkpoint, ref S[2607]), (Val)("weir"))) { _ = J.M(M_ui.ui_15, N.objective, ref S[2608], (J.T(J.Get(s_683, N.heart26, ref S[2609])) ? "Weirholm is awake" : string.Concat("Light the three beacons of Weirholm &nbsp; ", J.S(sum_185(J.Get(J.Get(s_683, N.weir, ref S[2610]), N.lamps, ref S[2611]))), " / 3")), 10d);
} else if (J.Eq(J.Get(s_683, N.checkpoint, ref S[2612]), (Val)("tind"))) { _ = J.M(M_ui.ui_15, N.objective, ref S[2613], (J.T(J.Get(s_683, N.heart25, ref S[2614])) ? "Tinderfell is awake" : string.Concat("Light the three beacons of Tinderfell &nbsp; ", J.S(sum_185(J.Get(J.Get(s_683, N.tind, ref S[2615]), N.lamps, ref S[2616]))), " / 3")), 10d);
} else if (J.Eq(J.Get(s_683, N.checkpoint, ref S[2617]), (Val)("year"))) { _ = J.M(M_ui.ui_15, N.objective, ref S[2618], (J.T(J.Get(s_683, N.heart24, ref S[2619])) ? "Yearwood is awake" : string.Concat("Light the three beacons of Yearwood &nbsp; ", J.S(sum_185(J.Get(J.Get(s_683, N.year, ref S[2620]), N.lamps, ref S[2621]))), " / 3")), 10d);
} else if (J.Eq(J.Get(s_683, N.checkpoint, ref S[2622]), (Val)("ring"))) { _ = J.M(M_ui.ui_15, N.objective, ref S[2623], (J.T(J.Get(s_683, N.heart23, ref S[2624])) ? "Ringwold is awake" : string.Concat("Light the three beacons of Ringwold &nbsp; ", J.S(sum_185(J.Get(J.Get(s_683, N.ring, ref S[2625]), N.lamps, ref S[2626]))), " / 3")), 10d);
} else if (J.Eq(J.Get(s_683, N.checkpoint, ref S[2627]), (Val)("roll"))) { _ = J.M(M_ui.ui_15, N.objective, ref S[2628], (J.T(J.Get(s_683, N.heart22, ref S[2629])) ? "Tumbledown is awake" : string.Concat("Ring the three gongs of Tumbledown &nbsp; ", J.S(sum_185(J.Get(J.Get(s_683, N.roll, ref S[2630]), N.gongs, ref S[2631]))), " / 3")), 10d);
} else if (J.Eq(J.Get(s_683, N.checkpoint, ref S[2632]), (Val)("tee"))) { _ = J.M(M_ui.ui_15, N.objective, ref S[2633], (J.T(J.Get(s_683, N.heart21, ref S[2634])) ? "Teeterfall is awake" : string.Concat("Light the three brass lamps of Teeterfall &nbsp; ", J.S(sum_185(J.Get(J.Get(s_683, N.tee, ref S[2635]), N.lamps, ref S[2636]))), " / 3")), 10d);
} else if (J.Eq(J.Get(s_683, N.checkpoint, ref S[2637]), (Val)("bub"))) { _ = J.M(M_ui.ui_15, N.objective, ref S[2638], (J.T(J.Get(s_683, N.heart20, ref S[2639])) ? "Bubblemere is awake" : string.Concat("Light the three pearl lamps of Bubblemere &nbsp; ", J.S(sum_185(J.Get(J.Get(s_683, N.bub, ref S[2640]), N.lamps, ref S[2641]))), " / 3")), 10d);
} else if (J.Eq(J.Get(s_683, N.checkpoint, ref S[2642]), (Val)("cap"))) { _ = J.M(M_ui.ui_15, N.objective, ref S[2643], (J.T(J.Get(s_683, N.heart19, ref S[2644])) ? "Capwood is awake" : string.Concat("Light the three glowcaps of Capwood &nbsp; ", J.S(sum_185(J.Get(J.Get(s_683, N.cap, ref S[2645]), N.lamps, ref S[2646]))), " / 3")), 10d);
} else if (J.Eq(J.Get(s_683, N.checkpoint, ref S[2647]), (Val)("echo"))) { _ = J.M(M_ui.ui_15, N.objective, ref S[2648], (J.T(J.Get(s_683, N.heart18, ref S[2649])) ? "Echovale is awake" : string.Concat("Light the three echo lamps of Echovale &nbsp; ", J.S(sum_185(J.Get(J.Get(s_683, N.echo, ref S[2650]), N.lamps, ref S[2651]))), " / 3")), 10d);
} else if (J.Eq(J.Get(s_683, N.checkpoint, ref S[2652]), (Val)("prism"))) { _ = J.M(M_ui.ui_15, N.objective, ref S[2653], (J.T(J.Get(s_683, N.heart17, ref S[2654])) ? "Prismhold is awake" : string.Concat("Light the three prism lamps of Prismhold &nbsp; ", J.S(sum_185(J.Get(J.Get(s_683, N.prism, ref S[2655]), N.lamps, ref S[2656]))), " / 3")), 10d);
} else if (J.Eq(J.Get(s_683, N.checkpoint, ref S[2657]), (Val)("storm"))) { _ = J.M(M_ui.ui_15, N.objective, ref S[2658], (J.T(J.Get(s_683, N.heart16, ref S[2659])) ? "Stormcrest is awake" : string.Concat("Strike the three lightning rods of Stormcrest &nbsp; ", J.S(sum_185(J.Get(J.Get(s_683, N.storm, ref S[2660]), N.rods, ref S[2661]))), " / 3")), 10d);
} else if (J.Eq(J.Get(s_683, N.checkpoint, ref S[2662]), (Val)("dune"))) { _ = J.M(M_ui.ui_15, N.objective, ref S[2663], (J.T(J.Get(s_683, N.heart15, ref S[2664])) ? "Dunereach is awake" : string.Concat("Wake the three sundials of Dunereach &nbsp; ", J.S(sum_185(J.Get(J.Get(s_683, N.dune, ref S[2665]), N.dials, ref S[2666]))), " / 3")), 10d);
} else if (J.Eq(J.Get(s_683, N.checkpoint, ref S[2667]), (Val)("moon"))) { _ = J.M(M_ui.ui_15, N.objective, ref S[2668], (J.T(J.Get(s_683, N.heart14, ref S[2669])) ? "Hollowmoon is awake" : string.Concat("Light the three moon beacons &nbsp; ", J.S(sum_185(J.Get(J.Get(s_683, N.moon, ref S[2670]), N.beacons, ref S[2671]))), " / 3")), 10d);
} else if (J.Eq(J.Get(s_683, N.checkpoint, ref S[2672]), (Val)("bloom"))) { _ = J.M(M_ui.ui_15, N.objective, ref S[2673], (J.T(J.Get(s_683, N.heart13, ref S[2674])) ? "Bloomreach is awake" : string.Concat("Open the three sunflowers of Bloomreach &nbsp; ", J.S(sum_185(J.Get(J.Get(s_683, N.bloom, ref S[2675]), N.flowers, ref S[2676]))), " / 3")), 10d);
} else if (J.Eq(J.Get(s_683, N.checkpoint, ref S[2677]), (Val)("tide"))) { _ = J.M(M_ui.ui_15, N.objective, ref S[2678], (J.T(J.Get(s_683, N.heart12, ref S[2679])) ? "Tidewell is awake" : string.Concat("Sound the three conch shrines of Tidewell &nbsp; ", J.S(sum_185(J.Get(J.Get(s_683, N.tide, ref S[2680]), N.shrines, ref S[2681]))), " / 3")), 10d);
} else if (J.Eq(J.Get(s_683, N.checkpoint, ref S[2682]), (Val)("clock"))) { _ = J.M(M_ui.ui_15, N.objective, ref S[2683], (J.T(J.Get(s_683, N.heart11, ref S[2684])) ? "Clockroot is awake" : string.Concat("Wind the three clocks of Clockroot &nbsp; ", J.S(sum_185(J.Get(J.Get(s_683, N.clock, ref S[2685]), N.clocks, ref S[2686]))), " / 3")), 10d);
} else if (J.Eq(J.Get(s_683, N.checkpoint, ref S[2687]), (Val)("rime"))) { _ = J.M(M_ui.ui_15, N.objective, ref S[2688], (J.T(J.Get(s_683, N.heart10, ref S[2689])) ? "Rimehollow is awake" : string.Concat("Light the three watchfires of Rimehollow &nbsp; ", J.S(sum_185(J.Get(J.Get(s_683, N.rime, ref S[2690]), N.fires, ref S[2691]))), " / 3")), 10d);
} else if (J.T(J.M(M_world.CINDER_ISLES_34, N.includes, ref S[2692], J.Get(s_683, N.checkpoint, ref S[2693])))) { Val id_684 = J.Get(s_683, N.checkpoint, ref S[2694]);
Val key_685 = J.GetK(J.O(L41, "forge", "bells", "nests"), id_684);
_ = J.M(M_ui.ui_15, N.objective, ref S[2695], (J.T(J.GetK(s_683, J.Get(J.GetK(ISLE_182, id_684), N.flag, ref S[2696]))) ? string.Concat(J.S(J.Get(J.GetK(ISLE_182, id_684), N.name, ref S[2697])), " is awake") : string.Concat(J.S(J.Get(J.GetK(ISLE_182, id_684), N.goal, ref S[2698])), " &nbsp; ", J.S(sum_185(J.GetK(J.Get(s_683, N.cisles, ref S[2699]), key_685))), " / 3")), 10d);
} else if (!J.T(J.Len(J.Get(s_683, N.wisps, ref S[2700])))) { _ = J.M(M_ui.ui_15, N.objective, ref S[2701], "Something is glowing near the tent", 12d);
_ = J.M(M_ui.ui_15, N.hint, ref S[2702], "<span class=\"btn\">LS</span> move (click it to sprint) &nbsp; <span class=\"btn\">RS</span> look around &nbsp; <span class=\"btn a\">A</span> jump &nbsp; <span class=\"btn b\">B</span> dodge", 12d);
} else if (!J.T(J.Get(s_683, N.heart, ref S[2703]))) { _ = J.M(M_ui.ui_15, N.objective, ref S[2704], string.Concat("Light the three braziers of Emberfall &nbsp; ", J.S(J.M(J.Get(s_683, N.braziers, ref S[2705]), N.reduce, ref S[2706], J.F2((_240, a_686, c_687) => J.Add(a_686, c_687)), 0d)), " / 3"), 9d);
} else if ((J.T(J.Get(s_683, N.heart5, ref S[2707])) && !J.T(J.Get(s_683, N.heart3, ref S[2708])))) { _ = J.M(M_ui.ui_15, N.objective, ref S[2709], (J.T(J.Get(J.Get(s_683, N.seen, ref S[2710]), N.hush, ref S[2711])) ? "Climb Hushpeak and face what swallowed the light" : "The lantern has found the last isle. Talk to Sable."), 10d);
} else if ((J.T(J.Get(s_683, N.heart2, ref S[2712])) && !J.T(J.Get(s_683, N.heart5, ref S[2713])))) { string id_688 = (J.T(J.Get(s_683, N.heart4, ref S[2714])) ? "dusk" : "gale");
_ = J.M(M_ui.ui_15, N.objective, ref S[2715], (J.T(J.GetK(J.Get(s_683, N.seen, ref S[2716]), id_688)) ? string.Concat(J.S(J.Get(J.GetK(ISLE_182, id_688), N.goal, ref S[2717])), " &nbsp; ", J.S(sum_185(J.GetK(s_683, J.Get(J.GetK(ISLE_182, id_688), N.lampKey, ref S[2718])))), " / 3") : "The lantern has found another isle. Talk to Sable."), 10d);
} else if ((J.T(J.M(J.Get(s_683, N.wisps, ref S[2719]), N.includes, ref S[2720], "tide")) && !J.T(J.Get(s_683, N.heart2, ref S[2721])))) { _ = J.M(M_ui.ui_15, N.objective, ref S[2722], string.Concat("Wake the three springs of Mistmere &nbsp; ", J.S(J.M(J.Get(s_683, N.springs, ref S[2723]), N.reduce, ref S[2724], J.F2((_241, a_689, c_690) => J.Add(a_689, c_690)), 0d)), " / 3"), 9d);
}































return default(Val);
}
public static Val prepareShaders_274(Val tell_691) => Lib.Async(() => { Val seen_692 = default(Val);
Val w_694 = default(Val);
Val list_695 = default(Val);
seen_692 = Lib.New_Map();
Val waiting_693 = Lib.New_Set();
w_694 = M_world.worldKey_159(J.Get(G_181, N.level, ref S[2725]));
{ Arr t274 = J.It(J.Get(scene_162, N.children, ref S[2726])); for (int it274 = 0; it274 < t274.n; it274++) { Val root_699 = t274.a[it274];
{ Val lv_700 = J.Get(J.Get(root_699, N.userData, ref S[2727]), N.levels, ref S[2728]);
if ((J.T((J.NN(out Val t275, lv_700) ? (Val)(J.Len(t275)) : default(Val))) && !J.T(J.M(lv_700, N.some, ref S[2729], J.F1((_243, l_701) => (Val)(J.Eq(M_world.worldKey_159(l_701), w_694))))))) { continue;
}
_ = J.M(root_699, N.traverse, ref S[2730], J.F1((_244, o_702) => { if ((!(((J.T(J.Get(o_702, N.isMesh, ref S[2731])) || J.T(J.Get(o_702, N.isPoints, ref S[2732]))) || J.T(J.Get(o_702, N.isLine, ref S[2733]))) || J.T(J.Get(o_702, N.isSprite, ref S[2734]))) || !J.T(J.Get(o_702, N.material, ref S[2735])))) { return default(Val);
}
{ Arr t276 = J.It(J.M(J.A(), N.concat, ref S[2736], J.Get(o_702, N.material, ref S[2737]))); for (int it276 = 0; it276 < t276.n; it276++) { Val m_703 = t276.a[it276];
{ string k_704 = (((J.S(J.Get(m_703, N.uuid, ref S[2738])) + (J.T(J.Get(o_702, N.isInstancedMesh, ref S[2739])) ? "i" : "")) + (J.T(J.Get(o_702, N.isSkinnedMesh, ref S[2740])) ? "s" : "")) + (J.T(J.Get(o_702, N.receiveShadow, ref S[2741])) ? "r" : ""));
if (!J.T(J.M(seen_692, N.has, ref S[2742], k_704))) { _ = J.M(seen_692, N.set, ref S[2743], k_704, o_702);
}
} } }
return default(Val);
}));
} } }
list_695 = (Val)J.A0().AddAll(Lib.New_Set(J.M(seen_692, N.values, ref S[2744])));
Val part_696 = J.O(L42, J.F1((_245, f_705) => J.M(list_695, N.forEach, ref S[2745], f_705)), J.F0((self246) => { return default(Val);
}));
_ = J.M(renderer_161, N.setRenderTarget, ref S[2746], (J.T(composer_174) ? J.Get(composer_174, N.readBuffer, ref S[2747]) : Val.Null));
{ Arr t277 = J.It(J.M(renderer_161, N.compile, ref S[2748], part_696, camera_163, scene_162)); for (int it277 = 0; it277 < t277.n; it277++) { Val m_706 = t277.a[it277];
{ _ = J.M(waiting_693, N.add, ref S[2749], J.Get(J.M(J.Get(renderer_161, N.properties, ref S[2750]), N.get, ref S[2751], m_706), N.currentProgram, ref S[2752]));
} } }
_ = J.M(renderer_161, N.setRenderTarget, ref S[2753], Val.Null);
Val all_697 = J.Get(waiting_693, N.size, ref S[2754]);
double t0_698 = Lib.Now();
if (!J.T(J.Get(G_181, N.ready, ref S[2755]))) { _ = J.Set(REPORT_280, N.programs, ref S[2756], all_697);
}
if (!J.T(J.M(J.Get(renderer_161, N.extensions, ref S[2757]), N.get, ref S[2758], "KHR_parallel_shader_compile"))) { return default(Val);
}
while ((J.T(J.Get(waiting_693, N.size, ref S[2759])) && ((Lib.Now() - t0_698) < 180000d))) { { Arr t278 = J.It(waiting_693); for (int it278 = 0; it278 < t278.n; it278++) { Val p_707 = t278.a[it278];
{ if ((!J.T(p_707) || J.T(J.M(p_707, N.isReady, ref S[2760])))) { _ = J.M(waiting_693, N.delete, ref S[2761], p_707);
}
} } }
_ = J.C(tell_691, (1d - (J.N(J.Get(waiting_693, N.size, ref S[2762])) / J.N(all_697))), (J.N(all_697) - J.N(J.Get(waiting_693, N.size, ref S[2763]))), all_697);
_ = Lib.Await(Lib.New_Promise(J.F1((_247, r_708) => Lib.setTimeout(r_708, 30d))));
}
return default(Val);
});
public static Val worldSteps_278(Val w_709) { Val steps_710 = J.M(M_world.groundJobs_160(w_709), N.map, ref S[2764], J.F1((_249, q_711) => J.F0((_250) => M_world.makeGround_161(q_711))));
if (!J.T(J.M(begun_276, N.has, ref S[2765], w_709))) { Val take_714 = default(Val);
_ = J.M(begun_276, N.add, ref S[2766], w_709);
Val roots_712 = default(Val);
Val left_713 = J.M(things_277, N.filter, ref S[2767], J.F1((_251, o_715) => { Val lv_716 = J.Get(J.Get(o_715, N.userData, ref S[2768]), N.levels, ref S[2769]);
return (J.T(out Val t279, (Val)(!J.T((J.NN(out Val t280, lv_716) ? (Val)(J.Len(t280)) : default(Val))))) ? t279 : J.M(lv_716, N.some, ref S[2770], J.F1((_252, l_717) => (Val)(J.Eq(M_world.worldKey_159(l_717), w_709)))));
}));
take_714 = Lib.New_Set(left_713);
_ = (things_277 = J.M(things_277, N.filter, ref S[2771], J.F1((_253, o_718) => (Val)(!J.T(J.M(take_714, N.has, ref S[2772], o_718))))));
_ = (roots_712 = J.M(left_713, N.filter, ref S[2773], J.F1((_254, o_719) => (Val)(J.Eq(J.Get(o_719, N.parent, ref S[2774]), scene_162)))));
{ double i_720 = 0d;
for (; (i_720 < J.Len(roots_712)); _ = (i_720 += 60d)) { { Val part_721 = default(Val);
part_721 = J.M(roots_712, N.slice, ref S[2775], i_720, (i_720 + 60d));
_ = J.M(steps_710, N.push, ref S[2776], J.F0((_255) => M_soften.soften_27(part_721, quality_158, J.F1((_256, o_722) => M_world.levelAt_123(J.N(J.At(J.Get(J.Get(o_722, N.matrixWorld, ref S[2777]), N.elements, ref S[2778]), 12d)), J.N(J.At(J.Get(J.Get(o_722, N.matrixWorld, ref S[2779]), N.elements, ref S[2780]), 14d)), 25d)))));
} } }
_ = J.M(steps_710, N.push, ref S[2781], J.F0((_257) => { _ = M_dress.dress_47(G_181, scene_162, quality_158, w_709, J.M(J.Get(scene_162, N.children, ref S[2782]), N.filter, ref S[2783], J.F1((_258, o_723) => { Val lv_724 = J.Get(J.Get(o_723, N.userData, ref S[2784]), N.levels, ref S[2785]);
return (J.T(out Val t281, (Val)(!J.T((J.NN(out Val t282, lv_724) ? (Val)(J.Len(t282)) : default(Val))))) ? t281 : J.M(lv_724, N.some, ref S[2786], J.F1((_259, l_725) => (Val)(J.Eq(M_world.worldKey_159(l_725), w_709)))));
})));
if ((J.T((J.NN(out Val t283, J.GetK(G_181, w_709)) ? J.Get(t283, N.cols, ref S[2787]) : default(Val))) && J.Eq(w_709, (Val)("lode")))) { _ = J.Set(J.Get(G_181, N.lode, ref S[2789]), N.cols, ref S[2790], Val.Null);
}
return default(Val);
}));
}
{ Arr t285 = J.It(J.Get(M_world.world_156, N.grassJobs, ref S[2791])); for (int it285 = 0; it285 < t285.n; it285++) { Val j_726 = t285.a[it285];
{ if (J.Eq(J.Get(j_726, N.w, ref S[2792]), w_709)) { _ = J.M(steps_710, N.push, ref S[2793], J.F0((_260) => (Val)(M_world.growOne_162(w_709))));
}
} } }
return steps_710;
}
public static Val needWorld_279(Val level_727) { Val w_728 = default(Val);
w_728 = M_world.worldKey_159(level_727);
if ((!J.T(J.M(built_275, N.has, ref S[2794], w_728)) || J.T(J.M(J.Get(M_world.world_156, N.grassJobs, ref S[2795]), N.some, ref S[2796], J.F1((_262, j_729) => (Val)(J.Eq(J.Get(j_729, N.w, ref S[2797]), w_728))))))) { { Arr t286 = J.It(worldSteps_278(w_728)); for (int it286 = 0; it286 < t286.n; it286++) { Val s_730 = t286.a[it286];
{ _ = J.C(s_730);
} } }
_ = J.M(built_275, N.add, ref S[2798], w_728);
}
return default(Val);
}
public static Val report_281() { try { _ = J.M(Lib.g_localStorage, N.setItem, ref S[2799], "wispwild-report", Lib.JSON_stringify(REPORT_280));
} catch (System.Exception ) { }
return default(Val);
}
public static Val breathe_282() => Lib.New_Promise(J.F1((_265, r_731) => Lib.setTimeout(r_731, 0d)));
public static Val boot_283() => Lib.Async(() => { Val loader_748 = default(Val);
Val models_752 = default(Val);
Val assets_753 = default(Val);
double last_756 = default(double);
double fpsT_757 = default(double);
double frames_758 = default(double);
double low_759 = default(double);
bool tick_760 = default(bool);
bool steady_761 = default(bool);
double drawn_762 = default(double);
bool skip_763 = default(bool);
_ = resize_180();
_ = setupComposer_179();
_ = resize_180();
Val manager_746 = (Val)new Three.LoadingManager();
_ = J.Set(manager_746, N.onProgress, ref S[2801], J.F3((_267, _u_765, a_766, b_767) => J.M(M_ui.ui_15, N.loadProgress, ref S[2800], ((0.6d * J.N(a_766)) / J.N(b_767)))));
_ = J.Set(REPORT_280, N.at, ref S[2802], Lib.Date_now());
Val step_747(double f_768, string note_769) { _ = J.M(J.Get(REPORT_280, N.steps, ref S[2803]), N.push, ref S[2804], J.A(Lib.Round(Lib.Now()), J.M((Val)(note_769), N.replace, ref S[2805], "…", "")));
_ = report_281();
_ = J.M(M_ui.ui_15, N.loadProgress, ref S[2806], f_768, note_769);
return Lib.New_Promise(J.F1((_269, r_770) => Lib.setTimeout(r_770, 30d)));
}
loader_748 = (Val)new Three.GLTFLoader(manager_746);
Val get_749(string u_771) => J.M(loader_748, N.loadAsync, ref S[2807], u_771);
Val worldNames_750 = J.A("tree_single_A", "tree_single_B", "rock_single_A", "rock_single_B", "rock_single_C", "rock_single_D", "rock_single_E", "cloud_big", "cloud_small", "waterlily_A", "waterplant_A", "building_home_A_blue", "building_home_B_blue", "building_windmill_blue", "building_well_blue", "building_destroyed", "barrel", "crate_A_big", "tent", "flag_blue", "sack", "wheelbarrow");
Val t288 = Lib.Await(Lib.Promise_all((Val)J.A0().Add(get_749("assets/models/chars/Mage.glb")).AddAll(J.M(worldNames_750, N.map, ref S[2808], J.F1((_271, n_772) => get_749(string.Concat("assets/models/world/", J.S(n_772), ".gltf")))))));
Val mage_751 = J.At(t288, 0d);
models_752 = J.From(t288, 1);
assets_753 = J.Set(G_181, N.assets, ref S[2809], (Val)J.O0());
_ = Lib.Await(M_cast.loadCast_15(mage_751, renderer_161, quality_158));
_ = J.M(worldNames_750, N.forEach, ref S[2810], J.F2((_272, n_773, i_774) => { _ = J.SetK(assets_753, n_773, J.Get(J.GetK(models_752, i_774), N.scene, ref S[2811]));
if (!J.T(J.Get(M_shaders.DETAIL_8, N.on, ref S[2812]))) { _ = M_shaders.mattModel_10(J.GetK(assets_753, n_773));
}
return default(Val);
}));
_ = load_190();
if (J.T(J.M(params_147, N.get, ref S[2813], "fresh"))) { _ = J.Set(G_181, N.state, ref S[2814], freshState_186());
}
if (J.T(J.M(params_147, N.get, ref S[2815], "give"))) { _ = J.Set(J.Get(G_181, N.state, ref S[2819]), N.wisps, ref S[2820], ((J.N(J.M(params_147, N.get, ref S[2818], "give")) > 1d) ? J.A("ember", "gale", "terra", "tide") : J.A("ember", "gale", "terra")));
}
if ((J.N(J.M(params_147, N.get, ref S[2822], "awake")) > 1d)) { _ = Lib.Object_assign(J.Get(G_181, N.state, ref S[2823]), J.O(L43, J.A(1d, 1d, 1d), true));
}
if ((J.N(J.M(params_147, N.get, ref S[2825], "awake")) > 2d)) { _ = Lib.Object_assign(J.Get(G_181, N.state, ref S[2826]), J.O(L44, J.A(1d, 1d, 1d), true));
}
if ((J.N(J.M(params_147, N.get, ref S[2828], "awake")) > 3d)) { _ = Lib.Object_assign(J.Get(G_181, N.state, ref S[2829]), J.O(L45, J.A(1d, 1d, 1d), true));
}
if ((J.N(J.M(params_147, N.get, ref S[2831], "awake")) > 4d)) { _ = J.Set(J.Get(G_181, N.state, ref S[2833]), N.heart3, ref S[2834], true);
}
if (J.T(J.M(params_147, N.get, ref S[2835], "ship"))) { _ = Lib.Object_assign(J.Get(G_181, N.state, ref S[2836]), J.O(L46, (Val)J.O0().Spread(J.Get(J.Get(G_181, N.state, ref S[2837]), N.wonders, ref S[2838])).Put(N.cinder, 1d), 1d));
}
if (J.T(J.M(params_147, N.get, ref S[2839], "rime"))) { _ = Lib.Object_assign(J.Get(G_181, N.state, ref S[2840]), J.O(L46, (Val)J.O0().Spread(J.Get(J.Get(G_181, N.state, ref S[2841]), N.wonders, ref S[2842])).Put(N.cinder, 1d).Put(N.rime, 1d), 1d));
}
if (J.T(J.M(params_147, N.get, ref S[2843], "worlds"))) { _ = Lib.Object_assign(J.Get(G_181, N.state, ref S[2844]), J.O(L46, (Val)J.O0().Spread(J.Get(J.Get(G_181, N.state, ref S[2845]), N.wonders, ref S[2846])).Put(N.cinder, 1d).Put(N.rime, 1d).Put(N.clock, 1d).Put(N.tide, 1d).Put(N.bloom, 1d).Put(N.moon, 1d).Put(N.dune, 1d).Put(N.storm, 1d).Put(N.prism, 1d).Put(N.echo, 1d).Put(N.cap, 1d).Put(N.bub, 1d).Put(N.tee, 1d).Put(N.roll, 1d).Put(N.ring, 1d).Put(N.year, 1d).Put(N.tind, 1d).Put(N.weir, 1d).Put(N.wool, 1d).Put(N.trun, 1d).Put(N.lode, 1d).Put(N.slip, 1d).Put(N.sway, 1d).Put(N.span, 1d).Put(N.mum, 1d).Put(N.gliss, 1d), 1d));
}
if (J.T(J.M(params_147, N.get, ref S[2847], "cp"))) { _ = J.Set(J.Get(G_181, N.state, ref S[2850]), N.checkpoint, ref S[2851], J.M(params_147, N.get, ref S[2849], "cp"));
}
if (J.T(J.M(params_147, N.get, ref S[2852], "awake"))) { _ = Lib.Object_assign(J.Get(G_181, N.state, ref S[2853]), J.O(L47, J.A(1d, 1d, 1d), true, true));
}
_ = M_fx.initFx_16(scene_162);
_ = M_fx.setFxScale_17((J.N(Lib.g_innerHeight) * J.N(J.M(renderer_161, N.getPixelRatio, ref S[2854]))));
_ = Lib.Await(step_747(0.62d, "Raising the isles…"));
_ = M_world.buildWorld_164(scene_162, assets_753, quality_158);
_ = Lib.Await(step_747(0.68d, "Waking the creatures…"));
_ = J.Set(G_181, N.player, ref S[2855], J.New((Val)M_player.Player_29, mage_751));
_ = J.M(scene_162, N.add, ref S[2856], J.Get(J.Get(G_181, N.player, ref S[2857]), N.root, ref S[2858]));
_ = J.Set(G_181, N.motes, ref S[2859], J.New((Val)M_entities.Motes_48, scene_162));
_ = J.Set(G_181, N.spells, ref S[2860], J.New((Val)M_spells.Spells_24, G_181));
_ = M_entities.populate_95(G_181, assets_753, M_world.rng_19(99d));
_ = Lib.Await(step_747(0.72d, "Lighting the lamps…"));
{ Arr t292 = (kept119 ??= J.It(J.A("blossoms", "solved", "runBest"))); for (int it292 = 0; it292 < t292.n; it292++) { Val k_775 = t292.a[it292];
{ _ = J.SetK(J.Get(G_181, N.state, ref S[2863]), k_775, (J.T(out Val t294, J.GetK(J.Get(G_181, N.state, ref S[2862]), k_775)) ? t294 : (Val)J.O0()));
} } }
_ = J.Set(G_181, N.quests, ref S[2864], J.New((Val)M_quests.Quests_30, G_181));
_ = J.MN(J.Get(G_181, N.allLamps, ref S[2867]), N.push, ref S[2868], J.A0().AddAll(J.M(J.Get(G_181, N.quests, ref S[2865]), N.lights, ref S[2866])));
_ = J.Set(G_181, N.wonders, ref S[2869], J.New((Val)M_wonders.Wonders_29, G_181));
_ = J.MN(J.Get(G_181, N.allLamps, ref S[2872]), N.push, ref S[2873], J.A0().AddAll(J.M(J.Get(G_181, N.wonders, ref S[2870]), N.lights, ref S[2871])));
_ = J.Set(G_181, N.cinder, ref S[2874], J.New((Val)M_cinder.Cinder_31, G_181));
_ = J.Set(G_181, N.cisles, ref S[2875], J.New((Val)M_cisles.CIsles_46, G_181));
_ = J.MN(J.Get(G_181, N.allLamps, ref S[2878]), N.push, ref S[2879], J.A0().AddAll(J.M(J.Get(G_181, N.cisles, ref S[2876]), N.lights, ref S[2877])));
_ = J.Set(G_181, N.rime, ref S[2880], J.New((Val)M_rime.Rime_35, G_181));
_ = J.Set(G_181, N.clock, ref S[2881], J.New((Val)M_clock.Clock_25, G_181));
_ = J.Set(G_181, N.tide, ref S[2882], J.New((Val)M_tide.Tide_25, G_181));
_ = J.Set(G_181, N.guardians, ref S[2883], J.New((Val)M_guardians.Guardians_88, G_181));
_ = J.MN(J.Get(G_181, N.allLamps, ref S[2888]), N.push, ref S[2889], J.A0().AddAll(J.Get(J.Get(J.Get(J.Get(G_181, N.guardians, ref S[2884]), N.by, ref S[2885]), N.rime, ref S[2886]), N.bowls, ref S[2887])));
_ = J.Set(G_181, N.keepsakes, ref S[2890], J.New((Val)M_keepsakes.Keepsakes_13, G_181));
_ = J.Set(G_181, N.bloom, ref S[2891], J.New((Val)M_bloom.Bloom_24, G_181));
_ = J.Set(G_181, N.moon, ref S[2892], J.New((Val)M_moon.Moon_25, G_181));
_ = J.MN(J.Get(G_181, N.allLamps, ref S[2895]), N.push, ref S[2896], J.A0().AddAll(J.M(J.Get(G_181, N.moon, ref S[2893]), N.lights, ref S[2894])));
_ = J.Set(G_181, N.dune, ref S[2897], J.New((Val)M_dune.Dune_27, G_181));
_ = J.Set(G_181, N.storm, ref S[2898], J.New((Val)M_storm.Storm_32, G_181));
_ = J.Set(G_181, N.prism, ref S[2899], J.New((Val)M_prism.Prism_26, G_181));
_ = J.Set(G_181, N.echo, ref S[2900], J.New((Val)M_echo.Echo_22, G_181));
_ = J.Set(G_181, N.cap, ref S[2901], J.New((Val)M_cap.Cap_26, G_181));
_ = J.Set(G_181, N.bub, ref S[2902], J.New((Val)M_bub.Bub_25, G_181));
_ = J.Set(G_181, N.tee, ref S[2903], J.New((Val)M_tee.Tee_33, G_181));
_ = J.Set(G_181, N.roll, ref S[2904], J.New((Val)M_roll.Roll_32, G_181));
_ = J.Set(G_181, N.ring, ref S[2905], J.New((Val)M_ring.Ring_28, G_181));
_ = J.Set(G_181, N.year, ref S[2906], J.New((Val)M_year.Year_33, G_181));
_ = J.Set(G_181, N.tind, ref S[2907], J.New((Val)M_tind.Tind_40, G_181));
_ = J.Set(G_181, N.weir, ref S[2908], J.New((Val)M_weir.Weir_38, G_181));
_ = J.Set(G_181, N.wool, ref S[2909], J.New((Val)M_wool.Wool_41, G_181));
_ = J.Set(G_181, N.trun, ref S[2910], J.New((Val)M_trun.Trun_41, G_181));
_ = J.Set(G_181, N.lode, ref S[2911], J.New((Val)M_lode.Lode_33, G_181));
_ = J.Set(G_181, N.slip, ref S[2912], J.New((Val)M_slip.Slip_35, G_181));
_ = J.Set(G_181, N.sway, ref S[2913], J.New((Val)M_sway.Sway_42, G_181));
_ = J.Set(G_181, N.span, ref S[2914], J.New((Val)M_span.Span_41, G_181));
_ = J.Set(G_181, N.mum, ref S[2915], J.New((Val)M_mum.Mum_34, G_181));
_ = J.Set(G_181, N.gliss, ref S[2916], J.New((Val)M_gliss.Gliss_46, G_181));
_ = J.MN(J.Get(G_181, N.allLamps, ref S[2957]), N.push, ref S[2958], J.A0().AddAll(J.M(J.Get(G_181, N.gliss, ref S[2917]), N.lights, ref S[2918])).AddAll(J.M(J.Get(G_181, N.slip, ref S[2919]), N.lights, ref S[2920])).AddAll(J.M(J.Get(G_181, N.sway, ref S[2921]), N.lights, ref S[2922])).AddAll(J.M(J.Get(G_181, N.span, ref S[2923]), N.lights, ref S[2924])).AddAll(J.M(J.Get(G_181, N.mum, ref S[2925]), N.lights, ref S[2926])).AddAll(J.M(J.Get(G_181, N.lode, ref S[2927]), N.lights, ref S[2928])).AddAll(J.M(J.Get(G_181, N.trun, ref S[2929]), N.lights, ref S[2930])).AddAll(J.M(J.Get(G_181, N.wool, ref S[2931]), N.lights, ref S[2932])).AddAll(J.M(J.Get(G_181, N.weir, ref S[2933]), N.lights, ref S[2934])).AddAll(J.M(J.Get(G_181, N.tind, ref S[2935]), N.lights, ref S[2936])).AddAll(J.M(J.Get(G_181, N.year, ref S[2937]), N.lights, ref S[2938])).AddAll(J.M(J.Get(G_181, N.ring, ref S[2939]), N.lights, ref S[2940])).AddAll(J.M(J.Get(G_181, N.roll, ref S[2941]), N.lights, ref S[2942])).AddAll(J.M(J.Get(G_181, N.tee, ref S[2943]), N.lights, ref S[2944])).AddAll(J.M(J.Get(G_181, N.dune, ref S[2945]), N.lights, ref S[2946])).AddAll(J.M(J.Get(G_181, N.storm, ref S[2947]), N.lights, ref S[2948])).AddAll(J.M(J.Get(G_181, N.prism, ref S[2949]), N.lights, ref S[2950])).AddAll(J.M(J.Get(G_181, N.echo, ref S[2951]), N.lights, ref S[2952])).AddAll(J.M(J.Get(G_181, N.cap, ref S[2953]), N.lights, ref S[2954])).AddAll(J.M(J.Get(G_181, N.bub, ref S[2955]), N.lights, ref S[2956])));
_ = J.Set(G_181, N.sun, ref S[2959], J.New((Val)M_sun.Sun_32, G_181));
_ = J.MN(J.Get(G_181, N.allLamps, ref S[2962]), N.push, ref S[2963], J.A0().AddAll(J.M(J.Get(G_181, N.sun, ref S[2960]), N.lights, ref S[2961])));
_ = J.Set(G_181, N.extras, ref S[2992], J.A(J.Get(G_181, N.rime, ref S[2964]), J.Get(G_181, N.clock, ref S[2965]), J.Get(G_181, N.tide, ref S[2966]), J.Get(G_181, N.bloom, ref S[2967]), J.Get(G_181, N.moon, ref S[2968]), J.Get(G_181, N.dune, ref S[2969]), J.Get(G_181, N.storm, ref S[2970]), J.Get(G_181, N.prism, ref S[2971]), J.Get(G_181, N.echo, ref S[2972]), J.Get(G_181, N.cap, ref S[2973]), J.Get(G_181, N.bub, ref S[2974]), J.Get(G_181, N.tee, ref S[2975]), J.Get(G_181, N.roll, ref S[2976]), J.Get(G_181, N.ring, ref S[2977]), J.Get(G_181, N.year, ref S[2978]), J.Get(G_181, N.tind, ref S[2979]), J.Get(G_181, N.weir, ref S[2980]), J.Get(G_181, N.wool, ref S[2981]), J.Get(G_181, N.trun, ref S[2982]), J.Get(G_181, N.lode, ref S[2983]), J.Get(G_181, N.slip, ref S[2984]), J.Get(G_181, N.sway, ref S[2985]), J.Get(G_181, N.span, ref S[2986]), J.Get(G_181, N.mum, ref S[2987]), J.Get(G_181, N.gliss, ref S[2988]), J.Get(G_181, N.guardians, ref S[2989]), J.Get(G_181, N.keepsakes, ref S[2990]), J.Get(G_181, N.sun, ref S[2991])));
_ = J.Set(G_181, N.voyage, ref S[2993], J.New((Val)M_voyage.Voyage_21, G_181));
_ = J.Set(G_181, N.backdrop, ref S[2994], J.New((Val)M_backdrop.Backdrop_17, G_181, scene_162, sky_172, sunDir_164));
_ = J.M(J.Get(G_181, N.quests, ref S[2995]), N.restore, ref S[2996]);
_ = J.M(J.Get(G_181, N.wonders, ref S[2997]), N.restore, ref S[2998]);
_ = J.M(J.Get(G_181, N.cinder, ref S[2999]), N.restore, ref S[3000]);
_ = J.M(J.Get(G_181, N.cisles, ref S[3001]), N.restore, ref S[3002]);
{ Arr t295 = J.It(J.Get(G_181, N.extras, ref S[3003])); for (int it295 = 0; it295 < t295.n; it295++) { Val m_776 = t295.a[it295];
{ _ = J.M(m_776, N.restore, ref S[3004]);
} } }
_ = J.M(J.Get(G_181, N.voyage, ref S[3005]), N.restore, ref S[3006]);
{ Arr t296 = J.It(J.Get(G_181, N.caches, ref S[3007])); for (int it296 = 0; it296 < t296.n; it296++) { Val c_777 = t296.a[it296];
{ if (J.T(J.GetK(J.Get(J.Get(G_181, N.state, ref S[3008]), N.caches, ref S[3009]), J.Get(c_777, N.to, ref S[3010])))) { _ = J.Set(J.Get(J.Get(c_777, N.lid, ref S[3013]), N.rotation, ref S[3014]), N.x, ref S[3015], (-1.2d));
_ = J.Set(J.Get(J.Get(c_777, N.lid, ref S[3018]), N.position, ref S[3019]), N.z, ref S[3020], (-0.3d));
_ = J.Set(J.Get(c_777, N.glow, ref S[3022]), N.visible, ref S[3023], false);
}
} } }
_ = Lib.Await(step_747(0.76d, "Setting out the villages…"));
_ = J.Set(G_181, N.home, ref S[3024], J.New((Val)M_home.Home_25, G_181));
Val s_754 = J.Get(G_181, N.state, ref S[3025]);
_ = slotWisps_198();
_ = J.Set(J.Get(G_181, N.player, ref S[3028]), N.maxHp, ref S[3029], J.Get(s_754, N.maxHp, ref S[3027]));
_ = J.Set(J.Get(G_181, N.player, ref S[3032]), N.hp, ref S[3033], J.Get(s_754, N.maxHp, ref S[3031]));
{ Arr t302 = J.Walk(J.Get(s_754, N.motesTaken, ref S[3034])); for (int it302 = 0; it302 < t302.n; it302++) { string i_778 = J.S(t302.a[it302]);
{ _ = J.M(J.Get(G_181, N.motes, ref S[3035]), N.kill, ref S[3036], J.N(i_778));
} } }
_ = J.Set(G_181, N.heartOf, ref S[3096], (Val)J.O0().Put(N.main, J.Get(G_181, N.heart, ref S[3037])).Put(N.mist, J.Get(G_181, N.heart2, ref S[3038])).Put(N.gale, J.Get(G_181, N.heart4, ref S[3039])).Put(N.dusk, J.Get(G_181, N.heart5, ref S[3040])).Put(N.hush, J.Get(G_181, N.heart3, ref S[3041])).Put(N.cinder, J.Get(J.Get(G_181, N.cinder, ref S[3042]), N.heart, ref S[3043])).Spread(J.Get(J.Get(G_181, N.cisles, ref S[3044]), N.hearts, ref S[3045])).Put(N.rime, J.Get(J.Get(G_181, N.rime, ref S[3046]), N.heart, ref S[3047])).Put(N.clock, J.Get(J.Get(G_181, N.clock, ref S[3048]), N.heart, ref S[3049])).Put(N.tide, J.Get(J.Get(G_181, N.tide, ref S[3050]), N.heart, ref S[3051])).Put(N.bloom, J.Get(J.Get(G_181, N.bloom, ref S[3052]), N.heart, ref S[3053])).Put(N.moon, J.Get(J.Get(G_181, N.moon, ref S[3054]), N.heart, ref S[3055])).Put(N.dune, J.Get(J.Get(G_181, N.dune, ref S[3056]), N.heart, ref S[3057])).Put(N.storm, J.Get(J.Get(G_181, N.storm, ref S[3058]), N.heart, ref S[3059])).Put(N.prism, J.Get(J.Get(G_181, N.prism, ref S[3060]), N.heart, ref S[3061])).Put(N.echo, J.Get(J.Get(G_181, N.echo, ref S[3062]), N.heart, ref S[3063])).Put(N.cap, J.Get(J.Get(G_181, N.cap, ref S[3064]), N.heart, ref S[3065])).Put(N.bub, J.Get(J.Get(G_181, N.bub, ref S[3066]), N.heart, ref S[3067])).Put(N.tee, J.Get(J.Get(G_181, N.tee, ref S[3068]), N.heart, ref S[3069])).Put(N.roll, J.Get(J.Get(G_181, N.roll, ref S[3070]), N.heart, ref S[3071])).Put(N.ring, J.Get(J.Get(G_181, N.ring, ref S[3072]), N.heart, ref S[3073])).Put(N.year, J.Get(J.Get(G_181, N.year, ref S[3074]), N.heart, ref S[3075])).Put(N.tind, J.Get(J.Get(G_181, N.tind, ref S[3076]), N.heart, ref S[3077])).Put(N.weir, J.Get(J.Get(G_181, N.weir, ref S[3078]), N.heart, ref S[3079])).Put(N.wool, J.Get(J.Get(G_181, N.wool, ref S[3080]), N.heart, ref S[3081])).Put(N.trun, J.Get(J.Get(G_181, N.trun, ref S[3082]), N.heart, ref S[3083])).Put(N.lode, J.Get(J.Get(G_181, N.lode, ref S[3084]), N.heart, ref S[3085])).Put(N.slip, J.Get(J.Get(G_181, N.slip, ref S[3086]), N.heart, ref S[3087])).Put(N.sway, J.Get(J.Get(G_181, N.sway, ref S[3088]), N.heart, ref S[3089])).Put(N.span, J.Get(J.Get(G_181, N.span, ref S[3090]), N.heart, ref S[3091])).Put(N.mum, J.Get(J.Get(G_181, N.mum, ref S[3092]), N.heart, ref S[3093])).Put(N.gliss, J.Get(J.Get(G_181, N.gliss, ref S[3094]), N.heart, ref S[3095])));
_ = J.Set(G_181, N.lampsOf, ref S[3101], J.O(L48, J.Get(G_181, N.braziers, ref S[3097]), J.Get(G_181, N.springs, ref S[3098]), J.Get(G_181, N.chimes, ref S[3099]), J.Get(G_181, N.pyres, ref S[3100])));
{ Arr t303 = J.Walk(J.Get(G_181, N.lampsOf, ref S[3102])); for (int it303 = 0; it303 < t303.n; it303++) { string id_779 = J.S(t303.a[it303]);
{ Val arr_780 = default(Val);
arr_780 = J.GetK(s_754, J.Get(J.GetK(ISLE_182, id_779), N.lampKey, ref S[3103]));
_ = J.M(J.GetK(J.Get(G_181, N.lampsOf, ref S[3104]), id_779), N.forEach, ref S[3105], J.F2((_273, b_781, i_782) => { if (J.T(J.GetK(arr_780, i_782))) { _ = J.M(b_781, N.kindle, ref S[3106], G_181, true);
}
return default(Val);
}));
_ = J.M(J.GetK(J.Get(G_181, N.heartOf, ref S[3107]), id_779), N.setProgress, ref S[3108], sum_185(arr_780));
} } }
{ Arr t304 = J.It(J.Get(G_181, N.sparks, ref S[3109])); for (int it304 = 0; it304 < t304.n; it304++) { Val sp_783 = t304.a[it304];
{ if (J.T(J.GetK(J.Get(s_754, N.sparks, ref S[3110]), J.Get(sp_783, N.id, ref S[3111])))) { _ = J.M(sp_783, N.take, ref S[3112]);
}
} } }
_ = J.M(M_ui.ui_15, N.sparks, ref S[3113], J.KeyN(J.Get(s_754, N.sparks, ref S[3114])), J.Len(J.Get(G_181, N.sparks, ref S[3115])));
{ Arr t305 = J.It(J.Get(G_181, N.brambles, ref S[3116])); for (int it305 = 0; it305 < t305.n; it305++) { Val b_784 = t305.a[it305];
{ if (J.T(J.GetK(J.A(J.At(J.Get(s_754, N.braziers, ref S[3117]), 1d), J.At(J.Get(s_754, N.springs, ref S[3118]), 2d), J.At(J.Get(s_754, N.pyres, ref S[3119]), 1d)), J.Get(b_784, N.group, ref S[3120])))) { _ = J.Set(b_784, N.state, ref S[3121], 1d);
_ = J.Set(b_784, N.t, ref S[3122], 2d);
}
} } }
if (((J.T(J.At(J.Get(s_754, N.springs, ref S[3123]), 0d)) && J.T(J.At(J.Get(s_754, N.springs, ref S[3124]), 1d))) && J.T(J.At(J.Get(s_754, N.springs, ref S[3125]), 2d)))) { _ = J.Set(M_world.LAKE_85, N.level, ref S[3127], J.Get(M_world.LAKE_85, N.full, ref S[3126]));
}
if (J.T(J.Get(s_754, N.heart3, ref S[3128]))) { _ = J.Set(J.Get(M_shaders.U_3, N.uGlobal, ref S[3130]), N.value, ref S[3131], 1d);
_ = J.Set(J.Get(G_181, N.hush, ref S[3133]), N.dead, ref S[3134], true);
_ = J.Set(J.Get(J.Get(G_181, N.hush, ref S[3137]), N.obj, ref S[3138]), N.visible, ref S[3139], false);
_ = J.M(J.Get(G_181, N.heart3, ref S[3140]), N.setProgress, ref S[3141], 3d);
{ Arr t309 = J.It(J.Get(G_181, N.arenaLamps, ref S[3142])); for (int it309 = 0; it309 < t309.n; it309++) { Val l_785 = t309.a[it309];
{ if (J.T(J.Get(l_785, N.light, ref S[3143]))) { _ = J.M(l_785, N.light, ref S[3144], G_181, true);
} else { _ = J.M(l_785, N.wake, ref S[3145], G_181, true);
}
} } }
}
{ Arr t310 = J.It(ORDER_183); for (int it310 = 0; it310 < t310.n; it310++) { Val id_786 = t310.a[it310];
{ if (J.T(J.GetK(s_754, J.Get(J.GetK(ISLE_182, id_786), N.flag, ref S[3146])))) { Val h_787 = J.GetK(J.Get(G_181, N.heartOf, ref S[3147]), id_786);
_ = J.Set(h_787, N.awake, ref S[3148], true);
_ = J.Set(h_787, N.wave, ref S[3149], J.GetK(WAVE_214, id_786));
{ Arr t311 = J.It(J.Get(G_181, N.gloomlings, ref S[3150])); for (int it311 = 0; it311 < t311.n; it311++) { Val g_788 = t311.a[it311];
{ if (J.Eq(J.Get(g_788, N.isle, ref S[3151]), id_786)) { _ = J.Set(g_788, N.dead, ref S[3152], true);
_ = J.Set(J.Get(g_788, N.obj, ref S[3154]), N.visible, ref S[3155], false);
}
} } }
}
} } }
_ = makeFerry_223((J.T(J.GetK(J.Get(M_world.world_156, N.docks, ref S[3156]), J.Get(s_754, N.checkpoint, ref S[3157]))) ? J.Get(s_754, N.checkpoint, ref S[3158]) : (Val)((J.Eq(J.Get(s_754, N.checkpoint, ref S[3159]), (Val)("arena")) ? "hush" : "home"))));
_ = J.Set(G_181, N.region, ref S[3161], J.Get(s_754, N.checkpoint, ref S[3160]));
_ = J.Set(s_754, N.up, ref S[3163], (J.T(out Val t313, J.Get(s_754, N.up, ref S[3162])) ? t313 : (Val)J.O0()));
if (J.T(J.M(params_147, N.get, ref S[3164], "up"))) { { Arr t314 = J.It(UPGRADES_202); for (int it314 = 0; it314 < t314.n; it314++) { Val u_789 = t314.a[it314];
{ _ = J.SetK(J.Get(s_754, N.up, ref S[3167]), J.Get(u_789, N.id, ref S[3166]), 1d);
} } }
}
_ = J.M(J.Get(G_181, N.home, ref S[3168]), N.restore, ref S[3169]);
_ = applyUpgrades_203();
_ = growHome_205(false);
_ = J.Set(G_181, N.missions, ref S[3170], J.New((Val)M_missions.Missions_16, G_181));
_ = J.M(J.Get(G_181, N.missions, ref S[3171]), N.restore, ref S[3172]);
_ = J.Set(G_181, N.folk, ref S[3173], J.New((Val)M_folk.Folk_20, G_181));
_ = J.M(J.Get(G_181, N.folk, ref S[3174]), N.restore, ref S[3175]);
_ = J.M(J.Get(G_181, N.extras, ref S[3176]), N.push, ref S[3177], J.Get(G_181, N.folk, ref S[3178]));
_ = J.Set(G_181, N.feats, ref S[3179], J.New((Val)M_feats.Feats_2, G_181));
_ = J.M(J.Get(G_181, N.extras, ref S[3180]), N.push, ref S[3181], J.Get(G_181, N.feats, ref S[3182]));
_ = J.Set(G_181, N.story, ref S[3185], J.New((Val)M_story.Story_20, G_181, ISLE_182, J.Get(J.Get(G_181, N.missions, ref S[3183]), N.gate, ref S[3184])));
_ = J.M(J.Get(G_181, N.extras, ref S[3186]), N.push, ref S[3187], J.Get(G_181, N.story, ref S[3188]));
if (J.T(J.M(params_147, N.get, ref S[3189], "told"))) { _ = J.Set(J.Get(J.Get(G_181, N.story, ref S[3193]), N.S, ref S[3194]), N.told, ref S[3195], J.N(J.M(params_147, N.get, ref S[3192], "told")));
}
_ = goHome_254();
_ = J.Set(G_181, N.spire, ref S[3196], J.New((Val)M_spire.Spire_23, G_181));
_ = J.M(J.Get(G_181, N.spire, ref S[3197]), N.restore, ref S[3198]);
_ = J.M(J.Get(G_181, N.extras, ref S[3199]), N.push, ref S[3200], J.Get(G_181, N.spire, ref S[3201]));
_ = J.Set(G_181, N.well, ref S[3202], J.New((Val)M_well.Well_14, G_181));
_ = J.M(J.Get(G_181, N.well, ref S[3203]), N.restore, ref S[3204]);
_ = J.M(J.Get(G_181, N.extras, ref S[3205]), N.push, ref S[3206], J.Get(G_181, N.well, ref S[3207]));
_ = J.Set(G_181, N.tower, ref S[3208], J.New((Val)M_tower.Tower_21, G_181));
_ = J.M(J.Get(G_181, N.tower, ref S[3209]), N.restore, ref S[3210]);
_ = J.M(J.Get(G_181, N.extras, ref S[3211]), N.push, ref S[3212], J.Get(G_181, N.tower, ref S[3213]));
_ = J.Set(G_181, N.forge, ref S[3214], J.New((Val)M_forge.Forge_22, G_181));
_ = J.M(J.Get(G_181, N.forge, ref S[3215]), N.restore, ref S[3216]);
_ = J.M(J.Get(G_181, N.extras, ref S[3217]), N.push, ref S[3218], J.Get(G_181, N.forge, ref S[3219]));
_ = J.Set(G_181, N.vault, ref S[3220], J.New((Val)M_vault.Vault_17, G_181));
_ = J.M(J.Get(G_181, N.vault, ref S[3221]), N.restore, ref S[3222]);
_ = J.M(J.Get(G_181, N.extras, ref S[3223]), N.push, ref S[3224], J.Get(G_181, N.vault, ref S[3225]));
_ = J.Set(G_181, N.grotto, ref S[3226], J.New((Val)M_grotto.Grotto_23, G_181));
_ = J.M(J.Get(G_181, N.grotto, ref S[3227]), N.restore, ref S[3228]);
_ = J.M(J.Get(G_181, N.extras, ref S[3229]), N.push, ref S[3230], J.Get(G_181, N.grotto, ref S[3231]));
_ = J.Set(G_181, N.thornkeep, ref S[3232], J.New((Val)M_thornkeep.Thornkeep_13, G_181));
_ = J.M(J.Get(G_181, N.thornkeep, ref S[3233]), N.restore, ref S[3234]);
_ = J.M(J.Get(G_181, N.extras, ref S[3235]), N.push, ref S[3236], J.Get(G_181, N.thornkeep, ref S[3237]));
_ = J.Set(G_181, N.pyramid, ref S[3238], J.New((Val)M_pyramid.Pyramid_14, G_181));
_ = J.M(J.Get(G_181, N.pyramid, ref S[3239]), N.restore, ref S[3240]);
_ = J.M(J.Get(G_181, N.extras, ref S[3241]), N.push, ref S[3242], J.Get(G_181, N.pyramid, ref S[3243]));
_ = J.Set(G_181, N.stormtower, ref S[3244], J.New((Val)M_stormtower.StormTower_14, G_181));
_ = J.M(J.Get(G_181, N.stormtower, ref S[3245]), N.restore, ref S[3246]);
_ = J.M(J.Get(G_181, N.extras, ref S[3247]), N.push, ref S[3248], J.Get(G_181, N.stormtower, ref S[3249]));
_ = J.Set(G_181, N.kaleido, ref S[3250], J.New((Val)M_kaleido.Kaleido_6, G_181));
_ = J.M(J.Get(G_181, N.kaleido, ref S[3251]), N.restore, ref S[3252]);
_ = J.M(J.Get(G_181, N.extras, ref S[3253]), N.push, ref S[3254], J.Get(G_181, N.kaleido, ref S[3255]));
_ = J.Set(G_181, N.sporeway, ref S[3256], J.New((Val)M_sporeway.Sporeway_6, G_181));
_ = J.M(J.Get(G_181, N.sporeway, ref S[3257]), N.restore, ref S[3258]);
_ = J.M(J.Get(G_181, N.extras, ref S[3259]), N.push, ref S[3260], J.Get(G_181, N.sporeway, ref S[3261]));
_ = J.Set(G_181, N.bell, ref S[3262], J.New((Val)M_bell.Bell_11, G_181));
_ = J.M(J.Get(G_181, N.bell, ref S[3263]), N.restore, ref S[3264]);
_ = J.M(J.Get(G_181, N.extras, ref S[3265]), N.push, ref S[3266], J.Get(G_181, N.bell, ref S[3267]));
_ = J.Set(G_181, N.scalehouse, ref S[3268], J.New((Val)M_scalehouse.Scalehouse_8, G_181));
_ = J.M(J.Get(G_181, N.scalehouse, ref S[3269]), N.restore, ref S[3270]);
_ = J.M(J.Get(G_181, N.extras, ref S[3271]), N.push, ref S[3272], J.Get(G_181, N.scalehouse, ref S[3273]));
_ = J.Set(G_181, N.mill, ref S[3274], J.New((Val)M_mill.Mill_13, G_181));
_ = J.M(J.Get(G_181, N.mill, ref S[3275]), N.restore, ref S[3276]);
_ = J.M(J.Get(G_181, N.extras, ref S[3277]), N.push, ref S[3278], J.Get(G_181, N.mill, ref S[3279]));
_ = J.Set(G_181, N.gyre, ref S[3280], J.New((Val)M_gyre.Gyre_21, G_181));
_ = J.M(J.Get(G_181, N.gyre, ref S[3281]), N.restore, ref S[3282]);
_ = J.M(J.Get(G_181, N.extras, ref S[3283]), N.push, ref S[3284], J.Get(G_181, N.gyre, ref S[3285]));
_ = J.Set(G_181, N.alm, ref S[3286], J.New((Val)M_almanac.Almanac_16, G_181));
_ = J.M(J.Get(G_181, N.alm, ref S[3287]), N.restore, ref S[3288]);
_ = J.M(J.Get(G_181, N.extras, ref S[3289]), N.push, ref S[3290], J.Get(G_181, N.alm, ref S[3291]));
_ = J.Set(G_181, N.gran, ref S[3292], J.New((Val)M_granary.Granary_21, G_181));
_ = J.M(J.Get(G_181, N.gran, ref S[3293]), N.restore, ref S[3294]);
_ = J.M(J.Get(G_181, N.extras, ref S[3295]), N.push, ref S[3296], J.Get(G_181, N.gran, ref S[3297]));
_ = J.Set(G_181, N.wstair, ref S[3298], J.New((Val)M_waterstair.Waterstair_20, G_181));
_ = J.M(J.Get(G_181, N.wstair, ref S[3299]), N.restore, ref S[3300]);
_ = J.M(J.Get(G_181, N.extras, ref S[3301]), N.push, ref S[3302], J.Get(G_181, N.wstair, ref S[3303]));
_ = J.Set(G_181, N.barn, ref S[3304], J.New((Val)M_barn.Barn_19, G_181));
_ = J.M(J.Get(G_181, N.barn, ref S[3305]), N.restore, ref S[3306]);
_ = J.M(J.Get(G_181, N.extras, ref S[3307]), N.push, ref S[3308], J.Get(G_181, N.barn, ref S[3309]));
_ = J.Set(G_181, N.round, ref S[3310], J.New((Val)M_roundhouse.Roundhouse_24, G_181));
_ = J.M(J.Get(G_181, N.round, ref S[3311]), N.restore, ref S[3312]);
_ = J.M(J.Get(G_181, N.extras, ref S[3313]), N.push, ref S[3314], J.Get(G_181, N.round, ref S[3315]));
_ = J.Set(G_181, N.lstar, ref S[3316], J.New((Val)M_lodestar.Lodestar_21, G_181));
_ = J.M(J.Get(G_181, N.lstar, ref S[3317]), N.restore, ref S[3318]);
_ = J.M(J.Get(G_181, N.extras, ref S[3319]), N.push, ref S[3320], J.Get(G_181, N.lstar, ref S[3321]));
_ = J.Set(G_181, N.skiln, ref S[3322], J.New((Val)M_kiln.Kiln_21, G_181));
_ = J.M(J.Get(G_181, N.skiln, ref S[3323]), N.restore, ref S[3324]);
_ = J.M(J.Get(G_181, N.extras, ref S[3325]), N.push, ref S[3326], J.Get(G_181, N.skiln, ref S[3327]));
_ = J.Set(G_181, N.oak, ref S[3328], J.New((Val)M_oak.Oak_20, G_181));
_ = J.M(J.Get(G_181, N.oak, ref S[3329]), N.restore, ref S[3330]);
_ = J.M(J.Get(G_181, N.extras, ref S[3331]), N.push, ref S[3332], J.Get(G_181, N.oak, ref S[3333]));
_ = J.Set(G_181, N.spin, ref S[3334], J.New((Val)M_spin.Spin_12, G_181));
_ = J.M(J.Get(G_181, N.spin, ref S[3335]), N.restore, ref S[3336]);
_ = J.M(J.Get(G_181, N.extras, ref S[3337]), N.push, ref S[3338], J.Get(G_181, N.spin, ref S[3339]));
_ = J.Set(G_181, N.play, ref S[3340], J.New((Val)M_playhouse.Playhouse_17, G_181));
_ = J.M(J.Get(G_181, N.play, ref S[3341]), N.restore, ref S[3342]);
_ = J.M(J.Get(G_181, N.extras, ref S[3343]), N.push, ref S[3344], J.Get(G_181, N.play, ref S[3345]));
_ = J.Set(G_181, N.rlight, ref S[3346], J.New((Val)M_rimelight.Rimelight_19, G_181));
_ = J.M(J.Get(G_181, N.rlight, ref S[3347]), N.restore, ref S[3348]);
_ = J.M(J.Get(G_181, N.extras, ref S[3349]), N.push, ref S[3350], J.Get(G_181, N.rlight, ref S[3351]));
_ = J.Set(G_181, N.isleName, ref S[3353], J.F1((_274, id_790) => (J.T(out Val t317, (J.NN(out Val t318, J.GetK(ISLE_182, id_790)) ? J.Get(t318, N.name, ref S[3352]) : default(Val))) ? t317 : id_790)));
_ = J.Set(G_181, N.celebrate, ref S[3354], celebrate_252_v);
_ = J.Set(G_181, N.onSunRekindled, ref S[3355], sunEnding_251_v);
if (J.T(J.M(params_147, N.get, ref S[3356], "shards"))) { { double k_791 = 0d;
for (; (k_791 < J.N(J.M(params_147, N.get, ref S[3358], "shards"))); k_791++) { { _ = J.SetK(J.Get(s_754, N.shards, ref S[3360]), ("test-" + J.S(k_791)), 1d);
} } }
}
_ = J.Set(G_181, N.bond, ref S[3361], J.New((Val)M_bond.Bond_7, G_181));
_ = J.M(J.Get(G_181, N.bond, ref S[3362]), N.restore, ref S[3363]);
_ = J.Set(G_181, N.atlas, ref S[3364], J.New((Val)M_atlas.Atlas_23, G_181, ISLE_182));
_ = J.Set(G_181, N.ray, ref S[3365], J.New((Val)M_skyray.SkyRay_22, G_181));
_ = J.Set(G_181, N.charms, ref S[3366], J.New((Val)M_charms.Charms_6, G_181));
_ = applyUpgrades_203();
if (J.T(J.M(params_147, N.get, ref S[3367], "ray"))) { _ = J.Set(J.Get(G_181, N.state, ref S[3369]), N.ray, ref S[3370], 1d);
}
_ = J.Set(G_181, N.roadOpen, ref S[3371], roadOpen_217_v);
if (J.T(J.M(params_147, N.get, ref S[3372], "evo"))) { { Arr t321 = J.It(J.Get(J.Get(G_181, N.state, ref S[3373]), N.wisps, ref S[3374])); for (int it321 = 0; it321 < t321.n; it321++) { Val k_792 = t321.a[it321];
{ _ = J.M(J.Get(G_181, N.bond, ref S[3375]), N.evolve, ref S[3376], k_792, true);
} } }
}
if (J.T(J.Get(s_754, N.lighthouse, ref S[3377]))) { _ = applyLighthouse_212(true);
}
if (!J.T(J.Get(s_754, N.crown, ref S[3378]))) { Val b_793 = (Val)new Three.Mesh((Val)new Three.OctahedronGeometry(0.55d, 0d), (Val)new Three.MeshBasicMaterial(J.O(L49, 16752324d)));
_ = J.M(J.Get(b_793, N.position, ref S[3379]), N.copy, ref S[3380], M_world.P_134((Val)("crown"), 0d, 0d, 1.6d));
_ = J.M(b_793, N.add, ref S[3381], M_fx.glowSprite_24((Val)(16743088d), 5d, 0.8d));
_ = J.M(scene_162, N.add, ref S[3382], b_793);
_ = J.Set(G_181, N.blossom, ref S[3383], b_793);
_ = J.Set(G_181, N.blossomY, ref S[3386], J.Y(J.Get(b_793, N.position, ref S[3384]), ref S[3385]));
}
_ = J.M(M_ui.ui_15, N.motes, ref S[3387], J.Get(s_754, N.motes, ref S[3388]));
_ = J.M(J.Get(G_181, N.player, ref S[3389]), N.teleport, ref S[3390], (J.T(J.GetK(SPAWN_196, J.Get(s_754, N.checkpoint, ref S[3391]))) ? J.CS(J.GetK(J.Tmp(out Val t322, SPAWN_196), J.Get(s_754, N.checkpoint, ref S[3392])), t322) : J.M(SPAWN_196, N.home, ref S[3393])), Math.PI);
_ = J.Set(cam_191, N.yaw, ref S[3394], 0.5d);
Val tp_755 = J.M(params_147, N.get, ref S[3395], "tp");
if (J.T(tp_755)) { Val t323 = J.M(J.M(tp_755, N.split, ref S[3396], ","), N.map, ref S[3397], Lib.g_Number);
Val x_794 = J.At(t323, 0d);
Val y_795 = J.At(t323, 1d);
Val z_796 = J.At(t323, 2d);
_ = J.M(J.Get(G_181, N.player, ref S[3398]), N.teleport, ref S[3399], (Val)new Three.Vector3(x_794, y_795, z_796));
}
if (J.T(J.M(params_147, N.get, ref S[3400], "yaw"))) { _ = J.Set(cam_191, N.yaw, ref S[3402], J.N(J.M(params_147, N.get, ref S[3401], "yaw")));
}
if (J.T(J.M(params_147, N.get, ref S[3403], "pitch"))) { _ = J.Set(cam_191, N.pitch, ref S[3405], J.N(J.M(params_147, N.get, ref S[3404], "pitch")));
}
_ = J.Set(J.Get(J.Get(J.Get(G_181, N.player, ref S[3409]), N.root, ref S[3410]), N.userData, ref S[3411]), N.global, ref S[3412], true);
_ = J.Set(J.Get(J.Get(J.Get(G_181, N.ferryStone, ref S[3416]), N.mesh, ref S[3417]), N.userData, ref S[3418]), N.global, ref S[3419], true);
_ = J.Set(J.Get(sky_172, N.userData, ref S[3421]), N.global, ref S[3422], true);
_ = J.Set(J.Get(cloudSea_173, N.userData, ref S[3424]), N.global, ref S[3425], true);
_ = J.Set(M_world.world_156, N.onGrass, ref S[3426], J.F1((_275, gm_797) => M_levels.placeNew_13(gm_797)));
_ = J.Set(G_181, N.needWorld, ref S[3427], needWorld_279_v);
_ = J.Set(G_181, N.region, ref S[3438], (J.T(out Val t328, M_world.regionAt_124(J.Xn(J.Get(J.Get(G_181, N.player, ref S[3428]), N.pos, ref S[3429]), ref S[3430]), J.Zn(J.Get(J.Get(G_181, N.player, ref S[3431]), N.pos, ref S[3432]), ref S[3433]), J.Y(J.Get(J.Get(G_181, N.player, ref S[3434]), N.pos, ref S[3435]), ref S[3436]))) ? t328 : J.Get(G_181, N.region, ref S[3437])));
{ Val lv_798 = M_levels.levelFor_14(J.Get(G_181, N.region, ref S[3439]));
Val w_799 = M_world.worldKey_159(lv_798);
_ = M_levels.showLevel_12(J.O(L50, scene_162, true), lv_798);
_ = (things_277 = (Val)J.A0().AddAll(J.Get(scene_162, N.children, ref S[3440])));
Val steps_800 = worldSteps_278(w_799);
double t_801 = Lib.Now();
{ double i_802 = 0d;
for (; (i_802 < J.Len(steps_800)); i_802++) { { _ = J.CS(J.GetK(J.Tmp(out Val t329, steps_800), i_802), t329);
if (((Lib.Now() - t_801) > 60d)) { _ = Lib.Await(step_747((0.78d + ((0.11d * (i_802 + 1d)) / J.Len(steps_800))), "Growing the grass…"));
_ = (t_801 = Lib.Now());
}
} } }
_ = J.M(built_275, N.add, ref S[3441], w_799);
_ = M_levels.showLevel_12(G_181, lv_798);
}
_ = updateCamera_195(0d, true);
_ = Lib.Await(step_747(0.89d, "Painting the world…"));
_ = Lib.Await(prepareShaders_274(J.F3((_276, k_803, n_804, all_805) => J.M(M_ui.ui_15, N.loadProgress, ref S[3442], (0.89d + (0.1d * J.N(k_803))), string.Concat("Painting the world… ", J.S(n_804), " of ", J.S(all_805))))));
_ = Lib.Await(step_747(1d, "Opening the gate…"));
_ = J.Set(G_181, N.mode, ref S[3443], "title");
_ = J.Set(G_181, N.ready, ref S[3444], true);
_ = J.Set(REPORT_280, N.done, ref S[3445], Lib.Round(Lib.Now()));
_ = report_281();
_ = J.M(M_ui.ui_15, N.titleReady, ref S[3446]);
_ = drawTitle_270();
_ = J.M(Lib.g_localStorage, N.removeItem, ref S[3447], BOOT_KEY_156);
if (J.T(crashed_157)) { _ = J.M(M_ui.ui_15, N.hint, ref S[3448], "The last visit did not finish loading, so picture quality is now Low. You can raise it in the pause menu.", 10d);
}
_ = M_input.initInput_5(canvas_160, J.F0((_277) => { if (J.Eq(J.Get(G_181, N.mode, ref S[3449]), (Val)("play"))) { _ = M_audio.initAudio_11();
}
return default(Val);
}));
if ((J.T(J.M(params_147, N.get, ref S[3450], "autostart")) || J.T(J.M(Lib.g_sessionStorage, N.getItem, ref S[3451], "wispwild-begin")))) { _ = J.M(Lib.g_sessionStorage, N.removeItem, ref S[3452], "wispwild-begin");
_ = startPlay_273();
}
last_756 = Lib.Now();
fpsT_757 = 0d;
frames_758 = 0d;
low_759 = 0d;
tick_760 = false;
steady_761 = false;
drawn_762 = 0d;
skip_763 = false;
if ((quality_158 == 0d)) { _ = J.Set(J.Get(renderer_161, N.shadowMap, ref S[3454]), N.autoUpdate, ref S[3455], false);
}
Val frame_764(Val now_806) { _ = Lib.requestAnimationFrame(J.F1((_, a0) => frame_764(a0)));
if ((steady_761 && ((J.N(now_806) - drawn_762) < 25d))) { return default(Val);
}
_ = (drawn_762 = J.N(now_806));
double raw_807 = ((J.N(now_806) - last_756) / 1000d);
_ = (last_756 = J.N(now_806));
if ((((J.Eq(J.Get(G_181, N.mode, ref S[3456]), (Val)("play")) && !J.T(J.Get(Lib.g_document, N.hidden, ref S[3457]))) && !J.T(J.Get(G_181, N.covered, ref S[3458]))) && !skip_763)) { Val P_811 = (J.NN(out Val t331, J.Get(REPORT_280, N.play, ref S[3459])) ? t331 : (Val)J.Set(REPORT_280, N.play, ref S[3460], J.O(L51, 0d, 0d, 0d, 0d, J.A(0d, 0d, 0d, 0d))));
_ = (J.N(J.Set(P_811, N.n, ref S[3462], J.N(J.Get(P_811, N.n, ref S[3461])) + 1d)) - 1d);
_ = J.Set(P_811, N.t, ref S[3464], J.Add(J.Get(P_811, N.t, ref S[3463]), (Val)(raw_807)));
if ((raw_807 > 0.1d)) { _ = (J.N(J.Set(P_811, N.@long, ref S[3466], J.Gn(P_811, N.@long, ref S[3465]) + 1d)) - 1d);
}
if (((raw_807 > J.Gn(P_811, N.worst, ref S[3468])) && (J.N(J.Get(P_811, N.n, ref S[3470])) > 30d))) { _ = J.Set(P_811, N.worst, ref S[3471], raw_807);
_ = J.Set(P_811, N.where, ref S[3473], J.Get(G_181, N.level, ref S[3472]));
}
_ = (J.N(J.SetK(J.Tmp(out Val t332, J.Get(P_811, N.hist, ref S[3474])), J.Tmp(out double t333, ((raw_807 < 0.02d) ? 0d : ((raw_807 < 0.036d) ? 1d : ((raw_807 < 0.06d) ? 2d : 3d)))), J.N(J.GetK(t332, t333)) + 1d)) - 1d);
if (((J.N(J.Get(P_811, N.n, ref S[3475])) % 300d) == 0d)) { _ = J.Set(P_811, N.sharp, ref S[3476], resScale_176);
_ = J.Set(P_811, N.steady, ref S[3477], steady_761);
_ = J.Set(P_811, N.level, ref S[3479], J.Get(G_181, N.level, ref S[3478]));
_ = report_281();
}
}
double dt_808 = Lib.Min(0.05d, Lib.Max(0.001d, raw_807));
if (!J.T(J.M(params_147, N.get, ref S[3480], "sim"))) { _ = M_input.pollInput_6();
_ = update_247(dt_808);
}
if (J.T(J.Get(G_181, N.covered, ref S[3481]))) { _ = (skip_763 = true);
return default(Val);
}
if (skip_763) { _ = (skip_763 = false);
_ = (fpsT_757 = (frames_758 = 0d));
return default(Val);
}
Val mv_809 = J.Get(G_181, N.mapView, ref S[3482]);
if (J.T(renderPass_177)) { _ = J.Set(renderPass_177, N.scene, ref S[3484], (J.T(mv_809) ? J.Get(mv_809, N.scene, ref S[3483]) : scene_162));
_ = J.Set(renderPass_177, N.camera, ref S[3486], (J.T(mv_809) ? J.Get(mv_809, N.camera, ref S[3485]) : camera_163));
_ = J.Set(finish_178, N.enabled, ref S[3487], !J.T(mv_809));
}
Val all_810 = J.Get(scene_162, N.children, ref S[3488]);
_ = J.Set(scene_162, N.children, ref S[3493], J.M(all_810, N.filter, ref S[3489], J.F1((_279, o_812) => (J.T(out Val t337, J.Get(o_812, N.visible, ref S[3490])) ? (Val)((double)(J.I(J.N(J.Get(J.Get(o_812, N.layers, ref S[3491]), N.mask, ref S[3492]))) & J.I(1d))) : t337))));
if ((quality_158 == 0d)) { _ = J.Set(J.Get(renderer_161, N.shadowMap, ref S[3495]), N.needsUpdate, ref S[3496], (tick_760 = !tick_760));
}
try { if (J.T(composer_174)) { _ = J.M(composer_174, N.render, ref S[3497]);
} else { _ = J.M(renderer_161, N.render, ref S[3498], (J.T(mv_809) ? J.Get(mv_809, N.scene, ref S[3499]) : scene_162), (J.T(mv_809) ? J.Get(mv_809, N.camera, ref S[3500]) : camera_163));
}
} finally { _ = J.Set(scene_162, N.children, ref S[3501], all_810);
}
frames_758++;
_ = (fpsT_757 += raw_807);
if ((fpsT_757 >= 1.5d)) { double fps_813 = (frames_758 / fpsT_757);
_ = J.Set(G_181, N.fps, ref S[3502], fps_813);
_ = (frames_758 = 0d);
_ = (fpsT_757 = 0d);
if ((!J.T(J.Get(Lib.g_document, N.hidden, ref S[3503])) && !J.T(J.M(params_147, N.get, ref S[3504], "nodyn")))) { double floor_814 = ((quality_158 == 0d) ? 0.6d : 0.55d);
if (((fps_813 < (steady_761 ? 27d : 42d)) && (resScale_176 > floor_814))) { if ((++low_759 >= 2d)) { _ = (resScale_176 = Lib.Max(floor_814, (resScale_176 - 0.15d)));
_ = resize_180();
_ = (low_759 = 0d);
}
} else if (((fps_813 < 54d) && !steady_761)) { if ((++low_759 >= 2d)) { _ = (steady_761 = true);
_ = (low_759 = 0d);
}
} else { _ = (low_759 = 0d);
}

}
}
return default(Val);
}
_ = Lib.requestAnimationFrame(J.F1((_, a0) => frame_764(a0)));
return default(Val);
});
}
}
