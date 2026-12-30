// Written by unity/tools/translate from src/guardians.js. Do not edit: change the browser game and run the tool again.
#pragma warning disable
using System;
using Unity.IL2CPP.CompilerServices;

namespace Wisp.Js {
[Il2CppSetOption(Option.NullChecks, false), Il2CppSetOption(Option.ArrayBoundsChecks, false)]
public static class M_guardians {
static readonly Site[] S = new Site[8648];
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
static Arr kept131;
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
Guardian_35.Method(N.shouldWake, J.F0(Guardian_35_shouldWake));
Guardian_35.Method(N.near, J.F0(Guardian_35_near));
Guardian_35.Method(N.wake, J.F0(Guardian_35_wake));
Guardian_35.Method(N.reset, J.F0(Guardian_35_reset));
Guardian_35.Method(N.clear, J.F0(Guardian_35_clear));
Guardian_35.Method(N.hurt, J.F2(Guardian_35_hurt));
Guardian_35.Method(N.clang, J.F1(Guardian_35_clang));
Guardian_35.Method(N.defeat, J.F0(Guardian_35_defeat));
Guardian_35.Method(N.shoot, J.F5(Guardian_35_shoot));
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
_ = J.Set(self, N.home, ref S[11], M_world.P_147(isle_94, 0d, 0d, 0d));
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
public static Val Guardian_35_shouldWake(Val self) { Val G_97 = J.Get(self, N.G, ref S[29]);
Val p_98 = J.Get(J.Get(G_97, N.player, ref S[30]), N.pos, ref S[31]);
if ((((((J.T(J.Get(self, N.dead, ref S[32])) || J.T(J.Get(G_97, N.cut, ref S[33]))) || !J.Eq(J.Get(G_97, N.level, ref S[34]), J.Get(self, N.isle, ref S[35]))) || !J.T(J.GetK(J.Get(G_97, N.state, ref S[36]), J.Get(self, N.heartKey, ref S[37])))) || J.T(J.Get(G_97, N.peace, ref S[38]))) || J.T(J.M(J.Get(G_97, N.ui, ref S[39]), N.dialogueActive, ref S[40])))) { return (Val)(false);
}
if (J.Eq(J.Get(self, N.since, ref S[41]), default(Val))) { _ = J.Set(self, N.since, ref S[43], J.Get(G_97, N.time, ref S[42]));
_ = J.M(G_97, N.hintOnce, ref S[44], ("guard-near-" + J.S(J.Get(self, N.id, ref S[45]))), "Something old sleeps near the heart of this isle. It will wake when you come close again.", 9d);
}
return (Val)((((J.N(J.Get(G_97, N.time, ref S[48])) - J.N(J.Get(self, N.since, ref S[49]))) > 20d) && (Lib.Hypot((J.Xn(p_98, ref S[56]) - J.Xn(J.Get(self, N.home, ref S[57]), ref S[58])), (J.Zn(p_98, ref S[59]) - J.Zn(J.Get(self, N.home, ref S[60]), ref S[61]))) < 13d)));
}
public static Val Guardian_35_near(Val self) { Val G_99 = J.Get(self, N.G, ref S[62]);
Val p_100 = J.Get(J.Get(G_99, N.player, ref S[63]), N.pos, ref S[64]);
return (Val)((((((((!J.T((J.NN(out Val t4, J.Get(G_99, N.cold, ref S[65])) ? J.M(t4, N.tells, ref S[66], J.Get(self, N.isle, ref S[67])) : default(Val))) && !J.T(J.Get(self, N.dead, ref S[68]))) && J.Eq(J.Get(self, N.state, ref S[69]), (Val)("sleep"))) && J.Eq(J.Get(G_99, N.level, ref S[70]), J.Get(self, N.isle, ref S[71]))) && !J.T(J.GetK(J.Get(G_99, N.state, ref S[72]), J.Get(self, N.heartKey, ref S[73])))) && !J.T((J.NN(out Val t5, J.GetK(J.Get(G_99, N.heartOf, ref S[74]), J.Get(self, N.isle, ref S[75]))) ? J.Get(t5, N.ready, ref S[76]) : default(Val)))) && (Lib.Hypot((J.Xn(p_100, ref S[83]) - J.Xn(J.Get(self, N.home, ref S[84]), ref S[85])), (J.Zn(p_100, ref S[86]) - J.Zn(J.Get(self, N.home, ref S[87]), ref S[88]))) < 9d)) && (Math.Abs((J.Yn(p_100, ref S[92]) - J.Yn(J.Get(self, N.home, ref S[93]), ref S[94]))) < 8d)));
}
public static Val Guardian_35_wake(Val self) { Val G_101 = J.Get(self, N.G, ref S[95]);
_ = J.Set(self, N.state, ref S[96], "fight");
_ = J.Set(self, N.hp, ref S[98], J.Get(self, N.maxHp, ref S[97]));
_ = J.Set(self, N.took, ref S[99], 0d);
_ = J.M(J.Get(G_101, N.ui, ref S[100]), N.banner, ref S[101], "a guardian stirs", J.Get(self, N.name, ref S[102]), J.Get(self, N.intro, ref S[103]));
_ = J.M(J.Get(G_101, N.ui, ref S[104]), N.objective, ref S[105], string.Concat("Defeat ", J.S(J.Get(self, N.name, ref S[106]))), 10d);
_ = M_audio.sfx_20((Val)("thunder"), default(Val));
_ = J.M(G_101, N.shake, ref S[107], 0.6d);
_ = M_input.rumble_8(1d, 0.8d, 500d);
return default(Val);
}
public static Val Guardian_35_reset(Val self) { _ = J.Set(self, N.state, ref S[108], "sleep");
_ = J.Set(self, N.hp, ref S[110], J.Get(self, N.maxHp, ref S[109]));
_ = J.M(self, N.clear, ref S[111]);
_ = J.M(self, N.sleepPose, ref S[112]);
return default(Val);
}
public static Val Guardian_35_clear(Val self) { { Arr t6 = J.It(J.Get(self, N.orbs, ref S[113])); for (int it6 = 0; it6 < t6.n; it6++) { Val o_102 = t6.a[it6];
{ _ = J.M(J.Get(J.Get(self, N.G, ref S[114]), N.scene, ref S[115]), N.remove, ref S[116], J.Get(o_102, N.mesh, ref S[117]));
} } }
{ Arr t7 = J.It(J.Get(self, N.rings, ref S[118])); for (int it7 = 0; it7 < t7.n; it7++) { Val r_103 = t7.a[it7];
{ _ = J.M(J.Get(J.Get(self, N.G, ref S[119]), N.scene, ref S[120]), N.remove, ref S[121], J.Get(r_103, N.mesh, ref S[122]));
} } }
_ = J.Set(self, N.orbs, ref S[123], J.A());
_ = J.Set(self, N.rings, ref S[124], J.A());
return default(Val);
}
public static Val Guardian_35_hurt(Val self, Val n_104, Val at_105) { Val G_106 = J.Get(self, N.G, ref S[125]);
if (J.Ge(J.Get(self, N.took, ref S[128]), J.Get(self, N.cap, ref S[129]))) { _ = J.M(self, N.clang, ref S[130], at_105);
return default(Val);
}
double d_107 = Lib.Min(J.N(n_104), (J.N(J.Get(self, N.cap, ref S[131])) - J.N(J.Get(self, N.took, ref S[132]))));
_ = J.Set(self, N.hp, ref S[134], (J.Gn(self, N.hp, ref S[133]) - d_107));
_ = J.Set(self, N.took, ref S[136], J.Add(J.Get(self, N.took, ref S[135]), (Val)(d_107)));
_ = J.Set(self, N.hitT, ref S[137], 0.2d);
_ = M_audio.sfx_20((Val)("hit"), default(Val));
_ = J.M(G_106, N.shake, ref S[138], 0.25d);
_ = M_fx.burst_22(at_105, J.O(L0, 20d, 16765562d, 7d, 0.6d, 0.5d));
if ((J.Gn(self, N.hp, ref S[140]) <= 0d)) { _ = J.M(self, N.defeat, ref S[141]);
} else if (J.Ge(J.Get(self, N.took, ref S[144]), J.Get(self, N.cap, ref S[145]))) { _ = J.M(self, N.close, ref S[146]);
}

return default(Val);
}
public static Val Guardian_35_clang(Val self, Val at_108) { _ = J.Set(self, N.hitT, ref S[147], 0.1d);
_ = M_audio.sfx_20((Val)("clang"), default(Val));
_ = M_fx.burst_22(at_108, J.O(L0, 8d, 14673663d, 5d, 0.3d, 0.35d));
_ = J.M(J.Get(self, N.G, ref S[148]), N.hintOnce, ref S[149], ("guard-" + J.S(J.Get(self, N.id, ref S[150]))), J.Get(self, N.hint, ref S[151]), 9d);
return default(Val);
}
public static Val Guardian_35_defeat(Val self) { Val G_109 = J.Get(self, N.G, ref S[152]);
Val s_110 = J.Get(G_109, N.state, ref S[153]);
_ = J.SetK(J.Get(s_110, N.guard, ref S[156]), J.Get(self, N.id, ref S[155]), 1d);
_ = J.Set(self, N.state, ref S[157], "sleep");
_ = J.M(self, N.clear, ref S[158]);
_ = J.Set(J.Get(self, N.obj, ref S[160]), N.visible, ref S[161], false);
_ = J.Set(s_110, N.maxHp, ref S[163], (J.Gn(s_110, N.maxHp, ref S[162]) + 1d));
_ = J.Set(J.Get(G_109, N.player, ref S[166]), N.maxHp, ref S[167], J.Get(s_110, N.maxHp, ref S[165]));
_ = J.Set(J.Get(G_109, N.player, ref S[170]), N.hp, ref S[171], J.Get(s_110, N.maxHp, ref S[169]));
_ = J.M(G_109, N.addMotes, ref S[172], 60d);
_ = M_audio.sfx_20((Val)("heart"), default(Val));
_ = M_audio.sfx_20((Val)("chime"), default(Val));
_ = M_input.rumble_8(1d, 1d, 700d);
_ = J.M(G_109, N.shake, ref S[173], 0.7d);
_ = M_fx.burst_22(J.M(J.M(J.Get(self, N.pos, ref S[174]), N.clone, ref S[175]), N.setY, ref S[176], (J.Yn(J.Get(self, N.pos, ref S[177]), ref S[178]) + 3d)), J.O(L1, 160d, 16771232d, 12d, 1.8d, 0.7d, 5d));
_ = J.M(J.Get(G_109, N.ui, ref S[179]), N.banner, ref S[180], "guardian defeated", J.Get(self, N.name, ref S[181]), "One more heart, and 60 motes");
Val h_111 = J.GetK(J.Get(G_109, N.heartOf, ref S[182]), J.Get(self, N.isle, ref S[183]));
if ((J.T(h_111) && !J.T(J.GetK(s_110, J.Get(self, N.heartKey, ref S[184]))))) { _ = J.M(h_111, N.setProgress, ref S[185], 3d);
_ = J.M(J.Get(G_109, N.ui, ref S[186]), N.objective, ref S[187], "Its shadow is off the heartstone. Wake it", 14d);
} else { _ = J.M(J.Get(G_109, N.ui, ref S[188]), N.objective, ref S[189], string.Concat(J.S(J.Get(self, N.name, ref S[190])), " rests. ", J.S(J.M(J.Get(G_109, N.guardians, ref S[191]), N.left, ref S[192]))), 12d);
}
if (J.NN(out Val t12, J.Get(G_109, N.charms, ref S[193]))) { _ = J.M(t12, N.found, ref S[194], J.Get(self, N.id, ref S[195])); }
_ = J.M(G_109, N.save, ref S[196]);
return default(Val);
}
public static Val Guardian_35_shoot(Val self, Val from_112, Val to_113, Val speed_114, Val color_115, Val p13_4) { Val arc_116 = J.Def(p13_4) ? p13_4 : (Val)(0d);
Val G_117 = J.Get(self, N.G, ref S[197]);
Val m_118 = (Val)new Three.Mesh(orbGeo_32, (Val)new Three.MeshBasicMaterial(J.O(L2, color_115)));
_ = J.M(m_118, N.add, ref S[198], M_fx.glowSprite_24(color_115, 2.6d, 0.7d));
_ = J.M(J.Get(G_117, N.scene, ref S[199]), N.add, ref S[200], m_118);
Val vel_119 = J.M(J.M(to_113, N.clone, ref S[201]), N.sub, ref S[202], from_112);
double d_120 = J.N(J.M(vel_119, N.length, ref S[203]));
_ = J.M(J.M(vel_119, N.normalize, ref S[204]), N.multiplyScalar, ref S[205], speed_114);
if (J.T(arc_116)) { _ = J.Set(vel_119, N.y, ref S[207], (J.Yn(vel_119, ref S[206]) + ((J.N(arc_116) * d_120) / J.N(speed_114))));
}
_ = J.M(J.Get(self, N.orbs, ref S[208]), N.push, ref S[209], J.O(L3, m_118, J.M(from_112, N.clone, ref S[210]), vel_119, 4d, color_115, (J.T(arc_116) ? (2d * J.N(arc_116)) : 0d)));
_ = M_audio.sfx_20((Val)("tide"), default(Val));
return default(Val);
}
public static Val Guardian_35_ringOut(Val self, Val at_121, Val color_122, Val speed_123) { Val m_124 = (Val)new Three.Mesh(ringGeo_33, (Val)new Three.MeshBasicMaterial(J.O(L2, color_122)));
_ = J.Set(J.Get(m_124, N.rotation, ref S[212]), N.x, ref S[213], (Math.PI / 2d));
_ = J.M(J.Get(m_124, N.position, ref S[214]), N.set, ref S[215], J.X(at_121, ref S[216]), (J.Yn(at_121, ref S[217]) + 0.35d), J.Z(at_121, ref S[218]));
_ = J.M(J.Get(J.Get(self, N.G, ref S[219]), N.scene, ref S[220]), N.add, ref S[221], m_124);
_ = J.M(J.Get(self, N.rings, ref S[222]), N.push, ref S[223], J.O(L4, m_124, 1.5d, false, J.M(at_121, N.clone, ref S[224]), speed_123));
_ = M_audio.sfx_20((Val)("terra"), default(Val));
_ = J.M(J.Get(self, N.G, ref S[225]), N.shake, ref S[226], 0.3d);
return default(Val);
}
public static Val Guardian_35_updateShots(Val self, Val dt_125) { Val G_126 = J.Get(self, N.G, ref S[227]);
Val pl_127 = J.Get(G_126, N.player, ref S[228]);
{ double i_128 = (J.Len(J.Get(self, N.orbs, ref S[229])) - 1d);
for (; (i_128 >= 0d); i_128--) { { Val o_129 = default(Val);
o_129 = J.At(J.Get(self, N.orbs, ref S[230]), i_128);
_ = J.Set(o_129, N.life, ref S[232], (J.Gn(o_129, N.life, ref S[231]) - J.N(dt_125)));
_ = J.Set(J.Tmp(out Val t14, J.Get(o_129, N.vel, ref S[233])), N.y, ref S[236], (J.Yn(t14, ref S[234]) - (J.N(J.Get(o_129, N.g, ref S[235])) * J.N(dt_125))));
_ = J.M(J.Get(o_129, N.pos, ref S[237]), N.addScaledVector, ref S[238], J.Get(o_129, N.vel, ref S[239]), dt_125);
_ = J.M(J.Get(J.Get(o_129, N.mesh, ref S[240]), N.position, ref S[241]), N.copy, ref S[242], J.Get(o_129, N.pos, ref S[243]));
if ((Lib.Random() < (J.N(dt_125) * 30d))) { _ = M_fx.spawn_19(J.Get(o_129, N.pos, ref S[244]), J.O(L5, 0d, 0.5d, 0d), J.O(L6, J.Get(o_129, N.color, ref S[245]), 0.4d, 0.4d));
}
bool hitP_130 = (J.N(J.M(J.Get(o_129, N.pos, ref S[255]), N.distanceTo, ref S[256], J.M(v3_30, N.set, ref S[257], J.X(J.Get(pl_127, N.pos, ref S[258]), ref S[259]), (J.Yn(J.Get(pl_127, N.pos, ref S[260]), ref S[261]) + 1d), J.Z(J.Get(pl_127, N.pos, ref S[262]), ref S[263])))) < 1.3d);
if (hitP_130) { _ = J.M(pl_127, N.hurt, ref S[264], J.Get(o_129, N.pos, ref S[265]), G_126);
}
Val blocked_131 = J.M(J.Get(G_126, N.platforms, ref S[266]), N.some, ref S[267], J.F1((_16, c_132) => (J.T(out Val t15, (J.T(out Val t16, (J.T(out Val t17, (J.T(out Val t18, J.Get(c_132, N.solid, ref S[268])) ? (Val)(!J.Eq(J.Get(c_132, N.@base, ref S[269]), default(Val))) : t18)) ? (Val)((J.Yn(J.Get(o_129, N.pos, ref S[273]), ref S[274]) < J.N(J.Add(J.Get(c_132, N.top, ref S[275]), (Val)(0.3d))))) : t17)) ? (Val)((J.Yn(J.Get(o_129, N.pos, ref S[279]), ref S[280]) > (J.N(J.Get(c_132, N.@base, ref S[281])) - 0.5d))) : t16)) ? (Val)(((Math.Pow((J.Xn(J.Get(o_129, N.pos, ref S[289]), ref S[290]) - J.Xn(c_132, ref S[291])), 2d) + Math.Pow((J.Zn(J.Get(o_129, N.pos, ref S[292]), ref S[293]) - J.Zn(c_132, ref S[294])), 2d)) < Math.Pow((J.Gn(c_132, N.r, ref S[295]) + 0.3d), 2d))) : t15)));
if ((((hitP_130 || J.T(blocked_131)) || (J.Gn(o_129, N.life, ref S[297]) <= 0d)) || (J.Yn(J.Get(o_129, N.pos, ref S[306]), ref S[307]) < (M_world.groundAt_144(J.Xn(J.Get(o_129, N.pos, ref S[308]), ref S[309]), J.Zn(J.Get(o_129, N.pos, ref S[310]), ref S[311]), (J.Yn(J.Get(o_129, N.pos, ref S[312]), ref S[313]) + 2d)) + 0.2d)))) { _ = M_fx.burst_22(J.Get(o_129, N.pos, ref S[314]), J.O(L0, 14d, J.Get(o_129, N.color, ref S[315]), 5d, 0.5d, 0.45d));
_ = J.M(J.Get(G_126, N.scene, ref S[316]), N.remove, ref S[317], J.Get(o_129, N.mesh, ref S[318]));
_ = J.M(J.Get(self, N.orbs, ref S[319]), N.splice, ref S[320], i_128, 1d);
}
} } }
{ double i_133 = (J.Len(J.Get(self, N.rings, ref S[321])) - 1d);
for (; (i_133 >= 0d); i_133--) { { Val r_134 = J.At(J.Get(self, N.rings, ref S[322]), i_133);
double pd_135 = Lib.Hypot((J.Xn(J.Get(pl_127, N.pos, ref S[323]), ref S[324]) - J.Xn(J.Get(r_134, N.at, ref S[325]), ref S[326])), (J.Zn(J.Get(pl_127, N.pos, ref S[327]), ref S[328]) - J.Zn(J.Get(r_134, N.at, ref S[329]), ref S[330])));
_ = J.Set(r_134, N.r, ref S[333], (J.Gn(r_134, N.r, ref S[331]) + (J.Gn(r_134, N.speed, ref S[332]) * J.N(dt_125))));
_ = J.M(J.Get(J.Get(r_134, N.mesh, ref S[334]), N.scale, ref S[335]), N.set, ref S[336], J.Get(r_134, N.r, ref S[337]), J.Get(r_134, N.r, ref S[338]), 6d);
if ((((!J.T(J.Get(r_134, N.hit, ref S[339])) && (Math.Abs((pd_135 - J.Gn(r_134, N.r, ref S[341]))) < 0.8d)) && (J.Yn(J.Get(pl_127, N.pos, ref S[346]), ref S[347]) < (J.Yn(J.Get(r_134, N.at, ref S[348]), ref S[349]) + 1.1d))) && (Math.Abs((J.Yn(J.Get(pl_127, N.pos, ref S[354]), ref S[355]) - J.Yn(J.Get(r_134, N.at, ref S[356]), ref S[357]))) < 3d))) { _ = J.Set(r_134, N.hit, ref S[358], true);
_ = J.M(pl_127, N.hurt, ref S[359], J.Get(r_134, N.at, ref S[360]), G_126);
}
if ((J.Gn(r_134, N.r, ref S[362]) > 22d)) { _ = J.M(J.Get(G_126, N.scene, ref S[363]), N.remove, ref S[364], J.Get(r_134, N.mesh, ref S[365]));
_ = J.M(J.Get(self, N.rings, ref S[366]), N.splice, ref S[367], i_133, 1d);
}
} } }
return default(Val);
}
public static Val Guardian_35_touch(Val self, Val R_136, Val top_137) { Val G_138 = J.Get(self, N.G, ref S[368]);
Val pl_139 = J.Get(G_138, N.player, ref S[369]);
double dx_140 = (J.Xn(J.Get(pl_139, N.pos, ref S[370]), ref S[371]) - J.Xn(J.Get(self, N.pos, ref S[372]), ref S[373]));
double dz_141 = (J.Zn(J.Get(pl_139, N.pos, ref S[374]), ref S[375]) - J.Zn(J.Get(self, N.pos, ref S[376]), ref S[377]));
double d_142 = (J.T(out double t19, Lib.Hypot(dx_140, dz_141)) ? t19 : 1d);
if ((((d_142 < J.N(R_136)) && (J.Yn(J.Get(pl_139, N.pos, ref S[382]), ref S[383]) < J.N(J.Add(J.Y(J.Get(self, N.pos, ref S[384]), ref S[385]), top_137)))) && (J.Yn(J.Get(pl_139, N.pos, ref S[390]), ref S[391]) > (J.Yn(J.Get(self, N.pos, ref S[392]), ref S[393]) - 1d)))) { _ = J.Set(J.Get(pl_139, N.pos, ref S[397]), N.x, ref S[398], (J.Xn(J.Get(self, N.pos, ref S[395]), ref S[396]) + ((dx_140 / d_142) * J.N(R_136))));
_ = J.Set(J.Get(pl_139, N.pos, ref S[402]), N.z, ref S[403], (J.Zn(J.Get(self, N.pos, ref S[400]), ref S[401]) + ((dz_141 / d_142) * J.N(R_136))));
_ = J.M(pl_139, N.hurt, ref S[404], J.Get(self, N.pos, ref S[405]), G_138);
}
return default(Val);
}
public static Val Guardian_35_tick(Val self, Val dt_143) { Val G_144 = J.Get(self, N.G, ref S[406]);
if (J.T(J.Get(self, N.dead, ref S[407]))) { _ = J.Set(J.Get(self, N.obj, ref S[409]), N.visible, ref S[410], false);
return (Val)(false);
}
_ = J.Set(self, N.t, ref S[412], J.Add(J.Get(self, N.t, ref S[411]), dt_143));
_ = J.Set(self, N.hitT, ref S[414], (J.Gn(self, N.hitT, ref S[413]) - J.N(dt_143)));
if (J.Eq(J.Get(self, N.state, ref S[415]), (Val)("sleep"))) { if (J.T(J.M(self, N.shouldWake, ref S[416]))) { _ = J.M(self, N.wake, ref S[417]);
} else { _ = J.M(self, N.sleepPose, ref S[418], dt_143);
return (Val)(false);
}
}
Val p_145 = J.Get(J.Get(G_144, N.player, ref S[419]), N.pos, ref S[420]);
if (((!J.Eq(J.Get(G_144, N.level, ref S[421]), J.Get(self, N.isle, ref S[422])) || (Lib.Hypot((J.Xn(p_145, ref S[429]) - J.Xn(J.Get(self, N.home, ref S[430]), ref S[431])), (J.Zn(p_145, ref S[432]) - J.Zn(J.Get(self, N.home, ref S[433]), ref S[434]))) > 48d)) || (J.Gn(J.Get(G_144, N.player, ref S[437]), N.hp, ref S[438]) <= 0d))) { _ = J.M(self, N.reset, ref S[439]);
return (Val)(false);
}
_ = J.M(self, N.updateShots, ref S[440], dt_143);
return (Val)(true);
}
public static Val Guardian_35_sleepPose(Val self) { return default(Val);
}
public static Val Sentinel_36_ctor(Val self, Val G_146) { Val g_148 = default(Val);
_ = Guardian_35_ctor(self, G_146, "clock", "the Brass Sentinel", "clock", 8d, 4d);
_ = J.Set(self, N.heartKey, ref S[441], "heart11");
_ = J.Set(self, N.intro, ref S[442], "Its mainspring is on its back");
_ = J.Set(self, N.hint, ref S[443], "Its front is armoured. Get behind it and gust the big gear on its back.");
_ = J.Set(self, N.yaw, ref S[444], Math.PI);
_ = J.Set(self, N.stall, ref S[445], 0d);
_ = J.Set(self, N.wind, ref S[446], 0d);
_ = J.Set(self, N.shotT, ref S[447], 3d);
_ = J.Set(self, N.stompT, ref S[448], 2d);
_ = J.Set(self, N.walk, ref S[449], 0d);
_ = J.Set(self, N.home, ref S[450], M_world.P_147((Val)("clock"), 0d, 9d, 0d));
_ = J.M(J.Get(self, N.pos, ref S[451]), N.copy, ref S[452], J.Get(self, N.home, ref S[453]));
Val brass_147 = M_shaders.patchLit_16((Val)new Three.MeshLambertMaterial(J.O(L7, 13146696d, 2759174d, true)));
g_148 = J.Get(self, N.obj, ref S[454]);
Val add_149(Val geo_151, Val mat_152, double x_153, double y_154, double z_155, Val p21_5) { Val par_156 = J.Def(p21_5) ? p21_5 : g_148;
Val m_157 = (Val)new Three.Mesh(geo_151, mat_152);
_ = J.M(J.Get(m_157, N.position, ref S[455]), N.set, ref S[456], x_153, y_154, z_155);
_ = J.Set(m_157, N.castShadow, ref S[457], true);
_ = J.M(par_156, N.add, ref S[458], m_157);
return m_157;
}
{ Val q_158 = J.M(M_beasts.BEASTS_24, N.sentinel, ref S[459], g_148);
_ = J.Set(self, N.legs, ref S[461], J.Get(q_158, N.legs, ref S[460]));
_ = J.Set(self, N.torso, ref S[463], J.Get(q_158, N.torso, ref S[462]));
_ = J.Set(self, N.eye, ref S[465], J.Get(q_158, N.eye, ref S[464]));
_ = J.Set(self, N.door, ref S[467], J.Get(q_158, N.door, ref S[466]));
}
_ = J.Set(self, N.core, ref S[468], add_149((Val)new Three.IcosahedronGeometry(0.6d, 1d), (Val)new Three.MeshBasicMaterial(J.O(L2, 16765562d)), 0d, 4.4d, 0.95d, default(Val)));
_ = J.Set(J.Get(self, N.core, ref S[470]), N.visible, ref S[471], false);
_ = J.Set(self, N.gear, ref S[472], (Val)new Three.Group());
_ = J.M(J.Get(J.Get(self, N.gear, ref S[473]), N.position, ref S[474]), N.set, ref S[475], 0d, 4.6d, (-1.35d));
_ = J.M(g_148, N.add, ref S[476], J.Get(self, N.gear, ref S[477]));
Val rim_150 = add_149((Val)new Three.CylinderGeometry(1.4d, 1.4d, 0.3d, 20d), brass_147, 0d, 0d, 0d, J.Get(self, N.gear, ref S[478]));
_ = J.Set(J.Get(rim_150, N.rotation, ref S[480]), N.x, ref S[481], (Math.PI / 2d));
{ double k_159 = 0d;
for (; (k_159 < 10d); k_159++) { { double a_160 = (((k_159 / 10d) * Math.PI) * 2d);
Val tth_161 = add_149((Val)new Three.BoxGeometry(0.4d, 0.4d, 0.3d), brass_147, (Lib.Cos(a_160) * 1.55d), (Lib.Sin(a_160) * 1.55d), 0d, J.Get(self, N.gear, ref S[482]));
_ = J.Set(J.Get(tth_161, N.rotation, ref S[484]), N.z, ref S[485], a_160);
} } }
_ = J.Set(self, N.gearGlow, ref S[486], M_fx.glowSprite_24((Val)(16767120d), 4d, 0.35d));
_ = J.M(J.Get(J.Get(self, N.gearGlow, ref S[487]), N.position, ref S[488]), N.copy, ref S[489], J.Get(J.Get(self, N.gear, ref S[490]), N.position, ref S[491]));
_ = J.M(g_148, N.add, ref S[492], J.Get(self, N.gearGlow, ref S[493]));
_ = J.M(self, N.sleepPose, ref S[494]);
return default(Val);
}
public static Val Sentinel_36_sleepPose(Val self) { _ = J.M(J.Get(self, N.pos, ref S[495]), N.copy, ref S[496], J.Get(self, N.home, ref S[497]));
_ = J.Set(self, N.yaw, ref S[498], Math.PI);
_ = J.Set(self, N.stall, ref S[499], 0d);
_ = J.Set(self, N.wind, ref S[500], 0d);
_ = J.M(J.Get(J.Get(self, N.obj, ref S[501]), N.position, ref S[502]), N.copy, ref S[503], J.Get(self, N.pos, ref S[504]));
_ = J.Set(J.Get(J.Get(self, N.obj, ref S[508]), N.rotation, ref S[509]), N.y, ref S[510], J.Get(self, N.yaw, ref S[507]));
_ = J.Set(J.Get(self, N.obj, ref S[513]), N.visible, ref S[514], !J.T(J.Get(self, N.dead, ref S[512])));
_ = J.Set(J.Get(self, N.core, ref S[516]), N.visible, ref S[517], false);
_ = J.Set(J.Get(self, N.door, ref S[519]), N.visible, ref S[520], true);
return default(Val);
}
public static Val Sentinel_36_get_open(Val self) { return (Val)(((J.N(J.Get(self, N.stall, ref S[522])) > 0d) && (J.N(J.Get(self, N.wind, ref S[524])) <= 0d)));
}
public static Val Sentinel_36_close(Val self) { _ = J.Set(self, N.stall, ref S[526], Lib.Min(J.N(J.Get(self, N.stall, ref S[525])), 0.3d));
return default(Val);
}
public static Val Sentinel_36_hitSphere(Val self) { return J.M(v3b_31, N.set, ref S[527], (J.Xn(J.Get(self, N.pos, ref S[528]), ref S[529]) + (Lib.Sin(J.Gn(self, N.yaw, ref S[530])) * 0.6d)), (J.Yn(J.Get(self, N.pos, ref S[531]), ref S[532]) + 4.4d), (J.Zn(J.Get(self, N.pos, ref S[533]), ref S[534]) + (Lib.Cos(J.Gn(self, N.yaw, ref S[535])) * 0.6d)));
}
public static Val Sentinel_36_update(Val self, Val dt_162) { if (!J.T(J.M(self, N.tick, ref S[536], dt_162))) { return default(Val);
}
Val G_163 = J.Get(self, N.G, ref S[537]);
Val pl_164 = J.Get(G_163, N.player, ref S[538]);
Val p_165 = J.Get(self, N.pos, ref S[539]);
double dx_166 = (J.Xn(J.Get(pl_164, N.pos, ref S[540]), ref S[541]) - J.Xn(p_165, ref S[542]));
double dz_167 = (J.Zn(J.Get(pl_164, N.pos, ref S[543]), ref S[544]) - J.Zn(p_165, ref S[545]));
double d_168 = Lib.Hypot(dx_166, dz_167);
if ((J.N(J.Get(self, N.wind, ref S[547])) > 0d)) { _ = J.Set(self, N.wind, ref S[549], (J.N(J.Get(self, N.wind, ref S[548])) - J.N(dt_162)));
_ = J.Set(J.Tmp(out Val t31, J.Get(J.Get(self, N.gear, ref S[550]), N.rotation, ref S[551])), N.z, ref S[553], (J.Zn(t31, ref S[552]) + (J.N(dt_162) * 30d)));
if ((J.N(J.Get(self, N.wind, ref S[555])) <= 0d)) { _ = J.Set(self, N.stall, ref S[556], 6d);
_ = J.Set(self, N.took, ref S[557], 0d);
_ = M_audio.sfx_20((Val)("clang"), default(Val));
_ = J.M(J.Get(G_163, N.ui, ref S[558]), N.banner, ref S[559], "it stalls", "Now!", "Its chest is open");
}
} else if ((J.N(J.Get(self, N.stall, ref S[561])) > 0d)) { _ = J.Set(self, N.stall, ref S[563], (J.N(J.Get(self, N.stall, ref S[562])) - J.N(dt_162)));
if ((J.N(J.Get(self, N.stall, ref S[565])) <= 0d)) { _ = J.M(self, N.ringOut, ref S[566], p_165, 16760944d, 9d);
_ = J.Set(self, N.shotT, ref S[567], 1.5d);
}
} else { double want_169 = Lib.Atan2(dx_166, dz_167);
double da_170 = (want_169 - J.Gn(self, N.yaw, ref S[568]));
_ = (da_170 = Lib.Atan2(Lib.Sin(da_170), Lib.Cos(da_170)));
_ = J.Set(self, N.yaw, ref S[570], (J.Gn(self, N.yaw, ref S[569]) + (Lib.Sign(da_170) * Lib.Min(Math.Abs(da_170), (1.1d * J.N(dt_162))))));
if ((d_168 > 4.5d)) { double sp_172 = (2.2d * J.N(dt_162));
_ = J.Set(p_165, N.x, ref S[573], (J.Xn(p_165, ref S[571]) + (Lib.Sin(J.Gn(self, N.yaw, ref S[572])) * sp_172)));
_ = J.Set(p_165, N.z, ref S[576], (J.Zn(p_165, ref S[574]) + (Lib.Cos(J.Gn(self, N.yaw, ref S[575])) * sp_172)));
_ = J.Set(self, N.walk, ref S[578], J.Add(J.Get(self, N.walk, ref S[577]), (Val)((J.N(dt_162) * 4d))));
}
double hp_171 = Lib.Hypot((J.Xn(p_165, ref S[579]) - J.Xn(J.Get(self, N.home, ref S[580]), ref S[581])), (J.Zn(p_165, ref S[582]) - J.Zn(J.Get(self, N.home, ref S[583]), ref S[584])));
if ((hp_171 > 18d)) { _ = J.Set(p_165, N.x, ref S[590], (J.Xn(J.Get(self, N.home, ref S[585]), ref S[586]) + (((J.Xn(p_165, ref S[587]) - J.Xn(J.Get(self, N.home, ref S[588]), ref S[589])) * 18d) / hp_171)));
_ = J.Set(p_165, N.z, ref S[596], (J.Zn(J.Get(self, N.home, ref S[591]), ref S[592]) + (((J.Zn(p_165, ref S[593]) - J.Zn(J.Get(self, N.home, ref S[594]), ref S[595])) * 18d) / hp_171)));
}
_ = J.Set(p_165, N.y, ref S[600], M_world.groundAt_144(J.Xn(p_165, ref S[597]), J.Zn(p_165, ref S[598]), (J.Yn(p_165, ref S[599]) + 3d)));
if (((J.Set(self, N.stompT, ref S[604], (J.Gn(self, N.stompT, ref S[603]) - J.N(dt_162))) <= 0d) && (d_168 < 7d))) { _ = J.Set(self, N.stompT, ref S[605], 3.2d);
_ = J.M(self, N.ringOut, ref S[606], p_165, 16760944d, 9d);
}
if (((J.Set(self, N.shotT, ref S[610], (J.Gn(self, N.shotT, ref S[609]) - J.N(dt_162))) <= 0d) && (d_168 > 6d))) { _ = J.Set(self, N.shotT, ref S[611], 2.6d);
Val from_173 = J.M(J.M(J.M(self, N.hitSphere, ref S[612]), N.clone, ref S[613]), N.setY, ref S[614], (J.Yn(p_165, ref S[615]) + 6.4d));
_ = J.M(self, N.shoot, ref S[616], from_173, J.M(v3_30, N.set, ref S[617], (J.Xn(J.Get(pl_164, N.pos, ref S[618]), ref S[619]) + (J.Xn(J.Get(pl_164, N.vel, ref S[620]), ref S[621]) * 0.4d)), (J.Yn(J.Get(pl_164, N.pos, ref S[622]), ref S[623]) + 1d), (J.Zn(J.Get(pl_164, N.pos, ref S[624]), ref S[625]) + (J.Zn(J.Get(pl_164, N.vel, ref S[626]), ref S[627]) * 0.4d))), 13d, 16760944d);
}
}

_ = J.M(J.Get(self, N.legs, ref S[628]), N.forEach, ref S[629], J.F2((_27, l_174, i_175) => { _ = J.Set(J.Get(l_174, N.rotation, ref S[636]), N.x, ref S[637], ((Lib.Sin(J.N(J.Add(J.Get(self, N.walk, ref S[631]), (Val)((J.N(i_175) * Math.PI))))) * 0.4d) * (((J.N(J.Get(self, N.stall, ref S[633])) > 0d) || (J.N(J.Get(self, N.wind, ref S[635])) > 0d)) ? 0d : 1d)));
return default(Val);
}));
_ = J.Set(J.Get(self, N.core, ref S[640]), N.visible, ref S[641], J.Get(self, N.open, ref S[639]));
_ = J.Set(J.Get(self, N.door, ref S[644]), N.visible, ref S[645], !J.T(J.Get(self, N.open, ref S[643])));
_ = J.Set(J.Tmp(out Val t35, J.Get(J.Get(self, N.core, ref S[646]), N.rotation, ref S[647])), N.y, ref S[649], (J.Yn(t35, ref S[648]) + (J.N(dt_162) * 3d)));
_ = J.Set(J.Get(J.Get(self, N.gearGlow, ref S[654]), N.material, ref S[655]), N.opacity, ref S[656], (J.T(J.Get(self, N.open, ref S[652])) ? 0d : (0.25d + (0.15d * Lib.Sin((J.N(J.Get(self, N.t, ref S[653])) * 4d))))));
_ = J.M(J.Get(J.Get(J.Get(self, N.torso, ref S[657]), N.material, ref S[658]), N.emissive, ref S[659]), N.setHex, ref S[660], ((J.Gn(self, N.hitT, ref S[662]) > 0d) ? 9071136d : 2759174d));
_ = J.M(J.Get(J.Get(self, N.obj, ref S[663]), N.position, ref S[664]), N.copy, ref S[665], p_165);
_ = J.Set(J.Get(J.Get(self, N.obj, ref S[669]), N.rotation, ref S[670]), N.y, ref S[671], J.Get(self, N.yaw, ref S[668]));
_ = J.Set(J.Get(J.Get(self, N.obj, ref S[677]), N.rotation, ref S[678]), N.z, ref S[679], ((J.N(J.Get(self, N.wind, ref S[675])) > 0d) ? (Lib.Sin((J.N(J.Get(self, N.t, ref S[676])) * 40d)) * 0.04d) : 0d));
_ = J.M(self, N.touch, ref S[680], 2d, 7d);
return default(Val);
}
public static Val Sentinel_36_gust(Val self, Val pl_176, Val f_177) { if (((!J.T(J.Get(self, N.awake, ref S[681])) || (J.N(J.Get(self, N.wind, ref S[683])) > 0d)) || (J.N(J.Get(self, N.stall, ref S[685])) > 0d))) { return default(Val);
}
Val p_178 = J.Get(self, N.pos, ref S[686]);
double dx_179 = (J.Xn(J.Get(pl_176, N.pos, ref S[687]), ref S[688]) - J.Xn(p_178, ref S[689]));
double dz_180 = (J.Zn(J.Get(pl_176, N.pos, ref S[690]), ref S[691]) - J.Zn(p_178, ref S[692]));
double d_181 = (J.T(out double t39, Lib.Hypot(dx_179, dz_180)) ? t39 : 1d);
if (((d_181 > 13d) || (((((-dx_179) * J.Xn(f_177, ref S[695])) - (dz_180 * J.Zn(f_177, ref S[696]))) / d_181) < 0.4d))) { return default(Val);
}
bool behind_182 = ((((dx_179 * Lib.Sin(J.Gn(self, N.yaw, ref S[699]))) + (dz_180 * Lib.Cos(J.Gn(self, N.yaw, ref S[700])))) / d_181) < (-0.25d));
if (behind_182) { _ = J.Set(self, N.wind, ref S[701], 1.6d);
_ = M_audio.sfx_20((Val)("windmill"), default(Val));
_ = M_fx.burst_22(J.M(J.Get(self, N.gear, ref S[702]), N.getWorldPosition, ref S[703], v3_30), J.O(L0, 30d, 16767120d, 6d, 0.6d, 0.45d));
} else { _ = J.M(self, N.clang, ref S[704], J.M(self, N.hitSphere, ref S[705]));
}
return default(Val);
}
public static Val Sentinel_36_fireAt(Val self, Val pos_183) { if (!J.T(J.Get(self, N.awake, ref S[706]))) { return (Val)(false);
}
if ((J.N(J.M(pos_183, N.distanceTo, ref S[709], J.M(self, N.hitSphere, ref S[710]))) > 2.4d)) { return (Val)(false);
}
if (J.T(J.Get(self, N.open, ref S[711]))) { _ = J.M(self, N.hurt, ref S[712], 1d, pos_183);
} else { _ = J.M(self, N.clang, ref S[713], pos_183);
}
return (Val)(true);
}
public static Val Sentinel_36_targets(Val self, Val consider_184, Val wantFire_185) { if (((J.T(J.Get(self, N.awake, ref S[714])) && J.T(J.Get(self, N.open, ref S[715]))) && J.T(wantFire_185))) { _ = J.C(consider_184, J.M(J.M(self, N.hitSphere, ref S[716]), N.clone, ref S[717]), 0.5d);
}
return default(Val);
}
public static Val Warden_37_ctor(Val self, Val G_186) { _ = Guardian_35_ctor(self, G_186, "rime", "the Rimewarden", "rime", 8d, 4d);
_ = J.Set(self, N.heartKey, ref S[718], "heart10");
_ = J.Set(self, N.intro, ref S[719], "Fire melts its armour");
_ = J.Set(self, N.hint, ref S[720], "Ice turns your fire away. Light a bowl and lure the warden close to it: the fire melts its armour.");
_ = J.Set(self, N.melt, ref S[721], 0d);
_ = J.Set(self, N.shotT, ref S[722], 3d);
_ = J.Set(self, N.walk, ref S[723], 0d);
_ = J.Set(self, N.home, ref S[724], M_world.P_147((Val)("rime"), 0d, 4d, 0d));
_ = J.M(J.Get(self, N.pos, ref S[725]), N.copy, ref S[726], J.Get(self, N.home, ref S[727]));
_ = J.Set(self, N.iceMat, ref S[728], M_beasts.skin_7(J.O(L8, 3d, 1454154d, true, 0.92d)));
{ Val q_187 = J.M(M_beasts.BEASTS_24, N.warden, ref S[729], J.Get(self, N.obj, ref S[730]), J.Get(self, N.iceMat, ref S[731]));
_ = J.Set(self, N.inner, ref S[733], J.Get(q_187, N.inner, ref S[732]));
_ = J.Set(self, N.shell, ref S[735], J.Get(q_187, N.shell, ref S[734]));
_ = J.Set(self, N.eyes, ref S[737], J.Get(q_187, N.eyes, ref S[736]));
}
_ = J.Set(self, N.bowls, ref S[753], J.M(J.A(J.A(10d, 4d), J.A((-10d), 4d), J.A(0d, 14d), J.A(0d, (-8d))), N.map, ref S[738], J.F2((_32, p32_0, i_190) => { Val lx_188 = J.At(p32_0, 0d);
Val lz_189 = J.At(p32_0, 1d);
Val q_191 = M_world.P_147((Val)("rime"), J.N(lx_188), J.N(lz_189), 0d);
Val b_192 = J.New((Val)M_entities.Brazier_49, ("ward" + J.S(i_190)), q_191, J.Get(G_186, N.scene, ref S[739]));
_ = J.M(J.Get(J.Get(b_192, N.obj, ref S[740]), N.scale, ref S[741]), N.setScalar, ref S[742], 1.2d);
_ = J.Set(J.Get(b_192, N.top, ref S[745]), N.y, ref S[746], (J.Yn(q_191, ref S[744]) + 3.1d));
_ = lvl_34(J.Get(b_192, N.obj, ref S[747]), (Val)("rime"));
_ = J.Set(b_192, N.isle, ref S[748], "rime");
_ = J.Set(b_192, N.life, ref S[749], 0d);
_ = J.Set(J.Get(b_192, N.obj, ref S[751]), N.visible, ref S[752], false);
return b_192;
})));
_ = J.M(self, N.sleepPose, ref S[754]);
return default(Val);
}
public static Val Warden_37_sleepPose(Val self) { _ = J.M(J.Get(self, N.pos, ref S[755]), N.copy, ref S[756], J.Get(self, N.home, ref S[757]));
_ = J.Set(self, N.melt, ref S[758], 0d);
_ = J.M(J.Get(J.Get(self, N.obj, ref S[759]), N.position, ref S[760]), N.copy, ref S[761], J.Get(self, N.pos, ref S[762]));
_ = J.Set(J.Get(self, N.obj, ref S[765]), N.visible, ref S[766], !J.T(J.Get(self, N.dead, ref S[764])));
_ = J.Set(J.Get(self, N.shell, ref S[768]), N.visible, ref S[769], true);
{ Arr t44 = J.It(J.Get(self, N.bowls, ref S[770])); for (int it44 = 0; it44 < t44.n; it44++) { Val b_193 = t44.a[it44];
{ _ = J.M(b_193, N.snuff, ref S[771]);
_ = J.Set(J.Get(b_193, N.obj, ref S[774]), N.visible, ref S[775], J.Get(self, N.awake, ref S[773]));
} } }
return default(Val);
}
public static Val Warden_37_wake(Val self) { _ = Guardian_35_wake(self);
{ Arr t46 = J.It(J.Get(self, N.bowls, ref S[776])); for (int it46 = 0; it46 < t46.n; it46++) { Val b_194 = t46.a[it46];
{ _ = J.Set(J.Get(b_194, N.obj, ref S[778]), N.visible, ref S[779], true);
} } }
return default(Val);
}
public static Val Warden_37_defeat(Val self) { _ = Guardian_35_defeat(self);
{ Arr t48 = J.It(J.Get(self, N.bowls, ref S[780])); for (int it48 = 0; it48 < t48.n; it48++) { Val b_195 = t48.a[it48];
{ _ = J.M(b_195, N.snuff, ref S[781]);
_ = J.Set(J.Get(b_195, N.obj, ref S[783]), N.visible, ref S[784], false);
} } }
return default(Val);
}
public static Val Warden_37_get_open(Val self) { return (Val)((J.N(J.Get(self, N.melt, ref S[786])) > 0d));
}
public static Val Warden_37_close(Val self) { _ = J.Set(self, N.melt, ref S[788], Lib.Min(J.N(J.Get(self, N.melt, ref S[787])), 0.3d));
return default(Val);
}
public static Val Warden_37_hitSphere(Val self) { return J.M(v3b_31, N.set, ref S[789], J.X(J.Get(self, N.pos, ref S[790]), ref S[791]), (J.Yn(J.Get(self, N.pos, ref S[792]), ref S[793]) + 3.4d), J.Z(J.Get(self, N.pos, ref S[794]), ref S[795]));
}
public static Val Warden_37_update(Val self, Val dt_196) { { Arr t50 = J.It(J.Get(self, N.bowls, ref S[796])); for (int it50 = 0; it50 < t50.n; it50++) { Val b_203 = t50.a[it50];
{ _ = J.M(b_203, N.update, ref S[797], dt_196, J.Get(self, N.G, ref S[798]));
if ((J.T(J.Get(b_203, N.lit, ref S[799])) && (J.Set(b_203, N.life, ref S[803], (J.Gn(b_203, N.life, ref S[802]) - J.N(dt_196))) <= 0d))) { _ = J.M(b_203, N.snuff, ref S[804]);
}
} } }
if (!J.T(J.M(self, N.tick, ref S[805], dt_196))) { return default(Val);
}
Val G_197 = J.Get(self, N.G, ref S[806]);
Val pl_198 = J.Get(G_197, N.player, ref S[807]);
Val p_199 = J.Get(self, N.pos, ref S[808]);
double dx_200 = (J.Xn(J.Get(pl_198, N.pos, ref S[809]), ref S[810]) - J.Xn(p_199, ref S[811]));
double dz_201 = (J.Zn(J.Get(pl_198, N.pos, ref S[812]), ref S[813]) - J.Zn(p_199, ref S[814]));
double d_202 = Lib.Hypot(dx_200, dz_201);
if ((J.N(J.Get(self, N.melt, ref S[816])) > 0d)) { _ = J.Set(self, N.melt, ref S[818], (J.N(J.Get(self, N.melt, ref S[817])) - J.N(dt_196)));
if ((J.N(J.Get(self, N.melt, ref S[820])) <= 0d)) { _ = J.Set(J.Get(self, N.shell, ref S[822]), N.visible, ref S[823], true);
_ = M_audio.sfx_20((Val)("ice"), default(Val));
_ = M_fx.burst_22(J.M(self, N.hitSphere, ref S[824]), J.O(L0, 30d, 14677759d, 6d, 0.6d, 0.5d));
_ = J.Set(self, N.shotT, ref S[825], 1.2d);
}
} else { if ((d_202 > 2.6d)) { double sp_205 = (2.4d * J.N(dt_196));
_ = J.Set(p_199, N.x, ref S[827], (J.Xn(p_199, ref S[826]) + ((dx_200 / d_202) * sp_205)));
_ = J.Set(p_199, N.z, ref S[829], (J.Zn(p_199, ref S[828]) + ((dz_201 / d_202) * sp_205)));
_ = J.Set(self, N.walk, ref S[831], J.Add(J.Get(self, N.walk, ref S[830]), (Val)((J.N(dt_196) * 4d))));
}
double hp_204 = Lib.Hypot((J.Xn(p_199, ref S[832]) - J.Xn(J.Get(self, N.home, ref S[833]), ref S[834])), (J.Zn(p_199, ref S[835]) - J.Zn(J.Get(self, N.home, ref S[836]), ref S[837])));
if ((hp_204 > 20d)) { _ = J.Set(p_199, N.x, ref S[843], (J.Xn(J.Get(self, N.home, ref S[838]), ref S[839]) + (((J.Xn(p_199, ref S[840]) - J.Xn(J.Get(self, N.home, ref S[841]), ref S[842])) * 20d) / hp_204)));
_ = J.Set(p_199, N.z, ref S[849], (J.Zn(J.Get(self, N.home, ref S[844]), ref S[845]) + (((J.Zn(p_199, ref S[846]) - J.Zn(J.Get(self, N.home, ref S[847]), ref S[848])) * 20d) / hp_204)));
}
{ Arr t52 = J.It(J.Get(self, N.bowls, ref S[850])); for (int it52 = 0; it52 < t52.n; it52++) { Val b_206 = t52.a[it52];
{ if ((J.T(J.Get(b_206, N.lit, ref S[851])) && (Lib.Hypot((J.Xn(J.Get(b_206, N.pos, ref S[858]), ref S[859]) - J.Xn(p_199, ref S[860])), (J.Zn(J.Get(b_206, N.pos, ref S[861]), ref S[862]) - J.Zn(p_199, ref S[863]))) < 4.2d))) { _ = J.Set(self, N.melt, ref S[864], 6d);
_ = J.Set(self, N.took, ref S[865], 0d);
_ = J.Set(J.Get(self, N.shell, ref S[867]), N.visible, ref S[868], false);
_ = J.M(b_206, N.snuff, ref S[869]);
_ = M_audio.sfx_20((Val)("burn"), default(Val));
_ = M_fx.burst_22(J.M(self, N.hitSphere, ref S[870]), J.O(L1, 50d, 13626111d, 8d, 1d, 0.6d, 3d));
_ = J.M(J.Get(G_197, N.ui, ref S[871]), N.banner, ref S[872], "the ice melts", "Now!", "Its armour is gone");
break;
}
} } }
if (((J.Set(self, N.shotT, ref S[876], (J.Gn(self, N.shotT, ref S[875]) - J.N(dt_196))) <= 0d) && (d_202 > 4d))) { _ = J.Set(self, N.shotT, ref S[877], 3.2d);
Val from_207 = J.M(J.M(v3_30, N.set, ref S[878], J.X(p_199, ref S[879]), (J.Yn(p_199, ref S[880]) + 5.5d), J.Z(p_199, ref S[881])), N.clone, ref S[882]);
{ Arr t54 = (kept131 ??= J.It(J.A((-1d), 0d, 1d))); for (int it54 = 0; it54 < t54.n; it54++) { Val k_208 = t54.a[it54];
{ Val side_209 = J.M((Val)new Three.Vector3(((-dz_201) / d_202), 0d, (dx_200 / d_202)), N.multiplyScalar, ref S[883], (J.N(k_208) * 2.2d));
_ = J.M(self, N.shoot, ref S[884], from_207, J.M(J.M(v3b_31, N.set, ref S[885], (J.Xn(J.Get(pl_198, N.pos, ref S[886]), ref S[887]) + J.Xn(side_209, ref S[888])), (J.Yn(J.Get(pl_198, N.pos, ref S[889]), ref S[890]) + 1d), (J.Zn(J.Get(pl_198, N.pos, ref S[891]), ref S[892]) + J.Zn(side_209, ref S[893]))), N.clone, ref S[894]), 11d, 12576511d);
} } }
}
}
_ = J.Set(p_199, N.y, ref S[898], M_world.groundAt_144(J.Xn(p_199, ref S[895]), J.Zn(p_199, ref S[896]), (J.Yn(p_199, ref S[897]) + 3d)));
_ = J.M(J.Get(J.Get(self, N.obj, ref S[899]), N.position, ref S[900]), N.copy, ref S[901], p_199);
_ = J.Set(J.Get(J.Get(self, N.obj, ref S[904]), N.rotation, ref S[905]), N.y, ref S[906], Lib.Atan2(dx_200, dz_201));
_ = J.Set(J.Tmp(out Val t56, J.Get(J.Get(self, N.obj, ref S[907]), N.position, ref S[908])), N.y, ref S[911], (J.Yn(t56, ref S[909]) + (Math.Abs(Lib.Sin(J.N(J.Get(self, N.walk, ref S[910])))) * 0.15d)));
if (J.NN(out Val t57, J.Get(J.Get(J.Get(self, N.inner, ref S[912]), N.material, ref S[913]), N.emissive, ref S[914]))) { _ = J.M(t57, N.setHex, ref S[915], ((J.Gn(self, N.hitT, ref S[917]) > 0d) ? 6965792d : (J.T(J.Get(self, N.open, ref S[918])) ? 4200456d : 0d))); }
_ = J.M(self, N.touch, ref S[919], 2d, 6d);
return default(Val);
}
public static Val Warden_37_fireAt(Val self, Val pos_210) { if (!J.T(J.Get(self, N.awake, ref S[920]))) { return (Val)(false);
}
bool hit_211 = false;
{ Arr t58 = J.It(J.Get(self, N.bowls, ref S[921])); for (int it58 = 0; it58 < t58.n; it58++) { Val b_212 = t58.a[it58];
{ if ((!J.T(J.Get(b_212, N.lit, ref S[922])) && (J.N(J.M(J.Get(b_212, N.top, ref S[925]), N.distanceTo, ref S[926], pos_210)) < 1.7d))) { _ = J.M(b_212, N.light, ref S[927], J.Get(self, N.G, ref S[928]), true);
_ = J.Set(b_212, N.life, ref S[929], 20d);
_ = M_audio.sfx_20((Val)("brazier"), default(Val));
_ = M_fx.burst_22(J.Get(b_212, N.top, ref S[930]), J.O(L1, 40d, 16756832d, 7d, 1d, 0.5d, 3d));
_ = (hit_211 = true);
}
} } }
if ((J.N(J.M(pos_210, N.distanceTo, ref S[933], J.M(self, N.hitSphere, ref S[934]))) < 2.4d)) { if (J.T(J.Get(self, N.open, ref S[935]))) { _ = J.M(self, N.hurt, ref S[936], 1d, pos_210);
} else { _ = J.M(self, N.clang, ref S[937], pos_210);
}
_ = (hit_211 = true);
}
return (Val)(hit_211);
}
public static Val Warden_37_waterAt(Val self, Val pos_213, Val r_214) { if (!J.T(J.Get(self, N.awake, ref S[938]))) { return (Val)(false);
}
bool hit_215 = false;
{ Arr t59 = J.It(J.Get(self, N.bowls, ref S[939])); for (int it59 = 0; it59 < t59.n; it59++) { Val b_216 = t59.a[it59];
{ if ((J.T(J.Get(b_216, N.lit, ref S[940])) && (J.N(J.M(J.Get(b_216, N.top, ref S[943]), N.distanceTo, ref S[944], pos_213)) < J.N(J.Add(r_214, (Val)(1d)))))) { _ = J.M(b_216, N.snuff, ref S[945]);
_ = (hit_215 = true);
}
} } }
return (Val)(hit_215);
}
public static Val Warden_37_solidHit(Val self, Val pos_217) { return (J.T(out Val t60, J.Get(self, N.awake, ref S[946])) ? (Val)((J.N(J.M(pos_217, N.distanceTo, ref S[949], J.M(self, N.hitSphere, ref S[950]))) < 2.4d)) : t60);
}
public static Val Warden_37_targets(Val self, Val consider_218, Val wantFire_219) { if ((!J.T(J.Get(self, N.awake, ref S[951])) || !J.T(wantFire_219))) { return default(Val);
}
if (J.T(J.Get(self, N.open, ref S[952]))) { _ = J.C(consider_218, J.M(J.M(self, N.hitSphere, ref S[953]), N.clone, ref S[954]), 0.5d);
} else { { Arr t61 = J.It(J.Get(self, N.bowls, ref S[955])); for (int it61 = 0; it61 < t61.n; it61++) { Val b_220 = t61.a[it61];
{ if (!J.T(J.Get(b_220, N.lit, ref S[956]))) { _ = J.C(consider_218, J.Get(b_220, N.top, ref S[957]), 0.2d);
}
} } }
}
return default(Val);
}
public static Val Warden_37_get_lamps(Val self) { return J.Get(self, N.bowls, ref S[958]);
}
public static Val Leviathan_40_ctor(Val self, Val G_221) { Val I_222 = default(Val);
_ = Guardian_35_ctor(self, G_221, "tide", "the Leviathan", "tide", 8d, 4d);
_ = J.Set(self, N.heartKey, ref S[959], "heart12");
_ = J.Set(self, N.intro, ref S[960], "Stranded at low tide");
_ = J.Set(self, N.hint, ref S[961], "Its hide is too wet to burn. Gust it dry first, then fire.");
I_222 = J.M(M_world.ISLANDS_128, N.find, ref S[962], J.F1((_46, i_224) => (Val)(J.Eq(J.Get(i_224, N.id, ref S[963]), (Val)("tide")))));
_ = J.Set(self, N.c, ref S[967], (Val)new Three.Vector3(J.Get(I_222, N.cx, ref S[964]), J.Get(I_222, N.cy, ref S[965]), J.Get(I_222, N.cz, ref S[966])));
_ = J.Set(self, N.ang, ref S[968], 0d);
_ = J.Set(self, N.dry, ref S[969], 0d);
_ = J.Set(self, N.mode, ref S[970], "swim");
_ = J.Set(self, N.shotT, ref S[971], 2.5d);
_ = J.Set(self, N.beach, ref S[972], Val.Null);
_ = J.Set(self, N.beaches, ref S[976], J.M(J.A(0.5d, 2.7d, 4.3d), N.map, ref S[973], J.F1((_47, a_225) => J.O(L9, a_225, (Val)new Three.Vector3((J.Gn(I_222, N.cx, ref S[974]) + (Lib.Cos(J.N(a_225)) * 15.5d)), 0d, J.Add(J.Get(I_222, N.cz, ref S[975]), (Val)((Lib.Sin(J.N(a_225)) * 15.5d))))))));
Val hide_223 = J.Set(self, N.hide, ref S[977], M_beasts.skin_7(J.O(L10, SEA_HIDE_39, 532522d)));
_ = J.Set(self, N.segs, ref S[978], J.A());
{ double k_226 = 0d;
for (; (k_226 < SEGS_38); k_226++) { { Val m_227 = lvl_34(J.M(M_beasts.BEASTS_24, N.leviathan, ref S[979], hide_223, k_226, SEGS_38, ((k_226 == 0d) ? 1.5d : (1.35d - (k_226 * 0.1d)))), (Val)("tide"));
_ = J.M(J.Get(G_221, N.scene, ref S[980]), N.add, ref S[981], m_227);
_ = J.M(J.Get(self, N.segs, ref S[982]), N.push, ref S[983], m_227);
} } }
_ = J.Set(self, N.steam, ref S[984], 0d);
_ = J.M(self, N.sleepPose, ref S[985]);
return default(Val);
}
public static Val Leviathan_40_get_pos2(Val self) { return J.Get(J.At(J.Get(self, N.segs, ref S[986]), 0d), N.position, ref S[987]);
}
public static Val Leviathan_40_sleepPose(Val self) { _ = J.Set(self, N.mode, ref S[988], "swim");
_ = J.Set(self, N.dry, ref S[989], 0d);
_ = J.Set(self, N.beach, ref S[990], Val.Null);
{ Arr t62 = J.It(J.Get(self, N.segs, ref S[991])); for (int it62 = 0; it62 < t62.n; it62++) { Val m_228 = t62.a[it62];
{ _ = J.Set(m_228, N.visible, ref S[994], (J.T(out Val t63, (Val)(!J.T(J.Get(self, N.dead, ref S[992])))) ? J.Get(self, N.awake, ref S[993]) : t63));
} } }
return default(Val);
}
public static Val Leviathan_40_wake(Val self) { _ = Guardian_35_wake(self);
{ Arr t64 = J.It(J.Get(self, N.segs, ref S[995])); for (int it64 = 0; it64 < t64.n; it64++) { Val m_229 = t64.a[it64];
{ _ = J.Set(m_229, N.visible, ref S[996], true);
} } }
_ = J.Set(self, N.mode, ref S[1000], (J.Eq(J.Get(J.Get(J.Get(self, N.G, ref S[997]), N.tide, ref S[998]), N.phase, ref S[999]), (Val)("low")) ? "swim" : "swim"));
return default(Val);
}
public static Val Leviathan_40_defeat(Val self) { _ = Guardian_35_defeat(self);
{ Arr t65 = J.It(J.Get(self, N.segs, ref S[1001])); for (int it65 = 0; it65 < t65.n; it65++) { Val m_230 = t65.a[it65];
{ _ = J.Set(m_230, N.visible, ref S[1002], false);
} } }
return default(Val);
}
public static Val Leviathan_40_get_open(Val self) { return (Val)((J.Eq(J.Get(self, N.mode, ref S[1003]), (Val)("stranded")) && (J.N(J.Get(self, N.dry, ref S[1005])) > 0d)));
}
public static Val Leviathan_40_close(Val self) { _ = J.Set(self, N.dry, ref S[1007], Lib.Min(J.N(J.Get(self, N.dry, ref S[1006])), 0.2d));
return default(Val);
}
public static Val Leviathan_40_hitSphere(Val self) { return J.Get(J.At(J.Get(self, N.segs, ref S[1008]), 0d), N.position, ref S[1009]);
}
public static Val Leviathan_40_update(Val self, Val dt_231) { if (!J.T(J.M(self, N.tick, ref S[1010], dt_231))) { if (J.T(J.Get(self, N.dead, ref S[1011]))) { { Arr t67 = J.It(J.Get(self, N.segs, ref S[1012])); for (int it67 = 0; it67 < t67.n; it67++) { Val m_237 = t67.a[it67];
{ _ = J.Set(m_237, N.visible, ref S[1013], false);
} } }
}
return default(Val);
}
Val G_232 = J.Get(self, N.G, ref S[1014]);
Val T_233 = J.Get(G_232, N.tide, ref S[1015]);
Val pl_234 = J.Get(G_232, N.player, ref S[1016]);
Val sy_235 = J.Get(T_233, N.seaY, ref S[1017]);
Val c_236 = J.Get(self, N.c, ref S[1018]);
if (J.Eq(J.Get(self, N.mode, ref S[1019]), (Val)("swim"))) { if (J.Eq(J.Get(T_233, N.phase, ref S[1020]), (Val)("low"))) { double pa_238 = default(double);
pa_238 = Lib.Atan2((J.Zn(J.Get(pl_234, N.pos, ref S[1021]), ref S[1022]) - J.Zn(c_236, ref S[1023])), (J.Xn(J.Get(pl_234, N.pos, ref S[1024]), ref S[1025]) - J.Xn(c_236, ref S[1026])));
_ = J.Set(self, N.beach, ref S[1037], J.M(J.Get(self, N.beaches, ref S[1027]), N.reduce, ref S[1028], J.F2((_56, a_239, b_240) => ((Math.Abs(Lib.Atan2(Lib.Sin((J.N(J.Get(b_240, N.a, ref S[1033])) - pa_238)), Lib.Cos((J.N(J.Get(b_240, N.a, ref S[1034])) - pa_238)))) < Math.Abs(Lib.Atan2(Lib.Sin((J.N(J.Get(a_239, N.a, ref S[1035])) - pa_238)), Lib.Cos((J.N(J.Get(a_239, N.a, ref S[1036])) - pa_238))))) ? b_240 : a_239))));
_ = J.Set(self, N.mode, ref S[1038], "stranded");
_ = J.Set(self, N.took, ref S[1039], 0d);
_ = J.Set(self, N.dry, ref S[1040], 0d);
_ = M_audio.sfx_20((Val)("splash"), default(Val));
_ = J.M(J.Get(G_232, N.ui, ref S[1041]), N.banner, ref S[1042], "the tide goes out", "It is stranded", "Gust it dry, then fire");
} else { _ = J.Set(self, N.ang, ref S[1044], (J.Gn(self, N.ang, ref S[1043]) + (J.N(dt_231) * 0.32d)));
double rr_241 = 22.5d;
{ double k_243 = 0d;
for (; (k_243 < SEGS_38); k_243++) { { double a_244 = (J.Gn(self, N.ang, ref S[1045]) - (k_243 * 0.09d));
Val m_245 = J.At(J.Get(self, N.segs, ref S[1046]), k_243);
_ = J.M(J.Get(m_245, N.position, ref S[1047]), N.set, ref S[1048], (J.Xn(c_236, ref S[1049]) + (Lib.Cos(a_244) * rr_241)), ((J.N(sy_235) - 0.2d) + (Lib.Sin(((J.N(J.Get(self, N.t, ref S[1050])) * 2d) + (k_243 * 0.7d))) * 0.35d)), (J.Zn(c_236, ref S[1051]) + (Lib.Sin(a_244) * rr_241)));
_ = J.Set(J.Get(m_245, N.rotation, ref S[1053]), N.y, ref S[1054], (-a_244));
} } }
Val h_242 = J.At(J.Get(self, N.segs, ref S[1055]), 0d);
if ((J.Set(self, N.shotT, ref S[1059], (J.Gn(self, N.shotT, ref S[1058]) - J.N(dt_231))) < 0.8d)) { _ = J.Set(J.Tmp(out Val t69, J.Get(h_242, N.position, ref S[1060])), N.y, ref S[1063], (J.Yn(t69, ref S[1061]) + ((0.8d - Lib.Max(0d, J.Gn(self, N.shotT, ref S[1062]))) * 3d)));
}
if ((J.Gn(self, N.shotT, ref S[1065]) <= 0d)) { _ = J.Set(self, N.shotT, ref S[1066], 3d);
_ = J.M(self, N.shoot, ref S[1067], J.M(J.Get(h_242, N.position, ref S[1068]), N.clone, ref S[1069]), J.M(v3_30, N.set, ref S[1070], J.X(J.Get(pl_234, N.pos, ref S[1071]), ref S[1072]), (J.Yn(J.Get(pl_234, N.pos, ref S[1073]), ref S[1074]) + 0.8d), J.Z(J.Get(pl_234, N.pos, ref S[1075]), ref S[1076])), 14d, 9427199d, 0.6d);
}
}
}
if (J.Eq(J.Get(self, N.mode, ref S[1077]), (Val)("stranded"))) { Val B_246 = J.Get(self, N.beach, ref S[1078]);
double ux_247 = Lib.Cos(J.N(J.Get(B_246, N.a, ref S[1079])));
double uz_248 = Lib.Sin(J.N(J.Get(B_246, N.a, ref S[1080])));
{ double k_250 = 0d;
for (; (k_250 < SEGS_38); k_250++) { { double r_251 = (15.5d + (k_250 * 2.1d));
double x_252 = ((J.Xn(c_236, ref S[1081]) + (ux_247 * r_251)) + ((Lib.Sin(((J.N(J.Get(self, N.t, ref S[1082])) * 3d) + k_250)) * 0.25d) * (J.T(k_250) ? 1d : 2d)));
double z_253 = (J.Zn(c_236, ref S[1083]) + (uz_248 * r_251));
Val m_254 = J.At(J.Get(self, N.segs, ref S[1084]), k_250);
_ = J.M(J.Get(m_254, N.position, ref S[1085]), N.set, ref S[1086], x_252, (Lib.Max(M_world.groundAt_144(x_252, z_253, (J.Yn(c_236, ref S[1087]) + 10d)), (J.N(sy_235) - 0.6d)) + 0.9d), z_253);
_ = J.Set(J.Get(m_254, N.rotation, ref S[1089]), N.y, ref S[1090], Lib.Atan2((-ux_247), (-uz_248)));
} } }
if ((J.N(J.Get(self, N.dry, ref S[1092])) > 0d)) { _ = J.Set(self, N.dry, ref S[1094], (J.N(J.Get(self, N.dry, ref S[1093])) - J.N(dt_231)));
if ((J.N(J.Get(self, N.dry, ref S[1096])) <= 0d)) { _ = J.M(J.Get(J.Get(self, N.hide, ref S[1097]), N.color, ref S[1098]), N.setHex, ref S[1099], SEA_HIDE_39);
}
}
if (J.Eq(J.Get(T_233, N.phase, ref S[1100]), (Val)("rising"))) { _ = J.Set(self, N.mode, ref S[1101], "swim");
_ = J.Set(self, N.dry, ref S[1102], 0d);
_ = J.M(J.Get(J.Get(self, N.hide, ref S[1103]), N.color, ref S[1104]), N.setHex, ref S[1105], SEA_HIDE_39);
_ = J.Set(self, N.ang, ref S[1107], J.Get(B_246, N.a, ref S[1106]));
_ = M_audio.sfx_20((Val)("splash"), default(Val));
_ = J.Set(self, N.shotT, ref S[1108], 3d);
}
Val h_249 = J.Get(J.At(J.Get(self, N.segs, ref S[1109]), 0d), N.position, ref S[1110]);
if ((J.N(J.M(J.Get(pl_234, N.pos, ref S[1113]), N.distanceTo, ref S[1114], h_249)) < 2.3d)) { _ = J.M(pl_234, N.hurt, ref S[1115], h_249, G_232);
}
}
_ = J.M(J.Get(J.Get(self, N.hide, ref S[1116]), N.emissive, ref S[1117]), N.setHex, ref S[1118], ((J.Gn(self, N.hitT, ref S[1120]) > 0d) ? 6965792d : (J.T(J.Get(self, N.open, ref S[1121])) ? 2758664d : 532522d)));
return default(Val);
}
public static Val Leviathan_40_gust(Val self, Val pl_255, Val f_256) { if (((!J.T(J.Get(self, N.awake, ref S[1122])) || !J.Eq(J.Get(self, N.mode, ref S[1123]), (Val)("stranded"))) || (J.N(J.Get(self, N.dry, ref S[1125])) > 0d))) { return default(Val);
}
Val h_257 = J.Get(J.At(J.Get(self, N.segs, ref S[1126]), 0d), N.position, ref S[1127]);
double dx_258 = (J.Xn(h_257, ref S[1128]) - J.Xn(J.Get(pl_255, N.pos, ref S[1129]), ref S[1130]));
double dz_259 = (J.Zn(h_257, ref S[1131]) - J.Zn(J.Get(pl_255, N.pos, ref S[1132]), ref S[1133]));
double d_260 = (J.T(out double t71, Lib.Hypot(dx_258, dz_259)) ? t71 : 1d);
if (((d_260 < 14d) && ((((dx_258 * J.Xn(f_256, ref S[1136])) + (dz_259 * J.Zn(f_256, ref S[1137]))) / d_260) > 0.4d))) { _ = J.Set(self, N.dry, ref S[1138], 7d);
_ = J.Set(self, N.took, ref S[1139], 0d);
_ = J.M(J.Get(J.Get(self, N.hide, ref S[1140]), N.color, ref S[1141]), N.setHex, ref S[1142], 14207136d);
_ = M_audio.sfx_20((Val)("windmill"), default(Val));
_ = M_fx.burst_22(h_257, J.O(L0, 40d, 15660799d, 7d, 0.8d, 0.5d));
_ = J.M(J.Get(J.Get(self, N.G, ref S[1143]), N.ui, ref S[1144]), N.banner, ref S[1145], "its hide dries", "Now!", "Burn it");
}
return default(Val);
}
public static Val Leviathan_40_fireAt(Val self, Val pos_261) { if (!J.T(J.Get(self, N.awake, ref S[1146]))) { return (Val)(false);
}
Val h_262 = J.Get(J.At(J.Get(self, N.segs, ref S[1147]), 0d), N.position, ref S[1148]);
if ((J.N(J.M(pos_261, N.distanceTo, ref S[1150], h_262)) > 2.2d)) { return (Val)(false);
}
if (J.T(J.Get(self, N.open, ref S[1151]))) { _ = J.M(self, N.hurt, ref S[1152], 1d, pos_261);
} else { _ = J.M(self, N.clang, ref S[1153], pos_261);
_ = M_fx.burst_22(h_262, J.O(L1, 14d, 15660799d, 3d, 0.6d, 0.5d, 2d));
}
return (Val)(true);
}
public static Val Leviathan_40_targets(Val self, Val consider_263, Val wantFire_264) { if (((J.T(J.Get(self, N.awake, ref S[1154])) && J.Eq(J.Get(self, N.mode, ref S[1155]), (Val)("stranded"))) && J.T(wantFire_264))) { _ = J.C(consider_263, J.M(J.Get(J.At(J.Get(self, N.segs, ref S[1156]), 0d), N.position, ref S[1157]), N.clone, ref S[1158]), 0.5d);
}
return default(Val);
}
public static Val Titan_42_ctor(Val self, Val G_267) { Val g_269 = default(Val);
_ = Guardian_35_ctor(self, G_267, "cinder", "the Slag Titan", "cinder", 8d, 4d);
_ = J.Set(self, N.heartKey, ref S[1159], "heart6");
_ = J.Set(self, N.intro, ref S[1160], "Cool it, then break it");
_ = J.Set(self, N.hint, ref S[1161], "Fire only feeds it. Cool it with water until it turns to stone, then raise a Terra pillar under it.");
_ = J.Set(self, N.cool, ref S[1162], 0d);
_ = J.Set(self, N.wet, ref S[1163], 0d);
_ = J.Set(self, N.stone, ref S[1164], 0d);
_ = J.Set(self, N.shotT, ref S[1165], 2.5d);
_ = J.Set(self, N.ringT, ref S[1166], 4d);
_ = J.Set(self, N.walk, ref S[1167], 0d);
_ = J.Set(self, N.seen, ref S[1168], Lib.New_WeakSet());
_ = J.Set(self, N.home, ref S[1169], M_world.P_147((Val)("cinder"), 0d, 6d, 0d));
_ = J.M(J.Get(self, N.pos, ref S[1170]), N.copy, ref S[1171], J.Get(self, N.home, ref S[1172]));
_ = J.Set(self, N.hot, ref S[1173], crustMat_41());
Val rock_268 = M_shaders.patchLit_16((Val)new Three.MeshLambertMaterial(J.O(L11, 3814464d, true)));
g_269 = J.Get(self, N.obj, ref S[1174]);
Val add_270(Val geo_271, Val mat_272, double x_273, double y_274, double z_275) { Val m_276 = (Val)new Three.Mesh(geo_271, mat_272);
_ = J.M(J.Get(m_276, N.position, ref S[1175]), N.set, ref S[1176], x_273, y_274, z_275);
_ = J.Set(m_276, N.castShadow, ref S[1177], true);
_ = J.M(g_269, N.add, ref S[1178], m_276);
return m_276;
}
_ = J.Set(self, N.torso, ref S[1180], add_270((Val)new Three.DodecahedronGeometry(2d, 0d), J.Get(self, N.hot, ref S[1179]), 0d, 4d, 0d));
_ = add_270((Val)new Three.DodecahedronGeometry(1d, 0d), J.Get(self, N.hot, ref S[1181]), 0d, 6.4d, 0.3d);
_ = J.M(J.Get(add_270((Val)new Three.DodecahedronGeometry(0.62d, 0d), rock_268, 0d, 6.92d, 0.88d), N.scale, ref S[1182]), N.set, ref S[1183], 1.5d, 0.42d, 0.75d);
_ = J.M(J.Get(add_270((Val)new Three.DodecahedronGeometry(0.6d, 0d), rock_268, 0d, 5.75d, 0.75d), N.scale, ref S[1184]), N.set, ref S[1185], 1.4d, 0.6d, 1d);
{ Arr t72 = (kept132 ??= J.It(J.A((-1d), 1d))); for (int it72 = 0; it72 < t72.n; it72++) { Val sx_277 = t72.a[it72];
{ _ = add_270((Val)new Three.DodecahedronGeometry(1.1d, 0d), rock_268, (J.N(sx_277) * 2.6d), 4.6d, 0d);
_ = add_270((Val)new Three.CylinderGeometry(0.6d, 0.9d, 2.6d, 6d), rock_268, (J.N(sx_277) * 2.9d), 2.6d, 0.2d);
_ = add_270((Val)new Three.CylinderGeometry(0.7d, 0.9d, 2.2d, 6d), rock_268, (J.N(sx_277) * 1d), 1.1d, 0d);
} } }
{ double k_278 = 0d;
for (; (k_278 < 8d); k_278++) { { double a_279 = (((k_278 / 8d) * Math.PI) * 2d);
Val sp_280 = add_270((Val)new Three.ConeGeometry(0.35d, 1.4d, 4d), rock_268, (Lib.Cos(a_279) * 1.6d), (4.8d + ((k_278 % 2d) * 0.6d)), (Lib.Sin(a_279) * 1.6d));
_ = J.M(J.Get(sp_280, N.rotation, ref S[1186]), N.set, ref S[1187], (Lib.Sin(a_279) * 0.8d), 0d, ((-Lib.Cos(a_279)) * 0.8d));
} } }
_ = J.Set(self, N.eyes, ref S[1189], J.M(J.A((-1d), 1d), N.map, ref S[1188], J.F1((_62, sx_281) => add_270(M_entities.sulkEye_60(0.26d, sx_281, 0.25d, 0.45d), (Val)new Three.MeshBasicMaterial(J.O(L2, 16771488d)), (J.N(sx_281) * 0.38d), 6.52d, 1.24d))));
_ = J.Set(self, N.glow, ref S[1190], M_fx.glowSprite_24((Val)(16738848d), 9d, 0.35d));
_ = J.Set(J.Get(J.Get(self, N.glow, ref S[1193]), N.position, ref S[1194]), N.y, ref S[1195], 4d);
_ = J.M(g_269, N.add, ref S[1196], J.Get(self, N.glow, ref S[1197]));
_ = J.M(self, N.sleepPose, ref S[1198]);
return default(Val);
}
public static Val Titan_42_sleepPose(Val self) { _ = J.M(J.Get(self, N.pos, ref S[1199]), N.copy, ref S[1200], J.Get(self, N.home, ref S[1201]));
_ = J.Set(self, N.cool, ref S[1202], 0d);
_ = J.Set(self, N.stone, ref S[1203], 0d);
_ = J.M(J.Get(J.Get(self, N.obj, ref S[1204]), N.position, ref S[1205]), N.copy, ref S[1206], J.Get(self, N.pos, ref S[1207]));
_ = J.Set(J.Get(self, N.obj, ref S[1210]), N.visible, ref S[1211], !J.T(J.Get(self, N.dead, ref S[1209])));
_ = J.M(self, N.paint, ref S[1212]);
return default(Val);
}
public static Val Titan_42_paint(Val self) { double k_282 = ((J.N(J.Get(self, N.stone, ref S[1214])) > 0d) ? 0d : (1d - J.Gn(self, N.cool, ref S[1215])));
_ = J.Set(J.Get(self, N.hot, ref S[1217]), N.emissiveIntensity, ref S[1218], (0.08d + (0.6d * k_282)));
_ = J.M(J.Get(J.Get(self, N.hot, ref S[1219]), N.color, ref S[1220]), N.setHex, ref S[1221], ((J.N(J.Get(self, N.stone, ref S[1223])) > 0d) ? 6972528d : 3811882d));
_ = J.Set(J.Get(J.Get(self, N.glow, ref S[1226]), N.material, ref S[1227]), N.opacity, ref S[1228], (0.35d * k_282));
return default(Val);
}
public static Val Titan_42_get_open(Val self) { return (Val)((J.N(J.Get(self, N.stone, ref S[1230])) > 0d));
}
public static Val Titan_42_close(Val self) { _ = J.Set(self, N.stone, ref S[1232], Lib.Min(J.N(J.Get(self, N.stone, ref S[1231])), 0.3d));
return default(Val);
}
public static Val Titan_42_hitSphere(Val self) { return J.M(v3b_31, N.set, ref S[1233], J.X(J.Get(self, N.pos, ref S[1234]), ref S[1235]), (J.Yn(J.Get(self, N.pos, ref S[1236]), ref S[1237]) + 4d), J.Z(J.Get(self, N.pos, ref S[1238]), ref S[1239]));
}
public static Val Titan_42_update(Val self, Val dt_283) { if (!J.T(J.M(self, N.tick, ref S[1240], dt_283))) { return default(Val);
}
Val G_284 = J.Get(self, N.G, ref S[1241]);
Val pl_285 = J.Get(G_284, N.player, ref S[1242]);
Val p_286 = J.Get(self, N.pos, ref S[1243]);
double dx_287 = (J.Xn(J.Get(pl_285, N.pos, ref S[1244]), ref S[1245]) - J.Xn(p_286, ref S[1246]));
double dz_288 = (J.Zn(J.Get(pl_285, N.pos, ref S[1247]), ref S[1248]) - J.Zn(p_286, ref S[1249]));
double d_289 = Lib.Hypot(dx_287, dz_288);
if ((J.N(J.Get(self, N.stone, ref S[1251])) > 0d)) { _ = J.Set(self, N.stone, ref S[1253], (J.N(J.Get(self, N.stone, ref S[1252])) - J.N(dt_283)));
if ((J.N(J.Get(self, N.stone, ref S[1255])) <= 0d)) { _ = J.Set(self, N.cool, ref S[1256], 0d);
_ = M_audio.sfx_20((Val)("burn"), default(Val));
_ = M_fx.burst_22(J.M(self, N.hitSphere, ref S[1257]), J.O(L1, 50d, 16742954d, 8d, 0.8d, 0.6d, 3d));
_ = J.M(self, N.ringOut, ref S[1258], p_286, 16742954d, 9d);
_ = J.Set(self, N.shotT, ref S[1259], 1.5d);
}
{ Arr t77 = J.It(J.Get(J.Get(G_284, N.spells, ref S[1260]), N.pillars, ref S[1261])); for (int it77 = 0; it77 < t77.n; it77++) { Val q_290 = t77.a[it77];
{ if (!J.T(J.M(J.Get(self, N.seen, ref S[1262]), N.has, ref S[1263], q_290))) { _ = J.M(J.Get(self, N.seen, ref S[1264]), N.add, ref S[1265], q_290);
if (((Lib.Hypot((J.Xn(q_290, ref S[1270]) - J.Xn(p_286, ref S[1271])), (J.Zn(q_290, ref S[1272]) - J.Zn(p_286, ref S[1273]))) < 3d) && J.T(J.Get(q_290, N.rising, ref S[1274])))) { _ = J.M(self, N.hurt, ref S[1275], 2d, J.M(J.M(self, N.hitSphere, ref S[1276]), N.clone, ref S[1277]));
_ = J.M(G_284, N.shake, ref S[1278], 0.5d);
_ = M_fx.burst_22(J.M(self, N.hitSphere, ref S[1279]), J.O(L1, 40d, 9077904d, 9d, 0.8d, 0.6d, 4d));
}
}
} } }
} else { { Arr t78 = J.It(J.Get(J.Get(G_284, N.spells, ref S[1280]), N.pillars, ref S[1281])); for (int it78 = 0; it78 < t78.n; it78++) { Val q_292 = t78.a[it78];
{ _ = J.M(J.Get(self, N.seen, ref S[1282]), N.add, ref S[1283], q_292);
} } }
_ = J.Set(self, N.cool, ref S[1285], Lib.Max(0d, (J.Gn(self, N.cool, ref S[1284]) - (J.N(dt_283) * 0.12d))));
if ((d_289 > 3d)) { double sp_293 = ((2.3d * (1d - (J.Gn(self, N.cool, ref S[1286]) * 0.6d))) * J.N(dt_283));
_ = J.Set(p_286, N.x, ref S[1288], (J.Xn(p_286, ref S[1287]) + ((dx_287 / d_289) * sp_293)));
_ = J.Set(p_286, N.z, ref S[1290], (J.Zn(p_286, ref S[1289]) + ((dz_288 / d_289) * sp_293)));
_ = J.Set(self, N.walk, ref S[1292], J.Add(J.Get(self, N.walk, ref S[1291]), (Val)((J.N(dt_283) * 3.5d))));
}
double hp_291 = Lib.Hypot((J.Xn(p_286, ref S[1293]) - J.Xn(J.Get(self, N.home, ref S[1294]), ref S[1295])), (J.Zn(p_286, ref S[1296]) - J.Zn(J.Get(self, N.home, ref S[1297]), ref S[1298])));
if ((hp_291 > 18d)) { _ = J.Set(p_286, N.x, ref S[1304], (J.Xn(J.Get(self, N.home, ref S[1299]), ref S[1300]) + (((J.Xn(p_286, ref S[1301]) - J.Xn(J.Get(self, N.home, ref S[1302]), ref S[1303])) * 18d) / hp_291)));
_ = J.Set(p_286, N.z, ref S[1310], (J.Zn(J.Get(self, N.home, ref S[1305]), ref S[1306]) + (((J.Zn(p_286, ref S[1307]) - J.Zn(J.Get(self, N.home, ref S[1308]), ref S[1309])) * 18d) / hp_291)));
}
if (((J.Set(self, N.shotT, ref S[1314], (J.Gn(self, N.shotT, ref S[1313]) - J.N(dt_283))) <= 0d) && (d_289 > 5d))) { _ = J.Set(self, N.shotT, ref S[1315], 2.8d);
_ = J.M(self, N.shoot, ref S[1316], J.M(J.M(v3_30, N.set, ref S[1317], J.X(p_286, ref S[1318]), (J.Yn(p_286, ref S[1319]) + 6.5d), J.Z(p_286, ref S[1320])), N.clone, ref S[1321]), J.M(J.M(v3b_31, N.set, ref S[1322], (J.Xn(J.Get(pl_285, N.pos, ref S[1323]), ref S[1324]) + (J.Xn(J.Get(pl_285, N.vel, ref S[1325]), ref S[1326]) * 0.5d)), (J.Yn(J.Get(pl_285, N.pos, ref S[1327]), ref S[1328]) + 0.5d), (J.Zn(J.Get(pl_285, N.pos, ref S[1329]), ref S[1330]) + (J.Zn(J.Get(pl_285, N.vel, ref S[1331]), ref S[1332]) * 0.5d))), N.clone, ref S[1333]), 11d, 16742954d, 0.9d);
}
if (((J.Set(self, N.ringT, ref S[1337], (J.N(J.Get(self, N.ringT, ref S[1336])) - J.N(dt_283))) <= 0d) && (d_289 < 8d))) { _ = J.Set(self, N.ringT, ref S[1338], 4d);
_ = J.M(self, N.ringOut, ref S[1339], p_286, 16742954d, 9d);
}
}
_ = J.Set(p_286, N.y, ref S[1343], M_world.groundAt_144(J.Xn(p_286, ref S[1340]), J.Zn(p_286, ref S[1341]), (J.Yn(p_286, ref S[1342]) + 3d)));
_ = J.M(J.Get(J.Get(self, N.obj, ref S[1344]), N.position, ref S[1345]), N.copy, ref S[1346], p_286);
_ = J.Set(J.Tmp(out Val t79, J.Get(J.Get(self, N.obj, ref S[1347]), N.position, ref S[1348])), N.y, ref S[1351], (J.Yn(t79, ref S[1349]) + (Math.Abs(Lib.Sin(J.N(J.Get(self, N.walk, ref S[1350])))) * 0.2d)));
_ = J.Set(J.Get(J.Get(self, N.obj, ref S[1354]), N.rotation, ref S[1355]), N.y, ref S[1356], Lib.Atan2(dx_287, dz_288));
if ((J.Gn(self, N.hitT, ref S[1358]) > 0d)) { _ = J.M(J.Get(J.Get(self, N.hot, ref S[1359]), N.color, ref S[1360]), N.setHex, ref S[1361], 11172442d);
}
_ = J.M(self, N.paint, ref S[1362]);
_ = J.M(self, N.touch, ref S[1363], 2.3d, 7d);
if (((J.N(J.Get(self, N.stone, ref S[1365])) <= 0d) && (Lib.Random() < (J.N(dt_283) * 20d)))) { _ = M_fx.spawn_19(J.M(v3_30, N.set, ref S[1366], (J.Xn(p_286, ref S[1367]) + ((Lib.Random() - 0.5d) * 3d)), ((J.Yn(p_286, ref S[1368]) + 3d) + (Lib.Random() * 3d)), (J.Zn(p_286, ref S[1369]) + ((Lib.Random() - 0.5d) * 3d))), J.O(L5, 0d, 2d, 0d), J.O(L6, 16747066d, 0.6d, 0.3d));
}
return default(Val);
}
public static Val Titan_42_waterAt(Val self, Val pos_294, Val r_295) { if (((!J.T(J.Get(self, N.awake, ref S[1370])) || (J.N(J.Get(self, N.stone, ref S[1372])) > 0d)) || (J.N(J.M(pos_294, N.distanceTo, ref S[1375], J.M(self, N.hitSphere, ref S[1376]))) > J.N(J.Add(r_295, (Val)(2.6d)))))) { return (Val)(false);
}
_ = J.Set(self, N.cool, ref S[1378], (J.Gn(self, N.cool, ref S[1377]) + 0.38d));
_ = M_audio.sfx_20((Val)("burn"), default(Val));
_ = M_fx.burst_22(J.M(self, N.hitSphere, ref S[1379]), J.O(L1, 30d, 15659252d, 5d, 0.9d, 0.6d, 3d));
if ((J.Gn(self, N.cool, ref S[1381]) >= 1d)) { _ = J.Set(self, N.stone, ref S[1382], 6d);
_ = J.Set(self, N.took, ref S[1383], 0d);
_ = M_audio.sfx_20((Val)("ice"), default(Val));
_ = J.M(J.Get(J.Get(self, N.G, ref S[1384]), N.ui, ref S[1385]), N.banner, ref S[1386], "its skin turns to stone", "Now!", "Raise a pillar under it");
}
return (Val)(true);
}
public static Val Titan_42_fireAt(Val self, Val pos_296) { if ((!J.T(J.Get(self, N.awake, ref S[1387])) || (J.N(J.M(pos_296, N.distanceTo, ref S[1390], J.M(self, N.hitSphere, ref S[1391]))) > 2.6d))) { return (Val)(false);
}
if ((J.N(J.Get(self, N.stone, ref S[1393])) <= 0d)) { if (((J.Gn(self, N.hp, ref S[1396]) < J.Gn(self, N.maxHp, ref S[1397])) && (Lib.Random() < 0.5d))) { _ = J.Set(self, N.hp, ref S[1399], (J.Gn(self, N.hp, ref S[1398]) + 1d));
}
_ = J.Set(self, N.cool, ref S[1401], Lib.Max(0d, (J.Gn(self, N.cool, ref S[1400]) - 0.3d)));
_ = J.M(self, N.clang, ref S[1402], pos_296);
} else { _ = J.M(self, N.clang, ref S[1403], pos_296);
}
return (Val)(true);
}
public static Val Titan_42_solidHit(Val self, Val pos_297) { return (J.T(out Val t81, J.Get(self, N.awake, ref S[1404])) ? (Val)((J.N(J.M(pos_297, N.distanceTo, ref S[1407], J.M(self, N.hitSphere, ref S[1408]))) < 2.6d)) : t81);
}
public static Val Titan_42_targets(Val self, Val consider_298, Val wantFire_299, Val wantWater_300) { if (!J.T(J.Get(self, N.awake, ref S[1409]))) { return default(Val);
}
if ((J.T(wantWater_300) && (J.N(J.Get(self, N.stone, ref S[1411])) <= 0d))) { _ = J.C(consider_298, J.M(J.M(self, N.hitSphere, ref S[1412]), N.clone, ref S[1413]), 0.5d);
}
if (((J.N(J.Get(self, N.stone, ref S[1415])) > 0d) && J.Eq(J.Get(J.Get(J.Get(self, N.G, ref S[1416]), N.spells, ref S[1417]), N.kind, ref S[1418]), (Val)("terra")))) { _ = J.C(consider_298, J.M(J.M(J.Get(self, N.pos, ref S[1419]), N.clone, ref S[1420]), N.setY, ref S[1421], (J.Yn(J.Get(self, N.pos, ref S[1422]), ref S[1423]) + 0.3d)), 0.8d);
}
return default(Val);
}
public static Val Thornmother_43_ctor(Val self, Val G_301) { Val g_302 = default(Val);
_ = Guardian_35_ctor(self, G_301, "bloom", "the Thornmother", "bloom", 8d, 4d);
_ = J.Set(self, N.heartKey, ref S[1424], "heart13");
_ = J.Set(self, N.intro, ref S[1425], "Water makes it bloom");
_ = J.Set(self, N.hint, ref S[1426], "Thorns turn fire away. Water it: three splashes and it opens.");
_ = J.Set(self, N.home, ref S[1427], M_world.P_147((Val)("bloom"), 0d, 14d, 0d));
_ = J.M(J.Get(self, N.pos, ref S[1428]), N.copy, ref S[1429], J.Get(self, N.home, ref S[1430]));
_ = J.Set(self, N.wet, ref S[1431], 0d);
_ = J.Set(self, N.wetT, ref S[1432], 0d);
_ = J.Set(self, N.openT, ref S[1433], 0d);
_ = J.Set(self, N.shotT, ref S[1434], 3d);
_ = J.Set(self, N.ringT, ref S[1435], 5d);
g_302 = J.Get(self, N.obj, ref S[1436]);
Val add_303(Val geo_305, Val mat_306, double x_307, double y_308, double z_309, Val p74_5) { Val par_310 = J.Def(p74_5) ? p74_5 : g_302;
Val m_311 = (Val)new Three.Mesh(geo_305, mat_306);
_ = J.M(J.Get(m_311, N.position, ref S[1437]), N.set, ref S[1438], x_307, y_308, z_309);
_ = J.Set(m_311, N.castShadow, ref S[1439], true);
_ = J.M(par_310, N.add, ref S[1440], m_311);
return m_311;
}
Val q_304 = J.M(M_beasts.BEASTS_24, N.thornmother, ref S[1441], g_302, M_beasts.skin_7(default(Val)));
_ = J.Set(self, N.stem, ref S[1443], J.Get(q_304, N.stem, ref S[1442]));
_ = J.Set(self, N.head, ref S[1445], J.Get(q_304, N.head, ref S[1444]));
_ = J.Set(self, N.petals, ref S[1447], J.Get(q_304, N.petals, ref S[1446]));
_ = J.Set(self, N.core, ref S[1449], add_303((Val)new Three.IcosahedronGeometry(0.9d, 1d), (Val)new Three.MeshBasicMaterial(J.O(L2, 16769136d)), 0d, 0d, 0d, J.Get(self, N.head, ref S[1448])));
_ = J.Set(self, N.coreGlow, ref S[1450], M_fx.glowSprite_24((Val)(16769136d), 0.01d, 0.8d));
_ = J.M(J.Get(self, N.head, ref S[1451]), N.add, ref S[1452], J.Get(self, N.coreGlow, ref S[1453]));
_ = J.M(self, N.sleepPose, ref S[1454]);
return default(Val);
}
public static Val Thornmother_43_sleepPose(Val self) { _ = J.Set(self, N.wet, ref S[1455], 0d);
_ = J.Set(self, N.openT, ref S[1456], 0d);
_ = J.M(J.Get(J.Get(self, N.obj, ref S[1457]), N.position, ref S[1458]), N.copy, ref S[1459], J.Get(self, N.home, ref S[1460]));
_ = J.Set(J.Get(self, N.obj, ref S[1463]), N.visible, ref S[1464], !J.T(J.Get(self, N.dead, ref S[1462])));
_ = J.M(J.Get(self, N.petals, ref S[1465]), N.forEach, ref S[1466], J.F1((_76, p_312) => (Val)(J.Set(J.Get(p_312, N.rotation, ref S[1468]), N.x, ref S[1469], (-0.1d)))));
return default(Val);
}
public static Val Thornmother_43_get_open(Val self) { return (Val)((J.Gn(self, N.openT, ref S[1471]) > 0d));
}
public static Val Thornmother_43_close(Val self) { _ = J.Set(self, N.openT, ref S[1473], Lib.Min(J.Gn(self, N.openT, ref S[1472]), 0.4d));
return default(Val);
}
public static Val Thornmother_43_hitSphere(Val self) { return J.M(v3b_31, N.set, ref S[1474], J.X(J.Get(self, N.pos, ref S[1475]), ref S[1476]), (J.Yn(J.Get(self, N.pos, ref S[1477]), ref S[1478]) + 7d), J.Z(J.Get(self, N.pos, ref S[1479]), ref S[1480]));
}
public static Val Thornmother_43_update(Val self, Val dt_313) { double want_318 = default(double);
if (!J.T(J.M(self, N.tick, ref S[1481], dt_313))) { return default(Val);
}
Val G_314 = J.Get(self, N.G, ref S[1482]);
Val pl_315 = J.Get(G_314, N.player, ref S[1483]);
Val p_316 = J.Get(self, N.pos, ref S[1484]);
double d_317 = Lib.Hypot((J.Xn(J.Get(pl_315, N.pos, ref S[1485]), ref S[1486]) - J.Xn(p_316, ref S[1487])), (J.Zn(J.Get(pl_315, N.pos, ref S[1488]), ref S[1489]) - J.Zn(p_316, ref S[1490])));
if ((J.Gn(self, N.openT, ref S[1492]) > 0d)) { _ = J.Set(self, N.openT, ref S[1494], (J.Gn(self, N.openT, ref S[1493]) - J.N(dt_313)));
if ((J.Gn(self, N.openT, ref S[1496]) <= 0d)) { _ = J.Set(self, N.wet, ref S[1497], 0d);
_ = J.M(self, N.ringOut, ref S[1498], p_316, 12597866d, 8d);
_ = M_audio.sfx_20((Val)("burn"), default(Val));
}
} else { if ((J.Set(self, N.wetT, ref S[1502], (J.Gn(self, N.wetT, ref S[1501]) - J.N(dt_313))) <= 0d)) { _ = J.Set(self, N.wet, ref S[1503], 0d);
}
if ((J.Set(self, N.shotT, ref S[1507], (J.Gn(self, N.shotT, ref S[1506]) - J.N(dt_313))) <= 0d)) { _ = J.Set(self, N.shotT, ref S[1508], 2.2d);
Val from_319 = J.M(J.M(self, N.hitSphere, ref S[1509]), N.clone, ref S[1510]);
_ = J.M(self, N.shoot, ref S[1511], from_319, J.M(v3_30, N.set, ref S[1512], (J.Xn(J.Get(pl_315, N.pos, ref S[1513]), ref S[1514]) + (J.Xn(J.Get(pl_315, N.vel, ref S[1515]), ref S[1516]) * 0.5d)), (J.Yn(J.Get(pl_315, N.pos, ref S[1517]), ref S[1518]) + 0.5d), (J.Zn(J.Get(pl_315, N.pos, ref S[1519]), ref S[1520]) + (J.Zn(J.Get(pl_315, N.vel, ref S[1521]), ref S[1522]) * 0.5d))), 11d, 10145866d, 0.9d);
}
if ((J.Set(self, N.ringT, ref S[1526], (J.N(J.Get(self, N.ringT, ref S[1525])) - J.N(dt_313))) <= 0d)) { _ = J.Set(self, N.ringT, ref S[1527], ((d_317 < 9d) ? 3.5d : 6d));
_ = J.M(self, N.ringOut, ref S[1528], p_316, 6961738d, 8d);
}
}
want_318 = ((J.Gn(self, N.openT, ref S[1530]) > 0d) ? 1.3d : ((-0.1d) + (J.N(J.Get(self, N.wet, ref S[1531])) * 0.25d)));
_ = J.M(J.Get(self, N.petals, ref S[1532]), N.forEach, ref S[1533], J.F1((_81, q_320) => (Val)(J.Set(J.Tmp(out Val t84, J.Get(q_320, N.rotation, ref S[1534])), N.x, ref S[1538], (J.Xn(t84, ref S[1535]) + ((want_318 - J.Xn(J.Get(q_320, N.rotation, ref S[1536]), ref S[1537])) * Lib.Min(1d, (J.N(dt_313) * 4d))))))));
_ = J.M(J.Get(J.Get(self, N.coreGlow, ref S[1539]), N.scale, ref S[1540]), N.setScalar, ref S[1541], ((J.Gn(self, N.openT, ref S[1543]) > 0d) ? 5d : 0.01d));
_ = J.Set(J.Tmp(out Val t85, J.Get(J.Get(self, N.head, ref S[1544]), N.rotation, ref S[1545])), N.y, ref S[1549], (J.Yn(t85, ref S[1546]) + (J.N(dt_313) * ((J.Gn(self, N.openT, ref S[1548]) > 0d) ? 0.2d : 0.6d))));
if (J.NN(out Val t86, J.Get(J.Get(J.Get(self, N.stem, ref S[1550]), N.material, ref S[1551]), N.emissive, ref S[1552]))) { _ = J.M(t86, N.setHex, ref S[1553], ((J.Gn(self, N.hitT, ref S[1555]) > 0d) ? 5913104d : 0d)); }
_ = J.M(J.Get(J.Get(self, N.obj, ref S[1556]), N.position, ref S[1557]), N.copy, ref S[1558], p_316);
_ = J.M(self, N.touch, ref S[1559], 3.2d, 4d);
return default(Val);
}
public static Val Thornmother_43_waterAt(Val self, Val pos_321, Val r_322) { if (!J.T(J.Get(self, N.awake, ref S[1560]))) { return (Val)(false);
}
Val hs_323 = J.M(self, N.hitSphere, ref S[1561]);
if (((Lib.Hypot((J.Xn(pos_321, ref S[1566]) - J.Xn(hs_323, ref S[1567])), (J.Zn(pos_321, ref S[1568]) - J.Zn(hs_323, ref S[1569]))) > J.N(J.Add((Val)(3.6d), r_322))) || (J.Yn(pos_321, ref S[1572]) > (J.Yn(hs_323, ref S[1573]) + 3d)))) { return (Val)(false);
}
if (J.T(J.Get(self, N.open, ref S[1574]))) { _ = J.M(self, N.hurt, ref S[1575], 1d, pos_321);
return (Val)(true);
}
_ = (J.N(J.Set(self, N.wet, ref S[1577], J.N(J.Get(self, N.wet, ref S[1576])) + 1d)) - 1d);
_ = J.Set(self, N.wetT, ref S[1578], 6d);
_ = M_audio.sfx_20((Val)("splash"), default(Val));
if ((J.N(J.Get(self, N.wet, ref S[1580])) >= 3d)) { _ = J.Set(self, N.openT, ref S[1581], 6.5d);
_ = J.Set(self, N.took, ref S[1582], 0d);
_ = M_audio.sfx_20((Val)("chime"), default(Val));
_ = J.M(J.Get(J.Get(self, N.G, ref S[1583]), N.ui, ref S[1584]), N.banner, ref S[1585], "it blooms", "Now!", "Its heart is open");
_ = M_fx.burst_22(hs_323, J.O(L0, 50d, 16747200d, 6d, 0.8d, 0.5d));
} else { _ = J.M(J.Get(self, N.G, ref S[1586]), N.hintOnce, ref S[1587], "guard-bloom-w", "It drinks it in. Again!", 4d);
}
return (Val)(true);
}
public static Val Thornmother_43_fireAt(Val self, Val pos_324, Val r_325) { if (!J.T(J.Get(self, N.awake, ref S[1588]))) { return (Val)(false);
}
Val hs_326 = J.M(self, N.hitSphere, ref S[1589]);
if (((J.N(J.M(pos_324, N.distanceTo, ref S[1591], hs_326)) > J.N(J.Add((Val)(2.8d), r_325))) && (Lib.Hypot((J.Xn(pos_324, ref S[1596]) - J.Xn(hs_326, ref S[1597])), (J.Zn(pos_324, ref S[1598]) - J.Zn(hs_326, ref S[1599]))) > 3.4d))) { return (Val)(false);
}
if (J.T(J.Get(self, N.open, ref S[1600]))) { _ = J.M(self, N.hurt, ref S[1601], 1d, pos_324);
} else { _ = J.M(self, N.clang, ref S[1602], pos_324);
}
return (Val)(true);
}
public static Val Thornmother_43_pound(Val self, Val p_327) { if (((J.T(J.Get(self, N.awake, ref S[1603])) && J.T(J.Get(self, N.open, ref S[1604]))) && (Lib.Hypot((J.Xn(p_327, ref S[1611]) - J.Xn(J.Get(self, N.pos, ref S[1612]), ref S[1613])), (J.Zn(p_327, ref S[1614]) - J.Zn(J.Get(self, N.pos, ref S[1615]), ref S[1616]))) < 5d))) { _ = J.M(self, N.hurt, ref S[1617], 2d, J.M(J.M(self, N.hitSphere, ref S[1618]), N.clone, ref S[1619]));
}
return default(Val);
}
public static Val Thornmother_43_targets(Val self, Val consider_328, Val wantFire_329, Val wantWater_330) { if (!J.T(J.Get(self, N.awake, ref S[1620]))) { return default(Val);
}
if ((J.T(J.Get(self, N.open, ref S[1621])) || J.T(wantWater_330))) { _ = J.C(consider_328, J.M(J.M(self, N.hitSphere, ref S[1622]), N.clone, ref S[1623]), 0.5d);
}
return default(Val);
}
public static Val Shade_44_ctor(Val self, Val G_331) { _ = Guardian_35_ctor(self, G_331, "moon", "the Pale Shade", "moon", 8d, 4d);
_ = J.Set(self, N.heartKey, ref S[1624], "heart14");
_ = J.Set(self, N.intro, ref S[1625], "Only light makes it solid");
_ = J.Set(self, N.hint, ref S[1626], "It is only a shadow in the dark. Light its lamps and draw it into the light.");
_ = J.Set(self, N.home, ref S[1627], M_world.P_147((Val)("moon"), 0d, 8d, 0d));
_ = J.M(J.Get(self, N.pos, ref S[1628]), N.copy, ref S[1629], J.Get(self, N.home, ref S[1630]));
_ = J.Set(J.Tmp(out Val t87, J.Get(self, N.pos, ref S[1631])), N.y, ref S[1633], (J.Yn(t87, ref S[1632]) + 2d));
_ = J.Set(self, N.shotT, ref S[1634], 3d);
_ = J.Set(self, N.inLight, ref S[1635], 0d);
_ = J.Set(self, N.lingers, ref S[1636], 0d);
_ = J.Set(self, N.ang, ref S[1637], 0d);
{ Val m_332 = M_entities.gloomMat_58(J.O(L12, 1710640d, 789532d, true, true, 0.35d, Three.DoubleSide, 10135807d));
Val q_333 = J.M(M_beasts.BEASTS_24, N.shade, ref S[1638], J.Get(self, N.obj, ref S[1639]), m_332);
_ = J.Set(self, N.body, ref S[1641], J.Get(q_333, N.body, ref S[1640]));
_ = J.Set(self, N.headM, ref S[1643], J.Get(q_333, N.headM, ref S[1642]));
_ = J.Set(self, N.eyes, ref S[1645], J.Get(q_333, N.eyes, ref S[1644]));
}
_ = J.Set(self, N.lamps, ref S[1656], J.M(J.A((-1d), 1d), N.map, ref S[1646], J.F2((_87, s_334, i_335) => { Val q_336 = M_world.P_147((Val)("moon"), (J.N(s_334) * 11d), 4d, 0d);
Val b_337 = J.New((Val)M_entities.Brazier_49, ("shade" + J.S(i_335)), q_336, J.Get(G_331, N.scene, ref S[1647]));
_ = J.Set(J.Get(J.Get(b_337, N.obj, ref S[1650]), N.userData, ref S[1651]), N.level, ref S[1652], "moon");
_ = J.Set(b_337, N.isle, ref S[1653], "moon");
_ = J.M(J.Get(G_331, N.allLamps, ref S[1654]), N.push, ref S[1655], b_337);
return b_337;
})));
_ = J.M(self, N.sleepPose, ref S[1657]);
return default(Val);
}
public static Val Shade_44_sleepPose(Val self) { _ = J.M(J.Get(self, N.pos, ref S[1658]), N.copy, ref S[1659], J.Get(self, N.home, ref S[1660]));
_ = J.Set(J.Get(self, N.pos, ref S[1668]), N.y, ref S[1669], (M_world.groundAt_144(J.Xn(J.Get(self, N.home, ref S[1662]), ref S[1663]), J.Zn(J.Get(self, N.home, ref S[1664]), ref S[1665]), (J.Yn(J.Get(self, N.home, ref S[1666]), ref S[1667]) + 5d)) + 0.5d));
_ = J.M(J.Get(J.Get(self, N.obj, ref S[1670]), N.position, ref S[1671]), N.copy, ref S[1672], J.Get(self, N.pos, ref S[1673]));
_ = J.Set(J.Get(self, N.obj, ref S[1676]), N.visible, ref S[1677], !J.T(J.Get(self, N.dead, ref S[1675])));
_ = J.Set(self, N.inLight, ref S[1678], 0d);
_ = J.Set(self, N.lingers, ref S[1679], 0d);
return default(Val);
}
public static Val Shade_44_litLamp(Val self) { return (J.T(out Val t91, J.M(J.Get(self, N.lamps, ref S[1680]), N.find, ref S[1681], J.F1((_90, l_338) => (J.T(out Val t92, J.Get(l_338, N.lit, ref S[1682])) ? (Val)((Lib.Hypot((J.Xn(J.Get(l_338, N.pos, ref S[1691]), ref S[1692]) - J.Xn(J.Get(self, N.pos, ref S[1693]), ref S[1694])), (J.Zn(J.Get(l_338, N.pos, ref S[1695]), ref S[1696]) - J.Zn(J.Get(self, N.pos, ref S[1697]), ref S[1698]))) < 6.5d)) : t92)))) ? t91 : Val.Null);
}
public static Val Shade_44_get_open(Val self) { return (Val)((J.N(J.Get(self, N.inLight, ref S[1700])) > 0d));
}
public static Val Shade_44_close(Val self) { _ = J.Set(self, N.flee, ref S[1701], 3d);
_ = J.Set(self, N.inLight, ref S[1702], 0d);
_ = M_audio.sfx_20((Val)("thunder"), default(Val));
return default(Val);
}
public static Val Shade_44_hitSphere(Val self) { return J.M(v3b_31, N.set, ref S[1703], J.X(J.Get(self, N.pos, ref S[1704]), ref S[1705]), (J.Yn(J.Get(self, N.pos, ref S[1706]), ref S[1707]) + 4d), J.Z(J.Get(self, N.pos, ref S[1708]), ref S[1709]));
}
public static Val Shade_44_update(Val self, Val dt_339) { { Arr t93 = J.It(J.Get(self, N.lamps, ref S[1710])); for (int it93 = 0; it93 < t93.n; it93++) { Val l_351 = t93.a[it93];
{ _ = J.M(l_351, N.update, ref S[1711], dt_339, J.Get(self, N.G, ref S[1712]));
} } }
if (!J.T(J.M(self, N.tick, ref S[1713], dt_339))) { return default(Val);
}
Val G_340 = J.Get(self, N.G, ref S[1714]);
Val pl_341 = J.Get(G_340, N.player, ref S[1715]);
Val p_342 = J.Get(self, N.pos, ref S[1716]);
double dx_343 = (J.Xn(J.Get(pl_341, N.pos, ref S[1717]), ref S[1718]) - J.Xn(p_342, ref S[1719]));
double dz_344 = (J.Zn(J.Get(pl_341, N.pos, ref S[1720]), ref S[1721]) - J.Zn(p_342, ref S[1722]));
double d_345 = (J.T(out double t94, Lib.Hypot(dx_343, dz_344)) ? t94 : 1d);
_ = J.Set(self, N.ang, ref S[1724], (J.Gn(self, N.ang, ref S[1723]) + (J.N(dt_339) * 0.6d)));
double sp_346 = ((J.Gn(self, N.flee, ref S[1726]) > 0d) ? (-5d) : ((d_345 > 6d) ? 3.6d : 1d));
_ = J.Set(self, N.flee, ref S[1728], ((J.T(out double t95, J.Gn(self, N.flee, ref S[1727])) ? t95 : 0d) - J.N(dt_339)));
_ = J.Set(p_342, N.x, ref S[1731], (J.Xn(p_342, ref S[1729]) + ((((dx_343 / d_345) * sp_346) + (Lib.Cos(J.Gn(self, N.ang, ref S[1730])) * 1.2d)) * J.N(dt_339))));
_ = J.Set(p_342, N.z, ref S[1734], (J.Zn(p_342, ref S[1732]) + ((((dz_344 / d_345) * sp_346) + (Lib.Sin(J.Gn(self, N.ang, ref S[1733])) * 1.2d)) * J.N(dt_339))));
double hp_347 = Lib.Hypot((J.Xn(p_342, ref S[1735]) - J.Xn(J.Get(self, N.home, ref S[1736]), ref S[1737])), (J.Zn(p_342, ref S[1738]) - J.Zn(J.Get(self, N.home, ref S[1739]), ref S[1740])));
if ((hp_347 > 20d)) { _ = J.Set(p_342, N.x, ref S[1746], (J.Xn(J.Get(self, N.home, ref S[1741]), ref S[1742]) + (((J.Xn(p_342, ref S[1743]) - J.Xn(J.Get(self, N.home, ref S[1744]), ref S[1745])) * 20d) / hp_347)));
_ = J.Set(p_342, N.z, ref S[1752], (J.Zn(J.Get(self, N.home, ref S[1747]), ref S[1748]) + (((J.Zn(p_342, ref S[1749]) - J.Zn(J.Get(self, N.home, ref S[1750]), ref S[1751])) * 20d) / hp_347)));
}
double gy_348 = M_world.groundAt_144(J.Xn(p_342, ref S[1753]), J.Zn(p_342, ref S[1754]), (J.Yn(p_342, ref S[1755]) + 5d));
_ = J.Set(p_342, N.y, ref S[1760], (J.Yn(p_342, ref S[1756]) + ((((gy_348 == (-double.PositiveInfinity)) ? J.Yn(p_342, ref S[1757]) : ((gy_348 + 0.5d) + (Lib.Sin((J.N(J.Get(self, N.t, ref S[1758])) * 2d)) * 0.3d))) - J.Yn(p_342, ref S[1759])) * Lib.Min(1d, (J.N(dt_339) * 3d)))));
Val L_349 = ((J.Gn(self, N.flee, ref S[1762]) > 0d) ? Val.Null : J.M(self, N.litLamp, ref S[1763]));
if (J.T(L_349)) { if ((J.N(J.Get(self, N.inLight, ref S[1765])) <= 0d)) { _ = J.Set(self, N.took, ref S[1766], 0d);
}
_ = J.Set(self, N.inLight, ref S[1767], 0.3d);
if ((J.N(J.Set(self, N.lingers, ref S[1771], J.Add(J.Get(self, N.lingers, ref S[1770]), dt_339))) > 5d)) { _ = J.M(L_349, N.snuff, ref S[1772]);
_ = J.Set(self, N.lingers, ref S[1773], 0d);
_ = M_audio.sfx_20((Val)("burn"), default(Val));
_ = J.M(G_340, N.hintOnce, ref S[1774], "guard-moon-snuff", "It smothered the lamp. Light it again.", 5d);
}
} else { _ = J.Set(self, N.inLight, ref S[1776], (J.N(J.Get(self, N.inLight, ref S[1775])) - J.N(dt_339)));
_ = J.Set(self, N.lingers, ref S[1778], Lib.Max(0d, (J.N(J.Get(self, N.lingers, ref S[1777])) - J.N(dt_339))));
}
if ((J.Set(self, N.shotT, ref S[1782], (J.Gn(self, N.shotT, ref S[1781]) - J.N(dt_339))) <= 0d)) { _ = J.Set(self, N.shotT, ref S[1784], (J.T(J.Get(self, N.open, ref S[1783])) ? 3.4d : 2.4d));
_ = J.M(self, N.shoot, ref S[1785], J.M(J.M(self, N.hitSphere, ref S[1786]), N.clone, ref S[1787]), J.M(v3_30, N.set, ref S[1788], (J.Xn(J.Get(pl_341, N.pos, ref S[1789]), ref S[1790]) + (J.Xn(J.Get(pl_341, N.vel, ref S[1791]), ref S[1792]) * 0.4d)), (J.Yn(J.Get(pl_341, N.pos, ref S[1793]), ref S[1794]) + 1d), (J.Zn(J.Get(pl_341, N.pos, ref S[1795]), ref S[1796]) + (J.Zn(J.Get(pl_341, N.vel, ref S[1797]), ref S[1798]) * 0.4d))), 12d, 9075455d);
}
double op_350 = (J.T(J.Get(self, N.open, ref S[1799])) ? 0.95d : 0.35d);
_ = J.Set(J.Tmp(out Val t96, J.Get(J.Get(self, N.body, ref S[1800]), N.material, ref S[1801])), N.opacity, ref S[1806], J.Add(J.Get(t96, N.opacity, ref S[1802]), (Val)(((op_350 - J.N(J.Get(J.Get(J.Get(self, N.body, ref S[1803]), N.material, ref S[1804]), N.opacity, ref S[1805]))) * Lib.Min(1d, (J.N(dt_339) * 5d))))));
_ = J.Set(J.Get(J.Get(self, N.headM, ref S[1812]), N.material, ref S[1813]), N.opacity, ref S[1814], J.Get(J.Get(J.Get(self, N.body, ref S[1809]), N.material, ref S[1810]), N.opacity, ref S[1811]));
_ = J.M(J.Get(J.Get(J.Get(self, N.body, ref S[1815]), N.material, ref S[1816]), N.color, ref S[1817]), N.setHex, ref S[1818], (J.T(J.Get(self, N.open, ref S[1819])) ? ((J.Gn(self, N.hitT, ref S[1821]) > 0d) ? 13158655d : 6974120d) : 1710640d));
_ = J.M(J.Get(J.Get(J.Get(self, N.headM, ref S[1822]), N.material, ref S[1823]), N.color, ref S[1824]), N.copy, ref S[1825], J.Get(J.Get(J.Get(self, N.body, ref S[1826]), N.material, ref S[1827]), N.color, ref S[1828]));
_ = J.M(J.Get(J.Get(self, N.obj, ref S[1829]), N.position, ref S[1830]), N.copy, ref S[1831], p_342);
_ = J.Set(J.Get(J.Get(self, N.obj, ref S[1834]), N.rotation, ref S[1835]), N.y, ref S[1836], Lib.Atan2(dx_343, dz_344));
if (J.T(J.Get(self, N.open, ref S[1837]))) { _ = J.M(self, N.touch, ref S[1838], 1.6d, 6d);
}
return default(Val);
}
public static Val Shade_44_hitAny(Val self, Val pos_352, Val r_353, Val n_354) { if (!J.T(J.Get(self, N.awake, ref S[1839]))) { return (Val)(false);
}
if ((J.N(J.M(pos_352, N.distanceTo, ref S[1842], J.M(self, N.hitSphere, ref S[1843]))) > J.N(J.Add((Val)(2.6d), r_353)))) { return (Val)(false);
}
if (J.T(J.Get(self, N.open, ref S[1844]))) { _ = J.M(self, N.hurt, ref S[1845], n_354, pos_352);
return (Val)(true);
}
_ = J.M(J.Get(self, N.G, ref S[1846]), N.hintOnce, ref S[1847], ("guard-" + J.S(J.Get(self, N.id, ref S[1848]))), J.Get(self, N.hint, ref S[1849]), 8d);
return (Val)(false);
}
public static Val Shade_44_fireAt(Val self, Val pos_355, Val r_356) { bool hit_357 = false;
if (J.Eq(J.Get(J.Get(self, N.G, ref S[1850]), N.level, ref S[1851]), (Val)("moon"))) { { Arr t99 = J.It(J.Get(self, N.lamps, ref S[1852])); for (int it99 = 0; it99 < t99.n; it99++) { Val l_358 = t99.a[it99];
{ if ((!J.T(J.Get(l_358, N.lit, ref S[1853])) && (J.N(J.M(J.Get(l_358, N.top, ref S[1856]), N.distanceTo, ref S[1857], pos_355)) < J.N(J.Add(r_356, (Val)(1.6d)))))) { _ = J.M(l_358, N.light, ref S[1858], J.Get(self, N.G, ref S[1859]), true);
_ = J.Set(l_358, N.grow, ref S[1860], 0d);
_ = M_audio.sfx_20((Val)("brazier"), default(Val));
_ = (hit_357 = true);
}
} } }
}
return (J.T(out Val t100, J.M(self, N.hitAny, ref S[1861], pos_355, r_356, 1d)) ? t100 : (Val)(hit_357));
}
public static Val Shade_44_waterAt(Val self, Val pos_359, Val r_360) { return J.M(self, N.hitAny, ref S[1862], pos_359, r_360, 1d);
}
public static Val Shade_44_gust(Val self, Val pl_361, Val f_362) { if (!J.T(J.Get(self, N.awake, ref S[1863]))) { return default(Val);
}
double dx_363 = (J.Xn(J.Get(self, N.pos, ref S[1864]), ref S[1865]) - J.Xn(J.Get(pl_361, N.pos, ref S[1866]), ref S[1867]));
double dz_364 = (J.Zn(J.Get(self, N.pos, ref S[1868]), ref S[1869]) - J.Zn(J.Get(pl_361, N.pos, ref S[1870]), ref S[1871]));
double d_365 = (J.T(out double t101, Lib.Hypot(dx_363, dz_364)) ? t101 : 1d);
if (((d_365 < 11d) && ((((dx_363 * J.Xn(f_362, ref S[1874])) + (dz_364 * J.Zn(f_362, ref S[1875]))) / d_365) > 0.6d))) { if (J.T(J.Get(self, N.open, ref S[1876]))) { _ = J.M(self, N.hurt, ref S[1877], 1d, J.M(J.M(self, N.hitSphere, ref S[1878]), N.clone, ref S[1879]));
} else { _ = J.Set(J.Tmp(out Val t102, J.Get(self, N.pos, ref S[1880])), N.x, ref S[1883], (J.Xn(t102, ref S[1881]) + (J.Xn(f_362, ref S[1882]) * 4d)));
_ = J.Set(J.Tmp(out Val t103, J.Get(self, N.pos, ref S[1884])), N.z, ref S[1887], (J.Zn(t103, ref S[1885]) + (J.Zn(f_362, ref S[1886]) * 4d)));
_ = M_audio.sfx_20((Val)("gust"), default(Val));
}
}
return default(Val);
}
public static Val Shade_44_pound(Val self, Val p_366) { if (((J.T(J.Get(self, N.awake, ref S[1888])) && J.T(J.Get(self, N.open, ref S[1889]))) && (Lib.Hypot((J.Xn(p_366, ref S[1896]) - J.Xn(J.Get(self, N.pos, ref S[1897]), ref S[1898])), (J.Zn(p_366, ref S[1899]) - J.Zn(J.Get(self, N.pos, ref S[1900]), ref S[1901]))) < 4.5d))) { _ = J.M(self, N.hurt, ref S[1902], 2d, J.M(J.M(self, N.hitSphere, ref S[1903]), N.clone, ref S[1904]));
}
return default(Val);
}
public static Val Shade_44_targets(Val self, Val consider_367, Val wantFire_368) { if (!J.Eq(J.Get(J.Get(self, N.G, ref S[1905]), N.level, ref S[1906]), (Val)("moon"))) { return default(Val);
}
if (J.T(wantFire_368)) { { Arr t104 = J.It(J.Get(self, N.lamps, ref S[1907])); for (int it104 = 0; it104 < t104.n; it104++) { Val l_369 = t104.a[it104];
{ if ((!J.T(J.Get(l_369, N.lit, ref S[1908])) && (J.T(J.Get(self, N.awake, ref S[1909])) || J.T(J.Get(J.Get(J.Get(self, N.G, ref S[1910]), N.state, ref S[1911]), N.heart14, ref S[1912]))))) { _ = J.C(consider_367, J.Get(l_369, N.top, ref S[1913]), 0.25d);
}
} } }
}
if ((J.T(J.Get(self, N.awake, ref S[1914])) && J.T(J.Get(self, N.open, ref S[1915])))) { _ = J.C(consider_367, J.M(J.M(self, N.hitSphere, ref S[1916]), N.clone, ref S[1917]), 0.5d);
}
return default(Val);
}
public static Val Sandwyrm_45_ctor(Val self, Val G_370) { _ = Guardian_35_ctor(self, G_370, "dune", "the Sandwyrm", "dune", 8d, 4d);
_ = J.Set(self, N.heartKey, ref S[1918], "heart15");
_ = J.Set(self, N.intro, ref S[1919], "Wet sand holds it");
_ = J.Set(self, N.hint, ref S[1920], "It is under the sand. Water its mound and the sand will hold it.");
_ = J.Set(self, N.home, ref S[1921], M_world.P_147((Val)("dune"), 0d, (-12d), 0d));
_ = J.M(J.Get(self, N.pos, ref S[1922]), N.copy, ref S[1923], J.Get(self, N.home, ref S[1924]));
_ = J.Set(self, N.mode, ref S[1925], "swim");
_ = J.Set(self, N.modeT, ref S[1926], 3d);
_ = J.Set(self, N.stuck, ref S[1927], 0d);
_ = J.Set(self, N.shotT, ref S[1928], 2d);
Val hide_371 = M_beasts.skin_7(J.O(L13, 2101256d));
Val sand_372 = M_shaders.patchLit_16((Val)new Three.MeshLambertMaterial(J.O(L11, 14727288d, true)));
Val g_373 = J.Get(self, N.obj, ref S[1929]);
_ = J.Set(self, N.mound, ref S[1930], (Val)new Three.Mesh((Val)new Three.SphereGeometry(2.4d, 12d, 6d, 0d, 6.283d, 0d, 1.4d), sand_372));
_ = J.Set(J.Get(J.Get(self, N.mound, ref S[1933]), N.scale, ref S[1934]), N.y, ref S[1935], 0.5d);
_ = J.M(g_373, N.add, ref S[1936], J.Get(self, N.mound, ref S[1937]));
_ = J.Set(self, N.body, ref S[1938], (Val)new Three.Group());
_ = J.M(g_373, N.add, ref S[1939], J.Get(self, N.body, ref S[1940]));
_ = J.Set(self, N.hide, ref S[1941], hide_371);
Val t106 = J.M(M_beasts.BEASTS_24, N.wyrm, ref S[1942], J.Get(self, N.body, ref S[1943]), hide_371);
Val head_374 = J.Get(t106, N.head, ref S[1944]);
_ = J.Set(self, N.head, ref S[1945], head_374);
_ = J.Set(self, N.rise, ref S[1946], 0d);
_ = J.M(self, N.sleepPose, ref S[1947]);
return default(Val);
}
public static Val Sandwyrm_45_sleepPose(Val self) { _ = J.M(J.Get(self, N.pos, ref S[1948]), N.copy, ref S[1949], J.Get(self, N.home, ref S[1950]));
_ = J.Set(J.Get(self, N.pos, ref S[1958]), N.y, ref S[1959], M_world.groundAt_144(J.Xn(J.Get(self, N.home, ref S[1952]), ref S[1953]), J.Zn(J.Get(self, N.home, ref S[1954]), ref S[1955]), (J.Yn(J.Get(self, N.home, ref S[1956]), ref S[1957]) + 5d)));
_ = J.Set(self, N.mode, ref S[1960], "swim");
_ = J.Set(self, N.stuck, ref S[1961], 0d);
_ = J.Set(self, N.rise, ref S[1962], 0d);
_ = J.M(J.Get(J.Get(self, N.obj, ref S[1963]), N.position, ref S[1964]), N.copy, ref S[1965], J.Get(self, N.pos, ref S[1966]));
_ = J.Set(J.Get(J.Get(self, N.body, ref S[1969]), N.position, ref S[1970]), N.y, ref S[1971], (-7d));
_ = J.Set(J.Get(self, N.obj, ref S[1974]), N.visible, ref S[1975], !J.T(J.Get(self, N.dead, ref S[1973])));
return default(Val);
}
public static Val Sandwyrm_45_get_open(Val self) { return (Val)((J.N(J.Get(self, N.stuck, ref S[1977])) > 0d));
}
public static Val Sandwyrm_45_close(Val self) { _ = J.Set(self, N.stuck, ref S[1979], Lib.Min(J.N(J.Get(self, N.stuck, ref S[1978])), 0.4d));
return default(Val);
}
public static Val Sandwyrm_45_hitSphere(Val self) { return J.M(v3b_31, N.set, ref S[1980], J.X(J.Get(self, N.pos, ref S[1981]), ref S[1982]), ((J.Yn(J.Get(self, N.pos, ref S[1983]), ref S[1984]) + (J.Gn(self, N.rise, ref S[1985]) * 4d)) + 1d), J.Z(J.Get(self, N.pos, ref S[1986]), ref S[1987]));
}
public static Val Sandwyrm_45_update(Val self, Val dt_375) { if (!J.T(J.M(self, N.tick, ref S[1988], dt_375))) { return default(Val);
}
Val G_376 = J.Get(self, N.G, ref S[1989]);
Val pl_377 = J.Get(G_376, N.player, ref S[1990]);
Val p_378 = J.Get(self, N.pos, ref S[1991]);
double dx_379 = (J.Xn(J.Get(pl_377, N.pos, ref S[1992]), ref S[1993]) - J.Xn(p_378, ref S[1994]));
double dz_380 = (J.Zn(J.Get(pl_377, N.pos, ref S[1995]), ref S[1996]) - J.Zn(p_378, ref S[1997]));
double d_381 = (J.T(out double t110, Lib.Hypot(dx_379, dz_380)) ? t110 : 1d);
double want_382 = 0d;
if ((J.N(J.Get(self, N.stuck, ref S[1999])) > 0d)) { _ = J.Set(self, N.stuck, ref S[2001], (J.N(J.Get(self, N.stuck, ref S[2000])) - J.N(dt_375)));
_ = (want_382 = 0.6d);
if ((J.N(J.Get(self, N.stuck, ref S[2003])) <= 0d)) { _ = J.Set(self, N.mode, ref S[2004], "swim");
_ = J.Set(self, N.modeT, ref S[2005], 2d);
_ = J.M(self, N.ringOut, ref S[2006], p_378, 14725232d, 8d);
_ = M_audio.sfx_20((Val)("burn"), default(Val));
}
} else if (J.Eq(J.Get(self, N.mode, ref S[2007]), (Val)("swim"))) { _ = (want_382 = 0d);
double sp_384 = (6.5d * J.N(dt_375));
_ = J.Set(p_378, N.x, ref S[2009], (J.Xn(p_378, ref S[2008]) + ((dx_379 / d_381) * sp_384)));
_ = J.Set(p_378, N.z, ref S[2011], (J.Zn(p_378, ref S[2010]) + ((dz_380 / d_381) * sp_384)));
if ((Lib.Random() < (J.N(dt_375) * 30d))) { _ = M_fx.spawn_19(J.M(v3_30, N.set, ref S[2012], (J.Xn(p_378, ref S[2013]) + ((Lib.Random() - 0.5d) * 2d)), (J.Yn(p_378, ref S[2014]) + 0.4d), (J.Zn(p_378, ref S[2015]) + ((Lib.Random() - 0.5d) * 2d))), J.O(L5, 0d, 2d, 0d), J.O(L6, 14729344d, 0.6d, 0.4d));
}
if (((J.Set(self, N.modeT, ref S[2019], (J.Gn(self, N.modeT, ref S[2018]) - J.N(dt_375))) <= 0d) && (d_381 < 7d))) { _ = J.Set(self, N.mode, ref S[2020], "up");
_ = J.Set(self, N.modeT, ref S[2021], 2.6d);
_ = M_audio.sfx_20((Val)("thunder"), default(Val));
_ = J.M(G_376, N.shake, ref S[2022], 0.4d);
_ = J.M(self, N.ringOut, ref S[2023], p_378, 14725232d, 10d);
}
} else { _ = (want_382 = 1d);
if ((J.Set(self, N.shotT, ref S[2027], (J.Gn(self, N.shotT, ref S[2026]) - J.N(dt_375))) <= 0d)) { _ = J.Set(self, N.shotT, ref S[2028], 1.1d);
_ = J.M(self, N.shoot, ref S[2029], J.M(J.M(J.Get(self, N.head, ref S[2030]), N.getWorldPosition, ref S[2031], v3_30), N.clone, ref S[2032]), J.M(J.M(v3b_31, N.set, ref S[2033], J.X(J.Get(pl_377, N.pos, ref S[2034]), ref S[2035]), (J.Yn(J.Get(pl_377, N.pos, ref S[2036]), ref S[2037]) + 1d), J.Z(J.Get(pl_377, N.pos, ref S[2038]), ref S[2039])), N.clone, ref S[2040]), 12d, 14196816d, 0.6d);
}
if ((J.Set(self, N.modeT, ref S[2044], (J.Gn(self, N.modeT, ref S[2043]) - J.N(dt_375))) <= 0d)) { _ = J.Set(self, N.mode, ref S[2045], "swim");
_ = J.Set(self, N.modeT, ref S[2046], (3d + (Lib.Random() * 2d)));
}
}

double hp_383 = Lib.Hypot((J.Xn(p_378, ref S[2047]) - J.Xn(J.Get(self, N.home, ref S[2048]), ref S[2049])), (J.Zn(p_378, ref S[2050]) - J.Zn(J.Get(self, N.home, ref S[2051]), ref S[2052])));
if ((hp_383 > 24d)) { _ = J.Set(p_378, N.x, ref S[2058], (J.Xn(J.Get(self, N.home, ref S[2053]), ref S[2054]) + (((J.Xn(p_378, ref S[2055]) - J.Xn(J.Get(self, N.home, ref S[2056]), ref S[2057])) * 24d) / hp_383)));
_ = J.Set(p_378, N.z, ref S[2064], (J.Zn(J.Get(self, N.home, ref S[2059]), ref S[2060]) + (((J.Zn(p_378, ref S[2061]) - J.Zn(J.Get(self, N.home, ref S[2062]), ref S[2063])) * 24d) / hp_383)));
}
_ = J.Set(p_378, N.y, ref S[2068], M_world.groundAt_144(J.Xn(p_378, ref S[2065]), J.Zn(p_378, ref S[2066]), (J.Yn(p_378, ref S[2067]) + 5d)));
_ = J.Set(self, N.rise, ref S[2071], (J.Gn(self, N.rise, ref S[2069]) + ((want_382 - J.Gn(self, N.rise, ref S[2070])) * Lib.Min(1d, (J.N(dt_375) * 5d)))));
_ = J.Set(J.Get(J.Get(self, N.body, ref S[2075]), N.position, ref S[2076]), N.y, ref S[2077], ((-7d) + (J.Gn(self, N.rise, ref S[2074]) * 7d)));
_ = J.Set(J.Get(J.Get(self, N.body, ref S[2080]), N.rotation, ref S[2081]), N.y, ref S[2082], Lib.Atan2(dx_379, dz_380));
_ = J.Set(J.Get(J.Get(self, N.body, ref S[2088]), N.rotation, ref S[2089]), N.z, ref S[2090], ((J.N(J.Get(self, N.stuck, ref S[2086])) > 0d) ? (Lib.Sin((J.N(J.Get(self, N.t, ref S[2087])) * 20d)) * 0.05d) : 0d));
_ = J.M(J.Get(J.Get(self, N.hide, ref S[2091]), N.emissive, ref S[2092]), N.setHex, ref S[2093], ((J.Gn(self, N.hitT, ref S[2095]) > 0d) ? 9062928d : ((J.N(J.Get(self, N.stuck, ref S[2097])) > 0d) ? 3811848d : 2101256d)));
_ = J.M(J.Get(J.Get(self, N.mound, ref S[2098]), N.scale, ref S[2099]), N.set, ref S[2100], 1d, (0.5d + (J.Gn(self, N.rise, ref S[2101]) * 0.2d)), 1d);
_ = J.M(J.Get(J.Get(J.Get(self, N.mound, ref S[2102]), N.material, ref S[2103]), N.color, ref S[2104]), N.setHex, ref S[2105], ((J.N(J.Get(self, N.stuck, ref S[2107])) > 0d) ? 8018488d : 14727288d));
_ = J.M(J.Get(J.Get(self, N.obj, ref S[2108]), N.position, ref S[2109]), N.copy, ref S[2110], p_378);
if ((J.Gn(self, N.rise, ref S[2112]) > 0.4d)) { _ = J.M(self, N.touch, ref S[2113], 2.2d, 7d);
}
return default(Val);
}
public static Val Sandwyrm_45_waterAt(Val self, Val pos_385, Val r_386) { if (!J.T(J.Get(self, N.awake, ref S[2114]))) { return (Val)(false);
}
if (((Lib.Hypot((J.Xn(pos_385, ref S[2121]) - J.Xn(J.Get(self, N.pos, ref S[2122]), ref S[2123])), (J.Zn(pos_385, ref S[2124]) - J.Zn(J.Get(self, N.pos, ref S[2125]), ref S[2126]))) > J.N(J.Add((Val)(3d), r_386))) || (J.Yn(pos_385, ref S[2131]) > ((J.Yn(J.Get(self, N.pos, ref S[2132]), ref S[2133]) + 3d) + (J.Gn(self, N.rise, ref S[2134]) * 6d))))) { return (Val)(false);
}
if (J.T(J.Get(self, N.open, ref S[2135]))) { _ = J.M(self, N.hurt, ref S[2136], 1d, pos_385);
return (Val)(true);
}
_ = J.Set(self, N.stuck, ref S[2137], 6.5d);
_ = J.Set(self, N.took, ref S[2138], 0d);
_ = J.Set(self, N.mode, ref S[2139], "stuck");
_ = M_audio.sfx_20((Val)("splash"), default(Val));
_ = M_audio.sfx_20((Val)("clang"), default(Val));
_ = J.M(J.Get(J.Get(self, N.G, ref S[2140]), N.ui, ref S[2141]), N.banner, ref S[2142], "the sand sets", "Now!", "It is stuck fast");
return (Val)(true);
}
public static Val Sandwyrm_45_fireAt(Val self, Val pos_387, Val r_388) { if (!J.T(J.Get(self, N.awake, ref S[2143]))) { return (Val)(false);
}
if ((J.N(J.M(pos_387, N.distanceTo, ref S[2146], J.M(self, N.hitSphere, ref S[2147]))) > J.N(J.Add((Val)(2.6d), r_388)))) { return (Val)(false);
}
if (J.T(J.Get(self, N.open, ref S[2148]))) { _ = J.M(self, N.hurt, ref S[2149], 1d, pos_387);
} else { _ = J.M(self, N.clang, ref S[2150], pos_387);
}
return (Val)(true);
}
public static Val Sandwyrm_45_gust(Val self, Val pl_389, Val f_390) { if ((!J.T(J.Get(self, N.awake, ref S[2151])) || !J.T(J.Get(self, N.open, ref S[2152])))) { return default(Val);
}
double dx_391 = (J.Xn(J.Get(self, N.pos, ref S[2153]), ref S[2154]) - J.Xn(J.Get(pl_389, N.pos, ref S[2155]), ref S[2156]));
double dz_392 = (J.Zn(J.Get(self, N.pos, ref S[2157]), ref S[2158]) - J.Zn(J.Get(pl_389, N.pos, ref S[2159]), ref S[2160]));
double d_393 = (J.T(out double t114, Lib.Hypot(dx_391, dz_392)) ? t114 : 1d);
if (((d_393 < 11d) && ((((dx_391 * J.Xn(f_390, ref S[2163])) + (dz_392 * J.Zn(f_390, ref S[2164]))) / d_393) > 0.6d))) { _ = J.M(self, N.hurt, ref S[2165], 1d, J.M(J.M(self, N.hitSphere, ref S[2166]), N.clone, ref S[2167]));
}
return default(Val);
}
public static Val Sandwyrm_45_pound(Val self, Val p_394) { if (((J.T(J.Get(self, N.awake, ref S[2168])) && J.T(J.Get(self, N.open, ref S[2169]))) && (Lib.Hypot((J.Xn(p_394, ref S[2176]) - J.Xn(J.Get(self, N.pos, ref S[2177]), ref S[2178])), (J.Zn(p_394, ref S[2179]) - J.Zn(J.Get(self, N.pos, ref S[2180]), ref S[2181]))) < 4.5d))) { _ = J.M(self, N.hurt, ref S[2182], 2d, J.M(J.M(self, N.hitSphere, ref S[2183]), N.clone, ref S[2184]));
}
return default(Val);
}
public static Val Sandwyrm_45_targets(Val self, Val consider_395, Val wantFire_396, Val wantWater_397) { if (!J.T(J.Get(self, N.awake, ref S[2185]))) { return default(Val);
}
if ((J.T(J.Get(self, N.open, ref S[2186])) || J.T(wantWater_397))) { _ = J.C(consider_395, J.M(J.M(J.M(self, N.hitSphere, ref S[2187]), N.clone, ref S[2188]), N.setY, ref S[2189], ((J.Yn(J.Get(self, N.pos, ref S[2190]), ref S[2191]) + 0.6d) + (J.Gn(self, N.rise, ref S[2192]) * 3d))), 0.5d);
}
return default(Val);
}
public static Val Thunderhawk_46_ctor(Val self, Val G_398) { _ = Guardian_35_ctor(self, G_398, "storm", "the Thunderhawk", "storm", 8d, 4d);
_ = J.Set(self, N.heartKey, ref S[2193], "heart16");
_ = J.Set(self, N.intro, ref S[2194], "It hungers for lightning");
_ = J.Set(self, N.hint, ref S[2195], "Its feathers turn every hit. It drinks lightning: soak a cloud three times and see what it does.");
_ = J.Set(self, N.home, ref S[2196], M_world.P_147((Val)("storm"), 0d, (-8d), 0d));
_ = J.M(J.Get(self, N.pos, ref S[2197]), N.copy, ref S[2198], J.Get(self, N.home, ref S[2199]));
_ = J.Set(self, N.mode, ref S[2200], "fly");
_ = J.Set(self, N.down, ref S[2201], 0d);
_ = J.Set(self, N.shotT, ref S[2202], 2d);
_ = J.Set(self, N.ang, ref S[2203], 0d);
_ = J.Set(self, N.target, ref S[2204], Val.Null);
_ = J.Set(self, N.mat, ref S[2205], M_beasts.skin_7(J.O(L10, 15002367d, 659488d)));
Val g_399 = J.Set(self, N.bird, ref S[2206], (Val)new Three.Group());
_ = J.M(J.Get(self, N.obj, ref S[2207]), N.add, ref S[2208], g_399);
_ = J.Set(self, N.wings, ref S[2212], J.Get(J.M(M_beasts.BEASTS_24, N.hawk, ref S[2209], g_399, J.Get(self, N.mat, ref S[2210])), N.wings, ref S[2211]));
_ = J.Set(self, N.spark, ref S[2213], M_fx.glowSprite_24((Val)(12572927d), 0.01d, 0.9d));
_ = J.M(g_399, N.add, ref S[2214], J.Get(self, N.spark, ref S[2215]));
_ = J.M(self, N.sleepPose, ref S[2216]);
return default(Val);
}
public static Val Thunderhawk_46_sleepPose(Val self) { _ = J.M(J.Get(self, N.pos, ref S[2217]), N.copy, ref S[2218], J.Get(self, N.home, ref S[2219]));
_ = J.Set(J.Get(self, N.pos, ref S[2227]), N.y, ref S[2228], (M_world.groundAt_144(J.Xn(J.Get(self, N.home, ref S[2221]), ref S[2222]), J.Zn(J.Get(self, N.home, ref S[2223]), ref S[2224]), (J.Yn(J.Get(self, N.home, ref S[2225]), ref S[2226]) + 5d)) + 0.9d));
_ = J.Set(self, N.mode, ref S[2229], "fly");
_ = J.Set(self, N.down, ref S[2230], 0d);
_ = J.M(J.Get(J.Get(self, N.obj, ref S[2231]), N.position, ref S[2232]), N.copy, ref S[2233], J.Get(self, N.pos, ref S[2234]));
_ = J.M(J.Get(J.Get(self, N.bird, ref S[2235]), N.rotation, ref S[2236]), N.set, ref S[2237], 0d, 0d, 0d);
_ = J.M(J.Get(self, N.wings, ref S[2238]), N.forEach, ref S[2239], J.F1((_114, w_400) => (Val)(J.Set(J.Get(w_400, N.rotation, ref S[2242]), N.z, ref S[2243], ((-J.N(J.Get(w_400, N.sd, ref S[2241]))) * 0.3d)))));
_ = J.Set(J.Get(self, N.obj, ref S[2246]), N.visible, ref S[2247], !J.T(J.Get(self, N.dead, ref S[2245])));
return default(Val);
}
public static Val Thunderhawk_46_get_open(Val self) { return (Val)((J.N(J.Get(self, N.down, ref S[2249])) > 0d));
}
public static Val Thunderhawk_46_close(Val self) { _ = J.Set(self, N.down, ref S[2251], Lib.Min(J.N(J.Get(self, N.down, ref S[2250])), 0.5d));
return default(Val);
}
public static Val Thunderhawk_46_hitSphere(Val self) { return J.M(v3b_31, N.set, ref S[2252], J.X(J.Get(self, N.pos, ref S[2253]), ref S[2254]), (J.Yn(J.Get(self, N.pos, ref S[2255]), ref S[2256]) + 0.4d), J.Z(J.Get(self, N.pos, ref S[2257]), ref S[2258]));
}
public static Val Thunderhawk_46_update(Val self, Val dt_401) { Val p_404 = default(Val);
double flap_406 = default(double);
if (!J.T(J.M(self, N.tick, ref S[2259], dt_401))) { return default(Val);
}
Val G_402 = J.Get(self, N.G, ref S[2260]);
Val pl_403 = J.Get(G_402, N.player, ref S[2261]);
p_404 = J.Get(self, N.pos, ref S[2262]);
Val S_405 = J.Get(G_402, N.storm, ref S[2263]);
flap_406 = 6d;
if ((J.N(J.Get(self, N.down, ref S[2265])) > 0d)) { _ = J.Set(self, N.down, ref S[2267], (J.N(J.Get(self, N.down, ref S[2266])) - J.N(dt_401)));
_ = (flap_406 = 0d);
double gy_408 = M_world.groundAt_144(J.Xn(p_404, ref S[2268]), J.Zn(p_404, ref S[2269]), (J.Yn(p_404, ref S[2270]) + 2d));
_ = J.Set(p_404, N.y, ref S[2272], Lib.Max((gy_408 + 0.9d), (J.Yn(p_404, ref S[2271]) - (14d * J.N(dt_401)))));
_ = J.Set(J.Get(J.Get(self, N.bird, ref S[2275]), N.rotation, ref S[2276]), N.z, ref S[2277], 0.9d);
if ((J.N(J.Get(self, N.down, ref S[2279])) <= 0d)) { _ = J.Set(self, N.mode, ref S[2280], "fly");
_ = M_audio.sfx_20((Val)("gust"), default(Val));
_ = J.M(self, N.ringOut, ref S[2281], p_404, 12572927d, 9d);
}
} else { _ = J.Set(J.Tmp(out Val t119, J.Get(J.Get(self, N.bird, ref S[2282]), N.rotation, ref S[2283])), N.z, ref S[2285], (J.Zn(t119, ref S[2284]) * 0.9d));
Val tc_409 = (J.NN(out Val t120, S_405) ? J.At(J.M(J.M(J.Get(t120, N.clouds, ref S[2286]), N.filter, ref S[2287], J.F1((_119, c_410) => (Val)(((J.Gn(c_410, N.thunder, ref S[2289]) > 0d) && (Lib.Hypot((J.Xn(J.Get(c_410, N.pos, ref S[2298]), ref S[2299]) - J.Xn(J.Get(self, N.home, ref S[2300]), ref S[2301])), (J.Zn(J.Get(c_410, N.pos, ref S[2302]), ref S[2303]) - J.Zn(J.Get(self, N.home, ref S[2304]), ref S[2305]))) < 40d))))), N.sort, ref S[2306], J.F2((_120, a_411, b_412) => (Val)((J.N(J.M(J.Get(a_411, N.pos, ref S[2307]), N.distanceTo, ref S[2308], p_404)) - J.N(J.M(J.Get(b_412, N.pos, ref S[2309]), N.distanceTo, ref S[2310], p_404)))))), 0d) : default(Val));
if (J.T(tc_409)) { if (!J.Eq(J.Get(self, N.mode, ref S[2311]), (Val)("seek"))) { _ = J.Set(self, N.mode, ref S[2312], "seek");
_ = J.M(J.Get(G_402, N.ui, ref S[2313]), N.hint, ref S[2314], "The Thunderhawk turns toward the thundercloud!", 4d);
}
_ = J.M(v3_30, N.subVectors, ref S[2315], J.Get(tc_409, N.pos, ref S[2316]), p_404);
double d_413 = J.N(J.M(v3_30, N.length, ref S[2317]));
_ = J.M(v3_30, N.setLength, ref S[2318], Lib.Min(d_413, (9d * J.N(dt_401))));
_ = J.M(p_404, N.add, ref S[2319], v3_30);
_ = (flap_406 = 12d);
if ((d_413 < 2.6d)) { _ = J.Set(tc_409, N.thunder, ref S[2320], 0d);
_ = J.Set(tc_409, N.wet, ref S[2321], 0d);
_ = J.M(S_405, N.zap, ref S[2322], J.Get(tc_409, N.pos, ref S[2323]), J.M(p_404, N.clone, ref S[2324]));
_ = J.Set(self, N.down, ref S[2325], 6.5d);
_ = J.Set(self, N.took, ref S[2326], 0d);
_ = J.Set(self, N.mode, ref S[2327], "down");
_ = M_audio.sfx_20((Val)("clang"), default(Val));
_ = J.M(G_402, N.shake, ref S[2328], 0.5d);
_ = J.M(J.Get(G_402, N.ui, ref S[2329]), N.banner, ref S[2330], "struck by its own storm", "Now!", "It is down");
}
} else { _ = J.Set(self, N.mode, ref S[2331], "fly");
_ = J.Set(self, N.ang, ref S[2333], (J.Gn(self, N.ang, ref S[2332]) + (J.N(dt_401) * 0.6d)));
Val want_414 = J.M(v3_30, N.set, ref S[2334], (J.Xn(J.Get(pl_403, N.pos, ref S[2335]), ref S[2336]) + (Lib.Cos(J.Gn(self, N.ang, ref S[2337])) * 9d)), (J.Yn(J.Get(pl_403, N.pos, ref S[2338]), ref S[2339]) + 7d), (J.Zn(J.Get(pl_403, N.pos, ref S[2340]), ref S[2341]) + (Lib.Sin(J.Gn(self, N.ang, ref S[2342])) * 9d)));
double k_415 = Lib.Min(1d, (J.N(dt_401) * 1.2d));
_ = J.M(p_404, N.lerp, ref S[2343], want_414, k_415);
if ((J.Set(self, N.shotT, ref S[2347], (J.Gn(self, N.shotT, ref S[2346]) - J.N(dt_401))) <= 0d)) { _ = J.Set(self, N.shotT, ref S[2348], 2d);
_ = J.M(self, N.shoot, ref S[2349], J.M(p_404, N.clone, ref S[2350]), J.M(J.M(v3b_31, N.set, ref S[2351], J.X(J.Get(pl_403, N.pos, ref S[2352]), ref S[2353]), (J.Yn(J.Get(pl_403, N.pos, ref S[2354]), ref S[2355]) + 1d), J.Z(J.Get(pl_403, N.pos, ref S[2356]), ref S[2357])), N.clone, ref S[2358]), 13d, 12572927d);
}
}
}
double hp_407 = Lib.Hypot((J.Xn(p_404, ref S[2359]) - J.Xn(J.Get(self, N.home, ref S[2360]), ref S[2361])), (J.Zn(p_404, ref S[2362]) - J.Zn(J.Get(self, N.home, ref S[2363]), ref S[2364])));
if ((hp_407 > 34d)) { _ = J.Set(p_404, N.x, ref S[2370], (J.Xn(J.Get(self, N.home, ref S[2365]), ref S[2366]) + (((J.Xn(p_404, ref S[2367]) - J.Xn(J.Get(self, N.home, ref S[2368]), ref S[2369])) * 34d) / hp_407)));
_ = J.Set(p_404, N.z, ref S[2376], (J.Zn(J.Get(self, N.home, ref S[2371]), ref S[2372]) + (((J.Zn(p_404, ref S[2373]) - J.Zn(J.Get(self, N.home, ref S[2374]), ref S[2375])) * 34d) / hp_407)));
}
_ = J.M(J.Get(self, N.wings, ref S[2377]), N.forEach, ref S[2378], J.F1((_121, w_416) => (Val)(J.Set(J.Get(w_416, N.rotation, ref S[2382]), N.z, ref S[2383], ((-J.N(J.Get(w_416, N.sd, ref S[2380]))) * (J.T(flap_406) ? (Lib.Sin((J.N(J.Get(self, N.t, ref S[2381])) * flap_406)) * 0.6d) : 0.1d))))));
_ = J.Set(J.Get(J.Get(self, N.bird, ref S[2392]), N.rotation, ref S[2393]), N.y, ref S[2394], Lib.Atan2((J.Xn(J.Get(pl_403, N.pos, ref S[2386]), ref S[2387]) - J.Xn(p_404, ref S[2388])), (J.Zn(J.Get(pl_403, N.pos, ref S[2389]), ref S[2390]) - J.Zn(p_404, ref S[2391]))));
_ = J.M(J.Get(J.Get(self, N.mat, ref S[2395]), N.emissive, ref S[2396]), N.setHex, ref S[2397], ((J.Gn(self, N.hitT, ref S[2399]) > 0d) ? 6978218d : ((J.N(J.Get(self, N.down, ref S[2401])) > 0d) ? 2767466d : 659488d)));
_ = J.M(J.Get(J.Get(self, N.spark, ref S[2402]), N.scale, ref S[2403]), N.setScalar, ref S[2404], ((J.N(J.Get(self, N.down, ref S[2406])) > 0d) ? (3d + (Lib.Random() * 2d)) : 0.01d));
_ = J.M(J.Get(J.Get(self, N.obj, ref S[2407]), N.position, ref S[2408]), N.copy, ref S[2409], p_404);
if ((J.N(J.Get(self, N.down, ref S[2411])) > 0d)) { _ = J.M(self, N.touch, ref S[2412], 2d, 2d);
}
return default(Val);
}
public static Val Thunderhawk_46_fireAt(Val self, Val pos_417, Val r_418) { if ((!J.T(J.Get(self, N.awake, ref S[2413])) || (J.N(J.M(pos_417, N.distanceTo, ref S[2416], J.M(self, N.hitSphere, ref S[2417]))) > J.N(J.Add((Val)(2.4d), r_418))))) { return (Val)(false);
}
if (J.T(J.Get(self, N.open, ref S[2418]))) { _ = J.M(self, N.hurt, ref S[2419], 1d, pos_417);
} else { _ = J.M(self, N.clang, ref S[2420], pos_417);
}
return (Val)(true);
}
public static Val Thunderhawk_46_waterAt(Val self, Val pos_419, Val r_420) { return J.M(self, N.fireAt, ref S[2421], pos_419, r_420);
}
public static Val Thunderhawk_46_gust(Val self, Val pl_421, Val f_422) { if ((!J.T(J.Get(self, N.awake, ref S[2422])) || !J.T(J.Get(self, N.open, ref S[2423])))) { return default(Val);
}
double dx_423 = (J.Xn(J.Get(self, N.pos, ref S[2424]), ref S[2425]) - J.Xn(J.Get(pl_421, N.pos, ref S[2426]), ref S[2427]));
double dz_424 = (J.Zn(J.Get(self, N.pos, ref S[2428]), ref S[2429]) - J.Zn(J.Get(pl_421, N.pos, ref S[2430]), ref S[2431]));
double d_425 = (J.T(out double t124, Lib.Hypot(dx_423, dz_424)) ? t124 : 1d);
if (((d_425 < 11d) && ((((dx_423 * J.Xn(f_422, ref S[2434])) + (dz_424 * J.Zn(f_422, ref S[2435]))) / d_425) > 0.6d))) { _ = J.M(self, N.hurt, ref S[2436], 1d, J.M(J.M(self, N.hitSphere, ref S[2437]), N.clone, ref S[2438]));
}
return default(Val);
}
public static Val Thunderhawk_46_pound(Val self, Val p_426) { if (((J.T(J.Get(self, N.awake, ref S[2439])) && J.T(J.Get(self, N.open, ref S[2440]))) && (Lib.Hypot((J.Xn(p_426, ref S[2447]) - J.Xn(J.Get(self, N.pos, ref S[2448]), ref S[2449])), (J.Zn(p_426, ref S[2450]) - J.Zn(J.Get(self, N.pos, ref S[2451]), ref S[2452]))) < 4.5d))) { _ = J.M(self, N.hurt, ref S[2453], 2d, J.M(J.M(self, N.hitSphere, ref S[2454]), N.clone, ref S[2455]));
}
return default(Val);
}
public static Val Thunderhawk_46_targets(Val self, Val consider_427) { if ((J.T(J.Get(self, N.awake, ref S[2456])) && J.T(J.Get(self, N.open, ref S[2457])))) { _ = J.C(consider_427, J.M(J.M(self, N.hitSphere, ref S[2458]), N.clone, ref S[2459]), 0.5d);
}
return default(Val);
}
public static Val Golem_48_ctor(Val self, Val G_428) { Val g_429 = default(Val);
_ = Guardian_35_ctor(self, G_428, "prism", "the Prism Golem", "prism", 8d, 8d);
_ = J.Set(self, N.heartKey, ref S[2460], "heart17");
_ = J.Set(self, N.intro, ref S[2461], "It remembers every spell");
_ = J.Set(self, N.hint, ref S[2462], "It shrugs off the spell it remembers. Hit it with a different one each time.");
_ = J.Set(self, N.home, ref S[2463], M_world.P_147((Val)("prism"), 0d, (-12d), 0d));
_ = J.M(J.Get(self, N.pos, ref S[2464]), N.copy, ref S[2465], J.Get(self, N.home, ref S[2466]));
_ = J.Set(self, N.kind, ref S[2467], "none");
_ = J.Set(self, N.shotT, ref S[2468], 2.5d);
_ = J.Set(self, N.walk, ref S[2469], 0d);
_ = J.Set(self, N.yaw, ref S[2470], 0d);
_ = J.Set(self, N.seen, ref S[2471], Lib.New_Set());
_ = J.Set(self, N.mat, ref S[2473], M_beasts.skin_7(J.O(L15, 3d, J.Get(GKIND_COL_47, N.none, ref S[2472]), 1050648d, true, 0.92d)));
g_429 = J.Get(self, N.obj, ref S[2474]);
Val add_430(Val geo_431, Val mat_432, double x_433, double y_434, double z_435, Val p128_5) { Val par_436 = J.Def(p128_5) ? p128_5 : g_429;
Val m_437 = (Val)new Three.Mesh(geo_431, mat_432);
_ = J.M(J.Get(m_437, N.position, ref S[2475]), N.set, ref S[2476], x_433, y_434, z_435);
_ = J.Set(m_437, N.castShadow, ref S[2477], true);
_ = J.M(par_436, N.add, ref S[2478], m_437);
return m_437;
}
{ Val q_438 = J.M(M_beasts.BEASTS_24, N.golem, ref S[2479], g_429, J.Get(self, N.mat, ref S[2480]));
_ = J.Set(self, N.legs, ref S[2482], J.Get(q_438, N.legs, ref S[2481]));
_ = J.Set(self, N.arms, ref S[2484], J.Get(q_438, N.arms, ref S[2483]));
_ = J.Set(self, N.body, ref S[2486], J.Get(q_438, N.body, ref S[2485]));
}
_ = J.Set(self, N.eye, ref S[2487], add_430((Val)new Three.SphereGeometry(0.22d, 8d, 6d), (Val)new Three.MeshBasicMaterial(J.O(L2, 16777215d)), 0d, 6.85d, 0.8d, default(Val)));
_ = J.Set(self, N.glow, ref S[2488], M_fx.glowSprite_24((Val)(14731519d), 5d, 0.4d));
_ = J.Set(J.Get(J.Get(self, N.glow, ref S[2491]), N.position, ref S[2492]), N.y, ref S[2493], 4.4d);
_ = J.M(g_429, N.add, ref S[2494], J.Get(self, N.glow, ref S[2495]));
_ = J.M(self, N.sleepPose, ref S[2496]);
return default(Val);
}
public static Val Golem_48_sleepPose(Val self) { _ = J.M(J.Get(self, N.pos, ref S[2497]), N.copy, ref S[2498], J.Get(self, N.home, ref S[2499]));
_ = J.Set(J.Get(self, N.pos, ref S[2507]), N.y, ref S[2508], M_world.groundAt_144(J.Xn(J.Get(self, N.home, ref S[2501]), ref S[2502]), J.Zn(J.Get(self, N.home, ref S[2503]), ref S[2504]), (J.Yn(J.Get(self, N.home, ref S[2505]), ref S[2506]) + 5d)));
_ = J.M(self, N.setKind, ref S[2509], "none");
_ = J.M(J.Get(J.Get(self, N.obj, ref S[2510]), N.position, ref S[2511]), N.copy, ref S[2512], J.Get(self, N.pos, ref S[2513]));
_ = J.Set(J.Get(self, N.obj, ref S[2516]), N.visible, ref S[2517], !J.T(J.Get(self, N.dead, ref S[2515])));
return default(Val);
}
public static Val Golem_48_setKind(Val self, Val k_439) { _ = J.Set(self, N.kind, ref S[2518], k_439);
Val c_440 = J.GetK(GKIND_COL_47, k_439);
_ = J.M(J.Get(J.Get(self, N.mat, ref S[2519]), N.color, ref S[2520]), N.setHex, ref S[2521], c_440);
_ = J.M(J.Get(J.Get(self, N.mat, ref S[2522]), N.emissive, ref S[2523]), N.setHex, ref S[2524], (J.Eq(k_439, (Val)("none")) ? 1050648d : J.N(J.M(J.M((Val)new Three.Color(c_440), N.multiplyScalar, ref S[2525], 0.3d), N.getHex, ref S[2526]))));
_ = J.M(J.Get(J.Get(J.Get(self, N.glow, ref S[2527]), N.material, ref S[2528]), N.color, ref S[2529]), N.setHex, ref S[2530], c_440);
return default(Val);
}
public static Val Golem_48_hitSphere(Val self) { return J.M(v3b_31, N.set, ref S[2531], J.X(J.Get(self, N.pos, ref S[2532]), ref S[2533]), (J.Yn(J.Get(self, N.pos, ref S[2534]), ref S[2535]) + 4.4d), J.Z(J.Get(self, N.pos, ref S[2536]), ref S[2537]));
}
public static Val Golem_48_hitBy(Val self, Val k_441, Val at_442) { if (!J.T(J.Get(self, N.awake, ref S[2538]))) { return default(Val);
}
if (J.Eq(k_441, J.Get(self, N.kind, ref S[2539]))) { _ = J.M(self, N.clang, ref S[2540], at_442);
return default(Val);
}
_ = J.M(self, N.setKind, ref S[2541], k_441);
_ = J.Set(self, N.took, ref S[2542], 0d);
_ = J.M(self, N.hurt, ref S[2543], 1d, at_442);
_ = J.M(J.Get(self, N.seen, ref S[2544]), N.add, ref S[2545], k_441);
if ((J.Gn(self, N.hp, ref S[2547]) > 0d)) { _ = M_fx.burst_22(at_442, J.O(L0, 30d, J.GetK(GKIND_COL_47, k_441), 7d, 0.6d, 0.5d));
if (J.Eq(J.Get(J.Get(self, N.seen, ref S[2548]), N.size, ref S[2549]), (Val)(1d))) { _ = J.M(J.Get(J.Get(self, N.G, ref S[2550]), N.ui, ref S[2551]), N.hint, ref S[2552], "It cracked! Now it remembers that spell. Use a different one.", 5d);
}
}
return default(Val);
}
public static Val Golem_48_update(Val self, Val dt_443) { if (!J.T(J.M(self, N.tick, ref S[2553], dt_443))) { return default(Val);
}
Val G_444 = J.Get(self, N.G, ref S[2554]);
Val pl_445 = J.Get(G_444, N.player, ref S[2555]);
Val p_446 = J.Get(self, N.pos, ref S[2556]);
double dx_447 = (J.Xn(J.Get(pl_445, N.pos, ref S[2557]), ref S[2558]) - J.Xn(p_446, ref S[2559]));
double dz_448 = (J.Zn(J.Get(pl_445, N.pos, ref S[2560]), ref S[2561]) - J.Zn(p_446, ref S[2562]));
double d_449 = Lib.Hypot(dx_447, dz_448);
{ Arr t128 = J.It(J.Get(J.Get(G_444, N.spells, ref S[2563]), N.pillars, ref S[2564])); for (int it128 = 0; it128 < t128.n; it128++) { Val q_451 = t128.a[it128];
{ if (((J.Gn(q_451, N.life, ref S[2566]) > 0d) && !J.T(J.Get(q_451, N.golemSeen, ref S[2567])))) { _ = J.Set(q_451, N.golemSeen, ref S[2568], true);
if ((Lib.Hypot((J.Xn(q_451, ref S[2574]) - J.Xn(p_446, ref S[2575])), (J.Zn(q_451, ref S[2576]) - J.Zn(p_446, ref S[2577]))) < (J.Gn(q_451, N.r, ref S[2578]) + 2.2d))) { _ = J.M(self, N.hitBy, ref S[2579], "stone", J.M(J.M(self, N.hitSphere, ref S[2580]), N.clone, ref S[2581]));
_ = J.Set(p_446, N.y, ref S[2583], (J.Yn(p_446, ref S[2582]) + 1d));
}
}
} } }
_ = J.Set(self, N.yaw, ref S[2584], Lib.Atan2(dx_447, dz_448));
if ((d_449 > 5d)) { double sp_452 = (1.8d * J.N(dt_443));
_ = J.Set(p_446, N.x, ref S[2586], (J.Xn(p_446, ref S[2585]) + ((dx_447 / d_449) * sp_452)));
_ = J.Set(p_446, N.z, ref S[2588], (J.Zn(p_446, ref S[2587]) + ((dz_448 / d_449) * sp_452)));
_ = J.Set(self, N.walk, ref S[2590], J.Add(J.Get(self, N.walk, ref S[2589]), (Val)((J.N(dt_443) * 4d))));
}
double hp_450 = Lib.Hypot((J.Xn(p_446, ref S[2591]) - J.Xn(J.Get(self, N.home, ref S[2592]), ref S[2593])), (J.Zn(p_446, ref S[2594]) - J.Zn(J.Get(self, N.home, ref S[2595]), ref S[2596])));
if ((hp_450 > 20d)) { _ = J.Set(p_446, N.x, ref S[2602], (J.Xn(J.Get(self, N.home, ref S[2597]), ref S[2598]) + (((J.Xn(p_446, ref S[2599]) - J.Xn(J.Get(self, N.home, ref S[2600]), ref S[2601])) * 20d) / hp_450)));
_ = J.Set(p_446, N.z, ref S[2608], (J.Zn(J.Get(self, N.home, ref S[2603]), ref S[2604]) + (((J.Zn(p_446, ref S[2605]) - J.Zn(J.Get(self, N.home, ref S[2606]), ref S[2607])) * 20d) / hp_450)));
}
_ = J.Set(p_446, N.y, ref S[2612], M_world.groundAt_144(J.Xn(p_446, ref S[2609]), J.Zn(p_446, ref S[2610]), (J.Yn(p_446, ref S[2611]) + 3d)));
if ((J.Set(self, N.shotT, ref S[2616], (J.Gn(self, N.shotT, ref S[2615]) - J.N(dt_443))) <= 0d)) { Val k_453 = J.Get(self, N.kind, ref S[2617]);
Val from_454 = J.M(J.M(J.M(self, N.hitSphere, ref S[2618]), N.clone, ref S[2619]), N.setY, ref S[2620], (J.Yn(p_446, ref S[2621]) + 7d));
Val to_455 = J.M(v3_30, N.set, ref S[2622], (J.Xn(J.Get(pl_445, N.pos, ref S[2623]), ref S[2624]) + (J.Xn(J.Get(pl_445, N.vel, ref S[2625]), ref S[2626]) * 0.3d)), (J.Yn(J.Get(pl_445, N.pos, ref S[2627]), ref S[2628]) + 1d), (J.Zn(J.Get(pl_445, N.pos, ref S[2629]), ref S[2630]) + (J.Zn(J.Get(pl_445, N.vel, ref S[2631]), ref S[2632]) * 0.3d)));
if (J.Eq(k_453, (Val)("stone"))) { _ = J.Set(self, N.shotT, ref S[2633], 3d);
_ = J.M(self, N.ringOut, ref S[2634], p_446, J.Get(GKIND_COL_47, N.stone, ref S[2635]), 8d);
} else if (J.Eq(k_453, (Val)("wind"))) { _ = J.Set(self, N.shotT, ref S[2636], 2.6d);
_ = M_audio.sfx_20((Val)("gust"), default(Val));
if ((d_449 < 14d)) { _ = J.Set(J.Tmp(out Val t129, J.Get(pl_445, N.vel, ref S[2637])), N.x, ref S[2639], (J.Xn(t129, ref S[2638]) + ((dx_447 / (J.T(out double t130, d_449) ? t130 : 1d)) * 16d)));
_ = J.Set(J.Tmp(out Val t131, J.Get(pl_445, N.vel, ref S[2640])), N.z, ref S[2642], (J.Zn(t131, ref S[2641]) + ((dz_448 / (J.T(out double t132, d_449) ? t132 : 1d)) * 16d)));
_ = J.Set(J.Get(pl_445, N.vel, ref S[2646]), N.y, ref S[2647], Lib.Max(J.Yn(J.Get(pl_445, N.vel, ref S[2644]), ref S[2645]), 6d));
_ = M_fx.burst_22(J.Get(pl_445, N.pos, ref S[2648]), J.O(L0, 24d, J.Get(GKIND_COL_47, N.wind, ref S[2649]), 6d, 0.5d, 0.4d));
}
} else if (J.Eq(k_453, (Val)("water"))) { _ = J.Set(self, N.shotT, ref S[2650], 2.2d);
{ Arr t134 = (kept133 ??= J.It(J.A((-0.25d), 0d, 0.25d))); for (int it134 = 0; it134 < t134.n; it134++) { Val o_456 = t134.a[it134];
{ _ = J.M(self, N.shoot, ref S[2651], from_454, J.M(J.M(to_455, N.clone, ref S[2652]), N.add, ref S[2653], J.M(v3b_31, N.set, ref S[2654], ((Lib.Cos(J.Gn(self, N.yaw, ref S[2655])) * J.N(o_456)) * d_449), 0d, (((-Lib.Sin(J.Gn(self, N.yaw, ref S[2656]))) * J.N(o_456)) * d_449))), 12d, J.Get(GKIND_COL_47, N.water, ref S[2657]), 0.5d);
} } }
} else { _ = J.Set(self, N.shotT, ref S[2658], (J.Eq(k_453, (Val)("fire")) ? 1.6d : 2.4d));
_ = J.M(self, N.shoot, ref S[2659], from_454, to_455, 14d, J.GetK(GKIND_COL_47, k_453));
}


}
_ = J.M(J.Get(self, N.legs, ref S[2660]), N.forEach, ref S[2661], J.F2((_134, l_457, i_458) => { _ = J.Set(J.Get(l_457, N.rotation, ref S[2664]), N.x, ref S[2665], (Lib.Sin(J.N(J.Add(J.Get(self, N.walk, ref S[2663]), (Val)((J.N(i_458) * Math.PI))))) * 0.4d));
return default(Val);
}));
_ = J.M(J.Get(self, N.arms, ref S[2666]), N.forEach, ref S[2667], J.F2((_135, a_459, i_460) => { _ = J.Set(J.Get(a_459, N.rotation, ref S[2670]), N.x, ref S[2671], (Lib.Sin(J.N(J.Add((Val)((J.N(J.Get(self, N.t, ref S[2669])) * 2d)), i_460))) * 0.3d));
return default(Val);
}));
_ = J.Set(J.Tmp(out Val t137, J.Get(J.Get(self, N.body, ref S[2672]), N.rotation, ref S[2673])), N.y, ref S[2675], (J.Yn(t137, ref S[2674]) + (J.N(dt_443) * 0.6d)));
_ = J.M(J.Get(J.Get(self, N.mat, ref S[2676]), N.emissive, ref S[2677]), N.setHex, ref S[2678], ((J.Gn(self, N.hitT, ref S[2680]) > 0d) ? 16777215d : (J.Eq(J.Get(self, N.kind, ref S[2681]), (Val)("none")) ? 1050648d : J.N(J.M(J.M((Val)new Three.Color(J.GetK(GKIND_COL_47, J.Get(self, N.kind, ref S[2682]))), N.multiplyScalar, ref S[2683], 0.3d), N.getHex, ref S[2684])))));
_ = J.M(J.Get(J.Get(self, N.obj, ref S[2685]), N.position, ref S[2686]), N.copy, ref S[2687], p_446);
_ = J.Set(J.Get(J.Get(self, N.obj, ref S[2691]), N.rotation, ref S[2692]), N.y, ref S[2693], J.Get(self, N.yaw, ref S[2690]));
_ = J.M(self, N.touch, ref S[2694], 2.2d, 8d);
return default(Val);
}
public static Val Golem_48_fireAt(Val self, Val pos_461, Val r_462) { if ((!J.T(J.Get(self, N.awake, ref S[2695])) || (J.N(J.M(pos_461, N.distanceTo, ref S[2698], J.M(self, N.hitSphere, ref S[2699]))) > J.N(J.Add((Val)(2.6d), r_462))))) { return (Val)(false);
}
_ = J.M(self, N.hitBy, ref S[2700], "fire", pos_461);
return (Val)(true);
}
public static Val Golem_48_waterAt(Val self, Val pos_463, Val r_464) { if ((!J.T(J.Get(self, N.awake, ref S[2701])) || (J.N(J.M(pos_463, N.distanceTo, ref S[2704], J.M(self, N.hitSphere, ref S[2705]))) > J.N(J.Add((Val)(2.6d), r_464))))) { return (Val)(false);
}
_ = J.M(self, N.hitBy, ref S[2706], "water", pos_463);
return (Val)(true);
}
public static Val Golem_48_gust(Val self, Val pl_465, Val f_466) { if (!J.T(J.Get(self, N.awake, ref S[2707]))) { return default(Val);
}
double dx_467 = (J.Xn(J.Get(self, N.pos, ref S[2708]), ref S[2709]) - J.Xn(J.Get(pl_465, N.pos, ref S[2710]), ref S[2711]));
double dz_468 = (J.Zn(J.Get(self, N.pos, ref S[2712]), ref S[2713]) - J.Zn(J.Get(pl_465, N.pos, ref S[2714]), ref S[2715]));
double d_469 = (J.T(out double t139, Lib.Hypot(dx_467, dz_468)) ? t139 : 1d);
if (((d_469 < 12d) && ((((dx_467 * J.Xn(f_466, ref S[2718])) + (dz_468 * J.Zn(f_466, ref S[2719]))) / d_469) > 0.6d))) { _ = J.M(self, N.hitBy, ref S[2720], "wind", J.M(J.M(self, N.hitSphere, ref S[2721]), N.clone, ref S[2722]));
}
return default(Val);
}
public static Val Golem_48_solidHit(Val self, Val pos_470) { return (J.T(out Val t140, J.Get(self, N.awake, ref S[2723])) ? (Val)((J.N(J.M(pos_470, N.distanceTo, ref S[2726], J.M(self, N.hitSphere, ref S[2727]))) < 2.2d)) : t140);
}
public static Val Golem_48_targets(Val self, Val consider_471) { if (J.T(J.Get(self, N.awake, ref S[2728]))) { _ = J.C(consider_471, J.M(J.M(self, N.hitSphere, ref S[2729]), N.clone, ref S[2730]), 0.5d);
}
return default(Val);
}
public static Val Choir_49_ctor(Val self, Val G_472) { _ = Guardian_35_ctor(self, G_472, "echo", "the Hollow Choir", "echo", 6d, 6d);
_ = J.Set(self, N.heartKey, ref S[2731], "heart18");
_ = J.Set(self, N.intro, ref S[2732], "It sings away every blow");
_ = J.Set(self, N.hint, ref S[2733], "It sings away a single hit. Strike it twice at the same moment: cast from an echo stone, then again as the echo fires.");
_ = J.Set(self, N.home, ref S[2734], M_world.P_147((Val)("echo"), 0d, (-10d), 0d));
_ = J.M(J.Get(self, N.pos, ref S[2735]), N.copy, ref S[2736], J.Get(self, N.home, ref S[2737]));
_ = J.Set(self, N.lastHit, ref S[2738], (-9d));
_ = J.Set(self, N.shotT, ref S[2739], 2.5d);
_ = J.Set(self, N.ringT, ref S[2740], 5d);
_ = J.Set(self, N.ang, ref S[2741], 0d);
_ = J.Set(self, N.maskM, ref S[2742], M_beasts.skin_7(J.O(L16, 3d, 1714726d)));
_ = J.Set(self, N.masks, ref S[2750], J.M(J.A(0d, 1d, 2d), N.map, ref S[2743], J.F1((_142, k_473) => { Val g_474 = J.M(M_beasts.BEASTS_24, N.choir, ref S[2744], J.Get(self, N.obj, ref S[2745]), J.Get(self, N.maskM, ref S[2746]), k_473);
_ = J.Set(J.Get(g_474, N.userData, ref S[2748]), N.k, ref S[2749], k_473);
return g_474;
})));
_ = J.Set(self, N.core, ref S[2751], (Val)new Three.Mesh((Val)new Three.IcosahedronGeometry(0.7d, 1d), (Val)new Three.MeshBasicMaterial(J.O(L2, 10154200d))));
_ = J.M(J.Get(self, N.obj, ref S[2752]), N.add, ref S[2753], J.Get(self, N.core, ref S[2754]));
_ = J.Set(self, N.halo, ref S[2755], M_fx.glowSprite_24((Val)(10154200d), 5d, 0.5d));
_ = J.M(J.Get(self, N.obj, ref S[2756]), N.add, ref S[2757], J.Get(self, N.halo, ref S[2758]));
_ = J.M(self, N.sleepPose, ref S[2759]);
return default(Val);
}
public static Val Choir_49_sleepPose(Val self) { _ = J.M(J.Get(self, N.pos, ref S[2760]), N.copy, ref S[2761], J.Get(self, N.home, ref S[2762]));
_ = J.Set(J.Get(self, N.pos, ref S[2770]), N.y, ref S[2771], (M_world.groundAt_144(J.Xn(J.Get(self, N.home, ref S[2764]), ref S[2765]), J.Zn(J.Get(self, N.home, ref S[2766]), ref S[2767]), (J.Yn(J.Get(self, N.home, ref S[2768]), ref S[2769]) + 5d)) + 2.2d));
_ = J.M(J.Get(J.Get(self, N.obj, ref S[2772]), N.position, ref S[2773]), N.copy, ref S[2774], J.Get(self, N.pos, ref S[2775]));
_ = J.Set(J.Get(self, N.obj, ref S[2778]), N.visible, ref S[2779], !J.T(J.Get(self, N.dead, ref S[2777])));
_ = J.M(self, N.place, ref S[2780], 0d);
return default(Val);
}
public static Val Choir_49_place(Val self, Val spread_475) { _ = J.M(J.Get(self, N.masks, ref S[2781]), N.forEach, ref S[2782], J.F2((_145, g_476, k_477) => { double a_478 = (J.Gn(self, N.ang, ref S[2783]) + (J.N(k_477) * 2.094d));
_ = J.M(J.Get(g_476, N.position, ref S[2784]), N.set, ref S[2785], (Lib.Cos(a_478) * J.N(J.Add((Val)(1.6d), spread_475))), (1.6d + (Lib.Sin(J.N(J.Add((Val)((J.N(J.Get(self, N.t, ref S[2786])) * 2d)), k_477))) * 0.3d)), (Lib.Sin(a_478) * J.N(J.Add((Val)(1.6d), spread_475))));
_ = J.Set(J.Get(g_476, N.rotation, ref S[2788]), N.y, ref S[2789], Lib.Atan2(Lib.Cos(a_478), Lib.Sin(a_478)));
return default(Val);
}));
_ = J.Set(J.Get(J.Get(self, N.core, ref S[2792]), N.position, ref S[2793]), N.y, ref S[2794], 1.6d);
_ = J.Set(J.Get(J.Get(self, N.halo, ref S[2797]), N.position, ref S[2798]), N.y, ref S[2799], 1.6d);
return default(Val);
}
public static Val Choir_49_hitSphere(Val self) { return J.M(v3b_31, N.set, ref S[2800], J.X(J.Get(self, N.pos, ref S[2801]), ref S[2802]), (J.Yn(J.Get(self, N.pos, ref S[2803]), ref S[2804]) + 1.6d), J.Z(J.Get(self, N.pos, ref S[2805]), ref S[2806]));
}
public static Val Choir_49_strike(Val self, Val at_479) { if (!J.T(J.Get(self, N.awake, ref S[2807]))) { return default(Val);
}
Val t_480 = J.Get(J.Get(self, N.G, ref S[2808]), N.time, ref S[2809]);
double d_481 = (J.N(t_480) - J.N(J.Get(self, N.lastHit, ref S[2810])));
_ = J.Set(self, N.lastHit, ref S[2811], t_480);
if ((d_481 < 0.3d)) { _ = J.Set(self, N.took, ref S[2812], 0d);
_ = J.M(self, N.hurt, ref S[2813], 1d, at_479);
_ = J.Set(self, N.lastHit, ref S[2814], (-9d));
_ = J.M(J.Get(J.Get(self, N.G, ref S[2815]), N.ui, ref S[2816]), N.hint, ref S[2817], "Two at once: it cracks!", 3d);
} else { _ = J.M(self, N.clang, ref S[2818], at_479);
_ = M_fx.burst_22(at_479, J.O(L0, 16d, 10154200d, 5d, 0.5d, 0.4d));
}
return default(Val);
}
public static Val Choir_49_update(Val self, Val dt_482) { if (!J.T(J.M(self, N.tick, ref S[2819], dt_482))) { _ = J.Set(self, N.ang, ref S[2821], (J.Gn(self, N.ang, ref S[2820]) + (J.N(dt_482) * 0.4d)));
if (!J.T(J.Get(self, N.dead, ref S[2822]))) { _ = J.M(self, N.place, ref S[2823], 0d);
}
return default(Val);
}
Val G_483 = J.Get(self, N.G, ref S[2824]);
Val pl_484 = J.Get(G_483, N.player, ref S[2825]);
Val p_485 = J.Get(self, N.pos, ref S[2826]);
_ = J.Set(self, N.ang, ref S[2828], (J.Gn(self, N.ang, ref S[2827]) + (J.N(dt_482) * 1.2d)));
double dx_486 = (J.Xn(J.Get(pl_484, N.pos, ref S[2829]), ref S[2830]) - J.Xn(p_485, ref S[2831]));
double dz_487 = (J.Zn(J.Get(pl_484, N.pos, ref S[2832]), ref S[2833]) - J.Zn(p_485, ref S[2834]));
double d_488 = Lib.Hypot(dx_486, dz_487);
if ((d_488 > 6d)) { _ = J.Set(p_485, N.x, ref S[2836], (J.Xn(p_485, ref S[2835]) + (((dx_486 / d_488) * 1.4d) * J.N(dt_482))));
_ = J.Set(p_485, N.z, ref S[2838], (J.Zn(p_485, ref S[2837]) + (((dz_487 / d_488) * 1.4d) * J.N(dt_482))));
}
double hp_489 = Lib.Hypot((J.Xn(p_485, ref S[2839]) - J.Xn(J.Get(self, N.home, ref S[2840]), ref S[2841])), (J.Zn(p_485, ref S[2842]) - J.Zn(J.Get(self, N.home, ref S[2843]), ref S[2844])));
if ((hp_489 > 14d)) { _ = J.Set(p_485, N.x, ref S[2850], (J.Xn(J.Get(self, N.home, ref S[2845]), ref S[2846]) + (((J.Xn(p_485, ref S[2847]) - J.Xn(J.Get(self, N.home, ref S[2848]), ref S[2849])) * 14d) / hp_489)));
_ = J.Set(p_485, N.z, ref S[2856], (J.Zn(J.Get(self, N.home, ref S[2851]), ref S[2852]) + (((J.Zn(p_485, ref S[2853]) - J.Zn(J.Get(self, N.home, ref S[2854]), ref S[2855])) * 14d) / hp_489)));
}
_ = J.Set(p_485, N.y, ref S[2862], (J.Yn(p_485, ref S[2857]) + (((M_world.groundAt_144(J.Xn(p_485, ref S[2858]), J.Zn(p_485, ref S[2859]), (J.Yn(p_485, ref S[2860]) + 3d)) + 2.2d) - J.Yn(p_485, ref S[2861])) * Lib.Min(1d, (J.N(dt_482) * 3d)))));
if ((J.Set(self, N.shotT, ref S[2866], (J.Gn(self, N.shotT, ref S[2865]) - J.N(dt_482))) <= 0d)) { _ = J.Set(self, N.shotT, ref S[2867], 2.4d);
Val from_490 = J.M(J.M(self, N.hitSphere, ref S[2868]), N.clone, ref S[2869]);
_ = J.M(self, N.shoot, ref S[2870], from_490, J.M(v3_30, N.set, ref S[2871], (J.Xn(J.Get(pl_484, N.pos, ref S[2872]), ref S[2873]) + (J.Xn(J.Get(pl_484, N.vel, ref S[2874]), ref S[2875]) * 0.4d)), (J.Yn(J.Get(pl_484, N.pos, ref S[2876]), ref S[2877]) + 1d), (J.Zn(J.Get(pl_484, N.pos, ref S[2878]), ref S[2879]) + (J.Zn(J.Get(pl_484, N.vel, ref S[2880]), ref S[2881]) * 0.4d))), 12d, 10154200d);
}
if ((J.Set(self, N.ringT, ref S[2885], (J.N(J.Get(self, N.ringT, ref S[2884])) - J.N(dt_482))) <= 0d)) { _ = J.Set(self, N.ringT, ref S[2886], 6d);
_ = J.M(self, N.ringOut, ref S[2887], J.M(J.M(p_485, N.clone, ref S[2888]), N.setY, ref S[2889], M_world.groundAt_144(J.Xn(p_485, ref S[2890]), J.Zn(p_485, ref S[2891]), J.Yn(p_485, ref S[2892]))), 10154200d, 8d);
}
_ = J.M(self, N.place, ref S[2893], ((J.Gn(self, N.hitT, ref S[2895]) > 0d) ? 0.8d : 0d));
_ = J.M(J.Get(J.Get(self, N.maskM, ref S[2896]), N.emissive, ref S[2897]), N.setHex, ref S[2898], ((J.Gn(self, N.hitT, ref S[2900]) > 0d) ? 6982272d : 1714726d));
_ = J.Set(J.Tmp(out Val t147, J.Get(J.Get(self, N.core, ref S[2901]), N.rotation, ref S[2902])), N.y, ref S[2904], (J.Yn(t147, ref S[2903]) + (J.N(dt_482) * 2d)));
_ = J.M(J.Get(J.Get(self, N.obj, ref S[2905]), N.position, ref S[2906]), N.copy, ref S[2907], p_485);
_ = J.M(self, N.touch, ref S[2908], 1.6d, 3.4d);
return default(Val);
}
public static Val Choir_49_fireAt(Val self, Val pos_491, Val r_492) { if ((!J.T(J.Get(self, N.awake, ref S[2909])) || (J.N(J.M(pos_491, N.distanceTo, ref S[2912], J.M(self, N.hitSphere, ref S[2913]))) > J.N(J.Add((Val)(2.6d), r_492))))) { return (Val)(false);
}
_ = J.M(self, N.strike, ref S[2914], J.M(pos_491, N.clone, ref S[2915]));
return (Val)(true);
}
public static Val Choir_49_waterAt(Val self, Val pos_493, Val r_494) { return J.M(self, N.fireAt, ref S[2916], pos_493, r_494);
}
public static Val Choir_49_gust(Val self, Val pl_495, Val f_496) { if (!J.T(J.Get(self, N.awake, ref S[2917]))) { return default(Val);
}
double dx_497 = (J.Xn(J.Get(self, N.pos, ref S[2918]), ref S[2919]) - J.Xn(J.Get(pl_495, N.pos, ref S[2920]), ref S[2921]));
double dz_498 = (J.Zn(J.Get(self, N.pos, ref S[2922]), ref S[2923]) - J.Zn(J.Get(pl_495, N.pos, ref S[2924]), ref S[2925]));
double d_499 = (J.T(out double t148, Lib.Hypot(dx_497, dz_498)) ? t148 : 1d);
if (((d_499 < 12d) && ((((dx_497 * J.Xn(f_496, ref S[2928])) + (dz_498 * J.Zn(f_496, ref S[2929]))) / d_499) > 0.6d))) { _ = J.M(self, N.strike, ref S[2930], J.M(J.M(self, N.hitSphere, ref S[2931]), N.clone, ref S[2932]));
}
return default(Val);
}
public static Val Choir_49_solidHit(Val self, Val pos_500) { return (J.T(out Val t149, J.Get(self, N.awake, ref S[2933])) ? (Val)((J.N(J.M(pos_500, N.distanceTo, ref S[2936], J.M(self, N.hitSphere, ref S[2937]))) < 2d)) : t149);
}
public static Val Choir_49_targets(Val self, Val consider_501) { if (J.T(J.Get(self, N.awake, ref S[2938]))) { _ = J.C(consider_501, J.M(J.M(self, N.hitSphere, ref S[2939]), N.clone, ref S[2940]), 0.5d);
}
return default(Val);
}
public static Val Sporeking_50_ctor(Val self, Val G_502) { _ = Guardian_35_ctor(self, G_502, "cap", "the Sporeking", "cap", 8d, 3d);
_ = J.Set(self, N.heartKey, ref S[2941], "heart19");
_ = J.Set(self, N.intro, ref S[2942], "Its cap is its crown");
_ = J.Set(self, N.hint, ref S[2943], "Its cap turns every blow. Burn it down with ember, then strike its bare head.");
_ = J.Set(self, N.home, ref S[2944], M_world.P_147((Val)("cap"), 0d, (-10d), 0d));
_ = J.M(J.Get(self, N.pos, ref S[2945]), N.copy, ref S[2946], J.Get(self, N.home, ref S[2947]));
_ = J.Set(self, N.size, ref S[2948], 3d);
_ = J.Set(self, N.bare, ref S[2949], 0d);
_ = J.Set(self, N.burnT, ref S[2950], 0d);
_ = J.Set(self, N.hopT, ref S[2951], 2d);
_ = J.Set(self, N.vy, ref S[2952], 0d);
_ = J.Set(self, N.air, ref S[2953], false);
_ = J.Set(self, N.shotT, ref S[2954], 3d);
_ = J.Set(self, N.k, ref S[2955], 3d);
_ = J.Set(self, N.capM, ref S[2956], M_beasts.skin_7(J.O(L16, 2d, 1704968d)));
{ Val q_503 = J.M(M_beasts.BEASTS_24, N.sporeking, ref S[2957], J.Get(self, N.obj, ref S[2958]), M_beasts.skin_7(J.O(L17, 2d)), J.Get(self, N.capM, ref S[2959]));
_ = J.Set(self, N.stalk, ref S[2962], J.Set(self, N.head, ref S[2961], J.Get(q_503, N.stalk, ref S[2960])));
_ = J.Set(self, N.capMesh, ref S[2964], J.Get(q_503, N.capMesh, ref S[2963]));
}
_ = J.Set(self, N.plat, ref S[2965], J.O(L18, 0d, 0d, 2d, (-999d), (-1000d), true, 20d));
_ = J.M(J.Get(G_502, N.platforms, ref S[2966]), N.push, ref S[2967], J.Get(self, N.plat, ref S[2968]));
_ = J.M(self, N.sleepPose, ref S[2969]);
return default(Val);
}
public static Val Sporeking_50_sleepPose(Val self) { _ = J.M(J.Get(self, N.pos, ref S[2970]), N.copy, ref S[2971], J.Get(self, N.home, ref S[2972]));
_ = J.Set(J.Get(self, N.pos, ref S[2980]), N.y, ref S[2981], M_world.groundAt_144(J.Xn(J.Get(self, N.home, ref S[2974]), ref S[2975]), J.Zn(J.Get(self, N.home, ref S[2976]), ref S[2977]), (J.Yn(J.Get(self, N.home, ref S[2978]), ref S[2979]) + 5d)));
_ = J.Set(self, N.size, ref S[2982], 3d);
_ = J.Set(self, N.bare, ref S[2983], 0d);
_ = J.Set(self, N.k, ref S[2984], 3d);
_ = J.Set(self, N.air, ref S[2985], false);
_ = J.Set(self, N.vy, ref S[2986], 0d);
_ = J.M(J.Get(J.Get(self, N.obj, ref S[2987]), N.position, ref S[2988]), N.copy, ref S[2989], J.Get(self, N.pos, ref S[2990]));
_ = J.Set(J.Get(self, N.obj, ref S[2993]), N.visible, ref S[2994], !J.T(J.Get(self, N.dead, ref S[2992])));
_ = J.Set(J.Get(self, N.plat, ref S[2996]), N.solid, ref S[2997], false);
_ = J.Set(J.Get(self, N.plat, ref S[2999]), N.top, ref S[3000], (-999d));
return default(Val);
}
public static Val Sporeking_50_get_open(Val self) { return (Val)((J.N(J.Get(self, N.bare, ref S[3002])) > 0d));
}
public static Val Sporeking_50_close(Val self) { _ = J.Set(self, N.bare, ref S[3004], Lib.Min(J.N(J.Get(self, N.bare, ref S[3003])), 0.3d));
return default(Val);
}
public static Val Sporeking_50_hitSphere(Val self) { return J.M(v3b_31, N.set, ref S[3005], J.X(J.Get(self, N.pos, ref S[3006]), ref S[3007]), (J.Yn(J.Get(self, N.pos, ref S[3008]), ref S[3009]) + 3d), J.Z(J.Get(self, N.pos, ref S[3010]), ref S[3011]));
}
public static Val Sporeking_50_burn(Val self, Val at_504) { if (((J.Gn(self, N.burnT, ref S[3013]) > 0d) || J.Eq(J.Get(self, N.size, ref S[3014]), (Val)(0d)))) { return default(Val);
}
_ = J.Set(self, N.burnT, ref S[3015], 0.5d);
_ = (J.N(J.Set(self, N.size, ref S[3017], J.N(J.Get(self, N.size, ref S[3016])) - 1d)) + 1d);
_ = M_audio.sfx_20((Val)("burn"), default(Val));
_ = M_fx.burst_22(at_504, J.O(L1, 30d, 16742960d, 6d, 0.6d, 0.5d, 2d));
if (J.Eq(J.Get(self, N.size, ref S[3018]), (Val)(0d))) { _ = J.Set(self, N.bare, ref S[3019], 5d);
_ = J.Set(self, N.took, ref S[3020], 0d);
_ = M_audio.sfx_20((Val)("clang"), default(Val));
_ = J.M(J.Get(J.Get(self, N.G, ref S[3021]), N.ui, ref S[3022]), N.banner, ref S[3023], "its cap is gone", "Now!", "Strike its bare head");
}
return default(Val);
}
public static Val Sporeking_50_update(Val self, Val dt_505) { if (!J.T(J.M(self, N.tick, ref S[3024], dt_505))) { if (!J.T(J.Get(self, N.dead, ref S[3025]))) { _ = J.Set(J.Get(self, N.plat, ref S[3027]), N.solid, ref S[3028], false);
_ = J.Set(J.Get(self, N.plat, ref S[3030]), N.top, ref S[3031], (-999d));
}
return default(Val);
}
Val G_506 = J.Get(self, N.G, ref S[3032]);
Val pl_507 = J.Get(G_506, N.player, ref S[3033]);
Val p_508 = J.Get(self, N.pos, ref S[3034]);
_ = J.Set(self, N.burnT, ref S[3036], (J.Gn(self, N.burnT, ref S[3035]) - J.N(dt_505)));
if ((J.N(J.Get(self, N.bare, ref S[3038])) > 0d)) { _ = J.Set(self, N.bare, ref S[3040], (J.N(J.Get(self, N.bare, ref S[3039])) - J.N(dt_505)));
if ((J.N(J.Get(self, N.bare, ref S[3042])) <= 0d)) { _ = J.Set(self, N.size, ref S[3043], 3d);
_ = M_audio.sfx_20((Val)("tide"), default(Val));
_ = J.M(self, N.ringOut, ref S[3044], p_508, 14196991d, 9d);
}
} else { double gy_511 = M_world.groundAt_144(J.Xn(p_508, ref S[3045]), J.Zn(p_508, ref S[3046]), (J.Yn(p_508, ref S[3047]) + 3d));
if ((!J.T(J.Get(self, N.air, ref S[3048])) && (J.Set(self, N.hopT, ref S[3052], (J.Gn(self, N.hopT, ref S[3051]) - J.N(dt_505))) <= 0d))) { _ = J.Set(self, N.hopT, ref S[3053], 2.6d);
_ = J.Set(self, N.air, ref S[3054], true);
_ = J.Set(self, N.vy, ref S[3055], 13d);
double dx_512 = (J.Xn(J.Get(pl_507, N.pos, ref S[3056]), ref S[3057]) - J.Xn(p_508, ref S[3058]));
double dz_513 = (J.Zn(J.Get(pl_507, N.pos, ref S[3059]), ref S[3060]) - J.Zn(p_508, ref S[3061]));
double d_514 = (J.T(out double t156, Lib.Hypot(dx_512, dz_513)) ? t156 : 1d);
_ = J.Set(self, N.hv, ref S[3062], J.O(L19, ((dx_512 / d_514) * Lib.Min(7d, (d_514 / 1.6d))), ((dz_513 / d_514) * Lib.Min(7d, (d_514 / 1.6d)))));
}
if (J.T(J.Get(self, N.air, ref S[3063]))) { _ = J.Set(self, N.vy, ref S[3065], (J.N(J.Get(self, N.vy, ref S[3064])) - (22d * J.N(dt_505))));
_ = J.Set(p_508, N.x, ref S[3069], (J.Xn(p_508, ref S[3066]) + (J.Xn(J.Get(self, N.hv, ref S[3067]), ref S[3068]) * J.N(dt_505))));
_ = J.Set(p_508, N.z, ref S[3073], (J.Zn(p_508, ref S[3070]) + (J.Zn(J.Get(self, N.hv, ref S[3071]), ref S[3072]) * J.N(dt_505))));
_ = J.Set(p_508, N.y, ref S[3076], (J.Yn(p_508, ref S[3074]) + (J.N(J.Get(self, N.vy, ref S[3075])) * J.N(dt_505))));
double g2_515 = M_world.groundAt_144(J.Xn(p_508, ref S[3077]), J.Zn(p_508, ref S[3078]), (J.Yn(p_508, ref S[3079]) + 3d));
if (((J.Yn(p_508, ref S[3081]) <= g2_515) && (J.N(J.Get(self, N.vy, ref S[3083])) < 0d))) { _ = J.Set(p_508, N.y, ref S[3084], g2_515);
_ = J.Set(self, N.air, ref S[3085], false);
_ = J.M(self, N.ringOut, ref S[3086], p_508, 14196991d, 8d);
_ = J.M(G_506, N.shake, ref S[3087], 0.3d);
}
} else { _ = J.Set(p_508, N.y, ref S[3088], gy_511);
}
if ((J.Set(self, N.shotT, ref S[3092], (J.Gn(self, N.shotT, ref S[3091]) - J.N(dt_505))) <= 0d)) { _ = J.Set(self, N.shotT, ref S[3093], 3d);
{ Arr t157 = (kept134 ??= J.It(J.A((-0.3d), 0d, 0.3d))); for (int it157 = 0; it157 < t157.n; it157++) { Val a_516 = t157.a[it157];
{ double dx_517 = (J.Xn(J.Get(pl_507, N.pos, ref S[3094]), ref S[3095]) - J.Xn(p_508, ref S[3096]));
double dz_518 = (J.Zn(J.Get(pl_507, N.pos, ref S[3097]), ref S[3098]) - J.Zn(p_508, ref S[3099]));
double c_519 = Lib.Cos(J.N(a_516));
double sn_520 = Lib.Sin(J.N(a_516));
_ = J.M(self, N.shoot, ref S[3100], J.M(J.M(J.M(self, N.hitSphere, ref S[3101]), N.clone, ref S[3102]), N.setY, ref S[3103], (J.Yn(p_508, ref S[3104]) + 4d)), J.M(v3_30, N.set, ref S[3105], (J.Xn(p_508, ref S[3106]) + ((dx_517 * c_519) - (dz_518 * sn_520))), (J.Yn(J.Get(pl_507, N.pos, ref S[3107]), ref S[3108]) + 1d), (J.Zn(p_508, ref S[3109]) + ((dx_517 * sn_520) + (dz_518 * c_519)))), 10d, 14196991d, 0.6d);
} } }
}
}
double hp_509 = Lib.Hypot((J.Xn(p_508, ref S[3110]) - J.Xn(J.Get(self, N.home, ref S[3111]), ref S[3112])), (J.Zn(p_508, ref S[3113]) - J.Zn(J.Get(self, N.home, ref S[3114]), ref S[3115])));
if ((hp_509 > 18d)) { _ = J.Set(p_508, N.x, ref S[3121], (J.Xn(J.Get(self, N.home, ref S[3116]), ref S[3117]) + (((J.Xn(p_508, ref S[3118]) - J.Xn(J.Get(self, N.home, ref S[3119]), ref S[3120])) * 18d) / hp_509)));
_ = J.Set(p_508, N.z, ref S[3127], (J.Zn(J.Get(self, N.home, ref S[3122]), ref S[3123]) + (((J.Zn(p_508, ref S[3124]) - J.Zn(J.Get(self, N.home, ref S[3125]), ref S[3126])) * 18d) / hp_509)));
}
_ = J.Set(self, N.k, ref S[3131], J.Add(J.Get(self, N.k, ref S[3128]), (Val)(((J.N(J.Get(self, N.size, ref S[3129])) - J.N(J.Get(self, N.k, ref S[3130]))) * Lib.Min(1d, (J.N(dt_505) * 6d))))));
double cr_510 = (0.6d + (J.N(J.Get(self, N.k, ref S[3132])) * 0.75d));
_ = J.M(J.Get(J.Get(self, N.capMesh, ref S[3133]), N.scale, ref S[3134]), N.set, ref S[3135], cr_510, (cr_510 * 0.6d), cr_510);
_ = J.Set(J.Get(self, N.capMesh, ref S[3139]), N.visible, ref S[3140], (J.N(J.Get(self, N.k, ref S[3138])) > 0.08d));
_ = Lib.Object_assign(J.Get(self, N.plat, ref S[3141]), J.O(L20, J.X(p_508, ref S[3142]), J.Z(p_508, ref S[3143]), (cr_510 * 0.95d), ((J.Yn(p_508, ref S[3144]) + 3.2d) + (cr_510 * 0.6d)), (J.N(J.Get(self, N.size, ref S[3146])) > 0d), (14d + (J.N(J.Get(self, N.size, ref S[3147])) * 4d))));
_ = J.Set(J.Get(self, N.plat, ref S[3151]), N.bottom, ref S[3152], (J.N(J.Get(J.Get(self, N.plat, ref S[3149]), N.top, ref S[3150])) - 0.4d));
_ = J.M(J.Get(J.Get(self, N.capM, ref S[3153]), N.emissive, ref S[3154]), N.setHex, ref S[3155], ((J.Gn(self, N.hitT, ref S[3157]) > 0d) ? 9054778d : ((J.N(J.Get(self, N.bare, ref S[3159])) > 0d) ? 0d : 1704968d)));
if (J.NN(out Val t160, J.Get(J.Get(J.Get(self, N.head, ref S[3160]), N.material, ref S[3161]), N.emissive, ref S[3162])) && J.NN(out Val t161, J.Get(t160, N.setHex, ref S[3163]))) { _ = J.CS(t161, t160, (((J.N(J.Get(self, N.bare, ref S[3165])) > 0d) && (J.Gn(self, N.hitT, ref S[3167]) > 0d)) ? 6965818d : 0d)); }
_ = J.M(J.Get(J.Get(self, N.obj, ref S[3168]), N.position, ref S[3169]), N.copy, ref S[3170], p_508);
_ = J.Set(J.Get(J.Get(self, N.obj, ref S[3179]), N.rotation, ref S[3180]), N.y, ref S[3181], Lib.Atan2((J.Xn(J.Get(pl_507, N.pos, ref S[3173]), ref S[3174]) - J.Xn(p_508, ref S[3175])), (J.Zn(J.Get(pl_507, N.pos, ref S[3176]), ref S[3177]) - J.Zn(p_508, ref S[3178]))));
_ = J.Set(J.Get(J.Get(self, N.obj, ref S[3187]), N.rotation, ref S[3188]), N.z, ref S[3189], ((J.N(J.Get(self, N.bare, ref S[3185])) > 0d) ? (Lib.Sin((J.N(J.Get(self, N.t, ref S[3186])) * 6d)) * 0.15d) : 0d));
_ = J.M(self, N.touch, ref S[3190], 1.4d, 3d);
return default(Val);
}
public static Val Sporeking_50_fireAt(Val self, Val pos_521, Val r_522) { if ((!J.T(J.Get(self, N.awake, ref S[3191])) || (J.N(J.M(pos_521, N.distanceTo, ref S[3194], J.M(self, N.hitSphere, ref S[3195]))) > J.N(J.Add((Val)(2.8d), r_522))))) { return (Val)(false);
}
if (J.T(J.Get(self, N.open, ref S[3196]))) { _ = J.M(self, N.hurt, ref S[3197], 1d, pos_521);
} else { _ = J.M(self, N.burn, ref S[3198], pos_521);
}
return (Val)(true);
}
public static Val Sporeking_50_waterAt(Val self, Val pos_523, Val r_524) { if ((!J.T(J.Get(self, N.awake, ref S[3199])) || (J.N(J.M(pos_523, N.distanceTo, ref S[3202], J.M(self, N.hitSphere, ref S[3203]))) > J.N(J.Add((Val)(2.8d), r_524))))) { return (Val)(false);
}
if (J.T(J.Get(self, N.open, ref S[3204]))) { _ = J.M(self, N.hurt, ref S[3205], 1d, pos_523);
} else if ((J.N(J.Get(self, N.size, ref S[3207])) < 3d)) { _ = (J.N(J.Set(self, N.size, ref S[3209], J.N(J.Get(self, N.size, ref S[3208])) + 1d)) - 1d);
_ = M_audio.sfx_20((Val)("tide"), default(Val));
_ = J.M(J.Get(self, N.G, ref S[3210]), N.hintOnce, ref S[3211], "king-grow", "Water only makes its cap grow back.", 5d);
} else { _ = J.M(self, N.clang, ref S[3212], pos_523);
}

return (Val)(true);
}
public static Val Sporeking_50_gust(Val self, Val pl_525, Val f_526) { if ((!J.T(J.Get(self, N.awake, ref S[3213])) || !J.T(J.Get(self, N.open, ref S[3214])))) { return default(Val);
}
double dx_527 = (J.Xn(J.Get(self, N.pos, ref S[3215]), ref S[3216]) - J.Xn(J.Get(pl_525, N.pos, ref S[3217]), ref S[3218]));
double dz_528 = (J.Zn(J.Get(self, N.pos, ref S[3219]), ref S[3220]) - J.Zn(J.Get(pl_525, N.pos, ref S[3221]), ref S[3222]));
double d_529 = (J.T(out double t164, Lib.Hypot(dx_527, dz_528)) ? t164 : 1d);
if (((d_529 < 11d) && ((((dx_527 * J.Xn(f_526, ref S[3225])) + (dz_528 * J.Zn(f_526, ref S[3226]))) / d_529) > 0.6d))) { _ = J.M(self, N.hurt, ref S[3227], 1d, J.M(J.M(self, N.hitSphere, ref S[3228]), N.clone, ref S[3229]));
}
return default(Val);
}
public static Val Sporeking_50_pound(Val self, Val p_530) { if (((J.T(J.Get(self, N.awake, ref S[3230])) && J.T(J.Get(self, N.open, ref S[3231]))) && (Lib.Hypot((J.Xn(p_530, ref S[3238]) - J.Xn(J.Get(self, N.pos, ref S[3239]), ref S[3240])), (J.Zn(p_530, ref S[3241]) - J.Zn(J.Get(self, N.pos, ref S[3242]), ref S[3243]))) < 3d))) { _ = J.M(self, N.hurt, ref S[3244], 2d, J.M(J.M(self, N.hitSphere, ref S[3245]), N.clone, ref S[3246]));
}
return default(Val);
}
public static Val Sporeking_50_solidHit(Val self, Val pos_531) { return (J.T(out Val t165, J.Get(self, N.awake, ref S[3247])) ? (Val)((J.N(J.M(pos_531, N.distanceTo, ref S[3250], J.M(self, N.hitSphere, ref S[3251]))) < 2d)) : t165);
}
public static Val Sporeking_50_targets(Val self, Val consider_532, Val wantFire_533) { if ((J.T(J.Get(self, N.awake, ref S[3252])) && (J.T(wantFire_533) || J.T(J.Get(self, N.open, ref S[3253]))))) { _ = J.C(consider_532, J.M(J.M(self, N.hitSphere, ref S[3254]), N.clone, ref S[3255]), 0.5d);
}
return default(Val);
}
public static Val Maw_51_ctor(Val self, Val G_534) { _ = Guardian_35_ctor(self, G_534, "bub", "the Brine Maw", "bub", 6d, 3d);
_ = J.Set(self, N.heartKey, ref S[3256], "heart20");
_ = J.Set(self, N.intro, ref S[3257], "It breathes in the sea");
_ = J.Set(self, N.hint, ref S[3258], "Its shell turns every blow. Feed it a bubble when it gapes.");
_ = J.Set(self, N.home, ref S[3259], M_world.P_147((Val)("bub"), 16d, (-12d), 0d));
_ = J.M(J.Get(self, N.pos, ref S[3260]), N.copy, ref S[3261], J.Get(self, N.home, ref S[3262]));
_ = J.Set(self, N.phase, ref S[3263], "shut");
_ = J.Set(self, N.phT, ref S[3264], 4d);
_ = J.Set(self, N.shotT, ref S[3265], 1.5d);
_ = J.Set(self, N.choke, ref S[3266], 0d);
_ = J.Set(self, N.gape, ref S[3267], 0d);
_ = J.Set(self, N.wells, ref S[3268], Val.Null);
Val g_535 = J.Get(self, N.obj, ref S[3269]);
{ Val q_536 = J.M(M_beasts.BEASTS_24, N.maw, ref S[3270], g_535, M_beasts.skin_7(default(Val)));
_ = J.Set(self, N.lower, ref S[3272], J.Get(q_536, N.lower, ref S[3271]));
_ = J.Set(self, N.lid, ref S[3274], J.Get(q_536, N.lid, ref S[3273]));
}
_ = J.Set(self, N.pearlM, ref S[3275], (Val)new Three.MeshLambertMaterial(J.O(L10, 16051960d, 4864602d)));
_ = J.Set(self, N.pearl, ref S[3277], (Val)new Three.Mesh((Val)new Three.SphereGeometry(0.9d, 16d, 12d), J.Get(self, N.pearlM, ref S[3276])));
_ = J.M(J.Get(J.Get(self, N.pearl, ref S[3278]), N.position, ref S[3279]), N.set, ref S[3280], 0d, 1.6d, 0.2d);
_ = J.M(g_535, N.add, ref S[3281], J.Get(self, N.pearl, ref S[3282]));
_ = J.Set(self, N.glow, ref S[3283], M_fx.glowSprite_24((Val)(10152191d), 0.01d, 0.6d));
_ = J.M(J.Get(J.Get(self, N.glow, ref S[3284]), N.position, ref S[3285]), N.set, ref S[3286], 0d, 2d, 1.5d);
_ = J.M(g_535, N.add, ref S[3287], J.Get(self, N.glow, ref S[3288]));
_ = J.M(self, N.sleepPose, ref S[3289]);
return default(Val);
}
public static Val Maw_51_setup(Val self) { Val B_537 = default(Val);
Val h_538 = default(Val);
if ((J.T(J.Get(self, N.wells, ref S[3290])) || !J.T(J.Get(J.Get(self, N.G, ref S[3291]), N.bub, ref S[3292])))) { return default(Val);
}
B_537 = J.Get(J.Get(self, N.G, ref S[3293]), N.bub, ref S[3294]);
h_538 = J.Get(self, N.home, ref S[3295]);
_ = J.Set(self, N.wells, ref S[3304], J.M(J.A(J.A((-7d), 7d), J.A(7d, 7d)), N.map, ref S[3296], J.F1((_169, p169_0) => { Val dx_539 = J.At(p169_0, 0d);
Val dz_540 = J.At(p169_0, 1d);
Val p_541 = J.M(J.M(h_538, N.clone, ref S[3297]), N.add, ref S[3298], (Val)new Three.Vector3(dx_539, 0d, dz_540));
_ = J.Set(p_541, N.y, ref S[3302], M_world.groundAt_144(J.Xn(p_541, ref S[3299]), J.Zn(p_541, ref S[3300]), (J.Yn(p_541, ref S[3301]) + 6d)));
return J.M(B_537, N.addWell, ref S[3303], p_541, 2.6d);
})));
return default(Val);
}
public static Val Maw_51_sleepPose(Val self) { _ = J.M(self, N.setup, ref S[3305]);
_ = J.M(J.Get(self, N.pos, ref S[3306]), N.copy, ref S[3307], J.Get(self, N.home, ref S[3308]));
_ = J.Set(J.Get(self, N.pos, ref S[3316]), N.y, ref S[3317], M_world.groundAt_144(J.Xn(J.Get(self, N.home, ref S[3310]), ref S[3311]), J.Zn(J.Get(self, N.home, ref S[3312]), ref S[3313]), (J.Yn(J.Get(self, N.home, ref S[3314]), ref S[3315]) + 5d)));
_ = J.Set(self, N.phase, ref S[3318], "shut");
_ = J.Set(self, N.phT, ref S[3319], 4d);
_ = J.Set(self, N.choke, ref S[3320], 0d);
_ = J.M(J.Get(J.Get(self, N.obj, ref S[3321]), N.position, ref S[3322]), N.copy, ref S[3323], J.Get(self, N.pos, ref S[3324]));
_ = J.Set(J.Get(self, N.obj, ref S[3327]), N.visible, ref S[3328], !J.T(J.Get(self, N.dead, ref S[3326])));
_ = J.Set(J.Get(J.Get(self, N.lid, ref S[3331]), N.rotation, ref S[3332]), N.x, ref S[3333], 0d);
return default(Val);
}
public static Val Maw_51_get_open(Val self) { return (Val)((J.Gn(self, N.choke, ref S[3335]) > 0d));
}
public static Val Maw_51_close(Val self) { _ = J.Set(self, N.choke, ref S[3337], Lib.Min(J.Gn(self, N.choke, ref S[3336]), 0.4d));
return default(Val);
}
public static Val Maw_51_mouth(Val self) { return J.M(v3b_31, N.set, ref S[3338], (J.Xn(J.Get(self, N.pos, ref S[3339]), ref S[3340]) + (Lib.Sin(J.Yn(J.Get(J.Get(self, N.obj, ref S[3341]), N.rotation, ref S[3342]), ref S[3343])) * 2.4d)), (J.Yn(J.Get(self, N.pos, ref S[3344]), ref S[3345]) + 1.8d), (J.Zn(J.Get(self, N.pos, ref S[3346]), ref S[3347]) + (Lib.Cos(J.Yn(J.Get(J.Get(self, N.obj, ref S[3348]), N.rotation, ref S[3349]), ref S[3350])) * 2.4d)));
}
public static Val Maw_51_hitSphere(Val self) { return J.M(v3b_31, N.set, ref S[3351], J.X(J.Get(self, N.pos, ref S[3352]), ref S[3353]), (J.Yn(J.Get(self, N.pos, ref S[3354]), ref S[3355]) + 1.8d), J.Z(J.Get(self, N.pos, ref S[3356]), ref S[3357]));
}
public static Val Maw_51_update(Val self, Val dt_542) { if (!J.T(J.M(self, N.tick, ref S[3358], dt_542))) { return default(Val);
}
Val G_543 = J.Get(self, N.G, ref S[3359]);
Val pl_544 = J.Get(G_543, N.player, ref S[3360]);
Val p_545 = J.Get(self, N.pos, ref S[3361]);
Val B_546 = J.Get(G_543, N.bub, ref S[3362]);
if ((J.Gn(self, N.choke, ref S[3364]) > 0d)) { _ = J.Set(self, N.choke, ref S[3366], (J.Gn(self, N.choke, ref S[3365]) - J.N(dt_542)));
if ((J.Gn(self, N.choke, ref S[3368]) <= 0d)) { _ = J.Set(self, N.phase, ref S[3369], "shut");
_ = J.Set(self, N.phT, ref S[3370], 4.5d);
_ = J.Set(self, N.took, ref S[3371], 0d);
_ = J.M(self, N.ringOut, ref S[3372], p_545, 10152191d, 9d);
}
} else if ((J.Set(self, N.phT, ref S[3376], (J.Gn(self, N.phT, ref S[3375]) - J.N(dt_542))) <= 0d)) { if (J.Eq(J.Get(self, N.phase, ref S[3377]), (Val)("shut"))) { _ = J.Set(self, N.phase, ref S[3378], "gape");
_ = J.Set(self, N.phT, ref S[3379], 4d);
_ = M_audio.sfx_20((Val)("gust"), default(Val));
_ = J.M(G_543, N.hintOnce, ref S[3380], "maw-gape", "It gapes and breathes in. Feed it a bubble!", 6d);
} else { _ = J.Set(self, N.phase, ref S[3381], "shut");
_ = J.Set(self, N.phT, ref S[3382], 5d);
}
}

if ((J.Gn(self, N.choke, ref S[3384]) <= 0d)) { _ = J.Set(J.Get(J.Get(self, N.obj, ref S[3393]), N.rotation, ref S[3394]), N.y, ref S[3395], Lib.Atan2((J.Xn(J.Get(pl_544, N.pos, ref S[3387]), ref S[3388]) - J.Xn(p_545, ref S[3389])), (J.Zn(J.Get(pl_544, N.pos, ref S[3390]), ref S[3391]) - J.Zn(p_545, ref S[3392]))));
}
if (((J.Eq(J.Get(self, N.phase, ref S[3396]), (Val)("shut")) && (J.Gn(self, N.choke, ref S[3398]) <= 0d)) && (J.Set(self, N.shotT, ref S[3402], (J.Gn(self, N.shotT, ref S[3401]) - J.N(dt_542))) <= 0d))) { _ = J.Set(self, N.shotT, ref S[3403], 1.7d);
_ = J.M(self, N.shoot, ref S[3404], J.M(J.M(self, N.mouth, ref S[3405]), N.clone, ref S[3406]), J.M(v3_30, N.set, ref S[3407], J.X(J.Get(pl_544, N.pos, ref S[3408]), ref S[3409]), (J.Yn(J.Get(pl_544, N.pos, ref S[3410]), ref S[3411]) + 1d), J.Z(J.Get(pl_544, N.pos, ref S[3412]), ref S[3413])), 9d, 10152191d);
}
if ((J.Eq(J.Get(self, N.phase, ref S[3414]), (Val)("gape")) && (J.Gn(self, N.choke, ref S[3416]) <= 0d))) { Val m_547 = J.M(self, N.mouth, ref S[3417]);
{ Arr t170 = J.It((J.T(out Val t171, (J.NN(out Val t172, B_546) ? J.Get(t172, N.bubbles, ref S[3418]) : default(Val))) ? t171 : J.A())); for (int it170 = 0; it170 < t170.n; it170++) { Val b_551 = t170.a[it170];
{ double dx_552 = (J.Xn(m_547, ref S[3419]) - J.Xn(J.Get(b_551, N.pos, ref S[3420]), ref S[3421]));
double dz_553 = (J.Zn(m_547, ref S[3422]) - J.Zn(J.Get(b_551, N.pos, ref S[3423]), ref S[3424]));
double d_554 = Lib.Hypot(dx_552, dz_553);
if ((d_554 < 16d)) { _ = J.Set(J.Tmp(out Val t173, J.Get(b_551, N.vel, ref S[3425])), N.x, ref S[3427], (J.Xn(t173, ref S[3426]) + (((dx_552 / Lib.Max(d_554, 0.1d)) * 9d) * J.N(dt_542))));
_ = J.Set(J.Tmp(out Val t174, J.Get(b_551, N.vel, ref S[3428])), N.z, ref S[3430], (J.Zn(t174, ref S[3429]) + (((dz_553 / Lib.Max(d_554, 0.1d)) * 9d) * J.N(dt_542))));
}
if (((d_554 < 2.6d) && (Math.Abs((J.Yn(J.Get(b_551, N.pos, ref S[3434]), ref S[3435]) - J.Yn(m_547, ref S[3436]))) < 4d))) { _ = J.M(B_546, N.pop, ref S[3437], b_551, true);
_ = J.Set(self, N.choke, ref S[3438], 6d);
_ = J.Set(self, N.took, ref S[3439], 0d);
_ = M_audio.sfx_20((Val)("clang"), default(Val));
_ = J.M(G_543, N.shake, ref S[3440], 0.4d);
_ = M_fx.burst_22(m_547, J.O(L0, 40d, 13169919d, 6d, 0.6d, 0.5d));
_ = J.M(J.Get(G_543, N.ui, ref S[3441]), N.banner, ref S[3442], "it chokes", "Now!", "Strike the pearl");
break;
}
} } }
double dx_548 = (J.Xn(m_547, ref S[3443]) - J.Xn(J.Get(pl_544, N.pos, ref S[3444]), ref S[3445]));
double dz_549 = (J.Zn(m_547, ref S[3446]) - J.Zn(J.Get(pl_544, N.pos, ref S[3447]), ref S[3448]));
double d_550 = Lib.Hypot(dx_548, dz_549);
if ((((d_550 < 11d) && (d_550 > 1d)) && J.T(J.Get(pl_544, N.grounded, ref S[3449])))) { _ = J.Set(J.Tmp(out Val t175, J.Get(pl_544, N.pos, ref S[3450])), N.x, ref S[3452], (J.Xn(t175, ref S[3451]) + (((dx_548 / d_550) * 2.2d) * J.N(dt_542))));
_ = J.Set(J.Tmp(out Val t176, J.Get(pl_544, N.pos, ref S[3453])), N.z, ref S[3455], (J.Zn(t176, ref S[3454]) + (((dz_549 / d_550) * 2.2d) * J.N(dt_542))));
}
if ((Lib.Random() < (J.N(dt_542) * 30d))) { _ = M_fx.spawn_19(J.M(v3_30, N.set, ref S[3456], (J.Xn(m_547, ref S[3457]) + ((Lib.Random() - 0.5d) * 12d)), (J.Yn(m_547, ref S[3458]) + (Lib.Random() * 3d)), (J.Zn(m_547, ref S[3459]) + ((Lib.Random() - 0.5d) * 12d))), J.O(L5, ((J.Xn(m_547, ref S[3460]) - J.Xn(v3_30, ref S[3461])) * 0.6d), 0d, ((J.Zn(m_547, ref S[3462]) - J.Zn(v3_30, ref S[3463])) * 0.6d)), J.O(L6, 13169919d, 0.5d, 0.25d));
}
}
_ = J.Set(self, N.gape, ref S[3469], (J.Gn(self, N.gape, ref S[3464]) + ((((J.Gn(self, N.choke, ref S[3466]) > 0d) ? 1.1d : (J.Eq(J.Get(self, N.phase, ref S[3467]), (Val)("gape")) ? 0.55d : 0d)) - J.Gn(self, N.gape, ref S[3468])) * Lib.Min(1d, (J.N(dt_542) * 5d)))));
_ = J.Set(J.Get(J.Get(self, N.lid, ref S[3473]), N.rotation, ref S[3474]), N.x, ref S[3475], (-J.Gn(self, N.gape, ref S[3472])));
_ = J.M(J.Get(J.Get(self, N.pearlM, ref S[3476]), N.emissive, ref S[3477]), N.setHex, ref S[3478], ((J.Gn(self, N.hitT, ref S[3480]) > 0d) ? 16765562d : ((J.Gn(self, N.choke, ref S[3482]) > 0d) ? 9075354d : 2763322d)));
_ = J.M(J.Get(J.Get(self, N.glow, ref S[3483]), N.scale, ref S[3484]), N.setScalar, ref S[3485], ((J.Gn(self, N.choke, ref S[3487]) > 0d) ? 5d : 0.01d));
_ = J.M(self, N.touch, ref S[3488], 3d, 3d);
return default(Val);
}
public static Val Maw_51_fireAt(Val self, Val pos_555, Val r_556) { if ((!J.T(J.Get(self, N.awake, ref S[3489])) || (J.N(J.M(pos_555, N.distanceTo, ref S[3492], J.M(self, N.hitSphere, ref S[3493]))) > J.N(J.Add((Val)(3.4d), r_556))))) { return (Val)(false);
}
if (J.T(J.Get(self, N.open, ref S[3494]))) { _ = J.M(self, N.hurt, ref S[3495], 1d, pos_555);
} else { _ = J.M(self, N.clang, ref S[3496], pos_555);
}
return (Val)(true);
}
public static Val Maw_51_waterAt(Val self, Val pos_557, Val r_558) { if ((!J.T(J.Get(self, N.awake, ref S[3497])) || (J.N(J.M(pos_557, N.distanceTo, ref S[3500], J.M(self, N.hitSphere, ref S[3501]))) > J.N(J.Add((Val)(3.4d), r_558))))) { return (Val)(false);
}
if (J.T(J.Get(self, N.open, ref S[3502]))) { _ = J.M(self, N.hurt, ref S[3503], 1d, pos_557);
} else { _ = J.M(self, N.clang, ref S[3504], pos_557);
}
return (Val)(true);
}
public static Val Maw_51_gust(Val self, Val pl_559, Val f_560) { if ((!J.T(J.Get(self, N.awake, ref S[3505])) || !J.T(J.Get(self, N.open, ref S[3506])))) { return default(Val);
}
double dx_561 = (J.Xn(J.Get(self, N.pos, ref S[3507]), ref S[3508]) - J.Xn(J.Get(pl_559, N.pos, ref S[3509]), ref S[3510]));
double dz_562 = (J.Zn(J.Get(self, N.pos, ref S[3511]), ref S[3512]) - J.Zn(J.Get(pl_559, N.pos, ref S[3513]), ref S[3514]));
double d_563 = (J.T(out double t178, Lib.Hypot(dx_561, dz_562)) ? t178 : 1d);
if (((d_563 < 11d) && ((((dx_561 * J.Xn(f_560, ref S[3517])) + (dz_562 * J.Zn(f_560, ref S[3518]))) / d_563) > 0.6d))) { _ = J.M(self, N.hurt, ref S[3519], 1d, J.M(J.M(self, N.hitSphere, ref S[3520]), N.clone, ref S[3521]));
}
return default(Val);
}
public static Val Maw_51_pound(Val self, Val p_564) { if (((J.T(J.Get(self, N.awake, ref S[3522])) && J.T(J.Get(self, N.open, ref S[3523]))) && (Lib.Hypot((J.Xn(p_564, ref S[3530]) - J.Xn(J.Get(self, N.pos, ref S[3531]), ref S[3532])), (J.Zn(p_564, ref S[3533]) - J.Zn(J.Get(self, N.pos, ref S[3534]), ref S[3535]))) < 3.6d))) { _ = J.M(self, N.hurt, ref S[3536], 2d, J.M(J.M(self, N.hitSphere, ref S[3537]), N.clone, ref S[3538]));
}
return default(Val);
}
public static Val Maw_51_solidHit(Val self, Val pos_565) { return (J.T(out Val t179, J.Get(self, N.awake, ref S[3539])) ? (Val)((J.N(J.M(pos_565, N.distanceTo, ref S[3542], J.M(self, N.hitSphere, ref S[3543]))) < 2.6d)) : t179);
}
public static Val Maw_51_targets(Val self, Val consider_566, Val wantFire_567, Val wantWater_568) { if ((J.T(J.Get(self, N.awake, ref S[3544])) && J.T(J.Get(self, N.open, ref S[3545])))) { _ = J.C(consider_566, J.M(J.M(self, N.hitSphere, ref S[3546]), N.clone, ref S[3547]), 0.5d);
}
return default(Val);
}
public static Val Toad_52_ctor(Val self, Val G_569) { _ = Guardian_35_ctor(self, G_569, "tee", "the Anvil Toad", "tee", 6d, 3d);
_ = J.Set(self, N.heartKey, ref S[3548], "heart21");
_ = J.Set(self, N.intro, ref S[3549], "It weighs as much as two stones");
_ = J.Set(self, N.hint, ref S[3550], "Its hide turns every blow. Weigh down the pan it sits on: when it leaps, the scale cannot tip, and it falls.");
_ = J.Set(self, N.home, ref S[3551], M_world.P_147((Val)("tee"), 16d, (-12d), 0d));
_ = J.M(J.Get(self, N.pos, ref S[3552]), N.copy, ref S[3553], J.Get(self, N.home, ref S[3554]));
_ = J.Set(self, N.sc, ref S[3555], Val.Null);
_ = J.Set(self, N.k, ref S[3556], 0d);
_ = J.Set(self, N.phase, ref S[3557], "sit");
_ = J.Set(self, N.phT, ref S[3558], 3.5d);
_ = J.Set(self, N.shotT, ref S[3559], 1.8d);
_ = J.Set(self, N.lie, ref S[3560], 0d);
_ = J.Set(self, N.flip, ref S[3561], 0d);
_ = J.Set(self, N.bellyM, ref S[3562], (Val)new Three.MeshLambertMaterial(J.O(L10, 14207120d, 0d)));
Val g_570 = J.Set(self, N.body, ref S[3563], (Val)new Three.Group());
_ = J.M(J.Get(self, N.obj, ref S[3564]), N.add, ref S[3565], g_570);
_ = J.M(M_beasts.BEASTS_24, N.toad, ref S[3566], g_570, J.Get(self, N.bellyM, ref S[3567]));
_ = J.Set(self, N.glow, ref S[3568], M_fx.glowSprite_24((Val)(15253600d), 0.01d, 0.6d));
_ = J.M(J.Get(J.Get(self, N.glow, ref S[3569]), N.position, ref S[3570]), N.set, ref S[3571], 0d, 0.6d, 0d);
_ = J.M(J.Get(self, N.obj, ref S[3572]), N.add, ref S[3573], J.Get(self, N.glow, ref S[3574]));
_ = J.M(self, N.sleepPose, ref S[3575]);
return default(Val);
}
public static Val Toad_52_setup(Val self) { if ((J.T(J.Get(self, N.sc, ref S[3576])) || !J.T(J.Get(J.Get(self, N.G, ref S[3577]), N.tee, ref S[3578])))) { return default(Val);
}
Val T_571 = J.Get(J.Get(self, N.G, ref S[3579]), N.tee, ref S[3580]);
_ = J.Set(self, N.sc, ref S[3584], J.M(T_571, N.addScale, ref S[3581], J.M(T_571, N.pivotOver, ref S[3582], J.Get(self, N.home, ref S[3583])), (Val)new Three.Vector3(1d, 0d, 0d), (Val)J.O0()));
return default(Val);
}
public static Val Toad_52_panPos(Val self, Val k_572) { return J.Get(J.Get(J.GetK(J.Get(J.Get(self, N.sc, ref S[3585]), N.pans, ref S[3586]), k_572), N.g, ref S[3587]), N.position, ref S[3588]);
}
public static Val Toad_52_sleepPose(Val self) { _ = J.M(self, N.setup, ref S[3589]);
if (!J.T(J.Get(self, N.sc, ref S[3590]))) { return default(Val);
}
Val sc_573 = J.Get(self, N.sc, ref S[3591]);
_ = J.Set(self, N.k, ref S[3592], 0d);
_ = J.Set(self, N.phase, ref S[3593], "sit");
_ = J.Set(self, N.phT, ref S[3594], 3.5d);
_ = J.Set(self, N.lie, ref S[3595], 0d);
_ = J.Set(self, N.flip, ref S[3596], 0d);
_ = J.SetK(J.Get(sc_573, N.extra, ref S[3599]), 0d, (J.T(J.Get(self, N.dead, ref S[3598])) ? 0d : 4d));
_ = J.SetK(J.Get(sc_573, N.extra, ref S[3601]), 1d, 0d);
_ = J.M(J.Get(self, N.pos, ref S[3602]), N.copy, ref S[3603], J.M(J.Get(J.Get(self, N.G, ref S[3604]), N.tee, ref S[3605]), N.panPosAt, ref S[3606], sc_573, 0d));
_ = J.M(J.Get(J.Get(self, N.obj, ref S[3607]), N.position, ref S[3608]), N.copy, ref S[3609], J.Get(self, N.pos, ref S[3610]));
_ = J.Set(J.Get(self, N.obj, ref S[3613]), N.visible, ref S[3614], !J.T(J.Get(self, N.dead, ref S[3612])));
_ = J.Set(J.Get(J.Get(self, N.body, ref S[3617]), N.rotation, ref S[3618]), N.z, ref S[3619], 0d);
return default(Val);
}
public static Val Toad_52_get_open(Val self) { return (Val)(J.Eq(J.Get(self, N.phase, ref S[3620]), (Val)("lie")));
}
public static Val Toad_52_close(Val self) { _ = J.Set(self, N.lie, ref S[3622], Lib.Min(J.Gn(self, N.lie, ref S[3621]), 0.4d));
return default(Val);
}
public static Val Toad_52_hitSphere(Val self) { return J.M(v3b_31, N.set, ref S[3623], J.X(J.Get(self, N.pos, ref S[3624]), ref S[3625]), (J.Yn(J.Get(self, N.pos, ref S[3626]), ref S[3627]) + 1.2d), J.Z(J.Get(self, N.pos, ref S[3628]), ref S[3629]));
}
public static Val Toad_52_defeat(Val self) { if (J.T(J.Get(self, N.sc, ref S[3630]))) { _ = J.Set(J.Get(self, N.sc, ref S[3632]), N.extra, ref S[3633], J.A(0d, 0d));
}
_ = Guardian_35_defeat(self);
return default(Val);
}
public static Val Toad_52_update(Val self, Val dt_574) { _ = J.M(self, N.setup, ref S[3634]);
if ((!J.T(J.M(self, N.tick, ref S[3635], dt_574)) || !J.T(J.Get(self, N.sc, ref S[3636])))) { return default(Val);
}
Val G_575 = J.Get(self, N.G, ref S[3637]);
Val pl_576 = J.Get(G_575, N.player, ref S[3638]);
Val sc_577 = J.Get(self, N.sc, ref S[3639]);
Val T_578 = J.Get(G_575, N.tee, ref S[3640]);
Val p_579 = J.Get(self, N.pos, ref S[3641]);
if (J.Eq(J.Get(self, N.phase, ref S[3642]), (Val)("sit"))) { _ = J.M(p_579, N.copy, ref S[3643], J.M(self, N.panPos, ref S[3644], J.Get(self, N.k, ref S[3645])));
_ = J.SetK(J.Get(sc_577, N.extra, ref S[3648]), J.Get(self, N.k, ref S[3647]), 4d);
_ = J.SetK(J.Get(sc_577, N.extra, ref S[3651]), (1d - J.N(J.Get(self, N.k, ref S[3650]))), 0d);
_ = J.Set(J.Get(J.Get(self, N.obj, ref S[3660]), N.rotation, ref S[3661]), N.y, ref S[3662], Lib.Atan2((J.Xn(J.Get(pl_576, N.pos, ref S[3654]), ref S[3655]) - J.Xn(p_579, ref S[3656])), (J.Zn(J.Get(pl_576, N.pos, ref S[3657]), ref S[3658]) - J.Zn(p_579, ref S[3659]))));
if ((J.Set(self, N.shotT, ref S[3666], (J.Gn(self, N.shotT, ref S[3665]) - J.N(dt_574))) <= 0d)) { _ = J.Set(self, N.shotT, ref S[3667], 1.8d);
_ = J.M(self, N.shoot, ref S[3668], J.M(v3_30, N.set, ref S[3669], J.X(p_579, ref S[3670]), (J.Yn(p_579, ref S[3671]) + 1.8d), J.Z(p_579, ref S[3672])), J.M(J.M(v3b_31, N.set, ref S[3673], J.X(J.Get(pl_576, N.pos, ref S[3674]), ref S[3675]), (J.Yn(J.Get(pl_576, N.pos, ref S[3676]), ref S[3677]) + 1d), J.Z(J.Get(pl_576, N.pos, ref S[3678]), ref S[3679])), N.clone, ref S[3680]), 11d, 15253600d, 0.35d);
}
if ((J.Set(self, N.phT, ref S[3684], (J.Gn(self, N.phT, ref S[3683]) - J.N(dt_574))) <= 0d)) { _ = J.Set(self, N.phase, ref S[3685], "leap");
_ = J.Set(self, N.phT, ref S[3686], 0d);
_ = J.Set(self, N.from, ref S[3688], J.M(p_579, N.clone, ref S[3687]));
_ = J.SetK(J.Get(sc_577, N.extra, ref S[3691]), J.Get(self, N.k, ref S[3690]), 0d);
_ = J.Set(self, N.k, ref S[3693], (1d - J.N(J.Get(self, N.k, ref S[3692]))));
_ = M_audio.sfx_20((Val)("jump"), default(Val));
}
} else if (J.Eq(J.Get(self, N.phase, ref S[3694]), (Val)("leap"))) { double u_580 = Lib.Min(1d, J.Set(self, N.phT, ref S[3696], (J.Gn(self, N.phT, ref S[3695]) + (J.N(dt_574) / 0.9d))));
Val to_581 = J.M(self, N.panPos, ref S[3697], J.Get(self, N.k, ref S[3698]));
_ = J.M(p_579, N.lerpVectors, ref S[3699], J.Get(self, N.from, ref S[3700]), to_581, u_580);
_ = J.Set(p_579, N.y, ref S[3702], (J.Yn(p_579, ref S[3701]) + (Lib.Sin((u_580 * Math.PI)) * 6d)));
if ((u_580 >= 1d)) { Val other_582 = J.M(T_578, N.weight, ref S[3703], sc_577, (1d - J.N(J.Get(self, N.k, ref S[3704]))));
Val here_583 = J.Add(J.M(T_578, N.weight, ref S[3705], sc_577, J.Get(self, N.k, ref S[3706])), (Val)(4d));
if (((J.N(other_582) - J.N(here_583)) >= 0.5d)) { _ = J.Set(self, N.phase, ref S[3707], "fall");
_ = J.Set(self, N.phT, ref S[3708], 0d);
_ = J.Set(self, N.from, ref S[3710], J.M(p_579, N.clone, ref S[3709]));
Val f_584 = J.M(J.M(J.Get(sc_577, N.pivot, ref S[3711]), N.clone, ref S[3712]), N.addScaledVector, ref S[3713], J.Get(sc_577, N.side, ref S[3714]), 4.5d);
_ = J.Set(f_584, N.y, ref S[3718], M_world.groundAt_144(J.Xn(f_584, ref S[3715]), J.Zn(f_584, ref S[3716]), J.Yn(f_584, ref S[3717])));
_ = J.Set(self, N.fallTo, ref S[3719], f_584);
_ = M_audio.sfx_20((Val)("clang"), default(Val));
_ = J.M(G_575, N.shake, ref S[3720], 0.3d);
_ = J.M(J.Get(G_575, N.ui, ref S[3721]), N.banner, ref S[3722], "the scale holds", "It bounces off!", "Strike while it is on its back");
} else { _ = J.SetK(J.Get(sc_577, N.extra, ref S[3725]), J.Get(self, N.k, ref S[3724]), 4d);
_ = J.Set(sc_577, N.snapT, ref S[3726], 0.4d);
_ = J.Set(self, N.phase, ref S[3727], "sit");
_ = J.Set(self, N.phT, ref S[3728], 3.5d);
_ = M_audio.sfx_20((Val)("clang"), default(Val));
_ = J.M(G_575, N.shake, ref S[3729], 0.4d);
_ = M_input.rumble_8(0.5d, 0.5d, 200d);
_ = J.M(self, N.ringOut, ref S[3730], J.M(J.M(v3_30, N.set, ref S[3731], J.X(J.Get(sc_577, N.pivot, ref S[3732]), ref S[3733]), M_world.groundAt_144(J.Xn(J.Get(sc_577, N.pivot, ref S[3734]), ref S[3735]), J.Zn(J.Get(sc_577, N.pivot, ref S[3736]), ref S[3737]), J.Yn(J.Get(sc_577, N.pivot, ref S[3738]), ref S[3739])), J.Z(J.Get(sc_577, N.pivot, ref S[3740]), ref S[3741])), N.clone, ref S[3742]), 15253600d, 9d);
if (J.Eq(J.Get(pl_576, N.standingOn, ref S[3743]), J.Get(J.At(J.Get(sc_577, N.pans, ref S[3744]), (1d - J.N(J.Get(self, N.k, ref S[3745])))), N.plat, ref S[3746]))) { _ = J.M(T_578, N.fling, ref S[3747], sc_577, 1d);
}
_ = J.M(G_575, N.hintOnce, ref S[3748], "toad-slam", "Its leap sinks the pan it lands on. Weigh down the pan it sits on first.", 8d);
}
}
} else if (J.Eq(J.Get(self, N.phase, ref S[3749]), (Val)("fall"))) { double u_585 = Lib.Min(1d, J.Set(self, N.phT, ref S[3751], (J.Gn(self, N.phT, ref S[3750]) + (J.N(dt_574) / 0.7d))));
_ = J.M(p_579, N.lerpVectors, ref S[3752], J.Get(self, N.from, ref S[3753]), J.Get(self, N.fallTo, ref S[3754]), u_585);
_ = J.Set(p_579, N.y, ref S[3756], (J.Yn(p_579, ref S[3755]) + (Lib.Sin((u_585 * Math.PI)) * 3d)));
_ = J.Set(self, N.flip, ref S[3757], u_585);
if ((u_585 >= 1d)) { _ = J.Set(self, N.phase, ref S[3758], "lie");
_ = J.Set(self, N.lie, ref S[3759], 5d);
_ = J.Set(self, N.took, ref S[3760], 0d);
_ = J.M(G_575, N.shake, ref S[3761], 0.5d);
_ = J.M(self, N.ringOut, ref S[3762], J.M(p_579, N.clone, ref S[3763]), 15253600d, 8d);
}
} else if (J.Eq(J.Get(self, N.phase, ref S[3764]), (Val)("lie"))) { _ = J.Set(self, N.flip, ref S[3765], 1d);
if ((J.Set(self, N.lie, ref S[3769], (J.Gn(self, N.lie, ref S[3768]) - J.N(dt_574))) <= 0d)) { _ = J.Set(sc_577, N.water, ref S[3770], J.A(0d, 0d));
_ = J.Set(sc_577, N.stone, ref S[3771], J.A(0d, 0d));
{ Arr t190 = J.It(J.Get(sc_577, N.pans, ref S[3772])); for (int it190 = 0; it190 < t190.n; it190++) { Val pn_586 = t190.a[it190];
{ _ = M_fx.burst_22(J.M(J.M(J.Get(J.Get(pn_586, N.g, ref S[3773]), N.position, ref S[3774]), N.clone, ref S[3775]), N.setY, ref S[3776], (J.Yn(J.Get(J.Get(pn_586, N.g, ref S[3777]), N.position, ref S[3778]), ref S[3779]) + 0.6d)), J.O(L0, 24d, 13154448d, 5d, 0.5d, 0.4d));
} } }
_ = M_audio.sfx_20((Val)("clang"), default(Val));
_ = J.Set(self, N.phase, ref S[3780], "leap");
_ = J.Set(self, N.phT, ref S[3781], 0d);
_ = J.Set(self, N.from, ref S[3783], J.M(p_579, N.clone, ref S[3782]));
_ = J.Set(self, N.k, ref S[3786], ((J.N(J.Get(sc_577, N.s, ref S[3785])) > 0d) ? 0d : 1d));
_ = J.Set(self, N.flip, ref S[3787], 0d);
}
}



_ = J.Set(J.Tmp(out Val t191, J.Get(J.Get(self, N.body, ref S[3788]), N.rotation, ref S[3789])), N.z, ref S[3796], (J.Zn(t191, ref S[3790]) + ((((J.Gn(self, N.flip, ref S[3792]) > 0.5d) ? Math.PI : 0d) - J.Zn(J.Get(J.Get(self, N.body, ref S[3793]), N.rotation, ref S[3794]), ref S[3795])) * Lib.Min(1d, (J.N(dt_574) * 8d)))));
_ = J.Set(J.Get(J.Get(self, N.body, ref S[3801]), N.position, ref S[3802]), N.y, ref S[3803], ((J.Gn(self, N.flip, ref S[3800]) > 0.5d) ? 2.4d : 0d));
_ = J.M(J.Get(J.Get(self, N.bellyM, ref S[3804]), N.emissive, ref S[3805]), N.setHex, ref S[3806], ((J.Gn(self, N.hitT, ref S[3808]) > 0d) ? 16765562d : (J.T(J.Get(self, N.open, ref S[3809])) ? 5917216d : 0d)));
_ = J.M(J.Get(J.Get(self, N.glow, ref S[3810]), N.scale, ref S[3811]), N.setScalar, ref S[3812], (J.T(J.Get(self, N.open, ref S[3813])) ? 5d : 0.01d));
_ = J.M(J.Get(J.Get(self, N.obj, ref S[3814]), N.position, ref S[3815]), N.copy, ref S[3816], p_579);
if ((J.Eq(J.Get(self, N.phase, ref S[3817]), (Val)("lie")) || J.Eq(J.Get(self, N.phase, ref S[3818]), (Val)("sit")))) { _ = J.M(self, N.touch, ref S[3819], 2.2d, 2.6d);
}
return default(Val);
}
public static Val Toad_52_fireAt(Val self, Val pos_587, Val r_588) { if ((!J.T(J.Get(self, N.awake, ref S[3820])) || (J.N(J.M(pos_587, N.distanceTo, ref S[3823], J.M(self, N.hitSphere, ref S[3824]))) > J.N(J.Add((Val)(2.8d), r_588))))) { return (Val)(false);
}
if (J.T(J.Get(self, N.open, ref S[3825]))) { _ = J.M(self, N.hurt, ref S[3826], 1d, pos_587);
} else { _ = J.M(self, N.clang, ref S[3827], pos_587);
}
return (Val)(true);
}
public static Val Toad_52_waterAt(Val self, Val pos_589, Val r_590) { if ((!J.T(J.Get(self, N.awake, ref S[3828])) || (J.N(J.M(pos_589, N.distanceTo, ref S[3831], J.M(self, N.hitSphere, ref S[3832]))) > J.N(J.Add((Val)(2.8d), r_590))))) { return (Val)(false);
}
if (J.T(J.Get(self, N.open, ref S[3833]))) { _ = J.M(self, N.hurt, ref S[3834], 1d, pos_589);
} else { _ = J.M(self, N.clang, ref S[3835], pos_589);
}
return (Val)(true);
}
public static Val Toad_52_gust(Val self, Val pl_591, Val f_592) { if ((!J.T(J.Get(self, N.awake, ref S[3836])) || !J.T(J.Get(self, N.open, ref S[3837])))) { return default(Val);
}
double dx_593 = (J.Xn(J.Get(self, N.pos, ref S[3838]), ref S[3839]) - J.Xn(J.Get(pl_591, N.pos, ref S[3840]), ref S[3841]));
double dz_594 = (J.Zn(J.Get(self, N.pos, ref S[3842]), ref S[3843]) - J.Zn(J.Get(pl_591, N.pos, ref S[3844]), ref S[3845]));
double d_595 = (J.T(out double t193, Lib.Hypot(dx_593, dz_594)) ? t193 : 1d);
if (((d_595 < 11d) && ((((dx_593 * J.Xn(f_592, ref S[3848])) + (dz_594 * J.Zn(f_592, ref S[3849]))) / d_595) > 0.6d))) { _ = J.M(self, N.hurt, ref S[3850], 1d, J.M(J.M(self, N.hitSphere, ref S[3851]), N.clone, ref S[3852]));
}
return default(Val);
}
public static Val Toad_52_pound(Val self, Val p_596) { if (((J.T(J.Get(self, N.awake, ref S[3853])) && J.T(J.Get(self, N.open, ref S[3854]))) && (Lib.Hypot((J.Xn(p_596, ref S[3861]) - J.Xn(J.Get(self, N.pos, ref S[3862]), ref S[3863])), (J.Zn(p_596, ref S[3864]) - J.Zn(J.Get(self, N.pos, ref S[3865]), ref S[3866]))) < 3.6d))) { _ = J.M(self, N.hurt, ref S[3867], 2d, J.M(J.M(self, N.hitSphere, ref S[3868]), N.clone, ref S[3869]));
}
return default(Val);
}
public static Val Toad_52_solidHit(Val self, Val pos_597) { return (J.T(out Val t194, J.Get(self, N.awake, ref S[3870])) ? (Val)((J.N(J.M(pos_597, N.distanceTo, ref S[3873], J.M(self, N.hitSphere, ref S[3874]))) < 2d)) : t194);
}
public static Val Toad_52_targets(Val self, Val consider_598) { if ((J.T(J.Get(self, N.awake, ref S[3875])) && J.T(J.Get(self, N.open, ref S[3876])))) { _ = J.C(consider_598, J.M(J.M(self, N.hitSphere, ref S[3877]), N.clone, ref S[3878]), 0.5d);
}
return default(Val);
}
public static Val Rumbleback_53_ctor(Val self, Val G_599) { _ = Guardian_35_ctor(self, G_599, "roll", "the Rumbleback", "roll", 6d, 3d);
_ = J.Set(self, N.heartKey, ref S[3879], "heart22");
_ = J.Set(self, N.intro, ref S[3880], "It rolls like the boulders do");
_ = J.Set(self, N.hint, ref S[3881], "Its shell turns every blow. Stop it as it rolls: mud or a Terra pillar in its way, and it tumbles onto its back.");
_ = J.Set(self, N.home, ref S[3882], M_world.P_147((Val)("roll"), (-22d), 22d, 0d));
_ = J.M(J.Get(self, N.pos, ref S[3883]), N.copy, ref S[3884], J.Get(self, N.home, ref S[3885]));
_ = J.Set(self, N.phase, ref S[3886], "watch");
_ = J.Set(self, N.phT, ref S[3887], 2.5d);
_ = J.Set(self, N.shotT, ref S[3888], 1.6d);
_ = J.Set(self, N.vel, ref S[3889], (Val)new Three.Vector3());
_ = J.Set(self, N.flip, ref S[3890], 0d);
_ = J.Set(self, N.daze, ref S[3891], 0d);
_ = J.Set(self, N.bellyM, ref S[3892], (Val)new Three.MeshLambertMaterial(J.O(L10, 14203024d, 0d)));
Val w_600 = J.Set(self, N.walk, ref S[3893], (Val)new Three.Group());
Val b_601 = J.Set(self, N.ball, ref S[3894], (Val)new Three.Group());
_ = J.M(J.Get(self, N.obj, ref S[3895]), N.add, ref S[3896], w_600, b_601);
_ = J.Set(b_601, N.visible, ref S[3897], false);
_ = J.Set(J.Get(b_601, N.position, ref S[3899]), N.y, ref S[3900], 1.9d);
_ = J.M(M_beasts.BEASTS_24, N.rumbleback, ref S[3901], w_600, b_601, J.Get(self, N.bellyM, ref S[3902]));
_ = J.Set(self, N.glow, ref S[3903], M_fx.glowSprite_24((Val)(14196848d), 0.01d, 0.6d));
_ = J.M(J.Get(J.Get(self, N.glow, ref S[3904]), N.position, ref S[3905]), N.set, ref S[3906], 0d, 1d, 0d);
_ = J.M(J.Get(self, N.obj, ref S[3907]), N.add, ref S[3908], J.Get(self, N.glow, ref S[3909]));
_ = J.M(self, N.sleepPose, ref S[3910]);
return default(Val);
}
public static Val Rumbleback_53_sleepPose(Val self) { _ = J.M(J.Get(self, N.pos, ref S[3911]), N.copy, ref S[3912], J.Get(self, N.home, ref S[3913]));
_ = J.Set(self, N.phase, ref S[3914], "watch");
_ = J.Set(self, N.phT, ref S[3915], 2.5d);
_ = J.Set(self, N.flip, ref S[3916], 0d);
_ = J.Set(self, N.daze, ref S[3917], 0d);
_ = J.M(J.Get(self, N.vel, ref S[3918]), N.set, ref S[3919], 0d, 0d, 0d);
_ = J.Set(J.Get(self, N.walk, ref S[3921]), N.visible, ref S[3922], true);
_ = J.Set(J.Get(self, N.ball, ref S[3924]), N.visible, ref S[3925], false);
_ = J.Set(J.Get(J.Get(self, N.walk, ref S[3928]), N.rotation, ref S[3929]), N.z, ref S[3930], 0d);
_ = J.Set(J.Get(J.Get(self, N.walk, ref S[3933]), N.position, ref S[3934]), N.y, ref S[3935], 0d);
_ = J.M(J.Get(J.Get(self, N.obj, ref S[3936]), N.position, ref S[3937]), N.copy, ref S[3938], J.Get(self, N.pos, ref S[3939]));
_ = J.Set(J.Get(self, N.obj, ref S[3942]), N.visible, ref S[3943], !J.T(J.Get(self, N.dead, ref S[3941])));
return default(Val);
}
public static Val Rumbleback_53_get_open(Val self) { return (Val)(J.Eq(J.Get(self, N.phase, ref S[3944]), (Val)("dazed")));
}
public static Val Rumbleback_53_close(Val self) { _ = J.Set(self, N.daze, ref S[3946], Lib.Min(J.Gn(self, N.daze, ref S[3945]), 0.4d));
return default(Val);
}
public static Val Rumbleback_53_hitSphere(Val self) { return J.M(v3b_31, N.set, ref S[3947], J.X(J.Get(self, N.pos, ref S[3948]), ref S[3949]), (J.Yn(J.Get(self, N.pos, ref S[3950]), ref S[3951]) + 1.2d), J.Z(J.Get(self, N.pos, ref S[3952]), ref S[3953]));
}
public static Val Rumbleback_53_stopped(Val self, Val why_602) { Val G_603 = J.Get(self, N.G, ref S[3954]);
_ = J.Set(self, N.phase, ref S[3955], "dazed");
_ = J.Set(self, N.daze, ref S[3956], 5d);
_ = J.Set(self, N.took, ref S[3957], 0d);
_ = J.M(J.Get(self, N.vel, ref S[3958]), N.set, ref S[3959], 0d, 0d, 0d);
_ = J.Set(J.Get(self, N.ball, ref S[3961]), N.visible, ref S[3962], false);
_ = J.Set(J.Get(self, N.walk, ref S[3964]), N.visible, ref S[3965], true);
_ = M_audio.sfx_20((Val)("thud"), default(Val));
_ = M_audio.sfx_20((Val)("clang"), default(Val));
_ = J.M(G_603, N.shake, ref S[3966], 0.5d);
_ = M_input.rumble_8(0.7d, 0.6d, 250d);
_ = M_fx.burst_22(J.M(J.M(J.Get(self, N.pos, ref S[3967]), N.clone, ref S[3968]), N.setY, ref S[3969], (J.Yn(J.Get(self, N.pos, ref S[3970]), ref S[3971]) + 1d)), J.O(L1, 40d, (J.Eq(why_602, (Val)("mud")) ? 6965808d : 11985770d), 7d, 0.7d, 0.5d, 3d));
_ = J.M(J.Get(G_603, N.ui, ref S[3972]), N.banner, ref S[3973], (J.Eq(why_602, (Val)("mud")) ? "stuck in the mud" : "it hits the pillar"), "It tumbles over!", "Strike while it is on its back");
return default(Val);
}
public static Val Rumbleback_53_update(Val self, Val dt_604) { if (!J.T(J.M(self, N.tick, ref S[3974], dt_604))) { return default(Val);
}
Val G_605 = J.Get(self, N.G, ref S[3975]);
Val pl_606 = J.Get(G_605, N.player, ref S[3976]);
Val p_607 = J.Get(self, N.pos, ref S[3977]);
Val R_608 = J.Get(G_605, N.roll, ref S[3978]);
Val toP_609 = J.M(v3_30, N.set, ref S[3979], (J.Xn(J.Get(pl_606, N.pos, ref S[3980]), ref S[3981]) - J.Xn(p_607, ref S[3982])), 0d, (J.Zn(J.Get(pl_606, N.pos, ref S[3983]), ref S[3984]) - J.Zn(p_607, ref S[3985])));
double dP_610 = (J.T(out double t203, J.N(J.M(toP_609, N.length, ref S[3986]))) ? t203 : 1d);
if (J.Eq(J.Get(self, N.phase, ref S[3987]), (Val)("watch"))) { _ = J.Set(J.Get(J.Get(self, N.obj, ref S[3992]), N.rotation, ref S[3993]), N.y, ref S[3994], Lib.Atan2(J.Xn(toP_609, ref S[3990]), J.Zn(toP_609, ref S[3991])));
if ((dP_610 > 6d)) { double nx_611 = (J.Xn(p_607, ref S[3995]) + (((J.Xn(toP_609, ref S[3996]) / dP_610) * 2.2d) * J.N(dt_604)));
double nz_612 = (J.Zn(p_607, ref S[3997]) + (((J.Zn(toP_609, ref S[3998]) / dP_610) * 2.2d) * J.N(dt_604)));
double gy_613 = M_world.groundAt_144(nx_611, nz_612, (J.Yn(p_607, ref S[3999]) + 2d));
if ((gy_613 > (J.Yn(p_607, ref S[4001]) - 2d))) { _ = J.Set(p_607, N.x, ref S[4002], nx_611);
_ = J.Set(p_607, N.z, ref S[4003], nz_612);
_ = J.Set(p_607, N.y, ref S[4004], gy_613);
}
}
if ((J.Set(self, N.shotT, ref S[4008], (J.Gn(self, N.shotT, ref S[4007]) - J.N(dt_604))) <= 0d)) { _ = J.Set(self, N.shotT, ref S[4009], 1.6d);
_ = J.M(self, N.shoot, ref S[4010], J.M(J.M(v3b_31, N.set, ref S[4011], J.X(p_607, ref S[4012]), (J.Yn(p_607, ref S[4013]) + 1.6d), J.Z(p_607, ref S[4014])), N.clone, ref S[4015]), (Val)new Three.Vector3(J.X(J.Get(pl_606, N.pos, ref S[4016]), ref S[4017]), (J.Yn(J.Get(pl_606, N.pos, ref S[4018]), ref S[4019]) + 1d), J.Z(J.Get(pl_606, N.pos, ref S[4020]), ref S[4021])), 10d, 12101768d, 0.4d);
}
if ((J.Set(self, N.phT, ref S[4025], (J.Gn(self, N.phT, ref S[4024]) - J.N(dt_604))) <= 0d)) { _ = J.Set(self, N.phase, ref S[4026], "curl");
_ = J.Set(self, N.phT, ref S[4027], 0.7d);
_ = M_audio.sfx_20((Val)("dodge"), default(Val));
}
} else if (J.Eq(J.Get(self, N.phase, ref S[4028]), (Val)("curl"))) { _ = J.M(J.Get(J.Get(self, N.walk, ref S[4029]), N.scale, ref S[4030]), N.setScalar, ref S[4031], Lib.Max(0.6d, (J.Xn(J.Get(J.Get(self, N.walk, ref S[4032]), N.scale, ref S[4033]), ref S[4034]) - J.N(dt_604))));
if ((Lib.Random() < (J.N(dt_604) * 30d))) { _ = M_fx.spawn_19(J.M(v3b_31, N.set, ref S[4035], (J.Xn(p_607, ref S[4036]) + ((Lib.Random() - 0.5d) * 3d)), (J.Yn(p_607, ref S[4037]) + 0.3d), (J.Zn(p_607, ref S[4038]) + ((Lib.Random() - 0.5d) * 3d))), J.O(L5, 0d, 2d, 0d), J.O(L6, 12101768d, 0.5d, 0.4d));
}
if ((J.Set(self, N.phT, ref S[4042], (J.Gn(self, N.phT, ref S[4041]) - J.N(dt_604))) <= 0d)) { _ = J.Set(self, N.phase, ref S[4043], "roll");
_ = J.Set(self, N.phT, ref S[4044], 3.2d);
_ = J.Set(J.Get(self, N.walk, ref S[4046]), N.visible, ref S[4047], false);
_ = J.M(J.Get(J.Get(self, N.walk, ref S[4048]), N.scale, ref S[4049]), N.setScalar, ref S[4050], 1d);
_ = J.Set(J.Get(self, N.ball, ref S[4052]), N.visible, ref S[4053], true);
_ = J.M(J.Get(self, N.vel, ref S[4054]), N.set, ref S[4055], ((J.Xn(toP_609, ref S[4056]) / dP_610) * 11d), 0d, ((J.Zn(toP_609, ref S[4057]) / dP_610) * 11d));
_ = M_audio.sfx_20((Val)("thud"), default(Val));
_ = J.M(G_605, N.hintOnce, ref S[4058], "roll-guard", "It rolls at you like a boulder. What stops a boulder?", 8d);
}
} else if (J.Eq(J.Get(self, N.phase, ref S[4059]), (Val)("roll"))) { double want_614 = Lib.Atan2(J.Xn(toP_609, ref S[4060]), J.Zn(toP_609, ref S[4061]));
double cur_615 = Lib.Atan2(J.Xn(J.Get(self, N.vel, ref S[4062]), ref S[4063]), J.Zn(J.Get(self, N.vel, ref S[4064]), ref S[4065]));
double dA_616 = (want_614 - cur_615);
_ = (dA_616 = Lib.Atan2(Lib.Sin(dA_616), Lib.Cos(dA_616)));
double a_617 = (cur_615 + Lib.Max(((-0.8d) * J.N(dt_604)), Lib.Min((0.8d * J.N(dt_604)), dA_616)));
_ = J.M(J.Get(self, N.vel, ref S[4066]), N.set, ref S[4067], (Lib.Sin(a_617) * 11d), 0d, (Lib.Cos(a_617) * 11d));
double nx_618 = (J.Xn(p_607, ref S[4068]) + (J.Xn(J.Get(self, N.vel, ref S[4069]), ref S[4070]) * J.N(dt_604)));
double nz_619 = (J.Zn(p_607, ref S[4071]) + (J.Zn(J.Get(self, N.vel, ref S[4072]), ref S[4073]) * J.N(dt_604)));
double gy_620 = M_world.groundAt_144(nx_618, nz_619, (J.Yn(p_607, ref S[4074]) + 2d));
if ((gy_620 < (J.Yn(p_607, ref S[4076]) - 3d))) { _ = J.M(J.Get(self, N.vel, ref S[4077]), N.multiplyScalar, ref S[4078], (-1d));
} else { _ = J.Set(p_607, N.x, ref S[4079], nx_618);
_ = J.Set(p_607, N.z, ref S[4080], nz_619);
_ = J.Set(p_607, N.y, ref S[4081], gy_620);
}
Val AX_621 = J.M(J.M(v3b_31, N.set, ref S[4082], J.Z(J.Get(self, N.vel, ref S[4083]), ref S[4084]), 0d, (-J.Xn(J.Get(self, N.vel, ref S[4085]), ref S[4086]))), N.normalize, ref S[4087]);
_ = J.M(J.Get(self, N.ball, ref S[4088]), N.rotateOnWorldAxis, ref S[4089], AX_621, ((11d * J.N(dt_604)) / 1.9d));
if (J.T((J.NN(out Val t207, R_608) ? J.M(t207, N.inMud, ref S[4090], p_607) : default(Val)))) { _ = J.M(self, N.stopped, ref S[4091], "mud");
return default(Val);
}
{ Arr t208 = J.It(J.Get(J.Get(G_605, N.spells, ref S[4092]), N.pillars, ref S[4093])); for (int it208 = 0; it208 < t208.n; it208++) { Val q_622 = t208.a[it208];
{ if ((((J.Gn(q_622, N.life, ref S[4095]) > 0d) && (J.N(J.Get(q_622, N.top, ref S[4098])) > (J.Yn(p_607, ref S[4099]) + 0.5d))) && (Lib.Hypot((J.Xn(q_622, ref S[4105]) - J.Xn(p_607, ref S[4106])), (J.Zn(q_622, ref S[4107]) - J.Zn(p_607, ref S[4108]))) < (J.Gn(q_622, N.r, ref S[4109]) + 1.9d)))) { _ = J.M(self, N.stopped, ref S[4110], "pillar");
return default(Val);
}
} } }
if ((Lib.Random() < (J.N(dt_604) * 20d))) { _ = M_fx.spawn_19(J.M(v3b_31, N.set, ref S[4111], J.X(p_607, ref S[4112]), (J.Yn(p_607, ref S[4113]) + 0.2d), J.Z(p_607, ref S[4114])), J.O(L5, ((-J.Xn(J.Get(self, N.vel, ref S[4115]), ref S[4116])) * 0.1d), 1.5d, ((-J.Zn(J.Get(self, N.vel, ref S[4117]), ref S[4118])) * 0.1d)), J.O(L6, 11049080d, 0.5d, 0.35d));
}
if ((J.Set(self, N.phT, ref S[4122], (J.Gn(self, N.phT, ref S[4121]) - J.N(dt_604))) <= 0d)) { _ = J.Set(self, N.phase, ref S[4123], "watch");
_ = J.Set(self, N.phT, ref S[4124], 2.2d);
_ = J.Set(J.Get(self, N.ball, ref S[4126]), N.visible, ref S[4127], false);
_ = J.Set(J.Get(self, N.walk, ref S[4129]), N.visible, ref S[4130], true);
}
} else if (J.Eq(J.Get(self, N.phase, ref S[4131]), (Val)("dazed"))) { if ((J.Set(self, N.daze, ref S[4135], (J.Gn(self, N.daze, ref S[4134]) - J.N(dt_604))) <= 0d)) { _ = J.Set(self, N.phase, ref S[4136], "watch");
_ = J.Set(self, N.phT, ref S[4137], 2.5d);
_ = J.M(self, N.ringOut, ref S[4138], J.M(p_607, N.clone, ref S[4139]), 14196848d, 9d);
_ = M_audio.sfx_20((Val)("clang"), default(Val));
}
}



_ = J.Set(self, N.flip, ref S[4143], (J.Gn(self, N.flip, ref S[4140]) + (((J.Eq(J.Get(self, N.phase, ref S[4141]), (Val)("dazed")) ? 1d : 0d) - J.Gn(self, N.flip, ref S[4142])) * Lib.Min(1d, (J.N(dt_604) * 8d)))));
_ = J.Set(J.Get(J.Get(self, N.walk, ref S[4147]), N.rotation, ref S[4148]), N.z, ref S[4149], (J.Gn(self, N.flip, ref S[4146]) * Math.PI));
_ = J.Set(J.Get(J.Get(self, N.walk, ref S[4153]), N.position, ref S[4154]), N.y, ref S[4155], (J.Gn(self, N.flip, ref S[4152]) * 1.9d));
_ = J.M(J.Get(J.Get(self, N.bellyM, ref S[4156]), N.emissive, ref S[4157]), N.setHex, ref S[4158], ((J.Gn(self, N.hitT, ref S[4160]) > 0d) ? 16765562d : (J.T(J.Get(self, N.open, ref S[4161])) ? 5917216d : 0d)));
_ = J.M(J.Get(J.Get(self, N.glow, ref S[4162]), N.scale, ref S[4163]), N.setScalar, ref S[4164], (J.T(J.Get(self, N.open, ref S[4165])) ? 5d : 0.01d));
_ = J.M(J.Get(J.Get(self, N.obj, ref S[4166]), N.position, ref S[4167]), N.copy, ref S[4168], p_607);
if (J.Eq(J.Get(self, N.phase, ref S[4169]), (Val)("roll"))) { _ = J.M(self, N.touch, ref S[4170], 2.3d, 3.6d);
} else if (!J.Eq(J.Get(self, N.phase, ref S[4171]), (Val)("dazed"))) { _ = J.M(self, N.touch, ref S[4172], 2d, 2.4d);
}

return default(Val);
}
public static Val Rumbleback_53_fireAt(Val self, Val pos_623, Val r_624) { if ((!J.T(J.Get(self, N.awake, ref S[4173])) || (J.N(J.M(pos_623, N.distanceTo, ref S[4176], J.M(self, N.hitSphere, ref S[4177]))) > J.N(J.Add((Val)(2.8d), r_624))))) { return (Val)(false);
}
if (J.T(J.Get(self, N.open, ref S[4178]))) { _ = J.M(self, N.hurt, ref S[4179], 1d, pos_623);
} else { _ = J.M(self, N.clang, ref S[4180], pos_623);
}
return (Val)(true);
}
public static Val Rumbleback_53_waterAt(Val self, Val pos_625, Val r_626) { if ((!J.T(J.Get(self, N.awake, ref S[4181])) || (J.N(J.M(pos_625, N.distanceTo, ref S[4184], J.M(self, N.hitSphere, ref S[4185]))) > J.N(J.Add((Val)(2.8d), r_626))))) { return (Val)(false);
}
if (J.T(J.Get(self, N.open, ref S[4186]))) { _ = J.M(self, N.hurt, ref S[4187], 1d, pos_625);
} else { _ = J.M(self, N.clang, ref S[4188], pos_625);
if (J.NN(out Val t213, J.Get(J.Get(self, N.G, ref S[4189]), N.roll, ref S[4190]))) { _ = J.M(t213, N.mud, ref S[4191], (J.Xn(J.Get(self, N.pos, ref S[4192]), ref S[4193]) + (J.Xn(J.Get(self, N.vel, ref S[4194]), ref S[4195]) * 0.15d)), (J.Zn(J.Get(self, N.pos, ref S[4196]), ref S[4197]) + (J.Zn(J.Get(self, N.vel, ref S[4198]), ref S[4199]) * 0.15d))); }
}
return (Val)(true);
}
public static Val Rumbleback_53_gust(Val self, Val pl_627, Val f_628) { if ((!J.T(J.Get(self, N.awake, ref S[4200])) || !J.T(J.Get(self, N.open, ref S[4201])))) { return default(Val);
}
double dx_629 = (J.Xn(J.Get(self, N.pos, ref S[4202]), ref S[4203]) - J.Xn(J.Get(pl_627, N.pos, ref S[4204]), ref S[4205]));
double dz_630 = (J.Zn(J.Get(self, N.pos, ref S[4206]), ref S[4207]) - J.Zn(J.Get(pl_627, N.pos, ref S[4208]), ref S[4209]));
double d_631 = (J.T(out double t214, Lib.Hypot(dx_629, dz_630)) ? t214 : 1d);
if (((d_631 < 11d) && ((((dx_629 * J.Xn(f_628, ref S[4212])) + (dz_630 * J.Zn(f_628, ref S[4213]))) / d_631) > 0.6d))) { _ = J.M(self, N.hurt, ref S[4214], 1d, J.M(J.M(self, N.hitSphere, ref S[4215]), N.clone, ref S[4216]));
}
return default(Val);
}
public static Val Rumbleback_53_pound(Val self, Val p_632) { if (((J.T(J.Get(self, N.awake, ref S[4217])) && J.T(J.Get(self, N.open, ref S[4218]))) && (Lib.Hypot((J.Xn(p_632, ref S[4225]) - J.Xn(J.Get(self, N.pos, ref S[4226]), ref S[4227])), (J.Zn(p_632, ref S[4228]) - J.Zn(J.Get(self, N.pos, ref S[4229]), ref S[4230]))) < 3.6d))) { _ = J.M(self, N.hurt, ref S[4231], 2d, J.M(J.M(self, N.hitSphere, ref S[4232]), N.clone, ref S[4233]));
}
return default(Val);
}
public static Val Rumbleback_53_solidHit(Val self, Val pos_633) { return (J.T(out Val t215, J.Get(self, N.awake, ref S[4234])) ? (Val)((J.N(J.M(pos_633, N.distanceTo, ref S[4237], J.M(self, N.hitSphere, ref S[4238]))) < 2.2d)) : t215);
}
public static Val Rumbleback_53_targets(Val self, Val consider_634) { if (!J.T(J.Get(self, N.awake, ref S[4239]))) { return default(Val);
}
if (J.T(J.Get(self, N.open, ref S[4240]))) { _ = J.C(consider_634, J.M(J.M(self, N.hitSphere, ref S[4241]), N.clone, ref S[4242]), 0.5d);
} else if ((J.Eq(J.Get(self, N.phase, ref S[4243]), (Val)("roll")) && J.Eq(J.Get(J.Get(J.Get(self, N.G, ref S[4244]), N.spells, ref S[4245]), N.kind, ref S[4246]), (Val)("terra")))) { _ = J.C(consider_634, J.M(J.M(J.Get(self, N.pos, ref S[4247]), N.clone, ref S[4248]), N.addScaledVector, ref S[4249], J.Get(self, N.vel, ref S[4250]), 0.45d), 0.5d);
} else if (J.Eq(J.Get(self, N.phase, ref S[4251]), (Val)("roll"))) { _ = J.C(consider_634, J.M(J.M(self, N.hitSphere, ref S[4252]), N.clone, ref S[4253]), 0.3d);
}


return default(Val);
}
public static Val Ringhorn_54_ctor(Val self, Val G_635) { _ = Guardian_35_ctor(self, G_635, "ring", "the Ringhorn", "ring", 6d, 2d);
_ = J.Set(self, N.heartKey, ref S[4254], "heart23");
_ = J.Set(self, N.intro, ref S[4255], "Its antlers turn every blow from the front");
_ = J.Set(self, N.hint, ref S[4256], "Blows from the front glance off its antlers. Send a spell in at one of the eye rings round its home: it comes out of the twin, behind the Ringhorn. Or get behind it while it rests after a charge.");
_ = J.Set(self, N.home, ref S[4257], M_world.P_147((Val)("ring"), (-20d), (-18d), 0d));
_ = J.M(J.Get(self, N.pos, ref S[4258]), N.copy, ref S[4259], J.Get(self, N.home, ref S[4260]));
_ = J.Set(self, N.yaw, ref S[4261], 0d);
_ = J.Set(self, N.phase, ref S[4262], "watch");
_ = J.Set(self, N.phT, ref S[4263], 3d);
_ = J.Set(self, N.shotT, ref S[4264], 1.5d);
_ = J.Set(self, N.vel, ref S[4265], (Val)new Three.Vector3());
_ = J.Set(self, N.head, ref S[4266], 0d);
Val add_636(Val par_639, Val geo_640, Val mat_641, double x_642, double y_643, double z_644) { Val m_645 = (Val)new Three.Mesh(geo_640, mat_641);
_ = J.M(J.Get(m_645, N.position, ref S[4267]), N.set, ref S[4268], x_642, y_643, z_644);
_ = J.Set(m_645, N.castShadow, ref S[4269], true);
_ = J.M(par_639, N.add, ref S[4270], m_645);
return m_645;
}
Val g_637 = J.Get(self, N.obj, ref S[4271]);
Val nk_638 = J.Set(self, N.neck, ref S[4272], (Val)new Three.Group());
_ = J.M(J.Get(nk_638, N.position, ref S[4273]), N.set, ref S[4274], 0d, 2.8d, 1.5d);
_ = J.M(g_637, N.add, ref S[4275], nk_638);
_ = J.M(M_beasts.BEASTS_24, N.ringhorn, ref S[4276], g_637, nk_638);
_ = J.Set(self, N.film, ref S[4277], (Val)new Three.Mesh((Val)new Three.CircleGeometry(1.35d, 24d), (Val)new Three.MeshBasicMaterial(J.O(L21, 12101887d, true, 0.35d, false, Three.DoubleSide))));
_ = J.M(J.Get(J.Get(self, N.film, ref S[4278]), N.position, ref S[4279]), N.set, ref S[4280], 0d, 3d, 0.5d);
_ = J.M(nk_638, N.add, ref S[4281], J.Get(self, N.film, ref S[4282]));
_ = J.Set(self, N.backM, ref S[4283], (Val)new Three.MeshBasicMaterial(J.O(L2, 3814480d)));
_ = J.Set(J.Get(add_636(g_637, (Val)new Three.CircleGeometry(0.55d, 12d), J.Get(self, N.backM, ref S[4286]), 0d, 3.4d, (-0.9d)), N.rotation, ref S[4287]), N.x, ref S[4288], (((-Math.PI) / 2d) - 0.06d));
_ = J.Set(self, N.glow, ref S[4289], M_fx.glowSprite_24((Val)(12101887d), 0.01d, 0.6d));
_ = J.M(J.Get(J.Get(self, N.glow, ref S[4290]), N.position, ref S[4291]), N.set, ref S[4292], 0d, 3.2d, (-0.9d));
_ = J.M(g_637, N.add, ref S[4293], J.Get(self, N.glow, ref S[4294]));
_ = J.M(self, N.sleepPose, ref S[4295]);
return default(Val);
}
public static Val Ringhorn_54_sleepPose(Val self) { _ = J.M(J.Get(self, N.pos, ref S[4296]), N.copy, ref S[4297], J.Get(self, N.home, ref S[4298]));
_ = J.Set(self, N.yaw, ref S[4299], 0d);
_ = J.Set(self, N.phase, ref S[4300], "watch");
_ = J.Set(self, N.phT, ref S[4301], 3d);
_ = J.M(J.Get(self, N.vel, ref S[4302]), N.set, ref S[4303], 0d, 0d, 0d);
_ = J.Set(self, N.head, ref S[4304], 0d);
_ = J.M(J.Get(J.Get(self, N.obj, ref S[4305]), N.position, ref S[4306]), N.copy, ref S[4307], J.Get(self, N.pos, ref S[4308]));
_ = J.Set(J.Get(J.Get(self, N.obj, ref S[4311]), N.rotation, ref S[4312]), N.y, ref S[4313], 0d);
_ = J.Set(J.Get(J.Get(self, N.neck, ref S[4316]), N.rotation, ref S[4317]), N.x, ref S[4318], 0.35d);
_ = J.Set(J.Get(self, N.obj, ref S[4321]), N.visible, ref S[4322], !J.T(J.Get(self, N.dead, ref S[4320])));
return default(Val);
}
public static Val Ringhorn_54_facing(Val self) { return J.M(v3b_31, N.set, ref S[4323], Lib.Sin(J.Gn(self, N.yaw, ref S[4324])), 0d, Lib.Cos(J.Gn(self, N.yaw, ref S[4325])));
}
public static Val Ringhorn_54_hitSphere(Val self) { return J.M(v3b_31, N.set, ref S[4326], J.X(J.Get(self, N.pos, ref S[4327]), ref S[4328]), (J.Yn(J.Get(self, N.pos, ref S[4329]), ref S[4330]) + 2.4d), J.Z(J.Get(self, N.pos, ref S[4331]), ref S[4332]));
}
public static Val Ringhorn_54_backPoint(Val self) { Val f_646 = J.M(self, N.facing, ref S[4333]);
return (Val)new Three.Vector3((J.Xn(J.Get(self, N.pos, ref S[4334]), ref S[4335]) - (J.Xn(f_646, ref S[4336]) * 1.7d)), (J.Yn(J.Get(self, N.pos, ref S[4337]), ref S[4338]) + 2.4d), (J.Zn(J.Get(self, N.pos, ref S[4339]), ref S[4340]) - (J.Zn(f_646, ref S[4341]) * 1.7d)));
}
public static Val Ringhorn_54_behind(Val self, Val p_647) { double dx_648 = (J.Xn(p_647, ref S[4342]) - J.Xn(J.Get(self, N.pos, ref S[4343]), ref S[4344]));
double dz_649 = (J.Zn(p_647, ref S[4345]) - J.Zn(J.Get(self, N.pos, ref S[4346]), ref S[4347]));
double d_650 = (J.T(out double t220, Lib.Hypot(dx_648, dz_649)) ? t220 : 1d);
return (Val)(((((dx_648 * Lib.Sin(J.Gn(self, N.yaw, ref S[4350]))) + (dz_649 * Lib.Cos(J.Gn(self, N.yaw, ref S[4351])))) / d_650) < (-0.25d)));
}
public static Val Ringhorn_54_close(Val self) { if (J.Eq(J.Get(self, N.phase, ref S[4352]), (Val)("recover"))) { _ = J.Set(self, N.phT, ref S[4354], Lib.Min(J.Gn(self, N.phT, ref S[4353]), 0.5d));
}
return default(Val);
}
public static Val Ringhorn_54_blow(Val self, Val p_651, Val p218_1) { Val n_652 = J.Def(p218_1) ? p218_1 : (Val)(1d);
if (J.T(J.M(self, N.behind, ref S[4355], p_651))) { _ = J.M(self, N.hurt, ref S[4356], n_652, J.M(p_651, N.clone, ref S[4357]));
} else { _ = J.M(self, N.clang, ref S[4358], J.M(p_651, N.clone, ref S[4359]));
_ = J.Set(J.Get(J.Get(self, N.film, ref S[4362]), N.material, ref S[4363]), N.opacity, ref S[4364], 0.95d);
}
return default(Val);
}
public static Val Ringhorn_54_update(Val self, Val dt_653) { Val p_656 = default(Val);
double want_659 = default(double);
if (!J.T(J.M(self, N.tick, ref S[4365], dt_653))) { return default(Val);
}
Val G_654 = J.Get(self, N.G, ref S[4366]);
Val pl_655 = J.Get(G_654, N.player, ref S[4367]);
p_656 = J.Get(self, N.pos, ref S[4368]);
Val toP_657 = J.M(v3_30, N.set, ref S[4369], (J.Xn(J.Get(pl_655, N.pos, ref S[4370]), ref S[4371]) - J.Xn(p_656, ref S[4372])), 0d, (J.Zn(J.Get(pl_655, N.pos, ref S[4373]), ref S[4374]) - J.Zn(p_656, ref S[4375])));
double dP_658 = (J.T(out double t222, J.N(J.M(toP_657, N.length, ref S[4376]))) ? t222 : 1d);
want_659 = Lib.Atan2(J.Xn(toP_657, ref S[4377]), J.Zn(toP_657, ref S[4378]));
Val turn_660(double rate_663) { double d_664 = (want_659 - J.Gn(self, N.yaw, ref S[4379]));
_ = (d_664 = Lib.Atan2(Lib.Sin(d_664), Lib.Cos(d_664)));
_ = J.Set(self, N.yaw, ref S[4381], (J.Gn(self, N.yaw, ref S[4380]) + Lib.Max(((-rate_663) * J.N(dt_653)), Lib.Min((rate_663 * J.N(dt_653)), d_664))));
return default(Val);
}
Val walk_661(Val to_665, double sp_666) { double dx_667 = (J.Xn(to_665, ref S[4382]) - J.Xn(p_656, ref S[4383]));
double dz_668 = (J.Zn(to_665, ref S[4384]) - J.Zn(p_656, ref S[4385]));
double d_669 = Lib.Hypot(dx_667, dz_668);
if ((d_669 < 0.5d)) { return default(Val);
}
double nx_670 = (J.Xn(p_656, ref S[4386]) + (((dx_667 / d_669) * sp_666) * J.N(dt_653)));
double nz_671 = (J.Zn(p_656, ref S[4387]) + (((dz_668 / d_669) * sp_666) * J.N(dt_653)));
double gy_672 = M_world.groundAt_144(nx_670, nz_671, (J.Yn(p_656, ref S[4388]) + 2d));
if ((gy_672 > (J.Yn(p_656, ref S[4390]) - 2d))) { _ = J.Set(p_656, N.x, ref S[4391], nx_670);
_ = J.Set(p_656, N.z, ref S[4392], nz_671);
_ = J.Set(p_656, N.y, ref S[4393], gy_672);
}
return default(Val);
}
double away_662 = Lib.Hypot((J.Xn(p_656, ref S[4394]) - J.Xn(J.Get(self, N.home, ref S[4395]), ref S[4396])), (J.Zn(p_656, ref S[4397]) - J.Zn(J.Get(self, N.home, ref S[4398]), ref S[4399])));
if (J.Eq(J.Get(self, N.phase, ref S[4400]), (Val)("watch"))) { if ((away_662 > 2d)) { _ = walk_661(J.Get(self, N.home, ref S[4401]), 4.5d);
_ = J.Set(self, N.yaw, ref S[4417], (J.Gn(self, N.yaw, ref S[4402]) + (Lib.Atan2(Lib.Sin((Lib.Atan2((J.Xn(J.Get(self, N.home, ref S[4403]), ref S[4404]) - J.Xn(p_656, ref S[4405])), (J.Zn(J.Get(self, N.home, ref S[4406]), ref S[4407]) - J.Zn(p_656, ref S[4408]))) - J.Gn(self, N.yaw, ref S[4409]))), Lib.Cos((Lib.Atan2((J.Xn(J.Get(self, N.home, ref S[4410]), ref S[4411]) - J.Xn(p_656, ref S[4412])), (J.Zn(J.Get(self, N.home, ref S[4413]), ref S[4414]) - J.Zn(p_656, ref S[4415]))) - J.Gn(self, N.yaw, ref S[4416])))) * Lib.Min(1d, (J.N(dt_653) * 5d)))));
} else { _ = turn_660(2.4d);
}
_ = J.Set(self, N.head, ref S[4420], J.Add(J.Get(self, N.head, ref S[4418]), (Val)(((0d - J.N(J.Get(self, N.head, ref S[4419]))) * Lib.Min(1d, (J.N(dt_653) * 4d))))));
if ((J.Set(self, N.shotT, ref S[4424], (J.Gn(self, N.shotT, ref S[4423]) - J.N(dt_653))) <= 0d)) { _ = J.Set(self, N.shotT, ref S[4425], 1.7d);
Val f_673 = J.M(self, N.facing, ref S[4426]);
_ = J.M(self, N.shoot, ref S[4427], (Val)new Three.Vector3((J.Xn(p_656, ref S[4428]) + (J.Xn(f_673, ref S[4429]) * 2.2d)), (J.Yn(p_656, ref S[4430]) + 5.8d), (J.Zn(p_656, ref S[4431]) + (J.Zn(f_673, ref S[4432]) * 2.2d))), (Val)new Three.Vector3(J.X(J.Get(pl_655, N.pos, ref S[4433]), ref S[4434]), (J.Yn(J.Get(pl_655, N.pos, ref S[4435]), ref S[4436]) + 1d), J.Z(J.Get(pl_655, N.pos, ref S[4437]), ref S[4438])), 12d, 12101887d, 0.25d);
}
if (((J.Set(self, N.phT, ref S[4442], (J.Gn(self, N.phT, ref S[4441]) - J.N(dt_653))) <= 0d) && (away_662 < 2.5d))) { _ = J.Set(self, N.phase, ref S[4443], "lower");
_ = J.Set(self, N.phT, ref S[4444], 0.7d);
_ = M_audio.sfx_20((Val)("horn"), default(Val));
}
} else if (J.Eq(J.Get(self, N.phase, ref S[4445]), (Val)("lower"))) { _ = turn_660(3d);
_ = J.Set(self, N.head, ref S[4447], Lib.Min(1d, J.N(J.Add(J.Get(self, N.head, ref S[4446]), (Val)((J.N(dt_653) * 2d))))));
if ((J.Set(self, N.phT, ref S[4451], (J.Gn(self, N.phT, ref S[4450]) - J.N(dt_653))) <= 0d)) { _ = J.Set(self, N.phase, ref S[4452], "charge");
_ = J.Set(self, N.phT, ref S[4453], 1.1d);
_ = J.M(J.Get(self, N.vel, ref S[4454]), N.set, ref S[4455], ((J.Xn(toP_657, ref S[4456]) / dP_658) * 15d), 0d, ((J.Zn(toP_657, ref S[4457]) / dP_658) * 15d));
_ = M_audio.sfx_20((Val)("thud"), default(Val));
_ = J.M(G_654, N.shake, ref S[4458], 0.3d);
}
} else if (J.Eq(J.Get(self, N.phase, ref S[4459]), (Val)("charge"))) { double nx_674 = (J.Xn(p_656, ref S[4460]) + (J.Xn(J.Get(self, N.vel, ref S[4461]), ref S[4462]) * J.N(dt_653)));
double nz_675 = (J.Zn(p_656, ref S[4463]) + (J.Zn(J.Get(self, N.vel, ref S[4464]), ref S[4465]) * J.N(dt_653)));
double gy_676 = M_world.groundAt_144(nx_674, nz_675, (J.Yn(p_656, ref S[4466]) + 2d));
if (((gy_676 < (J.Yn(p_656, ref S[4468]) - 2.5d)) || (Lib.Hypot((nx_674 - J.Xn(J.Get(self, N.home, ref S[4473]), ref S[4474])), (nz_675 - J.Zn(J.Get(self, N.home, ref S[4475]), ref S[4476]))) > 12d))) { _ = J.Set(self, N.phT, ref S[4477], 0d);
} else { _ = J.Set(p_656, N.x, ref S[4478], nx_674);
_ = J.Set(p_656, N.z, ref S[4479], nz_675);
_ = J.Set(p_656, N.y, ref S[4480], gy_676);
}
if ((Lib.Random() < (J.N(dt_653) * 25d))) { _ = M_fx.spawn_19(J.M(v3b_31, N.set, ref S[4481], J.X(p_656, ref S[4482]), (J.Yn(p_656, ref S[4483]) + 0.2d), J.Z(p_656, ref S[4484])), J.O(L5, ((-J.Xn(J.Get(self, N.vel, ref S[4485]), ref S[4486])) * 0.1d), 1.5d, ((-J.Zn(J.Get(self, N.vel, ref S[4487]), ref S[4488])) * 0.1d)), J.O(L6, 11050176d, 0.5d, 0.4d));
}
if ((J.Set(self, N.phT, ref S[4492], (J.Gn(self, N.phT, ref S[4491]) - J.N(dt_653))) <= 0d)) { _ = J.Set(self, N.phase, ref S[4493], "recover");
_ = J.Set(self, N.phT, ref S[4494], 2.8d);
_ = J.Set(self, N.took, ref S[4495], 0d);
_ = J.M(self, N.ringOut, ref S[4496], J.M(p_656, N.clone, ref S[4497]), 12101887d, 9d);
_ = M_audio.sfx_20((Val)("clang"), default(Val));
_ = J.M(G_654, N.hintOnce, ref S[4498], "ring-guard-back", "It is out of breath. Quick, get behind it!", 6d);
}
} else if (J.Eq(J.Get(self, N.phase, ref S[4499]), (Val)("recover"))) { _ = turn_660(0.45d);
_ = walk_661(J.Get(self, N.home, ref S[4500]), 1.5d);
_ = J.Set(self, N.head, ref S[4503], J.Add(J.Get(self, N.head, ref S[4501]), (Val)(((0.2d - J.N(J.Get(self, N.head, ref S[4502]))) * Lib.Min(1d, (J.N(dt_653) * 3d))))));
if ((J.Set(self, N.phT, ref S[4507], (J.Gn(self, N.phT, ref S[4506]) - J.N(dt_653))) <= 0d)) { _ = J.Set(self, N.phase, ref S[4508], "watch");
_ = J.Set(self, N.phT, ref S[4509], 3.2d);
_ = J.Set(self, N.took, ref S[4510], 0d);
}
}



_ = J.Set(J.Get(J.Get(self, N.neck, ref S[4514]), N.rotation, ref S[4515]), N.x, ref S[4516], (0.1d + (J.N(J.Get(self, N.head, ref S[4513])) * 0.75d)));
_ = J.M(J.Get(J.Get(self, N.obj, ref S[4517]), N.position, ref S[4518]), N.copy, ref S[4519], p_656);
_ = J.Set(J.Get(J.Get(self, N.obj, ref S[4523]), N.rotation, ref S[4524]), N.y, ref S[4525], J.Get(self, N.yaw, ref S[4522]));
_ = J.M(J.Get(J.Get(self, N.backM, ref S[4526]), N.color, ref S[4527]), N.setHex, ref S[4528], ((J.Gn(self, N.hitT, ref S[4530]) > 0d) ? 16765562d : (J.Lt(J.Get(self, N.took, ref S[4533]), J.Get(self, N.cap, ref S[4534])) ? 9074888d : 3814480d)));
_ = J.M(J.Get(J.Get(self, N.glow, ref S[4535]), N.scale, ref S[4536]), N.setScalar, ref S[4537], (J.Lt(J.Get(self, N.took, ref S[4540]), J.Get(self, N.cap, ref S[4541])) ? (2.4d + (Lib.Sin((J.N(J.Get(self, N.t, ref S[4542])) * 5d)) * 0.4d)) : 0.01d));
_ = J.Set(J.Tmp(out Val t225, J.Get(J.Get(self, N.film, ref S[4543]), N.material, ref S[4544])), N.opacity, ref S[4549], J.Add(J.Get(t225, N.opacity, ref S[4545]), (Val)(((0.35d - J.N(J.Get(J.Get(J.Get(self, N.film, ref S[4546]), N.material, ref S[4547]), N.opacity, ref S[4548]))) * Lib.Min(1d, (J.N(dt_653) * 4d))))));
_ = J.M(self, N.touch, ref S[4550], (J.Eq(J.Get(self, N.phase, ref S[4551]), (Val)("charge")) ? 2.5d : 2.1d), 4.5d);
return default(Val);
}
public static Val Ringhorn_54_fireAt(Val self, Val pos_677, Val r_678) { if ((!J.T(J.Get(self, N.awake, ref S[4552])) || (J.N(J.M(pos_677, N.distanceTo, ref S[4555], J.M(self, N.hitSphere, ref S[4556]))) > J.N(J.Add((Val)(2.6d), r_678))))) { return (Val)(false);
}
_ = J.M(self, N.blow, ref S[4557], pos_677);
return (Val)(true);
}
public static Val Ringhorn_54_waterAt(Val self, Val pos_679, Val r_680) { if ((!J.T(J.Get(self, N.awake, ref S[4558])) || (J.N(J.M(pos_679, N.distanceTo, ref S[4561], J.M(self, N.hitSphere, ref S[4562]))) > J.N(J.Add((Val)(2.6d), r_680))))) { return (Val)(false);
}
_ = J.M(self, N.blow, ref S[4563], pos_679);
return (Val)(true);
}
public static Val Ringhorn_54_gust(Val self, Val pl_681, Val f_682) { if (!J.T(J.Get(self, N.awake, ref S[4564]))) { return default(Val);
}
double dx_683 = (J.Xn(J.Get(self, N.pos, ref S[4565]), ref S[4566]) - J.Xn(J.Get(pl_681, N.pos, ref S[4567]), ref S[4568]));
double dz_684 = (J.Zn(J.Get(self, N.pos, ref S[4569]), ref S[4570]) - J.Zn(J.Get(pl_681, N.pos, ref S[4571]), ref S[4572]));
double d_685 = (J.T(out double t226, Lib.Hypot(dx_683, dz_684)) ? t226 : 1d);
if (((d_685 < 11d) && ((((dx_683 * J.Xn(f_682, ref S[4575])) + (dz_684 * J.Zn(f_682, ref S[4576]))) / d_685) > 0.6d))) { _ = J.M(self, N.blow, ref S[4577], J.Get(pl_681, N.pos, ref S[4578]));
}
return default(Val);
}
public static Val Ringhorn_54_windHit(Val self, Val B_686) { _ = J.M(self, N.blow, ref S[4579], J.Get(B_686, N.c, ref S[4580]));
return default(Val);
}
public static Val Ringhorn_54_pound(Val self, Val p_687) { if ((J.T(J.Get(self, N.awake, ref S[4581])) && (Lib.Hypot((J.Xn(p_687, ref S[4588]) - J.Xn(J.Get(self, N.pos, ref S[4589]), ref S[4590])), (J.Zn(p_687, ref S[4591]) - J.Zn(J.Get(self, N.pos, ref S[4592]), ref S[4593]))) < 3.8d))) { _ = J.M(self, N.blow, ref S[4594], p_687, 2d);
}
return default(Val);
}
public static Val Ringhorn_54_solidHit(Val self, Val pos_688) { return (J.T(out Val t227, J.Get(self, N.awake, ref S[4595])) ? (Val)((J.N(J.M(pos_688, N.distanceTo, ref S[4598], J.M(self, N.hitSphere, ref S[4599]))) < 2d)) : t227);
}
public static Val Ringhorn_54_targets(Val self, Val consider_689) { if (!J.T(J.Get(self, N.awake, ref S[4600]))) { return default(Val);
}
if (J.T(J.M(self, N.behind, ref S[4601], J.Get(J.Get(J.Get(self, N.G, ref S[4602]), N.player, ref S[4603]), N.pos, ref S[4604])))) { _ = J.C(consider_689, J.M(self, N.backPoint, ref S[4605]), 0.5d);
}
return default(Val);
}
public static Val Frostbark_55_ctor(Val self, Val G_690) { Val bark_691 = default(Val);
Val b_693 = default(Val);
_ = Guardian_35_ctor(self, G_690, "year", "the Frostbark", "year", 9d, 3d);
_ = J.Set(self, N.heartKey, ref S[4606], "heart24");
_ = J.Set(self, N.intro, ref S[4607], "It keeps the wood in winter");
_ = J.Set(self, N.hint, ref S[4608], "Frost bark turns every blow. Bring summer: ember at the season stone in its glade, then burn it before it roars the winter back.");
_ = J.Set(self, N.home, ref S[4609], M_world.P_147((Val)("year"), 18d, 16d, 0d));
_ = J.M(J.Get(self, N.pos, ref S[4610]), N.copy, ref S[4611], J.Get(self, N.home, ref S[4612]));
_ = J.Set(self, N.yaw, ref S[4613], 0d);
_ = J.Set(self, N.shotT, ref S[4614], 2d);
_ = J.Set(self, N.ringT, ref S[4615], 5d);
_ = J.Set(self, N.sumT, ref S[4616], 0d);
_ = J.Set(self, N.healT, ref S[4617], 0d);
bark_691 = M_shaders.patchLit_16((Val)new Three.MeshLambertMaterial(J.O(L11, 5914672d, true)));
_ = J.Set(self, N.leafM, ref S[4618], M_flora.leafMat_17(J.O(L2, 15266040d)));
Val add_692(Val par_694, Val geo_695, Val mat_696, double x_697, double y_698, double z_699) { Val m_700 = (Val)new Three.Mesh(geo_695, mat_696);
_ = J.M(J.Get(m_700, N.position, ref S[4619]), N.set, ref S[4620], x_697, y_698, z_699);
_ = J.Set(m_700, N.castShadow, ref S[4621], true);
_ = J.M(par_694, N.add, ref S[4622], m_700);
return m_700;
}
b_693 = J.Set(self, N.body, ref S[4623], (Val)new Three.Group());
_ = J.M(J.Get(self, N.obj, ref S[4624]), N.add, ref S[4625], b_693);
_ = add_692(b_693, (Val)new Three.CylinderGeometry(1d, 1.5d, 5.2d, 8d), bark_691, 0d, 2.6d, 0d);
{ Arr t228 = (kept135 ??= J.It(J.A((-1d), 1d))); for (int it228 = 0; it228 < t228.n; it228++) { Val e_701 = t228.a[it228];
{ _ = J.Set(J.Get(add_692(b_693, (Val)new Three.CylinderGeometry(0.4d, 0.6d, 1.6d, 6d), bark_691, (J.N(e_701) * 0.9d), 0.5d, 0d), N.rotation, ref S[4627]), N.z, ref S[4628], (J.N(e_701) * 0.4d));
} } }
_ = J.Set(self, N.arms, ref S[4639], J.M(J.A((-1d), 1d), N.map, ref S[4629], J.F1((_231, e_702) => { Val piv_703 = (Val)new Three.Group();
_ = J.M(J.Get(piv_703, N.position, ref S[4630]), N.set, ref S[4631], (J.N(e_702) * 1.1d), 4d, 0d);
_ = J.M(b_693, N.add, ref S[4632], piv_703);
_ = J.Set(J.Get(add_692(piv_703, (Val)new Three.CylinderGeometry(0.22d, 0.38d, 3d, 6d), bark_691, (J.N(e_702) * 1.2d), 0.6d, 0d), N.rotation, ref S[4634]), N.z, ref S[4635], ((-J.N(e_702)) * 1d));
{ double k_704 = 0d;
for (; (k_704 < 2d); k_704++) { { _ = J.Set(J.Get(add_692(piv_703, (Val)new Three.CylinderGeometry(0.08d, 0.14d, 1d, 5d), bark_691, (J.N(e_702) * (2.2d + (k_704 * 0.3d))), (1.4d + (k_704 * 0.4d)), ((k_704 - 0.5d) * 0.6d)), N.rotation, ref S[4637]), N.z, ref S[4638], ((-J.N(e_702)) * 0.4d));
} } }
return piv_703;
})));
_ = J.Set(self, N.crown, ref S[4640], (Val)new Three.Group());
_ = J.Set(J.Get(J.Get(self, N.crown, ref S[4643]), N.position, ref S[4644]), N.y, ref S[4645], 6.2d);
_ = J.M(b_693, N.add, ref S[4646], J.Get(self, N.crown, ref S[4647]));
{ double k_705 = 0d;
for (; (k_705 < 6d); k_705++) { { double a_706 = ((k_705 / 6d) * 6.283d);
_ = J.M(J.Get(add_692(J.Get(self, N.crown, ref S[4648]), M_flora.clump_31(240d, 0.17d), J.Get(self, N.leafM, ref S[4649]), (Lib.Cos(a_706) * 1.6d), ((k_705 % 3d) * 0.4d), (Lib.Sin(a_706) * 1.6d)), N.scale, ref S[4650]), N.setScalar, ref S[4651], (1.7d + ((k_705 % 2d) * 0.4d)));
} } }
_ = J.M(J.Get(add_692(J.Get(self, N.crown, ref S[4652]), M_flora.clump_31(240d, 0.17d), J.Get(self, N.leafM, ref S[4653]), 0d, 0.9d, 0d), N.scale, ref S[4654]), N.setScalar, ref S[4655], 2.1d);
{ Arr t233 = (kept136 ??= J.It(J.A((-1d), 1d))); for (int it233 = 0; it233 < t233.n; it233++) { Val e_707 = t233.a[it233];
{ _ = add_692(b_693, (Val)new Three.SphereGeometry(0.16d, 6d, 5d), (Val)new Three.MeshBasicMaterial(J.O(L2, 10150143d)), (J.N(e_707) * 0.42d), 4.3d, 1.15d);
} } }
_ = J.Set(self, N.eyeG, ref S[4656], M_fx.glowSprite_24((Val)(10150143d), 0.01d, 0.6d));
_ = J.M(J.Get(J.Get(self, N.eyeG, ref S[4657]), N.position, ref S[4658]), N.set, ref S[4659], 0d, 4.3d, 1.3d);
_ = J.M(b_693, N.add, ref S[4660], J.Get(self, N.eyeG, ref S[4661]));
_ = J.Set(self, N.frost, ref S[4662], add_692(b_693, (Val)new Three.CylinderGeometry(1.35d, 1.8d, 5.6d, 8d), (Val)new Three.MeshLambertMaterial(J.O(L22, 13627135d, true, 0.45d, false)), 0d, 2.8d, 0d));
_ = J.M(self, N.sleepPose, ref S[4663]);
return default(Val);
}
public static Val Frostbark_55_get_armored(Val self) { return (Val)(!J.Eq((J.NN(out Val t234, J.Get(J.Get(J.Get(self, N.G, ref S[4664]), N.state, ref S[4665]), N.year, ref S[4666])) ? J.Get(t234, N.season, ref S[4667]) : default(Val)), (Val)("summer")));
}
public static Val Frostbark_55_sleepPose(Val self) { _ = J.M(J.Get(self, N.pos, ref S[4668]), N.copy, ref S[4669], J.Get(self, N.home, ref S[4670]));
_ = J.Set(self, N.yaw, ref S[4671], 0d);
_ = J.Set(self, N.sumT, ref S[4672], 0d);
_ = J.M(J.Get(J.Get(self, N.obj, ref S[4673]), N.position, ref S[4674]), N.copy, ref S[4675], J.Get(self, N.pos, ref S[4676]));
_ = J.Set(J.Get(J.Get(self, N.obj, ref S[4679]), N.rotation, ref S[4680]), N.y, ref S[4681], 0d);
_ = J.Set(J.Get(self, N.obj, ref S[4684]), N.visible, ref S[4685], !J.T(J.Get(self, N.dead, ref S[4683])));
return default(Val);
}
public static Val Frostbark_55_wake(Val self) { _ = Guardian_35_wake(self);
if (J.NN(out Val t237, J.Get(J.Get(self, N.G, ref S[4686]), N.year, ref S[4687]))) { _ = J.M(t237, N.setSeason, ref S[4688], "winter", J.O(L23, J.M(J.Get(self, N.pos, ref S[4689]), N.clone, ref S[4690]))); }
return default(Val);
}
public static Val Frostbark_55_roar(Val self) { Val G_708 = J.Get(self, N.G, ref S[4691]);
_ = J.Set(self, N.sumT, ref S[4692], 0d);
_ = J.Set(self, N.took, ref S[4693], 0d);
_ = M_audio.sfx_20((Val)("horn"), default(Val));
_ = J.M(G_708, N.shake, ref S[4694], 0.5d);
_ = J.M(self, N.ringOut, ref S[4695], J.M(J.Get(self, N.pos, ref S[4696]), N.clone, ref S[4697]), 12575999d, 9d);
if (J.NN(out Val t238, J.Get(G_708, N.year, ref S[4698]))) { _ = J.M(t238, N.setSeason, ref S[4699], "winter", J.O(L23, J.M(J.Get(self, N.pos, ref S[4700]), N.clone, ref S[4701]))); }
_ = J.M(J.Get(G_708, N.ui, ref S[4702]), N.hint, ref S[4703], "It roars the winter back.", 3d);
return default(Val);
}
public static Val Frostbark_55_close(Val self) { _ = J.Set(self, N.sumT, ref S[4705], Lib.Max(J.N(J.Get(self, N.sumT, ref S[4704])), 8.2d));
return default(Val);
}
public static Val Frostbark_55_hitSphere(Val self) { return J.M(v3b_31, N.set, ref S[4706], J.X(J.Get(self, N.pos, ref S[4707]), ref S[4708]), (J.Yn(J.Get(self, N.pos, ref S[4709]), ref S[4710]) + 3.2d), J.Z(J.Get(self, N.pos, ref S[4711]), ref S[4712]));
}
public static Val Frostbark_55_update(Val self, Val dt_709) { if (!J.T(J.M(self, N.tick, ref S[4713], dt_709))) { return default(Val);
}
Val G_710 = J.Get(self, N.G, ref S[4714]);
Val pl_711 = J.Get(G_710, N.player, ref S[4715]);
Val p_712 = J.Get(self, N.pos, ref S[4716]);
Val sea_713 = (J.NN(out Val t239, J.Get(J.Get(G_710, N.state, ref S[4717]), N.year, ref S[4718])) ? J.Get(t239, N.season, ref S[4719]) : default(Val));
Val toP_714 = J.M(v3_30, N.set, ref S[4720], (J.Xn(J.Get(pl_711, N.pos, ref S[4721]), ref S[4722]) - J.Xn(p_712, ref S[4723])), 0d, (J.Zn(J.Get(pl_711, N.pos, ref S[4724]), ref S[4725]) - J.Zn(p_712, ref S[4726])));
double dP_715 = (J.T(out double t240, J.N(J.M(toP_714, N.length, ref S[4727]))) ? t240 : 1d);
double d_716 = (Lib.Atan2(J.Xn(toP_714, ref S[4728]), J.Zn(toP_714, ref S[4729])) - J.Gn(self, N.yaw, ref S[4730]));
_ = (d_716 = Lib.Atan2(Lib.Sin(d_716), Lib.Cos(d_716)));
_ = J.Set(self, N.yaw, ref S[4732], (J.Gn(self, N.yaw, ref S[4731]) + Lib.Max(((-2d) * J.N(dt_709)), Lib.Min((2d * J.N(dt_709)), d_716))));
double sp_717 = (J.Eq(sea_713, (Val)("summer")) ? 0.8d : 1.8d);
if ((dP_715 > 4d)) { double nx_718 = (J.Xn(p_712, ref S[4733]) + (((J.Xn(toP_714, ref S[4734]) / dP_715) * sp_717) * J.N(dt_709)));
double nz_719 = (J.Zn(p_712, ref S[4735]) + (((J.Zn(toP_714, ref S[4736]) / dP_715) * sp_717) * J.N(dt_709)));
double gy_720 = M_world.groundAt_144(nx_718, nz_719, (J.Yn(p_712, ref S[4737]) + 2d));
if (((gy_720 > (J.Yn(p_712, ref S[4739]) - 2d)) && (Lib.Hypot((nx_718 - J.Xn(J.Get(self, N.home, ref S[4744]), ref S[4745])), (nz_719 - J.Zn(J.Get(self, N.home, ref S[4746]), ref S[4747]))) < 10d))) { _ = J.Set(p_712, N.x, ref S[4748], nx_718);
_ = J.Set(p_712, N.z, ref S[4749], nz_719);
_ = J.Set(p_712, N.y, ref S[4750], gy_720);
}
}
if (J.Eq(sea_713, (Val)("summer"))) { _ = J.Set(self, N.sumT, ref S[4752], J.Add(J.Get(self, N.sumT, ref S[4751]), dt_709));
if ((J.N(J.Get(self, N.sumT, ref S[4754])) > 9d)) { _ = J.M(self, N.roar, ref S[4755]);
} else { _ = J.M(G_710, N.hintOnce, ref S[4756], "year-guard-thaw", "Its bark is thawing. Burn it!", 5d);
}
} else { _ = J.Set(self, N.sumT, ref S[4757], 0d);
if ((J.Set(self, N.shotT, ref S[4761], (J.Gn(self, N.shotT, ref S[4760]) - J.N(dt_709))) <= 0d)) { _ = J.Set(self, N.shotT, ref S[4762], 2.2d);
Val f_721 = J.M(v3b_31, N.set, ref S[4763], Lib.Sin(J.Gn(self, N.yaw, ref S[4764])), 0d, Lib.Cos(J.Gn(self, N.yaw, ref S[4765])));
_ = J.M(self, N.shoot, ref S[4766], (Val)new Three.Vector3((J.Xn(p_712, ref S[4767]) + (J.Xn(f_721, ref S[4768]) * 1.6d)), (J.Yn(p_712, ref S[4769]) + 5d), (J.Zn(p_712, ref S[4770]) + (J.Zn(f_721, ref S[4771]) * 1.6d))), (Val)new Three.Vector3((J.Xn(J.Get(pl_711, N.pos, ref S[4772]), ref S[4773]) + (J.Xn(J.Get(pl_711, N.vel, ref S[4774]), ref S[4775]) * 0.4d)), (J.Yn(J.Get(pl_711, N.pos, ref S[4776]), ref S[4777]) + 0.8d), (J.Zn(J.Get(pl_711, N.pos, ref S[4778]), ref S[4779]) + (J.Zn(J.Get(pl_711, N.vel, ref S[4780]), ref S[4781]) * 0.4d))), 13d, 12575999d, 0.5d);
}
if ((J.Set(self, N.ringT, ref S[4785], (J.N(J.Get(self, N.ringT, ref S[4784])) - J.N(dt_709))) <= 0d)) { _ = J.Set(self, N.ringT, ref S[4786], ((dP_715 < 9d) ? 4d : 6.5d));
_ = J.M(self, N.ringOut, ref S[4787], J.M(p_712, N.clone, ref S[4788]), 9093344d, 8d);
}
if (((J.Eq(sea_713, (Val)("spring")) && (J.Gn(self, N.hp, ref S[4791]) < J.Gn(self, N.maxHp, ref S[4792]))) && (J.Set(self, N.healT, ref S[4796], (J.Gn(self, N.healT, ref S[4795]) - J.N(dt_709))) <= 0d))) { _ = J.Set(self, N.healT, ref S[4797], 2.5d);
_ = J.Set(self, N.hp, ref S[4799], (J.Gn(self, N.hp, ref S[4798]) + 1d));
_ = M_fx.burst_22(J.M(J.M(self, N.hitSphere, ref S[4800]), N.clone, ref S[4801]), J.O(L1, 16d, 9101424d, 4d, 0.6d, 0.4d, 2d));
_ = J.M(G_710, N.hintOnce, ref S[4802], "year-guard-heal", "Spring rain heals it. Not spring!", 5d);
}
}
_ = J.Set(J.Get(self, N.frost, ref S[4805]), N.visible, ref S[4806], J.Get(self, N.armored, ref S[4804]));
_ = J.M(J.Get(J.Get(self, N.leafM, ref S[4807]), N.color, ref S[4808]), N.setHex, ref S[4809], (J.T(out Val t242, J.GetK(J.O(L24, 10150000d, 4889146d, 14711338d, 15266040d), sea_713)) ? t242 : (Val)(15266040d)));
_ = J.M(J.Get(self, N.arms, ref S[4810]), N.forEach, ref S[4811], J.F2((_239, a_722, i_723) => (Val)(J.Set(J.Get(a_722, N.rotation, ref S[4814]), N.x, ref S[4815], (Lib.Sin(((J.N(J.Get(self, N.t, ref S[4813])) * 2d) + (J.N(i_723) * 3d))) * 0.3d)))));
_ = J.Set(J.Get(J.Get(self, N.body, ref S[4819]), N.rotation, ref S[4820]), N.z, ref S[4821], (Lib.Sin((J.N(J.Get(self, N.t, ref S[4818])) * 1.3d)) * 0.05d));
_ = J.M(J.Get(J.Get(self, N.eyeG, ref S[4822]), N.scale, ref S[4823]), N.setScalar, ref S[4824], ((J.Gn(self, N.hitT, ref S[4826]) > 0d) ? 3d : 1.5d));
_ = J.M(J.Get(J.Get(self, N.obj, ref S[4827]), N.position, ref S[4828]), N.copy, ref S[4829], p_712);
_ = J.Set(J.Get(J.Get(self, N.obj, ref S[4833]), N.rotation, ref S[4834]), N.y, ref S[4835], J.Get(self, N.yaw, ref S[4832]));
_ = J.M(self, N.touch, ref S[4836], 1.9d, 6d);
return default(Val);
}
public static Val Frostbark_55_blow(Val self, Val pos_724, Val n_725) { if (J.T(J.Get(self, N.armored, ref S[4837]))) { _ = J.M(self, N.clang, ref S[4838], J.M(pos_724, N.clone, ref S[4839]));
} else { _ = J.M(self, N.hurt, ref S[4840], n_725, J.M(pos_724, N.clone, ref S[4841]));
}
return default(Val);
}
public static Val Frostbark_55_fireAt(Val self, Val pos_726, Val r_727) { if ((!J.T(J.Get(self, N.awake, ref S[4842])) || (J.N(J.M(pos_726, N.distanceTo, ref S[4845], J.M(self, N.hitSphere, ref S[4846]))) > J.N(J.Add((Val)(2.6d), r_727))))) { return (Val)(false);
}
_ = J.M(self, N.blow, ref S[4847], pos_726, 2d);
return (Val)(true);
}
public static Val Frostbark_55_waterAt(Val self, Val pos_728, Val r_729) { if ((!J.T(J.Get(self, N.awake, ref S[4848])) || (J.N(J.M(pos_728, N.distanceTo, ref S[4851], J.M(self, N.hitSphere, ref S[4852]))) > J.N(J.Add((Val)(2.6d), r_729))))) { return (Val)(false);
}
_ = J.M(self, N.clang, ref S[4853], J.M(pos_728, N.clone, ref S[4854]));
return (Val)(true);
}
public static Val Frostbark_55_pound(Val self, Val p_730) { if ((J.T(J.Get(self, N.awake, ref S[4855])) && (Lib.Hypot((J.Xn(p_730, ref S[4862]) - J.Xn(J.Get(self, N.pos, ref S[4863]), ref S[4864])), (J.Zn(p_730, ref S[4865]) - J.Zn(J.Get(self, N.pos, ref S[4866]), ref S[4867]))) < 3.8d))) { _ = J.M(self, N.blow, ref S[4868], p_730, 1d);
}
return default(Val);
}
public static Val Frostbark_55_solidHit(Val self, Val pos_731) { return (J.T(out Val t246, J.Get(self, N.awake, ref S[4869])) ? (Val)((J.N(J.M(pos_731, N.distanceTo, ref S[4872], J.M(self, N.hitSphere, ref S[4873]))) < 2d)) : t246);
}
public static Val Frostbark_55_targets(Val self, Val consider_732, Val wantFire_733) { if (!J.T(J.Get(self, N.awake, ref S[4874]))) { return default(Val);
}
if ((!J.T(J.Get(self, N.armored, ref S[4875])) && (J.T(wantFire_733) || J.Eq(J.Get(J.Get(J.Get(self, N.G, ref S[4876]), N.spells, ref S[4877]), N.kind, ref S[4878]), (Val)("ember"))))) { _ = J.C(consider_732, J.M(J.M(self, N.hitSphere, ref S[4879]), N.clone, ref S[4880]), 0.5d);
}
return default(Val);
}
public static Val Haywarden_56_ctor(Val self, Val G_734) { _ = Guardian_35_ctor(self, G_734, "tind", "the Haywarden", "tind", 9d, 3d);
_ = J.Set(self, N.heartKey, ref S[4881], "heart25");
_ = J.Set(self, N.intro, ref S[4882], "It keeps the heath from burning");
_ = J.Set(self, N.hint, ref S[4883], "Soaked straw will not burn. Dry it first: gust it, or drive a grass fire into it. Then set it alight.");
_ = J.Set(self, N.home, ref S[4884], M_world.P_147((Val)("tind"), (-20d), 22d, 0d));
_ = J.M(J.Get(self, N.pos, ref S[4885]), N.copy, ref S[4886], J.Get(self, N.home, ref S[4887]));
_ = J.Set(self, N.yaw, ref S[4888], 0d);
_ = J.Set(self, N.shotT, ref S[4889], 2.5d);
_ = J.Set(self, N.ringT, ref S[4890], 6d);
_ = J.Set(self, N.wetK, ref S[4891], 1d);
_ = J.Set(self, N.burnT, ref S[4892], 0d);
_ = J.Set(self, N.tickT, ref S[4893], 0d);
_ = J.Set(self, N.dryT, ref S[4894], 0d);
_ = J.Set(self, N.trough, ref S[4895], M_world.P_147((Val)("tind"), (-26d), 27d, 0d));
_ = J.Set(J.Get(self, N.trough, ref S[4903]), N.y, ref S[4904], M_world.groundAt_144(J.Xn(J.Get(self, N.trough, ref S[4897]), ref S[4898]), J.Zn(J.Get(self, N.trough, ref S[4899]), ref S[4900]), (J.Yn(J.Get(self, N.trough, ref S[4901]), ref S[4902]) + 6d)));
Val L_735(double c_741) => M_shaders.patchLit_16((Val)new Three.MeshLambertMaterial(J.O(L11, c_741, true)));
_ = J.Set(self, N.strawM, ref S[4905], M_beasts.skin_7(J.O(L2, 9075788d)));
_ = J.Set(self, N.sackM, ref S[4906], M_beasts.skin_7(default(Val)));
Val wood_736 = L_735(6965808d);
Val add_737(Val par_742, Val geo_743, Val mat_744, double x_745, double y_746, double z_747) { Val m_748 = (Val)new Three.Mesh(geo_743, mat_744);
_ = J.M(J.Get(m_748, N.position, ref S[4907]), N.set, ref S[4908], x_745, y_746, z_747);
_ = J.Set(m_748, N.castShadow, ref S[4909], true);
_ = J.M(par_742, N.add, ref S[4910], m_748);
return m_748;
}
Val b_738 = J.Set(self, N.body, ref S[4911], (Val)new Three.Group());
_ = J.M(J.Get(self, N.obj, ref S[4912]), N.add, ref S[4913], b_738);
_ = J.M(M_beasts.BEASTS_24, N.haywarden, ref S[4914], b_738, J.Get(self, N.strawM, ref S[4915]), J.Get(self, N.sackM, ref S[4916]));
_ = J.Set(self, N.glow, ref S[4917], M_fx.glowSprite_24((Val)(16742944d), 0.01d, 0.9d));
_ = J.Set(J.Get(J.Get(self, N.glow, ref S[4920]), N.position, ref S[4921]), N.y, ref S[4922], 4d);
_ = J.M(b_738, N.add, ref S[4923], J.Get(self, N.glow, ref S[4924]));
Val tr_739 = J.Set(self, N.troughM, ref S[4925], lvl_34((Val)new Three.Group(), (Val)("tind")));
_ = J.M(J.Get(tr_739, N.position, ref S[4926]), N.copy, ref S[4927], J.Get(self, N.trough, ref S[4928]));
_ = J.M(J.Get(G_734, N.scene, ref S[4929]), N.add, ref S[4930], tr_739);
_ = add_737(tr_739, (Val)new Three.BoxGeometry(3.4d, 0.9d, 1.6d), wood_736, 0d, 0.45d, 0d);
Val wm_740 = (Val)new Three.Mesh((Val)new Three.PlaneGeometry(3d, 1.2d), M_shaders.patchLit_16((Val)new Three.MeshLambertMaterial(J.O(L2, 4885176d))));
_ = J.Set(J.Get(wm_740, N.rotation, ref S[4932]), N.x, ref S[4933], ((-Math.PI) / 2d));
_ = J.Set(J.Get(wm_740, N.position, ref S[4935]), N.y, ref S[4936], 0.82d);
_ = J.M(tr_739, N.add, ref S[4937], wm_740);
_ = J.M(self, N.sleepPose, ref S[4938]);
return default(Val);
}
public static Val Haywarden_56_sleepPose(Val self) { _ = J.M(J.Get(self, N.pos, ref S[4939]), N.copy, ref S[4940], J.Get(self, N.home, ref S[4941]));
_ = J.Set(self, N.yaw, ref S[4942], 0d);
_ = J.Set(self, N.wetK, ref S[4943], 1d);
_ = J.Set(self, N.burnT, ref S[4944], 0d);
_ = J.M(J.Get(J.Get(self, N.obj, ref S[4945]), N.position, ref S[4946]), N.copy, ref S[4947], J.Get(self, N.pos, ref S[4948]));
_ = J.Set(J.Get(J.Get(self, N.obj, ref S[4951]), N.rotation, ref S[4952]), N.y, ref S[4953], 0d);
_ = J.Set(J.Get(self, N.obj, ref S[4956]), N.visible, ref S[4957], !J.T(J.Get(self, N.dead, ref S[4955])));
_ = J.M(self, N.paint, ref S[4958]);
return default(Val);
}
public static Val Haywarden_56_paint(Val self) { double k_749 = ((J.Gn(self, N.burnT, ref S[4960]) > 0d) ? 0d : J.Gn(self, N.wetK, ref S[4961]));
_ = J.M(J.M(J.Get(J.Get(self, N.strawM, ref S[4962]), N.color, ref S[4963]), N.setHex, ref S[4964], 14729312d), N.lerp, ref S[4965], J.M(v3c_57, N.setHex, ref S[4966], 9075788d), k_749);
_ = J.M(J.Get(J.Get(self, N.glow, ref S[4967]), N.scale, ref S[4968]), N.setScalar, ref S[4969], ((J.Gn(self, N.burnT, ref S[4971]) > 0d) ? 7d : 0.01d));
return default(Val);
}
public static Val Haywarden_56_hitSphere(Val self) { return J.M(v3b_31, N.set, ref S[4972], J.X(J.Get(self, N.pos, ref S[4973]), ref S[4974]), (J.Yn(J.Get(self, N.pos, ref S[4975]), ref S[4976]) + 3.8d), J.Z(J.Get(self, N.pos, ref S[4977]), ref S[4978]));
}
public static Val Haywarden_56_ignite(Val self) { Val G_750 = J.Get(self, N.G, ref S[4979]);
if ((J.Gn(self, N.burnT, ref S[4981]) > 0d)) { return default(Val);
}
_ = J.Set(self, N.wetK, ref S[4982], 0d);
_ = J.Set(self, N.burnT, ref S[4983], 7d);
_ = J.Set(self, N.tickT, ref S[4984], 0.4d);
_ = J.Set(self, N.took, ref S[4985], 0d);
_ = M_audio.sfx_20((Val)("brazier"), default(Val));
_ = M_fx.burst_22(J.M(J.M(self, N.hitSphere, ref S[4986]), N.clone, ref S[4987]), J.O(L1, 50d, 16747056d, 8d, 0.8d, 0.6d, 3d));
_ = J.M(J.Get(G_750, N.ui, ref S[4988]), N.hint, ref S[4989], "It is alight! Anything hurts it now.", 3d);
return default(Val);
}
public static Val Haywarden_56_douse(Val self, Val by_751) { Val G_752 = J.Get(self, N.G, ref S[4990]);
_ = J.Set(self, N.burnT, ref S[4991], 0d);
_ = J.Set(self, N.wetK, ref S[4992], 1d);
_ = J.Set(self, N.took, ref S[4993], 0d);
_ = J.Set(self, N.soakT, ref S[4994], 3d);
_ = M_audio.sfx_20((Val)("splash"), default(Val));
_ = M_fx.burst_22(J.M(J.M(self, N.hitSphere, ref S[4995]), N.clone, ref S[4996]), J.O(L1, 40d, 13162728d, 6d, 0.8d, 0.6d, 3d));
if (J.Eq(by_751, (Val)("trough"))) { _ = J.M(J.Get(G_752, N.ui, ref S[4997]), N.hint, ref S[4998], "It soaks itself in its trough. Dry it again.", 3d);
}
return default(Val);
}
public static Val Haywarden_56_close(Val self) { _ = J.Set(self, N.burnT, ref S[5000], Lib.Min(J.Gn(self, N.burnT, ref S[4999]), 0.05d));
return default(Val);
}
public static Val Haywarden_56_update(Val self, Val dt_753) { if (!J.T(J.M(self, N.tick, ref S[5001], dt_753))) { return default(Val);
}
Val G_754 = J.Get(self, N.G, ref S[5002]);
Val pl_755 = J.Get(G_754, N.player, ref S[5003]);
Val p_756 = J.Get(self, N.pos, ref S[5004]);
Val T_757 = J.Get(G_754, N.tind, ref S[5005]);
Val toP_758 = J.M(v3_30, N.set, ref S[5006], (J.Xn(J.Get(pl_755, N.pos, ref S[5007]), ref S[5008]) - J.Xn(p_756, ref S[5009])), 0d, (J.Zn(J.Get(pl_755, N.pos, ref S[5010]), ref S[5011]) - J.Zn(p_756, ref S[5012])));
double dP_759 = (J.T(out double t253, J.N(J.M(toP_758, N.length, ref S[5013]))) ? t253 : 1d);
if ((J.Gn(self, N.burnT, ref S[5015]) > 0d)) { _ = J.Set(self, N.burnT, ref S[5017], (J.Gn(self, N.burnT, ref S[5016]) - J.N(dt_753)));
Val tt_760 = J.M(v3b_31, N.set, ref S[5018], (J.Xn(J.Get(self, N.trough, ref S[5019]), ref S[5020]) - J.Xn(p_756, ref S[5021])), 0d, (J.Zn(J.Get(self, N.trough, ref S[5022]), ref S[5023]) - J.Zn(p_756, ref S[5024])));
double dT_761 = (J.T(out double t254, J.N(J.M(tt_760, N.length, ref S[5025]))) ? t254 : 1d);
_ = J.Set(self, N.yaw, ref S[5033], (J.Gn(self, N.yaw, ref S[5026]) + (Lib.Atan2(Lib.Sin((Lib.Atan2(J.Xn(tt_760, ref S[5027]), J.Zn(tt_760, ref S[5028])) - J.Gn(self, N.yaw, ref S[5029]))), Lib.Cos((Lib.Atan2(J.Xn(tt_760, ref S[5030]), J.Zn(tt_760, ref S[5031])) - J.Gn(self, N.yaw, ref S[5032])))) * Lib.Min(1d, (J.N(dt_753) * 4d)))));
if ((dT_761 > 1.8d)) { _ = J.Set(p_756, N.x, ref S[5036], (J.Xn(p_756, ref S[5034]) + (((J.Xn(tt_760, ref S[5035]) / dT_761) * 3.2d) * J.N(dt_753))));
_ = J.Set(p_756, N.z, ref S[5039], (J.Zn(p_756, ref S[5037]) + (((J.Zn(tt_760, ref S[5038]) / dT_761) * 3.2d) * J.N(dt_753))));
_ = J.Set(p_756, N.y, ref S[5043], M_world.groundAt_144(J.Xn(p_756, ref S[5040]), J.Zn(p_756, ref S[5041]), (J.Yn(p_756, ref S[5042]) + 2d)));
}
if ((J.Set(self, N.tickT, ref S[5047], (J.Gn(self, N.tickT, ref S[5046]) - J.N(dt_753))) <= 0d)) { _ = J.Set(self, N.tickT, ref S[5048], 1.4d);
_ = J.M(self, N.hurt, ref S[5049], 1d, J.M(J.M(self, N.hitSphere, ref S[5050]), N.clone, ref S[5051]));
}
if (J.NN(out Val t255, T_757)) { _ = J.M(t255, N.igniteAt, ref S[5052], p_756, 2.4d); }
if ((Lib.Random() < (J.N(dt_753) * 40d))) { _ = M_fx.spawn_19(J.M(v3_30, N.set, ref S[5053], (J.Xn(p_756, ref S[5054]) + ((Lib.Random() - 0.5d) * 2d)), ((J.Yn(p_756, ref S[5055]) + 2d) + (Lib.Random() * 4d)), (J.Zn(p_756, ref S[5056]) + ((Lib.Random() - 0.5d) * 2d))), J.O(L5, 0d, 4d, 0d), J.O(L6, ((Lib.Random() < 0.5d) ? 16756800d : 16736288d), 0.6d, 0.6d));
}
if ((!J.T(J.Get(self, N.dead, ref S[5057])) && ((dT_761 < 1.9d) || (J.Gn(self, N.burnT, ref S[5059]) <= 0d)))) { _ = J.M(self, N.douse, ref S[5060], "trough");
}
} else { double d_762 = (Lib.Atan2(J.Xn(toP_758, ref S[5061]), J.Zn(toP_758, ref S[5062])) - J.Gn(self, N.yaw, ref S[5063]));
_ = (d_762 = Lib.Atan2(Lib.Sin(d_762), Lib.Cos(d_762)));
_ = J.Set(self, N.yaw, ref S[5065], (J.Gn(self, N.yaw, ref S[5064]) + Lib.Max(((-2d) * J.N(dt_753)), Lib.Min((2d * J.N(dt_753)), d_762))));
if ((dP_759 > 4.5d)) { double nx_763 = (J.Xn(p_756, ref S[5066]) + (((J.Xn(toP_758, ref S[5067]) / dP_759) * 1.6d) * J.N(dt_753)));
double nz_764 = (J.Zn(p_756, ref S[5068]) + (((J.Zn(toP_758, ref S[5069]) / dP_759) * 1.6d) * J.N(dt_753)));
double gy_765 = M_world.groundAt_144(nx_763, nz_764, (J.Yn(p_756, ref S[5070]) + 2d));
if (((gy_765 > (J.Yn(p_756, ref S[5072]) - 2d)) && (Lib.Hypot((nx_763 - J.Xn(J.Get(self, N.home, ref S[5077]), ref S[5078])), (nz_764 - J.Zn(J.Get(self, N.home, ref S[5079]), ref S[5080]))) < 12d))) { _ = J.Set(p_756, N.x, ref S[5081], nx_763);
_ = J.Set(p_756, N.z, ref S[5082], nz_764);
_ = J.Set(p_756, N.y, ref S[5083], gy_765);
}
}
if (((J.Set(self, N.soakT, ref S[5087], ((J.T(out double t257, J.Gn(self, N.soakT, ref S[5086])) ? t257 : 0d) - J.N(dt_753))) <= 0d) && J.T((J.NN(out Val t258, T_757) ? J.M(t258, N.burningAt, ref S[5088], p_756, 2.2d) : default(Val))))) { _ = J.M(G_754, N.hintOnce, ref S[5089], "tind-guard-fire", "The grass fire dries it and lights it at once!", 4d);
_ = J.M(self, N.ignite, ref S[5090]);
} else { if ((J.Set(self, N.shotT, ref S[5094], (J.Gn(self, N.shotT, ref S[5093]) - J.N(dt_753))) <= 0d)) { _ = J.Set(self, N.shotT, ref S[5095], 2.4d);
Val f_766 = J.M(v3b_31, N.set, ref S[5096], Lib.Sin(J.Gn(self, N.yaw, ref S[5097])), 0d, Lib.Cos(J.Gn(self, N.yaw, ref S[5098])));
_ = J.M(self, N.shoot, ref S[5099], (Val)new Three.Vector3((J.Xn(p_756, ref S[5100]) + (J.Xn(f_766, ref S[5101]) * 2d)), (J.Yn(p_756, ref S[5102]) + 5d), (J.Zn(p_756, ref S[5103]) + (J.Zn(f_766, ref S[5104]) * 2d))), (Val)new Three.Vector3((J.Xn(J.Get(pl_755, N.pos, ref S[5105]), ref S[5106]) + (J.Xn(J.Get(pl_755, N.vel, ref S[5107]), ref S[5108]) * 0.4d)), (J.Yn(J.Get(pl_755, N.pos, ref S[5109]), ref S[5110]) + 0.8d), (J.Zn(J.Get(pl_755, N.pos, ref S[5111]), ref S[5112]) + (J.Zn(J.Get(pl_755, N.vel, ref S[5113]), ref S[5114]) * 0.4d))), 15d, 6967344d, 0.35d);
}
if ((J.Set(self, N.ringT, ref S[5118], (J.N(J.Get(self, N.ringT, ref S[5117])) - J.N(dt_753))) <= 0d)) { _ = J.Set(self, N.ringT, ref S[5119], ((dP_759 < 9d) ? 4.5d : 7d));
_ = J.M(self, N.ringOut, ref S[5120], J.M(p_756, N.clone, ref S[5121]), 9072704d, 8d);
}
if ((((J.Gn(self, N.wetK, ref S[5123]) < 1d) && (J.Set(self, N.dryT, ref S[5127], (J.Gn(self, N.dryT, ref S[5126]) - J.N(dt_753))) <= 0d)) && (J.Gn(self, N.wetK, ref S[5129]) > 0d))) { _ = J.Set(self, N.wetK, ref S[5131], Lib.Min(1d, (J.Gn(self, N.wetK, ref S[5130]) + (J.N(dt_753) * 0.04d))));
}
}
if ((Lib.Random() < ((J.N(dt_753) * 8d) * J.Gn(self, N.wetK, ref S[5133])))) { _ = M_fx.spawn_19(J.M(v3_30, N.set, ref S[5134], (J.Xn(p_756, ref S[5135]) + ((Lib.Random() - 0.5d) * 2.4d)), ((J.Yn(p_756, ref S[5136]) + 3d) + (Lib.Random() * 2d)), (J.Zn(p_756, ref S[5137]) + ((Lib.Random() - 0.5d) * 2.4d))), J.O(L5, 0d, (-3d), 0d), J.O(L6, 10141920d, 0.5d, 0.25d));
}
}
_ = J.M(self, N.paint, ref S[5138]);
_ = J.Set(J.Get(J.Get(self, N.body, ref S[5146]), N.rotation, ref S[5147]), N.z, ref S[5148], (Lib.Sin((J.N(J.Get(self, N.t, ref S[5141])) * ((J.Gn(self, N.burnT, ref S[5143]) > 0d) ? 9d : 1.5d))) * ((J.Gn(self, N.burnT, ref S[5145]) > 0d) ? 0.12d : 0.05d)));
_ = J.M(J.Get(J.Get(self, N.obj, ref S[5149]), N.position, ref S[5150]), N.copy, ref S[5151], p_756);
_ = J.Set(J.Get(J.Get(self, N.obj, ref S[5155]), N.rotation, ref S[5156]), N.y, ref S[5157], J.Get(self, N.yaw, ref S[5154]));
_ = J.M(self, N.touch, ref S[5158], 1.9d, 7d);
return default(Val);
}
public static Val Haywarden_56_fireAt(Val self, Val pos_767, Val r_768) { if ((!J.T(J.Get(self, N.awake, ref S[5159])) || (J.N(J.M(pos_767, N.distanceTo, ref S[5162], J.M(self, N.hitSphere, ref S[5163]))) > J.N(J.Add((Val)(2.8d), r_768))))) { return (Val)(false);
}
if ((J.Gn(self, N.burnT, ref S[5165]) > 0d)) { _ = J.M(self, N.hurt, ref S[5166], 2d, J.M(pos_767, N.clone, ref S[5167]));
} else if ((J.Gn(self, N.wetK, ref S[5169]) > 0.05d)) { _ = J.M(self, N.clang, ref S[5170], J.M(pos_767, N.clone, ref S[5171]));
_ = M_fx.burst_22(J.M(pos_767, N.clone, ref S[5172]), J.O(L1, 12d, 14213352d, 3d, 0.7d, 0.6d, 2d));
_ = J.M(J.Get(self, N.G, ref S[5173]), N.hintOnce, ref S[5174], "tind-guard-wet", "It hisses: the straw is soaked through. Dry it first.", 5d);
} else { _ = J.M(self, N.ignite, ref S[5175]);
_ = J.M(self, N.hurt, ref S[5176], 1d, J.M(pos_767, N.clone, ref S[5177]));
}

return (Val)(true);
}
public static Val Haywarden_56_waterAt(Val self, Val pos_769, Val r_770) { if ((!J.T(J.Get(self, N.awake, ref S[5178])) || (J.N(J.M(pos_769, N.distanceTo, ref S[5181], J.M(self, N.hitSphere, ref S[5182]))) > J.N(J.Add((Val)(2.8d), r_770))))) { return (Val)(false);
}
if ((J.Gn(self, N.burnT, ref S[5184]) > 0d)) { _ = J.M(self, N.douse, ref S[5185]);
_ = J.M(J.Get(J.Get(self, N.G, ref S[5186]), N.ui, ref S[5187]), N.hint, ref S[5188], "You put it out, and soaked it again.", 3d);
} else { _ = J.Set(self, N.wetK, ref S[5189], 1d);
_ = J.M(self, N.clang, ref S[5190], J.M(pos_769, N.clone, ref S[5191]));
}
return (Val)(true);
}
public static Val Haywarden_56_gust(Val self, Val pl_771, Val f_772) { if ((!J.T(J.Get(self, N.awake, ref S[5192])) || (J.Gn(self, N.burnT, ref S[5194]) > 0d))) { return default(Val);
}
double dx_773 = (J.Xn(J.Get(self, N.pos, ref S[5195]), ref S[5196]) - J.Xn(J.Get(pl_771, N.pos, ref S[5197]), ref S[5198]));
double dz_774 = (J.Zn(J.Get(self, N.pos, ref S[5199]), ref S[5200]) - J.Zn(J.Get(pl_771, N.pos, ref S[5201]), ref S[5202]));
double d_775 = Lib.Hypot(dx_773, dz_774);
double reach_776 = (J.T((J.NN(out Val t261, J.Get(J.Get(J.Get(self, N.G, ref S[5203]), N.state, ref S[5204]), N.evo, ref S[5205])) ? J.Get(t261, N.gale, ref S[5206]) : default(Val))) ? 16d : 12d);
if (((d_775 > reach_776) || ((d_775 > 3d) && ((((dx_773 * J.Xn(f_772, ref S[5209])) + (dz_774 * J.Zn(f_772, ref S[5210]))) / d_775) < 0.5d)))) { return default(Val);
}
_ = J.Set(self, N.wetK, ref S[5212], Lib.Max(0d, (J.Gn(self, N.wetK, ref S[5211]) - 0.34d)));
_ = J.Set(self, N.dryT, ref S[5213], 4d);
_ = M_fx.burst_22(J.M(J.M(self, N.hitSphere, ref S[5214]), N.clone, ref S[5215]), J.O(L0, 24d, 13162728d, 6d, 0.6d, 0.5d));
if ((J.Gn(self, N.wetK, ref S[5217]) <= 0.01d)) { _ = J.Set(self, N.wetK, ref S[5218], 0d);
_ = J.M(J.Get(J.Get(self, N.G, ref S[5219]), N.ui, ref S[5220]), N.hint, ref S[5221], "Dry as tinder. Now fire!", 3d);
} else { _ = J.M(J.Get(J.Get(self, N.G, ref S[5222]), N.ui, ref S[5223]), N.hint, ref S[5224], "The wind dries its straw a little.", 2d);
}
return default(Val);
}
public static Val Haywarden_56_pound(Val self, Val p_777) { if (((J.T(J.Get(self, N.awake, ref S[5225])) && (J.Gn(self, N.burnT, ref S[5227]) > 0d)) && (Lib.Hypot((J.Xn(p_777, ref S[5234]) - J.Xn(J.Get(self, N.pos, ref S[5235]), ref S[5236])), (J.Zn(p_777, ref S[5237]) - J.Zn(J.Get(self, N.pos, ref S[5238]), ref S[5239]))) < 3.8d))) { _ = J.M(self, N.hurt, ref S[5240], 1d, p_777);
}
return default(Val);
}
public static Val Haywarden_56_solidHit(Val self, Val pos_778) { return (J.T(out Val t262, J.Get(self, N.awake, ref S[5241])) ? (Val)((J.N(J.M(pos_778, N.distanceTo, ref S[5244], J.M(self, N.hitSphere, ref S[5245]))) < 2d)) : t262);
}
public static Val Haywarden_56_targets(Val self, Val consider_779, Val wantFire_780, Val wantWater_781) { if (!J.T(J.Get(self, N.awake, ref S[5246]))) { return default(Val);
}
Val k_782 = J.Get(J.Get(J.Get(self, N.G, ref S[5247]), N.spells, ref S[5248]), N.kind, ref S[5249]);
if (((J.T(wantFire_780) || J.Eq(k_782, (Val)("ember"))) && ((J.Gn(self, N.wetK, ref S[5251]) <= 0.05d) || (J.Gn(self, N.burnT, ref S[5253]) > 0d)))) { _ = J.C(consider_779, J.M(J.M(self, N.hitSphere, ref S[5254]), N.clone, ref S[5255]), 0.5d);
} else if ((((!J.T(wantFire_780) && !J.T(wantWater_781)) && J.Eq(k_782, (Val)("gale"))) && (J.Gn(self, N.wetK, ref S[5257]) > 0.05d))) { _ = J.C(consider_779, J.M(J.M(self, N.hitSphere, ref S[5258]), N.clone, ref S[5259]), 0.5d);
}

return default(Val);
}
public static Val Gloamhound_60_ctor(Val self, Val G_783) { Val head_790 = default(Val);
_ = Guardian_35_ctor(self, G_783, "wool", "the Gloamhound", "wool", 9d, 3d);
_ = J.Set(self, N.heartKey, ref S[5260], "heart27");
_ = J.Set(self, N.intro, ref S[5261], "It hunts the flock in the dark");
_ = J.Set(self, N.hint, ref S[5262], "Its gloom turns every blow. It fears the lumbs' light: bring three of them close round it (water at its feet draws them).");
_ = J.Set(self, N.home, ref S[5267], M_world.P_147((Val)("wool"), J.Xn(J.Get(M_world.WO_93, N.guard, ref S[5263]), ref S[5264]), J.Zn(J.Get(M_world.WO_93, N.guard, ref S[5265]), ref S[5266]), 0d));
_ = J.M(J.Get(self, N.pos, ref S[5268]), N.copy, ref S[5269], J.Get(self, N.home, ref S[5270]));
_ = J.Set(self, N.dazT, ref S[5271], 0d);
_ = J.Set(self, N.coolT, ref S[5272], 0d);
_ = J.Set(self, N.howlT, ref S[5273], 0d);
_ = J.Set(self, N.shotT, ref S[5274], 2.6d);
_ = J.Set(self, N.yaw, ref S[5275], 0d);
_ = J.Set(self, N.step, ref S[5276], 0d);
Val L_784(double c_791) => M_shaders.patchLit_16((Val)new Three.MeshLambertMaterial(J.O(L11, c_791, true)));
Val fur_785 = M_entities.gloomMat_58(J.O(L10, 2761024d, 1314340d));
Val dark_786 = L_784(1709602d);
Val add_787(Val par_792, Val geo_793, Val mat_794, double x_795, double y_796, double z_797) { Val m_798 = (Val)new Three.Mesh(geo_793, mat_794);
_ = J.M(J.Get(m_798, N.position, ref S[5277]), N.set, ref S[5278], x_795, y_796, z_797);
_ = J.Set(m_798, N.castShadow, ref S[5279], true);
_ = J.M(par_792, N.add, ref S[5280], m_798);
return m_798;
}
Val o_788 = J.Get(self, N.obj, ref S[5281]);
Val b_789 = J.Set(self, N.body, ref S[5282], (Val)new Three.Group());
_ = J.M(o_788, N.add, ref S[5283], b_789);
_ = J.M(J.Get(add_787(b_789, M_entities.sootGeo_59(1.6d, J.A(J.A(1.57d, 0.55d, 0.9d, 0.42d), J.A(1.57d, 0d, 1.1d, 0.42d), J.A(4.71d, 0.6d, 0.9d, 0.42d), J.A(0.5d, 0.85d, 0.5d, 0.4d), J.A(2.6d, 0.85d, 0.5d, 0.4d)), 0.95d), fur_785, 0d, 2.4d, 0d), N.scale, ref S[5284]), N.set, ref S[5285], 1d, 0.8d, 1.7d);
head_790 = J.Set(self, N.head, ref S[5286], (Val)new Three.Group());
_ = J.M(J.Get(head_790, N.position, ref S[5287]), N.set, ref S[5288], 0d, 3.2d, 2.6d);
_ = J.M(b_789, N.add, ref S[5289], head_790);
_ = J.M(J.Get(add_787(head_790, (Val)new Three.IcosahedronGeometry(0.95d, 1d), fur_785, 0d, 0d, 0d), N.scale, ref S[5290]), N.set, ref S[5291], 1d, 0.9d, 1.1d);
_ = add_787(head_790, (Val)new Three.BoxGeometry(0.7d, 0.55d, 1.2d), fur_785, 0d, (-0.25d), 0.9d);
{ Arr t263 = (kept137 ??= J.It(J.A((-1d), 1d))); for (int it263 = 0; it263 < t263.n; it263++) { Val e_799 = t263.a[it263];
{ _ = J.Set(J.Get(add_787(head_790, (Val)new Three.ConeGeometry(0.28d, 0.8d, 4d), fur_785, (J.N(e_799) * 0.5d), 0.85d, (-0.1d)), N.rotation, ref S[5293]), N.z, ref S[5294], ((-J.N(e_799)) * 0.25d));
} } }
_ = J.Set(self, N.eyes, ref S[5296], J.M(J.A((-1d), 1d), N.map, ref S[5295], J.F1((_265, e_800) => add_787(head_790, M_entities.sulkEye_60(0.22d, e_800, 0.25d, 0.45d), (Val)new Three.MeshBasicMaterial(J.O(L2, 11569919d)), (J.N(e_800) * 0.38d), 0.2d, 0.86d))));
_ = J.Set(self, N.legs, ref S[5297], J.A());
{ Arr t265 = (kept138 ??= J.It(J.A(J.A((-0.8d), 1.4d), J.A(0.8d, 1.4d), J.A((-0.8d), (-1.4d)), J.A(0.8d, (-1.4d))))); for (int it265 = 0; it265 < t265.n; it265++) { Val x_801 = J.At(t265.a[it265], 0d);
Val z_802 = J.At(t265.a[it265], 1d);
{ Val g_803 = (Val)new Three.Group();
_ = J.M(J.Get(g_803, N.position, ref S[5298]), N.set, ref S[5299], x_801, 2d, z_802);
_ = J.M(b_789, N.add, ref S[5300], g_803);
_ = add_787(g_803, (Val)new Three.CylinderGeometry(0.22d, 0.16d, 2d, 5d), dark_786, 0d, (-1d), 0d);
_ = J.M(J.Get(self, N.legs, ref S[5301]), N.push, ref S[5302], g_803);
} } }
_ = J.Set(self, N.tail, ref S[5303], add_787(b_789, (Val)new Three.ConeGeometry(0.35d, 2.2d, 5d), fur_785, 0d, 2.6d, (-2.8d)));
_ = J.Set(J.Get(J.Get(self, N.tail, ref S[5306]), N.rotation, ref S[5307]), N.x, ref S[5308], (-2.2d));
_ = J.Set(self, N.shroud, ref S[5309], M_fx.glowSprite_24((Val)(3811930d), 9d, 0.55d));
_ = J.Set(J.Get(J.Get(self, N.shroud, ref S[5312]), N.position, ref S[5313]), N.y, ref S[5314], 2.6d);
_ = J.Set(J.Get(J.Get(self, N.shroud, ref S[5317]), N.material, ref S[5318]), N.blending, ref S[5319], Three.NormalBlending);
_ = J.M(o_788, N.add, ref S[5320], J.Get(self, N.shroud, ref S[5321]));
_ = J.M(self, N.sleepPose, ref S[5322]);
return default(Val);
}
public static Val Gloamhound_60_get_dazzled(Val self) { return (J.T(out Val t269, J.Get(self, N.awake, ref S[5323])) ? (Val)((J.Gn(self, N.dazT, ref S[5325]) > 0d)) : t269);
}
public static Val Gloamhound_60_lumbsNear(Val self, Val r_804) { Val W_805 = J.Get(J.Get(self, N.G, ref S[5326]), N.wool, ref S[5327]);
if (!J.T(W_805)) { return (Val)(0d);
}
double n_806 = 0d;
{ Arr t270 = J.It(J.Get(W_805, N.lumbs, ref S[5328])); for (int it270 = 0; it270 < t270.n; it270++) { Val l_807 = t270.a[it270];
{ if (((!J.T(J.Get(l_807, N.@float, ref S[5329])) && (Lib.Hypot((J.Xn(J.Get(l_807, N.pos, ref S[5338]), ref S[5339]) - J.Xn(J.Get(self, N.pos, ref S[5340]), ref S[5341])), (J.Zn(J.Get(l_807, N.pos, ref S[5342]), ref S[5343]) - J.Zn(J.Get(self, N.pos, ref S[5344]), ref S[5345]))) < J.N(r_804))) && (Math.Abs((J.Yn(J.Get(l_807, N.pos, ref S[5350]), ref S[5351]) - J.Yn(J.Get(self, N.pos, ref S[5352]), ref S[5353]))) < 3d))) { n_806++;
}
} } }
return (Val)(n_806);
}
public static Val Gloamhound_60_scares(Val self, Val p_808) { return (J.T(out Val t271, (J.T(out Val t272, J.Get(self, N.awake, ref S[5354])) ? (Val)((J.Gn(self, N.howlT, ref S[5356]) > 0d)) : t272)) ? (Val)((Lib.Hypot((J.Xn(p_808, ref S[5363]) - J.Xn(J.Get(self, N.pos, ref S[5364]), ref S[5365])), (J.Zn(p_808, ref S[5366]) - J.Zn(J.Get(self, N.pos, ref S[5367]), ref S[5368]))) < 12d)) : t271);
}
public static Val Gloamhound_60_sleepPose(Val self) { _ = J.M(J.Get(self, N.pos, ref S[5369]), N.copy, ref S[5370], J.Get(self, N.home, ref S[5371]));
_ = J.Set(self, N.dazT, ref S[5372], 0d);
_ = J.Set(self, N.coolT, ref S[5373], 0d);
_ = J.Set(self, N.howlT, ref S[5374], 0d);
_ = J.M(J.Get(J.Get(self, N.obj, ref S[5375]), N.position, ref S[5376]), N.copy, ref S[5377], J.Get(self, N.pos, ref S[5378]));
_ = J.Set(J.Get(self, N.obj, ref S[5381]), N.visible, ref S[5382], !J.T(J.Get(self, N.dead, ref S[5380])));
if (J.T(J.Get(self, N.body, ref S[5383]))) { _ = J.Set(J.Get(J.Get(self, N.body, ref S[5386]), N.rotation, ref S[5387]), N.x, ref S[5388], 0d);
_ = J.Set(J.Get(J.Get(self, N.body, ref S[5391]), N.position, ref S[5392]), N.y, ref S[5393], (-1d));
_ = J.Set(J.Get(self, N.shroud, ref S[5395]), N.visible, ref S[5396], true);
}
return default(Val);
}
public static Val Gloamhound_60_hitSphere(Val self) { return J.M(v3b_31, N.set, ref S[5397], J.X(J.Get(self, N.pos, ref S[5398]), ref S[5399]), (J.Yn(J.Get(self, N.pos, ref S[5400]), ref S[5401]) + 2.6d), J.Z(J.Get(self, N.pos, ref S[5402]), ref S[5403]));
}
public static Val Gloamhound_60_close(Val self) { _ = J.M(self, N.howl, ref S[5404]);
return default(Val);
}
public static Val Gloamhound_60_howl(Val self) { Val G_809 = J.Get(self, N.G, ref S[5405]);
_ = J.Set(self, N.dazT, ref S[5406], 0d);
_ = J.Set(self, N.took, ref S[5407], 0d);
_ = J.Set(self, N.coolT, ref S[5408], 3d);
_ = J.Set(self, N.howlT, ref S[5409], 0.8d);
if (J.NN(out Val t277, J.Get(G_809, N.wool, ref S[5410]))) { _ = J.M(t277, N.scare, ref S[5411], J.Get(self, N.pos, ref S[5412]), 12d, 1.2d); }
_ = J.M(self, N.ringOut, ref S[5413], J.M(J.Get(self, N.pos, ref S[5414]), N.clone, ref S[5415]), 9071359d, 9d);
_ = M_audio.sfx_20((Val)("thunder"), default(Val));
_ = J.M(G_809, N.shake, ref S[5416], 0.5d);
_ = M_input.rumble_8(0.8d, 0.5d, 400d);
_ = J.M(J.Get(G_809, N.ui, ref S[5417]), N.hint, ref S[5418], "It howls, and the flock scatters. Bring them back.", 3d);
return default(Val);
}
public static Val Gloamhound_60_update(Val self, Val dt_810) { if (J.T(J.Get(self, N.dead, ref S[5419]))) { _ = J.Set(J.Get(self, N.obj, ref S[5421]), N.visible, ref S[5422], false);
return default(Val);
}
if (!J.T(J.M(self, N.tick, ref S[5423], dt_810))) { if (J.T(J.Get(self, N.body, ref S[5424]))) { _ = J.Set(J.Get(J.Get(self, N.body, ref S[5427]), N.position, ref S[5428]), N.y, ref S[5429], (-1d));
}
return default(Val);
}
Val G_811 = J.Get(self, N.G, ref S[5430]);
Val pl_812 = J.Get(G_811, N.player, ref S[5431]);
Val p_813 = J.Get(self, N.pos, ref S[5432]);
_ = J.Set(self, N.coolT, ref S[5434], (J.Gn(self, N.coolT, ref S[5433]) - J.N(dt_810)));
_ = J.Set(self, N.howlT, ref S[5436], (J.Gn(self, N.howlT, ref S[5435]) - J.N(dt_810)));
_ = J.Set(J.Tmp(out Val t280, J.Get(J.Get(self, N.body, ref S[5437]), N.position, ref S[5438])), N.y, ref S[5443], (J.Yn(t280, ref S[5439]) + ((0d - J.Yn(J.Get(J.Get(self, N.body, ref S[5440]), N.position, ref S[5441]), ref S[5442])) * Lib.Min(1d, (J.N(dt_810) * 4d)))));
double near_814 = J.N(J.M(self, N.lumbsNear, ref S[5444], 5d));
bool fear_815 = (J.N(J.M(self, N.lumbsNear, ref S[5446], 10d)) > 0d);
if ((((J.Gn(self, N.dazT, ref S[5448]) <= 0d) && (J.Gn(self, N.coolT, ref S[5450]) <= 0d)) && (near_814 >= 3d))) { _ = J.Set(self, N.dazT, ref S[5451], HOUND_DAZ_59);
_ = J.Set(self, N.took, ref S[5452], 0d);
_ = M_audio.sfx_20((Val)("chime"), default(Val));
_ = M_fx.burst_22(J.M(J.M(self, N.hitSphere, ref S[5453]), N.clone, ref S[5454]), J.O(L0, 50d, 16773312d, 8d, 0.9d, 0.6d));
_ = J.M(G_811, N.hintOnce, ref S[5455], "wool-guard-open", "The lumbs' light burns its gloom away! Hit it now.", 5d);
}
if ((J.Gn(self, N.dazT, ref S[5457]) > 0d)) { _ = J.Set(self, N.dazT, ref S[5459], (J.Gn(self, N.dazT, ref S[5458]) - J.N(dt_810)));
if ((J.Gn(self, N.dazT, ref S[5461]) <= 0d)) { _ = J.M(self, N.howl, ref S[5462]);
}
}
_ = J.Set(J.Get(self, N.shroud, ref S[5466]), N.visible, ref S[5467], (J.Gn(self, N.dazT, ref S[5465]) <= 0d));
{ Arr t282 = J.It(J.Get(self, N.eyes, ref S[5468])); for (int it282 = 0; it282 < t282.n; it282++) { Val m_826 = t282.a[it282];
{ _ = J.M(J.Get(J.Get(m_826, N.material, ref S[5469]), N.color, ref S[5470]), N.setHex, ref S[5471], ((J.Gn(self, N.dazT, ref S[5473]) > 0d) ? 16769162d : 11569919d));
} } }
double dx_816 = (J.Xn(J.Get(pl_812, N.pos, ref S[5474]), ref S[5475]) - J.Xn(p_813, ref S[5476]));
double dz_817 = (J.Zn(J.Get(pl_812, N.pos, ref S[5477]), ref S[5478]) - J.Zn(p_813, ref S[5479]));
double d_818 = (J.T(out double t283, Lib.Hypot(dx_816, dz_817)) ? t283 : 1d);
double hx_819 = (J.Xn(J.Get(self, N.home, ref S[5480]), ref S[5481]) - J.Xn(p_813, ref S[5482]));
double hz_820 = (J.Zn(J.Get(self, N.home, ref S[5483]), ref S[5484]) - J.Zn(p_813, ref S[5485]));
double hd_821 = Lib.Hypot(hx_819, hz_820);
double vx_822 = 0d;
double vz_823 = 0d;
if (((J.Gn(self, N.dazT, ref S[5487]) <= 0d) && !fear_815)) { if (((d_818 < 18d) && (hd_821 < 14d))) { _ = (vx_822 = ((dx_816 / d_818) * 4.6d));
_ = (vz_823 = ((dz_817 / d_818) * 4.6d));
} else if ((hd_821 > 1d)) { _ = (vx_822 = ((hx_819 / hd_821) * 3d));
_ = (vz_823 = ((hz_820 / hd_821) * 3d));
}

}
if ((d_818 < 3.2d)) { _ = (vx_822 = (vz_823 = 0d));
}
_ = J.Set(p_813, N.x, ref S[5489], (J.Xn(p_813, ref S[5488]) + (vx_822 * J.N(dt_810))));
_ = J.Set(p_813, N.z, ref S[5491], (J.Zn(p_813, ref S[5490]) + (vz_823 * J.N(dt_810))));
double gy_824 = M_world.groundAt_144(J.Xn(p_813, ref S[5492]), J.Zn(p_813, ref S[5493]), (J.Yn(p_813, ref S[5494]) + 3d));
if ((gy_824 > (-double.PositiveInfinity))) { _ = J.Set(p_813, N.y, ref S[5495], gy_824);
}
double want_825 = Lib.Atan2((J.T(out double t284, vx_822) ? t284 : dx_816), (J.T(out double t285, vz_823) ? t285 : dz_817));
_ = J.Set(self, N.yaw, ref S[5499], (J.Gn(self, N.yaw, ref S[5496]) + (Lib.Atan2(Lib.Sin((want_825 - J.Gn(self, N.yaw, ref S[5497]))), Lib.Cos((want_825 - J.Gn(self, N.yaw, ref S[5498])))) * Lib.Min(1d, (J.N(dt_810) * 5d)))));
_ = J.Set(J.Get(J.Get(self, N.obj, ref S[5503]), N.rotation, ref S[5504]), N.y, ref S[5505], J.Get(self, N.yaw, ref S[5502]));
_ = J.Set(self, N.step, ref S[5507], J.Add(J.Get(self, N.step, ref S[5506]), (Val)(((J.N(dt_810) * Lib.Hypot(vx_822, vz_823)) * 1.6d))));
_ = J.M(J.Get(self, N.legs, ref S[5508]), N.forEach, ref S[5509], J.F2((_274, g_827, i_828) => { _ = J.Set(J.Get(g_827, N.rotation, ref S[5512]), N.x, ref S[5513], (Lib.Sin(J.N(J.Add(J.Get(self, N.step, ref S[5511]), (Val)(((J.N(i_828) % 2d) * Math.PI))))) * 0.5d));
return default(Val);
}));
_ = J.Set(J.Get(J.Get(self, N.body, ref S[5518]), N.rotation, ref S[5519]), N.x, ref S[5520], (((J.Gn(self, N.dazT, ref S[5517]) > 0d) || fear_815) ? (-0.18d) : 0d));
_ = J.Set(J.Get(J.Get(self, N.head, ref S[5525]), N.position, ref S[5526]), N.y, ref S[5527], (((J.Gn(self, N.dazT, ref S[5524]) > 0d) || fear_815) ? 2.6d : 3.2d));
_ = J.M(J.Get(J.Get(self, N.obj, ref S[5528]), N.position, ref S[5529]), N.copy, ref S[5530], p_813);
if (((((J.Gn(self, N.dazT, ref S[5532]) <= 0d) && !fear_815) && (d_818 > 6d)) && (J.Set(self, N.shotT, ref S[5536], (J.Gn(self, N.shotT, ref S[5535]) - J.N(dt_810))) <= 0d))) { _ = J.Set(self, N.shotT, ref S[5537], 2.8d);
_ = J.M(self, N.shoot, ref S[5538], (Val)new Three.Vector3(J.X(p_813, ref S[5539]), (J.Yn(p_813, ref S[5540]) + 3.4d), J.Z(p_813, ref S[5541])), (Val)new Three.Vector3((J.Xn(J.Get(pl_812, N.pos, ref S[5542]), ref S[5543]) + (J.Xn(J.Get(pl_812, N.vel, ref S[5544]), ref S[5545]) * 0.4d)), (J.Yn(J.Get(pl_812, N.pos, ref S[5546]), ref S[5547]) + 0.8d), (J.Zn(J.Get(pl_812, N.pos, ref S[5548]), ref S[5549]) + (J.Zn(J.Get(pl_812, N.vel, ref S[5550]), ref S[5551]) * 0.4d))), 15d, 9071359d, 0.3d);
}
if ((J.Gn(self, N.dazT, ref S[5553]) <= 0d)) { _ = J.M(self, N.touch, ref S[5554], 2.8d, 4d);
}
if (((Lib.Random() < (J.N(dt_810) * 8d)) && (J.Gn(self, N.dazT, ref S[5556]) <= 0d))) { _ = M_fx.spawn_19(J.M(v3_30, N.set, ref S[5557], (J.Xn(p_813, ref S[5558]) + ((Lib.Random() - 0.5d) * 3d)), ((J.Yn(p_813, ref S[5559]) + 1d) + (Lib.Random() * 3d)), (J.Zn(p_813, ref S[5560]) + ((Lib.Random() - 0.5d) * 3d))), J.O(L5, 0d, 1d, 0d), J.O(L6, 4864618d, 0.8d, 0.7d));
}
return default(Val);
}
public static Val Gloamhound_60_fireAt(Val self, Val pos_829, Val r_830) { if ((!J.T(J.Get(self, N.awake, ref S[5561])) || (J.N(J.M(pos_829, N.distanceTo, ref S[5564], J.M(self, N.hitSphere, ref S[5565]))) > J.N(J.Add((Val)(2.8d), r_830))))) { return (Val)(false);
}
if ((J.Gn(self, N.dazT, ref S[5567]) > 0d)) { _ = J.M(self, N.hurt, ref S[5568], 1d, J.M(pos_829, N.clone, ref S[5569]));
} else { _ = J.M(self, N.clang, ref S[5570], J.M(pos_829, N.clone, ref S[5571]));
}
return (Val)(true);
}
public static Val Gloamhound_60_waterAt(Val self) { return (Val)(false);
}
public static Val Gloamhound_60_pound(Val self, Val q_831) { if (((J.Gn(self, N.dazT, ref S[5573]) > 0d) && (Lib.Hypot((J.Xn(q_831, ref S[5580]) - J.Xn(J.Get(self, N.pos, ref S[5581]), ref S[5582])), (J.Zn(q_831, ref S[5583]) - J.Zn(J.Get(self, N.pos, ref S[5584]), ref S[5585]))) < 5d))) { _ = J.M(self, N.hurt, ref S[5586], 2d, J.M(q_831, N.clone, ref S[5587]));
}
return default(Val);
}
public static Val Gloamhound_60_solidHit(Val self, Val pos_832) { return (J.T(out Val t290, J.Get(self, N.awake, ref S[5588])) ? (Val)((J.N(J.M(pos_832, N.distanceTo, ref S[5591], J.M(self, N.hitSphere, ref S[5592]))) < 2.4d)) : t290);
}
public static Val Gloamhound_60_targets(Val self, Val consider_833, Val wantFire_834, Val wantWater_835) { if (!J.T(J.Get(self, N.awake, ref S[5593]))) { return default(Val);
}
Val k_836 = J.Get(J.Get(J.Get(self, N.G, ref S[5594]), N.spells, ref S[5595]), N.kind, ref S[5596]);
if (((J.T(wantFire_834) || J.Eq(k_836, (Val)("ember"))) && (J.Gn(self, N.dazT, ref S[5598]) > 0d))) { _ = J.C(consider_833, J.M(J.M(self, N.hitSphere, ref S[5599]), N.clone, ref S[5600]), 0.5d);
}
if (((J.T(wantWater_835) || J.Eq(k_836, (Val)("tide"))) && (J.Gn(self, N.dazT, ref S[5602]) <= 0d))) { Val pl_837 = J.Get(J.Get(J.Get(self, N.G, ref S[5603]), N.player, ref S[5604]), N.pos, ref S[5605]);
Val f_838 = J.M(v3b_31, N.set, ref S[5606], J.X(J.Get(self, N.pos, ref S[5607]), ref S[5608]), (J.Yn(J.Get(self, N.pos, ref S[5609]), ref S[5610]) + 0.3d), J.Z(J.Get(self, N.pos, ref S[5611]), ref S[5612]));
if ((Lib.Hypot((J.Xn(f_838, ref S[5617]) - J.Xn(pl_837, ref S[5618])), (J.Zn(f_838, ref S[5619]) - J.Zn(pl_837, ref S[5620]))) < 14d)) { _ = J.C(consider_833, J.M(J.M(f_838, N.clone, ref S[5621]), N.add, ref S[5622], J.M(J.M(J.M(v3_30, N.set, ref S[5623], (J.Xn(pl_837, ref S[5624]) - J.Xn(f_838, ref S[5625])), 0d, (J.Zn(pl_837, ref S[5626]) - J.Zn(f_838, ref S[5627]))), N.normalize, ref S[5628]), N.multiplyScalar, ref S[5629], 2.4d)), 0.4d);
}
}
return default(Val);
}
public static Val Millwheel_61_ctor(Val self, Val G_839) { Val stone_842 = default(Val);
Val water_844 = default(Val);
_ = Guardian_35_ctor(self, G_839, "weir", "the Millwheel", "weir", 9d, 3d);
_ = J.Set(self, N.heartKey, ref S[5630], "heart26");
_ = J.Set(self, N.intro, ref S[5631], "It turns the water of the whole hill");
_ = J.Set(self, N.hint, ref S[5632], "Its paddles throw off every blow while the water turns it. Dam both of its channels with Terra.");
_ = J.Set(self, N.home, ref S[5637], M_world.P_147((Val)("weir"), J.Xn(J.Get(M_world.WF_92, N.guard, ref S[5633]), ref S[5634]), J.Zn(J.Get(M_world.WF_92, N.guard, ref S[5635]), ref S[5636]), 0d));
_ = J.M(J.Get(self, N.pos, ref S[5638]), N.copy, ref S[5639], J.Get(self, N.home, ref S[5640]));
_ = J.Set(self, N.spin, ref S[5641], 1d);
_ = J.Set(self, N.openT, ref S[5642], 0d);
_ = J.Set(self, N.kick, ref S[5643], 0d);
_ = J.Set(self, N.shotT, ref S[5644], 2.4d);
_ = J.Set(self, N.ringT, ref S[5645], 6d);
_ = J.Set(self, N.ang, ref S[5646], 0d);
Val L_840(double c_847) => M_shaders.patchLit_16((Val)new Three.MeshLambertMaterial(J.O(L11, c_847, true)));
Val wood_841 = L_840(6965802d);
stone_842 = L_840(9080456d);
Val moss_843 = L_840(4880954d);
water_844 = (Val)new Three.MeshLambertMaterial(J.O(L25, 5941480d, 1194586d, true, 0.85d, Three.DoubleSide));
Val add_845(Val par_848, Val geo_849, Val mat_850, double x_851, double y_852, Val z_853) { Val m_854 = (Val)new Three.Mesh(geo_849, mat_850);
_ = J.M(J.Get(m_854, N.position, ref S[5647]), N.set, ref S[5648], x_851, y_852, z_853);
_ = J.Set(m_854, N.castShadow, ref S[5649], true);
_ = J.M(par_848, N.add, ref S[5650], m_854);
return m_854;
}
Val o_846 = J.Get(self, N.obj, ref S[5651]);
_ = J.Set(self, N.wheel, ref S[5652], (Val)new Three.Group());
_ = J.Set(J.Get(J.Get(self, N.wheel, ref S[5655]), N.position, ref S[5656]), N.y, ref S[5657], 4.6d);
_ = J.M(o_846, N.add, ref S[5658], J.Get(self, N.wheel, ref S[5659]));
{ Arr t292 = (kept139 ??= J.It(J.A((-0.9d), 0.9d))); for (int it292 = 0; it292 < t292.n; it292++) { Val zz_855 = t292.a[it292];
{ _ = add_845(J.Get(self, N.wheel, ref S[5660]), (Val)new Three.TorusGeometry(3.4d, 0.22d, 6d, 24d), wood_841, 0d, 0d, zz_855);
} } }
{ double k_856 = 0d;
for (; (k_856 < 12d); k_856++) { { double a_857 = (((k_856 / 12d) * Math.PI) * 2d);
Val pad_858 = add_845(J.Get(self, N.wheel, ref S[5661]), (Val)new Three.BoxGeometry(1.3d, 0.16d, 2d), wood_841, (Lib.Cos(a_857) * 3.5d), (Lib.Sin(a_857) * 3.5d), (Val)(0d));
_ = J.Set(J.Get(pad_858, N.rotation, ref S[5663]), N.z, ref S[5664], a_857);
if (((k_856 % 2d) == 0d)) { Val sp_859 = add_845(J.Get(self, N.wheel, ref S[5665]), (Val)new Three.BoxGeometry(3.4d, 0.18d, 0.18d), wood_841, (Lib.Cos(a_857) * 1.7d), (Lib.Sin(a_857) * 1.7d), (Val)(0d));
_ = J.Set(J.Get(sp_859, N.rotation, ref S[5667]), N.z, ref S[5668], a_857);
}
} } }
_ = J.Set(J.Get(add_845(J.Get(self, N.wheel, ref S[5671]), (Val)new Three.CylinderGeometry(0.9d, 0.9d, 2.2d, 10d), moss_843, 0d, 0d, (Val)(0d)), N.rotation, ref S[5672]), N.x, ref S[5673], (Math.PI / 2d));
_ = J.Set(self, N.eyes, ref S[5674], J.A());
{ Arr t296 = (kept140 ??= J.It(J.A((-1.12d), 1.12d))); for (int it296 = 0; it296 < t296.n; it296++) { Val zz_860 = t296.a[it296];
{ { Arr t297 = (kept141 ??= J.It(J.A((-1d), 1d))); for (int it297 = 0; it297 < t297.n; it297++) { Val e_861 = t297.a[it297];
{ Val m_862 = add_845(o_846, (Val)new Three.SphereGeometry(0.2d, 8d, 6d), (Val)new Three.MeshBasicMaterial(J.O(L2, 10152191d)), (J.N(e_861) * 0.38d), 4.85d, zz_860);
_ = J.M(J.Get(self, N.eyes, ref S[5675]), N.push, ref S[5676], m_862);
} } }
} } }
{ Arr t298 = (kept142 ??= J.It(J.A((-1.5d), 1.5d))); for (int it298 = 0; it298 < t298.n; it298++) { Val zz_863 = t298.a[it298];
{ _ = add_845(o_846, (Val)new Three.BoxGeometry(0.5d, 4.8d, 0.5d), stone_842, 0d, 2.4d, zz_863);
_ = add_845(o_846, (Val)new Three.BoxGeometry(2.6d, 0.5d, 0.6d), stone_842, 0d, 0.25d, zz_863);
} } }
_ = J.Set(self, N.chans, ref S[5739], J.M(J.A((-1d), 1d), N.map, ref S[5677], J.F1((_283, e_864) => { Val loc_865(double x_879, double y_880) => J.M(J.M(J.M(J.Get(self, N.home, ref S[5678]), N.clone, ref S[5679]), N.add, ref S[5680], J.M(v3_30, N.set, ref S[5681], (x_879 * J.N(e_864)), 0d, 0d)), N.setY, ref S[5682], (M_world.groundAt_144((J.Xn(J.Get(self, N.home, ref S[5683]), ref S[5684]) + (x_879 * J.N(e_864))), J.Zn(J.Get(self, N.home, ref S[5685]), ref S[5686]), (J.Yn(J.Get(self, N.home, ref S[5687]), ref S[5688]) + 6d)) + y_880));
Val basin_866 = loc_865(11.5d, 0d);
Val dam_867 = loc_865(8.6d, 0d);
Val tower_868 = loc_865(4.2d, 0d);
Val g_869 = lvl_34((Val)new Three.Group(), (Val)("weir"));
_ = J.M(J.Get(G_839, N.scene, ref S[5689]), N.add, ref S[5690], g_869);
Val b_870 = (Val)new Three.Mesh((Val)new Three.CylinderGeometry(1.5d, 1.7d, 0.8d, 12d), stone_842);
_ = J.M(J.M(J.Get(b_870, N.position, ref S[5691]), N.copy, ref S[5692], basin_866), N.setY, ref S[5693], (J.Yn(basin_866, ref S[5694]) + 0.4d));
_ = J.M(g_869, N.add, ref S[5695], b_870);
Val bw_871 = (Val)new Three.Mesh((Val)new Three.CircleGeometry(1.3d, 12d), water_844);
_ = J.Set(J.Get(bw_871, N.rotation, ref S[5697]), N.x, ref S[5698], ((-Math.PI) / 2d));
_ = J.M(J.M(J.Get(bw_871, N.position, ref S[5699]), N.copy, ref S[5700], basin_866), N.setY, ref S[5701], (J.Yn(basin_866, ref S[5702]) + 0.75d));
_ = J.M(g_869, N.add, ref S[5703], bw_871);
double len_872 = J.N(J.M(basin_866, N.distanceTo, ref S[5704], tower_868));
Val mid_873 = J.M(J.M(basin_866, N.clone, ref S[5705]), N.lerp, ref S[5706], tower_868, 0.5d);
Val tr_874 = (Val)new Three.Mesh((Val)new Three.BoxGeometry(len_872, 0.5d, 1.9d), stone_842);
_ = J.M(J.M(J.Get(tr_874, N.position, ref S[5707]), N.copy, ref S[5708], mid_873), N.setY, ref S[5709], (J.Yn(mid_873, ref S[5710]) + 0.05d));
_ = J.M(g_869, N.add, ref S[5711], tr_874);
Val wm_875 = (Val)new Three.Mesh((Val)new Three.BoxGeometry(len_872, 0.14d, 1.3d), water_844);
_ = J.M(J.M(J.Get(wm_875, N.position, ref S[5712]), N.copy, ref S[5713], mid_873), N.setY, ref S[5714], (J.Yn(mid_873, ref S[5715]) + 0.34d));
_ = J.M(g_869, N.add, ref S[5716], wm_875);
Val tw_876 = (Val)new Three.Mesh((Val)new Three.BoxGeometry(1.6d, 9d, 1.6d), stone_842);
_ = J.M(J.M(J.Get(tw_876, N.position, ref S[5717]), N.copy, ref S[5718], tower_868), N.setY, ref S[5719], (J.Yn(tower_868, ref S[5720]) + 4.5d));
_ = J.M(g_869, N.add, ref S[5721], tw_876);
_ = J.M(M_world.colliders_154, N.push, ref S[5722], J.O(L26, J.X(tower_868, ref S[5723]), J.Z(tower_868, ref S[5724]), 1.1d, (J.Yn(tower_868, ref S[5725]) + 9d)));
Val spout_877 = (Val)new Three.Mesh((Val)new Three.BoxGeometry(2.6d, 0.35d, 1.1d), stone_842);
_ = J.M(J.M(J.Get(spout_877, N.position, ref S[5726]), N.copy, ref S[5727], tower_868), N.add, ref S[5728], J.M(v3_30, N.set, ref S[5729], ((-J.N(e_864)) * 1.6d), 8.7d, 0d));
_ = J.M(g_869, N.add, ref S[5730], spout_877);
Val fall_878 = (Val)new Three.Mesh((Val)new Three.PlaneGeometry(1d, 1.2d), water_844);
_ = J.M(J.M(J.Get(fall_878, N.position, ref S[5731]), N.copy, ref S[5732], tower_868), N.add, ref S[5733], J.M(v3_30, N.set, ref S[5734], ((-J.N(e_864)) * 2.8d), 8d, 0d));
_ = J.Set(J.Get(fall_878, N.rotation, ref S[5736]), N.y, ref S[5737], (Math.PI / 2d));
_ = J.M(g_869, N.add, ref S[5738], fall_878);
return J.O(L27, e_864, basin_866, dam_867, tower_868, wm_875, fall_878, 1d);
})));
{ Arr t301 = (kept143 ??= J.It(J.A((-1.5d), 1.5d))); for (int it301 = 0; it301 < t301.n; it301++) { Val z_881 = t301.a[it301];
{ _ = J.M(M_world.colliders_154, N.push, ref S[5740], J.O(L26, J.X(J.Get(self, N.home, ref S[5741]), ref S[5742]), J.Add(J.Z(J.Get(self, N.home, ref S[5743]), ref S[5744]), z_881), 0.5d, (J.Yn(J.Get(self, N.home, ref S[5745]), ref S[5746]) + 4.8d)));
} } }
_ = J.M(self, N.sleepPose, ref S[5747]);
return default(Val);
}
public static Val Millwheel_61_dammed(Val self, Val c_882) { Val ps_883 = (J.T(out Val t302, (J.NN(out Val t303, J.Get(J.Get(self, N.G, ref S[5748]), N.spells, ref S[5749])) ? J.Get(t303, N.pillars, ref S[5750]) : default(Val))) ? t302 : J.A());
return (J.T(out Val t304, J.M(ps_883, N.find, ref S[5751], J.F1((_286, p_884) => (Val)((((J.Gn(p_884, N.life, ref S[5753]) > 0d) && (Lib.Hypot((J.Xn(p_884, ref S[5761]) - J.Xn(J.Get(c_882, N.dam, ref S[5762]), ref S[5763])), (J.Zn(p_884, ref S[5764]) - J.Zn(J.Get(c_882, N.dam, ref S[5765]), ref S[5766]))) < (J.Gn(p_884, N.r, ref S[5767]) + 0.5d))) && (Math.Abs((J.N(J.Get(p_884, N.@base, ref S[5771])) - J.Yn(J.Get(c_882, N.dam, ref S[5772]), ref S[5773]))) < 3d)))))) ? t304 : Val.Null);
}
public static Val Millwheel_61_get_open(Val self) { return (J.T(out Val t306, J.Get(self, N.awake, ref S[5774])) ? (Val)((J.N(J.Get(self, N.spin, ref S[5776])) < 0.15d)) : t306);
}
public static Val Millwheel_61_sleepPose(Val self) { _ = J.M(J.Get(self, N.pos, ref S[5777]), N.copy, ref S[5778], J.Get(self, N.home, ref S[5779]));
_ = J.Set(self, N.spin, ref S[5780], 1d);
_ = J.Set(self, N.openT, ref S[5781], 0d);
_ = J.Set(self, N.kick, ref S[5782], 0d);
_ = J.M(J.Get(J.Get(self, N.obj, ref S[5783]), N.position, ref S[5784]), N.copy, ref S[5785], J.Get(self, N.pos, ref S[5786]));
_ = J.Set(J.Get(self, N.obj, ref S[5789]), N.visible, ref S[5790], !J.T(J.Get(self, N.dead, ref S[5788])));
{ Arr t308 = J.It((J.T(out Val t309, J.Get(self, N.chans, ref S[5791])) ? t309 : J.A())); for (int it308 = 0; it308 < t308.n; it308++) { Val c_885 = t308.a[it308];
{ _ = J.Set(J.Get(c_885, N.water, ref S[5797]), N.visible, ref S[5798], J.Set(J.Get(c_885, N.fall, ref S[5795]), N.visible, ref S[5796], !J.T(J.Get(self, N.dead, ref S[5794]))));
} } }
return default(Val);
}
public static Val Millwheel_61_hitSphere(Val self) { return J.M(v3b_31, N.set, ref S[5799], J.X(J.Get(self, N.pos, ref S[5800]), ref S[5801]), (J.Yn(J.Get(self, N.pos, ref S[5802]), ref S[5803]) + 4.6d), J.Z(J.Get(self, N.pos, ref S[5804]), ref S[5805]));
}
public static Val Millwheel_61_close(Val self) { _ = J.M(self, N.heave, ref S[5806]);
return default(Val);
}
public static Val Millwheel_61_heave(Val self) { Val G_886 = J.Get(self, N.G, ref S[5807]);
{ Arr t312 = J.It(J.Get(self, N.chans, ref S[5808])); for (int it312 = 0; it312 < t312.n; it312++) { Val c_887 = t312.a[it312];
{ Val p_888 = J.M(self, N.dammed, ref S[5809], c_887);
if (J.T(p_888)) { _ = J.Set(p_888, N.life, ref S[5810], 0.05d);
}
} } }
_ = J.Set(self, N.openT, ref S[5811], 0d);
_ = J.Set(self, N.took, ref S[5812], 0d);
_ = J.Set(self, N.kick, ref S[5813], 1.2d);
_ = J.M(self, N.ringOut, ref S[5814], J.M(J.Get(self, N.pos, ref S[5815]), N.clone, ref S[5816]), 6994152d, 9d);
_ = M_audio.sfx_20((Val)("thud"), default(Val));
_ = J.M(G_886, N.shake, ref S[5817], 0.6d);
_ = M_input.rumble_8(0.9d, 0.6d, 400d);
_ = J.M(J.Get(G_886, N.ui, ref S[5818]), N.hint, ref S[5819], "It heaves, and the dams crumble. The water turns it again.", 3d);
return default(Val);
}
public static Val Millwheel_61_update(Val self, Val dt_889) { if (J.T(J.Get(self, N.dead, ref S[5820]))) { _ = J.Set(J.Get(self, N.obj, ref S[5822]), N.visible, ref S[5823], false);
{ Arr t314 = J.It(J.Get(self, N.chans, ref S[5824])); for (int it314 = 0; it314 < t314.n; it314++) { Val c_896 = t314.a[it314];
{ _ = J.Set(J.Get(c_896, N.water, ref S[5829]), N.visible, ref S[5830], J.Set(J.Get(c_896, N.fall, ref S[5827]), N.visible, ref S[5828], false));
} } }
}
Val G_890 = J.Get(self, N.G, ref S[5831]);
bool here_891 = J.Eq(J.Get(G_890, N.level, ref S[5832]), (Val)("weir"));
if ((here_891 && J.T(J.Get(self, N.chans, ref S[5833])))) { Val n_897 = (Val)(0d);
{ Arr t317 = J.It(J.Get(self, N.chans, ref S[5834])); for (int it317 = 0; it317 < t317.n; it317++) { Val c_899 = t317.a[it317];
{ _ = J.Set(c_899, N.flow, ref S[5836], (J.T(J.M(self, N.dammed, ref S[5835], c_899)) ? 0d : 1d));
_ = (n_897 = J.Add(n_897, J.Get(c_899, N.flow, ref S[5837])));
_ = J.Set(J.Get(c_899, N.water, ref S[5842]), N.visible, ref S[5843], ((J.N(J.Get(c_899, N.flow, ref S[5840])) > 0d) && !J.T(J.Get(self, N.dead, ref S[5841]))));
_ = J.Set(J.Get(c_899, N.fall, ref S[5847]), N.visible, ref S[5848], J.Get(J.Get(c_899, N.water, ref S[5845]), N.visible, ref S[5846]));
_ = J.Set(J.Get(J.Get(c_899, N.fall, ref S[5853]), N.scale, ref S[5854]), N.y, ref S[5855], (1d + (Lib.Sin(J.N(J.Add((Val)((J.N(J.Get(G_890, N.time, ref S[5851])) * 13d)), J.Get(c_899, N.e, ref S[5852])))) * 0.05d)));
} } }
_ = J.Set(self, N.kick, ref S[5857], Lib.Max(0d, (J.N(J.Get(self, N.kick, ref S[5856])) - J.N(dt_889))));
double want_898 = Lib.Max((J.N(n_897) / 2d), ((J.N(J.Get(self, N.kick, ref S[5859])) > 0d) ? 1d : 0d));
_ = J.Set(self, N.spin, ref S[5862], J.Add(J.Get(self, N.spin, ref S[5860]), (Val)(Lib.Max(((-J.N(dt_889)) * 1.2d), Lib.Min((J.N(dt_889) * 2d), (want_898 - J.N(J.Get(self, N.spin, ref S[5861]))))))));
_ = J.Set(self, N.ang, ref S[5865], (J.Gn(self, N.ang, ref S[5863]) + ((J.N(J.Get(self, N.spin, ref S[5864])) * J.N(dt_889)) * 2.2d)));
_ = J.Set(J.Get(J.Get(self, N.wheel, ref S[5869]), N.rotation, ref S[5870]), N.z, ref S[5871], J.Get(self, N.ang, ref S[5868]));
}
if (!J.T(J.M(self, N.tick, ref S[5872], dt_889))) { return default(Val);
}
Val pl_892 = J.Get(G_890, N.player, ref S[5873]);
Val p_893 = J.Get(self, N.pos, ref S[5874]);
double d_894 = Lib.Hypot((J.Xn(J.Get(pl_892, N.pos, ref S[5875]), ref S[5876]) - J.Xn(p_893, ref S[5877])), (J.Zn(J.Get(pl_892, N.pos, ref S[5878]), ref S[5879]) - J.Zn(p_893, ref S[5880])));
bool open_895 = (J.N(J.Get(self, N.spin, ref S[5882])) < 0.15d);
{ Arr t323 = J.It(J.Get(self, N.eyes, ref S[5883])); for (int it323 = 0; it323 < t323.n; it323++) { Val m_900 = t323.a[it323];
{ _ = J.M(J.Get(J.Get(m_900, N.material, ref S[5884]), N.color, ref S[5885]), N.setHex, ref S[5886], (open_895 ? 16765562d : 10152191d));
} } }
if (open_895) { _ = J.Set(self, N.openT, ref S[5888], J.Add(J.Get(self, N.openT, ref S[5887]), dt_889));
_ = J.M(G_890, N.hintOnce, ref S[5889], "weir-guard-open", "It has stopped! Ember now, or a ground pound beside it.", 5d);
if ((J.Gn(self, N.openT, ref S[5891]) > MILL_OPEN_58)) { _ = J.M(self, N.heave, ref S[5892]);
}
} else { _ = J.Set(self, N.openT, ref S[5893], 0d);
if ((J.Set(self, N.shotT, ref S[5897], (J.Gn(self, N.shotT, ref S[5896]) - J.N(dt_889))) <= 0d)) { _ = J.Set(self, N.shotT, ref S[5898], 2.3d);
_ = J.M(self, N.shoot, ref S[5899], (Val)new Three.Vector3(J.X(p_893, ref S[5900]), (J.Yn(p_893, ref S[5901]) + 8.2d), J.Z(p_893, ref S[5902])), (Val)new Three.Vector3((J.Xn(J.Get(pl_892, N.pos, ref S[5903]), ref S[5904]) + (J.Xn(J.Get(pl_892, N.vel, ref S[5905]), ref S[5906]) * 0.4d)), (J.Yn(J.Get(pl_892, N.pos, ref S[5907]), ref S[5908]) + 0.8d), (J.Zn(J.Get(pl_892, N.pos, ref S[5909]), ref S[5910]) + (J.Zn(J.Get(pl_892, N.vel, ref S[5911]), ref S[5912]) * 0.4d))), 15d, 5943536d, 0.4d);
}
if ((J.Set(self, N.ringT, ref S[5916], (J.N(J.Get(self, N.ringT, ref S[5915])) - J.N(dt_889))) <= 0d)) { _ = J.Set(self, N.ringT, ref S[5917], ((d_894 < 10d) ? 4.5d : 7d));
_ = J.M(self, N.ringOut, ref S[5918], J.M(p_893, N.clone, ref S[5919]), 6994152d, 8d);
}
{ Arr t324 = J.It(J.Get(self, N.chans, ref S[5920])); for (int it324 = 0; it324 < t324.n; it324++) { Val c_901 = t324.a[it324];
{ if ((J.T(J.Get(c_901, N.flow, ref S[5921])) && (Lib.Random() < (J.N(dt_889) * 14d)))) { _ = M_fx.spawn_19(J.M(J.M(v3_30, N.copy, ref S[5922], p_893), N.add, ref S[5923], J.M(v3b_31, N.set, ref S[5924], ((-J.N(J.Get(c_901, N.e, ref S[5925]))) * 1.4d), 7.6d, ((Lib.Random() - 0.5d) * 1.4d))), J.O(L5, (((-J.N(J.Get(c_901, N.e, ref S[5926]))) * 2d) + ((Lib.Random() - 0.5d) * 3d)), (1d + (Lib.Random() * 2d)), ((Lib.Random() - 0.5d) * 3d)), J.O(L6, 14216959d, 0.6d, 0.35d));
}
} } }
}
_ = J.M(self, N.touch, ref S[5927], 3d, 8.4d);
return default(Val);
}
public static Val Millwheel_61_fireAt(Val self, Val pos_902, Val r_903) { if ((!J.T(J.Get(self, N.awake, ref S[5928])) || (J.N(J.M(pos_902, N.distanceTo, ref S[5931], J.M(self, N.hitSphere, ref S[5932]))) > J.N(J.Add((Val)(3.6d), r_903))))) { return (Val)(false);
}
if (J.T(J.Get(self, N.open, ref S[5933]))) { _ = J.M(self, N.hurt, ref S[5934], 1d, J.M(pos_902, N.clone, ref S[5935]));
} else { _ = J.M(self, N.clang, ref S[5936], J.M(pos_902, N.clone, ref S[5937]));
}
return (Val)(true);
}
public static Val Millwheel_61_waterAt(Val self, Val pos_904, Val r_905) { if ((!J.T(J.Get(self, N.awake, ref S[5938])) || (J.N(J.M(pos_904, N.distanceTo, ref S[5941], J.M(self, N.hitSphere, ref S[5942]))) > J.N(J.Add((Val)(3.6d), r_905))))) { return (Val)(false);
}
if (J.T(J.Get(self, N.open, ref S[5943]))) { _ = J.Set(self, N.kick, ref S[5944], 2.5d);
_ = J.M(J.Get(J.Get(self, N.G, ref S[5945]), N.ui, ref S[5946]), N.hint, ref S[5947], "Water turns it again! Not water.", 3d);
}
return (Val)(true);
}
public static Val Millwheel_61_pound(Val self, Val p_906) { if ((J.T(J.Get(self, N.open, ref S[5948])) && (Lib.Hypot((J.Xn(p_906, ref S[5955]) - J.Xn(J.Get(self, N.pos, ref S[5956]), ref S[5957])), (J.Zn(p_906, ref S[5958]) - J.Zn(J.Get(self, N.pos, ref S[5959]), ref S[5960]))) < 5.2d))) { _ = J.M(self, N.hurt, ref S[5961], 2d, J.M(p_906, N.clone, ref S[5962]));
}
return default(Val);
}
public static Val Millwheel_61_solidHit(Val self, Val pos_907) { return (J.T(out Val t325, J.Get(self, N.awake, ref S[5963])) ? (Val)((J.N(J.M(pos_907, N.distanceTo, ref S[5966], J.M(self, N.hitSphere, ref S[5967]))) < 3.2d)) : t325);
}
public static Val Millwheel_61_targets(Val self, Val consider_908, Val wantFire_909) { if (!J.T(J.Get(self, N.awake, ref S[5968]))) { return default(Val);
}
Val k_910 = J.Get(J.Get(J.Get(self, N.G, ref S[5969]), N.spells, ref S[5970]), N.kind, ref S[5971]);
Val pl_911 = J.Get(J.Get(J.Get(self, N.G, ref S[5972]), N.player, ref S[5973]), N.pos, ref S[5974]);
if (((J.T(wantFire_909) || J.Eq(k_910, (Val)("ember"))) && J.T(J.Get(self, N.open, ref S[5975])))) { _ = J.C(consider_908, J.M(J.M(self, N.hitSphere, ref S[5976]), N.clone, ref S[5977]), 0.5d);
}
if (J.Eq(k_910, (Val)("terra"))) { { Arr t326 = J.It(J.Get(self, N.chans, ref S[5978])); for (int it326 = 0; it326 < t326.n; it326++) { Val c_912 = t326.a[it326];
{ double dd_913 = Lib.Hypot((J.Xn(J.Get(c_912, N.dam, ref S[5979]), ref S[5980]) - J.Xn(pl_911, ref S[5981])), (J.Zn(J.Get(c_912, N.dam, ref S[5982]), ref S[5983]) - J.Zn(pl_911, ref S[5984])));
if (((!J.T(J.M(self, N.dammed, ref S[5985], c_912)) && (dd_913 > 1.2d)) && (dd_913 < 8d))) { _ = J.C(consider_908, J.M(J.Get(c_912, N.dam, ref S[5986]), N.clone, ref S[5987]), 0.35d);
}
} } }
}
return default(Val);
}
public static Val Hauler_63_ctor(Val self, Val G_914) { _ = Guardian_35_ctor(self, G_914, "trun", "the Old Hauler", "trun", 9d, 3d);
_ = J.Set(self, N.heartKey, ref S[5988], "heart28");
_ = J.Set(self, N.intro, ref S[5989], "It runs its loop and will not stop");
_ = J.Set(self, N.hint, ref S[5990], "Its iron plate turns every blow, and nothing stops it head on. Raise a Terra pillar on its rails.");
_ = J.Set(self, N.home, ref S[5995], M_world.P_147((Val)("trun"), J.Xn(J.Get(M_world.TR_95, N.guard, ref S[5991]), ref S[5992]), J.Zn(J.Get(M_world.TR_95, N.guard, ref S[5993]), ref S[5994]), 0d));
_ = J.M(J.Get(self, N.pos, ref S[5996]), N.copy, ref S[5997], J.Get(self, N.home, ref S[5998]));
_ = J.Set(self, N.R, ref S[6000], (J.Gn(M_world.TR_95, N.loopR, ref S[5999]) * 1.6d));
_ = J.Set(self, N.a, ref S[6001], 0d);
_ = J.Set(self, N.spd, ref S[6002], 0d);
_ = J.Set(self, N.offT, ref S[6003], 0d);
_ = J.Set(self, N.shotT, ref S[6004], 2.5d);
_ = J.Set(self, N.ringT, ref S[6005], 5d);
_ = J.Set(self, N.tip, ref S[6006], 0d);
Val L_915(double c_923) => M_shaders.patchLit_16((Val)new Three.MeshLambertMaterial(J.O(L11, c_923, true)));
Val iron_916 = L_915(3816004d);
Val rust_917 = L_915(9062960d);
Val brass_918 = L_915(13148240d);
Val dark_919 = L_915(1973282d);
Val add_920(Val par_924, Val geo_925, Val mat_926, Val x_927, Val y_928, Val z_929) { Val m_930 = (Val)new Three.Mesh(geo_925, mat_926);
_ = J.M(J.Get(m_930, N.position, ref S[6007]), N.set, ref S[6008], x_927, y_928, z_929);
_ = J.Set(m_930, N.castShadow, ref S[6009], true);
_ = J.M(par_924, N.add, ref S[6010], m_930);
return m_930;
}
Val o_921 = J.Get(self, N.obj, ref S[6011]);
Val b_922 = J.Set(self, N.body, ref S[6012], (Val)new Three.Group());
_ = J.M(o_921, N.add, ref S[6013], b_922);
{ Val q_931 = J.M(M_beasts.BEASTS_24, N.hauler, ref S[6014], b_922);
_ = J.Set(self, N.chim, ref S[6016], J.Get(q_931, N.chim, ref S[6015]));
_ = J.Set(self, N.wheels, ref S[6018], J.Get(q_931, N.wheels, ref S[6017]));
_ = J.Set(self, N.eyes, ref S[6020], J.Get(q_931, N.eyes, ref S[6019]));
}
_ = J.Set(self, N.fire, ref S[6021], M_fx.glowSprite_24((Val)(16747056d), 3d, 0.9d));
_ = J.M(J.Get(J.Get(self, N.fire, ref S[6022]), N.position, ref S[6023]), N.set, ref S[6024], 0d, 1.6d, (-2.7d));
_ = J.M(b_922, N.add, ref S[6025], J.Get(self, N.fire, ref S[6026]));
{ Val g_932 = lvl_34((Val)new Three.Group(), (Val)("trun"));
_ = J.M(J.Get(G_914, N.scene, ref S[6027]), N.add, ref S[6028], g_932);
double n_933 = 44d;
Val sg_934 = (Val)new Three.BoxGeometry(2d, 0.16d, 0.5d);
Val rg_935 = (Val)new Three.BoxGeometry(0.13d, 0.14d, 1d);
{ double k_936 = 0d;
for (; (k_936 < n_933); k_936++) { { double a_937 = (((k_936 / n_933) * Math.PI) * 2d);
double x_938 = (J.Xn(J.Get(self, N.home, ref S[6029]), ref S[6030]) + (Lib.Cos(a_937) * J.N(J.Get(self, N.R, ref S[6031]))));
double z_939 = (J.Zn(J.Get(self, N.home, ref S[6032]), ref S[6033]) + (Lib.Sin(a_937) * J.N(J.Get(self, N.R, ref S[6034]))));
double y_940 = (M_world.groundAt_144(x_938, z_939, (J.Yn(J.Get(self, N.home, ref S[6035]), ref S[6036]) + 4d)) + 0.23d);
Val sl_941 = (Val)new Three.Mesh(sg_934, L_915(6965810d));
_ = J.M(J.Get(sl_941, N.position, ref S[6037]), N.set, ref S[6038], x_938, y_940, z_939);
_ = J.Set(J.Get(sl_941, N.rotation, ref S[6040]), N.y, ref S[6041], (-a_937));
_ = J.M(g_932, N.add, ref S[6042], sl_941);
{ Arr t328 = (kept144 ??= J.It(J.A((-0.62d), 0.62d))); for (int it328 = 0; it328 < t328.n; it328++) { Val e_942 = t328.a[it328];
{ Val rr_943 = J.Add(J.Get(self, N.R, ref S[6043]), e_942);
double len_944 = ((((J.N(rr_943) * Math.PI) * 2d) / n_933) + 0.05d);
Val r_945 = (Val)new Three.Mesh(rg_935, L_915(10132132d));
_ = J.M(J.Get(r_945, N.position, ref S[6044]), N.set, ref S[6045], (J.Xn(J.Get(self, N.home, ref S[6046]), ref S[6047]) + (Lib.Cos((a_937 + (Math.PI / n_933))) * J.N(rr_943))), (y_940 + 0.19d), (J.Zn(J.Get(self, N.home, ref S[6048]), ref S[6049]) + (Lib.Sin((a_937 + (Math.PI / n_933))) * J.N(rr_943))));
_ = J.Set(J.Get(r_945, N.rotation, ref S[6051]), N.y, ref S[6052], (-(a_937 + (Math.PI / n_933))));
_ = J.Set(J.Get(r_945, N.scale, ref S[6054]), N.z, ref S[6055], len_944);
_ = J.M(g_932, N.add, ref S[6056], r_945);
} } }
} } }
}
_ = J.M(self, N.sleepPose, ref S[6057]);
return default(Val);
}
public static Val Hauler_63_get_off(Val self) { return (J.T(out Val t331, J.Get(self, N.awake, ref S[6058])) ? (Val)((J.Gn(self, N.offT, ref S[6060]) > 0d)) : t331);
}
public static Val Hauler_63_at(Val self, Val a_946, Val out_947) { double x_948 = (J.Xn(J.Get(self, N.home, ref S[6061]), ref S[6062]) + (Lib.Cos(J.N(a_946)) * J.N(J.Get(self, N.R, ref S[6063]))));
double z_949 = (J.Zn(J.Get(self, N.home, ref S[6064]), ref S[6065]) + (Lib.Sin(J.N(a_946)) * J.N(J.Get(self, N.R, ref S[6066]))));
return J.M(out_947, N.set, ref S[6067], x_948, M_world.groundAt_144(x_948, z_949, (J.Yn(J.Get(self, N.home, ref S[6068]), ref S[6069]) + 4d)), z_949);
}
public static Val Hauler_63_sleepPose(Val self) { _ = J.Set(self, N.a, ref S[6070], (Math.PI * 0.5d));
_ = J.Set(self, N.spd, ref S[6071], 0d);
_ = J.Set(self, N.offT, ref S[6072], 0d);
_ = J.Set(self, N.tip, ref S[6073], 0d);
_ = J.M(self, N.at, ref S[6074], J.Get(self, N.a, ref S[6075]), J.Get(self, N.pos, ref S[6076]));
_ = J.M(self, N.pose, ref S[6077]);
_ = J.Set(J.Get(self, N.obj, ref S[6080]), N.visible, ref S[6081], !J.T(J.Get(self, N.dead, ref S[6079])));
return default(Val);
}
public static Val Hauler_63_pose(Val self) { Val o_950 = J.Get(self, N.obj, ref S[6082]);
_ = J.M(J.Get(o_950, N.position, ref S[6083]), N.copy, ref S[6084], J.Get(self, N.pos, ref S[6085]));
_ = J.M(J.Get(o_950, N.rotation, ref S[6086]), N.set, ref S[6087], 0d, 0d, 0d);
_ = J.Set(J.Get(o_950, N.rotation, ref S[6089]), N.order, ref S[6090], "YXZ");
_ = J.Set(J.Get(o_950, N.rotation, ref S[6093]), N.y, ref S[6094], (-J.N(J.Get(self, N.a, ref S[6092]))));
_ = J.Set(J.Get(J.Get(self, N.body, ref S[6098]), N.rotation, ref S[6099]), N.z, ref S[6100], (J.N(J.Get(self, N.tip, ref S[6097])) * 1.35d));
_ = J.Set(J.Get(J.Get(self, N.body, ref S[6104]), N.position, ref S[6105]), N.x, ref S[6106], (J.N(J.Get(self, N.tip, ref S[6103])) * 1.6d));
_ = J.Set(J.Get(J.Get(self, N.body, ref S[6110]), N.position, ref S[6111]), N.y, ref S[6112], ((-J.N(J.Get(self, N.tip, ref S[6109]))) * 0.2d));
return default(Val);
}
public static Val Hauler_63_hitSphere(Val self) { return J.M(v3b_31, N.set, ref S[6113], J.X(J.Get(self, N.pos, ref S[6114]), ref S[6115]), (J.Yn(J.Get(self, N.pos, ref S[6116]), ref S[6117]) + 2d), J.Z(J.Get(self, N.pos, ref S[6118]), ref S[6119]));
}
public static Val Hauler_63_close(Val self) { _ = J.M(self, N.rerail, ref S[6120]);
return default(Val);
}
public static Val Hauler_63_rerail(Val self) { Val G_951 = J.Get(self, N.G, ref S[6121]);
_ = J.Set(self, N.offT, ref S[6122], 0d);
_ = J.Set(self, N.took, ref S[6123], 0d);
_ = J.Set(self, N.spd, ref S[6124], 2d);
_ = J.M(self, N.ringOut, ref S[6125], J.M(J.Get(self, N.pos, ref S[6126]), N.clone, ref S[6127]), 16752704d, 9d);
_ = M_audio.sfx_20((Val)("thud"), default(Val));
_ = J.M(G_951, N.shake, ref S[6128], 0.6d);
_ = M_input.rumble_8(0.9d, 0.6d, 400d);
_ = J.M(J.Get(G_951, N.ui, ref S[6129]), N.hint, ref S[6130], "It heaves itself back onto the rails.", 3d);
return default(Val);
}
public static Val Hauler_63_derail(Val self, Val p_952) { Val G_953 = J.Get(self, N.G, ref S[6131]);
_ = J.Set(self, N.offT, ref S[6132], HAUL_OFF_62);
_ = J.Set(self, N.took, ref S[6133], 0d);
_ = J.Set(self, N.spd, ref S[6134], 0d);
_ = J.Set(p_952, N.life, ref S[6136], Lib.Min(J.Gn(p_952, N.life, ref S[6135]), 0.05d));
_ = M_audio.sfx_20((Val)("thud"), default(Val));
_ = M_audio.sfx_20((Val)("clang"), default(Val));
_ = J.M(G_953, N.shake, ref S[6137], 0.8d);
_ = M_input.rumble_8(1d, 0.8d, 500d);
_ = M_fx.burst_22(J.M(J.M(self, N.hitSphere, ref S[6138]), N.clone, ref S[6139]), J.O(L0, 60d, 14205088d, 9d, 1d, 0.6d));
_ = J.M(G_953, N.hintOnce, ref S[6140], "trun-guard-open", "Off the rails! Hit it now, or pound the ground beside it.", 5d);
return default(Val);
}
public static Val Hauler_63_update(Val self, Val dt_954) { if (J.T(J.Get(self, N.dead, ref S[6141]))) { _ = J.Set(J.Get(self, N.obj, ref S[6143]), N.visible, ref S[6144], false);
return default(Val);
}
if (!J.T(J.M(self, N.tick, ref S[6145], dt_954))) { _ = J.Set(self, N.tip, ref S[6148], J.Add(J.Get(self, N.tip, ref S[6146]), (Val)(((0d - J.N(J.Get(self, N.tip, ref S[6147]))) * Lib.Min(1d, (J.N(dt_954) * 4d))))));
_ = J.M(self, N.pose, ref S[6149]);
return default(Val);
}
Val G_955 = J.Get(self, N.G, ref S[6150]);
Val pl_956 = J.Get(G_955, N.player, ref S[6151]);
if ((J.Gn(self, N.offT, ref S[6153]) > 0d)) { _ = J.Set(self, N.offT, ref S[6155], (J.Gn(self, N.offT, ref S[6154]) - J.N(dt_954)));
_ = J.Set(self, N.tip, ref S[6158], J.Add(J.Get(self, N.tip, ref S[6156]), (Val)(((1d - J.N(J.Get(self, N.tip, ref S[6157]))) * Lib.Min(1d, (J.N(dt_954) * 6d))))));
if ((J.Gn(self, N.offT, ref S[6160]) <= 0d)) { _ = J.M(self, N.rerail, ref S[6161]);
}
} else { _ = J.Set(self, N.tip, ref S[6164], J.Add(J.Get(self, N.tip, ref S[6162]), (Val)(((0d - J.N(J.Get(self, N.tip, ref S[6163]))) * Lib.Min(1d, (J.N(dt_954) * 5d))))));
_ = J.Set(self, N.spd, ref S[6166], Lib.Min(11d, (J.Gn(self, N.spd, ref S[6165]) + (J.N(dt_954) * 2.2d))));
double da_957 = ((J.Gn(self, N.spd, ref S[6167]) * J.N(dt_954)) / J.N(J.Get(self, N.R, ref S[6168])));
_ = J.Set(self, N.a, ref S[6170], J.Add(J.Get(self, N.a, ref S[6169]), (Val)(da_957)));
_ = J.M(self, N.at, ref S[6171], J.Get(self, N.a, ref S[6172]), J.Get(self, N.pos, ref S[6173]));
{ Arr t339 = J.It(J.Get(self, N.wheels, ref S[6174])); for (int it339 = 0; it339 < t339.n; it339++) { Val w_960 = t339.a[it339];
{ _ = J.Set(J.Tmp(out Val t340, J.Get(w_960, N.rotation, ref S[6175])), N.x, ref S[6178], (J.Xn(t340, ref S[6176]) + ((J.Gn(self, N.spd, ref S[6177]) * J.N(dt_954)) / 0.7d)));
} } }
double fx_958 = (-Lib.Sin(J.N(J.Get(self, N.a, ref S[6179]))));
double fz_959 = Lib.Cos(J.N(J.Get(self, N.a, ref S[6180])));
{ Arr t341 = J.It((J.T(out Val t342, (J.NN(out Val t343, J.Get(G_955, N.spells, ref S[6181])) ? J.Get(t343, N.pillars, ref S[6182]) : default(Val))) ? t342 : J.A())); for (int it341 = 0; it341 < t341.n; it341++) { Val p_961 = t341.a[it341];
{ if (!(J.Gn(p_961, N.life, ref S[6184]) > 0d)) { continue;
}
double dx_962 = (J.Xn(p_961, ref S[6185]) - J.Xn(J.Get(self, N.pos, ref S[6186]), ref S[6187]));
double dz_963 = (J.Zn(p_961, ref S[6188]) - J.Zn(J.Get(self, N.pos, ref S[6189]), ref S[6190]));
double along_964 = ((dx_962 * fx_958) + (dz_963 * fz_959));
double rr_965 = Lib.Hypot((J.Xn(p_961, ref S[6191]) - J.Xn(J.Get(self, N.home, ref S[6192]), ref S[6193])), (J.Zn(p_961, ref S[6194]) - J.Zn(J.Get(self, N.home, ref S[6195]), ref S[6196])));
if (((((Math.Abs((rr_965 - J.N(J.Get(self, N.R, ref S[6199])))) < (J.Gn(p_961, N.r, ref S[6200]) + 0.7d)) && (along_964 > 0d)) && (along_964 < 3.4d)) && (Math.Abs(((dx_962 * fz_959) - (dz_963 * fx_958))) < (J.Gn(p_961, N.r, ref S[6202]) + 1.4d)))) { _ = J.M(self, N.derail, ref S[6203], p_961);
break;
}
} } }
if ((J.Set(self, N.shotT, ref S[6207], (J.Gn(self, N.shotT, ref S[6206]) - J.N(dt_954))) <= 0d)) { _ = J.Set(self, N.shotT, ref S[6208], 2.6d);
_ = J.M(self, N.shoot, ref S[6209], J.M(J.M(J.Get(self, N.pos, ref S[6210]), N.clone, ref S[6211]), N.setY, ref S[6212], (J.Yn(J.Get(self, N.pos, ref S[6213]), ref S[6214]) + 4.8d)), (Val)new Three.Vector3((J.Xn(J.Get(pl_956, N.pos, ref S[6215]), ref S[6216]) + (J.Xn(J.Get(pl_956, N.vel, ref S[6217]), ref S[6218]) * 0.5d)), (J.Yn(J.Get(pl_956, N.pos, ref S[6219]), ref S[6220]) + 0.6d), (J.Zn(J.Get(pl_956, N.pos, ref S[6221]), ref S[6222]) + (J.Zn(J.Get(pl_956, N.vel, ref S[6223]), ref S[6224]) * 0.5d))), 13d, 16742960d, 0.5d);
}
if ((J.Set(self, N.ringT, ref S[6228], (J.N(J.Get(self, N.ringT, ref S[6227])) - J.N(dt_954))) <= 0d)) { _ = J.Set(self, N.ringT, ref S[6229], 7d);
_ = J.M(self, N.ringOut, ref S[6230], J.M(J.Get(self, N.pos, ref S[6231]), N.clone, ref S[6232]), 16752704d, 8d);
}
if ((Lib.Random() < (J.N(dt_954) * 14d))) { _ = M_fx.spawn_19(J.M(J.M(v3_30, N.copy, ref S[6233], J.Get(self, N.pos, ref S[6234])), N.add, ref S[6235], J.M(v3b_31, N.set, ref S[6236], ((-Lib.Sin(J.N(J.Get(self, N.a, ref S[6237])))) * 1.6d), 5d, (Lib.Cos(J.N(J.Get(self, N.a, ref S[6238]))) * 1.6d))), J.O(L5, (Lib.Random() - 0.5d), (3d + (Lib.Random() * 2d)), (Lib.Random() - 0.5d)), J.O(L6, 6972512d, 1.2d, 0.9d));
}
_ = J.M(self, N.touch, ref S[6239], 2.6d, 4.4d);
}
_ = J.M(self, N.pose, ref S[6240]);
{ Arr t344 = J.It(J.Get(self, N.eyes, ref S[6241])); for (int it344 = 0; it344 < t344.n; it344++) { Val m_966 = t344.a[it344];
{ _ = J.M(J.Get(J.Get(m_966, N.material, ref S[6242]), N.color, ref S[6243]), N.setHex, ref S[6244], ((J.Gn(self, N.offT, ref S[6246]) > 0d) ? 16742992d : 16765562d));
} } }
return default(Val);
}
public static Val Hauler_63_fireAt(Val self, Val pos_967, Val r_968) { if ((!J.T(J.Get(self, N.awake, ref S[6247])) || (J.N(J.M(pos_967, N.distanceTo, ref S[6250], J.M(self, N.hitSphere, ref S[6251]))) > J.N(J.Add((Val)(3d), r_968))))) { return (Val)(false);
}
if ((J.Gn(self, N.offT, ref S[6253]) > 0d)) { _ = J.M(self, N.hurt, ref S[6254], 1d, J.M(pos_967, N.clone, ref S[6255]));
} else { _ = J.M(self, N.clang, ref S[6256], J.M(pos_967, N.clone, ref S[6257]));
}
return (Val)(true);
}
public static Val Hauler_63_waterAt(Val self, Val pos_969, Val r_970) { if ((!J.T(J.Get(self, N.awake, ref S[6258])) || (J.N(J.M(pos_969, N.distanceTo, ref S[6261], J.M(self, N.hitSphere, ref S[6262]))) > J.N(J.Add((Val)(3d), r_970))))) { return (Val)(false);
}
if ((J.Gn(self, N.offT, ref S[6264]) > 0d)) { _ = J.M(self, N.hurt, ref S[6265], 1d, J.M(pos_969, N.clone, ref S[6266]));
} else { _ = J.M(self, N.clang, ref S[6267], J.M(pos_969, N.clone, ref S[6268]));
}
return (Val)(true);
}
public static Val Hauler_63_pound(Val self, Val q_971) { if (((J.Gn(self, N.offT, ref S[6270]) > 0d) && (Lib.Hypot((J.Xn(q_971, ref S[6277]) - J.Xn(J.Get(self, N.pos, ref S[6278]), ref S[6279])), (J.Zn(q_971, ref S[6280]) - J.Zn(J.Get(self, N.pos, ref S[6281]), ref S[6282]))) < 5d))) { _ = J.M(self, N.hurt, ref S[6283], 2d, J.M(q_971, N.clone, ref S[6284]));
}
return default(Val);
}
public static Val Hauler_63_solidHit(Val self, Val pos_972) { return (J.T(out Val t345, J.Get(self, N.awake, ref S[6285])) ? (Val)((J.N(J.M(pos_972, N.distanceTo, ref S[6288], J.M(self, N.hitSphere, ref S[6289]))) < 2.6d)) : t345);
}
public static Val Hauler_63_railAhead(Val self) { Val pl_973 = J.Get(J.Get(J.Get(self, N.G, ref S[6290]), N.player, ref S[6291]), N.pos, ref S[6292]);
Val best_974 = Val.Null;
double bd_975 = 1000000000d;
{ double k_976 = 3d;
for (; (k_976 <= 26d); k_976++) { { Val q_977 = J.M(self, N.at, ref S[6293], J.Add(J.Get(self, N.a, ref S[6294]), (Val)((k_976 / J.N(J.Get(self, N.R, ref S[6295]))))), (Val)new Three.Vector3());
double d_978 = Lib.Hypot((J.Xn(q_977, ref S[6296]) - J.Xn(pl_973, ref S[6297])), (J.Zn(q_977, ref S[6298]) - J.Zn(pl_973, ref S[6299])));
if (((d_978 > 1.6d) && (d_978 < bd_975))) { _ = (bd_975 = d_978);
_ = (best_974 = q_977);
}
} } }
return ((bd_975 < 8d) ? best_974 : Val.Null);
}
public static Val Hauler_63_targets(Val self, Val consider_979, Val wantFire_980, Val wantWater_981) { if (!J.T(J.Get(self, N.awake, ref S[6300]))) { return default(Val);
}
Val k_982 = J.Get(J.Get(J.Get(self, N.G, ref S[6301]), N.spells, ref S[6302]), N.kind, ref S[6303]);
if (((((J.T(wantFire_980) || J.T(wantWater_981)) || J.Eq(k_982, (Val)("ember"))) || J.Eq(k_982, (Val)("tide"))) && (J.Gn(self, N.offT, ref S[6305]) > 0d))) { _ = J.C(consider_979, J.M(J.M(self, N.hitSphere, ref S[6306]), N.clone, ref S[6307]), 0.5d);
}
if ((J.Eq(k_982, (Val)("terra")) && (J.Gn(self, N.offT, ref S[6309]) <= 0d))) { Val q_983 = J.M(self, N.railAhead, ref S[6310]);
if (J.T(q_983)) { _ = J.C(consider_979, q_983, 0.6d);
}
}
return default(Val);
}
public static Val Ram_66_ctor(Val self, Val G_984) { _ = Guardian_35_ctor(self, G_984, "lode", "the Iron Ram", "lode", 9d, 3d);
_ = J.Set(self, N.heartKey, ref S[6311], "heart29");
_ = J.Set(self, N.intro, ref S[6312], "Iron horns, iron hide");
_ = J.Set(self, N.hint, ref S[6313], "Every blow rings off its iron. But it is iron: cool one of the stones round its field with Tide, and lure it near.");
_ = J.Set(self, N.home, ref S[6318], M_world.P_147((Val)("lode"), J.Xn(J.Get(M_world.LD_96, N.guard, ref S[6314]), ref S[6315]), J.Zn(J.Get(M_world.LD_96, N.guard, ref S[6316]), ref S[6317]), 0d));
_ = J.M(J.Get(self, N.pos, ref S[6319]), N.copy, ref S[6320], J.Get(self, N.home, ref S[6321]));
_ = J.Set(self, N.phase, ref S[6322], "stalk");
_ = J.Set(self, N.phT, ref S[6323], 2d);
_ = J.Set(self, N.dir, ref S[6324], (Val)new Three.Vector3(0d, 0d, 1d));
_ = J.Set(self, N.pin, ref S[6325], Val.Null);
_ = J.Set(self, N.pinT, ref S[6326], 0d);
_ = J.Set(self, N.yaw, ref S[6327], 0d);
Val b_985 = J.Set(self, N.body, ref S[6328], (Val)new Three.Group());
_ = J.M(J.Get(self, N.obj, ref S[6329]), N.add, ref S[6330], b_985);
{ Val q_986 = J.M(M_beasts.BEASTS_24, N.ram, ref S[6331], b_985, M_beasts.skin_7(J.O(L17, 4d)));
_ = J.Set(self, N.head, ref S[6333], J.Get(q_986, N.head, ref S[6332]));
_ = J.Set(self, N.legs, ref S[6335], J.Get(q_986, N.legs, ref S[6334]));
_ = J.Set(self, N.eyes, ref S[6337], J.Get(q_986, N.eyes, ref S[6336]));
}
_ = J.Set(self, N.glow, ref S[6338], M_fx.glowSprite_24((Val)(10143999d), 0.01d, 0.7d));
_ = J.Set(J.Get(J.Get(self, N.glow, ref S[6341]), N.position, ref S[6342]), N.y, ref S[6343], 2d);
_ = J.M(J.Get(self, N.obj, ref S[6344]), N.add, ref S[6345], J.Get(self, N.glow, ref S[6346]));
_ = J.M(self, N.sleepPose, ref S[6347]);
return default(Val);
}
public static Val Ram_66_stones(Val self) { return (J.T(J.Get(J.Get(self, N.G, ref S[6348]), N.lode, ref S[6349])) ? J.M(J.Get(J.Get(J.Get(self, N.G, ref S[6350]), N.lode, ref S[6351]), N.mags, ref S[6352]), N.filter, ref S[6353], J.F1((_318, m_987) => J.Get(m_987, N.ram, ref S[6354]))) : J.A());
}
public static Val Ram_66_sleepPose(Val self) { _ = J.M(J.Get(self, N.pos, ref S[6355]), N.copy, ref S[6356], J.Get(self, N.home, ref S[6357]));
_ = J.Set(J.Get(self, N.pos, ref S[6365]), N.y, ref S[6366], M_world.groundAt_144(J.Xn(J.Get(self, N.pos, ref S[6359]), ref S[6360]), J.Zn(J.Get(self, N.pos, ref S[6361]), ref S[6362]), (J.Yn(J.Get(self, N.pos, ref S[6363]), ref S[6364]) + 4d)));
_ = J.Set(self, N.phase, ref S[6367], "stalk");
_ = J.Set(self, N.phT, ref S[6368], 2d);
_ = J.Set(self, N.pin, ref S[6369], Val.Null);
_ = J.Set(self, N.pinT, ref S[6370], 0d);
_ = J.M(J.Get(J.Get(self, N.obj, ref S[6371]), N.position, ref S[6372]), N.copy, ref S[6373], J.Get(self, N.pos, ref S[6374]));
_ = J.M(J.Get(J.Get(self, N.obj, ref S[6375]), N.rotation, ref S[6376]), N.set, ref S[6377], 0d, Math.PI, 0d);
_ = J.M(J.Get(J.Get(self, N.body, ref S[6378]), N.rotation, ref S[6379]), N.set, ref S[6380], 0d, 0d, 0d);
_ = J.Set(J.Get(self, N.obj, ref S[6383]), N.visible, ref S[6384], !J.T(J.Get(self, N.dead, ref S[6382])));
return default(Val);
}
public static Val Ram_66_reset(Val self) { _ = Guardian_35_reset(self);
{ Arr t349 = J.It(J.M(self, N.stones, ref S[6385])); for (int it349 = 0; it349 < t349.n; it349++) { Val m_988 = t349.a[it349];
{ _ = J.Set(m_988, N.hot, ref S[6386], true);
_ = J.M(J.Get(J.Get(self, N.G, ref S[6387]), N.lode, ref S[6388]), N.look, ref S[6389], m_988);
} } }
return default(Val);
}
public static Val Ram_66_get_open(Val self) { return (Val)(J.Eq(J.Get(self, N.phase, ref S[6390]), (Val)("pinned")));
}
public static Val Ram_66_hitSphere(Val self) { return J.M(v3b_31, N.set, ref S[6391], J.X(J.Get(self, N.pos, ref S[6392]), ref S[6393]), (J.Yn(J.Get(self, N.pos, ref S[6394]), ref S[6395]) + 2d), J.Z(J.Get(self, N.pos, ref S[6396]), ref S[6397]));
}
public static Val Ram_66_close(Val self) { _ = J.Set(self, N.pinT, ref S[6399], Lib.Min(J.Gn(self, N.pinT, ref S[6398]), 0.4d));
return default(Val);
}
public static Val Ram_66_puller(Val self) { Val Lo_989 = J.Get(J.Get(self, N.G, ref S[6400]), N.lode, ref S[6401]);
if (!J.T(Lo_989)) { return Val.Null;
}
Val best_990 = Val.Null;
double bd_991 = RAM_PULL_64;
{ Arr t350 = J.It(J.M(Lo_989, N.actives, ref S[6402])); for (int it350 = 0; it350 < t350.n; it350++) { Val m_992 = t350.a[it350];
{ if ((J.T(J.Get(m_992, N.dock, ref S[6403])) && !J.T(J.Get(m_992, N.ram, ref S[6404])))) { continue;
}
double d_993 = Lib.Hypot((J.Xn(J.Get(m_992, N.pos, ref S[6405]), ref S[6406]) - J.Xn(J.Get(self, N.pos, ref S[6407]), ref S[6408])), (J.Zn(J.Get(m_992, N.pos, ref S[6409]), ref S[6410]) - J.Zn(J.Get(self, N.pos, ref S[6411]), ref S[6412])));
if ((d_993 < bd_991)) { _ = (bd_991 = d_993);
_ = (best_990 = m_992);
}
} } }
return best_990;
}
public static Val Ram_66_tearFree(Val self) { Val G_994 = J.Get(self, N.G, ref S[6413]);
Val m_995 = J.Get(self, N.pin, ref S[6414]);
_ = J.Set(self, N.pin, ref S[6415], Val.Null);
_ = J.Set(self, N.phase, ref S[6416], "stalk");
_ = J.Set(self, N.phT, ref S[6417], 1.4d);
_ = J.Set(self, N.took, ref S[6418], 0d);
if (J.T((J.NN(out Val t351, m_995) ? J.Get(t351, N.pillar, ref S[6419]) : default(Val)))) { _ = J.Set(J.Get(m_995, N.pillar, ref S[6423]), N.life, ref S[6424], Lib.Min(J.Gn(J.Get(m_995, N.pillar, ref S[6421]), N.life, ref S[6422]), 0.05d));
} else if (J.T(m_995)) { _ = J.M(J.Get(G_994, N.lode, ref S[6425]), N.heat, ref S[6426], m_995);
}

_ = J.M(self, N.ringOut, ref S[6427], J.M(J.Get(self, N.pos, ref S[6428]), N.clone, ref S[6429]), 10143999d, 9d);
_ = M_audio.sfx_20((Val)("thud"), default(Val));
_ = J.M(G_994, N.shake, ref S[6430], 0.6d);
_ = M_input.rumble_8(0.9d, 0.6d, 400d);
_ = J.M(J.Get(G_994, N.ui, ref S[6431]), N.hint, ref S[6432], "It tears free, and the stone glows hot from the struggle.", 4d);
return default(Val);
}
public static Val Ram_66_update(Val self, Val dt_996) { Val p_999 = default(Val);
if (J.T(J.Get(self, N.dead, ref S[6433]))) { _ = J.Set(J.Get(self, N.obj, ref S[6435]), N.visible, ref S[6436], false);
return default(Val);
}
if (!J.T(J.M(self, N.tick, ref S[6437], dt_996))) { _ = J.M(J.Get(J.Get(self, N.obj, ref S[6438]), N.position, ref S[6439]), N.copy, ref S[6440], J.Get(self, N.pos, ref S[6441]));
return default(Val);
}
Val G_997 = J.Get(self, N.G, ref S[6442]);
Val pl_998 = J.Get(G_997, N.player, ref S[6443]);
p_999 = J.Get(self, N.pos, ref S[6444]);
Val toP_1000 = J.M(v3_30, N.set, ref S[6445], (J.Xn(J.Get(pl_998, N.pos, ref S[6446]), ref S[6447]) - J.Xn(p_999, ref S[6448])), 0d, (J.Zn(J.Get(pl_998, N.pos, ref S[6449]), ref S[6450]) - J.Zn(p_999, ref S[6451])));
double dP_1001 = (J.T(out double t354, J.N(J.M(toP_1000, N.length, ref S[6452]))) ? t354 : 1d);
bool move_1002(double vx_1004, double vz_1005) { double nx_1006 = (J.Xn(p_999, ref S[6453]) + (vx_1004 * J.N(dt_996)));
double nz_1007 = (J.Zn(p_999, ref S[6454]) + (vz_1005 * J.N(dt_996)));
double gy_1008 = M_world.groundAt_144(nx_1006, nz_1007, (J.Yn(p_999, ref S[6455]) + 2d));
if ((((gy_1008 == (-double.PositiveInfinity)) || (gy_1008 < (J.Yn(p_999, ref S[6457]) - 2.5d))) || (Lib.Hypot((nx_1006 - J.Xn(J.Get(self, N.home, ref S[6462]), ref S[6463])), (nz_1007 - J.Zn(J.Get(self, N.home, ref S[6464]), ref S[6465]))) > 20d))) { return false;
}
_ = J.Set(p_999, N.x, ref S[6466], nx_1006);
_ = J.Set(p_999, N.z, ref S[6467], nz_1007);
_ = J.Set(p_999, N.y, ref S[6468], gy_1008);
return true;
}
Val face_1003(double x_1009, double z_1010, double k_1011) { double want_1012 = Lib.Atan2(x_1009, z_1010);
double d_1013 = (want_1012 - J.Gn(self, N.yaw, ref S[6469]));
_ = (d_1013 = Lib.Atan2(Lib.Sin(d_1013), Lib.Cos(d_1013)));
_ = J.Set(self, N.yaw, ref S[6471], (J.Gn(self, N.yaw, ref S[6470]) + Lib.Max(((-k_1011) * J.N(dt_996)), Lib.Min((k_1011 * J.N(dt_996)), d_1013))));
return default(Val);
}
if (!J.Eq(J.Get(self, N.phase, ref S[6472]), (Val)("pinned"))) { Val m_1014 = J.M(self, N.puller, ref S[6473]);
if (J.T(m_1014)) { double dx_1015 = (J.Xn(J.Get(m_1014, N.pos, ref S[6474]), ref S[6475]) - J.Xn(p_999, ref S[6476]));
double dz_1016 = (J.Zn(J.Get(m_1014, N.pos, ref S[6477]), ref S[6478]) - J.Zn(p_999, ref S[6479]));
double d_1017 = Lib.Hypot(dx_1015, dz_1016);
double rr_1018 = (J.Gn(m_1014, N.r, ref S[6480]) + 1.9d);
if ((d_1017 > rr_1018)) { _ = move_1002(((dx_1015 / d_1017) * 12d), ((dz_1016 / d_1017) * 12d));
_ = face_1003((-dx_1015), (-dz_1016), 8d);
if ((Lib.Random() < (J.N(dt_996) * 30d))) { _ = M_fx.spawn_19(J.M(J.M(J.M(v3b_31, N.copy, ref S[6481], p_999), N.lerp, ref S[6482], J.Get(m_1014, N.pos, ref S[6483]), Lib.Random()), N.setY, ref S[6484], (J.Yn(p_999, ref S[6485]) + 1.5d)), J.O(L5, 0d, 0.6d, 0d), J.O(L6, 10143999d, 0.35d, 0.4d));
}
} else { _ = J.Set(self, N.phase, ref S[6486], "pinned");
_ = J.Set(self, N.pin, ref S[6487], m_1014);
_ = J.Set(self, N.pinT, ref S[6488], PIN_T_65);
_ = J.Set(self, N.took, ref S[6489], 0d);
_ = M_audio.sfx_20((Val)("clang"), default(Val));
_ = M_audio.sfx_20((Val)("thud"), default(Val));
_ = J.M(G_997, N.shake, ref S[6490], 0.5d);
_ = M_input.rumble_8(0.8d, 0.6d, 300d);
_ = M_fx.burst_22(J.M(J.M(self, N.hitSphere, ref S[6491]), N.clone, ref S[6492]), J.O(L0, 50d, 10143999d, 8d, 0.8d, 0.5d));
_ = J.M(J.Get(G_997, N.ui, ref S[6493]), N.banner, ref S[6494], "the stone has it", "Held fast!", "Strike while it struggles");
_ = J.M(G_997, N.hintOnce, ref S[6495], "lode-guard-open", "Held! Hit it now, or pound the ground beside it.", 5d);
}
_ = J.M(J.Get(self, N.legs, ref S[6496]), N.forEach, ref S[6497], J.F2((_329, g_1019, i_1020) => (Val)(J.Set(J.Get(g_1019, N.rotation, ref S[6500]), N.x, ref S[6501], (Lib.Sin(J.N(J.Add((Val)((J.N(J.Get(self, N.t, ref S[6499])) * 14d)), i_1020))) * 0.5d)))));
_ = J.M(self, N.pose, ref S[6502]);
return default(Val);
}
}
if (J.Eq(J.Get(self, N.phase, ref S[6503]), (Val)("pinned"))) { _ = J.Set(self, N.pinT, ref S[6505], (J.Gn(self, N.pinT, ref S[6504]) - J.N(dt_996)));
_ = J.Set(J.Get(J.Get(self, N.body, ref S[6509]), N.rotation, ref S[6510]), N.z, ref S[6511], (Lib.Sin((J.N(J.Get(self, N.t, ref S[6508])) * 22d)) * 0.06d));
_ = J.M(J.Get(self, N.legs, ref S[6512]), N.forEach, ref S[6513], J.F2((_330, g_1021, i_1022) => (Val)(J.Set(J.Get(g_1021, N.rotation, ref S[6516]), N.x, ref S[6517], (Lib.Sin(((J.N(J.Get(self, N.t, ref S[6515])) * 18d) + (J.N(i_1022) * 1.7d))) * 0.6d)))));
if ((J.Gn(self, N.pinT, ref S[6519]) <= 0d)) { _ = J.M(self, N.tearFree, ref S[6520]);
}
_ = J.M(self, N.pose, ref S[6521]);
return default(Val);
}
_ = J.Set(J.Get(J.Get(self, N.body, ref S[6524]), N.rotation, ref S[6525]), N.z, ref S[6526], 0d);
if (J.Eq(J.Get(self, N.phase, ref S[6527]), (Val)("stalk"))) { _ = face_1003(J.Xn(toP_1000, ref S[6528]), J.Zn(toP_1000, ref S[6529]), 3d);
if ((dP_1001 > 5d)) { _ = move_1002((Lib.Sin(J.Gn(self, N.yaw, ref S[6530])) * 3.2d), (Lib.Cos(J.Gn(self, N.yaw, ref S[6531])) * 3.2d));
}
_ = J.M(J.Get(self, N.legs, ref S[6532]), N.forEach, ref S[6533], J.F2((_331, g_1023, i_1024) => (Val)(J.Set(J.Get(g_1023, N.rotation, ref S[6536]), N.x, ref S[6537], (Lib.Sin(((J.N(J.Get(self, N.t, ref S[6535])) * 7d) + ((J.N(i_1024) % 2d) * Math.PI))) * 0.4d)))));
if ((J.Set(self, N.phT, ref S[6541], (J.Gn(self, N.phT, ref S[6540]) - J.N(dt_996))) <= 0d)) { _ = J.Set(self, N.phase, ref S[6542], "paw");
_ = J.Set(self, N.phT, ref S[6543], 0.9d);
_ = M_audio.sfx_20((Val)("dodge"), default(Val));
}
} else if (J.Eq(J.Get(self, N.phase, ref S[6544]), (Val)("paw"))) { _ = face_1003(J.Xn(toP_1000, ref S[6545]), J.Zn(toP_1000, ref S[6546]), 6d);
_ = J.Set(J.Get(J.At(J.Get(self, N.legs, ref S[6550]), 2d), N.rotation, ref S[6551]), N.x, ref S[6552], (Lib.Sin((J.N(J.Get(self, N.t, ref S[6549])) * 16d)) * 0.8d));
if ((Lib.Random() < (J.N(dt_996) * 20d))) { _ = M_fx.spawn_19(J.M(v3b_31, N.set, ref S[6553], (J.Xn(p_999, ref S[6554]) + (Lib.Sin(J.Gn(self, N.yaw, ref S[6555])) * 1.5d)), (J.Yn(p_999, ref S[6556]) + 0.2d), (J.Zn(p_999, ref S[6557]) + (Lib.Cos(J.Gn(self, N.yaw, ref S[6558])) * 1.5d))), J.O(L5, ((Lib.Random() - 0.5d) * 2d), 1.5d, ((Lib.Random() - 0.5d) * 2d)), J.O(L6, 10129536d, 0.6d, 0.6d));
}
if ((J.Set(self, N.phT, ref S[6562], (J.Gn(self, N.phT, ref S[6561]) - J.N(dt_996))) <= 0d)) { _ = J.Set(self, N.phase, ref S[6563], "charge");
_ = J.Set(self, N.phT, ref S[6564], 1.5d);
_ = J.M(J.Get(self, N.dir, ref S[6565]), N.set, ref S[6566], Lib.Sin(J.Gn(self, N.yaw, ref S[6567])), 0d, Lib.Cos(J.Gn(self, N.yaw, ref S[6568])));
_ = M_audio.sfx_20((Val)("thud"), default(Val));
_ = J.M(G_997, N.hintOnce, ref S[6569], "lode-guard-charge", "It charges! Jump aside, or lead it past a cool stone.", 6d);
}
} else if (J.Eq(J.Get(self, N.phase, ref S[6570]), (Val)("charge"))) { bool ok_1025 = move_1002((J.Xn(J.Get(self, N.dir, ref S[6571]), ref S[6572]) * 14d), (J.Zn(J.Get(self, N.dir, ref S[6573]), ref S[6574]) * 14d));
_ = J.M(J.Get(self, N.legs, ref S[6575]), N.forEach, ref S[6576], J.F2((_332, g_1026, i_1027) => (Val)(J.Set(J.Get(g_1026, N.rotation, ref S[6579]), N.x, ref S[6580], (Lib.Sin(((J.N(J.Get(self, N.t, ref S[6578])) * 20d) + ((J.N(i_1027) % 2d) * Math.PI))) * 0.7d)))));
if ((!ok_1025 || (J.Set(self, N.phT, ref S[6584], (J.Gn(self, N.phT, ref S[6583]) - J.N(dt_996))) <= 0d))) { _ = J.Set(self, N.phase, ref S[6585], "stalk");
_ = J.Set(self, N.phT, ref S[6586], 2.2d);
_ = J.M(self, N.ringOut, ref S[6587], J.M(p_999, N.clone, ref S[6588]), 13154464d, 8d);
}
}


_ = J.M(self, N.touch, ref S[6589], 2.2d, 3.2d);
_ = J.M(self, N.pose, ref S[6590]);
return default(Val);
}
public static Val Ram_66_pose(Val self) { Val o_1028 = J.Get(self, N.obj, ref S[6591]);
_ = J.M(J.Get(o_1028, N.position, ref S[6592]), N.copy, ref S[6593], J.Get(self, N.pos, ref S[6594]));
_ = J.M(J.Get(o_1028, N.rotation, ref S[6595]), N.set, ref S[6596], 0d, J.Get(self, N.yaw, ref S[6597]), 0d);
{ Arr t362 = J.It(J.Get(self, N.eyes, ref S[6598])); for (int it362 = 0; it362 < t362.n; it362++) { Val m_1029 = t362.a[it362];
{ _ = J.M(J.Get(J.Get(m_1029, N.material, ref S[6599]), N.color, ref S[6600]), N.setHex, ref S[6601], (J.Eq(J.Get(self, N.phase, ref S[6602]), (Val)("pinned")) ? 10143999d : 16756816d));
} } }
_ = J.M(J.Get(J.Get(self, N.glow, ref S[6603]), N.scale, ref S[6604]), N.setScalar, ref S[6605], (J.Eq(J.Get(self, N.phase, ref S[6606]), (Val)("pinned")) ? 5d : 0.01d));
return default(Val);
}
public static Val Ram_66_fireAt(Val self, Val pos_1030, Val r_1031) { if ((!J.T(J.Get(self, N.awake, ref S[6607])) || (J.N(J.M(pos_1030, N.distanceTo, ref S[6610], J.M(self, N.hitSphere, ref S[6611]))) > J.N(J.Add((Val)(2.6d), r_1031))))) { return (Val)(false);
}
if (J.T(J.Get(self, N.open, ref S[6612]))) { _ = J.M(self, N.hurt, ref S[6613], 1d, J.M(pos_1030, N.clone, ref S[6614]));
} else { _ = J.M(self, N.clang, ref S[6615], J.M(pos_1030, N.clone, ref S[6616]));
}
return (Val)(true);
}
public static Val Ram_66_waterAt(Val self, Val pos_1032, Val r_1033) { if ((!J.T(J.Get(self, N.awake, ref S[6617])) || (J.N(J.M(pos_1032, N.distanceTo, ref S[6620], J.M(self, N.hitSphere, ref S[6621]))) > J.N(J.Add((Val)(2.6d), r_1033))))) { return (Val)(false);
}
if (J.T(J.Get(self, N.open, ref S[6622]))) { _ = J.M(self, N.hurt, ref S[6623], 1d, J.M(pos_1032, N.clone, ref S[6624]));
} else { _ = J.M(self, N.clang, ref S[6625], J.M(pos_1032, N.clone, ref S[6626]));
}
return (Val)(true);
}
public static Val Ram_66_gust(Val self, Val pl_1034, Val f_1035) { if ((!J.T(J.Get(self, N.awake, ref S[6627])) || !J.T(J.Get(self, N.open, ref S[6628])))) { return default(Val);
}
double dx_1036 = (J.Xn(J.Get(self, N.pos, ref S[6629]), ref S[6630]) - J.Xn(J.Get(pl_1034, N.pos, ref S[6631]), ref S[6632]));
double dz_1037 = (J.Zn(J.Get(self, N.pos, ref S[6633]), ref S[6634]) - J.Zn(J.Get(pl_1034, N.pos, ref S[6635]), ref S[6636]));
double d_1038 = Lib.Hypot(dx_1036, dz_1037);
if (((d_1038 < 9d) && ((((dx_1036 * J.Xn(f_1035, ref S[6639])) + (dz_1037 * J.Zn(f_1035, ref S[6640]))) / (J.T(out double t364, d_1038) ? t364 : 1d)) > 0.4d))) { _ = J.M(self, N.hurt, ref S[6641], 1d, J.M(J.M(self, N.hitSphere, ref S[6642]), N.clone, ref S[6643]));
}
return default(Val);
}
public static Val Ram_66_pound(Val self, Val q_1039) { if ((J.T(J.Get(self, N.open, ref S[6644])) && (Lib.Hypot((J.Xn(q_1039, ref S[6651]) - J.Xn(J.Get(self, N.pos, ref S[6652]), ref S[6653])), (J.Zn(q_1039, ref S[6654]) - J.Zn(J.Get(self, N.pos, ref S[6655]), ref S[6656]))) < 5d))) { _ = J.M(self, N.hurt, ref S[6657], 2d, J.M(q_1039, N.clone, ref S[6658]));
}
return default(Val);
}
public static Val Ram_66_solidHit(Val self, Val pos_1040) { return (J.T(out Val t365, J.Get(self, N.awake, ref S[6659])) ? (Val)((J.N(J.M(pos_1040, N.distanceTo, ref S[6662], J.M(self, N.hitSphere, ref S[6663]))) < 2.2d)) : t365);
}
public static Val Ram_66_targets(Val self, Val consider_1041, Val wantFire_1042, Val wantWater_1043) { if (!J.T(J.Get(self, N.awake, ref S[6664]))) { return default(Val);
}
Val k_1044 = J.Get(J.Get(J.Get(self, N.G, ref S[6665]), N.spells, ref S[6666]), N.kind, ref S[6667]);
Val p_1045 = J.Get(J.Get(J.Get(self, N.G, ref S[6668]), N.player, ref S[6669]), N.pos, ref S[6670]);
if ((J.T(J.Get(self, N.open, ref S[6671])) && ((J.T(wantFire_1042) || J.Eq(k_1044, (Val)("ember"))) || J.Eq(k_1044, (Val)("gale"))))) { _ = J.C(consider_1041, J.M(J.M(self, N.hitSphere, ref S[6672]), N.clone, ref S[6673]), 0.5d);
}
if (((J.T(wantWater_1043) || J.Eq(k_1044, (Val)("tide"))) && !J.T(J.Get(self, N.open, ref S[6674])))) { { Arr t366 = J.It(J.M(self, N.stones, ref S[6675])); for (int it366 = 0; it366 < t366.n; it366++) { Val m_1046 = t366.a[it366];
{ if ((J.T(J.Get(m_1046, N.hot, ref S[6676])) && (Lib.Hypot((J.Xn(J.Get(m_1046, N.pos, ref S[6683]), ref S[6684]) - J.Xn(p_1045, ref S[6685])), (J.Zn(J.Get(m_1046, N.pos, ref S[6686]), ref S[6687]) - J.Zn(p_1045, ref S[6688]))) < 22d))) { _ = J.C(consider_1041, J.M(J.Get(J.Get(self, N.G, ref S[6689]), N.lode, ref S[6690]), N.aimPt, ref S[6691], m_1046), 0.45d);
}
} } }
}
return default(Val);
}
public static Val Daubgiant_68_ctor(Val self, Val G_1047) { _ = Guardian_35_ctor(self, G_1047, "slip", "the Daubgiant", "slip", 9d, 3d);
_ = J.Set(self, N.heartKey, ref S[6692], "heart30");
_ = J.Set(self, N.intro, ref S[6693], "Soft as river clay");
_ = J.Set(self, N.hint, ref S[6694], "Every blow sinks into soft clay. Bake it hard first: then it cracks.");
_ = J.Set(self, N.home, ref S[6699], M_world.P_147((Val)("slip"), J.Xn(J.Get(M_world.SD_98, N.guard, ref S[6695]), ref S[6696]), J.Zn(J.Get(M_world.SD_98, N.guard, ref S[6697]), ref S[6698]), 0d));
_ = J.Set(self, N.pool, ref S[6704], M_world.P_147((Val)("slip"), J.Xn(J.Get(M_world.SD_98, N.pool, ref S[6700]), ref S[6701]), J.Zn(J.Get(M_world.SD_98, N.pool, ref S[6702]), ref S[6703]), 0d));
_ = J.M(J.Get(self, N.pos, ref S[6705]), N.copy, ref S[6706], J.Get(self, N.home, ref S[6707]));
_ = J.Set(self, N.yaw, ref S[6708], 0d);
_ = J.Set(self, N.bakeT, ref S[6709], 0d);
_ = J.Set(self, N.shotT, ref S[6710], 2d);
_ = J.Set(self, N.stompT, ref S[6711], 5d);
_ = J.Set(self, N.mat, ref S[6712], M_beasts.skin_7(J.O(L28, 1d, 12893360d)));
Val add_1048(Val par_1050, Val geo_1051, Val mat_1052, Val x_1053, Val y_1054, Val z_1055) { Val m_1056 = (Val)new Three.Mesh(geo_1051, mat_1052);
_ = J.M(J.Get(m_1056, N.position, ref S[6713]), N.set, ref S[6714], x_1053, y_1054, z_1055);
_ = J.Set(m_1056, N.castShadow, ref S[6715], true);
_ = J.M(par_1050, N.add, ref S[6716], m_1056);
return m_1056;
}
Val b_1049 = J.Set(self, N.body, ref S[6717], (Val)new Three.Group());
_ = J.M(J.Get(self, N.obj, ref S[6718]), N.add, ref S[6719], b_1049);
{ Val q_1057 = J.M(M_beasts.BEASTS_24, N.daub, ref S[6720], b_1049, J.Get(self, N.mat, ref S[6721]));
_ = J.Set(self, N.arms, ref S[6723], J.Get(q_1057, N.arms, ref S[6722]));
_ = J.Set(self, N.legs, ref S[6725], J.Get(q_1057, N.legs, ref S[6724]));
_ = J.Set(self, N.eyes, ref S[6727], J.Get(q_1057, N.eyes, ref S[6726]));
}
{ Val pm_1058 = lvl_34((Val)new Three.Mesh((Val)new Three.CircleGeometry((J.Gn(J.Get(M_world.SD_98, N.pool, ref S[6728]), N.r, ref S[6729]) * 1.6d), 20d), (Val)new Three.MeshLambertMaterial(J.O(L2, 6974056d))), (Val)("slip"));
_ = J.Set(J.Get(pm_1058, N.rotation, ref S[6731]), N.x, ref S[6732], ((-Math.PI) / 2d));
_ = J.M(J.M(J.Get(pm_1058, N.position, ref S[6733]), N.copy, ref S[6734], J.Get(self, N.pool, ref S[6735])), N.setY, ref S[6736], (J.Yn(J.Get(self, N.pool, ref S[6737]), ref S[6738]) + 0.06d));
_ = J.M(J.Get(G_1047, N.scene, ref S[6739]), N.add, ref S[6740], pm_1058);
}
_ = J.Set(self, N.glow, ref S[6741], M_fx.glowSprite_24((Val)(16751184d), 0.01d, 0.7d));
_ = J.Set(J.Get(J.Get(self, N.glow, ref S[6744]), N.position, ref S[6745]), N.y, ref S[6746], 3d);
_ = J.M(J.Get(self, N.obj, ref S[6747]), N.add, ref S[6748], J.Get(self, N.glow, ref S[6749]));
_ = J.M(self, N.sleepPose, ref S[6750]);
return default(Val);
}
public static Val Daubgiant_68_sleepPose(Val self) { _ = J.M(J.Get(self, N.pos, ref S[6751]), N.copy, ref S[6752], J.Get(self, N.home, ref S[6753]));
_ = J.Set(J.Get(self, N.pos, ref S[6761]), N.y, ref S[6762], M_world.groundAt_144(J.Xn(J.Get(self, N.pos, ref S[6755]), ref S[6756]), J.Zn(J.Get(self, N.pos, ref S[6757]), ref S[6758]), (J.Yn(J.Get(self, N.pos, ref S[6759]), ref S[6760]) + 4d)));
_ = J.Set(self, N.bakeT, ref S[6763], 0d);
_ = J.M(self, N.look, ref S[6764]);
_ = J.M(J.Get(J.Get(self, N.obj, ref S[6765]), N.position, ref S[6766]), N.copy, ref S[6767], J.Get(self, N.pos, ref S[6768]));
_ = J.M(J.Get(J.Get(self, N.obj, ref S[6769]), N.rotation, ref S[6770]), N.set, ref S[6771], 0d, 0d, 0d);
_ = J.M(J.Get(J.Get(self, N.body, ref S[6772]), N.scale, ref S[6773]), N.set, ref S[6774], 1d, 0.92d, 1d);
_ = J.Set(J.Get(self, N.obj, ref S[6777]), N.visible, ref S[6778], !J.T(J.Get(self, N.dead, ref S[6776])));
return default(Val);
}
public static Val Daubgiant_68_get_open(Val self) { return (Val)((J.Gn(self, N.bakeT, ref S[6780]) > 0d));
}
public static Val Daubgiant_68_hitSphere(Val self) { return J.M(v3b_31, N.set, ref S[6781], J.X(J.Get(self, N.pos, ref S[6782]), ref S[6783]), (J.Yn(J.Get(self, N.pos, ref S[6784]), ref S[6785]) + 3d), J.Z(J.Get(self, N.pos, ref S[6786]), ref S[6787]));
}
public static Val Daubgiant_68_close(Val self) { _ = J.Set(self, N.bakeT, ref S[6789], Lib.Min(J.Gn(self, N.bakeT, ref S[6788]), 0.4d));
return default(Val);
}
public static Val Daubgiant_68_look(Val self) { _ = J.M(J.Get(J.Get(self, N.mat, ref S[6790]), N.color, ref S[6791]), N.setHex, ref S[6792], ((J.Gn(self, N.bakeT, ref S[6794]) > 0d) ? 14710856d : 12893360d));
return default(Val);
}
public static Val Daubgiant_68_bake(Val self) { Val G_1059 = J.Get(self, N.G, ref S[6795]);
_ = J.Set(self, N.bakeT, ref S[6796], BAKE_T_67);
_ = J.Set(self, N.took, ref S[6797], 0d);
_ = J.M(self, N.look, ref S[6798]);
_ = M_audio.sfx_20((Val)("brazier"), default(Val));
_ = M_fx.burst_22(J.M(J.M(self, N.hitSphere, ref S[6799]), N.clone, ref S[6800]), J.O(L1, 50d, 16751184d, 7d, 0.8d, 0.55d, 2d));
_ = J.M(J.Get(G_1059, N.ui, ref S[6801]), N.banner, ref S[6802], "baked hard", "Brittle!", "Crack it before it softens");
_ = J.M(G_1059, N.hintOnce, ref S[6803], "slip-guard-open", "Baked hard and brittle: hit it now, or pound the ground beside it. It will make for its pool.", 6d);
return default(Val);
}
public static Val Daubgiant_68_soften(Val self, Val quiet_1060) { _ = J.Set(self, N.bakeT, ref S[6804], 0d);
_ = J.M(self, N.look, ref S[6805]);
if (!J.T(quiet_1060)) { _ = M_audio.sfx_20((Val)("splash"), default(Val));
_ = M_fx.burst_22(J.M(J.M(self, N.hitSphere, ref S[6806]), N.clone, ref S[6807]), J.O(L0, 30d, 14215408d, 5d, 0.7d, 0.5d));
}
return default(Val);
}
public static Val Daubgiant_68_update(Val self, Val dt_1061) { Val p_1064 = default(Val);
if (J.T(J.Get(self, N.dead, ref S[6808]))) { _ = J.Set(J.Get(self, N.obj, ref S[6810]), N.visible, ref S[6811], false);
return default(Val);
}
if (!J.T(J.M(self, N.tick, ref S[6812], dt_1061))) { _ = J.M(J.Get(J.Get(self, N.obj, ref S[6813]), N.position, ref S[6814]), N.copy, ref S[6815], J.Get(self, N.pos, ref S[6816]));
return default(Val);
}
Val G_1062 = J.Get(self, N.G, ref S[6817]);
Val pl_1063 = J.Get(G_1062, N.player, ref S[6818]);
p_1064 = J.Get(self, N.pos, ref S[6819]);
Val toP_1065 = J.M(v3_30, N.set, ref S[6820], (J.Xn(J.Get(pl_1063, N.pos, ref S[6821]), ref S[6822]) - J.Xn(p_1064, ref S[6823])), 0d, (J.Zn(J.Get(pl_1063, N.pos, ref S[6824]), ref S[6825]) - J.Zn(p_1064, ref S[6826])));
double dP_1066 = (J.T(out double t372, J.N(J.M(toP_1065, N.length, ref S[6827]))) ? t372 : 1d);
bool move_1067(double vx_1070, double vz_1071) { double nx_1072 = (J.Xn(p_1064, ref S[6828]) + (vx_1070 * J.N(dt_1061)));
double nz_1073 = (J.Zn(p_1064, ref S[6829]) + (vz_1071 * J.N(dt_1061)));
double gy_1074 = M_world.groundAt_144(nx_1072, nz_1073, (J.Yn(p_1064, ref S[6830]) + 2d));
if ((((gy_1074 == (-double.PositiveInfinity)) || (gy_1074 < (J.Yn(p_1064, ref S[6832]) - 2.5d))) || (Lib.Hypot((nx_1072 - J.Xn(J.Get(self, N.home, ref S[6837]), ref S[6838])), (nz_1073 - J.Zn(J.Get(self, N.home, ref S[6839]), ref S[6840]))) > 22d))) { return false;
}
_ = J.Set(p_1064, N.x, ref S[6841], nx_1072);
_ = J.Set(p_1064, N.z, ref S[6842], nz_1073);
_ = J.Set(p_1064, N.y, ref S[6843], gy_1074);
return true;
}
Val face_1068(double x_1075, double z_1076, double k_1077) { double want_1078 = Lib.Atan2(x_1075, z_1076);
double d_1079 = (want_1078 - J.Gn(self, N.yaw, ref S[6844]));
_ = (d_1079 = Lib.Atan2(Lib.Sin(d_1079), Lib.Cos(d_1079)));
_ = J.Set(self, N.yaw, ref S[6846], (J.Gn(self, N.yaw, ref S[6845]) + Lib.Max(((-k_1077) * J.N(dt_1061)), Lib.Min((k_1077 * J.N(dt_1061)), d_1079))));
return default(Val);
}
Val walk_1069(double k_1080) { _ = J.M(J.Get(self, N.legs, ref S[6847]), N.forEach, ref S[6848], J.F2((_353, g_1081, i_1082) => (Val)(J.Set(J.Get(g_1081, N.rotation, ref S[6851]), N.x, ref S[6852], (Lib.Sin(((J.N(J.Get(self, N.t, ref S[6850])) * k_1080) + (J.N(i_1082) * Math.PI))) * 0.5d)))));
_ = J.M(J.Get(self, N.arms, ref S[6853]), N.forEach, ref S[6854], J.F2((_354, g_1083, i_1084) => (Val)(J.Set(J.Get(g_1083, N.rotation, ref S[6857]), N.x, ref S[6858], ((-Lib.Sin(((J.N(J.Get(self, N.t, ref S[6856])) * k_1080) + (J.N(i_1084) * Math.PI)))) * 0.4d)))));
return default(Val);
}
if (J.T(J.Get(self, N.open, ref S[6859]))) { _ = J.Set(self, N.bakeT, ref S[6861], (J.Gn(self, N.bakeT, ref S[6860]) - J.N(dt_1061)));
double tx_1085 = (J.Xn(J.Get(self, N.pool, ref S[6862]), ref S[6863]) - J.Xn(p_1064, ref S[6864]));
double tz_1086 = (J.Zn(J.Get(self, N.pool, ref S[6865]), ref S[6866]) - J.Zn(p_1064, ref S[6867]));
double d_1087 = Lib.Hypot(tx_1085, tz_1086);
_ = face_1068(tx_1085, tz_1086, 2d);
if ((d_1087 > 1.5d)) { _ = move_1067(((tx_1085 / d_1087) * 1.6d), ((tz_1086 / d_1087) * 1.6d));
}
_ = walk_1069(4d);
if ((Lib.Random() < (J.N(dt_1061) * 6d))) { _ = M_fx.spawn_19(J.M(v3b_31, N.set, ref S[6868], (J.Xn(p_1064, ref S[6869]) + ((Lib.Random() - 0.5d) * 2d)), ((J.Yn(p_1064, ref S[6870]) + 3d) + (Lib.Random() * 2d)), (J.Zn(p_1064, ref S[6871]) + ((Lib.Random() - 0.5d) * 2d))), J.O(L5, 0d, 1.2d, 0d), J.O(L6, 16751184d, 0.6d, 0.4d));
}
if (((d_1087 < 1.8d) && (J.Gn(self, N.bakeT, ref S[6873]) > 0.6d))) { _ = J.Set(self, N.bakeT, ref S[6874], 0.6d);
_ = J.M(G_1062, N.hintOnce, ref S[6875], "slip-guard-pool", "Back in its pool, the clay goes soft again.", 5d);
}
if ((J.Gn(self, N.bakeT, ref S[6877]) <= 0d)) { _ = J.M(self, N.soften, ref S[6878]);
_ = J.Set(self, N.shotT, ref S[6879], 1.5d);
}
} else { _ = face_1068(J.Xn(toP_1065, ref S[6880]), J.Zn(toP_1065, ref S[6881]), 2.5d);
if ((dP_1066 > 6d)) { _ = move_1067((Lib.Sin(J.Gn(self, N.yaw, ref S[6882])) * 2.6d), (Lib.Cos(J.Gn(self, N.yaw, ref S[6883])) * 2.6d));
}
_ = walk_1069(5d);
if ((J.Set(self, N.shotT, ref S[6887], (J.Gn(self, N.shotT, ref S[6886]) - J.N(dt_1061))) <= 0d)) { _ = J.Set(self, N.shotT, ref S[6888], 2.4d);
Val from_1088 = J.M(J.M(v3b_31, N.set, ref S[6889], J.X(p_1064, ref S[6890]), (J.Yn(p_1064, ref S[6891]) + 4.4d), J.Z(p_1064, ref S[6892])), N.clone, ref S[6893]);
_ = J.M(self, N.shoot, ref S[6894], from_1088, J.M(J.M(J.Get(pl_1063, N.pos, ref S[6895]), N.clone, ref S[6896]), N.setY, ref S[6897], (J.Yn(J.Get(pl_1063, N.pos, ref S[6898]), ref S[6899]) + 0.8d)), 13d, 9075304d, 0.25d);
_ = J.Set(J.Get(J.At(J.Get(self, N.arms, ref S[6902]), 1d), N.rotation, ref S[6903]), N.x, ref S[6904], (-2d));
}
if ((J.Set(self, N.stompT, ref S[6908], (J.Gn(self, N.stompT, ref S[6907]) - J.N(dt_1061))) <= 0d)) { _ = J.Set(self, N.stompT, ref S[6909], 6.5d);
_ = J.M(self, N.ringOut, ref S[6910], J.M(p_1064, N.clone, ref S[6911]), 11573886d, 8d);
_ = J.M(G_1062, N.shake, ref S[6912], 0.4d);
}
}
_ = J.M(self, N.touch, ref S[6913], 2d, 5d);
_ = J.M(self, N.pose, ref S[6914]);
return default(Val);
}
public static Val Daubgiant_68_pose(Val self) { Val o_1089 = J.Get(self, N.obj, ref S[6915]);
_ = J.M(J.Get(o_1089, N.position, ref S[6916]), N.copy, ref S[6917], J.Get(self, N.pos, ref S[6918]));
_ = J.M(J.Get(o_1089, N.rotation, ref S[6919]), N.set, ref S[6920], 0d, J.Get(self, N.yaw, ref S[6921]), 0d);
_ = J.M(J.Get(J.Get(self, N.glow, ref S[6922]), N.scale, ref S[6923]), N.setScalar, ref S[6924], (J.T(J.Get(self, N.open, ref S[6925])) ? 4d : 0.01d));
_ = J.Set(J.Get(J.Get(self, N.body, ref S[6930]), N.position, ref S[6931]), N.y, ref S[6932], (J.T(J.Get(self, N.open, ref S[6928])) ? 0d : (Lib.Sin((J.N(J.Get(self, N.t, ref S[6929])) * 3d)) * 0.06d)));
return default(Val);
}
public static Val Daubgiant_68_fireAt(Val self, Val pos_1090, Val r_1091) { if ((!J.T(J.Get(self, N.awake, ref S[6933])) || (J.N(J.M(pos_1090, N.distanceTo, ref S[6936], J.M(self, N.hitSphere, ref S[6937]))) > J.N(J.Add((Val)(2.8d), r_1091))))) { return (Val)(false);
}
if (J.T(J.Get(self, N.open, ref S[6938]))) { _ = J.M(self, N.hurt, ref S[6939], 1d, J.M(pos_1090, N.clone, ref S[6940]));
} else { _ = J.M(self, N.bake, ref S[6941]);
}
return (Val)(true);
}
public static Val Daubgiant_68_waterAt(Val self, Val pos_1092, Val r_1093) { if ((!J.T(J.Get(self, N.awake, ref S[6942])) || (J.N(J.M(pos_1092, N.distanceTo, ref S[6945], J.M(self, N.hitSphere, ref S[6946]))) > J.N(J.Add((Val)(2.8d), r_1093))))) { return (Val)(false);
}
if (J.T(J.Get(self, N.open, ref S[6947]))) { _ = J.M(self, N.soften, ref S[6948]);
_ = J.M(J.Get(self, N.G, ref S[6949]), N.hintOnce, ref S[6950], "slip-guard-wet", "Water softens it again. Not that!", 5d);
}
return (Val)(true);
}
public static Val Daubgiant_68_gust(Val self, Val pl_1094, Val f_1095) { if (!J.T(J.Get(self, N.awake, ref S[6951]))) { return default(Val);
}
double dx_1096 = (J.Xn(J.Get(self, N.pos, ref S[6952]), ref S[6953]) - J.Xn(J.Get(pl_1094, N.pos, ref S[6954]), ref S[6955]));
double dz_1097 = (J.Zn(J.Get(self, N.pos, ref S[6956]), ref S[6957]) - J.Zn(J.Get(pl_1094, N.pos, ref S[6958]), ref S[6959]));
double d_1098 = Lib.Hypot(dx_1096, dz_1097);
if (((d_1098 < 9d) && ((((dx_1096 * J.Xn(f_1095, ref S[6962])) + (dz_1097 * J.Zn(f_1095, ref S[6963]))) / (J.T(out double t378, d_1098) ? t378 : 1d)) > 0.4d))) { if (J.T(J.Get(self, N.open, ref S[6964]))) { _ = J.M(self, N.hurt, ref S[6965], 1d, J.M(J.M(self, N.hitSphere, ref S[6966]), N.clone, ref S[6967]));
} else { _ = J.M(self, N.clang, ref S[6968], J.M(J.M(self, N.hitSphere, ref S[6969]), N.clone, ref S[6970]));
}
}
return default(Val);
}
public static Val Daubgiant_68_pound(Val self, Val q_1099) { if ((J.T(J.Get(self, N.open, ref S[6971])) && (Lib.Hypot((J.Xn(q_1099, ref S[6978]) - J.Xn(J.Get(self, N.pos, ref S[6979]), ref S[6980])), (J.Zn(q_1099, ref S[6981]) - J.Zn(J.Get(self, N.pos, ref S[6982]), ref S[6983]))) < 5.5d))) { _ = J.M(self, N.hurt, ref S[6984], 2d, J.M(q_1099, N.clone, ref S[6985]));
}
return default(Val);
}
public static Val Daubgiant_68_solidHit(Val self, Val pos_1100) { return (J.T(out Val t379, J.Get(self, N.awake, ref S[6986])) ? (Val)((J.N(J.M(pos_1100, N.distanceTo, ref S[6989], J.M(self, N.hitSphere, ref S[6990]))) < 2.4d)) : t379);
}
public static Val Daubgiant_68_targets(Val self, Val consider_1101, Val wantFire_1102, Val wantWater_1103) { if (!J.T(J.Get(self, N.awake, ref S[6991]))) { return default(Val);
}
Val k_1104 = J.Get(J.Get(J.Get(self, N.G, ref S[6992]), N.spells, ref S[6993]), N.kind, ref S[6994]);
if (((J.T(wantFire_1102) || J.Eq(k_1104, (Val)("ember"))) || (J.T(J.Get(self, N.open, ref S[6995])) && J.Eq(k_1104, (Val)("gale"))))) { _ = J.C(consider_1101, J.M(J.M(self, N.hitSphere, ref S[6996]), N.clone, ref S[6997]), 0.5d);
}
return default(Val);
}
public static Val CanopyKing_74_ctor(Val self, Val G_1105) { _ = Guardian_35_ctor(self, G_1105, "sway", "the Canopy King", "sway", 9d, 3d);
_ = J.Set(self, N.heartKey, ref S[6998], "heart31");
_ = J.Set(self, N.intro, ref S[6999], "Lord of the high boughs");
_ = J.Set(self, N.hint, ref S[7000], "Up in the vines it is out of reach. Watch which vine it eyes, and burn that vine before it lands.");
_ = J.Set(self, N.home, ref S[7005], M_world.P_147((Val)("sway"), J.Xn(J.Get(M_world.SW_112, N.guard, ref S[7001]), ref S[7002]), J.Zn(J.Get(M_world.SW_112, N.guard, ref S[7003]), ref S[7004]), 0d));
_ = J.M(J.Get(self, N.pos, ref S[7006]), N.copy, ref S[7007], J.Get(self, N.home, ref S[7008]));
_ = J.Set(self, N.yaw, ref S[7009], 0d);
_ = J.Set(self, N.mode, ref S[7010], "sleep");
_ = J.Set(self, N.vine, ref S[7011], (-1d));
_ = J.Set(self, N.next, ref S[7012], (-1d));
_ = J.Set(self, N.modeT, ref S[7013], 0d);
_ = J.Set(self, N.shotT, ref S[7014], 2d);
_ = J.Set(self, N.vy, ref S[7015], 0d);
_ = J.Set(self, N.H, ref S[7016], (Val)new Three.Vector3());
_ = J.Set(self, N.Hs, ref S[7017], (Val)new Three.Vector3());
Val b_1106 = J.Set(self, N.body, ref S[7018], (Val)new Three.Group());
_ = J.M(J.Get(self, N.obj, ref S[7019]), N.add, ref S[7020], b_1106);
{ Val q_1107 = J.M(M_beasts.BEASTS_24, N.king, ref S[7021], b_1106, M_beasts.skin_7(default(Val)));
_ = J.Set(self, N.arms, ref S[7023], J.Get(q_1107, N.arms, ref S[7022]));
_ = J.Set(self, N.legs, ref S[7025], J.Get(q_1107, N.legs, ref S[7024]));
_ = J.Set(self, N.eyes, ref S[7027], J.Get(q_1107, N.eyes, ref S[7026]));
}
_ = J.Set(self, N.glow, ref S[7028], M_fx.glowSprite_24((Val)(11071626d), 0.01d, 0.7d));
_ = J.Set(J.Get(J.Get(self, N.glow, ref S[7031]), N.position, ref S[7032]), N.y, ref S[7033], 2.3d);
_ = J.M(J.Get(self, N.obj, ref S[7034]), N.add, ref S[7035], J.Get(self, N.glow, ref S[7036]));
_ = J.M(self, N.sleepPose, ref S[7037]);
return default(Val);
}
public static Val CanopyKing_74_vines(Val self) { return (J.T(out Val t381, (J.NN(out Val t382, J.Get(J.Get(self, N.G, ref S[7038]), N.sway, ref S[7039])) ? J.Get(t382, N.kingVines, ref S[7040]) : default(Val))) ? t381 : J.A());
}
public static Val CanopyKing_74_hold(Val self, Val i_1108, Val out_1109) { Val l_1110 = J.GetK(J.M(self, N.vines, ref S[7041]), i_1108);
if (!J.T(l_1110)) { return J.M(out_1109, N.copy, ref S[7042], J.Get(self, N.home, ref S[7043]));
}
Val u_1111 = J.M(J.M(v3_30, N.subVectors, ref S[7044], J.Get(l_1110, N.T, ref S[7045]), J.Get(l_1110, N.A, ref S[7046])), N.normalize, ref S[7047]);
return J.M(J.M(out_1109, N.copy, ref S[7048], J.Get(l_1110, N.A, ref S[7049])), N.addScaledVector, ref S[7050], u_1111, Lib.Min(HOLD_72, (J.Gn(l_1110, N.Lc, ref S[7051]) - 0.5d)));
}
public static Val CanopyKing_74_whole(Val self, Val l_1112) { return (Val)((J.N(J.Get(l_1112, N.L, ref S[7054])) >= (J.N(J.Get(l_1112, N.L0, ref S[7055])) - 0.5d)));
}
public static Val CanopyKing_74_unmark(Val self) { { Arr t383 = J.It(J.M(self, N.vines, ref S[7056])); for (int it383 = 0; it383 < t383.n; it383++) { Val l_1113 = t383.a[it383];
{ _ = J.Set(l_1113, N.mark, ref S[7057], false);
} } }
return default(Val);
}
public static Val CanopyKing_74_sleepPose(Val self) { _ = J.Set(self, N.mode, ref S[7058], "sleep");
_ = J.M(self, N.unmark, ref S[7059]);
_ = J.M(J.M(J.Get(self, N.pos, ref S[7060]), N.copy, ref S[7061], J.Get(self, N.home, ref S[7062])), N.add, ref S[7063], J.M(v3_30, N.set, ref S[7064], 0d, 0d, 4.2d));
_ = J.Set(J.Get(self, N.pos, ref S[7072]), N.y, ref S[7073], M_world.groundAt_144(J.Xn(J.Get(self, N.pos, ref S[7066]), ref S[7067]), J.Zn(J.Get(self, N.pos, ref S[7068]), ref S[7069]), (J.Yn(J.Get(self, N.pos, ref S[7070]), ref S[7071]) + 4d)));
_ = J.Set(self, N.yaw, ref S[7074], 0d);
_ = J.M(J.Get(J.Get(self, N.obj, ref S[7075]), N.position, ref S[7076]), N.copy, ref S[7077], J.Get(self, N.pos, ref S[7078]));
_ = J.M(J.Get(J.Get(self, N.obj, ref S[7079]), N.rotation, ref S[7080]), N.set, ref S[7081], 0d, 0d, 0d);
_ = J.Set(J.Get(J.Get(self, N.body, ref S[7084]), N.position, ref S[7085]), N.y, ref S[7086], (-0.6d));
_ = J.M(J.Get(self, N.arms, ref S[7087]), N.forEach, ref S[7088], J.F1((_368, a_1114) => J.M(J.Get(a_1114, N.rotation, ref S[7089]), N.set, ref S[7090], 0d, 0d, 0d)));
_ = J.Set(J.Get(self, N.obj, ref S[7093]), N.visible, ref S[7094], !J.T(J.Get(self, N.dead, ref S[7092])));
return default(Val);
}
public static Val CanopyKing_74_reset(Val self) { _ = Guardian_35_reset(self);
_ = J.Set(self, N.vine, ref S[7095], (-1d));
return default(Val);
}
public static Val CanopyKing_74_get_open(Val self) { return (Val)(J.Eq(J.Get(self, N.mode, ref S[7096]), (Val)("down")));
}
public static Val CanopyKing_74_hitSphere(Val self) { return (J.Eq(J.Get(self, N.mode, ref S[7097]), (Val)("down")) ? J.M(v3b_31, N.set, ref S[7098], J.X(J.Get(self, N.pos, ref S[7099]), ref S[7100]), (J.Yn(J.Get(self, N.pos, ref S[7101]), ref S[7102]) + 1.2d), J.Z(J.Get(self, N.pos, ref S[7103]), ref S[7104])) : J.M(v3b_31, N.set, ref S[7105], J.X(J.Get(self, N.pos, ref S[7106]), ref S[7107]), (J.Yn(J.Get(self, N.pos, ref S[7108]), ref S[7109]) + 2.6d), J.Z(J.Get(self, N.pos, ref S[7110]), ref S[7111])));
}
public static Val CanopyKing_74_close(Val self) { if (J.Eq(J.Get(self, N.mode, ref S[7112]), (Val)("down"))) { _ = J.Set(self, N.modeT, ref S[7114], Lib.Min(J.Gn(self, N.modeT, ref S[7113]), 0.4d));
}
return default(Val);
}
public static Val CanopyKing_74_wake(Val self) { _ = Guardian_35_wake(self);
_ = J.M(self, N.climb, ref S[7115]);
return default(Val);
}
public static Val CanopyKing_74_pick(Val self, Val toPlayer_1115) { Val q_1118 = default(Val);
Val best_1119 = default(Val);
double bd_1120 = default(double);
Val G_1116 = J.Get(self, N.G, ref S[7116]);
Val vs_1117 = J.M(self, N.vines, ref S[7117]);
q_1118 = (J.T(toPlayer_1115) ? J.Get(J.Get(G_1116, N.player, ref S[7118]), N.pos, ref S[7119]) : J.Get(self, N.pos, ref S[7120]));
best_1119 = (Val)((-1d));
bd_1120 = 1000000000d;
_ = J.M(vs_1117, N.forEach, ref S[7121], J.F2((_375, l_1121, i_1122) => { if ((J.Eq(i_1122, J.Get(self, N.vine, ref S[7122])) || !J.T(J.M(self, N.whole, ref S[7123], l_1121)))) { return default(Val);
}
double d_1123 = Lib.Hypot((J.Xn(J.Get(l_1121, N.T, ref S[7124]), ref S[7125]) - J.Xn(q_1118, ref S[7126])), (J.Zn(J.Get(l_1121, N.T, ref S[7127]), ref S[7128]) - J.Zn(q_1118, ref S[7129])));
if ((d_1123 < bd_1120)) { _ = (bd_1120 = d_1123);
_ = (best_1119 = i_1122);
}
return default(Val);
}));
return best_1119;
}
public static Val CanopyKing_74_climb(Val self) { Val j_1124 = J.M(self, N.pick, ref S[7130], false);
if ((J.N(j_1124) < 0d)) { _ = J.Set(self, N.mode, ref S[7131], "wait");
return default(Val);
}
_ = J.Set(self, N.vine, ref S[7132], (-1d));
_ = J.Set(self, N.next, ref S[7133], j_1124);
_ = J.Set(self, N.mode, ref S[7134], "leap");
_ = J.Set(self, N.modeT, ref S[7135], 0d);
_ = J.M(J.Get(self, N.Hs, ref S[7136]), N.set, ref S[7137], J.X(J.Get(self, N.pos, ref S[7138]), ref S[7139]), (J.Yn(J.Get(self, N.pos, ref S[7140]), ref S[7141]) + BELOW_73), J.Z(J.Get(self, N.pos, ref S[7142]), ref S[7143]));
_ = M_audio.sfx_20((Val)("jump"), default(Val));
return default(Val);
}
public static Val CanopyKing_74_update(Val self, Val dt_1125) { Val p_1128 = default(Val);
if (J.T(J.Get(self, N.dead, ref S[7144]))) { _ = J.Set(J.Get(self, N.obj, ref S[7146]), N.visible, ref S[7147], false);
return default(Val);
}
if (!J.T(J.M(self, N.tick, ref S[7148], dt_1125))) { _ = J.M(J.Get(J.Get(self, N.obj, ref S[7149]), N.position, ref S[7150]), N.copy, ref S[7151], J.Get(self, N.pos, ref S[7152]));
return default(Val);
}
Val G_1126 = J.Get(self, N.G, ref S[7153]);
Val pl_1127 = J.Get(G_1126, N.player, ref S[7154]);
p_1128 = J.Get(self, N.pos, ref S[7155]);
Val vs_1129 = J.M(self, N.vines, ref S[7156]);
_ = J.Set(self, N.modeT, ref S[7158], J.Add(J.Get(self, N.modeT, ref S[7157]), dt_1125));
Val face_1130(double x_1131, double z_1132, double k_1133) { double want_1134 = Lib.Atan2((x_1131 - J.Xn(p_1128, ref S[7159])), (z_1132 - J.Zn(p_1128, ref S[7160])));
double d_1135 = (want_1134 - J.Gn(self, N.yaw, ref S[7161]));
_ = (d_1135 = Lib.Atan2(Lib.Sin(d_1135), Lib.Cos(d_1135)));
_ = J.Set(self, N.yaw, ref S[7163], (J.Gn(self, N.yaw, ref S[7162]) + Lib.Max(((-k_1133) * J.N(dt_1125)), Lib.Min((k_1133 * J.N(dt_1125)), d_1135))));
return default(Val);
}
_ = J.Set(J.Get(J.Get(self, N.body, ref S[7166]), N.position, ref S[7167]), N.y, ref S[7168], 0d);
_ = J.Set(J.Get(J.Get(self, N.obj, ref S[7171]), N.rotation, ref S[7172]), N.x, ref S[7173], 0d);
if ((J.Eq(J.Get(self, N.mode, ref S[7174]), (Val)("hang")) || J.Eq(J.Get(self, N.mode, ref S[7175]), (Val)("eye")))) { Val l_1136 = J.GetK(vs_1129, J.Get(self, N.vine, ref S[7176]));
_ = J.M(self, N.hold, ref S[7177], J.Get(self, N.vine, ref S[7178]), J.Get(self, N.H, ref S[7179]));
_ = J.M(p_1128, N.set, ref S[7180], J.X(J.Get(self, N.H, ref S[7181]), ref S[7182]), (J.Yn(J.Get(self, N.H, ref S[7183]), ref S[7184]) - BELOW_73), J.Z(J.Get(self, N.H, ref S[7185]), ref S[7186]));
if (J.T(l_1136)) { double tx_1137 = (J.Xn(J.Get(pl_1127, N.pos, ref S[7187]), ref S[7188]) - J.Xn(J.Get(l_1136, N.T, ref S[7189]), ref S[7190]));
double tz_1138 = (J.Zn(J.Get(pl_1127, N.pos, ref S[7191]), ref S[7192]) - J.Zn(J.Get(l_1136, N.T, ref S[7193]), ref S[7194]));
double d_1139 = (J.T(out double t390, Lib.Hypot(tx_1137, tz_1138)) ? t390 : 1d);
_ = J.Set(J.Tmp(out Val t391, J.Get(l_1136, N.V, ref S[7195])), N.x, ref S[7198], (J.Xn(t391, ref S[7196]) + ((((Lib.Sin((J.N(J.Get(self, N.t, ref S[7197])) * 1.6d)) * tx_1137) / d_1139) * 6d) * J.N(dt_1125))));
_ = J.Set(J.Tmp(out Val t392, J.Get(l_1136, N.V, ref S[7199])), N.z, ref S[7202], (J.Zn(t392, ref S[7200]) + ((((Lib.Sin((J.N(J.Get(self, N.t, ref S[7201])) * 1.6d)) * tz_1138) / d_1139) * 6d) * J.N(dt_1125))));
}
_ = face_1130(J.Xn(J.Get(pl_1127, N.pos, ref S[7203]), ref S[7204]), J.Zn(J.Get(pl_1127, N.pos, ref S[7205]), ref S[7206]), 3d);
_ = J.Set(J.Get(J.At(J.Get(self, N.arms, ref S[7209]), 1d), N.rotation, ref S[7210]), N.x, ref S[7211], (-Math.PI));
_ = J.Set(J.Get(J.At(J.Get(self, N.arms, ref S[7215]), 0d), N.rotation, ref S[7216]), N.x, ref S[7217], (Lib.Sin((J.N(J.Get(self, N.t, ref S[7214])) * 3d)) * 0.3d));
_ = J.M(J.Get(self, N.legs, ref S[7218]), N.forEach, ref S[7219], J.F2((_379, g_1140, i_1141) => (Val)(J.Set(J.Get(g_1140, N.rotation, ref S[7222]), N.x, ref S[7223], (Lib.Sin(J.N(J.Add((Val)((J.N(J.Get(self, N.t, ref S[7221])) * 2d)), i_1141))) * 0.3d)))));
if ((J.Set(self, N.shotT, ref S[7227], (J.Gn(self, N.shotT, ref S[7226]) - J.N(dt_1125))) <= 0d)) { _ = J.Set(self, N.shotT, ref S[7228], 2.4d);
_ = J.M(self, N.shoot, ref S[7229], J.M(J.M(v3b_31, N.set, ref S[7230], J.X(p_1128, ref S[7231]), (J.Yn(p_1128, ref S[7232]) + 3d), J.Z(p_1128, ref S[7233])), N.clone, ref S[7234]), J.M(J.M(J.Get(pl_1127, N.pos, ref S[7235]), N.clone, ref S[7236]), N.setY, ref S[7237], (J.Yn(J.Get(pl_1127, N.pos, ref S[7238]), ref S[7239]) + 0.8d)), 14d, 9071162d, 0.25d);
_ = J.Set(J.Get(J.At(J.Get(self, N.arms, ref S[7242]), 0d), N.rotation, ref S[7243]), N.x, ref S[7244], (-2d));
}
if ((J.Eq(J.Get(self, N.mode, ref S[7245]), (Val)("hang")) && (J.Gn(self, N.modeT, ref S[7247]) > 3.2d))) { Val j_1142 = J.M(self, N.pick, ref S[7248], true);
if ((J.N(j_1142) >= 0d)) { _ = J.Set(self, N.next, ref S[7249], j_1142);
_ = J.Set(self, N.mode, ref S[7250], "eye");
_ = J.Set(self, N.modeT, ref S[7251], 0d);
_ = J.Set(J.GetK(vs_1129, j_1142), N.mark, ref S[7252], true);
_ = M_audio.sfx_20((Val)("thunder"), default(Val));
_ = J.M(G_1126, N.hintOnce, ref S[7253], "sway-guard-eye", "It eyes another vine, the one that flashes. Burn it before it lands!", 7d);
} else { _ = J.Set(self, N.modeT, ref S[7254], 0d);
}
}
if (J.Eq(J.Get(self, N.mode, ref S[7255]), (Val)("eye"))) { Val l2_1143 = J.GetK(vs_1129, J.Get(self, N.next, ref S[7256]));
if (J.T(l2_1143)) { _ = face_1130(J.Xn(J.Get(l2_1143, N.T, ref S[7257]), ref S[7258]), J.Zn(J.Get(l2_1143, N.T, ref S[7259]), ref S[7260]), 5d);
}
if ((J.Gn(self, N.modeT, ref S[7262]) > EYE_T_70)) { _ = J.Set(self, N.mode, ref S[7263], "leap");
_ = J.Set(self, N.modeT, ref S[7264], 0d);
_ = J.M(J.Get(self, N.Hs, ref S[7265]), N.copy, ref S[7266], J.Get(self, N.H, ref S[7267]));
_ = J.Set(self, N.vine, ref S[7268], (-1d));
_ = M_audio.sfx_20((Val)("jump"), default(Val));
}
}
} else if (J.Eq(J.Get(self, N.mode, ref S[7269]), (Val)("leap"))) { double s_1144 = Lib.Min(1d, (J.Gn(self, N.modeT, ref S[7270]) / LEAP_T_71));
Val l_1145 = J.GetK(vs_1129, J.Get(self, N.next, ref S[7271]));
_ = J.M(self, N.hold, ref S[7272], J.Get(self, N.next, ref S[7273]), J.Get(self, N.H, ref S[7274]));
Val at_1146 = J.M(v3_30, N.lerpVectors, ref S[7275], J.Get(self, N.Hs, ref S[7276]), J.Get(self, N.H, ref S[7277]), s_1144);
_ = J.Set(at_1146, N.y, ref S[7279], (J.Yn(at_1146, ref S[7278]) + (4d * Lib.Sin((Math.PI * s_1144)))));
_ = J.M(p_1128, N.set, ref S[7280], J.X(at_1146, ref S[7281]), (J.Yn(at_1146, ref S[7282]) - BELOW_73), J.Z(at_1146, ref S[7283]));
if (J.T(l_1145)) { _ = face_1130(J.Xn(J.Get(l_1145, N.T, ref S[7284]), ref S[7285]), J.Zn(J.Get(l_1145, N.T, ref S[7286]), ref S[7287]), 6d);
}
_ = J.M(J.Get(self, N.arms, ref S[7288]), N.forEach, ref S[7289], J.F1((_380, a_1147) => (Val)(J.Set(J.Get(a_1147, N.rotation, ref S[7291]), N.x, ref S[7292], (-2.6d)))));
_ = J.M(J.Get(self, N.legs, ref S[7293]), N.forEach, ref S[7294], J.F1((_381, g_1148) => (Val)(J.Set(J.Get(g_1148, N.rotation, ref S[7296]), N.x, ref S[7297], 0.6d))));
if ((s_1144 >= 1d)) { if (J.T(l_1145)) { _ = J.Set(l_1145, N.mark, ref S[7298], false);
}
if ((J.T(l_1145) && J.T(J.M(self, N.whole, ref S[7299], l_1145)))) { _ = J.Set(self, N.vine, ref S[7301], J.Get(self, N.next, ref S[7300]));
_ = J.Set(self, N.mode, ref S[7302], "hang");
_ = J.Set(self, N.modeT, ref S[7303], 0d);
_ = M_audio.sfx_20((Val)("dodge"), default(Val));
} else { _ = J.Set(self, N.mode, ref S[7304], "fall");
_ = J.Set(self, N.vy, ref S[7305], 0d);
_ = M_audio.sfx_20((Val)("hurt"), default(Val));
_ = M_fx.burst_22(J.M(J.Get(self, N.H, ref S[7306]), N.clone, ref S[7307]), J.O(L0, 30d, 16747066d, 5d, 0.6d, 0.45d));
_ = J.M(J.Get(G_1126, N.ui, ref S[7308]), N.banner, ref S[7309], "it grabbed a burning vine", "It falls!", "Hit it while it is down");
}
}
} else if (J.Eq(J.Get(self, N.mode, ref S[7310]), (Val)("fall"))) { _ = J.Set(self, N.vy, ref S[7312], (J.N(J.Get(self, N.vy, ref S[7311])) - (30d * J.N(dt_1125))));
_ = J.Set(p_1128, N.y, ref S[7315], (J.Yn(p_1128, ref S[7313]) + (J.N(J.Get(self, N.vy, ref S[7314])) * J.N(dt_1125))));
double gy_1149 = M_world.groundAt_144(J.Xn(p_1128, ref S[7316]), J.Zn(p_1128, ref S[7317]), (J.Yn(p_1128, ref S[7318]) + 3d));
_ = J.M(J.Get(self, N.arms, ref S[7319]), N.forEach, ref S[7320], J.F1((_382, a_1150) => (Val)(J.Set(J.Get(a_1150, N.rotation, ref S[7322]), N.x, ref S[7323], (-2d)))));
_ = J.Set(J.Get(J.Get(self, N.obj, ref S[7327]), N.rotation, ref S[7328]), N.x, ref S[7329], (-Lib.Min(1.4d, (J.Gn(self, N.modeT, ref S[7326]) * 3d))));
if ((J.Yn(p_1128, ref S[7331]) <= gy_1149)) { _ = J.Set(p_1128, N.y, ref S[7332], gy_1149);
_ = J.Set(self, N.mode, ref S[7333], "down");
_ = J.Set(self, N.modeT, ref S[7334], 0d);
_ = J.Set(self, N.took, ref S[7335], 0d);
_ = J.M(G_1126, N.shake, ref S[7336], 0.5d);
_ = M_audio.sfx_20((Val)("thud"), default(Val));
_ = M_input.rumble_8(0.6d, 0.5d, 200d);
_ = M_fx.burst_22(J.M(J.M(p_1128, N.clone, ref S[7337]), N.setY, ref S[7338], (J.Yn(p_1128, ref S[7339]) + 0.3d)), J.O(L29, 30d, 9075290d, 5d, 0.6d, 0.6d, true));
_ = J.M(G_1126, N.hintOnce, ref S[7340], "sway-guard-down", "On its back! Anything hurts it now; a ground pound beside it hurts twice.", 7d);
}
} else if (J.Eq(J.Get(self, N.mode, ref S[7341]), (Val)("down"))) { _ = J.Set(J.Get(J.Get(self, N.obj, ref S[7344]), N.rotation, ref S[7345]), N.x, ref S[7346], (-1.4d));
_ = J.M(J.Get(self, N.arms, ref S[7347]), N.forEach, ref S[7348], J.F2((_383, a_1151, i_1152) => (Val)(J.Set(J.Get(a_1151, N.rotation, ref S[7351]), N.x, ref S[7352], ((-1d) + (Lib.Sin(J.N(J.Add((Val)((J.N(J.Get(self, N.t, ref S[7350])) * 6d)), i_1152))) * 0.4d))))));
_ = J.M(self, N.touch, ref S[7353], 2.4d, 2.5d);
if ((J.Gn(self, N.modeT, ref S[7355]) > DOWN_T_69)) { _ = J.M(self, N.ringOut, ref S[7356], J.M(p_1128, N.clone, ref S[7357]), 10145914d, 9d);
_ = M_audio.sfx_20((Val)("thunder"), default(Val));
_ = J.M(self, N.climb, ref S[7358]);
}
} else if (J.Eq(J.Get(self, N.mode, ref S[7359]), (Val)("wait"))) { _ = J.M(self, N.touch, ref S[7360], 2.2d, 4.5d);
_ = face_1130(J.Xn(J.Get(pl_1127, N.pos, ref S[7361]), ref S[7362]), J.Zn(J.Get(pl_1127, N.pos, ref S[7363]), ref S[7364]), 2d);
if ((J.Gn(self, N.modeT, ref S[7366]) > 0.5d)) { _ = J.Set(self, N.modeT, ref S[7367], 0d);
_ = J.M(self, N.climb, ref S[7368]);
}
}




_ = J.M(self, N.pose, ref S[7369]);
return default(Val);
}
public static Val CanopyKing_74_pose(Val self) { Val o_1153 = J.Get(self, N.obj, ref S[7370]);
_ = J.M(J.Get(o_1153, N.position, ref S[7371]), N.copy, ref S[7372], J.Get(self, N.pos, ref S[7373]));
_ = J.Set(J.Get(o_1153, N.rotation, ref S[7376]), N.y, ref S[7377], J.Get(self, N.yaw, ref S[7375]));
_ = J.M(J.Get(J.Get(self, N.glow, ref S[7378]), N.scale, ref S[7379]), N.setScalar, ref S[7380], (J.T(J.Get(self, N.open, ref S[7381])) ? 4d : 0.01d));
return default(Val);
}
public static Val CanopyKing_74_fireAt(Val self, Val pos_1154, Val r_1155) { if (((!J.T(J.Get(self, N.awake, ref S[7382])) || J.Eq(J.Get(self, N.mode, ref S[7383]), (Val)("sleep"))) || (J.N(J.M(pos_1154, N.distanceTo, ref S[7386], J.M(self, N.hitSphere, ref S[7387]))) > J.N(J.Add((Val)(2.4d), r_1155))))) { return (Val)(false);
}
if (J.T(J.Get(self, N.open, ref S[7388]))) { _ = J.M(self, N.hurt, ref S[7389], 1d, J.M(pos_1154, N.clone, ref S[7390]));
} else { _ = J.M(self, N.clang, ref S[7391], J.M(pos_1154, N.clone, ref S[7392]));
}
return (Val)(true);
}
public static Val CanopyKing_74_waterAt(Val self, Val pos_1156, Val r_1157) { return (J.T(out Val t405, (J.T(out Val t406, J.Get(self, N.awake, ref S[7393])) ? J.Get(self, N.open, ref S[7394]) : t406)) ? (Val)((J.N(J.M(pos_1156, N.distanceTo, ref S[7397], J.M(self, N.hitSphere, ref S[7398]))) < J.N(J.Add((Val)(2.4d), r_1157)))) : t405);
}
public static Val CanopyKing_74_gust(Val self, Val pl_1158, Val f_1159) { if ((!J.T(J.Get(self, N.awake, ref S[7399])) || !J.T(J.Get(self, N.open, ref S[7400])))) { return default(Val);
}
double dx_1160 = (J.Xn(J.Get(self, N.pos, ref S[7401]), ref S[7402]) - J.Xn(J.Get(pl_1158, N.pos, ref S[7403]), ref S[7404]));
double dz_1161 = (J.Zn(J.Get(self, N.pos, ref S[7405]), ref S[7406]) - J.Zn(J.Get(pl_1158, N.pos, ref S[7407]), ref S[7408]));
double d_1162 = Lib.Hypot(dx_1160, dz_1161);
if (((d_1162 < 9d) && ((((dx_1160 * J.Xn(f_1159, ref S[7411])) + (dz_1161 * J.Zn(f_1159, ref S[7412]))) / (J.T(out double t408, d_1162) ? t408 : 1d)) > 0.4d))) { _ = J.M(self, N.hurt, ref S[7413], 1d, J.M(J.M(self, N.hitSphere, ref S[7414]), N.clone, ref S[7415]));
}
return default(Val);
}
public static Val CanopyKing_74_pound(Val self, Val q_1163) { if ((J.T(J.Get(self, N.open, ref S[7416])) && (Lib.Hypot((J.Xn(q_1163, ref S[7423]) - J.Xn(J.Get(self, N.pos, ref S[7424]), ref S[7425])), (J.Zn(q_1163, ref S[7426]) - J.Zn(J.Get(self, N.pos, ref S[7427]), ref S[7428]))) < 5.5d))) { _ = J.M(self, N.hurt, ref S[7429], 2d, J.M(q_1163, N.clone, ref S[7430]));
}
return default(Val);
}
public static Val CanopyKing_74_solidHit(Val self, Val pos_1164) { return (J.T(out Val t409, (J.T(out Val t410, J.Get(self, N.awake, ref S[7431])) ? J.Get(self, N.open, ref S[7432]) : t410)) ? (Val)((J.N(J.M(pos_1164, N.distanceTo, ref S[7435], J.M(self, N.hitSphere, ref S[7436]))) < 2.2d)) : t409);
}
public static Val CanopyKing_74_targets(Val self, Val consider_1165, Val wantFire_1166, Val wantWater_1167) { if (((!J.T(J.Get(self, N.awake, ref S[7437])) || !J.T(J.Get(self, N.open, ref S[7438]))) || J.T(wantWater_1167))) { return default(Val);
}
Val k_1168 = J.Get(J.Get(J.Get(self, N.G, ref S[7439]), N.spells, ref S[7440]), N.kind, ref S[7441]);
if (((J.T(wantFire_1166) || J.Eq(k_1168, (Val)("ember"))) || J.Eq(k_1168, (Val)("gale")))) { _ = J.C(consider_1165, J.M(J.M(self, N.hitSphere, ref S[7442]), N.clone, ref S[7443]), 0.5d);
}
return default(Val);
}
public static Val Hornback_78_ctor(Val self, Val G_1169) { _ = Guardian_35_ctor(self, G_1169, "span", "the Hornback", "span", 9d, 3d);
_ = J.Set(self, N.heartKey, ref S[7444], "heart32");
_ = J.Set(self, N.intro, ref S[7445], "Keeper of the high crag");
_ = J.Set(self, N.hint, ref S[7446], "Blows glance off its horns. Raise a tower until its line runs down to the crag, and ride in fast.");
Val c_1170 = M_world.P_147((Val)("span"), J.Xn(J.Get(M_world.SP_110, N.crag, ref S[7447]), ref S[7448]), J.Zn(J.Get(M_world.SP_110, N.crag, ref S[7449]), ref S[7450]), 0d);
_ = J.Set(c_1170, N.y, ref S[7454], M_world.groundAt_144(J.Xn(c_1170, ref S[7451]), J.Zn(c_1170, ref S[7452]), (J.Yn(c_1170, ref S[7453]) + 30d)));
_ = J.Set(self, N.home, ref S[7455], c_1170);
_ = J.M(J.Get(self, N.pos, ref S[7456]), N.copy, ref S[7457], c_1170);
_ = J.Set(self, N.yaw, ref S[7458], 0d);
_ = J.Set(self, N.mode, ref S[7459], "sleep");
_ = J.Set(self, N.modeT, ref S[7460], 0d);
_ = J.Set(self, N.shotT, ref S[7461], 2d);
_ = J.Set(self, N.from, ref S[7462], (Val)new Three.Vector3());
_ = J.Set(self, N.to, ref S[7463], (Val)new Three.Vector3());
Val b_1171 = J.Set(self, N.body, ref S[7464], (Val)new Three.Group());
_ = J.M(J.Get(self, N.obj, ref S[7465]), N.add, ref S[7466], b_1171);
{ Val q_1172 = J.M(M_beasts.BEASTS_24, N.hornback, ref S[7467], b_1171, M_beasts.skin_7(default(Val)));
_ = J.Set(self, N.horns, ref S[7469], J.Get(q_1172, N.horns, ref S[7468]));
_ = J.Set(self, N.legs, ref S[7471], J.Get(q_1172, N.legs, ref S[7470]));
_ = J.Set(self, N.eyes, ref S[7473], J.Get(q_1172, N.eyes, ref S[7472]));
}
_ = J.Set(self, N.glow, ref S[7474], M_fx.glowSprite_24((Val)(16765066d), 0.01d, 0.7d));
_ = J.Set(J.Get(J.Get(self, N.glow, ref S[7477]), N.position, ref S[7478]), N.y, ref S[7479], 2.4d);
_ = J.M(J.Get(self, N.obj, ref S[7480]), N.add, ref S[7481], J.Get(self, N.glow, ref S[7482]));
_ = J.M(self, N.sleepPose, ref S[7483]);
return default(Val);
}
public static Val Hornback_78_sleepPose(Val self) { _ = J.Set(self, N.mode, ref S[7484], "sleep");
_ = J.M(J.Get(self, N.pos, ref S[7485]), N.copy, ref S[7486], J.Get(self, N.home, ref S[7487]));
_ = J.Set(self, N.yaw, ref S[7488], 0d);
_ = J.M(J.Get(J.Get(self, N.obj, ref S[7489]), N.position, ref S[7490]), N.copy, ref S[7491], J.Get(self, N.pos, ref S[7492]));
_ = J.M(J.Get(J.Get(self, N.obj, ref S[7493]), N.rotation, ref S[7494]), N.set, ref S[7495], 0d, 0d, 0d);
_ = J.Set(J.Get(J.Get(self, N.body, ref S[7498]), N.position, ref S[7499]), N.y, ref S[7500], (-0.9d));
_ = J.M(J.Get(self, N.legs, ref S[7501]), N.forEach, ref S[7502], J.F1((_393, g_1173) => (Val)(J.Set(J.Get(g_1173, N.rotation, ref S[7504]), N.x, ref S[7505], 1.4d))));
_ = J.Set(J.Get(self, N.obj, ref S[7508]), N.visible, ref S[7509], !J.T(J.Get(self, N.dead, ref S[7507])));
return default(Val);
}
public static Val Hornback_78_reset(Val self) { _ = Guardian_35_reset(self);
if (J.NN(out Val t415, J.Get(J.Get(self, N.G, ref S[7510]), N.span, ref S[7511]))) { _ = J.M(t415, N.sink, ref S[7512], J.Get(J.Get(J.Get(self, N.G, ref S[7513]), N.span, ref S[7514]), N.kingTowers, ref S[7515])); }
return default(Val);
}
public static Val Hornback_78_get_open(Val self) { return (Val)(J.Eq(J.Get(self, N.mode, ref S[7516]), (Val)("down")));
}
public static Val Hornback_78_hitSphere(Val self) { return J.M(v3b_31, N.set, ref S[7517], J.X(J.Get(self, N.pos, ref S[7518]), ref S[7519]), (J.Yn(J.Get(self, N.pos, ref S[7520]), ref S[7521]) + (J.Eq(J.Get(self, N.mode, ref S[7522]), (Val)("down")) ? 1.4d : 2.6d)), J.Z(J.Get(self, N.pos, ref S[7523]), ref S[7524]));
}
public static Val Hornback_78_close(Val self) { if (J.Eq(J.Get(self, N.mode, ref S[7525]), (Val)("down"))) { _ = J.Set(self, N.modeT, ref S[7527], Lib.Min(J.Gn(self, N.modeT, ref S[7526]), (HB_DOWN_76 - 0.4d)));
}
return default(Val);
}
public static Val Hornback_78_wake(Val self) { _ = Guardian_35_wake(self);
_ = J.Set(self, N.mode, ref S[7528], "stand");
_ = J.Set(self, N.modeT, ref S[7529], 0d);
_ = J.Set(self, N.shotT, ref S[7530], 1.5d);
return default(Val);
}
public static Val Hornback_78_rammed(Val self, Val v_1174, Val l_1175) { if ((!J.T(J.Get(self, N.awake, ref S[7531])) || !J.Eq(J.Get(self, N.mode, ref S[7532]), (Val)("stand")))) { return (Val)(false);
}
Val G_1176 = J.Get(self, N.G, ref S[7533]);
Val e_1177 = J.Get(l_1175, N.B, ref S[7534]);
double d_1178 = Lib.Hypot((J.Xn(e_1177, ref S[7535]) - J.Xn(J.Get(self, N.pos, ref S[7536]), ref S[7537])), (J.Zn(e_1177, ref S[7538]) - J.Zn(J.Get(self, N.pos, ref S[7539]), ref S[7540])));
if ((d_1178 > 5d)) { return (Val)(false);
}
if ((J.N(v_1174) < RAM_V_75)) { _ = J.M(G_1176, N.hintOnce, ref S[7541], "span-guard-slow", "Too slow to shift it. Raise the tower higher so the line runs down faster.", 8d);
return (Val)(false);
}
double ax_1179 = (J.Xn(J.Get(self, N.pos, ref S[7542]), ref S[7543]) - J.Xn(J.Get(l_1175, N.A, ref S[7544]), ref S[7545]));
double az_1180 = (J.Zn(J.Get(self, N.pos, ref S[7546]), ref S[7547]) - J.Zn(J.Get(l_1175, N.A, ref S[7548]), ref S[7549]));
double al_1181 = (J.T(out double t416, Lib.Hypot(ax_1179, az_1180)) ? t416 : 1d);
_ = J.M(J.Get(self, N.from, ref S[7550]), N.copy, ref S[7551], J.Get(self, N.pos, ref S[7552]));
_ = J.M(J.Get(self, N.to, ref S[7553]), N.set, ref S[7554], (J.Xn(J.Get(self, N.pos, ref S[7555]), ref S[7556]) + ((ax_1179 / al_1181) * ((J.Gn(J.Get(M_world.SP_110, N.crag, ref S[7557]), N.r, ref S[7558]) * 1.6d) + 4.5d))), 0d, (J.Zn(J.Get(self, N.pos, ref S[7559]), ref S[7560]) + ((az_1180 / al_1181) * ((J.Gn(J.Get(M_world.SP_110, N.crag, ref S[7561]), N.r, ref S[7562]) * 1.6d) + 4.5d))));
_ = J.Set(J.Get(self, N.to, ref S[7570]), N.y, ref S[7571], M_world.groundAt_144(J.Xn(J.Get(self, N.to, ref S[7564]), ref S[7565]), J.Zn(J.Get(self, N.to, ref S[7566]), ref S[7567]), (J.Yn(J.Get(self, N.home, ref S[7568]), ref S[7569]) - 2d)));
_ = J.Set(self, N.mode, ref S[7572], "fall");
_ = J.Set(self, N.modeT, ref S[7573], 0d);
_ = M_audio.sfx_20((Val)("thud"), default(Val));
_ = M_audio.sfx_20((Val)("hit"), default(Val));
_ = J.M(G_1176, N.shake, ref S[7574], 0.6d);
_ = M_input.rumble_8(1d, 0.7d, 300d);
_ = M_fx.burst_22(J.M(J.M(J.Get(self, N.pos, ref S[7575]), N.clone, ref S[7576]), N.setY, ref S[7577], (J.Yn(J.Get(self, N.pos, ref S[7578]), ref S[7579]) + 2.4d)), J.O(L0, 40d, 16769184d, 7d, 0.6d, 0.5d));
_ = J.M(J.Get(G_1176, N.ui, ref S[7580]), N.banner, ref S[7581], "rammed off its crag", "It falls!", "Hit it while it is down");
return (Val)(true);
}
public static Val Hornback_78_update(Val self, Val dt_1182) { Val p_1185 = default(Val);
if (J.T(J.Get(self, N.dead, ref S[7582]))) { _ = J.Set(J.Get(self, N.obj, ref S[7584]), N.visible, ref S[7585], false);
return default(Val);
}
if (!J.T(J.M(self, N.tick, ref S[7586], dt_1182))) { _ = J.M(J.Get(J.Get(self, N.obj, ref S[7587]), N.position, ref S[7588]), N.copy, ref S[7589], J.Get(self, N.pos, ref S[7590]));
return default(Val);
}
Val G_1183 = J.Get(self, N.G, ref S[7591]);
Val pl_1184 = J.Get(G_1183, N.player, ref S[7592]);
p_1185 = J.Get(self, N.pos, ref S[7593]);
_ = J.Set(self, N.modeT, ref S[7595], J.Add(J.Get(self, N.modeT, ref S[7594]), dt_1182));
Val face_1186(double x_1187, double z_1188, double k_1189) { double want_1190 = Lib.Atan2((x_1187 - J.Xn(p_1185, ref S[7596])), (z_1188 - J.Zn(p_1185, ref S[7597])));
double d_1191 = (want_1190 - J.Gn(self, N.yaw, ref S[7598]));
_ = (d_1191 = Lib.Atan2(Lib.Sin(d_1191), Lib.Cos(d_1191)));
_ = J.Set(self, N.yaw, ref S[7600], (J.Gn(self, N.yaw, ref S[7599]) + Lib.Max(((-k_1189) * J.N(dt_1182)), Lib.Min((k_1189 * J.N(dt_1182)), d_1191))));
return default(Val);
}
_ = J.Set(J.Get(J.Get(self, N.body, ref S[7603]), N.position, ref S[7604]), N.y, ref S[7605], 0d);
_ = J.Set(J.Get(J.Get(self, N.obj, ref S[7608]), N.rotation, ref S[7609]), N.x, ref S[7610], 0d);
_ = J.Set(J.Get(J.Get(self, N.obj, ref S[7613]), N.rotation, ref S[7614]), N.z, ref S[7615], 0d);
if (J.Eq(J.Get(self, N.mode, ref S[7616]), (Val)("stand"))) { _ = J.M(p_1185, N.copy, ref S[7617], J.Get(self, N.home, ref S[7618]));
_ = face_1186(J.Xn(J.Get(pl_1184, N.pos, ref S[7619]), ref S[7620]), J.Zn(J.Get(pl_1184, N.pos, ref S[7621]), ref S[7622]), 3d);
_ = J.M(J.Get(self, N.legs, ref S[7623]), N.forEach, ref S[7624], J.F2((_402, g_1192, i_1193) => (Val)(J.Set(J.Get(g_1192, N.rotation, ref S[7627]), N.x, ref S[7628], (Lib.Sin(J.N(J.Add((Val)((J.N(J.Get(self, N.t, ref S[7626])) * 2d)), i_1193))) * 0.1d)))));
if ((J.Set(self, N.shotT, ref S[7632], (J.Gn(self, N.shotT, ref S[7631]) - J.N(dt_1182))) <= 0d)) { _ = J.Set(self, N.shotT, ref S[7633], 2.6d);
_ = J.M(self, N.shoot, ref S[7634], J.M(J.M(v3b_31, N.set, ref S[7635], J.X(p_1185, ref S[7636]), (J.Yn(p_1185, ref S[7637]) + 3.2d), J.Z(p_1185, ref S[7638])), N.clone, ref S[7639]), J.M(J.M(J.Get(pl_1184, N.pos, ref S[7640]), N.clone, ref S[7641]), N.setY, ref S[7642], (J.Yn(J.Get(pl_1184, N.pos, ref S[7643]), ref S[7644]) + 0.8d)), 15d, 10127984d, 0.25d);
_ = J.Set(J.Get(J.Get(self, N.body, ref S[7647]), N.rotation, ref S[7648]), N.x, ref S[7649], (-0.3d));
} else { _ = J.Set(J.Tmp(out Val t424, J.Get(J.Get(self, N.body, ref S[7650]), N.rotation, ref S[7651])), N.x, ref S[7653], (J.Xn(t424, ref S[7652]) * 0.9d));
}
if ((Math.Abs((J.Yn(J.Get(pl_1184, N.pos, ref S[7657]), ref S[7658]) - J.Yn(p_1185, ref S[7659]))) < 2.5d)) { _ = J.M(self, N.touch, ref S[7660], 2.6d, 3.5d);
}
} else if (J.Eq(J.Get(self, N.mode, ref S[7661]), (Val)("fall"))) { double s_1194 = Lib.Min(1d, (J.Gn(self, N.modeT, ref S[7662]) / 0.9d));
Val at_1195 = J.M(v3_30, N.lerpVectors, ref S[7663], J.Get(self, N.from, ref S[7664]), J.Get(self, N.to, ref S[7665]), s_1194);
_ = J.Set(at_1195, N.y, ref S[7667], (J.Yn(at_1195, ref S[7666]) + (3d * Lib.Sin((Math.PI * s_1194)))));
_ = J.M(p_1185, N.copy, ref S[7668], at_1195);
_ = J.Set(J.Get(J.Get(self, N.obj, ref S[7671]), N.rotation, ref S[7672]), N.z, ref S[7673], (s_1194 * 2.6d));
_ = J.M(J.Get(self, N.legs, ref S[7674]), N.forEach, ref S[7675], J.F1((_403, g_1196) => (Val)(J.Set(J.Get(g_1196, N.rotation, ref S[7677]), N.x, ref S[7678], 0.8d))));
if ((s_1194 >= 1d)) { _ = J.Set(self, N.mode, ref S[7679], "down");
_ = J.Set(self, N.modeT, ref S[7680], 0d);
_ = J.Set(self, N.took, ref S[7681], 0d);
_ = J.M(G_1183, N.shake, ref S[7682], 0.5d);
_ = M_audio.sfx_20((Val)("thud"), default(Val));
_ = M_input.rumble_8(0.6d, 0.5d, 200d);
_ = M_fx.burst_22(J.M(J.M(p_1185, N.clone, ref S[7683]), N.setY, ref S[7684], (J.Yn(p_1185, ref S[7685]) + 0.3d)), J.O(L29, 30d, 9076848d, 5d, 0.6d, 0.6d, true));
_ = J.M(G_1183, N.hintOnce, ref S[7686], "span-guard-down", "On its back! Anything hurts it now; a ground pound beside it hurts twice.", 7d);
}
} else if (J.Eq(J.Get(self, N.mode, ref S[7687]), (Val)("down"))) { _ = J.Set(J.Get(J.Get(self, N.obj, ref S[7690]), N.rotation, ref S[7691]), N.z, ref S[7692], 2.6d);
_ = J.M(J.Get(self, N.legs, ref S[7693]), N.forEach, ref S[7694], J.F2((_404, g_1197, i_1198) => (Val)(J.Set(J.Get(g_1197, N.rotation, ref S[7697]), N.x, ref S[7698], (Lib.Sin(J.N(J.Add((Val)((J.N(J.Get(self, N.t, ref S[7696])) * 7d)), i_1198))) * 0.6d)))));
_ = J.M(self, N.touch, ref S[7699], 2.4d, 2.5d);
if ((J.Gn(self, N.modeT, ref S[7701]) > HB_DOWN_76)) { _ = J.Set(self, N.mode, ref S[7702], "climb");
_ = J.Set(self, N.modeT, ref S[7703], 0d);
_ = J.M(J.Get(self, N.from, ref S[7704]), N.copy, ref S[7705], p_1185);
_ = M_audio.sfx_20((Val)("jump"), default(Val));
}
} else if (J.Eq(J.Get(self, N.mode, ref S[7706]), (Val)("climb"))) { double s_1199 = Lib.Min(1d, (J.Gn(self, N.modeT, ref S[7707]) / HB_CLIMB_77));
Val at_1200 = J.M(v3_30, N.lerpVectors, ref S[7708], J.Get(self, N.from, ref S[7709]), J.Get(self, N.home, ref S[7710]), s_1199);
_ = J.Set(at_1200, N.y, ref S[7712], (J.Yn(at_1200, ref S[7711]) + (5d * Lib.Sin((Math.PI * s_1199)))));
_ = J.M(p_1185, N.copy, ref S[7713], at_1200);
_ = J.Set(J.Get(J.Get(self, N.obj, ref S[7716]), N.rotation, ref S[7717]), N.z, ref S[7718], ((1d - s_1199) * 2.6d));
_ = J.M(J.Get(self, N.legs, ref S[7719]), N.forEach, ref S[7720], J.F1((_405, g_1201) => (Val)(J.Set(J.Get(g_1201, N.rotation, ref S[7722]), N.x, ref S[7723], (-0.6d)))));
if ((s_1199 >= 1d)) { _ = J.Set(self, N.mode, ref S[7724], "stand");
_ = J.Set(self, N.modeT, ref S[7725], 0d);
_ = J.Set(self, N.shotT, ref S[7726], 2d);
if (J.NN(out Val t431, J.Get(G_1183, N.span, ref S[7727]))) { _ = J.M(t431, N.sink, ref S[7728], J.Get(J.Get(G_1183, N.span, ref S[7729]), N.kingTowers, ref S[7730])); }
_ = J.M(self, N.ringOut, ref S[7731], J.M(J.Get(self, N.home, ref S[7732]), N.clone, ref S[7733]), 14207136d, 9d);
_ = M_audio.sfx_20((Val)("thunder"), default(Val));
_ = J.M(G_1183, N.shake, ref S[7734], 0.5d);
_ = J.M(G_1183, N.hintOnce, ref S[7735], "span-guard-stamp", "It stamps, and every tower round the field sinks back down.", 7d);
}
}



_ = J.M(self, N.pose, ref S[7736]);
return default(Val);
}
public static Val Hornback_78_pose(Val self) { Val o_1202 = J.Get(self, N.obj, ref S[7737]);
_ = J.M(J.Get(o_1202, N.position, ref S[7738]), N.copy, ref S[7739], J.Get(self, N.pos, ref S[7740]));
_ = J.Set(J.Get(o_1202, N.rotation, ref S[7743]), N.y, ref S[7744], J.Get(self, N.yaw, ref S[7742]));
_ = J.M(J.Get(J.Get(self, N.glow, ref S[7745]), N.scale, ref S[7746]), N.setScalar, ref S[7747], (J.T(J.Get(self, N.open, ref S[7748])) ? 4d : 0.01d));
return default(Val);
}
public static Val Hornback_78_fireAt(Val self, Val pos_1203, Val r_1204) { if (((!J.T(J.Get(self, N.awake, ref S[7749])) || J.Eq(J.Get(self, N.mode, ref S[7750]), (Val)("sleep"))) || (J.N(J.M(pos_1203, N.distanceTo, ref S[7753], J.M(self, N.hitSphere, ref S[7754]))) > J.N(J.Add((Val)(2.6d), r_1204))))) { return (Val)(false);
}
if (J.T(J.Get(self, N.open, ref S[7755]))) { _ = J.M(self, N.hurt, ref S[7756], 1d, J.M(pos_1203, N.clone, ref S[7757]));
} else { _ = J.M(self, N.clang, ref S[7758], J.M(pos_1203, N.clone, ref S[7759]));
}
return (Val)(true);
}
public static Val Hornback_78_waterAt(Val self, Val pos_1205, Val r_1206) { return (J.T(out Val t433, (J.T(out Val t434, J.Get(self, N.awake, ref S[7760])) ? J.Get(self, N.open, ref S[7761]) : t434)) ? (Val)((J.N(J.M(pos_1205, N.distanceTo, ref S[7764], J.M(self, N.hitSphere, ref S[7765]))) < J.N(J.Add((Val)(2.6d), r_1206)))) : t433);
}
public static Val Hornback_78_gust(Val self, Val pl_1207, Val f_1208) { if ((!J.T(J.Get(self, N.awake, ref S[7766])) || !J.T(J.Get(self, N.open, ref S[7767])))) { return default(Val);
}
double dx_1209 = (J.Xn(J.Get(self, N.pos, ref S[7768]), ref S[7769]) - J.Xn(J.Get(pl_1207, N.pos, ref S[7770]), ref S[7771]));
double dz_1210 = (J.Zn(J.Get(self, N.pos, ref S[7772]), ref S[7773]) - J.Zn(J.Get(pl_1207, N.pos, ref S[7774]), ref S[7775]));
double d_1211 = Lib.Hypot(dx_1209, dz_1210);
if (((d_1211 < 9d) && ((((dx_1209 * J.Xn(f_1208, ref S[7778])) + (dz_1210 * J.Zn(f_1208, ref S[7779]))) / (J.T(out double t436, d_1211) ? t436 : 1d)) > 0.4d))) { _ = J.M(self, N.hurt, ref S[7780], 1d, J.M(J.M(self, N.hitSphere, ref S[7781]), N.clone, ref S[7782]));
}
return default(Val);
}
public static Val Hornback_78_pound(Val self, Val q_1212) { if ((J.T(J.Get(self, N.open, ref S[7783])) && (Lib.Hypot((J.Xn(q_1212, ref S[7790]) - J.Xn(J.Get(self, N.pos, ref S[7791]), ref S[7792])), (J.Zn(q_1212, ref S[7793]) - J.Zn(J.Get(self, N.pos, ref S[7794]), ref S[7795]))) < 5.5d))) { _ = J.M(self, N.hurt, ref S[7796], 2d, J.M(q_1212, N.clone, ref S[7797]));
}
return default(Val);
}
public static Val Hornback_78_solidHit(Val self, Val pos_1213) { return (J.T(out Val t437, (J.T(out Val t438, J.Get(self, N.awake, ref S[7798])) ? J.Get(self, N.open, ref S[7799]) : t438)) ? (Val)((J.N(J.M(pos_1213, N.distanceTo, ref S[7802], J.M(self, N.hitSphere, ref S[7803]))) < 2.4d)) : t437);
}
public static Val Hornback_78_targets(Val self, Val consider_1214, Val wantFire_1215, Val wantWater_1216) { if (((!J.T(J.Get(self, N.awake, ref S[7804])) || !J.T(J.Get(self, N.open, ref S[7805]))) || J.T(wantWater_1216))) { return default(Val);
}
Val k_1217 = J.Get(J.Get(J.Get(self, N.G, ref S[7806]), N.spells, ref S[7807]), N.kind, ref S[7808]);
if (((J.T(wantFire_1215) || J.Eq(k_1217, (Val)("ember"))) || J.Eq(k_1217, (Val)("gale")))) { _ = J.C(consider_1214, J.M(J.M(self, N.hitSphere, ref S[7809]), N.clone, ref S[7810]), 0.5d);
}
return default(Val);
}
public static Val Masquer_83_ctor(Val self, Val G_1218) { Val c_1219 = default(Val);
Val dark_1221 = default(Val);
Val b_1223 = default(Val);
_ = Guardian_35_ctor(self, G_1218, "mum", "the Masquer", "mum", 9d, 3d);
_ = J.Set(self, N.heartKey, ref S[7811], "heart33");
_ = J.Set(self, N.intro, ref S[7812], "Leader of the bronze troupe");
_ = J.Set(self, N.hint, ref S[7813], "Blows glance off its mask. It always stands across its ring from you. Light a bowl, and stand where it must step into the fire.");
c_1219 = M_world.P_147((Val)("mum"), J.Xn(J.Get(M_world.MF_100, N.guard, ref S[7814]), ref S[7815]), J.Zn(J.Get(M_world.MF_100, N.guard, ref S[7816]), ref S[7817]), 0d);
_ = J.Set(c_1219, N.y, ref S[7821], M_world.groundAt_144(J.Xn(c_1219, ref S[7818]), J.Zn(c_1219, ref S[7819]), (J.Yn(c_1219, ref S[7820]) + 20d)));
_ = J.Set(self, N.home, ref S[7822], c_1219);
_ = J.M(J.Get(self, N.pos, ref S[7823]), N.copy, ref S[7824], c_1219);
_ = J.Set(self, N.yaw, ref S[7825], 0d);
_ = J.Set(self, N.mode, ref S[7826], "sleep");
_ = J.Set(self, N.modeT, ref S[7827], 0d);
_ = J.Set(self, N.shotT, ref S[7828], 2d);
Val L_1220(double col_1225) => M_shaders.patchLit_16((Val)new Three.MeshLambertMaterial(J.O(L11, col_1225, true)));
dark_1221 = L_1220(2760728d);
Val add_1222(Val par_1226, Val geo_1227, Val mat_1228, double x_1229, double y_1230, double z_1231) { Val m_1232 = (Val)new Three.Mesh(geo_1227, mat_1228);
_ = J.M(J.Get(m_1232, N.position, ref S[7829]), N.set, ref S[7830], x_1229, y_1230, z_1231);
_ = J.Set(m_1232, N.castShadow, ref S[7831], true);
_ = J.M(par_1226, N.add, ref S[7832], m_1232);
return m_1232;
}
b_1223 = J.Set(self, N.body, ref S[7833], (Val)new Three.Group());
_ = J.M(J.Get(self, N.obj, ref S[7834]), N.add, ref S[7835], b_1223);
{ Val q_1233 = J.M(M_beasts.BEASTS_24, N.masquer, ref S[7836], b_1223, M_beasts.skin_7(default(Val)));
_ = J.Set(self, N.arms, ref S[7838], J.Get(q_1233, N.arms, ref S[7837]));
_ = J.Set(self, N.mask, ref S[7840], J.Get(q_1233, N.mask, ref S[7839]));
_ = J.Set(self, N.eyes, ref S[7842], J.Get(q_1233, N.eyes, ref S[7841]));
}
_ = J.Set(self, N.cracks, ref S[7848], J.M(J.A(0.4d, (-0.5d), 1.2d), N.map, ref S[7843], J.F1((_416, a_1234) => { Val k_1235 = add_1222(b_1223, (Val)new Three.BoxGeometry(0.06d, 0.9d, 0.06d), dark_1221, (Lib.Sin(J.N(a_1234)) * 0.3d), 4.72d, 1.2d);
_ = J.Set(J.Get(k_1235, N.rotation, ref S[7845]), N.z, ref S[7846], a_1234);
_ = J.Set(k_1235, N.visible, ref S[7847], false);
return k_1235;
})));
_ = J.Set(self, N.glow, ref S[7849], M_fx.glowSprite_24((Val)(16765040d), 0.01d, 0.7d));
_ = J.Set(J.Get(J.Get(self, N.glow, ref S[7852]), N.position, ref S[7853]), N.y, ref S[7854], 4.4d);
_ = J.M(J.Get(self, N.obj, ref S[7855]), N.add, ref S[7856], J.Get(self, N.glow, ref S[7857]));
_ = J.Set(self, N.bowls, ref S[7874], J.M(J.A(0d, 1d, 2d, 3d), N.map, ref S[7858], J.F1((_417, k_1236) => { double a_1237 = ((J.N(k_1236) * Math.PI) / 2d);
Val q_1238 = (Val)new Three.Vector3((J.Xn(c_1219, ref S[7859]) + (Lib.Cos(a_1237) * MQ_BOWL_82)), 0d, (J.Zn(c_1219, ref S[7860]) + (Lib.Sin(a_1237) * MQ_BOWL_82)));
_ = J.Set(q_1238, N.y, ref S[7864], M_world.groundAt_144(J.Xn(q_1238, ref S[7861]), J.Zn(q_1238, ref S[7862]), (J.Yn(c_1219, ref S[7863]) + 4d)));
Val bw_1239 = J.New((Val)M_entities.Brazier_49, ("masq" + J.S(k_1236)), q_1238, J.Get(G_1218, N.scene, ref S[7865]));
_ = J.Set(J.Get(J.Get(bw_1239, N.obj, ref S[7868]), N.userData, ref S[7869]), N.level, ref S[7870], "mum");
_ = J.Set(bw_1239, N.isle, ref S[7871], "mum");
_ = J.M(J.Get(G_1218, N.allLamps, ref S[7872]), N.push, ref S[7873], bw_1239);
return bw_1239;
})));
Val stM_1224 = L_1220(10128504d);
{ double k_1240 = 0d;
for (; (k_1240 < 28d); k_1240++) { { double a_1241 = ((k_1240 / 28d) * 6.283d);
Val st_1242 = (Val)new Three.Mesh((Val)new Three.DodecahedronGeometry(0.45d, 0d), stM_1224);
_ = J.M(J.Get(st_1242, N.position, ref S[7875]), N.set, ref S[7876], (J.Xn(c_1219, ref S[7877]) + (Lib.Cos(a_1241) * 14.5d)), (M_world.groundAt_144((J.Xn(c_1219, ref S[7878]) + (Lib.Cos(a_1241) * 14.5d)), (J.Zn(c_1219, ref S[7879]) + (Lib.Sin(a_1241) * 14.5d)), (J.Yn(c_1219, ref S[7880]) + 4d)) + 0.2d), (J.Zn(c_1219, ref S[7881]) + (Lib.Sin(a_1241) * 14.5d)));
_ = J.Set(J.Get(st_1242, N.scale, ref S[7883]), N.y, ref S[7884], 0.6d);
_ = lvl_34(st_1242, (Val)("mum"));
_ = J.M(J.Get(G_1218, N.scene, ref S[7885]), N.add, ref S[7886], st_1242);
} } }
_ = J.M(self, N.sleepPose, ref S[7887]);
return default(Val);
}
public static Val Masquer_83_sleepPose(Val self) { _ = J.Set(self, N.mode, ref S[7888], "sleep");
_ = J.M(J.Get(self, N.pos, ref S[7889]), N.copy, ref S[7890], J.Get(self, N.home, ref S[7891]));
_ = J.Set(self, N.yaw, ref S[7892], 0d);
_ = J.M(J.Get(J.Get(self, N.obj, ref S[7893]), N.position, ref S[7894]), N.copy, ref S[7895], J.Get(self, N.pos, ref S[7896]));
_ = J.M(J.Get(J.Get(self, N.obj, ref S[7897]), N.rotation, ref S[7898]), N.set, ref S[7899], 0d, 0d, 0d);
_ = J.Set(J.Get(J.Get(self, N.body, ref S[7902]), N.position, ref S[7903]), N.y, ref S[7904], 0d);
_ = J.M(J.Get(self, N.cracks, ref S[7905]), N.forEach, ref S[7906], J.F1((_419, k_1243) => J.Set(k_1243, N.visible, ref S[7907], false)));
_ = J.M(J.Get(self, N.eyes, ref S[7908]), N.forEach, ref S[7909], J.F1((_420, e_1244) => J.Set(e_1244, N.visible, ref S[7910], false)));
_ = J.Set(J.Get(self, N.obj, ref S[7913]), N.visible, ref S[7914], !J.T(J.Get(self, N.dead, ref S[7912])));
return default(Val);
}
public static Val Masquer_83_reset(Val self) { _ = Guardian_35_reset(self);
{ Arr t445 = J.It(J.Get(self, N.bowls, ref S[7915])); for (int it445 = 0; it445 < t445.n; it445++) { Val b_1245 = t445.a[it445];
{ _ = J.M(b_1245, N.snuff, ref S[7916]);
} } }
return default(Val);
}
public static Val Masquer_83_get_open(Val self) { return (Val)(J.Eq(J.Get(self, N.mode, ref S[7917]), (Val)("open")));
}
public static Val Masquer_83_hitSphere(Val self) { return J.M(v3b_31, N.set, ref S[7918], J.X(J.Get(self, N.pos, ref S[7919]), ref S[7920]), (J.Yn(J.Get(self, N.pos, ref S[7921]), ref S[7922]) + 3.2d), J.Z(J.Get(self, N.pos, ref S[7923]), ref S[7924]));
}
public static Val Masquer_83_close(Val self) { if (J.T(J.Get(self, N.open, ref S[7925]))) { _ = J.Set(self, N.modeT, ref S[7927], Lib.Max(J.Gn(self, N.modeT, ref S[7926]), (MQ_OPEN_81 - 0.4d)));
}
return default(Val);
}
public static Val Masquer_83_wake(Val self) { _ = Guardian_35_wake(self);
_ = J.Set(self, N.mode, ref S[7928], "walk");
_ = J.Set(self, N.modeT, ref S[7929], 0d);
_ = J.Set(self, N.shotT, ref S[7930], 1.5d);
_ = J.M(J.Get(self, N.eyes, ref S[7931]), N.forEach, ref S[7932], J.F1((_426, e_1246) => J.Set(e_1246, N.visible, ref S[7933], true)));
return default(Val);
}
public static Val Masquer_83_across(Val self) { Val p_1247 = J.Get(J.Get(J.Get(self, N.G, ref S[7934]), N.player, ref S[7935]), N.pos, ref S[7936]);
Val c_1248 = J.Get(self, N.home, ref S[7937]);
double x_1249 = (J.Xn(c_1248, ref S[7938]) - (J.Xn(p_1247, ref S[7939]) - J.Xn(c_1248, ref S[7940])));
double z_1250 = (J.Zn(c_1248, ref S[7941]) - (J.Zn(p_1247, ref S[7942]) - J.Zn(c_1248, ref S[7943])));
double d_1251 = Lib.Hypot((x_1249 - J.Xn(c_1248, ref S[7944])), (z_1250 - J.Zn(c_1248, ref S[7945])));
if ((d_1251 > MQ_R_79)) { _ = (x_1249 = (J.Xn(c_1248, ref S[7946]) + (((x_1249 - J.Xn(c_1248, ref S[7947])) / d_1251) * MQ_R_79)));
_ = (z_1250 = (J.Zn(c_1248, ref S[7948]) + (((z_1250 - J.Zn(c_1248, ref S[7949])) / d_1251) * MQ_R_79)));
}
return J.A(x_1249, z_1250);
}
public static Val Masquer_83_update(Val self, Val dt_1252) { { Arr t446 = J.It(J.Get(self, N.bowls, ref S[7950])); for (int it446 = 0; it446 < t446.n; it446++) { Val b_1258 = t446.a[it446];
{ if (J.NN(out Val t447, J.Get(b_1258, N.update, ref S[7951]))) { _ = J.CS(t447, b_1258, dt_1252, J.Get(self, N.G, ref S[7952])); }
} } }
if (J.T(J.Get(self, N.dead, ref S[7953]))) { _ = J.Set(J.Get(self, N.obj, ref S[7955]), N.visible, ref S[7956], false);
return default(Val);
}
if (!J.T(J.M(self, N.tick, ref S[7957], dt_1252))) { _ = J.M(J.Get(J.Get(self, N.obj, ref S[7958]), N.position, ref S[7959]), N.copy, ref S[7960], J.Get(self, N.pos, ref S[7961]));
return default(Val);
}
Val G_1253 = J.Get(self, N.G, ref S[7962]);
Val pl_1254 = J.Get(G_1253, N.player, ref S[7963]);
Val p_1255 = J.Get(self, N.pos, ref S[7964]);
_ = J.Set(self, N.modeT, ref S[7966], J.Add(J.Get(self, N.modeT, ref S[7965]), dt_1252));
double want_1256 = Lib.Atan2((J.Xn(J.Get(pl_1254, N.pos, ref S[7967]), ref S[7968]) - J.Xn(p_1255, ref S[7969])), (J.Zn(J.Get(pl_1254, N.pos, ref S[7970]), ref S[7971]) - J.Zn(p_1255, ref S[7972])));
double d_1257 = (want_1256 - J.Gn(self, N.yaw, ref S[7973]));
_ = (d_1257 = Lib.Atan2(Lib.Sin(d_1257), Lib.Cos(d_1257)));
_ = J.Set(self, N.yaw, ref S[7975], (J.Gn(self, N.yaw, ref S[7974]) + Lib.Max(((-4d) * J.N(dt_1252)), Lib.Min((4d * J.N(dt_1252)), d_1257))));
if (J.Eq(J.Get(self, N.mode, ref S[7976]), (Val)("walk"))) { double st_1264 = default(double);
Val t449 = J.M(self, N.across, ref S[7977]);
Val x_1259 = J.At(t449, 0d);
Val z_1260 = J.At(t449, 1d);
double dx_1261 = (J.N(x_1259) - J.Xn(p_1255, ref S[7978]));
double dz_1262 = (J.N(z_1260) - J.Zn(p_1255, ref S[7979]));
double dl_1263 = Lib.Hypot(dx_1261, dz_1262);
st_1264 = Lib.Min(dl_1263, (MQ_V_80 * J.N(dt_1252)));
if ((dl_1263 > 0.001d)) { _ = J.Set(p_1255, N.x, ref S[7981], (J.Xn(p_1255, ref S[7980]) + ((dx_1261 / dl_1263) * st_1264)));
_ = J.Set(p_1255, N.z, ref S[7983], (J.Zn(p_1255, ref S[7982]) + ((dz_1262 / dl_1263) * st_1264)));
}
_ = J.Set(p_1255, N.y, ref S[7987], M_world.groundAt_144(J.Xn(p_1255, ref S[7984]), J.Zn(p_1255, ref S[7985]), (J.Yn(p_1255, ref S[7986]) + 2d)));
_ = J.Set(J.Get(J.Get(self, N.body, ref S[7991]), N.position, ref S[7992]), N.y, ref S[7993], ((st_1264 > 0.01d) ? (Math.Abs(Lib.Sin((J.N(J.Get(self, N.t, ref S[7990])) * 7d))) * 0.2d) : 0d));
_ = J.M(J.Get(self, N.arms, ref S[7994]), N.forEach, ref S[7995], J.F2((_429, a_1265, i_1266) => (Val)(J.Set(J.Get(a_1265, N.rotation, ref S[7998]), N.x, ref S[7999], ((Lib.Sin(((J.N(J.Get(self, N.t, ref S[7997])) * 7d) + (J.N(i_1266) * Math.PI))) * 0.4d) * Lib.Min(1d, (st_1264 / ((MQ_V_80 * J.N(dt_1252)) + 0.000001d))))))));
if ((J.Set(self, N.shotT, ref S[8003], (J.Gn(self, N.shotT, ref S[8002]) - J.N(dt_1252))) <= 0d)) { _ = J.Set(self, N.shotT, ref S[8004], 2.8d);
_ = J.M(self, N.shoot, ref S[8005], J.M(J.M(v3b_31, N.set, ref S[8006], J.X(p_1255, ref S[8007]), (J.Yn(p_1255, ref S[8008]) + 4.6d), J.Z(p_1255, ref S[8009])), N.clone, ref S[8010]), J.M(J.M(J.Get(pl_1254, N.pos, ref S[8011]), N.clone, ref S[8012]), N.setY, ref S[8013], (J.Yn(J.Get(pl_1254, N.pos, ref S[8014]), ref S[8015]) + 0.8d)), 14d, 15253600d, 0.2d);
}
_ = J.M(self, N.touch, ref S[8016], 2.4d, 6d);
{ Arr t452 = J.It(J.Get(self, N.bowls, ref S[8017])); for (int it452 = 0; it452 < t452.n; it452++) { Val b_1267 = t452.a[it452];
{ if ((J.T(J.Get(b_1267, N.lit, ref S[8018])) && (Lib.Hypot((J.Xn(J.Get(b_1267, N.pos, ref S[8025]), ref S[8026]) - J.Xn(p_1255, ref S[8027])), (J.Zn(J.Get(b_1267, N.pos, ref S[8028]), ref S[8029]) - J.Zn(p_1255, ref S[8030]))) < 2d))) { _ = J.M(b_1267, N.snuff, ref S[8031]);
_ = J.Set(self, N.mode, ref S[8032], "open");
_ = J.Set(self, N.modeT, ref S[8033], 0d);
_ = J.Set(self, N.took, ref S[8034], 0d);
_ = M_audio.sfx_20((Val)("hit"), default(Val));
_ = M_audio.sfx_20((Val)("brazier"), default(Val));
_ = J.M(G_1253, N.shake, ref S[8035], 0.5d);
_ = M_input.rumble_8(0.9d, 0.6d, 300d);
_ = M_fx.burst_22(J.M(J.M(p_1255, N.clone, ref S[8036]), N.setY, ref S[8037], (J.Yn(p_1255, ref S[8038]) + 3d)), J.O(L1, 50d, 16751168d, 8d, 0.9d, 0.6d, 3d));
_ = J.M(J.Get(G_1253, N.ui, ref S[8039]), N.banner, ref S[8040], "it stepped in the fire", "Its mask cracks!", "Hit it now");
_ = J.M(G_1253, N.hintOnce, ref S[8041], "mum-guard-open", "Its mask is cracked: anything hurts it now, a ground pound beside it twice.", 7d);
break;
}
} } }
} else if (J.Eq(J.Get(self, N.mode, ref S[8042]), (Val)("open"))) { _ = J.Set(J.Get(J.Get(self, N.body, ref S[8045]), N.position, ref S[8046]), N.y, ref S[8047], 0d);
_ = J.M(J.Get(self, N.arms, ref S[8048]), N.forEach, ref S[8049], J.F2((_430, a_1268, i_1269) => (Val)(J.Set(J.Get(a_1268, N.rotation, ref S[8052]), N.x, ref S[8053], ((-1.2d) + (Lib.Sin(J.N(J.Add((Val)((J.N(J.Get(self, N.t, ref S[8051])) * 9d)), i_1269))) * 0.2d))))));
_ = J.Set(J.Get(J.Get(self, N.body, ref S[8057]), N.rotation, ref S[8058]), N.z, ref S[8059], (Lib.Sin((J.N(J.Get(self, N.t, ref S[8056])) * 3d)) * 0.08d));
if ((Lib.Random() < (J.N(dt_1252) * 10d))) { _ = M_fx.spawn_19(J.M(J.M(p_1255, N.clone, ref S[8060]), N.setY, ref S[8061], (J.Yn(p_1255, ref S[8062]) + 1d)), J.O(L5, ((Lib.Random() - 0.5d) * 2d), 3d, ((Lib.Random() - 0.5d) * 2d)), J.O(L6, 16747072d, 0.7d, 0.5d));
}
if ((J.Gn(self, N.modeT, ref S[8064]) > MQ_OPEN_81)) { _ = J.Set(self, N.mode, ref S[8065], "walk");
_ = J.Set(self, N.modeT, ref S[8066], 0d);
_ = J.Set(self, N.shotT, ref S[8067], 1.2d);
_ = J.Set(J.Get(J.Get(self, N.body, ref S[8070]), N.rotation, ref S[8071]), N.z, ref S[8072], 0d);
_ = J.M(self, N.ringOut, ref S[8073], J.M(p_1255, N.clone, ref S[8074]), 15253600d, 9d);
_ = M_audio.sfx_20((Val)("thunder"), default(Val));
}
}

_ = J.M(self, N.pose, ref S[8075]);
return default(Val);
}
public static Val Masquer_83_pose(Val self) { Val o_1270 = J.Get(self, N.obj, ref S[8076]);
_ = J.M(J.Get(o_1270, N.position, ref S[8077]), N.copy, ref S[8078], J.Get(self, N.pos, ref S[8079]));
_ = J.Set(J.Get(o_1270, N.rotation, ref S[8082]), N.y, ref S[8083], J.Get(self, N.yaw, ref S[8081]));
_ = J.M(J.Get(J.Get(self, N.glow, ref S[8084]), N.scale, ref S[8085]), N.setScalar, ref S[8086], (J.T(J.Get(self, N.open, ref S[8087])) ? 5d : 0.01d));
_ = J.M(J.Get(self, N.cracks, ref S[8088]), N.forEach, ref S[8089], J.F1((_432, k_1271) => J.Set(k_1271, N.visible, ref S[8091], J.Get(self, N.open, ref S[8090]))));
return default(Val);
}
public static Val Masquer_83_fireAt(Val self, Val pos_1272, Val r_1273) { if ((!J.Eq(J.Get(J.Get(self, N.G, ref S[8092]), N.level, ref S[8093]), (Val)("mum")) || J.T(J.Get(self, N.dead, ref S[8094])))) { return (Val)(false);
}
{ Arr t458 = J.It(J.Get(self, N.bowls, ref S[8095])); for (int it458 = 0; it458 < t458.n; it458++) { Val b_1274 = t458.a[it458];
{ if ((!J.T(J.Get(b_1274, N.lit, ref S[8096])) && (J.N(J.M(pos_1272, N.distanceTo, ref S[8099], J.Get(b_1274, N.top, ref S[8100]))) < J.N(J.Add((Val)(1.6d), r_1273))))) { _ = J.M(b_1274, N.light, ref S[8101], J.Get(self, N.G, ref S[8102]), true);
_ = M_audio.sfx_20((Val)("brazier"), default(Val));
_ = M_fx.burst_22(J.M(J.Get(b_1274, N.top, ref S[8103]), N.clone, ref S[8104]), J.O(L1, 30d, 16752720d, 6d, 0.8d, 0.5d, 2d));
if (!J.T(J.Get(self, N.awake, ref S[8105]))) { return (Val)(true);
}
_ = J.M(J.Get(self, N.G, ref S[8106]), N.hintOnce, ref S[8107], "mum-guard-bowl", "A lit bowl. It always stands across the ring from you: go to the bowl opposite this one.", 8d);
return (Val)(true);
}
} } }
if ((!J.T(J.Get(self, N.awake, ref S[8108])) || (J.N(J.M(pos_1272, N.distanceTo, ref S[8111], J.M(self, N.hitSphere, ref S[8112]))) > J.N(J.Add((Val)(2.8d), r_1273))))) { return (Val)(false);
}
if (J.T(J.Get(self, N.open, ref S[8113]))) { _ = J.M(self, N.hurt, ref S[8114], 1d, J.M(pos_1272, N.clone, ref S[8115]));
} else { _ = J.M(self, N.clang, ref S[8116], J.M(pos_1272, N.clone, ref S[8117]));
}
return (Val)(true);
}
public static Val Masquer_83_waterAt(Val self, Val pos_1275, Val r_1276) { if ((!J.Eq(J.Get(J.Get(self, N.G, ref S[8118]), N.level, ref S[8119]), (Val)("mum")) || J.T(J.Get(self, N.dead, ref S[8120])))) { return (Val)(false);
}
{ Arr t459 = J.It(J.Get(self, N.bowls, ref S[8121])); for (int it459 = 0; it459 < t459.n; it459++) { Val b_1277 = t459.a[it459];
{ if ((J.T(J.Get(b_1277, N.lit, ref S[8122])) && (J.N(J.M(pos_1275, N.distanceTo, ref S[8125], J.Get(b_1277, N.top, ref S[8126]))) < J.N(J.Add((Val)(1.8d), r_1276))))) { _ = J.M(b_1277, N.snuff, ref S[8127]);
_ = M_audio.sfx_20((Val)("splash"), default(Val));
return (Val)(true);
}
} } }
return (J.T(out Val t460, (J.T(out Val t461, J.Get(self, N.awake, ref S[8128])) ? J.Get(self, N.open, ref S[8129]) : t461)) ? (Val)((J.N(J.M(pos_1275, N.distanceTo, ref S[8132], J.M(self, N.hitSphere, ref S[8133]))) < J.N(J.Add((Val)(2.8d), r_1276)))) : t460);
}
public static Val Masquer_83_gust(Val self, Val pl_1278, Val f_1279) { if ((!J.T(J.Get(self, N.awake, ref S[8134])) || !J.T(J.Get(self, N.open, ref S[8135])))) { return default(Val);
}
double dx_1280 = (J.Xn(J.Get(self, N.pos, ref S[8136]), ref S[8137]) - J.Xn(J.Get(pl_1278, N.pos, ref S[8138]), ref S[8139]));
double dz_1281 = (J.Zn(J.Get(self, N.pos, ref S[8140]), ref S[8141]) - J.Zn(J.Get(pl_1278, N.pos, ref S[8142]), ref S[8143]));
double d_1282 = Lib.Hypot(dx_1280, dz_1281);
if (((d_1282 < 9d) && ((((dx_1280 * J.Xn(f_1279, ref S[8146])) + (dz_1281 * J.Zn(f_1279, ref S[8147]))) / (J.T(out double t463, d_1282) ? t463 : 1d)) > 0.4d))) { _ = J.M(self, N.hurt, ref S[8148], 1d, J.M(J.M(self, N.hitSphere, ref S[8149]), N.clone, ref S[8150]));
}
return default(Val);
}
public static Val Masquer_83_pound(Val self, Val q_1283) { if ((J.T(J.Get(self, N.open, ref S[8151])) && (Lib.Hypot((J.Xn(q_1283, ref S[8158]) - J.Xn(J.Get(self, N.pos, ref S[8159]), ref S[8160])), (J.Zn(q_1283, ref S[8161]) - J.Zn(J.Get(self, N.pos, ref S[8162]), ref S[8163]))) < 5.5d))) { _ = J.M(self, N.hurt, ref S[8164], 2d, J.M(q_1283, N.clone, ref S[8165]));
}
return default(Val);
}
public static Val Masquer_83_solidHit(Val self, Val pos_1284) { return (J.T(out Val t464, J.Get(self, N.awake, ref S[8166])) ? (Val)((J.N(J.M(pos_1284, N.distanceTo, ref S[8169], J.M(self, N.hitSphere, ref S[8170]))) < 2.6d)) : t464);
}
public static Val Masquer_83_targets(Val self, Val consider_1285, Val wantFire_1286, Val wantWater_1287) { if ((!J.T(J.Get(self, N.awake, ref S[8171])) || !J.Eq(J.Get(J.Get(self, N.G, ref S[8172]), N.level, ref S[8173]), (Val)("mum")))) { return default(Val);
}
Val k_1288 = J.Get(J.Get(J.Get(self, N.G, ref S[8174]), N.spells, ref S[8175]), N.kind, ref S[8176]);
Val p_1289 = J.Get(J.Get(J.Get(self, N.G, ref S[8177]), N.player, ref S[8178]), N.pos, ref S[8179]);
if ((J.T(wantFire_1286) || J.Eq(k_1288, (Val)("ember")))) { { Arr t465 = J.It(J.Get(self, N.bowls, ref S[8180])); for (int it465 = 0; it465 < t465.n; it465++) { Val b_1290 = t465.a[it465];
{ if ((!J.T(J.Get(b_1290, N.lit, ref S[8181])) && (Lib.Hypot((J.Xn(J.Get(b_1290, N.top, ref S[8188]), ref S[8189]) - J.Xn(p_1289, ref S[8190])), (J.Zn(J.Get(b_1290, N.top, ref S[8191]), ref S[8192]) - J.Zn(p_1289, ref S[8193]))) < 24d))) { _ = J.C(consider_1285, J.M(J.Get(b_1290, N.top, ref S[8194]), N.clone, ref S[8195]), 0.45d);
}
} } }
}
if (((J.T(J.Get(self, N.open, ref S[8196])) && !J.T(wantWater_1287)) && ((J.T(wantFire_1286) || J.Eq(k_1288, (Val)("ember"))) || J.Eq(k_1288, (Val)("gale"))))) { _ = J.C(consider_1285, J.M(J.M(self, N.hitSphere, ref S[8197]), N.clone, ref S[8198]), 0.6d);
}
return default(Val);
}
public static Val Tusker_87_ctor(Val self, Val G_1291) { _ = Guardian_35_ctor(self, G_1291, "gliss", "the Floe Tusker", "gliss", 9d, 3d);
_ = J.Set(self, N.heartKey, ref S[8199], "heart34");
_ = J.Set(self, N.intro, ref S[8200], "Old bull of the frozen mere");
_ = J.Set(self, N.hint, ref S[8201], "Blows glance off its hide. Ember melts the cracked ice into holes: stand where its charge must cross one.");
Val c_1292 = (Val)new Three.Vector3((J.Xn(M_world.GLISS_54, ref S[8202]) + J.Xn(J.Get(M_world.GL_104, N.guard, ref S[8203]), ref S[8204])), 0d, (J.Zn(M_world.GLISS_54, ref S[8205]) + J.Zn(J.Get(M_world.GL_104, N.guard, ref S[8206]), ref S[8207])));
_ = J.Set(c_1292, N.y, ref S[8211], M_world.groundAt_144(J.Xn(c_1292, ref S[8208]), J.Zn(c_1292, ref S[8209]), (J.Yn(M_world.GLISS_54, ref S[8210]) + 10d)));
_ = J.Set(self, N.home, ref S[8212], c_1292);
_ = J.M(J.Get(self, N.pos, ref S[8213]), N.copy, ref S[8214], c_1292);
_ = J.Set(self, N.yaw, ref S[8215], 0d);
_ = J.Set(self, N.mode, ref S[8216], "sleep");
_ = J.Set(self, N.modeT, ref S[8217], 0d);
_ = J.Set(self, N.shotT, ref S[8218], 2d);
_ = J.Set(self, N.dir, ref S[8219], (Val)new Three.Vector3());
Val b_1293 = J.Set(self, N.body, ref S[8220], (Val)new Three.Group());
_ = J.M(J.Get(self, N.obj, ref S[8221]), N.add, ref S[8222], b_1293);
{ Val q_1294 = J.M(M_beasts.BEASTS_24, N.tusker, ref S[8223], b_1293, M_beasts.skin_7(default(Val)));
_ = J.Set(self, N.tusks, ref S[8225], J.Get(q_1294, N.tusks, ref S[8224]));
_ = J.Set(self, N.eyes, ref S[8227], J.Get(q_1294, N.eyes, ref S[8226]));
}
_ = J.Set(self, N.glow, ref S[8228], M_fx.glowSprite_24((Val)(12577023d), 0.01d, 0.7d));
_ = J.Set(J.Get(J.Get(self, N.glow, ref S[8231]), N.position, ref S[8232]), N.y, ref S[8233], 2.2d);
_ = J.M(J.Get(self, N.obj, ref S[8234]), N.add, ref S[8235], J.Get(self, N.glow, ref S[8236]));
_ = J.M(self, N.sleepPose, ref S[8237]);
return default(Val);
}
public static Val Tusker_87_rink(Val self) { return (J.NN(out Val t467, J.Get(J.Get(self, N.G, ref S[8238]), N.gliss, ref S[8239])) ? J.Get(J.Get(t467, N.rinks, ref S[8240]), N.arena, ref S[8241]) : default(Val));
}
public static Val Tusker_87_sleepPose(Val self) { _ = J.Set(self, N.mode, ref S[8242], "sleep");
_ = J.M(J.Get(self, N.pos, ref S[8243]), N.copy, ref S[8244], J.Get(self, N.home, ref S[8245]));
_ = J.Set(self, N.yaw, ref S[8246], 0d);
_ = J.M(J.Get(J.Get(self, N.obj, ref S[8247]), N.position, ref S[8248]), N.copy, ref S[8249], J.Get(self, N.pos, ref S[8250]));
_ = J.M(J.Get(J.Get(self, N.obj, ref S[8251]), N.rotation, ref S[8252]), N.set, ref S[8253], 0d, 0d, 0d);
_ = J.Set(J.Get(J.Get(self, N.body, ref S[8256]), N.position, ref S[8257]), N.y, ref S[8258], 0d);
_ = J.M(J.Get(self, N.eyes, ref S[8259]), N.forEach, ref S[8260], J.F1((_442, e_1295) => J.Set(e_1295, N.visible, ref S[8261], false)));
_ = J.Set(J.Get(self, N.obj, ref S[8264]), N.visible, ref S[8265], !J.T(J.Get(self, N.dead, ref S[8263])));
return default(Val);
}
public static Val Tusker_87_get_open(Val self) { return (Val)(J.Eq(J.Get(self, N.mode, ref S[8266]), (Val)("founder")));
}
public static Val Tusker_87_hitSphere(Val self) { return J.M(v3b_31, N.set, ref S[8267], J.X(J.Get(self, N.pos, ref S[8268]), ref S[8269]), (J.Yn(J.Get(self, N.pos, ref S[8270]), ref S[8271]) + (J.T(J.Get(self, N.open, ref S[8272])) ? 0.9d : 2d)), J.Z(J.Get(self, N.pos, ref S[8273]), ref S[8274]));
}
public static Val Tusker_87_close(Val self) { if (J.T(J.Get(self, N.open, ref S[8275]))) { _ = J.Set(self, N.modeT, ref S[8277], Lib.Max(J.Gn(self, N.modeT, ref S[8276]), (FOUND_T_86 - 0.4d)));
}
return default(Val);
}
public static Val Tusker_87_wake(Val self) { _ = Guardian_35_wake(self);
_ = J.Set(self, N.mode, ref S[8278], "eye");
_ = J.Set(self, N.modeT, ref S[8279], 0d);
_ = J.Set(self, N.shotT, ref S[8280], 1.8d);
_ = J.M(J.Get(self, N.eyes, ref S[8281]), N.forEach, ref S[8282], J.F1((_447, e_1296) => J.Set(e_1296, N.visible, ref S[8283], true)));
return default(Val);
}
public static Val Tusker_87_free(Val self, Val x_1297, Val z_1298) { Val R_1299 = J.M(self, N.rink, ref S[8284]);
double m_1300 = 2d;
if (((((!J.T(R_1299) || (J.N(x_1297) < (J.Gn(R_1299, N.x0, ref S[8286]) + m_1300))) || (J.N(z_1298) < (J.Gn(R_1299, N.z0, ref S[8288]) + m_1300))) || (J.N(x_1297) > ((J.Gn(R_1299, N.x0, ref S[8291]) + (J.N(J.Get(R_1299, N.cols, ref S[8292])) * 3d)) - m_1300))) || (J.N(z_1298) > ((J.Gn(R_1299, N.z0, ref S[8295]) + (J.Gn(R_1299, N.nr, ref S[8296]) * 3d)) - m_1300)))) { return (Val)(false);
}
Val Gl_1301 = J.Get(J.Get(self, N.G, ref S[8297]), N.gliss, ref S[8298]);
double i_1302 = Math.Floor(((J.N(x_1297) - J.Gn(R_1299, N.x0, ref S[8299])) / 3d));
double j_1303 = Math.Floor(((J.N(z_1298) - J.Gn(R_1299, N.z0, ref S[8300])) / 3d));
{ double b_1304 = (-1d);
for (; (b_1304 <= 1d); b_1304++) { { { double a_1305 = (-1d);
for (; (a_1305 <= 1d); a_1305++) { { if (!J.Eq(J.M(Gl_1301, N.kind, ref S[8301], R_1299, (i_1302 + a_1305), (j_1303 + b_1304)), (Val)("#"))) { continue;
}
Val q_1306 = J.M(Gl_1301, N.cellPos, ref S[8302], R_1299, (i_1302 + a_1305), (j_1303 + b_1304));
if ((Lib.Hypot((J.Xn(q_1306, ref S[8305]) - J.N(x_1297)), (J.Zn(q_1306, ref S[8306]) - J.N(z_1298))) < 3.2d)) { return (Val)(false);
}
} } }
} } }
{ Arr t470 = J.It(J.Get(Gl_1301, N.studs, ref S[8307])); for (int it470 = 0; it470 < t470.n; it470++) { Val u_1307 = t470.a[it470];
{ if (((J.N(J.Get(u_1307, N.h, ref S[8309])) > 0.3d) && (Lib.Hypot((J.Xn(u_1307, ref S[8312]) - J.N(x_1297)), (J.Zn(u_1307, ref S[8313]) - J.N(z_1298))) < 3d))) { return (Val)(false);
}
} } }
{ Arr t471 = J.It(J.Get(J.Get(J.Get(self, N.G, ref S[8314]), N.spells, ref S[8315]), N.pillars, ref S[8316])); for (int it471 = 0; it471 < t471.n; it471++) { Val q_1308 = t471.a[it471];
{ if (((J.Gn(q_1308, N.life, ref S[8318]) > 0d) && (Lib.Hypot((J.Xn(q_1308, ref S[8322]) - J.N(x_1297)), (J.Zn(q_1308, ref S[8323]) - J.N(z_1298))) < (J.Gn(q_1308, N.r, ref S[8324]) + 1.8d)))) { return (Val)(false);
}
} } }
return (Val)(true);
}
public static Val Tusker_87_update(Val self, Val dt_1309) { if (J.T(J.Get(self, N.dead, ref S[8325]))) { _ = J.Set(J.Get(self, N.obj, ref S[8327]), N.visible, ref S[8328], false);
return default(Val);
}
if (!J.T(J.M(self, N.tick, ref S[8329], dt_1309))) { _ = J.M(J.Get(J.Get(self, N.obj, ref S[8330]), N.position, ref S[8331]), N.copy, ref S[8332], J.Get(self, N.pos, ref S[8333]));
return default(Val);
}
Val G_1310 = J.Get(self, N.G, ref S[8334]);
Val pl_1311 = J.Get(G_1310, N.player, ref S[8335]);
Val p_1312 = J.Get(self, N.pos, ref S[8336]);
Val R_1313 = J.M(self, N.rink, ref S[8337]);
Val Gl_1314 = J.Get(G_1310, N.gliss, ref S[8338]);
_ = J.Set(self, N.modeT, ref S[8340], J.Add(J.Get(self, N.modeT, ref S[8339]), dt_1309));
double want_1315 = Lib.Atan2((J.Xn(J.Get(pl_1311, N.pos, ref S[8341]), ref S[8342]) - J.Xn(p_1312, ref S[8343])), (J.Zn(J.Get(pl_1311, N.pos, ref S[8344]), ref S[8345]) - J.Zn(p_1312, ref S[8346])));
if (J.Eq(J.Get(self, N.mode, ref S[8347]), (Val)("eye"))) { double d_1316 = (want_1315 - J.Gn(self, N.yaw, ref S[8348]));
_ = (d_1316 = Lib.Atan2(Lib.Sin(d_1316), Lib.Cos(d_1316)));
_ = J.Set(self, N.yaw, ref S[8350], (J.Gn(self, N.yaw, ref S[8349]) + Lib.Max(((-3d) * J.N(dt_1309)), Lib.Min((3d * J.N(dt_1309)), d_1316))));
_ = J.Set(J.Get(J.Get(self, N.body, ref S[8354]), N.position, ref S[8355]), N.y, ref S[8356], (Math.Abs(Lib.Sin((J.N(J.Get(self, N.t, ref S[8353])) * 6d))) * 0.1d));
if ((J.Set(self, N.shotT, ref S[8360], (J.Gn(self, N.shotT, ref S[8359]) - J.N(dt_1309))) <= 0d)) { _ = J.Set(self, N.shotT, ref S[8361], 2.6d);
_ = J.M(self, N.shoot, ref S[8362], J.M(J.M(v3b_31, N.set, ref S[8363], J.X(p_1312, ref S[8364]), (J.Yn(p_1312, ref S[8365]) + 2.2d), J.Z(p_1312, ref S[8366])), N.clone, ref S[8367]), J.M(J.M(J.Get(pl_1311, N.pos, ref S[8368]), N.clone, ref S[8369]), N.setY, ref S[8370], (J.Yn(J.Get(pl_1311, N.pos, ref S[8371]), ref S[8372]) + 0.8d)), 15d, 13627391d, 0.15d);
}
_ = J.M(self, N.touch, ref S[8373], 2.8d, 3.2d);
if (((J.Gn(self, N.modeT, ref S[8375]) > TK_EYE_85) && (Math.Abs(d_1316) < 0.2d))) { _ = J.Set(self, N.mode, ref S[8376], "charge");
_ = J.Set(self, N.modeT, ref S[8377], 0d);
_ = J.M(J.Get(self, N.dir, ref S[8378]), N.set, ref S[8379], Lib.Sin(J.Gn(self, N.yaw, ref S[8380])), 0d, Lib.Cos(J.Gn(self, N.yaw, ref S[8381])));
_ = M_audio.sfx_20((Val)("horn"), default(Val));
_ = J.M(G_1310, N.shake, ref S[8382], 0.3d);
_ = M_input.rumble_8(0.5d, 0.4d, 200d);
}
} else if (J.Eq(J.Get(self, N.mode, ref S[8383]), (Val)("charge"))) { double nx_1317 = (J.Xn(p_1312, ref S[8384]) + ((J.Xn(J.Get(self, N.dir, ref S[8385]), ref S[8386]) * TK_V_84) * J.N(dt_1309)));
double nz_1318 = (J.Zn(p_1312, ref S[8387]) + ((J.Zn(J.Get(self, N.dir, ref S[8388]), ref S[8389]) * TK_V_84) * J.N(dt_1309)));
_ = J.Set(J.Get(J.Get(self, N.body, ref S[8393]), N.position, ref S[8394]), N.y, ref S[8395], (Math.Abs(Lib.Sin((J.N(J.Get(self, N.t, ref S[8392])) * 14d))) * 0.15d));
if ((!J.T(J.M(self, N.free, ref S[8396], nx_1317, nz_1318)) || (J.Gn(self, N.modeT, ref S[8398]) > 4d))) { _ = J.Set(self, N.mode, ref S[8399], "skid");
_ = J.Set(self, N.modeT, ref S[8400], 0d);
_ = M_audio.sfx_20((Val)("thud"), default(Val));
_ = J.M(G_1310, N.shake, ref S[8401], 0.35d);
_ = M_fx.burst_22(J.M(J.M(v3b_31, N.set, ref S[8402], J.X(p_1312, ref S[8403]), (J.Yn(p_1312, ref S[8404]) + 0.4d), J.Z(p_1312, ref S[8405])), N.clone, ref S[8406]), J.O(L29, 30d, 15268095d, 6d, 0.6d, 0.5d, true));
} else { _ = J.Set(p_1312, N.x, ref S[8407], nx_1317);
_ = J.Set(p_1312, N.z, ref S[8408], nz_1318);
if ((Lib.Random() < (J.N(dt_1309) * 30d))) { _ = M_fx.spawn_19(J.M(v3b_31, N.set, ref S[8409], J.X(p_1312, ref S[8410]), (J.Yn(p_1312, ref S[8411]) + 0.2d), J.Z(p_1312, ref S[8412])), J.O(L5, ((-J.Xn(J.Get(self, N.dir, ref S[8413]), ref S[8414])) * 3d), 1.5d, ((-J.Zn(J.Get(self, N.dir, ref S[8415]), ref S[8416])) * 3d)), J.O(L6, 15268095d, 0.5d, 0.45d));
}
}
Val c_1319 = (J.NN(out Val t475, Gl_1314) ? J.M(t475, N.cellAt, ref S[8417], J.X(p_1312, ref S[8418]), J.Z(p_1312, ref S[8419]), J.Y(p_1312, ref S[8420])) : default(Val));
if ((J.T(c_1319) && J.Eq(J.M(Gl_1314, N.kind, ref S[8421], J.Get(c_1319, N.R, ref S[8422]), J.Get(c_1319, N.i, ref S[8423]), J.Get(c_1319, N.j, ref S[8424])), (Val)("~")))) { Val q_1320 = J.M(Gl_1314, N.cellPos, ref S[8425], J.Get(c_1319, N.R, ref S[8426]), J.Get(c_1319, N.i, ref S[8427]), J.Get(c_1319, N.j, ref S[8428]));
_ = J.Set(p_1312, N.x, ref S[8430], J.X(q_1320, ref S[8429]));
_ = J.Set(p_1312, N.z, ref S[8432], J.Z(q_1320, ref S[8431]));
_ = J.Set(self, N.cell, ref S[8433], c_1319);
_ = J.Set(self, N.mode, ref S[8434], "founder");
_ = J.Set(self, N.modeT, ref S[8435], 0d);
_ = J.Set(self, N.took, ref S[8436], 0d);
_ = M_audio.sfx_20((Val)("splash"), default(Val));
_ = M_audio.sfx_20((Val)("hit"), default(Val));
_ = J.M(G_1310, N.shake, ref S[8437], 0.6d);
_ = M_input.rumble_8(0.9d, 0.6d, 300d);
_ = M_fx.burst_22(J.M(q_1320, N.setY, ref S[8438], (J.Yn(p_1312, ref S[8439]) + 0.5d)), J.O(L1, 60d, 13627391d, 8d, 1d, 0.6d, 4d));
_ = J.M(J.Get(G_1310, N.ui, ref S[8440]), N.banner, ref S[8441], "it went through the ice", "It founders!", "Hit it now");
_ = J.M(G_1310, N.hintOnce, ref S[8442], "gliss-guard-open", "Stuck in the hole: anything hurts it now, a ground pound beside it twice.", 7d);
} else { _ = J.M(self, N.touch, ref S[8443], 2.8d, 3.2d);
}
} else if (J.Eq(J.Get(self, N.mode, ref S[8444]), (Val)("skid"))) { _ = J.Set(J.Get(J.Get(self, N.body, ref S[8447]), N.position, ref S[8448]), N.y, ref S[8449], 0d);
if ((J.Gn(self, N.modeT, ref S[8451]) > 0.9d)) { _ = J.Set(self, N.mode, ref S[8452], "eye");
_ = J.Set(self, N.modeT, ref S[8453], 0d);
}
} else if (J.Eq(J.Get(self, N.mode, ref S[8454]), (Val)("founder"))) { _ = J.Set(J.Get(J.Get(self, N.body, ref S[8458]), N.position, ref S[8459]), N.y, ref S[8460], ((-1.3d) + (Lib.Sin((J.N(J.Get(self, N.t, ref S[8457])) * 3d)) * 0.12d)));
_ = J.Set(J.Get(J.Get(self, N.body, ref S[8464]), N.rotation, ref S[8465]), N.z, ref S[8466], (Lib.Sin((J.N(J.Get(self, N.t, ref S[8463])) * 4d)) * 0.08d));
if ((Lib.Random() < (J.N(dt_1309) * 8d))) { _ = M_fx.spawn_19(J.M(v3b_31, N.set, ref S[8467], (J.Xn(p_1312, ref S[8468]) + ((Lib.Random() - 0.5d) * 3d)), (J.Yn(p_1312, ref S[8469]) + 0.2d), (J.Zn(p_1312, ref S[8470]) + ((Lib.Random() - 0.5d) * 3d))), J.O(L5, 0d, 2d, 0d), J.O(L6, 13627391d, 0.6d, 0.4d));
}
if ((J.Gn(self, N.modeT, ref S[8472]) > FOUND_T_86)) { _ = J.Set(self, N.mode, ref S[8473], "eye");
_ = J.Set(self, N.modeT, ref S[8474], 0d);
_ = J.Set(self, N.shotT, ref S[8475], 1.2d);
_ = J.Set(J.Get(J.Get(self, N.body, ref S[8478]), N.rotation, ref S[8479]), N.z, ref S[8480], 0d);
Val c_1321 = J.Get(self, N.cell, ref S[8481]);
if (J.T(c_1321)) { Val n_1322 = J.M(Gl_1314, N.idx, ref S[8482], J.Get(c_1321, N.R, ref S[8483]), J.Get(c_1321, N.i, ref S[8484]), J.Get(c_1321, N.j, ref S[8485]));
if ((J.N(J.GetK(J.Get(J.Get(c_1321, N.R, ref S[8488]), N.t, ref S[8489]), n_1322)) > 0d)) { _ = J.SetK(J.Get(J.Get(c_1321, N.R, ref S[8492]), N.t, ref S[8493]), n_1322, 0.001d);
}
}
_ = J.M(self, N.ringOut, ref S[8494], J.M(p_1312, N.clone, ref S[8495]), 12577023d, 9d);
_ = M_audio.sfx_20((Val)("thunder"), default(Val));
}
}



_ = J.M(self, N.pose, ref S[8496]);
return default(Val);
}
public static Val Tusker_87_pose(Val self) { Val o_1323 = J.Get(self, N.obj, ref S[8497]);
_ = J.M(J.Get(o_1323, N.position, ref S[8498]), N.copy, ref S[8499], J.Get(self, N.pos, ref S[8500]));
_ = J.Set(J.Get(o_1323, N.rotation, ref S[8503]), N.y, ref S[8504], J.Get(self, N.yaw, ref S[8502]));
_ = J.M(J.Get(J.Get(self, N.glow, ref S[8505]), N.scale, ref S[8506]), N.setScalar, ref S[8507], (J.T(J.Get(self, N.open, ref S[8508])) ? 5d : 0.01d));
return default(Val);
}
public static Val Tusker_87_fireAt(Val self, Val pos_1324, Val r_1325) { if (((!J.Eq(J.Get(J.Get(self, N.G, ref S[8509]), N.level, ref S[8510]), (Val)("gliss")) || !J.T(J.Get(self, N.awake, ref S[8511]))) || (J.N(J.M(pos_1324, N.distanceTo, ref S[8514], J.M(self, N.hitSphere, ref S[8515]))) > J.N(J.Add((Val)(2.6d), r_1325))))) { return (Val)(false);
}
if (J.T(J.Get(self, N.open, ref S[8516]))) { _ = J.M(self, N.hurt, ref S[8517], 1d, J.M(pos_1324, N.clone, ref S[8518]));
} else { _ = J.M(self, N.clang, ref S[8519], J.M(pos_1324, N.clone, ref S[8520]));
}
return (Val)(true);
}
public static Val Tusker_87_waterAt(Val self, Val pos_1326, Val r_1327) { return (J.T(out Val t482, (J.T(out Val t483, (Val)(J.Eq(J.Get(J.Get(self, N.G, ref S[8521]), N.level, ref S[8522]), (Val)("gliss")))) ? J.Get(self, N.awake, ref S[8523]) : t483)) ? (Val)((J.N(J.M(pos_1326, N.distanceTo, ref S[8526], J.M(self, N.hitSphere, ref S[8527]))) < J.N(J.Add((Val)(2.6d), r_1327)))) : t482);
}
public static Val Tusker_87_gust(Val self, Val pl_1328, Val f_1329) { if ((!J.T(J.Get(self, N.awake, ref S[8528])) || !J.T(J.Get(self, N.open, ref S[8529])))) { return default(Val);
}
double dx_1330 = (J.Xn(J.Get(self, N.pos, ref S[8530]), ref S[8531]) - J.Xn(J.Get(pl_1328, N.pos, ref S[8532]), ref S[8533]));
double dz_1331 = (J.Zn(J.Get(self, N.pos, ref S[8534]), ref S[8535]) - J.Zn(J.Get(pl_1328, N.pos, ref S[8536]), ref S[8537]));
double d_1332 = Lib.Hypot(dx_1330, dz_1331);
if (((d_1332 < 9d) && ((((dx_1330 * J.Xn(f_1329, ref S[8540])) + (dz_1331 * J.Zn(f_1329, ref S[8541]))) / (J.T(out double t485, d_1332) ? t485 : 1d)) > 0.4d))) { _ = J.M(self, N.hurt, ref S[8542], 1d, J.M(J.M(self, N.hitSphere, ref S[8543]), N.clone, ref S[8544]));
}
return default(Val);
}
public static Val Tusker_87_pound(Val self, Val q_1333) { if ((J.T(J.Get(self, N.open, ref S[8545])) && (Lib.Hypot((J.Xn(q_1333, ref S[8552]) - J.Xn(J.Get(self, N.pos, ref S[8553]), ref S[8554])), (J.Zn(q_1333, ref S[8555]) - J.Zn(J.Get(self, N.pos, ref S[8556]), ref S[8557]))) < 5.5d))) { _ = J.M(self, N.hurt, ref S[8558], 2d, J.M(q_1333, N.clone, ref S[8559]));
}
return default(Val);
}
public static Val Tusker_87_solidHit(Val self, Val pos_1334) { return (J.T(out Val t486, J.Get(self, N.awake, ref S[8560])) ? (Val)((J.N(J.M(pos_1334, N.distanceTo, ref S[8563], J.M(self, N.hitSphere, ref S[8564]))) < 2.4d)) : t486);
}
public static Val Tusker_87_targets(Val self, Val consider_1335, Val wantFire_1336, Val wantWater_1337) { if ((!J.T(J.Get(self, N.awake, ref S[8565])) || !J.Eq(J.Get(J.Get(self, N.G, ref S[8566]), N.level, ref S[8567]), (Val)("gliss")))) { return default(Val);
}
Val k_1338 = J.Get(J.Get(J.Get(self, N.G, ref S[8568]), N.spells, ref S[8569]), N.kind, ref S[8570]);
if (((J.T(J.Get(self, N.open, ref S[8571])) && !J.T(wantWater_1337)) && ((J.T(wantFire_1336) || J.Eq(k_1338, (Val)("ember"))) || J.Eq(k_1338, (Val)("gale"))))) { _ = J.C(consider_1335, J.M(J.M(self, N.hitSphere, ref S[8572]), N.clone, ref S[8573]), 0.6d);
}
return default(Val);
}
public static Val Guardians_88_ctor(Val self, Val G_1339) { _ = J.Set(self, N.G, ref S[8574], G_1339);
_ = J.Set(J.Get(G_1339, N.state, ref S[8578]), N.guard, ref S[8579], (J.T(out Val t488, J.Get(J.Get(G_1339, N.state, ref S[8576]), N.guard, ref S[8577])) ? t488 : (Val)J.O0()));
_ = J.Set(self, N.all, ref S[8580], J.A(J.New((Val)Titan_42, G_1339), J.New((Val)Sentinel_36, G_1339), J.New((Val)Warden_37, G_1339), J.New((Val)Leviathan_40, G_1339), J.New((Val)Thornmother_43, G_1339), J.New((Val)Shade_44, G_1339), J.New((Val)Sandwyrm_45, G_1339), J.New((Val)Thunderhawk_46, G_1339), J.New((Val)Golem_48, G_1339), J.New((Val)Choir_49, G_1339), J.New((Val)Sporeking_50, G_1339), J.New((Val)Maw_51, G_1339), J.New((Val)Toad_52, G_1339), J.New((Val)Rumbleback_53, G_1339), J.New((Val)Ringhorn_54, G_1339), J.New((Val)Frostbark_55, G_1339), J.New((Val)Haywarden_56, G_1339), J.New((Val)Millwheel_61, G_1339), J.New((Val)Gloamhound_60, G_1339), J.New((Val)Ram_66, G_1339), J.New((Val)Hauler_63, G_1339), J.New((Val)Daubgiant_68, G_1339), J.New((Val)CanopyKing_74, G_1339), J.New((Val)Hornback_78, G_1339), J.New((Val)Masquer_83, G_1339), J.New((Val)Tusker_87, G_1339)));
_ = J.Set(self, N.by, ref S[8584], Lib.Object_fromEntries(J.M(J.Get(self, N.all, ref S[8581]), N.map, ref S[8582], J.F1((_458, g_1340) => J.A(J.Get(g_1340, N.id, ref S[8583]), g_1340)))));
return default(Val);
}
public static Val Guardians_88_left(Val self) { Val l_1341 = J.M(J.Get(self, N.all, ref S[8585]), N.filter, ref S[8586], J.F1((_460, g_1342) => (Val)(!J.T(J.Get(g_1342, N.dead, ref S[8587])))));
return (Val)((J.T(J.Len(l_1341)) ? string.Concat("Still to find: ", J.S(J.M(J.M(l_1341, N.map, ref S[8588], J.F1((_461, g_1343) => J.M(J.Get(g_1343, N.name, ref S[8589]), N.replace, ref S[8590], Lib.Regex("^the ", ""), "the "))), N.join, ref S[8591], ", "))) : "Every guardian rests"));
}
public static Val Guardians_88_get_active(Val self) { Val all_1344 = J.Get(self, N.all, ref S[8592]);
{ double i_1345 = 0d;
for (; (i_1345 < J.Len(all_1344)); i_1345++) { { if (J.T(J.Get(J.At(all_1344, i_1345), N.awake, ref S[8593]))) { return J.At(all_1344, i_1345);
}
} } }
return Val.Null;
}
public static Val Guardians_88_restore(Val self) { { Arr t489 = J.It(J.Get(self, N.all, ref S[8594])); for (int it489 = 0; it489 < t489.n; it489++) { Val g_1346 = t489.a[it489];
{ _ = J.M(g_1346, N.sleepPose, ref S[8595]);
if ((J.T(J.Get(g_1346, N.dead, ref S[8596])) && !J.T(J.GetK(J.Get(J.Get(self, N.G, ref S[8597]), N.state, ref S[8598]), J.Get(g_1346, N.heartKey, ref S[8599]))))) { if (J.NN(out Val t490, J.GetK(J.Get(J.Get(self, N.G, ref S[8600]), N.heartOf, ref S[8601]), J.Get(g_1346, N.isle, ref S[8602])))) { _ = J.M(t490, N.setProgress, ref S[8603], 3d); }
}
} } }
return default(Val);
}
public static Val Guardians_88_update(Val self, Val dt_1347) { double t_1348 = J.Set(self, N.turn, ref S[8605], (double)(J.I(J.N(J.Add((J.T(out Val t491, J.Get(self, N.turn, ref S[8604])) ? t491 : (Val)(0d)), (Val)(1d)))) & J.I(7d)));
Val lv_1349 = J.Get(J.Get(self, N.G, ref S[8606]), N.level, ref S[8607]);
{ double i_1350 = 0d;
for (; (i_1350 < J.Len(J.Get(self, N.all, ref S[8609]))); i_1350++) { { Val g_1351 = J.At(J.Get(self, N.all, ref S[8610]), i_1350);
if ((J.Eq(J.Get(g_1351, N.isle, ref S[8611]), lv_1349) || !J.Eq(J.Get(g_1351, N.state, ref S[8612]), (Val)("sleep")))) { _ = J.M(g_1351, N.update, ref S[8613], dt_1347);
} else if (((double)(J.I(i_1350) & J.I(7d)) == t_1348)) { _ = J.M(g_1351, N.update, ref S[8614], (J.N(dt_1347) * 8d));
}

} } }
return default(Val);
}
public static Val Guardians_88_interact(Val self) { return Val.Null;
}
public static Val Guardians_88_callOut(Val self) { Val g_1352 = default(Val);
g_1352 = (J.T(out Val t492, (Val)(!J.T(J.Get(J.Get(self, N.G, ref S[8615]), N.peace, ref S[8616])))) ? J.M(J.Get(self, N.all, ref S[8617]), N.find, ref S[8618], J.F1((_467, q_1353) => J.M(q_1353, N.near, ref S[8619]))) : t492);
return (J.T(g_1352) ? J.O(L30, string.Concat("<span class=\"btn x\">X</span> Call out ", J.S(J.Get(g_1352, N.name, ref S[8620]))), J.F0((_468) => J.M(g_1352, N.wake, ref S[8621]))) : Val.Null);
}
public static Val Guardians_88_pound(Val self, Val p_1354, Val r_1355) { { Arr t493 = J.It(J.Get(self, N.all, ref S[8622])); for (int it493 = 0; it493 < t493.n; it493++) { Val g_1356 = t493.a[it493];
{ if (J.NN(out Val t494, J.Get(g_1356, N.pound, ref S[8623]))) { _ = J.CS(t494, g_1356, p_1354, r_1355); }
} } }
return default(Val);
}
public static Val Guardians_88_gust(Val self, Val pl_1357, Val f_1358) { { Arr t495 = J.It(J.Get(self, N.all, ref S[8624])); for (int it495 = 0; it495 < t495.n; it495++) { Val g_1359 = t495.a[it495];
{ if (J.NN(out Val t496, J.Get(g_1359, N.gust, ref S[8625]))) { _ = J.CS(t496, g_1359, pl_1357, f_1358); }
} } }
return default(Val);
}
public static Val Guardians_88_fireAt(Val self, Val pos_1360, Val r_1361) { bool hit_1362 = false;
{ Arr t497 = J.It(J.Get(self, N.all, ref S[8626])); for (int it497 = 0; it497 < t497.n; it497++) { Val g_1363 = t497.a[it497];
{ if (J.T(J.M(g_1363, N.fireAt, ref S[8627], pos_1360, r_1361))) { _ = (hit_1362 = true);
}
} } }
return (Val)(hit_1362);
}
public static Val Guardians_88_waterAt(Val self, Val pos_1364, Val r_1365) { bool hit_1366 = false;
{ Arr t498 = J.It(J.Get(self, N.all, ref S[8628])); for (int it498 = 0; it498 < t498.n; it498++) { Val g_1367 = t498.a[it498];
{ if (J.T((J.NN(out Val t499, J.Get(g_1367, N.waterAt, ref S[8629])) ? J.CS(t499, g_1367, pos_1364, r_1365) : default(Val)))) { _ = (hit_1366 = true);
}
} } }
return (Val)(hit_1366);
}
public static Val Guardians_88_solidHit(Val self, Val pos_1368) { return J.M(J.Get(self, N.all, ref S[8630]), N.some, ref S[8631], J.F1((_474, g_1369) => (J.NN(out Val t500, J.Get(g_1369, N.solidHit, ref S[8632])) ? J.CS(t500, g_1369, pos_1368) : default(Val))));
}
public static Val Guardians_88_targets(Val self, Val consider_1370, Val wantFire_1371, Val wantWater_1372) { { Arr t501 = J.It(J.Get(self, N.all, ref S[8633])); for (int it501 = 0; it501 < t501.n; it501++) { Val g_1373 = t501.a[it501];
{ _ = J.M(g_1373, N.targets, ref S[8634], consider_1370, wantFire_1371, wantWater_1372);
} } }
return default(Val);
}
public static Val lvl_34(Val o_89, Val l_90) { _ = J.Set(J.Get(o_89, N.userData, ref S[8636]), N.level, ref S[8637], l_90);
return o_89;
}
public static Val crustMat_41() { Val m_265 = (Val)new Three.MeshLambertMaterial(J.O(L31, 3811882d, 16734736d, 0.6d));
_ = J.Set(m_265, N.onBeforeCompile, ref S[8646], J.F1((_478, sh_266) => { _ = J.Set(sh_266, N.vertexShader, ref S[8641], J.M(J.M(J.Get(sh_266, N.vertexShader, ref S[8638]), N.replace, ref S[8639], "#include <common>", "#include <common>\nvarying vec3 vCr;"), N.replace, ref S[8640], "#include <begin_vertex>", "#include <begin_vertex>\nvCr = position;"));
_ = J.Set(sh_266, N.fragmentShader, ref S[8645], J.M(J.M(J.Get(sh_266, N.fragmentShader, ref S[8642]), N.replace, ref S[8643], "#include <common>", "#include <common>\nvarying vec3 vCr; vec3 h3(vec3 p) { p = vec3(dot(p, vec3(127.1, 311.7, 74.7)), dot(p, vec3(269.5, 183.3, 246.1)), dot(p, vec3(113.5, 271.9, 124.6))); return fract(sin(p) * 43758.5453); }\nfloat seam(vec3 x) { vec3 n = floor(x), f = fract(x); float a = 8.0, b = 8.0; for (int k = -1; k <= 1; k++) for (int j = -1; j <= 1; j++) for (int i = -1; i <= 1; i++) { vec3 g = vec3(float(i), float(j), float(k)), r = g + h3(n + g) - f; float d = dot(r, r); if (d < a) { b = a; a = d; } else if (d < b) b = d; } return sqrt(b) - sqrt(a); }"), N.replace, ref S[8644], "#include <emissivemap_fragment>", "float se = seam(vCr * 1.15); totalEmissiveRadiance *= 0.12 + 2.6 * smoothstep(0.17, 0.02, se) + 0.5 * smoothstep(0.4, 0.1, se); diffuseColor.rgb *= 0.55 + 0.9 * smoothstep(0.05, 0.3, se);"));
return default(Val);
}));
_ = J.Set(m_265, N.customProgramCacheKey, ref S[8647], J.F0((_479) => (Val)("crust")));
return m_265;
}
}
}
