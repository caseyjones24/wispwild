// Written by unity/tools/translate from src/guardians.js. Do not edit: change the browser game and run the tool again.
#pragma warning disable
using System;
using Unity.IL2CPP.CompilerServices;

namespace Wisp.Js {
[Il2CppSetOption(Option.NullChecks, false), Il2CppSetOption(Option.ArrayBoundsChecks, false)]
public static class M_guardians {
static readonly Site[] S = new Site[8690];
static readonly Lit L0 = new Lit(N.n, N.color, N.speed, N.life, N.size);
static readonly Lit L1 = new Lit(N.n, N.color, N.speed, N.life, N.size, N.up);
static readonly Lit L2 = new Lit(N.color);
static readonly Lit L3 = new Lit(N.mesh, N.pos, N.vel, N.life, N.color, N.g);
static readonly Lit L4 = new Lit(N.mesh, N.r, N.hit, N.at, N.speed);
static readonly Lit L5 = new Lit(N.x, N.y, N.z);
static readonly Lit L6 = new Lit(N.color, N.life, N.size);
static readonly Lit L7 = new Lit(N.color, N.emissive, N.flatShading);
static readonly Lit L8 = new Lit(N.tex, N.emissive, N.transparent, N.opacity);
static readonly Lit L9 = new Lit(N.a, N.head);
static readonly Lit L10 = new Lit(N.color, N.emissive);
static readonly Lit L11 = new Lit(N.color, N.flatShading);
static readonly Lit L12 = new Lit(N.color, N.emissive, N.vertexColors, N.transparent, N.opacity, N.side, N.rim);
static readonly Lit L13 = new Lit(N.emissive);
static readonly Lit L14 = new Lit(N.none, N.fire, N.wind, N.water, N.stone);
static readonly Lit L15 = new Lit(N.tex, N.color, N.emissive, N.transparent, N.opacity);
static readonly Lit L16 = new Lit(N.tex, N.emissive);
static readonly Lit L17 = new Lit(N.tex);
static readonly Lit L18 = new Lit(N.x, N.z, N.r, N.top, N.bottom, N.solid, N.bounce);
static readonly Lit L19 = new Lit(N.x, N.z);
static readonly Lit L20 = new Lit(N.x, N.z, N.r, N.top, N.solid, N.bounce);
static readonly Lit L21 = new Lit(N.color, N.transparent, N.opacity, N.depthWrite, N.side);
static readonly Lit L22 = new Lit(N.color, N.transparent, N.opacity, N.depthWrite);
static readonly Lit L23 = new Lit(N.pos);
static readonly Lit L24 = new Lit(N.spring, N.summer, N.autumn, N.winter);
static readonly Lit L25 = new Lit(N.color, N.emissive, N.transparent, N.opacity, N.side);
static readonly Lit L26 = new Lit(N.x, N.z, N.r, N.top);
static readonly Lit L27 = new Lit(N.e, N.basin, N.dam, N.tower, N.water, N.fall, N.flow);
static readonly Lit L28 = new Lit(N.tex, N.color);
static readonly Lit L29 = new Lit(N.n, N.color, N.speed, N.life, N.size, N.flat);
static readonly Lit L30 = new Lit(N.html, N.act);
static readonly Lit L31 = new Lit(N.color, N.emissive, N.emissiveIntensity);
public static Val v3_30;
public static Val v3b_31;
public static Val orbGeo_32;
public static Val ringGeo_33;
public static readonly Cls Guardian_35 = new Cls("Guardian");
public static readonly Cls Sentinel_36 = new Cls("Sentinel");
public static readonly Cls Warden_37 = new Cls("Warden");
public static double SEGS_38;
public static double SEA_HIDE_39;
public static readonly Cls Leviathan_40 = new Cls("Leviathan");
public static readonly Cls Titan_42 = new Cls("Titan");
public static readonly Cls Thornmother_43 = new Cls("Thornmother");
public static readonly Cls Shade_44 = new Cls("Shade");
public static readonly Cls Sandwyrm_45 = new Cls("Sandwyrm");
public static readonly Cls Thunderhawk_46 = new Cls("Thunderhawk");
public static Val GKIND_COL_47;
public static readonly Cls Golem_48 = new Cls("Golem");
public static readonly Cls Choir_49 = new Cls("Choir");
public static readonly Cls Sporeking_50 = new Cls("Sporeking");
public static readonly Cls Maw_51 = new Cls("Maw");
public static readonly Cls Toad_52 = new Cls("Toad");
public static readonly Cls Rumbleback_53 = new Cls("Rumbleback");
public static readonly Cls Ringhorn_54 = new Cls("Ringhorn");
public static readonly Cls Frostbark_55 = new Cls("Frostbark");
public static readonly Cls Haywarden_56 = new Cls("Haywarden");
public static Val v3c_57;
public static double MILL_OPEN_58;
public static double HOUND_DAZ_59;
public static readonly Cls Gloamhound_60 = new Cls("Gloamhound");
public static readonly Cls Millwheel_61 = new Cls("Millwheel");
public static double HAUL_OFF_62;
public static readonly Cls Hauler_63 = new Cls("Hauler");
public static double RAM_PULL_64;
public static double PIN_T_65;
public static readonly Cls Ram_66 = new Cls("Ram");
public static double BAKE_T_67;
public static readonly Cls Daubgiant_68 = new Cls("Daubgiant");
public static double DOWN_T_69;
public static double EYE_T_70;
public static double LEAP_T_71;
public static double HOLD_72;
public static double BELOW_73;
public static readonly Cls CanopyKing_74 = new Cls("CanopyKing");
public static double RAM_V_75;
public static double HB_DOWN_76;
public static double HB_CLIMB_77;
public static readonly Cls Hornback_78 = new Cls("Hornback");
public static double MQ_R_79;
public static double MQ_V_80;
public static double MQ_OPEN_81;
public static double MQ_BOWL_82;
public static readonly Cls Masquer_83 = new Cls("Masquer");
public static double TK_V_84;
public static double TK_EYE_85;
public static double FOUND_T_86;
public static readonly Cls Tusker_87 = new Cls("Tusker");
public static readonly Cls Guardians_88 = new Cls("Guardians");
static Arr kept132;
static Arr kept133;
static Arr kept134;
static Arr kept135;
static Arr kept136;
static Arr kept137;
static Arr kept138;
static Arr kept139;
static Arr kept140;
static Arr kept141;
static Arr kept142;
static Arr kept143;
static Arr kept144;
static Arr kept145;
static Arr kept146;
internal static bool begun;
// As before the first start: nothing of the last one is held on to.
public static void Again() { begun = false; v3_30 = default(Val); v3b_31 = default(Val); orbGeo_32 = default(Val); ringGeo_33 = default(Val); SEGS_38 = default(double); SEA_HIDE_39 = default(double); GKIND_COL_47 = default(Val); v3c_57 = default(Val); MILL_OPEN_58 = default(double); HOUND_DAZ_59 = default(double); HAUL_OFF_62 = default(double); RAM_PULL_64 = default(double); PIN_T_65 = default(double); BAKE_T_67 = default(double); DOWN_T_69 = default(double); EYE_T_70 = default(double); LEAP_T_71 = default(double); HOLD_72 = default(double); BELOW_73 = default(double); RAM_V_75 = default(double); HB_DOWN_76 = default(double); HB_CLIMB_77 = default(double); MQ_R_79 = default(double); MQ_V_80 = default(double); MQ_OPEN_81 = default(double); MQ_BOWL_82 = default(double); TK_V_84 = default(double); TK_EYE_85 = default(double); FOUND_T_86 = default(double); }
public static void Init() { if (begun) return; begun = true;
M_world.Init();
M_shaders.Init();
M_fx.Init();
M_audio.Init();
M_input.Init();
M_entities.Init();
M_flora.Init();
M_beasts.Init();
Main();
}
static Val Main() { Val self = default(Val);
v3_30 = (Val)new Three.Vector3();
v3b_31 = (Val)new Three.Vector3();
orbGeo_32 = (Val)new Three.SphereGeometry(0.5d, 10d, 8d);
ringGeo_33 = (Val)new Three.TorusGeometry(1d, 0.16d, 6d, 40d);
Guardian_35.Setup(default(Val));
Guardian_35.ctor = (Fn)J.F6(Guardian_35_ctor).o;
Guardian_35.Getter(N.dead, J.F0(Guardian_35_get_dead));
Guardian_35.Getter(N.awake, J.F0(Guardian_35_get_awake));
Guardian_35.Getter(N.frac, J.F0(Guardian_35_get_frac));
Guardian_35.Getter(N.anger, J.F0(Guardian_35_get_anger));
Guardian_35.Method(N.shouldWake, J.F0(Guardian_35_shouldWake));
Guardian_35.Method(N.near, J.F0(Guardian_35_near));
Guardian_35.Method(N.wake, J.F0(Guardian_35_wake));
Guardian_35.Method(N.reset, J.F0(Guardian_35_reset));
Guardian_35.Method(N.clear, J.F0(Guardian_35_clear));
Guardian_35.Method(N.hurt, J.F2(Guardian_35_hurt));
Guardian_35.Method(N.clang, J.F1(Guardian_35_clang));
Guardian_35.Method(N.defeat, J.F0(Guardian_35_defeat));
Guardian_35.Method(N.shoot, J.F5(Guardian_35_shoot));
Guardian_35.Method(N.orb, J.F5(Guardian_35_orb));
Guardian_35.Method(N.ringOut, J.F3(Guardian_35_ringOut));
Guardian_35.Method(N.updateShots, J.F1(Guardian_35_updateShots));
Guardian_35.Method(N.touch, J.F2(Guardian_35_touch));
Guardian_35.Method(N.tick, J.F1(Guardian_35_tick));
Guardian_35.Method(N.sleepPose, J.F0(Guardian_35_sleepPose));
Sentinel_36.Setup((Val)Guardian_35);
Sentinel_36.ctor = (Fn)J.F1(Sentinel_36_ctor).o;
Sentinel_36.Method(N.sleepPose, J.F0(Sentinel_36_sleepPose));
Sentinel_36.Getter(N.open, J.F0(Sentinel_36_get_open));
Sentinel_36.Method(N.close, J.F0(Sentinel_36_close));
Sentinel_36.Method(N.hitSphere, J.F0(Sentinel_36_hitSphere));
Sentinel_36.Method(N.update, J.F1(Sentinel_36_update));
Sentinel_36.Method(N.gust, J.F2(Sentinel_36_gust));
Sentinel_36.Method(N.fireAt, J.F1(Sentinel_36_fireAt));
Sentinel_36.Method(N.targets, J.F2(Sentinel_36_targets));
Warden_37.Setup((Val)Guardian_35);
Warden_37.ctor = (Fn)J.F1(Warden_37_ctor).o;
Warden_37.Method(N.sleepPose, J.F0(Warden_37_sleepPose));
Warden_37.Method(N.wake, J.F0(Warden_37_wake));
Warden_37.Method(N.defeat, J.F0(Warden_37_defeat));
Warden_37.Getter(N.open, J.F0(Warden_37_get_open));
Warden_37.Method(N.close, J.F0(Warden_37_close));
Warden_37.Method(N.hitSphere, J.F0(Warden_37_hitSphere));
Warden_37.Method(N.update, J.F1(Warden_37_update));
Warden_37.Method(N.fireAt, J.F1(Warden_37_fireAt));
Warden_37.Method(N.waterAt, J.F2(Warden_37_waterAt));
Warden_37.Method(N.solidHit, J.F1(Warden_37_solidHit));
Warden_37.Method(N.targets, J.F2(Warden_37_targets));
Warden_37.Getter(N.lamps, J.F0(Warden_37_get_lamps));
SEGS_38 = 9d;
SEA_HIDE_39 = 13165804d;
Leviathan_40.Setup((Val)Guardian_35);
Leviathan_40.ctor = (Fn)J.F1(Leviathan_40_ctor).o;
Leviathan_40.Getter(N.pos2, J.F0(Leviathan_40_get_pos2));
Leviathan_40.Method(N.sleepPose, J.F0(Leviathan_40_sleepPose));
Leviathan_40.Method(N.wake, J.F0(Leviathan_40_wake));
Leviathan_40.Method(N.defeat, J.F0(Leviathan_40_defeat));
Leviathan_40.Getter(N.open, J.F0(Leviathan_40_get_open));
Leviathan_40.Method(N.close, J.F0(Leviathan_40_close));
Leviathan_40.Method(N.hitSphere, J.F0(Leviathan_40_hitSphere));
Leviathan_40.Method(N.update, J.F1(Leviathan_40_update));
Leviathan_40.Method(N.gust, J.F2(Leviathan_40_gust));
Leviathan_40.Method(N.fireAt, J.F1(Leviathan_40_fireAt));
Leviathan_40.Method(N.targets, J.F2(Leviathan_40_targets));
Titan_42.Setup((Val)Guardian_35);
Titan_42.ctor = (Fn)J.F1(Titan_42_ctor).o;
Titan_42.Method(N.sleepPose, J.F0(Titan_42_sleepPose));
Titan_42.Method(N.paint, J.F0(Titan_42_paint));
Titan_42.Getter(N.open, J.F0(Titan_42_get_open));
Titan_42.Method(N.close, J.F0(Titan_42_close));
Titan_42.Method(N.hitSphere, J.F0(Titan_42_hitSphere));
Titan_42.Method(N.update, J.F1(Titan_42_update));
Titan_42.Method(N.waterAt, J.F2(Titan_42_waterAt));
Titan_42.Method(N.fireAt, J.F1(Titan_42_fireAt));
Titan_42.Method(N.solidHit, J.F1(Titan_42_solidHit));
Titan_42.Method(N.targets, J.F3(Titan_42_targets));
Thornmother_43.Setup((Val)Guardian_35);
Thornmother_43.ctor = (Fn)J.F1(Thornmother_43_ctor).o;
Thornmother_43.Method(N.sleepPose, J.F0(Thornmother_43_sleepPose));
Thornmother_43.Getter(N.open, J.F0(Thornmother_43_get_open));
Thornmother_43.Method(N.close, J.F0(Thornmother_43_close));
Thornmother_43.Method(N.hitSphere, J.F0(Thornmother_43_hitSphere));
Thornmother_43.Method(N.update, J.F1(Thornmother_43_update));
Thornmother_43.Method(N.waterAt, J.F2(Thornmother_43_waterAt));
Thornmother_43.Method(N.fireAt, J.F2(Thornmother_43_fireAt));
Thornmother_43.Method(N.pound, J.F1(Thornmother_43_pound));
Thornmother_43.Method(N.targets, J.F3(Thornmother_43_targets));
Shade_44.Setup((Val)Guardian_35);
Shade_44.ctor = (Fn)J.F1(Shade_44_ctor).o;
Shade_44.Method(N.sleepPose, J.F0(Shade_44_sleepPose));
Shade_44.Method(N.litLamp, J.F0(Shade_44_litLamp));
Shade_44.Getter(N.open, J.F0(Shade_44_get_open));
Shade_44.Method(N.close, J.F0(Shade_44_close));
Shade_44.Method(N.hitSphere, J.F0(Shade_44_hitSphere));
Shade_44.Method(N.update, J.F1(Shade_44_update));
Shade_44.Method(N.hitAny, J.F3(Shade_44_hitAny));
Shade_44.Method(N.fireAt, J.F2(Shade_44_fireAt));
Shade_44.Method(N.waterAt, J.F2(Shade_44_waterAt));
Shade_44.Method(N.gust, J.F2(Shade_44_gust));
Shade_44.Method(N.pound, J.F1(Shade_44_pound));
Shade_44.Method(N.targets, J.F2(Shade_44_targets));
Sandwyrm_45.Setup((Val)Guardian_35);
Sandwyrm_45.ctor = (Fn)J.F1(Sandwyrm_45_ctor).o;
Sandwyrm_45.Method(N.sleepPose, J.F0(Sandwyrm_45_sleepPose));
Sandwyrm_45.Getter(N.open, J.F0(Sandwyrm_45_get_open));
Sandwyrm_45.Method(N.close, J.F0(Sandwyrm_45_close));
Sandwyrm_45.Method(N.hitSphere, J.F0(Sandwyrm_45_hitSphere));
Sandwyrm_45.Method(N.update, J.F1(Sandwyrm_45_update));
Sandwyrm_45.Method(N.waterAt, J.F2(Sandwyrm_45_waterAt));
Sandwyrm_45.Method(N.fireAt, J.F2(Sandwyrm_45_fireAt));
Sandwyrm_45.Method(N.gust, J.F2(Sandwyrm_45_gust));
Sandwyrm_45.Method(N.pound, J.F1(Sandwyrm_45_pound));
Sandwyrm_45.Method(N.targets, J.F3(Sandwyrm_45_targets));
Thunderhawk_46.Setup((Val)Guardian_35);
Thunderhawk_46.ctor = (Fn)J.F1(Thunderhawk_46_ctor).o;
Thunderhawk_46.Method(N.sleepPose, J.F0(Thunderhawk_46_sleepPose));
Thunderhawk_46.Getter(N.open, J.F0(Thunderhawk_46_get_open));
Thunderhawk_46.Method(N.close, J.F0(Thunderhawk_46_close));
Thunderhawk_46.Method(N.hitSphere, J.F0(Thunderhawk_46_hitSphere));
Thunderhawk_46.Method(N.update, J.F1(Thunderhawk_46_update));
Thunderhawk_46.Method(N.fireAt, J.F2(Thunderhawk_46_fireAt));
Thunderhawk_46.Method(N.waterAt, J.F2(Thunderhawk_46_waterAt));
Thunderhawk_46.Method(N.gust, J.F2(Thunderhawk_46_gust));
Thunderhawk_46.Method(N.pound, J.F1(Thunderhawk_46_pound));
Thunderhawk_46.Method(N.targets, J.F1(Thunderhawk_46_targets));
GKIND_COL_47 = J.O(L14, 9077928d, 16742960d, 10152191d, 3836632d, 13150328d);
Golem_48.Setup((Val)Guardian_35);
Golem_48.ctor = (Fn)J.F1(Golem_48_ctor).o;
Golem_48.Method(N.sleepPose, J.F0(Golem_48_sleepPose));
Golem_48.Method(N.setKind, J.F1(Golem_48_setKind));
Golem_48.Method(N.hitSphere, J.F0(Golem_48_hitSphere));
Golem_48.Method(N.hitBy, J.F2(Golem_48_hitBy));
Golem_48.Method(N.update, J.F1(Golem_48_update));
Golem_48.Method(N.fireAt, J.F2(Golem_48_fireAt));
Golem_48.Method(N.waterAt, J.F2(Golem_48_waterAt));
Golem_48.Method(N.gust, J.F2(Golem_48_gust));
Golem_48.Method(N.solidHit, J.F1(Golem_48_solidHit));
Golem_48.Method(N.targets, J.F1(Golem_48_targets));
Choir_49.Setup((Val)Guardian_35);
Choir_49.ctor = (Fn)J.F1(Choir_49_ctor).o;
Choir_49.Method(N.sleepPose, J.F0(Choir_49_sleepPose));
Choir_49.Method(N.place, J.F1(Choir_49_place));
Choir_49.Method(N.hitSphere, J.F0(Choir_49_hitSphere));
Choir_49.Method(N.strike, J.F1(Choir_49_strike));
Choir_49.Method(N.update, J.F1(Choir_49_update));
Choir_49.Method(N.fireAt, J.F2(Choir_49_fireAt));
Choir_49.Method(N.waterAt, J.F2(Choir_49_waterAt));
Choir_49.Method(N.gust, J.F2(Choir_49_gust));
Choir_49.Method(N.solidHit, J.F1(Choir_49_solidHit));
Choir_49.Method(N.targets, J.F1(Choir_49_targets));
Sporeking_50.Setup((Val)Guardian_35);
Sporeking_50.ctor = (Fn)J.F1(Sporeking_50_ctor).o;
Sporeking_50.Method(N.sleepPose, J.F0(Sporeking_50_sleepPose));
Sporeking_50.Getter(N.open, J.F0(Sporeking_50_get_open));
Sporeking_50.Method(N.close, J.F0(Sporeking_50_close));
Sporeking_50.Method(N.hitSphere, J.F0(Sporeking_50_hitSphere));
Sporeking_50.Method(N.burn, J.F1(Sporeking_50_burn));
Sporeking_50.Method(N.update, J.F1(Sporeking_50_update));
Sporeking_50.Method(N.fireAt, J.F2(Sporeking_50_fireAt));
Sporeking_50.Method(N.waterAt, J.F2(Sporeking_50_waterAt));
Sporeking_50.Method(N.gust, J.F2(Sporeking_50_gust));
Sporeking_50.Method(N.pound, J.F1(Sporeking_50_pound));
Sporeking_50.Method(N.solidHit, J.F1(Sporeking_50_solidHit));
Sporeking_50.Method(N.targets, J.F2(Sporeking_50_targets));
Maw_51.Setup((Val)Guardian_35);
Maw_51.ctor = (Fn)J.F1(Maw_51_ctor).o;
Maw_51.Method(N.setup, J.F0(Maw_51_setup));
Maw_51.Method(N.sleepPose, J.F0(Maw_51_sleepPose));
Maw_51.Getter(N.open, J.F0(Maw_51_get_open));
Maw_51.Method(N.close, J.F0(Maw_51_close));
Maw_51.Method(N.mouth, J.F0(Maw_51_mouth));
Maw_51.Method(N.hitSphere, J.F0(Maw_51_hitSphere));
Maw_51.Method(N.update, J.F1(Maw_51_update));
Maw_51.Method(N.fireAt, J.F2(Maw_51_fireAt));
Maw_51.Method(N.waterAt, J.F2(Maw_51_waterAt));
Maw_51.Method(N.gust, J.F2(Maw_51_gust));
Maw_51.Method(N.pound, J.F1(Maw_51_pound));
Maw_51.Method(N.solidHit, J.F1(Maw_51_solidHit));
Maw_51.Method(N.targets, J.F3(Maw_51_targets));
Toad_52.Setup((Val)Guardian_35);
Toad_52.ctor = (Fn)J.F1(Toad_52_ctor).o;
Toad_52.Method(N.setup, J.F0(Toad_52_setup));
Toad_52.Method(N.panPos, J.F1(Toad_52_panPos));
Toad_52.Method(N.sleepPose, J.F0(Toad_52_sleepPose));
Toad_52.Getter(N.open, J.F0(Toad_52_get_open));
Toad_52.Method(N.close, J.F0(Toad_52_close));
Toad_52.Method(N.hitSphere, J.F0(Toad_52_hitSphere));
Toad_52.Method(N.defeat, J.F0(Toad_52_defeat));
Toad_52.Method(N.update, J.F1(Toad_52_update));
Toad_52.Method(N.fireAt, J.F2(Toad_52_fireAt));
Toad_52.Method(N.waterAt, J.F2(Toad_52_waterAt));
Toad_52.Method(N.gust, J.F2(Toad_52_gust));
Toad_52.Method(N.pound, J.F1(Toad_52_pound));
Toad_52.Method(N.solidHit, J.F1(Toad_52_solidHit));
Toad_52.Method(N.targets, J.F1(Toad_52_targets));
Rumbleback_53.Setup((Val)Guardian_35);
Rumbleback_53.ctor = (Fn)J.F1(Rumbleback_53_ctor).o;
Rumbleback_53.Method(N.sleepPose, J.F0(Rumbleback_53_sleepPose));
Rumbleback_53.Getter(N.open, J.F0(Rumbleback_53_get_open));
Rumbleback_53.Method(N.close, J.F0(Rumbleback_53_close));
Rumbleback_53.Method(N.hitSphere, J.F0(Rumbleback_53_hitSphere));
Rumbleback_53.Method(N.stopped, J.F1(Rumbleback_53_stopped));
Rumbleback_53.Method(N.update, J.F1(Rumbleback_53_update));
Rumbleback_53.Method(N.fireAt, J.F2(Rumbleback_53_fireAt));
Rumbleback_53.Method(N.waterAt, J.F2(Rumbleback_53_waterAt));
Rumbleback_53.Method(N.gust, J.F2(Rumbleback_53_gust));
Rumbleback_53.Method(N.pound, J.F1(Rumbleback_53_pound));
Rumbleback_53.Method(N.solidHit, J.F1(Rumbleback_53_solidHit));
Rumbleback_53.Method(N.targets, J.F1(Rumbleback_53_targets));
Ringhorn_54.Setup((Val)Guardian_35);
Ringhorn_54.ctor = (Fn)J.F1(Ringhorn_54_ctor).o;
Ringhorn_54.Method(N.sleepPose, J.F0(Ringhorn_54_sleepPose));
Ringhorn_54.Method(N.facing, J.F0(Ringhorn_54_facing));
Ringhorn_54.Method(N.hitSphere, J.F0(Ringhorn_54_hitSphere));
Ringhorn_54.Method(N.backPoint, J.F0(Ringhorn_54_backPoint));
Ringhorn_54.Method(N.behind, J.F1(Ringhorn_54_behind));
Ringhorn_54.Method(N.close, J.F0(Ringhorn_54_close));
Ringhorn_54.Method(N.blow, J.F2(Ringhorn_54_blow));
Ringhorn_54.Method(N.update, J.F1(Ringhorn_54_update));
Ringhorn_54.Method(N.fireAt, J.F2(Ringhorn_54_fireAt));
Ringhorn_54.Method(N.waterAt, J.F2(Ringhorn_54_waterAt));
Ringhorn_54.Method(N.gust, J.F2(Ringhorn_54_gust));
Ringhorn_54.Method(N.windHit, J.F1(Ringhorn_54_windHit));
Ringhorn_54.Method(N.pound, J.F1(Ringhorn_54_pound));
Ringhorn_54.Method(N.solidHit, J.F1(Ringhorn_54_solidHit));
Ringhorn_54.Method(N.targets, J.F1(Ringhorn_54_targets));
Frostbark_55.Setup((Val)Guardian_35);
Frostbark_55.ctor = (Fn)J.F1(Frostbark_55_ctor).o;
Frostbark_55.Getter(N.armored, J.F0(Frostbark_55_get_armored));
Frostbark_55.Method(N.sleepPose, J.F0(Frostbark_55_sleepPose));
Frostbark_55.Method(N.wake, J.F0(Frostbark_55_wake));
Frostbark_55.Method(N.roar, J.F0(Frostbark_55_roar));
Frostbark_55.Method(N.close, J.F0(Frostbark_55_close));
Frostbark_55.Method(N.hitSphere, J.F0(Frostbark_55_hitSphere));
Frostbark_55.Method(N.update, J.F1(Frostbark_55_update));
Frostbark_55.Method(N.blow, J.F2(Frostbark_55_blow));
Frostbark_55.Method(N.fireAt, J.F2(Frostbark_55_fireAt));
Frostbark_55.Method(N.waterAt, J.F2(Frostbark_55_waterAt));
Frostbark_55.Method(N.pound, J.F1(Frostbark_55_pound));
Frostbark_55.Method(N.solidHit, J.F1(Frostbark_55_solidHit));
Frostbark_55.Method(N.targets, J.F2(Frostbark_55_targets));
Haywarden_56.Setup((Val)Guardian_35);
Haywarden_56.ctor = (Fn)J.F1(Haywarden_56_ctor).o;
Haywarden_56.Method(N.sleepPose, J.F0(Haywarden_56_sleepPose));
Haywarden_56.Method(N.paint, J.F0(Haywarden_56_paint));
Haywarden_56.Method(N.hitSphere, J.F0(Haywarden_56_hitSphere));
Haywarden_56.Method(N.ignite, J.F0(Haywarden_56_ignite));
Haywarden_56.Method(N.douse, J.F1(Haywarden_56_douse));
Haywarden_56.Method(N.close, J.F0(Haywarden_56_close));
Haywarden_56.Method(N.update, J.F1(Haywarden_56_update));
Haywarden_56.Method(N.fireAt, J.F2(Haywarden_56_fireAt));
Haywarden_56.Method(N.waterAt, J.F2(Haywarden_56_waterAt));
Haywarden_56.Method(N.gust, J.F2(Haywarden_56_gust));
Haywarden_56.Method(N.pound, J.F1(Haywarden_56_pound));
Haywarden_56.Method(N.solidHit, J.F1(Haywarden_56_solidHit));
Haywarden_56.Method(N.targets, J.F3(Haywarden_56_targets));
v3c_57 = (Val)new Three.Color();
MILL_OPEN_58 = 6.5d;
HOUND_DAZ_59 = 5d;
Gloamhound_60.Setup((Val)Guardian_35);
Gloamhound_60.ctor = (Fn)J.F1(Gloamhound_60_ctor).o;
Gloamhound_60.Getter(N.dazzled, J.F0(Gloamhound_60_get_dazzled));
Gloamhound_60.Method(N.lumbsNear, J.F1(Gloamhound_60_lumbsNear));
Gloamhound_60.Method(N.scares, J.F1(Gloamhound_60_scares));
Gloamhound_60.Method(N.sleepPose, J.F0(Gloamhound_60_sleepPose));
Gloamhound_60.Method(N.hitSphere, J.F0(Gloamhound_60_hitSphere));
Gloamhound_60.Method(N.close, J.F0(Gloamhound_60_close));
Gloamhound_60.Method(N.howl, J.F0(Gloamhound_60_howl));
Gloamhound_60.Method(N.update, J.F1(Gloamhound_60_update));
Gloamhound_60.Method(N.fireAt, J.F2(Gloamhound_60_fireAt));
Gloamhound_60.Method(N.waterAt, J.F0(Gloamhound_60_waterAt));
Gloamhound_60.Method(N.pound, J.F1(Gloamhound_60_pound));
Gloamhound_60.Method(N.solidHit, J.F1(Gloamhound_60_solidHit));
Gloamhound_60.Method(N.targets, J.F3(Gloamhound_60_targets));
Millwheel_61.Setup((Val)Guardian_35);
Millwheel_61.ctor = (Fn)J.F1(Millwheel_61_ctor).o;
Millwheel_61.Method(N.dammed, J.F1(Millwheel_61_dammed));
Millwheel_61.Getter(N.open, J.F0(Millwheel_61_get_open));
Millwheel_61.Method(N.sleepPose, J.F0(Millwheel_61_sleepPose));
Millwheel_61.Method(N.hitSphere, J.F0(Millwheel_61_hitSphere));
Millwheel_61.Method(N.close, J.F0(Millwheel_61_close));
Millwheel_61.Method(N.heave, J.F0(Millwheel_61_heave));
Millwheel_61.Method(N.update, J.F1(Millwheel_61_update));
Millwheel_61.Method(N.fireAt, J.F2(Millwheel_61_fireAt));
Millwheel_61.Method(N.waterAt, J.F2(Millwheel_61_waterAt));
Millwheel_61.Method(N.pound, J.F1(Millwheel_61_pound));
Millwheel_61.Method(N.solidHit, J.F1(Millwheel_61_solidHit));
Millwheel_61.Method(N.targets, J.F2(Millwheel_61_targets));
HAUL_OFF_62 = 6d;
Hauler_63.Setup((Val)Guardian_35);
Hauler_63.ctor = (Fn)J.F1(Hauler_63_ctor).o;
Hauler_63.Getter(N.off, J.F0(Hauler_63_get_off));
Hauler_63.Method(N.at, J.F2(Hauler_63_at));
Hauler_63.Method(N.sleepPose, J.F0(Hauler_63_sleepPose));
Hauler_63.Method(N.pose, J.F0(Hauler_63_pose));
Hauler_63.Method(N.hitSphere, J.F0(Hauler_63_hitSphere));
Hauler_63.Method(N.close, J.F0(Hauler_63_close));
Hauler_63.Method(N.rerail, J.F0(Hauler_63_rerail));
Hauler_63.Method(N.derail, J.F1(Hauler_63_derail));
Hauler_63.Method(N.update, J.F1(Hauler_63_update));
Hauler_63.Method(N.fireAt, J.F2(Hauler_63_fireAt));
Hauler_63.Method(N.waterAt, J.F2(Hauler_63_waterAt));
Hauler_63.Method(N.pound, J.F1(Hauler_63_pound));
Hauler_63.Method(N.solidHit, J.F1(Hauler_63_solidHit));
Hauler_63.Method(N.railAhead, J.F0(Hauler_63_railAhead));
Hauler_63.Method(N.targets, J.F3(Hauler_63_targets));
RAM_PULL_64 = 8d;
PIN_T_65 = 5d;
Ram_66.Setup((Val)Guardian_35);
Ram_66.ctor = (Fn)J.F1(Ram_66_ctor).o;
Ram_66.Method(N.stones, J.F0(Ram_66_stones));
Ram_66.Method(N.sleepPose, J.F0(Ram_66_sleepPose));
Ram_66.Method(N.reset, J.F0(Ram_66_reset));
Ram_66.Getter(N.open, J.F0(Ram_66_get_open));
Ram_66.Method(N.hitSphere, J.F0(Ram_66_hitSphere));
Ram_66.Method(N.close, J.F0(Ram_66_close));
Ram_66.Method(N.puller, J.F0(Ram_66_puller));
Ram_66.Method(N.tearFree, J.F0(Ram_66_tearFree));
Ram_66.Method(N.update, J.F1(Ram_66_update));
Ram_66.Method(N.pose, J.F0(Ram_66_pose));
Ram_66.Method(N.fireAt, J.F2(Ram_66_fireAt));
Ram_66.Method(N.waterAt, J.F2(Ram_66_waterAt));
Ram_66.Method(N.gust, J.F2(Ram_66_gust));
Ram_66.Method(N.pound, J.F1(Ram_66_pound));
Ram_66.Method(N.solidHit, J.F1(Ram_66_solidHit));
Ram_66.Method(N.targets, J.F3(Ram_66_targets));
BAKE_T_67 = 6d;
Daubgiant_68.Setup((Val)Guardian_35);
Daubgiant_68.ctor = (Fn)J.F1(Daubgiant_68_ctor).o;
Daubgiant_68.Method(N.sleepPose, J.F0(Daubgiant_68_sleepPose));
Daubgiant_68.Getter(N.open, J.F0(Daubgiant_68_get_open));
Daubgiant_68.Method(N.hitSphere, J.F0(Daubgiant_68_hitSphere));
Daubgiant_68.Method(N.close, J.F0(Daubgiant_68_close));
Daubgiant_68.Method(N.look, J.F0(Daubgiant_68_look));
Daubgiant_68.Method(N.bake, J.F0(Daubgiant_68_bake));
Daubgiant_68.Method(N.soften, J.F1(Daubgiant_68_soften));
Daubgiant_68.Method(N.update, J.F1(Daubgiant_68_update));
Daubgiant_68.Method(N.pose, J.F0(Daubgiant_68_pose));
Daubgiant_68.Method(N.fireAt, J.F2(Daubgiant_68_fireAt));
Daubgiant_68.Method(N.waterAt, J.F2(Daubgiant_68_waterAt));
Daubgiant_68.Method(N.gust, J.F2(Daubgiant_68_gust));
Daubgiant_68.Method(N.pound, J.F1(Daubgiant_68_pound));
Daubgiant_68.Method(N.solidHit, J.F1(Daubgiant_68_solidHit));
Daubgiant_68.Method(N.targets, J.F3(Daubgiant_68_targets));
DOWN_T_69 = 6d;
EYE_T_70 = 1.5d;
LEAP_T_71 = 1d;
HOLD_72 = 6d;
BELOW_73 = 5.4d;
CanopyKing_74.Setup((Val)Guardian_35);
CanopyKing_74.ctor = (Fn)J.F1(CanopyKing_74_ctor).o;
CanopyKing_74.Method(N.vines, J.F0(CanopyKing_74_vines));
CanopyKing_74.Method(N.hold, J.F2(CanopyKing_74_hold));
CanopyKing_74.Method(N.whole, J.F1(CanopyKing_74_whole));
CanopyKing_74.Method(N.unmark, J.F0(CanopyKing_74_unmark));
CanopyKing_74.Method(N.sleepPose, J.F0(CanopyKing_74_sleepPose));
CanopyKing_74.Method(N.reset, J.F0(CanopyKing_74_reset));
CanopyKing_74.Getter(N.open, J.F0(CanopyKing_74_get_open));
CanopyKing_74.Method(N.hitSphere, J.F0(CanopyKing_74_hitSphere));
CanopyKing_74.Method(N.close, J.F0(CanopyKing_74_close));
CanopyKing_74.Method(N.wake, J.F0(CanopyKing_74_wake));
CanopyKing_74.Method(N.pick, J.F1(CanopyKing_74_pick));
CanopyKing_74.Method(N.climb, J.F0(CanopyKing_74_climb));
CanopyKing_74.Method(N.update, J.F1(CanopyKing_74_update));
CanopyKing_74.Method(N.pose, J.F0(CanopyKing_74_pose));
CanopyKing_74.Method(N.fireAt, J.F2(CanopyKing_74_fireAt));
CanopyKing_74.Method(N.waterAt, J.F2(CanopyKing_74_waterAt));
CanopyKing_74.Method(N.gust, J.F2(CanopyKing_74_gust));
CanopyKing_74.Method(N.pound, J.F1(CanopyKing_74_pound));
CanopyKing_74.Method(N.solidHit, J.F1(CanopyKing_74_solidHit));
CanopyKing_74.Method(N.targets, J.F3(CanopyKing_74_targets));
RAM_V_75 = 9d;
HB_DOWN_76 = 6d;
HB_CLIMB_77 = 1.2d;
Hornback_78.Setup((Val)Guardian_35);
Hornback_78.ctor = (Fn)J.F1(Hornback_78_ctor).o;
Hornback_78.Method(N.sleepPose, J.F0(Hornback_78_sleepPose));
Hornback_78.Method(N.reset, J.F0(Hornback_78_reset));
Hornback_78.Getter(N.open, J.F0(Hornback_78_get_open));
Hornback_78.Method(N.hitSphere, J.F0(Hornback_78_hitSphere));
Hornback_78.Method(N.close, J.F0(Hornback_78_close));
Hornback_78.Method(N.wake, J.F0(Hornback_78_wake));
Hornback_78.Method(N.rammed, J.F2(Hornback_78_rammed));
Hornback_78.Method(N.update, J.F1(Hornback_78_update));
Hornback_78.Method(N.pose, J.F0(Hornback_78_pose));
Hornback_78.Method(N.fireAt, J.F2(Hornback_78_fireAt));
Hornback_78.Method(N.waterAt, J.F2(Hornback_78_waterAt));
Hornback_78.Method(N.gust, J.F2(Hornback_78_gust));
Hornback_78.Method(N.pound, J.F1(Hornback_78_pound));
Hornback_78.Method(N.solidHit, J.F1(Hornback_78_solidHit));
Hornback_78.Method(N.targets, J.F3(Hornback_78_targets));
MQ_R_79 = 11d;
MQ_V_80 = 7.5d;
MQ_OPEN_81 = 5.5d;
MQ_BOWL_82 = 10.5d;
Masquer_83.Setup((Val)Guardian_35);
Masquer_83.ctor = (Fn)J.F1(Masquer_83_ctor).o;
Masquer_83.Method(N.sleepPose, J.F0(Masquer_83_sleepPose));
Masquer_83.Method(N.reset, J.F0(Masquer_83_reset));
Masquer_83.Getter(N.open, J.F0(Masquer_83_get_open));
Masquer_83.Method(N.hitSphere, J.F0(Masquer_83_hitSphere));
Masquer_83.Method(N.close, J.F0(Masquer_83_close));
Masquer_83.Method(N.wake, J.F0(Masquer_83_wake));
Masquer_83.Method(N.across, J.F0(Masquer_83_across));
Masquer_83.Method(N.update, J.F1(Masquer_83_update));
Masquer_83.Method(N.pose, J.F0(Masquer_83_pose));
Masquer_83.Method(N.fireAt, J.F2(Masquer_83_fireAt));
Masquer_83.Method(N.waterAt, J.F2(Masquer_83_waterAt));
Masquer_83.Method(N.gust, J.F2(Masquer_83_gust));
Masquer_83.Method(N.pound, J.F1(Masquer_83_pound));
Masquer_83.Method(N.solidHit, J.F1(Masquer_83_solidHit));
Masquer_83.Method(N.targets, J.F3(Masquer_83_targets));
TK_V_84 = 16d;
TK_EYE_85 = 1.5d;
FOUND_T_86 = 6d;
Tusker_87.Setup((Val)Guardian_35);
Tusker_87.ctor = (Fn)J.F1(Tusker_87_ctor).o;
Tusker_87.Method(N.rink, J.F0(Tusker_87_rink));
Tusker_87.Method(N.sleepPose, J.F0(Tusker_87_sleepPose));
Tusker_87.Getter(N.open, J.F0(Tusker_87_get_open));
Tusker_87.Method(N.hitSphere, J.F0(Tusker_87_hitSphere));
Tusker_87.Method(N.close, J.F0(Tusker_87_close));
Tusker_87.Method(N.wake, J.F0(Tusker_87_wake));
Tusker_87.Method(N.free, J.F2(Tusker_87_free));
Tusker_87.Method(N.update, J.F1(Tusker_87_update));
Tusker_87.Method(N.pose, J.F0(Tusker_87_pose));
Tusker_87.Method(N.fireAt, J.F2(Tusker_87_fireAt));
Tusker_87.Method(N.waterAt, J.F2(Tusker_87_waterAt));
Tusker_87.Method(N.gust, J.F2(Tusker_87_gust));
Tusker_87.Method(N.pound, J.F1(Tusker_87_pound));
Tusker_87.Method(N.solidHit, J.F1(Tusker_87_solidHit));
Tusker_87.Method(N.targets, J.F3(Tusker_87_targets));
Guardians_88.Setup(default(Val));
Guardians_88.ctor = (Fn)J.F1(Guardians_88_ctor).o;
Guardians_88.Method(N.left, J.F0(Guardians_88_left));
Guardians_88.Getter(N.active, J.F0(Guardians_88_get_active));
Guardians_88.Method(N.restore, J.F0(Guardians_88_restore));
Guardians_88.Method(N.update, J.F1(Guardians_88_update));
Guardians_88.Method(N.interact, J.F0(Guardians_88_interact));
Guardians_88.Method(N.callOut, J.F0(Guardians_88_callOut));
Guardians_88.Method(N.pound, J.F2(Guardians_88_pound));
Guardians_88.Method(N.gust, J.F2(Guardians_88_gust));
Guardians_88.Method(N.fireAt, J.F2(Guardians_88_fireAt));
Guardians_88.Method(N.waterAt, J.F2(Guardians_88_waterAt));
Guardians_88.Method(N.solidHit, J.F1(Guardians_88_solidHit));
Guardians_88.Method(N.targets, J.F3(Guardians_88_targets));
return default(Val);
}
public static Val Guardian_35_ctor(Val self, Val G_91, Val id_92, Val name_93, Val isle_94, Val hp_95, Val cap_96) { _ = J.Set(self, N.G, ref S[0], G_91);
_ = J.Set(self, N.id, ref S[1], id_92);
_ = J.Set(self, N.name, ref S[2], name_93);
_ = J.Set(self, N.isle, ref S[3], isle_94);
_ = J.Set(self, N.maxHp, ref S[5], J.Set(self, N.hp, ref S[4], hp_95));
_ = J.Set(self, N.cap, ref S[6], cap_96);
_ = J.Set(self, N.state, ref S[7], "sleep");
_ = J.Set(self, N.t, ref S[8], 0d);
_ = J.Set(self, N.took, ref S[9], 0d);
_ = J.Set(self, N.hitT, ref S[10], 0d);
_ = J.Set(self, N.home, ref S[11], M_world.P_148(isle_94, 0d, 0d, 0d));
_ = J.Set(self, N.pos, ref S[14], J.M(J.Get(self, N.home, ref S[12]), N.clone, ref S[13]));
_ = J.Set(self, N.orbs, ref S[15], J.A());
_ = J.Set(self, N.rings, ref S[16], J.A());
_ = J.Set(self, N.obj, ref S[17], lvl_34((Val)new Three.Group(), isle_94));
_ = J.M(J.Get(G_91, N.scene, ref S[18]), N.add, ref S[19], J.Get(self, N.obj, ref S[20]));
return default(Val);
}
public static Val Guardian_35_get_dead(Val self) { return (Val)(!!J.T(J.GetK(J.Get(J.Get(J.Get(self, N.G, ref S[21]), N.state, ref S[22]), N.guard, ref S[23]), J.Get(self, N.id, ref S[24]))));
}
public static Val Guardian_35_get_awake(Val self) { return (Val)((!J.Eq(J.Get(self, N.state, ref S[25]), (Val)("sleep")) && !J.T(J.Get(self, N.dead, ref S[26]))));
}
public static Val Guardian_35_get_frac(Val self) { return (Val)((J.Gn(self, N.hp, ref S[27]) / J.Gn(self, N.maxHp, ref S[28])));
}
public static Val Guardian_35_get_anger(Val self) { Val f_97 = J.Get(self, N.frac, ref S[29]);
return (Val)(((J.N(f_97) <= 0.51d) ? 2d : ((J.N(f_97) <= 0.7d) ? 1d : 0d)));
}
public static Val Guardian_35_shouldWake(Val self) { Val G_98 = J.Get(self, N.G, ref S[30]);
Val p_99 = J.Get(J.Get(G_98, N.player, ref S[31]), N.pos, ref S[32]);
if ((((((J.T(J.Get(self, N.dead, ref S[33])) || J.T(J.Get(G_98, N.cut, ref S[34]))) || !J.Eq(J.Get(G_98, N.level, ref S[35]), J.Get(self, N.isle, ref S[36]))) || !J.T(J.GetK(J.Get(G_98, N.state, ref S[37]), J.Get(self, N.heartKey, ref S[38])))) || J.T(J.Get(G_98, N.peace, ref S[39]))) || J.T(J.M(J.Get(G_98, N.ui, ref S[40]), N.dialogueActive, ref S[41])))) { return (Val)(false);
}
if (J.Eq(J.Get(self, N.since, ref S[42]), default(Val))) { _ = J.Set(self, N.since, ref S[44], J.Get(G_98, N.time, ref S[43]));
_ = J.M(G_98, N.hintOnce, ref S[45], ("guard-near-" + J.S(J.Get(self, N.id, ref S[46]))), "Something old sleeps near the heart of this isle. It will wake when you come close again.", 9d);
}
return (Val)((((J.N(J.Get(G_98, N.time, ref S[49])) - J.N(J.Get(self, N.since, ref S[50]))) > 20d) && (Lib.Hypot((J.Xn(p_99, ref S[57]) - J.Xn(J.Get(self, N.home, ref S[58]), ref S[59])), (J.Zn(p_99, ref S[60]) - J.Zn(J.Get(self, N.home, ref S[61]), ref S[62]))) < 13d)));
}
public static Val Guardian_35_near(Val self) { Val G_100 = J.Get(self, N.G, ref S[63]);
Val p_101 = J.Get(J.Get(G_100, N.player, ref S[64]), N.pos, ref S[65]);
return (Val)((((((((!J.T((J.NN(out Val t4, J.Get(G_100, N.cold, ref S[66])) ? J.M(t4, N.tells, ref S[67], J.Get(self, N.isle, ref S[68])) : default(Val))) && !J.T(J.Get(self, N.dead, ref S[69]))) && J.Eq(J.Get(self, N.state, ref S[70]), (Val)("sleep"))) && J.Eq(J.Get(G_100, N.level, ref S[71]), J.Get(self, N.isle, ref S[72]))) && !J.T(J.GetK(J.Get(G_100, N.state, ref S[73]), J.Get(self, N.heartKey, ref S[74])))) && !J.T((J.NN(out Val t5, J.GetK(J.Get(G_100, N.heartOf, ref S[75]), J.Get(self, N.isle, ref S[76]))) ? J.Get(t5, N.ready, ref S[77]) : default(Val)))) && (Lib.Hypot((J.Xn(p_101, ref S[84]) - J.Xn(J.Get(self, N.home, ref S[85]), ref S[86])), (J.Zn(p_101, ref S[87]) - J.Zn(J.Get(self, N.home, ref S[88]), ref S[89]))) < 9d)) && (Math.Abs((J.Yn(p_101, ref S[93]) - J.Yn(J.Get(self, N.home, ref S[94]), ref S[95]))) < 8d)));
}
public static Val Guardian_35_wake(Val self) { Val G_102 = J.Get(self, N.G, ref S[96]);
_ = J.Set(self, N.state, ref S[97], "fight");
_ = J.Set(self, N.hp, ref S[99], J.Get(self, N.maxHp, ref S[98]));
_ = J.Set(self, N.took, ref S[100], 0d);
_ = J.M(J.Get(G_102, N.ui, ref S[101]), N.banner, ref S[102], "a guardian stirs", J.Get(self, N.name, ref S[103]), J.Get(self, N.intro, ref S[104]));
_ = J.M(J.Get(G_102, N.ui, ref S[105]), N.objective, ref S[106], string.Concat("Defeat ", J.S(J.Get(self, N.name, ref S[107]))), 10d);
_ = M_audio.sfx_20((Val)("thunder"), default(Val));
_ = J.M(G_102, N.shake, ref S[108], 0.6d);
_ = M_input.rumble_8(1d, 0.8d, 500d);
return default(Val);
}
public static Val Guardian_35_reset(Val self) { _ = J.Set(self, N.state, ref S[109], "sleep");
_ = J.Set(self, N.hp, ref S[111], J.Get(self, N.maxHp, ref S[110]));
_ = J.M(self, N.clear, ref S[112]);
_ = J.M(self, N.sleepPose, ref S[113]);
return default(Val);
}
public static Val Guardian_35_clear(Val self) { { Arr t6 = J.It(J.Get(self, N.orbs, ref S[114])); for (int it6 = 0; it6 < t6.n; it6++) { Val o_103 = t6.a[it6];
{ _ = J.M(J.Get(J.Get(self, N.G, ref S[115]), N.scene, ref S[116]), N.remove, ref S[117], J.Get(o_103, N.mesh, ref S[118]));
} } }
{ Arr t7 = J.It(J.Get(self, N.rings, ref S[119])); for (int it7 = 0; it7 < t7.n; it7++) { Val r_104 = t7.a[it7];
{ _ = J.M(J.Get(J.Get(self, N.G, ref S[120]), N.scene, ref S[121]), N.remove, ref S[122], J.Get(r_104, N.mesh, ref S[123]));
} } }
_ = J.Set(self, N.orbs, ref S[124], J.A());
_ = J.Set(self, N.rings, ref S[125], J.A());
return default(Val);
}
public static Val Guardian_35_hurt(Val self, Val n_105, Val at_106) { Val G_107 = J.Get(self, N.G, ref S[126]);
if (J.Ge(J.Get(self, N.took, ref S[129]), J.Get(self, N.cap, ref S[130]))) { _ = J.M(self, N.clang, ref S[131], at_106);
return default(Val);
}
double d_108 = Lib.Min(J.N(n_105), (J.N(J.Get(self, N.cap, ref S[132])) - J.N(J.Get(self, N.took, ref S[133]))));
Val calm_109 = J.Get(self, N.anger, ref S[134]);
_ = J.Set(self, N.hp, ref S[136], (J.Gn(self, N.hp, ref S[135]) - d_108));
_ = J.Set(self, N.took, ref S[138], J.Add(J.Get(self, N.took, ref S[137]), (Val)(d_108)));
_ = J.Set(self, N.hitT, ref S[139], 0.2d);
_ = M_audio.sfx_20((Val)("hit"), default(Val));
_ = J.M(G_107, N.shake, ref S[140], 0.25d);
_ = M_fx.burst_22(at_106, J.O(L0, 20d, 16765562d, 7d, 0.6d, 0.5d));
if ((J.Gn(self, N.hp, ref S[142]) <= 0d)) { _ = J.M(self, N.defeat, ref S[143]);
return default(Val);
}
if (J.Ge(J.Get(self, N.took, ref S[146]), J.Get(self, N.cap, ref S[147]))) { _ = J.M(self, N.close, ref S[148]);
}
if (J.Gt(J.Get(self, N.anger, ref S[150]), calm_109)) { _ = M_audio.sfx_20((Val)("growl"), default(Val));
_ = J.M(G_107, N.shake, ref S[151], 0.45d);
_ = M_input.rumble_8(0.7d, 0.5d, 300d);
_ = M_fx.burst_22(J.M(J.M(J.Get(self, N.pos, ref S[152]), N.clone, ref S[153]), N.setY, ref S[154], (J.Yn(J.Get(self, N.pos, ref S[155]), ref S[156]) + 3d)), J.O(L0, 40d, 16738890d, 9d, 0.7d, 0.6d));
if (J.Eq(J.Get(self, N.anger, ref S[157]), (Val)(2d))) { _ = J.M(G_107, N.hintOnce, ref S[158], "guard-angry", "Now it is angry. It attacks faster, and its shots spread out. Slip between them.", 7d);
}
}
return default(Val);
}
public static Val Guardian_35_clang(Val self, Val at_110) { _ = J.Set(self, N.hitT, ref S[159], 0.1d);
_ = M_audio.sfx_20((Val)("clang"), default(Val));
_ = M_fx.burst_22(at_110, J.O(L0, 8d, 14673663d, 5d, 0.3d, 0.35d));
_ = J.M(J.Get(self, N.G, ref S[160]), N.hintOnce, ref S[161], ("guard-" + J.S(J.Get(self, N.id, ref S[162]))), J.Get(self, N.hint, ref S[163]), 9d);
return default(Val);
}
public static Val Guardian_35_defeat(Val self) { Val G_111 = J.Get(self, N.G, ref S[164]);
Val s_112 = J.Get(G_111, N.state, ref S[165]);
_ = J.SetK(J.Get(s_112, N.guard, ref S[168]), J.Get(self, N.id, ref S[167]), 1d);
_ = J.Set(self, N.state, ref S[169], "sleep");
_ = J.M(self, N.clear, ref S[170]);
_ = J.Set(J.Get(self, N.obj, ref S[172]), N.visible, ref S[173], false);
_ = J.Set(s_112, N.maxHp, ref S[175], (J.Gn(s_112, N.maxHp, ref S[174]) + 1d));
_ = J.Set(J.Get(G_111, N.player, ref S[178]), N.maxHp, ref S[179], J.Get(s_112, N.maxHp, ref S[177]));
_ = J.Set(J.Get(G_111, N.player, ref S[182]), N.hp, ref S[183], J.Get(s_112, N.maxHp, ref S[181]));
_ = J.M(G_111, N.addMotes, ref S[184], 60d);
_ = M_audio.sfx_20((Val)("heart"), default(Val));
_ = M_audio.sfx_20((Val)("chime"), default(Val));
_ = M_input.rumble_8(1d, 1d, 700d);
_ = J.M(G_111, N.shake, ref S[185], 0.7d);
_ = M_fx.burst_22(J.M(J.M(J.Get(self, N.pos, ref S[186]), N.clone, ref S[187]), N.setY, ref S[188], (J.Yn(J.Get(self, N.pos, ref S[189]), ref S[190]) + 3d)), J.O(L1, 160d, 16771232d, 12d, 1.8d, 0.7d, 5d));
_ = J.M(J.Get(G_111, N.ui, ref S[191]), N.banner, ref S[192], "guardian defeated", J.Get(self, N.name, ref S[193]), "One more heart, and 60 motes");
Val h_113 = J.GetK(J.Get(G_111, N.heartOf, ref S[194]), J.Get(self, N.isle, ref S[195]));
if ((J.T(h_113) && !J.T(J.GetK(s_112, J.Get(self, N.heartKey, ref S[196]))))) { _ = J.M(h_113, N.setProgress, ref S[197], 3d);
_ = J.M(J.Get(G_111, N.ui, ref S[198]), N.objective, ref S[199], "Its shadow is off the heartstone. Wake it", 14d);
} else { _ = J.M(J.Get(G_111, N.ui, ref S[200]), N.objective, ref S[201], string.Concat(J.S(J.Get(self, N.name, ref S[202])), " rests. ", J.S(J.M(J.Get(G_111, N.guardians, ref S[203]), N.left, ref S[204]))), 12d);
}
if (J.NN(out Val t12, J.Get(G_111, N.charms, ref S[205]))) { _ = J.M(t12, N.found, ref S[206], J.Get(self, N.id, ref S[207])); }
_ = J.M(G_111, N.save, ref S[208]);
return default(Val);
}
public static Val Guardian_35_shoot(Val self, Val from_114, Val to_115, Val speed_116, Val color_117, Val p14_4) { Val arc_118 = J.Def(p14_4) ? p14_4 : (Val)(0d);
double x_119 = (J.Xn(to_115, ref S[209]) - J.Xn(from_114, ref S[210]));
double z_120 = (J.Zn(to_115, ref S[211]) - J.Zn(from_114, ref S[212]));
double y_121 = J.Yn(to_115, ref S[213]);
_ = J.M(self, N.orb, ref S[214], from_114, to_115, speed_116, color_117, arc_118);
_ = M_audio.sfx_20((Val)("tide"), default(Val));
if ((J.Eq(J.Get(self, N.anger, ref S[215]), (Val)(2d)) && !J.T(J.Get(self, N.fans, ref S[216])))) { { Arr t13 = (kept132 ??= J.It(J.A((-0.32d), 0.32d))); for (int it13 = 0; it13 < t13.n; it13++) { Val a_122 = t13.a[it13];
{ double c_123 = Lib.Cos(J.N(a_122));
double s_124 = Lib.Sin(J.N(a_122));
_ = J.M(self, N.orb, ref S[217], from_114, (Val)new Three.Vector3(((J.Xn(from_114, ref S[218]) + (x_119 * c_123)) - (z_120 * s_124)), y_121, ((J.Zn(from_114, ref S[219]) + (x_119 * s_124)) + (z_120 * c_123))), speed_116, color_117, arc_118);
} } }
}
return default(Val);
}
public static Val Guardian_35_orb(Val self, Val from_125, Val to_126, Val speed_127, Val color_128, Val arc_129) { Val G_130 = J.Get(self, N.G, ref S[220]);
Val m_131 = (Val)new Three.Mesh(orbGeo_32, (Val)new Three.MeshBasicMaterial(J.O(L2, color_128)));
_ = J.M(m_131, N.add, ref S[221], M_fx.glowSprite_24(color_128, 2.6d, 0.7d));
_ = J.M(J.Get(G_130, N.scene, ref S[222]), N.add, ref S[223], m_131);
Val vel_132 = J.M(J.M(to_126, N.clone, ref S[224]), N.sub, ref S[225], from_125);
double d_133 = J.N(J.M(vel_132, N.length, ref S[226]));
_ = J.M(J.M(vel_132, N.normalize, ref S[227]), N.multiplyScalar, ref S[228], speed_127);
if (J.T(arc_129)) { _ = J.Set(vel_132, N.y, ref S[230], (J.Yn(vel_132, ref S[229]) + ((J.N(arc_129) * d_133) / J.N(speed_127))));
}
_ = J.M(J.Get(self, N.orbs, ref S[231]), N.push, ref S[232], J.O(L3, m_131, J.M(from_125, N.clone, ref S[233]), vel_132, 4d, color_128, (J.T(arc_129) ? (2d * J.N(arc_129)) : 0d)));
return default(Val);
}
public static Val Guardian_35_ringOut(Val self, Val at_134, Val color_135, Val speed_136) { Val m_137 = (Val)new Three.Mesh(ringGeo_33, (Val)new Three.MeshBasicMaterial(J.O(L2, color_135)));
_ = J.Set(J.Get(m_137, N.rotation, ref S[235]), N.x, ref S[236], (Math.PI / 2d));
_ = J.M(J.Get(m_137, N.position, ref S[237]), N.set, ref S[238], J.X(at_134, ref S[239]), (J.Yn(at_134, ref S[240]) + 0.35d), J.Z(at_134, ref S[241]));
_ = J.M(J.Get(J.Get(self, N.G, ref S[242]), N.scene, ref S[243]), N.add, ref S[244], m_137);
_ = J.M(J.Get(self, N.rings, ref S[245]), N.push, ref S[246], J.O(L4, m_137, 1.5d, false, J.M(at_134, N.clone, ref S[247]), speed_136));
_ = M_audio.sfx_20((Val)("terra"), default(Val));
_ = J.M(J.Get(self, N.G, ref S[248]), N.shake, ref S[249], 0.3d);
return default(Val);
}
public static Val Guardian_35_updateShots(Val self, Val dt_138) { Val G_139 = J.Get(self, N.G, ref S[250]);
Val pl_140 = J.Get(G_139, N.player, ref S[251]);
{ double i_141 = (J.Len(J.Get(self, N.orbs, ref S[252])) - 1d);
for (; (i_141 >= 0d); i_141--) { { Val o_142 = default(Val);
o_142 = J.At(J.Get(self, N.orbs, ref S[253]), i_141);
_ = J.Set(o_142, N.life, ref S[255], (J.Gn(o_142, N.life, ref S[254]) - J.N(dt_138)));
_ = J.Set(J.Tmp(out Val t15, J.Get(o_142, N.vel, ref S[256])), N.y, ref S[259], (J.Yn(t15, ref S[257]) - (J.N(J.Get(o_142, N.g, ref S[258])) * J.N(dt_138))));
_ = J.M(J.Get(o_142, N.pos, ref S[260]), N.addScaledVector, ref S[261], J.Get(o_142, N.vel, ref S[262]), dt_138);
_ = J.M(J.Get(J.Get(o_142, N.mesh, ref S[263]), N.position, ref S[264]), N.copy, ref S[265], J.Get(o_142, N.pos, ref S[266]));
if ((Lib.Random() < (J.N(dt_138) * 30d))) { _ = M_fx.spawn_19(J.Get(o_142, N.pos, ref S[267]), J.O(L5, 0d, 0.5d, 0d), J.O(L6, J.Get(o_142, N.color, ref S[268]), 0.4d, 0.4d));
}
bool hitP_143 = (J.N(J.M(J.Get(o_142, N.pos, ref S[278]), N.distanceTo, ref S[279], J.M(v3_30, N.set, ref S[280], J.X(J.Get(pl_140, N.pos, ref S[281]), ref S[282]), (J.Yn(J.Get(pl_140, N.pos, ref S[283]), ref S[284]) + 1d), J.Z(J.Get(pl_140, N.pos, ref S[285]), ref S[286])))) < 1.3d);
if (hitP_143) { _ = J.M(pl_140, N.hurt, ref S[287], J.Get(o_142, N.pos, ref S[288]), G_139);
}
Val blocked_144 = J.M(J.Get(G_139, N.platforms, ref S[289]), N.some, ref S[290], J.F1((_18, c_145) => (J.T(out Val t16, (J.T(out Val t17, (J.T(out Val t18, (J.T(out Val t19, J.Get(c_145, N.solid, ref S[291])) ? (Val)(!J.Eq(J.Get(c_145, N.@base, ref S[292]), default(Val))) : t19)) ? (Val)((J.Yn(J.Get(o_142, N.pos, ref S[296]), ref S[297]) < J.N(J.Add(J.Get(c_145, N.top, ref S[298]), (Val)(0.3d))))) : t18)) ? (Val)((J.Yn(J.Get(o_142, N.pos, ref S[302]), ref S[303]) > (J.N(J.Get(c_145, N.@base, ref S[304])) - 0.5d))) : t17)) ? (Val)(((Math.Pow((J.Xn(J.Get(o_142, N.pos, ref S[312]), ref S[313]) - J.Xn(c_145, ref S[314])), 2d) + Math.Pow((J.Zn(J.Get(o_142, N.pos, ref S[315]), ref S[316]) - J.Zn(c_145, ref S[317])), 2d)) < Math.Pow((J.Gn(c_145, N.r, ref S[318]) + 0.3d), 2d))) : t16)));
if ((((hitP_143 || J.T(blocked_144)) || (J.Gn(o_142, N.life, ref S[320]) <= 0d)) || (J.Yn(J.Get(o_142, N.pos, ref S[329]), ref S[330]) < (M_world.groundAt_145(J.Xn(J.Get(o_142, N.pos, ref S[331]), ref S[332]), J.Zn(J.Get(o_142, N.pos, ref S[333]), ref S[334]), (J.Yn(J.Get(o_142, N.pos, ref S[335]), ref S[336]) + 2d)) + 0.2d)))) { _ = M_fx.burst_22(J.Get(o_142, N.pos, ref S[337]), J.O(L0, 14d, J.Get(o_142, N.color, ref S[338]), 5d, 0.5d, 0.45d));
_ = J.M(J.Get(G_139, N.scene, ref S[339]), N.remove, ref S[340], J.Get(o_142, N.mesh, ref S[341]));
_ = J.M(J.Get(self, N.orbs, ref S[342]), N.splice, ref S[343], i_141, 1d);
}
} } }
{ double i_146 = (J.Len(J.Get(self, N.rings, ref S[344])) - 1d);
for (; (i_146 >= 0d); i_146--) { { Val r_147 = J.At(J.Get(self, N.rings, ref S[345]), i_146);
double pd_148 = Lib.Hypot((J.Xn(J.Get(pl_140, N.pos, ref S[346]), ref S[347]) - J.Xn(J.Get(r_147, N.at, ref S[348]), ref S[349])), (J.Zn(J.Get(pl_140, N.pos, ref S[350]), ref S[351]) - J.Zn(J.Get(r_147, N.at, ref S[352]), ref S[353])));
_ = J.Set(r_147, N.r, ref S[356], (J.Gn(r_147, N.r, ref S[354]) + (J.Gn(r_147, N.speed, ref S[355]) * J.N(dt_138))));
_ = J.M(J.Get(J.Get(r_147, N.mesh, ref S[357]), N.scale, ref S[358]), N.set, ref S[359], J.Get(r_147, N.r, ref S[360]), J.Get(r_147, N.r, ref S[361]), 6d);
if ((((!J.T(J.Get(r_147, N.hit, ref S[362])) && (Math.Abs((pd_148 - J.Gn(r_147, N.r, ref S[364]))) < 0.8d)) && (J.Yn(J.Get(pl_140, N.pos, ref S[369]), ref S[370]) < (J.Yn(J.Get(r_147, N.at, ref S[371]), ref S[372]) + 1.1d))) && (Math.Abs((J.Yn(J.Get(pl_140, N.pos, ref S[377]), ref S[378]) - J.Yn(J.Get(r_147, N.at, ref S[379]), ref S[380]))) < 3d))) { _ = J.Set(r_147, N.hit, ref S[381], true);
_ = J.M(pl_140, N.hurt, ref S[382], J.Get(r_147, N.at, ref S[383]), G_139);
}
if ((J.Gn(r_147, N.r, ref S[385]) > 22d)) { _ = J.M(J.Get(G_139, N.scene, ref S[386]), N.remove, ref S[387], J.Get(r_147, N.mesh, ref S[388]));
_ = J.M(J.Get(self, N.rings, ref S[389]), N.splice, ref S[390], i_146, 1d);
}
} } }
return default(Val);
}
public static Val Guardian_35_touch(Val self, Val R_149, Val top_150) { Val G_151 = J.Get(self, N.G, ref S[391]);
Val pl_152 = J.Get(G_151, N.player, ref S[392]);
double dx_153 = (J.Xn(J.Get(pl_152, N.pos, ref S[393]), ref S[394]) - J.Xn(J.Get(self, N.pos, ref S[395]), ref S[396]));
double dz_154 = (J.Zn(J.Get(pl_152, N.pos, ref S[397]), ref S[398]) - J.Zn(J.Get(self, N.pos, ref S[399]), ref S[400]));
double d_155 = (J.T(out double t20, Lib.Hypot(dx_153, dz_154)) ? t20 : 1d);
if ((((d_155 < J.N(R_149)) && (J.Yn(J.Get(pl_152, N.pos, ref S[405]), ref S[406]) < J.N(J.Add(J.Y(J.Get(self, N.pos, ref S[407]), ref S[408]), top_150)))) && (J.Yn(J.Get(pl_152, N.pos, ref S[413]), ref S[414]) > (J.Yn(J.Get(self, N.pos, ref S[415]), ref S[416]) - 1d)))) { _ = J.Set(J.Get(pl_152, N.pos, ref S[420]), N.x, ref S[421], (J.Xn(J.Get(self, N.pos, ref S[418]), ref S[419]) + ((dx_153 / d_155) * J.N(R_149))));
_ = J.Set(J.Get(pl_152, N.pos, ref S[425]), N.z, ref S[426], (J.Zn(J.Get(self, N.pos, ref S[423]), ref S[424]) + ((dz_154 / d_155) * J.N(R_149))));
_ = J.M(pl_152, N.hurt, ref S[427], J.Get(self, N.pos, ref S[428]), G_151);
}
return default(Val);
}
public static Val Guardian_35_tick(Val self, Val dt_156) { Val G_157 = J.Get(self, N.G, ref S[429]);
if (J.T(J.Get(self, N.dead, ref S[430]))) { _ = J.Set(J.Get(self, N.obj, ref S[432]), N.visible, ref S[433], false);
return (Val)(false);
}
_ = J.Set(self, N.t, ref S[435], J.Add(J.Get(self, N.t, ref S[434]), dt_156));
_ = J.Set(self, N.hitT, ref S[437], (J.Gn(self, N.hitT, ref S[436]) - J.N(dt_156)));
if (J.Eq(J.Get(self, N.state, ref S[438]), (Val)("sleep"))) { if (J.T(J.M(self, N.shouldWake, ref S[439]))) { _ = J.M(self, N.wake, ref S[440]);
} else { _ = J.M(self, N.sleepPose, ref S[441], dt_156);
return (Val)(false);
}
}
Val p_158 = J.Get(J.Get(G_157, N.player, ref S[442]), N.pos, ref S[443]);
if (((!J.Eq(J.Get(G_157, N.level, ref S[444]), J.Get(self, N.isle, ref S[445])) || (Lib.Hypot((J.Xn(p_158, ref S[452]) - J.Xn(J.Get(self, N.home, ref S[453]), ref S[454])), (J.Zn(p_158, ref S[455]) - J.Zn(J.Get(self, N.home, ref S[456]), ref S[457]))) > 48d)) || (J.Gn(J.Get(G_157, N.player, ref S[460]), N.hp, ref S[461]) <= 0d))) { _ = J.M(self, N.reset, ref S[462]);
return (Val)(false);
}
if ((J.Gn(self, N.shotT, ref S[464]) > 0.3d)) { _ = J.Set(self, N.shotT, ref S[467], (J.Gn(self, N.shotT, ref S[465]) - ((J.N(dt_156) * J.N(J.Get(self, N.anger, ref S[466]))) * 0.25d)));
}
_ = J.M(self, N.updateShots, ref S[468], dt_156);
return (Val)(true);
}
public static Val Guardian_35_sleepPose(Val self) { return default(Val);
}
public static Val Sentinel_36_ctor(Val self, Val G_159) { Val g_161 = default(Val);
_ = Guardian_35_ctor(self, G_159, "clock", "the Brass Sentinel", "clock", 8d, 4d);
_ = J.Set(self, N.heartKey, ref S[469], "heart11");
_ = J.Set(self, N.intro, ref S[470], "Its mainspring is on its back");
_ = J.Set(self, N.hint, ref S[471], "Its front is armoured. Get behind it and gust the big gear on its back.");
_ = J.Set(self, N.yaw, ref S[472], Math.PI);
_ = J.Set(self, N.stall, ref S[473], 0d);
_ = J.Set(self, N.wind, ref S[474], 0d);
_ = J.Set(self, N.shotT, ref S[475], 3d);
_ = J.Set(self, N.stompT, ref S[476], 2d);
_ = J.Set(self, N.walk, ref S[477], 0d);
_ = J.Set(self, N.home, ref S[478], M_world.P_148((Val)("clock"), 0d, 9d, 0d));
_ = J.M(J.Get(self, N.pos, ref S[479]), N.copy, ref S[480], J.Get(self, N.home, ref S[481]));
Val brass_160 = M_shaders.patchLit_16((Val)new Three.MeshLambertMaterial(J.O(L7, 13146696d, 2759174d, true)));
g_161 = J.Get(self, N.obj, ref S[482]);
Val add_162(Val geo_164, Val mat_165, double x_166, double y_167, double z_168, Val p23_5) { Val par_169 = J.Def(p23_5) ? p23_5 : g_161;
Val m_170 = (Val)new Three.Mesh(geo_164, mat_165);
_ = J.M(J.Get(m_170, N.position, ref S[483]), N.set, ref S[484], x_166, y_167, z_168);
_ = J.Set(m_170, N.castShadow, ref S[485], true);
_ = J.M(par_169, N.add, ref S[486], m_170);
return m_170;
}
{ Val q_171 = J.M(M_beasts.BEASTS_24, N.sentinel, ref S[487], g_161);
_ = J.Set(self, N.legs, ref S[489], J.Get(q_171, N.legs, ref S[488]));
_ = J.Set(self, N.torso, ref S[491], J.Get(q_171, N.torso, ref S[490]));
_ = J.Set(self, N.eye, ref S[493], J.Get(q_171, N.eye, ref S[492]));
_ = J.Set(self, N.door, ref S[495], J.Get(q_171, N.door, ref S[494]));
}
_ = J.Set(self, N.core, ref S[496], add_162((Val)new Three.IcosahedronGeometry(0.6d, 1d), (Val)new Three.MeshBasicMaterial(J.O(L2, 16765562d)), 0d, 4.4d, 0.95d, default(Val)));
_ = J.Set(J.Get(self, N.core, ref S[498]), N.visible, ref S[499], false);
_ = J.Set(self, N.gear, ref S[500], (Val)new Three.Group());
_ = J.M(J.Get(J.Get(self, N.gear, ref S[501]), N.position, ref S[502]), N.set, ref S[503], 0d, 4.6d, (-1.35d));
_ = J.M(g_161, N.add, ref S[504], J.Get(self, N.gear, ref S[505]));
Val rim_163 = add_162((Val)new Three.CylinderGeometry(1.4d, 1.4d, 0.3d, 20d), brass_160, 0d, 0d, 0d, J.Get(self, N.gear, ref S[506]));
_ = J.Set(J.Get(rim_163, N.rotation, ref S[508]), N.x, ref S[509], (Math.PI / 2d));
{ double k_172 = 0d;
for (; (k_172 < 10d); k_172++) { { double a_173 = (((k_172 / 10d) * Math.PI) * 2d);
Val tth_174 = add_162((Val)new Three.BoxGeometry(0.4d, 0.4d, 0.3d), brass_160, (Lib.Cos(a_173) * 1.55d), (Lib.Sin(a_173) * 1.55d), 0d, J.Get(self, N.gear, ref S[510]));
_ = J.Set(J.Get(tth_174, N.rotation, ref S[512]), N.z, ref S[513], a_173);
} } }
_ = J.Set(self, N.gearGlow, ref S[514], M_fx.glowSprite_24((Val)(16767120d), 4d, 0.35d));
_ = J.M(J.Get(J.Get(self, N.gearGlow, ref S[515]), N.position, ref S[516]), N.copy, ref S[517], J.Get(J.Get(self, N.gear, ref S[518]), N.position, ref S[519]));
_ = J.M(g_161, N.add, ref S[520], J.Get(self, N.gearGlow, ref S[521]));
_ = J.M(self, N.sleepPose, ref S[522]);
return default(Val);
}
public static Val Sentinel_36_sleepPose(Val self) { _ = J.M(J.Get(self, N.pos, ref S[523]), N.copy, ref S[524], J.Get(self, N.home, ref S[525]));
_ = J.Set(self, N.yaw, ref S[526], Math.PI);
_ = J.Set(self, N.stall, ref S[527], 0d);
_ = J.Set(self, N.wind, ref S[528], 0d);
_ = J.M(J.Get(J.Get(self, N.obj, ref S[529]), N.position, ref S[530]), N.copy, ref S[531], J.Get(self, N.pos, ref S[532]));
_ = J.Set(J.Get(J.Get(self, N.obj, ref S[536]), N.rotation, ref S[537]), N.y, ref S[538], J.Get(self, N.yaw, ref S[535]));
_ = J.Set(J.Get(self, N.obj, ref S[541]), N.visible, ref S[542], !J.T(J.Get(self, N.dead, ref S[540])));
_ = J.Set(J.Get(self, N.core, ref S[544]), N.visible, ref S[545], false);
_ = J.Set(J.Get(self, N.door, ref S[547]), N.visible, ref S[548], true);
return default(Val);
}
public static Val Sentinel_36_get_open(Val self) { return (Val)(((J.N(J.Get(self, N.stall, ref S[550])) > 0d) && (J.N(J.Get(self, N.wind, ref S[552])) <= 0d)));
}
public static Val Sentinel_36_close(Val self) { _ = J.Set(self, N.stall, ref S[554], Lib.Min(J.N(J.Get(self, N.stall, ref S[553])), 0.3d));
return default(Val);
}
public static Val Sentinel_36_hitSphere(Val self) { return J.M(v3b_31, N.set, ref S[555], (J.Xn(J.Get(self, N.pos, ref S[556]), ref S[557]) + (Lib.Sin(J.Gn(self, N.yaw, ref S[558])) * 0.6d)), (J.Yn(J.Get(self, N.pos, ref S[559]), ref S[560]) + 4.4d), (J.Zn(J.Get(self, N.pos, ref S[561]), ref S[562]) + (Lib.Cos(J.Gn(self, N.yaw, ref S[563])) * 0.6d)));
}
public static Val Sentinel_36_update(Val self, Val dt_175) { if (!J.T(J.M(self, N.tick, ref S[564], dt_175))) { return default(Val);
}
Val G_176 = J.Get(self, N.G, ref S[565]);
Val pl_177 = J.Get(G_176, N.player, ref S[566]);
Val p_178 = J.Get(self, N.pos, ref S[567]);
double dx_179 = (J.Xn(J.Get(pl_177, N.pos, ref S[568]), ref S[569]) - J.Xn(p_178, ref S[570]));
double dz_180 = (J.Zn(J.Get(pl_177, N.pos, ref S[571]), ref S[572]) - J.Zn(p_178, ref S[573]));
double d_181 = Lib.Hypot(dx_179, dz_180);
if ((J.N(J.Get(self, N.wind, ref S[575])) > 0d)) { _ = J.Set(self, N.wind, ref S[577], (J.N(J.Get(self, N.wind, ref S[576])) - J.N(dt_175)));
_ = J.Set(J.Tmp(out Val t32, J.Get(J.Get(self, N.gear, ref S[578]), N.rotation, ref S[579])), N.z, ref S[581], (J.Zn(t32, ref S[580]) + (J.N(dt_175) * 30d)));
if ((J.N(J.Get(self, N.wind, ref S[583])) <= 0d)) { _ = J.Set(self, N.stall, ref S[584], 6d);
_ = J.Set(self, N.took, ref S[585], 0d);
_ = M_audio.sfx_20((Val)("clang"), default(Val));
_ = J.M(J.Get(G_176, N.ui, ref S[586]), N.banner, ref S[587], "it stalls", "Now!", "Its chest is open");
}
} else if ((J.N(J.Get(self, N.stall, ref S[589])) > 0d)) { _ = J.Set(self, N.stall, ref S[591], (J.N(J.Get(self, N.stall, ref S[590])) - J.N(dt_175)));
if ((J.N(J.Get(self, N.stall, ref S[593])) <= 0d)) { _ = J.M(self, N.ringOut, ref S[594], p_178, 16760944d, 9d);
_ = J.Set(self, N.shotT, ref S[595], 1.5d);
}
} else { double want_182 = Lib.Atan2(dx_179, dz_180);
double da_183 = (want_182 - J.Gn(self, N.yaw, ref S[596]));
_ = (da_183 = Lib.Atan2(Lib.Sin(da_183), Lib.Cos(da_183)));
_ = J.Set(self, N.yaw, ref S[598], (J.Gn(self, N.yaw, ref S[597]) + (Lib.Sign(da_183) * Lib.Min(Math.Abs(da_183), (1.1d * J.N(dt_175))))));
if ((d_181 > 4.5d)) { double sp_185 = (2.2d * J.N(dt_175));
_ = J.Set(p_178, N.x, ref S[601], (J.Xn(p_178, ref S[599]) + (Lib.Sin(J.Gn(self, N.yaw, ref S[600])) * sp_185)));
_ = J.Set(p_178, N.z, ref S[604], (J.Zn(p_178, ref S[602]) + (Lib.Cos(J.Gn(self, N.yaw, ref S[603])) * sp_185)));
_ = J.Set(self, N.walk, ref S[606], J.Add(J.Get(self, N.walk, ref S[605]), (Val)((J.N(dt_175) * 4d))));
}
double hp_184 = Lib.Hypot((J.Xn(p_178, ref S[607]) - J.Xn(J.Get(self, N.home, ref S[608]), ref S[609])), (J.Zn(p_178, ref S[610]) - J.Zn(J.Get(self, N.home, ref S[611]), ref S[612])));
if ((hp_184 > 18d)) { _ = J.Set(p_178, N.x, ref S[618], (J.Xn(J.Get(self, N.home, ref S[613]), ref S[614]) + (((J.Xn(p_178, ref S[615]) - J.Xn(J.Get(self, N.home, ref S[616]), ref S[617])) * 18d) / hp_184)));
_ = J.Set(p_178, N.z, ref S[624], (J.Zn(J.Get(self, N.home, ref S[619]), ref S[620]) + (((J.Zn(p_178, ref S[621]) - J.Zn(J.Get(self, N.home, ref S[622]), ref S[623])) * 18d) / hp_184)));
}
_ = J.Set(p_178, N.y, ref S[628], M_world.groundAt_145(J.Xn(p_178, ref S[625]), J.Zn(p_178, ref S[626]), (J.Yn(p_178, ref S[627]) + 3d)));
if (((J.Set(self, N.stompT, ref S[632], (J.Gn(self, N.stompT, ref S[631]) - J.N(dt_175))) <= 0d) && (d_181 < 7d))) { _ = J.Set(self, N.stompT, ref S[633], 3.2d);
_ = J.M(self, N.ringOut, ref S[634], p_178, 16760944d, 9d);
}
if (((J.Set(self, N.shotT, ref S[638], (J.Gn(self, N.shotT, ref S[637]) - J.N(dt_175))) <= 0d) && (d_181 > 6d))) { _ = J.Set(self, N.shotT, ref S[639], 2.6d);
Val from_186 = J.M(J.M(J.M(self, N.hitSphere, ref S[640]), N.clone, ref S[641]), N.setY, ref S[642], (J.Yn(p_178, ref S[643]) + 6.4d));
_ = J.M(self, N.shoot, ref S[644], from_186, J.M(v3_30, N.set, ref S[645], (J.Xn(J.Get(pl_177, N.pos, ref S[646]), ref S[647]) + (J.Xn(J.Get(pl_177, N.vel, ref S[648]), ref S[649]) * 0.4d)), (J.Yn(J.Get(pl_177, N.pos, ref S[650]), ref S[651]) + 1d), (J.Zn(J.Get(pl_177, N.pos, ref S[652]), ref S[653]) + (J.Zn(J.Get(pl_177, N.vel, ref S[654]), ref S[655]) * 0.4d))), 13d, 16760944d);
}
}

_ = J.M(J.Get(self, N.legs, ref S[656]), N.forEach, ref S[657], J.F2((_29, l_187, i_188) => { _ = J.Set(J.Get(l_187, N.rotation, ref S[664]), N.x, ref S[665], ((Lib.Sin(J.N(J.Add(J.Get(self, N.walk, ref S[659]), (Val)((J.N(i_188) * Math.PI))))) * 0.4d) * (((J.N(J.Get(self, N.stall, ref S[661])) > 0d) || (J.N(J.Get(self, N.wind, ref S[663])) > 0d)) ? 0d : 1d)));
return default(Val);
}));
_ = J.Set(J.Get(self, N.core, ref S[668]), N.visible, ref S[669], J.Get(self, N.open, ref S[667]));
_ = J.Set(J.Get(self, N.door, ref S[672]), N.visible, ref S[673], !J.T(J.Get(self, N.open, ref S[671])));
_ = J.Set(J.Tmp(out Val t36, J.Get(J.Get(self, N.core, ref S[674]), N.rotation, ref S[675])), N.y, ref S[677], (J.Yn(t36, ref S[676]) + (J.N(dt_175) * 3d)));
_ = J.Set(J.Get(J.Get(self, N.gearGlow, ref S[682]), N.material, ref S[683]), N.opacity, ref S[684], (J.T(J.Get(self, N.open, ref S[680])) ? 0d : (0.25d + (0.15d * Lib.Sin((J.N(J.Get(self, N.t, ref S[681])) * 4d))))));
_ = J.M(J.Get(J.Get(J.Get(self, N.torso, ref S[685]), N.material, ref S[686]), N.emissive, ref S[687]), N.setHex, ref S[688], ((J.Gn(self, N.hitT, ref S[690]) > 0d) ? 9071136d : 2759174d));
_ = J.M(J.Get(J.Get(self, N.obj, ref S[691]), N.position, ref S[692]), N.copy, ref S[693], p_178);
_ = J.Set(J.Get(J.Get(self, N.obj, ref S[697]), N.rotation, ref S[698]), N.y, ref S[699], J.Get(self, N.yaw, ref S[696]));
_ = J.Set(J.Get(J.Get(self, N.obj, ref S[705]), N.rotation, ref S[706]), N.z, ref S[707], ((J.N(J.Get(self, N.wind, ref S[703])) > 0d) ? (Lib.Sin((J.N(J.Get(self, N.t, ref S[704])) * 40d)) * 0.04d) : 0d));
_ = J.M(self, N.touch, ref S[708], 2d, 7d);
return default(Val);
}
public static Val Sentinel_36_gust(Val self, Val pl_189, Val f_190) { if (((!J.T(J.Get(self, N.awake, ref S[709])) || (J.N(J.Get(self, N.wind, ref S[711])) > 0d)) || (J.N(J.Get(self, N.stall, ref S[713])) > 0d))) { return default(Val);
}
Val p_191 = J.Get(self, N.pos, ref S[714]);
double dx_192 = (J.Xn(J.Get(pl_189, N.pos, ref S[715]), ref S[716]) - J.Xn(p_191, ref S[717]));
double dz_193 = (J.Zn(J.Get(pl_189, N.pos, ref S[718]), ref S[719]) - J.Zn(p_191, ref S[720]));
double d_194 = (J.T(out double t40, Lib.Hypot(dx_192, dz_193)) ? t40 : 1d);
if (((d_194 > 13d) || (((((-dx_192) * J.Xn(f_190, ref S[723])) - (dz_193 * J.Zn(f_190, ref S[724]))) / d_194) < 0.4d))) { return default(Val);
}
bool behind_195 = ((((dx_192 * Lib.Sin(J.Gn(self, N.yaw, ref S[727]))) + (dz_193 * Lib.Cos(J.Gn(self, N.yaw, ref S[728])))) / d_194) < (-0.25d));
if (behind_195) { _ = J.Set(self, N.wind, ref S[729], 1.6d);
_ = M_audio.sfx_20((Val)("windmill"), default(Val));
_ = M_fx.burst_22(J.M(J.Get(self, N.gear, ref S[730]), N.getWorldPosition, ref S[731], v3_30), J.O(L0, 30d, 16767120d, 6d, 0.6d, 0.45d));
} else { _ = J.M(self, N.clang, ref S[732], J.M(self, N.hitSphere, ref S[733]));
}
return default(Val);
}
public static Val Sentinel_36_fireAt(Val self, Val pos_196) { if (!J.T(J.Get(self, N.awake, ref S[734]))) { return (Val)(false);
}
if ((J.N(J.M(pos_196, N.distanceTo, ref S[737], J.M(self, N.hitSphere, ref S[738]))) > 2.4d)) { return (Val)(false);
}
if (J.T(J.Get(self, N.open, ref S[739]))) { _ = J.M(self, N.hurt, ref S[740], 1d, pos_196);
} else { _ = J.M(self, N.clang, ref S[741], pos_196);
}
return (Val)(true);
}
public static Val Sentinel_36_targets(Val self, Val consider_197, Val wantFire_198) { if (((J.T(J.Get(self, N.awake, ref S[742])) && J.T(J.Get(self, N.open, ref S[743]))) && J.T(wantFire_198))) { _ = J.C(consider_197, J.M(J.M(self, N.hitSphere, ref S[744]), N.clone, ref S[745]), 0.5d);
}
return default(Val);
}
public static Val Warden_37_ctor(Val self, Val G_199) { _ = Guardian_35_ctor(self, G_199, "rime", "the Rimewarden", "rime", 8d, 4d);
_ = J.Set(self, N.fans, ref S[746], true);
_ = J.Set(self, N.heartKey, ref S[747], "heart10");
_ = J.Set(self, N.intro, ref S[748], "Fire melts its armour");
_ = J.Set(self, N.hint, ref S[749], "Ice turns your fire away. Light a bowl and lure the warden close to it: the fire melts its armour.");
_ = J.Set(self, N.melt, ref S[750], 0d);
_ = J.Set(self, N.shotT, ref S[751], 3d);
_ = J.Set(self, N.walk, ref S[752], 0d);
_ = J.Set(self, N.home, ref S[753], M_world.P_148((Val)("rime"), 0d, 4d, 0d));
_ = J.M(J.Get(self, N.pos, ref S[754]), N.copy, ref S[755], J.Get(self, N.home, ref S[756]));
_ = J.Set(self, N.iceMat, ref S[757], M_beasts.skin_7(J.O(L8, 3d, 1454154d, true, 0.92d)));
{ Val q_200 = J.M(M_beasts.BEASTS_24, N.warden, ref S[758], J.Get(self, N.obj, ref S[759]), J.Get(self, N.iceMat, ref S[760]));
_ = J.Set(self, N.inner, ref S[762], J.Get(q_200, N.inner, ref S[761]));
_ = J.Set(self, N.shell, ref S[764], J.Get(q_200, N.shell, ref S[763]));
_ = J.Set(self, N.eyes, ref S[766], J.Get(q_200, N.eyes, ref S[765]));
}
_ = J.Set(self, N.bowls, ref S[782], J.M(J.A(J.A(10d, 4d), J.A((-10d), 4d), J.A(0d, 14d), J.A(0d, (-8d))), N.map, ref S[767], J.F2((_34, p34_0, i_203) => { Val lx_201 = J.At(p34_0, 0d);
Val lz_202 = J.At(p34_0, 1d);
Val q_204 = M_world.P_148((Val)("rime"), J.N(lx_201), J.N(lz_202), 0d);
Val b_205 = J.New((Val)M_entities.Brazier_49, ("ward" + J.S(i_203)), q_204, J.Get(G_199, N.scene, ref S[768]));
_ = J.M(J.Get(J.Get(b_205, N.obj, ref S[769]), N.scale, ref S[770]), N.setScalar, ref S[771], 1.2d);
_ = J.Set(J.Get(b_205, N.top, ref S[774]), N.y, ref S[775], (J.Yn(q_204, ref S[773]) + 3.1d));
_ = lvl_34(J.Get(b_205, N.obj, ref S[776]), (Val)("rime"));
_ = J.Set(b_205, N.isle, ref S[777], "rime");
_ = J.Set(b_205, N.life, ref S[778], 0d);
_ = J.Set(J.Get(b_205, N.obj, ref S[780]), N.visible, ref S[781], false);
return b_205;
})));
_ = J.M(self, N.sleepPose, ref S[783]);
return default(Val);
}
public static Val Warden_37_sleepPose(Val self) { _ = J.M(J.Get(self, N.pos, ref S[784]), N.copy, ref S[785], J.Get(self, N.home, ref S[786]));
_ = J.Set(self, N.melt, ref S[787], 0d);
_ = J.M(J.Get(J.Get(self, N.obj, ref S[788]), N.position, ref S[789]), N.copy, ref S[790], J.Get(self, N.pos, ref S[791]));
_ = J.Set(J.Get(self, N.obj, ref S[794]), N.visible, ref S[795], !J.T(J.Get(self, N.dead, ref S[793])));
_ = J.Set(J.Get(self, N.shell, ref S[797]), N.visible, ref S[798], true);
{ Arr t45 = J.It(J.Get(self, N.bowls, ref S[799])); for (int it45 = 0; it45 < t45.n; it45++) { Val b_206 = t45.a[it45];
{ _ = J.M(b_206, N.snuff, ref S[800]);
_ = J.Set(J.Get(b_206, N.obj, ref S[803]), N.visible, ref S[804], J.Get(self, N.awake, ref S[802]));
} } }
return default(Val);
}
public static Val Warden_37_wake(Val self) { _ = Guardian_35_wake(self);
{ Arr t47 = J.It(J.Get(self, N.bowls, ref S[805])); for (int it47 = 0; it47 < t47.n; it47++) { Val b_207 = t47.a[it47];
{ _ = J.Set(J.Get(b_207, N.obj, ref S[807]), N.visible, ref S[808], true);
} } }
return default(Val);
}
public static Val Warden_37_defeat(Val self) { _ = Guardian_35_defeat(self);
{ Arr t49 = J.It(J.Get(self, N.bowls, ref S[809])); for (int it49 = 0; it49 < t49.n; it49++) { Val b_208 = t49.a[it49];
{ _ = J.M(b_208, N.snuff, ref S[810]);
_ = J.Set(J.Get(b_208, N.obj, ref S[812]), N.visible, ref S[813], false);
} } }
return default(Val);
}
public static Val Warden_37_get_open(Val self) { return (Val)((J.N(J.Get(self, N.melt, ref S[815])) > 0d));
}
public static Val Warden_37_close(Val self) { _ = J.Set(self, N.melt, ref S[817], Lib.Min(J.N(J.Get(self, N.melt, ref S[816])), 0.3d));
return default(Val);
}
public static Val Warden_37_hitSphere(Val self) { return J.M(v3b_31, N.set, ref S[818], J.X(J.Get(self, N.pos, ref S[819]), ref S[820]), (J.Yn(J.Get(self, N.pos, ref S[821]), ref S[822]) + 3.4d), J.Z(J.Get(self, N.pos, ref S[823]), ref S[824]));
}
public static Val Warden_37_update(Val self, Val dt_209) { { Arr t51 = J.It(J.Get(self, N.bowls, ref S[825])); for (int it51 = 0; it51 < t51.n; it51++) { Val b_216 = t51.a[it51];
{ _ = J.M(b_216, N.update, ref S[826], dt_209, J.Get(self, N.G, ref S[827]));
if ((J.T(J.Get(b_216, N.lit, ref S[828])) && (J.Set(b_216, N.life, ref S[832], (J.Gn(b_216, N.life, ref S[831]) - J.N(dt_209))) <= 0d))) { _ = J.M(b_216, N.snuff, ref S[833]);
}
} } }
if (!J.T(J.M(self, N.tick, ref S[834], dt_209))) { return default(Val);
}
Val G_210 = J.Get(self, N.G, ref S[835]);
Val pl_211 = J.Get(G_210, N.player, ref S[836]);
Val p_212 = J.Get(self, N.pos, ref S[837]);
double dx_213 = (J.Xn(J.Get(pl_211, N.pos, ref S[838]), ref S[839]) - J.Xn(p_212, ref S[840]));
double dz_214 = (J.Zn(J.Get(pl_211, N.pos, ref S[841]), ref S[842]) - J.Zn(p_212, ref S[843]));
double d_215 = Lib.Hypot(dx_213, dz_214);
if ((J.N(J.Get(self, N.melt, ref S[845])) > 0d)) { _ = J.Set(self, N.melt, ref S[847], (J.N(J.Get(self, N.melt, ref S[846])) - J.N(dt_209)));
if ((J.N(J.Get(self, N.melt, ref S[849])) <= 0d)) { _ = J.Set(J.Get(self, N.shell, ref S[851]), N.visible, ref S[852], true);
_ = M_audio.sfx_20((Val)("ice"), default(Val));
_ = M_fx.burst_22(J.M(self, N.hitSphere, ref S[853]), J.O(L0, 30d, 14677759d, 6d, 0.6d, 0.5d));
_ = J.Set(self, N.shotT, ref S[854], 1.2d);
}
} else { if ((d_215 > 2.6d)) { double sp_218 = (2.4d * J.N(dt_209));
_ = J.Set(p_212, N.x, ref S[856], (J.Xn(p_212, ref S[855]) + ((dx_213 / d_215) * sp_218)));
_ = J.Set(p_212, N.z, ref S[858], (J.Zn(p_212, ref S[857]) + ((dz_214 / d_215) * sp_218)));
_ = J.Set(self, N.walk, ref S[860], J.Add(J.Get(self, N.walk, ref S[859]), (Val)((J.N(dt_209) * 4d))));
}
double hp_217 = Lib.Hypot((J.Xn(p_212, ref S[861]) - J.Xn(J.Get(self, N.home, ref S[862]), ref S[863])), (J.Zn(p_212, ref S[864]) - J.Zn(J.Get(self, N.home, ref S[865]), ref S[866])));
if ((hp_217 > 20d)) { _ = J.Set(p_212, N.x, ref S[872], (J.Xn(J.Get(self, N.home, ref S[867]), ref S[868]) + (((J.Xn(p_212, ref S[869]) - J.Xn(J.Get(self, N.home, ref S[870]), ref S[871])) * 20d) / hp_217)));
_ = J.Set(p_212, N.z, ref S[878], (J.Zn(J.Get(self, N.home, ref S[873]), ref S[874]) + (((J.Zn(p_212, ref S[875]) - J.Zn(J.Get(self, N.home, ref S[876]), ref S[877])) * 20d) / hp_217)));
}
{ Arr t53 = J.It(J.Get(self, N.bowls, ref S[879])); for (int it53 = 0; it53 < t53.n; it53++) { Val b_219 = t53.a[it53];
{ if ((J.T(J.Get(b_219, N.lit, ref S[880])) && (Lib.Hypot((J.Xn(J.Get(b_219, N.pos, ref S[887]), ref S[888]) - J.Xn(p_212, ref S[889])), (J.Zn(J.Get(b_219, N.pos, ref S[890]), ref S[891]) - J.Zn(p_212, ref S[892]))) < 4.2d))) { _ = J.Set(self, N.melt, ref S[893], 6d);
_ = J.Set(self, N.took, ref S[894], 0d);
_ = J.Set(J.Get(self, N.shell, ref S[896]), N.visible, ref S[897], false);
_ = J.M(b_219, N.snuff, ref S[898]);
_ = M_audio.sfx_20((Val)("burn"), default(Val));
_ = M_fx.burst_22(J.M(self, N.hitSphere, ref S[899]), J.O(L1, 50d, 13626111d, 8d, 1d, 0.6d, 3d));
_ = J.M(J.Get(G_210, N.ui, ref S[900]), N.banner, ref S[901], "the ice melts", "Now!", "Its armour is gone");
break;
}
} } }
if (((J.Set(self, N.shotT, ref S[905], (J.Gn(self, N.shotT, ref S[904]) - J.N(dt_209))) <= 0d) && (d_215 > 4d))) { _ = J.Set(self, N.shotT, ref S[906], 3.2d);
Val from_220 = J.M(J.M(v3_30, N.set, ref S[907], J.X(p_212, ref S[908]), (J.Yn(p_212, ref S[909]) + 5.5d), J.Z(p_212, ref S[910])), N.clone, ref S[911]);
{ Arr t55 = (kept133 ??= J.It(J.A((-1d), 0d, 1d))); for (int it55 = 0; it55 < t55.n; it55++) { Val k_221 = t55.a[it55];
{ Val side_222 = J.M((Val)new Three.Vector3(((-dz_214) / d_215), 0d, (dx_213 / d_215)), N.multiplyScalar, ref S[912], (J.N(k_221) * 2.2d));
_ = J.M(self, N.shoot, ref S[913], from_220, J.M(J.M(v3b_31, N.set, ref S[914], (J.Xn(J.Get(pl_211, N.pos, ref S[915]), ref S[916]) + J.Xn(side_222, ref S[917])), (J.Yn(J.Get(pl_211, N.pos, ref S[918]), ref S[919]) + 1d), (J.Zn(J.Get(pl_211, N.pos, ref S[920]), ref S[921]) + J.Zn(side_222, ref S[922]))), N.clone, ref S[923]), 11d, 12576511d);
} } }
}
}
_ = J.Set(p_212, N.y, ref S[927], M_world.groundAt_145(J.Xn(p_212, ref S[924]), J.Zn(p_212, ref S[925]), (J.Yn(p_212, ref S[926]) + 3d)));
_ = J.M(J.Get(J.Get(self, N.obj, ref S[928]), N.position, ref S[929]), N.copy, ref S[930], p_212);
_ = J.Set(J.Get(J.Get(self, N.obj, ref S[933]), N.rotation, ref S[934]), N.y, ref S[935], Lib.Atan2(dx_213, dz_214));
_ = J.Set(J.Tmp(out Val t57, J.Get(J.Get(self, N.obj, ref S[936]), N.position, ref S[937])), N.y, ref S[940], (J.Yn(t57, ref S[938]) + (Math.Abs(Lib.Sin(J.N(J.Get(self, N.walk, ref S[939])))) * 0.15d)));
if (J.NN(out Val t58, J.Get(J.Get(J.Get(self, N.inner, ref S[941]), N.material, ref S[942]), N.emissive, ref S[943]))) { _ = J.M(t58, N.setHex, ref S[944], ((J.Gn(self, N.hitT, ref S[946]) > 0d) ? 6965792d : (J.T(J.Get(self, N.open, ref S[947])) ? 4200456d : 0d))); }
_ = J.M(self, N.touch, ref S[948], 2d, 6d);
return default(Val);
}
public static Val Warden_37_fireAt(Val self, Val pos_223) { if (!J.T(J.Get(self, N.awake, ref S[949]))) { return (Val)(false);
}
bool hit_224 = false;
{ Arr t59 = J.It(J.Get(self, N.bowls, ref S[950])); for (int it59 = 0; it59 < t59.n; it59++) { Val b_225 = t59.a[it59];
{ if ((!J.T(J.Get(b_225, N.lit, ref S[951])) && (J.N(J.M(J.Get(b_225, N.top, ref S[954]), N.distanceTo, ref S[955], pos_223)) < 1.7d))) { _ = J.M(b_225, N.light, ref S[956], J.Get(self, N.G, ref S[957]), true);
_ = J.Set(b_225, N.life, ref S[958], 20d);
_ = M_audio.sfx_20((Val)("brazier"), default(Val));
_ = M_fx.burst_22(J.Get(b_225, N.top, ref S[959]), J.O(L1, 40d, 16756832d, 7d, 1d, 0.5d, 3d));
_ = (hit_224 = true);
}
} } }
if ((J.N(J.M(pos_223, N.distanceTo, ref S[962], J.M(self, N.hitSphere, ref S[963]))) < 2.4d)) { if (J.T(J.Get(self, N.open, ref S[964]))) { _ = J.M(self, N.hurt, ref S[965], 1d, pos_223);
} else { _ = J.M(self, N.clang, ref S[966], pos_223);
}
_ = (hit_224 = true);
}
return (Val)(hit_224);
}
public static Val Warden_37_waterAt(Val self, Val pos_226, Val r_227) { if (!J.T(J.Get(self, N.awake, ref S[967]))) { return (Val)(false);
}
bool hit_228 = false;
{ Arr t60 = J.It(J.Get(self, N.bowls, ref S[968])); for (int it60 = 0; it60 < t60.n; it60++) { Val b_229 = t60.a[it60];
{ if ((J.T(J.Get(b_229, N.lit, ref S[969])) && (J.N(J.M(J.Get(b_229, N.top, ref S[972]), N.distanceTo, ref S[973], pos_226)) < J.N(J.Add(r_227, (Val)(1d)))))) { _ = J.M(b_229, N.snuff, ref S[974]);
_ = (hit_228 = true);
}
} } }
return (Val)(hit_228);
}
public static Val Warden_37_solidHit(Val self, Val pos_230) { return (J.T(out Val t61, J.Get(self, N.awake, ref S[975])) ? (Val)((J.N(J.M(pos_230, N.distanceTo, ref S[978], J.M(self, N.hitSphere, ref S[979]))) < 2.4d)) : t61);
}
public static Val Warden_37_targets(Val self, Val consider_231, Val wantFire_232) { if ((!J.T(J.Get(self, N.awake, ref S[980])) || !J.T(wantFire_232))) { return default(Val);
}
if (J.T(J.Get(self, N.open, ref S[981]))) { _ = J.C(consider_231, J.M(J.M(self, N.hitSphere, ref S[982]), N.clone, ref S[983]), 0.5d);
} else { { Arr t62 = J.It(J.Get(self, N.bowls, ref S[984])); for (int it62 = 0; it62 < t62.n; it62++) { Val b_233 = t62.a[it62];
{ if (!J.T(J.Get(b_233, N.lit, ref S[985]))) { _ = J.C(consider_231, J.Get(b_233, N.top, ref S[986]), 0.2d);
}
} } }
}
return default(Val);
}
public static Val Warden_37_get_lamps(Val self) { return J.Get(self, N.bowls, ref S[987]);
}
public static Val Leviathan_40_ctor(Val self, Val G_234) { Val I_235 = default(Val);
_ = Guardian_35_ctor(self, G_234, "tide", "the Leviathan", "tide", 8d, 4d);
_ = J.Set(self, N.heartKey, ref S[988], "heart12");
_ = J.Set(self, N.intro, ref S[989], "Stranded at low tide");
_ = J.Set(self, N.hint, ref S[990], "Its hide is too wet to burn. Gust it dry first, then fire.");
I_235 = J.M(M_world.ISLANDS_128, N.find, ref S[991], J.F1((_48, i_237) => (Val)(J.Eq(J.Get(i_237, N.id, ref S[992]), (Val)("tide")))));
_ = J.Set(self, N.c, ref S[996], (Val)new Three.Vector3(J.Get(I_235, N.cx, ref S[993]), J.Get(I_235, N.cy, ref S[994]), J.Get(I_235, N.cz, ref S[995])));
_ = J.Set(self, N.ang, ref S[997], 0d);
_ = J.Set(self, N.dry, ref S[998], 0d);
_ = J.Set(self, N.mode, ref S[999], "swim");
_ = J.Set(self, N.shotT, ref S[1000], 2.5d);
_ = J.Set(self, N.beach, ref S[1001], Val.Null);
_ = J.Set(self, N.beaches, ref S[1005], J.M(J.A(0.5d, 2.7d, 4.3d), N.map, ref S[1002], J.F1((_49, a_238) => J.O(L9, a_238, (Val)new Three.Vector3((J.Gn(I_235, N.cx, ref S[1003]) + (Lib.Cos(J.N(a_238)) * 15.5d)), 0d, J.Add(J.Get(I_235, N.cz, ref S[1004]), (Val)((Lib.Sin(J.N(a_238)) * 15.5d))))))));
Val hide_236 = J.Set(self, N.hide, ref S[1006], M_beasts.skin_7(J.O(L10, SEA_HIDE_39, 532522d)));
_ = J.Set(self, N.segs, ref S[1007], J.A());
{ double k_239 = 0d;
for (; (k_239 < SEGS_38); k_239++) { { Val m_240 = lvl_34(J.M(M_beasts.BEASTS_24, N.leviathan, ref S[1008], hide_236, k_239, SEGS_38, ((k_239 == 0d) ? 1.5d : (1.35d - (k_239 * 0.1d)))), (Val)("tide"));
_ = J.M(J.Get(G_234, N.scene, ref S[1009]), N.add, ref S[1010], m_240);
_ = J.M(J.Get(self, N.segs, ref S[1011]), N.push, ref S[1012], m_240);
} } }
_ = J.Set(self, N.steam, ref S[1013], 0d);
_ = J.M(self, N.sleepPose, ref S[1014]);
return default(Val);
}
public static Val Leviathan_40_get_pos2(Val self) { return J.Get(J.At(J.Get(self, N.segs, ref S[1015]), 0d), N.position, ref S[1016]);
}
public static Val Leviathan_40_sleepPose(Val self) { _ = J.Set(self, N.mode, ref S[1017], "swim");
_ = J.Set(self, N.dry, ref S[1018], 0d);
_ = J.Set(self, N.beach, ref S[1019], Val.Null);
{ Arr t63 = J.It(J.Get(self, N.segs, ref S[1020])); for (int it63 = 0; it63 < t63.n; it63++) { Val m_241 = t63.a[it63];
{ _ = J.Set(m_241, N.visible, ref S[1023], (J.T(out Val t64, (Val)(!J.T(J.Get(self, N.dead, ref S[1021])))) ? J.Get(self, N.awake, ref S[1022]) : t64));
} } }
return default(Val);
}
public static Val Leviathan_40_wake(Val self) { _ = Guardian_35_wake(self);
{ Arr t65 = J.It(J.Get(self, N.segs, ref S[1024])); for (int it65 = 0; it65 < t65.n; it65++) { Val m_242 = t65.a[it65];
{ _ = J.Set(m_242, N.visible, ref S[1025], true);
} } }
_ = J.Set(self, N.mode, ref S[1029], (J.Eq(J.Get(J.Get(J.Get(self, N.G, ref S[1026]), N.tide, ref S[1027]), N.phase, ref S[1028]), (Val)("low")) ? "swim" : "swim"));
return default(Val);
}
public static Val Leviathan_40_defeat(Val self) { _ = Guardian_35_defeat(self);
{ Arr t66 = J.It(J.Get(self, N.segs, ref S[1030])); for (int it66 = 0; it66 < t66.n; it66++) { Val m_243 = t66.a[it66];
{ _ = J.Set(m_243, N.visible, ref S[1031], false);
} } }
return default(Val);
}
public static Val Leviathan_40_get_open(Val self) { return (Val)((J.Eq(J.Get(self, N.mode, ref S[1032]), (Val)("stranded")) && (J.N(J.Get(self, N.dry, ref S[1034])) > 0d)));
}
public static Val Leviathan_40_close(Val self) { _ = J.Set(self, N.dry, ref S[1036], Lib.Min(J.N(J.Get(self, N.dry, ref S[1035])), 0.2d));
return default(Val);
}
public static Val Leviathan_40_hitSphere(Val self) { return J.Get(J.At(J.Get(self, N.segs, ref S[1037]), 0d), N.position, ref S[1038]);
}
public static Val Leviathan_40_update(Val self, Val dt_244) { if (!J.T(J.M(self, N.tick, ref S[1039], dt_244))) { if (J.T(J.Get(self, N.dead, ref S[1040]))) { { Arr t68 = J.It(J.Get(self, N.segs, ref S[1041])); for (int it68 = 0; it68 < t68.n; it68++) { Val m_250 = t68.a[it68];
{ _ = J.Set(m_250, N.visible, ref S[1042], false);
} } }
}
return default(Val);
}
Val G_245 = J.Get(self, N.G, ref S[1043]);
Val T_246 = J.Get(G_245, N.tide, ref S[1044]);
Val pl_247 = J.Get(G_245, N.player, ref S[1045]);
Val sy_248 = J.Get(T_246, N.seaY, ref S[1046]);
Val c_249 = J.Get(self, N.c, ref S[1047]);
if (J.Eq(J.Get(self, N.mode, ref S[1048]), (Val)("swim"))) { if (J.Eq(J.Get(T_246, N.phase, ref S[1049]), (Val)("low"))) { double pa_251 = default(double);
pa_251 = Lib.Atan2((J.Zn(J.Get(pl_247, N.pos, ref S[1050]), ref S[1051]) - J.Zn(c_249, ref S[1052])), (J.Xn(J.Get(pl_247, N.pos, ref S[1053]), ref S[1054]) - J.Xn(c_249, ref S[1055])));
_ = J.Set(self, N.beach, ref S[1066], J.M(J.Get(self, N.beaches, ref S[1056]), N.reduce, ref S[1057], J.F2((_58, a_252, b_253) => ((Math.Abs(Lib.Atan2(Lib.Sin((J.N(J.Get(b_253, N.a, ref S[1062])) - pa_251)), Lib.Cos((J.N(J.Get(b_253, N.a, ref S[1063])) - pa_251)))) < Math.Abs(Lib.Atan2(Lib.Sin((J.N(J.Get(a_252, N.a, ref S[1064])) - pa_251)), Lib.Cos((J.N(J.Get(a_252, N.a, ref S[1065])) - pa_251))))) ? b_253 : a_252))));
_ = J.Set(self, N.mode, ref S[1067], "stranded");
_ = J.Set(self, N.took, ref S[1068], 0d);
_ = J.Set(self, N.dry, ref S[1069], 0d);
_ = M_audio.sfx_20((Val)("splash"), default(Val));
_ = J.M(J.Get(G_245, N.ui, ref S[1070]), N.banner, ref S[1071], "the tide goes out", "It is stranded", "Gust it dry, then fire");
} else { _ = J.Set(self, N.ang, ref S[1073], (J.Gn(self, N.ang, ref S[1072]) + (J.N(dt_244) * 0.32d)));
double rr_254 = 22.5d;
{ double k_256 = 0d;
for (; (k_256 < SEGS_38); k_256++) { { double a_257 = (J.Gn(self, N.ang, ref S[1074]) - (k_256 * 0.09d));
Val m_258 = J.At(J.Get(self, N.segs, ref S[1075]), k_256);
_ = J.M(J.Get(m_258, N.position, ref S[1076]), N.set, ref S[1077], (J.Xn(c_249, ref S[1078]) + (Lib.Cos(a_257) * rr_254)), ((J.N(sy_248) - 0.2d) + (Lib.Sin(((J.N(J.Get(self, N.t, ref S[1079])) * 2d) + (k_256 * 0.7d))) * 0.35d)), (J.Zn(c_249, ref S[1080]) + (Lib.Sin(a_257) * rr_254)));
_ = J.Set(J.Get(m_258, N.rotation, ref S[1082]), N.y, ref S[1083], (-a_257));
} } }
Val h_255 = J.At(J.Get(self, N.segs, ref S[1084]), 0d);
if ((J.Set(self, N.shotT, ref S[1088], (J.Gn(self, N.shotT, ref S[1087]) - J.N(dt_244))) < 0.8d)) { _ = J.Set(J.Tmp(out Val t70, J.Get(h_255, N.position, ref S[1089])), N.y, ref S[1092], (J.Yn(t70, ref S[1090]) + ((0.8d - Lib.Max(0d, J.Gn(self, N.shotT, ref S[1091]))) * 3d)));
}
if ((J.Gn(self, N.shotT, ref S[1094]) <= 0d)) { _ = J.Set(self, N.shotT, ref S[1095], 3d);
_ = J.M(self, N.shoot, ref S[1096], J.M(J.Get(h_255, N.position, ref S[1097]), N.clone, ref S[1098]), J.M(v3_30, N.set, ref S[1099], J.X(J.Get(pl_247, N.pos, ref S[1100]), ref S[1101]), (J.Yn(J.Get(pl_247, N.pos, ref S[1102]), ref S[1103]) + 0.8d), J.Z(J.Get(pl_247, N.pos, ref S[1104]), ref S[1105])), 14d, 9427199d, 0.6d);
}
}
}
if (J.Eq(J.Get(self, N.mode, ref S[1106]), (Val)("stranded"))) { Val B_259 = J.Get(self, N.beach, ref S[1107]);
double ux_260 = Lib.Cos(J.N(J.Get(B_259, N.a, ref S[1108])));
double uz_261 = Lib.Sin(J.N(J.Get(B_259, N.a, ref S[1109])));
{ double k_263 = 0d;
for (; (k_263 < SEGS_38); k_263++) { { double r_264 = (15.5d + (k_263 * 2.1d));
double x_265 = ((J.Xn(c_249, ref S[1110]) + (ux_260 * r_264)) + ((Lib.Sin(((J.N(J.Get(self, N.t, ref S[1111])) * 3d) + k_263)) * 0.25d) * (J.T(k_263) ? 1d : 2d)));
double z_266 = (J.Zn(c_249, ref S[1112]) + (uz_261 * r_264));
Val m_267 = J.At(J.Get(self, N.segs, ref S[1113]), k_263);
_ = J.M(J.Get(m_267, N.position, ref S[1114]), N.set, ref S[1115], x_265, (Lib.Max(M_world.groundAt_145(x_265, z_266, (J.Yn(c_249, ref S[1116]) + 10d)), (J.N(sy_248) - 0.6d)) + 0.9d), z_266);
_ = J.Set(J.Get(m_267, N.rotation, ref S[1118]), N.y, ref S[1119], Lib.Atan2((-ux_260), (-uz_261)));
} } }
if ((J.N(J.Get(self, N.dry, ref S[1121])) > 0d)) { _ = J.Set(self, N.dry, ref S[1123], (J.N(J.Get(self, N.dry, ref S[1122])) - J.N(dt_244)));
if ((J.N(J.Get(self, N.dry, ref S[1125])) <= 0d)) { _ = J.M(J.Get(J.Get(self, N.hide, ref S[1126]), N.color, ref S[1127]), N.setHex, ref S[1128], SEA_HIDE_39);
}
}
if (J.Eq(J.Get(T_246, N.phase, ref S[1129]), (Val)("rising"))) { _ = J.Set(self, N.mode, ref S[1130], "swim");
_ = J.Set(self, N.dry, ref S[1131], 0d);
_ = J.M(J.Get(J.Get(self, N.hide, ref S[1132]), N.color, ref S[1133]), N.setHex, ref S[1134], SEA_HIDE_39);
_ = J.Set(self, N.ang, ref S[1136], J.Get(B_259, N.a, ref S[1135]));
_ = M_audio.sfx_20((Val)("splash"), default(Val));
_ = J.Set(self, N.shotT, ref S[1137], 3d);
}
Val h_262 = J.Get(J.At(J.Get(self, N.segs, ref S[1138]), 0d), N.position, ref S[1139]);
if ((J.N(J.M(J.Get(pl_247, N.pos, ref S[1142]), N.distanceTo, ref S[1143], h_262)) < 2.3d)) { _ = J.M(pl_247, N.hurt, ref S[1144], h_262, G_245);
}
}
_ = J.M(J.Get(J.Get(self, N.hide, ref S[1145]), N.emissive, ref S[1146]), N.setHex, ref S[1147], ((J.Gn(self, N.hitT, ref S[1149]) > 0d) ? 6965792d : (J.T(J.Get(self, N.open, ref S[1150])) ? 2758664d : 532522d)));
return default(Val);
}
public static Val Leviathan_40_gust(Val self, Val pl_268, Val f_269) { if (((!J.T(J.Get(self, N.awake, ref S[1151])) || !J.Eq(J.Get(self, N.mode, ref S[1152]), (Val)("stranded"))) || (J.N(J.Get(self, N.dry, ref S[1154])) > 0d))) { return default(Val);
}
Val h_270 = J.Get(J.At(J.Get(self, N.segs, ref S[1155]), 0d), N.position, ref S[1156]);
double dx_271 = (J.Xn(h_270, ref S[1157]) - J.Xn(J.Get(pl_268, N.pos, ref S[1158]), ref S[1159]));
double dz_272 = (J.Zn(h_270, ref S[1160]) - J.Zn(J.Get(pl_268, N.pos, ref S[1161]), ref S[1162]));
double d_273 = (J.T(out double t72, Lib.Hypot(dx_271, dz_272)) ? t72 : 1d);
if (((d_273 < 14d) && ((((dx_271 * J.Xn(f_269, ref S[1165])) + (dz_272 * J.Zn(f_269, ref S[1166]))) / d_273) > 0.4d))) { _ = J.Set(self, N.dry, ref S[1167], 7d);
_ = J.Set(self, N.took, ref S[1168], 0d);
_ = J.M(J.Get(J.Get(self, N.hide, ref S[1169]), N.color, ref S[1170]), N.setHex, ref S[1171], 14207136d);
_ = M_audio.sfx_20((Val)("windmill"), default(Val));
_ = M_fx.burst_22(h_270, J.O(L0, 40d, 15660799d, 7d, 0.8d, 0.5d));
_ = J.M(J.Get(J.Get(self, N.G, ref S[1172]), N.ui, ref S[1173]), N.banner, ref S[1174], "its hide dries", "Now!", "Burn it");
}
return default(Val);
}
public static Val Leviathan_40_fireAt(Val self, Val pos_274) { if (!J.T(J.Get(self, N.awake, ref S[1175]))) { return (Val)(false);
}
Val h_275 = J.Get(J.At(J.Get(self, N.segs, ref S[1176]), 0d), N.position, ref S[1177]);
if ((J.N(J.M(pos_274, N.distanceTo, ref S[1179], h_275)) > 2.2d)) { return (Val)(false);
}
if (J.T(J.Get(self, N.open, ref S[1180]))) { _ = J.M(self, N.hurt, ref S[1181], 1d, pos_274);
} else { _ = J.M(self, N.clang, ref S[1182], pos_274);
_ = M_fx.burst_22(h_275, J.O(L1, 14d, 15660799d, 3d, 0.6d, 0.5d, 2d));
}
return (Val)(true);
}
public static Val Leviathan_40_targets(Val self, Val consider_276, Val wantFire_277) { if (((J.T(J.Get(self, N.awake, ref S[1183])) && J.Eq(J.Get(self, N.mode, ref S[1184]), (Val)("stranded"))) && J.T(wantFire_277))) { _ = J.C(consider_276, J.M(J.Get(J.At(J.Get(self, N.segs, ref S[1185]), 0d), N.position, ref S[1186]), N.clone, ref S[1187]), 0.5d);
}
return default(Val);
}
public static Val Titan_42_ctor(Val self, Val G_280) { Val g_282 = default(Val);
_ = Guardian_35_ctor(self, G_280, "cinder", "the Slag Titan", "cinder", 8d, 4d);
_ = J.Set(self, N.heartKey, ref S[1188], "heart6");
_ = J.Set(self, N.intro, ref S[1189], "Cool it, then break it");
_ = J.Set(self, N.hint, ref S[1190], "Fire only feeds it. Cool it with water until it turns to stone, then raise a Terra pillar under it.");
_ = J.Set(self, N.cool, ref S[1191], 0d);
_ = J.Set(self, N.wet, ref S[1192], 0d);
_ = J.Set(self, N.stone, ref S[1193], 0d);
_ = J.Set(self, N.shotT, ref S[1194], 2.5d);
_ = J.Set(self, N.ringT, ref S[1195], 4d);
_ = J.Set(self, N.walk, ref S[1196], 0d);
_ = J.Set(self, N.seen, ref S[1197], Lib.New_WeakSet());
_ = J.Set(self, N.home, ref S[1198], M_world.P_148((Val)("cinder"), 0d, 6d, 0d));
_ = J.M(J.Get(self, N.pos, ref S[1199]), N.copy, ref S[1200], J.Get(self, N.home, ref S[1201]));
_ = J.Set(self, N.hot, ref S[1202], crustMat_41());
Val rock_281 = M_shaders.patchLit_16((Val)new Three.MeshLambertMaterial(J.O(L11, 3814464d, true)));
g_282 = J.Get(self, N.obj, ref S[1203]);
Val add_283(Val geo_284, Val mat_285, double x_286, double y_287, double z_288) { Val m_289 = (Val)new Three.Mesh(geo_284, mat_285);
_ = J.M(J.Get(m_289, N.position, ref S[1204]), N.set, ref S[1205], x_286, y_287, z_288);
_ = J.Set(m_289, N.castShadow, ref S[1206], true);
_ = J.M(g_282, N.add, ref S[1207], m_289);
return m_289;
}
_ = J.Set(self, N.torso, ref S[1209], add_283((Val)new Three.DodecahedronGeometry(2d, 0d), J.Get(self, N.hot, ref S[1208]), 0d, 4d, 0d));
_ = add_283((Val)new Three.DodecahedronGeometry(1d, 0d), J.Get(self, N.hot, ref S[1210]), 0d, 6.4d, 0.3d);
_ = J.M(J.Get(add_283((Val)new Three.DodecahedronGeometry(0.62d, 0d), rock_281, 0d, 6.92d, 0.88d), N.scale, ref S[1211]), N.set, ref S[1212], 1.5d, 0.42d, 0.75d);
_ = J.M(J.Get(add_283((Val)new Three.DodecahedronGeometry(0.6d, 0d), rock_281, 0d, 5.75d, 0.75d), N.scale, ref S[1213]), N.set, ref S[1214], 1.4d, 0.6d, 1d);
{ Arr t73 = (kept134 ??= J.It(J.A((-1d), 1d))); for (int it73 = 0; it73 < t73.n; it73++) { Val sx_290 = t73.a[it73];
{ _ = add_283((Val)new Three.DodecahedronGeometry(1.1d, 0d), rock_281, (J.N(sx_290) * 2.6d), 4.6d, 0d);
_ = add_283((Val)new Three.CylinderGeometry(0.6d, 0.9d, 2.6d, 6d), rock_281, (J.N(sx_290) * 2.9d), 2.6d, 0.2d);
_ = add_283((Val)new Three.CylinderGeometry(0.7d, 0.9d, 2.2d, 6d), rock_281, (J.N(sx_290) * 1d), 1.1d, 0d);
} } }
{ double k_291 = 0d;
for (; (k_291 < 8d); k_291++) { { double a_292 = (((k_291 / 8d) * Math.PI) * 2d);
Val sp_293 = add_283((Val)new Three.ConeGeometry(0.35d, 1.4d, 4d), rock_281, (Lib.Cos(a_292) * 1.6d), (4.8d + ((k_291 % 2d) * 0.6d)), (Lib.Sin(a_292) * 1.6d));
_ = J.M(J.Get(sp_293, N.rotation, ref S[1215]), N.set, ref S[1216], (Lib.Sin(a_292) * 0.8d), 0d, ((-Lib.Cos(a_292)) * 0.8d));
} } }
_ = J.Set(self, N.eyes, ref S[1218], J.M(J.A((-1d), 1d), N.map, ref S[1217], J.F1((_64, sx_294) => add_283(M_entities.sulkEye_60(0.26d, sx_294, 0.25d, 0.45d), (Val)new Three.MeshBasicMaterial(J.O(L2, 16771488d)), (J.N(sx_294) * 0.38d), 6.52d, 1.24d))));
_ = J.Set(self, N.glow, ref S[1219], M_fx.glowSprite_24((Val)(16738848d), 9d, 0.35d));
_ = J.Set(J.Get(J.Get(self, N.glow, ref S[1222]), N.position, ref S[1223]), N.y, ref S[1224], 4d);
_ = J.M(g_282, N.add, ref S[1225], J.Get(self, N.glow, ref S[1226]));
_ = J.M(self, N.sleepPose, ref S[1227]);
return default(Val);
}
public static Val Titan_42_sleepPose(Val self) { _ = J.M(J.Get(self, N.pos, ref S[1228]), N.copy, ref S[1229], J.Get(self, N.home, ref S[1230]));
_ = J.Set(self, N.cool, ref S[1231], 0d);
_ = J.Set(self, N.stone, ref S[1232], 0d);
_ = J.M(J.Get(J.Get(self, N.obj, ref S[1233]), N.position, ref S[1234]), N.copy, ref S[1235], J.Get(self, N.pos, ref S[1236]));
_ = J.Set(J.Get(self, N.obj, ref S[1239]), N.visible, ref S[1240], !J.T(J.Get(self, N.dead, ref S[1238])));
_ = J.M(self, N.paint, ref S[1241]);
return default(Val);
}
public static Val Titan_42_paint(Val self) { double k_295 = ((J.N(J.Get(self, N.stone, ref S[1243])) > 0d) ? 0d : (1d - J.Gn(self, N.cool, ref S[1244])));
_ = J.Set(J.Get(self, N.hot, ref S[1246]), N.emissiveIntensity, ref S[1247], (0.08d + (0.6d * k_295)));
_ = J.M(J.Get(J.Get(self, N.hot, ref S[1248]), N.color, ref S[1249]), N.setHex, ref S[1250], ((J.N(J.Get(self, N.stone, ref S[1252])) > 0d) ? 6972528d : 3811882d));
_ = J.Set(J.Get(J.Get(self, N.glow, ref S[1255]), N.material, ref S[1256]), N.opacity, ref S[1257], (0.35d * k_295));
return default(Val);
}
public static Val Titan_42_get_open(Val self) { return (Val)((J.N(J.Get(self, N.stone, ref S[1259])) > 0d));
}
public static Val Titan_42_close(Val self) { _ = J.Set(self, N.stone, ref S[1261], Lib.Min(J.N(J.Get(self, N.stone, ref S[1260])), 0.3d));
return default(Val);
}
public static Val Titan_42_hitSphere(Val self) { return J.M(v3b_31, N.set, ref S[1262], J.X(J.Get(self, N.pos, ref S[1263]), ref S[1264]), (J.Yn(J.Get(self, N.pos, ref S[1265]), ref S[1266]) + 4d), J.Z(J.Get(self, N.pos, ref S[1267]), ref S[1268]));
}
public static Val Titan_42_update(Val self, Val dt_296) { if (!J.T(J.M(self, N.tick, ref S[1269], dt_296))) { return default(Val);
}
Val G_297 = J.Get(self, N.G, ref S[1270]);
Val pl_298 = J.Get(G_297, N.player, ref S[1271]);
Val p_299 = J.Get(self, N.pos, ref S[1272]);
double dx_300 = (J.Xn(J.Get(pl_298, N.pos, ref S[1273]), ref S[1274]) - J.Xn(p_299, ref S[1275]));
double dz_301 = (J.Zn(J.Get(pl_298, N.pos, ref S[1276]), ref S[1277]) - J.Zn(p_299, ref S[1278]));
double d_302 = Lib.Hypot(dx_300, dz_301);
if ((J.N(J.Get(self, N.stone, ref S[1280])) > 0d)) { _ = J.Set(self, N.stone, ref S[1282], (J.N(J.Get(self, N.stone, ref S[1281])) - J.N(dt_296)));
if ((J.N(J.Get(self, N.stone, ref S[1284])) <= 0d)) { _ = J.Set(self, N.cool, ref S[1285], 0d);
_ = M_audio.sfx_20((Val)("burn"), default(Val));
_ = M_fx.burst_22(J.M(self, N.hitSphere, ref S[1286]), J.O(L1, 50d, 16742954d, 8d, 0.8d, 0.6d, 3d));
_ = J.M(self, N.ringOut, ref S[1287], p_299, 16742954d, 9d);
_ = J.Set(self, N.shotT, ref S[1288], 1.5d);
}
{ Arr t78 = J.It(J.Get(J.Get(G_297, N.spells, ref S[1289]), N.pillars, ref S[1290])); for (int it78 = 0; it78 < t78.n; it78++) { Val q_303 = t78.a[it78];
{ if (!J.T(J.M(J.Get(self, N.seen, ref S[1291]), N.has, ref S[1292], q_303))) { _ = J.M(J.Get(self, N.seen, ref S[1293]), N.add, ref S[1294], q_303);
if (((Lib.Hypot((J.Xn(q_303, ref S[1299]) - J.Xn(p_299, ref S[1300])), (J.Zn(q_303, ref S[1301]) - J.Zn(p_299, ref S[1302]))) < 3d) && J.T(J.Get(q_303, N.rising, ref S[1303])))) { _ = J.M(self, N.hurt, ref S[1304], 2d, J.M(J.M(self, N.hitSphere, ref S[1305]), N.clone, ref S[1306]));
_ = J.M(G_297, N.shake, ref S[1307], 0.5d);
_ = M_fx.burst_22(J.M(self, N.hitSphere, ref S[1308]), J.O(L1, 40d, 9077904d, 9d, 0.8d, 0.6d, 4d));
}
}
} } }
} else { { Arr t79 = J.It(J.Get(J.Get(G_297, N.spells, ref S[1309]), N.pillars, ref S[1310])); for (int it79 = 0; it79 < t79.n; it79++) { Val q_305 = t79.a[it79];
{ _ = J.M(J.Get(self, N.seen, ref S[1311]), N.add, ref S[1312], q_305);
} } }
_ = J.Set(self, N.cool, ref S[1314], Lib.Max(0d, (J.Gn(self, N.cool, ref S[1313]) - (J.N(dt_296) * 0.12d))));
if ((d_302 > 3d)) { double sp_306 = ((2.3d * (1d - (J.Gn(self, N.cool, ref S[1315]) * 0.6d))) * J.N(dt_296));
_ = J.Set(p_299, N.x, ref S[1317], (J.Xn(p_299, ref S[1316]) + ((dx_300 / d_302) * sp_306)));
_ = J.Set(p_299, N.z, ref S[1319], (J.Zn(p_299, ref S[1318]) + ((dz_301 / d_302) * sp_306)));
_ = J.Set(self, N.walk, ref S[1321], J.Add(J.Get(self, N.walk, ref S[1320]), (Val)((J.N(dt_296) * 3.5d))));
}
double hp_304 = Lib.Hypot((J.Xn(p_299, ref S[1322]) - J.Xn(J.Get(self, N.home, ref S[1323]), ref S[1324])), (J.Zn(p_299, ref S[1325]) - J.Zn(J.Get(self, N.home, ref S[1326]), ref S[1327])));
if ((hp_304 > 18d)) { _ = J.Set(p_299, N.x, ref S[1333], (J.Xn(J.Get(self, N.home, ref S[1328]), ref S[1329]) + (((J.Xn(p_299, ref S[1330]) - J.Xn(J.Get(self, N.home, ref S[1331]), ref S[1332])) * 18d) / hp_304)));
_ = J.Set(p_299, N.z, ref S[1339], (J.Zn(J.Get(self, N.home, ref S[1334]), ref S[1335]) + (((J.Zn(p_299, ref S[1336]) - J.Zn(J.Get(self, N.home, ref S[1337]), ref S[1338])) * 18d) / hp_304)));
}
if (((J.Set(self, N.shotT, ref S[1343], (J.Gn(self, N.shotT, ref S[1342]) - J.N(dt_296))) <= 0d) && (d_302 > 5d))) { _ = J.Set(self, N.shotT, ref S[1344], 2.8d);
_ = J.M(self, N.shoot, ref S[1345], J.M(J.M(v3_30, N.set, ref S[1346], J.X(p_299, ref S[1347]), (J.Yn(p_299, ref S[1348]) + 6.5d), J.Z(p_299, ref S[1349])), N.clone, ref S[1350]), J.M(J.M(v3b_31, N.set, ref S[1351], (J.Xn(J.Get(pl_298, N.pos, ref S[1352]), ref S[1353]) + (J.Xn(J.Get(pl_298, N.vel, ref S[1354]), ref S[1355]) * 0.5d)), (J.Yn(J.Get(pl_298, N.pos, ref S[1356]), ref S[1357]) + 0.5d), (J.Zn(J.Get(pl_298, N.pos, ref S[1358]), ref S[1359]) + (J.Zn(J.Get(pl_298, N.vel, ref S[1360]), ref S[1361]) * 0.5d))), N.clone, ref S[1362]), 11d, 16742954d, 0.9d);
}
if (((J.Set(self, N.ringT, ref S[1366], (J.N(J.Get(self, N.ringT, ref S[1365])) - J.N(dt_296))) <= 0d) && (d_302 < 8d))) { _ = J.Set(self, N.ringT, ref S[1367], 4d);
_ = J.M(self, N.ringOut, ref S[1368], p_299, 16742954d, 9d);
}
}
_ = J.Set(p_299, N.y, ref S[1372], M_world.groundAt_145(J.Xn(p_299, ref S[1369]), J.Zn(p_299, ref S[1370]), (J.Yn(p_299, ref S[1371]) + 3d)));
_ = J.M(J.Get(J.Get(self, N.obj, ref S[1373]), N.position, ref S[1374]), N.copy, ref S[1375], p_299);
_ = J.Set(J.Tmp(out Val t80, J.Get(J.Get(self, N.obj, ref S[1376]), N.position, ref S[1377])), N.y, ref S[1380], (J.Yn(t80, ref S[1378]) + (Math.Abs(Lib.Sin(J.N(J.Get(self, N.walk, ref S[1379])))) * 0.2d)));
_ = J.Set(J.Get(J.Get(self, N.obj, ref S[1383]), N.rotation, ref S[1384]), N.y, ref S[1385], Lib.Atan2(dx_300, dz_301));
if ((J.Gn(self, N.hitT, ref S[1387]) > 0d)) { _ = J.M(J.Get(J.Get(self, N.hot, ref S[1388]), N.color, ref S[1389]), N.setHex, ref S[1390], 11172442d);
}
_ = J.M(self, N.paint, ref S[1391]);
_ = J.M(self, N.touch, ref S[1392], 2.3d, 7d);
if (((J.N(J.Get(self, N.stone, ref S[1394])) <= 0d) && (Lib.Random() < (J.N(dt_296) * 20d)))) { _ = M_fx.spawn_19(J.M(v3_30, N.set, ref S[1395], (J.Xn(p_299, ref S[1396]) + ((Lib.Random() - 0.5d) * 3d)), ((J.Yn(p_299, ref S[1397]) + 3d) + (Lib.Random() * 3d)), (J.Zn(p_299, ref S[1398]) + ((Lib.Random() - 0.5d) * 3d))), J.O(L5, 0d, 2d, 0d), J.O(L6, 16747066d, 0.6d, 0.3d));
}
return default(Val);
}
public static Val Titan_42_waterAt(Val self, Val pos_307, Val r_308) { if (((!J.T(J.Get(self, N.awake, ref S[1399])) || (J.N(J.Get(self, N.stone, ref S[1401])) > 0d)) || (J.N(J.M(pos_307, N.distanceTo, ref S[1404], J.M(self, N.hitSphere, ref S[1405]))) > J.N(J.Add(r_308, (Val)(2.6d)))))) { return (Val)(false);
}
_ = J.Set(self, N.cool, ref S[1407], (J.Gn(self, N.cool, ref S[1406]) + 0.38d));
_ = M_audio.sfx_20((Val)("burn"), default(Val));
_ = M_fx.burst_22(J.M(self, N.hitSphere, ref S[1408]), J.O(L1, 30d, 15659252d, 5d, 0.9d, 0.6d, 3d));
if ((J.Gn(self, N.cool, ref S[1410]) >= 1d)) { _ = J.Set(self, N.stone, ref S[1411], 6d);
_ = J.Set(self, N.took, ref S[1412], 0d);
_ = M_audio.sfx_20((Val)("ice"), default(Val));
_ = J.M(J.Get(J.Get(self, N.G, ref S[1413]), N.ui, ref S[1414]), N.banner, ref S[1415], "its skin turns to stone", "Now!", "Raise a pillar under it");
}
return (Val)(true);
}
public static Val Titan_42_fireAt(Val self, Val pos_309) { if ((!J.T(J.Get(self, N.awake, ref S[1416])) || (J.N(J.M(pos_309, N.distanceTo, ref S[1419], J.M(self, N.hitSphere, ref S[1420]))) > 2.6d))) { return (Val)(false);
}
if ((J.N(J.Get(self, N.stone, ref S[1422])) <= 0d)) { if (((J.Gn(self, N.hp, ref S[1425]) < J.Gn(self, N.maxHp, ref S[1426])) && (Lib.Random() < 0.5d))) { _ = J.Set(self, N.hp, ref S[1428], (J.Gn(self, N.hp, ref S[1427]) + 1d));
}
_ = J.Set(self, N.cool, ref S[1430], Lib.Max(0d, (J.Gn(self, N.cool, ref S[1429]) - 0.3d)));
_ = J.M(self, N.clang, ref S[1431], pos_309);
} else { _ = J.M(self, N.clang, ref S[1432], pos_309);
}
return (Val)(true);
}
public static Val Titan_42_solidHit(Val self, Val pos_310) { return (J.T(out Val t82, J.Get(self, N.awake, ref S[1433])) ? (Val)((J.N(J.M(pos_310, N.distanceTo, ref S[1436], J.M(self, N.hitSphere, ref S[1437]))) < 2.6d)) : t82);
}
public static Val Titan_42_targets(Val self, Val consider_311, Val wantFire_312, Val wantWater_313) { if (!J.T(J.Get(self, N.awake, ref S[1438]))) { return default(Val);
}
if ((J.T(wantWater_313) && (J.N(J.Get(self, N.stone, ref S[1440])) <= 0d))) { _ = J.C(consider_311, J.M(J.M(self, N.hitSphere, ref S[1441]), N.clone, ref S[1442]), 0.5d);
}
if (((J.N(J.Get(self, N.stone, ref S[1444])) > 0d) && J.Eq(J.Get(J.Get(J.Get(self, N.G, ref S[1445]), N.spells, ref S[1446]), N.kind, ref S[1447]), (Val)("terra")))) { _ = J.C(consider_311, J.M(J.M(J.Get(self, N.pos, ref S[1448]), N.clone, ref S[1449]), N.setY, ref S[1450], (J.Yn(J.Get(self, N.pos, ref S[1451]), ref S[1452]) + 0.3d)), 0.8d);
}
return default(Val);
}
public static Val Thornmother_43_ctor(Val self, Val G_314) { Val g_315 = default(Val);
_ = Guardian_35_ctor(self, G_314, "bloom", "the Thornmother", "bloom", 8d, 4d);
_ = J.Set(self, N.heartKey, ref S[1453], "heart13");
_ = J.Set(self, N.intro, ref S[1454], "Water makes it bloom");
_ = J.Set(self, N.hint, ref S[1455], "Thorns turn fire away. Water it: three splashes and it opens.");
_ = J.Set(self, N.home, ref S[1456], M_world.P_148((Val)("bloom"), 0d, 14d, 0d));
_ = J.M(J.Get(self, N.pos, ref S[1457]), N.copy, ref S[1458], J.Get(self, N.home, ref S[1459]));
_ = J.Set(self, N.wet, ref S[1460], 0d);
_ = J.Set(self, N.wetT, ref S[1461], 0d);
_ = J.Set(self, N.openT, ref S[1462], 0d);
_ = J.Set(self, N.shotT, ref S[1463], 3d);
_ = J.Set(self, N.ringT, ref S[1464], 5d);
g_315 = J.Get(self, N.obj, ref S[1465]);
Val add_316(Val geo_318, Val mat_319, double x_320, double y_321, double z_322, Val p76_5) { Val par_323 = J.Def(p76_5) ? p76_5 : g_315;
Val m_324 = (Val)new Three.Mesh(geo_318, mat_319);
_ = J.M(J.Get(m_324, N.position, ref S[1466]), N.set, ref S[1467], x_320, y_321, z_322);
_ = J.Set(m_324, N.castShadow, ref S[1468], true);
_ = J.M(par_323, N.add, ref S[1469], m_324);
return m_324;
}
Val q_317 = J.M(M_beasts.BEASTS_24, N.thornmother, ref S[1470], g_315, M_beasts.skin_7(default(Val)));
_ = J.Set(self, N.stem, ref S[1472], J.Get(q_317, N.stem, ref S[1471]));
_ = J.Set(self, N.head, ref S[1474], J.Get(q_317, N.head, ref S[1473]));
_ = J.Set(self, N.petals, ref S[1476], J.Get(q_317, N.petals, ref S[1475]));
_ = J.Set(self, N.core, ref S[1478], add_316((Val)new Three.IcosahedronGeometry(0.9d, 1d), (Val)new Three.MeshBasicMaterial(J.O(L2, 16769136d)), 0d, 0d, 0d, J.Get(self, N.head, ref S[1477])));
_ = J.Set(self, N.coreGlow, ref S[1479], M_fx.glowSprite_24((Val)(16769136d), 0.01d, 0.8d));
_ = J.M(J.Get(self, N.head, ref S[1480]), N.add, ref S[1481], J.Get(self, N.coreGlow, ref S[1482]));
_ = J.M(self, N.sleepPose, ref S[1483]);
return default(Val);
}
public static Val Thornmother_43_sleepPose(Val self) { _ = J.Set(self, N.wet, ref S[1484], 0d);
_ = J.Set(self, N.openT, ref S[1485], 0d);
_ = J.M(J.Get(J.Get(self, N.obj, ref S[1486]), N.position, ref S[1487]), N.copy, ref S[1488], J.Get(self, N.home, ref S[1489]));
_ = J.Set(J.Get(self, N.obj, ref S[1492]), N.visible, ref S[1493], !J.T(J.Get(self, N.dead, ref S[1491])));
_ = J.M(J.Get(self, N.petals, ref S[1494]), N.forEach, ref S[1495], J.F1((_78, p_325) => (Val)(J.Set(J.Get(p_325, N.rotation, ref S[1497]), N.x, ref S[1498], (-0.1d)))));
return default(Val);
}
public static Val Thornmother_43_get_open(Val self) { return (Val)((J.Gn(self, N.openT, ref S[1500]) > 0d));
}
public static Val Thornmother_43_close(Val self) { _ = J.Set(self, N.openT, ref S[1502], Lib.Min(J.Gn(self, N.openT, ref S[1501]), 0.4d));
return default(Val);
}
public static Val Thornmother_43_hitSphere(Val self) { return J.M(v3b_31, N.set, ref S[1503], J.X(J.Get(self, N.pos, ref S[1504]), ref S[1505]), (J.Yn(J.Get(self, N.pos, ref S[1506]), ref S[1507]) + 7d), J.Z(J.Get(self, N.pos, ref S[1508]), ref S[1509]));
}
public static Val Thornmother_43_update(Val self, Val dt_326) { double want_331 = default(double);
if (!J.T(J.M(self, N.tick, ref S[1510], dt_326))) { return default(Val);
}
Val G_327 = J.Get(self, N.G, ref S[1511]);
Val pl_328 = J.Get(G_327, N.player, ref S[1512]);
Val p_329 = J.Get(self, N.pos, ref S[1513]);
double d_330 = Lib.Hypot((J.Xn(J.Get(pl_328, N.pos, ref S[1514]), ref S[1515]) - J.Xn(p_329, ref S[1516])), (J.Zn(J.Get(pl_328, N.pos, ref S[1517]), ref S[1518]) - J.Zn(p_329, ref S[1519])));
if ((J.Gn(self, N.openT, ref S[1521]) > 0d)) { _ = J.Set(self, N.openT, ref S[1523], (J.Gn(self, N.openT, ref S[1522]) - J.N(dt_326)));
if ((J.Gn(self, N.openT, ref S[1525]) <= 0d)) { _ = J.Set(self, N.wet, ref S[1526], 0d);
_ = J.M(self, N.ringOut, ref S[1527], p_329, 12597866d, 8d);
_ = M_audio.sfx_20((Val)("burn"), default(Val));
}
} else { if ((J.Set(self, N.wetT, ref S[1531], (J.Gn(self, N.wetT, ref S[1530]) - J.N(dt_326))) <= 0d)) { _ = J.Set(self, N.wet, ref S[1532], 0d);
}
if ((J.Set(self, N.shotT, ref S[1536], (J.Gn(self, N.shotT, ref S[1535]) - J.N(dt_326))) <= 0d)) { _ = J.Set(self, N.shotT, ref S[1537], 2.2d);
Val from_332 = J.M(J.M(self, N.hitSphere, ref S[1538]), N.clone, ref S[1539]);
_ = J.M(self, N.shoot, ref S[1540], from_332, J.M(v3_30, N.set, ref S[1541], (J.Xn(J.Get(pl_328, N.pos, ref S[1542]), ref S[1543]) + (J.Xn(J.Get(pl_328, N.vel, ref S[1544]), ref S[1545]) * 0.5d)), (J.Yn(J.Get(pl_328, N.pos, ref S[1546]), ref S[1547]) + 0.5d), (J.Zn(J.Get(pl_328, N.pos, ref S[1548]), ref S[1549]) + (J.Zn(J.Get(pl_328, N.vel, ref S[1550]), ref S[1551]) * 0.5d))), 11d, 10145866d, 0.9d);
}
if ((J.Set(self, N.ringT, ref S[1555], (J.N(J.Get(self, N.ringT, ref S[1554])) - J.N(dt_326))) <= 0d)) { _ = J.Set(self, N.ringT, ref S[1556], ((d_330 < 9d) ? 3.5d : 6d));
_ = J.M(self, N.ringOut, ref S[1557], p_329, 6961738d, 8d);
}
}
want_331 = ((J.Gn(self, N.openT, ref S[1559]) > 0d) ? 1.3d : ((-0.1d) + (J.N(J.Get(self, N.wet, ref S[1560])) * 0.25d)));
_ = J.M(J.Get(self, N.petals, ref S[1561]), N.forEach, ref S[1562], J.F1((_83, q_333) => (Val)(J.Set(J.Tmp(out Val t85, J.Get(q_333, N.rotation, ref S[1563])), N.x, ref S[1567], (J.Xn(t85, ref S[1564]) + ((want_331 - J.Xn(J.Get(q_333, N.rotation, ref S[1565]), ref S[1566])) * Lib.Min(1d, (J.N(dt_326) * 4d))))))));
_ = J.M(J.Get(J.Get(self, N.coreGlow, ref S[1568]), N.scale, ref S[1569]), N.setScalar, ref S[1570], ((J.Gn(self, N.openT, ref S[1572]) > 0d) ? 5d : 0.01d));
_ = J.Set(J.Tmp(out Val t86, J.Get(J.Get(self, N.head, ref S[1573]), N.rotation, ref S[1574])), N.y, ref S[1578], (J.Yn(t86, ref S[1575]) + (J.N(dt_326) * ((J.Gn(self, N.openT, ref S[1577]) > 0d) ? 0.2d : 0.6d))));
if (J.NN(out Val t87, J.Get(J.Get(J.Get(self, N.stem, ref S[1579]), N.material, ref S[1580]), N.emissive, ref S[1581]))) { _ = J.M(t87, N.setHex, ref S[1582], ((J.Gn(self, N.hitT, ref S[1584]) > 0d) ? 5913104d : 0d)); }
_ = J.M(J.Get(J.Get(self, N.obj, ref S[1585]), N.position, ref S[1586]), N.copy, ref S[1587], p_329);
_ = J.M(self, N.touch, ref S[1588], 3.2d, 4d);
return default(Val);
}
public static Val Thornmother_43_waterAt(Val self, Val pos_334, Val r_335) { if (!J.T(J.Get(self, N.awake, ref S[1589]))) { return (Val)(false);
}
Val hs_336 = J.M(self, N.hitSphere, ref S[1590]);
if (((Lib.Hypot((J.Xn(pos_334, ref S[1595]) - J.Xn(hs_336, ref S[1596])), (J.Zn(pos_334, ref S[1597]) - J.Zn(hs_336, ref S[1598]))) > J.N(J.Add((Val)(3.6d), r_335))) || (J.Yn(pos_334, ref S[1601]) > (J.Yn(hs_336, ref S[1602]) + 3d)))) { return (Val)(false);
}
if (J.T(J.Get(self, N.open, ref S[1603]))) { _ = J.M(self, N.hurt, ref S[1604], 1d, pos_334);
return (Val)(true);
}
_ = (J.N(J.Set(self, N.wet, ref S[1606], J.N(J.Get(self, N.wet, ref S[1605])) + 1d)) - 1d);
_ = J.Set(self, N.wetT, ref S[1607], 6d);
_ = M_audio.sfx_20((Val)("splash"), default(Val));
if ((J.N(J.Get(self, N.wet, ref S[1609])) >= 3d)) { _ = J.Set(self, N.openT, ref S[1610], 6.5d);
_ = J.Set(self, N.took, ref S[1611], 0d);
_ = M_audio.sfx_20((Val)("chime"), default(Val));
_ = J.M(J.Get(J.Get(self, N.G, ref S[1612]), N.ui, ref S[1613]), N.banner, ref S[1614], "it blooms", "Now!", "Its heart is open");
_ = M_fx.burst_22(hs_336, J.O(L0, 50d, 16747200d, 6d, 0.8d, 0.5d));
} else { _ = J.M(J.Get(self, N.G, ref S[1615]), N.hintOnce, ref S[1616], "guard-bloom-w", "It drinks it in. Again!", 4d);
}
return (Val)(true);
}
public static Val Thornmother_43_fireAt(Val self, Val pos_337, Val r_338) { if (!J.T(J.Get(self, N.awake, ref S[1617]))) { return (Val)(false);
}
Val hs_339 = J.M(self, N.hitSphere, ref S[1618]);
if (((J.N(J.M(pos_337, N.distanceTo, ref S[1620], hs_339)) > J.N(J.Add((Val)(2.8d), r_338))) && (Lib.Hypot((J.Xn(pos_337, ref S[1625]) - J.Xn(hs_339, ref S[1626])), (J.Zn(pos_337, ref S[1627]) - J.Zn(hs_339, ref S[1628]))) > 3.4d))) { return (Val)(false);
}
if (J.T(J.Get(self, N.open, ref S[1629]))) { _ = J.M(self, N.hurt, ref S[1630], 1d, pos_337);
} else { _ = J.M(self, N.clang, ref S[1631], pos_337);
}
return (Val)(true);
}
public static Val Thornmother_43_pound(Val self, Val p_340) { if (((J.T(J.Get(self, N.awake, ref S[1632])) && J.T(J.Get(self, N.open, ref S[1633]))) && (Lib.Hypot((J.Xn(p_340, ref S[1640]) - J.Xn(J.Get(self, N.pos, ref S[1641]), ref S[1642])), (J.Zn(p_340, ref S[1643]) - J.Zn(J.Get(self, N.pos, ref S[1644]), ref S[1645]))) < 5d))) { _ = J.M(self, N.hurt, ref S[1646], 2d, J.M(J.M(self, N.hitSphere, ref S[1647]), N.clone, ref S[1648]));
}
return default(Val);
}
public static Val Thornmother_43_targets(Val self, Val consider_341, Val wantFire_342, Val wantWater_343) { if (!J.T(J.Get(self, N.awake, ref S[1649]))) { return default(Val);
}
if ((J.T(J.Get(self, N.open, ref S[1650])) || J.T(wantWater_343))) { _ = J.C(consider_341, J.M(J.M(self, N.hitSphere, ref S[1651]), N.clone, ref S[1652]), 0.5d);
}
return default(Val);
}
public static Val Shade_44_ctor(Val self, Val G_344) { _ = Guardian_35_ctor(self, G_344, "moon", "the Pale Shade", "moon", 8d, 4d);
_ = J.Set(self, N.heartKey, ref S[1653], "heart14");
_ = J.Set(self, N.intro, ref S[1654], "Only light makes it solid");
_ = J.Set(self, N.hint, ref S[1655], "It is only a shadow in the dark. Light its lamps and draw it into the light.");
_ = J.Set(self, N.home, ref S[1656], M_world.P_148((Val)("moon"), 0d, 8d, 0d));
_ = J.M(J.Get(self, N.pos, ref S[1657]), N.copy, ref S[1658], J.Get(self, N.home, ref S[1659]));
_ = J.Set(J.Tmp(out Val t88, J.Get(self, N.pos, ref S[1660])), N.y, ref S[1662], (J.Yn(t88, ref S[1661]) + 2d));
_ = J.Set(self, N.shotT, ref S[1663], 3d);
_ = J.Set(self, N.inLight, ref S[1664], 0d);
_ = J.Set(self, N.lingers, ref S[1665], 0d);
_ = J.Set(self, N.ang, ref S[1666], 0d);
{ Val m_345 = M_entities.gloomMat_58(J.O(L12, 1710640d, 789532d, true, true, 0.35d, Three.DoubleSide, 10135807d));
Val q_346 = J.M(M_beasts.BEASTS_24, N.shade, ref S[1667], J.Get(self, N.obj, ref S[1668]), m_345);
_ = J.Set(self, N.body, ref S[1670], J.Get(q_346, N.body, ref S[1669]));
_ = J.Set(self, N.headM, ref S[1672], J.Get(q_346, N.headM, ref S[1671]));
_ = J.Set(self, N.eyes, ref S[1674], J.Get(q_346, N.eyes, ref S[1673]));
}
_ = J.Set(self, N.lamps, ref S[1685], J.M(J.A((-1d), 1d), N.map, ref S[1675], J.F2((_89, s_347, i_348) => { Val q_349 = M_world.P_148((Val)("moon"), (J.N(s_347) * 11d), 4d, 0d);
Val b_350 = J.New((Val)M_entities.Brazier_49, ("shade" + J.S(i_348)), q_349, J.Get(G_344, N.scene, ref S[1676]));
_ = J.Set(J.Get(J.Get(b_350, N.obj, ref S[1679]), N.userData, ref S[1680]), N.level, ref S[1681], "moon");
_ = J.Set(b_350, N.isle, ref S[1682], "moon");
_ = J.M(J.Get(G_344, N.allLamps, ref S[1683]), N.push, ref S[1684], b_350);
return b_350;
})));
_ = J.M(self, N.sleepPose, ref S[1686]);
return default(Val);
}
public static Val Shade_44_sleepPose(Val self) { _ = J.M(J.Get(self, N.pos, ref S[1687]), N.copy, ref S[1688], J.Get(self, N.home, ref S[1689]));
_ = J.Set(J.Get(self, N.pos, ref S[1697]), N.y, ref S[1698], (M_world.groundAt_145(J.Xn(J.Get(self, N.home, ref S[1691]), ref S[1692]), J.Zn(J.Get(self, N.home, ref S[1693]), ref S[1694]), (J.Yn(J.Get(self, N.home, ref S[1695]), ref S[1696]) + 5d)) + 0.5d));
_ = J.M(J.Get(J.Get(self, N.obj, ref S[1699]), N.position, ref S[1700]), N.copy, ref S[1701], J.Get(self, N.pos, ref S[1702]));
_ = J.Set(J.Get(self, N.obj, ref S[1705]), N.visible, ref S[1706], !J.T(J.Get(self, N.dead, ref S[1704])));
_ = J.Set(self, N.inLight, ref S[1707], 0d);
_ = J.Set(self, N.lingers, ref S[1708], 0d);
return default(Val);
}
public static Val Shade_44_litLamp(Val self) { return (J.T(out Val t92, J.M(J.Get(self, N.lamps, ref S[1709]), N.find, ref S[1710], J.F1((_92, l_351) => (J.T(out Val t93, J.Get(l_351, N.lit, ref S[1711])) ? (Val)((Lib.Hypot((J.Xn(J.Get(l_351, N.pos, ref S[1720]), ref S[1721]) - J.Xn(J.Get(self, N.pos, ref S[1722]), ref S[1723])), (J.Zn(J.Get(l_351, N.pos, ref S[1724]), ref S[1725]) - J.Zn(J.Get(self, N.pos, ref S[1726]), ref S[1727]))) < 6.5d)) : t93)))) ? t92 : Val.Null);
}
public static Val Shade_44_get_open(Val self) { return (Val)((J.N(J.Get(self, N.inLight, ref S[1729])) > 0d));
}
public static Val Shade_44_close(Val self) { _ = J.Set(self, N.flee, ref S[1730], 3d);
_ = J.Set(self, N.inLight, ref S[1731], 0d);
_ = M_audio.sfx_20((Val)("thunder"), default(Val));
return default(Val);
}
public static Val Shade_44_hitSphere(Val self) { return J.M(v3b_31, N.set, ref S[1732], J.X(J.Get(self, N.pos, ref S[1733]), ref S[1734]), (J.Yn(J.Get(self, N.pos, ref S[1735]), ref S[1736]) + 4d), J.Z(J.Get(self, N.pos, ref S[1737]), ref S[1738]));
}
public static Val Shade_44_update(Val self, Val dt_352) { { Arr t94 = J.It(J.Get(self, N.lamps, ref S[1739])); for (int it94 = 0; it94 < t94.n; it94++) { Val l_364 = t94.a[it94];
{ _ = J.M(l_364, N.update, ref S[1740], dt_352, J.Get(self, N.G, ref S[1741]));
} } }
if (!J.T(J.M(self, N.tick, ref S[1742], dt_352))) { return default(Val);
}
Val G_353 = J.Get(self, N.G, ref S[1743]);
Val pl_354 = J.Get(G_353, N.player, ref S[1744]);
Val p_355 = J.Get(self, N.pos, ref S[1745]);
double dx_356 = (J.Xn(J.Get(pl_354, N.pos, ref S[1746]), ref S[1747]) - J.Xn(p_355, ref S[1748]));
double dz_357 = (J.Zn(J.Get(pl_354, N.pos, ref S[1749]), ref S[1750]) - J.Zn(p_355, ref S[1751]));
double d_358 = (J.T(out double t95, Lib.Hypot(dx_356, dz_357)) ? t95 : 1d);
_ = J.Set(self, N.ang, ref S[1753], (J.Gn(self, N.ang, ref S[1752]) + (J.N(dt_352) * 0.6d)));
double sp_359 = ((J.Gn(self, N.flee, ref S[1755]) > 0d) ? (-5d) : ((d_358 > 6d) ? 3.6d : 1d));
_ = J.Set(self, N.flee, ref S[1757], ((J.T(out double t96, J.Gn(self, N.flee, ref S[1756])) ? t96 : 0d) - J.N(dt_352)));
_ = J.Set(p_355, N.x, ref S[1760], (J.Xn(p_355, ref S[1758]) + ((((dx_356 / d_358) * sp_359) + (Lib.Cos(J.Gn(self, N.ang, ref S[1759])) * 1.2d)) * J.N(dt_352))));
_ = J.Set(p_355, N.z, ref S[1763], (J.Zn(p_355, ref S[1761]) + ((((dz_357 / d_358) * sp_359) + (Lib.Sin(J.Gn(self, N.ang, ref S[1762])) * 1.2d)) * J.N(dt_352))));
double hp_360 = Lib.Hypot((J.Xn(p_355, ref S[1764]) - J.Xn(J.Get(self, N.home, ref S[1765]), ref S[1766])), (J.Zn(p_355, ref S[1767]) - J.Zn(J.Get(self, N.home, ref S[1768]), ref S[1769])));
if ((hp_360 > 20d)) { _ = J.Set(p_355, N.x, ref S[1775], (J.Xn(J.Get(self, N.home, ref S[1770]), ref S[1771]) + (((J.Xn(p_355, ref S[1772]) - J.Xn(J.Get(self, N.home, ref S[1773]), ref S[1774])) * 20d) / hp_360)));
_ = J.Set(p_355, N.z, ref S[1781], (J.Zn(J.Get(self, N.home, ref S[1776]), ref S[1777]) + (((J.Zn(p_355, ref S[1778]) - J.Zn(J.Get(self, N.home, ref S[1779]), ref S[1780])) * 20d) / hp_360)));
}
double gy_361 = M_world.groundAt_145(J.Xn(p_355, ref S[1782]), J.Zn(p_355, ref S[1783]), (J.Yn(p_355, ref S[1784]) + 5d));
_ = J.Set(p_355, N.y, ref S[1789], (J.Yn(p_355, ref S[1785]) + ((((gy_361 == (-double.PositiveInfinity)) ? J.Yn(p_355, ref S[1786]) : ((gy_361 + 0.5d) + (Lib.Sin((J.N(J.Get(self, N.t, ref S[1787])) * 2d)) * 0.3d))) - J.Yn(p_355, ref S[1788])) * Lib.Min(1d, (J.N(dt_352) * 3d)))));
Val L_362 = ((J.Gn(self, N.flee, ref S[1791]) > 0d) ? Val.Null : J.M(self, N.litLamp, ref S[1792]));
if (J.T(L_362)) { if ((J.N(J.Get(self, N.inLight, ref S[1794])) <= 0d)) { _ = J.Set(self, N.took, ref S[1795], 0d);
}
_ = J.Set(self, N.inLight, ref S[1796], 0.3d);
if ((J.N(J.Set(self, N.lingers, ref S[1800], J.Add(J.Get(self, N.lingers, ref S[1799]), dt_352))) > 5d)) { _ = J.M(L_362, N.snuff, ref S[1801]);
_ = J.Set(self, N.lingers, ref S[1802], 0d);
_ = M_audio.sfx_20((Val)("burn"), default(Val));
_ = J.M(G_353, N.hintOnce, ref S[1803], "guard-moon-snuff", "It smothered the lamp. Light it again.", 5d);
}
} else { _ = J.Set(self, N.inLight, ref S[1805], (J.N(J.Get(self, N.inLight, ref S[1804])) - J.N(dt_352)));
_ = J.Set(self, N.lingers, ref S[1807], Lib.Max(0d, (J.N(J.Get(self, N.lingers, ref S[1806])) - J.N(dt_352))));
}
if ((J.Set(self, N.shotT, ref S[1811], (J.Gn(self, N.shotT, ref S[1810]) - J.N(dt_352))) <= 0d)) { _ = J.Set(self, N.shotT, ref S[1813], (J.T(J.Get(self, N.open, ref S[1812])) ? 3.4d : 2.4d));
_ = J.M(self, N.shoot, ref S[1814], J.M(J.M(self, N.hitSphere, ref S[1815]), N.clone, ref S[1816]), J.M(v3_30, N.set, ref S[1817], (J.Xn(J.Get(pl_354, N.pos, ref S[1818]), ref S[1819]) + (J.Xn(J.Get(pl_354, N.vel, ref S[1820]), ref S[1821]) * 0.4d)), (J.Yn(J.Get(pl_354, N.pos, ref S[1822]), ref S[1823]) + 1d), (J.Zn(J.Get(pl_354, N.pos, ref S[1824]), ref S[1825]) + (J.Zn(J.Get(pl_354, N.vel, ref S[1826]), ref S[1827]) * 0.4d))), 12d, 9075455d);
}
double op_363 = (J.T(J.Get(self, N.open, ref S[1828])) ? 0.95d : 0.35d);
_ = J.Set(J.Tmp(out Val t97, J.Get(J.Get(self, N.body, ref S[1829]), N.material, ref S[1830])), N.opacity, ref S[1835], J.Add(J.Get(t97, N.opacity, ref S[1831]), (Val)(((op_363 - J.N(J.Get(J.Get(J.Get(self, N.body, ref S[1832]), N.material, ref S[1833]), N.opacity, ref S[1834]))) * Lib.Min(1d, (J.N(dt_352) * 5d))))));
_ = J.Set(J.Get(J.Get(self, N.headM, ref S[1841]), N.material, ref S[1842]), N.opacity, ref S[1843], J.Get(J.Get(J.Get(self, N.body, ref S[1838]), N.material, ref S[1839]), N.opacity, ref S[1840]));
_ = J.M(J.Get(J.Get(J.Get(self, N.body, ref S[1844]), N.material, ref S[1845]), N.color, ref S[1846]), N.setHex, ref S[1847], (J.T(J.Get(self, N.open, ref S[1848])) ? ((J.Gn(self, N.hitT, ref S[1850]) > 0d) ? 13158655d : 6974120d) : 1710640d));
_ = J.M(J.Get(J.Get(J.Get(self, N.headM, ref S[1851]), N.material, ref S[1852]), N.color, ref S[1853]), N.copy, ref S[1854], J.Get(J.Get(J.Get(self, N.body, ref S[1855]), N.material, ref S[1856]), N.color, ref S[1857]));
_ = J.M(J.Get(J.Get(self, N.obj, ref S[1858]), N.position, ref S[1859]), N.copy, ref S[1860], p_355);
_ = J.Set(J.Get(J.Get(self, N.obj, ref S[1863]), N.rotation, ref S[1864]), N.y, ref S[1865], Lib.Atan2(dx_356, dz_357));
if (J.T(J.Get(self, N.open, ref S[1866]))) { _ = J.M(self, N.touch, ref S[1867], 1.6d, 6d);
}
return default(Val);
}
public static Val Shade_44_hitAny(Val self, Val pos_365, Val r_366, Val n_367) { if (!J.T(J.Get(self, N.awake, ref S[1868]))) { return (Val)(false);
}
if ((J.N(J.M(pos_365, N.distanceTo, ref S[1871], J.M(self, N.hitSphere, ref S[1872]))) > J.N(J.Add((Val)(2.6d), r_366)))) { return (Val)(false);
}
if (J.T(J.Get(self, N.open, ref S[1873]))) { _ = J.M(self, N.hurt, ref S[1874], n_367, pos_365);
return (Val)(true);
}
_ = J.M(J.Get(self, N.G, ref S[1875]), N.hintOnce, ref S[1876], ("guard-" + J.S(J.Get(self, N.id, ref S[1877]))), J.Get(self, N.hint, ref S[1878]), 8d);
return (Val)(false);
}
public static Val Shade_44_fireAt(Val self, Val pos_368, Val r_369) { bool hit_370 = false;
if (J.Eq(J.Get(J.Get(self, N.G, ref S[1879]), N.level, ref S[1880]), (Val)("moon"))) { { Arr t100 = J.It(J.Get(self, N.lamps, ref S[1881])); for (int it100 = 0; it100 < t100.n; it100++) { Val l_371 = t100.a[it100];
{ if ((!J.T(J.Get(l_371, N.lit, ref S[1882])) && (J.N(J.M(J.Get(l_371, N.top, ref S[1885]), N.distanceTo, ref S[1886], pos_368)) < J.N(J.Add(r_369, (Val)(1.6d)))))) { _ = J.M(l_371, N.light, ref S[1887], J.Get(self, N.G, ref S[1888]), true);
_ = J.Set(l_371, N.grow, ref S[1889], 0d);
_ = M_audio.sfx_20((Val)("brazier"), default(Val));
_ = (hit_370 = true);
}
} } }
}
return (J.T(out Val t101, J.M(self, N.hitAny, ref S[1890], pos_368, r_369, 1d)) ? t101 : (Val)(hit_370));
}
public static Val Shade_44_waterAt(Val self, Val pos_372, Val r_373) { return J.M(self, N.hitAny, ref S[1891], pos_372, r_373, 1d);
}
public static Val Shade_44_gust(Val self, Val pl_374, Val f_375) { if (!J.T(J.Get(self, N.awake, ref S[1892]))) { return default(Val);
}
double dx_376 = (J.Xn(J.Get(self, N.pos, ref S[1893]), ref S[1894]) - J.Xn(J.Get(pl_374, N.pos, ref S[1895]), ref S[1896]));
double dz_377 = (J.Zn(J.Get(self, N.pos, ref S[1897]), ref S[1898]) - J.Zn(J.Get(pl_374, N.pos, ref S[1899]), ref S[1900]));
double d_378 = (J.T(out double t102, Lib.Hypot(dx_376, dz_377)) ? t102 : 1d);
if (((d_378 < 11d) && ((((dx_376 * J.Xn(f_375, ref S[1903])) + (dz_377 * J.Zn(f_375, ref S[1904]))) / d_378) > 0.6d))) { if (J.T(J.Get(self, N.open, ref S[1905]))) { _ = J.M(self, N.hurt, ref S[1906], 1d, J.M(J.M(self, N.hitSphere, ref S[1907]), N.clone, ref S[1908]));
} else { _ = J.Set(J.Tmp(out Val t103, J.Get(self, N.pos, ref S[1909])), N.x, ref S[1912], (J.Xn(t103, ref S[1910]) + (J.Xn(f_375, ref S[1911]) * 4d)));
_ = J.Set(J.Tmp(out Val t104, J.Get(self, N.pos, ref S[1913])), N.z, ref S[1916], (J.Zn(t104, ref S[1914]) + (J.Zn(f_375, ref S[1915]) * 4d)));
_ = M_audio.sfx_20((Val)("gust"), default(Val));
}
}
return default(Val);
}
public static Val Shade_44_pound(Val self, Val p_379) { if (((J.T(J.Get(self, N.awake, ref S[1917])) && J.T(J.Get(self, N.open, ref S[1918]))) && (Lib.Hypot((J.Xn(p_379, ref S[1925]) - J.Xn(J.Get(self, N.pos, ref S[1926]), ref S[1927])), (J.Zn(p_379, ref S[1928]) - J.Zn(J.Get(self, N.pos, ref S[1929]), ref S[1930]))) < 4.5d))) { _ = J.M(self, N.hurt, ref S[1931], 2d, J.M(J.M(self, N.hitSphere, ref S[1932]), N.clone, ref S[1933]));
}
return default(Val);
}
public static Val Shade_44_targets(Val self, Val consider_380, Val wantFire_381) { if (!J.Eq(J.Get(J.Get(self, N.G, ref S[1934]), N.level, ref S[1935]), (Val)("moon"))) { return default(Val);
}
if (J.T(wantFire_381)) { { Arr t105 = J.It(J.Get(self, N.lamps, ref S[1936])); for (int it105 = 0; it105 < t105.n; it105++) { Val l_382 = t105.a[it105];
{ if ((!J.T(J.Get(l_382, N.lit, ref S[1937])) && (J.T(J.Get(self, N.awake, ref S[1938])) || J.T(J.Get(J.Get(J.Get(self, N.G, ref S[1939]), N.state, ref S[1940]), N.heart14, ref S[1941]))))) { _ = J.C(consider_380, J.Get(l_382, N.top, ref S[1942]), 0.25d);
}
} } }
}
if ((J.T(J.Get(self, N.awake, ref S[1943])) && J.T(J.Get(self, N.open, ref S[1944])))) { _ = J.C(consider_380, J.M(J.M(self, N.hitSphere, ref S[1945]), N.clone, ref S[1946]), 0.5d);
}
return default(Val);
}
public static Val Sandwyrm_45_ctor(Val self, Val G_383) { _ = Guardian_35_ctor(self, G_383, "dune", "the Sandwyrm", "dune", 8d, 4d);
_ = J.Set(self, N.heartKey, ref S[1947], "heart15");
_ = J.Set(self, N.intro, ref S[1948], "Wet sand holds it");
_ = J.Set(self, N.hint, ref S[1949], "It is under the sand. Water its mound and the sand will hold it.");
_ = J.Set(self, N.home, ref S[1950], M_world.P_148((Val)("dune"), 0d, (-12d), 0d));
_ = J.M(J.Get(self, N.pos, ref S[1951]), N.copy, ref S[1952], J.Get(self, N.home, ref S[1953]));
_ = J.Set(self, N.mode, ref S[1954], "swim");
_ = J.Set(self, N.modeT, ref S[1955], 3d);
_ = J.Set(self, N.stuck, ref S[1956], 0d);
_ = J.Set(self, N.shotT, ref S[1957], 2d);
Val hide_384 = M_beasts.skin_7(J.O(L13, 2101256d));
Val sand_385 = M_shaders.patchLit_16((Val)new Three.MeshLambertMaterial(J.O(L11, 14727288d, true)));
Val g_386 = J.Get(self, N.obj, ref S[1958]);
_ = J.Set(self, N.mound, ref S[1959], (Val)new Three.Mesh((Val)new Three.SphereGeometry(2.4d, 12d, 6d, 0d, 6.283d, 0d, 1.4d), sand_385));
_ = J.Set(J.Get(J.Get(self, N.mound, ref S[1962]), N.scale, ref S[1963]), N.y, ref S[1964], 0.5d);
_ = J.M(g_386, N.add, ref S[1965], J.Get(self, N.mound, ref S[1966]));
_ = J.Set(self, N.body, ref S[1967], (Val)new Three.Group());
_ = J.M(g_386, N.add, ref S[1968], J.Get(self, N.body, ref S[1969]));
_ = J.Set(self, N.hide, ref S[1970], hide_384);
Val t107 = J.M(M_beasts.BEASTS_24, N.wyrm, ref S[1971], J.Get(self, N.body, ref S[1972]), hide_384);
Val head_387 = J.Get(t107, N.head, ref S[1973]);
_ = J.Set(self, N.head, ref S[1974], head_387);
_ = J.Set(self, N.rise, ref S[1975], 0d);
_ = J.M(self, N.sleepPose, ref S[1976]);
return default(Val);
}
public static Val Sandwyrm_45_sleepPose(Val self) { _ = J.M(J.Get(self, N.pos, ref S[1977]), N.copy, ref S[1978], J.Get(self, N.home, ref S[1979]));
_ = J.Set(J.Get(self, N.pos, ref S[1987]), N.y, ref S[1988], M_world.groundAt_145(J.Xn(J.Get(self, N.home, ref S[1981]), ref S[1982]), J.Zn(J.Get(self, N.home, ref S[1983]), ref S[1984]), (J.Yn(J.Get(self, N.home, ref S[1985]), ref S[1986]) + 5d)));
_ = J.Set(self, N.mode, ref S[1989], "swim");
_ = J.Set(self, N.stuck, ref S[1990], 0d);
_ = J.Set(self, N.rise, ref S[1991], 0d);
_ = J.M(J.Get(J.Get(self, N.obj, ref S[1992]), N.position, ref S[1993]), N.copy, ref S[1994], J.Get(self, N.pos, ref S[1995]));
_ = J.Set(J.Get(J.Get(self, N.body, ref S[1998]), N.position, ref S[1999]), N.y, ref S[2000], (-7d));
_ = J.Set(J.Get(self, N.obj, ref S[2003]), N.visible, ref S[2004], !J.T(J.Get(self, N.dead, ref S[2002])));
return default(Val);
}
public static Val Sandwyrm_45_get_open(Val self) { return (Val)((J.N(J.Get(self, N.stuck, ref S[2006])) > 0d));
}
public static Val Sandwyrm_45_close(Val self) { _ = J.Set(self, N.stuck, ref S[2008], Lib.Min(J.N(J.Get(self, N.stuck, ref S[2007])), 0.4d));
return default(Val);
}
public static Val Sandwyrm_45_hitSphere(Val self) { return J.M(v3b_31, N.set, ref S[2009], J.X(J.Get(self, N.pos, ref S[2010]), ref S[2011]), ((J.Yn(J.Get(self, N.pos, ref S[2012]), ref S[2013]) + (J.Gn(self, N.rise, ref S[2014]) * 4d)) + 1d), J.Z(J.Get(self, N.pos, ref S[2015]), ref S[2016]));
}
public static Val Sandwyrm_45_update(Val self, Val dt_388) { if (!J.T(J.M(self, N.tick, ref S[2017], dt_388))) { return default(Val);
}
Val G_389 = J.Get(self, N.G, ref S[2018]);
Val pl_390 = J.Get(G_389, N.player, ref S[2019]);
Val p_391 = J.Get(self, N.pos, ref S[2020]);
double dx_392 = (J.Xn(J.Get(pl_390, N.pos, ref S[2021]), ref S[2022]) - J.Xn(p_391, ref S[2023]));
double dz_393 = (J.Zn(J.Get(pl_390, N.pos, ref S[2024]), ref S[2025]) - J.Zn(p_391, ref S[2026]));
double d_394 = (J.T(out double t111, Lib.Hypot(dx_392, dz_393)) ? t111 : 1d);
double want_395 = 0d;
if ((J.N(J.Get(self, N.stuck, ref S[2028])) > 0d)) { _ = J.Set(self, N.stuck, ref S[2030], (J.N(J.Get(self, N.stuck, ref S[2029])) - J.N(dt_388)));
_ = (want_395 = 0.6d);
if ((J.N(J.Get(self, N.stuck, ref S[2032])) <= 0d)) { _ = J.Set(self, N.mode, ref S[2033], "swim");
_ = J.Set(self, N.modeT, ref S[2034], 2d);
_ = J.M(self, N.ringOut, ref S[2035], p_391, 14725232d, 8d);
_ = M_audio.sfx_20((Val)("burn"), default(Val));
}
} else if (J.Eq(J.Get(self, N.mode, ref S[2036]), (Val)("swim"))) { _ = (want_395 = 0d);
double sp_397 = (6.5d * J.N(dt_388));
_ = J.Set(p_391, N.x, ref S[2038], (J.Xn(p_391, ref S[2037]) + ((dx_392 / d_394) * sp_397)));
_ = J.Set(p_391, N.z, ref S[2040], (J.Zn(p_391, ref S[2039]) + ((dz_393 / d_394) * sp_397)));
if ((Lib.Random() < (J.N(dt_388) * 30d))) { _ = M_fx.spawn_19(J.M(v3_30, N.set, ref S[2041], (J.Xn(p_391, ref S[2042]) + ((Lib.Random() - 0.5d) * 2d)), (J.Yn(p_391, ref S[2043]) + 0.4d), (J.Zn(p_391, ref S[2044]) + ((Lib.Random() - 0.5d) * 2d))), J.O(L5, 0d, 2d, 0d), J.O(L6, 14729344d, 0.6d, 0.4d));
}
if (((J.Set(self, N.modeT, ref S[2048], (J.Gn(self, N.modeT, ref S[2047]) - J.N(dt_388))) <= 0d) && (d_394 < 7d))) { _ = J.Set(self, N.mode, ref S[2049], "up");
_ = J.Set(self, N.modeT, ref S[2050], 2.6d);
_ = M_audio.sfx_20((Val)("thunder"), default(Val));
_ = J.M(G_389, N.shake, ref S[2051], 0.4d);
_ = J.M(self, N.ringOut, ref S[2052], p_391, 14725232d, 10d);
}
} else { _ = (want_395 = 1d);
if ((J.Set(self, N.shotT, ref S[2056], (J.Gn(self, N.shotT, ref S[2055]) - J.N(dt_388))) <= 0d)) { _ = J.Set(self, N.shotT, ref S[2057], 1.1d);
_ = J.M(self, N.shoot, ref S[2058], J.M(J.M(J.Get(self, N.head, ref S[2059]), N.getWorldPosition, ref S[2060], v3_30), N.clone, ref S[2061]), J.M(J.M(v3b_31, N.set, ref S[2062], J.X(J.Get(pl_390, N.pos, ref S[2063]), ref S[2064]), (J.Yn(J.Get(pl_390, N.pos, ref S[2065]), ref S[2066]) + 1d), J.Z(J.Get(pl_390, N.pos, ref S[2067]), ref S[2068])), N.clone, ref S[2069]), 12d, 14196816d, 0.6d);
}
if ((J.Set(self, N.modeT, ref S[2073], (J.Gn(self, N.modeT, ref S[2072]) - J.N(dt_388))) <= 0d)) { _ = J.Set(self, N.mode, ref S[2074], "swim");
_ = J.Set(self, N.modeT, ref S[2075], (3d + (Lib.Random() * 2d)));
}
}

double hp_396 = Lib.Hypot((J.Xn(p_391, ref S[2076]) - J.Xn(J.Get(self, N.home, ref S[2077]), ref S[2078])), (J.Zn(p_391, ref S[2079]) - J.Zn(J.Get(self, N.home, ref S[2080]), ref S[2081])));
if ((hp_396 > 24d)) { _ = J.Set(p_391, N.x, ref S[2087], (J.Xn(J.Get(self, N.home, ref S[2082]), ref S[2083]) + (((J.Xn(p_391, ref S[2084]) - J.Xn(J.Get(self, N.home, ref S[2085]), ref S[2086])) * 24d) / hp_396)));
_ = J.Set(p_391, N.z, ref S[2093], (J.Zn(J.Get(self, N.home, ref S[2088]), ref S[2089]) + (((J.Zn(p_391, ref S[2090]) - J.Zn(J.Get(self, N.home, ref S[2091]), ref S[2092])) * 24d) / hp_396)));
}
_ = J.Set(p_391, N.y, ref S[2097], M_world.groundAt_145(J.Xn(p_391, ref S[2094]), J.Zn(p_391, ref S[2095]), (J.Yn(p_391, ref S[2096]) + 5d)));
_ = J.Set(self, N.rise, ref S[2100], (J.Gn(self, N.rise, ref S[2098]) + ((want_395 - J.Gn(self, N.rise, ref S[2099])) * Lib.Min(1d, (J.N(dt_388) * 5d)))));
_ = J.Set(J.Get(J.Get(self, N.body, ref S[2104]), N.position, ref S[2105]), N.y, ref S[2106], ((-7d) + (J.Gn(self, N.rise, ref S[2103]) * 7d)));
_ = J.Set(J.Get(J.Get(self, N.body, ref S[2109]), N.rotation, ref S[2110]), N.y, ref S[2111], Lib.Atan2(dx_392, dz_393));
_ = J.Set(J.Get(J.Get(self, N.body, ref S[2117]), N.rotation, ref S[2118]), N.z, ref S[2119], ((J.N(J.Get(self, N.stuck, ref S[2115])) > 0d) ? (Lib.Sin((J.N(J.Get(self, N.t, ref S[2116])) * 20d)) * 0.05d) : 0d));
_ = J.M(J.Get(J.Get(self, N.hide, ref S[2120]), N.emissive, ref S[2121]), N.setHex, ref S[2122], ((J.Gn(self, N.hitT, ref S[2124]) > 0d) ? 9062928d : ((J.N(J.Get(self, N.stuck, ref S[2126])) > 0d) ? 3811848d : 2101256d)));
_ = J.M(J.Get(J.Get(self, N.mound, ref S[2127]), N.scale, ref S[2128]), N.set, ref S[2129], 1d, (0.5d + (J.Gn(self, N.rise, ref S[2130]) * 0.2d)), 1d);
_ = J.M(J.Get(J.Get(J.Get(self, N.mound, ref S[2131]), N.material, ref S[2132]), N.color, ref S[2133]), N.setHex, ref S[2134], ((J.N(J.Get(self, N.stuck, ref S[2136])) > 0d) ? 8018488d : 14727288d));
_ = J.M(J.Get(J.Get(self, N.obj, ref S[2137]), N.position, ref S[2138]), N.copy, ref S[2139], p_391);
if ((J.Gn(self, N.rise, ref S[2141]) > 0.4d)) { _ = J.M(self, N.touch, ref S[2142], 2.2d, 7d);
}
return default(Val);
}
public static Val Sandwyrm_45_waterAt(Val self, Val pos_398, Val r_399) { if (!J.T(J.Get(self, N.awake, ref S[2143]))) { return (Val)(false);
}
if (((Lib.Hypot((J.Xn(pos_398, ref S[2150]) - J.Xn(J.Get(self, N.pos, ref S[2151]), ref S[2152])), (J.Zn(pos_398, ref S[2153]) - J.Zn(J.Get(self, N.pos, ref S[2154]), ref S[2155]))) > J.N(J.Add((Val)(3d), r_399))) || (J.Yn(pos_398, ref S[2160]) > ((J.Yn(J.Get(self, N.pos, ref S[2161]), ref S[2162]) + 3d) + (J.Gn(self, N.rise, ref S[2163]) * 6d))))) { return (Val)(false);
}
if (J.T(J.Get(self, N.open, ref S[2164]))) { _ = J.M(self, N.hurt, ref S[2165], 1d, pos_398);
return (Val)(true);
}
_ = J.Set(self, N.stuck, ref S[2166], 6.5d);
_ = J.Set(self, N.took, ref S[2167], 0d);
_ = J.Set(self, N.mode, ref S[2168], "stuck");
_ = M_audio.sfx_20((Val)("splash"), default(Val));
_ = M_audio.sfx_20((Val)("clang"), default(Val));
_ = J.M(J.Get(J.Get(self, N.G, ref S[2169]), N.ui, ref S[2170]), N.banner, ref S[2171], "the sand sets", "Now!", "It is stuck fast");
return (Val)(true);
}
public static Val Sandwyrm_45_fireAt(Val self, Val pos_400, Val r_401) { if (!J.T(J.Get(self, N.awake, ref S[2172]))) { return (Val)(false);
}
if ((J.N(J.M(pos_400, N.distanceTo, ref S[2175], J.M(self, N.hitSphere, ref S[2176]))) > J.N(J.Add((Val)(2.6d), r_401)))) { return (Val)(false);
}
if (J.T(J.Get(self, N.open, ref S[2177]))) { _ = J.M(self, N.hurt, ref S[2178], 1d, pos_400);
} else { _ = J.M(self, N.clang, ref S[2179], pos_400);
}
return (Val)(true);
}
public static Val Sandwyrm_45_gust(Val self, Val pl_402, Val f_403) { if ((!J.T(J.Get(self, N.awake, ref S[2180])) || !J.T(J.Get(self, N.open, ref S[2181])))) { return default(Val);
}
double dx_404 = (J.Xn(J.Get(self, N.pos, ref S[2182]), ref S[2183]) - J.Xn(J.Get(pl_402, N.pos, ref S[2184]), ref S[2185]));
double dz_405 = (J.Zn(J.Get(self, N.pos, ref S[2186]), ref S[2187]) - J.Zn(J.Get(pl_402, N.pos, ref S[2188]), ref S[2189]));
double d_406 = (J.T(out double t115, Lib.Hypot(dx_404, dz_405)) ? t115 : 1d);
if (((d_406 < 11d) && ((((dx_404 * J.Xn(f_403, ref S[2192])) + (dz_405 * J.Zn(f_403, ref S[2193]))) / d_406) > 0.6d))) { _ = J.M(self, N.hurt, ref S[2194], 1d, J.M(J.M(self, N.hitSphere, ref S[2195]), N.clone, ref S[2196]));
}
return default(Val);
}
public static Val Sandwyrm_45_pound(Val self, Val p_407) { if (((J.T(J.Get(self, N.awake, ref S[2197])) && J.T(J.Get(self, N.open, ref S[2198]))) && (Lib.Hypot((J.Xn(p_407, ref S[2205]) - J.Xn(J.Get(self, N.pos, ref S[2206]), ref S[2207])), (J.Zn(p_407, ref S[2208]) - J.Zn(J.Get(self, N.pos, ref S[2209]), ref S[2210]))) < 4.5d))) { _ = J.M(self, N.hurt, ref S[2211], 2d, J.M(J.M(self, N.hitSphere, ref S[2212]), N.clone, ref S[2213]));
}
return default(Val);
}
public static Val Sandwyrm_45_targets(Val self, Val consider_408, Val wantFire_409, Val wantWater_410) { if (!J.T(J.Get(self, N.awake, ref S[2214]))) { return default(Val);
}
if ((J.T(J.Get(self, N.open, ref S[2215])) || J.T(wantWater_410))) { _ = J.C(consider_408, J.M(J.M(J.M(self, N.hitSphere, ref S[2216]), N.clone, ref S[2217]), N.setY, ref S[2218], ((J.Yn(J.Get(self, N.pos, ref S[2219]), ref S[2220]) + 0.6d) + (J.Gn(self, N.rise, ref S[2221]) * 3d))), 0.5d);
}
return default(Val);
}
public static Val Thunderhawk_46_ctor(Val self, Val G_411) { _ = Guardian_35_ctor(self, G_411, "storm", "the Thunderhawk", "storm", 8d, 4d);
_ = J.Set(self, N.heartKey, ref S[2222], "heart16");
_ = J.Set(self, N.intro, ref S[2223], "It hungers for lightning");
_ = J.Set(self, N.hint, ref S[2224], "Its feathers turn every hit. It drinks lightning: soak a cloud three times and see what it does.");
_ = J.Set(self, N.home, ref S[2225], M_world.P_148((Val)("storm"), 0d, (-8d), 0d));
_ = J.M(J.Get(self, N.pos, ref S[2226]), N.copy, ref S[2227], J.Get(self, N.home, ref S[2228]));
_ = J.Set(self, N.mode, ref S[2229], "fly");
_ = J.Set(self, N.down, ref S[2230], 0d);
_ = J.Set(self, N.shotT, ref S[2231], 2d);
_ = J.Set(self, N.ang, ref S[2232], 0d);
_ = J.Set(self, N.target, ref S[2233], Val.Null);
_ = J.Set(self, N.mat, ref S[2234], M_beasts.skin_7(J.O(L10, 15002367d, 659488d)));
Val g_412 = J.Set(self, N.bird, ref S[2235], (Val)new Three.Group());
_ = J.M(J.Get(self, N.obj, ref S[2236]), N.add, ref S[2237], g_412);
_ = J.Set(self, N.wings, ref S[2241], J.Get(J.M(M_beasts.BEASTS_24, N.hawk, ref S[2238], g_412, J.Get(self, N.mat, ref S[2239])), N.wings, ref S[2240]));
_ = J.Set(self, N.spark, ref S[2242], M_fx.glowSprite_24((Val)(12572927d), 0.01d, 0.9d));
_ = J.M(g_412, N.add, ref S[2243], J.Get(self, N.spark, ref S[2244]));
_ = J.M(self, N.sleepPose, ref S[2245]);
return default(Val);
}
public static Val Thunderhawk_46_sleepPose(Val self) { _ = J.M(J.Get(self, N.pos, ref S[2246]), N.copy, ref S[2247], J.Get(self, N.home, ref S[2248]));
_ = J.Set(J.Get(self, N.pos, ref S[2256]), N.y, ref S[2257], (M_world.groundAt_145(J.Xn(J.Get(self, N.home, ref S[2250]), ref S[2251]), J.Zn(J.Get(self, N.home, ref S[2252]), ref S[2253]), (J.Yn(J.Get(self, N.home, ref S[2254]), ref S[2255]) + 5d)) + 0.9d));
_ = J.Set(self, N.mode, ref S[2258], "fly");
_ = J.Set(self, N.down, ref S[2259], 0d);
_ = J.M(J.Get(J.Get(self, N.obj, ref S[2260]), N.position, ref S[2261]), N.copy, ref S[2262], J.Get(self, N.pos, ref S[2263]));
_ = J.M(J.Get(J.Get(self, N.bird, ref S[2264]), N.rotation, ref S[2265]), N.set, ref S[2266], 0d, 0d, 0d);
_ = J.M(J.Get(self, N.wings, ref S[2267]), N.forEach, ref S[2268], J.F1((_116, w_413) => (Val)(J.Set(J.Get(w_413, N.rotation, ref S[2271]), N.z, ref S[2272], ((-J.N(J.Get(w_413, N.sd, ref S[2270]))) * 0.3d)))));
_ = J.Set(J.Get(self, N.obj, ref S[2275]), N.visible, ref S[2276], !J.T(J.Get(self, N.dead, ref S[2274])));
return default(Val);
}
public static Val Thunderhawk_46_get_open(Val self) { return (Val)((J.N(J.Get(self, N.down, ref S[2278])) > 0d));
}
public static Val Thunderhawk_46_close(Val self) { _ = J.Set(self, N.down, ref S[2280], Lib.Min(J.N(J.Get(self, N.down, ref S[2279])), 0.5d));
return default(Val);
}
public static Val Thunderhawk_46_hitSphere(Val self) { return J.M(v3b_31, N.set, ref S[2281], J.X(J.Get(self, N.pos, ref S[2282]), ref S[2283]), (J.Yn(J.Get(self, N.pos, ref S[2284]), ref S[2285]) + 0.4d), J.Z(J.Get(self, N.pos, ref S[2286]), ref S[2287]));
}
public static Val Thunderhawk_46_update(Val self, Val dt_414) { Val p_417 = default(Val);
double flap_419 = default(double);
if (!J.T(J.M(self, N.tick, ref S[2288], dt_414))) { return default(Val);
}
Val G_415 = J.Get(self, N.G, ref S[2289]);
Val pl_416 = J.Get(G_415, N.player, ref S[2290]);
p_417 = J.Get(self, N.pos, ref S[2291]);
Val S_418 = J.Get(G_415, N.storm, ref S[2292]);
flap_419 = 6d;
if ((J.N(J.Get(self, N.down, ref S[2294])) > 0d)) { _ = J.Set(self, N.down, ref S[2296], (J.N(J.Get(self, N.down, ref S[2295])) - J.N(dt_414)));
_ = (flap_419 = 0d);
double gy_421 = M_world.groundAt_145(J.Xn(p_417, ref S[2297]), J.Zn(p_417, ref S[2298]), (J.Yn(p_417, ref S[2299]) + 2d));
_ = J.Set(p_417, N.y, ref S[2301], Lib.Max((gy_421 + 0.9d), (J.Yn(p_417, ref S[2300]) - (14d * J.N(dt_414)))));
_ = J.Set(J.Get(J.Get(self, N.bird, ref S[2304]), N.rotation, ref S[2305]), N.z, ref S[2306], 0.9d);
if ((J.N(J.Get(self, N.down, ref S[2308])) <= 0d)) { _ = J.Set(self, N.mode, ref S[2309], "fly");
_ = M_audio.sfx_20((Val)("gust"), default(Val));
_ = J.M(self, N.ringOut, ref S[2310], p_417, 12572927d, 9d);
}
} else { _ = J.Set(J.Tmp(out Val t120, J.Get(J.Get(self, N.bird, ref S[2311]), N.rotation, ref S[2312])), N.z, ref S[2314], (J.Zn(t120, ref S[2313]) * 0.9d));
Val tc_422 = (J.NN(out Val t121, S_418) ? J.At(J.M(J.M(J.Get(t121, N.clouds, ref S[2315]), N.filter, ref S[2316], J.F1((_121, c_423) => (Val)(((J.Gn(c_423, N.thunder, ref S[2318]) > 0d) && (Lib.Hypot((J.Xn(J.Get(c_423, N.pos, ref S[2327]), ref S[2328]) - J.Xn(J.Get(self, N.home, ref S[2329]), ref S[2330])), (J.Zn(J.Get(c_423, N.pos, ref S[2331]), ref S[2332]) - J.Zn(J.Get(self, N.home, ref S[2333]), ref S[2334]))) < 40d))))), N.sort, ref S[2335], J.F2((_122, a_424, b_425) => (Val)((J.N(J.M(J.Get(a_424, N.pos, ref S[2336]), N.distanceTo, ref S[2337], p_417)) - J.N(J.M(J.Get(b_425, N.pos, ref S[2338]), N.distanceTo, ref S[2339], p_417)))))), 0d) : default(Val));
if (J.T(tc_422)) { if (!J.Eq(J.Get(self, N.mode, ref S[2340]), (Val)("seek"))) { _ = J.Set(self, N.mode, ref S[2341], "seek");
_ = J.M(J.Get(G_415, N.ui, ref S[2342]), N.hint, ref S[2343], "The Thunderhawk turns toward the thundercloud!", 4d);
}
_ = J.M(v3_30, N.subVectors, ref S[2344], J.Get(tc_422, N.pos, ref S[2345]), p_417);
double d_426 = J.N(J.M(v3_30, N.length, ref S[2346]));
_ = J.M(v3_30, N.setLength, ref S[2347], Lib.Min(d_426, (9d * J.N(dt_414))));
_ = J.M(p_417, N.add, ref S[2348], v3_30);
_ = (flap_419 = 12d);
if ((d_426 < 2.6d)) { _ = J.Set(tc_422, N.thunder, ref S[2349], 0d);
_ = J.Set(tc_422, N.wet, ref S[2350], 0d);
_ = J.M(S_418, N.zap, ref S[2351], J.Get(tc_422, N.pos, ref S[2352]), J.M(p_417, N.clone, ref S[2353]));
_ = J.Set(self, N.down, ref S[2354], 6.5d);
_ = J.Set(self, N.took, ref S[2355], 0d);
_ = J.Set(self, N.mode, ref S[2356], "down");
_ = M_audio.sfx_20((Val)("clang"), default(Val));
_ = J.M(G_415, N.shake, ref S[2357], 0.5d);
_ = J.M(J.Get(G_415, N.ui, ref S[2358]), N.banner, ref S[2359], "struck by its own storm", "Now!", "It is down");
}
} else { _ = J.Set(self, N.mode, ref S[2360], "fly");
_ = J.Set(self, N.ang, ref S[2362], (J.Gn(self, N.ang, ref S[2361]) + (J.N(dt_414) * 0.6d)));
Val want_427 = J.M(v3_30, N.set, ref S[2363], (J.Xn(J.Get(pl_416, N.pos, ref S[2364]), ref S[2365]) + (Lib.Cos(J.Gn(self, N.ang, ref S[2366])) * 9d)), (J.Yn(J.Get(pl_416, N.pos, ref S[2367]), ref S[2368]) + 7d), (J.Zn(J.Get(pl_416, N.pos, ref S[2369]), ref S[2370]) + (Lib.Sin(J.Gn(self, N.ang, ref S[2371])) * 9d)));
double k_428 = Lib.Min(1d, (J.N(dt_414) * 1.2d));
_ = J.M(p_417, N.lerp, ref S[2372], want_427, k_428);
if ((J.Set(self, N.shotT, ref S[2376], (J.Gn(self, N.shotT, ref S[2375]) - J.N(dt_414))) <= 0d)) { _ = J.Set(self, N.shotT, ref S[2377], 2d);
_ = J.M(self, N.shoot, ref S[2378], J.M(p_417, N.clone, ref S[2379]), J.M(J.M(v3b_31, N.set, ref S[2380], J.X(J.Get(pl_416, N.pos, ref S[2381]), ref S[2382]), (J.Yn(J.Get(pl_416, N.pos, ref S[2383]), ref S[2384]) + 1d), J.Z(J.Get(pl_416, N.pos, ref S[2385]), ref S[2386])), N.clone, ref S[2387]), 13d, 12572927d);
}
}
}
double hp_420 = Lib.Hypot((J.Xn(p_417, ref S[2388]) - J.Xn(J.Get(self, N.home, ref S[2389]), ref S[2390])), (J.Zn(p_417, ref S[2391]) - J.Zn(J.Get(self, N.home, ref S[2392]), ref S[2393])));
if ((hp_420 > 34d)) { _ = J.Set(p_417, N.x, ref S[2399], (J.Xn(J.Get(self, N.home, ref S[2394]), ref S[2395]) + (((J.Xn(p_417, ref S[2396]) - J.Xn(J.Get(self, N.home, ref S[2397]), ref S[2398])) * 34d) / hp_420)));
_ = J.Set(p_417, N.z, ref S[2405], (J.Zn(J.Get(self, N.home, ref S[2400]), ref S[2401]) + (((J.Zn(p_417, ref S[2402]) - J.Zn(J.Get(self, N.home, ref S[2403]), ref S[2404])) * 34d) / hp_420)));
}
_ = J.M(J.Get(self, N.wings, ref S[2406]), N.forEach, ref S[2407], J.F1((_123, w_429) => (Val)(J.Set(J.Get(w_429, N.rotation, ref S[2411]), N.z, ref S[2412], ((-J.N(J.Get(w_429, N.sd, ref S[2409]))) * (J.T(flap_419) ? (Lib.Sin((J.N(J.Get(self, N.t, ref S[2410])) * flap_419)) * 0.6d) : 0.1d))))));
_ = J.Set(J.Get(J.Get(self, N.bird, ref S[2421]), N.rotation, ref S[2422]), N.y, ref S[2423], Lib.Atan2((J.Xn(J.Get(pl_416, N.pos, ref S[2415]), ref S[2416]) - J.Xn(p_417, ref S[2417])), (J.Zn(J.Get(pl_416, N.pos, ref S[2418]), ref S[2419]) - J.Zn(p_417, ref S[2420]))));
_ = J.M(J.Get(J.Get(self, N.mat, ref S[2424]), N.emissive, ref S[2425]), N.setHex, ref S[2426], ((J.Gn(self, N.hitT, ref S[2428]) > 0d) ? 6978218d : ((J.N(J.Get(self, N.down, ref S[2430])) > 0d) ? 2767466d : 659488d)));
_ = J.M(J.Get(J.Get(self, N.spark, ref S[2431]), N.scale, ref S[2432]), N.setScalar, ref S[2433], ((J.N(J.Get(self, N.down, ref S[2435])) > 0d) ? (3d + (Lib.Random() * 2d)) : 0.01d));
_ = J.M(J.Get(J.Get(self, N.obj, ref S[2436]), N.position, ref S[2437]), N.copy, ref S[2438], p_417);
if ((J.N(J.Get(self, N.down, ref S[2440])) > 0d)) { _ = J.M(self, N.touch, ref S[2441], 2d, 2d);
}
return default(Val);
}
public static Val Thunderhawk_46_fireAt(Val self, Val pos_430, Val r_431) { if ((!J.T(J.Get(self, N.awake, ref S[2442])) || (J.N(J.M(pos_430, N.distanceTo, ref S[2445], J.M(self, N.hitSphere, ref S[2446]))) > J.N(J.Add((Val)(2.4d), r_431))))) { return (Val)(false);
}
if (J.T(J.Get(self, N.open, ref S[2447]))) { _ = J.M(self, N.hurt, ref S[2448], 1d, pos_430);
} else { _ = J.M(self, N.clang, ref S[2449], pos_430);
}
return (Val)(true);
}
public static Val Thunderhawk_46_waterAt(Val self, Val pos_432, Val r_433) { return J.M(self, N.fireAt, ref S[2450], pos_432, r_433);
}
public static Val Thunderhawk_46_gust(Val self, Val pl_434, Val f_435) { if ((!J.T(J.Get(self, N.awake, ref S[2451])) || !J.T(J.Get(self, N.open, ref S[2452])))) { return default(Val);
}
double dx_436 = (J.Xn(J.Get(self, N.pos, ref S[2453]), ref S[2454]) - J.Xn(J.Get(pl_434, N.pos, ref S[2455]), ref S[2456]));
double dz_437 = (J.Zn(J.Get(self, N.pos, ref S[2457]), ref S[2458]) - J.Zn(J.Get(pl_434, N.pos, ref S[2459]), ref S[2460]));
double d_438 = (J.T(out double t125, Lib.Hypot(dx_436, dz_437)) ? t125 : 1d);
if (((d_438 < 11d) && ((((dx_436 * J.Xn(f_435, ref S[2463])) + (dz_437 * J.Zn(f_435, ref S[2464]))) / d_438) > 0.6d))) { _ = J.M(self, N.hurt, ref S[2465], 1d, J.M(J.M(self, N.hitSphere, ref S[2466]), N.clone, ref S[2467]));
}
return default(Val);
}
public static Val Thunderhawk_46_pound(Val self, Val p_439) { if (((J.T(J.Get(self, N.awake, ref S[2468])) && J.T(J.Get(self, N.open, ref S[2469]))) && (Lib.Hypot((J.Xn(p_439, ref S[2476]) - J.Xn(J.Get(self, N.pos, ref S[2477]), ref S[2478])), (J.Zn(p_439, ref S[2479]) - J.Zn(J.Get(self, N.pos, ref S[2480]), ref S[2481]))) < 4.5d))) { _ = J.M(self, N.hurt, ref S[2482], 2d, J.M(J.M(self, N.hitSphere, ref S[2483]), N.clone, ref S[2484]));
}
return default(Val);
}
public static Val Thunderhawk_46_targets(Val self, Val consider_440) { if ((J.T(J.Get(self, N.awake, ref S[2485])) && J.T(J.Get(self, N.open, ref S[2486])))) { _ = J.C(consider_440, J.M(J.M(self, N.hitSphere, ref S[2487]), N.clone, ref S[2488]), 0.5d);
}
return default(Val);
}
public static Val Golem_48_ctor(Val self, Val G_441) { Val g_442 = default(Val);
_ = Guardian_35_ctor(self, G_441, "prism", "the Prism Golem", "prism", 8d, 8d);
_ = J.Set(self, N.fans, ref S[2489], true);
_ = J.Set(self, N.heartKey, ref S[2490], "heart17");
_ = J.Set(self, N.intro, ref S[2491], "It remembers every spell");
_ = J.Set(self, N.hint, ref S[2492], "It shrugs off the spell it remembers. Hit it with a different one each time.");
_ = J.Set(self, N.home, ref S[2493], M_world.P_148((Val)("prism"), 0d, (-12d), 0d));
_ = J.M(J.Get(self, N.pos, ref S[2494]), N.copy, ref S[2495], J.Get(self, N.home, ref S[2496]));
_ = J.Set(self, N.kind, ref S[2497], "none");
_ = J.Set(self, N.shotT, ref S[2498], 2.5d);
_ = J.Set(self, N.walk, ref S[2499], 0d);
_ = J.Set(self, N.yaw, ref S[2500], 0d);
_ = J.Set(self, N.seen, ref S[2501], Lib.New_Set());
_ = J.Set(self, N.mat, ref S[2503], M_beasts.skin_7(J.O(L15, 3d, J.Get(GKIND_COL_47, N.none, ref S[2502]), 1050648d, true, 0.92d)));
g_442 = J.Get(self, N.obj, ref S[2504]);
Val add_443(Val geo_444, Val mat_445, double x_446, double y_447, double z_448, Val p130_5) { Val par_449 = J.Def(p130_5) ? p130_5 : g_442;
Val m_450 = (Val)new Three.Mesh(geo_444, mat_445);
_ = J.M(J.Get(m_450, N.position, ref S[2505]), N.set, ref S[2506], x_446, y_447, z_448);
_ = J.Set(m_450, N.castShadow, ref S[2507], true);
_ = J.M(par_449, N.add, ref S[2508], m_450);
return m_450;
}
{ Val q_451 = J.M(M_beasts.BEASTS_24, N.golem, ref S[2509], g_442, J.Get(self, N.mat, ref S[2510]));
_ = J.Set(self, N.legs, ref S[2512], J.Get(q_451, N.legs, ref S[2511]));
_ = J.Set(self, N.arms, ref S[2514], J.Get(q_451, N.arms, ref S[2513]));
_ = J.Set(self, N.body, ref S[2516], J.Get(q_451, N.body, ref S[2515]));
}
_ = J.Set(self, N.eye, ref S[2517], add_443((Val)new Three.SphereGeometry(0.22d, 8d, 6d), (Val)new Three.MeshBasicMaterial(J.O(L2, 16777215d)), 0d, 6.85d, 0.8d, default(Val)));
_ = J.Set(self, N.glow, ref S[2518], M_fx.glowSprite_24((Val)(14731519d), 5d, 0.4d));
_ = J.Set(J.Get(J.Get(self, N.glow, ref S[2521]), N.position, ref S[2522]), N.y, ref S[2523], 4.4d);
_ = J.M(g_442, N.add, ref S[2524], J.Get(self, N.glow, ref S[2525]));
_ = J.M(self, N.sleepPose, ref S[2526]);
return default(Val);
}
public static Val Golem_48_sleepPose(Val self) { _ = J.M(J.Get(self, N.pos, ref S[2527]), N.copy, ref S[2528], J.Get(self, N.home, ref S[2529]));
_ = J.Set(J.Get(self, N.pos, ref S[2537]), N.y, ref S[2538], M_world.groundAt_145(J.Xn(J.Get(self, N.home, ref S[2531]), ref S[2532]), J.Zn(J.Get(self, N.home, ref S[2533]), ref S[2534]), (J.Yn(J.Get(self, N.home, ref S[2535]), ref S[2536]) + 5d)));
_ = J.M(self, N.setKind, ref S[2539], "none");
_ = J.M(J.Get(J.Get(self, N.obj, ref S[2540]), N.position, ref S[2541]), N.copy, ref S[2542], J.Get(self, N.pos, ref S[2543]));
_ = J.Set(J.Get(self, N.obj, ref S[2546]), N.visible, ref S[2547], !J.T(J.Get(self, N.dead, ref S[2545])));
return default(Val);
}
public static Val Golem_48_setKind(Val self, Val k_452) { _ = J.Set(self, N.kind, ref S[2548], k_452);
Val c_453 = J.GetK(GKIND_COL_47, k_452);
_ = J.M(J.Get(J.Get(self, N.mat, ref S[2549]), N.color, ref S[2550]), N.setHex, ref S[2551], c_453);
_ = J.M(J.Get(J.Get(self, N.mat, ref S[2552]), N.emissive, ref S[2553]), N.setHex, ref S[2554], (J.Eq(k_452, (Val)("none")) ? 1050648d : J.N(J.M(J.M((Val)new Three.Color(c_453), N.multiplyScalar, ref S[2555], 0.3d), N.getHex, ref S[2556]))));
_ = J.M(J.Get(J.Get(J.Get(self, N.glow, ref S[2557]), N.material, ref S[2558]), N.color, ref S[2559]), N.setHex, ref S[2560], c_453);
return default(Val);
}
public static Val Golem_48_hitSphere(Val self) { return J.M(v3b_31, N.set, ref S[2561], J.X(J.Get(self, N.pos, ref S[2562]), ref S[2563]), (J.Yn(J.Get(self, N.pos, ref S[2564]), ref S[2565]) + 4.4d), J.Z(J.Get(self, N.pos, ref S[2566]), ref S[2567]));
}
public static Val Golem_48_hitBy(Val self, Val k_454, Val at_455) { if (!J.T(J.Get(self, N.awake, ref S[2568]))) { return default(Val);
}
if (J.Eq(k_454, J.Get(self, N.kind, ref S[2569]))) { _ = J.M(self, N.clang, ref S[2570], at_455);
return default(Val);
}
_ = J.M(self, N.setKind, ref S[2571], k_454);
_ = J.Set(self, N.took, ref S[2572], 0d);
_ = J.M(self, N.hurt, ref S[2573], 1d, at_455);
_ = J.M(J.Get(self, N.seen, ref S[2574]), N.add, ref S[2575], k_454);
if ((J.Gn(self, N.hp, ref S[2577]) > 0d)) { _ = M_fx.burst_22(at_455, J.O(L0, 30d, J.GetK(GKIND_COL_47, k_454), 7d, 0.6d, 0.5d));
if (J.Eq(J.Get(J.Get(self, N.seen, ref S[2578]), N.size, ref S[2579]), (Val)(1d))) { _ = J.M(J.Get(J.Get(self, N.G, ref S[2580]), N.ui, ref S[2581]), N.hint, ref S[2582], "It cracked! Now it remembers that spell. Use a different one.", 5d);
}
}
return default(Val);
}
public static Val Golem_48_update(Val self, Val dt_456) { if (!J.T(J.M(self, N.tick, ref S[2583], dt_456))) { return default(Val);
}
Val G_457 = J.Get(self, N.G, ref S[2584]);
Val pl_458 = J.Get(G_457, N.player, ref S[2585]);
Val p_459 = J.Get(self, N.pos, ref S[2586]);
double dx_460 = (J.Xn(J.Get(pl_458, N.pos, ref S[2587]), ref S[2588]) - J.Xn(p_459, ref S[2589]));
double dz_461 = (J.Zn(J.Get(pl_458, N.pos, ref S[2590]), ref S[2591]) - J.Zn(p_459, ref S[2592]));
double d_462 = Lib.Hypot(dx_460, dz_461);
{ Arr t129 = J.It(J.Get(J.Get(G_457, N.spells, ref S[2593]), N.pillars, ref S[2594])); for (int it129 = 0; it129 < t129.n; it129++) { Val q_464 = t129.a[it129];
{ if (((J.Gn(q_464, N.life, ref S[2596]) > 0d) && !J.T(J.Get(q_464, N.golemSeen, ref S[2597])))) { _ = J.Set(q_464, N.golemSeen, ref S[2598], true);
if ((Lib.Hypot((J.Xn(q_464, ref S[2604]) - J.Xn(p_459, ref S[2605])), (J.Zn(q_464, ref S[2606]) - J.Zn(p_459, ref S[2607]))) < (J.Gn(q_464, N.r, ref S[2608]) + 2.2d))) { _ = J.M(self, N.hitBy, ref S[2609], "stone", J.M(J.M(self, N.hitSphere, ref S[2610]), N.clone, ref S[2611]));
_ = J.Set(p_459, N.y, ref S[2613], (J.Yn(p_459, ref S[2612]) + 1d));
}
}
} } }
_ = J.Set(self, N.yaw, ref S[2614], Lib.Atan2(dx_460, dz_461));
if ((d_462 > 5d)) { double sp_465 = (1.8d * J.N(dt_456));
_ = J.Set(p_459, N.x, ref S[2616], (J.Xn(p_459, ref S[2615]) + ((dx_460 / d_462) * sp_465)));
_ = J.Set(p_459, N.z, ref S[2618], (J.Zn(p_459, ref S[2617]) + ((dz_461 / d_462) * sp_465)));
_ = J.Set(self, N.walk, ref S[2620], J.Add(J.Get(self, N.walk, ref S[2619]), (Val)((J.N(dt_456) * 4d))));
}
double hp_463 = Lib.Hypot((J.Xn(p_459, ref S[2621]) - J.Xn(J.Get(self, N.home, ref S[2622]), ref S[2623])), (J.Zn(p_459, ref S[2624]) - J.Zn(J.Get(self, N.home, ref S[2625]), ref S[2626])));
if ((hp_463 > 20d)) { _ = J.Set(p_459, N.x, ref S[2632], (J.Xn(J.Get(self, N.home, ref S[2627]), ref S[2628]) + (((J.Xn(p_459, ref S[2629]) - J.Xn(J.Get(self, N.home, ref S[2630]), ref S[2631])) * 20d) / hp_463)));
_ = J.Set(p_459, N.z, ref S[2638], (J.Zn(J.Get(self, N.home, ref S[2633]), ref S[2634]) + (((J.Zn(p_459, ref S[2635]) - J.Zn(J.Get(self, N.home, ref S[2636]), ref S[2637])) * 20d) / hp_463)));
}
_ = J.Set(p_459, N.y, ref S[2642], M_world.groundAt_145(J.Xn(p_459, ref S[2639]), J.Zn(p_459, ref S[2640]), (J.Yn(p_459, ref S[2641]) + 3d)));
if ((J.Set(self, N.shotT, ref S[2646], (J.Gn(self, N.shotT, ref S[2645]) - J.N(dt_456))) <= 0d)) { Val k_466 = J.Get(self, N.kind, ref S[2647]);
Val from_467 = J.M(J.M(J.M(self, N.hitSphere, ref S[2648]), N.clone, ref S[2649]), N.setY, ref S[2650], (J.Yn(p_459, ref S[2651]) + 7d));
Val to_468 = J.M(v3_30, N.set, ref S[2652], (J.Xn(J.Get(pl_458, N.pos, ref S[2653]), ref S[2654]) + (J.Xn(J.Get(pl_458, N.vel, ref S[2655]), ref S[2656]) * 0.3d)), (J.Yn(J.Get(pl_458, N.pos, ref S[2657]), ref S[2658]) + 1d), (J.Zn(J.Get(pl_458, N.pos, ref S[2659]), ref S[2660]) + (J.Zn(J.Get(pl_458, N.vel, ref S[2661]), ref S[2662]) * 0.3d)));
if (J.Eq(k_466, (Val)("stone"))) { _ = J.Set(self, N.shotT, ref S[2663], 3d);
_ = J.M(self, N.ringOut, ref S[2664], p_459, J.Get(GKIND_COL_47, N.stone, ref S[2665]), 8d);
} else if (J.Eq(k_466, (Val)("wind"))) { _ = J.Set(self, N.shotT, ref S[2666], 2.6d);
_ = M_audio.sfx_20((Val)("gust"), default(Val));
if ((d_462 < 14d)) { _ = J.Set(J.Tmp(out Val t130, J.Get(pl_458, N.vel, ref S[2667])), N.x, ref S[2669], (J.Xn(t130, ref S[2668]) + ((dx_460 / (J.T(out double t131, d_462) ? t131 : 1d)) * 16d)));
_ = J.Set(J.Tmp(out Val t132, J.Get(pl_458, N.vel, ref S[2670])), N.z, ref S[2672], (J.Zn(t132, ref S[2671]) + ((dz_461 / (J.T(out double t133, d_462) ? t133 : 1d)) * 16d)));
_ = J.Set(J.Get(pl_458, N.vel, ref S[2676]), N.y, ref S[2677], Lib.Max(J.Yn(J.Get(pl_458, N.vel, ref S[2674]), ref S[2675]), 6d));
_ = M_fx.burst_22(J.Get(pl_458, N.pos, ref S[2678]), J.O(L0, 24d, J.Get(GKIND_COL_47, N.wind, ref S[2679]), 6d, 0.5d, 0.4d));
}
} else if (J.Eq(k_466, (Val)("water"))) { _ = J.Set(self, N.shotT, ref S[2680], 2.2d);
{ Arr t135 = (kept135 ??= J.It(J.A((-0.25d), 0d, 0.25d))); for (int it135 = 0; it135 < t135.n; it135++) { Val o_469 = t135.a[it135];
{ _ = J.M(self, N.shoot, ref S[2681], from_467, J.M(J.M(to_468, N.clone, ref S[2682]), N.add, ref S[2683], J.M(v3b_31, N.set, ref S[2684], ((Lib.Cos(J.Gn(self, N.yaw, ref S[2685])) * J.N(o_469)) * d_462), 0d, (((-Lib.Sin(J.Gn(self, N.yaw, ref S[2686]))) * J.N(o_469)) * d_462))), 12d, J.Get(GKIND_COL_47, N.water, ref S[2687]), 0.5d);
} } }
} else { _ = J.Set(self, N.shotT, ref S[2688], (J.Eq(k_466, (Val)("fire")) ? 1.6d : 2.4d));
_ = J.M(self, N.shoot, ref S[2689], from_467, to_468, 14d, J.GetK(GKIND_COL_47, k_466));
}


}
_ = J.M(J.Get(self, N.legs, ref S[2690]), N.forEach, ref S[2691], J.F2((_136, l_470, i_471) => { _ = J.Set(J.Get(l_470, N.rotation, ref S[2694]), N.x, ref S[2695], (Lib.Sin(J.N(J.Add(J.Get(self, N.walk, ref S[2693]), (Val)((J.N(i_471) * Math.PI))))) * 0.4d));
return default(Val);
}));
_ = J.M(J.Get(self, N.arms, ref S[2696]), N.forEach, ref S[2697], J.F2((_137, a_472, i_473) => { _ = J.Set(J.Get(a_472, N.rotation, ref S[2700]), N.x, ref S[2701], (Lib.Sin(J.N(J.Add((Val)((J.N(J.Get(self, N.t, ref S[2699])) * 2d)), i_473))) * 0.3d));
return default(Val);
}));
_ = J.Set(J.Tmp(out Val t138, J.Get(J.Get(self, N.body, ref S[2702]), N.rotation, ref S[2703])), N.y, ref S[2705], (J.Yn(t138, ref S[2704]) + (J.N(dt_456) * 0.6d)));
_ = J.M(J.Get(J.Get(self, N.mat, ref S[2706]), N.emissive, ref S[2707]), N.setHex, ref S[2708], ((J.Gn(self, N.hitT, ref S[2710]) > 0d) ? 16777215d : (J.Eq(J.Get(self, N.kind, ref S[2711]), (Val)("none")) ? 1050648d : J.N(J.M(J.M((Val)new Three.Color(J.GetK(GKIND_COL_47, J.Get(self, N.kind, ref S[2712]))), N.multiplyScalar, ref S[2713], 0.3d), N.getHex, ref S[2714])))));
_ = J.M(J.Get(J.Get(self, N.obj, ref S[2715]), N.position, ref S[2716]), N.copy, ref S[2717], p_459);
_ = J.Set(J.Get(J.Get(self, N.obj, ref S[2721]), N.rotation, ref S[2722]), N.y, ref S[2723], J.Get(self, N.yaw, ref S[2720]));
_ = J.M(self, N.touch, ref S[2724], 2.2d, 8d);
return default(Val);
}
public static Val Golem_48_fireAt(Val self, Val pos_474, Val r_475) { if ((!J.T(J.Get(self, N.awake, ref S[2725])) || (J.N(J.M(pos_474, N.distanceTo, ref S[2728], J.M(self, N.hitSphere, ref S[2729]))) > J.N(J.Add((Val)(2.6d), r_475))))) { return (Val)(false);
}
_ = J.M(self, N.hitBy, ref S[2730], "fire", pos_474);
return (Val)(true);
}
public static Val Golem_48_waterAt(Val self, Val pos_476, Val r_477) { if ((!J.T(J.Get(self, N.awake, ref S[2731])) || (J.N(J.M(pos_476, N.distanceTo, ref S[2734], J.M(self, N.hitSphere, ref S[2735]))) > J.N(J.Add((Val)(2.6d), r_477))))) { return (Val)(false);
}
_ = J.M(self, N.hitBy, ref S[2736], "water", pos_476);
return (Val)(true);
}
public static Val Golem_48_gust(Val self, Val pl_478, Val f_479) { if (!J.T(J.Get(self, N.awake, ref S[2737]))) { return default(Val);
}
double dx_480 = (J.Xn(J.Get(self, N.pos, ref S[2738]), ref S[2739]) - J.Xn(J.Get(pl_478, N.pos, ref S[2740]), ref S[2741]));
double dz_481 = (J.Zn(J.Get(self, N.pos, ref S[2742]), ref S[2743]) - J.Zn(J.Get(pl_478, N.pos, ref S[2744]), ref S[2745]));
double d_482 = (J.T(out double t140, Lib.Hypot(dx_480, dz_481)) ? t140 : 1d);
if (((d_482 < 12d) && ((((dx_480 * J.Xn(f_479, ref S[2748])) + (dz_481 * J.Zn(f_479, ref S[2749]))) / d_482) > 0.6d))) { _ = J.M(self, N.hitBy, ref S[2750], "wind", J.M(J.M(self, N.hitSphere, ref S[2751]), N.clone, ref S[2752]));
}
return default(Val);
}
public static Val Golem_48_solidHit(Val self, Val pos_483) { return (J.T(out Val t141, J.Get(self, N.awake, ref S[2753])) ? (Val)((J.N(J.M(pos_483, N.distanceTo, ref S[2756], J.M(self, N.hitSphere, ref S[2757]))) < 2.2d)) : t141);
}
public static Val Golem_48_targets(Val self, Val consider_484) { if (J.T(J.Get(self, N.awake, ref S[2758]))) { _ = J.C(consider_484, J.M(J.M(self, N.hitSphere, ref S[2759]), N.clone, ref S[2760]), 0.5d);
}
return default(Val);
}
public static Val Choir_49_ctor(Val self, Val G_485) { _ = Guardian_35_ctor(self, G_485, "echo", "the Hollow Choir", "echo", 6d, 6d);
_ = J.Set(self, N.heartKey, ref S[2761], "heart18");
_ = J.Set(self, N.intro, ref S[2762], "It sings away every blow");
_ = J.Set(self, N.hint, ref S[2763], "It sings away a single hit. Strike it twice at the same moment: cast from an echo stone, then again as the echo fires.");
_ = J.Set(self, N.home, ref S[2764], M_world.P_148((Val)("echo"), 0d, (-10d), 0d));
_ = J.M(J.Get(self, N.pos, ref S[2765]), N.copy, ref S[2766], J.Get(self, N.home, ref S[2767]));
_ = J.Set(self, N.lastHit, ref S[2768], (-9d));
_ = J.Set(self, N.shotT, ref S[2769], 2.5d);
_ = J.Set(self, N.ringT, ref S[2770], 5d);
_ = J.Set(self, N.ang, ref S[2771], 0d);
_ = J.Set(self, N.maskM, ref S[2772], M_beasts.skin_7(J.O(L16, 3d, 1714726d)));
_ = J.Set(self, N.masks, ref S[2780], J.M(J.A(0d, 1d, 2d), N.map, ref S[2773], J.F1((_144, k_486) => { Val g_487 = J.M(M_beasts.BEASTS_24, N.choir, ref S[2774], J.Get(self, N.obj, ref S[2775]), J.Get(self, N.maskM, ref S[2776]), k_486);
_ = J.Set(J.Get(g_487, N.userData, ref S[2778]), N.k, ref S[2779], k_486);
return g_487;
})));
_ = J.Set(self, N.core, ref S[2781], (Val)new Three.Mesh((Val)new Three.IcosahedronGeometry(0.7d, 1d), (Val)new Three.MeshBasicMaterial(J.O(L2, 10154200d))));
_ = J.M(J.Get(self, N.obj, ref S[2782]), N.add, ref S[2783], J.Get(self, N.core, ref S[2784]));
_ = J.Set(self, N.halo, ref S[2785], M_fx.glowSprite_24((Val)(10154200d), 5d, 0.5d));
_ = J.M(J.Get(self, N.obj, ref S[2786]), N.add, ref S[2787], J.Get(self, N.halo, ref S[2788]));
_ = J.M(self, N.sleepPose, ref S[2789]);
return default(Val);
}
public static Val Choir_49_sleepPose(Val self) { _ = J.M(J.Get(self, N.pos, ref S[2790]), N.copy, ref S[2791], J.Get(self, N.home, ref S[2792]));
_ = J.Set(J.Get(self, N.pos, ref S[2800]), N.y, ref S[2801], (M_world.groundAt_145(J.Xn(J.Get(self, N.home, ref S[2794]), ref S[2795]), J.Zn(J.Get(self, N.home, ref S[2796]), ref S[2797]), (J.Yn(J.Get(self, N.home, ref S[2798]), ref S[2799]) + 5d)) + 2.2d));
_ = J.M(J.Get(J.Get(self, N.obj, ref S[2802]), N.position, ref S[2803]), N.copy, ref S[2804], J.Get(self, N.pos, ref S[2805]));
_ = J.Set(J.Get(self, N.obj, ref S[2808]), N.visible, ref S[2809], !J.T(J.Get(self, N.dead, ref S[2807])));
_ = J.M(self, N.place, ref S[2810], 0d);
return default(Val);
}
public static Val Choir_49_place(Val self, Val spread_488) { _ = J.M(J.Get(self, N.masks, ref S[2811]), N.forEach, ref S[2812], J.F2((_147, g_489, k_490) => { double a_491 = (J.Gn(self, N.ang, ref S[2813]) + (J.N(k_490) * 2.094d));
_ = J.M(J.Get(g_489, N.position, ref S[2814]), N.set, ref S[2815], (Lib.Cos(a_491) * J.N(J.Add((Val)(1.6d), spread_488))), (1.6d + (Lib.Sin(J.N(J.Add((Val)((J.N(J.Get(self, N.t, ref S[2816])) * 2d)), k_490))) * 0.3d)), (Lib.Sin(a_491) * J.N(J.Add((Val)(1.6d), spread_488))));
_ = J.Set(J.Get(g_489, N.rotation, ref S[2818]), N.y, ref S[2819], Lib.Atan2(Lib.Cos(a_491), Lib.Sin(a_491)));
return default(Val);
}));
_ = J.Set(J.Get(J.Get(self, N.core, ref S[2822]), N.position, ref S[2823]), N.y, ref S[2824], 1.6d);
_ = J.Set(J.Get(J.Get(self, N.halo, ref S[2827]), N.position, ref S[2828]), N.y, ref S[2829], 1.6d);
return default(Val);
}
public static Val Choir_49_hitSphere(Val self) { return J.M(v3b_31, N.set, ref S[2830], J.X(J.Get(self, N.pos, ref S[2831]), ref S[2832]), (J.Yn(J.Get(self, N.pos, ref S[2833]), ref S[2834]) + 1.6d), J.Z(J.Get(self, N.pos, ref S[2835]), ref S[2836]));
}
public static Val Choir_49_strike(Val self, Val at_492) { if (!J.T(J.Get(self, N.awake, ref S[2837]))) { return default(Val);
}
Val t_493 = J.Get(J.Get(self, N.G, ref S[2838]), N.time, ref S[2839]);
double d_494 = (J.N(t_493) - J.N(J.Get(self, N.lastHit, ref S[2840])));
_ = J.Set(self, N.lastHit, ref S[2841], t_493);
if ((d_494 < 0.3d)) { _ = J.Set(self, N.took, ref S[2842], 0d);
_ = J.M(self, N.hurt, ref S[2843], 1d, at_492);
_ = J.Set(self, N.lastHit, ref S[2844], (-9d));
_ = J.M(J.Get(J.Get(self, N.G, ref S[2845]), N.ui, ref S[2846]), N.hint, ref S[2847], "Two at once: it cracks!", 3d);
} else { _ = J.M(self, N.clang, ref S[2848], at_492);
_ = M_fx.burst_22(at_492, J.O(L0, 16d, 10154200d, 5d, 0.5d, 0.4d));
}
return default(Val);
}
public static Val Choir_49_update(Val self, Val dt_495) { if (!J.T(J.M(self, N.tick, ref S[2849], dt_495))) { _ = J.Set(self, N.ang, ref S[2851], (J.Gn(self, N.ang, ref S[2850]) + (J.N(dt_495) * 0.4d)));
if (!J.T(J.Get(self, N.dead, ref S[2852]))) { _ = J.M(self, N.place, ref S[2853], 0d);
}
return default(Val);
}
Val G_496 = J.Get(self, N.G, ref S[2854]);
Val pl_497 = J.Get(G_496, N.player, ref S[2855]);
Val p_498 = J.Get(self, N.pos, ref S[2856]);
_ = J.Set(self, N.ang, ref S[2858], (J.Gn(self, N.ang, ref S[2857]) + (J.N(dt_495) * 1.2d)));
double dx_499 = (J.Xn(J.Get(pl_497, N.pos, ref S[2859]), ref S[2860]) - J.Xn(p_498, ref S[2861]));
double dz_500 = (J.Zn(J.Get(pl_497, N.pos, ref S[2862]), ref S[2863]) - J.Zn(p_498, ref S[2864]));
double d_501 = Lib.Hypot(dx_499, dz_500);
if ((d_501 > 6d)) { _ = J.Set(p_498, N.x, ref S[2866], (J.Xn(p_498, ref S[2865]) + (((dx_499 / d_501) * 1.4d) * J.N(dt_495))));
_ = J.Set(p_498, N.z, ref S[2868], (J.Zn(p_498, ref S[2867]) + (((dz_500 / d_501) * 1.4d) * J.N(dt_495))));
}
double hp_502 = Lib.Hypot((J.Xn(p_498, ref S[2869]) - J.Xn(J.Get(self, N.home, ref S[2870]), ref S[2871])), (J.Zn(p_498, ref S[2872]) - J.Zn(J.Get(self, N.home, ref S[2873]), ref S[2874])));
if ((hp_502 > 14d)) { _ = J.Set(p_498, N.x, ref S[2880], (J.Xn(J.Get(self, N.home, ref S[2875]), ref S[2876]) + (((J.Xn(p_498, ref S[2877]) - J.Xn(J.Get(self, N.home, ref S[2878]), ref S[2879])) * 14d) / hp_502)));
_ = J.Set(p_498, N.z, ref S[2886], (J.Zn(J.Get(self, N.home, ref S[2881]), ref S[2882]) + (((J.Zn(p_498, ref S[2883]) - J.Zn(J.Get(self, N.home, ref S[2884]), ref S[2885])) * 14d) / hp_502)));
}
_ = J.Set(p_498, N.y, ref S[2892], (J.Yn(p_498, ref S[2887]) + (((M_world.groundAt_145(J.Xn(p_498, ref S[2888]), J.Zn(p_498, ref S[2889]), (J.Yn(p_498, ref S[2890]) + 3d)) + 2.2d) - J.Yn(p_498, ref S[2891])) * Lib.Min(1d, (J.N(dt_495) * 3d)))));
if ((J.Set(self, N.shotT, ref S[2896], (J.Gn(self, N.shotT, ref S[2895]) - J.N(dt_495))) <= 0d)) { _ = J.Set(self, N.shotT, ref S[2897], 2.4d);
Val from_503 = J.M(J.M(self, N.hitSphere, ref S[2898]), N.clone, ref S[2899]);
_ = J.M(self, N.shoot, ref S[2900], from_503, J.M(v3_30, N.set, ref S[2901], (J.Xn(J.Get(pl_497, N.pos, ref S[2902]), ref S[2903]) + (J.Xn(J.Get(pl_497, N.vel, ref S[2904]), ref S[2905]) * 0.4d)), (J.Yn(J.Get(pl_497, N.pos, ref S[2906]), ref S[2907]) + 1d), (J.Zn(J.Get(pl_497, N.pos, ref S[2908]), ref S[2909]) + (J.Zn(J.Get(pl_497, N.vel, ref S[2910]), ref S[2911]) * 0.4d))), 12d, 10154200d);
}
if ((J.Set(self, N.ringT, ref S[2915], (J.N(J.Get(self, N.ringT, ref S[2914])) - J.N(dt_495))) <= 0d)) { _ = J.Set(self, N.ringT, ref S[2916], 6d);
_ = J.M(self, N.ringOut, ref S[2917], J.M(J.M(p_498, N.clone, ref S[2918]), N.setY, ref S[2919], M_world.groundAt_145(J.Xn(p_498, ref S[2920]), J.Zn(p_498, ref S[2921]), J.Yn(p_498, ref S[2922]))), 10154200d, 8d);
}
_ = J.M(self, N.place, ref S[2923], ((J.Gn(self, N.hitT, ref S[2925]) > 0d) ? 0.8d : 0d));
_ = J.M(J.Get(J.Get(self, N.maskM, ref S[2926]), N.emissive, ref S[2927]), N.setHex, ref S[2928], ((J.Gn(self, N.hitT, ref S[2930]) > 0d) ? 6982272d : 1714726d));
_ = J.Set(J.Tmp(out Val t148, J.Get(J.Get(self, N.core, ref S[2931]), N.rotation, ref S[2932])), N.y, ref S[2934], (J.Yn(t148, ref S[2933]) + (J.N(dt_495) * 2d)));
_ = J.M(J.Get(J.Get(self, N.obj, ref S[2935]), N.position, ref S[2936]), N.copy, ref S[2937], p_498);
_ = J.M(self, N.touch, ref S[2938], 1.6d, 3.4d);
return default(Val);
}
public static Val Choir_49_fireAt(Val self, Val pos_504, Val r_505) { if ((!J.T(J.Get(self, N.awake, ref S[2939])) || (J.N(J.M(pos_504, N.distanceTo, ref S[2942], J.M(self, N.hitSphere, ref S[2943]))) > J.N(J.Add((Val)(2.6d), r_505))))) { return (Val)(false);
}
_ = J.M(self, N.strike, ref S[2944], J.M(pos_504, N.clone, ref S[2945]));
return (Val)(true);
}
public static Val Choir_49_waterAt(Val self, Val pos_506, Val r_507) { return J.M(self, N.fireAt, ref S[2946], pos_506, r_507);
}
public static Val Choir_49_gust(Val self, Val pl_508, Val f_509) { if (!J.T(J.Get(self, N.awake, ref S[2947]))) { return default(Val);
}
double dx_510 = (J.Xn(J.Get(self, N.pos, ref S[2948]), ref S[2949]) - J.Xn(J.Get(pl_508, N.pos, ref S[2950]), ref S[2951]));
double dz_511 = (J.Zn(J.Get(self, N.pos, ref S[2952]), ref S[2953]) - J.Zn(J.Get(pl_508, N.pos, ref S[2954]), ref S[2955]));
double d_512 = (J.T(out double t149, Lib.Hypot(dx_510, dz_511)) ? t149 : 1d);
if (((d_512 < 12d) && ((((dx_510 * J.Xn(f_509, ref S[2958])) + (dz_511 * J.Zn(f_509, ref S[2959]))) / d_512) > 0.6d))) { _ = J.M(self, N.strike, ref S[2960], J.M(J.M(self, N.hitSphere, ref S[2961]), N.clone, ref S[2962]));
}
return default(Val);
}
public static Val Choir_49_solidHit(Val self, Val pos_513) { return (J.T(out Val t150, J.Get(self, N.awake, ref S[2963])) ? (Val)((J.N(J.M(pos_513, N.distanceTo, ref S[2966], J.M(self, N.hitSphere, ref S[2967]))) < 2d)) : t150);
}
public static Val Choir_49_targets(Val self, Val consider_514) { if (J.T(J.Get(self, N.awake, ref S[2968]))) { _ = J.C(consider_514, J.M(J.M(self, N.hitSphere, ref S[2969]), N.clone, ref S[2970]), 0.5d);
}
return default(Val);
}
public static Val Sporeking_50_ctor(Val self, Val G_515) { _ = Guardian_35_ctor(self, G_515, "cap", "the Sporeking", "cap", 8d, 3d);
_ = J.Set(self, N.fans, ref S[2971], true);
_ = J.Set(self, N.heartKey, ref S[2972], "heart19");
_ = J.Set(self, N.intro, ref S[2973], "Its cap is its crown");
_ = J.Set(self, N.hint, ref S[2974], "Its cap turns every blow. Burn it down with ember, then strike its bare head.");
_ = J.Set(self, N.home, ref S[2975], M_world.P_148((Val)("cap"), 0d, (-10d), 0d));
_ = J.M(J.Get(self, N.pos, ref S[2976]), N.copy, ref S[2977], J.Get(self, N.home, ref S[2978]));
_ = J.Set(self, N.size, ref S[2979], 3d);
_ = J.Set(self, N.bare, ref S[2980], 0d);
_ = J.Set(self, N.burnT, ref S[2981], 0d);
_ = J.Set(self, N.hopT, ref S[2982], 2d);
_ = J.Set(self, N.vy, ref S[2983], 0d);
_ = J.Set(self, N.air, ref S[2984], false);
_ = J.Set(self, N.shotT, ref S[2985], 3d);
_ = J.Set(self, N.k, ref S[2986], 3d);
_ = J.Set(self, N.capM, ref S[2987], M_beasts.skin_7(J.O(L16, 2d, 1704968d)));
{ Val q_516 = J.M(M_beasts.BEASTS_24, N.sporeking, ref S[2988], J.Get(self, N.obj, ref S[2989]), M_beasts.skin_7(J.O(L17, 2d)), J.Get(self, N.capM, ref S[2990]));
_ = J.Set(self, N.stalk, ref S[2993], J.Set(self, N.head, ref S[2992], J.Get(q_516, N.stalk, ref S[2991])));
_ = J.Set(self, N.capMesh, ref S[2995], J.Get(q_516, N.capMesh, ref S[2994]));
}
_ = J.Set(self, N.plat, ref S[2996], J.O(L18, 0d, 0d, 2d, (-999d), (-1000d), true, 20d));
_ = J.M(J.Get(G_515, N.platforms, ref S[2997]), N.push, ref S[2998], J.Get(self, N.plat, ref S[2999]));
_ = J.M(self, N.sleepPose, ref S[3000]);
return default(Val);
}
public static Val Sporeking_50_sleepPose(Val self) { _ = J.M(J.Get(self, N.pos, ref S[3001]), N.copy, ref S[3002], J.Get(self, N.home, ref S[3003]));
_ = J.Set(J.Get(self, N.pos, ref S[3011]), N.y, ref S[3012], M_world.groundAt_145(J.Xn(J.Get(self, N.home, ref S[3005]), ref S[3006]), J.Zn(J.Get(self, N.home, ref S[3007]), ref S[3008]), (J.Yn(J.Get(self, N.home, ref S[3009]), ref S[3010]) + 5d)));
_ = J.Set(self, N.size, ref S[3013], 3d);
_ = J.Set(self, N.bare, ref S[3014], 0d);
_ = J.Set(self, N.k, ref S[3015], 3d);
_ = J.Set(self, N.air, ref S[3016], false);
_ = J.Set(self, N.vy, ref S[3017], 0d);
_ = J.M(J.Get(J.Get(self, N.obj, ref S[3018]), N.position, ref S[3019]), N.copy, ref S[3020], J.Get(self, N.pos, ref S[3021]));
_ = J.Set(J.Get(self, N.obj, ref S[3024]), N.visible, ref S[3025], !J.T(J.Get(self, N.dead, ref S[3023])));
_ = J.Set(J.Get(self, N.plat, ref S[3027]), N.solid, ref S[3028], false);
_ = J.Set(J.Get(self, N.plat, ref S[3030]), N.top, ref S[3031], (-999d));
return default(Val);
}
public static Val Sporeking_50_get_open(Val self) { return (Val)((J.N(J.Get(self, N.bare, ref S[3033])) > 0d));
}
public static Val Sporeking_50_close(Val self) { _ = J.Set(self, N.bare, ref S[3035], Lib.Min(J.N(J.Get(self, N.bare, ref S[3034])), 0.3d));
return default(Val);
}
public static Val Sporeking_50_hitSphere(Val self) { return J.M(v3b_31, N.set, ref S[3036], J.X(J.Get(self, N.pos, ref S[3037]), ref S[3038]), (J.Yn(J.Get(self, N.pos, ref S[3039]), ref S[3040]) + 3d), J.Z(J.Get(self, N.pos, ref S[3041]), ref S[3042]));
}
public static Val Sporeking_50_burn(Val self, Val at_517) { if (((J.Gn(self, N.burnT, ref S[3044]) > 0d) || J.Eq(J.Get(self, N.size, ref S[3045]), (Val)(0d)))) { return default(Val);
}
_ = J.Set(self, N.burnT, ref S[3046], 0.5d);
_ = (J.N(J.Set(self, N.size, ref S[3048], J.N(J.Get(self, N.size, ref S[3047])) - 1d)) + 1d);
_ = M_audio.sfx_20((Val)("burn"), default(Val));
_ = M_fx.burst_22(at_517, J.O(L1, 30d, 16742960d, 6d, 0.6d, 0.5d, 2d));
if (J.Eq(J.Get(self, N.size, ref S[3049]), (Val)(0d))) { _ = J.Set(self, N.bare, ref S[3050], 5d);
_ = J.Set(self, N.took, ref S[3051], 0d);
_ = M_audio.sfx_20((Val)("clang"), default(Val));
_ = J.M(J.Get(J.Get(self, N.G, ref S[3052]), N.ui, ref S[3053]), N.banner, ref S[3054], "its cap is gone", "Now!", "Strike its bare head");
}
return default(Val);
}
public static Val Sporeking_50_update(Val self, Val dt_518) { if (!J.T(J.M(self, N.tick, ref S[3055], dt_518))) { if (!J.T(J.Get(self, N.dead, ref S[3056]))) { _ = J.Set(J.Get(self, N.plat, ref S[3058]), N.solid, ref S[3059], false);
_ = J.Set(J.Get(self, N.plat, ref S[3061]), N.top, ref S[3062], (-999d));
}
return default(Val);
}
Val G_519 = J.Get(self, N.G, ref S[3063]);
Val pl_520 = J.Get(G_519, N.player, ref S[3064]);
Val p_521 = J.Get(self, N.pos, ref S[3065]);
_ = J.Set(self, N.burnT, ref S[3067], (J.Gn(self, N.burnT, ref S[3066]) - J.N(dt_518)));
if ((J.N(J.Get(self, N.bare, ref S[3069])) > 0d)) { _ = J.Set(self, N.bare, ref S[3071], (J.N(J.Get(self, N.bare, ref S[3070])) - J.N(dt_518)));
if ((J.N(J.Get(self, N.bare, ref S[3073])) <= 0d)) { _ = J.Set(self, N.size, ref S[3074], 3d);
_ = M_audio.sfx_20((Val)("tide"), default(Val));
_ = J.M(self, N.ringOut, ref S[3075], p_521, 14196991d, 9d);
}
} else { double gy_524 = M_world.groundAt_145(J.Xn(p_521, ref S[3076]), J.Zn(p_521, ref S[3077]), (J.Yn(p_521, ref S[3078]) + 3d));
if ((!J.T(J.Get(self, N.air, ref S[3079])) && (J.Set(self, N.hopT, ref S[3083], (J.Gn(self, N.hopT, ref S[3082]) - J.N(dt_518))) <= 0d))) { _ = J.Set(self, N.hopT, ref S[3084], 2.6d);
_ = J.Set(self, N.air, ref S[3085], true);
_ = J.Set(self, N.vy, ref S[3086], 13d);
double dx_525 = (J.Xn(J.Get(pl_520, N.pos, ref S[3087]), ref S[3088]) - J.Xn(p_521, ref S[3089]));
double dz_526 = (J.Zn(J.Get(pl_520, N.pos, ref S[3090]), ref S[3091]) - J.Zn(p_521, ref S[3092]));
double d_527 = (J.T(out double t157, Lib.Hypot(dx_525, dz_526)) ? t157 : 1d);
_ = J.Set(self, N.hv, ref S[3093], J.O(L19, ((dx_525 / d_527) * Lib.Min(7d, (d_527 / 1.6d))), ((dz_526 / d_527) * Lib.Min(7d, (d_527 / 1.6d)))));
}
if (J.T(J.Get(self, N.air, ref S[3094]))) { _ = J.Set(self, N.vy, ref S[3096], (J.N(J.Get(self, N.vy, ref S[3095])) - (22d * J.N(dt_518))));
_ = J.Set(p_521, N.x, ref S[3100], (J.Xn(p_521, ref S[3097]) + (J.Xn(J.Get(self, N.hv, ref S[3098]), ref S[3099]) * J.N(dt_518))));
_ = J.Set(p_521, N.z, ref S[3104], (J.Zn(p_521, ref S[3101]) + (J.Zn(J.Get(self, N.hv, ref S[3102]), ref S[3103]) * J.N(dt_518))));
_ = J.Set(p_521, N.y, ref S[3107], (J.Yn(p_521, ref S[3105]) + (J.N(J.Get(self, N.vy, ref S[3106])) * J.N(dt_518))));
double g2_528 = M_world.groundAt_145(J.Xn(p_521, ref S[3108]), J.Zn(p_521, ref S[3109]), (J.Yn(p_521, ref S[3110]) + 3d));
if (((J.Yn(p_521, ref S[3112]) <= g2_528) && (J.N(J.Get(self, N.vy, ref S[3114])) < 0d))) { _ = J.Set(p_521, N.y, ref S[3115], g2_528);
_ = J.Set(self, N.air, ref S[3116], false);
_ = J.M(self, N.ringOut, ref S[3117], p_521, 14196991d, 8d);
_ = J.M(G_519, N.shake, ref S[3118], 0.3d);
}
} else { _ = J.Set(p_521, N.y, ref S[3119], gy_524);
}
if ((J.Set(self, N.shotT, ref S[3123], (J.Gn(self, N.shotT, ref S[3122]) - J.N(dt_518))) <= 0d)) { _ = J.Set(self, N.shotT, ref S[3124], 3d);
{ Arr t158 = (kept136 ??= J.It(J.A((-0.3d), 0d, 0.3d))); for (int it158 = 0; it158 < t158.n; it158++) { Val a_529 = t158.a[it158];
{ double dx_530 = (J.Xn(J.Get(pl_520, N.pos, ref S[3125]), ref S[3126]) - J.Xn(p_521, ref S[3127]));
double dz_531 = (J.Zn(J.Get(pl_520, N.pos, ref S[3128]), ref S[3129]) - J.Zn(p_521, ref S[3130]));
double c_532 = Lib.Cos(J.N(a_529));
double sn_533 = Lib.Sin(J.N(a_529));
_ = J.M(self, N.shoot, ref S[3131], J.M(J.M(J.M(self, N.hitSphere, ref S[3132]), N.clone, ref S[3133]), N.setY, ref S[3134], (J.Yn(p_521, ref S[3135]) + 4d)), J.M(v3_30, N.set, ref S[3136], (J.Xn(p_521, ref S[3137]) + ((dx_530 * c_532) - (dz_531 * sn_533))), (J.Yn(J.Get(pl_520, N.pos, ref S[3138]), ref S[3139]) + 1d), (J.Zn(p_521, ref S[3140]) + ((dx_530 * sn_533) + (dz_531 * c_532)))), 10d, 14196991d, 0.6d);
} } }
}
}
double hp_522 = Lib.Hypot((J.Xn(p_521, ref S[3141]) - J.Xn(J.Get(self, N.home, ref S[3142]), ref S[3143])), (J.Zn(p_521, ref S[3144]) - J.Zn(J.Get(self, N.home, ref S[3145]), ref S[3146])));
if ((hp_522 > 18d)) { _ = J.Set(p_521, N.x, ref S[3152], (J.Xn(J.Get(self, N.home, ref S[3147]), ref S[3148]) + (((J.Xn(p_521, ref S[3149]) - J.Xn(J.Get(self, N.home, ref S[3150]), ref S[3151])) * 18d) / hp_522)));
_ = J.Set(p_521, N.z, ref S[3158], (J.Zn(J.Get(self, N.home, ref S[3153]), ref S[3154]) + (((J.Zn(p_521, ref S[3155]) - J.Zn(J.Get(self, N.home, ref S[3156]), ref S[3157])) * 18d) / hp_522)));
}
_ = J.Set(self, N.k, ref S[3162], J.Add(J.Get(self, N.k, ref S[3159]), (Val)(((J.N(J.Get(self, N.size, ref S[3160])) - J.N(J.Get(self, N.k, ref S[3161]))) * Lib.Min(1d, (J.N(dt_518) * 6d))))));
double cr_523 = (0.6d + (J.N(J.Get(self, N.k, ref S[3163])) * 0.75d));
_ = J.M(J.Get(J.Get(self, N.capMesh, ref S[3164]), N.scale, ref S[3165]), N.set, ref S[3166], cr_523, (cr_523 * 0.6d), cr_523);
_ = J.Set(J.Get(self, N.capMesh, ref S[3170]), N.visible, ref S[3171], (J.N(J.Get(self, N.k, ref S[3169])) > 0.08d));
_ = Lib.Object_assign(J.Get(self, N.plat, ref S[3172]), J.O(L20, J.X(p_521, ref S[3173]), J.Z(p_521, ref S[3174]), (cr_523 * 0.95d), ((J.Yn(p_521, ref S[3175]) + 3.2d) + (cr_523 * 0.6d)), (J.N(J.Get(self, N.size, ref S[3177])) > 0d), (14d + (J.N(J.Get(self, N.size, ref S[3178])) * 4d))));
_ = J.Set(J.Get(self, N.plat, ref S[3182]), N.bottom, ref S[3183], (J.N(J.Get(J.Get(self, N.plat, ref S[3180]), N.top, ref S[3181])) - 0.4d));
_ = J.M(J.Get(J.Get(self, N.capM, ref S[3184]), N.emissive, ref S[3185]), N.setHex, ref S[3186], ((J.Gn(self, N.hitT, ref S[3188]) > 0d) ? 9054778d : ((J.N(J.Get(self, N.bare, ref S[3190])) > 0d) ? 0d : 1704968d)));
if (J.NN(out Val t161, J.Get(J.Get(J.Get(self, N.head, ref S[3191]), N.material, ref S[3192]), N.emissive, ref S[3193])) && J.NN(out Val t162, J.Get(t161, N.setHex, ref S[3194]))) { _ = J.CS(t162, t161, (((J.N(J.Get(self, N.bare, ref S[3196])) > 0d) && (J.Gn(self, N.hitT, ref S[3198]) > 0d)) ? 6965818d : 0d)); }
_ = J.M(J.Get(J.Get(self, N.obj, ref S[3199]), N.position, ref S[3200]), N.copy, ref S[3201], p_521);
_ = J.Set(J.Get(J.Get(self, N.obj, ref S[3210]), N.rotation, ref S[3211]), N.y, ref S[3212], Lib.Atan2((J.Xn(J.Get(pl_520, N.pos, ref S[3204]), ref S[3205]) - J.Xn(p_521, ref S[3206])), (J.Zn(J.Get(pl_520, N.pos, ref S[3207]), ref S[3208]) - J.Zn(p_521, ref S[3209]))));
_ = J.Set(J.Get(J.Get(self, N.obj, ref S[3218]), N.rotation, ref S[3219]), N.z, ref S[3220], ((J.N(J.Get(self, N.bare, ref S[3216])) > 0d) ? (Lib.Sin((J.N(J.Get(self, N.t, ref S[3217])) * 6d)) * 0.15d) : 0d));
_ = J.M(self, N.touch, ref S[3221], 1.4d, 3d);
return default(Val);
}
public static Val Sporeking_50_fireAt(Val self, Val pos_534, Val r_535) { if ((!J.T(J.Get(self, N.awake, ref S[3222])) || (J.N(J.M(pos_534, N.distanceTo, ref S[3225], J.M(self, N.hitSphere, ref S[3226]))) > J.N(J.Add((Val)(2.8d), r_535))))) { return (Val)(false);
}
if (J.T(J.Get(self, N.open, ref S[3227]))) { _ = J.M(self, N.hurt, ref S[3228], 1d, pos_534);
} else { _ = J.M(self, N.burn, ref S[3229], pos_534);
}
return (Val)(true);
}
public static Val Sporeking_50_waterAt(Val self, Val pos_536, Val r_537) { if ((!J.T(J.Get(self, N.awake, ref S[3230])) || (J.N(J.M(pos_536, N.distanceTo, ref S[3233], J.M(self, N.hitSphere, ref S[3234]))) > J.N(J.Add((Val)(2.8d), r_537))))) { return (Val)(false);
}
if (J.T(J.Get(self, N.open, ref S[3235]))) { _ = J.M(self, N.hurt, ref S[3236], 1d, pos_536);
} else if ((J.N(J.Get(self, N.size, ref S[3238])) < 3d)) { _ = (J.N(J.Set(self, N.size, ref S[3240], J.N(J.Get(self, N.size, ref S[3239])) + 1d)) - 1d);
_ = M_audio.sfx_20((Val)("tide"), default(Val));
_ = J.M(J.Get(self, N.G, ref S[3241]), N.hintOnce, ref S[3242], "king-grow", "Water only makes its cap grow back.", 5d);
} else { _ = J.M(self, N.clang, ref S[3243], pos_536);
}

return (Val)(true);
}
public static Val Sporeking_50_gust(Val self, Val pl_538, Val f_539) { if ((!J.T(J.Get(self, N.awake, ref S[3244])) || !J.T(J.Get(self, N.open, ref S[3245])))) { return default(Val);
}
double dx_540 = (J.Xn(J.Get(self, N.pos, ref S[3246]), ref S[3247]) - J.Xn(J.Get(pl_538, N.pos, ref S[3248]), ref S[3249]));
double dz_541 = (J.Zn(J.Get(self, N.pos, ref S[3250]), ref S[3251]) - J.Zn(J.Get(pl_538, N.pos, ref S[3252]), ref S[3253]));
double d_542 = (J.T(out double t165, Lib.Hypot(dx_540, dz_541)) ? t165 : 1d);
if (((d_542 < 11d) && ((((dx_540 * J.Xn(f_539, ref S[3256])) + (dz_541 * J.Zn(f_539, ref S[3257]))) / d_542) > 0.6d))) { _ = J.M(self, N.hurt, ref S[3258], 1d, J.M(J.M(self, N.hitSphere, ref S[3259]), N.clone, ref S[3260]));
}
return default(Val);
}
public static Val Sporeking_50_pound(Val self, Val p_543) { if (((J.T(J.Get(self, N.awake, ref S[3261])) && J.T(J.Get(self, N.open, ref S[3262]))) && (Lib.Hypot((J.Xn(p_543, ref S[3269]) - J.Xn(J.Get(self, N.pos, ref S[3270]), ref S[3271])), (J.Zn(p_543, ref S[3272]) - J.Zn(J.Get(self, N.pos, ref S[3273]), ref S[3274]))) < 3d))) { _ = J.M(self, N.hurt, ref S[3275], 2d, J.M(J.M(self, N.hitSphere, ref S[3276]), N.clone, ref S[3277]));
}
return default(Val);
}
public static Val Sporeking_50_solidHit(Val self, Val pos_544) { return (J.T(out Val t166, J.Get(self, N.awake, ref S[3278])) ? (Val)((J.N(J.M(pos_544, N.distanceTo, ref S[3281], J.M(self, N.hitSphere, ref S[3282]))) < 2d)) : t166);
}
public static Val Sporeking_50_targets(Val self, Val consider_545, Val wantFire_546) { if ((J.T(J.Get(self, N.awake, ref S[3283])) && (J.T(wantFire_546) || J.T(J.Get(self, N.open, ref S[3284]))))) { _ = J.C(consider_545, J.M(J.M(self, N.hitSphere, ref S[3285]), N.clone, ref S[3286]), 0.5d);
}
return default(Val);
}
public static Val Maw_51_ctor(Val self, Val G_547) { _ = Guardian_35_ctor(self, G_547, "bub", "the Brine Maw", "bub", 6d, 3d);
_ = J.Set(self, N.heartKey, ref S[3287], "heart20");
_ = J.Set(self, N.intro, ref S[3288], "It breathes in the sea");
_ = J.Set(self, N.hint, ref S[3289], "Its shell turns every blow. Feed it a bubble when it gapes.");
_ = J.Set(self, N.home, ref S[3290], M_world.P_148((Val)("bub"), 16d, (-12d), 0d));
_ = J.M(J.Get(self, N.pos, ref S[3291]), N.copy, ref S[3292], J.Get(self, N.home, ref S[3293]));
_ = J.Set(self, N.phase, ref S[3294], "shut");
_ = J.Set(self, N.phT, ref S[3295], 4d);
_ = J.Set(self, N.shotT, ref S[3296], 1.5d);
_ = J.Set(self, N.choke, ref S[3297], 0d);
_ = J.Set(self, N.gape, ref S[3298], 0d);
_ = J.Set(self, N.wells, ref S[3299], Val.Null);
Val g_548 = J.Get(self, N.obj, ref S[3300]);
{ Val q_549 = J.M(M_beasts.BEASTS_24, N.maw, ref S[3301], g_548, M_beasts.skin_7(default(Val)));
_ = J.Set(self, N.lower, ref S[3303], J.Get(q_549, N.lower, ref S[3302]));
_ = J.Set(self, N.lid, ref S[3305], J.Get(q_549, N.lid, ref S[3304]));
}
_ = J.Set(self, N.pearlM, ref S[3306], (Val)new Three.MeshLambertMaterial(J.O(L10, 16051960d, 4864602d)));
_ = J.Set(self, N.pearl, ref S[3308], (Val)new Three.Mesh((Val)new Three.SphereGeometry(0.9d, 16d, 12d), J.Get(self, N.pearlM, ref S[3307])));
_ = J.M(J.Get(J.Get(self, N.pearl, ref S[3309]), N.position, ref S[3310]), N.set, ref S[3311], 0d, 1.6d, 0.2d);
_ = J.M(g_548, N.add, ref S[3312], J.Get(self, N.pearl, ref S[3313]));
_ = J.Set(self, N.glow, ref S[3314], M_fx.glowSprite_24((Val)(10152191d), 0.01d, 0.6d));
_ = J.M(J.Get(J.Get(self, N.glow, ref S[3315]), N.position, ref S[3316]), N.set, ref S[3317], 0d, 2d, 1.5d);
_ = J.M(g_548, N.add, ref S[3318], J.Get(self, N.glow, ref S[3319]));
_ = J.M(self, N.sleepPose, ref S[3320]);
return default(Val);
}
public static Val Maw_51_setup(Val self) { Val B_550 = default(Val);
Val h_551 = default(Val);
if ((J.T(J.Get(self, N.wells, ref S[3321])) || !J.T(J.Get(J.Get(self, N.G, ref S[3322]), N.bub, ref S[3323])))) { return default(Val);
}
B_550 = J.Get(J.Get(self, N.G, ref S[3324]), N.bub, ref S[3325]);
h_551 = J.Get(self, N.home, ref S[3326]);
_ = J.Set(self, N.wells, ref S[3335], J.M(J.A(J.A((-7d), 7d), J.A(7d, 7d)), N.map, ref S[3327], J.F1((_171, p171_0) => { Val dx_552 = J.At(p171_0, 0d);
Val dz_553 = J.At(p171_0, 1d);
Val p_554 = J.M(J.M(h_551, N.clone, ref S[3328]), N.add, ref S[3329], (Val)new Three.Vector3(dx_552, 0d, dz_553));
_ = J.Set(p_554, N.y, ref S[3333], M_world.groundAt_145(J.Xn(p_554, ref S[3330]), J.Zn(p_554, ref S[3331]), (J.Yn(p_554, ref S[3332]) + 6d)));
return J.M(B_550, N.addWell, ref S[3334], p_554, 2.6d);
})));
return default(Val);
}
public static Val Maw_51_sleepPose(Val self) { _ = J.M(self, N.setup, ref S[3336]);
_ = J.M(J.Get(self, N.pos, ref S[3337]), N.copy, ref S[3338], J.Get(self, N.home, ref S[3339]));
_ = J.Set(J.Get(self, N.pos, ref S[3347]), N.y, ref S[3348], M_world.groundAt_145(J.Xn(J.Get(self, N.home, ref S[3341]), ref S[3342]), J.Zn(J.Get(self, N.home, ref S[3343]), ref S[3344]), (J.Yn(J.Get(self, N.home, ref S[3345]), ref S[3346]) + 5d)));
_ = J.Set(self, N.phase, ref S[3349], "shut");
_ = J.Set(self, N.phT, ref S[3350], 4d);
_ = J.Set(self, N.choke, ref S[3351], 0d);
_ = J.M(J.Get(J.Get(self, N.obj, ref S[3352]), N.position, ref S[3353]), N.copy, ref S[3354], J.Get(self, N.pos, ref S[3355]));
_ = J.Set(J.Get(self, N.obj, ref S[3358]), N.visible, ref S[3359], !J.T(J.Get(self, N.dead, ref S[3357])));
_ = J.Set(J.Get(J.Get(self, N.lid, ref S[3362]), N.rotation, ref S[3363]), N.x, ref S[3364], 0d);
return default(Val);
}
public static Val Maw_51_get_open(Val self) { return (Val)((J.Gn(self, N.choke, ref S[3366]) > 0d));
}
public static Val Maw_51_close(Val self) { _ = J.Set(self, N.choke, ref S[3368], Lib.Min(J.Gn(self, N.choke, ref S[3367]), 0.4d));
return default(Val);
}
public static Val Maw_51_mouth(Val self) { return J.M(v3b_31, N.set, ref S[3369], (J.Xn(J.Get(self, N.pos, ref S[3370]), ref S[3371]) + (Lib.Sin(J.Yn(J.Get(J.Get(self, N.obj, ref S[3372]), N.rotation, ref S[3373]), ref S[3374])) * 2.4d)), (J.Yn(J.Get(self, N.pos, ref S[3375]), ref S[3376]) + 1.8d), (J.Zn(J.Get(self, N.pos, ref S[3377]), ref S[3378]) + (Lib.Cos(J.Yn(J.Get(J.Get(self, N.obj, ref S[3379]), N.rotation, ref S[3380]), ref S[3381])) * 2.4d)));
}
public static Val Maw_51_hitSphere(Val self) { return J.M(v3b_31, N.set, ref S[3382], J.X(J.Get(self, N.pos, ref S[3383]), ref S[3384]), (J.Yn(J.Get(self, N.pos, ref S[3385]), ref S[3386]) + 1.8d), J.Z(J.Get(self, N.pos, ref S[3387]), ref S[3388]));
}
public static Val Maw_51_update(Val self, Val dt_555) { if (!J.T(J.M(self, N.tick, ref S[3389], dt_555))) { return default(Val);
}
Val G_556 = J.Get(self, N.G, ref S[3390]);
Val pl_557 = J.Get(G_556, N.player, ref S[3391]);
Val p_558 = J.Get(self, N.pos, ref S[3392]);
Val B_559 = J.Get(G_556, N.bub, ref S[3393]);
if ((J.Gn(self, N.choke, ref S[3395]) > 0d)) { _ = J.Set(self, N.choke, ref S[3397], (J.Gn(self, N.choke, ref S[3396]) - J.N(dt_555)));
if ((J.Gn(self, N.choke, ref S[3399]) <= 0d)) { _ = J.Set(self, N.phase, ref S[3400], "shut");
_ = J.Set(self, N.phT, ref S[3401], 4.5d);
_ = J.Set(self, N.took, ref S[3402], 0d);
_ = J.M(self, N.ringOut, ref S[3403], p_558, 10152191d, 9d);
}
} else if ((J.Set(self, N.phT, ref S[3407], (J.Gn(self, N.phT, ref S[3406]) - J.N(dt_555))) <= 0d)) { if (J.Eq(J.Get(self, N.phase, ref S[3408]), (Val)("shut"))) { _ = J.Set(self, N.phase, ref S[3409], "gape");
_ = J.Set(self, N.phT, ref S[3410], 4d);
_ = M_audio.sfx_20((Val)("gust"), default(Val));
_ = J.M(G_556, N.hintOnce, ref S[3411], "maw-gape", "It gapes and breathes in. Feed it a bubble!", 6d);
} else { _ = J.Set(self, N.phase, ref S[3412], "shut");
_ = J.Set(self, N.phT, ref S[3413], 5d);
}
}

if ((J.Gn(self, N.choke, ref S[3415]) <= 0d)) { _ = J.Set(J.Get(J.Get(self, N.obj, ref S[3424]), N.rotation, ref S[3425]), N.y, ref S[3426], Lib.Atan2((J.Xn(J.Get(pl_557, N.pos, ref S[3418]), ref S[3419]) - J.Xn(p_558, ref S[3420])), (J.Zn(J.Get(pl_557, N.pos, ref S[3421]), ref S[3422]) - J.Zn(p_558, ref S[3423]))));
}
if (((J.Eq(J.Get(self, N.phase, ref S[3427]), (Val)("shut")) && (J.Gn(self, N.choke, ref S[3429]) <= 0d)) && (J.Set(self, N.shotT, ref S[3433], (J.Gn(self, N.shotT, ref S[3432]) - J.N(dt_555))) <= 0d))) { _ = J.Set(self, N.shotT, ref S[3434], 1.7d);
_ = J.M(self, N.shoot, ref S[3435], J.M(J.M(self, N.mouth, ref S[3436]), N.clone, ref S[3437]), J.M(v3_30, N.set, ref S[3438], J.X(J.Get(pl_557, N.pos, ref S[3439]), ref S[3440]), (J.Yn(J.Get(pl_557, N.pos, ref S[3441]), ref S[3442]) + 1d), J.Z(J.Get(pl_557, N.pos, ref S[3443]), ref S[3444])), 9d, 10152191d);
}
if ((J.Eq(J.Get(self, N.phase, ref S[3445]), (Val)("gape")) && (J.Gn(self, N.choke, ref S[3447]) <= 0d))) { Val m_560 = J.M(self, N.mouth, ref S[3448]);
{ Arr t171 = J.It((J.T(out Val t172, (J.NN(out Val t173, B_559) ? J.Get(t173, N.bubbles, ref S[3449]) : default(Val))) ? t172 : J.A())); for (int it171 = 0; it171 < t171.n; it171++) { Val b_564 = t171.a[it171];
{ double dx_565 = (J.Xn(m_560, ref S[3450]) - J.Xn(J.Get(b_564, N.pos, ref S[3451]), ref S[3452]));
double dz_566 = (J.Zn(m_560, ref S[3453]) - J.Zn(J.Get(b_564, N.pos, ref S[3454]), ref S[3455]));
double d_567 = Lib.Hypot(dx_565, dz_566);
if ((d_567 < 16d)) { _ = J.Set(J.Tmp(out Val t174, J.Get(b_564, N.vel, ref S[3456])), N.x, ref S[3458], (J.Xn(t174, ref S[3457]) + (((dx_565 / Lib.Max(d_567, 0.1d)) * 9d) * J.N(dt_555))));
_ = J.Set(J.Tmp(out Val t175, J.Get(b_564, N.vel, ref S[3459])), N.z, ref S[3461], (J.Zn(t175, ref S[3460]) + (((dz_566 / Lib.Max(d_567, 0.1d)) * 9d) * J.N(dt_555))));
}
if (((d_567 < 2.6d) && (Math.Abs((J.Yn(J.Get(b_564, N.pos, ref S[3465]), ref S[3466]) - J.Yn(m_560, ref S[3467]))) < 4d))) { _ = J.M(B_559, N.pop, ref S[3468], b_564, true);
_ = J.Set(self, N.choke, ref S[3469], 6d);
_ = J.Set(self, N.took, ref S[3470], 0d);
_ = M_audio.sfx_20((Val)("clang"), default(Val));
_ = J.M(G_556, N.shake, ref S[3471], 0.4d);
_ = M_fx.burst_22(m_560, J.O(L0, 40d, 13169919d, 6d, 0.6d, 0.5d));
_ = J.M(J.Get(G_556, N.ui, ref S[3472]), N.banner, ref S[3473], "it chokes", "Now!", "Strike the pearl");
break;
}
} } }
double dx_561 = (J.Xn(m_560, ref S[3474]) - J.Xn(J.Get(pl_557, N.pos, ref S[3475]), ref S[3476]));
double dz_562 = (J.Zn(m_560, ref S[3477]) - J.Zn(J.Get(pl_557, N.pos, ref S[3478]), ref S[3479]));
double d_563 = Lib.Hypot(dx_561, dz_562);
if ((((d_563 < 11d) && (d_563 > 1d)) && J.T(J.Get(pl_557, N.grounded, ref S[3480])))) { _ = J.Set(J.Tmp(out Val t176, J.Get(pl_557, N.pos, ref S[3481])), N.x, ref S[3483], (J.Xn(t176, ref S[3482]) + (((dx_561 / d_563) * 2.2d) * J.N(dt_555))));
_ = J.Set(J.Tmp(out Val t177, J.Get(pl_557, N.pos, ref S[3484])), N.z, ref S[3486], (J.Zn(t177, ref S[3485]) + (((dz_562 / d_563) * 2.2d) * J.N(dt_555))));
}
if ((Lib.Random() < (J.N(dt_555) * 30d))) { _ = M_fx.spawn_19(J.M(v3_30, N.set, ref S[3487], (J.Xn(m_560, ref S[3488]) + ((Lib.Random() - 0.5d) * 12d)), (J.Yn(m_560, ref S[3489]) + (Lib.Random() * 3d)), (J.Zn(m_560, ref S[3490]) + ((Lib.Random() - 0.5d) * 12d))), J.O(L5, ((J.Xn(m_560, ref S[3491]) - J.Xn(v3_30, ref S[3492])) * 0.6d), 0d, ((J.Zn(m_560, ref S[3493]) - J.Zn(v3_30, ref S[3494])) * 0.6d)), J.O(L6, 13169919d, 0.5d, 0.25d));
}
}
_ = J.Set(self, N.gape, ref S[3500], (J.Gn(self, N.gape, ref S[3495]) + ((((J.Gn(self, N.choke, ref S[3497]) > 0d) ? 1.1d : (J.Eq(J.Get(self, N.phase, ref S[3498]), (Val)("gape")) ? 0.55d : 0d)) - J.Gn(self, N.gape, ref S[3499])) * Lib.Min(1d, (J.N(dt_555) * 5d)))));
_ = J.Set(J.Get(J.Get(self, N.lid, ref S[3504]), N.rotation, ref S[3505]), N.x, ref S[3506], (-J.Gn(self, N.gape, ref S[3503])));
_ = J.M(J.Get(J.Get(self, N.pearlM, ref S[3507]), N.emissive, ref S[3508]), N.setHex, ref S[3509], ((J.Gn(self, N.hitT, ref S[3511]) > 0d) ? 16765562d : ((J.Gn(self, N.choke, ref S[3513]) > 0d) ? 9075354d : 2763322d)));
_ = J.M(J.Get(J.Get(self, N.glow, ref S[3514]), N.scale, ref S[3515]), N.setScalar, ref S[3516], ((J.Gn(self, N.choke, ref S[3518]) > 0d) ? 5d : 0.01d));
_ = J.M(self, N.touch, ref S[3519], 3d, 3d);
return default(Val);
}
public static Val Maw_51_fireAt(Val self, Val pos_568, Val r_569) { if ((!J.T(J.Get(self, N.awake, ref S[3520])) || (J.N(J.M(pos_568, N.distanceTo, ref S[3523], J.M(self, N.hitSphere, ref S[3524]))) > J.N(J.Add((Val)(3.4d), r_569))))) { return (Val)(false);
}
if (J.T(J.Get(self, N.open, ref S[3525]))) { _ = J.M(self, N.hurt, ref S[3526], 1d, pos_568);
} else { _ = J.M(self, N.clang, ref S[3527], pos_568);
}
return (Val)(true);
}
public static Val Maw_51_waterAt(Val self, Val pos_570, Val r_571) { if ((!J.T(J.Get(self, N.awake, ref S[3528])) || (J.N(J.M(pos_570, N.distanceTo, ref S[3531], J.M(self, N.hitSphere, ref S[3532]))) > J.N(J.Add((Val)(3.4d), r_571))))) { return (Val)(false);
}
if (J.T(J.Get(self, N.open, ref S[3533]))) { _ = J.M(self, N.hurt, ref S[3534], 1d, pos_570);
} else { _ = J.M(self, N.clang, ref S[3535], pos_570);
}
return (Val)(true);
}
public static Val Maw_51_gust(Val self, Val pl_572, Val f_573) { if ((!J.T(J.Get(self, N.awake, ref S[3536])) || !J.T(J.Get(self, N.open, ref S[3537])))) { return default(Val);
}
double dx_574 = (J.Xn(J.Get(self, N.pos, ref S[3538]), ref S[3539]) - J.Xn(J.Get(pl_572, N.pos, ref S[3540]), ref S[3541]));
double dz_575 = (J.Zn(J.Get(self, N.pos, ref S[3542]), ref S[3543]) - J.Zn(J.Get(pl_572, N.pos, ref S[3544]), ref S[3545]));
double d_576 = (J.T(out double t179, Lib.Hypot(dx_574, dz_575)) ? t179 : 1d);
if (((d_576 < 11d) && ((((dx_574 * J.Xn(f_573, ref S[3548])) + (dz_575 * J.Zn(f_573, ref S[3549]))) / d_576) > 0.6d))) { _ = J.M(self, N.hurt, ref S[3550], 1d, J.M(J.M(self, N.hitSphere, ref S[3551]), N.clone, ref S[3552]));
}
return default(Val);
}
public static Val Maw_51_pound(Val self, Val p_577) { if (((J.T(J.Get(self, N.awake, ref S[3553])) && J.T(J.Get(self, N.open, ref S[3554]))) && (Lib.Hypot((J.Xn(p_577, ref S[3561]) - J.Xn(J.Get(self, N.pos, ref S[3562]), ref S[3563])), (J.Zn(p_577, ref S[3564]) - J.Zn(J.Get(self, N.pos, ref S[3565]), ref S[3566]))) < 3.6d))) { _ = J.M(self, N.hurt, ref S[3567], 2d, J.M(J.M(self, N.hitSphere, ref S[3568]), N.clone, ref S[3569]));
}
return default(Val);
}
public static Val Maw_51_solidHit(Val self, Val pos_578) { return (J.T(out Val t180, J.Get(self, N.awake, ref S[3570])) ? (Val)((J.N(J.M(pos_578, N.distanceTo, ref S[3573], J.M(self, N.hitSphere, ref S[3574]))) < 2.6d)) : t180);
}
public static Val Maw_51_targets(Val self, Val consider_579, Val wantFire_580, Val wantWater_581) { if ((J.T(J.Get(self, N.awake, ref S[3575])) && J.T(J.Get(self, N.open, ref S[3576])))) { _ = J.C(consider_579, J.M(J.M(self, N.hitSphere, ref S[3577]), N.clone, ref S[3578]), 0.5d);
}
return default(Val);
}
public static Val Toad_52_ctor(Val self, Val G_582) { _ = Guardian_35_ctor(self, G_582, "tee", "the Anvil Toad", "tee", 6d, 3d);
_ = J.Set(self, N.heartKey, ref S[3579], "heart21");
_ = J.Set(self, N.intro, ref S[3580], "It weighs as much as two stones");
_ = J.Set(self, N.hint, ref S[3581], "Its hide turns every blow. Weigh down the pan it sits on: when it leaps, the scale cannot tip, and it falls.");
_ = J.Set(self, N.home, ref S[3582], M_world.P_148((Val)("tee"), 16d, (-12d), 0d));
_ = J.M(J.Get(self, N.pos, ref S[3583]), N.copy, ref S[3584], J.Get(self, N.home, ref S[3585]));
_ = J.Set(self, N.sc, ref S[3586], Val.Null);
_ = J.Set(self, N.k, ref S[3587], 0d);
_ = J.Set(self, N.phase, ref S[3588], "sit");
_ = J.Set(self, N.phT, ref S[3589], 3.5d);
_ = J.Set(self, N.shotT, ref S[3590], 1.8d);
_ = J.Set(self, N.lie, ref S[3591], 0d);
_ = J.Set(self, N.flip, ref S[3592], 0d);
_ = J.Set(self, N.bellyM, ref S[3593], (Val)new Three.MeshLambertMaterial(J.O(L10, 14207120d, 0d)));
Val g_583 = J.Set(self, N.body, ref S[3594], (Val)new Three.Group());
_ = J.M(J.Get(self, N.obj, ref S[3595]), N.add, ref S[3596], g_583);
_ = J.M(M_beasts.BEASTS_24, N.toad, ref S[3597], g_583, J.Get(self, N.bellyM, ref S[3598]));
_ = J.Set(self, N.glow, ref S[3599], M_fx.glowSprite_24((Val)(15253600d), 0.01d, 0.6d));
_ = J.M(J.Get(J.Get(self, N.glow, ref S[3600]), N.position, ref S[3601]), N.set, ref S[3602], 0d, 0.6d, 0d);
_ = J.M(J.Get(self, N.obj, ref S[3603]), N.add, ref S[3604], J.Get(self, N.glow, ref S[3605]));
_ = J.M(self, N.sleepPose, ref S[3606]);
return default(Val);
}
public static Val Toad_52_setup(Val self) { if ((J.T(J.Get(self, N.sc, ref S[3607])) || !J.T(J.Get(J.Get(self, N.G, ref S[3608]), N.tee, ref S[3609])))) { return default(Val);
}
Val T_584 = J.Get(J.Get(self, N.G, ref S[3610]), N.tee, ref S[3611]);
_ = J.Set(self, N.sc, ref S[3615], J.M(T_584, N.addScale, ref S[3612], J.M(T_584, N.pivotOver, ref S[3613], J.Get(self, N.home, ref S[3614])), (Val)new Three.Vector3(1d, 0d, 0d), (Val)J.O0()));
return default(Val);
}
public static Val Toad_52_panPos(Val self, Val k_585) { return J.Get(J.Get(J.GetK(J.Get(J.Get(self, N.sc, ref S[3616]), N.pans, ref S[3617]), k_585), N.g, ref S[3618]), N.position, ref S[3619]);
}
public static Val Toad_52_sleepPose(Val self) { _ = J.M(self, N.setup, ref S[3620]);
if (!J.T(J.Get(self, N.sc, ref S[3621]))) { return default(Val);
}
Val sc_586 = J.Get(self, N.sc, ref S[3622]);
_ = J.Set(self, N.k, ref S[3623], 0d);
_ = J.Set(self, N.phase, ref S[3624], "sit");
_ = J.Set(self, N.phT, ref S[3625], 3.5d);
_ = J.Set(self, N.lie, ref S[3626], 0d);
_ = J.Set(self, N.flip, ref S[3627], 0d);
_ = J.SetK(J.Get(sc_586, N.extra, ref S[3630]), 0d, (J.T(J.Get(self, N.dead, ref S[3629])) ? 0d : 4d));
_ = J.SetK(J.Get(sc_586, N.extra, ref S[3632]), 1d, 0d);
_ = J.M(J.Get(self, N.pos, ref S[3633]), N.copy, ref S[3634], J.M(J.Get(J.Get(self, N.G, ref S[3635]), N.tee, ref S[3636]), N.panPosAt, ref S[3637], sc_586, 0d));
_ = J.M(J.Get(J.Get(self, N.obj, ref S[3638]), N.position, ref S[3639]), N.copy, ref S[3640], J.Get(self, N.pos, ref S[3641]));
_ = J.Set(J.Get(self, N.obj, ref S[3644]), N.visible, ref S[3645], !J.T(J.Get(self, N.dead, ref S[3643])));
_ = J.Set(J.Get(J.Get(self, N.body, ref S[3648]), N.rotation, ref S[3649]), N.z, ref S[3650], 0d);
return default(Val);
}
public static Val Toad_52_get_open(Val self) { return (Val)(J.Eq(J.Get(self, N.phase, ref S[3651]), (Val)("lie")));
}
public static Val Toad_52_close(Val self) { _ = J.Set(self, N.lie, ref S[3653], Lib.Min(J.Gn(self, N.lie, ref S[3652]), 0.4d));
return default(Val);
}
public static Val Toad_52_hitSphere(Val self) { return J.M(v3b_31, N.set, ref S[3654], J.X(J.Get(self, N.pos, ref S[3655]), ref S[3656]), (J.Yn(J.Get(self, N.pos, ref S[3657]), ref S[3658]) + 1.2d), J.Z(J.Get(self, N.pos, ref S[3659]), ref S[3660]));
}
public static Val Toad_52_defeat(Val self) { if (J.T(J.Get(self, N.sc, ref S[3661]))) { _ = J.Set(J.Get(self, N.sc, ref S[3663]), N.extra, ref S[3664], J.A(0d, 0d));
}
_ = Guardian_35_defeat(self);
return default(Val);
}
public static Val Toad_52_update(Val self, Val dt_587) { _ = J.M(self, N.setup, ref S[3665]);
if ((!J.T(J.M(self, N.tick, ref S[3666], dt_587)) || !J.T(J.Get(self, N.sc, ref S[3667])))) { return default(Val);
}
Val G_588 = J.Get(self, N.G, ref S[3668]);
Val pl_589 = J.Get(G_588, N.player, ref S[3669]);
Val sc_590 = J.Get(self, N.sc, ref S[3670]);
Val T_591 = J.Get(G_588, N.tee, ref S[3671]);
Val p_592 = J.Get(self, N.pos, ref S[3672]);
if (J.Eq(J.Get(self, N.phase, ref S[3673]), (Val)("sit"))) { _ = J.M(p_592, N.copy, ref S[3674], J.M(self, N.panPos, ref S[3675], J.Get(self, N.k, ref S[3676])));
_ = J.SetK(J.Get(sc_590, N.extra, ref S[3679]), J.Get(self, N.k, ref S[3678]), 4d);
_ = J.SetK(J.Get(sc_590, N.extra, ref S[3682]), (1d - J.N(J.Get(self, N.k, ref S[3681]))), 0d);
_ = J.Set(J.Get(J.Get(self, N.obj, ref S[3691]), N.rotation, ref S[3692]), N.y, ref S[3693], Lib.Atan2((J.Xn(J.Get(pl_589, N.pos, ref S[3685]), ref S[3686]) - J.Xn(p_592, ref S[3687])), (J.Zn(J.Get(pl_589, N.pos, ref S[3688]), ref S[3689]) - J.Zn(p_592, ref S[3690]))));
if ((J.Set(self, N.shotT, ref S[3697], (J.Gn(self, N.shotT, ref S[3696]) - J.N(dt_587))) <= 0d)) { _ = J.Set(self, N.shotT, ref S[3698], 1.8d);
_ = J.M(self, N.shoot, ref S[3699], J.M(v3_30, N.set, ref S[3700], J.X(p_592, ref S[3701]), (J.Yn(p_592, ref S[3702]) + 1.8d), J.Z(p_592, ref S[3703])), J.M(J.M(v3b_31, N.set, ref S[3704], J.X(J.Get(pl_589, N.pos, ref S[3705]), ref S[3706]), (J.Yn(J.Get(pl_589, N.pos, ref S[3707]), ref S[3708]) + 1d), J.Z(J.Get(pl_589, N.pos, ref S[3709]), ref S[3710])), N.clone, ref S[3711]), 11d, 15253600d, 0.35d);
}
if ((J.Set(self, N.phT, ref S[3715], (J.Gn(self, N.phT, ref S[3714]) - J.N(dt_587))) <= 0d)) { _ = J.Set(self, N.phase, ref S[3716], "leap");
_ = J.Set(self, N.phT, ref S[3717], 0d);
_ = J.Set(self, N.from, ref S[3719], J.M(p_592, N.clone, ref S[3718]));
_ = J.SetK(J.Get(sc_590, N.extra, ref S[3722]), J.Get(self, N.k, ref S[3721]), 0d);
_ = J.Set(self, N.k, ref S[3724], (1d - J.N(J.Get(self, N.k, ref S[3723]))));
_ = M_audio.sfx_20((Val)("jump"), default(Val));
}
} else if (J.Eq(J.Get(self, N.phase, ref S[3725]), (Val)("leap"))) { double u_593 = Lib.Min(1d, J.Set(self, N.phT, ref S[3727], (J.Gn(self, N.phT, ref S[3726]) + (J.N(dt_587) / 0.9d))));
Val to_594 = J.M(self, N.panPos, ref S[3728], J.Get(self, N.k, ref S[3729]));
_ = J.M(p_592, N.lerpVectors, ref S[3730], J.Get(self, N.from, ref S[3731]), to_594, u_593);
_ = J.Set(p_592, N.y, ref S[3733], (J.Yn(p_592, ref S[3732]) + (Lib.Sin((u_593 * Math.PI)) * 6d)));
if ((u_593 >= 1d)) { Val other_595 = J.M(T_591, N.weight, ref S[3734], sc_590, (1d - J.N(J.Get(self, N.k, ref S[3735]))));
Val here_596 = J.Add(J.M(T_591, N.weight, ref S[3736], sc_590, J.Get(self, N.k, ref S[3737])), (Val)(4d));
if (((J.N(other_595) - J.N(here_596)) >= 0.5d)) { _ = J.Set(self, N.phase, ref S[3738], "fall");
_ = J.Set(self, N.phT, ref S[3739], 0d);
_ = J.Set(self, N.from, ref S[3741], J.M(p_592, N.clone, ref S[3740]));
Val f_597 = J.M(J.M(J.Get(sc_590, N.pivot, ref S[3742]), N.clone, ref S[3743]), N.addScaledVector, ref S[3744], J.Get(sc_590, N.side, ref S[3745]), 4.5d);
_ = J.Set(f_597, N.y, ref S[3749], M_world.groundAt_145(J.Xn(f_597, ref S[3746]), J.Zn(f_597, ref S[3747]), J.Yn(f_597, ref S[3748])));
_ = J.Set(self, N.fallTo, ref S[3750], f_597);
_ = M_audio.sfx_20((Val)("clang"), default(Val));
_ = J.M(G_588, N.shake, ref S[3751], 0.3d);
_ = J.M(J.Get(G_588, N.ui, ref S[3752]), N.banner, ref S[3753], "the scale holds", "It bounces off!", "Strike while it is on its back");
} else { _ = J.SetK(J.Get(sc_590, N.extra, ref S[3756]), J.Get(self, N.k, ref S[3755]), 4d);
_ = J.Set(sc_590, N.snapT, ref S[3757], 0.4d);
_ = J.Set(self, N.phase, ref S[3758], "sit");
_ = J.Set(self, N.phT, ref S[3759], 3.5d);
_ = M_audio.sfx_20((Val)("clang"), default(Val));
_ = J.M(G_588, N.shake, ref S[3760], 0.4d);
_ = M_input.rumble_8(0.5d, 0.5d, 200d);
_ = J.M(self, N.ringOut, ref S[3761], J.M(J.M(v3_30, N.set, ref S[3762], J.X(J.Get(sc_590, N.pivot, ref S[3763]), ref S[3764]), M_world.groundAt_145(J.Xn(J.Get(sc_590, N.pivot, ref S[3765]), ref S[3766]), J.Zn(J.Get(sc_590, N.pivot, ref S[3767]), ref S[3768]), J.Yn(J.Get(sc_590, N.pivot, ref S[3769]), ref S[3770])), J.Z(J.Get(sc_590, N.pivot, ref S[3771]), ref S[3772])), N.clone, ref S[3773]), 15253600d, 9d);
if (J.Eq(J.Get(pl_589, N.standingOn, ref S[3774]), J.Get(J.At(J.Get(sc_590, N.pans, ref S[3775]), (1d - J.N(J.Get(self, N.k, ref S[3776])))), N.plat, ref S[3777]))) { _ = J.M(T_591, N.fling, ref S[3778], sc_590, 1d);
}
_ = J.M(G_588, N.hintOnce, ref S[3779], "toad-slam", "Its leap sinks the pan it lands on. Weigh down the pan it sits on first.", 8d);
}
}
} else if (J.Eq(J.Get(self, N.phase, ref S[3780]), (Val)("fall"))) { double u_598 = Lib.Min(1d, J.Set(self, N.phT, ref S[3782], (J.Gn(self, N.phT, ref S[3781]) + (J.N(dt_587) / 0.7d))));
_ = J.M(p_592, N.lerpVectors, ref S[3783], J.Get(self, N.from, ref S[3784]), J.Get(self, N.fallTo, ref S[3785]), u_598);
_ = J.Set(p_592, N.y, ref S[3787], (J.Yn(p_592, ref S[3786]) + (Lib.Sin((u_598 * Math.PI)) * 3d)));
_ = J.Set(self, N.flip, ref S[3788], u_598);
if ((u_598 >= 1d)) { _ = J.Set(self, N.phase, ref S[3789], "lie");
_ = J.Set(self, N.lie, ref S[3790], 5d);
_ = J.Set(self, N.took, ref S[3791], 0d);
_ = J.M(G_588, N.shake, ref S[3792], 0.5d);
_ = J.M(self, N.ringOut, ref S[3793], J.M(p_592, N.clone, ref S[3794]), 15253600d, 8d);
}
} else if (J.Eq(J.Get(self, N.phase, ref S[3795]), (Val)("lie"))) { _ = J.Set(self, N.flip, ref S[3796], 1d);
if ((J.Set(self, N.lie, ref S[3800], (J.Gn(self, N.lie, ref S[3799]) - J.N(dt_587))) <= 0d)) { _ = J.Set(sc_590, N.water, ref S[3801], J.A(0d, 0d));
_ = J.Set(sc_590, N.stone, ref S[3802], J.A(0d, 0d));
{ Arr t191 = J.It(J.Get(sc_590, N.pans, ref S[3803])); for (int it191 = 0; it191 < t191.n; it191++) { Val pn_599 = t191.a[it191];
{ _ = M_fx.burst_22(J.M(J.M(J.Get(J.Get(pn_599, N.g, ref S[3804]), N.position, ref S[3805]), N.clone, ref S[3806]), N.setY, ref S[3807], (J.Yn(J.Get(J.Get(pn_599, N.g, ref S[3808]), N.position, ref S[3809]), ref S[3810]) + 0.6d)), J.O(L0, 24d, 13154448d, 5d, 0.5d, 0.4d));
} } }
_ = M_audio.sfx_20((Val)("clang"), default(Val));
_ = J.Set(self, N.phase, ref S[3811], "leap");
_ = J.Set(self, N.phT, ref S[3812], 0d);
_ = J.Set(self, N.from, ref S[3814], J.M(p_592, N.clone, ref S[3813]));
_ = J.Set(self, N.k, ref S[3817], ((J.N(J.Get(sc_590, N.s, ref S[3816])) > 0d) ? 0d : 1d));
_ = J.Set(self, N.flip, ref S[3818], 0d);
}
}



_ = J.Set(J.Tmp(out Val t192, J.Get(J.Get(self, N.body, ref S[3819]), N.rotation, ref S[3820])), N.z, ref S[3827], (J.Zn(t192, ref S[3821]) + ((((J.Gn(self, N.flip, ref S[3823]) > 0.5d) ? Math.PI : 0d) - J.Zn(J.Get(J.Get(self, N.body, ref S[3824]), N.rotation, ref S[3825]), ref S[3826])) * Lib.Min(1d, (J.N(dt_587) * 8d)))));
_ = J.Set(J.Get(J.Get(self, N.body, ref S[3832]), N.position, ref S[3833]), N.y, ref S[3834], ((J.Gn(self, N.flip, ref S[3831]) > 0.5d) ? 2.4d : 0d));
_ = J.M(J.Get(J.Get(self, N.bellyM, ref S[3835]), N.emissive, ref S[3836]), N.setHex, ref S[3837], ((J.Gn(self, N.hitT, ref S[3839]) > 0d) ? 16765562d : (J.T(J.Get(self, N.open, ref S[3840])) ? 5917216d : 0d)));
_ = J.M(J.Get(J.Get(self, N.glow, ref S[3841]), N.scale, ref S[3842]), N.setScalar, ref S[3843], (J.T(J.Get(self, N.open, ref S[3844])) ? 5d : 0.01d));
_ = J.M(J.Get(J.Get(self, N.obj, ref S[3845]), N.position, ref S[3846]), N.copy, ref S[3847], p_592);
if ((J.Eq(J.Get(self, N.phase, ref S[3848]), (Val)("lie")) || J.Eq(J.Get(self, N.phase, ref S[3849]), (Val)("sit")))) { _ = J.M(self, N.touch, ref S[3850], 2.2d, 2.6d);
}
return default(Val);
}
public static Val Toad_52_fireAt(Val self, Val pos_600, Val r_601) { if ((!J.T(J.Get(self, N.awake, ref S[3851])) || (J.N(J.M(pos_600, N.distanceTo, ref S[3854], J.M(self, N.hitSphere, ref S[3855]))) > J.N(J.Add((Val)(2.8d), r_601))))) { return (Val)(false);
}
if (J.T(J.Get(self, N.open, ref S[3856]))) { _ = J.M(self, N.hurt, ref S[3857], 1d, pos_600);
} else { _ = J.M(self, N.clang, ref S[3858], pos_600);
}
return (Val)(true);
}
public static Val Toad_52_waterAt(Val self, Val pos_602, Val r_603) { if ((!J.T(J.Get(self, N.awake, ref S[3859])) || (J.N(J.M(pos_602, N.distanceTo, ref S[3862], J.M(self, N.hitSphere, ref S[3863]))) > J.N(J.Add((Val)(2.8d), r_603))))) { return (Val)(false);
}
if (J.T(J.Get(self, N.open, ref S[3864]))) { _ = J.M(self, N.hurt, ref S[3865], 1d, pos_602);
} else { _ = J.M(self, N.clang, ref S[3866], pos_602);
}
return (Val)(true);
}
public static Val Toad_52_gust(Val self, Val pl_604, Val f_605) { if ((!J.T(J.Get(self, N.awake, ref S[3867])) || !J.T(J.Get(self, N.open, ref S[3868])))) { return default(Val);
}
double dx_606 = (J.Xn(J.Get(self, N.pos, ref S[3869]), ref S[3870]) - J.Xn(J.Get(pl_604, N.pos, ref S[3871]), ref S[3872]));
double dz_607 = (J.Zn(J.Get(self, N.pos, ref S[3873]), ref S[3874]) - J.Zn(J.Get(pl_604, N.pos, ref S[3875]), ref S[3876]));
double d_608 = (J.T(out double t194, Lib.Hypot(dx_606, dz_607)) ? t194 : 1d);
if (((d_608 < 11d) && ((((dx_606 * J.Xn(f_605, ref S[3879])) + (dz_607 * J.Zn(f_605, ref S[3880]))) / d_608) > 0.6d))) { _ = J.M(self, N.hurt, ref S[3881], 1d, J.M(J.M(self, N.hitSphere, ref S[3882]), N.clone, ref S[3883]));
}
return default(Val);
}
public static Val Toad_52_pound(Val self, Val p_609) { if (((J.T(J.Get(self, N.awake, ref S[3884])) && J.T(J.Get(self, N.open, ref S[3885]))) && (Lib.Hypot((J.Xn(p_609, ref S[3892]) - J.Xn(J.Get(self, N.pos, ref S[3893]), ref S[3894])), (J.Zn(p_609, ref S[3895]) - J.Zn(J.Get(self, N.pos, ref S[3896]), ref S[3897]))) < 3.6d))) { _ = J.M(self, N.hurt, ref S[3898], 2d, J.M(J.M(self, N.hitSphere, ref S[3899]), N.clone, ref S[3900]));
}
return default(Val);
}
public static Val Toad_52_solidHit(Val self, Val pos_610) { return (J.T(out Val t195, J.Get(self, N.awake, ref S[3901])) ? (Val)((J.N(J.M(pos_610, N.distanceTo, ref S[3904], J.M(self, N.hitSphere, ref S[3905]))) < 2d)) : t195);
}
public static Val Toad_52_targets(Val self, Val consider_611) { if ((J.T(J.Get(self, N.awake, ref S[3906])) && J.T(J.Get(self, N.open, ref S[3907])))) { _ = J.C(consider_611, J.M(J.M(self, N.hitSphere, ref S[3908]), N.clone, ref S[3909]), 0.5d);
}
return default(Val);
}
public static Val Rumbleback_53_ctor(Val self, Val G_612) { _ = Guardian_35_ctor(self, G_612, "roll", "the Rumbleback", "roll", 6d, 3d);
_ = J.Set(self, N.heartKey, ref S[3910], "heart22");
_ = J.Set(self, N.intro, ref S[3911], "It rolls like the boulders do");
_ = J.Set(self, N.hint, ref S[3912], "Its shell turns every blow. Stop it as it rolls: mud or a Terra pillar in its way, and it tumbles onto its back.");
_ = J.Set(self, N.home, ref S[3913], M_world.P_148((Val)("roll"), (-22d), 22d, 0d));
_ = J.M(J.Get(self, N.pos, ref S[3914]), N.copy, ref S[3915], J.Get(self, N.home, ref S[3916]));
_ = J.Set(self, N.phase, ref S[3917], "watch");
_ = J.Set(self, N.phT, ref S[3918], 2.5d);
_ = J.Set(self, N.shotT, ref S[3919], 1.6d);
_ = J.Set(self, N.vel, ref S[3920], (Val)new Three.Vector3());
_ = J.Set(self, N.flip, ref S[3921], 0d);
_ = J.Set(self, N.daze, ref S[3922], 0d);
_ = J.Set(self, N.bellyM, ref S[3923], (Val)new Three.MeshLambertMaterial(J.O(L10, 14203024d, 0d)));
Val w_613 = J.Set(self, N.walk, ref S[3924], (Val)new Three.Group());
Val b_614 = J.Set(self, N.ball, ref S[3925], (Val)new Three.Group());
_ = J.M(J.Get(self, N.obj, ref S[3926]), N.add, ref S[3927], w_613, b_614);
_ = J.Set(b_614, N.visible, ref S[3928], false);
_ = J.Set(J.Get(b_614, N.position, ref S[3930]), N.y, ref S[3931], 1.9d);
_ = J.M(M_beasts.BEASTS_24, N.rumbleback, ref S[3932], w_613, b_614, J.Get(self, N.bellyM, ref S[3933]));
_ = J.Set(self, N.glow, ref S[3934], M_fx.glowSprite_24((Val)(14196848d), 0.01d, 0.6d));
_ = J.M(J.Get(J.Get(self, N.glow, ref S[3935]), N.position, ref S[3936]), N.set, ref S[3937], 0d, 1d, 0d);
_ = J.M(J.Get(self, N.obj, ref S[3938]), N.add, ref S[3939], J.Get(self, N.glow, ref S[3940]));
_ = J.M(self, N.sleepPose, ref S[3941]);
return default(Val);
}
public static Val Rumbleback_53_sleepPose(Val self) { _ = J.M(J.Get(self, N.pos, ref S[3942]), N.copy, ref S[3943], J.Get(self, N.home, ref S[3944]));
_ = J.Set(self, N.phase, ref S[3945], "watch");
_ = J.Set(self, N.phT, ref S[3946], 2.5d);
_ = J.Set(self, N.flip, ref S[3947], 0d);
_ = J.Set(self, N.daze, ref S[3948], 0d);
_ = J.M(J.Get(self, N.vel, ref S[3949]), N.set, ref S[3950], 0d, 0d, 0d);
_ = J.Set(J.Get(self, N.walk, ref S[3952]), N.visible, ref S[3953], true);
_ = J.Set(J.Get(self, N.ball, ref S[3955]), N.visible, ref S[3956], false);
_ = J.Set(J.Get(J.Get(self, N.walk, ref S[3959]), N.rotation, ref S[3960]), N.z, ref S[3961], 0d);
_ = J.Set(J.Get(J.Get(self, N.walk, ref S[3964]), N.position, ref S[3965]), N.y, ref S[3966], 0d);
_ = J.M(J.Get(J.Get(self, N.obj, ref S[3967]), N.position, ref S[3968]), N.copy, ref S[3969], J.Get(self, N.pos, ref S[3970]));
_ = J.Set(J.Get(self, N.obj, ref S[3973]), N.visible, ref S[3974], !J.T(J.Get(self, N.dead, ref S[3972])));
return default(Val);
}
public static Val Rumbleback_53_get_open(Val self) { return (Val)(J.Eq(J.Get(self, N.phase, ref S[3975]), (Val)("dazed")));
}
public static Val Rumbleback_53_close(Val self) { _ = J.Set(self, N.daze, ref S[3977], Lib.Min(J.Gn(self, N.daze, ref S[3976]), 0.4d));
return default(Val);
}
public static Val Rumbleback_53_hitSphere(Val self) { return J.M(v3b_31, N.set, ref S[3978], J.X(J.Get(self, N.pos, ref S[3979]), ref S[3980]), (J.Yn(J.Get(self, N.pos, ref S[3981]), ref S[3982]) + 1.2d), J.Z(J.Get(self, N.pos, ref S[3983]), ref S[3984]));
}
public static Val Rumbleback_53_stopped(Val self, Val why_615) { Val G_616 = J.Get(self, N.G, ref S[3985]);
_ = J.Set(self, N.phase, ref S[3986], "dazed");
_ = J.Set(self, N.daze, ref S[3987], 5d);
_ = J.Set(self, N.took, ref S[3988], 0d);
_ = J.M(J.Get(self, N.vel, ref S[3989]), N.set, ref S[3990], 0d, 0d, 0d);
_ = J.Set(J.Get(self, N.ball, ref S[3992]), N.visible, ref S[3993], false);
_ = J.Set(J.Get(self, N.walk, ref S[3995]), N.visible, ref S[3996], true);
_ = M_audio.sfx_20((Val)("thud"), default(Val));
_ = M_audio.sfx_20((Val)("clang"), default(Val));
_ = J.M(G_616, N.shake, ref S[3997], 0.5d);
_ = M_input.rumble_8(0.7d, 0.6d, 250d);
_ = M_fx.burst_22(J.M(J.M(J.Get(self, N.pos, ref S[3998]), N.clone, ref S[3999]), N.setY, ref S[4000], (J.Yn(J.Get(self, N.pos, ref S[4001]), ref S[4002]) + 1d)), J.O(L1, 40d, (J.Eq(why_615, (Val)("mud")) ? 6965808d : 11985770d), 7d, 0.7d, 0.5d, 3d));
_ = J.M(J.Get(G_616, N.ui, ref S[4003]), N.banner, ref S[4004], (J.Eq(why_615, (Val)("mud")) ? "stuck in the mud" : "it hits the pillar"), "It tumbles over!", "Strike while it is on its back");
return default(Val);
}
public static Val Rumbleback_53_update(Val self, Val dt_617) { if (!J.T(J.M(self, N.tick, ref S[4005], dt_617))) { return default(Val);
}
Val G_618 = J.Get(self, N.G, ref S[4006]);
Val pl_619 = J.Get(G_618, N.player, ref S[4007]);
Val p_620 = J.Get(self, N.pos, ref S[4008]);
Val R_621 = J.Get(G_618, N.roll, ref S[4009]);
Val toP_622 = J.M(v3_30, N.set, ref S[4010], (J.Xn(J.Get(pl_619, N.pos, ref S[4011]), ref S[4012]) - J.Xn(p_620, ref S[4013])), 0d, (J.Zn(J.Get(pl_619, N.pos, ref S[4014]), ref S[4015]) - J.Zn(p_620, ref S[4016])));
double dP_623 = (J.T(out double t204, J.N(J.M(toP_622, N.length, ref S[4017]))) ? t204 : 1d);
if (J.Eq(J.Get(self, N.phase, ref S[4018]), (Val)("watch"))) { _ = J.Set(J.Get(J.Get(self, N.obj, ref S[4023]), N.rotation, ref S[4024]), N.y, ref S[4025], Lib.Atan2(J.Xn(toP_622, ref S[4021]), J.Zn(toP_622, ref S[4022])));
if ((dP_623 > 6d)) { double nx_624 = (J.Xn(p_620, ref S[4026]) + (((J.Xn(toP_622, ref S[4027]) / dP_623) * 2.2d) * J.N(dt_617)));
double nz_625 = (J.Zn(p_620, ref S[4028]) + (((J.Zn(toP_622, ref S[4029]) / dP_623) * 2.2d) * J.N(dt_617)));
double gy_626 = M_world.groundAt_145(nx_624, nz_625, (J.Yn(p_620, ref S[4030]) + 2d));
if ((gy_626 > (J.Yn(p_620, ref S[4032]) - 2d))) { _ = J.Set(p_620, N.x, ref S[4033], nx_624);
_ = J.Set(p_620, N.z, ref S[4034], nz_625);
_ = J.Set(p_620, N.y, ref S[4035], gy_626);
}
}
if ((J.Set(self, N.shotT, ref S[4039], (J.Gn(self, N.shotT, ref S[4038]) - J.N(dt_617))) <= 0d)) { _ = J.Set(self, N.shotT, ref S[4040], 1.6d);
_ = J.M(self, N.shoot, ref S[4041], J.M(J.M(v3b_31, N.set, ref S[4042], J.X(p_620, ref S[4043]), (J.Yn(p_620, ref S[4044]) + 1.6d), J.Z(p_620, ref S[4045])), N.clone, ref S[4046]), (Val)new Three.Vector3(J.X(J.Get(pl_619, N.pos, ref S[4047]), ref S[4048]), (J.Yn(J.Get(pl_619, N.pos, ref S[4049]), ref S[4050]) + 1d), J.Z(J.Get(pl_619, N.pos, ref S[4051]), ref S[4052])), 10d, 12101768d, 0.4d);
}
if ((J.Set(self, N.phT, ref S[4056], (J.Gn(self, N.phT, ref S[4055]) - J.N(dt_617))) <= 0d)) { _ = J.Set(self, N.phase, ref S[4057], "curl");
_ = J.Set(self, N.phT, ref S[4058], 0.7d);
_ = M_audio.sfx_20((Val)("dodge"), default(Val));
}
} else if (J.Eq(J.Get(self, N.phase, ref S[4059]), (Val)("curl"))) { _ = J.M(J.Get(J.Get(self, N.walk, ref S[4060]), N.scale, ref S[4061]), N.setScalar, ref S[4062], Lib.Max(0.6d, (J.Xn(J.Get(J.Get(self, N.walk, ref S[4063]), N.scale, ref S[4064]), ref S[4065]) - J.N(dt_617))));
if ((Lib.Random() < (J.N(dt_617) * 30d))) { _ = M_fx.spawn_19(J.M(v3b_31, N.set, ref S[4066], (J.Xn(p_620, ref S[4067]) + ((Lib.Random() - 0.5d) * 3d)), (J.Yn(p_620, ref S[4068]) + 0.3d), (J.Zn(p_620, ref S[4069]) + ((Lib.Random() - 0.5d) * 3d))), J.O(L5, 0d, 2d, 0d), J.O(L6, 12101768d, 0.5d, 0.4d));
}
if ((J.Set(self, N.phT, ref S[4073], (J.Gn(self, N.phT, ref S[4072]) - J.N(dt_617))) <= 0d)) { _ = J.Set(self, N.phase, ref S[4074], "roll");
_ = J.Set(self, N.phT, ref S[4075], 3.2d);
_ = J.Set(J.Get(self, N.walk, ref S[4077]), N.visible, ref S[4078], false);
_ = J.M(J.Get(J.Get(self, N.walk, ref S[4079]), N.scale, ref S[4080]), N.setScalar, ref S[4081], 1d);
_ = J.Set(J.Get(self, N.ball, ref S[4083]), N.visible, ref S[4084], true);
_ = J.M(J.Get(self, N.vel, ref S[4085]), N.set, ref S[4086], ((J.Xn(toP_622, ref S[4087]) / dP_623) * 11d), 0d, ((J.Zn(toP_622, ref S[4088]) / dP_623) * 11d));
_ = M_audio.sfx_20((Val)("thud"), default(Val));
_ = J.M(G_618, N.hintOnce, ref S[4089], "roll-guard", "It rolls at you like a boulder. What stops a boulder?", 8d);
}
} else if (J.Eq(J.Get(self, N.phase, ref S[4090]), (Val)("roll"))) { double want_627 = Lib.Atan2(J.Xn(toP_622, ref S[4091]), J.Zn(toP_622, ref S[4092]));
double cur_628 = Lib.Atan2(J.Xn(J.Get(self, N.vel, ref S[4093]), ref S[4094]), J.Zn(J.Get(self, N.vel, ref S[4095]), ref S[4096]));
double dA_629 = (want_627 - cur_628);
_ = (dA_629 = Lib.Atan2(Lib.Sin(dA_629), Lib.Cos(dA_629)));
double a_630 = (cur_628 + Lib.Max(((-0.8d) * J.N(dt_617)), Lib.Min((0.8d * J.N(dt_617)), dA_629)));
_ = J.M(J.Get(self, N.vel, ref S[4097]), N.set, ref S[4098], (Lib.Sin(a_630) * 11d), 0d, (Lib.Cos(a_630) * 11d));
double nx_631 = (J.Xn(p_620, ref S[4099]) + (J.Xn(J.Get(self, N.vel, ref S[4100]), ref S[4101]) * J.N(dt_617)));
double nz_632 = (J.Zn(p_620, ref S[4102]) + (J.Zn(J.Get(self, N.vel, ref S[4103]), ref S[4104]) * J.N(dt_617)));
double gy_633 = M_world.groundAt_145(nx_631, nz_632, (J.Yn(p_620, ref S[4105]) + 2d));
if ((gy_633 < (J.Yn(p_620, ref S[4107]) - 3d))) { _ = J.M(J.Get(self, N.vel, ref S[4108]), N.multiplyScalar, ref S[4109], (-1d));
} else { _ = J.Set(p_620, N.x, ref S[4110], nx_631);
_ = J.Set(p_620, N.z, ref S[4111], nz_632);
_ = J.Set(p_620, N.y, ref S[4112], gy_633);
}
Val AX_634 = J.M(J.M(v3b_31, N.set, ref S[4113], J.Z(J.Get(self, N.vel, ref S[4114]), ref S[4115]), 0d, (-J.Xn(J.Get(self, N.vel, ref S[4116]), ref S[4117]))), N.normalize, ref S[4118]);
_ = J.M(J.Get(self, N.ball, ref S[4119]), N.rotateOnWorldAxis, ref S[4120], AX_634, ((11d * J.N(dt_617)) / 1.9d));
if (J.T((J.NN(out Val t208, R_621) ? J.M(t208, N.inMud, ref S[4121], p_620) : default(Val)))) { _ = J.M(self, N.stopped, ref S[4122], "mud");
return default(Val);
}
{ Arr t209 = J.It(J.Get(J.Get(G_618, N.spells, ref S[4123]), N.pillars, ref S[4124])); for (int it209 = 0; it209 < t209.n; it209++) { Val q_635 = t209.a[it209];
{ if ((((J.Gn(q_635, N.life, ref S[4126]) > 0d) && (J.N(J.Get(q_635, N.top, ref S[4129])) > (J.Yn(p_620, ref S[4130]) + 0.5d))) && (Lib.Hypot((J.Xn(q_635, ref S[4136]) - J.Xn(p_620, ref S[4137])), (J.Zn(q_635, ref S[4138]) - J.Zn(p_620, ref S[4139]))) < (J.Gn(q_635, N.r, ref S[4140]) + 1.9d)))) { _ = J.M(self, N.stopped, ref S[4141], "pillar");
return default(Val);
}
} } }
if ((Lib.Random() < (J.N(dt_617) * 20d))) { _ = M_fx.spawn_19(J.M(v3b_31, N.set, ref S[4142], J.X(p_620, ref S[4143]), (J.Yn(p_620, ref S[4144]) + 0.2d), J.Z(p_620, ref S[4145])), J.O(L5, ((-J.Xn(J.Get(self, N.vel, ref S[4146]), ref S[4147])) * 0.1d), 1.5d, ((-J.Zn(J.Get(self, N.vel, ref S[4148]), ref S[4149])) * 0.1d)), J.O(L6, 11049080d, 0.5d, 0.35d));
}
if ((J.Set(self, N.phT, ref S[4153], (J.Gn(self, N.phT, ref S[4152]) - J.N(dt_617))) <= 0d)) { _ = J.Set(self, N.phase, ref S[4154], "watch");
_ = J.Set(self, N.phT, ref S[4155], 2.2d);
_ = J.Set(J.Get(self, N.ball, ref S[4157]), N.visible, ref S[4158], false);
_ = J.Set(J.Get(self, N.walk, ref S[4160]), N.visible, ref S[4161], true);
}
} else if (J.Eq(J.Get(self, N.phase, ref S[4162]), (Val)("dazed"))) { if ((J.Set(self, N.daze, ref S[4166], (J.Gn(self, N.daze, ref S[4165]) - J.N(dt_617))) <= 0d)) { _ = J.Set(self, N.phase, ref S[4167], "watch");
_ = J.Set(self, N.phT, ref S[4168], 2.5d);
_ = J.M(self, N.ringOut, ref S[4169], J.M(p_620, N.clone, ref S[4170]), 14196848d, 9d);
_ = M_audio.sfx_20((Val)("clang"), default(Val));
}
}



_ = J.Set(self, N.flip, ref S[4174], (J.Gn(self, N.flip, ref S[4171]) + (((J.Eq(J.Get(self, N.phase, ref S[4172]), (Val)("dazed")) ? 1d : 0d) - J.Gn(self, N.flip, ref S[4173])) * Lib.Min(1d, (J.N(dt_617) * 8d)))));
_ = J.Set(J.Get(J.Get(self, N.walk, ref S[4178]), N.rotation, ref S[4179]), N.z, ref S[4180], (J.Gn(self, N.flip, ref S[4177]) * Math.PI));
_ = J.Set(J.Get(J.Get(self, N.walk, ref S[4184]), N.position, ref S[4185]), N.y, ref S[4186], (J.Gn(self, N.flip, ref S[4183]) * 1.9d));
_ = J.M(J.Get(J.Get(self, N.bellyM, ref S[4187]), N.emissive, ref S[4188]), N.setHex, ref S[4189], ((J.Gn(self, N.hitT, ref S[4191]) > 0d) ? 16765562d : (J.T(J.Get(self, N.open, ref S[4192])) ? 5917216d : 0d)));
_ = J.M(J.Get(J.Get(self, N.glow, ref S[4193]), N.scale, ref S[4194]), N.setScalar, ref S[4195], (J.T(J.Get(self, N.open, ref S[4196])) ? 5d : 0.01d));
_ = J.M(J.Get(J.Get(self, N.obj, ref S[4197]), N.position, ref S[4198]), N.copy, ref S[4199], p_620);
if (J.Eq(J.Get(self, N.phase, ref S[4200]), (Val)("roll"))) { _ = J.M(self, N.touch, ref S[4201], 2.3d, 3.6d);
} else if (!J.Eq(J.Get(self, N.phase, ref S[4202]), (Val)("dazed"))) { _ = J.M(self, N.touch, ref S[4203], 2d, 2.4d);
}

return default(Val);
}
public static Val Rumbleback_53_fireAt(Val self, Val pos_636, Val r_637) { if ((!J.T(J.Get(self, N.awake, ref S[4204])) || (J.N(J.M(pos_636, N.distanceTo, ref S[4207], J.M(self, N.hitSphere, ref S[4208]))) > J.N(J.Add((Val)(2.8d), r_637))))) { return (Val)(false);
}
if (J.T(J.Get(self, N.open, ref S[4209]))) { _ = J.M(self, N.hurt, ref S[4210], 1d, pos_636);
} else { _ = J.M(self, N.clang, ref S[4211], pos_636);
}
return (Val)(true);
}
public static Val Rumbleback_53_waterAt(Val self, Val pos_638, Val r_639) { if ((!J.T(J.Get(self, N.awake, ref S[4212])) || (J.N(J.M(pos_638, N.distanceTo, ref S[4215], J.M(self, N.hitSphere, ref S[4216]))) > J.N(J.Add((Val)(2.8d), r_639))))) { return (Val)(false);
}
if (J.T(J.Get(self, N.open, ref S[4217]))) { _ = J.M(self, N.hurt, ref S[4218], 1d, pos_638);
} else { _ = J.M(self, N.clang, ref S[4219], pos_638);
if (J.NN(out Val t214, J.Get(J.Get(self, N.G, ref S[4220]), N.roll, ref S[4221]))) { _ = J.M(t214, N.mud, ref S[4222], (J.Xn(J.Get(self, N.pos, ref S[4223]), ref S[4224]) + (J.Xn(J.Get(self, N.vel, ref S[4225]), ref S[4226]) * 0.15d)), (J.Zn(J.Get(self, N.pos, ref S[4227]), ref S[4228]) + (J.Zn(J.Get(self, N.vel, ref S[4229]), ref S[4230]) * 0.15d))); }
}
return (Val)(true);
}
public static Val Rumbleback_53_gust(Val self, Val pl_640, Val f_641) { if ((!J.T(J.Get(self, N.awake, ref S[4231])) || !J.T(J.Get(self, N.open, ref S[4232])))) { return default(Val);
}
double dx_642 = (J.Xn(J.Get(self, N.pos, ref S[4233]), ref S[4234]) - J.Xn(J.Get(pl_640, N.pos, ref S[4235]), ref S[4236]));
double dz_643 = (J.Zn(J.Get(self, N.pos, ref S[4237]), ref S[4238]) - J.Zn(J.Get(pl_640, N.pos, ref S[4239]), ref S[4240]));
double d_644 = (J.T(out double t215, Lib.Hypot(dx_642, dz_643)) ? t215 : 1d);
if (((d_644 < 11d) && ((((dx_642 * J.Xn(f_641, ref S[4243])) + (dz_643 * J.Zn(f_641, ref S[4244]))) / d_644) > 0.6d))) { _ = J.M(self, N.hurt, ref S[4245], 1d, J.M(J.M(self, N.hitSphere, ref S[4246]), N.clone, ref S[4247]));
}
return default(Val);
}
public static Val Rumbleback_53_pound(Val self, Val p_645) { if (((J.T(J.Get(self, N.awake, ref S[4248])) && J.T(J.Get(self, N.open, ref S[4249]))) && (Lib.Hypot((J.Xn(p_645, ref S[4256]) - J.Xn(J.Get(self, N.pos, ref S[4257]), ref S[4258])), (J.Zn(p_645, ref S[4259]) - J.Zn(J.Get(self, N.pos, ref S[4260]), ref S[4261]))) < 3.6d))) { _ = J.M(self, N.hurt, ref S[4262], 2d, J.M(J.M(self, N.hitSphere, ref S[4263]), N.clone, ref S[4264]));
}
return default(Val);
}
public static Val Rumbleback_53_solidHit(Val self, Val pos_646) { return (J.T(out Val t216, J.Get(self, N.awake, ref S[4265])) ? (Val)((J.N(J.M(pos_646, N.distanceTo, ref S[4268], J.M(self, N.hitSphere, ref S[4269]))) < 2.2d)) : t216);
}
public static Val Rumbleback_53_targets(Val self, Val consider_647) { if (!J.T(J.Get(self, N.awake, ref S[4270]))) { return default(Val);
}
if (J.T(J.Get(self, N.open, ref S[4271]))) { _ = J.C(consider_647, J.M(J.M(self, N.hitSphere, ref S[4272]), N.clone, ref S[4273]), 0.5d);
} else if ((J.Eq(J.Get(self, N.phase, ref S[4274]), (Val)("roll")) && J.Eq(J.Get(J.Get(J.Get(self, N.G, ref S[4275]), N.spells, ref S[4276]), N.kind, ref S[4277]), (Val)("terra")))) { _ = J.C(consider_647, J.M(J.M(J.Get(self, N.pos, ref S[4278]), N.clone, ref S[4279]), N.addScaledVector, ref S[4280], J.Get(self, N.vel, ref S[4281]), 0.45d), 0.5d);
} else if (J.Eq(J.Get(self, N.phase, ref S[4282]), (Val)("roll"))) { _ = J.C(consider_647, J.M(J.M(self, N.hitSphere, ref S[4283]), N.clone, ref S[4284]), 0.3d);
}


return default(Val);
}
public static Val Ringhorn_54_ctor(Val self, Val G_648) { _ = Guardian_35_ctor(self, G_648, "ring", "the Ringhorn", "ring", 6d, 2d);
_ = J.Set(self, N.heartKey, ref S[4285], "heart23");
_ = J.Set(self, N.intro, ref S[4286], "Its antlers turn every blow from the front");
_ = J.Set(self, N.hint, ref S[4287], "Blows from the front glance off its antlers. Send a spell in at one of the eye rings round its home: it comes out of the twin, behind the Ringhorn. Or get behind it while it rests after a charge.");
_ = J.Set(self, N.home, ref S[4288], M_world.P_148((Val)("ring"), (-20d), (-18d), 0d));
_ = J.M(J.Get(self, N.pos, ref S[4289]), N.copy, ref S[4290], J.Get(self, N.home, ref S[4291]));
_ = J.Set(self, N.yaw, ref S[4292], 0d);
_ = J.Set(self, N.phase, ref S[4293], "watch");
_ = J.Set(self, N.phT, ref S[4294], 3d);
_ = J.Set(self, N.shotT, ref S[4295], 1.5d);
_ = J.Set(self, N.vel, ref S[4296], (Val)new Three.Vector3());
_ = J.Set(self, N.head, ref S[4297], 0d);
Val add_649(Val par_652, Val geo_653, Val mat_654, double x_655, double y_656, double z_657) { Val m_658 = (Val)new Three.Mesh(geo_653, mat_654);
_ = J.M(J.Get(m_658, N.position, ref S[4298]), N.set, ref S[4299], x_655, y_656, z_657);
_ = J.Set(m_658, N.castShadow, ref S[4300], true);
_ = J.M(par_652, N.add, ref S[4301], m_658);
return m_658;
}
Val g_650 = J.Get(self, N.obj, ref S[4302]);
Val nk_651 = J.Set(self, N.neck, ref S[4303], (Val)new Three.Group());
_ = J.M(J.Get(nk_651, N.position, ref S[4304]), N.set, ref S[4305], 0d, 2.8d, 1.5d);
_ = J.M(g_650, N.add, ref S[4306], nk_651);
_ = J.M(M_beasts.BEASTS_24, N.ringhorn, ref S[4307], g_650, nk_651);
_ = J.Set(self, N.film, ref S[4308], (Val)new Three.Mesh((Val)new Three.CircleGeometry(1.35d, 24d), (Val)new Three.MeshBasicMaterial(J.O(L21, 12101887d, true, 0.35d, false, Three.DoubleSide))));
_ = J.M(J.Get(J.Get(self, N.film, ref S[4309]), N.position, ref S[4310]), N.set, ref S[4311], 0d, 3d, 0.5d);
_ = J.M(nk_651, N.add, ref S[4312], J.Get(self, N.film, ref S[4313]));
_ = J.Set(self, N.backM, ref S[4314], (Val)new Three.MeshBasicMaterial(J.O(L2, 3814480d)));
_ = J.Set(J.Get(add_649(g_650, (Val)new Three.CircleGeometry(0.55d, 12d), J.Get(self, N.backM, ref S[4317]), 0d, 3.4d, (-0.9d)), N.rotation, ref S[4318]), N.x, ref S[4319], (((-Math.PI) / 2d) - 0.06d));
_ = J.Set(self, N.glow, ref S[4320], M_fx.glowSprite_24((Val)(12101887d), 0.01d, 0.6d));
_ = J.M(J.Get(J.Get(self, N.glow, ref S[4321]), N.position, ref S[4322]), N.set, ref S[4323], 0d, 3.2d, (-0.9d));
_ = J.M(g_650, N.add, ref S[4324], J.Get(self, N.glow, ref S[4325]));
_ = J.M(self, N.sleepPose, ref S[4326]);
return default(Val);
}
public static Val Ringhorn_54_sleepPose(Val self) { _ = J.M(J.Get(self, N.pos, ref S[4327]), N.copy, ref S[4328], J.Get(self, N.home, ref S[4329]));
_ = J.Set(self, N.yaw, ref S[4330], 0d);
_ = J.Set(self, N.phase, ref S[4331], "watch");
_ = J.Set(self, N.phT, ref S[4332], 3d);
_ = J.M(J.Get(self, N.vel, ref S[4333]), N.set, ref S[4334], 0d, 0d, 0d);
_ = J.Set(self, N.head, ref S[4335], 0d);
_ = J.M(J.Get(J.Get(self, N.obj, ref S[4336]), N.position, ref S[4337]), N.copy, ref S[4338], J.Get(self, N.pos, ref S[4339]));
_ = J.Set(J.Get(J.Get(self, N.obj, ref S[4342]), N.rotation, ref S[4343]), N.y, ref S[4344], 0d);
_ = J.Set(J.Get(J.Get(self, N.neck, ref S[4347]), N.rotation, ref S[4348]), N.x, ref S[4349], 0.35d);
_ = J.Set(J.Get(self, N.obj, ref S[4352]), N.visible, ref S[4353], !J.T(J.Get(self, N.dead, ref S[4351])));
return default(Val);
}
public static Val Ringhorn_54_facing(Val self) { return J.M(v3b_31, N.set, ref S[4354], Lib.Sin(J.Gn(self, N.yaw, ref S[4355])), 0d, Lib.Cos(J.Gn(self, N.yaw, ref S[4356])));
}
public static Val Ringhorn_54_hitSphere(Val self) { return J.M(v3b_31, N.set, ref S[4357], J.X(J.Get(self, N.pos, ref S[4358]), ref S[4359]), (J.Yn(J.Get(self, N.pos, ref S[4360]), ref S[4361]) + 2.4d), J.Z(J.Get(self, N.pos, ref S[4362]), ref S[4363]));
}
public static Val Ringhorn_54_backPoint(Val self) { Val f_659 = J.M(self, N.facing, ref S[4364]);
return (Val)new Three.Vector3((J.Xn(J.Get(self, N.pos, ref S[4365]), ref S[4366]) - (J.Xn(f_659, ref S[4367]) * 1.7d)), (J.Yn(J.Get(self, N.pos, ref S[4368]), ref S[4369]) + 2.4d), (J.Zn(J.Get(self, N.pos, ref S[4370]), ref S[4371]) - (J.Zn(f_659, ref S[4372]) * 1.7d)));
}
public static Val Ringhorn_54_behind(Val self, Val p_660) { double dx_661 = (J.Xn(p_660, ref S[4373]) - J.Xn(J.Get(self, N.pos, ref S[4374]), ref S[4375]));
double dz_662 = (J.Zn(p_660, ref S[4376]) - J.Zn(J.Get(self, N.pos, ref S[4377]), ref S[4378]));
double d_663 = (J.T(out double t221, Lib.Hypot(dx_661, dz_662)) ? t221 : 1d);
return (Val)(((((dx_661 * Lib.Sin(J.Gn(self, N.yaw, ref S[4381]))) + (dz_662 * Lib.Cos(J.Gn(self, N.yaw, ref S[4382])))) / d_663) < (-0.25d)));
}
public static Val Ringhorn_54_close(Val self) { if (J.Eq(J.Get(self, N.phase, ref S[4383]), (Val)("recover"))) { _ = J.Set(self, N.phT, ref S[4385], Lib.Min(J.Gn(self, N.phT, ref S[4384]), 0.5d));
}
return default(Val);
}
public static Val Ringhorn_54_blow(Val self, Val p_664, Val p220_1) { Val n_665 = J.Def(p220_1) ? p220_1 : (Val)(1d);
if (J.T(J.M(self, N.behind, ref S[4386], p_664))) { _ = J.M(self, N.hurt, ref S[4387], n_665, J.M(p_664, N.clone, ref S[4388]));
} else { _ = J.M(self, N.clang, ref S[4389], J.M(p_664, N.clone, ref S[4390]));
_ = J.Set(J.Get(J.Get(self, N.film, ref S[4393]), N.material, ref S[4394]), N.opacity, ref S[4395], 0.95d);
}
return default(Val);
}
public static Val Ringhorn_54_update(Val self, Val dt_666) { Val p_669 = default(Val);
double want_672 = default(double);
if (!J.T(J.M(self, N.tick, ref S[4396], dt_666))) { return default(Val);
}
Val G_667 = J.Get(self, N.G, ref S[4397]);
Val pl_668 = J.Get(G_667, N.player, ref S[4398]);
p_669 = J.Get(self, N.pos, ref S[4399]);
Val toP_670 = J.M(v3_30, N.set, ref S[4400], (J.Xn(J.Get(pl_668, N.pos, ref S[4401]), ref S[4402]) - J.Xn(p_669, ref S[4403])), 0d, (J.Zn(J.Get(pl_668, N.pos, ref S[4404]), ref S[4405]) - J.Zn(p_669, ref S[4406])));
double dP_671 = (J.T(out double t223, J.N(J.M(toP_670, N.length, ref S[4407]))) ? t223 : 1d);
want_672 = Lib.Atan2(J.Xn(toP_670, ref S[4408]), J.Zn(toP_670, ref S[4409]));
Val turn_673(double rate_676) { double d_677 = (want_672 - J.Gn(self, N.yaw, ref S[4410]));
_ = (d_677 = Lib.Atan2(Lib.Sin(d_677), Lib.Cos(d_677)));
_ = J.Set(self, N.yaw, ref S[4412], (J.Gn(self, N.yaw, ref S[4411]) + Lib.Max(((-rate_676) * J.N(dt_666)), Lib.Min((rate_676 * J.N(dt_666)), d_677))));
return default(Val);
}
Val walk_674(Val to_678, double sp_679) { double dx_680 = (J.Xn(to_678, ref S[4413]) - J.Xn(p_669, ref S[4414]));
double dz_681 = (J.Zn(to_678, ref S[4415]) - J.Zn(p_669, ref S[4416]));
double d_682 = Lib.Hypot(dx_680, dz_681);
if ((d_682 < 0.5d)) { return default(Val);
}
double nx_683 = (J.Xn(p_669, ref S[4417]) + (((dx_680 / d_682) * sp_679) * J.N(dt_666)));
double nz_684 = (J.Zn(p_669, ref S[4418]) + (((dz_681 / d_682) * sp_679) * J.N(dt_666)));
double gy_685 = M_world.groundAt_145(nx_683, nz_684, (J.Yn(p_669, ref S[4419]) + 2d));
if ((gy_685 > (J.Yn(p_669, ref S[4421]) - 2d))) { _ = J.Set(p_669, N.x, ref S[4422], nx_683);
_ = J.Set(p_669, N.z, ref S[4423], nz_684);
_ = J.Set(p_669, N.y, ref S[4424], gy_685);
}
return default(Val);
}
double away_675 = Lib.Hypot((J.Xn(p_669, ref S[4425]) - J.Xn(J.Get(self, N.home, ref S[4426]), ref S[4427])), (J.Zn(p_669, ref S[4428]) - J.Zn(J.Get(self, N.home, ref S[4429]), ref S[4430])));
if (J.Eq(J.Get(self, N.phase, ref S[4431]), (Val)("watch"))) { if ((away_675 > 2d)) { _ = walk_674(J.Get(self, N.home, ref S[4432]), 4.5d);
_ = J.Set(self, N.yaw, ref S[4448], (J.Gn(self, N.yaw, ref S[4433]) + (Lib.Atan2(Lib.Sin((Lib.Atan2((J.Xn(J.Get(self, N.home, ref S[4434]), ref S[4435]) - J.Xn(p_669, ref S[4436])), (J.Zn(J.Get(self, N.home, ref S[4437]), ref S[4438]) - J.Zn(p_669, ref S[4439]))) - J.Gn(self, N.yaw, ref S[4440]))), Lib.Cos((Lib.Atan2((J.Xn(J.Get(self, N.home, ref S[4441]), ref S[4442]) - J.Xn(p_669, ref S[4443])), (J.Zn(J.Get(self, N.home, ref S[4444]), ref S[4445]) - J.Zn(p_669, ref S[4446]))) - J.Gn(self, N.yaw, ref S[4447])))) * Lib.Min(1d, (J.N(dt_666) * 5d)))));
} else { _ = turn_673(2.4d);
}
_ = J.Set(self, N.head, ref S[4451], J.Add(J.Get(self, N.head, ref S[4449]), (Val)(((0d - J.N(J.Get(self, N.head, ref S[4450]))) * Lib.Min(1d, (J.N(dt_666) * 4d))))));
if ((J.Set(self, N.shotT, ref S[4455], (J.Gn(self, N.shotT, ref S[4454]) - J.N(dt_666))) <= 0d)) { _ = J.Set(self, N.shotT, ref S[4456], 1.7d);
Val f_686 = J.M(self, N.facing, ref S[4457]);
_ = J.M(self, N.shoot, ref S[4458], (Val)new Three.Vector3((J.Xn(p_669, ref S[4459]) + (J.Xn(f_686, ref S[4460]) * 2.2d)), (J.Yn(p_669, ref S[4461]) + 5.8d), (J.Zn(p_669, ref S[4462]) + (J.Zn(f_686, ref S[4463]) * 2.2d))), (Val)new Three.Vector3(J.X(J.Get(pl_668, N.pos, ref S[4464]), ref S[4465]), (J.Yn(J.Get(pl_668, N.pos, ref S[4466]), ref S[4467]) + 1d), J.Z(J.Get(pl_668, N.pos, ref S[4468]), ref S[4469])), 12d, 12101887d, 0.25d);
}
if (((J.Set(self, N.phT, ref S[4473], (J.Gn(self, N.phT, ref S[4472]) - J.N(dt_666))) <= 0d) && (away_675 < 2.5d))) { _ = J.Set(self, N.phase, ref S[4474], "lower");
_ = J.Set(self, N.phT, ref S[4475], 0.7d);
_ = M_audio.sfx_20((Val)("horn"), default(Val));
}
} else if (J.Eq(J.Get(self, N.phase, ref S[4476]), (Val)("lower"))) { _ = turn_673(3d);
_ = J.Set(self, N.head, ref S[4478], Lib.Min(1d, J.N(J.Add(J.Get(self, N.head, ref S[4477]), (Val)((J.N(dt_666) * 2d))))));
if ((J.Set(self, N.phT, ref S[4482], (J.Gn(self, N.phT, ref S[4481]) - J.N(dt_666))) <= 0d)) { _ = J.Set(self, N.phase, ref S[4483], "charge");
_ = J.Set(self, N.phT, ref S[4484], 1.1d);
_ = J.M(J.Get(self, N.vel, ref S[4485]), N.set, ref S[4486], ((J.Xn(toP_670, ref S[4487]) / dP_671) * 15d), 0d, ((J.Zn(toP_670, ref S[4488]) / dP_671) * 15d));
_ = M_audio.sfx_20((Val)("thud"), default(Val));
_ = J.M(G_667, N.shake, ref S[4489], 0.3d);
}
} else if (J.Eq(J.Get(self, N.phase, ref S[4490]), (Val)("charge"))) { double nx_687 = (J.Xn(p_669, ref S[4491]) + (J.Xn(J.Get(self, N.vel, ref S[4492]), ref S[4493]) * J.N(dt_666)));
double nz_688 = (J.Zn(p_669, ref S[4494]) + (J.Zn(J.Get(self, N.vel, ref S[4495]), ref S[4496]) * J.N(dt_666)));
double gy_689 = M_world.groundAt_145(nx_687, nz_688, (J.Yn(p_669, ref S[4497]) + 2d));
if (((gy_689 < (J.Yn(p_669, ref S[4499]) - 2.5d)) || (Lib.Hypot((nx_687 - J.Xn(J.Get(self, N.home, ref S[4504]), ref S[4505])), (nz_688 - J.Zn(J.Get(self, N.home, ref S[4506]), ref S[4507]))) > 12d))) { _ = J.Set(self, N.phT, ref S[4508], 0d);
} else { _ = J.Set(p_669, N.x, ref S[4509], nx_687);
_ = J.Set(p_669, N.z, ref S[4510], nz_688);
_ = J.Set(p_669, N.y, ref S[4511], gy_689);
}
if ((Lib.Random() < (J.N(dt_666) * 25d))) { _ = M_fx.spawn_19(J.M(v3b_31, N.set, ref S[4512], J.X(p_669, ref S[4513]), (J.Yn(p_669, ref S[4514]) + 0.2d), J.Z(p_669, ref S[4515])), J.O(L5, ((-J.Xn(J.Get(self, N.vel, ref S[4516]), ref S[4517])) * 0.1d), 1.5d, ((-J.Zn(J.Get(self, N.vel, ref S[4518]), ref S[4519])) * 0.1d)), J.O(L6, 11050176d, 0.5d, 0.4d));
}
if ((J.Set(self, N.phT, ref S[4523], (J.Gn(self, N.phT, ref S[4522]) - J.N(dt_666))) <= 0d)) { _ = J.Set(self, N.phase, ref S[4524], "recover");
_ = J.Set(self, N.phT, ref S[4525], 2.8d);
_ = J.Set(self, N.took, ref S[4526], 0d);
_ = J.M(self, N.ringOut, ref S[4527], J.M(p_669, N.clone, ref S[4528]), 12101887d, 9d);
_ = M_audio.sfx_20((Val)("clang"), default(Val));
_ = J.M(G_667, N.hintOnce, ref S[4529], "ring-guard-back", "It is out of breath. Quick, get behind it!", 6d);
}
} else if (J.Eq(J.Get(self, N.phase, ref S[4530]), (Val)("recover"))) { _ = turn_673(0.45d);
_ = walk_674(J.Get(self, N.home, ref S[4531]), 1.5d);
_ = J.Set(self, N.head, ref S[4534], J.Add(J.Get(self, N.head, ref S[4532]), (Val)(((0.2d - J.N(J.Get(self, N.head, ref S[4533]))) * Lib.Min(1d, (J.N(dt_666) * 3d))))));
if ((J.Set(self, N.phT, ref S[4538], (J.Gn(self, N.phT, ref S[4537]) - J.N(dt_666))) <= 0d)) { _ = J.Set(self, N.phase, ref S[4539], "watch");
_ = J.Set(self, N.phT, ref S[4540], 3.2d);
_ = J.Set(self, N.took, ref S[4541], 0d);
}
}



_ = J.Set(J.Get(J.Get(self, N.neck, ref S[4545]), N.rotation, ref S[4546]), N.x, ref S[4547], (0.1d + (J.N(J.Get(self, N.head, ref S[4544])) * 0.75d)));
_ = J.M(J.Get(J.Get(self, N.obj, ref S[4548]), N.position, ref S[4549]), N.copy, ref S[4550], p_669);
_ = J.Set(J.Get(J.Get(self, N.obj, ref S[4554]), N.rotation, ref S[4555]), N.y, ref S[4556], J.Get(self, N.yaw, ref S[4553]));
_ = J.M(J.Get(J.Get(self, N.backM, ref S[4557]), N.color, ref S[4558]), N.setHex, ref S[4559], ((J.Gn(self, N.hitT, ref S[4561]) > 0d) ? 16765562d : (J.Lt(J.Get(self, N.took, ref S[4564]), J.Get(self, N.cap, ref S[4565])) ? 9074888d : 3814480d)));
_ = J.M(J.Get(J.Get(self, N.glow, ref S[4566]), N.scale, ref S[4567]), N.setScalar, ref S[4568], (J.Lt(J.Get(self, N.took, ref S[4571]), J.Get(self, N.cap, ref S[4572])) ? (2.4d + (Lib.Sin((J.N(J.Get(self, N.t, ref S[4573])) * 5d)) * 0.4d)) : 0.01d));
_ = J.Set(J.Tmp(out Val t226, J.Get(J.Get(self, N.film, ref S[4574]), N.material, ref S[4575])), N.opacity, ref S[4580], J.Add(J.Get(t226, N.opacity, ref S[4576]), (Val)(((0.35d - J.N(J.Get(J.Get(J.Get(self, N.film, ref S[4577]), N.material, ref S[4578]), N.opacity, ref S[4579]))) * Lib.Min(1d, (J.N(dt_666) * 4d))))));
_ = J.M(self, N.touch, ref S[4581], (J.Eq(J.Get(self, N.phase, ref S[4582]), (Val)("charge")) ? 2.5d : 2.1d), 4.5d);
return default(Val);
}
public static Val Ringhorn_54_fireAt(Val self, Val pos_690, Val r_691) { if ((!J.T(J.Get(self, N.awake, ref S[4583])) || (J.N(J.M(pos_690, N.distanceTo, ref S[4586], J.M(self, N.hitSphere, ref S[4587]))) > J.N(J.Add((Val)(2.6d), r_691))))) { return (Val)(false);
}
_ = J.M(self, N.blow, ref S[4588], pos_690);
return (Val)(true);
}
public static Val Ringhorn_54_waterAt(Val self, Val pos_692, Val r_693) { if ((!J.T(J.Get(self, N.awake, ref S[4589])) || (J.N(J.M(pos_692, N.distanceTo, ref S[4592], J.M(self, N.hitSphere, ref S[4593]))) > J.N(J.Add((Val)(2.6d), r_693))))) { return (Val)(false);
}
_ = J.M(self, N.blow, ref S[4594], pos_692);
return (Val)(true);
}
public static Val Ringhorn_54_gust(Val self, Val pl_694, Val f_695) { if (!J.T(J.Get(self, N.awake, ref S[4595]))) { return default(Val);
}
double dx_696 = (J.Xn(J.Get(self, N.pos, ref S[4596]), ref S[4597]) - J.Xn(J.Get(pl_694, N.pos, ref S[4598]), ref S[4599]));
double dz_697 = (J.Zn(J.Get(self, N.pos, ref S[4600]), ref S[4601]) - J.Zn(J.Get(pl_694, N.pos, ref S[4602]), ref S[4603]));
double d_698 = (J.T(out double t227, Lib.Hypot(dx_696, dz_697)) ? t227 : 1d);
if (((d_698 < 11d) && ((((dx_696 * J.Xn(f_695, ref S[4606])) + (dz_697 * J.Zn(f_695, ref S[4607]))) / d_698) > 0.6d))) { _ = J.M(self, N.blow, ref S[4608], J.Get(pl_694, N.pos, ref S[4609]));
}
return default(Val);
}
public static Val Ringhorn_54_windHit(Val self, Val B_699) { _ = J.M(self, N.blow, ref S[4610], J.Get(B_699, N.c, ref S[4611]));
return default(Val);
}
public static Val Ringhorn_54_pound(Val self, Val p_700) { if ((J.T(J.Get(self, N.awake, ref S[4612])) && (Lib.Hypot((J.Xn(p_700, ref S[4619]) - J.Xn(J.Get(self, N.pos, ref S[4620]), ref S[4621])), (J.Zn(p_700, ref S[4622]) - J.Zn(J.Get(self, N.pos, ref S[4623]), ref S[4624]))) < 3.8d))) { _ = J.M(self, N.blow, ref S[4625], p_700, 2d);
}
return default(Val);
}
public static Val Ringhorn_54_solidHit(Val self, Val pos_701) { return (J.T(out Val t228, J.Get(self, N.awake, ref S[4626])) ? (Val)((J.N(J.M(pos_701, N.distanceTo, ref S[4629], J.M(self, N.hitSphere, ref S[4630]))) < 2d)) : t228);
}
public static Val Ringhorn_54_targets(Val self, Val consider_702) { if (!J.T(J.Get(self, N.awake, ref S[4631]))) { return default(Val);
}
if (J.T(J.M(self, N.behind, ref S[4632], J.Get(J.Get(J.Get(self, N.G, ref S[4633]), N.player, ref S[4634]), N.pos, ref S[4635])))) { _ = J.C(consider_702, J.M(self, N.backPoint, ref S[4636]), 0.5d);
}
return default(Val);
}
public static Val Frostbark_55_ctor(Val self, Val G_703) { Val bark_704 = default(Val);
Val b_706 = default(Val);
_ = Guardian_35_ctor(self, G_703, "year", "the Frostbark", "year", 9d, 3d);
_ = J.Set(self, N.heartKey, ref S[4637], "heart24");
_ = J.Set(self, N.intro, ref S[4638], "It keeps the wood in winter");
_ = J.Set(self, N.hint, ref S[4639], "Frost bark turns every blow. Bring summer: ember at the season stone in its glade, then burn it before it roars the winter back.");
_ = J.Set(self, N.home, ref S[4640], M_world.P_148((Val)("year"), 18d, 16d, 0d));
_ = J.M(J.Get(self, N.pos, ref S[4641]), N.copy, ref S[4642], J.Get(self, N.home, ref S[4643]));
_ = J.Set(self, N.yaw, ref S[4644], 0d);
_ = J.Set(self, N.shotT, ref S[4645], 2d);
_ = J.Set(self, N.ringT, ref S[4646], 5d);
_ = J.Set(self, N.sumT, ref S[4647], 0d);
_ = J.Set(self, N.healT, ref S[4648], 0d);
bark_704 = M_shaders.patchLit_16((Val)new Three.MeshLambertMaterial(J.O(L11, 5914672d, true)));
_ = J.Set(self, N.leafM, ref S[4649], M_flora.leafMat_17(J.O(L2, 15266040d)));
Val add_705(Val par_707, Val geo_708, Val mat_709, double x_710, double y_711, double z_712) { Val m_713 = (Val)new Three.Mesh(geo_708, mat_709);
_ = J.M(J.Get(m_713, N.position, ref S[4650]), N.set, ref S[4651], x_710, y_711, z_712);
_ = J.Set(m_713, N.castShadow, ref S[4652], true);
_ = J.M(par_707, N.add, ref S[4653], m_713);
return m_713;
}
b_706 = J.Set(self, N.body, ref S[4654], (Val)new Three.Group());
_ = J.M(J.Get(self, N.obj, ref S[4655]), N.add, ref S[4656], b_706);
_ = add_705(b_706, (Val)new Three.CylinderGeometry(1d, 1.5d, 5.2d, 8d), bark_704, 0d, 2.6d, 0d);
{ Arr t229 = (kept137 ??= J.It(J.A((-1d), 1d))); for (int it229 = 0; it229 < t229.n; it229++) { Val e_714 = t229.a[it229];
{ _ = J.Set(J.Get(add_705(b_706, (Val)new Three.CylinderGeometry(0.4d, 0.6d, 1.6d, 6d), bark_704, (J.N(e_714) * 0.9d), 0.5d, 0d), N.rotation, ref S[4658]), N.z, ref S[4659], (J.N(e_714) * 0.4d));
} } }
_ = J.Set(self, N.arms, ref S[4670], J.M(J.A((-1d), 1d), N.map, ref S[4660], J.F1((_233, e_715) => { Val piv_716 = (Val)new Three.Group();
_ = J.M(J.Get(piv_716, N.position, ref S[4661]), N.set, ref S[4662], (J.N(e_715) * 1.1d), 4d, 0d);
_ = J.M(b_706, N.add, ref S[4663], piv_716);
_ = J.Set(J.Get(add_705(piv_716, (Val)new Three.CylinderGeometry(0.22d, 0.38d, 3d, 6d), bark_704, (J.N(e_715) * 1.2d), 0.6d, 0d), N.rotation, ref S[4665]), N.z, ref S[4666], ((-J.N(e_715)) * 1d));
{ double k_717 = 0d;
for (; (k_717 < 2d); k_717++) { { _ = J.Set(J.Get(add_705(piv_716, (Val)new Three.CylinderGeometry(0.08d, 0.14d, 1d, 5d), bark_704, (J.N(e_715) * (2.2d + (k_717 * 0.3d))), (1.4d + (k_717 * 0.4d)), ((k_717 - 0.5d) * 0.6d)), N.rotation, ref S[4668]), N.z, ref S[4669], ((-J.N(e_715)) * 0.4d));
} } }
return piv_716;
})));
_ = J.Set(self, N.crown, ref S[4671], (Val)new Three.Group());
_ = J.Set(J.Get(J.Get(self, N.crown, ref S[4674]), N.position, ref S[4675]), N.y, ref S[4676], 6.2d);
_ = J.M(b_706, N.add, ref S[4677], J.Get(self, N.crown, ref S[4678]));
{ double k_718 = 0d;
for (; (k_718 < 6d); k_718++) { { double a_719 = ((k_718 / 6d) * 6.283d);
_ = J.M(J.Get(add_705(J.Get(self, N.crown, ref S[4679]), M_flora.clump_31(240d, 0.17d), J.Get(self, N.leafM, ref S[4680]), (Lib.Cos(a_719) * 1.6d), ((k_718 % 3d) * 0.4d), (Lib.Sin(a_719) * 1.6d)), N.scale, ref S[4681]), N.setScalar, ref S[4682], (1.7d + ((k_718 % 2d) * 0.4d)));
} } }
_ = J.M(J.Get(add_705(J.Get(self, N.crown, ref S[4683]), M_flora.clump_31(240d, 0.17d), J.Get(self, N.leafM, ref S[4684]), 0d, 0.9d, 0d), N.scale, ref S[4685]), N.setScalar, ref S[4686], 2.1d);
{ Arr t234 = (kept138 ??= J.It(J.A((-1d), 1d))); for (int it234 = 0; it234 < t234.n; it234++) { Val e_720 = t234.a[it234];
{ _ = add_705(b_706, (Val)new Three.SphereGeometry(0.16d, 6d, 5d), (Val)new Three.MeshBasicMaterial(J.O(L2, 10150143d)), (J.N(e_720) * 0.42d), 4.3d, 1.15d);
} } }
_ = J.Set(self, N.eyeG, ref S[4687], M_fx.glowSprite_24((Val)(10150143d), 0.01d, 0.6d));
_ = J.M(J.Get(J.Get(self, N.eyeG, ref S[4688]), N.position, ref S[4689]), N.set, ref S[4690], 0d, 4.3d, 1.3d);
_ = J.M(b_706, N.add, ref S[4691], J.Get(self, N.eyeG, ref S[4692]));
_ = J.Set(self, N.frost, ref S[4693], add_705(b_706, (Val)new Three.CylinderGeometry(1.35d, 1.8d, 5.6d, 8d), (Val)new Three.MeshLambertMaterial(J.O(L22, 13627135d, true, 0.45d, false)), 0d, 2.8d, 0d));
_ = J.M(self, N.sleepPose, ref S[4694]);
return default(Val);
}
public static Val Frostbark_55_get_armored(Val self) { return (Val)(!J.Eq((J.NN(out Val t235, J.Get(J.Get(J.Get(self, N.G, ref S[4695]), N.state, ref S[4696]), N.year, ref S[4697])) ? J.Get(t235, N.season, ref S[4698]) : default(Val)), (Val)("summer")));
}
public static Val Frostbark_55_sleepPose(Val self) { _ = J.M(J.Get(self, N.pos, ref S[4699]), N.copy, ref S[4700], J.Get(self, N.home, ref S[4701]));
_ = J.Set(self, N.yaw, ref S[4702], 0d);
_ = J.Set(self, N.sumT, ref S[4703], 0d);
_ = J.M(J.Get(J.Get(self, N.obj, ref S[4704]), N.position, ref S[4705]), N.copy, ref S[4706], J.Get(self, N.pos, ref S[4707]));
_ = J.Set(J.Get(J.Get(self, N.obj, ref S[4710]), N.rotation, ref S[4711]), N.y, ref S[4712], 0d);
_ = J.Set(J.Get(self, N.obj, ref S[4715]), N.visible, ref S[4716], !J.T(J.Get(self, N.dead, ref S[4714])));
return default(Val);
}
public static Val Frostbark_55_wake(Val self) { _ = Guardian_35_wake(self);
if (J.NN(out Val t238, J.Get(J.Get(self, N.G, ref S[4717]), N.year, ref S[4718]))) { _ = J.M(t238, N.setSeason, ref S[4719], "winter", J.O(L23, J.M(J.Get(self, N.pos, ref S[4720]), N.clone, ref S[4721]))); }
return default(Val);
}
public static Val Frostbark_55_roar(Val self) { Val G_721 = J.Get(self, N.G, ref S[4722]);
_ = J.Set(self, N.sumT, ref S[4723], 0d);
_ = J.Set(self, N.took, ref S[4724], 0d);
_ = M_audio.sfx_20((Val)("horn"), default(Val));
_ = J.M(G_721, N.shake, ref S[4725], 0.5d);
_ = J.M(self, N.ringOut, ref S[4726], J.M(J.Get(self, N.pos, ref S[4727]), N.clone, ref S[4728]), 12575999d, 9d);
if (J.NN(out Val t239, J.Get(G_721, N.year, ref S[4729]))) { _ = J.M(t239, N.setSeason, ref S[4730], "winter", J.O(L23, J.M(J.Get(self, N.pos, ref S[4731]), N.clone, ref S[4732]))); }
_ = J.M(J.Get(G_721, N.ui, ref S[4733]), N.hint, ref S[4734], "It roars the winter back.", 3d);
return default(Val);
}
public static Val Frostbark_55_close(Val self) { _ = J.Set(self, N.sumT, ref S[4736], Lib.Max(J.N(J.Get(self, N.sumT, ref S[4735])), 8.2d));
return default(Val);
}
public static Val Frostbark_55_hitSphere(Val self) { return J.M(v3b_31, N.set, ref S[4737], J.X(J.Get(self, N.pos, ref S[4738]), ref S[4739]), (J.Yn(J.Get(self, N.pos, ref S[4740]), ref S[4741]) + 3.2d), J.Z(J.Get(self, N.pos, ref S[4742]), ref S[4743]));
}
public static Val Frostbark_55_update(Val self, Val dt_722) { if (!J.T(J.M(self, N.tick, ref S[4744], dt_722))) { return default(Val);
}
Val G_723 = J.Get(self, N.G, ref S[4745]);
Val pl_724 = J.Get(G_723, N.player, ref S[4746]);
Val p_725 = J.Get(self, N.pos, ref S[4747]);
Val sea_726 = (J.NN(out Val t240, J.Get(J.Get(G_723, N.state, ref S[4748]), N.year, ref S[4749])) ? J.Get(t240, N.season, ref S[4750]) : default(Val));
Val toP_727 = J.M(v3_30, N.set, ref S[4751], (J.Xn(J.Get(pl_724, N.pos, ref S[4752]), ref S[4753]) - J.Xn(p_725, ref S[4754])), 0d, (J.Zn(J.Get(pl_724, N.pos, ref S[4755]), ref S[4756]) - J.Zn(p_725, ref S[4757])));
double dP_728 = (J.T(out double t241, J.N(J.M(toP_727, N.length, ref S[4758]))) ? t241 : 1d);
double d_729 = (Lib.Atan2(J.Xn(toP_727, ref S[4759]), J.Zn(toP_727, ref S[4760])) - J.Gn(self, N.yaw, ref S[4761]));
_ = (d_729 = Lib.Atan2(Lib.Sin(d_729), Lib.Cos(d_729)));
_ = J.Set(self, N.yaw, ref S[4763], (J.Gn(self, N.yaw, ref S[4762]) + Lib.Max(((-2d) * J.N(dt_722)), Lib.Min((2d * J.N(dt_722)), d_729))));
double sp_730 = (J.Eq(sea_726, (Val)("summer")) ? 0.8d : 1.8d);
if ((dP_728 > 4d)) { double nx_731 = (J.Xn(p_725, ref S[4764]) + (((J.Xn(toP_727, ref S[4765]) / dP_728) * sp_730) * J.N(dt_722)));
double nz_732 = (J.Zn(p_725, ref S[4766]) + (((J.Zn(toP_727, ref S[4767]) / dP_728) * sp_730) * J.N(dt_722)));
double gy_733 = M_world.groundAt_145(nx_731, nz_732, (J.Yn(p_725, ref S[4768]) + 2d));
if (((gy_733 > (J.Yn(p_725, ref S[4770]) - 2d)) && (Lib.Hypot((nx_731 - J.Xn(J.Get(self, N.home, ref S[4775]), ref S[4776])), (nz_732 - J.Zn(J.Get(self, N.home, ref S[4777]), ref S[4778]))) < 10d))) { _ = J.Set(p_725, N.x, ref S[4779], nx_731);
_ = J.Set(p_725, N.z, ref S[4780], nz_732);
_ = J.Set(p_725, N.y, ref S[4781], gy_733);
}
}
if (J.Eq(sea_726, (Val)("summer"))) { _ = J.Set(self, N.sumT, ref S[4783], J.Add(J.Get(self, N.sumT, ref S[4782]), dt_722));
if ((J.N(J.Get(self, N.sumT, ref S[4785])) > 9d)) { _ = J.M(self, N.roar, ref S[4786]);
} else { _ = J.M(G_723, N.hintOnce, ref S[4787], "year-guard-thaw", "Its bark is thawing. Burn it!", 5d);
}
} else { _ = J.Set(self, N.sumT, ref S[4788], 0d);
if ((J.Set(self, N.shotT, ref S[4792], (J.Gn(self, N.shotT, ref S[4791]) - J.N(dt_722))) <= 0d)) { _ = J.Set(self, N.shotT, ref S[4793], 2.2d);
Val f_734 = J.M(v3b_31, N.set, ref S[4794], Lib.Sin(J.Gn(self, N.yaw, ref S[4795])), 0d, Lib.Cos(J.Gn(self, N.yaw, ref S[4796])));
_ = J.M(self, N.shoot, ref S[4797], (Val)new Three.Vector3((J.Xn(p_725, ref S[4798]) + (J.Xn(f_734, ref S[4799]) * 1.6d)), (J.Yn(p_725, ref S[4800]) + 5d), (J.Zn(p_725, ref S[4801]) + (J.Zn(f_734, ref S[4802]) * 1.6d))), (Val)new Three.Vector3((J.Xn(J.Get(pl_724, N.pos, ref S[4803]), ref S[4804]) + (J.Xn(J.Get(pl_724, N.vel, ref S[4805]), ref S[4806]) * 0.4d)), (J.Yn(J.Get(pl_724, N.pos, ref S[4807]), ref S[4808]) + 0.8d), (J.Zn(J.Get(pl_724, N.pos, ref S[4809]), ref S[4810]) + (J.Zn(J.Get(pl_724, N.vel, ref S[4811]), ref S[4812]) * 0.4d))), 13d, 12575999d, 0.5d);
}
if ((J.Set(self, N.ringT, ref S[4816], (J.N(J.Get(self, N.ringT, ref S[4815])) - J.N(dt_722))) <= 0d)) { _ = J.Set(self, N.ringT, ref S[4817], ((dP_728 < 9d) ? 4d : 6.5d));
_ = J.M(self, N.ringOut, ref S[4818], J.M(p_725, N.clone, ref S[4819]), 9093344d, 8d);
}
if (((J.Eq(sea_726, (Val)("spring")) && (J.Gn(self, N.hp, ref S[4822]) < J.Gn(self, N.maxHp, ref S[4823]))) && (J.Set(self, N.healT, ref S[4827], (J.Gn(self, N.healT, ref S[4826]) - J.N(dt_722))) <= 0d))) { _ = J.Set(self, N.healT, ref S[4828], 2.5d);
_ = J.Set(self, N.hp, ref S[4830], (J.Gn(self, N.hp, ref S[4829]) + 1d));
_ = M_fx.burst_22(J.M(J.M(self, N.hitSphere, ref S[4831]), N.clone, ref S[4832]), J.O(L1, 16d, 9101424d, 4d, 0.6d, 0.4d, 2d));
_ = J.M(G_723, N.hintOnce, ref S[4833], "year-guard-heal", "Spring rain heals it. Not spring!", 5d);
}
}
_ = J.Set(J.Get(self, N.frost, ref S[4836]), N.visible, ref S[4837], J.Get(self, N.armored, ref S[4835]));
_ = J.M(J.Get(J.Get(self, N.leafM, ref S[4838]), N.color, ref S[4839]), N.setHex, ref S[4840], (J.T(out Val t243, J.GetK(J.O(L24, 10150000d, 4889146d, 14711338d, 15266040d), sea_726)) ? t243 : (Val)(15266040d)));
_ = J.M(J.Get(self, N.arms, ref S[4841]), N.forEach, ref S[4842], J.F2((_241, a_735, i_736) => (Val)(J.Set(J.Get(a_735, N.rotation, ref S[4845]), N.x, ref S[4846], (Lib.Sin(((J.N(J.Get(self, N.t, ref S[4844])) * 2d) + (J.N(i_736) * 3d))) * 0.3d)))));
_ = J.Set(J.Get(J.Get(self, N.body, ref S[4850]), N.rotation, ref S[4851]), N.z, ref S[4852], (Lib.Sin((J.N(J.Get(self, N.t, ref S[4849])) * 1.3d)) * 0.05d));
_ = J.M(J.Get(J.Get(self, N.eyeG, ref S[4853]), N.scale, ref S[4854]), N.setScalar, ref S[4855], ((J.Gn(self, N.hitT, ref S[4857]) > 0d) ? 3d : 1.5d));
_ = J.M(J.Get(J.Get(self, N.obj, ref S[4858]), N.position, ref S[4859]), N.copy, ref S[4860], p_725);
_ = J.Set(J.Get(J.Get(self, N.obj, ref S[4864]), N.rotation, ref S[4865]), N.y, ref S[4866], J.Get(self, N.yaw, ref S[4863]));
_ = J.M(self, N.touch, ref S[4867], 1.9d, 6d);
return default(Val);
}
public static Val Frostbark_55_blow(Val self, Val pos_737, Val n_738) { if (J.T(J.Get(self, N.armored, ref S[4868]))) { _ = J.M(self, N.clang, ref S[4869], J.M(pos_737, N.clone, ref S[4870]));
} else { _ = J.M(self, N.hurt, ref S[4871], n_738, J.M(pos_737, N.clone, ref S[4872]));
}
return default(Val);
}
public static Val Frostbark_55_fireAt(Val self, Val pos_739, Val r_740) { if ((!J.T(J.Get(self, N.awake, ref S[4873])) || (J.N(J.M(pos_739, N.distanceTo, ref S[4876], J.M(self, N.hitSphere, ref S[4877]))) > J.N(J.Add((Val)(2.6d), r_740))))) { return (Val)(false);
}
_ = J.M(self, N.blow, ref S[4878], pos_739, 2d);
return (Val)(true);
}
public static Val Frostbark_55_waterAt(Val self, Val pos_741, Val r_742) { if ((!J.T(J.Get(self, N.awake, ref S[4879])) || (J.N(J.M(pos_741, N.distanceTo, ref S[4882], J.M(self, N.hitSphere, ref S[4883]))) > J.N(J.Add((Val)(2.6d), r_742))))) { return (Val)(false);
}
_ = J.M(self, N.clang, ref S[4884], J.M(pos_741, N.clone, ref S[4885]));
return (Val)(true);
}
public static Val Frostbark_55_pound(Val self, Val p_743) { if ((J.T(J.Get(self, N.awake, ref S[4886])) && (Lib.Hypot((J.Xn(p_743, ref S[4893]) - J.Xn(J.Get(self, N.pos, ref S[4894]), ref S[4895])), (J.Zn(p_743, ref S[4896]) - J.Zn(J.Get(self, N.pos, ref S[4897]), ref S[4898]))) < 3.8d))) { _ = J.M(self, N.blow, ref S[4899], p_743, 1d);
}
return default(Val);
}
public static Val Frostbark_55_solidHit(Val self, Val pos_744) { return (J.T(out Val t247, J.Get(self, N.awake, ref S[4900])) ? (Val)((J.N(J.M(pos_744, N.distanceTo, ref S[4903], J.M(self, N.hitSphere, ref S[4904]))) < 2d)) : t247);
}
public static Val Frostbark_55_targets(Val self, Val consider_745, Val wantFire_746) { if (!J.T(J.Get(self, N.awake, ref S[4905]))) { return default(Val);
}
if ((!J.T(J.Get(self, N.armored, ref S[4906])) && (J.T(wantFire_746) || J.Eq(J.Get(J.Get(J.Get(self, N.G, ref S[4907]), N.spells, ref S[4908]), N.kind, ref S[4909]), (Val)("ember"))))) { _ = J.C(consider_745, J.M(J.M(self, N.hitSphere, ref S[4910]), N.clone, ref S[4911]), 0.5d);
}
return default(Val);
}
public static Val Haywarden_56_ctor(Val self, Val G_747) { _ = Guardian_35_ctor(self, G_747, "tind", "the Haywarden", "tind", 9d, 3d);
_ = J.Set(self, N.heartKey, ref S[4912], "heart25");
_ = J.Set(self, N.intro, ref S[4913], "It keeps the heath from burning");
_ = J.Set(self, N.hint, ref S[4914], "Soaked straw will not burn. Dry it first: gust it, or drive a grass fire into it. Then set it alight.");
_ = J.Set(self, N.home, ref S[4915], M_world.P_148((Val)("tind"), (-20d), 22d, 0d));
_ = J.M(J.Get(self, N.pos, ref S[4916]), N.copy, ref S[4917], J.Get(self, N.home, ref S[4918]));
_ = J.Set(self, N.yaw, ref S[4919], 0d);
_ = J.Set(self, N.shotT, ref S[4920], 2.5d);
_ = J.Set(self, N.ringT, ref S[4921], 6d);
_ = J.Set(self, N.wetK, ref S[4922], 1d);
_ = J.Set(self, N.burnT, ref S[4923], 0d);
_ = J.Set(self, N.tickT, ref S[4924], 0d);
_ = J.Set(self, N.dryT, ref S[4925], 0d);
_ = J.Set(self, N.trough, ref S[4926], M_world.P_148((Val)("tind"), (-26d), 27d, 0d));
_ = J.Set(J.Get(self, N.trough, ref S[4934]), N.y, ref S[4935], M_world.groundAt_145(J.Xn(J.Get(self, N.trough, ref S[4928]), ref S[4929]), J.Zn(J.Get(self, N.trough, ref S[4930]), ref S[4931]), (J.Yn(J.Get(self, N.trough, ref S[4932]), ref S[4933]) + 6d)));
Val L_748(double c_754) => M_shaders.patchLit_16((Val)new Three.MeshLambertMaterial(J.O(L11, c_754, true)));
_ = J.Set(self, N.strawM, ref S[4936], M_beasts.skin_7(J.O(L2, 9075788d)));
_ = J.Set(self, N.sackM, ref S[4937], M_beasts.skin_7(default(Val)));
Val wood_749 = L_748(6965808d);
Val add_750(Val par_755, Val geo_756, Val mat_757, double x_758, double y_759, double z_760) { Val m_761 = (Val)new Three.Mesh(geo_756, mat_757);
_ = J.M(J.Get(m_761, N.position, ref S[4938]), N.set, ref S[4939], x_758, y_759, z_760);
_ = J.Set(m_761, N.castShadow, ref S[4940], true);
_ = J.M(par_755, N.add, ref S[4941], m_761);
return m_761;
}
Val b_751 = J.Set(self, N.body, ref S[4942], (Val)new Three.Group());
_ = J.M(J.Get(self, N.obj, ref S[4943]), N.add, ref S[4944], b_751);
_ = J.M(M_beasts.BEASTS_24, N.haywarden, ref S[4945], b_751, J.Get(self, N.strawM, ref S[4946]), J.Get(self, N.sackM, ref S[4947]));
_ = J.Set(self, N.glow, ref S[4948], M_fx.glowSprite_24((Val)(16742944d), 0.01d, 0.9d));
_ = J.Set(J.Get(J.Get(self, N.glow, ref S[4951]), N.position, ref S[4952]), N.y, ref S[4953], 4d);
_ = J.M(b_751, N.add, ref S[4954], J.Get(self, N.glow, ref S[4955]));
Val tr_752 = J.Set(self, N.troughM, ref S[4956], lvl_34((Val)new Three.Group(), (Val)("tind")));
_ = J.M(J.Get(tr_752, N.position, ref S[4957]), N.copy, ref S[4958], J.Get(self, N.trough, ref S[4959]));
_ = J.M(J.Get(G_747, N.scene, ref S[4960]), N.add, ref S[4961], tr_752);
_ = add_750(tr_752, (Val)new Three.BoxGeometry(3.4d, 0.9d, 1.6d), wood_749, 0d, 0.45d, 0d);
Val wm_753 = (Val)new Three.Mesh((Val)new Three.PlaneGeometry(3d, 1.2d), M_shaders.patchLit_16((Val)new Three.MeshLambertMaterial(J.O(L2, 4885176d))));
_ = J.Set(J.Get(wm_753, N.rotation, ref S[4963]), N.x, ref S[4964], ((-Math.PI) / 2d));
_ = J.Set(J.Get(wm_753, N.position, ref S[4966]), N.y, ref S[4967], 0.82d);
_ = J.M(tr_752, N.add, ref S[4968], wm_753);
_ = J.M(self, N.sleepPose, ref S[4969]);
return default(Val);
}
public static Val Haywarden_56_sleepPose(Val self) { _ = J.M(J.Get(self, N.pos, ref S[4970]), N.copy, ref S[4971], J.Get(self, N.home, ref S[4972]));
_ = J.Set(self, N.yaw, ref S[4973], 0d);
_ = J.Set(self, N.wetK, ref S[4974], 1d);
_ = J.Set(self, N.burnT, ref S[4975], 0d);
_ = J.M(J.Get(J.Get(self, N.obj, ref S[4976]), N.position, ref S[4977]), N.copy, ref S[4978], J.Get(self, N.pos, ref S[4979]));
_ = J.Set(J.Get(J.Get(self, N.obj, ref S[4982]), N.rotation, ref S[4983]), N.y, ref S[4984], 0d);
_ = J.Set(J.Get(self, N.obj, ref S[4987]), N.visible, ref S[4988], !J.T(J.Get(self, N.dead, ref S[4986])));
_ = J.M(self, N.paint, ref S[4989]);
return default(Val);
}
public static Val Haywarden_56_paint(Val self) { double k_762 = ((J.Gn(self, N.burnT, ref S[4991]) > 0d) ? 0d : J.Gn(self, N.wetK, ref S[4992]));
_ = J.M(J.M(J.Get(J.Get(self, N.strawM, ref S[4993]), N.color, ref S[4994]), N.setHex, ref S[4995], 14729312d), N.lerp, ref S[4996], J.M(v3c_57, N.setHex, ref S[4997], 9075788d), k_762);
_ = J.M(J.Get(J.Get(self, N.glow, ref S[4998]), N.scale, ref S[4999]), N.setScalar, ref S[5000], ((J.Gn(self, N.burnT, ref S[5002]) > 0d) ? 7d : 0.01d));
return default(Val);
}
public static Val Haywarden_56_hitSphere(Val self) { return J.M(v3b_31, N.set, ref S[5003], J.X(J.Get(self, N.pos, ref S[5004]), ref S[5005]), (J.Yn(J.Get(self, N.pos, ref S[5006]), ref S[5007]) + 3.8d), J.Z(J.Get(self, N.pos, ref S[5008]), ref S[5009]));
}
public static Val Haywarden_56_ignite(Val self) { Val G_763 = J.Get(self, N.G, ref S[5010]);
if ((J.Gn(self, N.burnT, ref S[5012]) > 0d)) { return default(Val);
}
_ = J.Set(self, N.wetK, ref S[5013], 0d);
_ = J.Set(self, N.burnT, ref S[5014], 7d);
_ = J.Set(self, N.tickT, ref S[5015], 0.4d);
_ = J.Set(self, N.took, ref S[5016], 0d);
_ = M_audio.sfx_20((Val)("brazier"), default(Val));
_ = M_fx.burst_22(J.M(J.M(self, N.hitSphere, ref S[5017]), N.clone, ref S[5018]), J.O(L1, 50d, 16747056d, 8d, 0.8d, 0.6d, 3d));
_ = J.M(J.Get(G_763, N.ui, ref S[5019]), N.hint, ref S[5020], "It is alight! Anything hurts it now.", 3d);
return default(Val);
}
public static Val Haywarden_56_douse(Val self, Val by_764) { Val G_765 = J.Get(self, N.G, ref S[5021]);
_ = J.Set(self, N.burnT, ref S[5022], 0d);
_ = J.Set(self, N.wetK, ref S[5023], 1d);
_ = J.Set(self, N.took, ref S[5024], 0d);
_ = J.Set(self, N.soakT, ref S[5025], 3d);
_ = M_audio.sfx_20((Val)("splash"), default(Val));
_ = M_fx.burst_22(J.M(J.M(self, N.hitSphere, ref S[5026]), N.clone, ref S[5027]), J.O(L1, 40d, 13162728d, 6d, 0.8d, 0.6d, 3d));
if (J.Eq(by_764, (Val)("trough"))) { _ = J.M(J.Get(G_765, N.ui, ref S[5028]), N.hint, ref S[5029], "It soaks itself in its trough. Dry it again.", 3d);
}
return default(Val);
}
public static Val Haywarden_56_close(Val self) { _ = J.Set(self, N.burnT, ref S[5031], Lib.Min(J.Gn(self, N.burnT, ref S[5030]), 0.05d));
return default(Val);
}
public static Val Haywarden_56_update(Val self, Val dt_766) { if (!J.T(J.M(self, N.tick, ref S[5032], dt_766))) { return default(Val);
}
Val G_767 = J.Get(self, N.G, ref S[5033]);
Val pl_768 = J.Get(G_767, N.player, ref S[5034]);
Val p_769 = J.Get(self, N.pos, ref S[5035]);
Val T_770 = J.Get(G_767, N.tind, ref S[5036]);
Val toP_771 = J.M(v3_30, N.set, ref S[5037], (J.Xn(J.Get(pl_768, N.pos, ref S[5038]), ref S[5039]) - J.Xn(p_769, ref S[5040])), 0d, (J.Zn(J.Get(pl_768, N.pos, ref S[5041]), ref S[5042]) - J.Zn(p_769, ref S[5043])));
double dP_772 = (J.T(out double t254, J.N(J.M(toP_771, N.length, ref S[5044]))) ? t254 : 1d);
if ((J.Gn(self, N.burnT, ref S[5046]) > 0d)) { _ = J.Set(self, N.burnT, ref S[5048], (J.Gn(self, N.burnT, ref S[5047]) - J.N(dt_766)));
Val tt_773 = J.M(v3b_31, N.set, ref S[5049], (J.Xn(J.Get(self, N.trough, ref S[5050]), ref S[5051]) - J.Xn(p_769, ref S[5052])), 0d, (J.Zn(J.Get(self, N.trough, ref S[5053]), ref S[5054]) - J.Zn(p_769, ref S[5055])));
double dT_774 = (J.T(out double t255, J.N(J.M(tt_773, N.length, ref S[5056]))) ? t255 : 1d);
_ = J.Set(self, N.yaw, ref S[5064], (J.Gn(self, N.yaw, ref S[5057]) + (Lib.Atan2(Lib.Sin((Lib.Atan2(J.Xn(tt_773, ref S[5058]), J.Zn(tt_773, ref S[5059])) - J.Gn(self, N.yaw, ref S[5060]))), Lib.Cos((Lib.Atan2(J.Xn(tt_773, ref S[5061]), J.Zn(tt_773, ref S[5062])) - J.Gn(self, N.yaw, ref S[5063])))) * Lib.Min(1d, (J.N(dt_766) * 4d)))));
if ((dT_774 > 1.8d)) { _ = J.Set(p_769, N.x, ref S[5067], (J.Xn(p_769, ref S[5065]) + (((J.Xn(tt_773, ref S[5066]) / dT_774) * 3.2d) * J.N(dt_766))));
_ = J.Set(p_769, N.z, ref S[5070], (J.Zn(p_769, ref S[5068]) + (((J.Zn(tt_773, ref S[5069]) / dT_774) * 3.2d) * J.N(dt_766))));
_ = J.Set(p_769, N.y, ref S[5074], M_world.groundAt_145(J.Xn(p_769, ref S[5071]), J.Zn(p_769, ref S[5072]), (J.Yn(p_769, ref S[5073]) + 2d)));
}
if ((J.Set(self, N.tickT, ref S[5078], (J.Gn(self, N.tickT, ref S[5077]) - J.N(dt_766))) <= 0d)) { _ = J.Set(self, N.tickT, ref S[5079], 1.4d);
_ = J.M(self, N.hurt, ref S[5080], 1d, J.M(J.M(self, N.hitSphere, ref S[5081]), N.clone, ref S[5082]));
}
if (J.NN(out Val t256, T_770)) { _ = J.M(t256, N.igniteAt, ref S[5083], p_769, 2.4d); }
if ((Lib.Random() < (J.N(dt_766) * 40d))) { _ = M_fx.spawn_19(J.M(v3_30, N.set, ref S[5084], (J.Xn(p_769, ref S[5085]) + ((Lib.Random() - 0.5d) * 2d)), ((J.Yn(p_769, ref S[5086]) + 2d) + (Lib.Random() * 4d)), (J.Zn(p_769, ref S[5087]) + ((Lib.Random() - 0.5d) * 2d))), J.O(L5, 0d, 4d, 0d), J.O(L6, ((Lib.Random() < 0.5d) ? 16756800d : 16736288d), 0.6d, 0.6d));
}
if ((!J.T(J.Get(self, N.dead, ref S[5088])) && ((dT_774 < 1.9d) || (J.Gn(self, N.burnT, ref S[5090]) <= 0d)))) { _ = J.M(self, N.douse, ref S[5091], "trough");
}
} else { double d_775 = (Lib.Atan2(J.Xn(toP_771, ref S[5092]), J.Zn(toP_771, ref S[5093])) - J.Gn(self, N.yaw, ref S[5094]));
_ = (d_775 = Lib.Atan2(Lib.Sin(d_775), Lib.Cos(d_775)));
_ = J.Set(self, N.yaw, ref S[5096], (J.Gn(self, N.yaw, ref S[5095]) + Lib.Max(((-2d) * J.N(dt_766)), Lib.Min((2d * J.N(dt_766)), d_775))));
if ((dP_772 > 4.5d)) { double nx_776 = (J.Xn(p_769, ref S[5097]) + (((J.Xn(toP_771, ref S[5098]) / dP_772) * 1.6d) * J.N(dt_766)));
double nz_777 = (J.Zn(p_769, ref S[5099]) + (((J.Zn(toP_771, ref S[5100]) / dP_772) * 1.6d) * J.N(dt_766)));
double gy_778 = M_world.groundAt_145(nx_776, nz_777, (J.Yn(p_769, ref S[5101]) + 2d));
if (((gy_778 > (J.Yn(p_769, ref S[5103]) - 2d)) && (Lib.Hypot((nx_776 - J.Xn(J.Get(self, N.home, ref S[5108]), ref S[5109])), (nz_777 - J.Zn(J.Get(self, N.home, ref S[5110]), ref S[5111]))) < 12d))) { _ = J.Set(p_769, N.x, ref S[5112], nx_776);
_ = J.Set(p_769, N.z, ref S[5113], nz_777);
_ = J.Set(p_769, N.y, ref S[5114], gy_778);
}
}
if (((J.Set(self, N.soakT, ref S[5118], ((J.T(out double t258, J.Gn(self, N.soakT, ref S[5117])) ? t258 : 0d) - J.N(dt_766))) <= 0d) && J.T((J.NN(out Val t259, T_770) ? J.M(t259, N.burningAt, ref S[5119], p_769, 2.2d) : default(Val))))) { _ = J.M(G_767, N.hintOnce, ref S[5120], "tind-guard-fire", "The grass fire dries it and lights it at once!", 4d);
_ = J.M(self, N.ignite, ref S[5121]);
} else { if ((J.Set(self, N.shotT, ref S[5125], (J.Gn(self, N.shotT, ref S[5124]) - J.N(dt_766))) <= 0d)) { _ = J.Set(self, N.shotT, ref S[5126], 2.4d);
Val f_779 = J.M(v3b_31, N.set, ref S[5127], Lib.Sin(J.Gn(self, N.yaw, ref S[5128])), 0d, Lib.Cos(J.Gn(self, N.yaw, ref S[5129])));
_ = J.M(self, N.shoot, ref S[5130], (Val)new Three.Vector3((J.Xn(p_769, ref S[5131]) + (J.Xn(f_779, ref S[5132]) * 2d)), (J.Yn(p_769, ref S[5133]) + 5d), (J.Zn(p_769, ref S[5134]) + (J.Zn(f_779, ref S[5135]) * 2d))), (Val)new Three.Vector3((J.Xn(J.Get(pl_768, N.pos, ref S[5136]), ref S[5137]) + (J.Xn(J.Get(pl_768, N.vel, ref S[5138]), ref S[5139]) * 0.4d)), (J.Yn(J.Get(pl_768, N.pos, ref S[5140]), ref S[5141]) + 0.8d), (J.Zn(J.Get(pl_768, N.pos, ref S[5142]), ref S[5143]) + (J.Zn(J.Get(pl_768, N.vel, ref S[5144]), ref S[5145]) * 0.4d))), 15d, 6967344d, 0.35d);
}
if ((J.Set(self, N.ringT, ref S[5149], (J.N(J.Get(self, N.ringT, ref S[5148])) - J.N(dt_766))) <= 0d)) { _ = J.Set(self, N.ringT, ref S[5150], ((dP_772 < 9d) ? 4.5d : 7d));
_ = J.M(self, N.ringOut, ref S[5151], J.M(p_769, N.clone, ref S[5152]), 9072704d, 8d);
}
if ((((J.Gn(self, N.wetK, ref S[5154]) < 1d) && (J.Set(self, N.dryT, ref S[5158], (J.Gn(self, N.dryT, ref S[5157]) - J.N(dt_766))) <= 0d)) && (J.Gn(self, N.wetK, ref S[5160]) > 0d))) { _ = J.Set(self, N.wetK, ref S[5162], Lib.Min(1d, (J.Gn(self, N.wetK, ref S[5161]) + (J.N(dt_766) * 0.04d))));
}
}
if ((Lib.Random() < ((J.N(dt_766) * 8d) * J.Gn(self, N.wetK, ref S[5164])))) { _ = M_fx.spawn_19(J.M(v3_30, N.set, ref S[5165], (J.Xn(p_769, ref S[5166]) + ((Lib.Random() - 0.5d) * 2.4d)), ((J.Yn(p_769, ref S[5167]) + 3d) + (Lib.Random() * 2d)), (J.Zn(p_769, ref S[5168]) + ((Lib.Random() - 0.5d) * 2.4d))), J.O(L5, 0d, (-3d), 0d), J.O(L6, 10141920d, 0.5d, 0.25d));
}
}
_ = J.M(self, N.paint, ref S[5169]);
_ = J.Set(J.Get(J.Get(self, N.body, ref S[5177]), N.rotation, ref S[5178]), N.z, ref S[5179], (Lib.Sin((J.N(J.Get(self, N.t, ref S[5172])) * ((J.Gn(self, N.burnT, ref S[5174]) > 0d) ? 9d : 1.5d))) * ((J.Gn(self, N.burnT, ref S[5176]) > 0d) ? 0.12d : 0.05d)));
_ = J.M(J.Get(J.Get(self, N.obj, ref S[5180]), N.position, ref S[5181]), N.copy, ref S[5182], p_769);
_ = J.Set(J.Get(J.Get(self, N.obj, ref S[5186]), N.rotation, ref S[5187]), N.y, ref S[5188], J.Get(self, N.yaw, ref S[5185]));
_ = J.M(self, N.touch, ref S[5189], 1.9d, 7d);
return default(Val);
}
public static Val Haywarden_56_fireAt(Val self, Val pos_780, Val r_781) { if ((!J.T(J.Get(self, N.awake, ref S[5190])) || (J.N(J.M(pos_780, N.distanceTo, ref S[5193], J.M(self, N.hitSphere, ref S[5194]))) > J.N(J.Add((Val)(2.8d), r_781))))) { return (Val)(false);
}
if ((J.Gn(self, N.burnT, ref S[5196]) > 0d)) { _ = J.M(self, N.hurt, ref S[5197], 2d, J.M(pos_780, N.clone, ref S[5198]));
} else if ((J.Gn(self, N.wetK, ref S[5200]) > 0.05d)) { _ = J.M(self, N.clang, ref S[5201], J.M(pos_780, N.clone, ref S[5202]));
_ = M_fx.burst_22(J.M(pos_780, N.clone, ref S[5203]), J.O(L1, 12d, 14213352d, 3d, 0.7d, 0.6d, 2d));
_ = J.M(J.Get(self, N.G, ref S[5204]), N.hintOnce, ref S[5205], "tind-guard-wet", "It hisses: the straw is soaked through. Dry it first.", 5d);
} else { _ = J.M(self, N.ignite, ref S[5206]);
_ = J.M(self, N.hurt, ref S[5207], 1d, J.M(pos_780, N.clone, ref S[5208]));
}

return (Val)(true);
}
public static Val Haywarden_56_waterAt(Val self, Val pos_782, Val r_783) { if ((!J.T(J.Get(self, N.awake, ref S[5209])) || (J.N(J.M(pos_782, N.distanceTo, ref S[5212], J.M(self, N.hitSphere, ref S[5213]))) > J.N(J.Add((Val)(2.8d), r_783))))) { return (Val)(false);
}
if ((J.Gn(self, N.burnT, ref S[5215]) > 0d)) { _ = J.M(self, N.douse, ref S[5216]);
_ = J.M(J.Get(J.Get(self, N.G, ref S[5217]), N.ui, ref S[5218]), N.hint, ref S[5219], "You put it out, and soaked it again.", 3d);
} else { _ = J.Set(self, N.wetK, ref S[5220], 1d);
_ = J.M(self, N.clang, ref S[5221], J.M(pos_782, N.clone, ref S[5222]));
}
return (Val)(true);
}
public static Val Haywarden_56_gust(Val self, Val pl_784, Val f_785) { if ((!J.T(J.Get(self, N.awake, ref S[5223])) || (J.Gn(self, N.burnT, ref S[5225]) > 0d))) { return default(Val);
}
double dx_786 = (J.Xn(J.Get(self, N.pos, ref S[5226]), ref S[5227]) - J.Xn(J.Get(pl_784, N.pos, ref S[5228]), ref S[5229]));
double dz_787 = (J.Zn(J.Get(self, N.pos, ref S[5230]), ref S[5231]) - J.Zn(J.Get(pl_784, N.pos, ref S[5232]), ref S[5233]));
double d_788 = Lib.Hypot(dx_786, dz_787);
double reach_789 = (J.T((J.NN(out Val t262, J.Get(J.Get(J.Get(self, N.G, ref S[5234]), N.state, ref S[5235]), N.evo, ref S[5236])) ? J.Get(t262, N.gale, ref S[5237]) : default(Val))) ? 16d : 12d);
if (((d_788 > reach_789) || ((d_788 > 3d) && ((((dx_786 * J.Xn(f_785, ref S[5240])) + (dz_787 * J.Zn(f_785, ref S[5241]))) / d_788) < 0.5d)))) { return default(Val);
}
_ = J.Set(self, N.wetK, ref S[5243], Lib.Max(0d, (J.Gn(self, N.wetK, ref S[5242]) - 0.34d)));
_ = J.Set(self, N.dryT, ref S[5244], 4d);
_ = M_fx.burst_22(J.M(J.M(self, N.hitSphere, ref S[5245]), N.clone, ref S[5246]), J.O(L0, 24d, 13162728d, 6d, 0.6d, 0.5d));
if ((J.Gn(self, N.wetK, ref S[5248]) <= 0.01d)) { _ = J.Set(self, N.wetK, ref S[5249], 0d);
_ = J.M(J.Get(J.Get(self, N.G, ref S[5250]), N.ui, ref S[5251]), N.hint, ref S[5252], "Dry as tinder. Now fire!", 3d);
} else { _ = J.M(J.Get(J.Get(self, N.G, ref S[5253]), N.ui, ref S[5254]), N.hint, ref S[5255], "The wind dries its straw a little.", 2d);
}
return default(Val);
}
public static Val Haywarden_56_pound(Val self, Val p_790) { if (((J.T(J.Get(self, N.awake, ref S[5256])) && (J.Gn(self, N.burnT, ref S[5258]) > 0d)) && (Lib.Hypot((J.Xn(p_790, ref S[5265]) - J.Xn(J.Get(self, N.pos, ref S[5266]), ref S[5267])), (J.Zn(p_790, ref S[5268]) - J.Zn(J.Get(self, N.pos, ref S[5269]), ref S[5270]))) < 3.8d))) { _ = J.M(self, N.hurt, ref S[5271], 1d, p_790);
}
return default(Val);
}
public static Val Haywarden_56_solidHit(Val self, Val pos_791) { return (J.T(out Val t263, J.Get(self, N.awake, ref S[5272])) ? (Val)((J.N(J.M(pos_791, N.distanceTo, ref S[5275], J.M(self, N.hitSphere, ref S[5276]))) < 2d)) : t263);
}
public static Val Haywarden_56_targets(Val self, Val consider_792, Val wantFire_793, Val wantWater_794) { if (!J.T(J.Get(self, N.awake, ref S[5277]))) { return default(Val);
}
Val k_795 = J.Get(J.Get(J.Get(self, N.G, ref S[5278]), N.spells, ref S[5279]), N.kind, ref S[5280]);
if (((J.T(wantFire_793) || J.Eq(k_795, (Val)("ember"))) && ((J.Gn(self, N.wetK, ref S[5282]) <= 0.05d) || (J.Gn(self, N.burnT, ref S[5284]) > 0d)))) { _ = J.C(consider_792, J.M(J.M(self, N.hitSphere, ref S[5285]), N.clone, ref S[5286]), 0.5d);
} else if ((((!J.T(wantFire_793) && !J.T(wantWater_794)) && J.Eq(k_795, (Val)("gale"))) && (J.Gn(self, N.wetK, ref S[5288]) > 0.05d))) { _ = J.C(consider_792, J.M(J.M(self, N.hitSphere, ref S[5289]), N.clone, ref S[5290]), 0.5d);
}

return default(Val);
}
public static Val Gloamhound_60_ctor(Val self, Val G_796) { Val head_803 = default(Val);
_ = Guardian_35_ctor(self, G_796, "wool", "the Gloamhound", "wool", 9d, 3d);
_ = J.Set(self, N.heartKey, ref S[5291], "heart27");
_ = J.Set(self, N.intro, ref S[5292], "It hunts the flock in the dark");
_ = J.Set(self, N.hint, ref S[5293], "Its gloom turns every blow. It fears the lumbs' light: bring three of them close round it (water at its feet draws them).");
_ = J.Set(self, N.home, ref S[5298], M_world.P_148((Val)("wool"), J.Xn(J.Get(M_world.WO_93, N.guard, ref S[5294]), ref S[5295]), J.Zn(J.Get(M_world.WO_93, N.guard, ref S[5296]), ref S[5297]), 0d));
_ = J.M(J.Get(self, N.pos, ref S[5299]), N.copy, ref S[5300], J.Get(self, N.home, ref S[5301]));
_ = J.Set(self, N.dazT, ref S[5302], 0d);
_ = J.Set(self, N.coolT, ref S[5303], 0d);
_ = J.Set(self, N.howlT, ref S[5304], 0d);
_ = J.Set(self, N.shotT, ref S[5305], 2.6d);
_ = J.Set(self, N.yaw, ref S[5306], 0d);
_ = J.Set(self, N.step, ref S[5307], 0d);
Val L_797(double c_804) => M_shaders.patchLit_16((Val)new Three.MeshLambertMaterial(J.O(L11, c_804, true)));
Val fur_798 = M_entities.gloomMat_58(J.O(L10, 2761024d, 1314340d));
Val dark_799 = L_797(1709602d);
Val add_800(Val par_805, Val geo_806, Val mat_807, double x_808, double y_809, double z_810) { Val m_811 = (Val)new Three.Mesh(geo_806, mat_807);
_ = J.M(J.Get(m_811, N.position, ref S[5308]), N.set, ref S[5309], x_808, y_809, z_810);
_ = J.Set(m_811, N.castShadow, ref S[5310], true);
_ = J.M(par_805, N.add, ref S[5311], m_811);
return m_811;
}
Val o_801 = J.Get(self, N.obj, ref S[5312]);
Val b_802 = J.Set(self, N.body, ref S[5313], (Val)new Three.Group());
_ = J.M(o_801, N.add, ref S[5314], b_802);
_ = J.M(J.Get(add_800(b_802, M_entities.sootGeo_59(1.6d, J.A(J.A(1.57d, 0.55d, 0.9d, 0.42d), J.A(1.57d, 0d, 1.1d, 0.42d), J.A(4.71d, 0.6d, 0.9d, 0.42d), J.A(0.5d, 0.85d, 0.5d, 0.4d), J.A(2.6d, 0.85d, 0.5d, 0.4d)), 0.95d), fur_798, 0d, 2.4d, 0d), N.scale, ref S[5315]), N.set, ref S[5316], 1d, 0.8d, 1.7d);
head_803 = J.Set(self, N.head, ref S[5317], (Val)new Three.Group());
_ = J.M(J.Get(head_803, N.position, ref S[5318]), N.set, ref S[5319], 0d, 3.2d, 2.6d);
_ = J.M(b_802, N.add, ref S[5320], head_803);
_ = J.M(J.Get(add_800(head_803, (Val)new Three.IcosahedronGeometry(0.95d, 1d), fur_798, 0d, 0d, 0d), N.scale, ref S[5321]), N.set, ref S[5322], 1d, 0.9d, 1.1d);
_ = add_800(head_803, (Val)new Three.BoxGeometry(0.7d, 0.55d, 1.2d), fur_798, 0d, (-0.25d), 0.9d);
{ Arr t264 = (kept139 ??= J.It(J.A((-1d), 1d))); for (int it264 = 0; it264 < t264.n; it264++) { Val e_812 = t264.a[it264];
{ _ = J.Set(J.Get(add_800(head_803, (Val)new Three.ConeGeometry(0.28d, 0.8d, 4d), fur_798, (J.N(e_812) * 0.5d), 0.85d, (-0.1d)), N.rotation, ref S[5324]), N.z, ref S[5325], ((-J.N(e_812)) * 0.25d));
} } }
_ = J.Set(self, N.eyes, ref S[5327], J.M(J.A((-1d), 1d), N.map, ref S[5326], J.F1((_267, e_813) => add_800(head_803, M_entities.sulkEye_60(0.22d, e_813, 0.25d, 0.45d), (Val)new Three.MeshBasicMaterial(J.O(L2, 11569919d)), (J.N(e_813) * 0.38d), 0.2d, 0.86d))));
_ = J.Set(self, N.legs, ref S[5328], J.A());
{ Arr t266 = (kept140 ??= J.It(J.A(J.A((-0.8d), 1.4d), J.A(0.8d, 1.4d), J.A((-0.8d), (-1.4d)), J.A(0.8d, (-1.4d))))); for (int it266 = 0; it266 < t266.n; it266++) { Val x_814 = J.At(t266.a[it266], 0d);
Val z_815 = J.At(t266.a[it266], 1d);
{ Val g_816 = (Val)new Three.Group();
_ = J.M(J.Get(g_816, N.position, ref S[5329]), N.set, ref S[5330], x_814, 2d, z_815);
_ = J.M(b_802, N.add, ref S[5331], g_816);
_ = add_800(g_816, (Val)new Three.CylinderGeometry(0.22d, 0.16d, 2d, 5d), dark_799, 0d, (-1d), 0d);
_ = J.M(J.Get(self, N.legs, ref S[5332]), N.push, ref S[5333], g_816);
} } }
_ = J.Set(self, N.tail, ref S[5334], add_800(b_802, (Val)new Three.ConeGeometry(0.35d, 2.2d, 5d), fur_798, 0d, 2.6d, (-2.8d)));
_ = J.Set(J.Get(J.Get(self, N.tail, ref S[5337]), N.rotation, ref S[5338]), N.x, ref S[5339], (-2.2d));
_ = J.Set(self, N.shroud, ref S[5340], M_fx.glowSprite_24((Val)(3811930d), 9d, 0.55d));
_ = J.Set(J.Get(J.Get(self, N.shroud, ref S[5343]), N.position, ref S[5344]), N.y, ref S[5345], 2.6d);
_ = J.Set(J.Get(J.Get(self, N.shroud, ref S[5348]), N.material, ref S[5349]), N.blending, ref S[5350], Three.NormalBlending);
_ = J.M(o_801, N.add, ref S[5351], J.Get(self, N.shroud, ref S[5352]));
_ = J.M(self, N.sleepPose, ref S[5353]);
return default(Val);
}
public static Val Gloamhound_60_get_dazzled(Val self) { return (J.T(out Val t270, J.Get(self, N.awake, ref S[5354])) ? (Val)((J.Gn(self, N.dazT, ref S[5356]) > 0d)) : t270);
}
public static Val Gloamhound_60_lumbsNear(Val self, Val r_817) { Val W_818 = J.Get(J.Get(self, N.G, ref S[5357]), N.wool, ref S[5358]);
if (!J.T(W_818)) { return (Val)(0d);
}
double n_819 = 0d;
{ Arr t271 = J.It(J.Get(W_818, N.lumbs, ref S[5359])); for (int it271 = 0; it271 < t271.n; it271++) { Val l_820 = t271.a[it271];
{ if (((!J.T(J.Get(l_820, N.@float, ref S[5360])) && (Lib.Hypot((J.Xn(J.Get(l_820, N.pos, ref S[5369]), ref S[5370]) - J.Xn(J.Get(self, N.pos, ref S[5371]), ref S[5372])), (J.Zn(J.Get(l_820, N.pos, ref S[5373]), ref S[5374]) - J.Zn(J.Get(self, N.pos, ref S[5375]), ref S[5376]))) < J.N(r_817))) && (Math.Abs((J.Yn(J.Get(l_820, N.pos, ref S[5381]), ref S[5382]) - J.Yn(J.Get(self, N.pos, ref S[5383]), ref S[5384]))) < 3d))) { n_819++;
}
} } }
return (Val)(n_819);
}
public static Val Gloamhound_60_scares(Val self, Val p_821) { return (J.T(out Val t272, (J.T(out Val t273, J.Get(self, N.awake, ref S[5385])) ? (Val)((J.Gn(self, N.howlT, ref S[5387]) > 0d)) : t273)) ? (Val)((Lib.Hypot((J.Xn(p_821, ref S[5394]) - J.Xn(J.Get(self, N.pos, ref S[5395]), ref S[5396])), (J.Zn(p_821, ref S[5397]) - J.Zn(J.Get(self, N.pos, ref S[5398]), ref S[5399]))) < 12d)) : t272);
}
public static Val Gloamhound_60_sleepPose(Val self) { _ = J.M(J.Get(self, N.pos, ref S[5400]), N.copy, ref S[5401], J.Get(self, N.home, ref S[5402]));
_ = J.Set(self, N.dazT, ref S[5403], 0d);
_ = J.Set(self, N.coolT, ref S[5404], 0d);
_ = J.Set(self, N.howlT, ref S[5405], 0d);
_ = J.M(J.Get(J.Get(self, N.obj, ref S[5406]), N.position, ref S[5407]), N.copy, ref S[5408], J.Get(self, N.pos, ref S[5409]));
_ = J.Set(J.Get(self, N.obj, ref S[5412]), N.visible, ref S[5413], !J.T(J.Get(self, N.dead, ref S[5411])));
if (J.T(J.Get(self, N.body, ref S[5414]))) { _ = J.Set(J.Get(J.Get(self, N.body, ref S[5417]), N.rotation, ref S[5418]), N.x, ref S[5419], 0d);
_ = J.Set(J.Get(J.Get(self, N.body, ref S[5422]), N.position, ref S[5423]), N.y, ref S[5424], (-1d));
_ = J.Set(J.Get(self, N.shroud, ref S[5426]), N.visible, ref S[5427], true);
}
return default(Val);
}
public static Val Gloamhound_60_hitSphere(Val self) { return J.M(v3b_31, N.set, ref S[5428], J.X(J.Get(self, N.pos, ref S[5429]), ref S[5430]), (J.Yn(J.Get(self, N.pos, ref S[5431]), ref S[5432]) + 2.6d), J.Z(J.Get(self, N.pos, ref S[5433]), ref S[5434]));
}
public static Val Gloamhound_60_close(Val self) { _ = J.M(self, N.howl, ref S[5435]);
return default(Val);
}
public static Val Gloamhound_60_howl(Val self) { Val G_822 = J.Get(self, N.G, ref S[5436]);
_ = J.Set(self, N.dazT, ref S[5437], 0d);
_ = J.Set(self, N.took, ref S[5438], 0d);
_ = J.Set(self, N.coolT, ref S[5439], 3d);
_ = J.Set(self, N.howlT, ref S[5440], 0.8d);
if (J.NN(out Val t278, J.Get(G_822, N.wool, ref S[5441]))) { _ = J.M(t278, N.scare, ref S[5442], J.Get(self, N.pos, ref S[5443]), 12d, 1.2d); }
_ = J.M(self, N.ringOut, ref S[5444], J.M(J.Get(self, N.pos, ref S[5445]), N.clone, ref S[5446]), 9071359d, 9d);
_ = M_audio.sfx_20((Val)("thunder"), default(Val));
_ = J.M(G_822, N.shake, ref S[5447], 0.5d);
_ = M_input.rumble_8(0.8d, 0.5d, 400d);
_ = J.M(J.Get(G_822, N.ui, ref S[5448]), N.hint, ref S[5449], "It howls, and the flock scatters. Bring them back.", 3d);
return default(Val);
}
public static Val Gloamhound_60_update(Val self, Val dt_823) { if (J.T(J.Get(self, N.dead, ref S[5450]))) { _ = J.Set(J.Get(self, N.obj, ref S[5452]), N.visible, ref S[5453], false);
return default(Val);
}
if (!J.T(J.M(self, N.tick, ref S[5454], dt_823))) { if (J.T(J.Get(self, N.body, ref S[5455]))) { _ = J.Set(J.Get(J.Get(self, N.body, ref S[5458]), N.position, ref S[5459]), N.y, ref S[5460], (-1d));
}
return default(Val);
}
Val G_824 = J.Get(self, N.G, ref S[5461]);
Val pl_825 = J.Get(G_824, N.player, ref S[5462]);
Val p_826 = J.Get(self, N.pos, ref S[5463]);
_ = J.Set(self, N.coolT, ref S[5465], (J.Gn(self, N.coolT, ref S[5464]) - J.N(dt_823)));
_ = J.Set(self, N.howlT, ref S[5467], (J.Gn(self, N.howlT, ref S[5466]) - J.N(dt_823)));
_ = J.Set(J.Tmp(out Val t281, J.Get(J.Get(self, N.body, ref S[5468]), N.position, ref S[5469])), N.y, ref S[5474], (J.Yn(t281, ref S[5470]) + ((0d - J.Yn(J.Get(J.Get(self, N.body, ref S[5471]), N.position, ref S[5472]), ref S[5473])) * Lib.Min(1d, (J.N(dt_823) * 4d)))));
double near_827 = J.N(J.M(self, N.lumbsNear, ref S[5475], 5d));
bool fear_828 = (J.N(J.M(self, N.lumbsNear, ref S[5477], 10d)) > 0d);
if ((((J.Gn(self, N.dazT, ref S[5479]) <= 0d) && (J.Gn(self, N.coolT, ref S[5481]) <= 0d)) && (near_827 >= 3d))) { _ = J.Set(self, N.dazT, ref S[5482], HOUND_DAZ_59);
_ = J.Set(self, N.took, ref S[5483], 0d);
_ = M_audio.sfx_20((Val)("chime"), default(Val));
_ = M_fx.burst_22(J.M(J.M(self, N.hitSphere, ref S[5484]), N.clone, ref S[5485]), J.O(L0, 50d, 16773312d, 8d, 0.9d, 0.6d));
_ = J.M(G_824, N.hintOnce, ref S[5486], "wool-guard-open", "The lumbs' light burns its gloom away! Hit it now.", 5d);
}
if ((J.Gn(self, N.dazT, ref S[5488]) > 0d)) { _ = J.Set(self, N.dazT, ref S[5490], (J.Gn(self, N.dazT, ref S[5489]) - J.N(dt_823)));
if ((J.Gn(self, N.dazT, ref S[5492]) <= 0d)) { _ = J.M(self, N.howl, ref S[5493]);
}
}
_ = J.Set(J.Get(self, N.shroud, ref S[5497]), N.visible, ref S[5498], (J.Gn(self, N.dazT, ref S[5496]) <= 0d));
{ Arr t283 = J.It(J.Get(self, N.eyes, ref S[5499])); for (int it283 = 0; it283 < t283.n; it283++) { Val m_839 = t283.a[it283];
{ _ = J.M(J.Get(J.Get(m_839, N.material, ref S[5500]), N.color, ref S[5501]), N.setHex, ref S[5502], ((J.Gn(self, N.dazT, ref S[5504]) > 0d) ? 16769162d : 11569919d));
} } }
double dx_829 = (J.Xn(J.Get(pl_825, N.pos, ref S[5505]), ref S[5506]) - J.Xn(p_826, ref S[5507]));
double dz_830 = (J.Zn(J.Get(pl_825, N.pos, ref S[5508]), ref S[5509]) - J.Zn(p_826, ref S[5510]));
double d_831 = (J.T(out double t284, Lib.Hypot(dx_829, dz_830)) ? t284 : 1d);
double hx_832 = (J.Xn(J.Get(self, N.home, ref S[5511]), ref S[5512]) - J.Xn(p_826, ref S[5513]));
double hz_833 = (J.Zn(J.Get(self, N.home, ref S[5514]), ref S[5515]) - J.Zn(p_826, ref S[5516]));
double hd_834 = Lib.Hypot(hx_832, hz_833);
double vx_835 = 0d;
double vz_836 = 0d;
if (((J.Gn(self, N.dazT, ref S[5518]) <= 0d) && !fear_828)) { if (((d_831 < 18d) && (hd_834 < 14d))) { _ = (vx_835 = ((dx_829 / d_831) * 4.6d));
_ = (vz_836 = ((dz_830 / d_831) * 4.6d));
} else if ((hd_834 > 1d)) { _ = (vx_835 = ((hx_832 / hd_834) * 3d));
_ = (vz_836 = ((hz_833 / hd_834) * 3d));
}

}
if ((d_831 < 3.2d)) { _ = (vx_835 = (vz_836 = 0d));
}
_ = J.Set(p_826, N.x, ref S[5520], (J.Xn(p_826, ref S[5519]) + (vx_835 * J.N(dt_823))));
_ = J.Set(p_826, N.z, ref S[5522], (J.Zn(p_826, ref S[5521]) + (vz_836 * J.N(dt_823))));
double gy_837 = M_world.groundAt_145(J.Xn(p_826, ref S[5523]), J.Zn(p_826, ref S[5524]), (J.Yn(p_826, ref S[5525]) + 3d));
if ((gy_837 > (-double.PositiveInfinity))) { _ = J.Set(p_826, N.y, ref S[5526], gy_837);
}
double want_838 = Lib.Atan2((J.T(out double t285, vx_835) ? t285 : dx_829), (J.T(out double t286, vz_836) ? t286 : dz_830));
_ = J.Set(self, N.yaw, ref S[5530], (J.Gn(self, N.yaw, ref S[5527]) + (Lib.Atan2(Lib.Sin((want_838 - J.Gn(self, N.yaw, ref S[5528]))), Lib.Cos((want_838 - J.Gn(self, N.yaw, ref S[5529])))) * Lib.Min(1d, (J.N(dt_823) * 5d)))));
_ = J.Set(J.Get(J.Get(self, N.obj, ref S[5534]), N.rotation, ref S[5535]), N.y, ref S[5536], J.Get(self, N.yaw, ref S[5533]));
_ = J.Set(self, N.step, ref S[5538], J.Add(J.Get(self, N.step, ref S[5537]), (Val)(((J.N(dt_823) * Lib.Hypot(vx_835, vz_836)) * 1.6d))));
_ = J.M(J.Get(self, N.legs, ref S[5539]), N.forEach, ref S[5540], J.F2((_276, g_840, i_841) => { _ = J.Set(J.Get(g_840, N.rotation, ref S[5543]), N.x, ref S[5544], (Lib.Sin(J.N(J.Add(J.Get(self, N.step, ref S[5542]), (Val)(((J.N(i_841) % 2d) * Math.PI))))) * 0.5d));
return default(Val);
}));
_ = J.Set(J.Get(J.Get(self, N.body, ref S[5549]), N.rotation, ref S[5550]), N.x, ref S[5551], (((J.Gn(self, N.dazT, ref S[5548]) > 0d) || fear_828) ? (-0.18d) : 0d));
_ = J.Set(J.Get(J.Get(self, N.head, ref S[5556]), N.position, ref S[5557]), N.y, ref S[5558], (((J.Gn(self, N.dazT, ref S[5555]) > 0d) || fear_828) ? 2.6d : 3.2d));
_ = J.M(J.Get(J.Get(self, N.obj, ref S[5559]), N.position, ref S[5560]), N.copy, ref S[5561], p_826);
if (((((J.Gn(self, N.dazT, ref S[5563]) <= 0d) && !fear_828) && (d_831 > 6d)) && (J.Set(self, N.shotT, ref S[5567], (J.Gn(self, N.shotT, ref S[5566]) - J.N(dt_823))) <= 0d))) { _ = J.Set(self, N.shotT, ref S[5568], 2.8d);
_ = J.M(self, N.shoot, ref S[5569], (Val)new Three.Vector3(J.X(p_826, ref S[5570]), (J.Yn(p_826, ref S[5571]) + 3.4d), J.Z(p_826, ref S[5572])), (Val)new Three.Vector3((J.Xn(J.Get(pl_825, N.pos, ref S[5573]), ref S[5574]) + (J.Xn(J.Get(pl_825, N.vel, ref S[5575]), ref S[5576]) * 0.4d)), (J.Yn(J.Get(pl_825, N.pos, ref S[5577]), ref S[5578]) + 0.8d), (J.Zn(J.Get(pl_825, N.pos, ref S[5579]), ref S[5580]) + (J.Zn(J.Get(pl_825, N.vel, ref S[5581]), ref S[5582]) * 0.4d))), 15d, 9071359d, 0.3d);
}
if ((J.Gn(self, N.dazT, ref S[5584]) <= 0d)) { _ = J.M(self, N.touch, ref S[5585], 2.8d, 4d);
}
if (((Lib.Random() < (J.N(dt_823) * 8d)) && (J.Gn(self, N.dazT, ref S[5587]) <= 0d))) { _ = M_fx.spawn_19(J.M(v3_30, N.set, ref S[5588], (J.Xn(p_826, ref S[5589]) + ((Lib.Random() - 0.5d) * 3d)), ((J.Yn(p_826, ref S[5590]) + 1d) + (Lib.Random() * 3d)), (J.Zn(p_826, ref S[5591]) + ((Lib.Random() - 0.5d) * 3d))), J.O(L5, 0d, 1d, 0d), J.O(L6, 4864618d, 0.8d, 0.7d));
}
return default(Val);
}
public static Val Gloamhound_60_fireAt(Val self, Val pos_842, Val r_843) { if ((!J.T(J.Get(self, N.awake, ref S[5592])) || (J.N(J.M(pos_842, N.distanceTo, ref S[5595], J.M(self, N.hitSphere, ref S[5596]))) > J.N(J.Add((Val)(2.8d), r_843))))) { return (Val)(false);
}
if ((J.Gn(self, N.dazT, ref S[5598]) > 0d)) { _ = J.M(self, N.hurt, ref S[5599], 1d, J.M(pos_842, N.clone, ref S[5600]));
} else { _ = J.M(self, N.clang, ref S[5601], J.M(pos_842, N.clone, ref S[5602]));
}
return (Val)(true);
}
public static Val Gloamhound_60_waterAt(Val self) { return (Val)(false);
}
public static Val Gloamhound_60_pound(Val self, Val q_844) { if (((J.Gn(self, N.dazT, ref S[5604]) > 0d) && (Lib.Hypot((J.Xn(q_844, ref S[5611]) - J.Xn(J.Get(self, N.pos, ref S[5612]), ref S[5613])), (J.Zn(q_844, ref S[5614]) - J.Zn(J.Get(self, N.pos, ref S[5615]), ref S[5616]))) < 5d))) { _ = J.M(self, N.hurt, ref S[5617], 2d, J.M(q_844, N.clone, ref S[5618]));
}
return default(Val);
}
public static Val Gloamhound_60_solidHit(Val self, Val pos_845) { return (J.T(out Val t291, J.Get(self, N.awake, ref S[5619])) ? (Val)((J.N(J.M(pos_845, N.distanceTo, ref S[5622], J.M(self, N.hitSphere, ref S[5623]))) < 2.4d)) : t291);
}
public static Val Gloamhound_60_targets(Val self, Val consider_846, Val wantFire_847, Val wantWater_848) { if (!J.T(J.Get(self, N.awake, ref S[5624]))) { return default(Val);
}
Val k_849 = J.Get(J.Get(J.Get(self, N.G, ref S[5625]), N.spells, ref S[5626]), N.kind, ref S[5627]);
if (((J.T(wantFire_847) || J.Eq(k_849, (Val)("ember"))) && (J.Gn(self, N.dazT, ref S[5629]) > 0d))) { _ = J.C(consider_846, J.M(J.M(self, N.hitSphere, ref S[5630]), N.clone, ref S[5631]), 0.5d);
}
if (((J.T(wantWater_848) || J.Eq(k_849, (Val)("tide"))) && (J.Gn(self, N.dazT, ref S[5633]) <= 0d))) { Val pl_850 = J.Get(J.Get(J.Get(self, N.G, ref S[5634]), N.player, ref S[5635]), N.pos, ref S[5636]);
Val f_851 = J.M(v3b_31, N.set, ref S[5637], J.X(J.Get(self, N.pos, ref S[5638]), ref S[5639]), (J.Yn(J.Get(self, N.pos, ref S[5640]), ref S[5641]) + 0.3d), J.Z(J.Get(self, N.pos, ref S[5642]), ref S[5643]));
if ((Lib.Hypot((J.Xn(f_851, ref S[5648]) - J.Xn(pl_850, ref S[5649])), (J.Zn(f_851, ref S[5650]) - J.Zn(pl_850, ref S[5651]))) < 14d)) { _ = J.C(consider_846, J.M(J.M(f_851, N.clone, ref S[5652]), N.add, ref S[5653], J.M(J.M(J.M(v3_30, N.set, ref S[5654], (J.Xn(pl_850, ref S[5655]) - J.Xn(f_851, ref S[5656])), 0d, (J.Zn(pl_850, ref S[5657]) - J.Zn(f_851, ref S[5658]))), N.normalize, ref S[5659]), N.multiplyScalar, ref S[5660], 2.4d)), 0.4d);
}
}
return default(Val);
}
public static Val Millwheel_61_ctor(Val self, Val G_852) { Val stone_855 = default(Val);
Val water_857 = default(Val);
_ = Guardian_35_ctor(self, G_852, "weir", "the Millwheel", "weir", 9d, 3d);
_ = J.Set(self, N.heartKey, ref S[5661], "heart26");
_ = J.Set(self, N.intro, ref S[5662], "It turns the water of the whole hill");
_ = J.Set(self, N.hint, ref S[5663], "Its paddles throw off every blow while the water turns it. Dam both of its channels with Terra.");
_ = J.Set(self, N.home, ref S[5668], M_world.P_148((Val)("weir"), J.Xn(J.Get(M_world.WF_92, N.guard, ref S[5664]), ref S[5665]), J.Zn(J.Get(M_world.WF_92, N.guard, ref S[5666]), ref S[5667]), 0d));
_ = J.M(J.Get(self, N.pos, ref S[5669]), N.copy, ref S[5670], J.Get(self, N.home, ref S[5671]));
_ = J.Set(self, N.spin, ref S[5672], 1d);
_ = J.Set(self, N.openT, ref S[5673], 0d);
_ = J.Set(self, N.kick, ref S[5674], 0d);
_ = J.Set(self, N.shotT, ref S[5675], 2.4d);
_ = J.Set(self, N.ringT, ref S[5676], 6d);
_ = J.Set(self, N.ang, ref S[5677], 0d);
Val L_853(double c_860) => M_shaders.patchLit_16((Val)new Three.MeshLambertMaterial(J.O(L11, c_860, true)));
Val wood_854 = L_853(6965802d);
stone_855 = L_853(9080456d);
Val moss_856 = L_853(4880954d);
water_857 = (Val)new Three.MeshLambertMaterial(J.O(L25, 5941480d, 1194586d, true, 0.85d, Three.DoubleSide));
Val add_858(Val par_861, Val geo_862, Val mat_863, double x_864, double y_865, Val z_866) { Val m_867 = (Val)new Three.Mesh(geo_862, mat_863);
_ = J.M(J.Get(m_867, N.position, ref S[5678]), N.set, ref S[5679], x_864, y_865, z_866);
_ = J.Set(m_867, N.castShadow, ref S[5680], true);
_ = J.M(par_861, N.add, ref S[5681], m_867);
return m_867;
}
Val o_859 = J.Get(self, N.obj, ref S[5682]);
_ = J.Set(self, N.wheel, ref S[5683], (Val)new Three.Group());
_ = J.Set(J.Get(J.Get(self, N.wheel, ref S[5686]), N.position, ref S[5687]), N.y, ref S[5688], 4.6d);
_ = J.M(o_859, N.add, ref S[5689], J.Get(self, N.wheel, ref S[5690]));
{ Arr t293 = (kept141 ??= J.It(J.A((-0.9d), 0.9d))); for (int it293 = 0; it293 < t293.n; it293++) { Val zz_868 = t293.a[it293];
{ _ = add_858(J.Get(self, N.wheel, ref S[5691]), (Val)new Three.TorusGeometry(3.4d, 0.22d, 6d, 24d), wood_854, 0d, 0d, zz_868);
} } }
{ double k_869 = 0d;
for (; (k_869 < 12d); k_869++) { { double a_870 = (((k_869 / 12d) * Math.PI) * 2d);
Val pad_871 = add_858(J.Get(self, N.wheel, ref S[5692]), (Val)new Three.BoxGeometry(1.3d, 0.16d, 2d), wood_854, (Lib.Cos(a_870) * 3.5d), (Lib.Sin(a_870) * 3.5d), (Val)(0d));
_ = J.Set(J.Get(pad_871, N.rotation, ref S[5694]), N.z, ref S[5695], a_870);
if (((k_869 % 2d) == 0d)) { Val sp_872 = add_858(J.Get(self, N.wheel, ref S[5696]), (Val)new Three.BoxGeometry(3.4d, 0.18d, 0.18d), wood_854, (Lib.Cos(a_870) * 1.7d), (Lib.Sin(a_870) * 1.7d), (Val)(0d));
_ = J.Set(J.Get(sp_872, N.rotation, ref S[5698]), N.z, ref S[5699], a_870);
}
} } }
_ = J.Set(J.Get(add_858(J.Get(self, N.wheel, ref S[5702]), (Val)new Three.CylinderGeometry(0.9d, 0.9d, 2.2d, 10d), moss_856, 0d, 0d, (Val)(0d)), N.rotation, ref S[5703]), N.x, ref S[5704], (Math.PI / 2d));
_ = J.Set(self, N.eyes, ref S[5705], J.A());
{ Arr t297 = (kept142 ??= J.It(J.A((-1.12d), 1.12d))); for (int it297 = 0; it297 < t297.n; it297++) { Val zz_873 = t297.a[it297];
{ { Arr t298 = (kept143 ??= J.It(J.A((-1d), 1d))); for (int it298 = 0; it298 < t298.n; it298++) { Val e_874 = t298.a[it298];
{ Val m_875 = add_858(o_859, (Val)new Three.SphereGeometry(0.2d, 8d, 6d), (Val)new Three.MeshBasicMaterial(J.O(L2, 10152191d)), (J.N(e_874) * 0.38d), 4.85d, zz_873);
_ = J.M(J.Get(self, N.eyes, ref S[5706]), N.push, ref S[5707], m_875);
} } }
} } }
{ Arr t299 = (kept144 ??= J.It(J.A((-1.5d), 1.5d))); for (int it299 = 0; it299 < t299.n; it299++) { Val zz_876 = t299.a[it299];
{ _ = add_858(o_859, (Val)new Three.BoxGeometry(0.5d, 4.8d, 0.5d), stone_855, 0d, 2.4d, zz_876);
_ = add_858(o_859, (Val)new Three.BoxGeometry(2.6d, 0.5d, 0.6d), stone_855, 0d, 0.25d, zz_876);
} } }
_ = J.Set(self, N.chans, ref S[5770], J.M(J.A((-1d), 1d), N.map, ref S[5708], J.F1((_285, e_877) => { Val loc_878(double x_892, double y_893) => J.M(J.M(J.M(J.Get(self, N.home, ref S[5709]), N.clone, ref S[5710]), N.add, ref S[5711], J.M(v3_30, N.set, ref S[5712], (x_892 * J.N(e_877)), 0d, 0d)), N.setY, ref S[5713], (M_world.groundAt_145((J.Xn(J.Get(self, N.home, ref S[5714]), ref S[5715]) + (x_892 * J.N(e_877))), J.Zn(J.Get(self, N.home, ref S[5716]), ref S[5717]), (J.Yn(J.Get(self, N.home, ref S[5718]), ref S[5719]) + 6d)) + y_893));
Val basin_879 = loc_878(11.5d, 0d);
Val dam_880 = loc_878(8.6d, 0d);
Val tower_881 = loc_878(4.2d, 0d);
Val g_882 = lvl_34((Val)new Three.Group(), (Val)("weir"));
_ = J.M(J.Get(G_852, N.scene, ref S[5720]), N.add, ref S[5721], g_882);
Val b_883 = (Val)new Three.Mesh((Val)new Three.CylinderGeometry(1.5d, 1.7d, 0.8d, 12d), stone_855);
_ = J.M(J.M(J.Get(b_883, N.position, ref S[5722]), N.copy, ref S[5723], basin_879), N.setY, ref S[5724], (J.Yn(basin_879, ref S[5725]) + 0.4d));
_ = J.M(g_882, N.add, ref S[5726], b_883);
Val bw_884 = (Val)new Three.Mesh((Val)new Three.CircleGeometry(1.3d, 12d), water_857);
_ = J.Set(J.Get(bw_884, N.rotation, ref S[5728]), N.x, ref S[5729], ((-Math.PI) / 2d));
_ = J.M(J.M(J.Get(bw_884, N.position, ref S[5730]), N.copy, ref S[5731], basin_879), N.setY, ref S[5732], (J.Yn(basin_879, ref S[5733]) + 0.75d));
_ = J.M(g_882, N.add, ref S[5734], bw_884);
double len_885 = J.N(J.M(basin_879, N.distanceTo, ref S[5735], tower_881));
Val mid_886 = J.M(J.M(basin_879, N.clone, ref S[5736]), N.lerp, ref S[5737], tower_881, 0.5d);
Val tr_887 = (Val)new Three.Mesh((Val)new Three.BoxGeometry(len_885, 0.5d, 1.9d), stone_855);
_ = J.M(J.M(J.Get(tr_887, N.position, ref S[5738]), N.copy, ref S[5739], mid_886), N.setY, ref S[5740], (J.Yn(mid_886, ref S[5741]) + 0.05d));
_ = J.M(g_882, N.add, ref S[5742], tr_887);
Val wm_888 = (Val)new Three.Mesh((Val)new Three.BoxGeometry(len_885, 0.14d, 1.3d), water_857);
_ = J.M(J.M(J.Get(wm_888, N.position, ref S[5743]), N.copy, ref S[5744], mid_886), N.setY, ref S[5745], (J.Yn(mid_886, ref S[5746]) + 0.34d));
_ = J.M(g_882, N.add, ref S[5747], wm_888);
Val tw_889 = (Val)new Three.Mesh((Val)new Three.BoxGeometry(1.6d, 9d, 1.6d), stone_855);
_ = J.M(J.M(J.Get(tw_889, N.position, ref S[5748]), N.copy, ref S[5749], tower_881), N.setY, ref S[5750], (J.Yn(tower_881, ref S[5751]) + 4.5d));
_ = J.M(g_882, N.add, ref S[5752], tw_889);
_ = J.M(M_world.colliders_155, N.push, ref S[5753], J.O(L26, J.X(tower_881, ref S[5754]), J.Z(tower_881, ref S[5755]), 1.1d, (J.Yn(tower_881, ref S[5756]) + 9d)));
Val spout_890 = (Val)new Three.Mesh((Val)new Three.BoxGeometry(2.6d, 0.35d, 1.1d), stone_855);
_ = J.M(J.M(J.Get(spout_890, N.position, ref S[5757]), N.copy, ref S[5758], tower_881), N.add, ref S[5759], J.M(v3_30, N.set, ref S[5760], ((-J.N(e_877)) * 1.6d), 8.7d, 0d));
_ = J.M(g_882, N.add, ref S[5761], spout_890);
Val fall_891 = (Val)new Three.Mesh((Val)new Three.PlaneGeometry(1d, 1.2d), water_857);
_ = J.M(J.M(J.Get(fall_891, N.position, ref S[5762]), N.copy, ref S[5763], tower_881), N.add, ref S[5764], J.M(v3_30, N.set, ref S[5765], ((-J.N(e_877)) * 2.8d), 8d, 0d));
_ = J.Set(J.Get(fall_891, N.rotation, ref S[5767]), N.y, ref S[5768], (Math.PI / 2d));
_ = J.M(g_882, N.add, ref S[5769], fall_891);
return J.O(L27, e_877, basin_879, dam_880, tower_881, wm_888, fall_891, 1d);
})));
{ Arr t302 = (kept145 ??= J.It(J.A((-1.5d), 1.5d))); for (int it302 = 0; it302 < t302.n; it302++) { Val z_894 = t302.a[it302];
{ _ = J.M(M_world.colliders_155, N.push, ref S[5771], J.O(L26, J.X(J.Get(self, N.home, ref S[5772]), ref S[5773]), J.Add(J.Z(J.Get(self, N.home, ref S[5774]), ref S[5775]), z_894), 0.5d, (J.Yn(J.Get(self, N.home, ref S[5776]), ref S[5777]) + 4.8d)));
} } }
_ = J.M(self, N.sleepPose, ref S[5778]);
return default(Val);
}
public static Val Millwheel_61_dammed(Val self, Val c_895) { Val ps_896 = (J.T(out Val t303, (J.NN(out Val t304, J.Get(J.Get(self, N.G, ref S[5779]), N.spells, ref S[5780])) ? J.Get(t304, N.pillars, ref S[5781]) : default(Val))) ? t303 : J.A());
return (J.T(out Val t305, J.M(ps_896, N.find, ref S[5782], J.F1((_288, p_897) => (Val)((((J.Gn(p_897, N.life, ref S[5784]) > 0d) && (Lib.Hypot((J.Xn(p_897, ref S[5792]) - J.Xn(J.Get(c_895, N.dam, ref S[5793]), ref S[5794])), (J.Zn(p_897, ref S[5795]) - J.Zn(J.Get(c_895, N.dam, ref S[5796]), ref S[5797]))) < (J.Gn(p_897, N.r, ref S[5798]) + 0.5d))) && (Math.Abs((J.N(J.Get(p_897, N.@base, ref S[5802])) - J.Yn(J.Get(c_895, N.dam, ref S[5803]), ref S[5804]))) < 3d)))))) ? t305 : Val.Null);
}
public static Val Millwheel_61_get_open(Val self) { return (J.T(out Val t307, J.Get(self, N.awake, ref S[5805])) ? (Val)((J.N(J.Get(self, N.spin, ref S[5807])) < 0.15d)) : t307);
}
public static Val Millwheel_61_sleepPose(Val self) { _ = J.M(J.Get(self, N.pos, ref S[5808]), N.copy, ref S[5809], J.Get(self, N.home, ref S[5810]));
_ = J.Set(self, N.spin, ref S[5811], 1d);
_ = J.Set(self, N.openT, ref S[5812], 0d);
_ = J.Set(self, N.kick, ref S[5813], 0d);
_ = J.M(J.Get(J.Get(self, N.obj, ref S[5814]), N.position, ref S[5815]), N.copy, ref S[5816], J.Get(self, N.pos, ref S[5817]));
_ = J.Set(J.Get(self, N.obj, ref S[5820]), N.visible, ref S[5821], !J.T(J.Get(self, N.dead, ref S[5819])));
{ Arr t309 = J.It((J.T(out Val t310, J.Get(self, N.chans, ref S[5822])) ? t310 : J.A())); for (int it309 = 0; it309 < t309.n; it309++) { Val c_898 = t309.a[it309];
{ _ = J.Set(J.Get(c_898, N.water, ref S[5828]), N.visible, ref S[5829], J.Set(J.Get(c_898, N.fall, ref S[5826]), N.visible, ref S[5827], !J.T(J.Get(self, N.dead, ref S[5825]))));
} } }
return default(Val);
}
public static Val Millwheel_61_hitSphere(Val self) { return J.M(v3b_31, N.set, ref S[5830], J.X(J.Get(self, N.pos, ref S[5831]), ref S[5832]), (J.Yn(J.Get(self, N.pos, ref S[5833]), ref S[5834]) + 4.6d), J.Z(J.Get(self, N.pos, ref S[5835]), ref S[5836]));
}
public static Val Millwheel_61_close(Val self) { _ = J.M(self, N.heave, ref S[5837]);
return default(Val);
}
public static Val Millwheel_61_heave(Val self) { Val G_899 = J.Get(self, N.G, ref S[5838]);
{ Arr t313 = J.It(J.Get(self, N.chans, ref S[5839])); for (int it313 = 0; it313 < t313.n; it313++) { Val c_900 = t313.a[it313];
{ Val p_901 = J.M(self, N.dammed, ref S[5840], c_900);
if (J.T(p_901)) { _ = J.Set(p_901, N.life, ref S[5841], 0.05d);
}
} } }
_ = J.Set(self, N.openT, ref S[5842], 0d);
_ = J.Set(self, N.took, ref S[5843], 0d);
_ = J.Set(self, N.kick, ref S[5844], 1.2d);
_ = J.M(self, N.ringOut, ref S[5845], J.M(J.Get(self, N.pos, ref S[5846]), N.clone, ref S[5847]), 6994152d, 9d);
_ = M_audio.sfx_20((Val)("thud"), default(Val));
_ = J.M(G_899, N.shake, ref S[5848], 0.6d);
_ = M_input.rumble_8(0.9d, 0.6d, 400d);
_ = J.M(J.Get(G_899, N.ui, ref S[5849]), N.hint, ref S[5850], "It heaves, and the dams crumble. The water turns it again.", 3d);
return default(Val);
}
public static Val Millwheel_61_update(Val self, Val dt_902) { if (J.T(J.Get(self, N.dead, ref S[5851]))) { _ = J.Set(J.Get(self, N.obj, ref S[5853]), N.visible, ref S[5854], false);
{ Arr t315 = J.It(J.Get(self, N.chans, ref S[5855])); for (int it315 = 0; it315 < t315.n; it315++) { Val c_909 = t315.a[it315];
{ _ = J.Set(J.Get(c_909, N.water, ref S[5860]), N.visible, ref S[5861], J.Set(J.Get(c_909, N.fall, ref S[5858]), N.visible, ref S[5859], false));
} } }
}
Val G_903 = J.Get(self, N.G, ref S[5862]);
bool here_904 = J.Eq(J.Get(G_903, N.level, ref S[5863]), (Val)("weir"));
if ((here_904 && J.T(J.Get(self, N.chans, ref S[5864])))) { Val n_910 = (Val)(0d);
{ Arr t318 = J.It(J.Get(self, N.chans, ref S[5865])); for (int it318 = 0; it318 < t318.n; it318++) { Val c_912 = t318.a[it318];
{ _ = J.Set(c_912, N.flow, ref S[5867], (J.T(J.M(self, N.dammed, ref S[5866], c_912)) ? 0d : 1d));
_ = (n_910 = J.Add(n_910, J.Get(c_912, N.flow, ref S[5868])));
_ = J.Set(J.Get(c_912, N.water, ref S[5873]), N.visible, ref S[5874], ((J.N(J.Get(c_912, N.flow, ref S[5871])) > 0d) && !J.T(J.Get(self, N.dead, ref S[5872]))));
_ = J.Set(J.Get(c_912, N.fall, ref S[5878]), N.visible, ref S[5879], J.Get(J.Get(c_912, N.water, ref S[5876]), N.visible, ref S[5877]));
_ = J.Set(J.Get(J.Get(c_912, N.fall, ref S[5884]), N.scale, ref S[5885]), N.y, ref S[5886], (1d + (Lib.Sin(J.N(J.Add((Val)((J.N(J.Get(G_903, N.time, ref S[5882])) * 13d)), J.Get(c_912, N.e, ref S[5883])))) * 0.05d)));
} } }
_ = J.Set(self, N.kick, ref S[5888], Lib.Max(0d, (J.N(J.Get(self, N.kick, ref S[5887])) - J.N(dt_902))));
double want_911 = Lib.Max((J.N(n_910) / 2d), ((J.N(J.Get(self, N.kick, ref S[5890])) > 0d) ? 1d : 0d));
_ = J.Set(self, N.spin, ref S[5893], J.Add(J.Get(self, N.spin, ref S[5891]), (Val)(Lib.Max(((-J.N(dt_902)) * 1.2d), Lib.Min((J.N(dt_902) * 2d), (want_911 - J.N(J.Get(self, N.spin, ref S[5892]))))))));
_ = J.Set(self, N.ang, ref S[5896], (J.Gn(self, N.ang, ref S[5894]) + ((J.N(J.Get(self, N.spin, ref S[5895])) * J.N(dt_902)) * 2.2d)));
_ = J.Set(J.Get(J.Get(self, N.wheel, ref S[5900]), N.rotation, ref S[5901]), N.z, ref S[5902], J.Get(self, N.ang, ref S[5899]));
}
if (!J.T(J.M(self, N.tick, ref S[5903], dt_902))) { return default(Val);
}
Val pl_905 = J.Get(G_903, N.player, ref S[5904]);
Val p_906 = J.Get(self, N.pos, ref S[5905]);
double d_907 = Lib.Hypot((J.Xn(J.Get(pl_905, N.pos, ref S[5906]), ref S[5907]) - J.Xn(p_906, ref S[5908])), (J.Zn(J.Get(pl_905, N.pos, ref S[5909]), ref S[5910]) - J.Zn(p_906, ref S[5911])));
bool open_908 = (J.N(J.Get(self, N.spin, ref S[5913])) < 0.15d);
{ Arr t324 = J.It(J.Get(self, N.eyes, ref S[5914])); for (int it324 = 0; it324 < t324.n; it324++) { Val m_913 = t324.a[it324];
{ _ = J.M(J.Get(J.Get(m_913, N.material, ref S[5915]), N.color, ref S[5916]), N.setHex, ref S[5917], (open_908 ? 16765562d : 10152191d));
} } }
if (open_908) { _ = J.Set(self, N.openT, ref S[5919], J.Add(J.Get(self, N.openT, ref S[5918]), dt_902));
_ = J.M(G_903, N.hintOnce, ref S[5920], "weir-guard-open", "It has stopped! Ember now, or a ground pound beside it.", 5d);
if ((J.Gn(self, N.openT, ref S[5922]) > MILL_OPEN_58)) { _ = J.M(self, N.heave, ref S[5923]);
}
} else { _ = J.Set(self, N.openT, ref S[5924], 0d);
if ((J.Set(self, N.shotT, ref S[5928], (J.Gn(self, N.shotT, ref S[5927]) - J.N(dt_902))) <= 0d)) { _ = J.Set(self, N.shotT, ref S[5929], 2.3d);
_ = J.M(self, N.shoot, ref S[5930], (Val)new Three.Vector3(J.X(p_906, ref S[5931]), (J.Yn(p_906, ref S[5932]) + 8.2d), J.Z(p_906, ref S[5933])), (Val)new Three.Vector3((J.Xn(J.Get(pl_905, N.pos, ref S[5934]), ref S[5935]) + (J.Xn(J.Get(pl_905, N.vel, ref S[5936]), ref S[5937]) * 0.4d)), (J.Yn(J.Get(pl_905, N.pos, ref S[5938]), ref S[5939]) + 0.8d), (J.Zn(J.Get(pl_905, N.pos, ref S[5940]), ref S[5941]) + (J.Zn(J.Get(pl_905, N.vel, ref S[5942]), ref S[5943]) * 0.4d))), 15d, 5943536d, 0.4d);
}
if ((J.Set(self, N.ringT, ref S[5947], (J.N(J.Get(self, N.ringT, ref S[5946])) - J.N(dt_902))) <= 0d)) { _ = J.Set(self, N.ringT, ref S[5948], ((d_907 < 10d) ? 4.5d : 7d));
_ = J.M(self, N.ringOut, ref S[5949], J.M(p_906, N.clone, ref S[5950]), 6994152d, 8d);
}
{ Arr t325 = J.It(J.Get(self, N.chans, ref S[5951])); for (int it325 = 0; it325 < t325.n; it325++) { Val c_914 = t325.a[it325];
{ if ((J.T(J.Get(c_914, N.flow, ref S[5952])) && (Lib.Random() < (J.N(dt_902) * 14d)))) { _ = M_fx.spawn_19(J.M(J.M(v3_30, N.copy, ref S[5953], p_906), N.add, ref S[5954], J.M(v3b_31, N.set, ref S[5955], ((-J.N(J.Get(c_914, N.e, ref S[5956]))) * 1.4d), 7.6d, ((Lib.Random() - 0.5d) * 1.4d))), J.O(L5, (((-J.N(J.Get(c_914, N.e, ref S[5957]))) * 2d) + ((Lib.Random() - 0.5d) * 3d)), (1d + (Lib.Random() * 2d)), ((Lib.Random() - 0.5d) * 3d)), J.O(L6, 14216959d, 0.6d, 0.35d));
}
} } }
}
_ = J.M(self, N.touch, ref S[5958], 3d, 8.4d);
return default(Val);
}
public static Val Millwheel_61_fireAt(Val self, Val pos_915, Val r_916) { if ((!J.T(J.Get(self, N.awake, ref S[5959])) || (J.N(J.M(pos_915, N.distanceTo, ref S[5962], J.M(self, N.hitSphere, ref S[5963]))) > J.N(J.Add((Val)(3.6d), r_916))))) { return (Val)(false);
}
if (J.T(J.Get(self, N.open, ref S[5964]))) { _ = J.M(self, N.hurt, ref S[5965], 1d, J.M(pos_915, N.clone, ref S[5966]));
} else { _ = J.M(self, N.clang, ref S[5967], J.M(pos_915, N.clone, ref S[5968]));
}
return (Val)(true);
}
public static Val Millwheel_61_waterAt(Val self, Val pos_917, Val r_918) { if ((!J.T(J.Get(self, N.awake, ref S[5969])) || (J.N(J.M(pos_917, N.distanceTo, ref S[5972], J.M(self, N.hitSphere, ref S[5973]))) > J.N(J.Add((Val)(3.6d), r_918))))) { return (Val)(false);
}
if (J.T(J.Get(self, N.open, ref S[5974]))) { _ = J.Set(self, N.kick, ref S[5975], 2.5d);
_ = J.M(J.Get(J.Get(self, N.G, ref S[5976]), N.ui, ref S[5977]), N.hint, ref S[5978], "Water turns it again! Not water.", 3d);
}
return (Val)(true);
}
public static Val Millwheel_61_pound(Val self, Val p_919) { if ((J.T(J.Get(self, N.open, ref S[5979])) && (Lib.Hypot((J.Xn(p_919, ref S[5986]) - J.Xn(J.Get(self, N.pos, ref S[5987]), ref S[5988])), (J.Zn(p_919, ref S[5989]) - J.Zn(J.Get(self, N.pos, ref S[5990]), ref S[5991]))) < 5.2d))) { _ = J.M(self, N.hurt, ref S[5992], 2d, J.M(p_919, N.clone, ref S[5993]));
}
return default(Val);
}
public static Val Millwheel_61_solidHit(Val self, Val pos_920) { return (J.T(out Val t326, J.Get(self, N.awake, ref S[5994])) ? (Val)((J.N(J.M(pos_920, N.distanceTo, ref S[5997], J.M(self, N.hitSphere, ref S[5998]))) < 3.2d)) : t326);
}
public static Val Millwheel_61_targets(Val self, Val consider_921, Val wantFire_922) { if (!J.T(J.Get(self, N.awake, ref S[5999]))) { return default(Val);
}
Val k_923 = J.Get(J.Get(J.Get(self, N.G, ref S[6000]), N.spells, ref S[6001]), N.kind, ref S[6002]);
Val pl_924 = J.Get(J.Get(J.Get(self, N.G, ref S[6003]), N.player, ref S[6004]), N.pos, ref S[6005]);
if (((J.T(wantFire_922) || J.Eq(k_923, (Val)("ember"))) && J.T(J.Get(self, N.open, ref S[6006])))) { _ = J.C(consider_921, J.M(J.M(self, N.hitSphere, ref S[6007]), N.clone, ref S[6008]), 0.5d);
}
if (J.Eq(k_923, (Val)("terra"))) { { Arr t327 = J.It(J.Get(self, N.chans, ref S[6009])); for (int it327 = 0; it327 < t327.n; it327++) { Val c_925 = t327.a[it327];
{ double dd_926 = Lib.Hypot((J.Xn(J.Get(c_925, N.dam, ref S[6010]), ref S[6011]) - J.Xn(pl_924, ref S[6012])), (J.Zn(J.Get(c_925, N.dam, ref S[6013]), ref S[6014]) - J.Zn(pl_924, ref S[6015])));
if (((!J.T(J.M(self, N.dammed, ref S[6016], c_925)) && (dd_926 > 1.2d)) && (dd_926 < 8d))) { _ = J.C(consider_921, J.M(J.Get(c_925, N.dam, ref S[6017]), N.clone, ref S[6018]), 0.35d);
}
} } }
}
return default(Val);
}
public static Val Hauler_63_ctor(Val self, Val G_927) { _ = Guardian_35_ctor(self, G_927, "trun", "the Old Hauler", "trun", 9d, 3d);
_ = J.Set(self, N.heartKey, ref S[6019], "heart28");
_ = J.Set(self, N.intro, ref S[6020], "It runs its loop and will not stop");
_ = J.Set(self, N.hint, ref S[6021], "Its iron plate turns every blow, and nothing stops it head on. Raise a Terra pillar on its rails.");
_ = J.Set(self, N.home, ref S[6026], M_world.P_148((Val)("trun"), J.Xn(J.Get(M_world.TR_95, N.guard, ref S[6022]), ref S[6023]), J.Zn(J.Get(M_world.TR_95, N.guard, ref S[6024]), ref S[6025]), 0d));
_ = J.M(J.Get(self, N.pos, ref S[6027]), N.copy, ref S[6028], J.Get(self, N.home, ref S[6029]));
_ = J.Set(self, N.R, ref S[6031], (J.Gn(M_world.TR_95, N.loopR, ref S[6030]) * 1.6d));
_ = J.Set(self, N.a, ref S[6032], 0d);
_ = J.Set(self, N.spd, ref S[6033], 0d);
_ = J.Set(self, N.offT, ref S[6034], 0d);
_ = J.Set(self, N.shotT, ref S[6035], 2.5d);
_ = J.Set(self, N.ringT, ref S[6036], 5d);
_ = J.Set(self, N.tip, ref S[6037], 0d);
Val L_928(double c_936) => M_shaders.patchLit_16((Val)new Three.MeshLambertMaterial(J.O(L11, c_936, true)));
Val iron_929 = L_928(3816004d);
Val rust_930 = L_928(9062960d);
Val brass_931 = L_928(13148240d);
Val dark_932 = L_928(1973282d);
Val add_933(Val par_937, Val geo_938, Val mat_939, Val x_940, Val y_941, Val z_942) { Val m_943 = (Val)new Three.Mesh(geo_938, mat_939);
_ = J.M(J.Get(m_943, N.position, ref S[6038]), N.set, ref S[6039], x_940, y_941, z_942);
_ = J.Set(m_943, N.castShadow, ref S[6040], true);
_ = J.M(par_937, N.add, ref S[6041], m_943);
return m_943;
}
Val o_934 = J.Get(self, N.obj, ref S[6042]);
Val b_935 = J.Set(self, N.body, ref S[6043], (Val)new Three.Group());
_ = J.M(o_934, N.add, ref S[6044], b_935);
{ Val q_944 = J.M(M_beasts.BEASTS_24, N.hauler, ref S[6045], b_935);
_ = J.Set(self, N.chim, ref S[6047], J.Get(q_944, N.chim, ref S[6046]));
_ = J.Set(self, N.wheels, ref S[6049], J.Get(q_944, N.wheels, ref S[6048]));
_ = J.Set(self, N.eyes, ref S[6051], J.Get(q_944, N.eyes, ref S[6050]));
}
_ = J.Set(self, N.fire, ref S[6052], M_fx.glowSprite_24((Val)(16747056d), 3d, 0.9d));
_ = J.M(J.Get(J.Get(self, N.fire, ref S[6053]), N.position, ref S[6054]), N.set, ref S[6055], 0d, 1.6d, (-2.7d));
_ = J.M(b_935, N.add, ref S[6056], J.Get(self, N.fire, ref S[6057]));
{ Val g_945 = lvl_34((Val)new Three.Group(), (Val)("trun"));
_ = J.M(J.Get(G_927, N.scene, ref S[6058]), N.add, ref S[6059], g_945);
double n_946 = 44d;
Val sg_947 = (Val)new Three.BoxGeometry(2d, 0.16d, 0.5d);
Val rg_948 = (Val)new Three.BoxGeometry(0.13d, 0.14d, 1d);
{ double k_949 = 0d;
for (; (k_949 < n_946); k_949++) { { double a_950 = (((k_949 / n_946) * Math.PI) * 2d);
double x_951 = (J.Xn(J.Get(self, N.home, ref S[6060]), ref S[6061]) + (Lib.Cos(a_950) * J.N(J.Get(self, N.R, ref S[6062]))));
double z_952 = (J.Zn(J.Get(self, N.home, ref S[6063]), ref S[6064]) + (Lib.Sin(a_950) * J.N(J.Get(self, N.R, ref S[6065]))));
double y_953 = (M_world.groundAt_145(x_951, z_952, (J.Yn(J.Get(self, N.home, ref S[6066]), ref S[6067]) + 4d)) + 0.23d);
Val sl_954 = (Val)new Three.Mesh(sg_947, L_928(6965810d));
_ = J.M(J.Get(sl_954, N.position, ref S[6068]), N.set, ref S[6069], x_951, y_953, z_952);
_ = J.Set(J.Get(sl_954, N.rotation, ref S[6071]), N.y, ref S[6072], (-a_950));
_ = J.M(g_945, N.add, ref S[6073], sl_954);
{ Arr t329 = (kept146 ??= J.It(J.A((-0.62d), 0.62d))); for (int it329 = 0; it329 < t329.n; it329++) { Val e_955 = t329.a[it329];
{ Val rr_956 = J.Add(J.Get(self, N.R, ref S[6074]), e_955);
double len_957 = ((((J.N(rr_956) * Math.PI) * 2d) / n_946) + 0.05d);
Val r_958 = (Val)new Three.Mesh(rg_948, L_928(10132132d));
_ = J.M(J.Get(r_958, N.position, ref S[6075]), N.set, ref S[6076], (J.Xn(J.Get(self, N.home, ref S[6077]), ref S[6078]) + (Lib.Cos((a_950 + (Math.PI / n_946))) * J.N(rr_956))), (y_953 + 0.19d), (J.Zn(J.Get(self, N.home, ref S[6079]), ref S[6080]) + (Lib.Sin((a_950 + (Math.PI / n_946))) * J.N(rr_956))));
_ = J.Set(J.Get(r_958, N.rotation, ref S[6082]), N.y, ref S[6083], (-(a_950 + (Math.PI / n_946))));
_ = J.Set(J.Get(r_958, N.scale, ref S[6085]), N.z, ref S[6086], len_957);
_ = J.M(g_945, N.add, ref S[6087], r_958);
} } }
} } }
}
_ = J.M(self, N.sleepPose, ref S[6088]);
return default(Val);
}
public static Val Hauler_63_get_off(Val self) { return (J.T(out Val t332, J.Get(self, N.awake, ref S[6089])) ? (Val)((J.Gn(self, N.offT, ref S[6091]) > 0d)) : t332);
}
public static Val Hauler_63_at(Val self, Val a_959, Val out_960) { double x_961 = (J.Xn(J.Get(self, N.home, ref S[6092]), ref S[6093]) + (Lib.Cos(J.N(a_959)) * J.N(J.Get(self, N.R, ref S[6094]))));
double z_962 = (J.Zn(J.Get(self, N.home, ref S[6095]), ref S[6096]) + (Lib.Sin(J.N(a_959)) * J.N(J.Get(self, N.R, ref S[6097]))));
return J.M(out_960, N.set, ref S[6098], x_961, M_world.groundAt_145(x_961, z_962, (J.Yn(J.Get(self, N.home, ref S[6099]), ref S[6100]) + 4d)), z_962);
}
public static Val Hauler_63_sleepPose(Val self) { _ = J.Set(self, N.a, ref S[6101], (Math.PI * 0.5d));
_ = J.Set(self, N.spd, ref S[6102], 0d);
_ = J.Set(self, N.offT, ref S[6103], 0d);
_ = J.Set(self, N.tip, ref S[6104], 0d);
_ = J.M(self, N.at, ref S[6105], J.Get(self, N.a, ref S[6106]), J.Get(self, N.pos, ref S[6107]));
_ = J.M(self, N.pose, ref S[6108]);
_ = J.Set(J.Get(self, N.obj, ref S[6111]), N.visible, ref S[6112], !J.T(J.Get(self, N.dead, ref S[6110])));
return default(Val);
}
public static Val Hauler_63_pose(Val self) { Val o_963 = J.Get(self, N.obj, ref S[6113]);
_ = J.M(J.Get(o_963, N.position, ref S[6114]), N.copy, ref S[6115], J.Get(self, N.pos, ref S[6116]));
_ = J.M(J.Get(o_963, N.rotation, ref S[6117]), N.set, ref S[6118], 0d, 0d, 0d);
_ = J.Set(J.Get(o_963, N.rotation, ref S[6120]), N.order, ref S[6121], "YXZ");
_ = J.Set(J.Get(o_963, N.rotation, ref S[6124]), N.y, ref S[6125], (-J.N(J.Get(self, N.a, ref S[6123]))));
_ = J.Set(J.Get(J.Get(self, N.body, ref S[6129]), N.rotation, ref S[6130]), N.z, ref S[6131], (J.N(J.Get(self, N.tip, ref S[6128])) * 1.35d));
_ = J.Set(J.Get(J.Get(self, N.body, ref S[6135]), N.position, ref S[6136]), N.x, ref S[6137], (J.N(J.Get(self, N.tip, ref S[6134])) * 1.6d));
_ = J.Set(J.Get(J.Get(self, N.body, ref S[6141]), N.position, ref S[6142]), N.y, ref S[6143], ((-J.N(J.Get(self, N.tip, ref S[6140]))) * 0.2d));
return default(Val);
}
public static Val Hauler_63_hitSphere(Val self) { return J.M(v3b_31, N.set, ref S[6144], J.X(J.Get(self, N.pos, ref S[6145]), ref S[6146]), (J.Yn(J.Get(self, N.pos, ref S[6147]), ref S[6148]) + 2d), J.Z(J.Get(self, N.pos, ref S[6149]), ref S[6150]));
}
public static Val Hauler_63_close(Val self) { _ = J.M(self, N.rerail, ref S[6151]);
return default(Val);
}
public static Val Hauler_63_rerail(Val self) { Val G_964 = J.Get(self, N.G, ref S[6152]);
_ = J.Set(self, N.offT, ref S[6153], 0d);
_ = J.Set(self, N.took, ref S[6154], 0d);
_ = J.Set(self, N.spd, ref S[6155], 2d);
_ = J.M(self, N.ringOut, ref S[6156], J.M(J.Get(self, N.pos, ref S[6157]), N.clone, ref S[6158]), 16752704d, 9d);
_ = M_audio.sfx_20((Val)("thud"), default(Val));
_ = J.M(G_964, N.shake, ref S[6159], 0.6d);
_ = M_input.rumble_8(0.9d, 0.6d, 400d);
_ = J.M(J.Get(G_964, N.ui, ref S[6160]), N.hint, ref S[6161], "It heaves itself back onto the rails.", 3d);
return default(Val);
}
public static Val Hauler_63_derail(Val self, Val p_965) { Val G_966 = J.Get(self, N.G, ref S[6162]);
_ = J.Set(self, N.offT, ref S[6163], HAUL_OFF_62);
_ = J.Set(self, N.took, ref S[6164], 0d);
_ = J.Set(self, N.spd, ref S[6165], 0d);
_ = J.Set(p_965, N.life, ref S[6167], Lib.Min(J.Gn(p_965, N.life, ref S[6166]), 0.05d));
_ = M_audio.sfx_20((Val)("thud"), default(Val));
_ = M_audio.sfx_20((Val)("clang"), default(Val));
_ = J.M(G_966, N.shake, ref S[6168], 0.8d);
_ = M_input.rumble_8(1d, 0.8d, 500d);
_ = M_fx.burst_22(J.M(J.M(self, N.hitSphere, ref S[6169]), N.clone, ref S[6170]), J.O(L0, 60d, 14205088d, 9d, 1d, 0.6d));
_ = J.M(G_966, N.hintOnce, ref S[6171], "trun-guard-open", "Off the rails! Hit it now, or pound the ground beside it.", 5d);
return default(Val);
}
public static Val Hauler_63_update(Val self, Val dt_967) { if (J.T(J.Get(self, N.dead, ref S[6172]))) { _ = J.Set(J.Get(self, N.obj, ref S[6174]), N.visible, ref S[6175], false);
return default(Val);
}
if (!J.T(J.M(self, N.tick, ref S[6176], dt_967))) { _ = J.Set(self, N.tip, ref S[6179], J.Add(J.Get(self, N.tip, ref S[6177]), (Val)(((0d - J.N(J.Get(self, N.tip, ref S[6178]))) * Lib.Min(1d, (J.N(dt_967) * 4d))))));
_ = J.M(self, N.pose, ref S[6180]);
return default(Val);
}
Val G_968 = J.Get(self, N.G, ref S[6181]);
Val pl_969 = J.Get(G_968, N.player, ref S[6182]);
if ((J.Gn(self, N.offT, ref S[6184]) > 0d)) { _ = J.Set(self, N.offT, ref S[6186], (J.Gn(self, N.offT, ref S[6185]) - J.N(dt_967)));
_ = J.Set(self, N.tip, ref S[6189], J.Add(J.Get(self, N.tip, ref S[6187]), (Val)(((1d - J.N(J.Get(self, N.tip, ref S[6188]))) * Lib.Min(1d, (J.N(dt_967) * 6d))))));
if ((J.Gn(self, N.offT, ref S[6191]) <= 0d)) { _ = J.M(self, N.rerail, ref S[6192]);
}
} else { _ = J.Set(self, N.tip, ref S[6195], J.Add(J.Get(self, N.tip, ref S[6193]), (Val)(((0d - J.N(J.Get(self, N.tip, ref S[6194]))) * Lib.Min(1d, (J.N(dt_967) * 5d))))));
_ = J.Set(self, N.spd, ref S[6197], Lib.Min(11d, (J.Gn(self, N.spd, ref S[6196]) + (J.N(dt_967) * 2.2d))));
double da_970 = ((J.Gn(self, N.spd, ref S[6198]) * J.N(dt_967)) / J.N(J.Get(self, N.R, ref S[6199])));
_ = J.Set(self, N.a, ref S[6201], J.Add(J.Get(self, N.a, ref S[6200]), (Val)(da_970)));
_ = J.M(self, N.at, ref S[6202], J.Get(self, N.a, ref S[6203]), J.Get(self, N.pos, ref S[6204]));
{ Arr t340 = J.It(J.Get(self, N.wheels, ref S[6205])); for (int it340 = 0; it340 < t340.n; it340++) { Val w_973 = t340.a[it340];
{ _ = J.Set(J.Tmp(out Val t341, J.Get(w_973, N.rotation, ref S[6206])), N.x, ref S[6209], (J.Xn(t341, ref S[6207]) + ((J.Gn(self, N.spd, ref S[6208]) * J.N(dt_967)) / 0.7d)));
} } }
double fx_971 = (-Lib.Sin(J.N(J.Get(self, N.a, ref S[6210]))));
double fz_972 = Lib.Cos(J.N(J.Get(self, N.a, ref S[6211])));
{ Arr t342 = J.It((J.T(out Val t343, (J.NN(out Val t344, J.Get(G_968, N.spells, ref S[6212])) ? J.Get(t344, N.pillars, ref S[6213]) : default(Val))) ? t343 : J.A())); for (int it342 = 0; it342 < t342.n; it342++) { Val p_974 = t342.a[it342];
{ if (!(J.Gn(p_974, N.life, ref S[6215]) > 0d)) { continue;
}
double dx_975 = (J.Xn(p_974, ref S[6216]) - J.Xn(J.Get(self, N.pos, ref S[6217]), ref S[6218]));
double dz_976 = (J.Zn(p_974, ref S[6219]) - J.Zn(J.Get(self, N.pos, ref S[6220]), ref S[6221]));
double along_977 = ((dx_975 * fx_971) + (dz_976 * fz_972));
double rr_978 = Lib.Hypot((J.Xn(p_974, ref S[6222]) - J.Xn(J.Get(self, N.home, ref S[6223]), ref S[6224])), (J.Zn(p_974, ref S[6225]) - J.Zn(J.Get(self, N.home, ref S[6226]), ref S[6227])));
if (((((Math.Abs((rr_978 - J.N(J.Get(self, N.R, ref S[6230])))) < (J.Gn(p_974, N.r, ref S[6231]) + 0.7d)) && (along_977 > 0d)) && (along_977 < 3.4d)) && (Math.Abs(((dx_975 * fz_972) - (dz_976 * fx_971))) < (J.Gn(p_974, N.r, ref S[6233]) + 1.4d)))) { _ = J.M(self, N.derail, ref S[6234], p_974);
break;
}
} } }
if ((J.Set(self, N.shotT, ref S[6238], (J.Gn(self, N.shotT, ref S[6237]) - J.N(dt_967))) <= 0d)) { _ = J.Set(self, N.shotT, ref S[6239], 2.6d);
_ = J.M(self, N.shoot, ref S[6240], J.M(J.M(J.Get(self, N.pos, ref S[6241]), N.clone, ref S[6242]), N.setY, ref S[6243], (J.Yn(J.Get(self, N.pos, ref S[6244]), ref S[6245]) + 4.8d)), (Val)new Three.Vector3((J.Xn(J.Get(pl_969, N.pos, ref S[6246]), ref S[6247]) + (J.Xn(J.Get(pl_969, N.vel, ref S[6248]), ref S[6249]) * 0.5d)), (J.Yn(J.Get(pl_969, N.pos, ref S[6250]), ref S[6251]) + 0.6d), (J.Zn(J.Get(pl_969, N.pos, ref S[6252]), ref S[6253]) + (J.Zn(J.Get(pl_969, N.vel, ref S[6254]), ref S[6255]) * 0.5d))), 13d, 16742960d, 0.5d);
}
if ((J.Set(self, N.ringT, ref S[6259], (J.N(J.Get(self, N.ringT, ref S[6258])) - J.N(dt_967))) <= 0d)) { _ = J.Set(self, N.ringT, ref S[6260], 7d);
_ = J.M(self, N.ringOut, ref S[6261], J.M(J.Get(self, N.pos, ref S[6262]), N.clone, ref S[6263]), 16752704d, 8d);
}
if ((Lib.Random() < (J.N(dt_967) * 14d))) { _ = M_fx.spawn_19(J.M(J.M(v3_30, N.copy, ref S[6264], J.Get(self, N.pos, ref S[6265])), N.add, ref S[6266], J.M(v3b_31, N.set, ref S[6267], ((-Lib.Sin(J.N(J.Get(self, N.a, ref S[6268])))) * 1.6d), 5d, (Lib.Cos(J.N(J.Get(self, N.a, ref S[6269]))) * 1.6d))), J.O(L5, (Lib.Random() - 0.5d), (3d + (Lib.Random() * 2d)), (Lib.Random() - 0.5d)), J.O(L6, 6972512d, 1.2d, 0.9d));
}
_ = J.M(self, N.touch, ref S[6270], 2.6d, 4.4d);
}
_ = J.M(self, N.pose, ref S[6271]);
{ Arr t345 = J.It(J.Get(self, N.eyes, ref S[6272])); for (int it345 = 0; it345 < t345.n; it345++) { Val m_979 = t345.a[it345];
{ _ = J.M(J.Get(J.Get(m_979, N.material, ref S[6273]), N.color, ref S[6274]), N.setHex, ref S[6275], ((J.Gn(self, N.offT, ref S[6277]) > 0d) ? 16742992d : 16765562d));
} } }
return default(Val);
}
public static Val Hauler_63_fireAt(Val self, Val pos_980, Val r_981) { if ((!J.T(J.Get(self, N.awake, ref S[6278])) || (J.N(J.M(pos_980, N.distanceTo, ref S[6281], J.M(self, N.hitSphere, ref S[6282]))) > J.N(J.Add((Val)(3d), r_981))))) { return (Val)(false);
}
if ((J.Gn(self, N.offT, ref S[6284]) > 0d)) { _ = J.M(self, N.hurt, ref S[6285], 1d, J.M(pos_980, N.clone, ref S[6286]));
} else { _ = J.M(self, N.clang, ref S[6287], J.M(pos_980, N.clone, ref S[6288]));
}
return (Val)(true);
}
public static Val Hauler_63_waterAt(Val self, Val pos_982, Val r_983) { if ((!J.T(J.Get(self, N.awake, ref S[6289])) || (J.N(J.M(pos_982, N.distanceTo, ref S[6292], J.M(self, N.hitSphere, ref S[6293]))) > J.N(J.Add((Val)(3d), r_983))))) { return (Val)(false);
}
if ((J.Gn(self, N.offT, ref S[6295]) > 0d)) { _ = J.M(self, N.hurt, ref S[6296], 1d, J.M(pos_982, N.clone, ref S[6297]));
} else { _ = J.M(self, N.clang, ref S[6298], J.M(pos_982, N.clone, ref S[6299]));
}
return (Val)(true);
}
public static Val Hauler_63_pound(Val self, Val q_984) { if (((J.Gn(self, N.offT, ref S[6301]) > 0d) && (Lib.Hypot((J.Xn(q_984, ref S[6308]) - J.Xn(J.Get(self, N.pos, ref S[6309]), ref S[6310])), (J.Zn(q_984, ref S[6311]) - J.Zn(J.Get(self, N.pos, ref S[6312]), ref S[6313]))) < 5d))) { _ = J.M(self, N.hurt, ref S[6314], 2d, J.M(q_984, N.clone, ref S[6315]));
}
return default(Val);
}
public static Val Hauler_63_solidHit(Val self, Val pos_985) { return (J.T(out Val t346, J.Get(self, N.awake, ref S[6316])) ? (Val)((J.N(J.M(pos_985, N.distanceTo, ref S[6319], J.M(self, N.hitSphere, ref S[6320]))) < 2.6d)) : t346);
}
public static Val Hauler_63_railAhead(Val self) { Val pl_986 = J.Get(J.Get(J.Get(self, N.G, ref S[6321]), N.player, ref S[6322]), N.pos, ref S[6323]);
Val best_987 = Val.Null;
double bd_988 = 1000000000d;
{ double k_989 = 3d;
for (; (k_989 <= 26d); k_989++) { { Val q_990 = J.M(self, N.at, ref S[6324], J.Add(J.Get(self, N.a, ref S[6325]), (Val)((k_989 / J.N(J.Get(self, N.R, ref S[6326]))))), (Val)new Three.Vector3());
double d_991 = Lib.Hypot((J.Xn(q_990, ref S[6327]) - J.Xn(pl_986, ref S[6328])), (J.Zn(q_990, ref S[6329]) - J.Zn(pl_986, ref S[6330])));
if (((d_991 > 1.6d) && (d_991 < bd_988))) { _ = (bd_988 = d_991);
_ = (best_987 = q_990);
}
} } }
return ((bd_988 < 8d) ? best_987 : Val.Null);
}
public static Val Hauler_63_targets(Val self, Val consider_992, Val wantFire_993, Val wantWater_994) { if (!J.T(J.Get(self, N.awake, ref S[6331]))) { return default(Val);
}
Val k_995 = J.Get(J.Get(J.Get(self, N.G, ref S[6332]), N.spells, ref S[6333]), N.kind, ref S[6334]);
if (((((J.T(wantFire_993) || J.T(wantWater_994)) || J.Eq(k_995, (Val)("ember"))) || J.Eq(k_995, (Val)("tide"))) && (J.Gn(self, N.offT, ref S[6336]) > 0d))) { _ = J.C(consider_992, J.M(J.M(self, N.hitSphere, ref S[6337]), N.clone, ref S[6338]), 0.5d);
}
if ((J.Eq(k_995, (Val)("terra")) && (J.Gn(self, N.offT, ref S[6340]) <= 0d))) { Val q_996 = J.M(self, N.railAhead, ref S[6341]);
if (J.T(q_996)) { _ = J.C(consider_992, q_996, 0.6d);
}
}
return default(Val);
}
public static Val Ram_66_ctor(Val self, Val G_997) { _ = Guardian_35_ctor(self, G_997, "lode", "the Iron Ram", "lode", 9d, 3d);
_ = J.Set(self, N.heartKey, ref S[6342], "heart29");
_ = J.Set(self, N.intro, ref S[6343], "Iron horns, iron hide");
_ = J.Set(self, N.hint, ref S[6344], "Every blow rings off its iron. But it is iron: cool one of the stones round its field with Tide, and lure it near.");
_ = J.Set(self, N.home, ref S[6349], M_world.P_148((Val)("lode"), J.Xn(J.Get(M_world.LD_96, N.guard, ref S[6345]), ref S[6346]), J.Zn(J.Get(M_world.LD_96, N.guard, ref S[6347]), ref S[6348]), 0d));
_ = J.M(J.Get(self, N.pos, ref S[6350]), N.copy, ref S[6351], J.Get(self, N.home, ref S[6352]));
_ = J.Set(self, N.phase, ref S[6353], "stalk");
_ = J.Set(self, N.phT, ref S[6354], 2d);
_ = J.Set(self, N.dir, ref S[6355], (Val)new Three.Vector3(0d, 0d, 1d));
_ = J.Set(self, N.pin, ref S[6356], Val.Null);
_ = J.Set(self, N.pinT, ref S[6357], 0d);
_ = J.Set(self, N.yaw, ref S[6358], 0d);
Val b_998 = J.Set(self, N.body, ref S[6359], (Val)new Three.Group());
_ = J.M(J.Get(self, N.obj, ref S[6360]), N.add, ref S[6361], b_998);
{ Val q_999 = J.M(M_beasts.BEASTS_24, N.ram, ref S[6362], b_998, M_beasts.skin_7(J.O(L17, 4d)));
_ = J.Set(self, N.head, ref S[6364], J.Get(q_999, N.head, ref S[6363]));
_ = J.Set(self, N.legs, ref S[6366], J.Get(q_999, N.legs, ref S[6365]));
_ = J.Set(self, N.eyes, ref S[6368], J.Get(q_999, N.eyes, ref S[6367]));
}
_ = J.Set(self, N.glow, ref S[6369], M_fx.glowSprite_24((Val)(10143999d), 0.01d, 0.7d));
_ = J.Set(J.Get(J.Get(self, N.glow, ref S[6372]), N.position, ref S[6373]), N.y, ref S[6374], 2d);
_ = J.M(J.Get(self, N.obj, ref S[6375]), N.add, ref S[6376], J.Get(self, N.glow, ref S[6377]));
_ = J.M(self, N.sleepPose, ref S[6378]);
return default(Val);
}
public static Val Ram_66_stones(Val self) { return (J.T(J.Get(J.Get(self, N.G, ref S[6379]), N.lode, ref S[6380])) ? J.M(J.Get(J.Get(J.Get(self, N.G, ref S[6381]), N.lode, ref S[6382]), N.mags, ref S[6383]), N.filter, ref S[6384], J.F1((_320, m_1000) => J.Get(m_1000, N.ram, ref S[6385]))) : J.A());
}
public static Val Ram_66_sleepPose(Val self) { _ = J.M(J.Get(self, N.pos, ref S[6386]), N.copy, ref S[6387], J.Get(self, N.home, ref S[6388]));
_ = J.Set(J.Get(self, N.pos, ref S[6396]), N.y, ref S[6397], M_world.groundAt_145(J.Xn(J.Get(self, N.pos, ref S[6390]), ref S[6391]), J.Zn(J.Get(self, N.pos, ref S[6392]), ref S[6393]), (J.Yn(J.Get(self, N.pos, ref S[6394]), ref S[6395]) + 4d)));
_ = J.Set(self, N.phase, ref S[6398], "stalk");
_ = J.Set(self, N.phT, ref S[6399], 2d);
_ = J.Set(self, N.pin, ref S[6400], Val.Null);
_ = J.Set(self, N.pinT, ref S[6401], 0d);
_ = J.M(J.Get(J.Get(self, N.obj, ref S[6402]), N.position, ref S[6403]), N.copy, ref S[6404], J.Get(self, N.pos, ref S[6405]));
_ = J.M(J.Get(J.Get(self, N.obj, ref S[6406]), N.rotation, ref S[6407]), N.set, ref S[6408], 0d, Math.PI, 0d);
_ = J.M(J.Get(J.Get(self, N.body, ref S[6409]), N.rotation, ref S[6410]), N.set, ref S[6411], 0d, 0d, 0d);
_ = J.Set(J.Get(self, N.obj, ref S[6414]), N.visible, ref S[6415], !J.T(J.Get(self, N.dead, ref S[6413])));
return default(Val);
}
public static Val Ram_66_reset(Val self) { _ = Guardian_35_reset(self);
{ Arr t350 = J.It(J.M(self, N.stones, ref S[6416])); for (int it350 = 0; it350 < t350.n; it350++) { Val m_1001 = t350.a[it350];
{ _ = J.Set(m_1001, N.hot, ref S[6417], true);
_ = J.M(J.Get(J.Get(self, N.G, ref S[6418]), N.lode, ref S[6419]), N.look, ref S[6420], m_1001);
} } }
return default(Val);
}
public static Val Ram_66_get_open(Val self) { return (Val)(J.Eq(J.Get(self, N.phase, ref S[6421]), (Val)("pinned")));
}
public static Val Ram_66_hitSphere(Val self) { return J.M(v3b_31, N.set, ref S[6422], J.X(J.Get(self, N.pos, ref S[6423]), ref S[6424]), (J.Yn(J.Get(self, N.pos, ref S[6425]), ref S[6426]) + 2d), J.Z(J.Get(self, N.pos, ref S[6427]), ref S[6428]));
}
public static Val Ram_66_close(Val self) { _ = J.Set(self, N.pinT, ref S[6430], Lib.Min(J.Gn(self, N.pinT, ref S[6429]), 0.4d));
return default(Val);
}
public static Val Ram_66_puller(Val self) { Val Lo_1002 = J.Get(J.Get(self, N.G, ref S[6431]), N.lode, ref S[6432]);
if (!J.T(Lo_1002)) { return Val.Null;
}
Val best_1003 = Val.Null;
double bd_1004 = RAM_PULL_64;
{ Arr t351 = J.It(J.M(Lo_1002, N.actives, ref S[6433])); for (int it351 = 0; it351 < t351.n; it351++) { Val m_1005 = t351.a[it351];
{ if ((J.T(J.Get(m_1005, N.dock, ref S[6434])) && !J.T(J.Get(m_1005, N.ram, ref S[6435])))) { continue;
}
double d_1006 = Lib.Hypot((J.Xn(J.Get(m_1005, N.pos, ref S[6436]), ref S[6437]) - J.Xn(J.Get(self, N.pos, ref S[6438]), ref S[6439])), (J.Zn(J.Get(m_1005, N.pos, ref S[6440]), ref S[6441]) - J.Zn(J.Get(self, N.pos, ref S[6442]), ref S[6443])));
if ((d_1006 < bd_1004)) { _ = (bd_1004 = d_1006);
_ = (best_1003 = m_1005);
}
} } }
return best_1003;
}
public static Val Ram_66_tearFree(Val self) { Val G_1007 = J.Get(self, N.G, ref S[6444]);
Val m_1008 = J.Get(self, N.pin, ref S[6445]);
_ = J.Set(self, N.pin, ref S[6446], Val.Null);
_ = J.Set(self, N.phase, ref S[6447], "stalk");
_ = J.Set(self, N.phT, ref S[6448], 1.4d);
_ = J.Set(self, N.took, ref S[6449], 0d);
if (J.T((J.NN(out Val t352, m_1008) ? J.Get(t352, N.pillar, ref S[6450]) : default(Val)))) { _ = J.Set(J.Get(m_1008, N.pillar, ref S[6454]), N.life, ref S[6455], Lib.Min(J.Gn(J.Get(m_1008, N.pillar, ref S[6452]), N.life, ref S[6453]), 0.05d));
} else if (J.T(m_1008)) { _ = J.M(J.Get(G_1007, N.lode, ref S[6456]), N.heat, ref S[6457], m_1008);
}

_ = J.M(self, N.ringOut, ref S[6458], J.M(J.Get(self, N.pos, ref S[6459]), N.clone, ref S[6460]), 10143999d, 9d);
_ = M_audio.sfx_20((Val)("thud"), default(Val));
_ = J.M(G_1007, N.shake, ref S[6461], 0.6d);
_ = M_input.rumble_8(0.9d, 0.6d, 400d);
_ = J.M(J.Get(G_1007, N.ui, ref S[6462]), N.hint, ref S[6463], "It tears free, and the stone glows hot from the struggle.", 4d);
return default(Val);
}
public static Val Ram_66_update(Val self, Val dt_1009) { Val p_1012 = default(Val);
if (J.T(J.Get(self, N.dead, ref S[6464]))) { _ = J.Set(J.Get(self, N.obj, ref S[6466]), N.visible, ref S[6467], false);
return default(Val);
}
if (!J.T(J.M(self, N.tick, ref S[6468], dt_1009))) { _ = J.M(J.Get(J.Get(self, N.obj, ref S[6469]), N.position, ref S[6470]), N.copy, ref S[6471], J.Get(self, N.pos, ref S[6472]));
return default(Val);
}
Val G_1010 = J.Get(self, N.G, ref S[6473]);
Val pl_1011 = J.Get(G_1010, N.player, ref S[6474]);
p_1012 = J.Get(self, N.pos, ref S[6475]);
Val toP_1013 = J.M(v3_30, N.set, ref S[6476], (J.Xn(J.Get(pl_1011, N.pos, ref S[6477]), ref S[6478]) - J.Xn(p_1012, ref S[6479])), 0d, (J.Zn(J.Get(pl_1011, N.pos, ref S[6480]), ref S[6481]) - J.Zn(p_1012, ref S[6482])));
double dP_1014 = (J.T(out double t355, J.N(J.M(toP_1013, N.length, ref S[6483]))) ? t355 : 1d);
bool move_1015(double vx_1017, double vz_1018) { double nx_1019 = (J.Xn(p_1012, ref S[6484]) + (vx_1017 * J.N(dt_1009)));
double nz_1020 = (J.Zn(p_1012, ref S[6485]) + (vz_1018 * J.N(dt_1009)));
double gy_1021 = M_world.groundAt_145(nx_1019, nz_1020, (J.Yn(p_1012, ref S[6486]) + 2d));
if ((((gy_1021 == (-double.PositiveInfinity)) || (gy_1021 < (J.Yn(p_1012, ref S[6488]) - 2.5d))) || (Lib.Hypot((nx_1019 - J.Xn(J.Get(self, N.home, ref S[6493]), ref S[6494])), (nz_1020 - J.Zn(J.Get(self, N.home, ref S[6495]), ref S[6496]))) > 20d))) { return false;
}
_ = J.Set(p_1012, N.x, ref S[6497], nx_1019);
_ = J.Set(p_1012, N.z, ref S[6498], nz_1020);
_ = J.Set(p_1012, N.y, ref S[6499], gy_1021);
return true;
}
Val face_1016(double x_1022, double z_1023, double k_1024) { double want_1025 = Lib.Atan2(x_1022, z_1023);
double d_1026 = (want_1025 - J.Gn(self, N.yaw, ref S[6500]));
_ = (d_1026 = Lib.Atan2(Lib.Sin(d_1026), Lib.Cos(d_1026)));
_ = J.Set(self, N.yaw, ref S[6502], (J.Gn(self, N.yaw, ref S[6501]) + Lib.Max(((-k_1024) * J.N(dt_1009)), Lib.Min((k_1024 * J.N(dt_1009)), d_1026))));
return default(Val);
}
if (!J.Eq(J.Get(self, N.phase, ref S[6503]), (Val)("pinned"))) { Val m_1027 = J.M(self, N.puller, ref S[6504]);
if (J.T(m_1027)) { double dx_1028 = (J.Xn(J.Get(m_1027, N.pos, ref S[6505]), ref S[6506]) - J.Xn(p_1012, ref S[6507]));
double dz_1029 = (J.Zn(J.Get(m_1027, N.pos, ref S[6508]), ref S[6509]) - J.Zn(p_1012, ref S[6510]));
double d_1030 = Lib.Hypot(dx_1028, dz_1029);
double rr_1031 = (J.Gn(m_1027, N.r, ref S[6511]) + 1.9d);
if ((d_1030 > rr_1031)) { _ = move_1015(((dx_1028 / d_1030) * 12d), ((dz_1029 / d_1030) * 12d));
_ = face_1016((-dx_1028), (-dz_1029), 8d);
if ((Lib.Random() < (J.N(dt_1009) * 30d))) { _ = M_fx.spawn_19(J.M(J.M(J.M(v3b_31, N.copy, ref S[6512], p_1012), N.lerp, ref S[6513], J.Get(m_1027, N.pos, ref S[6514]), Lib.Random()), N.setY, ref S[6515], (J.Yn(p_1012, ref S[6516]) + 1.5d)), J.O(L5, 0d, 0.6d, 0d), J.O(L6, 10143999d, 0.35d, 0.4d));
}
} else { _ = J.Set(self, N.phase, ref S[6517], "pinned");
_ = J.Set(self, N.pin, ref S[6518], m_1027);
_ = J.Set(self, N.pinT, ref S[6519], PIN_T_65);
_ = J.Set(self, N.took, ref S[6520], 0d);
_ = M_audio.sfx_20((Val)("clang"), default(Val));
_ = M_audio.sfx_20((Val)("thud"), default(Val));
_ = J.M(G_1010, N.shake, ref S[6521], 0.5d);
_ = M_input.rumble_8(0.8d, 0.6d, 300d);
_ = M_fx.burst_22(J.M(J.M(self, N.hitSphere, ref S[6522]), N.clone, ref S[6523]), J.O(L0, 50d, 10143999d, 8d, 0.8d, 0.5d));
_ = J.M(J.Get(G_1010, N.ui, ref S[6524]), N.banner, ref S[6525], "the stone has it", "Held fast!", "Strike while it struggles");
_ = J.M(G_1010, N.hintOnce, ref S[6526], "lode-guard-open", "Held! Hit it now, or pound the ground beside it.", 5d);
}
_ = J.M(J.Get(self, N.legs, ref S[6527]), N.forEach, ref S[6528], J.F2((_331, g_1032, i_1033) => (Val)(J.Set(J.Get(g_1032, N.rotation, ref S[6531]), N.x, ref S[6532], (Lib.Sin(J.N(J.Add((Val)((J.N(J.Get(self, N.t, ref S[6530])) * 14d)), i_1033))) * 0.5d)))));
_ = J.M(self, N.pose, ref S[6533]);
return default(Val);
}
}
if (J.Eq(J.Get(self, N.phase, ref S[6534]), (Val)("pinned"))) { _ = J.Set(self, N.pinT, ref S[6536], (J.Gn(self, N.pinT, ref S[6535]) - J.N(dt_1009)));
_ = J.Set(J.Get(J.Get(self, N.body, ref S[6540]), N.rotation, ref S[6541]), N.z, ref S[6542], (Lib.Sin((J.N(J.Get(self, N.t, ref S[6539])) * 22d)) * 0.06d));
_ = J.M(J.Get(self, N.legs, ref S[6543]), N.forEach, ref S[6544], J.F2((_332, g_1034, i_1035) => (Val)(J.Set(J.Get(g_1034, N.rotation, ref S[6547]), N.x, ref S[6548], (Lib.Sin(((J.N(J.Get(self, N.t, ref S[6546])) * 18d) + (J.N(i_1035) * 1.7d))) * 0.6d)))));
if ((J.Gn(self, N.pinT, ref S[6550]) <= 0d)) { _ = J.M(self, N.tearFree, ref S[6551]);
}
_ = J.M(self, N.pose, ref S[6552]);
return default(Val);
}
_ = J.Set(J.Get(J.Get(self, N.body, ref S[6555]), N.rotation, ref S[6556]), N.z, ref S[6557], 0d);
if (J.Eq(J.Get(self, N.phase, ref S[6558]), (Val)("stalk"))) { _ = face_1016(J.Xn(toP_1013, ref S[6559]), J.Zn(toP_1013, ref S[6560]), 3d);
if ((dP_1014 > 5d)) { _ = move_1015((Lib.Sin(J.Gn(self, N.yaw, ref S[6561])) * 3.2d), (Lib.Cos(J.Gn(self, N.yaw, ref S[6562])) * 3.2d));
}
_ = J.M(J.Get(self, N.legs, ref S[6563]), N.forEach, ref S[6564], J.F2((_333, g_1036, i_1037) => (Val)(J.Set(J.Get(g_1036, N.rotation, ref S[6567]), N.x, ref S[6568], (Lib.Sin(((J.N(J.Get(self, N.t, ref S[6566])) * 7d) + ((J.N(i_1037) % 2d) * Math.PI))) * 0.4d)))));
if ((J.Set(self, N.phT, ref S[6572], (J.Gn(self, N.phT, ref S[6571]) - J.N(dt_1009))) <= 0d)) { _ = J.Set(self, N.phase, ref S[6573], "paw");
_ = J.Set(self, N.phT, ref S[6574], 0.9d);
_ = M_audio.sfx_20((Val)("dodge"), default(Val));
}
} else if (J.Eq(J.Get(self, N.phase, ref S[6575]), (Val)("paw"))) { _ = face_1016(J.Xn(toP_1013, ref S[6576]), J.Zn(toP_1013, ref S[6577]), 6d);
_ = J.Set(J.Get(J.At(J.Get(self, N.legs, ref S[6581]), 2d), N.rotation, ref S[6582]), N.x, ref S[6583], (Lib.Sin((J.N(J.Get(self, N.t, ref S[6580])) * 16d)) * 0.8d));
if ((Lib.Random() < (J.N(dt_1009) * 20d))) { _ = M_fx.spawn_19(J.M(v3b_31, N.set, ref S[6584], (J.Xn(p_1012, ref S[6585]) + (Lib.Sin(J.Gn(self, N.yaw, ref S[6586])) * 1.5d)), (J.Yn(p_1012, ref S[6587]) + 0.2d), (J.Zn(p_1012, ref S[6588]) + (Lib.Cos(J.Gn(self, N.yaw, ref S[6589])) * 1.5d))), J.O(L5, ((Lib.Random() - 0.5d) * 2d), 1.5d, ((Lib.Random() - 0.5d) * 2d)), J.O(L6, 10129536d, 0.6d, 0.6d));
}
if ((J.Set(self, N.phT, ref S[6593], (J.Gn(self, N.phT, ref S[6592]) - J.N(dt_1009))) <= 0d)) { _ = J.Set(self, N.phase, ref S[6594], "charge");
_ = J.Set(self, N.phT, ref S[6595], 1.5d);
_ = J.M(J.Get(self, N.dir, ref S[6596]), N.set, ref S[6597], Lib.Sin(J.Gn(self, N.yaw, ref S[6598])), 0d, Lib.Cos(J.Gn(self, N.yaw, ref S[6599])));
_ = M_audio.sfx_20((Val)("thud"), default(Val));
_ = J.M(G_1010, N.hintOnce, ref S[6600], "lode-guard-charge", "It charges! Jump aside, or lead it past a cool stone.", 6d);
}
} else if (J.Eq(J.Get(self, N.phase, ref S[6601]), (Val)("charge"))) { bool ok_1038 = move_1015((J.Xn(J.Get(self, N.dir, ref S[6602]), ref S[6603]) * (14d + (J.N(J.Get(self, N.anger, ref S[6604])) * 1.5d))), (J.Zn(J.Get(self, N.dir, ref S[6605]), ref S[6606]) * (14d + (J.N(J.Get(self, N.anger, ref S[6607])) * 1.5d))));
_ = J.M(J.Get(self, N.legs, ref S[6608]), N.forEach, ref S[6609], J.F2((_334, g_1039, i_1040) => (Val)(J.Set(J.Get(g_1039, N.rotation, ref S[6612]), N.x, ref S[6613], (Lib.Sin(((J.N(J.Get(self, N.t, ref S[6611])) * 20d) + ((J.N(i_1040) % 2d) * Math.PI))) * 0.7d)))));
if ((!ok_1038 || (J.Set(self, N.phT, ref S[6617], (J.Gn(self, N.phT, ref S[6616]) - J.N(dt_1009))) <= 0d))) { _ = J.M(self, N.ringOut, ref S[6618], J.M(p_1012, N.clone, ref S[6619]), 13154464d, 8d);
_ = J.Set(self, N.runs, ref S[6621], J.Add((J.T(out Val t363, J.Get(self, N.runs, ref S[6620])) ? t363 : (Val)(0d)), (Val)(1d)));
if (J.Le(J.Get(self, N.runs, ref S[6624]), J.Get(self, N.anger, ref S[6625]))) { _ = J.Set(self, N.phase, ref S[6626], "paw");
_ = J.Set(self, N.phT, ref S[6627], 0.55d);
_ = M_audio.sfx_20((Val)("growl"), default(Val));
} else { _ = J.Set(self, N.runs, ref S[6628], 0d);
_ = J.Set(self, N.phase, ref S[6629], "stalk");
_ = J.Set(self, N.phT, ref S[6630], 2.2d);
}
}
}


_ = J.M(self, N.touch, ref S[6631], 2.2d, 3.2d);
_ = J.M(self, N.pose, ref S[6632]);
return default(Val);
}
public static Val Ram_66_pose(Val self) { Val o_1041 = J.Get(self, N.obj, ref S[6633]);
_ = J.M(J.Get(o_1041, N.position, ref S[6634]), N.copy, ref S[6635], J.Get(self, N.pos, ref S[6636]));
_ = J.M(J.Get(o_1041, N.rotation, ref S[6637]), N.set, ref S[6638], 0d, J.Get(self, N.yaw, ref S[6639]), 0d);
{ Arr t364 = J.It(J.Get(self, N.eyes, ref S[6640])); for (int it364 = 0; it364 < t364.n; it364++) { Val m_1042 = t364.a[it364];
{ _ = J.M(J.Get(J.Get(m_1042, N.material, ref S[6641]), N.color, ref S[6642]), N.setHex, ref S[6643], (J.Eq(J.Get(self, N.phase, ref S[6644]), (Val)("pinned")) ? 10143999d : 16756816d));
} } }
_ = J.M(J.Get(J.Get(self, N.glow, ref S[6645]), N.scale, ref S[6646]), N.setScalar, ref S[6647], (J.Eq(J.Get(self, N.phase, ref S[6648]), (Val)("pinned")) ? 5d : 0.01d));
return default(Val);
}
public static Val Ram_66_fireAt(Val self, Val pos_1043, Val r_1044) { if ((!J.T(J.Get(self, N.awake, ref S[6649])) || (J.N(J.M(pos_1043, N.distanceTo, ref S[6652], J.M(self, N.hitSphere, ref S[6653]))) > J.N(J.Add((Val)(2.6d), r_1044))))) { return (Val)(false);
}
if (J.T(J.Get(self, N.open, ref S[6654]))) { _ = J.M(self, N.hurt, ref S[6655], 1d, J.M(pos_1043, N.clone, ref S[6656]));
} else { _ = J.M(self, N.clang, ref S[6657], J.M(pos_1043, N.clone, ref S[6658]));
}
return (Val)(true);
}
public static Val Ram_66_waterAt(Val self, Val pos_1045, Val r_1046) { if ((!J.T(J.Get(self, N.awake, ref S[6659])) || (J.N(J.M(pos_1045, N.distanceTo, ref S[6662], J.M(self, N.hitSphere, ref S[6663]))) > J.N(J.Add((Val)(2.6d), r_1046))))) { return (Val)(false);
}
if (J.T(J.Get(self, N.open, ref S[6664]))) { _ = J.M(self, N.hurt, ref S[6665], 1d, J.M(pos_1045, N.clone, ref S[6666]));
} else { _ = J.M(self, N.clang, ref S[6667], J.M(pos_1045, N.clone, ref S[6668]));
}
return (Val)(true);
}
public static Val Ram_66_gust(Val self, Val pl_1047, Val f_1048) { if ((!J.T(J.Get(self, N.awake, ref S[6669])) || !J.T(J.Get(self, N.open, ref S[6670])))) { return default(Val);
}
double dx_1049 = (J.Xn(J.Get(self, N.pos, ref S[6671]), ref S[6672]) - J.Xn(J.Get(pl_1047, N.pos, ref S[6673]), ref S[6674]));
double dz_1050 = (J.Zn(J.Get(self, N.pos, ref S[6675]), ref S[6676]) - J.Zn(J.Get(pl_1047, N.pos, ref S[6677]), ref S[6678]));
double d_1051 = Lib.Hypot(dx_1049, dz_1050);
if (((d_1051 < 9d) && ((((dx_1049 * J.Xn(f_1048, ref S[6681])) + (dz_1050 * J.Zn(f_1048, ref S[6682]))) / (J.T(out double t366, d_1051) ? t366 : 1d)) > 0.4d))) { _ = J.M(self, N.hurt, ref S[6683], 1d, J.M(J.M(self, N.hitSphere, ref S[6684]), N.clone, ref S[6685]));
}
return default(Val);
}
public static Val Ram_66_pound(Val self, Val q_1052) { if ((J.T(J.Get(self, N.open, ref S[6686])) && (Lib.Hypot((J.Xn(q_1052, ref S[6693]) - J.Xn(J.Get(self, N.pos, ref S[6694]), ref S[6695])), (J.Zn(q_1052, ref S[6696]) - J.Zn(J.Get(self, N.pos, ref S[6697]), ref S[6698]))) < 5d))) { _ = J.M(self, N.hurt, ref S[6699], 2d, J.M(q_1052, N.clone, ref S[6700]));
}
return default(Val);
}
public static Val Ram_66_solidHit(Val self, Val pos_1053) { return (J.T(out Val t367, J.Get(self, N.awake, ref S[6701])) ? (Val)((J.N(J.M(pos_1053, N.distanceTo, ref S[6704], J.M(self, N.hitSphere, ref S[6705]))) < 2.2d)) : t367);
}
public static Val Ram_66_targets(Val self, Val consider_1054, Val wantFire_1055, Val wantWater_1056) { if (!J.T(J.Get(self, N.awake, ref S[6706]))) { return default(Val);
}
Val k_1057 = J.Get(J.Get(J.Get(self, N.G, ref S[6707]), N.spells, ref S[6708]), N.kind, ref S[6709]);
Val p_1058 = J.Get(J.Get(J.Get(self, N.G, ref S[6710]), N.player, ref S[6711]), N.pos, ref S[6712]);
if ((J.T(J.Get(self, N.open, ref S[6713])) && ((J.T(wantFire_1055) || J.Eq(k_1057, (Val)("ember"))) || J.Eq(k_1057, (Val)("gale"))))) { _ = J.C(consider_1054, J.M(J.M(self, N.hitSphere, ref S[6714]), N.clone, ref S[6715]), 0.5d);
}
if (((J.T(wantWater_1056) || J.Eq(k_1057, (Val)("tide"))) && !J.T(J.Get(self, N.open, ref S[6716])))) { { Arr t368 = J.It(J.M(self, N.stones, ref S[6717])); for (int it368 = 0; it368 < t368.n; it368++) { Val m_1059 = t368.a[it368];
{ if ((J.T(J.Get(m_1059, N.hot, ref S[6718])) && (Lib.Hypot((J.Xn(J.Get(m_1059, N.pos, ref S[6725]), ref S[6726]) - J.Xn(p_1058, ref S[6727])), (J.Zn(J.Get(m_1059, N.pos, ref S[6728]), ref S[6729]) - J.Zn(p_1058, ref S[6730]))) < 22d))) { _ = J.C(consider_1054, J.M(J.Get(J.Get(self, N.G, ref S[6731]), N.lode, ref S[6732]), N.aimPt, ref S[6733], m_1059), 0.45d);
}
} } }
}
return default(Val);
}
public static Val Daubgiant_68_ctor(Val self, Val G_1060) { _ = Guardian_35_ctor(self, G_1060, "slip", "the Daubgiant", "slip", 9d, 3d);
_ = J.Set(self, N.heartKey, ref S[6734], "heart30");
_ = J.Set(self, N.intro, ref S[6735], "Soft as river clay");
_ = J.Set(self, N.hint, ref S[6736], "Every blow sinks into soft clay. Bake it hard first: then it cracks.");
_ = J.Set(self, N.home, ref S[6741], M_world.P_148((Val)("slip"), J.Xn(J.Get(M_world.SD_98, N.guard, ref S[6737]), ref S[6738]), J.Zn(J.Get(M_world.SD_98, N.guard, ref S[6739]), ref S[6740]), 0d));
_ = J.Set(self, N.pool, ref S[6746], M_world.P_148((Val)("slip"), J.Xn(J.Get(M_world.SD_98, N.pool, ref S[6742]), ref S[6743]), J.Zn(J.Get(M_world.SD_98, N.pool, ref S[6744]), ref S[6745]), 0d));
_ = J.M(J.Get(self, N.pos, ref S[6747]), N.copy, ref S[6748], J.Get(self, N.home, ref S[6749]));
_ = J.Set(self, N.yaw, ref S[6750], 0d);
_ = J.Set(self, N.bakeT, ref S[6751], 0d);
_ = J.Set(self, N.shotT, ref S[6752], 2d);
_ = J.Set(self, N.stompT, ref S[6753], 5d);
_ = J.Set(self, N.mat, ref S[6754], M_beasts.skin_7(J.O(L28, 1d, 12893360d)));
Val add_1061(Val par_1063, Val geo_1064, Val mat_1065, Val x_1066, Val y_1067, Val z_1068) { Val m_1069 = (Val)new Three.Mesh(geo_1064, mat_1065);
_ = J.M(J.Get(m_1069, N.position, ref S[6755]), N.set, ref S[6756], x_1066, y_1067, z_1068);
_ = J.Set(m_1069, N.castShadow, ref S[6757], true);
_ = J.M(par_1063, N.add, ref S[6758], m_1069);
return m_1069;
}
Val b_1062 = J.Set(self, N.body, ref S[6759], (Val)new Three.Group());
_ = J.M(J.Get(self, N.obj, ref S[6760]), N.add, ref S[6761], b_1062);
{ Val q_1070 = J.M(M_beasts.BEASTS_24, N.daub, ref S[6762], b_1062, J.Get(self, N.mat, ref S[6763]));
_ = J.Set(self, N.arms, ref S[6765], J.Get(q_1070, N.arms, ref S[6764]));
_ = J.Set(self, N.legs, ref S[6767], J.Get(q_1070, N.legs, ref S[6766]));
_ = J.Set(self, N.eyes, ref S[6769], J.Get(q_1070, N.eyes, ref S[6768]));
}
{ Val pm_1071 = lvl_34((Val)new Three.Mesh((Val)new Three.CircleGeometry((J.Gn(J.Get(M_world.SD_98, N.pool, ref S[6770]), N.r, ref S[6771]) * 1.6d), 20d), (Val)new Three.MeshLambertMaterial(J.O(L2, 6974056d))), (Val)("slip"));
_ = J.Set(J.Get(pm_1071, N.rotation, ref S[6773]), N.x, ref S[6774], ((-Math.PI) / 2d));
_ = J.M(J.M(J.Get(pm_1071, N.position, ref S[6775]), N.copy, ref S[6776], J.Get(self, N.pool, ref S[6777])), N.setY, ref S[6778], (J.Yn(J.Get(self, N.pool, ref S[6779]), ref S[6780]) + 0.06d));
_ = J.M(J.Get(G_1060, N.scene, ref S[6781]), N.add, ref S[6782], pm_1071);
}
_ = J.Set(self, N.glow, ref S[6783], M_fx.glowSprite_24((Val)(16751184d), 0.01d, 0.7d));
_ = J.Set(J.Get(J.Get(self, N.glow, ref S[6786]), N.position, ref S[6787]), N.y, ref S[6788], 3d);
_ = J.M(J.Get(self, N.obj, ref S[6789]), N.add, ref S[6790], J.Get(self, N.glow, ref S[6791]));
_ = J.M(self, N.sleepPose, ref S[6792]);
return default(Val);
}
public static Val Daubgiant_68_sleepPose(Val self) { _ = J.M(J.Get(self, N.pos, ref S[6793]), N.copy, ref S[6794], J.Get(self, N.home, ref S[6795]));
_ = J.Set(J.Get(self, N.pos, ref S[6803]), N.y, ref S[6804], M_world.groundAt_145(J.Xn(J.Get(self, N.pos, ref S[6797]), ref S[6798]), J.Zn(J.Get(self, N.pos, ref S[6799]), ref S[6800]), (J.Yn(J.Get(self, N.pos, ref S[6801]), ref S[6802]) + 4d)));
_ = J.Set(self, N.bakeT, ref S[6805], 0d);
_ = J.M(self, N.look, ref S[6806]);
_ = J.M(J.Get(J.Get(self, N.obj, ref S[6807]), N.position, ref S[6808]), N.copy, ref S[6809], J.Get(self, N.pos, ref S[6810]));
_ = J.M(J.Get(J.Get(self, N.obj, ref S[6811]), N.rotation, ref S[6812]), N.set, ref S[6813], 0d, 0d, 0d);
_ = J.M(J.Get(J.Get(self, N.body, ref S[6814]), N.scale, ref S[6815]), N.set, ref S[6816], 1d, 0.92d, 1d);
_ = J.Set(J.Get(self, N.obj, ref S[6819]), N.visible, ref S[6820], !J.T(J.Get(self, N.dead, ref S[6818])));
return default(Val);
}
public static Val Daubgiant_68_get_open(Val self) { return (Val)((J.Gn(self, N.bakeT, ref S[6822]) > 0d));
}
public static Val Daubgiant_68_hitSphere(Val self) { return J.M(v3b_31, N.set, ref S[6823], J.X(J.Get(self, N.pos, ref S[6824]), ref S[6825]), (J.Yn(J.Get(self, N.pos, ref S[6826]), ref S[6827]) + 3d), J.Z(J.Get(self, N.pos, ref S[6828]), ref S[6829]));
}
public static Val Daubgiant_68_close(Val self) { _ = J.Set(self, N.bakeT, ref S[6831], Lib.Min(J.Gn(self, N.bakeT, ref S[6830]), 0.4d));
return default(Val);
}
public static Val Daubgiant_68_look(Val self) { _ = J.M(J.Get(J.Get(self, N.mat, ref S[6832]), N.color, ref S[6833]), N.setHex, ref S[6834], ((J.Gn(self, N.bakeT, ref S[6836]) > 0d) ? 14710856d : 12893360d));
return default(Val);
}
public static Val Daubgiant_68_bake(Val self) { Val G_1072 = J.Get(self, N.G, ref S[6837]);
_ = J.Set(self, N.bakeT, ref S[6838], BAKE_T_67);
_ = J.Set(self, N.took, ref S[6839], 0d);
_ = J.M(self, N.look, ref S[6840]);
_ = M_audio.sfx_20((Val)("brazier"), default(Val));
_ = M_fx.burst_22(J.M(J.M(self, N.hitSphere, ref S[6841]), N.clone, ref S[6842]), J.O(L1, 50d, 16751184d, 7d, 0.8d, 0.55d, 2d));
_ = J.M(J.Get(G_1072, N.ui, ref S[6843]), N.banner, ref S[6844], "baked hard", "Brittle!", "Crack it before it softens");
_ = J.M(G_1072, N.hintOnce, ref S[6845], "slip-guard-open", "Baked hard and brittle: hit it now, or pound the ground beside it. It will make for its pool.", 6d);
return default(Val);
}
public static Val Daubgiant_68_soften(Val self, Val quiet_1073) { _ = J.Set(self, N.bakeT, ref S[6846], 0d);
_ = J.M(self, N.look, ref S[6847]);
if (!J.T(quiet_1073)) { _ = M_audio.sfx_20((Val)("splash"), default(Val));
_ = M_fx.burst_22(J.M(J.M(self, N.hitSphere, ref S[6848]), N.clone, ref S[6849]), J.O(L0, 30d, 14215408d, 5d, 0.7d, 0.5d));
}
return default(Val);
}
public static Val Daubgiant_68_update(Val self, Val dt_1074) { Val p_1077 = default(Val);
if (J.T(J.Get(self, N.dead, ref S[6850]))) { _ = J.Set(J.Get(self, N.obj, ref S[6852]), N.visible, ref S[6853], false);
return default(Val);
}
if (!J.T(J.M(self, N.tick, ref S[6854], dt_1074))) { _ = J.M(J.Get(J.Get(self, N.obj, ref S[6855]), N.position, ref S[6856]), N.copy, ref S[6857], J.Get(self, N.pos, ref S[6858]));
return default(Val);
}
Val G_1075 = J.Get(self, N.G, ref S[6859]);
Val pl_1076 = J.Get(G_1075, N.player, ref S[6860]);
p_1077 = J.Get(self, N.pos, ref S[6861]);
Val toP_1078 = J.M(v3_30, N.set, ref S[6862], (J.Xn(J.Get(pl_1076, N.pos, ref S[6863]), ref S[6864]) - J.Xn(p_1077, ref S[6865])), 0d, (J.Zn(J.Get(pl_1076, N.pos, ref S[6866]), ref S[6867]) - J.Zn(p_1077, ref S[6868])));
double dP_1079 = (J.T(out double t374, J.N(J.M(toP_1078, N.length, ref S[6869]))) ? t374 : 1d);
bool move_1080(double vx_1083, double vz_1084) { double nx_1085 = (J.Xn(p_1077, ref S[6870]) + (vx_1083 * J.N(dt_1074)));
double nz_1086 = (J.Zn(p_1077, ref S[6871]) + (vz_1084 * J.N(dt_1074)));
double gy_1087 = M_world.groundAt_145(nx_1085, nz_1086, (J.Yn(p_1077, ref S[6872]) + 2d));
if ((((gy_1087 == (-double.PositiveInfinity)) || (gy_1087 < (J.Yn(p_1077, ref S[6874]) - 2.5d))) || (Lib.Hypot((nx_1085 - J.Xn(J.Get(self, N.home, ref S[6879]), ref S[6880])), (nz_1086 - J.Zn(J.Get(self, N.home, ref S[6881]), ref S[6882]))) > 22d))) { return false;
}
_ = J.Set(p_1077, N.x, ref S[6883], nx_1085);
_ = J.Set(p_1077, N.z, ref S[6884], nz_1086);
_ = J.Set(p_1077, N.y, ref S[6885], gy_1087);
return true;
}
Val face_1081(double x_1088, double z_1089, double k_1090) { double want_1091 = Lib.Atan2(x_1088, z_1089);
double d_1092 = (want_1091 - J.Gn(self, N.yaw, ref S[6886]));
_ = (d_1092 = Lib.Atan2(Lib.Sin(d_1092), Lib.Cos(d_1092)));
_ = J.Set(self, N.yaw, ref S[6888], (J.Gn(self, N.yaw, ref S[6887]) + Lib.Max(((-k_1090) * J.N(dt_1074)), Lib.Min((k_1090 * J.N(dt_1074)), d_1092))));
return default(Val);
}
Val walk_1082(double k_1093) { _ = J.M(J.Get(self, N.legs, ref S[6889]), N.forEach, ref S[6890], J.F2((_355, g_1094, i_1095) => (Val)(J.Set(J.Get(g_1094, N.rotation, ref S[6893]), N.x, ref S[6894], (Lib.Sin(((J.N(J.Get(self, N.t, ref S[6892])) * k_1093) + (J.N(i_1095) * Math.PI))) * 0.5d)))));
_ = J.M(J.Get(self, N.arms, ref S[6895]), N.forEach, ref S[6896], J.F2((_356, g_1096, i_1097) => (Val)(J.Set(J.Get(g_1096, N.rotation, ref S[6899]), N.x, ref S[6900], ((-Lib.Sin(((J.N(J.Get(self, N.t, ref S[6898])) * k_1093) + (J.N(i_1097) * Math.PI)))) * 0.4d)))));
return default(Val);
}
if (J.T(J.Get(self, N.open, ref S[6901]))) { _ = J.Set(self, N.bakeT, ref S[6903], (J.Gn(self, N.bakeT, ref S[6902]) - J.N(dt_1074)));
double tx_1098 = (J.Xn(J.Get(self, N.pool, ref S[6904]), ref S[6905]) - J.Xn(p_1077, ref S[6906]));
double tz_1099 = (J.Zn(J.Get(self, N.pool, ref S[6907]), ref S[6908]) - J.Zn(p_1077, ref S[6909]));
double d_1100 = Lib.Hypot(tx_1098, tz_1099);
_ = face_1081(tx_1098, tz_1099, 2d);
if ((d_1100 > 1.5d)) { _ = move_1080(((tx_1098 / d_1100) * 1.6d), ((tz_1099 / d_1100) * 1.6d));
}
_ = walk_1082(4d);
if ((Lib.Random() < (J.N(dt_1074) * 6d))) { _ = M_fx.spawn_19(J.M(v3b_31, N.set, ref S[6910], (J.Xn(p_1077, ref S[6911]) + ((Lib.Random() - 0.5d) * 2d)), ((J.Yn(p_1077, ref S[6912]) + 3d) + (Lib.Random() * 2d)), (J.Zn(p_1077, ref S[6913]) + ((Lib.Random() - 0.5d) * 2d))), J.O(L5, 0d, 1.2d, 0d), J.O(L6, 16751184d, 0.6d, 0.4d));
}
if (((d_1100 < 1.8d) && (J.Gn(self, N.bakeT, ref S[6915]) > 0.6d))) { _ = J.Set(self, N.bakeT, ref S[6916], 0.6d);
_ = J.M(G_1075, N.hintOnce, ref S[6917], "slip-guard-pool", "Back in its pool, the clay goes soft again.", 5d);
}
if ((J.Gn(self, N.bakeT, ref S[6919]) <= 0d)) { _ = J.M(self, N.soften, ref S[6920]);
_ = J.Set(self, N.shotT, ref S[6921], 1.5d);
}
} else { _ = face_1081(J.Xn(toP_1078, ref S[6922]), J.Zn(toP_1078, ref S[6923]), 2.5d);
if ((dP_1079 > 6d)) { _ = move_1080((Lib.Sin(J.Gn(self, N.yaw, ref S[6924])) * 2.6d), (Lib.Cos(J.Gn(self, N.yaw, ref S[6925])) * 2.6d));
}
_ = walk_1082(5d);
if ((J.Set(self, N.shotT, ref S[6929], (J.Gn(self, N.shotT, ref S[6928]) - J.N(dt_1074))) <= 0d)) { _ = J.Set(self, N.shotT, ref S[6930], 2.4d);
Val from_1101 = J.M(J.M(v3b_31, N.set, ref S[6931], J.X(p_1077, ref S[6932]), (J.Yn(p_1077, ref S[6933]) + 4.4d), J.Z(p_1077, ref S[6934])), N.clone, ref S[6935]);
_ = J.M(self, N.shoot, ref S[6936], from_1101, J.M(J.M(J.Get(pl_1076, N.pos, ref S[6937]), N.clone, ref S[6938]), N.setY, ref S[6939], (J.Yn(J.Get(pl_1076, N.pos, ref S[6940]), ref S[6941]) + 0.8d)), 13d, 9075304d, 0.25d);
_ = J.Set(J.Get(J.At(J.Get(self, N.arms, ref S[6944]), 1d), N.rotation, ref S[6945]), N.x, ref S[6946], (-2d));
}
if ((J.Set(self, N.stompT, ref S[6950], (J.Gn(self, N.stompT, ref S[6949]) - J.N(dt_1074))) <= 0d)) { _ = J.Set(self, N.stompT, ref S[6951], 6.5d);
_ = J.M(self, N.ringOut, ref S[6952], J.M(p_1077, N.clone, ref S[6953]), 11573886d, 8d);
_ = J.M(G_1075, N.shake, ref S[6954], 0.4d);
}
}
_ = J.M(self, N.touch, ref S[6955], 2d, 5d);
_ = J.M(self, N.pose, ref S[6956]);
return default(Val);
}
public static Val Daubgiant_68_pose(Val self) { Val o_1102 = J.Get(self, N.obj, ref S[6957]);
_ = J.M(J.Get(o_1102, N.position, ref S[6958]), N.copy, ref S[6959], J.Get(self, N.pos, ref S[6960]));
_ = J.M(J.Get(o_1102, N.rotation, ref S[6961]), N.set, ref S[6962], 0d, J.Get(self, N.yaw, ref S[6963]), 0d);
_ = J.M(J.Get(J.Get(self, N.glow, ref S[6964]), N.scale, ref S[6965]), N.setScalar, ref S[6966], (J.T(J.Get(self, N.open, ref S[6967])) ? 4d : 0.01d));
_ = J.Set(J.Get(J.Get(self, N.body, ref S[6972]), N.position, ref S[6973]), N.y, ref S[6974], (J.T(J.Get(self, N.open, ref S[6970])) ? 0d : (Lib.Sin((J.N(J.Get(self, N.t, ref S[6971])) * 3d)) * 0.06d)));
return default(Val);
}
public static Val Daubgiant_68_fireAt(Val self, Val pos_1103, Val r_1104) { if ((!J.T(J.Get(self, N.awake, ref S[6975])) || (J.N(J.M(pos_1103, N.distanceTo, ref S[6978], J.M(self, N.hitSphere, ref S[6979]))) > J.N(J.Add((Val)(2.8d), r_1104))))) { return (Val)(false);
}
if (J.T(J.Get(self, N.open, ref S[6980]))) { _ = J.M(self, N.hurt, ref S[6981], 1d, J.M(pos_1103, N.clone, ref S[6982]));
} else { _ = J.M(self, N.bake, ref S[6983]);
}
return (Val)(true);
}
public static Val Daubgiant_68_waterAt(Val self, Val pos_1105, Val r_1106) { if ((!J.T(J.Get(self, N.awake, ref S[6984])) || (J.N(J.M(pos_1105, N.distanceTo, ref S[6987], J.M(self, N.hitSphere, ref S[6988]))) > J.N(J.Add((Val)(2.8d), r_1106))))) { return (Val)(false);
}
if (J.T(J.Get(self, N.open, ref S[6989]))) { _ = J.M(self, N.soften, ref S[6990]);
_ = J.M(J.Get(self, N.G, ref S[6991]), N.hintOnce, ref S[6992], "slip-guard-wet", "Water softens it again. Not that!", 5d);
}
return (Val)(true);
}
public static Val Daubgiant_68_gust(Val self, Val pl_1107, Val f_1108) { if (!J.T(J.Get(self, N.awake, ref S[6993]))) { return default(Val);
}
double dx_1109 = (J.Xn(J.Get(self, N.pos, ref S[6994]), ref S[6995]) - J.Xn(J.Get(pl_1107, N.pos, ref S[6996]), ref S[6997]));
double dz_1110 = (J.Zn(J.Get(self, N.pos, ref S[6998]), ref S[6999]) - J.Zn(J.Get(pl_1107, N.pos, ref S[7000]), ref S[7001]));
double d_1111 = Lib.Hypot(dx_1109, dz_1110);
if (((d_1111 < 9d) && ((((dx_1109 * J.Xn(f_1108, ref S[7004])) + (dz_1110 * J.Zn(f_1108, ref S[7005]))) / (J.T(out double t380, d_1111) ? t380 : 1d)) > 0.4d))) { if (J.T(J.Get(self, N.open, ref S[7006]))) { _ = J.M(self, N.hurt, ref S[7007], 1d, J.M(J.M(self, N.hitSphere, ref S[7008]), N.clone, ref S[7009]));
} else { _ = J.M(self, N.clang, ref S[7010], J.M(J.M(self, N.hitSphere, ref S[7011]), N.clone, ref S[7012]));
}
}
return default(Val);
}
public static Val Daubgiant_68_pound(Val self, Val q_1112) { if ((J.T(J.Get(self, N.open, ref S[7013])) && (Lib.Hypot((J.Xn(q_1112, ref S[7020]) - J.Xn(J.Get(self, N.pos, ref S[7021]), ref S[7022])), (J.Zn(q_1112, ref S[7023]) - J.Zn(J.Get(self, N.pos, ref S[7024]), ref S[7025]))) < 5.5d))) { _ = J.M(self, N.hurt, ref S[7026], 2d, J.M(q_1112, N.clone, ref S[7027]));
}
return default(Val);
}
public static Val Daubgiant_68_solidHit(Val self, Val pos_1113) { return (J.T(out Val t381, J.Get(self, N.awake, ref S[7028])) ? (Val)((J.N(J.M(pos_1113, N.distanceTo, ref S[7031], J.M(self, N.hitSphere, ref S[7032]))) < 2.4d)) : t381);
}
public static Val Daubgiant_68_targets(Val self, Val consider_1114, Val wantFire_1115, Val wantWater_1116) { if (!J.T(J.Get(self, N.awake, ref S[7033]))) { return default(Val);
}
Val k_1117 = J.Get(J.Get(J.Get(self, N.G, ref S[7034]), N.spells, ref S[7035]), N.kind, ref S[7036]);
if (((J.T(wantFire_1115) || J.Eq(k_1117, (Val)("ember"))) || (J.T(J.Get(self, N.open, ref S[7037])) && J.Eq(k_1117, (Val)("gale"))))) { _ = J.C(consider_1114, J.M(J.M(self, N.hitSphere, ref S[7038]), N.clone, ref S[7039]), 0.5d);
}
return default(Val);
}
public static Val CanopyKing_74_ctor(Val self, Val G_1118) { _ = Guardian_35_ctor(self, G_1118, "sway", "the Canopy King", "sway", 9d, 3d);
_ = J.Set(self, N.heartKey, ref S[7040], "heart31");
_ = J.Set(self, N.intro, ref S[7041], "Lord of the high boughs");
_ = J.Set(self, N.hint, ref S[7042], "Up in the vines it is out of reach. Watch which vine it eyes, and burn that vine before it lands.");
_ = J.Set(self, N.home, ref S[7047], M_world.P_148((Val)("sway"), J.Xn(J.Get(M_world.SW_112, N.guard, ref S[7043]), ref S[7044]), J.Zn(J.Get(M_world.SW_112, N.guard, ref S[7045]), ref S[7046]), 0d));
_ = J.M(J.Get(self, N.pos, ref S[7048]), N.copy, ref S[7049], J.Get(self, N.home, ref S[7050]));
_ = J.Set(self, N.yaw, ref S[7051], 0d);
_ = J.Set(self, N.mode, ref S[7052], "sleep");
_ = J.Set(self, N.vine, ref S[7053], (-1d));
_ = J.Set(self, N.next, ref S[7054], (-1d));
_ = J.Set(self, N.modeT, ref S[7055], 0d);
_ = J.Set(self, N.shotT, ref S[7056], 2d);
_ = J.Set(self, N.vy, ref S[7057], 0d);
_ = J.Set(self, N.H, ref S[7058], (Val)new Three.Vector3());
_ = J.Set(self, N.Hs, ref S[7059], (Val)new Three.Vector3());
Val b_1119 = J.Set(self, N.body, ref S[7060], (Val)new Three.Group());
_ = J.M(J.Get(self, N.obj, ref S[7061]), N.add, ref S[7062], b_1119);
{ Val q_1120 = J.M(M_beasts.BEASTS_24, N.king, ref S[7063], b_1119, M_beasts.skin_7(default(Val)));
_ = J.Set(self, N.arms, ref S[7065], J.Get(q_1120, N.arms, ref S[7064]));
_ = J.Set(self, N.legs, ref S[7067], J.Get(q_1120, N.legs, ref S[7066]));
_ = J.Set(self, N.eyes, ref S[7069], J.Get(q_1120, N.eyes, ref S[7068]));
}
_ = J.Set(self, N.glow, ref S[7070], M_fx.glowSprite_24((Val)(11071626d), 0.01d, 0.7d));
_ = J.Set(J.Get(J.Get(self, N.glow, ref S[7073]), N.position, ref S[7074]), N.y, ref S[7075], 2.3d);
_ = J.M(J.Get(self, N.obj, ref S[7076]), N.add, ref S[7077], J.Get(self, N.glow, ref S[7078]));
_ = J.M(self, N.sleepPose, ref S[7079]);
return default(Val);
}
public static Val CanopyKing_74_vines(Val self) { return (J.T(out Val t383, (J.NN(out Val t384, J.Get(J.Get(self, N.G, ref S[7080]), N.sway, ref S[7081])) ? J.Get(t384, N.kingVines, ref S[7082]) : default(Val))) ? t383 : J.A());
}
public static Val CanopyKing_74_hold(Val self, Val i_1121, Val out_1122) { Val l_1123 = J.GetK(J.M(self, N.vines, ref S[7083]), i_1121);
if (!J.T(l_1123)) { return J.M(out_1122, N.copy, ref S[7084], J.Get(self, N.home, ref S[7085]));
}
Val u_1124 = J.M(J.M(v3_30, N.subVectors, ref S[7086], J.Get(l_1123, N.T, ref S[7087]), J.Get(l_1123, N.A, ref S[7088])), N.normalize, ref S[7089]);
return J.M(J.M(out_1122, N.copy, ref S[7090], J.Get(l_1123, N.A, ref S[7091])), N.addScaledVector, ref S[7092], u_1124, Lib.Min(HOLD_72, (J.Gn(l_1123, N.Lc, ref S[7093]) - 0.5d)));
}
public static Val CanopyKing_74_whole(Val self, Val l_1125) { return (Val)((J.N(J.Get(l_1125, N.L, ref S[7096])) >= (J.N(J.Get(l_1125, N.L0, ref S[7097])) - 0.5d)));
}
public static Val CanopyKing_74_unmark(Val self) { { Arr t385 = J.It(J.M(self, N.vines, ref S[7098])); for (int it385 = 0; it385 < t385.n; it385++) { Val l_1126 = t385.a[it385];
{ _ = J.Set(l_1126, N.mark, ref S[7099], false);
} } }
return default(Val);
}
public static Val CanopyKing_74_sleepPose(Val self) { _ = J.Set(self, N.mode, ref S[7100], "sleep");
_ = J.M(self, N.unmark, ref S[7101]);
_ = J.M(J.M(J.Get(self, N.pos, ref S[7102]), N.copy, ref S[7103], J.Get(self, N.home, ref S[7104])), N.add, ref S[7105], J.M(v3_30, N.set, ref S[7106], 0d, 0d, 4.2d));
_ = J.Set(J.Get(self, N.pos, ref S[7114]), N.y, ref S[7115], M_world.groundAt_145(J.Xn(J.Get(self, N.pos, ref S[7108]), ref S[7109]), J.Zn(J.Get(self, N.pos, ref S[7110]), ref S[7111]), (J.Yn(J.Get(self, N.pos, ref S[7112]), ref S[7113]) + 4d)));
_ = J.Set(self, N.yaw, ref S[7116], 0d);
_ = J.M(J.Get(J.Get(self, N.obj, ref S[7117]), N.position, ref S[7118]), N.copy, ref S[7119], J.Get(self, N.pos, ref S[7120]));
_ = J.M(J.Get(J.Get(self, N.obj, ref S[7121]), N.rotation, ref S[7122]), N.set, ref S[7123], 0d, 0d, 0d);
_ = J.Set(J.Get(J.Get(self, N.body, ref S[7126]), N.position, ref S[7127]), N.y, ref S[7128], (-0.6d));
_ = J.M(J.Get(self, N.arms, ref S[7129]), N.forEach, ref S[7130], J.F1((_370, a_1127) => J.M(J.Get(a_1127, N.rotation, ref S[7131]), N.set, ref S[7132], 0d, 0d, 0d)));
_ = J.Set(J.Get(self, N.obj, ref S[7135]), N.visible, ref S[7136], !J.T(J.Get(self, N.dead, ref S[7134])));
return default(Val);
}
public static Val CanopyKing_74_reset(Val self) { _ = Guardian_35_reset(self);
_ = J.Set(self, N.vine, ref S[7137], (-1d));
return default(Val);
}
public static Val CanopyKing_74_get_open(Val self) { return (Val)(J.Eq(J.Get(self, N.mode, ref S[7138]), (Val)("down")));
}
public static Val CanopyKing_74_hitSphere(Val self) { return (J.Eq(J.Get(self, N.mode, ref S[7139]), (Val)("down")) ? J.M(v3b_31, N.set, ref S[7140], J.X(J.Get(self, N.pos, ref S[7141]), ref S[7142]), (J.Yn(J.Get(self, N.pos, ref S[7143]), ref S[7144]) + 1.2d), J.Z(J.Get(self, N.pos, ref S[7145]), ref S[7146])) : J.M(v3b_31, N.set, ref S[7147], J.X(J.Get(self, N.pos, ref S[7148]), ref S[7149]), (J.Yn(J.Get(self, N.pos, ref S[7150]), ref S[7151]) + 2.6d), J.Z(J.Get(self, N.pos, ref S[7152]), ref S[7153])));
}
public static Val CanopyKing_74_close(Val self) { if (J.Eq(J.Get(self, N.mode, ref S[7154]), (Val)("down"))) { _ = J.Set(self, N.modeT, ref S[7156], Lib.Min(J.Gn(self, N.modeT, ref S[7155]), 0.4d));
}
return default(Val);
}
public static Val CanopyKing_74_wake(Val self) { _ = Guardian_35_wake(self);
_ = J.M(self, N.climb, ref S[7157]);
return default(Val);
}
public static Val CanopyKing_74_pick(Val self, Val toPlayer_1128) { Val q_1131 = default(Val);
Val best_1132 = default(Val);
double bd_1133 = default(double);
Val G_1129 = J.Get(self, N.G, ref S[7158]);
Val vs_1130 = J.M(self, N.vines, ref S[7159]);
q_1131 = (J.T(toPlayer_1128) ? J.Get(J.Get(G_1129, N.player, ref S[7160]), N.pos, ref S[7161]) : J.Get(self, N.pos, ref S[7162]));
best_1132 = (Val)((-1d));
bd_1133 = 1000000000d;
_ = J.M(vs_1130, N.forEach, ref S[7163], J.F2((_377, l_1134, i_1135) => { if ((J.Eq(i_1135, J.Get(self, N.vine, ref S[7164])) || !J.T(J.M(self, N.whole, ref S[7165], l_1134)))) { return default(Val);
}
double d_1136 = Lib.Hypot((J.Xn(J.Get(l_1134, N.T, ref S[7166]), ref S[7167]) - J.Xn(q_1131, ref S[7168])), (J.Zn(J.Get(l_1134, N.T, ref S[7169]), ref S[7170]) - J.Zn(q_1131, ref S[7171])));
if ((d_1136 < bd_1133)) { _ = (bd_1133 = d_1136);
_ = (best_1132 = i_1135);
}
return default(Val);
}));
return best_1132;
}
public static Val CanopyKing_74_climb(Val self) { Val j_1137 = J.M(self, N.pick, ref S[7172], false);
if ((J.N(j_1137) < 0d)) { _ = J.Set(self, N.mode, ref S[7173], "wait");
return default(Val);
}
_ = J.Set(self, N.vine, ref S[7174], (-1d));
_ = J.Set(self, N.next, ref S[7175], j_1137);
_ = J.Set(self, N.mode, ref S[7176], "leap");
_ = J.Set(self, N.modeT, ref S[7177], 0d);
_ = J.M(J.Get(self, N.Hs, ref S[7178]), N.set, ref S[7179], J.X(J.Get(self, N.pos, ref S[7180]), ref S[7181]), (J.Yn(J.Get(self, N.pos, ref S[7182]), ref S[7183]) + BELOW_73), J.Z(J.Get(self, N.pos, ref S[7184]), ref S[7185]));
_ = M_audio.sfx_20((Val)("jump"), default(Val));
return default(Val);
}
public static Val CanopyKing_74_update(Val self, Val dt_1138) { Val p_1141 = default(Val);
if (J.T(J.Get(self, N.dead, ref S[7186]))) { _ = J.Set(J.Get(self, N.obj, ref S[7188]), N.visible, ref S[7189], false);
return default(Val);
}
if (!J.T(J.M(self, N.tick, ref S[7190], dt_1138))) { _ = J.M(J.Get(J.Get(self, N.obj, ref S[7191]), N.position, ref S[7192]), N.copy, ref S[7193], J.Get(self, N.pos, ref S[7194]));
return default(Val);
}
Val G_1139 = J.Get(self, N.G, ref S[7195]);
Val pl_1140 = J.Get(G_1139, N.player, ref S[7196]);
p_1141 = J.Get(self, N.pos, ref S[7197]);
Val vs_1142 = J.M(self, N.vines, ref S[7198]);
_ = J.Set(self, N.modeT, ref S[7200], J.Add(J.Get(self, N.modeT, ref S[7199]), dt_1138));
Val face_1143(double x_1144, double z_1145, double k_1146) { double want_1147 = Lib.Atan2((x_1144 - J.Xn(p_1141, ref S[7201])), (z_1145 - J.Zn(p_1141, ref S[7202])));
double d_1148 = (want_1147 - J.Gn(self, N.yaw, ref S[7203]));
_ = (d_1148 = Lib.Atan2(Lib.Sin(d_1148), Lib.Cos(d_1148)));
_ = J.Set(self, N.yaw, ref S[7205], (J.Gn(self, N.yaw, ref S[7204]) + Lib.Max(((-k_1146) * J.N(dt_1138)), Lib.Min((k_1146 * J.N(dt_1138)), d_1148))));
return default(Val);
}
_ = J.Set(J.Get(J.Get(self, N.body, ref S[7208]), N.position, ref S[7209]), N.y, ref S[7210], 0d);
_ = J.Set(J.Get(J.Get(self, N.obj, ref S[7213]), N.rotation, ref S[7214]), N.x, ref S[7215], 0d);
if ((J.Eq(J.Get(self, N.mode, ref S[7216]), (Val)("hang")) || J.Eq(J.Get(self, N.mode, ref S[7217]), (Val)("eye")))) { Val l_1149 = J.GetK(vs_1142, J.Get(self, N.vine, ref S[7218]));
_ = J.M(self, N.hold, ref S[7219], J.Get(self, N.vine, ref S[7220]), J.Get(self, N.H, ref S[7221]));
_ = J.M(p_1141, N.set, ref S[7222], J.X(J.Get(self, N.H, ref S[7223]), ref S[7224]), (J.Yn(J.Get(self, N.H, ref S[7225]), ref S[7226]) - BELOW_73), J.Z(J.Get(self, N.H, ref S[7227]), ref S[7228]));
if (J.T(l_1149)) { double tx_1150 = (J.Xn(J.Get(pl_1140, N.pos, ref S[7229]), ref S[7230]) - J.Xn(J.Get(l_1149, N.T, ref S[7231]), ref S[7232]));
double tz_1151 = (J.Zn(J.Get(pl_1140, N.pos, ref S[7233]), ref S[7234]) - J.Zn(J.Get(l_1149, N.T, ref S[7235]), ref S[7236]));
double d_1152 = (J.T(out double t392, Lib.Hypot(tx_1150, tz_1151)) ? t392 : 1d);
_ = J.Set(J.Tmp(out Val t393, J.Get(l_1149, N.V, ref S[7237])), N.x, ref S[7240], (J.Xn(t393, ref S[7238]) + ((((Lib.Sin((J.N(J.Get(self, N.t, ref S[7239])) * 1.6d)) * tx_1150) / d_1152) * 6d) * J.N(dt_1138))));
_ = J.Set(J.Tmp(out Val t394, J.Get(l_1149, N.V, ref S[7241])), N.z, ref S[7244], (J.Zn(t394, ref S[7242]) + ((((Lib.Sin((J.N(J.Get(self, N.t, ref S[7243])) * 1.6d)) * tz_1151) / d_1152) * 6d) * J.N(dt_1138))));
}
_ = face_1143(J.Xn(J.Get(pl_1140, N.pos, ref S[7245]), ref S[7246]), J.Zn(J.Get(pl_1140, N.pos, ref S[7247]), ref S[7248]), 3d);
_ = J.Set(J.Get(J.At(J.Get(self, N.arms, ref S[7251]), 1d), N.rotation, ref S[7252]), N.x, ref S[7253], (-Math.PI));
_ = J.Set(J.Get(J.At(J.Get(self, N.arms, ref S[7257]), 0d), N.rotation, ref S[7258]), N.x, ref S[7259], (Lib.Sin((J.N(J.Get(self, N.t, ref S[7256])) * 3d)) * 0.3d));
_ = J.M(J.Get(self, N.legs, ref S[7260]), N.forEach, ref S[7261], J.F2((_381, g_1153, i_1154) => (Val)(J.Set(J.Get(g_1153, N.rotation, ref S[7264]), N.x, ref S[7265], (Lib.Sin(J.N(J.Add((Val)((J.N(J.Get(self, N.t, ref S[7263])) * 2d)), i_1154))) * 0.3d)))));
if ((J.Set(self, N.shotT, ref S[7269], (J.Gn(self, N.shotT, ref S[7268]) - J.N(dt_1138))) <= 0d)) { _ = J.Set(self, N.shotT, ref S[7270], 2.4d);
_ = J.M(self, N.shoot, ref S[7271], J.M(J.M(v3b_31, N.set, ref S[7272], J.X(p_1141, ref S[7273]), (J.Yn(p_1141, ref S[7274]) + 3d), J.Z(p_1141, ref S[7275])), N.clone, ref S[7276]), J.M(J.M(J.Get(pl_1140, N.pos, ref S[7277]), N.clone, ref S[7278]), N.setY, ref S[7279], (J.Yn(J.Get(pl_1140, N.pos, ref S[7280]), ref S[7281]) + 0.8d)), 14d, 9071162d, 0.25d);
_ = J.Set(J.Get(J.At(J.Get(self, N.arms, ref S[7284]), 0d), N.rotation, ref S[7285]), N.x, ref S[7286], (-2d));
}
if ((J.Eq(J.Get(self, N.mode, ref S[7287]), (Val)("hang")) && (J.Gn(self, N.modeT, ref S[7289]) > 3.2d))) { Val j_1155 = J.M(self, N.pick, ref S[7290], true);
if ((J.N(j_1155) >= 0d)) { _ = J.Set(self, N.next, ref S[7291], j_1155);
_ = J.Set(self, N.mode, ref S[7292], "eye");
_ = J.Set(self, N.modeT, ref S[7293], 0d);
_ = J.Set(J.GetK(vs_1142, j_1155), N.mark, ref S[7294], true);
_ = M_audio.sfx_20((Val)("thunder"), default(Val));
_ = J.M(G_1139, N.hintOnce, ref S[7295], "sway-guard-eye", "It eyes another vine, the one that flashes. Burn it before it lands!", 7d);
} else { _ = J.Set(self, N.modeT, ref S[7296], 0d);
}
}
if (J.Eq(J.Get(self, N.mode, ref S[7297]), (Val)("eye"))) { Val l2_1156 = J.GetK(vs_1142, J.Get(self, N.next, ref S[7298]));
if (J.T(l2_1156)) { _ = face_1143(J.Xn(J.Get(l2_1156, N.T, ref S[7299]), ref S[7300]), J.Zn(J.Get(l2_1156, N.T, ref S[7301]), ref S[7302]), 5d);
}
if ((J.Gn(self, N.modeT, ref S[7304]) > EYE_T_70)) { _ = J.Set(self, N.mode, ref S[7305], "leap");
_ = J.Set(self, N.modeT, ref S[7306], 0d);
_ = J.M(J.Get(self, N.Hs, ref S[7307]), N.copy, ref S[7308], J.Get(self, N.H, ref S[7309]));
_ = J.Set(self, N.vine, ref S[7310], (-1d));
_ = M_audio.sfx_20((Val)("jump"), default(Val));
}
}
} else if (J.Eq(J.Get(self, N.mode, ref S[7311]), (Val)("leap"))) { double s_1157 = Lib.Min(1d, (J.Gn(self, N.modeT, ref S[7312]) / LEAP_T_71));
Val l_1158 = J.GetK(vs_1142, J.Get(self, N.next, ref S[7313]));
_ = J.M(self, N.hold, ref S[7314], J.Get(self, N.next, ref S[7315]), J.Get(self, N.H, ref S[7316]));
Val at_1159 = J.M(v3_30, N.lerpVectors, ref S[7317], J.Get(self, N.Hs, ref S[7318]), J.Get(self, N.H, ref S[7319]), s_1157);
_ = J.Set(at_1159, N.y, ref S[7321], (J.Yn(at_1159, ref S[7320]) + (4d * Lib.Sin((Math.PI * s_1157)))));
_ = J.M(p_1141, N.set, ref S[7322], J.X(at_1159, ref S[7323]), (J.Yn(at_1159, ref S[7324]) - BELOW_73), J.Z(at_1159, ref S[7325]));
if (J.T(l_1158)) { _ = face_1143(J.Xn(J.Get(l_1158, N.T, ref S[7326]), ref S[7327]), J.Zn(J.Get(l_1158, N.T, ref S[7328]), ref S[7329]), 6d);
}
_ = J.M(J.Get(self, N.arms, ref S[7330]), N.forEach, ref S[7331], J.F1((_382, a_1160) => (Val)(J.Set(J.Get(a_1160, N.rotation, ref S[7333]), N.x, ref S[7334], (-2.6d)))));
_ = J.M(J.Get(self, N.legs, ref S[7335]), N.forEach, ref S[7336], J.F1((_383, g_1161) => (Val)(J.Set(J.Get(g_1161, N.rotation, ref S[7338]), N.x, ref S[7339], 0.6d))));
if ((s_1157 >= 1d)) { if (J.T(l_1158)) { _ = J.Set(l_1158, N.mark, ref S[7340], false);
}
if ((J.T(l_1158) && J.T(J.M(self, N.whole, ref S[7341], l_1158)))) { _ = J.Set(self, N.vine, ref S[7343], J.Get(self, N.next, ref S[7342]));
_ = J.Set(self, N.mode, ref S[7344], "hang");
_ = J.Set(self, N.modeT, ref S[7345], 0d);
_ = M_audio.sfx_20((Val)("dodge"), default(Val));
} else { _ = J.Set(self, N.mode, ref S[7346], "fall");
_ = J.Set(self, N.vy, ref S[7347], 0d);
_ = M_audio.sfx_20((Val)("hurt"), default(Val));
_ = M_fx.burst_22(J.M(J.Get(self, N.H, ref S[7348]), N.clone, ref S[7349]), J.O(L0, 30d, 16747066d, 5d, 0.6d, 0.45d));
_ = J.M(J.Get(G_1139, N.ui, ref S[7350]), N.banner, ref S[7351], "it grabbed a burning vine", "It falls!", "Hit it while it is down");
}
}
} else if (J.Eq(J.Get(self, N.mode, ref S[7352]), (Val)("fall"))) { _ = J.Set(self, N.vy, ref S[7354], (J.N(J.Get(self, N.vy, ref S[7353])) - (30d * J.N(dt_1138))));
_ = J.Set(p_1141, N.y, ref S[7357], (J.Yn(p_1141, ref S[7355]) + (J.N(J.Get(self, N.vy, ref S[7356])) * J.N(dt_1138))));
double gy_1162 = M_world.groundAt_145(J.Xn(p_1141, ref S[7358]), J.Zn(p_1141, ref S[7359]), (J.Yn(p_1141, ref S[7360]) + 3d));
_ = J.M(J.Get(self, N.arms, ref S[7361]), N.forEach, ref S[7362], J.F1((_384, a_1163) => (Val)(J.Set(J.Get(a_1163, N.rotation, ref S[7364]), N.x, ref S[7365], (-2d)))));
_ = J.Set(J.Get(J.Get(self, N.obj, ref S[7369]), N.rotation, ref S[7370]), N.x, ref S[7371], (-Lib.Min(1.4d, (J.Gn(self, N.modeT, ref S[7368]) * 3d))));
if ((J.Yn(p_1141, ref S[7373]) <= gy_1162)) { _ = J.Set(p_1141, N.y, ref S[7374], gy_1162);
_ = J.Set(self, N.mode, ref S[7375], "down");
_ = J.Set(self, N.modeT, ref S[7376], 0d);
_ = J.Set(self, N.took, ref S[7377], 0d);
_ = J.M(G_1139, N.shake, ref S[7378], 0.5d);
_ = M_audio.sfx_20((Val)("thud"), default(Val));
_ = M_input.rumble_8(0.6d, 0.5d, 200d);
_ = M_fx.burst_22(J.M(J.M(p_1141, N.clone, ref S[7379]), N.setY, ref S[7380], (J.Yn(p_1141, ref S[7381]) + 0.3d)), J.O(L29, 30d, 9075290d, 5d, 0.6d, 0.6d, true));
_ = J.M(G_1139, N.hintOnce, ref S[7382], "sway-guard-down", "On its back! Anything hurts it now; a ground pound beside it hurts twice.", 7d);
}
} else if (J.Eq(J.Get(self, N.mode, ref S[7383]), (Val)("down"))) { _ = J.Set(J.Get(J.Get(self, N.obj, ref S[7386]), N.rotation, ref S[7387]), N.x, ref S[7388], (-1.4d));
_ = J.M(J.Get(self, N.arms, ref S[7389]), N.forEach, ref S[7390], J.F2((_385, a_1164, i_1165) => (Val)(J.Set(J.Get(a_1164, N.rotation, ref S[7393]), N.x, ref S[7394], ((-1d) + (Lib.Sin(J.N(J.Add((Val)((J.N(J.Get(self, N.t, ref S[7392])) * 6d)), i_1165))) * 0.4d))))));
_ = J.M(self, N.touch, ref S[7395], 2.4d, 2.5d);
if ((J.Gn(self, N.modeT, ref S[7397]) > DOWN_T_69)) { _ = J.M(self, N.ringOut, ref S[7398], J.M(p_1141, N.clone, ref S[7399]), 10145914d, 9d);
_ = M_audio.sfx_20((Val)("thunder"), default(Val));
_ = J.M(self, N.climb, ref S[7400]);
}
} else if (J.Eq(J.Get(self, N.mode, ref S[7401]), (Val)("wait"))) { _ = J.M(self, N.touch, ref S[7402], 2.2d, 4.5d);
_ = face_1143(J.Xn(J.Get(pl_1140, N.pos, ref S[7403]), ref S[7404]), J.Zn(J.Get(pl_1140, N.pos, ref S[7405]), ref S[7406]), 2d);
if ((J.Gn(self, N.modeT, ref S[7408]) > 0.5d)) { _ = J.Set(self, N.modeT, ref S[7409], 0d);
_ = J.M(self, N.climb, ref S[7410]);
}
}




_ = J.M(self, N.pose, ref S[7411]);
return default(Val);
}
public static Val CanopyKing_74_pose(Val self) { Val o_1166 = J.Get(self, N.obj, ref S[7412]);
_ = J.M(J.Get(o_1166, N.position, ref S[7413]), N.copy, ref S[7414], J.Get(self, N.pos, ref S[7415]));
_ = J.Set(J.Get(o_1166, N.rotation, ref S[7418]), N.y, ref S[7419], J.Get(self, N.yaw, ref S[7417]));
_ = J.M(J.Get(J.Get(self, N.glow, ref S[7420]), N.scale, ref S[7421]), N.setScalar, ref S[7422], (J.T(J.Get(self, N.open, ref S[7423])) ? 4d : 0.01d));
return default(Val);
}
public static Val CanopyKing_74_fireAt(Val self, Val pos_1167, Val r_1168) { if (((!J.T(J.Get(self, N.awake, ref S[7424])) || J.Eq(J.Get(self, N.mode, ref S[7425]), (Val)("sleep"))) || (J.N(J.M(pos_1167, N.distanceTo, ref S[7428], J.M(self, N.hitSphere, ref S[7429]))) > J.N(J.Add((Val)(2.4d), r_1168))))) { return (Val)(false);
}
if (J.T(J.Get(self, N.open, ref S[7430]))) { _ = J.M(self, N.hurt, ref S[7431], 1d, J.M(pos_1167, N.clone, ref S[7432]));
} else { _ = J.M(self, N.clang, ref S[7433], J.M(pos_1167, N.clone, ref S[7434]));
}
return (Val)(true);
}
public static Val CanopyKing_74_waterAt(Val self, Val pos_1169, Val r_1170) { return (J.T(out Val t407, (J.T(out Val t408, J.Get(self, N.awake, ref S[7435])) ? J.Get(self, N.open, ref S[7436]) : t408)) ? (Val)((J.N(J.M(pos_1169, N.distanceTo, ref S[7439], J.M(self, N.hitSphere, ref S[7440]))) < J.N(J.Add((Val)(2.4d), r_1170)))) : t407);
}
public static Val CanopyKing_74_gust(Val self, Val pl_1171, Val f_1172) { if ((!J.T(J.Get(self, N.awake, ref S[7441])) || !J.T(J.Get(self, N.open, ref S[7442])))) { return default(Val);
}
double dx_1173 = (J.Xn(J.Get(self, N.pos, ref S[7443]), ref S[7444]) - J.Xn(J.Get(pl_1171, N.pos, ref S[7445]), ref S[7446]));
double dz_1174 = (J.Zn(J.Get(self, N.pos, ref S[7447]), ref S[7448]) - J.Zn(J.Get(pl_1171, N.pos, ref S[7449]), ref S[7450]));
double d_1175 = Lib.Hypot(dx_1173, dz_1174);
if (((d_1175 < 9d) && ((((dx_1173 * J.Xn(f_1172, ref S[7453])) + (dz_1174 * J.Zn(f_1172, ref S[7454]))) / (J.T(out double t410, d_1175) ? t410 : 1d)) > 0.4d))) { _ = J.M(self, N.hurt, ref S[7455], 1d, J.M(J.M(self, N.hitSphere, ref S[7456]), N.clone, ref S[7457]));
}
return default(Val);
}
public static Val CanopyKing_74_pound(Val self, Val q_1176) { if ((J.T(J.Get(self, N.open, ref S[7458])) && (Lib.Hypot((J.Xn(q_1176, ref S[7465]) - J.Xn(J.Get(self, N.pos, ref S[7466]), ref S[7467])), (J.Zn(q_1176, ref S[7468]) - J.Zn(J.Get(self, N.pos, ref S[7469]), ref S[7470]))) < 5.5d))) { _ = J.M(self, N.hurt, ref S[7471], 2d, J.M(q_1176, N.clone, ref S[7472]));
}
return default(Val);
}
public static Val CanopyKing_74_solidHit(Val self, Val pos_1177) { return (J.T(out Val t411, (J.T(out Val t412, J.Get(self, N.awake, ref S[7473])) ? J.Get(self, N.open, ref S[7474]) : t412)) ? (Val)((J.N(J.M(pos_1177, N.distanceTo, ref S[7477], J.M(self, N.hitSphere, ref S[7478]))) < 2.2d)) : t411);
}
public static Val CanopyKing_74_targets(Val self, Val consider_1178, Val wantFire_1179, Val wantWater_1180) { if (((!J.T(J.Get(self, N.awake, ref S[7479])) || !J.T(J.Get(self, N.open, ref S[7480]))) || J.T(wantWater_1180))) { return default(Val);
}
Val k_1181 = J.Get(J.Get(J.Get(self, N.G, ref S[7481]), N.spells, ref S[7482]), N.kind, ref S[7483]);
if (((J.T(wantFire_1179) || J.Eq(k_1181, (Val)("ember"))) || J.Eq(k_1181, (Val)("gale")))) { _ = J.C(consider_1178, J.M(J.M(self, N.hitSphere, ref S[7484]), N.clone, ref S[7485]), 0.5d);
}
return default(Val);
}
public static Val Hornback_78_ctor(Val self, Val G_1182) { _ = Guardian_35_ctor(self, G_1182, "span", "the Hornback", "span", 9d, 3d);
_ = J.Set(self, N.heartKey, ref S[7486], "heart32");
_ = J.Set(self, N.intro, ref S[7487], "Keeper of the high crag");
_ = J.Set(self, N.hint, ref S[7488], "Blows glance off its horns. Raise a tower until its line runs down to the crag, and ride in fast.");
Val c_1183 = M_world.P_148((Val)("span"), J.Xn(J.Get(M_world.SP_110, N.crag, ref S[7489]), ref S[7490]), J.Zn(J.Get(M_world.SP_110, N.crag, ref S[7491]), ref S[7492]), 0d);
_ = J.Set(c_1183, N.y, ref S[7496], M_world.groundAt_145(J.Xn(c_1183, ref S[7493]), J.Zn(c_1183, ref S[7494]), (J.Yn(c_1183, ref S[7495]) + 30d)));
_ = J.Set(self, N.home, ref S[7497], c_1183);
_ = J.M(J.Get(self, N.pos, ref S[7498]), N.copy, ref S[7499], c_1183);
_ = J.Set(self, N.yaw, ref S[7500], 0d);
_ = J.Set(self, N.mode, ref S[7501], "sleep");
_ = J.Set(self, N.modeT, ref S[7502], 0d);
_ = J.Set(self, N.shotT, ref S[7503], 2d);
_ = J.Set(self, N.from, ref S[7504], (Val)new Three.Vector3());
_ = J.Set(self, N.to, ref S[7505], (Val)new Three.Vector3());
Val b_1184 = J.Set(self, N.body, ref S[7506], (Val)new Three.Group());
_ = J.M(J.Get(self, N.obj, ref S[7507]), N.add, ref S[7508], b_1184);
{ Val q_1185 = J.M(M_beasts.BEASTS_24, N.hornback, ref S[7509], b_1184, M_beasts.skin_7(default(Val)));
_ = J.Set(self, N.horns, ref S[7511], J.Get(q_1185, N.horns, ref S[7510]));
_ = J.Set(self, N.legs, ref S[7513], J.Get(q_1185, N.legs, ref S[7512]));
_ = J.Set(self, N.eyes, ref S[7515], J.Get(q_1185, N.eyes, ref S[7514]));
}
_ = J.Set(self, N.glow, ref S[7516], M_fx.glowSprite_24((Val)(16765066d), 0.01d, 0.7d));
_ = J.Set(J.Get(J.Get(self, N.glow, ref S[7519]), N.position, ref S[7520]), N.y, ref S[7521], 2.4d);
_ = J.M(J.Get(self, N.obj, ref S[7522]), N.add, ref S[7523], J.Get(self, N.glow, ref S[7524]));
_ = J.M(self, N.sleepPose, ref S[7525]);
return default(Val);
}
public static Val Hornback_78_sleepPose(Val self) { _ = J.Set(self, N.mode, ref S[7526], "sleep");
_ = J.M(J.Get(self, N.pos, ref S[7527]), N.copy, ref S[7528], J.Get(self, N.home, ref S[7529]));
_ = J.Set(self, N.yaw, ref S[7530], 0d);
_ = J.M(J.Get(J.Get(self, N.obj, ref S[7531]), N.position, ref S[7532]), N.copy, ref S[7533], J.Get(self, N.pos, ref S[7534]));
_ = J.M(J.Get(J.Get(self, N.obj, ref S[7535]), N.rotation, ref S[7536]), N.set, ref S[7537], 0d, 0d, 0d);
_ = J.Set(J.Get(J.Get(self, N.body, ref S[7540]), N.position, ref S[7541]), N.y, ref S[7542], (-0.9d));
_ = J.M(J.Get(self, N.legs, ref S[7543]), N.forEach, ref S[7544], J.F1((_395, g_1186) => (Val)(J.Set(J.Get(g_1186, N.rotation, ref S[7546]), N.x, ref S[7547], 1.4d))));
_ = J.Set(J.Get(self, N.obj, ref S[7550]), N.visible, ref S[7551], !J.T(J.Get(self, N.dead, ref S[7549])));
return default(Val);
}
public static Val Hornback_78_reset(Val self) { _ = Guardian_35_reset(self);
if (J.NN(out Val t417, J.Get(J.Get(self, N.G, ref S[7552]), N.span, ref S[7553]))) { _ = J.M(t417, N.sink, ref S[7554], J.Get(J.Get(J.Get(self, N.G, ref S[7555]), N.span, ref S[7556]), N.kingTowers, ref S[7557])); }
return default(Val);
}
public static Val Hornback_78_get_open(Val self) { return (Val)(J.Eq(J.Get(self, N.mode, ref S[7558]), (Val)("down")));
}
public static Val Hornback_78_hitSphere(Val self) { return J.M(v3b_31, N.set, ref S[7559], J.X(J.Get(self, N.pos, ref S[7560]), ref S[7561]), (J.Yn(J.Get(self, N.pos, ref S[7562]), ref S[7563]) + (J.Eq(J.Get(self, N.mode, ref S[7564]), (Val)("down")) ? 1.4d : 2.6d)), J.Z(J.Get(self, N.pos, ref S[7565]), ref S[7566]));
}
public static Val Hornback_78_close(Val self) { if (J.Eq(J.Get(self, N.mode, ref S[7567]), (Val)("down"))) { _ = J.Set(self, N.modeT, ref S[7569], Lib.Min(J.Gn(self, N.modeT, ref S[7568]), (HB_DOWN_76 - 0.4d)));
}
return default(Val);
}
public static Val Hornback_78_wake(Val self) { _ = Guardian_35_wake(self);
_ = J.Set(self, N.mode, ref S[7570], "stand");
_ = J.Set(self, N.modeT, ref S[7571], 0d);
_ = J.Set(self, N.shotT, ref S[7572], 1.5d);
return default(Val);
}
public static Val Hornback_78_rammed(Val self, Val v_1187, Val l_1188) { if ((!J.T(J.Get(self, N.awake, ref S[7573])) || !J.Eq(J.Get(self, N.mode, ref S[7574]), (Val)("stand")))) { return (Val)(false);
}
Val G_1189 = J.Get(self, N.G, ref S[7575]);
Val e_1190 = J.Get(l_1188, N.B, ref S[7576]);
double d_1191 = Lib.Hypot((J.Xn(e_1190, ref S[7577]) - J.Xn(J.Get(self, N.pos, ref S[7578]), ref S[7579])), (J.Zn(e_1190, ref S[7580]) - J.Zn(J.Get(self, N.pos, ref S[7581]), ref S[7582])));
if ((d_1191 > 5d)) { return (Val)(false);
}
if ((J.N(v_1187) < RAM_V_75)) { _ = J.M(G_1189, N.hintOnce, ref S[7583], "span-guard-slow", "Too slow to shift it. Raise the tower higher so the line runs down faster.", 8d);
return (Val)(false);
}
double ax_1192 = (J.Xn(J.Get(self, N.pos, ref S[7584]), ref S[7585]) - J.Xn(J.Get(l_1188, N.A, ref S[7586]), ref S[7587]));
double az_1193 = (J.Zn(J.Get(self, N.pos, ref S[7588]), ref S[7589]) - J.Zn(J.Get(l_1188, N.A, ref S[7590]), ref S[7591]));
double al_1194 = (J.T(out double t418, Lib.Hypot(ax_1192, az_1193)) ? t418 : 1d);
_ = J.M(J.Get(self, N.from, ref S[7592]), N.copy, ref S[7593], J.Get(self, N.pos, ref S[7594]));
_ = J.M(J.Get(self, N.to, ref S[7595]), N.set, ref S[7596], (J.Xn(J.Get(self, N.pos, ref S[7597]), ref S[7598]) + ((ax_1192 / al_1194) * ((J.Gn(J.Get(M_world.SP_110, N.crag, ref S[7599]), N.r, ref S[7600]) * 1.6d) + 4.5d))), 0d, (J.Zn(J.Get(self, N.pos, ref S[7601]), ref S[7602]) + ((az_1193 / al_1194) * ((J.Gn(J.Get(M_world.SP_110, N.crag, ref S[7603]), N.r, ref S[7604]) * 1.6d) + 4.5d))));
_ = J.Set(J.Get(self, N.to, ref S[7612]), N.y, ref S[7613], M_world.groundAt_145(J.Xn(J.Get(self, N.to, ref S[7606]), ref S[7607]), J.Zn(J.Get(self, N.to, ref S[7608]), ref S[7609]), (J.Yn(J.Get(self, N.home, ref S[7610]), ref S[7611]) - 2d)));
_ = J.Set(self, N.mode, ref S[7614], "fall");
_ = J.Set(self, N.modeT, ref S[7615], 0d);
_ = M_audio.sfx_20((Val)("thud"), default(Val));
_ = M_audio.sfx_20((Val)("hit"), default(Val));
_ = J.M(G_1189, N.shake, ref S[7616], 0.6d);
_ = M_input.rumble_8(1d, 0.7d, 300d);
_ = M_fx.burst_22(J.M(J.M(J.Get(self, N.pos, ref S[7617]), N.clone, ref S[7618]), N.setY, ref S[7619], (J.Yn(J.Get(self, N.pos, ref S[7620]), ref S[7621]) + 2.4d)), J.O(L0, 40d, 16769184d, 7d, 0.6d, 0.5d));
_ = J.M(J.Get(G_1189, N.ui, ref S[7622]), N.banner, ref S[7623], "rammed off its crag", "It falls!", "Hit it while it is down");
return (Val)(true);
}
public static Val Hornback_78_update(Val self, Val dt_1195) { Val p_1198 = default(Val);
if (J.T(J.Get(self, N.dead, ref S[7624]))) { _ = J.Set(J.Get(self, N.obj, ref S[7626]), N.visible, ref S[7627], false);
return default(Val);
}
if (!J.T(J.M(self, N.tick, ref S[7628], dt_1195))) { _ = J.M(J.Get(J.Get(self, N.obj, ref S[7629]), N.position, ref S[7630]), N.copy, ref S[7631], J.Get(self, N.pos, ref S[7632]));
return default(Val);
}
Val G_1196 = J.Get(self, N.G, ref S[7633]);
Val pl_1197 = J.Get(G_1196, N.player, ref S[7634]);
p_1198 = J.Get(self, N.pos, ref S[7635]);
_ = J.Set(self, N.modeT, ref S[7637], J.Add(J.Get(self, N.modeT, ref S[7636]), dt_1195));
Val face_1199(double x_1200, double z_1201, double k_1202) { double want_1203 = Lib.Atan2((x_1200 - J.Xn(p_1198, ref S[7638])), (z_1201 - J.Zn(p_1198, ref S[7639])));
double d_1204 = (want_1203 - J.Gn(self, N.yaw, ref S[7640]));
_ = (d_1204 = Lib.Atan2(Lib.Sin(d_1204), Lib.Cos(d_1204)));
_ = J.Set(self, N.yaw, ref S[7642], (J.Gn(self, N.yaw, ref S[7641]) + Lib.Max(((-k_1202) * J.N(dt_1195)), Lib.Min((k_1202 * J.N(dt_1195)), d_1204))));
return default(Val);
}
_ = J.Set(J.Get(J.Get(self, N.body, ref S[7645]), N.position, ref S[7646]), N.y, ref S[7647], 0d);
_ = J.Set(J.Get(J.Get(self, N.obj, ref S[7650]), N.rotation, ref S[7651]), N.x, ref S[7652], 0d);
_ = J.Set(J.Get(J.Get(self, N.obj, ref S[7655]), N.rotation, ref S[7656]), N.z, ref S[7657], 0d);
if (J.Eq(J.Get(self, N.mode, ref S[7658]), (Val)("stand"))) { _ = J.M(p_1198, N.copy, ref S[7659], J.Get(self, N.home, ref S[7660]));
_ = face_1199(J.Xn(J.Get(pl_1197, N.pos, ref S[7661]), ref S[7662]), J.Zn(J.Get(pl_1197, N.pos, ref S[7663]), ref S[7664]), 3d);
_ = J.M(J.Get(self, N.legs, ref S[7665]), N.forEach, ref S[7666], J.F2((_404, g_1205, i_1206) => (Val)(J.Set(J.Get(g_1205, N.rotation, ref S[7669]), N.x, ref S[7670], (Lib.Sin(J.N(J.Add((Val)((J.N(J.Get(self, N.t, ref S[7668])) * 2d)), i_1206))) * 0.1d)))));
if ((J.Set(self, N.shotT, ref S[7674], (J.Gn(self, N.shotT, ref S[7673]) - J.N(dt_1195))) <= 0d)) { _ = J.Set(self, N.shotT, ref S[7675], 2.6d);
_ = J.M(self, N.shoot, ref S[7676], J.M(J.M(v3b_31, N.set, ref S[7677], J.X(p_1198, ref S[7678]), (J.Yn(p_1198, ref S[7679]) + 3.2d), J.Z(p_1198, ref S[7680])), N.clone, ref S[7681]), J.M(J.M(J.Get(pl_1197, N.pos, ref S[7682]), N.clone, ref S[7683]), N.setY, ref S[7684], (J.Yn(J.Get(pl_1197, N.pos, ref S[7685]), ref S[7686]) + 0.8d)), 15d, 10127984d, 0.25d);
_ = J.Set(J.Get(J.Get(self, N.body, ref S[7689]), N.rotation, ref S[7690]), N.x, ref S[7691], (-0.3d));
} else { _ = J.Set(J.Tmp(out Val t426, J.Get(J.Get(self, N.body, ref S[7692]), N.rotation, ref S[7693])), N.x, ref S[7695], (J.Xn(t426, ref S[7694]) * 0.9d));
}
if ((Math.Abs((J.Yn(J.Get(pl_1197, N.pos, ref S[7699]), ref S[7700]) - J.Yn(p_1198, ref S[7701]))) < 2.5d)) { _ = J.M(self, N.touch, ref S[7702], 2.6d, 3.5d);
}
} else if (J.Eq(J.Get(self, N.mode, ref S[7703]), (Val)("fall"))) { double s_1207 = Lib.Min(1d, (J.Gn(self, N.modeT, ref S[7704]) / 0.9d));
Val at_1208 = J.M(v3_30, N.lerpVectors, ref S[7705], J.Get(self, N.from, ref S[7706]), J.Get(self, N.to, ref S[7707]), s_1207);
_ = J.Set(at_1208, N.y, ref S[7709], (J.Yn(at_1208, ref S[7708]) + (3d * Lib.Sin((Math.PI * s_1207)))));
_ = J.M(p_1198, N.copy, ref S[7710], at_1208);
_ = J.Set(J.Get(J.Get(self, N.obj, ref S[7713]), N.rotation, ref S[7714]), N.z, ref S[7715], (s_1207 * 2.6d));
_ = J.M(J.Get(self, N.legs, ref S[7716]), N.forEach, ref S[7717], J.F1((_405, g_1209) => (Val)(J.Set(J.Get(g_1209, N.rotation, ref S[7719]), N.x, ref S[7720], 0.8d))));
if ((s_1207 >= 1d)) { _ = J.Set(self, N.mode, ref S[7721], "down");
_ = J.Set(self, N.modeT, ref S[7722], 0d);
_ = J.Set(self, N.took, ref S[7723], 0d);
_ = J.M(G_1196, N.shake, ref S[7724], 0.5d);
_ = M_audio.sfx_20((Val)("thud"), default(Val));
_ = M_input.rumble_8(0.6d, 0.5d, 200d);
_ = M_fx.burst_22(J.M(J.M(p_1198, N.clone, ref S[7725]), N.setY, ref S[7726], (J.Yn(p_1198, ref S[7727]) + 0.3d)), J.O(L29, 30d, 9076848d, 5d, 0.6d, 0.6d, true));
_ = J.M(G_1196, N.hintOnce, ref S[7728], "span-guard-down", "On its back! Anything hurts it now; a ground pound beside it hurts twice.", 7d);
}
} else if (J.Eq(J.Get(self, N.mode, ref S[7729]), (Val)("down"))) { _ = J.Set(J.Get(J.Get(self, N.obj, ref S[7732]), N.rotation, ref S[7733]), N.z, ref S[7734], 2.6d);
_ = J.M(J.Get(self, N.legs, ref S[7735]), N.forEach, ref S[7736], J.F2((_406, g_1210, i_1211) => (Val)(J.Set(J.Get(g_1210, N.rotation, ref S[7739]), N.x, ref S[7740], (Lib.Sin(J.N(J.Add((Val)((J.N(J.Get(self, N.t, ref S[7738])) * 7d)), i_1211))) * 0.6d)))));
_ = J.M(self, N.touch, ref S[7741], 2.4d, 2.5d);
if ((J.Gn(self, N.modeT, ref S[7743]) > HB_DOWN_76)) { _ = J.Set(self, N.mode, ref S[7744], "climb");
_ = J.Set(self, N.modeT, ref S[7745], 0d);
_ = J.M(J.Get(self, N.from, ref S[7746]), N.copy, ref S[7747], p_1198);
_ = M_audio.sfx_20((Val)("jump"), default(Val));
}
} else if (J.Eq(J.Get(self, N.mode, ref S[7748]), (Val)("climb"))) { double s_1212 = Lib.Min(1d, (J.Gn(self, N.modeT, ref S[7749]) / HB_CLIMB_77));
Val at_1213 = J.M(v3_30, N.lerpVectors, ref S[7750], J.Get(self, N.from, ref S[7751]), J.Get(self, N.home, ref S[7752]), s_1212);
_ = J.Set(at_1213, N.y, ref S[7754], (J.Yn(at_1213, ref S[7753]) + (5d * Lib.Sin((Math.PI * s_1212)))));
_ = J.M(p_1198, N.copy, ref S[7755], at_1213);
_ = J.Set(J.Get(J.Get(self, N.obj, ref S[7758]), N.rotation, ref S[7759]), N.z, ref S[7760], ((1d - s_1212) * 2.6d));
_ = J.M(J.Get(self, N.legs, ref S[7761]), N.forEach, ref S[7762], J.F1((_407, g_1214) => (Val)(J.Set(J.Get(g_1214, N.rotation, ref S[7764]), N.x, ref S[7765], (-0.6d)))));
if ((s_1212 >= 1d)) { _ = J.Set(self, N.mode, ref S[7766], "stand");
_ = J.Set(self, N.modeT, ref S[7767], 0d);
_ = J.Set(self, N.shotT, ref S[7768], 2d);
if (J.NN(out Val t433, J.Get(G_1196, N.span, ref S[7769]))) { _ = J.M(t433, N.sink, ref S[7770], J.Get(J.Get(G_1196, N.span, ref S[7771]), N.kingTowers, ref S[7772])); }
_ = J.M(self, N.ringOut, ref S[7773], J.M(J.Get(self, N.home, ref S[7774]), N.clone, ref S[7775]), 14207136d, 9d);
_ = M_audio.sfx_20((Val)("thunder"), default(Val));
_ = J.M(G_1196, N.shake, ref S[7776], 0.5d);
_ = J.M(G_1196, N.hintOnce, ref S[7777], "span-guard-stamp", "It stamps, and every tower round the field sinks back down.", 7d);
}
}



_ = J.M(self, N.pose, ref S[7778]);
return default(Val);
}
public static Val Hornback_78_pose(Val self) { Val o_1215 = J.Get(self, N.obj, ref S[7779]);
_ = J.M(J.Get(o_1215, N.position, ref S[7780]), N.copy, ref S[7781], J.Get(self, N.pos, ref S[7782]));
_ = J.Set(J.Get(o_1215, N.rotation, ref S[7785]), N.y, ref S[7786], J.Get(self, N.yaw, ref S[7784]));
_ = J.M(J.Get(J.Get(self, N.glow, ref S[7787]), N.scale, ref S[7788]), N.setScalar, ref S[7789], (J.T(J.Get(self, N.open, ref S[7790])) ? 4d : 0.01d));
return default(Val);
}
public static Val Hornback_78_fireAt(Val self, Val pos_1216, Val r_1217) { if (((!J.T(J.Get(self, N.awake, ref S[7791])) || J.Eq(J.Get(self, N.mode, ref S[7792]), (Val)("sleep"))) || (J.N(J.M(pos_1216, N.distanceTo, ref S[7795], J.M(self, N.hitSphere, ref S[7796]))) > J.N(J.Add((Val)(2.6d), r_1217))))) { return (Val)(false);
}
if (J.T(J.Get(self, N.open, ref S[7797]))) { _ = J.M(self, N.hurt, ref S[7798], 1d, J.M(pos_1216, N.clone, ref S[7799]));
} else { _ = J.M(self, N.clang, ref S[7800], J.M(pos_1216, N.clone, ref S[7801]));
}
return (Val)(true);
}
public static Val Hornback_78_waterAt(Val self, Val pos_1218, Val r_1219) { return (J.T(out Val t435, (J.T(out Val t436, J.Get(self, N.awake, ref S[7802])) ? J.Get(self, N.open, ref S[7803]) : t436)) ? (Val)((J.N(J.M(pos_1218, N.distanceTo, ref S[7806], J.M(self, N.hitSphere, ref S[7807]))) < J.N(J.Add((Val)(2.6d), r_1219)))) : t435);
}
public static Val Hornback_78_gust(Val self, Val pl_1220, Val f_1221) { if ((!J.T(J.Get(self, N.awake, ref S[7808])) || !J.T(J.Get(self, N.open, ref S[7809])))) { return default(Val);
}
double dx_1222 = (J.Xn(J.Get(self, N.pos, ref S[7810]), ref S[7811]) - J.Xn(J.Get(pl_1220, N.pos, ref S[7812]), ref S[7813]));
double dz_1223 = (J.Zn(J.Get(self, N.pos, ref S[7814]), ref S[7815]) - J.Zn(J.Get(pl_1220, N.pos, ref S[7816]), ref S[7817]));
double d_1224 = Lib.Hypot(dx_1222, dz_1223);
if (((d_1224 < 9d) && ((((dx_1222 * J.Xn(f_1221, ref S[7820])) + (dz_1223 * J.Zn(f_1221, ref S[7821]))) / (J.T(out double t438, d_1224) ? t438 : 1d)) > 0.4d))) { _ = J.M(self, N.hurt, ref S[7822], 1d, J.M(J.M(self, N.hitSphere, ref S[7823]), N.clone, ref S[7824]));
}
return default(Val);
}
public static Val Hornback_78_pound(Val self, Val q_1225) { if ((J.T(J.Get(self, N.open, ref S[7825])) && (Lib.Hypot((J.Xn(q_1225, ref S[7832]) - J.Xn(J.Get(self, N.pos, ref S[7833]), ref S[7834])), (J.Zn(q_1225, ref S[7835]) - J.Zn(J.Get(self, N.pos, ref S[7836]), ref S[7837]))) < 5.5d))) { _ = J.M(self, N.hurt, ref S[7838], 2d, J.M(q_1225, N.clone, ref S[7839]));
}
return default(Val);
}
public static Val Hornback_78_solidHit(Val self, Val pos_1226) { return (J.T(out Val t439, (J.T(out Val t440, J.Get(self, N.awake, ref S[7840])) ? J.Get(self, N.open, ref S[7841]) : t440)) ? (Val)((J.N(J.M(pos_1226, N.distanceTo, ref S[7844], J.M(self, N.hitSphere, ref S[7845]))) < 2.4d)) : t439);
}
public static Val Hornback_78_targets(Val self, Val consider_1227, Val wantFire_1228, Val wantWater_1229) { if (((!J.T(J.Get(self, N.awake, ref S[7846])) || !J.T(J.Get(self, N.open, ref S[7847]))) || J.T(wantWater_1229))) { return default(Val);
}
Val k_1230 = J.Get(J.Get(J.Get(self, N.G, ref S[7848]), N.spells, ref S[7849]), N.kind, ref S[7850]);
if (((J.T(wantFire_1228) || J.Eq(k_1230, (Val)("ember"))) || J.Eq(k_1230, (Val)("gale")))) { _ = J.C(consider_1227, J.M(J.M(self, N.hitSphere, ref S[7851]), N.clone, ref S[7852]), 0.5d);
}
return default(Val);
}
public static Val Masquer_83_ctor(Val self, Val G_1231) { Val c_1232 = default(Val);
Val dark_1234 = default(Val);
Val b_1236 = default(Val);
_ = Guardian_35_ctor(self, G_1231, "mum", "the Masquer", "mum", 9d, 3d);
_ = J.Set(self, N.heartKey, ref S[7853], "heart33");
_ = J.Set(self, N.intro, ref S[7854], "Leader of the bronze troupe");
_ = J.Set(self, N.hint, ref S[7855], "Blows glance off its mask. It always stands across its ring from you. Light a bowl, and stand where it must step into the fire.");
c_1232 = M_world.P_148((Val)("mum"), J.Xn(J.Get(M_world.MF_100, N.guard, ref S[7856]), ref S[7857]), J.Zn(J.Get(M_world.MF_100, N.guard, ref S[7858]), ref S[7859]), 0d);
_ = J.Set(c_1232, N.y, ref S[7863], M_world.groundAt_145(J.Xn(c_1232, ref S[7860]), J.Zn(c_1232, ref S[7861]), (J.Yn(c_1232, ref S[7862]) + 20d)));
_ = J.Set(self, N.home, ref S[7864], c_1232);
_ = J.M(J.Get(self, N.pos, ref S[7865]), N.copy, ref S[7866], c_1232);
_ = J.Set(self, N.yaw, ref S[7867], 0d);
_ = J.Set(self, N.mode, ref S[7868], "sleep");
_ = J.Set(self, N.modeT, ref S[7869], 0d);
_ = J.Set(self, N.shotT, ref S[7870], 2d);
Val L_1233(double col_1238) => M_shaders.patchLit_16((Val)new Three.MeshLambertMaterial(J.O(L11, col_1238, true)));
dark_1234 = L_1233(2760728d);
Val add_1235(Val par_1239, Val geo_1240, Val mat_1241, double x_1242, double y_1243, double z_1244) { Val m_1245 = (Val)new Three.Mesh(geo_1240, mat_1241);
_ = J.M(J.Get(m_1245, N.position, ref S[7871]), N.set, ref S[7872], x_1242, y_1243, z_1244);
_ = J.Set(m_1245, N.castShadow, ref S[7873], true);
_ = J.M(par_1239, N.add, ref S[7874], m_1245);
return m_1245;
}
b_1236 = J.Set(self, N.body, ref S[7875], (Val)new Three.Group());
_ = J.M(J.Get(self, N.obj, ref S[7876]), N.add, ref S[7877], b_1236);
{ Val q_1246 = J.M(M_beasts.BEASTS_24, N.masquer, ref S[7878], b_1236, M_beasts.skin_7(default(Val)));
_ = J.Set(self, N.arms, ref S[7880], J.Get(q_1246, N.arms, ref S[7879]));
_ = J.Set(self, N.mask, ref S[7882], J.Get(q_1246, N.mask, ref S[7881]));
_ = J.Set(self, N.eyes, ref S[7884], J.Get(q_1246, N.eyes, ref S[7883]));
}
_ = J.Set(self, N.cracks, ref S[7890], J.M(J.A(0.4d, (-0.5d), 1.2d), N.map, ref S[7885], J.F1((_418, a_1247) => { Val k_1248 = add_1235(b_1236, (Val)new Three.BoxGeometry(0.06d, 0.9d, 0.06d), dark_1234, (Lib.Sin(J.N(a_1247)) * 0.3d), 4.72d, 1.2d);
_ = J.Set(J.Get(k_1248, N.rotation, ref S[7887]), N.z, ref S[7888], a_1247);
_ = J.Set(k_1248, N.visible, ref S[7889], false);
return k_1248;
})));
_ = J.Set(self, N.glow, ref S[7891], M_fx.glowSprite_24((Val)(16765040d), 0.01d, 0.7d));
_ = J.Set(J.Get(J.Get(self, N.glow, ref S[7894]), N.position, ref S[7895]), N.y, ref S[7896], 4.4d);
_ = J.M(J.Get(self, N.obj, ref S[7897]), N.add, ref S[7898], J.Get(self, N.glow, ref S[7899]));
_ = J.Set(self, N.bowls, ref S[7916], J.M(J.A(0d, 1d, 2d, 3d), N.map, ref S[7900], J.F1((_419, k_1249) => { double a_1250 = ((J.N(k_1249) * Math.PI) / 2d);
Val q_1251 = (Val)new Three.Vector3((J.Xn(c_1232, ref S[7901]) + (Lib.Cos(a_1250) * MQ_BOWL_82)), 0d, (J.Zn(c_1232, ref S[7902]) + (Lib.Sin(a_1250) * MQ_BOWL_82)));
_ = J.Set(q_1251, N.y, ref S[7906], M_world.groundAt_145(J.Xn(q_1251, ref S[7903]), J.Zn(q_1251, ref S[7904]), (J.Yn(c_1232, ref S[7905]) + 4d)));
Val bw_1252 = J.New((Val)M_entities.Brazier_49, ("masq" + J.S(k_1249)), q_1251, J.Get(G_1231, N.scene, ref S[7907]));
_ = J.Set(J.Get(J.Get(bw_1252, N.obj, ref S[7910]), N.userData, ref S[7911]), N.level, ref S[7912], "mum");
_ = J.Set(bw_1252, N.isle, ref S[7913], "mum");
_ = J.M(J.Get(G_1231, N.allLamps, ref S[7914]), N.push, ref S[7915], bw_1252);
return bw_1252;
})));
Val stM_1237 = L_1233(10128504d);
{ double k_1253 = 0d;
for (; (k_1253 < 28d); k_1253++) { { double a_1254 = ((k_1253 / 28d) * 6.283d);
Val st_1255 = (Val)new Three.Mesh((Val)new Three.DodecahedronGeometry(0.45d, 0d), stM_1237);
_ = J.M(J.Get(st_1255, N.position, ref S[7917]), N.set, ref S[7918], (J.Xn(c_1232, ref S[7919]) + (Lib.Cos(a_1254) * 14.5d)), (M_world.groundAt_145((J.Xn(c_1232, ref S[7920]) + (Lib.Cos(a_1254) * 14.5d)), (J.Zn(c_1232, ref S[7921]) + (Lib.Sin(a_1254) * 14.5d)), (J.Yn(c_1232, ref S[7922]) + 4d)) + 0.2d), (J.Zn(c_1232, ref S[7923]) + (Lib.Sin(a_1254) * 14.5d)));
_ = J.Set(J.Get(st_1255, N.scale, ref S[7925]), N.y, ref S[7926], 0.6d);
_ = lvl_34(st_1255, (Val)("mum"));
_ = J.M(J.Get(G_1231, N.scene, ref S[7927]), N.add, ref S[7928], st_1255);
} } }
_ = J.M(self, N.sleepPose, ref S[7929]);
return default(Val);
}
public static Val Masquer_83_sleepPose(Val self) { _ = J.Set(self, N.mode, ref S[7930], "sleep");
_ = J.M(J.Get(self, N.pos, ref S[7931]), N.copy, ref S[7932], J.Get(self, N.home, ref S[7933]));
_ = J.Set(self, N.yaw, ref S[7934], 0d);
_ = J.M(J.Get(J.Get(self, N.obj, ref S[7935]), N.position, ref S[7936]), N.copy, ref S[7937], J.Get(self, N.pos, ref S[7938]));
_ = J.M(J.Get(J.Get(self, N.obj, ref S[7939]), N.rotation, ref S[7940]), N.set, ref S[7941], 0d, 0d, 0d);
_ = J.Set(J.Get(J.Get(self, N.body, ref S[7944]), N.position, ref S[7945]), N.y, ref S[7946], 0d);
_ = J.M(J.Get(self, N.cracks, ref S[7947]), N.forEach, ref S[7948], J.F1((_421, k_1256) => J.Set(k_1256, N.visible, ref S[7949], false)));
_ = J.M(J.Get(self, N.eyes, ref S[7950]), N.forEach, ref S[7951], J.F1((_422, e_1257) => J.Set(e_1257, N.visible, ref S[7952], false)));
_ = J.Set(J.Get(self, N.obj, ref S[7955]), N.visible, ref S[7956], !J.T(J.Get(self, N.dead, ref S[7954])));
return default(Val);
}
public static Val Masquer_83_reset(Val self) { _ = Guardian_35_reset(self);
{ Arr t447 = J.It(J.Get(self, N.bowls, ref S[7957])); for (int it447 = 0; it447 < t447.n; it447++) { Val b_1258 = t447.a[it447];
{ _ = J.M(b_1258, N.snuff, ref S[7958]);
} } }
return default(Val);
}
public static Val Masquer_83_get_open(Val self) { return (Val)(J.Eq(J.Get(self, N.mode, ref S[7959]), (Val)("open")));
}
public static Val Masquer_83_hitSphere(Val self) { return J.M(v3b_31, N.set, ref S[7960], J.X(J.Get(self, N.pos, ref S[7961]), ref S[7962]), (J.Yn(J.Get(self, N.pos, ref S[7963]), ref S[7964]) + 3.2d), J.Z(J.Get(self, N.pos, ref S[7965]), ref S[7966]));
}
public static Val Masquer_83_close(Val self) { if (J.T(J.Get(self, N.open, ref S[7967]))) { _ = J.Set(self, N.modeT, ref S[7969], Lib.Max(J.Gn(self, N.modeT, ref S[7968]), (MQ_OPEN_81 - 0.4d)));
}
return default(Val);
}
public static Val Masquer_83_wake(Val self) { _ = Guardian_35_wake(self);
_ = J.Set(self, N.mode, ref S[7970], "walk");
_ = J.Set(self, N.modeT, ref S[7971], 0d);
_ = J.Set(self, N.shotT, ref S[7972], 1.5d);
_ = J.M(J.Get(self, N.eyes, ref S[7973]), N.forEach, ref S[7974], J.F1((_428, e_1259) => J.Set(e_1259, N.visible, ref S[7975], true)));
return default(Val);
}
public static Val Masquer_83_across(Val self) { Val p_1260 = J.Get(J.Get(J.Get(self, N.G, ref S[7976]), N.player, ref S[7977]), N.pos, ref S[7978]);
Val c_1261 = J.Get(self, N.home, ref S[7979]);
double x_1262 = (J.Xn(c_1261, ref S[7980]) - (J.Xn(p_1260, ref S[7981]) - J.Xn(c_1261, ref S[7982])));
double z_1263 = (J.Zn(c_1261, ref S[7983]) - (J.Zn(p_1260, ref S[7984]) - J.Zn(c_1261, ref S[7985])));
double d_1264 = Lib.Hypot((x_1262 - J.Xn(c_1261, ref S[7986])), (z_1263 - J.Zn(c_1261, ref S[7987])));
if ((d_1264 > MQ_R_79)) { _ = (x_1262 = (J.Xn(c_1261, ref S[7988]) + (((x_1262 - J.Xn(c_1261, ref S[7989])) / d_1264) * MQ_R_79)));
_ = (z_1263 = (J.Zn(c_1261, ref S[7990]) + (((z_1263 - J.Zn(c_1261, ref S[7991])) / d_1264) * MQ_R_79)));
}
return J.A(x_1262, z_1263);
}
public static Val Masquer_83_update(Val self, Val dt_1265) { { Arr t448 = J.It(J.Get(self, N.bowls, ref S[7992])); for (int it448 = 0; it448 < t448.n; it448++) { Val b_1271 = t448.a[it448];
{ if (J.NN(out Val t449, J.Get(b_1271, N.update, ref S[7993]))) { _ = J.CS(t449, b_1271, dt_1265, J.Get(self, N.G, ref S[7994])); }
} } }
if (J.T(J.Get(self, N.dead, ref S[7995]))) { _ = J.Set(J.Get(self, N.obj, ref S[7997]), N.visible, ref S[7998], false);
return default(Val);
}
if (!J.T(J.M(self, N.tick, ref S[7999], dt_1265))) { _ = J.M(J.Get(J.Get(self, N.obj, ref S[8000]), N.position, ref S[8001]), N.copy, ref S[8002], J.Get(self, N.pos, ref S[8003]));
return default(Val);
}
Val G_1266 = J.Get(self, N.G, ref S[8004]);
Val pl_1267 = J.Get(G_1266, N.player, ref S[8005]);
Val p_1268 = J.Get(self, N.pos, ref S[8006]);
_ = J.Set(self, N.modeT, ref S[8008], J.Add(J.Get(self, N.modeT, ref S[8007]), dt_1265));
double want_1269 = Lib.Atan2((J.Xn(J.Get(pl_1267, N.pos, ref S[8009]), ref S[8010]) - J.Xn(p_1268, ref S[8011])), (J.Zn(J.Get(pl_1267, N.pos, ref S[8012]), ref S[8013]) - J.Zn(p_1268, ref S[8014])));
double d_1270 = (want_1269 - J.Gn(self, N.yaw, ref S[8015]));
_ = (d_1270 = Lib.Atan2(Lib.Sin(d_1270), Lib.Cos(d_1270)));
_ = J.Set(self, N.yaw, ref S[8017], (J.Gn(self, N.yaw, ref S[8016]) + Lib.Max(((-4d) * J.N(dt_1265)), Lib.Min((4d * J.N(dt_1265)), d_1270))));
if (J.Eq(J.Get(self, N.mode, ref S[8018]), (Val)("walk"))) { double st_1277 = default(double);
Val t451 = J.M(self, N.across, ref S[8019]);
Val x_1272 = J.At(t451, 0d);
Val z_1273 = J.At(t451, 1d);
double dx_1274 = (J.N(x_1272) - J.Xn(p_1268, ref S[8020]));
double dz_1275 = (J.N(z_1273) - J.Zn(p_1268, ref S[8021]));
double dl_1276 = Lib.Hypot(dx_1274, dz_1275);
st_1277 = Lib.Min(dl_1276, (MQ_V_80 * J.N(dt_1265)));
if ((dl_1276 > 0.001d)) { _ = J.Set(p_1268, N.x, ref S[8023], (J.Xn(p_1268, ref S[8022]) + ((dx_1274 / dl_1276) * st_1277)));
_ = J.Set(p_1268, N.z, ref S[8025], (J.Zn(p_1268, ref S[8024]) + ((dz_1275 / dl_1276) * st_1277)));
}
_ = J.Set(p_1268, N.y, ref S[8029], M_world.groundAt_145(J.Xn(p_1268, ref S[8026]), J.Zn(p_1268, ref S[8027]), (J.Yn(p_1268, ref S[8028]) + 2d)));
_ = J.Set(J.Get(J.Get(self, N.body, ref S[8033]), N.position, ref S[8034]), N.y, ref S[8035], ((st_1277 > 0.01d) ? (Math.Abs(Lib.Sin((J.N(J.Get(self, N.t, ref S[8032])) * 7d))) * 0.2d) : 0d));
_ = J.M(J.Get(self, N.arms, ref S[8036]), N.forEach, ref S[8037], J.F2((_431, a_1278, i_1279) => (Val)(J.Set(J.Get(a_1278, N.rotation, ref S[8040]), N.x, ref S[8041], ((Lib.Sin(((J.N(J.Get(self, N.t, ref S[8039])) * 7d) + (J.N(i_1279) * Math.PI))) * 0.4d) * Lib.Min(1d, (st_1277 / ((MQ_V_80 * J.N(dt_1265)) + 0.000001d))))))));
if ((J.Set(self, N.shotT, ref S[8045], (J.Gn(self, N.shotT, ref S[8044]) - J.N(dt_1265))) <= 0d)) { _ = J.Set(self, N.shotT, ref S[8046], 2.8d);
_ = J.M(self, N.shoot, ref S[8047], J.M(J.M(v3b_31, N.set, ref S[8048], J.X(p_1268, ref S[8049]), (J.Yn(p_1268, ref S[8050]) + 4.6d), J.Z(p_1268, ref S[8051])), N.clone, ref S[8052]), J.M(J.M(J.Get(pl_1267, N.pos, ref S[8053]), N.clone, ref S[8054]), N.setY, ref S[8055], (J.Yn(J.Get(pl_1267, N.pos, ref S[8056]), ref S[8057]) + 0.8d)), 14d, 15253600d, 0.2d);
}
_ = J.M(self, N.touch, ref S[8058], 2.4d, 6d);
{ Arr t454 = J.It(J.Get(self, N.bowls, ref S[8059])); for (int it454 = 0; it454 < t454.n; it454++) { Val b_1280 = t454.a[it454];
{ if ((J.T(J.Get(b_1280, N.lit, ref S[8060])) && (Lib.Hypot((J.Xn(J.Get(b_1280, N.pos, ref S[8067]), ref S[8068]) - J.Xn(p_1268, ref S[8069])), (J.Zn(J.Get(b_1280, N.pos, ref S[8070]), ref S[8071]) - J.Zn(p_1268, ref S[8072]))) < 2d))) { _ = J.M(b_1280, N.snuff, ref S[8073]);
_ = J.Set(self, N.mode, ref S[8074], "open");
_ = J.Set(self, N.modeT, ref S[8075], 0d);
_ = J.Set(self, N.took, ref S[8076], 0d);
_ = M_audio.sfx_20((Val)("hit"), default(Val));
_ = M_audio.sfx_20((Val)("brazier"), default(Val));
_ = J.M(G_1266, N.shake, ref S[8077], 0.5d);
_ = M_input.rumble_8(0.9d, 0.6d, 300d);
_ = M_fx.burst_22(J.M(J.M(p_1268, N.clone, ref S[8078]), N.setY, ref S[8079], (J.Yn(p_1268, ref S[8080]) + 3d)), J.O(L1, 50d, 16751168d, 8d, 0.9d, 0.6d, 3d));
_ = J.M(J.Get(G_1266, N.ui, ref S[8081]), N.banner, ref S[8082], "it stepped in the fire", "Its mask cracks!", "Hit it now");
_ = J.M(G_1266, N.hintOnce, ref S[8083], "mum-guard-open", "Its mask is cracked: anything hurts it now, a ground pound beside it twice.", 7d);
break;
}
} } }
} else if (J.Eq(J.Get(self, N.mode, ref S[8084]), (Val)("open"))) { _ = J.Set(J.Get(J.Get(self, N.body, ref S[8087]), N.position, ref S[8088]), N.y, ref S[8089], 0d);
_ = J.M(J.Get(self, N.arms, ref S[8090]), N.forEach, ref S[8091], J.F2((_432, a_1281, i_1282) => (Val)(J.Set(J.Get(a_1281, N.rotation, ref S[8094]), N.x, ref S[8095], ((-1.2d) + (Lib.Sin(J.N(J.Add((Val)((J.N(J.Get(self, N.t, ref S[8093])) * 9d)), i_1282))) * 0.2d))))));
_ = J.Set(J.Get(J.Get(self, N.body, ref S[8099]), N.rotation, ref S[8100]), N.z, ref S[8101], (Lib.Sin((J.N(J.Get(self, N.t, ref S[8098])) * 3d)) * 0.08d));
if ((Lib.Random() < (J.N(dt_1265) * 10d))) { _ = M_fx.spawn_19(J.M(J.M(p_1268, N.clone, ref S[8102]), N.setY, ref S[8103], (J.Yn(p_1268, ref S[8104]) + 1d)), J.O(L5, ((Lib.Random() - 0.5d) * 2d), 3d, ((Lib.Random() - 0.5d) * 2d)), J.O(L6, 16747072d, 0.7d, 0.5d));
}
if ((J.Gn(self, N.modeT, ref S[8106]) > MQ_OPEN_81)) { _ = J.Set(self, N.mode, ref S[8107], "walk");
_ = J.Set(self, N.modeT, ref S[8108], 0d);
_ = J.Set(self, N.shotT, ref S[8109], 1.2d);
_ = J.Set(J.Get(J.Get(self, N.body, ref S[8112]), N.rotation, ref S[8113]), N.z, ref S[8114], 0d);
_ = J.M(self, N.ringOut, ref S[8115], J.M(p_1268, N.clone, ref S[8116]), 15253600d, 9d);
_ = M_audio.sfx_20((Val)("thunder"), default(Val));
}
}

_ = J.M(self, N.pose, ref S[8117]);
return default(Val);
}
public static Val Masquer_83_pose(Val self) { Val o_1283 = J.Get(self, N.obj, ref S[8118]);
_ = J.M(J.Get(o_1283, N.position, ref S[8119]), N.copy, ref S[8120], J.Get(self, N.pos, ref S[8121]));
_ = J.Set(J.Get(o_1283, N.rotation, ref S[8124]), N.y, ref S[8125], J.Get(self, N.yaw, ref S[8123]));
_ = J.M(J.Get(J.Get(self, N.glow, ref S[8126]), N.scale, ref S[8127]), N.setScalar, ref S[8128], (J.T(J.Get(self, N.open, ref S[8129])) ? 5d : 0.01d));
_ = J.M(J.Get(self, N.cracks, ref S[8130]), N.forEach, ref S[8131], J.F1((_434, k_1284) => J.Set(k_1284, N.visible, ref S[8133], J.Get(self, N.open, ref S[8132]))));
return default(Val);
}
public static Val Masquer_83_fireAt(Val self, Val pos_1285, Val r_1286) { if ((!J.Eq(J.Get(J.Get(self, N.G, ref S[8134]), N.level, ref S[8135]), (Val)("mum")) || J.T(J.Get(self, N.dead, ref S[8136])))) { return (Val)(false);
}
{ Arr t460 = J.It(J.Get(self, N.bowls, ref S[8137])); for (int it460 = 0; it460 < t460.n; it460++) { Val b_1287 = t460.a[it460];
{ if ((!J.T(J.Get(b_1287, N.lit, ref S[8138])) && (J.N(J.M(pos_1285, N.distanceTo, ref S[8141], J.Get(b_1287, N.top, ref S[8142]))) < J.N(J.Add((Val)(1.6d), r_1286))))) { _ = J.M(b_1287, N.light, ref S[8143], J.Get(self, N.G, ref S[8144]), true);
_ = M_audio.sfx_20((Val)("brazier"), default(Val));
_ = M_fx.burst_22(J.M(J.Get(b_1287, N.top, ref S[8145]), N.clone, ref S[8146]), J.O(L1, 30d, 16752720d, 6d, 0.8d, 0.5d, 2d));
if (!J.T(J.Get(self, N.awake, ref S[8147]))) { return (Val)(true);
}
_ = J.M(J.Get(self, N.G, ref S[8148]), N.hintOnce, ref S[8149], "mum-guard-bowl", "A lit bowl. It always stands across the ring from you: go to the bowl opposite this one.", 8d);
return (Val)(true);
}
} } }
if ((!J.T(J.Get(self, N.awake, ref S[8150])) || (J.N(J.M(pos_1285, N.distanceTo, ref S[8153], J.M(self, N.hitSphere, ref S[8154]))) > J.N(J.Add((Val)(2.8d), r_1286))))) { return (Val)(false);
}
if (J.T(J.Get(self, N.open, ref S[8155]))) { _ = J.M(self, N.hurt, ref S[8156], 1d, J.M(pos_1285, N.clone, ref S[8157]));
} else { _ = J.M(self, N.clang, ref S[8158], J.M(pos_1285, N.clone, ref S[8159]));
}
return (Val)(true);
}
public static Val Masquer_83_waterAt(Val self, Val pos_1288, Val r_1289) { if ((!J.Eq(J.Get(J.Get(self, N.G, ref S[8160]), N.level, ref S[8161]), (Val)("mum")) || J.T(J.Get(self, N.dead, ref S[8162])))) { return (Val)(false);
}
{ Arr t461 = J.It(J.Get(self, N.bowls, ref S[8163])); for (int it461 = 0; it461 < t461.n; it461++) { Val b_1290 = t461.a[it461];
{ if ((J.T(J.Get(b_1290, N.lit, ref S[8164])) && (J.N(J.M(pos_1288, N.distanceTo, ref S[8167], J.Get(b_1290, N.top, ref S[8168]))) < J.N(J.Add((Val)(1.8d), r_1289))))) { _ = J.M(b_1290, N.snuff, ref S[8169]);
_ = M_audio.sfx_20((Val)("splash"), default(Val));
return (Val)(true);
}
} } }
return (J.T(out Val t462, (J.T(out Val t463, J.Get(self, N.awake, ref S[8170])) ? J.Get(self, N.open, ref S[8171]) : t463)) ? (Val)((J.N(J.M(pos_1288, N.distanceTo, ref S[8174], J.M(self, N.hitSphere, ref S[8175]))) < J.N(J.Add((Val)(2.8d), r_1289)))) : t462);
}
public static Val Masquer_83_gust(Val self, Val pl_1291, Val f_1292) { if ((!J.T(J.Get(self, N.awake, ref S[8176])) || !J.T(J.Get(self, N.open, ref S[8177])))) { return default(Val);
}
double dx_1293 = (J.Xn(J.Get(self, N.pos, ref S[8178]), ref S[8179]) - J.Xn(J.Get(pl_1291, N.pos, ref S[8180]), ref S[8181]));
double dz_1294 = (J.Zn(J.Get(self, N.pos, ref S[8182]), ref S[8183]) - J.Zn(J.Get(pl_1291, N.pos, ref S[8184]), ref S[8185]));
double d_1295 = Lib.Hypot(dx_1293, dz_1294);
if (((d_1295 < 9d) && ((((dx_1293 * J.Xn(f_1292, ref S[8188])) + (dz_1294 * J.Zn(f_1292, ref S[8189]))) / (J.T(out double t465, d_1295) ? t465 : 1d)) > 0.4d))) { _ = J.M(self, N.hurt, ref S[8190], 1d, J.M(J.M(self, N.hitSphere, ref S[8191]), N.clone, ref S[8192]));
}
return default(Val);
}
public static Val Masquer_83_pound(Val self, Val q_1296) { if ((J.T(J.Get(self, N.open, ref S[8193])) && (Lib.Hypot((J.Xn(q_1296, ref S[8200]) - J.Xn(J.Get(self, N.pos, ref S[8201]), ref S[8202])), (J.Zn(q_1296, ref S[8203]) - J.Zn(J.Get(self, N.pos, ref S[8204]), ref S[8205]))) < 5.5d))) { _ = J.M(self, N.hurt, ref S[8206], 2d, J.M(q_1296, N.clone, ref S[8207]));
}
return default(Val);
}
public static Val Masquer_83_solidHit(Val self, Val pos_1297) { return (J.T(out Val t466, J.Get(self, N.awake, ref S[8208])) ? (Val)((J.N(J.M(pos_1297, N.distanceTo, ref S[8211], J.M(self, N.hitSphere, ref S[8212]))) < 2.6d)) : t466);
}
public static Val Masquer_83_targets(Val self, Val consider_1298, Val wantFire_1299, Val wantWater_1300) { if ((!J.T(J.Get(self, N.awake, ref S[8213])) || !J.Eq(J.Get(J.Get(self, N.G, ref S[8214]), N.level, ref S[8215]), (Val)("mum")))) { return default(Val);
}
Val k_1301 = J.Get(J.Get(J.Get(self, N.G, ref S[8216]), N.spells, ref S[8217]), N.kind, ref S[8218]);
Val p_1302 = J.Get(J.Get(J.Get(self, N.G, ref S[8219]), N.player, ref S[8220]), N.pos, ref S[8221]);
if ((J.T(wantFire_1299) || J.Eq(k_1301, (Val)("ember")))) { { Arr t467 = J.It(J.Get(self, N.bowls, ref S[8222])); for (int it467 = 0; it467 < t467.n; it467++) { Val b_1303 = t467.a[it467];
{ if ((!J.T(J.Get(b_1303, N.lit, ref S[8223])) && (Lib.Hypot((J.Xn(J.Get(b_1303, N.top, ref S[8230]), ref S[8231]) - J.Xn(p_1302, ref S[8232])), (J.Zn(J.Get(b_1303, N.top, ref S[8233]), ref S[8234]) - J.Zn(p_1302, ref S[8235]))) < 24d))) { _ = J.C(consider_1298, J.M(J.Get(b_1303, N.top, ref S[8236]), N.clone, ref S[8237]), 0.45d);
}
} } }
}
if (((J.T(J.Get(self, N.open, ref S[8238])) && !J.T(wantWater_1300)) && ((J.T(wantFire_1299) || J.Eq(k_1301, (Val)("ember"))) || J.Eq(k_1301, (Val)("gale"))))) { _ = J.C(consider_1298, J.M(J.M(self, N.hitSphere, ref S[8239]), N.clone, ref S[8240]), 0.6d);
}
return default(Val);
}
public static Val Tusker_87_ctor(Val self, Val G_1304) { _ = Guardian_35_ctor(self, G_1304, "gliss", "the Floe Tusker", "gliss", 9d, 3d);
_ = J.Set(self, N.heartKey, ref S[8241], "heart34");
_ = J.Set(self, N.intro, ref S[8242], "Old bull of the frozen mere");
_ = J.Set(self, N.hint, ref S[8243], "Blows glance off its hide. Ember melts the cracked ice into holes: stand where its charge must cross one.");
Val c_1305 = (Val)new Three.Vector3((J.Xn(M_world.GLISS_54, ref S[8244]) + J.Xn(J.Get(M_world.GL_104, N.guard, ref S[8245]), ref S[8246])), 0d, (J.Zn(M_world.GLISS_54, ref S[8247]) + J.Zn(J.Get(M_world.GL_104, N.guard, ref S[8248]), ref S[8249])));
_ = J.Set(c_1305, N.y, ref S[8253], M_world.groundAt_145(J.Xn(c_1305, ref S[8250]), J.Zn(c_1305, ref S[8251]), (J.Yn(M_world.GLISS_54, ref S[8252]) + 10d)));
_ = J.Set(self, N.home, ref S[8254], c_1305);
_ = J.M(J.Get(self, N.pos, ref S[8255]), N.copy, ref S[8256], c_1305);
_ = J.Set(self, N.yaw, ref S[8257], 0d);
_ = J.Set(self, N.mode, ref S[8258], "sleep");
_ = J.Set(self, N.modeT, ref S[8259], 0d);
_ = J.Set(self, N.shotT, ref S[8260], 2d);
_ = J.Set(self, N.dir, ref S[8261], (Val)new Three.Vector3());
Val b_1306 = J.Set(self, N.body, ref S[8262], (Val)new Three.Group());
_ = J.M(J.Get(self, N.obj, ref S[8263]), N.add, ref S[8264], b_1306);
{ Val q_1307 = J.M(M_beasts.BEASTS_24, N.tusker, ref S[8265], b_1306, M_beasts.skin_7(default(Val)));
_ = J.Set(self, N.tusks, ref S[8267], J.Get(q_1307, N.tusks, ref S[8266]));
_ = J.Set(self, N.eyes, ref S[8269], J.Get(q_1307, N.eyes, ref S[8268]));
}
_ = J.Set(self, N.glow, ref S[8270], M_fx.glowSprite_24((Val)(12577023d), 0.01d, 0.7d));
_ = J.Set(J.Get(J.Get(self, N.glow, ref S[8273]), N.position, ref S[8274]), N.y, ref S[8275], 2.2d);
_ = J.M(J.Get(self, N.obj, ref S[8276]), N.add, ref S[8277], J.Get(self, N.glow, ref S[8278]));
_ = J.M(self, N.sleepPose, ref S[8279]);
return default(Val);
}
public static Val Tusker_87_rink(Val self) { return (J.NN(out Val t469, J.Get(J.Get(self, N.G, ref S[8280]), N.gliss, ref S[8281])) ? J.Get(J.Get(t469, N.rinks, ref S[8282]), N.arena, ref S[8283]) : default(Val));
}
public static Val Tusker_87_sleepPose(Val self) { _ = J.Set(self, N.mode, ref S[8284], "sleep");
_ = J.M(J.Get(self, N.pos, ref S[8285]), N.copy, ref S[8286], J.Get(self, N.home, ref S[8287]));
_ = J.Set(self, N.yaw, ref S[8288], 0d);
_ = J.M(J.Get(J.Get(self, N.obj, ref S[8289]), N.position, ref S[8290]), N.copy, ref S[8291], J.Get(self, N.pos, ref S[8292]));
_ = J.M(J.Get(J.Get(self, N.obj, ref S[8293]), N.rotation, ref S[8294]), N.set, ref S[8295], 0d, 0d, 0d);
_ = J.Set(J.Get(J.Get(self, N.body, ref S[8298]), N.position, ref S[8299]), N.y, ref S[8300], 0d);
_ = J.M(J.Get(self, N.eyes, ref S[8301]), N.forEach, ref S[8302], J.F1((_444, e_1308) => J.Set(e_1308, N.visible, ref S[8303], false)));
_ = J.Set(J.Get(self, N.obj, ref S[8306]), N.visible, ref S[8307], !J.T(J.Get(self, N.dead, ref S[8305])));
return default(Val);
}
public static Val Tusker_87_get_open(Val self) { return (Val)(J.Eq(J.Get(self, N.mode, ref S[8308]), (Val)("founder")));
}
public static Val Tusker_87_hitSphere(Val self) { return J.M(v3b_31, N.set, ref S[8309], J.X(J.Get(self, N.pos, ref S[8310]), ref S[8311]), (J.Yn(J.Get(self, N.pos, ref S[8312]), ref S[8313]) + (J.T(J.Get(self, N.open, ref S[8314])) ? 0.9d : 2d)), J.Z(J.Get(self, N.pos, ref S[8315]), ref S[8316]));
}
public static Val Tusker_87_close(Val self) { if (J.T(J.Get(self, N.open, ref S[8317]))) { _ = J.Set(self, N.modeT, ref S[8319], Lib.Max(J.Gn(self, N.modeT, ref S[8318]), (FOUND_T_86 - 0.4d)));
}
return default(Val);
}
public static Val Tusker_87_wake(Val self) { _ = Guardian_35_wake(self);
_ = J.Set(self, N.mode, ref S[8320], "eye");
_ = J.Set(self, N.modeT, ref S[8321], 0d);
_ = J.Set(self, N.shotT, ref S[8322], 1.8d);
_ = J.M(J.Get(self, N.eyes, ref S[8323]), N.forEach, ref S[8324], J.F1((_449, e_1309) => J.Set(e_1309, N.visible, ref S[8325], true)));
return default(Val);
}
public static Val Tusker_87_free(Val self, Val x_1310, Val z_1311) { Val R_1312 = J.M(self, N.rink, ref S[8326]);
double m_1313 = 2d;
if (((((!J.T(R_1312) || (J.N(x_1310) < (J.Gn(R_1312, N.x0, ref S[8328]) + m_1313))) || (J.N(z_1311) < (J.Gn(R_1312, N.z0, ref S[8330]) + m_1313))) || (J.N(x_1310) > ((J.Gn(R_1312, N.x0, ref S[8333]) + (J.N(J.Get(R_1312, N.cols, ref S[8334])) * 3d)) - m_1313))) || (J.N(z_1311) > ((J.Gn(R_1312, N.z0, ref S[8337]) + (J.Gn(R_1312, N.nr, ref S[8338]) * 3d)) - m_1313)))) { return (Val)(false);
}
Val Gl_1314 = J.Get(J.Get(self, N.G, ref S[8339]), N.gliss, ref S[8340]);
double i_1315 = Math.Floor(((J.N(x_1310) - J.Gn(R_1312, N.x0, ref S[8341])) / 3d));
double j_1316 = Math.Floor(((J.N(z_1311) - J.Gn(R_1312, N.z0, ref S[8342])) / 3d));
{ double b_1317 = (-1d);
for (; (b_1317 <= 1d); b_1317++) { { { double a_1318 = (-1d);
for (; (a_1318 <= 1d); a_1318++) { { if (!J.Eq(J.M(Gl_1314, N.kind, ref S[8343], R_1312, (i_1315 + a_1318), (j_1316 + b_1317)), (Val)("#"))) { continue;
}
Val q_1319 = J.M(Gl_1314, N.cellPos, ref S[8344], R_1312, (i_1315 + a_1318), (j_1316 + b_1317));
if ((Lib.Hypot((J.Xn(q_1319, ref S[8347]) - J.N(x_1310)), (J.Zn(q_1319, ref S[8348]) - J.N(z_1311))) < 3.2d)) { return (Val)(false);
}
} } }
} } }
{ Arr t472 = J.It(J.Get(Gl_1314, N.studs, ref S[8349])); for (int it472 = 0; it472 < t472.n; it472++) { Val u_1320 = t472.a[it472];
{ if (((J.N(J.Get(u_1320, N.h, ref S[8351])) > 0.3d) && (Lib.Hypot((J.Xn(u_1320, ref S[8354]) - J.N(x_1310)), (J.Zn(u_1320, ref S[8355]) - J.N(z_1311))) < 3d))) { return (Val)(false);
}
} } }
{ Arr t473 = J.It(J.Get(J.Get(J.Get(self, N.G, ref S[8356]), N.spells, ref S[8357]), N.pillars, ref S[8358])); for (int it473 = 0; it473 < t473.n; it473++) { Val q_1321 = t473.a[it473];
{ if (((J.Gn(q_1321, N.life, ref S[8360]) > 0d) && (Lib.Hypot((J.Xn(q_1321, ref S[8364]) - J.N(x_1310)), (J.Zn(q_1321, ref S[8365]) - J.N(z_1311))) < (J.Gn(q_1321, N.r, ref S[8366]) + 1.8d)))) { return (Val)(false);
}
} } }
return (Val)(true);
}
public static Val Tusker_87_update(Val self, Val dt_1322) { if (J.T(J.Get(self, N.dead, ref S[8367]))) { _ = J.Set(J.Get(self, N.obj, ref S[8369]), N.visible, ref S[8370], false);
return default(Val);
}
if (!J.T(J.M(self, N.tick, ref S[8371], dt_1322))) { _ = J.M(J.Get(J.Get(self, N.obj, ref S[8372]), N.position, ref S[8373]), N.copy, ref S[8374], J.Get(self, N.pos, ref S[8375]));
return default(Val);
}
Val G_1323 = J.Get(self, N.G, ref S[8376]);
Val pl_1324 = J.Get(G_1323, N.player, ref S[8377]);
Val p_1325 = J.Get(self, N.pos, ref S[8378]);
Val R_1326 = J.M(self, N.rink, ref S[8379]);
Val Gl_1327 = J.Get(G_1323, N.gliss, ref S[8380]);
_ = J.Set(self, N.modeT, ref S[8382], J.Add(J.Get(self, N.modeT, ref S[8381]), dt_1322));
double want_1328 = Lib.Atan2((J.Xn(J.Get(pl_1324, N.pos, ref S[8383]), ref S[8384]) - J.Xn(p_1325, ref S[8385])), (J.Zn(J.Get(pl_1324, N.pos, ref S[8386]), ref S[8387]) - J.Zn(p_1325, ref S[8388])));
if (J.Eq(J.Get(self, N.mode, ref S[8389]), (Val)("eye"))) { double d_1329 = (want_1328 - J.Gn(self, N.yaw, ref S[8390]));
_ = (d_1329 = Lib.Atan2(Lib.Sin(d_1329), Lib.Cos(d_1329)));
_ = J.Set(self, N.yaw, ref S[8392], (J.Gn(self, N.yaw, ref S[8391]) + Lib.Max(((-3d) * J.N(dt_1322)), Lib.Min((3d * J.N(dt_1322)), d_1329))));
_ = J.Set(J.Get(J.Get(self, N.body, ref S[8396]), N.position, ref S[8397]), N.y, ref S[8398], (Math.Abs(Lib.Sin((J.N(J.Get(self, N.t, ref S[8395])) * 6d))) * 0.1d));
if ((J.Set(self, N.shotT, ref S[8402], (J.Gn(self, N.shotT, ref S[8401]) - J.N(dt_1322))) <= 0d)) { _ = J.Set(self, N.shotT, ref S[8403], 2.6d);
_ = J.M(self, N.shoot, ref S[8404], J.M(J.M(v3b_31, N.set, ref S[8405], J.X(p_1325, ref S[8406]), (J.Yn(p_1325, ref S[8407]) + 2.2d), J.Z(p_1325, ref S[8408])), N.clone, ref S[8409]), J.M(J.M(J.Get(pl_1324, N.pos, ref S[8410]), N.clone, ref S[8411]), N.setY, ref S[8412], (J.Yn(J.Get(pl_1324, N.pos, ref S[8413]), ref S[8414]) + 0.8d)), 15d, 13627391d, 0.15d);
}
_ = J.M(self, N.touch, ref S[8415], 2.8d, 3.2d);
if (((J.Gn(self, N.modeT, ref S[8417]) > TK_EYE_85) && (Math.Abs(d_1329) < 0.2d))) { _ = J.Set(self, N.mode, ref S[8418], "charge");
_ = J.Set(self, N.modeT, ref S[8419], 0d);
_ = J.M(J.Get(self, N.dir, ref S[8420]), N.set, ref S[8421], Lib.Sin(J.Gn(self, N.yaw, ref S[8422])), 0d, Lib.Cos(J.Gn(self, N.yaw, ref S[8423])));
_ = M_audio.sfx_20((Val)("horn"), default(Val));
_ = J.M(G_1323, N.shake, ref S[8424], 0.3d);
_ = M_input.rumble_8(0.5d, 0.4d, 200d);
}
} else if (J.Eq(J.Get(self, N.mode, ref S[8425]), (Val)("charge"))) { double nx_1330 = (J.Xn(p_1325, ref S[8426]) + ((J.Xn(J.Get(self, N.dir, ref S[8427]), ref S[8428]) * TK_V_84) * J.N(dt_1322)));
double nz_1331 = (J.Zn(p_1325, ref S[8429]) + ((J.Zn(J.Get(self, N.dir, ref S[8430]), ref S[8431]) * TK_V_84) * J.N(dt_1322)));
_ = J.Set(J.Get(J.Get(self, N.body, ref S[8435]), N.position, ref S[8436]), N.y, ref S[8437], (Math.Abs(Lib.Sin((J.N(J.Get(self, N.t, ref S[8434])) * 14d))) * 0.15d));
if ((!J.T(J.M(self, N.free, ref S[8438], nx_1330, nz_1331)) || (J.Gn(self, N.modeT, ref S[8440]) > 4d))) { _ = J.Set(self, N.mode, ref S[8441], "skid");
_ = J.Set(self, N.modeT, ref S[8442], 0d);
_ = M_audio.sfx_20((Val)("thud"), default(Val));
_ = J.M(G_1323, N.shake, ref S[8443], 0.35d);
_ = M_fx.burst_22(J.M(J.M(v3b_31, N.set, ref S[8444], J.X(p_1325, ref S[8445]), (J.Yn(p_1325, ref S[8446]) + 0.4d), J.Z(p_1325, ref S[8447])), N.clone, ref S[8448]), J.O(L29, 30d, 15268095d, 6d, 0.6d, 0.5d, true));
} else { _ = J.Set(p_1325, N.x, ref S[8449], nx_1330);
_ = J.Set(p_1325, N.z, ref S[8450], nz_1331);
if ((Lib.Random() < (J.N(dt_1322) * 30d))) { _ = M_fx.spawn_19(J.M(v3b_31, N.set, ref S[8451], J.X(p_1325, ref S[8452]), (J.Yn(p_1325, ref S[8453]) + 0.2d), J.Z(p_1325, ref S[8454])), J.O(L5, ((-J.Xn(J.Get(self, N.dir, ref S[8455]), ref S[8456])) * 3d), 1.5d, ((-J.Zn(J.Get(self, N.dir, ref S[8457]), ref S[8458])) * 3d)), J.O(L6, 15268095d, 0.5d, 0.45d));
}
}
Val c_1332 = (J.NN(out Val t477, Gl_1327) ? J.M(t477, N.cellAt, ref S[8459], J.X(p_1325, ref S[8460]), J.Z(p_1325, ref S[8461]), J.Y(p_1325, ref S[8462])) : default(Val));
if ((J.T(c_1332) && J.Eq(J.M(Gl_1327, N.kind, ref S[8463], J.Get(c_1332, N.R, ref S[8464]), J.Get(c_1332, N.i, ref S[8465]), J.Get(c_1332, N.j, ref S[8466])), (Val)("~")))) { Val q_1333 = J.M(Gl_1327, N.cellPos, ref S[8467], J.Get(c_1332, N.R, ref S[8468]), J.Get(c_1332, N.i, ref S[8469]), J.Get(c_1332, N.j, ref S[8470]));
_ = J.Set(p_1325, N.x, ref S[8472], J.X(q_1333, ref S[8471]));
_ = J.Set(p_1325, N.z, ref S[8474], J.Z(q_1333, ref S[8473]));
_ = J.Set(self, N.cell, ref S[8475], c_1332);
_ = J.Set(self, N.mode, ref S[8476], "founder");
_ = J.Set(self, N.modeT, ref S[8477], 0d);
_ = J.Set(self, N.took, ref S[8478], 0d);
_ = M_audio.sfx_20((Val)("splash"), default(Val));
_ = M_audio.sfx_20((Val)("hit"), default(Val));
_ = J.M(G_1323, N.shake, ref S[8479], 0.6d);
_ = M_input.rumble_8(0.9d, 0.6d, 300d);
_ = M_fx.burst_22(J.M(q_1333, N.setY, ref S[8480], (J.Yn(p_1325, ref S[8481]) + 0.5d)), J.O(L1, 60d, 13627391d, 8d, 1d, 0.6d, 4d));
_ = J.M(J.Get(G_1323, N.ui, ref S[8482]), N.banner, ref S[8483], "it went through the ice", "It founders!", "Hit it now");
_ = J.M(G_1323, N.hintOnce, ref S[8484], "gliss-guard-open", "Stuck in the hole: anything hurts it now, a ground pound beside it twice.", 7d);
} else { _ = J.M(self, N.touch, ref S[8485], 2.8d, 3.2d);
}
} else if (J.Eq(J.Get(self, N.mode, ref S[8486]), (Val)("skid"))) { _ = J.Set(J.Get(J.Get(self, N.body, ref S[8489]), N.position, ref S[8490]), N.y, ref S[8491], 0d);
if ((J.Gn(self, N.modeT, ref S[8493]) > 0.9d)) { _ = J.Set(self, N.mode, ref S[8494], "eye");
_ = J.Set(self, N.modeT, ref S[8495], 0d);
}
} else if (J.Eq(J.Get(self, N.mode, ref S[8496]), (Val)("founder"))) { _ = J.Set(J.Get(J.Get(self, N.body, ref S[8500]), N.position, ref S[8501]), N.y, ref S[8502], ((-1.3d) + (Lib.Sin((J.N(J.Get(self, N.t, ref S[8499])) * 3d)) * 0.12d)));
_ = J.Set(J.Get(J.Get(self, N.body, ref S[8506]), N.rotation, ref S[8507]), N.z, ref S[8508], (Lib.Sin((J.N(J.Get(self, N.t, ref S[8505])) * 4d)) * 0.08d));
if ((Lib.Random() < (J.N(dt_1322) * 8d))) { _ = M_fx.spawn_19(J.M(v3b_31, N.set, ref S[8509], (J.Xn(p_1325, ref S[8510]) + ((Lib.Random() - 0.5d) * 3d)), (J.Yn(p_1325, ref S[8511]) + 0.2d), (J.Zn(p_1325, ref S[8512]) + ((Lib.Random() - 0.5d) * 3d))), J.O(L5, 0d, 2d, 0d), J.O(L6, 13627391d, 0.6d, 0.4d));
}
if ((J.Gn(self, N.modeT, ref S[8514]) > FOUND_T_86)) { _ = J.Set(self, N.mode, ref S[8515], "eye");
_ = J.Set(self, N.modeT, ref S[8516], 0d);
_ = J.Set(self, N.shotT, ref S[8517], 1.2d);
_ = J.Set(J.Get(J.Get(self, N.body, ref S[8520]), N.rotation, ref S[8521]), N.z, ref S[8522], 0d);
Val c_1334 = J.Get(self, N.cell, ref S[8523]);
if (J.T(c_1334)) { Val n_1335 = J.M(Gl_1327, N.idx, ref S[8524], J.Get(c_1334, N.R, ref S[8525]), J.Get(c_1334, N.i, ref S[8526]), J.Get(c_1334, N.j, ref S[8527]));
if ((J.N(J.GetK(J.Get(J.Get(c_1334, N.R, ref S[8530]), N.t, ref S[8531]), n_1335)) > 0d)) { _ = J.SetK(J.Get(J.Get(c_1334, N.R, ref S[8534]), N.t, ref S[8535]), n_1335, 0.001d);
}
}
_ = J.M(self, N.ringOut, ref S[8536], J.M(p_1325, N.clone, ref S[8537]), 12577023d, 9d);
_ = M_audio.sfx_20((Val)("thunder"), default(Val));
}
}



_ = J.M(self, N.pose, ref S[8538]);
return default(Val);
}
public static Val Tusker_87_pose(Val self) { Val o_1336 = J.Get(self, N.obj, ref S[8539]);
_ = J.M(J.Get(o_1336, N.position, ref S[8540]), N.copy, ref S[8541], J.Get(self, N.pos, ref S[8542]));
_ = J.Set(J.Get(o_1336, N.rotation, ref S[8545]), N.y, ref S[8546], J.Get(self, N.yaw, ref S[8544]));
_ = J.M(J.Get(J.Get(self, N.glow, ref S[8547]), N.scale, ref S[8548]), N.setScalar, ref S[8549], (J.T(J.Get(self, N.open, ref S[8550])) ? 5d : 0.01d));
return default(Val);
}
public static Val Tusker_87_fireAt(Val self, Val pos_1337, Val r_1338) { if (((!J.Eq(J.Get(J.Get(self, N.G, ref S[8551]), N.level, ref S[8552]), (Val)("gliss")) || !J.T(J.Get(self, N.awake, ref S[8553]))) || (J.N(J.M(pos_1337, N.distanceTo, ref S[8556], J.M(self, N.hitSphere, ref S[8557]))) > J.N(J.Add((Val)(2.6d), r_1338))))) { return (Val)(false);
}
if (J.T(J.Get(self, N.open, ref S[8558]))) { _ = J.M(self, N.hurt, ref S[8559], 1d, J.M(pos_1337, N.clone, ref S[8560]));
} else { _ = J.M(self, N.clang, ref S[8561], J.M(pos_1337, N.clone, ref S[8562]));
}
return (Val)(true);
}
public static Val Tusker_87_waterAt(Val self, Val pos_1339, Val r_1340) { return (J.T(out Val t484, (J.T(out Val t485, (Val)(J.Eq(J.Get(J.Get(self, N.G, ref S[8563]), N.level, ref S[8564]), (Val)("gliss")))) ? J.Get(self, N.awake, ref S[8565]) : t485)) ? (Val)((J.N(J.M(pos_1339, N.distanceTo, ref S[8568], J.M(self, N.hitSphere, ref S[8569]))) < J.N(J.Add((Val)(2.6d), r_1340)))) : t484);
}
public static Val Tusker_87_gust(Val self, Val pl_1341, Val f_1342) { if ((!J.T(J.Get(self, N.awake, ref S[8570])) || !J.T(J.Get(self, N.open, ref S[8571])))) { return default(Val);
}
double dx_1343 = (J.Xn(J.Get(self, N.pos, ref S[8572]), ref S[8573]) - J.Xn(J.Get(pl_1341, N.pos, ref S[8574]), ref S[8575]));
double dz_1344 = (J.Zn(J.Get(self, N.pos, ref S[8576]), ref S[8577]) - J.Zn(J.Get(pl_1341, N.pos, ref S[8578]), ref S[8579]));
double d_1345 = Lib.Hypot(dx_1343, dz_1344);
if (((d_1345 < 9d) && ((((dx_1343 * J.Xn(f_1342, ref S[8582])) + (dz_1344 * J.Zn(f_1342, ref S[8583]))) / (J.T(out double t487, d_1345) ? t487 : 1d)) > 0.4d))) { _ = J.M(self, N.hurt, ref S[8584], 1d, J.M(J.M(self, N.hitSphere, ref S[8585]), N.clone, ref S[8586]));
}
return default(Val);
}
public static Val Tusker_87_pound(Val self, Val q_1346) { if ((J.T(J.Get(self, N.open, ref S[8587])) && (Lib.Hypot((J.Xn(q_1346, ref S[8594]) - J.Xn(J.Get(self, N.pos, ref S[8595]), ref S[8596])), (J.Zn(q_1346, ref S[8597]) - J.Zn(J.Get(self, N.pos, ref S[8598]), ref S[8599]))) < 5.5d))) { _ = J.M(self, N.hurt, ref S[8600], 2d, J.M(q_1346, N.clone, ref S[8601]));
}
return default(Val);
}
public static Val Tusker_87_solidHit(Val self, Val pos_1347) { return (J.T(out Val t488, J.Get(self, N.awake, ref S[8602])) ? (Val)((J.N(J.M(pos_1347, N.distanceTo, ref S[8605], J.M(self, N.hitSphere, ref S[8606]))) < 2.4d)) : t488);
}
public static Val Tusker_87_targets(Val self, Val consider_1348, Val wantFire_1349, Val wantWater_1350) { if ((!J.T(J.Get(self, N.awake, ref S[8607])) || !J.Eq(J.Get(J.Get(self, N.G, ref S[8608]), N.level, ref S[8609]), (Val)("gliss")))) { return default(Val);
}
Val k_1351 = J.Get(J.Get(J.Get(self, N.G, ref S[8610]), N.spells, ref S[8611]), N.kind, ref S[8612]);
if (((J.T(J.Get(self, N.open, ref S[8613])) && !J.T(wantWater_1350)) && ((J.T(wantFire_1349) || J.Eq(k_1351, (Val)("ember"))) || J.Eq(k_1351, (Val)("gale"))))) { _ = J.C(consider_1348, J.M(J.M(self, N.hitSphere, ref S[8614]), N.clone, ref S[8615]), 0.6d);
}
return default(Val);
}
public static Val Guardians_88_ctor(Val self, Val G_1352) { _ = J.Set(self, N.G, ref S[8616], G_1352);
_ = J.Set(J.Get(G_1352, N.state, ref S[8620]), N.guard, ref S[8621], (J.T(out Val t490, J.Get(J.Get(G_1352, N.state, ref S[8618]), N.guard, ref S[8619])) ? t490 : (Val)J.O0()));
_ = J.Set(self, N.all, ref S[8622], J.A(J.New((Val)Titan_42, G_1352), J.New((Val)Sentinel_36, G_1352), J.New((Val)Warden_37, G_1352), J.New((Val)Leviathan_40, G_1352), J.New((Val)Thornmother_43, G_1352), J.New((Val)Shade_44, G_1352), J.New((Val)Sandwyrm_45, G_1352), J.New((Val)Thunderhawk_46, G_1352), J.New((Val)Golem_48, G_1352), J.New((Val)Choir_49, G_1352), J.New((Val)Sporeking_50, G_1352), J.New((Val)Maw_51, G_1352), J.New((Val)Toad_52, G_1352), J.New((Val)Rumbleback_53, G_1352), J.New((Val)Ringhorn_54, G_1352), J.New((Val)Frostbark_55, G_1352), J.New((Val)Haywarden_56, G_1352), J.New((Val)Millwheel_61, G_1352), J.New((Val)Gloamhound_60, G_1352), J.New((Val)Ram_66, G_1352), J.New((Val)Hauler_63, G_1352), J.New((Val)Daubgiant_68, G_1352), J.New((Val)CanopyKing_74, G_1352), J.New((Val)Hornback_78, G_1352), J.New((Val)Masquer_83, G_1352), J.New((Val)Tusker_87, G_1352)));
_ = J.Set(self, N.by, ref S[8626], Lib.Object_fromEntries(J.M(J.Get(self, N.all, ref S[8623]), N.map, ref S[8624], J.F1((_460, g_1353) => J.A(J.Get(g_1353, N.id, ref S[8625]), g_1353)))));
return default(Val);
}
public static Val Guardians_88_left(Val self) { Val l_1354 = J.M(J.Get(self, N.all, ref S[8627]), N.filter, ref S[8628], J.F1((_462, g_1355) => (Val)(!J.T(J.Get(g_1355, N.dead, ref S[8629])))));
return (Val)((J.T(J.Len(l_1354)) ? string.Concat("Still to find: ", J.S(J.M(J.M(l_1354, N.map, ref S[8630], J.F1((_463, g_1356) => J.M(J.Get(g_1356, N.name, ref S[8631]), N.replace, ref S[8632], Lib.Regex("^the ", ""), "the "))), N.join, ref S[8633], ", "))) : "Every guardian rests"));
}
public static Val Guardians_88_get_active(Val self) { Val all_1357 = J.Get(self, N.all, ref S[8634]);
{ double i_1358 = 0d;
for (; (i_1358 < J.Len(all_1357)); i_1358++) { { if (J.T(J.Get(J.At(all_1357, i_1358), N.awake, ref S[8635]))) { return J.At(all_1357, i_1358);
}
} } }
return Val.Null;
}
public static Val Guardians_88_restore(Val self) { { Arr t491 = J.It(J.Get(self, N.all, ref S[8636])); for (int it491 = 0; it491 < t491.n; it491++) { Val g_1359 = t491.a[it491];
{ _ = J.M(g_1359, N.sleepPose, ref S[8637]);
if ((J.T(J.Get(g_1359, N.dead, ref S[8638])) && !J.T(J.GetK(J.Get(J.Get(self, N.G, ref S[8639]), N.state, ref S[8640]), J.Get(g_1359, N.heartKey, ref S[8641]))))) { if (J.NN(out Val t492, J.GetK(J.Get(J.Get(self, N.G, ref S[8642]), N.heartOf, ref S[8643]), J.Get(g_1359, N.isle, ref S[8644])))) { _ = J.M(t492, N.setProgress, ref S[8645], 3d); }
}
} } }
return default(Val);
}
public static Val Guardians_88_update(Val self, Val dt_1360) { double t_1361 = J.Set(self, N.turn, ref S[8647], (double)(J.I(J.N(J.Add((J.T(out Val t493, J.Get(self, N.turn, ref S[8646])) ? t493 : (Val)(0d)), (Val)(1d)))) & J.I(7d)));
Val lv_1362 = J.Get(J.Get(self, N.G, ref S[8648]), N.level, ref S[8649]);
{ double i_1363 = 0d;
for (; (i_1363 < J.Len(J.Get(self, N.all, ref S[8651]))); i_1363++) { { Val g_1364 = J.At(J.Get(self, N.all, ref S[8652]), i_1363);
if ((J.Eq(J.Get(g_1364, N.isle, ref S[8653]), lv_1362) || !J.Eq(J.Get(g_1364, N.state, ref S[8654]), (Val)("sleep")))) { _ = J.M(g_1364, N.update, ref S[8655], dt_1360);
} else if (((double)(J.I(i_1363) & J.I(7d)) == t_1361)) { _ = J.M(g_1364, N.update, ref S[8656], (J.N(dt_1360) * 8d));
}

} } }
return default(Val);
}
public static Val Guardians_88_interact(Val self) { return Val.Null;
}
public static Val Guardians_88_callOut(Val self) { Val g_1365 = default(Val);
g_1365 = (J.T(out Val t494, (Val)(!J.T(J.Get(J.Get(self, N.G, ref S[8657]), N.peace, ref S[8658])))) ? J.M(J.Get(self, N.all, ref S[8659]), N.find, ref S[8660], J.F1((_469, q_1366) => J.M(q_1366, N.near, ref S[8661]))) : t494);
return (J.T(g_1365) ? J.O(L30, string.Concat("<span class=\"btn x\">X</span> Call out ", J.S(J.Get(g_1365, N.name, ref S[8662]))), J.F0((_470) => J.M(g_1365, N.wake, ref S[8663]))) : Val.Null);
}
public static Val Guardians_88_pound(Val self, Val p_1367, Val r_1368) { { Arr t495 = J.It(J.Get(self, N.all, ref S[8664])); for (int it495 = 0; it495 < t495.n; it495++) { Val g_1369 = t495.a[it495];
{ if (J.NN(out Val t496, J.Get(g_1369, N.pound, ref S[8665]))) { _ = J.CS(t496, g_1369, p_1367, r_1368); }
} } }
return default(Val);
}
public static Val Guardians_88_gust(Val self, Val pl_1370, Val f_1371) { { Arr t497 = J.It(J.Get(self, N.all, ref S[8666])); for (int it497 = 0; it497 < t497.n; it497++) { Val g_1372 = t497.a[it497];
{ if (J.NN(out Val t498, J.Get(g_1372, N.gust, ref S[8667]))) { _ = J.CS(t498, g_1372, pl_1370, f_1371); }
} } }
return default(Val);
}
public static Val Guardians_88_fireAt(Val self, Val pos_1373, Val r_1374) { bool hit_1375 = false;
{ Arr t499 = J.It(J.Get(self, N.all, ref S[8668])); for (int it499 = 0; it499 < t499.n; it499++) { Val g_1376 = t499.a[it499];
{ if (J.T(J.M(g_1376, N.fireAt, ref S[8669], pos_1373, r_1374))) { _ = (hit_1375 = true);
}
} } }
return (Val)(hit_1375);
}
public static Val Guardians_88_waterAt(Val self, Val pos_1377, Val r_1378) { bool hit_1379 = false;
{ Arr t500 = J.It(J.Get(self, N.all, ref S[8670])); for (int it500 = 0; it500 < t500.n; it500++) { Val g_1380 = t500.a[it500];
{ if (J.T((J.NN(out Val t501, J.Get(g_1380, N.waterAt, ref S[8671])) ? J.CS(t501, g_1380, pos_1377, r_1378) : default(Val)))) { _ = (hit_1379 = true);
}
} } }
return (Val)(hit_1379);
}
public static Val Guardians_88_solidHit(Val self, Val pos_1381) { return J.M(J.Get(self, N.all, ref S[8672]), N.some, ref S[8673], J.F1((_476, g_1382) => (J.NN(out Val t502, J.Get(g_1382, N.solidHit, ref S[8674])) ? J.CS(t502, g_1382, pos_1381) : default(Val))));
}
public static Val Guardians_88_targets(Val self, Val consider_1383, Val wantFire_1384, Val wantWater_1385) { { Arr t503 = J.It(J.Get(self, N.all, ref S[8675])); for (int it503 = 0; it503 < t503.n; it503++) { Val g_1386 = t503.a[it503];
{ _ = J.M(g_1386, N.targets, ref S[8676], consider_1383, wantFire_1384, wantWater_1385);
} } }
return default(Val);
}
public static Val lvl_34(Val o_89, Val l_90) { _ = J.Set(J.Get(o_89, N.userData, ref S[8678]), N.level, ref S[8679], l_90);
return o_89;
}
public static Val crustMat_41() { Val m_278 = (Val)new Three.MeshLambertMaterial(J.O(L31, 3811882d, 16734736d, 0.6d));
_ = J.Set(m_278, N.onBeforeCompile, ref S[8688], J.F1((_480, sh_279) => { _ = J.Set(sh_279, N.vertexShader, ref S[8683], J.M(J.M(J.Get(sh_279, N.vertexShader, ref S[8680]), N.replace, ref S[8681], "#include <common>", "#include <common>\nvarying vec3 vCr;"), N.replace, ref S[8682], "#include <begin_vertex>", "#include <begin_vertex>\nvCr = position;"));
_ = J.Set(sh_279, N.fragmentShader, ref S[8687], J.M(J.M(J.Get(sh_279, N.fragmentShader, ref S[8684]), N.replace, ref S[8685], "#include <common>", "#include <common>\nvarying vec3 vCr; vec3 h3(vec3 p) { p = vec3(dot(p, vec3(127.1, 311.7, 74.7)), dot(p, vec3(269.5, 183.3, 246.1)), dot(p, vec3(113.5, 271.9, 124.6))); return fract(sin(p) * 43758.5453); }\nfloat seam(vec3 x) { vec3 n = floor(x), f = fract(x); float a = 8.0, b = 8.0; for (int k = -1; k <= 1; k++) for (int j = -1; j <= 1; j++) for (int i = -1; i <= 1; i++) { vec3 g = vec3(float(i), float(j), float(k)), r = g + h3(n + g) - f; float d = dot(r, r); if (d < a) { b = a; a = d; } else if (d < b) b = d; } return sqrt(b) - sqrt(a); }"), N.replace, ref S[8686], "#include <emissivemap_fragment>", "float se = seam(vCr * 1.15); totalEmissiveRadiance *= 0.12 + 2.6 * smoothstep(0.17, 0.02, se) + 0.5 * smoothstep(0.4, 0.1, se); diffuseColor.rgb *= 0.55 + 0.9 * smoothstep(0.05, 0.3, se);"));
return default(Val);
}));
_ = J.Set(m_278, N.customProgramCacheKey, ref S[8689], J.F0((_481) => (Val)("crust")));
return m_278;
}
}
}
