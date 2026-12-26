// Written by unity/tools/translate from src/main.js. Do not edit: change the browser game and run the tool again.
#pragma warning disable
using System;
using Unity.IL2CPP.CompilerServices;

namespace Wisp.Js {
[Il2CppSetOption(Option.NullChecks, false), Il2CppSetOption(Option.ArrayBoundsChecks, false)]
public static class M_main {
static readonly Site[] S = new Site[3591];
static readonly Lit L0 = new Lit(N.length);
static readonly Lit L1 = new Lit(N.canvas, N.antialias, N.powerPreference);
static readonly Lit L2 = new Lit(N.left, N.right, N.top, N.bottom, N.near, N.far);
static readonly Lit L3 = new Lit(N.value);
static readonly Lit L4 = new Lit(N.quality, N.farTurn, N.scene, N.camera, N.time, N.platforms, N.player, N.MAIN_Y, N.MIST_Y, N.dark, N.darkT, N.region, N.mode, N.cut, N.ferry, N.warm, N.shakeAmt, N.state, N.shake, N.stopT, N.slowT, N.gloomTurn, N.gloomRest, N.hitStop, N.slowMo, N.addMotes, N.banner, N.hearts, N.heartsFrom, N.heartsSun, N.heartsFar, N.heartsAll, N.awakeAt, N.inLight, N.lightPushAt, N.hintOnce, N.onNearDodge, N.onHushWakes, N.onHushDefeated, N.onLamp, N.onSpring, N.onBrazier, N.onSpark, N.spinWindmill);
static readonly Lit L5 = new Lit(N.x, N.z);
static readonly Lit L6 = new Lit(N.n, N.color, N.speed, N.life, N.size);
static readonly Lit L7 = new Lit(N.main, N.mist, N.gale, N.dusk, N.hush, N.cinder, N.cspout, N.craft, N.chollow, N.rime, N.clock, N.tide, N.dune, N.storm, N.prism, N.echo, N.cap, N.bub, N.tee, N.roll, N.ring, N.year, N.tind, N.weir, N.wool, N.trun, N.lode, N.slip, N.sway, N.span, N.mum, N.gliss, N.moon, N.bloom);
static readonly Lit L8 = new Lit(N.name, N.flag, N.lampKey, N.wave, N.one, N.sub, N.goal, N.all, N.wake);
static readonly Lit L9 = new Lit(N.name, N.flag, N.wave);
static readonly Lit L10 = new Lit(N.name, N.flag, N.wave, N.goal);
static readonly Lit L11 = new Lit(N.moveX, N.moveY, N.lookX, N.lookY);
static readonly Lit L12 = new Lit(N.yaw, N.pitch, N.dist, N.target, N.idle, N.distNow);
static readonly Lit L13 = new Lit(N.reed, N.wick, N.gliss, N.mum, N.span, N.sway, N.slip, N.lode, N.trun, N.wool, N.weir, N.tind, N.year, N.ring, N.roll, N.tee, N.bub, N.cap, N.echo, N.prism, N.storm, N.spire, N.dune, N.moon, N.bloom, N.sun, N.home, N.main, N.mist, N.hush, N.arena, N.gale, N.dusk, N.cinder, N.cspout, N.craft, N.chollow, N.rime, N.clock, N.tide);
static readonly Lit L14 = new Lit(N.ember, N.gale, N.tide, N.terra);
static readonly Lit L15 = new Lit(N.id, N.name, N.desc, N.cost);
static readonly Lit L16 = new Lit(N.reed, N.wick, N.mist, N.gale, N.dusk, N.cspout, N.craft, N.chollow, N.hush);
static readonly Lit L17 = new Lit(N.rate);
static readonly Lit L18 = new Lit(N.sel, N.sure, N.controls, N.items, N.list);
static readonly Lit L19 = new Lit(N.saves, N.@new, N.erase);
static readonly Lit L20 = new Lit(N.at, N.q, N.steps, N.done, N.programs, N.paint, N.sails, N.play);
static readonly Lit L21 = new Lit(N.done);
static readonly Lit L22 = new Lit(N.color, N.flatShading);
static readonly Lit L23 = new Lit(N.wisps, N.slot1, N.slot2, N.braziers, N.springs, N.chimes, N.pyres, N.heart, N.heart2, N.heart3, N.heart4, N.heart5, N.sparks, N.sparkTier, N.blossoms, N.solved, N.runBest, N.wonders, N.caches, N.lighthouse, N.crown, N.motes, N.motesTaken, N.maxHp, N.seen, N.up, N.checkpoint);
static readonly Lit L24 = new Lit(N.s2180_, N.s2181_, N.s2182_, N.s2183_);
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
public static Val params_156;
public static string QUALITY_KEY_157;
public static string SLOT_KEY_158;
public static double SLOTS_159;
public static Val slotNums_162;
public static Val slot_163;
public static string SAVE_KEY_164;
public static string BOOT_KEY_165;
public static Val crashed_166;
public static double quality_167;
public static Val QNAMES_168;
public static Val canvas_169;
public static Val renderer_170;
public static Val scene_171;
public static Val camera_172;
public static Val sunDir_173;
public static Val hemi_174;
public static Val sun_175;
public static Val shR_176;
public static Val shU_177;
public static Val SH_178;
public static Val skyWarm_179;
public static Val skyDim_180;
public static Val sky_181;
public static Val cloudSea_182;
public static Val composer_183;
public static Val bloom_184;
public static double resScale_185;
public static Val renderPass_186;
public static Val finish_187;
public static Val G_190;
public static Val ISLE_191;
public static Val ORDER_192;
public static double saveT_196;
public static Val cam_200;
public static Val camPos_201;
public static double CAM_MIN_202;
public static Val camNear_203;
public static Val SPAWN_205;
public static Val WISP_BLURB_208;
public static Val UPGRADES_211;
public static Val WORLD_HEARTS_215;
public static Val SPARK_REWARDS_219;
public static Val WAVE_223;
public static Val CACHE_NOTES_227;
public static Val cA_237;
public static Val cB_238;
public static Val PKEYS_239;
public static Val PAL_240;
public static Val SEA_241;
public static Val shA_242;
public static Val shB_243;
public static Val shRA_244;
public static Val shRB_245;
public static bool palInit_246;
public static double fogK_247;
public static Val WX_249;
public static Val wv_250;
public static Val wp_251;
public static double wxAcc_252;
public static double boltT_253;
public static Val HOME_ORRIN_262;
public static Val TITLE_269;
public static Val ASK_274;
public static Val built_284;
public static Val begun_285;
public static Val things_286;
public static Val REPORT_289;
static Arr kept139;
static Arr kept140;
static Arr kept141;
static Arr kept142;
static Arr kept143;
static Arr kept144;
static Val readSlot_161_c; public static Val readSlot_161_v { get { if (!J.NN(readSlot_161_c)) readSlot_161_c = J.F1((_, a0) => readSlot_161(a0)); return readSlot_161_c; } }
static Val resize_189_c; public static Val resize_189_v { get { if (!J.NN(resize_189_c)) resize_189_c = J.F0((_) => resize_189()); return resize_189_c; } }
static Val openShop_213_c; public static Val openShop_213_v { get { if (!J.NN(openShop_213_c)) openShop_213_c = J.F0((_) => openShop_213()); return openShop_213_c; } }
static Val relight_220_c; public static Val relight_220_v { get { if (!J.NN(relight_220_c)) relight_220_c = J.F0((_) => relight_220()); return relight_220_c; } }
static Val roadOpen_226_c; public static Val roadOpen_226_v { get { if (!J.NN(roadOpen_226_c)) roadOpen_226_c = J.F1((_, a0) => roadOpen_226(a0)); return roadOpen_226_c; } }
static Val sunEnding_260_c; public static Val sunEnding_260_v { get { if (!J.NN(sunEnding_260_c)) sunEnding_260_c = J.F0((_) => sunEnding_260()); return sunEnding_260_c; } }
static Val celebrate_261_c; public static Val celebrate_261_v { get { if (!J.NN(celebrate_261_c)) celebrate_261_c = J.F3((_, a0, a1, a2) => celebrate_261(a0, a1, a2)); return celebrate_261_c; } }
static Val journeyPage_266_c; public static Val journeyPage_266_v { get { if (!J.NN(journeyPage_266_c)) journeyPage_266_c = J.F0((_) => journeyPage_266()); return journeyPage_266_c; } }
static Val optionsMenu_267_c; public static Val optionsMenu_267_v { get { if (!J.NN(optionsMenu_267_c)) optionsMenu_267_c = J.F0((_) => optionsMenu_267()); return optionsMenu_267_c; } }
static Val slotItem_276_c; public static Val slotItem_276_v { get { if (!J.NN(slotItem_276_c)) slotItem_276_c = J.F1((_, a0) => slotItem_276(a0)); return slotItem_276_c; } }
static Val titleBack_278_c; public static Val titleBack_278_v { get { if (!J.NN(titleBack_278_c)) titleBack_278_c = J.F0((_) => titleBack_278()); return titleBack_278_c; } }
static Val pickTitle_280_c; public static Val pickTitle_280_v { get { if (!J.NN(pickTitle_280_c)) pickTitle_280_c = J.F2((_, a0, a1) => pickTitle_280(a0, a1)); return pickTitle_280_c; } }
static Val startPlay_282_c; public static Val startPlay_282_v { get { if (!J.NN(startPlay_282_c)) startPlay_282_c = J.F0((_) => startPlay_282()); return startPlay_282_c; } }
static Val needWorld_288_c; public static Val needWorld_288_v { get { if (!J.NN(needWorld_288_c)) needWorld_288_c = J.F1((_, a0) => needWorld_288(a0)); return needWorld_288_c; } }
internal static bool begun;
// As before the first start: nothing of the last one is held on to.
public static void Again() { begun = false; params_156 = default(Val); QUALITY_KEY_157 = default(string); SLOT_KEY_158 = default(string); SLOTS_159 = default(double); slotNums_162 = default(Val); slot_163 = default(Val); SAVE_KEY_164 = default(string); BOOT_KEY_165 = default(string); crashed_166 = default(Val); quality_167 = default(double); QNAMES_168 = default(Val); canvas_169 = default(Val); renderer_170 = default(Val); scene_171 = default(Val); camera_172 = default(Val); sunDir_173 = default(Val); hemi_174 = default(Val); sun_175 = default(Val); shR_176 = default(Val); shU_177 = default(Val); SH_178 = default(Val); skyWarm_179 = default(Val); skyDim_180 = default(Val); sky_181 = default(Val); cloudSea_182 = default(Val); composer_183 = default(Val); bloom_184 = default(Val); resScale_185 = default(double); renderPass_186 = default(Val); finish_187 = default(Val); G_190 = default(Val); ISLE_191 = default(Val); ORDER_192 = default(Val); saveT_196 = default(double); cam_200 = default(Val); camPos_201 = default(Val); CAM_MIN_202 = default(double); camNear_203 = default(Val); SPAWN_205 = default(Val); WISP_BLURB_208 = default(Val); UPGRADES_211 = default(Val); WORLD_HEARTS_215 = default(Val); SPARK_REWARDS_219 = default(Val); WAVE_223 = default(Val); CACHE_NOTES_227 = default(Val); cA_237 = default(Val); cB_238 = default(Val); PKEYS_239 = default(Val); PAL_240 = default(Val); SEA_241 = default(Val); shA_242 = default(Val); shB_243 = default(Val); shRA_244 = default(Val); shRB_245 = default(Val); palInit_246 = default(bool); fogK_247 = default(double); WX_249 = default(Val); wv_250 = default(Val); wp_251 = default(Val); wxAcc_252 = default(double); boltT_253 = default(double); HOME_ORRIN_262 = default(Val); TITLE_269 = default(Val); ASK_274 = default(Val); built_284 = default(Val); begun_285 = default(Val); things_286 = default(Val); REPORT_289 = default(Val); }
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
M_hotair.Init();
M_surf.Init();
M_peal.Init();
M_glim.Init();
M_hush.Init();
M_lands.Init();
M_kin.Init();
M_levels.Init();
Main();
}
static Val Main() { Val self = default(Val);
params_156 = Lib.New_URLSearchParams(J.Get(Lib.g_location, N.search, ref S[0]));
QUALITY_KEY_157 = "wispwild-quality";
SLOT_KEY_158 = "wispwild-slot";
SLOTS_159 = 3d;
slotNums_162 = Lib.Array_from(J.O(L0, SLOTS_159), J.F2((_1, __298, i_299) => J.Add(i_299, (Val)(1d))));
slot_163 = (Val)(Lib.Min(SLOTS_159, Lib.Max(1d, (J.T(out double t1, Lib.parseInt(J.M(Lib.g_localStorage, N.getItem, ref S[1], SLOT_KEY_158), 10d)) ? t1 : 1d))));
if ((!J.T(J.M(Lib.g_sessionStorage, N.getItem, ref S[2], "wispwild-begin")) && !J.T(readSlot_161(slot_163)))) { _ = (slot_163 = (J.T(out Val t2, J.M(slotNums_162, N.find, ref S[3], readSlot_161_v)) ? t2 : slot_163));
}
SAVE_KEY_164 = slotKey_160(slot_163);
BOOT_KEY_165 = "wispwild-booting";
crashed_166 = (J.T(out Val t3, (J.T(out Val t4, (Val)(!J.T(J.M(params_156, N.get, ref S[4], "q")))) ? J.M(Lib.g_localStorage, N.getItem, ref S[5], BOOT_KEY_165) : t4)) ? (Val)(!J.Eq((J.NN(out Val t5, J.M(Lib.g_localStorage, N.getItem, ref S[6], QUALITY_KEY_157)) ? t5 : (Val)("1")), (Val)("0"))) : t3);
if (J.T(crashed_166)) { _ = J.M(Lib.g_localStorage, N.setItem, ref S[7], QUALITY_KEY_157, "0");
}
try { _ = J.M(Lib.g_localStorage, N.setItem, ref S[8], BOOT_KEY_165, "1");
} catch (System.Exception e6) { Val e_300 = J.Caught(e6);
}
quality_167 = Lib.Min(2d, Lib.Max(0d, Lib.parseInt((J.NN(out Val t7, (J.NN(out Val t8, J.M(params_156, N.get, ref S[9], "q")) ? t8 : J.M(Lib.g_localStorage, N.getItem, ref S[10], QUALITY_KEY_157))) ? t7 : (Val)("1")), 10d)));
_ = J.Set(M_shaders.DETAIL_8, N.on, ref S[11], (quality_167 > 0d));
QNAMES_168 = J.A("Low", "Medium", "High");
canvas_169 = J.M(Lib.g_document, N.getElementById, ref S[12], "game");
renderer_170 = (Val)new Three.WebGLRenderer(J.O(L1, canvas_169, (quality_167 > 0d), "high-performance"));
_ = J.Set(J.Get(renderer_170, N.shadowMap, ref S[14]), N.enabled, ref S[15], true);
_ = J.Set(J.Get(renderer_170, N.shadowMap, ref S[17]), N.type, ref S[18], ((quality_167 > 0d) ? Three.PCFSoftShadowMap : Three.PCFShadowMap));
if ((quality_167 == 0d)) { Val C_301 = Three.ShaderChunk;
double a_302 = J.N(J.M(J.Get(C_301, N.shadowmap_pars_fragment, ref S[19]), N.indexOf, ref S[20], "#if defined( SHADOWMAP_TYPE_PCF )"));
double b_303 = J.N(J.M(J.Get(C_301, N.shadowmap_pars_fragment, ref S[21]), N.indexOf, ref S[22], "#elif defined( SHADOWMAP_TYPE_PCF_SOFT )"));
if (((a_302 > 0d) && (b_303 > a_302))) { _ = J.Set(C_301, N.shadowmap_pars_fragment, ref S[27], ((J.S(J.M(J.Get(C_301, N.shadowmap_pars_fragment, ref S[23]), N.slice, ref S[24], 0d, a_302)) + "#if defined( SHADOWMAP_TYPE_PCF )\n    vec2 tx = shadowRadius * 0.75 / shadowMapSize; vec2 q = shadowCoord.xy; float z = shadowCoord.z;\n    shadow = ( texture2DCompare( shadowMap, q, z ) * 2.0 + texture2DCompare( shadowMap, q + vec2( tx.x, tx.y * 0.4 ), z ) + texture2DCompare( shadowMap, q + vec2( -tx.x * 0.4, tx.y ), z )\n      + texture2DCompare( shadowMap, q - vec2( tx.x, tx.y * 0.4 ), z ) + texture2DCompare( shadowMap, q + vec2( tx.x * 0.4, -tx.y ), z ) ) / 6.0;\n  ") + J.S(J.M(J.Get(C_301, N.shadowmap_pars_fragment, ref S[25]), N.slice, ref S[26], b_303))));
}
}
_ = J.Set(renderer_170, N.toneMapping, ref S[28], Three.ACESFilmicToneMapping);
_ = J.Set(renderer_170, N.toneMappingExposure, ref S[29], 0.98d);
scene_171 = (Val)new Three.Scene();
_ = J.Set(scene_171, N.fog, ref S[30], (Val)new Three.Fog(8227494d, 60d, 430d));
camera_172 = (Val)new Three.PerspectiveCamera(58d, 1d, 0.3d, 1500d);
sunDir_173 = J.M((Val)new Three.Vector3((-0.55d), 0.62d, 0.56d), N.normalize, ref S[31]);
hemi_174 = (Val)new Three.HemisphereLight(9413576d, 3817301d, 2.6d);
_ = J.M(scene_171, N.add, ref S[32], hemi_174);
sun_175 = (Val)new Three.DirectionalLight(13095920d, 1.4d);
_ = J.Set(sun_175, N.castShadow, ref S[33], true);
shR_176 = (Val)new Three.Vector3();
shU_177 = (Val)new Three.Vector3();
SH_178 = J.At(J.A(1024d, 2048d, 2048d), quality_167);
_ = J.M(J.Get(J.Get(sun_175, N.shadow, ref S[34]), N.mapSize, ref S[35]), N.set, ref S[36], SH_178, SH_178);
_ = Lib.Object_assign(J.Get(J.Get(sun_175, N.shadow, ref S[37]), N.camera, ref S[38]), J.O(L2, (-42d), 42d, 42d, (-42d), 1d, 220d));
_ = J.Set(J.Get(sun_175, N.shadow, ref S[40]), N.bias, ref S[41], (-0.0006d));
_ = J.Set(J.Get(sun_175, N.shadow, ref S[43]), N.normalBias, ref S[44], 0.06d);
_ = J.M(scene_171, N.add, ref S[45], sun_175, J.Get(sun_175, N.target, ref S[46]));
skyWarm_179 = J.O(L3, 0d);
skyDim_180 = J.O(L3, 1d);
sky_181 = M_shaders.makeSky_28(sunDir_173);
_ = J.M(J.Get(sky_181, N.scale, ref S[47]), N.setScalar, ref S[48], 1000d);
_ = J.Set(J.Get(J.Get(sky_181, N.material, ref S[51]), N.uniforms, ref S[52]), N.uGlobal, ref S[53], skyWarm_179);
_ = J.Set(J.Get(J.Get(sky_181, N.material, ref S[56]), N.uniforms, ref S[57]), N.uDim, ref S[58], skyDim_180);
_ = J.M(scene_171, N.add, ref S[59], sky_181);
cloudSea_182 = M_shaders.makeCloudSea_29();
_ = J.Set(J.Get(J.Get(cloudSea_182, N.material, ref S[62]), N.uniforms, ref S[63]), N.uGlobal, ref S[64], skyWarm_179);
_ = J.Set(J.Get(J.Get(cloudSea_182, N.material, ref S[67]), N.uniforms, ref S[68]), N.uDim, ref S[69], skyDim_180);
_ = J.M(scene_171, N.add, ref S[70], cloudSea_182);
composer_183 = Val.Null;
bloom_184 = Val.Null;
resScale_185 = 1d;
renderPass_186 = Val.Null;
finish_187 = Val.Null;
_ = Lib.addEventListener("resize", resize_189_v);
G_190 = J.O(L4, quality_167, 0d, scene_171, camera_172, 0d, J.A(), Val.Null, 2d, 4d, 0d, 0d, "home", "loading", Val.Null, Val.Null, 0d, 0d, freshState_195(), J.F1((self2, a_308) => { _ = J.Set(self2, N.shakeAmt, ref S[72], Lib.Max(J.Gn(self2, N.shakeAmt, ref S[71]), J.N(a_308)));
return default(Val);
}), 0d, 0d, Val.Null, 0d, J.F1((self3, t_309) => { _ = J.Set(self3, N.stopT, ref S[74], Lib.Max(J.Gn(self3, N.stopT, ref S[73]), J.N(t_309)));
return default(Val);
}), J.F1((self4, t_310) => { _ = J.Set(self4, N.slowT, ref S[76], Lib.Max(J.Gn(self4, N.slowT, ref S[75]), J.N(t_310)));
return default(Val);
}), J.F1((self5, n_311) => { _ = (n_311 = (Val)(Lib.Round((J.N(n_311) * (J.T(out double t17, J.Gn(self5, N.moteMul, ref S[77])) ? t17 : 1d)))));
_ = J.Set(J.Tmp(out Val t18, J.Get(self5, N.state, ref S[78])), N.motes, ref S[80], J.Add(J.Get(t18, N.motes, ref S[79]), n_311));
{ double i_312 = 0d;
for (; (i_312 < J.N(n_311)); i_312++) { { _ = M_audio.sfx_20((Val)("mote"), 1d);
} } }
_ = J.M(M_ui.ui_16, N.motes, ref S[81], J.Get(J.Get(self5, N.state, ref S[82]), N.motes, ref S[83]));
_ = queueSave_197();
return default(Val);
}), J.F3((self6, a_313, b_314, c_315) => { _ = J.M(M_ui.ui_16, N.banner, ref S[84], a_313, b_314, c_315);
return default(Val);
}), J.F0((self7) => { if (((!J.Eq(J.Get(self7, N.heartsFrom, ref S[85]), J.Get(self7, N.heartOf, ref S[86])) || !J.Eq(J.Get(self7, N.heartsSun, ref S[87]), J.Get(self7, N.sun, ref S[88]))) || !J.Eq(J.Get(self7, N.heartsFar, ref S[89]), J.Get(self7, N.lands, ref S[90])))) { _ = J.Set(self7, N.heartsFrom, ref S[92], J.Get(self7, N.heartOf, ref S[91]));
_ = J.Set(self7, N.heartsSun, ref S[94], J.Get(self7, N.sun, ref S[93]));
_ = J.Set(self7, N.heartsFar, ref S[96], J.Get(self7, N.lands, ref S[95]));
_ = J.Set(self7, N.heartsAll, ref S[107], J.M(J.M(J.M(ORDER_192, N.map, ref S[97], J.F1((_8, id_316) => J.GetK(J.Get(self7, N.heartOf, ref S[98]), id_316))), N.concat, ref S[99], (J.T(J.Get(self7, N.lands, ref S[100])) ? J.M(J.Get(self7, N.lands, ref S[101]), N.hearts, ref S[102]) : J.A())), N.concat, ref S[103], (J.T(J.Get(self7, N.sun, ref S[104])) ? J.A(J.Get(J.Get(self7, N.sun, ref S[105]), N.heart, ref S[106])) : J.A())));
}
return J.Get(self7, N.heartsAll, ref S[108]);
}), Val.Null, Val.Null, default(Val), Val.Null, J.F2((self9, x_317, z_318) => { Val all_319 = J.M(self9, N.hearts, ref S[109]);
{ double i_320 = 0d;
for (; (i_320 < J.Len(all_319)); i_320++) { { Val h_321 = J.At(all_319, i_320);
if (((J.N(J.Get(h_321, N.wave, ref S[111])) > 0d) && (Lib.Hypot((J.N(x_317) - J.Xn(J.Get(h_321, N.pos, ref S[117]), ref S[118])), (J.N(z_318) - J.Zn(J.Get(h_321, N.pos, ref S[119]), ref S[120]))) < J.N(J.Get(h_321, N.wave, ref S[121]))))) { return (Val)(true);
}
} } }
return (Val)(false);
}), J.F3((self10, x_322, z_323, p10_2) => { Val margin_324 = J.Def(p10_2) ? p10_2 : (Val)(0d);
if (J.T(J.M(self10, N.awakeAt, ref S[122], x_322, z_323))) { return (Val)(true);
}
{ Arr t19 = J.It(J.Get(self10, N.allLamps, ref S[123])); for (int it19 = 0; it19 < t19.n; it19++) { Val b_325 = t19.a[it19];
{ if ((J.T(J.Get(b_325, N.lit, ref S[124])) && (Lib.Hypot((J.N(x_322) - J.Xn(J.Get(b_325, N.pos, ref S[130]), ref S[131])), (J.N(z_323) - J.Zn(J.Get(b_325, N.pos, ref S[132]), ref S[133]))) < ((J.N(J.Get(b_325, N.radius, ref S[134])) - 2d) - J.N(margin_324))))) { return (Val)(true);
}
} } }
return (Val)(false);
}), J.F2((self11, x_326, z_327) => { { Arr t20 = J.It(J.Get(self11, N.allLamps, ref S[135])); for (int it20 = 0; it20 < t20.n; it20++) { Val b_328 = t20.a[it20];
{ if (!J.T(J.Get(b_328, N.lit, ref S[136]))) { continue;
}
double dx_329 = (J.N(x_326) - J.Xn(J.Get(b_328, N.pos, ref S[137]), ref S[138]));
double dz_330 = (J.N(z_327) - J.Zn(J.Get(b_328, N.pos, ref S[139]), ref S[140]));
double d_331 = Lib.Hypot(dx_329, dz_330);
if ((d_331 < (J.N(J.Get(b_328, N.radius, ref S[142])) - 2d))) { return J.O(L5, (dx_329 / (J.T(out double t21, d_331) ? t21 : 1d)), (dz_330 / (J.T(out double t22, d_331) ? t22 : 1d)));
}
} } }
return Val.Null;
}), J.F3((self12, key_332, text_333, p12_2) => { Val secs_334 = J.Def(p12_2) ? p12_2 : (Val)(8d);
if (J.T(J.GetK(J.Get(J.Get(self12, N.state, ref S[143]), N.seen, ref S[144]), key_332))) { return default(Val);
}
_ = J.SetK(J.Get(J.Get(self12, N.state, ref S[147]), N.seen, ref S[148]), key_332, 1d);
_ = J.M(M_ui.ui_16, N.hint, ref S[149], text_333, secs_334);
return default(Val);
}), J.F0((self13) => { _ = M_input.rumble_8(0.25d, 0.6d, 120d);
_ = J.Set(J.Get(G_190, N.player, ref S[153]), N.dodgeCd, ref S[154], Lib.Min(J.Gn(J.Get(G_190, N.player, ref S[151]), N.dodgeCd, ref S[152]), 0.15d));
return default(Val);
}), J.F1((self14, part_335) => { if (!J.T(part_335)) { _ = J.M(M_ui.ui_16, N.banner, ref S[155], "the last dark", "The Hush", "It has been told to keep it safe");
}
_ = M_audio.sfx_20((Val)("terra"), 1d);
_ = J.M(self14, N.shake, ref S[156], 0.6d);
return default(Val);
}), J.F1((self15, h_336) => { _ = J.M(h_336, N.clear, ref S[157]);
_ = J.Set(J.Get(h_336, N.obj, ref S[159]), N.visible, ref S[160], false);
_ = M_audio.sfx_20((Val)("heart"), 1d);
_ = M_input.rumble_8(1d, 1d, 900d);
_ = J.M(self15, N.shake, ref S[161], 1d);
_ = J.M(M_ui.ui_16, N.flash, ref S[162], 0.9d, "#fff3d0");
_ = M_fx.burst_22(J.Get(h_336, N.pos, ref S[163]), J.O(L6, 200d, 16765562d, 18d, 2d, 0.9d));
_ = M_fx.burst_22(J.Get(h_336, N.pos, ref S[164]), J.O(L6, 80d, 9067760d, 9d, 1.2d, 0.7d));
{ Arr t26 = J.It(J.Get(self15, N.gloomlings, ref S[165])); for (int it26 = 0; it26 < t26.n; it26++) { Val g_337 = t26.a[it26];
{ if ((J.T(J.Get(g_337, N.add, ref S[166])) && !J.T(J.Get(g_337, N.dead, ref S[167])))) { _ = J.M(g_337, N.die, ref S[168], self15, true);
}
} } }
_ = J.M(J.Get(self15, N.heart3, ref S[169]), N.setProgress, ref S[170], 3d);
_ = J.Set(self15, N.dawnT, ref S[171], 1.6d);
return default(Val);
}), J.F1((self16, l_338) => { Val I_339 = J.GetK(ISLE_191, J.Get(l_338, N.isle, ref S[172]));
Val arr_340 = J.GetK(J.Get(self16, N.state, ref S[173]), J.Get(I_339, N.lampKey, ref S[174]));
_ = J.SetK(arr_340, J.Get(l_338, N.id, ref S[175]), 1d);
Val n_341 = J.M(arr_340, N.reduce, ref S[176], J.F2((_17, a_342, c_343) => J.Add(a_342, c_343)), 0d);
_ = J.M(J.GetK(J.Get(self16, N.heartOf, ref S[177]), J.Get(l_338, N.isle, ref S[178])), N.setProgress, ref S[179], n_341);
_ = M_input.rumble_8(0.6d, 0.6d, 300d);
if ((J.N(n_341) < 3d)) { _ = J.M(M_ui.ui_16, N.banner, ref S[180], J.Get(I_339, N.one, ref S[181]), string.Concat(J.S(n_341), " of 3"), J.Get(I_339, N.sub, ref S[182]));
_ = J.M(M_ui.ui_16, N.objective, ref S[183], string.Concat(J.S(J.Get(I_339, N.goal, ref S[184])), " &nbsp; ", J.S(n_341), " / 3"), 9d);
} else { _ = J.M(M_ui.ui_16, N.banner, ref S[185], J.At(J.Get(I_339, N.all, ref S[186]), 0d), J.At(J.Get(I_339, N.all, ref S[187]), 1d), J.At(J.Get(I_339, N.all, ref S[188]), 2d));
_ = J.M(M_ui.ui_16, N.objective, ref S[189], J.Get(I_339, N.wake, ref S[190]), 14d);
if (J.Eq(J.Get(l_338, N.isle, ref S[191]), (Val)("mist"))) { _ = J.Set(M_world.LAKE_85, N.level, ref S[193], Lib.Max(J.N(J.Get(M_world.LAKE_85, N.level, ref S[192])), (-8.6d)));
_ = M_audio.sfx_20((Val)("heart"), 1d);
}
}
if ((J.Eq(J.Get(l_338, N.isle, ref S[194]), (Val)("main")) && J.Eq(n_341, (Val)(1d)))) { _ = J.M(self16, N.hintOnce, ref S[195], "gloom", "Gloomlings cannot stand the light. Step into the colour and they back away.", 9d);
}
_ = save_198();
return default(Val);
}), J.F1((self18, sp_344) => { _ = J.M(self18, N.onLamp, ref S[196], sp_344);
return default(Val);
}), J.F1((self19, b_345) => { _ = J.M(self19, N.onLamp, ref S[197], b_345);
return default(Val);
}), J.F1((self20, sp_346) => { Val s_347 = J.Get(self20, N.state, ref S[198]);
_ = J.SetK(J.Get(s_347, N.sparks, ref S[201]), J.Get(sp_346, N.id, ref S[200]), 1d);
_ = J.M(sp_346, N.take, ref S[202]);
_ = M_audio.sfx_20((Val)("spark"), 1d);
_ = M_input.rumble_8(0.3d, 0.6d, 200d);
_ = M_fx.burst_22(J.Get(sp_346, N.pos, ref S[203]), J.O(L6, 40d, 16763110d, 6d, 1d, 0.45d));
double n_348 = J.KeyN(J.Get(s_347, N.sparks, ref S[204]));
_ = J.M(M_ui.ui_16, N.sparks, ref S[205], n_348, J.Len(J.Get(self20, N.sparks, ref S[206])));
_ = J.M(M_ui.ui_16, N.hint, ref S[207], ((n_348 == 1d) ? string.Concat("A lost sparkling! There are ", J.S(J.Len(J.Get(self20, N.sparks, ref S[208]))), " hidden across the isles, in places that take a spell or two to reach. Sable will want to hear about them.") : string.Concat("Sparkling found &nbsp; ", J.S(n_348), " / ", J.S(J.Len(J.Get(self20, N.sparks, ref S[209]))))), ((n_348 == 1d) ? 10d : 4d));
_ = save_198();
return default(Val);
}), J.F0((self21) => { _ = J.Set(self21, N.millSpin, ref S[210], 14d);
if (!J.T(J.Get(J.Get(J.Get(self21, N.state, ref S[211]), N.seen, ref S[212]), N.mill, ref S[213]))) { _ = J.Set(J.Get(J.Get(self21, N.state, ref S[216]), N.seen, ref S[217]), N.mill, ref S[218], 1d);
_ = M_audio.sfx_20((Val)("windmill"), 1d);
Val p_349 = J.Get(J.Get(M_world.world_161, N.windmill, ref S[219]), N.position, ref S[220]);
{ double i_350 = 0d;
for (; (i_350 < 10d); i_350++) { { _ = J.M(J.Get(self21, N.motes, ref S[221]), N.add, ref S[222], (Val)new Three.Vector3((J.Xn(p_349, ref S[223]) + ((Lib.Random() - 0.5d) * 7d)), ((J.Yn(p_349, ref S[224]) + 7d) + (Lib.Random() * 3d)), ((J.Zn(p_349, ref S[225]) + 4d) + ((Lib.Random() - 0.5d) * 5d))), false);
} } }
_ = J.M(M_ui.ui_16, N.hint, ref S[226], "The old mill remembers the wind.", 5d);
_ = save_198();
}
return default(Val);
}));
_ = J.Set(G_190, N.onEmberfallAwake, ref S[233], J.F0((_22) => { _ = J.M(M_ui.ui_16, N.banner, ref S[227], "the isle of", "Emberfall", "is awake");
_ = J.M(M_ui.ui_16, N.objective, ref S[228], "Emberfall is awake. Another isle is waiting in the dark.", 14d);
_ = growHome_214(true);
_ = M_levels.showLevel_12(G_190, J.Get(G_190, N.level, ref S[229]));
_ = save_198();
_ = J.M(M_ui.ui_16, N.hint, ref S[230], ((J.T(J.Get(J.Get(G_190, N.state, ref S[231]), N.lighthouse, ref S[232])) ? "The lantern has found another isle. Talk to Sable at Lantern Rest." : "Bring Sable twenty-five motes to wake the lantern. It will show the way to the next isle.") + " A tinker has set up shop there too."), 12d);
return default(Val);
}));
_ = J.Set(G_190, N.onMistmereAwake, ref S[237], J.F0((_23) => { _ = J.M(M_ui.ui_16, N.banner, ref S[234], "the isle of", "Mistmere", "is awake");
_ = J.M(M_ui.ui_16, N.objective, ref S[235], "Mistmere is awake. Tell Sable what you saw.", 14d);
_ = growHome_214(true);
_ = M_levels.showLevel_12(G_190, J.Get(G_190, N.level, ref S[236]));
_ = save_198();
return default(Val);
}));
_ = J.Set(G_190, N.onGalecrestAwake, ref S[241], J.F0((_24) => { _ = J.M(M_ui.ui_16, N.banner, ref S[238], "the isle of", "Galecrest", "is awake");
_ = J.M(M_ui.ui_16, N.objective, ref S[239], "Galecrest is awake. They will have heard it at home.", 14d);
_ = growHome_214(true);
_ = M_levels.showLevel_12(G_190, J.Get(G_190, N.level, ref S[240]));
_ = save_198();
return default(Val);
}));
_ = J.Set(G_190, N.onDuskmoorAwake, ref S[245], J.F0((_25) => { _ = J.M(M_ui.ui_16, N.banner, ref S[242], "the isle of", "Duskmoor", "is awake");
_ = J.M(M_ui.ui_16, N.objective, ref S[243], "Duskmoor is awake. There is one isle left.", 14d);
_ = growHome_214(true);
_ = M_levels.showLevel_12(G_190, J.Get(G_190, N.level, ref S[244]));
_ = save_198();
return default(Val);
}));
_ = J.Set(G_190, N.waking, ref S[249], J.F0((_26) => J.M(Lib.Object_values((J.T(out Val t29, J.Get(G_190, N.showpiece, ref S[246])) ? t29 : (Val)J.O0())), N.some, ref S[247], J.F1((_27, m_351) => J.Get(m_351, N.busy, ref S[248])))));
_ = J.Set(Lib.g_window, N.__G, ref S[250], G_190);
_ = J.Set(Lib.g_window, N.__R, ref S[251], renderer_170);
_ = J.Set(G_190, N.P, ref S[252], M_world.P_139_v);
_ = J.Set(G_190, N.regionAt, ref S[253], M_world.regionAt_129_v);
_ = J.Set(G_190, N.groundAt, ref S[254], M_world.groundAt_137_v);
_ = J.Set(G_190, N.ui, ref S[255], M_ui.ui_16);
_ = J.Set(G_190, N.save, ref S[256], J.F0((_28) => save_198()));
ISLE_191 = J.O(L7, J.O(L8, "Emberfall", "heart", "braziers", 96d, "brazier lit", "Colour returns where the fire reaches", "Take the last flame from the top of the tower", J.A("all three burn", "The heart stirs", "Go to the heartstone at the centre of the isle"), "Wake the heartstone at the centre of the isle"), J.O(L8, "Mistmere", "heart2", "springs", 66d, "a spring wakes", "Water remembers the way", "Wake the last water, high in the cistern", J.A("all three run", "The lake returns", "Wade out to the heartstone in the middle"), "Wake the heartstone on the islet in the lake"), J.O(L8, "Galecrest", "heart4", "chimes", 64d, "a chime rings", "The wind carries it across the isle", "Ring the great bell in the sky over Galecrest", J.A("all three ring", "The heart stirs", "Go to the heartstone at the centre of the isle"), "Wake the heartstone at the centre of Galecrest"), J.O(L8, "Duskmoor", "heart5", "pyres", 68d, "a pyre burns", "The dark draws back", "Break the dark over the heartstone of Duskmoor", J.A("all three burn", "The heart stirs", "Go to the heartstone in the middle of the moor"), "Wake the heartstone in the middle of Duskmoor"), J.O(L9, "Hushpeak", "heart3", 60d), J.O(L9, "Cinderglass", "heart6", 75d), J.O(L10, "Spoutfield", "heart7", 64d, "Light the three forges of Spoutfield"), J.O(L10, "Pumice Drift", "heart8", 70d, "Ring the three glass bells of Pumice Drift"), J.O(L10, "Cinder Hollow", "heart9", 64d, "Douse the three ember nests of Cinder Hollow"), J.O(L10, "Rimehollow", "heart10", 82d, "Light the three watchfires of Rimehollow"), J.O(L10, "Clockroot", "heart11", 76d, "Wind the three clocks of Clockroot"), J.O(L10, "Tidewell", "heart12", 80d, "Sound the three conch shrines of Tidewell"), J.O(L10, "Dunereach", "heart15", 86d, "Wake the three sundials of Dunereach"), J.O(L10, "Stormcrest", "heart16", 86d, "Strike the three lightning rods of Stormcrest"), J.O(L10, "Prismhold", "heart17", 86d, "Light the three prism lamps of Prismhold"), J.O(L10, "Echovale", "heart18", 86d, "Light the three echo lamps of Echovale"), J.O(L10, "Capwood", "heart19", 86d, "Light the three glowcaps of Capwood"), J.O(L10, "Bubblemere", "heart20", 86d, "Light the three pearl lamps of Bubblemere"), J.O(L10, "Teeterfall", "heart21", 86d, "Light the three brass lamps of Teeterfall"), J.O(L10, "Tumbledown", "heart22", 90d, "Ring the three gongs of Tumbledown"), J.O(L10, "Ringwold", "heart23", 90d, "Light the three beacons of Ringwold"), J.O(L10, "Yearwood", "heart24", 90d, "Light the three beacons of Yearwood"), J.O(L10, "Tinderfell", "heart25", 90d, "Light the three beacons of Tinderfell"), J.O(L10, "Weirholm", "heart26", 90d, "Light the three beacons of Weirholm"), J.O(L10, "Woolbright", "heart27", 90d, "Light the three beacons of Woolbright"), J.O(L10, "Trundlewick", "heart28", 90d, "Light the three beacons of Trundlewick"), J.O(L10, "Lodemoor", "heart29", 90d, "Light the three beacons of Lodemoor"), J.O(L10, "Slipdale", "heart30", 90d, "Light the three kilns of Slipdale"), J.O(L10, "Swaybough", "heart31", 90d, "Light the three canopy lanterns of Swaybough"), J.O(L10, "Spanfell", "heart32", 90d, "Light the three beacons of Spanfell"), J.O(L10, "Mummerfold", "heart33", 90d, "Light the three stage lanterns of Mummerfold"), J.O(L10, "Glissmere", "heart34", 90d, "Light the three frost lanterns of Glissmere"), J.O(L10, "Hollowmoon", "heart14", 86d, "Light the three moon beacons of Hollowmoon"), J.O(L10, "Bloomreach", "heart13", 84d, "Open the three sunflowers of Bloomreach"));
ORDER_192 = (Val)J.A0().Add("main").Add("mist").Add("gale").Add("dusk").Add("hush").AddAll(M_world.CINDER_ISLES_34).AddAll(M_world.SOLO_64);
_ = J.Set(Lib.g_window, N.__sim, ref S[268], J.F2((_29, n_356, p29_1) => { Val inp_357 = J.Def(p29_1) ? p29_1 : (Val)J.O0();
{ double i_358 = 0d;
for (; (i_358 < J.N(n_356)); i_358++) { { _ = Lib.Object_assign(M_input.input_9, J.O(L11, 0d, 0d, 0d, 0d), (J.T(out Val t33, J.Get(inp_357, N.axes, ref S[257])) ? t33 : (Val)J.O0()));
{ Arr t34 = (kept139 ??= J.It(J.A("jump", "dodge", "spell1", "spell2", "combo", "swap1", "swap2", "pause", "interact", "up", "down", "confirm", "back", "map", "call", "run"))); for (int it34 = 0; it34 < t34.n; it34++) { Val a_359 = t34.a[it34];
{ _ = J.SetK(J.Get(M_input.input_9, N.held, ref S[262]), a_359, !!(J.T(J.Get(inp_357, N.held, ref S[259])) && J.T(J.M(J.Get(inp_357, N.held, ref S[260]), N.includes, ref S[261], a_359))));
_ = J.SetK(J.Get(M_input.input_9, N.pressed, ref S[267]), a_359, ((i_358 == 0d) && !!(J.T(J.Get(inp_357, N.press, ref S[264])) && J.T(J.M(J.Get(inp_357, N.press, ref S[265]), N.includes, ref S[266], a_359)))));
} } }
_ = update_256((1d / 60d));
} } }
return default(Val);
}));
saveT_196 = 0d;
_ = J.Set(G_190, N.snapCamera, ref S[269], J.F0((_30) => updateCamera_204(0d, true)));
cam_200 = J.Set(Lib.g_window, N.__cam, ref S[270], J.O(L12, 0d, 0.29d, 8d, (Val)new Three.Vector3(), 0d, 8d));
camPos_201 = (Val)new Three.Vector3();
CAM_MIN_202 = 5d;
_ = J.Set(G_190, N.cam, ref S[271], cam_200);
_ = J.Set(G_190, N.input, ref S[272], M_input.input_9);
camNear_203 = J.A();
SPAWN_205 = J.O(L13, J.F0((_31) => M_world.P_139((Val)("reed"), (-112d), 5d, 0d)), J.F0((_32) => M_world.P_139((Val)("wick"), 0d, 74d, 0d)), J.F0((_33) => M_world.P_139((Val)("gliss"), 0d, 40d, 0d)), J.F0((_34) => M_world.P_139((Val)("mum"), 0d, 38d, 0d)), J.F0((_35) => M_world.P_139((Val)("span"), 0d, 38d, 0d)), J.F0((_36) => M_world.P_139((Val)("sway"), 0d, 38d, 0d)), J.F0((_37) => M_world.P_139((Val)("slip"), 0d, 38d, 0d)), J.F0((_38) => M_world.P_139((Val)("lode"), 0d, 38d, 0d)), J.F0((_39) => M_world.P_139((Val)("trun"), 0d, 38d, 0d)), J.F0((_40) => M_world.P_139((Val)("wool"), 0d, 38d, 0d)), J.F0((_41) => M_world.P_139((Val)("weir"), 0d, 38d, 0d)), J.F0((_42) => M_world.P_139((Val)("tind"), 0d, 38d, 0d)), J.F0((_43) => M_world.P_139((Val)("year"), 0d, 38d, 0d)), J.F0((_44) => M_world.P_139((Val)("ring"), 0d, 38d, 0d)), J.F0((_45) => M_world.P_139((Val)("roll"), 0d, 38d, 0d)), J.F0((_46) => M_world.P_139((Val)("tee"), 0d, 38d, 0d)), J.F0((_47) => M_world.P_139((Val)("bub"), 0d, 38d, 0d)), J.F0((_48) => M_world.P_139((Val)("cap"), 0d, 38d, 0d)), J.F0((_49) => M_world.P_139((Val)("echo"), 0d, 38d, 0d)), J.F0((_50) => M_world.P_139((Val)("prism"), 0d, 38d, 0d)), J.F0((_51) => M_world.P_139((Val)("storm"), 0d, 38d, 0d)), J.F0((_52) => M_world.P_139((Val)("spire"), 0d, 7d, 0d)), J.F0((_53) => M_world.P_139((Val)("dune"), 0d, 38d, 0d)), J.F0((_54) => M_world.P_139((Val)("moon"), 0d, 22d, 0d)), J.F0((_55) => M_world.P_139((Val)("bloom"), 0d, 38d, 0d)), J.F0((_56) => M_world.P_139((Val)("sun"), 0d, 40d, 0d)), J.F0((_57) => M_world.P_139((Val)("home"), 3d, 8d, 0d)), J.F0((_58) => M_world.P_139((Val)("main"), 0d, 47d, 0d)), J.F0((_59) => M_world.P_139((Val)("mist"), (-38d), 0d, 0d)), J.F0((_60) => M_world.P_139((Val)("hush"), (-28d), 0d, 0d)), J.F0((_61) => M_world.P_139((Val)("arena"), 0d, 13d, 0d)), J.F0((_62) => M_world.P_139((Val)("gale"), 34d, 0d, 0d)), J.F0((_63) => M_world.P_139((Val)("dusk"), 0d, (-35d), 0d)), J.F0((_64) => M_world.P_139((Val)("cinder"), 0d, 36d, 0d)), J.F0((_65) => M_world.P_139((Val)("cspout"), 27d, 0d, 0d)), J.F0((_66) => M_world.P_139((Val)("craft"), (-38d), 0d, 0d)), J.F0((_67) => M_world.P_139((Val)("chollow"), 0d, 34d, 0d)), J.F0((_68) => M_world.P_139((Val)("rime"), 3d, 36d, 0d)), J.F0((_69) => M_world.P_139((Val)("clock"), 3d, 33d, 0d)), J.F0((_70) => M_world.P_139((Val)("tide"), 3d, 38d, 0d)));
WISP_BLURB_208 = J.O(L14, J.A("Ember", "<span class=\"btn x\">X</span> throws fire. It lights, and it burns.", "Ember sets light to anything dry. Cross the bridge to Emberfall."), J.A("Gale", "Hold <span class=\"btn a\">A</span> in the air to glide. Its spell is a gust of wind.", "Hold <span class=\"btn a\">A</span> in the air to glide. A gust in mid-air lifts you once. <span class=\"btn\">RT</span> joins your two wisps into one bigger spell."), J.A("Tide", "Throws water. It runs uphill in the old flumes, grows seeds and puts out fire.", "Water the brown seed pods and see what grows. Tide pairs with every other wisp: try Geyser, Frostpath and Bloom on <span class=\"btn\">RT</span>."), J.A("Terra", "Raises a pillar of stone under your feet, or under your foes.", "Stand still and cast Terra to ride a pillar up. <span class=\"btn\">LB</span> <span class=\"btn\">RB</span> change which wisps are ready. Every pair makes a different <span class=\"btn\">RT</span> spell."));
UPGRADES_211 = J.A(J.O(L15, "magnet", "Mote lure", "motes fly to you from further away", 20d), J.O(L15, "light", "Brighter wisps", "your circle of colour grows", 30d), J.O(L15, "swift", "Quick hands", "spells are ready again sooner", 40d), J.O(L15, "heart", "Stout heart", "one more heart", 50d), J.O(L15, "feather", "Feather step", "jump a second time in mid-air", 60d));
_ = J.Set(G_190, N.applyUpgrades, ref S[273], J.F0((_71) => applyUpgrades_212()));
_ = J.Set(G_190, N.openShop, ref S[274], J.F0((_72) => openShop_213()));
WORLD_HEARTS_215 = J.A("heart", "heart2", "heart4", "heart5", "heart3", "heart6", "heart7", "heart8", "heart9", "heart10", "heart11", "heart12");
SPARK_REWARDS_219 = J.A(J.A(8d, "Eight of the little ones, home safe! Listen to them chatter.", "Stout heart: one more heart", J.F1((_73, s_423) => { _ = J.Set(s_423, N.maxHp, ref S[276], (J.Gn(s_423, N.maxHp, ref S[275]) + 1d));
_ = J.Set(J.Get(G_190, N.player, ref S[279]), N.maxHp, ref S[280], J.Get(s_423, N.maxHp, ref S[278]));
_ = J.Set(J.Get(G_190, N.player, ref S[283]), N.hp, ref S[284], J.Get(s_423, N.maxHp, ref S[282]));
return default(Val);
})), J.A(18d, "Eighteen sparklings. The lantern room is full of them.", "Kindled bond: combined spells are ready much sooner", J.F1((_74, s_424) => { _ = J.Set(J.Get(s_424, N.up, ref S[286]), N.bond, ref S[287], 1d);
return default(Val);
})), J.A(30d, "Thirty! They have started following Pip around.", "Stout heart: one more heart", J.F1((_75, s_425) => { _ = J.Set(s_425, N.maxHp, ref S[289], (J.Gn(s_425, N.maxHp, ref S[288]) + 1d));
_ = J.Set(J.Get(G_190, N.player, ref S[292]), N.maxHp, ref S[293], J.Get(s_425, N.maxHp, ref S[291]));
_ = J.Set(J.Get(G_190, N.player, ref S[296]), N.hp, ref S[297], J.Get(s_425, N.maxHp, ref S[295]));
return default(Val);
})), J.A(46d, "Every one of them. Every single lost sparkling, home.", "Lightbringer: a hundred motes, and their thanks", J.F1((_76, s_426) => { _ = J.Set(s_426, N.motes, ref S[299], J.Add(J.Get(s_426, N.motes, ref S[298]), (Val)(100d)));
_ = J.M(M_ui.ui_16, N.motes, ref S[300], J.Get(s_426, N.motes, ref S[301]));
return default(Val);
})));
WAVE_223 = Lib.Object_fromEntries(J.M(Lib.Object_entries(ISLE_191), N.map, ref S[302], J.F1((_77, p77_0) => { Val k_430 = J.At(p77_0, 0d);
Val v_431 = J.At(p77_0, 1d);
return J.A(k_430, J.Get(v_431, N.wave, ref S[303])); })));
CACHE_NOTES_227 = J.O(L16, J.A("The harbour is full and the sea is empty. It ought to be the other way about.", "Asked a girl how many boats there are. She knew at once. Then she told me how many there should be."), J.A("Knocked at every door in Highwick. A voice told me nobody was in. It was very sure about it.", "There is a good smell of cold ovens. If you have a light, go in by the chimneys."), J.A("I laid these stones so nobody would need the ferry. The ferry was always late.", "Ride the rising air, then glide. Count the islets, not the clouds. Clouds lie."), J.A("Galecrest wind will carry anyone who asks it nicely. Asking nicely means jumping.", "Leave a mote for the next wayfarer. Or don't. I am not your mother."), J.A("Do not glide toward Duskmoor at night. It is always night toward Duskmoor.", "If the dark starts to bite, find a lantern. If there is no lantern, light one."), J.A("The fountains here keep time like a drummer. Count them, and the stone will wait for you.", "Water stops them mid-leap. I climbed one once. Then I sneezed fire on it. Do not do that."), J.A("Pumice floats on fire, which nobody believes until they are standing on it.", "The current goes round and round. A gust from the raft is a sail. A gust at the raft is a shove."), J.A("The little fire folk in the Hollow eat flame. Do not feed them.", "They hate water more than I hate wet socks. Their nests go out if you soak them thoroughly."), J.A("The last isle is quiet because something there is listening.", "Bring light. Bring friends. I brought neither, which is why I turned back here."));
cA_237 = (Val)new Three.Color();
cB_238 = (Val)new Three.Color();
PKEYS_239 = J.A("top", "hor", "fog", "sun", "hemi", "sea");
PAL_240 = Lib.Object_fromEntries(J.M(PKEYS_239, N.map, ref S[304], J.F1((_78, k_495) => J.A(k_495, J.A((Val)new Three.Color(), (Val)new Three.Color())))));
SEA_241 = J.Get(J.Get(cloudSea_182, N.material, ref S[305]), N.uniforms, ref S[306]);
shA_242 = (Val)new Three.Color(3818851d);
shB_243 = (Val)new Three.Color(15247756d);
shRA_244 = J.A((J.Gn(shA_242, N.r, ref S[307]) / J.Gn(J.Get(J.Get(SEA_241, N.aCol, ref S[308]), N.value, ref S[309]), N.r, ref S[310])), (J.N(J.Get(shA_242, N.g, ref S[311])) / J.N(J.Get(J.Get(J.Get(SEA_241, N.aCol, ref S[312]), N.value, ref S[313]), N.g, ref S[314]))), (J.N(J.Get(shA_242, N.b, ref S[315])) / J.N(J.Get(J.Get(J.Get(SEA_241, N.aCol, ref S[316]), N.value, ref S[317]), N.b, ref S[318]))));
shRB_245 = J.A((J.Gn(shB_243, N.r, ref S[319]) / J.Gn(J.Get(J.Get(SEA_241, N.bCol, ref S[320]), N.value, ref S[321]), N.r, ref S[322])), (J.N(J.Get(shB_243, N.g, ref S[323])) / J.N(J.Get(J.Get(J.Get(SEA_241, N.bCol, ref S[324]), N.value, ref S[325]), N.g, ref S[326]))), (J.N(J.Get(shB_243, N.b, ref S[327])) / J.N(J.Get(J.Get(J.Get(SEA_241, N.bCol, ref S[328]), N.value, ref S[329]), N.b, ref S[330]))));
palInit_246 = false;
fogK_247 = 1d;
WX_249 = J.O(L17, J.At(J.A(0.5d, 1d, 1.4d), quality_167));
wv_250 = (Val)new Three.Vector3();
wp_251 = (Val)new Three.Vector3();
wxAcc_252 = 0d;
boltT_253 = 8d;
HOME_ORRIN_262 = J.A(J.A("Sable had a hat waiting. It had been waiting since I left. It is a terrible hat.", "I am never taking it off."), J.A("I do still think about the hammer. I would do it again. I would write a better letter first."), J.A("There are worlds on the map you have never set foot on, you know. The ship is yours. I only want the window seat."));
TITLE_269 = J.O(L18, 0d, false, false, J.A(), Val.Null);
ASK_274 = J.O(L19, "your saves", "all three saves are used: which should the new journey replace?", "which save should go?");
built_284 = Lib.New_Set();
begun_285 = Lib.New_Set();
things_286 = J.A();
REPORT_289 = J.O(L20, 0d, quality_167, J.A(), 0d, 0d, 0d, J.A(), Val.Null);
_ = J.Set(G_190, N.loadWorld, ref S[344], J.F2((_79, level_728, name_729) => { Val w_730 = default(Val);
Val job_731 = default(Val);
w_730 = M_world.worldKey_164(level_728);
if ((J.T(J.M(params_156, N.get, ref S[331], "sim")) || (J.T(J.M(built_284, N.has, ref S[332], w_730)) && !J.T(J.M(J.Get(M_world.world_161, N.grassJobs, ref S[333]), N.some, ref S[334], J.F1((_80, j_732) => (Val)(J.Eq(J.Get(j_732, N.w, ref S[335]), w_730)))))))) { return Val.Null;
}
job_731 = J.O(L21, false);
_ = J.M(M_ui.ui_16, N.sail, ref S[336], name_729);
_ = J.Set(G_190, N.covered, ref S[338], J.Set(M_world.world_161, N.hold, ref S[337], true));
_ = J.C(J.F0((_81) => Lib.Async(() => { _ = Lib.Await(Lib.New_Promise(J.F1((_82, r_736) => Lib.setTimeout(r_736, 60d))));
Val steps_733 = worldSteps_287(w_730);
double t00_734 = Lib.Now();
double t_735 = t00_734;
{ double i_737 = 0d;
for (; (i_737 < J.Len(steps_733)); i_737++) { { _ = J.CS(J.GetK(J.Tmp(out Val t44, steps_733), i_737), t44);
if (((Lib.Now() - t_735) > 40d)) { _ = J.M(M_ui.ui_16, N.sailProgress, ref S[339], ((0.8d * (i_737 + 1d)) / J.Len(steps_733)));
_ = Lib.Await(breathe_291());
_ = (t_735 = Lib.Now());
}
} } }
_ = J.M(built_284, N.add, ref S[340], w_730);
_ = J.M(J.Get(REPORT_289, N.sails, ref S[341]), N.push, ref S[342], J.A(name_729, Lib.Round((Lib.Now() - t00_734))));
_ = report_290();
_ = J.Set(job_731, N.done, ref S[343], true);
return default(Val);
})));
return job_731;
}));
_ = J.Set(G_190, N.paintWorld, ref S[351], J.F0((_83) => { Val job_738 = default(Val);
if (J.T(J.M(params_156, N.get, ref S[345], "sim"))) { return Val.Null;
}
job_738 = J.O(L21, false);
_ = J.Set(G_190, N.covered, ref S[346], true);
_ = J.C(J.F0((_84) => Lib.Async(() => { try { _ = Lib.Await(prepareShaders_283(J.F1((_85, k_739) => J.M(M_ui.ui_16, N.sailProgress, ref S[347], (0.8d + (0.2d * J.N(k_739)))))));
} finally { _ = J.Set(G_190, N.covered, ref S[349], J.Set(M_world.world_161, N.hold, ref S[348], false));
}
{ double i_740 = 0d;
for (; (i_740 < 3d); i_740++) { { _ = Lib.Await(Lib.New_Promise(J.F1((_86, r_741) => Lib.requestAnimationFrame(r_741))));
} } }
_ = J.Set(job_738, N.done, ref S[350], true);
return default(Val);
})));
return job_738;
}));
_ = Lib.addEventListener("error", J.F1((_87, e_812) => J.M(M_ui.ui_16, N.error, ref S[352], ((((("Something went wrong: " + J.S(J.Get(e_812, N.message, ref S[353]))) + "\n") + J.S((J.T(out Val t45, J.Get(e_812, N.filename, ref S[354])) ? t45 : (Val)("")))) + ":") + J.S(J.Get(e_812, N.lineno, ref S[355]))))));
_ = Lib.addEventListener("unhandledrejection", J.F1((_88, e_813) => J.M(M_ui.ui_16, N.error, ref S[356], ("Something went wrong: " + J.S((J.T(out Val t46, (J.T(out Val t47, J.Get(e_813, N.reason, ref S[357])) ? (J.T(out Val t48, J.Get(J.Get(e_813, N.reason, ref S[358]), N.stack, ref S[359])) ? t48 : J.Get(J.Get(e_813, N.reason, ref S[360]), N.message, ref S[361])) : t47)) ? t46 : J.Get(e_813, N.reason, ref S[362])))))));
_ = J.M(Lib.g_document, N.addEventListener, ref S[363], "visibilitychange", J.F0((_89) => { if ((((J.T(J.Get(Lib.g_document, N.hidden, ref S[364])) && J.Eq(J.Get(G_190, N.mode, ref S[365]), (Val)("play"))) && !J.T(J.Get(J.Get(M_ui.ui_16, N.pause, ref S[366]), N.open, ref S[367]))) && !J.T(J.Get(G_190, N.cut, ref S[368])))) { _ = openPause_268(0d);
}
return default(Val);
}));
_ = boot_292();
return default(Val);
}
public static Val patchLitMat_16(double color_293) => M_shaders.patchLit_16((Val)new Three.MeshLambertMaterial(J.O(L22, color_293, true)));
public static string slotKey_160(Val n_294) => ("wispwild-save-v1" + ((J.N(n_294) > 1d) ? string.Concat("-", J.S(n_294)) : ""));
public static Val readSlot_161(Val n_295) { try { Val s_296 = Lib.JSON_parse(J.M(Lib.g_localStorage, N.getItem, ref S[369], slotKey_160(n_295)));
return ((J.T(s_296) && J.T(J.Get(s_296, N.wisps, ref S[370]))) ? s_296 : Val.Null);
} catch (System.Exception e49) { Val e_297 = J.Caught(e49);
return Val.Null;
}
return default(Val);
}
public static Val setupComposer_188() { if ((quality_167 == 0d)) { return default(Val);
}
_ = (composer_183 = (Val)new Three.EffectComposer(renderer_170, Nat_post.makeTarget(renderer_170, ((quality_167 == 2d) ? 4d : 2d))));
_ = J.M(composer_183, N.addPass, ref S[371], (renderPass_186 = (Val)new Three.RenderPass(scene_171, camera_172)));
_ = J.M(composer_183, N.addPass, ref S[372], (finish_187 = J.New(Nat_post.FinishPass_v, camera_172, ((quality_167 == 2d) ? 14d : 8d))));
_ = (bloom_184 = (Val)new Three.UnrealBloomPass((Val)new Three.Vector2(640d, 360d), 0.42d, 0.6d, 1d));
_ = J.M(composer_183, N.addPass, ref S[373], bloom_184);
_ = J.M(composer_183, N.addPass, ref S[374], (Val)new Three.OutputPass());
return default(Val);
}
public static Val resize_189() { Val w_304 = Lib.g_innerWidth;
Val h_305 = Lib.g_innerHeight;
Val base_306 = J.At(J.A(0.8d, 1d, Lib.Min(J.N((J.T(out Val t50, Lib.g_devicePixelRatio) ? t50 : (Val)(1d))), 1.5d)), quality_167);
double pr_307 = (Lib.Min(J.N(base_306), (1260d / J.N(h_305))) * resScale_185);
_ = J.M(renderer_170, N.setPixelRatio, ref S[375], pr_307);
_ = J.M(renderer_170, N.setSize, ref S[376], w_304, h_305, false);
if (J.T(composer_183)) { _ = J.M(composer_183, N.setPixelRatio, ref S[377], pr_307);
_ = J.M(composer_183, N.setSize, ref S[378], w_304, h_305);
}
_ = J.Set(camera_172, N.aspect, ref S[379], (J.N(w_304) / J.N(h_305)));
_ = J.M(camera_172, N.updateProjectionMatrix, ref S[380]);
_ = M_fx.setFxScale_17((J.N(h_305) * pr_307));
return default(Val);
}
public static bool known_193(Val id_352) => (J.T(J.M(M_world.SOLO_64, N.includes, ref S[381], id_352)) ? !!J.T((J.NN(out Val t51, J.Get(J.Get(G_190, N.state, ref S[382]), N.wonders, ref S[383])) ? J.GetK(t51, id_352) : default(Val))) : (!J.T(J.M(M_world.CINDER_ISLES_34, N.includes, ref S[384], id_352)) || !!J.T((J.NN(out Val t52, J.Get(J.Get(G_190, N.state, ref S[385]), N.wonders, ref S[386])) ? J.Get(t52, N.cinder, ref S[387]) : default(Val)))));
public static Val sum_194(Val a_353) => J.M(a_353, N.reduce, ref S[388], J.F2((_97, x_354, y_355) => J.Add(x_354, y_355)), 0d);
public static Val freshState_195() { return J.O(L23, J.A(), Val.Null, Val.Null, J.A(0d, 0d, 0d), J.A(0d, 0d, 0d), J.A(0d, 0d, 0d), J.A(0d, 0d, 0d), false, false, false, false, false, (Val)J.O0(), 0d, (Val)J.O0(), (Val)J.O0(), (Val)J.O0(), (Val)J.O0(), (Val)J.O0(), false, false, 0d, (Val)J.O0(), 3d, (Val)J.O0(), (Val)J.O0(), "home");
}
public static Val queueSave_197() { _ = (saveT_196 = 1.5d);
return default(Val);
}
public static Val save_198() { try { _ = J.M(Lib.g_localStorage, N.setItem, ref S[389], SAVE_KEY_164, Lib.JSON_stringify(J.Get(G_190, N.state, ref S[390])));
} catch (System.Exception e53) { Val e_360 = J.Caught(e53);
}
return default(Val);
}
public static Val load_199() { try { Val s_361 = Lib.JSON_parse(J.M(Lib.g_localStorage, N.getItem, ref S[391], SAVE_KEY_164));
if ((J.T(s_361) && J.T(J.Get(s_361, N.wisps, ref S[392])))) { _ = Lib.Object_assign(J.Get(G_190, N.state, ref S[393]), s_361);
}
} catch (System.Exception e54) { Val e_362 = J.Caught(e54);
}
return default(Val);
}
public static Val updateCamera_204(double dt_363, bool snap_364) { Val pl_365 = J.Get(G_190, N.player, ref S[394]);
Val t55 = M_input.consumeMouse_7();
Val mdx_366 = J.At(t55, 0d);
Val mdy_367 = J.At(t55, 1d);
if ((!J.T(J.Get(G_190, N.cut, ref S[395])) && J.Eq(J.Get(G_190, N.mode, ref S[396]), (Val)("play")))) { double lx_380 = J.Gn(M_input.input_9, N.lookX, ref S[397]);
double ly_381 = J.Gn(M_input.input_9, N.lookY, ref S[398]);
_ = J.Set(cam_200, N.yaw, ref S[400], (J.Gn(cam_200, N.yaw, ref S[399]) - (((lx_380 * 2.9d) * dt_363) + (J.N(mdx_366) * 0.0026d))));
_ = J.Set(cam_200, N.pitch, ref S[402], (J.Gn(cam_200, N.pitch, ref S[401]) + (((ly_381 * 1.9d) * dt_363) + (J.N(mdy_367) * 0.002d))));
_ = J.Set(cam_200, N.idle, ref S[404], ((((J.T(lx_380) || J.T(ly_381)) || J.T(mdx_366)) || J.T(mdy_367)) ? (Val)(0d) : J.Add(J.Get(cam_200, N.idle, ref S[403]), (Val)(dt_363))));
double sp_382 = Lib.Hypot(J.Xn(J.Get(pl_365, N.vel, ref S[405]), ref S[406]), J.Zn(J.Get(pl_365, N.vel, ref S[407]), ref S[408]));
if ((((J.N(J.Get(cam_200, N.idle, ref S[410])) > 1.1d) && (sp_382 > 2d)) && J.T(J.Get(M_input.input_9, N.usingPad, ref S[411])))) { double d_383 = ((J.Gn(pl_365, N.yaw, ref S[412]) - Math.PI) - J.Gn(cam_200, N.yaw, ref S[413]));
_ = (d_383 = Lib.Atan2(Lib.Sin(d_383), Lib.Cos(d_383)));
if ((Math.Abs(d_383) < 2.3d)) { _ = J.Set(cam_200, N.yaw, ref S[415], (J.Gn(cam_200, N.yaw, ref S[414]) + (d_383 * Lib.Min(1d, (dt_363 * 0.9d)))));
}
}
_ = J.Set(cam_200, N.pitch, ref S[417], Lib.Min(1.15d, Lib.Max((-0.85d), J.Gn(cam_200, N.pitch, ref S[416]))));
}
double wantDist_368 = (J.T(J.Get(G_190, N.cut, ref S[418])) ? 20d : (J.T((J.NN(out Val t56, J.Get(G_190, N.ray, ref S[419])) ? J.Get(t56, N.riding, ref S[420]) : default(Val))) ? 13d : ((J.T(J.Get(pl_365, N.gliding, ref S[421])) ? 10.5d : 8d) + (J.T(out double t57, J.Gn(G_190, N.camOut, ref S[422])) ? t57 : 0d))));
_ = J.Set(cam_200, N.distNow, ref S[425], (J.Gn(cam_200, N.distNow, ref S[423]) + ((wantDist_368 - J.Gn(cam_200, N.distNow, ref S[424])) * Lib.Min(1d, (dt_363 * 2d)))));
double tx_369 = J.Xn(J.Get(pl_365, N.pos, ref S[426]), ref S[427]);
double ty_370 = (J.Yn(J.Get(pl_365, N.pos, ref S[428]), ref S[429]) + 1.7d);
double tz_371 = J.Zn(J.Get(pl_365, N.pos, ref S[430]), ref S[431]);
if (snap_364) { _ = J.M(J.Get(cam_200, N.target, ref S[432]), N.set, ref S[433], tx_369, ty_370, tz_371);
} else { double k_384 = Lib.Min(1d, (dt_363 * 12d));
_ = J.Set(J.Tmp(out Val t58, J.Get(cam_200, N.target, ref S[434])), N.x, ref S[438], (J.Xn(t58, ref S[435]) + ((tx_369 - J.Xn(J.Get(cam_200, N.target, ref S[436]), ref S[437])) * k_384)));
_ = J.Set(J.Tmp(out Val t59, J.Get(cam_200, N.target, ref S[439])), N.z, ref S[443], (J.Zn(t59, ref S[440]) + ((tz_371 - J.Zn(J.Get(cam_200, N.target, ref S[441]), ref S[442])) * k_384)));
_ = J.Set(J.Tmp(out Val t60, J.Get(cam_200, N.target, ref S[444])), N.y, ref S[448], (J.Yn(t60, ref S[445]) + ((ty_370 - J.Yn(J.Get(cam_200, N.target, ref S[446]), ref S[447])) * Lib.Min(1d, (dt_363 * 7d)))));
}
double cp_372 = Lib.Cos(J.Gn(cam_200, N.pitch, ref S[449]));
double up_373 = (Lib.Max(0d, (-J.Gn(cam_200, N.pitch, ref S[450]))) / 0.85d);
double dist_374 = (J.Gn(cam_200, N.distNow, ref S[451]) * (1d - (0.42d * up_373)));
double hx_375 = (Lib.Sin(J.Gn(cam_200, N.yaw, ref S[452])) * cp_372);
double hy_376 = Lib.Sin(J.Gn(cam_200, N.pitch, ref S[453]));
double hz_377 = (Lib.Cos(J.Gn(cam_200, N.yaw, ref S[454])) * cp_372);
double lift_378 = 0d;
_ = J.Set(camNear_203, N.length, ref S[455], 0d);
{ double i_385 = 0d;
for (; (i_385 < J.Len(M_world.colliders_146)); i_385++) { { Val c_386 = J.At(M_world.colliders_146, i_385);
Val r_387 = J.Add(J.Add((J.NN(out Val t61, J.Get(c_386, N.cr, ref S[456])) ? t61 : J.Get(c_386, N.r, ref S[457])), (Val)(0.2d)), (Val)(dist_374));
double ax_388 = (J.Xn(J.Get(cam_200, N.target, ref S[458]), ref S[459]) - J.Xn(c_386, ref S[460]));
if (((ax_388 < J.N(r_387)) && (ax_388 > (-J.N(r_387))))) { double az_389 = (J.Zn(J.Get(cam_200, N.target, ref S[461]), ref S[462]) - J.Zn(c_386, ref S[463]));
if (((az_389 < J.N(r_387)) && (az_389 > (-J.N(r_387))))) { _ = J.M(camNear_203, N.push, ref S[464], c_386);
}
}
} } }
{ double d_390 = 2.5d;
for (; (d_390 <= dist_374); _ = (d_390 += 0.75d)) { { double x_391 = (J.Xn(J.Get(cam_200, N.target, ref S[465]), ref S[466]) + (hx_375 * d_390));
double y_392 = (J.Yn(J.Get(cam_200, N.target, ref S[467]), ref S[468]) + (hy_376 * d_390));
double z_393 = (J.Zn(J.Get(cam_200, N.target, ref S[469]), ref S[470]) + (hz_377 * d_390));
Val hit_394 = Val.Null;
{ Arr t62 = J.It(camNear_203); for (int it62 = 0; it62 < t62.n; it62++) { Val c_395 = t62.a[it62];
{ Val r_396 = J.Add((J.NN(out Val t63, J.Get(c_395, N.cr, ref S[471])) ? t63 : J.Get(c_395, N.r, ref S[472])), (Val)(0.2d));
if ((((y_392 < J.N((J.NN(out Val t65, J.Get(c_395, N.ctop, ref S[475])) ? t65 : J.Get(c_395, N.top, ref S[476])))) && ((Math.Pow((x_391 - J.Xn(c_395, ref S[479])), 2d) + Math.Pow((z_393 - J.Zn(c_395, ref S[480])), 2d)) < (J.N(r_396) * J.N(r_396)))) && ((Math.Pow((J.Xn(J.Get(pl_365, N.pos, ref S[487]), ref S[488]) - J.Xn(c_395, ref S[489])), 2d) + Math.Pow((J.Zn(J.Get(pl_365, N.pos, ref S[490]), ref S[491]) - J.Zn(c_395, ref S[492])), 2d)) > Math.Pow(J.N(J.Add(r_396, (Val)(1d))), 2d)))) { _ = (hit_394 = c_395);
break;
}
} } }
if (J.T(hit_394)) { _ = (dist_374 = Lib.Max(CAM_MIN_202, (d_390 - 0.9d)));
if (((d_390 - 0.9d) < CAM_MIN_202)) { _ = (lift_378 = Lib.Min(5d, Lib.Max(0d, ((J.N((J.NN(out Val t66, J.Get(hit_394, N.ctop, ref S[493])) ? t66 : J.Get(hit_394, N.top, ref S[494]))) - y_392) + 0.6d))));
}
break;
}
} } }
_ = J.Set(cam_200, N.clip, ref S[496], Lib.Min(dist_374, ((J.NN(out Val t67, J.Get(cam_200, N.clip, ref S[495])) ? J.N(t67) : dist_374) + (dt_363 * 5d))));
_ = (dist_374 = J.Gn(cam_200, N.clip, ref S[497]));
_ = J.Set(cam_200, N.lift, ref S[500], J.Add((J.NN(out Val t68, J.Get(cam_200, N.lift, ref S[498])) ? t68 : (Val)(0d)), (Val)(((lift_378 - J.N((J.NN(out Val t69, J.Get(cam_200, N.lift, ref S[499])) ? t69 : (Val)(0d)))) * Lib.Min(1d, (dt_363 * 4d))))));
_ = J.M(camPos_201, N.set, ref S[501], (J.Xn(J.Get(cam_200, N.target, ref S[502]), ref S[503]) + (hx_375 * dist_374)), J.Add((Val)(((J.Yn(J.Get(cam_200, N.target, ref S[504]), ref S[505]) + (hy_376 * dist_374)) + 0.6d)), J.Get(cam_200, N.lift, ref S[506])), (J.Zn(J.Get(cam_200, N.target, ref S[507]), ref S[508]) + (hz_377 * dist_374)));
_ = J.Set(G_190, N.camPos, ref S[509], camPos_201);
_ = J.Set(G_190, N.camDist, ref S[512], J.M(camPos_201, N.distanceTo, ref S[510], J.Get(cam_200, N.target, ref S[511])));
double gy_379 = M_world.groundAt_137(J.Xn(camPos_201, ref S[513]), J.Zn(camPos_201, ref S[514]), (J.Yn(camPos_201, ref S[515]) + 6d));
if (((gy_379 > (-100000000d)) && (J.Yn(camPos_201, ref S[517]) < (gy_379 + 0.7d)))) { _ = J.Set(camPos_201, N.y, ref S[518], (gy_379 + 0.7d));
}
if ((J.Gn(G_190, N.shakeAmt, ref S[520]) > 0d)) { _ = J.Set(camPos_201, N.x, ref S[523], (J.Xn(camPos_201, ref S[521]) + ((Lib.Random() - 0.5d) * J.Gn(G_190, N.shakeAmt, ref S[522]))));
_ = J.Set(camPos_201, N.y, ref S[526], (J.Yn(camPos_201, ref S[524]) + ((Lib.Random() - 0.5d) * J.Gn(G_190, N.shakeAmt, ref S[525]))));
_ = J.Set(G_190, N.shakeAmt, ref S[528], Lib.Max(0d, (J.Gn(G_190, N.shakeAmt, ref S[527]) - (dt_363 * 1.6d))));
}
_ = J.M(J.Get(camera_172, N.position, ref S[529]), N.copy, ref S[530], camPos_201);
_ = J.M(camera_172, N.lookAt, ref S[531], J.X(J.Get(cam_200, N.target, ref S[532]), ref S[533]), (J.Yn(J.Get(cam_200, N.target, ref S[534]), ref S[535]) + ((up_373 * up_373) * 11d)), J.Z(J.Get(cam_200, N.target, ref S[536]), ref S[537]));
_ = J.M(J.Get(sky_181, N.position, ref S[538]), N.copy, ref S[539], J.Get(camera_172, N.position, ref S[540]));
_ = J.Set(J.Get(cloudSea_182, N.position, ref S[544]), N.x, ref S[545], J.X(J.Get(camera_172, N.position, ref S[542]), ref S[543]));
_ = J.Set(J.Get(cloudSea_182, N.position, ref S[549]), N.z, ref S[550], J.Z(J.Get(camera_172, N.position, ref S[547]), ref S[548]));
if (J.NN(out Val t72, J.Get(G_190, N.backdrop, ref S[551]))) { _ = J.M(t72, N.update, ref S[552], dt_363); }
return default(Val);
}
public static Val respawn_206(bool full_397) { Val pl_398 = J.Get(G_190, N.player, ref S[553]);
if (J.NN(out Val t73, J.Get(G_190, N.ray, ref S[554]))) { _ = J.M(t73, N.drop, ref S[555]); }
_ = J.M(M_ui.ui_16, N.flash, ref S[556], 1d, "#0b0f1a");
if (full_397) { _ = J.Set(pl_398, N.hp, ref S[558], J.Get(pl_398, N.maxHp, ref S[557]));
_ = J.M(J.Get(G_190, N.hush, ref S[559]), N.reset, ref S[560], G_190);
{ Arr t74 = J.It(J.Get(J.Get(G_190, N.guardians, ref S[561]), N.all, ref S[562])); for (int it74 = 0; it74 < t74.n; it74++) { Val g_399 = t74.a[it74];
{ if (J.T(J.Get(g_399, N.awake, ref S[563]))) { _ = J.M(g_399, N.reset, ref S[564]);
}
} } }
{ Arr t75 = J.It(J.Get(G_190, N.gloomlings, ref S[565])); for (int it75 = 0; it75 < t75.n; it75++) { Val g_400 = t75.a[it75];
{ if ((J.T(J.Get(g_400, N.add, ref S[566])) && !J.T(J.Get(g_400, N.dead, ref S[567])))) { _ = J.Set(g_400, N.dead, ref S[568], true);
_ = J.Set(J.Get(g_400, N.obj, ref S[570]), N.visible, ref S[571], false);
}
} } }
_ = J.M(pl_398, N.teleport, ref S[572], J.CS(J.GetK(J.Tmp(out Val t77, SPAWN_205), J.Get(J.Get(G_190, N.state, ref S[573]), N.checkpoint, ref S[574])), t77), Math.PI);
_ = J.M(M_ui.ui_16, N.hint, ref S[575], "The wisps carry you back to safe ground.", 4d);
} else { _ = J.M(pl_398, N.teleport, ref S[576], J.M(J.Get(pl_398, N.lastSafe, ref S[577]), N.clone, ref S[578]));
}
_ = J.Set(pl_398, N.iframes, ref S[579], 1.5d);
_ = updateCamera_204(0d, true);
return default(Val);
}
public static Val slotWisps_207() { Val s_401 = default(Val);
s_401 = J.Get(G_190, N.state, ref S[580]);
if ((J.T(J.Get(s_401, N.slot1, ref S[581])) && !J.T(J.M(J.Get(s_401, N.wisps, ref S[582]), N.includes, ref S[583], J.Get(s_401, N.slot1, ref S[584]))))) { _ = J.Set(s_401, N.slot1, ref S[585], Val.Null);
}
if ((J.T(J.Get(s_401, N.slot2, ref S[586])) && !J.T(J.M(J.Get(s_401, N.wisps, ref S[587]), N.includes, ref S[588], J.Get(s_401, N.slot2, ref S[589]))))) { _ = J.Set(s_401, N.slot2, ref S[590], Val.Null);
}
if (!J.T(J.Get(s_401, N.slot1, ref S[591]))) { _ = J.Set(s_401, N.slot1, ref S[595], (J.T(out Val t78, J.M(J.Get(s_401, N.wisps, ref S[592]), N.find, ref S[593], J.F1((_105, w_402) => (Val)(!J.Eq(w_402, J.Get(s_401, N.slot2, ref S[594])))))) ? t78 : Val.Null));
}
if (!J.T(J.Get(s_401, N.slot2, ref S[596]))) { _ = J.Set(s_401, N.slot2, ref S[600], (J.T(out Val t79, J.M(J.Get(s_401, N.wisps, ref S[597]), N.find, ref S[598], J.F1((_106, w_403) => (Val)(!J.Eq(w_403, J.Get(s_401, N.slot1, ref S[599])))))) ? t79 : Val.Null));
}
_ = J.M(J.Get(s_401, N.wisps, ref S[601]), N.forEach, ref S[602], J.F2((_107, k_404, i_405) => { _ = J.Set(J.GetK(J.Get(G_190, N.wisps, ref S[604]), k_404), N.friend, ref S[605], true);
_ = J.Set(J.GetK(J.Get(G_190, N.wisps, ref S[607]), k_404), N.slot, ref S[608], i_405);
return default(Val);
}));
_ = J.Set(G_190, N.friendCount, ref S[610], J.Len(J.Get(s_401, N.wisps, ref S[609])));
_ = J.Set(J.Get(G_190, N.player, ref S[614]), N.canGlide, ref S[615], J.M(J.Get(s_401, N.wisps, ref S[612]), N.includes, ref S[613], "gale"));
return default(Val);
}
public static Val befriend_209(Val kind_406) { Val s_407 = J.Get(G_190, N.state, ref S[616]);
Val w_408 = J.GetK(J.Get(G_190, N.wisps, ref S[617]), kind_406);
if (J.T(J.M(J.Get(s_407, N.wisps, ref S[618]), N.includes, ref S[619], kind_406))) { return default(Val);
}
_ = J.M(J.Get(s_407, N.wisps, ref S[620]), N.push, ref S[621], kind_406);
_ = slotWisps_207();
_ = M_audio.sfx_20((Val)("wisp"), 1d);
_ = M_input.rumble_8(0.5d, 0.8d, 400d);
_ = J.Set(w_408, N.pulse, ref S[622], 2d);
_ = J.M(J.Get(G_190, N.player, ref S[623]), N.oneShot, ref S[624], "Cheer", 1.2d);
_ = M_fx.burst_22(J.Get(J.Get(w_408, N.obj, ref S[625]), N.position, ref S[626]), J.O(L6, 60d, J.Get(w_408, N.color, ref S[627]), 7d, 1.2d, 0.5d));
Val t83 = J.GetK(WISP_BLURB_208, kind_406);
Val name_409 = J.At(t83, 0d);
Val sub_410 = J.At(t83, 1d);
Val hint_411 = J.At(t83, 2d);
_ = J.M(M_ui.ui_16, N.banner, ref S[628], "a wisp joins you", name_409, sub_410);
_ = J.M(M_ui.ui_16, N.hint, ref S[629], hint_411, 12d);
if (J.Eq(kind_406, (Val)("ember"))) { _ = J.M(M_ui.ui_16, N.objective, ref S[630], "Cross the bridge. One flame still burns on Emberfall, at the top of the tower", 12d);
}
if (J.Eq(kind_406, (Val)("tide"))) { _ = J.M(M_ui.ui_16, N.objective, ref S[631], J.Get(J.Get(ISLE_191, N.mist, ref S[632]), N.goal, ref S[633]), 12d);
}
_ = save_198();
return default(Val);
}
public static Val keeperLines_210() { Val s_412 = default(Val);
s_412 = J.Get(G_190, N.state, ref S[634]);
if (!J.T(J.Len(J.Get(s_412, N.wisps, ref S[635])))) { return J.A(J.A("You are awake. After all these years. I had stopped saying good morning to you.", "You came about my roof, the night the light went out. You fell asleep standing up, and nothing would wake you. I kept a blanket on you.", "My lantern burned that whole time. Last night it went out as well. And this morning, here you are.", "Orrin, my oldest friend, had sailed off to ask the sun what was wrong. The ship came home alone. I would like to know why.", "There is one small light left, over by my tent. It lets nobody near it. But it has been watching you."));
}
if (((J.N(J.Get(s_412, N.motes, ref S[637])) >= 25d) && !J.T(J.Get(s_412, N.lighthouse, ref S[638])))) { return J.A(J.A("You are carrying a pocketful of light. Twenty-five motes would be enough to wake my lantern.", "Hold still. This will only tingle a little."), relight_220_v);
}
if (((J.Gn(s_412, N.sparkTier, ref S[640]) < J.Len(SPARK_REWARDS_219)) && (J.KeyN(J.Get(s_412, N.sparks, ref S[643])) >= J.N(J.At(J.GetK(SPARK_REWARDS_219, J.Get(s_412, N.sparkTier, ref S[644])), 0d))))) { Val r_413 = default(Val);
r_413 = J.GetK(SPARK_REWARDS_219, J.Get(s_412, N.sparkTier, ref S[645]));
return J.A(J.A(J.At(r_413, 1d), string.Concat("They brought you something. ", J.S(J.At(r_413, 2d)), ".")), J.F0((_110) => { _ = (J.N(J.Set(s_412, N.sparkTier, ref S[647], J.Gn(s_412, N.sparkTier, ref S[646]) + 1d)) - 1d);
_ = J.CS(J.GetK(J.Tmp(out Val t84, r_413), 3d), t84, s_412);
_ = applyUpgrades_212();
_ = M_audio.sfx_20((Val)("wisp"), 1d);
_ = J.M(M_ui.ui_16, N.banner, ref S[648], "the sparklings thank you", J.At(J.M(J.At(r_413, 2d), N.split, ref S[649], ":"), 0d), (J.T(out Val t85, J.At(J.M(J.At(r_413, 2d), N.split, ref S[650], ":"), 1d)) ? t85 : (Val)("")));
_ = save_198();
return default(Val);
}));
}
if ((J.T((J.NN(out Val t86, J.Get(s_412, N.wonders, ref S[651])) ? J.Get(t86, N.cinder, ref S[652]) : default(Val))) && !J.T(J.Get(s_412, N.ship, ref S[653])))) { return J.A(J.A("You saw it through the old telescope? A world of fire, hanging in our sky. Orrin always swore it was real.", "You had better see something. Off the west cliff, under the tarpaulin. That is Orrin's ship, the Wayfarer.", "It came home by itself, that same night. Nobody at the helm, and the kettle still warm.", "It knows the way Orrin went. I never had the nerve to ask it."), J.F0((_111) => { _ = J.Set(s_412, N.ship, ref S[654], 1d);
_ = J.M(J.Get(G_190, N.voyage, ref S[655]), N.reveal, ref S[656], false);
_ = save_198();
return default(Val);
}));
}
if (J.T(J.M(J.Get(G_190, N.story, ref S[657]), N.ready, ref S[658]))) { return Val.Null;
}
if (J.T(J.Get(s_412, N.sunEnd, ref S[659]))) { return J.A(J.A("Good morning.", "I say it to everybody now. I say it to the lamp.", "The roof still leaks, by the way. Whenever you have a minute. No hurry."));
}
if (J.T(J.M(J.Get(G_190, N.story, ref S[660]), N.gateOpen, ref S[661]))) { return J.A((J.Ge(J.M(J.Get(G_190, N.missions, ref S[666]), N.count, ref S[667]), J.Get(J.Get(G_190, N.missions, ref S[668]), N.gate, ref S[669])) ? J.A("The gate will open for you now. It is the bright one in the middle of the map. You cannot miss it.", "It will ask you for what you are carrying, and it will be polite. Remember what Orrin wrote.") : J.A(string.Concat(new string[] { "The sun's gate wants ", J.S(J.Get(J.Get(G_190, N.missions, ref S[670]), N.gate, ref S[671])), " shards. You have ", J.S(J.M(J.Get(G_190, N.missions, ref S[672]), N.count, ref S[673])), "." }), "Anywhere you have woken will have some lying about. People will hand them over if you help them. They are only waiting for somebody to ask.")));
}
if ((J.T(J.Get(s_412, N.heart3, ref S[674])) && (J.Gn(J.Get(J.Get(G_190, N.story, ref S[678]), N.S, ref S[679]), N.told, ref S[680]) >= 1d))) { return J.A(J.At(J.O(L24, (J.T((J.NN(out Val t87, J.Get(s_412, N.wonders, ref S[681])) ? J.Get(t87, N.cinder, ref S[682]) : default(Val))) ? J.A("Orrin kept a log. If there are pages of it about, they will be near the heartstones. That is where anybody goes to get warm.", "I am not worried. I am only standing out here because I like the air.") : J.A("Orrin used to say the old telescope on Duskmoor could see past our sky, when all five of its star stones burn.", "I never believed it. But then I never believed in dawn either.")), J.A("Three worlds would be enough to go on, I think. Go where you like the look of.", "If you find more pages, bring them home. I know Orrin's hand. Even scorched."), J.A("I keep hearing it. \"Thank you for gathering it.\" As if you had picked up its shopping.", "It has a voice, so it was somebody. Find out who."), J.A("When it is quiet you can hear them hum, those shards of yours. I put my hand on your pack while you were asleep. Sorry.", "I could see how a person might want to keep that.")), Lib.Min(4d, J.Gn(J.Get(J.Get(G_190, N.story, ref S[683]), N.S, ref S[684]), N.told, ref S[685]))));
}
if (J.T(J.Get(s_412, N.heart5, ref S[686]))) { return J.A(J.A("Four isles awake. Even the moor. I can hardly believe it.", "The lantern has found the last isle. Hushpeak. Whatever swallowed the light is sitting at the top of it.", "The ferry stone knows the way now. Take every wisp you have. And visit Pip first."));
}
if (J.T(J.Get(s_412, N.heart4, ref S[687]))) { return J.A(J.A("Listen. You can hear the bells of Galecrest from here now.", "The lantern has found Duskmoor, to the south. The dark is thickest there. Even your wisps will struggle to push it back.", "There are old lanterns along its paths. They do not burn for long. The small lights of the moor used to hide in them. They will be glad of the company."));
}
if (J.T(J.Get(s_412, N.heart2, ref S[688]))) { return J.A(J.A("Two isles awake, and the lake is full again. You can hear it from here.", "The lantern has found another, far to the west. Galecrest. Its bells used to ring all day.", "They answer to wind, not fire. Nobody ever climbed up to ring them. They jumped."));
}
if ((J.T(J.Get(s_412, N.heart, ref S[689])) && J.T(J.Get(s_412, N.lighthouse, ref S[690])))) { return J.A(J.A("The lantern has found something. Look east: its beam has stopped on another isle.", "Mistmere. It was all water once. They had flumes that ran uphill. Orrin used to ride them on a tea tray.", "The old ferry stone at the east jetty is awake again. It will carry you there. Mind the thorns."));
}
if (J.T(J.Get(s_412, N.heart, ref S[691]))) { return J.A(J.A((J.T(J.Get(s_412, N.lighthouse, ref S[692])) ? "Look at it. Colour, all the way to the edge. I had forgotten the grass was green." : "You woke Emberfall! Bring me twenty-five motes and I will wake the lantern too."), "There are more isles out there in the dark. When the lantern is strong enough, it will show us the way to the next one."));
}
if (!J.T(J.M(J.Get(s_412, N.wisps, ref S[693]), N.includes, ref S[694], "gale"))) { return J.A(J.A("It chose you! An ember wisp. Ask it for fire and it will give it.", "Emberfall is over the bridge. One flame still burns there, on top of the tall tower. The stairs fell down years ago.", "Bram used to burn his old hay in the autumn. My washing went over the lighthouse. Twice."));
}
return J.A(J.A("I can see that flame from my tent. It has been up there on its own for a long time.", "The gloomlings put out any fire they can reach. They are not very careful about where they jump.", (J.T(J.Get(s_412, N.lighthouse, ref S[695])) ? "The lantern is with you." : "If you find loose motes of light, bring me twenty-five. My lantern has been dark too long.")));
}
public static Val applyUpgrades_212() { Val u_414 = J.Get(J.Get(G_190, N.state, ref S[696]), N.up, ref S[697]);
_ = J.Set(G_190, N.magnet, ref S[699], (J.T(J.Get(u_414, N.magnet, ref S[698])) ? 9.5d : 4.6d));
_ = J.Set(G_190, N.cdRate, ref S[701], (J.T(J.Get(u_414, N.swift, ref S[700])) ? 1.4d : 1d));
_ = J.Set(G_190, N.comboRate, ref S[703], (J.T(J.Get(u_414, N.bond, ref S[702])) ? 1.7d : 1d));
_ = J.Set(J.Get(G_190, N.player, ref S[706]), N.canDouble, ref S[707], !!J.T(J.Get(u_414, N.feather, ref S[705])));
_ = J.Set(J.Get(G_190, N.player, ref S[710]), N.airJumps, ref S[711], (J.T(J.Get(u_414, N.feather, ref S[709])) ? 1d : 0d));
if (J.T(J.Get(G_190, N.home, ref S[712]))) { _ = J.M(J.Get(G_190, N.home, ref S[713]), N.apply, ref S[714]);
}
if (J.NN(out Val t90, J.Get(G_190, N.charms, ref S[715]))) { _ = J.M(t90, N.apply, ref S[716]); }
return default(Val);
}
public static Val openShop_213() { Val s_415 = default(Val);
s_415 = J.Get(G_190, N.state, ref S[717]);
_ = J.M(M_ui.ui_16, N.openPause, ref S[718], J.M(J.M(UPGRADES_211, N.map, ref S[719], J.F1((_114, u_416) => J.O(L25, J.F0((_115) => (Val)((J.T(J.GetK(J.Get(s_415, N.up, ref S[720]), J.Get(u_416, N.id, ref S[721]))) ? string.Concat(J.S(J.Get(u_416, N.name, ref S[722])), " &nbsp;&middot;&nbsp; yours") : string.Concat(new string[] { J.S(J.Get(u_416, N.name, ref S[723])), ": ", J.S(J.Get(u_416, N.desc, ref S[724])), " &nbsp;&middot;&nbsp; ", J.S(J.Get(u_416, N.cost, ref S[725])), " motes" })))), J.F0((_116) => { if (J.T(J.GetK(J.Get(s_415, N.up, ref S[726]), J.Get(u_416, N.id, ref S[727])))) { return default(Val);
}
if ((J.N(J.Get(s_415, N.motes, ref S[730])) < J.Gn(u_416, N.cost, ref S[731]))) { _ = M_audio.sfx_20((Val)("clang"), 1d);
_ = J.M(M_ui.ui_16, N.hint, ref S[732], string.Concat("You need ", J.S((J.Gn(u_416, N.cost, ref S[733]) - J.N(J.Get(s_415, N.motes, ref S[734])))), " more motes for that."), 4d);
return default(Val);
}
_ = J.Set(s_415, N.motes, ref S[737], (J.N(J.Get(s_415, N.motes, ref S[735])) - J.Gn(u_416, N.cost, ref S[736])));
_ = J.SetK(J.Get(s_415, N.up, ref S[740]), J.Get(u_416, N.id, ref S[739]), 1d);
_ = J.M(M_ui.ui_16, N.motes, ref S[741], J.Get(s_415, N.motes, ref S[742]));
_ = M_audio.sfx_20((Val)("buy"), 1d);
_ = M_input.rumble_8(0.4d, 0.6d, 200d);
if (J.Eq(J.Get(u_416, N.id, ref S[743]), (Val)("heart"))) { _ = J.Set(s_415, N.maxHp, ref S[745], (J.Gn(s_415, N.maxHp, ref S[744]) + 1d));
_ = J.Set(J.Get(G_190, N.player, ref S[748]), N.maxHp, ref S[749], J.Get(s_415, N.maxHp, ref S[747]));
_ = J.Set(J.Get(G_190, N.player, ref S[752]), N.hp, ref S[753], J.Get(s_415, N.maxHp, ref S[751]));
}
_ = applyUpgrades_212();
_ = save_198();
return default(Val);
})))), N.concat, ref S[754], J.A(J.O(L25, J.F0((_117) => (Val)(string.Concat("Leave &nbsp;&middot;&nbsp; you have ", J.S(J.Get(s_415, N.motes, ref S[755])), " motes"))), J.F0((_118) => J.M(M_ui.ui_16, N.closePause, ref S[756]))))), "Pip's workshop", false);
return default(Val);
}
public static Val growHome_214(bool announce_417) { Val s_418 = J.Get(G_190, N.state, ref S[757]);
Val A_419 = J.Get(G_190, N.assets, ref S[758]);
if ((J.T(J.Get(s_418, N.heart, ref S[759])) && !J.T(J.Get(G_190, N.pip, ref S[760])))) { _ = J.Set(G_190, N.pip, ref S[761], J.New((Val)M_entities.Keeper_89, "pip", M_world.P_139((Val)("home"), 8.5d, 11d, 0d), scene_171));
_ = J.Set(J.Get(J.Get(J.Get(G_190, N.pip, ref S[765]), N.model, ref S[766]), N.rotation, ref S[767]), N.y, ref S[768], (-2.4d));
_ = M_world.placeProp_160(scene_171, J.Get(A_419, N.tent, ref S[769]), "home", 11d, 13.2d, 4.6d, 2.3d, 1.7d);
_ = M_world.placeProp_160(scene_171, J.Get(A_419, N.crate_A_big, ref S[770]), "home", 6.6d, 13d, 4.6d, 0.5d, 0.9d);
_ = M_world.placeProp_160(scene_171, J.Get(A_419, N.barrel, ref S[771]), "home", 11.4d, 9.6d, 4.6d, 0d, 0.7d);
if (announce_417) { _ = M_fx.burst_22(J.M(J.M(J.Get(J.Get(G_190, N.pip, ref S[772]), N.pos, ref S[773]), N.clone, ref S[774]), N.setY, ref S[775], (J.Yn(J.Get(J.Get(G_190, N.pip, ref S[776]), N.pos, ref S[777]), ref S[778]) + 1d)), J.O(L6, 40d, 16767370d, 5d, 1d, 0.5d));
}
}
if ((J.T(J.Get(s_418, N.heart2, ref S[779])) && !J.T(J.Get(G_190, N.cottage, ref S[780])))) { _ = J.Set(G_190, N.cottage, ref S[782], M_world.placeProp_160(scene_171, J.Get(A_419, N.building_home_B_blue, ref S[781]), "home", (-9.5d), 12.5d, 6.4d, 0.9d, 3d));
_ = M_world.placeProp_160(scene_171, J.Get(A_419, N.building_well_blue, ref S[783]), "home", (-3d), 14d, 4.6d, 0d, 1.3d);
_ = M_world.placeProp_160(scene_171, J.Get(A_419, N.flag_blue, ref S[784]), "home", (-13d), 8.5d, 5d, 1d, 0d);
}
return default(Val);
}
public static Val solarDone_216() { return J.M(WORLD_HEARTS_215, N.every, ref S[785], J.F1((_121, k_420) => J.GetK(J.Get(G_190, N.state, ref S[786]), k_420)));
}
public static Val solarFinale_217() { Val s_421 = J.Get(G_190, N.state, ref S[787]);
bool first_422 = !J.T(J.Get(s_421, N.solar, ref S[788]));
_ = J.Set(s_421, N.solar, ref S[789], 1d);
if (first_422) { _ = J.Set(s_421, N.maxHp, ref S[791], (J.Gn(s_421, N.maxHp, ref S[790]) + 1d));
_ = J.Set(J.Get(G_190, N.player, ref S[794]), N.maxHp, ref S[795], J.Get(s_421, N.maxHp, ref S[793]));
_ = J.Set(J.Get(G_190, N.player, ref S[798]), N.hp, ref S[799], J.Get(s_421, N.maxHp, ref S[797]));
_ = J.M(G_190, N.addMotes, ref S[800], 100d);
}
_ = J.M(M_ui.ui_16, N.banner, ref S[801], "your shards are humming", "Five worlds awake", (first_422 ? "One more heart, and 100 motes" : ""));
_ = M_audio.sfx_20((Val)("heart"), 1d);
_ = M_audio.sfx_20((Val)("chime"), 1d);
_ = M_input.rumble_8(1d, 1d, 900d);
_ = J.M(G_190, N.shake, ref S[802], 0.6d);
_ = M_fx.burst_22(J.M(J.M(J.Get(J.Get(G_190, N.player, ref S[803]), N.pos, ref S[804]), N.clone, ref S[805]), N.setY, ref S[806], (J.Yn(J.Get(J.Get(G_190, N.player, ref S[807]), N.pos, ref S[808]), ref S[809]) + 2d)), J.O(L26, 160d, 16771232d, 12d, 2.2d, 0.8d, 6d));
_ = J.M(M_ui.ui_16, N.objective, ref S[810], "Sail home and talk to Sable", 14d);
_ = save_198();
return default(Val);
}
public static Val hushGoes_218() { _ = J.M(M_ui.ui_16, N.say, ref S[811], "What is left of the Hush", J.A("I was only told to keep it safe.", "Now it is all over the place. It will get used up.", "I am a hand. It will want to know what happened to its hand."), J.F0((_124) => J.M(M_ui.ui_16, N.objective, ref S[812], "Ride the ferry stone home and tell Sable", 14d)));
return default(Val);
}
public static Val relight_220() { Val s_427 = J.Get(G_190, N.state, ref S[813]);
_ = J.Set(s_427, N.motes, ref S[815], (J.N(J.Get(s_427, N.motes, ref S[814])) - 25d));
_ = J.Set(s_427, N.lighthouse, ref S[816], true);
_ = J.Set(s_427, N.maxHp, ref S[818], (J.Gn(s_427, N.maxHp, ref S[817]) + 1d));
_ = J.Set(J.Get(G_190, N.player, ref S[821]), N.maxHp, ref S[822], J.Get(s_427, N.maxHp, ref S[820]));
_ = J.Set(J.Get(G_190, N.player, ref S[825]), N.hp, ref S[826], J.Get(s_427, N.maxHp, ref S[824]));
_ = J.M(M_ui.ui_16, N.motes, ref S[827], J.Get(s_427, N.motes, ref S[828]));
_ = applyLighthouse_221(false);
_ = M_audio.sfx_20((Val)("brazier"), 1d);
_ = M_audio.sfx_20((Val)("wisp"), 1d);
_ = M_input.rumble_8(0.8d, 0.8d, 500d);
_ = J.M(M_ui.ui_16, N.flash, ref S[829], 0.5d, "#ffe9b0");
_ = J.M(M_ui.ui_16, N.banner, ref S[830], "the lantern burns again", "Lantern Rest", "You feel stronger: one more heart");
_ = save_198();
return default(Val);
}
public static Val applyLighthouse_221(bool instant_428) { _ = J.M(J.Get(J.Get(M_world.world_161, N.lampMat, ref S[831]), N.color, ref S[832]), N.set, ref S[833], 16771496d);
_ = J.Set(J.Get(M_world.world_161, N.beams, ref S[835]), N.visible, ref S[836], true);
_ = J.Set(G_190, N.lhGrow, ref S[837], (instant_428 ? 1d : 0d));
if (!J.T(J.Get(G_190, N.lampGlow, ref S[838]))) { _ = J.Set(G_190, N.lampGlow, ref S[839], M_fx.glowSprite_24((Val)(16767370d), 16d, 0.9d));
_ = J.M(J.Get(J.Get(G_190, N.lampGlow, ref S[840]), N.position, ref S[841]), N.set, ref S[842], 0d, 15.9d, 0d);
_ = J.M(J.Get(M_world.world_161, N.lighthouse, ref S[843]), N.add, ref S[844], J.Get(G_190, N.lampGlow, ref S[845]));
}
return default(Val);
}
public static Val wakeHeart_222(Val p127_0) { Val isle_429 = J.Def(p127_0) ? p127_0 : (Val)("main");
_ = J.Set(G_190, N.cut, ref S[847], J.O(L27, 0d, 0d, isle_429, J.GetK(J.Get(G_190, N.heartOf, ref S[846]), isle_429)));
_ = J.Set(J.Get(G_190, N.player, ref S[849]), N.frozen, ref S[850], true);
_ = J.M(J.Get(J.Get(G_190, N.player, ref S[851]), N.vel, ref S[852]), N.set, ref S[853], 0d, 0d, 0d);
_ = J.M(M_ui.ui_16, N.prompt, ref S[854], Val.Null);
_ = M_audio.sfx_20((Val)("combo"), 1d);
return default(Val);
}
public static Val updateCutscene_224(double dt_432) { Val c_433 = J.Get(G_190, N.cut, ref S[855]);
Val h_434 = J.Get(c_433, N.h, ref S[856]);
bool main_435 = J.Eq(J.Get(c_433, N.isle, ref S[857]), (Val)("main"));
bool dawn_436 = J.Eq(J.Get(c_433, N.isle, ref S[858]), (Val)("hush"));
_ = J.Set(c_433, N.t, ref S[860], J.Add(J.Get(c_433, N.t, ref S[859]), (Val)(dt_432)));
_ = J.Set(cam_200, N.yaw, ref S[862], (J.Gn(cam_200, N.yaw, ref S[861]) + (dt_432 * 0.22d)));
_ = J.Set(cam_200, N.pitch, ref S[865], (J.Gn(cam_200, N.pitch, ref S[863]) + ((0.42d - J.Gn(cam_200, N.pitch, ref S[864])) * dt_432)));
if ((J.Eq(J.Get(c_433, N.stage, ref S[866]), (Val)(0d)) && (J.N(J.Get(c_433, N.t, ref S[868])) > 1.3d))) { _ = J.Set(c_433, N.stage, ref S[869], 1d);
_ = J.Set(h_434, N.awake, ref S[870], true);
_ = J.SetK(J.Get(G_190, N.state, ref S[874]), J.Get(J.GetK(ISLE_191, J.Get(c_433, N.isle, ref S[872])), N.flag, ref S[873]), true);
_ = M_audio.sfx_20((Val)("heart"), 1d);
_ = J.M(M_ui.ui_16, N.flash, ref S[875], 0.9d, "#fff3d0");
_ = M_input.rumble_8(1d, 1d, 900d);
_ = J.M(G_190, N.shake, ref S[876], 0.8d);
_ = M_fx.burst_22(J.M(J.M(J.Get(h_434, N.pos, ref S[877]), N.clone, ref S[878]), N.setY, ref S[879], (J.Yn(J.Get(h_434, N.pos, ref S[880]), ref S[881]) + 5d)), J.O(L6, 140d, 16765562d, 16d, 1.8d, 0.8d));
_ = J.M(J.Get(G_190, N.player, ref S[882]), N.oneShot, ref S[883], "Cheer", 3d);
}
if ((J.N(J.Get(c_433, N.stage, ref S[885])) >= 1d)) { double t_437 = Lib.Min(1d, ((J.N(J.Get(c_433, N.t, ref S[886])) - 1.3d) / 6d));
_ = J.Set(h_434, N.wave, ref S[888], (J.N(J.GetK(WAVE_223, J.Get(c_433, N.isle, ref S[887]))) * (1d - ((1d - t_437) * (1d - t_437)))));
{ Arr t102 = J.It(J.Get(G_190, N.gloomlings, ref S[889])); for (int it102 = 0; it102 < t102.n; it102++) { Val g_438 = t102.a[it102];
{ if ((((!J.T(J.Get(g_438, N.dead, ref S[890])) && !J.T(J.Get(g_438, N.chief, ref S[891]))) && J.Eq(J.Get(g_438, N.isle, ref S[892]), J.Get(c_433, N.isle, ref S[893]))) && (dawn_436 || (J.N(J.M(J.Get(g_438, N.pos, ref S[898]), N.distanceTo, ref S[899], J.Get(h_434, N.pos, ref S[900]))) < J.N(J.Get(h_434, N.wave, ref S[901])))))) { _ = J.M(g_438, N.die, ref S[902], G_190, true);
}
} } }
if (dawn_436) { _ = J.Set(J.Get(M_shaders.U_3, N.uGlobal, ref S[904]), N.value, ref S[905], ((t_437 * t_437) * (3d - (2d * t_437))));
}
}
if ((J.Eq(J.Get(c_433, N.stage, ref S[906]), (Val)(1d)) && (J.N(J.Get(c_433, N.t, ref S[908])) > 2.6d))) { _ = J.Set(c_433, N.stage, ref S[909], 2d);
if (dawn_436) { _ = J.M(M_ui.ui_16, N.banner, ref S[910], "the light is back", "Dawn", "Every isle is awake");
} else { _ = J.M(M_ui.ui_16, N.banner, ref S[911], "the isle of", J.Get(J.GetK(ISLE_191, J.Get(c_433, N.isle, ref S[912])), N.name, ref S[913]), "is awake");
}
}
if ((J.Eq(J.Get(c_433, N.stage, ref S[914]), (Val)(2d)) && (J.N(J.Get(c_433, N.t, ref S[916])) > 8.5d))) { _ = J.Set(G_190, N.cut, ref S[917], Val.Null);
_ = J.Set(J.Get(G_190, N.player, ref S[919]), N.frozen, ref S[920], false);
_ = J.Set(h_434, N.wave, ref S[922], J.GetK(WAVE_223, J.Get(c_433, N.isle, ref S[921])));
if (main_435) { _ = J.M(M_ui.ui_16, N.objective, ref S[923], "Emberfall is awake. Another isle is waiting in the dark.", 14d);
_ = J.M(M_ui.ui_16, N.hint, ref S[924], ((J.T(J.Get(J.Get(G_190, N.state, ref S[925]), N.lighthouse, ref S[926])) ? "The lantern has found another isle. Talk to Sable at Lantern Rest." : "Bring Sable twenty-five motes to wake the lantern. It will show the way to the next isle.") + " A tinker has set up shop there too."), 12d);
}
_ = growHome_214(true);
_ = M_levels.showLevel_12(G_190, J.Get(G_190, N.level, ref S[927]));
if (J.T(J.M(M_world.CINDER_ISLES_34, N.includes, ref S[928], J.Get(c_433, N.isle, ref S[929])))) { Val left_439 = J.M(J.M(M_world.CINDER_ISLES_34, N.filter, ref S[930], J.F1((_129, id_440) => (Val)(!J.T(J.GetK(J.Get(G_190, N.state, ref S[931]), J.Get(J.GetK(ISLE_191, id_440), N.flag, ref S[932])))))), N.map, ref S[933], J.F1((_130, id_441) => J.Get(J.GetK(ISLE_191, id_441), N.name, ref S[934])));
_ = J.M(G_190, N.addMotes, ref S[935], 40d);
if (!J.T(J.Len(left_439))) { _ = J.M(M_ui.ui_16, N.banner, ref S[936], "a whole world", "Cinderglass is awake", "You feel stronger: one more heart");
_ = J.Set(J.Tmp(out Val t105, J.Get(G_190, N.state, ref S[937])), N.maxHp, ref S[939], (J.Gn(t105, N.maxHp, ref S[938]) + 1d));
_ = J.Set(J.Get(G_190, N.player, ref S[943]), N.maxHp, ref S[944], J.Get(J.Get(G_190, N.state, ref S[941]), N.maxHp, ref S[942]));
_ = J.Set(J.Get(G_190, N.player, ref S[948]), N.hp, ref S[949], J.Get(J.Get(G_190, N.state, ref S[946]), N.maxHp, ref S[947]));
_ = J.Set(J.Get(J.Get(G_190, N.state, ref S[952]), N.wonders, ref S[953]), N.rime, ref S[954], 1d);
_ = J.M(M_ui.ui_16, N.objective, ref S[955], "A new world shines on the star map: Rimehollow", 14d);
_ = J.M(M_ui.ui_16, N.hint, ref S[956], "In the Glass Heart's light, a pale world shows far out past the sun. Take the Wayfarer's helm to find it.", 12d);
} else { _ = J.M(M_ui.ui_16, N.objective, ref S[957], string.Concat(J.S(J.Get(J.GetK(ISLE_191, J.Get(c_433, N.isle, ref S[958])), N.name, ref S[959])), " is awake. Still asleep: ", J.S(J.M(left_439, N.join, ref S[960], ", "))), 14d);
_ = J.M(M_ui.ui_16, N.hint, ref S[961], (J.Eq(J.Get(c_433, N.isle, ref S[962]), (Val)("cinder")) ? "The Glass Heart gives you 40 motes. Three roads of hot air leave this isle, to the west, the east and the north. Ride the vents and glide." : "The heart gives you 40 motes. The roads of hot air lead back to the landing isle and the Wayfarer."), 12d);
}
} else if (J.Eq(J.Get(c_433, N.isle, ref S[963]), (Val)("rime"))) { _ = J.M(G_190, N.addMotes, ref S[964], 50d);
_ = J.Set(J.Get(J.Get(G_190, N.state, ref S[967]), N.wonders, ref S[968]), N.clock, ref S[969], 1d);
_ = J.M(M_ui.ui_16, N.objective, ref S[970], "Rimehollow is awake. A new world shines on the star map: Clockroot", 14d);
_ = J.M(M_ui.ui_16, N.hint, ref S[971], "The Rime Heart gives you 50 motes, and its light finds a small world close to the sun. Take the Wayfarer's helm.", 12d);
} else if (J.Eq(J.Get(c_433, N.isle, ref S[972]), (Val)("clock"))) { _ = J.M(G_190, N.addMotes, ref S[973], 50d);
_ = J.Set(J.Get(J.Get(G_190, N.state, ref S[976]), N.wonders, ref S[977]), N.tide, ref S[978], 1d);
_ = J.M(M_ui.ui_16, N.objective, ref S[979], "Clockroot is awake. A new world shines on the star map: Tidewell", 14d);
_ = J.M(M_ui.ui_16, N.hint, ref S[980], "The Root Heart gives you 50 motes. Its clocks all point the same way: to a blue world far from the sun.", 12d);
} else if (J.Eq(J.Get(c_433, N.isle, ref S[981]), (Val)("tide"))) { _ = J.M(G_190, N.addMotes, ref S[982], 50d);
if (!J.T(solarDone_216())) { _ = J.M(M_ui.ui_16, N.objective, ref S[983], "Tidewell is awake. The road goes on to the sun", 14d);
_ = J.M(M_ui.ui_16, N.hint, ref S[984], "A page has come down by the heartstone. But the Hush still sits on Hushpeak, back home, and Sable is alone with it.", 12d);
}
} else if (J.T(J.M(J.Get(G_190, N.story, ref S[985]), N.woke, ref S[986], J.Get(c_433, N.isle, ref S[987])))) { } else if ((!main_435 && !dawn_436)) { _ = J.M(M_ui.ui_16, N.objective, ref S[988], string.Concat(J.S(J.Get(J.GetK(ISLE_191, J.Get(c_433, N.isle, ref S[989])), N.name, ref S[990])), " is awake. The dark is not gone yet."), 14d);
_ = J.M(M_ui.ui_16, N.hint, ref S[991], "The lantern has found another isle. Talk to Sable at Lantern Rest.", 12d);
}





if (dawn_436) { _ = J.Set(J.Get(M_shaders.U_3, N.uGlobal, ref S[993]), N.value, ref S[994], 1d);
_ = J.M(M_ui.ui_16, N.objective, ref S[995], "Every isle is awake", 14d);
if (J.T(solarDone_216())) { _ = solarFinale_217();
}
_ = hushGoes_218();
} else if ((J.Eq(J.Get(c_433, N.isle, ref S[996]), (Val)("tide")) && J.T(solarDone_216()))) { _ = solarFinale_217();
}

_ = save_198();
}
return default(Val);
}
public static Val isleOpen_225(Val id_442) { Val s_443 = J.Get(G_190, N.state, ref S[997]);
return (J.T(out Val t112, (J.T(out Val t113, (J.T(out Val t114, (J.T(out Val t115, (J.T(out Val t116, (J.T(out Val t117, (J.T(out Val t118, (J.T(out Val t119, (J.T(out Val t120, J.M(M_world.CINDER_ISLES_34, N.includes, ref S[998], id_442)) ? t120 : J.M(M_world.SOLO_64, N.includes, ref S[999], id_442))) ? t119 : (Val)(J.Eq(id_442, (Val)("home"))))) ? t118 : (Val)(J.Eq(id_442, (Val)("main"))))) ? t117 : (J.T(out Val t121, (Val)(J.Eq(id_442, (Val)("wick")))) ? J.Get(s_443, N.heart, ref S[1000]) : t121))) ? t116 : (J.T(out Val t122, (Val)(J.Eq(id_442, (Val)("reed")))) ? J.Get(s_443, N.heart2, ref S[1001]) : t122))) ? t115 : (J.T(out Val t123, (J.T(out Val t124, (Val)(J.Eq(id_442, (Val)("mist")))) ? J.Get(s_443, N.heart, ref S[1002]) : t124)) ? J.Get(s_443, N.lighthouse, ref S[1003]) : t123))) ? t114 : (J.T(out Val t125, (Val)(J.Eq(id_442, (Val)("gale")))) ? J.Get(s_443, N.heart2, ref S[1004]) : t125))) ? t113 : (J.T(out Val t126, (Val)(J.Eq(id_442, (Val)("dusk")))) ? J.Get(s_443, N.heart4, ref S[1005]) : t126))) ? t112 : (J.T(out Val t127, (Val)(J.Eq(id_442, (Val)("hush")))) ? (J.T(out Val t128, J.Get(s_443, N.heart5, ref S[1006])) ? t128 : J.Get(s_443, N.heart3, ref S[1007])) : t127));
}
public static Val roadOpen_226(Val r_444) => (J.T(out Val t129, (J.T(out Val t130, J.Get(J.Get(G_190, N.player, ref S[1008]), N.canGlide, ref S[1009])) ? isleOpen_225(J.Get(r_444, N.from, ref S[1010])) : t130)) ? isleOpen_225(J.Get(r_444, N.to, ref S[1011])) : t129);
public static Val openCache_228(Val c_445) { Val s_446 = J.Get(G_190, N.state, ref S[1012]);
_ = J.SetK(J.Get(s_446, N.caches, ref S[1015]), J.Get(c_445, N.to, ref S[1014]), 1d);
_ = J.Set(J.Get(J.Get(c_445, N.lid, ref S[1018]), N.rotation, ref S[1019]), N.x, ref S[1020], (-1.2d));
_ = J.Set(J.Get(J.Get(c_445, N.lid, ref S[1023]), N.position, ref S[1024]), N.z, ref S[1025], (-0.3d));
_ = J.Set(J.Get(c_445, N.glow, ref S[1027]), N.visible, ref S[1028], false);
_ = M_audio.sfx_20((Val)("spark"), 1d);
_ = M_fx.burst_22(J.M(J.M(J.Get(c_445, N.pos, ref S[1029]), N.clone, ref S[1030]), N.setY, ref S[1031], (J.Yn(J.Get(c_445, N.pos, ref S[1032]), ref S[1033]) + 1d)), J.O(L26, 40d, 16765562d, 6d, 0.9d, 0.45d, 2d));
_ = J.M(G_190, N.addMotes, ref S[1034], 15d);
_ = save_198();
_ = J.M(M_ui.ui_16, N.say, ref S[1035], string.Concat(new string[] { "A wayfarer's note (", J.S(J.KeyN(J.Get(s_446, N.caches, ref S[1036]))), " of ", J.S(J.Len(J.Get(G_190, N.caches, ref S[1037]))), ")" }), J.M(J.GetK(CACHE_NOTES_227, J.Get(c_445, N.to, ref S[1038])), N.concat, ref S[1039], J.A("15 motes are tucked under the note. It is signed: Orrin.")));
return default(Val);
}
public static Val updateRoads_229(double dt_447) { Val pl_448 = J.Get(J.Get(G_190, N.player, ref S[1040]), N.pos, ref S[1041]);
if (J.T(J.Get(G_190, N.ferryStone, ref S[1042]))) { _ = J.Set(J.Get(J.Get(G_190, N.ferryStone, ref S[1050]), N.beam, ref S[1051]), N.visible, ref S[1052], (!J.T(J.Get(G_190, N.ferry, ref S[1045])) && !!(J.T(J.Get(J.Get(G_190, N.state, ref S[1046]), N.heart, ref S[1047])) && J.T(J.Get(J.Get(G_190, N.state, ref S[1048]), N.lighthouse, ref S[1049])))));
}
{ Arr t137 = J.It(J.Get(G_190, N.roadVents, ref S[1053])); for (int it137 = 0; it137 < t137.n; it137++) { Val v_449 = t137.a[it137];
{ Val open_450 = roadOpen_226(J.Get(v_449, N.road, ref S[1054]));
if (J.T(open_450)) { _ = J.Set(v_449, N.timer, ref S[1055], 1d);
}
if (J.T(J.Get(v_449, N.beam, ref S[1056]))) { _ = J.Set(J.Get(v_449, N.beam, ref S[1058]), N.visible, ref S[1059], open_450);
}
double d_451 = Lib.Hypot((J.Xn(pl_448, ref S[1060]) - J.Xn(J.Get(v_449, N.pos, ref S[1061]), ref S[1062])), (J.Zn(pl_448, ref S[1063]) - J.Zn(J.Get(v_449, N.pos, ref S[1064]), ref S[1065])));
if (((d_451 < 4d) && (Math.Abs((J.Yn(pl_448, ref S[1069]) - J.Yn(J.Get(v_449, N.pos, ref S[1070]), ref S[1071]))) < 3d))) { _ = J.M(G_190, N.hintOnce, ref S[1072], (J.T(open_450) ? "road" : "road-asleep"), (J.T(open_450) ? "A wind road. Step into the vent, ride the air up, then hold <span class=\"btn a\">A</span> to glide to the next islet." : "This vent is asleep. The wind road wakes once the ferry reaches the isles at both ends, and you can glide."), 9d);
}
} } }
return default(Val);
}
public static Val findInteract_230() { Val pl_452 = default(Val);
Val s_453 = default(Val);
pl_452 = J.Get(J.Get(G_190, N.player, ref S[1073]), N.pos, ref S[1074]);
s_453 = J.Get(G_190, N.state, ref S[1075]);
{ Arr t139 = (kept140 ??= J.It(J.A("ember", "gale", "terra", "tide"))); for (int it139 = 0; it139 < t139.n; it139++) { Val k_455 = t139.a[it139];
{ Val w_456 = J.GetK(J.Get(G_190, N.wisps, ref S[1076]), k_455);
if ((!J.T(J.Get(w_456, N.friend, ref S[1077])) && (J.N(J.M(J.Get(J.Get(w_456, N.obj, ref S[1081]), N.position, ref S[1082]), N.distanceTo, ref S[1083], pl_452)) < 4d))) { return J.O(L28, "<span class=\"btn x\">X</span> Reach out to the little light", J.F0((_136) => befriend_209(k_455)));
}
} } }
if ((J.T(J.Get(G_190, N.pip, ref S[1084])) && (J.N(J.M(J.Get(J.Get(G_190, N.pip, ref S[1088]), N.pos, ref S[1089]), N.distanceTo, ref S[1090], pl_452)) < 3.6d))) { return J.O(L28, "<span class=\"btn x\">X</span> Visit Pip's workshop", J.F0((_137) => { if (J.T(J.Get(J.Get(s_453, N.seen, ref S[1091]), N.pip, ref S[1092]))) { return openShop_213();
}
_ = J.Set(J.Get(s_453, N.seen, ref S[1094]), N.pip, ref S[1095], 1d);
_ = J.M(M_ui.ui_16, N.say, ref S[1096], "Pip, the tinker", J.A("Oh! A customer. I walked here the moment the colour came back to Emberfall.", "I make things out of light. You bring the motes, I do the tinkering. Have a look."), openShop_213_v);
return default(Val);
}));
}
if ((J.N(J.M(J.Get(J.Get(G_190, N.keeper, ref S[1100]), N.pos, ref S[1101]), N.distanceTo, ref S[1102], pl_452)) < 3.6d)) { return J.O(L28, "<span class=\"btn x\">X</span> Talk to Sable", J.F0((_138) => { Val said_457 = keeperLines_210();
if (!J.T(said_457)) { return J.M(J.Get(G_190, N.story, ref S[1103]), N.tell, ref S[1104]);
}
Val t141 = said_457;
Val lines_458 = J.At(t141, 0d);
Val done_459 = J.At(t141, 1d);
_ = J.M(M_ui.ui_16, N.say, ref S[1105], "Sable, keeper of the lantern", lines_458, done_459);
return default(Val);
}));
}
if ((J.T(J.Get(G_190, N.orrin, ref S[1106])) && (J.N(J.M(J.Get(J.Get(G_190, N.orrin, ref S[1110]), N.pos, ref S[1111]), N.distanceTo, ref S[1112], pl_452)) < 3d))) { return J.O(L28, "<span class=\"btn x\">X</span> Talk to Orrin", J.F0((_139) => J.M(M_ui.ui_16, N.say, ref S[1113], "Orrin, the wayfarer", J.At(HOME_ORRIN_262, J.Set(G_190, N.orrinSaid, ref S[1115], (((J.NN(out Val t142, J.Get(G_190, N.orrinSaid, ref S[1114])) ? J.N(t142) : (-1d)) + 1d) % J.Len(HOME_ORRIN_262)))))));
}
{ Arr t143 = J.It(ORDER_192); for (int it143 = 0; it143 < t143.n; it143++) { Val id_460 = t143.a[it143];
{ Val h_461 = J.GetK(J.Get(G_190, N.heartOf, ref S[1116]), id_460);
if ((((!J.Eq(id_460, (Val)("hush")) && J.T(J.Get(h_461, N.ready, ref S[1117]))) && !J.T(J.GetK(s_453, J.Get(J.GetK(ISLE_191, id_460), N.flag, ref S[1118])))) && (J.N(J.M(J.Get(h_461, N.pos, ref S[1121]), N.distanceTo, ref S[1122], pl_452)) < (J.Eq(id_460, (Val)("main")) ? 8d : 6d)))) { return J.O(L28, "<span class=\"btn x\">X</span> Wake the heartstone", J.F0((_140) => wakeHeart_222(id_460)));
}
} } }
{ Val q_462 = (J.T(out Val t144, (J.T(out Val t145, (J.T(out Val t146, (J.T(out Val t147, (J.T(out Val t148, (J.T(out Val t149, (J.T(out Val t150, J.M(J.Get(G_190, N.quests, ref S[1123]), N.interact, ref S[1124], pl_452)) ? t150 : J.M(J.Get(G_190, N.wonders, ref S[1125]), N.interact, ref S[1126], pl_452))) ? t149 : J.M(J.Get(G_190, N.cisles, ref S[1127]), N.interact, ref S[1128], pl_452))) ? t148 : J.M(J.Get(G_190, N.extras, ref S[1129]), N.reduce, ref S[1130], J.F2((_141, q_463, m_464) => (J.T(out Val t151, q_463) ? t151 : J.M(m_464, N.interact, ref S[1131], pl_452))), Val.Null))) ? t147 : J.M(J.Get(G_190, N.voyage, ref S[1132]), N.interact, ref S[1133], pl_452))) ? t146 : J.M(J.Get(G_190, N.ray, ref S[1134]), N.interact, ref S[1135], pl_452))) ? t145 : J.M(J.Get(G_190, N.home, ref S[1136]), N.interact, ref S[1137], pl_452))) ? t144 : J.M(J.Get(G_190, N.guardians, ref S[1138]), N.callOut, ref S[1139]));
if (J.T(q_462)) { return q_462;
}
}
{ Arr t152 = J.It(J.Get(G_190, N.caches, ref S[1140])); for (int it152 = 0; it152 < t152.n; it152++) { Val c_465 = t152.a[it152];
{ if ((!J.T(J.GetK(J.Get(s_453, N.caches, ref S[1141]), J.Get(c_465, N.to, ref S[1142]))) && (J.N(J.M(J.Get(c_465, N.pos, ref S[1145]), N.distanceTo, ref S[1146], pl_452)) < 2.8d))) { return J.O(L28, "<span class=\"btn x\">X</span> Open the wayfarer's cache", J.F0((_142) => openCache_228(c_465)));
}
} } }
Val fs_454 = J.Get(G_190, N.ferryStone, ref S[1147]);
if (((!J.T(J.Get(G_190, N.ferry, ref S[1148])) && (Lib.Hypot((J.Xn(pl_452, ref S[1153]) - J.Xn(fs_454, ref S[1154])), (J.Zn(pl_452, ref S[1155]) - J.Zn(fs_454, ref S[1156]))) < 6.5d)) && (Math.Abs((J.Yn(pl_452, ref S[1159]) - J.N(J.Get(fs_454, N.top, ref S[1160])))) < 3d))) { Val dests_466 = default(Val);
if (!J.Eq(J.Get(fs_454, N.at, ref S[1161]), (Val)("home"))) { return J.O(L28, "<span class=\"btn x\">X</span> Ride the ferry stone home", J.F0((_143) => startFerry_234((Val)("home"))));
}
dests_466 = J.M(J.A(J.A("mist", "Mistmere", (J.T(out Val t153, J.Get(s_453, N.heart, ref S[1162])) ? J.Get(s_453, N.lighthouse, ref S[1163]) : t153)), J.A("gale", "Galecrest", J.Get(s_453, N.heart2, ref S[1164])), J.A("dusk", "Duskmoor", J.Get(s_453, N.heart4, ref S[1165])), J.A("hush", "Hushpeak, the last isle", (J.T(out Val t154, J.Get(s_453, N.heart5, ref S[1166])) ? t154 : J.Get(s_453, N.heart3, ref S[1167])))), N.filter, ref S[1168], J.F1((_144, d_467) => J.At(d_467, 2d)));
if ((J.Len(dests_466) == 1d)) { return J.O(L28, string.Concat("<span class=\"btn x\">X</span> Ride the ferry stone to ", J.S(J.At(J.At(dests_466, 0d), 1d))), J.F0((_145) => startFerry_234(J.At(J.At(dests_466, 0d), 0d))));
}
if (J.T(J.Len(dests_466))) { return J.O(L28, "<span class=\"btn x\">X</span> Ride the ferry stone", J.F0((_146) => J.M(M_ui.ui_16, N.openPause, ref S[1169], J.M(J.M(dests_466, N.map, ref S[1170], J.F1((_147, p147_0) => { Val id_468 = J.At(p147_0, 0d);
Val name_469 = J.At(p147_0, 1d);
return J.O(L25, J.F0((_148) => (Val)((J.S(name_469) + (J.T(J.GetK(s_453, J.Get(J.GetK(ISLE_191, id_468), N.flag, ref S[1171]))) ? " &nbsp;&middot;&nbsp; awake" : "")))), J.F0((_149) => { _ = J.M(M_ui.ui_16, N.closePause, ref S[1172]);
_ = startFerry_234(id_468);
return default(Val);
})); })), N.concat, ref S[1173], J.A(J.O(L25, J.F0((_150) => (Val)("Stay here")), J.F0((_151) => J.M(M_ui.ui_16, N.closePause, ref S[1174]))))), "Where to?", false)));
}
return J.O(L28, "<span class=\"btn x\">X</span> Touch the ferry stone", J.F0((_152) => J.M(M_ui.ui_16, N.hint, ref S[1175], "The ferry stone is asleep. It will wake when Emberfall is awake and the lantern is lit.", 7d)));
}
return Val.Null;
}
public static Val FERRY_POS_231() => Lib.Object_fromEntries(J.M(Lib.Object_entries(J.Get(M_world.world_161, N.docks, ref S[1176])), N.map, ref S[1177], J.F1((_154, p154_0) => { Val k_470 = J.At(p154_0, 0d);
Val d_471 = J.At(p154_0, 1d);
return J.A(k_470, J.M(J.M(J.M(J.Get(d_471, N.pos, ref S[1178]), N.clone, ref S[1179]), N.addScaledVector, ref S[1180], J.Get(d_471, N.@out, ref S[1181]), 3.9d), N.setY, ref S[1182], (J.Yn(J.Get(d_471, N.pos, ref S[1183]), ref S[1184]) - 0.15d))); })));
public static Val makeFerry_232(Val at_472) { Val geo_473 = (Val)new Three.CylinderGeometry(2.6d, 1.3d, 1.1d, 9d);
_ = J.M(geo_473, N.translate, ref S[1185], 0d, (-0.55d), 0d);
Val mesh_474 = (Val)new Three.Mesh(geo_473, patchLitMat_16(9273208d));
_ = J.Set(mesh_474, N.castShadow, ref S[1186], true);
_ = J.Set(mesh_474, N.receiveShadow, ref S[1187], true);
_ = J.M(scene_171, N.add, ref S[1188], mesh_474);
Val glow_475 = M_fx.glowSprite_24((Val)(8382207d), 7d, 0.5d);
_ = J.Set(J.Get(glow_475, N.position, ref S[1190]), N.y, ref S[1191], (-1.3d));
_ = J.M(mesh_474, N.add, ref S[1192], glow_475);
Val beam_476 = M_fx.lightBeam_29((Val)(8382207d), 18d, 1.6d);
_ = J.Set(J.Get(beam_476, N.position, ref S[1194]), N.y, ref S[1195], (-0.2d));
_ = J.M(mesh_474, N.add, ref S[1196], beam_476);
Val p_477 = J.GetK(FERRY_POS_231(), at_472);
_ = J.Set(G_190, N.ferryStone, ref S[1201], J.O(L29, J.X(p_477, ref S[1197]), J.Z(p_477, ref S[1198]), 2.6d, J.Y(p_477, ref S[1199]), (J.Yn(p_477, ref S[1200]) - 1.2d), true, at_472, mesh_474, glow_475, beam_476, 0d, 0d));
_ = J.M(J.Get(mesh_474, N.position, ref S[1202]), N.copy, ref S[1203], p_477);
_ = J.M(J.Get(G_190, N.platforms, ref S[1204]), N.push, ref S[1205], J.Get(G_190, N.ferryStone, ref S[1206]));
return default(Val);
}
public static Val enterLevel_233(Val lv_478) { Val prev_479 = J.Get(G_190, N.level, ref S[1207]);
_ = M_levels.showLevel_12(G_190, lv_478);
Val L_480 = M_levels.lookOf_16(lv_478);
if ((!J.Eq(J.Get(G_190, N.mode, ref S[1208]), (Val)("play")) || !J.T(prev_479))) { return default(Val);
}
_ = J.M(M_ui.ui_16, N.flash, ref S[1209], 0.55d, ("#" + J.S(J.M((Val)new Three.Color(J.At(J.Get(L_480, N.fog, ref S[1210]), (J.T(J.GetK(J.Get(G_190, N.state, ref S[1211]), (J.NN(out Val t157, J.GetK(ISLE_191, lv_478)) ? J.Get(t157, N.flag, ref S[1212]) : default(Val)))) ? 1d : 0d))), N.getHexString, ref S[1213]))));
if ((!J.T(J.M(lv_478, N.startsWith, ref S[1214], "road-")) && !J.T(J.M(prev_479, N.startsWith, ref S[1215], "road-")))) { _ = J.M(M_ui.ui_16, N.banner, ref S[1216], (J.Eq(lv_478, (Val)("home")) ? "home" : "you enter"), J.Get(L_480, N.name, ref S[1217]), J.Get(L_480, N.sub, ref S[1218]));
} else if (!J.T(J.M(lv_478, N.startsWith, ref S[1219], "road-"))) { _ = J.M(M_ui.ui_16, N.banner, ref S[1220], "you reach", J.Get(L_480, N.name, ref S[1221]), J.Get(L_480, N.sub, ref S[1222]));
} else if (!J.T(J.GetK(J.Get(J.Get(G_190, N.state, ref S[1223]), N.seen, ref S[1224]), ("road-" + J.S(lv_478))))) { _ = J.SetK(J.Get(J.Get(G_190, N.state, ref S[1227]), N.seen, ref S[1228]), ("road-" + J.S(lv_478)), 1d);
_ = J.M(M_ui.ui_16, N.banner, ref S[1229], "a wind road", ("To " + J.S(J.Get(M_levels.lookOf_16(J.M(lv_478, N.slice, ref S[1230], 5d)), N.name, ref S[1231]))), "Ride the air from islet to islet");
}


return default(Val);
}
public static Val startFerry_234(Val to_481) { Val fs_482 = J.Get(G_190, N.ferryStone, ref S[1232]);
_ = J.Set(G_190, N.ferry, ref S[1233], J.O(L30, 0d, to_481, false));
_ = J.M(J.Get(G_190, N.player, ref S[1234]), N.teleport, ref S[1235], (Val)new Three.Vector3(J.X(fs_482, ref S[1236]), J.Get(fs_482, N.top, ref S[1237]), J.Z(fs_482, ref S[1238])), J.Get(J.Get(G_190, N.player, ref S[1239]), N.yaw, ref S[1240]));
_ = M_audio.sfx_20((Val)("combo"), 1d);
_ = M_input.rumble_8(0.5d, 0.5d, 300d);
_ = J.M(M_ui.ui_16, N.prompt, ref S[1241], Val.Null);
_ = J.M(M_ui.ui_16, N.fadeTo, ref S[1242], 1d, 0.7d);
return default(Val);
}
public static Val updateFerry_235(double dt_483) { Val f_484 = J.Get(G_190, N.ferry, ref S[1243]);
Val fs_485 = J.Get(G_190, N.ferryStone, ref S[1244]);
Val pl_486 = J.Get(G_190, N.player, ref S[1245]);
_ = J.Set(f_484, N.t, ref S[1247], J.Add(J.Get(f_484, N.t, ref S[1246]), (Val)(dt_483)));
_ = J.M(J.Get(pl_486, N.pos, ref S[1248]), N.set, ref S[1249], J.X(fs_485, ref S[1250]), J.Get(fs_485, N.top, ref S[1251]), J.Z(fs_485, ref S[1252]));
_ = J.M(J.Get(pl_486, N.vel, ref S[1253]), N.set, ref S[1254], 0d, 0d, 0d);
_ = J.Set(pl_486, N.grounded, ref S[1255], true);
_ = J.Set(pl_486, N.standingOn, ref S[1256], fs_485);
if ((Lib.Random() < (dt_483 * 40d))) { _ = M_fx.burst_22((Val)new Three.Vector3(J.X(fs_485, ref S[1257]), (J.N(J.Get(fs_485, N.top, ref S[1258])) - 1d), J.Z(fs_485, ref S[1259])), J.O(L6, 1d, 10481663d, 2d, 0.7d, 0.4d));
}
if ((J.N(J.Get(f_484, N.t, ref S[1261])) < 0.8d)) { _ = J.Set(fs_485, N.top, ref S[1263], J.Add(J.Get(fs_485, N.top, ref S[1262]), (Val)((dt_483 * 3d))));
_ = J.Set(fs_485, N.bottom, ref S[1265], (J.N(J.Get(fs_485, N.top, ref S[1264])) - 1.2d));
_ = J.Set(J.Get(J.Get(fs_485, N.mesh, ref S[1269]), N.position, ref S[1270]), N.y, ref S[1271], J.Get(fs_485, N.top, ref S[1268]));
_ = J.Set(J.Tmp(out Val t160, J.Get(J.Get(fs_485, N.mesh, ref S[1272]), N.rotation, ref S[1273])), N.y, ref S[1275], (J.Yn(t160, ref S[1274]) + (dt_483 * 2d)));
return default(Val);
}
if (!J.T(J.Get(f_484, N.moved, ref S[1276]))) { _ = J.Set(f_484, N.moved, ref S[1277], true);
Val p_487 = J.GetK(FERRY_POS_231(), J.Get(f_484, N.dest, ref S[1278]));
_ = J.Set(fs_485, N.x, ref S[1280], J.X(p_487, ref S[1279]));
_ = J.Set(fs_485, N.z, ref S[1282], J.Z(p_487, ref S[1281]));
_ = J.Set(fs_485, N.top, ref S[1284], (J.Yn(p_487, ref S[1283]) + 2.4d));
_ = J.Set(fs_485, N.bottom, ref S[1286], (J.N(J.Get(fs_485, N.top, ref S[1285])) - 1.2d));
_ = J.M(J.Get(J.Get(fs_485, N.mesh, ref S[1287]), N.position, ref S[1288]), N.set, ref S[1289], J.X(fs_485, ref S[1290]), J.Get(fs_485, N.top, ref S[1291]), J.Z(fs_485, ref S[1292]));
_ = J.M(J.Get(pl_486, N.pos, ref S[1293]), N.set, ref S[1294], J.X(fs_485, ref S[1295]), J.Get(fs_485, N.top, ref S[1296]), J.Z(fs_485, ref S[1297]));
_ = J.M(J.Get(pl_486, N.lastSafe, ref S[1298]), N.copy, ref S[1299], p_487);
_ = J.Set(G_190, N.region, ref S[1301], J.Get(f_484, N.dest, ref S[1300]));
_ = M_levels.showLevel_12(G_190, M_levels.levelFor_14(J.Get(f_484, N.dest, ref S[1302])));
_ = updateCamera_204(0d, true);
_ = J.Set(f_484, N.wait, ref S[1304], (J.T(out Val t161, J.M(G_190, N.paintWorld, ref S[1303])) ? t161 : J.O(L21, true)));
}
if (J.T(J.Get(f_484, N.wait, ref S[1305]))) { if (!J.T(J.Get(J.Get(f_484, N.wait, ref S[1306]), N.done, ref S[1307]))) { _ = J.Set(f_484, N.t, ref S[1308], 0.85d);
return default(Val);
}
_ = J.Set(f_484, N.wait, ref S[1309], Val.Null);
_ = J.M(M_ui.ui_16, N.fadeTo, ref S[1310], 0d, 1.1d);
}
if ((J.N(J.Get(f_484, N.t, ref S[1312])) < 1.6d)) { _ = J.Set(fs_485, N.top, ref S[1316], Lib.Max(J.Yn(J.GetK(FERRY_POS_231(), J.Get(f_484, N.dest, ref S[1313])), ref S[1314]), (J.N(J.Get(fs_485, N.top, ref S[1315])) - (dt_483 * 3d))));
_ = J.Set(fs_485, N.bottom, ref S[1318], (J.N(J.Get(fs_485, N.top, ref S[1317])) - 1.2d));
_ = J.Set(J.Get(J.Get(fs_485, N.mesh, ref S[1322]), N.position, ref S[1323]), N.y, ref S[1324], J.Get(fs_485, N.top, ref S[1321]));
_ = J.Set(J.Tmp(out Val t163, J.Get(J.Get(fs_485, N.mesh, ref S[1325]), N.rotation, ref S[1326])), N.y, ref S[1328], (J.Yn(t163, ref S[1327]) + dt_483));
return default(Val);
}
{ _ = J.Set(G_190, N.ferry, ref S[1329], Val.Null);
_ = J.Set(fs_485, N.at, ref S[1331], J.Get(f_484, N.dest, ref S[1330]));
_ = J.Set(fs_485, N.top, ref S[1334], J.Y(J.GetK(FERRY_POS_231(), J.Get(f_484, N.dest, ref S[1332])), ref S[1333]));
_ = J.Set(fs_485, N.bottom, ref S[1336], (J.N(J.Get(fs_485, N.top, ref S[1335])) - 1.2d));
_ = J.Set(J.Get(J.Get(fs_485, N.mesh, ref S[1340]), N.position, ref S[1341]), N.y, ref S[1342], J.Get(fs_485, N.top, ref S[1339]));
_ = J.Set(J.Get(G_190, N.state, ref S[1345]), N.checkpoint, ref S[1346], J.Get(f_484, N.dest, ref S[1344]));
_ = M_audio.sfx_20((Val)("land"), 1d);
Val L_488 = M_levels.lookOf_16(J.Get(f_484, N.dest, ref S[1347]));
_ = J.M(M_ui.ui_16, N.banner, ref S[1348], (J.Eq(J.Get(f_484, N.dest, ref S[1349]), (Val)("home")) ? "home" : "you arrive at"), J.Get(L_488, N.name, ref S[1350]), J.Get(L_488, N.sub, ref S[1351]));
if ((J.Eq(J.Get(f_484, N.dest, ref S[1352]), (Val)("hush")) && !J.T(J.Get(J.Get(J.Get(G_190, N.state, ref S[1353]), N.seen, ref S[1354]), N.hush, ref S[1355])))) { _ = J.Set(J.Get(J.Get(G_190, N.state, ref S[1358]), N.seen, ref S[1359]), N.hush, ref S[1360], 1d);
_ = J.M(M_ui.ui_16, N.banner, ref S[1361], "the last isle", "Hushpeak", "Something at the top swallowed the light");
_ = J.M(M_ui.ui_16, N.objective, ref S[1362], "Climb the floating tiers to the top", 14d);
_ = J.M(M_ui.ui_16, N.hint, ref S[1363], "Water the seed pods: each one throws you up to the next tier.", 12d);
}
if ((J.Eq(J.Get(f_484, N.dest, ref S[1364]), (Val)("gale")) && !J.T(J.Get(J.Get(J.Get(G_190, N.state, ref S[1365]), N.seen, ref S[1366]), N.gale, ref S[1367])))) { _ = J.Set(J.Get(J.Get(G_190, N.state, ref S[1370]), N.seen, ref S[1371]), N.gale, ref S[1372], 1d);
_ = J.M(M_ui.ui_16, N.banner, ref S[1373], "a windswept isle", "Galecrest", "Its bells hang silent in the sky");
_ = J.M(M_ui.ui_16, N.objective, ref S[1374], J.Get(J.Get(ISLE_191, N.gale, ref S[1375]), N.goal, ref S[1376]), 12d);
}
if ((J.Eq(J.Get(f_484, N.dest, ref S[1377]), (Val)("dusk")) && !J.T(J.Get(J.Get(J.Get(G_190, N.state, ref S[1378]), N.seen, ref S[1379]), N.dusk, ref S[1380])))) { _ = J.Set(J.Get(J.Get(G_190, N.state, ref S[1383]), N.seen, ref S[1384]), N.dusk, ref S[1385], 1d);
_ = J.M(M_ui.ui_16, N.banner, ref S[1386], "the deep dark", "Duskmoor", "Something small is lost out there");
_ = J.M(M_ui.ui_16, N.objective, ref S[1387], J.Get(J.Get(ISLE_191, N.dusk, ref S[1388]), N.goal, ref S[1389]), 12d);
}
if ((J.Eq(J.Get(f_484, N.dest, ref S[1390]), (Val)("mist")) && !J.T(J.Get(J.Get(J.Get(G_190, N.state, ref S[1391]), N.seen, ref S[1392]), N.mist, ref S[1393])))) { _ = J.Set(J.Get(J.Get(G_190, N.state, ref S[1396]), N.seen, ref S[1397]), N.mist, ref S[1398], 1d);
_ = J.M(M_ui.ui_16, N.banner, ref S[1399], "a silent isle", "Mistmere", "Its lake is dry and its springs are still");
_ = J.M(M_ui.ui_16, N.objective, ref S[1400], "Something blue is glowing up the path", 12d);
}
_ = save_198();
}
return default(Val);
}
public static Val cycleSlot_236(double which_489) { Val s_490 = J.Get(G_190, N.state, ref S[1401]);
if ((J.Len(J.Get(s_490, N.wisps, ref S[1403])) < 3d)) { if ((J.Len(J.Get(s_490, N.wisps, ref S[1404])) == 2d)) { { Val t170 = J.A(J.Get(s_490, N.slot2, ref S[1405]), J.Get(s_490, N.slot1, ref S[1406]));
J.Set(s_490, N.slot1, ref S[1407], J.At(t170, 0d));
J.Set(s_490, N.slot2, ref S[1408], J.At(t170, 1d));
}
_ = M_audio.sfx_20((Val)("ui"), 1d);
}
return default(Val);
}
Val other_491 = ((which_489 == 1d) ? J.Get(s_490, N.slot2, ref S[1409]) : J.Get(s_490, N.slot1, ref S[1410]));
Val cur_492 = ((which_489 == 1d) ? J.Get(s_490, N.slot1, ref S[1411]) : J.Get(s_490, N.slot2, ref S[1412]));
double i_493 = J.N(J.M(J.Get(s_490, N.wisps, ref S[1413]), N.indexOf, ref S[1414], cur_492));
{ double n_494 = 0d;
for (; (n_494 < 4d); n_494++) { { _ = (i_493 = ((i_493 + 1d) % J.Len(J.Get(s_490, N.wisps, ref S[1415]))));
if (!J.Eq(J.At(J.Get(s_490, N.wisps, ref S[1416]), i_493), other_491)) { break;
}
} } }
if ((which_489 == 1d)) { _ = J.Set(s_490, N.slot1, ref S[1418], J.At(J.Get(s_490, N.wisps, ref S[1417]), i_493));
} else { _ = J.Set(s_490, N.slot2, ref S[1420], J.At(J.Get(s_490, N.wisps, ref S[1419]), i_493));
}
_ = M_audio.sfx_20((Val)("ui"), 1d);
_ = J.Set(J.GetK(J.Get(G_190, N.wisps, ref S[1423]), J.At(J.Get(s_490, N.wisps, ref S[1424]), i_493)), N.pulse, ref S[1425], 1d);
return default(Val);
}
public static Val blendLook_248(double dt_496) { Val lk_497 = M_levels.lookOf_16(J.Get(G_190, N.level, ref S[1426]));
double r_498 = (palInit_246 ? Lib.Min(1d, (dt_496 * 0.9d)) : 1d);
_ = (palInit_246 = true);
{ Arr t172 = J.It(PKEYS_239); for (int it172 = 0; it172 < t172.n; it172++) { Val k_501 = t172.a[it172];
{ { double i_502 = 0d;
for (; (i_502 < 2d); i_502++) { { _ = J.M(J.At(J.GetK(PAL_240, k_501), i_502), N.lerp, ref S[1427], J.M(cB_238, N.set, ref S[1428], J.At(J.GetK(lk_497, k_501), i_502)), r_498);
} } }
} } }
_ = (fogK_247 += ((J.Gn(lk_497, N.fogK, ref S[1429]) - fogK_247) * r_498));
_ = M_audio.setMusic_27(J.Get(lk_497, N.music, ref S[1430]));
_ = J.M(J.Get(M_shaders.SKY_27, N.asleepTop, ref S[1431]), N.copy, ref S[1432], J.At(J.Get(PAL_240, N.top, ref S[1433]), 0d));
_ = J.M(J.Get(M_shaders.SKY_27, N.awakeTop, ref S[1434]), N.copy, ref S[1435], J.At(J.Get(PAL_240, N.top, ref S[1436]), 1d));
_ = J.M(J.Get(M_shaders.SKY_27, N.asleepHor, ref S[1437]), N.copy, ref S[1438], J.At(J.Get(PAL_240, N.hor, ref S[1439]), 0d));
_ = J.M(J.Get(M_shaders.SKY_27, N.awakeHor, ref S[1440]), N.copy, ref S[1441], J.At(J.Get(PAL_240, N.hor, ref S[1442]), 1d));
_ = J.M(J.Get(J.Get(SEA_241, N.aCol, ref S[1443]), N.value, ref S[1444]), N.copy, ref S[1445], J.At(J.Get(PAL_240, N.sea, ref S[1446]), 0d));
_ = J.M(J.Get(J.Get(SEA_241, N.bCol, ref S[1447]), N.value, ref S[1448]), N.copy, ref S[1449], J.At(J.Get(PAL_240, N.sea, ref S[1450]), 1d));
Val a_499 = J.At(J.Get(PAL_240, N.sea, ref S[1451]), 0d);
Val b_500 = J.At(J.Get(PAL_240, N.sea, ref S[1452]), 1d);
_ = J.M(J.Get(J.Get(SEA_241, N.aSh, ref S[1453]), N.value, ref S[1454]), N.setRGB, ref S[1455], (J.Gn(a_499, N.r, ref S[1456]) * J.N(J.At(shRA_244, 0d))), (J.N(J.Get(a_499, N.g, ref S[1457])) * J.N(J.At(shRA_244, 1d))), (J.N(J.Get(a_499, N.b, ref S[1458])) * J.N(J.At(shRA_244, 2d))));
_ = J.M(J.Get(J.Get(SEA_241, N.bSh, ref S[1459]), N.value, ref S[1460]), N.setRGB, ref S[1461], (J.Gn(b_500, N.r, ref S[1462]) * J.N(J.At(shRB_245, 0d))), (J.N(J.Get(b_500, N.g, ref S[1463])) * J.N(J.At(shRB_245, 1d))), (J.N(J.Get(b_500, N.b, ref S[1464])) * J.N(J.At(shRB_245, 2d))));
return default(Val);
}
public static Val updateWeather_254(double dt_503) { if (((!J.Eq(J.Get(G_190, N.mode, ref S[1465]), (Val)("play")) || J.T(J.Get(G_190, N.ferry, ref S[1466]))) || J.T(J.Get(J.Get(G_190, N.voyage, ref S[1467]), N.travel, ref S[1468])))) { return default(Val);
}
Val lk_504 = M_levels.lookOf_16(J.Get(G_190, N.level, ref S[1469]));
double k_505 = J.Gn(G_190, N.warm, ref S[1470]);
Val p_506 = J.Get(J.Get(G_190, N.player, ref S[1471]), N.pos, ref S[1472]);
double R_507(double a_509) => (((Lib.Random() * 2d) - 1d) * a_509);
Val per_508 = (J.T(out Val t173, J.GetK(J.O(L31, (26d * (1d - ((0.5d * J.Len(J.M((J.T(out Val t174, (J.NN(out Val t175, J.Get(J.Get(G_190, N.state, ref S[1473]), N.cinder, ref S[1474])) ? J.Get(t175, N.vents, ref S[1475]) : default(Val))) ? t174 : J.A()), N.filter, ref S[1476], Lib.g_Boolean))) / 3d))), 16d, (110d * (1d - (0.75d * k_505))), 34d, 10d, (40d * (1d - k_505)), 12d, 20d, 18d, ((40d * (1d - (0.6d * k_505))) * (J.T((J.NN(out Val t176, J.Get(G_190, N.rime, ref S[1477])) ? J.Get(t176, N.gusting, ref S[1478]) : default(Val))) ? 3d : 1d))), J.Get(lk_504, N.weather, ref S[1479]))) ? t173 : (Val)(0d));
_ = (wxAcc_252 += ((J.N(per_508) * J.N(J.Get(WX_249, N.rate, ref S[1480]))) * dt_503));
{ for (; (wxAcc_252 >= 1d); wxAcc_252--) { { { Val t177 = J.Get(lk_504, N.weather, ref S[1481]);
if (J.Eq(t177, (Val)("embers"))) goto Lt177_0;
if (J.Eq(t177, (Val)("rain"))) goto Lt177_1;
if (J.Eq(t177, (Val)("wind"))) goto Lt177_2;
if (J.Eq(t177, (Val)("fireflies"))) goto Lt177_3;
if (J.Eq(t177, (Val)("storm"))) goto Lt177_4;
if (J.Eq(t177, (Val)("spray"))) goto Lt177_5;
if (J.Eq(t177, (Val)("leaves"))) goto Lt177_6;
if (J.Eq(t177, (Val)("pollen"))) goto Lt177_7;
if (J.Eq(t177, (Val)("snow"))) goto Lt177_8;
if (J.Eq(t177, (Val)("ash"))) goto Lt177_9;
goto Lt177;
Lt177_0: ;
if ((k_505 < 0.5d)) { _ = M_fx.spawn_19(J.M(wp_251, N.set, ref S[1482], (J.Xn(p_506, ref S[1483]) + R_507(18d)), ((J.Yn(p_506, ref S[1484]) - 1d) + (Lib.Random() * 6d)), (J.Zn(p_506, ref S[1485]) + R_507(18d))), J.M(wv_250, N.set, ref S[1486], R_507(0.6d), (0.9d + (Lib.Random() * 0.8d)), R_507(0.6d)), J.O(L32, 16747066d, 3.2d, 0.22d, 0.1d));
} else { _ = M_fx.spawn_19(J.M(wp_251, N.set, ref S[1487], (J.Xn(p_506, ref S[1488]) + R_507(18d)), ((J.Yn(p_506, ref S[1489]) + 6d) + (Lib.Random() * 6d)), (J.Zn(p_506, ref S[1490]) + R_507(18d))), J.M(wv_250, N.set, ref S[1491], (0.8d + R_507(0.5d)), (-1.1d), R_507(0.5d)), J.O(L32, ((Lib.Random() < 0.5d) ? 14712876d : 15905856d), 5d, 0.32d, 0.05d));
}
goto Lt177;
Lt177_1: ;
_ = M_fx.spawn_19(J.M(wp_251, N.set, ref S[1492], (J.Xn(p_506, ref S[1493]) + R_507(16d)), ((J.Yn(p_506, ref S[1494]) + 12d) + (Lib.Random() * 4d)), (J.Zn(p_506, ref S[1495]) + R_507(16d))), J.M(wv_250, N.set, ref S[1496], 1.2d, (-24d), 0.4d), J.O(L32, 10334918d, 0.8d, 0.11d, 0d));
goto Lt177;
Lt177_2: ;
_ = M_fx.spawn_19(J.M(wp_251, N.set, ref S[1497], ((J.Xn(p_506, ref S[1498]) - 16d) + R_507(4d)), (J.Yn(p_506, ref S[1499]) + (Lib.Random() * 9d)), (J.Zn(p_506, ref S[1500]) + R_507(18d))), J.M(wv_250, N.set, ref S[1501], (17d + R_507(3d)), 0.4d, 2.5d), J.O(L32, 15660799d, 1.8d, 0.13d, 0d));
goto Lt177;
Lt177_3: ;
_ = M_fx.spawn_19(J.M(wp_251, N.set, ref S[1502], (J.Xn(p_506, ref S[1503]) + R_507(14d)), ((J.Yn(p_506, ref S[1504]) + 0.3d) + (Lib.Random() * 3.5d)), (J.Zn(p_506, ref S[1505]) + R_507(14d))), J.M(wv_250, N.set, ref S[1506], R_507(0.5d), R_507(0.3d), R_507(0.5d)), J.O(L32, ((k_505 > 0.5d) ? 16754904d : 13959018d), 4.5d, 0.28d, 0d));
goto Lt177;
Lt177_4: ;
_ = M_fx.spawn_19(J.M(wp_251, N.set, ref S[1507], ((J.Xn(p_506, ref S[1508]) - 14d) + R_507(4d)), (J.Yn(p_506, ref S[1509]) + (Lib.Random() * 10d)), (J.Zn(p_506, ref S[1510]) + R_507(16d))), J.M(wv_250, N.set, ref S[1511], (12d + R_507(3d)), (-3d), 1.5d), J.O(L32, 12102872d, 1.6d, 0.12d, 0d));
goto Lt177;
Lt177_5: ;
_ = M_fx.spawn_19(J.M(wp_251, N.set, ref S[1512], (J.Xn(p_506, ref S[1513]) + R_507(18d)), ((J.Yn(p_506, ref S[1514]) - 0.5d) + (Lib.Random() * 3d)), (J.Zn(p_506, ref S[1515]) + R_507(18d))), J.M(wv_250, N.set, ref S[1516], (1.2d + R_507(0.4d)), (0.3d + R_507(0.2d)), (0.4d + R_507(0.3d))), J.O(L32, ((k_505 > 0.5d) ? 16773832d : 14677247d), 3d, 0.18d, 0.05d));
goto Lt177;
Lt177_6: ;
_ = M_fx.spawn_19(J.M(wp_251, N.set, ref S[1517], ((J.Xn(p_506, ref S[1518]) + R_507(18d)) - 6d), ((J.Yn(p_506, ref S[1519]) + 5d) + (Lib.Random() * 7d)), (J.Zn(p_506, ref S[1520]) + R_507(18d))), J.M(wv_250, N.set, ref S[1521], (2.2d + R_507(0.8d)), ((-1.3d) - (Lib.Random() * 0.4d)), (0.6d + R_507(0.6d))), J.O(L32, J.At(J.A(14711338d, 14196784d, 13126186d, 11557416d), Math.Floor((Lib.Random() * 4d))), 5d, 0.28d, 0.04d));
goto Lt177;
Lt177_7: ;
_ = M_fx.spawn_19(J.M(wp_251, N.set, ref S[1522], (J.Xn(p_506, ref S[1523]) + R_507(16d)), (J.Yn(p_506, ref S[1524]) + (Lib.Random() * 6d)), (J.Zn(p_506, ref S[1525]) + R_507(16d))), J.M(wv_250, N.set, ref S[1526], R_507(0.4d), (0.15d + R_507(0.2d)), R_507(0.4d)), J.O(L32, ((k_505 > 0.5d) ? 16769674d : 14209184d), 6d, 0.2d, 0.05d));
goto Lt177;
Lt177_8: ;
{ Val gst_510 = (J.NN(out Val t178, J.Get(G_190, N.rime, ref S[1527])) ? J.Get(t178, N.gusting, ref S[1528]) : default(Val));
_ = M_fx.spawn_19(J.M(wp_251, N.set, ref S[1529], (J.Xn(p_506, ref S[1530]) + R_507(18d)), ((J.Yn(p_506, ref S[1531]) + 2d) + (Lib.Random() * 9d)), ((J.Zn(p_506, ref S[1532]) + R_507(18d)) - (J.T(gst_510) ? 10d : 0d))), J.M(wv_250, N.set, ref S[1533], (0.4d + R_507(0.3d)), (J.T(gst_510) ? (-2d) : ((-1.4d) - (Lib.Random() * 0.4d))), (J.T(gst_510) ? (15d + R_507(3d)) : R_507(0.3d))), J.O(L32, (((k_505 > 0.5d) && (Lib.Random() < 0.3d)) ? 13172712d : 16054527d), (J.T(gst_510) ? 2d : 7d), (J.T(gst_510) ? 0.18d : 0.26d), 0.02d));
goto Lt177;
}
Lt177_9: ;
if ((k_505 < 0.5d)) { _ = M_fx.spawn_19(J.M(wp_251, N.set, ref S[1534], (J.Xn(p_506, ref S[1535]) + R_507(18d)), ((J.Yn(p_506, ref S[1536]) + 4d) + (Lib.Random() * 8d)), (J.Zn(p_506, ref S[1537]) + R_507(18d))), J.M(wv_250, N.set, ref S[1538], (0.6d + R_507(0.4d)), ((-0.7d) - (Lib.Random() * 0.5d)), R_507(0.4d)), J.O(L32, ((Lib.Random() < 0.8d) ? 8023664d : 16747066d), 6d, 0.24d, 0.05d));
} else { _ = M_fx.spawn_19(J.M(wp_251, N.set, ref S[1539], (J.Xn(p_506, ref S[1540]) + R_507(16d)), ((J.Yn(p_506, ref S[1541]) - 0.5d) + (Lib.Random() * 3d)), (J.Zn(p_506, ref S[1542]) + R_507(16d))), J.M(wv_250, N.set, ref S[1543], R_507(0.3d), (0.5d + (Lib.Random() * 0.5d)), R_507(0.3d)), J.O(L32, ((Lib.Random() < 0.5d) ? 13150463d : 16763024d), 4d, 0.2d, 0.1d));
}
goto Lt177;
Lt177: ; }
} } }
if (((J.Eq(J.Get(lk_504, N.weather, ref S[1544]), (Val)("storm")) && (k_505 < 0.5d)) && ((boltT_253 = (boltT_253 - dt_503)) <= 0d))) { _ = (boltT_253 = (7d + (Lib.Random() * 9d)));
_ = J.M(M_ui.ui_16, N.flash, ref S[1545], 0.22d, "#dfe2ff");
_ = M_audio.sfx_20((Val)("thunder"), 0.8d);
}
return default(Val);
}
public static Val updateLook_255(double dt_511) { Val pl_513 = default(Val);
_ = blendLook_248(dt_511);
_ = updateWeather_254(dt_511);
Val s_512 = J.Get(G_190, N.state, ref S[1546]);
pl_513 = J.Get(G_190, N.player, ref S[1547]);
Val L_514 = J.Get(J.Get(M_shaders.U_3, N.uLit, ref S[1548]), N.value, ref S[1549]);
double bubble_515 = (J.N(J.Add(J.At(J.A(0d, 7d, 8.5d, 10d, 11d), J.Len(J.Get(s_512, N.wisps, ref S[1550]))), (Val)(((J.T(J.Get(J.Get(s_512, N.up, ref S[1551]), N.light, ref S[1552])) && J.T(J.Len(J.Get(s_512, N.wisps, ref S[1553])))) ? 3.5d : 0d)))) * (J.T((J.NN(out Val t179, J.Get(G_190, N.charms, ref S[1554])) ? J.M(t179, N.on, ref S[1555], "fleece") : default(Val))) ? 1.6d : 1d));
{ Arr t180 = J.Walk(J.Get(G_190, N.lampsOf, ref S[1556])); for (int it180 = 0; it180 < t180.n; it180++) { string id_523 = J.S(t180.a[it180]);
{ { Arr t181 = J.It(J.GetK(J.Get(G_190, N.lampsOf, ref S[1557]), id_523)); for (int it181 = 0; it181 < t181.n; it181++) { Val b_524 = t181.a[it181];
{ _ = J.Set(J.Get(b_524, N.beacon, ref S[1560]), N.visible, ref S[1561], !J.T(J.GetK(s_512, J.Get(J.GetK(ISLE_191, id_523), N.flag, ref S[1559]))));
} } }
} } }
_ = J.Set(G_190, N.bubble, ref S[1565], J.Add((J.NN(out Val t183, J.Get(G_190, N.bubble, ref S[1562])) ? t183 : (Val)(0d)), (Val)((((bubble_515 * (1d - (0.55d * J.N(J.Get(G_190, N.dark, ref S[1563]))))) - J.N((J.NN(out Val t184, J.Get(G_190, N.bubble, ref S[1564])) ? t184 : (Val)(0d)))) * Lib.Min(1d, (dt_511 * 1.5d))))));
_ = J.M(J.At(L_514, 0d), N.set, ref S[1566], J.X(J.Get(pl_513, N.pos, ref S[1567]), ref S[1568]), (J.Yn(J.Get(pl_513, N.pos, ref S[1569]), ref S[1570]) + 1d), J.Z(J.Get(pl_513, N.pos, ref S[1571]), ref S[1572]), Lib.Max(J.N(J.Get(G_190, N.bubble, ref S[1573])), (J.T(J.Get(J.Get(G_190, N.glim, ref S[1574]), N.n, ref S[1575])) ? (J.Gn(J.Get(G_190, N.glim, ref S[1576]), N.r, ref S[1577]) * 1.15d) : 0d)));
{ double d2_525(Val b_528) => (Math.Pow((J.Xn(J.Get(b_528, N.pos, ref S[1578]), ref S[1579]) - J.Xn(J.Get(pl_513, N.pos, ref S[1580]), ref S[1581])), 2d) + Math.Pow((J.Zn(J.Get(b_528, N.pos, ref S[1582]), ref S[1583]) - J.Zn(J.Get(pl_513, N.pos, ref S[1584]), ref S[1585])), 2d));
Val near_526 = J.M(J.M(J.Get(G_190, N.allLamps, ref S[1586]), N.filter, ref S[1587], J.F1((_165, b_529) => J.Get(b_529, N.lit, ref S[1588]))), N.sort, ref S[1589], J.F2((_166, a_530, b_531) => (Val)((d2_525(a_530) - d2_525(b_531)))));
{ double i_532 = 0d;
for (; (i_532 < 4d); i_532++) { { Val b_533 = J.At(near_526, i_532);
if (J.T(b_533)) { _ = J.M(J.At(L_514, (1d + i_532)), N.set, ref S[1590], J.X(J.Get(b_533, N.pos, ref S[1591]), ref S[1592]), (J.Yn(J.Get(b_533, N.pos, ref S[1593]), ref S[1594]) + 2d), J.Z(J.Get(b_533, N.pos, ref S[1595]), ref S[1596]), (J.T(J.Get(b_533, N.arena, ref S[1597])) ? (Val)((J.N(J.Get(b_533, N.radius, ref S[1598])) * 0.6d)) : J.Get(b_533, N.radius, ref S[1599])));
} else { _ = J.Set(J.At(L_514, (1d + i_532)), N.w, ref S[1600], 0d);
}
} } }
Val awake_527 = J.M(J.M(J.M(G_190, N.hearts, ref S[1601]), N.filter, ref S[1602], J.F1((_167, h_534) => (Val)((J.N(J.Get(h_534, N.wave, ref S[1604])) > 0d)))), N.sort, ref S[1605], J.F2((_168, a_535, b_536) => (Val)((d2_525(a_535) - d2_525(b_536)))));
{ double i_537 = 0d;
for (; (i_537 < 3d); i_537++) { { Val h_538 = J.At(awake_527, i_537);
if (J.T(h_538)) { _ = J.M(J.At(L_514, (7d + i_537)), N.set, ref S[1606], J.X(J.Get(h_538, N.pos, ref S[1607]), ref S[1608]), J.Y(J.Get(h_538, N.pos, ref S[1609]), ref S[1610]), J.Z(J.Get(h_538, N.pos, ref S[1611]), ref S[1612]), J.Get(h_538, N.wave, ref S[1613]));
} else { _ = J.Set(J.At(L_514, (7d + i_537)), N.w, ref S[1614], 0d);
}
} } }
}
if (J.T(J.Get(s_512, N.lighthouse, ref S[1615]))) { _ = J.Set(G_190, N.lhGrow, ref S[1617], Lib.Min(1d, ((J.NN(out Val t187, J.Get(G_190, N.lhGrow, ref S[1616])) ? J.N(t187) : 1d) + (dt_511 * 0.3d))));
Val lp_539 = J.Get(J.Get(M_world.world_161, N.lighthouse, ref S[1618]), N.position, ref S[1619]);
_ = J.M(J.At(L_514, 5d), N.set, ref S[1620], J.X(lp_539, ref S[1621]), J.Y(lp_539, ref S[1622]), J.Z(lp_539, ref S[1623]), (34d * J.Gn(G_190, N.lhGrow, ref S[1624])));
}
Val w_516 = J.At(J.Get(J.Get(G_190, N.spells, ref S[1625]), N.whirls, ref S[1626]), 0d);
if (J.T(w_516)) { _ = J.M(J.At(L_514, 6d), N.set, ref S[1627], J.X(J.Get(w_516, N.pos, ref S[1628]), ref S[1629]), (J.Yn(J.Get(w_516, N.pos, ref S[1630]), ref S[1631]) + 3d), J.Z(J.Get(w_516, N.pos, ref S[1632]), ref S[1633]), (9d * Lib.Min(1d, J.Gn(w_516, N.life, ref S[1634]))));
} else { _ = J.Set(J.At(L_514, 6d), N.w, ref S[1635], 0d);
}
Val hd_517 = J.Get(J.Get(G_190, N.hush, ref S[1636]), N.dead, ref S[1637]);
_ = J.Set(J.Get(J.Get(G_190, N.heart3, ref S[1640]), N.crystal, ref S[1641]), N.visible, ref S[1642], hd_517);
_ = J.Set(J.Get(J.Get(G_190, N.heart3, ref S[1645]), N.glow, ref S[1646]), N.visible, ref S[1647], hd_517);
{ Arr t191 = J.It(J.Get(J.Get(G_190, N.heart3, ref S[1648]), N.shards, ref S[1649])); for (int it191 = 0; it191 < t191.n; it191++) { Val sh_540 = t191.a[it191];
{ _ = J.Set(sh_540, N.visible, ref S[1650], hd_517);
} } }
if ((((J.Gn(G_190, N.dawnT, ref S[1652]) > 0d) && (J.Set(G_190, N.dawnT, ref S[1656], (J.Gn(G_190, N.dawnT, ref S[1655]) - dt_511)) <= 0d)) && !J.T(J.Get(s_512, N.heart3, ref S[1657])))) { _ = wakeHeart_222("hush");
}
double sm_518(double a_541, Val b_542, double x_543) { double t_544 = Lib.Min(1d, Lib.Max(0d, ((x_543 - a_541) / (J.N(b_542) - a_541))));
return ((t_544 * t_544) * (3d - (2d * t_544)));
}
Val cover_519 = J.F1((_170, h_545) => (Val)(((J.N(J.Get(h_545, N.wave, ref S[1659])) > 1d) ? (1d - sm_518((J.N(J.Get(h_545, N.wave, ref S[1660])) - 14d), J.Add(J.Get(h_545, N.wave, ref S[1661]), (Val)(22d)), Lib.Hypot((J.Xn(J.Get(pl_513, N.pos, ref S[1662]), ref S[1663]) - J.Xn(J.Get(h_545, N.pos, ref S[1664]), ref S[1665])), (J.Zn(J.Get(pl_513, N.pos, ref S[1666]), ref S[1667]) - J.Zn(J.Get(h_545, N.pos, ref S[1668]), ref S[1669]))))) : 0d)));
Val want_520 = Lib.Math_maxN(J.A0().AddAll(J.M(J.M(G_190, N.hearts, ref S[1670]), N.map, ref S[1671], cover_519)).Add(J.Get(J.Get(M_shaders.U_3, N.uGlobal, ref S[1672]), N.value, ref S[1673])));
if (J.T(J.Get(s_512, N.lighthouse, ref S[1674]))) { _ = (want_520 = (Val)(Lib.Max(J.N(want_520), (0.7d * (1d - sm_518(22d, (Val)(48d), Lib.Hypot((J.Xn(J.Get(pl_513, N.pos, ref S[1675]), ref S[1676]) - J.Xn(J.Get(J.Get(M_world.world_161, N.lighthouse, ref S[1677]), N.position, ref S[1678]), ref S[1679])), (J.Zn(J.Get(pl_513, N.pos, ref S[1680]), ref S[1681]) - J.Zn(J.Get(J.Get(M_world.world_161, N.lighthouse, ref S[1682]), N.position, ref S[1683]), ref S[1684])))))))));
}
_ = J.Set(G_190, N.warm, ref S[1687], (J.Gn(G_190, N.warm, ref S[1685]) + ((J.N(want_520) - J.Gn(G_190, N.warm, ref S[1686])) * Lib.Min(1d, (dt_511 * 1.3d)))));
double k_521 = J.Gn(G_190, N.warm, ref S[1688]);
_ = J.Set(skyWarm_179, N.value, ref S[1689], k_521);
_ = M_audio.setAwake_12(((k_521 > 0.5d) ? 1d : 0d));
if ((((J.T(J.At(J.Get(s_512, N.springs, ref S[1690]), 0d)) && J.T(J.At(J.Get(s_512, N.springs, ref S[1691]), 1d))) && J.T(J.At(J.Get(s_512, N.springs, ref S[1692]), 2d))) && J.Lt(J.Get(M_world.LAKE_85, N.level, ref S[1695]), J.Get(M_world.LAKE_85, N.full, ref S[1696])))) { _ = J.Set(M_world.LAKE_85, N.level, ref S[1699], Lib.Min(J.N(J.Get(M_world.LAKE_85, N.full, ref S[1697])), J.N(J.Add(J.Get(M_world.LAKE_85, N.level, ref S[1698]), (Val)((dt_511 * 1.3d))))));
}
_ = J.Set(M_world.world_161, N.beamLock, ref S[1703], (J.T(out Val t192, (J.T(out Val t193, J.Get(s_512, N.heart, ref S[1700])) ? J.Get(s_512, N.lighthouse, ref S[1701]) : t193)) ? (Val)(!J.T(J.Get(s_512, N.heart2, ref S[1702]))) : t192));
_ = J.Set(G_190, N.dark, ref S[1710], J.Add(J.Get(G_190, N.dark, ref S[1704]), (Val)((((((J.Eq(J.Get(G_190, N.region, ref S[1705]), (Val)("dusk")) && !J.T(J.Get(s_512, N.heart5, ref S[1706]))) || J.T(J.Get(J.Get(G_190, N.hush, ref S[1707]), N.night, ref S[1708]))) ? 1d : 0d) - J.N(J.Get(G_190, N.dark, ref S[1709]))) * Lib.Min(1d, (dt_511 * 0.9d))))));
Val dk_522 = J.Get(G_190, N.dark, ref S[1711]);
_ = J.Set(skyDim_180, N.value, ref S[1712], (1d - (0.82d * J.N(dk_522))));
_ = J.M(J.M(J.Get(J.Get(scene_171, N.fog, ref S[1713]), N.color, ref S[1714]), N.copy, ref S[1715], J.At(J.Get(PAL_240, N.fog, ref S[1716]), 0d)), N.lerp, ref S[1717], J.At(J.Get(PAL_240, N.fog, ref S[1718]), 1d), k_521);
_ = J.M(J.Get(J.Get(scene_171, N.fog, ref S[1719]), N.color, ref S[1720]), N.lerp, ref S[1721], J.M(cB_238, N.set, ref S[1722], 724246d), dk_522);
_ = J.Set(J.Get(scene_171, N.fog, ref S[1724]), N.near, ref S[1725], ((((60d + (k_521 * 50d)) * fogK_247) * (1d - J.N(dk_522))) + (7d * J.N(dk_522))));
_ = J.Set(J.Get(scene_171, N.fog, ref S[1727]), N.far, ref S[1728], ((((430d + (k_521 * 170d)) * Lib.Min(1.2d, fogK_247)) * (1d - J.N(dk_522))) + (52d * J.N(dk_522))));
_ = J.M(J.M(J.Get(hemi_174, N.color, ref S[1729]), N.copy, ref S[1730], J.At(J.Get(PAL_240, N.hemi, ref S[1731]), 0d)), N.lerp, ref S[1732], J.At(J.Get(PAL_240, N.hemi, ref S[1733]), 1d), k_521);
_ = J.M(J.M(J.Get(hemi_174, N.groundColor, ref S[1734]), N.set, ref S[1735], 3817301d), N.lerp, ref S[1736], J.M(cB_238, N.set, ref S[1737], 9071176d), k_521);
_ = J.Set(hemi_174, N.intensity, ref S[1738], ((2.6d - (k_521 * 0.5d)) * (1d - (0.7d * J.N(dk_522)))));
_ = J.Set(J.Get(M_shaders.U_3, N.uLight, ref S[1740]), N.value, ref S[1741], ((0.86d + (k_521 * 0.04d)) * (1d - (0.6d * J.N(dk_522)))));
_ = J.M(J.M(J.Get(sun_175, N.color, ref S[1742]), N.copy, ref S[1743], J.At(J.Get(PAL_240, N.sun, ref S[1744]), 0d)), N.lerp, ref S[1745], J.At(J.Get(PAL_240, N.sun, ref S[1746]), 1d), k_521);
_ = J.Set(sun_175, N.intensity, ref S[1747], ((3d + (k_521 * 1.3d)) * (1d - (0.8d * J.N(dk_522)))));
{ Arr t197 = J.It(J.Get(G_190, N.mills, ref S[1748])); for (int it197 = 0; it197 < t197.n; it197++) { Val m_546 = t197.a[it197];
{ if ((J.N(J.Get(m_546, N.spin, ref S[1750])) > 0.05d)) { _ = J.Set(m_546, N.spin, ref S[1752], (J.N(J.Get(m_546, N.spin, ref S[1751])) * Lib.Max(0d, (1d - (dt_511 * 0.11d)))));
{ Arr t198 = J.It(J.Get(m_546, N.blades, ref S[1753])); for (int it198 = 0; it198 < t198.n; it198++) { Val b_547 = t198.a[it198];
{ _ = J.Set(J.Tmp(out Val t199, J.Get(b_547, N.rotation, ref S[1754])), N.z, ref S[1757], (J.Zn(t199, ref S[1755]) + (J.N(J.Get(m_546, N.spin, ref S[1756])) * dt_511)));
} } }
}
} } }
{ double tx_548 = (84d / J.N(SH_178));
Val r_549 = J.M(J.M(shR_176, N.set, ref S[1758], J.Z(sunDir_173, ref S[1759]), 0d, (-J.Xn(sunDir_173, ref S[1760]))), N.normalize, ref S[1761]);
Val u_550 = J.M(shU_177, N.crossVectors, ref S[1762], sunDir_173, r_549);
Val c_551 = J.M(J.Get(J.Get(sun_175, N.target, ref S[1763]), N.position, ref S[1764]), N.copy, ref S[1765], J.Get(pl_513, N.pos, ref S[1766]));
double a_552 = J.N(J.M(c_551, N.dot, ref S[1767], r_549));
double b_553 = J.N(J.M(c_551, N.dot, ref S[1768], u_550));
_ = J.M(J.M(c_551, N.addScaledVector, ref S[1769], r_549, ((Lib.Round((a_552 / tx_548)) * tx_548) - a_552)), N.addScaledVector, ref S[1770], u_550, ((Lib.Round((b_553 / tx_548)) * tx_548) - b_553));
_ = J.M(J.M(J.Get(sun_175, N.position, ref S[1771]), N.copy, ref S[1772], c_551), N.addScaledVector, ref S[1773], sunDir_173, 90d);
}
if ((J.T(J.Get(M_world.world_161, N.windmill, ref S[1774])) && (J.Gn(G_190, N.millSpin, ref S[1776]) > 0.05d))) { _ = J.Set(G_190, N.millSpin, ref S[1778], (J.Gn(G_190, N.millSpin, ref S[1777]) * Lib.Max(0d, (1d - (dt_511 * 0.25d)))));
{ Arr t200 = J.It(J.Get(J.Get(J.Get(M_world.world_161, N.windmill, ref S[1779]), N.userData, ref S[1780]), N.blades, ref S[1781])); for (int it200 = 0; it200 < t200.n; it200++) { Val b_554 = t200.a[it200];
{ _ = J.Set(J.Tmp(out Val t201, J.Get(b_554, N.rotation, ref S[1782])), N.z, ref S[1785], (J.Zn(t201, ref S[1783]) + (J.Gn(G_190, N.millSpin, ref S[1784]) * dt_511)));
} } }
}
return default(Val);
}
public static Val update_256(double dt_555) { if ((J.Gn(G_190, N.stopT, ref S[1787]) > 0d)) { _ = J.Set(G_190, N.stopT, ref S[1789], (J.Gn(G_190, N.stopT, ref S[1788]) - dt_555));
_ = (dt_555 = (dt_555 * 0.08d));
} else if ((J.Gn(G_190, N.slowT, ref S[1791]) > 0d)) { _ = J.Set(G_190, N.slowT, ref S[1793], (J.Gn(G_190, N.slowT, ref S[1792]) - dt_555));
_ = (dt_555 = (dt_555 * 0.35d));
}

_ = J.Set(G_190, N.gloomRest, ref S[1795], Lib.Max(0d, (J.Gn(G_190, N.gloomRest, ref S[1794]) - dt_555)));
if (J.T((J.NN(out Val t202, J.Get(G_190, N.gloomTurn, ref S[1796])) ? J.Get(t202, N.dead, ref S[1797]) : default(Val)))) { _ = J.Set(G_190, N.gloomTurn, ref S[1798], Val.Null);
}
_ = J.Set(G_190, N.time, ref S[1800], J.Add(J.Get(G_190, N.time, ref S[1799]), (Val)(dt_555)));
_ = J.Set(J.Get(M_shaders.U_3, N.uTime, ref S[1803]), N.value, ref S[1804], J.Get(G_190, N.time, ref S[1802]));
if ((J.Eq(J.Get(G_190, N.mode, ref S[1805]), (Val)("play")) && !J.T(J.Get(J.Get(M_ui.ui_16, N.pause, ref S[1806]), N.open, ref S[1807])))) { _ = J.Set(J.Get(G_190, N.state, ref S[1811]), N.playSecs, ref S[1812], ((J.T(out double t205, J.Gn(J.Get(G_190, N.state, ref S[1809]), N.playSecs, ref S[1810])) ? t205 : 0d) + dt_555));
}
Val pl_556 = J.Get(G_190, N.player, ref S[1813]);
Val s_557 = J.Get(G_190, N.state, ref S[1814]);
if (J.Eq(J.Get(G_190, N.mode, ref S[1815]), (Val)("title"))) { _ = J.Set(G_190, N.dtLast, ref S[1816], dt_555);
_ = J.Set(cam_200, N.yaw, ref S[1818], (J.Gn(cam_200, N.yaw, ref S[1817]) + (dt_555 * 0.07d)));
_ = J.M(pl_556, N.update, ref S[1819], dt_555, J.O(L33, 0d, 0d, (Val)J.O0(), (Val)J.O0()), J.Get(cam_200, N.yaw, ref S[1820]), G_190);
_ = J.Set(G_190, N.camView, ref S[1822], titleView_272(J.Get(G_190, N.time, ref S[1821])));
if (J.T(J.Get(G_190, N.ready, ref S[1823]))) { _ = updateTitle_281(M_input.input_9);
}
} else if (J.T(J.Get(J.Get(G_190, N.voyage, ref S[1824]), N.map, ref S[1825]))) { _ = J.M(J.Get(G_190, N.voyage, ref S[1826]), N.updateMap, ref S[1827], dt_555);
_ = J.M(M_ui.ui_16, N.prompt, ref S[1828], Val.Null);
_ = M_audio.updateAudio_28();
return default(Val);
} else if (J.T(J.Get(J.Get(G_190, N.atlas, ref S[1829]), N.open, ref S[1830]))) { _ = J.M(J.Get(G_190, N.atlas, ref S[1831]), N.tick, ref S[1832], dt_555, M_input.input_9);
_ = J.M(M_ui.ui_16, N.prompt, ref S[1833], Val.Null);
_ = M_audio.updateAudio_28();
return default(Val);
} else if (J.T(J.Get(J.Get(M_ui.ui_16, N.pause, ref S[1834]), N.open, ref S[1835]))) { _ = J.M(M_ui.ui_16, N.updatePause, ref S[1836], M_input.input_9);
if ((J.T(J.Get(J.Get(M_input.input_9, N.pressed, ref S[1837]), N.back, ref S[1838])) && J.T(J.Get(J.Get(M_ui.ui_16, N.pause, ref S[1839]), N.onBack, ref S[1840])))) { _ = M_audio.sfx_20((Val)("ui"), 1d);
_ = J.M(J.Get(M_ui.ui_16, N.pause, ref S[1841]), N.onBack, ref S[1842]);
} else if ((J.T(J.Get(J.Get(M_input.input_9, N.pressed, ref S[1843]), N.pause, ref S[1844])) || J.T(J.Get(J.Get(M_input.input_9, N.pressed, ref S[1845]), N.back, ref S[1846])))) { _ = J.M(M_ui.ui_16, N.closePause, ref S[1847]);
}

return default(Val);
} else { if ((J.T(J.Get(J.Get(M_input.input_9, N.pressed, ref S[1848]), N.pause, ref S[1849])) && !J.T(J.Get(G_190, N.cut, ref S[1850])))) { _ = openPause_268(0d);
return default(Val);
}
if (((((J.T(J.Get(J.Get(M_input.input_9, N.pressed, ref S[1851]), N.map, ref S[1852])) && !J.T(J.Get(G_190, N.cut, ref S[1853]))) && !J.T(J.Get(G_190, N.ferry, ref S[1854]))) && !J.T(J.Get(J.Get(G_190, N.voyage, ref S[1855]), N.travel, ref S[1856]))) && !J.T(J.M(M_ui.ui_16, N.dialogueActive, ref S[1857])))) { _ = J.M(J.Get(G_190, N.atlas, ref S[1858]), N.show, ref S[1859]);
return default(Val);
}
if (J.T(J.Get(J.Get(M_input.input_9, N.pressed, ref S[1860]), N.call, ref S[1861]))) { _ = J.M(J.Get(G_190, N.ray, ref S[1862]), N.call, ref S[1863]);
}
Val talking_560 = J.M(M_ui.ui_16, N.dialogueActive, ref S[1864]);
_ = J.Set(pl_556, N.frozen, ref S[1874], (J.T(out Val t206, (J.T(out Val t207, (J.T(out Val t208, (J.T(out Val t209, (J.T(out Val t210, talking_560) ? t210 : (Val)(!!J.T(J.Get(G_190, N.cut, ref S[1865]))))) ? t209 : (Val)(!!J.T(J.Get(G_190, N.ferry, ref S[1866]))))) ? t208 : (Val)(!!J.T(J.Get(J.Get(G_190, N.voyage, ref S[1867]), N.travel, ref S[1868]))))) ? t207 : (Val)(!!J.T(J.Get(G_190, N.celeb, ref S[1869]))))) ? t206 : (Val)((J.Gn(J.Get(G_190, N.sun, ref S[1872]), N.giveT, ref S[1873]) > 0d))));
Val it_561 = Val.Null;
if (((((!J.T(talking_560) && !J.T(J.Get(G_190, N.cut, ref S[1875]))) && !J.T(J.Get(G_190, N.ferry, ref S[1876]))) && !J.T(J.Get(G_190, N.camView, ref S[1877]))) && !J.T(J.Get(J.Get(G_190, N.voyage, ref S[1878]), N.travel, ref S[1879])))) { _ = (it_561 = (J.T(J.Get(pl_556, N.grounded, ref S[1880])) ? findInteract_230() : Val.Null));
_ = J.M(M_ui.ui_16, N.prompt, ref S[1881], (J.T(it_561) ? J.Get(it_561, N.html, ref S[1882]) : Val.Null));
if ((J.T(it_561) && J.T(J.Get(J.Get(M_input.input_9, N.pressed, ref S[1883]), N.interact, ref S[1884])))) { _ = J.M(it_561, N.act, ref S[1885]);
_ = J.Set(J.Get(M_input.input_9, N.pressed, ref S[1887]), N.spell1, ref S[1888], false);
_ = J.Set(J.Get(M_input.input_9, N.pressed, ref S[1890]), N.confirm, ref S[1891], false);
_ = J.Set(J.Get(M_input.input_9, N.pressed, ref S[1893]), N.jump, ref S[1894], false);
}
} else { _ = J.M(M_ui.ui_16, N.prompt, ref S[1895], Val.Null);
}
if ((!J.T(J.Get(pl_556, N.frozen, ref S[1896])) && !J.T(J.M(M_ui.ui_16, N.dialogueActive, ref S[1897])))) { if (J.T(J.Get(J.Get(M_input.input_9, N.pressed, ref S[1898]), N.swap1, ref S[1899]))) { _ = cycleSlot_236(1d);
}
if (J.T(J.Get(J.Get(M_input.input_9, N.pressed, ref S[1900]), N.swap2, ref S[1901]))) { _ = cycleSlot_236(2d);
}
if ((!J.T(it_561) || !J.T(J.Get(M_input.input_9, N.usingPad, ref S[1902])))) { if ((J.T(J.Get(J.Get(M_input.input_9, N.pressed, ref S[1903]), N.spell1, ref S[1904])) && J.T(J.Get(s_557, N.slot1, ref S[1905])))) { _ = castSlot_258("X", J.Get(s_557, N.slot1, ref S[1906]));
}
}
if ((J.T(J.Get(J.Get(M_input.input_9, N.pressed, ref S[1907]), N.spell2, ref S[1908])) && J.T(J.Get(s_557, N.slot2, ref S[1909])))) { _ = castSlot_258("Y", J.Get(s_557, N.slot2, ref S[1910]));
}
if (J.T(J.Get(J.Get(M_input.input_9, N.pressed, ref S[1911]), N.combo, ref S[1912]))) { if ((J.T(J.Get(s_557, N.slot1, ref S[1913])) && J.T(J.Get(s_557, N.slot2, ref S[1914])))) { if (J.T(J.M(J.Get(G_190, N.spells, ref S[1915]), N.combo, ref S[1916], J.Get(s_557, N.slot1, ref S[1917]), J.Get(s_557, N.slot2, ref S[1918])))) { _ = popSlot_257("RT");
}
} else if (J.T(J.Get(s_557, N.slot1, ref S[1919]))) { _ = castSlot_258("X", J.Get(s_557, N.slot1, ref S[1920]));
}

}
}
_ = J.M(J.Get(G_190, N.ray, ref S[1921]), N.update, ref S[1922], dt_555);
if (J.T(J.Get(J.Get(G_190, N.ray, ref S[1923]), N.riding, ref S[1924]))) { _ = J.M(J.Get(G_190, N.ray, ref S[1925]), N.ride, ref S[1926], dt_555, ((J.T(J.M(M_ui.ui_16, N.dialogueActive, ref S[1927])) || J.T(J.Get(G_190, N.cut, ref S[1928]))) ? J.O(L33, 0d, 0d, (Val)J.O0(), (Val)J.O0()) : M_input.input_9), cam_200);
} else if (J.T(J.Get(G_190, N.hang, ref S[1929]))) { _ = J.M(J.Get(G_190, N.hang, ref S[1930]), N.swing, ref S[1931], dt_555, ((J.T(J.M(M_ui.ui_16, N.dialogueActive, ref S[1932])) || J.T(J.Get(G_190, N.cut, ref S[1933]))) ? J.O(L33, 0d, 0d, (Val)J.O0(), (Val)J.O0()) : M_input.input_9), cam_200);
} else { _ = J.M(pl_556, N.update, ref S[1934], dt_555, (J.T(J.M(M_ui.ui_16, N.dialogueActive, ref S[1935])) ? J.O(L33, 0d, 0d, (Val)J.O0(), (Val)J.O0()) : M_input.input_9), J.Get(cam_200, N.yaw, ref S[1936]), G_190);
}

if (J.T(J.Get(G_190, N.cut, ref S[1937]))) { _ = updateCutscene_224(dt_555);
}
if (J.T(J.Get(G_190, N.ferry, ref S[1938]))) { _ = updateFerry_235(dt_555);
}
if ((J.Yn(J.Get(pl_556, N.pos, ref S[1945]), ref S[1946]) < (J.Eq(J.Get(G_190, N.level, ref S[1947]), (Val)("moon")) ? (J.Yn(M_world.MOON_40, ref S[1948]) - 75d) : (J.Eq(J.Get(G_190, N.level, ref S[1949]), (Val)("sun")) ? (J.Yn(M_world.SUN_65, ref S[1950]) - 40d) : (-34d))))) { _ = M_audio.sfx_20((Val)("fall"), 1d);
if ((J.T((J.NN(out Val t214, J.Get(J.Get(G_190, N.state, ref S[1951]), N.bell, ref S[1952])) ? J.Get(t214, N.done, ref S[1953]) : default(Val))) && ((J.N(J.Get(G_190, N.time, ref S[1956])) - J.N((J.NN(out Val t216, J.Get(G_190, N.wardT, ref S[1957])) ? t216 : (Val)((-99d))))) > 20d))) { _ = J.Set(G_190, N.wardT, ref S[1959], J.Get(G_190, N.time, ref S[1958]));
_ = J.M(M_ui.ui_16, N.hint, ref S[1960], "The Bubble Ward caught you.", 3d);
} else { _ = J.Set(pl_556, N.hp, ref S[1962], (J.Gn(pl_556, N.hp, ref S[1961]) - 1d));
}
_ = respawn_206((J.Gn(pl_556, N.hp, ref S[1964]) <= 0d));
} else if (((J.Gn(pl_556, N.hp, ref S[1966]) <= 0d) && !J.T(J.M(J.Get(G_190, N.lands, ref S[1967]), N.lunch, ref S[1968])))) { _ = respawn_206(true);
}

_ = J.Set(G_190, N.region, ref S[1976], (J.T(out Val t217, M_world.regionAt_129(J.Xn(J.Get(pl_556, N.pos, ref S[1969]), ref S[1970]), J.Zn(J.Get(pl_556, N.pos, ref S[1971]), ref S[1972]), J.Y(J.Get(pl_556, N.pos, ref S[1973]), ref S[1974]))) ? t217 : J.Get(G_190, N.region, ref S[1975])));
if (((!J.T(J.Get(G_190, N.ferry, ref S[1977])) && !J.T(J.Get(J.Get(G_190, N.voyage, ref S[1978]), N.travel, ref S[1979]))) && !J.Eq(M_levels.levelFor_14(J.Get(G_190, N.region, ref S[1980])), J.Get(G_190, N.level, ref S[1981])))) { _ = enterLevel_233(M_levels.levelFor_14(J.Get(G_190, N.region, ref S[1982])));
}
if ((((((J.T(J.Get(pl_556, N.grounded, ref S[1983])) && !J.T(J.Get(pl_556, N.standingOn, ref S[1984]))) && !J.T(J.Get(G_190, N.ferry, ref S[1985]))) && !J.Eq(J.Get(G_190, N.region, ref S[1986]), J.Get(s_557, N.checkpoint, ref S[1987]))) && J.T(J.GetK(SPAWN_205, J.Get(G_190, N.region, ref S[1988])))) && J.T(M_world.regionAt_129(J.Xn(J.Get(pl_556, N.pos, ref S[1989]), ref S[1990]), J.Zn(J.Get(pl_556, N.pos, ref S[1991]), ref S[1992]), J.Y(J.Get(pl_556, N.pos, ref S[1993]), ref S[1994]))))) { _ = J.Set(s_557, N.checkpoint, ref S[1996], J.Get(G_190, N.region, ref S[1995]));
_ = queueSave_197();
}
if (((((J.Eq(J.Get(G_190, N.region, ref S[1997]), (Val)("dusk")) && !J.T(J.Get(s_557, N.heart5, ref S[1998]))) && !J.T(J.Get(G_190, N.cut, ref S[1999]))) && !J.T(J.Get(G_190, N.ferry, ref S[2000]))) && !J.T(J.M(M_ui.ui_16, N.dialogueActive, ref S[2001])))) { Val wh_562 = J.At(J.Get(J.Get(G_190, N.spells, ref S[2002]), N.whirls, ref S[2003]), 0d);
Val safe_563 = (J.T(out Val t218, (J.T(out Val t219, (J.T(out Val t220, J.M(G_190, N.inLight, ref S[2004], J.X(J.Get(pl_556, N.pos, ref S[2005]), ref S[2006]), J.Z(J.Get(pl_556, N.pos, ref S[2007]), ref S[2008]), (-1.5d))) ? t220 : (J.T(out Val t221, wh_562) ? (Val)((Lib.Hypot((J.Xn(J.Get(wh_562, N.pos, ref S[2017]), ref S[2018]) - J.Xn(J.Get(pl_556, N.pos, ref S[2019]), ref S[2020])), (J.Zn(J.Get(wh_562, N.pos, ref S[2021]), ref S[2022]) - J.Zn(J.Get(pl_556, N.pos, ref S[2023]), ref S[2024]))) < 8d)) : t221))) ? t219 : J.Get(G_190, N.peace, ref S[2025]))) ? t218 : (Val)((J.N(J.Get(J.Get(G_190, N.glim, ref S[2028]), N.n, ref S[2029])) > 0d)));
_ = J.Set(G_190, N.darkT, ref S[2033], (J.T(safe_563) ? Lib.Max(0d, (J.Gn(G_190, N.darkT, ref S[2030]) - (dt_555 * 2.5d))) : (J.Gn(G_190, N.darkT, ref S[2031]) + (dt_555 * (J.T(out double t222, J.Gn(G_190, N.darkRate, ref S[2032])) ? t222 : 1d)))));
if ((J.Gn(G_190, N.darkT, ref S[2035]) > 3.4d)) { _ = J.Set(G_190, N.darkT, ref S[2036], 0.9d);
_ = J.Set(pl_556, N.hp, ref S[2038], (J.Gn(pl_556, N.hp, ref S[2037]) - 1d));
_ = M_audio.sfx_20((Val)("hurt"), 1d);
_ = M_input.rumble_8(0.7d, 0.4d, 250d);
_ = J.M(M_ui.ui_16, N.flash, ref S[2039], 0.4d, "#140a26");
_ = J.M(G_190, N.hintOnce, ref S[2040], "dark", "The dark of Duskmoor wears you down. It keeps off anyone who has a light with them.", 8d);
}
} else { _ = J.Set(G_190, N.darkT, ref S[2041], 0d);
}
_ = J.M(M_ui.ui_16, N.dark, ref S[2042], (J.Gn(G_190, N.darkT, ref S[2043]) / 3.4d));
if (J.Eq(J.Get(s_557, N.checkpoint, ref S[2044]), (Val)("main"))) { if (!J.T(J.Get(J.Get(s_557, N.seen, ref S[2045]), N.arrive, ref S[2046]))) { _ = J.Set(J.Get(s_557, N.seen, ref S[2048]), N.arrive, ref S[2049], 1d);
if (!J.T(J.Get(s_557, N.heart, ref S[2050]))) { _ = J.M(M_ui.ui_16, N.banner, ref S[2051], "a sleeping isle", "Emberfall", "Its colour is gone, but not for good");
}
}
}
if (((!J.T(J.Get(s_557, N.crown, ref S[2052])) && J.T(J.Get(G_190, N.blossom, ref S[2053]))) && (J.N(J.M(J.Get(pl_556, N.pos, ref S[2058]), N.distanceTo, ref S[2059], J.Get(J.Get(G_190, N.blossom, ref S[2060]), N.position, ref S[2061]))) < 2.4d))) { _ = J.Set(s_557, N.crown, ref S[2062], true);
_ = J.Set(s_557, N.maxHp, ref S[2064], (J.Gn(s_557, N.maxHp, ref S[2063]) + 1d));
_ = J.Set(pl_556, N.maxHp, ref S[2066], J.Get(s_557, N.maxHp, ref S[2065]));
_ = J.Set(pl_556, N.hp, ref S[2068], J.Get(s_557, N.maxHp, ref S[2067]));
_ = J.Set(J.Get(G_190, N.blossom, ref S[2070]), N.visible, ref S[2071], false);
_ = M_audio.sfx_20((Val)("wisp"), 1d);
_ = M_fx.burst_22(J.Get(J.Get(G_190, N.blossom, ref S[2072]), N.position, ref S[2073]), J.O(L6, 70d, 16752324d, 8d, 1.2d, 0.6d));
_ = J.M(M_ui.ui_16, N.banner, ref S[2074], "a secret in the sky", "Heart Blossom", "One more heart");
_ = J.M(G_190, N.addMotes, ref S[2075], 15d);
_ = save_198();
}
}



{ Arr t225 = J.Walk(J.Get(G_190, N.wisps, ref S[2076])); for (int it225 = 0; it225 < t225.n; it225++) { string k_564 = J.S(t225.a[it225]);
{ _ = J.M(J.GetK(J.Get(G_190, N.wisps, ref S[2077]), k_564), N.update, ref S[2078], dt_555, G_190);
} } }
_ = J.M(J.Get(G_190, N.motes, ref S[2079]), N.update, ref S[2080], dt_555, G_190);
{ Arr t226 = J.It(J.Get(G_190, N.braziers, ref S[2081])); for (int it226 = 0; it226 < t226.n; it226++) { Val b_565 = t226.a[it226];
{ _ = J.M(b_565, N.update, ref S[2082], dt_555, G_190);
} } }
{ Arr t227 = J.It(J.Get(G_190, N.brambles, ref S[2083])); for (int it227 = 0; it227 < t227.n; it227++) { Val b_566 = t227.a[it227];
{ _ = J.M(b_566, N.update, ref S[2084], dt_555, G_190);
} } }
{ Val all_567 = J.Get(G_190, N.gloomlings, ref S[2085]);
double turn_568 = J.Set(G_190, N.farTurn, ref S[2087], (double)(J.I((J.Gn(G_190, N.farTurn, ref S[2086]) + 1d)) & J.I(7d)));
{ double i_569 = 0d;
for (; (i_569 < J.Len(all_567)); i_569++) { { Val g_570 = J.At(all_567, i_569);
Val p_571 = J.Get(g_570, N.pos, ref S[2088]);
if (((!J.T(J.Get(g_570, N.dead, ref S[2089])) && !J.T(J.Get(g_570, N.air, ref S[2090]))) && ((Math.Abs((J.Xn(p_571, ref S[2097]) - J.Xn(J.Get(pl_556, N.pos, ref S[2098]), ref S[2099]))) + Math.Abs((J.Zn(p_571, ref S[2100]) - J.Zn(J.Get(pl_556, N.pos, ref S[2101]), ref S[2102])))) > 130d))) { if (((double)(J.I(i_569) & J.I(7d)) == turn_568)) { _ = J.M(g_570, N.update, ref S[2103], (dt_555 * 8d), G_190);
}
} else { _ = J.M(g_570, N.update, ref S[2104], dt_555, G_190);
}
} } }
}
{ Arr t228 = J.It(J.Get(G_190, N.springs, ref S[2105])); for (int it228 = 0; it228 < t228.n; it228++) { Val b_572 = t228.a[it228];
{ _ = J.M(b_572, N.update, ref S[2106], dt_555, G_190);
} } }
{ Arr t229 = J.It(J.Get(G_190, N.seeds, ref S[2107])); for (int it229 = 0; it229 < t229.n; it229++) { Val b_573 = t229.a[it229];
{ _ = J.M(b_573, N.update, ref S[2108], dt_555, G_190);
} } }
{ Arr t230 = J.It(J.Get(G_190, N.chimes, ref S[2109])); for (int it230 = 0; it230 < t230.n; it230++) { Val b_574 = t230.a[it230];
{ _ = J.M(b_574, N.update, ref S[2110], dt_555, G_190);
} } }
{ Arr t231 = J.It(J.Get(G_190, N.vents, ref S[2111])); for (int it231 = 0; it231 < t231.n; it231++) { Val b_575 = t231.a[it231];
{ _ = J.M(b_575, N.update, ref S[2112], dt_555, G_190);
} } }
{ Arr t232 = J.It(J.Get(G_190, N.pyres, ref S[2113])); for (int it232 = 0; it232 < t232.n; it232++) { Val b_576 = t232.a[it232];
{ _ = J.M(b_576, N.update, ref S[2114], dt_555, G_190);
} } }
{ Arr t233 = J.It(J.Get(G_190, N.lanterns, ref S[2115])); for (int it233 = 0; it233 < t233.n; it233++) { Val b_577 = t233.a[it233];
{ _ = J.M(b_577, N.update, ref S[2116], dt_555, G_190);
} } }
{ Arr t234 = J.It(J.Get(G_190, N.sparks, ref S[2117])); for (int it234 = 0; it234 < t234.n; it234++) { Val b_578 = t234.a[it234];
{ _ = J.M(b_578, N.update, ref S[2118], dt_555, G_190);
} } }
_ = J.M(J.Get(G_190, N.heart4, ref S[2119]), N.update, ref S[2120], dt_555, G_190);
_ = J.M(J.Get(G_190, N.heart5, ref S[2121]), N.update, ref S[2122], dt_555, G_190);
_ = J.M(J.Get(G_190, N.heart3, ref S[2123]), N.update, ref S[2124], dt_555, G_190);
_ = J.M(J.Get(G_190, N.heart, ref S[2125]), N.update, ref S[2126], dt_555, G_190);
_ = J.M(J.Get(G_190, N.heart2, ref S[2127]), N.update, ref S[2128], dt_555, G_190);
_ = J.M(J.Get(G_190, N.keeper, ref S[2129]), N.update, ref S[2130], dt_555, G_190);
if (J.T(J.Get(G_190, N.orrin, ref S[2131]))) { _ = J.M(J.Get(G_190, N.orrin, ref S[2132]), N.update, ref S[2133], dt_555, G_190);
} else if ((J.T(J.Get(J.Get(G_190, N.state, ref S[2134]), N.sunEnd, ref S[2135])) && J.Eq(J.Get(G_190, N.level, ref S[2136]), (Val)("home")))) { _ = goHome_263();
}

_ = J.M(J.Get(G_190, N.quests, ref S[2137]), N.update, ref S[2138], dt_555);
_ = J.M(J.Get(G_190, N.missions, ref S[2139]), N.update, ref S[2140], dt_555);
_ = J.M(J.Get(G_190, N.wonders, ref S[2141]), N.update, ref S[2142], dt_555);
_ = J.M(J.Get(G_190, N.cinder, ref S[2143]), N.update, ref S[2144], dt_555);
_ = J.M(J.Get(G_190, N.cisles, ref S[2145]), N.update, ref S[2146], dt_555);
{ Arr t235 = J.It(J.Get(G_190, N.extras, ref S[2147])); for (int it235 = 0; it235 < t235.n; it235++) { Val m_579 = t235.a[it235];
{ _ = J.M(m_579, N.update, ref S[2148], dt_555);
} } }
_ = J.M(J.Get(G_190, N.voyage, ref S[2149]), N.update, ref S[2150], dt_555);
_ = J.M(J.Get(G_190, N.home, ref S[2151]), N.update, ref S[2152], dt_555);
_ = updateRoads_229(dt_555);
if (J.T(J.Get(G_190, N.pip, ref S[2153]))) { _ = J.M(J.Get(G_190, N.pip, ref S[2154]), N.update, ref S[2155], dt_555, G_190);
}
_ = J.M(J.Get(G_190, N.spells, ref S[2156]), N.update, ref S[2157], dt_555);
_ = M_world.updateWorld_170(dt_555, J.N(J.Get(G_190, N.time, ref S[2158])), J.Get(pl_556, N.pos, ref S[2159]));
if (J.T(J.Get(G_190, N.blossom, ref S[2160]))) { _ = J.Set(J.Tmp(out Val t236, J.Get(J.Get(G_190, N.blossom, ref S[2161]), N.rotation, ref S[2162])), N.y, ref S[2164], (J.Yn(t236, ref S[2163]) + dt_555));
_ = J.Set(J.Get(J.Get(G_190, N.blossom, ref S[2169]), N.position, ref S[2170]), N.y, ref S[2171], (J.Gn(G_190, N.blossomY, ref S[2167]) + (Lib.Sin((J.N(J.Get(G_190, N.time, ref S[2168])) * 2d)) * 0.2d)));
}
_ = M_fx.updateFx_23(dt_555);
_ = M_fx.tickBeacons_28(dt_555);
_ = updateLook_255(dt_555);
_ = updateCamera_204(dt_555, false);
{ Val f_580 = (J.T(out Val t238, (J.NN(out Val t239, J.Get(G_190, N.camView, ref S[2172])) ? J.Get(t239, N.fov, ref S[2173]) : default(Val))) ? t238 : (Val)(58d));
if (!J.Eq(J.Get(camera_172, N.fov, ref S[2174]), f_580)) { _ = J.Set(camera_172, N.fov, ref S[2175], f_580);
_ = J.M(camera_172, N.updateProjectionMatrix, ref S[2176]);
}
}
if (J.T(J.Get(G_190, N.camView, ref S[2177]))) { _ = J.M(J.Get(camera_172, N.position, ref S[2178]), N.copy, ref S[2179], J.Get(J.Get(G_190, N.camView, ref S[2180]), N.pos, ref S[2181]));
_ = J.M(camera_172, N.lookAt, ref S[2182], J.Get(J.Get(G_190, N.camView, ref S[2183]), N.at, ref S[2184]));
if (J.NN(out Val t240, J.Get(G_190, N.backdrop, ref S[2185]))) { _ = J.M(t240, N.update, ref S[2186], 0d); }
} else if (J.T(J.Get(G_190, N.celeb, ref S[2187]))) { Val c_581 = J.Get(G_190, N.celeb, ref S[2188]);
_ = J.Set(c_581, N.t, ref S[2190], J.Add(J.Get(c_581, N.t, ref S[2189]), (Val)(dt_555)));
double a_582 = ((J.Gn(pl_556, N.yaw, ref S[2191]) + 0.45d) - (J.N(J.Get(c_581, N.t, ref S[2192])) * 0.12d));
double R_583 = (6.2d - (Lib.Min(1d, J.N(J.Get(c_581, N.t, ref S[2193]))) * 1.2d));
Val p_584 = J.Get(pl_556, N.pos, ref S[2194]);
_ = J.M(J.Get(camera_172, N.position, ref S[2195]), N.set, ref S[2196], (J.Xn(p_584, ref S[2197]) + (Lib.Sin(a_582) * R_583)), (J.Yn(p_584, ref S[2198]) + 1.8d), (J.Zn(p_584, ref S[2199]) + (Lib.Cos(a_582) * R_583)));
_ = J.M(camera_172, N.lookAt, ref S[2200], J.X(p_584, ref S[2201]), (J.Yn(p_584, ref S[2202]) + 1.2d), J.Z(p_584, ref S[2203]));
if (((J.N(J.Get(c_581, N.t, ref S[2205])) > 0.5d) && !J.T(J.Get(c_581, N.shown, ref S[2206])))) { _ = J.Set(c_581, N.shown, ref S[2207], true);
_ = J.M(M_ui.ui_16, N.banner, ref S[2208], string.Concat("<span style=\"font-family:var(--sc);font-weight:700;font-style:normal;font-size:4.4vh;color:#ffd25a\">", J.S(J.Get(c_581, N.small, ref S[2209])), "</span>"), J.Get(c_581, N.big, ref S[2210]), string.Concat("<span style=\"font-family:var(--disp);font-size:3.4vh\">", J.S(J.Get(c_581, N.sub, ref S[2211])), "</span>"));
}
if ((J.N(J.Get(c_581, N.t, ref S[2213])) > 4.2d)) { _ = J.Set(G_190, N.celeb, ref S[2214], Val.Null);
_ = J.Set(cam_200, N.yaw, ref S[2216], (J.Gn(pl_556, N.yaw, ref S[2215]) + Math.PI));
_ = J.M(M_ui.ui_16, N.showHud, ref S[2217], true);
}
} else if (((J.Gn(G_190, N.titleBlend, ref S[2219]) > 0d) && J.T(J.Get(TITLE_269, N.view, ref S[2220])))) { _ = J.Set(G_190, N.titleBlend, ref S[2222], Lib.Max(0d, (J.Gn(G_190, N.titleBlend, ref S[2221]) - (dt_555 / 1.6d))));
double k_585 = ((J.Gn(G_190, N.titleBlend, ref S[2223]) * J.Gn(G_190, N.titleBlend, ref S[2224])) * (3d - (2d * J.Gn(G_190, N.titleBlend, ref S[2225]))));
Val v_586 = J.Get(TITLE_269, N.view, ref S[2226]);
Val at_587 = J.M(J.M(J.M(camera_172, N.getWorldDirection, ref S[2227], (Val)new Three.Vector3()), N.multiplyScalar, ref S[2228], 10d), N.add, ref S[2229], J.Get(camera_172, N.position, ref S[2230]));
_ = J.M(J.Get(camera_172, N.position, ref S[2231]), N.lerp, ref S[2232], J.Get(v_586, N.pos, ref S[2233]), k_585);
_ = J.M(camera_172, N.lookAt, ref S[2234], J.M(at_587, N.lerp, ref S[2235], J.Get(v_586, N.at, ref S[2236]), k_585));
}


_ = J.M(J.Get(J.Get(M_shaders.U_3, N.uPlayer, ref S[2237]), N.value, ref S[2238]), N.copy, ref S[2239], J.Get(pl_556, N.pos, ref S[2240]));
if ((!J.T(J.Get(G_190, N.cut, ref S[2241])) && !J.T(J.Get(G_190, N.paused, ref S[2242])))) { _ = J.M(J.Get(G_190, N.charms, ref S[2243]), N.update, ref S[2244], dt_555);
}
_ = J.M(M_ui.ui_16, N.update, ref S[2245], dt_555, M_input.input_9);
_ = J.M(J.Get(G_190, N.atlas, ref S[2246]), N.update, ref S[2247], dt_555, (((!J.T(J.M(M_ui.ui_16, N.dialogueActive, ref S[2248])) && !J.T(J.Get(G_190, N.cut, ref S[2249]))) && !J.T(J.Get(G_190, N.camView, ref S[2250]))) && !J.T(J.Get(G_190, N.ferry, ref S[2251]))));
_ = J.M(M_ui.ui_16, N.hearts, ref S[2252], J.Get(pl_556, N.hp, ref S[2253]), J.Get(pl_556, N.maxHp, ref S[2254]));
{ Val ga_588 = (J.T(out Val t242, J.Get(J.Get(G_190, N.guardians, ref S[2255]), N.active, ref S[2256])) ? t242 : J.Get(J.Get(G_190, N.sun, ref S[2257]), N.active, ref S[2258]));
Val ch_589 = (J.T(out Val t243, (J.NN(out Val t244, J.Get(G_190, N.missions, ref S[2259])) ? J.Get(t244, N.active, ref S[2260]) : default(Val))) ? t243 : ((J.T((J.NN(out Val t245, J.Get(G_190, N.lands, ref S[2261])) ? J.Get(t245, N.boss, ref S[2262]) : default(Val))) && !J.T(J.Get(J.Get(J.Get(G_190, N.lands, ref S[2263]), N.boss, ref S[2264]), N.dead, ref S[2265]))) ? J.Get(J.Get(G_190, N.lands, ref S[2266]), N.boss, ref S[2267]) : Val.Null));
if (J.T(ga_588)) { _ = J.M(M_ui.ui_16, N.boss, ref S[2268], J.Get(ga_588, N.frac, ref S[2269]), J.M(J.Get(ga_588, N.name, ref S[2270]), N.replace, ref S[2271], Lib.Regex("^the ", ""), "The "));
} else if (J.T(ch_589)) { _ = J.M(M_ui.ui_16, N.boss, ref S[2272], Lib.Max(0d, (J.Gn(ch_589, N.hp, ref S[2273]) / J.Gn(ch_589, N.maxHp, ref S[2274]))), J.Get(ch_589, N.name, ref S[2275]));
} else { _ = J.M(M_ui.ui_16, N.boss, ref S[2276], ((J.T(J.Get(J.Get(G_190, N.hush, ref S[2277]), N.dead, ref S[2278])) || J.Eq(J.Get(J.Get(G_190, N.hush, ref S[2279]), N.state, ref S[2280]), (Val)("sleep"))) ? Val.Null : (Val)((J.Gn(J.Get(G_190, N.hush, ref S[2281]), N.hp, ref S[2282]) / J.Gn(J.Get(G_190, N.hush, ref S[2283]), N.maxHp, ref S[2284])))));
}

}
Val sp_558 = J.Get(G_190, N.spells, ref S[2285]);
Val key_559 = ((J.T(J.Get(s_557, N.slot1, ref S[2286])) && J.T(J.Get(s_557, N.slot2, ref S[2287]))) ? M_spells.comboKey_16(J.Get(s_557, N.slot1, ref S[2288]), J.Get(s_557, N.slot2, ref S[2289])) : Val.Null);
_ = J.M(M_ui.ui_16, N.slots, ref S[2290], J.Get(s_557, N.slot1, ref S[2291]), J.Get(s_557, N.slot2, ref S[2292]), key_559, (J.T(J.Get(s_557, N.slot1, ref S[2293])) ? (J.N(J.GetK(J.Get(sp_558, N.cd, ref S[2294]), J.Get(s_557, N.slot1, ref S[2295]))) / J.N(J.GetK(M_spells.COOLDOWN_15, J.Get(s_557, N.slot1, ref S[2296])))) : 0d), (J.T(J.Get(s_557, N.slot2, ref S[2297])) ? (J.N(J.GetK(J.Get(sp_558, N.cd, ref S[2298]), J.Get(s_557, N.slot2, ref S[2299]))) / J.N(J.GetK(M_spells.COOLDOWN_15, J.Get(s_557, N.slot2, ref S[2300])))) : 0d), (J.N(J.Get(J.Get(sp_558, N.cd, ref S[2301]), N.combo, ref S[2302])) / J.N(J.Get(M_spells.COOLDOWN_15, N.combo, ref S[2303]))));
_ = M_audio.updateAudio_28();
if (((saveT_196 > 0d) && ((saveT_196 = (saveT_196 - dt_555)) <= 0d))) { _ = save_198();
}
return default(Val);
}
public static Val popSlot_257(string id_590) { Val e_591 = J.M(Lib.g_document, N.getElementById, ref S[2304], ("slot-" + id_590));
if (J.T(e_591)) { _ = J.M(J.Get(e_591, N.classList, ref S[2305]), N.remove, ref S[2306], "fire");
_ = J.Void(J.Get(e_591, N.offsetWidth, ref S[2307]));
_ = J.M(J.Get(e_591, N.classList, ref S[2308]), N.add, ref S[2309], "fire");
}
return default(Val);
}
public static Val castSlot_258(string id_592, Val kind_593) { if (J.T(J.M(J.Get(G_190, N.spells, ref S[2310]), N.cast, ref S[2311], kind_593))) { _ = popSlot_257(id_592);
}
return default(Val);
}
public static string endPage_259(Val lines_594, string facts_595) { return (J.S(J.M(J.M(lines_594, N.map, ref S[2312], J.F1((_175, l_596) => (Val)(string.Concat("<p class=\"pg-next\">", J.S(l_596), "</p>")))), N.join, ref S[2313], "")) + string.Concat("<p class=\"pg-foot\">", facts_595, "</p>"));
}
public static Val sunEnding_260() { Val s_597 = J.Get(G_190, N.state, ref S[2314]);
Val page_598 = J.F0((_177) => (Val)(endPage_259(J.A("Fed the sun. Trimmed the lamps. Sent the morning out to every world.", "A good day."), string.Concat(new string[] { J.S(J.M(J.Get(G_190, N.missions, ref S[2315]), N.count, ref S[2316])), " of ", J.S(J.M(J.Get(G_190, N.missions, ref S[2317]), N.total, ref S[2318])), " sun shards &nbsp;&middot;&nbsp; ", J.S(J.M(J.Get(G_190, N.quests, ref S[2319]), N.count, ref S[2320])), " of ", J.S(J.Len(J.Get(J.Get(G_190, N.quests, ref S[2321]), N.all, ref S[2322]))), " heart blossoms &nbsp;&middot;&nbsp; ", playTime_265(), "<br>Orrin is waiting at the ship. Thank you for playing." }))));
_ = J.Set(J.Get(M_shaders.U_3, N.uGlobal, ref S[2324]), N.value, ref S[2325], 1d);
_ = J.Set(s_597, N.sunEnd, ref S[2326], 1d);
_ = J.M(M_ui.ui_16, N.openPause, ref S[2327], J.A(J.O(L34, J.F0((_178) => (Val)("Take Orrin home")), J.F0((_179) => { _ = J.M(M_ui.ui_16, N.closePause, ref S[2328]);
_ = J.M(M_ui.ui_16, N.objective, ref S[2329], "Sail home", 12d);
return default(Val);
}), page_598)), "Morning", false);
_ = J.M(G_190, N.save, ref S[2330]);
return default(Val);
}
public static Val celebrate_261(Val small_599, Val big_600, Val sub_601) { Val pl_602 = J.Get(G_190, N.player, ref S[2331]);
_ = J.Set(G_190, N.celeb, ref S[2332], J.O(L35, 0d, small_599, big_600, sub_601));
_ = J.M(J.Get(pl_602, N.vel, ref S[2333]), N.set, ref S[2334], 0d, 0d, 0d);
_ = J.M(M_ui.ui_16, N.showHud, ref S[2335], false);
_ = J.M(pl_602, N.play, ref S[2336], "Cheer", 0.15d, true, 1d);
_ = J.Set(pl_602, N.lockT, ref S[2337], 4d);
_ = M_audio.sfx_20((Val)("fanfare"), 1d);
_ = M_input.rumble_8(0.6d, 0.4d, 300d);
_ = M_fx.burst_22(J.M(J.M(J.Get(pl_602, N.pos, ref S[2338]), N.clone, ref S[2339]), N.setY, ref S[2340], (J.Yn(J.Get(pl_602, N.pos, ref S[2341]), ref S[2342]) + 1.6d)), J.O(L6, 80d, 16765530d, 6d, 1.4d, 0.5d));
if (J.NN(out Val t247, J.Get(G_190, N.shake, ref S[2343]))) { _ = J.CS(t247, G_190, 0.15d); }
return default(Val);
}
public static Val goHome_263() { if ((!J.T(J.Get(J.Get(G_190, N.state, ref S[2344]), N.sunEnd, ref S[2345])) || J.T(J.Get(G_190, N.orrin, ref S[2346])))) { return default(Val);
}
_ = J.Set(G_190, N.orrin, ref S[2347], J.New((Val)M_entities.Keeper_89, "orrin", M_world.P_139((Val)("home"), (-4.6d), 1.6d, 0d), scene_171));
_ = J.Set(J.Get(J.Get(J.Get(G_190, N.orrin, ref S[2351]), N.model, ref S[2352]), N.userData, ref S[2353]), N.level, ref S[2354], "home");
_ = M_levels.placeNew_13(J.Get(J.Get(G_190, N.orrin, ref S[2355]), N.model, ref S[2356]));
return default(Val);
}
public static Val placeName_264(Val id_603) { return ((((J.T(J.GetK(M_levels.LOOK_15, id_603)) && !J.T(J.GetK(ISLE_191, id_603))) && !J.Eq(id_603, (Val)("home"))) && !J.Eq(id_603, (Val)("keep"))) ? J.Get(J.GetK(M_levels.LOOK_15, id_603), N.name, ref S[2357]) : ((J.Eq(id_603, (Val)("home")) || !J.T(J.GetK(ISLE_191, id_603))) ? (Val)("Lantern Rest") : J.Get(J.GetK(ISLE_191, id_603), N.name, ref S[2358])));
}
public static string playTime_265() { double m_604 = Lib.Round(((J.T(out double t249, J.Gn(J.Get(G_190, N.state, ref S[2359]), N.playSecs, ref S[2360])) ? t249 : 0d) / 60d));
return ((m_604 >= 60d) ? string.Concat(J.S(Math.Floor((m_604 / 60d))), " h ", J.S((m_604 % 60d)), " min") : string.Concat(J.S(m_604), " min"));
}
public static string journeyPage_266() { Val s_605 = J.Get(G_190, N.state, ref S[2361]);
Val nx_606 = J.M(J.Get(G_190, N.atlas, ref S[2362]), N.next, ref S[2363]);
Val W_607 = (Val)J.O0().Put(N.wisp, "Wispwild").Put(N.cinder, "Cinderglass").Spread(Lib.Object_fromEntries(J.M(M_world.SOLO_64, N.map, ref S[2364], J.F1((_185, w_610) => J.A(w_610, J.Get(J.GetK(ISLE_191, w_610), N.name, ref S[2365]))))));
string frac_608(Val a_611, Val b_612) => (J.T(b_612) ? string.Concat(new string[] { "<span class=\"", (J.Ge(a_611, b_612) ? "ok" : (J.T(a_611) ? "" : "dim")), "\">", J.S(a_611), " / ", J.S(b_612), "</span>" }) : "<span class=\"dim\">&ndash;</span>");
string html_609 = ((J.T(nx_606) ? string.Concat("<div class=\"pg-next\">", J.S(J.M(J.Get(nx_606, N.t, ref S[2366]), N.replace, ref S[2367], Lib.Regex("&nbsp;", "g"), " ")), "</div>") : "") + string.Concat(new string[] { "<div class=\"pg-h\">Sun shards &nbsp;", J.S(J.M(J.Get(G_190, N.missions, ref S[2368]), N.count, ref S[2369])), " / ", J.S(J.M(J.Get(G_190, N.missions, ref S[2370]), N.total, ref S[2371])), "</div>" }));
{ Arr t250 = J.It(Lib.Object_keys(W_607)); for (int it250 = 0; it250 < t250.n; it250++) { Val w_613 = t250.a[it250];
{ Val ids_614 = J.M((J.Eq(w_613, (Val)("wisp")) ? J.A("home") : J.A()), N.concat, ref S[2372], J.M(ORDER_192, N.filter, ref S[2373], J.F1((_187, id_615) => (Val)((known_193(id_615) && J.Eq(J.C(M_atlas.worldOfLevel_15, id_615), w_613))))));
if ((!J.T(J.Len(ids_614)) || (!J.Eq(w_613, (Val)("wisp")) && !J.T(J.M(ids_614, N.some, ref S[2374], J.F1((_188, id_616) => (Val)(!J.Eq(id_616, (Val)("home"))))))))) { continue;
}
_ = (html_609 += string.Concat("<div class=\"pg-h\">", J.S(J.GetK(W_607, w_613)), "</div><table class=\"pg-t\"><tr><th>Isle</th><th>Heart</th><th class=\"n\">Blossoms</th><th class=\"n\">Sparklings</th></tr>"));
{ Arr t252 = J.It(ids_614); for (int it252 = 0; it252 < t252.n; it252++) { Val id_617 = t252.a[it252];
{ Val t253 = (J.Eq(id_617, (Val)("home")) ? J.A(0d, 0d) : J.M(J.Get(G_190, N.quests, ref S[2375]), N.countOn, ref S[2376], id_617));
Val ba_618 = J.At(t253, 0d);
Val bb_619 = J.At(t253, 1d);
Val sp_620 = J.M(J.Get(G_190, N.sparks, ref S[2377]), N.filter, ref S[2378], J.F1((_189, q_621) => (Val)(J.Eq(J.Get(q_621, N.isle, ref S[2379]), id_617))));
_ = (html_609 += string.Concat(new string[] { "<tr><td>", J.S(placeName_264(id_617)), "</td><td>", (J.Eq(id_617, (Val)("home")) ? "<span class=\"dim\">&ndash;</span>" : (J.T(J.GetK(s_605, J.Get(J.GetK(ISLE_191, id_617), N.flag, ref S[2380]))) ? "<span class=\"ok\">awake</span>" : "<span class=\"dim\">asleep</span>")), "</td><td class=\"n\">", frac_608(ba_618, bb_619), "</td><td class=\"n\">", frac_608((Val)(J.Len(J.M(sp_620, N.filter, ref S[2381], J.F1((_190, q_622) => J.Get(q_622, N.taken, ref S[2382]))))), (Val)(J.Len(sp_620))), "</td></tr>" }));
} } }
_ = (html_609 += "</table>");
} } }
return (html_609 + string.Concat(new string[] { "<div class=\"pg-foot\">", J.S(J.M(J.Get(G_190, N.home, ref S[2383]), N.journal, ref S[2384])), " &nbsp;&middot;&nbsp; Motes ", J.S(J.Get(s_605, N.motes, ref S[2385])), " &nbsp;&middot;&nbsp; ", J.S((M_quests.BLOSSOMS_PER_HEART_16 - (J.N(J.M(J.Get(G_190, N.quests, ref S[2386]), N.count, ref S[2387])) % M_quests.BLOSSOMS_PER_HEART_16))), " more blossoms for a heart</div>" }));
}
public static Val optionsMenu_267() { bool sure_623 = default(bool);
sure_623 = false;
_ = J.M(M_ui.ui_16, N.openPause, ref S[2388], J.A(J.O(L25, J.F0((_192) => (Val)(string.Concat("On-screen checklist: ", (J.Eq((J.NN(out Val t254, J.Get(J.Get(G_190, N.state, ref S[2389]), N.opt, ref S[2390])) ? J.Get(t254, N.track, ref S[2391]) : default(Val)), (Val)(0d)) ? "off" : "on")))), J.F0((_193) => { Val o_624 = J.Set(J.Get(G_190, N.state, ref S[2395]), N.opt, ref S[2396], (J.T(out Val t256, J.Get(J.Get(G_190, N.state, ref S[2393]), N.opt, ref S[2394])) ? t256 : (Val)J.O0()));
_ = J.Set(o_624, N.track, ref S[2398], (J.Eq(J.Get(o_624, N.track, ref S[2397]), (Val)(0d)) ? 1d : 0d));
_ = save_198();
return default(Val);
})), J.O(L25, J.F0((_194) => (Val)(string.Concat("Picture quality: ", J.S(J.At(QNAMES_168, quality_167)), " &nbsp;<small>(starts again)</small>"))), J.F0((_195) => { _ = J.M(Lib.g_localStorage, N.setItem, ref S[2399], QUALITY_KEY_157, ((quality_167 + 1d) % 3d));
_ = save_198();
_ = J.M(Lib.g_location, N.reload, ref S[2400]);
return default(Val);
})), J.O(L25, J.F0((_196) => (Val)((sure_623 ? string.Concat("Press again to erase Save ", J.S(slot_163)) : string.Concat("Erase Save ", J.S(slot_163), " and start over")))), J.F0((_197) => { if (!sure_623) { _ = (sure_623 = true);
return default(Val);
}
_ = J.M(Lib.g_localStorage, N.removeItem, ref S[2401], SAVE_KEY_164);
_ = openSlot_270(slot_163, false);
return default(Val);
})), J.O(L25, J.F0((_198) => (Val)("Back")), J.F0((_199) => openPause_268(6d)))), "Options");
_ = J.Set(J.Get(M_ui.ui_16, N.pause, ref S[2403]), N.onBack, ref S[2404], J.F0((_200) => openPause_268(6d)));
return default(Val);
}
public static Val openPause_268(double sel_625) { _ = J.M(M_ui.ui_16, N.openPause, ref S[2405], J.A(J.O(L25, J.F0((_202) => (Val)("Resume")), J.F0((_203) => J.M(M_ui.ui_16, N.closePause, ref S[2406]))), J.O(L25, J.F0((_204) => (Val)(string.Concat("Map &nbsp;", M_ui.VIEW_BTN_4, " ", M_ui.DPAD_UP_5))), J.F0((_205) => { _ = J.M(M_ui.ui_16, N.closePause, ref S[2407]);
_ = J.M(J.Get(G_190, N.atlas, ref S[2408]), N.show, ref S[2409]);
return default(Val);
})), J.O(L36, J.F0((_206) => (Val)("Journey")), journeyPage_266_v), J.O(L36, J.F0((_207) => (Val)("Story")), J.F0((_208) => J.M(J.Get(G_190, N.story, ref S[2410]), N.page, ref S[2411]))), J.O(L36, J.F0((_209) => (Val)("Wisps")), J.F0((_210) => J.M(J.Get(G_190, N.bond, ref S[2412]), N.page, ref S[2413]))), J.O(L37, J.F0((_211) => (Val)("Charms")), J.F0((_212) => J.M(J.Get(G_190, N.charms, ref S[2414]), N.page, ref S[2415])), J.F0((_213) => { _ = J.M(J.Get(G_190, N.charms, ref S[2416]), N.menu, ref S[2417], J.F0((_214) => openPause_268(5d)));
if (!J.Eq((J.NN(out Val t258, J.At(J.Get(J.Get(M_ui.ui_16, N.pause, ref S[2418]), N.items, ref S[2419]), 0d)) ? J.M(t258, N.label, ref S[2420]) : default(Val)), (Val)("Resume"))) { _ = J.Set(J.Get(M_ui.ui_16, N.pause, ref S[2422]), N.onBack, ref S[2423], J.F0((_215) => openPause_268(5d)));
}
return default(Val);
})), J.O(L25, J.F0((_216) => (Val)("Options")), optionsMenu_267_v), J.O(L36, J.F0((_217) => (Val)("Controls")), J.F0((_218) => J.M(J.Get(J.M(Lib.g_document, N.getElementById, ref S[2424], "pause-controls"), N.outerHTML, ref S[2425]), N.replace, ref S[2426], "id=\"pause-controls\"", "style=\"display:block\""))), J.O(L25, J.F0((_219) => (Val)("Return to title")), J.F0((_220) => { _ = save_198();
_ = J.M(Lib.g_location, N.reload, ref S[2427]);
return default(Val);
}))), "Paused", false, string.Concat(J.S((J.T((J.NN(out Val t260, J.Get(G_190, N.level, ref S[2428])) ? J.M(t260, N.startsWith, ref S[2429], "road-") : default(Val))) ? (Val)("A wind road") : placeName_264(J.Get(G_190, N.level, ref S[2430])))), " &nbsp;&middot;&nbsp; ", playTime_265()));
_ = J.Set(J.Get(M_ui.ui_16, N.pause, ref S[2432]), N.sel, ref S[2433], sel_625);
_ = J.M(M_ui.ui_16, N.drawPause, ref S[2434]);
return default(Val);
}
public static Val openSlot_270(Val n_626, bool play_627) { _ = J.M(Lib.g_localStorage, N.setItem, ref S[2435], SLOT_KEY_158, n_626);
if (play_627) { _ = J.M(Lib.g_sessionStorage, N.setItem, ref S[2436], "wispwild-begin", "1");
}
_ = J.M(Lib.g_location, N.reload, ref S[2437]);
return default(Val);
}
public static Val titleFace_271() { Val pl_628 = default(Val);
pl_628 = J.Get(G_190, N.player, ref S[2438]);
double y0_629 = J.Gn(pl_628, N.yaw, ref S[2439]);
double high_630(Val y_633) { _ = J.Set(pl_628, N.yaw, ref S[2440], y_633);
double m_634 = 0d;
{ Arr t262 = (kept141 ??= J.It(J.A(0d, 12d, 36d))); for (int it262 = 0; it262 < t262.n; it262++) { Val t_635 = t262.a[it262];
{ _ = J.Set(TITLE_269, N.h, ref S[2441], Val.Null);
_ = titleView_272(t_635);
_ = (m_634 = Lib.Max(m_634, J.N(J.Get(TITLE_269, N.h, ref S[2442]))));
} } }
return m_634;
}
Val best_631 = (Val)(y0_629);
double b_632 = high_630((Val)(y0_629));
if ((b_632 > 6d)) { { Arr t263 = (kept142 ??= J.It(J.A(0.7d, (-0.7d), 1.4d, (-1.4d), 2.1d, (-2.1d), 2.8d))); for (int it263 = 0; it263 < t263.n; it263++) { Val d_636 = t263.a[it263];
{ double h_637 = high_630(J.Add((Val)(y0_629), d_636));
if ((h_637 < (b_632 - 0.3d))) { _ = (b_632 = h_637);
_ = (best_631 = J.Add((Val)(y0_629), d_636));
}
} } }
}
_ = J.Set(pl_628, N.yaw, ref S[2443], best_631);
_ = J.Set(TITLE_269, N.h, ref S[2444], Val.Null);
return default(Val);
}
public static Val titleView_272(Val t_638) { Val p_639 = default(Val);
Val pos_642 = default(Val);
if (!J.T(J.Get(TITLE_269, N.faced, ref S[2445]))) { _ = J.Set(TITLE_269, N.faced, ref S[2446], true);
_ = titleFace_271();
}
p_639 = J.Get(J.Get(G_190, N.player, ref S[2447]), N.pos, ref S[2448]);
double a_640 = ((J.Gn(J.Get(G_190, N.player, ref S[2449]), N.yaw, ref S[2450]) + 0.25d) + (Lib.Sin((J.N(t_638) * 0.13d)) * 0.55d));
double R_641 = (5.4d + (Lib.Sin((J.N(t_638) * 0.09d)) * 0.5d));
pos_642 = (Val)new Three.Vector3((J.Xn(p_639, ref S[2451]) + (Lib.Sin(a_640) * R_641)), 0d, (J.Zn(p_639, ref S[2452]) + (Lib.Cos(a_640) * R_641)));
bool clear_643(double h_648) { { double i_649 = 1d;
for (; (i_649 <= 14d); i_649++) { { double f_650 = (i_649 / 14d);
double x_651 = (J.Xn(p_639, ref S[2453]) + ((J.Xn(pos_642, ref S[2454]) - J.Xn(p_639, ref S[2455])) * f_650));
double z_652 = (J.Zn(p_639, ref S[2456]) + ((J.Zn(pos_642, ref S[2457]) - J.Zn(p_639, ref S[2458])) * f_650));
double y_653 = ((J.Yn(p_639, ref S[2459]) + 1.4d) + ((h_648 - 1.4d) * f_650));
if ((y_653 < (M_world.groundAt_137(x_651, z_652, (y_653 + 2d)) + 0.4d))) { return false;
}
{ Arr t264 = J.It(J.Get(G_190, N.platforms, ref S[2460])); for (int it264 = 0; it264 < t264.n; it264++) { Val q_654 = t264.a[it264];
{ if ((((J.T(J.Get(q_654, N.solid, ref S[2461])) && (J.N(J.Get(q_654, N.bottom, ref S[2464])) > (J.Yn(p_639, ref S[2465]) + 1.6d))) && (y_653 > (J.N(J.Get(q_654, N.bottom, ref S[2467])) - 0.7d))) && ((Math.Pow((x_651 - J.Xn(q_654, ref S[2471])), 2d) + Math.Pow((z_652 - J.Zn(q_654, ref S[2472])), 2d)) < Math.Pow((J.Gn(q_654, N.r, ref S[2473]) + 0.7d), 2d)))) { return false;
}
} } }
{ Arr t265 = J.It(M_world.colliders_146); for (int it265 = 0; it265 < t265.n; it265++) { Val c_655 = t265.a[it265];
{ Val r_656 = J.Add(J.Add((J.NN(out Val t266, J.Get(c_655, N.cr, ref S[2474])) ? t266 : J.Get(c_655, N.r, ref S[2475])), (Val)(0.9d)), (Val)(((f_650 * f_650) * 3.5d)));
if (((y_653 < J.N(J.Add((J.NN(out Val t268, J.Get(c_655, N.ctop, ref S[2478])) ? t268 : J.Get(c_655, N.top, ref S[2479])), (Val)(1.5d)))) && ((Math.Pow((x_651 - J.Xn(c_655, ref S[2482])), 2d) + Math.Pow((z_652 - J.Zn(c_655, ref S[2483])), 2d)) < (J.N(r_656) * J.N(r_656))))) { return false;
}
} } }
} } }
return true;
}
double h_644 = 1.7d;
while (((h_644 < 16d) && !clear_643(h_644))) { _ = (h_644 += ((h_644 < 5d) ? 0.8d : 1.5d));
}
_ = J.Set(TITLE_269, N.h, ref S[2488], (J.Same(J.Get(TITLE_269, N.h, ref S[2484]), Val.Null) ? (Val)(h_644) : J.Add(J.Get(TITLE_269, N.h, ref S[2485]), (Val)(((h_644 - J.N(J.Get(TITLE_269, N.h, ref S[2486]))) * Lib.Min(1d, ((J.T(out double t269, J.Gn(G_190, N.dtLast, ref S[2487])) ? t269 : 0.016d) * 1.2d)))))));
_ = J.Set(pos_642, N.y, ref S[2494], Lib.Max(J.N(J.Add(J.Y(p_639, ref S[2489]), J.Get(TITLE_269, N.h, ref S[2490]))), (M_world.groundAt_137(J.Xn(pos_642, ref S[2491]), J.Zn(pos_642, ref S[2492]), (J.Yn(p_639, ref S[2493]) + 20d)) + 1.1d)));
double fx_645 = (-Lib.Sin(a_640));
double fz_646 = (-Lib.Cos(a_640));
Val at_647 = (Val)new Three.Vector3((J.Xn(p_639, ref S[2495]) + (fz_646 * 1.75d)), (J.Yn(p_639, ref S[2496]) + 1.15d), (J.Zn(p_639, ref S[2497]) - (fx_645 * 1.75d)));
return J.Set(TITLE_269, N.view, ref S[2498], J.O(L38, pos_642, at_647));
}
public static Val saveLine_273(Val p226_0) { Val s_657 = J.Def(p226_0) ? p226_0 : J.Get(G_190, N.state, ref S[2499]);
double hearts_658 = J.Len(J.M(Lib.Object_values(ISLE_191), N.filter, ref S[2500], J.F1((_227, i_663) => J.GetK(s_657, J.Get(i_663, N.flag, ref S[2501])))));
double worlds_659 = (1d + J.Len(J.M((Val)J.A0().Add("cinder").AddAll(M_world.SOLO_64), N.filter, ref S[2502], J.F1((_228, w_664) => (J.NN(out Val t270, J.Get(s_657, N.wonders, ref S[2503])) ? J.GetK(t270, w_664) : default(Val))))));
double m_660 = Lib.Round(((J.T(out double t271, J.Gn(s_657, N.playSecs, ref S[2504])) ? t271 : 0d) / 60d));
string time_661 = ((m_660 >= 60d) ? string.Concat(J.S(Math.Floor((m_660 / 60d))), " h ", J.S((m_660 % 60d)), " min") : string.Concat(J.S(m_660), " min"));
Val at_662 = (J.T(J.GetK(ISLE_191, J.Get(s_657, N.checkpoint, ref S[2505]))) ? J.Get(J.GetK(ISLE_191, J.Get(s_657, N.checkpoint, ref S[2506])), N.name, ref S[2507]) : (J.Eq(J.Get(s_657, N.checkpoint, ref S[2508]), (Val)("arena")) ? (Val)("Hushpeak") : (J.Eq(J.Get(s_657, N.checkpoint, ref S[2509]), (Val)("spire")) ? (Val)("The Windward Spire") : (J.Eq(J.Get(s_657, N.checkpoint, ref S[2510]), (Val)("sun")) ? (Val)("The Sun") : ((J.Eq(J.Get(s_657, N.checkpoint, ref S[2511]), (Val)("wick")) || J.Eq(J.Get(s_657, N.checkpoint, ref S[2512]), (Val)("reed"))) ? J.Get(J.GetK(M_levels.LOOK_15, J.Get(s_657, N.checkpoint, ref S[2513])), N.name, ref S[2514]) : (Val)("Lantern Rest"))))));
return J.M(J.M(J.A(at_662, (J.T(hearts_658) ? (Val)(string.Concat(J.S(hearts_658), " heart", ((hearts_658 > 1d) ? "s" : ""), " awake")) : Val.Null), ((worlds_659 > 1d) ? (Val)(string.Concat(J.S(worlds_659), " worlds")) : Val.Null), time_661), N.filter, ref S[2515], Lib.g_Boolean), N.join, ref S[2516], " &nbsp;&middot;&nbsp; ");
}
public static Val titleList_275(Val list_665, double sel_666) { _ = J.Set(TITLE_269, N.list, ref S[2517], list_665);
_ = J.Set(TITLE_269, N.sel, ref S[2518], sel_666);
_ = J.Set(TITLE_269, N.sure, ref S[2519], false);
return default(Val);
}
public static Val slotItem_276(Val n_667) { Val sv_668 = default(Val);
Val L_669 = default(Val);
sv_668 = ((J.Eq(n_667, slot_163) && J.T(J.Len(J.Get(J.Get(G_190, N.state, ref S[2520]), N.wisps, ref S[2521])))) ? J.Get(G_190, N.state, ref S[2522]) : readSlot_161(n_667));
L_669 = J.Get(TITLE_269, N.list, ref S[2523]);
Val sure_670 = (J.T(out Val t272, J.Get(TITLE_269, N.sure, ref S[2524])) ? (Val)(J.Eq(J.Get(TITLE_269, N.sel, ref S[2525]), (Val)((J.N(n_667) - 1d)))) : t272);
return J.O(L39, (J.T(sure_670) ? string.Concat((J.Eq(L_669, (Val)("new")) ? "Replace" : "Erase"), " Save ", J.S(n_667), "? Press again") : string.Concat("Save ", J.S(n_667))), (J.T(sure_670) ? (Val)("It will be gone for good") : (J.T(sv_668) ? saveLine_273(sv_668) : (Val)((J.Eq(L_669, (Val)("saves")) ? "Empty. Start a new journey here" : "Empty")))), (!J.T(sv_668) && !J.Eq(L_669, (Val)("saves"))), J.F0((_231) => { if (J.Eq(L_669, (Val)("saves"))) { return ((J.Eq(n_667, slot_163) && J.T(sv_668)) ? startPlay_282() : openSlot_270(n_667, true));
}
if (!J.T(sv_668)) { return default(Val);
}
if (!J.T(J.Get(TITLE_269, N.sure, ref S[2526]))) { _ = J.Set(TITLE_269, N.sure, ref S[2527], true);
return default(Val);
}
_ = J.M(Lib.g_localStorage, N.removeItem, ref S[2528], slotKey_160(n_667));
if (J.Eq(L_669, (Val)("new"))) { _ = openSlot_270(n_667, true);
} else if (J.Eq(n_667, slot_163)) { _ = J.M(Lib.g_location, N.reload, ref S[2529]);
} else { _ = titleList_275((Val)("saves"), (J.N(n_667) - 1d));
}

return default(Val);
}));
}
public static Val titleItems_277() { bool has_671 = default(bool);
has_671 = (J.Len(J.Get(J.Get(G_190, N.state, ref S[2532]), N.wisps, ref S[2533])) > 0d);
double used_672 = J.Len(J.M(slotNums_162, N.filter, ref S[2534], J.F1((_233, n_673) => readSlot_161(n_673))));
if (J.T(J.Get(TITLE_269, N.list, ref S[2535]))) { return J.M((Val)J.A0().AddAll(J.M(slotNums_162, N.map, ref S[2536], slotItem_276_v)).Add((J.T(out Val t274, (J.T(out Val t275, (Val)(J.Eq(J.Get(TITLE_269, N.list, ref S[2537]), (Val)("saves")))) ? (Val)(used_672) : t275)) ? J.O(L25, "Erase a save", J.F0((_234) => titleList_275((Val)("erase"), 0d))) : t274)).Add(J.O(L25, "Back", titleBack_278_v)), N.filter, ref S[2538], Lib.g_Boolean);
}
return J.M(J.A((J.T(out Val t276, (Val)(has_671)) ? J.O(L40, "Continue", string.Concat("Save ", J.S(slot_163), " &nbsp;&middot;&nbsp; ", J.S(saveLine_273(default(Val)))), startPlay_282_v) : t276), J.O(L40, (has_671 ? "New journey" : "Begin"), ((has_671 && (used_672 < SLOTS_159)) ? (Val)("Your other saves are kept") : Val.Null), J.F0((_235) => { if (!has_671) { return startPlay_282();
}
Val free_674 = J.M(slotNums_162, N.find, ref S[2539], J.F1((_236, n_675) => (Val)((!J.T(readSlot_161(n_675)) && !J.Eq(n_675, slot_163)))));
if (J.T(free_674)) { _ = openSlot_270(free_674, true);
} else { _ = titleList_275((Val)("new"), 0d);
}
return default(Val);
})), (J.T(out Val t278, (Val)(used_672)) ? J.O(L25, "Saves", J.F0((_237) => titleList_275((Val)("saves"), (J.N(slot_163) - 1d)))) : t278), J.O(L25, "Controls", J.F0((_238) => { _ = J.Set(TITLE_269, N.controls, ref S[2540], true);
_ = J.M(M_ui.ui_16, N.titleControls, ref S[2541], true);
return default(Val);
})), J.O(L40, string.Concat("Picture quality: ", J.S(J.At(QNAMES_168, quality_167))), "Low is smoothest. Changing it starts the game again.", J.F0((_239) => { _ = J.M(Lib.g_localStorage, N.setItem, ref S[2542], QUALITY_KEY_157, ((quality_167 + 1d) % 3d));
_ = J.M(Lib.g_location, N.reload, ref S[2543]);
return default(Val);
}))), N.filter, ref S[2544], Lib.g_Boolean);
}
public static Val titleBack_278() { if (J.Eq(J.Get(TITLE_269, N.list, ref S[2545]), (Val)("erase"))) { _ = titleList_275((Val)("saves"), SLOTS_159);
} else { _ = titleList_275(Val.Null, 0d);
_ = J.Set(TITLE_269, N.sel, ref S[2548], Lib.Max(0d, J.N(J.M(titleItems_277(), N.findIndex, ref S[2546], J.F1((_241, it_676) => (Val)(J.Eq(J.Get(it_676, N.label, ref S[2547]), (Val)("Saves"))))))));
}
return default(Val);
}
public static Val drawTitle_279() { Val s_677 = J.Get(G_190, N.state, ref S[2549]);
_ = J.Set(J.M(Lib.g_document, N.querySelector, ref S[2561], ".title-over"), N.textContent, ref S[2562], (J.T(J.Get(TITLE_269, N.list, ref S[2551])) ? J.GetK(ASK_274, J.Get(TITLE_269, N.list, ref S[2552])) : (J.T(J.Get(s_677, N.sunEnd, ref S[2553])) ? (Val)("good morning") : ((J.T(J.Get(s_677, N.heart3, ref S[2554])) && J.T(J.Get(G_190, N.story, ref S[2555]))) ? J.M(J.Get(J.GetK(M_story.CHAPTERS_13, J.Get(J.Get(G_190, N.story, ref S[2556]), N.ch, ref S[2557])), N.name, ref S[2558]), N.toLowerCase, ref S[2559]) : (Val)((J.T(J.Get(s_677, N.heart, ref S[2560])) ? "a world finding its light" : "a world waiting for its light"))))));
_ = J.Set(TITLE_269, N.items, ref S[2563], titleItems_277());
_ = J.Set(TITLE_269, N.sel, ref S[2566], Lib.Min(J.N(J.Get(TITLE_269, N.sel, ref S[2564])), (J.Len(J.Get(TITLE_269, N.items, ref S[2565])) - 1d)));
_ = J.M(M_ui.ui_16, N.titleMenu, ref S[2567], J.Get(TITLE_269, N.items, ref S[2568]), J.Get(TITLE_269, N.sel, ref S[2569]), pickTitle_280_v);
return default(Val);
}
public static Val pickTitle_280(Val i_678, Val go_679) { if ((!J.Eq(J.Get(G_190, N.mode, ref S[2570]), (Val)("title")) || J.T(J.Get(TITLE_269, N.controls, ref S[2571])))) { return default(Val);
}
if (!J.Eq(i_678, J.Get(TITLE_269, N.sel, ref S[2572]))) { _ = J.Set(TITLE_269, N.sel, ref S[2573], i_678);
_ = J.Set(TITLE_269, N.sure, ref S[2574], false);
_ = M_audio.sfx_20((Val)("ui"), 1d);
_ = drawTitle_279();
}
if (J.T(go_679)) { _ = M_audio.initAudio_11();
_ = M_audio.sfx_20((Val)("ui"), 1d);
_ = J.M(J.GetK(J.Get(TITLE_269, N.items, ref S[2575]), i_678), N.act, ref S[2576]);
if (J.Eq(J.Get(G_190, N.mode, ref S[2577]), (Val)("title"))) { _ = drawTitle_279();
}
}
return default(Val);
}
public static Val updateTitle_281(Val inp_680) { Val P_681 = J.Get(inp_680, N.pressed, ref S[2578]);
if (J.T(J.Get(TITLE_269, N.controls, ref S[2579]))) { if (((((J.T(J.Get(P_681, N.back, ref S[2580])) || J.T(J.Get(P_681, N.confirm, ref S[2581]))) || J.T(J.Get(P_681, N.jump, ref S[2582]))) || J.T(J.Get(P_681, N.pause, ref S[2583]))) || J.T(J.Get(P_681, N.dodge, ref S[2584])))) { _ = J.Set(TITLE_269, N.controls, ref S[2585], false);
_ = J.M(M_ui.ui_16, N.titleControls, ref S[2586], false);
_ = M_audio.sfx_20((Val)("ui"), 1d);
}
return default(Val);
}
double n_682 = J.Len(J.Get(TITLE_269, N.items, ref S[2587]));
if ((J.T(J.Get(P_681, N.down, ref S[2588])) || J.T(J.Get(P_681, N.up, ref S[2589])))) { _ = J.Set(TITLE_269, N.sel, ref S[2592], (J.N(J.Add(J.Get(TITLE_269, N.sel, ref S[2590]), (Val)((J.T(J.Get(P_681, N.down, ref S[2591])) ? 1d : (n_682 - 1d))))) % n_682));
_ = J.Set(TITLE_269, N.sure, ref S[2593], false);
_ = M_audio.sfx_20((Val)("ui"), 1d);
_ = drawTitle_279();
}
if (((J.T(J.Get(P_681, N.confirm, ref S[2594])) || J.T(J.Get(P_681, N.jump, ref S[2595]))) || J.T(J.Get(P_681, N.pause, ref S[2596])))) { _ = pickTitle_280(J.Get(TITLE_269, N.sel, ref S[2597]), (Val)(true));
}
if ((J.T(J.Get(P_681, N.back, ref S[2598])) && J.T(J.Get(TITLE_269, N.sure, ref S[2599])))) { _ = J.Set(TITLE_269, N.sure, ref S[2600], false);
_ = drawTitle_279();
} else if ((J.T(J.Get(P_681, N.back, ref S[2601])) && J.T(J.Get(TITLE_269, N.list, ref S[2602])))) { _ = M_audio.sfx_20((Val)("ui"), 1d);
_ = titleBack_278();
_ = drawTitle_279();
}

return default(Val);
}
public static Val startPlay_282() { _ = J.Set(G_190, N.camView, ref S[2603], Val.Null);
_ = J.Set(G_190, N.titleBlend, ref S[2605], (J.T(J.Get(TITLE_269, N.view, ref S[2604])) ? 1d : 0d));
_ = J.M(M_ui.ui_16, N.titleControls, ref S[2606], false);
_ = M_audio.initAudio_11();
_ = J.Set(G_190, N.mode, ref S[2607], "play");
_ = J.M(M_ui.ui_16, N.hideTitle, ref S[2608]);
_ = J.M(M_ui.ui_16, N.showHud, ref S[2609], true);
_ = J.Set(cam_200, N.idle, ref S[2610], 0d);
_ = M_audio.sfx_20((Val)("wisp"), 1d);
Val s_683 = J.Get(G_190, N.state, ref S[2611]);
if (J.Eq(J.Get(s_683, N.checkpoint, ref S[2612]), (Val)("cinder"))) { _ = J.M(M_ui.ui_16, N.objective, ref S[2613], (J.T(J.Get(s_683, N.heart6, ref S[2614])) ? "The Glass Heart is awake. Roads of hot air lead west, east and north." : string.Concat("Seal the three ash vents of Cinderglass &nbsp; ", J.S(sum_194(J.Get(J.Get(s_683, N.cinder, ref S[2615]), N.vents, ref S[2616]))), " / 3")), 10d);
} else if (J.Eq(J.Get(s_683, N.checkpoint, ref S[2617]), (Val)("span"))) { _ = J.M(M_ui.ui_16, N.objective, ref S[2618], (J.T(J.Get(s_683, N.heart32, ref S[2619])) ? "Spanfell is awake" : string.Concat("Light the three beacons of Spanfell &nbsp; ", J.S(sum_194(J.Get(J.Get(s_683, N.span, ref S[2620]), N.lamps, ref S[2621]))), " / 3")), 10d);
} else if (J.Eq(J.Get(s_683, N.checkpoint, ref S[2622]), (Val)("gliss"))) { _ = J.M(M_ui.ui_16, N.objective, ref S[2623], (J.T(J.Get(s_683, N.heart34, ref S[2624])) ? "Glissmere is awake" : string.Concat("Light the three frost lanterns of Glissmere &nbsp; ", J.S(sum_194(J.Get(J.Get(s_683, N.gliss, ref S[2625]), N.lamps, ref S[2626]))), " / 3")), 10d);
} else if (J.Eq(J.Get(s_683, N.checkpoint, ref S[2627]), (Val)("mum"))) { _ = J.M(M_ui.ui_16, N.objective, ref S[2628], (J.T(J.Get(s_683, N.heart33, ref S[2629])) ? "Mummerfold is awake" : string.Concat("Light the three stage lanterns of Mummerfold &nbsp; ", J.S(sum_194(J.Get(J.Get(s_683, N.mum, ref S[2630]), N.lamps, ref S[2631]))), " / 3")), 10d);
} else if (J.Eq(J.Get(s_683, N.checkpoint, ref S[2632]), (Val)("sway"))) { _ = J.M(M_ui.ui_16, N.objective, ref S[2633], (J.T(J.Get(s_683, N.heart31, ref S[2634])) ? "Swaybough is awake" : string.Concat("Light the three canopy lanterns of Swaybough &nbsp; ", J.S(sum_194(J.Get(J.Get(s_683, N.sway, ref S[2635]), N.lamps, ref S[2636]))), " / 3")), 10d);
} else if (J.Eq(J.Get(s_683, N.checkpoint, ref S[2637]), (Val)("slip"))) { _ = J.M(M_ui.ui_16, N.objective, ref S[2638], (J.T(J.Get(s_683, N.heart30, ref S[2639])) ? "Slipdale is awake" : string.Concat("Light the three kilns of Slipdale &nbsp; ", J.S(sum_194(J.Get(J.Get(s_683, N.slip, ref S[2640]), N.lamps, ref S[2641]))), " / 3")), 10d);
} else if (J.Eq(J.Get(s_683, N.checkpoint, ref S[2642]), (Val)("lode"))) { _ = J.M(M_ui.ui_16, N.objective, ref S[2643], (J.T(J.Get(s_683, N.heart29, ref S[2644])) ? "Lodemoor is awake" : string.Concat("Light the three beacons of Lodemoor &nbsp; ", J.S(sum_194(J.Get(J.Get(s_683, N.lode, ref S[2645]), N.lamps, ref S[2646]))), " / 3")), 10d);
} else if (J.Eq(J.Get(s_683, N.checkpoint, ref S[2647]), (Val)("trun"))) { _ = J.M(M_ui.ui_16, N.objective, ref S[2648], (J.T(J.Get(s_683, N.heart28, ref S[2649])) ? "Trundlewick is awake" : string.Concat("Light the three beacons of Trundlewick &nbsp; ", J.S(sum_194(J.Get(J.Get(s_683, N.trun, ref S[2650]), N.lamps, ref S[2651]))), " / 3")), 10d);
} else if (J.Eq(J.Get(s_683, N.checkpoint, ref S[2652]), (Val)("wool"))) { _ = J.M(M_ui.ui_16, N.objective, ref S[2653], (J.T(J.Get(s_683, N.heart27, ref S[2654])) ? "Woolbright is awake" : string.Concat("Light the three beacons of Woolbright &nbsp; ", J.S(sum_194(J.Get(J.Get(s_683, N.wool, ref S[2655]), N.lamps, ref S[2656]))), " / 3")), 10d);
} else if (J.Eq(J.Get(s_683, N.checkpoint, ref S[2657]), (Val)("weir"))) { _ = J.M(M_ui.ui_16, N.objective, ref S[2658], (J.T(J.Get(s_683, N.heart26, ref S[2659])) ? "Weirholm is awake" : string.Concat("Light the three beacons of Weirholm &nbsp; ", J.S(sum_194(J.Get(J.Get(s_683, N.weir, ref S[2660]), N.lamps, ref S[2661]))), " / 3")), 10d);
} else if (J.Eq(J.Get(s_683, N.checkpoint, ref S[2662]), (Val)("tind"))) { _ = J.M(M_ui.ui_16, N.objective, ref S[2663], (J.T(J.Get(s_683, N.heart25, ref S[2664])) ? "Tinderfell is awake" : string.Concat("Light the three beacons of Tinderfell &nbsp; ", J.S(sum_194(J.Get(J.Get(s_683, N.tind, ref S[2665]), N.lamps, ref S[2666]))), " / 3")), 10d);
} else if (J.Eq(J.Get(s_683, N.checkpoint, ref S[2667]), (Val)("year"))) { _ = J.M(M_ui.ui_16, N.objective, ref S[2668], (J.T(J.Get(s_683, N.heart24, ref S[2669])) ? "Yearwood is awake" : string.Concat("Light the three beacons of Yearwood &nbsp; ", J.S(sum_194(J.Get(J.Get(s_683, N.year, ref S[2670]), N.lamps, ref S[2671]))), " / 3")), 10d);
} else if (J.Eq(J.Get(s_683, N.checkpoint, ref S[2672]), (Val)("ring"))) { _ = J.M(M_ui.ui_16, N.objective, ref S[2673], (J.T(J.Get(s_683, N.heart23, ref S[2674])) ? "Ringwold is awake" : string.Concat("Light the three beacons of Ringwold &nbsp; ", J.S(sum_194(J.Get(J.Get(s_683, N.ring, ref S[2675]), N.lamps, ref S[2676]))), " / 3")), 10d);
} else if (J.Eq(J.Get(s_683, N.checkpoint, ref S[2677]), (Val)("roll"))) { _ = J.M(M_ui.ui_16, N.objective, ref S[2678], (J.T(J.Get(s_683, N.heart22, ref S[2679])) ? "Tumbledown is awake" : string.Concat("Ring the three gongs of Tumbledown &nbsp; ", J.S(sum_194(J.Get(J.Get(s_683, N.roll, ref S[2680]), N.gongs, ref S[2681]))), " / 3")), 10d);
} else if (J.Eq(J.Get(s_683, N.checkpoint, ref S[2682]), (Val)("tee"))) { _ = J.M(M_ui.ui_16, N.objective, ref S[2683], (J.T(J.Get(s_683, N.heart21, ref S[2684])) ? "Teeterfall is awake" : string.Concat("Light the three brass lamps of Teeterfall &nbsp; ", J.S(sum_194(J.Get(J.Get(s_683, N.tee, ref S[2685]), N.lamps, ref S[2686]))), " / 3")), 10d);
} else if (J.Eq(J.Get(s_683, N.checkpoint, ref S[2687]), (Val)("bub"))) { _ = J.M(M_ui.ui_16, N.objective, ref S[2688], (J.T(J.Get(s_683, N.heart20, ref S[2689])) ? "Bubblemere is awake" : string.Concat("Light the three pearl lamps of Bubblemere &nbsp; ", J.S(sum_194(J.Get(J.Get(s_683, N.bub, ref S[2690]), N.lamps, ref S[2691]))), " / 3")), 10d);
} else if (J.Eq(J.Get(s_683, N.checkpoint, ref S[2692]), (Val)("cap"))) { _ = J.M(M_ui.ui_16, N.objective, ref S[2693], (J.T(J.Get(s_683, N.heart19, ref S[2694])) ? "Capwood is awake" : string.Concat("Light the three glowcaps of Capwood &nbsp; ", J.S(sum_194(J.Get(J.Get(s_683, N.cap, ref S[2695]), N.lamps, ref S[2696]))), " / 3")), 10d);
} else if (J.Eq(J.Get(s_683, N.checkpoint, ref S[2697]), (Val)("echo"))) { _ = J.M(M_ui.ui_16, N.objective, ref S[2698], (J.T(J.Get(s_683, N.heart18, ref S[2699])) ? "Echovale is awake" : string.Concat("Light the three echo lamps of Echovale &nbsp; ", J.S(sum_194(J.Get(J.Get(s_683, N.echo, ref S[2700]), N.lamps, ref S[2701]))), " / 3")), 10d);
} else if (J.Eq(J.Get(s_683, N.checkpoint, ref S[2702]), (Val)("prism"))) { _ = J.M(M_ui.ui_16, N.objective, ref S[2703], (J.T(J.Get(s_683, N.heart17, ref S[2704])) ? "Prismhold is awake" : string.Concat("Light the three prism lamps of Prismhold &nbsp; ", J.S(sum_194(J.Get(J.Get(s_683, N.prism, ref S[2705]), N.lamps, ref S[2706]))), " / 3")), 10d);
} else if (J.Eq(J.Get(s_683, N.checkpoint, ref S[2707]), (Val)("storm"))) { _ = J.M(M_ui.ui_16, N.objective, ref S[2708], (J.T(J.Get(s_683, N.heart16, ref S[2709])) ? "Stormcrest is awake" : string.Concat("Strike the three lightning rods of Stormcrest &nbsp; ", J.S(sum_194(J.Get(J.Get(s_683, N.storm, ref S[2710]), N.rods, ref S[2711]))), " / 3")), 10d);
} else if (J.Eq(J.Get(s_683, N.checkpoint, ref S[2712]), (Val)("dune"))) { _ = J.M(M_ui.ui_16, N.objective, ref S[2713], (J.T(J.Get(s_683, N.heart15, ref S[2714])) ? "Dunereach is awake" : string.Concat("Wake the three sundials of Dunereach &nbsp; ", J.S(sum_194(J.Get(J.Get(s_683, N.dune, ref S[2715]), N.dials, ref S[2716]))), " / 3")), 10d);
} else if (J.Eq(J.Get(s_683, N.checkpoint, ref S[2717]), (Val)("moon"))) { _ = J.M(M_ui.ui_16, N.objective, ref S[2718], (J.T(J.Get(s_683, N.heart14, ref S[2719])) ? "Hollowmoon is awake" : string.Concat("Light the three moon beacons &nbsp; ", J.S(sum_194(J.Get(J.Get(s_683, N.moon, ref S[2720]), N.beacons, ref S[2721]))), " / 3")), 10d);
} else if (J.Eq(J.Get(s_683, N.checkpoint, ref S[2722]), (Val)("bloom"))) { _ = J.M(M_ui.ui_16, N.objective, ref S[2723], (J.T(J.Get(s_683, N.heart13, ref S[2724])) ? "Bloomreach is awake" : string.Concat("Open the three sunflowers of Bloomreach &nbsp; ", J.S(sum_194(J.Get(J.Get(s_683, N.bloom, ref S[2725]), N.flowers, ref S[2726]))), " / 3")), 10d);
} else if (J.Eq(J.Get(s_683, N.checkpoint, ref S[2727]), (Val)("tide"))) { _ = J.M(M_ui.ui_16, N.objective, ref S[2728], (J.T(J.Get(s_683, N.heart12, ref S[2729])) ? "Tidewell is awake" : string.Concat("Sound the three conch shrines of Tidewell &nbsp; ", J.S(sum_194(J.Get(J.Get(s_683, N.tide, ref S[2730]), N.shrines, ref S[2731]))), " / 3")), 10d);
} else if (J.Eq(J.Get(s_683, N.checkpoint, ref S[2732]), (Val)("clock"))) { _ = J.M(M_ui.ui_16, N.objective, ref S[2733], (J.T(J.Get(s_683, N.heart11, ref S[2734])) ? "Clockroot is awake" : string.Concat("Wind the three clocks of Clockroot &nbsp; ", J.S(sum_194(J.Get(J.Get(s_683, N.clock, ref S[2735]), N.clocks, ref S[2736]))), " / 3")), 10d);
} else if (J.Eq(J.Get(s_683, N.checkpoint, ref S[2737]), (Val)("rime"))) { _ = J.M(M_ui.ui_16, N.objective, ref S[2738], (J.T(J.Get(s_683, N.heart10, ref S[2739])) ? "Rimehollow is awake" : string.Concat("Light the three watchfires of Rimehollow &nbsp; ", J.S(sum_194(J.Get(J.Get(s_683, N.rime, ref S[2740]), N.fires, ref S[2741]))), " / 3")), 10d);
} else if (J.T(J.M(M_world.CINDER_ISLES_34, N.includes, ref S[2742], J.Get(s_683, N.checkpoint, ref S[2743])))) { Val id_684 = J.Get(s_683, N.checkpoint, ref S[2744]);
Val key_685 = J.GetK(J.O(L41, "forge", "bells", "nests"), id_684);
_ = J.M(M_ui.ui_16, N.objective, ref S[2745], (J.T(J.GetK(s_683, J.Get(J.GetK(ISLE_191, id_684), N.flag, ref S[2746]))) ? string.Concat(J.S(J.Get(J.GetK(ISLE_191, id_684), N.name, ref S[2747])), " is awake") : string.Concat(J.S(J.Get(J.GetK(ISLE_191, id_684), N.goal, ref S[2748])), " &nbsp; ", J.S(sum_194(J.GetK(J.Get(s_683, N.cisles, ref S[2749]), key_685))), " / 3")), 10d);
} else if (!J.T(J.Len(J.Get(s_683, N.wisps, ref S[2750])))) { _ = J.M(M_ui.ui_16, N.objective, ref S[2751], "Something is glowing near the tent", 12d);
_ = J.M(M_ui.ui_16, N.hint, ref S[2752], "<span class=\"btn\">LS</span> move (click it to sprint) &nbsp; <span class=\"btn\">RS</span> look around &nbsp; <span class=\"btn a\">A</span> jump &nbsp; <span class=\"btn b\">B</span> dodge", 12d);
} else if (!J.T(J.Get(s_683, N.heart, ref S[2753]))) { _ = J.M(M_ui.ui_16, N.objective, ref S[2754], "Take the last flame from the top of Emberfall's tower", 9d);
} else if ((J.T(J.Get(s_683, N.heart5, ref S[2755])) && !J.T(J.Get(s_683, N.heart3, ref S[2756])))) { _ = J.M(M_ui.ui_16, N.objective, ref S[2757], (J.T(J.Get(J.Get(s_683, N.seen, ref S[2758]), N.hush, ref S[2759])) ? "Climb Hushpeak and face what swallowed the light" : "The lantern has found the last isle. Talk to Sable."), 10d);
} else if ((J.T(J.Get(s_683, N.heart2, ref S[2760])) && !J.T(J.Get(s_683, N.heart5, ref S[2761])))) { string id_686 = (J.T(J.Get(s_683, N.heart4, ref S[2762])) ? "dusk" : "gale");
_ = J.M(M_ui.ui_16, N.objective, ref S[2763], (J.T(J.GetK(J.Get(s_683, N.seen, ref S[2764]), id_686)) ? J.S(J.Get(J.GetK(ISLE_191, id_686), N.goal, ref S[2765])) : "The lantern has found another isle. Talk to Sable."), 10d);
} else if ((J.T(J.M(J.Get(s_683, N.wisps, ref S[2766]), N.includes, ref S[2767], "tide")) && !J.T(J.Get(s_683, N.heart2, ref S[2768])))) { _ = J.M(M_ui.ui_16, N.objective, ref S[2769], J.Get(J.Get(ISLE_191, N.mist, ref S[2770]), N.goal, ref S[2771]), 9d);
}































return default(Val);
}
public static Val prepareShaders_283(Val tell_687) => Lib.Async(() => { Val seen_688 = default(Val);
Val w_690 = default(Val);
Val list_691 = default(Val);
seen_688 = Lib.New_Map();
Val waiting_689 = Lib.New_Set();
w_690 = M_world.worldKey_164(J.Get(G_190, N.level, ref S[2772]));
{ Arr t280 = J.It(J.Get(scene_171, N.children, ref S[2773])); for (int it280 = 0; it280 < t280.n; it280++) { Val root_695 = t280.a[it280];
{ Val lv_696 = J.Get(J.Get(root_695, N.userData, ref S[2774]), N.levels, ref S[2775]);
if ((J.T((J.NN(out Val t281, lv_696) ? (Val)(J.Len(t281)) : default(Val))) && !J.T(J.M(lv_696, N.some, ref S[2776], J.F1((_247, l_697) => (Val)(J.Eq(M_world.worldKey_164(l_697), w_690))))))) { continue;
}
_ = J.M(root_695, N.traverse, ref S[2777], J.F1((_248, o_698) => { if ((!(((J.T(J.Get(o_698, N.isMesh, ref S[2778])) || J.T(J.Get(o_698, N.isPoints, ref S[2779]))) || J.T(J.Get(o_698, N.isLine, ref S[2780]))) || J.T(J.Get(o_698, N.isSprite, ref S[2781]))) || !J.T(J.Get(o_698, N.material, ref S[2782])))) { return default(Val);
}
{ Arr t282 = J.It(J.M(J.A(), N.concat, ref S[2783], J.Get(o_698, N.material, ref S[2784]))); for (int it282 = 0; it282 < t282.n; it282++) { Val m_699 = t282.a[it282];
{ string k_700 = (((J.S(J.Get(m_699, N.uuid, ref S[2785])) + (J.T(J.Get(o_698, N.isInstancedMesh, ref S[2786])) ? "i" : "")) + (J.T(J.Get(o_698, N.isSkinnedMesh, ref S[2787])) ? "s" : "")) + (J.T(J.Get(o_698, N.receiveShadow, ref S[2788])) ? "r" : ""));
if (!J.T(J.M(seen_688, N.has, ref S[2789], k_700))) { _ = J.M(seen_688, N.set, ref S[2790], k_700, o_698);
}
} } }
return default(Val);
}));
} } }
list_691 = (Val)J.A0().AddAll(Lib.New_Set(J.M(seen_688, N.values, ref S[2791])));
Val part_692 = J.O(L42, J.F1((_249, f_701) => J.M(list_691, N.forEach, ref S[2792], f_701)), J.F0((self250) => { return default(Val);
}));
_ = J.M(renderer_170, N.setRenderTarget, ref S[2793], (J.T(composer_183) ? J.Get(composer_183, N.readBuffer, ref S[2794]) : Val.Null));
{ Arr t283 = J.It(J.M(renderer_170, N.compile, ref S[2795], part_692, camera_172, scene_171)); for (int it283 = 0; it283 < t283.n; it283++) { Val m_702 = t283.a[it283];
{ _ = J.M(waiting_689, N.add, ref S[2796], J.Get(J.M(J.Get(renderer_170, N.properties, ref S[2797]), N.get, ref S[2798], m_702), N.currentProgram, ref S[2799]));
} } }
_ = J.M(renderer_170, N.setRenderTarget, ref S[2800], Val.Null);
Val all_693 = J.Get(waiting_689, N.size, ref S[2801]);
double t0_694 = Lib.Now();
if (!J.T(J.Get(G_190, N.ready, ref S[2802]))) { _ = J.Set(REPORT_289, N.programs, ref S[2803], all_693);
}
if (!J.T(J.M(J.Get(renderer_170, N.extensions, ref S[2804]), N.get, ref S[2805], "KHR_parallel_shader_compile"))) { return default(Val);
}
while ((J.T(J.Get(waiting_689, N.size, ref S[2806])) && ((Lib.Now() - t0_694) < 180000d))) { { Arr t284 = J.It(waiting_689); for (int it284 = 0; it284 < t284.n; it284++) { Val p_703 = t284.a[it284];
{ if ((!J.T(p_703) || J.T(J.M(p_703, N.isReady, ref S[2807])))) { _ = J.M(waiting_689, N.delete, ref S[2808], p_703);
}
} } }
_ = J.C(tell_687, (1d - (J.N(J.Get(waiting_689, N.size, ref S[2809])) / J.N(all_693))), (J.N(all_693) - J.N(J.Get(waiting_689, N.size, ref S[2810]))), all_693);
_ = Lib.Await(Lib.New_Promise(J.F1((_251, r_704) => Lib.setTimeout(r_704, 30d))));
}
return default(Val);
});
public static Val worldSteps_287(Val w_705) { Val steps_706 = J.M(M_world.groundJobs_165(w_705), N.map, ref S[2811], J.F1((_253, q_707) => J.F0((_254) => M_world.makeGround_166(q_707))));
if (!J.T(J.M(begun_285, N.has, ref S[2812], w_705))) { Val take_710 = default(Val);
_ = J.M(begun_285, N.add, ref S[2813], w_705);
Val roots_708 = default(Val);
Val left_709 = J.M(things_286, N.filter, ref S[2814], J.F1((_255, o_711) => { Val lv_712 = J.Get(J.Get(o_711, N.userData, ref S[2815]), N.levels, ref S[2816]);
return (J.T(out Val t285, (Val)(!J.T((J.NN(out Val t286, lv_712) ? (Val)(J.Len(t286)) : default(Val))))) ? t285 : J.M(lv_712, N.some, ref S[2817], J.F1((_256, l_713) => (Val)(J.Eq(M_world.worldKey_164(l_713), w_705)))));
}));
take_710 = Lib.New_Set(left_709);
_ = (things_286 = J.M(things_286, N.filter, ref S[2818], J.F1((_257, o_714) => (Val)(!J.T(J.M(take_710, N.has, ref S[2819], o_714))))));
_ = (roots_708 = J.M(left_709, N.filter, ref S[2820], J.F1((_258, o_715) => (Val)(J.Eq(J.Get(o_715, N.parent, ref S[2821]), scene_171)))));
{ double i_716 = 0d;
for (; (i_716 < J.Len(roots_708)); _ = (i_716 += 60d)) { { Val part_717 = default(Val);
part_717 = J.M(roots_708, N.slice, ref S[2822], i_716, (i_716 + 60d));
_ = J.M(steps_706, N.push, ref S[2823], J.F0((_259) => M_soften.soften_27(part_717, quality_167, J.F1((_260, o_718) => M_world.levelAt_128(J.N(J.At(J.Get(J.Get(o_718, N.matrixWorld, ref S[2824]), N.elements, ref S[2825]), 12d)), J.N(J.At(J.Get(J.Get(o_718, N.matrixWorld, ref S[2826]), N.elements, ref S[2827]), 14d)), 25d)))));
} } }
_ = J.M(steps_706, N.push, ref S[2828], J.F0((_261) => { _ = M_dress.dress_47(G_190, scene_171, quality_167, w_705, J.M(J.Get(scene_171, N.children, ref S[2829]), N.filter, ref S[2830], J.F1((_262, o_719) => { Val lv_720 = J.Get(J.Get(o_719, N.userData, ref S[2831]), N.levels, ref S[2832]);
return (J.T(out Val t287, (Val)(!J.T((J.NN(out Val t288, lv_720) ? (Val)(J.Len(t288)) : default(Val))))) ? t287 : J.M(lv_720, N.some, ref S[2833], J.F1((_263, l_721) => (Val)(J.Eq(M_world.worldKey_164(l_721), w_705)))));
})));
if ((J.T((J.NN(out Val t289, J.GetK(G_190, w_705)) ? J.Get(t289, N.cols, ref S[2834]) : default(Val))) && J.Eq(w_705, (Val)("lode")))) { _ = J.Set(J.Get(G_190, N.lode, ref S[2836]), N.cols, ref S[2837], Val.Null);
}
return default(Val);
}));
}
{ Arr t291 = J.It(J.Get(M_world.world_161, N.grassJobs, ref S[2838])); for (int it291 = 0; it291 < t291.n; it291++) { Val j_722 = t291.a[it291];
{ if (J.Eq(J.Get(j_722, N.w, ref S[2839]), w_705)) { _ = J.M(steps_706, N.push, ref S[2840], J.F0((_264) => (Val)(M_world.growOne_167(w_705))));
}
} } }
return steps_706;
}
public static Val needWorld_288(Val level_723) { Val w_724 = default(Val);
w_724 = M_world.worldKey_164(level_723);
if ((!J.T(J.M(built_284, N.has, ref S[2841], w_724)) || J.T(J.M(J.Get(M_world.world_161, N.grassJobs, ref S[2842]), N.some, ref S[2843], J.F1((_266, j_725) => (Val)(J.Eq(J.Get(j_725, N.w, ref S[2844]), w_724))))))) { { Arr t292 = J.It(worldSteps_287(w_724)); for (int it292 = 0; it292 < t292.n; it292++) { Val s_726 = t292.a[it292];
{ _ = J.C(s_726);
} } }
_ = J.M(built_284, N.add, ref S[2845], w_724);
}
return default(Val);
}
public static Val report_290() { try { _ = J.M(Lib.g_localStorage, N.setItem, ref S[2846], "wispwild-report", Lib.JSON_stringify(REPORT_289));
} catch (System.Exception ) { }
return default(Val);
}
public static Val breathe_291() => Lib.New_Promise(J.F1((_269, r_727) => Lib.setTimeout(r_727, 0d)));
public static Val boot_292() => Lib.Async(() => { Val loader_744 = default(Val);
Val models_748 = default(Val);
Val assets_749 = default(Val);
double last_752 = default(double);
double fpsT_753 = default(double);
double frames_754 = default(double);
double low_755 = default(double);
bool tick_756 = default(bool);
bool steady_757 = default(bool);
double drawn_758 = default(double);
bool skip_759 = default(bool);
_ = resize_189();
_ = setupComposer_188();
_ = resize_189();
Val manager_742 = (Val)new Three.LoadingManager();
_ = J.Set(manager_742, N.onProgress, ref S[2848], J.F3((_271, _u_761, a_762, b_763) => J.M(M_ui.ui_16, N.loadProgress, ref S[2847], ((0.6d * J.N(a_762)) / J.N(b_763)))));
_ = J.Set(REPORT_289, N.at, ref S[2849], Lib.Date_now());
Val step_743(double f_764, string note_765) { _ = J.M(J.Get(REPORT_289, N.steps, ref S[2850]), N.push, ref S[2851], J.A(Lib.Round(Lib.Now()), J.M((Val)(note_765), N.replace, ref S[2852], "…", "")));
_ = report_290();
_ = J.M(M_ui.ui_16, N.loadProgress, ref S[2853], f_764, note_765);
return Lib.New_Promise(J.F1((_273, r_766) => Lib.setTimeout(r_766, 30d)));
}
loader_744 = (Val)new Three.GLTFLoader(manager_742);
Val get_745(string u_767) => J.M(loader_744, N.loadAsync, ref S[2854], u_767);
Val worldNames_746 = J.A("tree_single_A", "tree_single_B", "rock_single_A", "rock_single_B", "rock_single_C", "rock_single_D", "rock_single_E", "cloud_big", "cloud_small", "waterlily_A", "waterplant_A", "building_home_A_blue", "building_home_B_blue", "building_windmill_blue", "building_well_blue", "building_destroyed", "barrel", "crate_A_big", "tent", "flag_blue", "sack", "wheelbarrow");
Val t294 = Lib.Await(Lib.Promise_all((Val)J.A0().Add(get_745("assets/models/chars/Mage.glb")).AddAll(J.M(worldNames_746, N.map, ref S[2855], J.F1((_275, n_768) => get_745(string.Concat("assets/models/world/", J.S(n_768), ".gltf")))))));
Val mage_747 = J.At(t294, 0d);
models_748 = J.From(t294, 1);
assets_749 = J.Set(G_190, N.assets, ref S[2856], (Val)J.O0());
_ = Lib.Await(M_cast.loadCast_15(mage_747, renderer_170, quality_167));
_ = J.M(worldNames_746, N.forEach, ref S[2857], J.F2((_276, n_769, i_770) => { _ = J.SetK(assets_749, n_769, J.Get(J.GetK(models_748, i_770), N.scene, ref S[2858]));
if (!J.T(J.Get(M_shaders.DETAIL_8, N.on, ref S[2859]))) { _ = M_shaders.mattModel_10(J.GetK(assets_749, n_769));
}
return default(Val);
}));
_ = load_199();
if (J.T(J.M(params_156, N.get, ref S[2860], "fresh"))) { _ = J.Set(G_190, N.state, ref S[2861], freshState_195());
}
if (J.T(J.M(params_156, N.get, ref S[2862], "give"))) { _ = J.Set(J.Get(G_190, N.state, ref S[2866]), N.wisps, ref S[2867], ((J.N(J.M(params_156, N.get, ref S[2865], "give")) > 1d) ? J.A("ember", "gale", "terra", "tide") : J.A("ember", "gale", "terra")));
}
if ((J.N(J.M(params_156, N.get, ref S[2869], "awake")) > 1d)) { _ = Lib.Object_assign(J.Get(G_190, N.state, ref S[2870]), J.O(L43, J.A(1d, 1d, 1d), true));
}
if ((J.N(J.M(params_156, N.get, ref S[2872], "awake")) > 2d)) { _ = Lib.Object_assign(J.Get(G_190, N.state, ref S[2873]), J.O(L44, J.A(1d, 1d, 1d), true));
}
if ((J.N(J.M(params_156, N.get, ref S[2875], "awake")) > 3d)) { _ = Lib.Object_assign(J.Get(G_190, N.state, ref S[2876]), J.O(L45, J.A(1d, 1d, 1d), true));
}
if ((J.N(J.M(params_156, N.get, ref S[2878], "awake")) > 4d)) { _ = J.Set(J.Get(G_190, N.state, ref S[2880]), N.heart3, ref S[2881], true);
}
if (J.T(J.M(params_156, N.get, ref S[2882], "ship"))) { _ = Lib.Object_assign(J.Get(G_190, N.state, ref S[2883]), J.O(L46, (Val)J.O0().Spread(J.Get(J.Get(G_190, N.state, ref S[2884]), N.wonders, ref S[2885])).Put(N.cinder, 1d), 1d));
}
if (J.T(J.M(params_156, N.get, ref S[2886], "rime"))) { _ = Lib.Object_assign(J.Get(G_190, N.state, ref S[2887]), J.O(L46, (Val)J.O0().Spread(J.Get(J.Get(G_190, N.state, ref S[2888]), N.wonders, ref S[2889])).Put(N.cinder, 1d).Put(N.rime, 1d), 1d));
}
if (J.T(J.M(params_156, N.get, ref S[2890], "worlds"))) { _ = Lib.Object_assign(J.Get(G_190, N.state, ref S[2891]), J.O(L46, (Val)J.O0().Spread(J.Get(J.Get(G_190, N.state, ref S[2892]), N.wonders, ref S[2893])).Put(N.cinder, 1d).Put(N.rime, 1d).Put(N.clock, 1d).Put(N.tide, 1d).Put(N.bloom, 1d).Put(N.moon, 1d).Put(N.dune, 1d).Put(N.storm, 1d).Put(N.prism, 1d).Put(N.echo, 1d).Put(N.cap, 1d).Put(N.bub, 1d).Put(N.tee, 1d).Put(N.roll, 1d).Put(N.ring, 1d).Put(N.year, 1d).Put(N.tind, 1d).Put(N.weir, 1d).Put(N.wool, 1d).Put(N.trun, 1d).Put(N.lode, 1d).Put(N.slip, 1d).Put(N.sway, 1d).Put(N.span, 1d).Put(N.mum, 1d).Put(N.gliss, 1d), 1d));
}
if (J.T(J.M(params_156, N.get, ref S[2894], "cp"))) { _ = J.Set(J.Get(G_190, N.state, ref S[2897]), N.checkpoint, ref S[2898], J.M(params_156, N.get, ref S[2896], "cp"));
}
if (J.T(J.M(params_156, N.get, ref S[2899], "awake"))) { _ = Lib.Object_assign(J.Get(G_190, N.state, ref S[2900]), J.O(L47, J.A(1d, 1d, 1d), true, true));
}
_ = M_fx.initFx_16(scene_171);
_ = M_fx.setFxScale_17((J.N(Lib.g_innerHeight) * J.N(J.M(renderer_170, N.getPixelRatio, ref S[2901]))));
_ = Lib.Await(step_743(0.62d, "Raising the isles…"));
_ = M_world.buildWorld_169(scene_171, assets_749, quality_167);
_ = Lib.Await(step_743(0.68d, "Waking the creatures…"));
_ = J.Set(G_190, N.player, ref S[2902], J.New((Val)M_player.Player_29, mage_747));
_ = J.M(scene_171, N.add, ref S[2903], J.Get(J.Get(G_190, N.player, ref S[2904]), N.root, ref S[2905]));
_ = J.Set(G_190, N.motes, ref S[2906], J.New((Val)M_entities.Motes_48, scene_171));
_ = J.Set(G_190, N.spells, ref S[2907], J.New((Val)M_spells.Spells_24, G_190));
_ = M_entities.populate_95(G_190, assets_749, M_world.rng_19(99d));
_ = Lib.Await(step_743(0.72d, "Lighting the lamps…"));
{ Arr t298 = (kept143 ??= J.It(J.A("blossoms", "solved", "runBest"))); for (int it298 = 0; it298 < t298.n; it298++) { Val k_771 = t298.a[it298];
{ _ = J.SetK(J.Get(G_190, N.state, ref S[2910]), k_771, (J.T(out Val t300, J.GetK(J.Get(G_190, N.state, ref S[2909]), k_771)) ? t300 : (Val)J.O0()));
} } }
_ = J.Set(G_190, N.quests, ref S[2911], J.New((Val)M_quests.Quests_30, G_190));
_ = J.MN(J.Get(G_190, N.allLamps, ref S[2914]), N.push, ref S[2915], J.A0().AddAll(J.M(J.Get(G_190, N.quests, ref S[2912]), N.lights, ref S[2913])));
_ = J.Set(G_190, N.wonders, ref S[2916], J.New((Val)M_wonders.Wonders_29, G_190));
_ = J.MN(J.Get(G_190, N.allLamps, ref S[2919]), N.push, ref S[2920], J.A0().AddAll(J.M(J.Get(G_190, N.wonders, ref S[2917]), N.lights, ref S[2918])));
_ = J.Set(G_190, N.cinder, ref S[2921], J.New((Val)M_cinder.Cinder_31, G_190));
_ = J.Set(G_190, N.cisles, ref S[2922], J.New((Val)M_cisles.CIsles_46, G_190));
_ = J.MN(J.Get(G_190, N.allLamps, ref S[2925]), N.push, ref S[2926], J.A0().AddAll(J.M(J.Get(G_190, N.cisles, ref S[2923]), N.lights, ref S[2924])));
_ = J.Set(G_190, N.rime, ref S[2927], J.New((Val)M_rime.Rime_35, G_190));
_ = J.Set(G_190, N.clock, ref S[2928], J.New((Val)M_clock.Clock_25, G_190));
_ = J.Set(G_190, N.tide, ref S[2929], J.New((Val)M_tide.Tide_25, G_190));
_ = J.Set(G_190, N.guardians, ref S[2930], J.New((Val)M_guardians.Guardians_88, G_190));
_ = J.MN(J.Get(G_190, N.allLamps, ref S[2935]), N.push, ref S[2936], J.A0().AddAll(J.Get(J.Get(J.Get(J.Get(G_190, N.guardians, ref S[2931]), N.by, ref S[2932]), N.rime, ref S[2933]), N.bowls, ref S[2934])));
_ = J.Set(G_190, N.keepsakes, ref S[2937], J.New((Val)M_keepsakes.Keepsakes_13, G_190));
_ = J.Set(G_190, N.bloom, ref S[2938], J.New((Val)M_bloom.Bloom_24, G_190));
_ = J.Set(G_190, N.moon, ref S[2939], J.New((Val)M_moon.Moon_25, G_190));
_ = J.MN(J.Get(G_190, N.allLamps, ref S[2942]), N.push, ref S[2943], J.A0().AddAll(J.M(J.Get(G_190, N.moon, ref S[2940]), N.lights, ref S[2941])));
_ = J.Set(G_190, N.dune, ref S[2944], J.New((Val)M_dune.Dune_27, G_190));
_ = J.Set(G_190, N.storm, ref S[2945], J.New((Val)M_storm.Storm_32, G_190));
_ = J.Set(G_190, N.prism, ref S[2946], J.New((Val)M_prism.Prism_26, G_190));
_ = J.Set(G_190, N.echo, ref S[2947], J.New((Val)M_echo.Echo_22, G_190));
_ = J.Set(G_190, N.cap, ref S[2948], J.New((Val)M_cap.Cap_26, G_190));
_ = J.Set(G_190, N.bub, ref S[2949], J.New((Val)M_bub.Bub_25, G_190));
_ = J.Set(G_190, N.tee, ref S[2950], J.New((Val)M_tee.Tee_33, G_190));
_ = J.Set(G_190, N.roll, ref S[2951], J.New((Val)M_roll.Roll_32, G_190));
_ = J.Set(G_190, N.ring, ref S[2952], J.New((Val)M_ring.Ring_28, G_190));
_ = J.Set(G_190, N.year, ref S[2953], J.New((Val)M_year.Year_33, G_190));
_ = J.Set(G_190, N.tind, ref S[2954], J.New((Val)M_tind.Tind_40, G_190));
_ = J.Set(G_190, N.weir, ref S[2955], J.New((Val)M_weir.Weir_38, G_190));
_ = J.Set(G_190, N.wool, ref S[2956], J.New((Val)M_wool.Wool_41, G_190));
_ = J.Set(G_190, N.trun, ref S[2957], J.New((Val)M_trun.Trun_41, G_190));
_ = J.Set(G_190, N.lode, ref S[2958], J.New((Val)M_lode.Lode_33, G_190));
_ = J.Set(G_190, N.slip, ref S[2959], J.New((Val)M_slip.Slip_35, G_190));
_ = J.Set(G_190, N.sway, ref S[2960], J.New((Val)M_sway.Sway_42, G_190));
_ = J.Set(G_190, N.span, ref S[2961], J.New((Val)M_span.Span_41, G_190));
_ = J.Set(G_190, N.mum, ref S[2962], J.New((Val)M_mum.Mum_34, G_190));
_ = J.Set(G_190, N.gliss, ref S[2963], J.New((Val)M_gliss.Gliss_46, G_190));
_ = J.MN(J.Get(G_190, N.allLamps, ref S[3004]), N.push, ref S[3005], J.A0().AddAll(J.M(J.Get(G_190, N.gliss, ref S[2964]), N.lights, ref S[2965])).AddAll(J.M(J.Get(G_190, N.slip, ref S[2966]), N.lights, ref S[2967])).AddAll(J.M(J.Get(G_190, N.sway, ref S[2968]), N.lights, ref S[2969])).AddAll(J.M(J.Get(G_190, N.span, ref S[2970]), N.lights, ref S[2971])).AddAll(J.M(J.Get(G_190, N.mum, ref S[2972]), N.lights, ref S[2973])).AddAll(J.M(J.Get(G_190, N.lode, ref S[2974]), N.lights, ref S[2975])).AddAll(J.M(J.Get(G_190, N.trun, ref S[2976]), N.lights, ref S[2977])).AddAll(J.M(J.Get(G_190, N.wool, ref S[2978]), N.lights, ref S[2979])).AddAll(J.M(J.Get(G_190, N.weir, ref S[2980]), N.lights, ref S[2981])).AddAll(J.M(J.Get(G_190, N.tind, ref S[2982]), N.lights, ref S[2983])).AddAll(J.M(J.Get(G_190, N.year, ref S[2984]), N.lights, ref S[2985])).AddAll(J.M(J.Get(G_190, N.ring, ref S[2986]), N.lights, ref S[2987])).AddAll(J.M(J.Get(G_190, N.roll, ref S[2988]), N.lights, ref S[2989])).AddAll(J.M(J.Get(G_190, N.tee, ref S[2990]), N.lights, ref S[2991])).AddAll(J.M(J.Get(G_190, N.dune, ref S[2992]), N.lights, ref S[2993])).AddAll(J.M(J.Get(G_190, N.storm, ref S[2994]), N.lights, ref S[2995])).AddAll(J.M(J.Get(G_190, N.prism, ref S[2996]), N.lights, ref S[2997])).AddAll(J.M(J.Get(G_190, N.echo, ref S[2998]), N.lights, ref S[2999])).AddAll(J.M(J.Get(G_190, N.cap, ref S[3000]), N.lights, ref S[3001])).AddAll(J.M(J.Get(G_190, N.bub, ref S[3002]), N.lights, ref S[3003])));
_ = J.Set(G_190, N.sun, ref S[3006], J.New((Val)M_sun.Sun_32, G_190));
_ = J.MN(J.Get(G_190, N.allLamps, ref S[3009]), N.push, ref S[3010], J.A0().AddAll(J.M(J.Get(G_190, N.sun, ref S[3007]), N.lights, ref S[3008])));
_ = J.Set(G_190, N.extras, ref S[3039], J.A(J.Get(G_190, N.rime, ref S[3011]), J.Get(G_190, N.clock, ref S[3012]), J.Get(G_190, N.tide, ref S[3013]), J.Get(G_190, N.bloom, ref S[3014]), J.Get(G_190, N.moon, ref S[3015]), J.Get(G_190, N.dune, ref S[3016]), J.Get(G_190, N.storm, ref S[3017]), J.Get(G_190, N.prism, ref S[3018]), J.Get(G_190, N.echo, ref S[3019]), J.Get(G_190, N.cap, ref S[3020]), J.Get(G_190, N.bub, ref S[3021]), J.Get(G_190, N.tee, ref S[3022]), J.Get(G_190, N.roll, ref S[3023]), J.Get(G_190, N.ring, ref S[3024]), J.Get(G_190, N.year, ref S[3025]), J.Get(G_190, N.tind, ref S[3026]), J.Get(G_190, N.weir, ref S[3027]), J.Get(G_190, N.wool, ref S[3028]), J.Get(G_190, N.trun, ref S[3029]), J.Get(G_190, N.lode, ref S[3030]), J.Get(G_190, N.slip, ref S[3031]), J.Get(G_190, N.sway, ref S[3032]), J.Get(G_190, N.span, ref S[3033]), J.Get(G_190, N.mum, ref S[3034]), J.Get(G_190, N.gliss, ref S[3035]), J.Get(G_190, N.guardians, ref S[3036]), J.Get(G_190, N.keepsakes, ref S[3037]), J.Get(G_190, N.sun, ref S[3038])));
_ = J.Set(G_190, N.voyage, ref S[3040], J.New((Val)M_voyage.Voyage_21, G_190));
_ = J.Set(G_190, N.backdrop, ref S[3041], J.New((Val)M_backdrop.Backdrop_17, G_190, scene_171, sky_181, sunDir_173));
_ = J.M(J.Get(G_190, N.quests, ref S[3042]), N.restore, ref S[3043]);
_ = J.M(J.Get(G_190, N.wonders, ref S[3044]), N.restore, ref S[3045]);
_ = J.M(J.Get(G_190, N.cinder, ref S[3046]), N.restore, ref S[3047]);
_ = J.M(J.Get(G_190, N.cisles, ref S[3048]), N.restore, ref S[3049]);
{ Arr t301 = J.It(J.Get(G_190, N.extras, ref S[3050])); for (int it301 = 0; it301 < t301.n; it301++) { Val m_772 = t301.a[it301];
{ _ = J.M(m_772, N.restore, ref S[3051]);
} } }
_ = J.M(J.Get(G_190, N.voyage, ref S[3052]), N.restore, ref S[3053]);
{ Arr t302 = J.It(J.Get(G_190, N.caches, ref S[3054])); for (int it302 = 0; it302 < t302.n; it302++) { Val c_773 = t302.a[it302];
{ if (J.T(J.GetK(J.Get(J.Get(G_190, N.state, ref S[3055]), N.caches, ref S[3056]), J.Get(c_773, N.to, ref S[3057])))) { _ = J.Set(J.Get(J.Get(c_773, N.lid, ref S[3060]), N.rotation, ref S[3061]), N.x, ref S[3062], (-1.2d));
_ = J.Set(J.Get(J.Get(c_773, N.lid, ref S[3065]), N.position, ref S[3066]), N.z, ref S[3067], (-0.3d));
_ = J.Set(J.Get(c_773, N.glow, ref S[3069]), N.visible, ref S[3070], false);
}
} } }
_ = Lib.Await(step_743(0.76d, "Setting out the villages…"));
_ = J.Set(G_190, N.home, ref S[3071], J.New((Val)M_home.Home_23, G_190));
Val s_750 = J.Get(G_190, N.state, ref S[3072]);
_ = slotWisps_207();
_ = J.Set(J.Get(G_190, N.player, ref S[3075]), N.maxHp, ref S[3076], J.Get(s_750, N.maxHp, ref S[3074]));
_ = J.Set(J.Get(G_190, N.player, ref S[3079]), N.hp, ref S[3080], J.Get(s_750, N.maxHp, ref S[3078]));
_ = J.Set(G_190, N.heartOf, ref S[3140], (Val)J.O0().Put(N.main, J.Get(G_190, N.heart, ref S[3081])).Put(N.mist, J.Get(G_190, N.heart2, ref S[3082])).Put(N.gale, J.Get(G_190, N.heart4, ref S[3083])).Put(N.dusk, J.Get(G_190, N.heart5, ref S[3084])).Put(N.hush, J.Get(G_190, N.heart3, ref S[3085])).Put(N.cinder, J.Get(J.Get(G_190, N.cinder, ref S[3086]), N.heart, ref S[3087])).Spread(J.Get(J.Get(G_190, N.cisles, ref S[3088]), N.hearts, ref S[3089])).Put(N.rime, J.Get(J.Get(G_190, N.rime, ref S[3090]), N.heart, ref S[3091])).Put(N.clock, J.Get(J.Get(G_190, N.clock, ref S[3092]), N.heart, ref S[3093])).Put(N.tide, J.Get(J.Get(G_190, N.tide, ref S[3094]), N.heart, ref S[3095])).Put(N.bloom, J.Get(J.Get(G_190, N.bloom, ref S[3096]), N.heart, ref S[3097])).Put(N.moon, J.Get(J.Get(G_190, N.moon, ref S[3098]), N.heart, ref S[3099])).Put(N.dune, J.Get(J.Get(G_190, N.dune, ref S[3100]), N.heart, ref S[3101])).Put(N.storm, J.Get(J.Get(G_190, N.storm, ref S[3102]), N.heart, ref S[3103])).Put(N.prism, J.Get(J.Get(G_190, N.prism, ref S[3104]), N.heart, ref S[3105])).Put(N.echo, J.Get(J.Get(G_190, N.echo, ref S[3106]), N.heart, ref S[3107])).Put(N.cap, J.Get(J.Get(G_190, N.cap, ref S[3108]), N.heart, ref S[3109])).Put(N.bub, J.Get(J.Get(G_190, N.bub, ref S[3110]), N.heart, ref S[3111])).Put(N.tee, J.Get(J.Get(G_190, N.tee, ref S[3112]), N.heart, ref S[3113])).Put(N.roll, J.Get(J.Get(G_190, N.roll, ref S[3114]), N.heart, ref S[3115])).Put(N.ring, J.Get(J.Get(G_190, N.ring, ref S[3116]), N.heart, ref S[3117])).Put(N.year, J.Get(J.Get(G_190, N.year, ref S[3118]), N.heart, ref S[3119])).Put(N.tind, J.Get(J.Get(G_190, N.tind, ref S[3120]), N.heart, ref S[3121])).Put(N.weir, J.Get(J.Get(G_190, N.weir, ref S[3122]), N.heart, ref S[3123])).Put(N.wool, J.Get(J.Get(G_190, N.wool, ref S[3124]), N.heart, ref S[3125])).Put(N.trun, J.Get(J.Get(G_190, N.trun, ref S[3126]), N.heart, ref S[3127])).Put(N.lode, J.Get(J.Get(G_190, N.lode, ref S[3128]), N.heart, ref S[3129])).Put(N.slip, J.Get(J.Get(G_190, N.slip, ref S[3130]), N.heart, ref S[3131])).Put(N.sway, J.Get(J.Get(G_190, N.sway, ref S[3132]), N.heart, ref S[3133])).Put(N.span, J.Get(J.Get(G_190, N.span, ref S[3134]), N.heart, ref S[3135])).Put(N.mum, J.Get(J.Get(G_190, N.mum, ref S[3136]), N.heart, ref S[3137])).Put(N.gliss, J.Get(J.Get(G_190, N.gliss, ref S[3138]), N.heart, ref S[3139])));
_ = J.Set(G_190, N.lampsOf, ref S[3145], J.O(L48, J.Get(G_190, N.braziers, ref S[3141]), J.Get(G_190, N.springs, ref S[3142]), J.Get(G_190, N.chimes, ref S[3143]), J.Get(G_190, N.pyres, ref S[3144])));
{ Arr t308 = J.Walk(J.Get(G_190, N.lampsOf, ref S[3146])); for (int it308 = 0; it308 < t308.n; it308++) { string id_774 = J.S(t308.a[it308]);
{ Val arr_775 = default(Val);
arr_775 = J.GetK(s_750, J.Get(J.GetK(ISLE_191, id_774), N.lampKey, ref S[3147]));
_ = J.M(J.GetK(J.Get(G_190, N.lampsOf, ref S[3148]), id_774), N.forEach, ref S[3149], J.F2((_277, b_776, i_777) => { if (J.T(J.GetK(arr_775, i_777))) { _ = J.M(b_776, N.kindle, ref S[3150], G_190, true);
}
return default(Val);
}));
_ = J.M(J.GetK(J.Get(G_190, N.heartOf, ref S[3151]), id_774), N.setProgress, ref S[3152], sum_194(arr_775));
} } }
{ Arr t309 = J.It(J.Get(G_190, N.sparks, ref S[3153])); for (int it309 = 0; it309 < t309.n; it309++) { Val sp_778 = t309.a[it309];
{ if (J.T(J.GetK(J.Get(s_750, N.sparks, ref S[3154]), J.Get(sp_778, N.id, ref S[3155])))) { _ = J.M(sp_778, N.take, ref S[3156]);
}
} } }
_ = J.M(M_ui.ui_16, N.sparks, ref S[3157], J.KeyN(J.Get(s_750, N.sparks, ref S[3158])), J.Len(J.Get(G_190, N.sparks, ref S[3159])));
{ Arr t310 = J.It(J.Get(G_190, N.brambles, ref S[3160])); for (int it310 = 0; it310 < t310.n; it310++) { Val b_779 = t310.a[it310];
{ if (J.T(J.GetK(J.A((J.T(out Val t311, J.At(J.Get(s_750, N.braziers, ref S[3161]), 1d)) ? t311 : J.Get(s_750, N.heart, ref S[3162])), J.At(J.Get(s_750, N.springs, ref S[3163]), 2d), J.At(J.Get(s_750, N.pyres, ref S[3164]), 1d)), J.Get(b_779, N.group, ref S[3165])))) { _ = J.Set(b_779, N.state, ref S[3166], 1d);
_ = J.Set(b_779, N.t, ref S[3167], 2d);
}
} } }
if (((J.T(J.At(J.Get(s_750, N.springs, ref S[3168]), 0d)) && J.T(J.At(J.Get(s_750, N.springs, ref S[3169]), 1d))) && J.T(J.At(J.Get(s_750, N.springs, ref S[3170]), 2d)))) { _ = J.Set(M_world.LAKE_85, N.level, ref S[3172], J.Get(M_world.LAKE_85, N.full, ref S[3171]));
}
if (J.T(J.Get(s_750, N.heart3, ref S[3173]))) { _ = J.Set(J.Get(M_shaders.U_3, N.uGlobal, ref S[3175]), N.value, ref S[3176], 1d);
_ = J.M(J.Get(G_190, N.heart3, ref S[3177]), N.setProgress, ref S[3178], 3d);
}
{ Arr t313 = J.It(ORDER_192); for (int it313 = 0; it313 < t313.n; it313++) { Val id_780 = t313.a[it313];
{ if (J.T(J.GetK(s_750, J.Get(J.GetK(ISLE_191, id_780), N.flag, ref S[3179])))) { Val h_781 = J.GetK(J.Get(G_190, N.heartOf, ref S[3180]), id_780);
_ = J.Set(h_781, N.awake, ref S[3181], true);
_ = J.Set(h_781, N.wave, ref S[3182], J.GetK(WAVE_223, id_780));
{ Arr t314 = J.It(J.Get(G_190, N.gloomlings, ref S[3183])); for (int it314 = 0; it314 < t314.n; it314++) { Val g_782 = t314.a[it314];
{ if (J.Eq(J.Get(g_782, N.isle, ref S[3184]), id_780)) { _ = J.Set(g_782, N.dead, ref S[3185], true);
_ = J.Set(J.Get(g_782, N.obj, ref S[3187]), N.visible, ref S[3188], false);
}
} } }
}
} } }
_ = makeFerry_232((J.T(J.GetK(J.Get(M_world.world_161, N.docks, ref S[3189]), J.Get(s_750, N.checkpoint, ref S[3190]))) ? J.Get(s_750, N.checkpoint, ref S[3191]) : (Val)((J.Eq(J.Get(s_750, N.checkpoint, ref S[3192]), (Val)("arena")) ? "hush" : "home"))));
_ = J.Set(G_190, N.region, ref S[3194], J.Get(s_750, N.checkpoint, ref S[3193]));
_ = J.Set(s_750, N.up, ref S[3196], (J.T(out Val t316, J.Get(s_750, N.up, ref S[3195])) ? t316 : (Val)J.O0()));
if (J.T(J.M(params_156, N.get, ref S[3197], "up"))) { { Arr t317 = J.It(UPGRADES_211); for (int it317 = 0; it317 < t317.n; it317++) { Val u_783 = t317.a[it317];
{ _ = J.SetK(J.Get(s_750, N.up, ref S[3200]), J.Get(u_783, N.id, ref S[3199]), 1d);
} } }
}
_ = J.M(J.Get(G_190, N.home, ref S[3201]), N.restore, ref S[3202]);
_ = applyUpgrades_212();
_ = growHome_214(false);
_ = J.Set(G_190, N.missions, ref S[3203], J.New((Val)M_missions.Missions_16, G_190));
_ = J.M(J.Get(G_190, N.missions, ref S[3204]), N.restore, ref S[3205]);
_ = J.Set(G_190, N.folk, ref S[3206], J.New((Val)M_folk.Folk_20, G_190));
_ = J.M(J.Get(G_190, N.folk, ref S[3207]), N.restore, ref S[3208]);
_ = J.M(J.Get(G_190, N.extras, ref S[3209]), N.push, ref S[3210], J.Get(G_190, N.folk, ref S[3211]));
_ = J.Set(G_190, N.feats, ref S[3212], J.New((Val)M_feats.Feats_2, G_190));
_ = J.M(J.Get(G_190, N.extras, ref S[3213]), N.push, ref S[3214], J.Get(G_190, N.feats, ref S[3215]));
_ = J.Set(G_190, N.story, ref S[3218], J.New((Val)M_story.Story_20, G_190, ISLE_191, J.Get(J.Get(G_190, N.missions, ref S[3216]), N.gate, ref S[3217])));
_ = J.M(J.Get(G_190, N.extras, ref S[3219]), N.push, ref S[3220], J.Get(G_190, N.story, ref S[3221]));
if (J.T(J.M(params_156, N.get, ref S[3222], "told"))) { _ = J.Set(J.Get(J.Get(G_190, N.story, ref S[3226]), N.S, ref S[3227]), N.told, ref S[3228], J.N(J.M(params_156, N.get, ref S[3225], "told")));
}
_ = goHome_263();
_ = J.Set(G_190, N.spire, ref S[3229], J.New((Val)M_spire.Spire_23, G_190));
_ = J.M(J.Get(G_190, N.spire, ref S[3230]), N.restore, ref S[3231]);
_ = J.M(J.Get(G_190, N.extras, ref S[3232]), N.push, ref S[3233], J.Get(G_190, N.spire, ref S[3234]));
_ = J.Set(G_190, N.well, ref S[3235], J.New((Val)M_well.Well_14, G_190));
_ = J.M(J.Get(G_190, N.well, ref S[3236]), N.restore, ref S[3237]);
_ = J.M(J.Get(G_190, N.extras, ref S[3238]), N.push, ref S[3239], J.Get(G_190, N.well, ref S[3240]));
_ = J.Set(G_190, N.tower, ref S[3241], J.New((Val)M_tower.Tower_21, G_190));
_ = J.M(J.Get(G_190, N.tower, ref S[3242]), N.restore, ref S[3243]);
_ = J.M(J.Get(G_190, N.extras, ref S[3244]), N.push, ref S[3245], J.Get(G_190, N.tower, ref S[3246]));
_ = J.Set(G_190, N.forge, ref S[3247], J.New((Val)M_forge.Forge_22, G_190));
_ = J.M(J.Get(G_190, N.forge, ref S[3248]), N.restore, ref S[3249]);
_ = J.M(J.Get(G_190, N.extras, ref S[3250]), N.push, ref S[3251], J.Get(G_190, N.forge, ref S[3252]));
_ = J.Set(G_190, N.vault, ref S[3253], J.New((Val)M_vault.Vault_17, G_190));
_ = J.M(J.Get(G_190, N.vault, ref S[3254]), N.restore, ref S[3255]);
_ = J.M(J.Get(G_190, N.extras, ref S[3256]), N.push, ref S[3257], J.Get(G_190, N.vault, ref S[3258]));
_ = J.Set(G_190, N.grotto, ref S[3259], J.New((Val)M_grotto.Grotto_23, G_190));
_ = J.M(J.Get(G_190, N.grotto, ref S[3260]), N.restore, ref S[3261]);
_ = J.M(J.Get(G_190, N.extras, ref S[3262]), N.push, ref S[3263], J.Get(G_190, N.grotto, ref S[3264]));
_ = J.Set(G_190, N.thornkeep, ref S[3265], J.New((Val)M_thornkeep.Thornkeep_13, G_190));
_ = J.M(J.Get(G_190, N.thornkeep, ref S[3266]), N.restore, ref S[3267]);
_ = J.M(J.Get(G_190, N.extras, ref S[3268]), N.push, ref S[3269], J.Get(G_190, N.thornkeep, ref S[3270]));
_ = J.Set(G_190, N.pyramid, ref S[3271], J.New((Val)M_pyramid.Pyramid_14, G_190));
_ = J.M(J.Get(G_190, N.pyramid, ref S[3272]), N.restore, ref S[3273]);
_ = J.M(J.Get(G_190, N.extras, ref S[3274]), N.push, ref S[3275], J.Get(G_190, N.pyramid, ref S[3276]));
_ = J.Set(G_190, N.stormtower, ref S[3277], J.New((Val)M_stormtower.StormTower_14, G_190));
_ = J.M(J.Get(G_190, N.stormtower, ref S[3278]), N.restore, ref S[3279]);
_ = J.M(J.Get(G_190, N.extras, ref S[3280]), N.push, ref S[3281], J.Get(G_190, N.stormtower, ref S[3282]));
_ = J.Set(G_190, N.kaleido, ref S[3283], J.New((Val)M_kaleido.Kaleido_6, G_190));
_ = J.M(J.Get(G_190, N.kaleido, ref S[3284]), N.restore, ref S[3285]);
_ = J.M(J.Get(G_190, N.extras, ref S[3286]), N.push, ref S[3287], J.Get(G_190, N.kaleido, ref S[3288]));
_ = J.Set(G_190, N.sporeway, ref S[3289], J.New((Val)M_sporeway.Sporeway_6, G_190));
_ = J.M(J.Get(G_190, N.sporeway, ref S[3290]), N.restore, ref S[3291]);
_ = J.M(J.Get(G_190, N.extras, ref S[3292]), N.push, ref S[3293], J.Get(G_190, N.sporeway, ref S[3294]));
_ = J.Set(G_190, N.bell, ref S[3295], J.New((Val)M_bell.Bell_11, G_190));
_ = J.M(J.Get(G_190, N.bell, ref S[3296]), N.restore, ref S[3297]);
_ = J.M(J.Get(G_190, N.extras, ref S[3298]), N.push, ref S[3299], J.Get(G_190, N.bell, ref S[3300]));
_ = J.Set(G_190, N.scalehouse, ref S[3301], J.New((Val)M_scalehouse.Scalehouse_8, G_190));
_ = J.M(J.Get(G_190, N.scalehouse, ref S[3302]), N.restore, ref S[3303]);
_ = J.M(J.Get(G_190, N.extras, ref S[3304]), N.push, ref S[3305], J.Get(G_190, N.scalehouse, ref S[3306]));
_ = J.Set(G_190, N.mill, ref S[3307], J.New((Val)M_mill.Mill_13, G_190));
_ = J.M(J.Get(G_190, N.mill, ref S[3308]), N.restore, ref S[3309]);
_ = J.M(J.Get(G_190, N.extras, ref S[3310]), N.push, ref S[3311], J.Get(G_190, N.mill, ref S[3312]));
_ = J.Set(G_190, N.gyre, ref S[3313], J.New((Val)M_gyre.Gyre_21, G_190));
_ = J.M(J.Get(G_190, N.gyre, ref S[3314]), N.restore, ref S[3315]);
_ = J.M(J.Get(G_190, N.extras, ref S[3316]), N.push, ref S[3317], J.Get(G_190, N.gyre, ref S[3318]));
_ = J.Set(G_190, N.alm, ref S[3319], J.New((Val)M_almanac.Almanac_16, G_190));
_ = J.M(J.Get(G_190, N.alm, ref S[3320]), N.restore, ref S[3321]);
_ = J.M(J.Get(G_190, N.extras, ref S[3322]), N.push, ref S[3323], J.Get(G_190, N.alm, ref S[3324]));
_ = J.Set(G_190, N.gran, ref S[3325], J.New((Val)M_granary.Granary_21, G_190));
_ = J.M(J.Get(G_190, N.gran, ref S[3326]), N.restore, ref S[3327]);
_ = J.M(J.Get(G_190, N.extras, ref S[3328]), N.push, ref S[3329], J.Get(G_190, N.gran, ref S[3330]));
_ = J.Set(G_190, N.wstair, ref S[3331], J.New((Val)M_waterstair.Waterstair_20, G_190));
_ = J.M(J.Get(G_190, N.wstair, ref S[3332]), N.restore, ref S[3333]);
_ = J.M(J.Get(G_190, N.extras, ref S[3334]), N.push, ref S[3335], J.Get(G_190, N.wstair, ref S[3336]));
_ = J.Set(G_190, N.barn, ref S[3337], J.New((Val)M_barn.Barn_19, G_190));
_ = J.M(J.Get(G_190, N.barn, ref S[3338]), N.restore, ref S[3339]);
_ = J.M(J.Get(G_190, N.extras, ref S[3340]), N.push, ref S[3341], J.Get(G_190, N.barn, ref S[3342]));
_ = J.Set(G_190, N.round, ref S[3343], J.New((Val)M_roundhouse.Roundhouse_24, G_190));
_ = J.M(J.Get(G_190, N.round, ref S[3344]), N.restore, ref S[3345]);
_ = J.M(J.Get(G_190, N.extras, ref S[3346]), N.push, ref S[3347], J.Get(G_190, N.round, ref S[3348]));
_ = J.Set(G_190, N.lstar, ref S[3349], J.New((Val)M_lodestar.Lodestar_21, G_190));
_ = J.M(J.Get(G_190, N.lstar, ref S[3350]), N.restore, ref S[3351]);
_ = J.M(J.Get(G_190, N.extras, ref S[3352]), N.push, ref S[3353], J.Get(G_190, N.lstar, ref S[3354]));
_ = J.Set(G_190, N.skiln, ref S[3355], J.New((Val)M_kiln.Kiln_21, G_190));
_ = J.M(J.Get(G_190, N.skiln, ref S[3356]), N.restore, ref S[3357]);
_ = J.M(J.Get(G_190, N.extras, ref S[3358]), N.push, ref S[3359], J.Get(G_190, N.skiln, ref S[3360]));
_ = J.Set(G_190, N.oak, ref S[3361], J.New((Val)M_oak.Oak_20, G_190));
_ = J.M(J.Get(G_190, N.oak, ref S[3362]), N.restore, ref S[3363]);
_ = J.M(J.Get(G_190, N.extras, ref S[3364]), N.push, ref S[3365], J.Get(G_190, N.oak, ref S[3366]));
_ = J.Set(G_190, N.spin, ref S[3367], J.New((Val)M_spin.Spin_12, G_190));
_ = J.M(J.Get(G_190, N.spin, ref S[3368]), N.restore, ref S[3369]);
_ = J.M(J.Get(G_190, N.extras, ref S[3370]), N.push, ref S[3371], J.Get(G_190, N.spin, ref S[3372]));
_ = J.Set(G_190, N.play, ref S[3373], J.New((Val)M_playhouse.Playhouse_17, G_190));
_ = J.M(J.Get(G_190, N.play, ref S[3374]), N.restore, ref S[3375]);
_ = J.M(J.Get(G_190, N.extras, ref S[3376]), N.push, ref S[3377], J.Get(G_190, N.play, ref S[3378]));
_ = J.Set(G_190, N.rlight, ref S[3379], J.New((Val)M_rimelight.Rimelight_19, G_190));
_ = J.M(J.Get(G_190, N.rlight, ref S[3380]), N.restore, ref S[3381]);
_ = J.M(J.Get(G_190, N.extras, ref S[3382]), N.push, ref S[3383], J.Get(G_190, N.rlight, ref S[3384]));
_ = J.Set(G_190, N.isleName, ref S[3386], J.F1((_278, id_784) => (J.T(out Val t320, (J.NN(out Val t321, J.GetK(ISLE_191, id_784)) ? J.Get(t321, N.name, ref S[3385]) : default(Val))) ? t320 : id_784)));
_ = J.Set(G_190, N.celebrate, ref S[3387], celebrate_261_v);
_ = J.Set(G_190, N.onSunRekindled, ref S[3388], sunEnding_260_v);
if (J.T(J.M(params_156, N.get, ref S[3389], "shards"))) { { double k_785 = 0d;
for (; (k_785 < J.N(J.M(params_156, N.get, ref S[3391], "shards"))); k_785++) { { _ = J.SetK(J.Get(s_750, N.shards, ref S[3393]), ("test-" + J.S(k_785)), 1d);
} } }
}
_ = J.Set(G_190, N.bond, ref S[3394], J.New((Val)M_bond.Bond_7, G_190));
_ = J.M(J.Get(G_190, N.bond, ref S[3395]), N.restore, ref S[3396]);
_ = J.Set(G_190, N.atlas, ref S[3397], J.New((Val)M_atlas.Atlas_23, G_190, ISLE_191));
_ = J.Set(G_190, N.ray, ref S[3398], J.New((Val)M_skyray.SkyRay_22, G_190));
_ = J.Set(G_190, N.charms, ref S[3399], J.New((Val)M_charms.Charms_6, G_190));
_ = applyUpgrades_212();
if (J.T(J.M(params_156, N.get, ref S[3400], "ray"))) { _ = J.Set(J.Get(G_190, N.state, ref S[3402]), N.ray, ref S[3403], 1d);
}
_ = J.Set(G_190, N.roadOpen, ref S[3404], roadOpen_226_v);
if (J.T(J.M(params_156, N.get, ref S[3405], "evo"))) { { Arr t324 = J.It(J.Get(J.Get(G_190, N.state, ref S[3406]), N.wisps, ref S[3407])); for (int it324 = 0; it324 < t324.n; it324++) { Val k_786 = t324.a[it324];
{ _ = J.M(J.Get(G_190, N.bond, ref S[3408]), N.evolve, ref S[3409], k_786, true);
} } }
}
_ = J.Set(G_190, N.hot, ref S[3410], J.New((Val)M_hotair.HotAir_22, G_190));
_ = J.M(J.Get(G_190, N.extras, ref S[3411]), N.push, ref S[3412], J.Get(G_190, N.hot, ref S[3413]));
_ = J.Set(G_190, N.surf, ref S[3414], J.New((Val)M_surf.Surf_34, G_190));
_ = J.M(J.Get(G_190, N.extras, ref S[3415]), N.push, ref S[3416], J.Get(G_190, N.surf, ref S[3417]));
_ = J.Set(G_190, N.peal, ref S[3418], J.New((Val)M_peal.Peal_24, G_190));
_ = J.M(J.Get(G_190, N.extras, ref S[3419]), N.push, ref S[3420], J.Get(G_190, N.peal, ref S[3421]));
_ = J.Set(G_190, N.glim, ref S[3422], J.New((Val)M_glim.Glim_20, G_190));
_ = J.M(J.Get(G_190, N.extras, ref S[3423]), N.push, ref S[3424], J.Get(G_190, N.glim, ref S[3425]));
_ = J.Set(G_190, N.showpiece, ref S[3430], J.O(L48, J.Get(G_190, N.hot, ref S[3426]), J.Get(G_190, N.surf, ref S[3427]), J.Get(G_190, N.peal, ref S[3428]), J.Get(G_190, N.glim, ref S[3429])));
_ = J.Set(G_190, N.hush, ref S[3431], J.New((Val)M_hush.Hush_26, G_190));
_ = J.M(J.Get(G_190, N.gloomlings, ref S[3432]), N.push, ref S[3433], J.Get(G_190, N.hush, ref S[3434]));
_ = J.Set(G_190, N.kin, ref S[3435], J.New((Val)M_kin.Kin_22, G_190));
_ = J.M(J.Get(G_190, N.extras, ref S[3436]), N.push, ref S[3437], J.Get(G_190, N.kin, ref S[3438]));
_ = J.Set(G_190, N.lands, ref S[3439], J.New((Val)M_lands.Lands_3, G_190));
_ = J.MN(J.Get(G_190, N.extras, ref S[3442]), N.push, ref S[3443], J.A0().AddAll(J.Get(J.Get(G_190, N.lands, ref S[3440]), N.list, ref S[3441])));
_ = J.MN(J.Get(G_190, N.allLamps, ref S[3446]), N.push, ref S[3447], J.A0().AddAll(J.M(J.Get(G_190, N.lands, ref S[3444]), N.lights, ref S[3445])));
if (J.T(J.Get(s_750, N.heart3, ref S[3448]))) { _ = J.Set(J.Get(G_190, N.hush, ref S[3450]), N.dead, ref S[3451], true);
_ = J.Set(J.Get(J.Get(G_190, N.hush, ref S[3454]), N.obj, ref S[3455]), N.visible, ref S[3456], false);
}
{ Arr t327 = (kept144 ??= J.It(J.A("wick", "reed"))); for (int it327 = 0; it327 < t327.n; it327++) { Val to_787 = t327.a[it327];
{ _ = J.M(G_190, N.roadMotes, ref S[3457], J.M(M_world.ROADS_122, N.find, ref S[3458], J.F1((_279, r_788) => (Val)(J.Eq(J.Get(r_788, N.to, ref S[3459]), to_787)))));
} } }
{ Arr t328 = J.Walk(J.Get(s_750, N.motesTaken, ref S[3460])); for (int it328 = 0; it328 < t328.n; it328++) { string i_789 = J.S(t328.a[it328]);
{ _ = J.M(J.Get(G_190, N.motes, ref S[3461]), N.kill, ref S[3462], J.N(i_789));
} } }
if (J.T(J.Get(s_750, N.lighthouse, ref S[3463]))) { _ = applyLighthouse_221(true);
}
if (!J.T(J.Get(s_750, N.crown, ref S[3464]))) { Val b_790 = (Val)new Three.Mesh((Val)new Three.OctahedronGeometry(0.55d, 0d), (Val)new Three.MeshBasicMaterial(J.O(L49, 16752324d)));
_ = J.M(J.Get(b_790, N.position, ref S[3465]), N.copy, ref S[3466], M_world.P_139((Val)("crown"), 0d, 0d, 1.6d));
_ = J.M(b_790, N.add, ref S[3467], M_fx.glowSprite_24((Val)(16743088d), 5d, 0.8d));
_ = J.M(scene_171, N.add, ref S[3468], b_790);
_ = J.Set(G_190, N.blossom, ref S[3469], b_790);
_ = J.Set(G_190, N.blossomY, ref S[3472], J.Y(J.Get(b_790, N.position, ref S[3470]), ref S[3471]));
}
_ = J.M(M_ui.ui_16, N.motes, ref S[3473], J.Get(s_750, N.motes, ref S[3474]));
_ = J.M(J.Get(G_190, N.player, ref S[3475]), N.teleport, ref S[3476], (J.T(J.GetK(SPAWN_205, J.Get(s_750, N.checkpoint, ref S[3477]))) ? J.CS(J.GetK(J.Tmp(out Val t329, SPAWN_205), J.Get(s_750, N.checkpoint, ref S[3478])), t329) : J.M(SPAWN_205, N.home, ref S[3479])), Math.PI);
_ = J.Set(cam_200, N.yaw, ref S[3480], 0.5d);
Val tp_751 = J.M(params_156, N.get, ref S[3481], "tp");
if (J.T(tp_751)) { Val t330 = J.M(J.M(tp_751, N.split, ref S[3482], ","), N.map, ref S[3483], Lib.g_Number);
Val x_791 = J.At(t330, 0d);
Val y_792 = J.At(t330, 1d);
Val z_793 = J.At(t330, 2d);
_ = J.M(J.Get(G_190, N.player, ref S[3484]), N.teleport, ref S[3485], (Val)new Three.Vector3(x_791, y_792, z_793));
}
if (J.T(J.M(params_156, N.get, ref S[3486], "yaw"))) { _ = J.Set(cam_200, N.yaw, ref S[3488], J.N(J.M(params_156, N.get, ref S[3487], "yaw")));
}
if (J.T(J.M(params_156, N.get, ref S[3489], "pitch"))) { _ = J.Set(cam_200, N.pitch, ref S[3491], J.N(J.M(params_156, N.get, ref S[3490], "pitch")));
}
_ = J.Set(J.Get(J.Get(J.Get(G_190, N.player, ref S[3495]), N.root, ref S[3496]), N.userData, ref S[3497]), N.global, ref S[3498], true);
_ = J.Set(J.Get(J.Get(J.Get(G_190, N.ferryStone, ref S[3502]), N.mesh, ref S[3503]), N.userData, ref S[3504]), N.global, ref S[3505], true);
_ = J.Set(J.Get(sky_181, N.userData, ref S[3507]), N.global, ref S[3508], true);
_ = J.Set(J.Get(cloudSea_182, N.userData, ref S[3510]), N.global, ref S[3511], true);
_ = J.Set(M_world.world_161, N.onGrass, ref S[3512], J.F1((_280, gm_794) => M_levels.placeNew_13(gm_794)));
_ = J.Set(G_190, N.needWorld, ref S[3513], needWorld_288_v);
_ = J.Set(G_190, N.region, ref S[3524], (J.T(out Val t335, M_world.regionAt_129(J.Xn(J.Get(J.Get(G_190, N.player, ref S[3514]), N.pos, ref S[3515]), ref S[3516]), J.Zn(J.Get(J.Get(G_190, N.player, ref S[3517]), N.pos, ref S[3518]), ref S[3519]), J.Y(J.Get(J.Get(G_190, N.player, ref S[3520]), N.pos, ref S[3521]), ref S[3522]))) ? t335 : J.Get(G_190, N.region, ref S[3523])));
{ Val lv_795 = M_levels.levelFor_14(J.Get(G_190, N.region, ref S[3525]));
Val w_796 = M_world.worldKey_164(lv_795);
_ = M_levels.showLevel_12(J.O(L50, scene_171, true), lv_795);
_ = (things_286 = (Val)J.A0().AddAll(J.Get(scene_171, N.children, ref S[3526])));
Val steps_797 = worldSteps_287(w_796);
double t_798 = Lib.Now();
{ double i_799 = 0d;
for (; (i_799 < J.Len(steps_797)); i_799++) { { _ = J.CS(J.GetK(J.Tmp(out Val t336, steps_797), i_799), t336);
if (((Lib.Now() - t_798) > 60d)) { _ = Lib.Await(step_743((0.78d + ((0.11d * (i_799 + 1d)) / J.Len(steps_797))), "Growing the grass…"));
_ = (t_798 = Lib.Now());
}
} } }
_ = J.M(built_284, N.add, ref S[3527], w_796);
_ = M_levels.showLevel_12(G_190, lv_795);
}
_ = updateCamera_204(0d, true);
_ = Lib.Await(step_743(0.89d, "Painting the world…"));
_ = Lib.Await(prepareShaders_283(J.F3((_281, k_800, n_801, all_802) => J.M(M_ui.ui_16, N.loadProgress, ref S[3528], (0.89d + (0.1d * J.N(k_800))), string.Concat("Painting the world… ", J.S(n_801), " of ", J.S(all_802))))));
_ = Lib.Await(step_743(1d, "Opening the gate…"));
_ = J.Set(G_190, N.mode, ref S[3529], "title");
_ = J.Set(G_190, N.ready, ref S[3530], true);
_ = J.Set(REPORT_289, N.done, ref S[3531], Lib.Round(Lib.Now()));
_ = report_290();
_ = J.M(M_ui.ui_16, N.titleReady, ref S[3532]);
_ = drawTitle_279();
_ = J.M(Lib.g_localStorage, N.removeItem, ref S[3533], BOOT_KEY_165);
if (J.T(crashed_166)) { _ = J.M(M_ui.ui_16, N.hint, ref S[3534], "The last visit did not finish loading, so picture quality is now Low. You can raise it in the pause menu.", 10d);
}
_ = M_input.initInput_5(canvas_169, J.F0((_282) => { if (J.Eq(J.Get(G_190, N.mode, ref S[3535]), (Val)("play"))) { _ = M_audio.initAudio_11();
}
return default(Val);
}));
if ((J.T(J.M(params_156, N.get, ref S[3536], "autostart")) || J.T(J.M(Lib.g_sessionStorage, N.getItem, ref S[3537], "wispwild-begin")))) { _ = J.M(Lib.g_sessionStorage, N.removeItem, ref S[3538], "wispwild-begin");
_ = startPlay_282();
}
last_752 = Lib.Now();
fpsT_753 = 0d;
frames_754 = 0d;
low_755 = 0d;
tick_756 = false;
steady_757 = false;
drawn_758 = 0d;
skip_759 = false;
if ((quality_167 == 0d)) { _ = J.Set(J.Get(renderer_170, N.shadowMap, ref S[3540]), N.autoUpdate, ref S[3541], false);
}
Val frame_760(Val now_803) { _ = Lib.requestAnimationFrame(J.F1((_, a0) => frame_760(a0)));
if ((steady_757 && ((J.N(now_803) - drawn_758) < 25d))) { return default(Val);
}
_ = (drawn_758 = J.N(now_803));
double raw_804 = ((J.N(now_803) - last_752) / 1000d);
_ = (last_752 = J.N(now_803));
if ((((J.Eq(J.Get(G_190, N.mode, ref S[3542]), (Val)("play")) && !J.T(J.Get(Lib.g_document, N.hidden, ref S[3543]))) && !J.T(J.Get(G_190, N.covered, ref S[3544]))) && !skip_759)) { Val P_808 = (J.NN(out Val t338, J.Get(REPORT_289, N.play, ref S[3545])) ? t338 : (Val)J.Set(REPORT_289, N.play, ref S[3546], J.O(L51, 0d, 0d, 0d, 0d, J.A(0d, 0d, 0d, 0d))));
_ = (J.N(J.Set(P_808, N.n, ref S[3548], J.N(J.Get(P_808, N.n, ref S[3547])) + 1d)) - 1d);
_ = J.Set(P_808, N.t, ref S[3550], J.Add(J.Get(P_808, N.t, ref S[3549]), (Val)(raw_804)));
if ((raw_804 > 0.1d)) { _ = (J.N(J.Set(P_808, N.@long, ref S[3552], J.Gn(P_808, N.@long, ref S[3551]) + 1d)) - 1d);
}
if (((raw_804 > J.Gn(P_808, N.worst, ref S[3554])) && (J.N(J.Get(P_808, N.n, ref S[3556])) > 30d))) { _ = J.Set(P_808, N.worst, ref S[3557], raw_804);
_ = J.Set(P_808, N.where, ref S[3559], J.Get(G_190, N.level, ref S[3558]));
}
_ = (J.N(J.SetK(J.Tmp(out Val t339, J.Get(P_808, N.hist, ref S[3560])), J.Tmp(out double t340, ((raw_804 < 0.02d) ? 0d : ((raw_804 < 0.036d) ? 1d : ((raw_804 < 0.06d) ? 2d : 3d)))), J.N(J.GetK(t339, t340)) + 1d)) - 1d);
if (((J.N(J.Get(P_808, N.n, ref S[3561])) % 300d) == 0d)) { _ = J.Set(P_808, N.sharp, ref S[3562], resScale_185);
_ = J.Set(P_808, N.steady, ref S[3563], steady_757);
_ = J.Set(P_808, N.level, ref S[3565], J.Get(G_190, N.level, ref S[3564]));
_ = report_290();
}
}
double dt_805 = Lib.Min(0.05d, Lib.Max(0.001d, raw_804));
if (!J.T(J.M(params_156, N.get, ref S[3566], "sim"))) { _ = M_input.pollInput_6();
_ = update_256(dt_805);
}
if (J.T(J.Get(G_190, N.covered, ref S[3567]))) { _ = (skip_759 = true);
return default(Val);
}
if (skip_759) { _ = (skip_759 = false);
_ = (fpsT_753 = (frames_754 = 0d));
return default(Val);
}
Val mv_806 = J.Get(G_190, N.mapView, ref S[3568]);
if (J.T(renderPass_186)) { _ = J.Set(renderPass_186, N.scene, ref S[3570], (J.T(mv_806) ? J.Get(mv_806, N.scene, ref S[3569]) : scene_171));
_ = J.Set(renderPass_186, N.camera, ref S[3572], (J.T(mv_806) ? J.Get(mv_806, N.camera, ref S[3571]) : camera_172));
_ = J.Set(finish_187, N.enabled, ref S[3573], !J.T(mv_806));
}
Val all_807 = J.Get(scene_171, N.children, ref S[3574]);
_ = J.Set(scene_171, N.children, ref S[3579], J.M(all_807, N.filter, ref S[3575], J.F1((_284, o_809) => (J.T(out Val t344, J.Get(o_809, N.visible, ref S[3576])) ? (Val)((double)(J.I(J.N(J.Get(J.Get(o_809, N.layers, ref S[3577]), N.mask, ref S[3578]))) & J.I(1d))) : t344))));
if ((quality_167 == 0d)) { _ = J.Set(J.Get(renderer_170, N.shadowMap, ref S[3581]), N.needsUpdate, ref S[3582], (tick_756 = !tick_756));
}
try { if (J.T(composer_183)) { _ = J.M(composer_183, N.render, ref S[3583]);
} else { _ = J.M(renderer_170, N.render, ref S[3584], (J.T(mv_806) ? J.Get(mv_806, N.scene, ref S[3585]) : scene_171), (J.T(mv_806) ? J.Get(mv_806, N.camera, ref S[3586]) : camera_172));
}
} finally { _ = J.Set(scene_171, N.children, ref S[3587], all_807);
}
frames_754++;
_ = (fpsT_753 += raw_804);
if ((fpsT_753 >= 1.5d)) { double fps_810 = (frames_754 / fpsT_753);
_ = J.Set(G_190, N.fps, ref S[3588], fps_810);
_ = (frames_754 = 0d);
_ = (fpsT_753 = 0d);
if ((!J.T(J.Get(Lib.g_document, N.hidden, ref S[3589])) && !J.T(J.M(params_156, N.get, ref S[3590], "nodyn")))) { double floor_811 = ((quality_167 == 0d) ? 0.6d : 0.55d);
if (((fps_810 < (steady_757 ? 27d : 42d)) && (resScale_185 > floor_811))) { if ((++low_755 >= 2d)) { _ = (resScale_185 = Lib.Max(floor_811, (resScale_185 - 0.15d)));
_ = resize_189();
_ = (low_755 = 0d);
}
} else if (((fps_810 < 54d) && !steady_757)) { if ((++low_755 >= 2d)) { _ = (steady_757 = true);
_ = (low_755 = 0d);
}
} else { _ = (low_755 = 0d);
}

}
}
return default(Val);
}
_ = Lib.requestAnimationFrame(J.F1((_, a0) => frame_760(a0)));
return default(Val);
});
}
}
